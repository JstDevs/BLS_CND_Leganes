'Imports System.Data.SqlClient
'Imports System.IO
'Imports System.Windows.Documents

'Public Class frmAccountsReceivable
'    Dim strSQL, strSQLTotal, strSQLAttachment, varLinkID, strSQLItem As String
'    Dim dt As DataTable
'    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAttachment, boolDataGridViewCellClickItem As Boolean
'    Dim lngDataGridIndex As Long

'    Dim lngAccessID As Long = 3
'    Dim strTable As String = "[Transaction Table]"
'    Dim varName, varDepartmentID, varTotalAmount As String
'    Dim dtTotal As DataTable
'    Dim varItemID, varUnitItemID As String
'    Dim dtAttachments As DataTable
'    Dim dtItemList As DataTable
'    Dim varID, varLink, varAPAR, varDocumentType, varRequestedBy, varVendor, varReference, varPO, varDR, varBillingNumber As String
'    Dim varPaymentTerms, varApprover, varTotal, varRemarks, varStatus As String
'    Dim varRequestedDate, varBillingDate, varBillingDueDate As Object
'    Dim varItem, varChargeAccount, varQuantity, varPrice, varSubTotal, varUnit, varRemainingBalance As String
'    Dim eachtotaltaxincluded, subtotaltaxincluded, subtotaltaxexcluded As Decimal
'    Dim varCBX, varPaymentType, varIDID, varCustomer, varInvoiceNumber, varBillingAddress, varShippingAddress, varPaymentMethod, varAmountReceived As String
'    Dim doccurrentNumber As String
'    Dim varTotalCredit, varTotalDebit As Decimal
'    Dim withheld, ewt, vat, ewtrate, subtotal, credit, debit, discount, amountdue, vatex As Decimal
'    Dim totalWithheldHeader, totalEWTHeader As Decimal
'    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
'    Dim approvalText, varApprovalLink As String
'    Dim dtApproval As DataTable
'    Private Sub salesInvoice()
'        btnApprove.Visible = False
'        btnReject.Visible = False
'        Label14.Text = "Sales Invoice"
'        lblNumber.Text = "Invoice Number"
'        lblDate.Text = "Invoice Date"
'        varCBX = "Sales Invoice"
'        Label7.Text = "Billing Address"
'        Label27.Visible = True
'        txtDRNumber.Visible = True
'        labelll.Visible = True
'        cbxPaymentTerms.Visible = True
'        txtdisplaynumberstobepaid.Visible = True
'        Label6.Visible = True
'        cbxPaymentMethod.Visible = True
'        Label11.Visible = True
'        txtGrandTotal.Visible = True
'        Label5.Visible = True
'        txtAmountReceived.Visible = True
'        RadioButton1.Visible = True
'        RadioButton2.Visible = True
'        Label10.Visible = True
'        txtRemainingBalance.Visible = True
'        Label25.Visible = True
'        txtBudgetBalance.Visible = True
'        Label33.Visible = True
'        Label31.Visible = True
'        cbxChargeAccount.Visible = True
'        txtTotal.Visible = True
'        Label30.Visible = True
'        dtpPaymentDue.Visible = True
'        subServiceInvoice()
'    End Sub
'    Private Sub deliveryReceipt()
'        btnApprove.Visible = False
'        btnReject.Visible = False
'        Label14.Text = "Order Receipt / Delivery Receipt"
'        lblNumber.Text = "Delivery Receipt Number"
'        lblDate.Text = "Delivery Date"
'        varCBX = "Order Receipt / Delivery Receipt"
'        Label7.Text = "Delivery Address"
'        dtpPaymentDue.Visible = True
'        Label27.Visible = False
'        txtDRNumber.Visible = False
'        labelll.Visible = False
'        cbxPaymentTerms.Visible = False
'        txtdisplaynumberstobepaid.Visible = False
'        Label6.Visible = False
'        cbxPaymentMethod.Visible = False
'        Label11.Visible = True
'        txtGrandTotal.Visible = True
'        Label25.Visible = False
'        Label5.Visible = False
'        txtAmountReceived.Visible = False
'        RadioButton1.Visible = False
'        RadioButton2.Visible = False
'        Label10.Visible = False
'        txtRemainingBalance.Visible = False
'        txtBudgetBalance.Visible = True
'        Label33.Visible = True
'        Label31.Visible = True
'        cbxChargeAccount.Visible = True
'        txtTotal.Visible = True
'        Label30.Visible = True
'        subOrderReceipt() 'test
'    End Sub

'    Private Sub ToolStripComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ToolStripComboBox1.SelectedIndexChanged
'        Select Case ToolStripComboBox1.Text
'            Case "Sales Invoice"
'                ' Handle Invoice selection
'                salesInvoice()
'            ' Handle Credit Memo selection
'            Case "Order Receipt / Delivery Receipt"
'                ' Handle Debit Memo selection
'                deliveryReceipt()
'            Case "Service Invoice"


'            Case Else
'                ' Handle any other cases or provide default behavior
'                'HideAllControls()
'        End Select
'    End Sub

'    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
'        subServiceInvoice()
'    End Sub

'    'subdataGridViewLoadMain ********************************************************************************************************************************
'    Private Sub subdataGridViewLoadMain()

'        Dim parameters() As SqlParameter
'        Dim condition As String = ToolStripComboBox1.Text
'        Select Case ToolStripComboBox1.Text
'            Case "Sales Invoice"
'                strSQL = "SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Document Type ID], a.[Requested By], a.[Invoice Date], a.[Customer ID], a.[Customer Name], " &
' "a.[Reference Number], a.[P.O. Number], a.[D.R. Number], a.[Invoice Number], a.[Billing Due Date], a.[Billing Address], a.[Shipping Address], " &
' "a.[Payment Terms ID], a.[Payment Method ID], a.[Total], a.[Amount Received], a.[Remaining Balance], a.[Payment Type], a.[Remarks], a.Credit, a.Debit, " &
' "a.[EWT], a.[Withheld Amount], a.[Vat-Total], a.[Discounts], a.[Amount Due], a.[VAT Excluded Price], " &
' "b.Name As 'Document Type', c.Name As 'Customer', d.Name As 'Payment Terms', e.Name As 'Payment Method', " &
' "f.[First Name] + ' ' + f.[Middle Name] + ' ' + f.[Last Name] As 'Employee', a.[Approval Progress] " &
' "FROM [Transaction Table] As a " &
' "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
' "INNER JOIN [Customer] AS c ON a.[Customer ID] = c.ID " &
' "INNER JOIN [Payment Terms] AS d ON a.[Payment Terms ID] = d.ID " &
' "INNER JOIN [Payment Method] AS e ON a.[Payment Method ID] = e.ID " &
' "INNER JOIN [Employee] AS f ON a.[Requested By] = f.ID " &
' "WHERE a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%'"
'                parameters = {
'                New SqlParameter("@condition", condition)
'                }

'                dt = funExecuteQueryImage(strSQL, parameters)
'                boolDataGridViewCellClick = False
'                dgvSearchFields.DataSource = dt
'                boolDataGridViewCellClick = True
'                subDataGridViewCellClick()

'                If dt.Rows.Count > 0 Then
'                    subButtonEnable(True, True, True, False, False)
'                    'If Not dgvSearchFields.CurrentCell Is Nothing And lngDataGridIndex < dt.Rows.Count Then
'                    '    dgvSearchFields.CurrentCell = dgvSearchFields.Rows(lngDataGridIndex).Cells(2)
'                    'End If

'                Else
'                    subButtonEnable(True, False, False, False, False)
'                    ' Handle case when dtAttachments.Rows.Count <= 0
'                End If
'            Case "Order Receipt / Delivery Receipt"
'                strSQL = "SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Document Type ID], a.[Requested By], a.[Invoice Date], a.[Customer ID], a.[Customer Name], " &
'"a.[Reference Number], a.[P.O. Number], a.[Invoice Number], a.[Billing Address], a.[Shipping Address], " &
'" a.[Total], a.[Remarks], a.Credit, a.Debit, " &
'"b.Name As 'Document Type', c.Name As 'Customer', " &
'"f.[First Name] + ' ' + f.[Middle Name] + ' ' + f.[Last Name] As 'Employee', a.[Approval Progress] " &
'"FROM [Transaction Table] As a " &
'"INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
'"INNER JOIN [Customer] AS c ON a.[Customer ID] = c.ID " &
'"INNER JOIN [Employee] AS f ON a.[Requested By] = f.ID " &
'"WHERE a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%'"
'                parameters = {
'                New SqlParameter("@condition", condition)
'                }

'                dt = funExecuteQueryImage(strSQL, parameters)
'                boolDataGridViewCellClick = False
'                dgvSearchFields.DataSource = dt
'                boolDataGridViewCellClick = True
'                subDataGridViewCellClick()

'                If dt.Rows.Count > 0 Then
'                    subButtonEnable(True, True, True, False, False)
'                    'If Not dgvSearchFields.CurrentCell Is Nothing And lngDataGridIndex < dt.Rows.Count Then
'                    '    dgvSearchFields.CurrentCell = dgvSearchFields.Rows(lngDataGridIndex).Cells(2)
'                    'End If

'                Else
'                    subButtonEnable(True, False, False, False, False)
'                    ' Handle case when dtAttachments.Rows.Count <= 0
'                End If


'            Case Else

'        End Select


'    End Sub
'    Private Sub dgvSearchFields_CurrentCellChanged(ByVal sender As Object, ByVal e As EventArgs) Handles dgvSearchFields.CurrentCellChanged
'        If boolDataGridViewCellClick Then
'            subDataGridViewCellClick()
'        End If
'    End Sub
'    Private Sub salesClick()
'        If Not dgvSearchFields.CurrentCell Is Nothing AndAlso dgvSearchFields.CurrentRow IsNot Nothing Then
'            Dim row As DataGridViewRow = dgvSearchFields.CurrentRow

'            varID = row.Cells("ID").Value.ToString()
'            varLink = row.Cells("Link ID").Value.ToString()
'            varAPAR = row.Cells("AP AR").Value.ToString()
'            varDocumentType = row.Cells("Document Type").Value.ToString()
'            varRequestedBy = row.Cells("Employee").Value.ToString()
'            varRequestedDate = Convert.ToDateTime(row.Cells("Invoice Date").Value)
'            varCustomer = row.Cells("Customer").Value.ToString()
'            varReference = row.Cells("Reference Number").Value.ToString()
'            varPO = row.Cells("P.O. Number").Value.ToString()
'            varDR = row.Cells("D.R. Number").Value.ToString()
'            varInvoiceNumber = row.Cells("Invoice Number").Value.ToString()
'            varBillingDueDate = Convert.ToDateTime(row.Cells("Billing Due Date").Value)
'            varBillingAddress = row.Cells("Billing Address").Value.ToString()
'            varShippingAddress = row.Cells("Shipping Address").Value.ToString()
'            varPaymentTerms = row.Cells("Payment Terms").Value.ToString()
'            varPaymentMethod = row.Cells("Payment Method").Value.ToString()
'            varTotal = row.Cells("Total").Value.ToString()
'            varAmountReceived = row.Cells("Amount Received").Value.ToString()
'            varPaymentType = row.Cells("Payment Type").Value.ToString()
'            varRemarks = row.Cells("Remarks").Value.ToString()
'            varRemainingBalance = row.Cells("Remaining Balance").Value.ToString()
'            varStatus = row.Cells("Status").Value.ToString()

'            ewt = row.Cells("EWT").Value.ToString()
'            withheld = row.Cells("Withheld Amount").Value.ToString()
'            vat = row.Cells("Vat-Total").Value.ToString()
'            discount = row.Cells("Discounts").Value.ToString()
'            amountdue = row.Cells("Amount Due").Value.ToString()
'            Dim tempamountdue As Decimal = amountdue
'            vatex = row.Cells("VAT Excluded Price").Value.ToString()

'            Dim total As Decimal = ewt + withheld
'            txtTotalDedutionHeader.Text = total.ToString("N2")
'            txtTaxEx.Text = vatex.ToString("N2")
'            txtTotalVat.Text = vat.ToString("N2")
'            txtTotalDiscount.Text = discount.ToString("N2")
'            txtTotalAmountDue.Text = tempamountdue.ToString("N2")


'            dtpPaymentDue.Value = varBillingDueDate

'            cbxRequestor.Text = varRequestedBy
'            cbxVendorCustomer.Text = varCustomer
'            txtReference.Text = varReference
'            txtPONumber.Text = varPO
'            txtDRNumber.Text = varDR
'            txtInvoiceNumber.Text = varInvoiceNumber
'            txtBillingAddress.Text = varBillingAddress
'            txtShippingAddress.Text = varShippingAddress
'            cbxPaymentTerms.Text = varPaymentTerms
'            cbxPaymentMethod.Text = varPaymentMethod
'            txtGrandTotal.Text = varTotal
'            txtAmountReceived.Text = varAmountReceived
'            If varPaymentType = "Full" Then
'                RadioButton1.Checked = True
'            ElseIf varPaymentType = "Partial" Then
'                RadioButton2.Checked = True
'            End If

'            txtRemarks.Text = varRemarks
'            txtRemainingBalance.Text = varRemainingBalance


'            dgItemlistPopulate()
'            dgAttachmentListPopulate()
'            approvalProgress = dgvSearchFields.Item("Approval Progress", dgvSearchFields.CurrentRow.Index).Value.ToString() + 1
'            Select Case approvalProgress
'                Case 1
'                    approvalText = "1 – First"
'                Case 2
'                    approvalText = "2 – Second"
'                Case 3
'                    approvalText = "3 - Third"
'                Case 4
'                    approvalText = "4 - Fourth"
'                Case 5
'                    approvalText = "5 - Fifth"
'                Case 6
'                    approvalText = "6 - Sixth"
'                Case 7
'                    approvalText = "7 - Seventh"
'                Case 8
'                    approvalText = "8 - Eighth"
'                Case 9
'                    approvalText = "9 - Ninth"
'                Case Else
'                    approvalText = "Invalid" ' Optional: Handle unexpected values
'            End Select
'            If varStatus <> "Posted" Then
'                subApproval()
'                btnEdit.Enabled = True
'            Else
'                btnEdit.Enabled = False
'                btnApprove.Visible = False
'                btnReject.Visible = False
'            End If
'        End If
'    End Sub
'    Private Sub deliveryClick()
'        If Not dgvSearchFields.CurrentCell Is Nothing AndAlso dgvSearchFields.CurrentRow IsNot Nothing Then
'            Dim row As DataGridViewRow = dgvSearchFields.CurrentRow

'            varID = row.Cells("ID").Value.ToString()
'            varLink = row.Cells("Link ID").Value.ToString()
'            varAPAR = row.Cells("AP AR").Value.ToString()
'            varDocumentType = row.Cells("Document Type").Value.ToString()
'            varRequestedBy = row.Cells("Employee").Value.ToString()
'            varRequestedDate = Convert.ToDateTime(row.Cells("Invoice Date").Value)
'            varCustomer = row.Cells("Customer").Value.ToString()
'            varReference = row.Cells("Reference Number").Value.ToString()
'            varPO = row.Cells("P.O. Number").Value.ToString()
'            varInvoiceNumber = row.Cells("Invoice Number").Value.ToString()
'            varBillingAddress = row.Cells("Billing Address").Value.ToString()
'            varShippingAddress = row.Cells("Shipping Address").Value.ToString()
'            varTotal = row.Cells("Total").Value.ToString()
'            varRemarks = row.Cells("Remarks").Value.ToString()
'            varStatus = row.Cells("Status").Value.ToString()


'            cbxRequestor.Text = varRequestedBy
'            cbxVendorCustomer.Text = varCustomer
'            txtReference.Text = varReference
'            txtPONumber.Text = varPO
'            txtInvoiceNumber.Text = varInvoiceNumber
'            txtBillingAddress.Text = varBillingAddress
'            txtShippingAddress.Text = varShippingAddress
'            txtGrandTotal.Text = varTotal

'            txtRemarks.Text = varRemarks


