Imports System.Data.SqlClient
Imports System.Windows.Documents

Public Class frmApprovalMatrix


    Dim lngAccessID As Long = 4

    Dim intVersion As Integer
    Dim strSQL, strLinkID, strSQLParamValues As String
    Dim lngDataGridIndex, lngComboBoxDocumentTypeID As Long
    Dim dt, dtLineItem As DataTable
    Dim boolAdd, boolDataGridViewCellClick, boolExecuteNoneQuery, boolCbxDocumentTypeTextChange As Boolean
    Dim columnMappingDocumentType, columnMappingPosition, columnMappingEmployee As New Dictionary(Of String, String)

    Private Sub frmApprovalMatrix_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0

        SetPanelBackgroundImages()

        If Me.ClientSize.Width > 100 Then
            ' Set the width of both GroupBoxes to 50% of the form's width
            gbxList.Width = Me.ClientSize.Width / 2
            gbxDetails.Width = Me.ClientSize.Width / 2

            ' Optionally, you can position the GroupBoxes next to each other
            gbxDetails.Left = gbxList.Right ' Position the second GroupBox after the first one
        End If

        Try
            dtLineItem = New DataTable()
            dtLineItem.Columns.Add("Position or Employee", GetType(String))
            dtLineItem.Columns.Add("Approver", GetType(String))
            dtLineItem.Columns.Add("Amount From", GetType(Decimal))
            dtLineItem.Columns.Add("Amount To", GetType(Decimal))
            dgvLineItem.DataSource = dtLineItem
            subDgvLineItemArrangeGrid()

            rbtnPosition.Enabled = True
            cbxEmployee.Enabled = False

            txtSearch.Text = ""
            subFormLoad()
            txtSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        dgvLineItem.ForeColor = Color.Black
        dgvList.ForeColor = Color.Black
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If gbxDetails IsNot Nothing Then
            gbxDetails.BackgroundImage = resourcesManager.activeBackground
            gbxDetails.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If gbxList IsNot Nothing Then
            gbxList.BackgroundImage = resourcesManager.activeBackground
            gbxList.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If Panel2 IsNot Nothing Then
            Panel2.BackgroundImage = resourcesManager.activeBackground
            Panel2.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Private Sub subFormLoad()
        dtLineItem.Rows.Clear()
        subClearFields()
        subComboBoxLoad()
        gbxList.Enabled = True
        gbxDetails.Enabled = False
        subDataGridViewLoad(funReplace(txtSearch.Text))
        subArrangeGrid()
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subDataGridViewLoad(ByVal search_param As String)
        strSQL = "SELECT a.ID, a.[Link ID], a.version, b.Code + ' - ' + FORMAT(a.Version, '000') AS Versions, b.Code + ' - ' + b.Name AS [Document Type], a.[Sequence Level], a.[All or Majority], a.[Number of Approver] " &
        "FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE (a.Active = 1) And ((a.[Sequence Level] Like N'%" & search_param & "%') OR (b.Code + ' - ' + b.Name LIKE N'%" & search_param & "%')) ORDER BY [Document Type ID], Version, [Sequence Level]"
        dt = funExecuteQuery(strSQL)

        boolDataGridViewCellClick = False
        dgvList.DataSource = dt
        boolDataGridViewCellClick = True

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If

        subDataGridViewCellClick()

        If Not dgvList.CurrentCell Is Nothing AndAlso lngDataGridIndex < dt.Rows.Count Then
            dgvList.CurrentCell = dgvList.Rows(lngDataGridIndex).Cells(3)
        End If
    End Sub

    Private Sub subArrangeGrid()
        With dgvList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("Version").Visible = False
            .Columns("Versions").Width = 125
            .Columns("Document Type").Width = 250
            .Columns("Sequence Level").Width = 150
            .Columns("All or Majority").Width = 150
            .Columns("Number of Approver").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .DefaultCellStyle.Font = New Font("Microsoft Sans Serif", 9)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Microsoft Sans Serif", 9, FontStyle.Bold)
        End With
    End Sub

    Private Sub subDataGridViewCellClick()
        If dgvList.CurrentCell IsNot Nothing Then
            Dim varAmountFrom As Decimal
            Dim varAmountTo As Decimal
            cbxDocumentType.Text = dgvList.Item("Document Type", dgvList.CurrentRow.Index).Value
            If dgvList.Item("All or Majority", dgvList.CurrentRow.Index).Value = "All" Then
                rbtnAll.Checked = True
            Else
                rbtnMajority.Checked = True
            End If
            cbxNumberOfApprover.Text = dgvList.Item("Number of Approver", dgvList.CurrentRow.Index).Value

            strSQL = "SELECT [Position or Employee], " &
                    "Case [Position Or Employee] WHEN 'Position' THEN " &
                    "(SELECT Name FROM Position WHERE (ID = a.[Position or Employee ID])) ELSE " &
                    "(SELECT [First Name] + ' ' + [Middle Name] + ' ' + [Last Name] FROM Employee WHERE (ID = a.[Position or Employee ID])) END AS Approver, " &
                    "[Amount From], " &
                    "[Amount To] " &
                    "FROM Approvers AS a WHERE ([Approval Version] = " & dgvList.Item("Version", dgvList.CurrentRow.Index).Value &
                    ") AND (a.[Link ID] = " & dgvList.Item("Link ID", dgvList.CurrentRow.Index).Value & ")"
            dtLineItem = funExecuteQuery(strSQL)
            boolCbxDocumentTypeTextChange = False
            dgvLineItem.DataSource = dtLineItem
            boolCbxDocumentTypeTextChange = True
            varAmountFrom = dgvLineItem.Item("Amount From", dgvLineItem.CurrentRow.Index).Value & ""
            txtAmountFrom.Text = varAmountFrom.ToString("N2")
            varAmountTo = dgvLineItem.Item("Amount To", dgvLineItem.CurrentRow.Index).Value
            txtAmountTo.Text = varAmountTo.ToString("N2")
            subCbxDocumentTypeLoad()
        End If
    End Sub

    Private Sub subDgvLineItemArrangeGrid()
        With dgvLineItem

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            '.Columns("Sequence Level").Width = 150
            .Columns("Position or Employee").Width = 150
            '.Columns("Position or Employee ID").Visible = True
            .Columns("Approver").Width = 150
            .Columns("Amount From").Width = 150
            .Columns("Amount To").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .DefaultCellStyle.Font = New Font("Microsoft Sans Serif", 9)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Microsoft Sans Serif", 9, FontStyle.Bold)
        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            cbxDocumentType.Enabled = True
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            subCbxDocumentTypeLoad()
            gbxList.Enabled = False
            gbxDetails.Enabled = True
            subClearFields()
            cbxDocumentType.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then

            boolAdd = False
            lngDataGridIndex = dgvList.CurrentCell.RowIndex

            If dgvList.Item("Version", dgvList.CurrentRow.Index).Value <> intVersion Then
                MessageBox.Show("Only latest versions are editable.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            subButtonEnable(False, False, False, True, True)
            subCbxDocumentTypeLoad()
            'cbxSequenceLevel.Text = dgvLineItem.Item("Amount From", dgvLineItem.CurrentRow.Index).Value
            gbxList.Enabled = False
            gbxDetails.Enabled = True
            cbxDocumentType.Enabled = False
            cbxDocumentType.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then
            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim strSQLDelete As String = "UPDATE [Approval Matrix] SET Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser &
                                     "' WHERE (ID = " & dgvList.Item(0, dgvList.CurrentRow.Index).Value & ")"
                strSQLDelete = strSQLDelete + funAuditTrail(Me.Text, "DELETE", funReplace(strSQLDelete), "")
                subValidateArrangeSequence("DELETE")
                boolExecuteNoneQuery = funExecuteNoneQuery(strSQLDelete)
                If boolExecuteNoneQuery Then
                    lngDataGridIndex = 0
                    subFormLoad()
                    MessageBox.Show("Deleted successfully!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub subValidateArrangeSequence(strParam As String)
        Dim intNewValue As Integer = Convert.ToInt32(Microsoft.VisualBasic.Left(cbxSequenceLevel.Text, 1))

        ' Get current sequence count
        Dim strSQL As String = "SELECT COUNT(a.ID) AS [Row Count] " &
        "FROM [Approval Matrix] AS a " &
        "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE a.Active = 1 AND a.Version = " & intVersion & " AND (b.Code + ' - ' + b.Name = N'" & cbxDocumentType.Text & "')"

        Dim dt As DataTable = funExecuteQuery(strSQL)

        If dt.Rows.Count = 0 Then Exit Sub

        Dim intRowCount As Integer = Convert.ToInt32(dt.Rows(0)("Row Count"))

        Dim dtID As DataTable = funExecuteQuery("SELECT a.ID FROM [Approval Matrix] AS a " &
        "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE a.Active = 1 AND a.Version = " & intVersion & " AND (b.Code + ' - ' + b.Name = N'" & cbxDocumentType.Text & "') " &
        "AND LEFT(a.[Sequence Level], 1) = " & intNewValue)

        If dtID.Rows.Count = 0 Then Exit Sub

        Dim currentID As Integer = dtID.Rows(0)("ID")

        If boolAdd Then
            If intNewValue <= intRowCount Then
                For x As Integer = intNewValue To intRowCount - IIf(strParam = "DELETE", 1, 0)
                    If x <> intNewValue Or strParam = "DELETE" Then
                        Dim nextValue As Integer = x + IIf(strParam = "DELETE", 1, 0)
                        dtID = funExecuteQuery("SELECT a.ID FROM [Approval Matrix] AS a " &
                        "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
                        "WHERE a.Active = 1 AND a.Version = " & intVersion & " AND (b.Code + ' - ' + b.Name = N'" & cbxDocumentType.Text & "') " &
                        "AND LEFT(a.[Sequence Level], 1) = " & nextValue & " AND a.ID <> " & currentID)

                        If dtID.Rows.Count = 0 Then Continue For
                        currentID = dtID.Rows(0)("ID")
                    End If

                    strSQL = "UPDATE [Approval Matrix] SET [Sequence Level] = N'" & subSequence(x + IIf(strParam <> "DELETE", 1, 0)) & "' WHERE ID = " & currentID
                    funExecuteNoneQuery(strSQL)
                Next
            End If
        Else
            ' Edit mode
            Dim intCurrentValue As Integer = Convert.ToInt32(Microsoft.VisualBasic.Left(dgvList.Item("Sequence Level", dgvList.CurrentRow.Index).Value.ToString(), 1))

            If intCurrentValue <> intNewValue Then
                Dim tableName As String = "[Approval Matrix Temp]"

                If intCurrentValue > intNewValue Then
                    For x As Integer = intNewValue To intCurrentValue
                        If x <> intNewValue Then
                            dtID = funExecuteQuery("SELECT a.ID FROM " & tableName & " AS a " &
                            "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
                            "WHERE a.Active = 1 AND (b.Code + ' - ' + b.Name = N'" & cbxDocumentType.Text & "') " &
                            "AND LEFT(a.[Sequence Level], 1) = " & x & " AND a.ID <> " & currentID)

                            If dtID.Rows.Count = 0 Then Continue For
                            currentID = dtID.Rows(0)("ID")
                        End If

                        strSQL = "UPDATE " & tableName & " SET [Sequence Level] = N'" & subSequence(x + 1) & "' WHERE ID = " & currentID
                        funExecuteNoneQuery(strSQL)
                    Next
                Else
                    dtID = funExecuteQuery("SELECT a.ID FROM " & tableName & " AS a " &
                    "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
                    "WHERE a.Active = 1 AND (b.Code + ' - ' + b.Name = N'" & cbxDocumentType.Text & "') " &
                    "AND LEFT(a.[Sequence Level], 1) = " & intNewValue)

                    If dtID.Rows.Count = 0 Then Exit Sub
                    currentID = dtID.Rows(0)("ID")

                    For x As Integer = intNewValue To intCurrentValue Step -1
                        If x <> intNewValue Then
                            dtID = funExecuteQuery("SELECT a.ID FROM " & tableName & " AS a " &
                            "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
                            "WHERE a.Active = 1 AND (b.Code + ' - ' + b.Name = N'" & cbxDocumentType.Text & "') " &
                            "AND LEFT(a.[Sequence Level], 1) = " & x & " AND a.ID <> " & currentID)

                            If dtID.Rows.Count = 0 Then Continue For
                            currentID = dtID.Rows(0)("ID")
                        End If

                        strSQL = "UPDATE " & tableName & " SET [Sequence Level] = N'" & subSequence(x - 1) & "' WHERE ID = " & currentID
                        funExecuteNoneQuery(strSQL)
                    Next
                End If
            End If
        End If
    End Sub

    Private Function subSequence(intSequence As Integer) As String
        If intSequence = 1 Then
            Return "1 - First"
        ElseIf intSequence = 2 Then
            Return "2 – Second"
        ElseIf intSequence = 3 Then
            Return "3 – Third"
        ElseIf intSequence = 4 Then
            Return "4 – Fourth"
        ElseIf intSequence = 5 Then
            Return "5 – Fifth"
        ElseIf intSequence = 6 Then
            Return "6 – Sixth"
        ElseIf intSequence = 7 Then
            Return "7 – Seventh"
        ElseIf intSequence = 8 Then
            Return "8 – Eighth"
        Else
            Return "9 – Nineth"
        End If
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Convert.ToInt32(cbxNumberOfApprover.Text) > dgvLineItem.RowCount And rbtnMajority.Checked Then
            MessageBox.Show("NUMBER of MAJORITY approver must not be greater than assigned approvers.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If Convert.ToDouble(txtAmountFrom.Text) > Convert.ToDouble(txtAmountTo.Text) Then
            MessageBox.Show("Amount level from must not be higher than amount level to.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If dgvLineItem.RowCount < 1 Then
            MessageBox.Show("Please assign approver.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If


        If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            'subValidateArrangeSequence("")
            Dim sqlTrans As SqlTransaction
            Dim normalizedApprovalText As String = cbxSequenceLevel.Text.Replace("–", "-")
            Dim lngApproverID As Long
            Try

                If boolAdd Then
                    subValidateArrangeSequence("")
                    connectionSQL.Open()
                    sqlTrans = connectionSQL.BeginTransaction
                    strLinkID = funGetServerDateTimetwo(sqlTrans).ToString("MMddyyyyHHmmssffff")
                    strSQL = "INSERT INTO [Approval Matrix] ([Link ID], [Version], [Document Type ID], [Sequence Level], [All or Majority], [Number of Approver], " &
                            "Active, [Created By], [Created Date], [Altered By], [Altered Date]) " &
                            "VALUES (@LinkID, @Version, @DocumentTypeID, @SequenceLevel, @AllOrMajority, @NumberOfApprover, 1, @CreatedBy, " &
                            "GETDATE(), @AlteredBy, GETDATE())"
                    Dim sqlParam As SqlParameter() =
                            {
                            New SqlParameter("@LinkID", strLinkID),
                            New SqlParameter("@Version", intVersion),
                            New SqlParameter("@DocumentTypeID", columnMappingDocumentType(cbxDocumentType.Text)),
                            New SqlParameter("@SequenceLevel", normalizedApprovalText),
                            New SqlParameter("@AllOrMajority", IIf(rbtnAll.Checked, "All", "Majority")),
                            New SqlParameter("@NumberOfApprover", Convert.ToInt32(cbxNumberOfApprover.Text)),
                            New SqlParameter("@CreatedBy", strUser),
                            New SqlParameter("@AlteredBy", strUser)
                            }

                    strSQLParamValues = strLinkID & " :; " &
                            columnMappingDocumentType(cbxDocumentType.Text) & " :; " &
                            cbxSequenceLevel.Text & " :; " &
                            IIf(rbtnAll.Checked, "All", "Majority") & " :; " &
                            Convert.ToInt32(cbxNumberOfApprover.Text) & " :; " &
                            strUser & " :; " &
                            strUser

                    strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL), "")
                    If Not funExecuteNoneQueryTransaction(strSQL, sqlParam, sqlTrans) Then
                        Throw New Exception("Failed to insert into table.")
                    End If

                Else

                    strSQL = "TRUNCATE TABLE [Approval Matrix Temp] " &
                        "INSERT INTO [Approval Matrix Temp] (ID, [Link ID], Version, [Document Type ID], [Sequence Level], [All Or Majority], " &
                        "[Number Of Approver], Active, [Created By], [Created Date], [Altered By], [Altered Date]) " &
                        "Select a.ID, a.[Link ID], ( " &
                        "Select MAX(Version) + 1 " &
                        "FROM [Approval Matrix] WHERE [Document Type ID] = a.[Document Type ID] ) As Version, " &
                        "a.[Document Type ID], a.[Sequence Level], a.[All Or Majority], a.[Number Of Approver], " &
                        "a.Active, a.[Created By], a.[Created Date], a.[Altered By], a.[Altered Date] " &
                        "FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
                        "WHERE (a.Active = 1) AND (b.Code + ' - ' + b.Name = '" & dgvList.Item("Document Type", dgvList.CurrentRow.Index).Value &
                        "') AND (a.Version = " & intVersion & ") " &
                        "INSERT INTO Approvers ([Link ID], [Position or Employee], [Position or Employee ID], [Amount From], [Amount To], [Approval Version]) " &
                        "SELECT DISTINCT a.[Link ID], a.[Position or Employee], a.[Position or Employee ID], a.[Amount From], a.[Amount To], " & intVersion + 1 &
                        " FROM Approvers AS a INNER JOIN " &
                        "[Approval Matrix] AS b ON a.[Link ID] = b.[Link ID] INNER JOIN " &
                        "[Document Type] AS c ON b.[Document Type ID] = c.ID " &
                        "WHERE (b.Active = 1) AND (c.Code + ' - ' + c.Name = '" & dgvList.Item("Document Type", dgvList.CurrentRow.Index).Value &
                        "') AND (b.Version = " & intVersion & ")"

                    funExecuteQuery(strSQL)

                    subValidateArrangeSequence("")
                    connectionSQL.Open()
                    sqlTrans = connectionSQL.BeginTransaction

                    strLinkID = dgvList.Item("Link ID", dgvList.CurrentRow.Index).Value
                    strSQL = "UPDATE [Approval Matrix Temp] SET " &
                                  "[Link ID] = @LinkID, " &
                                  "[Version] = @Version, " &
                                  "[Document Type ID] = @DocumentTypeID, " &
                                  "[Sequence Level] = @SequenceLevel, " &
                                  "[All or Majority] = @AllOrMajority, " &
                                  "[Number of Approver] = @NumberOfApprover, " &
                                  "[Altered By] = @AlteredBy, " &
                                  "[Altered Date] = GETDATE() " &
                                  "WHERE ID = @ID " &
                                  "INSERT INTO [Approval Matrix] ([Link ID], [Document Type ID], Version, [Sequence Level], " &
                                  "[All or Majority], [Number of Approver], Active, [Created By], [Created Date], [Altered By], [Altered Date]) " &
                                  "SELECT [Link ID], [Document Type ID], Version, [Sequence Level], " &
                                  "[All or Majority], [Number of Approver], Active, [Created By], [Created Date], [Altered By], [Altered Date] " &
                                  "FROM [Approval Matrix Temp] " &
                                  "DELETE FROM Approvers WHERE ([Link ID] = @LinkID) AND ([Approval Version] = @Version)"
                    Dim sqlParam As SqlParameter() =
                            {
                            New SqlParameter("@ID", dgvList.Item("ID", dgvList.CurrentRow.Index).Value),
                            New SqlParameter("@LinkID", strLinkID),
                            New SqlParameter("@Version", intVersion + 1),
                            New SqlParameter("@DocumentTypeID", columnMappingDocumentType(cbxDocumentType.Text)),
                            New SqlParameter("@SequenceLevel", normalizedApprovalText),
                            New SqlParameter("@AllOrMajority", IIf(rbtnAll.Checked, "All", "Majority")),
                            New SqlParameter("@NumberOfApprover", Convert.ToInt32(cbxNumberOfApprover.Text)),
                            New SqlParameter("@AlteredBy", strUser)
                            }

                    strSQLParamValues = dgvList.Item("ID", dgvList.CurrentRow.Index).Value & " :; " &
                            strLinkID & " :; " &
                            intVersion & " :; " &
                            columnMappingDocumentType(cbxDocumentType.Text) & " :; " &
                            cbxSequenceLevel.Text & " :; " &
                            IIf(rbtnAll.Checked, "All", "Majority") & " :; " &
                            Convert.ToInt32(cbxNumberOfApprover.Text) & " :; " &
                            strUser

                    strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL), "")

                    If Not funExecuteNoneQueryTransaction(strSQL, sqlParam, sqlTrans) Then
                        Throw New Exception("Failed to update table.")
                    End If

                    intVersion += 1
                End If

                ' Insert into [Transaction Items] table (Loop through dgItemList)
                For Each row As DataGridViewRow In dgvLineItem.Rows
                    If Not row.IsNewRow Then
                        If row.Cells("Position or Employee").Value.ToString() = "Position" Then
                            lngApproverID = columnMappingPosition(row.Cells("Approver").Value.ToString())
                        Else
                            lngApproverID = columnMappingEmployee(row.Cells("Approver").Value.ToString())
                        End If

                        strSQL = "INSERT INTO Approvers ([Link ID], [Position or Employee], [Position or Employee ID], [Amount From], [Amount To], [Approval Version]) " &
                                "VALUES (@LinkID, @PositionOrEmployee, @PositionOrEmployeeID, @AmountFrom, @AmountTo, @ApprovalVersion)"

                        Dim transactionItemsParameters As SqlParameter() = {
                                New SqlParameter("@LinkID", strLinkID),
                                New SqlParameter("@PositionOrEmployee", row.Cells("Position or Employee").Value.ToString()),
                                New SqlParameter("@PositionOrEmployeeID", lngApproverID),
                                New SqlParameter("@AmountFrom", Convert.ToDouble(txtAmountFrom.Text)),
                                New SqlParameter("@AmountTo", Convert.ToDouble(txtAmountTo.Text)),
                                New SqlParameter("@ApprovalVersion", intVersion)
                            }

                        strSQLParamValues = strLinkID & " :; " &
                                row.Cells("Position or Employee").Value.ToString() & " :; " &
                                lngApproverID & " :; " &
                                Convert.ToDouble(txtAmountFrom.Text) & " :; " &
                                Convert.ToDouble(txtAmountTo.Text) & " :; " &
                                intVersion

                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD/EDIT", funReplace(strSQL), "")

                        If Not funExecuteNoneQueryTransaction(strSQL, transactionItemsParameters, sqlTrans) Then
                            Throw New Exception("Failed to insert into [Transaction Items] table.")
                        End If
                    End If
                Next

                ' Commit the transaction if all commands succeed
                sqlTrans.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()

                subFormLoad()
            Catch ex As Exception
                ' Rollback the transaction if any error occurs
                sqlTrans.Rollback()
                connectionSQL.Close()
                MessageBox.Show("An error occurred while saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subDataGridViewLoad(funReplace(txtSearch.Text))
    End Sub

    Private Sub rbtnAll_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnAll.CheckedChanged
        cbxNumberOfApprover.Enabled = Not rbtnAll.Checked
    End Sub

    Private Sub rbtnPosition_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnPosition.CheckedChanged
        cbxPosition.Enabled = rbtnPosition.Checked
    End Sub

    Private Sub rbtnEmployee_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnEmployee.CheckedChanged
        cbxEmployee.Enabled = rbtnEmployee.Checked
    End Sub

    Private Sub cbxDocumentType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxDocumentType.SelectedIndexChanged
        'cbxSequenceLevel.DataSource = {"1 – First", "2 – Second", "3 – Third", "4 – Fourth", "5 – Fifth", "6 – Sixth", "7 – Seventh", "8 – Eighth", "9 – Nineth"}

        If boolCbxDocumentTypeTextChange Then
            subCbxDocumentTypeLoad()
        End If
    End Sub

    Private Sub subCbxDocumentTypeLoad()
        strSQL = "SELECT COUNT(a.ID) AS [Row Count], MAX(a.Version) AS Version FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE (a.Active = 1) AND a.Version = (SELECT MAX(a.Version) AS Version FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE (a.Active = 1) And (b.Code + ' - ' + b.Name = N'" & cbxDocumentType.Text & "')) And (b.Code + ' - ' + b.Name = N'" & cbxDocumentType.Text & "')"
        dt = funExecuteQuery(strSQL)

        If Not btnSave.Enabled Then
            btnAdd.Enabled = True
        End If

        cbxSequenceLevel.Items.Clear()

        If dt.Rows.Count < 1 Then
            intVersion = 1
            cbxSequenceLevel.Items.Add("1 - First")
            cbxSequenceLevel.SelectedIndex = 0
        Else
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                If Not IsDBNull(dt.Rows(0)("Version")) Then
                    intVersion = Convert.ToInt32(dt.Rows(0)("Version"))
                Else
                    intVersion = 1 ' Set to 1 if the value is DBNull
                End If
            Else
                intVersion = 1 ' Set to 1 if there are no rows
            End If

            If boolAdd Then
                If dt.Rows(0)("Row Count") >= 0 Then cbxSequenceLevel.Items.Add("1 - First")
                If dt.Rows(0)("Row Count") >= 1 Then cbxSequenceLevel.Items.Add("2 - Second")
                If dt.Rows(0)("Row Count") >= 2 Then cbxSequenceLevel.Items.Add("3 - Third")
                If dt.Rows(0)("Row Count") >= 3 Then cbxSequenceLevel.Items.Add("4 – Fourth")
                If dt.Rows(0)("Row Count") >= 4 Then cbxSequenceLevel.Items.Add("5 – Fifth")
                If dt.Rows(0)("Row Count") >= 5 Then cbxSequenceLevel.Items.Add("6 – Sixth")
                If dt.Rows(0)("Row Count") >= 6 Then cbxSequenceLevel.Items.Add("7 – Seventh")
                If dt.Rows(0)("Row Count") >= 7 Then cbxSequenceLevel.Items.Add("8 – Eighth")
                If dt.Rows(0)("Row Count") >= 8 Then cbxSequenceLevel.Items.Add("9 – Nineth")
            Else
                strSQL = "SELECT COUNT(a.ID) AS [Row Count] FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
            "WHERE (a.Active = 1) And (a.Version = " & intVersion & ") And (b.Code + ' - ' + b.Name = N'" & cbxDocumentType.Text & "')"
                dt = funExecuteQuery(strSQL)

                'cbxSequenceLevel.Items.Clear()

                If dt.Rows(0)("Row Count") >= 1 Then cbxSequenceLevel.Items.Add("1 – First")
                If dt.Rows(0)("Row Count") >= 2 Then cbxSequenceLevel.Items.Add("2 – Second")
                If dt.Rows(0)("Row Count") >= 3 Then cbxSequenceLevel.Items.Add("3 – Third")
                If dt.Rows(0)("Row Count") >= 4 Then cbxSequenceLevel.Items.Add("4 – Fourth")
                If dt.Rows(0)("Row Count") >= 5 Then cbxSequenceLevel.Items.Add("5 – Fifth")
                If dt.Rows(0)("Row Count") >= 6 Then cbxSequenceLevel.Items.Add("6 – Sixth")
                If dt.Rows(0)("Row Count") >= 7 Then cbxSequenceLevel.Items.Add("7 – Seventh")
                If dt.Rows(0)("Row Count") >= 8 Then cbxSequenceLevel.Items.Add("8 – Eighth")
                If dt.Rows(0)("Row Count") >= 9 Then cbxSequenceLevel.Items.Add("9 – Nineth")
            End If
            If dgvList.CurrentRow IsNot Nothing AndAlso dgvList.Item("Sequence Level", dgvList.CurrentRow.Index).Value IsNot Nothing Then
                If cbxSequenceLevel.Items.Count > 0 Then cbxSequenceLevel.SelectedIndex = CInt(Microsoft.VisualBasic.Left(dgvList.Item("Sequence Level", dgvList.CurrentRow.Index).Value, 1)) - 1
            Else
                cbxSequenceLevel.Text = " "
            End If

            If dt.Rows(0)("Row Count") = 9 Then
                btnAdd.Enabled = False
            End If

            If btnSave.Enabled Then
                If boolAdd And dt.Rows(0)("Row Count") <> 9 Then
                    If cbxSequenceLevel.Items.Count > 0 Then cbxSequenceLevel.SelectedIndex = dt.Rows(0)("Row Count")
                End If
            End If
        End If
    End Sub

    Private Sub btnAddLineItem_Click(sender As Object, e As EventArgs) Handles btnAddLineItem.Click
        For Each row As DataGridViewRow In dgvLineItem.Rows
            If row.Cells("Position or Employee").Value.ToString() = IIf(rbtnPosition.Checked, "Position", "Employee") And
                row.Cells("Approver").Value.ToString() = IIf(rbtnPosition.Checked, cbxPosition.Text, cbxEmployee.Text) Then
                MessageBox.Show("Approver already exist.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
        Next

        Dim strPositionOrEmployee, strApprover As String

        If rbtnPosition.Checked Then
            strPositionOrEmployee = "Position"
            'lngPositionOrEmployeeID = columnMappingPosition(cbxPosition.Text)
            strApprover = cbxPosition.Text
        Else
            strPositionOrEmployee = "Employee"
            'lngPositionOrEmployeeID = columnMappingEmployee(cbxEmployee.Text)
            strApprover = cbxEmployee.Text
        End If

        dtLineItem.Rows.Add(strPositionOrEmployee, strApprover, Format(Convert.ToDecimal(txtAmountFrom.Text), "#,###,###.00"), Format(Convert.ToDecimal(txtAmountTo.Text), "#,###,###.00"))
        dgvLineItem.DataSource = dtLineItem
    End Sub

    Private Sub btnRemoveLineItem_Click(sender As Object, e As EventArgs) Handles btnRemoveLineItem.Click
        ' Check if any row is selected
        If dgvLineItem.SelectedRows.Count > 0 Then
            ' Remove the selected row from the DataTable
            For Each row As DataGridViewRow In dgvLineItem.SelectedRows
                If row.Index >= 0 AndAlso row.Index < dtLineItem.Rows.Count Then
                    dtLineItem.Rows.RemoveAt(row.Index)
                End If
            Next
        Else
            MessageBox.Show("There is no selected data to be removed.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub subClearFields()
        txtAmountFrom.Text = "0.00"
        txtAmountTo.Text = "0.00"
        cbxNumberOfApprover.SelectedIndex = 0
        rbtnAll.Checked = True
        dtLineItem.Rows.Clear()
        rbtnPosition.Checked = False
        rbtnPosition.Checked = True
    End Sub

    Private Sub subComboBoxLoad()
        Try
            strSQL = "SELECT ID, Code + ' - ' + Name AS Name FROM [Document Type] WHERE (Active = 1) ORDER BY Name"

            dt = funExecuteQuery(strSQL)

            cbxDocumentType.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    cbxDocumentType.Items.Add(dt.Rows(i)("Name") & "")
                    columnMappingDocumentType(dt.Rows(i)("Name").ToString()) = dt.Rows(i)("ID").ToString()
                Next
                cbxDocumentType.SelectedIndex = 0
            End If

            'cbxSequenceLevel.Items.Clear()
            ''cbxSequenceLevel.DataSource = {"1 – First", "2 – Second", "3 – Third", "4 – Fourth", "5 – Fifth", "6 – Sixth", "7 – Seventh", "8 – Eighth", "9 – Nineth"}
            'cbxSequenceLevel.Items.Add("1 – First")
            'cbxSequenceLevel.Items.Add("2 – Second")
            'cbxSequenceLevel.Items.Add("3 – Third")
            'cbxSequenceLevel.Items.Add("4 – Fourth")
            'cbxSequenceLevel.Items.Add("5 – Fifth")
            'cbxSequenceLevel.Items.Add("6 – Sixth")
            'cbxSequenceLevel.Items.Add("7 – Seventh")
            'cbxSequenceLevel.Items.Add("8 – Eighth")
            'cbxSequenceLevel.Items.Add("9 – Nineth")

            strSQL = "SELECT ID, Name FROM Position WHERE (Active = 1) ORDER BY Name"

            dt = funExecuteQuery(strSQL)

            cbxPosition.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    cbxPosition.Items.Add(dt.Rows(i)("Name") & "")
                    columnMappingPosition(dt.Rows(i)("Name").ToString()) = dt.Rows(i)("ID").ToString()
                Next
                cbxPosition.SelectedIndex = 0
            End If

            strSQL = "SELECT ID, [First Name] + ' ' + [Middle Name] + ' ' + [Last Name] AS Name FROM Employee WHERE (Active = 1) ORDER BY Name"

            dt = funExecuteQuery(strSQL)

            cbxEmployee.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    cbxEmployee.Items.Add(dt.Rows(i)("Name") & "")
                    columnMappingEmployee(dt.Rows(i)("Name").ToString()) = dt.Rows(i)("ID").ToString()
                Next
                cbxEmployee.SelectedIndex = 0
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
    ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub

    Private Sub frmApprovalMatrix_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If btnSave.Enabled Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                e.Cancel = True
            Else
                'subInsertDeleteAttachement("DeleteAll")
                'subDeleteTempFiles()
                Me.Dispose()
            End If
        Else
            'subInsertDeleteAttachement("DeleteAll")
            'subDeleteTempFiles()
            Me.Dispose()
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subDataGridViewLoad(funReplace(txtSearch.Text))
        End If
    End Sub

    Private Sub dgvList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub txtAmountFrom_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmountFrom.KeyPress
        If Char.IsControl(e.KeyChar) Then
            Exit Sub
        End If

        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
            Exit Sub
        End If

        Dim textBox As TextBox = CType(sender, TextBox)

        If e.KeyChar = "."c AndAlso textBox.Text.Contains(".") Then
            e.Handled = True
            Exit Sub
        End If

        If textBox.Text.Contains(".") Then
            Dim parts() As String = textBox.Text.Split("."c)
            If parts.Length > 1 AndAlso parts(1).Length >= 3 AndAlso txtAmountFrom.SelectionStart > textBox.Text.IndexOf("."c) Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub txtAmountTo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmountTo.KeyPress
        If Char.IsControl(e.KeyChar) Then
            Exit Sub
        End If

        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
            Exit Sub
        End If

        Dim textBox As TextBox = CType(sender, TextBox)

        If e.KeyChar = "."c AndAlso textBox.Text.Contains(".") Then
            e.Handled = True
            Exit Sub
        End If

        If textBox.Text.Contains(".") Then
            Dim parts() As String = textBox.Text.Split("."c)
            If parts.Length > 1 AndAlso parts(1).Length >= 3 AndAlso txtAmountTo.SelectionStart > textBox.Text.IndexOf("."c) Then
                e.Handled = True
            End If
        End If
    End Sub
End Class