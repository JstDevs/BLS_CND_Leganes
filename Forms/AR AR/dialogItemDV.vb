Imports System.Data.SqlClient
Imports System.Text
Imports System.Windows.Documents
Imports Org.BouncyCastle.Ocsp

Public Class dialogItemDV
    Dim strSQL, strSQLTotal, strSQLAttachment, varLinkID, strSQLItem As String
    Dim dt As DataTable
    Dim strTable As String = "[Transaction Table]"
    Dim varName, varDepartmentID, varTotalAmount, parentName As String
    Dim eachtotaltaxincluded, subtotaltaxincluded, subtotaltaxexcluded As Decimal
    Dim withheld, ewt, retention, vat, ewtrate, retentionrate, subtotal, credit, debit, amountdue, vatex As Decimal
    Dim blanco As Decimal = 0.00
    Dim discount As Decimal = 0
    Dim accountcodenumber, varNormalBalance As String
    Public varGrandTotal, varChargeTotal As String

    Private Sub checkBoxVatable_CheckedChanged(sender As Object, e As EventArgs) Handles checkBoxVatable.CheckedChanged

        If checkBoxVatable.Checked Then
            txtVatableAmount.Text = Math.Round(subtotalBeforeDiscount / 1.12, 2)
            txtVatableAmount.Visible = True
            Label5.Visible = True
            checkBoxVatExempt.Visible = True
        Else
            txtVatableAmount.Text = subtotalBeforeDiscount
            txtVatableAmount.Visible = False
            Label5.Visible = False
            checkBoxVatExempt.Checked = False
            checkBoxVatExempt.Visible = False

        End If
    End Sub

    Private Sub txtVatExemptAmount_TextChanged(sender As Object, e As EventArgs) Handles txtVatExemptAmount.TextChanged
        Dim vatExemptValue As Decimal = If(Decimal.TryParse(txtVatExemptAmount.Text, vatExemptValue), vatExemptValue, 0)

        txtVatableAmount.Text = Math.Round(subtotalBeforeDiscount - vatExemptValue, 2)
    End Sub

    Private Sub checkBoxVatExempt_CheckedChanged(sender As Object, e As EventArgs) Handles checkBoxVatExempt.CheckedChanged
        If checkBoxVatExempt.Checked Then
            Label6.Visible = True
            txtVatExemptAmount.Visible = True
            txtVatableAmount.Enabled = False
            txtVatExemptAmount.Text = "0"

        Else
            Label6.Visible = False
            txtVatExemptAmount.Visible = False
            txtVatableAmount.Enabled = True
            txtVatExemptAmount.Text = "0"
            txtVatableAmount.Text = Math.Round(subtotalBeforeDiscount / 1.12, 2)
        End If
    End Sub

    Dim varVatable As Boolean
    Dim itemPriceWithoutVAT As Decimal
    Dim dtbs As DataTable
    Dim subtotalBeforeDiscount As Decimal

    Private parentForm As frmDisbursementVoucher
    Public fundID, fundName, respCent As String

    ' Method to set the parent form
    Public Sub SetParentForm(parent As frmDisbursementVoucher)
        parentForm = parent
        parentName = "Disbursement"
    End Sub


    Private Sub dialogItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtVatableAmount.Visible = False
        Label5.Visible = False
        Me.Icon = frmDigitization.Icon

        Dim resourcesManager = ResourceManager.GetInstance()

        If pnlItems IsNot Nothing Then
            pnlItems.BackgroundImage = resourcesManager.activeBackground
            pnlItems.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If frmDisbursementVoucher.boolAdd Then
            chechBox.Enabled = False

        Else
            chechBox.Enabled = True
        End If

        txtItemPrice.Text = 0
        txtParticulars.Text = ""

        subComboBoxLoadforTwoColumnNormalBalance("ID", "Name", "Chart of Accounts", chechBox)

        subComboBoxLoadforItem("ID", "Name", "Item Unit", cbxUnitList, txtUnitID)
        subComboBoxLoadforItemwithtax("ID", "Name", "Item", cbxItemlist, txtItemID)
        subComboBoxLoadforTwoColumn("ID", "Code", "Rate", "Tax Code", cbxTaxCode, txtTaxRate, txtTaxCodeID)

        'If frmDisbursementVoucher.txtObligationNumber.Text = "Standalone" Then
        '    cbxRetentionRate.Enabled = True
        'Else
        '    cbxRetentionRate.Enabled = False
        'End If

        cbxRetentionRate.Enabled = True

        txtRemarks.Text = frmDisbursementVoucher.tiRemarks
        txtFPP.Text = frmDisbursementVoucher.tiFPP
        txtParticulars.Text = frmDisbursementVoucher.tiParticulars
        cbxItemlist.Text = frmDisbursementVoucher.tiRemarks
        chechBox.Text = frmDisbursementVoucher.tiAccountName
        txtQty.Text = frmDisbursementVoucher.tiQuantity
        txtItemPrice.Text = frmDisbursementVoucher.tiPrice
        cbxTaxCode.Text = frmDisbursementVoucher.tiTaxName
        txtTaxRate.Text = frmDisbursementVoucher.tiTaxRate
        cbxEwtRate.Text = frmDisbursementVoucher.tiEwtRate
        cbxRetentionRate.Text = frmDisbursementVoucher.tiRetentionRate
        txtDiscounts.Text = frmDisbursementVoucher.tiDiscountRate
        cbxUnitList.Text = frmDisbursementVoucher.tiUnit
        txtSubtotal.Text = frmDisbursementVoucher.tiSubTotal
        checkBoxVatable.Checked = frmDisbursementVoucher.tiVatable
        checkBoxVatExempt.Checked = frmDisbursementVoucher.tiVatExempt
        cbxNormalBalance.Text = frmDisbursementVoucher.tiNormalBalance
        txtVatExemptAmount.Text = frmDisbursementVoucher.tiVatExemptValue
        txtVatableAmount.Text = frmDisbursementVoucher.tiVatablePrice




    End Sub


    Private Sub subComboBoxLoadforItemwithtax(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)

        txtParticulars.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtParticulars.AutoCompleteSource = AutoCompleteSource.CustomSource
        Dim autoCompleteItems As New AutoCompleteStringCollection()

        Dim columnMapping As New Dictionary(Of String, String)()
        Dim columnMappingTwo As New Dictionary(Of String, String)
        Dim ChargeMapping As New Dictionary(Of String, String)()
        Dim ewtMapping As New Dictionary(Of String, String)()
        Dim accountCodes As New Dictionary(Of String, String)()
        Dim normalBalance As New Dictionary(Of String, String)()
        Dim checked As New Dictionary(Of String, Boolean)()
        Dim idparam As String = ""

        Try
            strSQL = "SELECT a.[" & strDatabaseID & "], a.[" & strDatabaseColumn & "], a.[TAX Code ID], b.Code As 'Tax Code', a.[Charge Account ID], c.Name As 'Charge Account', c.[Normal Balance], a.EWT, c.[Account Code], a.Vatable " &
            "FROM [" & strDatabaseTable & "] As a " &
            "INNER JOIN [Tax Code] As b On a.[TAX Code ID] = b.ID " &
            "INNER JOIN [Chart of Accounts] As c On a.[Charge Account ID] = c.ID " &
            "WHERE a.Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim idValue As String = dt.Rows(i)(strDatabaseID).ToString()
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnValueTwo As String = dt.Rows(i)("Tax Code").ToString()
                    Dim ChargeAccount As String = dt.Rows(i)("Charge Account").ToString()
                    Dim ewt As String = dt.Rows(i)("EWT").ToString()
                    Dim account As String = dt.Rows(i)("Account Code").ToString()
                    Dim normal As String = dt.Rows(i)("Normal Balance").ToString()
                    Dim checkedVal As Boolean = dt.Rows(i)("Vatable")

                    If Not cbxParam.Items.Contains(columnValue) Then
                        cbxParam.Items.Add(columnValue)
                    End If

                    autoCompleteItems.Add(columnValue)

                    columnMapping(columnValue) = idValue
                    columnMappingTwo(columnValue) = columnValueTwo
                    ChargeMapping(columnValue) = ChargeAccount
                    ewtMapping(columnValue) = ewt
                    accountCodes(columnValue) = account
                    normalBalance(columnValue) = normal
                    checked(columnValue) = checkedVal
                Next

                txtParticulars.AutoCompleteCustomSource = autoCompleteItems

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                    txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())
                    cbxTaxCode.Text = columnMappingTwo(cbxParam.SelectedItem.ToString())
                    chechBox.Text = ChargeMapping(cbxParam.SelectedItem.ToString())
                    ewtrate = ewtMapping(cbxParam.SelectedItem.ToString())
                    cbxEwtRate.Text = ewtrate
                    accountcodenumber = accountCodes(cbxParam.SelectedItem.ToString())
                    varNormalBalance = normalBalance(cbxParam.SelectedItem.ToString())
                    varVatable = checked(cbxParam.SelectedItem.ToString())

                End If
            End If


            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          'Dim cbx As ComboBox = DirectCast(sender, ComboBox)
                                                          Dim selectedValue As String = cbxParam.SelectedItem.ToString()

                                                          If columnMapping.ContainsKey(selectedValue) Then
                                                              txtDisplay.Text = columnMapping(selectedValue)
                                                          Else
                                                              txtDisplay.Text = ""
                                                          End If
                                                          If columnMappingTwo.ContainsKey(selectedValue) Then
                                                              cbxTaxCode.Text = columnMappingTwo(selectedValue)
                                                          End If
                                                          If ChargeMapping.ContainsKey(selectedValue) Then
                                                              chechBox.Text = ChargeMapping(selectedValue)
                                                          End If
                                                          If ewtMapping.ContainsKey(selectedValue) Then
                                                              ewtrate = ewtMapping(selectedValue)
                                                          End If
                                                          If accountCodes.ContainsKey(selectedValue) Then
                                                              accountcodenumber = accountCodes(selectedValue)
                                                          End If
                                                          If normalBalance.ContainsKey(selectedValue) Then
                                                              varNormalBalance = normalBalance(selectedValue)
                                                          End If
                                                          If checked.ContainsKey(selectedValue) Then
                                                              varVatable = checked(selectedValue)

                                                              ' Set the checkbox state based on varVatable
                                                              If varVatable Then
                                                                  checkBoxVatable.Checked = True
                                                              Else
                                                                  checkBoxVatable.Checked = False
                                                              End If
                                                          End If
                                                          txtItemPrice.Text = 0
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub subComboBoxLoadforTwoColumnNormalBalance(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox)
        Try
            Dim strSQL As String = "SELECT a.[Name] AS 'Chart', a.Description " &
                               "FROM [" & strDatabaseTable & "] AS a " &
                               "WHERE a.Active = 1"

            Dim dt As DataTable = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            ' Dictionaries to hold chart and description mappings
            Dim columnMapping As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For Each row As DataRow In dt.Rows
                    Dim chartName As String = row("Chart").ToString()
                    Dim description As String = row("Description").ToString()

                    ' Add chart name to ComboBox and store description in the dictionary
                    cbxParam.Items.Add(chartName)
                    columnMapping(chartName) = description
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
            End If

            ' Tooltip to display description on item selection
            Dim toolTip As New ToolTip()
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedItem As String = cbxParam.SelectedItem.ToString()
                                                          If columnMapping.ContainsKey(selectedItem) Then
                                                              toolTip.SetToolTip(cbxParam, columnMapping(selectedItem))
                                                          End If
                                                      End Sub

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQty.KeyPress, txtItemPrice.KeyPress, txtVatableAmount.KeyPress, txtVatExemptAmount.KeyPress
        If Char.IsControl(e.KeyChar) Then
            Exit Sub
        End If

        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
            Exit Sub
        End If

        Dim textBox As TextBox = CType(sender, TextBox)

        If e.KeyChar = "."c AndAlso textBox.Text.Contains(".") Then
            e.Handled = True
            Exit Sub
        End If

        If textBox.Text.Contains(".") Then
            Dim parts() As String = textBox.Text.Split("."c)
            If parts.Length > 1 AndAlso parts(1).Length >= 3 AndAlso textBox.SelectionStart > textBox.Text.IndexOf("."c) Then
                e.Handled = True
            End If
        End If
    End Sub
    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDiscounts.KeyPress
        Dim textBox As TextBox = CType(sender, TextBox)

        ' Allow control characters (e.g., backspace)
        If Char.IsControl(e.KeyChar) Then
            Exit Sub
        End If

        ' Allow only digits and a single decimal point
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
            Exit Sub
        End If

        ' Allow only one decimal point
        If e.KeyChar = "."c AndAlso textBox.Text.Contains(".") Then
            e.Handled = True
            Exit Sub
        End If

        ' Allow up to two decimal places
        If textBox.Text.Contains(".") Then
            Dim parts() As String = textBox.Text.Split("."c)
            If parts.Length > 1 AndAlso parts(1).Length >= 2 AndAlso textBox.SelectionStart > textBox.Text.IndexOf("."c) Then
                e.Handled = True
                Exit Sub
            End If
        End If

        ' Temporarily accept the input to validate the range
        Dim newText As String
        If textBox.SelectionLength > 0 Then
            newText = textBox.Text.Substring(0, textBox.SelectionStart) & e.KeyChar & textBox.Text.Substring(textBox.SelectionStart + textBox.SelectionLength)
        Else
            newText = textBox.Text.Insert(textBox.SelectionStart, e.KeyChar.ToString())
        End If

        ' Check if the new text is within the range 0 to less than 100
        Dim value As Decimal
        If Decimal.TryParse(newText, value) Then
            If value < 0 OrElse value >= 100 Then
                e.Handled = True
                Exit Sub
            End If
        End If
    End Sub





    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged, txtItemPrice.TextChanged, txtTaxRate.TextChanged, txtDiscounts.TextChanged, cbxEwtRate.TextChanged, cbxRetentionRate.TextChanged, txtVatableAmount.TextChanged
        Try
            ' Parse the input values
            Dim itemPrice As Decimal = If(Decimal.TryParse(txtItemPrice.Text, itemPrice), itemPrice, 0)
            Dim quantity As Decimal = If(Decimal.TryParse(txtQty.Text, quantity), quantity, 0)
            Dim vatRate As Decimal = 12 ' VAT rate is 12%
            Dim taxRate As Decimal = If(Decimal.TryParse(txtTaxRate.Text, taxRate), taxRate, 0)
            Dim discountRate As Decimal = If(Decimal.TryParse(txtDiscounts.Text, discountRate), discountRate, 0) / 100
            Dim itemPriceWithVAT As Decimal
            Dim itemPriceWithoutVAT As Decimal
            Dim vatExempt As Decimal

            If cbxEwtRate.Text <> "" Then
                ewtrate = Convert.ToDecimal(cbxEwtRate.Text)
            End If

            If cbxRetentionRate.Text <> "" Then
                retentionrate = Convert.ToDecimal(cbxRetentionRate.Text)
            End If


            txtEWTVatExempt.Text = "0"

            If checkBoxVatable.Checked Then
                itemPriceWithVAT = itemPrice
                ' Calculate the total price with VAT
                subtotalBeforeDiscount = itemPriceWithVAT * quantity

                If checkBoxVatExempt.Checked Then
                    vatExempt = Math.Round((txtVatExemptAmount.Text / 1.12) * 0.01, 2)
                    txtEWTVatExempt.Text = vatExempt
                Else
                    vatExempt = 0
                    txtEWTVatExempt.Text = "0"
                End If

                ' Calculate the discount amount
                discount = Math.Round(subtotalBeforeDiscount * discountRate, 2)

                ' Apply the discount
                subtotaltaxincluded = Math.Round(subtotalBeforeDiscount - discount, 2)

                ' Calculate the VAT
                vat = Math.Round(subtotaltaxincluded * vatRate / (100 + vatRate), 2)

                ' Calculate the price without VAT
                subtotaltaxexcluded = If(Decimal.TryParse(txtVatableAmount.Text, itemPrice), itemPrice, 0)

                ' Calculate the withholding tax
                withheld = Math.Round(((subtotaltaxexcluded) * taxRate / 100) * (-1), 2)

                ' Calculate the expanded withholding tax (EWT)
                ewt = Math.Round(((subtotaltaxexcluded) * ewtrate / 100) * (-1), 2)
                retention = Math.Round((subtotaltaxexcluded * retentionrate / 100) * (-1), 2)

                ' Calculate the summation of withheld and ewt
                Dim totaldeduction As Decimal = Math.Round(withheld + ewt + retention, 2)

                ' Calculate the subtotal including the total deduction
                subtotal = Math.Round(subtotaltaxincluded + totaldeduction - vatExempt, 2)

                ' Display the results in the corresponding text boxes or labels
                txtSubtotal.Text = subtotal.ToString("N2")
                txtTotalDeduction.Text = withheld.ToString("N2")
                txtEwtDisplay.Text = ewt.ToString("N2")
                txtRetention.Text = retention.ToString("N2")
            Else

                itemPriceWithoutVAT = itemPrice
                subtotalBeforeDiscount = itemPriceWithoutVAT * quantity

                ' Calculate the discount amount
                discount = Math.Round(subtotalBeforeDiscount * discountRate, 2)
                vat = Math.Round(subtotalBeforeDiscount * 0.12, 2)


                ' Apply the discount
                subtotaltaxincluded = Math.Round(subtotalBeforeDiscount + vat, 2)


                ' Calculate the price without VAT
                subtotaltaxexcluded = subtotalBeforeDiscount
                txtVatableAmount.Text = subtotaltaxexcluded

                ' Calculate the withholding tax
                withheld = Math.Round((subtotaltaxexcluded * taxRate / 100) * (-1), 2)

                ' Calculate the expanded withholding tax (EWT)
                ewt = Math.Round((subtotaltaxexcluded * ewtrate / 100) * (-1), 2)
                retention = Math.Round((subtotaltaxexcluded * retentionrate / 100) * (-1), 2)

                ' Calculate the summation of withheld and ewt
                Dim totaldeduction As Decimal = Math.Round(withheld + ewt + retention, 2)

                ' Calculate the subtotal including the total deduction
                subtotal = Math.Round(subtotaltaxexcluded + totaldeduction, 2)

                ' Display the results in the corresponding text boxes or labels
                txtSubtotal.Text = subtotal.ToString("N2")
                txtTotalDeduction.Text = withheld.ToString("N2")
                txtEwtDisplay.Text = ewt.ToString("N2")
                txtRetention.Text = retention.ToString("N2")
            End If





        Catch ex As Exception
            ' Handle any parsing errors or other exceptions
            MessageBox.Show("Error in calculation: " & ex.Message)
        End Try
    End Sub
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return Convert.ToInt64(dt.Rows(0)("ID"))
        Else
            MessageBox.Show("No matching record found for " & cbxParam.Text, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return -1
        End If
    End Function

    Private Sub txtParticulars_TextChanged(sender As Object, e As EventArgs) Handles txtParticulars.TextChanged
        dt = funExecuteQuery("SELECT * FROM Item WHERE ((Name = N'" & funReplace(txtParticulars.Text) &
                                                      "')) AND (Active = 1)")

        If dt.Rows.Count > 0 Then

            cbxItemlist.Text = txtParticulars.Text

        Else



        End If

    End Sub
    Private Sub btnAddSearchField_Click(sender As Object, e As EventArgs) Handles btnAddSearchField.Click
        Dim dts As DataTable


        Try
            Dim item As String = cbxItemlist.Text
            Dim chargeAccount As String = chechBox.Text
            Dim remarks As String = If(String.IsNullOrEmpty(txtRemarks.Text), " ", txtRemarks.Text)
            Dim fpp As String = If(String.IsNullOrEmpty(txtFPP.Text), " ", txtFPP.Text)
            Dim secondAccountID As String = txtAccountID.Text
            Dim qty As Decimal = txtQty.Text
            Dim unitPrice As Decimal = txtItemPrice.Text
            Dim taxSubtotal As Decimal
            If checkBoxVatable.Checked Then
                taxSubtotal = Math.Round(subtotalBeforeDiscount / 1.12, 2)
            Else
                taxSubtotal = subtotalBeforeDiscount

            End If

            frmDisbursementVoucher.boolChart = True

            Dim unit As String = cbxUnitList.Text

            Dim itemID As String = txtItemID.Text
            Dim unitID As String = txtUnitID.Text

            Dim chargeAccountID As String = txtBudgetID.Text
            Dim taxRate As Decimal = txtTaxRate.Text
            Dim discounts As Decimal = txtDiscounts.Text
            Dim checkboxValue As Boolean = IIf(checkBoxVatable.Checked, True, False)
            Dim checkVatExemptValue As Boolean = IIf(checkBoxVatExempt.Checked, True, False)
            Dim ewt As Decimal
            Dim retention As Decimal

            If checkBoxVatable.Checked Then
                ewt = Math.Round((subtotaltaxexcluded) * ewtrate / 100, 2)
            Else

                ewt = Math.Round(subtotaltaxexcluded * ewtrate / 100, 2)
            End If

            retention = Convert.ToDecimal(subtotaltaxexcluded) * (retentionrate / 100D)
            retention = retention.ToString("N2")

            Dim uniqueID As String = funGenerateUniqueID()

            Dim taxCodeID As Int64 = funGetID("Code", "[Tax Code]", cbxTaxCode)
            Dim chargeAccountIDs As Int64 = funGetID("Name", "[Chart of Accounts]", chechBox)
            Dim totalPreEncumbrance As Decimal = 0


            If taxCodeID = -1 Then
                MessageBox.Show("Invalid Tax Code!")
                Exit Sub
            End If





            Dim transactionLogs As New StringBuilder()
            Dim transactions As SqlTransaction = Nothing


            Try

                If MessageBox.Show("Update Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then


                    If connectionSQL.State = ConnectionState.Closed Then
                        connectionSQL.Open()
                    End If
                    transactions = connectionSQL.BeginTransaction()

                    Dim refID As String = ""
                    Dim dt As DataTable

                    If cbxNormalBalance.Text = "Debit" Then
                        debit = subtotal
                        credit = 0
                    ElseIf cbxNormalBalance.Text = "Credit" Then
                        debit = 0
                        credit = subtotal
                    End If

                    Dim communityHeadUpdate As String
                    Dim communityHeaderParametersUpdate As SqlParameter()

                    If frmDisbursementVoucher.boolAdd Then
                        communityHeadUpdate = "UPDATE [Transaction Items] SET " &
"[Item Unit ID] = @itemUnitID, " &
"[Tax Code ID] = @taxCodeID, " &
"[Tax Name] = @taxName, " &
"[Tax Rate] = @taxRate, " &
"[Sub-Total Vat Ex] = @subTotalVatEx, " &
"[Credit] = @credit, " &
"[Debit] = @debit, " &
"[Vat-Total] = @vatTotal, " &
"[EWT] = @ewt, " &
"[Withheld Amount] = @withheldAmount, " &
"[Sub-Total] = @subTotal, " &
"[EWT Rate] = @ewtRate, " &
"[Retention] = @retention, " &
"[Retention Rate] = @retentionRate, " &
"[Discounts] = @discounts, " &
"[Discount Rate] = @discountRate, " &
"[Amount Due] = @amountDue, " &
"[Price Vat Exclusive] = @priceVatExclusive, " &
"[Discounted] = @discounted, " &
"[Normal Balance] = @normalBalance, " &
"[Vatable] = @vatable, " &
"[Vat Exempt] = @vatExempt, " &
"[Vat Exempt Value] = @vatExemptValue " &
"WHERE [ID] = @ID"
                        communityHeaderParametersUpdate = {
    New SqlParameter("@itemUnitID", unitID),
    New SqlParameter("@taxCodeID", taxCodeID),
    New SqlParameter("@taxName", cbxTaxCode.Text),
    New SqlParameter("@taxRate", taxRate),
    New SqlParameter("@subTotalVatEx", subtotaltaxexcluded),
    New SqlParameter("@credit", credit),
    New SqlParameter("@debit", debit),
    New SqlParameter("@vatTotal", vat),
    New SqlParameter("@ewt", ewt),
            New SqlParameter("@withheldAmount", withheld),
            New SqlParameter("@subTotal", subtotalBeforeDiscount),
            New SqlParameter("@ewtRate", ewtrate),
            New SqlParameter("@retention", retention),
            New SqlParameter("@retentionRate", cbxRetentionRate.Text),
            New SqlParameter("@discounts", discount),
            New SqlParameter("@discountRate", discounts),
            New SqlParameter("@amountDue", subtotal),
            New SqlParameter("@priceVatExclusive", txtVatableAmount.Text),
    New SqlParameter("@discounted", subtotaltaxincluded),
    New SqlParameter("@normalBalance", cbxNormalBalance.Text),
    New SqlParameter("@vatable", checkBoxVatable.Checked),
    New SqlParameter("@vatExempt", checkBoxVatExempt.Checked),
    New SqlParameter("@vatExemptValue", Decimal.Parse(txtVatExemptAmount.Text)),
    New SqlParameter("@ID", frmDisbursementVoucher.trasactionItemID)
    }
                    Else
                        communityHeadUpdate = "UPDATE [Transaction Items] SET " &
"[Charge Account ID] = @chargeAccountID, " &
"[Item Unit ID] = @itemUnitID, " &
"[Tax Code ID] = @taxCodeID, " &
"[Tax Name] = @taxName, " &
"[Tax Rate] = @taxRate, " &
"[Sub-Total Vat Ex] = @subTotalVatEx, " &
"[Credit] = @credit, " &
"[Debit] = @debit, " &
"[Vat-Total] = @vatTotal, " &
"[EWT] = @ewt, " &
"[Withheld Amount] = @withheldAmount, " &
"[Sub-Total] = @subTotal, " &
"[EWT Rate] = @ewtRate, " &
"[Retention] = @retention, " &
"[Retention Rate] = @retentionRate, " &
"[Discounts] = @discounts, " &
"[Discount Rate] = @discountRate, " &
"[Amount Due] = @amountDue, " &
"[Price Vat Exclusive] = @priceVatExclusive, " &
"[Discounted] = @discounted, " &
"[Normal Balance] = @normalBalance, " &
"[Vatable] = @vatable, " &
"[Vat Exempt] = @vatExempt, " &
"[Vat Exempt Value] = @vatExemptValue " &
"WHERE [ID] = @ID"
                        communityHeaderParametersUpdate = {
    New SqlParameter("@chargeAccountID", chargeAccountIDs),
    New SqlParameter("@itemUnitID", unitID),
    New SqlParameter("@taxCodeID", taxCodeID),
    New SqlParameter("@taxName", cbxTaxCode.Text),
    New SqlParameter("@taxRate", taxRate),
    New SqlParameter("@subTotalVatEx", subtotaltaxexcluded),
    New SqlParameter("@credit", credit),
    New SqlParameter("@debit", debit),
    New SqlParameter("@vatTotal", vat),
    New SqlParameter("@ewt", ewt),
            New SqlParameter("@withheldAmount", withheld),
            New SqlParameter("@subTotal", subtotalBeforeDiscount),
            New SqlParameter("@ewtRate", ewtrate),
            New SqlParameter("@retention", retention),
            New SqlParameter("@retentionRate", cbxRetentionRate.Text),
            New SqlParameter("@discounts", discount),
            New SqlParameter("@discountRate", discounts),
            New SqlParameter("@amountDue", subtotal),
            New SqlParameter("@priceVatExclusive", txtVatableAmount.Text),
    New SqlParameter("@discounted", subtotaltaxincluded),
    New SqlParameter("@normalBalance", cbxNormalBalance.Text),
    New SqlParameter("@vatable", checkBoxVatable.Checked),
    New SqlParameter("@vatExempt", checkBoxVatExempt.Checked),
    New SqlParameter("@vatExemptValue", Decimal.Parse(txtVatExemptAmount.Text)),
    New SqlParameter("@ID", frmDisbursementVoucher.trasactionItemID)
    }

                    End If

                    ' Update existing record with Status and Approval Progress




                    Dim originalPreEncumbrance As Decimal
                    Dim newPreEncumbrance As Decimal













                    '                originalPreEncumbrance = totalPreEncumbrance - frmDisbursementVoucher.tiSubTotal
                    '                newPreEncumbrance = originalPreEncumbrance + subtotal





                    '                Dim budgetUpdateCommand As String = "UPDATE Budget SET PreEncumbrance = @preEncumbrance WHERE ID = @ID"
                    '                Dim transactionBudgetParameters As SqlParameter() = {
                    '    New SqlParameter("@ID", frmDisbursementVoucher.tiChargeAccountID),
                    '    New SqlParameter("@preEncumbrance", newPreEncumbrance)
                    '}
                    '                transactionLogs.AppendLine("Executing UPDATE budgetencumbrance " & "Budget")
                    '                For Each param As SqlParameter In transactionBudgetParameters
                    '                    transactionLogs.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    '                Next

                    '                ' Execute the update query for each Charge Account ID
                    '                If Not funExecuteNoneQueryTransaction(budgetUpdateCommand, transactionBudgetParameters, transactions) Then
                    '                    Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                    '                End If







                    transactionLogs.AppendLine("Executing UPDATE " & strTable)
                    For Each param As SqlParameter In communityHeaderParametersUpdate
                        transactionLogs.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(communityHeadUpdate, communityHeaderParametersUpdate, transactions) Then
                        Throw New Exception("Failed to update existing record.")
                    End If

                    transactions.Commit()
                    connectionSQL.Close()
                    funAuditTrailPlus("Obligation Request", "sorted in script", transactionLogs.ToString(), "")

                    MessageBox.Show("Data Updated!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    frmDisbursementVoucher.boolEditedTaxes = True
                    frmDisbursementVoucher.LoadCommunityTaxCertificateData(frmDisbursementVoucher.loadCommunityTaxID)

                    Me.Close()


                End If





            Catch ex As Exception
                ' Rollback the transaction in case of error
                If transactions IsNot Nothing Then
                    transactions.Rollback()
                End If
                MessageBox.Show("An error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                Try
                    If connectionSQL IsNot Nothing AndAlso connectionSQL.State <> ConnectionState.Closed Then
                        connectionSQL.Close()
                    End If
                Catch ex As Exception

                End Try
            End Try

        Catch ex As Exception

        End Try
    End Sub



    Private Function funGetIDNoTransaction(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer

        strSQL = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)
        Return dt.Rows(0)("ID")

    End Function

    Private Function funGetPreEncumbrance(strDatabaseColumn As String, strDatabaseTable As String, strDatabaseID As String) As Integer

        strSQL = "SELECT [PreEncumbrance] FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = " & strDatabaseID & ")"
        dt = funExecuteQuery(strSQL)
        Return dt.Rows(0)("preEncumbrance")

    End Function


    Private Sub subComboBoxLoadforItem(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
        Dim columnMapping As New Dictionary(Of String, String)()
        Dim idparam As String = ""

        Try
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & " FROM [" & strDatabaseTable & "] WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim idValue As String = dt.Rows(i)(strDatabaseID).ToString()
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()


                    If Not cbxParam.Items.Contains(columnValue) Then
                        cbxParam.Items.Add(columnValue)
                    End If


                    columnMapping(columnValue) = idValue
                Next


                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                    txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())

                End If
            End If


            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim cbx As ComboBox = DirectCast(sender, ComboBox)
                                                          Dim selectedValue As String = cbx.SelectedItem.ToString()

                                                          If columnMapping.ContainsKey(selectedValue) Then
                                                              txtDisplay.Text = columnMapping(selectedValue)
                                                          Else

                                                              txtDisplay.Text = ""
                                                          End If
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub subComboBoxLoadforTwoColumn(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox, ByVal IDdisplay As TextBox)
        Try
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & ", " & strDatabaseColumnTwo & " FROM [" & strDatabaseTable & "] WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            Dim columnMapping As New Dictionary(Of String, String)
            Dim columnMappingTwo As New Dictionary(Of String, String)
            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
                    Dim columnThreeValue As String = dt.Rows(i)(strDatabaseID).ToString()
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                    columnMapping(columnValue) = columnTwoValue
                    columnMappingTwo(columnValue) = columnThreeValue
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
                txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())
                IDdisplay.Text = columnMappingTwo(cbxParam.SelectedItem.ToString())
            End If
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedValue As String = cbxParam.SelectedItem.ToString()
                                                          If columnMapping.ContainsKey(selectedValue) Then
                                                              txtDisplay.Text = columnMapping(selectedValue)
                                                          End If
                                                          If columnMappingTwo.ContainsKey(selectedValue) Then
                                                              IDdisplay.Text = columnMappingTwo(selectedValue)
                                                          End If
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class