'            dgItemlistPopulate()
'            dgAttachmentListPopulate()
'            approvalProgress = dgvSearchFields.Item("Approval Progress", dgvSearchFields.CurrentRow.Index).Value.ToString() + 1
'            Select Case approvalProgress
'                Case 1
'                    approvalText = "1 – First"
'                Case 2
'                    approvalText = "2 – Second"
'                Case 3
'                    approvalText = "3 - Third"
'                Case 4
'                    approvalText = "4 - Fourth"
'                Case 5
'                    approvalText = "5 - Fifth"
'                Case 6
'                    approvalText = "6 - Sixth"
'                Case 7
'                    approvalText = "7 - Seventh"
'                Case 8
'                    approvalText = "8 - Eighth"
'                Case 9
'                    approvalText = "9 - Ninth"
'                Case Else
'                    approvalText = "Invalid" ' Optional: Handle unexpected values
'            End Select
'            If varStatus <> "Posted" Then
'                subApproval()
'                btnEdit.Enabled = True
'            Else
'                btnEdit.Enabled = False
'                btnApprove.Visible = False
'                btnReject.Visible = False
'            End If

'        End If
'    End Sub
'    Private Sub subDataGridViewCellClick()
'        Select Case ToolStripComboBox1.Text
'            Case "Sales Invoice"
'                salesClick()
'            Case "Order Receipt / Delivery Receipt"
'                deliveryClick()
'            Case Else
'                ' Handle any other cases or provide default behavior
'                'HideAllControls()
'        End Select
'    End Sub

'    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
'        Close()
'    End Sub


'    Private Sub salesArrange()
'        With dgvSearchFields
'            ' Set all columns to not visible initially

'            ' Set specific columns to visible
'            .Columns("Status").Visible = True
'            .Columns("ID").Visible = False
'            .Columns("Link ID").Visible = False
'            .Columns("Document Type ID").Visible = False
'            .Columns("Requested By").Visible = False
'            .Columns("Customer ID").Visible = False
'            .Columns("Payment Terms ID").Visible = False
'            .Columns("Payment Method ID").Visible = False
'            .Columns("AP AR").Visible = True
'            .Columns("Invoice Date").Visible = False
'            .Columns("Customer Name").Visible = True
'            .Columns("Reference Number").Visible = False
'            .Columns("P.O. Number").Visible = False
'            .Columns("D.R. Number").Visible = False
'            .Columns("Invoice Number").Visible = False
'            .Columns("Billing Due Date").Visible = False
'            .Columns("Billing Address").Visible = False
'            .Columns("Shipping Address").Visible = False
'            .Columns("Total").Visible = True
'            .Columns("Amount Received").Visible = True
'            .Columns("Remaining Balance").Visible = False
'            .Columns("Payment Type").Visible = False
'            .Columns("Remarks").Visible = False
'            .Columns("Document Type").Visible = False
'            .Columns("Payment Terms").Visible = False
'            .Columns("Payment Method").Visible = False
'            .Columns("Employee").Visible = True

'            ' Set header text
'            .Columns("AP AR").HeaderText = "AP/AR"
'            .Columns("Invoice Date").HeaderText = "Invoice Date"
'            .Columns("Customer Name").HeaderText = "Customer"
'            .Columns("Reference Number").HeaderText = "Reference No."
'            .Columns("P.O. Number").HeaderText = "P.O. No."
'            .Columns("D.R. Number").HeaderText = "D.R. No."
'            .Columns("Invoice Number").HeaderText = "Invoice No."
'            .Columns("Billing Address").HeaderText = "Billing Address"
'            .Columns("Shipping Address").HeaderText = "Shipping Address"
'            .Columns("Total").HeaderText = "Total Amount"
'            .Columns("Amount Received").HeaderText = "Amount Received"
'            .Columns("Remaining Balance").HeaderText = "Remaining Balance"
'            .Columns("Payment Type").HeaderText = "Payment Type"
'            .Columns("Remarks").HeaderText = "Remarks"
'            .Columns("Status").HeaderText = "Status"
'            .Columns("Document Type").HeaderText = "Document Type"
'            .Columns("Customer").HeaderText = "Customer"
'            .Columns("Payment Terms").HeaderText = "Payment Terms"
'            .Columns("Payment Method").HeaderText = "Payment Method"
'            .Columns("Employee").HeaderText = "Requested By"
'        End With
'    End Sub
'    Private Sub drArrange()
'        With dgvSearchFields
'            ' Set all columns to not visible initially

'            ' Set specific columns to visible
'            .Columns("Status").Visible = True
'            .Columns("ID").Visible = False
'            .Columns("Link ID").Visible = False
'            .Columns("Document Type ID").Visible = False
'            .Columns("Requested By").Visible = False
'            .Columns("Customer ID").Visible = False
'            .Columns("AP AR").Visible = True
'            .Columns("Invoice Date").Visible = False
'            .Columns("Customer Name").Visible = True
'            .Columns("Reference Number").Visible = False
'            .Columns("P.O. Number").Visible = False
'            .Columns("Invoice Number").Visible = False
'            .Columns("Billing Address").Visible = False
'            .Columns("Shipping Address").Visible = False
'            .Columns("Total").Visible = True
'            .Columns("Remarks").Visible = False
'            .Columns("Document Type").Visible = False
'            .Columns("Employee").Visible = True

'            ' Set header text
'            .Columns("AP AR").HeaderText = "AP/AR"
'            .Columns("Invoice Date").HeaderText = "Delivery Date"
'            .Columns("Invoice Number").HeaderText = "Delivery No."
'            .Columns("Billing Address").HeaderText = "Billing Address"
'            .Columns("Shipping Address").HeaderText = "Shipping Address"

'            .Columns("Employee").HeaderText = "Requested By"
'        End With
'    End Sub
'    Private Sub subArrangeGridAPAR()
'        Select Case ToolStripComboBox1.Text
'            Case "Sales Invoice"
'                salesArrange()

'            Case "Order Receipt / Delivery Receipt"
'                drArrange()

'            Case Else
'                ' Handle any other cases or provide default behavior
'                'HideAllControls()
'        End Select
'    End Sub

'    'subdataGridViewLoadMain ********************************************************************************************************************************

'    'SaveEditDelete Controls ********************************************************************************************************************************
'    Private Sub subSalesInvoiceSave()
'        If txtInvoiceNumber.Text = "" Or
'          txtPONumber.Text = "" Or
'          txtDRNumber.Text = "" Or
'          txtReference.Text = "" Or
'          cbxVendorCustomer.Text = "" Or
'          txtBillingAddress.Text = "" Or
'          txtShippingAddress.Text = "" Or
'          cbxPaymentTerms.Text = "" Or
'          cbxPaymentMethod.Text = "" Or
'          txtRemarks.Text = "" Or
'          txtGrandTotal.Text = "" Or
'          txtAmountReceived.Text = "" Or
'          cbxRequestor.Text = "" Or
'          varPaymentType = "" Or
'          dgItemList Is Nothing Then

'            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
'            Exit Sub
'        End If

'        Try
'            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
'                connectionSQL.Open()
'                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

'                Try
'                    ' Insert or update [AP AR] table
'                    Dim refID As String
'                    If boolAdd Then
'                        refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")
'                        Dim apArInsertCommand As String = "INSERT INTO [Transaction Table] ([Link ID], [AP AR], [Document Type ID], " &
'                                                            "[Requested By], [Invoice Date], [Customer ID], [Customer Name], [Reference Number], " &
'                                                            "[P.O. Number], [D.R. Number], [Invoice Number], [Billing Due Date], [Billing Address], " &
'                                                            "[Shipping Address], [Payment Terms ID], [Payment Method ID], [Total], [Amount Received], " &
'                                                            "[Remaining Balance], [Payment Type], [Remarks], [Status], [Active], [Created By], " &
'                                                            "[Created Date], Credit, Debit, [VAT Excluded Price], EWT, [Withheld Amount], [Vat-Total], " &
'                                                            "Discounts,[Amount Due],[Approval Progress]) " &
'                                                      "VALUES (@LinkID, @AP_AR, @DocumentType, @RequestedBy, @InvoiceDate, @CustomerID, @CustomerName, " &
'                                                      "@ReferenceNumber, @PONumber, @DRNumber, @InvoiceNumber, @BillingDueDate, @BillingAddress, " &
'                                                      "@ShippingAddress, @PaymentTermsID, @PaymentMethodID, @Total, @AmountReceived, @RemainingBalance, " &
'                                                      "@PaymentType, @Remarks, @Status, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @VatExcludedPrice, " &
'                                                      "@EWT, @WithheldAmount, @VatTotal, @Discounts, @AmountDue, @ApprovalProgress )"
'                        Dim apArParameters As SqlParameter() = {
'                        New SqlParameter("@LinkID", refID),
'                        New SqlParameter("@AP_AR", varCBX),
'                        New SqlParameter("@DocumentType", 7),
'                        New SqlParameter("@RequestedBy", funGetIDt("Employee", cbxRequestor, transaction)),
'                        New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
'                        New SqlParameter("@CustomerID", funGetID("Name", "Customer", cbxVendorCustomer, transaction)),
'                        New SqlParameter("@CustomerName", cbxVendorCustomer.Text),
'                        New SqlParameter("@ReferenceNumber", txtReference.Text),
'                        New SqlParameter("@PONumber", txtPONumber.Text),
'                        New SqlParameter("@DRNumber", txtDRNumber.Text),
'                        New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
'                        New SqlParameter("@BillingDueDate", dtpPaymentDue.Value),
'                        New SqlParameter("@BillingAddress", txtBillingAddress.Text),
'                        New SqlParameter("@ShippingAddress", txtShippingAddress.Text),
'                        New SqlParameter("@PaymentTermsID", funGetID("Name", "Payment Terms", cbxPaymentTerms, transaction)),
'                        New SqlParameter("@PaymentMethodID", funGetID("Name", "Payment Method", cbxPaymentMethod, transaction)),
'                        New SqlParameter("@Total", Decimal.Parse(txtGrandTotal.Text)),
'                        New SqlParameter("@AmountReceived", Decimal.Parse(txtAmountReceived.Text)),
'                        New SqlParameter("@RemainingBalance", Decimal.Parse(txtRemainingBalance.Text)),
'                        New SqlParameter("@PaymentType", varPaymentType),
'                        New SqlParameter("@Remarks", txtRemarks.Text),
'                        New SqlParameter("@Status", "Requested"),
'                        New SqlParameter("@CreatedBy", strUser),
'                        New SqlParameter("@Credit", varTotalCredit),
'                        New SqlParameter("@Debit", varTotalDebit),
'                            New SqlParameter("@VatExcludedPrice", Decimal.Parse(txtTaxEx.Text)),
'                                New SqlParameter("@EWT", totalEWTHeader),
'                                    New SqlParameter("@WithheldAmount", totalWithheldHeader),
'                                        New SqlParameter("@VatTotal", Decimal.Parse(txtTotalVat.Text)),
'                                                New SqlParameter("@Discounts", Decimal.Parse(txtTotalDiscount.Text)),
'                                                        New SqlParameter("@AmountDue", Decimal.Parse(txtTotalAmountDue.Text)),
'                                                                               New SqlParameter("@ApprovalProgress", 0)
'                    }

'                        If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
'                            Throw New Exception("Failed to insert into [Transaction Table] table.")
'                        End If

'                        Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
'                        Dim docuCurrentNumberParameters As SqlParameter() = {
'                        New SqlParameter("@Name", 7),
'                        New SqlParameter("@currentnumber", doccurrentNumber)
'                        }
'                        If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
'                            Throw New Exception("Failed")
'                        End If
'                    Else
'                        refID = varLink
'                        Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
'                                  "[Document Type ID] = @DocumentType, " &
'                                  "[Requested By] = @RequestedBy, " &
'                                  "[Invoice Date] = @InvoiceDate, " &
'                                  "[Customer ID] = @CustomerID, " &
'                                  "[Customer Name] = @CustomerName, " &
'                                  "[Reference Number] = @ReferenceNumber, " &
'                                  "[P.O. Number] = @PONumber, " &
'                                  "[D.R. Number] = @DRNumber, " &
'                                  "[Invoice Number] = @InvoiceNumber, " &
'                                  "[Billing Due Date] = @BillingDueDate, " &
'                                  "[Billing Address] = @BillingAddress, " &
'                                  "[Shipping Address] = @ShippingAddress, " &
'                                  "[Payment Terms ID] = @PaymentTermsID, " &
'                                  "[Payment Method ID] = @PaymentMethodID, " &
'                                  "[Total] = @Total, " &
'                                  "[Amount Received] = @AmountReceived, " &
'                                  "[Remaining Balance] = @RemainingBalance, " &
'                                  "[Payment Type] = @PaymentType, " &
'                                  "[Remarks] = @Remarks, " &
'                                  "[Status] = @Status, " &
'                                  "[Modify By] = @ModifyBy, " &
'                                  "[Modify Date] = GETDATE(), " &
'                                  "Credit = @Credit, " &
'                                  "Debit = @Debit, " &
'                                  "[VAT Excluded Price] = @VatExcludedPrice, " &
'                                  "EWT = @EWT, " &
'                                  "[Withheld Amount] = @WithheldAmount, " &
'                                  "[Vat-Total] = @VatTotal, " &
'                                  "Discounts = @Discounts, " &
'                                  "[Amount Due] = @AmountDue " &
'                                  "WHERE ID = @ID"
'                        Dim apArUpdateParameters As SqlParameter() = {
'   New SqlParameter("@ID", dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value),
'                        New SqlParameter("@DocumentType", 7),
'                        New SqlParameter("@RequestedBy", funGetIDt("Employee", cbxRequestor, transaction)),
'                        New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
'                        New SqlParameter("@CustomerID", funGetID("Name", "Customer", cbxVendorCustomer, transaction)),
'                        New SqlParameter("@CustomerName", cbxVendorCustomer.Text),
'                        New SqlParameter("@ReferenceNumber", txtReference.Text),
'                        New SqlParameter("@PONumber", txtPONumber.Text),
'                        New SqlParameter("@DRNumber", txtDRNumber.Text),
'                        New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
'                        New SqlParameter("@BillingDueDate", dtpPaymentDue.Value),
'                        New SqlParameter("@BillingAddress", txtBillingAddress.Text),
'                        New SqlParameter("@ShippingAddress", txtShippingAddress.Text),
'                        New SqlParameter("@PaymentTermsID", funGetID("Name", "Payment Terms", cbxPaymentTerms, transaction)),
'                        New SqlParameter("@PaymentMethodID", funGetID("Name", "Payment Method", cbxPaymentMethod, transaction)),
'                        New SqlParameter("@Total", Decimal.Parse(txtGrandTotal.Text)),
'                        New SqlParameter("@AmountReceived", Decimal.Parse(txtAmountReceived.Text)),
'                        New SqlParameter("@RemainingBalance", Decimal.Parse(txtRemainingBalance.Text)),
'                        New SqlParameter("@PaymentType", varPaymentType),
'                        New SqlParameter("@Remarks", txtRemarks.Text),
'    New SqlParameter("@Status", "Requested"),
'    New SqlParameter("@ModifyBy", strUser),
'    New SqlParameter("@Credit", varTotalCredit),
'    New SqlParameter("@Debit", varTotalDebit),
'          New SqlParameter("@VatExcludedPrice", Decimal.Parse(txtTaxEx.Text)),
'                                New SqlParameter("@EWT", totalEWTHeader),
'                                    New SqlParameter("@WithheldAmount", totalWithheldHeader),
'                                        New SqlParameter("@VatTotal", Decimal.Parse(txtTotalVat.Text)),
'                                                New SqlParameter("@Discounts", Decimal.Parse(txtTotalDiscount.Text)),
'                                                        New SqlParameter("@AmountDue", Decimal.Parse(txtTotalAmountDue.Text))
'                    }


'                        If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
'                            Throw New Exception("Failed to update [Transaction Table] table.")
'                        End If


'                        ' Delete existing records in [Transaction Items] and [Attachment] tables
'                        Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
'                        Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

'                        funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction)



'                        Dim deleteAttachmentsCommand As String = "DELETE FROM Attachment WHERE [Link ID] = @LinkID"
'                        Dim deleteAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

'                        funExecuteNoneQueryTransaction(deleteAttachmentsCommand, deleteAttachmentsParameters, transaction)

