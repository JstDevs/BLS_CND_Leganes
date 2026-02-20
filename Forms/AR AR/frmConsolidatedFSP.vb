Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports CrystalDecisions.Shared
Imports Microsoft.Office.Interop

Public Class frmConsolidatedFSP
    Private Sub frmConsolidatedFSP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        Dim resourcesManager = ResourceManager.GetInstance()

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        'subDate()

        subComboBoxLoad("Name", "[Fiscal Year]", cbxCurrent)
        subComboBoxLoad("Name", "[Fiscal Year]", cbxNonCurrent)
        subComboBoxLoadFund("Name", "[Funds]", cbxFund)
        subComboBoxLoadFund("CONCAT([First Name], ' ', LEFT([Middle Name], 1), '. ', [Last Name])", "[Employee]", cbxApprover)
        dgList.ForeColor = Color.Black
    End Sub
    Private Sub subDate()


        'nudYear.Minimum = 1900
        'nudYear.Maximum = DateTime.Now.Year - 1
        'nudYear.Value = DateTime.Now.Year - 1


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If cbxCurrent.Text = cbxNonCurrent.Text Then
            MessageBox.Show("Current and Non Current Fiscal Year must not be the same ! ! !")
        Else

            ' Prepare parameters for the stored procedure
            Dim parameters() As SqlParameter = {
                New SqlParameter("@currentYear", funGetID("Name", "[Fiscal Year]", cbxCurrent)),
                New SqlParameter("@nonCurrentYear", funGetID("Name", "[Fiscal Year]", cbxNonCurrent)),
                New SqlParameter("@dateFrom", dtpFrom.Value),
                New SqlParameter("@dateTo", dtpTo.Value),
                New SqlParameter("@fund", funGetID("Name", "[Funds]", cbxFund)),
                New SqlParameter("@approver", funGetIDApp("Name", "[Employee]", cbxApprover))
            }

            ' Execute the stored procedure and retrieve the results into a DataTable 
            Dim dtMain As DataTable = funExecuteQueryImage("EXEC SP_FinancialPosition @currentYear, @nonCurrentYear, @dateFrom, @dateTo, @fund, @approver", parameters)

            ' Bind the DataTable to the DataGridView 
            dgList.DataSource = dtMain

            ' Ensure the DataGridView allows editing 
            dgList.ReadOnly = False ' Ensure the entire DataGridView is not read-only

            ' Make the "Note" column editable
            If dgList.Columns.Contains("Note") Then
                dgList.Columns("Note").ReadOnly = False
            End If

            dgList.Columns("Current").Visible = False
            dgList.Columns("Equity").Visible = False
            dgList.Columns("Full Name").Visible = False
            dgList.Columns("Position").Visible = False
            dgList.Columns("Year").Visible = False
            dgList.Columns("Fund").Visible = False
            dgList.Columns("Ended").Visible = False
            dgList.Columns("Municipality").Visible = False

        End If
    End Sub

    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting
        ' Check if the column is "Values" or "Comparison" and if the value is a number
        If dgList.Columns(e.ColumnIndex).Name = "Values" OrElse dgList.Columns(e.ColumnIndex).Name = "Comparison" Then
            If e.Value IsNot Nothing AndAlso IsNumeric(e.Value) Then
                e.Value = Convert.ToDecimal(e.Value).ToString("N2") ' Format with commas and two decimal places
                e.FormattingApplied = True
            End If
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'Dim notesList As New List(Of String)()


        'For Each dgRow As DataGridViewRow In dgList.Rows
        '    If Not dgRow.IsNewRow AndAlso dgRow.Cells("Notes").Value IsNot Nothing Then
        '        notesList.Add(dgRow.Cells("Notes").Value.ToString())
        '    End If
        'Next

        'Dim paramNote As String = String.Join(",", notesList)


        If cbxCurrent.Text = cbxNonCurrent.Text Then
            MessageBox.Show("Current and Non Current Fiscal Year must not be the same ! ! !")
        Else
            subTriggerButtonPrint()
        End If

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
    'Public Sub subTriggerButtonPrint(param As String)

    '    Dim strStoredProcedure() As String = {"SP_ComparisonFSP"}
    '    Dim strSqlParameter() As String = {"@Date", "@Notes"}
    '    Dim strDataType() As String = {"NVarChar", "NVarChar"}
    '    Dim strDataValue() As String = {nudYear.Value, param}

    '    subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"CFS - Comparison.rpt"}, "Consolidated Statement of Financial Position")

    'End Sub
    Public Sub subTriggerButtonPrint()

        Dim strStoredProcedure() As String = {"SP_FinancialPosition"}
        Dim strSqlParameter() As String = {"@currentYear", "@nonCurrentYear", "@dateFrom", "@dateTo", "@fund", "@approver"}
        Dim strDataType() As String = {"NVarChar", "NVarChar", "DateTime", "DateTime", "NVarChar", "NVarChar"}
        Dim strDataValue() As String = {
            funGetID("Name", "[Fiscal Year]", cbxCurrent),
            funGetID("Name", "[Fiscal Year]", cbxNonCurrent),
            dtpFrom.Value,
            dtpTo.Value,
            funGetID("Name", "[Funds]", cbxFund),
            funGetIDApp("Name", "[Employee]", cbxApprover)
        }


        'New SqlParameter("@currentYear", funGetID("Name", "[Fiscal Year]", cbxCurrent)),
        'New SqlParameter("@nonCurrentYear", funGetID("Name", "[Fiscal Year]", cbxNonCurrent)),
        'New SqlParameter("@dateFrom", dtpFrom.Value),
        'New SqlParameter("@dateTo", dtpTo.Value),
        'New SqlParameter("@fund", funGetID("Name", "[Funds]", cbxFund)),
        'New SqlParameter("@approver", funGetIDApp("Name", "[Emplpoyee]", cbxApprover))

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"FinancialPosition.rpt"}, "Consolidated Statement of Financial Position")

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
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As String
        Dim strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & funReplace(cbxParam.Text) & "')"
        Dim dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)("ID")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function
    Private Function funGetIDApp(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As String
        Dim strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (CONCAT([First Name], ' ', LEFT([Middle Name], 1), '. ', [Last Name]) LIKE N'" & funReplace(cbxParam.Text) & "')"
        Dim dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)("ID")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        Dim strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"
        Dim dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub subComboBoxLoadApp(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        Dim strSQL = "SELECT " & strDatabaseColumn & " AS Name FROM " & strDatabaseTable & " WHERE Active = 1"
        Dim dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)("Name") & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub subComboBoxLoadFund(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        Dim strSQL = "SELECT " & strDatabaseColumn & " AS Name FROM " & strDatabaseTable & " WHERE Active = 1"
        Dim dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)("Name") & "")
            Next
            cbxParam.Items.Add("All Funds")
            cbxParam.SelectedIndex = 0
        End If
    End Sub
End Class