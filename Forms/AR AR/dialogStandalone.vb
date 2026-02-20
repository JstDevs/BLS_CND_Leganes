Imports System.Data.SqlClient
Imports System.IO
Imports System.Text
Imports System.Windows.Controls
Imports System.Windows.Documents

Imports CrystalDecisions.Shared
Imports Org.BouncyCastle.Utilities

Public Class dialogStandalone
    Public Property PrintThe As String
    Dim strSQL, strSQLupdate, strSQLItem, strSQLAttachment As String
    Dim dt, dtMain As DataTable
    Public customerIDt, varLink, vendorIDOB, EmployeeIDOB, EmployeeIDPayee, BankID, DepartmentID As String
    Public dtItemList, dtDVItemList, dtDVTaxList As DataTable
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
    Dim varInvoiceDate, varBillingDueDate As Object
    Dim doccurrentNumber, payeeType As String
    Dim payees As String
    Dim dvManual As String

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click


        If dvManual = "true" Then

            If txtVendor.Text <> "" Then
                If TxtAddress.Text = "" Then
                    MessageBox.Show("Please input Address.", "Embed Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End If

            If TxtAddress.Text <> "" Then
                If txtVendor.Text = "" Then
                    MessageBox.Show("Please input Name.", "Embed Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End If



            Dim transaction As SqlTransaction = Nothing
            connectionSQL.Open()
            transaction = connectionSQL.BeginTransaction()
            Dim newpayeeID As Long

            Dim checkQuery As String = "SELECT ID FROM Customer WHERE LOWER([Name]) = LOWER(@Name)"
            Using checkCmd As New SqlCommand(checkQuery, connectionSQL, transaction)
                checkCmd.Parameters.AddWithValue("@Name", txtVendor.Text)
                Dim existingID = checkCmd.ExecuteScalar()

                If existingID IsNot Nothing AndAlso existingID IsNot DBNull.Value Then
                    ' Found existing customer → update address
                    newpayeeID = Convert.ToInt64(existingID)

                    Dim updateQuery As String = "
                UPDATE Customer 
                SET [Street Address] = @StreetAddress,
                    [Modify By] = @ModifiedBy,
                    [Modify Date] = GETDATE()
                WHERE ID = @ID"
                    Using updateCmd As New SqlCommand(updateQuery, connectionSQL, transaction)
                        updateCmd.Parameters.AddWithValue("@StreetAddress", TxtAddress.Text)
                        updateCmd.Parameters.AddWithValue("@ModifiedBy", strUser)
                        updateCmd.Parameters.AddWithValue("@ID", newpayeeID)
                        updateCmd.Parameters.AddWithValue("@ID", newpayeeID)
                        updateCmd.ExecuteNonQuery()
                    End Using

                Else
                    ' Step 2: Insert new customer
                    Dim customerInsertQuery As String = "
                INSERT INTO Customer ([Name], [Street Address], [Tin], [Contact Person], [Type], [Active], [Created By], [Created Date])
                OUTPUT INSERTED.ID
                VALUES (@Name, @StreetAddress, @Tin, @ContactPerson, @Type, @Active, @CreatedBy, GETDATE())"

                    Using customerCmd As New SqlCommand(customerInsertQuery, connectionSQL, transaction)
                        customerCmd.Parameters.AddWithValue("@Name", txtVendor.Text)
                        customerCmd.Parameters.AddWithValue("@StreetAddress", TxtAddress.Text)
                        customerCmd.Parameters.AddWithValue("@Tin", 0)
                        customerCmd.Parameters.AddWithValue("@ContactPerson", "None")
                        customerCmd.Parameters.AddWithValue("@Type", "Individual")
                        customerCmd.Parameters.AddWithValue("@Active", 1)
                        customerCmd.Parameters.AddWithValue("@CreatedBy", strUser)
                        newpayeeID = Convert.ToInt64(customerCmd.ExecuteScalar())
                    End Using
                End If
            End Using

            frmDisbursementVoucher.payorID = "Individual"

            transaction.Commit()
            connectionSQL.Close()

            frmDisbursementVoucher.customerID = newpayeeID
            frmDisbursementVoucher.LoadCustomer(newpayeeID)


            frmDisbursementVoucher.txtVendor.Text = txtVendor.Text
            frmDisbursementVoucher.txtAddress.Text = TxtAddress.Text



        End If
        frmDisbursementVoucher.txtResp.Text = cbxResponsibility.Text
        frmDisbursementVoucher.ledgerfundid = funGetIDNoTransaction("Name", "Funds", cbxFunds)
        frmDisbursementVoucher.varDept = funGetIDNoTransaction("Name", "Department", cbxResponsibility)
        frmDisbursementVoucher.Button2.Enabled = False

        dtItemList = dtDVItemList
        dtTaxList = dtDVTaxList
        If dtTaxList.Columns.Contains("uniqueID") Then
            dtTaxList.Columns.Remove("uniqueID")
        End If
        frmDisbursementVoucher.dgvSearchFields.DataSource = dtItemList
        frmDisbursementVoucher.dgTaxList.DataSource = dtTaxList


        With frmDisbursementVoucher.dgvSearchFields
            .Columns("resp ID").Visible = False
        End With

        Close()
    End Sub

    Public Sub LoadCommunityTaxCertificateData(customerID As Integer)
        strSQL = "SELECT a.ID, a.Code, a.[First Name], a.[Middle Name], a.[Last Name], " &
                       "a.[Street Address], g.Name AS 'Barangay', h.Name AS 'Municipality', i.Name AS 'Region', a.[ZIP Code], a.[ICR Number] " &
                               "FROM Customer AS a " &
                               "LEFT JOIN Barangay AS g ON a.[Barangay ID] = g.ID " &
                               "LEFT JOIN Municipality AS h ON a.[Municipality ID] = h.Code " &
                               "LEFT JOIN Region AS i ON a.[Region ID] = i.Code " &
                               "WHERE a.ID = @ID AND (LOWER(a.Type) LIKE LOWER(@Type)) "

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
                .txtVendor.Text = row("First Name").ToString() + " " + row("Middle Name").ToString() + " " + row("Last Name").ToString()
                .TxtAddress.Text = row("Street Address").ToString() & ", " & row("Barangay").ToString() & ", " &
                   row("Municipality").ToString() & ", " & row("Region").ToString()
            End With
        End If
    End Sub
    Private Sub hideButtons()
        ' Hide the buttons
        btnAddSearchField.Visible = False
        btnRemoveSearchField.Visible = False
        ' Disable the context menu strip
        contextMenuDGV.Enabled = False
    End Sub
    Private Sub showButtons()
        ' Show the buttons
        btnAddSearchField.Visible = True
        btnRemoveSearchField.Visible = True
        ' Enable the context menu strip
        contextMenuDGV.Enabled = True
    End Sub
    Private Function functionGetID() As Integer
        Dim newID As Integer

        ' SQL query to get the maximum ID from the Attachment table
        Dim strSQL As String = "SELECT ISNULL(MAX(ID), 0) AS MaxID FROM Attachment"

        ' Execute the query
        Dim dtMaxID As DataTable = funExecuteQuery(strSQL)

        ' Get the current maximum ID and increment it for the new ID
        If dtMaxID.Rows.Count > 0 Then
            Dim maxID As Integer = CInt(dtMaxID.Rows(0)("MaxID"))
            newID = maxID + 1 ' Generate a new ID by incrementing the max ID
        Else
            newID = 1 ' If no IDs exist, start from 1
        End If

        Return newID
    End Function
    Private Sub ToolStripButton8_Click(sender As Object, e As EventArgs)
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "Standalone"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub

    'Private Sub btnRemoveSearchField_Click(sender As Object, e As EventArgs) Handles btnRemoveSearchField.Click
    '    ' Check if any row is selected
    '    If dgvSearchFields.SelectedRows.Count > 0 Then
    '        ' Collect unique IDs of selected rows
    '        Dim uniqueIDs As New List(Of String)

    '        For Each row As DataGridViewRow In dgvSearchFields.SelectedRows
    '            If row.Index >= 0 AndAlso row.Index < dtItemList.Rows.Count Then
    '                Dim uniqueID As String = dtItemList.Rows(row.Index)("uniqueID").ToString()
    '                If Not uniqueIDs.Contains(uniqueID) Then
    '                    uniqueIDs.Add(uniqueID)
    '                End If
    '            End If
    '        Next

    '        ' Remove all rows with the collected unique IDs
    '        For Each uniqueID In uniqueIDs
    '            For i As Integer = dtItemList.Rows.Count - 1 To 0 Step -1
    '                If dtItemList.Rows(i)("uniqueID").ToString() = uniqueID Then
    '                    dtItemList.Rows.RemoveAt(i)
    '                End If
    '            Next
    '        Next

    '    Else
    '        MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End If

    '    ' Refresh the DataGridView
    '    dgvSearchFields.DataSource = dtItemList
    'End Sub
    Private Sub btnRemoveSearchField_Click(sender As Object, e As EventArgs) Handles btnRemoveSearchField.Click
        If dgvSearchFields.SelectedRows.Count > 0 Then
            ' Collect the unique IDs to remove
            Dim uniqueIDs As New List(Of String)

            For Each row As DataGridViewRow In dgvSearchFields.SelectedRows
                If row.Index >= 0 AndAlso row.Index < dtItemList.Rows.Count Then
                    Dim id As String = dtItemList.Rows(row.Index)("uniqueID").ToString()
                    If Not uniqueIDs.Contains(id) Then
                        uniqueIDs.Add(id)
                    End If
                End If
            Next

            For Each id In uniqueIDs
                ' Remove from dtItemList
                For i As Integer = dtItemList.Rows.Count - 1 To 0 Step -1
                    If dtItemList.Rows(i)("uniqueID").ToString() = id Then
                        dtItemList.Rows.RemoveAt(i)
                    End If
                Next

                ' Remove from dtDVItemList
                For i As Integer = dtDVItemList.Rows.Count - 1 To 0 Step -1
                    If dtDVItemList.Rows(i)("uniqueID").ToString() = id Then
                        dtDVItemList.Rows.RemoveAt(i)
                    End If
                Next

                ' Remove from dtDVTaxList
                For i As Integer = dtDVTaxList.Rows.Count - 1 To 0 Step -1
                    If dtDVTaxList.Rows(i)("uniqueID").ToString() = id Then
                        dtDVTaxList.Rows.RemoveAt(i)
                    End If
                Next
            Next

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
    Public Sub LoadCommunityTaxCertificateEmployeePayee(customerID As Integer)
        strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, b.Name, a.[Street Address], c.Name as 'Barangay', d.Name As 'Municipality', e.Name As 'Region', a.[ZIP Code]  " &
                 "FROM Employee AS a " &
                 "Inner Join Department As b on a.[Department ID] = b.ID " &
                 "Left Join Barangay as c on a.[Barangay ID] = c.ID " &
                 "Left Join Municipality as d on a.[Municipality ID] = d.Code " &
                 "Left Join Region as e on a.[Region ID] = e.Code " &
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

    End Sub
    Private Sub clearfields()
        txtVendor.Text = ""
        TxtAddress.Text = ""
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
    Private Function funGetIDNoTransaction(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As System.Windows.Forms.ComboBox) As Integer

        strSQL = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)
        Return dt.Rows(0)("ID")
    End Function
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
            cbxResponsibility.Text = department
        End If
    End Sub
    Public Sub LoadCommunityTaxCertificateVendor(vendorID As Integer)
        strSQL = "Select a.Name, a.StreetAddress, b.Name as 'Barangay', c.Name As 'Municipality', d.Name As 'Region', a.ZIPCode " &
             "From Vendor As a " &
             "Left Join Barangay as b on a.BarangayID = b.ID " &
             "Left Join Municipality as c on a.MunicipalityID = c.Code " &
             "Left Join Region as d on a.RegionID = d.Code " &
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
        End If
    End Sub
    ' Pass the current instance of frmFURS to dialogItem
    Private Sub btnAddSearchField_Click(sender As Object, e As EventArgs) Handles btnAddSearchField.Click
        ' Check if the ComboBox values are empty
        If String.IsNullOrWhiteSpace(cbxFunds.Text) OrElse
           String.IsNullOrWhiteSpace(ComboBox2.Text) OrElse
           String.IsNullOrWhiteSpace(ComboBox3.Text) Then

            ' Show a message box if any of the fields are empty
            MessageBox.Show("Please fill Fiscal Year, Fund, and Project fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            ' Pass the parent form and open dialogItem
            boolDataGridViewCellClick = True
            dialogItemStandalone.fundID = funGetIDNoTransaction("Name", "Funds", cbxFunds)
            dialogItemStandalone.fundName = cbxFunds.Text
            dialogItemStandalone.respCentID = funGetIDNoTransaction("Name", "Department", cbxResponsibility)
            boolDataGridViewCellClick = False

            dialogItemStandalone.SetParentForm3(Me)
            dialogItemStandalone.BringToFront()
            dialogItemStandalone.ShowDialog()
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
            dialogItemStandalone.SetParentForm3(Me)
            dialogItemStandalone.BringToFront()
            dialogItemStandalone.ShowDialog()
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
        If cbxFunds.Text = "Trust Fund" Or cbxFunds.Text = "Special Education Fund" Or cbxFunds.Text = "" Or cbxFunds.Text = "20% Development Fund" Then

        Else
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
                dialogItemStandalone.varGrandTotal = grandTotal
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
        End If
    End Function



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
    Private Sub frmFURS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0
        subComboBoxLoadDepartment("Name", "Department", cbxResponsibility)
        subComboBoxLoadNew("Name", "Fiscal Year", ComboBox2)
        subComboBoxLoadNew("Title", "Project", ComboBox3)

        subformLoad()
        dgvSearchFields.ForeColor = Color.Black

        'MessageBox.Show(frmDisbursementVoucher.EmployeeID)
        'MessageBox.Show(frmDisbursementVoucher.EmployeeIDPayee)
        'MessageBox.Show(frmDisbursementVoucher.customerIDd)
        'MessageBox.Show(frmDisbursementVoucher.vendorIDDV)

        lngDataGridIndex = 0
        transactionDataGridView()
        arrangeGridwithCharge()
        ClearDataGridViewRows(dgvSearchFields)
        clearfields()
        'subIdentifyPayeeType()
        LoadCommunityTaxCertificateEmployee(userEmployeeID)
        payees = frmDisbursementVoucher.txtVendor.Text
        dvManual = "false"
        txtVendor.Visible = False
        TxtAddress.Visible = False
        If payees = "" Then
            txtVendor.Visible = True
            TxtAddress.Visible = True
            dvManual = "true"
            txtVendor.ReadOnly = False
            TxtAddress.ReadOnly = False

            Dim dtCustomers As DataTable = funExecuteQuery("SELECT [Name] FROM Customer WHERE Active = 1")
            Dim autoSource As New AutoCompleteStringCollection()

            For Each row As DataRow In dtCustomers.Rows
                autoSource.Add(row("Name").ToString())
            Next

            txtVendor.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            txtVendor.AutoCompleteSource = AutoCompleteSource.CustomSource
            txtVendor.AutoCompleteCustomSource = autoSource

        End If

        showButtons()
        varDept = userDepartmentID
        cbxResponsibility.Enabled = True
        ComboBox2.Enabled = True
        ComboBox3.Enabled = True
        cbxFunds.Enabled = True
        LoadCommunityTaxCertificateDepartment(userDepartmentID)
    End Sub
    Private Sub txtVendor_Leave(sender As Object, e As EventArgs) Handles txtVendor.Leave
        If payees = "" Then
            Dim dt As DataTable = funExecuteQuery("SELECT [Street Address] FROM Customer WHERE Name = N'" & funReplace(txtVendor.Text) & "' AND Active = 1")
            If dt.Rows.Count > 0 Then
                TxtAddress.Text = dt.Rows(0)("Street Address").ToString()
            Else
                TxtAddress.Clear()
            End If
        End If
    End Sub
    Private Sub subIdentifyPayeeType()
        payeeType = "Unidentified"
        If frmDisbursementVoucher.vendorIDDV = "" Then
            If frmDisbursementVoucher.customerIDd = "" Then
                If frmDisbursementVoucher.EmployeeIDPayee = "" Then
                    MessageBox.Show("Error: Payee Type is unidentifiable.")
                    Me.Close()
                Else
                    payeeType = "Employee"
                End If
            Else
                payeeType = "Individual"
            End If
        Else
            payeeType = "Vendor"
        End If
    End Sub
    Private Sub subPopulateFields()
        Select Case payeeType
            Case "Vendor"
                '
            Case "Individual"
                '
            Case "Employee"
                '
        End Select
    End Sub
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As System.Windows.Forms.ComboBox)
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
            cbxParam.Items.Clear()
            cbxParam.Items.Add(("General Fund") & "")
        End If

    End Sub
    Private Sub subformLoad()
        subComboBoxLoad("Name", "Department", cbxResponsibility)
        subComboBoxLoad("Name", "Funds", cbxFunds)
        hideButtons()
        boolAdd = True
        Panel30.Enabled = True
    End Sub
    Private Sub subComboBoxLoadNew(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As System.Windows.Forms.ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next


        End If
    End Sub
    Private Sub subComboBoxLoadDepartment(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As System.Windows.Forms.ComboBox)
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
            'UpdateBudget(rowChargeAccount)
        End If
    End Sub
    Private Function getInvoiceNum(strink As String) As String
        Dim str As String = "Select [Invoice Number] From [Travel Order] Where [ID] = @linkid"
        Dim param As SqlParameter() = {New SqlParameter("@linkid", strink)}

        Dim dt As DataTable = funExecuteQueryImage(str, param)

        Dim data As String = dt(0)("Invoice Number")

        Return data

    End Function
    Private Sub arrangeGridwithCharge()
        With dgvSearchFields
            .Columns("UniqueID").Visible = False
            .Columns("Item ID").Visible = False
            .Columns("Item").Width = 100
            .Columns("Charge Account ID").Visible = False
            .Columns("TAX Code ID").Visible = False
            .Columns("Sub-Total Vat Ex").Visible = False
            .Columns("EWT").Visible = False
            .Columns("EWT Rate").Visible = False
            .Columns("Retention").Visible = False
            .Columns("Retention Rate").Visible = False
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
            .Columns("FPP").DisplayIndex = 8
            .Columns("Remarks").DisplayIndex = 0
            .Columns("Amount Due").Visible = False
            .Columns("Normal Balance").Visible = True
            .Columns("Vatable").Visible = True

            If .Columns.Contains("Resp ID") Then
                .Columns("Resp ID").Visible = False
            End If

            .Columns("Account Code").DisplayIndex = 10

        End With
    End Sub
    Private Sub transactionDataGridView()
        strSQLItem = "SELECT a.UniqueID,
    a.[Item ID],
    b.Name AS 'Item',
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
    a.[Retention],
    a.[Retention Rate],
    a.Discounts,
    a.[Discount Rate],
    a.[Amount Due],
    a.[Price Vat Exclusive],
    a.Remarks,
    a.FPP,
    g.[Account Code],
a.[Normal Balance],
    a.Vatable,
    a.[Vat Exempt], a.[Vat Exempt Value],
a.[Responsibility Center] AS 'resp ID'
FROM [Transaction Items] AS a
LEFT JOIN Item AS b ON a.[Item ID] = b.ID
LEFT JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
LEFT JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
        LEFT JOIN [Transaction Table] AS f ON a.[Link ID] = f.[Link ID]
LEFT JOIN [Chart of Accounts] AS g ON a.[Charge Account ID] = g.ID
        LEFT JOIN [Funds] AS h ON f.[Funds ID] = h.ID
LEFT JOIN Department AS i ON i.ID = a.[Responsibility Center]
WHERE a.Active = 1 AND a.[Link ID] = " & 1 & ""
        dtItemList = funExecuteQuery(strSQLItem)
        boolDataGridViewCellClickItem = True


        dgvSearchFields.DataSource = dtItemList
        dgvSearchFields.Columns("Remarks").ReadOnly = False
        dgvSearchFields.Columns("FPP").ReadOnly = False


        strSQLItem = "SELECT a.ID, a.[Link ID], a.UniqueID,
            a.[Item ID],
            b.Name AS 'Item',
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
    a.[Retention],
    a.[Retention Rate],
            a.Discounts,
            a.[Discount Rate],
            a.[Amount Due],
            a.[Price Vat Exclusive],
            a.Remarks,
            a.FPP,
            f.[Invoice Number],
            g.[Account Code],
            g.[Normal Balance],
    a.Vatable,
   a.[Vat Exempt], a.[Vat Exempt Value],
        f.[Responsibility Center] AS 'resp ID'
 
        FROM [Transaction Items] AS a
        LEFT JOIN Item AS b ON a.[Item ID] = b.ID
        LEFT JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
        LEFT JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
        LEFT JOIN [Transaction Table] AS f ON a.[Link ID] = f.[Link ID]
        LEFT JOIN [Chart of Accounts] AS g ON a.[Charge Account ID] = g.ID
        LEFT JOIN [Funds] AS h ON f.[Funds ID] = h.ID
LEFT JOIN Department AS i ON i.ID = a.[Responsibility Center]
        WHERE a.Active = 1 AND a.[Link ID] = 1 "

        dtDVItemList = funExecuteQuery(strSQLItem)

        strSQLItem = "SELECT 
                                a.UniqueID, a.[Tax Name], a.[Tax Rate], 
                                    a.[EWT Rate], a.[EWT] AS [EWT Total],
                                    a.[Withheld Amount] AS [Total Withheld Amount],
                                    a.[Retention Rate], a.[Retention] AS [Retention Total], a.[Vat Exempt]
                                FROM 
                                    [Transaction Items] AS a
                                WHERE 
                                    a.[Link ID] = 1"

        dtDVTaxList = funExecuteQuery(strSQLItem)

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
LOWER(b.[Name]) LIKE '%Fund Utilization Request%' And a.[Version] = " & varTransactionApprovalVersion & ""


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
                              "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Fund Utilization Request%'"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt32(0)
                Else
                    Throw New Exception("Approval Error: Please verify if an approval for 'Fund Utilization Request and Status' exists. If none, please add the necessary approval. If the issue persists, contact your system administrator or support provider.")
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


        Dim strStoredProcedure() As String = {"SP_OBligation_Request"}
        Dim strSqlParameter() As String = {"@linkID"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"Obligation_Request.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmFURS")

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
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmFURS")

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