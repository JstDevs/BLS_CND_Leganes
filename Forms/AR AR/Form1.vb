Imports CrystalDecisions.Shared
Imports System.Data.SqlClient
Imports System.Windows.Documents
Imports Microsoft.Vbe.Interop

Public Class dialogAcknowledgement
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

    Public ppe_selected As String

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        subTriggerButtonPrint()
    End Sub

    Private Sub dialogBeginningBalanceTransfer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0
        Me.Size = New Size(300, 200)

        subComboBoxLoad(cbxPrevFY)
        subComboBoxLoad(cbxNewFY)
    End Sub
    Private Sub subComboBoxLoad(cbxParam As ComboBox)
        strSQL = "SELECT CONCAT([First Name], ' ', LEFT([Middle Name], 1), '. ', [Last Name]) As Name FROM Employee WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)("Name"))
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Function funGetID(cbxParam As ComboBox) As Integer
        strSQL = "SELECT ID FROM Employee WHERE (CONCAT([First Name], ' ', LEFT([Middle Name], 1), '. ', [Last Name]) = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)
        Return dt.Rows(0)("ID")
    End Function
    Public Sub subTriggerButtonPrint()

        Dim strStoredProcedure() As String = {"SP_PPE_Acknowledgement"}
        Dim strSqlParameter() As String = {"@office", "@acknowledge1", "@acknowledge2", "@PPE"}
        Dim strDataType() As String = {"NVarChar", "NVarChar", "NVarChar", "NVarChar"}
        Dim strDataValue() As String = {
            userDepartmentID,
            funGetID(cbxPrevFY),
            funGetID(cbxNewFY),
            ppe_selected
        }

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"Acknowledgement Receipt of Equipment.rpt"}, "Table of Estimated Useful Life of Property, Plant and Equipment")

    End Sub

    Private Sub subPrint(strStoredProcedure() As String, strSqlParameter() As String, strDataType() As String, strDataValue() As String, strReport() As String, strFormText As String)
        Try

            Dim connection As SqlConnection = New SqlConnection(strConnection)

            Dim CommandSQL As New SqlCommand
            CommandSQL.Connection = connection
            CommandSQL.CommandText = strStoredProcedure(0)
            CommandSQL.CommandType = CommandType.StoredProcedure

            Dim SqlParam As SqlParameter
            Dim solutionPath As String = GetSolutionDirectory()

            For x = 0 To strSqlParameter.Length - 1
                Select Case strDataType(x)
                    Case "BigInt"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.BigInt)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDbl(strDataValue(x))

                    Case "Int"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Int)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CInt(strDataValue(x))

                    Case "Date"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Date)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDate(strDataValue(x))

                    Case "DateTime"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.DateTime)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDate(strDataValue(x))

                    Case "Boolean"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Bit)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CBool(strDataValue(x))

                    Case "UniqueIdentifier"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.UniqueIdentifier)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = Guid.Parse(strDataValue(x))

                    Case "Decimal"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Decimal)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDec(strDataValue(x))

                    Case "Numeric"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Decimal)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = CDec(strDataValue(x))

                    Case "VarChar"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.VarChar)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = strDataValue(x)

                    Case "NVarChar"
                        SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.NVarChar)
                        SqlParam.Direction = ParameterDirection.Input
                        SqlParam.Value = strDataValue(x)
                End Select

            Next

            Dim MyDA As New SqlDataAdapter
            MyDA.SelectCommand = CommandSQL

            Dim MyDataTable As New DataTable
            MyDA.Fill(MyDataTable)

            Dim rptDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            rptDocument.Load(Application.StartupPath & "\Reports\" & strReport(0))
            rptDocument.SetDatabaseLogon(strSqlUser, strSqlPassword, strSqlServer, strSqlDatabase)
            rptDocument.SetDataSource(MyDataTable)


            Dim parameterFields As New ParameterFields()
            Dim parameterField As New ParameterField()
            Dim parameterDiscreteValue As New ParameterDiscreteValue()

            frmReport.CrystalReportViewer1.ReportSource = rptDocument
            frmReport.CrystalReportViewer1.Refresh()
            frmReport.Text = strFormText
            frmReport.ShowDialog()
            frmReport.CrystalReportViewer1.ShowPrintButton = True
            frmReport.CrystalReportViewer1.ShowExportButton = True

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class