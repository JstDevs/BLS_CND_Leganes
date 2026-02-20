Public Class frmPostingPeriod



    Public Property PostingDateValue As DateTime

    Private Sub frmPostingPeriod_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpPostingDate.Value = DateTime.Now
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If String.IsNullOrWhiteSpace(dtpPostingDate.Text) Then
            MessageBox.Show("Please enter a Posting Date", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        PostingDateValue = dtpPostingDate.Value
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub
End Class