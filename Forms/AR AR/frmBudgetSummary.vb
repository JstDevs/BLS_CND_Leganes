Public Class frmBudgetSummary
    Dim strSQL, strSQLupdate, strSQLadjustment, strSQLBudget, strSQLTotal As String
    Dim dt As DataTable
    Dim dtAdjustment As DataTable
    Dim dtTotal As DataTable
    Dim boolAdd, boolAdjustmentAdd, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAdjustment, boolAlreadyDepartment As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 39

    Dim strTable As String = "[Budget]"
    Dim varID, varFiscalYear, varDepartment, varSubDepartment, varChartofAccounts, varOriginalAmount, varTotalAmount, varCharges, varBalance, varName, varEncumbrance, varPreEncumbrance, varAllotment, varCurrentAmount, varAppropriationBalance, varAllotmentBalance, varAdjustments, varFund, varProject As String

    Dim varJanuary, varFebruary, varMarch, varApril, varMay, varJune, varJuly, varAugust, varSeptember, varOctober, varTotalAmountAdjustment, varNovember, varDecember As String
    Dim varAdjustmentJanuary, varAdjustmentFebruary, varAdjustmentMarch, varAdjustmentApril, varAdjustmentMay, varAdjustmentJune, varAdjustmentJuly, varAdjustmentAugust, varAdjustmentSeptember, varAdjustmentOctober, varAdjustmentNovember, varAdjustmentDecember As String

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Name like '%" & txtSearch.Text & "%'")
    End Sub
    Private Sub frmBudgetSummary_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting
        SetPanelBackgroundImages()

        Top = 0
        Left = 0
        Me.Size = New Size(1420, 705)
        txtSearch.Text = ""
        subFormLoad()
        dgList.ForeColor = Color.Black

        subComboBoxLoadDepartment("Name", "Department", cbxDepartmentFilter)
        subComboBoxLoadSubDepartment("Name", "SubDepartment", cbxSubDepartmentFilter)
        subComboBoxLoadChartofAccounts("Name", "Chart of Accounts", cbxChartofAccountsFilter)
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If gbDescription IsNot Nothing Then
            gbDescription.BackgroundImage = resourcesManager.activeBackground
            gbDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If


        If gbList IsNot Nothing Then
            gbList.BackgroundImage = resourcesManager.activeBackground
            gbList.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If searchPanel IsNot Nothing Then
            searchPanel.BackgroundImage = resourcesManager.activeBackground
            searchPanel.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If budgetPanel IsNot Nothing Then
            budgetPanel.BackgroundImage = resourcesManager.activeBackground
            budgetPanel.BackgroundImageLayout = ImageLayout.Stretch
        End If


    End Sub
    Private Sub subSearch()
        Dim searchQuery As String = txtSearch.Text.Trim()
        Dim filter As String = String.Format("Name LIKE '%{0}%' OR [Fiscal Year] LIKE '%{0}%' OR Department LIKE '%{0}%' OR SubDepartment LIKE '%{0}%' OR [Chart of Accounts] LIKE '%{0}%' OR Fund LIKE '%{0}%' OR Project LIKE '%{0}%'", searchQuery)
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = filter
    End Sub
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub




    Private Sub subComboBoxLoadDepartment(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        cbxParam.Items.Add("All Departments")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0

        End If
    End Sub
    Private Sub subComboBoxLoadSubDepartment(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1 AND [Department ID] LIKE " & funGetID("Name", "Department", cbxDepartmentFilter)

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        cbxParam.Items.Add("All Sub Departments")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0

        End If
    End Sub

    Private Sub subComboBoxLoadChartofAccounts(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        cbxParam.Items.Add("All Accounts")
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0

        End If
    End Sub

    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        Dim filterValue As String = "%"

        If funReplace(cbxParam.Text) <> "All Departments" Then
            filterValue = funReplace(cbxParam.Text)
        End If

        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " LIKE N'" & filterValue & "')"
            'MessageBox.Show(strSQL)

            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
    End Function

    Private Sub subFormLoad()
        txtSearch.Text = ""
        subDataGridViewLoad()

        subArrangeGrid()

        Panel2.Enabled = False
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub
    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Appropriation", "Appropriation Balance", "Total Amount", "Supplemental", "Transfer", "Released", "Change", "Allotment Balance", "Charges", "PreEncumbrance", "Encumbrance", "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}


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
        'strSQL = "SELECT a.ID, a.Name, a.[Fiscal Year ID], b.Name As 'Fiscal Year', a.[Department ID], c.Name As 'Department', a.[SubDepartment ID], d.Name As 'SubDepartment', a.[Chart of Accounts ID], e.Name As 'Chart of Accounts',  " &
        '    "a.[Appropriation], a.[Total Amount], a.Supplemental, a.[Transfer], a.Released, a.Change, a.Charges, a.PreEncumbrance, a.Encumbrance, a.Balance, a.January, a.February, a.March, a.April, a.May, a.June, a.July, a.August, a.September, a.October, a.November, a.December " &
        '"FROM " & strTable & " As a " &
        '"INNER JOIN [Fiscal Year] As b On a.[Fiscal Year ID] = b.ID " &
        '"INNER JOIN [Department] As c On a.[Department ID] = c.ID " &
        '"INNER JOIN [SubDepartment] As d On a.[SubDepartment ID] = d.ID " &
        '"INNER JOIN [Chart of Accounts] As e On a.[Chart of Accounts ID] = e.ID " &
        '"WHERE (a.Active = 1) ORDER BY a.[Total Amount]"


        strSQL = "SELECT a.ID, a.Name, a.[Fiscal Year ID], b.Name As 'Fiscal Year', a.[Department ID], c.Name As 'Department', a.[SubDepartment ID], d.Name As 'SubDepartment', a.[Chart of Accounts ID], e.Name As 'Chart of Accounts', " &
        "a.[Fund ID], f.Name As 'Fund', a.[Project ID], g.Title As 'Project', " &
        "a.[Appropriation], a.[Total Amount], a.[Appropriation Balance], a.Supplemental, a.[Transfer], a.Released, a.Change, a.Charges, a.PreEncumbrance, a.Encumbrance, a.[Allotment Balance], a.January, a.February, a.March, a.April, a.May, a.June, a.July, a.August, a.September, a.October, a.November, a.December " &
        "FROM " & strTable & " As a " &
        "INNER JOIN [Fiscal Year] As b On a.[Fiscal Year ID] = b.ID " &
        "INNER JOIN [Department] As c On a.[Department ID] = c.ID " &
        "INNER JOIN [SubDepartment] As d On a.[SubDepartment ID] = d.ID " &
        "INNER JOIN [Chart of Accounts] As e On a.[Chart of Accounts ID] = e.ID " &
        "INNER JOIN Funds As f On a.[Fund ID] = f.ID " &
        "INNER JOIN Project As g On a.[Project ID] = g.ID " &
        "WHERE (a.Active = 1) " &
        IIf({1, 2, 3, 4}.Contains(userDepartmentID), "", $"AND c.ID = {userDepartmentID} ") &
        "ORDER BY a.[Created Date]"
        dt = funExecuteQuery(strSQL)

        boolDataGridViewCellClick = False
        dgList.DataSource = dt
        boolDataGridViewCellClick = True
        subDataGridViewCellClick()

        'If dt.Rows.Count > 0 Then
        '    subButtonEnable(True, True, True, False, False)
        'Else
        '    subButtonEnable(True, False, False, False, False)
        'End If

        If Not dgList.CurrentCell Is Nothing And lngDataGridIndex < dt.Rows.Count Then
            dgList.CurrentCell = dgList.Rows(lngDataGridIndex).Cells(1)
        End If
    End Sub
    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Fiscal Year ID").Visible = False
            .Columns("Department ID").Visible = False
            .Columns("SubDepartment ID").Visible = False
            .Columns("Chart of Accounts ID").Visible = False
            .Columns("Fund ID").Visible = False
            .Columns("Project ID").Visible = False
        End With
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            Panel2.Enabled = False

            Dim currentRow As DataGridViewRow = dgList.CurrentRow
            varID = currentRow.Cells("ID").Value.ToString()
            varName = currentRow.Cells("Name").Value.ToString()
            varFiscalYear = currentRow.Cells("Fiscal Year").Value.ToString()
            varDepartment = currentRow.Cells("Department").Value.ToString()
            varSubDepartment = currentRow.Cells("SubDepartment").Value.ToString()
            varChartofAccounts = currentRow.Cells("Chart of Accounts").Value.ToString()
            varFund = currentRow.Cells("Fund").Value.ToString()
            varProject = currentRow.Cells("Project").Value.ToString()
            varOriginalAmount = currentRow.Cells("Appropriation").Value.ToString()
            varCharges = currentRow.Cells("Charges").Value.ToString()
            'varBalance = currentRow.Cells("Balance").Value.ToString()
            varJanuary = currentRow.Cells("January").Value.ToString()
            varFebruary = currentRow.Cells("February").Value.ToString()
            varMarch = currentRow.Cells("March").Value.ToString()
            varApril = currentRow.Cells("April").Value.ToString()
            varMay = currentRow.Cells("May").Value.ToString()
            varJune = currentRow.Cells("June").Value.ToString()
            varJuly = currentRow.Cells("July").Value.ToString()
            varAugust = currentRow.Cells("August").Value.ToString()
            varSeptember = currentRow.Cells("September").Value.ToString()
            varOctober = currentRow.Cells("October").Value.ToString()
            varNovember = currentRow.Cells("November").Value.ToString()
            varDecember = currentRow.Cells("December").Value.ToString()
            varEncumbrance = currentRow.Cells("Encumbrance").Value.ToString()
            varPreEncumbrance = currentRow.Cells("PreEncumbrance").Value.ToString()
            varAllotment = currentRow.Cells("Released").Value.ToString()
            varCurrentAmount = currentRow.Cells("Total Amount").Value
            varAppropriationBalance = currentRow.Cells("Appropriation Balance").Value
            varAllotmentBalance = currentRow.Cells("Allotment Balance").Value
            varTotalAmount = currentRow.Cells("January").Value + currentRow.Cells("February").Value + currentRow.Cells("March").Value + currentRow.Cells("April").Value + currentRow.Cells("May").Value + currentRow.Cells("June").Value + currentRow.Cells("July").Value + currentRow.Cells("August").Value + currentRow.Cells("September").Value + currentRow.Cells("October").Value + currentRow.Cells("November").Value + currentRow.Cells("December").Value
            varAdjustments = currentRow.Cells("Supplemental").Value + currentRow.Cells("Transfer").Value + currentRow.Cells("Change").Value

            txtName.Text = varName
            txtFiscalYear.Text = varFiscalYear
            txtDepartment.Text = varDepartment
            txtSubDepartment.Text = varSubDepartment
            txtChartOfAccounts.Text = varChartofAccounts
            txtFund.Text = varFund
            txtProject.Text = varProject
            txtOriginalAmount.Text = Double.Parse(varOriginalAmount).ToString("#,0.00")
            txtCharges.Text = Double.Parse(varCharges).ToString("#,0.00")
            txtAppropriationBalance.Text = Double.Parse(varAppropriationBalance).ToString("#,0.00")
            txtAllotmentBalance.Text = Double.Parse(varAllotmentBalance).ToString("#,0.00")
            txtCurrentAmount.Text = Double.Parse(varCurrentAmount).ToString("#,0.00")
            txtJanuary.Text = Double.Parse(varJanuary).ToString("#,0.00")
            txtFebruary.Text = Double.Parse(varFebruary).ToString("#,0.00")
            txtMarch.Text = Double.Parse(varMarch).ToString("#,0.00")
            txtApril.Text = Double.Parse(varApril).ToString("#,0.00")
            txtMay.Text = Double.Parse(varMay).ToString("#,0.00")
            txtJune.Text = Double.Parse(varJune).ToString("#,0.00")
            txtJuly.Text = Double.Parse(varJuly).ToString("#,0.00")
            txtAugust.Text = Double.Parse(varAugust).ToString("#,0.00")
            txtSeptember.Text = Double.Parse(varSeptember).ToString("#,0.00")
            txtOctober.Text = Double.Parse(varOctober).ToString("#,0.00")
            txtNovember.Text = Double.Parse(varNovember).ToString("#,0.00")
            txtDecember.Text = Double.Parse(varDecember).ToString("#,0.00")
            txtPreEncumbrance.Text = Double.Parse(varPreEncumbrance).ToString("#,0.00")
            txtEncumbrance.Text = Double.Parse(varEncumbrance).ToString("#,0.00")
            txtAllotment.Text = Double.Parse(varAllotment).ToString("#,0.00")
            txtCurrentAmount.Text = Double.Parse(varCurrentAmount).ToString("#,0.00")
            txtTotalAmount.Text = Double.Parse(varTotalAmount).ToString("#,0.00")
            txtAdjustments.Text = Double.Parse(varAdjustments).ToString("#,0.00")

            'txtboxload(varName)

        End If
    End Sub
    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub ApplyFilters()
        Dim departmentQuery As String = cbxDepartmentFilter.Text.Trim()
        Dim subDepartmentQuery As String = cbxSubDepartmentFilter.Text.Trim()
        Dim chartofAccountsQuery As String = cbxChartofAccountsFilter.Text.Trim()
        Dim filter As String = ""

        If departmentQuery <> "All Departments" Then
            filter = String.Format("Department LIKE '%{0}%'", departmentQuery)
            boolAlreadyDepartment = True
        End If

        If subDepartmentQuery <> "All Sub Departments" Then
            If filter <> "" Then
                filter &= " AND "
            End If
            filter &= String.Format("SubDepartment LIKE '%{0}%'", subDepartmentQuery)
        End If

        If chartofAccountsQuery <> "All Accounts" Then
            If filter <> "" Then
                filter &= " AND "
            End If
            filter &= String.Format("[Chart of Accounts]  LIKE '%{0}%'", chartofAccountsQuery)
        End If


        '
        If boolAlreadyDepartment Then
            cbxSubDepartmentFilter.Text = "All Sub Departments"
            subDepartmentQuery = cbxSubDepartmentFilter.Text.Trim()
            boolAlreadyDepartment = False
        End If

        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = filter

        If dgList.Rows.Count > 0 Then

        Else

        End If
    End Sub

    ' Event Handlers to trigger filtering
    Private Sub cbxDepartmentFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxDepartmentFilter.SelectedIndexChanged
        subComboBoxLoadSubDepartment("Name", "SubDepartment", cbxSubDepartmentFilter)
        ApplyFilters()
    End Sub

    Private Sub cbxSubDepartmentFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSubDepartmentFilter.SelectedIndexChanged
        ApplyFilters()
    End Sub

    Private Sub cbxChartofAccountsFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxChartofAccountsFilter.SelectedIndexChanged
        ApplyFilters()
    End Sub
End Class