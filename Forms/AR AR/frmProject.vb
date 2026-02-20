Public Class frmProject

    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 16
    Dim strTable As String = "[Project]"
    Dim numberPattern As String = "^\d+$"
    Dim varTitle, varType, varDescription, varStart, varEnd As String

    Private Sub frmFunds_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0

        SetPanelBackgroundImages()

        txtSearch.Text = ""
        subFormLoad()
        subComboBoxLoad("Type", "[Project Type]", cbxType)
        dgList.ForeColor = Color.Black
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If gbDescription IsNot Nothing Then
            gbDescription.BackgroundImage = resourcesManager.activeBackground
            gbDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If gbList IsNot Nothing Then
            gbList.BackgroundImage = resourcesManager.activeBackground
            gbList.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub
    Private Sub subFormLoad()
        txtTitle.Text = ""
        cbxType.Text = ""
        txtDescription.Text = ""
        dtpStart.Text = Date.Now
        dtpEnd.Text = Date.Now
        subDataGridViewLoad()
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, a.Title, b.Type, a.Description, a.[Start Date], a.[End Date] FROM " & strTable & " AS a" &
            " INNER JOIN [Project Type] AS b ON b.ID = a.[Project Type ID]" &
            " WHERE (a.Active = 1) ORDER BY a.Title"
        dt = funExecuteQuery(strSQL)

        boolDataGridViewCellClick = False
        dgList.DataSource = dt
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If

        If Not dgList.CurrentCell Is Nothing And lngDataGridIndex < dt.Rows.Count Then
            dgList.CurrentCell = dgList.Rows(lngDataGridIndex).Cells(1)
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

    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Title").Width = 200
            .Columns("Type").Width = 200
            .Columns("Start Date").Width = 200
            .Columns("End Date").Width = 200
            .Columns("Start Date").DefaultCellStyle.Format = "MMMM d, yyyy"
            .Columns("End Date").DefaultCellStyle.Format = "MMMM d, yyyy"
            .Columns("Description").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        End With
    End Sub

    Private Sub dgList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            varTitle = dgList.Item("Title", dgList.CurrentRow.Index).Value
            txtTitle.Text = varTitle
            varType = dgList.Item("Type", dgList.CurrentRow.Index).Value
            cbxType.Text = varType
            varDescription = dgList.Item("Description", dgList.CurrentRow.Index).Value
            txtDescription.Text = varDescription
            varStart = dgList.Item("Start Date", dgList.CurrentRow.Index).Value
            dtpStart.Text = varStart
            varEnd = dgList.Item("End Date", dgList.CurrentRow.Index).Value
            dtpEnd.Text = varEnd
            'dt = funExecuteQuery("SELECT [NumberOfDays] FROM [Payment Terms] WHERE ID = " & dgList.Item("ID", dgList.CurrentRow.Index).Value)
            'txtAmount.Text = dt(0)(0)
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtSearch.Text = ""
            txtTitle.Text = ""
            cbxType.Text = ""
            txtDescription.Text = ""
            dtpStart.Text = Date.Now
            dtpEnd.Text = Date.Now
            txtTitle.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtTitle.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then

            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE " & strTable & " SET Active = 0 WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                'strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL))
                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)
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
    'Private Function ValidateEmail(email As String, validatedEmail As TextBox, validator As String, aliasName As String)

    '    If Regex.IsMatch(email, validator) Then
    '        validatedEmail.BackColor = SystemColors.Window
    '        validatedEmail.ForeColor = SystemColors.WindowText
    '        Return True
    '    Else
    '        validatedEmail.BackColor = Color.LightCoral
    '        validatedEmail.ForeColor = Color.Black
    '        MessageBox.Show($"Invalid format for {aliasName}.", "Validation Result", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        Return False
    '    End If
    'End Function
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtTitle.Text = "" Or cbxType.Text = "" Then
            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        'If Not ValidateEmail(txtAmount.Text, txtAmount, numberPattern, "Number of Days") Then Exit Sub

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    'MessageBox.Show("SELECT ID FROM " & strTable & " WHERE ((Title = N'" & funReplace(txtTitle.Text) &
                    '                                        "') OR ([Project Type ID] = " & funGetID("Type", "[Project Type]", cbxType) &
                    '                                        ") AND (Description = '" & funReplace(txtDescription.Text) &
                    '                                        "') AND ([Start Date] = '" & dtpStart.Text &
                    '                                        "') AND ([End Date] = '" & dtpEnd.Text &
                    '                                        "')) AND (Active = 1)")
                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Title = N'" & funReplace(txtTitle.Text) &
                                                            "') OR ([Project Type ID] = " & funGetID("Type", "[Project Type]", cbxType) &
                                                            ") AND (Description = '" & funReplace(txtDescription.Text) &
                                                            "') AND ([Start Date] = '" & dtpStart.Value &
                                                            "') AND ([End Date] = '" & dtpEnd.Value &
                                                            "')) AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        cbxType.Focus()
                        MessageBox.Show("Code or Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQL = "INSERT INTO " & strTable & " (Title, [Project Type ID], Description, [Start Date], [End Date], Active) " &
                                 "VALUES (N'" & funReplace(txtTitle.Text) &
                                 "', " & funGetID("Type", "[Project Type]", cbxType) &
                                 ", N'" & funReplace(txtDescription.Text) &
                                 "', '" & dtpStart.Value &
                                 "', '" & dtpEnd.Value &
                                 "', 1)"
                        'strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL))

                    End If

                Else

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Title = N'" & funReplace(txtTitle.Text) &
                                                            "') OR ([Project Type ID] = N'" & funGetID("Type", "[Project Type]", cbxType) &
                                                            "') AND (Description = N'" & funReplace(txtDescription.Text) &
                                                            "') AND ([Start Date] = '" & dtpStart.Value &
                                                            "') AND ([End Date] = '" & dtpEnd.Value &
                                                            "')) AND (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value &
                                                            ") AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        cbxType.Focus()
                        MessageBox.Show("Code or Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQL = "UPDATE " & strTable & " SET Title = '" & funReplace(txtTitle.Text) &
                                 "', [Project Type ID] = '" & funGetID("Type", "[Project Type]", cbxType) &
                                 "', Description = '" & funReplace(txtDescription.Text) &
                                 "', [Start Date] = '" & dtpStart.Value &
                                 "', [End Date] = '" & dtpEnd.Value &
                                 "' WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                        'strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL))
                    End If

                End If

                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                If boolExecuteNoneQuery Then
                    subFormLoad()
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    If strSourceForm = frmAllocation.Text Then
                        frmAllocation.subDepartmentLoad(frmAllocation.txtSearch.Text)
                    End If
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Title like '%" & txtSearch.Text & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If


    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnSearch_Click_1(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub

    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
    End Function
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
End Class