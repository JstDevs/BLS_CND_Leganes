Imports CrystalDecisions.Shared
Imports Microsoft.Office.Interop
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices

Public Class frmBudgetReport
    Dim lngAccessID As Long = 60
    Dim strSQL As String
    Dim dt As DataTable
    Private Sub frmBudgetReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting

        Dim resourcesManager = ResourceManager.GetInstance()

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

        subComboBoxLoad("Name", "Funds", cbxFunds)
        subComboBoxLoadfis("Name", "[Fiscal Year]", cbxFiscalYear)
        subComboBoxLoadfis("Name", "[Department]", cbxDepartment)

        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        dgList.ForeColor = Color.Black
    End Sub
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.Items.Add("All Funds")
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub subComboBoxLoadfis(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Public Sub subTriggerButtonPrint()

        Dim strStoredProcedure() As String = {"SP_SAAOB"}
        Dim strSqlParameter() As String = {"@fundID", "@fiscalYear"}
        Dim strDataType() As String = {"NVarChar", "NVarChar"}
        Dim strDataValue() As String = {
            funGetID("Name", "Funds", cbxFunds).ToString(),
            funGetID("Name", "[Fiscal Year]", cbxFiscalYear).ToString()
        }

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"Statement of Appropriations, Allotments, Obligations, Disbursements and Balances.rpt"}, "SAAOB")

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

    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As String
        strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & funReplace(cbxParam.Text) & "')"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)("ID")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function

    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Appropriated", "Appropriation Balance", "Adjustments", "Allotments", "Obligations", "Allotment Balance"}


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
        ' Prepare parameters for the stored procedure
        Dim parameters() As SqlParameter = {
            New SqlParameter("@startDate", dtpStartDate.Value.ToString("yyyy-MM-dd")),
            New SqlParameter("@endDate", dtpEndDate.Value.ToString("yyyy-MM-dd")),
            New SqlParameter("@depID", funGetID("Name", "Department", cbxDepartment).ToString()),
            New SqlParameter("@fiscalYear", funGetID("Name", "[Fiscal Year]", cbxFiscalYear).ToString()),
            New SqlParameter("@fundID", funGetID("Name", "Funds", cbxFunds).ToString())
        }

        ' Call the stored procedure and retrieve the data into a DataTable
        Dim dtMain As DataTable = funExecuteQueryImage("EXEC display_BudgetReport @startDate, @endDate, @depID, @fiscalYear, @fundID", parameters)

        ' Bind the DataTable to the DataGridView
        dgList.DataSource = dtMain


    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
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
End Class