Imports System.Data.SqlClient
Imports System.Web.UI.WebControls.Expressions
Imports System.Windows.Controls
Imports System.Windows.Documents

Public Class dialogBeginningBalance
    Dim strSQL As String
    Dim SearchField As DataTable
    Dim dtTable As DataTable
    Private Sub dialogAddBeginningBalance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Opacity = 0.9
        If cbxFunds.Items.Count = 0 Then
            ComboBoxHelper.FillComboBox(cbxFunds, "Name", "Funds")
        End If
        LoadSearchField()
        ManageInputs()
        dgvSearchField.ForeColor = Color.Black
    End Sub


    Private Sub ManageInputs()
        If frmBeginningBalance.BoolAdd = False Then
            SelectDialogSearchField()
        Else
            ClearFields()
        End If
    End Sub

    Private Sub ClearFields()
        txtBeginningBalance.Clear()
        cbxFunds.Items.Clear()
        cbxFunds.Text = ""
        ComboBoxHelper.FillComboBox(cbxFunds, "Name", "Funds")
        txtSearch.Clear()
    End Sub


    Private Sub SelectDialogSearchField()
        Dim dgv As New DataGridView()
        dgv = frmBeginningBalance.dgvSearchField
        For Each row As DataGridViewRow In dgvSearchField.Rows
            If row.Cells("Account Name").Value = dgv.SelectedRows(0).Cells("Account").Value Then
                ' Select the entire row
                row.Selected = True
                dgvSearchField.CurrentCell = row.Cells(0) ' Optionally set the current cell
                Exit For
            End If
        Next
    End Sub
    Private Sub BeginningBalance_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBeginningBalance.KeyPress
        ' Check if the pressed key is not a control key and not a digit
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True ' Discard the input
        End If
    End Sub
    Private Sub LoadSearchField()
        strSQL = "SELECT [Account Code], Name as [Account Name], Description FROM [Chart of Accounts]"
        SearchField = funExecuteQuery(strSQL)
        dgvSearchField.DataSource = SearchField
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Search()
    End Sub
    Private Sub Search()
        strSQL = "SELECT [Account Code], Name as [Account Name], Description FROM [Chart of Accounts] WHERE Name Like '%" & txtSearch.Text & "%' or [Account Code] Like '%" & txtSearch.Text & "%' or [Description] Like '%" & txtSearch.Text & "%'"
        SearchField = funExecuteQuery(strSQL)
        dgvSearchField.DataSource = SearchField
    End Sub
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            ' Prevent the beep sound when pressing Enter
            e.SuppressKeyPress = True
            ' Call the search function
            btnSearch.PerformClick()
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click


        Dim Add As Boolean = frmBeginningBalance.BoolAdd
        Dim dgv As New DataGridView
        dgv = frmBeginningBalance.dgvSearchField
        If dgv.RowCount > 0 And Add = True Then
            If dgv.SelectedRows(0).Cells("Account").Value = dgvSearchField.SelectedRows(0).Cells("Account Name").Value Then
                MessageBox.Show("Account can't have multiple balance", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
        End If
        If txtBeginningBalance.Text = "" Then
            MessageBox.Show("Fill Beginning Balance to continue", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        ElseIf cbxFunds.Text = "" Then
            MessageBox.Show("Fill the funds to continue...", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        ElseIf dgvSearchField.SelectedRows.Count = 0 Then
            MessageBox.Show("Select Account in List to continue...", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        Else
            Dim result As DialogResult = MessageBox.Show("Your About to save beginning balance in " & dgvSearchField.SelectedRows(0).Cells("Account Name").Value & "", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If result = DialogResult.Yes Then
                If frmBeginningBalance.BoolAdd = True Then
                    SaveBeginningBalance()
                ElseIf frmBeginningBalance.BoolAdd = False Then
                    EditBeginningBalance()
                Else
                    MessageBox.Show("Please Choose BoolAdd, Please Call Developer", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
                Return
            End If
        End If
    End Sub
    Private Sub EditBeginningBalance()
        Dim dgv As New DataGridView()
        dgv = frmBeginningBalance.dgvSearchField
        Dim FundsID As Int64 = FuncGetID("Funds", "WHERE Name = '" & cbxFunds.Text & "'")
        Dim FiscalYearID As Int64 = FuncGetID("Fiscal Year", "WHERE ID = " & BeginningBalance.FSID & " and Year([Year]) =" & frmBeginningBalance.btnFiscalYear.Text & "")
        connectionSQL.Open()
        Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()
        Dim refID As String = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")
        Try
            Dim Update As String = "UPDATE [Beginning Balance] 
                                    Set  [Fiscal Year ID]= @FiscalYearID
                                        ,[Funds ID] = @FundsID
                                        ,[Chart of Accounts Code] = @ChartOfAccountsCode
                                        ,[Beginning Balance] = @BeginningBalance
                                        ,[Modify By] = @ModifiedBy
                                        ,[Modify Date] = GETDATE()
                                    WHERE ID = @ID"
            Dim Parameter As SqlParameter() = {
                                                New SqlParameter("@ID", dgv.SelectedRows(0).Cells("ID").Value),
                                                New SqlParameter("@FiscalYearID", FiscalYearID),
                                                New SqlParameter("@FundsID", FundsID),
                                                New SqlParameter("@ChartOfAccountsCode", dgvSearchField.SelectedRows(0).Cells("Account Code").Value),
                                                New SqlParameter("@BeginningBalance", txtBeginningBalance.Text),
                                                New SqlParameter("@ModifiedBy", strUser)}
            If Not funExecuteNoneQueryTransaction(Update, Parameter, transaction) Then
                Throw New Exception("Failed to insert Insert Property Classification.")
            End If
            transaction.Commit()
            MessageBox.Show("Classification is successfully Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            connectionSQL.Close()
            BeginningBalance.LoadSearchList()
            Me.Close()
        Catch ex As Exception
            If transaction IsNot Nothing Then
                transaction.Rollback()
            End If
            MessageBox.Show("An error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        If connectionSQL.State = ConnectionState.Open Then
            connectionSQL.Close()
        End If
    End Sub
    Private Sub SaveBeginningBalance()
        Dim FundsID As Int64 = FuncGetID("Funds", "WHERE Name = '" & cbxFunds.Text & "'")
        Dim FiscalYearID As Int64 = FuncGetID("Fiscal Year", "WHERE ID = " & BeginningBalance.FSID & " and  Year([Year]) =" & frmBeginningBalance.btnFiscalYear.Text & "")
        connectionSQL.Open()
        Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()
        Dim refID As String = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")
        Try
            Dim Insert As String = "INSERT INTO [Beginning Balance]([Fiscal Year ID],[Funds ID],[Chart of Accounts Code],[Beginning Balance],[Created By],[Created Date])
                                    VALUES (@FiscalYearID,@FundsID,@ChartOfAccountsCode,@BeginningBalance,@CreatedBy,GetDate())"
            Dim Parameter As SqlParameter() = {
                                                New SqlParameter("@FiscalYearID", FiscalYearID),
                                                New SqlParameter("@FundsID", FundsID),
                                                New SqlParameter("@ChartOfAccountsCode", dgvSearchField.SelectedRows(0).Cells("Account Code").Value),
                                                New SqlParameter("@BeginningBalance", txtBeginningBalance.Text),
                                                New SqlParameter("@CreatedBy", strUser)}
            If Not funExecuteNoneQueryTransaction(Insert, Parameter, transaction) Then
                Throw New Exception("Failed to insert Insert Property Classification.")
            End If
            transaction.Commit()
            MessageBox.Show("Classification is successfully Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            connectionSQL.Close()
            BeginningBalance.LoadSearchList()
            Me.Close()
        Catch ex As Exception
            If transaction IsNot Nothing Then
                transaction.Rollback()
            End If
            MessageBox.Show("An error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        If connectionSQL.State = ConnectionState.Open Then
            connectionSQL.Close()
        End If
    End Sub


    Private Function FuncGetID(Table, Condition)
        strSQL = "SELECT ID FROM [" & Table & "] " & Condition & ""
        dtTable = funExecuteQuery(strSQL)
        Return dtTable(0)(0)
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        If Not txtBeginningBalance.Text = "" Or Not cbxFunds.Text = "" Then
            Dim ConfirmCancel As DialogResult = MessageBox.Show("Do you want to abandon your current inputs?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If ConfirmCancel = DialogResult.Yes Then
                Me.Close()
            Else
                Return
            End If
        Else
            Me.Close()
        End If

    End Sub


End Class