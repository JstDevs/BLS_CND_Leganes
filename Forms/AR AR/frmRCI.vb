Imports System.Data.SqlClient
Imports CrystalDecisions.Shared

Public Class frmRCI
    Dim lngAccessID As Long = 51
    Dim strSQL As String
    Dim dt As DataTable
    Dim subValues As String() = {8, 1000}
    Private Sub frmTrialBalance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon

        Dim resourcesManager = ResourceManager.GetInstance()

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With

        subComboBoxLoad("Name", "Bank", cbxBank)
        subComboBoxLoadNote(cbxApproverOne)
        subComboBoxLoadNote(cbxApproverTwo)
        dgList.ForeColor = Color.Black
    End Sub
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.Items.Add("All Banks")
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Function funGetIDNote(cbxParam As ComboBox) As String
        strSQL = "SELECT ID FROM [Employee] WHERE (CONCAT([First Name], ' ', LEFT([Middle Name], 1), '. ', [Last Name]) = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)("ID")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function
    Private Sub subComboBoxLoadNote(cbxParam As ComboBox)
        strSQL = "SELECT CONCAT([First Name], ' ', LEFT([Middle Name], 1), '. ', [Last Name]) AS Name FROM Employee WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)("Name") & "")
            Next
        End If
    End Sub
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As String
        strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)("ID")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function
    Private Function funGetIDt(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As String
        ' Extract the name part from the ComboBox text
        Dim selectedText As String = cbxParam.Text
        Dim namePart As String = selectedText.Split("-"c)(0).Trim() ' Get the name part only

        ' Split the name into individual parts
        Dim nameParts As String() = namePart.Split(" "c)
        Dim firstName As String = nameParts(0)
        Dim middleName As String = If(nameParts.Length > 2, nameParts(1), "")
        Dim lastName As String = If(nameParts.Length > 2, nameParts(2), nameParts(1))

        ' Build the SQL query to get the ID
        Dim strSQL As String = "SELECT a.ID FROM " & strDatabaseTable & " AS a " &
                           "INNER JOIN [Department] AS b ON a.[Department ID] = b.ID " &
                           "WHERE a.[First Name] = N'" & firstName & "' " &
                           "AND a.[Middle Name] = N'" & middleName & "' " &
                           "AND a.[Last Name] = N'" & lastName & "'"

        ' Execute the query and get the result
        Dim dt As DataTable = funExecuteQuery(strSQL)

        ' Return the ID if found, otherwise return default value
        If dt.Rows.Count > 0 Then
            MessageBox.Show(dt.Rows(0)("ID"))
            Return dt.Rows(0)("ID").ToString()
        Else
            MessageBox.Show("De nada")
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Prepare parameters for the stored procedure
        Dim parameters() As SqlParameter = {
            New SqlParameter("@startDate", dtpFrom.Value.ToString("yyyy-MM-dd")),
            New SqlParameter("@endDate", dtpTo.Value.ToString("yyyy-MM-dd")), ' Assuming dtpEndDate is a DateTimePicker control
            New SqlParameter("@bankID", funGetID("Name", "Funds", cbxBank).ToString()),
            New SqlParameter("@reportNo", txtReport.Text),
            New SqlParameter("@approver1", funGetIDNote(cbxApproverOne).ToString()),
            New SqlParameter("@approver2", funGetIDNote(cbxApproverTwo).ToString())
        }

        ' Execute the stored procedure and retrieve the results into a DataTable
        Dim dtMain As DataTable = funExecuteQueryImage("EXEC SP_RCI @startDate, @endDate, @bankID, @reportNo, @approver1, @approver2", parameters)

        ' Bind the DataTable to the DataGridView
        dgList.DataSource = dtMain

        ' Optional: Format columns if necessary
        'dgList.Columns("Debit").DefaultCellStyle.Format = "N"
        'dgList.Columns("Credit").DefaultCellStyle.Format = "N"

        ' Set column headers or adjust visibility as needed
        'dgList.Columns("Full Name").HeaderText = "Approver Name"
        'dgList.Columns("Position").HeaderText = "Approver Position"

        ' Additional formatting
        dgList.AutoResizeColumns()
    End Sub
    Private Sub subComboBoxForEmployee()
        Try
            ' Define the SQL query
            Dim strSQL As String = "SELECT a.ID, a.[First Name], a.[Middle Name], a.[Last Name], b.Name AS 'Department' " &
                                   "FROM [Employee] AS a " &
                                   "INNER JOIN [Department] AS b ON a.[Department ID] = b.ID " &
                                   "WHERE (a.Active = 1)"

            ' Execute the query and get the results
            Dim dt As DataTable = funExecuteQuery(strSQL)

            ' Clear existing items in the ComboBox before populating
            cbxApproverOne.Items.Clear()
            cbxApproverTwo.Items.Clear()

            ' Check if there are rows in the result
            If dt.Rows.Count > 0 Then
                For Each row As DataRow In dt.Rows
                    ' Retrieve and concatenate the values for display
                    Dim fullName As String = $"{row("First Name")} {row("Middle Name")} {row("Last Name")}"
                    Dim department As String = row("Department").ToString()

                    ' Concatenate the name and department for ComboBox display
                    Dim displayText As String = $"{fullName} - {department}"

                    ' Add the concatenated value to the ComboBox items
                    cbxApproverOne.Items.Add(displayText)
                    cbxApproverTwo.Items.Add(displayText)
                Next

                ' Select the first item in the ComboBox if items were added
                If cbxApproverOne.Items.Count > 0 Then
                    cbxApproverOne.SelectedIndex = 0
                End If
                If cbxApproverTwo.Items.Count > 0 Then
                    cbxApproverTwo.SelectedIndex = 0
                End If
            Else
                ' If no items, you can clear or set default values here if needed
                cbxApproverOne.Items.Clear()
                cbxApproverTwo.Items.Clear()
            End If

        Catch ex As Exception
            ' Display error message if an exception occurs
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If funAccess(lngAccessID, "[Print]") Then
            subTriggerButtonPrintTrialBalance()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub
    Public Sub subTriggerButtonPrintTrialBalance()
        ' Define stored procedure and parameters
        Dim strStoredProcedure() As String = {"SP_RCI"}
        Dim strSqlParameter() As String = {"@startDate", "@endDate", "@bankID", "@reportNo", "@approver1", "@approver2"}
        Dim strDataType() As String = {"DateTime", "DateTime", "NVarChar", "NVarChar", "NVarChar", "NVarChar"}

        ' Prepare parameter values
        Dim strDataValue() As String = {
            dtpFrom.Value.ToString("yyyy-MM-dd"),
            dtpTo.Value.ToString("yyyy-MM-dd"),
            funGetID("Name", "Bank", cbxBank).ToString(),
            txtReport.Text,
            funGetIDNote(cbxApproverOne).ToString(),
            funGetIDNote(cbxApproverTwo).ToString()
        }

        ' Call subPrint with the specified parameters and report details
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"ReportChecksIssued.rpt"}, "frmRCI")
    End Sub

End Class