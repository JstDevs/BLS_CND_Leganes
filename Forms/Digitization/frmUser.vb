Imports System.Data.SqlClient

Public Class frmUser

    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex, lngUserAccessID As Long
    Dim varEmployeeID As String
    Dim lngAccessID As Long = 1
    Public employeeUserID As String
    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
                        ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub
    Private Sub subComboBoxLoadforTwoColumn(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseColumnThree As String, ByVal strDatabaseColumnFour As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal FirstNameDisplay As TextBox, ByVal MiddleNameDisplay As TextBox, ByVal LastNameDisplay As TextBox)
        Try
            strSQL = "SELECT " & strDatabaseID & ", [" & strDatabaseColumn & "], [" & strDatabaseColumnTwo & "], [" & strDatabaseColumnThree & "], [" & strDatabaseColumnFour & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()
            Dim columnID As New Dictionary(Of String, String)
            Dim columnFirstName As New Dictionary(Of String, String)
            Dim columnMiddleName As New Dictionary(Of String, String)
            Dim columnLastName As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim columnstrID As String = dt.Rows(i)(strDatabaseID).ToString()
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
                    Dim columnThreeValue As String = dt.Rows(i)(strDatabaseColumnThree).ToString()
                    Dim columnFourValue As String = dt.Rows(i)(strDatabaseColumnFour).ToString()
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                    columnID(columnValue) = columnstrID
                    columnFirstName(columnValue) = columnTwoValue
                    columnMiddleName(columnValue) = columnThreeValue
                    columnLastName(columnValue) = columnFourValue
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
                varEmployeeID = columnID(cbxParam.SelectedItem.ToString())
                FirstNameDisplay.Text = columnFirstName(cbxParam.SelectedItem.ToString())
                MiddleNameDisplay.Text = columnMiddleName(cbxParam.SelectedItem.ToString())
                LastNameDisplay.Text = columnLastName(cbxParam.SelectedItem.ToString())
            End If
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedValue As String = cbxParam.SelectedItem.ToString()
                                                          If columnID.ContainsKey(selectedValue) Then
                                                              varEmployeeID = columnID(selectedValue)
                                                          End If
                                                          If columnFirstName.ContainsKey(selectedValue) Then
                                                              FirstNameDisplay.Text = columnFirstName(selectedValue)
                                                          End If
                                                          If columnMiddleName.ContainsKey(selectedValue) Then
                                                              MiddleNameDisplay.Text = columnMiddleName(selectedValue)
                                                          End If
                                                          If columnLastName.ContainsKey(selectedValue) Then
                                                              LastNameDisplay.Text = columnLastName(selectedValue)
                                                          End If
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub frmUser_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon


        SetPanelBackgroundImages()

        Top = 0
        Left = 0

        txtSearch.Text = ""
        sub_frmLoad()
        dgUser.ForeColor = Color.Black
    End Sub


    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()
        If ToolStrip2 IsNot Nothing Then
            ToolStrip2.BackgroundImage = resourcesManager.activeBackground
            ToolStrip2.BackgroundImageLayout = ImageLayout.Stretch
        End If
        If gbxDetails IsNot Nothing Then
            gbxDetails.BackgroundImage = resourcesManager.activeBackground
            gbxDetails.BackgroundImageLayout = ImageLayout.Stretch
        End If
        If gbxList IsNot Nothing Then
            gbxList.BackgroundImage = resourcesManager.activeBackground
            gbxList.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub


    Private Sub subClearFields()
        'txtSearch.Text = ""
        txtUserName.Text = ""
        txtPassword.Text = ""
        txtConfirmPassword.Text = ""
        subComboBoxLoad()
    End Sub

    Public Sub subComboBoxLoad()

        strSQL = "SELECT Description FROM [User Access] WHERE (Active = 1) " & IIf(lngUser = 1, "", "AND (ID <> 1) ") & "ORDER BY Description"

        dt = funExecuteQuery(strSQL)

        cbxUserAccess.Items.Clear()
        cbxUserAccess.Items.Add("---Please Select---")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxUserAccess.Items.Add(dt.Rows(i)("Description") & "")
            Next
            cbxUserAccess.SelectedIndex = 0
        End If

    End Sub

    Private Sub subDataGridViewLoad(ByVal strParam As String)

        strSQL = "SELECT a.ID, a.[Employee ID], a.[User Name], b.Description AS [User Access] " &
                 "FROM Users AS a INNER JOIN [User Access] AS b ON a.[User Access ID] = b.ID " &
                 "WHERE (a.Active = 1) AND ((a.[User Name] LIKE N'%" & strParam &
                 "%') OR (b.Description LIKE N'%" & strParam &
                 "%')) ORDER BY [User Name]"

        dt = funExecuteQuery(strSQL)

        boolDataGridViewCellClick = False
        dgUser.DataSource = dt
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If

    End Sub

    Private Sub subArrangeGrid()
        With dgUser

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("User Name").Width = 200
            .Columns("User Access").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Employee ID").Visible = False
        End With
    End Sub

    Private Sub sub_frmLoad()
        subClearFields()
        boolAdd = True
        gbxDetails.Enabled = False
        gbxList.Enabled = True
        subDataGridViewLoad(funReplace(txtSearch.Text))
        subArrangeGrid()
        txtSearch.Focus()
    End Sub

    Private Sub frmUser_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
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



    Private Sub dgUser_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgUser.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgUser.CurrentCell Is Nothing Then
            txtUserName.Text = dgUser.Item("User Name", dgUser.CurrentRow.Index).Value
            cbxUserAccess.Text = dgUser.Item("User Access", dgUser.CurrentRow.Index).Value
            employeeUserID = dgUser.Item("Employee ID", dgUser.CurrentRow.Index).Value

            LoadCommunityTaxCertificateEmployeeUser(employeeUserID)
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            lngDataGridIndex = 0
            subClearFields()
            gbxDetails.Enabled = True
            gbxList.Enabled = False

            subButtonEnable(False, False, False, True, True)
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            'If dgUser.Item("ID", dgUser.CurrentRow.Index).Value = 1 And lngUser <> 1 Then
            '    MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '    Exit Sub
            'End If

            lngDataGridIndex = dgUser.CurrentCell.RowIndex

            boolAdd = False
            gbxDetails.Enabled = True
            gbxList.Enabled = False

            subButtonEnable(False, False, False, True, True)
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then

            If dgUser.Item("ID", dgUser.CurrentRow.Index).Value = 1 Then
                MessageBox.Show("Deleting ""Administrator"" user is not allowed.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                If MessageBox.Show("Delete User?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    strSQL = "UPDATE Users SET Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser &
                "' WHERE (ID = " & dgUser.Item("ID", dgUser.CurrentRow.Index).Value & ")"
                    strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", strSQL, "")

                    boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                    If boolExecuteNoneQuery Then
                        lngDataGridIndex = 0
                        sub_frmLoad()
                        MessageBox.Show("Deleted successful.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        'validation before saving
        If Trim(txtUserName.Text) = "" Or cbxUserAccess.Text = "---Please Select---" Then
            MessageBox.Show("Please fill up all fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try

            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM Users WHERE Active = 1 AND ([User Name] = N'" & funReplace(txtUserName.Text) &
                     "' OR [Employee ID] = " & employeeUserID & ")")

                    If dt.Rows.Count > 0 Then
                        MessageBox.Show("User name already exist.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If Trim(txtPassword.Text) <> Trim(txtConfirmPassword.Text) Then
                        MessageBox.Show("Password and confirm password does not much!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If Trim(txtPassword.Text) = "" Or Trim(txtConfirmPassword.Text) = "" Then
                        MessageBox.Show("Empty password or confirm password is invalid.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    strSQL = "INSERT INTO Users ([Employee ID], [User Name], Password, [User Access ID], Active, [Created By], [Created Date]) " &
                        "VALUES (" & employeeUserID &
                        ", N'" & funReplace(txtUserName.Text) &
                        "', N'" & funEncrypt(txtPassword.Text) &
                        "', " & lngUserAccessID & ", 1, '" & strUser & "', GETDATE())"
                    strSQL = strSQL + funAuditTrail(Me.Text, "[ADD]", strSQL, "")

                    boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                Else

                    dt = funExecuteQuery("SELECT ID " &
                                                        "FROM Users WHERE (Active = 1) AND " &
                                                        "(ID <> " & dgUser.Item("ID", dgUser.CurrentRow.Index).Value &
                                                        ") AND ([User Name] = '" & funReplace(txtUserName.Text) &
                                                        "') AND [Employee ID] = " & employeeUserID & "")

                    If dt.Rows.Count > 0 Then
                        MessageBox.Show("User name already exist.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If Trim(txtPassword.Text) <> Trim(txtConfirmPassword.Text) Then
                        MessageBox.Show("Password and confirm password does not much!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    strSQL = "UPDATE Users " &
                        "SET [Employee ID] = " & employeeUserID & ", [User Name] = N'" & funReplace(txtUserName.Text) &
                        "'" & IIf(Trim(txtPassword.Text) <> "", ", Password = N'" & funEncrypt(txtPassword.Text) & "'", "") &
                        ", [User Access ID] = " & lngUserAccessID & ", [Created By] = '" & strUser & "', [Created Date] = GETDATE()" &
                        "WHERE (ID = " & dgUser.Item("ID", dgUser.CurrentRow.Index).Value & ")"
                    strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", strSQL, "")

                    boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                End If

                If boolExecuteNoneQuery Then
                    sub_frmLoad()
                    MessageBox.Show("Data Saved.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    If strSourceForm = frmAllocation.Text Then
                        frmAllocation.subUserComboBoxLoad()
                    End If
                End If

            End If

        Catch ex As Exception
            MsgBox(ex.Message.ToString, MsgBoxStyle.OkOnly, "System Message")
        End Try
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        sub_frmLoad()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub txtUserName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUserName.GotFocus
        txtUserName.SelectAll()
    End Sub

    Private Sub txtPassword_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPassword.GotFocus
        txtPassword.SelectAll()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subDataGridViewLoad(funReplace(txtSearch.Text))
    End Sub

    Private Sub txtConfirm_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtConfirmPassword.GotFocus
        txtConfirmPassword.SelectAll()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "user"
        dialogPayable.strType = "EmployeeUser"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub
    Public Sub LoadCommunityTaxCertificateEmployeeUser(customerID As Integer)
        strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, b.Name, a.[Street Address], c.Name as 'Barangay', d.Name As 'Municipality', e.Name As 'Region', a.[ZIP Code]  " &
                 "FROM Employee AS a " &
                 "Inner Join Department As b on a.[Department ID] = b.ID " &
                 "LEFT Join Barangay as c on a.[Barangay ID] = c.ID " &
                 "LEFT Join Municipality as d on a.[Municipality ID] = d.Code " &
                 "LEFT Join Region as e on a.[Region ID] = e.Code " &
                 "WHERE a.ID = @ID "
        Dim parameters() As SqlParameter = {
    New SqlParameter("@ID", customerID)
    }

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)
        Dim row As DataRow = dt.Rows(0)
        Dim fullName As String = row("First Name") & ", " & row("Middle Name") & ", " & row("Last Name")
        Dim tin As String = row("TIN").ToString()
        Dim birthdate As String = row("Name").ToString()
        txtFirstName.Text = $"{fullName} - {tin}  -  {birthdate}"



    End Sub
    Private Sub btnUserAccess_Click(sender As Object, e As EventArgs) Handles btnUserAccess.Click
        If funAccess(2, "[View]") Then
            strSourceForm = Me.Text
            If frmUserAccess.Visible Then
                frmUserAccess.Dispose()
            End If
            frmUserAccess.ShowDialog()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub cbxUserAccess_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxUserAccess.SelectedIndexChanged
        If cbxUserAccess.Text <> "---Please Select---" Then
            strSQL = "SELECT ID FROM [User Access] WHERE (Active = 1) AND (Description = '" & funReplace(cbxUserAccess.Text) & "')"

            dt = funExecuteQuery(strSQL)

            If dt.Rows.Count > 0 Then lngUserAccessID = dt.Rows(0)("ID")
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subDataGridViewLoad(funReplace(txtSearch.Text))
        End If
    End Sub
End Class