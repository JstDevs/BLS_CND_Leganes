Imports System.Data.SqlClient
Imports System.Text.RegularExpressions

Public Class frmBank
    Dim strSQL, strSQLupdate As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim numberPattern As String = "^\d+$"
    Dim lngAccessID As Long = 10
    Dim strTable As String = "Bank"
    Dim varBranchCode, varBranch, varName, varAddress, varAccountNumber, varSwiftCode, varIBAN, varCurrency, varBalance As String
    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0


        SetPanelBackgroundImages()

        txtSearch.Text = ""
        subFormLoad()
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
    Private Sub subclearfields()
        txtBranchCode.Text = ""
        txtBranch.Text = ""
        txtName.Text = ""
        txtAccountNumber.Text = ""
        txtAddress.Text = ""
        txtSwiftCode.Text = ""
        txtIBAN.Text = ""
        cbxCurrency.Text = ""
        txtCurrency.Text = ""
    End Sub
    Private Function funValidate(email As String, validatedEmail As TextBox, validator As String, aliasName As String)

        If Regex.IsMatch(email, validator) Then
            validatedEmail.BackColor = SystemColors.Window
            validatedEmail.ForeColor = SystemColors.WindowText
            Return True
        Else
            validatedEmail.BackColor = Color.LightCoral
            validatedEmail.ForeColor = Color.Black
            MessageBox.Show($"Invalid format for {aliasName}.", "Validation Result", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
    End Function

    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If varBranchCode <> txtBranchCode.Text Or varBranch <> txtBranch.Text Or varName <> txtName.Text _
            Or varAddress <> txtAddress.Text Or varAccountNumber <> txtAccountNumber.Text Or varSwiftCode <> txtSwiftCode.Text _
            Or varIBAN <> txtIBAN.Text Or varCurrency <> cbxCurrency.Text Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            Else
                Me.Dispose()
            End If
        Else
            Me.Dispose()
        End If
    End Sub

    Private Sub subFormLoad()
        txtName.Text = ""
        subComboBoxLoadforTwoColumn("ID", "Code", "Name", "Currency", cbxCurrency, txtCurrency)
        subDataGridViewLoad()
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, a.[Branch Code], a.Branch, a.Name, a.Address, a.[Account Number], a.Balance, a.IBAN, a.[Swift Code], a.[Currency ID], b.Code AS 'Currency' " &
        " FROM " & strTable & " As a" &
        " INNER JOIN [Currency] As b On a.[Currency ID] = b.ID " &
        "WHERE (a.Active = 1) ORDER BY a.Name"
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
    Private Sub subComboBoxLoadforTwoColumn(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
        Try
            strSQL = "SELECT " & strDatabaseID & ", " & strDatabaseColumn & ", " & strDatabaseColumnTwo & " FROM " & strDatabaseTable & " WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            Dim columnMapping As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                    columnMapping(columnValue) = columnTwoValue
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
                txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())
            End If
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedValue As String = cbxParam.SelectedItem.ToString()
                                                          If columnMapping.ContainsKey(selectedValue) Then
                                                              txtDisplay.Text = columnMapping(selectedValue)
                                                          End If
                                                      End Sub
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

    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Branch Code").Width = 200
            .Columns("Branch").Width = 350
            .Columns("Name").Width = 350
            .Columns("Address").Width = 350
            .Columns("Account Number").Width = 350
            .Columns("Balance").Width = 100
            .Columns("IBAN").Width = 350
            .Columns("Swift Code").Width = 350
            .Columns("Currency ID").Width = 80
            .Columns("Currency").Width = 80

        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            subclearfields()
            txtSearch.Text = ""
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtName.Text = ""
            txtName.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtName.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then

            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE " & strTable & " SET Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser &
                                     "' WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL), "")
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
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
    End Function
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtName.Text = "" Or txtBranchCode.Text = "" Or txtBranch.Text = "" Or txtAccountNumber.Text = "" Or txtAddress.Text = "" Or txtSwiftCode.Text = "" Or txtIBAN.Text = "" Or cbxCurrency.Text = "" Then

            MessageBox.Show("Please fill-up Name.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If


        Try
            Dim parameters() As SqlParameter
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQueryImage("SELECT ID FROM " & strTable & " WHERE (Branch = @Name) AND (Active = 1)",
                    New SqlParameter("@Name", txtBranch.Text))
                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQLupdate = "INSERT INTO " & strTable & " ([Branch Code], Branch, Name, Address, [Account Number], IBAN, [Swift Code], [Currency ID], Active, [Created By], [Created Date], [Balance]) " &
                                 "VALUES (@BranchCode, @Branch, @Name, @Address, @AccountNumber, @IBAN, @SwiftCode, @CurrencyID, 1, @CreatedBy, GETDATE(), @Balance)"
                        parameters = {
                            New SqlParameter("@BranchCode", funReplace(txtBranchCode.Text)),
                            New SqlParameter("@Branch", funReplace(txtBranch.Text)),
                            New SqlParameter("@Name", funReplace(txtName.Text)),
                            New SqlParameter("@Address", funReplace(txtAddress.Text)),
                            New SqlParameter("@AccountNumber", txtAccountNumber.Text),
                            New SqlParameter("@IBAN", txtIBAN.Text),
                            New SqlParameter("@SwiftCode", txtSwiftCode.Text),
                            New SqlParameter("@CurrencyID", funGetID("Code", "Currency", cbxCurrency)),
                            New SqlParameter("@CreatedBy", strUser),
                            New SqlParameter("@Balance", IIf(txtBalance.Text = "", 0.00, txtBalance.Text))
                        }
                    End If

                Else

                    dt = funExecuteQueryImage("SELECT ID FROM " & strTable & " WHERE (Branch = @Name) AND (ID <> @ID) AND (Active = 1)",
                        New SqlParameter("@Name", funReplace(txtBranch.Text)),
                        New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value))

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQLupdate = "UPDATE " & strTable & " SET [Branch Code] = @BranchCode,  Branch = @Branch, Name = @Name, " &
                   "Address = @Address, [Account Number] = @AccountNumber, IBAN = @IBAN, [Swift Code] = @SwiftCode, [Currency ID] = @CurrencyID, " &
                       "[Modify By] = @ModifyBy, [Modify Date] = GETDATE(), [Balance] = @Balance " &
                        "WHERE (ID = @ID)"
                        parameters = {
                            New SqlParameter("@BranchCode", txtBranchCode.Text),
                            New SqlParameter("@Branch", txtBranch.Text),
                            New SqlParameter("@Name", txtName.Text),
                            New SqlParameter("@Address", txtAccountNumber.Text),
                            New SqlParameter("@AccountNumber", txtAccountNumber.Text),
                            New SqlParameter("IBAN", txtIBAN.Text),
                            New SqlParameter("@SwiftCode", txtSwiftCode.Text),
                            New SqlParameter("@CurrencyID", funGetID("Code", "Currency", cbxCurrency)),
                            New SqlParameter("@ModifyBy", strUser),
                            New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                            New SqlParameter("@Balance", IIf(txtBalance.Text = "", 0.00, txtBalance.Text))
                        }

                    End If

                End If

                boolExecuteNoneQuery = funExecuteNoneQueryImage(strSQLupdate, parameters)

                If boolExecuteNoneQuery Then
                    subFormLoad()
                    If boolAdd = True Then


                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQLupdate), "")
                    Else
                        strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQLupdate), "")
                    End If
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    If strSourceForm = frmAllocation.Text Then
                        frmAllocation.subSubdepartmentComboBoxLoad()
                    End If
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBalance.KeyPress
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
            If parts.Length > 1 AndAlso parts(1).Length >= 2 AndAlso textBox.SelectionStart > textBox.Text.IndexOf("."c) Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            Dim currentRowIndex As Integer = dgList.CurrentRow.Index
            Dim selectedRow As DataGridViewRow = dgList.Rows(currentRowIndex)

            varBranchCode = selectedRow.Cells("Branch Code").Value.ToString()
            txtBranchCode.Text = varBranchCode
            varName = selectedRow.Cells("Name").Value.ToString()
            txtName.Text = varName
            varBranch = selectedRow.Cells("Branch").Value.ToString()
            txtBranch.Text = varBranch
            varAddress = selectedRow.Cells("Address").Value.ToString()
            txtAddress.Text = varAddress
            varAccountNumber = selectedRow.Cells("Account Number").Value.ToString()
            txtAccountNumber.Text = varAccountNumber
            varSwiftCode = selectedRow.Cells("Swift Code").Value.ToString
            txtSwiftCode.Text = varSwiftCode
            varIBAN = selectedRow.Cells("IBAN").Value.ToString()
            txtIBAN.Text = varIBAN
            varCurrency = selectedRow.Cells("Currency").Value.ToString
            cbxCurrency.Text = varCurrency
            varBalance = selectedRow.Cells("Balance").Value.ToString
            txtBalance.Text = varBalance
        End If
    End Sub
    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("[Branch Code] like '%" & txtSearch.Text & "%' OR Branch like '%" & txtSearch.Text & "%' OR Address like '%" & txtSearch.Text & "%' OR Name like '%" & txtSearch.Text & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If


    End Sub
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

End Class