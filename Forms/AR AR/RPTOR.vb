Imports GemBox.Pdf.Objects
Imports System.Data.Common
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices.WindowsRuntime
Imports System.Xml.Serialization

Public Class RPTOR
    Dim strSQL As String
    Dim dt As DataTable
    Dim dtListofAllProperty As DataTable
    Dim dtTransaction As DataTable
    Dim Sum_of_table_A As Decimal
    Dim Sum_of_table_B As Decimal
    Dim boolAdd As Boolean
    Dim lngAccessID As Long = 43
    Public Property Navigation_Status As String

    Private Sub RPTOR_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillComboBox_WithCondition(cbxPrevious, "", "General Revision Date(Year)", "[General Revision]", "Where [General Revision Date(Year)] <" & funGetServerDateTime().ToString("yyyy") & " ")
        txtGRPresent.Text = funGetServerDateTime().ToString("yyyy")
        FillComboBoxDistinct(cbxOwner, "Owner ID", "Property Tax Declaration")
        FillComboBoxByQuery(cbxReciever, "COALESCE(Customer.[First Name]+', '+Customer.[Middle Name]+', '+Customer.[Last Name] , Customer.Name) As", "Full Name", "[Customer]")
        FillComboBox_WithCondition(cbxReciever, "Customer.[First Name]+', '+Customer.[Middle Name]+', '+Customer.[Last Name] As", "Full Name", "[Customer]", "Where Type = 'Individual'")
        FillComboBox(cbxGR, "General Revision Date(Year)", "General Revision")
        cbxGR.Text = funGetServerDateTime().ToString("yyyy")
        Load_PresentColumns(dgvPresent)
        Load_Columns(dgvPreviousPayment)
        txtRemainingBalance.Text = 0
        txtAdvance.Text = 0
        txtAdvanceYear.Text = funGetServerDateTime().ToString("yyyy")
        Load_dgvTransactionList()
        SubChangeShowedBtn("Default")
        Me.KeyPreview = True
        dgvTransactionList.ClearSelection()
    End Sub
    Private Sub FillComboBox(ByRef combobox As ComboBox, columnName As String, tableName As String)
        strSQL = "
                 Select [" & columnName & "]
                 From [" & tableName & "]
                 "
        dt = funExecuteQuery(strSQL)
        If dt.Rows.Count > -1 Then
            For Each row As DataRow In dt.Rows
                combobox.Items.Add(row(columnName).ToString())
            Next
        End If
    End Sub
    Private Sub FillComboBoxByQuery(ByRef combobox As ComboBox, query As String, columnName As String, tableName As String)
        strSQL = "
                 Select " & query & " [" & columnName & "]
                 From " & tableName & "
                 "
        dt = funExecuteQuery(strSQL)
        If dt.Rows.Count > -1 Then
            For Each row As DataRow In dt.Rows
                combobox.Items.Add(row(columnName).ToString())
            Next
        End If
    End Sub
    Private Sub FillComboBoxDistinct(ByRef combobox As ComboBox, columnName As String, tableName As String)
        strSQL = "
                 Select DISTINCT [" & columnName & "]
                 From [" & tableName & "]
                 "
        dt = funExecuteQuery(strSQL)
        If dt.Rows.Count > -1 Then
            For Each row As DataRow In dt.Rows
                combobox.Items.Add(row(columnName).ToString())
            Next
        End If
    End Sub
    Private Sub FillComboBox_WithCondition(ByRef combobox As ComboBox, query As String, columnName As String, tableName As String, strCondition As String)
        combobox.Items.Clear()
        strSQL = "
                 Select " & query & " [" & columnName & "]
                 From " & tableName & "
                 " & strCondition & "
                 "
        dt = funExecuteQuery(strSQL)
        If Not dt Is Nothing Then
            If dt.Rows.Count > -1 Then
                For Each row As DataRow In dt.Rows
                    combobox.Items.Add(row(columnName).ToString())
                Next
            End If
        End If
    End Sub
    Private Sub SaveFile()
        btnSave.PerformClick()
        MessageBox.Show("Ctrl+S Pressed! Performing Save Action...")
        ' Add your save logic here
    End Sub
    'Private Sub LoaddgvPaymentColumns()
    '    If dgvPayments.Columns IsNot Nothing Then
    '        dgvPayments.Columns.Add("Created Date", "Created Date")
    '        dgvPayments.Columns.Add("Amount Received", "Amount Received")
    '    End If
    'End Sub


    Private Sub SubChangeShowedBtn(Show As String)
        Navigation_Status = Show
        Select Case Show
            Case "Default"
                SubTriggerBtn(True, False, False, False, False, False, True, False, True)
            Case "Default2"
                SubTriggerBtn(True, True, True, False, False, False, True, False, True)
            Case "Editing"
                SubTriggerBtn(False, False, False, False, True, True, True, True, True)
            Case "Adding"
                SubTriggerBtn(False, False, False, False, True, True, True, True, True)
        End Select
    End Sub

    Private Shared Function ConvertAmountToWords(a As Decimal)
        Dim amountPaid As Decimal
        Dim LabelText As String
        If Decimal.TryParse(a, amountPaid) Then
            LabelText = NumberToWords(amountPaid)
            Return LabelText
        Else
            LabelText = String.Empty
            Return LabelText
        End If
    End Function
    Private Shared Function NumberToWords(amount As Decimal) As String

        Dim integerPart As Integer = Math.Floor(amount)
        Dim decimalPart As Integer = Math.Round((amount - integerPart) * 100)


        Dim words As String = ConvertIntegerToWords(integerPart) & " pesos"


        If decimalPart > 0 Then
            words &= " and " & ConvertIntegerToWords(decimalPart) & " centavos"
        End If

        Return words
    End Function
    Private Shared Function ConvertIntegerToWords(number As Integer) As String
        Dim words As String = String.Empty

        If number = 0 Then
            Return "zero"
        End If

        If number < 0 Then
            Return "minus " & ConvertIntegerToWords(Math.Abs(number))
        End If

        Dim unitsMap() As String = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"}
        Dim tensMap() As String = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"}


        If (number \ 1000000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000000) & " million "
            number = number Mod 1000000000
        End If

        If (number \ 1000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000) & " thousand "
            number = number Mod 1000
        End If

        If (number \ 100) > 0 Then
            words &= ConvertIntegerToWords(number \ 100) & " hundred "
            number = number Mod 100
        End If



        If number > 0 Then
            If words <> String.Empty Then
                words &= "and "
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
    Private Sub SubTriggerBtn(Add As Boolean, AddPayment As Boolean, Edit As Boolean, Delete As Boolean, Save As Boolean, Cancel As Boolean, headers As Boolean, Inputs As Boolean, GR As Boolean)
        btnAdd.Enabled = Add
        btnAddPayment.Enabled = AddPayment
        btnEdit.Enabled = Edit
        btnSave.Enabled = Save
        btnCancel.Enabled = Cancel
        header.Enabled = headers
        grpPresent.Enabled = Inputs
        grpPrevious.Enabled = Inputs
        grpPresent.Enabled = Inputs
        footer.Enabled = headers

    End Sub
    Private Sub Load_dgvTransactionList()
        strSQL = "
                    Select DISTINCT Status,[Customer Name],[T.D.No.]
                    FROM [Transaction Table]
                    WHERE [Ap AR] = 'RPT'
                    "
        dtListofAllProperty = funExecuteQuery(strSQL)
        dgvTransactionList.DataSource = dtListofAllProperty
        dgvTransactionList.Columns("Status").Visible = False
    End Sub

    Private Sub Load_Columns(DataGridview As DataGridView)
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
    Private Sub Load_PresentColumns(DataGridview As DataGridView)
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
            DataGridview.Columns.Add("Total", "Total")
            DataGridview.Columns.Add("Remaining Balance", "Remaining Balance") '14
        End If
    End Sub
    Private Sub btnAddPresentList_Click(sender As Object, e As EventArgs) Handles btnAddPresentList.Click
        Try
            strSQL = "
                    Select [Owner ID],[Owner Address],[Block Number],[Lot Number] , [T.D.No.],[General Revision]
                    FROM [Property Tax Declaration]
                    WHERE [T.D.No.] = " & cbxTDNumber.Text & " and [General Revision] = " & funGetServerDateTime().ToString("yyyy") & "
                 "
            Dim dtDetails As DataTable = funExecuteQuery(strSQL)
            Dim row As DataRow = dtDetails.Rows(0)
            dgvPreviousPayment.Rows.Add(row("Owner ID"),
                                             row("Owner Address"),
                                             row("Lot Number"),
                                             row("Block Number"),
                                             row("T.D.No."),
                                        txtLandValuesPrevious.Text,
                                        txtTotalAssessedValuePrevious.Text, 'Payment
                                        txtImprovementPrevious.Text, 'DueDate
                                        txtTotalDuedatePrevious.Text,
                                        0,
                                        txtPaymentPrevious.Text,
                                        txtPenaltyRatePrevious.Text,
                                        txtTotalPrevious.Text)
            Dim GrandTotal As Decimal = 0
            For i = 0 To dgvPreviousPayment.RowCount - 1
                GrandTotal = Math.Round(GrandTotal + dgvPreviousPayment.Rows(i).Cells("Total").Value)
            Next
            Dim totalPrevious As Decimal = If(Decimal.TryParse(txtTotalPrevious.Text, totalPrevious), totalPrevious, 0)
            Dim remainingBalance As Decimal = If(Decimal.TryParse(txtRemainingBalance.Text, remainingBalance), remainingBalance, 0)
            txtRemainingBalance.Text = Math.Round(remainingBalance + totalPrevious)
            Sum_of_table_A = Math.Round(Sum_of_table_A + totalPrevious)

        Catch ex As Exception
            MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Clear_previous()
    End Sub

    Private Sub btnAddPresent_Click(sender As Object, e As EventArgs) Handles btnAddPresent.Click
        Dim Install, Full As Decimal
        If dgvPresent.RowCount > 0 Then
            If Not dgvPresent.Rows(dgvPresent.RowCount - 1).Cells("Remaining Balance").Value < 1 Then
                If rdbFull.Checked = True Then
                    Full = txtPaymentPresent.Text
                    Install = 0
                Else
                    Full = 0
                    Install = txtPaymentPresent.Text
                End If
                strSQL = "
                    Select [Owner ID],[Owner Address],[Block Number],[Lot Number] , [T.D.No.],[General Revision]
                    FROM [Property Tax Declaration]
                    WHERE [T.D.No.] = " & cbxTDNumber.Text & " and [General Revision] = " & funGetServerDateTime().ToString("yyyy") & "
                 "
                Dim dtDetails As DataTable = funExecuteQuery(strSQL)
                Dim row As DataRow = dtDetails.Rows(0)
                dgvPresent.Rows.Add(row("Owner ID"),
                                                 row("Owner Address"),
                                                 row("Lot Number"),
                                                 row("Block Number"),
                                                 row("T.D.No."),
                                            txtLandValuesPresent.Text,
                                            txtImprovementPresent.Text,
                                            txtTotalAssessmentValuePresent.Text,
                                            txtDueDatePresent.Text,
                                            Install,
                                            Full,
                                            txtPenaltyRatePresent.Text,
                                            txtDiscountPresent.Text,
                                            txtTotalPresent.Text,
                                            txtRemainingBalancePresent.Text)
                Dim GrandTotal As Decimal = 0
                For i = 0 To dgvPresent.RowCount - 1
                    GrandTotal = Math.Round(GrandTotal + dgvPresent.Rows(i).Cells("Total").Value)
                Next
                Dim totalPresent As Decimal = If(Decimal.TryParse(txtTotalPresent.Text, totalPresent), totalPresent, 0)
                Dim remainingBalance As Decimal = If(Decimal.TryParse(txtRemainingBalance.Text, remainingBalance), remainingBalance, 0)
                txtRemainingBalance.Text = Math.Round(remainingBalance + totalPresent)
                Sum_of_table_B = Math.Round(Sum_of_table_B + totalPresent)
                Clear_present()
            Else
                MessageBox.Show("Property is already paid")
            End If
        Else
            If rdbFull.Checked = True Then
                Full = txtPaymentPresent.Text
                Install = 0
            Else
                Full = 0
                Install = txtPaymentPresent.Text
            End If
            strSQL = "
                    Select [Owner ID],[Owner Address],[Block Number],[Lot Number] , [T.D.No.],[General Revision]
                    FROM [Property Tax Declaration]
                    WHERE [T.D.No.] = " & cbxTDNumber.Text & " and [General Revision] = " & funGetServerDateTime().ToString("yyyy") & "
                 "
            Dim dtDetails As DataTable = funExecuteQuery(strSQL)
            Dim row As DataRow = dtDetails.Rows(0)
            dgvPresent.Rows.Add(row("Owner ID"),
                                             row("Owner Address"),
                                             row("Lot Number"),
                                             row("Block Number"),
                                             row("T.D.No."),
                                        txtLandValuesPresent.Text,
                                        txtImprovementPresent.Text,
                                        txtTotalAssessmentValuePresent.Text,
                                        txtDueDatePresent.Text,
                                        Install,
                                        Full,
                                        txtPenaltyValuePresent.Text,
                                        txtDiscountPresent.Text,
                                        txtTotalPresent.Text,
                                        txtRemainingBalancePresent.Text)
            Dim GrandTotal As Decimal = 0
            For i = 0 To dgvPresent.RowCount - 1
                GrandTotal = GrandTotal + dgvPresent.Rows(i).Cells("Total").Value
            Next
            Sum_of_table_B = 0
            Sum_of_table_B = GrandTotal

            Clear_present()
        End If
    End Sub


    Private Sub Clear_previous()
        txtLandValuesPrevious.Text = 0
        txtImprovementPrevious.Text = 0
        txtTotalAssessedValuePrevious.Text = 0
        cbxPrevious.Text = ""
        txtTotalPrevious.Text = 0
        txtTotalDuedatePrevious.Text = 0
        txtPaymentPrevious.Text = 0
        txtPenaltyRatePrevious.Text = 0
        txtPenaltyValuePrevious.Text = 0
    End Sub
    Private Sub Clear_present()
        txtLandValuesPresent.Text = 0
        txtImprovementPresent.Text = 0
        txtTotalAssessmentValuePresent.Text = 0
        txtGRPresent.Text = ""
        txtTotalPresent.Text = 0
        txtDueDatePresent.Text = 0
        txtPaymentPresent.Text = 0
        txtPenaltyRatePresent.Text = 0
    End Sub

    Private Function funGetFundsID(Name)
        strSQL = "SELECT ID FROM Funds WHERE Name = " & Name & ""
        dt = funExecuteQuery(strSQL)
        Return dt(0)(0)
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim CurrentDate As Date = funGetServerDateTime()
        Dim Paid As Boolean
        If txtRemainingBalance.Text = 0 Then
            Paid = True
        Else
            Paid = False
        End If
        Dim Link_ID As Int64 = 0
        If dgvTransactionList.SelectedRows.Count > 0 Then
            Link_ID = GetLinkID()
        End If
        Dim FundID As Integer
        If rdbBasicFund.Checked = True Then
            FundID = funGetFundsID("General Fund")
        ElseIf rdbSpecialEdicationFund.Checked = True Then
            FundID = funGetFundsID("Special Education Fund")
        End If



        If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then


            connectionSQL.Open()

            Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()
            Dim refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")
            If Navigation_Status = "Adding" Then
                Dim apArInsertCommand As String = "INSERT INTO [Transaction Table]
                                              ([Customer Name],
                                              [Municipality],
                                              [Link ID],
                                              [Status],
                                              [Ap AR],
                                              [Previous Payment],
                                              [Amount in Words],
                                              [Amount Received],
                                              [Remaining Balance],
                                              [Check Number],
                                              [T.D.No.],
                                              [Created by],
                                              [Created Date],
                                              Paid,
                                              [Advanced Year],  
                                              [Advance Funds],
                                              [Funds ID],
                                              [Received From],
                                              [General Revision],
                                              Active)  
                                       VALUES (@Owner,
                                               @Municipality,
                                               @LinkID,
                                               @Status,
                                               @APAR,
                                               @PrevPayment,
                                               @AmountToWords,
                                               @AmountReceived,
                                               @RemainingBalance,
                                               @CheckNumber,
                                               @TDNo,
                                               @Createdby,
                                               @CreatedDate,
                                               @Paid,
                                               @AdvanceYear,
                                               @AdvanceFund,
                                               @FundsID,
                                               @Receiver,
                                               @GR,
                                               @Active)"
                Dim apArParameters As SqlParameter() = {
                 New SqlParameter("@Owner", cbxOwner.Text),
                 New SqlParameter("@Municipality", txtMunicipality.Text),
                 New SqlParameter("@LinkID", refID),
                 New SqlParameter("@Status", "Requested"),
                 New SqlParameter("@APAR", "RPT"),
                 New SqlParameter("@PrevPayment", 0),
                 New SqlParameter("@AmountToWords", txtAmountInWords.Text),
                 New SqlParameter("@AmountReceived", txtAmountReceived.Text),
                 New SqlParameter("@RemainingBalance", txtRemainingBalance.Text),
                 New SqlParameter("@CheckNumber", txtCheckNumber.Text),
                 New SqlParameter("@TDNo", cbxTDNumber.Text),
                 New SqlParameter("@Createdby", strUser),
                 New SqlParameter("@CreatedDate", CurrentDate),
                 New SqlParameter("@Paid", Paid),
                 New SqlParameter("@AdvanceFund", txtAdvance.Text),
                 New SqlParameter("@FundsID", FundID),
                 New SqlParameter("@AdvanceYear", txtAdvanceYear.Text),
                 New SqlParameter("@Receiver", cbxReciever.Text),
                 New SqlParameter("@GR", CurrentDate.ToString("yyyy")),
                 New SqlParameter("@Active", 1)}

                If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                    Throw New Exception("Failed to insert into [Transaction Table] table.")
                End If


                If dgvPreviousPayment.RowCount = 0 Then
                Else
                    Try
                        For i = 0 To dgvPreviousPayment.Rows.Count - 1
                            Dim InsertCommand3 As String = "INSERT INTO [Transaction Property]
                                              ([Owner]
                                              ,[Link ID]
                                              ,[Location]
                                              ,[Lot]
                                              ,[Block]
                                              ,[T.D.No.]
                                              ,[Land Price]
                                              ,[Improvement Price]
                                              ,[Total Assessed Value]
                                              ,[Tax Due]
                                              ,[Installment Payment]
                                              ,[Full Payment]
                                              ,[Penalty]
                                              ,[Total]
                                              ,Present
                                              ,[Requested By]
                                              ,[Created Date]
                                              ,[Created By])  
                                       VALUES (@Owner
                                               ,@LinkID
                                               ,@Location
                                               ,@Lot
                                               ,@Block
                                               ,@TDNo
                                               ,@LandPrice
                                               ,@ImprovementPrice
                                               ,@TotalAssessedValue
                                               ,@TaxDue
                                               ,@InstallmentPayment
                                               ,@FullPayment
                                               ,@Penalty
                                               ,@Total
                                               ,@Present
                                               ,@RequestedBy
                                               ,@CreatedDate
                                               ,@CreatedBy);"
                            Dim Parameters3 As SqlParameter() = {
                            New SqlParameter("@Owner", cbxOwner.Text),
                            New SqlParameter("@LinkID", refID),
                            New SqlParameter("@Location", txtAddress.Text),
                            New SqlParameter("@Lot", txtLot.Text),
                            New SqlParameter("@Block", txtBlock.Text),
                            New SqlParameter("@TDNo", cbxTDNumber.Text),
                            New SqlParameter("@LandPrice", dgvPreviousPayment.Rows(i).Cells("land").Value),
                            New SqlParameter("@ImprovementPrice", dgvPreviousPayment.Rows(i).Cells("improvement").Value),
                            New SqlParameter("@TotalAssessedValue", dgvPreviousPayment.Rows(i).Cells("TotalAssessedValue").Value),
                            New SqlParameter("@TaxDue", dgvPreviousPayment.Rows(i).Cells("Tax Due").Value),
                            New SqlParameter("@InstallmentPayment", dgvPreviousPayment.Rows(i).Cells("Payment").Value),
                            New SqlParameter("@FullPayment", dgvPreviousPayment.Rows(i).Cells("Full Payment").Value),
                            New SqlParameter("@Penalty", dgvPreviousPayment.Rows(i).Cells("Penalty").Value),
                            New SqlParameter("@Total", dgvPreviousPayment.Rows(i).Cells("Total").Value),
                            New SqlParameter("@Present", 0),
                            New SqlParameter("@RequestedBy", strUser),
                            New SqlParameter("@CreatedDate", CurrentDate),
                            New SqlParameter("@CreatedBy", strUser)
                        }

                            If Not funExecuteNoneQueryTransaction(InsertCommand3, Parameters3, transaction) Then
                                Throw New Exception("Failed to insert into [Transaction Table] table.")
                            End If
                        Next

                    Catch ex As Exception
                        transaction.Rollback()
                        MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End If


                Try
                    For i = 0 To dgvPresent.Rows.Count - 1
                        Dim InsertCommand3 As String = "INSERT INTO [Transaction Property]
                                              ([Owner]
                                              ,[Link ID]
                                              ,[Location]
                                              ,[Lot]
                                              ,[Block]
                                              ,[T.D.No.]
                                              ,[Land Price]
                                              ,[Improvement Price]
                                              ,[Total Assessed Value]
                                              ,[Tax Due]
                                              ,[Installment No.]
                                              ,[Installment Payment]
                                              ,[Full Payment]
                                              ,[Penalty]
                                              ,[Discount]
                                              ,[Total]
                                              ,[Present]
                                              ,[Remaining Balance]
                                              ,[Requested By]
                                              ,[Created Date]
                                              ,[Created By])  
                                       VALUES (@Owner
                                               ,@LinkID
                                               ,@Location
                                               ,@Lot
                                               ,@Block
                                               ,@TDNo
                                               ,@LandPrice
                                               ,@ImprovementPrice
                                               ,@TotalAssessedValue
                                               ,@TaxDue
                                               ,@InstallmentNo
                                               ,@InstallmentPayment
                                               ,@FullPayment
                                               ,@Penalty
                                               ,@Discount
                                               ,@Total
                                               ,@Present
                                               ,@RemainingBalance
                                               ,@RequestedBy
                                               ,@CreatedDate
                                               ,@CreatedBy);"
                        Dim Parameters3 As SqlParameter() = {
                        New SqlParameter("@Owner", cbxOwner.Text),
                        New SqlParameter("@LinkID", refID),
                        New SqlParameter("@Location", txtAddress.Text),
                        New SqlParameter("@Lot", txtLot.Text),
                        New SqlParameter("@Block", txtBlock.Text),
                        New SqlParameter("@TDNo", cbxTDNumber.Text),
                        New SqlParameter("@LandPrice", dgvPresent.Rows(i).Cells("land").Value),
                        New SqlParameter("@ImprovementPrice", dgvPresent.Rows(i).Cells("improvement").Value),
                        New SqlParameter("@TotalAssessedValue", dgvPresent.Rows(i).Cells("TotalAssessedValue").Value),
                        New SqlParameter("@TaxDue", dgvPresent.Rows(i).Cells("Tax Due").Value),
                        New SqlParameter("@InstallmentNo", i + 1),
                        New SqlParameter("@InstallmentPayment", dgvPresent.Rows(i).Cells("Payment").Value),
                        New SqlParameter("@FullPayment", dgvPresent.Rows(i).Cells("Full Payment").Value),
                        New SqlParameter("@Penalty", dgvPresent.Rows(i).Cells("Penalty").Value),
                        New SqlParameter("@Discount", dgvPresent.Rows(i).Cells("Discount").Value),
                            New SqlParameter("@Total", dgvPresent.Rows(i).Cells("Total").Value),
                        New SqlParameter("@Present", 1),
                        New SqlParameter("@RemainingBalance", dgvPresent.Rows(i).Cells("Remaining Balance").Value),
                        New SqlParameter("@RequestedBy", strUser),
                        New SqlParameter("@CreatedDate", CurrentDate),
                        New SqlParameter("@CreatedBy", strUser)
                    }

                        If Not funExecuteNoneQueryTransaction(InsertCommand3, Parameters3, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Table] table.")
                        End If
                    Next


                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()
            ElseIf Navigation_Status = "Editing" Then



                Dim DeleteCommand As String = "DELETE FROM [Transaction Property] WHERE [Link ID]= @LinkID"

                Dim deleteParameters As SqlParameter() = {New SqlParameter("@LinkID", Link_ID)}
                If Not funExecuteNoneQueryTransaction(DeleteCommand, deleteParameters, transaction) Then
                    Throw New Exception("Failed to delete from [Property Classifications] table.") ' Corrected error message
                End If

                Dim apArInsertCommand As String = "INSERT INTO [Transaction Table]
                                              ([Customer Name],
                                              [Municipality],
                                              [Link ID],
                                              [Status],
                                              [Ap AR],
                                              [Previous Payment],
                                              [Amount in Words],
                                              [Amount Received],
                                              [Remaining Balance],
                                              [Check Number],
                                              [T.D.No.],
                                              [Created by],
                                              [Created Date],
                                              Paid,
                                              [Advanced Year],  
                                              [Advance Funds],
                                              [Funds ID],
                                              [Received From],
                                              [General Revision],
                                              Active)  
                                       VALUES (@Owner,
                                               @Municipality,
                                               @LinkID,
                                               @Status,
                                               @APAR,
                                               @PrevPayment,
                                               @AmountToWords,
                                               @AmountReceived,
                                               @RemainingBalance,
                                               @CheckNumber,
                                               @TDNo,
                                               @Createdby,
                                               @CreatedDate,
                                               @Paid,
                                               @AdvanceYear,
                                               @AdvanceFund,
                                               @FundID,
                                               @Receiver,
                                               @GR,
                                               @Active)"
                Dim apArParameters As SqlParameter() = {
                 New SqlParameter("@Owner", cbxOwner.Text),
                 New SqlParameter("@Municipality", txtMunicipality.Text),
                 New SqlParameter("@LinkID", Link_ID),
                 New SqlParameter("@Status", "Requested"),
                 New SqlParameter("@APAR", "RPT"),
                 New SqlParameter("@PrevPayment", 0),
                 New SqlParameter("@AmountToWords", txtAmountInWords.Text),
                 New SqlParameter("@AmountReceived", txtAmountReceived.Text),
                 New SqlParameter("@RemainingBalance", txtRemainingBalance.Text),
                 New SqlParameter("@CheckNumber", txtCheckNumber.Text),
                 New SqlParameter("@TDNo", cbxTDNumber.Text),
                 New SqlParameter("@Createdby", strUser),
                 New SqlParameter("@CreatedDate", CurrentDate),
                 New SqlParameter("@Paid", Paid),
                 New SqlParameter("@AdvanceFund", txtAdvance.Text),
                 New SqlParameter("@FundID", FundID),
                 New SqlParameter("@AdvanceYear", txtAdvanceYear.Text),
                 New SqlParameter("@Receiver", cbxReciever.Text),
                 New SqlParameter("@GR", CurrentDate.ToString("yyyy")),
                 New SqlParameter("@Active", 1)}

                If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                    Throw New Exception("Failed to insert into [Transaction Table] table.")
                End If


                If dgvPreviousPayment.RowCount = 0 Then
                Else
                    Try
                        For i = 0 To dgvPreviousPayment.Rows.Count - 1
                            Dim InsertCommand3 As String = "INSERT INTO [Transaction Property]
                                              ([Owner]
                                              ,[Link ID]
                                              ,[Location]
                                              ,[Lot]
                                              ,[Block]
                                              ,[T.D.No.]
                                              ,[Land Price]
                                              ,[Improvement Price]
                                              ,[Total Assessed Value]
                                              ,[Tax Due]
                                              ,[Installment Payment]
                                              ,[Full Payment]
                                              ,[Penalty]
                                              ,[Total]
                                              ,Present
                                              ,[Requested By]
                                              ,[Created Date]
                                              ,[Created By])  
                                       VALUES (@Owner
                                               ,@LinkID
                                               ,@Location
                                               ,@Lot
                                               ,@Block
                                               ,@TDNo
                                               ,@LandPrice
                                               ,@ImprovementPrice
                                               ,@TotalAssessedValue
                                               ,@TaxDue
                                               ,@InstallmentPayment
                                               ,@FullPayment
                                               ,@Penalty
                                               ,@Total
                                               ,@Present
                                               ,@RequestedBy
                                               ,@CreatedDate
                                               ,@CreatedBy);"
                            Dim Parameters3 As SqlParameter() = {
                            New SqlParameter("@Owner", cbxOwner.Text),
                            New SqlParameter("@LinkID", Link_ID),
                            New SqlParameter("@Location", txtAddress.Text),
                            New SqlParameter("@Lot", txtLot.Text),
                            New SqlParameter("@Block", txtBlock.Text),
                            New SqlParameter("@TDNo", cbxTDNumber.Text),
                            New SqlParameter("@LandPrice", dgvPreviousPayment.Rows(i).Cells("land").Value),
                            New SqlParameter("@ImprovementPrice", dgvPreviousPayment.Rows(i).Cells("improvement").Value),
                            New SqlParameter("@TotalAssessedValue", dgvPreviousPayment.Rows(i).Cells("TotalAssessedValue").Value),
                            New SqlParameter("@TaxDue", dgvPreviousPayment.Rows(i).Cells("Tax Due").Value),
                            New SqlParameter("@InstallmentPayment", dgvPreviousPayment.Rows(i).Cells("Payment").Value),
                            New SqlParameter("@FullPayment", dgvPreviousPayment.Rows(i).Cells("Full Payment").Value),
                            New SqlParameter("@Penalty", dgvPreviousPayment.Rows(i).Cells("Penalty").Value),
                            New SqlParameter("@Total", dgvPreviousPayment.Rows(i).Cells("Total").Value),
                            New SqlParameter("@Present", 0),
                            New SqlParameter("@RequestedBy", strUser),
                            New SqlParameter("@CreatedDate", CurrentDate),
                            New SqlParameter("@CreatedBy", strUser)
                        }

                            If Not funExecuteNoneQueryTransaction(InsertCommand3, Parameters3, transaction) Then
                                Throw New Exception("Failed to insert into [Transaction Table] table.")
                            End If
                        Next

                    Catch ex As Exception
                        transaction.Rollback()
                        MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End If


                Try
                    For i = 0 To dgvPresent.Rows.Count - 1
                        Dim InsertCommand3 As String = "INSERT INTO [Transaction Property]
                                              ([Owner]
                                              ,[Link ID]
                                              ,[Location]
                                              ,[Lot]
                                              ,[Block]
                                              ,[T.D.No.]
                                              ,[Land Price]
                                              ,[Improvement Price]
                                              ,[Total Assessed Value]
                                              ,[Tax Due]
                                              ,[Installment No.]
                                              ,[Installment Payment]
                                              ,[Full Payment]
                                              ,[Penalty]
                                              ,[Discount]
                                              ,[Total]
                                              ,[Present]
                                              ,[Remaining Balance]
                                              ,[Requested By]
                                              ,[Created Date]
                                              ,[Created By])  
                                       VALUES (@Owner
                                               ,@LinkID
                                               ,@Location
                                               ,@Lot
                                               ,@Block
                                               ,@TDNo
                                               ,@LandPrice
                                               ,@ImprovementPrice
                                               ,@TotalAssessedValue
                                               ,@TaxDue
                                               ,@InstallmentNo
                                               ,@InstallmentPayment
                                               ,@FullPayment
                                               ,@Penalty
                                               ,@Discount
                                               ,@Total
                                               ,@Present
                                               ,@RemainingBalance
                                               ,@RequestedBy
                                               ,@CreatedDate
                                               ,@CreatedBy);"
                        Dim Parameters3 As SqlParameter() = {
                        New SqlParameter("@Owner", cbxOwner.Text),
                        New SqlParameter("@LinkID", Link_ID),
                        New SqlParameter("@Location", txtAddress.Text),
                        New SqlParameter("@Lot", txtLot.Text),
                        New SqlParameter("@Block", txtBlock.Text),
                        New SqlParameter("@TDNo", cbxTDNumber.Text),
                        New SqlParameter("@LandPrice", dgvPresent.Rows(i).Cells("land").Value),
                        New SqlParameter("@ImprovementPrice", dgvPresent.Rows(i).Cells("improvement").Value),
                        New SqlParameter("@TotalAssessedValue", dgvPresent.Rows(i).Cells("TotalAssessedValue").Value),
                        New SqlParameter("@TaxDue", dgvPresent.Rows(i).Cells("Tax Due").Value),
                        New SqlParameter("@InstallmentNo", i + 1),
                        New SqlParameter("@InstallmentPayment", dgvPresent.Rows(i).Cells("Payment").Value),
                        New SqlParameter("@FullPayment", dgvPresent.Rows(i).Cells("Full Payment").Value),
                        New SqlParameter("@Penalty", dgvPresent.Rows(i).Cells("Penalty").Value),
                        New SqlParameter("@Discount", dgvPresent.Rows(i).Cells("Discount").Value),
                            New SqlParameter("@Total", dgvPresent.Rows(i).Cells("Total").Value),
                        New SqlParameter("@Present", 1),
                        New SqlParameter("@RemainingBalance", dgvPresent.Rows(i).Cells("Remaining Balance").Value),
                        New SqlParameter("@RequestedBy", strUser),
                        New SqlParameter("@CreatedDate", CurrentDate),
                        New SqlParameter("@CreatedBy", strUser)
                    }

                        If Not funExecuteNoneQueryTransaction(InsertCommand3, Parameters3, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Table] table.")
                        End If
                    Next
                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()

            End If
            If connectionSQL.State = ConnectionState.Open Then
                connectionSQL.Close()
            End If
        End If
        Load_dgvTransactionList()
        dgvPresent.Rows.Clear()
        dgvPreviousPayment.Rows.Clear()
        txtAmountReceived.Text = 0
        txtRemainingBalance.Text = 0
        cbxReciever.Text = ""
        txtAdvance.Text = 0
        txtAdvanceYear.Text = 0
        txtMunicipality.Text = ""
        txtCheckNumber.Text = ""
        txtPreviousPayment.Text = 0
        txtReceivedFrom.Text = ""

        Load_dgvTransactionList()
        SubChangeShowedBtn("Default")
    End Sub

    Private Sub cbxTDNumber_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxTDNumber.SelectedIndexChanged
        strSQL = "  Select [Lot Number],[Block Number],[T.D.No.],[Owner Address]
                    FROM [dbo].[Property Tax Declaration]
                    WHERE [General Revision]= " & funGetServerDateTime().ToString("yyyy") & " and [T.D.No.] = '" & cbxTDNumber.Text & "'"
        dtTransaction = funExecuteQuery(strSQL)
        txtBlock.Text = dtTransaction(0)("Block Number")
        txtLot.Text = dtTransaction(0)("Lot Number")
        txtAddress.Text = dtTransaction(0)("Owner Address")



        SubAdvancePaymentChecker(cbxTDNumber.Text)


    End Sub


    Private Sub SubAdvancePaymentChecker(tdnumber)
        strSQL = "SELECT Top 1 [Advanced Year]
                    FROM [Transaction Table]
                    WHERE [T.D.No.] = '" & tdnumber & "' 
                    ORDER BY [Created Date] DESC"
        dt = funExecuteQuery(strSQL)

        If Not dt.Rows.Count = 0 Then
            If (dt(0)(0) - funGetServerDateTime().ToString("yyyy")) > 0 Then
                txtPenaltyRatePresent.Enabled = False
                txtPenaltyValuePresent.Enabled = False
                txtPenaltyRatePresent.Text = 0
                txtPenaltyValuePresent.Text = 0
                lblAdvance.Text = "This Property have an advance payment for " & dt(0)(0) - funGetServerDateTime().ToString("yyyy") & " years."
            Else
                txtPenaltyRatePresent.Enabled = True
                txtPenaltyValuePresent.Enabled = True
                lblAdvance.Text = ""
            End If
        End If
    End Sub

    Private Sub txtAmountReceived_TextChanged(sender As Object, e As EventArgs) Handles txtAmountReceived.TextChanged

        Dim GrandTotal As Decimal = 0
        For i = 0 To dgvPresent.RowCount - 1
            GrandTotal = GrandTotal + dgvPresent.Rows(i).Cells("Total").Value
        Next
        Dim amountReceived As Decimal = If(Decimal.TryParse(txtAmountReceived.Text, amountReceived), amountReceived, 0)

        txtRemainingBalance.Text = Sum_of_table_A + Sum_of_table_B
        Dim remainingBalance As Decimal = If(Decimal.TryParse(txtRemainingBalance.Text, remainingBalance), remainingBalance, 0)


        txtRemainingBalance.Text = remainingBalance - amountReceived
        txtAmountInWords.Text = ConvertAmountToWords(amountReceived)
    End Sub

    Private Sub chbxAdvance_CheckedChanged(sender As Object, e As EventArgs) Handles chbxAdvance.CheckedChanged
        If chbxAdvance.Checked = True Then
            txtAdvance.Enabled = True
            txtAdvanceYear.Enabled = True
        Else
            txtAdvance.Enabled = False
            txtAdvanceYear.Enabled = False
        End If
    End Sub

    Private Sub btnDeletePresentYear_Click(sender As Object, e As EventArgs) Handles btnDeletePrevious.Click
        If dgvPreviousPayment.SelectedRows.Count > -1 Then
            For Each row As DataGridViewRow In dgvPreviousPayment.SelectedRows
                If Not row.IsNewRow Then
                    dgvPreviousPayment.Rows.Remove(row)
                End If
            Next
        End If
    End Sub

    Private Sub btnRemovePresent_Click(sender As Object, e As EventArgs) Handles btnRemovePresent.Click
        If dgvPresent.SelectedRows.Count > -1 Then
            For Each row As DataGridViewRow In dgvPresent.SelectedRows
                If Not row.IsNewRow Then
                    dgvPresent.Rows.Remove(row)
                End If
            Next
        End If
    End Sub

    Private Sub cbxOwner_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxOwner.SelectedIndexChanged
        ComboBoxHelper.FillComboBox_WithCondition(cbxTDNumber, "", "T.D.No.", "[Property Tax Declaration]", "WHERE [Owner ID] = '" & cbxOwner.Text & "' and [General Revision] = " & cbxGR.Text & "")
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then


            dgvPreviousPayment.Rows.Clear()
            dgvPresent.Rows.Clear()
            SubChangeShowedBtn("Adding")

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then


            If Not dgvTransactionList.SelectedRows(0).Cells("Status").Value = "Posted" Then
                SubChangeShowedBtn("Editing")

            Else
                MessageBox.Show("Posted Receipt ")
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        End If
    End Sub

    Private Sub Load_Fields()
        strSQL = " SELECT a.[Customer Name], a.[Amount Received],a.Municipality,a.[Received From],a.[Amount in Words],a.[T.D.No.],
	                      a.[Previous Payment],a.[Check Number],a.[T.D.No.],a.[General Revision],a.[Advance Funds] 
                   FROM [Transaction Table] As a
                   WHERE [T.D.No.] = " & dgvTransactionList.SelectedRows(0).Cells("T.D.No.").Value & " and [Link ID]= " & GetLinkID() & ""
        Dim PropertyDetails As DataTable = funExecuteQuery(strSQL)
        cbxGR.Text = PropertyDetails(0)("General Revision")
        cbxOwner.Text = PropertyDetails(0)("Customer Name")
        txtMunicipality.Text = PropertyDetails(0)("Municipality")
        txtCheckNumber.Text = PropertyDetails(0)("Check Number")
        txtPreviousPayment.Text = PropertyDetails(0)("Previous Payment")
        txtReceivedFrom.Text = PropertyDetails(0)("Received From")
        cbxTDNumber.Text = PropertyDetails(0)("T.D.No.")
        Load_dgvFields("Previous", dgvPreviousPayment, Sum_of_table_A)
        Load_dgvFieldsPresent("Present", dgvPresent, Sum_of_table_B)
    End Sub
    Private Function GetLinkID()
        strSQL = "SELECT Top 1 [Link ID]
