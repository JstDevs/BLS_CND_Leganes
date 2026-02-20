Imports System.Data.SqlClient
Imports System.Windows.Documents
Imports System.Windows.Forms.LinkLabel
Imports Org.BouncyCastle.Ocsp

Public Class frmGeneralRevision
    Private strSQL As String
    Private dt As DataTable
    Private dtGRlist As DataTable
    Public Shared toList As String
    Public Shared comboBox As String
    Private Shared dialog As New frmDialog()
    Private Navigation_Status As String
    Dim lngAccessID As Long = 46
    Private Sub frmGeneralRevision_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon


        SetPanelBackgroundImages()

        ComboBoxHelper.FillComboBox_FullName(cbxAssessorMunicipality, "Last Name", "First Name", "Middle Name", "Employee", "Assessor")
        ComboBoxHelper.FillComboBox_FullName(cbxAssistantAssessorMunicipality, "Last Name", "First Name", "Middle Name", "Employee", "Assistant Assessor")
        ComboBoxHelper.FillComboBox_FullName(cbxAssessorProvincial, "Last Name", "First Name", "Middle Name", "Employee", "Assessor")
        ComboBoxHelper.FillComboBox_FullName(cbxAssistantAssessorProvincial, "Last Name", "First Name", "Middle Name", "Employee", "Assistant Assessor")
        SubLoadListofGR()
        SubNavigation("Default")
        dgvGRlist.ForeColor = Color.Black
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If ToolStrip2 IsNot Nothing Then
            ToolStrip2.BackgroundImage = resourcesManager.activeBackground
            ToolStrip2.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel1 IsNot Nothing Then
            Panel1.BackgroundImage = resourcesManager.activeBackground
            Panel1.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Private Sub chbxGeneralRevision_CheckedChanged(sender As Object, e As EventArgs) Handles chbxGeneralRevision.CheckedChanged
        If chbxGeneralRevision.Checked = True Then
            txtGeneralRevisionYear.Enabled = False
            txtGeneralRevisionYear.Text = funGetServerDateTime().ToString("yyyy")
        Else
            txtGeneralRevisionYear.Text = ""
            txtGeneralRevisionYear.Enabled = True
        End If
    End Sub



    Private Sub SubNavigation(NavigationStatus)
        Select Case NavigationStatus
            Case "Default"
                subButtonEnable(False, True, True, False)
            Case "Adding"
                subButtonEnable(True, False, False, True)
            Case "Editing"
                subButtonEnable(True, False, False, True)
        End Select
        Navigation_Status = NavigationStatus
    End Sub

    Private Sub subButtonEnable(savebtn As Boolean, addbtn As Boolean, editbtn As Boolean, strInput As Boolean)
        btnSaveGeneralRevision.Enabled = savebtn
        btnAddGeneralRevision.Enabled = addbtn
        btnEditGeneralRevision.Enabled = editbtn
        txtGeneralRevisionYear.Enabled = strInput
        txtGeneralRevisionCode.Enabled = strInput
        txtTDNumber.Enabled = strInput
        cbxAssessorMunicipality.Enabled = strInput
        cbxAssessorProvincial.Enabled = strInput
        cbxAssistantAssessorMunicipality.Enabled = strInput
        cbxAssistantAssessorProvincial.Enabled = strInput
    End Sub

    Private Sub btnFindAssessorMunicipality_Click(sender As Object, e As EventArgs) Handles btnFindAssessorMunicipality.Click
        toList = "Employee Full Name"
        comboBox = "cbxAssessorMunicipality"
        dialog.ShowDialog()
    End Sub

    Private Sub btnFindAssistantAssessorMunicipality_Click(sender As Object, e As EventArgs) Handles btnFindAssistantAssessorMunicipality.Click
        toList = "Employee Full Name"
        comboBox = "cbxAssistantAssessorMunicipality"
        dialog.ShowDialog()
    End Sub

    Private Sub btnFindAssessorProvincial_Click(sender As Object, e As EventArgs) Handles btnFindAssessorProvincial.Click
        toList = "Employee Full Name"
        comboBox = "cbxAssessorProvincial"
        dialog.ShowDialog()
    End Sub

    Private Sub btnFindAssistantAssessorProvincial_Click(sender As Object, e As EventArgs) Handles btnFindAssistantAssessorProvincial.Click
        toList = "Employee Full Name"
        comboBox = "cbxAssistantAssessorProvincial"
        dialog.ShowDialog()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSaveGeneralRevision.Click
        Dim refID As String
        Dim transaction As SqlTransaction = Nothing
        Dim CurrentDate As Date = funGetServerDateTime()
        If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            connectionSQL.Open()
            transaction = connectionSQL.BeginTransaction()
            refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")
        End If

        If connectionSQL.State = ConnectionState.Open Then
            Select Case Navigation_Status
                Case "Adding"
                    Try
                        Using command As New SqlCommand("INSERT INTO [General Revision] ([Link ID], 
                                                                            [General Revision Date(Year)], 
                                                                            [General Revision Code],
                                                                            [Tax Declaration Code],
                                                                            [City or Municipality Assessor],
                                                                            [City or Municipality Assistant Assessor],
                                                                            [Provincial Assessor],
                                                                            [Provincial Assistant Assessor],
                                                                            [Created by],[Created Date]) 
                                            VALUES (@LinkID, 
                                                    @GRdate, 
                                                    @GRcode, 
                                                    @TDcode,
                                                    @MunicipalityAssessor,
                                                    @MunicipalityAssistantAssessor,
                                                    @ProvincialAssessor,
                                                    @ProvincialAssistantAssessor,
                                                    @Createdby,
                                                    @CreatedDate)", connectionSQL, transaction)
                            command.Parameters.AddWithValue("@LinkID", refID)
                            command.Parameters.AddWithValue("@GRdate", txtGeneralRevisionYear.Text)
                            command.Parameters.AddWithValue("@GRcode", txtGeneralRevisionCode.Text)
                            command.Parameters.AddWithValue("@TDcode", txtTDNumber.Text)
                            command.Parameters.AddWithValue("@MunicipalityAssessor", cbxAssessorMunicipality.Text)
                            command.Parameters.AddWithValue("@MunicipalityAssistantAssessor", cbxAssistantAssessorMunicipality.Text)
                            command.Parameters.AddWithValue("@ProvincialAssessor", cbxAssessorProvincial.Text)
                            command.Parameters.AddWithValue("@ProvincialAssistantAssessor", cbxAssistantAssessorProvincial.Text)
                            command.Parameters.AddWithValue("@Createdby", strUser)
                            command.Parameters.AddWithValue("@CreatedDate", CurrentDate)
                            command.ExecuteNonQuery()
                        End Using

                        transaction.Commit()
                        MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ClearFields()
                    Catch ex As Exception
                        transaction.Rollback()
                        MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        connectionSQL.Close()
                    End Try
                Case "Editing"




                    Try
                        Using command As New SqlCommand("UPDATE [General Revision] SET 
                                                [General Revision Date(Year)] = @GRdate, 
                                                [General Revision Code] = @GRcode, 
                                                [Tax Declaration Code] = @TDcode,
                                                [City or Municipality Assessor] = @MunicipalityAssessor,
                                                [City or Municipality Assistant Assessor] = @MunicipalityAssistantAssessor,
                                                [Provincial Assessor] = @ProvincialAssessor,
                                                [Provincial Assistant Assessor] = @ProvincialAssistantAssessor,
                                                [Created by] = @CreatedBy, 
                                                [Created Date] = @CreatedDate
                                            WHERE [Link ID] = @LinkID", connectionSQL, transaction)

                            ' Add parameters
                            command.Parameters.AddWithValue("@GRdate", txtGeneralRevisionYear.Text)
                            command.Parameters.AddWithValue("@GRcode", txtGeneralRevisionCode.Text)
                            command.Parameters.AddWithValue("@TDcode", txtTDNumber.Text)
                            command.Parameters.AddWithValue("@MunicipalityAssessor", cbxAssessorMunicipality.Text)
                            command.Parameters.AddWithValue("@MunicipalityAssistantAssessor", cbxAssistantAssessorMunicipality.Text)
                            command.Parameters.AddWithValue("@ProvincialAssessor", cbxAssessorProvincial.Text)
                            command.Parameters.AddWithValue("@ProvincialAssistantAssessor", cbxAssistantAssessorProvincial.Text)
                            command.Parameters.AddWithValue("@CreatedBy", strUser)
                            command.Parameters.AddWithValue("@CreatedDate", CurrentDate)
                            command.Parameters.AddWithValue("@LinkID", dgvGRlist.SelectedRows(0).Cells("Link ID").Value)

                            ' Execute the command
                            command.ExecuteNonQuery()

                            ' Commit the transaction
                            transaction.Commit()
                        End Using
                    Catch ex As Exception
                        ' Rollback the transaction if an error occurs
                        transaction.Rollback()
                        MessageBox.Show("An error occurred while updating data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        connectionSQL.Close()
                    End Try

            End Select

        End If

        If connectionSQL.State = ConnectionState.Open Then
            connectionSQL.Close()
        End If
        SubLoadListofGR()
        SubNavigation("Default")
    End Sub

    Private Sub SubLoadListofGR()
        strSQL = "
                    SELECT [Link ID], 
                            CONVERT(NVARCHAR(10), 
                            [General Revision Date(Year)])+ ' ' +[General Revision Code] AS [Revision Year] , 
                            [Tax Declaration Code],
                            [General Revision Date(Year)],
                            [General Revision Code],
                            [City or Municipality Assessor],
                            [City or Municipality Assistant Assessor],
                            [Provincial Assessor],
                            [Provincial Assistant Assessor]
                    FROM [General Revision]
                 "

        dtGRlist = funExecuteQuery(strSQL)
        If dtGRlist.Rows.Count > -1 Then
            dgvGRlist.DataSource = dtGRlist
        End If

        With dgvGRlist
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With



        dgvGRlist.Columns("Link ID").Visible = False
        dgvGRlist.Columns("General Revision Date(Year)").Visible = False
        dgvGRlist.Columns("General Revision Code").Visible = False
        dgvGRlist.Columns("City or Municipality Assessor").Visible = False
        dgvGRlist.Columns("City or Municipality Assistant Assessor").Visible = False
        dgvGRlist.Columns("Provincial Assessor").Visible = False
        dgvGRlist.Columns("Provincial Assistant Assessor").Visible = False
        dgvGRlist.RowHeadersVisible = False
    End Sub

    Private Sub btnAddGeneralRevision_Click(sender As Object, e As EventArgs) Handles btnAddGeneralRevision.Click
        If funAccess(lngAccessID, "[Add]") Then


            SubNavigation("Adding")
            ClearFields()

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub ClearFields()
        txtGeneralRevisionYear.Text = ""
        txtGeneralRevisionCode.Text = ""
        txtTDNumber.Text = ""
        cbxAssessorMunicipality.Text = "Select City or Municipality Assessor"
        cbxAssessorProvincial.Text = "Provincial Assessor"
        cbxAssistantAssessorMunicipality.Text = "Select City or Municipality Assistant Assessor"
        cbxAssistantAssessorProvincial.Text = "Provincial Assistant Assessor"
        chbxGeneralRevision.Checked = False
    End Sub

    Private Sub dgvGRlist_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvGRlist.CellClick
        txtGeneralRevisionYear.Text = dgvGRlist.SelectedRows(0).Cells("General Revision Date(Year)").Value
        txtGeneralRevisionCode.Text = dgvGRlist.SelectedRows(0).Cells("General Revision Code").Value
        txtTDNumber.Text = dgvGRlist.SelectedRows(0).Cells("Tax Declaration Code").Value
        cbxAssessorMunicipality.Text = dgvGRlist.SelectedRows(0).Cells("City or Municipality Assessor").Value
        cbxAssessorProvincial.Text = dgvGRlist.SelectedRows(0).Cells("City or Municipality Assistant Assessor").Value
        cbxAssistantAssessorMunicipality.Text = dgvGRlist.SelectedRows(0).Cells("Provincial Assessor").Value
        cbxAssistantAssessorProvincial.Text = dgvGRlist.SelectedRows(0).Cells("Provincial Assistant Assessor").Value
    End Sub

    Private Sub btnEditGeneralRevision_Click(sender As Object, e As EventArgs) Handles btnEditGeneralRevision.Click
        If funAccess(lngAccessID, "Edit") Then
            SubNavigation("Editing")
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        SubNavigation("Default")
        ClearFields()
    End Sub

End Class