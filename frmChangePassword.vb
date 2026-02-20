Imports Microsoft

Public Class frmChangePassword
    Private Sub frmChangePassword_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0
    End Sub

    Private Sub subChangePassword()
        Dim dt As DataTable = funExecuteQuery("SELECT ID FROM Users WHERE (user_id = " & lngUser &
                                                                       ") AND (Password = N'" & txtCurrent.Text & "')")

        If dt.Rows.Count > 0 Then
            If Trim(txtNew.Text) <> "" Then
                If txtNew.Text = txtConfirm.Text Then
                    funExecuteQuery("Update Users SET Password = '" & txtNew.Text &
                                                       "' WHERE (ID = " & lngUser & ")")

                    MessageBox.Show("Password changed.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Dispose()
                Else
                    MessageBox.Show("New password does not match with confirm password.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtNew.Focus()
                End If
            Else
                MessageBox.Show("New password must not be empty.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNew.Focus()
            End If
        Else
            MessageBox.Show("Current password does not match to your account.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCurrent.Focus()
        End If
    End Sub

    Private Sub frmChangePassword_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dispose()
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        subChangePassword()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Close()
    End Sub

    Private Sub txtCurrent_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCurrent.KeyDown
        If e.KeyValue = Keys.Enter Then
            txtNew.Focus()
        End If
    End Sub

    Private Sub txtNew_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNew.KeyDown
        If e.KeyValue = Keys.Enter Then
            txtConfirm.Focus()
        End If
    End Sub

    Private Sub txtConfirm_KeyDown(sender As Object, e As KeyEventArgs) Handles txtConfirm.KeyDown
        If e.KeyValue = Keys.Enter Then
            subChangePassword()
        End If
    End Sub
End Class