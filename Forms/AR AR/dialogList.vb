Public Class dialogList
    Dim strSQL As String
    Dim dt As DataTable
    Dim strTable As String = "Transaction Table"
    Public condition, strForm, strType As String
    Private Sub dialogList_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Icon = frmDigitization.Icon

        Dim resourcesManager = ResourceManager.GetInstance()

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

        arrangeGrid()
        calculateLedger()
    End Sub
    Private Sub calculateLedger()
        Dim creditTotal As Decimal = 0
        Dim debitTotal As Decimal = 0
        For Each row As DataGridViewRow In dgPublicList.Rows
            If Not IsDBNull(row.Cells("Credit").Value) AndAlso row.Cells("Credit").Value IsNot Nothing Then
                ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                creditTotal += Convert.ToDecimal(row.Cells("Credit").Value)
            End If
            If Not IsDBNull(row.Cells("Debit").Value) AndAlso row.Cells("Debit").Value IsNot Nothing Then
                ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                debitTotal += Convert.ToDecimal(row.Cells("Debit").Value)
            End If
        Next
        txtCredit.Text = creditTotal.ToString("N2")
        txtDebit.Text = debitTotal.ToString("N2")

    End Sub


    Private Sub arrangeGrid()
        With dgPublicList
            .Columns("Link ID").Visible = False
            .Columns("Fund ID").Visible = False


        End With
    End Sub
End Class