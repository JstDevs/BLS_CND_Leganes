Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports CrystalDecisions.Shared
Imports Microsoft.Office.Interop
'Imports Excel = Microsoft.Office.Interop.Excel
Public Class frmCheckCashJournal
    Dim lngAccessID As Long = 48
    Dim strSQL As String
    Dim dt As DataTable

    Public Property PrintThe As String
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim modeOfPaymentValue As String

        ' Check which mode of payment is selected and set the mode of payment value
        If RBCash.Checked Then
            modeOfPaymentValue = "Cash"
        ElseIf RBCheck.Checked Then
            modeOfPaymentValue = "Check"
        Else
            MessageBox.Show("Please select a payment mode.")
            Exit Sub
        End If

        ' Prepare the parameters for the stored procedure
        Dim parameters() As SqlParameter = {
        New SqlParameter("@startDate", dtpFrom.Value.ToString("yyyy-MM-dd")),
        New SqlParameter("@endDate", dtpTo.Value.ToString("yyyy-MM-dd")),
        New SqlParameter("@fundID", funGetID("Name", "Funds", cbxFunds)),
        New SqlParameter("@modeOfPayment", modeOfPaymentValue)
    }

        ' Call the stored procedure and retrieve the data into a DataTable
        Dim dtMain As DataTable = funExecuteQueryImage("EXEC SP_DisbursementJournal @startDate, @endDate, @fundID, @modeOfPayment", parameters)

        ' Create a display DataTable for binding to the DataGridView
        Dim displayTable As New DataTable()
        displayTable.Columns.Add("Date", GetType(DateTime))
        displayTable.Columns.Add("Check No.", GetType(String))
        displayTable.Columns.Add("Voucher No.", GetType(String))
        displayTable.Columns.Add("JEV No.", GetType(String))
        displayTable.Columns.Add("Claimant", GetType(String))
        displayTable.Columns.Add("Account Code", GetType(String))
        displayTable.Columns.Add("Debit", GetType(Decimal))
        displayTable.Columns.Add("Credit", GetType(Decimal))

        ' Variables for grouping and totaling
        Dim currentClaimant As String = ""
        Dim totalDebit As Decimal = 0
        Dim totalCredit As Decimal = 0

        ' Process rows and handle grouping by Claimant
        For i As Integer = 0 To dtMain.Rows.Count - 1
            Dim row As DataRow = dtMain.Rows(i)
            Dim newRow As DataRow = displayTable.NewRow()

            ' Check if this is the first row or a new group
            If i = 0 OrElse row("Claimant").ToString() <> currentClaimant Then
                ' Update the claimant
                currentClaimant = row("Claimant").ToString()
                newRow("Date") = row("Date")
                newRow("Check No.") = If(modeOfPaymentValue = "Check", row("Check No."), DBNull.Value)
                newRow("Voucher No.") = row("Voucher No.")
                newRow("JEV No.") = row("JEV No.")
                newRow("Claimant") = currentClaimant
                newRow("Account Code") = row("Account Code")
                newRow("Debit") = row("Debit")
                newRow("Credit") = row("Credit")
            Else
                ' Blank out repeating fields for subsequent rows in the same group
                newRow("Date") = DBNull.Value
                newRow("Check No.") = DBNull.Value
                newRow("Voucher No.") = DBNull.Value
                newRow("JEV No.") = DBNull.Value
                newRow("Claimant") = DBNull.Value
                newRow("Account Code") = row("Account Code")
                newRow("Debit") = row("Debit")
                newRow("Credit") = row("Credit")
            End If

            displayTable.Rows.Add(newRow)

            ' Accumulate totals
            'totalDebit += CDec(row("Debit"))
            'totalCredit += CDec(row("Credit"))
            totalDebit += If(IsDBNull(row("Debit")), 0D, CDec(row("Debit")))
            totalCredit += If(IsDBNull(row("Credit")), 0D, CDec(row("Credit")))

            ' Check if this is the last row or the next row is a different claimant
            If i = dtMain.Rows.Count - 1 OrElse dtMain.Rows(i + 1)("Claimant").ToString() <> currentClaimant Then
                ' Add total row
                Dim totalRow As DataRow = displayTable.NewRow()
                totalRow("Account Code") = "Grand Total"
                totalRow("Debit") = totalDebit
                totalRow("Credit") = totalCredit
                displayTable.Rows.Add(totalRow)

                ' Reset totals
                totalDebit = 0
                totalCredit = 0
            End If
        Next

        ' Bind the display table to the DataGridView
        dgList.DataSource = displayTable
        If modeOfPaymentValue = "Cash" AndAlso displayTable.Columns.Contains("Check No.") Then
            dgList.Columns("Check No.").Visible = False
        End If
    End Sub
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As String
        strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)("ID")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function

    Private Sub frmCheckCashJournal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting

        Dim resourcesManager = ResourceManager.GetInstance()
        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch


        subComboBoxLoad("Name", "Funds", cbxFunds)
        dgList.ForeColor = Color.Black

        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With


    End Sub

    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Debit", "Credit"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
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

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        subTriggerButtonPrint()
    End Sub
    Public Sub subTriggerButtonPrint()

        ' Prepare parameters for the stored procedure
        Dim strStoredProcedure() As String = {"SP_DisbursementJournal"}
        Dim strSqlParameter() As String = {"@modeOfPayment", "@startDate", "@endDate", "@fundID"}
        Dim strDataType() As String = {"NVarChar", "DateTime", "DateTime", "NVarChar"}


        Dim modeOfPayment As String
        If RBCash.Checked Then
            modeOfPayment = "Cash"
        ElseIf RBCheck.Checked Then
            modeOfPayment = "Check"
        Else
            MessageBox.Show("Please select a payment mode.")
            Return
        End If

        ' Prepare the parameter values for the stored procedure
        Dim strDataValue() As String = {
        modeOfPayment,  ' The selected mode of payment
        dtpFrom.Value.ToString("yyyy-MM-dd"),  ' Start date
        dtpTo.Value.ToString("yyyy-MM-dd"),    ' End date
        funGetID("Name", "Funds", cbxFunds).ToString() ' Fund ID as string
    }

        ' Call the subPrint method with the parameters
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {If(RBCash.Checked, "Cash_Disbursement_Journal.rpt", "Check_Disbursement_Journal.rpt")}, "frmCheckCashJournal")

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