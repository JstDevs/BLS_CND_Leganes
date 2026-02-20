Imports System.Data.SqlClient
Imports Org.BouncyCastle.Ocsp

Public Class dialogItem
    Dim strSQL, strSQLTotal, strSQLAttachment, varLinkID, strSQLItem As String
    Dim dt As DataTable
    Dim strTable As String = "[Transaction Table]"
    Dim varName, varDepartmentID, varTotalAmount, parentName As String
    Dim eachtotaltaxincluded, subtotaltaxincluded, subtotaltaxexcluded As Decimal
    Dim withheld, ewt, vat, ewtrate, subtotal, credit, debit, amountdue, vatex As Decimal
    Dim blanco As Decimal = 0.00
    Dim discount As Decimal = 0
    Dim accountcodenumber, varNormalBalance As String
    Public varGrandTotal, varChargeTotal As String
    Dim varVatable As Boolean
    Dim itemPriceWithoutVAT As Decimal
    Dim subtotalBeforeDiscount As Decimal


    Private parentForm As frmObligation
    Private parentForm2 As frmFURS
    Private parentForm3 As dialogStandalone

    Public fundID, fundName, respCent As String

    ' Method to set the parent form
    Public Sub SetParentForm(parent As frmObligation)
        parentForm = parent
        parentName = "Obligation"
    End Sub
    Public Sub SetParentForm2(parent As frmFURS)
        parentForm2 = parent
        parentName = "FURS"
    End Sub
    Public Sub SetParentForm3(parent As dialogStandalone)
        parentForm3 = parent
        parentName = "Standalone"
    End Sub

    Private Sub dialogItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Icon = frmDigitization.Icon

        Dim resourcesManager = ResourceManager.GetInstance()

        If pnlItems IsNot Nothing Then
            pnlItems.BackgroundImage = resourcesManager.activeBackground
            pnlItems.BackgroundImageLayout = ImageLayout.Stretch
        End If


        txtItemPrice.Text = 0
        txtParticulars.Text = ""
        cbxNormalBalance.Text = "Debit"
        subComboBoxLoadforTwoColumnNormalBalance("ID", "Name", "Chart of Accounts", cbxChargeAccount)

        subComboBoxLoadforItem("ID", "Name", "Item Unit", cbxUnitList, txtUnitID)
        subComboBoxLoadforItemwithtax("ID", "Name", "Item", cbxItemlist, txtItemID)
        subComboBoxLoadforTwoColumn("ID", "Code", "Rate", "Tax Code", cbxTaxCode, txtTaxRate, txtTaxCodeID)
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
                    'cbxTaxCode.Text = columnMappingTwo(cbxParam.SelectedItem.ToString())
                    cbxChargeAccount.Text = ChargeMapping(cbxParam.SelectedItem.ToString())
                    ewtrate = "0.00"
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
                                                              cbxChargeAccount.Text = ChargeMapping(selectedValue)
                                                          End If
                                                          If ewtMapping.ContainsKey(selectedValue) Then
                                                              ewtrate = ewtMapping(selectedValue)
                                                          End If
                                                          If accountCodes.ContainsKey(selectedValue) Then
                                                              accountcodenumber = accountCodes(selectedValue)
                                                          End If
                                                          If normalBalance.ContainsKey(selectedValue) Then
                                                              varNormalBalance = normalBalance(selectedValue)
                                                              cbxNormalBalance.Text = varNormalBalance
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
            Dim strSQL As String = "SELECT a.[Name] AS 'Chart', a.Description, a.[Account Code] " &
                               "FROM [" & strDatabaseTable & "] AS a " &
                               "WHERE a.Active = 1"

            Dim dt As DataTable = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            ' Dictionaries to hold chart and description mappings
            Dim columnMapping As New Dictionary(Of String, String)
            Dim columnMaps As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For Each row As DataRow In dt.Rows
                    Dim chartName As String = row("Chart").ToString()
                    Dim description As String = row("Description").ToString()
                    Dim accountCode As String = row("Account Code").ToString()

                    ' Add chart name to ComboBox and store description in the dictionary
                    cbxParam.Items.Add(chartName)
                    columnMapping(chartName) = description
                    columnMaps(chartName) = accountCode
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
                                                              accountcodenumber = columnMaps(selectedItem)
                                                          End If
                                                      End Sub

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQty.KeyPress, txtItemPrice.KeyPress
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





    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged, txtItemPrice.TextChanged, txtTaxRate.TextChanged, txtDiscounts.TextChanged, checkBoxVatable.CheckedChanged
        Try
            ' Parse the input values
            Dim itemPrice As Decimal = If(Decimal.TryParse(txtItemPrice.Text, itemPrice), itemPrice, 0)
            Dim quantity As Decimal = If(Decimal.TryParse(txtQty.Text, quantity), quantity, 0)
            Dim vatRate As Decimal = 12 ' VAT rate is 12%
            Dim taxRate As Decimal = If(Decimal.TryParse(txtTaxRate.Text, taxRate), taxRate, 0)
            Dim discountRate As Decimal = If(Decimal.TryParse(txtDiscounts.Text, discountRate), discountRate, 0) / 100
            Dim itemPriceWithVAT As Decimal
            Dim itemPriceWithoutVAT As Decimal


            If checkBoxVatable.Checked Then
                itemPriceWithVAT = itemPrice
                ' Calculate the total price with VAT
                subtotalBeforeDiscount = itemPriceWithVAT * quantity

                ' Calculate the discount amount
                discount = Math.Round(subtotalBeforeDiscount * discountRate, 2)

                ' Apply the discount
                subtotaltaxincluded = Math.Round(subtotalBeforeDiscount - discount, 2)

                ' Calculate the VAT
                vat = Math.Round(subtotaltaxincluded * vatRate / (100 + vatRate), 2)

                ' Calculate the price without VAT
                subtotaltaxexcluded = Math.Round(subtotaltaxincluded - vat, 2)

                ' Calculate the withholding tax
                withheld = Math.Round((subtotaltaxexcluded * taxRate / 100) * (-1), 2)

                ' Calculate the expanded withholding tax (EWT)
                ewt = Math.Round((subtotaltaxexcluded * ewtrate / 100) * (-1), 2)

                ' Calculate the summation of withheld and ewt
                Dim totaldeduction As Decimal = Math.Round(withheld + ewt, 2)

                ' Calculate the subtotal including the total deduction
                subtotal = Math.Round(subtotaltaxincluded + totaldeduction, 2)

                ' Display the results in the corresponding text boxes or labels
                txtSubtotal.Text = subtotalBeforeDiscount.ToString("N2")
                txtTotalDeduction.Text = withheld.ToString("N2")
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

                ' Calculate the withholding tax
                withheld = Math.Round((subtotaltaxexcluded * taxRate / 100) * (-1), 2)

                ' Calculate the expanded withholding tax (EWT)
                ewt = Math.Round((subtotaltaxexcluded * ewtrate / 100) * (-1), 2)

                ' Calculate the summation of withheld and ewt
                Dim totaldeduction As Decimal = Math.Round(withheld + ewt, 2)

                ' Calculate the subtotal including the total deduction
                subtotal = Math.Round(subtotaltaxexcluded + totaldeduction, 2)



                ' Display the results in the corresponding text boxes or labels
                txtSubtotal.Text = subtotal.ToString("N2")
                ' txtSubtotal.Text = subtotalBeforeDiscount.ToString("N2")
                txtTotalDeduction.Text = withheld.ToString("N2")

            End If


            'If checkBoxVatable.Checked Then
            '    itemPriceWithVAT = itemPrice
            '    ' Calculate the total price with VAT
            '    Dim subtotalBeforeDiscount As Decimal = itemPriceWithVAT * quantity

            '    ' Calculate the discount amount
            '    discount = Math.Round(subtotalBeforeDiscount * discountRate, 2)

            '    ' Apply the discount
            '    subtotaltaxincluded = Math.Round(subtotalBeforeDiscount - discount, 2)

            '    ' Calculate the VAT
            '    vat = Math.Round(subtotaltaxincluded * vatRate / (100 + vatRate), 2)

            '    ' Calculate the price without VAT
            '    subtotaltaxexcluded = Math.Round(subtotaltaxincluded - vat, 2)

            '    ' Calculate the withholding tax
            '    withheld = Math.Round((subtotaltaxexcluded * taxRate / 100) * (-1), 2)

            '    ' Calculate the expanded withholding tax (EWT)
            '    ewt = Math.Round((subtotaltaxexcluded * ewtrate / 100) * (-1), 2)

            '    ' Calculate the summation of withheld and ewt
            '    Dim totaldeduction As Decimal = Math.Round(withheld + ewt, 2)

            '    ' Calculate the subtotal including the total deduction
            '    subtotal = Math.Round(subtotaltaxincluded + totaldeduction, 2)

            '    ' Display the results in the corresponding text boxes or labels
            '    txtSubtotal.Text = subtotalBeforeDiscount.ToString("N2")
            '    txtTotalDeduction.Text = totaldeduction.ToString("N2")
            'Else
            '    itemPriceWithoutVAT = itemPrice
            '    Dim subtotalBeforeDiscount As Decimal = itemPriceWithoutVAT * quantity

            '    ' Calculate the discount amount
            '    discount = Math.Round(subtotalBeforeDiscount * discountRate, 2)
            '    vat = Math.Round(subtotalBeforeDiscount * 0.12, 2)


            '    ' Apply the discount
            '    subtotaltaxincluded = Math.Round(subtotalBeforeDiscount + vat, 2)


            '    ' Calculate the price without VAT
            '    subtotaltaxexcluded = itemPriceWithoutVAT

            '    ' Calculate the withholding tax
            '    withheld = Math.Round((subtotaltaxexcluded * taxRate / 100) * (-1), 2)

            '    ' Calculate the expanded withholding tax (EWT)
            '    ewt = Math.Round((subtotaltaxexcluded * ewtrate / 100) * (-1), 2)

            '    ' Calculate the summation of withheld and ewt
            '    Dim totaldeduction As Decimal = Math.Round(withheld + ewt, 2)

            '    ' Calculate the subtotal including the total deduction
            '    subtotal = Math.Round(subtotaltaxexcluded + totaldeduction, 2)

            '    ' Display the results in the corresponding text boxes or labels
            '    txtSubtotal.Text = subtotalBeforeDiscount.ToString("N2")
            '    txtTotalDeduction.Text = totaldeduction.ToString("N2")

            'End If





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
        Try
            Dim item As String = cbxItemlist.Text
            Dim chargeAccount As String = cbxChargeAccount.Text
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

            Dim unit As String = cbxUnitList.Text

            Dim itemID As String = txtItemID.Text
            Dim unitID As String = txtUnitID.Text

            Dim chargeAccountID As String = txtBudgetID.Text
            Dim taxRate As Decimal
            Dim discounts As Decimal = txtDiscounts.Text
            Dim checkboxValue As Boolean = IIf(checkBoxVatable.Checked, True, False)
            Dim ewt As Decimal

            ewt = Convert.ToDecimal(subtotaltaxexcluded) * (ewtrate / 100D)
            ewt = ewt.ToString("N2")

            Dim uniqueID As String = funGenerateUniqueID()

            Dim taxCodeID As Int64 = funGetID("Code", "[Tax Code]", cbxTaxCode)
            Dim chargeAccountIDs As Int64 = funGetID("Name", "[Chart of Accounts]", cbxChargeAccount)


            If taxCodeID = -1 Then
                MessageBox.Show("Invalid Tax Code!")
                Exit Sub
            End If

            If txtParticulars.Text = "" Then
                MessageBox.Show("Can't save empty particulars")
                Exit Sub
            End If

            dt = funExecuteQuery("SELECT * FROM Item WHERE ((Name = N'" & funReplace(txtParticulars.Text) &
                                                        "')) AND (Active = 1)")

            If dt.Rows.Count > 0 Then

            Else
                Dim transaction As SqlTransaction = Nothing
                connectionSQL.Open()
                transaction = connectionSQL.BeginTransaction()
                Dim uniquekey = funGetServerDateTimetwo(transaction).ToString("MMddfff")
                transaction.Commit()
                connectionSQL.Close()

                Dim particularCode As String = If(txtParticulars.Text.Length > 3, txtParticulars.Text.Substring(0, 3), txtParticulars.Text).ToUpper()
                particularCode = particularCode & uniquekey

                strSQL = "INSERT INTO Item (Code, Name, [Charge Account ID], [TAX Code ID], EWT, Active, [Created By], [Created Date], [Purchase Or Sales], Vatable) " &
         "VALUES (N'" & particularCode & "', N'" & funReplace(txtParticulars.Text) & "', " & chargeAccountIDs & ", 46, 0, 1, '" & strUser & "', GETDATE(), 'Purchase', '" & checkboxValue & "');" &
         "SELECT SCOPE_IDENTITY() AS InsertedID;"

                dt = funExecuteQuery(strSQL)

                If dt.Rows.Count > 0 Then
                    item = txtParticulars.Text
                    itemID = dt.Rows(0)("InsertedID").ToString()
                Else
                    MessageBox.Show("Failed to retrieve inserted ID.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            End If



            'MessageBox.Show(uniqueID)
            'MessageBox.Show(itemID)
            'MessageBox.Show(item)
            'MessageBox.Show(funGetBudgetChargeAccount(chargeAccount))
            'MessageBox.Show(chargeAccount)
            'MessageBox.Show(qty)
            'MessageBox.Show(unitID)
            'MessageBox.Show(unit)
            'MessageBox.Show(unitPrice)
            'MessageBox.Show(txtTaxCodeID.Text)
            'MessageBox.Show(cbxTaxCode.Text)
            'MessageBox.Show(txtTaxRate.Text)
            'MessageBox.Show(subtotaltaxexcluded)
            'MessageBox.Show(subtotaltaxincluded)
            'MessageBox.Show(credit)
            'MessageBox.Show(debit)
            'MessageBox.Show(vat)
            'MessageBox.Show(ewt)
            'MessageBox.Show(withheld)
            'MessageBox.Show(txtSubtotal.Text)
            'MessageBox.Show(ewtrate)
            'MessageBox.Show(discount)
            'MessageBox.Show(discounts)
            'MessageBox.Show(subtotal)
            'MessageBox.Show(taxSubtotal)
            'MessageBox.Show(remarks)
            'MessageBox.Show(fpp)
            'MessageBox.Show(accountcodenumber)
            'MessageBox.Show(varNormalBalance)
            'MessageBox.Show(checkboxValue)

            If parentName = "Obligation" Then
                If cbxNormalBalance.Text = "Debit" Then
                    debit = subtotal
                    credit = 0
                    frmObligation.dtItemList.Rows.Add(uniqueID, itemID, item, funGetBudgetChargeAccount(chargeAccount), chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal.Text, ewtrate, discount, discounts, subtotal, taxSubtotal, remarks, fpp, chargeAccount, accountcodenumber, cbxNormalBalance.Text, checkboxValue)
                ElseIf cbxNormalBalance.Text = "Credit" Then
                    debit = 0
                    credit = subtotal
                    frmObligation.dtItemList.Rows.Add(uniqueID, itemID, item, funGetBudgetChargeAccount(chargeAccount), chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal.Text, ewtrate, discount, discounts, subtotal, taxSubtotal, remarks, fpp, chargeAccount, accountcodenumber, cbxNormalBalance.Text, checkboxValue)
                End If

                frmObligation.dgvSearchFields.DataSource = frmObligation.dtItemList
            ElseIf parentName = "FURS" Then
                If varNormalBalance = "Debit" Then
                    debit = subtotal
                    credit = 0
                    frmFURS.dtItemList.Rows.Add(uniqueID, itemID, item, funGetBudgetChargeAccount(chargeAccount), chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal.Text, ewtrate, discount, discounts, subtotal, taxSubtotal, remarks, fpp, accountcodenumber, varNormalBalance, checkboxValue)
                ElseIf varNormalBalance = "Credit" Then
                    debit = 0
                    credit = subtotal
                    frmFURS.dtItemList.Rows.Add(uniqueID, itemID, item, funGetBudgetChargeAccount(chargeAccount), chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal.Text, ewtrate, discount, discounts, subtotal, taxSubtotal, remarks, fpp, accountcodenumber, varNormalBalance, checkboxValue)
                End If

                frmFURS.dgvSearchFields.DataSource = frmFURS.dtItemList
            ElseIf parentName = "Standalone" Then
                If varNormalBalance = "Debit" Then
                    debit = subtotal
                    credit = 0
                    dialogStandalone.dtItemList.Rows.Add(uniqueID, itemID, item, funGetBudgetChargeAccount(chargeAccount), chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal.Text, ewtrate, discount, discounts, subtotal, taxSubtotal, remarks, fpp, accountcodenumber, varNormalBalance, checkboxValue)
                    dialogStandalone.dtDVItemList.Rows.Add(0, uniqueID, itemID, item, funGetBudgetChargeAccount(chargeAccount), chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal.Text, ewtrate, discount, discounts, subtotal, taxSubtotal, remarks, fpp, accountcodenumber, varNormalBalance, fundID, fundName, respCent)
                    dialogStandalone.dtDVTaxList.Rows.Add(cbxTaxCode.Text, txtTaxRate.Text, ewtrate, ewt, withheld)
                ElseIf varNormalBalance = "Credit" Then
                    debit = 0
                    credit = subtotal
                    dialogStandalone.dtItemList.Rows.Add(uniqueID, itemID, item, funGetBudgetChargeAccount(chargeAccount), chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal.Text, ewtrate, discount, discounts, subtotal, taxSubtotal, remarks, fpp, accountcodenumber, varNormalBalance, checkboxValue)
                    dialogStandalone.dtDVItemList.Rows.Add(0, uniqueID, itemID, item, funGetBudgetChargeAccount(chargeAccount), chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID.Text, cbxTaxCode.Text, txtTaxRate.Text, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal.Text, ewtrate, discount, discounts, subtotal, taxSubtotal, remarks, fpp, accountcodenumber, varNormalBalance, fundID, fundName, respCent)
                    dialogStandalone.dtDVTaxList.Rows.Add(cbxTaxCode.Text, txtTaxRate.Text, ewtrate, ewt, withheld)
                End If

                dialogStandalone.dgvSearchFields.DataSource = dialogStandalone.dtItemList
            Else
                MessageBox.Show("Error Handling: Code ex#37-a")
            End If


        Catch ex As Exception

        End Try
    End Sub
    Private Function funGetIDNoTransaction(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer

        strSQL = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)
        Return dt.Rows(0)("ID")

    End Function
    Private Function funGetBudgetChargeAccount(coa As String) As String
        Try
            Dim fiscalYearID, fundID, projectID
            ' Access the ComboBoxes using parentForm
            If parentName = "Obligation" Then
                fiscalYearID = funGetIDNoTransaction("Name", "Fiscal Year", parentForm.ComboBox2)
                fundID = funGetIDNoTransaction("Name", "Funds", parentForm.cbxFunds)
                projectID = funGetIDNoTransaction("Title", "Project", parentForm.ComboBox3)
            ElseIf parentName = "FURS" Then
                fiscalYearID = funGetIDNoTransaction("Name", "Fiscal Year", parentForm2.ComboBox2)
                fundID = funGetIDNoTransaction("Name", "Funds", parentForm2.cbxFunds)
                projectID = funGetIDNoTransaction("Title", "Project", parentForm2.ComboBox3)
            ElseIf parentName = "Standalone" Then
                fiscalYearID = funGetIDNoTransaction("Name", "Fiscal Year", parentForm3.ComboBox2)
                fundID = funGetIDNoTransaction("Name", "Funds", parentForm3.cbxFunds)
                projectID = funGetIDNoTransaction("Title", "Project", parentForm3.ComboBox3)
            Else
                MessageBox.Show("Error Handling: Code ex#37-b")
            End If



            Dim strBudget As String = "SELECT ID FROM Budget WHERE Name = @coa AND [Department ID] = @departmentID AND [Fiscal Year ID] = '" & fiscalYearID & "' AND [Fund ID] = '" & fundID & "' AND [Project ID] = '" & projectID & "' AND Active = 1"

            Dim parameters() As SqlParameter



            If parentName = "Obligation" Then
                parameters = {
                New SqlParameter("@coa", coa),
                New SqlParameter("@departmentID", funGetID("Name", "Department", parentForm.cbxResponsibility))
            }
            ElseIf parentName = "FURS" Then
                parameters = {
                New SqlParameter("@coa", coa),
                New SqlParameter("@departmentID", funGetID("Name", "Department", parentForm2.cbxResponsibility))
            }
            ElseIf parentName = "Standalone" Then
                parameters = {
                New SqlParameter("@coa", coa),
                New SqlParameter("@departmentID", funGetID("Name", "Department", parentForm3.cbxResponsibility))
            }
            Else
                MessageBox.Show("Error Handling: Code ex#37-b")
            End If

            Dim dt As DataTable = funExecuteQueryImage(strBudget, parameters)

            If dt.Rows.Count > 0 Then
                Return dt(0)("ID").ToString()
            Else
                If parentName = "Obligation" Then
                    If parentForm.cbxFunds.Text = "Trust Fund" Or parentForm.cbxFunds.Text = "Special Education Fund" Or parentForm.cbxFunds.Text = "20% Development Fund" Then
                        Return 0
                    Else
                        Throw New Exception("Error: Fetching live Budget: Check if Budget Exists or else Contact Service Provider")
                    End If
                ElseIf parentName = "FURS" Then
                    If parentForm2.cbxFunds.Text = "Trust Fund" Or parentForm2.cbxFunds.Text = "Special Education Fund" Or parentForm2.cbxFunds.Text = "20% Development Fund" Then
                        Return 0
                    Else
                        Throw New Exception("Error: Fetching live Budget: Check if Budget Exists or else Contact Service Provider")
                    End If
                ElseIf parentName = "Standalone" Then
                    If parentForm3.cbxFunds.Text = "Trust Fund" Or parentForm3.cbxFunds.Text = "Special Education Fund" Or parentForm3.cbxFunds.Text = "20% Development Fund" Then
                        Return 0
                    Else
                        Throw New Exception("Error: Fetching live Budget: Check if Budget Exists or else Contact Service Provider")
                    End If
                Else
                    MessageBox.Show("Error Handling: Code ex#37-b")
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return String.Empty
        End Try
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
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & ", " & strDatabaseColumnTwo & " FROM [" & strDatabaseTable & "] WHERE Active = 1 AND Code = 'NOT'"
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