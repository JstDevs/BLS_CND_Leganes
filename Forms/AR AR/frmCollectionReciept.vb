Imports System.Windows.Documents

Public Class Collection_Reciept
    Private Sub Collection_Reciept_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Auto-generate receipt number
        txtReceiptNumber.Text = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper()
        dtpTransactionDate.Value = DateTime.Now
        dgItemList.ForeColor = Color.Black
        dgvAttachment.ForeColor = Color.Black
        dgvSearchFields.ForeColor = Color.Black
    End Sub

    Private Sub btnGenerateReceipt_Click(sender As Object, e As EventArgs) Handles btnGenerateReceipt.Click
        ' Generate the receipt content
        Dim receiptContent As String = GenerateReceipt()
        rtbReceipt.Text = receiptContent
    End Sub

    Private Function GenerateReceipt() As String
        Dim receipt As New Text.StringBuilder()

        receipt.AppendLine("************ COLLECTION RECEIPT ************")
        receipt.AppendLine($"Receipt Number: {txtReceiptNumber.Text}")
        receipt.AppendLine($"Date: {dtpTransactionDate.Value.ToShortDateString()}")
        receipt.AppendLine()
        receipt.AppendLine("Payer Details:")
        receipt.AppendLine($"Name: {txtPayerName.Text}")
        receipt.AppendLine($"Address: {txtPayerAddress.Text}")
        receipt.AppendLine()
        receipt.AppendLine("Payee Details:")
        receipt.AppendLine($"Name: {txtPayeeName.Text}")
        receipt.AppendLine($"Address: {txtPayeeAddress.Text}")
        receipt.AppendLine("Signature: ____________________________")
        receipt.AppendLine()
        receipt.AppendLine("Payment Details:")
        receipt.AppendLine($"Amount Paid: {txtAmountPaid.Text}")
        receipt.AppendLine($"Payment Method: {txtPaymentMethod.Text}")
        receipt.AppendLine()
        receipt.AppendLine("Description of Payment:")
        receipt.AppendLine(txtDescription.Text)
        receipt.AppendLine()
        receipt.AppendLine("********************************************")

        Return receipt.ToString()
    End Function


End Class