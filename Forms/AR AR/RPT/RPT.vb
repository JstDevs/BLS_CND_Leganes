Public Class RPT


    Friend Shared Sub Load_Present()
        'RPTOR.txtGRPresent.Text = funGetServerDateTime().ToString("yyyy")
        Load_PresentColumns(RPTOR.dgvPresent)
    End Sub
    Friend Shared Sub Load_Previous()
        ComboBoxHelper.FillComboBox_WithCondition(RPTOR.cbxGRPrevious, "", "General Revision Date(Year)", "[General Revision]", "Where [General Revision Date(Year)] <" & funGetServerDateTime().ToString("yyyy") & " ")
        ComboBoxHelper.FillComboBox(RPTOR.cbxGRPrevious, "General Revision Date(Year)", "General Revision")
        RemoveCurrentYear()
        RemoveCurrentYear()
        Load_Columns(RPTOR.dgvPreviousPayment)
    End Sub

    Friend Shared Function ApplyDiscount(Total)
        Try
            Dim discountText As String = RPTOR.txtDiscountPresent.Text.Substring(0, RPTOR.txtDiscountPresent.Text.Length - 1)
            Dim discountRate As Decimal = If(Decimal.TryParse(discountText, discountRate), discountRate, 0)
            Dim penaltyText As String
            If RPTOR.txtPenaltyRatePresent.Text.Length > 1 Then
                penaltyText = RPTOR.txtPenaltyRatePresent.Text.Substring(0, RPTOR.txtPenaltyRatePresent.Text.Length - 1)
            Else
                penaltyText = 0
            End If
            Dim penaltyRate As Decimal = If(Decimal.TryParse(penaltyText, penaltyRate), penaltyRate, 0)
            Dim Penalty As Decimal = Total * (penaltyRate / 100)
            Total -= Total * (discountRate / 100)
            Total += Penalty
            Return Total
        Catch ex As Exception
            Throw New NotImplementedException()
        End Try
    End Function

    Friend Shared Function ApplyPenalty(Total)
        Try
            Dim penaltyText As String = RPTOR.txtPenaltyRatePresent.Text.Substring(0, RPTOR.txtPenaltyRatePresent.Text.Length - 1)
            Dim penaltyRate As Decimal = If(Decimal.TryParse(penaltyText, penaltyRate), penaltyRate, 0)
            Dim discountText As String
            If RPTOR.txtDiscountPresent.Text.Length > 1 Then
                discountText = RPTOR.txtDiscountPresent.Text.Substring(0, RPTOR.txtDiscountPresent.Text.Length - 1)
            Else
                discountText = 0
            End If
            Dim discountRate As Decimal = If(Decimal.TryParse(discountText, discountRate), discountRate, 0)
            Dim discount As Decimal = Total * (discountRate / 100)
            Total += Total * (penaltyRate / 100)
            Total -= discount
            Return Total
        Catch ex As Exception
            Throw New NotImplementedException()
        End Try
    End Function

    Private Shared Sub RemoveCurrentYear()
        RPTOR.cbxGRPrevious.Items.RemoveAt(RPTOR.cbxGRPrevious.Items.Count - 1)
    End Sub
    Private Shared Sub Load_Columns(DataGridview As DataGridView)
        If DataGridview.Columns IsNot Nothing Then
            DataGridview.Columns.Add("Owner ID", "Owner ID")
            DataGridview.Columns.Add("Owner Address", "Owner Address")
            DataGridview.Columns.Add("Lot Number", "Lot Number")
            DataGridview.Columns.Add("Block Number", "Block Number")
            DataGridview.Columns.Add("T.D.No.", "T.D.No.")
            DataGridview.Columns.Add("land", "land")
            DataGridview.Columns.Add("improvement", "improvement")
            DataGridview.Columns.Add("TotalAssessedValue", "TotalAssessedValue")
            DataGridview.Columns.Add("Tax Due", "Tax Due")
            DataGridview.Columns.Add("Payment", "Payment")
            DataGridview.Columns.Add("Full Payment", "Full Payment")
            DataGridview.Columns.Add("Penalty", "Penalty")
            DataGridview.Columns.Add("Total", "Total") '13
        End If
    End Sub
    Private Shared Sub Load_PresentColumns(DataGridview As DataGridView)
        If DataGridview.Columns IsNot Nothing Then
            DataGridview.Columns.Add("Owner ID", "Owner ID")
            DataGridview.Columns.Add("Owner Address", "Owner Address")
            DataGridview.Columns.Add("Lot Number", "Lot Number")
            DataGridview.Columns.Add("Block Number", "Block Number")
            DataGridview.Columns.Add("T.D.No.", "T.D.No.")
            DataGridview.Columns.Add("land", "land")
            DataGridview.Columns.Add("improvement", "improvement")
            DataGridview.Columns.Add("TotalAssessedValue", "TotalAssessedValue")
            DataGridview.Columns.Add("Tax Due", "Tax Due")
            DataGridview.Columns.Add("Payment", "Payment")
            DataGridview.Columns.Add("Full Payment", "Full Payment")
            DataGridview.Columns.Add("Penalty", "Penalty")
            DataGridview.Columns.Add("Discount", "Discount")
            DataGridview.Columns.Add("Total", "Total") '13
            DataGridview.Columns.Add("Remaining Balance", "Remaining Balance")
        End If
    End Sub

    Friend Shared Function GetTotalValueOfPreviousPaymentList()
        If RPTOR.dgvPreviousPayment.RowCount > 0 Then
            Dim TotalValue As Decimal = 0
            For Each Row In RPTOR.dgvPreviousPayment.Rows
                TotalValue += Row.Cells("Total").Value
            Next
            Return TotalValue
        Else
            Return 0
        End If
    End Function
    Friend Shared Function GetTotalValueOfPresentPaymentList()
        If RPTOR.dgvPresent.RowCount > 0 Then
            Dim TotalValue As Decimal = 0
            For Each Row In RPTOR.dgvPresent.Rows
                TotalValue += Row.Cells("Total").Value
            Next
            Return TotalValue
        Else
            Return 0
        End If
    End Function

End Class
