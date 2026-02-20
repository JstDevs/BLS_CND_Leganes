Public Class frmJobPlaceOfAssignment

    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 15
    Dim strDatabaseTable As String = "JobPlaceOfAssignment"

    Private Sub Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0

        txtSearch.Text = ""
        subFormLoad()
    End Sub

    Private Sub Form_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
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

    Private Sub subFormLoad()
        txtDescription.Text = ""
        subDataGridViewLoad(funReplace(txtSearch.Text))
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subArrangeGrid()
        With dgList
            .Columns("ID").Visible = False
            .Columns("Description").Width = 450
        End With
    End Sub

    Private Sub subDataGridViewLoad(ByVal search_param As String)
        strSQL = "SELECT ID, Description FROM " & strDatabaseTable &
        " WHERE (Active = 1) And (Description Like N'%" & search_param & "%') ORDER BY Description"
        dt = funExecuteQueryMobileApp(strSQL)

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

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            txtDescription.Text = dgList.Item("Description", dgList.CurrentRow.Index).Value
        End If
    End Sub

    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Description like '%" & txtSearch.Text & "%'")
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtDescription.Text = ""
            txtDescription.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtDescription.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then
            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE " & strDatabaseTable & " SET Active = 0, [CreatedDate] = GETDATE(), [CreatedBy] = '" & strUser &
                                     "' WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL))
                boolExecuteNoneQuery = funExecuteNoneQueryMobileApp(strSQL)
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
        If txtDescription.Text = "" Then
            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQueryMobileApp("SELECT ID FROM " & strDatabaseTable & " WHERE " &
                                         "(Description = N'" & funReplace(txtDescription.Text) &
                                                            "') AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtDescription.Focus()
                        MessageBox.Show("Description already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQL = "INSERT INTO " & strDatabaseTable & " (Description, Active, [CreatedBy], [CreatedDate]) " &
                                 "VALUES (N'" & funReplace(txtDescription.Text) &
                                 "', 1, '" & strUser & "', GETDATE())"
                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL))

                    End If

                Else

                    dt = funExecuteQueryMobileApp("SELECT ID FROM " & strDatabaseTable & " WHERE (Description = N'" & funReplace(txtDescription.Text) &
                                                            "') AND (ID <> " & dgList.Item("ID", dgList.CurrentRow.Index).Value &
                                                            ") AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtDescription.Focus()
                        MessageBox.Show("Description already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQL = "UPDATE " & strDatabaseTable & " SET Description = '" & funReplace(txtDescription.Text) &
                                 "', [CreatedBy] = '" & strUser & "', [CreatedDate] = GETDATE() " &
                                 "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                        strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL))
                    End If

                End If

                boolExecuteNoneQuery = funExecuteNoneQueryMobileApp(strSQL)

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

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub
End Class