Imports System.Text.RegularExpressions
Imports MS.Internal

Public Class frmFunds

    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolMake, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 42
    Dim strTable As String = "[Funds]"
    Dim numberPattern As String = "^\d+$"
    Dim varCode, varName, varAmount, varDescription As String

    Private Sub frmFunds_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting

        SetPanelBackgroundImages()

        Top = 0
        Left = 0

        txtSearch.Text = ""
        subFormLoad()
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
        txtCode.Text = ""
        txtName.Text = ""
        txtAmount.Text = "0.00"
        subDataGridViewLoad()
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        boolMake = True
        txtSearch.Focus()
        dgList.ForeColor = Color.Black
    End Sub
    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Original Amount"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub
    Private Sub subDataGridViewLoad()
        strSQL = "SELECT ID, Code, Name, Description, [Original Amount] FROM " & strTable &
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
            .Columns("Code").Width = 100
            .Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Original Amount").Width = 200
            .Columns("Description").Width = 200
        End With
    End Sub

    Private Sub dgList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            varCode = dgList.Item("Code", dgList.CurrentRow.Index).Value
            txtCode.Text = varCode
            varName = dgList.Item("Name", dgList.CurrentRow.Index).Value
            txtName.Text = varName
            varAmount = dgList.Item("Original Amount", dgList.CurrentRow.Index).Value
            txtAmount.Text = Double.Parse(varAmount).ToString("#,0.00")
            varDescription = dgList.Item("Description", dgList.CurrentRow.Index).Value
            txtDescription.Text = varDescription
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtSearch.Text = ""
            txtCode.Text = ""
            txtName.Text = ""
            txtDescription.Text = ""
            txtAmount.Text = "0.00"
            txtCode.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            boolMake = True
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
        boolMake = False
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

    Private Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged
        If boolMake Then
            ' Remove any non-numeric characters (if any)
            Dim input As String = txtAmount.Text
            input = String.Concat(input.Where(AddressOf Char.IsDigit))

            ' Handle cases where input length is 2 or more digits
            If input.Length > 2 Then
                ' If input is greater than 2 digits, insert the decimal point correctly
                input = input.Insert(input.Length - 2, ".")
            Else
                ' If input is less than 3 digits, assume it's a decimal fraction
                input = "0." & input.PadLeft(2, "0"c)
            End If

            ' Convert the numeric string to a Double
            Dim value As Double
            If Double.TryParse(input, value) Then
                ' Format the value with commas for thousands separator and 2 decimal places
                input = value.ToString("#,0.00")
            End If

            ' Set the formatted value back to the textbox
            txtAmount.Text = input
            txtAmount.SelectionStart = txtAmount.Text.Length ' Keep the cursor at the end
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtCode.Text = "" Or txtName.Text = "" Or txtAmount.Text = "" Then
            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        'If Not ValidateEmail(txtAmount.Text, txtAmount, numberPattern, "Number of Days") Then Exit Sub

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Code = N'" & funReplace(txtCode.Text) &
                                                        "') OR (Name = N'" & funReplace(txtName.Text) &
                                                        "') AND (Description = '" & funReplace(txtDescription.Text) &
                                                        "') AND ([Original Amount] = " & Decimal.Parse(txtAmount.Text) &
                                                        ")) AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Code or Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQL = "INSERT INTO " & strTable & " ([Link ID], Code, Name, Description, [Original Amount], Balance, Total, Active) " &
                             "VALUES ('" & funGetServerDateTime.ToString("MMddyyyyHHmmssffff") &
                             "', N'" & funReplace(txtCode.Text) &
                             "', N'" & funReplace(txtName.Text) &
                             "', N'" & funReplace(txtDescription.Text) &
                               "', " & Decimal.Parse(txtAmount.Text) &
                               ", " & Decimal.Parse(txtAmount.Text) &
                               ", " & Decimal.Parse(txtAmount.Text) &
                             ", 1)"
                        'strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL))

                    End If

                Else

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Code = N'" & funReplace(txtCode.Text) &
                                                        "') OR (Name = N'" & funReplace(txtName.Text) &
                                                        "') AND (Description = N'" & funReplace(txtDescription.Text) &
                                                        "') AND ([Original Amount] = " & Decimal.Parse(txtAmount.Text) &
                                                        ")) AND (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value &
                                                        ") AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Code or Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        strSQL = "UPDATE " & strTable & " SET Code = '" & funReplace(txtCode.Text) &
                             "', Name = '" & funReplace(txtName.Text) &
                             "', Description = '" & funReplace(txtDescription.Text) &
                             "', [Original Amount] = " & Decimal.Parse(txtAmount.Text) &
                             ", [Balance] = " & Decimal.Parse(txtAmount.Text) &
                             ", [Total] = " & Decimal.Parse(txtAmount.Text) &
                             "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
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
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtSearch.Text & "%' Or Code like '%" & txtSearch.Text & "%' Or convert([Original Amount], 'System.String') like '%" & txtSearch.Text & "%'")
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
End Class