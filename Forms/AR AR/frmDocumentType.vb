Imports System.Text.RegularExpressions

Public Class frmDocumentType
    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim numberPattern As String = "^\d+$"
    Dim lngAccessID As Long = 12
    Dim strTable As String = "[Document Type]"
    Dim varCode, varName, varPrefix, varStartNumber, varCurrentNumber, varDocumentTypeCategory As String
    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0
        SetPanelBackgroundImages()

        txtSearch.Text = ""
        subFormLoad()
        dgList.ForeColor = Color.Black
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

        If gbList IsNot Nothing Then
            gbList.BackgroundImage = resourcesManager.activeBackground
            gbList.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub
    Private Function funValidate(email As String, validatedEmail As TextBox, validator As String, aliasName As String)

        If Regex.IsMatch(email, validator) Then
            validatedEmail.BackColor = SystemColors.Window ' Reset to default color if valid
            validatedEmail.ForeColor = SystemColors.WindowText
            Return True
        Else
            validatedEmail.BackColor = Color.LightCoral ' Light red background
            validatedEmail.ForeColor = Color.Black ' Black text color
            MessageBox.Show($"Invalid format for {aliasName}.", "Validation Result", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
    End Function
    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If btnSave.Enabled Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            Else
                Me.Dispose()
            End If
        Else
            Me.Dispose()
        End If
    End Sub

    Private Sub subFormLoad()
        txtName.Text = ""
        subComboBoxLoad("Name", "[Document Type Category]", cbxDocumentCategory)
        subDataGridViewLoad()
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, a.Code, a.Name, a.[Document Type Category ID], b.Name AS 'Document Type Category', a.Prefix, a.[Start Number], a.[Current Number], a.Suffix " &
        " FROM " & strTable & " As a" &
        " INNER JOIN [Document Type Category] As b On a.[Document Type Category ID] = b.ID " &
        "WHERE (a.Active = 1) ORDER BY a.Name"
        dt = funExecuteQuery(strSQL)

        boolDataGridViewCellClick = False
        dgList.DataSource = dt
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()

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
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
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
            .Columns("Code").Width = 350
            .Columns("Name").Width = 350
            .Columns("Document Type Category ID").Visible = False
            .Columns("Document Type Category").Visible = False
            .Columns("Prefix").Width = 100
            .Columns("Start Number").Width = 100
            .Columns("Current Number").Width = 100
            .Columns("Suffix").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            txtSearch.Text = ""
            subClearFields()
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtName.Text = ""
            txtName.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtName.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then
            If dgList.Item(0, dgList.CurrentRow.Index).Value = 5 Or
                dgList.Item(0, dgList.CurrentRow.Index).Value = 4 Or
                dgList.Item(0, dgList.CurrentRow.Index).Value = 6 Or
                dgList.Item(0, dgList.CurrentRow.Index).Value = 7 Or
                dgList.Item(0, dgList.CurrentRow.Index).Value = 8 Or
                dgList.Item(0, dgList.CurrentRow.Index).Value = 10 Or
                dgList.Item(0, dgList.CurrentRow.Index).Value = 11 Then
                MessageBox.Show("Delete Restricted for This Item", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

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
    Private Sub subClearFields()
        txtName.Text = ""
        txtCode.Text = ""
        txtPrefix.Text = ""
        txtStartNumber.Text = ""
        txtCurrentNumber.Text = ""
        cbxDocumentCategory.Text = ""
        txtSuffix.Text = ""


    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtName.Text = "" Or txtCode.Text = "" Or txtPrefix.Text = "" Or txtStartNumber.Text = "" Or txtCurrentNumber.Text = "" Or cbxDocumentCategory.Text = "" Then

            MessageBox.Show("Please fill-up Name.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If Not funValidate(txtStartNumber.Text, txtStartNumber, numberPattern, "Start Number") Then Exit Sub
        If Not funValidate(txtCurrentNumber.Text, txtCurrentNumber, numberPattern, "Current Number") Then Exit Sub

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
                        strSQL = "INSERT INTO " & strTable & " (Code, Name, [Document Type Category ID], Prefix, [Start Number], [Current Number], [Suffix], Active, [Created By], [Created Date]) " &
                                 "VALUES (N'" & funReplace(txtCode.Text) &
                                 "',N'" & funReplace(txtName.Text) &
                                 "'," & funGetID("Name", "[Document Type Category]", cbxDocumentCategory) &
                                 ",N'" & funReplace(txtPrefix.Text) &
                                 "'," & txtStartNumber.Text &
                                 "," & txtCurrentNumber.Text &
                                 ",N'" & funReplace(txtSuffix.Text) &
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
                                 "',Name = '" & funReplace(txtName.Text) &
                                 "',[Document Type Category ID] = '" & funGetID("Name", "[Document Type Category]", cbxDocumentCategory) &
                                 "',Prefix = '" & funReplace(txtPrefix.Text) &
                                 "',[Start Number] = '" & txtStartNumber.Text &
                                 "',[Current Number] = '" & txtCurrentNumber.Text &
                                 "',Suffix = '" & funReplace(txtSuffix.Text) &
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
    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtSearch.Text & "%' Or Code like '%" & txtSearch.Text & "%' Or Prefix like '%" & txtSearch.Text & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If


    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            txtCode.Text = If(Convert.IsDBNull(dgList.Item("Code", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Code", dgList.CurrentRow.Index).Value.ToString())
            txtName.Text = If(Convert.IsDBNull(dgList.Item("Name", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Name", dgList.CurrentRow.Index).Value.ToString())
            cbxDocumentCategory.Text = If(Convert.IsDBNull(dgList.Item("Document Type Category", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Document Type Category", dgList.CurrentRow.Index).Value.ToString())
            txtPrefix.Text = If(Convert.IsDBNull(dgList.Item("Prefix", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Prefix", dgList.CurrentRow.Index).Value.ToString())
            txtStartNumber.Text = If(Convert.IsDBNull(dgList.Item("Start Number", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Start Number", dgList.CurrentRow.Index).Value.ToString())
            txtCurrentNumber.Text = If(Convert.IsDBNull(dgList.Item("Current Number", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Current Number", dgList.CurrentRow.Index).Value.ToString())
            txtSuffix.Text = If(Convert.IsDBNull(dgList.Item("Suffix", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Suffix", dgList.CurrentRow.Index).Value.ToString())
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub
End Class