Imports System.Data.SqlClient
Imports System.Web.UI.WebControls.Expressions
Imports System.Windows.Controls
Imports System.Windows.Documents
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar
Imports GemBox.Pdf.Objects
Imports Org.BouncyCastle.Asn1.Cms

Public Class frmRealPropertyTaxOR
    Dim strSQL, Navigation_Status As String
    Dim dt As DataTable
    Dim dtOwnedProperty As DataTable
    Dim dtProperty As DataTable
    Dim dtFirstProperty As DataTable
    Dim dtTransaction As DataTable
    Dim dtListofAllProperty As DataTable
    Dim dtCurrentProperty As DataTable
    Dim LatestOnly As Boolean
    Dim CurrentGR As Int16
    Dim IsPaid As Boolean
    Private Sub frmRealPropertyTaxOR_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        SetPanelBackgroundImages()

        ComboBoxHelper.FillComboBoxDistinct(cbxOwner, "Owner ID", "Property Tax Declaration")
        Load_dgvTransactionList()
        txtGrandTotal.Text = 0.00
        dgvPayment.ForeColor = Color.Black
        dgvOwnedPropertyList.ForeColor = Color.Black
        dgvPropertyList.ForeColor = Color.Black
        dgvTransactionList.ForeColor = Color.Black
        dgvCurrentYear.ForeColor = Color.Black

    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()


        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If



    End Sub

    Private Sub Load_dgvTransactionList()
        strSQL = "
                    Select DISTINCT [Customer Name],[T.D.No.]
                    FROM [Transaction Table]
                    WHERE [Ap AR] = 'RPT'
                    "
        dtListofAllProperty = funExecuteQuery(strSQL)
        dgvTransactionList.DataSource = dtListofAllProperty
    End Sub
    Private Sub Load_dgvOwnedProperty()
        strSQL = "
                    Select DISTINCT [T.D.No.]
                    FROM [Property Tax Declaration]
                    WHERE [Owner ID] = '" & cbxOwner.Text & "'
                 "
        dgvOwnedPropertyList.Columns.Clear()
        dtOwnedProperty = funExecuteQuery(strSQL)
        If dgvOwnedPropertyList.Columns IsNot Nothing Then
            dgvOwnedPropertyList.Columns.Add("T.D.No.", "T.D.No.")
        End If

        If dtOwnedProperty.Rows.Count > 0 Then
            For i = 0 To dtOwnedProperty.Rows.Count - 1
                dgvOwnedPropertyList.Rows.Add(dtOwnedProperty(i)("T.D.No."))
            Next
        End If

    End Sub

    Private Sub btnAddSubClassification_Click(sender As Object, e As EventArgs)

    End Sub
    Private Sub Load_dgvPropertyList()

    End Sub

    Private Sub cbxOwner_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxOwner.SelectedIndexChanged
        Load_dgvOwnedProperty()
    End Sub
    Private Sub dgvOwnedPropertyList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvOwnedPropertyList.CellContentClick
        Load_AllTable()
    End Sub

    Private Sub ClickFirstRowFirstColumn()
        ' Check if the DataGridView has at least one row and one column
        If dgvOwnedPropertyList.Rows.Count > 0 AndAlso dgvOwnedPropertyList.Columns.Count > 0 Then
            ' Set the current cell to the first row and first column (0-indexed)
            dgvOwnedPropertyList.CurrentCell = dgvOwnedPropertyList.Rows(0).Cells(0)

            ' Programmatically trigger the CellClick event
            Dim cellEventArgs As New DataGridViewCellEventArgs(0, 0) ' (columnIndex, rowIndex)
            dgvOwnedPropertyList_CellContentClick(dgvOwnedPropertyList, cellEventArgs)
        Else
            MessageBox.Show("No rows or columns available.")
        End If
    End Sub

    Private Sub Load_AllTable()
        LoadPropertyListColumn()
        LoadCurrentPropertyListColumn()
        'Check if you Pas Due's
        dgvPropertyList.Rows.Clear()
        If Func_SameYear_Checker(dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value) = False Then
            If IsPaid = False Then
                'Load That Past Due
                Load_First_PastDue()
                Load_pastDue_Properties()

            ElseIf IsPaid = True Then
                Load_pastDue_Properties()
            End If
            Received_Amount(dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value, FuncGetGeneralRevision())
            Load_ListOfProperty_CurrentYear(FuncGetGeneralRevision())
        ElseIf Func_SameYear_Checker(dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value) = True Then
            LatestOnly = True
            LoadPropertyListColumn()
            LoadCurrentPropertyListColumn()
            Received_Amount(dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value, FuncGetGeneralRevision())
            Load_ListOfProperty_CurrentYear(FuncGetGeneralRevision())
        Else
            MessageBox.Show("Paid is not Recognize")
        End If
    End Sub




    Private Sub Load_First_PastDue()
        Dim TDNumber = dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value
        Dim dtDetails As DataTable
        Dim AssessmentValue As DataTable
        Dim GR = funGetServerDateTime().ToString("yyyy")
        strSQL = "  SELECT Top 1 Paid, [T.D.No.], [General Revision],[Remaining Balance], [Installment ID],Paid,[Created Date],[Advanced Year],[Amount Received]
                    FROM [Transaction Table]
                    WHERE [T.D.No.] =  " & dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value & "
                    ORDER BY [Created By] DESC;"
        dtTransaction = funExecuteQuery(strSQL)
        strSQL = "
                    Select [Owner ID],[Owner Address],[Block Number],[Lot Number] , [T.D.No.],[General Revision]
                    FROM [Property Tax Declaration]
                    WHERE [T.D.No.] = " & TDNumber & " and [General Revision] = " & dtTransaction(0)("General Revision") & "
                 "
        dtDetails = funExecuteQuery(strSQL)
        Dim YearDiff As Int16
        Dim FirstGR As Date = dtTransaction(0)("Created Date")
        Dim NextGR As Int16 = FuncGetNextGR(FuncGet_CreatedDate(TDNumber))
        YearDiff = (CurrentGR - NextGR)
        If YearDiff > 0 Then
            YearDiff = (CurrentGR - NextGR)
        Else
            YearDiff = 1
        End If
        Dim Penalty As Decimal
        Dim land As Decimal = FuncGet_LandValue(TDNumber, GR)
        Dim improvement As Decimal = FuncGet_ImprovementValue(TDNumber, GR)
        Dim totalvalue As Decimal = land + improvement

        If dtDetails(0)("General Revision") < FuncGet_AdvanceYear(TDNumber) Then
            Penalty = (((totalvalue * 0.01) * 0.02) * ((NextGR - GR) * 12)) * YearDiff
        ElseIf dtDetails(0)("General Revision") = FuncGet_AdvanceYear(TDNumber) Then
            Penalty = (((totalvalue * 0.01) * 0.02) * ((NextGR - (FuncGet_AdvanceYear(TDNumber))) * 12)) * YearDiff
        ElseIf dtDetails(0)("General Revision") > FuncGet_AdvanceYear(TDNumber) Then
            If NextGR > dtTransaction(0)("Advanced Year") Then
                Penalty = ((((totalvalue * 0.01) * 0.02) * ((NextGR - (FuncGet_AdvanceYear(TDNumber))) * 12))) * YearDiff
            Else
                Penalty = 0
            End If
        Else
            Penalty = 0
        End If
        If dtDetails.Rows IsNot Nothing Then
            For i = 0 To dtDetails.Rows.Count - 1
                Dim row As DataRow = dtDetails.Rows(i)
                dgvPropertyList.Rows.Add(row("Owner ID"),
                                         row("Owner Address"),
                                         row("Lot Number"),
                                         row("Block Number"),
                                         row("T.D.No."),
                                         FuncGet_LandValue(TDNumber, GR),
                                         FuncGet_ImprovementValue(TDNumber, GR),
                                         FuncGet_LandValue(TDNumber, GR) + FuncGet_ImprovementValue(TDNumber, GR),
                                         "" & FirstGR.ToString("yyyy") & "-" & NextGR & "",
                                         i + 1,
                                         0,
                                         FuncGet_LandValue(TDNumber, GR) + FuncGet_ImprovementValue(TDNumber, GR),
                                         Penalty,
                                         ((((FuncGet_LandValue(TDNumber, FirstGR) + FuncGet_ImprovementValue(TDNumber, GR)) * 0.01) * (NextGR - FirstGR.ToString("yyyy"))) * YearDiff) + (((((FuncGet_LandValue(TDNumber, GR) + FuncGet_ImprovementValue(TDNumber, GR)) * 0.01) * 0.02) * ((NextGR - FirstGR.ToString("yyyy")) * 12)) * YearDiff))

            Next

        End If










    End Sub
    Private Function FuncGet_AdvanceYear(TDNumber)
        strSQL = "
                      SELECT [Advanced Year]
                        FROM [Transaction Table]
                        Where [T.D.No.] = " & TDNumber & "
                 "
        dt = funExecuteQuery(strSQL)
        Return dt(0)(0)
    End Function
    Private Function FuncGet_CreatedDate(TDNumber)
        strSQL = "
                      SELECT [Created Date]
