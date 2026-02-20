Imports System.Data.SqlClient
Imports System.Reflection
Imports System.Runtime.CompilerServices.RuntimeHelpers
Imports System.Runtime.InteropServices.ComTypes
Imports System.Xml
Public Class frmChequeVoucher
    Dim strSQL, strSQLupdate As String
    Dim dt, dtMain As DataTable
    Public customerID, varLink, vendorID, EmployeeID, BankID As String
    Dim dtItemList As DataTable
    Dim dtTaxList As DataTable
    Dim dtTaxable As DataTable
    Dim dtAccumulated As New DataTable()
    Dim LinkID As String
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 3
    Dim strTable As String = "[Transaction Table]"
    Dim varID, varLinkID, varStatus, varAPAR, varRequestedBy, varVendorID, varInvoiceNumber, varTaxableSales, varTotal, varBankID, varBank As String
    Dim varReceivedPaymentBy, varCredit, varDebit, varDocumentType, varVendor, varEmployee, varCheckNumber As String
    Dim varInvoiceDate, varBillingDueDate As Object
    Dim doccurrentNumber As String
    Private Sub frmChequeVoucher_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0
        subFormLoad()
        dgList.ForeColor = Color.Black
        dgTaxList.ForeColor = Color.Black
        dgvSearchFields.ForeColor = Color.Black
    End Sub
    Private Sub subComboBoxLoadforTotal(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
        Dim columnMapping As New Dictionary(Of String, String)()
        Dim idparam As String = ""
        Try
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & " FROM [" & strDatabaseTable & "] WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim idValue As String = dt.Rows(i)(strDatabaseID).ToString()
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()

                    If Not cbxParam.Items.Contains(columnValue) Then
                        cbxParam.Items.Add(columnValue)
                    End If


                    columnMapping(columnValue) = idValue
                Next


                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                    txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())

                End If
            End If
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim cbx As ComboBox = DirectCast(sender, ComboBox)
                                                          Dim selectedValue As String = cbx.SelectedItem.ToString()

                                                          If columnMapping.ContainsKey(selectedValue) Then
                                                              txtDisplay.Text = columnMapping(selectedValue)
                                                          Else

                                                              txtDisplay.Text = ""
                                                          End If
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub subArrangeGrid()
        With dgList
            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("Requested By").Visible = False
            .Columns("AP AR").Visible = False
            .Columns("Vendor ID").Visible = False
            .Columns("Taxable Sale").Visible = False
            .Columns("Bank ID").Visible = False
            .Columns("Credit").Visible = False
            .Columns("Debit").Visible = False
            .Columns("Document Type").Visible = False
            .Columns("Received Payment By").Visible = False
            .Columns("Total").Visible = False
            .Columns("Employee").Visible = False
            .Columns("Bank").Visible = False
        End With
    End Sub
    Private Sub subDataGridViewLoad()

        Dim parameters() As SqlParameter
        strSQL = "SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Requested By], a.[Invoice Date], " &
         "a.[Vendor ID], a.[Invoice Number], a.[Taxable Sale], a.[Billing Due Date], " &
         "a.[Total], a.[Bank ID], a.[Received Payment By], a.Credit, a.Debit, a.[Check Number], " &
         "b.Name AS 'Document Type', c.Name AS 'Vendor', " &
         "z.[Branch Code] + ', - ' + z.[Branch] AS 'Bank', " &
         "f.[First Name] + ', ' + f.[Middle Name] + ', ' + f.[Last Name] AS 'Employee' " &
         "FROM [Transaction Table] AS a " &
         "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
         "INNER JOIN [Vendor] AS c ON a.[Vendor ID] = c.ID " &
         "INNER JOIN [Bank] AS z ON a.[Bank ID] = z.ID " &
         "INNER JOIN [Employee] AS f ON a.[Requested By] = f.ID " &
         "WHERE a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%'"
        parameters = {
                New SqlParameter("@condition", "Check Voucher")
                }
        dtMain = funExecuteQueryImage(strSQL, parameters)
        boolDataGridViewCellClick = False
        dgList.DataSource = dtMain
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()
        If dtMain.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub
    Private Sub dgList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            varID = dgList.Item("ID", dgList.CurrentRow.Index).Value.ToString()
            varLinkID = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()
            varLink = varLinkID
            varStatus = dgList.Item("Status", dgList.CurrentRow.Index).Value.ToString()
            varAPAR = dgList.Item("AP AR", dgList.CurrentRow.Index).Value.ToString()
            varRequestedBy = dgList.Item("Requested By", dgList.CurrentRow.Index).Value.ToString()
            varInvoiceDate = dgList.Item("Invoice Date", dgList.CurrentRow.Index).Value.ToString()
            varVendorID = dgList.Item("Vendor ID", dgList.CurrentRow.Index).Value.ToString()
            vendorID = varVendorID
            varInvoiceNumber = dgList.Item("Invoice Number", dgList.CurrentRow.Index).Value.ToString()
            varTaxableSales = dgList.Item("Taxable Sale", dgList.CurrentRow.Index).Value.ToString()
            varBillingDueDate = dgList.Item("Billing Due Date", dgList.CurrentRow.Index).Value.ToString()
            varTotal = dgList.Item("Total", dgList.CurrentRow.Index).Value.ToString()
            varBankID = dgList.Item("Bank ID", dgList.CurrentRow.Index).Value.ToString()
            varBank = dgList.Item("Bank", dgList.CurrentRow.Index).Value.ToString()
            varReceivedPaymentBy = dgList.Item("Received Payment By", dgList.CurrentRow.Index).Value.ToString()
            varCredit = dgList.Item("Credit", dgList.CurrentRow.Index).Value.ToString()
            varDebit = dgList.Item("Debit", dgList.CurrentRow.Index).Value.ToString()
            varDocumentType = dgList.Item("Document Type", dgList.CurrentRow.Index).Value.ToString()
            varVendor = dgList.Item("Vendor", dgList.CurrentRow.Index).Value.ToString()
            varEmployee = dgList.Item("Employee", dgList.CurrentRow.Index).Value.ToString()
            varCheckNumber = dgList.Item("Check Number", dgList.CurrentRow.Index).Value.ToString()

            txtVendor.Text = varVendor
            txtNumber.Text = varInvoiceNumber
            dtpInvoiceDate.Value = varInvoiceDate
            dtpPaymentDue.Value = varBillingDueDate
            txtBank.Text = varBank
            txtCheckNum.Text = varCheckNumber
            txtReceivedPaymentBy.Text = varReceivedPaymentBy
            txtEmployee.Text = varEmployee
            transactionDataGridView()

        End If
    End Sub
    Private Sub subFormLoad()
        subComboBoxLoadforTotal("ID", "Name", "Budget", cbxChargeAccount, txtBudgetID)
        subComboBoxLoadforTotal("ID", "Name", "Budget", ComboBox1, txtAccountID)
        subDataGridViewLoad()
        subArrangeGrid()
        transactionDataGridView()
        subTransactionArrangeGrid()
        panelVoucher.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()


    End Sub

    Private Sub LoadDocument()
        Try

            strSQL = "Select Prefix, [Current Number], Suffix From [Document Type] Where Active = 1 AND ID = @Name "
            Dim parameters() As SqlParameter = {
            New SqlParameter("@Name", 4)
            }
            dt = funExecuteQueryImage(strSQL, parameters)
            Dim part1 As String = dt(0)("Prefix").ToString
            Dim part2 As String = dt(0)("Current Number").ToString + 1
            Dim part3 As String = dt(0)("Suffix").ToString
            Dim concatenatedString As String = $"{part1}-{part2}-{part3}"
            doccurrentNumber = part2
            txtNumber.Text = concatenatedString

        Catch ex As Exception

        End Try
    End Sub
    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub
    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles btnPayable.Click
        dialogPayable.condition = "Payable"
        dialogPayable.strForm = "Check"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()

    End Sub
    Private Sub btnVendor_Click(sender As Object, e As EventArgs) Handles btnVendor.Click
        dialogPayable.condition = "Vendor"
        dialogPayable.strForm = "Check"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()

    End Sub
    Private Sub ToolStripButton8_Click(sender As Object, e As EventArgs) Handles ToolStripButton8.Click
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "Check"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub
    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        dialogPayable.condition = "Bank"
        dialogPayable.strForm = "Check"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub
    Private Sub subTransactionArrangeGrid()
        With dgvSearchFields


            .Columns("ID").Visible = True
            .Columns("Link ID").Visible = True

            .Columns("Invoice Number").Visible = True
                .Columns("Invoice Number").ReadOnly = True
                .Columns("Total").Visible = True
                .Columns("Total").HeaderText = "Amount"
                .Columns("Total").ReadOnly = True
                .Columns("Remarks").Visible = True
                .Columns("Remarks").ReadOnly = False


        End With
    End Sub
    Private Sub transactionDataGridView()

        If dtMain.Rows.Count > 0 Then
            Dim parameters() As SqlParameter
            strSQL = "Select Distinct a.ID, a.[Link ID], a.[Voucher Link], a.[Invoice Number], a.[Charge Account ID], a.[Second Account ID], a.Remarks, a.[Sub-Total] As 'Total' " &
             "From [Transaction Items] As a " &
             "Where a.[Link ID] = @ID "
            parameters = {
                New SqlParameter("@ID", varLink)
            }
            dtItemList = funExecuteQueryImage(strSQL, parameters)



            dgvSearchFields.DataSource = dtItemList
            dgvSearchFields.Columns("Remarks").ReadOnly = False

        Else

            Dim parameters() As SqlParameter
            strSQL = "Select Distinct a.ID, a.[Link ID],a.[Voucher Link], a.[Invoice Number], a.[Charge Account ID], a.[Second Account ID], a.Remarks, a.[Sub-Total] As 'Total' " &
             "From [Transaction Items] As a " &
             "Where a.[Link ID] = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtItemList = funExecuteQueryImage(strSQL, parameters)



            dgvSearchFields.DataSource = dtItemList
            dgvSearchFields.Columns("Remarks").ReadOnly = False
        End If



    End Sub
    Public Sub LoadCommunityTaxCertificateVendor(vendorID As Integer)
        strSQL = "Select Name From Vendor Where Active = 1 And ID = @ID "

        Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", vendorID)
        }
        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then
            txtVendor.Text = dt(0)("Name").ToString()

        End If
    End Sub
    Public Sub LoadCommunityTaxCertificateBank(bankID As Integer)
        strSQL = "Select [Branch Code], Branch From Bank Where Active = 1 And ID = @ID "

        Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", bankID)
        }
        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then


            Dim name As String = dt(0)("Branch Code").ToString()
            Dim branch As String = dt(0)("Branch").ToString()
            txtBank.Text = $"{name}, - {branch}"
        End If
    End Sub
    Public Sub LoadCommunityTaxCertificateEmployee(customerID As Integer)
        strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, a.Birthday " &
                 "FROM Employee AS a " &
                 "WHERE a.ID = @ID "
        Dim parameters() As SqlParameter = {
    New SqlParameter("@ID", customerID)
    }

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)
        Dim row As DataRow = dt.Rows(0)
        Dim fullName As String = row("First Name") & ", " & row("Middle Name") & ", " & row("Last Name")
        Dim tin As String = row("TIN").ToString()
        Dim birthdate As DateTime = DateTime.Parse(row("Birthday").ToString())
        Dim formattedBirthdate As String = birthdate.ToString("yyyy-MM-dd")
        txtEmployee.Text = $"{fullName} - {tin}  -  {formattedBirthdate}"


    End Sub
    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
    ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub
    Private Sub ClearDataGridViewRows(dgv As DataGridView)
        ' Check if the DataGridView has a data source
        If dgv.DataSource IsNot Nothing Then
            ' Handle different types of data sources
            If TypeOf dgv.DataSource Is DataTable Then
                ' DataGridView is bound to a DataTable
                Dim dataTable As DataTable = DirectCast(dgv.DataSource, DataTable)
                If dataTable IsNot Nothing Then
                    dataTable.Clear()
                End If
            ElseIf TypeOf dgv.DataSource Is BindingSource Then
                ' DataGridView is bound to a BindingSource
                Dim bindingSource As BindingSource = DirectCast(dgv.DataSource, BindingSource)
                If bindingSource IsNot Nothing Then
                    Dim dataTable As DataTable = DirectCast(bindingSource.DataSource, DataTable)
                    If dataTable IsNot Nothing Then
                        dataTable.Clear()
                    End If
                End If
            ElseIf TypeOf dgv.DataSource Is IList Then
                ' DataGridView is bound to a generic list or other collection
                Dim list As IList = DirectCast(dgv.DataSource, IList)
                If list IsNot Nothing Then
                    list.Clear()
                    dgv.DataSource = Nothing
                    dgv.DataSource = list
                End If
            End If
        Else
            ' DataGridView is not bound to a data source, clear rows directly
            dgv.Rows.Clear()
        End If
    End Sub
    Private Sub clearFields()
        txtVendor.Text = ""
        txtNumber.Text = ""
        txtTotalTaxableAmount.Text = ""
        txtTotalAmount.Text = ""
        txtBank.Text = ""
        txtCheckNum.Text = ""
        txtReceivedPaymentBy.Text = ""
        txtEmployee.Text = ""
    End Sub
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            txtSearch.Text = ""
            lngDataGridIndex = 0
            clearFields()
            ClearDataGridViewRows(dgvSearchFields)
            ClearDataGridViewRows(dgTaxList)
            clearFields()
            LoadDocument()
            subButtonEnable(False, False, False, True, True)
            panelVoucher.Enabled = True
            gbList.Enabled = False

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            panelVoucher.Enabled = True
            gbList.Enabled = False

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Public Sub LoadCommunityTaxCertificateData(customerID As Integer)
        If dtMain.Rows.Count > 0 Then
            strSQL = "Select a.ID, a.[Link ID], a.[Invoice Number], a.Total " &
     "From [Transaction Table] As a " &
     "Where a.Active = 1 AND a.ID = @ID "


            Dim parameters() As SqlParameter = {
                New SqlParameter("@ID", customerID),
                    New SqlParameter("@Type", "Accounts Payable")
            }
            Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)
            If dt.Rows.Count > 0 Then

                Dim ID As String = dt(0)("ID").ToString()
                Dim VoucherLink As String = dt(0)("Link ID").ToString()
                LinkID = dt(0)("Link ID").ToString()
                Dim InvoiceNumber As String = dt(0)("Invoice Number").ToString()
                Dim Total As Decimal = Convert.ToDecimal(dt.Rows(0)("Total"))
                Dim remarks As String = "Add Remarks"
                Dim chargeAccountID = txtAccountID.Text
                Dim secondAccountID = txtBudgetID.Text
                dtItemList.Rows.Add(ID, LinkID, VoucherLink, InvoiceNumber, chargeAccountID, secondAccountID, remarks, Total)

            End If
            dgvSearchFields.DataSource = dtItemList

        Else

            strSQL = "Select a.ID, a.[Link ID], a.[Invoice Number], a.Total " &
                 "From [Transaction Table] As a " &
                 "Where a.Active = 1 AND a.ID = @ID "


            Dim parameters() As SqlParameter = {
                New SqlParameter("@ID", customerID),
                    New SqlParameter("@Type", "Accounts Payable")
            }
            Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)
            If dt.Rows.Count > 0 Then

                Dim ID As String = dt(0)("ID").ToString()
                Dim VoucherLink As String = dt(0)("Link ID").ToString()
                LinkID = dt(0)("Link ID").ToString()
                Dim InvoiceNumber As String = dt(0)("Invoice Number").ToString()
                Dim Total As Decimal = Convert.ToDecimal(dt.Rows(0)("Total"))
                Dim remarks As String = "Add Remarks"
                Dim chargeAccountID = txtAccountID.Text
                Dim secondAccountID = txtBudgetID.Text
                dtItemList.Rows.Add(ID, LinkID, VoucherLink, InvoiceNumber, chargeAccountID, secondAccountID, remarks, Total)

            End If
            dgvSearchFields.DataSource = dtItemList
            computeTaxes()
        End If
    End Sub
    Private Sub computeTaxes()
        ' Initialize or clear the accumulated DataTable
        Debug.WriteLine("Initializing dtAccumulated.")
        dtAccumulated = New DataTable()
        dtAccumulated.Columns.Add("Tax Name", GetType(String))
        dtAccumulated.Columns.Add("Tax Rate", GetType(Decimal))
        dtAccumulated.Columns.Add("Total Withheld Amount", GetType(Decimal))
        Debug.WriteLine("Columns added to dtAccumulated: " & String.Join(", ", dtAccumulated.Columns.Cast(Of DataColumn).Select(Function(c) c.ColumnName)))

        For Each dgvRow As DataGridViewRow In dgvSearchFields.Rows
            ' Skip rows that are not DataGridViewRow (e.g., new row or invalid row)
            If dgvRow.IsNewRow Then Continue For

            Dim voucherLink As String = If(dgvRow.Cells("Voucher Link").Value, "").ToString()

            Dim parameters() As SqlParameter = {
            New SqlParameter("@LinkID", voucherLink)
        }

            Dim strSQL As String = "SELECT 
                                a.[Tax Name], a.[Tax Rate], 
                                a.[EWT Rate], SUM(a.[EWT]) AS [EWT Total],
                                SUM(a.[Withheld Amount]) AS [Total Withheld Amount]
                            FROM 
                                [Transaction Items] AS a
                            WHERE 
                                a.[Link ID] = @LinkID
                            GROUP BY 
                                a.[Tax Name], a.[Tax Rate], a.[EWT Rate]"

            dtTaxList = funExecuteQueryImage(strSQL, parameters)

            Dim parametersTaxable() As SqlParameter = {
        New SqlParameter("@LinkID", voucherLink)
    }

            Dim taxable As String = "SELECT SUM([Sub-Total Vat Ex]) As 'Taxable Amount' FROM [Transaction Items] As a WHERE [Link ID] = @LinkID GROUP BY [Link ID]"
            dtTaxable = funExecuteQueryImage(taxable, parametersTaxable)

            ' Ensure dtTaxable is not null or empty
            If dtTaxable IsNot Nothing AndAlso dtTaxable.Rows.Count > 0 Then
                txtTotalTaxableAmount.Text = Convert.ToDecimal(dtTaxable(0)("Taxable Amount")).ToString("N2")
            Else
                txtTotalTaxableAmount.Text = "0.00"
            End If

            ' Check if dtTaxList is correctly populated
            If dtTaxList IsNot Nothing AndAlso dtTaxList.Columns.Contains("Tax Name") AndAlso dtTaxList.Rows.Count > 0 Then
                For Each taxRow As DataRow In dtTaxList.Rows
                    ' Regular Tax
                    Dim taxName As String = If(taxRow("Tax Name"), "").ToString()
                    Dim taxRate As Decimal = If(IsDBNull(taxRow("Tax Rate")), 0D, Convert.ToDecimal(taxRow("Tax Rate")))
                    Dim withheld As Decimal = If(IsDBNull(taxRow("Total Withheld Amount")), 0D, Convert.ToDecimal(taxRow("Total Withheld Amount")))

                    ' Escape single quotes in the tax name
                    Dim escapedTaxName As String = taxName.Replace("'", "''")

                    ' Find if the tax name with the same rate already exists in dtAccumulated
                    Dim existingRows As DataRow() = dtAccumulated.Select($"[Tax Name] = '{escapedTaxName}' AND [Tax Rate] = {taxRate}")
                    If existingRows.Length > 0 Then
                        ' Update the existing row
                        existingRows(0)("Total Withheld Amount") = Convert.ToDecimal(existingRows(0)("Total Withheld Amount")) + withheld
                    Else
                        ' Add a new row if the tax name with the same rate does not exist
                        dtAccumulated.Rows.Add(taxName, taxRate, withheld)
                    End If

                    ' Expanded Withholding Tax (EWT)
                    Dim ewtRate As Decimal = If(IsDBNull(taxRow("EWT Rate")), 0D, Convert.ToDecimal(taxRow("EWT Rate")))
                    Dim ewtTotal As Decimal = If(IsDBNull(taxRow("EWT Total")), 0D, Convert.ToDecimal(taxRow("EWT Total")))

                    If ewtRate > 0 Then
                        ' Find if the "Expanded Withholding Tax" with the same rate already exists in dtAccumulated
                        Dim existingEwtRows As DataRow() = dtAccumulated.Select($"[Tax Name] = 'Expanded Withholding Tax' AND [Tax Rate] = {ewtRate}")
                        If existingEwtRows.Length > 0 Then
                            ' Update the existing row
                            existingEwtRows(0)("Total Withheld Amount") = Convert.ToDecimal(existingEwtRows(0)("Total Withheld Amount")) + ewtTotal
                        Else
                            ' Add a new row for "Expanded Withholding Tax"
                            dtAccumulated.Rows.Add("Expanded Withholding Tax", ewtRate, ewtTotal)
                        End If
                    End If
                Next
            End If
        Next

        dgTaxList.DataSource = dtAccumulated
        dgTaxList.Refresh()
    End Sub



    Private Function funBalance() As Boolean
        Dim total As Decimal
        Dim totalAmount As Decimal

        ' Try to parse txtTotal.Text as a decimal
        If Not Decimal.TryParse(txtTotal.Text, total) Then
            ' Handle the error if parsing fails
            Return False
        End If

        ' Remove any commas from txtTotalAmount.Text and then parse it as a decimal
        Dim totalAmountText As String = txtTotalAmount.Text.Replace(",", "")
        If Not Decimal.TryParse(totalAmountText, totalAmount) Then
            ' Handle the error if parsing fails
            Return False
        End If

        ' Compare the parsed values
        If total <> totalAmount Then
            Return False
        Else
            Return True
        End If
    End Function
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim UniqueID As String = funGenerateUniqueID()

        If String.IsNullOrEmpty(txtVendor.Text) Or
            String.IsNullOrEmpty(txtNumber.Text) Or
            String.IsNullOrEmpty(txtTotal.Text) Or
            String.IsNullOrEmpty(txtBank.Text) Or
            String.IsNullOrEmpty(txtCheckNum.Text) Or
            String.IsNullOrEmpty(txtReceivedPaymentBy.Text) Or
            String.IsNullOrEmpty(txtEmployee.Text) Then
            MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim transaction As SqlTransaction = Nothing
       

        Try
            ' Confirm saving data
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                transaction = connectionSQL.BeginTransaction()

                Dim refID As String = ""
                Dim dt As DataTable

                If boolAdd Then
                    ' Check if TIN already exists
                    ' Your logic for checking existing TIN goes here
                    ' If TIN exists, show a message and exit the sub
                    ' MessageBox.Show("Record with the specified TIN already exists.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Exit Sub
                End If

                If boolAdd Then
                    ' Generate new Link ID
                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")

                    ' Insert new record
                    Dim communityHeaderInsert As String = "INSERT INTO " & strTable & " ([Document Type ID], [Link ID], [AP AR], [Vendor ID], [Invoice Number], [Invoice Date], " &
                                      "[Billing Due Date], Total, [VAT Excluded Price], [Bank ID], [Check Number], [Received Payment By], [Requested By], " &
                                      "Status, Active, [Created By], [Created Date], Credit, Debit, [Amount in Words]) " &
                                      "VALUES (4, @LinkID, @APAR, @VendorID, @InvoiceNumber, @InvoiceDate, @PaymentDue, @Total, @TotalTaxableSales, " &
                                      "@BankID, @CheckNumber, @ReceivedPaymentBy, @RequestBy, @Status, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @AmountinWords )"


                    Dim communityHeaderParameters As SqlParameter() = {
    New SqlParameter("@LinkID", refID),
    New SqlParameter("@APAR", "Check Voucher"),
    New SqlParameter("@VendorID", vendorID),
    New SqlParameter("@InvoiceNumber", txtNumber.Text),
    New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
    New SqlParameter("@PaymentDue", dtpPaymentDue.Value),
    New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
    New SqlParameter("@TotalTaxableSales", Decimal.Parse(txtTotalTaxableAmount.Text)),
    New SqlParameter("@BankID", BankID),
    New SqlParameter("@CheckNumber", txtCheckNum.Text),
    New SqlParameter("@ReceivedPaymentBy", txtReceivedPaymentBy.Text),
    New SqlParameter("@RequestBy", EmployeeID),
    New SqlParameter("@Status", "Requested"),
    New SqlParameter("@CreatedBy", strUser),
    New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
    New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
    New SqlParameter("@AmountinWords", txtWords.Text)
}


                    If Not funExecuteNoneQueryTransaction(communityHeaderInsert, communityHeaderParameters, transaction) Then
                        Throw New Exception("Failed to insert New record.")
                    End If
                    Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
                    Dim docuCurrentNumberParameters As SqlParameter() = {
                    New SqlParameter("@Name", 4),
                    New SqlParameter("@currentnumber", doccurrentNumber)
                    }
                    If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                        Throw New Exception("Failed")
                    End If
                Else
                    ' Update existing record
                    refID = varLink

                    Dim communityHeadUpdate As String = "UPDATE " & strTable & " SET " &
                                      "[Vendor ID] = @VendorID, " &
                                      "[Invoice Number] = @InvoiceNumber, " &
                                      "[Invoice Date] = @InvoiceDate, " &
                                      "[Billing Due Date] = @PaymentDue, " &
                                      "Total = @Total, " &
                                      "[Taxable Sale] = @TotalTaxableSales, " &
                                      "[Bank ID] = @BankID, " &
                                      "[Check Number] = @CheckNumber, " &
                                      "[Received Payment By] = @ReceivedPaymentBy, " &
                                      "[Requested By] = @RequestBy, " &
                                      "[Modify By] = @CreatedBy, " &
                                      "[Modify Date] = GETDATE(), " &
                                      "Credit = @Credit, " &
                                      "Debit = @Debit " &
                                      "[Amount in Words] = @AmountinWords " &
                               "WHERE [ID] = @ID"

                    Dim communityHeaderParametersUpdate As SqlParameter() = {
    New SqlParameter("@VendorID", vendorID),
    New SqlParameter("@InvoiceNumber", txtNumber.Text),
    New SqlParameter("@InvoiceDate", dtpInvoiceDate),
    New SqlParameter("@PaymentDue", dtpPaymentDue),
    New SqlParameter("@Total", txtTotal.Text),
    New SqlParameter("@TotalTaxableSales", txtTotalTaxableAmount.Text),
    New SqlParameter("@BankID", BankID),
    New SqlParameter("@CheckNumber", txtCheckNum.Text),
    New SqlParameter("@ReceivedPaymentBy", txtReceivedPaymentBy.Text),
    New SqlParameter("@RequestBy", EmployeeID),
    New SqlParameter("@CreatedBy", strUser),
    New SqlParameter("@Credit", txtTotal.Text),
    New SqlParameter("@Debit", txtTotal.Text),
     New SqlParameter("@AmountinWords", txtWords.Text),
              New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
}


                    If Not funExecuteNoneQueryTransaction(communityHeadUpdate, communityHeaderParametersUpdate, transaction) Then
                        Throw New Exception("Failed to update existing record.")
                    End If

                    ' Delete existing transaction items (if necessary)
                    Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
                    Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                    funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction)
                End If

                ' Insert new transaction items
                For Each row As DataGridViewRow In dgvSearchFields.Rows
                    If Not row.IsNewRow Then

                        Dim invoiceNumber As String = row.Cells("Invoice Number").Value.ToString()
                        Dim voucherLink As String = row.Cells("Voucher Link").Value.ToString()
                        Dim chargeAccountID As String = txtBudgetID.Text
                        Dim secondAccountID As String = txtAccountID.Text
                        Dim Total As Decimal = Decimal.Parse(row.Cells("Total").Value.ToString())
                        Dim credit As Decimal = Decimal.Parse(row.Cells("Total").Value.ToString())
                        Dim debit As Decimal = Decimal.Parse(row.Cells("Total").Value.ToString())
                        Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] (UniqueID, [Invoice Number], [Link ID], [Voucher Link], [Charge Account ID], [Second Account ID], [Sub-Total], [Active], [Created By], [Created Date], Credit, Debit) " &
                                                                      "VALUES (@UniqueID, @InvoiceNumber, @LinkID, @VoucherLink, @ChargeAccountID, @SecondAccountID, @SubTotalTaxInc, 1, @CreatedBy, GETDATE(), @Credit, @Debit)"

                        Dim transactionItemsParameters As SqlParameter() = {
                            New SqlParameter("@UniqueID", UniqueID),
                            New SqlParameter("@LinkID", refID),
                            New SqlParameter("@VoucherLink", voucherLink),
                            New SqlParameter("@InvoiceNumber", invoiceNumber),
                            New SqlParameter("@ChargeAccountID", chargeAccountID),
                             New SqlParameter("@SecondAccountID", secondAccountID),
                            New SqlParameter("@SubTotalTaxInc", Total),
                            New SqlParameter("@CreatedBy", strUser),
                            New SqlParameter("@Credit", credit),
                            New SqlParameter("@Debit", debit)
                        }

                        If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Items] table.")
                        End If
                    End If
                Next

                ' Commit the transaction
                transaction.Commit()
                connectionSQL.Close()
                subFormLoad()
                MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            ' Rollback the transaction in case of error
            If transaction IsNot Nothing Then
                transaction.Rollback()
            End If
            MessageBox.Show("An error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the connection
            If connectionSQL.State = ConnectionState.Open Then
                connectionSQL.Close()
            End If
        End Try

    End Sub
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long
        If boolDataGridViewCellClick Then
            Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = @ParamText)"
            Using cmd As New SqlCommand(query, transaction.Connection, transaction)
                cmd.Parameters.AddWithValue("@ParamText", cbxParam.Text)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Return reader.GetInt64(0)
                    Else
                        Throw New Exception("ID not found.")
                    End If
                End Using
            End Using
        Else
            Return 0
        End If
    End Function
    Private Sub dgItemList_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles dgvSearchFields.RowsAdded
        computeTaxes()
        txtTotal.Text = CalculateTotal().ToString("N2")
    End Sub
    'Private Sub dgItemList_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles dgvSearchFields.RowsRemoved
    '    computeTaxes()
    '    txtTotal.Text = CalculateTotal()
    'End Sub
    Private Function CalculateTotal() As Decimal
        Dim Total As Decimal = 0
        Dim totalTaxableAmount As Decimal = 0
        Dim totalAmount As Decimal = 0
        Dim amountdue As Decimal = 0

        Try
            ' Calculate total from dtItemList
            For Each row As DataRow In dtItemList.Rows
                If row.RowState <> DataRowState.Deleted Then
                    Dim SubTotal As Decimal = Convert.ToDecimal(row("Total"))
                    Total += SubTotal
                End If
            Next

            ' Calculate totals from dgTaxList
            For Each dgRow As DataRow In dtAccumulated.Rows
                If dgRow.RowState <> DataRowState.Deleted Then
                    'Dim SubTotalExclusive As Decimal = Convert.ToDecimal(dgRow("Total Vat Exclusive"))
                    'totalTaxableAmount += SubTotalExclusive

                    Dim SubTotalInclusive As Decimal = Convert.ToDecimal(dgRow("Total Withheld Amount"))
                    totalAmount += SubTotalInclusive
                End If
            Next

            ' Update text boxes with the calculated totals
            'txtTotalTaxableAmount.Text = totalTaxableAmount.ToString("N2")
            txtTotalAmount.Text = totalAmount.ToString("N2")
            amountdue = Total + totalAmount
        Catch ex As Exception
            ' Handle exceptions as needed
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try

        Return amountdue
    End Function
    Private Sub txtAmountPaid_TextChanged(sender As Object, e As EventArgs) Handles txtTotal.TextChanged
        ConvertAmountToWords()
    End Sub
    Private Sub ConvertAmountToWords()
        Dim amountPaid As Decimal
        If Decimal.TryParse(txtTotal.Text, amountPaid) Then
            txtWords.Text = NumberToWords(amountPaid)
        Else
            txtWords.Text = String.Empty
        End If
    End Sub

    Private Function NumberToWords(amount As Decimal) As String
        Dim integerPart As Long = Math.Floor(amount)
        Dim decimalPart As Integer = Math.Round((amount - integerPart) * 100)

        Dim words As String = ConvertIntegerToWords(integerPart) & " pesos"

        If decimalPart > 0 Then
            words &= " and " & ConvertIntegerToWords(decimalPart) & " centavos"
        End If

        Return words
    End Function

    Private Function ConvertIntegerToWords(number As Long) As String
        Dim words As String = String.Empty

        If number = 0 Then
            Return "zero"
        End If

        If number < 0 Then
            Return "minus " & ConvertIntegerToWords(Math.Abs(number))
        End If

        Dim unitsMap() As String = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"}
        Dim tensMap() As String = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"}

        If (number \ 1000000000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000000000) & " trillion "
            number = number Mod 1000000000000
        End If

        If (number \ 1000000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000000) & " billion "
            number = number Mod 1000000000
        End If

        If (number \ 1000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000) & " million "
            number = number Mod 1000000
        End If

        If (number \ 1000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000) & " thousand "
            number = number Mod 1000
        End If

        If (number \ 100) > 0 Then
            words &= ConvertIntegerToWords(number \ 100) & " hundred "
            number = number Mod 100
        End If

        If number > 0 Then
            If words <> String.Empty Then
                words &= "and "
            End If

            If number < 20 Then
                words &= unitsMap(number)
            Else
                words &= tensMap(number \ 10)
                If (number Mod 10) > 0 Then
                    words &= "-" & unitsMap(number Mod 10)
                End If
            End If
        End If

        Return words
    End Function

    Private Sub txtVendor_TextChanged(sender As Object, e As EventArgs) Handles txtVendor.TextChanged
        If txtVendor.Text = "" Then
            btnPayable.Visible = False
        Else
            btnPayable.Visible = True
        End If


    End Sub
End Class