'                    End If
'                    ' Insert into [Transaction Items] table (Loop through dgItemList)
'                    For Each row As DataGridViewRow In dgItemList.Rows
'                        If Not row.IsNewRow Then
'                            Dim uniqueID As String = row.Cells("UniqueID").Value.ToString()
'                            Dim itemID As String = row.Cells("Item ID").Value.ToString()
'                            Dim chargeAccountID As String = row.Cells("Charge Account ID").Value.ToString()
'                            Dim secondAccountID As String = row.Cells("Second Account ID").Value.ToString()
'                            Dim quantity As Decimal = Decimal.Parse(row.Cells("Quantity").Value.ToString())
'                            Dim unitID As String = row.Cells("Item Unit ID").Value.ToString()
'                            Dim unitPrice As Decimal = Decimal.Parse(row.Cells("Price").Value.ToString())
'                            Dim taxID As String = row.Cells("TAX Code ID").Value.ToString()
'                            Dim taxName As String = row.Cells("Tax Name").Value.ToString()
'                            Dim taxRate As Decimal = Decimal.Parse(row.Cells("Tax Rate").Value.ToString())
'                            Dim taxEx As Decimal = Decimal.Parse(row.Cells("Sub-Total Vat Ex").Value.ToString())
'                            Dim taxInc As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
'                            Dim credit As Decimal = Decimal.Parse(row.Cells("Credit").Value.ToString())
'                            Dim debit As Decimal = Decimal.Parse(row.Cells("Debit").Value.ToString())
'                            Dim vatTotal As Decimal = Decimal.Parse(row.Cells("Vat-Total").Value.ToString())
'                            Dim EWT As Decimal = Decimal.Parse(row.Cells("EWT").Value.ToString())
'                            Dim withheldAmount As Decimal = Decimal.Parse(row.Cells("Withheld Amount").Value.ToString())
'                            Dim subtotals As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
'                            Dim ewtRate As Decimal = Decimal.Parse(row.Cells("EWT Rate").Value.ToString())
'                            Dim Discounts As Decimal = Decimal.Parse(row.Cells("Discounts").Value.ToString())
'                            Dim DiscountRate As Decimal = Decimal.Parse(row.Cells("Discount Rate").Value.ToString())
'                            Dim AmountDue As Decimal = Decimal.Parse(row.Cells("Amount Due").Value.ToString())
'                            Dim PriceEx As Decimal = Decimal.Parse(row.Cells("Price Vat Exclusive").Value.ToString())
'                            Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] (UniqueID, [Link ID], [Item ID], [Charge Account ID], " &
'                                "[Second Account ID], [Quantity], [Item Unit ID], [Price], [TAX Code ID], [Tax Name], [Tax Rate], [Sub-Total Vat Ex], " &
'                                "[Active], [Created By], [Created Date], Credit, Debit, [Vat-Total], EWT, [Withheld Amount], [Sub-Total], " &
'                                "[EWT Rate], Discounts, [Discount Rate], [Amount Due], [Price Vat Exclusive] ) " &
'                                "VALUES (@UniqueID, @LinkID, @ItemID, @ChargeAccountID, @SecondAccountID, @Quantity, @ItemUnitID, @UnitPrice, @TaxCodeID, @TaxName, " &
'                                "@TaxRate, @TaxEx, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @vatTotal, @EWT, @WithheldAmount, @Subtotal, @EWTRate, " &
'                                "@Discounts, @DiscountRate, @AmountDue, @PriceEx)"

'                            Dim transactionItemsParameters As SqlParameter() = {
'                            New SqlParameter("@UniqueID", uniqueID),
'                            New SqlParameter("@LinkID", refID),
'                            New SqlParameter("@ItemID", itemID),
'                            New SqlParameter("@ChargeAccountID", chargeAccountID),
'                            New SqlParameter("@SecondAccountID", secondAccountID),
'                            New SqlParameter("@Quantity", quantity),
'                            New SqlParameter("@ItemUnitID", unitID),
'                            New SqlParameter("@UnitPrice", unitPrice),
'                            New SqlParameter("@TaxCodeID", taxID),
'                            New SqlParameter("@TaxName", taxName),
'                            New SqlParameter("@TaxRate", taxRate),
'                            New SqlParameter("@TaxEx", taxEx),
'                            New SqlParameter("@TaxInc", taxInc),
'                            New SqlParameter("@CreatedBy", strUser),
'                            New SqlParameter("@Credit", credit),
'                            New SqlParameter("@Debit", debit),
'                            New SqlParameter("@vatTotal", vatTotal),
'                            New SqlParameter("@EWT", EWT),
'                            New SqlParameter("@WithheldAmount", withheldAmount),
'                            New SqlParameter("@SubTotal", subtotals),
'                            New SqlParameter("@EWTRate", ewtRate),
'                            New SqlParameter("@Discounts", Discounts),
'                            New SqlParameter("@DiscountRate", DiscountRate),
'                            New SqlParameter("@AmountDue", AmountDue),
'                            New SqlParameter("@PriceEx", PriceEx)
'                        }


'                            If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
'                                Throw New Exception("Failed to insert into [Transaction Items] table.")
'                            End If
'                        End If
'                    Next

'                    ' Insert into Attachment table (Loop through dtAttachments)
'                    For Each attachmentRow As DataRow In dtAttachments.Rows
'                        Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
'                        Dim dataName As String = attachmentRow("Data Name").ToString()
'                        Dim dataType As String = attachmentRow("Data Type").ToString()

'                        Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
'                                                            "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

'                        Dim attachmentParameters As SqlParameter() = {
'                        New SqlParameter("@LinkID", refID),
'                        New SqlParameter("@DataImage", imageData),
'                        New SqlParameter("@DataName", dataName),
'                        New SqlParameter("@DataType", dataType)
'                    }

'                        If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
'                            Throw New Exception("Failed to insert into Attachment table.")
'                        End If
'                    Next

'                    ' Commit the transaction if all commands succeed
'                    transaction.Commit()
'                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
'                    connectionSQL.Close()
'                    ' Reload or refresh any necessary data
'                    ' Handle Invoice selection
'                    salesInvoice()

'                Catch ex As Exception
'                    ' Rollback the transaction if any error occurs
'                    transaction.Rollback()
'                    MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'                Finally
'                    connectionSQL.Close()
'                End Try
'            End If
'        Catch ex As Exception
'            MessageBox.Show(ex.Message.ToString(), "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
'            connectionSQL.Close()
'        End Try

'    End Sub
'    Private Sub subDRSave()
'        If txtInvoiceNumber.Text = "" Or
'  txtPONumber.Text = "" Or
'  txtReference.Text = "" Or
'  cbxVendorCustomer.Text = "" Or
'  txtBillingAddress.Text = "" Or
'  txtShippingAddress.Text = "" Or
'  txtRemarks.Text = "" Or
'  txtGrandTotal.Text = "" Or
'  cbxRequestor.Text = "" Or
'  dgItemList Is Nothing Then

'            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
'            Exit Sub
'        End If
'        Try

'            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
'                connectionSQL.Open()
'                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

'                Try
'                    ' Insert or update [AP AR] table
'                    Dim refID As String
'                    If boolAdd Then
'                        refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")
'                        Dim apArInsertCommand As String = "INSERT INTO [Transaction Table] ([Link ID], [AP AR], [Document Type ID], [Requested By], [Invoice Date], " &
'                                                            "[Customer ID], [Customer Name], [Reference Number], [P.O. Number], [Invoice Number], [Billing Due Date], " &
'                                                            "[Billing Address], [Shipping Address], [Total], [Remarks], [Status], [Active], [Created By], " &
'                                                            "[Created Date], Credit, Debit, [VAT Excluded Price], EWT, [Withheld Amount], [Vat-Total], " &
'                                                            "Discounts,[Amount Due],[Approval Progress]) " &
'                                                      "VALUES (@LinkID, @AP_AR, @DocumentType, @RequestedBy, @InvoiceDate, @CustomerID, @CustomerName, " &
'                                                      "@ReferenceNumber, @PONumber, @InvoiceNumber, @BillingDueDate, @BillingAddress, @ShippingAddress, " &
'                                                      "@Total, @Remarks, @Status, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @VatExludedPrice, " &
'                                                      "@EWT, @WithheldAmount, @VatTotal, @Discounts, @AmountDue, @ApprovalProgress)"
'                        Dim apArParameters As SqlParameter() = {
'                        New SqlParameter("@LinkID", refID),
'                        New SqlParameter("@AP_AR", varCBX),
'                        New SqlParameter("@DocumentType", 8),
'                        New SqlParameter("@RequestedBy", funGetIDt("Employee", cbxRequestor, transaction)),
'                        New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
'                        New SqlParameter("@CustomerID", funGetID("Name", "Customer", cbxVendorCustomer, transaction)),
'                        New SqlParameter("@CustomerName", cbxVendorCustomer.Text),
'                        New SqlParameter("@ReferenceNumber", txtReference.Text),
'                        New SqlParameter("@PONumber", txtPONumber.Text),
'                        New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
'                         New SqlParameter("@BillingDueDate", dtpPaymentDue.Value),
'                        New SqlParameter("@BillingAddress", txtBillingAddress.Text),
'                        New SqlParameter("@ShippingAddress", txtShippingAddress.Text),
'                      New SqlParameter("@Total", Decimal.Parse(txtGrandTotal.Text)),
'                       New SqlParameter("@Remarks", txtRemarks.Text),
'                        New SqlParameter("@Status", "Pending"),
'                        New SqlParameter("@CreatedBy", strUser),
'                        New SqlParameter("@Credit", varTotalCredit),
'                        New SqlParameter("@Debit", varTotalDebit),
'                        New SqlParameter("@VatExludedPrice", Decimal.Parse(txtTaxEx.Text)),
'                                New SqlParameter("@EWT", totalEWTHeader),
'                                    New SqlParameter("@WithheldAmount", totalWithheldHeader),
'                                        New SqlParameter("@VatTotal", Decimal.Parse(txtTotalVat.Text)),
'                                                New SqlParameter("@Discounts", Decimal.Parse(txtTotalDiscount.Text)),
'                                                        New SqlParameter("@AmountDue", Decimal.Parse(txtTotalAmountDue.Text)),
'                                                           New SqlParameter("@ApprovalProgress", 0)
'                    }


'                        If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
'                            Throw New Exception("Failed to insert into [Transaction Table] table.")
'                        End If

'                        Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
'                        Dim docuCurrentNumberParameters As SqlParameter() = {
'                        New SqlParameter("@Name", 8),
'                        New SqlParameter("@currentnumber", doccurrentNumber)
'                        }
'                        If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
'                            Throw New Exception("Failed")
'                        End If
'                    Else
'                        refID = varLink
'                        Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
'                                  "[Document Type ID] = @DocumentType, " &
'                                  "[Requested By] = @RequestedBy, " &
'                                  "[Invoice Date] = @InvoiceDate, " &
'                                  "[Customer ID] = @CustomerID, " &
'                                  "[Customer Name] = @CustomerName, " &
'                                  "[Reference Number] = @ReferenceNumber, " &
'                                  "[P.O. Number] = @PONumber, " &
'                                  "[Invoice Number] = @InvoiceNumber, " &
'                                  "[Billing Due Date] = @BillingDueDate, " &
'                                  "[Billing Address] = @BillingAddress, " &
'                                  "[Shipping Address] = @ShippingAddress, " &
'                                  "[Total] = @Total, " &
'                                  "[Remarks] = @Remarks, " &
'                                  "[Status] = @Status, " &
'                                  "[Modify By] = @ModifyBy, " &
'                                  "[Modify Date] = GETDATE() " &
'                                  "Credit = @Credit " &
'                                  "Debit = @Debit " &
'                                  "[VAT Excluded Price] = @VatExcludedPrice " &
'                                  "EWT = @EWT " &
'                                  "[Withheld Amount] = @WithheldAmount " &
'                                  "[Vat-Total] = @VatTotal " &
'                                  "Discounts = @Discounts " &
'                                  "[Amount Due] = @AmountDue " &
'                                  "WHERE ID = @ID"

'                        Dim apArUpdateParameters As SqlParameter() = {
'    New SqlParameter("@ID", dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value),
'                        New SqlParameter("@DocumentType", 8),
'                        New SqlParameter("@RequestedBy", funGetIDt("Employee", cbxRequestor, transaction)),
'                        New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
'                        New SqlParameter("@CustomerID", funGetID("Name", "Customer", cbxVendorCustomer, transaction)),
'                        New SqlParameter("@CustomerName", cbxVendorCustomer.Text),
'                        New SqlParameter("@ReferenceNumber", txtReference.Text),
'                        New SqlParameter("@PONumber", txtPONumber.Text),
'                        New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
'                        New SqlParameter("@BillingDueDate", dtpPaymentDue.Value),
'                        New SqlParameter("@BillingAddress", txtBillingAddress.Text),
'                        New SqlParameter("@ShippingAddress", txtShippingAddress.Text),
'                        New SqlParameter("@Total", Decimal.Parse(txtGrandTotal.Text)),
'                        New SqlParameter("@Remarks", txtRemarks.Text),
'                        New SqlParameter("@Status", "Requested"),
'                        New SqlParameter("@Credit", varTotalCredit),
'                        New SqlParameter("@Debit", varTotalDebit),
'                                  New SqlParameter("@VatExludedPrice", Decimal.Parse(txtTaxEx.Text)),
'                                New SqlParameter("@EWT", totalEWTHeader),
'                                    New SqlParameter("@WithheldAmount", totalWithheldHeader),
'                                        New SqlParameter("@VatTotal", Decimal.Parse(txtTotalVat.Text)),
'                                                New SqlParameter("@Discounts", Decimal.Parse(txtTotalDiscount.Text)),
'                                                        New SqlParameter("@AmountDue", Decimal.Parse(txtTotalAmountDue.Text)),
'                        New SqlParameter("@ModifyBy", strUser)
'                    }

'                        If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
'                            Throw New Exception("Failed to update [Transaction Table] table.")
'                        End If


'                        ' Delete existing records in [Transaction Items] and [Attachment] tables
'                        Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
'                        Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}
'                        funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction)


'                        Dim deleteAttachmentsCommand As String = "DELETE FROM Attachment WHERE [Link ID] = @LinkID"
'                        Dim deleteAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}
'                        funExecuteNoneQueryTransaction(deleteAttachmentsCommand, deleteAttachmentsParameters, transaction)

'                    End If
'                    ' Insert into [Transaction Items] table (Loop through dgItemList)
'                    For Each row As DataGridViewRow In dgItemList.Rows
'                        If Not row.IsNewRow Then
'                            Dim uniqueID As String = row.Cells("UniqueID").Value.ToString()
'                            Dim itemID As String = row.Cells("Item ID").Value.ToString()
'                            Dim chargeAccountID As String = row.Cells("Charge Account ID").Value.ToString()
'                            Dim secondAccountID As String = row.Cells("Second Account ID").Value.ToString()
'                            Dim quantity As Decimal = Decimal.Parse(row.Cells("Quantity").Value.ToString())
'                            Dim unitID As String = row.Cells("Item Unit ID").Value.ToString()
'                            Dim unitPrice As Decimal = Decimal.Parse(row.Cells("Price").Value.ToString())
'                            Dim taxID As String = row.Cells("TAX Code ID").Value.ToString()
'                            Dim taxName As String = row.Cells("Tax Name").Value.ToString()
'                            Dim taxRate As Decimal = Decimal.Parse(row.Cells("Tax Rate").Value.ToString())
'                            Dim taxEx As Decimal = Decimal.Parse(row.Cells("Sub-Total Vat Ex").Value.ToString())
'                            Dim taxInc As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
'                            Dim credit As Decimal = Decimal.Parse(row.Cells("Credit").Value.ToString())
'                            Dim debit As Decimal = Decimal.Parse(row.Cells("Debit").Value.ToString())
'                            Dim vatTotal As Decimal = Decimal.Parse(row.Cells("Vat-Total").Value.ToString())
'                            Dim EWT As Decimal = Decimal.Parse(row.Cells("EWT").Value.ToString())
'                            Dim withheldAmount As Decimal = Decimal.Parse(row.Cells("Withheld Amount").Value.ToString())
'                            Dim subtotals As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
'                            Dim ewtRate As Decimal = Decimal.Parse(row.Cells("EWT Rate").Value.ToString())
'                            Dim Discounts As Decimal = Decimal.Parse(row.Cells("Discounts").Value.ToString())
'                            Dim DiscountRate As Decimal = Decimal.Parse(row.Cells("Discount Rate").Value.ToString())
'                            Dim AmountDue As Decimal = Decimal.Parse(row.Cells("Amount Due").Value.ToString())
'                            Dim PriceEx As Decimal = Decimal.Parse(row.Cells("Price Vat Exclusive").Value.ToString())
'                            Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] (UniqueID, [Link ID], [Item ID], [Charge Account ID], " &
'                                "[Second Account ID], [Quantity], [Item Unit ID], [Price], [TAX Code ID], [Tax Name], [Tax Rate], [Sub-Total Vat Ex], " &
'                                "[Active], [Created By], [Created Date], Credit, Debit, [Vat-Total], EWT, [Withheld Amount], [Sub-Total], " &
'                                "[EWT Rate], Discounts, [Discount Rate], [Amount Due], [Price Vat Exclusive] ) " &
'                                "VALUES (@UniqueID, @LinkID, @ItemID, @ChargeAccountID, @SecondAccountID, @Quantity, @ItemUnitID, @UnitPrice, @TaxCodeID, @TaxName, " &
'                                "@TaxRate, @TaxEx, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @vatTotal, @EWT, @WithheldAmount, @Subtotal, @EWTRate, " &
'                                "@Discounts, @DiscountRate, @AmountDue, @PriceEx)"

