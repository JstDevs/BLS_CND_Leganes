Imports System.Data.SqlClient
Imports System.Runtime.CompilerServices.RuntimeHelpers

Public Class frmBudgetChange
    Dim strSQL, strSQLupdate As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 3
    Dim strTable As String = "[Budget Change]"
    Dim varBudgetOrigin, varBudgetDestination, varAmount, varBudgetType, varBudgetChange, varBudgetoChange As String


    Private Sub frmDepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0

        txtSearch.Text = ""
        subFormLoad()
        subComboBoxLoad("Name", "[Budget Type]", cbxBudgetType)
        subComboBoxLoad("Name", "[Budget]", cbxTargetBudget)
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

    Private Sub frmDepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If varBudgetOrigin <> txtBudgetOrigin.Text Or varBudgetDestination <> txtBudgetDestination.Text Then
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
        subDataGridViewLoad()
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, a.[Budget ID], b.Name AS 'Budget', a.[Budget Type ID], c.Name AS 'Budget Type', " &
         "a.[Budget From], a.[Budget To], a.Amount " &
         "FROM " & strTable & " AS a " &
         "INNER JOIN Budget AS b ON a.[Budget ID] = b.ID " &
         "INNER JOIN [Budget Type] AS c ON a.[Budget Type ID] = c.ID " &
         "WHERE (a.Active = 1) " &
         "ORDER BY b.Name"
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
            .Columns("ID").Visible = False
            .Columns("Budget").Width = 200
            .Columns("Budget Type").Width = 350
        End With
    End Sub

    Private Sub dgList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            varBudgetoChange = dgList.Item("Budget", dgList.CurrentRow.Index).Value
            cbxTargetBudget.Text = varBudgetoChange
            varBudgetOrigin = dgList.Item("Budget To", dgList.CurrentRow.Index).Value
            txtBudgetOrigin.Text = varBudgetOrigin
        End If
    End Sub
    Private Sub subClearFields()
        txtBudgetOrigin.Text = ""
        txtBudgetDestination.Text = ""
        txtAmount.Text = ""
        cbxBudgetType.Text = ""
        cbxTargetBudget.Text = ""

    End Sub
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            subClearFields()
            txtSearch.Text = ""
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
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
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        subFormLoad()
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

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If cbxTargetBudget.Text = "" Then
            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try


            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim parameters() As SqlParameter

                If boolAdd Then
                    strSQLupdate = "INSERT INTO " & strTable & " ([Budget ID], [Budget Type ID], [Budget From], [Budget To], Amount, Active, [Created By], [Created Date]) " &
                               "VALUES (@BudgetID, @BudgetTypeID, @BudgetFrom, @BudgetTo, @Amount, 1, @CreatedBy, GETDATE())"
                Else
                    strSQLupdate = "UPDATE " & strTable & " SET " &
                               "[Budget ID] = @BudgetID, " &
                               "[Budget Type ID] = @BudgetTypeID, " &
                               "[Budget From] = @BudgetFrom, " &
                               "[Budget To] = @BudgetTo, " &
                               "[Amount] = @Amount, " &
                               "Active = 1, " &
                               "[Modify By] = @CreatedBy, " &
                               "[Modify Date] = GETDATE() " &
                               "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ") "

                End If

                parameters = {
                New SqlParameter("@BudgetID", funGetID("Name", "[Budget]", cbxTargetBudget)),
                New SqlParameter("@BudgetTypeID", funGetID("Name", "[Budget Type]", cbxBudgetType)),
                New SqlParameter("@BudgetFrom", txtBudgetOrigin.Text),
                New SqlParameter("@BudgetTo", txtBudgetDestination.Text),
                New SqlParameter("@Amount", txtAmount.Text),
                New SqlParameter("@CreatedBy", strUser)
            }
                boolExecuteNoneQuery = funExecuteNoneQueryImage(strSQLupdate, parameters)
                If boolExecuteNoneQuery Then
                    subFormLoad()
                    strSQL = strSQL + funAuditTrail(Me.Text, If(boolAdd, "ADD", "EDIT"), funReplace(strSQLupdate), "")
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub
    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Budget like '%" & txtSearch.Text & "%' OR Budget Type like '%" & txtSearch.Text & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If


    End Sub
    Private Sub btnSearch_Click_1(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub
End Class