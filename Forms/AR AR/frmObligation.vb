Imports System.Data.SqlClient
Imports System.IO
Imports System.Security.Permissions
Imports System.Text

Imports CrystalDecisions.Shared
Imports CrystalDecisions.[Shared].Json
Imports Org.BouncyCastle.Utilities

Public Class frmObligation
    Public Property PrintThe As String
    Dim strSQL, strSQLupdate, strSQLItem, strSQLAttachment As String
    Dim dt, dtMain As DataTable
    Public customerIDt, varLink, vendorIDOB, EmployeeIDOB, EmployeeIDPayee, BankID, DepartmentID As String
    Public dtItemList As DataTable
    Dim dtTaxList As DataTable
    Dim dtAttachments As DataTable
    Dim dtTaxable As DataTable
    Dim dtAccumulated As New DataTable()
    Dim strTable As String = "[Transaction Table]"
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAttachment, boolDataGridViewCellClickItem As Boolean
    Dim varID, varLinkID, varStatus, varAPAR, varRequestedBy, varVendorID, varInvoiceNumber, varTaxableSales, varTotal, varBankID, varBank, varTransactionApprovalVersion As String
    Dim LinkID As String
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 27
    Dim rowChargeAccount, rowChargeAccountAmount As String
    Dim varReceivedPaymentBy, varCredit, varDebit, varDept, varDocumentType, varVendor, varEmployee, varCheckNumber, varResponsibility As String
    Dim EWTtotal, wtxTotal, discountTotal, vatTotal As Decimal
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim approvalText, varApprovalLink As String
    Public travelLink, travelID As String
    Dim dtApproval As DataTable
    Private toolTip As New ToolTip()
    Private addedRowIDs As New HashSet(Of Integer)
    Public isSelectedFromPayee As String

    Public Sub LoadCommunityTaxCertificateData(customerID As Integer)
        strSQL = "SELECT a.ID, a.Code, a.[Name], a.[First Name], a.[Middle Name], a.[Last Name], " &
             "a.[Street Address], g.Name AS 'Barangay', h.Name AS 'Municipality', i.Name AS 'Region', a.[ZIP Code], a.[ICR Number] " &
             "FROM Customer AS a " &
             "LEFT JOIN Barangay AS g ON a.[Barangay ID] = g.ID " &
             "LEFT JOIN Municipality AS h ON a.[Municipality ID] = h.Code " &
             "LEFT JOIN Region AS i ON a.[Region ID] = i.Code " &
             "WHERE a.ID = @ID AND (LOWER(a.Type) LIKE LOWER(@Type))"

        Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", customerID),
        New SqlParameter("@Type", "Individual")
    }

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then
            Dim row As DataRow = dt.Rows(0)
            With Me
                vendorIDOB = ""
                EmployeeIDPayee = ""

                Dim firstName As String = If(IsDBNull(row("First Name")), "", row("First Name").ToString().Trim())
                Dim middleName As String = If(IsDBNull(row("Middle Name")), "", row("Middle Name").ToString().Trim())
                Dim lastName As String = If(IsDBNull(row("Last Name")), "", row("Last Name").ToString().Trim())

                Dim fullName As String = String.Join(" ", {firstName, middleName, lastName}.Where(Function(s) Not String.IsNullOrEmpty(s)))

                If String.IsNullOrEmpty(fullName) Then
                    fullName = If(IsDBNull(row("Name")), "", row("Name").ToString().Trim())
                End If

                .txtVendor.Text = fullName
                varVendor = fullName

                Dim streetAddress As String = If(IsDBNull(row("Street Address")), "", row("Street Address").ToString().Trim())
                Dim barangay As String = If(IsDBNull(row("Barangay")), "", row("Barangay").ToString().Trim())
                Dim municipality As String = If(IsDBNull(row("Municipality")), "", row("Municipality").ToString().Trim())
                Dim region As String = If(IsDBNull(row("Region")), "", row("Region").ToString().Trim())

                If Not String.IsNullOrEmpty(streetAddress) Then
                    .TxtAddress.Text = streetAddress
                Else
                    .TxtAddress.Text = String.Join(", ", {barangay, municipality, region}.Where(Function(s) Not String.IsNullOrEmpty(s)))
                End If

                If isSelectedFromPayee = "True" Then
                    txtVendor.ReadOnly = False
                    TxtAddress.ReadOnly = False
                End If
            End With
        End If
    End Sub

    'Public Sub LoadCommunityTaxCertificateData(customerID As Integer)
    '    strSQL = "SELECT a.ID, a.Code, a.[First Name], a.[Middle Name], a.[Last Name], " &
    '                   "a.[Street Address], g.Name AS 'Barangay', h.Name AS 'Municipality', i.Name AS 'Region', a.[ZIP Code], a.[ICR Number] " &
    '                           "FROM Customer AS a " &
    '                           "LEFT JOIN Barangay AS g ON a.[Barangay ID] = g.ID " &
    '                           "LEFT JOIN Municipality AS h ON a.[Municipality ID] = h.ID " &
    '                           "LEFT JOIN Region AS i ON a.[Region ID] = i.ID " &
    '                           "WHERE a.ID = @ID AND (LOWER(a.Type) LIKE LOWER(@Type)) "

    '    Dim parameters() As SqlParameter = {
    '        New SqlParameter("@ID", customerID),
    '            New SqlParameter("@Type", "Individual")
    '    }

    '    Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

    '    If dt.Rows.Count > 0 Then
    '        Dim row As DataRow = dt.Rows(0)
    '        With Me
    '            vendorIDOB = ""
    '            EmployeeIDPayee = ""
    '            .txtVendor.Text = row("First Name").ToString() + " " + row("Middle Name").ToString() + " " + row("Last Name").ToString()
    '            .TxtAddress.Text = row("Street Address").ToString() & ", " & row("Barangay").ToString() & ", " &
    '               row("Municipality").ToString() & ", " & row("Region").ToString()

    '            If isSelectedFromPayee = "True" Then
    '                txtVendor.ReadOnly = True
    '                TxtAddress.ReadOnly = True
    '            End If

    '        End With
    '    End If
    'End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            Try
                txtSearch.Text = ""
                If dgvSearchFields.CurrentCell Is Nothing Then
                    MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                lngDataGridIndex = dgList.CurrentCell.RowIndex
                boolAdd = False
                subButtonEnable(False, False, False, True, True)
                txtInvoiceNumber.ReadOnly = True
                gbList.Enabled = False
                Panel30.Enabled = False
                cbxResponsibility.Enabled = False
                ComboBox2.Enabled = False
                ComboBox3.Enabled = False
                cbxFunds.Enabled = False


                showButtons()
            Catch ex As Exception
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub hideButtons()
        ' Hide the buttons
        btnAddSearchField.Visible = False
        btnRemoveSearchField.Visible = False
        btnTravel.Visible = False
        'btnVendor.Visible = False
        ToolStripSplitButton1.Visible = False
        ' Disable the context menu strip
        contextMenuDGV.Enabled = False
    End Sub
    Private Sub showButtons()
        ' Show the buttons

        If {1, 2, 3, 4, 18}.Contains(userDepartmentID) Then
            btnAddSearchField.Visible = True
            btnRemoveSearchField.Visible = True
            btnTravel.Visible = True
            'btnVendor.Visible = True
            ToolStripSplitButton1.Visible = True
            ' Enable the context menu strip
            contextMenuDGV.Enabled = True
        End If


    End Sub

    Private Sub showButtonsAdd()
        ' Show the buttons

        btnAddSearchField.Visible = True
        btnRemoveSearchField.Visible = True
        btnTravel.Visible = True
        'btnVendor.Visible = True
        ToolStripSplitButton1.Visible = True
        ' Enable the context menu strip
        contextMenuDGV.Enabled = True


    End Sub

    Private Function ShowForm(formType As Type, formName As String, accessCode As Integer) As Form
        If funAccess(accessCode, "[View]") Then
            For Each child As Form In Me.MdiChildren
                If Not child.GetType() = formType Then
                    child.Close()
                End If
            Next

            Dim newForm As Form = CType(Activator.CreateInstance(formType), Form)
            newForm.MdiParent = frmDigitization
            newForm.StartPosition = FormStartPosition.CenterScreen
            newForm.Dock = DockStyle.Fill
            newForm.Show()

            Return newForm
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
    End Function

    Private currentID As Integer = 0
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
                    dtAttachments.Rows.Add(functionGetID(), fileData, fileName, fileType)

                    ' Refresh the DataGridView
                    dgvAttachment.DataSource = dtAttachments
                Catch ex As Exception
                    MessageBox.Show("Error attaching file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub
    Private Function functionGetID() As Integer
        Dim newID As Integer
        currentID += 1
        ' SQL query to get the maximum ID from the Attachment table
        Dim strSQL As String = "SELECT ISNULL(MAX(ID), 0) AS MaxID FROM Attachment"

        ' Execute the query
        Dim dtMaxID As DataTable = funExecuteQuery(strSQL)

        ' Get the current maximum ID and increment it for the new ID
        If dtMaxID.Rows.Count > 0 Then
            Dim maxID As Integer = CInt(dtMaxID.Rows(0)("MaxID"))
            newID = maxID + 1 + currentID ' Generate a new ID by incrementing the max ID
        Else
            newID = 1 ' If no IDs exist, start from 1
        End If

        Return newID
    End Function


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
        MessageBox.Show("This file type is not supported for preview.", "Unsupported File Type", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subformLoad()

        txtVendor.ReadOnly = True
        TxtAddress.ReadOnly = True

        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click


        Close()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

    End Sub

    Dim varInvoiceDate, varBillingDueDate As Object
    Dim doccurrentNumber As String



    Private Sub ToolStripButton8_Click(sender As Object, e As EventArgs)
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "Obligation"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub

    Private Sub btnRemoveSearchField_Click(sender As Object, e As EventArgs) Handles btnRemoveSearchField.Click
        ' Check if any row is selected
        If dgvSearchFields.SelectedRows.Count > 0 Then
            ' Collect unique IDs of selected rows
            Dim uniqueIDs As New List(Of String)

            For Each row As DataGridViewRow In dgvSearchFields.SelectedRows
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

            ' Update budget balance if needed
            'Try
            '    Dim selectedValue As String = cbxChargeAccount.SelectedItem.ToString()
            '    UpdateBudgetBalance(selectedValue)
            'Catch ex As System.Data.RowNotInTableException
            '    ' Handle exception if needed
            'End Try
        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        dgvSearchFields.DataSource = dtItemList
    End Sub

    Private Sub menuDelete_Click(sender As Object, e As EventArgs) Handles menuDelete.Click
        ' Check if any row is selected
        If dgvSearchFields.SelectedRows.Count > 0 Then
            ' Collect unique IDs of selected rows
            Dim uniqueIDs As New List(Of String)

            For Each row As DataGridViewRow In dgvSearchFields.SelectedRows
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

            ' Update budget balance if needed
            'Try
            '    Dim selectedValue As String = cbxChargeAccount.SelectedItem.ToString()
            '    UpdateBudgetBalance(selectedValue)
            'Catch ex As System.Data.RowNotInTableException
            '    ' Handle exception if needed
            'End Try
        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        dgvSearchFields.DataSource = dtItemList
    End Sub
    Private Sub dgvSearchFields_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvSearchFields.KeyDown
        ' Check if the Delete key is pressed
        If e.KeyCode = Keys.Delete Then
            ' Check if any row is selected
            If dgvSearchFields.SelectedRows.Count > 0 Then
                ' Collect unique IDs of selected rows
                Dim uniqueIDs As New List(Of String)

                For Each row As DataGridViewRow In dgvSearchFields.SelectedRows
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

                ' Update budget balance if needed
                'Try
                '    Dim selectedValue As String = cbxChargeAccount.SelectedItem.ToString()
                '    UpdateBudgetBalance(selectedValue)
                'Catch ex As System.Data.RowNotInTableException
                '    ' Handle exception if needed
                'End Try

                ' Refresh the DataGridView
                dgvSearchFields.DataSource = dtItemList
            Else
                MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Private Sub ChooseEmployeeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChooseEmployeeToolStripMenuItem.Click
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "ObligationPayee"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub
    Private Sub ChooseDepartmentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChooseDepartmentToolStripMenuItem.Click
        dialogPayable.condition = "Vendor"
        dialogPayable.strForm = "Obligation"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub
    Private Sub ChooseIndividualToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChooseIndividualToolStripMenuItem.Click
        dialogCitizen.strForm = "Obligation"
        dialogCitizen.BringToFront()
        dialogCitizen.ShowDialog()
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

        If isSelectedFromPayee = "True" Then
            txtVendor.ReadOnly = True
            TxtAddress.ReadOnly = True
        End If



    End Sub
    Private Sub dgAttachmentListPopulate()

        If dgvSearchFields.Rows.Count > 0 Then
            strSQLAttachment = "Select ID, [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & varLink & ""

            dtAttachments = funExecuteQuery(strSQLAttachment)

            boolDataGridViewCellClickAttachment = False
            dgvAttachment.DataSource = dtAttachments
            boolDataGridViewCellClickAttachment = True

            If dtAttachments.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If
        Else
            strSQLAttachment = "Select ID, [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & 1 & ""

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
            .Columns("ID").Visible = False

        End With
    End Sub
    Public Sub LoadCommunityTaxCertificateEmployeePayee(customerID As Integer)
        strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, b.Name, a.[Street Address], c.Name as 'Barangay', d.Name As 'Municipality', e.Name As 'Region', a.[ZIP Code]  " &
                 "FROM Employee AS a " &
                 "Inner Join Department As b on a.[Department ID] = b.ID " &
                 "left Join Barangay as c on a.[Barangay ID] = c.ID " &
                 "left Join Municipality as d on a.[Municipality ID] = d.Code " &
                 "left Join Region as e on a.[Region ID] = e.Code " &
                 "WHERE a.ID = @ID "
        Dim parameters() As SqlParameter = {
    New SqlParameter("@ID", customerID)
    }

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)
        Dim row As DataRow = dt.Rows(0)
        Dim fullName As String = row("First Name") & ", " & row("Middle Name") & ", " & row("Last Name")
        Dim tin As String = row("TIN").ToString()
        Dim birthdate As String = row("Name").ToString()
        txtVendor.Text = $"{fullName} - {tin}  -  {birthdate}"
        vendorIDOB = ""
        customerIDt = ""
        Dim fullAddress As String = dt(0)("Street Address").ToString() & ", " &
                        dt(0)("Barangay").ToString() & ", " &
                        dt(0)("Municipality").ToString() & ", " &
                        dt(0)("Region").ToString() & " " &
                        dt(0)("ZIP Code").ToString()

        TxtAddress.Text = fullAddress

        If isSelectedFromPayee = "True" Then
            txtVendor.ReadOnly = True
            TxtAddress.ReadOnly = True
        End If


    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            txtSearch.Text = ""
            lngDataGridIndex = 0
            ClearDataGridViewRows(dgvSearchFields)
            ClearDataGridViewRows(dgvAttachment)
            clearfields()
            varStatus = ""
            isSelectedFromPayee = "false"
            txtVendor.ReadOnly = False
            TxtAddress.ReadOnly = False





            txtInvoiceNumber.Text = "-"










            'subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "13", txtInvoiceNumber)
            LoadCommunityTaxCertificateEmployee(userEmployeeID)
            showButtonsAdd()
            lblTravelLink.Visible = False
            subButtonEnable(False, False, False, True, True)
            'txtInvoiceNumber.ReadOnly = False
            gbList.Enabled = False
            varDept = userDepartmentID
            cbxResponsibility.Enabled = True
            ComboBox2.Enabled = True
            ComboBox3.Enabled = True
            cbxFunds.Enabled = True
            LoadCommunityTaxCertificateDepartment(userDepartmentID)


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
    Private Sub clearfields()
        txtVendor.Text = ""
        TxtAddress.Text = ""
        txtInvoiceNumber.Text = ""
        txtTotal.Text = ""
        txtEmployee.Text = ""
        EmployeeIDOB = ""
        EmployeeIDPayee = ""
        vendorIDOB = ""
        DepartmentID = ""
        txtResponsibility.Text = ""
        txtChargeTotal.Text = ""
        txtChargeBalance.Text = ""
        travelLink = ""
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

    Private Function funGetCurrentNumber(transaction As SqlTransaction) As String
        Dim currentNumber As Integer = 1
        Dim query As String = "SELECT [Current Number] FROM [Document Type] WHERE [Name] = 'Obligation Request'"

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
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long
        If boolDataGridViewCellClick Then
            Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = @ParamText)"
            Using cmd As New SqlCommand(query, transaction.Connection, transaction)
                cmd.Parameters.AddWithValue("@ParamText", cbxParam.Text)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        If strDatabaseTable = "Department" Then
                            Return reader.GetInt32(0)
                        Else
                            Return reader.GetInt64(0)
                        End If
                    Else
                        Throw New Exception("ID not found.")
                    End If
                End Using
            End Using
        Else
            Return 0
        End If
    End Function
    Private Function funGetIDNoTransaction(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = N'" & cbxParam.Text & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
    End Function
    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

        If funAccess(lngAccessID, "[Print]") Then

            subTriggerButtonPrint(dgList)
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub btnCafoa_Click(sender As Object, e As EventArgs) Handles btnCafoa.Click
        If funAccess(lngAccessID, "[Print]") Then

            subTriggerButtonPrint2(dgList)
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()





        Dim mayoraccess As String = "false"

        If funAccess(lngAccessID, "[Mayor]") Then

            mayoraccess = "true"

        End If



        If String.IsNullOrEmpty(txtVendor.Text) Or
            String.IsNullOrEmpty(TxtAddress.Text) Or
            String.IsNullOrEmpty(txtTotal.Text) Or
            String.IsNullOrEmpty(userDepartmentID) Or
            String.IsNullOrEmpty(cbxResponsibility.Text) Or
            String.IsNullOrEmpty(ComboBox2.Text) Or
            String.IsNullOrEmpty(ComboBox3.Text) Or
            String.IsNullOrEmpty(txtInvoiceNumber.Text) Then
            MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If dgvAttachment.Rows.Count = 0 Then
            MessageBox.Show("Attachment(s) Required!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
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


                    Dim invoiceNumber As String = ""





                    ' Generate new Link ID
                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")

                    If isSelectedFromPayee = "false" Then

                        Dim existingCustomerID As Object = Nothing

                        Dim checkQuery As String = "SELECT ID FROM Customer WHERE Name = @Name AND Active = 1"
                        Using checkCmd As New SqlCommand(checkQuery, connectionSQL, transaction)
                            checkCmd.Parameters.AddWithValue("@Name", txtVendor.Text)
                            existingCustomerID = checkCmd.ExecuteScalar()
                        End Using

                        If existingCustomerID IsNot Nothing AndAlso Not IsDBNull(existingCustomerID) Then
                            ' 🔹 If exists → update address and use existing ID
                            Dim updateQuery As String = "UPDATE Customer SET [Street Address] = @StreetAddress WHERE ID = @ID"
                            Using updateCmd As New SqlCommand(updateQuery, connectionSQL, transaction)
                                updateCmd.Parameters.AddWithValue("@StreetAddress", TxtAddress.Text)
                                updateCmd.Parameters.AddWithValue("@ID", Convert.ToInt64(existingCustomerID))
                                updateCmd.ExecuteNonQuery()
                            End Using

                            customerIDt = Convert.ToInt64(existingCustomerID)

                        Else
                            ' 🔹 If not exists → insert new customer
                            Dim customerInsertQuery As String = "INSERT INTO Customer ([Name], [Street Address], [Tin], [Contact Person], [Type], [Active], [Created By], [Created Date]) " &
                                            "OUTPUT INSERTED.ID " &
                                            "VALUES (@Name, @StreetAddress, @Tin, @ContactPerson, @Type, @Active, @CreatedBy, GETDATE())"

                            Using customerCmd As New SqlCommand(customerInsertQuery, connectionSQL, transaction)
                                customerCmd.Parameters.AddWithValue("@Name", txtVendor.Text)
                                customerCmd.Parameters.AddWithValue("@StreetAddress", TxtAddress.Text)
                                customerCmd.Parameters.AddWithValue("@Tin", 0)
                                customerCmd.Parameters.AddWithValue("@ContactPerson", "None")
                                customerCmd.Parameters.AddWithValue("@Type", "Individual")
                                customerCmd.Parameters.AddWithValue("@Active", 1)
                                customerCmd.Parameters.AddWithValue("@CreatedBy", strUser)

                                customerIDt = Convert.ToInt64(customerCmd.ExecuteScalar())
                            End Using
                        End If
                    Else
                        If varVendor <> txtVendor.Text Then
                            If MessageBox.Show("if you edited/updated the name for " & varVendor & ", all of its record will also be updated. Confirm?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                            Else
                                Exit Sub
                            End If
                        End If
                        ' Update only name and street address for existing customer
                        Dim updateSql As String =
                            "UPDATE Customer " &
                            "SET [Name] = @Name, [Street Address] = @StreetAddress " &
                            "WHERE ID = @CustomerID"

                        Using customerCmd As New SqlCommand(updateSql, connectionSQL, transaction)
                            customerCmd.Parameters.AddWithValue("@Name", txtVendor.Text)
                            customerCmd.Parameters.AddWithValue("@StreetAddress", TxtAddress.Text)
                            customerCmd.Parameters.AddWithValue("@CustomerID", customerIDt)
                            customerCmd.ExecuteNonQuery()
                        End Using
                    End If




                    ' Insert new recordca
                    Dim communityHeaderInsert As String = "INSERT INTO " & strTable & " ([Document Type ID], [Link ID], [AP AR], [Vendor ID], [Invoice Number], [Invoice Date], " &
                                      "[Responsibility Center], Total, [Requested By], " &
                                      "Status, Active, [Created By], [Created Date], Credit, Debit, EWT, [Retention], [Vat Exempt], [Withheld Amount], [Vat-Total], Discounts, [Employee ID], [Approval Progress], [Funds ID], [Fiscal Year ID], [Project ID], [Approval Version], [Travel Link], [Customer ID] ) " &
                                      "VALUES (@DocumentTypeID, @LinkID, @APAR, @VendorID, @InvoiceNumber, @InvoiceDate, " &
                                      "@ResponsibilityCenterID, @Total, @RequestedBy, " &
                                      "@Status, @Active, @CreatedBy, GETDATE(), @Credit, @Debit, @EWT, @retention, @vatExempt, @WithheldAmount, @VatTotal, @Discounts, @EmployeeID, @ApprovalProgress, @FundsID, @FiscalYearID, @ProjectID, @ApprovalVersion, @TravelLink, @CustomerIDt )"

                    Dim communityHeaderParameters As SqlParameter() = {
    New SqlParameter("@DocumentTypeID", 13),
    New SqlParameter("@LinkID", refID),
    New SqlParameter("@APAR", "Obligation Request"),
    New SqlParameter("@VendorID", If(String.IsNullOrEmpty(vendorIDOB), DBNull.Value, vendorIDOB)),
    New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
    New SqlParameter("@InvoiceDate", dtpDate.Value),
    New SqlParameter("@ResponsibilityCenterID", funGetID("Name", "Department", cbxResponsibility, transaction)),
    New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
    New SqlParameter("@RequestedBy", userEmployeeID),
    New SqlParameter("@Status", "Requested"),
    New SqlParameter("@Active", 1),
    New SqlParameter("@CreatedBy", strUser),
    New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
    New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
    New SqlParameter("@EWT", EWTtotal),
    New SqlParameter("@retention", 0),
    New SqlParameter("@vatExempt", 0),
    New SqlParameter("@WithheldAmount", wtxTotal),
    New SqlParameter("@VatTotal", vatTotal),
    New SqlParameter("@Discounts", discountTotal),
    New SqlParameter("@EmployeeID", If(String.IsNullOrEmpty(EmployeeIDPayee), DBNull.Value, EmployeeIDPayee)),
    New SqlParameter("@ApprovalProgress", 0),
    New SqlParameter("@FundsID", funGetID("Name", "Funds", cbxFunds, transaction)),
    New SqlParameter("@FiscalYearID", funGetID("Name", "Fiscal Year", ComboBox2, transaction)),
    New SqlParameter("@ProjectID", funGetID("Title", "Project", ComboBox3, transaction)),
    New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
    New SqlParameter("@TravelLink", If(travelID Is Nothing, "", travelID)),
     New SqlParameter("@CustomerIDt", If(String.IsNullOrEmpty(customerIDt), DBNull.Value, customerIDt))
}

                    ' Append the SQL command and parameters to transaction log
                    transactionLog.AppendLine("Executing INSERT INTO " & strTable)
                    For Each param As SqlParameter In communityHeaderParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(communityHeaderInsert, communityHeaderParameters, transaction) Then
                        Throw New Exception("Failed to insert New record.")
                    End If
                    'Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
                    'Dim docuCurrentNumberParameters As SqlParameter() = {
                    'New SqlParameter("@Name", 13),
                    'New SqlParameter("@currentnumber", currentNumber)
                    '}
                    'If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                    '    Throw New Exception("Failed")
                    'End If
                Else

                    If varVendor <> txtVendor.Text Then
                        If MessageBox.Show("if you edited/updated the name for " & varVendor & ", all of its record will also be updated. Confirm?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                        Else
                            Exit Sub
                        End If
                    End If
                    ' Update only name and street address for existing customer
                    Dim updateSql As String =
                            "UPDATE Customer " &
                            "SET [Name] = @Name, [Street Address] = @StreetAddress " &
                            "WHERE ID = @CustomerID"

                    Using customerCmd As New SqlCommand(updateSql, connectionSQL, transaction)
                        customerCmd.Parameters.AddWithValue("@Name", txtVendor.Text)
                        customerCmd.Parameters.AddWithValue("@StreetAddress", TxtAddress.Text)
                        customerCmd.Parameters.AddWithValue("@CustomerID", customerIDt)
                        customerCmd.ExecuteNonQuery()
                    End Using


                    Dim communityHeadUpdate As String
                    Dim communityHeaderParametersUpdate As SqlParameter()

                    If mayoraccess = "true" Then
                        ' Update existing record without modifying Status and Approval Progress
                        communityHeadUpdate = "UPDATE " & strTable & " SET " &
                          "[Vendor ID] = @VendorID, " &
                          "[Invoice Number] = @InvoiceNumber, " &
                          "[Invoice Date] = @InvoiceDate, " &
                          "[Responsibility Center] = @ResponsibilityCenterID, " &
                          "Total = @Total, " &
                          "[Requested By] = @RequestedBy, " &
                          "[Modify By] = @ModifiedBy, " &
                          "[Modify Date] = GETDATE(), " &
                          "Credit = @Credit, " &
                          "EWT = @EWT, " &
                          "[Withheld Amount] = @WithheldAmount, " &
                          "[Vat-Total] = @VatTotal, " &
                          "Discounts = @Discounts, " &
                          "[Employee ID] = @EmployeeID, " &
                          "[Funds ID] = @FundsID, " &
                          "[Fiscal Year ID] = @FiscalYearID, " &
                          "[Project ID] = @ProjectID, " &
                          "Debit = @Debit, " &
                          "[Travel Link] = @TravelLink, " &
                          "[Customer ID] = @CustomerIDt " &
                          "WHERE [ID] = @ID"

                        communityHeaderParametersUpdate = {
        New SqlParameter("@VendorID", If(String.IsNullOrEmpty(vendorIDOB), DBNull.Value, vendorIDOB)),
        New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
        New SqlParameter("@InvoiceDate", dtpDate.Value),
        New SqlParameter("@ResponsibilityCenterID", funGetID("Name", "Department", cbxResponsibility, transaction)),
        New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@RequestedBy", userEmployeeID),
        New SqlParameter("@ModifiedBy", strUser),
        New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@EWT", EWTtotal),
        New SqlParameter("@WithheldAmount", wtxTotal),
        New SqlParameter("@VatTotal", vatTotal),
        New SqlParameter("@Discounts", discountTotal),
        New SqlParameter("@EmployeeID", If(String.IsNullOrEmpty(EmployeeIDPayee), DBNull.Value, EmployeeIDPayee)),
        New SqlParameter("@FundsID", funGetID("Name", "Funds", cbxFunds, transaction)),
        New SqlParameter("@FiscalYearID", funGetID("Name", "Fiscal Year", ComboBox2, transaction)),
        New SqlParameter("@ProjectID", funGetID("Title", "Project", ComboBox3, transaction)),
        New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@TravelLink", If(travelID Is Nothing, DBNull.Value, travelID)),
        New SqlParameter("@CustomerIDt", If(String.IsNullOrEmpty(customerIDt), DBNull.Value, customerIDt)),
        New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
    }
                    Else
                        ' Update existing record with Status and Approval Progress
                        communityHeadUpdate = "UPDATE " & strTable & " SET " &
                          "[Vendor ID] = @VendorID, " &
                          "[Invoice Number] = @InvoiceNumber, " &
                          "[Invoice Date] = @InvoiceDate, " &
                          "[Responsibility Center] = @ResponsibilityCenterID, " &
                          "Total = @Total, " &
                          "[Requested By] = @RequestedBy, " &
                          "[Modify By] = @ModifiedBy, " &
                          "[Modify Date] = GETDATE(), " &
                          "Credit = @Credit, " &
                          "EWT = @EWT, " &
                          "[Withheld Amount] = @WithheldAmount, " &
                          "[Vat-Total] = @VatTotal, " &
                          "Discounts = @Discounts, " &
                          "[Employee ID] = @EmployeeID, " &
                          "[Funds ID] = @FundsID, " &
                          "[Fiscal Year ID] = @FiscalYearID, " &
                          "[Project ID] = @ProjectID, " &
                          "Debit = @Debit, " &
                          "Status = @Status, " &
                          "[Approval Progress] = @ApprovalProgress, " &
                          "[Travel Link] = @TravelLink, " &
                          "[Customer ID] = @CustomerIDt " &
                          "WHERE [ID] = @ID"

                        communityHeaderParametersUpdate = {
        New SqlParameter("@VendorID", If(String.IsNullOrEmpty(vendorIDOB), DBNull.Value, vendorIDOB)),
        New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
        New SqlParameter("@InvoiceDate", dtpDate.Value),
        New SqlParameter("@ResponsibilityCenterID", funGetID("Name", "Department", cbxResponsibility, transaction)),
        New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@RequestedBy", userEmployeeID),
        New SqlParameter("@ModifiedBy", strUser),
        New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@EWT", EWTtotal),
        New SqlParameter("@WithheldAmount", wtxTotal),
        New SqlParameter("@VatTotal", vatTotal),
        New SqlParameter("@Discounts", discountTotal),
        New SqlParameter("@EmployeeID", If(String.IsNullOrEmpty(EmployeeIDPayee), DBNull.Value, EmployeeIDPayee)),
        New SqlParameter("@FundsID", funGetID("Name", "Funds", cbxFunds, transaction)),
        New SqlParameter("@FiscalYearID", funGetID("Name", "Fiscal Year", ComboBox2, transaction)),
        New SqlParameter("@ProjectID", funGetID("Title", "Project", ComboBox3, transaction)),
        New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@Status", "Requested"),
        New SqlParameter("@ApprovalProgress", 0),
        New SqlParameter("@TravelLink", If(travelID Is Nothing, DBNull.Value, travelID)),
        New SqlParameter("@CustomerIDt", If(String.IsNullOrEmpty(customerIDt), DBNull.Value, customerIDt)),
        New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
    }
                    End If


                    refID = dgList.Item("Link ID", dgList.CurrentRow.Index).Value






                    mayoraccess = "false"








                    '                    ' Update existing record
                    '                    refID = varLink
                    '                    Dim communityHeadUpdate As String = "UPDATE " & strTable & " SET " &
                    '                                    "[Vendor ID] = @VendorID, " &
                    '                                    "[Invoice Number] = @InvoiceNumber, " &
                    '                                    "[Invoice Date] = @InvoiceDate, " &
                    '                                    "[Responsibility Center] = @ResponsibilityCenterID, " &
                    '                                    "Total = @Total, " &
                    '                                    "[Requested By] = @RequestedBy, " &
                    '                                    "[Modify By] = @ModifiedBy, " &
                    '                                    "[Modify Date] = GETDATE(), " &
                    '                                    "Credit = @Credit, " &
                    '                                    "EWT = @EWT, " &
                    '                                    "[Withheld Amount] = @WithheldAmount, " &
                    '                                    "[Vat-Total] = @VatTotal, " &
                    '                                    "Discounts = @Discounts, " &
                    '                                    "[Employee ID] = @EmployeeID, " &
                    '                                    "[Funds ID] = @FundsID, " &
                    '                                    "[Fiscal Year ID] = @FiscalYearID, " &
                    '                                    "[Project ID] = @ProjectID, " &
                    '                                    "Debit = @Debit, " &
                    '                                    "Status = @Status, " &
                    '                                    "[Approval Progress] = @ApprovalProgress, " &
                    '                                    "[Travel Link] = @TravelLink, " &
                    '                                    "[Customer ID] = @CustomerIDt " &
                    '                                    "WHERE [ID] = @ID"

                    '                    Dim communityHeaderParametersUpdate As SqlParameter() = {
                    '    New SqlParameter("@VendorID", If(String.IsNullOrEmpty(vendorIDOB), DBNull.Value, vendorIDOB)),
                    '    New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
                    '    New SqlParameter("@InvoiceDate", dtpDate.Value),
                    '    New SqlParameter("@ResponsibilityCenterID", funGetID("Name", "Department", cbxResponsibility, transaction)),
                    '    New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
                    '    New SqlParameter("@RequestedBy", userEmployeeID),
                    '    New SqlParameter("@ModifiedBy", strUser),
                    '    New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
                    '    New SqlParameter("@EWT", EWTtotal),
                    '    New SqlParameter("@WithheldAmount", wtxTotal),
                    '    New SqlParameter("@VatTotal", vatTotal),
                    '    New SqlParameter("@Discounts", discountTotal),
                    '    New SqlParameter("@EmployeeID", If(String.IsNullOrEmpty(EmployeeIDPayee), DBNull.Value, EmployeeIDPayee)),
                    '    New SqlParameter("@FundsID", funGetID("Name", "Funds", cbxFunds, transaction)),
                    '    New SqlParameter("@FiscalYearID", funGetID("Name", "Fiscal Year", ComboBox2, transaction)),
                    '    New SqlParameter("@ProjectID", funGetID("Title", "Project", ComboBox3, transaction)),
                    '    New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
                    '    New SqlParameter("@Status", "Requested"),
                    '    New SqlParameter("@ApprovalProgress", 0),
                    '    New SqlParameter("@TravelLink", If(travelID Is Nothing, DBNull.Value, travelID)),
                    '        New SqlParameter("@CustomerIDt", If(String.IsNullOrEmpty(customerIDt), DBNull.Value, customerIDt)),
                    '    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
                    '}

                    transactionLog.AppendLine("Executing UPDATE " & strTable)
                    For Each param As SqlParameter In communityHeaderParametersUpdate
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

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
                                              "[EWT Rate], [Retention],[Retention Rate], Discounts, [Discount Rate], [Amount Due], [Price Vat Exclusive], Remarks, FPP, Discounted, " &
                                              "[Invoice Number], [Normal Balance], Vatable) " &
                                              "VALUES (@UniqueID, @LinkID, @ItemID, @ChargeAccountID, @Quantity, @ItemUnitID, @UnitPrice, @TaxCodeID, " &
                                              "@TaxName, @TaxRate, @SubTotalVatEx, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @VatTotal, @EWT, " &
                                              "@WithheldAmount, @SubTotal, @EWTRate, 0, 0, @Discounts, @DiscountRate, @AmountDue, @PriceVatEx, @Remarks, " &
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
    New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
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
                Dim chargeAccountSums As New Dictionary(Of String, Decimal)

                ' Get the summation of Sub tota per charge account
                For Each budgetRow As DataGridViewRow In dgvSearchFields.Rows
                    If Not budgetRow.IsNewRow Then
                        Dim chargeAccountIDs As String = budgetRow.Cells("Charge Account ID").Value.ToString()
                        Dim subTotal As Decimal = Decimal.Parse(budgetRow.Cells("Sub-Total").Value.ToString())

                        ' Add the Sub-Total to the corresponding Charge Account ID sum
                        If chargeAccountSums.ContainsKey(chargeAccountIDs) Then
                            chargeAccountSums(chargeAccountIDs) += subTotal
                        Else
                            chargeAccountSums.Add(chargeAccountIDs, subTotal)
                        End If
                    End If
                Next


                If varStatus = "Posted" Then
                    For Each chargeAccountID As String In chargeAccountSums.Keys

                        Dim updatedReleased As Decimal = getTotalBudgetAllotmentBalance(transaction, chargeAccountID) - chargeAccountSums(chargeAccountID)
                        Dim updateCommandReleased As String = "UPDATE [Budget] SET [Charged Allotment] = @AllotmentBalance WHERE [ID] = @ID"

                        Dim transactionupdateParametersReleased As SqlParameter() = {
    New SqlParameter("@ID", chargeAccountID),
    New SqlParameter("@AllotmentBalance", updatedReleased)
}
                        'Execute the Release update
                        transactionLog.AppendLine("Update the Allotment Balance  " & "Budget")
                        For Each param As SqlParameter In transactionupdateParametersReleased
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(updateCommandReleased, transactionupdateParametersReleased, transaction) Then
                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                        End If

                        'update Charges: Add the incurred cost of the item minus tax to Charges
                        Dim updatedCharges As Decimal = getTotalBudgetCharges(transaction, chargeAccountID) + chargeAccountSums(chargeAccountID)
                        Dim updateCommandCharges As String = "Update Budget SET Charges = @Charges WHERE ID = @ID"
                        Dim transactionupdateParametersCharges As SqlParameter() = {
                        New SqlParameter("@ID", chargeAccountID),
                        New SqlParameter("@Charges", updatedCharges)
                        }
                        transactionLog.AppendLine("Update the Charges Balance  " & "Budget")
                        For Each param As SqlParameter In transactionupdateParametersCharges
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        'Execute the Charges update
                        If Not funExecuteNoneQueryTransaction(updateCommandCharges, transactionupdateParametersCharges, transaction) Then
                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                        End If
                    Next
                Else
                    For Each chargeAccountID As String In chargeAccountSums.Keys
                        'get Currenct encumbrance'
                        Dim currentPreEncumbrance As Decimal = getTotalBudget(transaction, chargeAccountID)

                        ' add current to update
                        Dim updatedPreEncumbrance As Decimal = currentPreEncumbrance + chargeAccountSums(chargeAccountID)

                        Dim budgetUpdateCommand As String = "UPDATE Budget SET PreEncumbrance = @preEncumbrance WHERE ID = @ID"
                        Dim transactionBudgetParameters As SqlParameter() = {
            New SqlParameter("@ID", chargeAccountID),
            New SqlParameter("@preEncumbrance", updatedPreEncumbrance)
        }
                        transactionLog.AppendLine("Executing UPDATE budgetencumbrance " & "Budget")
                        For Each param As SqlParameter In transactionBudgetParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        ' Execute the update query for each Charge Account ID
                        If Not funExecuteNoneQueryTransaction(budgetUpdateCommand, transactionBudgetParameters, transaction) Then
                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                        End If

                        'Dim updatedReleased As Decimal = getTotalBudgetAllotmentBalance(transaction, chargeAccountID) - chargeAccountSums(chargeAccountID)
                        'Dim updateCommandReleased As String = "Update Budget SET [Allotment Balance] = @Released WHERE ID = @ID"
                        'Dim transactionupdateParametersReleased As SqlParameter() = {
                        '    New SqlParameter("@ID", chargeAccountID),
                        '    New SqlParameter("@Released", updatedReleased)}
                        ''Execute the Release update
                        'If Not funExecuteNoneQueryTransaction(updateCommandReleased, transactionupdateParametersReleased, transaction) Then
                        '    Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                        'End If
                    Next

                End If
                ' update per each budget id in database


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
                    transactionLog.AppendLine("Executing insert attachment " & "Attachment")
                    For Each param As SqlParameter In attachmentParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                        Throw New Exception("Failed to insert into Attachment table.")
                    End If
                Next

                txtVendor.ReadOnly = True
                TxtAddress.ReadOnly = True

                ' Commit the transaction
                transaction.Commit()
                connectionSQL.Close()

                funAuditTrailPlus("Obligation Request", "sorted in script", transactionLog.ToString(), "")
                subformLoad()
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


    Private Sub btnTravel_Click(sender As Object, e As EventArgs) Handles btnTravel.Click
        Select Case btnTravel.Text
            Case "&Link Travel"
                MessageBox.Show("This would link the Travel Order Attachments to Obligation Request", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                dialogPayable.condition = "Travel Order"
                dialogPayable.BringToFront()
                dialogPayable.ShowDialog()
            Case "Remove Link"
                For Each rowID As Integer In addedRowIDs
                    Dim row As DataRow = dtAttachments.Rows.Find(rowID) ' Find row by ID
                    If row IsNot Nothing Then
                        dtAttachments.Rows.Remove(row) ' Remove the row
                        lblTravelLink.Visible = False
                    End If
                Next
                addedRowIDs.Clear() ' Clear the set of tracked IDs
                btnTravel.ForeColor = Color.Black
                btnTravel.Text = "&Link Travel"
                travelID = ""
        End Select
    End Sub

    Public Sub getAttachmentFromTravelOrder()
        For Each row As DataRow In dialogPayable.dtAttachmentList.Rows
            dtAttachments.Rows.Add(row.ItemArray) ' Add the row
            addedRowIDs.Add(CInt(row("ID"))) ' Track the ID of the added row
        Next
    End Sub


    Private Function getTotalBudget(transaction As SqlTransaction, ID As String) As Decimal
        Dim strBudget As String = "Select [PreEncumbrance] From Budget Where Active = 1 AND [ID] = " & ID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Budget : Check if Budget Exist or else Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Function getTotalBudgetEncumbrance(transaction As SqlTransaction, ID As String) As Decimal
        Dim strBudget As String = "Select [Encumbrance] From Budget Where Active = 1 AND [ID] = " & ID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Budget : Check if Budget Exist or else Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Sub btnVendor_Click(sender As Object, e As EventArgs) Handles btnVendor.Click
        dialogPayable.condition = "Department"
        dialogPayable.strForm = "Obligation"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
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
                Dim uneditablePart As String = $"{currentYear}-{currentMonth}-{formattedCurrentNumber}-{userDepartmentCode}"

                ' Set the mask for the format and prevent modification of uneditable part
                txtDisplay.Mask = "000-0000-00-0000-00"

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
            varDept = vendorID
            cbxResponsibility.Text = dt(0)("Name").ToString()
        End If
    End Sub


    Public Sub SelectRowByID(targetID As String)
        For Each row As DataGridViewRow In dgList.Rows
            ' Check if the cell value in the "ID" column matches the targetID
            If row.Cells("Invoice Number").Value.ToString() = targetID Then
                ' Set the current cell to the first cell in the matching row to select it
                dgList.CurrentCell = row.Cells("Invoice Number")
                row.Selected = True
                Exit Sub ' Exit the loop once the row is found and selected
            End If
        Next
    End Sub


    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("AP AR").Visible = False
            .Columns("Requested By").Visible = False
            .Columns("Vendor ID").Visible = False
            .Columns("Resp Center ID").Visible = False
            .Columns("Credit").Visible = False
            .Columns("Debit").Visible = False
            .Columns("Employee ID").Visible = False

            .Columns("Fiscal Year").Visible = False
            .Columns("Project").Visible = False
            .Columns("Customer ID").Visible = False
            .Columns("Approval Progress").Visible = False
            .Columns("Approval Version").Visible = False
            .Columns("Travel Link").Visible = False
            .Columns("Funds").Visible = False

            .Columns("Status").Width = 200
            .Columns("Invoice Date").Width = 110
            .Columns("Invoice Number").Width = 150
            .Columns("Responsibility Center").Width = 250
            .Columns("Total").Width = 150
            .Columns("Payee").Width = 250

            AddHandler .CellPainting, AddressOf dgList_CellPainting
        End With
    End Sub
    Private Sub dgList_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        ' Check if the cell is in the "Status" column
        If e.ColumnIndex >= 0 AndAlso dgList.Columns(e.ColumnIndex).Name = "Status" AndAlso e.RowIndex >= 0 Then
            Dim cellText As String = e.Value?.ToString()

            ' Exit if cellText is empty or not relevant
            If String.IsNullOrEmpty(cellText) Then Return

            ' Split the status text
            Dim parts() As String = cellText.Split(New String() {", "}, StringSplitOptions.None)

            ' Define colors
            Dim postedColor As Color = Color.Green
            Dim cancelledColor As Color = Color.Black
            Dim pendingColor As Color = Color.Orange
            Dim chequePendingColor As Color = Color.Orange
            Dim chequeRejectedColor As Color = Color.Red
            Dim rejectedColor As Color = Color.Red
            Dim textColor As Color = Color.White

            ' Measure line height dynamically
            Dim lineHeight As Integer = TextRenderer.MeasureText("Sample", e.CellStyle.Font).Height + 2

            ' Adjust row height to fit all lines
            Dim totalHeight As Integer = (parts.Length * lineHeight) + 4
            If dgList.Rows(e.RowIndex).Height < totalHeight Then
                dgList.Rows(e.RowIndex).Height = totalHeight
            End If

            ' Start painting the cell background
            e.PaintBackground(e.CellBounds, True)

            ' Initialize variables for text drawing
            Dim textX As Integer = e.CellBounds.Left + 4 ' Padding from the left
            Dim textY As Integer = e.CellBounds.Top + 2 ' Padding from the top

            Using postedBrush As New SolidBrush(postedColor), pendingBrush As New SolidBrush(pendingColor), cancelledBrush As New SolidBrush(cancelledColor),
              chequePendingBrush As New SolidBrush(chequePendingColor), chequeRejectedBrush As New SolidBrush(chequeRejectedColor),
              rejectedBrush As New SolidBrush(rejectedColor), textBrush As New SolidBrush(textColor)

                For Each part As String In parts
                    ' Choose background color based on the part text
                    Dim bgBrush As SolidBrush

                    If part.Contains("Posted") AndAlso Not part.Contains("Cheque") Then
                        bgBrush = postedBrush
                    ElseIf part.Contains("for Claiming") Then
                        bgBrush = postedBrush
                    ElseIf part.Contains("Rejected") OrElse part.Contains("Disbursement Rejected") Then
                        bgBrush = rejectedBrush
                    ElseIf part.Contains("Cheque Pending") Then
                        bgBrush = chequePendingBrush
                    ElseIf part.Contains("Cheque Requested") Then
                        bgBrush = pendingBrush
                    ElseIf part.Contains("Cheque Rejected") Then
                        bgBrush = chequeRejectedBrush
                    ElseIf part.Contains("Cancelled") Then
                        bgBrush = cancelledBrush
                    Else
                        bgBrush = pendingBrush
                    End If

                    ' Measure the text width
                    Dim textSize As Size = TextRenderer.MeasureText(part, e.CellStyle.Font)

                    ' Draw background rectangle for the text only
                    e.Graphics.FillRectangle(bgBrush, textX, textY, textSize.Width, lineHeight)

                    ' Draw the text in white on top of the colored background
                    e.Graphics.DrawString(part, e.CellStyle.Font, textBrush, textX, textY)

                    ' Move the Y position for the next line
                    textY += lineHeight
                Next
            End Using

            ' Indicate that the cell has been custom painted
            e.Handled = True
        End If
    End Sub


    Public Sub LoadCommunityTaxCertificateVendor(vendorID As Integer)
        strSQL = "Select a.Name, a.StreetAddress, b.Name as 'Barangay', c.Name As 'Municipality', d.Name As 'Region', a.ZIPCode " &
             "From Vendor As a " &
             "left Join Barangay as b on a.BarangayID = b.ID " &
             "left Join Municipality as c on a.MunicipalityID = c.Code " &
             "left Join Region as d on a.RegionID = d.Code " &
             "Where a.Active = 1 And a.ID = @ID "

        Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", vendorID)
    }
        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then
            txtVendor.Text = dt(0)("Name").ToString()
            EmployeeIDPayee = ""
            customerIDt = ""
            Dim fullAddress As String = dt(0)("StreetAddress").ToString() & ", " &
                                    dt(0)("Barangay").ToString() & ", " &
                                    dt(0)("Municipality").ToString() & ", " &
                                    dt(0)("Region").ToString() & " " &
                                    dt(0)("ZIPCode").ToString()


            TxtAddress.Text = fullAddress

            If isSelectedFromPayee = "True" Then
                txtVendor.ReadOnly = True
                TxtAddress.ReadOnly = True
            End If
        End If




    End Sub

    Private Sub cbxFunds_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxFunds.SelectedIndexChanged



        ''
        ''
        ''Passi
        ''
        ''
        ''

        'Dim transaction As SqlTransaction = Nothing
        'connectionSQL.Open()
        'transaction = connectionSQL.BeginTransaction()
        'Dim fundCode As String = funGetCode("Name", "Funds", cbxFunds, transaction)
        'Dim currentYYMM As String = DateTime.Now.ToString("MM-yy")
        'Dim currentNumber As String = funGetCurrentNumber(transaction)


        'Dim newInvoiceNumber As String = String.Format("{0}-{1}-{2}", currentNumber, currentYYMM, fundCode)

        'connectionSQL.Close()
        'txtInvoiceNumber.Text = newInvoiceNumber








        ''
        ''
        '' For Duenas
        ''
        ''






        ''Dim transaction As SqlTransaction = Nothing
        ''connectionSQL.Open()
        ''transaction = connectionSQL.BeginTransaction()
        ''Dim fundCode As String = funGetCode("Name", "Funds", cbxFunds, transaction)
        ''Dim currentYYMM As String = DateTime.Now.ToString("yyMM")
        ''Dim currentNumber As String = funGetCurrentNumber(transaction)


        ''Dim newInvoiceNumber As String = String.Format("{0}-{1}-{2}", fundCode, currentYYMM, currentNumber)

        ''connectionSQL.Close()
        ''txtInvoiceNumber.Text = newInvoiceNumber






    End Sub
    ' Pass the current instance of frmObligation to dialogItem
    Private Sub btnAddSearchField_Click(sender As Object, e As EventArgs) Handles btnAddSearchField.Click
        ' Check if the ComboBox values are empty
        If String.IsNullOrWhiteSpace(cbxFunds.Text) OrElse
           String.IsNullOrWhiteSpace(ComboBox2.Text) OrElse
           String.IsNullOrWhiteSpace(ComboBox3.Text) Then

            ' Show a message box if any of the fields are empty
            MessageBox.Show("Please fill Fiscal Year, Fund, and Project fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            ' Pass the parent form and open dialogItem
            dialogItem.SetParentForm(Me)
            dialogItem.BringToFront()
            dialogItem.ShowDialog()
        End If
    End Sub

    Private Sub menuAdd_Click(sender As Object, e As EventArgs) Handles menuAdd.Click
        ' Check if the ComboBox values are empty
        If String.IsNullOrWhiteSpace(cbxFunds.Text) OrElse
           String.IsNullOrWhiteSpace(ComboBox2.Text) OrElse
           String.IsNullOrWhiteSpace(ComboBox3.Text) Then

            ' Show a message box if any of the fields are empty
            MessageBox.Show("Please fill Fiscal Year, Fund, and Project fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            ' Pass the parent form and open dialogItem
            dialogItem.SetParentForm(Me)
            dialogItem.BringToFront()
            dialogItem.ShowDialog()
        End If
    End Sub

    Private Sub dgSearchFields_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles dgvSearchFields.RowsAdded
        'add warning here
        calculateTotal()
        If dgvSearchFields.RowCount > 0 Then
            cbxResponsibility.Enabled = False
            ComboBox2.Enabled = False
            ComboBox3.Enabled = False
            cbxFunds.Enabled = False
        Else
            cbxResponsibility.Enabled = True
            ComboBox2.Enabled = True
            ComboBox3.Enabled = True
            cbxFunds.Enabled = True

        End If

    End Sub



    Private Sub dgSearchFields_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles dgvSearchFields.RowsRemoved
        'add warning here
        calculateTotal()
        If dgvSearchFields.RowCount > 0 Then
            cbxResponsibility.Enabled = False
            ComboBox2.Enabled = False
            ComboBox3.Enabled = False
            cbxFunds.Enabled = False
        Else
            cbxResponsibility.Enabled = True
            ComboBox2.Enabled = True
            ComboBox3.Enabled = True
            cbxFunds.Enabled = True

        End If
    End Sub

    Private Sub calculateTotal()
        Dim sum As Decimal = 0
        Dim ewt As Decimal = 0
        Dim wtx As Decimal = 0
        Dim discount As Decimal = 0
        Dim vat As Decimal = 0

        ' Loop through each row in the DataGridView to sum up the "Sub-Total" column
        For Each row As DataGridViewRow In dgvSearchFields.Rows
            ' Check if the "Sub-Total" cell is not null or empty
            If Not IsDBNull(row.Cells("Sub-Total").Value) AndAlso row.Cells("Sub-Total").Value IsNot Nothing Then
                ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                sum += Convert.ToDecimal(row.Cells("Sub-Total").Value)
            End If
            If Not IsDBNull(row.Cells("EWT").Value) AndAlso row.Cells("EWT").Value IsNot Nothing Then
                ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                ewt += Convert.ToDecimal(row.Cells("EWT").Value)
            End If
            If Not IsDBNull(row.Cells("Withheld Amount").Value) AndAlso row.Cells("Withheld Amount").Value IsNot Nothing Then
                ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                wtx += Convert.ToDecimal(row.Cells("Withheld Amount").Value)
            End If
            If Not IsDBNull(row.Cells("Discounts").Value) AndAlso row.Cells("Discounts").Value IsNot Nothing Then
                ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                discount += Convert.ToDecimal(row.Cells("Discounts").Value)
            End If
            If Not IsDBNull(row.Cells("Vat-Total").Value) AndAlso row.Cells("Vat-Total").Value IsNot Nothing Then
                ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                vat += Convert.ToDecimal(row.Cells("Vat-Total").Value)
            End If
        Next

        ' Display the sum somewhere, such as in a label or a text box
        EWTtotal = ewt
        wtxTotal = wtx
        discountTotal = discount
        vatTotal = vat

        txtTotal.Text = sum.ToString("N2")
    End Sub



    Public Function UpdateBudget(selectedValue As String) As Decimal

        Static dontShowWarning As Boolean = False

        Try
            Dim parameters() As SqlParameter
            Dim strString As String = "Select a.Released From Budget As a " &
                                  "Where a.Active = 1 And a.ID = @ID "

            parameters = {
            New SqlParameter("@ID", selectedValue)
        }

            Dim dtReleaseAmount As DataTable = funExecuteQueryImage(strString, parameters)
            Dim releaseAmount As Decimal = dtReleaseAmount.Rows(0)("Released")
            Dim sums As Tuple(Of Decimal, Decimal) = calculatebyChargeAccount(selectedValue)
            Dim grandTotal As Decimal = sums.Item1
            Dim chargeTotal As Decimal = sums.Item2
            dialogItem.varGrandTotal = grandTotal
            Dim result As Decimal = releaseAmount - chargeTotal


            txtChargeBalance.Text = result.ToString("N2")
            txtChargeTotal.Text = chargeTotal.ToString("N2")


            If result < 0 AndAlso Not dontShowWarning Then

                Dim warningDialog As New frmWarningMessage("Warning: The Account balance is negative. There is not enough budget to cover the total charges.")
                If warningDialog.ShowDialog() = DialogResult.OK Then

                    dontShowWarning = warningDialog.DontShowAgain
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Sub SelectPayeeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SelectPayeeToolStripMenuItem.Click
        dialogPayees.strForm = "Obligation"
        dialogPayees.BringToFront()
        dialogPayees.ShowDialog()
    End Sub

    Private Sub txtVendor_Leave(sender As Object, e As EventArgs) Handles txtVendor.Leave
        If isSelectedFromPayee = "false" Then
            Dim dt As DataTable = funExecuteQuery("SELECT [Street Address] FROM Customer WHERE Name = N'" & funReplace(txtVendor.Text) & "' AND Active = 1")
            If dt.Rows.Count > 0 Then
                TxtAddress.Text = dt.Rows(0)("Street Address").ToString()
            Else
                TxtAddress.Clear()
            End If
        End If
    End Sub


    Public Function calculatebyChargeAccount(selectedValue As String) As Tuple(Of Decimal, Decimal)
        Dim chargeTotal As Decimal = 0
        Dim grandTotal As Decimal = 0
        Try
            For Each row As DataRow In dtItemList.Rows
                If row.RowState <> DataRowState.Deleted Then
                    Dim subTotal As Decimal = Convert.ToDecimal(row("Sub-Total"))
                    grandTotal += subTotal
                    If row("Charge Account ID").ToString() = selectedValue Then
                        chargeTotal += subTotal
                    End If
                End If
            Next

        Catch ex As Exception

        End Try
        Return Tuple.Create(grandTotal, chargeTotal)
    End Function
    Private Sub frmObligation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting
        AddHandler dgvSearchFields.CellFormatting, AddressOf dgvSearchFields_CellFormatting

        isSelectedFromPayee = "false"

        SetPanelBackgroundImages()
        Top = 0
        Left = 0
        subComboBoxLoadDepartment("Name", "Department", cbxResponsibility)
        subComboBoxLoadDepartmentFilter("Name", "Department", ComboBox1)
        subComboBoxLoadNew("Name", "Fiscal Year", ComboBox2)
        subComboBoxLoadNew("Title", "Project", ComboBox3)

        HideApprovalButtons()
        btnPrint.Visible = False
        btnCafoa.Visible = False
        btnDelete.Visible = False
        subformLoad()
        dgList.ForeColor = Color.Black
        dgvAttachment.ForeColor = Color.Black
        dgvSearchFields.ForeColor = Color.Black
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
    Private Sub dgvSearchFields_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvSearchFields.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgvSearchFields.Columns(e.ColumnIndex).Name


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

        If Panel30 IsNot Nothing Then
            Panel30.BackgroundImage = resourcesManager.activeBackground
            Panel30.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If gbList IsNot Nothing Then
            gbList.BackgroundImage = resourcesManager.activeBackground
            gbList.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        If {1, 2, 3, 4, 18}.Contains(userDepartmentID) Then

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


            strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1 and ID = " & userDepartmentID & " "

            dt = funExecuteQuery(strSQL)

            cbxParam.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                Next
                cbxParam.SelectedIndex = 0
            End If


            'cbxParam.Items.Clear()
            'cbxParam.Items.Add(("General Fund") & "")
        End If

    End Sub
    Private Sub subformLoad()
        btnPrint.Visible = False
        btnCafoa.Visible = False
        'btnvoucher.Visible = False

        subComboBoxLoad("Name", "Department", cbxResponsibility)
        subComboBoxLoadNew("Name", "Funds", cbxFunds)

        subDataGridViewLoad()
        subArrangeGrid()
        transactionDataGridView()
        arrangeGridwithCharge()
        dgAttachmentListPopulate()
        hideButtons()
        boolAdd = True
        txtInvoiceNumber.ReadOnly = True
        gbList.Enabled = True
        Panel30.Enabled = True


        btnEdit.Enabled = False

    End Sub
    Private Sub subComboBoxLoadNew(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next


        End If
    End Sub
    Private Sub subComboBoxLoadDepartment(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.Items.Add("All Departments")
            cbxParam.SelectedIndex = 0

        End If
    End Sub


    Private Sub subComboBoxLoadDepartmentFilter(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        If {1, 2, 3, 4, 18}.Contains(userDepartmentID) Then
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
        Else
            strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1 and ID = " & userDepartmentID & ""

            dt = funExecuteQuery(strSQL)

            cbxParam.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                Next
                cbxParam.SelectedIndex = 0

            End If
        End If

    End Sub

    Private Sub subDataGridViewLoad()
        If {1, 2, 3, 4, 18}.Contains(userDepartmentID) Then
            ComboBox1.Visible = True ' Show ComboBox2 if the department is one of 1, 2, 3, or 4
        Else
            ComboBox1.Visible = False ' Hide ComboBox2 if the department is not in the list
        End If
        Dim additionalWhereCondition As String = ""
        If ComboBox1.Visible Then
            ' Make sure SelectedItem is not Nothing
            If ComboBox1.SelectedItem IsNot Nothing Then
                If ComboBox1.SelectedItem.ToString() = "All Departments" Then
                    additionalWhereCondition = "" ' Remove department condition if "All Departments" is selected
                Else
                    additionalWhereCondition = $"AND d.Name = @DeptName" ' Use department name for filter
                End If
            End If
        ElseIf Not {1, 2, 3, 4, 18}.Contains(userDepartmentID) Then
            additionalWhereCondition = $"AND a.[Responsibility Center] = @deptID" ' Apply department condition based on userDepartmentID
        End If


        Dim parameters() As SqlParameter


        '        strSQL = $"SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Requested By], a.[Invoice Date], 
        '            a.[Vendor ID], a.[Invoice Number], a.[Responsibility Center] AS [Resp Center ID], d.[Name] as [Responsibility Center],  
        '            a.[Total], a.Credit, a.Debit, a.[Employee ID], a.[Approval Progress], b.Name As 'Funds', a.[Approval Version], a.[Travel Link], e.Name As [Fiscal Year], f.Title As [Project], a.[Customer ID],
        'CASE
        '			WHEN NOT a.[Vendor ID] is NULL
        '			THEN j.Name
        '			WHEN NOT a.[Employee ID] is NULL
        '			THEN CONCAT(k.[First Name], ' ', LEFT(k.[Middle Name], 1), '. ', k.[Last Name])
        '			WHEN NOT a.[Customer ID] is NULL
        '			THEN
        '				CASE
        '					WHEN NOT g.Name is NULL
        '					THEN g.Name
        '					ELSE CONCAT(g.[First Name], ' ', LEFT(g.[Middle Name], 1), '. ', g.[Last Name])
        '					END
        '			ELSE 'Error Payee'
        '			END AS Payee,
        'i.Name as Particulars
        '            FROM [Transaction Table] AS a 
        '            Inner Join Funds as b on a.[Funds ID] = b.ID 
        '            Inner Join Employee as c on a.[Requested By] = c.ID 
        '            Inner Join Department as d on a.[Responsibility Center] = d.ID 
        '            Inner Join [Fiscal Year] as e on a.[Fiscal Year ID] = e.ID
        '            Inner Join [Project] as f On a.[Project ID] = f.ID
        'left join Customer as g on a.[Customer ID] = g.ID
        'left JOIN [Transaction Items] as h ON a.[Link ID] = h.[Link ID]
        '	left JOIN Item as i ON h.[Item ID] = i.ID
        '	left JOIN Vendor AS j ON a.[Vendor ID] = j.ID
        '	left JOIN Employee AS k ON a.[Employee ID] = k.ID
        '            WHERE a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%' 
        '                {additionalWhereCondition}
        '            Order By a.[Created Date] Desc"
        strSQL = $"SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Requested By], a.[Invoice Date], 
            a.[Vendor ID], a.[Invoice Number], a.[Responsibility Center] AS [Resp Center ID], d.[Name] as [Responsibility Center],  
            a.[Total], a.Credit, a.Debit, a.[Employee ID], a.[Approval Progress], b.Name As 'Funds', a.[Approval Version], a.[Travel Link], e.Name As [Fiscal Year], f.Title As [Project], a.[Customer ID],
CASE
			WHEN NOT a.[Vendor ID] is NULL
			THEN j.Name
			WHEN NOT a.[Employee ID] is NULL
			THEN CONCAT(k.[First Name], ' ', LEFT(k.[Middle Name], 1), '. ', k.[Last Name])
			WHEN NOT a.[Customer ID] is NULL
			THEN
				CASE
					WHEN NOT g.Name is NULL
					THEN g.Name
					ELSE CONCAT(g.[First Name], ' ', LEFT(g.[Middle Name], 1), '. ', g.[Last Name])
					END
			ELSE 'Error Payee'
			END AS Payee
            FROM [Transaction Table] AS a 
            Inner Join Funds as b on a.[Funds ID] = b.ID 
            Inner Join Employee as c on a.[Requested By] = c.ID 
            Inner Join Department as d on a.[Responsibility Center] = d.ID 
            Inner Join [Fiscal Year] as e on a.[Fiscal Year ID] = e.ID
            Inner Join [Project] as f On a.[Project ID] = f.ID
	left join Customer as g on a.[Customer ID] = g.ID
	left JOIN Vendor AS j ON a.[Vendor ID] = j.ID
	left JOIN Employee AS k ON a.[Employee ID] = k.ID
            WHERE a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%' 
                {additionalWhereCondition}
            ORDER BY 
    CASE 
        WHEN a.Status = 'Requested' THEN 1
        WHEN a.Status LIKE 'Posted%' THEN 2
        WHEN a.Status = 'Rejected' THEN 3
        WHEN a.Status LIKE 'Cancelled%' THEN 4
        ELSE 5
    END,
    a.[Created Date] DESC"



        If {1, 2, 3, 4, 18}.Contains(userDepartmentID) Then
            ' If ComboBox2 is visible and a department is selected (other than "All Departments")
            If ComboBox1.Visible AndAlso ComboBox1.SelectedItem.ToString() <> "All Departments" Then
                parameters = New SqlParameter() {New SqlParameter("@condition", "Obligation Request"), New SqlParameter("@DeptName", ComboBox1.Text)} ' Use DeptName from ComboBox2
            ElseIf ComboBox1.Visible AndAlso ComboBox1.SelectedItem.ToString() = "All Departments" Then
                parameters = New SqlParameter() {New SqlParameter("@condition", "Obligation Request")} ' Use DeptName from ComboBox2


            End If

        Else
            ' If the userDepartmentID is not in {1, 2, 3, 4}, use @deptID
            parameters = New SqlParameter() {New SqlParameter("@condition", "Obligation Request"), New SqlParameter("@deptID", userDepartmentID)}
        End If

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
    Private Sub dgItemList2_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvSearchFields.CurrentCellChanged
        If boolDataGridViewCellClickItem Then
            subDataGridViewCellClickItem()
        End If
    End Sub
    Private Sub subDataGridViewCellClickItem()
        If Not dgvSearchFields.CurrentCell Is Nothing Then
            Dim currentRowIndex As Integer = dgvSearchFields.CurrentRow.Index
            Dim selectedRow As DataGridViewRow = dgvSearchFields.Rows(currentRowIndex)
            rowChargeAccount = selectedRow.Cells("Charge Account ID").Value.ToString()
            rowChargeAccountAmount = selectedRow.Cells("Sub-Total").Value.ToString()
            lblChargeAccount.Text = rowChargeAccount
            UpdateBudget(rowChargeAccount)
        End If
    End Sub
    Private Sub dgItemList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            Panel30.Enabled = True
            varTransactionApprovalVersion = dgList.Item("Approval Version", dgList.CurrentRow.Index).Value.ToString()
            varID = dgList.Item("ID", dgList.CurrentRow.Index).Value.ToString()
            varLinkID = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()
            varLink = varLinkID
            ComboBox2.Text = dgList.Item("Fiscal Year", dgList.CurrentRow.Index).Value.ToString()
            ComboBox3.Text = dgList.Item("Project", dgList.CurrentRow.Index).Value.ToString()
            varStatus = dgList.Item("Status", dgList.CurrentRow.Index).Value.ToString()
            cbxFunds.Text = dgList.Item("Funds", dgList.CurrentRow.Index).Value.ToString()
            varAPAR = dgList.Item("AP AR", dgList.CurrentRow.Index).Value.ToString()
            EmployeeIDOB = dgList.Item("Requested By", dgList.CurrentRow.Index).Value.ToString()
            varInvoiceDate = dgList.Item("Invoice Date", dgList.CurrentRow.Index).Value.ToString()
            vendorIDOB = dgList.Item("Vendor ID", dgList.CurrentRow.Index).Value.ToString()
            customerIDt = dgList.Item("Customer ID", dgList.CurrentRow.Index).Value.ToString()
            varInvoiceNumber = dgList.Item("Invoice Number", dgList.CurrentRow.Index).Value.ToString()
            varTotal = dgList.Item("Total", dgList.CurrentRow.Index).Value.ToString()
            varCredit = dgList.Item("Credit", dgList.CurrentRow.Index).Value.ToString()
            varDebit = dgList.Item("Debit", dgList.CurrentRow.Index).Value.ToString()
            EmployeeIDPayee = dgList.Item("Employee ID", dgList.CurrentRow.Index).Value.ToString()
            DepartmentID = dgList.Item("Resp Center ID", dgList.CurrentRow.Index).Value.ToString()
            approvalOrder = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString()
            approvalProgress = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString() + 1
            Dim link As String = dgList.Item("Travel Link", dgList.CurrentRow.Index).Value.ToString()

            btnEdit.Enabled = False
            btnCancelPost.Enabled = False
            btnCancelPost.Visible = False

            btnPrint.Visible = True
            btnCafoa.Visible = True

            If link = "" Then
                lblTravelLink.Visible = False
            Else
                lblTravelLink.Visible = True
                lblTravelLink.Text = $"Travel Order Linked: {getInvoiceNum(link)}"
            End If
            If varStatus.StartsWith("Posted") Then
                HideApprovalButtons()
                btnPrint.Text = "Print"
                btnCafoa.Text = "Print CAFOA"
                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)

                If funAccess(lngAccessID, "[Mayor]") Then
                    btnEdit.Enabled = True
                    If {1, 2, 3, 4, 18}.Contains(userDepartmentID) And varStatus = "Posted" Then
                        btnCancelPost.Enabled = True
                        btnCancelPost.Visible = True
                    End If
                    'change to true after fix - aaron coment
                    approvalProgress = approvalProgress - 1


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

            ElseIf varStatus = "Posted, Disbursement Pending" Then
                HideApprovalButtons()
                btnPrint.Text = "Print"
                btnCafoa.Text = "Print CAFOA"
                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)

                If funAccess(lngAccessID, "[Mayor]") Then
                    btnEdit.Enabled = True
                    If {1, 2, 3, 4, 18}.Contains(userDepartmentID) Then
                        btnCancelPost.Enabled = True
                        btnCancelPost.Visible = True
                    End If
                    'change to true after fix - aaron coment
                    approvalProgress = approvalProgress - 1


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

            ElseIf varStatus = "Rejected" Then

                btnEdit.Enabled = True
                btnPrint.Text = "Preview"
                btnCafoa.Text = "Preview CAFOA"
                funGetReason(varStatus, lblStatus)
            ElseIf varStatus = "Requested" Then
                btnEdit.Enabled = True
                btnPrint.Text = "Preview"
                btnCafoa.Text = "Preview CAFOA"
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
            ElseIf varStatus = "Cancelled" Or varStatus = "Cancelled, Disbursement Cancelled" Then
                btnPrint.Text = "Preview"
                btnCafoa.Text = "Preview CAFOA"
                btnEdit.Enabled = False
            Else
                HideApprovalButtons()
                btnPrint.Text = "Print"
                btnCafoa.Text = "Print CAFOA"
                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)
            End If



            txtVendor.Text = varVendor





            txtInvoiceNumber.Text = varInvoiceNumber
            dtpDate.Value = varInvoiceDate
            txtVendor.Text = varVendor
            txtTotal.Text = varTotal
            If String.IsNullOrEmpty(EmployeeIDPayee) And String.IsNullOrEmpty(vendorIDOB) Then
                LoadCommunityTaxCertificateData(customerIDt)

            ElseIf String.IsNullOrEmpty(customerIDt) And String.IsNullOrEmpty(vendorIDOB) Then
                LoadCommunityTaxCertificateEmployeePayee(EmployeeIDPayee)

            ElseIf String.IsNullOrEmpty(customerIDt) And String.IsNullOrEmpty(EmployeeIDPayee) Then

                LoadCommunityTaxCertificateVendor(vendorIDOB) 'here
            End If




            LoadCommunityTaxCertificateDepartment(DepartmentID)
            LoadCommunityTaxCertificateEmployee(userEmployeeID)


            transactionDataGridView()
            dgAttachmentListPopulate()
            subVoucherButtonValidation(varStatus)
        End If
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        subformLoad()
    End Sub
    Private Sub subVoucherButtonValidation(status As String)
        If varStatus = "Posted" Then
            'btnvoucher.Visible = True
            'btnvoucher.Text = "Create Disbursement Voucher"
        ElseIf varStatus = "Rejected" Then
            'btnvoucher.Visible = False
        ElseIf varStatus = "Requested" Then
            'btnvoucher.Visible = False
        Else
            'btnvoucher.Visible = True
            'btnvoucher.Text = "Go to Disbursement Voucher"
        End If


    End Sub

    'Private Sub 'btnvoucher_Click(sender As Object, e As EventArgs) Handles 'btnvoucher.Click
    '    If 'btnvoucher.Text = "Create Disbursement Voucher" Then


    '        If funAccess(28, "[View]") Then
    '            frmDisbursementVoucher.BringToFront()
    '            frmDisbursementVoucher.MdiParent = frmDigitization
    '            frmDisbursementVoucher.Show()
    '            frmDisbursementVoucher.btnaddPublic()
    '            If String.IsNullOrEmpty(EmployeeIDPayee) Then
    '                frmDisbursementVoucher.LoadCommunityTaxCertificateVendor(vendorIDOB)
    '            Else

    '            End If

    '            If String.IsNullOrEmpty(vendorIDOB) Then
    '                frmDisbursementVoucher.LoadCommunityTaxCertificateEmployeePayee(EmployeeIDPayee)
    '            Else

    '            End If
    '            frmDisbursementVoucher.condition = "True"
    '            frmDisbursementVoucher.LoadCommunityTaxCertificateData(varLink)
    '        Else
    '            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        End If

    '    ElseIf 'btnvoucher.Text = "Go to Disbursement Voucher" Then

    '        If funAccess(28, "[View]") Then
    '            frmDisbursementVoucher.BringToFront()
    '            frmDisbursementVoucher.MdiParent = frmDigitization
    '            frmDisbursementVoucher.Show()
    '            frmDisbursementVoucher.SelectRowByID(varInvoiceNumber)

    '        Else
    '            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        End If


    '    End If
    'End Sub
    'Private Sub 'btnvoucher_Click(sender As Object, e As EventArgs)
    '    If funAccess(28, "[View]") Then
    '        Dim form As frmDisbursementVoucher = CType(ShowForm(GetType(frmDisbursementVoucher), "DisbursementVoucher", 28), frmDisbursementVoucher)

    '        If form IsNot Nothing Then
    '            If 'btnvoucher.Text = "Create Disbursement Voucher" Then
    '                form.btnaddPublic()

    '                If String.IsNullOrEmpty(EmployeeIDPayee) Then
    '                    form.LoadCommunityTaxCertificateVendor(vendorIDOB)
    '                End If

    '                If String.IsNullOrEmpty(vendorIDOB) Then
    '                    form.LoadCommunityTaxCertificateEmployeePayee(EmployeeIDPayee)
    '                End If

    '                form.condition = "True"
    '                form.LoadCommunityTaxCertificateData(varLink)

    '            ElseIf 'btnvoucher.Text = "Go to Disbursement Voucher" Then
    '                form.SelectRowByID(varInvoiceNumber)
    '            End If
    '        End If
    '    Else
    '        MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '    End If
    'End Sub



    Private Function getInvoiceNum(strink As String) As String
        Dim str As String = "Select [Invoice Number] From [Travel Order] Where [ID] = @linkid"
        Dim param As SqlParameter() = {New SqlParameter("@linkid", strink)}

        Dim dt As DataTable = funExecuteQueryImage(str, param)

        Dim data As String = dt(0)("Invoice Number")

        Return data

    End Function
    Private Sub arrangeGridwithCharge()
        With dgvSearchFields

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("UniqueID").Visible = False
            .Columns("Item ID").Visible = False
            .Columns("Remarks").Width = 160
            .Columns("Particulars").Width = 200
            .Columns("Account Name").Width = 120
            .Columns("Account Code").Width = 120
            .Columns("Sub-Total").Width = 120
            .Columns("Normal Balance").Width = 150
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
            .Columns("FPP").Visible = False
            .Columns("Account Name").DisplayIndex = 8
            .Columns("Remarks").DisplayIndex = 0
            .Columns("Amount Due").Visible = False
            .Columns("Normal Balance").Visible = True
            .Columns("Vatable").Visible = False
            .Columns("Account Code").DisplayIndex = 10

        End With
    End Sub
    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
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
    Private Sub transactionDataGridView()

        If dtMain.Rows.Count > 0 Then
            strSQLItem = "SELECT a.UniqueID,
    a.[Item ID],
    b.Name AS 'Particulars',
    a.[Charge Account ID],
    c.Name AS 'Charge Account',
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
    g.[Name] as [Account Name],
    g.[Account Code],
a.[Normal Balance],
a.Vatable
FROM [Transaction Items] AS a
INNER JOIN Item AS b ON a.[Item ID] = b.ID
INNER JOIN Budget AS c ON a.[Charge Account ID] = c.ID
INNER JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
INNER JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
INNER JOIN [Chart of Accounts] AS g ON c.[Chart of Accounts ID] = g.ID
WHERE a.Active = 1 AND a.[Link ID] = " & varLink & ""


            dtItemList = funExecuteQuery(strSQLItem)



            dgvSearchFields.DataSource = dtItemList
            dgvSearchFields.Columns("Remarks").ReadOnly = False
            boolDataGridViewCellClickItem = True
        Else
            strSQLItem = "SELECT a.UniqueID,
    a.[Item ID],
    b.Name AS 'Particulars',
    a.[Charge Account ID],
    c.Name AS 'Charge Account',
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
    g.[Name] as [Account Name],
    g.[Account Code],
a.[Normal Balance],
    a.Vatable
FROM [Transaction Items] AS a
INNER JOIN Item AS b ON a.[Item ID] = b.ID
INNER JOIN Budget AS c ON a.[Charge Account ID] = c.ID
INNER JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
INNER JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
INNER JOIN [Chart of Accounts] AS g ON c.[Chart of Accounts ID] = g.ID
WHERE a.Active = 1 AND a.[Link ID] = " & 1 & ""
            dtItemList = funExecuteQuery(strSQLItem)
            boolDataGridViewCellClickItem = True


            dgvSearchFields.DataSource = dtItemList
            dgvSearchFields.Columns("Remarks").ReadOnly = False
            dgvSearchFields.Columns("FPP").ReadOnly = False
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
LOWER(b.[Name]) LIKE '%Obligation Request%' And a.[Version] = " & varTransactionApprovalVersion & ""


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
                              "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Obligation Request%'"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt32(0)
                Else
                    Throw New Exception("Approval Error: Please verify if an approval for 'Obligation Request' exists. If none, please add the necessary approval. If the issue persists, contact your system administrator or support provider.")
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
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Obligation Request%' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion"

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

    Private Sub btnCancelPost_Click(sender As Object, e As EventArgs) Handles btnCancelPost.Click
        Dim reasonForRejection As String = String.Empty
        Dim transactionLog As New StringBuilder()
        Try
            If dgList.CurrentCell Is Nothing Then
                MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim currentStatus As String = dgList.CurrentRow.Cells("Status").Value.ToString()
            Dim postedInvoiceNumber As String = dgList.CurrentRow.Cells("Invoice Number").Value.ToString()
            Dim newStatus As String = ""
            Dim newStatusDV As String = ""

            If currentStatus = "Posted, Disbursement Posted" Then

                newStatus = "Cancelled, Disbursement Cancelled"
                newStatusDV = "Cancelled"

            ElseIf currentStatus = "Posted, Disbursement Pending" Then

                newStatus = "Cancelled, Disbursement Cancelled"
                newStatusDV = "Cancelled"

            ElseIf currentStatus = "Posted" Then

                newStatus = "Cancelled"

            End If


            If MessageBox.Show("Are you sure you want to cancel this posted OBR? the record from Disbursement Voucher will be cancelled as well", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                reasonForRejection = InputBox("Please provide a reason for cancellation:", "Cancellation Reason")
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()


                Try
                    Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
                                  "[Status] = @Status, " &
                                  "[Approval Progress] = @ApprovalProgress " &
                                  "WHERE [ID] = @ID"

                    Dim apArUpdateParameters As SqlParameter() = {
    New SqlParameter("@Status", newStatus),
    New SqlParameter("@ApprovalProgress", -1),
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

                    ''''''''


                    Dim chargeAccountSums As New Dictionary(Of String, Decimal)


                    For Each budgetRow As DataGridViewRow In dgvSearchFields.Rows
                        If Not budgetRow.IsNewRow Then
                            Dim chargeAccountIDs As String = budgetRow.Cells("Charge Account ID").Value.ToString()
                            Dim subTotal As Decimal = Decimal.Parse(budgetRow.Cells("Sub-Total").Value.ToString())

                            If chargeAccountSums.ContainsKey(chargeAccountIDs) Then
                                chargeAccountSums(chargeAccountIDs) += subTotal
                            Else
                                chargeAccountSums.Add(chargeAccountIDs, subTotal)
                            End If
                        End If
                    Next



                    '                    For Each chargeAccountID As String In chargeAccountSums.Keys
                    '                        Dim currentPreEncumbrance As Decimal = getTotalBudget(transaction, chargeAccountID)

                    '                        Dim updatedPreEncumbrance As Decimal = currentPreEncumbrance + chargeAccountSums(chargeAccountID)

                    '                        Dim budgetUpdateCommand As String = "UPDATE Budget SET PreEncumbrance = @preEncumbrance WHERE ID = @ID"
                    '                        Dim transactionBudgetParameters As SqlParameter() = {
                    '            New SqlParameter("@ID", chargeAccountID),
                    '            New SqlParameter("@preEncumbrance", updatedPreEncumbrance)
                    '        }
                    '                        transactionLog.AppendLine("UPDATE Budget " & "Budget")
                    '                        For Each param As SqlParameter In transactionBudgetParameters
                    '                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    '                        Next


                    '                        If Not funExecuteNoneQueryTransaction(budgetUpdateCommand, transactionBudgetParameters, transaction) Then
                    '                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                    '                        End If
                    '                    Next
                    '                    For Each chargeAccountID As String In chargeAccountSums.Keys

                    '                        Dim currentEncumbrance As Decimal = getTotalBudgetEncumbrance(transaction, chargeAccountID)


                    '                        Dim updatedEncumbrance As Decimal = currentEncumbrance - chargeAccountSums(chargeAccountID)

                    '                        Dim budgetUpdateCommandEncumbrance As String = "UPDATE Budget SET Encumbrance = @Encumbrance WHERE ID = @ID"
                    '                        Dim transactionBudgetParametersEncumbrance As SqlParameter() = {
                    '    New SqlParameter("@ID", chargeAccountID),
                    '    New SqlParameter("@Encumbrance", If(updatedEncumbrance < 0, 0, updatedEncumbrance))
                    '}
                    '                        transactionLog.AppendLine("UPDATE Budget " & "Budget")
                    '                        For Each param As SqlParameter In transactionBudgetParametersEncumbrance
                    '                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    '                        Next
                    '                        ' Execute your family
                    '                        If Not funExecuteNoneQueryTransaction(budgetUpdateCommandEncumbrance, transactionBudgetParametersEncumbrance, transaction) Then
                    '                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                    '                        End If
                    '                    Next



                    For Each chargeAccountID As String In chargeAccountSums.Keys

                        Dim updatedReleased As Decimal = getTotalBudgetAllotmentBalance(transaction, chargeAccountID) + chargeAccountSums(chargeAccountID)
                        Dim updateCommandReleased As String = "UPDATE [Budget] SET [Charged Allotment] = @AllotmentBalance WHERE [ID] = @ID"

                        Dim transactionupdateParametersReleased As SqlParameter() = {
        New SqlParameter("@ID", chargeAccountID),
        New SqlParameter("@AllotmentBalance", updatedReleased)
    }
                        'Execute the Release update
                        transactionLog.AppendLine("Update the Allotment Balance  " & "Budget")
                        For Each param As SqlParameter In transactionupdateParametersReleased
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(updateCommandReleased, transactionupdateParametersReleased, transaction) Then
                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                        End If

                        'update Charges: Add the incurred cost of the item minus tax to Charges
                        Dim updatedCharges As Decimal = getTotalBudgetCharges(transaction, chargeAccountID) + chargeAccountSums(chargeAccountID)
                        Dim updateCommandCharges As String = "Update Budget SET Charges = @Charges WHERE ID = @ID"
                        Dim transactionupdateParametersCharges As SqlParameter() = {
                            New SqlParameter("@ID", chargeAccountID),
                            New SqlParameter("@Charges", updatedCharges)
                            }
                        transactionLog.AppendLine("Update the Charges Balance  " & "Budget")
                        For Each param As SqlParameter In transactionupdateParametersCharges
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        'Execute the Charges update
                        If Not funExecuteNoneQueryTransaction(updateCommandCharges, transactionupdateParametersCharges, transaction) Then
                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                        End If
                    Next




                    ''''''''



                    '

                    If newStatusDV = "Cancelled" Then


                        Dim apArUpdateCommandDV As String = "UPDATE [Transaction Table] SET " &
                                  "[Status] = @Status " &
                                  "WHERE [Obligation Request Number] = @OBRInvoice AND [Status] != 'Rejected' AND [AP AR] = 'Disbursement Voucher'"

                        Dim apArUpdateParametersDV As SqlParameter() = {
        New SqlParameter("@Status", newStatusDV),
        New SqlParameter("@OBRInvoice", postedInvoiceNumber)
    }
                        transactionLog.AppendLine("UPDATE " & "Transaction Table")
                        For Each param As SqlParameter In apArUpdateParametersDV
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(apArUpdateCommandDV, apArUpdateParametersDV, transaction) Then
                            Throw New Exception("Failed to update [Transaction Table] table.")
                        End If

                    End If
                    '





                    transaction.Commit()
                    MessageBox.Show("record cancelled successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    funAuditTrailPlus("Obligation Request", "sorted in script", transactionLog.ToString(), "")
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
    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
}
                    transactionLog.AppendLine("UPDATE " & "Transaction Table")
                    For Each param As SqlParameter In apArUpdateParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                        Throw New Exception("Failed to update [Transaction Table] table.")
                    End If
                    Dim approvalAuditCommand As String = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Rejection Date],[Remarks],[Created By],[Created Date], [Approval Version], [Position or Employee], [Position or Employee ID]) " &
                                   "VALUES (@LinkID, @InvoiceLink, GETDATE(), @Remarks, @CreatedBy, GETDATE(), @ApprovalVersion, @PositionEmployee, @PositionEmployeeID)"

                    Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
              New SqlParameter("@InvoiceLink", varLinkID),
                New SqlParameter("@Remarks", reasonForRejection),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion),
    New SqlParameter("@PositionEmployee", "Employee"),
    New SqlParameter("@PositionEmployeeID", userEmployeeID)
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
                    funAuditTrailPlus("Obligation Request", "sorted in script", transactionLog.ToString(), "")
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

            '----------------------------------------------------------

            '
            '
            'Passi
            '
            '
            '

            Dim fundCode As String = funGetCode("Name", "Funds", cbxFunds, transaction)
            Dim currentYYMM As String = DateTime.Now.ToString("yyyy-MM")
            Dim currentNumber As String = funGetCurrentNumber(transaction)


            Dim newInvoiceNumber As String = String.Format("{0}-{1}-{2}", fundCode, currentYYMM, currentNumber)






            '----------------------------------------------------


            '
            '
            ' For Duenas
            '
            '



            'Dim fundCode As String = funGetCode("Name", "Funds", cbxFunds, transaction)
            'Dim currentYYMM As String = DateTime.Now.ToString("yyMM")
            'Dim currentNumber As String = funGetCurrentNumber(transaction)


            'Dim newInvoiceNumber As String = String.Format("{0}-{1}-{2}", fundCode, currentYYMM, currentNumber)

            'txtInvoiceNumber.Text = newInvoiceNumber




            '-------------------------------------------------


            Try
                Dim apArUpdateCommand As String
                Dim approvalAuditCommand As String

                If btnApprove.Text = "Post" Then
                    Dim inputForm As New frmPPACodeInput()
                    inputForm.PPAButton = "OK"
                    inputForm.PPAHeader = "Input OBR No."
                    inputForm.PPALabel = "OBR No.:"
                    inputForm.PPAText = newInvoiceNumber
                    If inputForm.ShowDialog() = DialogResult.OK Then
                        newInvoiceNumber = inputForm.PPAValue


                        Dim checkQuery As String = "SELECT COUNT(*) FROM [Transaction Table] 
                            WHERE [Invoice Number] = @InvoiceNumber 
                            AND Status = 'Posted' AND ID <> @ID"

                        Using cmd As New SqlCommand(checkQuery, connectionSQL, transaction)
                            cmd.Parameters.AddWithValue("@InvoiceNumber", newInvoiceNumber)
                            cmd.Parameters.AddWithValue("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value) ' exclude itself when updating

                            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                            If count > 0 Then
                                MessageBox.Show("This Invoice Number already exists with status 'Posted'. Cannot save!",
                        "Duplicate Invoice", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                                ' Rollback since we already started a transaction
                                transaction.Rollback()
                                connectionSQL.Close()
                                Exit Sub
                            End If
                        End Using

                        apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                    "[Approval Progress] = @ApprovalProgress, Status = 'Posted', [Invoice Number] = @InvoiceNumber " &
                                    "WHERE ID = @ID"

                        Dim chargeAccountSums As New Dictionary(Of String, Decimal)

                        ' Get the summation of Sub tota per charge account
                        For Each budgetRow As DataGridViewRow In dgvSearchFields.Rows
                            If Not budgetRow.IsNewRow Then
                                Dim chargeAccountIDs As String = budgetRow.Cells("Charge Account ID").Value.ToString()
                                Dim subTotal As Decimal = Decimal.Parse(budgetRow.Cells("Sub-Total").Value.ToString())

                                ' Add the Sub-Total to the corresponding Charge Account ID sum
                                If chargeAccountSums.ContainsKey(chargeAccountIDs) Then
                                    chargeAccountSums(chargeAccountIDs) += subTotal
                                Else
                                    chargeAccountSums.Add(chargeAccountIDs, subTotal)
                                End If
                            End If
                        Next



                        ' update per each budget id in database, pre encumbrance
                        For Each chargeAccountID As String In chargeAccountSums.Keys

                            If getTotalBudgetAllotmentBalanceNoDepartment(transaction, chargeAccountID) < chargeAccountSums(chargeAccountID) Then
                                'If chargeAccountBalance(chargeAccountID) < chargeAccountSums(chargeAccountID) Then
                                'Throw exception here then add message that the release budget is insufficient for the item cost
                                Throw New Exception("Failed to update the Budget, Insufficient Allotment Balance.")
                            End If


                            'get Currenct encumbrance'
                            Dim currentPreEncumbrance As Decimal = getTotalBudget(transaction, chargeAccountID)

                            ' add current to update
                            Dim updatedPreEncumbrance As Decimal = currentPreEncumbrance - chargeAccountSums(chargeAccountID)

                            Dim budgetUpdateCommand As String = "UPDATE Budget SET PreEncumbrance = @preEncumbrance WHERE ID = @ID"
                            Dim transactionBudgetParameters As SqlParameter() = {
            New SqlParameter("@ID", chargeAccountID),
            New SqlParameter("@preEncumbrance", updatedPreEncumbrance)
        }
                            transactionLog.AppendLine("UPDATE Budget " & "Budget")
                            For Each param As SqlParameter In transactionBudgetParameters
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next


                            ' Execute the update query for each Charge Account
                            If Not funExecuteNoneQueryTransaction(budgetUpdateCommand, transactionBudgetParameters, transaction) Then
                                Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                            End If
                        Next
                        'update encumbrance
                        For Each chargeAccountID As String In chargeAccountSums.Keys

                            Dim updatedReleased As Decimal = getTotalBudgetAllotmentBalance(transaction, chargeAccountID) - chargeAccountSums(chargeAccountID)
                            Dim updateCommandReleased As String = "UPDATE [Budget] SET [Charged Allotment] = @AllotmentBalance WHERE [ID] = @ID"

                            Dim transactionupdateParametersReleased As SqlParameter() = {
        New SqlParameter("@ID", chargeAccountID),
        New SqlParameter("@AllotmentBalance", updatedReleased)
    }
                            'Execute the Release update
                            transactionLog.AppendLine("Update the Allotment Balance  " & "Budget")
                            For Each param As SqlParameter In transactionupdateParametersReleased
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next

                            If Not funExecuteNoneQueryTransaction(updateCommandReleased, transactionupdateParametersReleased, transaction) Then
                                Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                            End If

                            'update Charges: Add the incurred cost of the item minus tax to Charges
                            Dim updatedCharges As Decimal = getTotalBudgetCharges(transaction, chargeAccountID) + chargeAccountSums(chargeAccountID)
                            Dim updateCommandCharges As String = "Update Budget SET Charges = @Charges WHERE ID = @ID"
                            Dim transactionupdateParametersCharges As SqlParameter() = {
                            New SqlParameter("@ID", chargeAccountID),
                            New SqlParameter("@Charges", updatedCharges)
                            }
                            transactionLog.AppendLine("Update the Charges Balance  " & "Budget")
                            For Each param As SqlParameter In transactionupdateParametersCharges
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next
                            'Execute the Charges update
                            If Not funExecuteNoneQueryTransaction(updateCommandCharges, transactionupdateParametersCharges, transaction) Then
                                Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                            End If
                        Next
                    End If

                    Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
                    Dim docuCurrentNumberParameters As SqlParameter() = {
                        New SqlParameter("@Name", 13),
                        New SqlParameter("@currentnumber", currentNumber)
                        }
                    If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                        Throw New Exception("Failed")
                    End If


                ElseIf btnApprove.Text = "Approve" Then
                    If numberofApproverperSequence = 0 Then

                    Else

                    End If

                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                    "[Approval Progress] = @ApprovalProgress " &
                                    "WHERE ID = @ID"
                End If


                Dim apArUpdateParameters As SqlParameter() = {
                New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                New SqlParameter("@ApprovalProgress", approvalProgress),
                New SqlParameter("@InvoiceNumber", newInvoiceNumber)
            }
                transactionLog.AppendLine("UPDATE Budget " & "Budget")
                For Each param As SqlParameter In apArUpdateParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                    Throw New Exception("Failed to update [Transaction Table] table.")
                End If



                Dim docuTransItemsCommand As String = "Update [Transaction Items] Set [Invoice Number] = @invoiceNumber Where [Link ID] = @linkID "
                Dim docuTransItemsParameters As SqlParameter() = {
                    New SqlParameter("@linkID", dgList.Item("Link ID", dgList.CurrentRow.Index).Value),
                    New SqlParameter("@invoiceNumber", newInvoiceNumber)
                    }
                If Not funExecuteNoneQueryTransaction(docuTransItemsCommand, docuTransItemsParameters, transaction) Then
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
                transactionLog.AppendLine("UPDATE Approval Audit " & "Approval Audit")
                For Each param As SqlParameter In approvalAuditParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                    Throw New Exception("Failed to update [Approval Audit] table.")
                End If

                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()
                funAuditTrailPlus("Obligation Request", "sorted in script", transactionLog.ToString(), "")
                subformLoad()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                connectionSQL.Close()
            End Try
        End If
    End Sub


    Private Function getTotalBudgetAllotmentBalance(transaction As SqlTransaction, ID As String) As Decimal
        Dim strBudget As String = "Select [Charged Allotment] From Budget Where Active = 1 AND ID = " & ID & " AND [Department ID] = '" & varDept & "' And Active = 1 "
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
        Dim strBudget As String = "Select [Charges] From Budget Where Active = 1 AND ID = " & ID & " AND [Department ID] = '" & varDept & "' And Active = 1 "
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


        Dim strStoredProcedure() As String = {"SP_OBligation_Request"}
        Dim strSqlParameter() As String = {"@linkID"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"Obligation_Request.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmObligation")

    End Sub
    Public Sub subTriggerButtonPrint2(dgv As DataGridView)


        If dgv.SelectedRows.Count > 0 Then
            ' Get the selected row
            Dim selectedRow As DataGridViewRow = dgv.SelectedRows(0)
            ' Get the value from the "Name" column
            PrintThe = selectedRow.Cells("Link ID").Value.ToString()
            ' Display the value in a message box or use it as needed
        Else
            MessageBox.Show("Please select a row first.")
        End If


        Dim strStoredProcedure() As String = {"SP_CAFOA"}
        Dim strSqlParameter() As String = {"@linkID"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"Certification on Appropriation, Funds, and Obligation of Allotment.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmObligation")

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
        "[Payee] LIKE '%{0}%' OR " &
        "Status LIKE '%{0}%' OR " &
        "[Invoice Number] LIKE '%{0}%' OR " &
        "[Responsibility Center] LIKE '%{0}%' OR " &
        "[Fiscal Year] LIKE '%{0}%' OR " &
        "[Project] LIKE '%{0}%' OR " &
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

        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub

    Private Function getTotalBudgetAllotmentBalanceNoDepartment(transaction As SqlTransaction, ID As String) As Decimal
        Dim strBudget As String = "Select [Charged Allotment] From Budget Where Active = 1 AND ID = " & ID
        'MessageBox.Show(strBudget)
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    If Not IsDBNull(reader(0)) Then
                        Return reader.GetDecimal(0)
                    Else
                        Throw New Exception("Error: Allotment Balance has not been set up. Please review the budget details.")
                    End If
                Else
                    MessageBox.Show("Concern Occurs Here")
                    Throw New Exception("Error: Unable to fetch live Release Budget. Contact your service provider.")
                End If
            End Using
        End Using
    End Function

End Class