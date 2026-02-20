Imports System.Windows.Documents

Public Class frmBeginningBalance
    Friend BoolAdd As Boolean
    Dim lngAccessID As Long = 62
    Private Sub frmBeginningBalance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon



        AddHandler dgvSearchField.CellFormatting, AddressOf dgvSearchField_CellFormatting


        BeginningBalance.LoadFiscalYear()
        BeginningBalance.LoadSearchList()
        btnEdit.Enabled = False
        btnDelete.Enabled = False


        With dgvSearchField

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

        End With

        dgvSearchField.ClearSelection()
        dgvSearchField.ForeColor = Color.Black
    End Sub

    Private Sub dgvSearchField_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvSearchField.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgvSearchField.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Beginning Balance"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            BoolAdd = True
            dialogBeginningBalance.ShowDialog()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub

    Private Sub btnFiscalYear_Click(sender As Object, e As EventArgs) Handles btnFiscalYear.Click

        DialogFiscalYear.ShowDialog()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            BoolAdd = False
            BeginningBalance.LoadBalanceDate()
            dialogBeginningBalance.ShowDialog()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub

    Private Sub dgvSearchField_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSearchField.CellClick
        btnEdit.Enabled = True
        btnDelete.Enabled = True
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then
            Dim ConfirmDelete As DialogResult = MessageBox.Show("Are you sure you want to delete " & dgvSearchField.SelectedRows(0).Cells("Account").Value & " Balance?", "System Message!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If ConfirmDelete = DialogResult.Yes Then
                BeginningBalance.DeleteBeginningBalance()
                If dgvSearchField.RowCount = 0 Then
                    btnEdit.Enabled = False
                    btnDelete.Enabled = False
                End If
            Else
                Return
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If



    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnTransfer_Click(sender As Object, e As EventArgs) Handles btnTransfer.Click
        If funAccess(lngAccessID, "[Add]") Then
            BoolAdd = True
            dialogBeginningBalanceTransfer.ShowDialog()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
End Class