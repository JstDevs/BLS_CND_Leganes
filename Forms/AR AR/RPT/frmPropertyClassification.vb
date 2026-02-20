Imports System.Data.SqlClient
Imports System.Text
Imports System.Windows.Documents

Public Class frmPropertyClassification
    Private strSQL, Navigation_Status As String
    Private dt As DataTable
    Private dtClassification As DataTable
    Private dtSubClassification As DataTable
    Private editedCells As New Dictionary(Of DataGridViewCell, Object)
    Dim lngAccessID As Long = 47
    Private Sub frmPropertyClassification_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBoxHelper.FillComboBox(cbxGeneralRevision, "General Revision Date(Year)", "General Revision")
        cbxGeneralRevision.Text = funGetServerDateTime().ToString("yyyy")
        load_dgvClassification()
        load_dgvSubClassification()
        SubChangeShowedBtn("Default")
        dgvClassification.ForeColor = Color.Black
        dgvSubClassification.ForeColor = Color.Black











    End Sub
    'Private Sub DataGridView1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSubClassification.CellValueChanged
    '    Dim cell As DataGridViewCell = dgvSubClassification(e.ColumnIndex, e.RowIndex)

    '    ' Check if it's not a new row
    '    If Not dgvSubClassification.Rows(e.RowIndex).IsNewRow Then
    '        ' Store the original value for comparison
    '        If Not editedCells.ContainsKey(cell) Then
    '            editedCells(cell) = cell.Value
    '        End If
    '    End If
    'End Sub
    'Private Sub SaveData()
    '    Dim queryInsert As String = "INSERT INTO [Property Classifications]
    '                                             ([General Revision Year],
    '                                             Classification,
    '                                             [Created by],
    '                                             [Created Date],
    '                                             Active,
    '                                             [Using Status]) 
    '                                     VALUES (@GeneralRevisionYear
    '                                             @Classification,
    '                                             @Createdby,
    '                                             @CreatedDate,
    '                                             @Active,
    '                                             @UsingStatus)"
    '    Dim queryUpdate As String = "UPDATE YourTable SET Col1 = @Col1 WHERE ID = @ID"

    '    Using connection As New SqlConnection(strConnection)
    '        connection.Open()

    '        For Each row As DataGridViewRow In dgvSubClassification.Rows
    '            ' Check if it's a new row (assuming ID is the primary key)
    '            If row.Cells("ID").Value Is Nothing OrElse row.Cells("ID").Value.ToString() = "" Then
    '                ' It's a new row, perform an insert
    '                Using cmd As New SqlCommand(queryInsert, connection)
    '                    cmd.Parameters.AddWithValue("@GeneralRevisionYear", row.Cells("General Revision Year").Value)
    '                    cmd.Parameters.AddWithValue("@Classification", row.Cells("Classification").Value)
    '                    cmd.Parameters.AddWithValue("@Classification", row.Cells("Created by").Value)
    '                    cmd.Parameters.AddWithValue("@Classification", row.Cells("Created Date").Value)
    '                    cmd.Parameters.AddWithValue("@Classification", row.Cells("Active").Value)
    '                    cmd.Parameters.AddWithValue("@Classification", row.Cells("Using Status").Value)
    '                    cmd.ExecuteNonQuery()
    '                End Using
    '            Else
    '                ' It's an existing row, check if any cells were edited
    '                For Each cell In editedCells.Keys
    '                    If cell.RowIndex = row.Index Then
    '                        ' Update only the edited cell
    '                        Using cmd As New SqlCommand(queryUpdate, connection)
    '                            cmd.Parameters.AddWithValue("@Col1", row.Cells("Col1").Value)
    '                            cmd.Parameters.AddWithValue("@ID", row.Cells("ID").Value)
    '                            cmd.ExecuteNonQuery()
    '                        End Using
    '                    End If
    '                Next
    '            End If
    '        Next
    '    End Using
    'End Sub
    Private Sub load_dgvClassification()
        strSQL = "
                     SELECT DISTINCT 
                        [General Revision Year],
                        Classification
                     FROM [Property Classifications] 
                     WHERE [General Revision Year] = " & cbxGeneralRevision.Text & "
                 "
        dtClassification = funExecuteQuery(strSQL)
        dgvClassification.DataSource = dtClassification
    End Sub
    Private Sub load_dgvSubClassification()
        strSQL = "
                     SELECT 
                        [General Revision Year],
                        SubClassification
                     FROM [Property Classifications]
                     WHERE Classification = '" & dgvClassification.SelectedRows(0).Cells("Classification").Value & "' and [General Revision Year] = " & cbxGeneralRevision.Text & "
                 "
        dtSubClassification = funExecuteQuery(strSQL)
        If Not dgvSubClassification.Columns.Count > 0 Then
            dgvSubClassification.Columns.Add("Sub Classificaiton", "Sub Classification")
        End If
        dgvSubClassification.Rows.Clear()
        If Not dtSubClassification Is Nothing Then
            For i = 0 To dtSubClassification.Rows.Count - 1
                dgvSubClassification.Rows.Add(dtSubClassification(i)(1))
            Next
        End If
    End Sub

    Private Sub ClearFields()
        txtClassification.Text = ""
        txtSubClassification.Text = ""
        dgvSubClassification.Rows.Clear()
    End Sub
    Private Sub SubChangeShowedBtn(Show As String)
        Navigation_Status = Show
        Select Case Show
            Case "Default"
                SubTriggerBtn(True, False, False, False, False, True, False, True)
            Case "Default2"
                SubTriggerBtn(True, True, False, False, False, True, False, True)
            Case "Editing"
                SubTriggerBtn(False, False, False, True, True, False, True, True)
            Case "Adding"
                SubTriggerBtn(False, False, False, True, True, False, True, True)
        End Select
    End Sub
    Private Sub SubTriggerBtn(Add As Boolean, Edit As Boolean, Delete As Boolean, Save As Boolean, Cancel As Boolean, Classification As Boolean, Inputs As Boolean, GR As Boolean)
        btnAddClassificaiton.Enabled = Add
        btnEditClassification.Enabled = Edit
        btnDeleteCLassification.Enabled = Delete
        btnSaveClassification.Enabled = Save
        btnCancelClassification.Enabled = Cancel
        dgvClassification.Enabled = Classification
        cbxGeneralRevision.Enabled = GR
        txtClassification.Enabled = Inputs
        txtSubClassification.Enabled = Inputs
        btnAddSubClassification.Enabled = Inputs
        btnRemoveSubClassification.Enabled = Inputs
        dgvSubClassification.Enabled = Inputs
    End Sub

    Private Sub btnAddClassificaiton_Click(sender As Object, e As EventArgs) Handles btnAddClassificaiton.Click
        If funAccess(lngAccessID, "[Add]") Then
            SubChangeShowedBtn("Adding")
            ClearFields()

            dgvClassification.ClearSelection()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub
    Private Sub btnEditClassification_Click(sender As Object, e As EventArgs) Handles btnEditClassification.Click
        If funAccess(lngAccessID, "Edit") Then
            SubChangeShowedBtn("Editing")
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        End If
    End Sub
    Private Sub btnDeleteCLassification_Click(sender As Object, e As EventArgs) Handles btnDeleteCLassification.Click
        SubChangeShowedBtn("Default")
    End Sub

    Private Sub btnAddSubClassification_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnCancelClassification_Click(sender As Object, e As EventArgs) Handles btnCancelClassification.Click
        SubChangeShowedBtn("Default")
    End Sub

    Private Sub btnAddSubClassification_Click_1(sender As Object, e As EventArgs) Handles btnAddSubClassification.Click
        dgvSubClassification.Rows.Add(txtSubClassification.Text)
        txtSubClassification.Text = ""
        txtSubClassification.Focus()
    End Sub



    Private Sub btnRemoveSubClassification_Click(sender As Object, e As EventArgs) Handles btnRemoveSubClassification.Click
        If dgvSubClassification.SelectedRows.Count > 0 Then
            ' Loop through selected rows and remove them
            For Each row As DataGridViewRow In dgvSubClassification.SelectedRows
                If Not row.IsNewRow Then
                    dgvSubClassification.Rows.Remove(row)
                End If
            Next
        Else
            MessageBox.Show("Please select a row to delete.")
        End If
    End Sub

    Private Sub dgvClassification_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClassification.CellClick
        SubChangeShowedBtn("Default2")
        txtClassification.Text = dgvClassification.SelectedRows(0).Cells("Classification").Value
        dgvSubClassification.Rows.Clear()
        load_dgvSubClassification()

    End Sub

    Private Sub txtSubClassification_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSubClassification.KeyDown
        If e.KeyCode = Keys.Enter Then
            ' Display the content of the TextBox in a MessageBox

            dgvSubClassification.Rows.Add(txtSubClassification.Text)
            txtSubClassification.Text = ""
            txtSubClassification.Focus()

            ' Optionally, prevent the "ding" sound by suppressing the key event
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub btnSaveClassification_Click(sender As Object, e As EventArgs) Handles btnSaveClassification.Click
        Dim transactionLog As New StringBuilder()
        Dim CurrentDate As Date = funGetServerDateTime()
        strSQL = "SELECT Classification FROM [Property Classifications] WHERE Classification = '" & txtClassification.Text & "'"
        If dt Is Nothing Then
            dt = funExecuteQuery(strSQL)
        ElseIf dt.Rows.Count > -1 Then
            dt.Rows.Clear()
            dt = funExecuteQuery(strSQL)
        Else
            dt.Rows.Clear()
        End If


        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

                Try

                    If dt.Rows.Count > 0 Then
                        Select Case Navigation_Status
                            Case "Adding"
                                Dim DeleteCommand As String = "DELETE FROM [Property Classifications] WHERE Classification = @Classification and [General Revision Year] = @GeneralRevisionYear"

                                Dim deleteParameters As SqlParameter() = {
                                                                            New SqlParameter("@Classification", txtClassification.Text),
                                                                            New SqlParameter("@GeneralRevisionYear", cbxGeneralRevision.Text)}
                                If Not funExecuteNoneQueryTransaction(DeleteCommand, deleteParameters, transaction) Then
                                    Throw New Exception("Failed to delete from [Property Classifications] table.") ' Corrected error message
                                End If
                            Case "Editing"
                                Dim DeleteCommand As String = "DELETE FROM [Property Classifications] WHERE Classification = @Classification and [General Revision Year] = @GeneralRevisionYear"

                                Dim deleteParameters As SqlParameter() = {
                                                                            New SqlParameter("@Classification", dgvClassification.SelectedRows(0).Cells("Classification").Value),
                                                                            New SqlParameter("@GeneralRevisionYear", cbxGeneralRevision.Text)}
                                If Not funExecuteNoneQueryTransaction(DeleteCommand, deleteParameters, transaction) Then
                                    Throw New Exception("Failed to delete from [Property Classifications] table.") ' Corrected error message
                                End If
                        End Select

                        ' SQL parameters


                        ' Execute the delete command

                    End If
                    For i = 0 To dgvSubClassification.Rows.Count - 2
                        Dim a As String = dgvSubClassification.Rows(i).Cells(0).Value
                        Dim apArInsertCommand As String = "INSERT INTO [Property Classifications]
                                                                      ([General Revision Year],
                                                                      Classification,
                                                                      SubClassification,
                                                                      [Created by],
                                                                      [Created Date],
                                                                      Active,
                                                                      [Using Status])  
                                                               VALUES (@GeneralRevision,
                                                                       @Classification,
                                                                       @SubClassification,
                                                                       @Createdby,
                                                                       @CreatedDate,
                                                                       @Active,
                                                                       @UsingStatus)"
                        Dim apArParameters As SqlParameter() = {
                                     New SqlParameter("@GeneralRevision", cbxGeneralRevision.Text),
                                     New SqlParameter("@Classification", txtClassification.Text),
                                     New SqlParameter("@SubClassification", dgvSubClassification.Rows(i).Cells(0).Value),
                                     New SqlParameter("@Createdby", strUser),
                                     New SqlParameter("@CreatedDate", CurrentDate),
                                     New SqlParameter("@Active", 1),
                                     New SqlParameter("@UsingStatus", 0)}
                        transactionLog.AppendLine("Executing INSERT INTO " & "[Property Classifications]")
                        For Each param As SqlParameter In apArParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(apArInsertCommand, apArParameters, transaction) Then
                            Throw New Exception("Failed to insert into [Transaction Table] table.")
                        End If
                            Next


                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    connectionSQL.Close()
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString(), "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
        End Try




        load_dgvClassification()
        load_dgvSubClassification()
        SubChangeShowedBtn("Default")



    End Sub




End Class