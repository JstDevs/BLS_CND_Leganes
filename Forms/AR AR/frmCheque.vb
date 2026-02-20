Imports System.Data.SqlClient
Imports System.Runtime.InteropServices.ComTypes
Imports System.Text
Imports System.Web.Services
Imports System.Windows.Documents
Imports CrystalDecisions.Shared
Imports MS.Internal
Imports Org.BouncyCastle.Ocsp

Public Class frmCheque
    Public origin As String
    Dim strSQL As String
    Dim dt As DataTable
    Public dtAttachmentCheck As DataTable
    Public EmployeeIDOne, EmployeeIDTwo, strOrigin As String
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Public bankString, BankIDCheck As String
    Dim lngAccessID As Long = 36
    Dim strTable As String = "Barangay"
    Dim varBank, varStatus, varDV, varDVNo, varSignatoryType, varAccountNumber, varAccountName, varCheckNumber, varBRSTN, varPayee, varWords, varSignatoryOne, varSignatoryTwo, varRemarks, varLinkID, varTransactionApprovalVersion As String
    Dim varAmount, varTotal As Decimal
    Dim varDate As Object
    Public varLink As String
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim approvalText, varApprovalLink As String
    Dim dtApproval As DataTable
    Private toolTip As New ToolTip()
    Dim addCondition As Boolean
    Public varOBR As String
    Public Property PrintThe As String
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            addCondition = False
            txtDV.Text = ""
            lngDataGridIndex = 0
            ClearDataTableRows(dtAttachmentCheck)
            ClearDataGridViewRows(dialogAttachment.dgPublicAttachment)
            dialogAttachment.varLinked = 1
            subclearfields()
            subButtonEnable(False, False, False, True, True)
            lblStatus.Text = "Creating..."


        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub
    Public Sub btnAddPublic()

        addCondition = True
        lngDataGridIndex = 0
        ClearDataTableRows(dtAttachmentCheck)
        ClearDataGridViewRows(dialogAttachment.dgPublicAttachment)
        dialogAttachment.varLinked = 1
        subclearfields()
        subButtonEnable(False, False, False, True, True)
        lblStatus.Text = "Creating..."
    End Sub
    Private Sub subclearfields()
        txtBank.Text = ""
        txtDV.Text = ""
        txtDVNo.Text = ""
        txtBank.Text = ""
        txtAccountName.Text = ""
        txtAccountNumber.Text = ""
        txtCheckNumber.Text = ""
        txtPayee.Text = ""
        txtAmount.Text = ""
        txtWords.Text = ""
        txtBRSTN.Text = ""
        txtSignatoriesOne.Text = ""
        txtSignatoriesTwo.Text = ""
        txtRemarks.Text = ""
    End Sub
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            Try

                If dgList.CurrentCell Is Nothing Then
                    MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                lngDataGridIndex = dgList.CurrentCell.RowIndex
                boolAdd = False
                subButtonEnable(False, False, False, True, True)

            Catch ex As Exception
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

    End Sub

    Public Sub ClearDataTableRows(dt As DataTable)
        ' Clear rows of the DataTable without affecting columns
        If dt IsNot Nothing Then
            dt.Rows.Clear()
        End If
    End Sub
    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub

    Private Sub ClearDataGridViewRows(dgv As DataGridView)
        ' Check if the DataGridView has a data source
        If dgv.DataSource IsNot Nothing Then
            ' Handle different types of data sources
            If TypeOf dgv.DataSource Is DataTable Then
                ' DataGridView is bound to a DataTable
                Dim dataTable As DataTable = DirectCast(dgv.DataSource, DataTable)
                If dataTable IsNot Nothing Then
                    dataTable.Clear()
                End If
            ElseIf TypeOf dgv.DataSource Is BindingSource Then
                ' DataGridView is bound to a BindingSource
                Dim bindingSource As BindingSource = DirectCast(dgv.DataSource, BindingSource)
                If bindingSource IsNot Nothing Then
                    Dim dataTable As DataTable = DirectCast(bindingSource.DataSource, DataTable)
                    If dataTable IsNot Nothing Then
                        dataTable.Clear()
                    End If
                End If
            ElseIf TypeOf dgv.DataSource Is IList Then
                ' DataGridView is bound to a generic list or other collection
                Dim list As IList = DirectCast(dgv.DataSource, IList)
                If list IsNot Nothing Then
                    list.Clear()
                    dgv.DataSource = Nothing
                    dgv.DataSource = list
                End If
            End If
        Else
            ' DataGridView is not bound to a data source, clear rows directly
            dgv.Rows.Clear()
        End If
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        dialogPayable.condition = "Bank"
        dialogPayable.strForm = "Disbursement"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnSignatoryOne.Click
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "CheckSignatoryOne"

        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub

    Private Sub btnSignatoryTwo_Click(sender As Object, e As EventArgs) Handles btnSignatoryTwo.Click
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "CheckSignatoryTwo"

        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub
    Public Sub LoadCommunityTaxCertificateEmployeeOne(customerID As String)
        If Not customerID = " " Then

            strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, b.Name " &
             "FROM Employee AS a " &
             "Inner Join Department As b on a.[Department ID] = b.ID " &
             "WHERE a.ID = @ID "

            Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", customerID)
    }

            Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)


            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)


                Dim firstName As String = If(IsDBNull(row("First Name")), "", row("First Name").ToString())
                Dim middleName As String = If(IsDBNull(row("Middle Name")), "", row("Middle Name").ToString())
                Dim lastName As String = If(IsDBNull(row("Last Name")), "", row("Last Name").ToString())
                Dim tin As String = If(IsDBNull(row("TIN")), "", row("TIN").ToString())
                Dim departmentName As String = If(IsDBNull(row("Name")), "", row("Name").ToString())


                Dim fullName As String = $"{firstName}, {middleName}, {lastName}"


                txtSignatoriesOne.Text = If(String.IsNullOrWhiteSpace(fullName) AndAlso
                                        String.IsNullOrWhiteSpace(tin) AndAlso
                                        String.IsNullOrWhiteSpace(departmentName), " ",
                                        $"{fullName} - {tin}  -  {departmentName}")
            Else

                txtSignatoriesOne.Text = " "
            End If
        Else
            txtSignatoriesOne.Text = " "
        End If
    End Sub


    Private Sub btnSave_Click(sender As Object, e As EventArgs)

    End Sub
    Private Sub dgList_CurrentCellChangedtoDV(sender As Object, e As EventArgs) Handles dgList.CellContentDoubleClick
        If Not dgList.CurrentCell Is Nothing Then
            If strOrigin = "Main" Then

            ElseIf strOrigin = "Disbursement" Then
                frmDisbursementVoucher.LoadCommunityTaxCertificateBank(varBank)
                frmDisbursementVoucher.txtCheckNum.Text = varCheckNumber
                frmDisbursementVoucher.BankID = BankIDCheck

                Me.Close()


            End If
        End If
    End Sub
    Private Sub btnSave_Click_1(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim transactionLog As New StringBuilder()
        If String.IsNullOrEmpty(txtBank.Text) Or
    String.IsNullOrEmpty(txtAccountNumber.Text) Or
    String.IsNullOrEmpty(txtAccountName.Text) Or
    String.IsNullOrEmpty(txtCheckNumber.Text) Or
    String.IsNullOrEmpty(txtBRSTN.Text) Or
    String.IsNullOrEmpty(txtPayee.Text) Or
    String.IsNullOrEmpty(txtAmount.Text) Then
            MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Dim transaction As SqlTransaction = Nothing

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                transaction = connectionSQL.BeginTransaction()
                Dim refID As String = ""

                If boolAdd Then
                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")

                    Dim checkInsertCommand As String = "Insert Into [Check] (Status, [Link ID], [Disbursement ID], [Bank ID], [Signatory Type], [Account Number], [Account Name], " &
                                                       "[Check Number], [BRSTN], [Check Date], [Payee], [Amount], [Words], [Signatory One ID], [Signatory Two ID], Remarks, Active, [Created By], [Created Date], [Approval Progress], [Approval Version]) " &
                                                       "Values (@Status, @LinkID, @DisbursementID, @BankID, @SignatoryType, @AccountNumber, @AccountName, @CheckNumber, @BRSTN, " &
                                                       "@CheckDate, @Payee, @Amount, @Words, @SignatoryOneID, @SignatoryTwoID, @Remarks, @Active, @CreatedBy, GETDATE(), 0, @ApprovalVersion)"
                    Dim communityHeaderParameters As SqlParameter() = {
                         New SqlParameter("@Status", "Requested"),
                       New SqlParameter("@LinkID", refID),
                        New SqlParameter("@DisbursementID", txtDV.Text),
                         New SqlParameter("@BankID", BankIDCheck),
                          New SqlParameter("@SignatoryType", funGetSignatoryType()),
                           New SqlParameter("@AccountNumber", txtAccountNumber.Text),
                            New SqlParameter("@AccountName", txtAccountName.Text),
                             New SqlParameter("@CheckNumber", txtCheckNumber.Text),
                              New SqlParameter("@BRSTN", txtBRSTN.Text),
                               New SqlParameter("@CheckDate", dtpCheckDate.Value),
                                New SqlParameter("@Payee", txtPayee.Text),
                                 New SqlParameter("@Amount", Decimal.Parse(txtAmount.Text)),
                                  New SqlParameter("@Words", txtWords.Text),
New SqlParameter("@SignatoryOneID", If(EmployeeIDOne Is Nothing, " ", EmployeeIDOne)),
New SqlParameter("@SignatoryTwoID", If(EmployeeIDTwo Is Nothing, " ", EmployeeIDTwo)),
                                     New SqlParameter("@Remarks", txtRemarks.Text),
                                      New SqlParameter("@Active", 1),
                                       New SqlParameter("@CreatedBy", strUser),
                                       New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction))
                       }
                    transactionLog.AppendLine("Executing INSERT INTO " & "[Check]")
                    For Each param As SqlParameter In communityHeaderParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(checkInsertCommand, communityHeaderParameters, transaction) Then
                        Throw New Exception("Failed to insert New record.")
                    End If
                    If addCondition = True Then
                        Dim disbursementStatusCommand As String = "UPDATE [Transaction Table] SET [Status] = @Status WHERE [Link ID] = @LinkID"


                        Dim disbursementStatusParameter As SqlParameter() = {
        New SqlParameter("@LinkID", txtDV.Text),
        New SqlParameter("@Status", "Posted, Cheque Requested")
    }
                        transactionLog.AppendLine("Executing update to Disbursement status " & strTable)
                        For Each param As SqlParameter In disbursementStatusParameter
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(disbursementStatusCommand, disbursementStatusParameter, transaction) Then
                            Throw New Exception("Failed")
                        End If
                        '/////////////////////////////

                        If varOBR IsNot Nothing Or varOBR <> "Standalone" Then
                            Dim obligationStatusCommand As String = "UPDATE [Transaction Table] SET [Status] = @Status WHERE [Invoice Number] = @InvoiceNumber"
                            Dim obligationStatusParameter As SqlParameter() = {
            New SqlParameter("@InvoiceNumber", varOBR),
            New SqlParameter("@Status", "Posted, Disbursement Posted, Cheque Requested")
        }
                            transactionLog.AppendLine("Executing update to Disbursement status " & strTable)
                            For Each param As SqlParameter In obligationStatusParameter
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next
                            If Not funExecuteNoneQueryTransaction(obligationStatusCommand, obligationStatusParameter, transaction) Then
                                Throw New Exception("Failed")
                            End If
                        End If

                    End If
                    'else for Edit
                Else
                    Dim checkUpdateCommand As String = "UPDATE [Check] SET " &
                                   "Status = @Status, " &
                                   "[Disbursement ID] = @DisbursementID, " &
                                   "[Bank ID] = @BankID, " &
                                   "[Signatory Type] = @SignatoryType, " &
                                   "[Account Number] = @AccountNumber, " &
                                   "[Account Name] = @AccountName, " &
                                   "[Check Number] = @CheckNumber, " &
                                   "[BRSTN] = @BRSTN, " &
                                   "[Check Date] = @CheckDate, " &
                                   "[Payee] = @Payee, " &
                                   "[Amount] = @Amount, " &
                                   "[Words] = @Words, " &
                                   "[Signatory One ID] = @SignatoryOneID, " &
                                   "[Signatory Two ID] = @SignatoryTwoID, " &
                                   "Remarks = @Remarks, " &
                                   "Active = @Active, " &
                                   "[Modify By] = @CreatedBy, " &
                                   "[Modify Date] = GETDATE() " &
                                   "[Approval Progress] = 0, " &
                                   "[Approval Version] = @ApprovalVersion, " &
                                      "WHERE [ID] = @ID"

                    Dim updateParameters As SqlParameter() = {
                        New SqlParameter("@DisbursementID", " "),
                        New SqlParameter("@BankID", BankIDCheck),
                        New SqlParameter("@SignatoryType", funGetSignatoryType()),
                        New SqlParameter("@AccountNumber", txtAccountNumber.Text),
                        New SqlParameter("@AccountName", txtAccountName),
                        New SqlParameter("@BRSTN", txtBRSTN.Text),
                        New SqlParameter("@CheckDate", dtpCheckDate.Value),
                        New SqlParameter("@Payee", txtPayee.Text),
                        New SqlParameter("@Amount", Decimal.Parse(txtAmount.Text)),
                        New SqlParameter("@Words", txtWords),
                        New SqlParameter("@SignatoryOneID", If(EmployeeIDOne Is Nothing, " ", EmployeeIDOne)),
                        New SqlParameter("@SignatoryTwoID", If(EmployeeIDTwo Is Nothing, " ", EmployeeIDTwo)),
                        New SqlParameter("@Remarks", txtRemarks),
                        New SqlParameter("@Active", 1),
                        New SqlParameter("@CreatedBy", strUser),
                        New SqlParameter("@CheckNumber", txtCheckNumber),
                                                              New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
                                      New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
                    }
                    transactionLog.AppendLine("Executing Update INTO " & "[Check]")
                    For Each param As SqlParameter In updateParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(checkUpdateCommand, updateParameters, transaction) Then
                        Throw New Exception("Failed to update record.")
                    End If


                    'end if of bool add
                End If


                Dim deleteTransactionAttachmentsCommand As String = "DELETE FROM [Attachment] WHERE [Link ID] = @LinkID"
                Dim deleteTransactionAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                funExecuteNoneQueryTransaction(deleteTransactionAttachmentsCommand, deleteTransactionAttachmentsParameters, transaction)


                For Each attachmentRow As DataRow In dtAttachmentCheck.Rows
                    Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
                    Dim dataName As String = attachmentRow("Data Name").ToString()
                    Dim dataType As String = attachmentRow("Data Type").ToString()

                    Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
                                                            "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

                    Dim attachmentParameters As SqlParameter() = {
                        New SqlParameter("@LinkID", refID),
                        New SqlParameter("@DataImage", imageData),
                        New SqlParameter("@DataName", dataName),
                        New SqlParameter("@DataType", dataType)
                    }
                    transactionLog.AppendLine("Executing Insert INTO " & "[Check]")
                    For Each param As SqlParameter In attachmentParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                        Throw New Exception("Failed to insert into Attachment table.")
                    End If
                Next



                ' Commit the transaction
                transaction.Commit()
                connectionSQL.Close()
                funAuditTrailPlus("Check", "sorted in script", transactionLog.ToString(), "")
                subFormLoad()
                MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)


            End If


        Catch ex As Exception

            If transaction IsNot Nothing Then
                transaction.Rollback()
            End If
            MessageBox.Show("An error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the connection
            If connectionSQL.State = ConnectionState.Open Then
                connectionSQL.Close()
            End If
        End Try

    End Sub
    Private Function funGetSignatoryType() As String
        If RBSingle.Checked Then
            Return "Single"
        ElseIf RBDouble.Checked Then
            Return "Double"
        Else
            Return String.Empty ' Or some default value if neither is checked
        End If
    End Function

    Private Sub btnAttachment_Click(sender As Object, e As EventArgs) Handles btnAttachment.Click
        dialogAttachment.strForm = "Check"
        dialogAttachment.BringToFront()
        dialogAttachment.dgAttachmentListPopulate()
        dialogAttachment.ShowDialog()

    End Sub

    Public Sub LoadCommunityTaxCertificateEmployeeTwo(customerID As String)
        If Not customerID = " " Then


            strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, b.Name " &
             "FROM Employee AS a " &
             "Inner Join Department As b on a.[Department ID] = b.ID " &
             "WHERE a.ID = @ID "

            Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", customerID)
    }

            Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

            ' Ensure the result is not empty
            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)

                ' Use If to check for DBNull or Nothing, and assign an empty string if so
                Dim firstName As String = If(IsDBNull(row("First Name")), "", row("First Name").ToString())
                Dim middleName As String = If(IsDBNull(row("Middle Name")), "", row("Middle Name").ToString())
                Dim lastName As String = If(IsDBNull(row("Last Name")), "", row("Last Name").ToString())
                Dim tin As String = If(IsDBNull(row("TIN")), "", row("TIN").ToString())
                Dim departmentName As String = If(IsDBNull(row("Name")), "", row("Name").ToString())

                ' Concatenate the full name and other details
                Dim fullName As String = $"{firstName}, {middleName}, {lastName}"

                ' Set the text, and provide a fallback to a single space if the result is empty
                txtSignatoriesTwo.Text = If(String.IsNullOrWhiteSpace(fullName) AndAlso
                                        String.IsNullOrWhiteSpace(tin) AndAlso
                                        String.IsNullOrWhiteSpace(departmentName), " ",
                                        $"{fullName} - {tin}  -  {departmentName}")
            Else
                ' If no rows are found, set the TextBox to a single space
                txtSignatoriesTwo.Text = " "
            End If
        Else

            txtSignatoriesTwo.Text = " "
        End If

    End Sub

    Public Sub LoadCommunityTaxCertificateBank(bankID As Integer)
        strSQL = "Select [Branch Code], Branch, [Name], [Account Number] From Bank Where Active = 1 And ID = @ID "

        Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", bankID)
        }
        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then


            Dim name As String = dt(0)("Branch Code").ToString()
            Dim branch As String = dt(0)("Branch").ToString()
            Dim accountName As String = dt(0)("Name").ToString()
            Dim accountNumber As String = dt(0)("Account Number").ToString().Replace("-", "")
            txtBank.Text = $"{name}, - {branch}"
            txtAccountName.Text = accountName
            txtAccountNumber.Text = accountNumber
        End If
    End Sub
    Private Sub frmCheque_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AddHandler dgList.CellFormatting, AddressOf dgList_CellFormatting
        Me.Icon = frmDigitization.Icon
        btnPrint.Visible = False

        SetPanelBackgroundImages()

        subFormLoad()
        dgList.ForeColor = Color.Black
    End Sub
    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If Panel2 IsNot Nothing Then
            Panel2.BackgroundImage = resourcesManager.activeBackground
            Panel2.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If


    End Sub
    Private Sub dgList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgList.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Amount"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub
    Private Sub subFormLoad()

        subDataGridViewLoad()
        subArrangeGrid()
        populateAttachmentLocally()
        'gbList.Enabled = True
        boolAdd = True
        'txtSearch.Focus()
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If funAccess(lngAccessID, "[Print]") Then

            subTriggerButtonPrint(dgList)
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Public Sub subTriggerButtonPrint(dgv As DataGridView)


        If dgv.SelectedRows.Count > 0 Then
            ' Get the selected row
            Dim selectedRow As DataGridViewRow = dgv.SelectedRows(0)
            ' Get the value from the "Name" column
            PrintThe = selectedRow.Cells("Link ID").Value.ToString()
            ' Display the value in a message box or use it as needed
        Else
            MessageBox.Show("Please select a row first.")
        End If


        Dim strStoredProcedure() As String = {"SP_Cheque"}
        Dim strSqlParameter() As String = {"@linkID"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"Cheque.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "Check")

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

    Private Sub dgList_CurrentCellChangedtoDV(sender As Object, e As DataGridViewCellEventArgs) Handles dgList.CellContentDoubleClick

    End Sub

    Private Sub Label16_Click(sender As Object, e As EventArgs) Handles Label16.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtDVNo.TextChanged

    End Sub

    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("Disbursement ID").Visible = False
            .Columns("Bank ID").Visible = False
            .Columns("Signatory Type").Visible = False
            .Columns("Signatory Type").Visible = False
            .Columns("Words").Visible = False
            .Columns("Signatory One ID").Visible = False
            .Columns("Signatory Two ID").Visible = False
            .Columns("Remarks").Visible = False
            .Columns("Check Date").Visible = False
            .Columns("BRSTN").Visible = False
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
    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            ClearDataTableRows(dtAttachmentCheck)
            varLink = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()
            varLinkID = varLink
            varStatus = dgList.Item("Status", dgList.CurrentRow.Index).Value.ToString()
            varDV = dgList.Item("Disbursement ID", dgList.CurrentRow.Index).Value.ToString()
            varDVNo = dgList.Item("DV No", dgList.CurrentRow.Index).Value.ToString()
            varBank = dgList.Item("Bank ID", dgList.CurrentRow.Index).Value.ToString()
            varSignatoryType = dgList.Item("Signatory Type", dgList.CurrentRow.Index).Value.ToString()
            varAccountNumber = dgList.Item("Account Number", dgList.CurrentRow.Index).Value.ToString()
            varAccountName = dgList.Item("Account Name", dgList.CurrentRow.Index).Value.ToString()
            varCheckNumber = dgList.Item("Check Number", dgList.CurrentRow.Index).Value.ToString()
            varBRSTN = dgList.Item("BRSTN", dgList.CurrentRow.Index).Value.ToString()
            varDate = dgList.Item("Check Date", dgList.CurrentRow.Index).Value.ToString()
            varPayee = dgList.Item("Payee", dgList.CurrentRow.Index).Value.ToString()
            varAmount = dgList.Item("Amount", dgList.CurrentRow.Index).Value.ToString()
            varTotal = varAmount
            varWords = dgList.Item("Words", dgList.CurrentRow.Index).Value.ToString()
            varSignatoryOne = dgList.Item("Signatory One ID", dgList.CurrentRow.Index).Value.ToString()
            varSignatoryTwo = dgList.Item("Signatory Two ID", dgList.CurrentRow.Index).Value.ToString()
            varRemarks = dgList.Item("Remarks", dgList.CurrentRow.Index).Value.ToString()
            approvalProgress = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString() + 1
            varTransactionApprovalVersion = dgList.Item("Approval Version", dgList.CurrentRow.Index).Value.ToString()
            LoadCommunityTaxCertificateBank(varBank)

            btnPrint.Visible = True

            If varStatus = "Posted" Then
                HideApprovalButtons()
                btnPrint.Text = "Print"
                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)
            ElseIf varStatus = "Rejected" Then

                btnEdit.Enabled = True
                btnPrint.Text = "Preview"
                funGetReason(varStatus, lblStatus)
            Else
                btnPrint.Text = "Preview"
                btnEdit.Enabled = False
                btnPrint.Visible = False
                funGetReason(varStatus, lblStatus)
                Select Case approvalProgress
                    Case 1
                        approvalText = "1 – First"
                    Case 2
                        approvalText = "2 – Second"
                    Case 3
                        approvalText = "3 - Third"
                    Case 4
                        approvalText = "4 - Fourth"
                    Case 5
                        approvalText = "5 - Fifth"
                    Case 6
                        approvalText = "6 - Sixth"
                    Case 7
                        approvalText = "7 - Seventh"
                    Case 8
                        approvalText = "8 - Eighth"
                    Case 9
                        approvalText = "9 - Ninth"
                    Case Else
                        approvalText = "Invalid" ' Optional: Handle unexpected values
                End Select
                subApproval()
            End If
            Select Case varSignatoryType
                Case "Single"
                    RBSingle.Checked = True
                Case "Double"
                    RBDouble.Checked = True
            End Select
            txtAccountNumber.Text = varAccountNumber
            txtAccountName.Text = varAccountName
            txtCheckNumber.Text = varCheckNumber
            txtBRSTN.Text = varBRSTN
            dtpCheckDate.Value = varDate
            txtPayee.Text = varPayee
            txtAmount.Text = varAmount
            txtWords.Text = varWords
            LoadCommunityTaxCertificateEmployeeOne(varSignatoryOne)
            LoadCommunityTaxCertificateEmployeeTwo(varSignatoryTwo)
            txtRemarks.Text = varRemarks
            txtDV.Text = varDV
            txtDVNo.Text = varDVNo
            dialogAttachment.varLinked = varLink
            populateAttachmentLocally()
        End If
    End Sub
    Private Sub populateAttachmentLocally()
        Dim strSQLAttachment As String = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & If(String.IsNullOrEmpty(varLink), "1", varLink) & ""

        dtAttachmentCheck = funExecuteQuery(strSQLAttachment)

    End Sub
    Private Sub subDataGridViewLoad()
        ' FIXED: Correct JOIN - Check.[Disbursement ID] = Transaction Table.[Link ID]
        strSQL = "SELECT a.ID, a.Status, a.[Link ID], a.[Disbursement ID], b.[Invoice Number] as [DV No], a.[Bank ID], a.[Signatory Type], a.[Account Number], a.[Account Name], a.[Check Number], a.[BRSTN], a.[Check Date], a.Payee, a.Amount, " &
             "a.Words, a.[Signatory One ID], a.[Signatory Two ID], a.Remarks, a.[Approval Progress], a.[Approval Version] " &
             "FROM [Check] as a " &
             "LEFT JOIN [Transaction Table] b ON b.[Link ID] = a.[Disbursement ID] " &
             "WHERE (a.Active = 1) ORDER BY a.ID Desc"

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

    Private Sub subOrigin()
        If origin = "Disbursement" Then


        ElseIf origin = "Home" Then


        End If

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()

    End Sub
    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmount.KeyPress
        ' Allow only numeric input, backspace, and decimal point
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "." Then
            e.Handled = True
        End If

        ' Only allow one decimal point
        If e.KeyChar = "." AndAlso txtAmount.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged
        If txtAmount.Text.Length > 0 Then
            Dim amount As Decimal
            Dim currentCursorPosition As Integer = txtAmount.SelectionStart
            Dim textLengthBeforeChange As Integer = txtAmount.Text.Length

            ' Remove commas and format correctly
            Dim rawText As String = txtAmount.Text.Replace(",", "").Replace(".", "")

            If Decimal.TryParse(rawText, amount) Then
                ' Format the amount with commas and two decimal places
                txtAmount.Text = Format(amount / 100, "#,##0.00")

                ' Adjust the cursor position after formatting
                txtAmount.SelectionStart = txtAmount.Text.Length - (textLengthBeforeChange - currentCursorPosition)
            End If
        End If

        ' Convert amount to words
        ConvertAmountToWords()
    End Sub

    Private Sub ConvertAmountToWords()
        Dim amountPaid As Decimal
        If Decimal.TryParse(txtAmount.Text, amountPaid) Then
            txtWords.Text = NumberToWords(amountPaid)
        Else
            txtWords.Text = String.Empty
        End If
    End Sub

    Private Function NumberToWords(amount As Decimal) As String
        Dim integerPart As Long = Math.Floor(amount)
        Dim decimalPart As Integer = Math.Round((amount - integerPart) * 100)

        Dim words As String = ConvertIntegerToWords(integerPart).ToUpper() & " PESOS"

        If decimalPart > 0 Then
            words &= " AND " & decimalPart & "/100"
        End If

        Return words
    End Function

    Private Function ConvertIntegerToWords(number As Long) As String
        Dim words As String = String.Empty

        If number = 0 Then
            Return "ZERO"
        End If

        If number < 0 Then
            Return "MINUS " & ConvertIntegerToWords(Math.Abs(number))
        End If

        Dim unitsMap() As String = {"", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN"}
        Dim tensMap() As String = {"", "", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"}

        If (number \ 1000000000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000000000) & " TRILLION "
            number = number Mod 1000000000000
        End If

        If (number \ 1000000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000000) & " BILLION "
            number = number Mod 1000000000
        End If

        If (number \ 1000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000) & " MILLION "
            number = number Mod 1000000
        End If

        If (number \ 1000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000) & " THOUSAND "
            number = number Mod 1000
        End If

        If (number \ 100) > 0 Then
            words &= ConvertIntegerToWords(number \ 100) & " HUNDRED "
            number = number Mod 100
        End If

        If number > 0 Then
            If words <> String.Empty Then
                words &= "AND "
            End If

            If number < 20 Then
                words &= unitsMap(number)
            Else
                words &= tensMap(number \ 10)
                If (number Mod 10) > 0 Then
                    words &= "-" & unitsMap(number Mod 10)
                End If
            End If
        End If

        Return words
    End Function

    Private Function funNumberofApproverperSequence(linkid As String) As Integer
        Try
            Dim query As String = "SELECT [ID] FROM [dbo].[Approvers] Where [Link ID] = " & linkid & " And [Approval Version] = " & varTransactionApprovalVersion & " "

            Dim dt As DataTable = funExecuteQueryImage(query)

            Return dt.Rows.Count
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Private Function funNumberofSequence() As Integer
        Try
            Dim query As String =
"SELECT a.ID FROM [Approval Matrix] AS a INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID WHERE a.Active = 1 AND 
LOWER(b.[Name]) LIKE '%Check%' And a.[Version] = " & varTransactionApprovalVersion & ""


            Dim dt As DataTable = funExecuteQueryImage(query)

            Return dt.Rows.Count

        Catch ex As Exception
            Return 0
        End Try
    End Function
    Private Function funNumberofApprovedperSequence(linkid As String, sequenceOrder As Integer, invoiceLink As String) As Integer
        sequenceOrder -= 1
        Try
            Dim query As String = "Select ID From [Approval Audit] Where [Link ID] = " & linkid & " AND [Sequence Order] = " & sequenceOrder & " AND [Invoice Link] = " & invoiceLink & " AND [Approval Version] = " & varTransactionApprovalVersion & " "
            Dim dt As DataTable = funExecuteQueryImage(query)

            Return dt.Rows.Count
        Catch ex As Exception
            Return 0
        End Try

    End Function
    Private Function funListedAsApproved(linkid As String) As Boolean
        Dim query As String = "SELECT COUNT(*) AS SequenceCount FROM [Approval Audit] WHERE [Link ID] = @LinkID AND [Position or Employee ID] = @EmployeeID AND [Invoice Link] = " & varLinkID & " AND [Approval Version] = " & varTransactionApprovalVersion & " "
        Dim parameters As SqlParameter() = {
        New SqlParameter("@LinkID", linkid),
        New SqlParameter("@EmployeeID", userEmployeeID)
    }

        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

        If dt.Rows.Count > 0 AndAlso Convert.ToInt32(dt.Rows(0)("SequenceCount")) > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Function funListedAsApprover(linkid As String) As Boolean
        Dim query As String = "SELECT [Position or Employee],[Position or Employee ID],[Amount From],[Amount To]
  FROM [dbo].[Approvers] Where [Link ID] = " & linkid & " And [Approval Version] = " & varTransactionApprovalVersion & " "
        Dim dtapproverlist As DataTable = funExecuteQueryImage(query)
        Dim condition As Integer
        For Each row As DataRow In dtapproverlist.Rows


            Dim positionEmployee As String = row("Position Or Employee")
            Dim positionEmployeeID As Integer = row("Position or Employee ID")
            Dim amountFrom As Decimal = row("Amount From")
            Dim amountTo As Decimal = row("Amount To")


            If (positionEmployee = "Position" AndAlso positionEmployeeID = userPositionID) OrElse (positionEmployee = "Employee" AndAlso positionEmployeeID = userEmployeeID) Then
                If amountFrom <= varTotal And varTotal <= amountTo Then
                    condition = +1
                Else

                End If
            Else

            End If
        Next
        If condition > 0 Then
            Return True
        Else
            Return False

        End If

    End Function
    Private Function getLatestApprovalVersion(transaction As SqlTransaction)

        Dim query As String = "Select MAX(a.[Version]) As [Latest Version] From [Approval Matrix] As a " &
                              "Inner Join [Document Type] As b On a.[Document Type ID] = b.ID " &
                              "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Check%'"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt32(0)
                Else
                    Throw New Exception("Approval Error: Please verify if an approval for 'Check' exists. If none, please add the necessary approval. If the issue persists, contact your system administrator or support provider.")
                End If
            End Using
        End Using


    End Function
    Private Sub subApproval()
        ' Get required approval conditions

        Dim normalizedApprovalText As String = approvalText.Split(" "c)(0).Trim()
        Dim query As String = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
        "FROM [Approval Matrix] AS a " &
        "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Check%' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion"

        Dim parameters() As SqlParameter = {
        New SqlParameter("@condition", normalizedApprovalText),
          New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
    }

        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

        If dt.Rows.Count = 0 Then Exit Sub ' Early exit if no data is found

        varApprovalLink = dt(0)("Link ID").ToString()
        Dim approvalMode As String = dt(0)("All Or Majority").ToString()
        Dim approvalRequired As Integer = CInt(dt(0)("Number of Approver"))
        'Get if status is Posted or not
        If varStatus <> "Posted" Then
            'Approval Mode if all the listed approver per sequence needs to approve the item before posting or going to next sequence
            If approvalMode = "All" Then

                'Compare the number of sequence needed per item to the progress of the sequence per item: if this is the last sequence of the progress
                If funNumberofSequence() = approvalProgress Then

                    If funNumberofApproverperSequence(varApprovalLink) <= funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        HideApprovalButtons()
                    ElseIf funNumberofApproverperSequence(varApprovalLink) - 1 = funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then

                                btnApprove.Text = "Post"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    ElseIf funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then

                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If

                        Else
                            HideApprovalButtons()
                        End If
                    End If
                    'Compare the number of sequence needed per item to the progress of the sequence per item: sequence before the last
                ElseIf funNumberofSequence() > approvalProgress Then
                    If funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    End If
                End If
                'Approval Mode if only required number of approver sequence is needed before posting or going to next sequence
            ElseIf approvalMode = "Majority" Then
                If funNumberofSequence() = approvalProgress Then
                    If funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) = approvalRequired Then
                        HideApprovalButtons()
                    ElseIf approvalRequired - 1 = funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Post"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    ElseIf approvalRequired > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    End If
                ElseIf funNumberofSequence() > approvalProgress Then
                    If funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                btnApprove.Text = "Approve"
                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    End If
                End If
                'Else if the status is not posted
            Else
                HideApprovalButtons()
            End If
        End If
    End Sub
    Private Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
        Dim transactionLog As New StringBuilder()
        Dim reasonForRejection As String = String.Empty

        Dim approvalSQL = "
            SELECT obr.[Invoice Number]
            FROM [Check]					AS chk
            INNER JOIN [Transaction Table]	AS trt ON trt.[Link ID] = chk.[Disbursement ID]
            INNER JOIN [Transaction Table]	AS obr ON obr.[Invoice Number] = trt.[Obligation Request Number]
            WHERE chk.[Disbursement ID] = '" & varDV & "'"
        'MessageBox.Show(approvalSQL)
        Dim approvalDT = funExecuteQuery(approvalSQL)

        Try
            If dgList.CurrentCell Is Nothing Then
                MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MessageBox.Show("Are you sure you want to reject this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                reasonForRejection = InputBox("Please provide a reason for rejection:", "Rejection Reason")
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

                Try
                    Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
                                                  "Status = 'Rejected' " &
                                                  "WHERE ID = @ID"
                    Dim apArUpdateParameters As SqlParameter() = {
                    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
                }

                    If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                        Throw New Exception("Failed to update [Transaction Table] table.")
                    End If
                    If txtDV.Text = "" Then

                    Else

                        Dim disbursementStatusCommand As String = "UPDATE [Transaction Table] SET [Status] = @Status WHERE [Link ID] = @LinkID"


                        Dim disbursementStatusParameter As SqlParameter() = {
        New SqlParameter("@LinkID", txtDV.Text),
        New SqlParameter("@Status", "Posted, Cheque Rejected")
    }
                        transactionLog.AppendLine("Executing update to Disbursement status " & strTable)
                        For Each param As SqlParameter In disbursementStatusParameter
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(disbursementStatusCommand, disbursementStatusParameter, transaction) Then
                            Throw New Exception("Failed")
                        End If
                        '/////////////////////////////
                        Dim obligationStatusCommand As String = "UPDATE [Transaction Table] SET [Status] = @Status WHERE [Invoice Number] = @InvoiceNumber"


                        Dim obligationStatusParameter As SqlParameter() = {
        New SqlParameter("@InvoiceNumber", varOBR),
        New SqlParameter("@Status", "Posted, Disbursement Posted, Cheque Rejected")
    }
                        transactionLog.AppendLine("Executing update to Disbursement status " & strTable)
                        For Each param As SqlParameter In obligationStatusParameter
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(obligationStatusCommand, obligationStatusParameter, transaction) Then
                            Throw New Exception("Failed")
                        End If
                    End If
                    Dim approvalAuditCommand As String = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Rejection Date],[Remarks],[Created By],[Created Date]) " &
                                   "VALUES (@LinkID, @InvoiceLink, GETDATE(), @Remarks, @CreatedBy, GETDATE())"

                    Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
              New SqlParameter("@InvoiceLink", varLinkID),
                New SqlParameter("@Remarks", reasonForRejection),
                New SqlParameter("@CreatedBy", strUser)
            }

                    If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                        Throw New Exception("Failed to update [Approval Audit] table.")
                    End If

                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    subFormLoad()
                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    connectionSQL.Close()
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            connectionSQL.Close()
        End Try
    End Sub


    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click

        Dim approvalSQL = "
            SELECT obr.[Invoice Number]
            FROM [Check]					AS chk
            INNER JOIN [Transaction Table]	AS trt ON trt.[Link ID] = chk.[Disbursement ID]
            INNER JOIN [Transaction Table]	AS obr ON obr.[Invoice Number] = trt.[Obligation Request Number]
            WHERE chk.[Disbursement ID] = '" & varDV & "'"
        'MessageBox.Show(approvalSQL)
        Dim approvalDT = funExecuteQuery(approvalSQL)

        If approvalDT IsNot Nothing AndAlso approvalDT.Rows.Count > 0 Then
            varOBR = approvalDT.Rows(0)("Invoice Number")
        End If

        Dim transactionLog As New StringBuilder()
        numberofApproverperSequence = (funNumberofApproverperSequence(varApprovalLink) - 1) - funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID)

        If dgList.CurrentCell Is Nothing Then
            MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Are you sure you want to Approve this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            connectionSQL.Open()

            Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

            Try
                Dim apArUpdateCommand As String
                Dim approvalAuditCommand As String

                If btnApprove.Text = "Post" Then
                    apArUpdateCommand = "UPDATE [Check] SET " &
                                    "[Approval Progress] = @DocumentType, Status = 'Posted' " &
                                    "WHERE ID = @ID"

                    If txtDV.Text = "" Then

                    Else

                        Dim disbursementStatusCommand As String = "UPDATE [Transaction Table] SET [Status] = @Status WHERE [Link ID] = @LinkID"


                        Dim disbursementStatusParameter As SqlParameter() = {
        New SqlParameter("@LinkID", txtDV.Text),
        New SqlParameter("@Status", "Posted, Cheque Posted")
    }
                        transactionLog.AppendLine("Executing update to Disbursement status " & strTable)
                        For Each param As SqlParameter In disbursementStatusParameter
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(disbursementStatusCommand, disbursementStatusParameter, transaction) Then
                            Throw New Exception("Failed")
                        End If
                        '/////////////////////////////
                        Dim obligationStatusCommand As String = "UPDATE [Transaction Table] SET [Status] = @Status WHERE [Invoice Number] = @InvoiceNumber"


                        Dim obligationStatusParameter As SqlParameter() = {
        New SqlParameter("@InvoiceNumber", varOBR),
        New SqlParameter("@Status", "Posted, Disbursement Posted, Cheque Posted")
    }
                        transactionLog.AppendLine("Executing update to Disbursement status " & strTable)
                        For Each param As SqlParameter In obligationStatusParameter
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(obligationStatusCommand, obligationStatusParameter, transaction) Then
                            Throw New Exception("Failed")
                        End If
                    End If

                ElseIf btnApprove.Text = "Approve" Then
                    If numberofApproverperSequence = 0 Then

                    Else
                        approvalProgress -= 1
                    End If

                    apArUpdateCommand = "UPDATE [Check] SET " &
                                    "[Approval Progress] = @DocumentType " &
                                    "WHERE ID = @ID"
                End If

                Dim apArUpdateParameters As SqlParameter() = {
                New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                New SqlParameter("@DocumentType", approvalProgress)
            }

                If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                    Throw New Exception("Failed to update [Transaction Table] table.")
                End If

                approvalAuditCommand = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Position or Employee],[Position or Employee ID], " &
                                   "[Sequence Order],[Approval Order],[Approval Date],[Rejection Date],[Remarks],[Created By],[Created Date], [Approval Version]) " &
                                   "VALUES (@LinkID, @InvoiceLink, @PositionEmployee, @PositionEmployeeID, @SequenceOrder, @ApprovalOrder, GETDATE(), NULL, NULL, @CreatedBy, GETDATE(), @ApprovalVersion)"

                Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
                New SqlParameter("@InvoiceLink", varLinkID),
                New SqlParameter("@PositionEmployee", "Employee"),
                New SqlParameter("@PositionEmployeeID", userEmployeeID),
                New SqlParameter("@SequenceOrder", approvalOrder),
                New SqlParameter("@ApprovalOrder", numberofApproverperSequence),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
            }

                If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                    Throw New Exception("Failed to update [Approval Audit] table.")
                End If

                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()
                subFormLoad()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                connectionSQL.Close()
            End Try
        End If
    End Sub
    Private Sub funGetReason(Status As String, label As Label)
        ' Clear the existing tooltip first to avoid showing old values
        toolTip.SetToolTip(label, String.Empty)

        ' Define the query and parameters
        Dim parameters() As SqlParameter
        Dim query As String = "SELECT Remarks, [Created By] FROM [Approval Audit] WHERE [Invoice Link] = @InvoiceLink AND ID = (SELECT MAX(ID) FROM [Approval Audit] WHERE [Invoice Link] = @InvoiceLink)"
        parameters = {
        New SqlParameter("@InvoiceLink", varLinkID)
    }

        ' Execute the query
        Dim dt As DataTable = funExecuteQueryImage(query, parameters)

        ' Update the label text and color based on Status
        Select Case Status
            Case "Rejected"
                label.ForeColor = Color.Red  ' Make the label red for rejected
                label.Text = "Status: " & Status

                ' Set the tooltip to Remarks for rejected status
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Dim remarks As String = dt.Rows(0)("Remarks").ToString() & " Rejected By: " & dt.Rows(0)("Created By").ToString()
                    toolTip.SetToolTip(label, remarks)
                Else
                    ' If no Remarks, fall back to status
                    toolTip.SetToolTip(label, Status)
                End If

            Case "Posted"
                label.ForeColor = Color.Green  ' Make the label green for posted
                label.Text = "Status: " & Status
                ' Set the tooltip to the status text
                toolTip.SetToolTip(label, Status)

            Case "Requested"
                label.ForeColor = Color.Yellow  ' Make the label yellow for requested
                label.Text = "Status: " & Status
                ' Set the tooltip to the status text
                toolTip.SetToolTip(label, Status)

            Case Else
                ' Optional: handle other statuses
                label.ForeColor = Color.Black  ' Default to black if the status is unknown
                label.Text = Status
                ' Set the tooltip to the status text
                toolTip.SetToolTip(label, Status)
        End Select
    End Sub

    Private Sub HideApprovalButtons()
        btnApprove.Visible = False
        btnReject.Visible = False
    End Sub
    Private Sub ShowApprovalButtons()
        btnApprove.Visible = True
        btnReject.Visible = True
    End Sub

End Class