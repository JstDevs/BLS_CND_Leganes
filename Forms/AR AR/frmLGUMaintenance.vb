Imports System.Data.SqlClient
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
Imports System.Runtime.CompilerServices.RuntimeHelpers
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Documents

Public Class frmLGUMaintenance
    Dim strSQLupdate, strSQL, strImageToBase64, refID As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 9
    Dim strTable As String = "LGU"
    Dim varCode, varName, varTIN, varRDO, varStreetAddress, varBarangay, varMunicipality, varProvince, varRegion, varZIPCode, varPhoneNumber As String
    Dim varEmail, varWebsite As String
    Dim varImage As String
    Dim varVatable As Object
    Dim isChecked As Boolean
    Dim openfiledialog As New OpenFileDialog
    Dim imgDefault As Image = Image.FromFile(Application.StartupPath & "\Temp\27002.jpg")
    Dim phonePattern As String = "^\+63\d{10}$"
    Dim emailPattern As String = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
    Dim websitePattern As String = "^(https?://)?(www\.)?([a-zA-Z0-9-]+\.)+[a-zA-Z]{2,}$"
    Dim tinPattern As String = "^\d+(?:-\d+)*$"
    Dim numberPattern As String = "^\d+$"
    Dim imgBytes As Byte()
    Dim strFilePath, strFileType, varFileName As String


    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If varCode <> txtCode.Text Or varName <> txtMunicipalName.Text Or varRDO <> txtRDO.Text Or varStreetAddress <> txtAddress.Text _
            Or varBarangay <> cbxBarangay.Text Or varMunicipality <> cbxMunicipality.Text Or varRegion <> cbxRegion.Text _
            Or varZIPCode <> txtZip.Text Or varPhoneNumber <> txtMobileNumber.Text Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            Else
                Me.Dispose()
            End If
        Else
            Me.Dispose()
        End If
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        MessageBox.Show("Please Use a JPEG or JPG with white background", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)


        openfiledialog.Filter = "Image Files|*.jpeg;*.jpg;*"
        Dim tempImage As Image
        tempImage = PictureBox1.Image
        Try
            If openfiledialog.ShowDialog() = DialogResult.OK Then
                strFilePath = openfiledialog.FileName

                If strFilePath <> "" Then
                    strFileType = System.IO.Path.GetExtension(strFilePath)
                    varFileName = System.IO.Path.GetFileName(strFilePath)
                    PictureBox1.Image = Image.FromFile(strFilePath) ' Display the selected image in PictureBox

                    ' Convert image to byte array
                    Using ms As New MemoryStream()
                        PictureBox1.Image.Save(ms, PictureBox1.Image.RawFormat)
                        imgBytes = ms.ToArray()
                    End Using
                End If
            End If
        Catch ex As Exception
            PictureBox1.Image = tempImage
            MessageBox.Show(ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon





        SetPanelBackgroundImages()
        Top = 0
        Left = 0
        subFormLoad()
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

        If Panel2 IsNot Nothing Then
            Panel2.BackgroundImage = resourcesManager.activeBackground
            Panel2.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel6 IsNot Nothing Then
            Panel6.BackgroundImage = resourcesManager.activeBackground
            Panel6.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel8 IsNot Nothing Then
            Panel8.BackgroundImage = resourcesManager.activeBackground
            Panel8.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer

        strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)
        Return dt.Rows(0)("ID")

    End Function
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        ' SQL query to get active items from the database
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        ' Execute the query and get results
        dt = funExecuteQuery(strSQL)

        ' Preserve the current selected value, if any
        Dim currentValue As String = If(cbxParam.SelectedItem IsNot Nothing, cbxParam.SelectedItem.ToString(), String.Empty)

        ' Clear existing items
        cbxParam.Items.Clear()

        ' Populate the ComboBox with new items
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn).ToString())
            Next

            ' Restore the previously selected value, if it exists in the new list
            If Not String.IsNullOrEmpty(currentValue) AndAlso cbxParam.Items.Contains(currentValue) Then
                cbxParam.SelectedItem = currentValue
            Else
                ' Otherwise, select the first item by default
                cbxParam.SelectedIndex = 0
            End If
        End If
    End Sub



    'Private Sub subFormLoad()

    '    subDataGridViewLoad()
    '    'subArrangeGrid()
    '    'subDataGridViewCellClick()
    '    gbDescription.Enabled = False
    '    'gbList.Enabled = True
    '    subButtonEnable(True, False, False)
    '    'txtSearch.Focus()
    '    subComboBoxLoad("Name", "Barangay", cbxBarangay)
    '    subComboBoxLoad("Name", "Municipality", cbxMunicipality)
    '    subComboBoxLoad("Name", "Region", cbxRegion)
    '    subComboBoxLoad("Name", "Province", cbxProvince)

    'End Sub


    Private Sub subFormLoad()
        'subComboBoxLoad("Name", "Barangay", cbxBarangay)
        'subComboBoxLoad("Name", "Municipality", cbxMunicipality)
        subComboBoxLoadRegion("Name", "Region", cbxRegion)
        'subComboBoxLoad("Name", "Province", cbxProvince)

        subDataGridViewLoad()

        gbDescription.Enabled = False
        subButtonEnable(True, False, False)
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



    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.Logo, a.Code, a.Name, a.TIN, a.RDO, a.[Phone Number], a.[Email Address], a.Website, a.[Street Address], " &
                       "a.[Barangay ID], b.Name AS 'Barangay', a.[Municipality ID], c.Name AS 'Municipality', a.[Province ID], x.Name AS 'Province', a.[Region ID], d.Name AS 'Region', a.[ZIP Code] " &
                       "FROM " & strTable & " AS a " &
                       "LEFT JOIN Barangay AS b ON a.[Barangay ID] = b.ID " &
                       "LEFT JOIN Municipality AS c ON a.[Municipality ID] = c.Code " &
                       "LEFT JOIN Province AS x ON a.[Province ID] = x.Code " &
                       "LEFT JOIN Region AS d ON a.[Region ID] = d.Code " &
                       "WHERE a.Active = 1 AND a.ID = 1"

        dt = funExecuteQueryImage(strSQL)

        If dt.Rows.Count > 0 Then
            If Not IsDBNull(dt.Rows(0)("Logo")) Then
                Dim imgData As Byte() = DirectCast(dt.Rows(0)("Logo"), Byte())
                Using ms As New MemoryStream(imgData)
                    PictureBox1.Image = Image.FromStream(ms)
                    imgBytes = ms.ToArray()
                End Using
            Else
                PictureBox1.Image = imgDefault
            End If





            varCode = ConvertToString(dt, "Code", 0)
            txtCode.Text = varCode

            varName = ConvertToString(dt, "Name", 0)
            txtMunicipalName.Text = varName
            lblName.Text = varName

            varTIN = ConvertToString(dt, "TIN", 0)
            txtTin.Text = varTIN
            lblTin.Text = varTIN

            varRDO = ConvertToString(dt, "RDO", 0)
            txtRDO.Text = varRDO

            varStreetAddress = ConvertToString(dt, "Street Address", 0)
            txtAddress.Text = varStreetAddress

            varZIPCode = ConvertToString(dt, "ZIP Code", 0)
            txtZip.Text = varZIPCode

            varPhoneNumber = ConvertToString(dt, "Phone Number", 0)
            txtMobileNumber.Text = varPhoneNumber

            varEmail = ConvertToString(dt, "Email Address", 0)
            txtEmail.Text = varEmail

            varWebsite = ConvertToString(dt, "Website", 0)
            txtWebsite.Text = varWebsite

            LoadLocationData(dt)

            'varRegion = ConvertToString(dt, "Region", 0)
            'cbxRegion.Text = varRegion


            'varProvince = ConvertToString(dt, "Province", 0)
            'cbxProvince.Text = varProvince

            'varMunicipality = ConvertToString(dt, "Municipality", 0)
            'cbxMunicipality.Text = varMunicipality

            'varBarangay = ConvertToString(dt, "Barangay", 0)
            'cbxBarangay.Text = varBarangay

        Else
            MessageBox.Show("No data found for the specified ID.")

            PictureBox1.Image = imgDefault
            txtCode.Text = String.Empty
            txtMunicipalName.Text = String.Empty
            txtTin.Text = String.Empty
            txtRDO.Text = String.Empty
            txtAddress.Text = String.Empty
            cbxBarangay.Text = String.Empty
            cbxMunicipality.Text = String.Empty
            cbxProvince.Text = String.Empty
            cbxRegion.Text = String.Empty
            txtZip.Text = String.Empty
            txtMobileNumber.Text = String.Empty
            txtEmail.Text = String.Empty
            txtWebsite.Text = String.Empty

        End If
        '    strSQL = "SELECT a.ID, a.Picture, a.[Reference ID], a.[ID Number], a.[First Name], a.[Middle Name], a.[Last Name], a.[Nationality ID], b.Name AS 'Nationality', a.Birthday, " &
        '     "a.Gender, a.[Mobile Number], a.[Email Address], a.[Emergency Person], a.[Emergency Number], a.TIN, a.SSS, a.Pagibig, a.Philhealth, a.[Street Address], " &
        '     "a.[Barangay ID], c.Name AS 'Barangay', a.[Municipality ID], d.Name AS 'Municipality', a.[Region ID], e.Name AS 'Region', a.[ZIP Code], a.DateHired, a.[Employment Status ID], " &
        '     "f.Name AS 'Employment Status', a.[Employment Status Date], a.[Position ID], g.Name AS 'Position', a.[Department ID], h.Name AS 'Department' " &
        '     "FROM " & strTable & " AS a " &
        '     "INNER JOIN Nationality AS b ON a.[Nationality ID] = b.ID " &
        '     "LEFT JOIN Barangay AS c ON a.[Barangay ID] = c.ID " &
        '     "LEFT JOIN Municipality AS d ON a.[Municipality ID] = d.ID " &
        '     "LEFT JOIN Region AS e ON a.[Region ID] = e.ID " &
        '     "INNER JOIN [Employment Status] AS f ON a.[Employment Status ID] = f.ID " &
        '     "INNER JOIN Position AS g ON a.[Position ID] = g.ID " &
        '     "INNER JOIN Department AS h ON a.[Department ID] = h.ID " &
        '     "WHERE a.Active = 1 " &
        '     "ORDER BY a.[Reference ID]"
        '    dt = funExecuteQuery(strSQL)

        '    boolDataGridViewCellClick = False
        '    dgList.DataSource = dt
        '    boolDataGridViewCellClick = True


        '    If dt.Rows.Count > 0 Then
        '        subButtonEnable(True, True, True, False, False)
        '    Else
        '        subButtonEnable(True, False, False, False, False)
        '    End If

        '    If Not dgList.CurrentCell Is Nothing And lngDataGridIndex < dt.Rows.Count Then
        '        dgList.CurrentCell = dgList.Rows(lngDataGridIndex).Cells("First Name")
        '    End If
    End Sub

    Private Async Sub LoadLocationData(dt As DataTable)
        If dt.Rows.Count > 0 Then
            ' Load Region First
            varRegion = ConvertToString(dt, "Region", 0)
            cbxRegion.Text = varRegion
            Await Task.Delay(500) ' Wait for 1 second

            ' Load Province Next
            varProvince = ConvertToString(dt, "Province", 0)
            cbxProvince.Text = varProvince
            Await Task.Delay(500) ' Wait for 1 second

            ' Load Municipality Next
            varMunicipality = ConvertToString(dt, "Municipality", 0)
            cbxMunicipality.Text = varMunicipality
            Await Task.Delay(500) ' Wait for 1 second

            ' Load Barangay Last
            varBarangay = ConvertToString(dt, "Barangay", 0)
            cbxBarangay.Text = varBarangay
        Else
            MessageBox.Show("No data found.")
        End If
    End Sub


    Private Function ConvertToString(dt As DataTable, columnName As String, rowIndex As Integer) As String
        If dt.Rows.Count > rowIndex AndAlso dt.Columns.Contains(columnName) Then
            Return If(IsDBNull(dt.Rows(rowIndex)(columnName)), "", dt.Rows(rowIndex)(columnName).ToString())
        End If
        Return ""
    End Function

    Private Sub subButtonEnable(ByVal edit As Boolean, ByVal save As Boolean, ByVal cancel As Boolean)

        btnEdit.Enabled = edit
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub

    'Private Sub subArrangeGrid()
    '    With dgList
    '        dgList.RowTemplate.Height = 20


    '        .Columns("ID").Visible = False
    '        .Columns("Picture").Visible = False
    '        '.Columns("Reference ID").Width = 120

    '        '.Columns("ID Number").Width = 120
    '        '.Columns("First Name").Width = 140
    '        '.Columns("Middle Name").Width = 140
    '        '.Columns("Last Name").Width = 140

    '        .Columns("Nationality ID").Visible = False
    '        .Columns("Nationality").Visible = False

    '        .Columns("Birthday").Visible = False
    '        .Columns("Gender").Visible = False
    '        .Columns("Mobile Number").Visible = False
    '        .Columns("Email Address").Visible = False
    '        .Columns("Emergency Person").Visible = False
    '        .Columns("Emergency Number").Visible = False
    '        .Columns("TIN").Visible = False
    '        .Columns("SSS").Visible = False
    '        .Columns("Pagibig").Visible = False
    '        .Columns("Philhealth").Visible = False
    '        .Columns("Street Address").Visible = False

    '        .Columns("Barangay ID").Visible = False
    '        .Columns("Barangay").Visible = False

    '        .Columns("Municipality ID").Visible = False
    '        .Columns("Municipality").Visible = False

    '        .Columns("Region ID").Visible = False
    '        .Columns("Region").Visible = False

    '        .Columns("ZIP Code").Visible = False
    '        .Columns("DateHired").Visible = False
    '        .Columns("Employment Status ID").Visible = False
    '        .Columns("Employment Status").Visible = False
    '        .Columns("Employment Status Date").Visible = False

    '        .Columns("Position ID").Visible = False
    '        .Columns("Position").Visible = False

    '        .Columns("Department ID").Visible = False
    '        .Columns("Department").Visible = False


    '    End With
    'End Sub

    'Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
    '    If funAccess(lngAccessID, "[Add]") Then
    '        lngDataGridIndex = 0

    '        subButtonEnable(False, False, False, True, True)
    '        gbDescription.Enabled = True
    '        'gbList.Enabled = False

    '        txtCode.Focus()
    '    Else
    '        MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '    End If
    'End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            lngDataGridIndex = 1
            subButtonEnable(False, True, True)
            gbDescription.Enabled = True
            txtCode.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        If txtMunicipalName.Text = "" _
           Or txtCode.Text = "" _
           Or txtTin.Text = "" _
           Or txtRDO.Text = "" _
           Or txtAddress.Text = "" _
           Or cbxBarangay.Text = "" _
           Or cbxMunicipality.Text = "" _
           Or cbxProvince.Text = "" _
           Or cbxRegion.Text = "" _
           Or txtZip.Text = "" _
           Or txtMobileNumber.Text = "" _
           Or txtEmail.Text = "" _
           Or txtWebsite.Text = "" _
            Then
            MessageBox.Show("please fill-up all fields.", "system message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If Not ValidateEmail(txtMobileNumber.Text, txtMobileNumber, phonePattern, "Phone number") Then Exit Sub
        If Not ValidateEmail(txtEmail.Text, txtEmail, emailPattern, "Email address") Then Exit Sub
        If Not ValidateEmail(txtWebsite.Text, txtWebsite, websitePattern, "Website") Then Exit Sub
        If Not ValidateEmail(txtTin.Text, txtTin, tinPattern, "TIN") Then Exit Sub
        If Not ValidateEmail(txtZip.Text, txtZip, numberPattern, "ZIP Code") Then Exit Sub
        'If Not ValidateEmail(txtEmergencyNumber.Text, txtEmergencyNumber, phonePattern, "phone number") Then Exit Sub
        'If Not ValidateEmail(txtPagibig.Text, txtPagibig, tinPattern, "pagibig") Then Exit Sub
        'If Not ValidateEmail(txtSSS.Text, txtSSS, tinPattern, "sss") Then Exit Sub
        'If Not ValidateEmail(txtPhilhealth.Text, txtPhilhealth, tinPattern, "philhealth") Then Exit Sub
        'If Not ValidateUniqueFields() Then Exit Sub
        Try

            '    If boolAdd Then
            '        dt = funExecuteQueryImage("SELECT ID FROM " & strTable & " WHERE (TIN = @TIN) OR ([Mobile Number] = @MobileNumber) OR ([Email Address] = @Email) OR ([ID Number] = @IDNumber) OR (Pagibig = @Pagibig) OR (SSS = @SSS) OR (Philhealth = @Philhealth) AND (Active = 1)",
            '                 New SqlParameter("@TIN", txtTin.Text),
            '                 New SqlParameter("@MobileNumber", txtMobileNumber.Text),
            '                 New SqlParameter("@Email", funReplace(txtEmail.Text)),
            '                 New SqlParameter("@IDNumber", txtIDNumber.Text),
            '                 New SqlParameter("@Pagibig", txtPagibig.Text),
            '                 New SqlParameter("@SSS", txtSSS.Text),
            '                 New SqlParameter("@Philhealth", txtPhilhealth.Text))

            '        If dt.Rows.Count > 0 Then
            '            txtCode.Focus()
            '            MessageBox.Show("Some Info Already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            '            Exit Sub
            '        Else
            '            refID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")
            '            strSQLupdate = "INSERT INTO " & strTable & " ([Picture], [Reference ID], [ID Number], [First Name], [Middle Name], [Last Name], [Nationality ID], Birthday, " &
            '         "[Gender], [Mobile Number], [Email Address], [Emergency Person], [Emergency Number], [TIN], [SSS], " &
            '         "[Pagibig], [Philhealth], [Street Address], [Barangay ID], [Municipality ID], [Region ID], [ZIP Code], DateHired, " &
            '         "[Employment Status ID],[Employment Status Date], [Position ID], [Department ID], [Active], [Created By], [Created Date]) " &
            '         "VALUES (@Image, @ReferenceID, @IDNumber, @FirstName, @MiddleName, @LastName, @NationalityID, @Birthday, @Gender, @MobileNumber, @Email, @EmergencyPerson, @EmergencyNumber, @TIN, @SSS, @Pagibig, @Philhealth, @StreetAddress, @BarangayID, @MunicipalityID, @RegionID, @ZIPCode, @DateHired, @EmploymentStatusID, @EmploymentStatusDate, @PositionID, @DepartmentID, 1, @CreatedBy, GETDATE())"

            '            parameters = {
            '    New SqlParameter("@Image", If(imgBytes, DBNull.Value)), ' Use DBNull.Value if imgBytes is Nothing
            '    New SqlParameter("@ReferenceID", refID),
            '    New SqlParameter("@IDNumber", txtIDNumber.Text),
            '    New SqlParameter("@FirstName", funReplace(txtCode.Text)),
            '    New SqlParameter("@MiddleName", funReplace(txtMunicipalName.Text)),
            '    New SqlParameter("@LastName", funReplace(txtRDO.Text)),
            '    New SqlParameter("@NationalityID", funGetID("Name", "Nationality", cbxNationality)),
            '    New SqlParameter("@Birthday", dtpBirthdate.Value),
            '    New SqlParameter("@Gender", cbxGender.Text),
            '    New SqlParameter("@MobileNumber", txtMobileNumber.Text),
            '    New SqlParameter("@Email", funReplace(txtEmail.Text)),
            '    New SqlParameter("@EmergencyPerson", funReplace(txtEmergencyContact.Text)),
            '    New SqlParameter("@EmergencyNumber", txtEmergencyNumber.Text),
            '    New SqlParameter("@TIN", txtTin.Text),
            '    New SqlParameter("@SSS", txtSSS.Text),
            '    New SqlParameter("@Pagibig", txtPagibig.Text),
            '    New SqlParameter("@Philhealth", txtPhilhealth.Text),
            '    New SqlParameter("@StreetAddress", funReplace(txtAddress.Text)),
            '    New SqlParameter("@BarangayID", funGetID("Name", "Barangay", cbxBarangay)),
            '    New SqlParameter("@MunicipalityID", funGetID("Name", "Municipality", cbxMunicipality)),
            '    New SqlParameter("@RegionID", funGetID("Name", "Region", cbxRegion)),
            '    New SqlParameter("@ZIPCode", txtZip.Text),
            '    New SqlParameter("@DateHired", dtpDateHired.Value),
            '    New SqlParameter("@EmploymentStatusID", funGetID("Name", "[Employment Status]", cbxEmploymentStatus)),
            '    New SqlParameter("@EmploymentStatusDate", dtpEmploymentDate.Value),
            '    New SqlParameter("@PositionID", funGetID("Name", "Position", cbxPosition)),
            '    New SqlParameter("@DepartmentID", funGetID("Name", "Department", cbxDepartment)),
            '    New SqlParameter("@CreatedBy", strUser)
            '}




            '        End If

            'dt = funExecuteQueryImage("SELECT ID FROM " & strTable & " WHERE (TIN = @TIN) AND ([Mobile Number] = @MobileNumber) AND ([Email Address] = @Email) AND ([ID Number] = @IDNumber) AND (Pagibig = @Pagibig) AND (SSS = @SSS) AND (Philhealth = @Philhealth) AND (ID <> @ID) AND (Active = 1)",
            '             New SqlParameter("@TIN", txtTin.Text),
            '             New SqlParameter("@MobileNumber", txtMobileNumber.Text),
            '             New SqlParameter("@Email", funReplace(txtEmail.Text)),
            '             New SqlParameter("@IDNumber", txtIDNumber.Text),
            '             New SqlParameter("@Pagibig", txtPagibig.Text),
            '             New SqlParameter("@SSS", txtSSS.Text),
            '             New SqlParameter("@Philhealth", txtPhilhealth.Text),
            '             New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value))

            '    If dt.Rows.Count > 0 Then
            '        txtCode.Focus()
            '        MessageBox.Show("Info already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            '        Exit Sub


            Dim selectedRegionCode As String = CType(cbxRegion.SelectedItem, ComboBoxItem).Value
            Dim selectedProvinceCode As String = CType(cbxProvince.SelectedItem, ComboBoxItem).Value
            Dim selectedMunicipalityCode As String = CType(cbxMunicipality.SelectedItem, ComboBoxItem).Value
            Dim selectedBarangayID As String = CType(cbxBarangay.SelectedItem, ComboBoxItem).Value

            strSQLupdate = "UPDATE " & strTable & " SET [Logo] = @Image, [Code] = @Code, [Name] = @Name, " &
                   "[TIN] = @TIN, [RDO] = @RDO, [Phone Number] = @PhoneNumber, [Email Address] = @EmailAddress, " &
                   "Website = @Website, [Street Address] = @SreetAddress, " &
                   "[Barangay ID] = @BarangayID, [Municipality ID] = @MunicipalityID, [Region ID] = @RegionID, [ZIP Code] = @ZIPCode, " &
                   "[Modify By] = @ModifyBy, [Modify Date] = GETDATE(), [Province ID] = @Province "


            Dim parameters As SqlParameter() = {
        New SqlParameter("@Image", If(imgBytes, DBNull.Value)),
        New SqlParameter("@Code", funReplace(txtCode.Text)),
        New SqlParameter("@Name", funReplace(txtMunicipalName.Text)),
        New SqlParameter("@TIN", txtTin.Text),
        New SqlParameter("@RDO", txtRDO.Text),
        New SqlParameter("@PhoneNumber", txtMobileNumber.Text),
        New SqlParameter("@EmailAddress", funReplace(txtEmail.Text)),
        New SqlParameter("@Website", funReplace(txtWebsite.Text)),
        New SqlParameter("@SreetAddress", funReplace(txtAddress.Text)),
        New SqlParameter("@BarangayID", selectedBarangayID),
        New SqlParameter("@MunicipalityID", selectedMunicipalityCode),
         New SqlParameter("@Province", selectedProvinceCode),
        New SqlParameter("@RegionID", selectedRegionCode),
        New SqlParameter("@ZIPCode", txtZip.Text),
        New SqlParameter("@ModifyBy", strUser)
    }
            transactionLog.AppendLine("UPDATE " & strTable & strSQLupdate)
            For Each param As SqlParameter In parameters
                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
            Next
            Dim boolExecuteNoneQuery As Boolean = funExecuteNoneQueryImage(strSQLupdate, parameters)


            If boolExecuteNoneQuery Then

                subFormLoad()
                funAuditTrailPlus("Disbursement Voucher", "sorted in script", transactionLog.ToString(), "")



                MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else

                MessageBox.Show("Failed to save data.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception

            MessageBox.Show(ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    'Private Sub btnSearch_Click(sender As Object, e As EventArgs)
    '    searchclass()
    'End Sub

    'Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
    '    If boolDataGridViewCellClick Then
    '        subDataGridViewCellClick()
    '    End If
    'End Sub

    Private Sub cbxPaymentTerms_SelectedIndexChanged(sender As Object, e As EventArgs)
        'txtdisplaynumberstobepaid.Text = cbxParam.SelectedIndex.ToString()
    End Sub

    'Private Sub subDataGridViewCellClick()
    '    If Not dgList.CurrentCell Is Nothing Then
    '        Dim currentRowIndex As Integer = dgList.CurrentRow.Index
    '        Dim selectedRow As DataGridViewRow = dgList.Rows(currentRowIndex)

    '        varFirstName = selectedRow.Cells("First Name").Value.ToString()
    '        txtCode.Text = varFirstName

    '        varMiddleName = selectedRow.Cells("Middle Name").Value.ToString()
    '        txtMunicipalName.Text = varMiddleName

    '        varLastName = selectedRow.Cells("Last Name").Value.ToString()
    '        txtRDO.Text = varLastName

    '        varGender = selectedRow.Cells("Gender").Value.ToString()
    '        cbxGender.Text = varGender

    '        varBirtdate = selectedRow.Cells("Birthday").Value.ToString()
    '        dtpBirthdate.Value = varBirtdate

    '        varStreetAddress = selectedRow.Cells("Street Address").Value.ToString()
    '        txtAddress.Text = varStreetAddress

    '        varBarangay = selectedRow.Cells("Barangay").Value.ToString()
    '        cbxBarangay.Text = varBarangay

    '        varMunicipality = selectedRow.Cells("Municipality").Value.ToString()
    '        cbxMunicipality.Text = varMunicipality

    '        varRegion = selectedRow.Cells("Region").Value.ToString()
    '        cbxRegion.Text = varRegion

    '        varNationality = selectedRow.Cells("Nationality").Value.ToString()
    '        cbxNationality.Text = varNationality

    '        varZipCode = selectedRow.Cells("ZIP Code").Value.ToString()
    '        txtZip.Text = varZipCode

    '        varMobileNumber = selectedRow.Cells("Mobile Number").Value.ToString()
    '        txtMobileNumber.Text = varMobileNumber

    '        varEmail = selectedRow.Cells("Email Address").Value.ToString()
    '        txtEmail.Text = varEmail

    '        varEmergencyContact = selectedRow.Cells("Emergency Person").Value.ToString()
    '        txtEmergencyContact.Text = varEmergencyContact

    '        varEmergencyNumber = selectedRow.Cells("Emergency Number").Value.ToString()
    '        txtEmergencyNumber.Text = varEmergencyNumber

    '        varIDNumber = selectedRow.Cells("ID Number").Value.ToString()
    '        txtIDNumber.Text = varIDNumber

    '        varTIN = selectedRow.Cells("TIN").Value.ToString()
    '        txtTin.Text = varTIN

    '        varPagibig = selectedRow.Cells("Pagibig").Value.ToString()
    '        txtPagibig.Text = varPagibig

    '        varSSS = selectedRow.Cells("SSS").Value.ToString()
    '        txtSSS.Text = varSSS

    '        varPhilhealth = selectedRow.Cells("Philhealth").Value.ToString()
    '        txtPhilhealth.Text = varPhilhealth

    '        varDateHired = selectedRow.Cells("DateHired").Value.ToString()
    '        dtpDateHired.Value = varDateHired

    '        varEmploymentStatus = selectedRow.Cells("Employment Status").Value.ToString()
    '        cbxEmploymentStatus.Text = varEmploymentStatus

    '        varEmploymentDate = selectedRow.Cells("Employment Status Date").Value.ToString()
    '        dtpEmploymentDate.Value = varEmploymentDate

    '        varPosition = selectedRow.Cells("Position").Value.ToString()
    '        cbxPosition.Text = varPosition

    '        varDepartment = selectedRow.Cells("Department").Value.ToString()
    '        cbxDepartment.Text = varDepartment

    '        dt = funExecuteQuery("SELECT Picture FROM Employee WHERE ID = " & dgList.Item("ID", dgList.CurrentRow.Index).Value)
    '        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '            If Not IsDBNull(dt.Rows(0)("Picture")) Then
    '                Dim imgData As Byte() = DirectCast(dt.Rows(0)("Picture"), Byte())
    '                Using ms As New MemoryStream(imgData)
    '                    PictureBox1.Image = Image.FromStream(ms)
    '                    imgBytes = ms.ToArray
    '                End Using
    '            Else
    '                PictureBox1.Image = imgDefault
    '            End If
    '        Else
    '            PictureBox1.Image = imgDefault
    '        End If
    '    End If
    'End Sub


    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            'subDataGridViewLoad(funReplace(txtSearch.Text))
        End If
    End Sub
    Private Function ValidateEmail(email As String, validatedEmail As TextBox, validator As String, aliasName As String)

        If Regex.IsMatch(email, validator) Then
            validatedEmail.BackColor = SystemColors.Window
            validatedEmail.ForeColor = SystemColors.WindowText
            Return True
        Else
            validatedEmail.BackColor = Color.LightCoral
            validatedEmail.ForeColor = Color.Black
            MessageBox.Show($"Invalid format for {aliasName}.", "Validation Result", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
    End Function

    Private Function funGetDate(dateString As String) As Object
        Dim inputDate As String = dateString
        Dim parsedDate As DateTime
        If DateTime.TryParseExact(inputDate, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
            Return parsedDate.ToString("yyyy-MM-dd")
        Else
            Return DBNull.Value
        End If
    End Function
    Private Function ValidateDate(dateString As String, validatedDate As MaskedTextBox, aliasName As String)

        If validatedDate.MaskFull Then
            Dim inputDate As String = dateString
            Dim parsedDate As DateTime


            If DateTime.TryParseExact(inputDate, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
                validatedDate.BackColor = Color.White
                Dim minDate As New DateTime(1950, 1, 1)
                Dim maxDate As DateTime = DateTime.Now

                If parsedDate >= minDate AndAlso parsedDate <= maxDate Then
                    validatedDate.BackColor = Color.White
                    Return True
                Else
                    validatedDate.BackColor = Color.LightCoral
                    MessageBox.Show($"Invalid date format for {aliasName}. Please enter a valid date.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False


                End If

            Else
                validatedDate.BackColor = Color.LightCoral
                MessageBox.Show($"Invalid date format for {aliasName}. Please enter a valid date in the format MM/DD/YYYY.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False


            End If
        Else
            validatedDate.BackColor = Color.LightCoral
            MessageBox.Show($"Invalid date format for {aliasName}. Please enter a valid date in the format MM/DD/YYYY.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

    End Function

End Class