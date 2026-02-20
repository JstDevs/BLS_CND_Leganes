Imports System.Diagnostics.Contracts
Imports System.Text.RegularExpressions

Public Class frmChartofAccounts
    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim numberPattern As String = "^\d+$"
    Dim lngAccessID As Long = 23
    Dim strTable As String = "[Chart of Accounts]"
    Dim varCode, varAccountCode, varName, varDescription, varFinancialStatement, varAccountCategory, varAccountType, varAccountSubType, varRecordType As String
    Public strOrigin As String

    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        SetPanelBackgroundImages()

        Me.Top = 0
        Me.Left = 0
        txtSearch.Text = ""
        subFormLoad()
        originForm()
        dgList.ForeColor = Color.Black
    End Sub
    Private Sub originForm()
        If strOrigin = "Main" Then

        ElseIf strOrigin = "Voucher" Then
            Me.StartPosition = FormStartPosition.CenterScreen
            cbxRecordType.Enabled = True
            cbxRecordType.Text = "Credit"
            Label9.Enabled = True
        End If

    End Sub
    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If gbDescription IsNot Nothing Then
            gbDescription.BackgroundImage = resourcesManager.activeBackground
            gbDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel1 IsNot Nothing Then
            Panel1.BackgroundImage = resourcesManager.activeBackground
            Panel1.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub
    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If strOrigin = "Main" Then


            If varName <> txtName.Text Or varCode <> txtCode.Text Or varAccountCategory <> cbxAccountCategory.Text _
            Or varAccountSubType <> cbxAccountSubtype.Text Or varAccountType <> cbxAccountType.Text Or varRecordType <> cbxRecordType.Text Then
                If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                    e.Cancel = True
                Else
                    Me.Dispose()
                End If
            Else
                Me.Dispose()
            End If
        Else
            Me.Dispose()
        End If
    End Sub
    Private Sub subClearFields()
        txtCode.Text = ""
        txtName.Text = ""
        cbxAccountCategory.Text = ""
        cbxAccountType.Text = ""
        cbxAccountSubtype.Text = ""
        cbxRecordType.Text = ""
        txtDescription.Text = ""
        txtAccountNumber.Text = ""
    End Sub
    Private Function funValidate(email As String, validatedEmail As TextBox, validator As String, aliasName As String)

        If Regex.IsMatch(email, validator) Then
            validatedEmail.BackColor = SystemColors.Window
            validatedEmail.ForeColor = SystemColors.WindowText
            Return True
        Else
            validatedEmail.BackColor = Color.LightCoral
            validatedEmail.ForeColor = Color.Black
            MessageBox.Show($"Invalid format for {aliasName}.", "Validation Result", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
    End Function
    Private Sub readOnlyFalse()
        txtAccountNumber.ReadOnly = True
        txtCode.ReadOnly = True
        txtDescription.ReadOnly = True
        txtName.ReadOnly = True
        cbxAccountCategory.Enabled = False
        cbxAccountSubtype.Enabled = False
        cbxAccountType.Enabled = False
    End Sub
    Private Sub readOnlyTrue()
        txtAccountNumber.ReadOnly = False
        txtCode.ReadOnly = False
        txtDescription.ReadOnly = False
        txtName.ReadOnly = False
        cbxAccountCategory.Enabled = True
        cbxAccountSubtype.Enabled = True
        cbxAccountType.Enabled = True
    End Sub
    Public Sub subFormLoad()
        txtName.Text = ""
        subComboBoxLoad("Name", "Account Type", cbxAccountType)
        subComboBoxLoad("Name", "Account SubType", cbxAccountSubtype)
        subComboBoxLoad("Name", "Account Category", cbxAccountCategory)

        subDataGridViewLoad()
        subArrangeGrid()
        readOnlyFalse()

        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, a.Code, a.[Account Code], a.Name, a.Description, a.[Account Type ID], b.Name As 'Account Type', a.[Account SubType ID], c.Name As 'Account SubType', a.[Account Category ID], d.Name As 'Account Category', a.[Normal Balance] " &
        " FROM " & strTable & " As a" &
        " INNER JOIN [Account Type] As b On a.[Account Type ID] = b.ID " &
        " INNER JOIN [Account SubType] As c On a.[Account SubType ID] = c.ID " &
        " INNER JOIN [Account Category] As d On a.[Account Category ID] = d.ID " &
        "WHERE (a.Active = 1) ORDER BY a.Name"
        dt = funExecuteQuery(strSQL)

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
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                Dim value As String = If(IsDBNull(dt.Rows(i)(strDatabaseColumn)), "", dt.Rows(i)(strDatabaseColumn).ToString())
                cbxParam.Items.Add(value)
            Next
            cbxParam.SelectedIndex = 0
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

    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Code").Width = 100
            .Columns("Name").Width = 350
            .Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Description").Visible = False
            .Columns("Account Type").Width = 100
            .Columns("Account Type ID").Visible = False
            .Columns("Account SubType").Width = 100
            .Columns("Account SubType ID").Visible = False
            .Columns("Account Category").Width = 100
            .Columns("Account Category").Visible = False
            .Columns("Normal Balance").Width = 100
            .Columns("Account Category ID").Visible = False


        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            subClearFields()
            txtSearch.Text = ""
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            readOnlyTrue()
            gbList.Enabled = False
            txtName.Text = ""
            txtName.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            readOnlyTrue()
            gbList.Enabled = False
            txtName.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub accountnumberchange(sender As Object, e As EventArgs) Handles cbxAccountType.SelectedIndexChanged, cbxAccountSubtype.SelectedIndexChanged, cbxAccountCategory.SelectedIndexChanged, txtCode.TextChanged

        txtAccountNumber.Text = $"{subGetCode("Account Type", cbxAccountType.Text)}-{subGetCode("Account SubType", cbxAccountSubtype.Text)}-{subGetCode("Account Category", cbxAccountCategory.Text)}-{txtCode.Text}"

    End Sub
    Private Function subGetCode(ByVal strDataTable As String, ByVal strCondition As String) As String
        strSQL = "SELECT Code FROM [" & strDataTable & "] WHERE LOWER(Name) = LOWER('" & strCondition.Replace("'", "''") & "') AND Active = 1"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Dim code As String = dt.Rows(0)("Code").ToString()
            Return code
        Else
            Return String.Empty
        End If
    End Function



    Private Function funDeleteValidate(dbTable As String, dbColumn As String, selectedRow As Object, aliasNmae As String)

        dt = funExecuteQuery("SELECT ID FROM " & dbTable & " WHERE (" & dbColumn & " = '" & selectedRow &
                                                    "') AND (Active = 1)")

        If dt.Rows.Count > 0 Then
            MessageBox.Show($"{aliasNmae}", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return False

        Else
            Return True
        End If


    End Function
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then
            If Not funDeleteValidate("[Budget]", "[Chart of Accounts ID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "COA is being used in Budget Form!") Then Exit Sub



            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE " & strTable & " SET Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser &
                                     "' WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL), "")
                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)
                If boolExecuteNoneQuery Then
                    lngDataGridIndex = 0
                    subFormLoad()
                    MessageBox.Show("Deleted successfully!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub


    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
    End Function
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtName.Text = "" Or cbxRecordType.Text = "" Or txtCode.Text = "" Or cbxAccountCategory.Text = "" Or cbxAccountType.Text = "" Or cbxAccountSubtype.Text = "" Then

            MessageBox.Show("Please fill-up all Fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Name = N'" & funReplace(txtName.Text) &
                                                            "')) AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "INSERT INTO " & strTable & " (Code, [Account Code], Name, Description, [Account Type ID], [Account SubType ID], [Account Category ID], [Normal Balance], Active, [Created By], [Created Date]) " &
                                 "VALUES (N'" & funReplace(txtCode.Text) &
                        "',N'" & funReplace(txtAccountNumber.Text) &
                        "',N'" & funReplace(txtName.Text) &
                                 "',N'" & funReplace(txtDescription.Text) &
                                 "'," & funGetID("Name", "[Account Type]", cbxAccountType) &
                                 "," & funGetID("Name", "[Account SubType]", cbxAccountSubtype) &
                                 "," & funGetID("Name", "[Account Category]", cbxAccountCategory) &
                                 ",'" & cbxRecordType.Text &
                                 "', 1, '" & strUser & "', GETDATE())"
                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL), "")
                    End If

                Else

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Name = N'" & funReplace(txtName.Text) &
                                                            "')) AND (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value &
                                                            ") AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "UPDATE " & strTable & " SET Code = '" & funReplace(txtCode.Text) &
                                 "',[Account Code] = '" & funReplace(txtAccountNumber.Text) &
                        "',Name = '" & funReplace(txtName.Text) &
                                 "',Description = '" & funReplace(txtDescription.Text) &
                                 "',[Account Type ID] = " & funGetID("Name", "[Account Type]", cbxAccountType) &
                                 ",[Account SubType ID] = " & funGetID("Name", "[Account SubType]", cbxAccountSubtype) &
                                 ",[Account Category ID] = " & funGetID("Name", "[Account Category]", cbxAccountCategory) &
                                 ",[Normal Balance] = '" & cbxRecordType.Text &
                                 "', [Modify By] = '" & strUser & "', [Modify Date] = GETDATE() " &
                                 "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                        strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL), "")
                    End If

                End If

                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                If boolExecuteNoneQuery Then
                    subFormLoad()
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    If strSourceForm = frmAllocation.Text Then
                        frmAllocation.subSubdepartmentComboBoxLoad()
                    End If
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim apInvoiceForm As New frmChartofAccountsSettings
        apInvoiceForm.BringToFront()
        apInvoiceForm.MdiParent = frmDigitization
        apInvoiceForm.Show()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub dgList_CurrentCellChangedtoDV(sender As Object, e As EventArgs) Handles dgList.CellContentDoubleClick
        Select Case strOrigin
            Case "Voucher"
                subDisbursementVoucherClick()
        End Select
    End Sub
    Private Sub subDisbursementVoucherClick()
        If Not dgList.CurrentCell Is Nothing Then
            If strOrigin = "Main" Then

            ElseIf strOrigin = "Voucher" Then

                If frmDisbursementVoucher.customerID = "" And Not frmDisbursementVoucher.isStandalone Then
                    MessageBox.Show("Choose an Obligation Request first", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.Close()
                Else
                    If cbxRecordType.Text = "" Then
                        MessageBox.Show("Choose a Normal Balance", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else



                        frmDisbursementVoucher.lblAccountCodes.Text = varAccountCode
                        frmDisbursementVoucher.lblAccount.Text = varName
                        frmDisbursementVoucher.ledgerContraAccount = varName
                        frmDisbursementVoucher.ledgerContraAccountCode = varAccountCode
                        frmDisbursementVoucher.ContraNormalBalance = cbxRecordType.Text
                        frmDisbursementVoucher.lblNormalBalance.Text = cbxRecordType.Text
                        frmDisbursementVoucher.ledgerNormalBalance = cbxRecordType.Text

                        'Clear List here
                        frmDisbursementVoucher.ClearDataGridViewRows(frmDisbursementVoucher.dgvSearchFields)
                        frmDisbursementVoucher.ClearDataGridViewRows(dialogList.dgPublicList)

                        frmDisbursementVoucher.LoadCommunityTaxCertificateData(frmDisbursementVoucher.ledgerlink)

                        'Compute the amount due here
                        Dim parsedDecimal As Decimal = Decimal.Parse(frmDisbursementVoucher.txtTotal.Text)
                        If cbxRecordType.Text = "Credit" Then
                            frmDisbursementVoucher.dtGeneralLedgerDV.Rows.Add(frmDisbursementVoucher.ledgerlink, frmDisbursementVoucher.ledgerfundid, frmDisbursementVoucher.ledgerfund, varName, varName, varAccountCode, 0, parsedDecimal, "Disbursement Voucher")
                        ElseIf cbxRecordType.Text = "Debit" Then
                            frmDisbursementVoucher.dtGeneralLedgerDV.Rows.Add(frmDisbursementVoucher.ledgerlink, frmDisbursementVoucher.ledgerfundid, frmDisbursementVoucher.ledgerfund, varName, varName, varAccountCode, parsedDecimal, 0, "Disbursement Voucher")
                        End If

                        'frmDisbursementVoucher.dtContra.Rows.Add(frmDisbursementVoucher.ContraID, varAccountCode, varName, cbxRecordType.Text, 0.00)
                        Me.Close()
                    End If
                End If
            End If
        End If
    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            frmDisbursementVoucher.ContraID = dgList.Item("ID", dgList.CurrentRow.Index).Value
            varCode = dgList.Item("Code", dgList.CurrentRow.Index).Value
            txtCode.Text = varCode
            varName = dgList.Item("Name", dgList.CurrentRow.Index).Value
            txtName.Text = varName
            varAccountCode = dgList.Item("Account Code", dgList.CurrentRow.Index).Value
            txtAccountNumber.Text = varAccountCode
            varDescription = dgList.Item("Description", dgList.CurrentRow.Index).Value
            txtDescription.Text = varDescription
            varAccountCategory = dgList.Item("Account Category", dgList.CurrentRow.Index).Value
            cbxAccountCategory.Text = varAccountCategory
            varAccountType = dgList.Item("Account Type", dgList.CurrentRow.Index).Value
            cbxAccountType.Text = varAccountType
            varAccountSubType = dgList.Item("Account SubType", dgList.CurrentRow.Index).Value
            cbxAccountSubtype.Text = varAccountSubType
            varRecordType = dgList.Item("Normal Balance", dgList.CurrentRow.Index).Value
            If strOrigin = "Main" Then
                cbxRecordType.Text = varRecordType
            End If

        End If
    End Sub
    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtSearch.Text & "%' OR Code like '%" & txtSearch.Text & "%' OR [Account Code] like '%" & txtSearch.Text & "%' OR [Account Type] like '%" & txtSearch.Text & "%' OR [Account SubType] like '%" & txtSearch.Text & "%' OR [Normal Balance] like '%" & txtSearch.Text & "%'")
        If dgList.Rows.Count > 0 Then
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