Imports System.Data.SqlClient
Imports System.IO
Imports System.Text
Imports System.Xml
Imports CrystalDecisions.Shared



Public Class frmPurchaseRequest
    Dim dtAttachments As DataTable
    Dim dtRecords As DataTable
    Dim strSQLAttachment As String
    Dim boolDataGridViewCellClickAttachment As Boolean
    Dim strSQL, strSQLupdate, strSQLadjustment, strSQLBudget, strSQLTotal As String
    Dim dt As DataTable
    Dim dtAdjustment As DataTable
    Dim dtTotal As DataTable
    Dim boolAdd, boolMake, boolAdjustmentAdd, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClick2, boolDataGridViewCellClick3, boolDataGridViewCellClickAdjustment, boolDataGridViewCellClickAdjustment2 As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 65
    Dim strTable As String = "[Purchase Request]"
    Dim varID, varCode, varResponsibilityCenter, varDebitAmount, varPR, varAccountsExplanation, varCreditAmount, varCharge, varTotalDebit, varTotalCredit, varInvoiceNumber, varTypeJEV, varTransactionApprovalVersion, varSAIno, varALOBSno, varSection, varPurpose, varDepartment As String
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim approvalText, varApprovalLink, varLinkID, varLink, varStatus, varTotal As String
    Dim varDate, varSAIdate, varALOBSdate As Object
    Dim dtApproval As DataTable
    Dim doccurrentNumber As String
    Public dtGeneralLedgerDV As New DataTable
    Dim varTotalDebitValue, varTotalCreditValue As Double
    Dim varCostTotal, varTotalTotal As Decimal
    Private toolTip As New ToolTip()
    Public Property PrintThe As String
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
        lblStatus.Visible = True
        boolMake = False
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            boolMake = True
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
            varCostTotal = 0.00
            varTotalTotal = 0.00
            btnPrint.Visible = False
            lblStatus.Visible = False

            clearfields()
            ClearDataGridViewRows(dgRecords)
            ClearDataGridViewRows(dgvAttachment)
            subButtonEnable(False, False, False, True, True)
            subdetailsEnable()
            getNewInvoiceNumber()

            cbxDepartment.Text = "Accounting"
            cbxFund.SelectedIndex = 0
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub subdetailsEnable()
        pnlHeader.Enabled = True
        Panel9.Enabled = True
        gbxJev.Enabled = True
    End Sub
    Private Sub subdetailsDisable()
        pnlHeader.Enabled = False
        Panel9.Enabled = False
        gbxJev.Enabled = False
    End Sub
    Private Sub txtEstimate_TextChanged(sender As Object, e As EventArgs) Handles txtEstimate.TextChanged
        If boolMake Then
            ' Remove any non-numeric characters (if any)
            Dim input As String = txtEstimate.Text
            input = String.Concat(input.Where(AddressOf Char.IsDigit))

            ' Handle cases where input length is 2 or more digits
            If input.Length > 2 Then
                ' If input is greater than 2 digits, insert the decimal point correctly
                input = input.Insert(input.Length - 2, ".")
            Else
                ' If input is less than 3 digits, assume it's a decimal fraction
                input = "0." & input.PadLeft(2, "0"c)
            End If

            ' Convert the numeric string to a Double
            Dim value As Double
            If Double.TryParse(input, value) Then
                ' Format the value with commas for thousands separator and 2 decimal places
                input = value.ToString("#,0.00")
            End If

            ' Set the formatted value back to the textbox
            txtEstimate.Text = input
            txtEstimate.SelectionStart = txtEstimate.Text.Length ' Keep the cursor at the end
        End If
    End Sub
    Private Sub txtTotal_TextChanged(sender As Object, e As EventArgs) Handles txtTotal.TextChanged
        If boolMake Then
            ' Remove any non-numeric characters (if any)
            Dim input As String = txtTotal.Text
            input = String.Concat(input.Where(AddressOf Char.IsDigit))

            ' Handle cases where input length is 2 or more digits
            If input.Length > 2 Then
                ' If input is greater than 2 digits, insert the decimal point correctly
                input = input.Insert(input.Length - 2, ".")
            Else
                ' If input is less than 3 digits, assume it's a decimal fraction
                input = "0." & input.PadLeft(2, "0"c)
            End If

            ' Convert the numeric string to a Double
            Dim value As Double
            If Double.TryParse(input, value) Then
                ' Format the value with commas for thousands separator and 2 decimal places
                input = value.ToString("#,0.00")
            End If

            ' Set the formatted value back to the textbox
            txtTotal.Text = input
            txtTotal.SelectionStart = txtTotal.Text.Length ' Keep the cursor at the end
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
    Private Sub btnAddSearchField_Click(sender As Object, e As EventArgs) Handles btnAddSearchField.Click
        If String.IsNullOrEmpty(cbxDepartment.Text) Or
        (String.IsNullOrEmpty(txtQuantity.Text) And String.IsNullOrEmpty(cbxUnit.Text)) Then
            MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim qty As Integer = txtQuantity.Text
        Dim unit As String = cbxUnit.Text
        Dim item As String = dgItem.SelectedRows(0).Cells("Name").Value
        Dim itemID As Integer = dgItem.SelectedRows(0).Cells("ID").Value
        Dim cost As Decimal = Decimal.Parse(txtCost.Text)

        For Each row As DataRow In dtRecords.Rows
            If row("Name").ToString() = item Then
                MessageBox.Show("The account code already exists in the journal entry.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        Next

        dtRecords.Rows.Add(item, qty, unit, itemID, cost)
        varCostTotal += cost
        varTotalTotal += cost * qty

        txtEstimate.Text = varCostTotal
        txtTotal.Text = varTotalTotal
    End Sub

    Private Sub dgItemList_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs)
        'computeSummation()
    End Sub
    Private Sub dgRecordList_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs)
        'computeSummation()
    End Sub
    Private Sub computeSummation()
        Dim credit As Decimal = 0
        Dim debit As Decimal = 0

        Try
            For Each row As DataGridViewRow In dgRecords.Rows

                If Not IsDBNull(row.Cells("Credit").Value) AndAlso row.Cells("Credit").Value IsNot Nothing Then

                    credit += Convert.ToDecimal(row.Cells("Credit").Value)
                End If
                If Not IsDBNull(row.Cells("Debit").Value) AndAlso row.Cells("Debit").Value IsNot Nothing Then

                    debit += Convert.ToDecimal(row.Cells("Debit").Value)
                End If

            Next
            txtTotal.Text = credit.ToString("N2")
            txtEstimate.Text = debit.ToString("N2")

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
    End Sub
    Private Function funGetDepartmentName()
        Dim strSQLdep As String
        Dim dtDep As DataTable

        strSQLdep = "SELECT Name FROM Department WHERE ID = " & userDepartmentID
        dtDep = funExecuteQuery(strSQLdep)

        If dtDep.Rows.Count > 0 Then
            Return dtDep.Rows(0)("Name")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function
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

    Private Function funGetIDnoTransactionBudget(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox, departmentID As String) As String

        Dim strSQLFun As String = "SELECT ID FROM " & strDatabaseTable &
                              " WHERE (" & strDatabaseColumn & " = N'" & funReplace(cbxParam.Text) &
                              "' AND [Department ID] = " & departmentID & ")"

        Dim dtFun As DataTable = funExecuteQuery(strSQLFun)

        ' I-check kung bumalik ng Nothing o walang rows ang DataTable
        If dtFun IsNot Nothing AndAlso dtFun.Rows.Count > 0 Then
            Return dtFun.Rows(0)("ID").ToString()
        End If

        Return "%"
    End Function


    Private Function funGetIDnoTransaction(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As String
        Dim strSQLFun As String
        Dim dtFun As DataTable

        strSQLFun = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & funReplace(cbxParam.Text) & "' )"
        dtFun = funExecuteQuery(strSQLFun)

        If dtFun.Rows.Count > 0 Then
            Return dtFun.Rows(0)("ID")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function




    'If boolDataGridViewCellClick Then
    '    strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam & "')"
    '    dt = funExecuteQuery(strSQL)
    '    Return dt.Rows(0)("ID")
    'End If
    'Return dt.Rows(0)("ID")
    Private Sub NumericTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQuantity.KeyPress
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


    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        Dim depIDSave = funGetIDnoTransaction("Name", "Department", cbxDepartment)
        Dim varCOA = funGetIDnoTransactionBudget("Name", "Budget", cbxFund, funGetIDnoTransaction("Name", "Department", cbxDepartment))
        If dgRecords.RowCount < 1 Then
            MessageBox.Show("Add more items on Records.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Dim transaction As SqlTransaction = Nothing
        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then


                connectionSQL.Open()
                transaction = connectionSQL.BeginTransaction()

                lblStatus.Visible = True

                Dim refID As String = ""
                'add command below
                If boolAdd Then
                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")

                    Dim journalEntryHeaderInsert As String = "Insert Into [Transaction Table] ([Link ID], Status, [AP AR], [Document Type ID], [Requested By], [Invoice Date], " &
                        "[Invoice Number], [SAI No.], [SAI Date], [Obligation Request Number], [ALOBS Date], [Contra Account ID], Total, [Amount Received], [Responsibility Center], [Office Unit Project], Remarks, Active, [Created By], [Created Date], [Approval Progress], [Approval Version]) " &
                        "Values (@LinkID, @Status, @APAR, @DocType, @RequestedBy, @InvoiceDate, @InvoiceNumber, @SAIno, @SAIdate, @ALOBSno, @ALOBSdate, @Charge, @MainTotal, @OtherTotal, @Office, @Section, @Purpose, 1, @CreatedBy, GETDATE(), 0, @ApprovalVersion)"

                    'MessageBox.Show(refID)
                    'MessageBox.Show(userEmployeeID)
                    'MessageBox.Show(dtpPRNo.Value)
                    'MessageBox.Show(txtPRNo.Text)
                    'MessageBox.Show(dtpSAINo.Value)
                    'MessageBox.Show(txtSAINo.Text)
                    'MessageBox.Show(dtpALOBSNo.Value)
                    'MessageBox.Show(txtALOBSNo.Text)
                    'MessageBox.Show(Decimal.Parse(txtEstimate.Text))
                    'MessageBox.Show(depIDSave)
                    'MessageBox.Show(txtSection.Text)
                    'MessageBox.Show(strUser)
                    'MessageBox.Show(getLatestApprovalVersion(transaction))


                    Dim journalEntryHeaderParameters As SqlParameter() = {
                    New SqlParameter("@LinkID", refID),
                    New SqlParameter("@Status", "Requested"),
                    New SqlParameter("@APAR", "Purchase Request"),
                    New SqlParameter("@DocType", 28),
                    New SqlParameter("@RequestedBy", userEmployeeID),
                    New SqlParameter("@InvoiceDate", dtpPRNo.Value),
                    New SqlParameter("@InvoiceNumber", ""),
                    New SqlParameter("@SAIdate", dtpSAINo.Value),
                    New SqlParameter("@SAIno", txtSAINo.Text),
                    New SqlParameter("@ALOBSdate", dtpALOBSNo.Value),
                    New SqlParameter("@ALOBSno", txtALOBSNo.Text),
                    New SqlParameter("@Charge", varCOA),
                    New SqlParameter("@MainTotal", Decimal.Parse(txtEstimate.Text)),
                    New SqlParameter("@OtherTotal", Decimal.Parse(txtTotal.Text)),
                    New SqlParameter("@Office", depIDSave),
                    New SqlParameter("@Section", txtSection.Text),
                    New SqlParameter("@Purpose", txtPurpose.Text),
                    New SqlParameter("@CreatedBy", strUser),
                    New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction))
                    }
                    transactionLog.AppendLine("Insert " & "Transaction Table")
                    For Each param As SqlParameter In journalEntryHeaderParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(journalEntryHeaderInsert, journalEntryHeaderParameters, transaction) Then
                        Throw New Exception("Saving Failed check details then try again")
                    End If



                    'Else for BoolAdd: Update area
                Else
                    refID = varLink
                    Dim journalEntryHeaderUpdate As String = "Update [Transaction Table] Set " &
                        "Status = @Status, " &
                        "[Requested By] = @RequestedBy, " &
                        "[Invoice Date] = @InvoiceDate, " &
                        "[Approval Progress] = 0, " &
                        "[Approval Version] = @ApprovalVersion, " &
                        "[Modify By] = @CreatedBy, " &
                        "[Modify Date] = GETDATE() " &
                        "Where ID = @ID "

                    Dim journalEntryParametersUpdate As SqlParameter() = {
                     New SqlParameter("@Status", "Requested"),
                     New SqlParameter("@RequestedBy", userEmployeeID),
                     New SqlParameter("@InvoiceDate", dtpPRNo.Value),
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

                Dim deleteJournalEntryItemCommand = "Delete From [Purchase Items] Where [Link ID] = @LinkID "
                Dim deleteJournalEntryItemParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}
                funExecuteNoneQueryTransaction(deleteJournalEntryItemCommand, deleteJournalEntryItemParameters, transaction)

                For Each row As DataGridViewRow In dgRecords.Rows
                    If Not row.IsNewRow Then
                        'Dim responsibility As String = row.Cells("Responsibility Center").Value.ToString()
                        'Dim FundName As String = row.Cells("Fund Name").Value.ToString()
                        'Dim ledgerItem As String = row.Cells("Ledger Item").Value.ToString()
                        'Dim accountName As String = row.Cells("Account Name").Value.ToString()
                        'Dim accountCode As String = row.Cells("Account Code").Value.ToString()
                        'Dim pr As String = row.Cells("PR").Value.ToString()
                        'Dim Debit As Decimal = row.Cells("Debit").Value.ToString()
                        'Dim Credit As Decimal = row.Cells("Credit").Value.ToString()
                        'Dim docName As String = row.Cells("Document Type Name").Value.ToString()
                        'Dim journalEntryItemInsertCommand As String = "Insert Into [Journal Entry Voucher] ([Link ID], [Responsibility Center], " &
                        '    "[Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name], PR ) " &
                        '"Values (@LinkID, @ResponsiblityCenter, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocTypeName, @PR) "
                        'Dim journalEntryItemParameters As SqlParameter() = {
                        '    New SqlParameter("@LinkID", refID),
                        '    New SqlParameter("@ResponsiblityCenter", responsibility),
                        '    New SqlParameter("@FundName", FundName),
                        '    New SqlParameter("@LedgerItem", ledgerItem),
                        '    New SqlParameter("@AccountName", accountName),
                        '    New SqlParameter("@AccountCode", accountCode),
                        '    New SqlParameter("@Debit", Debit),
                        '    New SqlParameter("@Credit", Credit),
                        '    New SqlParameter("@CreatedBy", strUser),
                        '    New SqlParameter("@DocTypeName", docName),
                        '    New SqlParameter("@PR", pr)
                        '}

                        Dim qty As Integer = row.Cells("Quantity").Value.ToString
                        Dim unit As String = row.Cells("Unit").Value.ToString
                        Dim itemID As Integer = row.Cells("Item ID").Value.ToString
                        Dim item As String = row.Cells("Name").Value.ToString
                        Dim cost As Decimal = row.Cells("Cost").Value

                        Dim journalEntryItemInsertCommand As String = "INSERT INTO [Purchase Items] ([Link ID], Quantity, Unit, [Item ID], Cost) VALUES (@LinkID, @Quantity, @Unit, @ItemID, @Cost)"
                        Dim journalEntryItemParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", refID),
                            New SqlParameter("@Quantity", qty),
                            New SqlParameter("@Unit", unit),
                            New SqlParameter("@ItemID", itemID),
                            New SqlParameter("@Cost", cost)
                        }

                        transactionLog.AppendLine("Insert into " & "Purchase Items")
                        For Each param As SqlParameter In journalEntryItemParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(journalEntryItemInsertCommand, journalEntryItemParameters, transaction) Then
                            Throw New Exception("Failed to insert into [Purchase Items] table.")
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
                funAuditTrailPlus("Purchase Request", "sorted in script", transactionLog.ToString(), "")
                subFormLoad()
                MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            ' Rollback the transaction in case of error
            If transaction IsNot Nothing Then
                transaction.Rollback()
            End If
            MessageBox.Show("An error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            MessageBox.Show("Error located at: " & ex.StackTrace)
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
            Dim isDepGSO As Boolean = IIf(userDepartmentID = 20, True, False)

            varTransactionApprovalVersion = dgList.Item("Approval Version", dgList.CurrentRow.Index).Value.ToString()
            varLink = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()
            varLinkID = varLink
            approvalOrder = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString()
            approvalProgress = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString() + 1
            varStatus = dgList.Item("Status", dgList.CurrentRow.Index).Value.ToString()
            varDate = dgList.Item("PR Date", dgList.CurrentRow.Index).Value.ToString()
            varCharge = dgList.Item("Charge Account", dgList.CurrentRow.Index).Value.ToString()
            varInvoiceNumber = dgList.Item("PR No.", dgList.CurrentRow.Index).Value.ToString()
            varSAIno = dgList.Item("SAI No.", dgList.CurrentRow.Index).Value.ToString()
            varSAIdate = dgList.Item("SAI Date", dgList.CurrentRow.Index).Value.ToString()
            varALOBSno = dgList.Item("ALOBS No.", dgList.CurrentRow.Index).Value.ToString()
            varALOBSdate = dgList.Item("ALOBS Date", dgList.CurrentRow.Index).Value.ToString()
            varSection = dgList.Item("Section", dgList.CurrentRow.Index).Value.ToString()
            varPurpose = dgList.Item("Purpose", dgList.CurrentRow.Index).Value.ToString()
            varDepartment = dgList.Item("Department", dgList.CurrentRow.Index).Value.ToString()

            'dtpInvoiceDate.Value = varDate
            txtPRNo.Text = varInvoiceNumber
            dtpPRNo.Value = varDate
            txtSAINo.Text = varSAIno
            dtpPRNo.Value = varSAIdate
            txtALOBSNo.Text = varALOBSno
            dtpALOBSNo.Value = varALOBSdate
            cbxFund.Text = varCharge
            txtSection.Text = varSection
            txtPurpose.Text = varPurpose
            cbxDepartment.Text = varDepartment
            'cbxType.Text = varTypeJEV

            btnPrint.Visible = True
            subDataJournalViewLoad()
            dgAttachmentListPopulate()
            If varStatus = "Posted" Then
                HideApprovalButtons()
                btnPrint.Text = "Print"
                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)

                ' Allow PR number assignment only when status is Posted
                If txtPRNo.Text = "" And isDepGSO Then
                    btnApprove.Text = "Assign PR Number"
                    btnApprove.Visible = True
                End If

            ElseIf varStatus = "Rejected" Then

                btnEdit.Enabled = True
                btnPrint.Text = "Preview"
                funGetReason(varStatus, lblStatus)
            Else

                btnEdit.Enabled = False
                btnPrint.Text = "Preview"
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

                ' Only show Post button when not Posted yet
                If btnApprove.Text = "Post" Then
                    btnApprove.Text = "Post"
                End If

            End If
            'loadGeneralLedger()
        End If
    End Sub
    Private Sub btnRemoveSearchField_Click(sender As Object, e As EventArgs) Handles btnRemoveSearchField.Click
        For Each i In dgRecords.SelectedCells
            If i.selected Then
                varCostTotal -= dgRecords.SelectedRows(0).Cells("Cost").Value
                varTotalTotal -= dgRecords.SelectedRows(0).Cells("Cost").Value * dgRecords.SelectedRows(0).Cells("Quantity").Value

                'MessageBox.Show(varCostTotal & " & " & varTotalTotal)
                'MessageBox.Show("Test")
                'MessageBox.Show(dgRecords.SelectedRows(0).Cells("Cost").Value.ToString() & " ^^^ " & dgRecords.SelectedRows(0).Cells("Quantity").Value.ToString())

                dgRecords.Rows.RemoveAt(i.rowindex)

                txtEstimate.Text = varCostTotal
                txtTotal.Text = varTotalTotal

            End If
        Next
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TryCast(dgItem.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtBudgetSearch.Text & "%'")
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

    Private Sub cbxUnit_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxUnit.SelectedIndexChanged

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

    Private Sub subComboBoxLoadBudget(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox, departmentID As String)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable &
             " WHERE Active = 1 AND [Department ID] = '" & departmentID & "'"

        dt = funExecuteQuery(strSQL)
        cbxParam.Items.Clear()

        If dt.Rows.Count > 0 Then
            For i As Integer = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn).ToString())
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub

    Private Sub cbxDepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxDepartment.SelectedIndexChanged
        subComboBoxLoadBudget("Name", "Budget", cbxFund, funGetIDnoTransaction("Name", "Department", cbxDepartment))
    End Sub

    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1   "

        dt = funExecuteQuery(strSQL)
        cbxParam.Items.Clear()

        'If cbxParam Is cbxResponsibilityCenter Then
        '    cbxResponsibilityCenter.Items.Add("No Responsibility Center")
        'End If

        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub

    Private Sub txtSAINo_TextChanged(sender As Object, e As EventArgs) Handles txtSAINo.TextChanged
        If txtSAINo.Text = "" Then
            dtpSAINo.Enabled = False
        Else
            dtpSAINo.Enabled = True
        End If
    End Sub

    Private Sub txtALOBSNo_TextChanged(sender As Object, e As EventArgs) Handles txtALOBSNo.TextChanged
        If txtALOBSNo.Text = "" Then
            dtpALOBSNo.Enabled = False
        Else
            dtpALOBSNo.Enabled = True
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtCost.TextChanged
        ' Remove any non-numeric characters (if any) 
        Dim input As String = txtCost.Text
        input = String.Concat(input.Where(AddressOf Char.IsDigit))

        ' Handle cases where input length is 2 or more digits
        If input.Length > 2 Then
            ' If input is greater than 2 digits, insert the decimal point correctly
            input = input.Insert(input.Length - 2, ".")
        Else
            ' If input is less than 3 digits, assume it's a decimal fraction
            input = "0." & input.PadLeft(2, "0"c)
        End If

        ' Convert the numeric string to a Double 
        Dim value As Double
        If Double.TryParse(input, value) Then
            ' Format the value with commas for thousands separator and 2 decimal places
            input = value.ToString("#,0.00")
        End If

        ' Set the formatted value back to the textbox
        txtCost.Text = input
        txtCost.SelectionStart = txtCost.Text.Length ' Keep the cursor at the end
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        subTriggerButtonPrint(dgList)
    End Sub

    Private Sub subFormLoad()
        Try
            txtSearch.Text = ""
            ClearDataGridViewRows(dialogList.dgPublicList)

            generalLedgerDataGridView()
            subDataGridViewLoad()
            dgAttachmentListPopulate()
            subDataJournalViewLoad()
            subChartOfAccountsLoad()
            subComboBoxLoad("Name", "Department", cbxDepartment)
            subDataGridViewCellClick()


            boolAdd = True
            btnAttachment.Visible = False
            btnRemoveFile.Visible = False
            btnApprove.Visible = False
            btnReject.Visible = False
            btnEdit.Enabled = False
            gbxJev.Enabled = True
            boolMake = True

        Catch ex As Exception
            MessageBox.Show("Error in subFormLoad: " & ex.Message, "Error")
        End Try
    End Sub
    Private Sub frmJournalEntryVouchers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon


        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting

        SetPanelBackgroundImages()

        subComboBoxLoad("Name", "[Item Unit]", cbxUnit)
        subComboBoxLoad("Name", "[Chart of Accounts]", cbxFund)

        Top = 0
        Left = 0
        subFormLoad()
        dgList.ForeColor = Color.Black
        dgRecords.ForeColor = Color.Black
        dgItem.ForeColor = Color.Black
        dgvAttachment.ForeColor = Color.Black
    End Sub

    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Total", "Estimated Total"}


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

        If ToolStrip2 IsNot Nothing Then
            ToolStrip2.BackgroundImage = resourcesManager.activeBackground
            ToolStrip2.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Label20 IsNot Nothing Then
            Label20.Image = resourcesManager.activeBackground
            Label20.BackgroundImageLayout = ImageLayout.Stretch
        End If


        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If gbList IsNot Nothing Then
            gbList.BackgroundImage = resourcesManager.activeBackground
            gbList.BackgroundImageLayout = ImageLayout.Stretch
        End If


        If GroupBox1 IsNot Nothing Then
            GroupBox1.BackgroundImage = resourcesManager.activeBackground
            GroupBox1.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel6 IsNot Nothing Then
            Panel6.BackgroundImage = resourcesManager.activeBackground
            Panel6.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Private Sub dgList_CurrentCellChangedtoDV(sender As Object, e As DataGridViewCellEventArgs) Handles dgItem.CellClick
        If Not dgItem.CurrentCell Is Nothing Then
            txtItemName.Text = dgItem.Item("Name", dgItem.CurrentRow.Index).Value.ToString()
        End If
    End Sub

    Private Sub subDataJournalViewLoad()

        Dim strJEV As String = "SELECT itm.Name
                                    ,pri.Quantity
                                    ,pri.Unit
                                    ,itm.ID AS [Item ID]
                                    ,pri.Cost
                                FROM [Purchase Items] AS pri
                                INNER JOIN Item AS itm ON itm.ID = pri.[Item ID]
                                WHERE [Link ID] = @LinkID"

        Dim parameters() As SqlParameter = {
        New SqlParameter("@LinkID", If(String.IsNullOrEmpty(varLink), "1", varLink))
    }

        dtRecords = funExecuteQueryImage(strJEV, parameters)
        dgRecords.DataSource = dtRecords

        With dgRecords


            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White


            .Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Item ID").Visible = False
        End With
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
            .Columns("AP AR").Visible = False
            .Columns("Approval Progress").Visible = False

            .Columns("Approval Version").Visible = False

        End With

    End Sub
    Private Sub subDataGridViewLoad()
        Dim parameters() As SqlParameter
        strSQL = "SELECT a.[Link ID], f.Name AS [Charge Account], a.Status, a.[AP AR], CONCAT(e.[First Name], ' ', e.[Middle Name], ' ', e.[Last Name]) As [Requested By], g.Name AS Department, a.Remarks AS Purpose, a.[Office Unit Project] AS Section, a.[Invoice Number] AS [PR No.], a.[Invoice Date] AS [PR Date], [SAI No.], [SAI Date], [Obligation Request Number] AS [ALOBS No.], [ALOBS Date], Total, [Amount Received] AS [Estimated Total], a.[Approval Progress], a.[Approval Version] " &
        "From [Transaction Table] As a " &
        "INNER JOIN Employee AS e ON e.ID = a.[Requested By] " &
        "INNER JOIN [Budget] AS f ON f.ID = a.[Contra Account ID] " &
        "LEFT JOIN Department AS g ON g.ID = a.[Responsibility Center] " &
        "Where a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%' " &
        "Order By a.[Created Date] DESC"
        parameters = {
                New SqlParameter("@condition", "Purchase Request")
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
    End Sub
    Private Sub subChartOfAccountsLoad()
        Dim strChart As String = "SELECT Name,ID
                                  FROM Item
                                 "
        Dim dtChart As DataTable = funExecuteQuery(strChart)

        dgItem.DataSource = dtChart

        With dgItem


            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White


            .Columns("Name").Width = 750
            .Columns("ID").Visible = False

            .Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End With

    End Sub

    'Private Sub dgList_CurrentCellChangedtoDV(sender As Object, e As EventArgs) Handles dgItem.CellContentDoubleClick
    '    If Not dgItem.CurrentCell Is Nothing Then
    '        txtAccountCode.Text = dgItem.Item("Account Code", dgItem.CurrentRow.Index).Value.ToString()
    '        txtExplanation.Text = dgItem.Item("Name", dgItem.CurrentRow.Index).Value.ToString()
    '    End If
    'End Sub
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
        cbxDepartment.Text = ""
        txtSection.Text = ""
        txtPRNo.Text = ""
        txtSAINo.Text = ""
        txtALOBSNo.Text = ""
        dtpPRNo.Value = DateTime.Now
        dtpSAINo.Value = DateTime.Now
        dtpALOBSNo.Value = DateTime.Now
        lblInvoiceNumber.Text = ""
    End Sub

    Private Sub getNewInvoiceNumber()
        'Disable for Leganes
        txtPRNo.Text = ""


        strSQL = "SELECT * FROM [Document Type] WHERE ID = 28"
        dt = funExecuteQuery(strSQL)

        doccurrentNumber = dt.Rows(0)("Current Number") + 1
    End Sub

    Private Function funNumberofApproverperSequence(linkid As String) As Integer
        'Try
        '    ' Debug values
        '    Console.WriteLine($"funNumberofApproverperSequence - linkid: '{linkid}'")
        '    Console.WriteLine($"funNumberofApproverperSequence - varTransactionApprovalVersion: '{varTransactionApprovalVersion}'")

        ' Check for null/empty values
        If String.IsNullOrEmpty(linkid) Then
                Console.WriteLine("ERROR: linkid is null or empty")
                Return 0
            End If

            If varTransactionApprovalVersion Is Nothing OrElse varTransactionApprovalVersion = 0 Then
                Console.WriteLine("ERROR: varTransactionApprovalVersion is null or 0")
                Return 0
            End If

            Dim query As String = "SELECT [ID] FROM [dbo].[Approvers] WHERE [Link ID] = @LinkID AND [Approval Version] = @ApprovalVersion"

            Dim parameters As SqlParameter() = {
            New SqlParameter("@LinkID", SqlDbType.NVarChar) With {.Value = linkid},
            New SqlParameter("@ApprovalVersion", SqlDbType.Int) With {.Value = varTransactionApprovalVersion}
        }

            Dim dt As DataTable = funExecuteQueryImage(query, parameters)
            Return dt.Rows.Count
        'Catch ex As Exception
        '    Console.WriteLine($"Error in funNumberofApproverperSequence: {ex.Message}")
        '    MessageBox.Show($"Error in funNumberofApproverperSequence: {ex.Message}", "Debug Error")
        '    Return 0
        'End Try
    End Function
    Private Function funNumberofSequence() As Integer
        Try
            Dim query As String = "SELECT a.ID FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Purchase Request%' AND a.[Version] = @ApprovalVersion"

            Dim parameters As SqlParameter() = {
            New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
        }

            Dim dt As DataTable = funExecuteQueryImage(query, parameters)
            Return dt.Rows.Count
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Private Function funNumberofApprovedperSequence(linkid As String, sequenceOrder As Integer, invoiceLink As String) As Integer
        sequenceOrder -= 1
        'Try
        '    ' Debug values
        '    Console.WriteLine($"funNumberofApprovedperSequence - linkid: '{linkid}'")
        '    Console.WriteLine($"funNumberofApprovedperSequence - sequenceOrder: '{sequenceOrder}'")
        '    Console.WriteLine($"funNumberofApprovedperSequence - invoiceLink: '{invoiceLink}'")
        '    Console.WriteLine($"funNumberofApprovedperSequence - varTransactionApprovalVersion: '{varTransactionApprovalVersion}'")

        ' Check for null/empty values
        If String.IsNullOrEmpty(linkid) Then
                Console.WriteLine("ERROR: linkid is null or empty")
                Return 0
            End If

            If String.IsNullOrEmpty(invoiceLink) Then
                Console.WriteLine("ERROR: invoiceLink is null or empty")
                Return 0
            End If

            Dim query As String = "SELECT ID FROM [Approval Audit] WHERE [Link ID] = @LinkID AND [Sequence Order] = @SequenceOrder AND [Invoice Link] = @InvoiceLink AND [Approval Version] = @ApprovalVersion"

            Dim parameters As SqlParameter() = {
            New SqlParameter("@LinkID", SqlDbType.NVarChar) With {.Value = linkid},
            New SqlParameter("@SequenceOrder", SqlDbType.Int) With {.Value = sequenceOrder},
            New SqlParameter("@InvoiceLink", SqlDbType.NVarChar) With {.Value = invoiceLink},
            New SqlParameter("@ApprovalVersion", SqlDbType.Int) With {.Value = varTransactionApprovalVersion}
        }

            Dim dt As DataTable = funExecuteQueryImage(query, parameters)
            Return dt.Rows.Count
        'Catch ex As Exception
        '    Console.WriteLine($"Error in funNumberofApprovedperSequence: {ex.Message}")
        '    MessageBox.Show($"Error in funNumberofApprovedperSequence: {ex.Message}", "Debug Error")
        '    Return 0
        'End Try
    End Function
    Private Function funListedAsApproved(linkid As String) As Boolean
        Dim query As String = "SELECT COUNT(*) AS SequenceCount FROM [Approval Audit] WHERE [Link ID] = @LinkID AND [Position or Employee ID] = @EmployeeID AND [Invoice Link] = @InvoiceLink AND [Approval Version] = @ApprovalVersion"

        Dim parameters As SqlParameter() = {
        New SqlParameter("@LinkID", linkid),
        New SqlParameter("@EmployeeID", userEmployeeID),
        New SqlParameter("@InvoiceLink", varLinkID),
        New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
    }

        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

        If dt.Rows.Count > 0 AndAlso Convert.ToInt32(dt.Rows(0)("SequenceCount")) > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Function funListedAsApprover(linkid As String) As Boolean
        Dim query As String = "SELECT [Position or Employee],[Position or Employee ID],[Amount From],[Amount To] FROM [dbo].[Approvers] WHERE [Link ID] = @LinkID AND [Approval Version] = @ApprovalVersion"

        Dim parameters As SqlParameter() = {
        New SqlParameter("@LinkID", linkid),
        New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
    }

        Dim dtapproverlist As DataTable = funExecuteQueryImage(query, parameters)
        Dim condition As Integer = 0

        For Each row As DataRow In dtapproverlist.Rows
            Dim positionEmployee As String = row("Position Or Employee").ToString()
            Dim positionEmployeeID As Integer = Convert.ToInt32(row("Position or Employee ID"))
            Dim amountFrom As Decimal = Convert.ToDecimal(row("Amount From"))
            Dim amountTo As Decimal = Convert.ToDecimal(row("Amount To"))

            If (positionEmployee = "Position" AndAlso positionEmployeeID = userPositionID) OrElse (positionEmployee = "Employee" AndAlso positionEmployeeID = userEmployeeID) Then
                If amountFrom <= varTotal AndAlso varTotal <= amountTo Then
                    condition += 1
                End If
            End If
        Next

        Return condition > 0
    End Function
    Private Function getLatestApprovalVersion(transaction As SqlTransaction)
        Dim query As String = "Select MAX(a.[Version]) As [Latest Version] From [Approval Matrix] As a " &
                              "Inner Join [Document Type] As b On a.[Document Type ID] = b.ID " &
                              "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Purchase Request%'"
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
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Purchase Request%' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion"

        Dim parameters() As SqlParameter = {
            New SqlParameter("@condition", SqlDbType.NVarChar) With {.Value = normalizedApprovalText},
            New SqlParameter("@ApprovalVersion", SqlDbType.Int) With {.Value = varTransactionApprovalVersion}
        }

        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

        If dt.Rows.Count = 0 Then
            Console.WriteLine("No approval matrix found")
            Exit Sub
        End If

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
                        btnApprove.Text = "Post"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    ElseIf funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then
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

                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then

                            If Not funListedAsApproved(varApprovalLink) Then


                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then

                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then


                            If Not funListedAsApproved(varApprovalLink) Then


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

                        btnApprove.Text = "Post"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    ElseIf approvalRequired > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then

                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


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

                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then

                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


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

        'Try
        If dgList.CurrentCell Is Nothing Then
                MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Get the ID and validate
            Dim selectedID As String = dgList.Item(0, dgList.CurrentRow.Index).Value.ToString()
            Console.WriteLine($"Selected ID as String: '{selectedID}'")

            If MessageBox.Show("Are you sure you want to reject this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                reasonForRejection = InputBox("Please provide a reason for rejection:", "Rejection Reason")

                If String.IsNullOrEmpty(reasonForRejection.Trim()) Then
                    MessageBox.Show("Rejection reason is required.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                If connectionSQL.State = ConnectionState.Open Then
                    connectionSQL.Close()
                End If

                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

                Try
                    ' Step 1: Check if record exists using parameterized query
                    Dim checkQuery As String = "SELECT COUNT(*), [Status], [Approval Progress] FROM [Transaction Table] WHERE [Link ID] = @SelectedID GROUP BY [Status], [Approval Progress]"
                    Console.WriteLine($"Check Query: {checkQuery}")

                    Dim checkParameters As SqlParameter() = {
                    New SqlParameter("@SelectedID", SqlDbType.NVarChar) With {.Value = selectedID}
                }

                    Using checkCmd As New SqlCommand(checkQuery, connectionSQL, transaction)
                        checkCmd.Parameters.AddRange(checkParameters)
                        Using reader As SqlDataReader = checkCmd.ExecuteReader()
                            If reader.Read() Then
                                'Console.WriteLine($"Record Found - Count: {reader(0)}, Status: '{reader(1)}', Progress: '{reader(2)}'")
                                'MessageBox.Show($"Record Found - Status: '{reader(1)}', Progress: '{reader(2)}'", "Record Info")
                            Else
                                'Console.WriteLine("No record found")
                                'MessageBox.Show("No record found with this ID", "Error")
                                reader.Close()
                                transaction.Rollback()
                                connectionSQL.Close()
                                Return
                            End If
                        End Using
                    End Using

                    ' Step 2: Update using parameterized query
                    Dim updateQuery As String = "UPDATE [Transaction Table] SET [Status] = @Status, [Approval Progress] = @ApprovalProgress WHERE [Link ID] = @SelectedID"
                    Console.WriteLine($"Update Query: {updateQuery}")

                    Dim updateParameters As SqlParameter() = {
                    New SqlParameter("@Status", SqlDbType.NVarChar) With {.Value = "Rejected"},
                    New SqlParameter("@ApprovalProgress", SqlDbType.Int) With {.Value = 0},
                    New SqlParameter("@SelectedID", SqlDbType.NVarChar) With {.Value = selectedID}
                }

                    Using updateCmd As New SqlCommand(updateQuery, connectionSQL, transaction)
                        updateCmd.Parameters.AddRange(updateParameters)
                        Dim rowsAffected As Integer = updateCmd.ExecuteNonQuery()
                    'Console.WriteLine($"Rows affected: {rowsAffected}")
                    'MessageBox.Show($"Update result - Rows affected: {rowsAffected}", "Update Info")

                    If rowsAffected = 0 Then
                            Throw New Exception("No rows were updated")
                        End If
                    End Using

                    transactionLog.AppendLine($"UPDATE Transaction Table SUCCESS - ID: {selectedID}")

                    ' Step 3: Insert rejection audit record
                    Dim rejectionAuditQuery As String = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Position or Employee], [Position or Employee ID], " &
                                                   "[Sequence Order], [Approval Order], [Approval Date], [Rejection Date], [Remarks], [Created By], [Created Date], [Approval Version]) " &
                                                   "VALUES (@LinkID, @InvoiceLink, @PositionEmployee, @PositionEmployeeID, @SequenceOrder, @ApprovalOrder, NULL, GETDATE(), @Remarks, @CreatedBy, GETDATE(), @ApprovalVersion)"

                    Dim rejectionAuditParameters As SqlParameter() = {
                    New SqlParameter("@LinkID", SqlDbType.NVarChar) With {.Value = If(String.IsNullOrEmpty(varApprovalLink), "", varApprovalLink)},
                    New SqlParameter("@InvoiceLink", SqlDbType.NVarChar) With {.Value = selectedID},
                    New SqlParameter("@PositionEmployee", SqlDbType.NVarChar) With {.Value = "Employee"},
                    New SqlParameter("@PositionEmployeeID", SqlDbType.Int) With {.Value = userEmployeeID},
                    New SqlParameter("@SequenceOrder", SqlDbType.Int) With {.Value = approvalProgress},
                    New SqlParameter("@ApprovalOrder", SqlDbType.Int) With {.Value = 0},
                    New SqlParameter("@Remarks", SqlDbType.NVarChar) With {.Value = reasonForRejection},
                    New SqlParameter("@CreatedBy", SqlDbType.NVarChar) With {.Value = If(String.IsNullOrEmpty(strUser), "", strUser)},
                    New SqlParameter("@ApprovalVersion", SqlDbType.Int) With {.Value = varTransactionApprovalVersion}
                }

                    Using rejectionCmd As New SqlCommand(rejectionAuditQuery, connectionSQL, transaction)
                        rejectionCmd.Parameters.AddRange(rejectionAuditParameters)
                        rejectionCmd.ExecuteNonQuery()
                    End Using

                    transactionLog.AppendLine($"INSERT Rejection Audit SUCCESS - ID: {selectedID}")

                    transaction.Commit()

                Catch ex As Exception
                    transaction.Rollback()
                    'Console.WriteLine($"Database Exception: {ex.Message}")
                    'Console.WriteLine($"Stack Trace: {ex.StackTrace}")
                    'MessageBox.Show($"Database Error Details: {ex.Message}{vbCrLf}{vbCrLf}Stack Trace:{vbCrLf}{ex.StackTrace}", "Detailed Error")
                    Return

                Finally
                    If transaction IsNot Nothing Then
                        transaction.Dispose()
                    End If
                    If connectionSQL.State = ConnectionState.Open Then
                        connectionSQL.Close()
                    End If
                End Try

                ' Only execute these after connection is completely closed and transaction is successful
                MessageBox.Show("Transaction rejected successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Add audit trail after connection is closed
                Try
                    funAuditTrailPlus("Purchase Request", "Rejection", transactionLog.ToString(), reasonForRejection)
                Catch auditEx As Exception
                    Console.WriteLine($"Audit Trail Error: {auditEx.Message}")
                End Try

                ' Reload form after everything is complete
                Try
                    subFormLoad()
                Catch loadEx As Exception
                    Console.WriteLine($"Form Load Error: {loadEx.Message}")
                End Try
            End If

        'Catch ex As Exception
        '    Console.WriteLine($"Outer Exception: {ex.Message}")
        '    MessageBox.Show($"Outer Error: {ex.Message}{vbCrLf}{vbCrLf}Stack Trace:{vbCrLf}{ex.StackTrace}", "System Message")

        '    If connectionSQL.State = ConnectionState.Open Then
        '        connectionSQL.Close()
        '    End If
        'End Try
    End Sub
    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        numberofApproverperSequence = (funNumberofApproverperSequence(varApprovalLink) - 1) - funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID)
        Dim isDepGSO As Boolean = IIf(userDepartmentID = 20, True, False)
        Dim isGsoUpdates As String = "False"

        Dim transactionLog As New StringBuilder()
        If dgList.CurrentCell Is Nothing Then
            MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        getNewInvoiceNumber()

        If MessageBox.Show("Are you sure you want to Approve this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            connectionSQL.Open()
            Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()
            Dim postingDate As DateTime = DateTime.Now

            Try
                Dim apArUpdateCommand As String = ""
                Dim approvalAuditCommand As String = ""
                Dim inputPRValue As String = ""

                If btnApprove.Text = "Post" Then
                    Dim inputForms As New frmPostingPeriod()
                    If inputForms.ShowDialog() = DialogResult.OK Then
                        postingDate = inputForms.PostingDateValue
                        apArUpdateCommand = "UPDATE [Transaction Table] SET [Posting Date] = @postingDate, " &
                                     "[Approval Progress] = @ApprovalProgress, Status = 'Posted' " &
                                     "WHERE [Link ID] = @ID"
                    Else
                        transaction.Rollback()
                        connectionSQL.Close()
                        Exit Sub
                    End If

                    Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @Name "
                    Dim docuCurrentNumberParameters As SqlParameter() = {
                     New SqlParameter("@Name", 28),
                     New SqlParameter("@currentnumber", doccurrentNumber)
                 }
                    If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                        Throw New Exception("Failed")
                    End If

                ElseIf btnApprove.Text = "Assign PR Number" Then
                    ' Check if status is Posted before allowing PR number assignment
                    Dim currentStatus As String = ""
                    Dim statusCheckCommand As String = "SELECT Status FROM [Transaction Table] WHERE [Link ID] = @ID"
                    Dim statusCheckParameters As SqlParameter() = {
                     New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
                 }

                    Using statusCommand As New SqlCommand(statusCheckCommand, connectionSQL, transaction)
                        statusCommand.Parameters.AddRange(statusCheckParameters)
                        Dim result = statusCommand.ExecuteScalar()
                        If result IsNot Nothing Then
                            currentStatus = result.ToString()
                        End If
                    End Using

                    If currentStatus <> "Posted" Then
                        MessageBox.Show("Transaction must be Posted first before assigning PR Number.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        transaction.Rollback()
                        connectionSQL.Close()
                        Return
                    End If

                    If isDepGSO Then
                        Dim inputForm As New frmPPACodeInput()
                        inputForm.PPAHeader = "Input Purchase Request Invoice Number"
                        inputForm.PPALabel = "PR Nummber : "
                        inputForm.PPAButton = "Done"
                        If inputForm.ShowDialog() = DialogResult.OK Then
                            inputPRValue = inputForm.PPAValue
                            apArUpdateCommand = "UPDATE [Transaction Table] SET [Invoice Number] = @InvoiceNumber WHERE [Link ID] = @ID"
                            isGsoUpdates = "True"
                        Else
                            transaction.Rollback()
                            connectionSQL.Close()
                            Exit Sub
                        End If
                    Else
                        MessageBox.Show("Only GSO can assign PR Number.", "Oops!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        transaction.Rollback()
                        connectionSQL.Close()
                        Return
                    End If

                ElseIf btnApprove.Text = "Approve" Then
                    If numberofApproverperSequence = 0 Then
                        ' Add logic here if needed
                    Else
                        ' Add logic here if needed
                    End If

                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                 "[Approval Progress] = @ApprovalProgress " &
                                 "WHERE [Link ID] = @ID"
                End If

                ' Set parameters based on update type
                Dim apArUpdateParameters As SqlParameter()
                If isGsoUpdates = "True" Then
                    apArUpdateParameters = {
                     New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                     New SqlParameter("@InvoiceNumber", inputPRValue)
                 }
                Else
                    apArUpdateParameters = {
                     New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                     New SqlParameter("@ApprovalProgress", approvalProgress),
                     New SqlParameter("@postingDate", postingDate)
                 }
                End If

                ' Log transaction details
                transactionLog.AppendLine("UPDATE [Transaction Table]: " & apArUpdateCommand)
                For Each param As SqlParameter In apArUpdateParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next



                ' Execute the main update
                If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                    Throw New Exception("Failed to update [Transaction Table] table.")
                End If

                ' Insert approval audit record (skip for GSO updates)
                If isGsoUpdates = "False" Then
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

                    transactionLog.AppendLine("INSERT INTO [Approval Audit]: " & approvalAuditCommand)
                    For Each param As SqlParameter In approvalAuditParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                        Throw New Exception("Failed to update [Approval Audit] table.")
                    End If
                End If

                transaction.Commit()
                connectionSQL.Close()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                funAuditTrailPlus("Purchase Request", "sorted in script", transactionLog.ToString(), "")

                subFormLoad()



            Catch ex As Exception
                transaction.Rollback()
                connectionSQL.Close()
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If connectionSQL.State = ConnectionState.Open Then
                    connectionSQL.Close()
                End If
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


        Dim strStoredProcedure() As String = {"SP_PurchaseRequest"}
        Dim strSqlParameter() As String = {"@linkID"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"PurchaseRequest.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "Purchase Request")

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