Imports System.Data.SqlClient
Imports System.Text
Imports CrystalDecisions.[Shared].Json

Public Class frmItem
    Dim strSQL, strSQLupdate As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim varVatable As Object
    Dim isChecked As Boolean
    Dim lngAccessID As Long = 14
    Dim strTable As String = "Item"
    Dim varName, varCode, varCategory, varChargeAccounts, varTaxCode, varEWT, varUnit As String
    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0

        SetPanelBackgroundImages()

        txtSearch.Text = ""
        subFormLoad()
        subComboBoxLoadforTwoColumnNormalBalance("ID", "Name", "[Chart of Accounts]", cbxChartofAccount)
        subComboBoxLoadforTwoColumn("ID", "Code", "Rate", "[Tax Code]", cbxTaxCode, txtTaxCode)
        subComboBoxLoad("Name", "[Item Unit]", cbxUnit)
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

    Private Sub subComboBoxLoadforTwoColumnNormalBalance(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox)
        Try
            Dim strSQL As String = "SELECT a.[Name] AS 'Chart', a.Description " &
                               "FROM " & strDatabaseTable & " AS a " &
                               "WHERE a.Active = 1"

            Dim dt As DataTable = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            ' Dictionaries to hold chart and description mappings
            Dim columnMapping As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For Each row As DataRow In dt.Rows
                    Dim chartName As String = row("Chart").ToString()
                    Dim description As String = row("Description").ToString()

                    ' Add chart name to ComboBox and store description in the dictionary
                    cbxParam.Items.Add(chartName)
                    columnMapping(chartName) = description
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
            End If

            ' Tooltip to display description on item selection
            Dim toolTip As New ToolTip()
            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedItem As String = cbxParam.SelectedItem.ToString()
                                                          If columnMapping.ContainsKey(selectedItem) Then
                                                              toolTip.SetToolTip(cbxParam, columnMapping(selectedItem))
                                                          End If
                                                      End Sub

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub subComboBoxLoadforTwoColumn(ByVal strDatabaseID As String, ByVal strDatabaseColumn As String, ByVal strDatabaseColumnTwo As String, ByVal strDatabaseTable As String, ByVal cbxParam As ComboBox, ByVal txtDisplay As TextBox)
        Try
            strSQL = "SELECT [" & strDatabaseID & "], [" & strDatabaseColumn & "], [" & strDatabaseColumnTwo & "], Name  FROM " & strDatabaseTable & " WHERE Active = 1"
            dt = funExecuteQuery(strSQL)
            cbxParam.Items.Clear()

            Dim columnMapping As New Dictionary(Of String, String)
            Dim columnMappingDescription As New Dictionary(Of String, String)

            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim columnValue As String = dt.Rows(i)(strDatabaseColumn).ToString()
                    Dim columnTwoValue As String = dt.Rows(i)(strDatabaseColumnTwo).ToString()
                    Dim columnThreeValue As String = dt.Rows(i)("Name").ToString()
                    cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
                    columnMapping(columnValue) = columnTwoValue
                    columnMappingDescription(columnValue) = columnThreeValue
                Next

                If cbxParam.Items.Count > 0 Then
                    cbxParam.SelectedIndex = 0
                End If
                txtDisplay.Text = columnMapping(cbxParam.SelectedItem.ToString())
            End If
            Dim toolTip As New ToolTip()

            AddHandler cbxParam.SelectedIndexChanged, Sub(sender As Object, e As EventArgs)
                                                          Dim selectedValue As String = cbxParam.SelectedItem.ToString()
                                                          If columnMapping.ContainsKey(selectedValue) Then
                                                              txtDisplay.Text = columnMapping(selectedValue)
                                                          End If
                                                          If columnMappingDescription.ContainsKey(selectedValue) Then
                                                              toolTip.SetToolTip(cbxParam, columnMappingDescription(selectedValue))
                                                          End If
                                                      End Sub
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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
    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If varName <> txtName.Text Then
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
        subDataGridViewLoad()
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, a.Code, a.Name, a.[Purchase Or Sales], a.[Charge Account ID], b.Name As 'Charge Account', a.[TAX Code ID], c.Code As 'Tax Code', a.[Unit ID], d.Name As 'Unit', a.EWT, a.Vatable " &
        "FROM " & strTable & " As a " &
        "INNER JOIN [Chart of Accounts] As b On a.[Charge Account ID] = b.ID  " &
        "INNER JOIN [Tax Code] As c On a.[TAX Code ID] = c.ID  " &
        "LEFT JOIN [Item Unit] As d On a.[Unit ID] = d.ID  " &
        "WHERE (a.Active = 1) ORDER BY a.Code"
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
            .Columns("Name").Width = 400
            .Columns("Purchase or Sales").Width = 200
            .Columns("Charge Account").Width = 200
            .Columns("Unit").Width = 200
            .Columns("Tax Code").Width = 200
            .Columns("EWT").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Vatable").Visible = False
            .Columns("Charge Account ID").Visible = False
            .Columns("Tax Code ID").Visible = False
            .Columns("Unit ID").Visible = False
        End With
    End Sub
    Private Sub subClearFields()
        txtCode.Text = ""
        txtName.Text = ""

        cbxChartofAccount.Text = ""
    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            subClearFields()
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
    Private Function funDeleteValidate(dbTable As String, dbColumn As String, selectedRow As Object, aliasNmae As String)

        dt = funExecuteQuery("SELECT ID FROM " & dbTable & " WHERE (" & dbColumn & " = '" & selectedRow &
                                                    "') AND (Active = 1)")

        If dt.Rows.Count > 0 Then
            MessageBox.Show($"{aliasNmae}", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Return False

        Else
            Return True
        End If


    End Function
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then
            If dgList.Item(0, dgList.CurrentRow.Index).Value = 4 Then
                MessageBox.Show("Delete Restricted for This Item", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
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

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        If txtName.Text = "" Or txtCode.Text = "" Or cbxChartofAccount.Text = "" Then
            MessageBox.Show("Please fill-up Name.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim parameters() As SqlParameter
                If boolAdd Then

                    dt = funExecuteQueryImage("SELECT * FROM " & strTable & " WHERE (Name = @Name) AND (Active = 1)",
                                New SqlParameter("@Name", txtName.Text))


                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQLupdate = "INSERT INTO " & strTable & " (Code, Name, [Purchase or Sales], [Charge Account ID], [TAX Code ID], [Unit ID], EWT, Active, [Created By], [Created Date], Vatable) " &
                                 "VALUES (@Code, @Name, @Type, @ChargeAccountID, @TaxCode, @Unit, @NormalBalance, 1, @User, GETDATE(), @Vatable)"

                    End If

                Else

                    dt = funExecuteQueryImage("SELECT ID FROM " & strTable & " WHERE (Name = @Name) AND (ID <> @ID) AND (Active = 1) ",
                                New SqlParameter("@Name", txtName.Text),
                                New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value))

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQLupdate = "UPDATE " & strTable & " SET Code = @Code, Name = @Name, [Purchase or Sales] = @Type, [Charge Account ID] = @ChargeAccountID, [TAX Code ID] = @TaxCode, [Unit ID] = @Unit, EWT = @NormalBalance, Active = 1, [Modify By] = @User, [Modify Date] = GETDATE() WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ") "

                    End If

                End If
                parameters = {
                New SqlParameter("@Code", txtCode.Text),
                New SqlParameter("@Name", txtName.Text),
                New SqlParameter("@Type", cbxType.Text),
                New SqlParameter("@ChargeAccountID", funGetIDInnerJoin("Name", "Chart of Accounts", cbxChartofAccount)),
                New SqlParameter("@TaxCode", funGetID("Code", "Tax Code", cbxTaxCode)),
                New SqlParameter("@Unit", If(cbxType.Text = "Inventory", funGetID("Name", "Item Unit", cbxUnit), 0)),
                New SqlParameter("@NormalBalance", txtEWT.Text),
                New SqlParameter("@User", strUser),
                New SqlParameter("@Vatable", If(checkboxVatable.Checked, 1, 0))
                }

                transactionLog.AppendLine("UPDATE/ADD " & "Transaction Table" & strSQLupdate)
                For Each param As SqlParameter In parameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                boolExecuteNoneQuery = funExecuteNoneQueryImage(strSQLupdate, parameters)

                If boolExecuteNoneQuery Then
                    subFormLoad()
                    funAuditTrailPlus("Item", "sorted in script", transactionLog.ToString(), "")

                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                End If

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Function funGetIDInnerJoin(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As String
        If boolDataGridViewCellClick Then
            Dim strSQL As String = "SELECT a.ID " &
                               "FROM [" & strDatabaseTable & "] AS a " &
                               "WHERE a.[" & strDatabaseColumn & "] = @columnValue"

            Dim parameters() As SqlParameter = {
            New SqlParameter("@columnValue", cbxParam.Text)
        }

            Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

            If dt.Rows.Count > 0 Then
                Return dt.Rows(0)("ID").ToString
            Else
                Return -1 ' Return -1 if no matching ID is found
            End If
        End If
        Return -1 ' Return -1 if boolDataGridViewCellClick is False
    End Function

    Private Sub cbxType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxType.SelectedIndexChanged
        Label9.Visible = False
        cbxUnit.Visible = False
        cbxUnit.Text = ""
        If cbxType.Text = "Inventory" Then
            Label9.Visible = True
            cbxUnit.Visible = True
            cbxUnit.SelectedIndex = 0
        End If
    End Sub

    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = N'" & cbxParam.Text & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
    End Function
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub
    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtSearch.Text & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If


    End Sub
    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            varName = dgList.Item("Name", dgList.CurrentRow.Index).Value
            txtName.Text = varName
            varCode = dgList.Item("Code", dgList.CurrentRow.Index).Value
            txtCode.Text = varCode
            varCategory = dgList.Item("Purchase or Sales", dgList.CurrentRow.Index).Value
            cbxType.Text = varCategory
            varChargeAccounts = dgList.Item("Charge Account", dgList.CurrentRow.Index).Value
            cbxChartofAccount.Text = varChargeAccounts
            varTaxCode = dgList.Item("Tax Code", dgList.CurrentRow.Index).Value
            cbxTaxCode.Text = varTaxCode
            varEWT = dgList.Item("EWT", dgList.CurrentRow.Index).Value
            txtEWT.Text = varEWT
            varUnit = dgList.Item("Unit", dgList.CurrentRow.Index).Value.ToString
            cbxUnit.Text = varUnit

            varVatable = dgList.Item("Vatable", dgList.CurrentRow.Index).Value
            isChecked = varVatable
            If isChecked = True Then
                checkboxVatable.Checked = True
            Else
                checkboxVatable.CheckState = False
            End If
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub
End Class