Imports System.Data.Common
Imports System.Data.SqlClient
Imports Org.BouncyCastle.Ocsp
Imports System.Text
Imports System.Windows.Documents

Public Class frmTaxDeclaration
    Dim strSQL, Navigation_Status As String
    Dim dt As DataTable
    Dim dtPropertyList As DataTable
    Dim dtPIN As DataTable
    Dim pen As System.Drawing.Graphics
    Dim boolDataGridViewCellClick As Boolean
    Dim totalAsssessedValue As Decimal
    Dim taxable As Boolean
    Dim Propertytotal As Decimal
    Dim lngAccessID As Long = 44
    Private Sub frmTaxDeclaration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon


        SetPanelBackgroundImages()

        SubChangeShowedBtn("Default")
        ComboBoxHelper.FillToolStripComboBox(tstrpcbxGeneralRevision, "General Revision Date(Year)", "General Revision")
        ComboBoxHelper.FillComboBoxByQuery(cbxOwner, "COALESCE(Customer.[First Name]+', '+Customer.[Middle Name]+', '+Customer.[Last Name] , Customer.Name) As", "Full Name", "[Customer]")
        ComboBoxHelper.FillComboBoxByQuery(cbxAdminOrBen, " COALESCE(Customer.[First Name]+', '+Customer.[Middle Name]+', '+Customer.[Last Name] , Customer.Name) As ", "Full Name", "[Customer]")
        tstrpcbxGeneralRevision.Text = funGetServerDateTime().ToString("yyyy")
        ComboBoxHelper.FillComboBox_WithCondition(cbxClassification, "DISTINCT", "Classification", "[Property Classifications]", "WHERE [General Revision Year] = " & tstrpcbxGeneralRevision.Text & "")
        Load_dgvPropertyList()
        pen = Me.CreateGraphics()
        pen.DrawLine(Pens.Azure, 100, 100, 100, 100)
        If dgvSubProperty.Columns.Count = 0 Then
            dgvSubProperty.Columns.Add("Kind", "Kind")
            dgvSubProperty.Columns.Add("Classification", "Classification")
            dgvSubProperty.Columns.Add("Area", "Area")
            dgvSubProperty.Columns.Add("Market Value", "Market Value")
            dgvSubProperty.Columns.Add("Actual Use", "Actual Use")
            dgvSubProperty.Columns.Add("Assessment Level", "Assessment Level")
            dgvSubProperty.Columns.Add("Assessment Value", "Assessment Value")
        End If


        If Me.ClientSize.Width > 100 Then



            Dim remainingWidth As Integer = Me.ClientSize.Width


            dgvPropertyList.Width = remainingWidth / 2.45
            pnlInput.Width = remainingWidth / 1.55


            dgvPropertyList.Left = 0
            pnlInput.Left = dgvPropertyList.Right
        End If



        dgvPropertyList.ForeColor = Color.Black
        dgvSubProperty.ForeColor = Color.Black


        With dgvPropertyList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

        End With
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If pnlInput IsNot Nothing Then
            pnlInput.BackgroundImage = resourcesManager.activeBackground
            pnlInput.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If
    End Sub

    Private Sub SubChangeShowedBtn(Show As String)
        Navigation_Status = Show
        Select Case Show
            Case "Default"
                SubTriggerBtn(True, False, False, False, False, False, True, True)
            Case "Default2"
                SubTriggerBtn(True, True, False, False, False, False, False, False)
            Case "Editing"
                SubTriggerBtn(False, False, False, True, True, True, False, False)
            Case "Adding"
                SubTriggerBtn(False, False, False, True, True, True, False, False)
        End Select
    End Sub
    Private Sub SubTriggerBtn(Add As Boolean, Edit As Boolean, Delete As Boolean, Save As Boolean, Cancel As Boolean, Inputs As Boolean, Searchfield As Boolean, ForSearchfield As Boolean)
        btnAddTaxDeclaration.Enabled = Add
        btnEditTaxDeclaration.Enabled = Edit
        btnDeleteTaxDeclaration.Enabled = Delete
        btnSaveTaxDeclaration.Enabled = Save
        btnCancelTaxDeclaration.Enabled = Cancel
        pnlInput.Enabled = Inputs
        dgvPropertyList.Enabled = Searchfield
    End Sub
    Private Sub Load_dgvSubProperty()
        strSQL = "
                   Select *
                   FROM [Tax Declaration Property]
                   Where [T.D.No.] = " & txtTDnumber.Text & " and [General Revision] >= " & funGetServerDateTime().ToString("yyyy") & " 
                 "
        If Not dt Is Nothing Then
            dt.Clear()
        End If
        dt = funExecuteQuery(strSQL)
        If dgvSubProperty.Columns.Count = 0 Then
            dgvPropertyList.Columns.Clear()
            dgvSubProperty.Columns.Add("Kind", "Kind")
            dgvSubProperty.Columns.Add("T.D.No.", "[T.D.No.")
            dgvSubProperty.Columns.Add("Classification", "Classification")
            dgvSubProperty.Columns.Add("Area", "Area")
            dgvSubProperty.Columns.Add("Market Value", "Market Value")
            dgvSubProperty.Columns.Add("Actual Use", "Actual Use")
            dgvSubProperty.Columns.Add("Assessment Level", "Assessment Level")
            dgvSubProperty.Columns.Add("Assessment Value", "Assessment Value")
        End If
        If dgvSubProperty.RowCount > -1 Then
            dgvSubProperty.Rows.Clear()
        End If
        If Not dt Is Nothing Then
            For i = 0 To dt.Rows.Count - 1
                dgvSubProperty.Rows.Add(dt(i)("Kind"), dt(i)("T.D.No."), dt(i)("Classification"), dt(i)("Area"), dt(i)("Market Value"), dt(i)("Actual Use"), dt(i)("Assessment Level"), dt(i)("Assessment Value"))
            Next
        End If
    End Sub
    Private Sub Load_dgvPropertyList()
        strSQL = "
                    SELECT *
                    FROM [Property Tax Declaration]
                    WHERE [General Revision] >= " & funGetServerDateTime().ToString("yyyy") & "
                 "
        dtPropertyList = funExecuteQuery(strSQL)
        dgvPropertyList.DataSource = dtPropertyList
        dgvPropertyList.Columns("ID").Visible = False
        dgvPropertyList.Columns("Type").Visible = False
        dgvPropertyList.Columns("Created by").Visible = False
        dgvPropertyList.Columns("Created Date").Visible = False
        dgvPropertyList.Columns("Class").Visible = False
        dgvPropertyList.Columns("Modified by").Visible = False
        dgvPropertyList.Columns("Modified date").Visible = False
    End Sub
    Private Sub btnAddTaxDeclaration_Click(sender As Object, e As EventArgs) Handles btnAddTaxDeclaration.Click
        If funAccess(lngAccessID, "[Add]") Then


            SubChangeShowedBtn("Adding")
            txtTDnumber.Enabled = True
            txtTDnumber.Clear()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEditTaxDeclaration_Click(sender As Object, e As EventArgs) Handles btnEditTaxDeclaration.Click
        If funAccess(lngAccessID, "Edit") Then


            SubChangeShowedBtn("Editing")
            txtTDnumber.Enabled = False
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        End If
    End Sub

    Private Sub btnDeleteTaxDeclaration_Click(sender As Object, e As EventArgs) Handles btnDeleteTaxDeclaration.Click
        SubChangeShowedBtn("Default")

    End Sub

    Private Sub btnCancelTaxDeclaration_Click(sender As Object, e As EventArgs) Handles btnCancelTaxDeclaration.Click
        SubChangeShowedBtn("Default")
    End Sub

    Private Sub btnCloseTaxDeclaration_Click(sender As Object, e As EventArgs) Handles btnCloseTaxDeclaration.Click
        Me.Close()
    End Sub

    Private Sub btnAddSubClassification_Click(sender As Object, e As EventArgs) Handles btnAddSubProperty.Click
        dgvSubProperty.Rows.Add(cbxKind.Text, cbxClassification.Text, txtAreaSize.Text, txtMarketValue.Text, cbxActualUse.Text, txtAssessmentLvl.Text, txtMarketValue.Text * (txtAssessmentLvl.Text / 100))
        Propertytotal = 0
        For i = 0 To dgvSubProperty.Rows.Count - 2
            Propertytotal = Propertytotal + dgvSubProperty.Rows(i).Cells("Assessment Value").Value
        Next
        txtAmountInWords.Text = AmountToWords.ConvertAmountToWords(Propertytotal)
        totalAsssessedValue = Propertytotal
        'For i = 0 To dgvSubProperty.RowCount - 2
        '    'Dim total As Decimal = total + dgvSubProperty.Rows(i).Cells("Assessment Value").Value
        '    MessageBox.Show(i)
        'Next
        Clear_SubPropertyFields()

    End Sub
    Private Sub Clear_SubPropertyFields()
        cbxClassification.SelectedItem = Nothing
        cbxActualUse.Text = ""
        txtAreaSize.Text = ""
        txtMarketValue.Text = ""
        txtAssessmentLvl.Text = ""
    End Sub
    Private Sub cbxClassification_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxClassification.SelectedIndexChanged
        cbxActualUse.Items.Clear()
        ComboBoxHelper.FillComboBox_WithCondition(cbxActualUse, "", "Actual Use", "[Schedule of Base unit Market Value]", "WHERE [Classification] = '" & cbxClassification.Text & "'")
        If cbxActualUse.Items.Count = 0 Then
            ActualUsePlaceholder.Text = "No Actual Use yet..."

            cbxActualUse.Enabled = False
        Else
            ActualUsePlaceholder.Text = ""
            cbxActualUse.Enabled = True

        End If
    End Sub
    Private Sub tsDescription_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles tsDescription.ItemClicked

    End Sub



    Private Sub btnRemoveSubClassification_Click(sender As Object, e As EventArgs) Handles btnRemoveSubClassification.Click
        If dgvSubProperty.SelectedRows.Count > -1 Then
            For Each row As DataGridViewRow In dgvSubProperty.SelectedRows
                If Not row.IsNewRow Then
                    dgvSubProperty.Rows.Remove(row)
                End If
            Next
        End If
    End Sub



    Private Sub btnSaveTaxDeclaration_Click(sender As Object, e As EventArgs) Handles btnSaveTaxDeclaration.Click
        Dim transactionLog As New StringBuilder()
        strSQL = " Select  [T.D.No.] FROM [Property Tax Declaration] "
        Dim CancelPIN As String
        Dim CurrentDate As Date = funGetServerDateTime()
        If Not dtPIN Is Nothing Then
            dtPIN.Clear()
            dtPIN = funExecuteQuery(strSQL)
        Else
            dtPIN = funExecuteQuery(strSQL)
        End If





        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()
                Dim refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")

                If dtPIN.Rows.Count = 1 Then
                    Dim UpdateCommand As String = "UPDATE [Property Tax Declaration]
                                                      SET Active = @Active 
                                                      WHERE [T.D.No.] = " & dtPIN(0)(0) & "
                                                      "
                    Dim UpdateParameters As SqlParameter() = {
                                     New SqlParameter("@Active", 0)
                                     }

                    If Not funExecuteNoneQueryTransaction(UpdateCommand, UpdateParameters, transaction) Then
                        Throw New Exception("Failed to insert into [Transaction Table] table.")
                    End If
                Else
                    If MessageBox.Show("TD number to cancel does not found do you want to Continue saving?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                        Return
                    End If
                End If

                Try

                    Dim InsertCommand As String = "INSERT INTO [Property Tax Declaration]
                                                                      ([T.D.No.]
                                                                      ,[Property ID]
                                                                      ,[Owner ID]
                                                                      ,[Owner TIN]
                                                                      ,[Owner Address]
                                                                      ,[Owner Telephone Number]
                                                                      ,[Beneficial or Admin User ID]
                                                                      ,[Beneficial or Admin TIN]
                                                                      ,[Beneficial or Admin Address]
                                                                      ,[Beneficial or Admin Telephone Number]
                                                                      ,[OCT/TCT/CLOA Number]
                                                                      ,[CCT]
                                                                      ,[Lot Number]
                                                                      ,[Block Number]
                                                                      ,[Dated]
                                                                      ,[North]
                                                                      ,[East]
                                                                      ,[South]
                                                                      ,[West]
                                                                      ,[Kind of Property]
                                                                      ,[Description]
                                                                      ,[Assessed Value]
                                                                      ,[Amount In Words]
                                                                      ,[Taxable]
                                                                      ,[Survey Number]
                                                                      ,[General Revision]
                                                                      ,Active)  
                                                               VALUES (@TDNumber
                                                                       ,@PropertyID
                                                                       ,@OwnerID
                                                                       ,@OwnerTIN
                                                                       ,@OwnerAddress
                                                                       ,@OwnerPhoneNumber
                                                                       ,@BenOrAdID
                                                                       ,@BenORAdTIN
                                                                       ,@BenOrAdAddress
                                                                       ,@BenOrAdPhoneNumber
                                                                       ,@OCT
                                                                       ,@CCT
                                                                       ,@LotNumber
                                                                       ,@BlockNumber
                                                                       ,@Dated
                                                                       ,@North
                                                                       ,@East
                                                                       ,@South
                                                                       ,@West
                                                                       ,@KindOfProperty
                                                                       ,@Description
                                                                       ,@AssessedValue
                                                                       ,@AmountInWords
                                                                       ,@Taxable
                                                                       ,@SurveyNumber
                                                                       ,@GR
                                                                       ,@Active)"
                    Dim Parameters As SqlParameter() = {
                                     New SqlParameter("@TDNumber", txtTDnumber.Text),
                                     New SqlParameter("@PropertyID", txtPIN.Text),
                                     New SqlParameter("@OwnerID", cbxOwner.Text),'funGetIDt("Customer", cbxOwner, transaction)
                                     New SqlParameter("@OwnerTIN", txtOwnerTIN.Text),
                                     New SqlParameter("@OwnerAddress", txtOwnerAddress.Text),
                                     New SqlParameter("@OwnerPhoneNumber", txtOwnerNumber.Text),
                                     New SqlParameter("@BenOrAdID", cbxAdminOrBen.Text), 'funGetIDt("", cbxAdminOrBen, transaction)
                                     New SqlParameter("@BenORAdTIN", txtBenOrAdminTIN.Text),
                                     New SqlParameter("@BenOrAdAddress", txtAdminOrBenAddress.Text),
                                     New SqlParameter("@BenOrAdPhoneNumber", txtAdminOrBenNumber.Text),
                                     New SqlParameter("@OCT", txtOCTTCTCLOA.Text),
                                     New SqlParameter("@CCT", txtCCT.Text),
                                     New SqlParameter("@LotNumber", txtLot.Text),
                                     New SqlParameter("@BlockNumber", txtBlock.Text),
                                     New SqlParameter("@Dated", CurrentDate),
                                     New SqlParameter("@North", txtNorth.Text),
                                     New SqlParameter("@East", txtEast.Text),
                                     New SqlParameter("@South", txtSouth.Text),
                                     New SqlParameter("@West", txtWest.Text),
                                     New SqlParameter("@KindOfProperty", txtKind.Text),
                                     New SqlParameter("@Description", txtDescription.Text),
                                     New SqlParameter("@AssessedValue", totalAsssessedValue),
                                     New SqlParameter("@AmountInWords", txtAmountInWords.Text),
                                     New SqlParameter("@Taxable", chbxTaxable.Checked),
                                     New SqlParameter("@SurveyNumber", txtSurvey.Text),
                                     New SqlParameter("@GR", tstrpcbxGeneralRevision.Text),
                                     New SqlParameter("@Active", 1)
                                     }
                    transactionLog.AppendLine("Executing INSERT INTO" & "[Property Tax Declaration]")
                    For Each param As SqlParameter In Parameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(InsertCommand, Parameters, transaction) Then
                        Throw New Exception("Failed to insert into [Transaction Table] table.")
                    End If
                    For i = 0 To dgvSubProperty.Rows.Count - 2
                        Dim a As String = dgvSubProperty.Rows(i).Cells(0).Value
                        Dim InsertCommand2 As String = "INSERT INTO [Tax Declaration Property]
                                                                      (Kind
                                                                      ,[T.D.No.]
                                                                      ,[Classification]
                                                                      ,[Area]
                                                                      ,[Market Value]
                                                                      ,[Actual Use]
                                                                      ,[Assessment Level]
                                                                      ,[General Revision]
                                                                      ,[Assessment Value])  
                                                               VALUES (@Kind,
                                                                       @TDNumber,
                                                                       @Classification,
                                                                       @Area,
                                                                       @MarketValue,
                                                                       @ActualUse,
                                                                       @AssessmentLevel,
                                                                       @GR,
                                                                       @AssessmentValue)"
                        Dim Parameters2 As SqlParameter() = {
                                     New SqlParameter("@Kind", dgvSubProperty.Rows(i).Cells("Kind").Value),
                                     New SqlParameter("@TDNumber", txtTDnumber.Text),
                                     New SqlParameter("@Classification", dgvSubProperty.Rows(i).Cells("Classification").Value),
                                     New SqlParameter("@Area", dgvSubProperty.Rows(i).Cells("Area").Value),
                                     New SqlParameter("@MarketValue", dgvSubProperty.Rows(i).Cells("Market Value").Value),
                                     New SqlParameter("@ActualUse", dgvSubProperty.Rows(i).Cells("Actual Use").Value),
                                     New SqlParameter("@AssessmentLevel", dgvSubProperty.Rows(i).Cells("Assessment Level").Value),
                                     New SqlParameter("@GR", tstrpcbxGeneralRevision.Text),
                                     New SqlParameter("@AssessmentValue", dgvSubProperty.Rows(i).Cells("Assessment Value").Value)
                        }
                        transactionLog.AppendLine("Executing INSERT INTO" & "[Tax Declaration Property]")
                        For Each param As SqlParameter In Parameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(InsertCommand2, Parameters2, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Table] table.")
                        End If
                    Next


                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    If connectionSQL.State = ConnectionState.Open Then
                        connectionSQL.Close()
                    End If
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString(), "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            If connectionSQL.State = ConnectionState.Open Then
                connectionSQL.Close()
            End If
        End Try


        Load_dgvPropertyList()
        Load_dgvSubProperty()

        SubChangeShowedBtn("Default")
    End Sub

    Private Sub dgvPropertyList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPropertyList.CellClick
        txtTDnumber.Text = dgvPropertyList.SelectedRows(0).Cells("T.D.No.").Value
        Load_dgvSubProperty()
    End Sub

    Private Function funGetIDt(strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long
        If boolDataGridViewCellClick Then
            ' Split the concatenated value into separate parts
            Dim parts() As String = cbxParam.Text.Split(" "c)
            Dim firstName As String = If(parts.Length > 0, parts(0), String.Empty)
            Dim middleName As String = If(parts.Length > 1, parts(1), String.Empty)
            Dim lastName As String = If(parts.Length > 2, parts(2), String.Empty)

            ' Construct the SQL query to get the ID based on the split values
            Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([First Name] = @FirstName) And ([Middle Name] = @MiddleName) And ([Last Name] = @LastName)"
            Using cmd As New SqlCommand(query, transaction.Connection, transaction)
                cmd.Parameters.AddWithValue("@FirstName", firstName)
                cmd.Parameters.AddWithValue("@MiddleName", middleName)
                cmd.Parameters.AddWithValue("@LastName", lastName)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Return reader.GetInt64(0)
                    Else
                        Throw New Exception("ID Not found.")
                    End If
                End Using
            End Using
        Else
            Return 0
        End If
    End Function
End Class