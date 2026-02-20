Imports System.Data.SqlClient
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
Imports System.Runtime.CompilerServices.RuntimeHelpers
Imports System.Text
Imports System.Text.RegularExpressions

Public Class frmEmployee
    Dim strSQLupdate, strSQL, strImageToBase64, refID As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 25
    Dim strTable As String = "Employee"
    Dim varFirstName, varMiddleName, varLastName, varGender, varStreetAddress, varBarangay, varMunicipality, varRegion, varProvince, varNationality As String
    Dim varZipCode, varMobileNumber, varEmail, varEmergencyContact, varEmergencyNumber, varIDNumber, varTIN, varPagibig, varSSS, varPhilhealth As String
    Dim varEmploymentStatus, varPosition, varDepartment As String
    Dim varBirtdate, varDateHired, varEmploymentDate As Object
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
    Dim imgBytes2 As Byte()
    Dim strFilePath, strFileType, varFileName As String
    Dim strFilePath2, strFileType2, varFileName2 As String
    Public txtDisplayer, varHierarchy, varReportingToFirstName, varReportingToMiddleName, varReportingToLastName As String
    Public varEmployeeID As String = ""
    Dim varTempDeptID As String

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "Employee"
        dialogPayable.strType = "EmployeeRPT"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub

    Dim boolPosition As Boolean
    Dim varReporting As String



    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If varFirstName <> txtFirstname.Text Or varMiddleName <> txtMiddleName.Text Or varLastName <> txtLastName.Text Or varBarangay <> cbxBarangay.Text _
            Or varMunicipality <> cbxMunicipality.Text Or varRegion <> cbxRegion.Text Or varNationality <> cbxNationality.Text Or varZipCode <> txtZip.Text _
            Or varMobileNumber <> txtMobileNumber.Text Or varEmail <> txtEmail.Text Or varEmergencyContact <> txtEmergencyContact.Text Or varEmergencyNumber <> txtEmergencyNumber.Text Or varIDNumber <> txtIDNumber.Text _
            Or varTIN <> txtTin.Text Or varPagibig <> txtPagibig.Text Or varSSS <> txtSSS.Text Or varPhilhealth <> txtPhilhealth.Text _
            Or varDateHired <> dtpDateHired.Value Or varEmploymentStatus <> cbxEmploymentStatus.Text Or varEmploymentDate <> dtpEmploymentDate.Value _
            Or varPosition <> cbxPosition.Text Or varDepartment <> cbxDepartment.Text Or varBirtdate <> dtpBirthdate.Value Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            Else
                Me.Dispose()
            End If
        Else
            Me.Dispose()
        End If
    End Sub
    Public Sub LoadCommunityTaxCertificateEmployeeReport(customerID As Integer)
        strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, b.Name, a.[Street Address], c.Name as 'Barangay', d.Name As 'Municipality', e.Name As 'Region', a.[ZIP Code]  " &
                 "FROM Employee AS a " &
                 "Inner Join Department As b on a.[Department ID] = b.ID " &
                 "Left Join Barangay as c on a.[Barangay ID] = c.ID " &
                 "Left Join Municipality as d on a.[Municipality ID] = d.Code " &
                 "Left Join Region as e on a.[Region ID] = e.Code " &
                 "WHERE a.ID = @ID "
        Dim parameters() As SqlParameter = {
    New SqlParameter("@ID", customerID)
    }

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)
        Dim row As DataRow = dt.Rows(0)
        Dim fullName As String = row("First Name") & ", " & row("Middle Name") & ", " & row("Last Name")
        Dim tin As String = row("TIN").ToString()
        Dim birthdate As String = row("Name").ToString()
        txtReporting.Text = $"{fullName} - {tin}  -  {birthdate}"



    End Sub


    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        openfiledialog.Filter = "Image Files|*.jpeg;*.jpg;*.gif;*.png;*.bmp"
        Dim tempImage As Image
        tempImage = PictureBox1.Image
        Try
            If openfiledialog.ShowDialog() = DialogResult.OK Then
                strFilePath = openfiledialog.FileName

                If strFilePath <> "" Then
                    strFileType = System.IO.Path.GetExtension(strFilePath)
                    varFileName = System.IO.Path.GetFileName(strFilePath)
                    PictureBox1.Image = Image.FromFile(strFilePath)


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

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        openfiledialog.Filter = "Image Files|*.jpeg;*.jpg;*.gif;*.png;*.bmp"
        Dim tempImage As Image
        tempImage = PictureBox2.Image
        Try
            If openfiledialog.ShowDialog() = DialogResult.OK Then
                strFilePath2 = openfiledialog.FileName

                If strFilePath2 <> "" Then
                    strFileType2 = System.IO.Path.GetExtension(strFilePath2)
                    varFileName2 = System.IO.Path.GetFileName(strFilePath2)
                    PictureBox2.Image = Image.FromFile(strFilePath2)


                    Using ms As New MemoryStream()
                        PictureBox2.Image.Save(ms, PictureBox2.Image.RawFormat)
                        imgBytes2 = ms.ToArray()
                    End Using
                End If
            End If
        Catch ex As Exception
            PictureBox2.Image = tempImage
            MessageBox.Show(ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0

        SetPanelBackgroundImages()
        txtTin.Tag = "TIN"
        txtPagibig.Tag = "PagIbig"
        txtSSS.Tag = "SSS"
        txtPhilhealth.Tag = "Philhealth"
        txtSearch.Text = ""
        'subComboBoxLoad("Name", "Barangay", cbxBarangay)
        'subComboBoxLoad("Name", "Municipality", cbxMunicipality)
        subComboBoxLoadRegion("Name", "Region", cbxRegion)

        subComboBoxLoad("Name", "Position", cbxPosition)

        subComboBoxLoadforID("ID", "Name", "Department", cbxDepartment)

        'subComboBoxLoadforPosition("Name", "Hierarchy", "Position", cbxPosition, varHierarchy)
        subComboBoxLoad("Name", "Nationality", cbxNationality)

        subComboBoxLoad("Name", "[Employment Status]", cbxEmploymentStatus)
        subFormLoad()
        dgList.ForeColor = Color.Black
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

        If Panel2 IsNot Nothing Then
            Panel2.BackgroundImage = resourcesManager.activeBackground
            Panel2.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel5 IsNot Nothing Then
            Panel5.BackgroundImage = resourcesManager.activeBackground
            Panel5.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel7 IsNot Nothing Then
            Panel7.BackgroundImage = resourcesManager.activeBackground
            Panel7.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel9 IsNot Nothing Then
            Panel9.BackgroundImage = resourcesManager.activeBackground
            Panel9.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & funReplace(cbxParam.Text) & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        Else
            Return 0
        End If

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

    Private Sub subComboBoxLoadforTwoColumn(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
        Try
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & ", " & strDatabaseColumnTwo & " FROM " & strDatabaseTable & " WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            Dim columnMapping As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                    columnMapping(columnValue) = columnTwoValue
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
                txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())
            End If
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedValue As String = cbxParam.SelectedItem.ToString()
                                                          If columnMapping.ContainsKey(selectedValue) Then
                                                              txtDisplay.Text = columnMapping(selectedValue)
                                                          End If
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub subFormLoad()
        txtFirstname.Text = ""
        txtMiddleName.Text = ""
        txtLastName.Text = ""
        cbxGender.Text = ""
        dtpBirthdate.Value = DateTime.Now
        dtpDateHired.Value = DateTime.Now
        dtpEmploymentDate.Value = DateTime.Now

        txtAddress.Text = ""
        cbxBarangay.Text = ""
        cbxMunicipality.Text = ""
        cbxRegion.Text = ""
        cbxNationality.Text = ""
        txtZip.Text = ""
        txtMobileNumber.Text = ""
        txtEmail.Text = ""
        txtEmergencyContact.Text = ""
        txtEmergencyNumber.Text = ""

        txtIDNumber.Text = ""
        txtTin.Text = ""
        txtPagibig.Text = ""
        txtSSS.Text = ""
        txtPhilhealth.Text = ""

        cbxEmploymentStatus.Text = ""

        cbxPosition.Text = ""
        cbxDepartment.Text = ""

        subDataGridViewLoad()
        subArrangeGrid()
        'subDataGridViewCellClick()
        gbDescription.Enabled = False
        gbList.Enabled = True

        boolAdd = True
        txtSearch.Focus()

    End Sub
    'Private Sub subComboBoxLoadforPosition(ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As String)
    '    Try
    '        strSQL = "SELECT a.ID, a.[" & strDatabaseColumn & "], b.[" & strDatabaseColumnTwo & "] " &
    '        "FROM [" & strDatabaseTable & "] As a " &
    '        "INNER JOIN [Position Level] As b On a.[Position Level ID] = b.ID " &
    '        "WHERE (a.Active = 1)"
    '        dt = funExecuteQuery(strSQL)
    '        cbxParam.Items.Clear()

    '        Dim columnMapping As New Dictionary(Of String, String)

    '        If dt.Rows.Count > 0 Then
    '            For i As Integer = 0 To dt.Rows.Count - 1
    '                Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
    '                Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
    '                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
    '                columnMapping(columnValue) = columnTwoValue
    '            Next

    '            If cbxParam.Items.Count > 0 Then
    '                cbxParam.SelectedIndex = 0
    '            End If
    '            varHierarchy = columnMapping(cbxParam.SelectedItem.ToString())
    '            boolPosition = True
    '            subComboBoxLoadforReporting("ID", "ID Number", "First Name", "Middle Name", "Last Name", "Employee", cbxReportingTo, txtDisplay)


    '        End If
    '        AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
    '                                                      Dim selectedValue As String = cbxParam.SelectedItem.ToString()
    '                                                      If columnMapping.ContainsKey(selectedValue) Then
    '                                                          varHierarchy = columnMapping(selectedValue)
    '                                                          boolPosition = True
    '                                                          subComboBoxLoadforReporting("ID", "ID Number", "First Name", "Middle Name", "Last Name", "Employee", cbxReportingTo, txtDisplay)

    '                                                      End If
    '                                                  End Sub
    '    Catch ex As Exception
    '        MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub
    Private Sub subComboBoxLoadforID(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox)
        Try
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            Dim columnMapping As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseID).ToString()
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                    columnMapping(columnValue) = columnTwoValue
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
                txtDisplayer = columnMapping(cbxParam.SelectedItem.ToString())

            End If
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedValue As String = cbxParam.SelectedItem.ToString()
                                                          If columnMapping.ContainsKey(selectedValue) Then
                                                              txtDisplayer = columnMapping(selectedValue)

                                                          End If
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    'Private Sub subComboBoxLoadforReporting(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseColumnThree As String, ByVal strDatabaseColumnFour As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal conditionalString As String)
    '    Try
    '        ' Construct the SQL query
    '        strSQL = "SELECT a.[" & strDatabaseID & "], a.[" & strDatabaseColumn & "], a.[" & strDatabaseColumnTwo & "], a.[" & strDatabaseColumnThree & "], a.[" & strDatabaseColumnFour & "] FROM [" & strDatabaseTable & "] As a " &
    '             "INNER JOIN [Position] As b On a.[Position ID] = b.ID " &
    '             "WHERE (a.Active = 1) And a.[Department ID] = " & txtDisplayer & " )"
    '        dt = funExecuteQuery(strSQL)

    '        ' Clear existing items in the combo box
    '        cbxParam.Items.Clear()

    '        ' Initialize dictionaries to store column values
    '        Dim columnID As New Dictionary(Of String, String)
    '        Dim columnFirstName As New Dictionary(Of String, String)
    '        Dim columnMiddleName As New Dictionary(Of String, String)
    '        Dim columnLastName As New Dictionary(Of String, String)

    '        ' Check if there are rows in the data table
    '        If dt.Rows.Count > 0 Then
    '            For i As Integer = 0 To dt.Rows.Count - 1
    '                ' Retrieve column values from the current row
    '                Dim columnstrID As String = dt.Rows(i)(strDatabaseID).ToString()
    '                Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
    '                Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
    '                Dim columnThreeValue As String = dt.Rows(i)(strDatabaseColumnThree).ToString()
    '                Dim columnFourValue As String = dt.Rows(i)(strDatabaseColumnFour).ToString()

    '                ' Concatenate the values of columnTwoValue, columnThreeValue, and columnFourValue
    '                Dim concatenatedValue As String = columnTwoValue & " " & columnThreeValue & " " & columnFourValue

    '                ' Add the concatenated value to the combo box items
    '                cbxParam.Items.Add(concatenatedValue)

    '                ' Add the column values to the dictionaries with the concatenated value as the key
    '                columnID(concatenatedValue) = columnstrID
    '                columnFirstName(concatenatedValue) = columnTwoValue
    '                columnMiddleName(concatenatedValue) = columnThreeValue
    '                columnLastName(concatenatedValue) = columnFourValue
    '            Next

    '            ' Select the first item in the combo box if there are items
    '            If cbxParam.Items.Count > 0 Then
    '                cbxParam.SelectedIndex = 0
    '            End If

    '            ' Retrieve and display the selected item's details
    '            Dim selectedValue As String = cbxParam.SelectedItem.ToString()
    '            If columnID.ContainsKey(selectedValue) Then
    '                varEmployeeID = columnID(selectedValue)
    '                varReportingToFirstName = columnFirstName(selectedValue)
    '                varReportingToMiddleName = columnMiddleName(selectedValue)
    '                varReportingToLastName = columnLastName(selectedValue)
    '            End If
    '        Else
    '            ' Clear the display fields if there are no items
    '            varReportingToFirstName = ""
    '            varReportingToMiddleName = ""
    '            varReportingToLastName = ""
    '            cbxParam.Text = ""
    '        End If

    '        ' Add event handler for combo box selection change
    '        AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
    '                                                      Dim selectedValue As String = cbxParam.SelectedItem.ToString()
    '                                                      If columnID.ContainsKey(selectedValue) Then
    '                                                          varEmployeeID = columnID(selectedValue)
    '                                                      End If
    '                                                      If columnFirstName.ContainsKey(selectedValue) Then
    '                                                          varReportingToFirstName = columnFirstName(selectedValue)
    '                                                      Else

    '                                                          varReportingToFirstName = ""
    '                                                      End If
    '                                                      If columnMiddleName.ContainsKey(selectedValue) Then
    '                                                          varReportingToMiddleName = columnMiddleName(selectedValue)
    '                                                      Else
    '                                                          varReportingToMiddleName = ""
    '                                                      End If
    '                                                      If columnLastName.ContainsKey(selectedValue) Then
    '                                                          varReportingToLastName = columnLastName(selectedValue)
    '                                                      Else
    '                                                          varReportingToLastName = ""
    '                                                      End If
    '                                                  End Sub
    '    Catch ex As Exception
    '        ' Display error message if an exception occurs
    '        MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    Private Sub subClearFields()
        PictureBox1.Image = imgDefault
        txtSearch.Text = ""

        txtFirstname.Text = ""
        txtMiddleName.Text = ""
        txtLastName.Text = ""
        dtpBirthdate.Value = DateTime.Now
        dtpDateHired.Value = DateTime.Now
        dtpEmploymentDate.Value = DateTime.Now

        txtAddress.Text = ""
        cbxBarangay.Text = ""
        cbxMunicipality.Text = ""
        cbxRegion.Text = ""
        cbxNationality.Text = ""
        txtZip.Text = ""
        txtMobileNumber.Text = ""
        txtEmail.Text = ""
        txtEmergencyContact.Text = ""
        txtEmergencyNumber.Text = ""

        txtIDNumber.Text = ""
        txtTin.Text = ""
        txtPagibig.Text = ""
        txtSSS.Text = ""
        txtPhilhealth.Text = ""

        cbxEmploymentStatus.Text = ""

        cbxPosition.Text = ""
        cbxDepartment.Text = ""

        varReportingToFirstName = ""
        varReportingToMiddleName = ""
        varReportingToLastName = ""

        'searchclass()
    End Sub
    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, a.Picture, a.Signature, a.[Reference ID], a.[ID Number], a.[First Name], a.[Middle Name], a.[Last Name], a.[Nationality ID], b.Name AS 'Nationality', a.Birthday, " &
         "a.Gender, a.[Mobile Number], a.[Email Address], a.[Emergency Person], a.[Emergency Number], a.TIN, a.SSS, a.Pagibig, a.Philhealth, a.[Street Address], " &
         "a.[Barangay ID], c.Name AS 'Barangay', a.[Municipality ID], d.Name AS 'Municipality', a.[Province ID], i.Name as 'Province', a.[Region ID], e.Name AS 'Region', a.[ZIP Code], a.DateHired, a.[Employment Status ID], " &
         "f.Name AS 'Employment Status', a.[Employment Status Date], a.[Position ID], g.Name AS 'Position', a.[Department ID], h.Name AS 'Department', a.[Reporting To] " &
         "FROM " & strTable & " AS a " &
         "INNER JOIN Nationality AS b ON a.[Nationality ID] = b.ID " &
         "LEFT JOIN Barangay AS c ON a.[Barangay ID] = c.ID " &
         "LEFT JOIN Municipality AS d ON a.[Municipality ID] = d.Code " &
         "LEFT JOIN Province AS i ON a.[Province ID] = i.Code " &
         "LEFT JOIN Region AS e ON a.[Region ID] = e.Code " &
         "INNER JOIN [Employment Status] AS f ON a.[Employment Status ID] = f.ID " &
         "INNER JOIN Position AS g ON a.[Position ID] = g.ID " &
         "INNER JOIN Department AS h ON a.[Department ID] = h.ID " &
         "WHERE a.Active = 1 " &
         "ORDER BY a.[Reference ID]"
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
            dgList.CurrentCell = dgList.Rows(lngDataGridIndex).Cells("First Name")
        End If
    End Sub
    Private Sub dgvAttachment_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgList.DataError
        ' Suppress data errors to avoid the default error dialog
        e.ThrowException = False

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
            dgList.RowTemplate.Height = 20


            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White


            .Columns("ID").Visible = False
            .Columns("Picture").Visible = False
            .Columns("Signature").Visible = False
            .Columns("Reference ID").Visible = False
            .Columns("First Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Middle Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Last Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            '.Columns("Reference ID").Width = 120

            '.Columns("ID Number").Width = 120
            '.Columns("First Name").Width = 140
            '.Columns("Middle Name").Width = 140
            '.Columns("Last Name").Width = 140

            .Columns("Nationality ID").Visible = False
            .Columns("Nationality").Visible = False

            .Columns("Birthday").Visible = False
            .Columns("Gender").Visible = False
            .Columns("Mobile Number").Visible = False
            .Columns("Email Address").Visible = False
            .Columns("Emergency Person").Visible = False
            .Columns("Emergency Number").Visible = False
            .Columns("TIN").Visible = False
            .Columns("SSS").Visible = False
            .Columns("Pagibig").Visible = False
            .Columns("Philhealth").Visible = False
            .Columns("Street Address").Visible = False

            .Columns("Barangay ID").Visible = False
            .Columns("Barangay").Visible = False

            .Columns("Municipality ID").Visible = False
            .Columns("Municipality").Visible = False

            .Columns("Province ID").Visible = False
            .Columns("Province").Visible = False
            .Columns("Region ID").Visible = False
            .Columns("Region").Visible = False

            .Columns("ZIP Code").Visible = False
            .Columns("DateHired").Visible = False
            .Columns("Employment Status ID").Visible = False
            .Columns("Employment Status").Visible = False
            .Columns("Employment Status Date").Visible = False

            .Columns("Position ID").Visible = False
            .Columns("Position").Visible = False

            .Columns("Department ID").Visible = False
            .Columns("Department").Visible = False
            .Columns("Reporting To").Visible = False


        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            lngDataGridIndex = 0
            subClearFields()
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False

            txtFirstname.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
            txtFirstname.Focus()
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
    Private Function ValidateUniqueFields() As Boolean
        Dim uniqueValues As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        Dim fields As List(Of TextBox) = New List(Of TextBox) From {txtTin, txtPagibig, txtSSS, txtPhilhealth}

        For Each field In fields
            If Not String.IsNullOrEmpty(field.Text) Then
                If uniqueValues.Contains(field.Text) Then
                    MessageBox.Show($"{field.Tag} must be unique. Duplicate value found: {field.Text}", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    field.Focus()
                    Return False
                Else
                    uniqueValues.Add(field.Text)
                End If
            End If
        Next

        Return True

    End Function
    Private Function funGetID(strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            ' Split the concatenated value into separate parts
            Dim parts() As String = cbxParam.Text.Split(" "c)
            Dim firstName As String = If(parts.Length > 0, parts(0), String.Empty)
            Dim middleName As String = If(parts.Length > 1, parts(1), String.Empty)
            Dim lastName As String = If(parts.Length > 2, parts(2), String.Empty)

            ' Construct the SQL query to get the ID based on the split values
            strSQL = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([First Name] = N'" & firstName & "') AND ([Middle Name] = N'" & middleName & "') AND ([Last Name] = N'" & lastName & "')"
            dt = funExecuteQuery(strSQL)

            ' Return the ID if the query returns a result
            If dt.Rows.Count > 0 Then
                Return dt.Rows(0)("ID")
            Else
                ' Handle the case where no ID is found (optional)
                Return 0 ' or any other appropriate value or action
            End If
        End If

        ' Default return value (handle appropriately)
        Return 0 ' or any other appropriate value or action
    End Function


    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        If txtFirstname.Text = "" _
           Or txtMiddleName.Text = "" _
           Or txtLastName.Text = "" _
           Or cbxGender.Text = "" _
           Or txtAddress.Text = "" _
           Or cbxBarangay.Text = "" _
           Or cbxMunicipality.Text = "" _
           Or cbxProvince.Text = "" _
           Or cbxRegion.Text = "" _
           Or cbxNationality.Text = "" _
           Or txtZip.Text = "" _
           Or txtMobileNumber.Text = "" _
           Or txtEmail.Text = "" _
           Or txtEmergencyContact.Text = "" _
           Or txtEmergencyNumber.Text = "" _
           Or cbxEmploymentStatus.Text = "" _
           Or cbxDepartment.Text = "" Then
            MessageBox.Show("please fill-up all fields.", "system message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If Not ValidateEmail(txtMobileNumber.Text, txtMobileNumber, phonePattern, "phone number") Then Exit Sub
        If Not ValidateEmail(txtEmail.Text, txtEmail, emailPattern, "email address") Then Exit Sub
        If Not ValidateEmail(txtTin.Text, txtTin, tinPattern, "tin") Then Exit Sub
        If Not ValidateEmail(txtEmergencyNumber.Text, txtEmergencyNumber, phonePattern, "phone number") Then Exit Sub
        If Not ValidateEmail(txtPagibig.Text, txtPagibig, tinPattern, "pagibig") Then Exit Sub
        If Not ValidateEmail(txtSSS.Text, txtSSS, tinPattern, "sss") Then Exit Sub
        If Not ValidateEmail(txtPhilhealth.Text, txtPhilhealth, tinPattern, "philhealth") Then Exit Sub
        If Not ValidateUniqueFields() Then Exit Sub
        If Not ValidateReportingTo() Then Exit Sub


        Dim selectedRegionCode As String = CType(cbxRegion.SelectedItem, ComboBoxItem).Value
        Dim selectedProvinceCode As String = CType(cbxProvince.SelectedItem, ComboBoxItem).Value
        Dim selectedMunicipalityCode As String = CType(cbxMunicipality.SelectedItem, ComboBoxItem).Value
        Dim selectedBarangayID As String = CType(cbxBarangay.SelectedItem, ComboBoxItem).Value


        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim parameters() As SqlParameter
                If boolAdd Then

                    If varEmployeeID = "" Then
                        MessageBox.Show("please select Department Head.", "system message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If


                    dt = funExecuteQueryImage("SELECT ID FROM " & strTable & " WHERE (TIN = @TIN) OR ([Mobile Number] = @MobileNumber) OR ([Email Address] = @Email) OR ([ID Number] = @IDNumber) OR (Pagibig = @Pagibig) OR (SSS = @SSS) OR (Philhealth = @Philhealth) AND (Active = 1)",
                             New SqlParameter("@TIN", txtTin.Text),
                             New SqlParameter("@MobileNumber", txtMobileNumber.Text),
                             New SqlParameter("@Email", funReplace(txtEmail.Text)),
                             New SqlParameter("@IDNumber", txtIDNumber.Text),
                             New SqlParameter("@Pagibig", txtPagibig.Text),
                             New SqlParameter("@SSS", txtSSS.Text),
                             New SqlParameter("@Philhealth", txtPhilhealth.Text))

                    If dt.Rows.Count > 0 Then
                        txtFirstname.Focus()
                        MessageBox.Show("Some Info Already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else


                        refID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")
                        strSQLupdate = "INSERT INTO " & strTable & " ([Picture], [Signature], [Reference ID], [ID Number], [First Name], [Middle Name], [Last Name], [Nationality ID], Birthday, " &
                     "[Gender], [Mobile Number], [Email Address], [Emergency Person], [Emergency Number], [TIN], [SSS], " &
                     "[Pagibig], [Philhealth], [Street Address], [Barangay ID], [Municipality ID], [Province ID], [Region ID], [ZIP Code], DateHired, " &
                     "[Employment Status ID],[Employment Status Date], [Position ID], [Department ID], [Active], [Created By], [Created Date], [Reporting To]) " &
                     "VALUES (@Image, @Signature, @ReferenceID, @IDNumber, @FirstName, @MiddleName, @LastName, @NationalityID, @Birthday, " &
                     "@Gender, @MobileNumber, @Email, @EmergencyPerson, @EmergencyNumber, @TIN, @SSS, " &
                     "@Pagibig, @Philhealth, @StreetAddress, @BarangayID, @MunicipalityID, @ProvinceID, @RegionID, @ZIPCode, " &
                     "@DateHired, @EmploymentStatusID, @EmploymentStatusDate, @PositionID, @DepartmentID, 1, @CreatedBy, GETDATE(), @ReportingTo)"

                        parameters = {
                New SqlParameter("@Image", If(imgBytes, DBNull.Value)),
                New SqlParameter("@Signature", If(imgBytes2, DBNull.Value)),
                New SqlParameter("@ReferenceID", refID),
                New SqlParameter("@IDNumber", txtIDNumber.Text),
                New SqlParameter("@FirstName", funReplace(txtFirstname.Text)),
                New SqlParameter("@MiddleName", funReplace(txtMiddleName.Text)),
                New SqlParameter("@LastName", funReplace(txtLastName.Text)),
                New SqlParameter("@NationalityID", funGetID("Name", "Nationality", cbxNationality)),
                New SqlParameter("@Birthday", dtpBirthdate.Value),
                New SqlParameter("@Gender", cbxGender.Text),
                New SqlParameter("@MobileNumber", txtMobileNumber.Text),
                New SqlParameter("@Email", funReplace(txtEmail.Text)),
                New SqlParameter("@EmergencyPerson", funReplace(txtEmergencyContact.Text)),
                New SqlParameter("@EmergencyNumber", txtEmergencyNumber.Text),
    New SqlParameter("@TIN", If(String.IsNullOrWhiteSpace(txtTin.Text), "", txtTin.Text)),
    New SqlParameter("@SSS", If(String.IsNullOrWhiteSpace(txtSSS.Text), "", txtSSS.Text)),
    New SqlParameter("@Pagibig", If(String.IsNullOrWhiteSpace(txtPagibig.Text), "", txtPagibig.Text)),
    New SqlParameter("@Philhealth", If(String.IsNullOrWhiteSpace(txtPhilhealth.Text), "", txtPhilhealth.Text)),
                New SqlParameter("@StreetAddress", funReplace(txtAddress.Text)),
                New SqlParameter("@BarangayID", selectedBarangayID),
                New SqlParameter("@MunicipalityID", selectedMunicipalityCode),
                New SqlParameter("@ProvinceID", selectedProvinceCode),
                New SqlParameter("@RegionID", selectedRegionCode),
                New SqlParameter("@ZIPCode", txtZip.Text),
                New SqlParameter("@DateHired", dtpDateHired.Value),
                New SqlParameter("@EmploymentStatusID", funGetID("Name", "[Employment Status]", cbxEmploymentStatus)),
                New SqlParameter("@EmploymentStatusDate", dtpEmploymentDate.Value),
                New SqlParameter("@PositionID", funGetID("Name", "Position", cbxPosition)),
                New SqlParameter("@DepartmentID", funGetID("Name", "Department", cbxDepartment)),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@ReportingTo", varEmployeeID)
            }

                        transactionLog.AppendLine("Insert Into " & "Employee")
                        For Each param As SqlParameter In parameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next


                    End If
                Else

                    dt = funExecuteQueryImage("SELECT ID FROM " & strTable & " WHERE (TIN = @TIN) AND ([Mobile Number] = @MobileNumber) AND ([Email Address] = @Email) AND ([ID Number] = @IDNumber) AND (Pagibig = @Pagibig) AND (SSS = @SSS) AND (Philhealth = @Philhealth) AND (ID <> @ID) AND (Active = 1)",
                             New SqlParameter("@TIN", txtTin.Text),
                             New SqlParameter("@MobileNumber", txtMobileNumber.Text),
                             New SqlParameter("@Email", funReplace(txtEmail.Text)),
                             New SqlParameter("@IDNumber", txtIDNumber.Text),
                             New SqlParameter("@Pagibig", txtPagibig.Text),
                             New SqlParameter("@SSS", txtSSS.Text),
                             New SqlParameter("@Philhealth", txtPhilhealth.Text),
                             New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value))

                    If dt.Rows.Count > 0 Then
                        txtFirstname.Focus()
                        MessageBox.Show("Info already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else












































                        strSQLupdate = "UPDATE " & strTable & " SET " &
                             "[ID Number] = @IDNumber, " &
                             "[First Name] = @FirstName, " &
                             "[Middle Name] = @MiddleName, " &
                             "[Last Name] = @LastName, " &
                             "[Nationality ID] = @NationalityID, " &
                             "Birthday = @Birthday, " &
                             "Gender = @Gender, " &
                             "[Mobile Number] = @MobileNumber, " &
                             "[Email Address] = @Email, " &
                             "[Emergency Person] = @EmergencyPerson, " &
                             "[Emergency Number] = @EmergencyNumber, " &
                             "TIN = @TIN, " &
                             "SSS = @SSS, " &
                             "Pagibig = @Pagibig, " &
                             "Philhealth = @Philhealth, " &
                             "[Barangay ID] = @BarangayID, " &
                             "[Municipality ID] = @MunicipalityID, " &
                             "[Province ID] = @ProvinceID, " &
                             "[Region ID] = @RegionID, " &
                             "[ZIP Code] = @ZIPCode, " &
                             "DateHired = @DateHired, " &
                             "[Employment Status ID] = @EmploymentStatusID, " &
                             "[Employment Status Date] = @EmploymentStatusDate, " &
                             "[Position ID] = @PositionID, " &
                             "[Department ID] = @DepartmentID, " &
                             "[Modify By] = @ModifyBy, "



                        parameters = {
    New SqlParameter("@IDNumber", txtIDNumber.Text),
    New SqlParameter("@FirstName", funReplace(txtFirstname.Text)),
    New SqlParameter("@MiddleName", funReplace(txtMiddleName.Text)),
    New SqlParameter("@LastName", funReplace(txtLastName.Text)),
    New SqlParameter("@NationalityID", funGetID("Name", "Nationality", cbxNationality)),
    New SqlParameter("@Birthday", dtpBirthdate.Value),
    New SqlParameter("@Gender", cbxGender.Text),
    New SqlParameter("@MobileNumber", txtMobileNumber.Text),
    New SqlParameter("@Email", funReplace(txtEmail.Text)),
    New SqlParameter("@EmergencyPerson", funReplace(txtEmergencyContact.Text)),
    New SqlParameter("@EmergencyNumber", txtEmergencyNumber.Text),
    New SqlParameter("@TIN", If(String.IsNullOrWhiteSpace(txtTin.Text), "", txtTin.Text)),
    New SqlParameter("@SSS", If(String.IsNullOrWhiteSpace(txtSSS.Text), "", txtSSS.Text)),
    New SqlParameter("@Pagibig", If(String.IsNullOrWhiteSpace(txtPagibig.Text), "", txtPagibig.Text)),
    New SqlParameter("@Philhealth", If(String.IsNullOrWhiteSpace(txtPhilhealth.Text), "", txtPhilhealth.Text)),
    New SqlParameter("@BarangayID", selectedBarangayID),
    New SqlParameter("@MunicipalityID", selectedMunicipalityCode),
    New SqlParameter("@ProvinceID", selectedProvinceCode),
    New SqlParameter("@RegionID", selectedRegionCode),
    New SqlParameter("@ZIPCode", txtZip.Text),
    New SqlParameter("@DateHired", dtpDateHired.Value),
    New SqlParameter("@EmploymentStatusID", funGetID("Name", "[Employment Status]", cbxEmploymentStatus)),
    New SqlParameter("@EmploymentStatusDate", dtpEmploymentDate.Value),
    New SqlParameter("@PositionID", funGetID("Name", "Position", cbxPosition)),
    New SqlParameter("@DepartmentID", funGetID("Name", "Department", cbxDepartment)),
    New SqlParameter("@ModifyBy", strUser),
    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
}


                        If imgBytes IsNot Nothing Then
                            strSQLupdate &= "Picture = @Image, "
                            parameters = parameters.Concat({New SqlParameter("@Image", imgBytes)}).ToArray()
                        End If

                        If imgBytes2 IsNot Nothing Then
                            strSQLupdate &= "Signature = @Signature, "
                            parameters = parameters.Concat({New SqlParameter("@Signature", imgBytes2)}).ToArray()
                        End If

                        If Not String.IsNullOrWhiteSpace(varEmployeeID) Then
                            strSQLupdate &= "[Reporting To] = @ReportingTo, "
                            parameters = parameters.Concat({New SqlParameter("@ReportingTo", varEmployeeID)}).ToArray()
                        End If

                        strSQLupdate = strSQLupdate.TrimEnd(","c)

                        strSQLupdate &= " [Modify Date] = GETDATE() WHERE ID = @ID"


































                        transactionLog.AppendLine("Update Into " & "Employee")
                        For Each param As SqlParameter In parameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                    End If
                End If
                boolExecuteNoneQuery = funExecuteNoneQueryImage(strSQLupdate, parameters)
                If boolExecuteNoneQuery Then
                    subFormLoad()

                    funAuditTrailPlus("Employee", "sorted in script", transactionLog.ToString(), "")
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Failed to save data.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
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

    Private Sub btnSearch_Click(sender As Object, e As EventArgs)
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
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("[First Name] Like '%" & searchbox & "%' OR TIN like '%" & searchbox & "%' " &
                "Or [Last Name] Like '%" & searchbox & "%' OR Gender like '%" & searchbox & "%' OR [Mobile Number] like '%" & searchbox & "%' OR [Email Address] like '%" & searchbox & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If

    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            Dim currentRowIndex As Integer = dgList.CurrentRow.Index
            Dim selectedRow As DataGridViewRow = dgList.Rows(currentRowIndex)

            varFirstName = selectedRow.Cells("First Name").Value.ToString()
            txtFirstname.Text = varFirstName
            lblFirstName.Text = varFirstName

            varMiddleName = selectedRow.Cells("Middle Name").Value.ToString()
            txtMiddleName.Text = varMiddleName
            lblMiddleName.Text = varMiddleName
            varLastName = selectedRow.Cells("Last Name").Value.ToString()
            txtLastName.Text = varLastName
            lblLastName.Text = varLastName
            varGender = selectedRow.Cells("Gender").Value.ToString()
            cbxGender.Text = varGender
            Dim varBirthdate As String = selectedRow.Cells("Birthday").Value.ToString()
            Dim birthdate As DateTime
            If DateTime.TryParse(varBirthdate, birthdate) Then
                dtpBirthdate.Value = birthdate
                lblBirthdate.Text = birthdate.ToString("MMMM/dd/yyyy")
            End If
            varStreetAddress = selectedRow.Cells("Street Address").Value.ToString()
            txtAddress.Text = varStreetAddress


            varRegion = If(IsDBNull(dgList.Item("Region", dgList.CurrentRow.Index).Value), "", dgList.Item("Region", dgList.CurrentRow.Index).Value.ToString())
            cbxRegion.Text = varRegion
            varProvince = If(IsDBNull(dgList.Item("Province", dgList.CurrentRow.Index).Value), "", dgList.Item("Province", dgList.CurrentRow.Index).Value.ToString())
            cbxProvince.Text = varProvince
            varMunicipality = If(IsDBNull(dgList.Item("Municipality", dgList.CurrentRow.Index).Value), "", dgList.Item("Municipality", dgList.CurrentRow.Index).Value.ToString())
            cbxMunicipality.Text = varMunicipality
            varBarangay = If(IsDBNull(dgList.Item("Barangay", dgList.CurrentRow.Index).Value), "", dgList.Item("Barangay", dgList.CurrentRow.Index).Value.ToString())
            cbxBarangay.Text = varBarangay


            'varBarangay = selectedRow.Cells("Barangay").Value.ToString()
            'cbxBarangay.Text = varBarangay

            'varMunicipality = selectedRow.Cells("Municipality").Value.ToString()
            'cbxMunicipality.Text = varMunicipality

            'varRegion = selectedRow.Cells("Region").Value.ToString()
            'cbxRegion.Text = varRegion

            varNationality = selectedRow.Cells("Nationality").Value.ToString()
            cbxNationality.Text = varNationality

            varZipCode = selectedRow.Cells("ZIP Code").Value.ToString()
            txtZip.Text = varZipCode

            varMobileNumber = selectedRow.Cells("Mobile Number").Value.ToString()
            txtMobileNumber.Text = varMobileNumber

            varEmail = selectedRow.Cells("Email Address").Value.ToString()
            txtEmail.Text = varEmail

            varEmergencyContact = selectedRow.Cells("Emergency Person").Value.ToString()
            txtEmergencyContact.Text = varEmergencyContact

            varEmergencyNumber = selectedRow.Cells("Emergency Number").Value.ToString()
            txtEmergencyNumber.Text = varEmergencyNumber

            varIDNumber = selectedRow.Cells("ID Number").Value.ToString()
            txtIDNumber.Text = varIDNumber

            varTIN = selectedRow.Cells("TIN").Value.ToString()
            txtTin.Text = varTIN

            varPagibig = selectedRow.Cells("Pagibig").Value.ToString()
            txtPagibig.Text = varPagibig

            varSSS = selectedRow.Cells("SSS").Value.ToString()
            txtSSS.Text = varSSS

            varPhilhealth = selectedRow.Cells("Philhealth").Value.ToString()
            txtPhilhealth.Text = varPhilhealth

            varDateHired = selectedRow.Cells("DateHired").Value.ToString()
            dtpDateHired.Value = varDateHired

            varEmploymentStatus = selectedRow.Cells("Employment Status").Value.ToString()
            cbxEmploymentStatus.Text = varEmploymentStatus
            lblEmployment.Text = varEmploymentStatus

            varEmploymentDate = selectedRow.Cells("Employment Status Date").Value.ToString()
            dtpEmploymentDate.Value = varEmploymentDate

            varPosition = selectedRow.Cells("Position").Value.ToString()
            cbxPosition.Text = varPosition
            lblPosition.Text = varPosition
            varDepartment = selectedRow.Cells("Department").Value.ToString()
            cbxDepartment.Text = varDepartment
            varTempDeptID = selectedRow.Cells("Department ID").Value.ToString()

            Dim strid As String = selectedRow.Cells("Reporting To").Value.ToString()


            LoadCommunityTaxCertificateEmployeeReport(strid)


            Try
                dt = funExecuteQuery("SELECT Picture FROM Employee WHERE ID = " & dgList.Item("ID", dgList.CurrentRow.Index).Value)

                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Dim imgData As Byte() = If(Not IsDBNull(dt.Rows(0)("Picture")), DirectCast(dt.Rows(0)("Picture"), Byte()), Nothing)
                    Dim imgData2 As Byte() = If(Not IsDBNull(dt.Rows(0)("Signature")), DirectCast(dt.Rows(0)("Signature"), Byte()), Nothing)
                    If imgData IsNot Nothing AndAlso imgData.Length > 0 Then
                        Using ms As New MemoryStream(imgData)

                            PictureBox1.Image = Image.FromStream(ms)
                            imgBytes = ms.ToArray()
                        End Using
                    Else
                        PictureBox1.Image = imgDefault
                    End If
                    If imgData2 IsNot Nothing AndAlso imgData2.Length > 0 Then
                        Using ms2 As New MemoryStream(imgData2)

                            PictureBox2.Image = Image.FromStream(ms2)
                            imgBytes2 = ms2.ToArray()
                        End Using
                    Else
                        PictureBox2.Image = imgDefault
                    End If


                Else
                    PictureBox1.Image = imgDefault
                    PictureBox2.Image = imgDefault
                End If
            Catch ex As Exception

                PictureBox1.Image = imgDefault
                PictureBox2.Image = imgDefault
            End Try
        End If
    End Sub
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            searchclass()
        End If
    End Sub
    Private Function ValidateReportingTo()
        If (txtFirstname.Text = varReportingToFirstName And txtMiddleName.Text = varReportingToMiddleName And txtLastName.Text = varReportingToLastName) Then
            MessageBox.Show("Employee Cannot Report to Self!!!", "Validation Result", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Else

            Return True


        End If

    End Function
    Private Function ValidateEmail(email As String, validatedEmail As TextBox, validator As String, aliasName As String) As Boolean
        ' Check if the email textbox is empty
        If String.IsNullOrWhiteSpace(email) Then
            validatedEmail.BackColor = SystemColors.Window
            validatedEmail.ForeColor = SystemColors.WindowText
            Return True
        End If

        ' Validate the email format using the regex pattern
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