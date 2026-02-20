Imports System.Text.RegularExpressions
Public Class frmPaymentTerms

    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 21
    Dim strTable As String = "[Payment Terms]"
    Dim numberPattern As String = "^\d+$"
    Dim varCode, varName, varNOD As String
    Private Sub frmDepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
    Private Sub frmDepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If varCode <> txtCode.Text Or varName <> txtName.Text Or varNOD <> txtNumberofDays.Text Then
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
        txtCode.Text = ""
        txtName.Text = ""
        txtNumberofDays.Text = ""
        subDataGridViewLoad()
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT ID, Code, Name, NumberOfDays FROM " & strTable &
        " WHERE (Active = 1) ORDER BY Name"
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
            .Columns("Code").Width = 200
            .Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("NumberOfDays").Width = 250
        End With
    End Sub

    Private Sub dgList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            varCode = dgList.Item("Code", dgList.CurrentRow.Index).Value
            txtCode.Text = varCode
            varName = dgList.Item("Name", dgList.CurrentRow.Index).Value
            txtName.Text = varName
            varNOD = dgList.Item("NumberOfDays", dgList.CurrentRow.Index).Value
            txtNumberofDays.Text = varNOD
            'dt = funExecuteQuery("SELECT [NumberOfDays] FROM [Payment Terms] WHERE ID = " & dgList.Item("ID", dgList.CurrentRow.Index).Value)
            'txtNumberofDays.Text = dt(0)(0)
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtSearch.Text = ""
            txtCode.Text = ""
            txtName.Text = ""
            txtNumberofDays.Text = ""
            txtCode.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtCode.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub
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
            If Not funDeleteValidate("[Customer]", "[Payment Terms ID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Payment Terms is being used in Customer Form!") Then Exit Sub
            If Not funDeleteValidate("[Vendor]", "[PaymentTermsID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Payment Terms is being used in Vendor Form!") Then Exit Sub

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
    Private Function ValidateEmail(email As String, validatedEmail As TextBox, validator As String, aliasName As String)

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
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtCode.Text = "" Or txtName.Text = "" Or txtNumberofDays.Text = "" Then
            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If Not ValidateEmail(txtNumberofDays.Text, txtNumberofDays, numberPattern, "Number of Days") Then Exit Sub

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Code = N'" & funReplace(txtCode.Text) &
                                                            "') OR (Name = N'" & funReplace(txtName.Text) &
                                                            "') AND (NumberOfDays = " & txtNumberofDays.Text &
                                                            ")) AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Code or Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQL = "INSERT INTO " & strTable & " (Code, Name, NumberOfDays, Active, [Created By], [Created Date]) " &
                                 "VALUES (N'" & funReplace(txtCode.Text) &
                                 "', N'" & funReplace(txtName.Text) &
                                   "', " & txtNumberofDays.Text &
                                 ", 1, '" & strUser & "', GETDATE())"
                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL), "")

                    End If

                Else

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Code = N'" & funReplace(txtCode.Text) &
                                                            "') OR (Name = N'" & funReplace(txtName.Text) &
                                                            "') AND (NumberOfDays = " & txtNumberofDays.Text &
                                                            ")) AND (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value &
                                                            ") AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Code or Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQL = "UPDATE " & strTable & " SET Code = '" & funReplace(txtCode.Text) &
                                 "', Name = '" & funReplace(txtName.Text) &
                                 "', NumberOfDays = " & txtNumberofDays.Text &
                                 ", [Modify By] = '" & strUser & "', [Modify Date] = GETDATE() " &
                                 "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                        strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL), "")
                    End If

                End If

                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                If boolExecuteNoneQuery Then
                    subFormLoad()
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    If strSourceForm = frmAllocation.Text Then
                        frmAllocation.subDepartmentLoad(frmAllocation.txtSearch.Text)
                    End If
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtSearch.Text & "%' Or Code like '%" & txtSearch.Text & "%' Or convert(NumberOfDays, 'System.String') like '%" & txtSearch.Text & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If


    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnSearch_Click_1(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub

End Class