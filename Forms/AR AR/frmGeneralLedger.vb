Imports CrystalDecisions.Shared
Imports Microsoft.Office.Interop
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices

Public Class frmGeneralLedger
    Dim lngAccessID As Long = 52
    Dim strSQL As String

    Dim dt As DataTable
    Private Sub frmGeneralLedger_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        Dim resourcesManager = ResourceManager.GetInstance()

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch


        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        subComboBoxLoad("Name", "Funds", cbxFunds)
        subComboBoxLoadAcc("Account Code", "Chart of Accounts", cbxAccountCode)
        subComboBoxLoadAcc("Name", "Chart of Accounts", cbxAccountTitle)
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
    Private Sub subComboBoxLoadAcc(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.Items.Add("All Accounts")
            ' cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Function funGetAccount(cbxParam As ComboBox)
        If cbxParam.Text = "All Accounts" Then
            Return "%"
        Else
            Return cbxParam.Text
        End If

    End Function
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        subTriggerButtonPrint()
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
    Public Sub subTriggerButtonPrint()

        Dim strStoredProcedure() As String = {"SP_GeneralLedger"}
        Dim strSqlParameter() As String = {"@accountCode", "@fundID", "@cutoff"}
        Dim strDataType() As String = {"NVarChar", "NVarChar", "NVarChar"}
        Dim strDataValue() As String = {
        funGetAccount(cbxAccountCode),
        funGetID("Name", "Funds", cbxFunds).ToString(),
        dtpCutOff.Value.ToString("yyyy-MM-dd")
    }

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"General_Ledger.rpt"}, "General Ledger")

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
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Prepare parameters for the stored procedure
        Dim parameters() As SqlParameter = {
            New SqlParameter("@accountCode", funGetAccount(cbxAccountCode)),
            New SqlParameter("@fundID", funGetID("Name", "Funds", cbxFunds).ToString()),
            New SqlParameter("@cutoff", dtpCutOff.Value.ToString("yyyy-MM-dd"))
        }

        ' Execute the stored procedure and retrieve the results into a DataTable
        Dim dtMain As DataTable = funExecuteQueryImage("EXEC SP_GeneralLedger @accountCode, @fundID, @cutoff", parameters)

        ' Bind the DataTable to the DataGridView
        dgList.DataSource = dtMain

        ' Optional: Set column headers or adjust visibility as needed
        dgList.Columns("Debit").DefaultCellStyle.Format = "N"
        dgList.Columns("Credit").DefaultCellStyle.Format = "N"
        dgList.Columns("Balance").DefaultCellStyle.Format = "N"

        ' Optionally, you could also add any additional custom formatting here
    End Sub

    Private Sub dgList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgList.CellContentClick

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub cbxFunds_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxFunds.SelectedIndexChanged

    End Sub



    Private Sub cbxAccountCode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxAccountCode.SelectedIndexChanged
        cbxAccountTitle.SelectedIndex = cbxAccountCode.SelectedIndex
    End Sub

    Private Sub cbxAccountTitle_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxAccountTitle.SelectedIndexChanged
        cbxAccountCode.SelectedIndex = cbxAccountTitle.SelectedIndex
    End Sub
End Class