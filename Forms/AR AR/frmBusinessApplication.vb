Imports System.Data.SqlClient
Imports System.IO
Imports System.Runtime.InteropServices.ComTypes
Imports System.Text
Imports Org.BouncyCastle.Crypto.Parameters
Imports Org.BouncyCastle.Ocsp

Public Class frmBusinessApplication
    Dim strSQL, strSQLTotal, strSQLAttachment, varLinkID, strSQLItem As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAttachment, boolDataGridViewCellClickItem As Boolean
    Dim lngDataGridIndex As Long
    Dim strSQLupdate, strImageToBase64, refID As String
    Dim lngAccessID As Long = 35
    Dim strTable As String = "[Business Application]"
    Dim varLink, varApplicantType, varModeOfPayment, varDTI_SEC_CDA_Reg, varBusinessType, varAmendmentFrom, varAmendmentTo, varTaxIncentives, varCustomerID, varBusinessName, varTradeNameFranchise, varStreetAddress, varBarangay, varMunicipality, varProvince, varRegion, varZIPCode, varTelephoneNumber, varMobileNumber, varEmailAddress, varBusinessArea, varTotalEmployee, varLessorFullName, varMonthlyRental, varLessorAddress, varLessorNumber, varLessorEmail, varResidingLGU, varContactPerson, varContactNumber, varContactEmail As String
    Public CustomerID As String
    Dim varApplicationDate, varDTI_SEC_CDA_RegDate As Object
    Dim dtAttachments As DataTable
    Dim dtItemList As DataTable

    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0

        SetPanelBackgroundImages()

        txtSearch.Text = ""
        subFormLoad()
        dgList.ForeColor = Color.Black
        dgItemList.ForeColor = Color.Black
        dgvAttachment.ForeColor = Color.Black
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

        If Panel5 IsNot Nothing Then
            Panel5.BackgroundImage = resourcesManager.activeBackground
            Panel5.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel7 IsNot Nothing Then
            Panel7.BackgroundImage = resourcesManager.activeBackground
            Panel7.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel117 IsNot Nothing Then
            Panel117.BackgroundImage = resourcesManager.activeBackground
            Panel117.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel9 IsNot Nothing Then
            Panel9.BackgroundImage = resourcesManager.activeBackground
            Panel9.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If varModeOfPayment <> varModeOfPayment Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            Else
                Me.Dispose()
            End If
        Else
            Me.Dispose()
        End If
    End Sub
    Public Sub LoadCommunityTaxCertificateData(customerID As Integer)
        strSQL = "SELECT a.ID, a.Code, a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, a.[Phone Number], a.[Mobile Number], a.[Email Address], " &
                               "a.[Civil Status], a.[Place of Birth], a.Gender, a.Height, a.Weight, a.Birthdate, a.Citizenship, a.Occupation, " &
                               "a.[Street Address], g.Name AS 'Barangay', h.Name AS 'Municipality', j.Name AS 'Province', i.Name AS 'Region', a.[ZIP Code], a.[ICR Number], [Contact Person] " &
                               "FROM Customer AS a " &
                               "LEFT JOIN Barangay AS g ON a.[Barangay ID] = g.ID " &
                               "LEFT JOIN Municipality AS h ON a.[Municipality ID] = h.Code " &
                               "LEFT JOIN Province AS j ON a.[Province ID] = j.Code " &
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
                .txtLastName.Text = row("Last Name").ToString()
                .txtFirstName.Text = row("First Name").ToString()
                .txtMiddleName.Text = row("Middle Name").ToString()
                .txtAddress.Text = row("Street Address").ToString()
                .txtBarangay.Text = row("Barangay").ToString()
                .txtMunicipality.Text = row("Municipality").ToString()
                .txtRegion.Text = row("Region").ToString()
                .txtZipCode.Text = row("ZIP Code").ToString()
                .txtEmailAddress.Text = row("Email Address").ToString()
                .txtTelephoneNumber.Text = row("Phone Number").ToString()
                .txtMobileNumber.Text = row("Mobile Number").ToString()
                .txtContactPerson.Text = row("Contact Person").ToString()
            End With
        End If
    End Sub
    Private Sub subArrangeListGrid()
        With dgItemList
            '.Columns("ID").Visible = False
            .Columns("Line of Business").Width = 200
            .Columns("No Units").Width = 50
            .Columns("Capitalization").Width = 50
            .Columns("Gross Sales").Width = 50
        End With
    End Sub
    Private Sub subFormLoad()

        subDataGridViewLoad()
        subArrangeGrid()
        subDatalistGridViewLoad()
        subArrangeListGrid()
        dgAttachmentListPopulate()
        'subComboBoxLoad("Name", "Barangay", cbxBusinessBarangay)
        'subComboBoxLoad("Name", "Municipality", cbxBusinessMunicipality)
        subComboBoxLoadRegion("Name", "Region", cbxBusinessRegion)
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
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


    Private Sub cbxRegion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxBusinessRegion.SelectedIndexChanged
        If cbxBusinessRegion.SelectedItem IsNot Nothing Then
            Dim selectedRegion As ComboBoxItem = CType(cbxBusinessRegion.SelectedItem, ComboBoxItem)
            Dim regionID As String = selectedRegion.Value
            subComboBoxLoadFiltered("Name", "Province", "[Region Code]", regionID, cbxBusinessProvince)
        End If
    End Sub

    Private Sub cbxProvince_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxBusinessProvince.SelectedIndexChanged
        If cbxBusinessProvince.SelectedItem IsNot Nothing Then
            Dim selectedProvince As ComboBoxItem = CType(cbxBusinessProvince.SelectedItem, ComboBoxItem)
            Dim provinceID As String = selectedProvince.Value
            subComboBoxLoadFiltered("Name", "Municipality", "[Province Code]", provinceID, cbxBusinessMunicipality)
        End If
    End Sub

    Private Sub cbxMunicipality_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxBusinessMunicipality.SelectedIndexChanged
        If cbxBusinessMunicipality.SelectedItem IsNot Nothing Then
            Dim selectedMunicipality As ComboBoxItem = CType(cbxBusinessMunicipality.SelectedItem, ComboBoxItem)
            Dim municipalityID As String = selectedMunicipality.Value
            subComboBoxLoadFilteredBrgy("Name", "Barangay", "[Municipality Code]", municipalityID, cbxBusinessBarangay)
        End If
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
    Private Sub dgAttachmentListPopulate()

        If dgList.Rows.Count > 0 Then
            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & varLink & ""

            dtAttachments = funExecuteQuery(strSQLAttachment)

            boolDataGridViewCellClickAttachment = False
            dgvAttachment.DataSource = dtAttachments
            boolDataGridViewCellClickAttachment = True

            If dtAttachments.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If
        Else
            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & 1 & ""

            dtAttachments = funExecuteQuery(strSQLAttachment)

            boolDataGridViewCellClickAttachment = False
            dgvAttachment.DataSource = dtAttachments
            boolDataGridViewCellClickAttachment = True

            If dtAttachments.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If

        End If

    End Sub
    Private Sub subDatalistGridViewLoad()
        Dim dtNewRow As DataRow

        If dgList.Rows.Count > 0 Then
            strSQLItem = "Select [Line of Business], [No Units], [Capitalization], [Gross Sales]  " &
                     "FROM [Business Activity] " &
                     "Where [Link ID] = " & varLink & ""

            dtItemList = funExecuteQuery(strSQLItem)

            boolDataGridViewCellClickItem = False
            dgItemList.DataSource = dtItemList
            boolDataGridViewCellClickItem = True

            If dtItemList.Rows.Count > 0 Then
                ' Add an empty row for input
                dtNewRow = dtItemList.NewRow()
                dtItemList.Rows.Add(dtNewRow)
            End If
        Else
            strSQLItem = "Select [Line of Business], [No Units], [Capitalization], [Gross Sales]  " &
                     "FROM [Business Activity] " &
                     "Where [Link ID] = " & 1 & ""
            dtItemList = funExecuteQuery(strSQLItem)

            boolDataGridViewCellClickItem = False
            dgItemList.DataSource = dtItemList
            boolDataGridViewCellClickItem = True

            If dtItemList.Rows.Count > 0 Then
                ' Add an empty row for input
                dtNewRow = dtItemList.NewRow()
                dtItemList.Rows.Add(dtNewRow)
            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If
        End If

        ' Allow the user to edit the new row
        dgItemList.ReadOnly = False
        dgItemList.AllowUserToAddRows = True
    End Sub

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT " &
           "a.[Link ID], " &
           "a.[Applicant Type], " &
           "a.[Mode of Payment], " &
           "a.[Application Date], " &
           "a.[DTI/SEC/CDA Registration], " &
           "a.[DTI/SEC/CDA Registration Date], " &
           "a.[Business Type], " &
           "a.[Amendment from], " &
           "a.[Amendment to], " &
           "a.[Tax Incentives], " &
           "a.[Customer ID], " &
           "a.[Business Name], " &
           "a.[Trade Name/Franchise], " &
           "a.[Street Address], " &
           "b.[Name] As 'Barangay', " &
           "c.[Name] As 'Municipality', " &
           "j.[Name] As 'Province', " &
           "d.[Name] As 'Region', " &
           "a.[ZIP Code], " &
           "a.[Telephone Number], " &
           "a.[Mobile Number], " &
           "a.[Email Address], " &
           "a.[Business Area], " &
           "a.[Total Employee], " &
           "a.[Lessor Full Name], " &
           "a.[Monthly Rental], " &
           "a.[Lessor Address], " &
           "a.[Lessor Number], " &
           "a.[Lessor Email], " &
           "a.[Residing LGU], " &
           "a.[Contact Person], " &
           "a.[Contact Number], " &
           "a.[Contact Email] " &
           "FROM " & strTable & " As a " &
           "LEFT Join Barangay As b On a.[Barangay ID] = b.ID " &
           "LEFT Join Municipality As c On a.[Municipality ID] = c.Code " &
           "LEFT Join Province As j On a.[Province ID] = j.Code " &
           "LEFT Join Region As d On a.[Region ID] = d.Code " &
           "WHERE (a.Active = 1) "

        dt = funExecuteQuery(strSQL)

        boolDataGridViewCellClick = False
        dgList.DataSource = dt
        boolDataGridViewCellClick = True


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


            .Columns("Link ID").Visible = False

        End With
    End Sub
    Private Function GetApplicationType() As String
        If RBNew.Checked Then
            Return "New"
        ElseIf RBRenewal.Checked Then
            Return "Renewal"
        Else
            Return String.Empty ' or handle the case when neither is checked
        End If
    End Function

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            txtSearch.Text = ""
            lngDataGridIndex = 0
            ClearDataGridViewRows(dgItemList)
            ClearDataGridViewRows(dgvAttachment)
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub ClearDataGridViewRows(dgv As DataGridView)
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
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Function funDeleteValidate(dbTable As String, dbColumn As String, selectedRow As Object, aliasNmae As String)

        dt = funExecuteQuery("SELECT ID FROM " & dbTable & " WHERE (" & dbColumn & " = '" & selectedRow &
                                                    "') AND (Active = 1)")

        If dt.Rows.Count > 0 Then
            MessageBox.Show($"{aliasNmae}", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return False

        Else
            Return True
        End If


    End Function
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click



        If funAccess(lngAccessID, "[Delete]") Then

            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE [Business Application] SET Active = 0, [Modify Date] = GETDATE(), [Modify By] = '" & strUser &
                                 "' WHERE ([Link ID] = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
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
    Private Function GetPaymentFrequency() As String
        If RBAnnually.Checked Then
            Return "Annually"
        ElseIf RBSemiAnnually.Checked Then
            Return "Semi-Annually"
        ElseIf RBQuarterly.Checked Then
            Return "Quarterly"
        Else
            Return String.Empty ' or handle the case when none is checked
        End If
    End Function
    Private Function GetBusinessType() As String
        If RBTypeSingle.Checked Then
            Return "Single"
        ElseIf RBTypePartnership.Checked Then
            Return "Partnership"
        ElseIf RBTypeCorporation.Checked Then
            Return "Corporation"
        ElseIf RBTypeCooperative.Checked Then
            Return "Cooperative"
        Else
            Return String.Empty ' or handle the case when none is checked
        End If
    End Function
    Function GetAmendmentFromType() As String
        If RBFromSingle.Checked Then
            Return "Single"
        ElseIf RBFromPartnership.Checked Then
            Return "Partnership"
        ElseIf RBFromCorporation.Checked Then
            Return "Corporation"
        Else
            Return String.Empty ' or handle the case when none is checked
        End If
    End Function
    Function GetAmendmentToType() As String
        If RBToSingle.Checked Then
            Return "Single"
        ElseIf RBToPartnership.Checked Then
            Return "Partnership"
        ElseIf RBToCorporation.Checked Then
            Return "Corporation"
        Else
            Return String.Empty ' or handle the case when none is checked
        End If
    End Function
    Private Sub RBYes_CheckedChanged(sender As Object, e As EventArgs) Handles RBYes.CheckedChanged, RBNo.CheckedChanged
        GetIncentivesDescription()
    End Sub

    Function GetIncentivesDescription() As String
        If RBNo.Checked Then
            txtIncentivesDescription.Enabled = False
            txtIncentivesDescription.Text = String.Empty
            Return "No"
        ElseIf RBYes.Checked Then
            txtIncentivesDescription.Enabled = True
            txtIncentivesDescription.Focus()
            Return "Yes, " & txtIncentivesDescription.Text.Trim()
        Else
            Return String.Empty ' or handle the case when neither is checked
        End If
    End Function
    Sub SetIncentivesControls()
        If varTaxIncentives.StartsWith("No") Then
            RBNo.Checked = True
            txtIncentivesDescription.Enabled = False
            txtIncentivesDescription.Text = String.Empty
        ElseIf varTaxIncentives.StartsWith("Yes") Then
            RBYes.Checked = True
            txtIncentivesDescription.Enabled = True
            txtIncentivesDescription.Focus()

            ' Extract the description after "Yes, "
            Dim description As String = varTaxIncentives.Substring("Yes, ".Length).Trim()
            txtIncentivesDescription.Text = description
        Else
            ' Handle the case when neither "No" nor "Yes" is found
            RBNo.Checked = False
            RBYes.Checked = False
            txtIncentivesDescription.Enabled = False
            txtIncentivesDescription.Text = String.Empty
        End If
    End Sub

    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long
        If boolDataGridViewCellClick Then
            Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = @ParamText)"
            Using cmd As New SqlCommand(query, transaction.Connection, transaction)
                cmd.Parameters.AddWithValue("@ParamText", cbxParam.Text)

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
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        If txtFirstName.Text = "" _
           Or txtMiddleName.Text = "" _
           Or txtLastName.Text = "" Then
            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim selectedRegionCode As String = CType(cbxBusinessRegion.SelectedItem, ComboBoxItem).Value
        Dim selectedProvinceCode As String = CType(cbxBusinessProvince.SelectedItem, ComboBoxItem).Value
        Dim selectedMunicipalityCode As String = CType(cbxBusinessMunicipality.SelectedItem, ComboBoxItem).Value
        Dim selectedBarangayID As String = CType(cbxBusinessBarangay.SelectedItem, ComboBoxItem).Value

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

                Try
                    ' Insert or update [AP AR] table
                    Dim refID As String
                    If boolAdd Then
                        refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")
                        Dim apArInsertCommand As String = "INSERT INTO [dbo].[Business Application] " &
           "([Link ID], [Applicant Type], [Mode of Payment], [Application Date], [DTI/SEC/CDA Registration], [DTI/SEC/CDA Registration Date], " &
           "[Business Type], [Amendment from], [Amendment to], [Tax Incentives], [Customer ID], [Business Name], [Trade Name/Franchise], " &
           "[Street Address], [Barangay ID], [Municipality ID], [Region ID], [ZIP Code], [Telephone Number], [Mobile Number], [Email Address], " &
           "[Business Area], [Total Employee], [Lessor Full Name], [Monthly Rental], [Active], [Created By], [Created Date], " &
           "[Lessor Address], [Lessor Number], [Lessor Email], [Residing LGU], " &
           "[Contact Person], [Contact Number], [Contact Email])" &
           "VALUES (@ReferenceID, @ApplicantType, @ModeOfPayment, @ApplicationDate, @DTI_SEC_CDA_Registration, @DTI_SEC_CDA_RegistrationDate, " &
           "@BusinessType, @AmendmentFrom, @AmendmentTo, @TaxIncentives, @CustomerID, @BusinessName, @TradeName_Franchise, " &
           "@StreetAddress, @BarangayID, @MunicipalityID, @ProvinceID, @RegionID, @ZIPCode, @TelephoneNumber, @MobileNumber, @EmailAddress, " &
           "@BusinessArea, @TotalEmployee, @LessorFullName, @MonthlyRental, @Active, @CreatedBy, GETDATE(), " &
           "@LessorAddress, @LessorNumber, @LessorEmail, @ResidingLGU, " &
           "@ContactPerson, @ContactNumber, @ContactEmail )"

                        Dim apArParameters As SqlParameter() = {
    New SqlParameter("@ReferenceID", refID),
    New SqlParameter("@ApplicantType", GetApplicationType()),
    New SqlParameter("@ModeOfPayment", GetPaymentFrequency()),
    New SqlParameter("@ApplicationDate", dtpApplicationDate.Value),
    New SqlParameter("@DTI_SEC_CDA_Registration", If(String.IsNullOrEmpty(txtRegistrationNumber.Text), " ", txtRegistrationNumber.Text)),
    New SqlParameter("@DTI_SEC_CDA_RegistrationDate", dtpRegistrationDate.Value),
    New SqlParameter("@BusinessType", GetBusinessType()),
    New SqlParameter("@AmendmentFrom", GetAmendmentFromType()),
    New SqlParameter("@AmendmentTo", GetAmendmentToType()),
    New SqlParameter("@TaxIncentives", GetIncentivesDescription()),
    New SqlParameter("@CustomerID", CustomerID),
    New SqlParameter("@BusinessName", If(String.IsNullOrEmpty(txtBusinessName.Text), " ", txtBusinessName.Text)),
    New SqlParameter("@TradeName_Franchise", If(String.IsNullOrEmpty(txtTradeName.Text), " ", txtTradeName.Text)),
    New SqlParameter("@StreetAddress", If(String.IsNullOrEmpty(txtBusinessAddress.Text), " ", txtBusinessAddress.Text)),
    New SqlParameter("@BarangayID", selectedBarangayID),
    New SqlParameter("@MunicipalityID", selectedMunicipalityCode),
    New SqlParameter("@ProvinceID", selectedProvinceCode),
    New SqlParameter("@RegionID", selectedRegionCode),
    New SqlParameter("@ZIPCode", If(String.IsNullOrEmpty(txtBusinessZipCode.Text), " ", txtBusinessZipCode.Text)),
    New SqlParameter("@TelephoneNumber", If(String.IsNullOrEmpty(txtBusinessTelephone.Text), " ", txtBusinessTelephone.Text)),
    New SqlParameter("@MobileNumber", If(String.IsNullOrEmpty(txtBusinessMobile.Text), " ", txtBusinessMobile.Text)),
    New SqlParameter("@EmailAddress", If(String.IsNullOrEmpty(txtBusinessEmail.Text), " ", txtBusinessEmail.Text)),
    New SqlParameter("@BusinessArea", If(String.IsNullOrEmpty(txtBusinessArea.Text), " ", txtBusinessArea.Text)),
    New SqlParameter("@TotalEmployee", If(String.IsNullOrEmpty(txtTotalEmployees.Text), " ", txtTotalEmployees.Text)),
    New SqlParameter("@LessorFullName", If(String.IsNullOrEmpty(txtLessorFullName.Text), " ", txtLessorFullName.Text)),
    New SqlParameter("@MonthlyRental", Decimal.Parse(If(String.IsNullOrEmpty(txtMonthlyRental.Text), "0", txtMonthlyRental.Text))),
    New SqlParameter("@Active", 1),
    New SqlParameter("@CreatedBy", strUser),
    New SqlParameter("@LessorAddress", If(String.IsNullOrEmpty(txtLessorAddress.Text), " ", txtLessorAddress.Text)),
    New SqlParameter("@LessorNumber", If(String.IsNullOrEmpty(txtLessorNumber.Text), " ", txtLessorNumber.Text)),
    New SqlParameter("@LessorEmail", If(String.IsNullOrEmpty(txtLessorEmail.Text), " ", txtLessorEmail.Text)),
    New SqlParameter("@ResidingLGU", If(String.IsNullOrEmpty(txtResidingLgu.Text), " ", txtResidingLgu.Text)),
    New SqlParameter("@ContactPerson", If(String.IsNullOrEmpty(txtContactPerson.Text), " ", txtContactPerson.Text)),
    New SqlParameter("@ContactNumber", If(String.IsNullOrEmpty(txtContactNumber.Text), " ", txtContactNumber.Text)),
    New SqlParameter("@ContactEmail", If(String.IsNullOrEmpty(txtContactEmail.Text), " ", txtContactEmail.Text))
}
                        transactionLog.AppendLine("Executing INSERT INTO " & strTable)
                        For Each param As SqlParameter In apArParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Table] table.")
                        End If


                    Else
                        Dim apArUpdateCommand As String = "UPDATE [dbo].[Business Application] SET " &
           "[Applicant Type] = @ApplicantType, " &
           "[Mode of Payment] = @ModeOfPayment, " &
           "[Application Date] = @ApplicationDate, " &
           "[DTI/SEC/CDA Registration] = @DTI_SEC_CDA_Registration, " &
           "[DTI/SEC/CDA Registration Date] = @DTI_SEC_CDA_RegistrationDate, " &
           "[Business Type] = @BusinessType, " &
           "[Amendment from] = @AmendmentFrom, " &
           "[Amendment to] = @AmendmentTo, " &
           "[Tax Incentives] = @TaxIncentives, " &
           "[Customer ID] = @CustomerID, " &
           "[Business Name] = @BusinessName, " &
           "[Trade Name/Franchise] = @TradeName_Franchise, " &
           "[Street Address] = @StreetAddress, " &
           "[Barangay ID] = @BarangayID, " &
           "[Municipality ID] = @MunicipalityID, " &
           "[Province ID] = @ProvinceID, " &
           "[Region ID] = @RegionID, " &
           "[ZIP Code] = @ZIPCode, " &
           "[Telephone Number] = @TelephoneNumber, " &
           "[Mobile Number] = @MobileNumber, " &
           "[Email Address] = @EmailAddress, " &
           "[Business Area] = @BusinessArea, " &
           "[Total Employee] = @TotalEmployee, " &
           "[Lessor Full Name] = @LessorFullName, " &
           "[Monthly Rental] = @MonthlyRental, " &
           "[Active] = @Active, " &
           "[Created By] = @CreatedBy, " &
           "[Created Date] = GETDATE(), " &
           "[Lessor Address] = @LessorAddress, " &
           "[Lessor Number] = @LessorNumber, " &
           "[Lessor Email] = @LessorEmail, " &
           "[Residing LGU] = @ResidingLGU, " &
           "[Contact Person] = @ContactPerson, " &
           "[Contact Number] = @ContactNumber, " &
           "[Contact Email] = @ContactEmail " &
           "WHERE (ID = @ID)"

                        Dim apArUpdateParameters As SqlParameter() = {
    New SqlParameter("@ApplicantType", GetApplicationType()),
    New SqlParameter("@ModeOfPayment", GetPaymentFrequency()),
    New SqlParameter("@ApplicationDate", dtpApplicationDate.Value),
    New SqlParameter("@DTI_SEC_CDA_Registration", If(String.IsNullOrEmpty(txtRegistrationNumber.Text), " ", txtRegistrationNumber.Text)),
    New SqlParameter("@DTI_SEC_CDA_RegistrationDate", dtpRegistrationDate.Value),
    New SqlParameter("@BusinessType", GetBusinessType()),
    New SqlParameter("@AmendmentFrom", GetAmendmentFromType()),
    New SqlParameter("@AmendmentTo", GetAmendmentToType()),
    New SqlParameter("@TaxIncentives", GetIncentivesDescription()),
    New SqlParameter("@CustomerID", varCustomerID),
    New SqlParameter("@BusinessName", If(String.IsNullOrEmpty(txtBusinessName.Text), " ", txtBusinessName.Text)),
    New SqlParameter("@TradeName_Franchise", If(String.IsNullOrEmpty(txtTradeName.Text), " ", txtTradeName.Text)),
    New SqlParameter("@StreetAddress", If(String.IsNullOrEmpty(txtBusinessAddress.Text), " ", txtBusinessAddress.Text)),
    New SqlParameter("@BarangayID", selectedBarangayID),
    New SqlParameter("@MunicipalityID", selectedMunicipalityCode),
    New SqlParameter("@ProvinceID", selectedProvinceCode),
    New SqlParameter("@RegionID", selectedRegionCode),
    New SqlParameter("@ZIPCode", If(String.IsNullOrEmpty(txtBusinessZipCode.Text), " ", txtBusinessZipCode.Text)),
    New SqlParameter("@TelephoneNumber", If(String.IsNullOrEmpty(txtBusinessTelephone.Text), " ", txtBusinessTelephone.Text)),
    New SqlParameter("@MobileNumber", If(String.IsNullOrEmpty(txtBusinessMobile.Text), " ", txtBusinessMobile.Text)),
    New SqlParameter("@EmailAddress", If(String.IsNullOrEmpty(txtBusinessEmail.Text), " ", txtBusinessEmail.Text)),
    New SqlParameter("@BusinessArea", If(String.IsNullOrEmpty(txtBusinessArea.Text), " ", txtBusinessArea.Text)),
    New SqlParameter("@TotalEmployee", If(String.IsNullOrEmpty(txtTotalEmployees.Text), " ", txtTotalEmployees.Text)),
    New SqlParameter("@LessorFullName", If(String.IsNullOrEmpty(txtLessorFullName.Text), " ", txtLessorFullName.Text)),
    New SqlParameter("@MonthlyRental", Decimal.Parse(If(String.IsNullOrEmpty(txtMonthlyRental.Text), "0", txtMonthlyRental.Text))),
    New SqlParameter("@Active", 1),
    New SqlParameter("@CreatedBy", strUser),
    New SqlParameter("@LessorAddress", If(String.IsNullOrEmpty(txtLessorAddress.Text), " ", txtLessorAddress.Text)),
    New SqlParameter("@LessorNumber", If(String.IsNullOrEmpty(txtLessorNumber.Text), " ", txtLessorNumber.Text)),
    New SqlParameter("@LessorEmail", If(String.IsNullOrEmpty(txtLessorEmail.Text), " ", txtLessorEmail.Text)),
    New SqlParameter("@ResidingLGU", If(String.IsNullOrEmpty(txtResidingLgu.Text), " ", txtResidingLgu.Text)),
    New SqlParameter("@ContactPerson", If(String.IsNullOrEmpty(txtContactPerson.Text), " ", txtContactPerson.Text)),
    New SqlParameter("@ContactNumber", If(String.IsNullOrEmpty(txtContactNumber.Text), " ", txtContactNumber.Text)),
    New SqlParameter("@ContactEmail", If(String.IsNullOrEmpty(txtContactEmail.Text), " ", txtContactEmail.Text)),
                New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
            }
                        transactionLog.AppendLine("Executing Update INTO " & strTable)
                        For Each param As SqlParameter In apArUpdateParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                            Throw New Exception("Failed to update [Transaction Table] table.")
                        End If
                    End If
                    For Each row As DataGridViewRow In dgItemList.Rows
                        If Not row.IsNewRow Then
                            Dim uniqueID As String = row.Cells("Line of Business").Value.ToString()
                            Dim itemID As String = row.Cells("No Units").Value.ToString()
                            Dim quantity As Decimal = Decimal.Parse(row.Cells("Capitalization").Value.ToString())
                            Dim unitID As String = row.Cells("Gross Sales").Value.ToString()

                            Dim transactionItemsInsertCommand As String = "INSERT INTO [Business Activity] ([Link ID], [Line of Business], " &
                                "[No Units], Capitalization, [Gross Sales]) " &
                                "VALUES (@LinkID, @LineofBusiness, @NoUnits, @Capitalization, @GrossSales)"

                            Dim transactionItemsParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", refID),
                            New SqlParameter("@LineofBusiness", uniqueID),
                            New SqlParameter("@NoUnits", itemID),
                            New SqlParameter("@Capitalization", quantity),
                            New SqlParameter("@GrossSales", unitID)
                        }

                            transactionLog.AppendLine("Executing INSERT INTO " & "Business Activity")
                            For Each param As SqlParameter In transactionItemsParameters
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next
                            If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
                                Throw New Exception("Failed to insert into [Transaction Items] table.")
                            End If
                        End If
                    Next
                    Dim deleteTransactionAttachmentsCommand As String = "DELETE FROM [Attachment] WHERE [Link ID] = @LinkID"
                    Dim deleteTransactionAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                    funExecuteNoneQueryTransaction(deleteTransactionAttachmentsCommand, deleteTransactionAttachmentsParameters, transaction)
                    For Each attachmentRow As DataRow In dtAttachments.Rows
                        Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
                        Dim dataName As String = attachmentRow("Data Name").ToString()
                        Dim dataType As String = attachmentRow("Data Type").ToString()

                        Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
                                                            "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

                        Dim attachmentParameters As SqlParameter() = {
                        New SqlParameter("@LinkID", refID),
                        New SqlParameter("@DataImage", imageData),
                        New SqlParameter("@DataName", dataName),
                        New SqlParameter("@DataType", dataType)
                    }
                        transactionLog.AppendLine("Executing INSERT INTO " & "Attachment")
                        For Each param As SqlParameter In attachmentParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                            Throw New Exception("Failed to insert into Attachment table.")
                        End If
                    Next



                    ' Commit the transaction if all commands succeed
                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    funAuditTrailPlus("Business Application", "sorted in script", transactionLog.ToString(), "")
                    ' Reload or refresh any necessary data
                    ' Handle Invoice selection


                Catch ex As Exception
                    ' Rollback the transaction if any error occurs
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

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub
    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name Like '%" & txtSearch.Text & "%'")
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


    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        dialogCitizen.BringToFront()
        dialogCitizen.ShowDialog()
        dialogCitizen.strForm = "Business"
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then



            varLink = dgList.Item("Link ID", dgList.CurrentRow.Index).Value
            varApplicantType = dgList.Item("Applicant Type", dgList.CurrentRow.Index).Value
            If varApplicantType = "New" Then
                RBNew.Checked = True
            ElseIf varApplicantType = "Renewal" Then
                RBRenewal.Checked = True
            End If
            varModeOfPayment = dgList.Item("Mode of Payment", dgList.CurrentRow.Index).Value
            If varModeOfPayment = "Annually" Then
                RBAnnually.Checked = True
            ElseIf varModeOfPayment = "Semi-Annually" Then
                RBSemiAnnually.Checked = True
            ElseIf varModeOfPayment = "Quarterly" Then
                RBQuarterly.Checked = True
            End If

            varApplicationDate = dgList.Item("Application Date", dgList.CurrentRow.Index).Value
            dtpApplicationDate.Value = varApplicationDate
            varDTI_SEC_CDA_Reg = dgList.Item("DTI/SEC/CDA Registration", dgList.CurrentRow.Index).Value
            txtRegistrationNumber.Text = varDTI_SEC_CDA_Reg
            varDTI_SEC_CDA_RegDate = dgList.Item("DTI/SEC/CDA Registration Date", dgList.CurrentRow.Index).Value
            dtpRegistrationDate.Value = varDTI_SEC_CDA_RegDate
            varBusinessType = dgList.Item("Business Type", dgList.CurrentRow.Index).Value
            If varBusinessType = "Single" Then
                RBTypeSingle.Checked = True
            ElseIf varBusinessType = "Partnership" Then
                RBTypePartnership.Checked = True
            ElseIf varBusinessType = "Corporation" Then
                RBTypeCorporation.Checked = True
            ElseIf varBusinessType = "Cooperative" Then
                RBTypeCooperative.Checked = True
            Else
                ' None of the RadioButtons are checked if it doesn't match any of the known values.
                RBTypeSingle.Checked = False
                RBTypePartnership.Checked = False
                RBTypeCorporation.Checked = False
                RBTypeCooperative.Checked = False
            End If

            varAmendmentFrom = dgList.Item("Amendment from", dgList.CurrentRow.Index).Value
            If varAmendmentFrom = "Single" Then
                RBFromSingle.Checked = True
            ElseIf varAmendmentFrom = "Partnership" Then
                RBFromPartnership.Checked = True
            ElseIf varAmendmentFrom = "Corporation" Then
                RBFromCorporation.Checked = True
            Else
                ' None of the RadioButtons are checked if it doesn't match any of the known values.
                RBFromSingle.Checked = False
                RBFromPartnership.Checked = False
                RBFromCorporation.Checked = False
            End If

            varAmendmentTo = dgList.Item("Amendment to", dgList.CurrentRow.Index).Value
            If varAmendmentTo = "Single" Then
                RBToSingle.Checked = True
            ElseIf varAmendmentTo = "Partnership" Then
                RBToPartnership.Checked = True
            ElseIf varAmendmentTo = "Corporation" Then
                RBToCorporation.Checked = True
            Else
                ' None of the RadioButtons are checked if it doesn't match any of the known values.
                RBToSingle.Checked = False
                RBToPartnership.Checked = False
                RBToCorporation.Checked = False
            End If

            varTaxIncentives = dgList.Item("Tax Incentives", dgList.CurrentRow.Index).Value
            SetIncentivesControls()
            varCustomerID = dgList.Item("Customer ID", dgList.CurrentRow.Index).Value
            LoadCommunityTaxCertificateData(varCustomerID)
            varBusinessName = dgList.Item("Business Name", dgList.CurrentRow.Index).Value
            txtBusinessName.Text = varBusinessName
            varTradeNameFranchise = dgList.Item("Trade Name/Franchise", dgList.CurrentRow.Index).Value
            txtTradeName.Text = varTradeNameFranchise
            varStreetAddress = dgList.Item("Street Address", dgList.CurrentRow.Index).Value
            txtBusinessAddress.Text = varStreetAddress
            'varBarangay = dgList.Item("Barangay", dgList.CurrentRow.Index).Value
            'cbxBusinessBarangay.Text = varBarangay
            'varMunicipality = dgList.Item("Municipality", dgList.CurrentRow.Index).Value
            'cbxBusinessMunicipality.Text = varMunicipality
            'varRegion = dgList.Item("Region", dgList.CurrentRow.Index).Value
            'cbxBusinessRegion.Text = varRegion




            varRegion = If(IsDBNull(dgList.Item("Region", dgList.CurrentRow.Index).Value), "", dgList.Item("Region", dgList.CurrentRow.Index).Value.ToString())
            cbxBusinessRegion.Text = varRegion
            varProvince = If(IsDBNull(dgList.Item("Province", dgList.CurrentRow.Index).Value), "", dgList.Item("Province", dgList.CurrentRow.Index).Value.ToString())
            cbxBusinessProvince.Text = varProvince
            varMunicipality = If(IsDBNull(dgList.Item("Municipality", dgList.CurrentRow.Index).Value), "", dgList.Item("Municipality", dgList.CurrentRow.Index).Value.ToString())
            cbxBusinessMunicipality.Text = varMunicipality
            varBarangay = If(IsDBNull(dgList.Item("Barangay", dgList.CurrentRow.Index).Value), "", dgList.Item("Barangay", dgList.CurrentRow.Index).Value.ToString())
            cbxBusinessBarangay.Text = varBarangay








            varZIPCode = dgList.Item("ZIP Code", dgList.CurrentRow.Index).Value
            txtBusinessZipCode.Text = varZIPCode
            varTelephoneNumber = dgList.Item("Telephone Number", dgList.CurrentRow.Index).Value
            txtBusinessTelephone.Text = varTelephoneNumber
            varMobileNumber = dgList.Item("Mobile Number", dgList.CurrentRow.Index).Value
            txtBusinessMobile.Text = varMobileNumber
            varEmailAddress = dgList.Item("Email Address", dgList.CurrentRow.Index).Value
            txtBusinessEmail.Text = varEmailAddress
            varBusinessArea = dgList.Item("Business Area", dgList.CurrentRow.Index).Value
            txtBusinessArea.Text = varBusinessArea
            varTotalEmployee = dgList.Item("Total Employee", dgList.CurrentRow.Index).Value
            txtTotalEmployees.Text = varTotalEmployee
            varLessorFullName = dgList.Item("Lessor Full Name", dgList.CurrentRow.Index).Value
            txtLessorFullName.Text = varLessorFullName
            varMonthlyRental = dgList.Item("Monthly Rental", dgList.CurrentRow.Index).Value
            txtMonthlyRental.Text = varMonthlyRental
            varLessorAddress = dgList.Item("Lessor Address", dgList.CurrentRow.Index).Value
            txtLessorAddress.Text = varLessorAddress
            varLessorNumber = dgList.Item("Lessor Number", dgList.CurrentRow.Index).Value
            txtLessorNumber.Text = varLessorAddress
            varLessorEmail = dgList.Item("Lessor Email", dgList.CurrentRow.Index).Value
            txtLessorEmail.Text = varLessorEmail
            varResidingLGU = dgList.Item("Residing LGU", dgList.CurrentRow.Index).Value
            txtResidingLgu.Text = varResidingLGU
            varContactPerson = dgList.Item("Contact Person", dgList.CurrentRow.Index).Value
            txtContactPerson.Text = varContactPerson
            varContactNumber = dgList.Item("Contact Number", dgList.CurrentRow.Index).Value
            txtContactNumber.Text = varContactPerson
            varContactEmail = dgList.Item("Contact Email", dgList.CurrentRow.Index).Value
            txtContactEmail.Text = varContactEmail

            subDatalistGridViewLoad()

            dgAttachmentListPopulate()

        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub
    Private Sub btnRemoveFile_Click(sender As Object, e As EventArgs) Handles btnRemoveFile.Click
        ' Check if any row is selected
        If dgvAttachment.SelectedRows.Count > 0 Then
            ' Remove the selected row from the DataTable
            For Each row As DataGridViewRow In dgvAttachment.SelectedRows
                dtAttachments.Rows.RemoveAt(row.Index)
            Next
        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        dgvAttachment.DataSource = dtAttachments
    End Sub
    Private Sub dgvAttachment_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgvAttachment.DataError
        ' Suppress data errors to avoid the default error dialog
        e.ThrowException = False

    End Sub
    Private Sub DisplayImage(fileData As Byte())
        Try
            ' Convert the byte array to an image
            Using ms As New MemoryStream(fileData)
                PictureBox1.Image = Image.FromStream(ms)
            End Using

            ' Display the image in the PictureBox
            PictureBox1.Visible = True
            AxAcroPDF1.Visible = False
        Catch ex As Exception
            MessageBox.Show("Error displaying image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub DisplayPDF(fileData As Byte(), fileName As String)
        Try
            ' Save the PDF to a temporary file
            Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), fileName)
            File.WriteAllBytes(tempFilePath, fileData)

            ' Load the PDF in the AxAcroPDF control
            AxAcroPDF1.LoadFile(tempFilePath)
            AxAcroPDF1.Visible = True
            PictureBox1.Visible = False
        Catch ex As Exception
            MessageBox.Show("Error displaying PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgvAttachment_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAttachment.CellClick
        ' Ensure the clicked cell is not a header cell
        If e.RowIndex >= 0 Then
            Try
                ' Get the selected row
                Dim row As DataGridViewRow = dgvAttachment.Rows(e.RowIndex)
                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
                Dim fileName As String = row.Cells("Data Name").Value.ToString()
                Dim fileType As String = row.Cells("Data Type").Value.ToString().ToLower()

                ' Handle the display based on file type
                Select Case fileType
                    Case "pdf"
                        ' Display PDF in AxAcroPDF
                        DisplayPDF(fileData, fileName)
                    Case "jpg", "jpeg", "png", "bmp", "gif"
                        ' Display image in PictureBox
                        DisplayImage(fileData)
                    Case Else
                        ' Display default message or image
                        DisplayDefault()
                End Select
            Catch ex As Exception
                MessageBox.Show("Error displaying attachment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
    Private Sub DisplayDefault()
        ' Hide both AxAcroPDF and PictureBox controls
        AxAcroPDF1.Visible = False
        PictureBox1.Visible = False

        ' Display a default message or image
        MessageBox.Show("This file type is not supported for preview.", "Unsupported File Type", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Private Sub btnDownloadFile_Click(sender As Object, e As EventArgs) Handles btnDownloadFile.Click
        ' Check if any row is selected
        If dgvAttachment.SelectedRows.Count = 1 Then
            Try
                ' Get the selected row
                Dim row As DataGridViewRow = dgvAttachment.SelectedRows(0)
                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
                Dim fileName As String = row.Cells("Data Name").Value.ToString()
                Dim fileType As String = row.Cells("Data Type").Value.ToString()

                ' Show the SaveFileDialog to specify where to save the file
                Using sfd As New SaveFileDialog()
                    sfd.FileName = fileName
                    sfd.Filter = $"{fileType.ToUpper()} Files|*.{fileType}|All Files|*.*"

                    ' Save the file if the user clicks OK
                    If sfd.ShowDialog() = DialogResult.OK Then
                        File.WriteAllBytes(sfd.FileName, fileData)
                        MessageBox.Show("File downloaded successfully.", "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error downloading file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Please select a row to download.", "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
    Private Sub btnAttachFile_Click(sender As Object, e As EventArgs) Handles btnAttachFile.Click
        Using ofd As New OpenFileDialog
            ' Set the file dialog properties
            ofd.Filter = "All Files (*.*)|*.*"
            ofd.Multiselect = False

            ' Show the dialog and check if the user selected a file
            If ofd.ShowDialog() = DialogResult.OK Then
                Try
                    ' Get the selected file
                    Dim filePath As String = ofd.FileName
                    Dim fileName As String = Path.GetFileName(filePath)
                    Dim fileType As String = Path.GetExtension(filePath).TrimStart(".")
                    Dim fileData As Byte() = File.ReadAllBytes(filePath)

                    ' Add the file data to the DataTable
                    dtAttachments.Rows.Add(fileData, fileName, fileType)

                    ' Refresh the DataGridView
                    dgvAttachment.DataSource = dtAttachments
                Catch ex As Exception
                    MessageBox.Show("Error attaching file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub


End Class