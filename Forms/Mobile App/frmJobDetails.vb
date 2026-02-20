Public Class frmJobDetails

    Dim strSQL As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 13

    Private Sub frmJobDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0

        txtSearch.Text = ""
        subFormLoad()
    End Sub

    Private Sub frmJobDetails_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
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
        subComboBoxLoad("JobClassification", cbxClassification)
        subComboBoxLoad("Person", "JobContact", cbxContactPerson)
        subComboBoxLoad("JobEducation", cbxEducation)
        subComboBoxLoad("JobPlaceOfAssignment", cbxPlaceOfAssignment)
        subComboBoxLoad("JobTitle", cbxTitle)
        subComboBoxLoad("JobWorkExperience", cbxWorkExperience)
        subDefaultValue()
        subDataGridViewLoad(funReplace(txtSearch.Text))
        subArrangeGrid()
        gbDetails.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub subDefaultValue()
        txtMonthlySalary.Text = "0.00"
        txtContactDetails.Text = ""
        txtQualifications.Text = ""
        txtDescription.Text = ""
        cbxClassification.SelectedIndex = 0
        cbxContactPerson.SelectedIndex = 0
        cbxEducation.SelectedIndex = 0
        cbxPlaceOfAssignment.SelectedIndex = 0
        cbxTitle.SelectedIndex = 0
        cbxWorkExperience.SelectedIndex = 0
        dtpClosingDate.Value = DateAdd("d", 7, funGetServerDateTime())
    End Sub

    Private Sub subComboBoxLoad(strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT Description FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQueryMobileApp(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)("Description") & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub

    Private Sub subComboBoxLoad(strColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQueryMobileApp(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub

    Private Function subComboBoxGetID(strValue As String, strDatabaseTable As String) As Integer
        strSQL = "SELECT ID FROM " & strDatabaseTable &
            " WHERE Active = 1 AND Description = N'" & strValue & "'"

        dt = funExecuteQueryMobileApp(strSQL)

        Return dt(0)(0)
    End Function

    Private Function subComboBoxGetID(strValue As String, strColumn As String, strDatabaseTable As String) As Integer
        strSQL = "SELECT ID FROM " & strDatabaseTable &
            " WHERE Active = 1 AND " & strColumn & " = N'" & strValue & "'"

        dt = funExecuteQueryMobileApp(strSQL)

        Return dt(0)(0)
    End Function

    Private Sub subDataGridViewLoad(ByVal search_param As String)
        strSQL = "SELECT ID, " &
        "Location, " &
        "Title, " &
        "Classification, " &
        "MonthlySalary AS [Monthly Salary], " &
        "Education, " &
        "WorkExperience AS [Work Experience], " &
        "ContactPerson AS [Contact Person], " &
        "ContactDetails AS [Contact Details], " &
        "Qualifications, " &
        "Description, " &
        "ClosingDate AS [Closing Date]  " &
        "FROM JobDetails ORDER BY Title"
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

    Private Sub subArrangeGrid()
        With dgList
            .Columns("ID").Visible = False
        End With
    End Sub

    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
    ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub

    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Location Like '%" & txtSearch.Text &
        "%' OR Title LIKE '%" & txtSearch.Text &
        "%' OR Classification LIKE '%" & txtSearch.Text &
        "%' OR [Monthly Salary] LIKE '%" & txtSearch.Text &
        "%' OR Education LIKE '%" & txtSearch.Text &
        "%' OR [Work Experience] LIKE '%" & txtSearch.Text &
        "%' OR [Contact Person] LIKE '%" & txtSearch.Text &
        "%' OR [Contact Details] LIKE '%" & txtSearch.Text &
        "%' OR Qualifications LIKE '%" & txtSearch.Text &
        "%' OR Description LIKE '%" & txtSearch.Text & "%'")
    End Sub

    Private Sub dgList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            cbxPlaceOfAssignment.Text = dgList.Item("Location", dgList.CurrentRow.Index).Value
            cbxTitle.Text = dgList.Item("Title", dgList.CurrentRow.Index).Value
            cbxClassification.Text = dgList.Item("Classification", dgList.CurrentRow.Index).Value
            txtMonthlySalary.Text = dgList.Item("Monthly Salary", dgList.CurrentRow.Index).Value
            cbxEducation.Text = dgList.Item("Education", dgList.CurrentRow.Index).Value
            cbxWorkExperience.Text = dgList.Item("Work Experience", dgList.CurrentRow.Index).Value
            cbxContactPerson.Text = dgList.Item("Contact Person", dgList.CurrentRow.Index).Value
            txtContactDetails.Text = dgList.Item("Contact Details", dgList.CurrentRow.Index).Value
            txtQualifications.Text = dgList.Item("Qualifications", dgList.CurrentRow.Index).Value
            txtDescription.Text = dgList.Item("Description", dgList.CurrentRow.Index).Value
            dtpClosingDate.Value = dgList.Item("Closing Date", dgList.CurrentRow.Index).Value
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            subDefaultValue()
            gbDetails.Enabled = True
            gbList.Enabled = False
            cbxPlaceOfAssignment.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDetails.Enabled = True
            gbList.Enabled = False
            cbxPlaceOfAssignment.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then
            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE Job SET Active = 0, [CreatedDate] = GETDATE(), [CreatedBy] = '" & strUser &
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

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtMonthlySalary.Text = "" Or txtMonthlySalary.Text = "0.00" Or
            txtQualifications.Text = "" Or txtDescription.Text = "" Then
            MessageBox.Show("Please fill-up fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If DateDiff(DateInterval.Day, funGetServerDateTime(), dtpClosingDate.Value) < 1 Then
            MessageBox.Show("Closing date must not be less than today.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then
                    strSQL = "INSERT INTO Job (PlaceOfAssignmentID, TitleID, ClassificationID, MonthlySalary, " &
                    "EducationID, WorkExperienceID, ContactID, Qualifications, Description, ClosingDate, Active, CreatedBy, CreatedDate) " &
                            "VALUES ( " & subComboBoxGetID(cbxPlaceOfAssignment.Text, "JobPlaceOfAssignment") &
                            ", " & subComboBoxGetID(cbxTitle.Text, "JobTitle") &
                            ", " & subComboBoxGetID(cbxClassification.Text, "JobClassification") &
                            ", N'" & txtMonthlySalary.Text &
                            "', " & subComboBoxGetID(cbxEducation.Text, "JobEducation") &
                            ", " & subComboBoxGetID(cbxWorkExperience.Text, "JobWorkExperience") &
                            ", " & subComboBoxGetID(cbxContactPerson.Text, "Person", "JobContact") &
                            ", N'" & txtQualifications.Text &
                            "', N'" & txtDescription.Text &
                            "', '" & dtpClosingDate.Value &
                             "', 1, '" & strUser & "', GETDATE())"
                    strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL))
                Else
                    strSQL = "UPDATE Job " &
                        "SET PlaceOfAssignmentID = " & subComboBoxGetID(cbxPlaceOfAssignment.Text, "JobPlaceOfAssignment") &
                        ", TitleID = " & subComboBoxGetID(cbxTitle.Text, "JobTitle") &
                        ", ClassificationID = " & subComboBoxGetID(cbxClassification.Text, "JobClassification") &
                            ", MonthlySalary = N'" & txtMonthlySalary.Text &
                            "', EducationID = " & subComboBoxGetID(cbxEducation.Text, "JobEducation") &
                            ", WorkExperienceID = " & subComboBoxGetID(cbxWorkExperience.Text, "JobWorkExperience") &
                            ", ContactID = " & subComboBoxGetID(cbxContactPerson.Text, "Person", "JobContact") &
                            ", Qualifications = N'" & txtQualifications.Text &
                            "', Description = N'" & txtDescription.Text &
                            "', ClosingDate = '" & dtpClosingDate.Value &
                            "', Active = 1, [CreatedBy] = '" & strUser & "', [CreatedDate] = GETDATE() " &
                            "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
                    strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL))
                End If

                boolExecuteNoneQuery = funExecuteNoneQueryMobileApp(strSQL)

                If boolExecuteNoneQuery Then
                    subFormLoad()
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

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub

    Private Sub txtMonthlySalary_LostFocus(sender As Object, e As EventArgs) Handles txtMonthlySalary.LostFocus
        Try
            txtMonthlySalary.Text = Format(Int(txtMonthlySalary.Text), "#,##0.00")
        Catch ex As Exception
            MessageBox.Show("Invalid number.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtMonthlySalary.Select()
        End Try
    End Sub

    Private Sub cbxContactPerson_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxContactPerson.SelectedIndexChanged
        strSQL = "SELECT Details FROM JobContact WHERE Active = 1 AND Person = N'" & cbxContactPerson.Text & "'"

        dt = funExecuteQueryMobileApp(strSQL)

        txtContactDetails.Text = dt(0)(0)
    End Sub
End Class