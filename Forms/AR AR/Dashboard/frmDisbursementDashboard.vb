Imports System.Data.SqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class frmDisbursementDashboard
    Dim strSQL As String
    Dim dt As DataTable
    Private Sub frmDisbursementDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox2.Visible = False
        ComboBox2.SelectedItem = "All Departments"

        subComboBoxLoad("Name", "Department", ComboBox2)
        subComboBoxLoad("Name", "Department", ComboBox4)
        loadDisbursementData()
        loadObligationData()
        loadTravelOrderData()
        subgetTotalData("Disbursement Voucher", lblDisbursed)
        subgetTotalData("Obligation Request", lblObligated)

    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged, ComboBox2.SelectedIndexChanged
        loadDisbursementData()
        loadObligationData()
        loadTravelOrderData()
    End Sub
    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged, ComboBox4.SelectedIndexChanged
        subgetTotalData("Disbursement Voucher", lblDisbursed)
        subgetTotalData("Obligation Request", lblObligated)
    End Sub
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.Items.Add("All Departments")
            cbxParam.SelectedIndex = 0
            ComboBox1.Text = "Day"
        End If
    End Sub
    Private Sub loadTravelOrderData()
        ' Get the selected date range option from ComboBox1
        Dim dateRange As String

        ' Check if ComboBox1.SelectedItem is Nothing
        If ComboBox1.SelectedItem Is Nothing Then
            dateRange = "Day" ' Default to 'Day' if no item is selected
        Else
            dateRange = ComboBox1.SelectedItem.ToString() ' Get the selected item as string
        End If
        Dim dateCondition As String = ""

        ' Determine the date condition based on the ComboBox selection
        Select Case dateRange
            Case "Year"
                dateCondition = "YEAR([Invoice Date]) = YEAR(GETDATE())" ' Current Year
            Case "Month"
                dateCondition = "MONTH([Invoice Date]) = MONTH(GETDATE()) AND YEAR([Invoice Date]) = YEAR(GETDATE())" ' Current Month
            Case "Day"
                dateCondition = "CAST([Invoice Date] AS DATE) = CAST(GETDATE() AS DATE)" ' Current Day
            Case Else
                dateCondition = "1 = 1" ' No filtering, return all data (just in case)
        End Select

        ' SQL query to get the Total for each Status (Posted, Requested, Rejected) for Travel Order
        Dim strQuery As String = $"
        SELECT [Status], SUM(Total) AS Total 
        FROM [Transaction Table] 
        WHERE {dateCondition} 
          AND [AP AR] = 'Travel Order' 
        GROUP BY [Status]
        HAVING [Status] LIKE 'Posted%' OR [Status] LIKE 'Requested%' OR [Status] LIKE 'Rejected%'"

        ' Execute the query and retrieve the data
        Dim dt As DataTable = funExecuteQuery(strQuery)

        ' Clear previous chart series
        With chrtPiechart1
            .Series.Clear()
            .Series.Add("Series1")
        End With

        ' Set up the pie chart series
        Dim series1 As Series = chrtPiechart1.Series("Series1")
        series1.ChartType = SeriesChartType.Pie

        ' Initialize totals for Posted, Requested, and Rejected
        Dim totalPosted As Decimal = 0
        Dim totalRequested As Decimal = 0
        Dim totalRejected As Decimal = 0

        ' Loop through the DataTable and group statuses
        For Each row As DataRow In dt.Rows
            ' Check the first part of the status to determine the group
            Dim status As String = row("Status").ToString()

            If status.StartsWith("Posted") Then
                totalPosted += Convert.ToDecimal(row("Total"))
            ElseIf status.StartsWith("Requested") Then
                totalRequested += Convert.ToDecimal(row("Total"))
            ElseIf status.StartsWith("Rejected") Then
                totalRejected += Convert.ToDecimal(row("Total"))
            End If
        Next

        ' Add the grouped data as pie chart data points
        series1.Points.AddXY("Posted", totalPosted)
        series1.Points.AddXY("Requested", totalRequested)
        series1.Points.AddXY("Rejected", totalRejected)

        ' Remove labels from the pie slices
        For Each point As DataPoint In series1.Points
            point.Label = "" ' No label on the slice
        Next

        ' Optionally set the legend for each slice
        For Each point As DataPoint In series1.Points
            point.LegendText = $"{point.AxisLabel}: PHP {point.YValues(0).ToString("#,##0.00")}"
        Next

        ' Set additional properties for the series
        With series1
            .SetCustomProperty("PieLabelStyle", "Disabled") ' Disable label inside slices
            .LabelFormat = "{#,##0.00}"
        End With
    End Sub
    Private Sub loadDisbursementData()
        ' Get the selected date range option from ComboBox1
        Dim dateRange As String

        ' Check if ComboBox1.SelectedItem is Nothing
        If ComboBox1.SelectedItem Is Nothing Then
            dateRange = "Day" ' Default to 'Day' if no item is selected
        Else
            dateRange = ComboBox1.SelectedItem.ToString() ' Get the selected item as string
        End If
        Dim dateCondition As String = ""
        Dim additionalWhereCondition As String = ""

        ' Determine the date condition based on the ComboBox selection
        Select Case dateRange
            Case "Year"
                dateCondition = "YEAR([Invoice Date]) = YEAR(GETDATE())" ' Current Year
            Case "Month"
                dateCondition = "MONTH([Invoice Date]) = MONTH(GETDATE()) AND YEAR([Invoice Date]) = YEAR(GETDATE())" ' Current Month
            Case "Day"
                dateCondition = "CAST([Invoice Date] AS DATE) = CAST(GETDATE() AS DATE)" ' Current Day
            Case Else
                dateCondition = "1 = 1" ' No filtering, return all data (just in case)
        End Select

        ' Check if ComboBox2 should be visible based on userDepartmentID
        If {1, 2, 3, 4}.Contains(userDepartmentID) Then
            ComboBox2.Visible = True ' Show ComboBox2 if the department is one of 1, 2, 3, or 4
        Else
            ComboBox2.Visible = False ' Hide ComboBox2 if the department is not in the list
        End If

        ' Check ComboBox2 value and adjust additionalWhereCondition
        If ComboBox2.Visible Then
            ' Make sure SelectedItem is not Nothing
            If ComboBox2.SelectedItem IsNot Nothing Then
                If ComboBox2.SelectedItem.ToString() = "All Departments" Then
                    additionalWhereCondition = "" ' Remove department condition if "All Departments" is selected
                Else
                    additionalWhereCondition = $"AND d.Name = @DeptName" ' Use department name for filter
                End If
            End If
        ElseIf Not {1, 2, 3, 4}.Contains(userDepartmentID) Then
            additionalWhereCondition = $"AND e.[Department ID] = @deptID" ' Apply department condition based on userDepartmentID
        End If

        ' SQL query to get the Total for each Status (Posted, Requested, Rejected) based on the date condition
        Dim strQuery As String = $"
    SELECT [Status], SUM(Total) AS Total 
    FROM [Transaction Table] a
    INNER JOIN Employee e ON a.[Requested By] = e.ID
    INNER JOIN Department d ON e.[Department ID] = d.ID
    WHERE {dateCondition} 
      AND a.[AP AR] = 'Disbursement Voucher' 
      {additionalWhereCondition}
    GROUP BY [Status]
    HAVING [Status] IN ('Posted', 'Requested', 'Rejected')"

        ' Declare parameters array
        Dim parameters() As SqlParameter

        ' Determine parameters based on the conditions
        If {1, 2, 3, 4}.Contains(userDepartmentID) Then
            ' If ComboBox2 is visible and a department is selected (other than "All Departments")
            If ComboBox2.Visible AndAlso ComboBox2.SelectedItem.ToString() <> "All Departments" Then
                parameters = New SqlParameter() {New SqlParameter("@DeptName", ComboBox2.Text)} ' Use DeptName from ComboBox2
            End If
        Else
            ' If the userDepartmentID is not in {1, 2, 3, 4}, use @deptID
            parameters = New SqlParameter() {New SqlParameter("@deptID", userDepartmentID)}
        End If

        ' Execute the query and retrieve the data
        Dim dt As DataTable = funExecuteQueryImage(strQuery, parameters)

        ' Clear previous chart series
        With chrtPiechart3
            .Series.Clear()
            .Series.Add("Series3")
        End With

        ' Set up the pie chart series
        Dim series3 As Series = chrtPiechart3.Series("Series3")
        series3.ChartType = SeriesChartType.Pie

        ' Add data points to the series for each status
        For Each row As DataRow In dt.Rows
            Dim status As String = row("Status").ToString()
            Dim totalValue As Decimal = Convert.ToDecimal(row("Total"))

            ' Add the data point to the pie chart
            Dim dataPoint As New DataPoint()
            dataPoint.SetValueXY(status, totalValue)

            ' Remove the label from the pie slice
            dataPoint.Label = "" ' No label on the slice

            ' Optionally set the legend entry for the pie slice
            dataPoint.LegendText = $"{status}: PHP {totalValue.ToString("#,##0.00")}"

            ' Add the data point to the series
            series3.Points.Add(dataPoint)
        Next

        ' Set additional properties for the series
        With series3
            .SetCustomProperty("PieLabelStyle", "Disabled") ' Disable label inside slices
            .LabelFormat = "{#,##0.00}"
        End With
    End Sub
    Private Sub loadObligationData()
        ' Get the selected date range option from ComboBox1
        Dim dateRange As String

        ' Check if ComboBox1.SelectedItem is Nothing
        If ComboBox1.SelectedItem Is Nothing Then
            dateRange = "Day" ' Default to 'Day' if no item is selected
        Else
            dateRange = ComboBox1.SelectedItem.ToString() ' Get the selected item as string
        End If
        Dim dateCondition As String = ""
        Dim additionalWhereCondition As String = ""

        ' Determine the date condition based on the ComboBox selection
        Select Case dateRange
            Case "Year"
                dateCondition = "YEAR([Invoice Date]) = YEAR(GETDATE())" ' Current Year
            Case "Month"
                dateCondition = "MONTH([Invoice Date]) = MONTH(GETDATE()) AND YEAR([Invoice Date]) = YEAR(GETDATE())" ' Current Month
            Case "Day"
                dateCondition = "CAST([Invoice Date] AS DATE) = CAST(GETDATE() AS DATE)" ' Current Day
            Case Else
                dateCondition = "1 = 1" ' No filtering, return all data (just in case)
        End Select

        ' Check if ComboBox2 should be visible based on userDepartmentID
        If {1, 2, 3, 4}.Contains(userDepartmentID) Then
            ComboBox2.Visible = True ' Show ComboBox2 if the department is one of 1, 2, 3, or 4
        Else
            ComboBox2.Visible = False ' Hide ComboBox2 if the department is not in the list
        End If

        ' Check ComboBox2 value and adjust additionalWhereCondition
        If ComboBox2.Visible Then

            If ComboBox2.SelectedItem IsNot Nothing Then
                If ComboBox2.SelectedItem.ToString() = "All Departments" Then
                    additionalWhereCondition = "" ' Remove department condition if "All Departments" is selected
                Else
                    additionalWhereCondition = $"AND d.Name = @DeptName" ' Use department name for filter
                End If
            End If
        ElseIf Not {1, 2, 3, 4}.Contains(userDepartmentID) Then
            additionalWhereCondition = $"AND e.[Department ID] = @deptID" ' Apply department condition based on userDepartmentID
        End If

        ' SQL query to get the Total for each Status (Posted, Requested, Rejected) for Obligation Request
        Dim strQuery As String = $"
    SELECT [Status], SUM(Total) AS Total 
    FROM [Transaction Table] a
    INNER JOIN Employee e ON a.[Requested By] = e.ID
    INNER JOIN Department d ON e.[Department ID] = d.ID
    WHERE {dateCondition} 
      AND a.[AP AR] = 'Obligation Request' 
      {additionalWhereCondition}
    GROUP BY [Status]
    HAVING [Status] LIKE 'Posted%' OR [Status] LIKE 'Requested%' OR [Status] LIKE 'Rejected%'"

        ' Declare parameters array
        Dim parameters() As SqlParameter

        ' Determine parameters based on the conditions
        If {1, 2, 3, 4}.Contains(userDepartmentID) Then
            ' If ComboBox2 is visible and a department is selected (other than "All Departments")
            If ComboBox2.Visible AndAlso ComboBox2.SelectedItem.ToString() <> "All Departments" Then
                parameters = New SqlParameter() {New SqlParameter("@DeptName", ComboBox2.Text)} ' Use DeptName from ComboBox2
            End If
        Else
            ' If the userDepartmentID is not in {1, 2, 3, 4}, use @deptID
            parameters = New SqlParameter() {New SqlParameter("@deptID", userDepartmentID)}
        End If

        ' Execute the query and retrieve the data
        Dim dt As DataTable = funExecuteQueryImage(strQuery, parameters)

        ' Clear previous chart series
        With chrtPiechart2
            .Series.Clear()
            .Series.Add("Series2")
        End With

        ' Set up the pie chart series
        Dim series2 As Series = chrtPiechart2.Series("Series2")
        series2.ChartType = SeriesChartType.Pie

        ' Initialize totals for Posted, Requested, and Rejected
        Dim totalPosted As Decimal = 0
        Dim totalRequested As Decimal = 0
        Dim totalRejected As Decimal = 0

        ' Loop through the DataTable and group statuses
        For Each row As DataRow In dt.Rows
            ' Check the first part of the status to determine the group
            Dim status As String = row("Status").ToString()

            If status.StartsWith("Posted") Then
                totalPosted += Convert.ToDecimal(row("Total"))
            ElseIf status.StartsWith("Requested") Then
                totalRequested += Convert.ToDecimal(row("Total"))
            ElseIf status.StartsWith("Rejected") Then
                totalRejected += Convert.ToDecimal(row("Total"))
            End If
        Next

        ' Add the grouped data as pie chart data points
        series2.Points.AddXY("Posted", totalPosted)
        series2.Points.AddXY("Requested", totalRequested)
        series2.Points.AddXY("Rejected", totalRejected)

        ' Remove labels from the pie slices
        For Each point As DataPoint In series2.Points
            point.Label = "" ' No label on the slice
        Next

        ' Optionally set the legend for each slice
        For Each point As DataPoint In series2.Points
            point.LegendText = $"{point.AxisLabel}: PHP {point.YValues(0).ToString("#,##0.00")}"
        Next

        ' Set additional properties for the series
        With series2
            .SetCustomProperty("PieLabelStyle", "Disabled") ' Disable label inside slices
            .LabelFormat = "{#,##0.00}"
        End With
    End Sub

    Private Sub subgetTotalData(apARType As String, resultLabel As Label)
        ' Get the selected date range option from ComboBox3
        Dim dateRange As String
        If ComboBox3.SelectedItem Is Nothing Then
            dateRange = "Day" ' Default to 'Day' if no item is selected
        Else
            dateRange = ComboBox3.SelectedItem.ToString()
        End If

        ' Determine the date condition based on the ComboBox selection
        Dim dateCondition As String = ""
        Select Case dateRange
            Case "Year"
                dateCondition = "YEAR([Invoice Date]) = YEAR(GETDATE())"
            Case "Month"
                dateCondition = "MONTH([Invoice Date]) = MONTH(GETDATE()) AND YEAR([Invoice Date]) = YEAR(GETDATE())"
            Case "Day"
                dateCondition = "CAST([Invoice Date] AS DATE) = CAST(GETDATE() AS DATE)"
            Case Else
                dateCondition = "1 = 1"
        End Select

        ' Determine additional conditions based on department visibility and userDepartmentID
        Dim additionalWhereCondition As String = ""
        If {1, 2, 3, 4}.Contains(userDepartmentID) Then
            ComboBox4.Visible = True
        Else
            ComboBox4.Visible = False
        End If

        If ComboBox4.Visible Then
            If ComboBox4.SelectedItem IsNot Nothing Then
                If ComboBox4.SelectedItem.ToString() = "All Departments" Then
                    additionalWhereCondition = ""
                Else
                    additionalWhereCondition = $"AND d.Name = @DeptName"
                End If
            End If
        ElseIf Not {1, 2, 3, 4}.Contains(userDepartmentID) Then
            additionalWhereCondition = $"AND e.[Department ID] = @deptID"
        End If

        ' SQL query to get the sum of Total for entries with statuses starting with 'Posted' for the specified AP AR type
        Dim strQuery As String = $"
    SELECT SUM(Total) AS TotalSum 
    FROM [Transaction Table] a
    INNER JOIN Employee e ON a.[Requested By] = e.ID
    INNER JOIN Department d ON e.[Department ID] = d.ID
    WHERE {dateCondition}
      AND a.[AP AR] = @ApARType
      AND a.[Status] LIKE 'Posted%' 
      {additionalWhereCondition}"

        ' Define individual SqlParameter objects
        Dim paramApARType As New SqlParameter("@ApARType", apARType)
        Dim paramDeptName As SqlParameter = Nothing
        Dim paramDeptID As SqlParameter = Nothing

        If {1, 2, 3, 4}.Contains(userDepartmentID) AndAlso ComboBox4.Visible AndAlso ComboBox4.SelectedItem.ToString() <> "All Departments" Then
            paramDeptName = New SqlParameter("@DeptName", ComboBox4.Text)
        ElseIf Not {1, 2, 3, 4}.Contains(userDepartmentID) Then
            paramDeptID = New SqlParameter("@deptID", userDepartmentID)
        End If

        ' Execute the query with parameters
        Dim dt As DataTable = funExecuteQueryImage(strQuery, {paramApARType, paramDeptName, paramDeptID}.Where(Function(p) p IsNot Nothing).ToArray())

        ' Update the result label with the total
        If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)("TotalSum")) Then
            resultLabel.Text = $"PHP {Convert.ToDecimal(dt.Rows(0)("TotalSum")).ToString("#,##0.00")}"
        Else
            resultLabel.Text = "PHP 0.00"
        End If
    End Sub

End Class