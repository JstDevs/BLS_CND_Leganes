Public Class frmPPACodeInput

    Public Property PPAValue As String
    Public Property PPAHeader As String
    Public Property PPALabel As String
    Public Property PPAText As String
    Public Property PPAButton As String

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If String.IsNullOrWhiteSpace(txtPPA.Text) Then
            MessageBox.Show("Please enter a PPA Code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        PPAValue = txtPPA.Text
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub frmPPACodeInput_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PPAValue = ""
        Me.Text = PPAHeader
        Label1.Text = PPALabel
        txtPPA.Text = PPAText
        btnOk.Text = PPAButton
    End Sub
End Class