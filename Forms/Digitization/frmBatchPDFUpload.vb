Imports System
Imports GemBox.Pdf
Imports GemBox.Pdf.Content

Public Class frmBatchPDFUpload

    'Private Sub frmBatchPDFUpload_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '    If using the Professional version, put your serial key below.
    '    ComponentInfo.SetLicense("FREE-LIMITED-KEY")

    '        Dim pageIndex = 0
    '        Dim areaLeft As Double = 400, areaRight As Double = 650, areaTop As Double = 720, areaBottom As Double = 670

    '        Using document = PdfDocument.Load("D:\Applications\VS 2019\BLS International Digitization System\Documents\OCR.pdf")

    '            Retrieve first page object.
    '        Dim page = document.Pages(pageIndex)

    '            Retrieve Text content elements that are inside specified area on the first page.
    '        Dim contentEnumerator = page.Content.Elements.All(page.Transform).GetEnumerator()
    '            While contentEnumerator.MoveNext()

    '                If contentEnumerator.Current.ElementType = PdfContentElementType.Text Then

    '                    Dim textElement = CType(contentEnumerator.Current, PdfTextContent)

    '                    Dim bounds = textElement.Bounds

    '                    contentEnumerator.Transform.Transform(bounds)

    '                    If bounds.Left > areaLeft AndAlso bounds.Right < areaRight AndAlso
    '                    bounds.Bottom > areaBottom AndAlso bounds.Top < areaTop Then

    '                        Console.Write(textElement.ToString()) TextBox1.Text & vbCrLf & 
    '                    TextBox1.Text = textElement.ToString()
    '                    End If
    '                End If
    '            End While
    '        End Using
    'End Sub

End Class