Imports System.Data.SqlClient
Imports System.Windows.Forms.DataVisualization.Charting


Public Class frmBudgetDashboard
    Dim strSQL As String
    Dim dt As DataTable
    Private Sub frmBudgetDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        subComboBoxLoad("Name", "Department", ComboBox2)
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

        End If
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        subloadBudgetList()
    End Sub
    Private Sub subloadBudgetList()
        ' Declare the additional where condition
        Dim additionalWhereCondition As String = ""

        ' Logic for setting ComboBox2 visibility based on userDepartmentID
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
                    additionalWhereCondition = $"WHERE d.Name = @DeptName" ' Use department name for filter
                End If
            End If
        ElseIf Not {1, 2, 3, 4}.Contains(userDepartmentID) Then
            additionalWhereCondition = $"WHERE b.[Department ID] = @deptID" ' Apply department condition based on userDepartmentID
        End If

        ' SQL query to get the total for each status (Posted, Requested, Rejected) based on the date condition
        Dim strQuery As String = $"
    SELECT b.ID, b.Name, b.Appropriation, b.Supplemental, b.Transfer, b.PreEncumbrance, b.Encumbrance, b.Charges, b.[Department ID], d.Name As [Department] 
    FROM Budget b
    INNER JOIN Department d ON b.[Department ID] = d.ID
     {additionalWhereCondition}"

        ' Define parameters for the query
        Dim parameters As SqlParameter()

        ' Add parameters based on the ComboBox selection or userDepartmentID
        If ComboBox2.Visible AndAlso ComboBox2.SelectedItem IsNot Nothing Then
            If ComboBox2.SelectedItem.ToString() <> "All Departments" Then
                parameters = New SqlParameter() {New SqlParameter("@DeptName", ComboBox2.SelectedItem.ToString())}
            End If
        Else
            parameters = New SqlParameter() {New SqlParameter("@deptID", userDepartmentID)}
        End If

        ' Execute query and load data into DataGridView (dgList)
        Dim dt As DataTable = funExecuteQueryImage(strQuery, parameters)
        dgList.DataSource = dt
        subArrangeGrid()
    End Sub
    Private Sub subArrangeGrid()
        With dgList
            .Columns("ID").Visible = False
            .Columns("Appropriation").Visible = False
            .Columns("Supplemental").Visible = False
            .Columns("Transfer").Visible = False
            .Columns("PreEncumbrance").Visible = False
            .Columns("Encumbrance").Visible = False
            .Columns("Department ID").Visible = False
            .Columns("Charges").Visible = False
        End With
    End Sub
    Private Sub dgList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgList.CurrentCellChanged
        subDataGridViewCellClick()
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            Dim selectedRow As DataGridViewRow = dgList.CurrentRow

            ' Retrieve the values from the selected row
            Dim budgID As String = selectedRow.Cells("ID").Value
            Dim appropriation As Decimal = Convert.ToDecimal(selectedRow.Cells("Appropriation").Value)
            Dim supplemental As Decimal = Convert.ToDecimal(selectedRow.Cells("Supplemental").Value)
            Dim transfer As Decimal = Convert.ToDecimal(selectedRow.Cells("Transfer").Value)
            Dim charges As Decimal = Convert.ToDecimal(selectedRow.Cells("Charges").Value)
            Dim preEncumbrance As Decimal = Convert.ToDecimal(selectedRow.Cells("PreEncumbrance").Value)
            Dim encumbrance As Decimal = Convert.ToDecimal(selectedRow.Cells("Encumbrance").Value)

            ' Calculate the Budget Amount (Appropriation + Supplemental + Transfer - Charges)
            Dim budgetAmount As Decimal = appropriation + supplemental + transfer - charges

            ' Update Chart1 (Budget Amount vs Charges)
            UpdateChart1(budgetAmount, charges)

            ' Update Chart2 (PreEncumbrance, Encumbrance, and Charges)
            UpdateChart2(preEncumbrance, encumbrance, charges)
            populateTransaction(budgID)
        End If
    End Sub
    Private Sub populateTransaction(BID As String)
        Dim bring As String = "Select [AP AR], Total From [Transaction Table] Where [Budget ID] = @ID And [AP AR] IN ('Allotment Release Order', 'Budget Supplemental', 'Budget Transfer') "
        Dim parameters As SqlParameter() = {New SqlParameter("@ID", BID)}


        Dim ddt As DataTable = funExecuteQueryImage(bring, parameters)

        DataGridView1.DataSource = ddt
    End Sub

    Private Sub UpdateChart1(budgetAmount As Decimal, charges As Decimal)
        ' Clear previous chart series
        With Chart1
            .Series.Clear()
            .Series.Add("Series3")
        End With

        ' Define the series to be used for the chart
        Dim series3 As Series = Chart1.Series("Series3")
        series3.ChartType = SeriesChartType.Pie

        ' Add data points without labels on the pie slices
        series3.Points.AddXY("Budget Amount", budgetAmount)
        series3.Points.AddXY("Charges", charges)

        ' Disable labels inside the pie slices
        series3.SetCustomProperty("PieLabelStyle", "Disabled")
        series3.LabelFormat = "{#,##0.00}"

        ' Set legend text for each data point
        series3.Points(0).LegendText = $"Budget Amount : PHP {budgetAmount.ToString("#,##0.00")}"
        series3.Points(1).LegendText = $"Charges : PHP {charges.ToString("#,##0.00")}"

        ' Set additional chart properties as needed
        series3.IsValueShownAsLabel = False ' Do not show values on pie slices
    End Sub
    Private Sub UpdateChart2(preEncumbrance As Decimal, encumbrance As Decimal, charges As Decimal)
        ' Clear previous chart series
        Chart2.Series.Clear()
        Chart2.Series.Add("Encumbrance vs Charges")

        ' Define the series to be used for the chart
        Dim series2 As Series = Chart2.Series("Encumbrance vs Charges")
        series2.ChartType = SeriesChartType.Pie

        ' Add data points (PreEncumbrance, Encumbrance, and Charges) without labels on the pie slices
        series2.Points.AddXY("PreEncumbrance", preEncumbrance)
        series2.Points.AddXY("Encumbrance", encumbrance)
        series2.Points.AddXY("Charges", charges)

        ' Disable labels inside the pie slices
        series2.SetCustomProperty("PieLabelStyle", "Disabled")
        series2.LabelFormat = "{#,##0.00}"

        ' Set the legend text for each data point with its value formatted
        series2.Points(0).LegendText = $"PreEncumbrance : PHP {preEncumbrance.ToString("#,##0.00")}"
        series2.Points(1).LegendText = $"Encumbrance : PHP {encumbrance.ToString("#,##0.00")}"
        series2.Points(2).LegendText = $"Charges : PHP {charges.ToString("#,##0.00")}"

        ' Set additional chart properties as needed
        series2.IsValueShownAsLabel = False ' Do not show values on pie slices
    End Sub



End Class