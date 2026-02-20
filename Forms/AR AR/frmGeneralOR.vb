
Imports System.Data.SqlClient
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.ComTypes
Imports System.Security.Principal
Imports System.Text
Imports System.Web.Services
Imports System.Windows.Documents
Imports System.Xml
Imports AxAcroPDFLib
Imports CrystalDecisions.Shared
Imports CrystalDecisions.[Shared].Json
Imports MS.Internal
Imports Net.Pkcs11Interop.Common
Imports Org.BouncyCastle.Crypto.Parameters
Imports Org.BouncyCastle.Ocsp

Public Class frmGeneralOR
    Dim strSQL, strSQLTotal, strSQLAttachment, varLinkID, strSQLItem As String
    Dim lngAccessID As Long = 32
    Dim lngDataGridIndex As Long
    Dim boolAdd As Boolean
    Dim varName, varDepartmentID, varTotalAmount, doccurrentNumber As String
    Dim dt, dtTotal, dtAttachments, dtList As DataTable
    Public dtItemList As DataTable
    Dim varTotalCredit, varTotalDebit As Decimal
    Dim totalWithheldHeader, totalEWTHeader As Decimal
    Dim withheld, ewt, vat, ewtrate, subtotal, credit, debit, discount, amountdue, vatex As Decimal
    Private toolTip As New ToolTip()
    Public dtAttachmentsDV As New DataTable
    Public isSelectedFromPayee As String
    Public isSelectedFromCorp As String

    Private Sub menuAdd_Click(sender As Object, e As EventArgs) Handles menuAdd.Click
        ' Check if the ComboBox values are empty
        If String.IsNullOrWhiteSpace(cbxFunds.Text) Then

            ' Show a message box if any of the fields are empty
            MessageBox.Show("Please fill Fiscal Year, Fund, and Project fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            ' Pass the parent form and open dialogItem
            dialogItem2.SetParentForm(Me)
            dialogItem2.BringToFront()
            dialogItem2.ShowDialog()
        End If
    End Sub
    Private Sub menuDelete_Click(sender As Object, e As EventArgs) Handles menuDelete.Click
        ' Check if any row is selected
        If DataGridView1.SelectedRows.Count > 0 Then
            ' Collect unique IDs of selected rows
            Dim uniqueIDs As New List(Of String)

            For Each row As DataGridViewRow In DataGridView1.SelectedRows
                If row.Index >= 0 AndAlso row.Index < dtItemList.Rows.Count Then
                    Dim uniqueID As String = dtItemList.Rows(row.Index)("uniqueID").ToString()
                    If Not uniqueIDs.Contains(uniqueID) Then
                        uniqueIDs.Add(uniqueID)
                    End If
                End If
            Next

            ' Remove all rows with the collected unique IDs
            For Each uniqueID In uniqueIDs
                For i As Integer = dtItemList.Rows.Count - 1 To 0 Step -1
                    If dtItemList.Rows(i)("uniqueID").ToString() = uniqueID Then
                        dtItemList.Rows.RemoveAt(i)
                    End If
                Next
            Next


        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        DataGridView1.DataSource = dtItemList

        txtTotal.Text = CalculateTotal().ToString("N2")
    End Sub

    Dim varCBX, varPaymentType, varIDID, varCustomer, varInvoiceNumber, varBillingAddress, varShippingAddress, varPaymentMethod, varFunds, varAmountReceived As String
    Dim varID, varLink, varAPAR, varDocumentType, varRequestedBy, varVendor, varReference, varPO, varDR, varBillingNumber As String
    Dim boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAttachment, boolDataGridViewCellClickItem As Boolean
    Private Sub generalLedgerItemDataGridView()

        If dgvSearchFields.Rows.Count > 0 Then
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerItemsDV = funExecuteQueryImage(strSQL, parameters)

        Else
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerItemsDV = funExecuteQueryImage(strSQL, parameters)

        End If

    End Sub
    Private Sub contraLedgerDataGridView()

        If dgvSearchFields.Rows.Count > 0 Then
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtContraAccountDV = funExecuteQueryImage(strSQL, parameters)

        Else
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtContraAccountDV = funExecuteQueryImage(strSQL, parameters)

        End If

    End Sub
    Private Sub generalLedgerDataGridView()

        If dgvSearchFields.Rows.Count > 0 Then
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerDV = funExecuteQueryImage(strSQL, parameters)
            dialogList.dgPublicList.DataSource = dtGeneralLedgerDV
        Else
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerDV = funExecuteQueryImage(strSQL, parameters)
            dialogList.dgPublicList.DataSource = dtGeneralLedgerDV
        End If

    End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            lngDataGridIndex = dgvSearchFields.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            Panel3.Enabled = True
            dgvSearchFields.Enabled = False

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Public Sub getAttachment(strink As String)
        If dgvSearchFields.Rows.Count > 0 Then
            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & strink & ""

            dtAttachmentsDV = funExecuteQuery(strSQLAttachment)


            If dtAttachmentsDV.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If
        Else
            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & 1 & ""

            dtAttachmentsDV = funExecuteQuery(strSQLAttachment)


            If dtAttachmentsDV.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If

        End If
    End Sub
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()

    End Sub
    Private Sub dgAttachmentListPopulate()

        If dgvSearchFields.Rows.Count > 0 Then
            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & varLinkID & ""

            dtAttachments = funExecuteQuery(strSQLAttachment)

            boolDataGridViewCellClickAttachment = False
            dgvAttachment.DataSource = dtAttachments
            boolDataGridViewCellClickAttachment = True

            If dtAttachments.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If
        Else
            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & 1 & ""

            dtAttachments = funExecuteQuery(strSQLAttachment)

            boolDataGridViewCellClickAttachment = False
            dgvAttachment.DataSource = dtAttachments
            boolDataGridViewCellClickAttachment = True

            If dtAttachments.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If

        End If
        ' Set the ID column as the primary key for dtAttachments
        dtAttachments.PrimaryKey = New DataColumn() {dtAttachments.Columns("ID")}

        subarrangeGridAttachments()
    End Sub
    Private Sub subarrangeGridAttachments()
        With dgvAttachment


        End With
    End Sub

    '    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

    '        Dim transactionLog As New StringBuilder()
    '        ' Validate required fields
    '        If String.IsNullOrEmpty(txtAgency.Text) Or
    '                String.IsNullOrEmpty(txtAgency.Text) Or
    '       String.IsNullOrEmpty(funradiobuttonString()) Then

    '            MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            Exit Sub
    '        End If

    '        Dim transaction As SqlTransaction = Nothing

    '        Try
    '            ' Confirm saving data
    '            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
    '                connectionSQL.Open()
    '                transaction = connectionSQL.BeginTransaction()
    '                Dim refID As String = ""




    '                If boolAdd Then
    '                    ' Generate new Link ID
    '                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")




    '                    If isSelectedFromPayee = "false" AndAlso isSelectedFromCorp = "false" Then

    '                        Dim customerInsertQuery As String = "INSERT INTO Customer ([Name], [Street Address], [Tin], [Contact Person], [Type], [Active], [Created By], [Created Date]) " &
    '                                        "OUTPUT INSERTED.ID " &
    '                                        "VALUES (@Name, @StreetAddress, @Tin, @ContactPerson, @Type, @Active, @CreatedBy, GETDATE())"

    '                        Using customerCmd As New SqlCommand(customerInsertQuery, connectionSQL, transaction)
    '                            customerCmd.Parameters.AddWithValue("@Name", txtVendor.Text)
    '                            customerCmd.Parameters.AddWithValue("@StreetAddress", "N/A")
    '                            customerCmd.Parameters.AddWithValue("@Tin", 0)
    '                            customerCmd.Parameters.AddWithValue("@ContactPerson", "None")
    '                            customerCmd.Parameters.AddWithValue("@Type", "Individual")
    '                            customerCmd.Parameters.AddWithValue("@Active", 1)
    '                            customerCmd.Parameters.AddWithValue("@CreatedBy", strUser)

    '                            customerID = Convert.ToInt64(customerCmd.ExecuteScalar())
    '                        End Using
    '                    End If


    '                    Dim communityHeaderInsert As String = "Insert Into [Transaction Table] ([Link ID], Status, [AP AR], [Document Type ID], [Requested By], " &
    '                    "[Invoice Date], [Customer ID], [Customer Name], [Invoice Number], [Billing Due Date], [Billing Address], [Payment Method ID], Total, " &
    '                    "[Amount Received], [Remaining Balance], [Payment Type], Remarks, Credit, Debit, [Amount in Words], [Withheld Amount], " &
    '                    "[Vat-Total], Discounts, [Amount Due], [VAT Excluded Price], [Approval Progress], [Approval Version], [Funds ID], [Created By], [Created Date], Active, [Check Number], " &
    '                    "[Payee Bank], [Check Date], [Money Order], [Money Order Date]) " &
    '                    "Values (@LinkID, @Status, @APAR, @DocumentTypeID, @RequestedBy, " &
    '                    "@InvoiceDate, @CustomerID, @CustomerName, @InvoiceNumber, @BillingDueDate, @BillingAddress, @PaymentMethodID, @Total, " &
    '                    "@AmountReceived, @RemainingBalance, @PaymentType, @Remarks, @Credit, @Debit, @AmountinWords, @WithheldAmount, " &
    '                    "@VatTotal, @Discounts, @AmountDue, @VatExcludedPrice, @ApprovalProgress, @ApprovalVersion, @FundsID, @CreatedBy, GETDATE(), 1, @CheckNumber, " &
    '                    "@PayeeBank, @CheckDate, @MoneyOrder, @MoneyOrderDate) "
    '                    Dim communityHeaderParameters As SqlParameter() = {
    '    New SqlParameter("@LinkID", refID),
    '    New SqlParameter("@Status", "Requested"),
    '    New SqlParameter("@APAR", "Official Receipt"),
    '    New SqlParameter("@DocumentTypeID", 6),
    '    New SqlParameter("RequestedBy", userEmployeeID),
    '    New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
    '    New SqlParameter("@CustomerID", customerID),
    '    New SqlParameter("@CustomerName", txtVendor.Text),
    '    New SqlParameter("@InvoiceNumber", doccurrentNumber),
    '    New SqlParameter("@BillingDueDate", dtpInvoiceDate.Value),
    '    New SqlParameter("@BillingAddress", "Angadanan Municipal Hall"),
    '    New SqlParameter("@PaymentMethodID", funradiobuttonString()),
    '    New SqlParameter("@Total", Convert.ToDecimal(txtTotal.Text)),
    '    New SqlParameter("@AmountReceived", Convert.ToDecimal(txtTotal.Text)),
    '    New SqlParameter("@RemainingBalance", 0D), ' Explicit decimal for clarity
    '    New SqlParameter("@PaymentType", "Full"),
    '    New SqlParameter("@Remarks", txtRemarks.Text),
    '    New SqlParameter("@Credit", Convert.ToDecimal(txtTotal.Text)),
    '    New SqlParameter("@Debit", Convert.ToDecimal(txtTotal.Text)),
    '    New SqlParameter("@AmountinWords", txtWords.Text),
    '    New SqlParameter("@WithheldAmount", withheld),
    '    New SqlParameter("@VatTotal", vat),
    '    New SqlParameter("@Discounts", discount),
    '    New SqlParameter("@AmountDue", Convert.ToDecimal(txtTotal.Text)),
    '    New SqlParameter("@VatExcludedPrice", vatex),
    '    New SqlParameter("@ApprovalProgress", 0),
    '    New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
    '    New SqlParameter("@FundsID", funGetID("Name", "Funds", cbxFunds, transaction)),
    '    New SqlParameter("@CreatedBy", strUser),
    '    New SqlParameter("@CheckNumber", txtNumber.Text),
    '    New SqlParameter("@PayeeBank", txtDraweeBank.Text),
    '    New SqlParameter("@CheckDate", dtpCheckDate.Value),
    '    New SqlParameter("@MoneyOrder", txtOrderNumber.Text),
    '    New SqlParameter("@MoneyOrderDate", dtpMoneyOrder.Value)
    '}


    '                    transactionLog.AppendLine("Executing INSERT INTO " & "[Transaction Table]")
    '                    For Each param As SqlParameter In communityHeaderParameters
    '                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                    Next

    '                    If Not funExecuteNoneQueryTransaction(communityHeaderInsert, communityHeaderParameters, transaction) Then
    '                        Throw New Exception("Failed to insert New record.")
    '                    End If
    '                    Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @ID "
    '                    Dim docuCurrentNumberParameters As SqlParameter() = {
    '                    New SqlParameter("@ID", 6),
    '                    New SqlParameter("@currentnumber", doccurrentNumber)
    '                    }
    '                    If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
    '                        Throw New Exception("Failed")
    '                    End If
    '                Else
    '                    Dim communityHeaderUpdate As String = "UPDATE [Transaction Table] SET " &
    '    "Status = @Status, " &
    '    "[AP AR] = @APAR, " &
    '    "[Document Type ID] = @DocumentTypeID, " &
    '    "[Requested By] = @RequestedBy, " &
    '    "[Invoice Date] = @InvoiceDate, " &
    '    "[Customer ID] = @CustomerID, " &
    '    "[Customer Name] = @CustomerName, " &
    '    "[Invoice Number] = @InvoiceNumber, " &
    '    "[Billing Due Date] = @BillingDueDate, " &
    '    "[Billing Address] = @BillingAddress, " &
    '    "[Payment Method ID] = @PaymentMethodID, " &
    '    "Total = @Total, " &
    '    "[Amount Received] = @AmountReceived, " &
    '    "[Remaining Balance] = @RemainingBalance, " &
    '    "[Payment Type] = @PaymentType, " &
    '    "Remarks = @Remarks, " &
    '    "Credit = @Credit, " &
    '    "Debit = @Debit, " &
    '    "[Amount in Words] = @AmountinWords, " &
    '    "[Withheld Amount] = @WithheldAmount, " &
    '    "[Vat-Total] = @VatTotal, " &
    '    "Discounts = @Discounts, " &
    '    "[Amount Due] = @AmountDue, " &
    '    "[VAT Excluded Price] = @VatExcludedPrice, " &
    '    "[Approval Progress] = @ApprovalProgress, " &
    '    "[Approval Version] = @ApprovalVersion, " &
    '    "[Funds ID] = @FundsID, " &
    '    "[Modify By] = @ModifyBy, " &
    '    "[Modify Date] = GETDATE(), " &
    '    "[Check Number] = @CheckNumber, " &
    '    "[Payee Bank] = @PayeeBank, " &
    '    "[Check Date] = @CheckDate, " &
    '    "[Money Order] = @MoneyOrder, " &
    '    "[Money Order Date] = @MoneyOrderDate " &
    '    "WHERE [Link ID] = @LinkID"


    '                    Dim communityHeaderUpdateParameters As SqlParameter() = {
    '    New SqlParameter("@LinkID", varLinkID),
    '    New SqlParameter("@Status", "Requested"),
    '    New SqlParameter("@APAR", "Official Receipt"),
    '    New SqlParameter("@DocumentTypeID", 6),
    '    New SqlParameter("@RequestedBy", userEmployeeID),
    '    New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
    '    New SqlParameter("@CustomerID", customerID),
    '    New SqlParameter("@CustomerName", txtVendor.Text),
    '    New SqlParameter("@InvoiceNumber", doccurrentNumber),
    '    New SqlParameter("@BillingDueDate", dtpInvoiceDate.Value),
    '    New SqlParameter("@BillingAddress", "Angadanan Municipal Hall"),
    '    New SqlParameter("@PaymentMethodID", funradiobuttonString()),
    '    New SqlParameter("@Total", Convert.ToDecimal(txtTotal.Text)),
    '    New SqlParameter("@AmountReceived", Convert.ToDecimal(txtTotal.Text)),
    '    New SqlParameter("@RemainingBalance", 0D),
    '    New SqlParameter("@PaymentType", "Full"),
    '    New SqlParameter("@Remarks", txtRemarks.Text),
    '    New SqlParameter("@Credit", Convert.ToDecimal(txtTotal.Text)),
    '    New SqlParameter("@Debit", Convert.ToDecimal(txtTotal.Text)),
    '    New SqlParameter("@AmountinWords", txtWords.Text),
    '    New SqlParameter("@WithheldAmount", withheld),
    '    New SqlParameter("@VatTotal", vat),
    '    New SqlParameter("@Discounts", discount),
    '    New SqlParameter("@AmountDue", Convert.ToDecimal(txtTotal.Text)),
    '    New SqlParameter("@VatExcludedPrice", vatex),
    '    New SqlParameter("@ApprovalProgress", 0),
    '    New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
    '    New SqlParameter("@FundsID", funGetID("Name", "Funds", cbxFunds, transaction)),
    '    New SqlParameter("@ModifyBy", strUser),
    '    New SqlParameter("@CheckNumber", txtNumber.Text),
    '    New SqlParameter("@PayeeBank", txtDraweeBank.Text),
    '    New SqlParameter("@CheckDate", dtpCheckDate.Value),
    '    New SqlParameter("@MoneyOrder", txtOrderNumber.Text),
    '    New SqlParameter("@MoneyOrderDate", dtpMoneyOrder.Value)
    '}


    '                    transactionLog.AppendLine("Executing UPDATE INTO " & "[Transaction Table]")
    '                    For Each param As SqlParameter In communityHeaderUpdateParameters
    '                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                    Next

    '                    If Not funExecuteNoneQueryTransaction(communityHeaderUpdate, communityHeaderUpdateParameters, transaction) Then
    '                        Throw New Exception("Failed to update the record.")
    '                    End If

    '                End If

    '                Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
    '                Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

    '                funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction)

    '                For Each row As DataGridViewRow In DataGridView1.Rows
    '                    If Not row.IsNewRow Then
    '                        Dim uniqueID As String = row.Cells("UniqueID").Value.ToString()
    '                        Dim itemID As String = row.Cells("Item ID").Value.ToString()
    '                        Dim chargeAccountID As String = row.Cells("Charge Account ID").Value.ToString()
    '                        Dim quantity As Decimal = Decimal.Parse(row.Cells("Quantity").Value.ToString())
    '                        Dim unitID As String = row.Cells("Item Unit ID").Value.ToString()
    '                        Dim unitPrice As Decimal = Decimal.Parse(row.Cells("Price").Value.ToString())
    '                        Dim taxID As String = row.Cells("TAX Code ID").Value.ToString()
    '                        Dim taxName As String = row.Cells("Tax Name").Value.ToString()
    '                        Dim taxRate As Decimal = Decimal.Parse(row.Cells("Tax Rate").Value.ToString())
    '                        Dim taxEx As Decimal = Decimal.Parse(row.Cells("Sub-Total Vat Ex").Value.ToString())
    '                        Dim taxInc As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
    '                        Dim credit As Decimal = Decimal.Parse(row.Cells("Credit").Value.ToString())
    '                        Dim debit As Decimal = Decimal.Parse(row.Cells("Debit").Value.ToString())
    '                        Dim vatTotal As Decimal = Decimal.Parse(row.Cells("Vat-Total").Value.ToString())
    '                        Dim EWT As Decimal = Decimal.Parse(row.Cells("EWT").Value.ToString())
    '                        Dim withheldAmount As Decimal = Decimal.Parse(row.Cells("Withheld Amount").Value.ToString())
    '                        Dim subtotals As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
    '                        Dim ewtRate As Decimal = Decimal.Parse(row.Cells("EWT Rate").Value.ToString())
    '                        Dim Discounts As Decimal = Decimal.Parse(row.Cells("Discounts").Value.ToString())
    '                        Dim subtotaltaxincluded As Decimal = Decimal.Parse(row.Cells("Discounted").Value.ToString())
    '                        Dim DiscountRate As Decimal = Decimal.Parse(row.Cells("Discount Rate").Value.ToString())
    '                        Dim AmountDue As Decimal = Decimal.Parse(row.Cells("Amount Due").Value.ToString())
    '                        Dim PriceEx As Decimal = Decimal.Parse(row.Cells("Price Vat Exclusive").Value.ToString())
    '                        Dim remarks As String = row.Cells("Remarks").Value.ToString()
    '                        Dim fpp As String = row.Cells("FPP").Value.ToString()
    '                        Dim normalBal As String = row.Cells("Normal Balance").Value.ToString()
    '                        Dim vatable As String = row.Cells("Vatable").Value
    '                        Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] (UniqueID, [Link ID], [Item ID], [Charge Account ID], " &
    '                                              "[Quantity], [Item Unit ID], [Price], [TAX Code ID], [Tax Name], [Tax Rate], [Sub-Total Vat Ex], " &
    '                                              "[Active], [Created By], [Created Date], Credit, Debit, [Vat-Total], EWT, [Withheld Amount], [Sub-Total], " &
    '                                              "[EWT Rate], Discounts, [Discount Rate], [Amount Due], [Price Vat Exclusive], Remarks, FPP, Discounted, " &
    '                                              "[Invoice Number], [Normal Balance], Vatable) " &
    '                                              "VALUES (@UniqueID, @LinkID, @ItemID, @ChargeAccountID, @Quantity, @ItemUnitID, @UnitPrice, @TaxCodeID, " &
    '                                              "@TaxName, @TaxRate, @SubTotalVatEx, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @VatTotal, @EWT, " &
    '                                              "@WithheldAmount, @SubTotal, @EWTRate, @Discounts, @DiscountRate, @AmountDue, @PriceVatEx, @Remarks, " &
    '                                              "@FPP, @Discounted, @InvoiceNumber, @NormalBalance, @Vatable)"

    '                        Dim transactionItemsParameters As SqlParameter() = {
    '    New SqlParameter("@UniqueID", uniqueID),
    '    New SqlParameter("@LinkID", refID),
    '    New SqlParameter("@ItemID", itemID),
    '    New SqlParameter("@ChargeAccountID", chargeAccountID),
    '    New SqlParameter("@Quantity", quantity),
    '    New SqlParameter("@ItemUnitID", unitID),
    '    New SqlParameter("@UnitPrice", unitPrice),
    '    New SqlParameter("@TaxCodeID", taxID),
    '    New SqlParameter("@TaxName", taxName),
    '    New SqlParameter("@TaxRate", taxRate),
    '    New SqlParameter("@SubTotalVatEx", taxEx),
    '    New SqlParameter("@CreatedBy", strUser),
    '    New SqlParameter("@Credit", credit),
    '    New SqlParameter("@Debit", debit),
    '    New SqlParameter("@VatTotal", vatTotal),
    '    New SqlParameter("@EWT", EWT),
    '    New SqlParameter("@WithheldAmount", withheldAmount),
    '    New SqlParameter("@SubTotal", subtotals),
    '    New SqlParameter("@EWTRate", ewtRate),
    '    New SqlParameter("@Discounts", Discounts),
    '    New SqlParameter("@DiscountRate", DiscountRate),
    '    New SqlParameter("@AmountDue", AmountDue),
    '    New SqlParameter("@PriceVatEx", PriceEx),
    '    New SqlParameter("@Remarks", remarks),
    '    New SqlParameter("@FPP", fpp),
    '    New SqlParameter("@Discounted", subtotaltaxincluded),
    '    New SqlParameter("@InvoiceNumber", lblInvoiceNumber.Text),
    '    New SqlParameter("@NormalBalance", normalBal),
    '    New SqlParameter("@Vatable", vatable)
    '}

    '                        transactionLog.AppendLine("Executing Items " & "Transaction Items")
    '                        For Each param As SqlParameter In transactionItemsParameters
    '                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                        Next

    '                        If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
    '                            Throw New Exception("Failed to insert into [Transaction Items] table.")
    '                        End If
    '                    End If
    '                Next
    '                Dim deleteTransactionAttachmentsCommand As String = "DELETE FROM [Attachment] WHERE [Link ID] = @LinkID"
    '                Dim deleteTransactionAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

    '                funExecuteNoneQueryTransaction(deleteTransactionAttachmentsCommand, deleteTransactionAttachmentsParameters, transaction)
    '                For Each attachmentRow As DataRow In dtAttachmentsDV.Rows
    '                    Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
    '                    Dim dataName As String = attachmentRow("Data Name").ToString()
    '                    Dim dataType As String = attachmentRow("Data Type").ToString()

    '                    Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
    '                                                            "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

    '                    Dim attachmentParameters As SqlParameter() = {
    '                        New SqlParameter("@LinkID", refID),
    '                        New SqlParameter("@DataImage", imageData),
    '                        New SqlParameter("@DataName", dataName),
    '                        New SqlParameter("@DataType", dataType)
    '                    }
    '                    transactionLog.AppendLine("Executing insert attachment " & "Attachment")
    '                    For Each param As SqlParameter In attachmentParameters
    '                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                    Next

    '                    If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
    '                        Throw New Exception("Failed to insert into Attachment table.")
    '                    End If
    '                Next
    '                'For Each attachmentRow As DataRow In dtAttachments.Rows
    '                '    Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
    '                '    Dim dataName As String = attachmentRow("Data Name").ToString()
    '                '    Dim dataType As String = attachmentRow("Data Type").ToString()

    '                '    Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
    '                '                                            "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

    '                '    Dim attachmentParameters As SqlParameter() = {
    '                '        New SqlParameter("@LinkID", refID),
    '                '        New SqlParameter("@DataImage", imageData),
    '                '        New SqlParameter("@DataName", dataName),
    '                '        New SqlParameter("@DataType", dataType)
    '                '    }
    '                '    transactionLog.AppendLine("Executing insert attachment " & "Attachment")
    '                '    For Each param As SqlParameter In attachmentParameters
    '                '        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                '    Next
    '                '    If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
    '                '        Throw New Exception("Failed to insert into Attachment table.")
    '                '    End If
    '                'Next


    '                transaction.Commit()
    '                connectionSQL.Close()

    '                funAuditTrailPlus("Obligation Request", "sorted in script", transactionLog.ToString(), "")
    '                subformLoad()
    '                MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)


    '            End If
    '        Catch ex As Exception
    '            ' Rollback the transaction in case of error
    '            If transaction IsNot Nothing Then
    '                transaction.Rollback()
    '            End If
    '            MessageBox.Show("An error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        Finally
    '            ' Close the connection
    '            If connectionSQL.State = ConnectionState.Open Then
    '                connectionSQL.Close()
    '            End If
    '        End Try




    '    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim transactionLog As New StringBuilder()
        ' Validate required fields
        If String.IsNullOrEmpty(txtAgency.Text) Or
            String.IsNullOrEmpty(txtAgency.Text) Or
   String.IsNullOrEmpty(funradiobuttonString()) Then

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

                If boolAdd Then
                    ' Generate new Link ID
                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")


                    If isSelectedFromPayee = "false" AndAlso isSelectedFromCorp = "false" Then



                        Dim existingCustomerID As Object = Nothing

                        Dim checkQuery As String = "SELECT ID FROM Customer WHERE Name = @Name AND Active = 1"
                        Using checkCmd As New SqlCommand(checkQuery, connectionSQL, transaction)
                            checkCmd.Parameters.AddWithValue("@Name", txtVendor.Text)
                            existingCustomerID = checkCmd.ExecuteScalar()
                        End Using

                        If existingCustomerID IsNot Nothing AndAlso Not IsDBNull(existingCustomerID) Then
                            customerID = Convert.ToInt64(existingCustomerID)
                        Else
                            Dim customerInsertQuery As String = "INSERT INTO Customer ([Name], [Street Address], [Tin], [Contact Person], [Type], [Active], [Created By], [Created Date]) " &
                                        "OUTPUT INSERTED.ID " &
                                        "VALUES (@Name, @StreetAddress, @Tin, @ContactPerson, @Type, @Active, @CreatedBy, GETDATE())"

                            Using customerCmd As New SqlCommand(customerInsertQuery, connectionSQL, transaction)
                                customerCmd.Parameters.AddWithValue("@Name", txtVendor.Text)
                                customerCmd.Parameters.AddWithValue("@StreetAddress", "N/A")
                                customerCmd.Parameters.AddWithValue("@Tin", 0)
                                customerCmd.Parameters.AddWithValue("@ContactPerson", "None")
                                customerCmd.Parameters.AddWithValue("@Type", "Individual")
                                customerCmd.Parameters.AddWithValue("@Active", 1)
                                customerCmd.Parameters.AddWithValue("@CreatedBy", strUser)

                                customerID = Convert.ToInt64(customerCmd.ExecuteScalar())
                            End Using
                        End If





                    End If


                    ' INSERT - SET STATUS TO "POSTED"
                    Dim communityHeaderInsert As String = "Insert Into [Transaction Table] ([Link ID], Status, [AP AR], [Document Type ID], [Requested By], " &
                "[Invoice Date], [Customer ID], [Customer Name], [Invoice Number], [Billing Due Date], [Billing Address], [Payment Method ID], Total, " &
                "[Amount Received], [Remaining Balance], [Payment Type], Remarks, Credit, Debit, [Amount in Words], [Withheld Amount], " &
                "[Vat-Total], Discounts, [Amount Due], [VAT Excluded Price], [Approval Progress], [Approval Version], [Funds ID], [Created By], [Created Date], Active, [Check Number], " &
                "[Payee Bank], [Check Date], [Money Order], [Money Order Date]) " &
                "Values (@LinkID, @Status, @APAR, @DocumentTypeID, @RequestedBy, " &
                "@InvoiceDate, @CustomerID, @CustomerName, @InvoiceNumber, @BillingDueDate, @BillingAddress, @PaymentMethodID, @Total, " &
                "@AmountReceived, @RemainingBalance, @PaymentType, @Remarks, @Credit, @Debit, @AmountinWords, @WithheldAmount, " &
                "@VatTotal, @Discounts, @AmountDue, @VatExcludedPrice, @ApprovalProgress, @ApprovalVersion, @FundsID, @CreatedBy, GETDATE(), 1, @CheckNumber, " &
                "@PayeeBank, @CheckDate, @MoneyOrder, @MoneyOrderDate) "
                    Dim communityHeaderParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", refID),
                            New SqlParameter("@Status", "Requested"), ' CHANGED FROM "Requested" TO "Posted"
                            New SqlParameter("@APAR", "Official Receipt"),
                            New SqlParameter("@DocumentTypeID", 6),
                            New SqlParameter("RequestedBy", userEmployeeID),
                            New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
                            New SqlParameter("@CustomerID", customerID),
                            New SqlParameter("@CustomerName", txtVendor.Text),
                            New SqlParameter("@InvoiceNumber", doccurrentNumber),
                            New SqlParameter("@BillingDueDate", dtpInvoiceDate.Value),
                            New SqlParameter("@BillingAddress", "Angadanan Municipal Hall"),
                            New SqlParameter("@PaymentMethodID", funradiobuttonString()),
                            New SqlParameter("@Total", Convert.ToDecimal(txtTotal.Text)),
                            New SqlParameter("@AmountReceived", Convert.ToDecimal(txtTotal.Text)),
                            New SqlParameter("@RemainingBalance", 0D), ' Explicit decimal for clarity
                            New SqlParameter("@PaymentType", "Full"),
                            New SqlParameter("@Remarks", txtRemarks.Text),
                            New SqlParameter("@Credit", Convert.ToDecimal(txtTotal.Text)),
                            New SqlParameter("@Debit", Convert.ToDecimal(txtTotal.Text)),
                            New SqlParameter("@AmountinWords", txtWords.Text),
                            New SqlParameter("@WithheldAmount", withheld),
                            New SqlParameter("@VatTotal", vat),
                            New SqlParameter("@Discounts", discount),
                            New SqlParameter("@AmountDue", Convert.ToDecimal(txtTotal.Text)),
                            New SqlParameter("@VatExcludedPrice", vatex),
                            New SqlParameter("@ApprovalProgress", 0), ' SET TO 100% (FULLY APPROVED)
                            New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
                            New SqlParameter("@FundsID", funGetID("Name", "Funds", cbxFunds, transaction)),
                            New SqlParameter("@CreatedBy", strUser),
                            New SqlParameter("@CheckNumber", txtNumber.Text),
                            New SqlParameter("@PayeeBank", txtDraweeBank.Text),
                            New SqlParameter("@CheckDate", dtpCheckDate.Value),
                            New SqlParameter("@MoneyOrder", txtOrderNumber.Text),
                            New SqlParameter("@MoneyOrderDate", dtpMoneyOrder.Value)
}

                    transactionLog.AppendLine("Executing INSERT INTO " & "[Transaction Table]")
                    For Each param As SqlParameter In communityHeaderParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(communityHeaderInsert, communityHeaderParameters, transaction) Then
                        Throw New Exception("Failed to insert New record.")
                    End If
                    Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @ID "
                    Dim docuCurrentNumberParameters As SqlParameter() = {
                New SqlParameter("@ID", 6),
                New SqlParameter("@currentnumber", doccurrentNumber)
                }
                    If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                        Throw New Exception("Failed")
                    End If
                Else
                    ' UPDATE - SET STATUS TO "POSTED"
                    Dim communityHeaderUpdate As String = "UPDATE [Transaction Table] SET " &
                                            "Status = @Status, " &
                                            "[AP AR] = @APAR, " &
                                            "[Document Type ID] = @DocumentTypeID, " &
                                            "[Requested By] = @RequestedBy, " &
                                            "[Invoice Date] = @InvoiceDate, " &
                                            "[Customer ID] = @CustomerID, " &
                                            "[Customer Name] = @CustomerName, " &
                                            "[Invoice Number] = @InvoiceNumber, " &
                                            "[Billing Due Date] = @BillingDueDate, " &
                                            "[Billing Address] = @BillingAddress, " &
                                            "[Payment Method ID] = @PaymentMethodID, " &
                                            "Total = @Total, " &
                                            "[Amount Received] = @AmountReceived, " &
                                            "[Remaining Balance] = @RemainingBalance, " &
                                            "[Payment Type] = @PaymentType, " &
                                            "Remarks = @Remarks, " &
                                            "Credit = @Credit, " &
                                            "Debit = @Debit, " &
                                            "[Amount in Words] = @AmountinWords, " &
                                            "[Withheld Amount] = @WithheldAmount, " &
                                            "[Vat-Total] = @VatTotal, " &
                                            "Discounts = @Discounts, " &
                                            "[Amount Due] = @AmountDue, " &
                                            "[VAT Excluded Price] = @VatExcludedPrice, " &
                                            "[Approval Progress] = @ApprovalProgress, " &
                                            "[Approval Version] = @ApprovalVersion, " &
                                            "[Funds ID] = @FundsID, " &
                                            "[Modify By] = @ModifyBy, " &
                                            "[Modify Date] = GETDATE(), " &
                                            "[Check Number] = @CheckNumber, " &
                                            "[Payee Bank] = @PayeeBank, " &
                                            "[Check Date] = @CheckDate, " &
                                            "[Money Order] = @MoneyOrder, " &
                                            "[Money Order Date] = @MoneyOrderDate " &
                                            "WHERE [Link ID] = @LinkID"

                    Dim communityHeaderUpdateParameters As SqlParameter() = {
                        New SqlParameter("@LinkID", varLinkID),
                        New SqlParameter("@Status", "Posted"), ' CHANGED FROM "Requested" TO "Posted"
                        New SqlParameter("@APAR", "Official Receipt"),
                        New SqlParameter("@DocumentTypeID", 6),
                        New SqlParameter("@RequestedBy", userEmployeeID),
                        New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
                        New SqlParameter("@CustomerID", customerID),
                        New SqlParameter("@CustomerName", txtVendor.Text),
                        New SqlParameter("@InvoiceNumber", doccurrentNumber),
                        New SqlParameter("@BillingDueDate", dtpInvoiceDate.Value),
                        New SqlParameter("@BillingAddress", "Angadanan Municipal Hall"),
                        New SqlParameter("@PaymentMethodID", funradiobuttonString()),
                        New SqlParameter("@Total", Convert.ToDecimal(txtTotal.Text)),
                        New SqlParameter("@AmountReceived", Convert.ToDecimal(txtTotal.Text)),
                        New SqlParameter("@RemainingBalance", 0D),
                        New SqlParameter("@PaymentType", "Full"),
                        New SqlParameter("@Remarks", txtRemarks.Text),
                        New SqlParameter("@Credit", Convert.ToDecimal(txtTotal.Text)),
                        New SqlParameter("@Debit", Convert.ToDecimal(txtTotal.Text)),
                        New SqlParameter("@AmountinWords", txtWords.Text),
                        New SqlParameter("@WithheldAmount", withheld),
                        New SqlParameter("@VatTotal", vat),
                        New SqlParameter("@Discounts", discount),
                        New SqlParameter("@AmountDue", Convert.ToDecimal(txtTotal.Text)),
                        New SqlParameter("@VatExcludedPrice", vatex),
                        New SqlParameter("@ApprovalProgress", 100), ' SET TO 100% (FULLY APPROVED)
                        New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
                        New SqlParameter("@FundsID", funGetID("Name", "Funds", cbxFunds, transaction)),
                        New SqlParameter("@ModifyBy", strUser),
                        New SqlParameter("@CheckNumber", txtNumber.Text),
                        New SqlParameter("@PayeeBank", txtDraweeBank.Text),
                        New SqlParameter("@CheckDate", dtpCheckDate.Value),
                        New SqlParameter("@MoneyOrder", txtOrderNumber.Text),
                        New SqlParameter("@MoneyOrderDate", dtpMoneyOrder.Value)
}

                    transactionLog.AppendLine("Executing UPDATE INTO " & "[Transaction Table]")
                    For Each param As SqlParameter In communityHeaderUpdateParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(communityHeaderUpdate, communityHeaderUpdateParameters, transaction) Then
                        Throw New Exception("Failed to update the record.")
                    End If

                End If

                Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
                Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction)

                For Each row As DataGridViewRow In DataGridView1.Rows
                    If Not row.IsNewRow Then
                        Dim uniqueID As String = row.Cells("UniqueID").Value.ToString()
                        Dim itemID As String = row.Cells("Item ID").Value.ToString()
                        Dim chargeAccountID As String = row.Cells("Charge Account ID").Value.ToString()
                        Dim quantity As Decimal = Decimal.Parse(row.Cells("Quantity").Value.ToString())
                        Dim unitID As String = row.Cells("Item Unit ID").Value.ToString()
                        Dim unitPrice As Decimal = Decimal.Parse(row.Cells("Price").Value.ToString())
                        Dim taxID As String = row.Cells("TAX Code ID").Value.ToString()
                        Dim taxName As String = row.Cells("Tax Name").Value.ToString()
                        Dim taxRate As Decimal = Decimal.Parse(row.Cells("Tax Rate").Value.ToString())
                        Dim taxEx As Decimal = Decimal.Parse(row.Cells("Sub-Total Vat Ex").Value.ToString())
                        Dim taxInc As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                        Dim credit As Decimal = Decimal.Parse(row.Cells("Credit").Value.ToString())
                        Dim debit As Decimal = Decimal.Parse(row.Cells("Debit").Value.ToString())
                        Dim vatTotal As Decimal = Decimal.Parse(row.Cells("Vat-Total").Value.ToString())
                        Dim EWT As Decimal = Decimal.Parse(row.Cells("EWT").Value.ToString())
                        Dim withheldAmount As Decimal = Decimal.Parse(row.Cells("Withheld Amount").Value.ToString())
                        Dim subtotals As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                        Dim ewtRate As Decimal = Decimal.Parse(row.Cells("EWT Rate").Value.ToString())
                        Dim Discounts As Decimal = Decimal.Parse(row.Cells("Discounts").Value.ToString())
                        Dim subtotaltaxincluded As Decimal = Decimal.Parse(row.Cells("Discounted").Value.ToString())
                        Dim DiscountRate As Decimal = Decimal.Parse(row.Cells("Discount Rate").Value.ToString())
                        Dim AmountDue As Decimal = Decimal.Parse(row.Cells("Amount Due").Value.ToString())
                        Dim PriceEx As Decimal = Decimal.Parse(row.Cells("Price Vat Exclusive").Value.ToString())
                        Dim remarks As String = row.Cells("Remarks").Value.ToString()
                        Dim fpp As String = row.Cells("FPP").Value.ToString()
                        Dim normalBal As String = row.Cells("Normal Balance").Value.ToString()
                        Dim vatable As String = row.Cells("Vatable").Value
                        Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] (UniqueID, [Link ID], [Item ID], [Charge Account ID], " &
                                          "[Quantity], [Item Unit ID], [Price], [TAX Code ID], [Tax Name], [Tax Rate], [Sub-Total Vat Ex], " &
                                          "[Active], [Created By], [Created Date], Credit, Debit, [Vat-Total], EWT, [Withheld Amount], [Sub-Total], " &
                                          "[EWT Rate], Discounts, [Discount Rate], [Amount Due], [Price Vat Exclusive], Remarks, FPP, Discounted, " &
                                          "[Invoice Number], [Normal Balance], Vatable) " &
                                          "VALUES (@UniqueID, @LinkID, @ItemID, @ChargeAccountID, @Quantity, @ItemUnitID, @UnitPrice, @TaxCodeID, " &
                                          "@TaxName, @TaxRate, @SubTotalVatEx, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @VatTotal, @EWT, " &
                                          "@WithheldAmount, @SubTotal, @EWTRate, @Discounts, @DiscountRate, @AmountDue, @PriceVatEx, @Remarks, " &
                                          "@FPP, @Discounted, @InvoiceNumber, @NormalBalance, @Vatable)"

                        Dim transactionItemsParameters As SqlParameter() = {
                            New SqlParameter("@UniqueID", uniqueID),
                            New SqlParameter("@LinkID", refID),
                            New SqlParameter("@ItemID", itemID),
                            New SqlParameter("@ChargeAccountID", chargeAccountID),
                            New SqlParameter("@Quantity", quantity),
                            New SqlParameter("@ItemUnitID", unitID),
                            New SqlParameter("@UnitPrice", unitPrice),
                            New SqlParameter("@TaxCodeID", taxID),
                            New SqlParameter("@TaxName", taxName),
                            New SqlParameter("@TaxRate", taxRate),
                            New SqlParameter("@SubTotalVatEx", taxEx),
                            New SqlParameter("@CreatedBy", strUser),
                            New SqlParameter("@Credit", credit),
                            New SqlParameter("@Debit", debit),
                            New SqlParameter("@VatTotal", vatTotal),
                            New SqlParameter("@EWT", EWT),
                            New SqlParameter("@WithheldAmount", withheldAmount),
                            New SqlParameter("@SubTotal", subtotals),
                            New SqlParameter("@EWTRate", ewtRate),
                            New SqlParameter("@Discounts", Discounts),
                            New SqlParameter("@DiscountRate", DiscountRate),
                            New SqlParameter("@AmountDue", AmountDue),
                            New SqlParameter("@PriceVatEx", PriceEx),
                            New SqlParameter("@Remarks", remarks),
                            New SqlParameter("@FPP", fpp),
                            New SqlParameter("@Discounted", subtotaltaxincluded),
                            New SqlParameter("@InvoiceNumber", lblInvoiceNumber.Text),
                            New SqlParameter("@NormalBalance", normalBal),
                            New SqlParameter("@Vatable", vatable)
}

                        transactionLog.AppendLine("Executing Items " & "Transaction Items")
                        For Each param As SqlParameter In transactionItemsParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Items] table.")
                        End If
                    End If
                Next
                Dim deleteTransactionAttachmentsCommand As String = "DELETE FROM [Attachment] WHERE [Link ID] = @LinkID"
                Dim deleteTransactionAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                funExecuteNoneQueryTransaction(deleteTransactionAttachmentsCommand, deleteTransactionAttachmentsParameters, transaction)
                For Each attachmentRow As DataRow In dtAttachmentsDV.Rows
                    Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
                    Dim dataName As String = attachmentRow("Data Name").ToString()
                    Dim dataType As String = attachmentRow("Data Type").ToString()

                    Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
                                                        "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

                    Dim attachmentParameters As SqlParameter() = {
                    New SqlParameter("@LinkID", refID),
                    New SqlParameter("@DataImage", imageData),
                    New SqlParameter("@DataName", dataName),
                    New SqlParameter("@DataType", dataType)
                }
                    transactionLog.AppendLine("Executing insert attachment " & "Attachment")
                    For Each param As SqlParameter In attachmentParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                        Throw New Exception("Failed to insert into Attachment table.")
                    End If
                Next












                Dim deleteTransactionGeneralLedgerCommand As String = "DELETE FROM [General Ledger] WHERE [Link ID] = @LinkID"
                Dim deleteTransactionGeneralLedgerParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                funExecuteNoneQueryTransaction(deleteTransactionGeneralLedgerCommand, deleteTransactionGeneralLedgerParameters, transaction)







                For Each GeneralledgerRow As DataRow In dtGeneralLedgerDV.Rows
                    Dim glLinkID As String = GeneralledgerRow("Link ID").ToString()
                    Dim glFundID As String = GeneralledgerRow("Fund ID").ToString()
                    Dim glFundName As String = GeneralledgerRow("Fund Name").ToString()
                    Dim glItemName As String = GeneralledgerRow("Ledger Item").ToString()
                    Dim glAccountName As String = GeneralledgerRow("Account Name").ToString()
                    Dim glAccountCode As String = GeneralledgerRow("Account Code").ToString()
                    Dim glDebit As Decimal = GeneralledgerRow("Debit").ToString()
                    Dim glCredit As Decimal = GeneralledgerRow("Credit").ToString()

                    Dim insertGeneralLedgerCommand As String = "Insert Into [General Ledger] ([Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name], [Posting Period]) " &
                                                                        "Values (@LinkID, @FundID, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocuTypeName, GETDATE()) "

                    Dim insertGeneralLedgerParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", glLinkID),
                            New SqlParameter("@FundID", glFundID),
                            New SqlParameter("@FundName", glFundName),
                            New SqlParameter("@LedgerItem", glItemName),
                            New SqlParameter("@AccountName", glAccountName),
                            New SqlParameter("@AccountCode", glAccountCode),
                            New SqlParameter("@Debit", glDebit),
                            New SqlParameter("@Credit", glCredit),
                            New SqlParameter("@CreatedBy", strUser),
                                                    New SqlParameter("@DocuTypeName", "Community Tax")
                            }
                    transactionLog.AppendLine("Insert Into " & "General Ledger")
                    For Each param As SqlParameter In insertGeneralLedgerParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(insertGeneralLedgerCommand, insertGeneralLedgerParameters, transaction) Then
                        Throw New Exception("Error Critical: General Ledger Error Screenshot then Contact Support Provider")
                    End If
                Next











                transaction.Commit()
                connectionSQL.Close()

                funAuditTrailPlus("Obligation Request", "sorted in script", transactionLog.ToString(), "")
                subformLoad()
                MessageBox.Show("Data Saved and Posted!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information) ' UPDATED MESSAGE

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

    Private Sub btnAttachment_Click(sender As Object, e As EventArgs) Handles btnAttachment.Click
        dialogAttachment.strForm = "GeneralOR"
        dialogAttachment.BringToFront()
        dialogAttachment.ShowDialog()
    End Sub



    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnAttachFile.Click
        Using ofd As New OpenFileDialog
            ' Set the file dialog properties
            ofd.Filter = "All Files (*.*)|*.*"
            ofd.Multiselect = False

            ' Show the dialog and check if the user selected a file
            If ofd.ShowDialog() = DialogResult.OK Then
                Try
                    ' Get the selected file
                    Dim filePath As String = ofd.FileName
                    Dim fileName As String = Path.GetFileName(filePath)
                    Dim fileType As String = Path.GetExtension(filePath).TrimStart(".")
                    Dim fileData As Byte() = File.ReadAllBytes(filePath)

                    ' Add the file data to the DataTable
                    dtAttachments.Rows.Add(fileData, fileName, fileType)

                    ' Refresh the DataGridView
                    dgvAttachment.DataSource = dtAttachments
                Catch ex As Exception
                    MessageBox.Show("Error attaching file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub


    Private Sub btnRemoveFile_Click(sender As Object, e As EventArgs) Handles btnRemoveFile.Click
        ' Check if any row is selected
        If dgvAttachment.SelectedRows.Count > 0 Then
            ' Remove the selected row from the DataTable
            For Each row As DataGridViewRow In dgvAttachment.SelectedRows
                dtAttachments.Rows.RemoveAt(row.Index)
            Next
        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        dgvAttachment.DataSource = dtAttachments
    End Sub
    Private Sub DisplayDefault()
        ' Hide both AxAcroPDF and PictureBox controls
        AxAcroPDF2.Visible = False
        PictureBox1.Visible = False

        ' Display a default message or image
        MessageBox.Show("This file type Is Not supported for preview.", "Unsupported File Type", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Private Sub DisplayImage(fileData As Byte())
        Try
            ' Convert the byte array to an image
            Using ms As New MemoryStream(fileData)
                PictureBox1.Image = Image.FromStream(ms)
            End Using

            ' Set the PictureBox to stretch the image to fit its size
            PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
            PictureBox1.Visible = True
            AxAcroPDF2.Visible = False
        Catch ex As Exception
            MessageBox.Show("Error displaying image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvAttachment_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgvAttachment.DataError
        ' Suppress data errors to avoid the default error dialog
        e.ThrowException = False

    End Sub



    Private Sub DisplayPDF(fileData As Byte(), fileName As String)
        Try
            ' Save the PDF to a temporary file
            Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), fileName)
            File.WriteAllBytes(tempFilePath, fileData)

            ' Load the PDF in the AxAcroPDF control
            AxAcroPDF2.LoadFile(tempFilePath)
            AxAcroPDF2.Visible = True
            PictureBox1.Visible = False
        Catch ex As Exception
            MessageBox.Show("Error displaying PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgvAttachment_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAttachment.CellClick
        ' Ensure the clicked cell is not a header cell
        If e.RowIndex >= 0 Then
            Try
                ' Get the selected row
                Dim row As DataGridViewRow = dgvAttachment.Rows(e.RowIndex)
                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
                Dim fileName As String = row.Cells("Data Name").Value.ToString()
                Dim fileType As String = row.Cells("Data Type").Value.ToString().ToLower()

                ' Handle the display based on file type
                Select Case fileType
                    Case "pdf"
                        ' Display PDF in AxAcroPDF
                        DisplayPDF(fileData, fileName)
                    Case "jpg", "jpeg", "png", "bmp", "gif"
                        ' Display image in PictureBox
                        DisplayImage(fileData)
                    Case Else
                        ' Display default message or image
                        DisplayDefault()
                End Select
            Catch ex As Exception
                MessageBox.Show("Error displaying attachment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
    Private Sub btnDownloadFile_Click(sender As Object, e As EventArgs) Handles btnDownloadFile.Click
        ' Check if any row is selected
        If dgvAttachment.SelectedRows.Count = 1 Then
            Try
                ' Get the selected row
                Dim row As DataGridViewRow = dgvAttachment.SelectedRows(0)
                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
                Dim fileName As String = row.Cells("Data Name").Value.ToString()
                Dim fileType As String = row.Cells("Data Type").Value.ToString()

                ' Show the SaveFileDialog to specify where to save the file
                Using sfd As New SaveFileDialog()
                    sfd.FileName = fileName
                    sfd.Filter = $"{fileType.ToUpper()} Files|*.{fileType}|All Files|*.*"

                    ' Save the file if the user clicks OK
                    If sfd.ShowDialog() = DialogResult.OK Then
                        File.WriteAllBytes(sfd.FileName, fileData)
                        MessageBox.Show("File downloaded successfully.", "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error downloading file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Please select a row to download.", "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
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
                        Throw New Exception("ID Not found.")
                    End If
                End Using
            End Using
        Else
            Return 0
        End If
    End Function
    Private Function getLatestApprovalVersion(transaction As SqlTransaction)
        Dim query As String = "Select MAX(a.[Version]) As [Latest Version] From [Approval Matrix] As a " &
                              "Inner Join [Document Type] As b On a.[Document Type ID] = b.ID " &
                              "Where a.Active = 1 And LOWER(b.[Name]) Like '%Service Invoice%'"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt32(0)
                Else
                    Throw New Exception("Approval Error: Please verify if an approval for 'Service Invoice' exists. If none, please add the necessary approval. If the issue persists, contact your system administrator or support provider.")
                End If
            End Using
        End Using
    End Function
    Private Function funradiobuttonString() As String
        If rbCash.Checked Then
            Return "2"
        ElseIf rbCheck.Checked Then
            Return "3"
        ElseIf rbMoneyOrder.Checked Then
            Return "8"
        ElseIf rbTreasuryWarrant.Checked Then
            Return "9"
        Else
            Return String.Empty ' Return an empty string if no radio button is selected
        End If
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subformLoad()
    End Sub

    Dim DocumentID, varTransactionApprovalVersion As String
    Dim varRequestedDate, varBillingDate, varBillingDueDate As Object
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim approvalText, varApprovalLink As String


    Private dtGeneralLedgerDV As New DataTable



    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then

            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE [Transaction Table] SET Active = 0 WHERE (ID = " & dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value & ")"
                'strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL))
                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)
                If boolExecuteNoneQuery Then
                    lngDataGridIndex = 0
                    subformLoad()
                    MessageBox.Show("Deleted successfully!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private dtGeneralLedgerItemsDV As New DataTable
    Private dtContraAccountDV As DataTable
    Dim dtApproval As DataTable
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

    Private Sub subSearch()
        Dim searchQuery As String = txtSearch.Text.Trim()

        searchQuery = searchQuery.Replace("[", "[[]").Replace("]", "[]]")

        Dim filter As String = String.Format(
     "[Status] LIKE '%{0}%' OR " &
     "[Customer Name] LIKE '%{0}%' OR " &
     "[Remarks] LIKE '%{0}%' OR " &
     "[Fund] LIKE '%{0}%' OR " &
     "[Remarks] LIKE '%{0}%' OR " &
     "CONVERT([Invoice Number], 'System.String') LIKE '%{0}%' OR " &
     "CONVERT([Invoice Date], 'System.String') LIKE '%{0}%' OR " &
     "CONVERT([Money Order Date], 'System.String') LIKE '%{0}%' OR " &
     "CONVERT([Check Date], 'System.String') LIKE '%{0}%'",
     searchQuery
 )

        If dgvSearchFields.DataSource Is Nothing OrElse Not TypeOf dgvSearchFields.DataSource Is DataTable Then
            MessageBox.Show("No data source found for the DataGridView.")
            Return
        End If

        Dim dataTable As DataTable = TryCast(dgvSearchFields.DataSource, DataTable)
        If dataTable IsNot Nothing Then
            dataTable.DefaultView.RowFilter = filter
        End If

    End Sub

    Public Property PrintThe As String
    Public customerID As String
    Dim varPaymentTerms, varApprover, varTotal, varRemarks, varStatus As String
    Dim varItem, varChargeAccount, varQuantity, varPrice, varSubTotal, varUnit, varRemainingBalance As String


    Private Sub frmGeneralOR_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnApprove.Visible = False
        btnReject.Visible = False
        AddHandler dgvSearchFields.CellFormatting, AddressOf dgvSearchFields_CellFormatting
        AddHandler DataGridView1.CellFormatting, AddressOf DataGridView1_CellFormatting

        SetPanelBackgroundImages()

        Me.Icon = frmDigitization.Icon
        subformLoad()
        subComboBoxLoad("Name", "Funds", cbxFunds)
        LoadCommunityTaxCertificateDepartment(userDepartmentID)
    End Sub

    Private Sub dgvSearchFields_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvSearchFields.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgvSearchFields.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Total"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = DataGridView1.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Sub-Total"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()
        btnAttachment.BackgroundImage = resourcesManager.activeBackground

        If gbxDetails IsNot Nothing Then
            gbxDetails.BackgroundImage = resourcesManager.activeBackground
            gbxDetails.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If gbxList IsNot Nothing Then
            gbxList.BackgroundImage = resourcesManager.activeBackground
            gbxList.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Public Sub LoadCommunityTaxCertificateDepartment(vendorID As Integer)
        strSQL = "Select Code, Name " &
            "From Department " &
            "Where Active = 1 And ID = @ID "
        Dim parameters() As SqlParameter = {
            New SqlParameter("@ID", vendorID)
     }
        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then
            Dim department As String = dt(0)("Code").ToString & ", " &
                dt(0)("Name").ToString()
            varDepartmentID = vendorID
            txtAgency.Text = department
        End If
    End Sub
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        If {1, 2, 3, 4}.Contains(userDepartmentID) Then

            strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

            dt = funExecuteQuery(strSQL)

            cbxParam.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                Next
                cbxParam.SelectedIndex = 0
            End If

        Else
            cbxParam.Items.Clear()
            cbxParam.Items.Add(("General Fund") & "")
        End If

    End Sub
    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub
    Private Sub subformLoad()
        btnPrint.Visible = False
        generalLedgerDataGridView()
        contraLedgerDataGridView()
        generalLedgerItemDataGridView()
        subDataGridViewLoad()
        subArrangeGrid()
        transactionDataGridView()
        arrangeGridwithCharge()
        'dgAttachmentListPopulate()
        subComboBoxLoad("Name", "Funds", cbxFunds)
        dgAttachmentListPopulate()
        boolAdd = True

        Panel3.Enabled = False
        dgvSearchFields.Enabled = True

    End Sub
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            txtSearch.Text = ""
            isSelectedFromPayee = "false"
            isSelectedFromCorp = "false"
            lngDataGridIndex = 0
            clearFields()
            ClearDataGridViewRows(DataGridView1)
            ClearDataGridViewRows(dgvAttachment)
            ClearDataGridViewRows(dialogList.dgPublicList)
            ClearDataTableRows(dtContraAccountDV)
            ClearDataTableRows(dtGeneralLedgerItemsDV)
            ClearDataGridViewRows(dialogAttachment.dgPublicAttachment)
            clearFields()
            subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "6", lblInvoiceNumber)
            LoadCommunityTaxCertificateEmployee(userEmployeeID)
            subButtonEnable(False, False, False, True, True)

            Panel3.Enabled = True
            dgvSearchFields.Enabled = False



            Dim dtCustomers As DataTable = funExecuteQuery("SELECT [Name] FROM Customer WHERE Active = 1")
            Dim autoSource As New AutoCompleteStringCollection()

            For Each row As DataRow In dtCustomers.Rows
                autoSource.Add(row("Name").ToString())
            Next

            txtVendor.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            txtVendor.AutoCompleteSource = AutoCompleteSource.CustomSource
            txtVendor.AutoCompleteCustomSource = autoSource


        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
        lblCollectingOfficer.Text = $"{fullName}"


    End Sub
    Private Sub subComboBoxLoadforDocument(ByVal strDatabasePrefix As String, ByVal strDatabaseCurrentNumber As String, ByVal strDatabaseSuffix As String, ByVal ID As String, ByVal txtDisplay As Label)
        Try
            ' Construct the SQL query with proper formatting
            strSQL = "SELECT [" & strDatabasePrefix & "], [" & strDatabaseCurrentNumber & "], [" & strDatabaseSuffix & "] " &
                 "FROM [Document Type] WHERE Active = 1 And ID = '" & ID & "'"

            ' Execute the query and get the DataTable
            dt = funExecuteQuery(strSQL)

            ' Check if the DataTable has any rows
            If dt.Rows.Count > 0 Then
                ' Access the first row
                Dim row As DataRow = dt.Rows(0)

                ' Extract values from the columns
                Dim currentnumber As Integer = Integer.Parse(row(strDatabaseCurrentNumber).ToString()) + 1

                doccurrentNumber = currentnumber

                ' Get the current year and month
                Dim currentDay As String = DateTime.Now.Day.ToString()
                Dim currentMonth As String = DateTime.Now.Month.ToString("D2") ' Format as two digits

                ' Concatenate the string with year, month, and current number
                Dim uneditablePart As String = $"{currentDay}-{currentMonth}-{currentnumber}"

                txtDisplay.Text = currentnumber

            Else
                ' Handle case where no rows are returned
                txtDisplay.Text = "No data found"
            End If
        Catch ex As Exception
            ' Log or display the exception message
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
    End Sub
    Private Sub clearFields()
        txtVendor.Text = ""
        txtTotal.Text = 0
        txtDraweeBank.Text = ""
        txtNumber.Text = ""
        txtOrderNumber.Text = ""
        txtOrderNumber.Text = ""
        rbCash.Checked = False
        rbTreasuryWarrant.Checked = False
        rbCheck.Checked = False
        rbMoneyOrder.Checked = False
        txtRemarks.Text = ""
        dtpCheckDate.Value = New DateTime(1900, 1, 1)
        dtpMoneyOrder.Value = New DateTime(1900, 1, 1)

    End Sub
    Public Sub ClearDataTableRows(dt As DataTable)
        ' Clear rows of the DataTable without affecting columns
        If dt IsNot Nothing Then
            dt.Rows.Clear()
        End If
    End Sub
    Public Sub ClearDataGridViewRows(dgv As DataGridView)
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
    Private Sub arrangeGridwithCharge()
        With DataGridView1

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("FPP").Visible = False
            .Columns("Remarks").Visible = False
            .Columns("UniqueID").Visible = False
            .Columns("Item ID").Visible = False
            .Columns("Charge Account ID").Visible = False
            .Columns("TAX Code ID").Visible = False
            .Columns("Sub-Total Vat Ex").Visible = False
            .Columns("EWT").Visible = False
            .Columns("EWT Rate").Visible = False
            .Columns("Discount Rate").Visible = False
            .Columns("Discounts").Visible = False
            .Columns("Price Vat Exclusive").Visible = False
            .Columns("Withheld Amount").Visible = False
            .Columns("Charge Account").Visible = False
            .Columns("Quantity").Visible = False
            .Columns("Item Unit ID").Visible = False
            .Columns("Item Unit").Visible = False
            .Columns("Price").Visible = False
            .Columns("Tax Name").Visible = False
            .Columns("Tax Rate").Visible = False
            .Columns("Vat-Total").Visible = False
            .Columns("Discounted").Visible = False
            .Columns("Credit").Visible = False
            .Columns("Debit").Visible = False
            .Columns("Amount Due").Visible = False
            .Columns("Normal Balance").Visible = False
            .Columns("Vatable").Visible = False
            .Columns("Account Code").DisplayIndex = 10

        End With
    End Sub
    Private Sub subArrangeGrid()
        With dgvSearchFields

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("Link ID").Visible = False
            .Columns("AP AR").Visible = False
            .Columns("Requested By").Visible = False
            .Columns("Credit").Visible = False
            .Columns("Debit").Visible = False
            .Columns("Document Type ID").Visible = False
            .Columns("Customer ID").Visible = False
            .Columns("Approval Progress").Visible = False
            .Columns("Approval Version").Visible = False
            .Columns("Billing Due Date").Visible = False
            .Columns("Billing Address").Visible = False
            .Columns("Debit").Visible = False
            .Columns("Payment Method ID").Visible = False
            .Columns("Amount Received").Visible = False
            .Columns("Remaining Balance").Visible = False
            .Columns("Payment Type").Visible = False
            .Columns("Amount in Words").Visible = False
            .Columns("Withheld Amount").Visible = False
            .Columns("Vat-Total").Visible = False
            .Columns("Discounts").Visible = False
            .Columns("Amount Due").Visible = False
            .Columns("Vat Excluded Price").Visible = False
            .Columns("Funds ID").Visible = False
            .Columns("Status").Width = 150
            .Columns("Invoice Date").Width = 70

        End With
    End Sub
    Private Sub transactionDataGridView()

        If dgvSearchFields.Rows.Count > 0 Then
            strSQLItem = "SELECT a.UniqueID,
    a.[Item ID],
    b.Name AS [Nature of Collection],
    a.[Charge Account ID],
   g.Name AS 'Charge Account',
    a.Quantity,
    a.[Item Unit ID],
    d.Name AS 'Item Unit',
    a.Price,
    a.[TAX Code ID],
    e.Code AS 'Tax Name',
    e.Rate AS 'Tax Rate',
    a.[Sub-Total Vat Ex],
    a.Discounted,
    a.Credit,
    a.Debit,
    a.[Vat-Total],
    a.EWT,
    a.[Withheld Amount],
    a.[Sub-Total],
    a.[EWT Rate],
    a.Discounts,
    a.[Discount Rate],
    a.[Amount Due],
    a.[Price Vat Exclusive],
    a.Remarks,
    a.FPP,
    g.[Account Code],
a.[Normal Balance],
a.Vatable
FROM [Transaction Items] AS a
INNER JOIN Item AS b ON a.[Item ID] = b.ID
INNER JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
INNER JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
INNER JOIN [Chart of Accounts] AS g ON a.[Charge Account ID] = g.ID
WHERE a.Active = 1 AND a.[Link ID] = " & varLinkID & ""


            dtItemList = funExecuteQuery(strSQLItem)



            DataGridView1.DataSource = dtItemList
            DataGridView1.Columns("Remarks").ReadOnly = False
            boolDataGridViewCellClickItem = True


            If dtItemList.Rows.Count > 0 Then
                For Each row As DataRow In dtItemList.Rows


                    Dim item As String = row("Nature of Collection").ToString()
                    Dim chargeAccountID As String = row("Charge Account ID").ToString()



                    Dim txtSubtotal As Decimal = Convert.ToDecimal(row("Sub-Total"))


                    Dim account As String = row("Account Code").ToString()
                    Dim accountName As String = row("Charge Account").ToString()

                    Dim normalbalance As String = row("Normal Balance").ToString()


                    If normalbalance = "Debit" Then
                        dtGeneralLedgerDV.Rows.Add(varLinkID, varFunds, cbxFunds.Text, item, accountName, account, txtSubtotal, 0, "Service Invoice")
                        dtGeneralLedgerItemsDV.Rows.Add(varLinkID, varFunds, cbxFunds.Text, item, accountName, account, txtSubtotal, 0, "Service Invoice")
                    Else normalbalance = "Credit"
                        dtGeneralLedgerDV.Rows.Add(varLinkID, varFunds, cbxFunds.Text, item, accountName, account, 0, txtSubtotal, "Service Invoice")
                        dtGeneralLedgerItemsDV.Rows.Add(varLinkID, varFunds, cbxFunds.Text, item, accountName, account, 0, txtSubtotal, "Service Invoice")
                    End If

                Next

            End If



        Else
            strSQLItem = "SELECT a.UniqueID,
    a.[Item ID],
    b.Name AS 'Nature of Collection',
    a.[Charge Account ID],
    g.Name AS 'Charge Account',
    a.Quantity,
    a.[Item Unit ID],
    d.Name AS 'Item Unit',
    a.Price,
    a.[TAX Code ID],
    e.Code AS 'Tax Name',
    e.Rate AS 'Tax Rate',
    a.[Sub-Total Vat Ex],
    a.Discounted,
    a.Credit,
    a.Debit,
    a.[Vat-Total],
    a.EWT,
    a.[Withheld Amount],
    a.[Sub-Total],
    a.[EWT Rate],
    a.Discounts,
    a.[Discount Rate],
    a.[Amount Due],
    a.[Price Vat Exclusive],
    a.Remarks,
    a.FPP,
    g.[Account Code],
a.[Normal Balance],
    a.Vatable
FROM [Transaction Items] AS a
INNER JOIN Item AS b ON a.[Item ID] = b.ID
INNER JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
INNER JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
INNER JOIN [Chart of Accounts] AS g ON a.[Charge Account ID] = g.ID
WHERE a.Active = 1 AND a.[Link ID] = " & 1 & ""
            dtItemList = funExecuteQuery(strSQLItem)
            boolDataGridViewCellClickItem = True


            DataGridView1.DataSource = dtItemList
            DataGridView1.Columns("Remarks").ReadOnly = False
            DataGridView1.Columns("FPP").ReadOnly = False
        End If



    End Sub
    Private Sub dgItemList_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DataGridView1.RowsAdded

        txtTotal.Text = CalculateTotal().ToString("N2")
    End Sub
    Private Sub dgItemList_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles DataGridView1.RowsRemoved

        txtTotal.Text = CalculateTotal().ToString("N2")
    End Sub
    Private Function CalculateTotal() As Decimal
        Dim AmountTotal As Decimal = 0
        Try
            ' Calculate total from dtItemList
            For Each row As DataRow In dtItemList.Rows
                If row.RowState <> DataRowState.Deleted Then
                    Dim SubTotal As Decimal = Convert.ToDecimal(row("Sub-Total"))
                    AmountTotal += SubTotal
                End If
                If row.RowState <> DataRowState.Deleted Then
                    Dim VatTotal As Decimal = Convert.ToDecimal(row("Vat-Total"))
                    vat += VatTotal
                End If
                If row.RowState <> DataRowState.Deleted Then
                    Dim wtxTotal As Decimal = Convert.ToDecimal(row("Withheld Amount"))
                    withheld += wtxTotal
                End If
                If row.RowState <> DataRowState.Deleted Then
                    Dim disTotal As Decimal = Convert.ToDecimal(row("Discounts"))
                    discount += disTotal
                End If
                If row.RowState <> DataRowState.Deleted Then
                    Dim vatexTotal As Decimal = Convert.ToDecimal(row("Price Vat Exclusive"))
                    vatex += vatexTotal
                End If

            Next

        Catch ex As Exception
            ' Handle exceptions as needed
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try

        Return AmountTotal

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

        Dim words As String = ConvertIntegerToWords(integerPart).ToUpper() & " PESOS"

        If decimalPart > 0 Then
            words &= " AND " & decimalPart & "/100"
        End If

        Return words
    End Function

    Private Function ConvertIntegerToWords(number As Long) As String
        Dim words As String = String.Empty

        If number = 0 Then
            Return "ZERO"
        End If

        If number < 0 Then
            Return "MINUS " & ConvertIntegerToWords(Math.Abs(number))
        End If

        Dim unitsMap() As String = {"", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN"}
        Dim tensMap() As String = {"", "", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"}

        If (number \ 1000000000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000000000) & " TRILLION "
            number = number Mod 1000000000000
        End If

        If (number \ 1000000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000000) & " BILLION "
            number = number Mod 1000000000
        End If

        If (number \ 1000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000) & " MILLION "
            number = number Mod 1000000
        End If

        If (number \ 1000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000) & " THOUSAND "
            number = number Mod 1000
        End If

        If (number \ 100) > 0 Then
            words &= ConvertIntegerToWords(number \ 100) & " HUNDRED "
            number = number Mod 100
        End If

        If number > 0 Then
            If words <> String.Empty Then
                words &= "AND "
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

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT 
    a.ID,
    a.[Link ID],
    a.Status,
    a.[AP AR],
    a.[Document Type ID],
    a.[Requested By],
    a.[Invoice Date],
    a.[Customer ID],
    a.[Customer Name],
    a.[Invoice Number],
    a.[Billing Due Date],
    a.[Billing Address],
    a.[Payment Method ID],
    a.Total,
    a.[Amount Received],
    a.[Remaining Balance],
    a.[Payment Type],
    a.Remarks,
    a.Credit,
    a.Debit,
    a.[Amount in Words],
    a.[Withheld Amount],
    a.[Vat-Total],
    a.Discounts,
    a.[Amount Due],
    a.[VAT Excluded Price],
    a.[Approval Progress],
    a.[Approval Version],
    a.[Funds ID],
    b.[Department ID],
    c.Name As [Fund],
    a.[Payee Bank],
    a.[Check Date],
    a.[Money Order],
    a.[Money Order Date]
FROM 
    [Transaction Table] As a
Inner Join Employee As b on a.[Requested By] = b.ID
Inner Join Funds As c on a.[Funds ID] = c.ID
WHERE 
    a.Active = 1 And a.[AP AR] = @condition
Order By a.[Created Date] Desc
"
        Dim parameters() As SqlParameter = {
        New SqlParameter("@condition", "Official Receipt")
        }
        dt = funExecuteQueryImage(strSQL, parameters)

        boolDataGridViewCellClick = False
        dgvSearchFields.DataSource = dt
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()
        If dgvSearchFields.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If

    End Sub
    Private Sub dgItemList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvSearchFields.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgvSearchFields.CurrentCell Is Nothing Then

            ClearDataGridViewRows(dialogList.dgPublicList)
            ClearDataTableRows(dtContraAccountDV)
            ClearDataTableRows(dtGeneralLedgerItemsDV)
            varLinkID = dgvSearchFields.Item("Link ID", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varLink = varLinkID
            txtVendor.Text = dgvSearchFields.Item("Customer Name", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varStatus = dgvSearchFields.Item("Status", dgvSearchFields.CurrentRow.Index).Value.ToString()
            txtRemarks.Text = dgvSearchFields.Item("Remarks", dgvSearchFields.CurrentRow.Index).Value.ToString()
            lblInvoiceNumber.Text = dgvSearchFields.Item("Invoice Number", dgvSearchFields.CurrentRow.Index).Value.ToString()
            dtpInvoiceDate.Value = dgvSearchFields.Item("Invoice Date", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varRequestedBy = dgvSearchFields.Item("Requested By", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varDepartmentID = dgvSearchFields.Item("Department ID", dgvSearchFields.CurrentRow.Index).Value.ToString()

            varPaymentMethod = dgvSearchFields.Item("Payment Method ID", dgvSearchFields.CurrentRow.Index).Value.ToString()
            txtDraweeBank.Text = dgvSearchFields.Item("Payee Bank", dgvSearchFields.CurrentRow.Index).Value.ToString()
            dtpCheckDate.Value = dgvSearchFields.Item("Check Date", dgvSearchFields.CurrentRow.Index).Value
            txtOrderNumber.Text = dgvSearchFields.Item("Money Order", dgvSearchFields.CurrentRow.Index).Value.ToString()
            dtpMoneyOrder.Value = dgvSearchFields.Item("Money Order Date", dgvSearchFields.CurrentRow.Index).Value
            cbxFunds.Text = dgvSearchFields.Item("Fund", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varFunds = dgvSearchFields.Item("Funds ID", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varTotal = dgvSearchFields.Item("Total", dgvSearchFields.CurrentRow.Index).Value.ToString()
            Select Case varPaymentMethod
                Case "2"
                    rbCash.Checked = True
                Case "3"
                    rbCheck.Checked = True
                Case "8"
                    rbMoneyOrder.Checked = True
                Case "9"
                    rbTreasuryWarrant.Checked = True

            End Select


            LoadCommunityTaxCertificateDepartment(varDepartmentID)
            LoadCommunityTaxCertificateEmployee(varRequestedBy)
            transactionDataGridView()
            dgAttachmentListPopulate()
            varTransactionApprovalVersion = dgvSearchFields.Item("Approval Version", dgvSearchFields.CurrentRow.Index).Value.ToString()
            approvalOrder = dgvSearchFields.Item("Approval Progress", dgvSearchFields.CurrentRow.Index).Value.ToString()
            approvalProgress = dgvSearchFields.Item("Approval Progress", dgvSearchFields.CurrentRow.Index).Value.ToString() + 1

            dtGeneralLedgerDV.Rows.Add(varLinkID, 1, "General Fund", "Cash - Local Treasury", "Cash - Local Treasury", "1-01-01-010", varTotal, 0, "Service Invoice")

            btnPrint.Visible = True

            If varStatus = "Posted" Then
                HideApprovalButtons()

                btnPrint.Text = "Print"

                btnEdit.Enabled = False
                funGetReason(varStatus, lblStat)
            ElseIf varStatus = "Rejected" Then

                btnEdit.Enabled = True
                btnPrint.Text = "Preview"

                funGetReason(varStatus, lblStat)
            ElseIf varStatus = "Requested" Then
                btnEdit.Enabled = False
                btnPrint.Text = "Preview"

                funGetReason(varStatus, lblStat)
                Select Case approvalProgress
                    Case 1
                        approvalText = "1 – First"
                    Case 2
                        approvalText = "2 – Second"
                    Case 3
                        approvalText = "3 - Third"
                    Case 4
                        approvalText = "4 - Fourth"
                    Case 5
                        approvalText = "5 - Fifth"
                    Case 6
                        approvalText = "6 - Sixth"
                    Case 7
                        approvalText = "7 - Seventh"
                    Case 8
                        approvalText = "8 - Eighth"
                    Case 9
                        approvalText = "9 - Ninth"
                    Case Else
                        approvalText = "Invalid" ' Optional: Handle unexpected values
                End Select
                subApproval()
            Else
                btnPrint.Text = "Print"
                HideApprovalButtons()

                btnEdit.Enabled = False
                funGetReason(varStatus, lblStat)
            End If

            getAttachment(varLinkID)

        End If
    End Sub
    Private Sub btnShowList_Click(sender As Object, e As EventArgs) Handles btnShowList.Click
        dialogList.condition = "Employee"
        dialogList.strForm = "DisbursementPayee"
        dialogList.strType = "EmployeeOBR"
        dialogList.BringToFront()
        dialogList.ShowDialog()
    End Sub

    Private Sub funGetReason(Status As String, label As Label)
        ' Clear the existing tooltip first to avoid showing old values
        toolTip.SetToolTip(label, String.Empty)

        ' Define the query and parameters
        Dim parameters() As SqlParameter
        Dim query As String = "SELECT Remarks, [Created By] FROM [Approval Audit] WHERE [Invoice Link] = @InvoiceLink AND ID = (SELECT MAX(ID) FROM [Approval Audit] WHERE [Invoice Link] = @InvoiceLink)"
        parameters = {
        New SqlParameter("@InvoiceLink", varLinkID)
    }

        ' Execute the query
        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

        ' Update the label text and color based on Status
        Select Case Status
            Case "Rejected"
                label.ForeColor = Color.Red  ' Make the label red for rejected
                label.Text = "Status: " & Status

                ' Set the tooltip to Remarks for rejected status
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Dim remarks As String = dt.Rows(0)("Remarks").ToString() & " Rejected By: " & dt.Rows(0)("Created By").ToString()
                    toolTip.SetToolTip(label, remarks)
                Else
                    ' If no Remarks, fall back to status
                    toolTip.SetToolTip(label, Status)
                End If

            Case "Posted"
                label.ForeColor = Color.Green  ' Make the label green for posted
                label.Text = "Status: " & Status
                ' Set the tooltip to the status text
                toolTip.SetToolTip(label, Status)

            Case "Requested"
                label.ForeColor = Color.Yellow  ' Make the label yellow for requested
                label.Text = "Status: " & Status
                ' Set the tooltip to the status text
                toolTip.SetToolTip(label, Status)
            Case Else
                ' Optional: handle other statuses
                label.ForeColor = Color.Black  ' Default to black if the status is unknown
                label.Text = Status
                ' Set the tooltip to the status text
                toolTip.SetToolTip(label, Status)
        End Select
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnIndividual.Click

        dialogCitizen.strForm = "Service"
        dialogCitizen.BringToFront()
        dialogCitizen.ShowDialog()

    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        dialogPayable.condition = "Customer"
        dialogPayable.strForm = "Service"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()


    End Sub
    Public Sub LoadCommunityTaxCertificateData(customerID As Integer)
        strSQL = "SELECT a.ID, a.Code, a.[First Name], a.[Middle Name], a.[Last Name], a.[Name] " &
                               "FROM Customer AS a " &
                               "WHERE a.ID = @ID AND (LOWER(a.Type) LIKE LOWER(@Type)) "

        Dim parameters() As SqlParameter = {
            New SqlParameter("@ID", customerID),
                New SqlParameter("@Type", "Individual")
        }

        'MessageBox.Show(customerID)

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)
        Dim displayName As String

        If dt.Rows.Count > 0 Then
            Dim row As DataRow = dt.Rows(0)
            If IsDBNull(row("Name")) Then
                With Me
                    .txtVendor.Text = row("First Name").ToString() + " " + row("Middle Name").ToString() + " " + row("Last Name").ToString()
                End With
            Else
                With Me
                    .txtVendor.Text = row("Name").ToString()
                End With
            End If

        End If
    End Sub
    Public Sub LoadCommunityTaxCertificateVendor(vendorID As Integer)
        strSQL = "Select a.Name " &
             "From Customer As a " &
             "Where a.Active = 1 And a.ID = @ID "

        Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", vendorID)
    }
        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then
            Dim row As DataRow = dt.Rows(0)
            With Me
                .txtVendor.Text = dt(0)("Name").ToString()
            End With
        End If
    End Sub


    Private Function funNumberofApproverperSequence(linkid As String) As Integer
        Try
            Dim query As String = "SELECT [ID] FROM [dbo].[Approvers] Where [Link ID] = " & linkid & " And [Approval Version] = " & varTransactionApprovalVersion & " "

            Dim dt As DataTable = funExecuteQueryImage(query)

            Return dt.Rows.Count
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Private Function funNumberofSequence() As Integer
        Try
            Dim query As String =
"SELECT a.ID FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID WHERE a.Active = 1 AND 
LOWER(b.[Name]) LIKE '%Service Invoice%' And a.[Version] = " & varTransactionApprovalVersion & ""


            Dim dt As DataTable = funExecuteQueryImage(query)

            Return dt.Rows.Count

        Catch ex As Exception
            Return 0
        End Try
    End Function
    Private Function funNumberofApprovedperSequence(linkid As String, sequenceOrder As Integer, invoiceLink As String) As Integer
        sequenceOrder -= 1
        Try
            Dim query As String = "Select ID From [Approval Audit] Where [Link ID] = " & linkid & " AND [Sequence Order] = " & sequenceOrder & " AND [Invoice Link] = " & invoiceLink & " AND [Approval Version] = " & varTransactionApprovalVersion & " "
            Dim dt As DataTable = funExecuteQueryImage(query)

            Return dt.Rows.Count
        Catch ex As Exception
            Return 0
        End Try

    End Function
    Private Function funListedAsApproved(linkid As String) As Boolean
        Dim query As String = "SELECT COUNT(*) AS SequenceCount FROM [Approval Audit] WHERE [Link ID] = @LinkID AND [Position or Employee ID] = @EmployeeID AND [Invoice Link] = " & varLinkID & " AND [Approval Version] = " & varTransactionApprovalVersion & " "
        Dim parameters As SqlParameter() = {
        New SqlParameter("@LinkID", linkid),
        New SqlParameter("@EmployeeID", userEmployeeID)
    }

        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

        If dt.Rows.Count > 0 AndAlso Convert.ToInt32(dt.Rows(0)("SequenceCount")) > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Function funListedAsApprover(linkid As String) As Boolean
        Dim query As String = "SELECT [Position or Employee],[Position or Employee ID],[Amount From],[Amount To]
  FROM [dbo].[Approvers] Where [Link ID] = " & linkid & " And [Approval Version] = " & varTransactionApprovalVersion & " "
        Dim dtapproverlist As DataTable = funExecuteQueryImage(query)
        Dim condition As Integer
        For Each row As DataRow In dtapproverlist.Rows


            Dim positionEmployee As String = row("Position Or Employee")
            Dim positionEmployeeID As Integer = row("Position or Employee ID")
            Dim amountFrom As Decimal = row("Amount From")
            Dim amountTo As Decimal = row("Amount To")


            If (positionEmployee = "Position" AndAlso positionEmployeeID = userPositionID) OrElse (positionEmployee = "Employee" AndAlso positionEmployeeID = userEmployeeID) Then
                If amountFrom <= varTotal And varTotal <= amountTo Then
                    condition = +1
                Else

                End If
            Else

            End If
        Next
        If condition > 0 Then
            Return True
        Else
            Return False

        End If

    End Function
    Private Sub subApproval()
        ' Get required approval conditions

        Dim normalizedApprovalText As String = approvalText.Split(" "c)(0).Trim()
        Dim query As String = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
        "FROM [Approval Matrix] AS a " &
        "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Service Invoice%' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion"

        Dim parameters() As SqlParameter = {
        New SqlParameter("@condition", normalizedApprovalText),
          New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
    }

        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

        If dt.Rows.Count = 0 Then Exit Sub ' Early exit if no data is found

        varApprovalLink = dt(0)("Link ID").ToString()
        Dim approvalMode As String = dt(0)("All Or Majority").ToString()
        Dim approvalRequired As Integer = CInt(dt(0)("Number of Approver"))
        'Get if status is Posted or not
        If varStatus <> "Posted" Then
            'Approval Mode if all the listed approver per sequence needs to approve the item before posting or going to next sequence
            If approvalMode = "All" Then

                'Compare the number of sequence needed per item to the progress of the sequence per item: if this is the last sequence of the progress
                If funNumberofSequence() = approvalProgress Then

                    If funNumberofApproverperSequence(varApprovalLink) <= funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        HideApprovalButtons()
                    ElseIf funNumberofApproverperSequence(varApprovalLink) - 1 = funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then

                                btnApprove.Text = "Post"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    ElseIf funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then

                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If

                        Else
                            HideApprovalButtons()
                        End If
                    End If
                    'Compare the number of sequence needed per item to the progress of the sequence per item: sequence before the last
                ElseIf funNumberofSequence() > approvalProgress Then
                    If funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    End If
                End If
                'Approval Mode if only required number of approver sequence is needed before posting or going to next sequence
            ElseIf approvalMode = "Majority" Then
                If funNumberofSequence() = approvalProgress Then
                    If funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) = approvalRequired Then
                        HideApprovalButtons()
                    ElseIf approvalRequired - 1 = funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Post"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    ElseIf approvalRequired > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    End If
                ElseIf funNumberofSequence() > approvalProgress Then
                    If funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    End If
                End If
                'Else if the status is not posted
            Else
                HideApprovalButtons()
            End If
        End If
    End Sub
    Private Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
        Dim reasonForRejection As String = String.Empty
        Dim transactionLog As New StringBuilder()
        Try
            If dgvSearchFields.CurrentCell Is Nothing Then
                MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If


            If MessageBox.Show("Are you sure you want to reject this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                reasonForRejection = InputBox("Please provide a reason for rejection:", "Rejection Reason")
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

                Try
                    Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
                                  "[Status] = @Status, " &
                                  "[Approval Progress] = @ApprovalProgress " &
                                  "WHERE [ID] = @ID"

                    Dim apArUpdateParameters As SqlParameter() = {
    New SqlParameter("@Status", "Rejected"),
    New SqlParameter("@ApprovalProgress", 0),
    New SqlParameter("@ID", dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value)
}
                    transactionLog.AppendLine("UPDATE " & "Transaction Table")
                    For Each param As SqlParameter In apArUpdateParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                        Throw New Exception("Failed to update [Transaction Table] table.")
                    End If
                    Dim approvalAuditCommand As String = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Rejection Date],[Remarks],[Created By],[Created Date], [Approval Version]) " &
                                   "VALUES (@LinkID, @InvoiceLink, GETDATE(), @Remarks, @CreatedBy, GETDATE(), @ApprovalVersion)"

                    Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
              New SqlParameter("@InvoiceLink", varLinkID),
                New SqlParameter("@Remarks", reasonForRejection),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
            }
                    transactionLog.AppendLine("INSERT INTO " & "Approval Audit")
                    For Each param As SqlParameter In approvalAuditParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                        Throw New Exception("Failed to update [Approval Audit] table.")
                    End If

                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    funAuditTrailPlus("Disbursement Voucher", "sorted in script", transactionLog.ToString(), "")
                    subformLoad()
                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    connectionSQL.Close()
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
        End Try
    End Sub


    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        numberofApproverperSequence = (funNumberofApproverperSequence(varApprovalLink) - 1) - funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID)
        Dim transactionLog As New StringBuilder()

        If dgvSearchFields.CurrentCell Is Nothing Then
            MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Are you sure you want to Approve this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            connectionSQL.Open()

            Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

            Dim postingDate As DateTime = DateTime.Now

            Try
                Dim apArUpdateCommand As String
                Dim approvalAuditCommand As String

                If btnApprove.Text = "Post" Then

                    Dim inputForm As New frmPostingPeriod()
                    If inputForm.ShowDialog() = DialogResult.OK Then
                        postingDate = inputForm.PostingDateValue

                        apArUpdateCommand = "UPDATE [Transaction Table] SET [Posting Date] = @postingDate, " &
                                    "[Approval Progress] = @DocumentType, Status = 'Posted' " &
                                    "WHERE ID = @ID"

                        For Each GeneralledgerRow As DataRow In dtGeneralLedgerDV.Rows
                            Dim glLinkID As String = GeneralledgerRow("Link ID").ToString()
                            Dim glFundID As String = GeneralledgerRow("Fund ID").ToString()
                            Dim glFundName As String = GeneralledgerRow("Fund Name").ToString()
                            Dim glItemName As String = GeneralledgerRow("Ledger Item").ToString()
                            Dim glAccountName As String = GeneralledgerRow("Account Name").ToString()
                            Dim glAccountCode As String = GeneralledgerRow("Account Code").ToString()
                            Dim glDebit As Decimal = GeneralledgerRow("Debit").ToString()
                            Dim glCredit As Decimal = GeneralledgerRow("Credit").ToString()

                            Dim insertGeneralLedgerCommand As String = "Insert Into [General Ledger] ([Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name], [Posting Period]) " &
                                                                        "Values (@LinkID, @FundID, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocuTypeName, @postingPeriod) "

                            Dim insertGeneralLedgerParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", glLinkID),
                            New SqlParameter("@FundID", glFundID),
                            New SqlParameter("@FundName", glFundName),
                            New SqlParameter("@LedgerItem", glItemName),
                            New SqlParameter("@AccountName", glAccountName),
                            New SqlParameter("@AccountCode", glAccountCode),
                            New SqlParameter("@Debit", glDebit),
                            New SqlParameter("@Credit", glCredit),
                            New SqlParameter("@CreatedBy", strUser),
                                                    New SqlParameter("@DocuTypeName", "Community Tax"),
    New SqlParameter("@postingPeriod", postingDate)
                            }
                            transactionLog.AppendLine("Insert Into " & "General Ledger")
                            For Each param As SqlParameter In insertGeneralLedgerParameters
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next
                            If Not funExecuteNoneQueryTransaction(insertGeneralLedgerCommand, insertGeneralLedgerParameters, transaction) Then
                                Throw New Exception("Error Critical: General Ledger Error Screenshot then Contact Support Provider")
                            End If
                        Next

                    Else
                        Exit Sub
                    End If


                ElseIf btnApprove.Text = "Approve" Then
                    If numberofApproverperSequence = 0 Then

                    Else

                    End If

                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                    "[Approval Progress] = @DocumentType " &
                                    "WHERE ID = @ID"
                End If

                Dim apArUpdateParameters As SqlParameter() = {
                New SqlParameter("@ID", dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value),
                New SqlParameter("@DocumentType", approvalProgress),
                    New SqlParameter("@postingDate", postingDate)
            }
                transactionLog.AppendLine("Update Into " & "Transaction Table")
                For Each param As SqlParameter In apArUpdateParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                    Throw New Exception("Failed to update [Transaction Table] table.")
                End If

                approvalAuditCommand = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Position or Employee],[Position or Employee ID], " &
                                   "[Sequence Order],[Approval Order],[Approval Date],[Rejection Date],[Remarks],[Created By],[Created Date], [Approval Version]) " &
                                   "VALUES (@LinkID, @InvoiceLink, @PositionEmployee, @PositionEmployeeID, @SequenceOrder, @ApprovalOrder, GETDATE(), NULL, NULL, @CreatedBy, GETDATE(), @ApprovalVersion)"

                Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
                New SqlParameter("@InvoiceLink", varLinkID),
                New SqlParameter("@PositionEmployee", "Employee"),
                New SqlParameter("@PositionEmployeeID", userEmployeeID),
                New SqlParameter("@SequenceOrder", approvalOrder),
                New SqlParameter("@ApprovalOrder", numberofApproverperSequence),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
            }
                transactionLog.AppendLine("Insert Into " & "Approval Audit")
                For Each param As SqlParameter In approvalAuditParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                    Throw New Exception("Failed to update [Approval Audit] table.")
                End If

                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()
                funAuditTrailPlus("Community Tax", "sorted in script", transactionLog.ToString(), "")
                subformLoad()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                connectionSQL.Close()
            End Try
        End If
    End Sub

    Private Sub HideApprovalButtons()
        btnApprove.Visible = False
        btnReject.Visible = False
    End Sub
    Private Sub ShowApprovalButtons()
        btnApprove.Visible = True
        btnReject.Visible = True
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        subTriggerButtonPrint(dgvSearchFields)

    End Sub
    Public Sub subTriggerButtonPrint(dgv As DataGridView)


        If dgv.SelectedRows.Count > 0 Then
            ' Get the selected row
            Dim selectedRow As DataGridViewRow = dgv.SelectedRows(0)
            ' Get the value from the "Name" column
            PrintThe = selectedRow.Cells("Link ID").Value.ToString()
            ' Display the value in a message box or use it as needed
        Else
            MessageBox.Show("Please select a row first.")
        End If


        Dim strStoredProcedure() As String = {"SP_ServiceInvoice_8Rows"}
        Dim strSqlParameter() As String = {"@LinkID"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"Service_Invoice_Report_8row.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "General Service Invoice")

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

            'parameterField.ParameterFieldName = "My Parameter"

            '' Assign parameter value
            'parameterDiscreteValue.Value = strParam
            'parameterField.CurrentValues.Add(parameterDiscreteValue)

            '' Add the parameter to the parameter fields collection
            'parameterFields.Add(parameterField)

            '' Assign the parameter fields collection to the CrystalReportViewer
            'frmReport.CrystalReportViewer1.ParameterFieldInfo = parameterFields

            'If strStoredProcedure.Length > 1 Then
            '    For x = 1 To strStoredProcedure.Length - 1
            '        rptDocument.Subreports.Item(strReport(x)).SetDataSource(funSubReportSP(strStoredProcedure(x)))
            '    Next
            'End If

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



End Class