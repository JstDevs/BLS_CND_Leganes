Imports Excel = Microsoft.Office.Interop.Excel

Public Class frmAllocation

    Dim strSQL, strLinkID As String
    Dim dt As DataTable
    Dim boolExecuteNoneQuery, boolDepartmentCellClick, boolSubdepartmentCellClick, boolTab As Boolean
    Dim lngComboBoxSubdepartmentID, lngComboBoxUserID As Long

    Dim lngAccessID As Long = 8

    Private Sub frmFields_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0

        pnlHeader.Visible = False
        gbxField1.Visible = False
        gbxField2.Visible = False
        gbxField3.Visible = False
        gbxField4.Visible = False
        gbxField5.Visible = False
        gbxField6.Visible = False
        gbxField7.Visible = False
        gbxField8.Visible = False
        gbxField9.Visible = False
        gbxField10.Visible = False
        gbxArchive.Visible = False
        btnExportToExcel.Visible = False

        txtSearch.Text = ""

        If funAccess(6, "[View]") Then
            pnlHeader.Visible = True
            gbxField1.Visible = True
            gbxField2.Visible = True
            gbxField3.Visible = True
            gbxField4.Visible = True
            gbxField5.Visible = True
            gbxField6.Visible = True
            gbxField7.Visible = True
            gbxField8.Visible = True
            gbxField9.Visible = True
            gbxField10.Visible = True
            gbxArchive.Visible = True
            btnExportToExcel.Visible = True
        End If

        subFormLoad()
    End Sub

    Private Sub subFormLoad()
        boolTab = False
        subClearFields()
        subDepartmentLoad(funReplace(txtSearch.Text))
        subDepartmentArrangeGrid()
        txtSearch.Focus()
        'subUserComboBoxLoad()
        'subSubdepartmentComboBoxLoad()
    End Sub

    Private Sub subClearFields()
        txtSubdepartment.Text = ""
        txtSubdepartment2.Text = ""
        txtDefaultTextField.Text = "File Name"
        txtDefaultDateField.Text = "File Date"
        chbxActive1.Checked = False
        chbxActive2.Checked = False
        chbxActive3.Checked = False
        chbxActive4.Checked = False
        chbxActive5.Checked = False
        chbxActive6.Checked = False
        chbxActive7.Checked = False
        chbxActive8.Checked = False
        chbxActive9.Checked = False
        chbxActive10.Checked = False
        chbxActiveArchive.Checked = False
        pnlField1.Enabled = False
        pnlField2.Enabled = False
        pnlField3.Enabled = False
        pnlField4.Enabled = False
        pnlField5.Enabled = False
        pnlField6.Enabled = False
        pnlField7.Enabled = False
        pnlField8.Enabled = False
        pnlField9.Enabled = False
        pnlField10.Enabled = False
        pnlArchive.Enabled = False
        'gbxField2.Enabled = False
        'gbxField3.Enabled = False
        'gbxField4.Enabled = False
        'gbxField5.Enabled = False
        'gbxField6.Enabled = False
        'gbxField7.Enabled = False
        'gbxField8.Enabled = False
        'gbxField9.Enabled = False
        'gbxField10.Enabled = False
        txtFieldName1.Text = "Field Description 1"
        txtFieldName2.Text = "Field Description 2"
        txtFieldName3.Text = "Field Description 3"
        txtFieldName4.Text = "Field Description 4"
        txtFieldName5.Text = "Field Description 5"
        txtFieldName6.Text = "Field Description 6"
        txtFieldName7.Text = "Field Description 7"
        txtFieldName8.Text = "Field Description 8"
        txtFieldName9.Text = "Field Description 9"
        txtFieldName10.Text = "Field Description 10"
        nudArchive.Value = "5"
        rbtnText1.Checked = False
        rbtnText2.Checked = False
        rbtnText3.Checked = False
        rbtnText4.Checked = False
        rbtnText5.Checked = False
        rbtnText6.Checked = False
        rbtnText7.Checked = False
        rbtnText8.Checked = False
        rbtnText9.Checked = False
        rbtnText10.Checked = False
    End Sub

    Public Sub subUserComboBoxLoad()

        strSQL = "SELECT [User Name] FROM Users " &
        "WHERE (Active = 1) And (ID Not IN (SELECT [User ID] FROM [Document Access] " &
        "WHERE (Active = 1) And ([Link ID] = " & strLinkID & "))) ORDER BY [User Name]"

        dt = funExecuteQuery(strSQL)

        cbxUser.Items.Clear()
        cbxUser.Items.Add("---Please Select---")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxUser.Items.Add(dt.Rows(i)("User Name") & "")
            Next
            cbxUser.SelectedIndex = 0
        End If

    End Sub

    Public Sub subSubdepartmentComboBoxLoad()
        strSQL = "SELECT Name FROM Subdepartment WHERE (Active = 1) And " &
        "(ID Not IN (SELECT [Subdepartment ID] FROM [Assign Subdepartment] " &
        "WHERE (Active = 1) And ([Department ID] = " & dgvDepartment.Item("ID", dgvDepartment.CurrentRow.Index).Value &
        "))) ORDER BY Name"

        dt = funExecuteQuery(strSQL)

        cbxSubdepartment.Items.Clear()
        cbxSubdepartment.Items.Add("---Please Select---")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxSubdepartment.Items.Add(dt.Rows(i)("Name") & "")
            Next
            cbxSubdepartment.SelectedIndex = 0
        End If
    End Sub

    Public Sub subDepartmentLoad(ByVal search_param As String)
        strSQL = "SELECT ID, Code, Name FROM Department " &
        "WHERE (Active = 1) And ((Code Like N'%" & search_param &
        "%') Or (Name Like N'%" & search_param & "%')) ORDER BY Name"
        dt = funExecuteQuery(strSQL)

        boolDepartmentCellClick = False
        dgvDepartment.DataSource = dt
        boolDepartmentCellClick = True
        subDepartmentCellClick()
    End Sub

    Private Sub subDepartmentArrangeGrid()
        boolDepartmentCellClick = False
        With dgvDepartment
            .Columns("ID").Visible = False
            .Columns("Code").Width = 150
            .Columns("Name").Width = 300
        End With
        boolDepartmentCellClick = True
    End Sub

    Private Sub dgvDepartment_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvDepartment.CurrentCellChanged
        If boolDepartmentCellClick Then
            subDepartmentCellClick()
        End If
    End Sub

    Public Sub subSubdepartmentLoad()
        strSQL = "SELECT a.[Link ID], a.[Department ID], a.[Subdepartment ID], b.Code, b.Name " &
        "FROM [Assign Subdepartment] AS a INNER JOIN Subdepartment AS b ON a.[Subdepartment ID] = b.ID " &
        "WHERE (a.Active = 1) And (a.[Department ID] = " & dgvDepartment.Item("ID", dgvDepartment.CurrentRow.Index).Value & ")"

        dt = funExecuteQuery(strSQL)

        boolSubdepartmentCellClick = False
        dgvSubdepartment.DataSource = dt
        boolSubdepartmentCellClick = True
        subSubdepartmentArrangeGrid()
        subSubdepartmentCellClick()
    End Sub

    Private Sub subSubdepartmentArrangeGrid()
        boolSubdepartmentCellClick = False
        With dgvSubdepartment
            .Columns("Link ID").Visible = False
            .Columns("Department ID").Visible = False
            .Columns("Subdepartment ID").Visible = False
            .Columns("Code").Width = 150
            .Columns("Name").Width = 300
        End With
        boolSubdepartmentCellClick = True
    End Sub

    Private Sub dgvSubdepartment_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvSubdepartment.CurrentCellChanged
        If boolSubdepartmentCellClick Then
            subSubdepartmentCellClick()
        End If
    End Sub

    Public Sub subUserLoad()
        strSQL = "SELECT a.[Link ID], a.[User ID], b.[User Name], a.[View], a.[Add], a.Edit, a.[Delete], a.[Print], a.Confidential " &
        "FROM [Document Access] AS a INNER JOIN Users AS b ON a.[User ID] = b.ID " &
        "WHERE (a.Active = 1) And (a.[Link ID] = " & strLinkID & ")"

        dt = funExecuteQuery(strSQL)

        dgvUser.DataSource = dt
        subUserArrangeGrid()
    End Sub

    Private Sub subUserArrangeGrid()
        With dgvUser
            .Columns("Link ID").Visible = False
            .Columns("User ID").Visible = False
            .Columns("User Name").Width = 150
            .Columns("User Name").ReadOnly = True
            .Columns("View").Width = 50
            .Columns("Add").Width = 50
            .Columns("Edit").Width = 50
            .Columns("Delete").Width = 50
            .Columns("Print").Width = 50
            .Columns("Confidential").Width = 90
        End With
    End Sub

    Private Sub subDepartmentCellClick()
        txtDepartment.Text = ""
        subClearFields()

        If dgvDepartment.CurrentCell Is Nothing Then
            gbxSubdepartment.Enabled = False
            gbxUser.Enabled = False
            gbxFields.Enabled = False
        Else
            gbxSubdepartment.Enabled = True
            txtDepartment.Text = dgvDepartment.Item("Name", dgvDepartment.CurrentRow.Index).Value
            dgvUser.DataSource = Nothing
            subSubdepartmentComboBoxLoad()
            subSubdepartmentLoad()
        End If
    End Sub

    Private Sub subSubdepartmentCellClick()
        subClearFields()

        If dgvSubdepartment.CurrentCell Is Nothing Then
            gbxUser.Enabled = False
            gbxFields.Enabled = False
            btnRemoveSubdepartment.Enabled = False
        Else
            gbxUser.Enabled = True
            gbxFields.Enabled = True
            btnRemoveSubdepartment.Enabled = True
            strLinkID = dgvSubdepartment.Item("Link ID", dgvSubdepartment.CurrentRow.Index).Value
            txtSubdepartment.Text = dgvSubdepartment.Item("Name", dgvSubdepartment.CurrentRow.Index).Value
            txtSubdepartment2.Text = dgvSubdepartment.Item("Name", dgvSubdepartment.CurrentRow.Index).Value
            subUserLoad()
            subUserComboBoxLoad()

            strSQL = "SELECT [Link ID], [Field Number], Active, Description, [Data Type] FROM Fields " &
            "WHERE ([Link ID] = " & strLinkID & ") ORDER BY [Field Number]"

            dt = funExecuteQuery(strSQL)

            If dt.Rows.Count > 0 Then

                txtDefaultTextField.Text = dt.Rows(0)("Description")

                txtDefaultDateField.Text = dt.Rows(1)("Description")

                chbxActive1.Checked = dt.Rows(2)("Active")
                txtFieldName1.Text = dt.Rows(2)("Description")
                If dt.Rows(2)("Data Type") = "Text" Then
                    rbtnText1.Checked = True
                Else
                    rbtnDate1.Checked = True
                End If

                chbxActive2.Checked = dt.Rows(3)("Active")
                txtFieldName2.Text = dt.Rows(3)("Description")
                If dt.Rows(3)("Data Type") = "Text" Then
                    rbtnText2.Checked = True
                Else
                    rbtnDate2.Checked = True
                End If

                chbxActive3.Checked = dt.Rows(4)("Active")
                txtFieldName3.Text = dt.Rows(4)("Description")
                If dt.Rows(4)("Data Type") = "Text" Then
                    rbtnText3.Checked = True
                Else
                    rbtnDate3.Checked = True
                End If

                chbxActive4.Checked = dt.Rows(5)("Active")
                txtFieldName4.Text = dt.Rows(5)("Description")
                If dt.Rows(5)("Data Type") = "Text" Then
                    rbtnText4.Checked = True
                Else
                    rbtnDate4.Checked = True
                End If

                chbxActive5.Checked = dt.Rows(6)("Active")
                txtFieldName5.Text = dt.Rows(6)("Description")
                If dt.Rows(6)("Data Type") = "Text" Then
                    rbtnText5.Checked = True
                Else
                    rbtnDate5.Checked = True
                End If

                chbxActive6.Checked = dt.Rows(7)("Active")
                txtFieldName6.Text = dt.Rows(7)("Description")
                If dt.Rows(7)("Data Type") = "Text" Then
                    rbtnText6.Checked = True
                Else
                    rbtnDate6.Checked = True
                End If

                chbxActive7.Checked = dt.Rows(8)("Active")
                txtFieldName7.Text = dt.Rows(8)("Description")
                If dt.Rows(8)("Data Type") = "Text" Then
                    rbtnText7.Checked = True
                Else
                    rbtnDate7.Checked = True
                End If

                chbxActive8.Checked = dt.Rows(9)("Active")
                txtFieldName8.Text = dt.Rows(9)("Description")
                If dt.Rows(9)("Data Type") = "Text" Then
                    rbtnText8.Checked = True
                Else
                    rbtnDate8.Checked = True
                End If

                chbxActive9.Checked = dt.Rows(10)("Active")
                txtFieldName9.Text = dt.Rows(10)("Description")
                If dt.Rows(10)("Data Type") = "Text" Then
                    rbtnText9.Checked = True
                Else
                    rbtnDate9.Checked = True
                End If

                chbxActive10.Checked = dt.Rows(11)("Active")
                txtFieldName10.Text = dt.Rows(11)("Description")
                If dt.Rows(11)("Data Type") = "Text" Then
                    rbtnText10.Checked = True
                Else
                    rbtnDate10.Checked = True
                End If

                chbxActiveArchive.Checked = dt.Rows(12)("Active")
                nudArchive.Value = dt.Rows(12)("Description")

            End If
        End If
    End Sub

    Private Sub btnSubDepartment_Click(sender As Object, e As EventArgs) Handles btnSubdepartment.Click
        If funAccess(5, "[View]") Then
            strSourceForm = Me.Text
            If frmSubdepartment.Visible Then
                frmSubdepartment.Dispose()
            End If
            frmSubdepartment.ShowDialog()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnUserAccess_Click(sender As Object, e As EventArgs) Handles btnUser.Click
        If funAccess(1, "[View]") Then
            strSourceForm = Me.Text
            If frmUser.Visible Then
                frmUser.Dispose()
            End If
            frmUser.ShowDialog()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDepartment_Click(sender As Object, e As EventArgs) Handles btnDepartment.Click
        If funAccess(3, "[View]") Then
            strSourceForm = Me.Text
            If frmDepartment.Visible Then
                frmDepartment.Dispose()
            End If
            frmDepartment.ShowDialog()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subDepartmentLoad(funReplace(txtSearch.Text))
    End Sub

    Private Sub btnAddSubdepartment_Click(sender As Object, e As EventArgs) Handles btnAddSubdepartment.Click
        If funAccess(lngAccessID, "[Add]") Then
            If cbxSubdepartment.Text = "---Please Select---" Then
                MessageBox.Show("Please select subdepartment.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                strSQL = "SELECT [Link ID] FROM [Assign Subdepartment] " &
                "WHERE ([Department ID] = " & dgvDepartment.Item("ID", dgvDepartment.CurrentRow.Index).Value & ") And " &
                "([Subdepartment ID] = " & lngComboBoxSubdepartmentID & ")"
                dt = funExecuteQuery(strSQL)

                If dt.Rows.Count > 0 Then
                    strLinkID = dt.Rows(0)(0)
                    strSQL = "UPDATE [Assign Subdepartment] SET Active = 1, [Created Date] = GETDATE(), [Created By] = '" & strUser & "' " &
                    "WHERE ([Department ID] = " & dgvDepartment.Item("ID", dgvDepartment.CurrentRow.Index).Value & ") And " &
                "([Subdepartment ID] = " & lngComboBoxSubdepartmentID & ")"

                    strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL), "")
                    boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)
                Else
                    strLinkID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")
                    strSQL = "INSERT INTO [Assign Subdepartment] ([Link ID], [Department ID], [Subdepartment ID], Active, [Created By], [Created Date]) " &
                    "VALUES ( " & strLinkID & ", " & dgvDepartment.Item("ID", dgvDepartment.CurrentRow.Index).Value &
                    ", " & lngComboBoxSubdepartmentID & ", 1, '" & strUser & "', GETDATE()) "

                    strSQL = strSQL + "INSERT INTO Fields ([Link ID], [Field Number], Active, Description, [Data Type]) " &
                        "VALUES ( " & strLinkID & ", -1, 1, 'File Description', 'Text') "

                    strSQL = strSQL + "INSERT INTO Fields ([Link ID], [Field Number], Active, Description, [Data Type]) " &
                        "VALUES ( " & strLinkID & ", 0, 1, 'File Date', 'Date') "

                    For x = 1 To 10
                        strSQL = strSQL + "INSERT INTO Fields ([Link ID], [Field Number], Active, Description, [Data Type]) " &
                        "VALUES ( " & strLinkID & ", " & x & ", 0, 'Field Description " & x & "', 'Text') "
                    Next

                    strSQL = strSQL + "INSERT INTO Fields ([Link ID], [Field Number], Active, Description, [Data Type]) " &
                        "VALUES ( " & strLinkID & ", 11, 0, '5', 'Number') "

                    strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL), "")
                    boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)
                End If

                If boolExecuteNoneQuery Then
                    subSubdepartmentLoad()
                    subSubdepartmentComboBoxLoad()
                End If
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnRemoveSubdepartment_Click(sender As Object, e As EventArgs) Handles btnRemoveSubdepartment.Click
        If funAccess(lngAccessID, "[Delete]") Then
            strSQL = "UPDATE [Assign Subdepartment] SET Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser & "' " &
                    "WHERE ([Link ID] = " & strLinkID & ")"

            strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL), "")

            boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

            If boolExecuteNoneQuery Then
                subSubdepartmentLoad()
                subSubdepartmentComboBoxLoad()
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnAddUser_Click(sender As Object, e As EventArgs) Handles btnAddUser.Click
        If funAccess(lngAccessID, "[Add]") Then
            If cbxUser.Text = "---Please Select---" Then
                MessageBox.Show("Please select user.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                strSQL = "SELECT [Link ID] FROM [Document Access] " &
                "WHERE ([User ID] = " & lngComboBoxUserID & ") AND ([Link ID] = " & strLinkID & ")"
                dt = funExecuteQuery(strSQL)

                If dt.Rows.Count > 0 Then
                    strSQL = "UPDATE [Document Access] SET Active = 1, [Created Date] = GETDATE(), [Created By] = '" & strUser & "' " &
                    "WHERE ([User ID] = " & lngComboBoxUserID & ") And " &
                "([Link ID] = " & strLinkID & ")"

                    strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL), "")
                Else
                    strSQL = "INSERT INTO [Document Access] ([Link ID], [User ID], [View], [Add], Edit, " &
                    "[Delete], [Print], Confidential, Active, [Created By], [Created Date]) " &
                    "VALUES ( " & strLinkID & ", " & lngComboBoxUserID &
                    ", 0, 0, 0, 0, 0, 0, 1, '" & strUser & "', GETDATE())"

                    strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL), "")
                End If
                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                If boolExecuteNoneQuery Then
                    subUserLoad()
                    subUserComboBoxLoad()
                End If
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnRemoveUser_Click(sender As Object, e As EventArgs) Handles btnRemoveUser.Click
        If funAccess(lngAccessID, "[Delete]") Then
            strSQL = "UPDATE [Document Access] SET Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser & "' " &
                    "WHERE ([Link ID] = " & strLinkID & ") AND ([User ID] = " & dgvUser.Item("User ID", dgvUser.CurrentRow.Index).Value & ")"

            strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL), "")

            boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

            If boolExecuteNoneQuery Then
                subSubdepartmentLoad()
                subSubdepartmentComboBoxLoad()
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Function funGetAllControls(control As Control) As IEnumerable(Of Control)
        Dim controls = control.Controls.Cast(Of Control)()
        Return controls.SelectMany(Function(ctrl) funGetAllControls(ctrl)).Concat(controls)
    End Function

    Private Function funTextBoxDuplicate(strText As String, strField As String) As Boolean
        Dim textboxes = Me.funGetAllControls(Me).OfType(Of TextBox)().ToList()
        For x = 1 To 10
            For Each txtBox As TextBox In textboxes
                If txtBox.Name = "txtFieldName" & x And strField <> "txtFieldName" & x Then
                    If txtBox.Text = strText Then
                        Return True
                        Exit Function
                    End If
                End If
            Next
        Next
        Return False
    End Function

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If funAccess(lngAccessID, "Edit") Then
            If funTextBoxDuplicate(funReplace(txtDefaultTextField.Text), txtDefaultTextField.Name) Or
                funTextBoxDuplicate(funReplace(txtDefaultDateField.Text), txtDefaultDateField.Name) Or
                txtDefaultTextField.Text = txtDefaultDateField.Text Then
                MessageBox.Show("Duplicate field name is not allowed.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim textboxes = Me.funGetAllControls(Me).OfType(Of TextBox)().ToList()
            Dim checkboxes = Me.funGetAllControls(Me).OfType(Of CheckBox)().ToList()
            For x = 1 To 10
                For Each txtBox As TextBox In textboxes
                    If txtBox.Name = "txtFieldName" & x Then
                        If funTextBoxDuplicate(funReplace(txtBox.Text), "txtFieldName" & x) Then
                            MessageBox.Show("Duplicate field name is not allowed.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        End If
                    End If
                Next
            Next

            If nudArchive.Value < 5 And chbxActiveArchive.Checked Then
                MessageBox.Show("Archive year must be minimum 5 years.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                nudArchive.Focus()
            Else

                strSQL = ""
                For i = 0 To dgvUser.Rows.Count - 1
                    strSQL = strSQL + "UPDATE [Document Access] " &
                "SET [View] = " & IIf(dgvUser.Item("View", i).Value, 1, 0) &
            ", [Add] = " & IIf(dgvUser.Item("Add", i).Value, 1, 0) &
            ", Edit = " & IIf(dgvUser.Item("Edit", i).Value, 1, 0) &
            ", [Delete] = " & IIf(dgvUser.Item("Delete", i).Value, 1, 0) &
            ", [Print] = " & IIf(dgvUser.Item("Print", i).Value, 1, 0) &
            ", Confidential = " & IIf(dgvUser.Item("Confidential", i).Value, 1, 0) &
            ", [Created By] = '" & strUser & "', [Created Date] = GETDATE() " &
            "WHERE ([Link ID] = " & dgvUser.Item("Link ID", i).Value &
            ") And ([User ID] = " & dgvUser.Item("User ID", i).Value & ") "
                Next

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Description = N'" & funReplace(txtDefaultTextField.Text) &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & -1 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Description = N'" & funReplace(txtDefaultDateField.Text) &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 0 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActive1.Checked = True, 1, 0) &
                    ", Description = N'" & funReplace(txtFieldName1.Text) &
                    "', [Data Type] = '" & IIf(rbtnText1.Checked = True, "Text", "Date") &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 1 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActive2.Checked = True, 1, 0) &
                    ", Description = N'" & funReplace(txtFieldName2.Text) &
                    "', [Data Type] = '" & IIf(rbtnText2.Checked = True, "Text", "Date") &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 2 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActive3.Checked = True, 1, 0) &
                    ", Description = N'" & funReplace(txtFieldName3.Text) &
                    "', [Data Type] = '" & IIf(rbtnText3.Checked = True, "Text", "Date") &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 3 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActive4.Checked = True, 1, 0) &
                    ", Description = N'" & funReplace(txtFieldName4.Text) &
                    "', [Data Type] = '" & IIf(rbtnText4.Checked = True, "Text", "Date") &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 4 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActive5.Checked = True, 1, 0) &
                    ", Description = N'" & funReplace(txtFieldName5.Text) &
                    "', [Data Type] = '" & IIf(rbtnText5.Checked = True, "Text", "Date") &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 5 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActive6.Checked = True, 1, 0) &
                    ", Description = N'" & funReplace(txtFieldName6.Text) &
                    "', [Data Type] = '" & IIf(rbtnText6.Checked = True, "Text", "Date") &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 6 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActive7.Checked = True, 1, 0) &
                    ", Description = N'" & funReplace(txtFieldName7.Text) &
                    "', [Data Type] = '" & IIf(rbtnText7.Checked = True, "Text", "Date") &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 7 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActive8.Checked = True, 1, 0) &
                    ", Description = N'" & funReplace(txtFieldName8.Text) &
                    "', [Data Type] = '" & IIf(rbtnText8.Checked = True, "Text", "Date") &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 8 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActive9.Checked = True, 1, 0) &
                    ", Description = N'" & funReplace(txtFieldName9.Text) &
                    "', [Data Type] = '" & IIf(rbtnText9.Checked = True, "Text", "Date") &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 9 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActive10.Checked = True, 1, 0) &
                    ", Description = N'" & funReplace(txtFieldName10.Text) &
                    "', [Data Type] = '" & IIf(rbtnText10.Checked = True, "Text", "Date") &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 10 & ") "

                strSQL = strSQL + "UPDATE Fields " &
                    "SET Active = " & IIf(chbxActiveArchive.Checked = True, 1, 0) &
                    ", Description = N'" & nudArchive.Value &
                    "' WHERE ([Link ID] = " & strLinkID & ") And ([Field Number] = " & 11 & ") "

                strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", strSQL, "")

                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                If boolExecuteNoneQuery Then
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub chbxActive1_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActive1.CheckedChanged
        pnlField1.Enabled = chbxActive1.Checked

        'If chbxActive1.Enabled Then
        '    gbxField2.Enabled = True
        'Else
        '    chbxActive2.Checked = False
        '    chbxActive3.Checked = False
        '    chbxActive4.Checked = False
        '    chbxActive5.Checked = False
        '    chbxActive6.Checked = False
        '    chbxActive7.Checked = False
        '    chbxActive8.Checked = False
        '    chbxActive9.Checked = False
        '    chbxActive10.Checked = False

        '    gbxField2.Enabled = False
        '    gbxField3.Enabled = False
        '    gbxField4.Enabled = False
        '    gbxField5.Enabled = False
        '    gbxField6.Enabled = False
        '    gbxField7.Enabled = False
        '    gbxField8.Enabled = False
        '    gbxField9.Enabled = False
        '    gbxField10.Enabled = False
        'End If
    End Sub

    Private Sub chbxActive2_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActive2.CheckedChanged
        pnlField2.Enabled = chbxActive2.Checked

        'If chbxActive2.Checked Then
        '    gbxField3.Enabled = True
        'Else
        '    pnlField3.Enabled = False
        '    pnlField4.Enabled = False
        '    pnlField5.Enabled = False
        '    pnlField6.Enabled = False
        '    pnlField7.Enabled = False
        '    pnlField8.Enabled = False
        '    pnlField9.Enabled = False
        '    pnlField10.Enabled = False

        '    gbxField3.Enabled = False
        '    gbxField4.Enabled = False
        '    gbxField5.Enabled = False
        '    gbxField6.Enabled = False
        '    gbxField7.Enabled = False
        '    gbxField8.Enabled = False
        '    gbxField9.Enabled = False
        '    gbxField10.Enabled = False
        'End If
    End Sub

    Private Sub chbxActive3_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActive3.CheckedChanged
        pnlField3.Enabled = chbxActive3.Checked

        'If chbxActive3.Checked Then
        '    gbxField4.Enabled = True
        'Else
        '    pnlField4.Enabled = False
        '    pnlField5.Enabled = False
        '    pnlField6.Enabled = False
        '    pnlField7.Enabled = False
        '    pnlField8.Enabled = False
        '    pnlField9.Enabled = False
        '    pnlField10.Enabled = False

        '    gbxField4.Enabled = False
        '    gbxField5.Enabled = False
        '    gbxField6.Enabled = False
        '    gbxField7.Enabled = False
        '    gbxField8.Enabled = False
        '    gbxField9.Enabled = False
        '    gbxField10.Enabled = False
        'End If
    End Sub

    Private Sub chbxActive4_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActive4.CheckedChanged
        pnlField4.Enabled = chbxActive4.Checked

        'If chbxActive4.Checked Then
        '    gbxField5.Enabled = True
        'Else
        '    pnlField5.Enabled = False
        '    pnlField6.Enabled = False
        '    pnlField7.Enabled = False
        '    pnlField8.Enabled = False
        '    pnlField9.Enabled = False
        '    pnlField10.Enabled = False

        '    gbxField5.Enabled = False
        '    gbxField6.Enabled = False
        '    gbxField7.Enabled = False
        '    gbxField8.Enabled = False
        '    gbxField9.Enabled = False
        '    gbxField10.Enabled = False
        'End If
    End Sub

    Private Sub chbxActive5_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActive5.CheckedChanged
        pnlField5.Enabled = chbxActive5.Checked

        'If chbxActive5.Checked Then
        '    gbxField6.Enabled = True
        'Else
        '    pnlField6.Enabled = False
        '    pnlField7.Enabled = False
        '    pnlField8.Enabled = False
        '    pnlField9.Enabled = False
        '    pnlField10.Enabled = False

        '    gbxField6.Enabled = False
        '    gbxField7.Enabled = False
        '    gbxField8.Enabled = False
        '    gbxField9.Enabled = False
        '    gbxField10.Enabled = False
        'End If
    End Sub

    Private Sub chbxActive6_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActive6.CheckedChanged
        pnlField6.Enabled = chbxActive6.Checked

        'If chbxActive6.Checked Then
        '    gbxField7.Enabled = True
        'Else
        '    pnlField7.Enabled = False
        '    pnlField8.Enabled = False
        '    pnlField9.Enabled = False
        '    pnlField10.Enabled = False

        '    gbxField7.Enabled = False
        '    gbxField8.Enabled = False
        '    gbxField9.Enabled = False
        '    gbxField10.Enabled = False
        'End If
    End Sub

    Private Sub chbxActive7_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActive7.CheckedChanged
        pnlField7.Enabled = chbxActive7.Checked

        'If chbxActive7.Checked Then
        '    gbxField8.Enabled = True
        'Else
        '    pnlField8.Enabled = False
        '    pnlField9.Enabled = False
        '    pnlField10.Enabled = False

        '    gbxField8.Enabled = False
        '    gbxField9.Enabled = False
        '    gbxField10.Enabled = False
        'End If
    End Sub

    Private Sub chbxActive8_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActive8.CheckedChanged
        pnlField8.Enabled = chbxActive8.Checked

        'If chbxActive8.Checked Then
        '    gbxField9.Enabled = True
        'Else
        '    pnlField9.Enabled = False
        '    pnlField10.Enabled = False

        '    gbxField9.Enabled = False
        '    gbxField10.Enabled = False
        'End If
    End Sub

    Private Sub chbxActive9_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActive9.CheckedChanged
        pnlField9.Enabled = chbxActive9.Checked

        'If chbxActive9.Checked Then
        '    gbxField10.Enabled = True
        'Else
        '    chbxActive10.Checked = False

        '    gbxField10.Enabled = False
        'End If
    End Sub

    Private Sub chbxActive10_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActive10.CheckedChanged
        pnlField10.Enabled = chbxActive10.Checked
    End Sub

    Private Sub chbxActiveArchive_CheckedChanged(sender As Object, e As EventArgs) Handles chbxActiveArchive.CheckedChanged
        pnlArchive.Enabled = chbxActiveArchive.Checked
    End Sub

    Private Sub frmFields_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If MessageBox.Show("Do you want to close 'Field' module?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        Else
            Me.Dispose()
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subDepartmentLoad(funReplace(txtSearch.Text))
        End If
    End Sub

    Private Sub cbxSubdepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSubdepartment.SelectedIndexChanged
        If cbxSubdepartment.Text <> "---Please Select---" Then
            strSQL = "SELECT ID FROM Subdepartment WHERE (Active = 1) AND (Name = N'" & funReplace(cbxSubdepartment.Text) & "')"

            dt = funExecuteQuery(strSQL)

            If dt.Rows.Count > 0 Then lngComboBoxSubdepartmentID = dt.Rows(0)("ID")
        End If
    End Sub

    Private Sub cbxUser_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxUser.SelectedIndexChanged
        If cbxUser.Text <> "---Please Select---" Then
            strSQL = "SELECT ID FROM Users WHERE (Active = 1) AND ([User Name] = N'" & funReplace(cbxUser.Text) & "')"

            dt = funExecuteQuery(strSQL)

            If dt.Rows.Count > 0 Then lngComboBoxUserID = dt.Rows(0)("ID")
        End If
    End Sub

    Private Sub dgvDepartment_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvDepartment.KeyDown
        If e.KeyCode = Keys.Tab Then
            boolTab = True
            cbxSubdepartment.Focus()
        End If
    End Sub

    Private Sub btnExportToExcel_Click(sender As Object, e As EventArgs) Handles btnExportToExcel.Click
        If funAccess(8, "[View]") Then
            Dim excelApplication As Excel.Application
            Dim excelWorkbook As Excel.Workbook
            Dim excelSheet As Excel.Worksheet

            Try
                excelApplication = CreateObject("Excel.Application")
                excelApplication.Visible = True
                excelWorkbook = excelApplication.Workbooks.Add
                excelSheet = excelWorkbook.ActiveSheet

                excelSheet.Cells(1, 1) = txtDefaultTextField.Text
                excelSheet.Cells(1, 2) = txtDefaultDateField.Text

                If chbxActive1.Checked Then
                    If rbtnText1.Checked Then
                        excelSheet.Cells(1, 3) = txtFieldName1.Text
                    Else
                        excelSheet.Cells(1, 3).EntireColumn.Hidden = True
                    End If
                    If rbtnDate1.Checked Then
                        excelSheet.Cells(1, 4) = txtFieldName1.Text
                    Else
                        excelSheet.Cells(1, 4).EntireColumn.Hidden = True
                    End If
                Else
                    excelSheet.Cells(1, 3).EntireColumn.Hidden = True
                    excelSheet.Cells(1, 4).EntireColumn.Hidden = True
                End If

                If chbxActive2.Checked Then
                    If rbtnText2.Checked Then
                        excelSheet.Cells(1, 5) = txtFieldName2.Text
                    Else
                        excelSheet.Cells(1, 5).EntireColumn.Hidden = True
                    End If
                    If rbtnDate2.Checked Then
                        excelSheet.Cells(1, 6) = txtFieldName2.Text
                    Else
                        excelSheet.Cells(1, 6).EntireColumn.Hidden = True
                    End If
                Else
                    excelSheet.Cells(1, 5).EntireColumn.Hidden = True
                    excelSheet.Cells(1, 6).EntireColumn.Hidden = True
                End If

                If chbxActive3.Checked Then
                    If rbtnText3.Checked Then
                        excelSheet.Cells(1, 7) = txtFieldName3.Text
                    Else
                        excelSheet.Cells(1, 7).EntireColumn.Hidden = True
                    End If
                    If rbtnDate3.Checked Then
                        excelSheet.Cells(1, 8) = txtFieldName3.Text
                    Else
                        excelSheet.Cells(1, 8).EntireColumn.Hidden = True
                    End If
                Else
                    excelSheet.Cells(1, 7).EntireColumn.Hidden = True
                    excelSheet.Cells(1, 8).EntireColumn.Hidden = True
                End If

                If chbxActive4.Checked Then
                    If rbtnText4.Checked Then
                        excelSheet.Cells(1, 9) = txtFieldName4.Text
                    Else
                        excelSheet.Cells(1, 9).EntireColumn.Hidden = True
                    End If
                    If rbtnDate4.Checked Then
                        excelSheet.Cells(1, 10) = txtFieldName4.Text
                    Else
                        excelSheet.Cells(1, 10).EntireColumn.Hidden = True
                    End If
                Else
                    excelSheet.Cells(1, 9).EntireColumn.Hidden = True
                    excelSheet.Cells(1, 10).EntireColumn.Hidden = True
                End If

                If chbxActive5.Checked Then
                    If rbtnText5.Checked Then
                        excelSheet.Cells(1, 11) = txtFieldName5.Text
                    Else
                        excelSheet.Cells(1, 11).EntireColumn.Hidden = True
                    End If
                    If rbtnDate5.Checked Then
                        excelSheet.Cells(1, 12) = txtFieldName5.Text
                    Else
                        excelSheet.Cells(1, 12).EntireColumn.Hidden = True
                    End If
                Else
                    excelSheet.Cells(1, 11).EntireColumn.Hidden = True
                    excelSheet.Cells(1, 12).EntireColumn.Hidden = True
                End If

                If chbxActive6.Checked Then
                    If rbtnText6.Checked Then
                        excelSheet.Cells(1, 13) = txtFieldName6.Text
                    Else
                        excelSheet.Cells(1, 13).EntireColumn.Hidden = True
                    End If
                    If rbtnDate6.Checked Then
                        excelSheet.Cells(1, 14) = txtFieldName6.Text
                    Else
                        excelSheet.Cells(1, 14).EntireColumn.Hidden = True
                    End If
                Else
                    excelSheet.Cells(1, 13).EntireColumn.Hidden = True
                    excelSheet.Cells(1, 14).EntireColumn.Hidden = True
                End If

                If chbxActive7.Checked Then
                    If rbtnText7.Checked Then
                        excelSheet.Cells(1, 15) = txtFieldName7.Text
                    Else
                        excelSheet.Cells(1, 15).EntireColumn.Hidden = True
                    End If
                    If rbtnDate7.Checked Then
                        excelSheet.Cells(1, 16) = txtFieldName7.Text
                    Else
                        excelSheet.Cells(1, 16).EntireColumn.Hidden = True
                    End If
                Else
                    excelSheet.Cells(1, 15).EntireColumn.Hidden = True
                    excelSheet.Cells(1, 16).EntireColumn.Hidden = True
                End If

                If chbxActive8.Checked Then
                    If rbtnText8.Checked Then
                        excelSheet.Cells(1, 17) = txtFieldName8.Text
                    Else
                        excelSheet.Cells(1, 17).EntireColumn.Hidden = True
                    End If
                    If rbtnDate8.Checked Then
                        excelSheet.Cells(1, 18) = txtFieldName8.Text
                    Else
                        excelSheet.Cells(1, 18).EntireColumn.Hidden = True
                    End If
                Else
                    excelSheet.Cells(1, 17).EntireColumn.Hidden = True
                    excelSheet.Cells(1, 18).EntireColumn.Hidden = True
                End If

                If chbxActive9.Checked Then
                    If rbtnText9.Checked Then
                        excelSheet.Cells(1, 19) = txtFieldName9.Text
                    Else
                        excelSheet.Cells(1, 19).EntireColumn.Hidden = True
                    End If
                    If rbtnDate9.Checked Then
                        excelSheet.Cells(1, 20) = txtFieldName9.Text
                    Else
                        excelSheet.Cells(1, 20).EntireColumn.Hidden = True
                    End If
                Else
                    excelSheet.Cells(1, 19).EntireColumn.Hidden = True
                    excelSheet.Cells(1, 20).EntireColumn.Hidden = True
                End If

                If chbxActive10.Checked Then
                    If rbtnText10.Checked Then
                        excelSheet.Cells(1, 21) = txtFieldName10.Text
                    Else
                        excelSheet.Cells(1, 21).EntireColumn.Hidden = True
                    End If
                    If rbtnDate10.Checked Then
                        excelSheet.Cells(1, 22) = txtFieldName10.Text
                    Else
                        excelSheet.Cells(1, 22).EntireColumn.Hidden = True
                    End If
                Else
                    excelSheet.Cells(1, 21).EntireColumn.Hidden = True
                    excelSheet.Cells(1, 22).EntireColumn.Hidden = True
                End If
                excelSheet.Cells(1, 23) = "Page Count"
                excelSheet.Cells(1, 24) = "Encoded By"
                excelApplication.Quit()

                MessageBox.Show("Export complete.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show(ex.Message, "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub dgvDepartment_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dgvDepartment.KeyPress
        If boolTab Then
            If dgvDepartment.CurrentRow.Index > 0 And dgvDepartment.CurrentRow.Index < dgvDepartment.Rows.Count Then
                dgvDepartment.CurrentCell = dgvDepartment.Rows(dgvDepartment.CurrentRow.Index - 1).Cells("Description")
            End If
            boolTab = False
        End If
    End Sub

    Private Sub dgvSubdepartment_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvSubdepartment.KeyDown
        If e.KeyCode = Keys.Tab Then
            boolTab = True
            cbxUser.Focus()
        End If
    End Sub

    Private Sub dgvSubdepartment_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dgvSubdepartment.KeyPress
        If boolTab Then
            If dgvSubdepartment.CurrentRow.Index > 0 And dgvSubdepartment.CurrentRow.Index < dgvSubdepartment.Rows.Count Then
                dgvSubdepartment.CurrentCell = dgvSubdepartment.Rows(dgvSubdepartment.CurrentRow.Index - 1).Cells("Description")
            End If
            boolTab = False
        End If
    End Sub

    Private Sub dgvUser_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvUser.KeyDown
        If e.KeyCode = Keys.Tab Then
            boolTab = True
            txtDefaultTextField.Focus()
        End If
    End Sub

    Private Sub dgvUser_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dgvUser.KeyPress
        If boolTab Then
            If dgvUser.CurrentRow.Index > 0 And dgvUser.CurrentRow.Index < dgvUser.Rows.Count Then
                dgvUser.CurrentCell = dgvUser.Rows(dgvUser.CurrentRow.Index - 1).Cells("User Name")
            End If
            boolTab = False
        End If
    End Sub

    Private Sub gbxField1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles gbxField1.KeyPress
        If lngAccessID <> 1 Then
            MessageBox.Show("Access Denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            btnUpdate.Focus()
        End If
    End Sub
End Class