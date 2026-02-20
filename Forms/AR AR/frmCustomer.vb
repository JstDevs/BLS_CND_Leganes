Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports System.Web.Services.Description
Imports System.Windows.Forms
Public Class frmCustomer
    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 26
    Dim strTable As String = "Customer"
    Dim varCode, varTIN, varPhoneNumber, varName, varMobileNumber, varStreetAddress, varEmailAddress, varBarangay, varWebsite, varMunicipality, varProvince, varRegion, varZipCode As String
    Dim varVendorType, varIndustryType, varPaymentTerms, varPaymentMethod, varContactPerson, varDeliveryLeadTime, varRevenueDistrictOffice, varTaxCode As String
    Dim varVatable As Object
    Dim isChecked As Boolean
    Dim phonePattern As String = "^\+63\d{10}$"
    Dim emailPattern As String = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
    Dim websitePattern As String = "^(https?://)?(www\.)?([a-zA-Z0-9-]+\.)+[a-zA-Z]{2,}$"
    Dim tinPattern As String = "^\d+(?:-\d+)*$"
    Dim numberPattern As String = "^\d+$"

    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0


        SetPanelBackgroundImages()


        txtSearch.Text = ""
        subFormLoad()
        dgList.ForeColor = Color.Black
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

        If searchPanel IsNot Nothing Then
            searchPanel.BackgroundImage = resourcesManager.activeBackground
            searchPanel.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
    End Function
    Private Function funGetIDPaymentTerms(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        Try
            Dim columnMapping As Dictionary(Of String, Integer) = TryCast(cbxParam.Tag, Dictionary(Of String, Integer))

            If columnMapping IsNot Nothing AndAlso columnMapping.ContainsKey(cbxParam.Text) Then
                Return columnMapping(cbxParam.Text)
            Else
                strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE " & strDatabaseColumn & " = N'" & cbxParam.Text.Split(" - ")(0) & "'"
                dt = funExecuteQuery(strSQL)
                If dt.Rows.Count > 0 Then
                    Return Convert.ToInt32(dt.Rows(0)("ID"))
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error retrieving ID: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return -1 ' Return a default value if not found
    End Function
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

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        frmCitizen.MdiParent = frmDigitization
        frmCitizen.StartPosition = FormStartPosition.CenterScreen
        frmCitizen.Dock = DockStyle.Fill
        frmCitizen.Show()
    End Sub
    Private Sub subComboBoxLoadforTwoColumn(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox)
        Try
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & ", " & strDatabaseColumnTwo & " FROM " & strDatabaseTable & " WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            ' Dictionary to map columnTwoValue to columnValue
            Dim columnMapping As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
                    cbxParam.Items.Add(columnTwoValue)
                    columnMapping(columnTwoValue) = columnValue
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
            End If

            ' Add a tooltip to show the 'strDatabaseColumn' when hovering over items
            Dim toolTip As New ToolTip()

            ' Handle selection change and display corresponding tooltips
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
    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If varCode <> txtCode.Text Or varTIN <> txtTIN.Text Or varName <> txtName.Text Or varStreetAddress <> txtAddress.Text Or varBarangay <> cbxBarangay.Text _
            Or varMunicipality <> cbxMunicipality.Text Or varRegion <> cbxRegion.Text Or varPhoneNumber <> txtPhoneNumber.Text Or varMobileNumber <> txtMobileNumber.Text _
            Or varEmailAddress <> txtEmail.Text Or varWebsite <> txtWebsite.Text Or varZipCode <> txtZip.Text Or varIndustryType <> cbxIndustryType.Text _
            Or varPaymentTerms <> cbxPaymentTerms.Text Or varPaymentMethod <> cbxPaymentMethod.Text Or varContactPerson <> txtContactPerson.Text _
            Or varRevenueDistrictOffice <> txtRevenueDistrictOffice.Text Or varTaxCode <> cbxTaxCode.Text Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            Else
                Me.Dispose()
            End If
        Else
            Me.Dispose()
        End If
    End Sub

    Private Sub subFormLoad()

        subDataGridViewLoad()
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        searchPanel.Enabled = True
        boolAdd = True
        txtSearch.Focus()
        'subComboBoxLoad("Name", "Barangay", cbxBarangay)
        'subComboBoxLoad("Name", "Municipality", cbxMunicipality)
        subComboBoxLoadRegion("Name", "Region", cbxRegion)

        subComboBoxLoad("Name", "[Payment Method]", cbxPaymentMethod)

        subComboBoxLoad("Name", "IndustryType", cbxIndustryType)
        subComboBoxLoadforTwoColumnPaymentTerms("ID", "Name", "Code", "[Payment Terms]", cbxPaymentTerms)
        subComboBoxLoadforTwoColumn("ID", "Name", "Code", "[Tax Code]", cbxTaxCode)
    End Sub



    Public Class ComboBoxItem
        Public Property Text As String
        Public Property Value As String

        Public Overrides Function ToString() As String
            Return Text
        End Function
    End Class


    Private Sub subComboBoxLoadRegion(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT Code, " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()

        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                Dim item As New ComboBoxItem With {
                .Text = dt.Rows(i)(strDatabaseColumn).ToString(),
                .Value = dt.Rows(i)("Code").ToString()
            }
                cbxParam.Items.Add(item)
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub


    Private Sub subComboBoxLoadFiltered(strDatabaseColumn As String, strDatabaseTable As String, filterColumn As String, filterValue As String, cbxParam As ComboBox)
        strSQL = "SELECT Code, " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE " & filterColumn & " = '" & filterValue & "' AND Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()

        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                Dim item As New ComboBoxItem With {
                .Text = dt.Rows(i)(strDatabaseColumn).ToString(),
                .Value = dt.Rows(i)("Code").ToString()
            }
                cbxParam.Items.Add(item)
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub

    Private Sub subComboBoxLoadFilteredBrgy(strDatabaseColumn As String, strDatabaseTable As String, filterColumn As String, filterValue As String, cbxParam As ComboBox)
        strSQL = "SELECT ID, " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE " & filterColumn & " = '" & filterValue & "' AND Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()

        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                Dim item As New ComboBoxItem With {
                .Text = dt.Rows(i)(strDatabaseColumn).ToString(),
                .Value = dt.Rows(i)("ID").ToString()
            }
                cbxParam.Items.Add(item)
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub


    Private Sub cbxRegion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxRegion.SelectedIndexChanged
        If cbxRegion.SelectedItem IsNot Nothing Then
            Dim selectedRegion As ComboBoxItem = CType(cbxRegion.SelectedItem, ComboBoxItem)
            Dim regionID As String = selectedRegion.Value
            subComboBoxLoadFiltered("Name", "Province", "[Region Code]", regionID, cbxProvince)
        End If
    End Sub

    Private Sub cbxProvince_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxProvince.SelectedIndexChanged
        If cbxProvince.SelectedItem IsNot Nothing Then
            Dim selectedProvince As ComboBoxItem = CType(cbxProvince.SelectedItem, ComboBoxItem)
            Dim provinceID As String = selectedProvince.Value
            subComboBoxLoadFiltered("Name", "Municipality", "[Province Code]", provinceID, cbxMunicipality)
        End If
    End Sub

    Private Sub cbxMunicipality_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxMunicipality.SelectedIndexChanged
        If cbxMunicipality.SelectedItem IsNot Nothing Then
            Dim selectedMunicipality As ComboBoxItem = CType(cbxMunicipality.SelectedItem, ComboBoxItem)
            Dim municipalityID As String = selectedMunicipality.Value
            subComboBoxLoadFilteredBrgy("Name", "Barangay", "[Municipality Code]", municipalityID, cbxBarangay)
        End If
    End Sub




    Private Sub subComboBoxLoadforTwoColumnPaymentTerms(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox)
        Try
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & ", " & strDatabaseColumnTwo & " FROM " & strDatabaseTable & " WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            Dim columnMapping As New Dictionary(Of String, Integer)

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim id As Integer = Convert.ToInt32(dt.Rows(i)(strDatabaseID))
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
                    Dim displayText As String = columnTwoValue & " - " & columnValue

                    cbxParam.Items.Add(displayText)
                    columnMapping(displayText) = id
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
            End If

            Dim toolTip As New ToolTip()
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedItem As String = cbxParam.SelectedItem.ToString()
                                                          If columnMapping.ContainsKey(selectedItem) Then
                                                              toolTip.SetToolTip(cbxParam, selectedItem)
                                                          End If
                                                      End Sub

            cbxParam.Tag = columnMapping

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub subClearFields()
        txtName.Text = ""
        txtCode.Text = ""
        txtTIN.Text = ""
        txtAddress.Text = ""
        cbxBarangay.Text = ""
        cbxMunicipality.Text = ""
        cbxRegion.Text = ""
        txtPhoneNumber.Text = ""
        txtMobileNumber.Text = ""
        txtEmail.Text = ""
        txtWebsite.Text = ""
        txtZip.Text = ""
        rbAssociation.Checked = False
        rbCorporation.Checked = False
        rbPartnership.Checked = False
        txtPlaceOfIncorporation.Text = ""
        DateTimePicker1.Value = New DateTime(1900, 1, 1)
        cbxIndustryType.Text = ""
        cbxPaymentTerms.Text = ""
        cbxPaymentMethod.Text = ""
        txtContactPerson.Text = ""
        txtRevenueDistrictOffice.Text = ""
        cbxTaxCode.Text = ""
    End Sub
    Private Sub subDataGridViewLoad()
        Dim parameters() As SqlParameter
        strSQL = "SELECT a.ID, a.Code, a.Name, a.TIN, a.[Payment Terms ID], ISNULL(b.Code, '') + ' - ' + ISNULL(b.Name, '') AS 'Payment Terms', a.[Payment Method ID], c.Name AS 'Payment Method', a.RDO, " &
            "a.[Tax Code ID], d.Code AS 'Tax Code', a.[Industry Type ID], f.Name AS 'Industry Type', a.[Contact Person], a.[Phone Number], a.[Mobile Number], a.[Email Address], " &
            "a.Website, a.[Street Address], a.[Barangay ID], g.Name AS 'Barangay', a.[Municipality ID], h.Name AS 'Municipality', a.[Province iD], j.Name as 'Province', a.[Region ID], i.Name AS 'Region', a.[ZIP Code], a.[Place of Incorporation], a.[Kind of Organization], a.[Date of Registration] " &
        " FROM  " & strTable & " AS a " &
          "INNER JOIN [Payment Terms] As b On a.[Payment Terms ID] = b.ID " &
          "INNER JOIN [Payment Method] As c On a.[Payment Method ID] = c.ID " &
          "INNER JOIN [Tax Code] As d On a.[Tax Code ID] = d.ID " &
          "INNER JOIN IndustryType As f On a.[Industry Type ID] = f.ID " &
          "LEFT JOIN Barangay As g On a.[Barangay ID] = g.ID " &
          "LEFT JOIN Municipality As h On a.[Municipality ID] = h.Code " &
          "LEFT JOIN Province As j On a.[Municipality ID] = j.Code " &
          "LEFT JOIN Region As i On a.[Region ID] = i.Code " &
        " WHERE (a.Active = 1) And (LOWER(a.Type) LIKE LOWER(@Type)) " &
        "ORDER by a.Name"
        parameters = {
        New SqlParameter("@Type", "Corporate")
    }

        dt = funExecuteQueryImage(strSQL, parameters)

        boolDataGridViewCellClick = False
        dgList.DataSource = dt
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If

        If Not dgList.CurrentCell Is Nothing And lngDataGridIndex < dt.Rows.Count Then
            dgList.CurrentCell = dgList.Rows(lngDataGridIndex).Cells(1)
        End If
    End Sub

    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
    ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub

    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Code").Width = 50
            .Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Payment Terms").Width = 140
            .Columns("Payment Method").Width = 140
            .Columns("TIN").Width = 140
            .Columns("Payment Terms ID").Visible = False
            .Columns("Payment Method ID").Visible = False
            .Columns("RDO").Visible = False
            .Columns("Tax Code ID").Visible = False


            .Columns("Industry Type ID").Visible = False

            .Columns("Contact Person").Visible = False
            .Columns("Phone Number").Visible = False
            .Columns("Mobile Number").Visible = False
            .Columns("Email Address").Visible = False
            .Columns("Website").Visible = False
            .Columns("Street Address").Visible = False
            .Columns("Barangay ID").Visible = False
            .Columns("Barangay").Visible = False
            .Columns("Municipality ID").Visible = False
            .Columns("Municipality").Visible = False
            .Columns("Province ID").Visible = False
            .Columns("Province").Visible = False
            .Columns("Region ID").Visible = False
            .Columns("Region").Visible = False


        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            subClearFields()
            txtSearch.Text = ""
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            searchPanel.Enabled = False

            cbxTaxCode.Text = "NOT"
            cbxIndustryType.Text = "N/A"
            cbxPaymentMethod.Text = "Cash"
            rbAssociation.Checked = True

            txtName.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtName.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then

            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE " & strTable & " Set Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser &
                                     "' WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL), "")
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
    Private Function funKindofOrganization() As String
        If rbAssociation.Checked Then
            Return "Association"
        ElseIf rbCorporation.Checked Then
            Return "Corporation"
        ElseIf rbPartnership.Checked Then
            Return "Partnership"
        Else
            Return String.Empty ' Return an empty string if none are checked
        End If
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtName.Text = "" _
           Or txtAddress.Text = "" _
           Or cbxTaxCode.Text = "" Then
            MessageBox.Show("Please fill-up All Fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If txtPhoneNumber.Text = "" Or txtPhoneNumber.Text = "N/A" Then
            txtPhoneNumber.Text = "N/A"
        Else
            If Not ValidateSpecial(txtPhoneNumber.Text, txtPhoneNumber, numberPattern, "Phone Number") Then Exit Sub
        End If
        If txtMobileNumber.Text = "" Or txtMobileNumber.Text = "N/A" Then
            txtMobileNumber.Text = "N/A"
        Else
            If Not ValidateEmail(txtMobileNumber.Text, txtMobileNumber, phonePattern, "Mobile Number") Then Exit Sub
        End If

        If txtEmail.Text = "" Or txtEmail.Text = "N/A" Then
            txtEmail.Text = "N/A"
        Else
            If Not ValidateSpecial(txtEmail.Text, txtEmail, emailPattern, "Email Address") Then Exit Sub
        End If

        If txtWebsite.Text = "" Or txtWebsite.Text = "N/A" Then
            txtWebsite.Text = "N/A"
        Else
            If Not ValidateSpecial(txtWebsite.Text, txtWebsite, websitePattern, "Website") Then Exit Sub
        End If

        If txtTIN.Text = "" Or txtTIN.Text = "0" Then
            txtTIN.Text = "0"
        Else
            If Not ValidateEmail(txtTIN.Text, txtTIN, tinPattern, "TIN") Then Exit Sub
        End If


        If txtCode.Text = "" Then
            txtCode.Text = "N/A"
        End If
        If txtZip.Text = "" Then
            txtZip.Text = "N/A"
        End If
        If txtRevenueDistrictOffice.Text = "" Then
            txtRevenueDistrictOffice.Text = "N/A"
        End If
        If txtContactPerson.Text = "" Then
            txtContactPerson.Text = "N/A"
        End If
        If txtPlaceOfIncorporation.Text = "" Then
            txtPlaceOfIncorporation.Text = "N/A"
        End If




        Dim selectedRegionCode As String = CType(cbxRegion.SelectedItem, ComboBoxItem).Value
        Dim selectedProvinceCode As String = CType(cbxProvince.SelectedItem, ComboBoxItem).Value
        Dim selectedMunicipalityCode As String = CType(cbxMunicipality.SelectedItem, ComboBoxItem).Value
        Dim selectedBarangayID As String = CType(cbxBarangay.SelectedItem, ComboBoxItem).Value

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ([Name] = N'" & txtName.Text &
                                                            "') AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name Already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "INSERT INTO " & strTable & " (Type, Code, Name, [Payment Terms ID], [Payment Method ID], TIN, RDO, " &
         "[Tax Code ID], [Industry Type ID], [Contact Person], [Phone Number], [Mobile Number], " &
         "[Email Address], Website, [Street Address], [Barangay ID], [Municipality ID], [Province ID], [Region ID], [ZIP Code], " &
         "Active, [Created By], [Created Date], [Place of Incorporation], [Kind of Organization], [Date of Registration]) " &
         "VALUES ('Corporate', " &
         "'" & funReplace(txtCode.Text) & "', " &
         "'" & funReplace(txtName.Text) & "', " &
         funGetIDPaymentTerms("Code", "[Payment Terms]", cbxPaymentTerms) & ", " &
         funGetID("Name", "[Payment Method]", cbxPaymentMethod) & ", " &
         "'" & funReplace(txtTIN.Text) & "', " &
         "'" & funReplace(txtRevenueDistrictOffice.Text) & "', " &
         funGetID("Code", "[Tax Code]", cbxTaxCode) & ", " &
         funGetID("Name", "IndustryType", cbxIndustryType) & ", " &
         "'" & funReplace(txtContactPerson.Text) & "', " &
         "'" & txtPhoneNumber.Text & "', " &
         "'" & txtMobileNumber.Text & "', " &
         "'" & IIf(String.IsNullOrEmpty(txtEmail.Text), "", funReplace(txtEmail.Text)) & "', " &
         "'" & IIf(String.IsNullOrEmpty(txtWebsite.Text), "", funReplace(txtWebsite.Text)) & "', " &
         "'" & funReplace(txtAddress.Text) & "', " &
         "" & selectedBarangayID &
         ", N'" & selectedMunicipalityCode & "'" &
         ", N'" & selectedProvinceCode & "'" &
         ", N'" & selectedRegionCode & "'" &
         ",'" & txtZip.Text & "', " &
         "1, '" & strUser & "', GETDATE(), " &
         "'" & funReplace(txtPlaceOfIncorporation.Text) & "', " &
         "'" & funKindofOrganization() & "', " &
         "'" & DateTimePicker1.Value.ToString("yyyy-MM-dd") & "')"


                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL), "")
                    End If

                Else

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE (Code = N'" & funReplace(txtCode.Text) &
                                                            "') AND (TIN = " & txtTIN.Text &
                                                            ")  AND ([Phone Number] = N'" & txtPhoneNumber.Text &
                                                            "') AND ([Mobile Number] = N'" & txtMobileNumber.Text &
                                                            "') AND ([Email Address] = N'" & funReplace(txtEmail.Text) &
                                                            "') AND (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value &
                                                            ") AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Info already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "UPDATE " & strTable & " SET " &
         "Code = '" & funReplace(txtCode.Text) & "', " &
         "Name = '" & funReplace(txtName.Text) & "', " &
         "[Payment Terms ID] = " & funGetIDPaymentTerms("Code", "[Payment Terms]", cbxPaymentTerms) & ", " &
         "[Payment Method ID] = " & funGetID("Name", "[Payment Method]", cbxPaymentMethod) & ", " &
         "TIN = '" & funReplace(txtTIN.Text) & "', " &
         "RDO = '" & funReplace(txtRevenueDistrictOffice.Text) & "', " &
         "[Tax Code ID] = " & funGetID("Code", "[Tax Code]", cbxTaxCode) & ", " &
         "[Industry Type ID] = " & funGetID("Name", "IndustryType", cbxIndustryType) & ", " &
         "[Contact Person] = '" & funReplace(txtContactPerson.Text) & "', " &
         "[Phone Number] = '" & txtPhoneNumber.Text & "', " &
         "[Mobile Number] = '" & txtMobileNumber.Text & "', " &
         "[Email Address] = '" & IIf(String.IsNullOrEmpty(txtEmail.Text), "", funReplace(txtEmail.Text)) & "', " &
         "Website = '" & IIf(String.IsNullOrEmpty(txtWebsite.Text), "", funReplace(txtWebsite.Text)) & "', " &
         "[Street Address] = '" & funReplace(txtAddress.Text) & "', " &
         "[Barangay ID] = " & selectedBarangayID & ", " &
         "[Municipality ID] = '" & selectedMunicipalityCode & "', " &
         "[Province ID] = '" & selectedProvinceCode & "', " &
         "[Region ID] = '" & selectedRegionCode & "', " &
         "[ZIP Code] = '" & txtZip.Text & "', " &
         "[Place of Incorporation] = '" & funReplace(txtPlaceOfIncorporation.Text) & "', " &
         "[Kind of Organization] = '" & funKindofOrganization() & "', " &
         "[Date of Registration] = '" & DateTimePicker1.Value.ToString("yyyy-MM-dd") & "', " &
         "[Modify By] = '" & strUser & "', " &
         "[Modify Date] = GETDATE() " &
         "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"

                        strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL), "")
                    End If

                End If

                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                If boolExecuteNoneQuery Then
                    subFormLoad()
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)


                End If

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        searchclass()
    End Sub

    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub cbxPaymentTerms_SelectedIndexChanged(sender As Object, e As EventArgs)
        'txtdisplaynumberstobepaid.Text = cbxParam.SelectedIndex.ToString()
    End Sub
    Private Sub searchclass()
        Dim searchbox As String
        searchbox = txtSearch.Text
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & searchbox & "%' OR TIN like '%" & searchbox & "%' " &
                "Or Code Like '%" & searchbox & "%' OR [Phone Number] like '%" & searchbox & "%' OR [Mobile Number] like '%" & searchbox & "%' OR [Email Address] like '%" & searchbox & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then

            varRegion = If(IsDBNull(dgList.Item("Region", dgList.CurrentRow.Index).Value), "", dgList.Item("Region", dgList.CurrentRow.Index).Value.ToString())
            cbxRegion.Text = varRegion
            varProvince = If(IsDBNull(dgList.Item("Province", dgList.CurrentRow.Index).Value), "", dgList.Item("Province", dgList.CurrentRow.Index).Value.ToString())
            cbxProvince.Text = varProvince
            varMunicipality = If(IsDBNull(dgList.Item("Municipality", dgList.CurrentRow.Index).Value), "", dgList.Item("Municipality", dgList.CurrentRow.Index).Value.ToString())
            cbxMunicipality.Text = varMunicipality
            varBarangay = If(IsDBNull(dgList.Item("Barangay", dgList.CurrentRow.Index).Value), "", dgList.Item("Barangay", dgList.CurrentRow.Index).Value.ToString())
            cbxBarangay.Text = varBarangay


            varCode = dgList.Item("Code", dgList.CurrentRow.Index).Value
            txtCode.Text = varCode
            varName = dgList.Item("Name", dgList.CurrentRow.Index).Value
            txtName.Text = varName
            varTIN = dgList.Item("TIN", dgList.CurrentRow.Index).Value
            txtTIN.Text = varTIN
            varStreetAddress = dgList.Item("Street Address", dgList.CurrentRow.Index).Value
            txtAddress.Text = varStreetAddress
            'varBarangay = dgList.Item("Barangay", dgList.CurrentRow.Index).Value
            'cbxBarangay.Text = varBarangay
            'varMunicipality = dgList.Item("Municipality", dgList.CurrentRow.Index).Value
            'cbxMunicipality.Text = varMunicipality
            'varRegion = dgList.Item("Region", dgList.CurrentRow.Index).Value
            'cbxRegion.Text = varRegion
            varPhoneNumber = dgList.Item("Phone Number", dgList.CurrentRow.Index).Value
            txtPhoneNumber.Text = varPhoneNumber
            varMobileNumber = dgList.Item("Mobile Number", dgList.CurrentRow.Index).Value
            txtMobileNumber.Text = varMobileNumber
            varEmailAddress = dgList.Item("Email Address", dgList.CurrentRow.Index).Value
            txtEmail.Text = varEmailAddress
            varWebsite = dgList.Item("Website", dgList.CurrentRow.Index).Value
            txtWebsite.Text = varWebsite
            varZipCode = dgList.Item("ZIP Code", dgList.CurrentRow.Index).Value
            txtZip.Text = varZipCode
            varIndustryType = dgList.Item("Industry Type", dgList.CurrentRow.Index).Value
            cbxIndustryType.Text = varIndustryType
            varPaymentTerms = dgList.Item("Payment Terms", dgList.CurrentRow.Index).Value
            cbxPaymentTerms.Text = varPaymentTerms
            varPaymentMethod = dgList.Item("Payment Method", dgList.CurrentRow.Index).Value
            cbxPaymentMethod.Text = varPaymentMethod
            varContactPerson = dgList.Item("Contact Person", dgList.CurrentRow.Index).Value
            txtContactPerson.Text = varContactPerson
            varRevenueDistrictOffice = dgList.Item("RDO", dgList.CurrentRow.Index).Value
            txtRevenueDistrictOffice.Text = varRevenueDistrictOffice
            varTaxCode = dgList.Item("Tax Code", dgList.CurrentRow.Index).Value
            cbxTaxCode.Text = varTaxCode
            txtPlaceOfIncorporation.Text = dgList.Item("Place of Incorporation", dgList.CurrentRow.Index).Value

            DateTimePicker1.Value = dgList.Item("Date of Registration", dgList.CurrentRow.Index).Value

            Select Case dgList.Item("Kind of Organization", dgList.CurrentRow.Index).Value
                Case "Corporation"
                    rbCorporation.Checked = True
                Case "Association"
                    rbAssociation.Checked = True
                Case "Partnership"
                    rbPartnership.Checked = True
                Case Else
                    rbCorporation.Checked = False
                    rbAssociation.Checked = False
                    rbPartnership.Checked = False
            End Select

        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            searchclass()
        End If
    End Sub
    Private Function ValidateSpecial(email As String, validatedEmail As TextBox, validator As String, aliasName As String)

        If String.IsNullOrEmpty(validatedEmail.Text) Then
            Return True
        ElseIf Regex.IsMatch(email, validator) Then
            validatedEmail.BackColor = SystemColors.Window ' Reset to default color if valid
            validatedEmail.ForeColor = SystemColors.WindowText
            Return True
        Else
            validatedEmail.BackColor = Color.LightCoral ' Light red background
            validatedEmail.ForeColor = Color.Black ' Black text color
            MessageBox.Show($"Invalid format for {aliasName}.", "Validation Result", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
    End Function
    Private Function ValidateEmail(email As String, validatedEmail As TextBox, validator As String, aliasName As String)

        If Regex.IsMatch(email, validator) Then
            validatedEmail.BackColor = SystemColors.Window ' Reset to default color if valid
            validatedEmail.ForeColor = SystemColors.WindowText
            Return True
        Else
            validatedEmail.BackColor = Color.LightCoral ' Light red background
            validatedEmail.ForeColor = Color.Black ' Black text color
            MessageBox.Show($"Invalid format for {aliasName}.", "Validation Result", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
    End Function
End Class