Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Text
Imports System.Windows.Documents


Public Class frmBaseUnitValue
    Dim Navigation_Status As String
    Dim strSQL As String
    Dim dt As New DataTable
    Dim dtGRlist As New DataTable
    Dim Subclass As String
    Dim lngAccessID As Long = 45
    Private Sub frmLandBaseUnitMarketValueForResidentialComercialIndustrial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon


        SetPanelBackgroundImages()

        ComboBoxHelper.FillComboBox(cbxGeneralRevision, "General Revision Date(Year)", "General Revision")
        ComboBoxHelper.FillComboBoxDistinct(cbxClassification, "Classification", "Property Classifications")
        SubChangeShowedBtn("Default")
        cbxGeneralRevision.Text = funGetServerDateTime().ToString("yyyy")
        dgvSearchfield.ForeColor = Color.Black




        If Me.ClientSize.Width > 100 Then



            Dim remainingWidth As Integer = Me.ClientSize.Width


            dgvSearchfield.Width = remainingWidth / 1.75
        End If



        With dgvSearchfield
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With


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

    ' Ensure the percentage sign is always added
    'Private Sub TextBox1_Leave(sender As Object, e As EventArgs)
    '    ' If the TextBox is not empty and doesn't already contain the % symbol
    '    If txtPercentage.Text <> "" AndAlso Not txtPercentage.Text.Contains("%") Then
    '        Dim input As Double
    '        If Double.TryParse(txtPercentage.Text, input) Then
    '            ' Format the number and add the percentage sign
    '            txtPercentage.Text = input.ToString("0.##") & "%"
    '        End If
    '    End If
    'End Sub

    '' Ensure the TextBox always shows a percentage value when the form loads
    'Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '    txtPercentage.Text = "0%"
    'End Sub
    Private Sub subComboBoxLoadCustomerName(UserType As String, TableName As String, cbxParam As ComboBox)
        Select Case UserType
            Case "Customer"
                strSQL = "
						Select  Customer.ID,
								COALESCE(Customer.[First Name]+', '+
								Customer.[Middle Name]+', '+
								Customer.[Last Name] , 
								Customer.Name) As 
								[Full Name]
						From	Customer	
						 "
            Case "Employee"
                strSQL = "
						SELECT	[First Name]+', '+
								[Middle Name]+', '+
								[Last Name] As 
								[Full Name]
						From	" & TableName & "
						 "
        End Select
        dt = funExecuteQuery(strSQL)
        Dim FullName As String = dt(0)("Full Name")
        cbxParam.Items.Clear()

        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)("Full Name") & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub Sub_Load_dgvSearchField(param As String)
        strSQL = "
                    Select [Schedule of Base unit Market Value].*
                    FROM [Schedule of Base unit Market Value]
                    WHERE Active = 1 and [Classification] = '" & param & "' and [General Revision Year] = " & cbxGeneralRevision.Text & "
                    "
        dtGRlist = funExecuteQuery(strSQL)
        dgvSearchfield.DataSource = dtGRlist
        dgvSearchfield.Columns("ID").Visible = False
        dgvSearchfield.Columns("Created by").Visible = False
        dgvSearchfield.Columns("Created Date").Visible = False
        dgvSearchfield.Columns("Modified by").Visible = False
        dgvSearchfield.Columns("Modified Date").Visible = False
        dgvSearchfield.Columns("Active").Visible = False
        dgvSearchfield.Columns("Using Status").Visible = False
    End Sub
    Private Function funGetID2(strDatabaseColumn As String, strDatabaseTable As String, Param As String)
        strSQL = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = '" & Param & "')"
        dt = funExecuteQuery(strSQL)
        Return dt.Rows(0)("ID")
    End Function
    Private Sub SubChangeShowedBtn(Show As String)
        Navigation_Status = Show
        Select Case Show
            Case "Default"
                SubTriggerBtn(True, False, False, False, False, False, True, True)
            Case "Default2"
                SubTriggerBtn(True, True, True, False, False, True, True, False)
            Case "Editing"
                SubTriggerBtn(False, False, False, True, True, True, False, False)
            Case "Adding"
                SubTriggerBtn(False, False, False, True, True, True, False, False)
        End Select
    End Sub
    Private Sub SubTriggerBtn(Add As Boolean, Edit As Boolean, Delete As Boolean, Save As Boolean, Cancel As Boolean, Inputs As Boolean, Searchfield As Boolean, ForSearchfield As Boolean)
        btnAdd.Enabled = Add
        btnEdit.Enabled = Edit
        btnDelete.Enabled = Delete
        btnSave.Enabled = Save
        btnCancel.Enabled = Cancel
        pnlInput.Enabled = Inputs
        dgvSearchfield.Enabled = Searchfield
        cbxClassification.Enabled = ForSearchfield
        cbxGeneralRevision.Enabled = ForSearchfield
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim CurrentDate As Date = funGetServerDateTime()
        'If TextBox1.Text = "" Then
        '    TextBox1.Text = 0
        'End If
        Dim transactionLog As New StringBuilder()
        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

                Try
                    Select Case Navigation_Status
                        Case "Adding"

                            Dim apArInsertCommand As String = "INSERT INTO [Schedule of Base unit Market Value]
                                                               ([General Revision Year],
                                                               Classification,
                                                               Location,
                                                               Unit,
                                                               [Actual Use],
                                                               [Sub Classification],
                                                               Price,
                                                               [Created by],
                                                               [Created Date],
                                                               Active,
                                                               [Using Status])

                                                               VALUES (@GeneralRevision,
                                                               @Classification,
                                                               @Location,
                                                               @Unit,
                                                               @ActualUse,
                                                               @SubClassification,
                                                               @Price,
                                                               @CreatedBy,
                                                               @CreatedDate,
                                                               @Active,
                                                               @UsingStatus)"
                            Dim apArParameters As SqlParameter() = {
                                     New SqlParameter("@GeneralRevision", cbxGeneralRevision.Text),
                                     New SqlParameter("@Classification", cbxClassification.Text),
                                     New SqlParameter("@Location", txtLocation.Text),
                                     New SqlParameter("@Unit", cbxUnit.Text),
                                     New SqlParameter("@ActualUse", txtActualUse.Text),
                                     New SqlParameter("@SubClassification", cbxSubClassification.Text),
                                     New SqlParameter("@Price", txtUnitValue.Text),
                                     New SqlParameter("@CreatedBy", strUser),
                                     New SqlParameter("@CreatedDate", CurrentDate),
                                     New SqlParameter("@Active", 1),
                                     New SqlParameter("@UsingStatus", 0)}

                            For Each param As SqlParameter In apArParameters
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next
                            transactionLog.AppendLine("Executing INSERT INTO" & "[Schedule of Base unit Market Value]")
                            For Each param As SqlParameter In apArParameters
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next
                            If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                                Throw New Exception("Failed to insert into [Transaction Table] table.")
                            End If



                        Case "Editing"
                            If cbxClassification.Text = "AGRICULTURAL" Then
                                Dim apArInsertCommand As String = "
                                           UPDATE [Schedule of Base unit Market Value]
                                            SET 
                                                Classification = @Classification,
                                                Location = @Location,
                                                Class1 = @Class1,
                                                Class2 = @Class2,
                                                Class3 = @Class3,
                                                Class4 = @Class4,
                                                Class5 = @Class5,
                                                Class6 = @Class6,
                                                [Modified by] = @CreatedBy,
                                                [Modified Date] = @CreatedDate,
                                                Active = @Active,
                                                [General Revision Year] = @GeneralRevision,
                                                [Using Status] = @UsingStatus
                                            WHERE 
                                                [Sub Classification] =@SubClass;
                                         "
                                Dim apArParameters As SqlParameter() = {
                                     New SqlParameter("@Classification", cbxClassification.Text),
                                     New SqlParameter("@Location", txtLocation.Text),
                                     New SqlParameter("@Class1", txtUnitValue.Text),
                                     New SqlParameter("@SubClassification", cbxSubClassification.Text),
                                     New SqlParameter("@SubClass", Subclass),
                                     New SqlParameter("@CreatedDate", CurrentDate),
                                     New SqlParameter("@Active", 1),
                                     New SqlParameter("@GeneralRevision", cbxGeneralRevision.Text),
                                     New SqlParameter("@UsingStatus", 0)}

                                For Each param As SqlParameter In apArParameters
                                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                Next
                                transactionLog.AppendLine("Executing UPDATE" & "[Schedule of Base unit Market Value]")
                                For Each param As SqlParameter In apArParameters
                                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                Next
                                If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                                    Throw New Exception("Failed to insert into [Transaction Table] table.")
                                End If
                            ElseIf cbxClassification.Text = "BUILDING" Then

                            Else
                                Dim apArInsertCommand As String = "
                                           UPDATE [Schedule of Base unit Market Value]
                                            SET 
                                                Classification = @Classification,
                                                Location = @Location,
                                                Class1 = @Class1,
                                                Class2 = @Class2,
                                                Class3 = @Class3,
                                                Class4 = @Class4,
                                                Class5 = @Class5,
                                                Class6 = @Class6,
                                                [Modified by] = @CreatedBy,
                                                [Modified Date] = @CreatedDate,
                                                Active = @Active,
                                                [General Revision Year] = @GeneralRevision,
                                                [Using Status] = @UsingStatus
                                            WHERE 
                                                [Sub Classification] =@SubClass;
                                         "
                                Dim apArParameters As SqlParameter() = {
                                     New SqlParameter("@Classification", cbxClassification.Text),
                                     New SqlParameter("@Location", txtLocation.Text),
                                     New SqlParameter("@Class1", txtUnitValue.Text),
                                     New SqlParameter("@SubClassification", cbxSubClassification.Text),
                                     New SqlParameter("@SubClass", Subclass),
                                     New SqlParameter("@CreatedDate", CurrentDate),
                                     New SqlParameter("@Active", 1),
                                     New SqlParameter("@GeneralRevision", cbxGeneralRevision.Text),
                                     New SqlParameter("@UsingStatus", 0)}
                                For Each param As SqlParameter In apArParameters
                                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                Next
                                transactionLog.AppendLine("Executing UPDATE" & "[Schedule of Base unit Market Value]")
                                For Each param As SqlParameter In apArParameters
                                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                Next
                                If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                                    Throw New Exception("Failed to insert into [Transaction Table] table.")
                                End If
                            End If

                    End Select
                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    funAuditTrailPlus("BaseUnitValue", "sorted in script", transactionLog.ToString(), "")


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

        SubChangeShowedBtn("Default")
        Sub_Load_dgvSearchField(cbxClassification.Text)

    End Sub
    Private Function GetSelectedIDByFullName(UserType As String, fullName As String) As Integer
        Dim parts() As String = fullName.Split(New String() {", "}, StringSplitOptions.None)
        Dim firstname As String = parts(0)
        Dim lastname As String = ""
        Dim middlename As String = ""
        If parts.Length > 1 Then
            middlename = parts(1)
        End If
        If parts.Length > 2 Then
            lastname = parts(2)
        End If
        Select Case UserType
            Case "Employee"
                strSQL = "
					Select ID
					From Employee
					where Employee.[First Name]='" & firstname & "' 
					  and Employee.[Middle Name]='" & middlename & "' 
					  and Employee.[Last Name]='" & lastname & "'
				 "
            Case "Customer"
                strSQL = "
							Select	ID
							From	Customer where 
									Customer.[First Name]='" & firstname & "' and 
									Customer.[Middle Name]='" & middlename & "' and 
									[Last Name]='" & lastname & "' or 
									Name = '" & fullName & "'
						 "
        End Select
        dt = funExecuteQuery(strSQL)
        Dim selectedID As Integer = dt.Rows(0)("ID")
        ' Your logic here
        Return selectedID

    End Function




    Private Sub dgvSearchfield_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSearchfield.CellClick
        SubChangeShowedBtn("Default2")
        Dim dgRow As DataGridViewRow = dgvSearchfield.SelectedRows(0)

    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim transactionLog As New StringBuilder()
        Dim CurrentDate As Date = funGetServerDateTime()
        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()
                Try
                    Dim apArInsertCommand As String = "UPDATE [Schedule of Base unit Market Value]
                                                               SET Active = @Active
                                                               WHERE ID = @ID;"
                    Dim apArParameters As SqlParameter() = {
                                             New SqlParameter("@Active", 0),
                                             New SqlParameter("@ID", dgvSearchfield.SelectedRows(0).Cells("ID").Value)}
                    transactionLog.AppendLine("Executing UPDATE" & "[Schedule of Base unit Market Value]")
                    For Each param As SqlParameter In apArParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                        Throw New Exception("Classification didn't save")
                    End If
                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    Sub_Load_dgvSearchField(cbxClassification.Text)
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

    End Sub


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then



            SubChangeShowedBtn("Adding")
            ComboBoxHelper.FillComboBox_WithCondition(cbxSubClassification, "", "SubClassification", "[Property Classifications]", "WHERE [Classification] = '" & cbxClassification.Text & "'")
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then

            SubChangeShowedBtn("Editing")
            Subclass = dgvSearchfield.SelectedRows(0).Cells("SubClassification").Value
            cbxSubClassification.Text = dgvSearchfield.SelectedRows(0).Cells("SubClassification").Value
            txtUnitValue.Text = dgvSearchfield.SelectedRows(0).Cells("Class1").Value
            txtLocation.Text = dgvSearchfield.SelectedRows(0).Cells("Location").Value
            cbxUnit.Enabled = False
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUnitValue.KeyPress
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
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        SubChangeShowedBtn("Default")
        cbxSubClassification.Text = ""
        cbxGeneralRevision.Enabled = True
        cbxClassification.Enabled = True
    End Sub

    Private Sub cbxClassification_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Public Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT DISTINCT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"
        dt.Rows.Clear()
        dt = funExecuteQuery(strSQL)
        If dt.Rows.Count > 0 Then
            cbxParam.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                Next
            End If
        End If
    End Sub

    Private Sub cbxClassification_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles cbxClassification.TextChanged
        Sub_Load_dgvSearchField(cbxClassification.Text)
    End Sub

    Private Sub cbxGeneralRevision_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxGeneralRevision.TextChanged
        Sub_Load_dgvSearchField(cbxClassification.Text)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class