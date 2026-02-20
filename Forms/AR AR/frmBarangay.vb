Public Class frmBarangay
    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 6
    Dim strTable As String = "Barangay"
    Dim varName, varMunicipality, varProvince, varRegion As String
    Dim provinceCode, regionCode, municipalityCode As String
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
        subComboBoxLoad("Name", "Municipality", cbxMunicipality)
        subDataGridViewLoad()
        subArrangeGrid()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub


    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT ID, " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            cbxParam.DataSource = dt  ' ✅ Bind DataTable directly
            cbxParam.DisplayMember = strDatabaseColumn  ' ✅ Show Name in ComboBox
            cbxParam.ValueMember = "ID"  ' ✅ Store ID as Value
            cbxParam.SelectedIndex = 0
        End If
    End Sub

    'Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
    '    strSQL = "SELECT ID, " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

    '    dt = funExecuteQuery(strSQL)

    '    cbxParam.Items.Clear()
    '    If dt.Rows.Count > 0 Then
    '        For i = 0 To dt.Rows.Count - 1
    '            cbxParam.Items.Add(dt.Rows(i)("Name") & "")
    '        Next
    '        cbxParam.SelectedIndex = 0
    '    End If
    'End Sub
    Private Sub cbxMunicipality_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxMunicipality.SelectedIndexChanged
        ' Ensure selected item is not empty
        If cbxMunicipality.SelectedIndex <> -1 AndAlso cbxMunicipality.SelectedValue IsNot Nothing Then
            ' ✅ Fix: Convert SelectedValue to Long
            Dim municipalityID As Long
            If Long.TryParse(cbxMunicipality.SelectedValue.ToString(), municipalityID) Then

                Dim provinceID As Long = 0
                Dim regionID As Long = 0
                Dim provinceName As String = ""
                Dim regionName As String = ""
                municipalityCode = ""
                provinceCode = ""
                regionCode = ""

                strSQL = "SELECT [Province Code], [Code] FROM Municipality WHERE ID = " & municipalityID
                dt = funExecuteQuery(strSQL)
                If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)("Province Code")) Then
                    provinceID = CLng(dt.Rows(0)("Province Code"))
                    municipalityCode = CLng(dt.Rows(0)("Code"))
                    provinceCode = CLng(dt.Rows(0)("Province Code"))
                End If

                ' Step 2: Get Province Name & Region ID from Province Table
                strSQL = "SELECT Name, [Region Code] FROM Province WHERE Code = " & provinceID
                dt = funExecuteQuery(strSQL)
                If dt.Rows.Count > 0 Then
                    provinceName = dt.Rows(0)("Name").ToString()
                    regionID = CLng(dt.Rows(0)("Region Code"))
                    regionCode = CLng(dt.Rows(0)("Region Code"))
                End If

                ' Step 3: Get Region Name from Region Table
                strSQL = "SELECT Name FROM Region WHERE Code = " & regionID
                dt = funExecuteQuery(strSQL)
                If dt.Rows.Count > 0 Then
                    regionName = dt.Rows(0)("Name").ToString()
                End If

                ' Step 4: Assign values to textboxes
                txtProvince.Text = provinceName
                txtRegion.Text = regionName
            End If
        End If
    End Sub



    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, d.[Name] as Region, c.[Name] as Province, b.[Name] as Municipality, a.Name as Barangay FROM " & strTable & " a " &
            "left join [Municipality] b on a.[Municipality Code] = b.Code " &
            "left join [Province] c on a.[Province Code] = c.Code " &
            "left join [Region] d on a.[Region Code] = d.Code " &
            "WHERE (a.Active = 1) ORDER BY d.[Name]"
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
            .Columns("Region").Width = 200
            .Columns("Province").Width = 200
            .Columns("Municipality").Width = 200
            .Columns("Barangay").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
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
            If Not funDeleteValidate("[Customer]", "[Barangay ID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Barangay is being used in Customer Form!") Then Exit Sub
            If Not funDeleteValidate("[Employee]", "[Barangay ID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Barangay is being used in Employee Form!") Then Exit Sub
            If Not funDeleteValidate("[Vendor]", "[BarangayID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Barangay is being used in Vendor Form!") Then Exit Sub
            If Not funDeleteValidate("[LGU]", "[Barangay ID]", dgList.Item(0, dgList.CurrentRow.Index).Value, "Barangay is being used in LGU Maintenance Form!") Then Exit Sub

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
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & funReplace(cbxParam.Text) & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        Else
            Return 0
        End If

    End Function
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtName.Text = "" Then
            MessageBox.Show("Please fill-up Name.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If municipalityCode = "" Or provinceCode = "" Or regionCode = "" Then
            MessageBox.Show("Please Select Valid Municipality.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE Name = N'" & funReplace(txtName.Text) & "' " &
                     "AND Active = 1 AND [Municipality Code] = '" & municipalityCode & "'")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else

                        Dim dtMaxID As DataTable = funExecuteQuery("SELECT ISNULL(MAX(TRY_CAST([Barangay Code} AS INT)), 0) + 1 FROM " & strTable)

                        Dim idCode As String = "1" ' Default value

                        If dtMaxID.Rows.Count > 0 AndAlso Not IsDBNull(dtMaxID.Rows(0)(0)) Then
                            idCode = dtMaxID.Rows(0)(0).ToString()
                        End If


                        strSQL = "INSERT INTO " & strTable & " ([Municipality Code] , [Province Code], [Region Code], Name, [Barangay Code], Active, [Created By], [Created Date]) " &
                            "VALUES ('" & municipalityCode & "', '" & provinceCode & "', '" & regionCode & "', N'" & funReplace(txtName.Text) &
                            "', '" & idCode & "' , 1, '" & strUser & "', GETDATE())"
                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL), "")
                    End If

                Else

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Name = N'" & funReplace(txtName.Text) &
                                                        "')) AND (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value &
