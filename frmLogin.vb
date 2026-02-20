Imports Microsoft

Public Class frmLogin
    Dim strSQL As String
    Dim dt As DataTable
    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUserName.Focus()
    End Sub

    Private Sub frmLogin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If MessageBox.Show("Exit application?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            End
        Else
            e.Cancel = True
            txtUserName.Focus()
        End If
    End Sub

    Private Sub subAccessValidate()
        strSQL = "SELECT ID, [User Name] " &
        "FROM Users " &
        "WHERE (Active = 1) AND " &
        "([User Name] = N'" & txtUserName.Text & "') AND (Password = N'" & txtPassword.Text & "')"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            strUser = dt.Rows(0)("User Name")
            lngUser = dt.Rows(0)("ID")

            frmDigitization.MenuStrip1.Visible = True

            Me.Dispose()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Text = ""
            txtUserName.Text = ""
            txtUserName.Focus()
        End If
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        subAccessValidate()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Close()
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyValue = Keys.Enter Then
            subAccessValidate()
        End If
    End Sub

    Private Sub txtUserName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUserName.KeyDown
        If e.KeyValue = Keys.Enter Then
            txtPassword.Focus()
        End If
    End Sub
End Class