'                            Dim transactionItemsParameters As SqlParameter() = {
'                            New SqlParameter("@UniqueID", uniqueID),
'                            New SqlParameter("@LinkID", refID),
'                            New SqlParameter("@ItemID", itemID),
'                            New SqlParameter("@ChargeAccountID", chargeAccountID),
'                            New SqlParameter("@SecondAccountID", secondAccountID),
'                            New SqlParameter("@Quantity", quantity),
'                            New SqlParameter("@ItemUnitID", unitID),
'                            New SqlParameter("@UnitPrice", unitPrice),
'                            New SqlParameter("@TaxCodeID", taxID),
'                            New SqlParameter("@TaxName", taxName),
'                            New SqlParameter("@TaxRate", taxRate),
'                            New SqlParameter("@TaxEx", taxEx),
'                            New SqlParameter("@TaxInc", taxInc),
'                            New SqlParameter("@CreatedBy", strUser),
'                            New SqlParameter("@Credit", credit),
'                            New SqlParameter("@Debit", debit),
'                            New SqlParameter("@vatTotal", vatTotal),
'                            New SqlParameter("@EWT", EWT),
'                            New SqlParameter("@WithheldAmount", withheldAmount),
'                            New SqlParameter("@SubTotal", subtotals),
'                            New SqlParameter("@EWTRate", ewtRate),
'                            New SqlParameter("@Discounts", Discounts),
'                            New SqlParameter("@DiscountRate", DiscountRate),
'                            New SqlParameter("@AmountDue", AmountDue),
'                            New SqlParameter("@PriceEx", PriceEx)
'                        }

'                            If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
'                                Throw New Exception("Failed to insert into [Transaction Items] table.")
'                            End If
'                        End If
'                    Next

'                    ' Insert into Attachment table (Loop through dtAttachments)
'                    For Each attachmentRow As DataRow In dtAttachments.Rows
'                        Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
'                        Dim dataName As String = attachmentRow("Data Name").ToString()
'                        Dim dataType As String = attachmentRow("Data Type").ToString()

'                        Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type], Active) " &
'                                                            "VALUES (@LinkID, @DataImage, @DataName, @DataType, 1)"

'                        Dim attachmentParameters As SqlParameter() = {
'                        New SqlParameter("@LinkID", refID),
'                        New SqlParameter("@DataImage", imageData),
'                        New SqlParameter("@DataName", dataName),
'                        New SqlParameter("@DataType", dataType)
'                    }

'                        If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
'                            Throw New Exception("Failed to insert into Attachment table.")
'                        End If
'                    Next

'                    ' Commit the transaction if all commands succeed
'                    transaction.Commit()
'                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
'                    connectionSQL.Close()
'                    ' Reload or refresh any necessary data

'                    deliveryReceipt()

'                Catch ex As Exception
'                    ' Rollback the transaction if any error occurs
'                    transaction.Rollback()
'                    MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'                Finally
'                    connectionSQL.Close()
'                End Try
'            End If
'        Catch ex As Exception
'            MessageBox.Show(ex.Message.ToString(), "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
'            connectionSQL.Close()
'        End Try
'    End Sub
'    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
'        Select Case ToolStripComboBox1.Text
'            Case "Sales Invoice"
'                subSalesInvoiceSave()

'            Case "Order Receipt / Delivery Receipt"

'                subDRSave()
'            Case Else
'                ' Handle any other cases or provide default behavior
'                'HideAllControls()
'        End Select

'    End Sub

'    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

'    End Sub



'    Private Sub ClearDataGridViewRows(dgv As DataGridView)
'        ' Check if the DataGridView has a data source
'        If dgv.DataSource IsNot Nothing Then
'            ' Handle different types of data sources
'            If TypeOf dgv.DataSource Is DataTable Then
'                ' DataGridView is bound to a DataTable
'                Dim dataTable As DataTable = DirectCast(dgv.DataSource, DataTable)
'                If dataTable IsNot Nothing Then
'                    dataTable.Clear()
'                End If
'            ElseIf TypeOf dgv.DataSource Is BindingSource Then
'                ' DataGridView is bound to a BindingSource
'                Dim bindingSource As BindingSource = DirectCast(dgv.DataSource, BindingSource)
'                If bindingSource IsNot Nothing Then
'                    Dim dataTable As DataTable = DirectCast(bindingSource.DataSource, DataTable)
'                    If dataTable IsNot Nothing Then
'                        dataTable.Clear()
'                    End If
'                End If
'            ElseIf TypeOf dgv.DataSource Is IList Then
'                ' DataGridView is bound to a generic list or other collection
'                Dim list As IList = DirectCast(dgv.DataSource, IList)
'                If list IsNot Nothing Then
'                    list.Clear()
'                    dgv.DataSource = Nothing
'                    dgv.DataSource = list
'                End If
'            End If
'        Else
'            ' DataGridView is not bound to a data source, clear rows directly
'            dgv.Rows.Clear()
'        End If
'    End Sub
'    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
'        If funAccess(lngAccessID, "[Add]") Then
'            ClearDataGridViewRows(dgItemList)
'            ClearDataGridViewRows(dgvAttachment)

'            subclearfields()
'            txtSearch.Text = ""
'            lngDataGridIndex = 0
'            ComboBox1.SelectedItem = "Accounts Receivable"
'            subButtonEnable(False, False, False, True, True)
'            gbxDetails.Enabled = True
'            gbxList.Enabled = False

'        Else
'            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'        End If
'    End Sub
'    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
'        If funAccess(lngAccessID, "Edit") Then
'            Try
'                txtSearch.Text = ""
'                If dgvSearchFields.CurrentCell Is Nothing Then
'                    MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'                    Return
'                End If
'                lngDataGridIndex = dgvSearchFields.CurrentCell.RowIndex
'                boolAdd = False
'                subButtonEnable(False, False, False, True, True)
'                ComboBox1.SelectedItem = "Accounts Receivable"
'                gbxDetails.Enabled = True
'                gbxList.Enabled = False
'            Catch ex As Exception
'                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
'            End Try

'        Else
'            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'        End If
'    End Sub

'    'SaveEditDelete Controls ********************************************************************************************************************************


'    'Common Controls ********************************************************************************************************************************
'    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
'ByVal save As Boolean, ByVal cancel As Boolean)
'        btnAdd.Enabled = add
'        btnEdit.Enabled = edit
'        btnDelete.Enabled = delete
'        btnSave.Enabled = save
'        btnCancel.Enabled = cancel
'    End Sub

'    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long
'        If boolDataGridViewCellClick Then
'            Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = @ParamText)"
'            Using cmd As New SqlCommand(query, transaction.Connection, transaction)
'                cmd.Parameters.AddWithValue("@ParamText", cbxParam.Text)

'                Using reader As SqlDataReader = cmd.ExecuteReader()
'                    If reader.Read() Then
'                        Return reader.GetInt64(0)
'                    Else
'                        Throw New Exception("ID Not found.")
'                    End If
'                End Using
'            End Using
'        Else
'            Return 0
'        End If
'    End Function


'    Private Sub RadioButton_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged, RadioButton2.CheckedChanged, txtAmountReceived.TextChanged
'        Dim grandTotal As Decimal
'        Dim amountReceived As Decimal
'        Dim remainingBalance As Decimal

'        ' Parse the text values to decimals
'        Decimal.TryParse(txtTotalAmountDue.Text, grandTotal)
'        Decimal.TryParse(txtAmountReceived.Text, amountReceived)

'        If RadioButton1.Checked Then
'            ' When RadioButton1 is checked, set fields accordingly
'            txtRemainingBalance.Text = "0"
'            txtAmountReceived.Enabled = False
'            txtAmountReceived.Text = grandTotal.ToString("N2")
'            varPaymentType = "Full"
'        ElseIf RadioButton2.Checked Then
'            ' When RadioButton2 is checked, enable txtAmountReceived
'            txtAmountReceived.Enabled = True
'            varPaymentType = "Partial"
'            ' Calculate remaining balance
'            remainingBalance = grandTotal - amountReceived
'            txtRemainingBalance.Text = remainingBalance.ToString("N2")
'        End If
'    End Sub

'    Private Function funGetIDt(strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long
'        If boolDataGridViewCellClick Then
'            ' Split the concatenated value into separate parts
'            Dim parts() As String = cbxParam.Text.Split(" "c)
'            Dim firstName As String = If(parts.Length > 0, parts(0), String.Empty)
'            Dim middleName As String = If(parts.Length > 1, parts(1), String.Empty)
'            Dim lastName As String = If(parts.Length > 2, parts(2), String.Empty)

'            ' Construct the SQL query to get the ID based on the split values
'            Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([First Name] = @FirstName) And ([Middle Name] = @MiddleName) And ([Last Name] = @LastName)"
'            Using cmd As New SqlCommand(query, transaction.Connection, transaction)
'                cmd.Parameters.AddWithValue("@FirstName", firstName)
'                cmd.Parameters.AddWithValue("@MiddleName", middleName)
'                cmd.Parameters.AddWithValue("@LastName", lastName)

'                Using reader As SqlDataReader = cmd.ExecuteReader()
'                    If reader.Read() Then
'                        Return reader.GetInt64(0)
'                    Else
'                        Throw New Exception("ID Not found.")
'                    End If
'                End Using
'            End Using
'        Else
'            Return 0
'        End If
'    End Function
'    Private Sub itemPopulatewithCharge()

'        If dgvSearchFields.Rows.Count > 0 Then
'            strSQLItem = "Select a.UniqueID, a.[Item ID], b.Name As 'Item', a.[Charge Account ID], a.[Second Account ID], c.Name As 'Charge Account', f.Name As 'Second Account', a.Quantity, a.[Item Unit ID], d.Name As 'Item Unit', a.Price, a.[TAX Code ID], e.Code As 'Tax Name', e.Rate As 'Tax Rate', a.[Sub-Total Vat Ex], a.Discounted, a.Credit, a.Debit, a.[Vat-Total], a.EWT, a.[Withheld Amount], a.[Sub-Total], a.[EWT Rate], a.Discounts, a.[Discount Rate], a.[Amount Due], a.[Price Vat Exclusive]  " &
'"FROM [Transaction Items] As a " &
'"Inner Join Item As b on a.[Item ID] = b.ID " &
'"Inner Join Budget As c on a.[Charge Account ID] = c.ID " &
'"Inner Join Budget As f on a.[Second Account ID] = f.ID " &
'"Inner Join [Item Unit] As d on a.[Item Unit ID] = d.ID " &
'"Inner Join [Tax Code] As e on a.[TAX Code ID] = e.ID " &
'"Where a.Active = 1 And a.[Link ID] = " & varLink & ""


'            dtItemList = funExecuteQuery(strSQLItem)

'            boolDataGridViewCellClickItem = False
'            dgItemList.DataSource = dtItemList
'            boolDataGridViewCellClickItem = True
'            subDataGridViewCellClickItem()

'            If dtItemList.Rows.Count > 0 Then

'            End If
'        Else
'            strSQLItem = "Select a.UniqueID, a.[Item ID], b.Name As 'Item', a.[Charge Account ID], a.[Second Account ID], c.Name As 'Charge Account', f.Name As 'Second Account', a.Quantity, a.[Item Unit ID], d.Name As 'Item Unit', a.Price, a.[TAX Code ID], e.Code As 'Tax Name', e.Rate As 'Tax Rate', a.[Sub-Total Vat Ex], a.Discounted, a.Credit, a.Debit, a.[Vat-Total], a.EWT, a.[Withheld Amount], a.[Sub-Total], a.[EWT Rate], a.Discounts, a.[Discount Rate], a.[Amount Due], a.[Price Vat Exclusive]   " &
'"FROM [Transaction Items] As a " &
'"Inner Join Item As b on a.[Item ID] = b.ID " &
'"Inner Join Budget As c on a.[Charge Account ID] = c.ID " &
'"Inner Join Budget As f on a.[Second Account ID] = f.ID " &
'"Inner Join [Item Unit] As d on a.[Item Unit ID] = d.ID " &
'"Inner Join [Tax Code] As e on a.[TAX Code ID] = e.ID " &
'"Where a.Active = 1 And a.[Link ID] = " & 1 & ""
'            dtItemList = funExecuteQuery(strSQLItem)

'            boolDataGridViewCellClickItem = False
'            dgItemList.DataSource = dtItemList
'            boolDataGridViewCellClickItem = True

'            If dtItemList.Rows.Count > 0 Then

'            Else
'                ' Handle case when dtAttachments.Rows.Count <= 0
'            End If
'        End If


'    End Sub
'    Private Sub itemPopulatenoCharge()
'        If dgvSearchFields.Rows.Count > 0 Then
'            strSQLItem = "Select a.UniqueID, a.[Item ID], b.Name As 'Item', a.[Charge Account ID], a.[Second Account ID], c.Name As 'Charge Account', f.Name As 'Second Account', a.Quantity, a.[Item Unit ID], d.Name As 'Item Unit', a.Price, a.[TAX Code ID], e.Code As 'Tax Name', e.Rate As 'Tax Rate', a.[Sub-Total Vat Ex], a.Discounted, a.Credit, a.Debit, a.[Vat-Total], a.EWT, a.[Withheld Amount], a.[Sub-Total], a.[EWT Rate], a.Discounts, a.[Discount Rate], a.[Amount Due], a.[Price Vat Exclusive]  " &
'"FROM [Transaction Items] As a " &
'"Inner Join Item As b on a.[Item ID] = b.ID " &
'"Inner Join Budget As c on a.[Charge Account ID] = c.ID " &
'"Inner Join Budget As f on a.[Second Account ID] = f.ID " &
'"Inner Join [Item Unit] As d on a.[Item Unit ID] = d.ID " &
'"Inner Join [Tax Code] As e on a.[TAX Code ID] = e.ID " &
'"Where a.Active = 1 And a.[Link ID] = " & varLink & ""


'            dtItemList = funExecuteQuery(strSQLItem)

'            boolDataGridViewCellClickItem = False
'            dgItemList.DataSource = dtItemList
'            boolDataGridViewCellClickItem = True
'            subDataGridViewCellClickItem()

'            If dtItemList.Rows.Count > 0 Then

'            End If
'        Else
'            strSQLItem = "Select a.UniqueID, a.[Item ID], b.Name As 'Item', a.[Charge Account ID], a.[Second Account ID], c.Name As 'Charge Account', f.Name As 'Second Account', a.Quantity, a.[Item Unit ID], d.Name As 'Item Unit', a.Price, a.[TAX Code ID], e.Code As 'Tax Name', e.Rate As 'Tax Rate', a.[Sub-Total Vat Ex], a.Discounted, a.Credit, a.Debit, a.[Vat-Total], a.EWT, a.[Withheld Amount], a.[Sub-Total], a.[EWT Rate], a.Discounts, a.[Discount Rate], a.[Amount Due], a.[Price Vat Exclusive]  " &
'"FROM [Transaction Items] As a " &
'"Inner Join Item As b on a.[Item ID] = b.ID " &
'"Inner Join Budget As c on a.[Charge Account ID] = c.ID " &
'"Inner Join Budget As f on a.[Second Account ID] = f.ID " &
'"Inner Join [Item Unit] As d on a.[Item Unit ID] = d.ID " &
'"Inner Join [Tax Code] As e on a.[TAX Code ID] = e.ID " &
'"Where a.Active = 1 And a.[Link ID] = " & 1 & ""
'            dtItemList = funExecuteQuery(strSQLItem)

'            boolDataGridViewCellClickItem = False
'            dgItemList.DataSource = dtItemList
'            boolDataGridViewCellClickItem = True

'            If dtItemList.Rows.Count > 0 Then

'            Else
'                ' Handle case when dtAttachments.Rows.Count <= 0
'            End If
'        End If
'    End Sub
'    Private Sub dgItemlistPopulate()
'        Select Case ToolStripComboBox1.Text
'            Case "Sales Invoice"
'                itemPopulatewithCharge()
'            Case "Order Receipt / Delivery Receipt"