FROM [Transaction Table]
WHERE [T.D.No.] = '" & dgvTransactionList.SelectedRows(0).Cells("T.D.No.").Value & "'
ORDER BY [Created Date] DESC"
        dt = funExecuteQuery(strSQL)
        If dt.Rows.Count > 0 Then
            Return dt(0)(0)
        Else
            MessageBox.Show("No Link ID")
            Return Nothing
        End If
    End Function
    Private Sub Load_dgvFields(Time, dgv, Sum)
        Dim Present As Boolean
        dgv.Rows.clear()
        If Time = "Present" Then
            Present = True
        Else
            Present = False
        End If
        strSQL = "SELECT *
                FROM [Transaction Property]
                WHERE Present = '" & Present & "' and [Link ID] = " & GetLinkID() & ""
        Dim dtDetails As DataTable = funExecuteQuery(strSQL)
        If Not dtDetails.Rows.Count = 0 Then
            For i = 0 To dtDetails.Rows.Count - 1
                Dim row As DataRow = dtDetails.Rows(i)
                dgv.Rows.Add(row("Owner"),
                                             row("Location"),
                                             row("Lot"),
                                             row("Block"),
                                             row("T.D.No."),
                                             row("Land Price"),
                                             row("Improvement Price"),
                                             row("Total Assessed Value"),
                                             row("Tax Due"),
                                             row("Installment Payment"),
                                             row("Full Payment"),
                                             row("Penalty"),
                                             row("Total"))
            Next
        End If

        Dim GrandTotal As Decimal = 0
        For i = 0 To dgv.RowCount - 1
            GrandTotal = GrandTotal + dgv.Rows(i).Cells("Total").Value
        Next
        Sum = 0
        Sum = GrandTotal



    End Sub
    Private Sub Load_dgvFieldsPresent(Time, dgv, Sum)
        Dim Present As Boolean
        dgv.Rows.clear()
        If Time = "Present" Then
            Present = True
        Else
            Present = False
        End If
        strSQL = "SELECT *
                FROM [Transaction Property]
                WHERE Present = '" & Present & "' and [Link ID] = " & GetLinkID() & ""
        Dim dtDetails As DataTable = funExecuteQuery(strSQL)
        If Not dtDetails.Rows.Count = 0 Then
            For i = 0 To dtDetails.Rows.Count - 1
                Dim row As DataRow = dtDetails.Rows(i)
                dgv.Rows.Add(row("Owner"),
                                             row("Location"),
                                             row("Lot"),
                                             row("Block"),
                                             row("T.D.No."),
                                             row("Land Price"),
                                             row("Improvement Price"),
                                             row("Total Assessed Value"),
                                             row("Tax Due"),
                                             row("Installment Payment"),
                                             row("Full Payment"),
                                             row("Penalty"),
                                             row("Discount"),
                                             row("Total"),
                row("Remaining Balance"))
            Next
        End If

        Dim GrandTotal As Decimal = 0
        For i = 0 To dgv.RowCount - 1
            GrandTotal = GrandTotal + dgv.Rows(i).Cells("Total").Value
        Next
        Sum = 0
        Sum = GrandTotal
        txtRemainingBalance.Text = 0
        txtRemainingBalance.Text = Sum_of_table_A + Sum_of_table_B



    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs)
        SubChangeShowedBtn("Default")
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        SubChangeShowedBtn("Default")
    End Sub

    Private Sub dgvTransactionList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransactionList.CellContentClick
        cbxOwner.Text = dgvTransactionList.SelectedRows(0).Cells("Customer Name").Value
        cbxTDNumber.Text = dgvTransactionList.SelectedRows(0).Cells("T.D.No.").Value
        Load_Fields()

        SubChangeShowedBtn("Default2")
    End Sub



    Private Sub txtLandValuesPrevious_TextChanged(sender As Object, e As EventArgs) Handles txtLandValuesPrevious.TextChanged, txtImprovementPrevious.TextChanged
        Dim LandValue As Decimal = If(Decimal.TryParse(txtLandValuesPrevious.Text, LandValue), LandValue, 0)
        Dim ImprovementValue As Decimal = If(Decimal.TryParse(txtImprovementPrevious.Text, ImprovementValue), ImprovementValue, 0)
        Dim total As Decimal
        total = Math.Round(LandValue + ImprovementValue)
        txtTotalAssessedValuePrevious.Text = total

    End Sub

    Private Sub txtLandValuesPresent_TextChanged(sender As Object, e As EventArgs) Handles txtLandValuesPresent.TextChanged, txtImprovementPresent.TextChanged
        Dim LandValue As Decimal = If(Decimal.TryParse(txtLandValuesPresent.Text, LandValue), LandValue, 0)
        Dim ImprovementValue As Decimal = If(Decimal.TryParse(txtImprovementPresent.Text, ImprovementValue), ImprovementValue, 0)
        Dim total As Decimal
        total = Math.Round(LandValue + ImprovementValue)
        txtTotalAssessmentValuePresent.Text = total
    End Sub

    Private Sub btnAddPayment_Click(sender As Object, e As EventArgs) Handles btnAddPayment.Click
        SubChangeShowedBtn("Editing")
        dgvPreviousPayment.ReadOnly = True
        dgvPresent.ReadOnly = True
        header.Enabled = False
        If dgvPresent.RowCount > 0 Then
            txtLandValuesPresent.Text = dgvPresent.Rows(dgvPresent.RowCount - 1).Cells("land").Value
            txtImprovementPresent.Text = dgvPresent.Rows(dgvPresent.RowCount - 1).Cells("improvement").Value
            txtPaymentPresent.Text = dgvPresent.Rows(dgvPresent.RowCount - 1).Cells("Payment").Value
            txtDueDatePresent.Text = dgvPresent.Rows(dgvPresent.RowCount - 1).Cells("Tax Due").Value
            txtRemainingBalancePresent.Text = dgvPresent.Rows(dgvPresent.RowCount - 1).Cells("Remaining Balance").Value
            txtTotalAssessmentValuePresent.Text = dgvPresent.Rows(dgvPresent.RowCount - 1).Cells("Total").Value
            If dgvPresent.Rows(dgvPresent.RowCount - 1).Cells("Full Payment").Value >= 0 Then
                rdbInstall.Checked = True
            Else
                rdbFull.Checked = True
            End If
        End If
    End Sub

    'Private Sub txtTotalAssessmentValuePresent_TextChanged(sender As Object, e As EventArgs) Handles txtTotalAssessmentValuePresent.TextChanged
    '    Dim totalAssessedValue As Decimal = If(Decimal.TryParse(txtTotalAssessmentValuePresent.Text, totalAssessedValue), totalAssessedValue, 0)
    '    Dim TaxValue As Decimal = If(Decimal.TryParse(txtPaymentPresent.Text, TaxValue), TaxValue, 0)
    'End Sub
End Class