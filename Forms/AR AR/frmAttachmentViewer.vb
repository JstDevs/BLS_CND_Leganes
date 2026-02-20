Public Class frmAttachmentViewer
    Private tempFilePath As String
    Public Sub LoadAttachment(fileData As Byte(), fileType As String, fileName As String)
        Try
            tempFilePath = IO.Path.Combine(IO.Path.GetTempPath(), fileName)

            IO.File.WriteAllBytes(tempFilePath, fileData)

            Select Case fileType
                Case "pdf"
                    AxAcroPDF1.LoadFile(tempFilePath)
                    AxAcroPDF1.setView("Fit")
                    AxAcroPDF1.Visible = True
                    PictureBox1.Visible = False

                Case "jpg", "jpeg", "png", "bmp", "gif"
                    Using ms As New IO.MemoryStream(fileData)
                        PictureBox1.Image = Image.FromStream(ms)
                    End Using

                    PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
                    PictureBox1.Visible = True
                    AxAcroPDF1.Visible = False

                Case Else
                    MessageBox.Show("Unsupported file format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Select

        Catch ex As Exception
            MessageBox.Show("Error loading file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmAttachmentViewer_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            If PictureBox1.Image IsNot Nothing Then
                PictureBox1.Image.Dispose()
            End If

            Try
                AxAcroPDF1.src = ""
            Catch
            End Try

            ' Delete temp file
            If Not String.IsNullOrEmpty(tempFilePath) AndAlso IO.File.Exists(tempFilePath) Then
                IO.File.Delete(tempFilePath)
            End If

        Catch
        End Try
    End Sub

End Class