'                itemPopulatenoCharge()
'            Case Else
'                ' Handle any other cases or provide default behavior
'                'HideAllControls()
'        End Select


'    End Sub

'    Private Sub subArrangeGridAttachment()
'        With dgvAttachment
'            .Columns("Data Image").Width = 100
'            .Columns("Data Name").Width = 100
'            .Columns("Data Type").Width = 100
'        End With
'    End Sub
'    Private Sub arrangeGridwithCharge()
'        With dgItemList
'            .Columns("UniqueID").Visible = True
'            .Columns("Item ID").Visible = True
'            .Columns("Item").Width = 100
'            .Columns("Charge Account ID").Visible = True
'            .Columns("Charge Account").Width = 100
'            .Columns("Quantity").Width = 100
'            .Columns("Item Unit ID").Visible = True
'            .Columns("Item Unit").Width = 0
'            .Columns("Price").Width = 100
'            .Columns("TAX Code ID").Visible = True
'            .Columns("Tax Name").Width = 0
'            .Columns("Tax Rate").Width = 100
'            .Columns("Vat-Total").Width = 100
'            .Columns("Discounted").Width = 100
'            .Columns("Credit").Visible = True
'            .Columns("Debit").Visible = True

'        End With
'    End Sub
'    Private Sub arrangeGridnoCharge()
'        With dgItemList
'            .Columns("Item ID").Visible = True
'            .Columns("Item").Width = 100
'            .Columns("Charge Account ID").Visible = True
'            .Columns("Charge Account").Width = 100
'            .Columns("Quantity").Width = 100
'            .Columns("Item Unit ID").Visible = True
'            .Columns("Item Unit").Width = 0
'            .Columns("Price").Width = 100
'            .Columns("TAX Code ID").Visible = True
'            .Columns("Tax Name").Width = 0
'            .Columns("Tax Rate").Width = 100
'            .Columns("Sub-Total").Width = 100
'            .Columns("Discounted").Width = 100
'            .Columns("Credit").Visible = True
'            .Columns("Debit").Visible = True
'        End With
'    End Sub
'    Private Sub subArrangeGridItem()
'        Select Case ToolStripComboBox1.Text
'            Case "Sales Invoice"
'                arrangeGridwithCharge()
'            Case "Order Receipt / Delivery Receipt"
'                arrangeGridnoCharge()

'            Case Else
'                ' Handle any other cases or provide default behavior
'                'HideAllControls()
'        End Select
'    End Sub
'    Private Sub dgItemList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgItemList.CurrentCellChanged
'        If boolDataGridViewCellClickItem Then
'            subDataGridViewCellClickItem()
'        End If
'    End Sub
'    Private Sub cellclickwithCharge()
'        If dgItemList.CurrentCell IsNot Nothing AndAlso dgItemList.CurrentCell.RowIndex >= 0 Then
'            Dim row As DataGridViewRow = dgItemList.Rows(dgItemList.CurrentCell.RowIndex)

'            ' Populate the fields with the data from the selected row
'            cbxItemlist.Text = row.Cells("Item").Value.ToString()
'            cbxChargeAccount.Text = row.Cells("Charge Account").Value.ToString()
'            ComboBox1.Text = row.Cells("Second Account").Value.ToString()
'            txtQty.Text = row.Cells("Quantity").Value.ToString()
'            txtItemPrice.Text = row.Cells("Price").Value.ToString()
'            cbxUnitList.Text = row.Cells("Item Unit").Value.ToString()

'            ' Format Sub-Total to two decimal places
'            Dim subTotal As Decimal
'            If Decimal.TryParse(row.Cells("Sub-Total").Value.ToString(), subTotal) Then
'                txtSubtotal.Text = subTotal.ToString("N2")
'            Else
'                txtSubtotal.Text = "0.00"
'            End If
'            Dim withheld As Decimal
'            Dim etw As Decimal
'            Dim totalwtx As Decimal
'            Decimal.TryParse(row.Cells("Withheld Amount").Value.ToString(), withheld)
'            Decimal.TryParse(row.Cells("EWT").Value.ToString(), etw)
'            totalwtx = withheld + etw
'            txtTotalDeduction.Text = totalwtx.ToString("N2")
'            Dim discount As Decimal
'            Decimal.TryParse(row.Cells("Discount Rate").Value.ToString(), discount)
'            txtDiscounts.Text = discount.ToString("N2")
'            cbxTaxCode.Text = row.Cells("Tax Name").Value.ToString()
'            txtTaxRate.Text = row.Cells("Tax Rate").Value.ToString()

'            ' Update varItemID with the Item ID from the selected row
'            txtItemID.Text = row.Cells("Item ID").Value.ToString()

'            ' Update txtItemID, txtBudgetID, txtUnitID with their respective values
'            txtTaxCodeID.Text = row.Cells("TAX Code ID").Value.ToString()
'            txtBudgetID.Text = row.Cells("Charge Account ID").Value.ToString()
'            txtAccountID.Text = row.Cells("Second Account ID").Value.ToString()
'            txtUnitID.Text = row.Cells("Item Unit ID").Value.ToString()
'        End If
'    End Sub

'    Private Sub cellclicknoCharge()
'        If dgItemList.CurrentCell IsNot Nothing AndAlso dgItemList.CurrentCell.RowIndex >= 0 Then
'            Dim row As DataGridViewRow = dgItemList.Rows(dgItemList.CurrentCell.RowIndex)

'            ' Populate the fields with the data from the selected row
'            cbxItemlist.Text = row.Cells("Item").Value.ToString()
'            txtQty.Text = row.Cells("Quantity").Value.ToString()
'            txtItemPrice.Text = row.Cells("Price").Value.ToString()
'            cbxUnitList.Text = row.Cells("Item Unit").Value.ToString()
'            txtSubtotal.Text = row.Cells("Sub-Total").Value.ToString()
'            cbxTaxCode.Text = row.Cells("Tax Name").Value.ToString()
'            txtTaxRate.Text = row.Cells("Tax Rate").Value.ToString()
'            ' Update varItemID with the Item ID from the selected row
'            txtItemID.Text = row.Cells("Item ID").Value.ToString()

'            ' Update txtItemID, txtBudgetID, txtUnitID with their respective values
'            txtTaxCodeID.Text = row.Cells("TAX Code ID").Value.ToString()
'            txtUnitID.Text = row.Cells("Item Unit ID").Value.ToString()
'        End If
'    End Sub
'    Private Sub subDataGridViewCellClickItem()
'        Select Case ToolStripComboBox1.Text
'            Case "Sales Invoice"
'                cellclickwithCharge()
'            Case "Order Receipt / Delivery Receipt"
'                cellclickwithCharge()

'            Case Else
'                ' Handle any other cases or provide default behavior
'                'HideAllControls()
'        End Select
'    End Sub

'    Private Sub dgAttachmentListPopulate()

'        If dgvSearchFields.Rows.Count > 0 Then
'            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & varLink & ""

'            dtAttachments = funExecuteQuery(strSQLAttachment)

'            boolDataGridViewCellClickAttachment = False
'            dgvAttachment.DataSource = dtAttachments
'            boolDataGridViewCellClickAttachment = True

'            If dtAttachments.Rows.Count > 0 Then

'            Else
'                ' Handle case when dtAttachments.Rows.Count <= 0
'            End If
'        Else
'            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & 1 & ""

'            dtAttachments = funExecuteQuery(strSQLAttachment)

'            boolDataGridViewCellClickAttachment = False
'            dgvAttachment.DataSource = dtAttachments
'            boolDataGridViewCellClickAttachment = True

'            If dtAttachments.Rows.Count > 0 Then

'            Else
'                ' Handle case when dtAttachments.Rows.Count <= 0
'            End If

'        End If

'    End Sub

'    Private Sub DisplayDefault()
'        ' Hide both AxAcroPDF and PictureBox controls
'        AxAcroPDF1.Visible = False
'        PictureBox1.Visible = False

'        ' Display a default message or image
'        MessageBox.Show("This file type is not supported for preview.", "Unsupported File Type", MessageBoxButtons.OK, MessageBoxIcon.Information)
'    End Sub
'    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQty.KeyPress, txtItemPrice.KeyPress, txtPriceEx.KeyPress
'        If Char.IsControl(e.KeyChar) Then
'            Exit Sub
'        End If

'        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
'            e.Handled = True
'            Exit Sub
'        End If

'        Dim textBox As TextBox = CType(sender, TextBox)

'        If e.KeyChar = "."c AndAlso textBox.Text.Contains(".") Then
'            e.Handled = True
'            Exit Sub
'        End If

'        If textBox.Text.Contains(".") Then
'            Dim parts() As String = textBox.Text.Split("."c)
'            If parts.Length > 1 AndAlso parts(1).Length >= 3 AndAlso textBox.SelectionStart > textBox.Text.IndexOf("."c) Then
'                e.Handled = True
'            End If
'        End If
'    End Sub
'    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDiscounts.KeyPress
'        Dim textBox As TextBox = CType(sender, TextBox)

'        ' Allow control characters (e.g., backspace)
'        If Char.IsControl(e.KeyChar) Then
'            Exit Sub
'        End If

'        ' Allow only digits and a single decimal point
'        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
'            e.Handled = True
'            Exit Sub
'        End If

'        ' Allow only one decimal point
'        If e.KeyChar = "."c AndAlso textBox.Text.Contains(".") Then
'            e.Handled = True
'            Exit Sub
'        End If

'        ' Allow up to two decimal places
'        If textBox.Text.Contains(".") Then
'            Dim parts() As String = textBox.Text.Split("."c)
'            If parts.Length > 1 AndAlso parts(1).Length >= 2 AndAlso textBox.SelectionStart > textBox.Text.IndexOf("."c) Then
'                e.Handled = True
'                Exit Sub
'            End If
'        End If

'        ' Temporarily accept the input to validate the range
'        Dim newText As String
'        If textBox.SelectionLength > 0 Then
'            newText = textBox.Text.Substring(0, textBox.SelectionStart) & e.KeyChar & textBox.Text.Substring(textBox.SelectionStart + textBox.SelectionLength)
'        Else
'            newText = textBox.Text.Insert(textBox.SelectionStart, e.KeyChar.ToString())
'        End If

'        ' Check if the new text is within the range 0 to less than 100
'        Dim value As Decimal
'        If Decimal.TryParse(newText, value) Then
'            If value < 0 OrElse value >= 100 Then
'                e.Handled = True
'                Exit Sub
'            End If
'        End If
'    End Sub
'    Private Sub txtPrice_TextChanged(sender As Object, e As EventArgs) Handles txtItemPrice.TextChanged, txtPriceEx.TextChanged
'        Const vatRate As Decimal = 0.12D

'        ' Disable the handler temporarily to avoid recursive triggering
'        RemoveHandler txtItemPrice.TextChanged, AddressOf txtPrice_TextChanged
'        RemoveHandler txtPriceEx.TextChanged, AddressOf txtPrice_TextChanged

'        If sender Is txtItemPrice AndAlso Not String.IsNullOrEmpty(txtItemPrice.Text) Then
'            Dim itemPrice As Decimal
'            If Decimal.TryParse(txtItemPrice.Text, itemPrice) Then
'                Dim priceExVAT As Decimal = itemPrice / (1 + vatRate)
'                txtPriceEx.Text = priceExVAT.ToString("F2") ' Format to 2 decimal places
'            End If
'        ElseIf sender Is txtPriceEx AndAlso Not String.IsNullOrEmpty(txtPriceEx.Text) Then
'            Dim priceEx As Decimal
'            If Decimal.TryParse(txtPriceEx.Text, priceEx) Then
'                Dim itemPrice As Decimal = priceEx * (1 + vatRate)
'                txtItemPrice.Text = itemPrice.ToString("F2") ' Format to 2 decimal places
'            End If
'        End If

'        ' Re-enable the handler
'        AddHandler txtItemPrice.TextChanged, AddressOf txtPrice_TextChanged
'        AddHandler txtPriceEx.TextChanged, AddressOf txtPrice_TextChanged
'    End Sub
'    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged, txtItemPrice.TextChanged, txtTaxRate.TextChanged, txtDiscounts.TextChanged
'        Try
'            ' Parse the input values
'            Dim itemPriceWithVAT As Decimal = If(Decimal.TryParse(txtItemPrice.Text, itemPriceWithVAT), itemPriceWithVAT, 0)
'            Dim quantity As Decimal = If(Decimal.TryParse(txtQty.Text, quantity), quantity, 0)
'            Dim vatRate As Decimal = 12 ' VAT rate is 12%
'            Dim taxRate As Decimal = If(Decimal.TryParse(txtTaxRate.Text, taxRate), taxRate, 0)
'            Dim discountRate As Decimal = If(Decimal.TryParse(txtDiscounts.Text, discountRate), discountRate, 0) / 100


'            ' Calculate the total price with VAT
'            Dim subtotalBeforeDiscount As Decimal = itemPriceWithVAT * quantity

'            ' Calculate the discount amount
'            discount = subtotalBeforeDiscount * discountRate

'            ' Apply the discount
'            subtotaltaxincluded = subtotalBeforeDiscount - discount

'            ' Calculate the VAT
'            vat = subtotaltaxincluded * vatRate / (100 + vatRate)

'            ' Calculate the price without VAT
'            subtotaltaxexcluded = subtotaltaxincluded - vat

'            ' Calculate the withholding tax
'            withheld = (subtotaltaxexcluded * taxRate / 100) * (-1)

'            ' Calculate the expanded withholding tax (EWT)
'            ewt = (subtotaltaxexcluded * ewtrate / 100) * (-1)

'            ' Calculate the summation of withheld and ewt
'            Dim totaldeduction As Decimal = withheld + ewt

'            ' Calculate the subtotal including the total deduction
'            subtotal = subtotaltaxincluded + totaldeduction

'            ' Display the results in the corresponding text boxes or labels
'            txtSubtotal.Text = subtotalBeforeDiscount.ToString("N2")
'            txtTotalDeduction.Text = totaldeduction.ToString("N2")

'        Catch ex As Exception
'            ' Handle any parsing errors or other exceptions
'            MessageBox.Show("Error in calculation: " & ex.Message)
'        End Try
'    End Sub

'    Private Sub btnRemoveFile_Click(sender As Object, e As EventArgs) Handles btnRemoveFile.Click
'        ' Check if any row is selected
'        If dgvAttachment.SelectedRows.Count > 0 Then
'            ' Remove the selected row from the DataTable
'            For Each row As DataGridViewRow In dgvAttachment.SelectedRows
'                dtAttachments.Rows.RemoveAt(row.Index)
'            Next
'        Else
'            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End If

'        ' Refresh the DataGridView
'        dgvAttachment.DataSource = dtAttachments
'    End Sub
'    Private Sub dgvAttachment_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgvAttachment.DataError
'        ' Suppress data errors to avoid the default error dialog
'        e.ThrowException = False

'    End Sub
'    Private Sub DisplayImage(fileData As Byte())
'        Try
'            ' Convert the byte array to an image
'            Using ms As New MemoryStream(fileData)
'                PictureBox1.Image = Image.FromStream(ms)
'            End Using

'            ' Display the image in the PictureBox
'            PictureBox1.Visible = True
'            AxAcroPDF1.Visible = False
'        Catch ex As Exception
'            MessageBox.Show("Error displaying image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End Try
'    End Sub
'    Private Sub DisplayPDF(fileData As Byte(), fileName As String)
'        Try
'            ' Save the PDF to a temporary file
'            Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), fileName)
'            File.WriteAllBytes(tempFilePath, fileData)

'            ' Load the PDF in the AxAcroPDF control
'            AxAcroPDF1.LoadFile(tempFilePath)
'            AxAcroPDF1.Visible = True
'            PictureBox1.Visible = False
'        Catch ex As Exception
'            MessageBox.Show("Error displaying PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End Try
'    End Sub
'    Private Sub dgvAttachment_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAttachment.CellClick
'        ' Ensure the clicked cell is not a header cell
'        If e.RowIndex >= 0 Then
'            Try
'                ' Get the selected row
'                Dim row As DataGridViewRow = dgvAttachment.Rows(e.RowIndex)
'                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
'                Dim fileName As String = row.Cells("Data Name").Value.ToString()
'                Dim fileType As String = row.Cells("Data Type").Value.ToString().ToLower()

