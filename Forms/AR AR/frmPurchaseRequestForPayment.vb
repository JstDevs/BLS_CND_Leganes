Imports System.Data.SqlClient
Imports System.IO
Imports System.Runtime.CompilerServices.RuntimeHelpers
Imports System.Windows
Imports System.Windows.Documents
Imports Org.BouncyCastle.Ocsp


Public Class frmPurchaseRequestForPayment
    Dim strSQL, strSQLTotal, strSQLAttachment, varLinkID, strSQLItem As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAttachment, boolDataGridViewCellClickItem As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 3
    Dim strTable As String = "[AP AR]"
    Dim varName, varDepartmentID, varTotalAmount As String
    Dim dtTotal As DataTable
    Dim varItemID, varUnitItemID As String
    Dim dtAttachments As DataTable
    Dim dtItemList As DataTable
    Dim varID, varLink, varAPAR, varDocumentType, varRequestedBy, varVendor, varReference, varPO, varDR, varBillingNumber As String
    Dim varPaymentTerms, varApprover, varTotal, varRemarks, varStatus, varPaymentMethod As String
    Dim varRequestedDate, varBillingDate, varBillingDueDate As Object
    Dim varItem, varChargeAccount, varQuantity, varPrice, varSubTotal, varUnit As String
    Dim varTaxEx, varGrandTotal As String

    Public Property ItemList() As DataTable
        Get
            If dtItemList Is Nothing Then
                dtItemList = New DataTable()
            End If
            Return dtItemList
        End Get
        Set(value As DataTable)
            dtItemList = value
        End Set
    End Property
    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0

        txtSearch.Text = ""
        dgItemList.DataSource = ItemList
        subComboBoxForEmployee()
        txtItemID.Visible = False
        txtUnitID.Visible = False
        txtBudgetID.Visible = False
        subComboBoxLoadforTwoColumn("ID", "Name", "Rate", "Tax Code", cbxTaxCode, txtTaxRate, txtTaxCodeID)
        subComboBoxLoadforTwoColumn("ID", "Name", "NumberOfDays", "Payment Terms", cbxPaymentTerms, txtdisplaynumberstobepaid)
        subComboBoxLoad("Name", "Vendor", cbxVendorCustomer)
        subComboBoxLoad("Name", "Document Type", cbxApprover)
        subComboBoxLoad("Name", "Payment Method", cbxPaymentMethod)
        subComboBoxLoadforTotal("ID", "Name", "Budget", cbxChargeAccount, txtBudgetID)
        subComboBoxLoadforItem("ID", "Name", "Item Unit", cbxUnitList, txtUnitID)
        subComboBoxLoadforItemwithtax("ID", "Name", "Item", cbxItemlist, txtItemID)
        subFormLoad()

    End Sub
    Private Sub subComboBoxLoadforItemwithtax(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
        Dim columnMapping As New Dictionary(Of String, String)()
        Dim columnMappingTwo As New Dictionary(Of String, String)

        Dim idparam As String = ""

        Try
            strSQL = "SELECT a.[" & strDatabaseID & "], a.[" & strDatabaseColumn & "], a.[TAX Code ID], b.Name As 'Tax Code' FROM [" & strDatabaseTable & "] As a " &
            "INNER JOIN [Tax Code] As b On a.[TAX Code ID] = b.ID " &
            "WHERE a.Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim idValue As String = dt.Rows(i)(strDatabaseID).ToString()
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnValueTwo As String = dt.Rows(i)("Tax Code").ToString()

                    If Not cbxParam.Items.Contains(columnValue) Then
                        cbxParam.Items.Add(columnValue)
                    End If


                    columnMapping(columnValue) = idValue
                    columnMappingTwo(columnValue) = columnValueTwo
                Next


                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                    txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())
                    cbxTaxCode.Text = columnMappingTwo(cbxParam.SelectedItem.ToString())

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
                                                          If columnMappingTwo.ContainsKey(selectedValue) Then
                                                              cbxTaxCode.Text = columnMappingTwo(selectedValue)
                                                          End If
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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
                                                          UpdateBudgetBalance(selectedValue)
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
    Private Sub subComboBoxLoadforItem(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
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
    Private Sub UpdateBudgetBalance(selectedValue As String)
        Dim parameters() As SqlParameter
        Dim totalSum As Decimal = 0

        strSQLTotal = "SELECT a.Name, SUM(a.January) AS January, SUM(a.February) AS February, " &
    "SUM(a.March) AS March, SUM(a.April) AS April, SUM(a.May) AS May, SUM(a.June) AS June, SUM(a.July) AS July, " &
    "SUM(a.August) AS August, SUM(a.September) AS September, SUM(a.October) AS October, SUM(a.November) AS November, " &
    "SUM(a.December) AS December " &
    "FROM Budget As a " &
    "INNER JOIN [Fiscal Year] As b On a.[Fiscal Year ID] = b.ID " &
    "INNER JOIN [Department] As c On a.[Department ID] = c.ID " &
    "INNER JOIN [SubDepartment] As d On a.[SubDepartment ID] = d.ID " &
    "INNER JOIN [Chart of Accounts] As e On a.[Chart of Accounts ID] = e.ID " &
    "WHERE (a.Active = 1) AND (LOWER(a.Name) LIKE LOWER(@Name)) " &
    "GROUP BY a.Name"

        parameters = {
        New SqlParameter("@Name", selectedValue)
    }

        dtTotal = funExecuteQueryImage(strSQLTotal, parameters)
        Dim dr As DataRow = dtTotal.Rows(0)

        totalSum += Convert.ToDecimal(dr("January").ToString())
        totalSum += Convert.ToDecimal(dr("February").ToString())
        totalSum += Convert.ToDecimal(dr("March").ToString())
        totalSum += Convert.ToDecimal(dr("April").ToString())
        totalSum += Convert.ToDecimal(dr("May").ToString())
        totalSum += Convert.ToDecimal(dr("June").ToString())
        totalSum += Convert.ToDecimal(dr("July").ToString())
        totalSum += Convert.ToDecimal(dr("August").ToString())
        totalSum += Convert.ToDecimal(dr("September").ToString())
        totalSum += Convert.ToDecimal(dr("October").ToString())
        totalSum += Convert.ToDecimal(dr("November").ToString())
        totalSum += Convert.ToDecimal(dr("December").ToString())

        Dim varTotalAmount As String = totalSum.ToString()
        Dim total As Decimal

        Decimal.TryParse(varTotalAmount, total)

        ' Get the current summation of the "Sub Total" for the selected charge account
        Dim sums As Tuple(Of Decimal, Decimal) = CalculateSummationByChargeAccount(selectedValue)
        Dim chargeAccountSum As Decimal = sums.Item1
        Dim grandTotalSum As Decimal = sums.Item2
        txtTotal.Text = chargeAccountSum.ToString("F2")
        varGrandTotal = grandTotalSum.ToString("F2")
        ' Update the budget balance by subtracting the summation from the total budget
        Dim budgetBalance As Decimal = total - chargeAccountSum
        txtBudgetBalance.Text = budgetBalance.ToString("F2")
    End Sub

    Private Sub subComboBoxReport(strDatabaseColumn As String, strDatabaseColumnTwo As String, strDatabaseColumnThree As String, strDatabaseTable As String, cbxParam As ComboBox, isAllDepartments As Boolean)

        Try

            If isAllDepartments Then
                strSQL = "SELECT [" & strDatabaseColumn & "], [" & strDatabaseColumnTwo & "], [" & strDatabaseColumnThree & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"
            Else
                strSQL = "SELECT [" & strDatabaseColumn & "], [" & strDatabaseColumnTwo & "], [" & strDatabaseColumnThree & "] FROM [" & strDatabaseTable & "] WHERE Active = 1 AND [Department ID] = " & varDepartmentID & ""
            End If
            dt = funExecuteQuery(strSQL)

            cbxParam.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1

                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
                    Dim columnThreeValue As String = dt.Rows(i)(strDatabaseColumnThree).ToString()
                    Dim concatenatedValue As String = columnValue & " " & columnTwoValue & " " & columnThreeValue

                    cbxParam.Items.Add(concatenatedValue)
                Next
            End If


        Catch ex As Exception

        End Try

    End Sub

    Private Sub subComboBoxForEmployee()
        Try
            strSQL = "SELECT a.ID, a.[First Name], a.[Middle Name], a.[Last Name], a.[Department ID], b.Name As 'Department' FROM [Employee] As a " &
                 "INNER JOIN [Department] As b On a.[Department ID] = b.ID " &
                 "WHERE (a.Active = 1)"
            dt = funExecuteQuery(strSQL)

            cbxRequestor.Items.Clear()
            Dim columnID As New Dictionary(Of String, String)
            Dim columnFirstName As New Dictionary(Of String, String)
            Dim columnMiddleName As New Dictionary(Of String, String)
            Dim columnLastName As New Dictionary(Of String, String)
            Dim columnDepartment As New Dictionary(Of String, String)
            Dim columnDepartmentID As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim columnstrID As String = dt.Rows(i)("ID").ToString()
                    Dim columnValue As String = dt.Rows(i)("Department").ToString()
                    Dim columnTwoValue As String = dt.Rows(i)("First Name").ToString()
                    Dim columnThreeValue As String = dt.Rows(i)("Middle Name").ToString()
                    Dim columnFourValue As String = dt.Rows(i)("Last Name").ToString()
                    Dim columnFiveValue As String = dt.Rows(i)("Department ID").ToString()

                    ' Concatenate the values of columnTwoValue, columnThreeValue, and columnFourValue
                    Dim concatenatedValue As String = columnTwoValue & " " & columnThreeValue & " " & columnFourValue

                    ' Add the concatenated value to the combo box items
                    cbxRequestor.Items.Add(concatenatedValue)

                    ' Add the column values to the dictionaries with the concatenated value as the key
                    columnID(concatenatedValue) = columnstrID
                    columnDepartment(concatenatedValue) = columnValue
                    columnFirstName(concatenatedValue) = columnTwoValue
                    columnMiddleName(concatenatedValue) = columnThreeValue
                    columnLastName(concatenatedValue) = columnFourValue
                    columnDepartmentID(concatenatedValue) = columnFiveValue
                Next

                ' Select the first item in the combo box if there are items
                If cbxRequestor.Items.Count > 0 Then
                    cbxRequestor.SelectedIndex = 0
                End If

                ' Retrieve and display the selected item's details
                Dim selectedValue As String = cbxRequestor.SelectedItem.ToString()
                If columnID.ContainsKey(selectedValue) Then
                    txtDepartment.Text = columnDepartment(selectedValue)
                    varDepartmentID = columnDepartmentID(selectedValue)
                End If

            Else
                ' Clear the display fields if there are no items
            End If

            AddHandler cbxRequestor.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                              Dim selectedValue As String = cbxRequestor.SelectedItem.ToString()
                                                              If columnDepartment.ContainsKey(selectedValue) Then
                                                                  txtDepartment.Text = columnDepartment(selectedValue)
                                                              Else
                                                                  txtDepartment.Text = ""
                                                              End If
                                                              If columnDepartmentID.ContainsKey(selectedValue) Then
                                                                  varDepartmentID = columnDepartmentID(selectedValue)
                                                              End If
                                                          End Sub

        Catch ex As Exception
            ' Display error message if an exception occurs
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DisplayDefault()
        ' Hide both AxAcroPDF and PictureBox controls
        AxAcroPDF1.Visible = False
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

            ' Display the image in the PictureBox
            PictureBox1.Visible = True
            AxAcroPDF1.Visible = False
        Catch ex As Exception
            MessageBox.Show("Error displaying image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub DisplayPDF(fileData As Byte(), fileName As String)
        Try
            ' Save the PDF to a temporary file
            Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), fileName)
            File.WriteAllBytes(tempFilePath, fileData)

            ' Load the PDF in the AxAcroPDF control
            AxAcroPDF1.LoadFile(tempFilePath)
            AxAcroPDF1.Visible = True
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
    Private Sub dgvAttachment_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgvAttachment.DataError
        ' Suppress data errors to avoid the default error dialog
        e.ThrowException = False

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

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If MessageBox.Show("Are you sure you want to delete data?", "Delete Request for Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()
                Dim refID = varLink

                Try
                    Dim deleteApArCommand As String = "DELETE FROM [AP AR] WHERE [Link ID] = @LinkID"
                    Dim deleteApArParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                    If Not funExecuteNoneQueryTransaction(deleteApArCommand, deleteApArParameters, transaction) Then
                        Throw New Exception("Failed to delete existing record from [AP AR] table.")
                    End If


                    If Not dgItemList.Rows.Count > 0 Then

                    Else
                        Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
                        Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                        If Not funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction) Then
                            Throw New Exception("Failed to delete existing records from [Transaction Items] table.")
                        End If

                    End If

                    If Not dgvAttachment.Rows.Count > 0 Then

                    Else
                        Dim deleteAttachmentsCommand As String = "DELETE FROM Attachment WHERE [Link ID] = @LinkID"
                        Dim deleteAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                        If Not funExecuteNoneQueryTransaction(deleteAttachmentsCommand, deleteAttachmentsParameters, transaction) Then
                            Throw New Exception("Failed to delete existing records from Attachment table.")
                        End If

                    End If

                    ' Delete from [AP AR] table


                    ' Commit the transaction if all commands succeed
                    transaction.Commit()
                    MessageBox.Show("Data deleted successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    ' Reload or refresh any necessary data
                    subFormLoad()
                Catch ex As Exception
                    ' Rollback the transaction if any error occurs
                    transaction.Rollback()
                    MessageBox.Show("An error occurred while deleting data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    connectionSQL.Close()
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString(), "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        If funAccess(3, "[View]") Then
            Dim apInvoiceForm As New frmAPInvoice
            apInvoiceForm.BringToFront()
            apInvoiceForm.MdiParent = frmDigitization
            apInvoiceForm.Show()
            apInvoiceForm.ToolStripComboBox1.Text = "Accounts Payable"
            apInvoiceForm.cbxRequestor.Text = Me.cbxRequestor.Text
            apInvoiceForm.txtDRNumber.Text = Me.txtDRNumber.Text
            apInvoiceForm.txtDepartment.Text = Me.txtDepartment.Text
            apInvoiceForm.cbxVendorCustomer.Text = Me.cbxVendorCustomer.Text
            apInvoiceForm.txtReference.Text = Me.txtReferenceNumber.Text
            apInvoiceForm.txtPONumber.Text = Me.txtPONumber.Text
            apInvoiceForm.txtDRNumber.Text = Me.txtDRNumber.Text
            apInvoiceForm.txtBillingAddress.Text = Me.txtBillingNumber.Text
            apInvoiceForm.cbxPaymentTerms.Text = Me.cbxPaymentTerms.Text
            'apInvoiceForm.cbxApprover.Text = Me.cbxApprover.Text
            apInvoiceForm.txtGrandTotal.Text = Me.varGrandTotal
            apInvoiceForm.txtRemarks.Text = Me.txtRemarks.Text
            apInvoiceForm.txtTaxEx.Text = Me.txtGrandTotal.Text
            TransferDataTableData(Me.ItemList, apInvoiceForm.ItemList)
            apInvoiceForm.dgItemList.DataSource = Me.ItemList
            apInvoiceForm.dgItemList.Refresh()

            'Dim sums As Tuple(Of Decimal, Decimal) = apInvoiceForm.CalculateSummationByChargeAccount(cbxChargeAccount.Text)
            'Dim chargeAccountSum As Decimal = sums.Item1
            'Dim grandTotalSum As Decimal = sums.Item2
            'apInvoiceForm.txtTotal.Text = chargeAccountSum.ToString("F2")
            'apInvoiceForm.txtGrandTotal.Text = grandTotalSum.ToString("F2")
            'Dim budgetBalance As Decimal = apInvoiceForm.total - chargeAccountSum
            'txtBudgetBalance.Text = budgetBalance.ToString("F2")
            apInvoiceForm.dgvAttachment.DataSource = Me.dgvAttachment.DataSource
            apInvoiceForm.gbxDetails.Enabled = True
            apInvoiceForm.btnSave.Enabled = True
            apInvoiceForm.btnCancel.Enabled = True
            apInvoiceForm.btnAdd.Enabled = False
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub
    Private Sub TransferDataTableData(sourceTable As DataTable, targetTable As DataTable)

        If targetTable Is Nothing Then
            targetTable = New DataTable()
        End If

        targetTable.Clear()

        For Each row As DataRow In sourceTable.Rows
            targetTable.ImportRow(row)
        Next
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


    Private Sub btnAttachFile_Click(sender As Object, e As EventArgs) Handles btnAttachFile.Click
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



    Private Sub dgAttachmentListPopulate()

        If dgvSearchFields.Rows.Count > 0 Then
            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & varLink & ""

            dtAttachments = funExecuteQuery(strSQLAttachment)

            boolDataGridViewCellClickAttachment = False
            dgvAttachment.DataSource = dtAttachments
            boolDataGridViewCellClickAttachment = True

            If dtAttachments.Rows.Count > 0 Then
                If Not dgvAttachment.CurrentCell Is Nothing And lngDataGridIndex < dtAttachments.Rows.Count Then
                    dgvAttachment.CurrentCell = dgvAttachment.Rows(lngDataGridIndex).Cells(1)
                End If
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
                If Not dgvAttachment.CurrentCell Is Nothing And lngDataGridIndex < dtAttachments.Rows.Count Then
                    dgvAttachment.CurrentCell = dgvAttachment.Rows(lngDataGridIndex).Cells(1)
                End If
            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If

        End If

    End Sub
    Private Sub subArrangeGridAttachment()
        With dgvAttachment
            .Columns("Data Image").Width = 100
            .Columns("Data Name").Width = 100
            .Columns("Data Type").Width = 100
        End With
    End Sub
    Private Sub dgItemlistPopulate()

        If dgvSearchFields.Rows.Count > 0 Then
            strSQLItem = "Select a.UniqueID, a.[Item ID], b.Name As 'Item', a.[Charge Account ID], a.[Second Account ID], c.Name As 'Charge Account', f.Name As 'Second Account', a.Quantity, a.[Item Unit ID], d.Name As 'Item Unit', a.Price, a.[TAX Code ID], e.Name As 'Tax Name', e.Rate As 'Tax Rate', a.[Sub-Total Tax Ex] As 'Sub-Total', a.[Sub-Total Tax Inc] As 'Tax Included', Credit, Debit  " &
"FROM [Transaction Items] As a " &
"Inner Join Item As b on a.[Item ID] = b.ID " &
"Inner Join Budget As c on a.[Charge Account ID] = c.ID " &
"Inner Join Budget As f on a.[Second Account ID] = f.ID " &
"Inner Join [Item Unit] As d on a.[Item Unit ID] = d.ID " &
"Inner Join [Tax Code] As e on a.[TAX Code ID] = e.ID " &
"Where a.Active = 1 And a.[Link ID] = " & varLink & ""


            dtItemList = funExecuteQuery(strSQLItem)

            boolDataGridViewCellClickItem = False
            dgItemList.DataSource = dtItemList
            boolDataGridViewCellClickItem = True
            subDataGridViewCellClickItem()

            If dtItemList.Rows.Count > 0 Then

            End If
        Else
            strSQLItem = "Select a.UniqueID, a.[Item ID], b.Name As 'Item', a.[Charge Account ID], a.[Second Account ID], c.Name As 'Charge Account', f.Name As 'Second Account', a.Quantity, a.[Item Unit ID], d.Name As 'Item Unit', a.Price, a.[TAX Code ID], e.Name As 'Tax Name', e.Rate As 'Tax Rate', a.[Sub-Total Tax Ex] As 'Sub-Total', a.[Sub-Total Tax Inc] As 'Tax Included', Credit, Debit " &
"FROM [Transaction Items] As a " &
"Inner Join Item As b on a.[Item ID] = b.ID " &
"Inner Join Budget As c on a.[Charge Account ID] = c.ID " &
"Inner Join Budget As f on a.[Second Account ID] = f.ID " &
"Inner Join [Item Unit] As d on a.[Item Unit ID] = d.ID " &
"Inner Join [Tax Code] As e on a.[TAX Code ID] = e.ID " &
"Where a.Active = 1 And a.[Link ID] = " & 1 & ""
            dtItemList = funExecuteQuery(strSQLItem)

            boolDataGridViewCellClickItem = False
            dgItemList.DataSource = dtItemList
            boolDataGridViewCellClickItem = True

            If dtItemList.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If
        End If


    End Sub
    Private Sub subArrangeGridItem()
        With dgItemList
            .Columns("Item ID").Visible = False
            .Columns("Item").Width = 100
            .Columns("Charge Account ID").Visible = False
            .Columns("Charge Account").Width = 100
            .Columns("Second Account ID").Visible = False
            .Columns("Second Account").Width = 100
            .Columns("Quantity").Width = 100
            .Columns("Item Unit ID").Visible = False
            .Columns("Item Unit").Width = 0
            .Columns("Price").Width = 100
            .Columns("TAX Code ID").Visible = False
            .Columns("Tax Name").Visible = False
            .Columns("Tax Rate").Visible = False
            .Columns("Sub-Total").Width = 100
            .Columns("Tax Included").Visible = False

        End With
    End Sub
    Private Sub cellclickwithCharge()
        If dgItemList.CurrentCell IsNot Nothing AndAlso dgItemList.CurrentCell.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgItemList.Rows(dgItemList.CurrentCell.RowIndex)

            ' Populate the fields with the data from the selected row
            cbxItemlist.Text = row.Cells("Item").Value.ToString()
            cbxChargeAccount.Text = row.Cells("Charge Account").Value.ToString()
            txtQty.Text = row.Cells("Quantity").Value.ToString()
            txtItemPrice.Text = row.Cells("Price").Value.ToString()
            cbxUnitList.Text = row.Cells("Item Unit").Value.ToString()
            txtSubtotal.Text = row.Cells("Sub-Total").Value.ToString()
            cbxTaxCode.Text = row.Cells("Tax Name").Value.ToString()
            txtTaxRate.Text = row.Cells("Tax Rate").Value.ToString()
            ' Update varItemID with the Item ID from the selected row
            txtItemID.Text = row.Cells("Item ID").Value.ToString()

            ' Update txtItemID, txtBudgetID, txtUnitID with their respective values
            txtTaxCodeID.Text = row.Cells("TAX Code ID").Value.ToString()
            txtBudgetID.Text = row.Cells("Charge Account ID").Value.ToString()
            txtUnitID.Text = row.Cells("Item Unit ID").Value.ToString()
        End If
    End Sub
    Private Sub dgItemList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgItemList.CurrentCellChanged
        If boolDataGridViewCellClickItem Then
            cellclickwithCharge()
        End If
    End Sub

    Public Function CalculateSummationByChargeAccount(selectedChargeAccount As String) As Tuple(Of Decimal, Decimal)
        'Dim chargeAccountSum As Decimal = 0
        'Dim grandTotalSum As Decimal = 0
        'Dim taxexcluded As Decimal = 0

        'Try
        '    ' Loop through the DataTable and sum the "Sub Total" for the matching "Charge Account" and the grand total
        '    For Each row As DataRow In dtItemList.Rows
        '        If row.RowState <> DataRowState.Deleted Then
        '            Dim subTotal As Decimal = Convert.ToDecimal(row("Tax Included"))
        '            grandTotalSum += subTotal
        '            If row("Charge Account").ToString() = selectedChargeAccount Then
        '                chargeAccountSum += subTotal
        '            End If

        '        End If
        '        If row.RowState <> DataRowState.Deleted Then
        '            Dim taxex As Decimal = Convert.ToDecimal(row("Sub-Total"))
        '            taxexcluded += taxex
        '        End If
        '    Next
        '    ' Handle the exception if needed, or simply log it
        'End Try
        'varTaxEx = taxexcluded
        'Return Tuple.Create(chargeAccountSum, grandTotalSum)

    End Function
    Private Sub btnAddSearchField_Click(sender As Object, e As EventArgs) Handles btnAddSearchField.Click
        ' Get the values from the input fields
        Dim item As String = cbxItemlist.Text
        Dim chargeAccount As String = cbxChargeAccount.Text
        Dim qty As Decimal
        Dim unitPrice As Decimal
        Dim unit As String = cbxUnitList.Text
        Dim subTotal As Decimal
        Dim taxSubtotal As Decimal
        Dim itemID As String = txtItemID.Text
        Dim unitID As String = txtUnitID.Text
        Dim chargeAccountID As String = txtBudgetID.Text
        Dim taxRate As Decimal




        ' Validate and parse input values
        If Decimal.TryParse(txtQty.Text, qty) AndAlso Decimal.TryParse(txtItemPrice.Text, unitPrice) AndAlso Decimal.TryParse(txtTaxRate.Text, taxRate) Then

            Dim taxMultiplier As Decimal = taxRate / 100
            Dim taxPrice As Decimal = unitPrice * taxMultiplier
            Dim taxedPrice As Decimal = taxPrice + unitPrice
            taxSubtotal = taxedPrice * qty
            subTotal = qty * unitPrice
        Else
            MessageBox.Show("Please enter valid Quantity and Unit Price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Format the Sub Total to 2 decimal places
        Dim formattedSubTotal As String = subTotal.ToString("F2")

        dtItemList.Rows.Add(itemID, item, chargeAccountID, chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, formattedSubTotal, taxSubtotal)


        dgItemList.DataSource = dtItemList ' Reassign the DataSource

        ' Recalculate the summation and update the budget balance
        Dim selectedValue As String = cbxChargeAccount.Text
        UpdateBudgetBalance(selectedValue)
        subArrangeGridItem()
    End Sub


    Private Sub dgItemList_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles dgItemList.RowsRemoved
        Try
            Dim selectedValue As String = cbxChargeAccount.SelectedItem.ToString()
            UpdateBudgetBalance(selectedValue)
        Catch ex As System.Data.RowNotInTableException
            ' Handle the exception if needed, or simply log it
        End Try
    End Sub

    Private Sub dgItemList_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles dgItemList.RowsAdded
        Try
            Dim selectedValue As String = cbxChargeAccount.SelectedItem.ToString()
            UpdateBudgetBalance(selectedValue)
        Catch ex As System.Data.RowNotInTableException
            ' Handle the exception if needed, or simply log it
        End Try
    End Sub

    Private Sub btnRemoveSearchField_Click(sender As Object, e As EventArgs) Handles btnRemoveSearchField.Click
        ' Check if any row is selected
        If dgItemList.SelectedRows.Count > 0 Then
            ' Remove the selected row from the DataTable
            For Each row As DataGridViewRow In dgItemList.SelectedRows
                If row.Index >= 0 AndAlso row.Index < dtItemList.Rows.Count Then
                    dtItemList.Rows.RemoveAt(row.Index)
                End If
            Next


            Try
                Dim selectedValue As String = cbxChargeAccount.SelectedItem.ToString()
                UpdateBudgetBalance(selectedValue)
            Catch ex As System.Data.RowNotInTableException

            End Try
        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        dgItemList.DataSource = dtItemList
    End Sub
    Private Sub subComboBoxLoadforTwoColumn(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox, ByVal IDdisplay As TextBox)
        Try
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & ", " & strDatabaseColumnTwo & " FROM [" & strDatabaseTable & "] WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            Dim columnMapping As New Dictionary(Of String, String)
            Dim columnMappingTwo As New Dictionary(Of String, String)
            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
                    Dim columnThreeValue As String = dt.Rows(i)(strDatabaseID).ToString()
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                    columnMapping(columnValue) = columnTwoValue
                    columnMappingTwo(columnValue) = columnThreeValue
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
                txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())
                IDdisplay.Text = columnMappingTwo(cbxParam.SelectedItem.ToString())
            End If
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedValue As String = cbxParam.SelectedItem.ToString()
                                                          If columnMapping.ContainsKey(selectedValue) Then
                                                              txtDisplay.Text = columnMapping(selectedValue)
                                                          End If
                                                          If columnMappingTwo.ContainsKey(selectedValue) Then
                                                              IDdisplay.Text = columnMappingTwo(selectedValue)
                                                          End If
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub subComboBoxLoadforTwoColumn(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
        Try
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & ", " & strDatabaseColumnTwo & " FROM [" & strDatabaseTable & "] WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            Dim columnMapping As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                    columnMapping(columnValue) = columnTwoValue
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
                txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())
            End If
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedValue As String = cbxParam.SelectedItem.ToString()
                                                          If columnMapping.ContainsKey(selectedValue) Then
                                                              txtDisplay.Text = columnMapping(selectedValue)
                                                          End If
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If varName = "" Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            Else
                Me.Dispose()
            End If
        Else
            Me.Dispose()
        End If
    End Sub

    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQty.KeyPress, txtItemPrice.KeyPress
        If Char.IsControl(e.KeyChar) Then
            Exit Sub
        End If

        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
            Exit Sub
        End If

        Dim textBox As TextBox = CType(sender, TextBox)

        If e.KeyChar = "."c AndAlso textBox.Text.Contains(".") Then
            e.Handled = True
            Exit Sub
        End If

        If textBox.Text.Contains(".") Then
            Dim parts() As String = textBox.Text.Split("."c)
            If parts.Length > 1 AndAlso parts(1).Length >= 3 AndAlso textBox.SelectionStart > textBox.Text.IndexOf("."c) Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged, txtItemPrice.TextChanged
        Dim Value As Decimal
        Dim qty As Decimal


        Decimal.TryParse(txtItemPrice.Text, Value)
        Decimal.TryParse(txtQty.Text, qty)


        Dim Subtotal As Decimal = qty * Value

        txtSubtotal.Text = Subtotal.ToString("F2")
    End Sub

    Private Sub subdatagridviewload()
        Dim parameters() As SqlParameter
        Dim condition As String = "Request for Payment"
        strSQL = "SELECT a.[ID], a.[Link ID], a.[AP AR], a.[Document Type ID], " &
    "a.[Requested By], a.[Requested Date], a.[Vendor ID], " &
    "a.[Reference Number], a.[P.O. Number], a.[D.R. Number], a.[Billing Number], " &
    "a.[Billing Date], a.[Billing Due Date], a.[Payment Terms ID], a.[Payment Method ID], " &
    "a.[Total], a.[Remarks], a.[Status], a.[Active], a.[Created By], " &
    "a.[Created Date], a.[Modify By], a.[Modify Date], " &
        "b.Name AS 'Document Type', " &
    "d.Name AS 'Vendor', " &
    " g.Name AS 'Payment Terms', " &
    "e.Name As 'Payment Method', " &
    "h.[First Name] + ' ' + h.[Middle Name] + ' ' + h.[Last Name] AS 'Requestor' " &
    "FROM [dbo].[AP AR] AS a " &
    "INNER JOIN [Payment Method] As e On a.[Payment Method ID] = e.ID " &
        "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
    "INNER JOIN [Vendor] AS d ON a.[Vendor ID] = d.ID " &
    "INNER JOIN [Payment Terms] AS g ON a.[Payment Terms ID] = g.ID " &
    "INNER JOIN [Employee] AS h ON a.[Requested By] = h.ID " &
    "WHERE a.Active = 1 and LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%'"
        parameters = {
                New SqlParameter("@condition", Condition)
                }

        dt = funExecuteQueryImage(strSQL, parameters)

        boolDataGridViewCellClick = False
        dgvSearchFields.DataSource = dt
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
            If Not dgItemList.CurrentCell Is Nothing And lngDataGridIndex < dt.Rows.Count Then
                dgvSearchFields.CurrentCell = dgvSearchFields.Rows(lngDataGridIndex).Cells(2)
            End If

        Else
            subButtonEnable(True, False, False, False, False)
            ' Handle case when dtAttachments.Rows.Count <= 0
        End If
    End Sub
    Private Sub dgListItem_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgItemList.CurrentCellChanged
        If boolDataGridViewCellClickItem Then
            subDataGridViewCellClickItem()
        End If
    End Sub
    Private Sub subDataGridViewCellClickItem()
        If Not dgItemList.CurrentCell Is Nothing Then


        End If
    End Sub
    Private Sub dgList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvSearchFields.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgvSearchFields.CurrentCell Is Nothing Then
            varID = dgvSearchFields.Item("ID", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varLink = dgvSearchFields.Item("Link ID", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varAPAR = dgvSearchFields.Item("AP AR", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varDocumentType = dgvSearchFields.Item("Document Type", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varRequestedBy = dgvSearchFields.Item("Requestor", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varRequestedDate = dgvSearchFields.Item("Requested Date", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varVendor = dgvSearchFields.Item("Vendor", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varReference = dgvSearchFields.Item("Reference Number", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varPO = dgvSearchFields.Item("P.O. Number", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varDR = dgvSearchFields.Item("D.R. Number", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varBillingNumber = dgvSearchFields.Item("Billing Number", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varBillingDate = dgvSearchFields.Item("Billing Date", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varBillingDueDate = dgvSearchFields.Item("Billing Due Date", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varPaymentTerms = dgvSearchFields.Item("Payment Terms", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varPaymentMethod = dgvSearchFields.Item("Payment Method", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varTotal = dgvSearchFields.Item("Total", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varRemarks = dgvSearchFields.Item("Remarks", dgvSearchFields.CurrentRow.Index).Value.ToString()
            varStatus = dgvSearchFields.Item("Status", dgvSearchFields.CurrentRow.Index).Value.ToString()

            cbxPaymentMethod.Text = varPaymentMethod
            cbxRequestor.Text = varRequestedBy
            dtpRequestDate.Value = varRequestedDate
            cbxVendorCustomer.Text = varVendor
            txtReferenceNumber.Text = varReference
            txtPONumber.Text = varPO
            txtDRNumber.Text = varDR
            txtBillingNumber.Text = varBillingNumber
            dtpBillingDate.Value = varBillingDate
            dtpBillingDueDate.Value = varBillingDueDate
            cbxPaymentTerms.Text = varPaymentTerms
            txtRemarks.Text = varRemarks
            lblStatus.Text = varStatus
            ' Display or use the variables as needed
            dgItemlistPopulate()
            dgAttachmentListPopulate()

        End If
    End Sub

    Private Sub subArrangeGridAPAR()
        With dgvSearchFields

            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("Document Type ID").Visible = False
            .Columns("Requested Date").Visible = False
            .Columns("Reference Number").Visible = False
            .Columns("P.O. Number").Visible = False
            .Columns("D.R. Number").Visible = False
            .Columns("Billing Number").Visible = False
            .Columns("Billing Date").Visible = False
            .Columns("Billing Due Date").Visible = False
            .Columns("Payment Terms ID").Visible = False
            .Columns("Total").Visible = False
            .Columns("Remarks").Visible = False
            .Columns("Active").Visible = False
            .Columns("Created By").Visible = False
            .Columns("Created Date").Visible = False
            .Columns("Modify By").Visible = False
            .Columns("Modify Date").Visible = False
            .Columns("Requested By").Visible = False
            .Columns("Vendor ID").Visible = False

            .Columns("Payment Method ID").Visible = False
            .Columns("Payment Method").Visible = False
            .Columns("Payment Terms").Visible = False



            .Columns("AP AR").Width = 100


            .Columns("Status").Width = 100


            .Columns("Requestor").Width = 150

            .Columns("Vendor").Width = 100
        End With
    End Sub

    Private Sub subFormLoad()
        subdatagridviewload()
        subArrangeGridAPAR()
        dgItemlistPopulate()
        dgAttachmentListPopulate()
        subArrangeGridAttachment()
        subArrangeGridItem()


        gbxList.Enabled = True
        gbxDetails.Enabled = False

        boolAdd = True
        txtSearch.Focus()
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
    Private Function funGetIDt(strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long
        If boolDataGridViewCellClick Then
            ' Split the concatenated value into separate parts
            Dim parts() As String = cbxParam.Text.Split(" "c)
            Dim firstName As String = If(parts.Length > 0, parts(0), String.Empty)
            Dim middleName As String = If(parts.Length > 1, parts(1), String.Empty)
            Dim lastName As String = If(parts.Length > 2, parts(2), String.Empty)

            ' Construct the SQL query to get the ID based on the split values
            Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([First Name] = @FirstName) AND ([Middle Name] = @MiddleName) AND ([Last Name] = @LastName)"
            Using cmd As New SqlCommand(query, transaction.Connection, transaction)
                cmd.Parameters.AddWithValue("@FirstName", firstName)
                cmd.Parameters.AddWithValue("@MiddleName", middleName)
                cmd.Parameters.AddWithValue("@LastName", lastName)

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

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If cbxRequestor.Text = "" Then
            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

                Try
                    ' Insert or update [AP AR] table
                    Dim refID As String
                    If boolAdd Then
                        refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")
                        Dim apArInsertCommand As String = "INSERT INTO [AP AR] ([Link ID], [AP AR], [Document Type ID], [Requested By], [Requested Date], [Vendor ID], [Reference Number], [P.O. Number], [D.R. Number], [Billing Number], [Billing Date], [Billing Due Date], [Payment Terms ID], [Payment Method ID], [Total], [Remarks], [Status], [Active], [Created By], [Created Date]) " &
                                                      "VALUES (@LinkID, @AP_AR, @DocumentType, @RequestedBy, @RequestedDate, @VendorID, @ReferenceNumber, @PONumber, @DRNumber, @BillingNumber, @BillingDate, @BillingDueDate, @PaymentTermsID, @PaymentMethodID, @Total, @Remarks, @Status, 1, @CreatedBy, GETDATE())"
                        Dim apArParameters As SqlParameter() = {
                        New SqlParameter("@LinkID", refID),
                        New SqlParameter("@AP_AR", "Request for Payment"),
                        New SqlParameter("@DocumentType", funGetID("Name", "Document Type", cbxApprover, transaction)),
                        New SqlParameter("@RequestedBy", funGetIDt("Employee", cbxRequestor, transaction)),
                        New SqlParameter("@RequestedDate", dtpRequestDate.Value),
                        New SqlParameter("@VendorID", funGetID("Name", "Vendor", cbxVendorCustomer, transaction)),
                        New SqlParameter("@ReferenceNumber", txtReferenceNumber.Text),
                        New SqlParameter("@PONumber", txtPONumber.Text),
                        New SqlParameter("@DRNumber", txtDRNumber.Text),
                        New SqlParameter("@BillingNumber", txtBillingNumber.Text),
                        New SqlParameter("@BillingDate", dtpBillingDate.Value),
                        New SqlParameter("@BillingDueDate", dtpBillingDueDate.Value),
                        New SqlParameter("@PaymentTermsID", funGetID("Name", "Payment Terms", cbxPaymentTerms, transaction)),
                        New SqlParameter("@PaymentMethodID", funGetID("Name", "Payment Method", cbxPaymentMethod, transaction)),
                        New SqlParameter("@Total", Decimal.Parse(txtGrandTotal.Text)),
                        New SqlParameter("@Remarks", txtRemarks.Text),
                        New SqlParameter("@Status", "Requested"),
                        New SqlParameter("@CreatedBy", strUser)
                    }

                        If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                            Throw New Exception("Failed to insert into [AP AR] table.")
                        End If
                    Else
                        refID = varLink
                        Dim apArUpdateCommand As String = "UPDATE [AP AR] SET [Document Type ID] = @DocumentType, [Requested By] = @RequestedBy, [Requested Date] = @RequestedDate, [Vendor ID] = @VendorID, [Reference Number] = @ReferenceNumber, [P.O. Number] = @PONumber, [D.R. Number] = @DRNumber, [Billing Number] = @BillingNumber, [Billing Date] = @BillingDate, [Billing Due Date] = @BillingDueDate, [Payment Terms ID] = @PaymentTermsID, [Payment Method ID] = @PaymentMethodID, [Total] = @Total, [Remarks] = @Remarks, [Status] = @Status, [Modify By] = @ModifyBy, [Modify Date] = GETDATE() WHERE ID = @ID"
                        Dim apArUpdateParameters As SqlParameter() = {
                        New SqlParameter("@ID", dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value),
                        New SqlParameter("@DocumentType", funGetID("Name", "Document Type", cbxApprover, transaction)),
                        New SqlParameter("@RequestedBy", funGetIDt("Employee", cbxRequestor, transaction)),
                        New SqlParameter("@RequestedDate", dtpRequestDate.Value),
                        New SqlParameter("@VendorID", funGetID("Name", "Vendor", cbxVendorCustomer, transaction)),
                        New SqlParameter("@ReferenceNumber", txtReferenceNumber.Text),
                        New SqlParameter("@PONumber", txtPONumber.Text),
                        New SqlParameter("@DRNumber", txtDRNumber.Text),
                        New SqlParameter("@BillingNumber", txtBillingNumber.Text),
                        New SqlParameter("@BillingDate", dtpBillingDate.Value),
                        New SqlParameter("@BillingDueDate", dtpBillingDueDate.Value),
                        New SqlParameter("@PaymentTermsID", funGetID("Name", "Payment Terms", cbxPaymentTerms, transaction)),
                        New SqlParameter("@PaymentMethodID", funGetID("Name", "Payment Method", cbxPaymentMethod, transaction)),
                        New SqlParameter("@Total", Decimal.Parse(txtGrandTotal.Text)),
                        New SqlParameter("@Remarks", txtRemarks.Text),
                        New SqlParameter("@Status", "Requested"),
                        New SqlParameter("@ModifyBy", strUser)
                    }

                        If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                            Throw New Exception("Failed to update [AP AR] table.")
                        End If


                        ' Delete existing records in [Transaction Items] and [Attachment] tables
                        Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
                        Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}
                        funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction)


                        Dim deleteAttachmentsCommand As String = "DELETE FROM Attachment WHERE [Link ID] = @LinkID"
                        Dim deleteAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}
                        funExecuteNoneQueryTransaction(deleteAttachmentsCommand, deleteAttachmentsParameters, transaction)
                    End If
                    ' Insert into [Transaction Items] table (Loop through dgItemList)
                    For Each row As DataGridViewRow In dgItemList.Rows
                        If Not row.IsNewRow Then
                            Dim uniqueID As String = row.Cells("UniqueID").Value.ToString()
                            Dim itemID As String = row.Cells("Item ID").Value.ToString()
                            Dim chargeAccountID As String = row.Cells("Charge Account ID").Value.ToString()
                            Dim secondAccountID As String = row.Cells("Second Account ID").Value.ToString()
                            Dim quantity As Decimal = Decimal.Parse(row.Cells("Quantity").Value.ToString())
                            Dim unitID As String = row.Cells("Item Unit ID").Value.ToString()
                            Dim unitPrice As Decimal = Decimal.Parse(row.Cells("Price").Value.ToString())
                            Dim taxID As String = row.Cells("TAX Code ID").Value.ToString()
                            Dim taxName As String = row.Cells("Tax Name").Value.ToString()
                            Dim taxRate As Decimal = Decimal.Parse(row.Cells("Tax Rate").Value.ToString())
                            Dim taxEx As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                            Dim taxInc As Decimal = Decimal.Parse(row.Cells("Tax Included").Value.ToString())
                            Dim credit As Decimal = Decimal.Parse(row.Cells("Credit").Value.ToString())
                            Dim debit As Decimal = Decimal.Parse(row.Cells("Debit").Value.ToString())
                            Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] (UniqueID, [Link ID], [Item ID], [Charge Account ID], [Second Account ID], [Quantity], [Item Unit ID], [Price], [TAX Code ID], [Tax Name], [Tax Rate], [Sub-Total Tax Ex], [Sub-Total Tax Inc], [Active], [Created By], [Created Date], Credit, Debit) " &
                                                                      "VALUES (@UniqueID, @LinkID, @ItemID, @ChargeAccountID, @SecondAccountID, @Quantity, @ItemUnitID, @UnitPrice, @TaxCodeID, @TaxName, @TaxRate, @TaxEx, @TaxInc, 1, @CreatedBy, GETDATE(), @Credit, @Debit)"

                            Dim transactionItemsParameters As SqlParameter() = {
                            New SqlParameter("@UniqueID", uniqueID),
                            New SqlParameter("@LinkID", refID),
                            New SqlParameter("@ItemID", itemID),
                            New SqlParameter("@ChargeAccountID", chargeAccountID),
                            New SqlParameter("@SecondAccountID", secondAccountID),
                            New SqlParameter("@Quantity", quantity),
                            New SqlParameter("@ItemUnitID", unitID),
                            New SqlParameter("@UnitPrice", unitPrice),
                            New SqlParameter("@TaxCodeID", taxID),
                            New SqlParameter("@TaxName", taxName),
                            New SqlParameter("@TaxRate", taxRate),
                            New SqlParameter("@TaxEx", taxEx),
                            New SqlParameter("@TaxInc", taxInc),
                            New SqlParameter("@CreatedBy", strUser),
                            New SqlParameter("@Credit", credit),
                            New SqlParameter("@Debit", debit)
                        }

                            If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
                                Throw New Exception("Failed to insert into [Transaction Items] table.")
                            End If
                        End If
                    Next
                    ' Insert into Attachment table (Loop through dtAttachments)
                    For Each attachmentRow As DataRow In dtAttachments.Rows
                        Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
                        Dim dataName As String = attachmentRow("Data Name").ToString()
                        Dim dataType As String = attachmentRow("Data Type").ToString()

                        Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type], Active) " &
                                                            "VALUES (@LinkID, @DataImage, @DataName, @DataType, 1)"

                        Dim attachmentParameters As SqlParameter() = {
                        New SqlParameter("@LinkID", refID),
                        New SqlParameter("@DataImage", imageData),
                        New SqlParameter("@DataName", dataName),
                        New SqlParameter("@DataType", dataType)
                    }

                        If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                            Throw New Exception("Failed to insert into Attachment table.")
                        End If
                    Next

                    ' Commit the transaction if all commands succeed
                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    ' Reload or refresh any necessary data
                    subFormLoad()
                Catch ex As Exception
                    ' Rollback the transaction if any error occurs
                    transaction.Rollback()
                    MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    connectionSQL.Close()
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString(), "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
        End Try
    End Sub




    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub


    Private Sub subClearFields()
        cbxRequestor.Text = ""
        txtDepartment.Text = ""

        txtBudgetBalance.Text = ""
        cbxVendorCustomer.Text = ""
        txtReferenceNumber.Text = ""
        txtPONumber.Text = ""
        txtDRNumber.Text = ""
        txtBillingNumber.Text = ""
        cbxPaymentMethod.Text = ""
        cbxPaymentTerms.Text = ""
        cbxApprover.Text = ""
        txtRemarks.Text = ""

        dtpRequestDate.Value = DateTime.Now
        dtpBillingDate.Value = DateTime.Now
        dtpBillingDueDate.Value = DateTime.Now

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

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            ClearDataGridViewRows(dgItemList)
            ClearDataGridViewRows(dgvAttachment)

            subClearFields()
            txtSearch.Text = ""
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbxDetails.Enabled = True
            gbxList.Enabled = False

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub


    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgvSearchFields.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbxDetails.Enabled = True
            gbxList.Enabled = False

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    '    Private Function funDeleteValidate(dbTable As String, dbColumn As String, selectedRow As Object, aliasNmae As String)

    '        dt = funExecuteQuery("SELECT ID FROM " & dbTable & " WHERE (" & dbColumn & " = '" & selectedRow &
    '                                                    "') AND (Active = 1)")

    '        If dt.Rows.Count > 0 Then
    '            MessageBox.Show($"{aliasNmae}", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Stop)
    '            Return False

    '        Else
    '            Return True
    '        End If


    '    End Function
    '    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
    '        If funAccess(lngAccessID, "[Delete]") Then
    '            If Not funDeleteValidate("[Customer]", "[Barangay ID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Barangay is being used in Customer Form!") Then Exit Sub
    '            If Not funDeleteValidate("[Employee]", "[Barangay ID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Barangay is being used in Employee Form!") Then Exit Sub
    '            If Not funDeleteValidate("[Vendor]", "[BarangayID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Barangay is being used in Vendor Form!") Then Exit Sub
    '            If Not funDeleteValidate("[LGU]", "[Barangay ID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Barangay is being used in LGU Maintenance Form!") Then Exit Sub
    '            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
    '                strSQL = "UPDATE " & strTable & " SET Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser &
    '                                     "' WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
    '                strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL),"")
    '                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)
    '                If boolExecuteNoneQuery Then
    '                    lngDataGridIndex = 0
    '                    subFormLoad()
    '                    MessageBox.Show("Deleted successfully!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '                End If
    '            End If

    '        Else
    '            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        End If
    '    End Sub

    '    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
    '        If cbxBudget.Text = "" Then
    '            MessageBox.Show("Please fill-up Name.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            Exit Sub
    '        End If

    '        Try
    '            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

    '                If boolAdd Then

    '                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Name = N'" & funReplace(txtName.Text) &
    '                                                            "')) AND (Active = 1)")

    '                    If dt.Rows.Count > 0 Then
    '                        txtName.Focus()
    '                        MessageBox.Show("Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    '                        Exit Sub
    '                    Else
    '                        strSQL = "INSERT INTO " & strTable & " (Name, Active, [Created By], [Created Date]) " &
    '                                 "VALUES (N'" & funReplace(txtName.Text) &
    '                                 "', 1, '" & strUser & "', GETDATE())"
    '                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL),"")
    '                    End If

    '                Else

    '                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Name = N'" & funReplace(txtName.Text) &
    '                                                            "')) AND (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value &
    '") AND (Active = 1)")
    '                    If dt.Rows.Count > 0 Then
    '                        txtName.Focus()
    '                        MessageBox.Show("Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    '                        Exit Sub
    '                    Else
    '                        strSQL = "UPDATE " & strTable & " SET Name = '" & funReplace(txtName.Text) &
    '                                 "', [Modify By] = '" & strUser & "', [Modify Date] = GETDATE() " &
    '                                 "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
    '                        strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL),"")
    '                    End If
    '                End If
    '                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)
    '                If boolExecuteNoneQuery Then
    '                    subFormLoad()
    '                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

    '                    If strSourceForm = frmAllocation.Text Then
    '                        frmAllocation.subSubdepartmentComboBoxLoad()
    '                    End If
    '                End If

    '            End If

    '        Catch ex As Exception
    '            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        End Try
    '    End Sub

    '    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
    '        subFormLoad()
    '    End Sub

    '    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
    '        Close()
    '    End Sub

    '    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
    '        subSearch()
    '    End Sub
    '    Private Sub subSearch()
    '        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtSearch.Text & "%'")
    '        If dgList.Rows.Count > 0 Then
    '            subButtonEnable(True, True, True, False, False)
    '        Else
    '            subButtonEnable(True, False, False, False, False)
    '        End If
    '    End Sub
    '    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
    '        If boolDataGridViewCellClick Then
    '            subDataGridViewCellClick()
    '        End If
    '    End Sub

    '    Private Sub subDataGridViewCellClick()
    '        If Not dgList.CurrentCell Is Nothing Then
    '            varName = dgList.Item("Name", dgList.CurrentRow.Index).Value
    '            txtName.Text = varName
    '        End If
    '    End Sub

    '    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
    '        If e.KeyCode = Keys.Enter Then
    '            subSearch()
    '        End If
    '    End Sub
End Class