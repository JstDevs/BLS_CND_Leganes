Imports GemBox.Pdf.Objects
Imports System.Data.Common
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices.WindowsRuntime
Imports System.Xml.Serialization
Imports System.Text
Imports System.ComponentModel
Imports AxAcroPDFLib


Imports System.IO
Imports System.Runtime.InteropServices.ComTypes
Imports System.Windows.Documents
Imports CrystalDecisions.Shared
Imports CrystalDecisions.[Shared].Json
Imports Org.BouncyCastle.Crypto.Parameters
Public Class RPTOR
    Dim strSQL As String
    Dim dt As DataTable
    Dim dtListofAllProperty As DataTable
    Dim dtTransaction As DataTable
    Dim Sum_of_table_A As Decimal
    Dim Sum_of_table_B As Decimal
    Dim boolAdd As Boolean
    Dim lngAccessID As Long = 43
    Dim ToPay As Decimal
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim varID, varLink, varAPAR, varDocumentType, varRequestedBy, varVendor, varReference, varPO, varDR, varBillingNumber As String
    Dim approvalText, varApprovalLink As String
    Private dtGeneralLedgerDV As New DataTable
    Private dtGeneralLedgerItemsDV As New DataTable
    Private dtContraAccountDV As DataTable
    Dim dtApproval As DataTable
    Dim DocumentID, varTransactionApprovalVersion As String
    Dim varStatus, varLinkID As String
    Dim varTotal As Decimal

    Public Property Navigation_Status As String
    Private Sub RPTOR_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        With dgvTransactionList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        Dim resourcesManager = ResourceManager.GetInstance()
        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If
        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch


        generalLedgerDataGridView()
        generalLedgerItemDataGridView()
        FillComboBox(cbxGR, "General Revision Date(Year)", "General Revision")
        cbxGR.Text = funGetServerDateTime().ToString("yyyy")
        FillComboBoxDistinct(cbxOwner, "Owner ID", "Property Tax Declaration")
        ComboBoxHelper.FillComboBox_WithCondition(cbxReciever, "Customer.[First Name]+', '+Customer.[Middle Name]+', '+Customer.[Last Name] As", "Full Name", "[Customer]", "Where Type = 'Individual'")
        txtRemainingBalance.Text = 0
        txtAdvance.Text = 0
        txtAdvanceYear.Text = funGetServerDateTime().ToString("yyyy")
        RPT.Load_Present()
        RPT.Load_Previous()
        Load_dgvSearchFields()
        SubChangeShowedBtn("Default")
        Me.KeyPreview = True
        ClearDataGridViewRows(dialogList.dgPublicList)
    End Sub
    'dgvTransactionList.ClearSelection()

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
        btnApprove.Enabled = headers
        cbxTDNumber.Enabled = Add
        cbxOwner.Enabled = Add
    End Sub
    Private Sub Load_dgvSearchFields()
        strSQL = "
                    Select Status,[Customer Name],[T.D.No.], [Link ID]
                    FROM [Transaction Table]
                    WHERE [Ap AR] = 'RPT'
                    ORDER BY [Created By] DESC
                    "
        dtListofAllProperty = funExecuteQuery(strSQL)
        dgvTransactionList.DataSource = dtListofAllProperty
        dgvTransactionList.Columns("Status").Visible = True
    End Sub



    Private Sub btnAddPresentList_Click(sender As Object, e As EventArgs) Handles btnAddPresentList.Click
        If txtLandValuesPrevious.Text = "" Or txtImprovementPrevious.Text = "" Or txtTotalAssessedValuePrevious.Text = "" Or
           cbxGRPrevious.Text = "" Or txtDuedatePrevious.Text = "" Then
            MessageBox.Show("Please Fill All of the fields")
            Return

        End If
        Try
            strSQL = "
                    Select [Owner ID],[Owner Address],[Block Number],[Lot Number] , [T.D.No.],[General Revision]
                    FROM [Property Tax Declaration]
                    WHERE [T.D.No.] = " & cbxTDNumber.Text & " and [General Revision] = " & cbxGR.Text & "
                 "
            Dim dtDetails As DataTable = funExecuteQuery(strSQL)
            Dim row As DataRow = dtDetails.Rows(0)
            dgvPreviousPayment.Rows.Add(row("Owner ID"),
                                             row("Owner Address"),
                                             row("Lot Number"),
                                             row("Block Number"),
                                             row("T.D.No."),
                                        txtLandValuesPrevious.Text,
                                        txtImprovementPrevious.Text, 'DueDate
                                        txtTotalAssessedValuePrevious.Text, 'Payment
                                        cbxGRPrevious.Text + "-" + txtDuedatePrevious.Text,
                                        txtPaymentPrevious.Text,
                                        0,
                                        72,
                                        txtTotalPrevious.Text)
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
                    WHERE [T.D.No.] = " & cbxTDNumber.Text & " and [General Revision] = " & cbxGR.Text & "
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
                                            txtPenaltyRatePresent.Text.Substring(0, txtPenaltyRatePresent.Text.Length - 1),
                                            txtDiscountPresent.Text.Substring(0, txtDiscountPresent.Text.Length - 1),
                                            txtTotalPresent.Text,
                                            0)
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
                    WHERE [T.D.No.] = " & cbxTDNumber.Text & " and [General Revision] = " & cbxGR.Text & "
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
                                        txtPenaltyRatePresent.Text.Substring(0, txtPenaltyRatePresent.Text.Length - 1),
                                        txtDiscountPresent.Text.Substring(0, txtDiscountPresent.Text.Length - 1),
                                        txtTotalPresent.Text,
                                        0)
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
        cbxGRPrevious.Text = ""
        txtTotalPrevious.Text = 0
        txtDuedatePrevious.Text = 0
        txtPaymentPrevious.Text = 0
    End Sub
    Private Sub Clear_present()
        txtLandValuesPresent.Text = 0
        txtImprovementPresent.Text = 0
        txtTotalAssessmentValuePresent.Text = 0
        txtTotalPresent.Text = 0
        txtDueDatePresent.Text = 0
        txtPaymentPresent.Text = 0
        txtDiscountPresent.Text = 0
        txtPenaltyRatePresent.Text = 0
    End Sub

    Private Function funGetFundsID(Name)
        strSQL = "SELECT ID FROM Funds WHERE Name = '" & Name & "'"
        dt = funExecuteQuery(strSQL)
        Return dt(0)(0)
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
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
                                              Active, [Approval Progress], [Approval Version])  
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
                                               @Active, 0, @ApprovalVersion)"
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
                 New SqlParameter("@Active", 1),
                 New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction))
                 }
                transactionLog.AppendLine("Executing INSERT INTO " & "[Transaction Table]")
                For Each param As SqlParameter In apArParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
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

                            transactionLog.AppendLine("Executing INSERT INTO" & "[Transaction Property]")
                            For Each param As SqlParameter In Parameters3
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next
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
                        transactionLog.AppendLine("Executing INSERT INTO" & "[Transaction Property]")
                        For Each param As SqlParameter In Parameters3
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(InsertCommand3, Parameters3, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Table] table.")
                        End If
                    Next

                    transaction.Commit()

                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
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
                transactionLog.AppendLine("Executing INSERT INTO" & "[Transaction Table]")
                For Each param As SqlParameter In apArParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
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

                            transactionLog.AppendLine("Executing INSERT INTO" & "[Transaction Property]")
                            For Each param As SqlParameter In Parameters3
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next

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
                        transactionLog.AppendLine("Executing INSERT INTO" & "[Transaction Table]")
                        For Each param As SqlParameter In Parameters3
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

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
        Load_dgvSearchFields()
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

        Load_dgvSearchFields()
        SubChangeShowedBtn("Default")
    End Sub

    Private Sub cbxTDNumber_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxTDNumber.SelectedIndexChanged
        strSQL = "  Select [Lot Number],[Block Number],[T.D.No.],[Owner Address]
                    FROM [dbo].[Property Tax Declaration]
                    WHERE [General Revision]= " & cbxGR.Text & " and [T.D.No.] = '" & cbxTDNumber.Text & "'"
        dtTransaction = funExecuteQuery(strSQL)


        'txtBlock.Text = dtTransaction(0)("Block Number").ToString
        'txtLot.Text = dtTransaction(0)("Lot Number").ToString
        'txtAddress.Text = dtTransaction(0)("Owner Address").ToString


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
                txtPenaltyRatePresent.Text = 0
                lblAdvance.Text = "This Property have an advance payment for " & dt(0)(0) - funGetServerDateTime().ToString("yyyy") & " years."
            Else
                txtPenaltyRatePresent.Enabled = True
                lblAdvance.Text = ""
            End If
        End If
    End Sub

    Private Sub txtAmountReceived_TextChanged(sender As Object, e As EventArgs) Handles txtAmountReceived.TextChanged
        Dim RemainingBalance As Decimal = ToPay
        Dim AmountReceived As Decimal = If(Decimal.TryParse(txtAmountReceived.Text, AmountReceived), AmountReceived, 0)
        If ToPay > AmountReceived Then
            txtRemainingBalance.Text = ToPay - AmountReceived
        Else
            txtRemainingBalance.Text = 0
        End If
        'Dim GrandTotal As Decimal = 0
        'For i = 0 To dgvPresent.RowCount - 1
        '    GrandTotal = GrandTotal + dgvPresent.Rows(i).Cells("Total").Value
        'Next
        'Dim amountReceived As Decimal = If(Decimal.TryParse(txtAmountReceived.Text, amountReceived), amountReceived, 0)

        'txtRemainingBalance.Text = Sum_of_table_A + Sum_of_table_B
        'Dim remainingBalance As Decimal = If(Decimal.TryParse(txtRemainingBalance.Text, remainingBalance), remainingBalance, 0)


        'txtRemainingBalance.Text = remainingBalance - amountReceived
        txtAmountInWords.Text = ConvertAmountToWords(AmountReceived)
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
        If cbxTDNumber.Text = "" Then
            MessageBox.Show("Please select Tax Declaration Number of the Property of " & cbxOwner.Text & "")
            Return
        Else
            If TD_ExistChecker() = True Then
                If funAccess(lngAccessID, "[Add]") Then
                    dgvPreviousPayment.Rows.Clear()
                    dgvPresent.Rows.Clear()
                    SubChangeShowedBtn("Adding")

                Else
                    MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                MessageBox.Show(" Doesn't have a Property That has a TD number " & cbxTDNumber.Text & "", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If
    End Sub

    Private Function TD_ExistChecker()
        strSQL = "SELECT [T.D.No.],'Sample ' as s  FROM [Property Tax Declaration] WHERE [Owner ID] = '" & cbxOwner.Text & "' and [General Revision] = " & cbxGR.Text & ""
        dt = funExecuteQuery(strSQL)
        Dim Exist As Boolean
        For Each row In dt.Rows
            If cbxTDNumber.Text = row(0).ToString() Then
                Exist = True
                If Exist = True Then
                    Return True
                End If
            End If
        Next
        Return False
    End Function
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
        strSQL = " SELECT a.ID, a.[Customer Name], a.[Amount Received],a.Municipality,a.[Received From],a.[Amount in Words],a.[T.D.No.],
	                      a.[Previous Payment],a.[Check Number],a.[T.D.No.],a.[General Revision],a.[Advance Funds], a.[Amount Received], a.Status, a.[Link ID], a.[Approval Version], a.[Approval Progress]
                   FROM [Transaction Table] As a 
                   WHERE [T.D.No.] = " & dgvTransactionList.SelectedRows(0).Cells("T.D.No.").Value & " and [Link ID]= " & GetLinkID() & ""
        Dim PropertyDetails As DataTable = funExecuteQuery(strSQL)
        varID = PropertyDetails(0)("ID")
        cbxGR.Text = PropertyDetails(0)("General Revision")
        cbxOwner.Text = PropertyDetails(0)("Customer Name")
        txtMunicipality.Text = PropertyDetails(0)("Municipality")
        txtCheckNumber.Text = PropertyDetails(0)("Check Number")
        txtPreviousPayment.Text = PropertyDetails(0)("Previous Payment")
        txtReceivedFrom.Text = PropertyDetails(0)("Received From")
        cbxTDNumber.Text = PropertyDetails(0)("T.D.No.")
        txtAmountReceived.Text = PropertyDetails(0)("Amount Received")
        cbxReciever.Text = PropertyDetails(0)("Received From")
        Load_dgvFields("Previous", dgvPreviousPayment, Sum_of_table_A)
        Load_dgvFieldsPresent("Present", dgvPresent, Sum_of_table_B)
        varTotal = PropertyDetails(0)("Amount Received")
        varStatus = PropertyDetails(0)("Status")
        varLink = PropertyDetails(0)("Link ID")
        varLinkID = PropertyDetails(0)("Link ID")
        approvalOrder = PropertyDetails(0)("Approval Progress")
        varTransactionApprovalVersion = PropertyDetails(0)("Approval Version")
        approvalProgress = PropertyDetails(0)("Approval Progress") + 1
        If varStatus = "Posted" Then
            HideApprovalButtons()
            btnPrint.Visible = True
            btnEdit.Enabled = False
        ElseIf varStatus = "Void" Then
            HideApprovalButtons()
            btnEdit.Enabled = False
        Else

            btnPrint.Visible = False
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
        ClearDataGridViewRows(dialogList.dgPublicList)

        Dim tempTotal As Decimal = varTotal / 2


        dtGeneralLedgerDV.Rows.Add(varLinkID, 3, "Special Education Fund", getName(), getName(), getCode(), 0, giveValue(), "Real Property Tax")
        dtGeneralLedgerDV.Rows.Add(varLinkID, 1, "General Fund", getName2(), getName2(), getCode2(), 0, giveValue2(), "Real Property Tax")
        dtGeneralLedgerDV.Rows.Add(varLinkID, 1, "General Fund", getName3(), getName3(), getCode3(), 0, giveValue3(), "Real Property Tax")
        dtGeneralLedgerDV.Rows.Add(varLinkID, 1, "General Fund", "Cash - Local Treasury", "Cash - Local Treasury", "1-01-01-010", varTotal, 0, "Real Property Tax")



    End Sub
    Private Function giveValue3() As Decimal
        Dim percent As Decimal = getRate3() / 100D
        Dim temp As Decimal = varTotal * percent
        Return Math.Round(temp, 2)
    End Function

    Private Function getRate3() As Decimal
        Dim dstr = "Select Rate From [Service Invoice Accounts] Where ID = 3"
        Dim dp As DataTable = funExecuteQueryImage(dstr)

        Return dp(0)("Rate")
    End Function
    Private Function getName3() As String
        Dim dstr = "Select Name From [Service Invoice Accounts] Where ID = 3"
        Dim dp As DataTable = funExecuteQueryImage(dstr)

        Return dp(0)("Name")

    End Function
    Private Function getCode3() As String
        Dim dstr = "Select [Account Code] From [Chart of Accounts] Where ID = (Select [Chart of Accounts ID] From [Service Invoice Accounts] Where ID = 3)"
        Dim dp As DataTable = funExecuteQueryImage(dstr)

        Return dp(0)("Account Code")

    End Function
    Private Function giveValue() As Decimal
        Dim percent As Decimal = getRate() / 100D
        Dim temp As Decimal = varTotal * percent
        Return Math.Round(temp, 2)
    End Function
    Private Function giveValue2() As Decimal
        Dim percent As Decimal = getRate2() / 100D
        Dim temp As Decimal = varTotal * percent
        Return Math.Round(temp, 2)
    End Function

    Private Function getRate2() As Decimal
        Dim dstr = "Select Rate From [Service Invoice Accounts] Where ID = 4"
        Dim dp As DataTable = funExecuteQueryImage(dstr)

        Return dp(0)("Rate")
    End Function
    Private Function getName2() As String
        Dim dstr = "Select Name From [Service Invoice Accounts] Where ID = 4"
        Dim dp As DataTable = funExecuteQueryImage(dstr)

        Return dp(0)("Name")

    End Function
    Private Function getCode2() As String
        Dim dstr = "Select [Account Code] From [Chart of Accounts] Where ID = (Select [Chart of Accounts ID] From [Service Invoice Accounts] Where ID = 4)"
        Dim dp As DataTable = funExecuteQueryImage(dstr)

        Return dp(0)("Account Code")

    End Function
    Private Function getRate() As Decimal
        Dim dstr = "Select Rate From [Service Invoice Accounts] Where ID = 5"
        Dim dp As DataTable = funExecuteQueryImage(dstr)

        Return dp(0)("Rate")
    End Function
    Private Function getName() As String
        Dim dstr = "Select Name From [Service Invoice Accounts] Where ID = 5"
        Dim dp As DataTable = funExecuteQueryImage(dstr)

        Return dp(0)("Name")

    End Function
    Private Function getCode() As String
        Dim dstr = "Select [Account Code] From [Chart of Accounts] Where ID = (Select [Chart of Accounts ID] From [Service Invoice Accounts] Where ID = 5)"
        Dim dp As DataTable = funExecuteQueryImage(dstr)

        Return dp(0)("Account Code")

    End Function
    Private Sub btnShowList_Click(sender As Object, e As EventArgs) Handles btnShowList.Click
        dialogList.condition = "Employee"
        dialogList.strForm = "DisbursementPayee"
        dialogList.strType = "EmployeeOBR"
        dialogList.BringToFront()
        dialogList.ShowDialog()
    End Sub
    Private Sub generalLedgerItemDataGridView()

        If dgvTransactionList.Rows.Count > 0 Then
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

        If dgvTransactionList.Rows.Count > 0 Then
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

        If dgvTransactionList.Rows.Count > 0 Then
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
                WHERE Present = '" & Present & "' and [Link ID] LIKE '%" & GetLinkID() & "%'"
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
                WHERE Present = '" & Present & "' and [Link ID] = '%" & GetLinkID() & "%'"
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
            txtTotalAssessmentValuePresent.Text = dgvPresent.Rows(dgvPresent.RowCount - 1).Cells("Total").Value
            If dgvPresent.Rows(dgvPresent.RowCount - 1).Cells("Full Payment").Value >= 0 Then
                rdbInstall.Checked = True
            Else
                rdbFull.Checked = True
            End If
        End If
    End Sub


    Private Sub txtTotalDuedatePrevious_TextChanged(sender As Object, e As EventArgs) Handles txtDuedatePrevious.TextChanged, cbxGRPrevious.SelectedIndexChanged, txtTotalAssessedValuePrevious.TextChanged
        Dim StartDate As Int16 = If(Int16.TryParse(cbxGRPrevious.Text, StartDate), StartDate, 0)
        Dim EndDate As Int16 = If(Int16.TryParse(txtDuedatePrevious.Text, EndDate), EndDate, 0)
        Dim DateDiff As Int16 = (EndDate - StartDate) + 1
        Dim TotalAssessed As Decimal = If(Decimal.TryParse(txtTotalAssessedValuePrevious.Text, TotalAssessed), TotalAssessed, 0)
        Dim Months = DateDiff * 12
        txtPaymentPrevious.Text = (TotalAssessed * 0.01) * DateDiff
        Dim Payment As Decimal = If(Decimal.TryParse(txtPaymentPrevious.Text, Payment), Payment, 0)
        Dim totalPenalty = Payment * 0.72
        txtTotalPrevious.Text = totalPenalty + Payment
        Dim indexlofGRPprevious As Integer = cbxGRPrevious.SelectedIndex + 1
        If cbxGRPrevious.Items.Count < indexlofGRPprevious Then
            txtDuedatePrevious.Text = (cbxGRPrevious.Items(indexlofGRPprevious))
        Else
            txtDuedatePrevious.Text = cbxGR.Text
        End If
    End Sub

    'dgvPreviousPayment.RowChange
    Private Sub dgvPreviousPayment_RowStateChanged(sender As Object, e As DataGridViewRowStateChangedEventArgs) Handles dgvPreviousPayment.RowStateChanged
        Dim PreviousGrandTotalValue As Decimal = 0
        Dim PresentGrandTotalValue As Decimal = 0
        Dim AmountReceived As Decimal = If(Decimal.TryParse(txtAmountReceived.Text, AmountReceived), AmountReceived, 0)
        PreviousGrandTotalValue = RPT.GetTotalValueOfPreviousPaymentList()
        PresentGrandTotalValue = RPT.GetTotalValueOfPresentPaymentList()
        Dim RemainingBalance As Decimal = If(Decimal.TryParse(txtRemainingBalance.Text, RemainingBalance), txtRemainingBalance.Text, 0)
        RemainingBalance = 0
        RemainingBalance = PreviousGrandTotalValue + PresentGrandTotalValue
        txtRemainingBalance.Text = RemainingBalance - AmountReceived
        ToPay = RemainingBalance - AmountReceived

    End Sub
    Private Sub dgvPreviousPayment_CellContentClick(sender As Object, e As EventArgs) Handles dgvPreviousPayment.CellStateChanged
        Dim PreviousGrandTotalValue As Decimal = 0
        Dim PresentGrandTotalValue As Decimal = 0
        Dim AmountReceived As Decimal = If(Decimal.TryParse(txtAmountReceived.Text, AmountReceived), AmountReceived, 0)
        PreviousGrandTotalValue = RPT.GetTotalValueOfPreviousPaymentList()
        PresentGrandTotalValue = RPT.GetTotalValueOfPresentPaymentList()
        Dim RemainingBalance As Decimal = If(Decimal.TryParse(txtRemainingBalance.Text, RemainingBalance), txtRemainingBalance.Text, 0)
        RemainingBalance = 0
        RemainingBalance = PreviousGrandTotalValue + PresentGrandTotalValue
        txtRemainingBalance.Text = RemainingBalance - AmountReceived
        ToPay = RemainingBalance - AmountReceived

    End Sub
    Private Sub dgvPresentPayment_RowStateChanged(sender As Object, e As DataGridViewRowStateChangedEventArgs) Handles dgvPresent.RowStateChanged
        Dim PreviousGrandTotalValue As Decimal = 0
        Dim PresentGrandTotalValue As Decimal = 0
        Dim AmountReceived As Decimal = If(Decimal.TryParse(txtAmountReceived.Text, AmountReceived), AmountReceived, 0)
        PreviousGrandTotalValue = RPT.GetTotalValueOfPreviousPaymentList()
        PresentGrandTotalValue = RPT.GetTotalValueOfPresentPaymentList()
        Dim RemainingBalance As Decimal = If(Decimal.TryParse(txtRemainingBalance.Text, RemainingBalance), txtRemainingBalance.Text, 0)
        RemainingBalance = 0
        RemainingBalance = PreviousGrandTotalValue + PresentGrandTotalValue
        txtRemainingBalance.Text = RemainingBalance - AmountReceived
        ToPay = RemainingBalance - AmountReceived
    End Sub
    Private Sub dgvPresentPayment_CellContentClick(sender As Object, e As EventArgs) Handles dgvPresent.CurrentCellChanged
        Dim PreviousGrandTotalValue As Decimal = 0
        Dim PresentGrandTotalValue As Decimal = 0
        Dim AmountReceived As Decimal = If(Decimal.TryParse(txtAmountReceived.Text, AmountReceived), AmountReceived, 0)
        PreviousGrandTotalValue = RPT.GetTotalValueOfPreviousPaymentList()
        PresentGrandTotalValue = RPT.GetTotalValueOfPresentPaymentList()
        Dim RemainingBalance As Decimal = If(Decimal.TryParse(txtRemainingBalance.Text, RemainingBalance), txtRemainingBalance.Text, 0)
        RemainingBalance = 0
        RemainingBalance = PreviousGrandTotalValue + PresentGrandTotalValue
        txtRemainingBalance.Text = RemainingBalance - AmountReceived
        ToPay = RemainingBalance - AmountReceived
    End Sub
    Private Sub txtDiscountPresent_TextChanged(sender As Object, e As EventArgs) Handles txtDiscountPresent.TextChanged
        If Not txtDiscountPresent.Text = "" Then
            Dim Total As Decimal = If(Decimal.TryParse(txtTotalAssessmentValuePresent.Text, Total), Total, 0)
            Total = RPT.ApplyDiscount(Total)
            txtPaymentPresent.Text = Total * 0.01
        End If

    End Sub
    Private Sub txtPenaltyRatePresent_TextChanged(sender As Object, e As EventArgs) Handles txtPenaltyRatePresent.TextChanged
        If Not txtPenaltyRatePresent.Text = "" Then
            Dim Total As Decimal = If(Decimal.TryParse(txtTotalAssessmentValuePresent.Text, Total), Total, 0)
            Total = RPT.ApplyPenalty(Total)
            txtPaymentPresent.Text = Total * 0.01
        End If
    End Sub

    Private Sub txtDiscountPresent_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDiscountPresent.KeyPress

        Dim exsitingDiscount As String = txtDiscountPresent.Text
        If exsitingDiscount.Length > 0 Then
            exsitingDiscount = exsitingDiscount.Substring(0, exsitingDiscount.Length - 1)
        End If
        Dim discount As String = e.KeyChar
        txtDiscountPresent.Text = ""
        txtDiscountPresent.Text = exsitingDiscount & discount & "%"
        txtDiscountPresent.SelectionStart = txtDiscountPresent.Text.Length - 1
        e.Handled = True
    End Sub
    Private Sub txtDiscountPresent_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscountPresent.KeyDown
        If e.KeyCode = Keys.Back Then
            If txtDiscountPresent.Text.Length > 1 Then
                txtDiscountPresent.Text = txtDiscountPresent.Text.Remove(txtDiscountPresent.Text.Length - 2, 1)
                txtDiscountPresent.SelectionStart = txtDiscountPresent.Text.Length - 1
            End If
            e.SuppressKeyPress = True
        End If
    End Sub
    Private Sub txtPenaltyRatePresent_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPenaltyRatePresent.KeyPress

        Dim existingPenalty As String = txtPenaltyRatePresent.Text
        If existingPenalty.Length > 0 Then
            existingPenalty = existingPenalty.Substring(0, existingPenalty.Length - 1)
        End If
        Dim discount As String = e.KeyChar
        txtPenaltyRatePresent.Text = ""
        txtPenaltyRatePresent.Text = existingPenalty & discount & "%"
        txtPenaltyRatePresent.SelectionStart = txtPenaltyRatePresent.Text.Length - 1
        e.Handled = True
    End Sub
    Private Sub txtPenaltyRatePresent_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPenaltyRatePresent.KeyDown
        If e.KeyCode = Keys.Back Then
            If txtPenaltyRatePresent.Text.Length > 1 Then
                txtPenaltyRatePresent.Text = txtPenaltyRatePresent.Text.Remove(txtPenaltyRatePresent.Text.Length - 2, 1)
                txtPenaltyRatePresent.SelectionStart = txtPenaltyRatePresent.Text.Length - 1
            End If
            e.SuppressKeyPress = True
        End If
    End Sub
    Public Property PrintThe As String
    Private Sub ToolStripButton7_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        subTriggerButtonPrint(dgvTransactionList)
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
LOWER(b.[Name]) LIKE '%Real Property Tax%' And a.[Version] = " & varTransactionApprovalVersion & ""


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
                              "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Real Property Tax%'"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt32(0)
                Else
                    Throw New Exception("Approval Error: Please verify if an approval for 'Real Property Tax' exists. If none, please add the necessary approval. If the issue persists, contact your system administrator or support provider.")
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
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Real Property Tax%' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion "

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

                End If

                'Else if the status is not posted
            Else
                HideApprovalButtons()
            End If
        End If
    End Sub
    Private Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
        Dim reasonForRejection As String = String.Empty
        Try
            If dgvTransactionList.CurrentCell Is Nothing Then
                MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MessageBox.Show("Are you sure you want to reject this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                reasonForRejection = InputBox("Please provide a reason for rejection:", "Rejection Reason")
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

                Try
                    Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
                                                  "Status = 'Rejected' " &
                                                  "WHERE ID = @ID"
                    Dim apArUpdateParameters As SqlParameter() = {
                    New SqlParameter("@ID", dgvTransactionList.Item(0, dgvTransactionList.CurrentRow.Index).Value)
                }

                    If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                        Throw New Exception("Failed to update [Transaction Table] table.")
                    End If
                    Dim approvalAuditCommand As String = "INSERT INTO [Approval Audit] ([Link ID], [Rejection Date],[Remarks],[Created By],[Created Date]) " &
                                   "VALUES (@LinkID, GETDATE(), @Remarks, @CreatedBy, GETDATE())"

                    Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
                New SqlParameter("@Remarks", reasonForRejection),
                New SqlParameter("@CreatedBy", strUser)
            }

                    If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                        Throw New Exception("Failed to update [Approval Audit] table.")
                    End If

                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()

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

        If dgvTransactionList.CurrentCell Is Nothing Then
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
                        approvalProgress -= 1
                    End If

                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                    "[Approval Progress] = @DocumentType " &
                                    "WHERE ID = @ID"
                End If

                Dim apArUpdateParameters As SqlParameter() = {
                New SqlParameter("@ID", varID),
                New SqlParameter("@DocumentType", approvalProgress),
                    New SqlParameter("@postingDate", postingDate)
            }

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

                If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                    Throw New Exception("Failed to update [Approval Audit] table.")
                End If

                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()
                Load_dgvSearchFields()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                connectionSQL.Close()
            End Try
        End If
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


        Dim strStoredProcedure() As String = {"SP_RealPropertyTax"}
        Dim strSqlParameter() As String = {"@linkID"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"Real_Property_Tax.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "Real Property Tax")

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

    Private Sub HideApprovalButtons()
        btnApprove.Visible = False
        btnReject.Visible = False
    End Sub
    Private Sub ShowApprovalButtons()
        btnApprove.Visible = True
        btnReject.Visible = True
    End Sub


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    'Private Sub txtTotalAssessmentValuePresent_TextChanged(sender As Object, e As EventArgs) Handles txtTotalAssessmentValuePresent.TextChanged
    '    Dim totalAssessedValue As Decimal = If(Decimal.TryParse(txtTotalAssessmentValuePresent.Text, totalAssessedValue), totalAssessedValue, 0)
    '    Dim TaxValue As Decimal = If(Decimal.TryParse(txtPaymentPresent.Text, TaxValue), TaxValue, 0)
    'End Sub
End Class