'                ' Handle the display based on file type
'                Select Case fileType
'                    Case "pdf"
'                        ' Display PDF in AxAcroPDF
'                        DisplayPDF(fileData, fileName)
'                    Case "jpg", "jpeg", "png", "bmp", "gif"
'                        ' Display image in PictureBox
'                        DisplayImage(fileData)
'                    Case Else
'                        ' Display default message or image
'                        DisplayDefault()
'                End Select
'            Catch ex As Exception
'                MessageBox.Show("Error displaying attachment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'            End Try
'        End If
'    End Sub
'    Private Sub btnDownloadFile_Click(sender As Object, e As EventArgs) Handles btnDownloadFile.Click
'        ' Check if any row is selected
'        If dgvAttachment.SelectedRows.Count = 1 Then
'            Try
'                ' Get the selected row
'                Dim row As DataGridViewRow = dgvAttachment.SelectedRows(0)
'                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
'                Dim fileName As String = row.Cells("Data Name").Value.ToString()
'                Dim fileType As String = row.Cells("Data Type").Value.ToString()

'                ' Show the SaveFileDialog to specify where to save the file
'                Using sfd As New SaveFileDialog()
'                    sfd.FileName = fileName
'                    sfd.Filter = $"{fileType.ToUpper()} Files|*.{fileType}|All Files|*.*"

'                    ' Save the file if the user clicks OK
'                    If sfd.ShowDialog() = DialogResult.OK Then
'                        File.WriteAllBytes(sfd.FileName, fileData)
'                        MessageBox.Show("File downloaded successfully.", "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
'                    End If
'                End Using
'            Catch ex As Exception
'                MessageBox.Show("Error downloading file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'            End Try
'        Else
'            MessageBox.Show("Please select a row to download.", "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End If
'    End Sub
'    Private Sub btnAttachFile_Click(sender As Object, e As EventArgs) Handles btnAttachFile.Click
'        Using ofd As New OpenFileDialog
'            ' Set the file dialog properties
'            ofd.Filter = "All Files (*.*)|*.*"
'            ofd.Multiselect = False

'            ' Show the dialog and check if the user selected a file
'            If ofd.ShowDialog() = DialogResult.OK Then
'                Try
'                    ' Get the selected file
'                    Dim filePath As String = ofd.FileName
'                    Dim fileName As String = Path.GetFileName(filePath)
'                    Dim fileType As String = Path.GetExtension(filePath).TrimStart(".")
'                    Dim fileData As Byte() = File.ReadAllBytes(filePath)

'                    ' Add the file data to the DataTable
'                    dtAttachments.Rows.Add(fileData, fileName, fileType)

'                    ' Refresh the DataGridView
'                    dgvAttachment.DataSource = dtAttachments
'                Catch ex As Exception
'                    MessageBox.Show("Error attaching file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'                End Try
'            End If
'        End Using
'    End Sub
'    Private Sub btnEditSearchField_Click(sender As Object, e As EventArgs)

'        If dgItemList.SelectedRows.Count > 0 Then

'            Dim selectedRow As DataGridViewRow = dgItemList.SelectedRows(0)


'            Dim item As String = cbxItemlist.Text
'            Dim chargeAccount As String = cbxChargeAccount.Text
'            Dim secondAccount As String = ComboBox1.Text
'            Dim qty As Decimal
'            Dim unitPrice As Decimal
'            Dim unit As String = cbxUnitList.Text
'            Dim subTotal As Decimal
'            Dim taxSubtotal As Decimal
'            Dim itemID As String = txtItemID.Text
'            Dim unitID As String = txtUnitID.Text
'            Dim chargeAccountID As String = txtBudgetID.Text
'            Dim secondAccountID As String = txtAccountID.Text
'            Dim taxRate As Decimal

'            If Decimal.TryParse(txtQty.Text, qty) AndAlso Decimal.TryParse(txtItemPrice.Text, unitPrice) AndAlso Decimal.TryParse(txtTaxRate.Text, taxRate) Then
'                Dim taxMultiplier As Decimal = taxRate / 100
'                Dim taxPrice As Decimal = unitPrice * taxMultiplier
'                Dim taxedPrice As Decimal = taxPrice + unitPrice
'                taxSubtotal = taxedPrice * qty
'                subTotal = qty * unitPrice
'            Else
'                MessageBox.Show("Please enter valid Quantity and Unit Price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'                Return
'            End If


'            Dim formattedSubTotal As String = subTotal.ToString("F2")

'            With selectedRow
'                .Cells("Item ID").Value = itemID
'                .Cells("Item").Value = item
'                .Cells("Charge Account ID").Value = chargeAccountID
'                .Cells("Charge Account").Value = chargeAccount
'                .Cells("Second Account ID").Value = secondAccountID
'                .Cells("Second Account").Value = secondAccount
'                .Cells("Quantity").Value = qty
'                .Cells("Item Unit ID").Value = unitID
'                .Cells("Item Unit").Value = unit
'                .Cells("Price").Value = unitPrice
'                .Cells("TAX Code ID").Value = txtTaxCodeID.Text
'                .Cells("Tax Name").Value = cbxTaxCode.Text
'                .Cells("Tax Rate").Value = txtTaxRate.Text
'                .Cells("Sub-Total").Value = formattedSubTotal
'                .Cells("Tax Included").Value = taxSubtotal.ToString("F2")
'            End With


'            dgItemList.Refresh()


'            Dim selectedValue As String = cbxChargeAccount.Text
'            UpdateBudgetBalance(selectedValue)
'            subArrangeGridItem()

'        Else
'            MessageBox.Show("Please select a row to edit.", "Edit Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End If
'    End Sub

'    Private Sub btnAddSearchField_Click(sender As Object, e As EventArgs) Handles btnAddSearchField.Click
'        Dim item As String = cbxItemlist.Text
'        Dim chargeAccount As String = cbxChargeAccount.Text
'        Dim secondAccount As String = ComboBox1.Text
'        Dim secondAccountID As String = txtAccountID.Text
'        Dim qty As Decimal = txtQty.Text
'        Dim unitPrice As Decimal = txtItemPrice.Text
'        Dim unit As String = cbxUnitList.Text
'        Dim taxSubtotal As Decimal
'        Dim itemID As String = txtItemID.Text
'        Dim unitID As String = txtUnitID.Text
'        Dim chargeAccountID As String = txtBudgetID.Text
'        Dim taxRate As Decimal
'        Dim discounts As Decimal = txtDiscounts.Text




'        Dim uniqueID As String = funGenerateUniqueID()

'        If cbxNormalBalance.Text = "Debit" Then
'            debit = subtotal
'            credit = 0
'            dtItemList.Rows.Add(uniqueID, itemID, item, chargeAccountID, secondAccountID, chargeAccount, secondAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal.Text, ewtrate, discount, discounts, subtotal, txtPriceEx.Text)
'        ElseIf cbxNormalBalance.Text = "Credit" Then
'            debit = 0
'            credit = subtotal
'            dtItemList.Rows.Add(uniqueID, itemID, item, chargeAccountID, secondAccountID, chargeAccount, secondAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal.Text, ewtrate, discount, discounts, subtotal, txtPriceEx.Text)
'        End If


'        dgItemList.DataSource = dtItemList

'        Dim selectedValue As String = cbxChargeAccount.Text
'        UpdateBudgetBalance(selectedValue)
'        subArrangeGridItem()
'    End Sub


'    Private Sub dgItemList_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles dgItemList.RowsRemoved
'        Dim selectedValue As String
'        Try
'            If cbxChargeAccount.SelectedItem IsNot Nothing Then
'                selectedValue = cbxChargeAccount.SelectedItem.ToString()
'            End If

'            UpdateBudgetBalance(selectedValue)

'        Catch ex As System.NullReferenceException
'            ' Handle NullReferenceException if necessary
'            ' Log the exception or handle it appropriately
'            UpdateBudgetBalance(selectedValue)
'        Catch ex As System.Data.RowNotInTableException
'            ' Handle the exception if needed, or simply log it
'        End Try
'    End Sub

'    Private Sub dgItemList_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles dgItemList.RowsAdded
'        Dim selectedValue As String
'        Try
'            If cbxChargeAccount.SelectedItem IsNot Nothing Then
'                selectedValue = cbxChargeAccount.SelectedItem.ToString()
'            End If

'            UpdateBudgetBalance(selectedValue)

'        Catch ex As System.NullReferenceException
'            ' Handle NullReferenceException if necessary
'            ' Log the exception or handle it appropriately
'            UpdateBudgetBalance(selectedValue)
'        Catch ex As System.Data.RowNotInTableException
'            ' Handle the exception if needed, or simply log it
'        End Try
'    End Sub

'    Private Sub btnRemoveSearchField_Click(sender As Object, e As EventArgs) Handles btnRemoveSearchField.Click
'        ' Check if any row is selected
'        If dgItemList.SelectedRows.Count > 0 Then
'            ' Collect unique IDs of selected rows
'            Dim uniqueIDs As New List(Of String)

'            For Each row As DataGridViewRow In dgItemList.SelectedRows
'                If row.Index >= 0 AndAlso row.Index < dtItemList.Rows.Count Then
'                    Dim uniqueID As String = dtItemList.Rows(row.Index)("uniqueID").ToString()
'                    If Not uniqueIDs.Contains(uniqueID) Then
'                        uniqueIDs.Add(uniqueID)
'                    End If
'                End If
'            Next

'            ' Remove all rows with the collected unique IDs
'            For Each uniqueID In uniqueIDs
'                For i As Integer = dtItemList.Rows.Count - 1 To 0 Step -1
'                    If dtItemList.Rows(i)("uniqueID").ToString() = uniqueID Then
'                        dtItemList.Rows.RemoveAt(i)
'                    End If
'                Next
'            Next

'            ' Update budget balance if needed
'            Try
'                Dim selectedValue As String = cbxChargeAccount.SelectedItem.ToString()
'                UpdateBudgetBalance(selectedValue)
'            Catch ex As System.Data.RowNotInTableException
'                ' Handle exception if needed
'            End Try
'        Else
'            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End If

'        ' Refresh the DataGridView
'        dgItemList.DataSource = dtItemList
'    End Sub

'    'Private Sub subComboBoxForEmployee()
'    '    Try
'    '        strSQL = "SELECT a.ID, a.[First Name], a.[Middle Name], a.[Last Name], a.[Department ID], b.Name As 'Department' FROM [Employee] As a " &
'    '             "INNER JOIN [Department] As b On a.[Department ID] = b.ID " &
'    '             "WHERE (a.Active = 1)"
'    '        dt = funExecuteQuery(strSQL)

'    '        cbxRequestor.Items.Clear()


'    '        If dt.Rows.Count > 0 Then
'    '            For i As Integer = 0 To dt.Rows.Count - 1
'    '                Dim columnstrID As String = dt.Rows(i)("ID").ToString()
'    '                Dim columnValue As String = dt.Rows(i)("Department").ToString()
'    '                Dim columnTwoValue As String = dt.Rows(i)("First Name").ToString()
'    '                Dim columnThreeValue As String = dt.Rows(i)("Middle Name").ToString()
'    '                Dim columnFourValue As String = dt.Rows(i)("Last Name").ToString()
'    '                Dim columnFiveValue As String = dt.Rows(i)("Department ID").ToString()

'    '                ' Concatenate the values of columnTwoValue, columnThreeValue, and columnFourValue
'    '                Dim concatenatedValue As String = columnTwoValue & " " & columnThreeValue & " " & columnFourValue

'    '                ' Add the concatenated value to the combo box items
'    '                cbxRequestor.Items.Add(concatenatedValue)

'    '                ' Add the column values to the dictionaries with the concatenated value as the key
'    '                columnID(concatenatedValue) = columnstrID
'    '                columnDepartment(concatenatedValue) = columnValue
'    '                columnFirstName(concatenatedValue) = columnTwoValue
'    '                columnMiddleName(concatenatedValue) = columnThreeValue
'    '                columnLastName(concatenatedValue) = columnFourValue
'    '                columnDepartmentID(concatenatedValue) = columnFiveValue
'    '            Next

'    '            ' Select the first item in the combo box if there are items
'    '            If cbxRequestor.Items.Count > 0 Then
'    '                cbxRequestor.SelectedIndex = 0
'    '            End If

'    '            ' Retrieve and display the selected item's details
'    '            Dim selectedValue As String = cbxRequestor.SelectedItem.ToString()
'    '            If columnID.ContainsKey(selectedValue) Then
'    '                txtDepartment.Text = columnDepartment(selectedValue)
'    '                varDepartmentID = columnDepartmentID(selectedValue)
'    '            End If

'    '        Else
'    '            ' Clear the display fields if there are no items
'    '        End If

'    '        AddHandler cbxRequestor.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
'    '                                                          Dim selectedValue As String = cbxRequestor.SelectedItem.ToString()
'    '                                                          If columnDepartment.ContainsKey(selectedValue) Then
'    '                                                              txtDepartment.Text = columnDepartment(selectedValue)
'    '                                                          Else
'    '                                                              txtDepartment.Text = ""
'    '                                                          End If
'    '                                                          If columnDepartmentID.ContainsKey(selectedValue) Then
'    '                                                              varDepartmentID = columnDepartmentID(selectedValue)
'    '                                                          End If
'    '                                                      End Sub

'    '    Catch ex As Exception
'    '        ' Display error message if an exception occurs
'    '        MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'    '    End Try
'    'End Sub
'    Private Sub subComboBoxLoadforTwoColumn(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox, ByVal IDdisplay As TextBox)
'        Try
'            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & ", " & strDatabaseColumnTwo & " FROM [" & strDatabaseTable & "] WHERE Active = 1"
'            dt = funExecuteQuery(strSQL)
'            cbxParam.Items.Clear()

'            Dim columnMapping As New Dictionary(Of String, String)
'            Dim columnMappingTwo As New Dictionary(Of String, String)
'            If dt.Rows.Count > 0 Then
'                For i As Integer = 0 To dt.Rows.Count - 1
'                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
'                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
'                    Dim columnThreeValue As String = dt.Rows(i)(strDatabaseID).ToString()
'                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
'                    columnMapping(columnValue) = columnTwoValue
'                    columnMappingTwo(columnValue) = columnThreeValue
'                Next

'                If cbxParam.Items.Count > 0 Then
'                    cbxParam.SelectedIndex = 0
'                End If
'                txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())
'                IDdisplay.Text = columnMappingTwo(cbxParam.SelectedItem.ToString())
'            End If
'            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
'                                                          Dim selectedValue As String = cbxParam.SelectedItem.ToString()
'                                                          If columnMapping.ContainsKey(selectedValue) Then
'                                                              txtDisplay.Text = columnMapping(selectedValue)
'                                                          End If
'                                                          If columnMappingTwo.ContainsKey(selectedValue) Then
'                                                              IDdisplay.Text = columnMappingTwo(selectedValue)
'                                                          End If
'                                                      End Sub
'        Catch ex As Exception
'            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End Try
'    End Sub
'    Private Sub subComboLoadAddress()
'        Try
'            strSQL = "SELECT a.Name, a.[Street Address], a.[Barangay ID], b.Name AS 'Barangay', " &
'                 "a.[Municipality ID], c.Name AS 'Municipality', d.Name AS 'Region', " &
'                 "a.[Region ID], a.[ZIP Code] " &
'                 "FROM Customer AS a " &
'                 "LEFT JOIN Barangay AS b ON a.[Barangay ID] = b.ID " &
'                 "LEFT JOIN Municipality AS c ON a.[Municipality ID] = c.Code " &
'                 "LEFT JOIN Region AS d ON a.[Region ID] = d.Code " &
'                 "WHERE a.Active = 1"

'            dt = funExecuteQuery(strSQL)
'            cbxVendorCustomer.Items.Clear()

'            Dim streetMapping As New Dictionary(Of String, String)

'            If dt.Rows.Count > 0 Then
'                For Each row As DataRow In dt.Rows
'                    Dim name As String = row("Name").ToString()
'                    Dim streetAddress As String = row("Street Address").ToString()
'                    Dim barangay As String = row("Barangay").ToString()
'                    Dim municipality As String = row("Municipality").ToString()
'                    Dim region As String = row("Region").ToString()
'                    Dim zipCode As String = row("ZIP Code").ToString()

'                    Dim concatenatedString As String = $"{streetAddress}, {barangay}, {municipality}, {region}, {zipCode}"
'                    cbxVendorCustomer.Items.Add(name)
'                    streetMapping(name) = concatenatedString
'                Next

