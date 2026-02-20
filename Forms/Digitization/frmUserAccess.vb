Public Class frmUserAccess

    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean

    Dim lngAccessID As Long = 2

    Private Sub frmUserAccess_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        SetPanelBackgroundImages()

        Top = 0
        Left = 0

        funExecuteNoneQuery("EXEC [SP Module Access Populate]")

        If Me.ClientSize.Width > 100 Then
            Dim controlWidth As Integer = gbControl.Width

            Dim remainingWidth As Integer = Me.ClientSize.Width - controlWidth

            gbAccess.Width = remainingWidth / 2
            gbModules.Width = remainingWidth / 2

            gbAccess.Left = 0
            gbModules.Left = gbAccess.Right
        End If



        subFormLoad()
        dgAccess.ForeColor = Color.Black
        dgModules.ForeColor = Color.Black
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()
        If gbAccess IsNot Nothing Then
            gbAccess.BackgroundImage = resourcesManager.activeBackground
            gbAccess.BackgroundImageLayout = ImageLayout.Stretch
        End If
        If gbControl IsNot Nothing Then
            gbControl.BackgroundImage = resourcesManager.activeBackground
            gbControl.BackgroundImageLayout = ImageLayout.Stretch
        End If
        If gbModules IsNot Nothing Then
            gbModules.BackgroundImage = resourcesManager.activeBackground
            gbModules.BackgroundImageLayout = ImageLayout.Stretch
        End If
        If Panel1 IsNot Nothing Then
            Panel1.BackgroundImage = resourcesManager.activeBackground
            Panel1.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
    ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub

    Private Sub subFormLoad()
        boolAdd = True
        txtAccess.Enabled = True
        txtAccess.Focus()
        btnSearch.Enabled = True
        dgAccess.Enabled = True
        dgModules.ReadOnly = True

        subDataGridViewLoad(txtAccess.Text)
        subArrangeGrid()
    End Sub

    Private Sub subDataGridViewLoad(ByVal strParam As String)
        strSQL = "SELECT ID, Description FROM [User Access] " &
        "WHERE (Active = 1 ) AND (Description LIKE N'%" & funReplace(strParam) & "%')"

        dt = funExecuteQuery(strSQL)

        boolDataGridViewCellClick = False
        dgAccess.DataSource = dt
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If

    End Sub

    Private Sub subArrangeGrid()

        With dgAccess

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Description").Width = 210
        End With

        With dgModules

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Row Number").Visible = False
            .Columns("Description").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("View").Width = 50
            .Columns("Add").Width = 50
            .Columns("Edit").Width = 50
            .Columns("Delete").Width = 50
            .Columns("Print").Width = 50
            .Columns("Mayor").Width = 50
        End With

    End Sub

    Private Sub frmUserAccess_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If btnSave.Enabled Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            Else
                Me.Dispose()
            End If
        Else
            Me.Dispose()
        End If
    End Sub

    Private Sub dgAccess_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgAccess.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgAccess.CurrentCell Is Nothing Then

            strSQL = "SELECT a.ID, 0 AS [Row Number], b.Description, a.[View], a.[Add], a.Edit, a.[Delete], a.[Print], a.[Mayor] " &
            "FROM [Module Access] AS a INNER JOIN Module AS b ON a.[Module ID] = b.ID " &
            "WHERE (a.[User Access ID] = " & dgAccess.Item(0, dgAccess.CurrentRow.Index).Value & ") ORDER BY Description"

            dt = funExecuteQuery(strSQL)

            dgModules.DataSource = dt
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            txtAccess.Text = ""
            btnSearch.Enabled = False
            dgAccess.Enabled = False
            dgModules.ReadOnly = False

            strSQL = "DECLARE @UserAccess TABLE " &
            "(ID bigint, [Row Number] Bigint, [Description] nvarchar(150), [View] bit, [Add] bit, Edit bit, [Delete] bit, [Print] bit, [Mayor] bit) " &
            "INSERT INTO @UserAccess (ID, [Row Number], [Description], [View], [Add], Edit, [Delete], [Print], [Mayor] ) " &
            "SELECT ID, ROW_NUMBER() OVER(ORDER BY Description), Description, 0, 0, 0, 0, 0, 0 FROM Module " &
            "UNION " &
            "SELECT 0, 0, 'Select All', 0, 0, 0, 0, 0, 0 " &
            "SELECT * FROM @UserAccess ORDER BY [Row Number]"

            dt = funExecuteQuery(strSQL)

            dgModules.DataSource = dt

            subArrangeGrid()

            dgModules.Columns("Description").ReadOnly = True

            txtAccess.Focus()
            subDataGridViewSort(dgModules)
            subButtonEnable(False, False, False, True, True)
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            If dgAccess.Item("ID", dgAccess.CurrentRow.Index).Value = 1 And lngUser <> 1 Then
                MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            boolAdd = False
            btnSearch.Enabled = False
            dgAccess.Enabled = False
            dgModules.ReadOnly = False

            txtAccess.Text = dgAccess.Item(1, dgAccess.CurrentRow.Index).Value

            strSQL = "DECLARE @UserAccess TABLE " &
                    "(ID bigint, [Row Number] Bigint, [Description] nvarchar(150), [View] bit, [Add] bit, Edit bit, [Delete] bit, [Print] bit, [Mayor] bit) " &
                    "INSERT INTO @UserAccess (ID, [Row Number], [Description], [View], [Add], Edit, [Delete], [Print], [Mayor]) " &
                    "Select a.ID, ROW_NUMBER() OVER(ORDER BY b.Description), b.Description, a.[View], a.[Add], a.Edit, a.[Delete], a.[Print], [Mayor] " &
                   "FROM [Module Access] As a INNER JOIN [Module] As b On a.[Module ID] = b.ID " &
                   "WHERE (a.[User Access ID] = " & dgAccess.Item(0, dgAccess.CurrentRow.Index).Value & ") " &
                   "UNION " &
                   "Select 0, 0, 'Select All', 0, 0, 0, 0, 0, 0 " &
                    "SELECT * FROM @UserAccess ORDER BY [Row Number]"

            dt = funExecuteQuery(strSQL)

            dgModules.DataSource = dt

            subArrangeGrid()

            dgModules.Columns(1).ReadOnly = True

            If dgAccess.Item(0, dgAccess.CurrentRow.Index).Value = 1 Then
                txtAccess.Enabled = False
                dgModules.Focus()
            Else
                txtAccess.Focus()
                txtAccess.SelectAll()
            End If

            subDataGridViewSort(dgModules)
            subButtonEnable(False, False, False, True, True)
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then
            If dgAccess.Item(0, dgAccess.CurrentRow.Index).Value = 1 Then
                MessageBox.Show("Deleting ""Administrator"" access is not allowed.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                If MessageBox.Show("Delete Access?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    strSQL = "UPDATE [User Access] SET Active = 0, [Created By] = '" & strUser & "', [Created Date] = GETDATE() " &
                    "WHERE (ID = " & dgAccess.Item(0, dgAccess.CurrentRow.Index).Value & ")"
                    strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", strSQL, "")

                    boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                    If boolExecuteNoneQuery Then
                        subFormLoad()
                        MessageBox.Show("Deleted successful.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtAccess.Text = "" Then
            MessageBox.Show("Please indicate access name.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else

            Try

                If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                    If boolAdd Then

                        dt = funExecuteQuery("SELECT ID FROM [User Access] WHERE (Description = N'" & funReplace(txtAccess.Text) &
                                                                "') AND (Active = 1)")
                        If dt.Rows.Count > 0 Then
                            MessageBox.Show("Access description already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Exit Sub
                        Else
                            strSQL = "INSERT INTO [User Access] (Description, Active, [Created By], [Created Date]) " &
                            "VALUES (N'" & funReplace(txtAccess.Text) & "', 1, '" & strUser & "', GETDATE())"
                            strSQL = strSQL + funAuditTrail(Me.Text, "ADD", strSQL, "")
                            strSQL = strSQL + " SELECT MAX(ID) FROM [User Access]"

                            dt = funExecuteQuery(strSQL)

                            If dt.Rows.Count > 0 Then
                                For i = 1 To dgModules.Rows.Count - 1
                                    strSQL = "INSERT INTO [Module Access] " &
                                    "([User Access ID], [Module ID], [View], [Add], Edit, [Delete], [Print], [Mayor]) " &
                                    "VALUES ( " & dt.Rows(0)(0) &
                                    ", " & dgModules.Item("ID", i).Value &
                                    ", " & IIf(dgModules.Item("View", i).Value, 1, 0) &
                                    ", " & IIf(dgModules.Item("Add", i).Value, 1, 0) &
                                    ", " & IIf(dgModules.Item("Edit", i).Value, 1, 0) &
                                    ", " & IIf(dgModules.Item("Delete", i).Value, 1, 0) &
                                    ", " & IIf(dgModules.Item("Print", i).Value, 1, 0) &
                                    ", " & IIf(dgModules.Item("Mayor", i).Value, 1, 0) &
                                    ")"
                                    strSQL = strSQL + funAuditTrail(Me.Text, "ADD", strSQL, "")

                                    funExecuteNoneQuery(strSQL)
                                Next
                            End If

                        End If

                    Else

                        dt = funExecuteQuery("SELECT ID FROM [User Access] WHERE (Description = N'" & funReplace(txtAccess.Text) &
                                                                "') AND (Active = 1) AND " &
                                                                "(ID <> " & dgAccess.Item(0, dgAccess.CurrentRow.Index).Value & ")")
                        If dt.Rows.Count > 0 Then
                            MessageBox.Show("Access description already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Exit Sub
                        Else
                            strSQL = "UPDATE [User Access] " &
                            "SET Description = N'" & funReplace(txtAccess.Text) & "', Active = 1, " &
                            "[Created By] = '" & strUser & "', [Created Date] = GETDATE() " &
                            "WHERE (ID = " & dgAccess.Item(0, dgAccess.CurrentRow.Index).Value & ")"
                            strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", strSQL, "")

                            boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                            If boolExecuteNoneQuery Then
                                strSQL = ""
                                For i = 1 To dgModules.Rows.Count - 1
                                    strSQL = strSQL + "UPDATE [Module Access] " &
                                    "SET [View] = " & IIf(dgModules.Item("View", i).Value, 1, 0) &
                                    ", [Add] = " & IIf(dgModules.Item("Add", i).Value, 1, 0) &
                                    ", [Edit] = " & IIf(dgModules.Item("Edit", i).Value, 1, 0) &
                                    ", [Delete] = " & IIf(dgModules.Item("Delete", i).Value, 1, 0) &
                                    ", [Print] = " & IIf(dgModules.Item("Print", i).Value, 1, 0) &
                                    ", [Mayor] = " & IIf(dgModules.Item("Mayor", i).Value, 1, 0) &
                                    " WHERE (ID = " & dgModules.Item("ID", i).Value & ") "
                                Next
                                strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", strSQL, "")

                                funExecuteNoneQuery(strSQL)
                            End If

                        End If

                    End If

                    If dt.Rows.Count > 0 Or boolExecuteNoneQuery Then
                        subFormLoad()
                        MessageBox.Show("Data Saved.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        If strSourceForm = frmUser.Text Then
                            frmUser.subComboBoxLoad()
                        End If

                    End If

                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub dgModules_CellValueChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgModules.CellValueChanged
        If Not dgModules.CurrentCell Is Nothing Then
            If e.ColumnIndex > 1 And e.RowIndex = 0 Then
                If dgModules.Item(e.ColumnIndex, e.RowIndex).Value Then
                    For Each row As DataGridViewRow In dgModules.Rows
                        If row.Index > 0 Then
                            dgModules.Item(e.ColumnIndex, row.Index).Value = True
                        End If
                    Next
                Else
                    For Each row As DataGridViewRow In dgModules.Rows
                        If row.Index > 0 Then
                            dgModules.Item(e.ColumnIndex, row.Index).Value = False
                        End If
                    Next
                End If
            End If
        End If
    End Sub

    Private Sub dgModules_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgModules.CurrentCellDirtyStateChanged
        If (dgModules.IsCurrentCellDirty) Then 'Checking for dirty cell  
            dgModules.CommitEdit(DataGridViewDataErrorContexts.Commit) 'If it is dirty, making them to commit
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subDataGridViewLoad(txtAccess.Text)
    End Sub

    Private Sub txtAccess_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAccess.KeyDown
        If e.KeyCode = Keys.Enter Then
            subDataGridViewLoad(txtAccess.Text)
        End If
    End Sub
End Class