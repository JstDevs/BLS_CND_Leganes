Public Class frmDialog

    Private strSQL As String
    Private dt As New DataTable
    Private Sub frmDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Select Case frmGeneralRevision.toList
            Case "Employee Full Name"
                strSQL = "  Select [Last Name]+', '+[Middle Name]+', '+[First Name] As [Full Name]
                            From Employee
                         "
                dt = funExecuteQuery(strSQL)
                dgvSearchfield.DataSource = dt
        End Select
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        Select Case frmGeneralRevision.toList
            Case "Employee Full Name"
                strSQL = "  Select [Last Name]+', '+[Middle Name]+', '+[First Name] As [Full Name]
                            From Employee
                            Where [Last Name] + ', ' + [Middle Name] + ', ' + [First Name] LIKE '%' + '" & txtSearch.Text & "' + '%'
                         "
                dt = funExecuteQuery(strSQL)
                dgvSearchfield.DataSource = dt
        End Select
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Select Case frmGeneralRevision.comboBox
            Case "cbxAssessorMunicipality"
                frmGeneralRevision.cbxAssessorMunicipality.Text = dgvSearchfield.SelectedRows(0).Cells("Full Name").Value.ToString()
                Me.Close()
            Case "cbxAssistantAssessorMunicipality"
                frmGeneralRevision.cbxAssistantAssessorMunicipality.Text = dgvSearchfield.SelectedRows(0).Cells("Full Name").Value.ToString()
                Me.Close()
            Case "cbxAssessorProvincial"
                frmGeneralRevision.cbxAssessorProvincial.Text = dgvSearchfield.SelectedRows(0).Cells("Full Name").Value.ToString()
                Me.Close()
            Case "cbxAssistantAssessorProvincial"
                frmGeneralRevision.cbxAssistantAssessorProvincial.Text = dgvSearchfield.SelectedRows(0).Cells("Full Name").Value.ToString()
                Me.Close()
        End Select
    End Sub
End Class