Imports System.Data.SqlClient
Imports System.Text
Imports Org.BouncyCastle.Ocsp

Public Class frmBudget
    Dim strSQL, strSQLupdate, strSQLadjustment, strSQLBudget, strSQLTotal As String
    Dim dt As DataTable
    Dim dtAdjustment As DataTable
    Dim dtTotal As DataTable
    Dim boolAdd, boolMake, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAdjustment As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 37
    Dim strTable As String = "[Budget]"
    Dim varID, varFiscalYear, varDepartment, varSubDepartment, varChartofAccounts, varOriginalAmount, varTotalAmount, varCharges, varBalance, varName, varFunds, varProject As String
    Dim varJanuary, varFebruary, varMarch, varApril, varMay, varJune, varJuly, varAugust, varSeptember, varOctober, varTotalAmountAdjustment, varNovember, varDecember As String
    Dim varAdjustmentJanuary, varAdjustmentFebruary, varAdjustmentMarch, varAdjustmentApril, varAdjustmentMay, varAdjustmentJune, varAdjustmentJuly, varAdjustmentAugust, varAdjustmentSeptember, varAdjustmentOctober, varAdjustmentNovember, varAdjustmentDecember As String


    Private Sub Label42_Click(sender As Object, e As EventArgs) Handles Label42.Click

    End Sub

    Private Sub ToolStripButton1_Click_1(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        dialogExcelTool.BringToFront()
        dialogExcelTool.ShowDialog()
    End Sub

    Private Sub cbxChartofAccounts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxChartofAccounts.SelectedIndexChanged
        txtName.Text = cbxChartofAccounts.Text
    End Sub

    Private Sub btnAdjustmentEdit_Click(sender As Object, e As EventArgs) Handles btnAdjustmentEdit.Click
        btnAdjustmentCancel.Enabled = True
    End Sub

    Private Sub btnAdjustmentSave_Click(sender As Object, e As EventArgs) Handles btnAdjustmentSave.Click

        Dim transactionLog As New StringBuilder()
        Try
            ' Confirm saving data
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim parameters() As SqlParameter

                If boolAdd Then

                    ' Insert statement
                    strSQLupdate = "INSERT INTO [Budget Change] ([Budget ID], Name, [Fiscal Year ID], [Department ID], [SubDepartment ID], [Chart of Accounts ID], [Fund ID], [Project ID], [Appropriation], [Total Amount], Charges, [Appropriation Balance], January, February, March, April, May, June, July, August, September, October, November, December, Active, [Created By], [Created Date]) " &
                               "VALUES (@BudgetID, @Name, @FiscalYearID, @DepartmentID, @SubdepartmentID, @ChartofAccountID, @OriginalAmount, @TotalAmount, @Charges, @Balance, @January, @February, @March, @April, @May, @June, @July, @August, @September, @October, @November, @December, 1, @CreatedBy, GETDATE())"



                Else
                    ' Update statement
                    strSQLupdate = "UPDATE [Budget Change] SET " &
                        "[Budget ID] = @BudgetID, " &
                         "[Name] = @Name, " &
                              "[Fiscal Year ID] = @FiscalYearID, " &
                               "[Department ID] = @DepartmentID, " &
                               "[SubDepartment ID] = @SubdepartmentID, " &
                               "[Chart of Accounts ID] = @ChartofAccountID, " &
                               "[Fund ID] = @FundID, " &
                               "[Project ID] = @ProjectID, " &
                               "[Appropriation] = @OriginalAmount, " &
                               "[Total Amount] = @TotalAmount, " &
                               "Charges = @Charges, " &
                               "[Appropriation Balance] = @Balance, " &
                               "January = @January, " &
                               "February = @February, " &
                               "March = @March, " &
                               "April = @April, " &
                               "May = @May, " &
                               "June = @June, " &
                               "July = @July, " &
                               "August = @August, " &
                               "September = @September, " &
                               "October = @October, " &
                               "November = @November, " &
                               "December = @December, " &
                               "[Modify By] = @CreatedBy, " &
                               "[Created Date] = GETDATE() " &
                               "WHERE (ID = " & dgAdjustment.Item(0, dgAdjustment.CurrentRow.Index).Value & ") "

                End If

                ' Define parameters
                parameters = {
                    New SqlParameter("@BudgetID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                     New SqlParameter("@Name", txtName.Text),
New SqlParameter("@FiscalYearID", funGetID("Name", "[Fiscal Year]", cbxFiscalYear)),
New SqlParameter("@DepartmentID", funGetID("Name", "[Department]", cbxDepartment)),
New SqlParameter("@SubdepartmentID", funGetID("Name", "[SubDepartment]", cbxSubDepartment)), ' Changed to cbxSubDepartment
New SqlParameter("@ChartofAccountID", funGetID("Name", "[Chart of Accounts]", cbxChartofAccounts)), ' Changed to cbxChartofAccounts
New SqlParameter("@FundID", funGetID("Name", "[Funds]", cbxFund)), ' Changed to cbxFund
New SqlParameter("@ProjectID", funGetID("Title", "[Project]", cbxProject)), ' Changed to cbxProject
New SqlParameter("@OriginalAmount", IIf(String.IsNullOrWhiteSpace(txtOriginalAmount.Text), 0, txtOriginalAmount.Text)),
New SqlParameter("@TotalAmount", IIf(String.IsNullOrWhiteSpace(txtTotalAmount.Text), 0, txtTotalAmount.Text)), ' Added TotalAmount parameter
New SqlParameter("@Charges", IIf(String.IsNullOrWhiteSpace(txtCharges.Text), 0, txtCharges.Text)),
New SqlParameter("@Balance", IIf(String.IsNullOrWhiteSpace(txtBalance.Text), 0, txtBalance.Text)),
New SqlParameter("@January", IIf(String.IsNullOrWhiteSpace(txtAdjustmentJanuary.Text), 0, txtAdjustmentJanuary.Text)),
New SqlParameter("@February", IIf(String.IsNullOrWhiteSpace(txtAdjustmentFebruary.Text), 0, txtAdjustmentFebruary.Text)),
New SqlParameter("@March", IIf(String.IsNullOrWhiteSpace(txtAdjustmentMarch.Text), 0, txtAdjustmentMarch.Text)),
New SqlParameter("@April", IIf(String.IsNullOrWhiteSpace(txtAdjustmentApril.Text), 0, txtAdjustmentApril.Text)),
New SqlParameter("@May", IIf(String.IsNullOrWhiteSpace(txtAdjustmentMay.Text), 0, txtAdjustmentMay.Text)),
New SqlParameter("@June", IIf(String.IsNullOrWhiteSpace(txtAdjustmentJune.Text), 0, txtAdjustmentJune.Text)),
New SqlParameter("@July", IIf(String.IsNullOrWhiteSpace(txtAdjustmentJuly.Text), 0, txtAdjustmentJuly.Text)),
New SqlParameter("@August", IIf(String.IsNullOrWhiteSpace(txtAdjustmentAugust.Text), 0, txtAdjustmentAugust.Text)),
New SqlParameter("@September", IIf(String.IsNullOrWhiteSpace(txtAdjustmentSeptember.Text), 0, txtAdjustmentSeptember.Text)),
New SqlParameter("@October", IIf(String.IsNullOrWhiteSpace(txtAdjustmentOctober.Text), 0, txtAdjustmentOctober.Text)),
New SqlParameter("@November", IIf(String.IsNullOrWhiteSpace(txtAdjustmentNovember.Text), 0, txtAdjustmentNovember.Text)),
New SqlParameter("@December", IIf(String.IsNullOrWhiteSpace(txtAdjustmentDecember.Text), 0, txtAdjustmentDecember.Text)),
New SqlParameter("@CreatedBy", strUser)
            }
                transactionLog.AppendLine("Update Status for posting " & "Attachment")
                For Each param As SqlParameter In parameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next

                ' Execute SQL command
                boolExecuteNoneQuery = funExecuteNoneQueryImage(strSQLupdate, parameters)

                If boolExecuteNoneQuery Then
                    funAuditTrailPlus("Budget Adjustment", "sorted in script", transactionLog.ToString(), "")
                    subFormLoad()
                    'strSQL = strSQL + funAuditTrail(Me.Text, If(boolAdd, "ADD", "EDIT"), funReplace(strSQLupdate & " " & strSQLBudget))
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                End If
                boolMake = False

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles btnAdjustmentAdd.Click
        adjustmentDetails.Enabled = True
        btnAdjustmentAdd.Enabled = False
        btnAdjustmentCancel.Enabled = True
        btnAdjustmentSave.Enabled = True
        ClearTextBoxes()

    End Sub
    Private Sub ToolStripButton7_Click(sender As Object, e As EventArgs) Handles btnAdjustmentCancel.Click

        btnAdjustmentAdd.Enabled = True
        adjustmentDetails.Enabled = False
    End Sub

    Private Sub cbxDepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxDepartment.SelectedIndexChanged
        If boolMake Then
            subComboBoxLoad("Name", "SubDepartment", cbxSubDepartment)
            cbxSubDepartment.SelectedIndex = 0
        End If
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnAdjustmentClose.Click
        adjustmentPanel.Visible = False
        Me.Size = New Size(1162, 689)
        gbDescription.Enabled = True
        adjustmentPanel.Enabled = False

    End Sub
    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        Me.Size = New Size(1762, 689)
        adjustmentPanel.Visible = True
        gbDescription.Enabled = False
        btnAdjustmentCancel.Enabled = False
        btnAdjustmentAdd.Enabled = True


    End Sub
    Private Sub txtboxload(condition As String)
        Debug.Print("Condition " & condition)
        Dim parameters() As SqlParameter
        strSQLadjustment = "SELECT a.Name, a.January, a.February, a.March, a.April, a.May, a.June, a.July, a.August, a.September, a.October, a.November, a.December " &
    "FROM [Budget Change] As a " &
    "INNER JOIN [Fiscal Year] As b On a.[Fiscal Year ID] = b.ID " &
    "INNER JOIN [Department] As c On a.[Department ID] = c.ID " &
    "INNER JOIN [SubDepartment] As d On a.[SubDepartment ID] = d.ID " &
    "INNER JOIN [Chart of Accounts] As e On a.[Chart of Accounts ID] = e.ID " &
    "WHERE (a.Active = 1) AND (LOWER(a.Name) LIKE LOWER(@Name)) ORDER BY a.[Total Amount]"

        Debug.Print("SQL Query" & strSQLadjustment)
        condition = "%" & condition.Trim() & "%"

        parameters = {
        New SqlParameter("@Name", condition)
       }
        dtAdjustment = funExecuteQueryImage(strSQLadjustment, parameters)

        boolDataGridViewCellClickAdjustment = False
        dgAdjustment.DataSource = dtAdjustment
        boolDataGridViewCellClickAdjustment = True
        subDataGridViewCellClickAdjustment()

        ' Assuming the first row contains the values you want to display
        If dtAdjustment.Rows.Count > 0 Then

            subButtonEnableAdjustment(True, True, True, False, False)
        Else
            subButtonEnableAdjustment(True, False, False, False, False)
            Debug.Print("wala.")
        End If
        If Not dgAdjustment.CurrentCell Is Nothing And lngDataGridIndex < dtAdjustment.Rows.Count Then
            dgAdjustment.CurrentCell = dgAdjustment.Rows(lngDataGridIndex).Cells(1)
        End If

        strSQLTotal = "SELECT a.Name, SUM(a.January) AS January, SUM(a.February) AS February, " &
                "SUM(a.March) AS March, SUM(a.April) AS April, SUM(a.May) AS May, SUM(a.June) AS June, SUM(a.July) AS July, " &
                "SUM(a.August) AS August, SUM(a.September) AS September, SUM(a.October) AS October, SUM(a.November) AS November, " &
                "SUM(a.December) AS December " &
                    "FROM [Budget Change] As a " &
    "INNER JOIN [Fiscal Year] As b On a.[Fiscal Year ID] = b.ID " &
    "INNER JOIN [Department] As c On a.[Department ID] = c.ID " &
    "INNER JOIN [SubDepartment] As d On a.[SubDepartment ID] = d.ID " &
    "INNER JOIN [Chart of Accounts] As e On a.[Chart of Accounts ID] = e.ID " &
    "WHERE (a.Active = 1) AND (LOWER(a.Name) LIKE LOWER(@Name)) " &
    "GROUP BY a.Name "
        parameters = {
        New SqlParameter("@Name", condition)
       }
        dtTotal = funExecuteQueryImage(strSQLTotal, parameters)
        Dim totalSum As Decimal = 0
        If dtTotal.Rows.Count > 0 Then

            Dim dr As DataRow = dtTotal.Rows(0)

            totalSum += Convert.ToDecimal(dr("January").ToString())
            totalSum += Convert.ToDecimal(dr("February").ToString())
            totalSum += Convert.ToDecimal(dr("March").ToString())
            totalSum += Convert.ToDecimal(dr("April").ToString())
            totalSum += Convert.ToDecimal(dr("May").ToString())
            totalSum += Convert.ToDecimal(dr("June").ToString())
            totalSum += Convert.ToDecimal(dr("July").ToString())
            totalSum += Convert.ToDecimal(dr("August").ToString())
            totalSum += Convert.ToDecimal(dr("September").ToString())
            totalSum += Convert.ToDecimal(dr("October").ToString())
            totalSum += Convert.ToDecimal(dr("November").ToString())
            totalSum += Convert.ToDecimal(dr("December").ToString())

        Else
            totalSum = 0
        End If


        varTotalAmount = Convert.ToDecimal(totalSum.ToString()) + txtOriginalAmount.Text


        txtTotalAmount.Text = Double.Parse(varTotalAmount).ToString("#,0.00")
    End Sub




    Private comboBoxData As New Dictionary(Of ComboBox, List(Of String))


    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon


        SetPanelBackgroundImages()

        Top = 0
        Left = 0
        Me.Size = New Size(1162, 689)
        adjustmentPanel.Visible = False
        txtSearch.Text = ""
        subFormLoad()
        subComboBoxLoad("Name", "[Fiscal Year]", cbxFiscalYear)
        subComboBoxLoad("Name", "Department", cbxDepartment)
        subComboBoxLoad("Name", "SubDepartment", cbxSubDepartment)
        subComboBoxLoad("Name", "[Chart of Accounts]", cbxChartofAccounts)
        subComboBoxLoad("Name", "[Funds]", cbxFund)
        subComboBoxLoad("Title", "[Project]", cbxProject)

        subComboBoxLoadDepartment("Name", "Department", cbxDepartmentFilter)
        subComboBoxLoadSubDepartment("Name", "SubDepartment", cbxSubDepartmentFilter)
        subComboBoxLoadChartofAccounts("Name", "Chart of Accounts", cbxChartofAccountsFilter)


        AddHandler cbxChartofAccounts.TextChanged, AddressOf cbx_TextChanged
        AddHandler cbxFund.TextChanged, AddressOf cbx_TextChanged
        AddHandler cbxProject.TextChanged, AddressOf cbx_TextChanged

        For Each cbx As ComboBox In {cbxChartofAccounts, cbxFund, cbxProject}
            AddHandler cbx.Click, AddressOf cbx_Click
            AddHandler cbx.KeyUp, AddressOf cbx_TextChanged
        Next



        ToolStripButton2.Visible = False
        dgList.ForeColor = Color.Black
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
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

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

        If budgetPanel IsNot Nothing Then
            budgetPanel.BackgroundImage = resourcesManager.activeBackground
            budgetPanel.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If searchPanel IsNot Nothing Then
            searchPanel.BackgroundImage = resourcesManager.activeBackground
            searchPanel.BackgroundImageLayout = ImageLayout.Stretch
        End If


    End Sub


    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"
        If strDatabaseTable = "SubDepartment" Then
            strSQL = strSQL & " AND [Department ID] = " & funGetID("Name", "Department", cbxDepartment)
            'MessageBox.Show(strSQL)
        End If

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then

            Dim options As New List(Of String)

            For i = 0 To dt.Rows.Count - 1
                Dim optionText = dt.Rows(i)(strDatabaseColumn) & ""
                options.Add(optionText)
                cbxParam.Items.Add(optionText)
            Next
            comboBoxData(cbxParam) = options
            cbxParam.SelectedIndex = 0
        End If
    End Sub

    Private Sub cbx_TextChanged(sender As Object, e As EventArgs)
        Dim cbx As ComboBox = DirectCast(sender, ComboBox)

        If comboBoxData.ContainsKey(cbx) Then
            Dim inputText As String = cbx.Text.TrimStart()
            Dim allOptions = comboBoxData(cbx)

            RemoveHandler cbx.TextChanged, AddressOf cbx_TextChanged

            Dim filteredOptions = allOptions.Where(Function(opt) opt.IndexOf(inputText, StringComparison.OrdinalIgnoreCase) >= 0).ToList()

            If filteredOptions.Count > 0 Then
                cbx.Items.Clear()
                cbx.Items.AddRange(filteredOptions.ToArray())
                cbx.Text = inputText
                cbx.SelectionStart = inputText.Length
            Else
                If Not allOptions.Contains(inputText) Then
                    cbx.Text = String.Empty
                End If
            End If

            AddHandler cbx.TextChanged, AddressOf cbx_TextChanged
        End If
    End Sub

    '
    '
    '
    '
    '
    '
    '
    '


    Private Sub cbx_Click(sender As Object, e As EventArgs)
        Dim cbx As ComboBox = DirectCast(sender, ComboBox)
        cbx.DroppedDown = True '
    End Sub



    '
    '
    '
    '
    '
    '
    '
    Private Sub subButtonEnableAdjustment(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
    ByVal save As Boolean, ByVal cancel As Boolean)
        btnAdjustmentAdd.Enabled = add
        btnAdjustmentEdit.Enabled = edit
        btnAdjustmentDelete.Enabled = delete
        btnAdjustmentSave.Enabled = save
        btnAdjustmentSave.Enabled = cancel
    End Sub
    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If btnSave.Enabled = True Then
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
        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting
        txtSearch.Text = ""
        subDataGridViewLoad()

        subArrangeGrid()

        Panel2.Enabled = False
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        boolMake = True
        txtSearch.Focus()
        adjustmentDetails.Enabled = False
    End Sub

    Private Sub subDataGridViewLoad()

        strSQL = "SELECT a.ID, a.Name, a.[Fiscal Year ID], b.Name As 'Fiscal Year', a.[Department ID], c.Name As 'Department', a.[SubDepartment ID], d.Name As 'SubDepartment', a.[Chart of Accounts ID], e.Name As 'Chart of Accounts', " &
        "a.[Fund ID], f.Name As 'Fund', a.[Project ID], g.Title As 'Project'," &
        " a.[Appropriation], a.[Appropriation Balance], a.[Total Amount], a.Released As [Allotment], a.[Allotment Balance], a.Charges, a.PreEncumbrance, a.Encumbrance, a.January, a.February, a.March, a.April, a.May, a.June, a.July, a.August, a.September, a.October, a.November, a.December " &
        "FROM " & strTable & " As a " &
        "INNER JOIN [Fiscal Year] As b On a.[Fiscal Year ID] = b.ID " &
        "INNER JOIN [Department] As c On a.[Department ID] = c.ID " &
        "INNER JOIN [SubDepartment] As d On a.[SubDepartment ID] = d.ID " &
        "INNER JOIN [Chart of Accounts] As e On a.[Chart of Accounts ID] = e.ID " &
        "INNER JOIN Funds As f On a.[Fund ID] = f.ID " &
        "INNER JOIN Project As g On a.[Project ID] = g.ID " &
        "WHERE (a.Active = 1) " &
        IIf({1, 2, 3, 4}.Contains(userDepartmentID), "", $"AND c.ID = {userDepartmentID} ") &
        "ORDER BY a.[Created By]"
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

    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Appropriation", "Appropriation Balance", "Total Amount", "Allotment", "Allotment Balance", "Charges", "PreEncumbrance", "Encumbrance", "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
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
            .Columns("Fiscal Year ID").Visible = False
            .Columns("Department ID").Visible = False
            .Columns("SubDepartment ID").Visible = False
            .Columns("Chart of Accounts ID").Visible = False
            .Columns("Fund ID").Visible = False
            .Columns("Project ID").Visible = False
        End With
    End Sub
    Private Sub subClearFields()
        cbxFiscalYear.Text = ""
        cbxDepartment.Text = ""
        cbxChartofAccounts.Text = ""
        cbxFund.Text = ""
        cbxProject.Text = ""
        txtOriginalAmount.Text = "0.00"
        txtTotalAmount.Text = "0.00"
        txtCharges.Text = "0.00"
        txtBalance.Text = "0.00"
        txtJanuary.Text = "0.00"
        txtFebruary.Text = "0.00"
        txtMarch.Text = "0.00"
        txtApril.Text = "0.00"
        txtMay.Text = "0.00"
        txtJune.Text = "0.00"
        txtJuly.Text = "0.00"
        txtAugust.Text = "0.00"
        txtSeptember.Text = "0.00"
        txtOctober.Text = "0.00"
        txtNovember.Text = "0.00"
        txtDecember.Text = "0.00"
    End Sub
    Private Sub ClearTextBoxes()
        txtAdjustmentJanuary.Text = "0.00"
        txtAdjustmentFebruary.Text = "0.00"
        txtAdjustmentMarch.Text = "0.00"
        txtAdjustmentApril.Text = "0.00"
        txtAdjustmentMay.Text = "0.00"
        txtAdjustmentJune.Text = "0.00"
        txtAdjustmentJuly.Text = "0.00"
        txtAdjustmentAugust.Text = "0.00"
        txtAdjustmentSeptember.Text = "0.00"
        txtAdjustmentOctober.Text = "0.00"
        txtAdjustmentNovember.Text = "0.00"
        txtAdjustmentDecember.Text = "0.00"
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            Panel2.Enabled = True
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

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            txtSearch.Text = ""
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            boolMake = True
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            Panel2.Enabled = True
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then

            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE " & strTable & " SET Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser &
                                     "' WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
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
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & funReplace(cbxParam.Text) & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
    End Function
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        Try
            ' Confirm saving data
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim parameters() As SqlParameter

                If boolAdd Then
                    ' Check if the name already exists when adding
                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE (Name = N'" & funReplace(txtName.Text) & "') AND ([Department ID] = " & funGetID("Name", "[Department]", cbxDepartment) & ") AND ([Fiscal Year ID] = " & funGetID("Name", "[Fiscal Year]", cbxFiscalYear) & ") AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name already exists!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        ' Insert statement
                        strSQLupdate = "INSERT INTO " & strTable & " (Name, [Fiscal Year ID], [Department ID], [SubDepartment ID], [Chart of Accounts ID], [Fund ID], [Project ID], [Appropriation], [Total Amount], Charges, [Appropriation Balance], January, February, March, April, May, June, July, August, September, October, November, December, Active, [Created By], [Created Date], Change, Supplemental, Released, Transfer, PreEncumbrance, Encumbrance, [Allotment Balance], [Charged Allotment]) " &
                                   "VALUES (@Name, @FiscalYearID, @DepartmentID, @SubdepartmentID, @ChartofAccountID, @FundID, @ProjectID, @OriginalAmount, @OriginalAmount, @Charges, @OriginalAmount, @January, @February, @March, @April, @May, @June, @July, @August, @September, @October, @November, @December, 1, @CreatedBy, GETDATE(), 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00)"
                    End If
                Else
                    ' Check if the name already exists when updating
                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE (Name = N'" & funReplace(txtName.Text) & "') AND ([Fiscal Year ID] = " & funGetID("Name", "[Fiscal Year]", cbxFiscalYear) & ") AND (Active = 1) AND  (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")")

                    If dt.Rows.Count > 0 Then
                        txtName.Focus()
                        MessageBox.Show("Name already exists!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        ' Update statement
                        strSQLupdate = "UPDATE " & strTable & " SET " &
                                   "[Name] = @Name, " &
                                   "[Fiscal Year ID] = @FiscalYearID, " &
                                   "[Department ID] = @DepartmentID, " &
                                   "[SubDepartment ID] = @SubdepartmentID, " &
                                   "[Chart of Accounts ID] = @ChartofAccountID, " &
                                   "[Fund ID] = @FundID, " &
                                   "[Project ID] = @ProjectID, " &
                                   "[Appropriation] = @OriginalAmount, " &
                                   "Charges = @Charges, " &
                                   "January = @January, " &
                                   "February = @February, " &
                                   "March = @March, " &
                                   "April = @April, " &
                                   "May = @May, " &
                                   "June = @June, " &
                                   "July = @July, " &
                                   "August = @August, " &
                                   "September = @September, " &
                                   "October = @October, " &
                                   "November = @November, " &
                                   "December = @December, " &
                                   "[Modify By] = @CreatedBy, " &
                                   "[Created Date] = GETDATE() " &
                                   "WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ") "
                    End If
                End If

                ' Define parameters

                varCharges = Decimal.Parse(txtCharges.Text)
                varJanuary = Decimal.Parse(txtJanuary.Text)
                varFebruary = Decimal.Parse(txtFebruary.Text)
                varMarch = Decimal.Parse(txtMarch.Text)
                varApril = Decimal.Parse(txtApril.Text)
                varMay = Decimal.Parse(txtMay.Text)
                varJune = Decimal.Parse(txtJune.Text)
                varJuly = Decimal.Parse(txtJuly.Text)
                varAugust = Decimal.Parse(txtAugust.Text)
                varSeptember = Decimal.Parse(txtSeptember.Text)
                varOctober = Decimal.Parse(txtOctober.Text)
                varNovember = Decimal.Parse(txtNovember.Text)
                varDecember = Decimal.Parse(txtDecember.Text)

                parameters = {
                New SqlParameter("@Name", txtName.Text),
                New SqlParameter("@FiscalYearID", funGetID("Name", "[Fiscal Year]", cbxFiscalYear)),
                New SqlParameter("@DepartmentID", funGetID("Name", "[Department]", cbxDepartment)),
                New SqlParameter("@SubdepartmentID", funGetID("Name", "[SubDepartment]", cbxSubDepartment)), ' Changed to cbxSubDepartment
                New SqlParameter("@ChartofAccountID", funGetID("Name", "[Chart of Accounts]", cbxChartofAccounts)), ' Changed to cbxChartofAccounts
                New SqlParameter("@FundID", funGetID("Name", "[Funds]", cbxFund)), ' Changed to cbxFund
                New SqlParameter("@ProjectID", funGetID("Title", "[Project]", cbxProject)), ' Changed to cbxProject
                New SqlParameter("@OriginalAmount", IIf(String.IsNullOrWhiteSpace(txtOriginalAmount.Text), 0, Decimal.Parse(txtOriginalAmount.Text))),
                New SqlParameter("@Charges", IIf(String.IsNullOrWhiteSpace(varCharges), 0, varCharges)),
                New SqlParameter("@January", IIf(String.IsNullOrWhiteSpace(varJanuary), 0, varJanuary)),
                New SqlParameter("@February", IIf(String.IsNullOrWhiteSpace(varFebruary), 0, varFebruary)),
                New SqlParameter("@March", IIf(String.IsNullOrWhiteSpace(varMarch), 0, varMarch)),
                New SqlParameter("@April", IIf(String.IsNullOrWhiteSpace(varApril), 0, varApril)),
                New SqlParameter("@May", IIf(String.IsNullOrWhiteSpace(varMay), 0, varMay)),
                New SqlParameter("@June", IIf(String.IsNullOrWhiteSpace(varJune), 0, varJune)),
                New SqlParameter("@July", IIf(String.IsNullOrWhiteSpace(varJuly), 0, varJuly)),
                New SqlParameter("@August", IIf(String.IsNullOrWhiteSpace(varAugust), 0, varAugust)),
                New SqlParameter("@September", IIf(String.IsNullOrWhiteSpace(varSeptember), 0, varSeptember)),
                New SqlParameter("@October", IIf(String.IsNullOrWhiteSpace(varOctober), 0, varOctober)),
                New SqlParameter("@November", IIf(String.IsNullOrWhiteSpace(varNovember), 0, varNovember)),
                New SqlParameter("@December", IIf(String.IsNullOrWhiteSpace(varDecember), 0, varDecember)),
                New SqlParameter("@CreatedBy", strUser)
            }
                transactionLog.AppendLine("Update Status for posting " & "Attachment")
                For Each param As SqlParameter In parameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next

                ' Execute SQL command
                boolExecuteNoneQuery = funExecuteNoneQueryImage(strSQLupdate, parameters)
                If boolExecuteNoneQuery Then
                    funAuditTrailPlus("Budget Appropriation", "sorted in script", transactionLog.ToString(), "")
                    subFormLoad()
                    'strSQL = strSQL + funAuditTrail(Me.Text, If(boolAdd, "ADD", "EDIT"), funReplace(strSQLupdate))
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                boolMake = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
        boolMake = False
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub
    Private Sub subSearch()
        Dim searchQuery As String = txtSearch.Text.Trim()
        Dim filter As String = String.Format("Name LIKE '%{0}%' OR [Fiscal Year] LIKE '%{0}%' OR Department LIKE '%{0}%' OR SubDepartment LIKE '%{0}%' OR [Chart of Accounts] LIKE '%{0}%' OR Fund LIKE '%{0}%' OR Project LIKE '%{0}%'", searchQuery)
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = filter
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub

    Private Sub ApplyFilters()
        Dim departmentQuery As String = cbxDepartmentFilter.Text.Trim()
        Dim subDepartmentQuery As String = cbxSubDepartmentFilter.Text.Trim()
        Dim chartofAccountsQuery As String = cbxChartofAccountsFilter.Text.Trim()
        Dim filter As String = ""

        If departmentQuery <> "All Departments" Then
            filter = String.Format("Department LIKE '%{0}%'", departmentQuery)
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

        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = filter

        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub

    ' Event Handlers to trigger filtering
    Private Sub cbxDepartmentFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxDepartmentFilter.SelectedIndexChanged
        ApplyFilters()
    End Sub

    Private Sub cbxSubDepartmentFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSubDepartmentFilter.SelectedIndexChanged
        ApplyFilters()
    End Sub

    Private Sub cbxChartofAccountsFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxChartofAccountsFilter.SelectedIndexChanged
        ApplyFilters()
    End Sub
    'Private Sub DepartmentFilter()
    '    Dim searchQuery As String = cbxDepartmentFilter.Text.Trim()
    '    If searchQuery <> "All Departments" Then
    '        Dim filter As String = String.Format("Department LIKE '%{0}%'", searchQuery)
    '        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = filter
    '        If dgList.Rows.Count > 0 Then
    '            subButtonEnable(True, True, True, False, False)
    '        Else
    '            subButtonEnable(True, False, False, False, False)
    '        End If
    '    Else
    '        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Empty
    '    End If


    'End Sub
    'Private Sub SubDepartmentFilter()
    '    Dim searchQuery As String = cbxSubDepartmentFilter.Text.Trim()
    '    If searchQuery <> "All Sub Departments" Then
    '        Dim filter As String = String.Format("SubDepartment LIKE '%{0}%'", searchQuery)
    '        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = filter
    '        If dgList.Rows.Count > 0 Then
    '            subButtonEnable(True, True, True, False, False)
    '        Else
    '            subButtonEnable(True, False, False, False, False)
    '        End If
    '    Else
    '        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Empty
    '    End If


    'End Sub
    'Private Sub cbxDepartmentFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxDepartmentFilter.SelectedIndexChanged
    '    DepartmentFilter()
    'End Sub
    'Private Sub cbxSybDepartmentFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSubDepartmentFilter.SelectedIndexChanged
    '    SubDepartmentFilter()
    'End Sub
    Private Sub dgAdjustment_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgAdjustment.CurrentCellChanged
        If boolDataGridViewCellClickAdjustment Then
            subDataGridViewCellClickAdjustment()
        End If
    End Sub
    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()


        End If
    End Sub
    Private Sub subDataGridViewCellClickAdjustment()
        If Not dgAdjustment.CurrentCell Is Nothing Then

            Dim currentRow As DataGridViewRow = dgAdjustment.CurrentRow

            varAdjustmentJanuary = currentRow.Cells("January").Value.ToString()
            varAdjustmentFebruary = currentRow.Cells("February").Value.ToString()
            varAdjustmentMarch = currentRow.Cells("March").Value.ToString()
            varAdjustmentApril = currentRow.Cells("April").Value.ToString()
            varAdjustmentMay = currentRow.Cells("May").Value.ToString()
            varAdjustmentJune = currentRow.Cells("June").Value.ToString()
            varAdjustmentJuly = currentRow.Cells("July").Value.ToString()
            varAdjustmentAugust = currentRow.Cells("August").Value.ToString()
            varAdjustmentSeptember = currentRow.Cells("September").Value.ToString()
            varAdjustmentOctober = currentRow.Cells("October").Value.ToString()
            varAdjustmentNovember = currentRow.Cells("November").Value.ToString()
            varAdjustmentDecember = currentRow.Cells("December").Value.ToString()

            txtAdjustmentJanuary.Text = varAdjustmentJanuary
            txtAdjustmentFebruary.Text = varAdjustmentFebruary
            txtAdjustmentMarch.Text = varAdjustmentMarch
            txtAdjustmentApril.Text = varAdjustmentApril
            txtAdjustmentMay.Text = varAdjustmentMay
            txtAdjustmentJune.Text = varAdjustmentJune
            txtAdjustmentJuly.Text = varAdjustmentJuly
            txtAdjustmentAugust.Text = varAdjustmentAugust
            txtAdjustmentSeptember.Text = varAdjustmentSeptember
            txtAdjustmentOctober.Text = varAdjustmentOctober
            txtAdjustmentNovember.Text = varAdjustmentNovember
            txtAdjustmentDecember.Text = varAdjustmentDecember

        End If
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
            varFunds = currentRow.Cells("Fund").Value.ToString()
            varProject = currentRow.Cells("Project").Value.ToString()
            varOriginalAmount = currentRow.Cells("Appropriation").Value.ToString()
            varCharges = currentRow.Cells("Charges").Value.ToString()
            varBalance = currentRow.Cells("Appropriation Balance").Value.ToString()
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
            txtName.Text = varName
            cbxFiscalYear.Text = varFiscalYear
            cbxDepartment.Text = varDepartment
            cbxSubDepartment.Text = varSubDepartment
            cbxChartofAccounts.Text = varChartofAccounts
            cbxFund.Text = varFunds
            cbxProject.Text = varProject
            txtOriginalAmount.Text = Double.Parse(varOriginalAmount).ToString("#,0.00")
            txtCharges.Text = Double.Parse(varCharges).ToString("#,0.00")
            txtBalance.Text = Double.Parse(varBalance).ToString("#,0.00")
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
            txtboxload(varName)

        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub
    'Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJanuary.KeyPress, txtFebruary.KeyPress, txtMarch.KeyPress, txtApril.KeyPress, txtMay.KeyPress, txtJune.KeyPress, txtJuly.KeyPress, txtAugust.KeyPress, txtSeptember.KeyPress, txtOctober.KeyPress, txtNovember.KeyPress, txtDecember.KeyPress
    '    If Char.IsControl(e.KeyChar) Then
    '        Exit Sub
    '    End If

    '    If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
    '        e.Handled = True
    '        Exit Sub
    '    End If

    '    Dim textBox As TextBox = CType(sender, TextBox)

    '    If e.KeyChar = "."c AndAlso textBox.Text.Contains(".") Then
    '        e.Handled = True
    '        Exit Sub
    '    End If

    '    If textBox.Text.Contains(".") Then
    '        Dim parts() As String = textBox.Text.Split("."c)
    '        If parts.Length > 1 AndAlso parts(1).Length >= 2 AndAlso textBox.SelectionStart > textBox.Text.IndexOf("."c) Then
    '            e.Handled = True
    '        End If
    '    End If
    'End Sub
    Private Sub txtMonth_KeyPress(sender As Object, e As KeyPressEventArgs) _
    Handles txtAdjustmentJanuary.KeyPress, txtAdjustmentFebruary.KeyPress, txtAdjustmentMarch.KeyPress,
            txtAdjustmentApril.KeyPress, txtAdjustmentMay.KeyPress, txtAdjustmentJune.KeyPress,
            txtAdjustmentJuly.KeyPress, txtAdjustmentAugust.KeyPress, txtAdjustmentSeptember.KeyPress,
            txtAdjustmentOctober.KeyPress, txtAdjustmentNovember.KeyPress, txtAdjustmentDecember.KeyPress

        If Char.IsControl(e.KeyChar) Then
            Exit Sub
        End If

        Dim textBox As TextBox = CType(sender, TextBox)

        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso e.KeyChar <> "-"c Then
            e.Handled = True
            Exit Sub
        End If

        If e.KeyChar = "-"c Then
            ' Allow the minus sign only if it's the first character and not already present
            If textBox.SelectionStart <> 0 OrElse textBox.Text.Contains("-") Then
                e.Handled = True
            End If
            Exit Sub
        End If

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
    Private Sub txtMonthAdjustment_TextChanged(sender As Object, e As EventArgs) _
 Handles txtAdjustmentJanuary.TextChanged, txtAdjustmentFebruary.TextChanged, txtAdjustmentMarch.TextChanged, txtAdjustmentApril.TextChanged,
         txtAdjustmentMay.TextChanged, txtAdjustmentJune.TextChanged, txtAdjustmentJuly.TextChanged, txtAdjustmentAugust.TextChanged,
         txtAdjustmentSeptember.TextChanged, txtAdjustmentOctober.TextChanged, txtAdjustmentNovember.TextChanged, txtAdjustmentDecember.TextChanged

        Dim totalAmount As Decimal = 0
        Dim value As Decimal

        If Decimal.TryParse(txtAdjustmentJanuary.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentFebruary.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentMarch.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentApril.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentMay.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentJune.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentJuly.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentAugust.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentSeptember.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentOctober.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentNovember.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAdjustmentDecember.Text, value) Then totalAmount += value

        varTotalAmountAdjustment = totalAmount.ToString()
        txtAdjustmentAmount.Text = varTotalAmountAdjustment
    End Sub

    Private Sub txtMonth_TextChanged(sender As Object, e As EventArgs) _
     Handles txtJanuary.TextChanged, txtFebruary.TextChanged, txtMarch.TextChanged, txtApril.TextChanged,
             txtMay.TextChanged, txtJune.TextChanged, txtJuly.TextChanged, txtAugust.TextChanged,
             txtSeptember.TextChanged, txtOctober.TextChanged, txtNovember.TextChanged, txtDecember.TextChanged

        ' Remove any non-numeric characters (if any)
        Dim input As String = sender.Text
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
        Dim valuex As Double
        If Double.TryParse(input, valuex) Then
            ' Format the value with commas for thousands separator and 2 decimal places
            input = valuex.ToString("#,0.00")
        End If

        ' Set the formatted value back to the textbox
        sender.Text = input
        sender.SelectionStart = sender.Text.Length ' Keep the cursor at the end



        Dim totalAmount As Decimal = 0
        Dim value As Decimal

        If Decimal.TryParse(txtJanuary.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtFebruary.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtMarch.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtApril.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtMay.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtJune.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtJuly.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtAugust.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtSeptember.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtOctober.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtNovember.Text, value) Then totalAmount += value
        If Decimal.TryParse(txtDecember.Text, value) Then totalAmount += value

        txtOriginalAmount.Text = totalAmount.ToString("#,0.00")


    End Sub
End Class