'                If cbxVendorCustomer.Items.Count > 0 Then
'                    cbxVendorCustomer.SelectedIndex = 0
'                End If

'                Dim selectedCustomer As String = cbxVendorCustomer.SelectedItem.ToString()
'                txtBillingAddress.Text = streetMapping(selectedCustomer)
'                txtShippingAddress.Text = streetMapping(selectedCustomer)

'                AddHandler cbxVendorCustomer.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
'                                                                       Dim selectedValue As String = cbxVendorCustomer.SelectedItem.ToString()
'                                                                       If streetMapping.ContainsKey(selectedValue) Then
'                                                                           txtBillingAddress.Text = streetMapping(selectedValue)
'                                                                           txtShippingAddress.Text = streetMapping(selectedValue)
'                                                                       End If
'                                                                   End Sub
'            End If
'        Catch ex As Exception
'            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End Try
'    End Sub

'    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
'        strSQL = "SELECT " & strDatabaseColumn & " FROM [" & strDatabaseTable & "] WHERE Active = 1"

'        dt = funExecuteQuery(strSQL)

'        cbxParam.Items.Clear()
'        If dt.Rows.Count > 0 Then
'            For i = 0 To dt.Rows.Count - 1
'                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
'            Next
'            cbxParam.SelectedIndex = 0
'        End If
'    End Sub
'    Private Sub subComboBoxLoadforItemwithtax(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
'        Dim columnMapping As New Dictionary(Of String, String)()
'        Dim columnMappingTwo As New Dictionary(Of String, String)
'        Dim ChargeMapping As New Dictionary(Of String, String)()
'        Dim ewtMapping As New Dictionary(Of String, String)()
'        Dim idparam As String = ""

'        Try
'            strSQL = "SELECT a.[" & strDatabaseID & "], a.[" & strDatabaseColumn & "], a.[TAX Code ID], b.Code As 'Tax Code', a.[Charge Account ID], c.Name As 'Charge Account', a.EWT " &
'            "FROM [" & strDatabaseTable & "] As a " &
'            "INNER JOIN [Tax Code] As b On a.[TAX Code ID] = b.ID " &
'            "INNER JOIN Budget As c On a.[Charge Account ID] = c.ID " &
'            "WHERE a.Active = 1"
'            dt = funExecuteQuery(strSQL)
'            cbxParam.Items.Clear()

'            If dt.Rows.Count > 0 Then
'                For i As Integer = 0 To dt.Rows.Count - 1
'                    Dim idValue As String = dt.Rows(i)(strDatabaseID).ToString()
'                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
'                    Dim columnValueTwo As String = dt.Rows(i)("Tax Code").ToString()
'                    Dim ChargeAccount As String = dt.Rows(i)("Charge Account").ToString()
'                    Dim ewt As String = dt.Rows(i)("EWT").ToString()

'                    If Not cbxParam.Items.Contains(columnValue) Then
'                        cbxParam.Items.Add(columnValue)
'                    End If


'                    columnMapping(columnValue) = idValue
'                    columnMappingTwo(columnValue) = columnValueTwo
'                    ChargeMapping(columnValue) = ChargeAccount
'                    ewtMapping(columnValue) = ewt
'                Next


'                If cbxParam.Items.Count > 0 Then
'                    cbxParam.SelectedIndex = 0
'                    txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())
'                    cbxTaxCode.Text = columnMappingTwo(cbxParam.SelectedItem.ToString())
'                    cbxChargeAccount.Text = ChargeMapping(cbxParam.SelectedItem.ToString())
'                    ewtrate = ewtMapping(cbxParam.SelectedItem.ToString())
'                End If
'            End If


'            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
'                                                          Dim cbx As ComboBox = DirectCast(sender, ComboBox)
'                                                          Dim selectedValue As String = cbx.SelectedItem.ToString()

'                                                          If columnMapping.ContainsKey(selectedValue) Then
'                                                              txtDisplay.Text = columnMapping(selectedValue)
'                                                          Else
'                                                              txtDisplay.Text = ""
'                                                          End If
'                                                          If columnMappingTwo.ContainsKey(selectedValue) Then
'                                                              cbxTaxCode.Text = columnMappingTwo(selectedValue)
'                                                          End If
'                                                          If ChargeMapping.ContainsKey(selectedValue) Then
'                                                              cbxChargeAccount.Text = ChargeMapping(selectedValue)
'                                                          End If
'                                                          If ewtMapping.ContainsKey(selectedValue) Then
'                                                              ewtrate = ewtMapping(selectedValue)
'                                                          End If
'                                                      End Sub
'        Catch ex As Exception
'            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End Try
'    End Sub
'    Private Sub subComboBoxLoadforItem(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
'        Dim columnMapping As New Dictionary(Of String, String)()
'        Dim idparam As String = ""

'        Try
'            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & " FROM [" & strDatabaseTable & "] WHERE Active = 1"
'            dt = funExecuteQuery(strSQL)
'            cbxParam.Items.Clear()

'            If dt.Rows.Count > 0 Then
'                For i As Integer = 0 To dt.Rows.Count - 1
'                    Dim idValue As String = dt.Rows(i)(strDatabaseID).ToString()
'                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()


'                    If Not cbxParam.Items.Contains(columnValue) Then
'                        cbxParam.Items.Add(columnValue)
'                    End If


'                    columnMapping(columnValue) = idValue
'                Next


'                If cbxParam.Items.Count > 0 Then
'                    cbxParam.SelectedIndex = 0
'                    txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())

'                End If
'            End If


'            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
'                                                          Dim cbx As ComboBox = DirectCast(sender, ComboBox)
'                                                          Dim selectedValue As String = cbx.SelectedItem.ToString()

'                                                          If columnMapping.ContainsKey(selectedValue) Then
'                                                              txtDisplay.Text = columnMapping(selectedValue)
'                                                          Else

'                                                              txtDisplay.Text = ""
'                                                          End If
'                                                      End Sub
'        Catch ex As Exception
'            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End Try
'    End Sub

'    Private Sub subComboBoxLoadforTotal(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
'        Dim columnMapping As New Dictionary(Of String, String)()
'        Dim idparam As String = ""

'        Try
'            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & " FROM [" & strDatabaseTable & "] WHERE Active = 1"
'            dt = funExecuteQuery(strSQL)
'            cbxParam.Items.Clear()

'            If dt.Rows.Count > 0 Then
'                For i As Integer = 0 To dt.Rows.Count - 1
'                    Dim idValue As String = dt.Rows(i)(strDatabaseID).ToString()
'                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()


'                    If Not cbxParam.Items.Contains(columnValue) Then
'                        cbxParam.Items.Add(columnValue)
'                    End If


'                    columnMapping(columnValue) = idValue
'                Next


'                If cbxParam.Items.Count > 0 Then
'                    cbxParam.SelectedIndex = 0
'                    txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())

'                End If
'            End If


'            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
'                                                          Dim cbx As ComboBox = DirectCast(sender, ComboBox)
'                                                          Dim selectedValue As String = cbx.SelectedItem.ToString()
'                                                          If dtItemList Is Nothing Then

'                                                          Else
'                                                              UpdateBudgetBalance(selectedValue)
'                                                          End If
'                                                          If columnMapping.ContainsKey(selectedValue) Then
'                                                              txtDisplay.Text = columnMapping(selectedValue)
'                                                          Else

'                                                              txtDisplay.Text = ""
'                                                          End If
'                                                      End Sub
'        Catch ex As Exception
'            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        End Try
'    End Sub
'    Private Sub subsummationsubtotal()
'        Dim grandTotalSum As Decimal = 0
'        Try
'            For Each row As DataRow In dtItemList.Rows
'                If row.RowState <> DataRowState.Deleted Then
'                    Dim subTotal As Decimal = Convert.ToDecimal(row("Vat Included"))
'                    grandTotalSum += subTotal
'                End If
'                txtGrandTotal.Text = grandTotalSum
'            Next
'        Catch ex As Exception

'        End Try
'    End Sub
'    Private Sub UpdateBudgetBalance(selectedValue As String)

'        If selectedValue Is Nothing Or selectedValue = String.Empty Or selectedValue = "" Then
'            subsummationsubtotal()
'        Else
'            Dim parameters() As SqlParameter
'            Dim totalSum As Decimal = 0

'            strSQLTotal = "SELECT a.Name, SUM(a.January) AS January, SUM(a.February) AS February, " &
'        "SUM(a.March) AS March, SUM(a.April) AS April, SUM(a.May) AS May, SUM(a.June) AS June, SUM(a.July) AS July, " &
'        "SUM(a.August) AS August, SUM(a.September) AS September, SUM(a.October) AS October, SUM(a.November) AS November, " &
'        "SUM(a.December) AS December " &
'        "FROM Budget As a " &
'        "INNER JOIN [Fiscal Year] As b On a.[Fiscal Year ID] = b.ID " &
'        "INNER JOIN [Department] As c On a.[Department ID] = c.ID " &
'        "INNER JOIN [SubDepartment] As d On a.[SubDepartment ID] = d.ID " &
'        "INNER JOIN [Chart of Accounts] As e On a.[Chart of Accounts ID] = e.ID " &
'        "WHERE (a.Active = 1) AND (LOWER(a.Name) LIKE LOWER(@Name)) " &
'        "GROUP BY a.Name"

'            parameters = {
'            New SqlParameter("@Name", selectedValue)
'        }

'            dtTotal = funExecuteQueryImage(strSQLTotal, parameters)
'            Dim dr As DataRow = dtTotal.Rows(0)

'            totalSum += Convert.ToDecimal(dr("January").ToString())
'            totalSum += Convert.ToDecimal(dr("February").ToString())
'            totalSum += Convert.ToDecimal(dr("March").ToString())
'            totalSum += Convert.ToDecimal(dr("April").ToString())
'            totalSum += Convert.ToDecimal(dr("May").ToString())
'            totalSum += Convert.ToDecimal(dr("June").ToString())
'            totalSum += Convert.ToDecimal(dr("July").ToString())
'            totalSum += Convert.ToDecimal(dr("August").ToString())
'            totalSum += Convert.ToDecimal(dr("September").ToString())
'            totalSum += Convert.ToDecimal(dr("October").ToString())
'            totalSum += Convert.ToDecimal(dr("November").ToString())
'            totalSum += Convert.ToDecimal(dr("December").ToString())

'            Dim varTotalAmount As String = totalSum.ToString()
'            Dim total As Decimal

'            Decimal.TryParse(varTotalAmount, total)


'            Dim sums As Tuple(Of Decimal, Decimal) = CalculateSummationByChargeAccount(selectedValue)
'            Dim chargeAccountSum As Decimal = sums.Item1
'            Dim grandTotalSum As Decimal = sums.Item2
'            txtTotal.Text = chargeAccountSum.ToString("N2")
'            txtGrandTotal.Text = grandTotalSum.ToString("N2")

'            Dim budgetBalance As Decimal = total - chargeAccountSum
'            txtBudgetBalance.Text = budgetBalance.ToString("N2")
'        End If

'    End Sub

'    Public Function CalculateSummationByChargeAccount(selectedChargeAccount As String) As Tuple(Of Decimal, Decimal)
'        Dim chargeAccountSum As Decimal = 0
'        Dim grandTotalSum As Decimal = 0
'        Dim taxexcluded As Decimal = 0
'        Dim creditTotal As Decimal = 0
'        Dim debitTotal As Decimal = 0
'        Dim totalAmount As Decimal = 0
'        Dim totalDiscounts As Decimal = 0
'        Dim totalWithheld As Decimal = 0
'        Dim totalEWT As Decimal = 0
'        Dim totalDeduction As Decimal = 0
'        Dim totalVat As Decimal = 0
'        Dim processedUniqueIDs As New HashSet(Of String)

'        Try
'            ' Loop through the DataTable and sum the "Sub Total" for the matching "Charge Account" and the grand total
'            For Each row As DataRow In dtItemList.Rows
'                If row.RowState <> DataRowState.Deleted Then
'                    Dim uniqueID As String = row("uniqueID").ToString()
'                    Dim Credit As Decimal = Convert.ToDecimal(row("Credit"))
'                    creditTotal += Credit
'                    varTotalCredit = creditTotal

'                    Dim Debit As Decimal = Convert.ToDecimal(row("Debit"))
'                    debitTotal += Debit
'                    varTotalDebit = debitTotal
'                    If Not processedUniqueIDs.Contains(uniqueID) Then
'                        processedUniqueIDs.Add(uniqueID)

'                        Dim subTotal As Decimal = Convert.ToDecimal(row("Sub-Total"))
'                        grandTotalSum += subTotal
'                        If row("Charge Account").ToString() = selectedChargeAccount Then
'                            chargeAccountSum += subTotal
'                        End If

'                        Dim vat As Decimal = Convert.ToDecimal(row("Vat-Total"))
'                        totalVat += vat
'                        Dim taxex As Decimal = Convert.ToDecimal(row("Sub-Total Vat Ex"))
'                        taxexcluded += taxex
'                        Dim amountdue As Decimal = Convert.ToDecimal(row("Amount Due"))
'                        totalAmount += amountdue
'                        Dim discount As Decimal = Convert.ToDecimal(row("Discounts"))
'                        totalDiscounts += discount
'                        Dim withheld As Decimal = Convert.ToDecimal(row("Withheld Amount"))
'                        totalWithheld += withheld
'                        Dim ewt As Decimal = Convert.ToDecimal(row("EWT"))
'                        totalEWT += ewt
'                    End If
'                End If
'            Next
'        Catch ex As Exception
'            ' Handle the exception if needed, or simply log it
'        End Try
'        totalDeduction = totalWithheld + totalEWT
'        totalWithheldHeader = totalWithheld
'        totalEWTHeader = totalEWT
'        txtTotalAmountDue.Text = totalAmount.ToString("N2")
'        txtTotalDiscount.Text = totalDiscounts.ToString("N2")
'        txtTotalVat.Text = totalVat.ToString("N2")
'        txtTotalDedutionHeader.Text = totalDeduction.ToString("N2")
'        txtTaxEx.Text = taxexcluded.ToString("N2")
'        Return Tuple.Create(chargeAccountSum, grandTotalSum)
'    End Function
'    Private Sub subComboBoxLoadforDocument(ByVal strDatabasePrefix As String, ByVal strDatabaseCurrentNumber As String, ByVal strDatabaseSuffix As String, ByVal ID As String, ByVal txtDisplay As TextBox)
'        Try
'            ' Construct the SQL query with proper formatting
'            strSQL = "SELECT [" & strDatabasePrefix & "], [" & strDatabaseCurrentNumber & "], [" & strDatabaseSuffix & "] " &
'                 "FROM [Document Type] WHERE Active = 1 And ID = '" & ID & "'"

'            ' Execute the query and get the DataTable
'            dt = funExecuteQuery(strSQL)

'            ' Check if the DataTable has any rows
'            If dt.Rows.Count > 0 Then
'                ' Access the first row
'                Dim row As DataRow = dt.Rows(0)

'                ' Extract values from the columns
'                Dim prefix As String = row(strDatabasePrefix).ToString()
'                Dim currentnumber As Integer = Integer.Parse(row(strDatabaseCurrentNumber).ToString()) + 1
'                Dim suffix As String = row(strDatabaseSuffix).ToString()
'                doccurrentNumber = currentnumber
'                ' Concatenate the string and set the TextBox value
'                Dim concatenatedString As String = $"{prefix}-{currentnumber}{suffix}"
'                txtDisplay.Text = concatenatedString
'            Else
'                ' Handle case where no rows are returned
'                txtDisplay.Text = "No data found"
'            End If
'        Catch ex As Exception
'            ' Log or display the exception message
'            MessageBox.Show("An error occurred: " & ex.Message)
'        End Try
'    End Sub


'    'Common Controls ********************************************************************************************************************************

'    'Service Invoice ********************************************************************************************************************************

'    Private Sub subServiceInvoice()
'        ComboBox1.SelectedItem = "Accounts Receivable"
'        subComboBoxForEmployee()
'        subComboBoxLoadforTwoColumn("ID", "Name", "NumberOfDays", "Payment Terms", cbxPaymentTerms, txtdisplaynumberstobepaid, txtPID)
'        subComboBoxLoadforTwoColumn("ID", "Code", "Rate", "Tax Code", cbxTaxCode, txtTaxRate, txtTaxCodeID)
'        subComboLoadAddress()
'        subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "7", txtInvoiceNumber)

