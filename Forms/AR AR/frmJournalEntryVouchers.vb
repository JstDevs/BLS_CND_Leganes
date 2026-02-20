Imports System.Data.SqlClient
Imports System.IO
Imports System.Text
Imports System.Xml
Imports CrystalDecisions.Shared



Public Class frmJournalEntryVouchers
    Dim dtAttachments As DataTable
    Dim dtJournalEntry As DataTable
    Dim strSQLAttachment As String
    Dim boolDataGridViewCellClickAttachment As Boolean
    Dim strSQL, strSQLupdate, strSQLadjustment, strSQLBudget, strSQLTotal As String
    Dim dt As DataTable
    Dim dtAdjustment As DataTable
    Dim dtTotal As DataTable
    Dim boolAdd, boolAdjustmentAdd, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClick2, boolDataGridViewCellClick3, boolDataGridViewCellClickAdjustment, boolDataGridViewCellClickAdjustment2 As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 30
    Dim strTable As String = "[Journal Entry Voucher]"
    Dim varID, varCode, varResponsibilityCenter, varDebitAmount, varPR, varAccountsExplanation, varCreditAmount, varFund, varTotalDebit, varTotalCredit, varInvoiceNumber, varTypeJEV, varRemarks, varTransactionApprovalVersion, varOBR, varDV, varCheck, varChqDate As String
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim approvalText, varApprovalLink, varLinkID, varLink, varStatus, varTotal As String
    Dim varDate As Object
    Dim dtApproval As DataTable
    Dim doccurrentNumber As String
    Public dtGeneralLedgerDV As New DataTable
    Dim varTotalDebitValue, varTotalCreditValue, varDebitSum, varCreditSum As Double
    Private toolTip As New ToolTip()
    Public fundCodes As String
    Public Property PrintThe As String
    Public ppeID As String
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)

            gbList.Enabled = False

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then

            lngDataGridIndex = 0
            btnAttachment.Visible = True
            btnRemoveFile.Visible = True

            clearfields()
            ClearDataGridViewRows(dgRecords)
            ClearDataGridViewRows(dgvAttachment)
            subButtonEnable(False, False, False, True, True)
            subdetailsEnable()
            cbxResponsibilityCenter.SelectedIndex = 1
            txtInvoiceNumber.Text = "-"
            dtpCheck.Value = Date.Now
            txtDebitAmount.Text = "0.00"
            txtCreditAmount.Text = "0.00"

            btnRequest.Visible = True

            txtInvoiceNumber.Visible = True
            'subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "23", txtInvoiceNumber)
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub subdetailsEnable()
        pnlHeader.Enabled = True
        pnlEntries.Enabled = True
        gbxJev.Enabled = True
    End Sub
    Private Sub subdetailsDisable()
        pnlHeader.Enabled = False
        pnlEntries.Enabled = False
        gbxJev.Enabled = False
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
    Private Sub btnAddSearchField_EnterDebit(sender As Object, e As KeyEventArgs) Handles txtDebitAmount.KeyDown
        If e.KeyCode = Keys.Enter Then
            If String.IsNullOrEmpty(cbxFund.Text) Or
        (String.IsNullOrEmpty(txtDebitAmount.Text) And String.IsNullOrEmpty(txtCreditAmount.Text)) Then
                MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            Dim fund As String = cbxFund.Text
            Dim type As String = cbxType.Text
            Dim Resp As String = cbxResponsibilityCenter.Text
            Dim accntCode As String = txtAccountCode.Text
            Dim accntName As String = txtExplanation.Text
            Dim pr As String = txtPR.Text
            Dim Debit As Decimal = If(String.IsNullOrEmpty(txtDebitAmount.Text), 0, Decimal.Parse(txtDebitAmount.Text))
            Dim Credit As Decimal = If(String.IsNullOrEmpty(txtCreditAmount.Text), 0, Decimal.Parse(txtCreditAmount.Text))

            For Each row As DataRow In dtJournalEntry.Rows
                If row("Account Code").ToString() = accntCode Then
                    MessageBox.Show("The account code already exists in the journal entry.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            Next

            computeSummation()

            dtJournalEntry.Rows.Add(Resp, fund, accntName, accntName, accntCode, pr, Debit, Credit, "Journal Entry Voucher")
        End If
    End Sub
    Private Sub btnAddSearchField_EnterCredit(sender As Object, e As KeyEventArgs) Handles txtCreditAmount.KeyDown
        If e.KeyCode = Keys.Enter Then
            If String.IsNullOrEmpty(cbxFund.Text) Or
        (String.IsNullOrEmpty(txtDebitAmount.Text) And String.IsNullOrEmpty(txtCreditAmount.Text)) Then
                MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            Dim fund As String = cbxFund.Text
            Dim type As String = cbxType.Text
            Dim Resp As String = cbxResponsibilityCenter.Text
            Dim accntCode As String = txtAccountCode.Text
            Dim accntName As String = txtExplanation.Text
            Dim pr As String = txtPR.Text
            Dim Debit As Decimal = If(String.IsNullOrEmpty(txtDebitAmount.Text), 0, Decimal.Parse(txtDebitAmount.Text))
            Dim Credit As Decimal = If(String.IsNullOrEmpty(txtCreditAmount.Text), 0, Decimal.Parse(txtCreditAmount.Text))

            For Each row As DataRow In dtJournalEntry.Rows
                If row("Account Code").ToString() = accntCode Then
                    MessageBox.Show("The account code already exists in the journal entry.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            Next

            dtJournalEntry.Rows.Add(Resp, fund, accntName, accntName, accntCode, pr, Debit, Credit, "Journal Entry Voucher")

            computeSummation()
        End If
    End Sub
    Private Sub btnAddSearchField_Click(sender As Object, e As EventArgs) Handles btnAddSearchField.Click
        If String.IsNullOrEmpty(cbxFund.Text) Or
        (String.IsNullOrEmpty(txtDebitAmount.Text) And String.IsNullOrEmpty(txtCreditAmount.Text)) Then
            MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim fund As String = cbxFund.Text
        Dim type As String = cbxType.Text
        Dim Resp As String = cbxResponsibilityCenter.Text
        Dim accntCode As String = txtAccountCode.Text
        Dim accntName As String = txtExplanation.Text
        Dim pr As String = txtPR.Text
        Dim Debit As Decimal = If(String.IsNullOrEmpty(txtDebitAmount.Text), 0, Decimal.Parse(txtDebitAmount.Text))
        Dim Credit As Decimal = If(String.IsNullOrEmpty(txtCreditAmount.Text), 0, Decimal.Parse(txtCreditAmount.Text))

        For Each row As DataRow In dtJournalEntry.Rows
            If row("Account Code").ToString() = accntCode Then
                MessageBox.Show("The account code already exists in the journal entry.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        Next

        dtJournalEntry.Rows.Add(Resp, fund, accntName, accntName, accntCode, pr, Debit, Credit, "Journal Entry Voucher")

        computeSummation()

    End Sub

    Private Sub dgItemList_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs)
        computeSummation()
    End Sub
    Private Sub dgRecordList_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs)
        computeSummation()
    End Sub
    Private Sub computeSummation()
        Dim credit As Decimal = 0
        Dim debit As Decimal = 0

        txtCreditSum.ReadOnly = False
        txtDebitSum.ReadOnly = False
        Try
            For Each row As DataGridViewRow In dgRecords.Rows

                If Not IsDBNull(row.Cells("Credit").Value) AndAlso row.Cells("Credit").Value IsNot Nothing Then

                    credit += Convert.ToDecimal(row.Cells("Credit").Value)
                End If
                If Not IsDBNull(row.Cells("Debit").Value) AndAlso row.Cells("Debit").Value IsNot Nothing Then

                    debit += Convert.ToDecimal(row.Cells("Debit").Value)
                End If

            Next
            txtCreditSum.Text = credit.ToString("#,0.00")
            txtDebitSum.Text = debit.ToString("#,0.00")

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try

        txtCreditSum.ReadOnly = True
        txtDebitSum.ReadOnly = True
    End Sub

    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As String, transaction As SqlTransaction) As Integer
        Dim id As Long = 0
        Dim query As String = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = @param)"

        Using cmd As New SqlCommand(query, connectionSQL, transaction)
            cmd.Parameters.AddWithValue("@param", cbxParam)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    id = reader.GetInt64(0)
                End If
            End Using
        End Using

        Return id
    End Function
    Private Sub NumericTextBox_KeyPress(sender As Object, e As KeyPressEventArgs)
        ' Allow control keys (Backspace, etc.)
        Dim textBox As TextBox = CType(sender, TextBox)
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "." Then
            e.Handled = True
        End If

        ' Only allow one decimal point
        If e.KeyChar = "." AndAlso textBox.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtDebitAmount_TextChanged(sender As Object, e As EventArgs) Handles txtDebitAmount.TextChanged
        txtCreditAmount.Text = "0.00"
        FormatTextBox(txtDebitAmount)

    End Sub

    Private Sub txtCreditAmount_TextChanged(sender As Object, e As EventArgs) Handles txtCreditAmount.TextChanged
        txtDebitAmount.Text = "0.00"
        FormatTextBox(txtCreditAmount)

    End Sub
    Private Sub FormatTextBox(textBox As TextBox)
        If textBox.Text.Length > 0 Then
            Dim amount As Decimal
            Dim currentCursorPosition As Integer = textBox.SelectionStart
            Dim textLengthBeforeChange As Integer = textBox.Text.Length

            ' Remove commas and format correctly
            Dim rawText As String = textBox.Text.Replace(",", "").Replace(".", "")

            If Decimal.TryParse(rawText, amount) Then
                ' Format the amount with commas and two decimal places
                textBox.Text = Format(amount / 100, "#,##0.00")

                ' Adjust the cursor position after formatting
                textBox.SelectionStart = textBox.Text.Length - (textLengthBeforeChange - currentCursorPosition)
            End If
        End If

    End Sub

    Private Function funGetCurrentNumber(transaction As SqlTransaction) As String
        Dim currentNumber As Integer = 1
        Dim query As String = "SELECT [Current Number] FROM [Document Type] WHERE [Name] = 'Journal Entry Voucher'"

        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            cmd.Transaction = transaction
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    currentNumber = reader.GetInt32(0) + 1
                End If
            End Using
        End Using


        ' Return formatted series number (4-digit padded)
        Return currentNumber.ToString("D4") ' Converts 3 -> "0003", 12 -> "0012"
    End Function

    Private Function funGetCode(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As String
        If boolDataGridViewCellClick Then
            Dim query As String = "SELECT Code FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = @ParamText)"
            Using cmd As New SqlCommand(query, transaction.Connection, transaction)
                cmd.Parameters.AddWithValue("@ParamText", cbxParam.Text)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Return reader.GetString(0)
                    Else
                        Return String.Empty
                    End If
                End Using
            End Using
        Else
            Return String.Empty
        End If
    End Function
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        If dgRecords.RowCount < 1 And cbxType.Text = "" Then
            MessageBox.Show("Add more items on Records.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If Not Decimal.Parse(txtDebitSum.Text) = Decimal.Parse(txtCreditSum.Text) Then
            MessageBox.Show("Your debit total and credit total aren't equal!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Dim transaction As SqlTransaction = Nothing
        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then


                connectionSQL.Open()
                transaction = connectionSQL.BeginTransaction()


                Dim currentNumber As String = funGetCurrentNumber(transaction)


                Dim refID As String = ""
                'add command below
                If boolAdd Then
                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")

                    Dim journalEntryHeaderInsert As String = "Insert Into [Transaction Table] ([Link ID], Status, [AP AR], [Document Type ID], [Funds ID], [Requested By], [Invoice Date], " &
                        "[Invoice Number], Total, Debit, Credit, [Jev Type], Remarks, Active, [Created By], [Created Date], [Approval Progress], [Approval Version], [Obligation Request Number], [SAI no.], [Check Number], [Check Date]) " &
                        "Values (@LinkID, @Status, @APAR, @DTID, @FundID, @RequestedBy, @InvoiceDate, @InvoiceNumber, @MainTotal, @Debit, @Credit, @JevType, @Particulars, 1, @CreatedBy, GETDATE(), 0, @ApprovalVersion, @OBRNo, @DVNo, @CheckNo, @CheckDate)"
                    Dim journalEntryHeaderParameters As SqlParameter() = {
                    New SqlParameter("@LinkID", refID),
                    New SqlParameter("@Status", "Requested"),
                    New SqlParameter("@APAR", "Journal Entry Voucher"),
                    New SqlParameter("@DTID", 23),
                    New SqlParameter("@FundID", funGetID("Name", "Funds", cbxFund.Text, transaction)),
                    New SqlParameter("@RequestedBy", userEmployeeID),
                    New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
                    New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
                    New SqlParameter("@MainTotal", Decimal.Parse(txtDebitSum.Text)),
                    New SqlParameter("@Debit", Decimal.Parse(txtDebitSum.Text)),
                    New SqlParameter("@Credit", Decimal.Parse(txtCreditSum.Text)),
                    New SqlParameter("@JevType", cbxType.Text),
                    New SqlParameter("@Particulars", txtParticulars.Text),
                    New SqlParameter("@CreatedBy", strUser),
                    New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
                    New SqlParameter("@OBRNo", txtOBR.Text),
                    New SqlParameter("@DVNo", txtDV.Text),
                    New SqlParameter("@CheckNo", txtCheck.Text),
                    New SqlParameter("@CheckDate", dtpCheck.Value)
                    }
                    transactionLog.AppendLine("Insert " & "Transaction Table")
                    For Each param As SqlParameter In journalEntryHeaderParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(journalEntryHeaderInsert, journalEntryHeaderParameters, transaction) Then
                        Throw New Exception("Saving Failed check details then try again")
                    End If

                    'Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
                    'Dim docuCurrentNumberParameters As SqlParameter() = {
                    'New SqlParameter("@Name", 23),
                    'New SqlParameter("@currentnumber", currentNumber)
                    '}
                    'If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                    '    Throw New Exception("Failed")
                    'End If

                    'Else for BoolAdd: Update area
                Else
                    refID = varLink
                    Dim journalEntryHeaderUpdate As String = "Update [Transaction Table] Set " &
                        "Status = @Status, " &
                        "[Requested By] = @RequestedBy, " &
                        "[Invoice Date] = @InvoiceDate, " &
                        "[Total] = @MainTotal, " &
                        "[Debit] = @Debit, " &
                        "[Credit] = @Credit, " &
                        "[Jev Type] = @JevType, " &
                        "[Remarks] = @Particulars, " &
                        "[Approval Progress] = 0, " &
                        "[Approval Version] = @ApprovalVersion, " &
                        "[Modify By] = @CreatedBy, " &
                        "[Modify Date] = GETDATE() " &
                        "Where ID = @ID "

                    Dim journalEntryParametersUpdate As SqlParameter() = {
                     New SqlParameter("@Status", "Requested"),
                     New SqlParameter("@RequestedBy", userEmployeeID),
                     New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
                     New SqlParameter("@MainTotal", Decimal.Parse(txtDebitSum.Text)),
                     New SqlParameter("@Debit", Decimal.Parse(txtDebitSum.Text)),
                     New SqlParameter("@Credit", Decimal.Parse(txtCreditSum.Text)),
                     New SqlParameter("@JevType", cbxType.Text),
                     New SqlParameter("@Particulars", txtParticulars.Text),
                     New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
                     New SqlParameter("@CreatedBy", strUser),
                     New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
                    }
                    transactionLog.AppendLine("Update " & "Transaction Table")
                    For Each param As SqlParameter In journalEntryParametersUpdate
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    'Execute you family
                    If Not funExecuteNoneQueryTransaction(journalEntryHeaderUpdate, journalEntryParametersUpdate, transaction) Then
                        Throw New Exception("Failed to update existing record.")
                    End If
                    'end if for command area common commands below
                End If

                Dim deleteJournalEntryItemCommand = "Delete From [Journal Entry Voucher] Where [Link ID] = @LinkID "
                Dim deleteJournalEntryItemParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}
                funExecuteNoneQueryTransaction(deleteJournalEntryItemCommand, deleteJournalEntryItemParameters, transaction)

                For Each row As DataGridViewRow In dgRecords.Rows
                    If Not row.IsNewRow Then
                        Dim responsibility As String = row.Cells("Responsibility Center").Value.ToString()
                        Dim FundName As String = row.Cells("Fund Name").Value.ToString()
                        Dim ledgerItem As String = row.Cells("Ledger Item").Value.ToString()
                        Dim accountName As String = row.Cells("Account Name").Value.ToString()
                        Dim accountCode As String = row.Cells("Account Code").Value.ToString()
                        Dim pr As String = row.Cells("PR").Value.ToString()
                        Dim Debit As Decimal = row.Cells("Debit").Value.ToString()
                        Dim Credit As Decimal = row.Cells("Credit").Value.ToString()
                        Dim docName As String = row.Cells("Document Type Name").Value.ToString()
                        Dim journalEntryItemInsertCommand As String = "Insert Into [Journal Entry Voucher] ([Link ID], [Responsibility Center], " &
                            "[Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name], PR ) " &
                        "Values (@LinkID, @ResponsiblityCenter, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocTypeName, @PR) "
                        Dim journalEntryItemParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", refID),
                            New SqlParameter("@ResponsiblityCenter", responsibility),
                            New SqlParameter("@FundName", FundName),
                            New SqlParameter("@LedgerItem", ledgerItem),
                            New SqlParameter("@AccountName", accountName),
                            New SqlParameter("@AccountCode", accountCode),
                            New SqlParameter("@Debit", Debit),
                            New SqlParameter("@Credit", Credit),
                            New SqlParameter("@CreatedBy", strUser),
                            New SqlParameter("@DocTypeName", docName),
                            New SqlParameter("@PR", pr)
                        }
                        transactionLog.AppendLine("Insert into " & "Transaction Items")
                        For Each param As SqlParameter In journalEntryItemParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(journalEntryItemInsertCommand, journalEntryItemParameters, transaction) Then
                            Throw New Exception("Failed to insert into [Journal Entry Voucher] table.")
                        End If
                    End If

                Next
                Dim deleteTransactionAttachmentsCommand As String = "DELETE FROM [Attachment] WHERE [Link ID] = @LinkID"
                Dim deleteTransactionAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                funExecuteNoneQueryTransaction(deleteTransactionAttachmentsCommand, deleteTransactionAttachmentsParameters, transaction)
                For Each attachmentRow As DataRow In dtAttachments.Rows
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
                    transactionLog.AppendLine("Insert into " & "Attachment")
                    For Each param As SqlParameter In attachmentParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                        Throw New Exception("Failed to insert into Attachment table.")
                    End If
                Next
                ' Commit the transaction
                transaction.Commit()
                connectionSQL.Close()
                funAuditTrailPlus("Journal Entry Voucher", "sorted in script", transactionLog.ToString(), "")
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
    Private Sub dgItemList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            varTransactionApprovalVersion = dgList.Item("Approval Version", dgList.CurrentRow.Index).Value.ToString()
            varLink = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()
            varLinkID = varLink
            approvalOrder = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString()
            approvalProgress = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString() + 1
            varStatus = dgList.Item("Status", dgList.CurrentRow.Index).Value.ToString()
            varDate = dgList.Item("Invoice Date", dgList.CurrentRow.Index).Value.ToString()
            varInvoiceNumber = dgList.Item("Invoice Number", dgList.CurrentRow.Index).Value.ToString()
            varTypeJEV = dgList.Item("Jev Type", dgList.CurrentRow.Index).Value.ToString()
            varRemarks = dgList.Item("Remarks", dgList.CurrentRow.Index).Value.ToString()
            varFund = dgList.Item("Fund", dgList.CurrentRow.Index).Value.ToString()
            varOBR = dgList.Item("OBR No.", dgList.CurrentRow.Index).Value.ToString()
            varDV = dgList.Item("DV No.", dgList.CurrentRow.Index).Value.ToString()
            varCheck = dgList.Item("Check Number", dgList.CurrentRow.Index).Value.ToString()
            varChqDate = dgList.Item("Check Date", dgList.CurrentRow.Index).Value.ToString()
            varDebitSum = dgList.Item("Total", dgList.CurrentRow.Index).Value
            varCreditSum = dgList.Item("Total", dgList.CurrentRow.Index).Value

            fundCodes = dgList.Item("Fund Code", dgList.CurrentRow.Index).Value.ToString()

            dtpInvoiceDate.Value = varDate
            lblInvoiceNumber.Text = varInvoiceNumber
            cbxType.Text = varTypeJEV
            txtParticulars.Text = varRemarks
            txtOBR.Text = varOBR
            txtDV.Text = varDV
            txtCheck.Text = varCheck
            dtpCheck.Value = varChqDate
            txtDebitSum.Text = varDebitSum.ToString("#,0.00")
            txtCreditSum.Text = varCreditSum.ToString("#,0.00")

            btnPrint.Visible = True
            subDataJournalViewLoad()
            dgAttachmentListPopulate()
            If varStatus = "Posted" Then
                btnPrint.Text = "Print"
                HideApprovalButtons()
                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)
            ElseIf varStatus = "Rejected" Then

                btnPrint.Text = "Preview"
                btnEdit.Enabled = True
                funGetReason(varStatus, lblStatus)
            Else
                btnPrint.Text = "Preview"
                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)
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
            End If
            loadGeneralLedger()
        End If
    End Sub
    Private Sub btnRemoveSearchField_Click(sender As Object, e As EventArgs)
        'For Each i In dgRecords.Rows
        '    'MessageBox.Show(i.cells("Account Code").value.ToString)
        '    If i.cells("Account Code").value.ToString = txtAccountCode.Text Then
        '        MessageBox.Show("Index is here")
        '    End If
        'Next

        For Each i In dgRecords.SelectedCells
            If i.selected Then
                dgRecords.Rows.RemoveAt(i.rowindex)

                If txtDebitAmount.Text = "" Then
                    varTotalDebitValue -= 0.00
                Else
                    varTotalDebitValue -= Convert.ToDouble(txtDebitAmount.Text)
                End If

                If txtCreditAmount.Text = "" Then
                    varTotalCreditValue -= 0.00
                Else
                    varTotalCreditValue -= Convert.ToDouble(txtCreditAmount.Text)
                End If

                txtDebitSum.Text = varTotalDebitValue.ToString
                txtCreditSum.Text = varTotalCreditValue.ToString
            End If
        Next
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        TryCast(dgBudget.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtBudgetSearch.Text & "%'")
    End Sub
    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnAttachment.Click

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

    Private Sub btnShowList_Click(sender As Object, e As EventArgs) Handles btnShowList.Click
        dialogList.condition = "Employee"
        dialogList.strForm = "DisbursementPayee"
        dialogList.strType = "EmployeeOBR"
        dialogList.BringToFront()
        dialogList.ShowDialog()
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
    Private Sub DisplayImage(fileData As Byte())
        Try
            ' Convert the byte array to an image
            Using ms As New MemoryStream(fileData)
                PictureBox1.Image = Image.FromStream(ms)
            End Using

            ' Display the image in the PictureBox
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
    Private Sub DisplayDefault()
        ' Hide both AxAcroPDF and PictureBox controls
        AxAcroPDF2.Visible = False
        PictureBox1.Visible = False

        ' Display a default message or image
        MessageBox.Show("This file type is not supported for preview.", "Unsupported File Type", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Private Sub dgvAttachment_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAttachment.CellClick
        If e.RowIndex >= 0 Then
            Try
                Dim row As DataGridViewRow = dgvAttachment.Rows(e.RowIndex)
                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
                Dim fileName As String = row.Cells("Data Name").Value.ToString()
                Dim fileType As String = row.Cells("Data Type").Value.ToString().ToLower()

                Dim viewerForm As New frmAttachmentViewer()
                viewerForm.LoadAttachment(fileData, fileType, fileName)
                viewerForm.ShowDialog()

            Catch ex As Exception
                MessageBox.Show("Error displaying attachment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
    'Private Sub dgvAttachment_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAttachment.CellClick
    '    ' Ensure the clicked cell is not a header cell
    '    If e.RowIndex >= 0 Then
    '        Try
    '            ' Get the selected row
    '            Dim row As DataGridViewRow = dgvAttachment.Rows(e.RowIndex)
    '            Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
    '            Dim fileName As String = row.Cells("Data Name").Value.ToString()
    '            Dim fileType As String = row.Cells("Data Type").Value.ToString().ToLower()

    '            ' Handle the display based on file type
    '            Select Case fileType
    '                Case "pdf"
    '                    ' Display PDF in AxAcroPDF
    '                    DisplayPDF(fileData, fileName)
    '                Case "jpg", "jpeg", "png", "bmp", "gif"
    '                    ' Display image in PictureBox
    '                    DisplayImage(fileData)
    '                Case Else
    '                    ' Display default message or image
    '                    DisplayDefault()
    '            End Select
    '        Catch ex As Exception
    '            MessageBox.Show("Error displaying attachment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        End Try
    '    End If
    'End Sub

    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQuery(strSQL)
        cbxParam.Items.Clear()

        If cbxParam Is cbxResponsibilityCenter Then
            cbxResponsibilityCenter.Items.Add("No Responsibility Center")
        End If

        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        subTriggerButtonPrint(dgList)
    End Sub

    Private Sub subFormLoad()
        txtSearch.Text = ""
        ClearDataGridViewRows(dialogList.dgPublicList)
        generalLedgerDataGridView()
        subDataGridViewLoad()
        dgAttachmentListPopulate()
        subDataJournalViewLoad()
        subChartOfAccountsLoad()
        subComboBoxLoad("Name", "Funds", cbxFund)
        subComboBoxLoad("Name", "Department", cbxResponsibilityCenter)
        subdetailsDisable()

        txtInvoiceNumber.Visible = False




        With dgBudget

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End With

        With dgRecords

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
            .Columns("Account Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Document Type Name").Visible = False
            .Columns("Ledger Item").Visible = False
            .Columns("Fund Name").Visible = False
        End With


        boolAdd = True
        btnAttachment.Visible = False
        btnRemoveFile.Visible = False
        btnApprove.Visible = False
        btnReject.Visible = False
        btnRequest.Visible = False
        btnEdit.Enabled = False
        gbxJev.Enabled = True
        subDataGridViewCellClick()
    End Sub
    Private Sub frmJournalEntryVouchers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        AddHandler dgRecords.CellFormatting, AddressOf dgRecords_CellFormatting


        SetPanelBackgroundImages()

        Top = 0
        Left = 0
        subFormLoad()
        dgList.ForeColor = Color.Black
        dgRecords.ForeColor = Color.Black
        dgBudget.ForeColor = Color.Black
        dgvAttachment.ForeColor = Color.Black
    End Sub

    Private Sub dgRecords_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgRecords.Columns(e.ColumnIndex).Name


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

    Private Sub btnPPE_Click(sender As Object, e As EventArgs) Handles btnPPE.Click
        Dim dtPPE As DataTable
        ppeID = "error"
        dialogPayable.condition = "PPE"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
        'MessageBox.Show("The ID is [" & ppeID & "]")

        If ppeID = "error" Then
            MessageBox.Show("PPE Not Found!", "ERROR", AcceptButton, MessageBoxIcon.Asterisk)
        Else
            strSQL = "SELECT [Depreciation Value] AS dep, [PPE Number] AS ppe FROM PPE WHERE [Link ID] = @ppe"
            Dim parameters() As SqlParameter = {New SqlParameter("@ppe", ppeID)}

            dtPPE = funExecuteQueryImage(strSQL, parameters)

            cbxType.SelectedIndex = 3
            txtParticulars.Text = "PPE Depreciation - " & dtPPE.Rows(0)("ppe")
            txtAccountCode.Text = "5-05-03-070"
            txtCreditAmount.Text = "0.00"
            txtDebitAmount.Text = dtPPE.Rows(0)("dep")

        End If
    End Sub

    Private Sub btnRemoveSearchField_Click_1(sender As Object, e As EventArgs) Handles btnRemoveSearchField.Click
        If dgRecords.SelectedRows.Count > 0 Then
            For Each selectedRow As DataGridViewRow In dgRecords.SelectedRows
                If Not selectedRow.IsNewRow Then
                    Dim drv As DataRowView = CType(selectedRow.DataBoundItem, DataRowView)
                    drv.Row.Delete()
                End If
            Next

            computeSummation()
        Else
            MessageBox.Show("Please select a row to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        subSearchBudget()
    End Sub

    Private Sub txtBudgetSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBudgetSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearchBudget()
        End If
    End Sub
    Private Sub subSearchBudget()
        Dim searchQuery As String = txtBudgetSearch.Text.Trim()

        searchQuery = searchQuery.Replace("[", "[[]").Replace("]", "[]]")

        Dim filter As String = String.Format(
        "[Account Code] LIKE '%{0}%' OR " &
        "[Shortened Code] LIKE '%{0}%' OR " &
        "[Name] LIKE '%{0}%' OR " &
        "[Account Type] LIKE '%{0}%' OR " &
        "[Description] LIKE '%{0}%' OR " &
        "[Account Category] LIKE '%{0}%' OR " &
        "[Normal Balance] LIKE '%{0}%' OR " &
        "[Account SubType] LIKE '%{0}%'",
        searchQuery
    )

        If dgBudget.DataSource Is Nothing OrElse Not TypeOf dgBudget.DataSource Is DataTable Then
            MessageBox.Show("No data source found for the DataGridView.")
            Return
        End If

        Dim dataTable As DataTable = TryCast(dgBudget.DataSource, DataTable)
        If dataTable IsNot Nothing Then
            dataTable.DefaultView.RowFilter = filter
        End If

    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        'If GroupBox1 IsNot Nothing Then
        '    GroupBox1.BackgroundImage = resourcesManager.activeBackground
        '    GroupBox1.BackgroundImageLayout = ImageLayout.Stretch
        'End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If gbList IsNot Nothing Then
            gbList.BackgroundImage = resourcesManager.activeBackground
            gbList.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel6 IsNot Nothing Then
            Panel6.BackgroundImage = resourcesManager.activeBackground
            Panel6.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If ToolStrip2 IsNot Nothing Then
            ToolStrip2.BackgroundImage = resourcesManager.activeBackground
            ToolStrip2.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Label20 IsNot Nothing Then
            Label20.Image = resourcesManager.activeBackground
            Label20.BackgroundImageLayout = ImageLayout.Stretch
        End If
    End Sub

    Private Sub cbxType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxType.SelectedIndexChanged
        lblPerson.Text = "Payee"
        txtOBR.ReadOnly = False
        txtDV.ReadOnly = True
        txtCheck.ReadOnly = True
        dtpCheck.Value = Date.Parse("1900-01-01")
        dtpCheck.Enabled = False

        Select Case cbxType.Text
            Case "Collection"
                lblPerson.Text = "Accountable Officer"
                txtOBR.ReadOnly = True
            Case "Check Disbursement"
                txtOBR.ReadOnly = False
                txtDV.ReadOnly = False
                txtCheck.ReadOnly = False
                dtpCheck.Enabled = True
                dtpCheck.Value = Date.Now
        End Select

        txtOBR.Text = ""
        txtDV.Text = ""
        txtCheck.Text = ""
        dtpCheck.Value = Date.Now
    End Sub

    Private Sub subComboBoxLoadforDocument(ByVal strDatabasePrefix As String, ByVal strDatabaseCurrentNumber As String, ByVal strDatabaseSuffix As String, ByVal ID As String, ByVal txtDisplay As MaskedTextBox)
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

                Dim currentnumber As Integer = Integer.Parse(row(strDatabaseCurrentNumber).ToString()) + 1
                doccurrentNumber = currentnumber

                ' Get the current year and month, formatted as required
                Dim currentYear As String = DateTime.Now.Year.ToString()
                Dim currentMonth As String = DateTime.Now.Month.ToString("D2") ' Ensures two digits

                ' Format the current number to be either two or three digits as needed
                Dim formattedCurrentNumber As String = currentnumber.ToString("D4")

                ' Create the uneditable part using year, month, current number, and department code
                Dim uneditablePart As String = $"{currentYear}{currentMonth}-{formattedCurrentNumber}"

                ' Set the mask for the format and prevent modification of uneditable part
                txtDisplay.Mask = "000-000000-0000"

                ' Set up the text display to align the editable portion and uneditable part
                txtDisplay.Text = "   " & uneditablePart

                ' Position the cursor at the start of the editable part to allow user input
                txtDisplay.Select(0, 0)
            Else
                ' Handle case where no rows are returned
                txtDisplay.Text = "No data found"
            End If
        Catch ex As Exception
            ' Log or display the exception message
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
    End Sub
    Private Sub txtAccountCode_TextChanged(sender As Object, e As EventArgs) Handles txtAccountCode.TextChanged
        Dim accSQL As String

        accSQL = $"SELECT * FROM [Chart of Accounts] WHERE [Account Code] = '{txtAccountCode.Text}' OR REPLACE([Account Code], '-', '') = '{txtAccountCode.Text}'"
        dt = funExecuteQuery(accSQL)

        If dt.Rows.Count > 0 Then
            txtAccountCode.Text = dt.Rows(0)("Account Code").ToString()
            txtExplanation.Text = dt.Rows(0)("Name").ToString()
        Else
            txtExplanation.Text = ""
        End If
    End Sub

    Private Sub cbxType_TextChanged(sender As Object, e As EventArgs)
        'lblPerson.Text = "Payee"
        'txtOBR.ReadOnly = False
        'txtDV.ReadOnly = True
        'txtCheck.ReadOnly = True
        'dtpCheck.Value = Date.Parse("1900-01-01")
        'dtpCheck.Enabled = False

        'Select Case cbxType.Text
        '    Case "Collection"
        '        lblPerson.Text = "Accountable Officer"
        '        txtOBR.ReadOnly = True
        '    Case "Check Disbursement"
        '        txtOBR.ReadOnly = False
        '        txtDV.ReadOnly = False
        '        txtCheck.ReadOnly = False
        '        dtpCheck.Enabled = True
        '        dtpCheck.Value = Date.Now
        'End Select

        'txtOBR.Text = ""
        'txtDV.Text = ""
        'txtCheck.Text = ""
        'dtpCheck.Value = Date.Now

        MessageBox.Show("Error : a-x2")
    End Sub

    Private Sub dgList_CurrentCellChangedtoDV(sender As Object, e As DataGridViewCellEventArgs) Handles dgBudget.CellClick

    End Sub

    Private Sub cbxFund_SelectedIndexChanged(sender As Object, e As EventArgs)
        'Dim transaction As SqlTransaction = Nothing
        'connectionSQL.Open()
        'transaction = connectionSQL.BeginTransaction()
        'Dim fundCode As String = funGetCode("Name", "Funds", cbxFund, transaction)
        'Dim currentYYMM As String = DateTime.Now.ToString("yyMM")
        'Dim currentNumber As String = funGetCurrentNumber(transaction)


        'Dim newInvoiceNumber As String = String.Format("{0}-{1}-{2}", fundCode, currentYYMM, currentNumber)

        'connectionSQL.Close()
        'txtInvoiceNumber.Text = newInvoiceNumber
    End Sub
    Private Sub subDataJournalViewLoad()

        Dim strJEV As String = "Select a.[Responsibility Center], a.[Fund Name], a.[Ledger Item], a.[Account Name], a.[Account Code], a.[PR], a.Debit, a.Credit, a.[Document Type Name] " &
                           "From [Journal Entry Voucher] a " &
                           "Where a.[Link ID] = @LinkID "

        Dim parameters() As SqlParameter = {
        New SqlParameter("@LinkID", If(String.IsNullOrEmpty(varLink), "1", varLink))
    }

        dtJournalEntry = funExecuteQueryImage(strJEV, parameters)
        dgRecords.DataSource = dtJournalEntry

    End Sub
    Private Sub loadGeneralLedger()
        ClearDataGridViewRows(dialogList.dgPublicList)

        For Each glRow As DataGridViewRow In dgRecords.Rows
            If Not glRow.IsNewRow Then
                Dim Name As String = glRow.Cells("Fund Name").Value.ToString()
                Dim ledgerItem As String = glRow.Cells("Ledger Item").Value.ToString()
                Dim accountName As String = glRow.Cells("Account Name").Value.ToString()
                Dim accountCode As String = glRow.Cells("Account Code").Value.ToString()
                Dim debit As String = glRow.Cells("Debit").Value.ToString()
                Dim Credit As String = glRow.Cells("Credit").Value.ToString()
                Dim docTypeName As String = glRow.Cells("Document Type Name").Value.ToString()



                dtGeneralLedgerDV.Rows.Add(varLinkID, getFundID(Name), Name, ledgerItem, accountName, accountCode, debit, Credit, docTypeName)
            End If



        Next


    End Sub
    Public Sub ClearDataTableRows(dt As DataTable)
        ' Clear rows of the DataTable without affecting columns
        If dt IsNot Nothing Then
            dt.Rows.Clear()
        End If
    End Sub
    Private Function getFundID(nameString As String)
        Dim strl As String = "Select ID From Funds Where Name = @Name "
        Dim parameters As SqlParameter() = {New SqlParameter("@Name", nameString)}

        Dim dt As DataTable = funExecuteQueryImage(strl, parameters)
        Dim id As String = dt(0)("ID")
        Return id

    End Function
    Private Sub dgAttachmentListPopulate()
        strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = @LinkID "
        Dim parameters() As SqlParameter = {
        New SqlParameter("@LinkID", If(String.IsNullOrEmpty(varLink), "1", varLink))
    }

        dtAttachments = funExecuteQueryImage(strSQLAttachment, parameters)

        boolDataGridViewCellClickAttachment = False
        dgvAttachment.DataSource = dtAttachments
        boolDataGridViewCellClickAttachment = True

        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White


            .Columns("Link ID").Visible = False
            .Columns("Fund Code").Visible = False
            .Columns("Approval Progress").Visible = False
            .Columns("Approval Version").Visible = False
            .Columns("AP AR").Visible = False
            .Columns("Remarks").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End With

    End Sub
    Private Sub subDataGridViewLoad()
        Dim parameters() As SqlParameter
        strSQL = "SELECT a.[Link ID], a.Status, a.[AP AR], CONCAT(e.[First Name], ' ', e.[Middle Name], ' ', e.[Last Name]) As [Requested By], a.[Invoice Date], a.[Invoice Number], a.[Jev Type], a.[Remarks], a.[Approval Progress], a.[Approval Version], f.[Code] as [Fund Code], f.[Name] as Fund, a.[Obligation Request Number] AS [OBR No.], a.[SAI No.] AS [DV No.], a.[Check Number], a.[Check Date], a.Total " &
        "From [Transaction Table] As a " &
        "INNER JOIN Employee AS e ON e.ID = a.[Requested By] " &
        "LEFT JOIN [Funds] AS f ON f.ID = a.[Funds ID] " &
        "Where a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%' " &
        "Order By a.[Created Date]"
        parameters = {
                New SqlParameter("@condition", "Journal Entry Voucher")
                }
        dt = funExecuteQueryImage(strSQL, parameters)

        boolDataGridViewCellClick = False
        dgList.DataSource = dt
        boolDataGridViewCellClick = True

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If

        If Not dgList.CurrentCell Is Nothing And lngDataGridIndex < dt.Rows.Count Then
            dgList.CurrentCell = dgList.Rows(lngDataGridIndex).Cells(1)
        End If

        If dt.Rows.Count > 0 Then
            fundCodes = dt.Rows(0)("Fund Code").ToString()
        End If
    End Sub

    Private Sub subChartOfAccountsLoad()
        Dim strChart As String = "SELECT a.[Account Code], REPLACE(a.[Account Code], '-', '') AS [Shortened Code], a.Name, a.Description, b.Name As 'Account Type',  c.Name As 'Account SubType', d.Name As 'Account Category', a.[Normal Balance] " &
            " FROM [Chart of Accounts] As a" &
            " INNER JOIN [Account Type] As b On a.[Account Type ID] = b.ID " &
            " INNER JOIN [Account SubType] As c On a.[Account SubType ID] = c.ID " &
            " INNER JOIN [Account Category] As d On a.[Account Category ID] = d.ID " &
            "WHERE (a.Active = 1) ORDER BY a.[Account Code]"
        Dim dtChart As DataTable = funExecuteQuery(strChart)

        dgBudget.DataSource = dtChart
    End Sub

    Private Sub dgList_CurrentCellChangedtoDV(sender As Object, e As EventArgs) Handles dgBudget.CellClick
        If Not dgBudget.CurrentCell Is Nothing Then
            txtAccountCode.Text = dgBudget.Item("Account Code", dgBudget.CurrentRow.Index).Value.ToString()
            txtExplanation.Text = dgBudget.Item("Name", dgBudget.CurrentRow.Index).Value.ToString()
        End If
    End Sub
    Private Sub generalLedgerDataGridView()

        If dgList.Rows.Count > 0 Then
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


    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs)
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

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs)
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

    Private Sub ToolStripButton4_Click(sender As Object, e As EventArgs)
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
    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub
    Private Sub clearfields()
        txtSearch.Text = ""
        txtAccountCode.Text = ""
        cbxType.Text = ""
        cbxResponsibilityCenter.Text = ""
        txtDebitAmount.Text = ""
        txtCreditAmount.Text = ""
        txtAccountCode.Text = ""
        txtExplanation.Text = ""
        txtPR.Text = ""
        cbxFund.Text = ""
        txtInvoiceNumber.Text = ""
        lblInvoiceNumber.Text = ""
        dtpInvoiceDate.Value = DateTime.Now
    End Sub

    Private Sub getNewInvoiceNumber()
        strSQL = "SELECT * FROM [Document Type] WHERE ID = 23"
        dt = funExecuteQuery(strSQL)

        txtInvoiceNumber.Text = $"{dt.Rows(0)("Prefix")}-{dt.Rows(0)("Current Number") + 1}-{dt.Rows(0)("Suffix")}"
        doccurrentNumber = dt.Rows(0)("Current Number") + 1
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
LOWER(b.[Name]) LIKE '%Journal Entry Voucher%' And a.[Version] = " & varTransactionApprovalVersion & ""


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
    Private Function getLatestApprovalVersion(transaction As SqlTransaction)
        Dim query As String = "Select MAX(a.[Version]) As [Latest Version] From [Approval Matrix] As a " &
                              "Inner Join [Document Type] As b On a.[Document Type ID] = b.ID " &
                              "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Journal Entry Voucher%'"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt32(0)
                Else
                    Throw New Exception("Approval Error: Please verify if an approval for 'Disbursement Voucher' exists. If none, please add the necessary approval. If the issue persists, contact your system administrator or support provider.")
                End If
            End Using
        End Using
    End Function
    Private Sub subApproval()
        ' Get required approval conditions

        Dim normalizedApprovalText As String = approvalText.Split(" "c)(0).Trim()
        Dim query As String = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
        "FROM [Approval Matrix] AS a " &
        "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Journal Entry Voucher%' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion "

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
            If dgList.CurrentCell Is Nothing Then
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
                                  "WHERE [Link ID] = @ID"

                    Dim apArUpdateParameters As SqlParameter() = {
    New SqlParameter("@Status", "Rejected"),
    New SqlParameter("@ApprovalProgress", 0),
    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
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
                    subFormLoad()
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
        If dgList.CurrentCell Is Nothing Then
            MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Are you sure you want to Approve this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            connectionSQL.Open()

            Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

            Dim fundCode As String = ""
            Dim currentYYMM As String = DateTime.Now.ToString("yyyyMM")
            Dim currentNumber As String = funGetCurrentNumber(transaction)


            Dim newInvoiceNumber As String = String.Format("{0}-{1}-{2}", fundCodes, currentYYMM, currentNumber)

            Dim postingDate As DateTime = DateTime.Now

            Try
                Dim apArUpdateCommand As String
                Dim approvalAuditCommand As String

                If btnApprove.Text = "Post" Then 'edited to approve reedit to post later

                    Dim inputForm As New frmPostingPeriod()
                    If inputForm.ShowDialog() = DialogResult.OK Then
                        postingDate = inputForm.PostingDateValue

                        apArUpdateCommand = "UPDATE [Transaction Table] SET [Posting Date] = @postingDate, " &
                                    "[Approval Progress] = @ApprovalProgress, Status = 'Posted', [Invoice Number] = @InvoiceNumber " &
                                    "WHERE [Link ID] = @ID"
                        If dtGeneralLedgerDV.Rows.Count = 0 Then
                            Throw New Exception("No data found in the General Ledger. Please select a row, verify that the ledger is populated, and try again.")
                        End If

                        'get the charge account values here
                        '                    Dim chargeAccountSums As New Dictionary(Of String, Decimal)
                        '                    Dim chargeAccountNameMap As New Dictionary(Of String, String)
                        '                    ' Get the summation of Sub tota per charge account
                        '                    For Each ledgerRow As DataRow In dtGeneralLedgerDV.Rows
                        '                        Dim chargeAccountName As String = ledgerRow("Account Name").ToString()
                        '                        Dim Debit As Decimal = Decimal.Parse(ledgerRow("Debit").ToString())
                        '                        Dim Credit As Decimal = Decimal.Parse(ledgerRow("Credit").ToString())
                        '                        Dim chargeAccountIDs As String
                        '                        Dim subTotal As Decimal

                        '                        ' Get charge account ID if account name is not "Due to BIR"
                        '                        chargeAccountIDs = getBudgetID(transaction, chargeAccountName)

                        '                        ' Calculate the sub-total based on debit or credit
                        '                        If Debit > 0 Then
                        '                            subTotal = Debit
                        '                        ElseIf Credit > 0 Then
                        '                            subTotal = Credit * -1
                        '                        End If

                        '                        ' Add the Sub-Total to the corresponding Charge Account ID sum
                        '                        If chargeAccountSums.ContainsKey(chargeAccountIDs) Then
                        '                            chargeAccountSums(chargeAccountIDs) += subTotal
                        '                        Else
                        '                            chargeAccountSums.Add(chargeAccountIDs, subTotal)
                        '                            chargeAccountNameMap.Add(chargeAccountIDs, chargeAccountName)
                        '                        End If
                        '                    Next
                        '                    For Each budgetReleaseID As String In chargeAccountSums.Keys

                        '                    Next
                        '                    'add general ledger codes here
                        '                    'Update encumbrance here
                        '                    For Each chargeAccountID As String In chargeAccountSums.Keys
                        '                        If getTotalChargedAllotmentBalance(transaction, chargeAccountID) < chargeAccountSums(chargeAccountID) Then
                        '                            'Throw exception here then add message that the release budget is insufficient for the item cost
                        '                            Throw New Exception("Failed to update the Budget table for : " & chargeAccountNameMap(chargeAccountID) & ". Insufficient Allotment Balance.")
                        '                        End If


                        '                        'Update encumbrance: deduct the incurred cost of item minus tax to encumbrance


                        '                        'Update Release: Deduct the incurred cost of the item minus tax to Released
                        '                        Dim updatedChargedAllotment As Decimal = getTotalChargedAllotmentBalance(transaction, chargeAccountID) - chargeAccountSums(chargeAccountID)
                        '                        Dim updateCommandChargedAllotment As String = "UPDATE Budget SET [Allotment Balance] = @AllotmentBalance WHERE ID = @BudgetID"

                        '                        Dim transactionupdateParametersChargedAllotment As SqlParameter() = {
                        '    New SqlParameter("@BudgetID", chargeAccountID),
                        '    New SqlParameter("@AllotmentBalance", updatedChargedAllotment)
                        '}

                        '                        'Execute the Release update
                        '                        transactionLog.AppendLine("UPDATE " & "Budget")
                        '                        For Each param As SqlParameter In transactionupdateParametersChargedAllotment
                        '                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        '                        Next
                        '                        If Not funExecuteNoneQueryTransaction(updateCommandChargedAllotment, transactionupdateParametersChargedAllotment, transaction) Then
                        '                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                        '                        End If


                        '                        Dim updatedReleased As Decimal = getTotalChargedAllotmentBalance(transaction, chargeAccountID) - chargeAccountSums(chargeAccountID)
                        '                        Dim updateCommandReleased As String = "UPDATE Budget SET [Allotment Balance] = @AllotmentBalance WHERE ID = @BudgetID"

                        '                        Dim transactionupdateParametersReleased As SqlParameter() = {
                        '    New SqlParameter("@BudgetID", chargeAccountID),
                        '    New SqlParameter("@AllotmentBalance", updatedReleased)
                        '}
                        '                        'Execute the Release update
                        '                        transactionLog.AppendLine("UPDATE " & "Budget")
                        '                        For Each param As SqlParameter In transactionupdateParametersReleased
                        '                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        '                        Next
                        '                        If Not funExecuteNoneQueryTransaction(updateCommandReleased, transactionupdateParametersReleased, transaction) Then
                        '                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                        '                        End If


                        '                        'update Charges: Add the incurred cost of the item minus tax to Charges
                        '                        Dim updatedCharges As Decimal = getTotalBudgetCharges(transaction, chargeAccountID) + chargeAccountSums(chargeAccountID)
                        '                        Dim updateCommandCharges As String = "Update Budget SET Charges = @Charges WHERE ID = @ID"
                        '                        Dim transactionupdateParametersCharges As SqlParameter() = {
                        '                        New SqlParameter("@ID", chargeAccountID),
                        '                        New SqlParameter("@Charges", updatedCharges)
                        '                        }
                        '                        transactionLog.AppendLine("UPDATE " & "Budget")
                        '                        For Each param As SqlParameter In transactionupdateParametersCharges
                        '                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        '                        Next
                        '                        'Execute the Charges update
                        '                        If Not funExecuteNoneQueryTransaction(updateCommandCharges, transactionupdateParametersCharges, transaction) Then
                        '                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                        '                        End If
                        '                    Next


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
                                                    New SqlParameter("@DocuTypeName", "Journal Entry Voucher"),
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
                                    "[Approval Progress] = @ApprovalProgress " &
                                    "WHERE [Link ID] = @ID"
                End If

                Dim apArUpdateParameters As SqlParameter() = {
                New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                New SqlParameter("@ApprovalProgress", approvalProgress),
                New SqlParameter("@InvoiceNumber", newInvoiceNumber),
                    New SqlParameter("@postingDate", postingDate)
            }
                transactionLog.AppendLine("UPDATE " & "Transaction Table" & apArUpdateCommand)
                For Each param As SqlParameter In apArUpdateParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                    Throw New Exception("Failed to update [Transaction Table] table.")
                End If

                Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
                Dim docuCurrentNumberParameters As SqlParameter() = {
                New SqlParameter("@Name", 23),
                New SqlParameter("@currentnumber", currentNumber)
                }
                If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                    Throw New Exception("Failed")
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
                transactionLog.AppendLine("UPDATE " & "Approval Audit")
                For Each param As SqlParameter In approvalAuditParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                    Throw New Exception("Failed to update [Approval Audit] table.")
                End If

                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()
                funAuditTrailPlus("Journal Entry Voucher", "sorted in script", transactionLog.ToString(), "")
                subFormLoad()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                connectionSQL.Close()
            End Try
        End If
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
    Private Sub HideApprovalButtons()
        btnApprove.Visible = False
        btnReject.Visible = False
    End Sub
    Private Sub ShowApprovalButtons()
        btnApprove.Visible = True
        btnReject.Visible = True
    End Sub
    Private Function getBudgetID(transaction As SqlTransaction, accountName As String) As Long
        Dim strBudgetID As String = "Select ID from Budget Where Name = '" & accountName & "' "
        Using cmd As New SqlCommand(strBudgetID, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt64(0)
                Else
                    Throw New Exception("Error: Fetching live Supplemental Budget : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Function getTotalChargedAllotmentBalance(transaction As SqlTransaction, ID As String) As Decimal
        Dim strBudget As String = "Select [Allotment Balance] From Budget Where Active = 1 AND ID = " & ID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    If Not IsDBNull(reader(0)) Then
                        Return reader.GetDecimal(0)
                    Else
                        Throw New Exception("Error: Allotment Balance has not been set up. Please review the budget details.")
                    End If
                Else
                    Throw New Exception("Error: Unable to fetch live Release Budget. Contact your service provider.")
                End If
            End Using
        End Using
    End Function
    Private Function getTotalAllotmentBalance(transaction As SqlTransaction, ID As String) As Decimal
        Dim strBudget As String = "Select [Allotment Balance] From Budget Where Active = 1 AND ID = " & ID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    If Not IsDBNull(reader(0)) Then
                        Return reader.GetDecimal(0)
                    Else
                        Throw New Exception("Error: Allotment Balance has not been set up. Please review the budget details.")
                    End If
                Else
                    Throw New Exception("Error: Unable to fetch live Release Budget. Contact your service provider.")
                End If
            End Using
        End Using
    End Function
    Private Function getTotalBudgetCharges(transaction As SqlTransaction, ID As String) As Decimal
        Dim strBudget As String = "Select [Charges] From Budget Where Active = 1 AND ID = " & ID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Release Budget : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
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


        Dim strStoredProcedure() As String = {"SP_JournalEntryVoucher"}
        Dim strSqlParameter() As String = {"@LinkID"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"Journal_Entry_Voucher.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmJournalEntryVoucher")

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