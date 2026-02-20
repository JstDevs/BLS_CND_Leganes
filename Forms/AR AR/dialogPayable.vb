Imports System.Data.SqlClient
Imports System.Reflection
Imports System.Windows.Controls

Public Class dialogPayable
    Dim strSQL, strSQLAttachment As String
    Dim dt As DataTable
    Public dtAttachmentList As DataTable
    Dim strTable As String = "Transaction Table"
    Public condition, strForm, strType, strRequest As String
    Private listPayableItemIDMap As New Dictionary(Of String, Tuple(Of Integer, String))

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            Select Case condition
                Case "Payable"

                    Select Case strType
                        Case "VendorOBR"

                            PerformSearch()
                        Case "EmployeeOBR"
                            PerformSearchEmployeePayee()
                        Case "Customer"
                            PerformSearchCustomerPayee()
                    End Select
                Case "Vendor"
                    PerformSearchVendor()
                Case "Employee"
                    PerformSearchEmployee()
                Case "EmployeePayee"
                    PerformSearchEmployee()
                Case "Bank"
                    PerformSearchBank()
                Case "Department"
                    performSearchDepartment()
                Case "Travel Order"
                    performSearchTravelOrder()
                Case "Customer"
                    PerformSearchCustomer()
                Case Else

            End Select
        End If
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Select Case condition

            Case "Payable"

                Select Case strType
                    Case "VendorOBR"

                        PerformSearch()
                    Case "EmployeeOBR"
                        PerformSearchEmployeePayee()
                    Case "Customer"
                        PerformSearchCustomerPayee()
                End Select
            Case "Vendor"
                PerformSearchVendor()
            Case "PPE"
                PerformSearchPPE()
            Case "Customer"
                PerformSearchCustomer()
            Case "Employee"
                PerformSearchEmployee()
            Case "Bank"
                PerformSearchBank()
            Case "Department"
                performSearchDepartment()
            Case "Travel Order"
                performSearchTravelOrder()
            Case Else

        End Select
    End Sub
    Private Sub performSearchTravelOrder()
        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

        ' Your SQL query
        strSQL = "SELECT a.ID, a.[Link ID], c.[Invoice Number], " &
             "CONCAT(b.[First Name], ' ', b.[Middle Name], ' ', b.[Last Name]) AS [Full Name], " &
             "a.Purpose, a.Place, a.Remarks " &
             "FROM [Travel Order] a " &
             "LEFT JOIN [Transaction Table] As c On c.[Link ID] = a.[Link ID] " &
             "LEFT JOIN [Travelers] as d on a.[Link ID] = d.[Link ID] " &
             "LEFT JOIN Employee As b On b.ID = d.[Traveler ID] " &
             "WHERE  c.Status LIKE @Posted AND (CONCAT(b.[First Name], ' ', b.[Middle Name], ' ', b.[Last Name]) LIKE @Search OR " &
             "a.Purpose LIKE @Search OR " &
             "a.Place LIKE @Search OR " &
             "a.Venue LIKE @Search OR " &
             "a.Remarks LIKE @Search) " &
             "ORDER BY CONCAT(b.[First Name], ' ', b.[Middle Name], ' ', b.[Last Name]) ASC"

        ' Create parameter
        Dim parameters() As SqlParameter = {
        New SqlParameter("@Search", "%" & searchQuery & "%"),
        New SqlParameter("@Posted", "%Posted%")
    }



        ' Execute query
        dt = funExecuteQueryImage(strSQL, parameters)

        ' Clear the list before adding new items
        listPayable.Items.Clear()
        listPayableItemIDMap.Clear() ' Clear the ID map as well

        ' Add queried data to listPayable
        For Each row As DataRow In dt.Rows
            Dim invoiceNumber As String = row("Invoice Number").ToString()
            Dim fullName As String = row("Full Name").ToString()
            Dim purpose As String = row("Purpose").ToString()
            Dim place As String = row("Place").ToString()
            Dim remarks As String = row("Remarks").ToString()
            Dim id As Integer = Convert.ToInt32(row("ID"))
            Dim strink As String = row("Link ID").ToString()
            ' Format the string to display in the list
            Dim displayItem As String = "Invoice: " & invoiceNumber & " - " & fullName & " - Purpose: " & purpose &
                                    " - Place: " & place & " - Remarks: " & remarks
            listPayable.Items.Add(displayItem)

            ' Store the display string and its corresponding ID in the dictionary
            listPayableItemIDMap.Add(displayItem, Tuple.Create(id, strink))
        Next
    End Sub

    Private Sub PerformSearchBank()
        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()
        strSQL = "Select Name, Branch From Bank Where Active = 1 AND (LOWER(Name) LIKE @Search OR LOWER(Branch) LIKE @Search) ORDER BY Name"
        Dim parameters() As SqlParameter = {
             New SqlParameter("@Search", "%" & searchQuery & "%")
        }
        dt = funExecuteQueryImage(strSQL, parameters)
        listPayable.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim Name As String = row("Name").ToString()
            Dim Branch As String = row("Branch").ToString()
            listPayable.Items.Add(Name & " - " & Branch)

        Next
    End Sub
    Private Sub performSearchDepartment()
        Dim searchQuery As String = txtSearch.Text.Trim.ToLower()
        strSQL = "Select Code, Name From Department Where (Active = 1) " &
        "And (LOWER(Code) LIKE @Search OR " &
          "LOWER(Name) LIKE @Search) "
        Dim parameters() As SqlParameter = {
        New SqlParameter("@Search", "" & searchQuery & "%")
        }
        dt = funExecuteQueryImage(strSQL, parameters)

        listPayable.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim Code As String = row("Code").ToString
            Dim Name As String = row("Name").ToString
            listPayable.Items.Add(Code & " - " & Name)
        Next
    End Sub
    Private Sub PerformSearchEmployee()


        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

        strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, a.Birthday " &
                           "FROM Employee As a " &
                           "WHERE (a.Active = 1) AND [Department ID] = " & userDepartmentID & " " &
                           "AND (LOWER(a.[First Name]) LIKE @Search OR " &
                           "LOWER(a.[Middle Name]) LIKE @Search OR " &
                           "LOWER(a.[Last Name]) LIKE @Search OR " &
                           "LOWER(a.TIN) LIKE @Search) " &
                           "ORDER BY a.[Last Name], a.[First Name], a.[Middle Name]"

        Dim parameters() As SqlParameter = {
        New SqlParameter("@Search", "%" & searchQuery & "%")
    }
        dt = funExecuteQueryImage(strSQL, parameters)



        listPayable.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim fullName As String = row("First Name") & ", " & row("Middle Name") & ", " & row("Last Name")
            Dim tin As String = row("TIN").ToString()
            Dim birthdate As DateTime = DateTime.Parse(row("Birthday").ToString())
            Dim formattedBirthdate As String = birthdate.ToString("yyyy-MM-dd")
            listPayable.Items.Add(fullName & " - " & tin & " - " & formattedBirthdate)
        Next
    End Sub
    Private Sub PerformSearchCustomer()

        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

        strSQL = "SELECT a.ID, a.[Name], a.[TIN] " &
         "FROM Customer a " &
         "WHERE (a.Active = 1) " &
         "AND (LOWER(a.[Name]) LIKE @Search OR " &
         "LOWER(a.[TIN]) LIKE @Search) AND Type = @Type " &
         "ORDER BY a.[Name] ASC"


        Dim parameters() As SqlParameter = {
        New SqlParameter("@Search", "%" & searchQuery & "%"),
        New SqlParameter("@Type", "Corporate")
    }
        dt = funExecuteQueryImage(strSQL, parameters)



        listPayable.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim fullName As String = row("Name")
            Dim tin As String = row("TIN").ToString()
            listPayable.Items.Add(fullName & ", - " & tin)
        Next
    End Sub
    Private Sub PerformSearchVendor()

        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

        strSQL = "SELECT a.ID, a.[Name], a.[TIN] " &
         "FROM Vendor a " &
         "WHERE (a.Active = 1) " &
         "AND (LOWER(a.[Name]) LIKE @Search OR " &
         "LOWER(a.[TIN]) LIKE @Search) " &
         "ORDER BY a.[Name] ASC"


        Dim parameters() As SqlParameter = {
        New SqlParameter("@Search", "%" & searchQuery & "%")
    }
        dt = funExecuteQueryImage(strSQL, parameters)



        listPayable.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim fullName As String = row("Name")
            Dim tin As String = row("TIN").ToString()
            listPayable.Items.Add(fullName & ", - " & tin)
        Next
    End Sub
    Private Sub PerformSearch()

        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

        strSQL = "SELECT a.ID, a.[AP AR], a.[Invoice Number], a.[Vendor ID], b.[Name], a.[Invoice Date], b.TIN, c.Code as Fund " &
             "FROM [" & strTable & "] a " &
             "LEFT JOIN [Vendor] As b ON a.[Vendor ID] = b.ID " &
             "LEFT JOIN [Funds] As c ON a.[Funds ID] = c.ID " &
             "WHERE (a.Active = 1) AND a.[Status] = 'Posted' " &
             "AND (LOWER(a.[AP AR]) LIKE LOWER(@Type)) " &
             "AND a.[Vendor ID] = @VendorID " &
             "AND (LOWER(b.[Name]) LIKE @Search OR " &
             "LOWER(a.[Invoice Number]) LIKE @Search OR " &
             "LOWER(a.[Invoice Date]) LIKE @Search OR " &
             "LOWER(b.TIN) LIKE @Search) " &
             "ORDER BY a.[Invoice Date] ASC"

        Dim parameters() As SqlParameter = Nothing



        parameters = {
                    New SqlParameter("@Type", strRequest),
                    New SqlParameter("@VendorID", frmDisbursementVoucher.vendorIDDV),
                    New SqlParameter("@Search", "%" & searchQuery & "%")
                }



        dt = funExecuteQueryImage(strSQL, parameters)

        listPayable.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim invoiceNumber As String = row("Invoice Number").ToString()
            Dim fullName As String = row("Name").ToString()
            Dim tin As String = row("TIN").ToString()
            Dim invoiceDate As DateTime = DateTime.Parse(row("Invoice Date").ToString())
            Dim formattedInvoiceDate As String = invoiceDate.ToString("yyyy-MM-dd")
            Dim funds As String = row("Fund").ToString()
            listPayable.Items.Add(invoiceNumber & ", - " & fullName & ", - " & tin & ", - " & formattedInvoiceDate & ", - " & funds)
        Next
    End Sub
    Private Sub PerformSearchPPE()

        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

        strSQL = "SELECT [PPE Number], Unit, Description, Barcode, @text AS [Text] " &
             "FROM [PPE]"

        Dim parameters() As SqlParameter = Nothing
        parameters = {New SqlParameter("@text", condition)}

        dt = funExecuteQueryImage(strSQL, parameters)

        listPayable.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim ppe As String = row("PPE Number").ToString
            Dim unit As String = row("Unit").ToString
            Dim desc As String = row("Description").ToString
            Dim code As String = row("BarCode").ToString
            listPayable.Items.Add(ppe & ", - " & unit & ", - " & desc & ", - " & code)
        Next
    End Sub
    Private Sub PerformSearchEmployeePayee()

        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

        strSQL = "SELECT a.ID, a.[AP AR], a.[Invoice Number], a.[Employee ID], a.[Invoice Date], b.TIN, " &
            "b.[First Name] + ', ' + b.[Middle Name] + ', ' + b.[Last Name] As 'Name', f.[Code] As 'Fund Code' " &
             "FROM [" & strTable & "] a " &
             "INNER JOIN [Employee] As b ON a.[Employee ID] = b.ID " &
             "INNER JOIN [Funds] As f ON a.[Funds ID] = f.ID " &
             "WHERE (a.Active = 1) AND a.[Status] = 'Posted' " &
             "AND (LOWER(a.[AP AR]) LIKE LOWER(@Type)) " &
             "AND a.[Employee ID] = @VendorID " &
             "AND (LOWER(b.[First Name]) LIKE @Search OR " &
             "LOWER(b.[Middle Name]) LIKE @Search OR " &
             "LOWER(b.[Last Name]) LIKE @Search OR " &
             "LOWER(a.[Invoice Number]) LIKE @Search OR " &
             "LOWER(a.[Invoice Date]) LIKE @Search OR " &
             "LOWER(b.TIN) LIKE @Search) " &
             "ORDER BY a.[Invoice Date] ASC"

        Dim parameters() As SqlParameter = {
                    New SqlParameter("@Type", "Obligation Request"),
                    New SqlParameter("@VendorID", frmDisbursementVoucher.vendorIDDV),
                    New SqlParameter("@Search", "%" & searchQuery & "%")
                }


        dt = funExecuteQueryImage(strSQL, parameters)

        listPayable.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim invoiceNumber As String = row("Invoice Number").ToString()
            Dim fullName As String = row("Name").ToString()
            Dim tin As String = row("TIN").ToString()
            Dim fund As String = row("Fund Code").ToString()
            Dim invoiceDate As DateTime = DateTime.Parse(row("Invoice Date").ToString())
            Dim formattedInvoiceDate As String = invoiceDate.ToString("yyyy-MM-dd")
            listPayable.Items.Add(invoiceNumber & ", - " & fullName & ", - " & tin & ", - " & formattedInvoiceDate & ", - " & fund)
        Next
    End Sub

    Private Sub PerformSearchCustomerPayee()

        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()


        strSQL = "SELECT a.ID, a.[AP AR], a.[Invoice Number], a.[Customer ID], a.[Invoice Date], b.TIN, c.Code as Fund, " &
        "CASE " &
        "   WHEN b.[First Name] IS NULL AND b.[Middle Name] IS NULL AND b.[Last Name] IS NULL THEN 'N/A' " &
        "   ELSE COALESCE(b.[First Name], '') + ', ' + COALESCE(b.[Middle Name], '') + ', ' + COALESCE(b.[Last Name], '') " &
        "END AS 'Name', " &
        "b.Name AS 'FullName' " &
        "FROM [" & strTable & "] a " &
        "LEFT JOIN [Customer] b ON a.[Customer ID] = b.ID " &
        "LEFT JOIN [Funds] c ON a.[Funds ID] = c.ID " &
        "WHERE (a.Active = 1) AND a.[Status] = 'Posted' " &
        "AND (LOWER(a.[AP AR]) LIKE LOWER(@Type)) " &
        "AND a.[Customer ID] = @VendorID " &
        "AND (" &
        "   LOWER(COALESCE(b.[First Name], '')) LIKE @Search OR " &
        "   LOWER(COALESCE(b.[Middle Name], '')) LIKE @Search OR " &
        "   LOWER(COALESCE(b.[Last Name], '')) LIKE @Search OR " &
        "   LOWER(a.[Invoice Number]) LIKE @Search OR " &
        "   LOWER(a.[Invoice Date]) LIKE @Search OR " &
        "   LOWER(COALESCE(b.TIN, '')) LIKE @Search" &
        ") " &
        "ORDER BY a.[Invoice Date] ASC"

        Dim parameters() As SqlParameter = {
        New SqlParameter("@Type", strRequest),
        New SqlParameter("@VendorID", frmDisbursementVoucher.customerIDd),
        New SqlParameter("@Search", "%" & searchQuery & "%")
    }

        dt = funExecuteQueryImage(strSQL, parameters)

        listPayable.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim name As String = If(IsDBNull(row("Name")) OrElse row("Name").ToString().Trim() = "", "N/A", row("Name").ToString().Trim())

            Dim fullName As String = If(IsDBNull(row("FullName")) OrElse row("FullName").ToString().Trim() = "", "N/A", row("FullName").ToString().Trim())

            If name = "N/A" Then
                name = fullName
            End If

            Dim tin As String = If(IsDBNull(row("TIN")) OrElse row("TIN").ToString().Trim() = "", "N/A", row("TIN").ToString().Trim())
            Dim invoiceNumber As String = row("Invoice Number").ToString()
            Dim invoiceDate As DateTime = DateTime.Parse(row("Invoice Date").ToString())
            Dim formattedInvoiceDate As String = invoiceDate.ToString("yyyy-MM-dd")
            Dim funds As String = row("Fund").ToString()

            listPayable.Items.Add(invoiceNumber & ", - " & name & ", - " & tin & ", - " & formattedInvoiceDate & ", - " & funds)
        Next

    End Sub

    'Private Sub PerformSearchCustomerPayee()

    '    Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

    '    Debug.WriteLine($"Type: {strRequest}, VendorID: {frmDisbursementVoucher.customerIDd}, Search: {searchQuery}")

    '    strSQL = "SELECT a.ID, a.[AP AR], a.[Invoice Number], a.[Customer ID], a.[Invoice Date], b.TIN, " &
    '        "b.[First Name] + ', ' + b.[Middle Name] + ', ' + b.[Last Name] As 'Name', b.Name as 'FullName' " &
    '         "FROM [" & strTable & "] a " &
    '         "INNER JOIN [Customer] As b ON a.[Customer ID] = b.ID " &
    '         "WHERE (a.Active = 1) AND a.[Status] = 'Posted' " &
    '         "AND (LOWER(a.[AP AR]) LIKE LOWER(@Type)) " &
    '         "AND a.[Customer ID] = @VendorID " &
    '         "AND (LOWER(b.[First Name]) LIKE @Search OR " &
    '         "LOWER(b.[Middle Name]) LIKE @Search OR " &
    '         "LOWER(b.[Last Name]) LIKE @Search OR " &
    '         "LOWER(a.[Invoice Number]) LIKE @Search OR " &
    '         "LOWER(a.[Invoice Date]) LIKE @Search OR " &
    '         "LOWER(b.TIN) LIKE @Search) " &
    '         "ORDER BY a.[Invoice Date] ASC"

    '    Dim typeParam As String = If(String.IsNullOrWhiteSpace(strRequest), strRequest, strRequest)

    '    Dim parameters() As SqlParameter = {
    '                New SqlParameter("@Type", strRequest),
    '                New SqlParameter("@VendorID", frmDisbursementVoucher.customerIDd),
    '                New SqlParameter("@Search", "%" & searchQuery & "%")
    '            }


    '    dt = funExecuteQueryImage(strSQL, parameters)

    '    listPayable.Items.Clear()

    '    For Each row As DataRow In dt.Rows

    '        Dim firstName As String = If(IsDBNull(row("Name")) OrElse row("Name").ToString().Trim() = "", "", row("Name").ToString().Trim())

    '        Dim tin As String = If(IsDBNull(row("TIN")) OrElse row("TIN").ToString().Trim() = "", "N/A", row("TIN").ToString().Trim())

    '        Dim fullName As String = String.Join(" ", {firstName}.Where(Function(s) Not String.IsNullOrEmpty(s)))
    '        If String.IsNullOrEmpty(fullName) Then
    '            fullName = If(IsDBNull(row("FullName")) OrElse row("FullName").ToString().Trim() = "", "N/A", row("FullName").ToString().Trim())
    '        End If

    '        Dim invoiceNumber As String = row("Invoice Number").ToString()
    '        Dim invoiceDate As DateTime = DateTime.Parse(row("Invoice Date").ToString())
    '        Dim formattedInvoiceDate As String = invoiceDate.ToString("yyyy-MM-dd")
    '        listPayable.Items.Add(invoiceNumber & ", - " & fullName & ", - " & tin & ", - " & formattedInvoiceDate)
    '    Next
    'End Sub
    Private Sub listCitizen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles listPayable.SelectedIndexChanged
        Select Case condition
            Case "Payable"

                If listPayable.SelectedIndex <> -1 Then
                    Dim selectedItem As String = listPayable.SelectedItem.ToString()
                    ' Assuming the format is "Full Name - TIN"
                    Dim parts() As String = selectedItem.Split(New String() {", - "}, StringSplitOptions.None)
                    Dim InvoiceNumber As String = parts(0)
                    Dim fullName As String = parts(1)
                    Dim Tin As String = parts(2)
                    Dim birth As String = parts(3)
                    Dim fund As String = parts(4)
                    ' Retrieve the ID associated with the selected item (this should be stored somewhere)
                    Dim selectedID As String = GetSelectedID(InvoiceNumber, fullName, birth, fund)

                    Select Case strForm
                        Case "Check"

                            frmChequeVoucher.customerID = selectedID
                            frmChequeVoucher.LoadCommunityTaxCertificateData(selectedID)
                            Me.Close()
                            'Choose Payable using vendor/Employee Payee
                        Case "Disbursement"
                            frmDisbursementVoucher.customerID = selectedID
                            frmDisbursementVoucher.condition = "True"
                            frmDisbursementVoucher.fundCodes = fund
                            frmDisbursementVoucher.LoadCommunityTaxCertificateData(selectedID)
                            Me.Close()
                    End Select
                    Me.Close()
                End If
            Case "PPE"

                If listPayable.SelectedIndex <> -1 Then
                    Dim selectedItem As String = listPayable.SelectedItem.ToString()
                    ' Assuming the format is "Full Name - TIN"
                    Dim parts() As String = selectedItem.Split(New String() {", - "}, StringSplitOptions.None)
                    Dim ppe As String = parts(0)
                    Dim unit As String = parts(1)
                    Dim desc As String = parts(2)
                    Dim code As String = parts(2)
                    ' Retrieve the ID associated with the selected item (this should be stored somewhere)
                    Dim selectedID As String = GetSelectedIDPPE(ppe, unit, desc, code)

                    frmJournalEntryVouchers.ppeID = selectedID
                    Me.Close()

                    'Select Case strForm
                    '    Case "Check"

                    '        frmChequeVoucher.customerID = selectedID
                    '        frmChequeVoucher.LoadCommunityTaxCertificateData(selectedID)
                    '        Me.Close()
                    '        'Choose Payable using vendor/Employee Payee
                    '    Case "Disbursement"
                    '        frmDisbursementVoucher.customerID = selectedID
                    '        frmDisbursementVoucher.condition = "True"
                    '        frmDisbursementVoucher.fundCodes = fund
                    '        frmDisbursementVoucher.LoadCommunityTaxCertificateData(selectedID)
                    '        Me.Close()
                    'End Select
                    'Me.Close()
                End If
            Case "Customer"
                If listPayable.SelectedIndex <> -1 Then
                    Dim selectedItem As String = listPayable.SelectedItem.ToString()
                    Dim parts() As String = selectedItem.Split(New String() {", - "}, StringSplitOptions.None)
                    Dim Name As String = parts(0)
                    Dim TIN As String = parts(1)
                    Dim selectedID As Integer = GetSelectedIDCustomer(Name, TIN)
                    Select Case strForm


                        Case "Community"
                            frmCommunityTaxCorp.vendorIDCC = selectedID
                            frmCommunityTaxCorp.LoadCommunityTaxCertificateVendor(selectedID)
                        Case "Service"
                            frmGeneralOR.customerID = selectedID
                            frmGeneralOR.isSelectedFromCorp = "True"
                            frmGeneralOR.LoadCommunityTaxCertificateVendor(selectedID)
                    End Select

                    Me.Close()

                End If
            Case "Vendor"
                If listPayable.SelectedIndex <> -1 Then
                    Dim selectedItem As String = listPayable.SelectedItem.ToString()
                    Dim parts() As String = selectedItem.Split(New String() {", - "}, StringSplitOptions.None)
                    Dim Name As String = parts(0)
                    Dim TIN As String = parts(1)
                    Dim selectedID As Integer = GetSelectedIDVendor(Name, TIN)
                    Select Case strForm
                        Case "Check"


                            frmChequeVoucher.vendorID = selectedID
                            frmChequeVoucher.LoadCommunityTaxCertificateVendor(selectedID)
                            Me.Close()
                            'Choose Vendor Payee for Disbursement
                        Case "Disbursement"
                            frmDisbursementVoucher.vendorIDDV = selectedID

                            frmDisbursementVoucher.LoadCommunityTaxCertificateVendor(selectedID)
                            Me.Close()
                            'Choose Vendor Payee for Obligation
                        Case "2307"
                            frm2307.vendorID2307 = selectedID
                            frm2307.LoadCommunityTaxCertificateVendor(selectedID)
                            Me.Close()
                            'Choose Vendor Payee for Obligation


                        Case "Obligation"
                            frmObligation.vendorIDOB = selectedID
                            frmObligation.isSelectedFromPayee = "True"
                            frmObligation.LoadCommunityTaxCertificateVendor(selectedID)

                        Case "FURS"
                            frmFURS.vendorIDOB = selectedID
                            frmFURS.isSelectedFromPayeeFURS = "True"
                            frmFURS.LoadCommunityTaxCertificateVendor(selectedID)


                    End Select
                    Me.Close()

                End If

            Case "Employee"
                If listPayable.SelectedIndex <> -1 Then
                    Dim selectedItem As String = listPayable.SelectedItem.ToString()
                    ' Assuming the format is "Full Name - TIN"
                    Dim parts() As String = selectedItem.Split(New String() {" - "}, StringSplitOptions.None)
                    Dim fullName As String = parts(0)
                    Dim tin As String = parts(1)
                    Dim birth As String = parts(2)
                    ' Retrieve the ID associated with the selected item (this should be stored somewhere)
                    Dim selectedID As Integer = GetSelectIDEmployee(fullName, tin, birth)

                    Select Case strForm
                        Case "Check"

                            frmChequeVoucher.EmployeeID = selectedID
                            frmChequeVoucher.LoadCommunityTaxCertificateEmployee(selectedID)
                            Me.Close()
                        Case "Obligation"
                            frmObligation.EmployeeIDOB = selectedID
                            frmObligation.isSelectedFromPayee = "True"
                            frmObligation.LoadCommunityTaxCertificateEmployee(selectedID)
                            Me.Close()
                        Case "ObligationPayee"
                            frmObligation.EmployeeIDPayee = selectedID
                            frmObligation.isSelectedFromPayee = "True"
                            frmObligation.LoadCommunityTaxCertificateEmployeePayee(selectedID)
                            Me.Close()
                            'Choose Employee Payee for Disbursement
                        Case "FURS"
                            frmFURS.EmployeeIDOB = selectedID
                            frmFURS.isSelectedFromPayeeFURS = "True"
                            frmFURS.LoadCommunityTaxCertificateEmployee(selectedID)
                            Me.Close()
                        Case "FURSPayee"
                            frmFURS.EmployeeIDPayee = selectedID
                            frmFURS.isSelectedFromPayeeFURS = "True"
                            frmFURS.LoadCommunityTaxCertificateEmployeePayee(selectedID)
                            Me.Close()
                            'Choose Employee Payee for Disbursement
                        Case "user"
                            frmUser.employeeUserID = selectedID
                            frmUser.LoadCommunityTaxCertificateEmployeeUser(selectedID)
                            Me.Close()
                            'Choose Employee Payee for Disbursement
                        Case "DisbursementPayee"
                            frmDisbursementVoucher.EmployeeIDPayee = selectedID
                            frmDisbursementVoucher.LoadCommunityTaxCertificateEmployeePayee(selectedID)
                            Me.Close()
                        Case "2307"
                            frm2307.employeeID2307 = selectedID
                            frm2307.LoadCommunityTaxCertificateEmployeePayee(selectedID)
                            Me.Close()
                        Case "CheckSignatoryOne"
                            frmCheque.EmployeeIDOne = selectedID
                            frmCheque.LoadCommunityTaxCertificateEmployeeOne(selectedID)
                            Me.Close()
                        Case "CheckSignatoryTwo"
                            frmCheque.EmployeeIDTwo = selectedID
                            frmCheque.LoadCommunityTaxCertificateEmployeeTwo(selectedID)
                            Me.Close()
                        Case "Employee"
                            frmEmployee.varEmployeeID = selectedID
                            frmEmployee.LoadCommunityTaxCertificateEmployeeReport(selectedID)
                    End Select   ' Close the dialog after selection
                    Me.Close()
                End If
            Case "Bank"
                If listPayable.SelectedIndex <> -1 Then
                    ' Get the selected item as a Tuple.
                    Dim selectedItem As String = listPayable.SelectedItem.ToString()
                    Dim parts() As String = selectedItem.Split(New String() {" - "}, StringSplitOptions.None)
                    Dim Name As String = parts(0)
                    Dim Location As String = parts(1)
                    Dim selectedID As Integer = GetSelectedIDBank(Name, Location)
                    ' Use the Name and Location as needed.
                    Select Case strForm
                        Case "Check"

                            frmChequeVoucher.BankID = selectedID
                            frmChequeVoucher.LoadCommunityTaxCertificateBank(selectedID)
                            Me.Close()
                        Case "Disbursement"
                            frmCheque.BankIDCheck = selectedID
                            frmCheque.LoadCommunityTaxCertificateBank(selectedID)
                            Me.Close()
                    End Select

                    Me.Close()
                End If
            Case "Department"
                If listPayable.SelectedIndex <> -1 Then
                    Dim SelectedItem As String = listPayable.SelectedItem.ToString()
                    Dim parts() As String = SelectedItem.Split(New String() {" - "}, StringSplitOptions.None)
                    Dim Code As String = parts(0)
                    Dim Name As String = parts(1)
                    Dim selectedID As Integer = getSelectedIDDepartment(Code, Name)

                    Select Case strForm
                        Case "Obligation"
                            frmObligation.DepartmentID = selectedID
                            frmObligation.isSelectedFromPayee = "True"
                            frmObligation.LoadCommunityTaxCertificateDepartment(selectedID)
                            Me.Close()
                    End Select
                End If
            Case "Travel Order"
                If listPayable.SelectedIndex <> -1 Then
                    ' Get the selected item
                    Dim selectedItem As String = listPayable.SelectedItem.ToString()

                    ' Retrieve the corresponding ID from the dictionary
                    If listPayableItemIDMap.ContainsKey(selectedItem) Then
                        Dim tupleValue As Tuple(Of Integer, String) = listPayableItemIDMap(selectedItem)
                        Dim selectedID As Integer = tupleValue.Item1
                        Dim strink As String = tupleValue.Item2

                        frmObligation.travelID = selectedID
                        frmObligation.btnTravel.Text = "Remove Link"
                        frmObligation.btnTravel.ForeColor = Color.Red
                        getAttachment(strink)
                        frmObligation.lblTravelLink.Visible = True
                        frmObligation.lblTravelLink.Text = $"Travel Order Linked: {getInvoiceNum(strink)}"
                        frmObligation.getAttachmentFromTravelOrder()

                        Me.Close()

                    Else
                        MessageBox.Show("No matching ID found for the selected item.")
                    End If
                End If

            Case Else

        End Select

    End Sub
    Private Function getInvoiceNum(strink As String) As String
        Dim str As String = "Select [Invoice Number] From [Travel Order] Where [Link ID] = @linkid"
        Dim param As SqlParameter() = {New SqlParameter("@linkid", strink)}

        Dim dt As DataTable = funExecuteQueryImage(str, param)

        Dim data As String = dt(0)("Invoice Number")

        Return data

    End Function
    Private Sub getAttachment(strink As String)
        strSQLAttachment = "Select ID, [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & strink & ""

        dtAttachmentList = funExecuteQuery(strSQLAttachment)
    End Sub
    Private Function getSelectedIDTravelOrder(invoiceNumber As String, fullName As String) As Integer
        ' SQL query to find the ID based on the invoice number and full name
        Dim strSQL As String = "SELECT a.ID FROM [Travel Order] a " &
                           "INNER JOIN Employee b ON b.ID = a.[Traveler ID] " &
                           "WHERE a.[Invoice Number] = @InvoiceNumber " &
                           "AND CONCAT(a.[First Name], ' ', a.[Middle Name], ' ', a.[Last Name]) = @FullName"

        ' Create parameters for the query
        Dim parameters() As SqlParameter = {
        New SqlParameter("@InvoiceNumber", invoiceNumber),
        New SqlParameter("@FullName", fullName)
    }

        ' Execute the query and get the result
        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        ' Check if there is a result and return the ID
        If dt.Rows.Count > 0 Then
            Return Convert.ToInt32(dt.Rows(0)("ID"))
        Else
            ' If no matching result is found, return -1 or any error code
            Return -1
        End If
    End Function

    Private Function GetSelectedIDBank(Name As String, location As String)
        strSQL = "Select ID From Bank Where (LOWER([Name]) = LOWER(@Name)) And (LOWER([Branch]) = LOWER(@TIN)) "
        Dim Parameters() As SqlParameter = {
        New SqlParameter("@Name", Name),
        New SqlParameter("@TIN", location)
        }
        dt = funExecuteQueryImage(strSQL, Parameters)
        Dim selectedID As Integer = dt.Rows(0)("ID")
        Return selectedID
    End Function
    Private Function getSelectedIDDepartment(Code As String, Name As String)
        strSQL = "Select ID From Department Where (LOWER([Code]) = LOWER(@Code)) And (LOWER([Name]) = LOWER(@Name))"
        Dim Parameters() As SqlParameter = {
        New SqlParameter("@Code", Code),
        New SqlParameter("@Name", Name)
        }
        dt = funExecuteQueryImage(strSQL, Parameters)
        Dim selectedID As Integer = dt.Rows(0)("ID")
        Return selectedID
    End Function
    Private Function GetSelectedIDEmployee(fullName As String, tin As String, birth As String) As Integer
        Dim parts() As String = fullName.Split(New String() {", "}, StringSplitOptions.None)
        Dim firstname As String = parts(0)
        Dim middlename As String = parts(1)
        Dim lastname As String = parts(2)
        Dim birthdate As DateTime
        If Not DateTime.TryParse(birth, birthdate) Then
            ' Handle invalid birthdate format
            Throw New ArgumentException("Invalid birthdate format")
        End If

        ' Convert birthdate to the desired string format
        Dim formattedBirthdate As String = birthdate.ToString("yyyy-MM-dd")

        strSQL = "SELECT ID FROM Employee WHERE " &
             "(LOWER([First Name]) = LOWER(@FirstName)) AND " &
             "(LOWER([Middle Name]) = LOWER(@MiddleName)) AND " &
             "(LOWER([Last Name]) = LOWER(@LastName)) AND " &
             "(LOWER([TIN]) = LOWER(@TIN)) AND " &
             "(LOWER([Birthday]) = LOWER(@Birthdate))"
        Dim parameters() As SqlParameter = {
            New SqlParameter("@FirstName", firstname),
                New SqlParameter("@MiddleName", middlename),
                 New SqlParameter("@LastName", lastname),
                     New SqlParameter("@TIN", tin),
                         New SqlParameter("@Birthdate", formattedBirthdate)
        }


        dt = funExecuteQueryImage(strSQL, parameters)
        Dim selectedID As Integer = dt.Rows(0)("ID")
        ' Your logic here
        Return selectedID
    End Function
    Private Function GetSelectIDEmployee(fullName As String, tin As String, birth As String) As Integer
        Dim parts() As String = fullName.Split(New String() {", "}, StringSplitOptions.None)
        Dim firstname As String = parts(0)
        Dim middlename As String = parts(1)
        Dim lastname As String = parts(2)
        Dim birthdate As DateTime
        If Not DateTime.TryParse(birth, birthdate) Then
            ' Handle invalid birthdate format
            Throw New ArgumentException("Invalid birthdate format")
        End If

        ' Convert birthdate to the desired string format
        Dim formattedBirthdate As String = birthdate.ToString("yyyy-MM-dd")

        strSQL = "SELECT ID FROM Employee WHERE " &
             "(LOWER([First Name]) = LOWER(@FirstName)) AND " &
             "(LOWER([Middle Name]) = LOWER(@MiddleName)) AND " &
             "(LOWER([Last Name]) = LOWER(@LastName)) AND " &
             "(LOWER([TIN]) = LOWER(@TIN)) AND " &
             "(LOWER([Birthday]) = LOWER(@Birthdate))"
        Dim parameters() As SqlParameter = {
            New SqlParameter("@FirstName", firstname),
                New SqlParameter("@MiddleName", middlename),
                 New SqlParameter("@LastName", lastname),
                     New SqlParameter("@TIN", tin),
                         New SqlParameter("@Birthdate", formattedBirthdate)
        }


        dt = funExecuteQueryImage(strSQL, parameters)
        Dim selectedID As Integer = dt.Rows(0)("ID")
        ' Your logic here
        Return selectedID
    End Function
    Private Function GetSelectedIDVendor(Name As String, TIN As String)
        strSQL = "Select ID From Vendor Where (LOWER([Name]) = LOWER(@Name)) And (LOWER([TIN]) = LOWER(@TIN)) "
        Dim Parameters() As SqlParameter = {
        New SqlParameter("@Name", Name),
        New SqlParameter("@TIN", TIN)
        }
        dt = funExecuteQueryImage(strSQL, Parameters)
        Dim selectedID As Integer = dt.Rows(0)("ID")
        Return selectedID
    End Function
    Private Function GetSelectedIDCustomer(Name As String, TIN As String)
        strSQL = "Select ID From Customer Where (LOWER([Name]) = LOWER(@Name)) And (LOWER([TIN]) = LOWER(@TIN)) "
        Dim Parameters() As SqlParameter = {
        New SqlParameter("@Name", Name),
        New SqlParameter("@TIN", TIN)
        }
        dt = funExecuteQueryImage(strSQL, Parameters)
        Dim selectedID As Integer = dt.Rows(0)("ID")
        Return selectedID
    End Function
    Private Function GetSelectedID(InvoiceNumber As String, fullName As String, birth As String, fund As String) As String
        Dim parts() As String = fullName.Split(New String() {", "}, StringSplitOptions.None)

        Dim birthdate As DateTime
        If Not DateTime.TryParse(birth, birthdate) Then
            ' Handle invalid birthdate format
            Throw New ArgumentException("Invalid birthdate format")
        End If

        ' Convert birthdate to the desired string format
        Dim formattedBirthdate As String = birthdate.ToString("yyyy-MM-dd")

        strSQL = "SELECT [Link ID] FROM [Transaction Table] WHERE  " &
                         "(LOWER([Invoice Number]) = LOWER(@InvoiceNumber)) AND " &
             "(LOWER([Invoice Date]) = LOWER(@Birthdate))"
        Dim parameters() As SqlParameter = {
                   New SqlParameter("@InvoiceNumber", InvoiceNumber),
                         New SqlParameter("@Birthdate", formattedBirthdate)
        }


        dt = funExecuteQueryImage(strSQL, parameters)
        Dim selectedID As String = dt.Rows(0)("Link ID")
        ' Your logic here
        Return selectedID
    End Function
    Private Function GetSelectedIDPPE(InvoiceNumber As String, fullName As String, birth As String, fund As String) As String
        strSQL = "SELECT [Link ID] FROM [PPE] WHERE  " &
                         "(LOWER([PPE Number]) = LOWER(@ppe)) "
        '"(LOWER([Unit]) = LOWER(@unit)) AND " &
        '"(LOWER([Description]) = LOWER(@desc)) AND " &
        '"(LOWER([Barcode]) = LOWER(@code))"

        Dim parameters() As SqlParameter = {New SqlParameter("@ppe", InvoiceNumber)}
        'New SqlParameter("@unit", fullName),
        'New SqlParameter("@desc", birth),
        'New SqlParameter("@code", fund)
        '}


        dt = funExecuteQueryImage(strSQL, parameters)
        Dim selectedID As String = dt.Rows(0)("Link ID")
        ' Your logic here
        Return selectedID
    End Function
    Private Sub ListBox1_MeasureItem(sender As Object, e As MeasureItemEventArgs) Handles listPayable.MeasureItem

        e.ItemHeight = 45
    End Sub
    'Private Sub ListBox1_DrawItem(sender As Object, e As DrawItemEventArgs) Handles listPayable.DrawItem
    '    ' Draw the background of the ListBox item.
    '    e.DrawBackground()

    '    ' Get the item text.
    '    Dim item As Tuple(Of String, String) = CType(listPayable.Items(e.Index), Tuple(Of String, String))
    '    Dim bank As String = item.Item1
    '    Dim location As String = item.Item2

    '    ' Define fonts for the bank and location.
    '    Dim bankFont As New Font("Arial", 12, FontStyle.Bold)
    '    Dim locationFont As New Font("Arial", 8, FontStyle.Regular)

    '    ' Calculate positions.
    '    Dim bankPosition As Point = e.Bounds.Location
    '    Dim locationPosition As New Point(e.Bounds.Left, e.Bounds.Top + bankFont.Height + 5)

    '    ' Draw the bank name.
    '    e.Graphics.DrawString(bank, bankFont, Brushes.Black, bankPosition)

    '    ' Draw the location.
    '    e.Graphics.DrawString(location, locationFont, Brushes.Black, locationPosition)

    '    ' Draw the focus rectangle if the item has focus.
    '    e.DrawFocusRectangle()
    'End Sub

    Private Sub dialogPayable_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Icon = frmDigitization.Icon

        Dim resourcesManager = ResourceManager.GetInstance()

        If searchPanel IsNot Nothing Then
            searchPanel.BackgroundImage = resourcesManager.activeBackground
            searchPanel.BackgroundImageLayout = ImageLayout.Stretch
        End If

        Select Case condition
            Case "Payable"
                Me.Text = "Choose Payable"
                listPayable.Items.Clear()
            Case "Vendor"
                Me.Text = "Choose Vendor"
                listPayable.Items.Clear()
            Case "Employee"
                Me.Text = "Choose Employee"
                listPayable.Items.Clear()
            Case "Bank"
                Me.Text = "Choose Bank"
                listPayable.Items.Clear()
            Case "Department"
                Me.Text = "Choose Department"
                listPayable.Items.Clear()
            Case "Travel Order"
                Me.Text = "Choose Travel Order"
                listPayable.Items.Clear()
            Case "Community"
                Me.Text = "Choose Travel Order"
                listPayable.Items.Clear()
            Case "PPE"
                Me.Text = "Choose Property, Plan and Equipment"
                listPayable.Items.Clear()
            Case Else
                listPayable.Items.Clear()
        End Select
    End Sub
    Private Sub frmDepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        listPayable.Items.Clear()
    End Sub
End Class