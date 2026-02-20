Imports System.Data.SqlClient
Imports System.Text.RegularExpressions

Public Class frmCitizen
    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 26
    Dim strTable As String = "Customer"
    Dim varCode, varTIN, varPhoneNumber, varFirstName, varMiddleName, varLastName, varMobileNumber, varStreetAddress, varEmailAddress, varBarangay, varWebsite, varMunicipality, varProvince, varRegion, varZipCode As String
    Dim varVendorType, varICRNumber, varPlaceofBirth, varCitizenship, varOccupation, varCivilStatus, varGender, varHeight, varWeight, varIndustryType, varPaymentTerms, varPaymentMethod, varContactPerson, varDeliveryLeadTime, varRevenueDistrictOffice, varTaxCode As String
    Dim varVatable As Object
    Dim varBirthdate As Object
    Dim isChecked As Boolean
    Dim landlinePattern As String = "^\d+$"
    Dim phonePattern As String = "^\+63\d{10}$"
    Dim emailPattern As String = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
    Dim websitePattern As String = "^(https?://)?(www\.)?([a-zA-Z0-9-]+\.)+[a-zA-Z]{2,}$"
    Dim tinPattern As String = "^\d+(?:-\d+)*$"
    Dim numberPattern As String = "^\d+$"

    Private Sub frmCitizen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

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




    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
    End Function
    Private Sub subClearFields()
        txtFirstName.Text = ""
        txtMiddleName.Text = ""
        txtLastName.Text = ""
        cbxGender.Text = ""
        txtHeight.Text = ""
        txtWeight.Text = ""
        txtCode.Text = ""
        txtTIN.Text = ""
        txtAddress.Text = ""
        cbxBarangay.Text = ""
        cbxMunicipality.Text = ""
        cbxProvince.Text = ""
        cbxRegion.Text = ""
        txtPhoneNumber.Text = ""
        txtMobileNumber.Text = ""
        txtEmail.Text = ""
        txtPlaceofBirth.Text = ""
        txtZip.Text = ""
        cbxCitizenship.Text = ""
        txtICRnumber.Text = ""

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
    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
    ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub
    Private Sub subDataGridViewLoad()
        Dim parameters() As SqlParameter
        strSQL = "SELECT a.ID, a.Name, a.Code, a.[First Name], a.[Middle Name],a.[Last Name], a.TIN, a.[Phone Number], a.[Mobile Number], a.[Email Address], " &
            "a.[Civil Status], a.[Place of Birth], a.Gender, a.Height, a.Weight, a.Birthdate, a.Citizenship, a.Occupation, " &
             "a.[Street Address], a.[Barangay ID], g.Name AS 'Barangay', a.[Municipality ID], h.Name AS 'Municipality', a.[Province ID], j.Name as 'Province', " &
             "a.[Region ID], i.Name AS 'Region', a.[ZIP Code], a.[ICR Number], [Contact Person] " &
             "FROM " & strTable & " AS a " &
             "LEFT JOIN Barangay AS g ON a.[Barangay ID] = g.ID " &
             "LEFT JOIN Municipality AS h ON a.[Municipality ID] = h.Code " &
             "LEFT JOIN Province AS j ON a.[Province ID] = j.Code " &
             "LEFT JOIN Region AS i ON a.[Region ID] = i.Code " &
             "WHERE (a.Active = 1) AND (LOWER(a.Type) LIKE LOWER(@Type)) " &
             "ORDER BY a.Name"


        parameters = {
        New SqlParameter("@Type", "Individual")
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

        ' Set current cell in DataGridView if valid index
        If Not dgList.CurrentCell Is Nothing And lngDataGridIndex < dt.Rows.Count Then
            dgList.CurrentCell = dgList.Rows(lngDataGridIndex).Cells("Mobile Number")
        End If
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
            txtCode.ReadOnly = False
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtCode.Text = "" _
           Or txtAddress.Text = "" _
           Or cbxBarangay.Text = "" _
           Or cbxMunicipality.Text = "" _
           Or cbxProvince.Text = "" _
           Or cbxRegion.Text = "" _
           Or txtMobileNumber.Text = "" _
           Or txtEmail.Text = "" _
           Or txtZip.Text = "" _
             Or txtOccupation.Text = "" _
           Or cbxCitizenship.Text = "" Then
            MessageBox.Show("Please fill-up All Fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If Not ValidateEmail(txtPhoneNumber.Text, txtPhoneNumber, landlinePattern, "Phone Number, Add Only Numbers") Then Exit Sub
        If Not ValidateEmail(txtMobileNumber.Text, txtMobileNumber, phonePattern, "Mobile Number, Correct format is +63 plus 10 Digit number") Then Exit Sub
        If Not ValidateEmail(txtEmail.Text, txtEmail, emailPattern, "Email Address") Then Exit Sub
        If Not ValidateTin(txtTIN.Text, txtTIN, tinPattern, "TIN") Then Exit Sub

        Dim selectedRegionCode As String = CType(cbxRegion.SelectedItem, ComboBoxItem).Value
        Dim selectedProvinceCode As String = CType(cbxProvince.SelectedItem, ComboBoxItem).Value
        Dim selectedMunicipalityCode As String = CType(cbxMunicipality.SelectedItem, ComboBoxItem).Value
        Dim selectedBarangayID As String = CType(cbxBarangay.SelectedItem, ComboBoxItem).Value


        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE (TIN = N'" & txtTIN.Text &
                                                            "')  OR ([Phone Number] = N'" & txtPhoneNumber.Text &
                                                            "') OR ([Mobile Number] = N'" & txtMobileNumber.Text &
                                                            "') OR ([Email Address] = N'" & funReplace(txtEmail.Text) &
                                                            "') AND (Active = 1)")

                    If dt.Rows.Count > 0 Then

                        MessageBox.Show("Some Info Already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "INSERT INTO " & strTable & " (Type, Code, [First Name], [Middle Name], [Last Name], [Civil Status], [Place of Birth], Gender, Height, " &
         "Weight, Birthdate, Citizenship, Occupation, TIN, [Phone Number], [Mobile Number], " &
         "[Email Address], [Street Address], [Barangay ID], [Municipality ID], [Province ID], [Region ID], [ZIP Code], " &
         "Active, [Created By], [Created Date], [ICR Number], [Contact Person]) " &
         "VALUES (N'Individual', " &
         "N'" & funReplace(txtCode.Text) & "', " &
         "N'" & funReplace(txtFirstName.Text) & "', " &
         "N'" & If(String.IsNullOrEmpty(txtMiddleName.Text), " ", funReplace(txtMiddleName.Text)) & "', " &
         "N'" & funReplace(txtLastName.Text) & "', " &
         "N'" & funReplace(cbxCivilStatus.Text) & "', " &
         "N'" & funReplace(txtPlaceofBirth.Text) & "', " &
         "N'" & funReplace(cbxGender.Text) & "', " &
"N'" & If(String.IsNullOrEmpty(txtHeight.Text), " ", funReplace(txtHeight.Text)) & "', " &
"N'" & If(String.IsNullOrEmpty(txtWeight.Text), " ", funReplace(txtWeight.Text)) & "', " &
         "'" & dtpBirthdate.Value.Date & "', " &
         "N'" & funReplace(cbxCitizenship.Text) & "', " &
         "N'" & If(String.IsNullOrEmpty(txtOccupation.Text), " ", funReplace(txtOccupation.Text)) & "', " &
         "N'" & If(String.IsNullOrEmpty(txtTIN.Text), "0", funReplace(txtTIN.Text)) & "', " &
         "N'" & txtPhoneNumber.Text & "', " &
         "N'" & txtMobileNumber.Text & "', " &
         "N'" & funReplace(txtEmail.Text) & "', " &
         "N'" & funReplace(txtAddress.Text) & "', " &
          "', " & selectedBarangayID &
         ", N'" & selectedMunicipalityCode & "'" &
         ", N'" & selectedProvinceCode & "'" &
         ", N'" & selectedRegionCode & "'" &
         "N'" & txtZip.Text & "', " &
         "1, '" & strUser & "', GETDATE(), " &
         "N'" & IIf(txtICRnumber.Text Is Nothing Or String.IsNullOrEmpty(txtICRnumber.Text), " ", txtICRnumber.Text) & "', " &
         "N'" & txtEmergency.Text & "') "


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

                        MessageBox.Show("Info already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "UPDATE " & strTable & " SET " &
         "Type = N'Individual', " &
         "Code = N'" & funReplace(txtCode.Text) & "', " &
         "[First Name] = N'" & funReplace(txtFirstName.Text) & "', " &
         "[Middle Name] = N'" & funReplace(txtMiddleName.Text) & "', " &
         "[Last Name] = N'" & funReplace(txtLastName.Text) & "', " &
         "[Civil Status] = N'" & funReplace(cbxCivilStatus.Text) & "', " &
         "[Place of Birth] = N'" & funReplace(txtPlaceofBirth.Text) & "', " &
         "Gender = N'" & funReplace(cbxGender.Text) & "', " &
"Height = N'" & If(String.IsNullOrEmpty(txtHeight.Text), " ", funReplace(txtHeight.Text)) & "', " &
"Weight = N'" & If(String.IsNullOrEmpty(txtWeight.Text), " ", funReplace(txtWeight.Text)) & "', " &
         "Birthdate = '" & dtpBirthdate.Value.Date & "', " &
         "Citizenship = N'" & funReplace(cbxCitizenship.Text) & "', " &
         "Occupation = N'" & If(String.IsNullOrEmpty(txtOccupation.Text), " ", funReplace(txtOccupation.Text)) & "', " &
         "TIN = N'" & funReplace(txtTIN.Text) & "', " &
         "[Phone Number] = N'" & txtPhoneNumber.Text & "', " &
         "[Mobile Number] = N'" & txtMobileNumber.Text & "', " &
         "[Email Address] = N'" & funReplace(txtEmail.Text) & "', " &
         "[Street Address] = N'" & funReplace(txtAddress.Text) & "', " &
         "[Barangay ID] = " & selectedBarangayID & ", " &
         "[Municipality ID] = '" & selectedMunicipalityCode & "', " &
         "[Province ID] = '" & selectedProvinceCode & "', " &
         "[Region ID] = '" & selectedRegionCode & "', " &
         "[ZIP Code] = N'" & txtZip.Text & "', " &
         "Active = 1, " &
         "[Modify By] = '" & strUser & "', " &
         "[Modify Date] = GETDATE(), " &
         "[ICR Number] = '" & IIf(txtICRnumber.Text Is Nothing Or String.IsNullOrEmpty(txtICRnumber.Text), " ", txtICRnumber.Text) & "', " &
         "[Contact Person] = '" & txtEmergency.Text & "' " &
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
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtCode.ReadOnly = True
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
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        searchclass()
    End Sub
    Private Sub searchclass()
        Dim searchbox As String
        searchbox = txtSearch.Text
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("[First Name] like '%" & searchbox & "%' OR TIN like '%" & searchbox & "%' " &
                "Or Code Like '%" & searchbox & "%' OR [Phone Number] like '%" & searchbox & "%' OR [Mobile Number] like '%" & searchbox & "%' OR [Email Address] like '%" & searchbox & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub
    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            searchclass()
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

            varCode = If(IsDBNull(dgList.Item("Code", dgList.CurrentRow.Index).Value), "", dgList.Item("Code", dgList.CurrentRow.Index).Value.ToString())
            txtCode.Text = varCode

            varFirstName = If(IsDBNull(dgList.Item("First Name", dgList.CurrentRow.Index).Value), "", dgList.Item("First Name", dgList.CurrentRow.Index).Value.ToString())
            txtFirstName.Text = varFirstName

            varMiddleName = If(IsDBNull(dgList.Item("Middle Name", dgList.CurrentRow.Index).Value), "", dgList.Item("Middle Name", dgList.CurrentRow.Index).Value.ToString())
            txtMiddleName.Text = varMiddleName

            varLastName = If(IsDBNull(dgList.Item("Last Name", dgList.CurrentRow.Index).Value), "", dgList.Item("Last Name", dgList.CurrentRow.Index).Value.ToString())
            txtLastName.Text = varLastName

            varCivilStatus = If(IsDBNull(dgList.Item("Civil Status", dgList.CurrentRow.Index).Value), "", dgList.Item("Civil Status", dgList.CurrentRow.Index).Value.ToString())
            cbxCivilStatus.Text = varCivilStatus

            varPlaceofBirth = If(IsDBNull(dgList.Item("Place of Birth", dgList.CurrentRow.Index).Value), "", dgList.Item("Place of Birth", dgList.CurrentRow.Index).Value.ToString())
            txtPlaceofBirth.Text = varPlaceofBirth

            varGender = If(IsDBNull(dgList.Item("Gender", dgList.CurrentRow.Index).Value), "", dgList.Item("Gender", dgList.CurrentRow.Index).Value.ToString())
            cbxGender.Text = varGender

            varHeight = If(IsDBNull(dgList.Item("Height", dgList.CurrentRow.Index).Value), "", dgList.Item("Height", dgList.CurrentRow.Index).Value.ToString())
            txtHeight.Text = varHeight

            varWeight = If(IsDBNull(dgList.Item("Weight", dgList.CurrentRow.Index).Value), "", dgList.Item("Weight", dgList.CurrentRow.Index).Value.ToString())
            txtWeight.Text = varWeight

            varBirthdate = If(IsDBNull(dgList.Item("Birthdate", dgList.CurrentRow.Index).Value), DateTime.Now, dgList.Item("Birthdate", dgList.CurrentRow.Index).Value)
            dtpBirthdate.Value = varBirthdate

            varCitizenship = If(IsDBNull(dgList.Item("Citizenship", dgList.CurrentRow.Index).Value), "", dgList.Item("Citizenship", dgList.CurrentRow.Index).Value.ToString())
            cbxCitizenship.Text = varCitizenship

            varOccupation = If(IsDBNull(dgList.Item("Occupation", dgList.CurrentRow.Index).Value), "", dgList.Item("Occupation", dgList.CurrentRow.Index).Value.ToString())
            txtOccupation.Text = varOccupation

            varTIN = If(IsDBNull(dgList.Item("TIN", dgList.CurrentRow.Index).Value), "", dgList.Item("TIN", dgList.CurrentRow.Index).Value.ToString())
            txtTIN.Text = varTIN

            varStreetAddress = If(IsDBNull(dgList.Item("Street Address", dgList.CurrentRow.Index).Value), "", dgList.Item("Street Address", dgList.CurrentRow.Index).Value.ToString())
            txtAddress.Text = varStreetAddress

            varPhoneNumber = If(IsDBNull(dgList.Item("Phone Number", dgList.CurrentRow.Index).Value), "", dgList.Item("Phone Number", dgList.CurrentRow.Index).Value.ToString())
            txtPhoneNumber.Text = varPhoneNumber

            varMobileNumber = If(IsDBNull(dgList.Item("Mobile Number", dgList.CurrentRow.Index).Value), "", dgList.Item("Mobile Number", dgList.CurrentRow.Index).Value.ToString())
            txtMobileNumber.Text = varMobileNumber

            varEmailAddress = If(IsDBNull(dgList.Item("Email Address", dgList.CurrentRow.Index).Value), "", dgList.Item("Email Address", dgList.CurrentRow.Index).Value.ToString())
            txtEmail.Text = varEmailAddress

            varZipCode = If(IsDBNull(dgList.Item("ZIP Code", dgList.CurrentRow.Index).Value), "", dgList.Item("ZIP Code", dgList.CurrentRow.Index).Value.ToString())
            txtZip.Text = varZipCode

            varICRNumber = If(IsDBNull(dgList.Item("ICR Number", dgList.CurrentRow.Index).Value), "", dgList.Item("ICR Number", dgList.CurrentRow.Index).Value.ToString())
            txtICRnumber.Text = varICRNumber

            txtEmergency.Text = If(IsDBNull(dgList.Item("Contact Person", dgList.CurrentRow.Index).Value), "", dgList.Item("Contact Person", dgList.CurrentRow.Index).Value.ToString())

        End If
    End Sub

    Private Sub subArrangeGrid()
        With dgList
            .Columns("ID").Visible = False
            .Columns("Code").Visible = False
            .Columns("Civil Status").Visible = False
            .Columns("Place of Birth").Visible = False
            .Columns("Gender").Visible = False
            .Columns("Height").Visible = False
            .Columns("Weight").Visible = False
            .Columns("Birthdate").Visible = False
            .Columns("Citizenship").Visible = False
            .Columns("Occupation").Visible = False
            .Columns("Phone Number").Visible = False
            .Columns("Mobile Number").Visible = True
            .Columns("Email Address").Visible = False
            .Columns("Street Address").Visible = False
            .Columns("Barangay ID").Visible = False
            .Columns("Barangay").Visible = False
            .Columns("Province ID").Visible = False
            .Columns("Province").Visible = False
            .Columns("Municipality ID").Visible = False
            .Columns("Municipality").Visible = False
            .Columns("Region ID").Visible = False
            .Columns("Region").Visible = False
            .Columns("ZIP Code").Visible = False
            .Columns("ICR Number").Visible = False

            .Columns("Name").Width = 400
            .Columns("First Name").Width = 200
            .Columns("Middle Name").Width = 200
            .Columns("Last Name").Width = 200
            .Columns("TIN").Width = 200
            .Columns("Mobile Number").Width = 200
            .Columns("Contact Person").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        End With
    End Sub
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
    Private Function ValidateTin(email As String, validatedEmail As TextBox, validator As String, aliasName As String) As Boolean
        ' Allow null or empty email, but validate if it has a value
        If String.IsNullOrEmpty(email) Then
            validatedEmail.BackColor = SystemColors.Window ' Reset to default color
            validatedEmail.ForeColor = SystemColors.WindowText
            Return True ' Email is considered valid if empty
        End If

        ' Validate email format if a value exists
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