FROM [Transaction Table]
Where [T.D.No.] = " & TDNumber & "
                 "
        dt = funExecuteQuery(strSQL)
        Return dt(0)(0)
    End Function
    Private Function FuncGetNextGR(year As Date)
        strSQL = "
Select Top 1 [General Revision Date(Year)]
FROM [General Revision]
WHERE [General Revision Date(Year)] > " & year.ToString("yyyy") & "
"
        dt = funExecuteQuery(strSQL)
        Return dt(0)(0)
    End Function
    Private Sub LoadPropertyListColumn()
        If dgvPropertyList.ColumnCount = 0 Then
            dgvPropertyList.Columns.Add("Owner ID", "Owner ID")
            dgvPropertyList.Columns.Add("Owner Address", "Owner Address")
            dgvPropertyList.Columns.Add("Lot Number", "Lot Number")
            dgvPropertyList.Columns.Add("Block Number", "Block Number")
            dgvPropertyList.Columns.Add("T.D.No.", "T.D.No.")
            dgvPropertyList.Columns.Add("land", "land")
            dgvPropertyList.Columns.Add("improvement", "improvement")
            dgvPropertyList.Columns.Add("TotalAssessedValue", "TotalAssessedValue")
            dgvPropertyList.Columns.Add("Tax Due", "Tax Due")
            dgvPropertyList.Columns.Add("Number", "Number")
            dgvPropertyList.Columns.Add("Payment", "Payment")
            dgvPropertyList.Columns.Add("Full Payment", "Full Payment")
            dgvPropertyList.Columns.Add("Penalty", "Penalty")
            dgvPropertyList.Columns.Add("Total", "Total")
        End If
    End Sub
    Private Sub LoadCurrentPropertyListColumn()
        If dgvCurrentYear.ColumnCount = 0 Then
            dgvCurrentYear.Columns.Add("Owner ID", "Owner ID")
            dgvCurrentYear.Columns.Add("Owner Address", "Owner Address")
            dgvCurrentYear.Columns.Add("Lot Number", "Lot Number")
            dgvCurrentYear.Columns.Add("Block Number", "Block Number")
            dgvCurrentYear.Columns.Add("T.D.No.", "T.D.No.")
            dgvCurrentYear.Columns.Add("land", "land")
            dgvCurrentYear.Columns.Add("improvement", "improvement")
            dgvCurrentYear.Columns.Add("TotalAssessedValue", "TotalAssessedValue")
            dgvCurrentYear.Columns.Add("Tax Due", "Tax Due")
        End If
    End Sub
    Private Sub Received_Amount(TDNumber, General_Revision_Year)
        strSQL = "
                    SELECT [Amount Received],[Remaining Balance]
                    FROM [Transaction Table]
                    WHERE [T.D.No.] = '" & TDNumber & "' and [General Revision] = " & General_Revision_Year & "
                  "
        dgvPayment.Rows.Clear()
        dt = funExecuteQuery(strSQL)
        If dgvPayment.Columns.Count = 0 Then
            dgvPayment.Columns.Add("Amount Paid", "Amount Paid")
        End If
        If dgvPayment.Rows IsNot Nothing Then
            For i = 0 To dt.Rows.Count - 1
                dgvPayment.Rows.Add(dt(i)("Amount Received"))
            Next
        Else
            txtGrandTotal.Text = txtGrandTotal.Text + dt(0)("Remaining Balance")

        End If
    End Sub

    Private Sub Load_pastDue_Properties()
        Dim CurrentGR = CInt(funGetServerDateTime().ToString("yyyy"))
        strSQL = "  SELECT Top 1 Paid, [T.D.No.], [General Revision],[Remaining Balance], [Installment ID],Paid,[Created Date],[Advanced Year],[Amount Received]
                    FROM [Transaction Table]
                    WHERE [T.D.No.] =  " & dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value & "
                    ORDER BY [Created By] DESC;"
        dtTransaction = funExecuteQuery(strSQL)
        strSQL = "
                            SELECT *
                            FROM [Property Tax Declaration]
                            WHERE [T.D.No.] = " & dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value & " and 
                                  [General Revision] >= " & dtTransaction(0)("General Revision") & "
                        "
        dtProperty = funExecuteQuery(strSQL)
        If Not dtProperty.Rows Is Nothing Then
            For i = 0 To dtProperty.Rows.Count - 2
                strSQL = "Select [Assessment Value]
                                  FROM [Tax Declaration Property]
                                  WHERE Kind = 'LAND' and [T.D.No.]= " & dtProperty(i)("T.D.No.") & ""
                dt = funExecuteQuery(strSQL)
                Dim land As Decimal
                If dt.Rows.Count = 0 Then
                    land = 0.00
                Else
                    land = dt(0)(0)
                End If
                strSQL = "Select [Assessment Value]
                                  FROM [Tax Declaration Property]
                                  WHERE Kind = 'IMPROVEMENT' and [T.D.No.]= " & dtProperty(0)("T.D.No.") & ""
                dt = funExecuteQuery(strSQL)
                Dim improvement As Decimal
                If dt.Rows.Count = 0 Then
                    improvement = 0.00
                Else
                    improvement = dt(0)(0)
                End If
                Dim totalvalue As Decimal = land + improvement
                If dgvPropertyList.ColumnCount = 0 Then
                    dgvPropertyList.Columns.Add("Owner ID", "Owner ID")
                    dgvPropertyList.Columns.Add("Owner Address", "Owner Address")
                    dgvPropertyList.Columns.Add("Lot Number", "Lot Number")
                    dgvPropertyList.Columns.Add("Block Number", "Block Number")
                    dgvPropertyList.Columns.Add("T.D.No.", "T.D.No.")
                    dgvPropertyList.Columns.Add("land", "land")
                    dgvPropertyList.Columns.Add("improvement", "improvement")
                    dgvPropertyList.Columns.Add("TotalAssessedValue", "TotalAssessedValue")
                    dgvPropertyList.Columns.Add("Tax Due", "Tax Due")
                    dgvPropertyList.Columns.Add("Number", "Number")
                    dgvPropertyList.Columns.Add("Payment", "Payment")
                    dgvPropertyList.Columns.Add("Full Payment", "Full Payment")
                    dgvPropertyList.Columns.Add("Penalty", "Penalty")
                    dgvPropertyList.Columns.Add("Total", "Total")
                End If
                If dtProperty.Rows.Count > 1 Then
                    Dim YearDiff As Int16
                    Dim GR As Decimal = dtProperty(i)("General Revision")
                    Dim NextGR As Decimal = dtProperty(i + 1)("General Revision")
                    YearDiff = (CurrentGR - NextGR)
                    If YearDiff > 0 Then
                        YearDiff = (CurrentGR - NextGR)
                    Else
                        YearDiff = 1
                    End If
                    Dim Penalty As Decimal
                    If dtProperty(i)("General Revision") > dtTransaction(0)("Advanced Year") Then
                        Penalty = (((totalvalue * 0.01) * 0.02) * ((NextGR - GR) * 12)) * YearDiff
                    ElseIf dtProperty(i)("General Revision") = dtTransaction(0)("Advanced Year") Then
                        Penalty = (((totalvalue * 0.01) * 0.02) * ((NextGR - (dtTransaction(0)("Advanced Year"))) * 12)) * YearDiff
                    ElseIf dtProperty(i)("General Revision") < dtTransaction(0)("Advanced Year") Then
                        If NextGR > dtTransaction(0)("Advanced Year") Then
                            Penalty = ((((totalvalue * 0.01) * 0.02) * ((NextGR - (dtTransaction(0)("Advanced Year"))) * 12))) * YearDiff
                        Else
                            Penalty = 0
                        End If
                    Else
                        Penalty = 0
                    End If

                    dgvPropertyList.Rows.Add(dtProperty(i)("Owner ID"),
                                             dtProperty(i)("Owner Address"),
                                             dtProperty(i)("Lot Number"),
                                             dtProperty(i)("Block Number"),
                                             dtProperty(i)("T.D.No."),
                                             land,
                                             improvement,
                                             totalvalue,
                                             "" & GR & " - " & NextGR - 1 & " ", 'TAX DUE
                                             i + 1,'INSTALLMENT NUMBER
                                             ((totalvalue * 0.01) * ((NextGR) - (GR))) * YearDiff, 'INSTALLMENT PAYMENT
                                             totalvalue,'FULL PAYMENT
                                             Penalty,'PENALTY
                                             (((totalvalue * 0.01) * (NextGR - GR)) * YearDiff) + ((((totalvalue * 0.01) * 0.02) * ((NextGR - GR) * 12)) * YearDiff))
                End If

            Next


        End If
    End Sub

    Private Function Func_SameYear_Checker(TDNumber)
        strSQL = "Select Top 1 [T.D.No.], Paid,[Remaining Balance]
                  FROM [Transaction Table]
                  WHERE [T.D.No.] = '" & TDNumber & "' and
                        [Property Tax Due] < " & funGetServerDateTime().ToString("yyyy") & "
                  ORDER BY [Created Date] DESC "
        dt = funExecuteQuery(strSQL)
        If Not dt.Rows.Count = 0 Then
            IsPaid = dt(0)("Paid")
            If IsPaid = False Then
                Dim a = dt(0)("Remaining Balance")
                txtGrandTotal.Text = txtGrandTotal.Text + a
            End If
            LatestOnly = True
            Return False
        Else
            LatestOnly = False
            Return True
        End If
    End Function

    Private Function FuncGetGeneralRevision()
        strSQL = "
                    SELECT Top 1 [General Revision Date(Year)]
                    FROM [General Revision]
                    ORDER BY ID DESC
                "
        dt = funExecuteQuery(strSQL)
        Return dt(0)(0)
    End Function

    Private Sub Load_ListOfProperty_CurrentYear(General_Revision_Year)
        'Dim ctotalvalue As Decimal = cland + cimprovement

        strSQL = "Select [Owner ID],
							[Owner Address],[Lot Number],
							[Block Number],
							[Property Tax Declaration].[T.D.No.],
							[Assessed Value]
                  FROM  [Property Tax Declaration] 
				  WHERE [General Revision] =  " & General_Revision_Year & " And [Owner ID] = '" & cbxOwner.Text & "'"
        dtCurrentProperty = funExecuteQuery(strSQL)
        If Not dtCurrentProperty.Rows.Count = 0 Then
            dgvCurrentYear.Rows.Clear()
            dgvCurrentYear.Rows.Add(dtCurrentProperty(0)("Owner ID"),
                                             dtCurrentProperty(0)("Owner Address"),
                                             dtCurrentProperty(0)("Lot Number"),
                                             dtCurrentProperty(0)("Block Number"),
                                             dtCurrentProperty(0)("T.D.No."),
                                             FuncGet_LandValue(dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value, FuncGetGeneralRevision()),
                                             FuncGet_ImprovementValue(dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value, FuncGetGeneralRevision),
                                             dtCurrentProperty(0)("Assessed Value"),
                                             FuncGetGeneralRevision()) 'TAX DUE

        End If
    End Sub

    Private Function FuncGet_ImprovementValue(TD_Number, GeneralRevision_Year)
        strSQL = "Select [Assessment Value]
          FROM [Tax Declaration Property]
          WHERE Kind = 'IMPROVEMENT' and [T.D.No.]= " & TD_Number & " and [General Revision] = " & GeneralRevision_Year & ""
        dt = funExecuteQuery(strSQL)
        Dim improvementValue As Decimal
        If dt.Rows.Count = 0 Then
            improvementValue = 0.00
        Else
            improvementValue = dt(0)(0)
        End If
        Return improvementValue
    End Function
    Private Function FuncGet_LandValue(TD_Number, GeneralRevision_Year)

        strSQL = "Select [Assessment Value]
          FROM [Tax Declaration Property]
          WHERE Kind = 'LAND' and [T.D.No.]= " & TD_Number & "  and [General Revision] = " & GeneralRevision_Year & ""
        dt = funExecuteQuery(strSQL)
        Dim landValue As Decimal
        If dt.Rows.Count = 0 Then
            landValue = 0.00
        Else
            landValue = dt(0)(0)
        End If
        Return landValue
    End Function






    Private Sub GetDueDate()
        strSQL = "Select [General Revision] FROM [Property Tax Declaration]"
    End Sub

    Private Sub rdbFullPayment_CheckedChanged(sender As Object, e As EventArgs)
        If dgvOwnedPropertyList.SelectedRows.Count > 0 Then
            strSQL = "
                    SELECT [Amount Received] 
                    FROM [Transaction Table]
                    WHERE [T.D.No.] = " & dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value & "
                  "
            dgvPayment.Rows.Clear()
            dt = funExecuteQuery(strSQL)
            If dgvPayment.Columns.Count = 0 Then
                dgvPayment.Columns.Add("Amount Paid", "Amount Paid")
            End If
            If dgvPayment.Rows IsNot Nothing Then
                For i = 0 To dt.Rows.Count - 1
                    dgvPayment.Rows.Add(dt(i)("Amount Received"))
                Next
            End If
        End If
    End Sub

    Private Sub dgvPayment_CellContentClick(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles dgvPayment.RowsAdded
        Dim GrandTotal As Decimal
        GrandTotal = 0
        For i = 0 To dgvPayment.RowCount - 1
            GrandTotal = GrandTotal + dgvPayment.Rows(i).Cells("Amount Paid").Value
        Next
        txtGrandTotal.Text = txtGrandTotal.Text - GrandTotal
    End Sub

    Private Sub txtAmountReceived_TextChanged(sender As Object, e As EventArgs) Handles txtAmountReceived.TextChanged
        Dim total As Decimal = If(Decimal.TryParse(txtAmountReceived.Text, total), total, 0)
        txtAmountInWords.Text = AmountToWords.ConvertAmountToWords(total)
        Dim GrandTotal As Decimal
        GrandTotal = 0
        For i = 0 To dgvPayment.RowCount - 1
            GrandTotal = GrandTotal + dgvPayment.Rows(i).Cells("Amount Paid").Value
        Next

        txtGrandTotal.Text = ((dgvCurrentYear.Rows(0).Cells("TotalAssessedValue").Value * 0.01)) - total


    End Sub


    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim CurrentDate As Date = funGetServerDateTime()
        Dim Installation, FullPayment As Decimal
        Dim PreviousPayment As Decimal = If(Decimal.TryParse(txtPreviousPayment.Text, PreviousPayment), PreviousPayment, 0)
        Dim Paid As Boolean
        Dim Advance As Decimal
        If txtAdvance.Text Is Nothing Then
            If txtAdvance.Text > 0 Then
                Advance = txtAdvance.Text / dgvCurrentYear.Rows(0).Cells("TotalAssessedValue").Value
            Else
                Advance = 0
            End If
        Else
            Advance = 0
        End If

        If txtGrandTotal.Text = 0 Then
            Paid = True
        Else
            Paid = False
        End If
        If rdbFullPayment.Checked = True Then
            Installation = 0
            FullPayment = txtAmountReceived.Text
        Else
            Installation = txtAmountInWords.Text
            FullPayment = 0
        End If
        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

                Try


                    If LatestOnly = False Then
                        Dim apArInsertCommand As String = "INSERT INTO [Transaction Table]
                                              ([Customer Name],
                                              [Municipality],
                                              [Ap AR],
                                              [Previous Payment],
                                              [Amount in Words],
                                              [Amount Received],
                                              [Check Number],
                                              [T.D.No.],
                                              [Created by],
                                              [Created Date],
                                              Paid,
                                              [Advance Year],
                                              Active)  
                                       VALUES (@Owner,
                                               @Municipality,
                                               @APAR,
                                               @PrevPayment,
                                               @AmountToWords,
                                               @AmountReceived,
                                               @CheckNumber,
                                               @TDNo,
                                               @Createdby,
                                               @CreatedDate,
                                               @Paid,
                                               @Advance,
                                               @Active)"
                        Dim apArParameters As SqlParameter() = {
                 New SqlParameter("@Owner", cbxOwner.Text),
                 New SqlParameter("@Municipality", txtMunicipality.Text),
                 New SqlParameter("@APAR", "RPT"),
                 New SqlParameter("@PrevPayment", PreviousPayment),
                 New SqlParameter("@AmountToWords", txtAmountInWords.Text),
                 New SqlParameter("@AmountReceived", txtAmountReceived.Text),
                 New SqlParameter("@CheckNumber", txtCheckNumber.Text),
                 New SqlParameter("@TDNo", dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value),
                 New SqlParameter("@Createdby", strUser),
                 New SqlParameter("@CreatedDate", CurrentDate),
                 New SqlParameter("@Paid", Paid),
                 New SqlParameter("@Advance", Advance),
                 New SqlParameter("@Active", 1)}

                        If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Table] table.")
                        End If



                        For i = 0 To dgvPropertyList.Rows.Count - 2
                            Dim InsertCommand3 As String = "INSERT INTO [Transaction Property]
                                              ([Owner]
                                              ,[Location]
                                              ,[Lot And Block]
                                              ,[T.D.No.]
                                              ,[Land Price]
                                              ,[Improvement Price]
                                              ,[Total Assessed Value]
                                              ,[Tax Due]
                                              ,[Installment No.]
                                              ,[Installment Payment]
                                              ,[Full Payment]
                                              ,[Penalty]
                                              ,[Requested By]
                                              ,[Created Date]
                                              ,[General Revision]
                                              ,[Created By])  
                                       VALUES (@Owner
                                               ,@Location
                                               ,@LotAndBlock
                                               ,@TDNo
                                               ,@LandPrice
                                               ,@ImprovementPrice
                                               ,@TotalAssessedValue
                                               ,@TaxDue
                                               ,@InstallmentNo
                                               ,@InstallmentPayment
                                               ,@FullPayment
                                               ,@Penalty
                                               ,@RequestedBy
                                               ,@CreatedDate
                                               ,@GR
                                               ,@CreatedBy);"
                            Dim Parameters3 As SqlParameter() = {
                                    New SqlParameter("@Owner", dgvCurrentYear.Rows(i).Cells("Owner ID").Value),
                                    New SqlParameter("@Location", dgvCurrentYear.Rows(i).Cells("Owner Address").Value),
                                    New SqlParameter("@LotAndBlock", "Block" & dgvCurrentYear.Rows(i).Cells("Lot Number").Value & ",Lot " & dgvCurrentYear.Rows(i).Cells("Block Number").Value & ""),
                                    New SqlParameter("@TDNo", dgvCurrentYear.Rows(i).Cells("T.D.No.").Value),
                                    New SqlParameter("@LandPrice", dgvCurrentYear.Rows(i).Cells("land").Value),
                                    New SqlParameter("@ImprovementPrice", dgvCurrentYear.Rows(i).Cells("improvement").Value),
                                    New SqlParameter("@TotalAssessedValue", dgvCurrentYear.Rows(i).Cells("TotalAssessedValue").Value),
                                    New SqlParameter("@TaxDue", dgvCurrentYear.Rows(i).Cells("Tax Due").Value),
                                    New SqlParameter("@InstallmentNo", i + 1),
                                    New SqlParameter("@InstallmentPayment", Installation),
                                    New SqlParameter("@FullPayment", FullPayment),
                                    New SqlParameter("@Penalty", dgvCurrentYear.Rows(i).Cells("Penalty").Value),
                                    New SqlParameter("@RequestedBy", strUser),
                                    New SqlParameter("@CreatedDate", CurrentDate),
                                    New SqlParameter("@GR", CurrentDate.ToString("yyyy")),
                                    New SqlParameter("@CreatedBy", strUser)
                                }

                            If Not funExecuteNoneQueryTransaction(InsertCommand3, Parameters3, transaction) Then
                                Throw New Exception("Failed to insert into [Transaction Table] table.")
                            End If
                        Next
                        For i = 0 To dgvPropertyList.Rows.Count - 2
                            Dim InsertCommand2 As String = "INSERT INTO [Transaction Property]
                                                                      (Owner
                                                                      ,[Location]
                                                                      ,[Lot And Block]
                                                                      ,[T.D.No.]
                                                                      ,[Land Price]
                                                                      ,[Improvement Price]
                                                                      ,[Total Assessed Value]
                                                                      ,[Tax Due]
                                                                      ,[Installment No.]
                                                                      ,[Installment Payment]
                                                                      ,[Full Payment]
                                                                      ,[Penalty]
                                                                      ,[Total]
                                                                      ,[Requested By]
                                                                      ,[Created Date]
                                                                      ,[Created By])  
                                                               VALUES (@Owner
                                                                       ,@Location
                                                                       ,@LotAndBlock
                                                                       ,@TDNo
                                                                       ,@LandPrice
                                                                       ,@ImprovementPrice
                                                                       ,@TotalAssessedValue
                                                                       ,@TaxDue
                                                                       ,@InstallmentNo
                                                                       ,@InstallmentPayment
                                                                       ,@FullPayment
                                                                       ,@Penalty
                                                                       ,@Total
                                                                       ,@RequestedBy
                                                                       ,@CreatedDate
                                                                       ,@CreatedBy);"
                            Dim Parameters2 As SqlParameter() = {
                                                            New SqlParameter("@Owner", dgvPropertyList.Rows(i).Cells("Owner ID").Value),
                                                            New SqlParameter("@Location", dgvPropertyList.Rows(i).Cells("Owner Address").Value),
                                                            New SqlParameter("@LotAndBlock", "Block" & dgvPropertyList.Rows(i).Cells("Lot Number").Value.ToString() & ",Lot " & dgvPropertyList.Rows(i).Cells("Block Number").Value.ToString() & ""),
                                                            New SqlParameter("@TDNo", dgvPropertyList.Rows(i).Cells("T.D.No.").Value),
                                                            New SqlParameter("@LandPrice", dgvPropertyList.Rows(i).Cells("land").Value),
                                                            New SqlParameter("@ImprovementPrice", dgvPropertyList.Rows(i).Cells("improvement").Value),
                                                            New SqlParameter("@TotalAssessedValue", dgvPropertyList.Rows(i).Cells("TotalAssessedValue").Value),
                                                            New SqlParameter("@TaxDue", dgvPropertyList.Rows(i).Cells("Tax Due").Value),
                                                            New SqlParameter("@InstallmentNo", i + 1),
                                                            New SqlParameter("@InstallmentPayment", dgvPropertyList.Rows(i).Cells("Payment").Value),
                                                            New SqlParameter("@FullPayment", 0),
                                                            New SqlParameter("@Penalty", dgvPropertyList.Rows(i).Cells("Penalty").Value),
                                                            New SqlParameter("@Total", dgvPropertyList.Rows(i).Cells("Total").Value),
                                                            New SqlParameter("@RequestedBy", strUser),
                                                            New SqlParameter("@CreatedDate", CurrentDate),
                                                            New SqlParameter("@CreatedBy", strUser)
                                                        }

                            If Not funExecuteNoneQueryTransaction(InsertCommand2, Parameters2, transaction) Then
                                Throw New Exception("Failed to insert into [Transaction Table] table.")
                            End If
                        Next

                    Else
                        Dim apArInsertCommand As String = "INSERT INTO [Transaction Table]
                                              ([Customer Name],
                                              [Municipality],
                                              [Ap AR],
                                              [Previous Payment],
                                              [Amount in Words],
                                              [Amount Received],
                                              [Check Number],
                                              [T.D.No.],
                                              [Created by],
                                              [Created Date],
                                              Paid,
                                              [General Revision],
                                              [Advance Year],
                                              Active)  
                                       VALUES (@Owner,
                                               @Municipality,
                                               @APAR,
                                               @PrevPayment,
                                               @AmountToWords,
                                               @AmountReceived,
                                               @CheckNumber,
                                               @TDNo,
                                               @Createdby,
                                               @CreatedDate,
                                               @Paid,
                                               @GR,
                                               @Advance,
                                               @Active)"
                        Dim apArParameters As SqlParameter() = {
                                         New SqlParameter("@Owner", cbxOwner.Text),
                                         New SqlParameter("@Municipality", txtMunicipality.Text),
                                         New SqlParameter("@APAR", "RPT"),
                                         New SqlParameter("@PrevPayment", PreviousPayment),
                                         New SqlParameter("@AmountToWords", txtAmountInWords.Text),
                                         New SqlParameter("@AmountReceived", txtAmountReceived.Text),
                                         New SqlParameter("@CheckNumber", txtCheckNumber.Text),
                                         New SqlParameter("@TDNo", dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value),
                                         New SqlParameter("@Createdby", strUser),
                                         New SqlParameter("@CreatedDate", CurrentDate),
                                         New SqlParameter("@Paid", Paid),
                                         New SqlParameter("@GR", CurrentDate.ToString("yyyy")),
                                         New SqlParameter("@Advance", Advance),
                                         New SqlParameter("@Active", 1)
                        }

                        If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Table] table.")
                        End If


                        For i = 0 To dgvCurrentYear.Rows.Count - 1
                            Dim InsertCommand3 As String = "INSERT INTO [Transaction Property]
                                                                      ([Owner]
                                                                      ,[Location]
                                                                      ,[Lot And Block]
                                                                      ,[T.D.No.]
                                                                      ,[Land Price]
                                                                      ,[Improvement Price]
                                                                      ,[Total Assessed Value]
                                                                      ,[Tax Due]
                                                                      ,[Installment No.]
                                                                      ,[Installment Payment]
                                                                      ,[Full Payment]
                                                                      ,[Penalty]
                                                                      ,[Requested By]
                                                                      ,[Created Date]
                                                                      ,[Created By])  
                                                               VALUES (@Owner
                                                                       ,@Location
                                                                       ,@LotAndBlock
                                                                       ,@TDNo
                                                                       ,@LandPrice
                                                                       ,@ImprovementPrice
                                                                       ,@TotalAssessedValue
                                                                       ,@TaxDue
                                                                       ,@InstallmentNo
                                                                       ,@InstallmentPayment
                                                                       ,@FullPayment
                                                                       ,@Penalty
                                                                       ,@RequestedBy
                                                                       ,@CreatedDate
                                                                       ,@CreatedBy);"
                            Dim Parameters3 As SqlParameter() = {
                                                            New SqlParameter("@Owner", dgvCurrentYear.Rows(i).Cells("Owner ID").Value),
                                                            New SqlParameter("@Location", dgvCurrentYear.Rows(i).Cells("Owner Address").Value),
                                                            New SqlParameter("@LotAndBlock", "Block" & dgvCurrentYear.Rows(i).Cells("Lot Number").Value & ",Lot " & dgvCurrentYear.Rows(i).Cells("Block Number").Value & ""),
                                                            New SqlParameter("@TDNo", dgvCurrentYear.Rows(i).Cells("T.D.No.").Value),
                                                            New SqlParameter("@LandPrice", dgvCurrentYear.Rows(i).Cells("land").Value),
                                                            New SqlParameter("@ImprovementPrice", dgvCurrentYear.Rows(i).Cells("improvement").Value),
                                                            New SqlParameter("@TotalAssessedValue", dgvCurrentYear.Rows(i).Cells("TotalAssessedValue").Value),
                                                            New SqlParameter("@TaxDue", dgvCurrentYear.Rows(i).Cells("Tax Due").Value),
                                                            New SqlParameter("@InstallmentNo", i + 1),
                                                            New SqlParameter("@InstallmentPayment", Installation),
                                                            New SqlParameter("@FullPayment", FullPayment),
                                                            New SqlParameter("@Penalty", 0),
                                                            New SqlParameter("@RequestedBy", strUser),
                                                            New SqlParameter("@CreatedDate", CurrentDate),
                                                            New SqlParameter("@CreatedBy", strUser)
                                                        }

                            If Not funExecuteNoneQueryTransaction(InsertCommand3, Parameters3, transaction) Then
                                Throw New Exception("Failed to insert into [Transaction Table] table.")
                            End If
                        Next
                    End If

                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    connectionSQL.Close()
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString(), "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
        End Try


        Received_Amount(dgvOwnedPropertyList.SelectedRows(0).Cells("T.D.No.").Value, FuncGetGeneralRevision())

        SubChangeShowedBtn("Default")

        Load_dgvTransactionList()

    End Sub


    Private Sub SubChangeShowedBtn(Show As String)
        Navigation_Status = Show
        Select Case Show
            Case "Default"
                SubTriggerBtn(True, False, False, False, False)
            Case "Default2"
                SubTriggerBtn(True, True, False, False, False)
            Case "Editing"
                SubTriggerBtn(False, False, False, True, True)
            Case "Adding"
                SubTriggerBtn(False, False, False, True, True)
        End Select
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        SubChangeShowedBtn("Adding")
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub



    Private Sub btnRemoveProperty_Click(sender As Object, e As EventArgs) Handles btnRemoveProperty.Click
        If dgvPropertyList.SelectedRows.Count > -1 Then
            For Each row As DataGridViewRow In dgvPropertyList.SelectedRows
                If Not row.IsNewRow Then
                    dgvPropertyList.Rows.Remove(row)
                End If
            Next
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If dgvCurrentYear.SelectedRows.Count > -1 Then
            For Each row As DataGridViewRow In dgvCurrentYear.SelectedRows
                If Not row.IsNewRow Then
                    dgvCurrentYear.Rows.Remove(row)
                End If
            Next
        End If
    End Sub

    Private Sub dgvTransactionList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransactionList.CellContentClick
        cbxOwner.SelectedItem = dgvTransactionList.SelectedRows(0).Cells("Customer Name").Value
        ClickFirstRowFirstColumn()
    End Sub

    Private Sub rdbFullPayment_CheckedChanged_1(sender As Object, e As EventArgs) Handles rdbFullPayment.CheckedChanged
        If rdbFullPayment.Checked = True Then
            txtAmountReceived.Text = dgvCurrentYear.Rows(0).Cells("TotalAssessedValue").Value * 0.01
            txtAmountReceived.Enabled = False
        Else
            txtAmountReceived.Text = 0
            txtAmountReceived.Enabled = True
        End If
    End Sub

    Private Sub dgvCurrentYear_CellContentClick(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles dgvCurrentYear.RowsAdded
        Dim GrandTotal As Decimal
        GrandTotal = 0
        If dgvOwnedPropertyList.Rows IsNot Nothing Then
            For i = 0 To dgvPayment.RowCount - 1
                GrandTotal = GrandTotal + dgvPayment.Rows(i).Cells("Amount Paid").Value
            Next
        End If
        For i = 0 To dgvCurrentYear.RowCount - 1
            GrandTotal = GrandTotal + ((dgvCurrentYear.Rows(i).Cells("TotalAssessedValue").Value) * 0.01)
        Next
        txtGrandTotal.Text = GrandTotal
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles chbxAdvance.CheckedChanged
        If chbxAdvance.Checked = True Then
            txtAdvance.Enabled = True
        Else
            txtAdvance.Enabled = False
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub SubTriggerBtn(Add As Boolean, Edit As Boolean, Delete As Boolean, Save As Boolean, Cancel As Boolean)
        btnAdd.Enabled = Add
        btnEdit.Enabled = Edit
        btnDelete.Enabled = Delete
        btnSave.Enabled = Save
        btnCancel.Enabled = Cancel
    End Sub
End Class