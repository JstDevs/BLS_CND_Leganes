Imports System.Data.SqlClient
Imports System.Text

Public Class frmFiscalYear
    Dim strSQL, strSQLupdate As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 18
    Dim strTable As String = "[Fiscal Year]"
    Dim varCode, varName As String
    Dim varYear, varMonthStart, varMonthEnd As Object

    Private Sub frmDepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0
        SetPanelBackgroundImages()

        subDate()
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
    Private Sub subDate()


        nudYear.Minimum = 1900
        nudYear.Maximum = 2200
        nudYear.Value = DateTime.Now.Year

        For month As Integer = 1 To 12
            cbxMonthStart.Items.Add(New DateTime(2000, month, 1).ToString("MMMM"))
            cbxMonthEnd.Items.Add(New DateTime(2000, month, 1).ToString("MMMM"))
        Next

        cbxMonthStart.SelectedIndex = 1
        cbxMonthEnd.SelectedIndex = 1
    End Sub

    Private Sub frmDepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If varCode <> txtCode.Text Or varName <> txtName.Text Then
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
    Private Sub subClearFields()
        nudYear.Value = DateTime.Now.Year
        txtName.Text = ""
        txtCode.Text = ""
        cbxMonthStart.SelectedIndex = 0
        cbxMonthEnd.SelectedIndex = 0
    End Sub
    Private Sub subDataGridViewLoad()
        strSQL = "SELECT ID, Code, Name, Year, [Month Start], [Month End] FROM " & strTable &
        " WHERE (Active = 1) ORDER BY Name"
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
            .Columns("Code").Visible = True
            .Columns("Name").Visible = True
            .Columns("Year").Visible = False
            .Columns("Month Start").Visible = True
            .Columns("Month End").Visible = True
            .Columns("Month Start").Width = 250
            .Columns("Month End").Width = 250
            .Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        End With
    End Sub
    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting
        ' Check if the current column is "Month Start" or "Month End"
        If dgList.Columns(e.ColumnIndex).Name = "Month Start" OrElse dgList.Columns(e.ColumnIndex).Name = "Month End" Then
            If e.Value IsNot Nothing AndAlso IsDate(e.Value) Then
                ' Convert the date to a month name
                Dim dateValue As Date = CDate(e.Value)
                e.Value = dateValue.ToString("MMMM")
                e.FormattingApplied = True
            End If
        End If
    End Sub

    Private Sub dgList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            varCode = dgList.Item("Code", dgList.CurrentRow.Index).Value.ToString()
            txtCode.Text = varCode
            varName = dgList.Item("Name", dgList.CurrentRow.Index).Value.ToString()
            txtName.Text = varName

            Dim yearDate As DateTime = DateTime.Parse(dgList.Item("Year", dgList.CurrentRow.Index).Value.ToString())
            nudYear.Value = yearDate.Year

            Dim monthStartDate As DateTime = DateTime.Parse(dgList.Item("Month Start", dgList.CurrentRow.Index).Value.ToString())
            cbxMonthStart.SelectedIndex = monthStartDate.Month - 1

            Dim monthEndDate As DateTime = DateTime.Parse(dgList.Item("Month End", dgList.CurrentRow.Index).Value.ToString())
            cbxMonthEnd.SelectedIndex = monthEndDate.Month - 1


        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then

            txtSearch.Text = ""
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtCode.Text = ""
            txtName.Text = ""
            nudYear.Value = DateTime.Now.Year
            cbxMonthStart.SelectedIndex = 0
            cbxMonthEnd.SelectedIndex = 11
            txtCode.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtCode.Focus()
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
            If Not funDeleteValidate("[Budget]", "[Fiscal Year ID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Fiscal Year is being used in Budget Form!") Then Exit Sub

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

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()

        If txtCode.Text = "" Or txtName.Text = "" Or cbxMonthEnd.Text = "" Or cbxMonthStart.Text = "" Then
            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Dim year As Integer = nudYear.Value
        Dim monthStart As Integer = cbxMonthStart.SelectedIndex + 1

        Dim monthEnd As Integer = cbxMonthEnd.SelectedIndex + 1

        Dim yearDate As String = New DateTime(year, 1, 1).ToString("yyyy-MM-dd")
        Dim monthStartDate As String = New DateTime(year, monthStart, 1).ToString("yyyy-MM-dd")
        Dim monthEndDate As String = New DateTime(year, monthEnd, 1).ToString("yyyy-MM-dd")

        If monthStart > monthEnd Then
            MessageBox.Show("Starting month cannot be higher than end month.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub

        End If
        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim parameters() As SqlParameter
                If boolAdd Then

                    dt = funExecuteQueryImage("SELECT ID FROM " & strTable & " WHERE (Code = @Code) OR (Name = @Name) AND (Active = 1)",
            New SqlParameter("@Code", txtCode.Text),
            New SqlParameter("@Name", txtName.Text))

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Code or Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQLupdate = "INSERT INTO " & strTable & " (Code, Name, Year, [Month Start], [Month End], Active, [Created By], [Created Date]) " &
                                 "VALUES (@Code, @Name, @Year, @MonthStart, @MonthEnd, 1, @CreatedBy, GETDATE())"
                        parameters = {
                        New SqlParameter("@Code", txtCode.Text),
                        New SqlParameter("@Name", txtName.Text),
                        New SqlParameter("@Year", yearDate),
                        New SqlParameter("@MonthStart", monthStartDate),
                        New SqlParameter("@MonthEnd", monthEndDate),
                        New SqlParameter("@CreatedBy", strUser)
                        }
                        transactionLog.AppendLine("INSERT INTO " & strTable)
                        For Each param As SqlParameter In parameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                    End If

                Else

                    dt = funExecuteQueryImage("SELECT ID FROM " & strTable & " WHERE (Code = @Code) AND (Name = @Name) AND (ID <> @ID) AND (Active = 1)",
            New SqlParameter("@Code", txtCode.Text),
            New SqlParameter("@Name", txtName.Text),
            New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value))


                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Code or Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQLupdate = "UPDATE " & strTable & " SET Code = @Code, Name = @Name, Year = @Year, [Month Start] = @MonthStart, [Month End] = @MonthEnd, [Modify By] = @ModifyBy, [Modify Date] = GETDATE() WHERE (ID = @ID)"
                        parameters = {
                            New SqlParameter("@Code", txtCode.Text),
                            New SqlParameter("@Name", txtName.Text),
                            New SqlParameter("Year", yearDate),
                            New SqlParameter("@MonthStart", monthStartDate),
                            New SqlParameter("@MonthEnd", monthEndDate),
                            New SqlParameter("@ModifyBy", strUser),
                            New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
                        }
                        transactionLog.AppendLine("Update INTO " & strTable)
                        For Each param As SqlParameter In parameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                    End If

                End If

                boolExecuteNoneQuery = funExecuteNoneQueryImage(strSQLupdate, parameters)

                If boolExecuteNoneQuery Then
                    funAuditTrailPlus("Fiscal Year", "sorted in script", transactionLog.ToString(), "")

                    subFormLoad()
                    funAuditTrailPlus("Fiscal Year", "sorted in script", transactionLog.ToString(), "")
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

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub
    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format(" Code like '%" & txtSearch.Text & "%' OR Name like '%" & txtSearch.Text & "%'")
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