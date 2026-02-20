Public Class frmDigitization
    Private Sub frmDigitization_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        subReadConfig()

        frmLoad()
    End Sub

    Private Sub frmLoad()
        BackgroundColor()
        MenuStrip1.Visible = False

        frmLogin.MdiParent = Me
        frmLogin.Show()
    End Sub

    Private Sub BackgroundColor()
        Dim child As Control
        For Each child In Me.Controls
            If TypeOf child Is MdiClient Then
                child.BackColor = Color.WhiteSmoke
                Exit For
            End If
        Next
        child = Nothing
    End Sub

    Private Sub frmDigitization_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If MessageBox.Show("Exit application?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        Else
            End
        End If
    End Sub

    Private Sub ExitApplicationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitApplicationToolStripMenuItem.Click
        Close()
    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        For Each frmClose As Form In Me.MdiChildren
            frmClose.Dispose()
        Next

        frmLoad()
    End Sub

    Private Sub ChangePasswordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChangePasswordToolStripMenuItem.Click
        frmChangePassword.BringToFront()
        frmChangePassword.MdiParent = Me
        frmChangePassword.Show()
    End Sub

    Private Sub DocumentsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DocumentsToolStripMenuItem.Click
        frmDocuments.BringToFront()
        frmDocuments.MdiParent = Me
        frmDocuments.Show()
    End Sub

    Private Sub UserManagementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UserManagementToolStripMenuItem.Click

    End Sub

    Private Sub UserAccessManagementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UserAccessManagementToolStripMenuItem.Click

    End Sub

    Private Sub DepartmentManagementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DepartmentManagementToolStripMenuItem.Click
        'If funAccess(lngUser, 59, "mod_access_active") Then
        frmDepartment.BringToFront()
        frmDepartment.MdiParent = Me
        frmDepartment.Show()
        'Else
        '    MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'End If
    End Sub
End Class