'        subComboBoxLoad("Name", "Payment Method", cbxPaymentMethod)
'        subComboBoxLoadforTotal("ID", "Name", "Budget", cbxChargeAccount, txtBudgetID)
'        subComboBoxLoadforTotal("ID", "Name", "Budget", ComboBox1, txtAccountID)
'        subComboBoxLoadforItem("ID", "Name", "Item Unit", cbxUnitList, txtUnitID)
'        subComboBoxLoadforItemwithtax("ID", "Name", "Item", cbxItemlist, txtItemID)

'        subdataGridViewLoadMain()
'                dgItemlistPopulate()
'        subArrangeGridAPAR()
'        dgAttachmentListPopulate()
'        subArrangeGridAttachment()
'        subArrangeGridItem()

'        gbxList.Enabled = True
'        gbxDetails.Enabled = False
'        boolAdd = True

'    End Sub

'    Private Sub subclearfields()
'        txtdisplaynumberstobepaid.Text = ""
'        txtTaxEx.Text = ""

'        txtPONumber.Text = ""
'        txtDRNumber.Text = ""
'        txtReference.Text = ""
'        cbxVendorCustomer.Text = ""
'        txtBillingAddress.Text = ""
'        txtShippingAddress.Text = ""
'        cbxPaymentTerms.Text = ""
'        cbxPaymentMethod.Text = ""
'        txtRemarks.Text = ""
'        txtGrandTotal.Text = ""
'        txtAmountReceived.Text = ""
'        cbxRequestor.Text = ""
'        txtDepartment.Text = ""
'        txtRemainingBalance.Text = ""

'    End Sub
'    'Service Invoice ********************************************************************************************************************************


'    'Order Receipt  ********************************************************************************************************************************
'    Private Sub subOrderReceipt()
'        ComboBox1.SelectedItem = "Accounts Receivable"
'        subComboBoxForEmployee()
'        subComboBoxLoadforTwoColumn("ID", "Code", "Rate", "Tax Code", cbxTaxCode, txtTaxRate, txtTaxCodeID)
'        subComboLoadAddress()
'        subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "8", txtInvoiceNumber)
'        subComboBoxLoadforItem("ID", "Name", "Item Unit", cbxUnitList, txtUnitID)
'        subComboBoxLoadforTotal("ID", "Name", "Budget", cbxChargeAccount, txtBudgetID)
'        subComboBoxLoadforTotal("ID", "Name", "Budget", ComboBox1, txtAccountID)
'        subComboBoxLoadforItem("ID", "Name", "Item Unit", cbxUnitList, txtUnitID)
'        subComboBoxLoadforItemwithtax("ID", "Name", "Item", cbxItemlist, txtItemID)
'        subdataGridViewLoadMain()
'        dgItemlistPopulate()
'        subArrangeGridAPAR()
'        dgAttachmentListPopulate()
'        subArrangeGridAttachment()
'        subArrangeGridItem()
'        gbxList.Enabled = True
'        gbxDetails.Enabled = False
'        boolAdd = True
'    End Sub

'    Private Sub frmAccountsReceivable_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        Top = 0
'        Left = 0
'        Label14.Text = "Choose a Transaction"
'        txtItemID.Visible = False
'        txtUnitID.Visible = False
'        txtTaxCodeID.Visible = False
'        txtBudgetID.Visible = False
'        ComboBox1.SelectedItem = "Accounts Receivable"
'        btnApprove.Visible = False
'        btnReject.Visible = False
'        subButtonEnable(False, False, False, False, False)
'    End Sub

'    Private Sub cbxNormalBalance_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxNormalBalance.SelectedIndexChanged
'        If cbxNormalBalance.Text = "Credit" Then
'            Label18.Text = "Debitted Account"
'        ElseIf cbxNormalBalance.Text = "Debit" Then
'            Label18.Text = "Creditted Account"
'        Else
'            Label18.Text = "Choose Account"
'        End If
'    End Sub
'    Private Function funNumberofApproverperSequence(linkid As String) As Integer
'        Try
'            Dim query As String = "SELECT [ID] FROM [dbo].[Approvers] Where [Link ID] = " & linkid & " "

'            Dim dt As DataTable = funExecuteQueryImage(query)

'            Return dt.Rows.Count
'        Catch ex As Exception
'            Return 0
'        End Try
'    End Function
'    Private Function funNumberofSequence() As Integer
'        Try
'            Dim query As String
'            Select Case ToolStripComboBox1.Text
'                Case "Sales Invoice"
'                    query = "SELECT a.ID FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID WHERE a.Active = 1 AND 
'LOWER(b.[Name]) LIKE '%Sales Invoice%'"
'                Case "Order Receipt / Delivery Receipt"
'                    query = "SELECT a.ID FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID WHERE a.Active = 1 AND 
'LOWER(b.[Name]) LIKE '%Order Receipt / Delivery Receipt%'"

'            End Select



'            Dim dt As DataTable = funExecuteQueryImage(query)

'            Return dt.Rows.Count

'        Catch ex As Exception
'            Return 0
'        End Try
'    End Function
'    Private Function funNumberofApprovedperSequence(linkid As String, sequenceOrder As Integer, invoiceLink As String) As Integer
'        sequenceOrder -= 1
'        Try
'            Dim query As String = "Select ID From [Approval Audit] Where [Link ID] = " & linkid & " AND [Sequence Order] = " & sequenceOrder & " AND [Invoice Link] = " & invoiceLink & " "
'            Dim dt As DataTable = funExecuteQueryImage(query)

'            Return dt.Rows.Count
'        Catch ex As Exception
'            Return 0
'        End Try

'    End Function
'    Private Function funListedAsApproved(linkid As String) As Boolean
'        Dim query As String = "SELECT COUNT(*) AS SequenceCount FROM [Approval Audit] WHERE [Link ID] = @LinkID AND [Position or Employee ID] = @EmployeeID AND [Invoice Link] = " & varLinkID & " "
'        Dim parameters As SqlParameter() = {
'        New SqlParameter("@LinkID", linkid),
'        New SqlParameter("@EmployeeID", userEmployeeID)
'    }

'        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

'        If dt.Rows.Count > 0 AndAlso Convert.ToInt32(dt.Rows(0)("SequenceCount")) > 0 Then
'            Return True
'        Else
'            Return False
'        End If
'    End Function

'    Private Function funListedAsApprover(linkid As String) As Boolean


'        Dim query As String = "SELECT [Position or Employee],[Position or Employee ID],[Amount From],[Amount To]
'  FROM [dbo].[Approvers] Where [Link ID] = " & linkid & " "
'        Dim dtapproverlist As DataTable = funExecuteQueryImage(query)
'        Dim condition As Integer
'        For Each row As DataRow In dtapproverlist.Rows


'            Dim positionEmployee As String = row("Position Or Employee")
'            Dim positionEmployeeID As Integer = row("Position or Employee ID")
'            Dim amountFrom As Decimal = row("Amount From")
'            Dim amountTo As Decimal = row("Amount To")


'            If (positionEmployee = "Position" AndAlso positionEmployeeID = userPositionID) OrElse (positionEmployee = "Employee" AndAlso positionEmployeeID = userEmployeeID) Then
'                If amountFrom <= varTotal And varTotal <= amountTo Then
'                    condition = +1
'                Else

'                End If
'            Else

'            End If
'        Next
'        If condition > 0 Then
'            Return True
'        Else
'            Return False

'        End If

'    End Function
'    Private Sub subApproval()
'        ' Get required approval conditions

'        Dim normalizedApprovalText As String = approvalText.Replace("–", "-")
'        Dim query As String
'        Select Case ToolStripComboBox1.Text
'            Case "Order Receipt / Delivery Receipt"
'                query = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
'  "FROM [Approval Matrix] AS a " &
'  "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
'  "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Order Receipt / Delivery Receipt%' AND a.[Sequence Level] = @condition"
'            Case "Sales Invoice"
'                query = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
'  "FROM [Approval Matrix] AS a " &
'  "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
'  "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Sales Invoice%' AND a.[Sequence Level] = @condition"
'        End Select


'        Dim parameters() As SqlParameter = {
'        New SqlParameter("@condition", normalizedApprovalText)
'    }

'        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

'        If dt.Rows.Count = 0 Then Exit Sub ' Early exit if no data is found

'        varApprovalLink = dt(0)("Link ID").ToString()
'        Dim approvalMode As String = dt(0)("All Or Majority").ToString()
'        Dim approvalRequired As Integer = CInt(dt(0)("Number of Approver"))
'        'Get if status is Posted or not
'        If varStatus <> "Posted" Then
'            'Approval Mode if all the listed approver per sequence needs to approve the item before posting or going to next sequence
'            If approvalMode = "All" Then

'                'Compare the number of sequence needed per item to the progress of the sequence per item: if this is the last sequence of the progress
'                If funNumberofSequence() = approvalProgress Then

'                    If funNumberofApproverperSequence(varApprovalLink) <= funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
'                        HideApprovalButtons()
'                    ElseIf funNumberofApproverperSequence(varApprovalLink) - 1 = funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
'                        If funListedAsApprover(varApprovalLink) Then
'                            If Not funListedAsApproved(varApprovalLink) Then

'                                btnApprove.Text = "Post"
'                                ShowApprovalButtons()
'                            Else
'                                HideApprovalButtons()
'                            End If
'                        Else
'                            HideApprovalButtons()
'                        End If
'                    ElseIf funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then

'                        If funListedAsApprover(varApprovalLink) Then
'                            If Not funListedAsApproved(varApprovalLink) Then


'                                btnApprove.Text = "Approve"
'                                ShowApprovalButtons()
'                            Else
'                                HideApprovalButtons()
'                            End If

'                        Else
'                            HideApprovalButtons()
'                        End If
'                    End If
'                    'Compare the number of sequence needed per item to the progress of the sequence per item: sequence before the last
'                ElseIf funNumberofSequence() > approvalProgress Then
'                    If funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
'                        If funListedAsApprover(varApprovalLink) Then
'                            If Not funListedAsApproved(varApprovalLink) Then


'                                btnApprove.Text = "Approve"
'                                ShowApprovalButtons()
'                            Else
'                                HideApprovalButtons()
'                            End If
'                        Else
'                            HideApprovalButtons()
'                        End If

'                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
'                        If funListedAsApprover(varApprovalLink) Then
'                            If Not funListedAsApproved(varApprovalLink) Then


'                                btnApprove.Text = "Approve"
'                                ShowApprovalButtons()
'                            Else
'                                HideApprovalButtons()
'                            End If
'                        Else
'                            HideApprovalButtons()
'                        End If

'                    End If

'                    'Approval Mode if only required number of approver sequence is needed before posting or going to next sequence
'                ElseIf approvalMode = "Majority" Then
'                    If funNumberofSequence() = approvalProgress Then
'                        If funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) = approvalRequired Then
'                            HideApprovalButtons()
'                        ElseIf approvalRequired - 1 = funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
'                            If funListedAsApprover(varApprovalLink) Then
'                                If Not funListedAsApproved(varApprovalLink) Then


'                                    btnApprove.Text = "Approve"
'                                    ShowApprovalButtons()
'                                Else
'                                    HideApprovalButtons()
'                                End If
'                            Else
'                                HideApprovalButtons()
'                            End If
'                        ElseIf approvalRequired > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
'                            If funListedAsApprover(varApprovalLink) Then
'                                If Not funListedAsApproved(varApprovalLink) Then


'                                    btnApprove.Text = "Approve"
'                                    ShowApprovalButtons()
'                                Else
'                                    HideApprovalButtons()
'                                End If
'                            Else
'                                HideApprovalButtons()
'                            End If
'                        End If

'                    End If
'                End If

'                'Else if the status is not posted
'            Else
'                HideApprovalButtons()
'            End If
'        End If
'    End Sub
'    Private Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
'        Dim reasonForRejection As String = String.Empty
'        Try
'            If dgvSearchFields.CurrentCell Is Nothing Then
'                MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'                Return
'            End If


'            If MessageBox.Show("Are you sure you want to reject this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
'                reasonForRejection = InputBox("Please provide a reason for rejection:", "Rejection Reason")
'                connectionSQL.Open()
'                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

'                Try
'                    Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
'                                                  "Status = 'Rejected' " &
'                                                  "WHERE ID = @ID"
'                    Dim apArUpdateParameters As SqlParameter() = {
'                    New SqlParameter("@ID", dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value)
'                }

'                    If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
'                        Throw New Exception("Failed to update [Transaction Table] table.")
'                    End If
'                    Dim approvalAuditCommand As String = "INSERT INTO [Approval Audit] ([Link ID], [Rejection Date],[Remarks],[Created By],[Created Date]) " &
'                                   "VALUES (@LinkID, GETDATE(), @Remarks, @CreatedBy, GETDATE())"

'                    Dim approvalAuditParameters As SqlParameter() = {
'                New SqlParameter("@LinkID", varApprovalLink),
'                New SqlParameter("@Remarks", reasonForRejection),
'                New SqlParameter("@CreatedBy", strUser)
'            }

'                    If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
'                        Throw New Exception("Failed to update [Approval Audit] table.")
'                    End If

'                    transaction.Commit()
'                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
'                    connectionSQL.Close()
'                    Select Case ToolStripComboBox1.Text
'                        Case "Sales Invoice"
'                            subServiceInvoice()
'                        Case "Order Receipt / Delivery Receipt"
'                            subOrderReceipt()
'                    End Select

'                Catch ex As Exception
'                    transaction.Rollback()
'                    MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
'                Finally
'                    connectionSQL.Close()
'                End Try
'            End If
'        Catch ex As Exception
'            MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
'            connectionSQL.Close()
'        End Try
'    End Sub


'    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
'        numberofApproverperSequence = (funNumberofApproverperSequence(varApprovalLink) - 1) - funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID)

'        If dgvSearchFields.CurrentCell Is Nothing Then
'            MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
'            Return
'        End If

'        If MessageBox.Show("Are you sure you want to Approve this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
'            connectionSQL.Open()

'            Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

'            Try
'                Dim apArUpdateCommand As String
'                Dim approvalAuditCommand As String

'                If btnApprove.Text = "Post" Then
'                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
'                                    "[Approval Progress] = @DocumentType, Status = 'Posted' " &
'                                    "WHERE ID = @ID"
'                ElseIf btnApprove.Text = "Approve" Then
'                    If numberofApproverperSequence = 0 Then

'                    Else
'                        approvalProgress -= 1
'                    End If

'                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
'                                    "[Approval Progress] = @DocumentType " &
'                                    "WHERE ID = @ID"
'                End If

'                Dim apArUpdateParameters As SqlParameter() = {
'                New SqlParameter("@ID", dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value),
'                New SqlParameter("@DocumentType", approvalProgress)
'            }

'                If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
'                    Throw New Exception("Failed to update [Transaction Table] table.")
'                End If

'                approvalAuditCommand = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Position or Employee],[Position or Employee ID], " &
'                                   "[Sequence Order],[Approval Order],[Approval Date],[Rejection Date],[Remarks],[Created By],[Created Date]) " &
'                                   "VALUES (@LinkID, @InvoiceLink, @PositionEmployee, @PositionEmployeeID, @SequenceOrder, @ApprovalOrder, GETDATE(), NULL, NULL, @CreatedBy, GETDATE())"

'                Dim approvalAuditParameters As SqlParameter() = {
'                New SqlParameter("@LinkID", varApprovalLink),
'                New SqlParameter("@InvoiceLink", varLinkID),
'                New SqlParameter("@PositionEmployee", "Employee"),
'                New SqlParameter("@PositionEmployeeID", userEmployeeID),
'                New SqlParameter("@SequenceOrder", approvalOrder),
'                New SqlParameter("@ApprovalOrder", numberofApproverperSequence),
'                New SqlParameter("@CreatedBy", strUser)
'            }

'                If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
'                    Throw New Exception("Failed to update [Approval Audit] table.")
'                End If

'                transaction.Commit()
'                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
'                connectionSQL.Close()
'                Select Case ToolStripComboBox1.Text
'                    Case "Sales Invoice"
'                        subServiceInvoice()
'                    Case "Order Receipt / Delivery Receipt"
'                        subOrderReceipt()
'                End Select


'            Catch ex As Exception
'                transaction.Rollback()
'                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
'            Finally
'                connectionSQL.Close()
'            End Try
'        End If
'    End Sub

'    Private Sub HideApprovalButtons()
'        btnApprove.Visible = False
'        btnReject.Visible = False
'    End Sub
'    Private Sub ShowApprovalButtons()
'        btnApprove.Visible = True
'        btnReject.Visible = True
'    End Sub



'End Class