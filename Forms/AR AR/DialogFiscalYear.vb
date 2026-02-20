Imports System.Windows.Documents

Public Class DialogFiscalYear
    Dim strSQL As String
    Dim dtTable As DataTable
    Private Sub DialogFiscalYear_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        strSQL = " SELECT ID,Year,[Month Start],[Month End] FROM [Fiscal Year]"
        dtTable = funExecuteQuery(strSQL)
        dgvSearchfield.DataSource = dtTable
        dgvSearchfield.Columns("ID").Visible = False
        dgvSearchfield.ForeColor = Color.Black
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        If Not dgvSearchfield.SelectedRows.Count = 0 Then
            Dim FSdate As Date = dgvSearchfield.SelectedRows(0).Cells("Year").Value
            Dim FSYear As String = Year(FSdate)
            frmBeginningBalance.btnFiscalYear.Text = FSYear
            BeginningBalance.FSID = dgvSearchfield.SelectedRows(0).Cells("ID").Value
            BeginningBalance.LoadSearchList()
            Me.Close()
        Else
            MessageBox.Show("EME")
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class