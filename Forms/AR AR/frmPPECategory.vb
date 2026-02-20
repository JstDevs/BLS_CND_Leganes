Imports System.Runtime.CompilerServices.RuntimeHelpers

Public Class frmPPECategory



    Dim strSQL As String
        Dim dt As DataTable
        Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
        Dim lngDataGridIndex As Long

        Dim lngAccessID As Long = 5
    Dim strTable As String = "PPE Category"

    Private Sub frmPPECategoryLoad_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0


        SetPanelBackgroundImages()

        txtSearch.Text = ""
        PPECategoryFormLoad()
        dgList.ForeColor = Color.Black
    End Sub

    Private Sub frmPPECategory_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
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

    Private Sub PPECategoryFormLoad()
        txtName.Text = ""
        subDataGridViewLoad(funReplace(txtSearch.Text))
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subDataGridViewLoad(ByVal search_param As String)
        strSQL = "SELECT c.ID AS ID, 
                 COUNT(CASE WHEN p.Active = 1 THEN 1 END) AS Items, 
                 c.Name AS Name
          FROM [" & strTable & "] AS c
          LEFT JOIN PPE AS p ON c.ID = p.[Category ID] 
          WHERE c.Active = 1 
          AND c.Name LIKE N'%" & search_param & "%' 
          GROUP BY c.ID, c.Name 
          ORDER BY c.Name"

        Debug.WriteLine(strSQL)

        dt = funExecuteQuery(strSQL)

        If dt IsNot Nothing Then
            boolDataGridViewCellClick = False
            dgList.DataSource = dt
            boolDataGridViewCellClick = True
            subDataGridViewCellClick()
        Else
            MessageBox.Show("No data found.")
            Exit Sub
        End If

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If

        If dgList.Rows.Count > 0 AndAlso Not dgList.CurrentCell Is Nothing AndAlso lngDataGridIndex < dt.Rows.Count Then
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
            .Columns("Items").Width = 100
            .Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            End With
        End Sub

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            If funAccess(lngAccessID, "[Add]") Then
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
                strSQL = "UPDATE [" & strTable & "] SET Active = 0, [Modified Date] = GETDATE(), [Modified By] = '" & strUser &
                                     "' WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL), "")
                    boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)
                    If boolExecuteNoneQuery Then
                        lngDataGridIndex = 0
                    PPECategoryFormLoad()
                    MessageBox.Show("Deleted successfully!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If

            Else
                MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            If txtName.Text = "" Then
                MessageBox.Show("Please fill-up Name.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            Try
                If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM [" & strTable & "] WHERE ((Name =N'" & funReplace(txtName.Text) &
                                                            "')) AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                            txtName.Focus()
                        MessageBox.Show("Category Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                        Else
                        strSQL = "INSERT INTO [" & strTable & "] (Name, Active, [Created By], [Created Date]) " &
                                 "VALUES (N'" & funReplace(txtName.Text) &
                                 "', 1, '" & strUser & "', GETDATE())"
                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL), "")
                        End If
                    Else

                    dt = funExecuteQuery("SELECT ID FROM [" & strTable & "] WHERE ((Name = N'" & funReplace(txtName.Text) &
                                                            "')) AND (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value &
                                                            ") AND (Active = 1)")

                    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Category Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "UPDATE [" & strTable & "] SET Name = '" & funReplace(txtName.Text) &
                                 "', [Modified By] = '" & strUser & "', [Modified Date] = GETDATE() " &
                                 "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                        strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL), "")
                        End If

                    End If

                    boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                    If boolExecuteNoneQuery Then
                    PPECategoryFormLoad()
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
        PPECategoryFormLoad()
    End Sub

        Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
            Close()
        End Sub

        Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
            subDataGridViewLoad(funReplace(txtSearch.Text))
        End Sub

        Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
            If boolDataGridViewCellClick Then
                subDataGridViewCellClick()
            End If
        End Sub

        Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            txtName.Text = dgList.Item("Name", dgList.CurrentRow.Index).Value
        End If
    End Sub

        Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
            If e.KeyCode = Keys.Enter Then
                subDataGridViewLoad(funReplace(txtSearch.Text))
            End If
        End Sub
    End Class