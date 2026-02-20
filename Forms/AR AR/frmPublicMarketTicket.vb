
Imports System.Data.SqlClient
Imports System.IO
Imports System.Runtime.InteropServices.ComTypes
Imports System.Text
Imports System.Windows.Documents
Imports AxAcroPDFLib
Imports CrystalDecisions.Shared
Imports CrystalDecisions.[Shared].Json
Imports Org.BouncyCastle.Crypto.Parameters

Public Class frmPublicMarketTicket

    Dim strSQL, strSQLTotal, strSQLAttachment, varLinkID, strSQLItem As String
    Dim lngAccessID As Long = 33
    Dim lngDataGridIndex As Long
    Dim boolAdd, boolMake As Boolean
    Dim varItems, varStartTime, varIssuedBy, varAmountIssued, varEndTime, varRemarks As String
    Dim varDate, varPostingPeriod As Object
    Dim dt, dtTotal, dtItemList, dtAttachments, dtSearchList As DataTable
    Dim varTotalCredit, varTotalDebit As Decimal
    Dim totalWithheldHeader, totalEWTHeader As Decimal
    Dim withheld, ewt, vat, ewtrate, subtotal, credit, debit, discount, amountdue, vatex As Decimal
    Dim varCBX, varPaymentType, varIDID, varCustomer, varInvoiceNumber, varBillingAddress, varShippingAddress, varPaymentMethod, varAmountReceived As String
    Dim varID, varLink, varAPAR, varDocumentType, varRequestedBy, varVendor, varReference, varPO, varDR, varBillingNumber As String


    Private Sub txtAmountIssued_Leave(sender As Object, e As EventArgs) Handles txtAmountIssued.Leave
        If txtAmountIssued.Text = "" Then
            txtAmountIssued.Text = "0.00" ' Default value
        End If


    End Sub
    Private Sub txtAmountIssued_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmountIssued.KeyPress
        ' Allow control keys (backspace, delete, arrow keys)
        If Char.IsControl(e.KeyChar) Then
            Return
        End If

        ' Allow only digits and one decimal point
        Dim textBox As TextBox = DirectCast(sender, TextBox)
        If Not (Char.IsDigit(e.KeyChar) Or (e.KeyChar = "."c And Not textBox.Text.Contains("."))) Then
            e.Handled = True ' Block invalid input
        End If
    End Sub


    Dim BurialType, Requestor, Customer As String



    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim approvalText, varApprovalLink As String
    Dim dtApproval As DataTable
    Dim boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAttachment, boolDataGridViewCellClickItem As Boolean
    Dim DocumentID As String
    Private dtGeneralLedgerDV As New DataTable
    Private dtGeneralLedgerItemsDV As New DataTable
    Private dtContraAccountDV As DataTable
    Dim accountCode, accountName As String


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Dim varPaymentTerms, varApprover, varTotal, varStatus As String

    Private Sub Label26_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub





    Dim varItem, varChargeAccount, varQuantity, varPrice, varSubTotal, varUnit, varRemainingBalance, varTransactionApprovalVersion As String
    Dim eachtotaltaxincluded, subtotaltaxincluded, subtotaltaxexcluded As Decimal
    Private payment As String
    Public Property PrintThe As String

    Private Sub SubChangeShowedBtn(Show As String)
        Select Case Show
            Case "Default"
                SubTriggerBtn(True, True, True, False, False, True, False)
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
        Panel3.Enabled = Details
    End Sub






    Private Sub dgvSearchFields_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSearchFields.CellClick
        Load_Editing()
        Dim selectedRow As DataGridViewRow = dgvSearchFields.SelectedRows(0)
        txtItems.Text = selectedRow.Cells("Items").Value
        varID = dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value
        txtStartTime.Text = selectedRow.Cells("Start Time").Value
        txtEndTime.Text = selectedRow.Cells("End Time").Value
        txtIssuedBy.Text = selectedRow.Cells("Issued By").Value
        txtAmountIssued.Text = selectedRow.Cells("Amount Issued").Value
        dtpDate.Text = selectedRow.Cells("Date Issued").Value
        dtpPostingPeriod.Text = selectedRow.Cells("Posting Period").Value
        txtRemarks.Text = selectedRow.Cells("Remarks").Value



        ClearDataGridViewRows(dialogList.dgPublicList)



    End Sub

    Private Sub Load_Editing()
        Dim selectedRow As DataGridViewRow = dgvSearchFields.SelectedRows(0)

    End Sub



    Private Sub btnDelete_ClcbxNameick(sender As Object, e As EventArgs) Handles btnDelete.Click

        Dim Confirmed As DialogResult = MessageBox.Show("Are you sure you want to Delete this transaction", "Warning!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If Confirmed = DialogResult.Yes Then
            Dim LinkIDToDelete As Int64 = dgvSearchFields.SelectedRows(0).Cells("ID").Value
            deleteRecord(LinkIDToDelete)
            subdataGridViewLoadMain()
        Else
            Return
        End If
    End Sub
    Friend Sub deleteRecord(LinkIDToDelete)
        strSQL = "UPDATE [Public Market Ticketing] SET Active = 0 WHERE [ID] = " & LinkIDToDelete & " "
        funExecuteNoneQuery(strSQL)
    End Sub

    Private Sub frm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        AddHandler dgvSearchFields.CellFormatting, AddressOf dgvSearchFields_CellFormatting


        SetPanelBackgroundImages()

        Top = 0
        Left = 0


        If Me.ClientSize.Width > 100 Then

            gbxList.Width = Me.ClientSize.Width / 1.75
            gbxDetails.Width = Me.ClientSize.Width / 2.25


            gbxDetails.Left = gbxList.Right
        End If


        LoadAutoCompleteTime()

        subformLoad()
        SubChangeShowedBtn("Default")
        LoadInvoice()
        dgvSearchFields.ForeColor = Color.Black
    End Sub

    Private Sub dgvSearchFields_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvSearchFields.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgvSearchFields.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Amount Issued"}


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

    End Sub

    Private Sub subformLoad()
        boolMake = True
        Load()
        subdataGridViewLoadMain()
        SubChangeShowedBtn("Default")
        txtSearch.Focus()
    End Sub



    Private Sub SubClear_Inputs()
        txtItems.Text = ""
        txtStartTime.Text = ""
        txtEndTime.Text = ""
        txtIssuedBy.Text = ""
        txtAmountIssued.Text = ""
        txtRemarks.Text = ""
    End Sub


    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Load()
        boolMake = False
        subdataGridViewLoadMain()
        SubChangeShowedBtn("Default")
        gbxList.Enabled = True
    End Sub
    Private Sub LoadInvoice()
        subdataGridViewLoadMain()
        SubArrange()
        gbxList.Enabled = True
        gbxDetails.Enabled = False
        boolAdd = True

    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            SubClear_Inputs()
            txtSearch.Text = ""
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbxDetails.Enabled = True
            gbxList.Enabled = False
            boolAdd = True

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        SubChangeShowedBtn("Adding")
    End Sub





    Private Sub Load()
        dtpDate.Value = funGetServerDateTime()
        dtpPostingPeriod.Value = funGetServerDateTime()
    End Sub


    Private Sub SubArrange()
        With dgvSearchFields

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("Items").Visible = True
            .Columns("Start Time").Visible = True
            .Columns("End Time").Visible = True
            .Columns("Date Issued").Visible = True
            .Columns("Posting Period").Visible = True
            .Columns("Remarks").Visible = True
            .Columns("Remarks").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Created By").Visible = False
            .Columns("Created Date").Visible = False
            .Columns("Active").Visible = False

        End With
    End Sub
    Private Sub subdataGridViewLoadMain()



        Dim condition As String = "Public Market Ticketing"
        Dim parameters() As SqlParameter
        strSQL = "SELECT * FROM [Public Market Ticketing] Where Active = 1 ORDER BY ID DESC"
        parameters = {
                    New SqlParameter("@condition", condition)
                    }

        dtSearchList = funExecuteQueryImage(strSQL, parameters)
        boolDataGridViewCellClick = False
        dgvSearchFields.DataSource = dtSearchList
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()


        If Not dgvSearchFields.CurrentCell Is Nothing And lngDataGridIndex < dtSearchList.Rows.Count Then
            dgvSearchFields.CurrentCell = dgvSearchFields.Rows(lngDataGridIndex).Cells(2)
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
        txtItems.Text = ""
        txtStartTime.Text = ""
        txtEndTime.Text = ""
        txtRemarks.Text = ""
    End Sub

    Private Sub txtAmountIssued_TextChanged(sender As Object, e As EventArgs) Handles txtAmountIssued.TextChanged
        If boolMake Then
            ' Remove any non-numeric characters (if any)
            Dim input As String = txtAmountIssued.Text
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
            txtAmountIssued.Text = input
            txtAmountIssued.SelectionStart = txtAmountIssued.Text.Length ' Keep the cursor at the end
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click


        Dim linkID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")
        Dim Status, DocumentType As String
        Status = "Posted"
        DocumentType = "Public Market Ticketing"

        If txtItems.Text = "" Or txtStartTime.Text = "" Or txtEndTime.Text = "" Or txtAmountIssued.Text = "" Or txtIssuedBy.Text = "" Then
            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Exit Sub
        End If

        Try
            Dim strSQL As String = ""
            Dim strSQLtoTransactionTable As String = ""

            If boolAdd Then
                ' Build the INSERT query
                strSQL = String.Format("
                INSERT INTO [Public Market Ticketing] 
                ([Link ID], [Items], [Start Time], [End Time], [Issued By], [Date Issued], [Amount Issued], [Posting Period], [Remarks], [Created By], [Created Date], [Active])
                VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}')",
                linkID,
                txtItems.Text.Replace("'", "''"),
                txtStartTime.Text.Replace("'", "''"),
                txtEndTime.Text.Replace("'", "''"),
                txtIssuedBy.Text.Replace("'", "''"),
                Convert.ToDateTime(dtpDate.Text).ToString("yyyy-MM-dd HH:mm:ss"),
                Decimal.Parse(txtAmountIssued.Text),
                Convert.ToDateTime(dtpPostingPeriod.Text).ToString("yyyy-MM-dd HH:mm:ss"),
                txtRemarks.Text.Replace("'", "''"),
                strUser.Replace("'", "''"),
                funGetServerDateTime().ToString("yyyy-MM-dd HH:mm:ss"), 1)


                strSQLtoTransactionTable = String.Format("
                INSERT INTO [Transaction Table] 
                ([Link ID], [Status], [AP AR], [Document Type ID], [Invoice Date], [Total], [Funds ID])
                VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}')",
                linkID.Replace("'", "''"),
                Status.Replace("'", "''"),
                DocumentType.Replace("'", "''"),
                "30",
                funGetServerDateTime().ToString("yyyy-MM-dd"),
                Decimal.Parse(txtAmountIssued.Text), 1)

                funExecuteNoneQuery(strSQLtoTransactionTable)





            Else
                ' Ensure a row is selected for updating
                If dgvSearchFields.SelectedRows.Count = 0 Then
                    MessageBox.Show("No record selected for updating.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                Dim selectedRow As DataGridViewRow = dgvSearchFields.SelectedRows(0)
                Dim recordID As String = selectedRow.Cells("ID").Value.ToString()
                Dim recordLinkID As String = selectedRow.Cells("Link ID").Value.ToString()

                ' Build the UPDATE query
                strSQL = String.Format("
                UPDATE [Public Market Ticketing] SET 
                [Items] = '{0}', 
                [Start Time] = '{1}', 
                [End Time] = '{2}', 
                [Issued By] = '{3}', 
                [Date Issued] = '{4}', 
                [Amount Issued] = '{5}', 
                [Posting Period] = '{6}',
                [Remarks] = '{7}'
                WHERE [ID] = {8}",
                txtItems.Text.Replace("'", "''"),
                txtStartTime.Text.Replace("'", "''"),
                txtEndTime.Text.Replace("'", "''"),
                txtIssuedBy.Text.Replace("'", "''"),
                Convert.ToDateTime(dtpDate.Text).ToString("yyyy-MM-dd HH:mm:ss"),
                Decimal.Parse(txtAmountIssued.Text),
                Convert.ToDateTime(dtpPostingPeriod.Text).ToString("yyyy-MM-dd HH:mm:ss"),
                txtRemarks.Text.Replace("'", "''"),
                recordID)

                strSQLtoTransactionTable = "UPDATE [Transaction Table] SET Total = " & Decimal.Parse(txtAmountIssued.Text) & " WHERE [Link ID] = " & recordLinkID

                funExecuteNoneQuery(strSQLtoTransactionTable)

            End If
            ' Execute the query
            If funExecuteNoneQuery(strSQL) Then
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                subformLoad()
            Else
                MessageBox.Show("Failed to save data.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub




    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        boolMake = True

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
    End Sub



    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvSearchFields.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgvSearchFields.CurrentCell Is Nothing Then
            varItems = dgvSearchFields.Item("Items", dgvSearchFields.CurrentRow.Index).Value
            txtItems.Text = varItems
            varStartTime = dgvSearchFields.Item("Start Time", dgvSearchFields.CurrentRow.Index).Value
            txtStartTime.Text = varStartTime
            varEndTime = dgvSearchFields.Item("End Time", dgvSearchFields.CurrentRow.Index).Value
            txtEndTime.Text = varEndTime
            varIssuedBy = dgvSearchFields.Item("Issued By", dgvSearchFields.CurrentRow.Index).Value
            txtIssuedBy.Text = varIssuedBy
            varDate = dgvSearchFields.Item("Date Issued", dgvSearchFields.CurrentRow.Index).Value
            dtpDate.Text = varDate
            varAmountIssued = dgvSearchFields.Item("Amount Issued", dgvSearchFields.CurrentRow.Index).Value
            txtAmountIssued.Text = varAmountIssued
            varPostingPeriod = dgvSearchFields.Item("Posting Period", dgvSearchFields.CurrentRow.Index).Value
            dtpPostingPeriod.Text = varPostingPeriod
            varRemarks = dgvSearchFields.Item("Remarks", dgvSearchFields.CurrentRow.Index).Value
            txtRemarks.Text = varRemarks
        End If
    End Sub






    Private Sub LoadAutoCompleteTime()
        Dim timeList As New AutoCompleteStringCollection()
        Dim time As DateTime = DateTime.Today

        ' Generate time slots from 12:00 AM to 11:30 PM with 30-minute intervals
        For i As Integer = 0 To 47
            timeList.Add(time.ToString("hh:mm tt"))
            time = time.AddMinutes(30)
        Next

        ' Assign to TextBox AutoComplete
        txtStartTime.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtStartTime.AutoCompleteSource = AutoCompleteSource.CustomSource
        txtStartTime.AutoCompleteCustomSource = timeList

        txtEndTime.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtEndTime.AutoCompleteSource = AutoCompleteSource.CustomSource
        txtEndTime.AutoCompleteCustomSource = timeList
    End Sub





    Private Sub subSearch()
        Dim searchQuery As String = txtSearch.Text.Trim()

        searchQuery = searchQuery.Replace("[", "[[]").Replace("]", "[]]")

        Dim filter As String = String.Format(
        "Items LIKE '%{0}%' OR " &
        "[Start Time] LIKE '%{0}%' OR " &
        "[End Time] LIKE '%{0}%' OR " &
        "[Issued By] LIKE '%{0}%' OR " &
        "CONVERT([Date Issued], 'System.String') LIKE '%{0}%'",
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

        If dgvSearchFields.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub


    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub


End Class