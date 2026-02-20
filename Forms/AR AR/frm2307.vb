Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports CrystalDecisions.Shared
Imports Microsoft.Office.Interop

Public Class frm2307
    Public vendorID2307, employeeID2307 As String
    Dim strSQL As String

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "2307"
        dialogPayable.strType = "EmployeeOBR"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()

        'MessageBox.Show(employeeID2307 & " is a thing")
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        dialogPayable.condition = "Vendor"
        dialogPayable.strForm = "2307"
        dialogPayable.strType = "VendorOBR"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()

        'MessageBox.Show(vendorID2307 & " is a thing")
    End Sub

    Private Sub frm2307_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        Dim resourcesManager = ResourceManager.GetInstance()

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        dgList.ForeColor = Color.Black
    End Sub
    Public Sub LoadCommunityTaxCertificateVendor(vendorID As Integer)
        strSQL = "Select a.Name, a.StreetAddress, b.Name as 'Barangay', c.Name As 'Municipality', d.Name As 'Region', a.ZIPCode, a.TIN " &
             "From Vendor As a " &
             "LEFT Join Barangay as b on a.BarangayID = b.ID " &
             "LEFT Join Municipality as c on a.MunicipalityID = c.Code " &
             "LEFT Join Region as d on a.RegionID = d.Code " &
             "Where a.Active = 1 And a.ID = @ID "

        Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", vendorID)
        }
        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then
            txtVendor.Text = dt(0)("Name").ToString()
            employeeID2307 = ""


        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If vendorID2307 = "" Then
            Dim vendorIDValue As String = If(String.IsNullOrEmpty(vendorID2307), employeeID2307, vendorID2307)
            ' Prepare the parameters for the stored procedure
            Dim parameters() As SqlParameter = {
                New SqlParameter("@DateFrom", dtpFrom.Value.ToString("yyyy-MM-dd")),
                New SqlParameter("@DateTo", dtpTo.Value.ToString("yyyy-MM-dd")),
                New SqlParameter("@EmployeeID", vendorIDValue)
            }

            ' Call the stored procedure and retrieve the data into a DataTable
            Dim dtMain As DataTable = funExecuteQueryImage("EXEC SP_2307_Employee_New @DateFrom, @DateTo, @EmployeeID", parameters)

            ' Create a display DataTable for binding to the DataGridView


            ' Bind the display table to the DataGridView
            dgList.DataSource = dtMain

            dgList.Columns("GRX").Visible = False
            dgList.Columns("GRP").Visible = False
            dgList.Columns("Payee Tin").Visible = False
            dgList.Columns("Payee Name").Visible = False
            dgList.Columns("Payee Address").Visible = False
            dgList.Columns("Payee Zipcode").Visible = False
            dgList.Columns("Type").Visible = False
            dgList.Columns("RowNum").Visible = False
            dgList.Columns("RowNum").Visible = False
            dgList.Columns("GRC").Visible = False
            dgList.Columns("Payee Tin X").Visible = False
            dgList.Columns("Payee Name X").Visible = False
            dgList.Columns("Payee Address X").Visible = False
            dgList.Columns("Payee Zipcode X").Visible = False
            dgList.Columns("Type X").Visible = False
            dgList.Columns("RowNum X").Visible = False
            dgList.Columns("ID").Visible = False
            dgList.Columns("Logo").Visible = False
            dgList.Columns("Code").Visible = False
            dgList.Columns("Name").Visible = False
            dgList.Columns("TIN").Visible = False
            dgList.Columns("RDO").Visible = False
            dgList.Columns("Phone Number").Visible = False
            dgList.Columns("Email Address").Visible = False
            dgList.Columns("Website").Visible = False
            dgList.Columns("Street Address").Visible = False
            dgList.Columns("Barangay ID").Visible = False
            dgList.Columns("Municipality ID").Visible = False
            dgList.Columns("Province ID").Visible = False
            dgList.Columns("Region ID").Visible = False
            dgList.Columns("ZIP Code").Visible = False
            dgList.Columns("Active").Visible = False
            dgList.Columns("Created By").Visible = False
            dgList.Columns("Created Date").Visible = False
            dgList.Columns("Modify By").Visible = False
            dgList.Columns("Modify Date").Visible = False
            dgList.Columns("Date From").Visible = False
            dgList.Columns("Date To").Visible = False

            dgList.Columns("a").HeaderText = "Particular A"
            dgList.Columns("a X").HeaderText = "Particular B"
            dgList.Columns("ATC").HeaderText = "ATC A"
            dgList.Columns("ATC X").HeaderText = "ATC B"
            dgList.Columns("1st Qurater of the Month").HeaderText = "1st Quarter A"
            dgList.Columns("1st Qurater of the Month X").HeaderText = "1st Quarter B"
            dgList.Columns("2nd Qurater of the Month").HeaderText = "2nd Quarter A"
            dgList.Columns("2nd Qurater of the Month X").HeaderText = "2nd Quarter B"
            dgList.Columns("3rd Qurater of the Month").HeaderText = "3rd Quarter A"
            dgList.Columns("3rd Qurater of the Month X").HeaderText = "3rd Quarter B"
            dgList.Columns("Subtotal").HeaderText = "Subtotal A"
            dgList.Columns("Subtotal X").HeaderText = "Subtotal B"
            dgList.Columns("Tax Withheld for the Quarter").HeaderText = "Tax Withheld A"
            dgList.Columns("Tax Withheld for the Quarter X").HeaderText = "Tax Withheld B"
        ElseIf employeeID2307 = "" Then
            MessageBox.Show(vendorID2307)

            Dim vendorIDValue As String = If(String.IsNullOrEmpty(vendorID2307), employeeID2307, vendorID2307)
            ' Prepare the parameters for the stored procedure
            Dim parameters() As SqlParameter = {
            New SqlParameter("@DateFrom", dtpFrom.Value.ToString("yyyy-MM-dd")),
            New SqlParameter("@DateTo", dtpTo.Value.ToString("yyyy-MM-dd")),
            New SqlParameter("@vendorID", vendorIDValue)
        }

            ' Call the stored procedure and retrieve the data into a DataTable
            Dim dtMain As DataTable = funExecuteQueryImage("EXEC SP_2307_Vendor_New @DateFrom, @DateTo, @vendorID", parameters)

            ' Create a display DataTable for binding to the DataGridView


            ' Bind the display table to the DataGridView
            dgList.DataSource = dtMain

            dgList.Columns("GRX").Visible = False
            dgList.Columns("GRP").Visible = False
            dgList.Columns("Payee Tin").Visible = False
            dgList.Columns("Payee Name").Visible = False
            dgList.Columns("Payee Address").Visible = False
            dgList.Columns("Payee Zipcode").Visible = False
            dgList.Columns("Type").Visible = False
            dgList.Columns("RowNum").Visible = False
            dgList.Columns("RowNum").Visible = False
            dgList.Columns("GRC").Visible = False
            dgList.Columns("Payee Tin X").Visible = False
            dgList.Columns("Payee Name X").Visible = False
            dgList.Columns("Payee Address X").Visible = False
            dgList.Columns("Payee Zipcode X").Visible = False
            dgList.Columns("Type X").Visible = False
            dgList.Columns("RowNum X").Visible = False
            dgList.Columns("ID").Visible = False
            dgList.Columns("Logo").Visible = False
            dgList.Columns("Code").Visible = False
            dgList.Columns("Name").Visible = False
            dgList.Columns("TIN").Visible = False
            dgList.Columns("RDO").Visible = False
            dgList.Columns("Phone Number").Visible = False
            dgList.Columns("Email Address").Visible = False
            dgList.Columns("Website").Visible = False
            dgList.Columns("Street Address").Visible = False
            dgList.Columns("Barangay ID").Visible = False
            dgList.Columns("Municipality ID").Visible = False
            dgList.Columns("Province ID").Visible = False
            dgList.Columns("Region ID").Visible = False
            dgList.Columns("ZIP Code").Visible = False
            dgList.Columns("Active").Visible = False
            dgList.Columns("Created By").Visible = False
            dgList.Columns("Created Date").Visible = False
            dgList.Columns("Modify By").Visible = False
            dgList.Columns("Modify Date").Visible = False
            dgList.Columns("Date From").Visible = False
            dgList.Columns("Date To").Visible = False

            dgList.Columns("a").HeaderText = "Particular A"
            dgList.Columns("a X").HeaderText = "Particular B"
            dgList.Columns("ATC").HeaderText = "ATC A"
            dgList.Columns("ATC X").HeaderText = "ATC B"
            dgList.Columns("1st Qurater of the Month").HeaderText = "1st Quarter A"
            dgList.Columns("1st Qurater of the Month X").HeaderText = "1st Quarter B"
            dgList.Columns("2nd Qurater of the Month").HeaderText = "2nd Quarter A"
            dgList.Columns("2nd Qurater of the Month X").HeaderText = "2nd Quarter B"
            dgList.Columns("3rd Qurater of the Month").HeaderText = "3rd Quarter A"
            dgList.Columns("3rd Qurater of the Month X").HeaderText = "3rd Quarter B"
            dgList.Columns("Subtotal").HeaderText = "Subtotal A"
            dgList.Columns("Subtotal X").HeaderText = "Subtotal B"
            dgList.Columns("Tax Withheld for the Quarter").HeaderText = "Tax Withheld A"
            dgList.Columns("Tax Withheld for the Quarter X").HeaderText = "Tax Withheld B"
        End If

    End Sub
    'list 1 
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        If vendorID2307 = "" Then

            subTriggerButtonPrintGeneralJournal()
        ElseIf employeeID2307 = "" Then
            subTriggerButtonPrintGeneralJournalV()
        End If




    End Sub
    Public Sub subTriggerButtonPrintGeneralJournalV()
        Dim vendorIDValue As String = vendorID2307

        Dim strStoredProcedure() As String = {"SP_2307_Vendor_New"}
        Dim strSqlParameter() As String = {"@DateFrom", "@DateTo", "@vendorID"}
        Dim strDataType() As String = {"NVarChar", "NVarChar", "NVarChar"}
        Dim strDataValue() As String = {
            dtpFrom.Value.ToString("yyyy-MM-dd"),
            dtpTo.Value.ToString("yyyy-MM-dd"),
            vendorIDValue
        }

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"2307_New.rpt"}, "frm2307")

    End Sub
    Public Sub subTriggerButtonPrintGeneralJournal()
        Dim vendorIDValue As String = employeeID2307

        Dim strStoredProcedure() As String = {"SP_2307_Employee_New"}
        Dim strSqlParameter() As String = {"@DateFrom", "@DateTo", "@EmployeeID"}
        Dim strDataType() As String = {"NVarChar", "NVarChar", "NVarChar"}
        Dim strDataValue() As String = {
            dtpFrom.Value.ToString("yyyy-MM-dd"),
            dtpTo.Value.ToString("yyyy-MM-dd"),
            vendorIDValue
        }

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"2307_New.rpt"}, "frm2307")

    End Sub
    Private Sub subPrint(strStoredProcedure() As String, strSqlParameter() As String, strDataType() As String, strDataValue() As String, strReport() As String, strFormText As String)
        Try

            Dim connection As SqlConnection = New SqlConnection(strConnection)

            Dim CommandSQL As New SqlCommand
            CommandSQL.Connection = connection
            CommandSQL.CommandText = strStoredProcedure(0)
            CommandSQL.CommandType = CommandType.StoredProcedure

            Dim SqlParam As SqlParameter
            Dim solutionPath As String = GetSolutionDirectory()

            For x = 0 To strSqlParameter.Length - 1
                Select Case strDataType(x)
                    Case "BigInt"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.BigInt)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDbl(strDataValue(x))

                    Case "Int"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Int)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CInt(strDataValue(x))

                    Case "Date"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Date)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDate(strDataValue(x))

                    Case "DateTime"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.DateTime)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDate(strDataValue(x))

                    Case "Boolean"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Bit)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CBool(strDataValue(x))

                    Case "UniqueIdentifier"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.UniqueIdentifier)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = Guid.Parse(strDataValue(x))

                    Case "Decimal"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Decimal)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDec(strDataValue(x))

                    Case "Numeric"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Decimal)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDec(strDataValue(x))

                    Case "VarChar"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.VarChar)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = strDataValue(x)

                    Case "NVarChar"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.NVarChar)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = strDataValue(x)
                End Select

            Next

            Dim MyDA As New SqlDataAdapter
            MyDA.SelectCommand = CommandSQL

            Dim MyDataTable As New DataTable
            MyDA.Fill(MyDataTable)

            Dim rptDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            rptDocument.Load(Application.StartupPath & "\Reports\" & strReport(0))
            rptDocument.SetDatabaseLogon(strSqlUser, strSqlPassword, strSqlServer, strSqlDatabase)
            rptDocument.SetDataSource(MyDataTable)


            Dim parameterFields As New ParameterFields()
            Dim parameterField As New ParameterField()
            Dim parameterDiscreteValue As New ParameterDiscreteValue()

            frmReport.CrystalReportViewer1.ReportSource = rptDocument
            frmReport.CrystalReportViewer1.Refresh()
            frmReport.Text = strFormText
            frmReport.ShowDialog()
            frmReport.CrystalReportViewer1.ShowPrintButton = True
            frmReport.CrystalReportViewer1.ShowExportButton = True

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' Check if there is data in the DataGridView
        If dgList.Rows.Count = 0 Then
            MessageBox.Show("No data to export.", "Export to Excel", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' Create Excel application
        Dim xlApp As New Excel.Application
        Dim xlWorkbook As Excel.Workbook = xlApp.Workbooks.Add
        Dim xlWorksheet As Excel.Worksheet = CType(xlWorkbook.Sheets(1), Excel.Worksheet)

        ' Set headers
        For col As Integer = 0 To dgList.Columns.Count - 1
            xlWorksheet.Cells(1, col + 1).Value = dgList.Columns(col).HeaderText
        Next

        ' Set data
        For row As Integer = 0 To dgList.Rows.Count - 1
            For col As Integer = 0 To dgList.Columns.Count - 1
                xlWorksheet.Cells(row + 2, col + 1).Value = dgList.Rows(row).Cells(col).Value
            Next
        Next

        ' Autofit columns
        xlWorksheet.Columns.AutoFit()

        ' Show the Excel application
        xlApp.Visible = True

        ' Release resources
        Marshal.ReleaseComObject(xlWorksheet)
        Marshal.ReleaseComObject(xlWorkbook)
        Marshal.ReleaseComObject(xlApp)
    End Sub

    Public Sub LoadCommunityTaxCertificateEmployeePayee(customerID As Integer)
        strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, b.Name, a.[Street Address], a.[ID Number], c.Name as 'Barangay', d.Name As 'Municipality', e.Name As 'Region', a.[ZIP Code]  " &
                 "FROM Employee AS a " &
                 "Inner Join Department As b on a.[Department ID] = b.ID " &
                 "LEFT Join Barangay as c on a.[Barangay ID] = c.ID " &
                 "LEFT Join Municipality as d on a.[Municipality ID] = d.Code " &
                 "LEFT Join Region as e on a.[Region ID] = e.Code " &
                 "WHERE a.ID = @ID "
        Dim parameters() As SqlParameter = {
    New SqlParameter("@ID", customerID)
    }

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)
        Dim row As DataRow = dt.Rows(0)
        Dim fullName As String = row("First Name") & ", " & row("Middle Name") & ", " & row("Last Name")
        Dim tin As String = row("TIN").ToString()
        Dim birthdate As String = row("Name").ToString()
        Dim idnum As String = row("ID Number").ToString()

        txtVendor.Text = $"{fullName} - {tin}  -  {birthdate}"
        vendorID2307 = ""


    End Sub
End Class