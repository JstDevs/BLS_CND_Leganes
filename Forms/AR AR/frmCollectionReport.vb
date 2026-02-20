Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports CrystalDecisions.Shared
Imports Microsoft.Office.Interop
'Imports Excel = Microsoft.Office.Interop.Excel
Public Class frmCollectionReport
    Dim lngAccessID As Long = 48
    Dim strSQL As String
    Dim dt As DataTable
    Dim intCTC = 5
    Dim intMC = 19
    Dim intBC = 18
    Dim intGSI = 6
    Dim intRPT = 11
    Dim intPMT = 30

    Private Sub frmCollectionReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting

        Dim resourcesManager = ResourceManager.GetInstance()
        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

        dtpStart.CustomFormat = "MM/dd/yyyy   hh:mm:ss"
        dtpEnd.CustomFormat = "MM/dd/yyyy   hh:mm:ss"

        subComboBoxLoadNote(cbxNote)
    End Sub

    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Total", "1st Quarter", "2nd Quarter", "3rd Quarter", "Sub-Total"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        ' Prepare parameters for the stored procedure
        Dim parameters() As SqlParameter = {
            New SqlParameter("@date", dtpDaily.Value.ToString("yyyy-MM-dd")),
            New SqlParameter("@user", lngUser),
            New SqlParameter("@ctc", intCTC),
            New SqlParameter("@btc", intBC),
            New SqlParameter("@mrc", intMC),
            New SqlParameter("@gsi", intGSI),
            New SqlParameter("@rpt", intRPT),
            New SqlParameter("@pmt", intPMT)
        }

        ' Execute the stored procedure and retrieve the results into a DataTable
        Dim dtMain As DataTable = funExecuteQueryImage("EXEC SP_SummaryOfCollection_Daily @date, @user, @ctc, @btc, @mrc, @gsi, @rpt, @pmt", parameters)

        ' Bind the DataTable to the DataGridView
        dgList.DataSource = dtMain

        ' Optionally, you could also add any additional custom formatting here
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        subTriggerButtonPrintGeneralJournalDaily()
    End Sub
    Public Sub subTriggerButtonPrintGeneralJournalDaily()
        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With
        Dim strStoredProcedure() As String = {"SP_SummaryOfCollection_Daily"}
        Dim strSqlParameter() As String = {"@date", "@user", "@ctc", "@btc", "@mrc", "@gsi", "@rpt", "@pmt"}
        Dim strDataType() As String = {"Date", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar"}
        Dim strDataValue() As String = {
            dtpDaily.Value.ToString("yyyy-MM-dd"),
            lngUser,
            intCTC,
            intBC,
            intMC,
            intGSI,
            intRPT,
            intPMT
        }

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"Summary_of_Collections_Daily.rpt"}, "Daily Collection Report")

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' Check if there is data in the DataGridView
        If dgList.Rows.Count = 0 Then
            MessageBox.Show("No data to export.", "Export to Excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' Create Excel application
        Dim xlApp As New Excel.Application
        Dim xlWorkbook As Excel.Workbook = xlApp.Workbooks.Add
        Dim xlWorksheet As Excel.Worksheet = CType(xlWorkbook.Sheets(1), Excel.Worksheet)

        ' Set headers
        For col As Integer = 0 To dgList.Columns.Count - 1
            xlWorksheet.Cells(1, col + 1).Value = dgList.Columns(col).HeaderText
        Next

        ' Set data
        For row As Integer = 0 To dgList.Rows.Count - 1
            For col As Integer = 0 To dgList.Columns.Count - 1
                xlWorksheet.Cells(row + 2, col + 1).Value = dgList.Rows(row).Cells(col).Value
            Next
        Next

        ' Autofit columns
        xlWorksheet.Columns.AutoFit()

        ' Show the Excel application
        xlApp.Visible = True

        ' Release resources
        Marshal.ReleaseComObject(xlWorksheet)
        Marshal.ReleaseComObject(xlWorkbook)
        Marshal.ReleaseComObject(xlApp)
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        ' Prepare parameters for the stored procedure
        Dim parameters() As SqlParameter = {
            New SqlParameter("@month", cbxMonth.SelectedIndex + 1),
            New SqlParameter("@year", cbxMYear.Text),
            New SqlParameter("@user", lngUser),
            New SqlParameter("@ctc", intCTC),
            New SqlParameter("@btc", intBC),
            New SqlParameter("@mrc", intMC),
            New SqlParameter("@gsi", intGSI),
            New SqlParameter("@rpt", intRPT),
            New SqlParameter("@pmt", intPMT)
        }

        ' Execute the stored procedure and retrieve the results into a DataTable
        Dim dtMain As DataTable = funExecuteQueryImage("EXEC SP_SummaryOfCollection_Monthly @month, @year, @user, @ctc, @btc, @mrc, @gsi, @rpt, @pmt", parameters)

        ' Bind the DataTable to the DataGridView
        dgList.DataSource = dtMain

        ' Optionally, you could also add any additional custom formatting here
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click

        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        ' Prepare parameters for the stored procedure
        Dim parameters() As SqlParameter = {
            New SqlParameter("@quarter", cbxQuarter.SelectedIndex + 1),
            New SqlParameter("@year", cbxQYear.Text),
            New SqlParameter("@user", lngUser),
            New SqlParameter("@ctc", intCTC),
            New SqlParameter("@btc", intBC),
            New SqlParameter("@mrc", intMC),
            New SqlParameter("@gsi", intGSI),
            New SqlParameter("@rpt", intRPT),
            New SqlParameter("@pmt", intPMT)
        }

        ' Execute the stored procedure and retrieve the results into a DataTable
        Dim dtMain As DataTable = funExecuteQueryImage("EXEC SP_SummaryOfCollection_Quarterly @quarter, @year, @user, @ctc, @btc, @mrc, @gsi, @rpt, @pmt", parameters)

        ' Bind the DataTable to the DataGridView
        dgList.DataSource = dtMain

        ' Optionally, you could also add any additional custom formatting here
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        subTriggerButtonPrintGeneralJournalMonthly()
    End Sub
    Public Sub subTriggerButtonPrintGeneralJournalMonthly()

        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        Dim strStoredProcedure() As String = {"SP_SummaryOfCollection_Monthly"}
        Dim strSqlParameter() As String = {"@month", "@year", "@user", "@ctc", "@btc", "@mrc", "@gsi", "@rpt", "@pmt"}
        Dim strDataType() As String = {"NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar"}
        Dim strDataValue() As String = {
            cbxMonth.SelectedIndex + 1,
            cbxMYear.Text,
            lngUser,
            intCTC,
            intBC,
            intMC,
            intGSI,
            intRPT,
            intPMT
        }

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"Summary_of_Collections_Monthly.rpt"}, "Monthly Collection Report")

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        subTriggerButtonPrintGeneralJournalQuarterly()
    End Sub
    Public Sub subTriggerButtonPrintGeneralJournalQuarterly()
        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With
        Dim strStoredProcedure() As String = {"SP_SummaryOfCollection_Quarterly"}
        Dim strSqlParameter() As String = {"@quarter", "@year", "@user", "@ctc", "@btc", "@mrc", "@gsi", "@rpt", "@pmt"}
        Dim strDataType() As String = {"NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar"}
        Dim strDataValue() As String = {
            cbxQuarter.SelectedIndex + 1,
            cbxQYear.Text,
            lngUser,
            intCTC,
            intBC,
            intMC,
            intGSI,
            intRPT,
            intPMT
        }

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"Summary_of_Collections_Quarterly.rpt"}, "Quarterly Collection Report")

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' Check if there is data in the DataGridView
        If dgList.Rows.Count = 0 Then
            MessageBox.Show("No data to export.", "Export to Excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' Create Excel application
        Dim xlApp As New Excel.Application
        Dim xlWorkbook As Excel.Workbook = xlApp.Workbooks.Add
        Dim xlWorksheet As Excel.Worksheet = CType(xlWorkbook.Sheets(1), Excel.Worksheet)

        ' Set headers
        For col As Integer = 0 To dgList.Columns.Count - 1
            xlWorksheet.Cells(1, col + 1).Value = dgList.Columns(col).HeaderText
        Next

        ' Set data
        For row As Integer = 0 To dgList.Rows.Count - 1
            For col As Integer = 0 To dgList.Columns.Count - 1
                xlWorksheet.Cells(row + 2, col + 1).Value = dgList.Rows(row).Cells(col).Value
            Next
        Next

        ' Autofit columns
        xlWorksheet.Columns.AutoFit()

        ' Show the Excel application
        xlApp.Visible = True

        ' Release resources
        Marshal.ReleaseComObject(xlWorksheet)
        Marshal.ReleaseComObject(xlWorkbook)
        Marshal.ReleaseComObject(xlApp)
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        ' Check if there is data in the DataGridView
        If dgList.Rows.Count = 0 Then
            MessageBox.Show("No data to export.", "Export to Excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' Create Excel application
        Dim xlApp As New Excel.Application
        Dim xlWorkbook As Excel.Workbook = xlApp.Workbooks.Add
        Dim xlWorksheet As Excel.Worksheet = CType(xlWorkbook.Sheets(1), Excel.Worksheet)

        ' Set headers
        For col As Integer = 0 To dgList.Columns.Count - 1
            xlWorksheet.Cells(1, col + 1).Value = dgList.Columns(col).HeaderText
        Next

        ' Set data
        For row As Integer = 0 To dgList.Rows.Count - 1
            For col As Integer = 0 To dgList.Columns.Count - 1
                xlWorksheet.Cells(row + 2, col + 1).Value = dgList.Rows(row).Cells(col).Value
            Next
        Next

        ' Autofit columns
        xlWorksheet.Columns.AutoFit()

        ' Show the Excel application
        xlApp.Visible = True

        ' Release resources
        Marshal.ReleaseComObject(xlWorksheet)
        Marshal.ReleaseComObject(xlWorkbook)
        Marshal.ReleaseComObject(xlApp)
    End Sub
    Private Sub subPrint(strStoredProcedure() As String, strSqlParameter() As String, strDataType() As String, strDataValue() As String, strReport() As String, strFormText As String)
        Try

            Dim connection As SqlConnection = New SqlConnection(strConnection)

            Dim CommandSQL As New SqlCommand
            CommandSQL.Connection = connection
            CommandSQL.CommandText = strStoredProcedure(0)
            CommandSQL.CommandType = CommandType.StoredProcedure

            Dim SqlParam As SqlParameter
            Dim solutionPath As String = GetSolutionDirectory()

            For x = 0 To strSqlParameter.Length - 1
                Select Case strDataType(x)
                    Case "BigInt"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.BigInt)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDbl(strDataValue(x))

                    Case "Int"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Int)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CInt(strDataValue(x))

                    Case "Date"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Date)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDate(strDataValue(x))

                    Case "DateTime"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.DateTime)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDate(strDataValue(x))

                    Case "Boolean"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Bit)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CBool(strDataValue(x))

                    Case "UniqueIdentifier"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.UniqueIdentifier)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = Guid.Parse(strDataValue(x))

                    Case "Decimal"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Decimal)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDec(strDataValue(x))

                    Case "Numeric"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Decimal)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDec(strDataValue(x))

                    Case "VarChar"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.VarChar)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = strDataValue(x)

                    Case "NVarChar"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.NVarChar)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = strDataValue(x)
                End Select

            Next

            Dim MyDA As New SqlDataAdapter
            MyDA.SelectCommand = CommandSQL

            Dim MyDataTable As New DataTable
            MyDA.Fill(MyDataTable)

            Dim rptDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            rptDocument.Load(Application.StartupPath & "\Reports\" & strReport(0))
            rptDocument.SetDatabaseLogon(strSqlUser, strSqlPassword, strSqlServer, strSqlDatabase)
            rptDocument.SetDataSource(MyDataTable)


            Dim parameterFields As New ParameterFields()
            Dim parameterField As New ParameterField()
            Dim parameterDiscreteValue As New ParameterDiscreteValue()

            frmReport.CrystalReportViewer1.ReportSource = rptDocument
            frmReport.CrystalReportViewer1.Refresh()
            frmReport.Text = strFormText
            frmReport.ShowDialog()
            frmReport.CrystalReportViewer1.ShowPrintButton = True
            frmReport.CrystalReportViewer1.ShowExportButton = True

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click

        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        ' Prepare parameters for the stored procedure
        Dim parameters() As SqlParameter = {
            New SqlParameter("@startdate", dtpStart.Value.ToString("yyyy-MM-dd")),
            New SqlParameter("@enddate", dtpEnd.Value.ToString("yyyy-MM-dd")),
            New SqlParameter("@user", userEmployeeID),
            New SqlParameter("@note", funGetIDNote(cbxNote)),
            New SqlParameter("@ctc", intCTC),
            New SqlParameter("@btc", intBC),
            New SqlParameter("@mrc", intMC),
            New SqlParameter("@gsi", intGSI),
            New SqlParameter("@rpt", intRPT),
            New SqlParameter("@pmt", intPMT)
        }

        ' Execute the stored procedure and retrieve the results into a DataTable
        Dim dtMain As DataTable = funExecuteQueryImage("EXEC SP_SummaryOfCollection_Flexible @startdate, @enddate, @user, @note, @ctc, @btc, @mrc, @gsi, @rpt, @pmt", parameters)

        ' Bind the DataTable to the DataGridView
        dgList.DataSource = dtMain

        ' Optionally, you could also add any additional custom formatting here
    End Sub
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As String
        strSQL = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)("ID")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function

    Private Function funGetIDNote(cbxParam As ComboBox) As String
        strSQL = "SELECT ID FROM [Employee] WHERE (CONCAT([First Name], ' ', LEFT([Middle Name], 1), '. ', [Last Name]) = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)("ID")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function
    Private Sub subComboBoxLoadNote(cbxParam As ComboBox)
        strSQL = "SELECT CONCAT([First Name], ' ', LEFT([Middle Name], 1), '. ', [Last Name]) AS Name FROM Employee WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)("Name") & "")
            Next
        End If
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        subTriggerButtonPrintGeneralJournalFlexible()
    End Sub

    Public Sub subTriggerButtonPrintGeneralJournalFlexible()
        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With
        Dim strStoredProcedure() As String = {"SP_SummaryOfCollection_Flexible"}
        Dim strSqlParameter() As String = {"@startdate", "@enddate", "@user", "@note", "@ctc", "@btc", "@mrc", "@gsi", "@rpt", "@pmt"}
        Dim strDataType() As String = {"NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar", "NVarChar"}
        Dim strDataValue() As String = {
            dtpStart.Value.ToString("yyyy-MM-dd"),
            dtpEnd.Value.ToString("yyyy-MM-dd"),
            userEmployeeID,
            funGetIDNote(cbxNote),
            intCTC,
            intBC,
            intMC,
            intGSI,
            intRPT,
            intPMT
        }

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"Summary_of_Collections_Flexible.rpt"}, "Flexible Collection Report")

    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        ' Check if there is data in the DataGridView
        If dgList.Rows.Count = 0 Then
            MessageBox.Show("No data to export.", "Export to Excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' Create Excel application
        Dim xlApp As New Excel.Application
        Dim xlWorkbook As Excel.Workbook = xlApp.Workbooks.Add
        Dim xlWorksheet As Excel.Worksheet = CType(xlWorkbook.Sheets(1), Excel.Worksheet)

        ' Set headers
        For col As Integer = 0 To dgList.Columns.Count - 1
            xlWorksheet.Cells(1, col + 1).Value = dgList.Columns(col).HeaderText
        Next

        ' Set data
        For row As Integer = 0 To dgList.Rows.Count - 1
            For col As Integer = 0 To dgList.Columns.Count - 1
                xlWorksheet.Cells(row + 2, col + 1).Value = dgList.Rows(row).Cells(col).Value
            Next
        Next

        ' Autofit columns
        xlWorksheet.Columns.AutoFit()

        ' Show the Excel application
        xlApp.Visible = True

        ' Release resources
        Marshal.ReleaseComObject(xlWorksheet)
        Marshal.ReleaseComObject(xlWorkbook)
        Marshal.ReleaseComObject(xlApp)
    End Sub

    Private Sub cbxCTC_CheckedChanged(sender As Object, e As EventArgs) Handles cbxCTC.CheckedChanged
        intCTC = 0
        If cbxCTC.Checked Then
            intCTC = 5
        End If
    End Sub

    Private Sub cbxMarriage_CheckedChanged(sender As Object, e As EventArgs) Handles cbxMarriage.CheckedChanged
        intMC = 0
        If cbxMarriage.Checked Then
            intMC = 19
        End If
    End Sub

    Private Sub cbxBurial_CheckedChanged(sender As Object, e As EventArgs) Handles cbxBurial.CheckedChanged
        intBC = 0
        If cbxBurial.Checked Then
            intBC = 18
        End If
    End Sub

    Private Sub cbxGeneral_CheckedChanged(sender As Object, e As EventArgs) Handles cbxGeneral.CheckedChanged
        intGSI = 0
        If cbxGeneral.Checked Then
            intGSI = 6
        End If
    End Sub

    Private Sub cbxRPT_CheckedChanged(sender As Object, e As EventArgs) Handles cbxRPT.CheckedChanged
        intRPT = 0
        If cbxRPT.Checked Then
            intRPT = 11
        End If
    End Sub

    Private Sub cbxTicket_CheckedChanged(sender As Object, e As EventArgs) Handles cbxTicket.CheckedChanged
        intPMT = 0
        If cbxTicket.Checked Then
            intPMT = 30
        End If
    End Sub
End Class