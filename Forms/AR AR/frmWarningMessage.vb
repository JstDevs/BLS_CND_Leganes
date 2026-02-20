Public Class frmWarningMessage

    Public Property DontShowAgain As Boolean


    Public Sub New(message As String)
        InitializeComponent()
        lblMessage.Text = message
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click

        DontShowAgain = chkDontShowAgain.Checked
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub
End Class
