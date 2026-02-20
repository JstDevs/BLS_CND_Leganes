
Imports System.Data.SqlClient
Imports System.Text

Public Class frmInvoiceAccounts
    Dim strSQL, strSQLupdate, strSQLupdate2, strSQLupdate3, strSQLupdate4, strSQLupdate5 As String
    Dim dt As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 55
    Dim strTable As String = "Item"
    Dim varName, varCode, varCategory, varChargeAccounts, varTaxCode, varEWT As String

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        If ComboBox1.Text = "" Or ComboBox2.Text = "" Then
            MessageBox.Show("Combo boxes can't be empty.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                strSQLupdate = "Update [Service Invoice Accounts] SET [Chart of Accounts ID] = @ChartID, [Modify By] = @User, [Modify Date] = GETDATE() Where ID = 1"
                strSQLupdate2 = "Update [Service Invoice Accounts] SET [Chart of Accounts ID] = @ChartID, [Modify By] = @User, [Modify Date] = GETDATE() Where ID = 2"
                strSQLupdate3 = "Update [Service Invoice Accounts] SET [Chart of Accounts ID] = @ChartID, [Modify By] = @User, [Modify Date] = GETDATE(), Rate = @Rate Where ID = 3"
                strSQLupdate4 = "Update [Service Invoice Accounts] SET [Chart of Accounts ID] = @ChartID, [Modify By] = @User, [Modify Date] = GETDATE(), Rate = @Rate Where ID = 4"
                strSQLupdate5 = "Update [Service Invoice Accounts] SET [Chart of Accounts ID] = @ChartID, [Modify By] = @User, [Modify Date] = GETDATE(), Rate = @Rate Where ID = 5"
                Dim parameterOne As SqlParameter() = {
                New SqlParameter("@ChartID", funGetID("Name", "Chart of Accounts", ComboBox1)),
                New SqlParameter("@User", strUser)
                }
                Dim parameterTwo As SqlParameter() = {
New SqlParameter("@ChartID", funGetID("Name", "Chart of Accounts", ComboBox2)),
New SqlParameter("@User", strUser)
}
                Dim parameterThree As SqlParameter() = {
New SqlParameter("@ChartID", funGetID("Name", "Chart of Accounts", ComboBox3)),
New SqlParameter("@User", strUser),
New SqlParameter("@Rate", TextBox1.Text)
}
                Dim parameterFour As SqlParameter() = {
New SqlParameter("@ChartID", funGetID("Name", "Chart of Accounts", ComboBox4)),
New SqlParameter("@User", strUser),
New SqlParameter("@Rate", TextBox2.Text)
}
                Dim parameterFive As SqlParameter() = {
New SqlParameter("@ChartID", funGetID("Name", "Chart of Accounts", ComboBox5)),
New SqlParameter("@User", strUser),
New SqlParameter("@Rate", TextBox3.Text)
}

                transactionLog.AppendLine("UPDATE " & "[Service Invoice Accounts]")
                For Each param As SqlParameter In parameterOne
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                transactionLog.AppendLine("UPDATE " & "[Service Invoice Accounts]")
                For Each param As SqlParameter In parameterTwo
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                For Each param As SqlParameter In parameterThree
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                For Each param As SqlParameter In parameterFour
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                For Each param As SqlParameter In parameterFive
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next

                funExecuteNoneQueryImage(strSQLupdate, parameterOne)
                funExecuteNoneQueryImage(strSQLupdate2, parameterTwo)
                funExecuteNoneQueryImage(strSQLupdate3, parameterThree)
                funExecuteNoneQueryImage(strSQLupdate4, parameterFour)
                funExecuteNoneQueryImage(strSQLupdate5, parameterFive)

            End If

            funAuditTrailPlus("Invoice Accounts", "sorted in script", transactionLog.ToString(), "")
            subformload()
            MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception

        End Try



    End Sub
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        strSQL = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)
        Return dt.Rows(0)("ID")
    End Function
    Private Sub frmInvoiceAccounts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0


        SetPanelBackgroundImages()

        subformload()
    End Sub
    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If


    End Sub
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strDatabaseColumn & "] FROM [" & strDatabaseTable & "] WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub subformload()
        subComboBoxLoad("Name", "Chart of Accounts", ComboBox1)
        subComboBoxLoad("Name", "Chart of Accounts", ComboBox2)
        subComboBoxLoad("Name", "Chart of Accounts", ComboBox3)
        subComboBoxLoad("Name", "Chart of Accounts", ComboBox4)
        subComboBoxLoad("Name", "Chart of Accounts", ComboBox5)
        loadInvoice()
        loadRate()
    End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            boolAdd = False
            subButtonEnable(False, True, True)

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub loadRate()
        Dim Strstr As String = "Select Rate From [Service Invoice Accounts]"
        Dim dtt As DataTable = funExecuteQuery(Strstr)

        Dim invoiceOne As String = dtt.Rows(2)("Rate").ToString()
        Dim invoiceTwo As String = dtt.Rows(3)("Rate").ToString()
        Dim invoiceThree As String = dtt.Rows(4)("Rate").ToString()
        TextBox1.Text = invoiceOne
        TextBox2.Text = invoiceTwo
        TextBox3.Text = invoiceThree

    End Sub
    Private Sub loadInvoice()
        strSQL = "Select a.Name, b.Name AS 'Chart of Account' From [Service Invoice Accounts] As a " &
        "Inner Join [Chart of Accounts] As b On a.[Chart of Accounts ID] = b.ID " &
        "Where a.ID = 1 Or a.ID = 2 Or a.ID = 3 Or a.ID = 4 Or a.ID = 5 "

        dt = funExecuteQuery(strSQL)

        Dim invoiceOne As String = dt.Rows(0)("Name").ToString()
        Dim invoiceTwo As String = dt.Rows(1)("Name").ToString()
        Dim invoiceThree As String = dt.Rows(2)("Name").ToString()
        Dim invoicefour As String = dt.Rows(3)("Name").ToString()
        Dim invoiceFive As String = dt.Rows(4)("Name").ToString()

        Dim chartOne As String = dt.Rows(0)("Chart of Account").ToString()
        Dim chartTwo As String = dt.Rows(1)("Chart of Account").ToString()
        Dim chartThree As String = dt.Rows(2)("Chart of Account").ToString()
        Dim chartFour As String = dt.Rows(3)("Chart of Account").ToString()
        Dim chartFive As String = dt.Rows(4)("Chart of Account").ToString()

        Label1.Text = invoiceOne
        Label2.Text = invoiceTwo
        Label4.Text = invoiceThree
        Label5.Text = invoicefour
        Label9.Text = invoiceFive

        ComboBox1.Text = chartOne
        ComboBox2.Text = chartTwo
        ComboBox3.Text = chartThree
        ComboBox4.Text = chartFour
        ComboBox5.Text = chartFive

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, False, False)
        Else
            MessageBox.Show("Call System Administrator ", "Error Loading", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub
    Private Sub subButtonEnable(ByVal edit As Boolean, ByVal save As Boolean, ByVal cancel As Boolean)
        btnEdit.Enabled = edit
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
    End Sub
End Class