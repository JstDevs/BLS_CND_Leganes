Imports System.Security.Policy
Imports System.Text.RegularExpressions
Imports System.Windows.Media.Animation

Public Class frmVendor
    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 24
    Dim strTable As String = "Vendor"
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

        SetPanelBackgroundImages()
        txtSearch.Text = ""
        subFormLoad()
        'subComboBoxLoad("Name", "Barangay", cbxBarangay)
        'subComboBoxLoad("Name", "Municipality", cbxMunicipality)
        subComboBoxLoadRegion("Name", "Region", cbxRegion)
        subComboBoxLoad("Name", "[Payment Method]", cbxPaymentMethod)
        subComboBoxLoad("Name", "VendorCustomerType", cbxVendorType)
        subComboBoxLoad("Name", "IndustryType", cbxIndustryType)
        subComboBoxLoadforTwoColumn("ID", "NumberOfDays", "Name", "[Payment Terms]", cbxPaymentTerms)
        subComboBoxLoadforTwoColumn("ID", "Name", "Code", "[Tax Code]", cbxTaxCode)
        dgList.ForeColor = Color.Black




        If Me.ClientSize.Width > 100 Then



            Dim remainingWidth As Integer = Me.ClientSize.Width


            Panel3.Width = remainingWidth / 2
            Panel2.Width = remainingWidth / 2


            Panel3.Left = 0
            Panel2.Left = Panel3.Right
        End If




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


    'Private Sub subComboBoxLoadRegion(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
    '    strSQL = "SELECT Code, " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

    '    dt = funExecuteQuery(strSQL)

    '    cbxParam.Items.Clear()
    '    cbxParam.DisplayMember = "Text"
    '    cbxParam.ValueMember = "Code"

    '    If dt.Rows.Count > 0 Then
    '        For i = 0 To dt.Rows.Count - 1
    '            Dim item As New Dictionary(Of String, String)
    '            item.Add("Text", dt.Rows(i)(strDatabaseColumn).ToString())
    '            item.Add("Code", dt.Rows(i)("Code").ToString()) ' Store the ID
    '            cbxParam.Items.Add(item)
    '        Next
    '        cbxParam.SelectedIndex = 0
    '    End If
    'End Sub

    'Private Sub cbxRegion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxRegion.SelectedIndexChanged
    '    If cbxRegion.SelectedItem IsNot Nothing Then
    '        Dim selectedRegion As Dictionary(Of String, String) = CType(cbxRegion.SelectedItem, Dictionary(Of String, String))
    '        Dim regionID As String = selectedRegion("Code")

    '        subComboBoxLoadFiltered("Name", "Province", "[Region Code]", regionID, cbxProvince)
    '    End If
    'End Sub

    'Private Sub cbxProvince_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxProvince.SelectedIndexChanged
    '    If cbxProvince.SelectedItem IsNot Nothing Then
    '        Dim selectedProvince As Dictionary(Of String, String) = CType(cbxProvince.SelectedItem, Dictionary(Of String, String))
    '        Dim provinceID As String = selectedProvince("Code")

    '        subComboBoxLoadFiltered("Name", "Municipality", "[Province Code]", provinceID, cbxMunicipality)
    '    End If
    'End Sub

    'Private Sub cbxMunicipality_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxMunicipality.SelectedIndexChanged
    '    If cbxMunicipality.SelectedItem IsNot Nothing Then
    '        Dim selectedMunicipality As Dictionary(Of String, String) = CType(cbxMunicipality.SelectedItem, Dictionary(Of String, String))
    '        Dim municipalityID As String = selectedMunicipality("Code")

    '        subComboBoxLoadFilteredBrgy("Name", "Barangay", "[Municipality Code]", municipalityID, cbxBarangay)
    '    End If
    'End Sub

    'Private Sub subComboBoxLoadFiltered(strDatabaseColumn As String, strDatabaseTable As String, filterColumn As String, filterValue As String, cbxParam As ComboBox)
    '    strSQL = "SELECT Code, " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE " & filterColumn & " = " & filterValue & " AND Active = 1"

    '    dt = funExecuteQuery(strSQL)

    '    cbxParam.Items.Clear()
    '    cbxParam.DisplayMember = "Text"
    '    cbxParam.ValueMember = "Code"

    '    If dt.Rows.Count > 0 Then
    '        For i = 0 To dt.Rows.Count - 1
    '            Dim item As New Dictionary(Of String, String)
    '            item.Add("Text", dt.Rows(i)(strDatabaseColumn).ToString())
    '            item.Add("Code", dt.Rows(i)("Code").ToString()) ' Store the ID
    '            cbxParam.Items.Add(item)
    '        Next
    '        cbxParam.SelectedIndex = 0
    '    End If
    'End Sub

    'Private Sub subComboBoxLoadFilteredBrgy(strDatabaseColumn As String, strDatabaseTable As String, filterColumn As String, filterValue As String, cbxParam As ComboBox)
    '    strSQL = "SELECT [Barangay Code], " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE " & filterColumn & " = " & filterValue & " AND Active = 1"

    '    dt = funExecuteQuery(strSQL)

    '    cbxParam.Items.Clear()
    '    cbxParam.DisplayMember = "Text"
    '    cbxParam.ValueMember = "[Barangay Code]"

    '    If dt.Rows.Count > 0 Then
    '        For i = 0 To dt.Rows.Count - 1
    '            Dim item As New Dictionary(Of String, String)
    '            item.Add("Text", dt.Rows(i)(strDatabaseColumn).ToString())
    '            item.Add("[Barangay Code]", dt.Rows(i)("[Barangay Code]").ToString()) ' Store the ID
    '            cbxParam.Items.Add(item)
    '        Next
    '        cbxParam.SelectedIndex = 0
    '    End If
    'End Sub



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

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

    End Sub
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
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
            Or varEmailAddress <> txtEmail.Text Or varWebsite <> txtWebsite.Text Or varZipCode <> txtZip.Text Or varVendorType <> cbxVendorType.Text Or varIndustryType <> cbxIndustryType.Text _
            Or varPaymentTerms <> cbxPaymentTerms.Text Or varPaymentMethod <> cbxPaymentMethod.Text Or varContactPerson <> txtContactPerson.Text Or varDeliveryLeadTime <> txtDeliveryLeadTime.Text _
            Or varRevenueDistrictOffice <> txtRevenueDistrictOffice.Text Or varTaxCode <> cbxTaxCode.Text Or varVatable <> isChecked Then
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
        checkboxVatable.Checked = False

        subDataGridViewLoad()
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        searchPanel.Enabled = True
        boolAdd = True
        txtSearch.Focus()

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
        cbxVendorType.Text = ""
        cbxIndustryType.Text = ""
        cbxPaymentTerms.Text = ""
        cbxPaymentMethod.Text = ""
        txtContactPerson.Text = ""
        txtDeliveryLeadTime.Text = ""
        txtRevenueDistrictOffice.Text = ""
        cbxTaxCode.Text = ""

    End Sub
    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, a.Code, a.Name, a.PaymentTermsID, b.Name AS 'Payment Terms', a.PaymentMethodID, c.Name AS 'Payment Method', a.DeliveryLeadTime AS 'Delivery Lead Time (no. of Days)', a.TIN, a.RDO, " &
            "a.Vatable, a.TaxCodeID, d.Name AS 'Tax Code', a.TypeID, e.Name AS 'Vendor Type', a.IndustryTypeID, f.Name AS 'Industry Type', a.ContactPerson, a.PhoneNumber, a.MobileNumber, a.EmailAddress, " &
            "a.Website, a.StreetAddress, a.BarangayID, g.Name AS 'Barangay', a.MunicipalityID, h.Name AS 'Municipality', a.ProvinceID, j.Name AS Province, a.RegionID, i.Name AS 'Region', a.ZIPCode" &
        " FROM  " & strTable & " AS a " &
          "INNER JOIN [Payment Terms] As b On a.PaymentTermsID = b.ID " &
          "INNER JOIN [Payment Method] As c On a.PaymentMethodID = c.ID " &
          "INNER JOIN [Tax Code] As d On a.TaxCodeID = d.ID " &
          "INNER JOIN VendorCustomerType As e On a.TypeID = e.ID " &
          "INNER JOIN IndustryType As f On a.IndustryTypeID = f.ID " &
          "LEFT JOIN Barangay As g On a.BarangayID = g.ID " &
          "LEFT JOIN Municipality As h On a.MunicipalityID = h.Code " &
          "LEFT JOIN Province As j On a.ProvinceID = j.Code " &
          "LEFT JOIN Region As i On a.RegionID = i.Code " &
        " WHERE (a.Active = 1) " &
        "ORDER by a.Name"
        dt = funExecuteQuery(strSQL)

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
            .Columns("Code").Width = 100
            .Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Payment Terms").Width = 140
            .Columns("Payment Method").Width = 140
            .Columns("Delivery Lead Time (no. of Days)").Width = 140
            .Columns("TIN").Width = 140
            .Columns("PaymentTermsID").Visible = False
            .Columns("PaymentMethodID").Width = 140
            .Columns("RDO").Visible = False
            .Columns("Vatable").Width = 100
            .Columns("TaxCodeID").Visible = False
            .Columns("Tax Code").Width = 140
            .Columns("TypeID").Visible = False
            .Columns("Vendor Type").Width = 140
            .Columns("IndustryTypeID").Visible = False
            .Columns("Industry Type").Width = 140
            .Columns("ContactPerson").Width = 140
            .Columns("PhoneNumber").Width = 140
            .Columns("MobileNumber").Width = 140
            .Columns("EmailAddress").Width = 140
            .Columns("Website").Width = 140
            .Columns("StreetAddress").Width = 140
            .Columns("BarangayID").Visible = False
            .Columns("Barangay").Width = 140
            .Columns("MunicipalityID").Visible = False
            .Columns("Municipality").Width = 140
            .Columns("ProvinceID").Visible = False
            .Columns("Province").Width = 140
            .Columns("RegionID").Visible = False
            .Columns("Region").Width = 140
            .Columns("ZIPCode").Width = 140

        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            txtSearch.Text = ""
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            searchPanel.Enabled = False
            subClearFields()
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
                strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL),"")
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

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtName.Text = "" _
           Or txtCode.Text = "" _
           Or txtTIN.Text = "" _
           Or txtAddress.Text = "" _
           Or cbxBarangay.Text = "" _
           Or cbxMunicipality.Text = "" _
           Or cbxProvince.Text = "" _
           Or cbxRegion.Text = "" _
           Or txtPhoneNumber.Text = "" _
           Or txtMobileNumber.Text = "" _
           Or txtEmail.Text = "" _
           Or txtZip.Text = "" _
           Or cbxVendorType.Text = "" _
           Or cbxIndustryType.Text = "" _
           Or cbxPaymentTerms.Text = "" _
           Or cbxPaymentMethod.Text = "" _
           Or txtContactPerson.Text = "" _
           Or txtDeliveryLeadTime.Text = "" _
           Or txtRevenueDistrictOffice.Text = "" _
           Or cbxTaxCode.Text = "" Then
            MessageBox.Show("Please fill-up All Fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim website As String = txtWebsite.Text.Trim()
        If website <> "" Then
            If Not ValidateEmail(txtWebsite.Text, txtWebsite, websitePattern, "Website") Then Exit Sub
        End If

        If website = "" Then
            txtWebsite.BackColor = SystemColors.Window ' Reset to default color if valid
            txtWebsite.ForeColor = SystemColors.WindowText

        End If

        'If Not ValidateEmail(txtPhoneNumber.Text, txtPhoneNumber, phonePattern, "Phone Number") Then Exit Sub
        If Not ValidateEmail(txtMobileNumber.Text, txtMobileNumber, phonePattern, "Mobile Number") Then Exit Sub
        If Not ValidateEmail(txtEmail.Text, txtEmail, emailPattern, "Email Address") Then Exit Sub



        If Not ValidateEmail(txtTIN.Text, txtTIN, tinPattern, "TIN") Then Exit Sub
        If Not ValidateEmail(txtDeliveryLeadTime.Text, txtDeliveryLeadTime, numberPattern, "Delivery Lead Time") Then Exit Sub

        Dim phoneNumber As String = txtPhoneNumber.Text.Trim()

        If phoneNumber.Length < 7 OrElse phoneNumber.Length > 20 Then
            MessageBox.Show("Please input valid 'Phone Number', example: +63 (08) 9XXXXXXXX", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub ' Stop execution if validation fails
        End If


        Dim selectedRegionCode As String = CType(cbxRegion.SelectedItem, ComboBoxItem).Value
        Dim selectedProvinceCode As String = CType(cbxProvince.SelectedItem, ComboBoxItem).Value
        Dim selectedMunicipalityCode As String = CType(cbxMunicipality.SelectedItem, ComboBoxItem).Value
        Dim selectedBarangayID As String = CType(cbxBarangay.SelectedItem, ComboBoxItem).Value


        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE (TIN = N'" & txtTIN.Text &
                                                            "')  OR (PhoneNumber = N'" & txtPhoneNumber.Text &
                                                            "') OR (MobileNumber = N'" & txtMobileNumber.Text &
                                                            "') OR (EmailAddress = N'" & funReplace(txtEmail.Text) &
                                                            "') AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Some Info Already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "INSERT INTO " & strTable & " (Code, Name, PaymentTermsID, PaymentMethodID, DeliveryLeadTime, TIN, RDO, Vatable, " &
                                                               "TaxCodeID, TypeID, IndustryTypeID, ContactPerson, PhoneNumber, MobileNumber, " &
                                                               "EmailAddress, Website, StreetAddress, BarangayID, MunicipalityID, ProvinceID, RegionID, ZIPCode, " &
                                                               "Active, [Created By], [Created Date]) " &
                                 "VALUES (N'" & funReplace(txtCode.Text) &
                                 "', N'" & funReplace(txtName.Text) &
                                 "', " & funGetID("Name", "[Payment Terms]", cbxPaymentTerms) &
                                 ", " & funGetID("Name", "[Payment Method]", cbxPaymentMethod) &
                                 ", " & txtDeliveryLeadTime.Text &
                                 ", N'" & funReplace(txtTIN.Text) &
                                 "', N'" & funReplace(txtRevenueDistrictOffice.Text) &
                                 "', " & If(checkboxVatable.Checked, 1, 0) &
                                 ", " & funGetID("Code", "[Tax Code]", cbxTaxCode) &
                                 ", " & funGetID("Name", "VendorCustomerType", cbxVendorType) &
                                 ", " & funGetID("Name", "IndustryType", cbxIndustryType) &
                                 ", N'" & funReplace(txtContactPerson.Text) &
                                 "', N'" & txtPhoneNumber.Text &
                                 "', N'" & txtMobileNumber.Text &
                                 "', N'" & funReplace(txtEmail.Text) &
                                 "', N'" & funReplace(txtWebsite.Text) &
                                 "', N'" & funReplace(txtAddress.Text) &
                                 "', " & selectedBarangayID &
                                 ", N'" & selectedMunicipalityCode & "'" &
                                 ", N'" & selectedProvinceCode & "'" &
                                 ", N'" & selectedRegionCode & "'" &
                                 ", N'" & txtZip.Text &
                                 "', 1, '" & strUser & "', GETDATE())"
                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL),"")
                    End If

                Else

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE (Code = N'" & funReplace(txtCode.Text) &
                                                            "') AND (TIN = " & txtTIN.Text &
                                                            ")  AND (PhoneNumber = N'" & txtPhoneNumber.Text &
                                                            "') AND (MobileNumber = N'" & txtMobileNumber.Text &
                                                            "') AND (EmailAddress = N'" & funReplace(txtEmail.Text) &
                                                            "') AND (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value &
                                                            ") AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Info already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "UPDATE " & strTable & " SET Code = '" & funReplace(txtCode.Text) &
                                 "',Name = '" & funReplace(txtName.Text) &
                                 "',PaymentTermsID = " & funGetID("Name", "[Payment Terms]", cbxPaymentTerms) &
                                 ",PaymentMethodID = '" & funGetID("Name", "[Payment Method]", cbxPaymentMethod) &
                                 "',DeliveryLeadTime = " & txtDeliveryLeadTime.Text &
                                 ",TIN = '" & funReplace(txtTIN.Text) &
                                 "',RDO = '" & funReplace(txtRevenueDistrictOffice.Text) &
                                 "',Vatable = " & If(checkboxVatable.Checked, 1, 0) &
                                 ",TaxCodeID = " & funGetID("Code", "[Tax Code]", cbxTaxCode) &
                                 ",TypeID = " & funGetID("Name", "VendorCustomerType", cbxVendorType) &
                                 ",IndustryTypeID = " & funGetID("Name", "IndustryType", cbxIndustryType) &
                                 ",ContactPerson = '" & funReplace(txtContactPerson.Text) &
                                 "',PhoneNumber = '" & txtPhoneNumber.Text &
                                 "',MobileNumber = '" & txtMobileNumber.Text &
                                 "',EmailAddress = '" & funReplace(txtEmail.Text) &
                                 "',Website = '" & funReplace(txtWebsite.Text) &
                                 "',StreetAddress = '" & funReplace(txtAddress.Text) &
                                 "',BarangayID = " & selectedBarangayID &
                                 ",MunicipalityID = N'" & selectedMunicipalityCode & "'" &
                                 ",ProvinceID = N'" & selectedProvinceCode & "'" &
                                 ",RegionID = N'" & selectedRegionCode & "'" &
                                 ",ZIPCode = " & txtZip.Text &
                                 ", [Modify By] = '" & strUser & "', [Modify Date] = GETDATE() " &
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
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            searchclass()
        End If
    End Sub
    Private Sub searchclass()
        Dim searchbox As String
        searchbox = txtSearch.Text
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & searchbox & "%' OR TIN like '%" & searchbox & "%' " &
                "Or Code Like '%" & searchbox & "%' OR PhoneNumber like '%" & searchbox & "%' OR MobileNumber like '%" & searchbox & "%' OR EmailAddress like '%" & searchbox & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If

    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then

            'varRegion = dgList.Item("Region", dgList.CurrentRow.Index).Value
            'varProvince = dgList.Item("Province", dgList.CurrentRow.Index).Value
            'varMunicipality = dgList.Item("Municipality", dgList.CurrentRow.Index).Value
            'varBarangay = dgList.Item("Barangay", dgList.CurrentRow.Index).Value

            'If cbxRegion.Items.Count > 0 Then cbxRegion.SelectedIndex = cbxRegion.FindStringExact(varRegion)
            'If cbxProvince.Items.Count > 0 Then cbxProvince.SelectedIndex = cbxProvince.FindStringExact(varProvince)
            'If cbxMunicipality.Items.Count > 0 Then cbxMunicipality.SelectedIndex = cbxMunicipality.FindStringExact(varMunicipality)
            'If cbxBarangay.Items.Count > 0 Then cbxBarangay.SelectedIndex = cbxBarangay.FindStringExact(varBarangay)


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
            varStreetAddress = dgList.Item("StreetAddress", dgList.CurrentRow.Index).Value
            txtAddress.Text = varStreetAddress
            'varBarangay = dgList.Item("Barangay", dgList.CurrentRow.Index).Value
            'cbxBarangay.Text = varBarangay
            'varMunicipality = dgList.Item("Municipality", dgList.CurrentRow.Index).Value
            'cbxMunicipality.Text = varMunicipality
            'varProvince = dgList.Item("Province", dgList.CurrentRow.Index).Value
            'cbxProvince.Text = varProvince
            'varRegion = dgList.Item("Region", dgList.CurrentRow.Index).Value
            'cbxRegion.Text = varRegion
            varPhoneNumber = dgList.Item("PhoneNumber", dgList.CurrentRow.Index).Value
            txtPhoneNumber.Text = varPhoneNumber
            varMobileNumber = dgList.Item("MobileNumber", dgList.CurrentRow.Index).Value
            txtMobileNumber.Text = varMobileNumber
            varEmailAddress = dgList.Item("EmailAddress", dgList.CurrentRow.Index).Value
            txtEmail.Text = varEmailAddress
            varWebsite = dgList.Item("Website", dgList.CurrentRow.Index).Value
            txtWebsite.Text = varWebsite
            varZipCode = dgList.Item("ZIPCode", dgList.CurrentRow.Index).Value
            txtZip.Text = varZipCode
            varVendorType = dgList.Item("Vendor Type", dgList.CurrentRow.Index).Value
            cbxVendorType.Text = varVendorType
            varIndustryType = dgList.Item("Industry Type", dgList.CurrentRow.Index).Value
            cbxIndustryType.Text = varIndustryType
            varPaymentTerms = dgList.Item("Payment Terms", dgList.CurrentRow.Index).Value
            cbxPaymentTerms.Text = varPaymentTerms
            varPaymentMethod = dgList.Item("Payment Method", dgList.CurrentRow.Index).Value
            cbxPaymentMethod.Text = varPaymentMethod
            varContactPerson = dgList.Item("ContactPerson", dgList.CurrentRow.Index).Value
            txtContactPerson.Text = varContactPerson
            varDeliveryLeadTime = dgList.Item("Delivery Lead Time (no. of Days)", dgList.CurrentRow.Index).Value
            txtDeliveryLeadTime.Text = varDeliveryLeadTime
            varRevenueDistrictOffice = dgList.Item("RDO", dgList.CurrentRow.Index).Value
            txtRevenueDistrictOffice.Text = varRevenueDistrictOffice
            varTaxCode = dgList.Item("Tax Code", dgList.CurrentRow.Index).Value
            cbxTaxCode.Text = varTaxCode
            varVatable = dgList.Item("Vatable", dgList.CurrentRow.Index).Value
            isChecked = varVatable
            If isChecked = True Then
                checkboxVatable.Checked = True
            Else
                checkboxVatable.CheckState = False
            End If

        End If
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
    'Private Function ValidateUrl(url As String, validatedUrl As TextBox)

    '    If Regex.IsMatch(url, websitePattern) Then
    '        Return True
    '    Else
    '        Return False
    '    End If
    'End Function
    'Private Function ValidateTIN(taxpayernumber As String, validatedTIN As TextBox)

    '    If Regex.IsMatch(taxpayernumber, tinPattern) Then
    '        Return True
    '    Else
    '        Return False
    '    End If
    'End Function
    'Private Function ValidatePhoneNumber(phoneNumber As String, validatedNumber As TextBox)

    '    If Regex.IsMatch(phoneNumber, phonePattern) Then
    '        Return True
    '    Else
    '        Return False
    '    End If
    'End Function
    'Private Function alertDeliveryTime(deliveryTime As String, alertTime As TextBox)

    '    If deliveryTime >= 91 Then
    '        MessageBox.Show("Delivery Time is more than 3 months!.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '    End If

    '    If Regex.IsMatch(deliveryTime, numberPattern) Then
    '        Return True
    '    Else
    '        Return False
    '    End If
    'End Function


End Class