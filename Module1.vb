Imports System.IO
Imports System.Text
Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Drawing.Imaging
Imports System.Reflection
Imports CrystalDecisions.Shared


Module Module1

    Dim dt As DataTable
    Dim dtTerms As DataTable
    Dim strSQL As String
    Dim commandSQL As SqlCommand
    Public connectionSQL, connectionSQLMobileApp As SqlConnection
    Dim EncryptionKey As String = "BLSPhilippinesCS201122046-008182965"
    Public strConnection, strConnectionMobileApp, strUser, strSourceForm, strSqlUser, strSqlPassword, strSqlDatabase, strSqlServer As String
    Public userEmployeeID, userPositionID, userDepartmentID, userDepartmentCode As String
    Public lngUser As Long

    Public Sub subReadConfig()

        strConnection = Configuration.ConfigurationManager.AppSettings("ConnectionString")
        connectionSQL = New SqlConnection(strConnection)

        strConnectionMobileApp = Configuration.ConfigurationManager.AppSettings("ConnectionStringMobileApp")
        connectionSQLMobileApp = New SqlConnection(strConnectionMobileApp)
    End Sub
    Public Sub subPrint(strStoredProcedure() As String, strSqlParameter() As String, strDataType() As String, strDataValue() As String, strReport() As String, strFormText As String)
        Try

            Dim connection As SqlConnection = New SqlConnection(strConnection)

            Dim CommandSQL As New SqlCommand
            CommandSQL.Connection = connection
            CommandSQL.CommandText = strStoredProcedure(0)
            CommandSQL.CommandType = CommandType.StoredProcedure

            Dim SqlParam As SqlParameter
            Dim solutionPath As String = GetSolutionDirectory()

            For x = 0 To strSqlParameter.Length - 1
                If strDataType(x) = "BigInt" Then
                    SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.BigInt)
                    SqlParam.Direction = ParameterDirection.Input
                    SqlParam.Value = CDbl(strDataValue(x))
                ElseIf strDataType(x) = "Int" Then
                    SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Int)
                    SqlParam.Direction = ParameterDirection.Input
                    SqlParam.Value = CBool(strDataValue(x))
                ElseIf strDataType(x) = "Date" Then
                    SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Date)
                    SqlParam.Direction = ParameterDirection.Input
                    SqlParam.Value = CDate(strDataValue(x))
                ElseIf strDataType(x) = "DateTime" Then
                    SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.DateTime)
                    SqlParam.Direction = ParameterDirection.Input
                    SqlParam.Value = CDate(strDataValue(x))
                ElseIf strDataType(x) = "Boolean" Then
                    SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Bit)
                    SqlParam.Direction = ParameterDirection.Input
                    SqlParam.Value = CBool(strDataValue(x))
                ElseIf strDataType(x) = "UniqueIdentifier" Then
                    SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.UniqueIdentifier)
                    SqlParam.Direction = ParameterDirection.Input
                    SqlParam.Value = CBool(strDataValue(x))
                ElseIf strDataType(x) = "Decimal" Then
                    SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Decimal)
                    SqlParam.Direction = ParameterDirection.Input
                    SqlParam.Value = CBool(strDataValue(x))
                ElseIf strDataType(x) = "Numeric" Then
                    SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.Decimal)
                    SqlParam.Direction = ParameterDirection.Input
                    SqlParam.Value = CBool(strDataValue(x))
                ElseIf strDataType(x) = "VarChar" Then
                    SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.VarChar)
                    SqlParam.Direction = ParameterDirection.Input
                    SqlParam.Value = strDataValue(x)
                ElseIf strDataType(x) = "NVarChar" Then
                    SqlParam = CommandSQL.Parameters.Add(strSqlParameter(x), SqlDbType.NVarChar)
                    SqlParam.Direction = ParameterDirection.Input
                    SqlParam.Value = strDataValue(x)
                End If
            Next

            Dim MyDA As New SqlDataAdapter
            MyDA.SelectCommand = CommandSQL

            Dim MyDataTable As New DataTable
            MyDA.Fill(MyDataTable)

            Dim rptDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument

            rptDocument.Load(solutionPath & "\Reports\" & strReport(0))
            rptDocument.SetDatabaseLogon(strSqlUser, strSqlPassword, strSqlServer, strSqlDatabase)
            rptDocument.SetDataSource(MyDataTable)


            Dim parameterFields As New ParameterFields()
            Dim parameterField As New ParameterField()
            Dim parameterDiscreteValue As New ParameterDiscreteValue()

            'parameterField.ParameterFieldName = "My Parameter"

            '' Assign parameter value
            'parameterDiscreteValue.Value = strParam
            'parameterField.CurrentValues.Add(parameterDiscreteValue)

            '' Add the parameter to the parameter fields collection
            'parameterFields.Add(parameterField)

            '' Assign the parameter fields collection to the CrystalReportViewer
            'frmReport.CrystalReportViewer1.ParameterFieldInfo = parameterFields

            'If strStoredProcedure.Length > 1 Then
            '    For x = 1 To strStoredProcedure.Length - 1
            '        rptDocument.Subreports.Item(strReport(x)).SetDataSource(funSubReportSP(strStoredProcedure(x)))
            '    Next
            'End If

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
    Public Function funExecuteQueryApproval(strQuery As String, parameters As List(Of SqlParameter)) As DataTable
        Dim readerSQL As SqlDataReader
        Dim data_table As New DataTable
        Try
            commandSQL = New SqlCommand(strQuery, connectionSQL)

            ' Add parameters to the command
            If parameters IsNot Nothing Then
                commandSQL.Parameters.AddRange(parameters.ToArray())
            End If

            connectionSQL.Open()
            readerSQL = commandSQL.ExecuteReader()
            data_table.Load(readerSQL)
            connectionSQL.Close()

            Return data_table
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
            Return Nothing
        End Try
    End Function

    Public Function funExecuteNoneQueryApproval(strQuery As String, parameters As List(Of SqlParameter)) As Boolean
        Try
            commandSQL = New SqlCommand(strQuery, connectionSQL)

            ' Add parameters to the command
            If parameters IsNot Nothing Then
                commandSQL.Parameters.AddRange(parameters.ToArray())
            End If

            connectionSQL.Open()
            Dim funBoolean As Boolean = commandSQL.ExecuteNonQuery()
            connectionSQL.Close()

            Return funBoolean
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
            Return False
        End Try
    End Function

    Public Function GetSolutionDirectory() As String
        ' Get the path of the executing assembly
        Dim assemblyPath As String = Assembly.GetExecutingAssembly().Location

        ' Get the directory of the executing assembly
        Dim assemblyDirectory As String = Path.GetDirectoryName(assemblyPath)

        ' Traverse up to the solution directory
        Dim directoryInfo As DirectoryInfo = New DirectoryInfo(assemblyDirectory)

        ' Navigate up until we find the .sln file
        While directoryInfo IsNot Nothing AndAlso Not Directory.GetFiles(directoryInfo.FullName, "*.sln").Any()
            directoryInfo = directoryInfo.Parent
        End While

        ' Return the solution directory path
        Return If(directoryInfo IsNot Nothing, directoryInfo.FullName, String.Empty)
    End Function
    Public Function funEncrypt(clearText As String) As String
        Dim clearBytes As Byte() = Encoding.Unicode.GetBytes(clearText)
        Using encryptor As Aes = Aes.Create()
            Dim pdb As New Rfc2898DeriveBytes(EncryptionKey, New Byte() {&H49, &H76, &H61, &H6E, &H20, &H4D,
         &H65, &H64, &H76, &H65, &H64, &H65,
         &H76})
            encryptor.Key = pdb.GetBytes(32)
            encryptor.IV = pdb.GetBytes(16)
            Using ms As New MemoryStream()
                Using cs As New CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write)
                    cs.Write(clearBytes, 0, clearBytes.Length)
                    cs.Close()
                End Using
                clearText = Convert.ToBase64String(ms.ToArray())
            End Using
        End Using
        Return clearText
    End Function

    Public Function funDecrypt(cipherText As String) As String
        Dim cipherBytes As Byte() = Convert.FromBase64String(cipherText)
        Using encryptor As Aes = Aes.Create()
            Dim pdb As New Rfc2898DeriveBytes(EncryptionKey, New Byte() {&H49, &H76, &H61, &H6E, &H20, &H4D,
         &H65, &H64, &H76, &H65, &H64, &H65,
         &H76})
            encryptor.Key = pdb.GetBytes(32)
            encryptor.IV = pdb.GetBytes(16)
            Using ms As New MemoryStream()
                Using cs As New CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write)
                    cs.Write(cipherBytes, 0, cipherBytes.Length)
                    cs.Close()
                End Using
                cipherText = Encoding.Unicode.GetString(ms.ToArray())
            End Using
        End Using
        Return cipherText
    End Function
    Public Function funExecuteQueryTransaction(strQuery As String, Optional parameters As SqlParameter() = Nothing, Optional transaction As SqlTransaction = Nothing) As DataTable
        Dim data_table As New DataTable()

        Try
            Using connection As New SqlConnection(connectionSQL.ConnectionString)
                Using command As New SqlCommand(strQuery, connection)
                    ' Assign transaction if provided
                    If transaction IsNot Nothing Then
                        command.Transaction = transaction
                    End If

                    ' Assign parameters if provided
                    If parameters IsNot Nothing AndAlso parameters.Length > 0 Then
                        command.Parameters.AddRange(parameters)
                    End If

                    ' Open connection and execute reader
                    connection.Open()
                    Using reader As SqlDataReader = command.ExecuteReader()
                        data_table.Load(reader)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error executing query: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)

            ' If transaction is provided, rollback on exception
            If transaction IsNot Nothing Then
                transaction.Rollback()
            End If
        End Try

        Return data_table
    End Function


    Public Function funExecuteQuery(strQuery As String) As DataTable
        Dim readerSQL As SqlDataReader
        Dim data_table As New DataTable
        Try
            commandSQL = New SqlCommand(strQuery, connectionSQL)

            connectionSQL.Open()
            readerSQL = commandSQL.ExecuteReader()
            data_table.Load(readerSQL)
            connectionSQL.Close()

            Return data_table
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
            Return Nothing
        End Try
    End Function
    Public Function funExecuteQueryImage(strQuery As String, ByVal ParamArray parameters As SqlParameter()) As DataTable
        Dim readerSQL As SqlDataReader
        Dim data_table As New DataTable
        Try
            commandSQL = New SqlCommand(strQuery, connectionSQL)
            If parameters IsNot Nothing Then
                commandSQL.Parameters.AddRange(parameters)
            End If
            connectionSQL.Open()
            readerSQL = commandSQL.ExecuteReader()
            data_table.Load(readerSQL)
            connectionSQL.Close()
            Return data_table
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
            Return Nothing
        End Try
    End Function
    Public Sub getApprovers(docType As String, approvalVersion As String)
        Dim travelSequencesMax As Integer = 3
        Dim obligationSequenceMax As Integer = 2
        Dim disbursementSequenceMax As Integer = 3
        Dim jevSequenceMax As Integer = 2



    End Sub
    Public Sub getFirstSequenceApprovers(docType As String, ApprovalVersion As String, total As String, transaction As SqlTransaction)
        Dim query As String = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
                          "FROM [Approval Matrix] AS a " &
                          "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
                          "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE @docType " &
                          "AND LEFT(a.[Sequence Level], 1) = @condition " &
                          "AND a.[Version] = @ApprovalVersion"

        ' Define parameters
        Dim parameters() As SqlParameter = {
        New SqlParameter("@docType", "%" & docType.ToLower() & "%"),
        New SqlParameter("@condition", 1),
        New SqlParameter("@ApprovalVersion", ApprovalVersion)
    }

        ' Execute the query and fetch results
        Dim dt As DataTable = funExecuteQueryTransaction(query, parameters, transaction)

        Dim varApprovalLink As String = dt(0)("Link ID").ToString()
        Dim approvalMode As String = dt(0)("All Or Majority").ToString()
        Dim approvalRequired As Integer = CInt(dt(0)("Number of Approver"))


    End Sub



    Public Function funExecuteQueryMobileApp(strQuery As String) As DataTable
        Dim readerSQL As SqlDataReader
        Dim data_table As New DataTable
        Try
            commandSQL = New SqlCommand(strQuery, connectionSQLMobileApp)

            connectionSQLMobileApp.Open()
            readerSQL = commandSQL.ExecuteReader()
            data_table.Load(readerSQL)
            connectionSQLMobileApp.Close()

            Return data_table
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQLMobileApp.Close()
            Return Nothing
        End Try
    End Function
    Public Function funExecuteNoneQueryTransaction(query As String, params As SqlParameter(), transaction As SqlTransaction) As Boolean
        Using command As New SqlCommand(query, transaction.Connection, transaction)
            command.Parameters.AddRange(params)
            Return command.ExecuteNonQuery() > 0
        End Using
    End Function

    Public Function funExecuteNoneQueryImage(strQuery As String, ByVal ParamArray parameters As SqlParameter()) As Boolean
        Try
            commandSQL = New SqlCommand(strQuery, connectionSQL)
            If parameters IsNot Nothing Then
                commandSQL.Parameters.AddRange(parameters)
            End If
            connectionSQL.Open()
            Dim funBoolean As Boolean = commandSQL.ExecuteNonQuery()
            connectionSQL.Close()
            Return funBoolean
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
            Return False
        End Try
    End Function
    Public Function funExecuteNoneQuery(strQuery As String) As Boolean
        Try
            commandSQL = New SqlCommand(strQuery, connectionSQL)

            connectionSQL.Open()
            Dim funBoolean As Boolean = commandSQL.ExecuteNonQuery()
            connectionSQL.Close()

            Return funBoolean

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
            Return False
        End Try
    End Function
    Public Function funExecuteNoneQueryMobileApp(strQuery As String) As Boolean
        Try
            commandSQL = New SqlCommand(strQuery, connectionSQLMobileApp)

            connectionSQLMobileApp.Open()
            Dim funBoolean As Boolean = commandSQL.ExecuteNonQuery()
            connectionSQLMobileApp.Close()

            Return funBoolean

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQLMobileApp.Close()
            Return False
        End Try
    End Function

    Public Function funReplace(ByVal strText As String) As String
        Dim replacedText As String = Trim(strText)

        replacedText = replacedText.Replace("&", "and")
        replacedText = replacedText.Replace("'", "''")

        Return replacedText
    End Function

    Public Function funAuditTrail(ByVal strModule As String, ByVal strAction As String, ByVal strScript As String, ByVal strSQLParamValues As String) As String
        Return " INSERT INTO [Audit Trail] (Module, Action, Script, [Param Values], [Created Date]) " &
        "VALUES ( '" & strModule & "', '" & strAction & "', N'" & funReplace(strScript) & "', N'" & strSQLParamValues & "', GETDATE())"
    End Function
    Public Sub funAuditTrailPlus(ByVal strModule As String, ByVal strAction As String, ByVal strScript As String, ByVal strSQLParamValues As String)
        Dim strs As String = " INSERT INTO [Audit Trail] (Module, Action, Script, [Param Values], [Created Date]) " &
        "VALUES ( '" & strModule & "', '" & strAction & "', N'" & funReplace(strScript) & "', N'" & strSQLParamValues & "', GETDATE())"

        funExecuteNoneQuery(strs)

    End Sub

    Public Function funAccess(ByVal module_id As Long, ByVal strField As String)
        strSQL = "SELECT a.ID FROM Users AS a INNER JOIN [User Access] AS c ON a.[User Access ID] = c.ID INNER JOIN [Module Access] AS b ON c.ID = b.[User Access ID] " &
        "WHERE (c.Active = 1) AND (a.ID = " & lngUser & ") AND (b.[Module ID] = " & module_id & ") AND (b." & strField & " = 1)"

        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function funDocumentAccess(ByVal strLinkID As String, ByVal strField As String)
        strSQL = "SELECT [Link ID] FROM [Document Access] " &
        "WHERE (Active = 1) AND ([User ID] = " & lngUser &
        ") AND ([Link ID] = " & strLinkID & ") AND (" & strField & " = 1)"

        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Sub subDataGridViewSort(ByVal dgv As DataGridView)
        For i = 0 To dgv.Columns.Count - 1
            dgv.Columns.Item(i).SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub

    Public Function funGetServerDateTimetwo(transaction As SqlTransaction) As DateTime
        Dim serverDateTime As DateTime
        Using command As New SqlCommand("SELECT GETDATE()", transaction.Connection, transaction)
            serverDateTime = Convert.ToDateTime(command.ExecuteScalar())
        End Using
        Return serverDateTime
    End Function
    Public Function funGenerateUniqueID() As String
        Dim uniqueID As String
        Dim dt As DataTable

        Do
            uniqueID = Guid.NewGuid().ToString()
            dt = funExecuteQuery("SELECT COUNT(*) FROM [Transaction Items] WHERE UniqueID = '" & uniqueID & "'")
        Loop While dt.Rows(0)(0) > 0

        Return uniqueID
    End Function
    Public Function funGetServerDateTime() As Date
        dt = funExecuteQuery("SELECT GETDATE()")
        Return dt.Rows(0)(0)
    End Function
    'Public Function funImageToBase64(ByVal image As Image, ByVal format As ImageFormat) As String
    '    Using ms As New MemoryStream()
    '        image.Save(ms, format)
    '        Dim imageBytes As Byte() = ms.ToArray()
    '        Dim base64String As String = Convert.ToBase64String(imageBytes)
    '        Return base64String
    '    End Using
    'End Function

    Public Function funBase64ToImage(ByVal strBase64code As String) As Image
        Try
            Dim imageBytes As Byte() = Convert.FromBase64String(strBase64code)
            Dim ms As New MemoryStream(imageBytes, 0, imageBytes.Length)
            Dim tmpImage As Image = Image.FromStream(ms, True)
            Return tmpImage

        Catch ex As Exception
            Return Nothing
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Sub ComboBox(placeHolder As String, strToDisplay As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strToDisplay & "]
                 FROM        [" & strDatabaseTable & "]"
        dtTerms = funExecuteQuery(strSQL)
        cbxParam.Items.Clear()
        cbxParam.Items.Insert(0, placeHolder)
        If dtTerms.Rows.Count > 0 Then
            For i = 0 To dtTerms.Rows.Count - 1
                cbxParam.Items.Add(dtTerms.Rows(i)(strToDisplay) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub ComboBoxWithInnerJoined(strToDisplay As String, strColumnName As String, strInnerJoined As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strColumnName & "]." & strToDisplay & "
                  FROM [" & strDatabaseTable & "] INNER JOIN
                  " & strInnerJoined & " ON [" & strDatabaseTable & "].[" & strInnerJoined & " ID] = " & strInnerJoined & ".ID INNER JOIN
                  [" & strColumnName & "] ON [" & strColumnName & "].ID = [" & strColumnName & "].ID"

        dtTerms = funExecuteQuery(strSQL)
        cbxParam.Items.Clear()

        If dtTerms.Rows.Count > 0 Then
            For i = 0 To dtTerms.Rows.Count - 1
                cbxParam.Items.Add(dtTerms.Rows(i)(strToDisplay) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub ComboBoxWithSingleInnerJoined(strToDisplay As String, strColumnName As String, strInnerJoined As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT [" & strInnerJoined & "]." & strColumnName & "
                  FROM [" & strDatabaseTable & "] INNER JOIN
                  " & strInnerJoined & " ON [" & strDatabaseTable & "].[" & strInnerJoined & " ID] = " & strInnerJoined & ".ID "

        dtTerms = funExecuteQuery(strSQL)
        cbxParam.Items.Clear()
        cbxParam.Items.Insert(0, "Select Customer...")
        If dtTerms.Rows.Count > 0 Then
            For i = 0 To dtTerms.Rows.Count - 1
                cbxParam.Items.Add(dtTerms.Rows(i)(strColumnName) & "")
            Next
            cbxParam.SelectedIndex = 0
        End If
    End Sub
    Private Sub subPaymentTermsDataGridComboBox(strToDisplay As String, strColumnName As String, strInnerJoined As String, strDatabaseTable As String, cbxParam As DataGridViewComboBoxColumn)
        strSQL = "SELECT [" & strInnerJoined & "]." & strColumnName & " 
                 FROM        [" & strInnerJoined & "] INNER JOIN
                   [" & strDatabaseTable & "] ON " & strInnerJoined & ".ID = [" & strDatabaseTable & "].[" & strInnerJoined & " ID]"
        dtTerms = funExecuteQuery(strSQL)
        cbxParam.Items.Clear()
        If dtTerms.Rows.Count > 0 Then
            For i = 0 To dtTerms.Rows.Count - 1
                cbxParam.Items.Add(dtTerms.Rows(i)(strColumnName) & "")
            Next
            cbxParam.Selected = 0
        End If
    End Sub

    'Combobox Methods
    Public Sub PaymentTermsComboBox(a As String, b As String, c As String, d As ComboBox)
        ComboBoxWithInnerJoined(a, "Payment Terms", b, c, d)
    End Sub
    Public Sub UnitTermsComboBox(a As String, b As String, c As String, d As DataGridViewComboBoxColumn)
        subPaymentTermsDataGridComboBox(a, "Name", b, c, d)
    End Sub
    Public Sub VendorComboBox(a As String, b As ComboBox)
        ComboBox(a, "Name", "Vendor", b)
    End Sub
    Public Sub AP_ARComboBox(a As String, b As ComboBox)
        ComboBoxWithSingleInnerJoined(a, "Name", "Employee", "AP AR", b)
    End Sub

    Public Sub POComboBox(a As String, b As ComboBox)
        ComboBox(a, "P.O. Number", "AP AR", b)
    End Sub
    Public Sub ItemComboBox(placeHolder As String, B As ComboBox)
        ComboBox(placeHolder, "Name", "Item", B)
    End Sub
End Module