") AND (Active = 1) AND [Municipality Code] = '" & municipalityCode & "'")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "UPDATE " & strTable & " SET [Municipality Code] = " & municipalityCode & ", Name = '" & funReplace(txtName.Text) &
                             "', [Province Code] = '" & provinceCode & "', [Region Code] = '" & regionCode & "',  [Created By] = '" & strUser & "', [Created Date] = GETDATE() " &
                             "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                        strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL), "")
                    End If

                End If

                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                If boolExecuteNoneQuery Then
                    subFormLoad()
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

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub
    Private Sub subSearch()
        Dim searchQuery As String = txtSearch.Text.Trim()
        Dim filter As String = String.Format("Region LIKE '%{0}%' OR Province LIKE '%{0}%' OR Municipality LIKE '%{0}%' OR Barangay LIKE '%{0}%'", searchQuery)
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = filter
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
            If Not IsDBNull(dgList.Item("Barangay", dgList.CurrentRow.Index).Value) Then
                varName = dgList.Item("Barangay", dgList.CurrentRow.Index).Value.ToString()
            Else
                varName = ""
            End If
            txtName.Text = varName

            If Not IsDBNull(dgList.Item("Municipality", dgList.CurrentRow.Index).Value) Then
                varMunicipality = dgList.Item("Municipality", dgList.CurrentRow.Index).Value.ToString()
            Else
                varMunicipality = ""
            End If
            cbxMunicipality.Text = varMunicipality

            If Not IsDBNull(dgList.Item("Province", dgList.CurrentRow.Index).Value) Then
                varProvince = dgList.Item("Province", dgList.CurrentRow.Index).Value.ToString()
            Else
                varProvince = ""
            End If
            txtProvince.Text = varProvince

            If Not IsDBNull(dgList.Item("Region", dgList.CurrentRow.Index).Value) Then
                varRegion = dgList.Item("Region", dgList.CurrentRow.Index).Value.ToString()
            Else
                varRegion = ""
            End If
            txtRegion.Text = varRegion
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub
End Class