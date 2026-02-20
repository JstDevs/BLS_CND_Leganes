Imports System.Windows.Forms.DataVisualization.Charting

Public Class frmCollectionDashboard
    Private Sub frmCollectionDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadPieChartData(chrtPiechart1, "Series2", "Burial Receipt")
        loadPieChartData(chrtPiechart2, "Series2", "Marriage Receipt")
        loadPieChartData(chrtPiechart3, "Series2", "Official Receipt")
        loadVerticalBarChartData(chrtPiechart4, "Series2", "Community Tax Certificate")
        ComboBox1.Text = "Day"
        getTotal()
    End Sub
    Private Sub loadPieChartData(chart As Chart, seriesName As String, receiptType As String)
        ' Clear and set up the chart series
        With chart
            .Series.Clear()
            .Series.Add(seriesName)
        End With

        ' SQL query to get data for the specified receipt type
        Dim strQuery As String = $"
        SELECT CAST([Invoice Date] AS DATE) AS Date, SUM(Total) AS Total 
        FROM [Transaction Table] 
        WHERE [AP AR] = '{receiptType}' 
          AND Status = 'Posted' 
          AND [Invoice Date] >= DATEADD(DAY, -5, GETDATE()) 
        GROUP BY CAST([Invoice Date] AS DATE)
        ORDER BY Date"

        Dim dt As DataTable = funExecuteQuery(strQuery)

        ' Configure the series for the pie chart
        Dim series As Series = chart.Series(seriesName)
        series.ChartType = SeriesChartType.Pie

        ' Add data points to the series
        For Each row As DataRow In dt.Rows
            Dim dateLabel As String = CDate(row("Date")).ToString("yyyy-MM-dd")
            Dim totalValue As Decimal = Convert.ToDecimal(row("Total"))

            ' Create a DataPoint with date and total, and add it to the series
            Dim dataPoint As New DataPoint()
            dataPoint.SetValueXY(dateLabel, totalValue)

            ' Label to display both date and total value
            dataPoint.Label = $"{dateLabel}: PHP {totalValue.ToString("#,##0.00")}"

            series.Points.Add(dataPoint)
        Next

        ' Set additional properties for the series
        With series
            .SetCustomProperty("PieLabelStyle", "Inside") ' Position labels inside the slices
            .LabelFormat = "{#,##0.00}"
        End With
    End Sub

    Private Sub getBurialData()
        ' Load data for each chart
        loadPieChartData(chrtPiechart1, "Series2", "Burial Receipt")
        loadPieChartData(chrtPiechart2, "Series2", "Marriage Receipt")
        loadPieChartData(chrtPiechart3, "Series2", "Official Receipt")
        loadVerticalBarChartData(chrtPiechart4, "Series2", "Community Tax Certificate")
    End Sub

    Private Sub getTotal()
        Dim burialTotal As Decimal = 0
        Dim marriageTotal As Decimal = 0
        Dim generalTotal As Decimal = 0
        Dim cedulaTotal As Decimal = 0
        Dim Total As Decimal = 0

        ' Determine the date range based on ComboBox1 selection
        Dim dateCondition As String = ""
        Select Case ComboBox1.SelectedItem.ToString()
            Case "Year"
                dateCondition = "YEAR([Invoice Date]) = YEAR(GETDATE())"
            Case "Month"
                dateCondition = "YEAR([Invoice Date]) = YEAR(GETDATE()) AND MONTH([Invoice Date]) = MONTH(GETDATE())"
            Case "Day"
                dateCondition = "[Invoice Date] = CAST(GETDATE() AS DATE)"
        End Select

        ' Queries for each AP AR type
        Dim queryBurial As String = $"
        SELECT SUM(Total) AS Total 
        FROM [Transaction Table] 
        WHERE [AP AR] = 'Burial Receipt' 
          AND Status = 'Posted' 
          AND {dateCondition}"

        Dim queryMarriage As String = $"
        SELECT SUM(Total) AS Total 
        FROM [Transaction Table] 
        WHERE [AP AR] = 'Marriage Receipt' 
          AND Status = 'Posted' 
          AND {dateCondition}"

        Dim queryGeneral As String = $"
        SELECT SUM(Total) AS Total 
        FROM [Transaction Table] 
        WHERE [AP AR] = 'Official Receipt' 
          AND Status = 'Posted' 
          AND {dateCondition}"

        Dim queryCedula As String = $"
        SELECT SUM(Total) AS Total 
        FROM [Transaction Table] 
        WHERE [AP AR] = 'Community Tax Certificate' 
          AND Status = 'Posted' 
          AND {dateCondition}"

        ' Execute each query and update the respective totals
        Dim dtBurial As DataTable = funExecuteQuery(queryBurial)
        Dim dtMarriage As DataTable = funExecuteQuery(queryMarriage)
        Dim dtGeneral As DataTable = funExecuteQuery(queryGeneral)
        Dim dtCedula As DataTable = funExecuteQuery(queryCedula)

        If dtBurial.Rows.Count > 0 AndAlso Not IsDBNull(dtBurial.Rows(0)("Total")) Then
            burialTotal = Convert.ToDecimal(dtBurial.Rows(0)("Total"))
        End If

        If dtMarriage.Rows.Count > 0 AndAlso Not IsDBNull(dtMarriage.Rows(0)("Total")) Then
            marriageTotal = Convert.ToDecimal(dtMarriage.Rows(0)("Total"))
        End If

        If dtGeneral.Rows.Count > 0 AndAlso Not IsDBNull(dtGeneral.Rows(0)("Total")) Then
            generalTotal = Convert.ToDecimal(dtGeneral.Rows(0)("Total"))
        End If

        If dtCedula.Rows.Count > 0 AndAlso Not IsDBNull(dtCedula.Rows(0)("Total")) Then
            cedulaTotal = Convert.ToDecimal(dtCedula.Rows(0)("Total"))
        End If
        Total = burialTotal + marriageTotal + generalTotal + cedulaTotal

        ' Display the results in respective labels with PHP prefix
        lblBurialTotal.Text = "PHP " & burialTotal.ToString("#,##0.00")
        lblMarriageTotal.Text = "PHP " & marriageTotal.ToString("#,##0.00")
        lblGeneralTotal.Text = "PHP " & generalTotal.ToString("#,##0.00")
        lblCedula.Text = "PHP " & cedulaTotal.ToString("#,##0.00")
        lblTotal.Text = "PHP " & Total.ToString("#,##0.00")
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        getTotal()
    End Sub
    Private Sub loadVerticalBarChartData(chart As Chart, seriesName As String, receiptType As String)
        ' Clear and set up the chart series
        chart.Series.Clear()

        ' Create a new series with the specified name and add it to the chart
        Dim series As New Series(seriesName)
        series.ChartType = SeriesChartType.Column ' This creates a vertical bar chart

        ' Add the series to the chart
        chart.Series.Add(series)

        ' SQL query to get data for the specified receipt type
        Dim strQuery As String = $"
    SELECT CAST([Invoice Date] AS DATE) AS Date, SUM(Total) AS Total 
    FROM [Transaction Table] 
    WHERE [AP AR] = '{receiptType}' 
      AND Status = 'Posted' 
      AND [Invoice Date] >= DATEADD(DAY, -5, GETDATE()) 
    GROUP BY CAST([Invoice Date] AS DATE)
    ORDER BY Date"

        Dim dt As DataTable = funExecuteQuery(strQuery)

        ' Add data points to the series
        For Each row As DataRow In dt.Rows
            Dim dateLabel As String = CDate(row("Date")).ToString("yyyy-MM-dd")
            Dim totalValue As Decimal = Convert.ToDecimal(row("Total"))

            ' Add the data point to the series with the date and the total value
            series.Points.AddXY(dateLabel, totalValue)
        Next

        ' Set additional properties for the series
        With series
            .IsValueShownAsLabel = True ' Display the value as a label on top of the bar
            .LabelFormat = "{#,##0.00}"  ' Format the label value as currency
            .BorderWidth = 2 ' Set the border width of the bars
        End With
    End Sub



End Class