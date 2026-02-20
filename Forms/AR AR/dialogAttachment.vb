Imports System.IO
Imports System.Runtime.InteropServices.ComTypes
Imports System.Windows.Documents
Imports AxAcroPDFLib

Public Class dialogAttachment
    Dim strSQL As String
    Dim dt As DataTable
    Dim strTable As String = "Transaction Table"
    Public condition, strForm, strType, varLinked As String
    Dim dtAttachments As DataTable
    Private Sub dialogAttachment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Select Case strForm
            Case "Disbursement"
                dgPublicAttachment.DataSource = frmDisbursementVoucher.dtAttachmentsDV
                dtAttachments = frmDisbursementVoucher.dtAttachmentsDV
            Case "Check"

            Case "GeneralOR"
                dgPublicAttachment.DataSource = frmGeneralOR.dtAttachmentsDV
                dtAttachments = frmGeneralOR.dtAttachmentsDV

            Case "BurialOR"
                dgPublicAttachment.DataSource = frmBurialOR.dtAttachmentsDV
                dtAttachments = frmBurialOR.dtAttachmentsDV

            Case "MarriageOR"
                dgPublicAttachment.DataSource = frmMarriageOR.dtAttachmentsDV
                dtAttachments = frmMarriageOR.dtAttachmentsDV



        End Select

        If dtAttachments Is Nothing OrElse dtAttachments.Rows.Count = 0 Then
            LoadBlankPDF()
        End If


        subClick()
        dgPublicAttachment.ForeColor = Color.Black
    End Sub
    Private Sub LoadBlankPDF()
        Try
            Dim blankPdfPath As String = Path.Combine(Path.GetTempPath(), "blankpdf.pdf")


            AxAcroPDF2.Visible = False
            AxAcroPDF2.src = ""
            AxAcroPDF2.Refresh()
            System.Threading.Thread.Sleep(300)

            AxAcroPDF2.LoadFile(blankPdfPath)
            AxAcroPDF2.Visible = True
        Catch ex As Exception
            MessageBox.Show("Error loading blank PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnAttachFile.Click
        Select Case strForm
            Case "Check"
                Using ofd As New OpenFileDialog
                    ofd.Filter = "All Files (*.*)|*.*"
                    ofd.Multiselect = False

                    If ofd.ShowDialog() = DialogResult.OK Then
                        Try
                            Dim filePath As String = ofd.FileName
                            Dim fileName As String = Path.GetFileName(filePath)
                            Dim fileType As String = Path.GetExtension(filePath).TrimStart(".")
                            Dim fileData As Byte() = File.ReadAllBytes(filePath)

                            dtAttachments.Rows.Add(fileData, fileName, fileType)


                        Catch ex As Exception
                            MessageBox.Show("Error attaching file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try
                    End If
                End Using

            Case "Disbursement"
                Using ofd As New OpenFileDialog
                    ofd.Filter = "All Files (*.*)|*.*"
                    ofd.Multiselect = False

                    If ofd.ShowDialog() = DialogResult.OK Then
                        Try
                            Dim filePath As String = ofd.FileName
                            Dim fileName As String = Path.GetFileName(filePath)
                            Dim fileType As String = Path.GetExtension(filePath).TrimStart(".")
                            Dim fileData As Byte() = File.ReadAllBytes(filePath)

                            dtAttachments.Rows.Add(fileData, fileName, fileType)

                        Catch ex As Exception
                            MessageBox.Show("Error attaching file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try
                    End If
                End Using
            Case "GeneralOR"
                Using ofd As New OpenFileDialog
                    ofd.Filter = "All Files (*.*)|*.*"
                    ofd.Multiselect = False

                    If ofd.ShowDialog() = DialogResult.OK Then
                        Try
                            Dim filePath As String = ofd.FileName
                            Dim fileName As String = Path.GetFileName(filePath)
                            Dim fileType As String = Path.GetExtension(filePath).TrimStart(".")
                            Dim fileData As Byte() = File.ReadAllBytes(filePath)

                            dtAttachments.Rows.Add(fileData, fileName, fileType)

                        Catch ex As Exception
                            MessageBox.Show("Error attaching file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try
                    End If
                End Using
            Case "BurialOR"
                Using ofd As New OpenFileDialog
                    ofd.Filter = "All Files (*.*)|*.*"
                    ofd.Multiselect = False

                    If ofd.ShowDialog() = DialogResult.OK Then
                        Try
                            Dim filePath As String = ofd.FileName
                            Dim fileName As String = Path.GetFileName(filePath)
                            Dim fileType As String = Path.GetExtension(filePath).TrimStart(".")
                            Dim fileData As Byte() = File.ReadAllBytes(filePath)

                            dtAttachments.Rows.Add(fileData, fileName, fileType)


                        Catch ex As Exception
                            MessageBox.Show("Error attaching file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try
                    End If
                End Using
            Case "MarriageOR"
                Using ofd As New OpenFileDialog
                    ofd.Filter = "All Files (*.*)|*.*"
                    ofd.Multiselect = False

                    If ofd.ShowDialog() = DialogResult.OK Then
                        Try
                            Dim filePath As String = ofd.FileName
                            Dim fileName As String = Path.GetFileName(filePath)
                            Dim fileType As String = Path.GetExtension(filePath).TrimStart(".")
                            Dim fileData As Byte() = File.ReadAllBytes(filePath)

                            dtAttachments.Rows.Add(fileData, fileName, fileType)


                        Catch ex As Exception
                            MessageBox.Show("Error attaching file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End Try
                    End If
                End Using
        End Select


    End Sub
    Private Sub btnRemoveFile_Click(sender As Object, e As EventArgs) Handles btnRemoveFile.Click
        Select Case strForm
            Case "Check"

                If dgPublicAttachment.SelectedRows.Count > 0 Then
                    For Each row As DataGridViewRow In dgPublicAttachment.SelectedRows
                        dtAttachments.Rows.RemoveAt(row.Index)
                    Next
                Else
                    MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

                dgPublicAttachment.DataSource = dtAttachments
            Case "Disbursement"
                If dgPublicAttachment.SelectedRows.Count > 0 Then
                    For Each row As DataGridViewRow In dgPublicAttachment.SelectedRows
                        frmDisbursementVoucher.dtAttachmentsDV.Rows.RemoveAt(row.Index)
                    Next
                Else
                    MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

                dgPublicAttachment.DataSource = frmDisbursementVoucher.dtAttachmentsDV
            Case "GeneralOR"
                If dgPublicAttachment.SelectedRows.Count > 0 Then
                    For Each row As DataGridViewRow In dgPublicAttachment.SelectedRows
                        frmGeneralOR.dtAttachmentsDV.Rows.RemoveAt(row.Index)
                    Next
                Else
                    MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

                dgPublicAttachment.DataSource = frmGeneralOR.dtAttachmentsDV
            Case "BurialOR"
                If dgPublicAttachment.SelectedRows.Count > 0 Then
                    For Each row As DataGridViewRow In dgPublicAttachment.SelectedRows
                        frmBurialOR.dtAttachmentsDV.Rows.RemoveAt(row.Index)
                    Next
                Else
                    MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

                dgPublicAttachment.DataSource = frmBurialOR.dtAttachmentsDV
            Case "MarriageOR"
                If dgPublicAttachment.SelectedRows.Count > 0 Then
                    For Each row As DataGridViewRow In dgPublicAttachment.SelectedRows
                        frmMarriageOR.dtAttachmentsDV.Rows.RemoveAt(row.Index)
                    Next
                Else
                    MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

                dgPublicAttachment.DataSource = frmMarriageOR.dtAttachmentsDV
        End Select

    End Sub
    Private Sub btnDownloadFile_Click(sender As Object, e As EventArgs) Handles btnDownloadFile.Click
        If dgPublicAttachment.SelectedRows.Count = 1 Then
            Try
                Dim row As DataGridViewRow = dgPublicAttachment.SelectedRows(0)
                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
                Dim fileName As String = row.Cells("Data Name").Value.ToString()
                Dim fileType As String = row.Cells("Data Type").Value.ToString()

                Using sfd As New SaveFileDialog()
                    sfd.FileName = fileName
                    sfd.Filter = $"{fileType.ToUpper()} Files|*.{fileType}|All Files|*.*"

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
    Private Sub DisplayDefault()
        AxAcroPDF2.Visible = False
        PictureBox1.Visible = False

        MessageBox.Show("This file type is not supported for preview.", "Unsupported File Type", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Private Sub DisplayImage(fileData As Byte())
        Try
            Using ms As New MemoryStream(fileData)
                PictureBox1.Image = Image.FromStream(ms)
            End Using

            PictureBox1.Visible = True
            AxAcroPDF2.Visible = False
        Catch ex As Exception
            MessageBox.Show("Error displaying image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgvAttachment_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgPublicAttachment.DataError
        e.ThrowException = False

    End Sub



    Private Sub DisplayPDF(fileData As Byte(), fileName As String)
        Try




            Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), fileName)
            File.WriteAllBytes(tempFilePath, fileData)

            AxAcroPDF2.Visible = True
            System.Threading.Thread.Sleep(300)
            AxAcroPDF2.LoadFile(tempFilePath)
            AxAcroPDF2.Refresh()
            PictureBox1.Visible = False
        Catch ex As Exception
            MessageBox.Show("Error displaying PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgPublicAttachment.CurrentCellChanged
        subClick()
    End Sub

    Private Sub subClick()
        If Not dgPublicAttachment.CurrentCell Is Nothing Then

            Try
                Dim rowIndex As Integer = dgPublicAttachment.CurrentCell.RowIndex

                If rowIndex >= 0 And rowIndex < dgPublicAttachment.Rows.Count Then
                    Dim row As DataGridViewRow = dgPublicAttachment.Rows(rowIndex)

                    Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
                    Dim fileName As String = row.Cells("Data Name").Value.ToString()
                    Dim fileType As String = row.Cells("Data Type").Value.ToString().ToLower()

                    Select Case fileType
                        Case "pdf"
                            DisplayPDF(fileData, fileName)
                        Case "jpg", "jpeg", "png", "bmp", "gif"
                            DisplayImage(fileData)
                        Case Else
                            DisplayDefault()
                    End Select
                End If

            Catch ex As Exception
                MessageBox.Show("Error displaying attachment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            AxAcroPDF2.Visible = False
            PictureBox1.Visible = False
        End If

    End Sub

    Private Sub btnAttachment_Click(sender As Object, e As EventArgs) Handles btnAttachment.Click
        Close()
    End Sub

    Public Sub dgAttachmentListPopulate()

        Dim strSQLAttachment As String = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & If(String.IsNullOrEmpty(varLinked), "1", varLinked) & ""

        dtAttachments = funExecuteQuery(strSQLAttachment)

        dgPublicAttachment.DataSource = dtAttachments

    End Sub
    Public Sub dgTransferAttachmenttoForm()

        Select Case strForm
            Case "Check"
                frmCheque.dtAttachmentCheck = dtAttachments

            Case "Disbursement"
                frmDisbursementVoucher.dtAttachmentsDV = dtAttachments

            Case "GeneralOR"
                frmGeneralOR.dtAttachmentsDV = dtAttachments

            Case "BurialOR"
                frmBurialOR.dtAttachmentsDV = dtAttachments

            Case "MarriageOR"
                frmMarriageOR.dtAttachmentsDV = dtAttachments



        End Select

    End Sub
    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        dgTransferAttachmenttoForm()
    End Sub
End Class