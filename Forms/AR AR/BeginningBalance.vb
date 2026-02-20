Imports System.Web.Services.Protocols
Imports System.Windows.Controls

Public Class BeginningBalance
    Shared strSQL As String
    Shared SearchFieldTable As New DataTable
    Shared dtTable As New DataTable
    Friend Shared FSID As Int16
    Public Shared Sub LoadSearchList()
        strSQL = "	SELECT a.ID,b.Year, c.Name as Funds, d.Name as Account,a.[Beginning Balance]
                    FROM [Beginning Balance] as a
	                INNER JOIN [Fiscal Year] as b on a.[Fiscal Year ID] = b.ID
	                INNER JOIN Funds as c on a.[Funds ID] = c.ID
	                left JOIN [Chart of Accounts] as d on a.[Chart of Accounts Code] = d.[Account Code]
                    WHERE b.ID = " & FSID & " "
        SearchFieldTable = funExecuteQuery(strSQL)
        frmBeginningBalance.dgvSearchField.DataSource = SearchFieldTable
        frmBeginningBalance.dgvSearchField.Columns("ID").Visible = False
    End Sub



    Public Shared Sub LoadFiscalYear()
        strSQL = " SELECT [Year],ID FROM [Fiscal Year] WHERE Year([Year]) = Year(GetDate())"
        dtTable = funExecuteQuery(strSQL)
        Dim FSDate As String = dtTable(0)(0)
        Dim FSYear As Date = DateTime.Parse(FSDate)
        FSID = dtTable(0)(1)
        frmBeginningBalance.btnFiscalYear.Text = Year(FSYear)
    End Sub

    Friend Shared Sub DeleteBeginningBalance()
        Dim Deleted As String = frmBeginningBalance.dgvSearchField.SelectedRows(0).Cells("Account").Value
        strSQL = "DElETE 
                  FROM [Beginning Balance]
                  WHERE ID = " & frmBeginningBalance.dgvSearchField.SelectedRows(0).Cells("ID").Value & ""
        dtTable = funExecuteQuery(strSQL)
        LoadSearchList()
        MessageBox.Show("Beginning balance in " & Deleted & " was successfully Deleted!", "System Message!", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Friend Shared Sub LoadBalanceDate()
        Dim SelectedSearchField As DataGridViewRow = frmBeginningBalance.dgvSearchField.CurrentRow
        dialogBeginningBalance.cbxFunds.Text = SelectedSearchField.Cells("Funds").Value
        dialogBeginningBalance.txtBeginningBalance.Text = SelectedSearchField.Cells("Beginning Balance").Value
        dialogBeginningBalance.txtSearch.Text = SelectedSearchField.Cells("Account").Value
    End Sub



End Class
