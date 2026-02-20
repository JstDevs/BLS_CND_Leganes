Imports Microsoft.Vbe.Interop

Public Class dialogBeginningBalanceTransfer
    Dim strSQL, strSQLupdate, strSQLadjustment, strSQLBudget, strSQLTotal As String
    Dim dt As DataTable
    Dim dtAdjustment As DataTable
    Dim dtTotal As DataTable
    Dim boolAdd, boolAdjustmentAdd, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAdjustment As Boolean
    Dim lngDataGridIndex As Long

    Dim lngAccessID As Long = 37
    Dim strTable As String = "[Beginning Balance]"
    Dim varID, varFiscalYear, varDepartment, varSubDepartment, varChartofAccounts, varOriginalAmount, varTotalAmount, varCharges, varBalance, varName, varFunds, varProject As String
    Dim varJanuary, varFebruary, varMarch, varApril, varMay, varJune, varJuly, varAugust, varSeptember, varOctober, varTotalAmountAdjustment, varNovember, varDecember As String
    Dim varAdjustmentJanuary, varAdjustmentFebruary, varAdjustmentMarch, varAdjustmentApril, varAdjustmentMay, varAdjustmentJune, varAdjustmentJuly, varAdjustmentAugust, varAdjustmentSeptember, varAdjustmentOctober, varAdjustmentNovember, varAdjustmentDecember As String


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim prevID As Integer = funGetID("Name", "[Fiscal Year]", cbxPrevFY)
        Dim newID As Integer = funGetID("Name", "[Fiscal Year]", cbxNewFY)
        Dim transferSQL As String

        If prevID = newID Then
            MessageBox.Show("The Fiscal Years cannot be the same!")
        Else
            transferSQL =
            $"INSERT INTO [Beginning Balance] 
                ([Fiscal Year ID]
                ,[Funds ID]
                ,[Chart of Accounts Code]
                ,[Beginning Balance]
                ,[Transaction Type]
                ,[Created By]
                ,[Created Date])
            SELECT {newID} 
                ,bud.[Fund ID]
                ,coa.[Account Code]
                ,SUM(bud.[Total Amount]) - SUM(gle.Credit) - SUM(gle.Debit)
                ,coa.[Normal Balance]
                ,{lngUser}
                ,GETDATE()
            FROM Budget						AS bud
            INNER JOIN [Chart of Accounts]	AS coa ON coa.ID = bud.[Chart of Accounts ID]
            LEFT JOIN [General Ledger]		AS gle ON gle.[Account Code] = coa.[Account Code]
						                        AND gle.[Fund ID] = bud.[Fund ID]
            WHERE bud.[Fiscal Year ID] = {prevID}
            GROUP BY bud.[Fund ID]
                ,coa.[Account Code]
                ,coa.[Normal Balance]"
            dt = funExecuteQuery(transferSQL)
            MessageBox.Show("Transfer was successful")
        End If
    End Sub

    Private Sub dialogBeginningBalanceTransfer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0
        Me.Size = New Size(300, 200)

        subComboBoxLoad("Name", "[Fiscal Year]", cbxPrevFY)
        subComboBoxLoad("Name", "[Fiscal Year]", cbxNewFY)
    End Sub
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & funReplace(cbxParam.Text) & "')"
        dt = funExecuteQuery(strSQL)
        Return dt.Rows(0)("ID")
    End Function
End Class