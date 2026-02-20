Imports System.Data.SqlClient
Imports System.Runtime.CompilerServices.RuntimeHelpers
Imports System.Runtime.InteropServices.ComTypes
Imports System.Security.Principal
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Documents
Imports System.Xml
Imports CrystalDecisions.Shared
Imports MS.Internal
Imports Org.BouncyCastle.Ocsp

Public Class frmCommunityTaxCertificate
    Dim strSQL, strSQLupdate As String
    Dim dt As DataTable
    Dim varInvoiceNumber, varYear, varPlaceIssued, varLinkID, varFirstName, varMiddleName, varLastName, varTIN As String
    Dim varAddress, varSex, varCitizenship, varICRnumber, varPlaceofBirth, varHeight, varWeight, varCivilStatus, varOccupation, varRemarks, varAcceptedby As String
    Dim varBasicTax, varAdditionalTaxable, varAdditionalTaxDue, varInputOne, varInputTwo, varInputThree, varOutputOne, varOutputTwo, varOutputThree, varTotal, varInterest, varAmountPaid, varStatus, varTransactionApprovalVersion As String
    Public customerID, varLink As String
    Dim varDateIssued As Object
    Dim lngDataGridIndex As Long
    Dim boolAdd, boolMake, boolExecuteNoneQuery, boolDataGridViewCellClick, boolCreate As Boolean
    Dim lngAccessID As Long = 31
    Dim strTable As String = "[Transaction Table]"
    Dim varTotalCredit, varTotalDebit As Decimal
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim approvalText, varApprovalLink, doccurrentNumber As String
    Dim dtApproval As DataTable
    Private dtGeneralLedgerDV As New DataTable
    Private dtGeneralLedgerItemsDV As New DataTable
    Private dtContraAccountDV As DataTable

    Public isSelectedFromIndividual As String

    Public Property PrintThe As String
    Private Sub frmCommunityTaxCertificate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting

        SetPanelBackgroundImages()

        Top = 0
        Left = 0

        txtSearch.Text = ""
        subFormLoad()


        dtpDateIssued.Value = DateTime.Now
        dgList.ForeColor = Color.Black


        boolMake = False
    End Sub

    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Total", "Amount Received", "Total Amount", "Allotment", "Allotment Balance", "Charges", "PreEncumbrance", "Encumbrance", "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If gbDescription IsNot Nothing Then
            gbDescription.BackgroundImage = resourcesManager.activeBackground
            gbDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If gbList IsNot Nothing Then
            gbList.BackgroundImage = resourcesManager.activeBackground
            gbList.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub


    Private Sub subFormLoad()
        btnApprove.Visible = False
        btnReject.Visible = False
        btnPrint.Visible = False
        subDataGridViewLoad()
        subArrangeGrid()
        generalLedgerDataGridView()
        generalLedgerItemDataGridView()
        gbDescription.Enabled = False
        gbList.Enabled = True
        'searchPanel.Enabled = True
        boolAdd = True
        boolMake = True
        txtSearch.Focus()

    End Sub

    Private Sub subComboBoxLoadforTotal(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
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
    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub generalLedgerItemDataGridView()

        If dgList.Rows.Count > 0 Then
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerItemsDV = funExecuteQueryImage(strSQL, parameters)

        Else
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerItemsDV = funExecuteQueryImage(strSQL, parameters)

        End If

    End Sub
    Private Sub contraLedgerDataGridView()

        If dgList.Rows.Count > 0 Then
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtContraAccountDV = funExecuteQueryImage(strSQL, parameters)

        Else
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtContraAccountDV = funExecuteQueryImage(strSQL, parameters)

        End If

    End Sub
    Private Sub generalLedgerDataGridView()

        If dgList.Rows.Count > 0 Then
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerDV = funExecuteQueryImage(strSQL, parameters)
            dialogList.dgPublicList.DataSource = dtGeneralLedgerDV
        Else
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerDV = funExecuteQueryImage(strSQL, parameters)
            dialogList.dgPublicList.DataSource = dtGeneralLedgerDV
        End If

    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            Dim currentRowIndex As Integer = dgList.CurrentRow.Index
            Dim selectedRow As DataGridViewRow = dgList.Rows(currentRowIndex)
            varStatus = selectedRow.Cells("Status").Value.ToString()
            varLink = selectedRow.Cells("Link ID").Value.ToString()
            varLinkID = varLink
            Dim id As String = selectedRow.Cells("Customer ID").Value.ToString()
            LoadCommunityTaxCertificateData(id)
            varInvoiceNumber = selectedRow.Cells("Invoice Number").Value.ToString()
            varYear = selectedRow.Cells("Year").Value.ToString()
            varPlaceIssued = selectedRow.Cells("Place Issued").Value.ToString()
            varRemarks = selectedRow.Cells("Remarks").Value.ToString()
            varAcceptedby = selectedRow.Cells("Employee").Value.ToString()
            varAdditionalTaxable = selectedRow.Cells("Additional Taxable").Value.ToString()
            varAdditionalTaxDue = selectedRow.Cells("Additional Tax Due").Value.ToString()
            varBasicTax = selectedRow.Cells("Basic Tax").Value.ToString()
            varInputOne = selectedRow.Cells("Business Earnings").Value.ToString()
            varInputTwo = selectedRow.Cells("Occupation Earnings").Value.ToString()
            varInputThree = selectedRow.Cells("Income Property").Value.ToString()
            varOutputOne = selectedRow.Cells("Business Tax Due").Value.ToString()
            varOutputTwo = selectedRow.Cells("Occupation Tax Due").Value.ToString()
            varOutputThree = selectedRow.Cells("Property Tax Due").Value.ToString()
            varTotal = selectedRow.Cells("Total").Value.ToString()
            varInterest = selectedRow.Cells("Interest").Value.ToString()
            varAmountPaid = selectedRow.Cells("Amount Received").Value.ToString()
            varDateIssued = selectedRow.Cells("Invoice Date").Value.ToString()
            approvalOrder = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString()
            varTransactionApprovalVersion = dgList.Item("Approval Version", dgList.CurrentRow.Index).Value.ToString()
            approvalProgress = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString() + 1
            If varStatus = "Posted" Then
                HideApprovalButtons()
                btnPrint.Visible = True
                btnPrint.Text = "Print"
                btnEdit.Enabled = False
            ElseIf varStatus = "Void" Then
                HideApprovalButtons()
                btnPrint.Visible = True
                btnPrint.Text = "Preview"
                btnEdit.Enabled = False
            Else
                btnPrint.Visible = True
                btnPrint.Text = "Preview"
                Select Case approvalProgress
                    Case 1
                        approvalText = "1 – First"
                    Case 2
                        approvalText = "2 – Second"
                    Case 3
                        approvalText = "3 - Third"
                    Case 4
                        approvalText = "4 - Fourth"
                    Case 5
                        approvalText = "5 - Fifth"
                    Case 6
                        approvalText = "6 - Sixth"
                    Case 7
                        approvalText = "7 - Seventh"
                    Case 8
                        approvalText = "8 - Eighth"
                    Case 9
                        approvalText = "9 - Ninth"
                    Case Else
                        approvalText = "Invalid" ' Optional: Handle unexpected values
                End Select
                subApproval()
            End If

            If varInputThree = "" Then
                varInputThree = 0.00
            End If
            If varOutputThree = "" Then
                varOutputThree = 0.00
            End If

            txtYear.Text = varYear
            txtMunicipality.Text = varPlaceIssued
            txtCCNumber.Text = varInvoiceNumber
            txtInputBasicTax.Text = varBasicTax
            TextBox29.Text = varAdditionalTaxable
            txtAdditional.Text = varAdditionalTaxDue
            txtInputOne.Text = Decimal.Parse(varInputOne).ToString("#,0.00")
            txtInputTwo.Text = Decimal.Parse(varInputTwo).ToString("#,0.00")
            txtInputThree.Text = Decimal.Parse(varInputThree).ToString("#,0.00")
            txtOutputOne.Text = Decimal.Parse(varOutputOne).ToString("#,0.00")
            txtOutputTwo.Text = Decimal.Parse(varOutputTwo).ToString("#,0.00")
            txtOutputThree.Text = Decimal.Parse(varOutputThree).ToString("#,0.00")
            txtTotal.Text = Decimal.Parse(varTotal).ToString("#,0.00")

            txtAmountPaid.Text = Decimal.Parse(varAmountPaid).ToString("#,0.00")
            txtRemarks.Text = varRemarks

            dtpDateIssued.Value = varDateIssued
            ClearDataGridViewRows(dialogList.dgPublicList)
            dtGeneralLedgerDV.Rows.Add(varLinkID, 1, "General Fund", "Community Tax", "Community Tax", "4-01-01-050", 0, varTotal, "Community Tax")
            dtGeneralLedgerDV.Rows.Add(varLinkID, 1, "General Fund", "Cash - Local Treasury", "Cash - Local Treasury", "1-01-01-010", varTotal, 0, "Community Tax")
            txtInterest.Text = varInterest
        End If
    End Sub
    Public Sub ClearDataGridViewRows(dgv As DataGridView)
        ' Check if the DataGridView has a data source
        If dgv.DataSource IsNot Nothing Then
            ' Handle different types of data sources
            If TypeOf dgv.DataSource Is DataTable Then
                ' DataGridView is bound to a DataTable
                Dim dataTable As DataTable = DirectCast(dgv.DataSource, DataTable)
                If dataTable IsNot Nothing Then
                    dataTable.Clear()
                End If
            ElseIf TypeOf dgv.DataSource Is BindingSource Then
                ' DataGridView is bound to a BindingSource
                Dim bindingSource As BindingSource = DirectCast(dgv.DataSource, BindingSource)
                If bindingSource IsNot Nothing Then
                    Dim dataTable As DataTable = DirectCast(bindingSource.DataSource, DataTable)
                    If dataTable IsNot Nothing Then
                        dataTable.Clear()
                    End If
                End If
            ElseIf TypeOf dgv.DataSource Is IList Then
                ' DataGridView is bound to a generic list or other collection
                Dim list As IList = DirectCast(dgv.DataSource, IList)
                If list IsNot Nothing Then
                    list.Clear()
                    dgv.DataSource = Nothing
                    dgv.DataSource = list
                End If
            End If
        Else
            ' DataGridView is not bound to a data source, clear rows directly
            dgv.Rows.Clear()
        End If
    End Sub
    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("AP AR").Visible = False
            .Columns("Place Issued").Visible = False
            .Columns("Requested By").Visible = False
            .Columns("Debit").Visible = False
            .Columns("First Name").Visible = False
            .Columns("Last Name").Visible = False
            .Columns("Middle Name").Visible = False
            .Columns("Customer ID").Visible = False
            .Columns("Customer Name").Width = 150
            .Columns("Total").Width = 70
            .Columns("Place Issued").Width = 100
            .Columns("Invoice Date").Visible = False
            .Columns("TIN").Visible = False
            .Columns("Invoice Number").Visible = False
            .Columns("Amount Received").Width = 100
            .Columns("Remarks").Visible = False
            .Columns("Employee").Width = 150
            .Columns("Year").Width = 70
            .Columns("Status").Width = 100
            .Columns("Credit").Visible = False
            .Columns("Business Earnings").Visible = False
            .Columns("Occupation Earnings").Visible = False
            .Columns("Income Property").Visible = False
            .Columns("Business Tax Due").Visible = False
            .Columns("Occupation Tax Due").Visible = False
            .Columns("Property Tax Due").Visible = False
            .Columns("Interest").Visible = False
            .Columns("Basic Tax").Visible = False
            .Columns("Additional Taxable").Visible = True
            .Columns("Additional Tax Due").Visible = False
            .Columns("Approval Progress").Visible = False
            .Columns("Approval Version").Visible = False

        End With
    End Sub
    Private Sub subDataGridViewLoad()
        Dim parameters() As SqlParameter
        Dim condition As String = "Community Tax"

        strSQL = "SELECT a.ID, a.[Link ID], a.[AP AR], a.[Requested By], a.[Customer ID], Status, a.[Customer Name], " &
             "a.[Place Issued], a.[Invoice Date], a.TIN, a.[Invoice Number], a.Total, a.[Amount Received], a.Remarks, " &
             "a.[Business Earnings], a.[Occupation Earnings], a.[Income Property], a.[Business Tax Due], a.[Occupation Tax Due], " &
             "a.[Property Tax Due], a.Interest, a.[Additional Taxable], a.[Additional Tax Due], a.[Basic Tax], Year, " &
             "f.[First Name] + ' ' + f.[Middle Name] + ' ' + f.[Last Name] As 'Employee', a.Credit, a.Debit, " &
             "d.[First Name], d.[Middle Name], d.[Last Name], a.[Approval Progress], a.[Approval Version], " &
             "CASE " &
             "    WHEN d.Birthdate IS NULL THEN NULL " &
             "    ELSE DATEDIFF(YEAR, d.Birthdate, GETDATE()) - " &
             "         CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, d.Birthdate, GETDATE()), d.Birthdate) > GETDATE() " &
             "         THEN 1 ELSE 0 END " &
             "END AS 'Age' " &
             "FROM [Transaction Table] As a " &
             "INNER JOIN [Employee] AS f ON a.[Requested By] = f.ID " &
             "INNER JOIN [Customer] AS d ON a.[Customer ID] = d.ID " &
             "WHERE a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%'"

        parameters = {
        New SqlParameter("@condition", condition)
    }

        dt = funExecuteQueryImage(strSQL, parameters)
        boolDataGridViewCellClick = False
        dgList.DataSource = dt
        boolDataGridViewCellClick = True

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        isSelectedFromIndividual = "False"
        subFormLoad()
        boolMake = False
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub txtBasicTax_TextChanged(sender As Object, e As EventArgs) Handles txtBasicTax.TextChanged
        'ValidateAndDisplayBasicTax()
        CalculateTotal()
        txtInputBasicTax.Text = txtBasicTax.Text
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        subTriggerButtonPrint(dgList)
    End Sub

    Private Sub txtInputOne_TextChanged(sender As Object, e As EventArgs) Handles txtInputOne.TextChanged
        CalculateOutput(txtInputOne, txtOutputOne)
        CalculateTotal()
    End Sub
    Private Sub txtInputTwo_TextChanged(sender As Object, e As EventArgs) Handles txtInputTwo.TextChanged
        CalculateOutput(txtInputTwo, txtOutputTwo)
        CalculateTotal()
    End Sub


    Private Sub TaxTextBox_TextChanged(sender As Object, e As EventArgs) Handles txtBasicTax.TextChanged, txtInputBasicTax.TextChanged, txtAdditional.TextChanged, txtInputOne.TextChanged, txtOutputOne.TextChanged, txtInputTwo.TextChanged, txtOutputTwo.TextChanged, txtInputThree.TextChanged, txtOutputThree.TextChanged, txtTotal.TextChanged, txtAmountPaid.TextChanged, TextBox29.TextChanged
        If boolMake Then
            Dim txtBox As TextBox = DirectCast(sender, TextBox)

            ' Remove any non-numeric characters
            Dim input As String = txtBox.Text
            input = String.Concat(input.Where(AddressOf Char.IsDigit))

            ' Handle decimal formatting
            If input.Length > 2 Then
                input = input.Insert(input.Length - 2, ".")
            Else
                input = "0." & input.PadLeft(2, "0"c)
            End If

            ' Convert and format
            Dim value As Double
            If Double.TryParse(input, value) Then
                input = value.ToString("#,0.00") ' Add commas for thousands
            End If

            ' Update the textbox
            txtBox.Text = input
            txtBox.SelectionStart = txtBox.Text.Length ' Keep cursor at end
        End If
    End Sub

    Private Sub btnShowList_Click(sender As Object, e As EventArgs) Handles btnShowList.Click
        dialogList.condition = "Employee"
        dialogList.strForm = "DisbursementPayee"
        dialogList.strType = "EmployeeOBR"
        dialogList.BringToFront()
        dialogList.ShowDialog()
    End Sub

    Private Sub txtInputThree_TextChanged(sender As Object, e As EventArgs) Handles txtInputThree.TextChanged
        CalculateOutput(txtInputThree, txtOutputThree)
        CalculateTotal()
    End Sub


    Private Sub txtInputBasicTax_TextChanged(sender As Object, e As EventArgs) Handles txtInputBasicTax.TextChanged
        CalculateTotal()
        txtBasicTax.Text = txtInputBasicTax.Text
    End Sub
    Private Sub txtAdditional_TextChanged(sender As Object, e As EventArgs) Handles txtAdditional.TextChanged
        CalculateTotal()
    End Sub
    Private Sub txtOutputOne_TextChanged(sender As Object, e As EventArgs) Handles txtOutputOne.TextChanged
        CalculateTotal()
    End Sub
    Private Sub txtOutputTwo_TextChanged(sender As Object, e As EventArgs) Handles txtOutputTwo.TextChanged
        CalculateTotal()
    End Sub

    Private Sub txtOutputThree_TextChanged(sender As Object, e As EventArgs) Handles txtOutputThree.TextChanged
        CalculateTotal()
    End Sub


    Private Sub ValidateAndDisplayBasicTax()
        Dim basicTaxValue As Decimal
        If Decimal.TryParse(txtBasicTax.Text, basicTaxValue) AndAlso (basicTaxValue = 1D OrElse basicTaxValue = 5D) Then
            txtInputBasicTax.Text = basicTaxValue.ToString("F2")
        Else
            MessageBox.Show("Please enter either 1.00 or 5.00", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtBasicTax.Text = String.Empty
            txtInputBasicTax.Text = "0.00"
        End If
        CalculateTotal()
    End Sub

    Private Sub Label40_Click(sender As Object, e As EventArgs) 

    End Sub

    Private Sub dtpBirthdate_ValueChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub txtAge_TextChanged(sender As Object, e As EventArgs) Handles txtAge.TextChanged

    End Sub

    Public Function CalculateAge(ByVal birthDate As Date) As Integer
        ' Get the current date
        Dim today As Date = Date.Today

        ' Calculate the approximate age in years
        Dim age As Integer = today.Year - birthDate.Year

        ' Adjust the age if the birthday for the current year has not yet occurred
        ' This is the VB.NET equivalent of the SQL CASE statement logic
        If today < birthDate.AddYears(age) Then
            age -= 1
        End If

        Return age
    End Function

    Private Sub dtpBirthdate_ValueChanged_1(sender As Object, e As EventArgs) Handles dtpBirthdate.ValueChanged
        Dim birthDate As Date = dtpBirthdate.Value

        ' Call the function to calculate the age
        Dim age As Integer = CalculateAge(birthDate)

        ' Display the calculated age in the txtAge textbox
        txtAge.Text = age.ToString()
    End Sub

    Private Sub dtpDateIssued_ValueChanged(sender As Object, e As EventArgs) Handles dtpDateIssued.ValueChanged
        If boolAdd Then
            UpdateIssuedText()
        End If
    End Sub

    Private Sub UpdateIssuedText()
        Dim selectedMonth As Integer = dtpDateIssued.Value.Month


        If selectedMonth >= 3 Then
            txtInterest.Text = selectedMonth * 2
        Else
            txtInterest.Text = 0
        End If
    End Sub



    Private Sub txtInterest_TextChanged(sender As Object, e As EventArgs) Handles txtInterest.TextChanged
        CalculateTotal()
    End Sub
    Private Sub txtInput_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtInputOne.KeyPress, txtInputTwo.KeyPress, txtInputThree.KeyPress, txtBasicTax.KeyPress, txtInterest.KeyPress, txtAmountPaid.KeyPress, txtYear.KeyPress
        OnlyAllowNumbers(sender, e)
    End Sub
    Private Sub OnlyAllowNumbers(sender As Object, e As KeyPressEventArgs)
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
        End If


        Dim textBox As TextBox = DirectCast(sender, TextBox)
        If e.KeyChar = "."c AndAlso textBox.Text.IndexOf("."c) > -1 Then
            e.Handled = True
        End If
    End Sub
    Private Sub CalculateOutput(txtInput As TextBox, txtOutput As TextBox)
        Dim inputValue As Decimal
        If Decimal.TryParse(txtInput.Text, inputValue) Then
            txtOutput.Text = (inputValue \ 1000).ToString("F2")
        Else
            txtOutput.Text = "0.00"
        End If
        CalculateAdditional()
    End Sub
    Private Sub CalculateTotal()
        Dim additionalValue As Decimal = 0D
        Dim basicTaxValue As Decimal = 0D
        Dim interestValue As Decimal = 0D
        Dim inputValueOne As Decimal = 0D
        Dim inputValueTwo As Decimal = 0D
        Dim inputValueThree As Decimal = 0D
        Dim outValueOne As Decimal = 0D
        Dim outValueTwo As Decimal = 0D
        Dim outValueThree As Decimal = 0D
        Dim totalValue As Decimal
        Dim floatingValue As Decimal
        Dim interestTotal As Decimal
        Dim interestPercent

        Decimal.TryParse(txtAdditional.Text, additionalValue)
        Decimal.TryParse(txtInputBasicTax.Text, basicTaxValue)
        Decimal.TryParse(txtInputOne.Text, inputValueOne)
        Decimal.TryParse(txtInputTwo.Text, inputValueTwo)
        Decimal.TryParse(txtInputThree.Text, inputValueThree)
        Decimal.TryParse(txtOutputOne.Text, outValueOne)
        Decimal.TryParse(txtOutputTwo.Text, outValueTwo)
        Decimal.TryParse(txtOutputThree.Text, outValueThree)
        If Not Decimal.TryParse(txtInterest.Text, interestValue) Then
            interestValue = 0D
        End If
        interestPercent = interestValue / 100

        floatingValue = outValueOne + outValueTwo + outValueThree + basicTaxValue + additionalValue

        interestTotal = floatingValue * interestPercent
        txtInterestRate.Text = interestTotal.ToString("F2")

        txtTotal.Text = floatingValue.ToString("F2")
        totalValue = floatingValue + interestTotal
        txtAmountPaid.Text = totalValue.ToString("F2")
    End Sub
    Private Sub txtAmountPaid_TextChanged(sender As Object, e As EventArgs) Handles txtAmountPaid.TextChanged
        ConvertAmountToWords()
        If boolCreate Then
            txtAmountPaid.Text = txtTotal.Text
        End If
    End Sub
    Private Sub ConvertAmountToWords()
        Dim amountPaid As Decimal
        If Decimal.TryParse(txtAmountPaid.Text, amountPaid) Then
            txtWords.Text = NumberToWords(amountPaid)
        Else
            txtWords.Text = String.Empty
        End If
    End Sub

    Private Function NumberToWords(amount As Decimal) As String
        Dim integerPart As Long = Math.Floor(amount)
        Dim decimalPart As Integer = Math.Round((amount - integerPart) * 100)

        Dim words As String = ConvertIntegerToWords(integerPart).ToUpper() & ""

        If decimalPart > 0 Then
            words &= " AND " & decimalPart & "/100"
        End If

        words &= " PESOS ONLY"

        Return words
    End Function

    Private Function ConvertIntegerToWords(number As Long) As String
        Dim words As String = String.Empty

        If number = 0 Then
            Return "ZERO"
        End If

        If number < 0 Then
            Return "MINUS " & ConvertIntegerToWords(Math.Abs(number))
        End If

        Dim unitsMap() As String = {"", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN"}
        Dim tensMap() As String = {"", "", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"}

        If (number \ 1000000000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000000000) & " TRILLION "
            number = number Mod 1000000000000
        End If

        If (number \ 1000000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000000) & " BILLION "
            number = number Mod 1000000000
        End If

        If (number \ 1000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000) & " MILLION "
            number = number Mod 1000000
        End If

        If (number \ 1000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000) & " THOUSAND "
            number = number Mod 1000
        End If

        If (number \ 100) > 0 Then
            words &= ConvertIntegerToWords(number \ 100) & " HUNDRED "
            number = number Mod 100
        End If

        If number > 0 Then
            If words <> String.Empty Then
                words &= ""
            End If

            If number < 20 Then
                words &= unitsMap(number)
            Else
                words &= tensMap(number \ 10)
                If (number Mod 10) > 0 Then
                    words &= "-" & unitsMap(number Mod 10)
                End If
            End If
        End If

        Return words
    End Function
    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles tin1.KeyPress, tin2.KeyPress, tin3.KeyPress, tin4.KeyPress, tin5.KeyPress, tin6.KeyPress, tin7.KeyPress, tin8.KeyPress, tin9.KeyPress, tin10.KeyPress, tin11.KeyPress, tin12.KeyPress, tin13.KeyPress, tin14.KeyPress

        Dim currentTextBox As TextBox = DirectCast(sender, TextBox)
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        ElseIf Char.IsDigit(e.KeyChar) Then
            currentTextBox.Text = e.KeyChar.ToString()
            SendKeys.Send("{Tab}")
            UpdateVarTin()
        ElseIf e.KeyChar = ChrW(Keys.Back) Then

            If currentTextBox.TextLength > 0 Then
                currentTextBox.Text = ""
                SendKeys.Send("+{Tab}")
            End If
            e.Handled = True
            UpdateVarTin()
        ElseIf e.KeyChar = ChrW(Keys.Delete) Then

            If currentTextBox.TextLength > 0 Then
                currentTextBox.Text = ""
            End If
            e.Handled = True
            UpdateVarTin()
        End If
    End Sub
    Public Sub LoadCommunityTaxCertificateData(customerID As Integer)
        strSQL = "SELECT a.ID, a.Code, a.[Name], a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, a.[Phone Number], a.[Mobile Number], a.[Email Address], " &
                       "a.[Civil Status], a.[Place of Birth], a.Gender, a.Height, a.Weight, a.Birthdate, a.Citizenship, a.Occupation, " &
                       "a.[Street Address], g.Name AS 'Barangay', h.Name AS 'Municipality', i.Name AS 'Region', a.[ZIP Code], a.[ICR Number] " &
                       "FROM Customer AS a " &
                       "LEFT JOIN Barangay AS g ON a.[Barangay ID] = g.ID " &
                       "LEFT JOIN Municipality AS h ON a.[Municipality ID] = h.Code " &
                       "LEFT JOIN Region AS i ON a.[Region ID] = i.Code " &
                       "WHERE a.ID = @ID AND (LOWER(a.Type) LIKE LOWER(@Type)) "

        Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", customerID),
        New SqlParameter("@Type", "Individual")
    }

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then
            Dim row As DataRow = dt.Rows(0)
            With Me
                Dim firstName As String = If(IsDBNull(row("First Name")), "", row("First Name").ToString().Trim())
                Dim middleName As String = If(IsDBNull(row("Middle Name")), "", row("Middle Name").ToString().Trim())
                Dim lastName As String = If(IsDBNull(row("Last Name")), "", row("Last Name").ToString().Trim())

                Dim fullName As String = String.Join(" ", {firstName, middleName, lastName}.Where(Function(s) Not String.IsNullOrEmpty(s)))

                .txtLastName.Text = lastName
                .txtFirstName.Text = firstName
                .txtMiddleName.Text = middleName

                If String.IsNullOrEmpty(fullName) Then
                    fullName = If(IsDBNull(row("Name")), "", row("Name").ToString().Trim())
                    .txtFirstName.Text = fullName
                End If

                .cbxCitizenship.Text = row("Citizenship").ToString()
                .txtPlaceofBirth.Text = row("Place of Birth").ToString()
                .txtHeight.Text = row("Height").ToString()
                .txtWeight.Text = row("Weight").ToString()

                If IsDBNull(row("Birthdate")) Then
                    .dtpBirthdate.Checked = False ' Uncheck the date picker (shows empty)
                Else
                    .dtpBirthdate.Checked = True
                    .dtpBirthdate.Value = Convert.ToDateTime(row("Birthdate"))
                End If

                .txtProfession.Text = row("Occupation").ToString()
                .txtICRNo.Text = row("ICR Number").ToString()

                ' Set civil status radio buttons
                Select Case row("Civil Status").ToString()
                    Case "Single"
                        .RBSingle.Checked = True
                    Case "Married"
                        .RBMarried.Checked = True
                    Case "Widow/Widower/Legally Separated"
                        .RBWidow.Checked = True
                    Case "Divorced"
                        .RBDivorced.Checked = True
                End Select

                ' Set gender radio buttons
                Select Case row("Gender").ToString()
                    Case "Male"
                        .RBMale.Checked = True
                    Case "Female"
                        .RBFemale.Checked = True
                End Select

                ' Separate TIN into individual textboxes
                Dim tin As String = row("TIN").ToString().Replace("-", "").PadRight(14, "0"c)
                If tin.Length = 14 Then
                    .tin1.Text = tin.Substring(0, 1)
                    .tin2.Text = tin.Substring(1, 1)
                    .tin3.Text = tin.Substring(2, 1)
                    .tin4.Text = tin.Substring(3, 1)
                    .tin5.Text = tin.Substring(4, 1)
                    .tin6.Text = tin.Substring(5, 1)
                    .tin7.Text = tin.Substring(6, 1)
                    .tin8.Text = tin.Substring(7, 1)
                    .tin9.Text = tin.Substring(8, 1)
                    .tin10.Text = tin.Substring(9, 1)
                    .tin11.Text = tin.Substring(10, 1)
                    .tin12.Text = tin.Substring(11, 1)
                    .tin13.Text = tin.Substring(12, 1)
                    .tin14.Text = tin.Substring(13, 1)
                End If

                ' Concatenate address
                .txtAddress.Text = row("Street Address").ToString() & " " & row("Barangay").ToString() & " " &
                               row("Municipality").ToString() & " " & row("Region").ToString()
            End With
        End If
    End Sub
    Private Sub UpdateVarTin()
        ' Concatenate the values of all textboxes into varTin
        varTIN = tin1.Text & tin2.Text & tin3.Text & tin4.Text & tin5.Text & tin6.Text & tin7.Text & tin8.Text & tin9.Text & tin10.Text & tin11.Text & tin12.Text & tin13.Text & tin14.Text
    End Sub

    Private Function ConvertIntegerToWords(number As Integer) As String
        Dim words As String = String.Empty

        If number = 0 Then
            Return "ZERO"
        End If

        If number < 0 Then
            Return "MINUS " & ConvertIntegerToWords(Math.Abs(number))
        End If

        Dim unitsMap() As String = {"", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN"}
        Dim tensMap() As String = {"", "", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"}

        If (number \ 1000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000) & " THOUSAND "
            number = number Mod 1000
        End If

        If (number \ 100) > 0 Then
            words &= ConvertIntegerToWords(number \ 100) & " HUNDRED "
            number = number Mod 100
        End If

        If number > 0 Then
            If words <> String.Empty Then
                words &= "AND "
            End If

            If number < 20 Then
                words &= unitsMap(number)
            Else
                words &= tensMap(number \ 10)
                If (number Mod 10) > 0 Then
                    words &= "-" & unitsMap(number Mod 10)
                End If
            End If
        End If

        Return words.Trim()
    End Function


    Private Sub CalculateAdditional()
        'Dim outputOne As Decimal = 0D
        'Dim outputTwo As Decimal = 0D
        'Dim outputThree As Decimal = 0D
        'Dim additionalValue As Decimal

        'Decimal.TryParse(txtOutputOne.Text, outputOne)
        'Decimal.TryParse(txtOutputTwo.Text, outputTwo)
        'Decimal.TryParse(txtOutputThree.Text, outputThree)

        'additionalValue = outputOne + outputTwo + outputThree

        'If additionalValue > 5000D Then
        '    additionalValue = 5000D
        'End If

        'txtAdditional.Text = Decimal.Parse(additionalValue.ToString("F2")).ToString("#,0.00")
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        dialogCitizen.strForm = "Community"
        dialogCitizen.BringToFront()
        dialogCitizen.ShowDialog()
    End Sub
    Private Sub subClearFields()
        txtFirstName.Text = ""
        txtMiddleName.Text = ""
        txtLastName.Text = ""
        txtAddress.Text = ""
        txtYear.Text = ""
        cbxCitizenship.Text = ""
        txtICRNo.Text = ""
        txtProfession.Text = ""
        txtPlaceofBirth.Text = ""
        tin1.Text = ""
        tin2.Text = ""
        tin3.Text = ""
        tin4.Text = ""
        tin5.Text = ""
        tin6.Text = ""
        tin7.Text = ""
        tin8.Text = ""
        tin9.Text = ""
        tin10.Text = ""
        tin11.Text = ""
        tin12.Text = ""
        tin13.Text = ""
        tin14.Text = ""
        RBMale.Checked = False
        RBFemale.Checked = False
        RBSingle.Checked = False
        RBMarried.Checked = False
        RBWidow.Checked = False
        RBDivorced.Checked = False
        txtHeight.Text = ""
        txtWeight.Text = ""
        txtProfession.Text = ""
        txtBasicTax.Text = ""
        txtInputBasicTax.Text = ""
        txtAdditional.Text = "0.00"
        txtInputOne.Text = "0.00"
        txtOutputOne.Text = "0.00"
        txtInputTwo.Text = "0.00"
        txtOutputTwo.Text = "0.00"
        txtInputThree.Text = "0.00"
        txtOutputThree.Text = "0.00"
        txtTotal.Text = "0.00"
        txtInterest.Text = "0.00"
        txtAmountPaid.Text = "0.00"
        TextBox29.Text = "0.00"
        txtWords.Text = ""


    End Sub
    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
    ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub
    Private Sub subComboBoxLoadforDocument(ByVal strDatabasePrefix As String, ByVal strDatabaseCurrentNumber As String, ByVal strDatabaseSuffix As String, ByVal ID As String, ByVal txtDisplay As TextBox)
        Try
            ' Construct the SQL query with proper formatting
            strSQL = "SELECT [" & strDatabasePrefix & "], [" & strDatabaseCurrentNumber & "], [" & strDatabaseSuffix & "] " &
                 "FROM [Document Type] WHERE Active = 1 And ID = '" & ID & "'"

            ' Execute the query and get the DataTable
            dt = funExecuteQuery(strSQL)

            ' Check if the DataTable has any rows
            If dt.Rows.Count > 0 Then
                ' Access the first row
                Dim row As DataRow = dt.Rows(0)

                ' Extract values from the columns
                Dim currentnumber As Integer = Integer.Parse(row(strDatabaseCurrentNumber).ToString()) + 1

                doccurrentNumber = currentnumber

                ' Get the current year and month
                Dim currentDay As String = DateTime.Now.Day.ToString()
                Dim currentMonth As String = DateTime.Now.Month.ToString("D2") ' Format as two digits

                ' Concatenate the string with year, month, and current number
                Dim uneditablePart As String = $"{currentDay}-{currentMonth}-{currentnumber}"

                txtDisplay.Text = currentnumber

            Else
                ' Handle case where no rows are returned
                txtDisplay.Text = "No data found"
            End If
        Catch ex As Exception
            ' Log or display the exception message
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            subClearFields()
            txtSearch.Text = ""
            txtYear.Text = DateTime.Now.Year.ToString()
            txtMunicipality.Text = "Leganes ILOILO"
            subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "5", txtCCNumber)
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False

            isSelectedFromIndividual = "False"

            boolAdd = True
            boolMake = True

            txtHeight.Text = "0"
            txtWeight.Text = "0"

            txtBasicTax.Text = "5.00"

            dtpDateIssued.Value = DateTime.Now

            Dim selectedMonth As Integer = dtpDateIssued.Value.Month


            If selectedMonth >= 3 Then
                txtInterest.Text = selectedMonth * 2
            Else
                txtInterest.Text = 0
            End If



            Dim dtCustomerSurnames As DataTable = funExecuteQuery("SELECT [Last Name] as Surname FROM Customer WHERE Active = 1")
            Dim autoSourceSurnames As New AutoCompleteStringCollection()

            For Each row As DataRow In dtCustomerSurnames.Rows
                autoSourceSurnames.Add(row("Surname").ToString())
            Next

            txtLastName.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            txtLastName.AutoCompleteSource = AutoCompleteSource.CustomSource
            txtLastName.AutoCompleteCustomSource = autoSourceSurnames

            Dim dtCustomerFname As DataTable = funExecuteQuery("SELECT [First Name] as Fname FROM Customer WHERE Active = 1")
            Dim autoSourceFname As New AutoCompleteStringCollection()

            For Each row As DataRow In dtCustomerFname.Rows
                autoSourceFname.Add(row("Fname").ToString())
            Next

            txtFirstName.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            txtFirstName.AutoCompleteSource = AutoCompleteSource.CustomSource
            txtFirstName.AutoCompleteCustomSource = autoSourceFname


            Dim dtCustomerMname As DataTable = funExecuteQuery("SELECT [Middle Name] as Mname FROM Customer WHERE Active = 1")
            Dim autoSourceMname As New AutoCompleteStringCollection()

            For Each row As DataRow In dtCustomerMname.Rows
                autoSourceMname.Add(row("Mname").ToString())
            Next

            txtMiddleName.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            txtMiddleName.AutoCompleteSource = AutoCompleteSource.CustomSource
            txtMiddleName.AutoCompleteCustomSource = autoSourceMname



        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub txtLastName_Leave(sender As Object, e As EventArgs) Handles txtLastName.Leave
        loadOtherDetails()
    End Sub

    Private Sub txtFirstName_Leave(sender As Object, e As EventArgs) Handles txtFirstName.Leave
        loadOtherDetails()
    End Sub

    Private Sub txtMiddleName_Leave(sender As Object, e As EventArgs) Handles txtMiddleName.Leave
        loadOtherDetails()
    End Sub

    Private Sub loadOtherDetails()
        If isSelectedFromIndividual = "False" Then
            Dim dt As DataTable = funExecuteQuery("SELECT * FROM Customer WHERE [Last Name] = N'" & funReplace(txtLastName.Text) & "' AND [First Name] = N'" & funReplace(txtFirstName.Text) & "' AND [Middle Name] = N'" & txtMiddleName.Text & "' AND Active = 1")
            If dt.Rows.Count > 0 Then
                txtAddress.Text = dt.Rows(0)("Street Address").ToString()

                Dim tin As String = dt.Rows(0)("TIN").ToString().Replace("-", "").PadRight(14, "0"c)
                If tin.Length = 14 Then
                    tin1.Text = tin.Substring(0, 1)
                    tin2.Text = tin.Substring(1, 1)
                    tin3.Text = tin.Substring(2, 1)
                    tin4.Text = tin.Substring(3, 1)
                    tin5.Text = tin.Substring(4, 1)
                    tin6.Text = tin.Substring(5, 1)
                    tin7.Text = tin.Substring(6, 1)
                    tin8.Text = tin.Substring(7, 1)
                    tin9.Text = tin.Substring(8, 1)
                    tin10.Text = tin.Substring(9, 1)
                    tin11.Text = tin.Substring(10, 1)
                    tin12.Text = tin.Substring(11, 1)
                    tin13.Text = tin.Substring(12, 1)
                    tin14.Text = tin.Substring(13, 1)
                End If

                Select Case dt.Rows(0)("Gender").ToString()
                    Case "Male"
                        RBMale.Checked = True
                    Case "Female"
                        RBFemale.Checked = True
                End Select



                cbxCitizenship.Text = dt.Rows(0)("Citizenship").ToString()
                txtPlaceofBirth.Text = dt.Rows(0)("Place of Birth").ToString()
                txtHeight.Text = dt.Rows(0)("Height").ToString()
                txtWeight.Text = dt.Rows(0)("Weight").ToString()

                If IsDBNull(dt.Rows(0)("Birthdate")) Then
                    dtpBirthdate.Checked = False
                Else
                    dtpBirthdate.Checked = True
                    dtpBirthdate.Value = Convert.ToDateTime(dt.Rows(0)("Birthdate"))
                End If

                txtProfession.Text = dt.Rows(0)("Occupation").ToString()
                txtICRNo.Text = dt.Rows(0)("ICR Number").ToString()


                Select Case dt.Rows(0)("Civil Status").ToString()
                    Case "Single"
                        RBSingle.Checked = True
                    Case "Married"
                        RBMarried.Checked = True
                    Case "Widow/Widower/Legally Separated"
                        RBWidow.Checked = True
                    Case "Divorced"
                        RBDivorced.Checked = True
                End Select



            Else
                txtAddress.Clear()
                cbxCitizenship.Text = ""
                txtICRNo.Text = ""
                txtProfession.Text = ""
                txtPlaceofBirth.Text = ""
                tin1.Text = ""
                tin2.Text = ""
                tin3.Text = ""
                tin4.Text = ""
                tin5.Text = ""
                tin6.Text = ""
                tin7.Text = ""
                tin8.Text = ""
                tin9.Text = ""
                tin10.Text = ""
                tin11.Text = ""
                tin12.Text = ""
                tin13.Text = ""
                tin14.Text = ""
                RBMale.Checked = False
                RBFemale.Checked = False
                RBSingle.Checked = False
                RBMarried.Checked = False
                RBWidow.Checked = False
                RBDivorced.Checked = False
                txtHeight.Text = ""
                txtWeight.Text = ""
                txtProfession.Text = ""

            End If
        End If
    End Sub
    Private Function funGetDocumentID(transaction As SqlTransaction) As Integer

        Dim query As String = "SELECT ID FROM [Document Type] WHERE (LOWER(Name) LIKE LOWER(@Name)) "
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            cmd.Parameters.AddWithValue("@Name", "Community Tax")
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt64(0)
                Else
                    Throw New Exception("ID not found.")
                End If
            End Using
        End Using


    End Function
    '    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
    '        UpdateVarTin()
    '        Dim uniqueID As String = funGenerateUniqueID()
    '        Dim transactionLog As New StringBuilder()
    '        ' Validate required fields
    '        If String.IsNullOrEmpty(txtYear.Text) Or
    '       String.IsNullOrEmpty(txtFirstName.Text) Or
    '       String.IsNullOrEmpty(txtAddress.Text) Or
    '              String.IsNullOrEmpty(cbxCitizenship.Text) Then

    '            MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            Exit Sub
    '        End If

    '        Dim transaction As SqlTransaction = Nothing

    '        Try
    '            ' Confirm saving data
    '            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
    '                connectionSQL.Open()
    '                transaction = connectionSQL.BeginTransaction()

    '                Dim refID As String = ""
    '                Dim dt As DataTable

    '                If boolAdd Then
    '                    ' Check if TIN already exists
    '                    ' Your logic for checking existing TIN goes here
    '                    ' If TIN exists, show a message and exit the sub
    '                    ' MessageBox.Show("Record with the specified TIN already exists.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    '                    ' Exit Sub
    '                End If



    '                If RBMale.Checked Then
    '                    varSex = "Male"
    '                ElseIf RBFemale.Checked Then
    '                    varSex = "Female"
    '                End If



    '                If RBSingle.Checked Then
    '                    varCivilStatus = "Single"
    '                ElseIf RBMarried.Checked Then
    '                    varCivilStatus = "Married"
    '                ElseIf RBWidow.Checked Then
    '                    varCivilStatus = "Widow/Widower/Legally Seperated"
    '                ElseIf RBDivorced.Checked Then
    '                    varCivilStatus = "Divorced"
    '                End If

    '                Dim heightInput As String = txtHeight.Text.Trim()
    '                Dim numericHeight As Integer

    '                If heightInput.Contains("'") Then
    '                    Dim parts() As String = heightInput.Split("'"c)
    '                    If parts.Length = 2 AndAlso IsNumeric(parts(0)) AndAlso IsNumeric(parts(1)) Then
    '                        Dim feet As Integer = Convert.ToInt32(parts(0))
    '                        Dim inches As Integer = Convert.ToInt32(parts(1))
    '                        numericHeight = (feet * 12) + inches
    '                    Else
    '                        MessageBox.Show("Invalid height format. Please enter like 5'11", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '                        Exit Sub
    '                    End If

    '                ElseIf IsNumeric(heightInput) Then
    '                    numericHeight = Convert.ToInt32(Math.Floor(Convert.ToDecimal(heightInput)))
    '                Else
    '                    numericHeight = 0
    '                End If

    '                Dim rawAddress As String = txtAddress.Text.Trim()
    '                Dim cleanedAddress As String = Regex.Replace(rawAddress, "(,\s*)+$", "")
    '                txtAddress.Text = cleanedAddress

    '                If boolAdd Then
    '                    ' Generate new Link ID
    '                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")



    '                    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
    '                    '''           ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
    '                    '''                      ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


    '                    If isSelectedFromIndividual = "False" Then
    '                        Dim customerInsertQuery As String = "INSERT INTO Customer ([First Name], [Middle Name], [Last Name], [Civil Status], [Place of Birth], [Gender], [Height], [Weight], [Birthdate], [Citizenship], [ICR Number], [Occupation], [Type], [Street Address], [TIN], [Active], [Created By], [Created Date]) " &
    '                                        "OUTPUT INSERTED.ID " &
    '                                        "VALUES (@FirstName, @MiddleName, @LastName, @CivilStatus, @PlaceofBirth, @Gender, @Height, @Weight, @BirthDate, @Citizenship, @ICRNo, @Occupation, @type, @StreetAddress, @TIN, @Active, @CreatedBy, GETDATE())"

    '                        Using customerCmd As New SqlCommand(customerInsertQuery, connectionSQL, transaction)
    '                            customerCmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
    '                            customerCmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text)
    '                            customerCmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
    '                            customerCmd.Parameters.AddWithValue("@CivilStatus", varCivilStatus)
    '                            customerCmd.Parameters.AddWithValue("@PlaceofBirth", txtPlaceofBirth.Text)
    '                            customerCmd.Parameters.AddWithValue("@Gender", varSex)
    '                            customerCmd.Parameters.AddWithValue("@Height", numericHeight)
    '                            customerCmd.Parameters.AddWithValue("@Weight", If(String.IsNullOrWhiteSpace(txtWeight.Text), 0, Convert.ToDecimal(txtWeight.Text)))
    '                            customerCmd.Parameters.AddWithValue("@BirthDate", dtpBirthdate.Value)
    '                            customerCmd.Parameters.AddWithValue("@Citizenship", cbxCitizenship.Text)
    '                            customerCmd.Parameters.AddWithValue("@ICRNo", txtICRNo.Text)
    '                            customerCmd.Parameters.AddWithValue("@Occupation", txtProfession.Text)
    '                            customerCmd.Parameters.AddWithValue("@type", "Individual")
    '                            customerCmd.Parameters.AddWithValue("@StreetAddress", txtAddress.Text)
    '                            customerCmd.Parameters.AddWithValue("@TIN", varTIN)
    '                            customerCmd.Parameters.AddWithValue("@Active", 1)
    '                            customerCmd.Parameters.AddWithValue("@CreatedBy", strUser)

    '                            customerID = Convert.ToInt64(customerCmd.ExecuteScalar())
    '                        End Using

    '                    Else
    '                        Dim customerUpdateQuery As String = "UPDATE Customer SET " &
    '                                        "[First Name] = @FirstName, " &
    '                                        "[Middle Name] = @MiddleName, " &
    '                                        "[Last Name] = @LastName, " &
    '                                        "[Civil Status] = @CivilStatus, " &
    '                                        "[Place of Birth] = @PlaceofBirth, " &
    '                                        "[Gender] = @Gender, " &
    '                                        "[Height] = @Height, " &
    '                                        "[Weight] = @Weight, " &
    '                                        "[Birthdate] = @BirthDate, " &
    '                                        "[Citizenship] = @Citizenship, " &
    '                                        "[ICR Number] = @ICRNo, " &
    '                                        "[Occupation] = @Occupation, " &
    '                                        "[Type] = @type, " &
    '                                        "[TIN] = @TIN, " &
    '                                        "[Modify By] = @ModifyBy, " &
    '                                        "[Modify Date] = GETDATE() " &
    '                                        "WHERE ID = @CustomerID"

    '                        Using customerCmd As New SqlCommand(customerUpdateQuery, connectionSQL, transaction)
    '                            customerCmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
    '                            customerCmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text)
    '                            customerCmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
    '                            customerCmd.Parameters.AddWithValue("@CivilStatus", varCivilStatus)
    '                            customerCmd.Parameters.AddWithValue("@PlaceofBirth", txtPlaceofBirth.Text)
    '                            customerCmd.Parameters.AddWithValue("@Gender", varSex)
    '                            customerCmd.Parameters.AddWithValue("@Height", numericHeight)
    '                            customerCmd.Parameters.AddWithValue("@Weight", If(String.IsNullOrWhiteSpace(txtWeight.Text), 0, Convert.ToDecimal(txtWeight.Text)))
    '                            customerCmd.Parameters.AddWithValue("@BirthDate", dtpBirthdate.Value)
    '                            customerCmd.Parameters.AddWithValue("@Citizenship", cbxCitizenship.Text)
    '                            customerCmd.Parameters.AddWithValue("@ICRNo", txtICRNo.Text)
    '                            customerCmd.Parameters.AddWithValue("@Occupation", txtProfession.Text)
    '                            customerCmd.Parameters.AddWithValue("@type", "Individual")
    '                            customerCmd.Parameters.AddWithValue("@TIN", varTIN)
    '                            customerCmd.Parameters.AddWithValue("@ModifyBy", strUser)
    '                            customerCmd.Parameters.AddWithValue("@CustomerID", customerID)

    '                            customerCmd.ExecuteNonQuery()
    '                        End Using
    '                    End If



    '                    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
    '                    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
    '                    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''



    '                    ' Insert new record
    '                    Dim communityHeaderInsert As String = "INSERT INTO " & strTable & " ([Link ID], [AP AR], [Document Type ID], [Requested By], " &
    '                                     "[Customer ID], [Customer Name], [Place Issued], [Invoice Date], TIN, [Invoice Number], Total, [Amount Received], " &
    '                                     "Remarks, Status, Active, [Created By], [Created Date], [Business Earnings], [Occupation Earnings], [Income Property], " &
    '                                     "[Business Tax Due], [Occupation Tax Due], [Property Tax Due], Interest, [Additional Taxable], [Additional Tax Due], [Basic Tax], Year, Credit, Debit, [Amount in Words], [Approval Progress], [Approval Version], [Funds ID]) " &
    '                                     "VALUES (@LinkID, @APAR, 5, @RequestBy, @CustomerID, @CustomerName, @PlaceIssued, @InvoicedDate, @TIN, @InvoiceNumber, " &
    '                                     "@Total, @AmountReceived, @Remarks, @Status, 1, @CreatedBy, GETDATE(), @BusinessEarning, @OccupationEarning, " &
    '                                     "@IncomeProperty, @BusinessTaxDue, @OccupationTaxDue, @PropertyTaxDue, @Interest, @AdditionalTaxable, @AdditionalTaxDue, @BasicTax, @Year, @Credit, @Debit, @AmountinWords, 0, @ApprovalVersion, 1 )"

    '                    Dim customerName As String = txtFirstName.Text & " " & txtMiddleName.Text & " " & txtLastName.Text

    '                    Dim communityHeaderParameters As SqlParameter() = {
    '    New SqlParameter("@LinkID", refID),
    '    New SqlParameter("@APAR", "Community Tax Certificate"),
    '    New SqlParameter("@DocumentTypeID", 5),
    '    New SqlParameter("@RequestBy", userEmployeeID),
    '    New SqlParameter("@CustomerID", customerID),
    '    New SqlParameter("@CustomerName", customerName),
    '    New SqlParameter("@PlaceIssued", txtMunicipality.Text),
    '    New SqlParameter("@InvoicedDate", dtpDateIssued.Value),
    '    New SqlParameter("@TIN", varTIN),
    '    New SqlParameter("@InvoiceNumber", txtCCNumber.Text),
    '    New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
    '    New SqlParameter("@AmountReceived", Decimal.Parse(txtAmountPaid.Text)),
    '    New SqlParameter("@Remarks", txtRemarks.Text),
    '    New SqlParameter("@Status", "Requested"),
    '    New SqlParameter("@CreatedBy", strUser),
    'New SqlParameter("@BusinessEarning", If(String.IsNullOrEmpty(txtInputOne.Text), 0D, Decimal.Parse(txtInputOne.Text))),
    'New SqlParameter("@OccupationEarning", If(String.IsNullOrEmpty(txtInputTwo.Text), 0D, Decimal.Parse(txtInputTwo.Text))),
    'New SqlParameter("@IncomeProperty", If(String.IsNullOrEmpty(txtInputThree.Text), 0D, Decimal.Parse(txtInputThree.Text))),
    'New SqlParameter("@BusinessTaxDue", If(String.IsNullOrEmpty(txtOutputOne.Text), 0D, Decimal.Parse(txtOutputOne.Text))),
    'New SqlParameter("@OccupationTaxDue", If(String.IsNullOrEmpty(txtOutputTwo.Text), 0D, Decimal.Parse(txtOutputTwo.Text))),
    'New SqlParameter("@PropertyTaxDue", If(String.IsNullOrEmpty(txtOutputThree.Text), 0D, Decimal.Parse(txtOutputThree.Text))),
    'New SqlParameter("@Interest", If(String.IsNullOrEmpty(txtInterest.Text), 0D, Decimal.Parse(txtInterest.Text))),
    'New SqlParameter("@AdditionalTaxable", If(String.IsNullOrEmpty(TextBox29.Text), 0D, Decimal.Parse(TextBox29.Text))),
    'New SqlParameter("@AdditionalTaxDue", If(String.IsNullOrEmpty(txtAdditional.Text), 0D, Decimal.Parse(txtAdditional.Text))),
    'New SqlParameter("@BasicTax", If(String.IsNullOrEmpty(txtBasicTax.Text), 0D, Decimal.Parse(txtBasicTax.Text))),
    '    New SqlParameter("@Year", txtYear.Text),
    '    New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
    '    New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
    '    New SqlParameter("@AmountinWords", txtWords.Text),
    '                             New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction))
    '}
    '                    transactionLog.AppendLine("Executing INSERT INTO " & strTable)
    '                    For Each param As SqlParameter In communityHeaderParameters
    '                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                    Next

    '                    If Not funExecuteNoneQueryTransaction(communityHeaderInsert, communityHeaderParameters, transaction) Then
    '                        Throw New Exception("Failed to insert new record.")
    '                    End If
    '                    Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @ID "
    '                    Dim docuCurrentNumberParameters As SqlParameter() = {
    '                    New SqlParameter("@ID", 5),
    '                    New SqlParameter("@currentnumber", doccurrentNumber)
    '                    }
    '                    If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
    '                        Throw New Exception("Failed")
    '                    End If
    '                Else


    '                    Dim customerUpdateQuery As String = "UPDATE Customer SET " &
    '                                        "[First Name] = @FirstName, " &
    '                                        "[Middle Name] = @MiddleName, " &
    '                                        "[Last Name] = @LastName, " &
    '                                        "[Civil Status] = @CivilStatus, " &
    '                                        "[Place of Birth] = @PlaceofBirth, " &
    '                                        "[Gender] = @Gender, " &
    '                                        "[Height] = @Height, " &
    '                                        "[Weight] = @Weight, " &
    '                                        "[Birthdate] = @BirthDate, " &
    '                                        "[Citizenship] = @Citizenship, " &
    '                                        "[ICR Number] = @ICRNo, " &
    '                                        "[Occupation] = @Occupation, " &
    '                                        "[Type] = @type, " &
    '                                        "[TIN] = @TIN, " &
    '                                        "[Modify By] = @ModifyBy, " &
    '                                        "[Modify Date] = GETDATE() " &
    '                                        "WHERE ID = @CustomerID"

    '                    Using customerCmd As New SqlCommand(customerUpdateQuery, connectionSQL, transaction)
    '                        customerCmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
    '                        customerCmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text)
    '                        customerCmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
    '                        customerCmd.Parameters.AddWithValue("@CivilStatus", varCivilStatus)
    '                        customerCmd.Parameters.AddWithValue("@PlaceofBirth", txtPlaceofBirth.Text)
    '                        customerCmd.Parameters.AddWithValue("@Gender", varSex)
    '                        customerCmd.Parameters.AddWithValue("@Height", numericHeight)
    '                        customerCmd.Parameters.AddWithValue("@Weight", If(String.IsNullOrWhiteSpace(txtWeight.Text), 0, Convert.ToDecimal(txtWeight.Text)))
    '                        customerCmd.Parameters.AddWithValue("@BirthDate", dtpBirthdate.Value)
    '                        customerCmd.Parameters.AddWithValue("@Citizenship", cbxCitizenship.Text)
    '                        customerCmd.Parameters.AddWithValue("@ICRNo", txtICRNo.Text)
    '                        customerCmd.Parameters.AddWithValue("@Occupation", txtProfession.Text)
    '                        customerCmd.Parameters.AddWithValue("@type", "Individual")
    '                        customerCmd.Parameters.AddWithValue("@TIN", varTIN)
    '                        customerCmd.Parameters.AddWithValue("@ModifyBy", strUser)
    '                        customerCmd.Parameters.AddWithValue("@CustomerID", customerID)

    '                        customerCmd.ExecuteNonQuery()
    '                    End Using




    '                    ' Update existing record
    '                    refID = varLink
    '                    Dim customerName As String = txtFirstName.Text & " " & txtMiddleName.Text & " " & txtLastName.Text
    '                    Dim communityHeadUpdate As String = "UPDATE " & strTable & " SET " &
    '                                                     "[Document Type ID] = @DocumentTypeID, " &
    '                                                     "[Requested By] = @RequestBy, " &
    '                                                     "[Customer ID] = @CustomerID, " &
    '                                                     "[Customer Name] = @CustomerName, " &
    '                                                     "[Place Issued] = @PlaceIssued, " &
    '                                                     "[Invoice Date] = @InvoicedDate, " &
    '                                                     "TIN = @TIN, " &
    '                                                     "Total = @Total, " &
    '                                                     "[Amount Received] = @AmountReceived, " &
    '                                                     "Remarks = @Remarks, " &
    '                                                     "Active = 1, " &
    '                                                     "[Modify By] = @CreatedBy, " &
    '                                                     "[Modify Date] = GETDATE(), " &
    '                                                     "[Business Earnings] = @BusinessEarning, " &
    '                                                       "[Occupation Earnings] = @OccupationEarning, " &
    '                                                         "[Income Property] =@IncomeProperty, " &
    '                                                           "[Business Tax Due] = @BusinessTaxDue, " &
    '                                                             "[Occupation Tax Due] = @OccupationTaxDue, " &
    '                                                               "[Property Tax Due] = @PropertyTaxDue, " &
    '                                                                 "[Interest] = @Interest, " &
    '                                                                   "[Additional Taxable] =  @AdditionalTaxable, " &
    '                                                                   "[Additional Tax Due] =  @AdditionalTaxDue, " &
    '                                                                   "[Basic Tax] =  @BasicTax, " &
    '                                                                     "[Year] = @Year, " &
    '                                                                            "Credit = @Credit, " &
    '                                                                               "Debit = @Debit, " &
    '                                                                                "[Amount in Words] = @AmountinWords, " &
    '                                                                                 "[Approval Version] = @ApprovalVersion " &
    '                                                     "WHERE [ID] = @ID"

    '                    Dim communityHeaderParametersUpdate As SqlParameter() = {
    '                    New SqlParameter("@DocumentTypeID", 5),
    '                    New SqlParameter("@RequestBy", userEmployeeID),
    '                    New SqlParameter("@CustomerID", customerID),
    '                    New SqlParameter("@CustomerName", customerName),
    '                    New SqlParameter("@PlaceIssued", txtMunicipality.Text),
    '                    New SqlParameter("@InvoicedDate", dtpDateIssued.Value),
    '                    New SqlParameter("@TIN", varTIN),
    '                    New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
    '                    New SqlParameter("@AmountReceived", Decimal.Parse(txtAmountPaid.Text)),
    '                    New SqlParameter("@Remarks", txtRemarks.Text),
    '                    New SqlParameter("@CreatedBy", strUser),
    '                    New SqlParameter("@Year", txtYear.Text),
    '                        New SqlParameter("@BusinessEarning", Decimal.Parse(txtInputOne.Text)),
    '    New SqlParameter("@OccupationEarning", Decimal.Parse(txtInputTwo.Text)),
    '    New SqlParameter("@IncomeProperty", Decimal.Parse(txtInputThree.Text)),
    '    New SqlParameter("@BusinessTaxDue", Decimal.Parse(txtOutputOne.Text)),
    '    New SqlParameter("@OccupationTaxDue", Decimal.Parse(txtOutputTwo.Text)),
    '    New SqlParameter("@PropertyTaxDue", Decimal.Parse(txtOutputThree.Text)),
    '    New SqlParameter("@Interest", Decimal.Parse(txtInterest.Text)),
    '    New SqlParameter("@AdditionalTaxable", Decimal.Parse(TextBox29.Text)),
    '    New SqlParameter("@AdditionalTaxDue", Decimal.Parse(txtAdditional.Text)),
    '    New SqlParameter("@BasicTax", Decimal.Parse(txtInputBasicTax.Text)),
    '        New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
    '    New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
    '                    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
    '                    New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
    '    New SqlParameter("@AmountinWords", txtWords.Text)
    '                }
    '                    transactionLog.AppendLine("Executing update INTO " & strTable)
    '                    For Each param As SqlParameter In communityHeaderParametersUpdate
    '                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                    Next
    '                    If Not funExecuteNoneQueryTransaction(communityHeadUpdate, communityHeaderParametersUpdate, transaction) Then
    '                        Throw New Exception("Failed to update existing record.")
    '                    End If

    '                    ' Delete existing transaction items (if necessary)
    '                    Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
    '                    Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

    '                    funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction)
    '                End If

    '                ' Insert new transaction items
    '                '    Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] (UniqueID, [Link ID], [Charge Account ID], [Quantity], [Item Unit ID], [Price], [TAX Code ID], [Tax Name], [Tax Rate], Credit, [Amount Due], [Active], [Created By], [Created Date]) " &
    '                '                                              "VALUES (@UniqueID, @LinkID, @ChargeAccount, 1, NULL, 0, 46, 'Item is not subjected to Withholding Tax', 0, @Credit, @Credit, 1, @CreatedBy, GETDATE())"
    '                '    Dim transactionItemsParameters As SqlParameter() = {
    '                '                        New SqlParameter("@UniqueID", uniqueID),
    '                '    New SqlParameter("@LinkID", refID),
    '                '         New SqlParameter("@ChargeAccount", funGetID("Name", "Budget", transaction)),
    '                '    New SqlParameter("@Credit", txtAmountPaid.Text),
    '                '    New SqlParameter("@CreatedBy", strUser)
    '                '}
    '                '    transactionLog.AppendLine("Executing Insert INTO " & "Transaction Items")
    '                '    For Each param As SqlParameter In transactionItemsParameters
    '                '        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
    '                '    Next
    '                'If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
    '                '    Throw New Exception("Failed to insert into [Transaction Items] table.")
    '                'End If

    '                ' Commit the transaction
    '                transaction.Commit()
    '                connectionSQL.Close()
    '                funAuditTrailPlus("Community Tax", "sorted in script", transactionLog.ToString(), "")
    '                subFormLoad()
    '                boolMake = False
    '                MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            End If
    '        Catch ex As Exception
    '            ' Rollback the transaction in case of error
    '            If transaction IsNot Nothing Then
    '                transaction.Rollback()
    '            End If
    '            MessageBox.Show("An error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        Finally
    '            ' Close the connection
    '            If connectionSQL.State = ConnectionState.Open Then
    '                connectionSQL.Close()
    '            End If
    '        End Try
    '    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        UpdateVarTin()
        Dim uniqueID As String = funGenerateUniqueID()
        Dim transactionLog As New StringBuilder()
        ' Validate required fields
        If String.IsNullOrEmpty(txtYear.Text) Or
       String.IsNullOrEmpty(txtFirstName.Text) Or
       String.IsNullOrEmpty(txtAddress.Text) Or
          String.IsNullOrEmpty(cbxCitizenship.Text) Then

            MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim transaction As SqlTransaction = Nothing

        Try
            ' Confirm saving data
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                transaction = connectionSQL.BeginTransaction()

                Dim refID As String = ""
                Dim dt As DataTable

                If boolAdd Then
                    ' Check if TIN already exists
                    ' Your logic for checking existing TIN goes here
                    ' If TIN exists, show a message and exit the sub
                    ' MessageBox.Show("Record with the specified TIN already exists.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Exit Sub
                End If

                If RBMale.Checked Then
                    varSex = "Male"
                ElseIf RBFemale.Checked Then
                    varSex = "Female"
                End If

                If RBSingle.Checked Then
                    varCivilStatus = "Single"
                ElseIf RBMarried.Checked Then
                    varCivilStatus = "Married"
                ElseIf RBWidow.Checked Then
                    varCivilStatus = "Widow/Widower/Legally Seperated"
                ElseIf RBDivorced.Checked Then
                    varCivilStatus = "Divorced"
                End If

                Dim heightInput As String = txtHeight.Text.Trim()
                Dim numericHeight As Integer

                If heightInput.Contains("'") Then
                    Dim parts() As String = heightInput.Split("'"c)
                    If parts.Length = 2 AndAlso IsNumeric(parts(0)) AndAlso IsNumeric(parts(1)) Then
                        Dim feet As Integer = Convert.ToInt32(parts(0))
                        Dim inches As Integer = Convert.ToInt32(parts(1))
                        numericHeight = (feet * 12) + inches
                    Else
                        MessageBox.Show("Invalid height format. Please enter like 5'11", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                ElseIf IsNumeric(heightInput) Then
                    numericHeight = Convert.ToInt32(Math.Floor(Convert.ToDecimal(heightInput)))
                Else
                    numericHeight = 0
                End If

                Dim rawAddress As String = txtAddress.Text.Trim()
                Dim cleanedAddress As String = Regex.Replace(rawAddress, "(,\s*)+$", "")
                txtAddress.Text = cleanedAddress

                If boolAdd Then
                    ' Generate new Link ID
                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")

                    If isSelectedFromIndividual = "False" Then


                        Dim existingCustomerID As Object = Nothing

                        Dim checkQuery As String = "SELECT ID FROM Customer WHERE [Last Name] = @lname AND [First Name] = @fname AND [Middle Name] = @mname AND Active = 1"
                        Using checkCmd As New SqlCommand(checkQuery, connectionSQL, transaction)
                            checkCmd.Parameters.AddWithValue("@lname", txtLastName.Text)
                            checkCmd.Parameters.AddWithValue("@fname", txtFirstName.Text)
                            checkCmd.Parameters.AddWithValue("@mname", txtMiddleName.Text)
                            existingCustomerID = checkCmd.ExecuteScalar()
                        End Using

                        If existingCustomerID IsNot Nothing AndAlso Not IsDBNull(existingCustomerID) Then
                            ' 🔹 If exists → update address and use existing ID
                            Dim updateQuery As String = "UPDATE Customer SET [Street Address] = @StreetAddress, " &
                            "[Civil Status] = @CivilStatus, " &
                            "[Place of Birth] = @PlaceofBirth, " &
                            "[Gender] = @Gender, " &
                            "[Height] = @Height, " &
                            "[Weight] = @Weight, " &
                            "[Birthdate] = @BirthDate, " &
                            "[Citizenship] = @Citizenship, " &
                            "[ICR Number] = @ICRNo, " &
                            "[Occupation] = @Occupation, " &
                            "[Type] = @type, " &
                            "[TIN] = @TIN, " &
                            "[Modify By] = @ModifyBy, " &
                            "[Modify Date] = GETDATE() " &
                            "WHERE ID = @ID"
                            Using updateCmd As New SqlCommand(updateQuery, connectionSQL, transaction)
                                updateCmd.Parameters.AddWithValue("@StreetAddress", txtAddress.Text)
                                updateCmd.Parameters.AddWithValue("@CivilStatus", varCivilStatus)
                                updateCmd.Parameters.AddWithValue("@PlaceofBirth", txtPlaceofBirth.Text)
                                updateCmd.Parameters.AddWithValue("@Gender", varSex)
                                updateCmd.Parameters.AddWithValue("@Height", numericHeight)
                                updateCmd.Parameters.AddWithValue("@Weight", If(String.IsNullOrWhiteSpace(txtWeight.Text), 0, Convert.ToDecimal(txtWeight.Text)))
                                updateCmd.Parameters.AddWithValue("@BirthDate", dtpBirthdate.Value)
                                updateCmd.Parameters.AddWithValue("@Citizenship", cbxCitizenship.Text)
                                updateCmd.Parameters.AddWithValue("@ICRNo", txtICRNo.Text)
                                updateCmd.Parameters.AddWithValue("@Occupation", txtProfession.Text)
                                updateCmd.Parameters.AddWithValue("@type", "Individual")
                                updateCmd.Parameters.AddWithValue("@TIN", varTIN)
                                updateCmd.Parameters.AddWithValue("@ModifyBy", strUser)
                                updateCmd.Parameters.AddWithValue("@ID", Convert.ToInt64(existingCustomerID))
                                updateCmd.ExecuteNonQuery()
                            End Using

                            customerID = Convert.ToInt64(existingCustomerID)

                        Else
                            Dim customerInsertQuery As String = "INSERT INTO Customer ([First Name], [Middle Name], [Last Name], [Civil Status], [Place of Birth], [Gender], [Height], [Weight], [Birthdate], [Citizenship], [ICR Number], [Occupation], [Type], [Street Address], [TIN], [Active], [Created By], [Created Date]) " &
                                      "OUTPUT INSERTED.ID " &
                                      "VALUES (@FirstName, @MiddleName, @LastName, @CivilStatus, @PlaceofBirth, @Gender, @Height, @Weight, @BirthDate, @Citizenship, @ICRNo, @Occupation, @type, @StreetAddress, @TIN, @Active, @CreatedBy, GETDATE())"

                            Using customerCmd As New SqlCommand(customerInsertQuery, connectionSQL, transaction)
                                customerCmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
                                customerCmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text)
                                customerCmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
                                customerCmd.Parameters.AddWithValue("@CivilStatus", varCivilStatus)
                                customerCmd.Parameters.AddWithValue("@PlaceofBirth", txtPlaceofBirth.Text)
                                customerCmd.Parameters.AddWithValue("@Gender", varSex)
                                customerCmd.Parameters.AddWithValue("@Height", numericHeight)
                                customerCmd.Parameters.AddWithValue("@Weight", If(String.IsNullOrWhiteSpace(txtWeight.Text), 0, Convert.ToDecimal(txtWeight.Text)))
                                customerCmd.Parameters.AddWithValue("@BirthDate", dtpBirthdate.Value)
                                customerCmd.Parameters.AddWithValue("@Citizenship", cbxCitizenship.Text)
                                customerCmd.Parameters.AddWithValue("@ICRNo", txtICRNo.Text)
                                customerCmd.Parameters.AddWithValue("@Occupation", txtProfession.Text)
                                customerCmd.Parameters.AddWithValue("@type", "Individual")
                                customerCmd.Parameters.AddWithValue("@StreetAddress", txtAddress.Text)
                                customerCmd.Parameters.AddWithValue("@TIN", varTIN)
                                customerCmd.Parameters.AddWithValue("@Active", 1)
                                customerCmd.Parameters.AddWithValue("@CreatedBy", strUser)

                                customerID = Convert.ToInt64(customerCmd.ExecuteScalar())
                            End Using

                        End If










                    Else
                        Dim customerUpdateQuery As String = "UPDATE Customer SET " &
                                        "[First Name] = @FirstName, " &
                                        "[Middle Name] = @MiddleName, " &
                                        "[Last Name] = @LastName, " &
                                        "[Civil Status] = @CivilStatus, " &
                                        "[Place of Birth] = @PlaceofBirth, " &
                                        "[Gender] = @Gender, " &
                                        "[Height] = @Height, " &
                                        "[Weight] = @Weight, " &
                                        "[Birthdate] = @BirthDate, " &
                                        "[Citizenship] = @Citizenship, " &
                                        "[ICR Number] = @ICRNo, " &
                                        "[Occupation] = @Occupation, " &
                                        "[Type] = @type, " &
                                        "[TIN] = @TIN, " &
                                        "[Modify By] = @ModifyBy, " &
                                        "[Modify Date] = GETDATE() " &
                                        "WHERE ID = @CustomerID"

                        Using customerCmd As New SqlCommand(customerUpdateQuery, connectionSQL, transaction)
                            customerCmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
                            customerCmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text)
                            customerCmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
                            customerCmd.Parameters.AddWithValue("@CivilStatus", varCivilStatus)
                            customerCmd.Parameters.AddWithValue("@PlaceofBirth", txtPlaceofBirth.Text)
                            customerCmd.Parameters.AddWithValue("@Gender", varSex)
                            customerCmd.Parameters.AddWithValue("@Height", numericHeight)
                            customerCmd.Parameters.AddWithValue("@Weight", If(String.IsNullOrWhiteSpace(txtWeight.Text), 0, Convert.ToDecimal(txtWeight.Text)))
                            customerCmd.Parameters.AddWithValue("@BirthDate", dtpBirthdate.Value)
                            customerCmd.Parameters.AddWithValue("@Citizenship", cbxCitizenship.Text)
                            customerCmd.Parameters.AddWithValue("@ICRNo", txtICRNo.Text)
                            customerCmd.Parameters.AddWithValue("@Occupation", txtProfession.Text)
                            customerCmd.Parameters.AddWithValue("@type", "Individual")
                            customerCmd.Parameters.AddWithValue("@TIN", varTIN)
                            customerCmd.Parameters.AddWithValue("@ModifyBy", strUser)
                            customerCmd.Parameters.AddWithValue("@CustomerID", customerID)

                            customerCmd.ExecuteNonQuery()
                        End Using
                    End If


                    ' Insert new record - CHANGED STATUS TO "POSTED"
                    Dim communityHeaderInsert As String = "INSERT INTO " & strTable & " ([Link ID], [AP AR], [Document Type ID], [Requested By], " &
                                 "[Customer ID], [Customer Name], [Place Issued], [Invoice Date], TIN, [Invoice Number], Total, [Amount Received], " &
                                 "Remarks, Status, Active, [Created By], [Created Date], [Business Earnings], [Occupation Earnings], [Income Property], " &
                                 "[Business Tax Due], [Occupation Tax Due], [Property Tax Due], Interest, [Additional Taxable], [Additional Tax Due], [Basic Tax], Year, Credit, Debit, [Amount in Words], [Approval Progress], [Approval Version], [Funds ID]) " &
                                 "VALUES (@LinkID, @APAR, 5, @RequestBy, @CustomerID, @CustomerName, @PlaceIssued, @InvoicedDate, @TIN, @InvoiceNumber, " &
                                 "@Total, @AmountReceived, @Remarks, @Status, 1, @CreatedBy, GETDATE(), @BusinessEarning, @OccupationEarning, " &
                                 "@IncomeProperty, @BusinessTaxDue, @OccupationTaxDue, @PropertyTaxDue, @Interest, @AdditionalTaxable, @AdditionalTaxDue, @BasicTax, @Year, @Credit, @Debit, @AmountinWords, 100, @ApprovalVersion, 1 )"

                    Dim customerName As String = txtFirstName.Text & " " & txtMiddleName.Text & " " & txtLastName.Text

                    Dim communityHeaderParameters As SqlParameter() = {
                    New SqlParameter("@LinkID", refID),
                    New SqlParameter("@APAR", "Community Tax Certificate"),
                    New SqlParameter("@DocumentTypeID", 5),
                    New SqlParameter("@RequestBy", userEmployeeID),
                    New SqlParameter("@CustomerID", customerID),
                    New SqlParameter("@CustomerName", customerName),
                    New SqlParameter("@PlaceIssued", txtMunicipality.Text),
                    New SqlParameter("@InvoicedDate", dtpDateIssued.Value),
                    New SqlParameter("@TIN", varTIN),
                    New SqlParameter("@InvoiceNumber", txtCCNumber.Text),
                    New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
                    New SqlParameter("@AmountReceived", Decimal.Parse(txtAmountPaid.Text)),
                    New SqlParameter("@Remarks", txtRemarks.Text),
                    New SqlParameter("@Status", "Posted"), ' CHANGED FROM "Requested" TO "Posted"
                    New SqlParameter("@CreatedBy", strUser),
                    New SqlParameter("@BusinessEarning", If(String.IsNullOrEmpty(txtInputOne.Text), 0D, Decimal.Parse(txtInputOne.Text))),
                    New SqlParameter("@OccupationEarning", If(String.IsNullOrEmpty(txtInputTwo.Text), 0D, Decimal.Parse(txtInputTwo.Text))),
                    New SqlParameter("@IncomeProperty", If(String.IsNullOrEmpty(txtInputThree.Text), 0D, Decimal.Parse(txtInputThree.Text))),
                    New SqlParameter("@BusinessTaxDue", If(String.IsNullOrEmpty(txtOutputOne.Text), 0D, Decimal.Parse(txtOutputOne.Text))),
                    New SqlParameter("@OccupationTaxDue", If(String.IsNullOrEmpty(txtOutputTwo.Text), 0D, Decimal.Parse(txtOutputTwo.Text))),
                    New SqlParameter("@PropertyTaxDue", If(String.IsNullOrEmpty(txtOutputThree.Text), 0D, Decimal.Parse(txtOutputThree.Text))),
                    New SqlParameter("@Interest", If(String.IsNullOrEmpty(txtInterest.Text), 0D, Decimal.Parse(txtInterest.Text))),
                    New SqlParameter("@AdditionalTaxable", If(String.IsNullOrEmpty(TextBox29.Text), 0D, Decimal.Parse(TextBox29.Text))),
                    New SqlParameter("@AdditionalTaxDue", If(String.IsNullOrEmpty(txtAdditional.Text), 0D, Decimal.Parse(txtAdditional.Text))),
                    New SqlParameter("@BasicTax", If(String.IsNullOrEmpty(txtBasicTax.Text), 0D, Decimal.Parse(txtBasicTax.Text))),
                    New SqlParameter("@Year", txtYear.Text),
                    New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
                    New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
                    New SqlParameter("@AmountinWords", txtWords.Text),
                         New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction))
}
                    transactionLog.AppendLine("Executing INSERT INTO " & strTable)
                    For Each param As SqlParameter In communityHeaderParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(communityHeaderInsert, communityHeaderParameters, transaction) Then
                        Throw New Exception("Failed to insert new record.")
                    End If
                    Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @ID "
                    Dim docuCurrentNumberParameters As SqlParameter() = {
                New SqlParameter("@ID", 5),
                New SqlParameter("@currentnumber", doccurrentNumber)
                }
                    If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                        Throw New Exception("Failed")
                    End If
                Else

                    Dim customerUpdateQuery As String = "UPDATE Customer SET " &
                                    "[First Name] = @FirstName, " &
                                    "[Middle Name] = @MiddleName, " &
                                    "[Last Name] = @LastName, " &
                                    "[Civil Status] = @CivilStatus, " &
                                    "[Place of Birth] = @PlaceofBirth, " &
                                    "[Gender] = @Gender, " &
                                    "[Height] = @Height, " &
                                    "[Weight] = @Weight, " &
                                    "[Birthdate] = @BirthDate, " &
                                    "[Citizenship] = @Citizenship, " &
                                    "[ICR Number] = @ICRNo, " &
                                    "[Occupation] = @Occupation, " &
                                    "[Type] = @type, " &
                                    "[TIN] = @TIN, " &
                                    "[Modify By] = @ModifyBy, " &
                                    "[Modify Date] = GETDATE() " &
                                    "WHERE ID = @CustomerID"

                    Using customerCmd As New SqlCommand(customerUpdateQuery, connectionSQL, transaction)
                        customerCmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
                        customerCmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text)
                        customerCmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
                        customerCmd.Parameters.AddWithValue("@CivilStatus", varCivilStatus)
                        customerCmd.Parameters.AddWithValue("@PlaceofBirth", txtPlaceofBirth.Text)
                        customerCmd.Parameters.AddWithValue("@Gender", varSex)
                        customerCmd.Parameters.AddWithValue("@Height", numericHeight)
                        customerCmd.Parameters.AddWithValue("@Weight", If(String.IsNullOrWhiteSpace(txtWeight.Text), 0, Convert.ToDecimal(txtWeight.Text)))
                        customerCmd.Parameters.AddWithValue("@BirthDate", dtpBirthdate.Value)
                        customerCmd.Parameters.AddWithValue("@Citizenship", cbxCitizenship.Text)
                        customerCmd.Parameters.AddWithValue("@ICRNo", txtICRNo.Text)
                        customerCmd.Parameters.AddWithValue("@Occupation", txtProfession.Text)
                        customerCmd.Parameters.AddWithValue("@type", "Individual")
                        customerCmd.Parameters.AddWithValue("@TIN", varTIN)
                        customerCmd.Parameters.AddWithValue("@ModifyBy", strUser)
                        customerCmd.Parameters.AddWithValue("@CustomerID", customerID)

                        customerCmd.ExecuteNonQuery()
                    End Using

                    ' Update existing record - SET STATUS TO "POSTED"
                    refID = varLink
                    Dim customerName As String = txtFirstName.Text & " " & txtMiddleName.Text & " " & txtLastName.Text
                    Dim communityHeadUpdate As String = "UPDATE " & strTable & " SET " &
                                                 "[Document Type ID] = @DocumentTypeID, " &
                                                 "[Requested By] = @RequestBy, " &
                                                 "[Customer ID] = @CustomerID, " &
                                                 "[Customer Name] = @CustomerName, " &
                                                 "[Place Issued] = @PlaceIssued, " &
                                                 "[Invoice Date] = @InvoicedDate, " &
                                                 "TIN = @TIN, " &
                                                 "Total = @Total, " &
                                                 "[Amount Received] = @AmountReceived, " &
                                                 "Remarks = @Remarks, " &
                                                 "Status = @Status, " &
                                                 "Active = 1, " &
                                                 "[Modify By] = @CreatedBy, " &
                                                 "[Modify Date] = GETDATE(), " &
                                                 "[Business Earnings] = @BusinessEarning, " &
                                                   "[Occupation Earnings] = @OccupationEarning, " &
                                                     "[Income Property] =@IncomeProperty, " &
                                                       "[Business Tax Due] = @BusinessTaxDue, " &
                                                         "[Occupation Tax Due] = @OccupationTaxDue, " &
                                                           "[Property Tax Due] = @PropertyTaxDue, " &
                                                             "[Interest] = @Interest, " &
                                                               "[Additional Taxable] =  @AdditionalTaxable, " &
                                                               "[Additional Tax Due] =  @AdditionalTaxDue, " &
                                                               "[Basic Tax] =  @BasicTax, " &
                                                                 "[Year] = @Year, " &
                                                                        "Credit = @Credit, " &
                                                                           "Debit = @Debit, " &
                                                                            "[Amount in Words] = @AmountinWords, " &
                                                                             "[Approval Progress] = @ApprovalProgress, " &
                                                                             "[Approval Version] = @ApprovalVersion " &
                                                 "WHERE [ID] = @ID"

                    Dim communityHeaderParametersUpdate As SqlParameter() = {
                New SqlParameter("@DocumentTypeID", 5),
                New SqlParameter("@RequestBy", userEmployeeID),
                New SqlParameter("@CustomerID", customerID),
                New SqlParameter("@CustomerName", customerName),
                New SqlParameter("@PlaceIssued", txtMunicipality.Text),
                New SqlParameter("@InvoicedDate", dtpDateIssued.Value),
                New SqlParameter("@TIN", varTIN),
                New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
                New SqlParameter("@AmountReceived", Decimal.Parse(txtAmountPaid.Text)),
                New SqlParameter("@Remarks", txtRemarks.Text),
                New SqlParameter("@Status", "Posted"), ' SET STATUS TO "Posted"
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@Year", txtYear.Text),
                    New SqlParameter("@BusinessEarning", Decimal.Parse(txtInputOne.Text)),
                New SqlParameter("@OccupationEarning", Decimal.Parse(txtInputTwo.Text)),
                New SqlParameter("@IncomeProperty", Decimal.Parse(txtInputThree.Text)),
                New SqlParameter("@BusinessTaxDue", Decimal.Parse(txtOutputOne.Text)),
                New SqlParameter("@OccupationTaxDue", Decimal.Parse(txtOutputTwo.Text)),
                New SqlParameter("@PropertyTaxDue", Decimal.Parse(txtOutputThree.Text)),
                New SqlParameter("@Interest", Decimal.Parse(txtInterest.Text)),
                New SqlParameter("@AdditionalTaxable", Decimal.Parse(TextBox29.Text)),
                New SqlParameter("@AdditionalTaxDue", Decimal.Parse(txtAdditional.Text)),
                New SqlParameter("@BasicTax", Decimal.Parse(txtInputBasicTax.Text)),
                    New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
                New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
                                New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                                New SqlParameter("@ApprovalProgress", 100), ' SET TO 100% (FULLY APPROVED)
                                New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
                New SqlParameter("@AmountinWords", txtWords.Text)
            }
                    transactionLog.AppendLine("Executing update INTO " & strTable)
                    For Each param As SqlParameter In communityHeaderParametersUpdate
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(communityHeadUpdate, communityHeaderParametersUpdate, transaction) Then
                        Throw New Exception("Failed to update existing record.")
                    End If

                    ' Delete existing transaction items (if necessary)
                    Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
                    Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                    funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction)
                End If













                Dim deleteTransactionGeneralLedgerCommand As String = "DELETE FROM [General Ledger] WHERE [Link ID] = @LinkID"
                Dim deleteTransactionGeneralLedgerParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                funExecuteNoneQueryTransaction(deleteTransactionGeneralLedgerCommand, deleteTransactionGeneralLedgerParameters, transaction)



                For Each GeneralledgerRow As DataRow In dtGeneralLedgerDV.Rows
                    Dim glLinkID As String = GeneralledgerRow("Link ID").ToString()
                    Dim glFundID As String = GeneralledgerRow("Fund ID").ToString()
                    Dim glFundName As String = GeneralledgerRow("Fund Name").ToString()
                    Dim glItemName As String = GeneralledgerRow("Ledger Item").ToString()
                    Dim glAccountName As String = GeneralledgerRow("Account Name").ToString()
                    Dim glAccountCode As String = GeneralledgerRow("Account Code").ToString()
                    Dim glDebit As Decimal = GeneralledgerRow("Debit").ToString()
                    Dim glCredit As Decimal = GeneralledgerRow("Credit").ToString()

                    Dim insertGeneralLedgerCommand As String = "Insert Into [General Ledger] ([Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name], [Posting Period]) " &
                                                                        "Values (@LinkID, @FundID, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocuTypeName, GETDATE()) "

                    Dim insertGeneralLedgerParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", glLinkID),
                            New SqlParameter("@FundID", glFundID),
                            New SqlParameter("@FundName", glFundName),
                            New SqlParameter("@LedgerItem", glItemName),
                            New SqlParameter("@AccountName", glAccountName),
                            New SqlParameter("@AccountCode", glAccountCode),
                            New SqlParameter("@Debit", glDebit),
                            New SqlParameter("@Credit", glCredit),
                            New SqlParameter("@CreatedBy", strUser),
                                                    New SqlParameter("@DocuTypeName", "Community Tax")
                            }
                    transactionLog.AppendLine("Insert Into " & "General Ledger")
                    For Each param As SqlParameter In insertGeneralLedgerParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(insertGeneralLedgerCommand, insertGeneralLedgerParameters, transaction) Then
                        Throw New Exception("Error Critical: General Ledger Error Screenshot then Contact Support Provider")
                    End If
                Next












                ' Commit the transaction
                transaction.Commit()
                connectionSQL.Close()
                funAuditTrailPlus("Community Tax", "sorted in script", transactionLog.ToString(), "")
                subFormLoad()
                boolMake = False
                MessageBox.Show("Data Saved and Posted!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information) ' UPDATED MESSAGE
            End If
        Catch ex As Exception
            ' Rollback the transaction in case of error
            If transaction IsNot Nothing Then
                transaction.Rollback()
            End If
            MessageBox.Show("An error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the connection
            If connectionSQL.State = ConnectionState.Open Then
                connectionSQL.Close()
            End If
        End Try
    End Sub




    Private Function funGetIDt(strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long

        ' Split the concatenated value into separate parts
        Dim parts() As String = cbxParam.Text.Split(" "c)
        Dim firstName As String = If(parts.Length > 0, parts(0), String.Empty)
        Dim middleName As String = If(parts.Length > 1, parts(1), String.Empty)
        Dim lastName As String = If(parts.Length > 2, parts(2), String.Empty)

        ' Construct the SQL query to get the ID based on the split values
        Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([First Name] = @FirstName) AND ([Middle Name] = @MiddleName) AND ([Last Name] = @LastName)"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            cmd.Parameters.AddWithValue("@FirstName", firstName)
            cmd.Parameters.AddWithValue("@MiddleName", middleName)
            cmd.Parameters.AddWithValue("@LastName", lastName)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt64(0)
                Else
                    Throw New Exception("ID not found.")
                End If
            End Using
        End Using

    End Function


    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, transaction As SqlTransaction) As Long
        If boolDataGridViewCellClick Then
            Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE (LOWER([" & strDatabaseColumn & "]) LIKE '%' + LOWER(@ParamText) + '%')"
            Using cmd As New SqlCommand(query, transaction.Connection, transaction)
                cmd.Parameters.AddWithValue("@ParamText", "Community Tax")

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Return reader.GetInt64(0)
                    Else
                        Throw New Exception("ID not found.")
                    End If
                End Using
            End Using
        Else
            Return 0
        End If
    End Function
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            boolMake = True
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then

            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE " & strTable & " Set Status = Void, [Created Date] = GETDATE(), [Created By] = '" & strUser &
                                     "' WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                strSQL = strSQL + funAuditTrail(Me.Text, "Void", funReplace(strSQL), "")
                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)
                If boolExecuteNoneQuery Then
                    lngDataGridIndex = 0
                    subFormLoad()
                    MessageBox.Show("Deleted successfully!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Function funNumberofApproverperSequence(linkid As String) As Integer
        Try
            Dim query As String = "SELECT [ID] FROM [dbo].[Approvers] Where [Link ID] = " & linkid & " And [Approval Version] = " & varTransactionApprovalVersion & " "

            Dim dt As DataTable = funExecuteQueryImage(query)

            Return dt.Rows.Count
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Private Function funNumberofSequence() As Integer
        Try
            Dim query As String =
"SELECT a.ID FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID WHERE a.Active = 1 AND 
LOWER(b.[Name]) LIKE '%Community Tax' And a.[Version] = " & varTransactionApprovalVersion & ""


            Dim dt As DataTable = funExecuteQueryImage(query)

            Return dt.Rows.Count

        Catch ex As Exception
            Return 0
        End Try
    End Function
    Private Function funNumberofApprovedperSequence(linkid As String, sequenceOrder As Integer, invoiceLink As String) As Integer
        sequenceOrder -= 1
        Try
            Dim query As String = "Select ID From [Approval Audit] Where [Link ID] = " & linkid & " AND [Sequence Order] = " & sequenceOrder & " AND [Invoice Link] = " & invoiceLink & " AND [Approval Version] = " & varTransactionApprovalVersion & " "
            Dim dt As DataTable = funExecuteQueryImage(query)

            Return dt.Rows.Count
        Catch ex As Exception
            Return 0
        End Try

    End Function
    Private Function funListedAsApproved(linkid As String) As Boolean
        Dim query As String = "SELECT COUNT(*) AS SequenceCount FROM [Approval Audit] WHERE [Link ID] = @LinkID AND [Position or Employee ID] = @EmployeeID AND [Invoice Link] = " & varLinkID & " AND [Approval Version] = " & varTransactionApprovalVersion & " "
        Dim parameters As SqlParameter() = {
        New SqlParameter("@LinkID", linkid),
        New SqlParameter("@EmployeeID", userEmployeeID)
    }

        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

        If dt.Rows.Count > 0 AndAlso Convert.ToInt32(dt.Rows(0)("SequenceCount")) > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Function funListedAsApprover(linkid As String) As Boolean
        Dim query As String = "SELECT [Position or Employee],[Position or Employee ID],[Amount From],[Amount To]
  FROM [dbo].[Approvers] Where [Link ID] = " & linkid & " And [Approval Version] = " & varTransactionApprovalVersion & " "
        Dim dtapproverlist As DataTable = funExecuteQueryImage(query)
        Dim condition As Integer
        For Each row As DataRow In dtapproverlist.Rows


            Dim positionEmployee As String = row("Position Or Employee")
            Dim positionEmployeeID As Integer = row("Position or Employee ID")
            Dim amountFrom As Decimal = row("Amount From")
            Dim amountTo As Decimal = row("Amount To")


            If (positionEmployee = "Position" AndAlso positionEmployeeID = userPositionID) OrElse (positionEmployee = "Employee" AndAlso positionEmployeeID = userEmployeeID) Then
                If amountFrom <= varTotal And varTotal <= amountTo Then
                    condition = +1
                Else

                End If
            Else

            End If
        Next
        If condition > 0 Then
            Return True
        Else
            Return False

        End If

    End Function
    Private Function getLatestApprovalVersion(transaction As SqlTransaction)
        Dim query As String = "Select MAX(a.[Version]) As [Latest Version] From [Approval Matrix] As a " &
                              "Inner Join [Document Type] As b On a.[Document Type ID] = b.ID " &
                              "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Community Tax%'"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt32(0)
                Else
                    Throw New Exception("Approval Error: Please verify if an approval for 'Community Tax' exists. If none, please add the necessary approval. If the issue persists, contact your system administrator or support provider.")
                End If
            End Using
        End Using
    End Function
    Private Sub subApproval()
        ' Get required approval conditions

        Dim normalizedApprovalText As String = approvalText.Split(" "c)(0).Trim()
        Dim query As String = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
        "FROM [Approval Matrix] AS a " &
        "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Community Tax' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion"

        Dim parameters() As SqlParameter = {
        New SqlParameter("@condition", normalizedApprovalText),
          New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
    }

        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

        If dt.Rows.Count = 0 Then Exit Sub ' Early exit if no data is found

        varApprovalLink = dt(0)("Link ID").ToString()
        Dim approvalMode As String = dt(0)("All Or Majority").ToString()
        Dim approvalRequired As Integer = CInt(dt(0)("Number of Approver"))
        'Get if status is Posted or not
        If varStatus <> "Posted" Then
            'Approval Mode if all the listed approver per sequence needs to approve the item before posting or going to next sequence
            If approvalMode = "All" Then

                'Compare the number of sequence needed per item to the progress of the sequence per item: if this is the last sequence of the progress
                If funNumberofSequence() = approvalProgress Then
                    If funNumberofApproverperSequence(varApprovalLink) <= funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        HideApprovalButtons()
                    ElseIf funNumberofApproverperSequence(varApprovalLink) - 1 = funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then

                                btnApprove.Text = "Post"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    ElseIf funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then

                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If

                        Else
                            HideApprovalButtons()
                        End If
                    End If
                    'Compare the number of sequence needed per item to the progress of the sequence per item: sequence before the last
                ElseIf funNumberofSequence() > approvalProgress Then
                    If funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    End If
                End If
                'Approval Mode if only required number of approver sequence is needed before posting or going to next sequence
            ElseIf approvalMode = "Majority" Then
                If funNumberofSequence() = approvalProgress Then
                    If funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) = approvalRequired Then
                        HideApprovalButtons()
                    ElseIf approvalRequired - 1 = funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Post"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    ElseIf approvalRequired > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    End If
                ElseIf funNumberofSequence() > approvalProgress Then
                    If funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    End If
                End If
                'Else if the status is not posted
            Else
                HideApprovalButtons()
            End If
        End If
    End Sub
    Private Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
        Dim reasonForRejection As String = String.Empty
        Dim transactionLog As New StringBuilder()
        Try
            If dgList.CurrentCell Is Nothing Then
                MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If


            If MessageBox.Show("Are you sure you want to reject this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                reasonForRejection = InputBox("Please provide a reason for rejection:", "Rejection Reason")
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

                Try
                    Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
                                  "[Status] = @Status, " &
                                  "[Approval Progress] = @ApprovalProgress " &
                                  "WHERE [ID] = @ID"

                    Dim apArUpdateParameters As SqlParameter() = {
    New SqlParameter("@Status", "Rejected"),
    New SqlParameter("@ApprovalProgress", 0),
    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
}
                    transactionLog.AppendLine("UPDATE " & "Transaction Table")
                    For Each param As SqlParameter In apArUpdateParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                        Throw New Exception("Failed to update [Transaction Table] table.")
                    End If
                    Dim approvalAuditCommand As String = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Rejection Date],[Remarks],[Created By],[Created Date], [Approval Version]) " &
                                   "VALUES (@LinkID, @InvoiceLink, GETDATE(), @Remarks, @CreatedBy, GETDATE(), @ApprovalVersion)"

                    Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
              New SqlParameter("@InvoiceLink", varLinkID),
                New SqlParameter("@Remarks", reasonForRejection),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
            }
                    transactionLog.AppendLine("INSERT INTO " & "Approval Audit")
                    For Each param As SqlParameter In approvalAuditParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                        Throw New Exception("Failed to update [Approval Audit] table.")
                    End If

                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    funAuditTrailPlus("Disbursement Voucher", "sorted in script", transactionLog.ToString(), "")
                    subFormLoad()
                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    connectionSQL.Close()
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
        End Try
    End Sub


    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        numberofApproverperSequence = (funNumberofApproverperSequence(varApprovalLink) - 1) - funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID)
        Dim transactionLog As New StringBuilder()

        If dgList.CurrentCell Is Nothing Then
            MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Are you sure you want to Approve this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            connectionSQL.Open()

            Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

            Dim postingDate As DateTime = DateTime.Now

            Try
                Dim apArUpdateCommand As String
                Dim approvalAuditCommand As String

                If btnApprove.Text = "Post" Then

                    Dim inputForm As New frmPostingPeriod()
                    If inputForm.ShowDialog() = DialogResult.OK Then
                        postingDate = inputForm.PostingDateValue

                        apArUpdateCommand = "UPDATE [Transaction Table] SET [Posting Date] = @postingDate, " &
                                    "[Approval Progress] = @DocumentType, Status = 'Posted' " &
                                    "WHERE ID = @ID"

                        For Each GeneralledgerRow As DataRow In dtGeneralLedgerDV.Rows
                            Dim glLinkID As String = GeneralledgerRow("Link ID").ToString()
                            Dim glFundID As String = GeneralledgerRow("Fund ID").ToString()
                            Dim glFundName As String = GeneralledgerRow("Fund Name").ToString()
                            Dim glItemName As String = GeneralledgerRow("Ledger Item").ToString()
                            Dim glAccountName As String = GeneralledgerRow("Account Name").ToString()
                            Dim glAccountCode As String = GeneralledgerRow("Account Code").ToString()
                            Dim glDebit As Decimal = GeneralledgerRow("Debit").ToString()
                            Dim glCredit As Decimal = GeneralledgerRow("Credit").ToString()

                            Dim insertGeneralLedgerCommand As String = "Insert Into [General Ledger] ([Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name], [Posting Period]) " &
                                                                        "Values (@LinkID, @FundID, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocuTypeName, @postingPeriod) "

                            Dim insertGeneralLedgerParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", glLinkID),
                            New SqlParameter("@FundID", glFundID),
                            New SqlParameter("@FundName", glFundName),
                            New SqlParameter("@LedgerItem", glItemName),
                            New SqlParameter("@AccountName", glAccountName),
                            New SqlParameter("@AccountCode", glAccountCode),
                            New SqlParameter("@Debit", glDebit),
                            New SqlParameter("@Credit", glCredit),
                            New SqlParameter("@CreatedBy", strUser),
                                                    New SqlParameter("@DocuTypeName", "Community Tax"),
    New SqlParameter("@postingPeriod", postingDate)
                            }
                            transactionLog.AppendLine("Insert Into " & "General Ledger")
                            For Each param As SqlParameter In insertGeneralLedgerParameters
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next
                            If Not funExecuteNoneQueryTransaction(insertGeneralLedgerCommand, insertGeneralLedgerParameters, transaction) Then
                                Throw New Exception("Error Critical: General Ledger Error Screenshot then Contact Support Provider")
                            End If
                        Next
                    Else
                        Exit Sub
                    End If
                ElseIf btnApprove.Text = "Approve" Then
                    If numberofApproverperSequence = 0 Then

                    Else

                    End If

                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                    "[Approval Progress] = @DocumentType " &
                                    "WHERE ID = @ID"
                End If

                Dim apArUpdateParameters As SqlParameter() = {
                New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                New SqlParameter("@DocumentType", approvalProgress),
                    New SqlParameter("@postingDate", postingDate)
            }
                transactionLog.AppendLine("Update Into " & "Transaction Table")
                For Each param As SqlParameter In apArUpdateParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                    Throw New Exception("Failed to update [Transaction Table] table.")
                End If

                approvalAuditCommand = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Position or Employee],[Position or Employee ID], " &
                                   "[Sequence Order],[Approval Order],[Approval Date],[Rejection Date],[Remarks],[Created By],[Created Date], [Approval Version]) " &
                                   "VALUES (@LinkID, @InvoiceLink, @PositionEmployee, @PositionEmployeeID, @SequenceOrder, @ApprovalOrder, GETDATE(), NULL, NULL, @CreatedBy, GETDATE(), @ApprovalVersion)"

                Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
                New SqlParameter("@InvoiceLink", varLinkID),
                New SqlParameter("@PositionEmployee", "Employee"),
                New SqlParameter("@PositionEmployeeID", userEmployeeID),
                New SqlParameter("@SequenceOrder", approvalOrder),
                New SqlParameter("@ApprovalOrder", numberofApproverperSequence),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
            }
                transactionLog.AppendLine("Insert Into " & "Approval Audit")
                For Each param As SqlParameter In approvalAuditParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                    Throw New Exception("Failed to update [Approval Audit] table.")
                End If

                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()
                funAuditTrailPlus("Community Tax", "sorted in script", transactionLog.ToString(), "")
                subFormLoad()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                connectionSQL.Close()
            End Try
        End If
    End Sub

    Private Sub HideApprovalButtons()
        btnApprove.Visible = False
        btnReject.Visible = False
    End Sub
    Private Sub ShowApprovalButtons()
        btnApprove.Visible = True
        btnReject.Visible = True
    End Sub
    Public Sub subTriggerButtonPrint(dgv As DataGridView)


        If dgv.SelectedRows.Count > 0 Then
            ' Get the selected row
            Dim selectedRow As DataGridViewRow = dgv.SelectedRows(0)
            ' Get the value from the "Name" column
            PrintThe = selectedRow.Cells("Link ID").Value.ToString()
            ' Display the value in a message box or use it as needed
        Else
            MessageBox.Show("Please select a row first.")
        End If


        Dim strStoredProcedure() As String = {"SP_CommunityTaxIndividual"}
        Dim strSqlParameter() As String = {"@LinkID"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"CommunityTaxIndividual.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "Community Tax Certificate - Individual")

    End Sub
    Private Sub subPrint(strStoredProcedure() As String, strSqlParameter() As String, strDataType() As String, strDataValue() As String, strReport() As String, strFormText As String)
        Try

            Dim connection As SqlConnection = New SqlConnection(strConnection)

            Dim CommandSQL As New SqlCommand
            CommandSQL.Connection = connection
            CommandSQL.CommandText = strStoredProcedure(0)
            CommandSQL.CommandType = CommandType.StoredProcedure

            Dim SqlParam As SqlParameter
            Dim solutionPath As String = GetSolutionDirectory()

            For x = 0 To strSqlParameter.Length - 1
                Select Case strDataType(x)
                    Case "BigInt"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.BigInt)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDbl(strDataValue(x))

                    Case "Int"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Int)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CInt(strDataValue(x))

                    Case "Date"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Date)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDate(strDataValue(x))

                    Case "DateTime"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.DateTime)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDate(strDataValue(x))

                    Case "Boolean"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Bit)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CBool(strDataValue(x))

                    Case "UniqueIdentifier"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.UniqueIdentifier)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = Guid.Parse(strDataValue(x))

                    Case "Decimal"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Decimal)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDec(strDataValue(x))

                    Case "Numeric"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Decimal)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDec(strDataValue(x))

                    Case "VarChar"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.VarChar)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = strDataValue(x)

                    Case "NVarChar"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.NVarChar)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = strDataValue(x)
                End Select

            Next

            Dim MyDA As New SqlDataAdapter
            MyDA.SelectCommand = CommandSQL

            Dim MyDataTable As New DataTable
            MyDA.Fill(MyDataTable)

            Dim rptDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            rptDocument.Load(Application.StartupPath & "\Reports\" & strReport(0))
            rptDocument.SetDatabaseLogon(strSqlUser, strSqlPassword, strSqlServer, strSqlDatabase)
            rptDocument.SetDataSource(MyDataTable)


            Dim parameterFields As New ParameterFields()
            Dim parameterField As New ParameterField()
            Dim parameterDiscreteValue As New ParameterDiscreteValue()

            'parameterField.ParameterFieldName = "My Parameter"

            '' Assign parameter value
            'parameterDiscreteValue.Value = strParam
            'parameterField.CurrentValues.Add(parameterDiscreteValue)

            '' Add the parameter to the parameter fields collection
            'parameterFields.Add(parameterField)

            '' Assign the parameter fields collection to the CrystalReportViewer
            'frmReport.CrystalReportViewer1.ParameterFieldInfo = parameterFields

            'If strStoredProcedure.Length > 1 Then
            '    For x = 1 To strStoredProcedure.Length - 1
            '        rptDocument.Subreports.Item(strReport(x)).SetDataSource(funSubReportSP(strStoredProcedure(x)))
            '    Next
            'End If

            frmReport.CrystalReportViewer1.ReportSource = rptDocument
            frmReport.CrystalReportViewer1.Refresh()
            frmReport.Text = strFormText
            frmReport.ShowDialog()
            frmReport.CrystalReportViewer1.ShowPrintButton = True
            frmReport.CrystalReportViewer1.ShowExportButton = True
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

    Private Sub subSearch()
        Dim searchQuery As String = txtSearch.Text.Trim()

        searchQuery = searchQuery.Replace("[", "[[]").Replace("]", "[]]")

        Dim filter As String = String.Format(
        "[Customer Name] LIKE '%{0}%' OR " &
        "[Employee] LIKE '%{0}%' OR " &
        "[Status] LIKE '%{0}%'",
        searchQuery
    )

        If dgList.DataSource Is Nothing OrElse Not TypeOf dgList.DataSource Is DataTable Then
            MessageBox.Show("No data source found for the DataGridView.")
            Return
        End If

        Dim dataTable As DataTable = TryCast(dgList.DataSource, DataTable)
        If dataTable IsNot Nothing Then
            dataTable.DefaultView.RowFilter = filter
        End If

    End Sub


End Class