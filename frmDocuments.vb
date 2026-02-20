Imports System.Data.SqlClient
Imports System.IO

Public Class frmDocuments

    'Dim connection As SqlConnection
    'Dim command As SqlCommand
    'Dim adapter As New SqlDataAdapter
    'Dim dv As DataView

    Dim strSQL As String
    Dim dt As DataTable
    Dim ctr As Long
    Public Shared SEEDID As String

    Private Sub subFrmLoad()
        'cbxCategory.SelectedIndex = 0
        'txtDescription.Text = ""
        'txtFileToUpload.Text = ""
    End Sub

    Private Sub frmDocuments_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class