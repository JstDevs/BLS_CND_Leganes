Imports System.Data.SqlClient

Public Class dialogCitizen
    Dim strSQL As String
    Dim dt As DataTable
    Dim strTable As String = "Customer"
    Public strForm As String

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            PerformSearch()
        End If
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        PerformSearch()
    End Sub

    Private Sub PerformSearch()
        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

        strSQL = "SELECT a.ID, a.Code, a.[Name], a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, a.Birthdate " &
             "FROM " & strTable & " a " &
             "WHERE (a.Active = 1) " &
             "AND (LOWER(a.Type) LIKE LOWER(@Type)) " &
             "AND (LOWER(a.[First Name]) LIKE @Search OR " &
             "LOWER(a.[Middle Name]) LIKE @Search OR " &
             "LOWER(a.[Last Name]) LIKE @Search OR " &
             "LOWER(a.[Name]) LIKE @Search OR " &
             "LOWER(a.TIN) LIKE @Search) " &
             "ORDER BY a.[Last Name], a.[First Name], a.[Middle Name]"

        Dim parameters() As SqlParameter = {
        New SqlParameter("@Type", "Individual"),
        New SqlParameter("@Search", "%" & searchQuery & "%")
    }

        dt = funExecuteQueryImage(strSQL, parameters)

        listCitizen.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim firstName As String = If(IsDBNull(row("First Name")) OrElse row("First Name").ToString().Trim() = "", "", row("First Name").ToString().Trim())
            Dim middleName As String = If(IsDBNull(row("Middle Name")) OrElse row("Middle Name").ToString().Trim() = "", "", row("Middle Name").ToString().Trim())
            Dim lastName As String = If(IsDBNull(row("Last Name")) OrElse row("Last Name").ToString().Trim() = "", "", row("Last Name").ToString().Trim())

            Dim fullName As String = String.Join(", ", {firstName, middleName, lastName}.Where(Function(s) Not String.IsNullOrEmpty(s)))
            If String.IsNullOrEmpty(fullName) Then
                fullName = If(IsDBNull(row("Name")) OrElse row("Name").ToString().Trim() = "", "N/A", row("Name").ToString().Trim())
            End If

            Dim tin As String = If(IsDBNull(row("TIN")) OrElse row("TIN").ToString().Trim() = "", "N/A", row("TIN").ToString().Trim())

            Dim birthdateStr As String = "N/A"
            If Not IsDBNull(row("Birthdate")) AndAlso Not String.IsNullOrEmpty(row("Birthdate").ToString().Trim()) Then
                Dim birthdate As DateTime
                If DateTime.TryParse(row("Birthdate").ToString(), birthdate) Then
                    birthdateStr = birthdate.ToString("yyyy-MM-dd")
                End If
            End If

            listCitizen.Items.Add(fullName & " - " & tin & " - " & birthdateStr)
        Next
    End Sub
    'Private Sub PerformSearch()

    '    Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

    '    strSQL = "SELECT a.ID, a.Code, a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, a.Birthdate " &
    '                       "FROM " & strTable & " a " &
    '                       "WHERE (a.Active = 1) " &
    '                       "AND (LOWER(a.Type) LIKE LOWER(@Type)) " &
    '                       "AND (LOWER(a.[First Name]) LIKE @Search OR " &
    '                       "LOWER(a.[Middle Name]) LIKE @Search OR " &
    '                       "LOWER(a.[Last Name]) LIKE @Search OR " &
    '                       "LOWER(a.TIN) LIKE @Search) " &
    '                       "ORDER BY a.[Last Name], a.[First Name], a.[Middle Name]"

    '    Dim parameters() As SqlParameter = {
    '    New SqlParameter("@Type", "Individual"),
    '    New SqlParameter("@Search", "%" & searchQuery & "%")
    '}
    '    dt = funExecuteQueryImage(strSQL, parameters)



    '    listCitizen.Items.Clear()

    '    For Each row As DataRow In dt.Rows
    '        Dim fullName As String = row("First Name") & ", " & row("Middle Name") & ", " & row("Last Name")
    '        Dim tin As String = row("TIN").ToString()
    '        Dim birthdate As DateTime = DateTime.Parse(row("Birthdate").ToString())
    '        Dim formattedBirthdate As String = birthdate.ToString("yyyy-MM-dd")
    '        listCitizen.Items.Add(fullName & " - " & tin & " - " & formattedBirthdate)
    '    Next
    'End Sub
    Private Sub listCitizen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles listCitizen.SelectedIndexChanged
        If listCitizen.SelectedIndex <> -1 Then

            Me.BeginInvoke(New Action(Sub()
                                          Dim selectedItem As String = listCitizen.SelectedItem.ToString()

                                          Dim parts() As String = selectedItem.Split(New String() {" - "}, StringSplitOptions.None)
                                          If parts.Length < 3 Then
                                              MessageBox.Show("Invalid item format. Expected 'Full Name - TIN - Birth Date'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                              Return
                                          End If

                                          Dim fullName As String = parts(0)
                                          Dim tin As String = parts(1)
                                          Dim birth As String = parts(2)
                                          ' Retrieve the ID associated with the selected item (this should be stored somewhere)
                                          Dim selectedID As Integer = GetSelectedID(fullName, tin, birth)

                                          Select Case strForm
                                              Case "Community"
                                                  frmCommunityTaxCertificate.customerID = selectedID
                                                  frmCommunityTaxCertificate.isSelectedFromIndividual = "True"
                                                  frmCommunityTaxCertificate.LoadCommunityTaxCertificateData(selectedID)

                                              Case "Business"
                                                  frmBusinessApplication.CustomerID = selectedID
                                                  frmBusinessApplication.LoadCommunityTaxCertificateData(selectedID)

                                              Case "Service"
                                                  frmGeneralOR.customerID = selectedID
                                                  frmGeneralOR.isSelectedFromPayee = "True"
                                                  frmGeneralOR.LoadCommunityTaxCertificateData(selectedID)

                                              Case "Obligation"
                                                  frmObligation.customerIDt = selectedID
                                                  frmObligation.isSelectedFromPayee = "True"
                                                  frmObligation.LoadCommunityTaxCertificateData(selectedID)
                                              Case "Disbursement"
                                                  frmDisbursementVoucher.customerIDd = selectedID
                                                  frmDisbursementVoucher.isSelectedFromPayeeDV = "True"
                                                  frmDisbursementVoucher.customerIDd = selectedID
                                                  frmDisbursementVoucher.LoadCustomer(selectedID)
                                              Case "FURS"
                                                  frmFURS.customerIDt = selectedID
                                                  frmFURS.isSelectedFromPayeeFURS = "True"
                                                  frmFURS.LoadCommunityTaxCertificateData(selectedID)
                                          End Select

                                          ' Close the dialog after selection
                                          Me.Close()
                                      End Sub))
        End If
    End Sub


    Private Function GetSelectedID(fullName As String, tin As String, birth As String) As Integer
        Dim parts() As String = fullName.Split(New String() {", "}, StringSplitOptions.None)

        Dim firstname As String = If(parts.Length > 0, parts(0), "")
        Dim middlename As String = If(parts.Length > 1, parts(1), "")
        Dim lastname As String = If(parts.Length > 2, parts(2), "")

        Dim useNameColumn As Boolean = String.IsNullOrWhiteSpace(birth) OrElse tin = "0"
        Dim formattedBirthdate As String = ""
        Dim birthdate As DateTime

        If Not useNameColumn AndAlso DateTime.TryParse(birth, birthdate) Then
            formattedBirthdate = birthdate.ToString("yyyy-MM-dd")
        End If

        If lastname = "" Then
            strSQL = "SELECT ID FROM Customer WHERE LOWER([Name]) = LOWER(@FullName)"
            Dim parameters() As SqlParameter = {
            New SqlParameter("@FullName", fullName)
        }
            dt = funExecuteQueryImage(strSQL, parameters)
        Else
            strSQL = "SELECT ID FROM Customer WHERE " &
                 "(LOWER([First Name]) = LOWER(@FirstName)) AND " &
                 "(LOWER([Middle Name]) = LOWER(@MiddleName)) AND " &
                 "(LOWER([Last Name]) = LOWER(@LastName)) AND " &
                 "(LOWER([TIN]) = LOWER(@TIN)) AND " &
                 "(LOWER([Birthdate]) = LOWER(@Birthdate))"
            Dim parameters() As SqlParameter = {
            New SqlParameter("@FirstName", firstname),
            New SqlParameter("@MiddleName", middlename),
            New SqlParameter("@LastName", lastname),
            New SqlParameter("@TIN", tin),
            New SqlParameter("@Birthdate", formattedBirthdate)
        }
            dt = funExecuteQueryImage(strSQL, parameters)
        End If

        If dt.Rows.Count > 0 Then
            Return Convert.ToInt32(dt.Rows(0)("ID"))
        Else
            Return -1
        End If
    End Function

    'Private Function GetSelectedID(fullName As String, tin As String, birth As String) As Integer
    '    Dim parts() As String = fullName.Split(New String() {", "}, StringSplitOptions.None)
    '    Dim firstname As String = parts(0)
    '    Dim middlename As String = parts(1)
    '    Dim lastname As String = parts(2)
    '    Dim birthdate As DateTime
    '    If Not DateTime.TryParse(birth, birthdate) Then
    '        ' Handle invalid birthdate format
    '        Throw New ArgumentException("Invalid birthdate format")
    '    End If

    '    ' Convert birthdate to the desired string format
    '    Dim formattedBirthdate As String = birthdate.ToString("yyyy-MM-dd")

    '    strSQL = "SELECT ID FROM Customer WHERE " &
    '         "(LOWER([First Name]) = LOWER(@FirstName)) AND " &
    '         "(LOWER([Middle Name]) = LOWER(@MiddleName)) AND " &
    '         "(LOWER([Last Name]) = LOWER(@LastName)) AND " &
    '         "(LOWER([TIN]) = LOWER(@TIN)) AND " &
    '         "(LOWER([Birthdate]) = LOWER(@Birthdate))"
    '    Dim parameters() As SqlParameter = {
    '        New SqlParameter("@FirstName", firstname),
    '            New SqlParameter("@MiddleName", middlename),
    '             New SqlParameter("@LastName", lastname),
    '                 New SqlParameter("@TIN", tin),
    '                     New SqlParameter("@Birthdate", formattedBirthdate)
    '    }


    '    dt = funExecuteQueryImage(strSQL, parameters)
    '    Dim selectedID As Integer = dt.Rows(0)("ID")
    '    ' Your logic here
    '    Return selectedID
    'End Function

    Private Sub dialogCitizen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        Dim resourcesManager = ResourceManager.GetInstance()

        If searchPanel IsNot Nothing Then
            searchPanel.BackgroundImage = resourcesManager.activeBackground
            searchPanel.BackgroundImageLayout = ImageLayout.Stretch
        End If

        listCitizen.Items.Clear()
    End Sub
End Class