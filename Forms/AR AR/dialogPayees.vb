Imports System.Data.SqlClient
Imports System.Windows.Documents
Imports MS.Internal

Public Class dialogPayees
    Dim strSQL As String
    Dim dt As DataTable
    Public strForm As String
    Private Class CitizenItem
        Public Property ID As Long
        Public Property FullName As String
        Public Property Source As String

        Public Overrides Function ToString() As String
            Return $"{Source}  |  {FullName}"
        End Function
    End Class

    Private Sub dialogCitizen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        Dim resourcesManager = ResourceManager.GetInstance()

        If searchPanel IsNot Nothing Then
            searchPanel.BackgroundImage = resourcesManager.activeBackground
            searchPanel.BackgroundImageLayout = ImageLayout.Stretch
        End If
        txtSearch.Text = ""
        listLoad()
    End Sub

    Private Sub listLoad()
        Dim searchQuery As String = txtSearch.Text.Trim().ToLower()

        strSQL = "
SELECT *
FROM (SELECT 
    ID,
    CONCAT([First Name], ' ', [Middle Name], ' ', [Last Name]) AS FullName,
    'Employee' AS SourceTable
FROM Employee
WHERE Active = 1 
  AND LOWER(CONCAT([First Name], ' ', [Middle Name], ' ', [Last Name])) LIKE @Search

UNION ALL

SELECT 
    ID,
    Name AS FullName,
    'Vendor' AS SourceTable
FROM Vendor
WHERE Active = 1
  AND LOWER(Name) LIKE @Search

UNION ALL

SELECT 
    ID,
    CASE 
        WHEN Name IS NULL OR LTRIM(RTRIM(Name)) = '' 
        THEN CONCAT([First Name], ' ', [Middle Name], ' ', [Last Name])
        ELSE Name
    END AS FullName,
    'Customer' AS SourceTable
FROM Customer
WHERE Active = 1
  AND LOWER(
        CASE 
            WHEN Name IS NULL OR LTRIM(RTRIM(Name)) = '' 
            THEN CONCAT([First Name], ' ', [Middle Name], ' ', [Last Name])
            ELSE Name
        END
    ) LIKE @Search
) AS AllData
ORDER BY FullName;
"

        Dim parameters() As SqlParameter = {
        New SqlParameter("@Search", "%" & searchQuery & "%")
    }

        dt = funExecuteQueryImage(strSQL, parameters)

        listCitizen.Items.Clear()

        For Each row As DataRow In dt.Rows
            Dim fullName As String = If(IsDBNull(row("FullName")) OrElse row("FullName").ToString().Trim() = "", "", row("FullName").ToString().Trim())



            Dim source As String = If(IsDBNull(row("SourceTable")) OrElse row("SourceTable").ToString().Trim() = "", "", row("SourceTable").ToString().Trim())
            Dim id As String = If(IsDBNull(row("ID")) OrElse row("ID").ToString().Trim() = "", "", row("ID").ToString().Trim())


            listCitizen.Items.Add(New CitizenItem With {
    .ID = CLng(id),
    .FullName = fullName,
    .Source = source
})
        Next
    End Sub


    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            listLoad()
        End If
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        listLoad()
    End Sub

    Private Sub listCitizen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles listCitizen.SelectedIndexChanged
        If listCitizen.SelectedItem IsNot Nothing Then
            Dim selected As CitizenItem = DirectCast(listCitizen.SelectedItem, CitizenItem)
            Dim selectedID As Long = selected.ID
            Dim selectedType As String = selected.Source
            Select Case strForm
                Case "Obligation"

                    If selectedType = "Employee" Then
                        frmObligation.EmployeeIDPayee = selectedID
                        frmObligation.isSelectedFromPayee = "True"
                        frmObligation.LoadCommunityTaxCertificateEmployeePayee(selectedID)
                    ElseIf selectedType = "Vendor" Then
                        frmObligation.vendorIDOB = selectedID
                        frmObligation.isSelectedFromPayee = "True"
                        frmObligation.LoadCommunityTaxCertificateVendor(selectedID)
                    Else
                        frmObligation.customerIDt = selectedID
                        frmObligation.isSelectedFromPayee = "True"
                        frmObligation.LoadCommunityTaxCertificateData(selectedID)
                    End If
                Case "Disbursement"
                    If selectedType = "Employee" Then
                        dialogPayable.strType = "EmployeeOBR"
                        frmDisbursementVoucher.payorID = "Employee"
                        frmDisbursementVoucher.EmployeeIDPayee = selectedID
                        frmDisbursementVoucher.isSelectedFromPayeeDV = "True"
                        frmDisbursementVoucher.LoadCommunityTaxCertificateEmployeePayee(selectedID)
                    ElseIf selectedType = "Vendor" Then
                        dialogPayable.strType = "VendorOBR"
                        frmDisbursementVoucher.payorID = "Vendor"
                        frmDisbursementVoucher.vendorIDDV = selectedID
                        frmDisbursementVoucher.isSelectedFromPayeeDV = "True"
                        frmDisbursementVoucher.LoadCommunityTaxCertificateVendor(selectedID)
                    Else
                        frmDisbursementVoucher.payorID = "Individual"
                        dialogPayable.strType = "Customer"
                        frmDisbursementVoucher.customerIDd = selectedID
                        frmDisbursementVoucher.isSelectedFromPayeeDV = "True"
                        frmDisbursementVoucher.customerIDd = selectedID
                        frmDisbursementVoucher.LoadCustomer(selectedID)
                    End If
            End Select
            Me.Close()

        End If
    End Sub
End Class