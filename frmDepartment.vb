Imports System.Linq.Expressions
Imports System.Runtime.ConstrainedExecution
Imports Microsoft

Public Class frmDepartment

    Dim strSQL As String
    Dim dt As DataTable
    Dim lngAccess As Long
    Dim boolAdd As Boolean
    Dim lngDataGridIndex As Integer

    Private Sub frmDepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0

        txtSearch.Text = ""
        pLoad()
    End Sub

    Private Sub pLoad()
        txtDescription.Text = ""

        subDataGridLoad(txtSearch.Text)
        pnlDescription.Enabled = False
        pnlData.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
    ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub

    Private Sub subDataGridLoad(ByVal search_param As String)
        strSQL = "SELECT ID, Description FROM Department WHERE (Active = 1) AND (Description LIKE N'%" & search_param & "%') ORDER BY Description"
        dt = funExecuteQuery(strSQL)
        dgvData.DataSource = dt

        With dgvData
            .Columns("ID").Visible = False
            .Columns("Description").Width = 300
        End With

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        'If funAccess(lngUser, lngAccess, "mod_access_add") Then
        lngDataGridIndex = 0
        subButtonEnable(False, False, False, True, True)
        pnlDescription.Enabled = True
        pnlData.Enabled = False
        txtDescription.Text = ""
        txtDescription.Focus()
        'Else
        '    MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        'If funAccess(lngUser, lngAccess, "mod_access_edit") Then
        lngDataGridIndex = dgvData.CurrentCell.RowIndex
        boolAdd = False
        subButtonEnable(False, False, False, True, True)
        pnlDescription.Enabled = True
        pnlData.Enabled = False
        txtDescription.Focus()
        'Else
        '    MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        'If funAccess(lngUser, lngAccess, "mod_access_delete") Then
        If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            strSQL = "UPDATE Department SET Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser &
                         "' WHERE (ID = " & dgvData.Item(0, dgvData.CurrentRow.Index).Value & ")"
            If funExecuteNoneQuery(strSQL) Then
                funExecuteNoneQuery(funAuditTrail(Me.Text, "Deleted", strSQL))

                lngDataGridIndex = 0
                pLoad()
                MessageBox.Show("Data Deleted!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
        'Else
        '    MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtDescription.Text = "" Then
            MessageBox.Show("Please fill-up description.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM Department " &
                                                            "WHERE (Description = N'" & txtDescription.Text &
                                                            "') AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtDescription.Focus()
                        MessageBox.Show("Data already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQL = "INSERT INTO Department " &
                                 "(Description, Active, [Created By], [Created Date]) " &
                                 "VALUES (N'" & txtDescription.Text &
                                 "', 1, '" & strUser & "', GETDATE())"

                        If funExecuteNoneQuery(strSQL) Then
                            funExecuteNoneQuery(funAuditTrail(Me.Text, "New", strSQL))
                        End If

                    End If

                Else

                    dt = funExecuteQuery("SELECT ID FROM Department " &
                                                            "WHERE (Description = N'" & txtDescription.Text &
                                                            "') AND (ID <> " & dgvData.Item(0, dgvData.CurrentRow.Index).Value &
                                                            ") AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtDescription.Focus()
                        MessageBox.Show("Data already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQL = "UPDATE Department " &
                                 "SET Description = N'" & txtDescription.Text &
                                 "', [Created By] = '" & strUser & "', [Created Date] = GETDATE() " &
                                 "WHERE (ID = " & dgvData.Item(0, dgvData.CurrentRow.Index).Value & ")"

                        If funExecuteNoneQuery(strSQL) Then
                            funExecuteNoneQuery(funAuditTrail(Me.Text, "Edit", strSQL))
                        End If
                    End If
                End If

                pLoad()
                MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        pLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub frmDepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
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

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subDataGridLoad(txtSearch.Text)
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyValue = Keys.Enter Then
            subDataGridLoad(txtSearch.Text)
        End If
    End Sub

    Private Sub dgvData_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvData.CurrentCellChanged
        If Not dgvData.CurrentCell Is Nothing Then
            txtDescription.Text = dgvData.Item("Description", dgvData.CurrentRow.Index).Value
        End If
    End Sub
End Class