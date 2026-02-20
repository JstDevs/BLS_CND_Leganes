Imports System.IO
Imports System.Data.SqlClient
Imports Excel = Microsoft.Office.Interop.Excel
Imports System.Windows.Forms.AxHost

Public Class frmBatchExcelUpload

    Dim dt As DataTable
    Dim bytImageData As Byte()
    Dim commandSQL As SqlCommand
    Dim connectionSQL As SqlConnection
    Dim boolAdd As Boolean
    Dim strID, strLinkID, strSQL, strFolderPath, strFilePath, strError As String
    Dim lngComboBoxDepartmentID, lngComboBoxSubdepartmentID As Long

    Dim testFile As System.IO.FileInfo
    Dim excelApplication As New Excel.Application
    Dim excelWorkbook As Excel.Workbook
    Dim excelSheet As Excel.Worksheet
    Dim excelRange As Excel.Range

    Private Sub frmUploadExcel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0
        Me.Height = 200
        pnlMain.Enabled = True
        pnlProgress.Visible = False
        subDataCountLoad()

        strSQL = "SELECT DISTINCT b.Name " &
        "FROM [Assign Subdepartment] AS a INNER JOIN Department AS b ON a.[Department ID] = b.ID " &
        "INNER JOIN Subdepartment AS c ON a.[Subdepartment ID] = c.ID " &
        "WHERE (a.Active = 1) ORDER BY b.Name"

        dt = funExecuteQuery(strSQL)

        cbxDepartment.Items.Clear()
        cbxDepartment.Items.Add("Select Department")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxDepartment.Items.Add(dt.Rows(i)("Name") & "")
            Next
            cbxDepartment.SelectedIndex = 0
        End If
    End Sub

    Private Sub subDataCountLoad()
        strSQL = "SELECT COUNT(ID) AS [Document Count], SUM([Page Count]) AS [Page Count] FROM Documents WHERE Active = 1"
        dt = funExecuteQuery(strSQL)

        If dt.Rows(0)("Document Count") > 0 Then
            lblDocuments.Text = Format(dt.Rows(0)("Document Count"), "#,##0") & vbCrLf & "Documents"
            lblPages.Text = Format(dt.Rows(0)("Page Count"), "#,##0") & vbCrLf & "Pages"
        End If

        'lblPages.Text = "800,861" & vbCrLf & "Pages"
    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        'Open the File Dialog to select the file            
        If (OpenFileDialog.ShowDialog() = DialogResult.OK) Then
            txtFileToUpload.Text = OpenFileDialog.FileName
        Else  'Cancel                
            Exit Sub
        End If
    End Sub

    Private Sub btnExportToExcel_Click(sender As Object, e As EventArgs) Handles btnExportToExcel.Click
        If cbxDepartment.Text = "Select Department" Then
            MessageBox.Show("Please select DEPARTMENT for upload.", "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If cbxSubdepartment.Text = "Select Subdepartment" Then
            MessageBox.Show("Please select SUBDEPARTMENT for upload.", "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        'Me.Cursor = Cursors.WaitCursor
        strError = ""
        Dim strDate As String = funGetServerDateTime.ToString
        strID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")

        If txtFileToUpload.Text = "" Then
            MessageBox.Show("Please select file to upload.", "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else

            Me.Height = 280
            pnlMain.Enabled = False
            pnlProgress.Visible = True

            lblProgess.Text = ""
            Dim excelDataTable As New DataTable

            Try
                excelWorkbook = excelApplication.Workbooks.Open(txtFileToUpload.Text)
                excelSheet = excelWorkbook.Worksheets("Sheet1")
                excelRange = excelSheet.UsedRange

                For x = 1 To excelRange.Columns.Count
                    excelDataTable.Columns.Add(IIf(excelRange.Cells(1, x).value Is Nothing, "", excelRange.Cells(1, x).value))
                Next

                ProgressBar1.Value = 0
                ProgressBar1.Maximum = excelRange.Rows.Count
                For x = 2 To excelRange.Rows.Count
                    Dim excelRow = excelDataTable.NewRow
                    For y = 1 To excelRange.Columns.Count
                        excelRow(y - 1) = IIf(excelRange.Cells(x, y).Value Is Nothing, "", excelRange.Cells(x, y).Value)
                    Next
                    excelDataTable.Rows.Add(excelRow)
                    ProgressBar1.Value = x
                    lblProgess.Text = "Processed file: " & x
                Next
                excelApplication.Workbooks.Close()
                excelApplication.Quit()
            Catch ex As Exception
                excelApplication.Workbooks.Close()
                excelApplication.Quit()
                MessageBox.Show(ex.Message, "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            'If MessageBox.Show("Continue?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            '    Me.Cursor = Cursors.Default
            '    MessageBox.Show("Upload Canceled.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            '    Exit Sub
            'Else
            '    Me.Cursor = Cursors.WaitCursor
            'End If

            Try
                ProgressBar1.Maximum = excelDataTable.Rows.Count
                For x = 0 To excelDataTable.Rows.Count - 1
                    ProgressBar1.Value = x
                    lblProgess.Text = "Processed file: " & x
                    strSQL = "SELECT ID FROM Documents WHERE ([Link ID] = " & strLinkID &
                                       ") AND ([File Name] = N'" & excelDataTable.Rows(x)(0) &
                                       "') AND (Active = 1)"
                    dt = funExecuteQuery(strSQL)
                    If dt.Rows.Count = 0 Then
                        boolAdd = True
                        strSQL = "INSERT INTO Documents (ID, [Link ID], [File Name], [File Date], Text1, Date1, Text2, Date2, Text3, Date3, " &
                        "Text4, Date4, Text5, Date5, Text6, Date6, Text7, Date7, Text8, Date8, Text9, Date9, Text10, Date10, " &
                        "Expiration, [Expiration Date], Confidential, [Page Count], Remarks, Active, [Created By], [Created Date]) " &
                        "VALUES ( " & strID &
                        ", " & strLinkID &
                        ", N'" & excelDataTable.Rows(x)(0) &
                        "', '" & IIf(excelDataTable.Rows(x)(1) IsNot Nothing, excelDataTable.Rows(x)(1), strDate) &
                        "', N'" & excelDataTable.Rows(x)(2) &
                        "', '" & IIf(excelDataTable.Rows(x)(3) IsNot Nothing, excelDataTable.Rows(x)(3), strDate) &
                        "', N'" & excelDataTable.Rows(x)(4) &
                        "', '" & IIf(excelDataTable.Rows(x)(5) IsNot Nothing, excelDataTable.Rows(x)(5), strDate) &
                        "', N'" & excelDataTable.Rows(x)(6) &
                        "', '" & IIf(excelDataTable.Rows(x)(7) IsNot Nothing, excelDataTable.Rows(x)(7), strDate) &
                        "', N'" & excelDataTable.Rows(x)(8) &
                        "', '" & IIf(excelDataTable.Rows(x)(9) IsNot Nothing, excelDataTable.Rows(x)(9), strDate) &
                        "', N'" & excelDataTable.Rows(x)(10) &
                        "', '" & IIf(excelDataTable.Rows(x)(11) IsNot Nothing, excelDataTable.Rows(x)(11), strDate) &
                        "', N'" & excelDataTable.Rows(x)(12) &
                        "', '" & IIf(excelDataTable.Rows(x)(13) IsNot Nothing, excelDataTable.Rows(x)(13), strDate) &
                        "', N'" & excelDataTable.Rows(x)(14) &
                        "', '" & IIf(excelDataTable.Rows(x)(15) IsNot Nothing, excelDataTable.Rows(x)(15), strDate) &
                        "', N'" & excelDataTable.Rows(x)(16) &
                        "', '" & IIf(excelDataTable.Rows(x)(17) IsNot Nothing, excelDataTable.Rows(x)(7), strDate) &
                        "', N'" & excelDataTable.Rows(x)(18) &
                        "', '" & IIf(excelDataTable.Rows(x)(19) IsNot Nothing, excelDataTable.Rows(x)(19), strDate) &
                        "', N'" & excelDataTable.Rows(x)(20) &
                        "', '" & IIf(excelDataTable.Rows(x)(21) IsNot Nothing, excelDataTable.Rows(x)(21), strDate) &
                        "', 0, GETDATE(), 0, " & excelDataTable.Rows(x)(22) & ", N'', 1, '" & excelDataTable.Rows(x)(23) & "', GETDATE())"
                    Else
                        boolAdd = False
                        strID = dt.Rows(0)("ID")
                        strSQL = "UPDATE Documents SET [File Date] = '" & IIf(excelDataTable.Rows(x)(1) IsNot Nothing, excelDataTable.Rows(x)(1), strDate) &
                        "', Text1 = N'" & excelDataTable.Rows(x)(2) &
                        "', Date1 = '" & IIf(excelDataTable.Rows(x)(3) IsNot Nothing, excelDataTable.Rows(x)(3), strDate) &
                        "', Text2 ='" & excelDataTable.Rows(x)(4) &
                        "', Date2 = '" & IIf(excelDataTable.Rows(x)(5) IsNot Nothing, excelDataTable.Rows(x)(5), strDate) &
                        "', Text3 ='" & excelDataTable.Rows(x)(6) &
                        "', Date3 = '" & IIf(excelDataTable.Rows(x)(7) IsNot Nothing, excelDataTable.Rows(x)(7), strDate) &
                        "', Text4 ='" & excelDataTable.Rows(x)(8) &
                        "', Date4 = '" & IIf(excelDataTable.Rows(x)(9) IsNot Nothing, excelDataTable.Rows(x)(9), strDate) &
                        "', Text5 ='" & excelDataTable.Rows(x)(10) &
                        "', Date5 = '" & IIf(excelDataTable.Rows(x)(11) IsNot Nothing, excelDataTable.Rows(x)(11), strDate) &
                        "', Text6 ='" & excelDataTable.Rows(x)(12) &
                        "', Date6 = '" & IIf(excelDataTable.Rows(x)(13) IsNot Nothing, excelDataTable.Rows(x)(13), strDate) &
                        "', Text7 ='" & excelDataTable.Rows(x)(14) &
                        "', Date7 = '" & IIf(excelDataTable.Rows(x)(15) IsNot Nothing, excelDataTable.Rows(x)(15), strDate) &
                        "', Text8 ='" & excelDataTable.Rows(x)(16) &
                        "', Date8 = '" & IIf(excelDataTable.Rows(x)(17) IsNot Nothing, excelDataTable.Rows(x)(17), strDate) &
                        "', Text9 ='" & excelDataTable.Rows(x)(18) &
                        "', Date9 = '" & IIf(excelDataTable.Rows(x)(19) IsNot Nothing, excelDataTable.Rows(x)(19), strDate) &
                        "', Text10 ='" & excelDataTable.Rows(x)(20) &
                        "',  Date10 = '" & IIf(excelDataTable.Rows(x)(21) IsNot Nothing, excelDataTable.Rows(x)(21), strDate) &
                        "', [Page Count] =" & excelDataTable.Rows(x)(22) &
                        ", [Created By] = '" & excelDataTable.Rows(x)(23) & "', [Created Date] = GETDATE() " &
                        "WHERE ([Link ID] = " & strLinkID & ") And ([File Name] = N'" & excelDataTable.Rows(x)(0) & "')"
                    End If

                    If funExecuteNoneQuery(strSQL) Then
                        testFile = My.Computer.FileSystem.GetFileInfo(txtFileToUpload.Text)
                        strFolderPath = testFile.DirectoryName
                        strFilePath = strFolderPath & "\" & excelDataTable.Rows(x)(0) & ".pdf"

                        If File.Exists(strFilePath) AndAlso funOCR() Then

                            bytImageData = File.ReadAllBytes(strFilePath)

                            'strSQL = "UPDATE Documents SET [Data Image] = @DataImage, " &
                            '        "[Data Name] = N'" & excelDataTable.Rows(x)(0) &
                            '        "', [Data Type] = N'.pdf'" &
                            '        " WHERE (ID = " & strID & ")"

                            'connectionSQL = New SqlConnection(strConnection)
                            'commandSQL = New SqlCommand(strSQL, connectionSQL)

                            ''We are passing File Name and Image byte data as sql parameters.
                            'commandSQL.Parameters.Add(New SqlParameter("@DataImage", DirectCast(bytImageData, Object)))

                            Try

                                strSQL = "DELETE FROM Attachment WHERE ([Link ID] = " & strID & ") " &
                                    "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
                                    "VALUES (" & strID & ", @DataImage, N'" & excelDataTable.Rows(x)(0) &
                                    "', N'.pdf')"

                                connectionSQL = New SqlConnection(strConnection)
                                commandSQL = New SqlCommand(strSQL, connectionSQL)

                                'We are passing File Name and Image byte data as sql parameters.
                                commandSQL.Parameters.Add(New SqlParameter("@DataImage", DirectCast(bytImageData, Object)))

                                'Execute the Query
                                connectionSQL.Open()
                                commandSQL.ExecuteNonQuery()
                                connectionSQL.Close()
                            Catch ex As Exception
                                connectionSQL.Close()
                                MessageBox.Show(ex.Message, "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End Try
                        Else
                            If boolAdd And excelDataTable.Rows(x)(0) <> "" Then
                                funExecuteNoneQuery("DELETE FROM Documents WHERE (ID = " & strID & ")")
                                strError = strError & excelDataTable.Rows(x)(0) & " file does not exist." & vbCrLf
                            End If
                        End If
                    End If

                    strID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")
                Next
                If strError <> "" Then
                    strFilePath = Application.StartupPath & "\Temp\" & "Error.txt"
                    System.IO.File.Delete(strFilePath)

                    Dim file As StreamWriter
                    file = My.Computer.FileSystem.OpenTextFileWriter(strFilePath, True)
                    file.WriteLine(strError)
                    file.Close()

                    Process.Start(strFilePath)
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            subDataCountLoad()
            MessageBox.Show("Upload Complete!", "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Information)

        End If
        'Me.Cursor = Cursors.Default
        Me.Height = 200
        pnlMain.Enabled = True
        pnlProgress.Visible = False
    End Sub

    Private Function funOCR() As Boolean
        Dim strOCR As String
        'strFilePath

        strOCR = ""
        strSQL = "UPDATE Documents SET Remarks = '" & funReplace(strOCR) & "' WHERE (ID = " & strID & ")"
        If funExecuteNoneQuery(strSQL) Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub cbxDepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxDepartment.SelectedIndexChanged
        strSQL = "SELECT ID FROM Department WHERE (Active = 1) And (Name = N'" & funReplace(cbxDepartment.Text) & "')"

        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            lngComboBoxDepartmentID = dt.Rows(0)("ID")

            strSQL = "SELECT c.Name " &
            "FROM [Assign Subdepartment] AS a INNER JOIN Department AS b ON a.[Department ID] = b.ID " &
            "INNER JOIN Subdepartment AS c ON a.[Subdepartment ID] = c.ID " &
            "WHERE (a.Active = 1) And (b.ID = " & lngComboBoxDepartmentID & ") ORDER BY c.Name"

            dt = funExecuteQuery(strSQL)

            cbxSubdepartment.Items.Clear()
            cbxSubdepartment.Items.Add("Select Subdepartment")
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    cbxSubdepartment.Items.Add(dt.Rows(i)("Name") & "")
                Next
                cbxSubdepartment.SelectedIndex = 0
            End If
        End If
    End Sub

    Private Sub cbxSubdepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSubdepartment.SelectedIndexChanged
        strSQL = "SELECT a.[Link ID], b.ID, b.Code, c.Confidential FROM [Assign Subdepartment] AS a INNER JOIN Subdepartment AS b ON a.[Subdepartment ID] = b.ID " &
            "INNER JOIN [Document Access] AS c ON a.[Link ID] = c.[Link ID]" &
        "WHERE (a.Active = 1) AND (a.[Department ID] = " & lngComboBoxDepartmentID & ") And " &
        "(b.Name = N'" & funReplace(cbxSubdepartment.Text) & "')"

        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            strLinkID = dt.Rows(0)("Link ID")
            lngComboBoxSubdepartmentID = dt.Rows(0)("ID")
        End If
    End Sub
End Class