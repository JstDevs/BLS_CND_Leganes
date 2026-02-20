Public Class ComboBoxHelper
    Private Shared strSQL As String
    Private Shared dt As New DataTable
    Public Shared Sub FillComboBox(ByRef combobox As ComboBox, columnName As String, tableName As String)
        strSQL = "
                 Select [" & columnName & "]
                 From [" & tableName & "]
                 "
        dt = funExecuteQuery(strSQL)
        If dt.Rows.Count > -1 Then
            For Each row As DataRow In dt.Rows
                combobox.Items.Add(row(columnName).ToString())
            Next
        End If
    End Sub
    Public Shared Sub FillComboBoxDistinct(ByRef combobox As ComboBox, columnName As String, tableName As String)
        strSQL = "
                 Select DISTINCT [" & columnName & "]
                 From [" & tableName & "]
                 "
        dt = funExecuteQuery(strSQL)
        If dt.Rows.Count > -1 Then
            For Each row As DataRow In dt.Rows
                combobox.Items.Add(row(columnName).ToString())
            Next
        End If
    End Sub
    Public Shared Sub FillComboBoxByQuery(ByRef combobox As ComboBox, query As String, columnName As String, tableName As String)
        strSQL = "
                 Select " & query & " [" & columnName & "]
                 From " & tableName & "
                 "
        dt = funExecuteQuery(strSQL)
        If dt.Rows.Count > -1 Then
            For Each row As DataRow In dt.Rows
                combobox.Items.Add(row(columnName).ToString())
            Next
        End If
    End Sub
    Public Shared Sub FillComboBox_WithCondition(ByRef combobox As ComboBox, query As String, columnName As String, tableName As String, strCondition As String)
        combobox.Items.Clear()
        strSQL = "
                 Select " & query & " [" & columnName & "]
                 From " & tableName & "
                 " & strCondition & "
                 "
        dt = funExecuteQuery(strSQL)
        If Not dt Is Nothing Then
            If dt.Rows.Count > -1 Then
                For Each row As DataRow In dt.Rows
                    combobox.Items.Add(row(columnName).ToString())
                Next
            End If
        End If
    End Sub
    Public Shared Sub FillComboBox_FullName(ByRef combobox As ComboBox, FirstName As String, MiddleName As String, LastName As String, tableName As String, placeHolder As String)
        strSQL = "
                 Select [" & LastName & "]+', '+[" & FirstName & "]+', '+[" & MiddleName & "] As [Full Name]
                 From " & tableName & "
                 "
        dt = funExecuteQuery(strSQL)
        If dt.Rows.Count > -1 Then
            For Each row As DataRow In dt.Rows
                combobox.Items.Add(row("Full Name").ToString())
            Next
            combobox.Text = "Select " & placeHolder & "..."
        End If
    End Sub
    Public Shared Sub FillToolStripComboBox(ByRef combobox As ToolStripComboBox, columnName As String, tableName As String)
        strSQL = "
                 Select [" & columnName & "]
                 From [" & tableName & "]
                 "
        dt = funExecuteQuery(strSQL)
        If dt.Rows.Count > -1 Then
            For Each row As DataRow In dt.Rows
                combobox.Items.Add(row(columnName).ToString())
            Next
        End If
    End Sub
End Class
