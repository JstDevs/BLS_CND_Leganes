Imports System.Data.SqlClient
Imports System.IO
Imports System.Security.AccessControl
Imports System.Text

Public Class frmBudgetTransfer
    Dim dtAttachments As DataTable
    Dim strSQLAttachment As String
    Dim boolDataGridViewCellClickAttachment As Boolean
    Dim strSQL, strSQLupdate, strSQLadjustment, strSQLBudget, strSQLTotal As String
    Dim dt As DataTable
    Dim dtAdjustment As DataTable
    Dim dtTotal As DataTable
    Dim boolAdd, boolMake, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClick2, boolDataGridViewCellClickAdjustment, boolDataGridViewCellClickAdjustment2, boolSetSourceInfo, boolSetTargetInfo As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 41
    Dim strTable As String = "[Budget]"
    Dim varID1, varID2, varBudgetID, varTargetID, varAllotmentID, varFiscalYear, varDepartment, varSubDepartment, varChartofAccounts, varOriginalAmount, varTotalAmount, varCharges, varBalance, varName, varEncumbrance, varPreEncumbrance, varAllotment, varCurrentAmount, varAppropriationBalance, varAllotmentBalance, varAdjustments, varFund, varProject, varAmount, varRemarks As String
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim approvalText, varApprovalLink, varLinkID, varLink, varStatus, varTotal, varTransactionApprovalVersion As String
    Dim dtApproval As DataTable
    Private Sub txtAmount1_TextChanged(sender As Object, e As EventArgs) Handles txtAmount1.TextChanged
        If boolMake Then
            ' Remove any non-numeric characters (if any)
            Dim input As String = txtAmount1.Text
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
            txtAmount1.Text = input
            txtAmount1.SelectionStart = txtAmount1.Text.Length ' Keep the cursor at the end
            txtAmount2.Text = txtAmount1.Text
        End If
    End Sub

    Private Sub txtAmount2_TextChanged(sender As Object, e As EventArgs) Handles txtAmount2.TextChanged
        If boolMake Then
            ' Remove any non-numeric characters (if any)
            Dim input As String = txtAmount2.Text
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
            txtAmount2.Text = input
            txtAmount2.SelectionStart = txtAmount2.Text.Length ' Keep the cursor at the end
            txtAmount1.Text = txtAmount2.Text
        End If
    End Sub

    Private Sub txtRemarks2_TextChanged(sender As Object, e As EventArgs) Handles txtRemarks2.TextChanged
        txtRemarks1.Text = txtRemarks2.Text
    End Sub

    Private Sub txtRemarks1_TextChanged(sender As Object, e As EventArgs) Handles txtRemarks1.TextChanged
        txtRemarks2.Text = txtRemarks1.Text
    End Sub

    Private Sub TabSwitch(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
        If TabControl1.SelectedIndex = 0 Then
            boolSetSourceInfo = True
            boolSetTargetInfo = False
        ElseIf TabControl1.SelectedIndex = 1 Then
            boolSetSourceInfo = False
            boolSetTargetInfo = True
        Else
            MessageBox.Show(TabControl1.SelectedIndex)
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        Dim maxValue = Convert.ToDouble(txtAppropriationBalance1.Text)
        Dim invoiceText = "error"
        Dim linkID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")

        Dim transaction As SqlTransaction = Nothing

        'MessageBox.Show(varID1 & " & " & varID2)

        If txtAmount1.Text = "0.00" Then
            MessageBox.Show("Enter a proper allotment value!")
        ElseIf Convert.ToDouble(txtAmount1.Text) > maxValue Then
            MessageBox.Show("Your transfer cannot go over your remaining budget: " & maxValue)
        ElseIf varID1 = Nothing Or varID2 = Nothing Then
            MessageBox.Show("Select a proper source of transfer and/or target of transfer!")
        Else
            If MessageBox.Show("Do you want to proceed on this request?", "Confirmation", MessageBoxButtons.OKCancel) = vbOK Then
                'MessageBox.Show("CORRECT: " & maxValue)
                If boolAdd Then
                    strSQL = "SELECT * FROM [Document Type] WHERE ID = 22"
                    dt = funExecuteQuery(strSQL)

                    invoiceText = $"{dt.Rows(0)("Prefix").ToString}-{dt.Rows(0)("Current Number").ToString}-{dt.Rows(0)("Suffix").ToString}"

                    strSQL = $"INSERT INTO [Transaction Table] 
                         ([Link ID], Status, [AP AR], 
                         [Document Type ID], [Requested By], [Invoice Date], 
                         [Invoice Number], Total, Active, 
                         Remarks, [Created By], [Created Date], 
                         [Approval Progress], [Budget ID], [Target ID], [Approval Version])
                        VALUES
                         ({linkID}, 'Requested', 'Budget Transfer',
                         22, {lngUser}, GETDATE(),
                         '{invoiceText}', {Decimal.Parse(txtAmount1.Text)}, 1,
                         '{txtRemarks1.Text}', '{strUser}', GETDATE(),
                         0, {varID1}, {varID2}, {getLatestApprovalVersion()})"
                    funExecuteNoneQuery(strSQL)

                    strSQL = "UPDATE [Document Type] SET [Current Number] = [Current Number] + 1 WHERE ID = 22"
                    funExecuteNoneQuery(strSQL)

                    'MessageBox.Show(linkID)

                    connectionSQL.Open()
                    transaction = connectionSQL.BeginTransaction()
                    For Each attachmentRow As DataRow In dtAttachments.Rows
                        Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
                        Dim dataName As String = attachmentRow("Data Name").ToString()
                        Dim dataType As String = attachmentRow("Data Type").ToString()

                        Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
                                                                "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

                        Dim attachmentParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", linkID),
                            New SqlParameter("@DataImage", imageData),
                            New SqlParameter("@DataName", dataName),
                            New SqlParameter("@DataType", dataType)
                        }
                        transactionLog.AppendLine("Update Status for posting " & "Attachment")
                        For Each param As SqlParameter In attachmentParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                            Throw New Exception("Failed to insert into Attachment table.")
                        End If
                    Next
                Else
                    strSQL = "UPDATE [Transaction Table] " &
                            $"SET [Modify By] = '{strUser}', [Modify Date] = GETDATE(), " &
                            $"Total = {Decimal.Parse(txtAmount1.Text)}, Remarks = '{txtRemarks1.Text}', " &
                            $"[Budget ID] = {varBudgetID}, [Target ID] = {varTargetID}, " &
                            $"[Approval Progress] = 0, Status = 'Requested' " &
                            $"WHERE [Link ID] = {varLink}"
                    Debug.Print(strSQL)
                    funExecuteNoneQuery(strSQL)
                    transactionLog.AppendLine($"{strSQL}")


                    connectionSQL.Open()
                    transaction = connectionSQL.BeginTransaction()

                    Dim deleteAttachmentCommand As String = "DELETE FROM Attachment WHERE [Link ID] = @LinkID"
                    Dim deleteAttachmentParameters As SqlParameter() = {New SqlParameter("@LinkID", varLink)}

                    funExecuteNoneQueryTransaction(deleteAttachmentCommand, deleteAttachmentParameters, transaction)

                    For Each attachmentRow As DataRow In dtAttachments.Rows
                        Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
                        Dim dataName As String = attachmentRow("Data Name").ToString()
                        Dim dataType As String = attachmentRow("Data Type").ToString()

                        Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
                                                                "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

                        Dim attachmentParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", varLink),
                            New SqlParameter("@DataImage", imageData),
                            New SqlParameter("@DataName", dataName),
                            New SqlParameter("@DataType", dataType)
                        }
                        transactionLog.AppendLine("Update Status for posting " & "Attachment")
                        For Each param As SqlParameter In attachmentParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                            Throw New Exception("Failed to insert into Attachment table.")
                        End If
                    Next
                End If

                ' Commit the transaction
                transaction.Commit()
                connectionSQL.Close()
                funAuditTrailPlus("Budget Transfer", "sorted in script", transactionLog.ToString(), "")
                subformLoad2()
                MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                boolMake = False

                subButtonEnable(True, True, True, False, False)
                dgBudget.ClearSelection()
                clearfields()
                'Panel6.Enabled = False
                TabPage1.Enabled = False
                TabPage2.Enabled = False
                dgBudget.Enabled = False
                ToolStripButton1.Enabled = False
                btnRemoveFile.Enabled = False
                gbList.Enabled = True
                dgBudget.DataSource = Nothing
                dgvAttachment.DataSource = Nothing
            End If
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subformLoad2()
        subButtonEnable(True, True, True, False, False)
        dgBudget.ClearSelection()
        clearfields()



        cbxDepartmentFilter.Enabled = False
        cbxSubDepartmentFilter.Enabled = False
        cbxChartofAccountsFilter.Enabled = False

        'Panel6.Enabled = False
        TabPage1.Enabled = False
        TabPage2.Enabled = False
        dgBudget.Enabled = False
        ToolStripButton1.Enabled = False
        btnRemoveFile.Enabled = False
        gbList.Enabled = True
        dgBudget.DataSource = Nothing
        dgvAttachment.DataSource = Nothing
        boolMake = False
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        'If funAccess(lngAccessID, "Edit") Then
        '    txtSearch.Text = ""
        '    'lngDataGridIndex = dgList.CurrentCell.RowIndex
        '    boolAdd = False
        '    subButtonEnable(False, False, False, True, True)
        '    Panel6.Enabled = True
        '    gbList.Enabled = False

        'Else
        '    MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'End If
        If funAccess(lngAccessID, "[Edit]") Then
            'MessageBox.Show(dgList.CurrentRow.Cells("Status").Value)
            If dgList.CurrentRow.Cells("Status").Value = "Rejected" Then
                txtSearch.Text = ""
                lngDataGridIndex = 0
                'clearfields()
                subButtonEnable(False, False, False, True, True)
                Panel6.Enabled = True
                gbList.Enabled = False
                'dgBudget.Enabled = True
                ToolStripButton1.Enabled = True
                btnRemoveFile.Enabled = True
                subFormLoad()
                Panel3.Enabled = True
                'getNewInvoiceNumber()
                boolAdd = False
                boolMake = True

                'varID1 = dgList.CurrentRow.Cells("Budget ID").Value
                'varID2 = dgList.CurrentRow.Cells("Target ID").Value
                subDataGridViewCellClick2()
            Else
                MessageBox.Show("The record must be rejected for it to be editable!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            txtSearch.Text = ""
            lngDataGridIndex = 0
            cbxDepartmentFilter.Enabled = True
            cbxSubDepartmentFilter.Enabled = True
            cbxChartofAccountsFilter.Enabled = True

            subComboBoxLoadDepartment("Name", "Department", cbxDepartmentFilter)
            subComboBoxLoadSubDepartment("Name", "SubDepartment", cbxSubDepartmentFilter)
            subComboBoxLoadChartofAccounts("Name", "Chart of Accounts", cbxChartofAccountsFilter)

            'ClearDataGridViewRows(dgvSearchFields)
            'ClearDataGridViewRows(dgvAttachment)
            clearfields()
            'subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "13", txtInvoiceNumber)
            subButtonEnable(False, False, False, True, True)
            'Panel6.Enabled = True
            varID1 = Nothing
            varID2 = Nothing
            TabPage1.Enabled = True
            TabPage2.Enabled = True
            gbList.Enabled = False
            dgBudget.Enabled = True
            ToolStripButton1.Enabled = True
            btnRemoveFile.Enabled = True


            subFormLoad()
            getNewInvoiceNumber()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub txtBudgetSearchKeyDown(sender As Object, e As KeyEventArgs) Handles txtBudgetSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            TryCast(dgBudget.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtBudgetSearch.Text & "%' OR [Fiscal Year] like '%" & txtBudgetSearch.Text & "%' OR Fund like '%" & txtBudgetSearch.Text & "%' OR Project like '%" & txtBudgetSearch.Text & "%'")
        End If

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TryCast(dgBudget.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtBudgetSearch.Text & "%' OR [Fiscal Year] like '%" & txtBudgetSearch.Text & "%' OR Fund like '%" & txtBudgetSearch.Text & "%' OR Project like '%" & txtBudgetSearch.Text & "%'")
    End Sub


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
        "[Invoice Number] LIKE '%{0}%' OR " &
        "[Budget] LIKE '%{0}%' OR " &
        "[Status] LIKE '%{0}%' OR " &
        "[Remarks] LIKE '%{0}%' OR " &
        "CONVERT([Invoice Date], 'System.String') LIKE '%{0}%'",
        searchQuery
    )

        If dgList.DataSource Is Nothing OrElse Not TypeOf dgList.DataSource Is DataTable Then
            MessageBox.Show("No data source found for the DataGridView.")
            Return
        End If

        Dim dataTable As DataTable = TryCast(dgList.DataSource, DataTable)
        If dataTable IsNot Nothing Then
            dataTable.DefaultView.RowFilter = filter
        End If

    End Sub

    'Dim varJanuary, varFebruary, varMarch, varApril, varMay, varJune, varJuly, varAugust, varSeptember, varOctober, varTotalAmountAdjustment, varNovember, varDecember As String
    'Dim varAdjustmentJanuary, varAdjustmentFebruary, varAdjustmentMarch, varAdjustmentApril, varAdjustmentMay, varAdjustmentJune, varAdjustmentJuly, varAdjustmentAugust, varAdjustmentSeptember, varAdjustmentOctober, varAdjustmentNovember, varAdjustmentDecember As String

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click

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
    Private Sub dgAttachmentListPopulate()
        strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & 1 & ""

        dtAttachments = funExecuteQuery(strSQLAttachment)

        boolDataGridViewCellClickAttachment = False
        dgvAttachment.DataSource = dtAttachments
        boolDataGridViewCellClickAttachment = True

        'If dtAttachments.Rows.Count > 0 Then

        'Else
        '    ' Handle case when dtAttachments.Rows.Count <= 0
        'End If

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
    Private Sub frmBudgetAllotment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        AddHandler dgBudget.CellFormatting, AddressOf dgBudget_CellFormatting
        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting
        SetPanelBackgroundImages()

        cbxDepartmentFilter.Enabled = False
        cbxSubDepartmentFilter.Enabled = False
        cbxChartofAccountsFilter.Enabled = False

        btnApprove.Visible = False
        btnReject.Visible = False
        Top = 0
        Left = 0
        Me.Size = New Size(1420, 705)
        txtSearch.Text = ""
        'Panel6.Enabled = False
        TabPage1.Enabled = False
        TabPage2.Enabled = False
        subformLoad2()
        dgAttachmentListPopulate()
        subArrangeGridList()
        boolSetSourceInfo = True
        boolSetTargetInfo = False
        dgList.ForeColor = Color.Black
        dgvAttachment.ForeColor = Color.Black
        dgBudget.ForeColor = Color.Black
        dgBudget.Enabled = False


        subComboBoxLoadDepartment("Name", "Department", cbxDepartmentFilter)
        subComboBoxLoadSubDepartment("Name", "SubDepartment", cbxSubDepartmentFilter)
        subComboBoxLoadChartofAccounts("Name", "Chart of Accounts", cbxChartofAccountsFilter)

        subDataGridViewCellClick()

    End Sub

    Private Sub subComboBoxLoadDepartment(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        cbxParam.Items.Add("All Departments")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0

        End If
    End Sub
    Private Sub subComboBoxLoadSubDepartment(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        cbxParam.Items.Add("All Sub Departments")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0

        End If
    End Sub

    Private Sub subComboBoxLoadChartofAccounts(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        cbxParam.Items.Add("All Accounts")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0

        End If
    End Sub

    Private Sub cbxDepartmentFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxDepartmentFilter.SelectedIndexChanged
        ApplyFilters()
    End Sub

    Private Sub cbxSubDepartmentFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSubDepartmentFilter.SelectedIndexChanged
        ApplyFilters()
    End Sub

    Private Sub cbxChartofAccountsFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxChartofAccountsFilter.SelectedIndexChanged
        ApplyFilters()
    End Sub

    Private Sub ApplyFilters()
        Dim departmentQuery As String = cbxDepartmentFilter.Text.Trim()
        Dim subDepartmentQuery As String = cbxSubDepartmentFilter.Text.Trim()
        Dim chartofAccountsQuery As String = cbxChartofAccountsFilter.Text.Trim()
        Dim filter As String = ""

        If departmentQuery <> "All Departments" Then
            filter = String.Format("Department LIKE '%{0}%'", departmentQuery)
        End If


        If subDepartmentQuery <> "All Sub Departments" Then
            If filter <> "" Then
                filter &= " AND "
            End If
            filter &= String.Format("SubDepartment LIKE '%{0}%'", subDepartmentQuery)
        End If

        If chartofAccountsQuery <> "All Accounts" Then
            If filter <> "" Then
                filter &= " AND "
            End If
            filter &= String.Format("[Chart of Accounts]  LIKE '%{0}%'", chartofAccountsQuery)
        End If
        If dgBudget.Enabled = True Then
            TryCast(dgBudget.DataSource, DataTable).DefaultView.RowFilter = filter
        End If

        If dgBudget.Rows.Count > 0 Then

        Else

        End If
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If Panel6 IsNot Nothing Then
            Panel6.BackgroundImage = resourcesManager.activeBackground
            Panel6.BackgroundImageLayout = ImageLayout.Stretch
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

        If searchPanel IsNot Nothing Then
            searchPanel.BackgroundImage = resourcesManager.activeBackground
            searchPanel.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If TabPage1 IsNot Nothing Then
            TabPage1.BackgroundImage = resourcesManager.activeBackground
            TabPage1.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If TabPage2 IsNot Nothing Then
            TabPage2.BackgroundImage = resourcesManager.activeBackground
            TabPage2.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel4 IsNot Nothing Then
            Panel4.BackgroundImage = resourcesManager.activeBackground
            Panel4.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Private Sub subFormLoad()
        txtSearch.Text = ""
        subDataGridViewLoad()

        subArrangeGrid()

        dgBudget.Enabled = True
        ToolStripButton1.Enabled = True
        btnRemoveFile.Enabled = True
        gbList.Enabled = False
        'Panel3.Enabled = True
        TabPage1.Enabled = True
        TabPage2.Enabled = True
        searchPanel.Enabled = True
        boolAdd = True
        boolMake = True
        txtSearch.Focus()
    End Sub

    Private Sub subformLoad2()

        With dgvAttachment
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        subDataGridViewLoad2()
        'transactionDataGridView()
        'arrangeGridwithCharge()
        dgAttachmentListPopulate()
        boolAdd = True
        boolMake = True
        dgList.Enabled = True
        ToolStripButton1.Enabled = False
        btnRemoveFile.Enabled = False
        'Panel3.Enabled = False
        TabPage1.Enabled = False
        TabPage2.Enabled = False
        searchPanel.Enabled = False
        gbList.Enabled = True

    End Sub

    Private Sub dgBudget_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgBudget.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgBudget.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Appropriation", "Appropriation Balance", "Total Amount", "Supplemental", "Transfer", "Released", "Change", "Allotment Balance", "Charges", "PreEncumbrance", "Encumbrance", "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, a.Name, a.[Fiscal Year ID], b.Name As 'Fiscal Year', a.[Department ID], c.Name As 'Department', a.[SubDepartment ID], d.Name As 'SubDepartment', a.[Chart of Accounts ID], e.Name As 'Chart of Accounts', " &
        "a.[Fund ID], f.Name As 'Fund', a.[Project ID], g.Title As 'Project', " &
        "a.[Appropriation], a.[Total Amount], a.[Appropriation Balance], a.Supplemental, a.[Transfer], a.Released, a.Change, a.Charges, a.PreEncumbrance, a.Encumbrance, a.[Allotment Balance], a.January, a.February, a.March, a.April, a.May, a.June, a.July, a.August, a.September, a.October, a.November, a.December " &
        "FROM " & strTable & " As a " &
        "INNER JOIN [Fiscal Year] As b On a.[Fiscal Year ID] = b.ID " &
        "INNER JOIN [Department] As c On a.[Department ID] = c.ID " &
        "INNER JOIN [SubDepartment] As d On a.[SubDepartment ID] = d.ID " &
        "INNER JOIN [Chart of Accounts] As e On a.[Chart of Accounts ID] = e.ID " &
        "INNER JOIN Funds As f On a.[Fund ID] = f.ID " &
        "INNER JOIN Project As g On a.[Project ID] = g.ID " &
        "WHERE (a.Active = 1) " &
        IIf({1, 2, 3, 4}.Contains(userDepartmentID), "", $"AND c.ID = {userDepartmentID} ") &
        "ORDER BY a.[Total Amount]"
        dt = funExecuteQuery(strSQL)

        boolDataGridViewCellClick = False
        dgBudget.DataSource = dt
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()

        'If dt.Rows.Count > 0 Then
        '    subButtonEnable(True, True, True, False, False)
        'Else
        '    subButtonEnable(True, False, False, False, False)
        'End If

        If Not dgBudget.CurrentCell Is Nothing And lngDataGridIndex < dt.Rows.Count Then
            dgBudget.CurrentCell = dgBudget.Rows(lngDataGridIndex).Cells(1)
        End If
    End Sub
    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgList.Columns(e.ColumnIndex).Name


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
    Private Sub subDataGridViewLoad2()

        Dim dtMain As DataTable
        Dim parameters() As SqlParameter
        strSQL = "SELECT a.ID, a.[Link ID], a.[Invoice Number], b.Name AS Budget, a.[Status], a.[Invoice Date], " &
         " a.[Total], a.Remarks, a.[Approval Progress], a.[Approval Version], a.[Budget ID], a.[Target ID] " &
         "FROM [Transaction Table] AS a " &
         "INNER JOIN Budget AS b ON a.[Budget ID] = b.ID " &
         "WHERE a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%' " &
         "ORDER BY a.[Created Date] DESC"
        parameters = {
            New SqlParameter("@condition", "Budget Transfer")
        }

        dtMain = funExecuteQueryImage(strSQL, parameters)
        boolDataGridViewCellClick2 = False
        dgList.DataSource = dtMain
        boolDataGridViewCellClick2 = True
        subDataGridViewCellClick2()
        If dtMain.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgBudget.CurrentCell Is Nothing Then

            Dim currentRow As DataGridViewRow = dgBudget.CurrentRow

            varOriginalAmount = currentRow.Cells("Total Amount").Value
            varAllotment = currentRow.Cells("Released").Value
            varAppropriationBalance = currentRow.Cells("Total Amount").Value - currentRow.Cells("Released").Value
            varAllotmentBalance = currentRow.Cells("Released").Value - currentRow.Cells("Charges").Value - currentRow.Cells("PreEncumbrance").Value - currentRow.Cells("Encumbrance").Value
            varName = currentRow.Cells("Name").Value.ToString
            varFiscalYear = currentRow.Cells("Fiscal Year").Value.ToString
            varDepartment = currentRow.Cells("Department").Value.ToString
            varSubDepartment = currentRow.Cells("SubDepartment").Value.ToString
            varChartofAccounts = currentRow.Cells("Chart of Accounts").Value.ToString
            varFund = currentRow.Cells("Fund").Value.ToString
            varProject = currentRow.Cells("Project").Value.ToString

            If boolSetSourceInfo Then
                varID1 = currentRow.Cells("ID").Value.ToString()
                varBudgetID = varID1

                txtAppropriation1.Text = Decimal.Parse(varOriginalAmount).ToString("#,0.00")
                txtAllotment1.Text = Decimal.Parse(varAllotment).ToString("#,0.00")
                txtAppropriationBalance1.Text = Decimal.Parse(varAppropriationBalance).ToString("#,0.00")
                txtAllotmentBalance1.Text = Decimal.Parse(varAllotmentBalance).ToString("#,0.00")
                txtBudgetName1.Text = varName
                txtFiscalYear1.Text = varFiscalYear
                txtDepartment1.Text = varDepartment
                txtSubDepartment1.Text = varSubDepartment
                txtChartOfAccounts1.Text = varChartofAccounts
                txtFund1.Text = varFund
                txtProject1.Text = varProject
            ElseIf boolSetTargetInfo Then
                varID2 = currentRow.Cells("ID").Value.ToString()
                varTargetID = varID2

                txtAppropriation2.Text = Decimal.Parse(varOriginalAmount).ToString("#,0.00")
                txtAllotment2.Text = Decimal.Parse(varAllotment).ToString("#,0.00")
                txtAppropriationBalance2.Text = Decimal.Parse(varAppropriationBalance).ToString("#,0.00")
                txtAllotmentBalance2.Text = Decimal.Parse(varAllotmentBalance).ToString("#,0.00")
                txtBudgetName2.Text = varName
                txtFiscalYear2.Text = varFiscalYear
                txtDepartment2.Text = varDepartment
                txtSubDepartment2.Text = varSubDepartment
                txtChartOfAccounts2.Text = varChartofAccounts
                txtFund2.Text = varFund
                txtProject2.Text = varProject
            Else
                '
            End If

        End If
    End Sub
    Private Sub subDataGridViewCellClick2()
        If Not dgList.CurrentCell Is Nothing Then

            dgvAttachment.DataSource = Nothing
            Dim currentRow As DataGridViewRow = dgList.CurrentRow
            'Budget ID
            strSQL = "SELECT a.ID, h.[Link ID], a.Name, a.[Fiscal Year ID], b.Name As 'Fiscal Year', a.[Department ID], c.Name As 'Department', a.[SubDepartment ID], d.Name As 'SubDepartment', a.[Chart of Accounts ID], e.Name As 'Chart of Accounts', " &
                "a.[Fund ID], f.Name As 'Fund', a.[Project ID], g.Title As 'Project', h.[Budget ID], " &
                "a.[Appropriation], a.[Total Amount],a.[Appropriation Balance], a.Supplemental, a.[Transfer], a.Released, a.Change, a.Charges, a.PreEncumbrance, a.Encumbrance, a.[Allotment Balance], a.January, a.February, a.March, a.April, a.May, a.June, a.July, a.August, a.September, a.October, a.November, a.December " &
                "FROM Budget As a " &
                "INNER JOIN [Fiscal Year] As b On a.[Fiscal Year ID] = b.ID " &
                "INNER JOIN [Department] As c On a.[Department ID] = c.ID " &
                "INNER JOIN [SubDepartment] As d On a.[SubDepartment ID] = d.ID " &
                "INNER JOIN [Chart of Accounts] As e On a.[Chart of Accounts ID] = e.ID " &
                "INNER JOIN Funds As f On a.[Fund ID] = f.ID " &
                "INNER JOIN Project As g On a.[Project ID] = g.ID " &
                "INNER JOIN [Transaction Table] As h On h.[Budget ID] = a.ID " &
                "WHERE (a.Active = 1) AND h.ID = " & currentRow.Cells("ID").Value.ToString() &
                " ORDER BY a.[Total Amount]"
            dt = funExecuteQuery(strSQL)
            varBudgetID = dt.Rows(0)("Budget ID")
            varOriginalAmount = dt.Rows(0)("Total Amount")
            varAllotment = dt.Rows(0)("Released")
            varAppropriationBalance = dt.Rows(0)("Total Amount") - dt.Rows(0)("Released")
            varAllotmentBalance = dt.Rows(0)("Released") - dt.Rows(0)("Charges") - dt.Rows(0)("PreEncumbrance") - dt.Rows(0)("Encumbrance")
            varName = dt.Rows(0)("Name").ToString
            varFiscalYear = dt.Rows(0)("Fiscal Year").ToString
            varDepartment = dt.Rows(0)("Department").ToString
            varSubDepartment = dt.Rows(0)("SubDepartment").ToString
            varChartofAccounts = dt.Rows(0)("Chart of Accounts").ToString
            varFund = dt.Rows(0)("Fund").ToString
            varProject = dt.Rows(0)("Project").ToString

            varAmount = currentRow.Cells("Total").Value.ToString()
            varRemarks = currentRow.Cells("Remarks").Value.ToString()

            'varID1 = currentRow.Cells("ID").Value.ToString()
            'varOriginalAmount = currentRow.Cells("Appropriation").Value
            'varAllotment = currentRow.Cells("Released").Value
            'varAppropriationBalance = currentRow.Cells("Appropriation").Value - currentRow.Cells("Released").Value
            'varAllotmentBalance = currentRow.Cells("Released").Value - currentRow.Cells("Charges").Value - currentRow.Cells("PreEncumbrance").Value - currentRow.Cells("Encumbrance").Value
            'varName = currentRow.Cells("Name").Value.ToString
            'varFiscalYear = currentRow.Cells("Fiscal Year").Value.ToString
            'varDepartment = currentRow.Cells("Department").Value.ToString
            'varSubDepartment = currentRow.Cells("SubDepartment").Value.ToString
            'varChartofAccounts = currentRow.Cells("Chart of Accounts").Value.ToString
            'varFund = currentRow.Cells("Fund").Value.ToString
            'varProject = currentRow.Cells("Project").Value.ToString

            txtAppropriation1.Text = Double.Parse(varOriginalAmount).ToString("#,0.00")
            txtAllotment1.Text = Double.Parse(varAllotment).ToString("#,0.00")
            txtAppropriationBalance1.Text = Double.Parse(varAppropriationBalance).ToString("#,0.00")
            txtAllotmentBalance1.Text = Double.Parse(varAllotmentBalance).ToString("#,0.00")
            txtBudgetName1.Text = varName
            txtFiscalYear1.Text = varFiscalYear
            txtDepartment1.Text = varDepartment
            txtSubDepartment1.Text = varSubDepartment
            txtChartOfAccounts1.Text = varChartofAccounts
            txtFund1.Text = varFund
            txtProject1.Text = varProject

            txtAmount1.Text = Double.Parse(varAmount).ToString("#,0.00")
            txtRemarks1.Text = varRemarks

            '///////////////////////////////////////////////////////////////////
            'Target ID
            strSQL = "SELECT a.ID, h.[Link ID], a.Name, a.[Fiscal Year ID], b.Name As 'Fiscal Year', a.[Department ID], c.Name As 'Department', a.[SubDepartment ID], d.Name As 'SubDepartment', a.[Chart of Accounts ID], e.Name As 'Chart of Accounts', " &
                "a.[Fund ID], f.Name As 'Fund', a.[Project ID], g.Title As 'Project', h.[Target ID], " &
                "a.[Appropriation], a.[Total Amount], a.[Appropriation Balance], a.Supplemental, a.[Transfer], a.Released, a.Change, a.Charges, a.PreEncumbrance, a.Encumbrance, a.[Allotment Balance], a.January, a.February, a.March, a.April, a.May, a.June, a.July, a.August, a.September, a.October, a.November, a.December " &
                "FROM Budget As a " &
                "INNER JOIN [Fiscal Year] As b On a.[Fiscal Year ID] = b.ID " &
                "INNER JOIN [Department] As c On a.[Department ID] = c.ID " &
                "INNER JOIN [SubDepartment] As d On a.[SubDepartment ID] = d.ID " &
                "INNER JOIN [Chart of Accounts] As e On a.[Chart of Accounts ID] = e.ID " &
                "INNER JOIN Funds As f On a.[Fund ID] = f.ID " &
                "INNER JOIN Project As g On a.[Project ID] = g.ID " &
                "INNER JOIN [Transaction Table] As h On h.[Target ID] = a.ID " &
                "WHERE (a.Active = 1) AND h.ID = " & currentRow.Cells("ID").Value.ToString() &
                " ORDER BY a.[Total Amount]"
            dt = funExecuteQuery(strSQL)
            varTargetID = dt(0)("Target ID")
            varOriginalAmount = dt.Rows(0)("Total Amount")
            varAllotment = dt.Rows(0)("Released")
            varAppropriationBalance = dt.Rows(0)("Total Amount") - dt.Rows(0)("Released")
            varAllotmentBalance = dt.Rows(0)("Released") - dt.Rows(0)("Charges") - dt.Rows(0)("PreEncumbrance") - dt.Rows(0)("Encumbrance")
            varName = dt.Rows(0)("Name").ToString
            varFiscalYear = dt.Rows(0)("Fiscal Year").ToString
            varDepartment = dt.Rows(0)("Department").ToString
            varSubDepartment = dt.Rows(0)("SubDepartment").ToString
            varChartofAccounts = dt.Rows(0)("Chart of Accounts").ToString
            varFund = dt.Rows(0)("Fund").ToString
            varProject = dt.Rows(0)("Project").ToString

            varAmount = currentRow.Cells("Total").Value.ToString()
            varRemarks = currentRow.Cells("Remarks").Value.ToString()

            txtAppropriation2.Text = Double.Parse(varOriginalAmount).ToString("#,0.00")
            txtAllotment2.Text = Double.Parse(varAllotment).ToString("#,0.00")
            txtAppropriationBalance2.Text = Double.Parse(varAppropriationBalance).ToString("#,0.00")
            txtAllotmentBalance2.Text = Double.Parse(varAllotmentBalance).ToString("#,0.00")
            txtBudgetName2.Text = varName
            txtFiscalYear2.Text = varFiscalYear
            txtDepartment2.Text = varDepartment
            txtSubDepartment2.Text = varSubDepartment
            txtChartOfAccounts2.Text = varChartofAccounts
            txtFund2.Text = varFund
            txtProject2.Text = varProject
            varTotal = varAmount

            txtAmount2.Text = Double.Parse(varAmount).ToString("#,0.00")
            txtRemarks2.Text = varRemarks

            strSQL = "SELECT [Data Image], [Data Name], [Data Type] FROM Attachment WHERE [Link ID] = " & dt.Rows(0)("Link ID")
            dtAttachments = funExecuteQuery(strSQL)

            dgvAttachment.DataSource = dtAttachments
            varLinkID = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()
            varLink = varLinkID
            varStatus = dgList.Item("Status", dgList.CurrentRow.Index).Value.ToString()
            approvalProgress = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString() + 1
            approvalOrder = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString()
            varTransactionApprovalVersion = dgList.Item("Approval Version", dgList.CurrentRow.Index).Value.ToString()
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
            If varStatus = "Posted" Then
                btnApprove.Visible = False
                btnReject.Visible = False
            Else
                btnApprove.Visible = True
                btnReject.Visible = True
            End If
        End If
    End Sub
    Private Sub subArrangeGrid()
        With dgBudget

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Fiscal Year ID").Visible = False
            .Columns("Department ID").Visible = False
            .Columns("SubDepartment ID").Visible = False
            .Columns("Chart of Accounts ID").Visible = False
            .Columns("Fund ID").Visible = False
            .Columns("Project ID").Visible = False
            .Columns("Total Amount").Width = 350
        End With
    End Sub
    Private Sub subArrangeGridList()

        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("Approval Progress").Visible = False
            .Columns("Approval Version").Visible = False
            .Columns("Budget ID").Visible = False
            .Columns("Target ID").Visible = False
            .Columns("Remarks").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End With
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
        txtAmount1.Text = "0.00"
        txtAllotmentBalance1.Text = ""
        txtAllotment1.Text = ""
        txtAppropriation1.Text = ""
        txtAppropriationBalance1.Text = ""
        txtBudgetName1.Text = ""
        txtBudgetSearch.Text = ""
        txtChartOfAccounts1.Text = ""
        txtFiscalYear1.Text = ""
        txtProject1.Text = ""
        txtRemarks1.Text = ""
        txtSearch.Text = ""
        txtSubDepartment1.Text = ""
        txtFund1.Text = ""
        txtDepartment1.Text = ""
        lblInvoiceNumber1.Text = ""
        lblInvoiceNumber2.Text = ""


    End Sub

    Private Sub dgBudget_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgBudget.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub dgBudget_CurrentCellChanged2(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick2 Then
            subDataGridViewCellClick2()
        End If
    End Sub

    'Private Sub txtAllotment_LetGo(sender As Object, e As EventArgs) Handles txtAllotment.KeyUp
    '    MessageBox.Show("OCCUR")
    '    If Convert.ToDouble(txtAllotment.Text) > dgBudget.CurrentRow.Cells("Appropriation").Value - dgBudget.CurrentRow.Cells("Released").Value Then
    '        MessageBox.Show("WRONG")
    '    Else
    '        MessageBox.Show("CORRECT")
    '    End If
    'End Sub
    'Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmount1.KeyPress
    '    If Char.IsControl(e.KeyChar) Then
    '        Exit Sub
    '    End If

    '    If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
    '        e.Handled = True
    '        Exit Sub
    '    End If

    '    Dim textBox As TextBox = CType(sender, TextBox)

    '    If e.KeyChar = "."c AndAlso textBox.Text.Contains(".") Then
    '        e.Handled = True
    '        Exit Sub
    '    End If

    '    If textBox.Text.Contains(".") Then
    '        Dim parts() As String = textBox.Text.Split("."c)
    '        If parts.Length > 1 AndAlso parts(1).Length >= 2 AndAlso textBox.SelectionStart > textBox.Text.IndexOf("."c) Then
    '            e.Handled = True
    '        End If
    '    End If
    'End Sub

    Private Function getNewInvoiceNumber()
        strSQL = "SELECT * FROM [Document Type] WHERE ID = 22"
        dt = funExecuteQuery(strSQL)

        lblInvoiceNumber1.Text = $"{dt.Rows(0)("Prefix")}-{dt.Rows(0)("Current Number")}-{dt.Rows(0)("Suffix")}"
        lblInvoiceNumber2.Text = $"{dt.Rows(0)("Prefix")}-{dt.Rows(0)("Current Number")}-{dt.Rows(0)("Suffix")}"
    End Function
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
LOWER(b.[Name]) LIKE '%Budget Transfer%' And a.[Version] = " & varTransactionApprovalVersion & ""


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
    Private Function getLatestApprovalVersion()
        Dim query As String = "Select MAX(a.[Version]) As [Latest Version] From [Approval Matrix] As a " &
                          "Inner Join [Document Type] As b On a.[Document Type ID] = b.ID " &
                          "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Budget Transfer%'"
        Dim dt As DataTable = funExecuteQueryImage(query)
        Dim version As String = dt(0)("Latest Version")
        If version = "" Then
            Throw New Exception("Version of Approval Workflow doesnt Exist, Create an approval for the document type first!")
        Else
            Return version
        End If
    End Function
    Private Sub subApproval()
        ' Get required approval conditions

        Dim normalizedApprovalText As String = approvalText.Split(" "c)(0).Trim()
        Dim query As String = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
        "FROM [Approval Matrix] AS a " &
        "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Budget Transfer%' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion"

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
                                                  "Status = 'Rejected' " &
                                                  "WHERE ID = @ID"
                    Dim apArUpdateParameters As SqlParameter() = {
                    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
                }

                    If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                        Throw New Exception("Failed to update [Transaction Table] table.")
                    End If
                    Dim approvalAuditCommand As String = "INSERT INTO [Approval Audit] ([Link ID], [Rejection Date],[Remarks],[Created By],[Created Date]) " &
                                   "VALUES (@LinkID, GETDATE(), @Remarks, @CreatedBy, GETDATE())"

                    Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
                New SqlParameter("@Remarks", reasonForRejection),
                New SqlParameter("@CreatedBy", strUser)
            }

                    If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                        Throw New Exception("Failed to update [Approval Audit] table.")
                    End If

                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    subformLoad2()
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

        If dgList.CurrentCell Is Nothing Then
            MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Are you sure you want to Approve this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            connectionSQL.Open()

            Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

            Try
                Dim apArUpdateCommand As String
                Dim approvalAuditCommand As String

                If btnApprove.Text = "Post" Then
                    'budget update
                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                    "[Approval Progress] = @DocumentType, Status = 'Posted' " &
                                    "WHERE ID = @ID"
                    Dim budgetUpdateCommand As String = "Update [Budget] Set " &
                        "[Total Amount] = @TotalAmount, " &
                        "[Appropriation Balance] = @AppropriationBalance, " &
                        "Transfer = @Transfer " &
                        "Where ID = @ID"
                    Dim budgetUpdateParameter As SqlParameter() = {
                    New SqlParameter("@TotalAmount", updateBudgetTotalAmount(transaction)),
                    New SqlParameter("@AppropriationBalance", updateBudgetTransferBalance(transaction)),
                    New SqlParameter("@Transfer", updateBudgetTransferAmount(transaction)),
                    New SqlParameter("@ID", varBudgetID)
}
                    If Not funExecuteNoneQueryTransaction(budgetUpdateCommand, budgetUpdateParameter, transaction) Then
                        Throw New Exception("Error while updating budget release : Contact Service Provider.")
                    End If
                    'Target update
                    Dim targetUpdateCommand As String = "Update [Budget] Set " &
                        "[Total Amount] = @TotalAmount, " &
                        "[Appropriation Balance] = @AppropriationBalance, " &
                        "Transfer = @Transfer " &
                        "Where ID = @ID"
                    Dim targetUpdateParameter As SqlParameter() = {
                    New SqlParameter("@TotalAmount", updateTargetTotalAmount(transaction)),
                    New SqlParameter("@AppropriationBalance", updateTargetTransferBalance(transaction)),
                    New SqlParameter("@Transfer", updateTargetTransferAmount(transaction)),
                    New SqlParameter("@ID", varTargetID)
}
                    If Not funExecuteNoneQueryTransaction(targetUpdateCommand, targetUpdateParameter, transaction) Then
                        Throw New Exception("Error while updating budget release : Contact Service Provider.")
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
                New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                New SqlParameter("@DocumentType", approvalProgress)
            }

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

                If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                    Throw New Exception("Failed to update [Approval Audit] table.")
                End If

                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()
                subformLoad2()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                connectionSQL.Close()
            End Try
        End If
    End Sub
    Private Function updateTargetTransferAmount(transaction As SqlTransaction) As Decimal
        Dim returningValue As Decimal = getTargetTransferAmount(transaction) + varAmount
        If returningValue = Nothing Then
            Throw New Exception("Error: The parameters returns nothing, if all fields are correct Contact Service Provider ")
        Else
            Return returningValue
        End If
    End Function
    Private Function updateBudgetTransferBalance(transaction As SqlTransaction) As Decimal
        Dim returningValue As Decimal = getBudgetTotalBalance(transaction) - varAmount
        If returningValue = Nothing Then
            Throw New Exception("Error: The parameters returns nothing, if all fields are correct Contact Service Provider ")
        Else
            Return returningValue
        End If
    End Function
    Private Function updateTargetTransferBalance(transaction As SqlTransaction) As Decimal
        Dim returningValue As Decimal = getTargetTotalBalance(transaction) + varAmount
        If returningValue = Nothing Then
            Throw New Exception("Error: The parameters returns nothing, if all fields are correct Contact Service Provider ")
        Else
            Return returningValue
        End If
    End Function
    Private Function updateBudgetTransferAmount(transaction As SqlTransaction) As Decimal
        Dim returningValue As Decimal = getBudgetTransferAmount(transaction) - varAmount
        If returningValue = Nothing Then
            Throw New Exception("Error: The parameters returns nothing, if all fields are correct Contact Service Provider ")
        Else
            Return returningValue
        End If
    End Function
    Private Function updateBudgetTotalAmount(transaction As SqlTransaction) As Decimal
        If getBudgetTotalAmount(transaction) < varAmount Then
            Throw New Exception("Error: You dont have enough balance to perform this transfer")
        Else
            Dim returningValue As Decimal = getBudgetTotalAmount(transaction) - varAmount
            Return returningValue
        End If
    End Function
    Private Function getTargetTransferAmount(transaction As SqlTransaction) As Decimal
        Dim strBudget As String = "Select [Transfer] From Budget Where Active = 1 AND ID = " & varTargetID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Supplemental Budget : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Function updateTargetTotalAmount(transaction As SqlTransaction) As Decimal
        Dim returningValue As Decimal = getTargetTotalAmount(transaction) + varAmount
        If returningValue = Nothing Then
            Throw New Exception("Error: The parameters returns nothing, if all fields are correct Contact Service Provider ")
        Else
            Return returningValue
        End If
    End Function
    Private Function getBudgetTransferAmount(transaction As SqlTransaction) As Decimal
        Dim strBudget As String = "Select [Transfer] From Budget Where Active = 1 AND ID = " & varBudgetID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Supplemental Budget : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Function getBudgetTotalAmount(transaction As SqlTransaction) As Decimal
        Dim strBudget As String = "Select [Total Amount] From Budget Where Active = 1 AND ID = " & varBudgetID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Supplemental Budget : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Function getTargetTotalAmount(transaction As SqlTransaction) As Decimal
        Dim strBudget As String = "Select [Total Amount] From Budget Where Active = 1 AND ID = " & varTargetID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Supplemental Budget : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Function getBudgetTotalBalance(transaction As SqlTransaction) As Decimal
        Dim strBudget As String = "Select [Appropriation Balance] From Budget Where Active = 1 AND ID = " & varBudgetID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Source Budget Balance : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Function getTargetTotalBalance(transaction As SqlTransaction) As Decimal
        Dim strBudget As String = "Select [Appropriation Balance] From Budget Where Active = 1 AND ID = " & varTargetID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Target Budget Balance : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Sub HideApprovalButtons()
        btnApprove.Visible = False
        btnReject.Visible = False
    End Sub
    Private Sub ShowApprovalButtons()
        btnApprove.Visible = True
        btnReject.Visible = True
    End Sub
End Class