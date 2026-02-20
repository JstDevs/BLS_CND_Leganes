Imports System.IO
Imports Excel = Microsoft.Office.Interop.Excel
Imports System.Windows.Forms.AxHost
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports MS.Internal

Public Class dialogExcelTool
    Dim testFile As System.IO.FileInfo
    Dim excelApplication As Excel.Application
    Dim excelWorkbook As Excel.Workbook
    Dim excelSheet As Excel.Worksheet
    Dim excelRange As Excel.Range
    Dim strSQL, strSQLupdate, strSQLadjustment, strSQLBudget, strSQLTotal As String
    Dim dt As DataTable
    Dim strTable As String = "[Budget]"
    Private Sub dialogExcelTool_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If excelApplication Is Nothing Then
            excelApplication = New Excel.Application()
        End If
    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Dim OpenFileDialog As New OpenFileDialog()
        If (OpenFileDialog.ShowDialog() = DialogResult.OK) Then
            txtFileToUpload.Text = OpenFileDialog.FileName
        Else
            Exit Sub
        End If
    End Sub

    'Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    If funAccess(37, "[View]") Then
    '        Try
    '            WaitForExcel()

    '            If excelApplication Is Nothing Then
    '                excelApplication = New Excel.Application()
    '            End If

    '            ' Disable updates
    '            With excelApplication
    '                .ScreenUpdating = False
    '                .Calculation = Excel.XlCalculation.xlCalculationManual
    '                .DisplayAlerts = False
    '                .EnableEvents = False
    '                .Visible = True
    '            End With

    '            excelWorkbook = excelApplication.Workbooks.Add
    '            excelSheet = excelWorkbook.ActiveSheet

    '            ' Set headers in bulk
    '            Dim headers As String() = {"Fiscal Year", "Department", "SubDepartment", "Chart of Accounts", "Fund", "Project", "Appropriation", "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}
    '            Dim headerRange As Excel.Range = excelSheet.Range("A1:S1")
    '            headerRange.Value = headers

    '            ' Load data into combo boxes
    '            subComboBoxLoad("Name", "[Fiscal Year]", excelSheet, 1, 36)
    '            subComboBoxLoad("Name", "Department", excelSheet, 2, 37)
    '            subComboBoxLoad("Name", "SubDepartment", excelSheet, 3, 38)
    '            subComboBoxLoad("Name", "[Chart of Accounts]", excelSheet, 4, 39)
    '            subComboBoxLoad("Name", "[Funds]", excelSheet, 5, 40)
    '            subComboBoxLoad("Title", "[Project]", excelSheet, 6, 41)

    '            ' Apply the formula for the Appropriation column
    '            With excelSheet
    '                For row As Integer = 2 To 200
    '                    .Cells(row, 7).Formula = "=SUM(H" & row & ":S" & row & ")"
    '                    .Cells(row, 7).NumberFormat = "₱#,##0.00"
    '                Next
    '            End With

    '            ' Lock the Appropriation column
    '            Dim appropriationColumn As Excel.Range = excelSheet.Columns(7)
    '            appropriationColumn.Locked = True

    '            ' Auto fit columns
    '            excelSheet.Columns("A:S").AutoFit()

    '            ' Re-enable updates
    '            With excelApplication
    '                .ScreenUpdating = True
    '                .Calculation = Excel.XlCalculation.xlCalculationAutomatic
    '                .DisplayAlerts = True
    '                .EnableEvents = True
    '            End With

    '            MessageBox.Show("Export complete.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

    '        Catch ex As COMException When ex.ErrorCode = &H800AC472
    '            ' Handle COM exceptions if necessary
    '        Catch ex As Exception
    '            MessageBox.Show(ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        End Try
    '    Else
    '        MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '    End If
    'End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If funAccess(37, "[View]") Then
            Try
                WaitForExcel()

                ' Check if Excel application is already running
                If excelApplication Is Nothing Then
                    excelApplication = New Excel.Application()
                End If

                ' Set Excel visibility to true
                excelApplication.Visible = True
                excelWorkbook = excelApplication.Workbooks.Add
                excelSheet = excelWorkbook.ActiveSheet

                ' Header row
                excelSheet.Cells(1, 1).Value = "Fiscal Year"
                excelSheet.Cells(1, 2).Value = "Department"
                excelSheet.Cells(1, 3).Value = "SubDepartment"
                excelSheet.Cells(1, 4).Value = "Chart of Accounts"
                excelSheet.Cells(1, 5).Value = "Fund"
                excelSheet.Cells(1, 6).Value = "Project"
                excelSheet.Cells(1, 7).Value = "Appropriation"
                excelSheet.Cells(1, 8).Value = "January"
                excelSheet.Cells(1, 9).Value = "February"
                excelSheet.Cells(1, 10).Value = "March"
                excelSheet.Cells(1, 11).Value = "April"
                excelSheet.Cells(1, 12).Value = "May"
                excelSheet.Cells(1, 13).Value = "June"
                excelSheet.Cells(1, 14).Value = "July"
                excelSheet.Cells(1, 15).Value = "August"
                excelSheet.Cells(1, 16).Value = "September"
                excelSheet.Cells(1, 17).Value = "October"
                excelSheet.Cells(1, 18).Value = "November"
                excelSheet.Cells(1, 19).Value = "December"

                ' Load data into combo boxes
                subComboBoxLoad("Name", "[Fiscal Year]", excelSheet, 1, 36)
                subComboBoxLoad("Name", "Department", excelSheet, 2, 37)
                subComboBoxLoad("Name", "SubDepartment", excelSheet, 3, 38)
                subComboBoxLoad("Name", "[Chart of Accounts]", excelSheet, 4, 39)
                subComboBoxLoad("Name", "[Funds]", excelSheet, 5, 40)
                subComboBoxLoad("Title", "[Project]", excelSheet, 6, 41)

                ' Apply the formula for the Appropriation column for rows 2 to 2000
                For row As Integer = 2 To 100
                    excelSheet.Cells(row, 7).Formula = "=SUM(H" & row & ":S" & row & ")"
                    excelSheet.Cells(row, 7).NumberFormat = "₱#,##0.00"
                Next

                ' Lock the Appropriation column to make it read-only
                Dim appropriationColumn As Excel.Range = excelSheet.Columns(7)
                appropriationColumn.Locked = True

                ' Auto fit columns
                excelSheet.Columns("A:S").AutoFit()

                MessageBox.Show("Export complete.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As COMException When ex.ErrorCode = &H800AC472


            Catch ex As Exception
                ' Handle other exceptions
                MessageBox.Show(ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub



    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, excelSheet As Excel.Worksheet, targetColumn As Integer, tempColumn As Integer)
        Dim strSQL As String = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1 ORDER BY " & strDatabaseColumn & " ASC"

        Dim dt As DataTable = funExecuteQuery(strSQL)

        ' Populate the temporary column with data from the database
        For i As Integer = 0 To dt.Rows.Count - 1
            excelSheet.Cells(i + 1, tempColumn).Value = dt.Rows(i)(strDatabaseColumn).ToString()
        Next

        ' Define the range for the dropdown values
        Dim dropDownRange As String = excelSheet.Range(excelSheet.Cells(1, tempColumn), excelSheet.Cells(dt.Rows.Count, tempColumn)).Address(False, False)

        ' Add dropdown validation to the target column (starting from row 2)
        For i As Integer = 1 To 100 ' Adjust the range as needed
            Dim cell As Excel.Range = excelSheet.Cells(i, targetColumn)
            cell.Validation.Delete() ' Remove any existing validation
            cell.Validation.Add(Excel.XlDVType.xlValidateList, Excel.XlDVAlertStyle.xlValidAlertStop, Excel.XlFormatConditionOperator.xlBetween, "=" & dropDownRange)
            cell.Validation.IgnoreBlank = True
            cell.Validation.InCellDropdown = True
        Next

        ' Optionally hide the temporary column
        excelSheet.Columns(tempColumn).Hidden = True
    End Sub


    Private Sub WaitForExcel()
        While Not excelApplication.Ready
            System.Threading.Thread.Sleep(100)
        End While
    End Sub

    Private Sub ReleaseExcelObjects()
        If Not IsNothing(excelSheet) Then
            Marshal.ReleaseComObject(excelSheet)
            excelSheet = Nothing
        End If

        If Not IsNothing(excelWorkbook) Then
            Marshal.ReleaseComObject(excelWorkbook)
            excelWorkbook = Nothing
        End If

        If Not IsNothing(excelApplication) Then
            Marshal.ReleaseComObject(excelApplication)
            excelApplication = Nothing
        End If

        GC.Collect()
        GC.WaitForPendingFinalizers()
    End Sub
    Private Sub btnExportToExcel_Click(sender As Object, e As EventArgs) Handles btnExportToExcel.Click
        Dim filePath As String = txtFileToUpload.Text
        If String.IsNullOrEmpty(filePath) Then
            MessageBox.Show("Please select a file to upload.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim excelApplication As New Excel.Application()
        Dim excelWorkbook As Excel.Workbook = excelApplication.Workbooks.Open(filePath)
        Dim excelSheet As Excel.Worksheet = excelWorkbook.Sheets(1)
        Dim excelRange As Excel.Range = excelSheet.UsedRange
        Dim validRowCount As Integer = 0

        ' Initialize ProgressBar
        ProgressBar1.Value = 0
        lblProgress.Text = "Progress: 0%"

        Try
            ' Step 1: Count rows with data in columns 1 through 7
            Dim rowCount As Integer = excelRange.Rows.Count
            For x As Integer = 2 To rowCount ' Assuming row 1 is the header
                Dim hasData As Boolean = True
                For col As Integer = 1 To 6
                    Dim cellValue = excelRange.Cells(x, col).Value
                    If cellValue Is Nothing OrElse String.IsNullOrWhiteSpace(cellValue.ToString()) Then
                        hasData = False
                        Exit For
                    End If
                Next
                If hasData Then validRowCount += 1
            Next

            ' Set ProgressBar maximum based on valid rows
            ProgressBar1.Maximum = validRowCount

            ' Step 2: Process valid rows
            Dim processedRows As Integer = 0
            For x As Integer = 2 To rowCount
                Dim hasData As Boolean = True
                For col As Integer = 1 To 6
                    Dim cellValue = excelRange.Cells(x, col).Value
                    If cellValue Is Nothing OrElse String.IsNullOrWhiteSpace(cellValue.ToString()) Then
                        hasData = False
                        Exit For
                    End If
                Next

                If Not hasData Then Continue For ' Skip rows without data

                processedRows += 1
                ProgressBar1.Value = processedRows
                lblProgress.Text = $"Processed file: {processedRows} of {validRowCount}"

                ' Extract values from the current row
                Dim name As String = excelRange.Cells(x, 4).Value?.ToString()
                Dim fiscalYearName As String = excelRange.Cells(x, 1).Value?.ToString()
                Dim departmentName As String = excelRange.Cells(x, 2).Value?.ToString()
                Dim subDepartmentName As String = excelRange.Cells(x, 3).Value?.ToString()
                Dim chartOfAccountName As String = excelRange.Cells(x, 4).Value?.ToString()
                Dim fundName As String = excelRange.Cells(x, 5).Value?.ToString()
                Dim projectTitle As String = excelRange.Cells(x, 6).Value?.ToString()

                ' Retrieve IDs using helper functions
                Dim fiscalYearID As Integer = funGetID("Name", "[Fiscal Year]", fiscalYearName)
                Dim departmentID As Integer = funGetID("Name", "[Department]", departmentName)
                Dim subDepartmentID As Integer = funGetID("Name", "[SubDepartment]", subDepartmentName)
                Dim chartOfAccountID As Integer = funGetID("Name", "[Chart of Accounts]", chartOfAccountName)
                Dim fundID As Integer = funGetID("Name", "[Funds]", fundName)
                Dim projectID As Integer = funGetID("Title", "[Project]", projectTitle)

                ' Retrieve data for appropriation and monthly values
                Dim appropriation As Decimal = Convert.ToDecimal(excelRange.Cells(x, 7).Value)
                Dim january As Decimal = Convert.ToDecimal(excelRange.Cells(x, 8).Value)
                Dim february As Decimal = Convert.ToDecimal(excelRange.Cells(x, 9).Value)
                Dim march As Decimal = Convert.ToDecimal(excelRange.Cells(x, 10).Value)
                Dim april As Decimal = Convert.ToDecimal(excelRange.Cells(x, 11).Value)
                Dim may As Decimal = Convert.ToDecimal(excelRange.Cells(x, 12).Value)
                Dim june As Decimal = Convert.ToDecimal(excelRange.Cells(x, 13).Value)
                Dim july As Decimal = Convert.ToDecimal(excelRange.Cells(x, 14).Value)
                Dim august As Decimal = Convert.ToDecimal(excelRange.Cells(x, 15).Value)
                Dim september As Decimal = Convert.ToDecimal(excelRange.Cells(x, 16).Value)
                Dim october As Decimal = Convert.ToDecimal(excelRange.Cells(x, 17).Value)
                Dim november As Decimal = Convert.ToDecimal(excelRange.Cells(x, 18).Value)
                Dim december As Decimal = Convert.ToDecimal(excelRange.Cells(x, 19).Value)

                ' Check for existing record
                Dim checkSQL As String = "SELECT COUNT(*) FROM " & strTable & " WHERE [Fiscal Year ID] = @FiscalYearID AND [Department ID] = @DepartmentID AND [SubDepartment ID] = @SubDepartmentID AND [Chart of Accounts ID] = @ChartofAccountID AND [Fund ID] = @FundID AND [Project ID] = @ProjectID AND [Name] = @Name"
                Dim checkParameters As SqlParameter() = {
                New SqlParameter("@FiscalYearID", fiscalYearID),
                New SqlParameter("@DepartmentID", departmentID),
                New SqlParameter("@SubDepartmentID", subDepartmentID),
                New SqlParameter("@ChartofAccountID", chartOfAccountID),
                New SqlParameter("@FundID", fundID),
                New SqlParameter("@ProjectID", projectID),
                New SqlParameter("@Name", name)
            }
                Dim existingRecordCount As Integer = Convert.ToInt32(funExecuteScalar(checkSQL, checkParameters))

                ' Insert or update record
                Dim sql As String
                If existingRecordCount > 0 Then
                    sql = "UPDATE " & strTable & " SET [Appropriation] = @Appropriation, January = @January, February = @February, March = @March, April = @April, May = @May, June = @June, July = @July, August = @August, September = @September, October = @October, November = @November, December = @December, [Modify By] = @CreatedBy, [Modify Date] = GETDATE(), [Total Amount] = @Appropriation, Charges = 0.00, [Appropriation Balance] = @Appropriation, Change = 0.00, Supplemental = 0.00, Released = 0.00, Transfer = 0.00, PreEncumbrance = 0.00, Encumbrance = 0.00, [Allotment Balance] = 0.00, [Charged Allotment] = 0.00 " &
                      "WHERE [Fiscal Year ID] = @FiscalYearID AND [Department ID] = @DepartmentID AND [SubDepartment ID] = @SubDepartmentID AND [Chart of Accounts ID] = @ChartofAccountID AND [Fund ID] = @FundID AND [Project ID] = @ProjectID AND [Name] = @Name"
                Else
                    sql = "INSERT INTO " & strTable & " (Name, [Fiscal Year ID], [Department ID], [SubDepartment ID], [Chart of Accounts ID], [Fund ID], [Project ID], [Appropriation], January, February, March, April, May, June, July, August, September, October, November, December, Active, [Created By], [Created Date], [Total Amount], Charges, [Appropriation Balance], Change, Supplemental, Released, Transfer, PreEncumbrance, Encumbrance, [Allotment Balance], [Charged Allotment]) " &
                      "VALUES (@Name, @FiscalYearID, @DepartmentID, @SubDepartmentID, @ChartofAccountID, @FundID, @ProjectID, @Appropriation, @January, @February, @March, @April, @May, @June, @July, @August, @September, @October, @November, @December, 1, @CreatedBy, GETDATE(), @Appropriation, 0.00, @Appropriation, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00)"
                End If

                ' Parameters for SQL
                Dim parameters As SqlParameter() = {
                New SqlParameter("@Name", name),
                New SqlParameter("@FiscalYearID", fiscalYearID),
                New SqlParameter("@DepartmentID", departmentID),
                New SqlParameter("@SubDepartmentID", subDepartmentID),
                New SqlParameter("@ChartofAccountID", chartOfAccountID),
                New SqlParameter("@FundID", fundID),
                New SqlParameter("@ProjectID", projectID),
                New SqlParameter("@Appropriation", appropriation),
                New SqlParameter("@January", january),
                New SqlParameter("@February", february),
                New SqlParameter("@March", march),
                New SqlParameter("@April", april),
                New SqlParameter("@May", may),
                New SqlParameter("@June", june),
                New SqlParameter("@July", july),
                New SqlParameter("@August", august),
                New SqlParameter("@September", september),
                New SqlParameter("@October", october),
                New SqlParameter("@November", november),
                New SqlParameter("@December", december),
                New SqlParameter("@CreatedBy", strUser)
            }

                ' Execute the query
                If Not funExecuteNoneQueryImage(sql, parameters) Then
                    MessageBox.Show($"Error processing row {x}.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Next

            MessageBox.Show("Data successfully saved/updated.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Clean up Excel objects
            excelWorkbook.Close(False)
            excelApplication.Quit()
            ReleaseObject(excelSheet)
            ReleaseObject(excelWorkbook)
            ReleaseObject(excelApplication)
        End Try
    End Sub


    Public Function funExecuteScalar(strQuery As String, ByVal ParamArray parameters As SqlParameter()) As Object
        Try
            ' Create the SqlCommand object and set the connection
            Dim commandSQL As New SqlCommand(strQuery, connectionSQL)

            ' Add parameters to the command if they exist
            If parameters IsNot Nothing Then
                commandSQL.Parameters.AddRange(parameters)
            End If

            ' Open the connection to the database
            connectionSQL.Open()

            ' Execute the scalar query and return the result
            Dim result As Object = commandSQL.ExecuteScalar()

            ' Close the connection
            connectionSQL.Close()

            ' Return the result of the scalar query
            Return result
        Catch ex As Exception
            ' Handle any exceptions and show the error message
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
            Return Nothing
        End Try
    End Function


    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, excelValue As String) As Integer
        Try
            ' SQL query to fetch ID based on the Excel value
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE " & strDatabaseColumn & " = N'" & funReplace(excelValue) & "'"
            dt = funExecuteQuery(strSQL)

            ' Return the ID if found
            If dt.Rows.Count > 0 Then
                Return Convert.ToInt32(dt.Rows(0)("ID"))
            Else
                Throw New Exception($"No matching ID found for value: {excelValue}")
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return -1 ' Return an invalid ID to handle errors
        End Try
    End Function



    Private Sub ReleaseObject(obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub
End Class
