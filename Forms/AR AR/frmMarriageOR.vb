Imports System.Data.SqlClient
Imports System.IO
Imports System.Runtime.InteropServices.ComTypes
Imports System.Text
Imports System.Windows.Documents
Imports System.Windows.Forms.LinkLabel
Imports CrystalDecisions.Shared
Imports Org.BouncyCastle.Utilities.Collections


Public Class frmMarriageOR


    Public Property PrintThe As String
    Dim strSQL, strSQLTotal, strSQLAttachment, varLinkID, strSQLItem As String
    Dim lngAccessID As Long = 34
    Dim lngDataGridIndex As Long
    Dim boolAdd As Boolean
    Dim varName, varDepartmentID, varTotalAmount, doccurrentNumber As String
    Dim dt, dt2, dtTotal, dtItemList, dtAttachments As DataTable
    Dim varTotalCredit, varTotalDebit As Decimal
    Dim totalWithheldHeader, totalEWTHeader As Decimal
    Dim withheld, ewt, vat, ewtrate, subtotal, credit, debit, discount, amountdue, vatex As Decimal
    Dim varCBX, varPaymentType, varIDID, varCustomer, varInvoiceNumber, varBillingAddress, varShippingAddress, varPaymentMethod, varAmountReceived As String
    Dim varID, varLink, varAPAR, varDocumentType, varRequestedBy, varVendor, varReference, varPO, varDR, varBillingNumber As String
    Dim BurialType, Requestor, Customer, Customer2 As String
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim approvalText, varApprovalLink, varTransactionApprovalVersion As String
    Dim dtApproval As DataTable
    Dim boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAttachment, boolDataGridViewCellClickItem As Boolean
    Dim DocumentID As String
    Private dtGeneralLedgerDV As New DataTable
    Dim accountCode, accountName As String
    Public dtAttachmentsDV As New DataTable
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        subTriggerButtonPrint(dgvSearchFields)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub txtAmountReceived_TextChanged(sender As Object, e As EventArgs) Handles txtAmountReceived.TextChanged
        Dim Balance As Decimal = If(Decimal.TryParse(txtPrice.Text, Balance), Balance, 0)
        Dim Payment As Decimal = If(Decimal.TryParse(txtAmountReceived.Text, Payment), Payment, 0)
        If Payment > Balance Then
            MessageBox.Show("Payment should not exceed the Price")
            txtAmountReceived.Text = 0
        Else
            txtRemainingBalance.Text = Balance - Payment
        End If
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Dim varRequestedDate, varBillingDate, varBillingDueDate As Object




    Private Sub btnShowList_Click(sender As Object, e As EventArgs) Handles btnShowList.Click
        dialogList.condition = "Employee"
        dialogList.strForm = "DisbursementPayee"
        dialogList.strType = "EmployeeOBR"
        dialogList.BringToFront()
        dialogList.ShowDialog()
    End Sub

    Dim varPaymentTerms, varApprover, varTotal, varRemarks, varStatus As String
    Dim varItem, varChargeAccount, varQuantity, varPrice, varSubTotal, varUnit, varRemainingBalance As String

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
     "[Customer Name] LIKE '%{0}%'",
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

    Dim eachtotaltaxincluded, subtotaltaxincluded, subtotaltaxexcluded As Decimal

    Private Sub txtPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged
        Dim AmountReceived As Double = If(Decimal.TryParse(txtAmountReceived.Text, AmountReceived), AmountReceived, 0)
        Dim AmountToPay As Double = If(Decimal.TryParse(txtPrice.Text, AmountReceived), AmountReceived, 0)
        txtRemainingBalance.Text = AmountToPay - AmountReceived
    End Sub

    Private Sub SubChangeShowedBtn(Show As String)
        Select Case Show
            Case "Default"
                SubTriggerBtn(True, False, False, False, False, True, False)
            Case "Default2"
                SubTriggerBtn(True, True, True, False, False, True, False)
            Case "Editing"
                SubTriggerBtn(False, False, False, True, True, False, True)
            Case "Adding"
                SubTriggerBtn(False, False, False, True, True, False, True)
        End Select
    End Sub
    Private Sub SubTriggerBtn(Add As Boolean, Edit As Boolean, Delete As Boolean, Save As Boolean, Cancel As Boolean, Searchfield As Boolean, Details As Boolean)
        btnAdd.Enabled = Add
        btnEdit.Enabled = Edit
        btnDelete.Enabled = Delete
        btnSave.Enabled = Save
        btnCancel.Enabled = Cancel
        dgvSearchFields.Enabled = Searchfield
        gbxList.Enabled = Searchfield
        pnlAttachment.Enabled = Details
        Panel3.Enabled = Details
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

    End Sub

    Private Sub dgvSearchFields_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSearchFields.CellClick
        Dim selectedRow As DataGridViewRow = dgvSearchFields.SelectedRows(0)
        varLinkID = selectedRow.Cells("Link ID").Value
        varLink = varLinkID
        varStatus = selectedRow.Cells("Status").Value
        Dim total As Decimal = selectedRow.Cells("Total").Value
        txtPrice.Text = selectedRow.Cells("Total").Value
        txtAmountReceived.Text = total
        txtRemarks.Text = selectedRow.Cells("Remarks").Value
        txtInvoiceNumber.Text = selectedRow.Cells("Invoice Number").Value


        strSQL = "Select a.*,b.[First Name]+', '+b.[Middle Name]+', '+b.[Last Name] as [Customer Name],c.[First Name]+', '+c.[Middle Name]+', '+c.[Last Name] as [Mary Name] 
                  From [Marriage Record] as a
                      INNER JOIN Customer as b on a.[Customer ID] = b.ID
                      INNER JOIN Customer as c on a.[Mary to ID] = c.ID 
                  WHERE a.[Link ID] = " & selectedRow.Cells("Link ID").Value & ""
        dt2 = funExecuteQuery(strSQL)

        cbxVendorCustomer.Text = dt2(0)("Customer Name")
        cbxVendorCustomer2.Text = dt2(0)("Mary Name")
        txtAge.Text = dt2(0)("Customer Age")
        txtAge2.Text = dt2(0)("Marry to Age")
        txtRegisterNumber.Text = dt2(0)("Register Number")




        cbxVendorCustomer.Text = funFullNameByID("Customer", "Customer", dt2(0)("Customer ID"))
        cbxVendorCustomer2.Text = funFullNameByID("Customer", "Customer", dt2(0)("Mary to ID"))
        SubChangeShowedBtn("Default2")
        approvalProgress = selectedRow.Cells("Approval Progress").Value.ToString() + 1
        approvalOrder = selectedRow.Cells("Approval Progress").Value.ToString()
        varTransactionApprovalVersion = selectedRow.Cells("Approval Version").Value.ToString()
        If varStatus = "Posted" Then
            HideApprovalButtons()
            btnPrint.Visible = True
            btnEdit.Enabled = False
            SubChangeShowedBtn("Default2")
        Else
            btnPrint.Visible = True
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
            ClearDataGridViewRows(dialogList.dgPublicList)
            loadContraLedger()
            dtGeneralLedgerDV.Rows.Add(varLinkID, 1, "General Fund", "Marriage Receipt", accountName, accountCode, 0, total, "Marriage Receipt")
            dtGeneralLedgerDV.Rows.Add(varLinkID, 1, "General Fund", "Cash - Local Treasury", "Cash - Local Treasury", "1-01-01-010", total, 0, "Marriage Receipt")
            dgAttachmentListPopulate()
            SubChangeShowedBtn("Default2")

            getAttachment(varLinkID)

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

    Private Sub btnAttachment_Click(sender As Object, e As EventArgs) Handles btnAttachment.Click
        dialogAttachment.strForm = "MarriageOR"
        dialogAttachment.BringToFront()
        dialogAttachment.ShowDialog()
    End Sub

    Private Sub loadContraLedger()
        Dim str As String = "Select [Account Code], Name From [Chart of Accounts] Where Active = 1 And ID = (Select [Chart of Accounts ID] From [Service Invoice Accounts] Where ID = 1) "

        Dim dt As DataTable = funExecuteQueryImage(str)

        accountCode = dt(0)("Account Code").ToString()
        accountName = dt(0)("Name").ToString()

    End Sub
    Private Function funFullNameByID(UserType As String, TableName As String, Param As String)
        Select Case UserType
            Case "Customer"
                strSQL = "
						Select  COALESCE(Customer.[First Name]+', '+
								Customer.[Middle Name]+', '+
								Customer.[Last Name] , 
								Customer.Name) As 
								[Full Name]
						From	Customer	
						Where ID = " & Param & "
						 "
            Case "Employee"
                strSQL = "
						SELECT	[First Name]+', '+
								[Middle Name]+', '+
								[Last Name] As 
								[Full Name]
						From	" & TableName & "
						Where ID = " & Param & "
						 "
        End Select
        dt = funExecuteQuery(strSQL)
        Dim FullName As String = dt(0)("Full Name")
        Return FullName
    End Function
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim Status As String = dgvSearchFields.SelectedRows(0).Cells("Status").Value
        If dgvSearchFields.SelectedRows.Count > 0 And Status = "Posted" Then
            MessageBox.Show("Posted transaction can no longer be Deleted")
        Else
            Dim Confirmed As DialogResult = MessageBox.Show("Are you sure you want to Delete this transaction", "Warning!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If Confirmed = DialogResult.Yes Then
                Dim LinkIDToDelete As Int64 = dgvSearchFields.SelectedRows(0).Cells("Link ID").Value
                deleteBurialList(LinkIDToDelete)
                subdataGridViewLoadMain()
            Else
                Return
            End If
        End If
    End Sub
    Friend Sub deleteBurialList(LinkIDToDelete)
        strSQL = "DELETE FROM [Transaction Table] WHERE [Link ID] = " & LinkIDToDelete & " "
        funExecuteNoneQuery(strSQL)
    End Sub
    Private Sub frm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        AddHandler dgvSearchFields.CellFormatting, AddressOf dgvSearchFields_CellFormatting

        SetPanelBackgroundImages()


        HideApprovalButtons()
        Load()
        subdataGridViewLoadMain()
        subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "Marriage Receipt", txtInvoiceNumber)
        FillComboBox_WithCondition(cbxVendorCustomer, "Customer.[First Name]+', '+Customer.[Middle Name]+', '+Customer.[Last Name]  As", "Full Name", "Customer", "WHERE Type = 'Individual'")
        FillComboBox_WithCondition(cbxVendorCustomer2, "Customer.[First Name]+', '+Customer.[Middle Name]+', '+Customer.[Last Name]  As", "Full Name", "Customer", "WHERE Type = 'Individual'")
        SubChangeShowedBtn("Default")
        txtPrice.Text = 0
        dgAttachmentListPopulate()
        dgvAttachment.ForeColor = Color.Black
        dgvSearchFields.ForeColor = Color.Black

        Dim absoluteLocation As Point = btnAttachment.Parent.PointToScreen(btnAttachment.Location)
        absoluteLocation = Me.PointToClient(absoluteLocation)

        btnAttachment.Parent = Me
        btnAttachment.Location = absoluteLocation
        btnAttachment.BringToFront()
        btnAttachment.Enabled = True

    End Sub
    Private Sub dgvSearchFields_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvSearchFields.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgvSearchFields.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Total", "Amount Received", "Credit", "Debit", "EWT", "Withheld Amount", "Var-Total", "Discounts", "Amount Due", "VAT Excluded Price"}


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

        If Panel3 IsNot Nothing Then
            Panel3.BackgroundImage = resourcesManager.activeBackground
            Panel3.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel2 IsNot Nothing Then
            Panel2.BackgroundImage = resourcesManager.activeBackground
            Panel2.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub
    'Private Sub dgAttachmentListPopulate()

    '    If dgvSearchFields.Rows.Count > 0 Then
    '        strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & varLinkID & ""

    '        dtAttachments = funExecuteQuery(strSQLAttachment)

    '        boolDataGridViewCellClickAttachment = False
    '        dgvAttachment.DataSource = dtAttachments
    '        boolDataGridViewCellClickAttachment = True

    '        If dtAttachments.Rows.Count > 0 Then

    '        Else
    '            ' Handle case when dtAttachments.Rows.Count <= 0
    '        End If
    '    Else
    '        strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & 1 & ""
    '        dtAttachments = funExecuteQuery(strSQLAttachment)
    '        boolDataGridViewCellClickAttachment = False
    '        dgvAttachment.DataSource = dtAttachments
    '        boolDataGridViewCellClickAttachment = True
    '        If dtAttachments.Rows.Count > 0 Then
    '        Else
    '            ' Handle case when dtAttachments.Rows.Count <= 0
    '        End If
    '    End If
    'End Sub
    Public Sub FillComboBox_WithCondition(ByRef combobox As ComboBox, query As String, columnName As String, tableName As String, strCondition As String)
        combobox.Items.Clear()
        strSQL = "
                 Select " & query & " [" & columnName & "]
                 From " & tableName & "
                 " & strCondition & "
                 "
        dt = funExecuteQuery(strSQL)
        If Not dt Is Nothing Then
            If dt.Rows.Count > -1 Then
                For Each row As DataRow In dt.Rows
                    combobox.Items.Add(row(columnName).ToString())
                Next
            End If
        End If
    End Sub


    Private Sub subComboBoxLoadCustomerName(UserType As String, TableName As String, cbxParam As ComboBox)
        Select Case UserType
            Case "Customer"
                strSQL = "
						Select  Customer.ID,
								COALESCE(Customer.[First Name]+', '+
								Customer.[Middle Name]+', '+
								Customer.[Last Name] , 
								Customer.Name) As 
								[Full Name]
						From	Customer	
						 "
            Case "Employee"
                strSQL = "
						SELECT	[First Name]+', '+
								[Middle Name]+', '+
								[Last Name] As 
								[Full Name]
						From	" & TableName & "
						 "
        End Select
        dt = funExecuteQuery(strSQL)
        Dim FullName As String = dt(0)("Full Name")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)("Full Name") & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub SubClear_Inputs()
        Label14.Text = "Marriage Receipt"
        lblNumber.Text = "Invoice Number"
        lblDate.Text = "Invoice Date"
        varCBX = "Marriage Receipt"
        Label5.Visible = True
        txtAmountReceived.Visible = True
        txtAge.Text = ""
        txtAge2.Text = ""
        cbxVendorCustomer.Text = ""
        txtCenomar.Text = ""
        cbxVendorCustomer2.Text = ""
        txtRegisterNumber.Text = ""
        txtPrice.Text = 2
        txtAmountReceived.Text = 0
    End Sub


    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Load()
        subdataGridViewLoadMain()
        subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "Marriage Receipt", txtInvoiceNumber)
        SubChangeShowedBtn("Default")
        gbxList.Enabled = True
    End Sub
    Private Sub LoadInvoice()
        cbxVendorCustomer2.SelectedItem = "Accounts Receivable"
        subComboBoxForEmployee()
        subComboLoadAddress()
        subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "Marriage Receipt", txtInvoiceNumber)
        subdataGridViewLoadMain()
        SubArrange()

        gbxList.Enabled = True
        gbxDetails.Enabled = False
        boolAdd = True

    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            ClearDataGridViewRows(dgvAttachment)
            subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "Marriage Receipt", txtInvoiceNumber)
            SubClear_Inputs()
            txtSearch.Text = ""
            lngDataGridIndex = 0
            cbxVendorCustomer2.SelectedItem = "Accounts Receivable"
            subButtonEnable(False, False, False, True, True)
            gbxDetails.Enabled = True
            gbxList.Enabled = False
            boolAdd = True
            ClearDataGridViewRows(dialogAttachment.dgPublicAttachment)

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        SubChangeShowedBtn("Adding")
    End Sub






    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long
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
        Return 0

    End Function
    Private Function funGetIDt(strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long

        ' Split the concatenated value into separate parts
        Dim parts() As String = cbxParam.Text.Split(" "c)
        Dim firstName As String = If(parts.Length > 0, parts(0), String.Empty)
        Dim middleName As String = If(parts.Length > 1, parts(1), String.Empty)
        Dim lastName As String = If(parts.Length > 2, parts(2), String.Empty)

        ' Construct the SQL query to get the ID based on the split values
        Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([First Name] = @FirstName) And ([Middle Name] = @MiddleName) And ([Last Name] = @LastName)"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            cmd.Parameters.AddWithValue("@FirstName", firstName)
            cmd.Parameters.AddWithValue("@MiddleName", middleName)
            cmd.Parameters.AddWithValue("@LastName", lastName)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt64(0)
                Else
                    Throw New Exception("ID Not found.")
                End If
            End Using
        End Using

        Return 0

    End Function

    Private Sub subComboLoadAddress()
        Try
            strSQL = "SELECT a.Name, a.[Street Address], a.[Barangay ID], b.Name AS 'Barangay', " &
                 "a.[Municipality ID], c.Name AS 'Municipality', d.Name AS 'Region', " &
                 "a.[Region ID], a.[ZIP Code] " &
                 "FROM Customer AS a " &
                 "LEFT JOIN Barangay AS b ON a.[Barangay ID] = b.ID " &
                 "LEFT JOIN Municipality AS c ON a.[Municipality ID] = c.Code " &
                 "LEFT JOIN Region AS d ON a.[Region ID] = d.Code " &
                 "WHERE a.Active = 1"

            dt = funExecuteQuery(strSQL)
            cbxVendorCustomer.Items.Clear()

            Dim streetMapping As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For Each row As DataRow In dt.Rows
                    Dim name As String = row("Name").ToString()
                    Dim streetAddress As String = row("Street Address").ToString()
                    Dim barangay As String = row("Barangay").ToString()
                    Dim municipality As String = row("Municipality").ToString()
                    Dim region As String = row("Region").ToString()
                    Dim zipCode As String = row("ZIP Code").ToString()

                    Dim concatenatedString As String = $"{streetAddress}, {barangay}, {municipality}, {region}, {zipCode}"
                    cbxVendorCustomer.Items.Add(name)
                    streetMapping(name) = concatenatedString
                Next

                If cbxVendorCustomer.Items.Count > 0 Then
                    cbxVendorCustomer.SelectedIndex = 0
                End If

                Dim selectedCustomer As String = cbxVendorCustomer.SelectedItem.ToString()

                AddHandler cbxVendorCustomer.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                                       Dim selectedValue As String = cbxVendorCustomer.SelectedItem.ToString()
                                                                       If streetMapping.ContainsKey(selectedValue) Then
                                                                       End If
                                                                   End Sub
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Load()
        generalLedgerDataGridView()
        Label14.Text = "OFFICIAL RECEIPT"
        lblNumber.Text = "Invoice Number"
        lblDate.Text = "Invoice Date"
        Label5.Visible = True
        txtAmountReceived.Visible = True
        dtpInvoiceDate.Value = funGetServerDateTime()
        txtPrice.Text = 0

    End Sub


    Private Sub SubArrange()
        With dgvSearchFields

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            ' Set all columns to not visible initially

            ' Set specific columns to visible
            .Columns("Status").Visible = True
            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("Document Type ID").Visible = False
            .Columns("Requested By").Visible = False
            .Columns("Customer ID").Visible = False
            .Columns("Payment Terms ID").Visible = False
            .Columns("Payment Method ID").Visible = False
            .Columns("AP AR").Visible = True
            .Columns("Invoice Date").Visible = False
            .Columns("Customer Name").Visible = True
            .Columns("Reference Number").Visible = False
            .Columns("P.O. Number").Visible = False
            .Columns("D.R. Number").Visible = False
            .Columns("Invoice Number").Visible = False
            .Columns("Billing Due Date").Visible = False
            .Columns("Billing Address").Visible = False
            .Columns("Shipping Address").Visible = False
            .Columns("Total").Visible = True
            .Columns("Amount Received").Visible = True
            .Columns("Remaining Balance").Visible = False
            .Columns("Payment Type").Visible = False
            .Columns("Remarks").Visible = False
            .Columns("Document Type").Visible = False
            .Columns("Employee").Visible = True

            ' Set header text
            .Columns("AP AR").HeaderText = "AP/AR"
            .Columns("Invoice Date").HeaderText = "Invoice Date"
            .Columns("Customer Name").HeaderText = "Customer"
            .Columns("Reference Number").HeaderText = "Reference No."
            .Columns("P.O. Number").HeaderText = "P.O. No."
            .Columns("D.R. Number").HeaderText = "D.R. No."
            .Columns("Invoice Number").HeaderText = "Invoice No."
            .Columns("Billing Address").HeaderText = "Billing Address"
            .Columns("Shipping Address").HeaderText = "Shipping Address"
            .Columns("Total").HeaderText = "Total Amount"
            .Columns("Amount Received").HeaderText = "Amount Received"
            .Columns("Remaining Balance").HeaderText = "Remaining Balance"
            .Columns("Payment Type").HeaderText = "Payment Type"
            .Columns("Remarks").HeaderText = "Remarks"
            .Columns("Status").HeaderText = "Status"
            .Columns("Document Type").HeaderText = "Document Type"
            .Columns("Customer").HeaderText = "Customer"
            .Columns("Employee").HeaderText = "Requested By"
        End With
    End Sub
    Private Sub subdataGridViewLoadMain()

        Dim condition As String = "Marriage Receipt"
        Dim parameters() As SqlParameter
        strSQL = "SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Document Type ID], a.[Requested By], a.[Invoice Date], a.[Customer ID], a.[Customer Name], " &
 "a.[Reference Number], a.[P.O. Number], a.[D.R. Number], a.[Invoice Number], a.[Billing Due Date], a.[Billing Address], a.[Shipping Address], " &
 "a.[Payment Terms ID], a.[Payment Method ID], a.[Total], a.[Amount Received], a.[Remaining Balance], a.[Payment Type], a.[Remarks], a.Credit, a.Debit, " &
 "a.[EWT], a.[Withheld Amount], a.[Vat-Total], a.[Discounts], a.[Amount Due], a.[VAT Excluded Price], " &
 "b.Name As 'Document Type', c.Name As 'Customer'," &
 "f.[First Name] + ' ' + f.[Middle Name] + ' ' + f.[Last Name] As 'Employee', a.[Approval Progress], a.[Approval Version] " &
 "FROM [Transaction Table] As a " &
 "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
 "INNER JOIN [Customer] AS c ON a.[Customer ID] = c.ID " &
 "INNER JOIN [Employee] AS f ON a.[Requested By] = f.ID " &
 "WHERE a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%' " &
 "ORDER BY a.[Created Date] DESC"
        parameters = {
                New SqlParameter("@condition", condition)
                }

        dt = funExecuteQueryImage(strSQL, parameters)
        Dim dttble As New DataTable
        dttble = dt
        If dttble IsNot Nothing AndAlso dttble.Rows.Count > 0 Then
            varLinkID = dttble.Rows(0)("Link ID")
            ' Other code
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)

        End If
        boolDataGridViewCellClick = False
        dgvSearchFields.DataSource = dt
        boolDataGridViewCellClick = True

        If dgvSearchFields.Rows.Count > 0 Then
            dgvSearchFields.CurrentCell = dgvSearchFields.Rows(0).Cells(0)
            dgvSearchFields_CellContentClick(dgvSearchFields, New DataGridViewCellEventArgs(0, 0))
        End If

        SubArrange()


    End Sub


    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPrice.KeyPress
        If txtPrice.Text.Count = 1 Then
            If e.KeyChar = ChrW(Keys.Back) Then
                txtPrice.Text = 0
            End If
        End If

        ' Allow control keys (e.g., backspace)
        If Char.IsControl(e.KeyChar) Then
            Return
        End If

        ' Check if the input is a digit or decimal point
        If Char.IsDigit(e.KeyChar) OrElse e.KeyChar = "."c Then
            ' Ensure only one decimal point is allowed
            Dim textBox As TextBox = CType(sender, TextBox)
            If e.KeyChar = "."c AndAlso textBox.Text.Contains("."c) Then
                e.Handled = True
            End If
        Else
            ' Ignore other characters
            e.Handled = True
        End If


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
    Private Function funGetID2(strDatabaseColumn As String, strDatabaseTable As String, Param As String) As Integer
        strSQL = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = '" & Param & "')"
        dt = funExecuteQuery(strSQL)
        Return dt.Rows(0)("ID")
    End Function
    Private Sub subComboBoxLoadforDocument(ByVal strDatabasePrefix As String, ByVal strDatabaseCurrentNumber As String, ByVal strDatabaseSuffix As String, ByVal ID As String, ByVal txtDisplay As TextBox)
        Try
            ' Construct the SQL query with proper formatting
            strSQL = "SELECT [" & strDatabasePrefix & "], [" & strDatabaseCurrentNumber & "], [" & strDatabaseSuffix & "] " &
                 "FROM [Document Type] WHERE Active = 1 And ID = '" & funGetID2("Name", "Document Type", ID) & "'"

            ' Execute the query and get the DataTable
            dt = funExecuteQuery(strSQL)

            ' Check if the DataTable has any rows
            If dt.Rows.Count > 0 Then
                ' Access the first row
                Dim row As DataRow = dt.Rows(0)

                ' Extract values from the columns
                Dim prefix As String = row(strDatabasePrefix).ToString()
                Dim currentnumber As Integer = Integer.Parse(row(strDatabaseCurrentNumber).ToString()) + 1
                Dim suffix As String = row(strDatabaseSuffix).ToString()
                doccurrentNumber = currentnumber
                ' Concatenate the string and set the TextBox value
                Dim concatenatedString As String = $"{prefix}-{currentnumber}{suffix}"
                txtDisplay.Text = concatenatedString
            Else
                ' Handle case where no rows are returned
                txtDisplay.Text = "No data found"
            End If
        Catch ex As Exception
            ' Log or display the exception message
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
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
    Private Sub subComboBoxForEmployee()
        Try
            strSQL = "SELECT a.ID, a.[First Name], a.[Middle Name], a.[Last Name], a.[Department ID], b.Name As 'Department' FROM [Employee] As a " &
                 "INNER JOIN [Department] As b On a.[Department ID] = b.ID " &
                 "WHERE (a.Active = 1)"
            dt = funExecuteQuery(strSQL)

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

                    ' Add the column values to the dictionaries with the concatenated value as the key
                    columnID(concatenatedValue) = columnstrID
                    columnDepartment(concatenatedValue) = columnValue
                    columnFirstName(concatenatedValue) = columnTwoValue
                    columnMiddleName(concatenatedValue) = columnThreeValue
                    columnLastName(concatenatedValue) = columnFourValue
                    columnDepartmentID(concatenatedValue) = columnFiveValue
                Next

                ' Select the first item in the combo box if there are items

                ' Retrieve and display the selected item's details


            Else
                ' Clear the display fields if there are no items
            End If

        Catch ex As Exception
            ' Display error message if an exception occurs
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
    Private Sub subclearfields()


        cbxVendorCustomer.Text = ""
        txtRemarks.Text = ""
        txtAmountReceived.Text = ""

    End Sub

    'Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
    '    Dim transactionLog As New StringBuilder()
    '    DocumentID = funGetID2("Name", "Document Type", "Marriage Receipt")
    '    Customer = GetSelectedIDByFullName("Customer", cbxVendorCustomer.Text)
    '    Customer2 = GetSelectedIDByFullName("Customer", cbxVendorCustomer2.Text)
    '    If txtInvoiceNumber.Text = "" Or
    '      txtRemarks.Text = "" Or
    '      txtAmountReceived.Text = "" Then

    '        MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '        Exit Sub
    '    End If

    '    Try
    '        If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
    '            connectionSQL.Open()
    '            Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

    '            Try
    '                ' Insert or update [AP AR] table
    '                Dim refID As String
    '                If boolAdd Then
    '                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")
    '                    Dim apArInsertCommand As String = "INSERT INTO [Transaction Table] ([Link ID], " &
    '                                                        "[AP AR], " &
    '                                                        "[Document Type ID], " &
    '                                                        "[Requested By], " &
    '                                                        "[Invoice Date], " &
    '                                                        "[Customer ID], " &
    '                                                        "[Customer Name], " &
    '                                                        "[Invoice Number], " &
    '                                                        "[Total], " &
    '                                                        "[Payment Type], " &
    '                                                        "[Remarks], [Status], " &
    '                                                        "[Active], [Created By], " &
    '                                                        "[Created Date], " &
    '                                                        "Credit, Debit, " &
    '                                                        "[VAT Excluded Price], " &
    '                                                        "EWT, [Withheld Amount], " &
    '                                                        "[Vat-Total], " &
    '                                                        "[Amount Due], " &
    '                                                        "[Approval Progress],
    '                                                        [Approval Version], " &
    '                                                        "[Funds ID]) " &
    '                                                  "VALUES (@LinkID, " &
    '                                                        "@AP_AR, " &
    '                                                        "@DocumentType, " &
    '                                                        "@RequestedBy, " &
    '                                                        "@InvoiceDate, " &
    '                                                        "@CustomerID, " &
    '                                                        "@CustomerName, " &
    '                                                        "@InvoiceNumber,  " &
    '                                                        "@Total," &
    '                                                        "@PaymentType, " &
    '                                                        "@Remarks, " &
    '                                                        "@Status, 1, " &
    '                                                        "@CreatedBy, " &
    '                                                        "GETDATE(), " &
    '                                                        "@Credit, @Debit," &
    '                                                        "@VatExcludedPrice, " &
    '                                                        "@EWT, " &
    '                                                        "@WithheldAmount, " &
    '                                                        "@VatTotal,  " &
    '                                                        "@AmountDue, " &
    '                                                        "0," &
    '                                                        "@ApprovalVersion, " &
    '                                                        "1)"
    '                    Dim apArParameters As SqlParameter() = {
    '                    New SqlParameter("@LinkID", refID),
    '                    New SqlParameter("@AP_AR", varCBX),
    '                    New SqlParameter("@DocumentType", DocumentID),
    '                    New SqlParameter("@RequestedBy", userEmployeeID),
    '                    New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
    '                    New SqlParameter("@CustomerID", Customer),
    '                    New SqlParameter("@CustomerName", cbxVendorCustomer.Text),
    '                    New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
    '                    New SqlParameter("@Total", txtAmountReceived.Text),
    '                    New SqlParameter("@AmountReceived", Decimal.Parse(txtAmountReceived.Text)),
    '                    New SqlParameter("@PaymentType", "test"), '<--test
    '                    New SqlParameter("@Remarks", txtRemarks.Text),
    '                    New SqlParameter("@Status", "Requested"),
    '                    New SqlParameter("@CreatedBy", strUser),
    '                    New SqlParameter("@Credit", 0),
    '                    New SqlParameter("@Debit", Decimal.Parse(txtAmountReceived.Text)),
    '                        New SqlParameter("@VatExcludedPrice", Decimal.Parse(txtAmountReceived.Text)),
    '                            New SqlParameter("@EWT", 0), 'Decimal.Parse(txtTotalDedutionHeader.Text)
    '                                New SqlParameter("@WithheldAmount", totalWithheldHeader),
    '                                    New SqlParameter("@VatTotal", 0),
    '                                                    New SqlParameter("@AmountDue", Decimal.Parse(txtAmountReceived.Text)),
    '                                                    New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction))
    '                }
    '                    transactionLog.AppendLine("Executing INSERT INTO " & " [Transaction Table] ")
    '                    For Each param As SqlParameter In apArParameters
    '                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                    Next
    '                    If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
    '                        Throw New Exception("Failed to insert into [Transaction Table] table.")
    '                    End If

    '                    Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
    '                    Dim docuCurrentNumberParameters As SqlParameter() = {
    '                    New SqlParameter("@Name", DocumentID),
    '                    New SqlParameter("@currentnumber", doccurrentNumber)
    '                    }
    '                    If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
    '                        Throw New Exception("Failed")
    '                    End If
    '                    Dim transactionItemsInsertCommand As String = "INSERT INTO [Marriage Record] (" &
    '                                                                  "[Link ID], " &
    '                                                                  "[Customer ID], " &
    '                                                                  "[Customer Age], " &
    '                                                                  "[Mary to ID], " &
    '                                                                  "[Marry to Age], " &
    '                                                                  "[Cenomar], " &
    '                                                                  "[Register Number], " &
    '                                                                  "[Created By], " &
    '                                                                  "[Created Date]) " &
    '                                                                  "VALUES (" &
    '                                                                  "@LinkID, " &
    '                                                                  "@CustomerID, " &
    '                                                                  "@CustomerAge, " &
    '                                                                  "@MaryToID, " &
    '                                                                  "@MarryToAge, " &
    '                                                                  "@Cenomar, " &
    '                                                                  "@RegNo, " &
    '                                                                  "@CreatedBy, " &
    '                                                                  "@CreatedDate);"
    '                    Dim transactionItemsParameters As SqlParameter() = {
    '                                New SqlParameter("@LinkID", refID),
    '                                New SqlParameter("@CustomerID", Customer),
    '                                New SqlParameter("@CustomerAge", txtAge.Text),
    '                                New SqlParameter("@Cenomar", txtCenomar.Text),
    '                                New SqlParameter("@RegNo", txtRegisterNumber.Text),
    '                                New SqlParameter("@MaryToID", Customer2),
    '                                New SqlParameter("@MarryToAge", txtAge2.Text),
    '                                New SqlParameter("@CreatedBy", userEmployeeID),
    '                                New SqlParameter("@CreatedDate", dtpInvoiceDate.Value)
    '                                    }
    '                    transactionLog.AppendLine("Executing INSERT INTO " & " [Marriage Record] ")
    '                    For Each param As SqlParameter In transactionItemsParameters
    '                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                    Next
    '                    If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
    '                        Throw New Exception("Failed to insert into [Transaction Items] table.")
    '                    End If

    '                Else
    '                    Dim selectedrow As DataGridViewRow = dgvSearchFields.SelectedRows(0)
    '                    refID = selectedrow.Cells("Link ID").Value
    '                    varCBX = selectedrow.Cells("AP AR").Value
    '                    Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
    '                                                      "[AP AR] = @AP_AR, " &
    '                                                      "[Document Type ID] = @DocumentType, " &
    '                                                      "[Requested By] = @RequestedBy, " &
    '                                                      "[Invoice Date] = @InvoiceDate, " &
    '                                                      "[Customer ID] = @CustomerID, " &
    '                                                      "[Customer Name] = @CustomerName, " &
    '                                                      "[Invoice Number] = @InvoiceNumber, " &
    '                                                      "[Total] = @Total, " &
    '                                                      "[Payment Type] = @PaymentType, " &
    '                                                      "[Remarks] = @Remarks, " &
    '                                                      "[Status] = @Status, " &
    '                                                      "[Active] = 1, " &
    '                                                      "[Created By] = @CreatedBy, " &
    '                                                      "[Created Date] = GETDATE(), " &
    '                                                      "Credit = @Credit, " &
    '                                                      "Debit = @Debit, " &
    '                                                      "[VAT Excluded Price] = @VatExcludedPrice, " &
    '                                                      "EWT = @EWT, " &
    '                                                      "[Withheld Amount] = @WithheldAmount, " &
    '                                                      "[Vat-Total] = @VatTotal, " &
    '                                                      "[Amount Due] = @AmountDue, " &
    '                    "[Approval Progress] = 0, " &
    '                    "[Approval Version] = @ApprovalVersion " &
    '                    "WHERE [Link ID] = @LinkID"

    '                    Dim apArUpdateParameters As SqlParameter() = {
    '                    New SqlParameter("@LinkID", refID),
    '                    New SqlParameter("@AP_AR", varCBX),
    '                    New SqlParameter("@DocumentType", DocumentID),
    '                    New SqlParameter("@RequestedBy", userEmployeeID),
    '                    New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
    '                    New SqlParameter("@CustomerID", Customer),
    '                    New SqlParameter("@CustomerName", cbxVendorCustomer.Text),
    '                    New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
    '                    New SqlParameter("@Total", txtAmountReceived.Text),
    '                    New SqlParameter("@AmountReceived", Decimal.Parse(txtAmountReceived.Text)),
    '                    New SqlParameter("@PaymentType", "test"), '<--test
    '                    New SqlParameter("@Remarks", txtRemarks.Text),
    '                    New SqlParameter("@Status", "Requested"),
    '                    New SqlParameter("@CreatedBy", strUser),
    '                    New SqlParameter("@Credit", 0),
    '                    New SqlParameter("@Debit", Decimal.Parse(txtAmountReceived.Text)),
    '                        New SqlParameter("@VatExcludedPrice", Decimal.Parse(txtAmountReceived.Text)),
    '                            New SqlParameter("@EWT", 0), 'Decimal.Parse(txtTotalDedutionHeader.Text)
    '                                New SqlParameter("@WithheldAmount", totalWithheldHeader),
    '                                    New SqlParameter("@VatTotal", 0),
    '                                                    New SqlParameter("@AmountDue", Decimal.Parse(txtAmountReceived.Text)),
    '                                                        New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction))
    '                }

    '                    transactionLog.AppendLine("Executing UPDATE " & " [Transaction Table] ")
    '                    For Each param As SqlParameter In apArUpdateParameters
    '                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                    Next

    '                    If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
    '                        Throw New Exception("Failed to update [Transaction Table] table.")
    '                    End If



    '                    Dim transactionItemsInsertCommand As String = "UPDATE [Marriage Record] SET " &
    '                                                                  "[Customer ID] = @CustomerID, " &
    '                                                                  "[Customer Age] = @CustomerAge, " &
    '                                                                  "[Mary to ID] = @MaryToID, " &
    '                                                                  "[Marry to Age] = @MarryToAge, " &
    '                                                                  "[Cenomar] = @Cenomar, " &
    '                                                                  "[Register Number] = @RegNo, " &
    '                                                                  "[Modify By] = @ModifyBy, " &
    '                                                                  "[Modify Date] = @ModifyDate " &
    '                                                                  "WHERE [Link ID] = @LinkID;"
    '                    Dim transactionItemsParameters As SqlParameter() = {
    '                                                New SqlParameter("@LinkID", dgvSearchFields.SelectedRows(0).Cells("Link ID").Value),
    '                                                New SqlParameter("@CustomerID", Customer),
    '                                                New SqlParameter("@CustomerAge", txtAge.Text),
    '                                                New SqlParameter("@MaryToID", Customer2),
    '                                                New SqlParameter("@MarryToAge", txtAge2.Text),
    '                                                New SqlParameter("@Cenomar", txtCenomar.Text),
    '                                                New SqlParameter("@RegNo", txtRegisterNumber.Text),
    '                                                New SqlParameter("@ModifyBy", userEmployeeID),  ' Add the correct value here
    '                                                New SqlParameter("@ModifyDate", dtpInvoiceDate.Value)  ' Add the correct value here
    '                                    }
    '                    If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
    '                        Throw New Exception("Failed to insert into [Transaction Items] table.")
    '                    End If
    '                End If
    '                ' Insert into [Transaction Items] table (Loop through dgItemList)


    '                ' Insert into [Transaction Items] table (Loop through dgItemList)
    '                Dim deleteTransactionAttachmentsCommand As String = "DELETE FROM [Attachment] WHERE [Link ID] = @LinkID"
    '                Dim deleteTransactionAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

    '                funExecuteNoneQueryTransaction(deleteTransactionAttachmentsCommand, deleteTransactionAttachmentsParameters, transaction)


    '                For Each attachmentRow As DataRow In dtAttachmentsDV.Rows
    '                    Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
    '                    Dim dataName As String = attachmentRow("Data Name").ToString()
    '                    Dim dataType As String = attachmentRow("Data Type").ToString()

    '                    Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
    '                                                        "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

    '                    Dim attachmentParameters As SqlParameter() = {
    '                    New SqlParameter("@LinkID", refID),
    '                    New SqlParameter("@DataImage", imageData),
    '                    New SqlParameter("@DataName", dataName),
    '                    New SqlParameter("@DataType", dataType)
    '                }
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
    '                '                                        "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

    '                '    Dim attachmentParameters As SqlParameter() = {
    '                '    New SqlParameter("@LinkID", refID),
    '                '    New SqlParameter("@DataImage", imageData),
    '                '    New SqlParameter("@DataName", dataName),
    '                '    New SqlParameter("@DataType", dataType)
    '                '}
    '                '    transactionLog.AppendLine("Executing Insert INTO " & "[Check]")
    '                '    For Each param As SqlParameter In attachmentParameters
    '                '        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                '    Next
    '                '    If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
    '                '        Throw New Exception("Failed to insert into Attachment table.")
    '                '    End If
    '                'Next


    '                ' Commit the transaction if all commands succeed
    '                transaction.Commit()
    '                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '                connectionSQL.Close()
    '                ' Reload or refresh any necessary data
    '                ' Handle Invoice selection
    '                subdataGridViewLoadMain()
    '                SubChangeShowedBtn("Default")

    '            Catch ex As Exception
    '                ' Rollback the transaction if any error occurs
    '                transaction.Rollback()
    '                MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '            Finally
    '                connectionSQL.Close()
    '                SubClear_Inputs()
    '            End Try
    '        End If
    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message.ToString(), "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        connectionSQL.Close()
    '    End Try
    'End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        DocumentID = funGetID2("Name", "Document Type", "Marriage Receipt")
        Customer = GetSelectedIDByFullName("Customer", cbxVendorCustomer.Text)
        Customer2 = GetSelectedIDByFullName("Customer", cbxVendorCustomer2.Text)
        If txtInvoiceNumber.Text = "" Or
      txtRemarks.Text = "" Or
      txtAmountReceived.Text = "" Then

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
                        Dim apArInsertCommand As String = "INSERT INTO [Transaction Table] ([Link ID], " &
                                                        "[AP AR], " &
                                                        "[Document Type ID], " &
                                                        "[Requested By], " &
                                                        "[Invoice Date], " &
                                                        "[Customer ID], " &
                                                        "[Customer Name], " &
                                                        "[Invoice Number], " &
                                                        "[Total], " &
                                                        "[Payment Type], " &
                                                        "[Remarks], [Status], " &
                                                        "[Active], [Created By], " &
                                                        "[Created Date], " &
                                                        "Credit, Debit, " &
                                                        "[VAT Excluded Price], " &
                                                        "EWT, [Withheld Amount], " &
                                                        "[Vat-Total], " &
                                                        "[Amount Due], " &
                                                        "[Approval Progress], " &
                                                        "[Approval Version], " &
                                                        "[Funds ID]) " &
                                                  "VALUES (@LinkID, " &
                                                        "@AP_AR, " &
                                                        "@DocumentType, " &
                                                        "@RequestedBy, " &
                                                        "@InvoiceDate, " &
                                                        "@CustomerID, " &
                                                        "@CustomerName, " &
                                                        "@InvoiceNumber,  " &
                                                        "@Total," &
                                                        "@PaymentType, " &
                                                        "@Remarks, " &
                                                        "@Status, 1, " &
                                                        "@CreatedBy, " &
                                                        "GETDATE(), " &
                                                        "@Credit, @Debit," &
                                                        "@VatExcludedPrice, " &
                                                        "@EWT, " &
                                                        "@WithheldAmount, " &
                                                        "@VatTotal,  " &
                                                        "@AmountDue, " &
                                                        "@ApprovalProgress, " &
                                                        "@ApprovalVersion, " &
                                                        "1)"
                        Dim apArParameters As SqlParameter() = {
                    New SqlParameter("@LinkID", refID),
                    New SqlParameter("@AP_AR", varCBX),
                    New SqlParameter("@DocumentType", DocumentID),
                    New SqlParameter("@RequestedBy", userEmployeeID),
                    New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
                    New SqlParameter("@CustomerID", Customer),
                    New SqlParameter("@CustomerName", cbxVendorCustomer.Text),
                    New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
                    New SqlParameter("@Total", txtAmountReceived.Text),
                    New SqlParameter("@AmountReceived", Decimal.Parse(txtAmountReceived.Text)),
                    New SqlParameter("@PaymentType", "test"), '<--test
                    New SqlParameter("@Remarks", txtRemarks.Text),
                    New SqlParameter("@Status", "Posted"), ' CHANGED: Skip approval, go directly to Posted
                    New SqlParameter("@CreatedBy", strUser),
                    New SqlParameter("@Credit", 0),
                    New SqlParameter("@Debit", Decimal.Parse(txtAmountReceived.Text)),
                        New SqlParameter("@VatExcludedPrice", Decimal.Parse(txtAmountReceived.Text)),
                            New SqlParameter("@EWT", 0), 'Decimal.Parse(txtTotalDedutionHeader.Text)
                                New SqlParameter("@WithheldAmount", totalWithheldHeader),
                                    New SqlParameter("@VatTotal", 0),
                                                    New SqlParameter("@AmountDue", Decimal.Parse(txtAmountReceived.Text)),
                                                    New SqlParameter("@ApprovalProgress", 100), ' CHANGED: Set to 100% (fully approved)
                                                    New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction))
                }
                        transactionLog.AppendLine("Executing INSERT INTO " & " [Transaction Table] ")
                        For Each param As SqlParameter In apArParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Table] table.")
                        End If

                        Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
                        Dim docuCurrentNumberParameters As SqlParameter() = {
                    New SqlParameter("@Name", DocumentID),
                    New SqlParameter("@currentnumber", doccurrentNumber)
                    }
                        If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                            Throw New Exception("Failed")
                        End If
                        Dim transactionItemsInsertCommand As String = "INSERT INTO [Marriage Record] (" &
                                                                  "[Link ID], " &
                                                                  "[Customer ID], " &
                                                                  "[Customer Age], " &
                                                                  "[Mary to ID], " &
                                                                  "[Marry to Age], " &
                                                                  "[Cenomar], " &
                                                                  "[Register Number], " &
                                                                  "[Created By], " &
                                                                  "[Created Date]) " &
                                                                  "VALUES (" &
                                                                  "@LinkID, " &
                                                                  "@CustomerID, " &
                                                                  "@CustomerAge, " &
                                                                  "@MaryToID, " &
                                                                  "@MarryToAge, " &
                                                                  "@Cenomar, " &
                                                                  "@RegNo, " &
                                                                  "@CreatedBy, " &
                                                                  "@CreatedDate);"
                        Dim transactionItemsParameters As SqlParameter() = {
                                New SqlParameter("@LinkID", refID),
                                New SqlParameter("@CustomerID", Customer),
                                New SqlParameter("@CustomerAge", txtAge.Text),
                                New SqlParameter("@Cenomar", txtCenomar.Text),
                                New SqlParameter("@RegNo", txtRegisterNumber.Text),
                                New SqlParameter("@MaryToID", Customer2),
                                New SqlParameter("@MarryToAge", txtAge2.Text),
                                New SqlParameter("@CreatedBy", userEmployeeID),
                                New SqlParameter("@CreatedDate", dtpInvoiceDate.Value)
                                    }
                        transactionLog.AppendLine("Executing INSERT INTO " & " [Marriage Record] ")
                        For Each param As SqlParameter In transactionItemsParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Items] table.")
                        End If

                    Else
                        ' UPDATE SECTION
                        Dim selectedrow As DataGridViewRow = dgvSearchFields.SelectedRows(0)
                        refID = selectedrow.Cells("Link ID").Value
                        varCBX = selectedrow.Cells("AP AR").Value
                        Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
                                                      "[AP AR] = @AP_AR, " &
                                                      "[Document Type ID] = @DocumentType, " &
                                                      "[Requested By] = @RequestedBy, " &
                                                      "[Invoice Date] = @InvoiceDate, " &
                                                      "[Customer ID] = @CustomerID, " &
                                                      "[Customer Name] = @CustomerName, " &
                                                      "[Invoice Number] = @InvoiceNumber, " &
                                                      "[Total] = @Total, " &
                                                      "[Payment Type] = @PaymentType, " &
                                                      "[Remarks] = @Remarks, " &
                                                      "[Status] = @Status, " &
                                                      "[Active] = 1, " &
                                                      "[Created By] = @CreatedBy, " &
                                                      "[Created Date] = GETDATE(), " &
                                                      "Credit = @Credit, " &
                                                      "Debit = @Debit, " &
                                                      "[VAT Excluded Price] = @VatExcludedPrice, " &
                                                      "EWT = @EWT, " &
                                                      "[Withheld Amount] = @WithheldAmount, " &
                                                      "[Vat-Total] = @VatTotal, " &
                                                      "[Amount Due] = @AmountDue, " &
                    "[Approval Progress] = @ApprovalProgress, " &
                    "[Approval Version] = @ApprovalVersion " &
                    "WHERE [Link ID] = @LinkID"

                        Dim apArUpdateParameters As SqlParameter() = {
                    New SqlParameter("@LinkID", refID),
                    New SqlParameter("@AP_AR", varCBX),
                    New SqlParameter("@DocumentType", DocumentID),
                    New SqlParameter("@RequestedBy", userEmployeeID),
                    New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
                    New SqlParameter("@CustomerID", Customer),
                    New SqlParameter("@CustomerName", cbxVendorCustomer.Text),
                    New SqlParameter("@InvoiceNumber", txtInvoiceNumber.Text),
                    New SqlParameter("@Total", txtAmountReceived.Text),
                    New SqlParameter("@AmountReceived", Decimal.Parse(txtAmountReceived.Text)),
                    New SqlParameter("@PaymentType", "test"), '<--test
                    New SqlParameter("@Remarks", txtRemarks.Text),
                    New SqlParameter("@Status", "Posted"), ' CHANGED: Skip approval, go directly to Posted
                    New SqlParameter("@CreatedBy", strUser),
                    New SqlParameter("@Credit", 0),
                    New SqlParameter("@Debit", Decimal.Parse(txtAmountReceived.Text)),
                        New SqlParameter("@VatExcludedPrice", Decimal.Parse(txtAmountReceived.Text)),
                            New SqlParameter("@EWT", 0), 'Decimal.Parse(txtTotalDedutionHeader.Text)
                                New SqlParameter("@WithheldAmount", totalWithheldHeader),
                                    New SqlParameter("@VatTotal", 0),
                                                    New SqlParameter("@AmountDue", Decimal.Parse(txtAmountReceived.Text)),
                                                    New SqlParameter("@ApprovalProgress", 100), ' CHANGED: Set to 100% (fully approved)
                                                        New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction))
                }

                        transactionLog.AppendLine("Executing UPDATE " & " [Transaction Table] ")
                        For Each param As SqlParameter In apArUpdateParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                            Throw New Exception("Failed to update [Transaction Table] table.")
                        End If

                        Dim transactionItemsUpdateCommand As String = "UPDATE [Marriage Record] SET " &
                                                                  "[Customer ID] = @CustomerID, " &
                                                                  "[Customer Age] = @CustomerAge, " &
                                                                  "[Mary to ID] = @MaryToID, " &
                                                                  "[Marry to Age] = @MarryToAge, " &
                                                                  "[Cenomar] = @Cenomar, " &
                                                                  "[Register Number] = @RegNo, " &
                                                                  "[Modify By] = @ModifyBy, " &
                                                                  "[Modify Date] = @ModifyDate " &
                                                                  "WHERE [Link ID] = @LinkID;"
                        Dim transactionItemsUpdateParameters As SqlParameter() = {
                                                New SqlParameter("@LinkID", dgvSearchFields.SelectedRows(0).Cells("Link ID").Value),
                                                New SqlParameter("@CustomerID", Customer),
                                                New SqlParameter("@CustomerAge", txtAge.Text),
                                                New SqlParameter("@MaryToID", Customer2),
                                                New SqlParameter("@MarryToAge", txtAge2.Text),
                                                New SqlParameter("@Cenomar", txtCenomar.Text),
                                                New SqlParameter("@RegNo", txtRegisterNumber.Text),
                                                New SqlParameter("@ModifyBy", userEmployeeID),  ' Add the correct value here
                                                New SqlParameter("@ModifyDate", dtpInvoiceDate.Value)  ' Add the correct value here
                                    }
                        If Not funExecuteNoneQueryTransaction(transactionItemsUpdateCommand, transactionItemsUpdateParameters, transaction) Then
                            Throw New Exception("Failed to update [Marriage Record] table.")
                        End If
                    End If

                    ' Handle attachments (same as original)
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

                    ' Commit the transaction if all commands succeed
                    transaction.Commit()
                    MessageBox.Show("Data saved and posted successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    ' Reload or refresh any necessary data
                    subdataGridViewLoadMain()
                    SubChangeShowedBtn("Default")

                Catch ex As Exception
                    ' Rollback the transaction if any error occurs
                    transaction.Rollback()
                    MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    connectionSQL.Close()
                    SubClear_Inputs()
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString(), "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvSearchFields.SelectedRows(0).Cells("Status").Value = "Posted" Then
            MessageBox.Show("Posted transaction can no longer be Edited")
        Else
            If funAccess(lngAccessID, "Edit") Then
                Try
                    txtSearch.Text = ""
                    If dgvSearchFields.CurrentCell Is Nothing Then
                        MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                    lngDataGridIndex = dgvSearchFields.CurrentCell.RowIndex
                    boolAdd = False
                    subButtonEnable(False, False, False, True, True)
                    gbxDetails.Enabled = True
                    gbxList.Enabled = False
                Catch ex As Exception
                    MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
                SubChangeShowedBtn("Editing")
            Else
                MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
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
    Private Function GetSelectedIDByFullName(UserType As String, fullName As String) As Integer
        Dim parts() As String = fullName.Split(New String() {", "}, StringSplitOptions.None)
        Dim firstname As String = parts(0)
        Dim lastname As String = ""
        Dim middlename As String = ""
        If parts.Length > 1 Then
            middlename = parts(1)
        End If
        If parts.Length > 2 Then
            lastname = parts(2)
        End If
        Select Case UserType
            Case "Employee"
                strSQL = "
					Select ID
					From Employee
					where Employee.[First Name]='" & firstname & "' 
					  and Employee.[Middle Name]='" & middlename & "' 
					  and Employee.[Last Name]='" & lastname & "'
				 "
                dt = funExecuteQuery(strSQL)
            Case "Customer"
                strSQL = "
							Select	ID
							From	Customer where 
									Customer.[First Name]='" & firstname & "' and 
									Customer.[Middle Name]='" & middlename & "' and 
									[Last Name]='" & lastname & "' or 
									Name = '" & fullName & "'
						 "
                dt = funExecuteQuery(strSQL)
        End Select

        Dim selectedID As Integer = dt.Rows(0)("ID")
        ' Your logic here
        Return selectedID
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
LOWER(b.[Name]) LIKE '%Marriage Receipt%' And a.[Version] = " & varTransactionApprovalVersion & ""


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
                              "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Marriage Receipt%'"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt32(0)
                Else
                    Throw New Exception("Approval Error: Please verify if an approval for 'Marriage Receipt' exists. If none, please add the necessary approval. If the issue persists, contact your system administrator or support provider.")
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
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Marriage Receipt%' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion "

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
                                                  "Status = 'Rejected' " &
                                                  "WHERE ID = @ID"
                    Dim apArUpdateParameters As SqlParameter() = {
                    New SqlParameter("@ID", dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value)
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
                    LoadInvoice()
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
                        New SqlParameter("@DocuTypeName", ""),
    New SqlParameter("@postingPeriod", postingDate)
                        }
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
                        approvalProgress -= 1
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
                LoadInvoice()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                connectionSQL.Close()
            End Try
        End If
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


        Dim strStoredProcedure() As String = {"SP_Marriage"}
        Dim strSqlParameter() As String = {"@linkID"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"Marriage_OR.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmMarriageOR")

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

    Private Sub HideApprovalButtons()
        btnApprove.Visible = False
        btnReject.Visible = False
    End Sub
    Private Sub ShowApprovalButtons()
        btnApprove.Visible = True
        btnReject.Visible = True
    End Sub
End Class
