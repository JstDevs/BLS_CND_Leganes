Imports System.Data.SqlClient
Imports System.Reflection
Imports System.Runtime.CompilerServices.RuntimeHelpers
Imports System.Runtime.Remoting
Imports System.Runtime.Remoting.Messaging
Imports System.Security.Principal
Imports System.Text
Imports System.Xml
Imports CrystalDecisions.Shared
Imports Org.BouncyCastle.Utilities

Public Class frmDisbursementVoucher
    Dim strSQL, strSQLupdate, strSQLAttachment As String
    Dim dt, dtMain As DataTable
    Public customerID, varLink, vendorIDDV, EmployeeID, EmployeeIDPayee, varApprovalLink, varDept, fundCodes As String
    Dim departmentID As String
    Dim dtItemList As DataTable
    Dim dtTaxList As DataTable
    Dim dtTaxable As DataTable
    Dim dtAccumulated As New DataTable()
    Dim dtContra As New DataTable
    Public dtGeneralLedgerDV As New DataTable
    Public dtGeneralLedgerItemsDV As New DataTable
    Public dtContraAccountDV As DataTable
    Public boolChart As Boolean
    Dim LinkID As String
    Public boolAdd, boolEditedTaxes As Boolean
    Dim boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAttachment As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 28
    Dim strTable As String = "[Transaction Table]"
    Dim varStatus As String = ""
    Dim varID, varLinkID, varAPAR, varRequestedBy, varVendorID, varInvoiceNumber, varTaxableSales, varTotal, varBankID, varBank As String
    Dim varReceivedPaymentBy, varCredit, varDebit, varDocumentType, varVendor, varEmployee, varCheckNumber, varTransactionApprovalVersion As String
    Dim varInvoiceDate, varBillingDueDate As Object
    Dim doccurrentNumber, MOP As String
    Dim EWTtotal, VatExemptTotal, RetentionTotal, wtxTotal, discountTotal, vatTotal As Decimal
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer
    Dim approvalText, varOBRTEXT As String
    Dim dtApproval As DataTable
    Public bankString, BankID, checkNumberString, ledgerContraAccount, ledgerContraAccountCode, ledgerContraID, ledgerNormalBalance As String
    Public ledgerlink, customerIDd, ledgerfund, ledgerfundid, ContraID, ContraNormalBalance, condition As String
    Public dtAttachmentsDV, dtStandalone As New DataTable
    Private toolTip As New ToolTip()
    Public isSelectedFromPayeeDV As String
    Dim isMayor As String
    Public isStandalone As Boolean
    Public payorID As String
    Dim saveTempGL As String = "False"
    Dim tempLinkID As String = ""
    Public Property PrintThe As String

    Private Sub frmChequeVoucher_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        Top = 0
        Left = 0

        AddHandler dgvSearchFields.CellFormatting, AddressOf dgvSearchFields_CellFormatting
        AddHandler dgTaxList.CellFormatting, AddressOf dgTaxList_CellFormatting
        AddHandler dgContraList.CellFormatting, AddressOf dgContraList_CellFormatting

        SetPanelBackgroundImages()

        subFormLoad()

        ToolStripSplitButton1.Visible = False
        ToolStripSplitButton2.Visible = False

        dgList.ForeColor = Color.Black
        dgvSearchFields.ForeColor = Color.Black
        dgTaxList.ForeColor = Color.Black
        dgContraList.ForeColor = Color.Black
    End Sub

    Private Sub dgvSearchFields_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvSearchFields.CellFormatting

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgvSearchFields.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Sub-Total", "Amount Due"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub

    Private Sub dgTaxList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgTaxList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Total Withheld Amount"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub

    Private Sub dgContraList_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)

        If e.ColumnIndex >= 0 AndAlso e.Value IsNot Nothing Then
            Dim columnName As String = dgContraList.Columns(e.ColumnIndex).Name


            Dim decimalColumns As String() = {"Code", "Account", "Amount Due"}


            If decimalColumns.Contains(columnName) Then
                Dim value As Decimal
                If Decimal.TryParse(e.Value.ToString(), value) Then
                    e.Value = value.ToString("N2")
                    e.FormattingApplied = True
                End If
            End If
        End If
    End Sub


    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If Panel4 IsNot Nothing Then
            Panel4.BackgroundImage = resourcesManager.activeBackground
            Panel4.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If gbList IsNot Nothing Then
            gbList.BackgroundImage = resourcesManager.activeBackground
            gbList.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ClearDataGridViewRows(dialogList.dgPublicList)
        ClearDataTableRows(dtContraAccountDV)
        ClearDataTableRows(dtGeneralLedgerItemsDV)
        ClearDataGridViewRows(dgvSearchFields)
        ClearDataGridViewRows(dgTaxList)
        ClearDataGridViewRows(dgContraList)
    End Sub
    Private Sub dgAttachmentListPopulate()

        If dgvSearchFields.Rows.Count > 0 Then
            Dim strSQLAttachment As String = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & varLink & ""

            dtAttachmentsDV = funExecuteQuery(strSQLAttachment)


            dialogAttachment.dgPublicAttachment.DataSource = dtAttachmentsDV


            If dtAttachmentsDV.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If
        Else
            Dim strSQLAttachment As String = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & 1 & ""

            dtAttachmentsDV = funExecuteQuery(strSQLAttachment)


            dialogAttachment.dgPublicAttachment.DataSource = dtAttachmentsDV


            If dtAttachmentsDV.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If

        End If

    End Sub

    Private Function ShowForm(formType As Type, formName As String, accessCode As Integer) As Form
        If funAccess(accessCode, "[View]") Then
            For Each child As Form In Me.MdiChildren
                If Not child.GetType() = formType Then
                    child.Close()
                End If
            Next

            Dim newForm As Form = CType(Activator.CreateInstance(formType), Form)
            newForm.MdiParent = frmDigitization
            newForm.StartPosition = FormStartPosition.CenterScreen
            newForm.Dock = DockStyle.Fill
            newForm.Show()

            Return newForm
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
    End Function

    Public Sub LoadCommunityTaxCertificateEmployeePayee(customerID As Integer)
        strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, b.Name, a.[Street Address], a.[ID Number], c.Name as 'Barangay', d.Name As 'Municipality', e.Name As 'Region', a.[ZIP Code]  " &
                 "FROM Employee AS a " &
                 "Left Join Department As b on a.[Department ID] = b.ID " &
                 "Left Join Barangay as c on a.[Barangay ID] = c.ID " &
                 "Left Join Municipality as d on a.[Municipality ID] = d.Code " &
                 "Left Join Region as e on a.[Region ID] = e.Code " &
                 "WHERE a.ID = @ID "
        Dim parameters() As SqlParameter = {
    New SqlParameter("@ID", customerID)
    }

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)
        Dim row As DataRow = dt.Rows(0)
        Dim fullName As String = row("First Name") & ", " & row("Middle Name") & ", " & row("Last Name")
        Dim tin As String = row("TIN").ToString()
        Dim birthdate As String = row("Name").ToString()
        Dim idnum As String = row("ID Number").ToString()


        txtPayeeNumber.Text = tin
        txtVendor.Text = $"{fullName} - {tin}  -  {birthdate}"
        vendorIDDV = customerID
        customerIDd = customerID
        Dim fullAddress As String = dt(0)("Street Address").ToString() & ", " &
                        dt(0)("Barangay").ToString() & ", " &
                        dt(0)("Municipality").ToString() & ", " &
                        dt(0)("Region").ToString() & " " &
                        dt(0)("ZIP Code").ToString()

        txtAddress.Text = fullAddress


        If isSelectedFromPayeeDV = "True" Then
            txtVendor.ReadOnly = True
            txtAddress.ReadOnly = True
        End If


    End Sub
    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White


            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("Requested By").Visible = False
            .Columns("AP AR").Visible = False
            .Columns("Vendor ID").Visible = False
            .Columns("Funds ID").Visible = False
            .Columns("Bank ID").Visible = False
            .Columns("Credit").Visible = False
            .Columns("Debit").Visible = False
            .Columns("Check Number").Visible = False
            .Columns("Mode of Payment").Visible = False
            .Columns("Contra Normal Balance").Visible = False
            .Columns("Received Payment By").Visible = False
            .Columns("Total").Visible = False
            .Columns("Responsibility Center").Visible = False
            .Columns("Employee ID").Visible = False
            .Columns("Approval Progress").Visible = False
            .Columns("VAT Excluded Price").Visible = False
            .Columns("Name").Visible = False
            .Columns("Office Unit Project").Visible = False
            .Columns("Contra Account ID").Visible = False
            .Columns("Approval Version").Visible = False
            .Columns("Status").Width = 200
            .Columns("Invoice Date").Width = 100
            .Columns("Invoice Number").Width = 100
            .Columns("Billing Due Date").Width = 100
            .Columns("Obligation Request Number").Width = 200
            AddHandler .CellPainting, AddressOf dgList_CellPainting
        End With
    End Sub
    Private Sub dgList_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        ' Check if the cell is in the "Status" column
        If e.ColumnIndex >= 0 AndAlso dgList.Columns(e.ColumnIndex).Name = "Status" AndAlso e.RowIndex >= 0 Then
            Dim cellText As String = e.Value?.ToString()

            ' Exit if cellText is empty or not relevant
            If String.IsNullOrEmpty(cellText) Then Return

            ' Split the status text
            Dim parts() As String = cellText.Split(New String() {", "}, StringSplitOptions.None)

            ' Define colors
            Dim postedColor As Color = Color.Green
            Dim pendingColor As Color = Color.Orange
            Dim cancelledColor As Color = Color.Black
            Dim rejectedColor As Color = Color.Red
            Dim textColor As Color = Color.White

            ' Start painting the cell background
            e.PaintBackground(e.CellBounds, True)

            ' Initialize variables for text drawing
            Dim textX As Integer = e.CellBounds.Left + 4 ' Padding from the left
            Dim textY As Integer = e.CellBounds.Top + (e.CellBounds.Height - e.CellStyle.Font.Height) \ 2 ' Center vertically

            Using postedBrush As New SolidBrush(postedColor),
              pendingBrush As New SolidBrush(pendingColor),
                cancelledBrush As New SolidBrush(cancelledColor),
              rejectedBrush As New SolidBrush(rejectedColor),
              textBrush As New SolidBrush(textColor)

                For Each part As String In parts
                    ' Choose background color based on the part text
                    Dim bgBrush As SolidBrush

                    Select Case True
                        Case part = "Posted"
                            bgBrush = postedBrush
                        Case part = "Rejected"
                            bgBrush = rejectedBrush
                        Case part = "Cancelled"
                            bgBrush = cancelledBrush
                        Case part = "Requested"
                            bgBrush = pendingBrush
                        Case part = "Cheque Pending" OrElse part = "Disbursement Pending"
                            bgBrush = pendingBrush
                        Case part = "Cheque Rejected" OrElse part = "Disbursement Rejected"
                            bgBrush = rejectedBrush
                        Case part = "Cheque Posted"
                            bgBrush = postedBrush
                        Case Else
                            bgBrush = pendingBrush ' Default to pending if not matched
                    End Select

                    ' Measure the width of the text part
                    Dim textSize As Size = TextRenderer.MeasureText(part, e.CellStyle.Font)

                    ' Draw background rectangle for the text
                    e.Graphics.FillRectangle(bgBrush, textX, e.CellBounds.Top + 2, textSize.Width, e.CellBounds.Height - 4)

                    ' Draw the text in white on top of the colored background
                    e.Graphics.DrawString(part, e.CellStyle.Font, textBrush, textX, textY)

                    ' Move the X position for the next part, adding a small space between
                    textX += textSize.Width + 4
                Next
            End Using

            ' Indicate that the cell has been custom painted
            e.Handled = True
        End If
    End Sub
    Dim remarksparticular As String = ""
    Private Sub subDataGridViewLoad()
        remarksparticular = ""
        Dim parameters() As SqlParameter

        If Not {1, 2, 3, 4, 18}.Contains(userDepartmentID) Then


            strSQL = "SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Requested By], a.[Invoice Date], " &
         "a.[Vendor ID], a.[Invoice Number], a.[VAT Excluded Price], a.[Billing Due Date], " &
         "a.[Total], a.[Bank ID], a.[Received Payment By], a.Credit, a.Debit, a.[Check Number], a.[Responsibility Center], " &
         "b.Name, a.[Employee ID], a.[Mode of Payment], a.[Office Unit Project], a.[Obligation Request Number], a.[Approval Progress], a.[Approval Version], " &
         "a.[Contra Account ID], a.[Contra Normal Balance], a.[Funds ID], c.Name As 'Fund', a.[Customer ID], a.Remarks " &
         "FROM [Transaction Table] AS a " &
         "Inner Join Department AS b on a.[Responsibility Center] = b.ID " &
          "Inner Join Employee as e on a.[Requested By] = e.ID " &
         "Inner Join Department as d on e.[Department ID] = d.ID " &
         "Inner Join Funds AS c on a.[Funds ID] = c.ID " &
         "WHERE a.Active = 1 AND e.[Department ID] = @deptID AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%' " &
         "ORDER BY a.[Created Date] DESC"
            parameters = {
                    New SqlParameter("@condition", "Disbursement Voucher"),
                     New SqlParameter("@deptID", userDepartmentID)
                    }
            dtMain = funExecuteQueryImage(strSQL, parameters)

        Else

            strSQL = "SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Requested By], a.[Invoice Date], " &
         "a.[Vendor ID], a.[Invoice Number], a.[VAT Excluded Price], a.[Billing Due Date], " &
         "a.[Total], a.[Bank ID], a.[Received Payment By], a.Credit, a.Debit, a.[Check Number], a.[Responsibility Center], " &
         "b.Name, a.[Employee ID], a.[Mode of Payment], a.[Office Unit Project], a.[Obligation Request Number], a.[Approval Progress], a.[Approval Version], " &
         "a.[Contra Account ID], a.[Contra Normal Balance], a.[Funds ID], c.Name As 'Fund', a.[Customer ID], a.Remarks " &
         "FROM [Transaction Table] AS a " &
         "Inner Join Department AS b on a.[Responsibility Center] = b.ID " &
          "Inner Join Employee as e on a.[Requested By] = e.ID " &
         "Inner Join Department as d on e.[Department ID] = d.ID " &
         "Inner Join Funds AS c on a.[Funds ID] = c.ID " &
         "WHERE a.Active = 1 AND LOWER(a.[AP AR]) LIKE '%' + LOWER(@condition) + '%' " &
         "ORDER BY 
    CASE 
        WHEN a.Status = 'Requested' THEN 1
        WHEN a.Status LIKE 'Posted%' THEN 2
        WHEN a.Status = 'Rejected' THEN 3
        WHEN a.Status LIKE 'Cancelled%' THEN 4
        ELSE 5
    END,
    a.[Created Date] DESC"
            parameters = {
                    New SqlParameter("@condition", "Disbursement Voucher")
                    }
            dtMain = funExecuteQueryImage(strSQL, parameters)

        End If


        boolDataGridViewCellClick = False
        dgList.DataSource = dtMain

        'subDataGridViewCellClick()
        boolDataGridViewCellClick = True
        If dtMain.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub
    Public Sub SelectRowByID(targetID As String)
        For Each row As DataGridViewRow In dgList.Rows
            ' Check if the cell value in the "ID" column matches the targetID
            If row.Cells("Obligation Request Number").Value.ToString() = targetID Then
                ' Set the current cell to the first cell in the matching row to select it
                dgList.CurrentCell = row.Cells("Obligation Request Number")
                row.Selected = True
                Exit Sub ' Exit the loop once the row is found and selected
            End If
        Next
    End Sub
    Private Sub dgList_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            btnShowList.Visible = True
            varDept = dgList.Item("Responsibility Center", dgList.CurrentRow.Index).Value.ToString()
            varTransactionApprovalVersion = dgList.Item("Approval Version", dgList.CurrentRow.Index).Value.ToString()
            varID = dgList.Item("ID", dgList.CurrentRow.Index).Value.ToString()
            varLinkID = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()
            ledgerfundid = dgList.Item("Funds ID", dgList.CurrentRow.Index).Value.ToString()
            ledgerfund = dgList.Item("Fund", dgList.CurrentRow.Index).Value.ToString()
            ContraNormalBalance = dgList.Item("Contra Normal Balance", dgList.CurrentRow.Index).Value.ToString()
            ContraID = dgList.Item("Contra Account ID", dgList.CurrentRow.Index).Value.ToString()
            varLink = varLinkID
            txtResp.Text = dgList.Item("Name", dgList.CurrentRow.Index).Value.ToString()
            varStatus = dgList.Item("Status", dgList.CurrentRow.Index).Value.ToString()
            varAPAR = dgList.Item("AP AR", dgList.CurrentRow.Index).Value.ToString()
            varInvoiceDate = dgList.Item("Invoice Date", dgList.CurrentRow.Index).Value.ToString()
            txtNumber.Text = dgList.Item("Invoice Number", dgList.CurrentRow.Index).Value.ToString()

            txtParticulars.Text = dgList.Item("Remarks", dgList.CurrentRow.Index).Value.ToString()
            remarksparticular = dgList.Item("Remarks", dgList.CurrentRow.Index).Value.ToString()

            varBillingDueDate = dgList.Item("Billing Due Date", dgList.CurrentRow.Index).Value.ToString()
            varTotal = dgList.Item("Total", dgList.CurrentRow.Index).Value.ToString()
            varCredit = dgList.Item("Credit", dgList.CurrentRow.Index).Value.ToString()
            varCredit = dgList.Item("Credit", dgList.CurrentRow.Index).Value.ToString()
            varDebit = dgList.Item("Debit", dgList.CurrentRow.Index).Value.ToString()
            EmployeeIDPayee = dgList.Item("Employee ID", dgList.CurrentRow.Index).Value.ToString()
            customerIDd = dgList.Item("Customer ID", dgList.CurrentRow.Index).Value.ToString()

            EmployeeID = dgList.Item("Requested By", dgList.CurrentRow.Index).Value.ToString()
            vendorIDDV = dgList.Item("Vendor ID", dgList.CurrentRow.Index).Value.ToString()
            txtReceivedPaymentBy.Text = dgList.Item("Received Payment By", dgList.CurrentRow.Index).Value.ToString()
            txtCheckNum.Text = dgList.Item("Check Number", dgList.CurrentRow.Index).Value.ToString()
            txtOfficeUnitProject.Text = dgList.Item("Office Unit Project", dgList.CurrentRow.Index).Value.ToString()
            Dim mop As String = dgList.Item("Mode of Payment", dgList.CurrentRow.Index).Value.ToString()
            If mop = "Cash" Then
                RBCash.Checked = True
                RBCheck.Checked = False
                RBOthers.Checked = False
            ElseIf mop = "Check" Then

                RBCash.Checked = False
                RBCheck.Checked = True
                RBOthers.Checked = False
            ElseIf mop = "Others" Then
                RBCash.Checked = False
                RBCheck.Checked = False
                RBOthers.Checked = True
            Else
                ' Optionally handle the case where mop does not match any expected value
                RBCash.Checked = False
                RBCheck.Checked = False
                RBOthers.Checked = False
            End If

            btnEdit.Enabled = False
            btnCancelPost.Enabled = False
            btnCancelPost.Visible = False


            Dim bank As String = dgList.Item("Bank ID", dgList.CurrentRow.Index).Value.ToString()

            If bank = "0" Then
                txtBank.Text = "No Bank"
            Else
                LoadCommunityTaxCertificateBank(bank)
            End If

            dtpInvoiceDate.Value = varInvoiceDate
            dtpPaymentDue.Value = varBillingDueDate
            txtTotal.Text = varTotal

            If String.IsNullOrEmpty(EmployeeIDPayee) And String.IsNullOrEmpty(vendorIDDV) Then
                LoadCustomer(customerIDd)

            ElseIf String.IsNullOrEmpty(customerIDd) And String.IsNullOrEmpty(vendorIDDV) Then
                LoadCommunityTaxCertificateEmployeePayee(EmployeeIDPayee)
            ElseIf Not String.IsNullOrEmpty(EmployeeIDPayee) Then
                LoadCommunityTaxCertificateEmployeePayee(EmployeeIDPayee)
            ElseIf String.IsNullOrEmpty(customerIDd) And String.IsNullOrEmpty(EmployeeIDPayee) Then

                LoadCommunityTaxCertificateVendor(vendorIDDV) 'here
            End If

            LoadCommunityTaxCertificateEmployee(EmployeeID)
            LoadCommunityTaxCertificateData(varLinkID)
            'here
            transactionDataGridView()
            loadContraAccount(varLinkID)
            approvalOrder = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString()
            approvalProgress = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString() + 1

            isMayor = "False"

            lblStatus.Visible = True


            btnCheque.Visible = False
            btnPrint.Visible = True

            If varStatus = "Posted" Then
                HideApprovalButtons()

                If mop = "Check" Then
                    btnCheque.Visible = True
                Else
                    btnCheque.Visible = False
                End If
                btnPrint.Text = "Print"


                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)

                If funAccess(lngAccessID, "[Mayor]") Then
                    isMayor = "True"
                    btnEdit.Enabled = True
                    btnCancelPost.Enabled = True
                    btnCancelPost.Visible = True  'change to true after fix - aaron coment
                    approvalProgress = approvalProgress - 1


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


            ElseIf varStatus = "Rejected" Then
                lblStatus.Text = "Rejected"
                funGetReason(varStatus, lblStatus)
                btnEdit.Enabled = True
                btnPrint.Text = "Preview"
                btnCheque.Visible = False
            ElseIf varStatus = "Cancelled" Then
                lblStatus.Text = "Cancelled"
                funGetReason(varStatus, lblStatus)
                btnEdit.Enabled = False
                btnPrint.Text = "Preview"
                btnCheque.Visible = False
            ElseIf varStatus = "Requested" Then
                btnEdit.Enabled = True
                btnPrint.Text = "Preview"
                btnCheque.Visible = False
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

            ElseIf varStatus = "Posted, Cheque Pending" Or varStatus = "Posted, Cheque Requested" Then
                btnCheque.Text = "Create Cheque"
                btnCheque.Visible = True
                btnPrint.Text = "Print"
                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)

                If funAccess(lngAccessID, "[Mayor]") Then
                    isMayor = "True"
                    btnEdit.Enabled = True
                    btnCancelPost.Enabled = True
                    btnCancelPost.Visible = True  'change to true after fix - aaron coment
                    approvalProgress = approvalProgress - 1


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

                btnPrint.Visible = True
                HideApprovalButtons()
                'Add Cheque Logic here

            ElseIf varStatus = "Posted, Cheque Posted" Then
                btnCheque.Text = "Re-Create Cheque"
                btnCheque.Visible = True
                btnEdit.Enabled = False
                btnPrint.Text = "Print"
                funGetReason(varStatus, lblStatus)

                If funAccess(lngAccessID, "[Mayor]") Then
                    isMayor = "True"
                    btnEdit.Enabled = True
                    btnCancelPost.Enabled = True
                    btnCancelPost.Visible = True  'change to true after fix - aaron coment
                    approvalProgress = approvalProgress - 1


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
                btnPrint.Visible = True
                HideApprovalButtons()
            End If
            txtObligationNumber.Text = dgList.Item("Obligation Request Number", dgList.CurrentRow.Index).Value.ToString()
            varOBRTEXT = dgList.Item("Obligation Request Number", dgList.CurrentRow.Index).Value.ToString()
            getAttachment(varLinkID)
            btnVoucher.Visible = True
            'computeTaxes()
            fetchContraOnClick()
        End If
    End Sub
    Private Sub loadContraAccount(linkId As String)
        Dim parameters() As SqlParameter
        Dim strSQLs As String = "SELECT [Contra Account ID], [Normal Balance], [Amount] FROM [Contra Account] WHERE [Link ID] = @LinkID"
        parameters = {
        New SqlParameter("@LinkID", linkId)
    }
        Dim dt As DataTable = funExecuteQueryImage(strSQLs, parameters)

        ' Loop each Contra Account row found
        For Each row As DataRow In dt.Rows
            Dim contraId As String = row("Contra Account ID").ToString()
            Dim contraNormalBalance As String = row("Normal Balance").ToString()
            Dim varTotal As Decimal = 0
            Decimal.TryParse(row("Amount").ToString(), varTotal)

            ' Now call your original contrAccountClick function for each record
            contrAccountClick(contraId, contraNormalBalance, varTotal)
        Next
    End Sub
    Private Sub contrAccountClick(contra As String, contraBalance As String, total As Decimal)
        Dim parameters() As SqlParameter
        Dim strSQLs As String = "Select Name, [Account Code] From [Chart of Accounts] Where ID = @ID"
        parameters = {
            New SqlParameter("@ID", contra)
            }
        Dim dt As DataTable = funExecuteQueryImage(strSQLs, parameters)

        Dim AccountName As String = dt(0)("Name")
        Dim AccountCode As String = dt(0)("Account Code")

        lblAccount.Text = AccountName
        lblAccountCodes.Text = AccountCode
        lblNormalBalance.Text = contraBalance
        If contraBalance = "Debit" Then
            dtGeneralLedgerDV.Rows.Add(ledgerlink, ledgerfundid, ledgerfund, AccountName, AccountName, AccountCode, total, 0, "Disbursement Voucher")
            dtContraAccountDV.Rows.Add(ledgerlink, ledgerfundid, ledgerfund, AccountName, AccountName, AccountCode, total, 0, "Disbursement Voucher")
        Else contraBalance = "Credit"
            dtGeneralLedgerDV.Rows.Add(ledgerlink, ledgerfundid, ledgerfund, AccountName, AccountName, AccountCode, 0, total, "Disbursement Voucher")
            dtContraAccountDV.Rows.Add(ledgerlink, ledgerfundid, ledgerfund, AccountName, AccountName, AccountCode, 0, total, "Disbursement Voucher")
        End If
    End Sub
    Private Sub subFormLoad()
        Button2.Enabled = True
        isStandalone = False
        btnChooseEmployee.Visible = False
        btnPayable.Visible = False
        btnVendor.Visible = False
        btnApprove.Visible = False
        btnReject.Visible = False
        btnVoucher.Visible = False
        btnCheque.Visible = False
        ClearDataGridViewRows(dgvSearchFields)
        ClearDataGridViewRows(dgTaxList)
        ClearDataGridViewRows(dgContraList)
        ClearDataGridViewRows(dialogList.dgPublicList)
        ClearDataTableRows(dtContraAccountDV)
        ClearDataTableRows(dtGeneralLedgerItemsDV)
        subDataGridViewLoad()
        subArrangeGrid()
        transactionDataGridView()
        subTransactionArrangeGrid()

        'panelVoucher.Enabled = False
        Panel20.Enabled = False
        Panel23.Enabled = False
        Panel37.Enabled = False
        Panel16.Enabled = False
        Panel15.Enabled = False
        Panel12.Enabled = False
        Panel7.Enabled = False
        Panel5.Enabled = False
        tpTax.Enabled = False
        tpContra.Enabled = False

        gbList.Enabled = True
        boolAdd = False
        boolEditedTaxes = False
        boolChart = False
        txtSearch.Focus()
        generalLedgerDataGridView()
        contraLedgerDataGridView()
        generalLedgerItemDataGridView()
        dgAttachmentListPopulate()
        subDataGridViewCellClick()

        If saveTempGL = "True" Then
            saveToTempGL()
        End If



    End Sub
    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        Me.Enabled = False
        Cursor = Cursors.WaitCursor

        ToolStripSplitButton1.Visible = False
        ToolStripSplitButton2.Visible = False



        subFormLoad()

        If tempLinkID <> "" Then
            For Each row As DataGridViewRow In dgList.Rows
                If Not row.IsNewRow AndAlso row.Cells("Link ID").Value IsNot Nothing Then
                    If Convert.ToString(row.Cells("Link ID").Value) = tempLinkID.ToString() Then
                        dgList.ClearSelection()
                        row.Selected = True
                        dgList.CurrentCell = row.Cells(7)
                        boolDataGridViewCellClick = True
                        dgList_CellContentClick(dgList, New DataGridViewCellEventArgs(dgList.CurrentCell.ColumnIndex, row.Index))
                        dgList_CurrentCellChanged(dgList, EventArgs.Empty)


                        If varStatus = "Requested" Then
                            updateToTempGL(dgList)
                        Else
                            updateToGL(dgList)
                        End If

                        tempLinkID = ""
                        Exit For
                    End If
                End If
            Next
        End If


        Cursor = Cursors.Default
        Me.Enabled = True


    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub
    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs)
        If txtVendor.Text = "" Then
            MessageBox.Show("Choose a Payee First", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            Dim customeridds = customerIDd
            dialogPayable.strRequest = "Obligation Request"
            dialogPayable.condition = "Payable"
            dialogPayable.strForm = "Disbursement"

            dialogPayable.BringToFront()
            dialogPayable.ShowDialog()

        End If


    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

    End Sub

    Private Sub btnVendor_Click(sender As Object, e As EventArgs)
        dialogPayable.condition = "Vendor"
        dialogPayable.strForm = "Disbursement"
        dialogPayable.strType = "VendorOBR"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()

    End Sub

    Private Sub btnChooseIndividual_Click(sender As Object, e As EventArgs)
        dialogCitizen.strForm = "Disbursement"
        dialogPayable.strType = "Customer"
        dialogCitizen.BringToFront()
        dialogCitizen.ShowDialog()
    End Sub
    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs)
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "DisbursementPayee"
        dialogPayable.strType = "EmployeeOBR"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub

    Private Sub ToolStripButton21_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If funAccess(lngAccessID, "[Print]") Then
            If varStatus = "Requested" Then
                subTriggerButtonPreview(dgList)
            Else
                subTriggerButtonPrint(dgList)
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

    Private Sub subSearch()
        Dim searchQuery As String = txtSearch.Text.Trim()

        searchQuery = searchQuery.Replace("[", "[[]").Replace("]", "[]]")

        Dim filter As String = String.Format(
    "Status LIKE '%{0}%' OR " &
    "[Invoice Number] LIKE '%{0}%' OR " &
    "Fund LIKE '%{0}%' OR " &
    "[Obligation Request Number] LIKE '%{0}%' OR " &
    "CONVERT([Customer ID], 'System.String') LIKE '%{0}%' OR " &
    "CONVERT([Invoice Date], 'System.String') LIKE '%{0}%' OR " &
    "CONVERT([Billing Due Date], 'System.String') LIKE '%{0}%'",
    searchQuery
)

        If dgList.DataSource Is Nothing OrElse Not TypeOf dgList.DataSource Is DataTable Then
            MessageBox.Show("No data source found for the DataGridView.")
            Return
        End If

        Dim dataTable As DataTable = TryCast(dgList.DataSource, DataTable)
        If dataTable IsNot Nothing Then
            dataTable.DefaultView.RowFilter = filter
        End If

        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If
    End Sub

    Private Sub VendorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles btnVendor.Click
        payorID = "Vendor"
        dialogPayable.condition = "Vendor"
        dialogPayable.strForm = "Disbursement"
        dialogPayable.strType = "VendorOBR"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub

    Private Sub EmployeeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles btnChooseEmployee.Click
        payorID = "Employee"
        dialogPayable.condition = "Employee"
        dialogPayable.strForm = "DisbursementPayee"
        dialogPayable.strType = "EmployeeOBR"
        dialogPayable.BringToFront()
        dialogPayable.ShowDialog()
    End Sub

    Private Sub InidividualToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InidividualToolStripMenuItem.Click
        payorID = "Individual"
        dialogCitizen.strForm = "Disbursement"
        dialogPayable.strType = "Customer"
        dialogCitizen.BringToFront()
        dialogCitizen.ShowDialog()
    End Sub

    Private Sub ChooseEmployeeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles btnVoucher.Click
        'If funAccess(27, "[View]") Then
        '    frmObligation.BringToFront()
        '    frmObligation.MdiParent = frmDigitization
        '    frmObligation.Show()
        '    frmObligation.SelectRowByID(varOBRTEXT)
        'Else
        '    MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'End If

        Dim form As frmObligation = CType(ShowForm(GetType(frmObligation), "Obligation", 27), frmObligation)
        If form IsNot Nothing Then
            form.SelectRowByID(varOBRTEXT)
        End If
    End Sub

    'Private Sub ChooseIndividualToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChooseIndividualToolStripMenuItem.Click
    '    If funAccess(27, "[View]") Then
    '        frmFURS.BringToFront()
    '        frmFURS.MdiParent = frmDigitization
    '        frmFURS.Show()
    '        frmFURS.SelectRowByID(varOBRTEXT)
    '    Else
    '        MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '    End If
    'End Sub

    Private Sub ChooseIndividualToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChooseIndividualToolStripMenuItem.Click
        Dim form As frmFURS = CType(ShowForm(GetType(frmFURS), "FURS", 27), frmFURS)
        If form IsNot Nothing Then
            form.SelectRowByID(varOBRTEXT)
        End If
    End Sub

    Private Sub chooseObr_Click(sender As Object, e As EventArgs) Handles btnPayable.Click
        If txtVendor.Text = "" Then
            MessageBox.Show("Choose a Payee First", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            isStandalone = False
            dialogPayable.strRequest = "Obligation Request"
            dialogPayable.condition = "Payable"
            dialogPayable.strForm = "Disbursement"

            dialogPayable.BringToFront()
            dialogPayable.ShowDialog()

        End If


    End Sub

    'Private Sub ChooseDepartmentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles btnPayable.Click
    '    If txtVendor.Text = "" Then
    '        MessageBox.Show("Choose a Payee First", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '    Else

    '        customerIDd = customerIDd

    '        dialogPayable.strType = "EmployeeOBR"
    '        dialogPayable.condition = "Payable"
    '        dialogPayable.strForm = "Disbursement"
    '        dialogPayable.strRequest = "Obligation Request"

    '        dialogPayable.BringToFront()
    '        dialogPayable.ShowDialog()
    '    End If
    'End Sub

    Private Sub ChooseFURSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChooseFURSToolStripMenuItem.Click
        If txtVendor.Text = "" Then
            MessageBox.Show("Choose a Payee First", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            isStandalone = False
            dialogPayable.condition = "Payable"
            dialogPayable.strForm = "Disbursement"
            dialogPayable.strRequest = "Fund Utilization Request"

            dialogPayable.BringToFront()
            dialogPayable.ShowDialog()
        End If
    End Sub

    Private Sub CreateStandaloneRequestToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CreateStandaloneRequestToolStripMenuItem.Click
        If funAccess(27, "[View]") Then
            isStandalone = True
            dialogStandalone.BringToFront()
            dialogStandalone.MdiParent = frmDigitization
            dialogStandalone.Show()
            'dialogStandalone.SelectRowByID(varOBRTEXT)

            txtObligationNumber.Text = "Standalone"
            txtOfficeUnitProject.Text = "Standalone"

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub txtVendor_TextChanged(sender As Object, e As EventArgs) Handles txtVendor.TextChanged
        If boolAdd Then
            txtReceivedPaymentBy.Text = txtVendor.Text
        End If
    End Sub

    Private Sub btnCheque_Click(sender As Object, e As EventArgs) Handles btnCheque.Click
        If funAccess(36, "[View]") Then
            If funAccess(36, "[Add]") Then


                frmCheque.BringToFront()
                frmCheque.MdiParent = frmDigitization
                frmCheque.Show()
                frmCheque.btnAddPublic()

                Dim vendorText As String = txtVendor.Text

                Dim dashCount As Integer = vendorText.Count(Function(c) c = "-"c)

                If dashCount >= 2 Then
                    vendorText = vendorText.Split("-"c)(0)
                End If

                vendorText = vendorText.Replace(",", "").Trim()
                frmCheque.txtDV.Text = varLinkID
                frmCheque.txtDVNo.Text = txtNumber.Text
                frmCheque.txtPayee.Text = vendorText
                frmCheque.txtAmount.Text = txtTotal.Text
                frmCheque.varOBR = txtObligationNumber.Text
            Else
                MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub dgList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgList.CellContentClick
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim newRow As DataRow = dtContra.NewRow()
        newRow("ID") = 1
        newRow("Account") = "x"
        newRow("Code") = Date.Now.ToString
        newRow("Normal Balance") = "z"
        newRow("Amount") = 1
        dtContra.Rows.Add(newRow)

        'MessageBox.Show(dtContra.Rows.Count)
    End Sub

    Private Sub btnAttachment_Click(sender As Object, e As EventArgs) Handles btnAttachment.Click
        dialogAttachment.strForm = "Disbursement"
        dialogAttachment.BringToFront()
        dialogAttachment.ShowDialog()
    End Sub



    Private Sub btnVoucher_Click(sender As Object, e As EventArgs)

        'If funAccess(27, "[View]") Then
        '    frmObligation.BringToFront()
        '    frmObligation.MdiParent = frmDigitization
        '    frmObligation.Show()
        '    frmObligation.SelectRowByID(varOBRTEXT)
        'Else
        '    MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'End If

        Dim form As frmObligation = CType(ShowForm(GetType(frmObligation), "Obligation", 27), frmObligation)
        If form IsNot Nothing Then
            form.SelectRowByID(varOBRTEXT)
        End If
    End Sub
    Public tiRemarks As String
    Public tiFPP As String
    Public tiParticulars As String
    Public tiAccountName As String
    Public tiQuantity As String
    Public tiPrice As String
    Public tiTaxName As String
    Public tiTaxRate As String
    Public tiDiscountRate As String
    Public tiUnit As String
    Public tiSubTotal As String
    Public tiEwtRate As String
    Public tiRetentionRate As String
    Public trasactionItemID As String
    Public trasactionItemLinkID As String
    Public tiChargeAccountID As String
    Public tiVatable As Boolean
    Public tiVatExempt As Boolean
    Public tiNormalBalance As String
    Public tiVatablePrice As String
    Public tiVatExemptValue As String

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'For x = 0 To dgvSearchFields.ColumnCount
        '    MessageBox.Show(dgvSearchFields.SelectedRows(0).Cells(x).Value.ToString)
        'Next



        'MessageBox.Show(dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value.ToString)

        If dgvSearchFields.CurrentCell Is Nothing Then
            MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If



        trasactionItemID = dgvSearchFields.Item(0, dgvSearchFields.CurrentRow.Index).Value





        Try
            If boolAdd Then
                strSQL = "Select a.[Link ID], a.Remarks, a.FPP, b.Name as [Particular], c.Name as [Account Name], a.Quantity, a.Price, a.[Tax Name], a.[Tax Rate], a.[Discount Rate], a.[EWT Rate] as ewtRates, a.[Retention Rate] as retentionRates, e.Name as Unit, a.[Sub-Total], a.[Charge Account ID], a.Vatable, a.[Vat Exempt], a.[Vat Exempt Value], a.[Normal Balance], a.[Price Vat Exclusive] from [Transaction Items] a
  left join Budget d on d.[ID] = a.[Charge Account ID]
  left join [Item] b on a.[Item ID] = b.ID
  left join [Chart of Accounts] c on d.[Chart of Accounts ID] = c.ID
  left join [Item Unit] e on a.[Item Unit ID] = e.ID
  where a.ID = @ID"
            Else
                strSQL = "Select a.[Link ID], a.Remarks, a.FPP, b.Name as [Particular], c.Name as [Account Name], a.Quantity, a.Price, a.[Tax Name], a.[Tax Rate], a.[Discount Rate], a.[EWT Rate] as ewtRates, a.[Retention Rate] as retentionRates, e.Name as Unit, a.[Sub-Total], a.[Charge Account ID], a.Vatable, a.[Vat Exempt], a.[Vat Exempt Value], a.[Normal Balance], a.[Price Vat Exclusive] from [Transaction Items] a
  left join Budget d on d.[ID] = a.[Charge Account ID]
  left join [Item] b on a.[Item ID] = b.ID
  left join [Chart of Accounts] c on a.[Charge Account ID] = c.ID
  left join [Item Unit] e on a.[Item Unit ID] = e.ID
  where a.ID = @ID"
            End If


            Dim parameters() As SqlParameter = {
                New SqlParameter("@ID", trasactionItemID)
            }

            Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)
                With Me
                    Dim vatable As Boolean = False

                    trasactionItemLinkID = If(IsDBNull(row("Remarks")), "", row("Remarks").ToString().Trim())
                    tiRemarks = If(IsDBNull(row("Remarks")), "", row("Remarks").ToString().Trim())
                    tiFPP = If(IsDBNull(row("FPP")), "", row("FPP").ToString().Trim())
                    tiParticulars = If(IsDBNull(row("Particular")), "", row("Particular").ToString().Trim())
                    tiAccountName = If(IsDBNull(row("Account Name")), "", row("Account Name").ToString().Trim())
                    tiQuantity = If(IsDBNull(row("Quantity")), "", row("Quantity").ToString().Trim())
                    tiPrice = If(IsDBNull(row("Price")), "", row("Price").ToString().Trim())
                    tiTaxName = If(IsDBNull(row("Tax Name")), "", row("Tax Name").ToString().Trim())
                    tiTaxRate = If(IsDBNull(row("Tax Rate")), "", row("Tax Rate").ToString().Trim())
                    tiDiscountRate = If(IsDBNull(row("Discount Rate")), "", row("Discount Rate").ToString().Trim())
                    tiUnit = If(IsDBNull(row("Unit")), "", row("Unit").ToString().Trim())
                    tiSubTotal = If(IsDBNull(row("Sub-Total")), "", row("Sub-Total").ToString().Trim())
                    tiEwtRate = If(IsDBNull(row("ewtRates")), "", row("ewtRates").ToString().Trim())
                    tiRetentionRate = If(IsDBNull(row("retentionRates")), "0", row("retentionRates").ToString().Trim())
                    tiChargeAccountID = If(IsDBNull(row("Charge Account ID")), "", row("Charge Account ID").ToString().Trim())
                    tiVatable = If(IsDBNull(row("Vatable")), False, Convert.ToBoolean(row("Vatable")))
                    tiVatExempt = If(IsDBNull(row("Vat Exempt")), False, Convert.ToBoolean(row("Vat Exempt")))
                    tiVatExemptValue = If(IsDBNull(row("Vat Exempt Value")), "0", row("Vat Exempt Value").ToString().Trim())
                    tiNormalBalance = If(IsDBNull(row("Normal Balance")), "", row("Normal Balance").ToString().Trim())
                    tiVatablePrice = If(IsDBNull(row("Price Vat Exclusive")), "", row("Price Vat Exclusive").ToString().Trim())

                End With
            End If


            dialogItemDV.SetParentForm(Me)
            dialogItemDV.BringToFront()
            dialogItemDV.ShowDialog()

        Catch ex As Exception

            MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally

        End Try


    End Sub



    Private Sub btnChooseAccount_Click(sender As Object, e As EventArgs) Handles btnChooseAccount.Click
        ContraID = 0
        frmChartofAccounts.strOrigin = "Voucher"
        frmChartofAccounts.BringToFront()
        frmChartofAccounts.ShowDialog()

        Dim newRow As DataRow = dtContra.NewRow()

        If ContraID = 0 Then
            '
        Else
            'MessageBox.Show(lblAccountCodes.Text & " + + + " & lblAccount.Text)
            'MessageBox.Show("This is " & ContraID & " and " & ContraNormalBalance)

            'dtContra.Rows.Add(ContraID, lblAccountCodes.Text, lblAccount.Text, ContraNormalBalance, 0.00)

            newRow("ID") = ContraID
            newRow("Account") = lblAccountCodes.Text
            newRow("Code") = lblAccount.Text
            newRow("Normal Balance") = ContraNormalBalance
            newRow("Amount") = 0.00
            dtContra.Rows.Add(newRow)

            'MessageBox.Show(dtContra.Rows.Count)

        End If
        computeTaxes()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnRemoveContra.Click
        ' Check if any row is selected
        If dgContraList.SelectedRows.Count > 0 Then
            ' Remove the selected row from the DataTable
            For Each row As DataGridViewRow In dgContraList.SelectedRows
                'If selectedType Then
                '    travelTotal -= selectedPayment
                'Else
                '    travelTotal -= selectedPayment * setNoOfDays(dtpInclusiveDatesStart.Value, dtpInclusiveDatesEnd.Value)
                'End If
                'Debug.Print(selectedPayment)
                'txtTotal.Text = travelTotal
                dtContra.Rows.RemoveAt(row.Index)
                'txtTotal.Text = computeAll()
            Next
        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        dgContraList.DataSource = dtContra
    End Sub



    'Private Sub txtCheckNum_TextChanged(sender As Object, e As EventArgs) Handles txtCheckNum.Click, txtBank.Click
    '    frmCheque.strOrigin = "Disbursement"
    '    frmCheque.BringToFront()
    '    frmCheque.ShowDialog()
    'End Sub

    Private Sub btnShowList_Click(sender As Object, e As EventArgs) Handles btnShowList.Click
        dialogList.condition = "Employee"
        dialogList.strForm = "DisbursementPayee"
        dialogList.strType = "EmployeeOBR"
        dialogList.BringToFront()
        dialogList.ShowDialog()
    End Sub

    'Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles txtBank.Click
    '    dialogPayable.condition = "Bank"
    '    dialogPayable.strForm = "Disbursement"
    '    dialogPayable.BringToFront()
    '    dialogPayable.ShowDialog()
    'End Sub
    'Private function funGetReason() As String
    Private Sub subTransactionArrangeGrid()
        With dgvSearchFields

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White


            'false
            .Columns("ID").Visible = False
            .Columns("Charge Account ID").Visible = False
            .Columns("Funds ID").Visible = False
            .Columns("Fund").Visible = False








            .Columns("Fund Code").Visible = True









            .Columns("Normal Balance").Visible = True



            'false
            .Columns("Responsibility Center").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("Invoice Number").Visible = False






            .Columns("Invoice Number").ReadOnly = True
            .Columns("Sub-Total").Visible = True
            .Columns("Sub-Total").HeaderText = "Amount"
            .Columns("Sub-Total").ReadOnly = True
            .Columns("Remarks").Visible = True
            .Columns("Remarks").ReadOnly = False
            .Columns("FPP").Visible = True
            .Columns("FPP").ReadOnly = False










            'false

            .Columns("UniqueID").Visible = False
            .Columns("Item ID").Visible = False
            .Columns("Credit").Visible = False
            .Columns("Debit").Visible = False
            .Columns("Discounts").Visible = False
            .Columns("Discounted").Visible = False
            .Columns("Discount Rate").Visible = False
            .Columns("Quantity").Visible = False
            .Columns("Tax Name").Visible = False
            .Columns("TAX Code ID").Visible = False
            .Columns("EWT").Visible = False
            .Columns("EWT Rate").Visible = False
            .Columns("Retention").Visible = False
            .Columns("Retention Rate").Visible = False
            .Columns("Charge Account").Visible = False
            .Columns("Item Unit ID").Visible = False
            .Columns("Price").Visible = False
            .Columns("Item Unit").Visible = False
            .Columns("Tax Rate").Visible = False
            .Columns("Sub-Total Vat Ex").Visible = False
            .Columns("Vat-Total").Visible = False
            .Columns("Withheld Amount").Visible = False
            .Columns("Price Vat Exclusive").Visible = False




        End With
    End Sub

    Private Sub ALLToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ALLToolStripMenuItem.Click
        dialogPayees.strForm = "Disbursement"
        dialogPayees.BringToFront()
        dialogPayees.ShowDialog()
    End Sub

    Private Sub transactionDataGridView()
        'ClearDataGridViewRows(dialogList.dgPublicList)
        If dtMain.Rows.Count > 0 Then
            Dim parameters() As SqlParameter


            If txtObligationNumber.Text = "Standalone" Then
                strSQL = "SELECT a.ID, a.[Link ID], a.UniqueID,
    a.[Item ID],
    b.Name AS 'Particular',
    a.[Charge Account ID],
    g.Name AS 'Charge Account',
    a.Quantity,
    a.[Item Unit ID],
    d.Name AS 'Item Unit',
    a.Price,
    a.[TAX Code ID],
    e.Code AS 'Tax Name',
    e.Rate AS 'Tax Rate',
    a.[Sub-Total Vat Ex],
    a.Discounted,
    a.Credit,
    a.Debit,
    a.[Vat-Total],
    a.EWT,
    a.[Withheld Amount],
    a.[Sub-Total],
    a.[EWT Rate],
    a.[Retention],
    a.[Retention Rate],
    a.Discounts,
    a.[Discount Rate],
    a.[Amount Due],
    a.[Price Vat Exclusive],
    a.Remarks,
    a.FPP,
    f.[Invoice Number],
    g.[Name] As 'Account',
    g.[Account Code],
    a.[Normal Balance],
    f.[Funds ID],
    h.Name As 'Fund',
    h.Code As 'Fund Code',
f.[Responsibility Center], a.[Vat Exempt], a.[Vat Exempt Value]
FROM [Transaction Items] AS a
LEFT JOIN Item AS b ON a.[Item ID] = b.ID
LEFT JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
LEFT JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
LEFT JOIN [Transaction Table] AS f ON a.[Link ID] = f.[Link ID]
LEFT JOIN [Chart of Accounts] AS g ON a.[Charge Account ID] = g.ID
LEFT JOIN [Funds] AS h ON f.[Funds ID] = h.ID
WHERE a.Active = 1 AND a.[Link ID] = @ID "
            Else
                strSQL = "SELECT a.ID, a.[Link ID], a.UniqueID,
    a.[Item ID],
    b.Name AS 'Particular',
    a.[Charge Account ID],
    c.Name AS 'Charge Account',
    a.Quantity,
    a.[Item Unit ID],
    d.Name AS 'Item Unit',
    a.Price,
    a.[TAX Code ID],
    e.Code AS 'Tax Name',
    e.Rate AS 'Tax Rate',
    a.[Sub-Total Vat Ex],
    a.Discounted,
    a.Credit,
    a.Debit,
    a.[Vat-Total],
    a.EWT,
    a.[Withheld Amount],
    a.[Sub-Total],
    a.[EWT Rate],
    a.[Retention],
    a.[Retention Rate],
    a.Discounts,
    a.[Discount Rate],
    a.[Amount Due],
    a.[Price Vat Exclusive],
    a.Remarks,
    a.FPP,
    f.[Invoice Number],
    g.[Name] As 'Account',
    g.[Account Code],
    a.[Normal Balance],
    f.[Funds ID],
    h.Name As 'Fund',
    h.Code As 'Fund Code',
f.[Responsibility Center], a.[Vat Exempt], a.[Vat Exempt Value]
FROM [Transaction Items] AS a
LEFT JOIN Item AS b ON a.[Item ID] = b.ID
LEFT JOIN Budget AS c ON a.[Charge Account ID] = c.ID
LEFT JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
LEFT JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
LEFT JOIN [Transaction Table] AS f ON a.[Link ID] = f.[Link ID]
LEFT JOIN [Chart of Accounts] AS g ON a.[Charge Account ID] = g.ID
LEFT JOIN [Funds] AS h ON f.[Funds ID] = h.ID
WHERE a.Active = 1 AND a.[Link ID] = @ID "
            End If



            parameters = {
                New SqlParameter("@ID", IIf(varLink Is Nothing, 1, varLink))
            }
            dtItemList = funExecuteQueryImage(strSQL, parameters)

            dgvSearchFields.DataSource = dtItemList
            dgvSearchFields.Columns("Remarks").ReadOnly = False

            'For Each row As DataRow In dtItemList.Rows
            '    Dim normalbalance As String = row("Normal Balance").ToString()
            '    Dim accountName As String = row("Account").ToString()
            '    Dim subtotal As Decimal = Convert.ToDecimal(row("Amount Due"))
            '    Dim fund As String = row("Fund").ToString()
            '    Dim funid As String = row("Funds ID").ToString()
            '    Dim account As String = row("Account Code").ToString()
            '    Dim item As String = row("Item").ToString()
            '    If normalbalance = "Debit" Then
            '        dtGeneralLedgerDV.Rows.Add(ledgerlink, funid, fund, item, accountName, account, subtotal, 0)
            '    Else normalbalance = "Credit"
            '        dtGeneralLedgerDV.Rows.Add(ledgerlink, funid, fund, item, accountName, account, 0, subtotal)
            '    End If

            'Next


        Else

            Dim parameters() As SqlParameter
            strSQL = "SELECT a.ID, a.[Link ID], a.UniqueID,
    a.[Item ID],
    b.Name AS 'Particular',
    a.[Charge Account ID],
    c.Name AS 'Charge Account',
    a.Quantity,
    a.[Item Unit ID],
    d.Name AS 'Item Unit',
    a.Price,
    a.[TAX Code ID],
    e.Code AS 'Tax Name',
    e.Rate AS 'Tax Rate',
    a.[Sub-Total Vat Ex],
    a.Discounted,
    a.Credit,
    a.Debit,
    a.[Vat-Total],
    a.EWT,
    a.[Withheld Amount],
    a.[Sub-Total],
    a.[EWT Rate],
    a.[Retention],
    a.[Retention Rate],
    a.Discounts,
    a.[Discount Rate],
    a.[Amount Due],
    a.[Price Vat Exclusive],
    a.Remarks,
    a.FPP,
    f.[Invoice Number],
    g.[Name] As 'Account',
    g.[Account Code],
    a.[Normal Balance],
    f.[Funds ID],
    h.Name As 'Fund',
    h.Code As 'Fund Code',
f.[Responsibility Center], a.[Vat Exempt], a.[Vat Exempt Value]
FROM [Transaction Items] AS a
LEFT JOIN Item AS b ON a.[Item ID] = b.ID
LEFT JOIN Budget AS c ON a.[Charge Account ID] = c.ID
LEFT JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
LEFT JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
LEFT JOIN [Transaction Table] AS f ON a.[Link ID] = f.[Link ID]
LEFT JOIN [Chart of Accounts] AS g ON a.[Charge Account ID] = g.ID
LEFT JOIN [Funds] AS h ON f.[Funds ID] = h.ID
WHERE a.Active = 1 AND a.[Link ID] = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtItemList = funExecuteQueryImage(strSQL, parameters)



            dgvSearchFields.DataSource = dtItemList
            dgvSearchFields.Columns("Remarks").ReadOnly = False
        End If

        If dtItemList.Rows.Count > 0 Then
            fundCodes = dtItemList.Rows(0)("Fund Code").ToString()

            If dgvSearchFields.SelectedRows.Count > 0 Then
                fundCodes = dgvSearchFields.SelectedRows(0).Cells("Fund Code").Value.ToString()
            End If
        End If

    End Sub
    Private Sub generalLedgerItemDataGridView()

        If dtMain.Rows.Count > 0 Then
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerItemsDV = funExecuteQueryImage(strSQL, parameters)

        Else
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerItemsDV = funExecuteQueryImage(strSQL, parameters)

        End If

    End Sub
    Private Sub contraLedgerDataGridView()

        If dtMain.Rows.Count > 0 Then
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtContraAccountDV = funExecuteQueryImage(strSQL, parameters)

        Else
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtContraAccountDV = funExecuteQueryImage(strSQL, parameters)

        End If

    End Sub
    Private Sub generalLedgerDataGridView()

        If dtMain.Rows.Count > 0 Then
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerDV = funExecuteQueryImage(strSQL, parameters)
            dialogList.dgPublicList.DataSource = dtGeneralLedgerDV
        Else
            Dim parameters() As SqlParameter
            strSQL = "Select [Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], Debit, Credit, [Document Type Name] From [General Ledger] Where ID = @ID "
            parameters = {
                New SqlParameter("@ID", 1)
            }
            dtGeneralLedgerDV = funExecuteQueryImage(strSQL, parameters)
            dialogList.dgPublicList.DataSource = dtGeneralLedgerDV
        End If

    End Sub
    Public Sub LoadCommunityTaxCertificateVendor(vendorID As Integer)
        strSQL = "Select a.Name, a.StreetAddress, b.Name as 'Barangay', c.Name As 'Municipality', d.Name As 'Region', a.ZIPCode, a.TIN " &
             "From Vendor As a " &
             "Left Join Barangay as b on a.BarangayID = b.ID " &
             "Left Join Municipality as c on a.MunicipalityID = c.Code " &
             "Left Join Region as d on a.RegionID = d.Code " &
             "Where a.Active = 1 And a.ID = @ID "

        Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", vendorID)
        }
        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then
            txtVendor.Text = dt(0)("Name").ToString()
            txtPayeeNumber.Text = dt(0)("TIN").ToString()
            Dim fullAddress As String = dt(0)("StreetAddress").ToString() & ", " &
                        dt(0)("Barangay").ToString() & ", " &
                        dt(0)("Municipality").ToString() & ", " &
                        dt(0)("Region").ToString() & " " &
dt(0)("ZIPCode").ToString()
            EmployeeIDPayee = ""
            customerIDd = ""
            txtAddress.Text = fullAddress


            If isSelectedFromPayeeDV = "True" Then
                txtVendor.ReadOnly = True
                txtAddress.ReadOnly = True
            End If


        End If
    End Sub
    Public Sub LoadCommunityTaxCertificateBank(bankID As Integer)
        strSQL = "Select [Branch Code], Branch From Bank Where Active = 1 And ID = @ID "

        Dim parameters() As SqlParameter = {
        New SqlParameter("@ID", bankID)
        }
        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then


            Dim name As String = dt(0)("Branch Code").ToString()
            Dim branch As String = dt(0)("Branch").ToString()
            txtBank.Text = $"{name}, - {branch}"
        End If
    End Sub
    Public Sub LoadCommunityTaxCertificateEmployee(customerID As Integer)
        strSQL = "SELECT a.[First Name], a.[Middle Name], a.[Last Name], a.TIN, a.Birthday " &
                 "FROM Employee AS a " &
                 "WHERE a.ID = @ID "
        Dim parameters() As SqlParameter = {
    New SqlParameter("@ID", customerID)
    }

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)
        Dim row As DataRow = dt.Rows(0)
        Dim fullName As String = row("First Name") & ", " & row("Middle Name") & ", " & row("Last Name")
        Dim tin As String = row("TIN").ToString()
        Dim birthdate As DateTime = DateTime.Parse(row("Birthday").ToString())
        Dim formattedBirthdate As String = birthdate.ToString("yyyy-MM-dd")
        txtEmployee.Text = $"{fullName} - {tin}  -  {formattedBirthdate}"


        If isSelectedFromPayeeDV = "True" Then
            txtVendor.ReadOnly = True
            txtAddress.ReadOnly = True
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
    Public Sub ClearDataTableRows(dt As DataTable)
        ' Clear rows of the DataTable without affecting columns
        If dt IsNot Nothing Then
            dt.Rows.Clear()
        End If
    End Sub
    Public Sub ClearDataGridViewRows(dgv As DataGridView)


        If isStandalone Then
            Exit Sub
        End If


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
            'MessageBox.Show("Clear! " & dgv.Name.ToString)
            dgv.Rows.Clear()
        End If
    End Sub
    Private Sub clearFields()
        txtVendor.Text = ""
        txtNumber.Text = ""
        txtTotalTaxableAmount.Text = ""
        txtTotalAmount.Text = ""
        txtBank.Text = ""
        txtCheckNum.Text = ""
        txtReceivedPaymentBy.Text = ""
        txtAddress.Text = ""
        txtPayeeNumber.Text = ""
        txtOfficeUnitProject.Text = ""
        txtTotal.Text = ""
        txtEmployee.Text = ""
        txtNumber.Text = ""
        txtWords.Text = ""
        txtParticulars.Text = ""
    End Sub
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            txtSearch.Text = ""
            lngDataGridIndex = 0
            lblStatus.Visible = False
            clearFields()
            ClearDataGridViewRows(dgvSearchFields)
            ClearDataGridViewRows(dgTaxList)
            ClearDataGridViewRows(dgContraList)
            ClearDataGridViewRows(dialogList.dgPublicList)
            ClearDataTableRows(dtContraAccountDV)
            ClearDataTableRows(dtGeneralLedgerItemsDV)
            ClearDataGridViewRows(dialogAttachment.dgPublicAttachment)
            clearFields()
            btnPrint.Visible = False
            MOP = ""
            RBCash.Checked = False
            RBCheck.Checked = False
            RBOthers.Checked = False


            ToolStripSplitButton1.Visible = True
            ToolStripSplitButton2.Visible = True

            txtOBRLinkID.Text = ""
            txtObligationNumber.Text = ""
            txtResp.Text = ""

            subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "14", txtNumber)
            LoadCommunityTaxCertificateEmployee(userEmployeeID)
            getContra()
            subButtonEnable(False, False, False, True, True)
            boolAdd = True
            boolEditedTaxes = False
            'panelVoucher.Enabled = True
            Panel20.Enabled = True
            Panel23.Enabled = True
            Panel37.Enabled = True
            Panel16.Enabled = True
            Panel15.Enabled = True
            Panel12.Enabled = True
            Panel7.Enabled = True
            Panel5.Enabled = True
            tpTax.Enabled = True
            tpContra.Enabled = True

            gbList.Enabled = False
            btnPayable.Visible = True
            'btnChooseEmployee.Visible = True
            'btnVendor.Visible = True


            isSelectedFromPayeeDV = "false"
            txtVendor.ReadOnly = True
            txtAddress.ReadOnly = True


            'dtContra.Columns.Add("ID", GetType(Integer))
            'dtContra.Columns.Add("Code", GetType(String))
            'dtContra.Columns.Add("AccountName", GetType(String))
            'dtContra.Columns.Add("Normal Balance", GetType(String))
            'dtContra.Columns.Add("Amount", GetType(Double))



            'Dim transaction As SqlTransaction = Nothing
            'connectionSQL.Open()
            'transaction = connectionSQL.BeginTransaction()
            'Dim fundCode As String = ""
            'Dim currentYYMM As String = DateTime.Now.ToString("yyyyMM")
            'Dim currentNumber As String = funGetCurrentNumber(transaction)


            'Dim newInvoiceNumber As String = String.Format("{0}-{1}-{2}", fundCode, currentYYMM, currentNumber)

            'connectionSQL.Close()
            'txtNumber.Text = newInvoiceNumber
            txtNumber.Text = "-"
            btnShowList.Visible = False


        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub








    Public Sub btnaddPublic()
        txtSearch.Text = ""
        lngDataGridIndex = 0
        clearFields()
        ClearDataGridViewRows(dgvSearchFields)
        ClearDataGridViewRows(dgTaxList)
        ClearDataGridViewRows(dgContraList)
        ClearDataGridViewRows(dialogList.dgPublicList)
        ClearDataTableRows(dtContraAccountDV)
        ClearDataTableRows(dtGeneralLedgerItemsDV)
        ClearDataGridViewRows(dialogAttachment.dgPublicAttachment)
        clearFields()
        subComboBoxLoadforDocument("Prefix", "Current Number", "Suffix", "14", txtNumber)
        LoadCommunityTaxCertificateEmployee(userEmployeeID)
        subButtonEnable(False, False, False, True, True)

        'panelVoucher.Enabled = True
        Panel20.Enabled = True
        Panel23.Enabled = True
        Panel37.Enabled = True
        Panel16.Enabled = True
        Panel15.Enabled = True
        Panel12.Enabled = True
        Panel7.Enabled = True
        Panel5.Enabled = True
        tpTax.Enabled = True
        tpContra.Enabled = True

        gbList.Enabled = False
        btnPayable.Visible = True
        btnChooseEmployee.Visible = True
        btnVendor.Visible = True
    End Sub
    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            Try
                txtSearch.Text = ""
                If dgList.CurrentCell Is Nothing Then
                    MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                lngDataGridIndex = dgList.CurrentCell.RowIndex
                boolAdd = False
                subButtonEnable(False, False, False, True, True)
                'getContra()
                tempLinkID = varLink
                'panelVoucher.Enabled = True
                Panel20.Enabled = True
                Panel23.Enabled = True
                Panel37.Enabled = True
                Panel16.Enabled = True
                Panel15.Enabled = True
                Panel12.Enabled = True
                Panel7.Enabled = True
                Panel5.Enabled = True
                tpTax.Enabled = True
                tpContra.Enabled = True
                btnShowList.Visible = False
                gbList.Enabled = False
                txtNumber.ReadOnly = False
                dgContraList.ReadOnly = False
                dgContraList.Columns("Normal Balance").ReadOnly = True
                dgContraList.Columns("Account").ReadOnly = True
                dgContraList.Columns("Code").ReadOnly = True
                dgContraList.Columns("ID").Visible = False

                If varStatus = "Requested" Then

                    If txtObligationNumber.Text = "Standalone" Then

                        ToolStripSplitButton1.Visible = True
                    Else

                        ToolStripSplitButton2.Visible = True

                    End If

                Else
                    ToolStripSplitButton2.Visible = False
                End If


                btnPayable.Visible = True
            Catch ex As Exception
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub RadioButtons_CheckedChanged(sender As Object, e As EventArgs) Handles RBCash.CheckedChanged, RBCheck.CheckedChanged, RBOthers.CheckedChanged
        ' Determine which radio button is checked
        If RBCash.Checked Then
            MOP = "Cash"
            txtBank.Text = ""
            txtCheckNum.Text = ""
            BankID = 0
        ElseIf RBCheck.Checked Then
            MOP = "Check"
        ElseIf RBOthers.Checked Then
            MOP = "Others"
            BankID = 0
            txtBank.Text = ""
            txtCheckNum.Text = ""
        End If

        ' Optional: Call a method to use the MOP variable

    End Sub
    Public Sub LoadCustomer(customerID As Integer)
        strSQL = "SELECT a.ID, a.Code, a.[Name], a.[First Name], a.[Middle Name], a.[Last Name], TIN, " &
                       "a.[Street Address], g.Name AS 'Barangay', h.Name AS 'Municipality', i.Name AS 'Region', a.[ZIP Code], a.[ICR Number] " &
                               "FROM Customer AS a " &
                               "LEFT JOIN Barangay AS g ON a.[Barangay ID] = g.ID " &
                               "LEFT JOIN Municipality AS h ON a.[Municipality ID] = h.Code " &
                               "LEFT JOIN Region AS i ON a.[Region ID] = i.Code " &
                               "WHERE a.ID = @ID AND (LOWER(a.Type) LIKE LOWER(@Type)) "

        Dim parameters() As SqlParameter = {
            New SqlParameter("@ID", customerID),
                New SqlParameter("@Type", "Individual")
        }

        Dim dt As DataTable = funExecuteQueryImage(strSQL, parameters)

        If dt.Rows.Count > 0 Then
            Dim row As DataRow = dt.Rows(0)
            With Me
                vendorIDDV = ""
                EmployeeIDPayee = ""

                Dim firstName As String = If(IsDBNull(row("First Name")), "", row("First Name").ToString().Trim())
                Dim middleName As String = If(IsDBNull(row("Middle Name")), "", row("Middle Name").ToString().Trim())
                Dim lastName As String = If(IsDBNull(row("Last Name")), "", row("Last Name").ToString().Trim())
                Dim tin As String = row("TIN").ToString()

                Dim fullName As String = String.Join(" ", {firstName, middleName, lastName}.Where(Function(s) Not String.IsNullOrEmpty(s)))

                If String.IsNullOrEmpty(fullName) Then
                    fullName = If(IsDBNull(row("Name")), "", row("Name").ToString().Trim())
                End If


                Dim streetAddress As String = If(IsDBNull(row("Street Address")), "", row("Street Address").ToString().Trim())
                Dim barangay As String = If(IsDBNull(row("Barangay")), "", row("Barangay").ToString().Trim())
                Dim municipality As String = If(IsDBNull(row("Municipality")), "", row("Municipality").ToString().Trim())
                Dim region As String = If(IsDBNull(row("Region")), "", row("Region").ToString().Trim())

                If Not String.IsNullOrEmpty(streetAddress) Then
                    .txtAddress.Text = streetAddress
                Else
                    .txtAddress.Text = String.Join(", ", {barangay, municipality, region}.Where(Function(s) Not String.IsNullOrEmpty(s)))
                End If

                If isSelectedFromPayeeDV = "True" Then
                    txtVendor.ReadOnly = True
                    txtAddress.ReadOnly = True
                End If

                .txtPayeeNumber.Text = tin
                .txtVendor.Text = fullName
                customerIDd = customerID

                '.txtVendor.Text = row("First Name").ToString() + " " + row("Middle Name").ToString() + " " + row("Last Name").ToString()
                '.txtAddress.Text = row("Street Address").ToString() & ", " & row("Barangay").ToString() & ", " &
                '   row("Municipality").ToString() & ", " & row("Region").ToString()
            End With
        End If
    End Sub



    Private Function funGetCurrentNumber(transaction As SqlTransaction) As String
        If transaction Is Nothing OrElse transaction.Connection Is Nothing Then
            Throw New Exception("Transaction or connection is invalid.")
        End If
        Dim currentNumber As Integer = 1
        Dim query As String = "SELECT [Current Number] FROM [Document Type] WHERE [ID] = 14"

        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            cmd.Transaction = transaction
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    currentNumber = reader.GetInt32(0) + 1
                End If
            End Using
        End Using


        Return currentNumber.ToString("D4")
    End Function



    '==================================================================================================================================================================

    Private Sub btnCancelPost_Click(sender As Object, e As EventArgs) Handles btnCancelPost.Click
        Dim reasonForRejection As String = String.Empty
        Dim transactionLog As New StringBuilder()
        Try
            If dgList.CurrentCell Is Nothing Then
                MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim currentStatus As String = dgList.CurrentRow.Cells("Status").Value.ToString()
            Dim postedInvoiceNumber As String = dgList.CurrentRow.Cells("Obligation Request Number").Value.ToString()
            Dim newStatus As String = ""
            Dim newStatusOBR As String = "Posted"

            If currentStatus = "Posted, Cheque Posted" Then

                newStatus = "Cancelled, Cheque Cancelled"

            ElseIf currentStatus = "Posted, Cheque Pending" Then

                newStatus = "Cancelled, Cheque Cancelled"

            ElseIf currentStatus = "Posted" Then

                newStatus = "Cancelled"

            End If


            If MessageBox.Show("Are you sure you want to cancel this posted DV?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                reasonForRejection = InputBox("Please provide a reason for cancellation:", "Cancellation Reason")
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()


                Try
                    Dim apArUpdateCommand As String = "UPDATE [Transaction Table] SET " &
                                  "[Status] = @Status, " &
                                  "[Approval Progress] = @ApprovalProgress " &
                                  "WHERE [ID] = @ID"

                    Dim apArUpdateParameters As SqlParameter() = {
    New SqlParameter("@Status", newStatus),
    New SqlParameter("@ApprovalProgress", -1),
    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
}
                    transactionLog.AppendLine("UPDATE " & "Transaction Table")
                    For Each param As SqlParameter In apArUpdateParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                        Throw New Exception("Failed to update [Transaction Table] table.")
                    End If
                    Dim approvalAuditCommand As String = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Rejection Date],[Remarks],[Created By],[Created Date], [Approval Version]) " &
                                   "VALUES (@LinkID, @InvoiceLink, GETDATE(), @Remarks, @CreatedBy, GETDATE(), @ApprovalVersion)"

                    Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
              New SqlParameter("@InvoiceLink", varLinkID),
                New SqlParameter("@Remarks", reasonForRejection),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion)
            }
                    transactionLog.AppendLine("INSERT INTO " & "Approval Audit")
                    For Each param As SqlParameter In approvalAuditParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                        Throw New Exception("Failed to update [Approval Audit] table.")
                    End If





                    '==



















































                    '                    Dim chargeAccountSums As New Dictionary(Of String, Decimal)
                    '                    Dim chargeAccountNameMap As New Dictionary(Of String, String)
                    '                    For Each ledgerRow As DataRow In dtItemList.Rows
                    '                        Dim chargeAccountName As String = ledgerRow("Charge Account").ToString()
                    '                        Dim Debit As Decimal = Decimal.Parse(ledgerRow("Debit").ToString())
                    '                        Dim Credit As Decimal = Decimal.Parse(ledgerRow("Credit").ToString())
                    '                        Dim chargeAccountIDs As String
                    '                        Dim subTotal As Decimal

                    '                        chargeAccountIDs = ledgerRow("Charge Account ID").ToString()

                    '                        If Debit > 0 Then
                    '                            subTotal = Debit
                    '                        ElseIf Credit > 0 Then
                    '                            subTotal = Credit * -1
                    '                        End If

                    '                        If chargeAccountSums.ContainsKey(chargeAccountIDs) Then
                    '                            chargeAccountSums(chargeAccountIDs) += subTotal
                    '                        Else
                    '                            chargeAccountSums.Add(chargeAccountIDs, subTotal)
                    '                            chargeAccountNameMap.Add(chargeAccountIDs, chargeAccountName)
                    '                        End If
                    '                    Next
                    '                    For Each budgetReleaseID As String In chargeAccountSums.Keys

                    '                    Next
                    '                    For Each chargeAccountID As String In chargeAccountSums.Keys
                    '                        If getTotalBudgetAllotmentBalance(transaction, chargeAccountID) < chargeAccountSums(chargeAccountID) Then
                    '                            Throw New Exception("Failed to update the Budget table for : " & chargeAccountNameMap(chargeAccountID) & ". Insufficient Allotment Balance.")
                    '                        End If


                    '                        Dim currentEncumbrance As Decimal = getTotalBudgetEncumbrance(transaction, chargeAccountID)
                    '                        Dim updatedEncumbrance As Decimal = currentEncumbrance + chargeAccountSums(chargeAccountID)
                    '                        Dim budgetUpdateCommandEncumbrance As String = "UPDATE [Budget] SET [Encumbrance] = @Encumbrance WHERE [ID] = @ID"

                    '                        Dim transactionBudgetParametersEncumbrance As SqlParameter() = {
                    '    New SqlParameter("@ID", chargeAccountID),
                    '    New SqlParameter("@Encumbrance", updatedEncumbrance)
                    '}
                    '                        transactionLog.AppendLine("Update the encumbrance " & "Budget")
                    '                        For Each param As SqlParameter In transactionBudgetParametersEncumbrance
                    '                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    '                        Next
                    '                        If Not funExecuteNoneQueryTransaction(budgetUpdateCommandEncumbrance, transactionBudgetParametersEncumbrance, transaction) Then
                    '                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                    '                        End If

                    '                        Dim updatedReleased As Decimal = getTotalBudgetAllotmentBalance(transaction, chargeAccountID) + chargeAccountSums(chargeAccountID)
                    '                        Dim updateCommandReleased As String = "UPDATE [Budget] SET [Allotment Balance] = @AllotmentBalance WHERE [ID] = @ID"

                    '                        Dim transactionupdateParametersReleased As SqlParameter() = {
                    '    New SqlParameter("@ID", chargeAccountID),
                    '    New SqlParameter("@AllotmentBalance", updatedReleased)
                    '}
                    '                        transactionLog.AppendLine("Update the Allotment Balance  " & "Budget")
                    '                        For Each param As SqlParameter In transactionupdateParametersReleased
                    '                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    '                        Next

                    '                        If Not funExecuteNoneQueryTransaction(updateCommandReleased, transactionupdateParametersReleased, transaction) Then
                    '                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                    '                        End If

                    '                        Dim updatedCharges As Decimal = getTotalBudgetCharges(transaction, chargeAccountID) - chargeAccountSums(chargeAccountID)
                    '                        Dim updateCommandCharges As String = "Update Budget SET Charges = @Charges WHERE ID = @ID"
                    '                        Dim transactionupdateParametersCharges As SqlParameter() = {
                    '                        New SqlParameter("@ID", chargeAccountID),
                    '                        New SqlParameter("@Charges", updatedCharges)
                    '                        }
                    '                        transactionLog.AppendLine("Update the Charges Balance  " & "Budget")
                    '                        For Each param As SqlParameter In transactionupdateParametersCharges
                    '                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    '                        Next
                    '                        If Not funExecuteNoneQueryTransaction(updateCommandCharges, transactionupdateParametersCharges, transaction) Then
                    '                            Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                    '                        End If
                    '                    Next










                    If newStatus = "Cancelled, Cheque Cancelled" Then
                        Dim apArUpdateCommandDVs As String = "UPDATE [Check] SET " &
                                 "[Status] = 'Cancelled', [Amount] = 0 " &
                                 "WHERE [Disbursement ID] = @linkID"

                        Dim apArUpdateParametersDVs As SqlParameter() = {
            New SqlParameter("@linkID", varLink)
        }
                        transactionLog.AppendLine("UPDATE " & "Transaction Table")
                        For Each param As SqlParameter In apArUpdateParametersDVs
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(apArUpdateCommandDVs, apArUpdateParametersDVs, transaction) Then
                        End If
                    Else

                    End If
















































                    If txtObligationNumber.Text = "Standalone" Then
                    Else
                        Dim apArUpdateCommandDV As String = "UPDATE [Transaction Table] SET " &
                                  "[Status] = @Status " &
                                  "WHERE [Invoice Number] = @OBRInvoice AND [AP AR] = 'Obligation Request' AND [Status] LIKE '%Posted%'"

                        Dim apArUpdateParametersDV As SqlParameter() = {
            New SqlParameter("@Status", newStatusOBR),
            New SqlParameter("@OBRInvoice", postedInvoiceNumber)
        }
                        transactionLog.AppendLine("UPDATE " & "Transaction Table")
                        For Each param As SqlParameter In apArUpdateParametersDV
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(apArUpdateCommandDV, apArUpdateParametersDV, transaction) Then
                            Throw New Exception("Failed to update [Transaction Table] table.")
                        End If
                    End If




                    '==










                    '





                    transaction.Commit()
                    MessageBox.Show("record cancelled successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    funAuditTrailPlus("Obligation Request", "sorted in script", transactionLog.ToString(), "")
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



    '==================================================================================================================================================================

    Public loadCommunityTaxID As String

    Public Sub LoadCommunityTaxCertificateData(customerID As String)

        loadCommunityTaxID = customerID


        btnChooseEmployee.Visible = False
        btnVendor.Visible = False
        ' Check if the customerID (Link ID) already exists in dtItemList
        ClearDataGridViewRows(dgvSearchFields)
        ClearDataGridViewRows(dialogList.dgPublicList)
        ClearDataTableRows(dtContraAccountDV)
        ClearDataTableRows(dtGeneralLedgerItemsDV)
        Dim existingRows As Boolean = True
        ledgerlink = customerID
        If existingRows = True And Not isStandalone Then ' Only proceed if no existing rows match the customerID
            Dim dt As DataTable


            If txtObligationNumber.Text = "Standalone" Then
                strSQL = "SELECT a.ID, a.[Link ID],
                    a.UniqueID,
                    a.[Item ID],
                    b.Name AS 'Particular',
                    a.[Charge Account ID],               
                    g.Name AS 'Charge Account',       
                    a.Quantity,
                    a.[Item Unit ID],
                    d.Name AS 'Item Unit',
                    a.Price,
                    a.[TAX Code ID],
                    e.Code AS 'Tax Name',
                    e.Rate AS 'Tax Rate',
                    a.[Sub-Total Vat Ex],
                    a.Discounted,
                    a.Credit,
                    a.Debit,
                    a.[Vat-Total],
                    a.EWT,
                    a.[Withheld Amount],
                    a.[Sub-Total],
                    a.[EWT Rate],
    a.[Retention],
    a.[Retention Rate],
                    a.Discounts,
                    a.[Discount Rate],
                    a.[Amount Due],
                    a.[Price Vat Exclusive],
                    a.Remarks,
                    a.FPP,
                    f.[Invoice Number],
                    g.[Name] As 'Account',
                    g.[Account Code],
                    a.[Normal Balance], 
                    f.[Funds ID],
                    h.Name As 'Fund',
                    h.Code As 'Fund Code',
                    f.[Responsibility Center],
                    a.Vatable,
                    a.[Vat Exempt], a.[Vat Exempt Value]
                FROM [Transaction Items] AS a
                LEFT JOIN Item AS b ON a.[Item ID] = b.ID
                LEFT JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
                LEFT JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
                LEFT JOIN [Transaction Table] AS f ON a.[Link ID] = f.[Link ID]
                LEFT JOIN [Chart of Accounts] AS g ON a.[Charge Account ID] = g.ID
                LEFT JOIN [Funds] AS h ON f.[Funds ID] = h.ID
                WHERE a.Active = 1 AND a.[Link ID] = @ID"

                Dim parameters() As SqlParameter = {
                New SqlParameter("@ID", customerID),
                New SqlParameter("@Type", "Obligation Request")
            }

                dt = funExecuteQueryImage(strSQL, parameters)
                Dim chargeAccount As String = ""
                If dt.Rows.Count > 0 Then
                    For Each row As DataRow In dt.Rows
                        Dim ID As String = row("ID").ToString()
                        Dim linkID As String = row("Link ID").ToString()
                        Dim itemID As String = row("Item ID").ToString()
                        Dim item As String = row("Particular").ToString()
                        Dim chargeAccountID As String = row("Charge Account ID").ToString()


                        If boolAdd Then
                            If boolChart Then
                            Else
                                If String.IsNullOrWhiteSpace(txtParticulars.Text) Then
                                    txtParticulars.Text = item
                                Else
                                    txtParticulars.Text &= ", " & item
                                End If
                            End If
                            chargeAccount = row("Charge Account").ToString()
                        Else
                            txtParticulars.Text = ""
                            txtParticulars.Text = remarksparticular
                        End If



                        'Dim chargeAccount As String = row("Charge Account").ToString()

                        Dim qty As String = row("Quantity").ToString()
                        Dim unitID As String = row("Item Unit ID").ToString()
                        Dim unit As String = row("Item Unit").ToString()
                        Dim unitPrice As String = row("Price").ToString()
                        Dim txtTaxCodeID As String = row("TAX Code ID").ToString()
                        Dim taxName As String = row("Tax Name").ToString()
                        Dim taxRate As String = row("Tax Rate").ToString()
                        Dim subtotaltaxexcluded As String = row("Sub-Total Vat Ex").ToString()
                        Dim subtotaltaxincluded As Decimal = Convert.ToDecimal(row("Discounted"))
                        Dim credit As Decimal = Convert.ToDecimal(row("Credit"))
                        Dim debit As Decimal = Convert.ToDecimal(row("Debit"))
                        Dim vat As Decimal = Convert.ToDecimal(row("Vat-Total"))
                        Dim ewt As Decimal = Convert.ToDecimal(row("EWT"))
                        Dim withheld As Decimal = Convert.ToDecimal(row("Withheld Amount"))
                        Dim txtSubtotal As Decimal = Convert.ToDecimal(row("Sub-Total"))
                        Dim ewtrate As Decimal = Convert.ToDecimal(row("EWT Rate"))
                        Dim retention As Decimal = If(IsDBNull(row("Retention")), 0D, Convert.ToDecimal(row("Retention")))
                        Dim retentionRate As Decimal = If(IsDBNull(row("Retention Rate")), 0D, Convert.ToDecimal(row("Retention Rate")))
                        Dim discount As Decimal = Convert.ToDecimal(row("Discounts"))
                        Dim discounts As Decimal = Convert.ToDecimal(row("Discount Rate"))
                        Dim subtotal As Decimal = Convert.ToDecimal(row("Amount Due"))
                        Dim txtPriceEx As Decimal = Convert.ToDecimal(row("Price Vat Exclusive"))
                        Dim remarks As String = row("Remarks").ToString()
                        Dim fpp As String = row("FPP").ToString()
                        Dim invoice As String = row("Invoice Number").ToString()
                        Dim account As String = row("Account Code").ToString()
                        Dim accountName As String = row("Account").ToString()
                        Dim fund As String = row("Fund").ToString()
                        Dim fundCode As String = row("Fund Code").ToString()
                        Dim funid As String = row("Funds ID").ToString()
                        Dim normalbalance As String = row("Normal Balance").ToString()
                        Dim uniqueID As String = funGenerateUniqueID()
                        Dim vatable As Boolean = False
                        If row("Vatable") IsNot DBNull.Value AndAlso row("Vatable") IsNot Nothing Then
                            vatable = Convert.ToBoolean(row("Vatable"))
                        End If
                        Dim vatExempt As Boolean = False
                        If row("Vat Exempt") IsNot DBNull.Value AndAlso row("Vat Exempt") IsNot Nothing Then
                            vatExempt = Convert.ToBoolean(row("Vat Exempt"))
                        End If
                        Dim vatExemptValue As Decimal = If(IsDBNull(row("Vat Exempt Value")), 0D, Convert.ToDecimal(row("Vat Exempt Value")))
                        ledgerfund = fund
                        ledgerfundid = funid
                        txtOBRLinkID.Text = linkID
                        dtItemList.Rows.Add(ID, linkID, uniqueID, itemID, item, chargeAccountID, chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID, taxName, taxRate, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal, ewtrate, retention, retentionRate, discount, discounts, subtotal, txtPriceEx, remarks, fpp, invoice, accountName, account, fundCode, vatable, vatExempt, vatExemptValue)
                        If normalbalance = "Debit" Then
                            dtGeneralLedgerDV.Rows.Add(ledgerlink, funid, fund, item, accountName, account, txtSubtotal, 0, "Disbursement Voucher")
                            dtGeneralLedgerItemsDV.Rows.Add(ledgerlink, funid, fund, item, accountName, account, subtotal, 0, "Disbursement Voucher")
                        Else normalbalance = "Credit"
                            dtGeneralLedgerDV.Rows.Add(ledgerlink, funid, fund, item, accountName, account, 0, txtSubtotal, "Disbursement Voucher")
                            dtGeneralLedgerItemsDV.Rows.Add(ledgerlink, funid, fund, item, accountName, account, 0, subtotal, "Disbursement Voucher")
                        End If

                    Next
                End If
            Else
                If boolAdd Then
                    strSQL = "SELECT a.ID, a.[Link ID],
                    a.UniqueID,
                    a.[Item ID],
                    b.Name AS 'Particular',
                    a.[Charge Account ID],               
                    c.Name AS 'Charge Account',       
                    a.Quantity,
                    a.[Item Unit ID],
                    d.Name AS 'Item Unit',
                    a.Price,
                    a.[TAX Code ID],
                    e.Code AS 'Tax Name',
                    e.Rate AS 'Tax Rate',
                    a.[Sub-Total Vat Ex],
                    a.Discounted,
                    a.Credit,
                    a.Debit,
                    a.[Vat-Total],
                    a.EWT,
                    a.[Withheld Amount],
                    a.[Sub-Total],
                    a.[EWT Rate],
    a.[Retention],
    a.[Retention Rate],
                    a.Discounts,
                    a.[Discount Rate],
                    a.[Amount Due],
                    a.[Price Vat Exclusive],
                    a.Remarks,
                    a.FPP,
                    f.[Invoice Number],
                    g.[Name] As 'Account',
                    g.[Account Code],
                    a.[Normal Balance], 
                    f.[Funds ID],
                    h.Name As 'Fund',
                    h.Code As 'Fund Code',
                    f.[Responsibility Center],
                    a.Vatable,
                    a.[Vat Exempt], a.[Vat Exempt Value]
                FROM [Transaction Items] AS a
                LEFT JOIN Item AS b ON a.[Item ID] = b.ID
                LEFT JOIN Budget AS c ON a.[Charge Account ID] = c.ID
                LEFT JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
                LEFT JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
                LEFT JOIN [Transaction Table] AS f ON a.[Link ID] = f.[Link ID]
                LEFT JOIN [Chart of Accounts] AS g ON c.[Chart of Accounts ID] = g.ID
                LEFT JOIN [Funds] AS h ON f.[Funds ID] = h.ID
                WHERE a.Active = 1 AND a.[Link ID] = @ID"
                Else
                    strSQL = "SELECT a.ID, a.[Link ID],
                    a.UniqueID,
                    a.[Item ID],
                    b.Name AS 'Particular',
                    a.[Charge Account ID],               
                    g.Name AS 'Charge Account',       
                    a.Quantity,
                    a.[Item Unit ID],
                    d.Name AS 'Item Unit',
                    a.Price,
                    a.[TAX Code ID],
                    e.Code AS 'Tax Name',
                    e.Rate AS 'Tax Rate',
                    a.[Sub-Total Vat Ex],
                    a.Discounted,
                    a.Credit,
                    a.Debit,
                    a.[Vat-Total],
                    a.EWT,
                    a.[Withheld Amount],
                    a.[Sub-Total],
                    a.[EWT Rate],
    a.[Retention],
    a.[Retention Rate],
                    a.Discounts,
                    a.[Discount Rate],
                    a.[Amount Due],
                    a.[Price Vat Exclusive],
                    a.Remarks,
                    a.FPP,
                    f.[Invoice Number],
                    g.[Name] As 'Account',
                    g.[Account Code],
                    a.[Normal Balance], 
                    f.[Funds ID],
                    h.Name As 'Fund',
                    h.Code As 'Fund Code',
                    f.[Responsibility Center],
                    a.Vatable,
                    a.[Vat Exempt], a.[Vat Exempt Value]
                FROM [Transaction Items] AS a
                LEFT JOIN Item AS b ON a.[Item ID] = b.ID
                LEFT JOIN Budget AS c ON a.[Charge Account ID] = c.ID
                LEFT JOIN [Item Unit] AS d ON a.[Item Unit ID] = d.ID
                LEFT JOIN [Tax Code] AS e ON a.[TAX Code ID] = e.ID
                LEFT JOIN [Transaction Table] AS f ON a.[Link ID] = f.[Link ID]
                LEFT JOIN [Chart of Accounts] AS g ON a.[Charge Account ID] = g.ID
                LEFT JOIN [Funds] AS h ON f.[Funds ID] = h.ID
                WHERE a.Active = 1 AND a.[Link ID] = @ID"
                End If

                Dim parameters() As SqlParameter = {
                New SqlParameter("@ID", customerID),
                New SqlParameter("@Type", "Obligation Request")
            }

                dt = funExecuteQueryImage(strSQL, parameters)
                Dim chargeAccount As String = ""
                If dt.Rows.Count > 0 Then
                    For Each row As DataRow In dt.Rows
                        Dim ID As String = row("ID").ToString()
                        Dim linkID As String = row("Link ID").ToString()
                        Dim itemID As String = row("Item ID").ToString()
                        Dim item As String = row("Particular").ToString()
                        Dim chargeAccountID As String = row("Charge Account ID").ToString()


                        If boolAdd Then
                            If boolChart Then
                            Else
                                If String.IsNullOrWhiteSpace(txtParticulars.Text) Then
                                    txtParticulars.Text = item
                                Else
                                    txtParticulars.Text &= ", " & item
                                End If
                            End If
                            chargeAccount = row("Charge Account").ToString()
                        Else
                            txtParticulars.Text = ""
                            txtParticulars.Text = remarksparticular
                        End If



                        'Dim chargeAccount As String = row("Charge Account").ToString()

                        Dim qty As String = row("Quantity").ToString()
                        Dim unitID As String = row("Item Unit ID").ToString()
                        Dim unit As String = row("Item Unit").ToString()
                        Dim unitPrice As String = row("Price").ToString()
                        Dim txtTaxCodeID As String = row("TAX Code ID").ToString()
                        Dim taxName As String = row("Tax Name").ToString()
                        Dim taxRate As String = row("Tax Rate").ToString()
                        Dim subtotaltaxexcluded As String = row("Sub-Total Vat Ex").ToString()
                        Dim subtotaltaxincluded As Decimal = Convert.ToDecimal(row("Discounted"))
                        Dim credit As Decimal = Convert.ToDecimal(row("Credit"))
                        Dim debit As Decimal = Convert.ToDecimal(row("Debit"))
                        Dim vat As Decimal = Convert.ToDecimal(row("Vat-Total"))
                        Dim ewt As Decimal = Convert.ToDecimal(row("EWT"))
                        Dim withheld As Decimal = Convert.ToDecimal(row("Withheld Amount"))
                        Dim txtSubtotal As Decimal = Convert.ToDecimal(row("Sub-Total"))
                        Dim ewtrate As Decimal = Convert.ToDecimal(row("EWT Rate"))
                        Dim retention As Decimal = If(IsDBNull(row("Retention")), 0D, Convert.ToDecimal(row("Retention")))
                        Dim retentionRate As Decimal = If(IsDBNull(row("Retention Rate")), 0D, Convert.ToDecimal(row("Retention Rate")))
                        Dim discount As Decimal = Convert.ToDecimal(row("Discounts"))
                        Dim discounts As Decimal = Convert.ToDecimal(row("Discount Rate"))
                        Dim subtotal As Decimal = Convert.ToDecimal(row("Amount Due"))
                        Dim txtPriceEx As Decimal = Convert.ToDecimal(row("Price Vat Exclusive"))
                        Dim remarks As String = row("Remarks").ToString()
                        Dim fpp As String = row("FPP").ToString()
                        Dim invoice As String = row("Invoice Number").ToString()
                        Dim account As String = row("Account Code").ToString()
                        Dim accountName As String = row("Account").ToString()
                        Dim fund As String = row("Fund").ToString()
                        Dim fundCode As String = row("Fund Code").ToString()
                        Dim funid As String = row("Funds ID").ToString()
                        Dim normalbalance As String = row("Normal Balance").ToString()
                        Dim uniqueID As String = funGenerateUniqueID()
                        Dim vatable As Boolean = False
                        If row("Vatable") IsNot DBNull.Value AndAlso row("Vatable") IsNot Nothing Then
                            vatable = Convert.ToBoolean(row("Vatable"))
                        End If
                        Dim vatExempt As Boolean = False
                        If row("Vat Exempt") IsNot DBNull.Value AndAlso row("Vat Exempt") IsNot Nothing Then
                            vatExempt = Convert.ToBoolean(row("Vat Exempt"))
                        End If
                        Dim vatExemptValue As Decimal = If(IsDBNull(row("Vat Exempt Value")), 0D, Convert.ToDecimal(row("Vat Exempt Value")))
                        ledgerfund = fund
                        ledgerfundid = funid
                        txtOBRLinkID.Text = linkID
                        dtItemList.Rows.Add(ID, linkID, uniqueID, itemID, item, chargeAccountID, chargeAccount, qty, unitID, unit, unitPrice, txtTaxCodeID, taxName, taxRate, subtotaltaxexcluded, subtotaltaxincluded, credit, debit, vat, ewt, withheld, txtSubtotal, ewtrate, retention, retentionRate, discount, discounts, subtotal, txtPriceEx, remarks, fpp, invoice, accountName, account, fundCode, vatable, vatExempt, vatExemptValue)
                        If normalbalance = "Debit" Then
                            dtGeneralLedgerDV.Rows.Add(ledgerlink, funid, fund, item, accountName, account, txtSubtotal, 0, "Disbursement Voucher")
                            dtGeneralLedgerItemsDV.Rows.Add(ledgerlink, funid, fund, item, accountName, account, subtotal, 0, "Disbursement Voucher")
                        Else normalbalance = "Credit"
                            dtGeneralLedgerDV.Rows.Add(ledgerlink, funid, fund, item, accountName, account, 0, txtSubtotal, "Disbursement Voucher")
                            dtGeneralLedgerItemsDV.Rows.Add(ledgerlink, funid, fund, item, accountName, account, 0, subtotal, "Disbursement Voucher")
                        End If

                    Next
                End If
            End If


            Dim str As String = "Select a.[Responsibility Center], b.Name, a.[Invoice Number] From [Transaction Table] As a " &
            "Inner Join Department As b on a.[Responsibility Center] = b.ID " &
            "Where a.Active = 1 And a.[Link ID] = @LinkID "
            Dim parametersresp() As SqlParameter = {
            New SqlParameter("@LinkID", customerID)
            }
            Dim dtresp As DataTable = funExecuteQueryImage(str, parametersresp)
            varDept = dtresp(0)("Responsibility Center")
            txtResp.Text = dtresp(0)("Name")
            If boolAdd Then
                txtObligationNumber.Text = dtresp(0)("Invoice Number")
            End If
            If dt.Rows.Count > 0 Then
                dgvSearchFields.DataSource = dt
            Else
                dgvSearchFields.DataSource = dtItemList
            End If

            If isStandalone Then
                dtItemList = dtStandalone
            End If


            If isSelectedFromPayeeDV = "True" Then
                txtVendor.ReadOnly = True
                txtAddress.ReadOnly = True
            End If


            computeTaxes()
            CalculateTotal()
            'connectionSQL.Open()
            'Dim transaction As SqlTransaction = Nothing
            'transaction = connectionSQL.BeginTransaction()
            'If fundCodes IsNot Nothing Then
            '    Dim currentNumber As String = funGetCurrentNumber(transaction)


            '    Dim currentYYMM As String = DateTime.Now.ToString("yyyyMM")
            '    Dim newInvoiceNumber As String = String.Format("{0}-{1}-{2}", fundCodes, currentYYMM, currentNumber)
            '    txtNumber.Text = newInvoiceNumber

            'End If
            'connectionSQL.Close()x


        Else

            Debug.WriteLine($"Link ID {customerID} already exists in dtItemList.")
        End If
        Select Case condition
            Case "True"
                getAttachment(customerID)
                condition = ""
        End Select



    End Sub

    Private Sub getContra()
        dtContra = New DataTable()
        dtContra.Columns.Add("ID", GetType(Integer))
        dtContra.Columns.Add("Account", GetType(String))
        dtContra.Columns.Add("Code", GetType(String))
        dtContra.Columns.Add("Normal Balance", GetType(String))
        dtContra.Columns.Add("Amount", GetType(Decimal))

        dgContraList.DataSource = dtContra
        dgContraList.Refresh()

        dgContraList.ReadOnly = False
        dgContraList.Columns("Normal Balance").ReadOnly = True
        dgContraList.Columns("Account").ReadOnly = True
        dgContraList.Columns("Code").ReadOnly = True
        dgContraList.Columns("ID").Visible = False
    End Sub

    Private Sub fetchContraOnClick()
        'MessageBox.Show(dgvSearchFields.Rows(0).Cells("Link ID").Value)


        Dim parameters() As SqlParameter = {
            New SqlParameter("@LinkID", dgvSearchFields.Rows(0).Cells("Link ID").Value)
        }

        Dim strSQL As String = "  SELECT cna.[Contra Account ID] AS ID
	                                ,coa.Name AS Account
	                                ,coa.[Account Code] AS Code
	                                ,cna.[Normal Balance]
	                                ,cna.Amount
                                  FROM [Contra Account] AS cna
                                  LEFT JOIN [Chart of Accounts] AS coa ON coa.ID = cna.[Contra Account ID]
                                  WHERE cna.[Link ID] = @LinkID"
        dtContra = funExecuteQueryImage(strSQL, parameters)

        dgContraList.DataSource = dtContra
        dgContraList.Refresh()

        'newRow("ID") = ContraID
        'newRow("Account") = lblAccountCodes.Text
        'newRow("Code") = lblAccount.Text
        'newRow("Normal Balance") = ContraNormalBalance
        'newRow("Amount") = 0.00
    End Sub

    Private Sub computeTaxes()
        ' Initialize or clear the accumulated DataTable
        'Debug.WriteLine("Initializing dtAccumulated.")
        'dtAccumulated = New DataTable()
        'dtAccumulated.Columns.Add("Tax Name", GetType(String))
        'dtAccumulated.Columns.Add("Tax Rate", GetType(Decimal))
        'dtAccumulated.Columns.Add("Total Withheld Amount", GetType(Decimal))
        'Debug.WriteLine("Columns added to dtAccumulated: " & String.Join(", ", dtAccumulated.Columns.Cast(Of DataColumn).Select(Function(c) c.ColumnName)))

        '' Track processed voucherLinks to avoid duplicate processing
        'Dim processedVoucherLinks As New HashSet(Of String)

        'For Each dgvRow As DataGridViewRow In dgvSearchFields.Rows
        '    ' Skip rows that are not DataGridViewRow (e.g., new row or invalid row)
        '    If dgvRow.IsNewRow Then Continue For

        '    Dim voucherLink As String = If(dgvRow.Cells("Link ID").Value, "").ToString()

        '    ' Skip if the voucherLink has already been processed
        '    If processedVoucherLinks.Contains(voucherLink) Then Continue For

        '    ' Add the voucherLink to the processed set
        '    processedVoucherLinks.Add(voucherLink)

        '    Dim parameters() As SqlParameter = {
        '    New SqlParameter("@LinkID", voucherLink)
        '}

        '    Dim strSQL As String = "SELECT 
        '                            a.[Tax Name], a.[Tax Rate], 
        '                            a.[EWT Rate], SUM(a.[EWT]) AS [EWT Total],
        '                            SUM(a.[Withheld Amount]) AS [Total Withheld Amount]
        '                        FROM 
        '                            [Transaction Items] AS a
        '                        WHERE 
        '                            a.[Link ID] = @LinkID
        '                        GROUP BY 
        '                            a.[Tax Name], a.[Tax Rate], a.[EWT Rate]"

        '    dtTaxList = funExecuteQueryImage(strSQL, parameters)

        '    Dim parametersTaxable() As SqlParameter = {
        '    New SqlParameter("@LinkID", voucherLink)
        '}

        '    Dim taxable As String = "SELECT SUM([Sub-Total Vat Ex]) As 'Taxable Amount' FROM [Transaction Items] As a WHERE [Link ID] = @LinkID GROUP BY [Invoice Number]"
        '    dtTaxable = funExecuteQueryImage(taxable, parametersTaxable)

        '    ' Ensure dtTaxable is not null or empty
        '    If dtTaxable IsNot Nothing AndAlso dtTaxable.Rows.Count > 0 Then
        '        txtTotalTaxableAmount.Text = Convert.ToDecimal(dtTaxable(0)("Taxable Amount")).ToString("N2")
        '    Else
        '        txtTotalTaxableAmount.Text = "0.00"
        '    End If

        '    ' Check if dtTaxList is correctly populated
        '    If dtTaxList IsNot Nothing AndAlso dtTaxList.Columns.Contains("Tax Name") AndAlso dtTaxList.Rows.Count > 0 Then
        '        For Each taxRow As DataRow In dtTaxList.Rows
        '            ' Regular Tax
        '            Dim taxName As String = If(taxRow("Tax Name"), "").ToString()
        '            Dim taxRate As Decimal = If(IsDBNull(taxRow("Tax Rate")), 0D, Convert.ToDecimal(taxRow("Tax Rate")))
        '            Dim withheld As Decimal = If(IsDBNull(taxRow("Total Withheld Amount")), 0D, Convert.ToDecimal(taxRow("Total Withheld Amount")))

        '            ' Escape single quotes in the tax name
        '            Dim escapedTaxName As String = taxName.Replace("'", "''")
        '            If Not escapedTaxName = "NOT" Then

        '                ' Find if the tax name with the same rate already exists in dtAccumulated
        '                Dim existingRows As DataRow() = dtAccumulated.Select($"[Tax Name] = '{escapedTaxName}' AND [Tax Rate] = {taxRate}")
        '                If existingRows.Length > 0 Then
        '                    ' Update the existing row
        '                    existingRows(0)("Total Withheld Amount") = Convert.ToDecimal(existingRows(0)("Total Withheld Amount")) + withheld
        '                Else
        '                    dtAccumulated.Rows.Add(taxName, taxRate, withheld)
        '                End If
        '                Dim existingGeneralRows As DataRow() = dtGeneralLedgerDV.Select($"[Ledger Item] = '{escapedTaxName}'")
        '                If existingGeneralRows.Length > 0 Then
        '                    ' Update the existing row
        '                    existingGeneralRows(0)("Credit") = Convert.ToDecimal(existingGeneralRows(0)("Credit")) + withheld
        '                Else
        '                    ' Add a new row if the tax name with the same rate does not exist

        '                    dtGeneralLedgerDV.Rows.Add(ledgerlink, ledgerfundid, ledgerfund, taxName, "Due to BIR", "2-02-01-010", 0, Math.Abs(withheld), "Disbursement Voucher")


        '                End If
        '            End If
        '            ' Expanded Withholding Tax (EWT)
        '            Dim ewtRate As Decimal = If(IsDBNull(taxRow("EWT Rate")), 0D, Convert.ToDecimal(taxRow("EWT Rate")))
        '            Dim ewtTotal As Decimal = If(IsDBNull(taxRow("EWT Total")), 0D, Convert.ToDecimal(taxRow("EWT Total")))

        '            If ewtRate > 0 Then
        '                ' Find if the "Expanded Withholding Tax" with the same rate already exists in dtAccumulated
        '                Dim existingEwtRows As DataRow() = dtAccumulated.Select($"[Tax Name] = 'Expanded Withholding Tax' AND [Tax Rate] = {ewtRate}")
        '                If existingEwtRows.Length > 0 Then
        '                    ' Update the existing row
        '                    existingEwtRows(0)("Total Withheld Amount") = Convert.ToDecimal(existingEwtRows(0)("Total Withheld Amount")) + ewtTotal
        '                Else
        '                    dtAccumulated.Rows.Add("Expanded Withholding Tax", ewtRate, ewtTotal)
        '                End If
        '                Dim existingGeneralEwtRows As DataRow() = dtGeneralLedgerDV.Select($"[Ledger Item] = 'Expanded Withholding Tax'")
        '                If existingGeneralEwtRows.Length > 0 Then
        '                    ' Update the existing row
        '                    existingGeneralEwtRows(0)("Credit") = Convert.ToDecimal(existingGeneralEwtRows(0)("Credit")) + ewtTotal
        '                Else
        '                    ' Add a new row for "Expanded Withholding Tax"

        '                    dtGeneralLedgerDV.Rows.Add(ledgerlink, ledgerfundid, ledgerfund, "Expanded Withholding Tax", "Due to BIR", "2-02-01-010", 0, Math.Abs(ewtTotal), "Disbursement Voucher")
        '                End If


        '            End If
        '        Next
        '    End If
        'Next

        'dgTaxList.DataSource = dtAccumulated
        'dgTaxList.Refresh()
        ' Initialize or clear the accumulated DataTable
        Debug.WriteLine("Initializing dtAccumulated.")
        dtAccumulated = New DataTable()
        dtAccumulated.Columns.Add("Tax Name", GetType(String))
        dtAccumulated.Columns.Add("Tax Rate", GetType(Decimal))
        dtAccumulated.Columns.Add("Total Withheld Amount", GetType(Decimal))
        Debug.WriteLine("Columns added to dtAccumulated: " & String.Join(", ", dtAccumulated.Columns.Cast(Of DataColumn).Select(Function(c) c.ColumnName)))

        ' Track processed voucherLinks to avoid duplicate processing
        Dim processedVoucherLinks As New HashSet(Of String)

        For Each dgvRow As DataGridViewRow In dgvSearchFields.Rows
            ' Skip rows that are not DataGridViewRow (e.g., new row or invalid row)
            If dgvRow.IsNewRow Then Continue For

            Dim voucherLink As String = If(dgvRow.Cells("Link ID").Value, "").ToString().Trim()

            ' Skip if the voucherLink has already been processed
            If processedVoucherLinks.Contains(voucherLink) Then Continue For

            ' Add the voucherLink to the processed set
            processedVoucherLinks.Add(voucherLink)

            Dim parameters() As SqlParameter = {
            New SqlParameter("@LinkID", voucherLink)
        }

            Dim strSQL As String = "SELECT 
                                    a.[Tax Name], a.[Tax Rate], 
                                    a.[EWT Rate], SUM(a.[EWT]) AS [EWT Total],
a.[Retention Rate], SUM(a.[Retention]) AS [Retention Total],
                                    SUM(a.[Withheld Amount]) AS [Total Withheld Amount], (a.[Vat Exempt Value] / 1.12) * 0.01 as [Vat Exempt Total], a.[Vat Exempt]
                                FROM 
                                    [Transaction Items] AS a
                                WHERE 
                                    a.[Link ID] = @LinkID
                                GROUP BY 
                                    a.[Tax Name], a.[Tax Rate], a.[EWT Rate], a.[Retention Rate], a.[Vat Exempt Value], a.[Vat Exempt]"

            dtTaxList = funExecuteQueryImage(strSQL, parameters)

            Dim parametersTaxable() As SqlParameter = {
            New SqlParameter("@LinkID", voucherLink)
        }

            Dim taxable As String = "SELECT SUM([Price Vat Exclusive]) As 'Taxable Amount' FROM [Transaction Items] As a WHERE [Link ID] = @LinkID GROUP BY [Invoice Number]"
            dtTaxable = funExecuteQueryImage(taxable, parametersTaxable)

            ' Ensure dtTaxable is not null or empty
            If dtTaxable IsNot Nothing AndAlso dtTaxable.Rows.Count > 0 Then
                txtTotalTaxableAmount.Text = Convert.ToDecimal(dtTaxable(0)("Taxable Amount")).ToString("N2")
            Else
                txtTotalTaxableAmount.Text = "0.00"
            End If

            ' Check if dtTaxList is correctly populated
            If dtTaxList IsNot Nothing AndAlso dtTaxList.Columns.Contains("Tax Name") AndAlso dtTaxList.Rows.Count > 0 Then
                For Each taxRow As DataRow In dtTaxList.Rows
                    Dim taxName As String = If(taxRow("Tax Name"), "").ToString()
                    Dim taxRate As Decimal = If(IsDBNull(taxRow("Tax Rate")), 0D, Convert.ToDecimal(taxRow("Tax Rate")))
                    Dim withheld As Decimal = Math.Abs(If(IsDBNull(taxRow("Total Withheld Amount")), 0D, Convert.ToDecimal(taxRow("Total Withheld Amount"))))

                    Dim escapedTaxName As String = taxName.Replace("'", "''")
                    If Not escapedTaxName = "NOT" Then
                        Dim existingRows As DataRow() = dtAccumulated.Select($"[Tax Name] = '{escapedTaxName}' AND [Tax Rate] = {taxRate}")
                        If existingRows.Length > 0 Then
                            existingRows(0)("Total Withheld Amount") = Convert.ToDecimal(existingRows(0)("Total Withheld Amount")) + withheld
                        Else
                            dtAccumulated.Rows.Add(taxName, taxRate, withheld)
                        End If

                        Dim existingGeneralRows As DataRow() = dtGeneralLedgerDV.Select($"[Ledger Item] = '{escapedTaxName}'")
                        If existingGeneralRows.Length > 0 Then
                            existingGeneralRows(0)("Credit") = Convert.ToDecimal(existingGeneralRows(0)("Credit")) + withheld
                        Else
                            dtGeneralLedgerDV.Rows.Add(ledgerlink, ledgerfundid, ledgerfund, taxName, "Due to BIR", "2-02-01-010", 0, Math.Abs(withheld), "Disbursement Voucher")
                        End If
                    End If
                Next

                For Each taxRow As DataRow In dtTaxList.Rows
                    Dim ewtRate As Decimal = If(IsDBNull(taxRow("EWT Rate")), 0D, Convert.ToDecimal(taxRow("EWT Rate")))
                    Dim ewtTotal As Decimal = If(IsDBNull(taxRow("EWT Total")), 0D, Convert.ToDecimal(taxRow("EWT Total")))

                    If ewtRate > 0 Then
                        Dim existingEwtRows As DataRow() = dtAccumulated.Select($"[Tax Name] = 'Expanded Withholding Tax' AND [Tax Rate] = {ewtRate}")
                        If existingEwtRows.Length > 0 Then
                            existingEwtRows(0)("Total Withheld Amount") = Convert.ToDecimal(existingEwtRows(0)("Total Withheld Amount")) + ewtTotal
                        Else
                            dtAccumulated.Rows.Add("Expanded Withholding Tax", ewtRate, ewtTotal)
                        End If

                        Dim existingGeneralEwtRows As DataRow() = dtGeneralLedgerDV.Select($"[Ledger Item] = 'Expanded Withholding Tax'")
                        If existingGeneralEwtRows.Length > 0 Then
                            existingGeneralEwtRows(0)("Credit") = Convert.ToDecimal(existingGeneralEwtRows(0)("Credit")) + ewtTotal
                        Else
                            dtGeneralLedgerDV.Rows.Add(ledgerlink, ledgerfundid, ledgerfund, "Expanded Withholding Tax", "Due to BIR", "2-02-01-010", 0, Math.Abs(ewtTotal), "Disbursement Voucher")
                        End If
                    End If
                Next

                For Each taxRow As DataRow In dtTaxList.Rows
                    Dim retentionRate As Decimal = If(IsDBNull(taxRow("Retention Rate")), 0D, Convert.ToDecimal(taxRow("Retention Rate")))
                    Dim retentionTotal As Decimal = If(IsDBNull(taxRow("Retention Total")), 0D, Convert.ToDecimal(taxRow("Retention Total")))

                    If retentionRate > 0 Then
                        Dim existingEwtRows As DataRow() = dtAccumulated.Select($"[Tax Name] = 'Retention' AND [Tax Rate] = {retentionRate}")
                        If existingEwtRows.Length > 0 Then
                            existingEwtRows(0)("Total Withheld Amount") = Convert.ToDecimal(existingEwtRows(0)("Total Withheld Amount")) + retentionTotal
                        Else
                            dtAccumulated.Rows.Add("Retention", retentionRate, retentionTotal)
                        End If

                        Dim existingGeneralEwtRows As DataRow() = dtGeneralLedgerDV.Select($"[Ledger Item] = 'Retention'")
                        If existingGeneralEwtRows.Length > 0 Then
                            existingGeneralEwtRows(0)("Credit") = Convert.ToDecimal(existingGeneralEwtRows(0)("Credit")) + retentionTotal
                        Else
                            dtGeneralLedgerDV.Rows.Add(ledgerlink, ledgerfundid, ledgerfund, "", "Retention", "2-04-01-040", 0, Math.Abs(retentionTotal), "Disbursement Voucher")
                        End If
                    End If
                Next

                For Each taxRow As DataRow In dtTaxList.Rows
                    Dim vatExempt As Boolean = If(IsDBNull(taxRow("Vat Exempt")), False, Convert.ToBoolean(taxRow("Vat Exempt")))
                    Dim vatExemptTotal As Decimal = If(IsDBNull(taxRow("Vat Exempt Total")), 0D, Convert.ToDecimal(taxRow("Vat Exempt Total")))
                    If vatExempt Then

                        Dim existingEwtRows As DataRow() = dtAccumulated.Select($"[Tax Name] = 'EWT Vat Exempt' AND [Tax Rate] = ''")
                        If existingEwtRows.Length > 0 Then
                            existingEwtRows(0)("Total Withheld Amount") = Convert.ToDecimal(existingEwtRows(0)("Total Withheld Amount")) + vatExemptTotal
                        Else
                            dtAccumulated.Rows.Add("EWT Vat Exempt", 0, Math.Round(vatExemptTotal, 2))
                        End If

                        Dim existingGeneralEwtRows As DataRow() = dtGeneralLedgerDV.Select($"[Ledger Item] = 'EWT Vat Exempt'")
                        If existingGeneralEwtRows.Length > 0 Then
                            existingGeneralEwtRows(0)("Credit") = Convert.ToDecimal(existingGeneralEwtRows(0)("Credit")) + vatExemptTotal
                        Else
                            dtGeneralLedgerDV.Rows.Add(ledgerlink, ledgerfundid, ledgerfund, "", "EWT Vat Exempt", "", 0, Math.Abs(Math.Round(vatExemptTotal, 2)), "Disbursement Voucher")
                        End If
                    End If
                Next
            End If
        Next

        dgTaxList.DataSource = dtAccumulated
        dgTaxList.Refresh()
    End Sub
    Public Sub getAttachment(strink As String)
        If dgList.Rows.Count > 0 Then
            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & strink & ""

            dtAttachmentsDV = funExecuteQuery(strSQLAttachment)


            If dtAttachmentsDV.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If
        Else
            strSQLAttachment = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & 1 & ""

            dtAttachmentsDV = funExecuteQuery(strSQLAttachment)


            If dtAttachmentsDV.Rows.Count > 0 Then

            Else
                ' Handle case when dtAttachments.Rows.Count <= 0
            End If

        End If
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click



        If RBCash.Checked Then
            MOP = "Cash"
        ElseIf RBCheck.Checked Then
            MOP = "Check"
        ElseIf RBOthers.Checked Then
            MOP = "Others"
        Else
            MessageBox.Show("Please Select Mode of Payment.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        connectionSQL.Open()
        Dim transactions As SqlTransaction = connectionSQL.BeginTransaction()

        Dim currentYYMM As String = DateTime.Now.ToString("yyyyMM")
        Dim currentNumber As String = funGetCurrentNumber(transactions)


        Dim newInvoiceNumber As String = String.Format("{0}-{1}-{2}", fundCodes, currentYYMM, currentNumber)
        connectionSQL.Close()
        Dim UniqueID As String = funGenerateUniqueID()
        Dim transactionLog As New StringBuilder()
        If String.IsNullOrEmpty(txtVendor.Text) Or
            String.IsNullOrEmpty(txtNumber.Text) Or
            String.IsNullOrEmpty(txtTotal.Text) Or
            String.IsNullOrEmpty(txtReceivedPaymentBy.Text) Or
            String.IsNullOrEmpty(txtEmployee.Text) Then
            MessageBox.Show("Please fill up all required fields.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If dgContraList.Rows.Count = 0 Then
            MessageBox.Show("Please Choose a Contra Account.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Dim transaction As SqlTransaction = Nothing

        Me.Enabled = False
        Cursor = Cursors.WaitCursor

        Try
            ' Confirm saving data
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                connectionSQL.Open()
                transaction = connectionSQL.BeginTransaction()

                txtNumber.ReadOnly = True
                Dim refID As String = ""
                Dim dt As DataTable


                If boolAdd Then
                    ' Generate new Link ID
                    refID = funGetServerDateTimetwo(transaction).ToString("MMddyyyyHHmmssffff")




                    Dim inputForms As New frmPPACodeInput()
                    inputForms.PPAHeader = "Enter DV Number"
                    inputForms.PPALabel = "DV No. : "
                    inputForms.PPAButton = "Save"
                    inputForms.PPAText = newInvoiceNumber
                    If inputForms.ShowDialog() = DialogResult.OK Then



                        'If isSelectedFromPayeeDV = "false" Then

                        '    Dim customerInsertQuery As String = "INSERT INTO Customer ([Name], [Street Address], [Tin], [Contact Person], [Type], [Active], [Created By], [Created Date]) " &
                        '                    "OUTPUT INSERTED.ID " &
                        '                    "VALUES (@Name, @StreetAddress, @Tin, @ContactPerson, @Type, @Active, @CreatedBy, GETDATE())"

                        '    Using customerCmd As New SqlCommand(customerInsertQuery, connectionSQL, transaction)
                        '        customerCmd.Parameters.AddWithValue("@Name", txtVendor.Text)
                        '        customerCmd.Parameters.AddWithValue("@StreetAddress", txtAddress.Text)
                        '        customerCmd.Parameters.AddWithValue("@Tin", 0)
                        '        customerCmd.Parameters.AddWithValue("@ContactPerson", "None")
                        '        customerCmd.Parameters.AddWithValue("@Type", "Individual")
                        '        customerCmd.Parameters.AddWithValue("@Active", 1)
                        '        customerCmd.Parameters.AddWithValue("@CreatedBy", strUser)

                        '        ' Execute the insert query and get the newly inserted ID
                        '        customerIDd = Convert.ToInt64(customerCmd.ExecuteScalar())
                        '    End Using
                        'End If



                        If payorID = "Vendor" Then
                            Dim customerUpdateQuery As String = "UPDATE Vendor SET " &
                                        "[TIN] = @TIN " &
                                        "WHERE ID = @payorID"

                            Using customerCmd As New SqlCommand(customerUpdateQuery, connectionSQL, transaction)
                                customerCmd.Parameters.AddWithValue("@Tin", txtPayeeNumber.Text)
                                customerCmd.Parameters.AddWithValue("@payorID", vendorIDDV)
                                customerCmd.ExecuteNonQuery()
                            End Using
                        End If
                        If payorID = "Employee" Then
                            Dim customerUpdateQuery As String = "UPDATE Employee SET " &
                                        "[TIN] = @TIN " &
                                        "WHERE ID = @payorID"

                            Using customerCmd As New SqlCommand(customerUpdateQuery, connectionSQL, transaction)
                                customerCmd.Parameters.AddWithValue("@Tin", txtPayeeNumber.Text)
                                customerCmd.Parameters.AddWithValue("@payorID", EmployeeIDPayee)
                                customerCmd.ExecuteNonQuery()
                            End Using
                        End If
                        If payorID = "Individual" Then
                            Dim customerUpdateQuery As String = "UPDATE Customer SET " &
                                        "[TIN] = @TIN " &
                                        "WHERE ID = @payorID"

                            Using customerCmd As New SqlCommand(customerUpdateQuery, connectionSQL, transaction)
                                customerCmd.Parameters.AddWithValue("@Tin", txtPayeeNumber.Text)
                                customerCmd.Parameters.AddWithValue("@payorID", customerIDd)
                                customerCmd.ExecuteNonQuery()
                            End Using
                        End If



                        ' Insert new record
                        Dim communityHeaderInsert As String = "INSERT INTO " & strTable & " ([Document Type ID], [Link ID], [AP AR], [Vendor ID], [Invoice Number], [Invoice Date], " &
                                      "[Billing Due Date], Total, [VAT Excluded Price], [Bank ID], [Check Number], [Received Payment By], [Requested By], " &
                                      "Status, Active, [Created By], [Created Date], Credit, Debit, EWT, [Retention], [Withheld Amount], [Vat-Total], [Vat Exempt], Discounts, [Amount in Words], " &
                                      "[Remarks], [Employee ID], [Responsibility Center], [Office Unit Project], [Mode of Payment], [Obligation Request Number], [Approval Progress], " &
                                      "[Contra Account ID], [Funds ID], [Contra Normal Balance], [Approval Version], [Customer ID] ) " &
                                      "VALUES (@DocumentTypeID, @LinkID, @APAR, @VendorID, @InvoiceNumber, @InvoiceDate, @BillingDueDate, @Total, @VATExcludedPrice, " &
                                      "@BankID, @CheckNumber, @ReceivedPaymentBy, @RequestedBy, @Status, @Active, @CreatedBy, @CreatedDate, @Credit, @Debit, @EWT, @Retention, " &
                                      "@WithheldAmount, @VatTotal, @VatExemptTotal, @Discounts, @AmountInWords, @Particulars, @EmployeeID, @ResponsibilityCenter, @OfficeUnitProject, @ModeOfPayment, " &
                                      "@ObligationRequestNumber, @ApprovalProgress, @ContraAccountID, @FundsID, @ContraNormalBalance, @ApprovalVersion, @CustomerID )"


                        Dim communityHeaderParameters As SqlParameter() = {
    New SqlParameter("@DocumentTypeID", 14),
    New SqlParameter("@LinkID", refID),
    New SqlParameter("@APAR", "Disbursement Voucher"),
    New SqlParameter("@VendorID", If(String.IsNullOrEmpty(vendorIDDV), DBNull.Value, vendorIDDV)),
    New SqlParameter("@InvoiceNumber", inputForms.PPAValue),
    New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
    New SqlParameter("@BillingDueDate", dtpPaymentDue.Value),
    New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
    New SqlParameter("@VATExcludedPrice", Decimal.Parse(txtTotalTaxableAmount.Text)),
    New SqlParameter("@BankID", "0"),
    New SqlParameter("@CheckNumber", If(String.IsNullOrEmpty(txtCheckNum.Text), DBNull.Value, txtCheckNum.Text)),
    New SqlParameter("@ReceivedPaymentBy", txtReceivedPaymentBy.Text),
    New SqlParameter("@RequestedBy", userEmployeeID),
    New SqlParameter("@Status", "Requested"),
    New SqlParameter("@Active", 1),
    New SqlParameter("@CreatedBy", strUser),
    New SqlParameter("@CreatedDate", DateTime.Now),
    New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
    New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
    New SqlParameter("@EWT", EWTtotal),
    New SqlParameter("@Retention", RetentionTotal),
    New SqlParameter("@WithheldAmount", wtxTotal),
    New SqlParameter("@VatTotal", vatTotal),
    New SqlParameter("@VatExemptTotal", VatExemptTotal),
    New SqlParameter("@Discounts", discountTotal),
    New SqlParameter("@AmountInWords", txtWords.Text),
    New SqlParameter("@Particulars", txtParticulars.Text),
    New SqlParameter("@EmployeeID", If(String.IsNullOrEmpty(EmployeeIDPayee), DBNull.Value, EmployeeIDPayee)),
    New SqlParameter("@ResponsibilityCenter", varDept),
    New SqlParameter("@OfficeUnitProject", txtOfficeUnitProject.Text),
    New SqlParameter("@ModeOfPayment", MOP),
    New SqlParameter("@ObligationRequestNumber", txtObligationNumber.Text),
    New SqlParameter("@ApprovalProgress", 0),
    New SqlParameter("@ContraAccountID", ContraID),
    New SqlParameter("@FundsID", ledgerfundid),
    New SqlParameter("@ContraNormalBalance", ContraNormalBalance),
    New SqlParameter("@ApprovalVersion", getLatestApprovalVersion(transaction)),
         New SqlParameter("@CustomerID", If(String.IsNullOrEmpty(customerIDd), DBNull.Value, customerIDd))
}
                        transactionLog.AppendLine("Executing INSERT INTO " & strTable)
                        For Each param As SqlParameter In communityHeaderParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(communityHeaderInsert, communityHeaderParameters, transaction) Then
                            Throw New Exception("Failed to insert New record.")
                        End If
                        'Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
                        'Dim docuCurrentNumberParameters As SqlParameter() = {
                        'New SqlParameter("@Name", 14),
                        'New SqlParameter("@currentnumber", currentNumber)
                        '}
                        'If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                        '    Throw New Exception("Failed")
                        'End If
                        Dim docuCurrentNumberCommand As String = "Update [Document Type] Set [Current Number] = @currentnumber Where ID = @name "
                        Dim docuCurrentNumberParameters As SqlParameter() = {
                    New SqlParameter("@Name", 14),
                    New SqlParameter("@currentnumber", currentNumber)
                    }
                        If Not funExecuteNoneQueryTransaction(docuCurrentNumberCommand, docuCurrentNumberParameters, transaction) Then
                            Throw New Exception("Failed")
                        End If

                        If Not isStandalone Then

                            Dim obligationStatusCommand As String = "UPDATE [Transaction Table] SET [Status] = @Status WHERE [Link ID] = @InvoiceNumber"


                            Dim obligationStatusParameter As SqlParameter() = {
    New SqlParameter("@InvoiceNumber", txtOBRLinkID.Text),
    New SqlParameter("@Status", "Posted, Disbursement Pending")
}
                            transactionLog.AppendLine("Executing update to obligation status " & strTable)
                            For Each param As SqlParameter In obligationStatusParameter
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next
                            If Not funExecuteNoneQueryTransaction(obligationStatusCommand, obligationStatusParameter, transaction) Then
                                Throw New Exception("Failed")
                            End If
                        End If





                    Else
                        transaction.Rollback()
                        connectionSQL.Close()
                        Exit Sub
                    End If




                    saveTempGL = "True"



                Else
                    ' Update existing record
                    refID = varLink


                    If isMayor = "False" Then
                        Dim communityHeadUpdate As String = "UPDATE " & strTable & " SET " &
                                    "[Status] = @Status, " &
                                    "[Vendor ID] = @VendorID, " &
                                    "[Invoice Number] = @InvoiceNumber, " &
                                    "[Invoice Date] = @InvoiceDate, " &
                                    "[Responsibility Center] = @ResponsibilityCenter, " &
                                    "[Billing Due Date] = @BillingDueDate, " &
                                    "Total = @Total, " &
                                    "[VAT Excluded Price] = @VATExcludedPrice, " &
                                    "[Bank ID] = @BankID, " &
                                    "[Check Number] = @CheckNumber, " &
                                    "[Received Payment By] = @ReceivedPaymentBy, " &
                                    "[Requested By] = @RequestedBy, " &
                                    "[Modify By] = @ModifyBy, " &
                                    "[Modify Date] = GETDATE(), " &
                                    "Credit = @Credit, " &
                                    "EWT = @EWT, " &
                                    "[Retention] = @Retention, " &
                                    "[Withheld Amount] = @WithheldAmount, " &
                                    "[Vat-Total] = @VatTotal, " &
                                    "[Vat Exempt] = @VatExemptTotal, " &
                                    "Discounts = @Discounts, " &
                                    "Remarks = @Particulars, " &
                                    "[Employee ID] = @EmployeeID, " &
                                    "[Office Unit Project] = @OfficeUnitProject, " &
                                    "[Mode of Payment] = @ModeOfPayment, " &
                                    "Debit = @Debit, " &
                                    "[Obligation Request Number] = @ObligationRequestNumber, " &
                                    "[Amount in Words] = @AmountInWords, " &
                                    "[Contra Account ID] = @ContraAccountID, " &
                                    "[Approval Progress] = @ApprovalProgress, " &
                                    "[Customer ID] = @CustomerID " &
                                    "WHERE [ID] = @ID"

                        Dim communityHeaderParametersUpdate As SqlParameter() = {
        New SqlParameter("@Status", "Requested"),
        New SqlParameter("@VendorID", If(String.IsNullOrEmpty(vendorIDDV), DBNull.Value, vendorIDDV)),
        New SqlParameter("@InvoiceNumber", txtNumber.Text),
        New SqlParameter("@ResponsibilityCenter", varDept),
        New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
        New SqlParameter("@BillingDueDate", dtpPaymentDue.Value),
        New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@VATExcludedPrice", Decimal.Parse(txtTotalTaxableAmount.Text)),
        New SqlParameter("@BankID", "0"),
        New SqlParameter("@CheckNumber", If(String.IsNullOrEmpty(txtCheckNum.Text), DBNull.Value, txtCheckNum.Text)),
        New SqlParameter("@ReceivedPaymentBy", txtReceivedPaymentBy.Text),
        New SqlParameter("@RequestedBy", userEmployeeID),
        New SqlParameter("@ModifyBy", strUser),
        New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@EWT", EWTtotal),
        New SqlParameter("@Retention", RetentionTotal),
        New SqlParameter("@WithheldAmount", wtxTotal),
        New SqlParameter("@VatTotal", vatTotal),
        New SqlParameter("@VatExemptTotal", VatExemptTotal),
        New SqlParameter("@Discounts", discountTotal),
        New SqlParameter("@Particulars", txtParticulars.Text),
        New SqlParameter("@EmployeeID", If(String.IsNullOrEmpty(EmployeeIDPayee), DBNull.Value, EmployeeIDPayee)),
        New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@AmountInWords", txtWords.Text),
        New SqlParameter("@OfficeUnitProject", txtOfficeUnitProject.Text),
        New SqlParameter("@ModeOfPayment", MOP),
        New SqlParameter("@ObligationRequestNumber", txtObligationNumber.Text),
        New SqlParameter("@ContraAccountID", ContraID),
        New SqlParameter("@ApprovalProgress", 0),
        New SqlParameter("@CustomerID", If(String.IsNullOrEmpty(customerIDd), DBNull.Value, customerIDd)),
        New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
    }
                        transactionLog.AppendLine("Executing UPDATE " & strTable)
                        For Each param As SqlParameter In communityHeaderParametersUpdate
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(communityHeadUpdate, communityHeaderParametersUpdate, transaction) Then
                            Throw New Exception("Failed to update existing record.")
                        End If

                        Dim deleteTransactionApprovalAuditCommand As String = "DELETE FROM [Approval Audit] WHERE [Invoice Link] = @LinkID"
                        Dim deleteTransactionApprovalAuditParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                        funExecuteNoneQueryTransaction(deleteTransactionApprovalAuditCommand, deleteTransactionApprovalAuditParameters, transaction)

                        'Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
                        'Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                        'funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction)
                    Else
                        Dim communityHeadUpdate As String = "UPDATE " & strTable & " SET " &
                                    "[Vendor ID] = @VendorID, " &
                                    "[Invoice Number] = @InvoiceNumber, " &
                                    "[Invoice Date] = @InvoiceDate, " &
                                    "[Responsibility Center] = @ResponsibilityCenter, " &
                                    "[Billing Due Date] = @BillingDueDate, " &
                                    "Total = @Total, " &
                                    "[VAT Excluded Price] = @VATExcludedPrice, " &
                                    "[Bank ID] = @BankID, " &
                                    "[Check Number] = @CheckNumber, " &
                                    "[Received Payment By] = @ReceivedPaymentBy, " &
                                    "[Requested By] = @RequestedBy, " &
                                    "[Modify By] = @ModifyBy, " &
                                    "[Modify Date] = GETDATE(), " &
                                    "Credit = @Credit, " &
                                    "EWT = @EWT, " &
                                    "[Retention] = @Retention, " &
                                    "[Withheld Amount] = @WithheldAmount, " &
                                    "[Vat-Total] = @VatTotal, " &
                                    "[Vat Exempt] = @VatExemptTotal, " &
                                    "Discounts = @Discounts, " &
                                    "Remarks = @Particulars, " &
                                    "[Employee ID] = @EmployeeID, " &
                                    "[Office Unit Project] = @OfficeUnitProject, " &
                                    "[Mode of Payment] = @ModeOfPayment, " &
                                    "Debit = @Debit, " &
                                    "[Obligation Request Number] = @ObligationRequestNumber, " &
                                    "[Amount in Words] = @AmountInWords, " &
                                    "[Contra Account ID] = @ContraAccountID, " &
                                    "[Customer ID] = @CustomerID " &
                                    "WHERE [ID] = @ID"

                        Dim communityHeaderParametersUpdate As SqlParameter() = {
        New SqlParameter("@VendorID", If(String.IsNullOrEmpty(vendorIDDV), DBNull.Value, vendorIDDV)),
        New SqlParameter("@InvoiceNumber", txtNumber.Text),
        New SqlParameter("@ResponsibilityCenter", varDept),
        New SqlParameter("@InvoiceDate", dtpInvoiceDate.Value),
        New SqlParameter("@BillingDueDate", dtpPaymentDue.Value),
        New SqlParameter("@Total", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@VATExcludedPrice", Decimal.Parse(txtTotalTaxableAmount.Text)),
        New SqlParameter("@BankID", "0"),
        New SqlParameter("@CheckNumber", If(String.IsNullOrEmpty(txtCheckNum.Text), DBNull.Value, txtCheckNum.Text)),
        New SqlParameter("@ReceivedPaymentBy", txtReceivedPaymentBy.Text),
        New SqlParameter("@RequestedBy", userEmployeeID),
        New SqlParameter("@ModifyBy", strUser),
        New SqlParameter("@Credit", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@EWT", EWTtotal),
        New SqlParameter("@Retention", RetentionTotal),
        New SqlParameter("@WithheldAmount", wtxTotal),
        New SqlParameter("@VatTotal", vatTotal),
        New SqlParameter("@VatExemptTotal", VatExemptTotal),
        New SqlParameter("@Discounts", discountTotal),
        New SqlParameter("@Particulars", txtParticulars.Text),
        New SqlParameter("@EmployeeID", If(String.IsNullOrEmpty(EmployeeIDPayee), DBNull.Value, EmployeeIDPayee)),
        New SqlParameter("@Debit", Decimal.Parse(txtTotal.Text)),
        New SqlParameter("@AmountInWords", txtWords.Text),
        New SqlParameter("@OfficeUnitProject", txtOfficeUnitProject.Text),
        New SqlParameter("@ModeOfPayment", MOP),
        New SqlParameter("@ObligationRequestNumber", txtObligationNumber.Text),
        New SqlParameter("@ContraAccountID", ContraID),
        New SqlParameter("@CustomerID", If(String.IsNullOrEmpty(customerIDd), DBNull.Value, customerIDd)),
        New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
    }
                        transactionLog.AppendLine("Executing UPDATE " & strTable)
                        For Each param As SqlParameter In communityHeaderParametersUpdate
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next

                        If Not funExecuteNoneQueryTransaction(communityHeadUpdate, communityHeaderParametersUpdate, transaction) Then
                            Throw New Exception("Failed to update existing record.")
                        End If



                        'Dim deleteTransactionItemsCommand As String = "DELETE FROM [Transaction Items] WHERE [Link ID] = @LinkID"
                        'Dim deleteTransactionItemsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                        'funExecuteNoneQueryTransaction(deleteTransactionItemsCommand, deleteTransactionItemsParameters, transaction)
                    End If


                End If

                Dim hasVatable As Boolean = dgvSearchFields.Columns.Contains("Vatable")
                ' Insert new transaction items

                If boolAdd Then





                    If hasVatable Then

                        If txtObligationNumber.Text = "Standalone" Then
                            For Each row As DataGridViewRow In dgvSearchFields.Rows
                                If Not row.IsNewRow Then
                                    Dim itemID As String = row.Cells("Item ID").Value.ToString()
                                    Dim chargeAccountID As String = row.Cells("Charge Account ID").Value.ToString()
                                    Dim quantity As Decimal = Decimal.Parse(row.Cells("Quantity").Value.ToString())
                                    Dim unitID As String = row.Cells("Item Unit ID").Value.ToString()
                                    Dim unitPrice As Decimal = Decimal.Parse(row.Cells("Price").Value.ToString())
                                    Dim taxID As String = row.Cells("TAX Code ID").Value.ToString()
                                    Dim taxName As String = row.Cells("Tax Name").Value.ToString()
                                    Dim taxRate As Decimal = Decimal.Parse(row.Cells("Tax Rate").Value.ToString())
                                    Dim taxEx As Decimal = Decimal.Parse(row.Cells("Sub-Total Vat Ex").Value.ToString())
                                    Dim taxInc As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                                    Dim credit As Decimal = Decimal.Parse(row.Cells("Credit").Value.ToString())
                                    Dim debit As Decimal = Decimal.Parse(row.Cells("Debit").Value.ToString())
                                    Dim vatTotal As Decimal = Decimal.Parse(row.Cells("Vat-Total").Value.ToString())
                                    Dim EWT As Decimal = Decimal.Parse(row.Cells("EWT").Value.ToString())
                                    Dim withheldAmount As Decimal = Decimal.Parse(row.Cells("Withheld Amount").Value.ToString())
                                    Dim subtotals As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                                    Dim ewtRate As Decimal = Decimal.Parse(row.Cells("EWT Rate").Value.ToString())
                                    Dim Retention As Decimal = Decimal.Parse(row.Cells("Retention").Value.ToString())
                                    Dim RetentionRate As Decimal = Decimal.Parse(row.Cells("Retention Rate").Value.ToString())
                                    Dim Discounts As Decimal = Decimal.Parse(row.Cells("Discounts").Value.ToString())
                                    Dim subtotaltaxincluded As Decimal = Decimal.Parse(row.Cells("Discounted").Value.ToString())
                                    Dim DiscountRate As Decimal = Decimal.Parse(row.Cells("Discount Rate").Value.ToString())
                                    Dim AmountDue As Decimal = Decimal.Parse(row.Cells("Amount Due").Value.ToString())
                                    Dim PriceEx As Decimal = Decimal.Parse(row.Cells("Price Vat Exclusive").Value.ToString())
                                    Dim remarks As String = row.Cells("Remarks").Value.ToString()
                                    Dim fpp As String = row.Cells("FPP").Value.ToString()
                                    Dim invoice As String = row.Cells("Invoice Number").Value.ToString()
                                    Dim normalBalance As String = row.Cells("Normal Balance").Value.ToString()
                                    Dim vatables As Boolean = row.Cells("Vatable").Value.ToString()
                                    Dim vatExempts As Boolean = row.Cells("Vat Exempt").Value.ToString()
                                    Dim vatExemptValue As Decimal = Decimal.Parse(row.Cells("Vat Exempt Value").Value.ToString())

                                    Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] ([UniqueID], [Link ID], [Item ID], [Charge Account ID], " &
        "[Quantity], [Item Unit ID], [Price], [TAX Code ID], [Tax Name], [Tax Rate], [Sub-Total Vat Ex], " &
        "[Active], [Created By], [Created Date], [Credit], [Debit], [Vat-Total], [EWT], [Withheld Amount], [Sub-Total], " &
        "[EWT Rate], [Retention], [Retention Rate], [Discounts], [Discount Rate], [Amount Due], [Price Vat Exclusive], [Remarks], [FPP], [Discounted], [Invoice Number], [Vatable], [Vat Exempt], [Vat Exempt Value], [Normal Balance]) " &
        "VALUES (@UniqueID, @LinkID, @ItemID, @ChargeAccountID, @Quantity, @ItemUnitID, @UnitPrice, @TaxCodeID, @TaxName, " &
        "@TaxRate, @TaxEx, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @vatTotal, @EWT, @WithheldAmount, @SubTotal, @EWTRate, @Retention, @RetentionRate, " &
        "@Discounts, @DiscountRate, @AmountDue, @PriceEx, @Remarks, @FPP, @Discounted, @InvoiceNumber, @vatable, @vatExempt, @vatExemptValue, @normalBalance)"

                                    Dim transactionItemsParameters As SqlParameter() = {
            New SqlParameter("@UniqueID", UniqueID),
            New SqlParameter("@LinkID", refID),
            New SqlParameter("@ItemID", itemID),
            New SqlParameter("@ChargeAccountID", chargeAccountID),
            New SqlParameter("@Quantity", quantity),
            New SqlParameter("@ItemUnitID", unitID),
            New SqlParameter("@UnitPrice", unitPrice),
            New SqlParameter("@TaxCodeID", taxID),
            New SqlParameter("@TaxName", taxName),
            New SqlParameter("@TaxRate", taxRate),
            New SqlParameter("@TaxEx", taxEx),
            New SqlParameter("@CreatedBy", strUser),
            New SqlParameter("@Credit", credit),
            New SqlParameter("@Debit", debit),
            New SqlParameter("@vatTotal", vatTotal),
            New SqlParameter("@EWT", EWT),
            New SqlParameter("@WithheldAmount", withheldAmount),
            New SqlParameter("@SubTotal", subtotals),
            New SqlParameter("@EWTRate", ewtRate),
            New SqlParameter("@Retention", Retention),
            New SqlParameter("@RetentionRate", RetentionRate),
            New SqlParameter("@Discounts", Discounts),
            New SqlParameter("@DiscountRate", DiscountRate),
            New SqlParameter("@AmountDue", AmountDue),
            New SqlParameter("@PriceEx", PriceEx),
            New SqlParameter("@Remarks", remarks),
            New SqlParameter("@FPP", fpp),
            New SqlParameter("@Discounted", subtotaltaxincluded),
            New SqlParameter("@InvoiceNumber", txtNumber.Text),
            New SqlParameter("@vatable", vatables),
            New SqlParameter("@vatExempt", vatExempts),
            New SqlParameter("@vatExemptValue", vatExemptValue),
            New SqlParameter("@normalBalance", normalBalance)
        }


                                    transactionLog.AppendLine("Insert Into " & "Transaction Items")
                                    For Each param As SqlParameter In transactionItemsParameters
                                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                    Next
                                    If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
                                        Throw New Exception("Failed to insert into [Transaction Items] table.")
                                    End If
                                End If
                            Next
                        Else
                            For Each row As DataGridViewRow In dgvSearchFields.Rows
                                If Not row.IsNewRow Then
                                    Dim itemID As String = row.Cells("Item ID").Value.ToString()
                                    Dim AccountName As String = row.Cells("Account").Value.ToString()
                                    Dim AccountCode As String = row.Cells("Account Code").Value.ToString()
                                    Dim chargeAccountID As String = funGetID("Name", "[Chart of Accounts]", AccountName, "[Account Code]", AccountCode, transaction)
                                    If chargeAccountID = "-1" Then
                                        chargeAccountID = row.Cells("Charge ACcount ID").Value.ToString()
                                    End If
                                    Dim quantity As Decimal = Decimal.Parse(row.Cells("Quantity").Value.ToString())
                                    Dim unitID As String = row.Cells("Item Unit ID").Value.ToString()
                                    Dim unitPrice As Decimal = Decimal.Parse(row.Cells("Price").Value.ToString())
                                    Dim taxID As String = row.Cells("TAX Code ID").Value.ToString()
                                    Dim taxName As String = row.Cells("Tax Name").Value.ToString()
                                    Dim taxRate As Decimal = Decimal.Parse(row.Cells("Tax Rate").Value.ToString())
                                    Dim taxEx As Decimal = Decimal.Parse(row.Cells("Sub-Total Vat Ex").Value.ToString())
                                    Dim taxInc As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                                    Dim credit As Decimal = Decimal.Parse(row.Cells("Credit").Value.ToString())
                                    Dim debit As Decimal = Decimal.Parse(row.Cells("Debit").Value.ToString())
                                    Dim vatTotal As Decimal = Decimal.Parse(row.Cells("Vat-Total").Value.ToString())
                                    Dim EWT As Decimal = Decimal.Parse(row.Cells("EWT").Value.ToString())
                                    Dim withheldAmount As Decimal = Decimal.Parse(row.Cells("Withheld Amount").Value.ToString())
                                    Dim subtotals As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                                    Dim ewtRate As Decimal = Decimal.Parse(row.Cells("EWT Rate").Value.ToString())
                                    Dim Retention As Decimal = Decimal.Parse(row.Cells("Retention").Value.ToString())
                                    Dim RetentionRate As Decimal = Decimal.Parse(row.Cells("Retention Rate").Value.ToString())
                                    Dim Discounts As Decimal = Decimal.Parse(row.Cells("Discounts").Value.ToString())
                                    Dim subtotaltaxincluded As Decimal = Decimal.Parse(row.Cells("Discounted").Value.ToString())
                                    Dim DiscountRate As Decimal = Decimal.Parse(row.Cells("Discount Rate").Value.ToString())
                                    Dim AmountDue As Decimal = Decimal.Parse(row.Cells("Amount Due").Value.ToString())
                                    Dim PriceEx As Decimal = Decimal.Parse(row.Cells("Price Vat Exclusive").Value.ToString())
                                    Dim remarks As String = row.Cells("Remarks").Value.ToString()
                                    Dim fpp As String = row.Cells("FPP").Value.ToString()
                                    Dim invoice As String = row.Cells("Invoice Number").Value.ToString()
                                    Dim normalBalance As String = row.Cells("Normal Balance").Value.ToString()
                                    Dim vatables As Boolean = row.Cells("Vatable").Value.ToString()
                                    Dim vatExempts As Boolean = row.Cells("Vat Exempt").Value.ToString()
                                    Dim vatExemptValue As Decimal = Decimal.Parse(row.Cells("Vat Exempt Value").Value.ToString())

                                    Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] ([UniqueID], [Link ID], [Item ID], [Charge Account ID], " &
        "[Quantity], [Item Unit ID], [Price], [TAX Code ID], [Tax Name], [Tax Rate], [Sub-Total Vat Ex], " &
        "[Active], [Created By], [Created Date], [Credit], [Debit], [Vat-Total], [EWT], [Withheld Amount], [Sub-Total], " &
        "[EWT Rate], [Retention], [Retention Rate], [Discounts], [Discount Rate], [Amount Due], [Price Vat Exclusive], [Remarks], [FPP], [Discounted], [Invoice Number], [Vatable], [Vat Exempt], [Vat Exempt Value], [Normal Balance]) " &
        "VALUES (@UniqueID, @LinkID, @ItemID, @ChargeAccountID, @Quantity, @ItemUnitID, @UnitPrice, @TaxCodeID, @TaxName, " &
        "@TaxRate, @TaxEx, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @vatTotal, @EWT, @WithheldAmount, @SubTotal, @EWTRate, @Retention, @RetentionRate, " &
        "@Discounts, @DiscountRate, @AmountDue, @PriceEx, @Remarks, @FPP, @Discounted, @InvoiceNumber, @vatable, @vatExempt, @vatExemptValue, @normalBalance)"

                                    Dim transactionItemsParameters As SqlParameter() = {
            New SqlParameter("@UniqueID", UniqueID),
            New SqlParameter("@LinkID", refID),
            New SqlParameter("@ItemID", itemID),
            New SqlParameter("@ChargeAccountID", chargeAccountID),
            New SqlParameter("@Quantity", quantity),
            New SqlParameter("@ItemUnitID", unitID),
            New SqlParameter("@UnitPrice", unitPrice),
            New SqlParameter("@TaxCodeID", taxID),
            New SqlParameter("@TaxName", taxName),
            New SqlParameter("@TaxRate", taxRate),
            New SqlParameter("@TaxEx", taxEx),
            New SqlParameter("@CreatedBy", strUser),
            New SqlParameter("@Credit", credit),
            New SqlParameter("@Debit", debit),
            New SqlParameter("@vatTotal", vatTotal),
            New SqlParameter("@EWT", EWT),
            New SqlParameter("@WithheldAmount", withheldAmount),
            New SqlParameter("@SubTotal", subtotals),
            New SqlParameter("@EWTRate", ewtRate),
            New SqlParameter("@Retention", Retention),
            New SqlParameter("@RetentionRate", RetentionRate),
            New SqlParameter("@Discounts", Discounts),
            New SqlParameter("@DiscountRate", DiscountRate),
            New SqlParameter("@AmountDue", AmountDue),
            New SqlParameter("@PriceEx", PriceEx),
            New SqlParameter("@Remarks", remarks),
            New SqlParameter("@FPP", fpp),
            New SqlParameter("@Discounted", subtotaltaxincluded),
            New SqlParameter("@InvoiceNumber", txtNumber.Text),
            New SqlParameter("@vatable", vatables),
            New SqlParameter("@vatExempt", vatExempts),
            New SqlParameter("@vatExemptValue", vatExemptValue),
            New SqlParameter("@normalBalance", normalBalance)
        }


                                    transactionLog.AppendLine("Insert Into " & "Transaction Items")
                                    For Each param As SqlParameter In transactionItemsParameters
                                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                    Next
                                    If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
                                        Throw New Exception("Failed to insert into [Transaction Items] table.")
                                    End If
                                End If
                            Next
                        End If


                    Else


                        If txtObligationNumber.Text = "Standalone" Then

                            For Each row As DataGridViewRow In dgvSearchFields.Rows
                                If Not row.IsNewRow Then
                                    Dim itemID As String = row.Cells("Item ID").Value.ToString()
                                    Dim quantity As Decimal = Decimal.Parse(row.Cells("Quantity").Value.ToString())
                                    Dim chargeAccountID As String = row.Cells("Charge Account ID").Value.ToString()
                                    Dim unitID As String = row.Cells("Item Unit ID").Value.ToString()
                                    Dim unitPrice As Decimal = Decimal.Parse(row.Cells("Price").Value.ToString())
                                    Dim taxID As String = row.Cells("TAX Code ID").Value.ToString()
                                    Dim taxName As String = row.Cells("Tax Name").Value.ToString()
                                    Dim taxRate As Decimal = Decimal.Parse(row.Cells("Tax Rate").Value.ToString())
                                    Dim taxEx As Decimal = Decimal.Parse(row.Cells("Sub-Total Vat Ex").Value.ToString())
                                    Dim taxInc As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                                    Dim credit As Decimal = Decimal.Parse(row.Cells("Credit").Value.ToString())
                                    Dim debit As Decimal = Decimal.Parse(row.Cells("Debit").Value.ToString())
                                    Dim vatTotal As Decimal = Decimal.Parse(row.Cells("Vat-Total").Value.ToString())
                                    Dim EWT As Decimal = Decimal.Parse(row.Cells("EWT").Value.ToString())
                                    Dim withheldAmount As Decimal = Decimal.Parse(row.Cells("Withheld Amount").Value.ToString())
                                    Dim subtotals As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                                    Dim ewtRate As Decimal = Decimal.Parse(row.Cells("EWT Rate").Value.ToString())
                                    Dim Retention As Decimal = Decimal.Parse(row.Cells("Retention").Value.ToString())
                                    Dim RetentionRate As Decimal = Decimal.Parse(row.Cells("Retention Rate").Value.ToString())
                                    Dim Discounts As Decimal = Decimal.Parse(row.Cells("Discounts").Value.ToString())
                                    Dim subtotaltaxincluded As Decimal = Decimal.Parse(row.Cells("Discounted").Value.ToString())
                                    Dim DiscountRate As Decimal = Decimal.Parse(row.Cells("Discount Rate").Value.ToString())
                                    Dim AmountDue As Decimal = Decimal.Parse(row.Cells("Amount Due").Value.ToString())
                                    Dim PriceEx As Decimal = Decimal.Parse(row.Cells("Price Vat Exclusive").Value.ToString())
                                    Dim remarks As String = row.Cells("Remarks").Value.ToString()
                                    Dim fpp As String = row.Cells("FPP").Value.ToString()
                                    Dim invoice As String = row.Cells("Invoice Number").Value.ToString()
                                    Dim normalBalance As String = row.Cells("Normal Balance").Value.ToString()

                                    Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] ([UniqueID], [Link ID], [Item ID], [Charge Account ID], " &
            "[Quantity], [Item Unit ID], [Price], [TAX Code ID], [Tax Name], [Tax Rate], [Sub-Total Vat Ex], " &
            "[Active], [Created By], [Created Date], [Credit], [Debit], [Vat-Total], [EWT], [Withheld Amount], [Sub-Total], " &
            "[EWT Rate], [Retention], [Retention Rate], [Discounts], [Discount Rate], [Amount Due], [Price Vat Exclusive], [Remarks], [FPP], [Discounted], [Invoice Number], [Normal Balance]) " &
            "VALUES (@UniqueID, @LinkID, @ItemID, @ChargeAccountID, @Quantity, @ItemUnitID, @UnitPrice, @TaxCodeID, @TaxName, " &
            "@TaxRate, @TaxEx, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @vatTotal, @EWT, @WithheldAmount, @SubTotal, @EWTRate, @Retention, @RetentionRate, " &
            "@Discounts, @DiscountRate, @AmountDue, @PriceEx, @Remarks, @FPP, @Discounted, @InvoiceNumber, @normalBalance)"

                                    Dim transactionItemsParameters As SqlParameter() = {
                New SqlParameter("@UniqueID", UniqueID),
                New SqlParameter("@LinkID", refID),
                New SqlParameter("@ItemID", itemID),
                New SqlParameter("@ChargeAccountID", chargeAccountID),
                New SqlParameter("@Quantity", quantity),
                New SqlParameter("@ItemUnitID", unitID),
                New SqlParameter("@UnitPrice", unitPrice),
                New SqlParameter("@TaxCodeID", taxID),
                New SqlParameter("@TaxName", taxName),
                New SqlParameter("@TaxRate", taxRate),
                New SqlParameter("@TaxEx", taxEx),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@Credit", credit),
                New SqlParameter("@Debit", debit),
                New SqlParameter("@vatTotal", vatTotal),
                New SqlParameter("@EWT", EWT),
                New SqlParameter("@WithheldAmount", withheldAmount),
                New SqlParameter("@SubTotal", subtotals),
                New SqlParameter("@EWTRate", ewtRate),
                New SqlParameter("@Retention", Retention),
                New SqlParameter("@RetentionRate", RetentionRate),
                New SqlParameter("@Discounts", Discounts),
                New SqlParameter("@DiscountRate", DiscountRate),
                New SqlParameter("@AmountDue", AmountDue),
                New SqlParameter("@PriceEx", PriceEx),
                New SqlParameter("@Remarks", remarks),
                New SqlParameter("@FPP", fpp),
                New SqlParameter("@Discounted", subtotaltaxincluded),
                New SqlParameter("@InvoiceNumber", txtNumber.Text),
                New SqlParameter("@normalBalance", normalBalance)
            }


                                    transactionLog.AppendLine("Insert Into " & "Transaction Items")
                                    For Each param As SqlParameter In transactionItemsParameters
                                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                    Next
                                    If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
                                        Throw New Exception("Failed to insert into [Transaction Items] table.")
                                    End If
                                End If
                            Next

                        Else
                            For Each row As DataGridViewRow In dgvSearchFields.Rows
                                If Not row.IsNewRow Then
                                    Dim itemID As String = row.Cells("Item ID").Value.ToString()
                                    Dim quantity As Decimal = Decimal.Parse(row.Cells("Quantity").Value.ToString())
                                    Dim AccountName As String = row.Cells("Account").Value.ToString()
                                    Dim AccountCode As String = row.Cells("Account Code").Value.ToString()
                                    Dim chargeAccountID As String = funGetID("Name", "[Chart of Accounts]", AccountName, "[Account Code]", AccountCode, transaction)
                                    If chargeAccountID = "-1" Then
                                        chargeAccountID = row.Cells("Charge ACcount ID").Value.ToString()
                                    End If
                                    Dim unitID As String = row.Cells("Item Unit ID").Value.ToString()
                                    Dim unitPrice As Decimal = Decimal.Parse(row.Cells("Price").Value.ToString())
                                    Dim taxID As String = row.Cells("TAX Code ID").Value.ToString()
                                    Dim taxName As String = row.Cells("Tax Name").Value.ToString()
                                    Dim taxRate As Decimal = Decimal.Parse(row.Cells("Tax Rate").Value.ToString())
                                    Dim taxEx As Decimal = Decimal.Parse(row.Cells("Sub-Total Vat Ex").Value.ToString())
                                    Dim taxInc As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                                    Dim credit As Decimal = Decimal.Parse(row.Cells("Credit").Value.ToString())
                                    Dim debit As Decimal = Decimal.Parse(row.Cells("Debit").Value.ToString())
                                    Dim vatTotal As Decimal = Decimal.Parse(row.Cells("Vat-Total").Value.ToString())
                                    Dim EWT As Decimal = Decimal.Parse(row.Cells("EWT").Value.ToString())
                                    Dim withheldAmount As Decimal = Decimal.Parse(row.Cells("Withheld Amount").Value.ToString())
                                    Dim subtotals As Decimal = Decimal.Parse(row.Cells("Sub-Total").Value.ToString())
                                    Dim ewtRate As Decimal = Decimal.Parse(row.Cells("EWT Rate").Value.ToString())
                                    Dim Retention As Decimal = Decimal.Parse(row.Cells("Retention").Value.ToString())
                                    Dim RetentionRate As Decimal = Decimal.Parse(row.Cells("Retention Rate").Value.ToString())
                                    Dim Discounts As Decimal = Decimal.Parse(row.Cells("Discounts").Value.ToString())
                                    Dim subtotaltaxincluded As Decimal = Decimal.Parse(row.Cells("Discounted").Value.ToString())
                                    Dim DiscountRate As Decimal = Decimal.Parse(row.Cells("Discount Rate").Value.ToString())
                                    Dim AmountDue As Decimal = Decimal.Parse(row.Cells("Amount Due").Value.ToString())
                                    Dim PriceEx As Decimal = Decimal.Parse(row.Cells("Price Vat Exclusive").Value.ToString())
                                    Dim remarks As String = row.Cells("Remarks").Value.ToString()
                                    Dim fpp As String = row.Cells("FPP").Value.ToString()
                                    Dim invoice As String = row.Cells("Invoice Number").Value.ToString()
                                    Dim normalBalance As String = row.Cells("Normal Balance").Value.ToString()

                                    Dim transactionItemsInsertCommand As String = "INSERT INTO [Transaction Items] ([UniqueID], [Link ID], [Item ID], [Charge Account ID], " &
            "[Quantity], [Item Unit ID], [Price], [TAX Code ID], [Tax Name], [Tax Rate], [Sub-Total Vat Ex], " &
            "[Active], [Created By], [Created Date], [Credit], [Debit], [Vat-Total], [EWT], [Withheld Amount], [Sub-Total], " &
            "[EWT Rate], [Retention], [Retention Rate], [Discounts], [Discount Rate], [Amount Due], [Price Vat Exclusive], [Remarks], [FPP], [Discounted], [Invoice Number], [Normal Balance]) " &
            "VALUES (@UniqueID, @LinkID, @ItemID, @ChargeAccountID, @Quantity, @ItemUnitID, @UnitPrice, @TaxCodeID, @TaxName, " &
            "@TaxRate, @TaxEx, 1, @CreatedBy, GETDATE(), @Credit, @Debit, @vatTotal, @EWT, @WithheldAmount, @SubTotal, @EWTRate, @Retention, @RetentionRate, " &
            "@Discounts, @DiscountRate, @AmountDue, @PriceEx, @Remarks, @FPP, @Discounted, @InvoiceNumber, @normalBalance)"

                                    Dim transactionItemsParameters As SqlParameter() = {
                New SqlParameter("@UniqueID", UniqueID),
                New SqlParameter("@LinkID", refID),
                New SqlParameter("@ItemID", itemID),
                New SqlParameter("@ChargeAccountID", chargeAccountID),
                New SqlParameter("@Quantity", quantity),
                New SqlParameter("@ItemUnitID", unitID),
                New SqlParameter("@UnitPrice", unitPrice),
                New SqlParameter("@TaxCodeID", taxID),
                New SqlParameter("@TaxName", taxName),
                New SqlParameter("@TaxRate", taxRate),
                New SqlParameter("@TaxEx", taxEx),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@Credit", credit),
                New SqlParameter("@Debit", debit),
                New SqlParameter("@vatTotal", vatTotal),
                New SqlParameter("@EWT", EWT),
                New SqlParameter("@WithheldAmount", withheldAmount),
                New SqlParameter("@SubTotal", subtotals),
                New SqlParameter("@EWTRate", ewtRate),
                New SqlParameter("@Retention", Retention),
                New SqlParameter("@RetentionRate", RetentionRate),
                New SqlParameter("@Discounts", Discounts),
                New SqlParameter("@DiscountRate", DiscountRate),
                New SqlParameter("@AmountDue", AmountDue),
                New SqlParameter("@PriceEx", PriceEx),
                New SqlParameter("@Remarks", remarks),
                New SqlParameter("@FPP", fpp),
                New SqlParameter("@Discounted", subtotaltaxincluded),
                New SqlParameter("@InvoiceNumber", txtNumber.Text),
                New SqlParameter("@normalBalance", normalBalance)
            }


                                    transactionLog.AppendLine("Insert Into " & "Transaction Items")
                                    For Each param As SqlParameter In transactionItemsParameters
                                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                    Next
                                    If Not funExecuteNoneQueryTransaction(transactionItemsInsertCommand, transactionItemsParameters, transaction) Then
                                        Throw New Exception("Failed to insert into [Transaction Items] table.")
                                    End If
                                End If
                            Next

                        End If



                    End If



                End If

                Dim deleteContraAccountsCommand As String = "DELETE FROM [Contra Account] WHERE [Link ID] = @LinkID"
                Dim deleteContraAccountsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                funExecuteNoneQueryTransaction(deleteContraAccountsCommand, deleteContraAccountsParameters, transaction)
                For Each contraRow As DataRow In dtContra.Rows
                    Dim contra As String = contraRow("ID").ToString
                    Dim nbal As String = contraRow("Normal Balance").ToString()
                    Dim amount As Decimal = Decimal.Parse(contraRow("Amount").ToString())

                    Dim attachmentInsertCommand As String = "INSERT INTO [Contra Account] ([Link ID], [Contra Account ID], [Normal Balance], [Amount]) " &
                                                            "VALUES (@LinkID, @ContraAcc, @NBalance, @Amount)"

                    Dim attachmentParameters As SqlParameter() = {
                        New SqlParameter("@LinkID", refID),
                        New SqlParameter("@ContraAcc", contra),
                        New SqlParameter("@NBalance", nbal),
                        New SqlParameter("@Amount", amount)
                    }
                    transactionLog.AppendLine("Executing insert attachment " & "Contra Account")
                    For Each param As SqlParameter In attachmentParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                        Throw New Exception("Failed to insert into Contra Account table.")
                    End If
                Next

                If varStatus.StartsWith("Posted") Then

                    Dim deleteTransactionGeneralLedgerCommand As String = "DELETE FROM [General Ledger] WHERE [Link ID] = @LinkID"
                    Dim deleteTransactionGeneralLedgerParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                    funExecuteNoneQueryTransaction(deleteTransactionGeneralLedgerCommand, deleteTransactionGeneralLedgerParameters, transaction)


                    For Each GeneralledgerRow As DataRow In dtGeneralLedgerDV.Rows
                        Dim glLinkID As String = GeneralledgerRow("Link ID").ToString()
                        Dim glFundID As String = GeneralledgerRow("Fund ID").ToString()
                        Dim glFundName As String = GeneralledgerRow("Fund Name").ToString()
                        Dim glItemName As String = GeneralledgerRow("Ledger Item").ToString()
                        Dim glAccountName As String = GeneralledgerRow("Account Name").ToString()
                        Dim glAccountCode As String = GeneralledgerRow("Account Code").ToString()
                        Dim glDebit As Decimal = GeneralledgerRow("Debit").ToString()
                        Dim glCredit As Decimal = GeneralledgerRow("Credit").ToString()

                        Dim insertGeneralLedgerCommand As String = "INSERT INTO [General Ledger] ([Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name]) " &
                                               "VALUES (@LinkID, @FundID, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocumentTypeName)"

                        Dim insertGeneralLedgerParameters As SqlParameter() = {
        New SqlParameter("@LinkID", glLinkID),
        New SqlParameter("@FundID", glFundID),
        New SqlParameter("@FundName", glFundName),
        New SqlParameter("@LedgerItem", glItemName),
        New SqlParameter("@AccountName", glAccountName),
        New SqlParameter("@AccountCode", glAccountCode),
        New SqlParameter("@Debit", glDebit),
        New SqlParameter("@Credit", glCredit),
        New SqlParameter("@CreatedBy", strUser),
        New SqlParameter("@DocumentTypeName", "")
    }
                        transactionLog.AppendLine("Insert Into [General Ledger]  " & "General Ledger")
                        For Each param As SqlParameter In insertGeneralLedgerParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(insertGeneralLedgerCommand, insertGeneralLedgerParameters, transaction) Then
                            Throw New Exception("Error Critical: General Ledger Error Screenshot then Contact Support Provider")
                        End If
                    Next


                End If

                Dim deleteTransactionAttachmentsCommand As String = "DELETE FROM [Attachment] WHERE [Link ID] = @LinkID"
                Dim deleteTransactionAttachmentsParameters As SqlParameter() = {New SqlParameter("@LinkID", refID)}

                funExecuteNoneQueryTransaction(deleteTransactionAttachmentsCommand, deleteTransactionAttachmentsParameters, transaction)
                For Each attachmentRow As DataRow In dtAttachmentsDV.Rows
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
                    transactionLog.AppendLine("Executing insert attachment " & "Attachment")
                    For Each param As SqlParameter In attachmentParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                        Throw New Exception("Failed to insert into Attachment table.")
                    End If












                Next

                tempLinkID = refID

                ' Commit the transaction
                transaction.Commit()
                connectionSQL.Close()
                funAuditTrailPlus("Disbursement Voucher", "sorted in script", transactionLog.ToString(), "")
                subFormLoad()
                MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ToolStripSplitButton1.Visible = False
                ToolStripSplitButton2.Visible = False


            End If
        Catch ex As Exception
            ' Rollback the transaction in case of error
            If transaction IsNot Nothing Then
                transaction.Rollback()
            End If
            MessageBox.Show("An error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the connection
            If connectionSQL.State = ConnectionState.Open Then
                connectionSQL.Close()
            End If

            If tempLinkID <> "" Then
                For Each row As DataGridViewRow In dgList.Rows
                    If Not row.IsNewRow AndAlso row.Cells("Link ID").Value IsNot Nothing Then
                        If Convert.ToString(row.Cells("Link ID").Value) = tempLinkID.ToString() Then
                            dgList.ClearSelection()
                            row.Selected = True
                            dgList.CurrentCell = row.Cells(7)
                            boolDataGridViewCellClick = True
                            dgList_CellContentClick(dgList, New DataGridViewCellEventArgs(dgList.CurrentCell.ColumnIndex, row.Index))
                            dgList_CurrentCellChanged(dgList, EventArgs.Empty)


                            If varStatus = "Requested" Then
                                updateToTempGL(dgList)
                            Else
                                updateToGL(dgList)
                            End If

                            tempLinkID = ""
                            Exit For
                        End If
                    End If
                Next
            End If

            Cursor = Cursors.Default
            Me.Enabled = True
        End Try

    End Sub
    Private Sub dgItemList_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles dgvSearchFields.RowsAdded

        txtTotal.Text = CalculateTotal().ToString("N2")
    End Sub
    'Private Sub dgItemList_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles dgvSearchFields.RowsRemoved
    '    computeTaxes()
    '    txtTotal.Text = CalculateTotal()
    'End Sub
    Private Function CalculateTotal() As Decimal
        Dim Total As Decimal = 0
        Dim totalTaxableAmount As Decimal = 0
        Dim totalAmount As Decimal = 0
        Dim amountdue As Decimal = 0
        Dim sum As Decimal = 0
        Dim ewt As Decimal = 0
        Dim retent As Decimal = 0
        Dim wtx As Decimal = 0
        Dim discount As Decimal = 0
        Dim vat As Decimal = 0
        Dim AmountTotal As Decimal = 0
        Dim vatExempt As Decimal = 0
        Try
            ' Calculate total from dtItemList
            For Each row As DataRow In dtItemList.Rows
                If row.RowState <> DataRowState.Deleted Then
                    Dim SubTotal As Decimal = Convert.ToDecimal(row("Sub-Total"))
                    Total += SubTotal
                End If

            Next
            For Each row As DataGridViewRow In dgvSearchFields.Rows

                If Not IsDBNull(row.Cells("Amount Due").Value) AndAlso row.Cells("Amount Due").Value IsNot Nothing Then

                    AmountTotal += Convert.ToDecimal(row.Cells("Amount Due").Value)
                End If
                If Not IsDBNull(row.Cells("Sub-Total").Value) AndAlso row.Cells("Sub-Total").Value IsNot Nothing Then
                    ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                    sum += Convert.ToDecimal(row.Cells("Sub-Total").Value)
                End If
                If Not IsDBNull(row.Cells("EWT").Value) AndAlso row.Cells("EWT").Value IsNot Nothing Then
                    ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                    ewt += Convert.ToDecimal(row.Cells("EWT").Value)
                End If
                If Not IsDBNull(row.Cells("Retention").Value) AndAlso row.Cells("Retention").Value IsNot Nothing Then
                    retent += Convert.ToDecimal(row.Cells("Retention").Value)
                End If
                If Not IsDBNull(row.Cells("Withheld Amount").Value) AndAlso row.Cells("Withheld Amount").Value IsNot Nothing Then
                    ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                    wtx += Convert.ToDecimal(row.Cells("Withheld Amount").Value)
                End If
                If Not IsDBNull(row.Cells("Discounts").Value) AndAlso row.Cells("Discounts").Value IsNot Nothing Then
                    ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                    discount += Convert.ToDecimal(row.Cells("Discounts").Value)
                End If
                If Not IsDBNull(row.Cells("Vat-Total").Value) AndAlso row.Cells("Vat-Total").Value IsNot Nothing Then
                    ' Add the value to the sum (assumes the "Sub-Total" column contains numeric values)
                    vat += Convert.ToDecimal(row.Cells("Vat-Total").Value)
                End If
                If Not IsDBNull(row.Cells("Vat Exempt").Value) AndAlso Convert.ToBoolean(row.Cells("Vat Exempt").Value) = True Then
                    If Not IsDBNull(row.Cells("Vat Exempt Value").Value) AndAlso row.Cells("Vat Exempt Value").Value IsNot Nothing Then
                        vatExempt += (Convert.ToDecimal(row.Cells("Vat Exempt Value").Value) / 1.12D) * 0.01D
                    End If
                End If

            Next

            ' Calculate totals from dgTaxList
            For Each dgRow As DataRow In dtAccumulated.Rows
                If dgRow.RowState <> DataRowState.Deleted Then
                    'Dim SubTotalExclusive As Decimal = Convert.ToDecimal(dgRow("Total Vat Exclusive"))
                    'totalTaxableAmount += SubTotalExclusive

                    Dim SubTotalInclusive As Decimal = Convert.ToDecimal(dgRow("Total Withheld Amount"))
                    totalAmount += SubTotalInclusive
                End If
            Next

            ' Update text boxes with the calculated totals
            'txtTotalTaxableAmount.Text = totalTaxableAmount.ToString("N2")

            VatExemptTotal = vatExempt
            EWTtotal = ewt
            RetentionTotal = retent
            wtxTotal = wtx
            discountTotal = discount
            vatTotal = vat
            txtTotalAmount.Text = totalAmount.ToString("N2")
            amountdue = Total + totalAmount
        Catch ex As Exception
            ' Handle exceptions as needed
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try

        Return AmountTotal
    End Function
    Private Sub txtAmountPaid_TextChanged(sender As Object, e As EventArgs) Handles txtTotal.TextChanged
        ConvertAmountToWords()
    End Sub
    Private Sub ConvertAmountToWords()
        Dim amountPaid As Decimal
        If Decimal.TryParse(txtTotal.Text, amountPaid) Then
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
        Else
            words &= " PESOS"
        End If



        words &= " ONLY"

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
                words &= " "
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

    Private Sub subComboBoxLoadforDocument(ByVal strDatabasePrefix As String, ByVal strDatabaseCurrentNumber As String, ByVal strDatabaseSuffix As String, ByVal ID As String, ByVal txtDisplay As TextBox)
        Try
            ' Construct the SQL query with proper formatting
            strSQL = "SELECT [" & strDatabasePrefix & "], [" & strDatabaseCurrentNumber & "], [" & strDatabaseSuffix & "] " &
                 "FROM [Document Type] WHERE Active = 1 And ID = '" & ID & "'"

            ' Execute the query and get the DataTable
            dt = funExecuteQuery(strSQL)

            ' Check if the DataTable has any rows
            If dt.Rows.Count > 0 Then
                ' Access the first row
                Dim row As DataRow = dt.Rows(0)

                ' Extract values from the columns
                Dim currentnumber As Integer = Integer.Parse(row(strDatabaseCurrentNumber).ToString()) + 1

                doccurrentNumber = currentnumber

                ' Get the current year and month
                Dim currentDay As String = DateTime.Now.Day.ToString()
                Dim currentMonth As String = DateTime.Now.Month.ToString("D2") ' Format as two digits

                ' Concatenate the string with year, month, and current number
                Dim uneditablePart As String = $"{currentDay}-{currentMonth}-{currentnumber}-{userDepartmentCode}"

                txtDisplay.Text = uneditablePart

            Else
                ' Handle case where no rows are returned
                txtDisplay.Text = "No data found"
            End If
        Catch ex As Exception
            ' Log or display the exception message
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
    End Sub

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
LOWER(b.[Name]) LIKE '%Disbursement Voucher%' And a.[Version] = " & varTransactionApprovalVersion & ""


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
                              "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Disbursement Voucher%'"
        Using cmd As New SqlCommand(query, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt32(0)
                Else
                    Throw New Exception("Approval Error: Please verify if an approval for 'Disbursement Voucher' exists. If none, please add the necessary approval. If the issue persists, contact your system administrator or support provider.")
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
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Disbursement Voucher%' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion "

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
        Dim reasonForRejection As String = String.Empty
        Dim transactionLog As New StringBuilder()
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
                                  "[Status] = @Status, " &
                                  "[Approval Progress] = @ApprovalProgress " &
                                  "WHERE [ID] = @ID"

                    Dim apArUpdateParameters As SqlParameter() = {
    New SqlParameter("@Status", "Rejected"),
    New SqlParameter("@ApprovalProgress", 0),
    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
}
                    transactionLog.AppendLine("UPDATE " & "Transaction Table")
                    For Each param As SqlParameter In apArUpdateParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                        Throw New Exception("Failed to update [Transaction Table] table.")
                    End If


                    If txtObligationNumber.Text = "Standalone" Then

                    Else
                        Dim obligationStatusCommand As String = "Update [Transaction Table] Set [Status] = @currentnumber Where [Invoice Number] = @name AND [Status] LIKE '%Posted%'"
                        Dim obligationStatusParameter As SqlParameter() = {
                        New SqlParameter("@Name", txtObligationNumber.Text),
                        New SqlParameter("@currentnumber", "Posted")
                        }
                        transactionLog.AppendLine("Update Status for posting " & "Transaction Table")
                        For Each param As SqlParameter In obligationStatusParameter
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(obligationStatusCommand, obligationStatusParameter, transaction) Then
                            Throw New Exception("Failed")
                        End If
                    End If



                    Dim approvalAuditCommand As String = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Rejection Date],[Remarks],[Created By],[Created Date], [Approval Version], [Position or Employee], [Position or Employee ID]) " &
                                   "VALUES (@LinkID, @InvoiceLink, GETDATE(), @Remarks, @CreatedBy, GETDATE(), @ApprovalVersion, @PositionEmployee, @PositionEmployeeID)"

                    Dim approvalAuditParameters As SqlParameter() = {
                New SqlParameter("@LinkID", varApprovalLink),
              New SqlParameter("@InvoiceLink", varLinkID),
                New SqlParameter("@Remarks", reasonForRejection),
                New SqlParameter("@CreatedBy", strUser),
                New SqlParameter("@ApprovalVersion", varTransactionApprovalVersion),
    New SqlParameter("@PositionEmployee", "Employee"),
    New SqlParameter("@PositionEmployeeID", userEmployeeID)
            }
                    transactionLog.AppendLine("INSERT INTO " & "Approval Audit")
                    For Each param As SqlParameter In approvalAuditParameters
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next
                    If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                        Throw New Exception("Failed to update [Approval Audit] table.")
                    End If

                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    funAuditTrailPlus("Disbursement Voucher", "sorted in script", transactionLog.ToString(), "")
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
        numberofApproverperSequence = (funNumberofApproverperSequence(varApprovalLink) - 1) - funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID)
        Dim transactionLog As New StringBuilder()
        If dgvSearchFields.CurrentCell Is Nothing Then
            MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Are you sure you want to Approve this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            connectionSQL.Open()

            Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()



            Dim fundCode As String = ""



            Dim currentYYMM As String = DateTime.Now.ToString("yyyyMM")
            Dim currentNumber As String = funGetCurrentNumber(transaction)


            Dim newInvoiceNumber As String = String.Format("{0}-{1}-{2}", fundCodes, currentYYMM, currentNumber)


            'leganes Format

            'Dim currentYYMM As String = DateTime.Now.ToString("yy-MM")
            'Dim currentNumber As String = funGetCurrentNumber(transaction)


            'Dim newInvoiceNumber As String = String.Format("{0}-{1}", currentYYMM, currentNumber)
            Dim postingDate As DateTime = DateTime.Now

            Try
                Dim apArUpdateCommand As String
                Dim approvalAuditCommand As String
                Dim obligationStatusCommand As String
                If btnApprove.Text = "Post" Then 'edited to approve reedit to post later






                    Dim inputForm As New frmPostingPeriod()
                    If inputForm.ShowDialog() = DialogResult.OK Then
                        postingDate = inputForm.PostingDateValue



                        If RBCheck.Checked Then
                            apArUpdateCommand = "UPDATE [Transaction Table] SET [Posting Date] = @postingDate, " &
                        "[Approval Progress] = @ApprovalProgress, Status = 'Posted, Cheque Pending' " &
                        "WHERE ID = @ID"
                            obligationStatusCommand = "Update [Transaction Table] Set [Status] = 'Posted, Disbursement Posted, Cheque Pending' Where [Invoice Number] = @name AND [Invoice Number] <> '-' AND Status Like '%Posted%'"
                        Else

                            apArUpdateCommand = "UPDATE [Transaction Table] SET [Posting Date] = @postingDate, " &
                        "[Approval Progress] = @ApprovalProgress, Status = 'Posted' " &
                        "WHERE ID = @ID"
                            If txtObligationNumber.Text = "Standalone" Then
                            Else
                                obligationStatusCommand = "Update [Transaction Table] Set [Status] = 'Posted, Disbursement Posted' Where [Invoice Number] = @name AND [Invoice Number] <> '-' AND Status Like '%Posted%'"
                            End If

                        End If
                        If dtGeneralLedgerDV.Rows.Count = 0 Then
                            Throw New Exception("No data found in the General Ledger. Please select a row, verify that the ledger is populated, and try again.")
                        End If
                        Dim obligationStatusParameter As SqlParameter() = {
                    New SqlParameter("@Name", txtObligationNumber.Text)
                    }
                        transactionLog.AppendLine("Update Status for posting " & "Transaction Table")
                        For Each param As SqlParameter In obligationStatusParameter
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If txtObligationNumber.Text = "Standalone" Then
                        Else
                            If Not funExecuteNoneQueryTransaction(obligationStatusCommand, obligationStatusParameter, transaction) Then
                                Throw New Exception("Failed")
                            End If
                        End If

                        If fundCodes = "200" Or fundCodes = "300" Or fundCodes = "101" Then





                        Else
                            If txtObligationNumber.Text = "Standalone" Then
                            Else

                                'get the charge account values here
                                Dim chargeAccountSums As New Dictionary(Of String, Decimal)
                                Dim chargeAccountNameMap As New Dictionary(Of String, String)
                                ' Get the summation of Sub tota per charge account
                                For Each ledgerRow As DataRow In dtItemList.Rows
                                    Dim chargeAccountName As String = ledgerRow("Charge Account").ToString()
                                    Dim Debit As Decimal = Decimal.Parse(ledgerRow("Debit").ToString())
                                    Dim Credit As Decimal = Decimal.Parse(ledgerRow("Credit").ToString())
                                    Dim chargeAccountIDs As String
                                    Dim subTotal As Decimal

                                    ' Get charge account ID if account name is not "Due to BIR"
                                    chargeAccountIDs = ledgerRow("Charge Account ID").ToString()

                                    ' Calculate the sub-total based on debit or credit
                                    If Debit > 0 Then
                                        subTotal = Debit
                                    ElseIf Credit > 0 Then
                                        subTotal = Credit * -1
                                    End If

                                    ' Add the Sub-Total to the corresponding Charge Account ID sum
                                    If chargeAccountSums.ContainsKey(chargeAccountIDs) Then
                                        chargeAccountSums(chargeAccountIDs) += subTotal
                                    Else
                                        chargeAccountSums.Add(chargeAccountIDs, subTotal)
                                        chargeAccountNameMap.Add(chargeAccountIDs, chargeAccountName)
                                    End If
                                Next

                                For Each budgetReleaseID As String In chargeAccountSums.Keys

                                Next
                                'add general ledger codes here
                                'Update encumbrance here
                                '                        For Each chargeAccountID As String In chargeAccountSums.Keys
                                '                            If getTotalBudgetAllotmentBalance(transaction, chargeAccountID) < chargeAccountSums(chargeAccountID) Then
                                '                                'Throw exception here then add message that the release budget is insufficient for the item cost
                                '                                Throw New Exception("Failed to update the Budget table for : " & chargeAccountNameMap(chargeAccountID) & ". Insufficient Allotment Balance.")
                                '                            End If


                                '                            'Update encumbrance: deduct the incurred cost of item minus tax to encumbrance
                                '                            Dim currentEncumbrance As Decimal = getTotalBudgetEncumbrance(transaction, chargeAccountID)
                                '                            Dim updatedEncumbrance As Decimal = currentEncumbrance - chargeAccountSums(chargeAccountID)
                                '                            Dim budgetUpdateCommandEncumbrance As String = "UPDATE [Budget] SET [Encumbrance] = @Encumbrance WHERE [ID] = @ID"

                                '                            Dim transactionBudgetParametersEncumbrance As SqlParameter() = {
                                '    New SqlParameter("@ID", chargeAccountID),
                                '    New SqlParameter("@Encumbrance", updatedEncumbrance)
                                '}
                                '                            transactionLog.AppendLine("Update the encumbrance " & "Budget")
                                '                            For Each param As SqlParameter In transactionBudgetParametersEncumbrance
                                '                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                '                            Next
                                '                            'Execute the encumbrance update
                                '                            If Not funExecuteNoneQueryTransaction(budgetUpdateCommandEncumbrance, transactionBudgetParametersEncumbrance, transaction) Then
                                '                                Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                                '                            End If

                                '                            'Update Release: Deduct the incurred cost of the item minus tax to Released
                                '                            Dim updatedReleased As Decimal = getTotalBudgetAllotmentBalance(transaction, chargeAccountID) - chargeAccountSums(chargeAccountID)
                                '                            Dim updateCommandReleased As String = "UPDATE [Budget] SET [Charged Allotment] = @AllotmentBalance WHERE [ID] = @ID"

                                '                            Dim transactionupdateParametersReleased As SqlParameter() = {
                                '    New SqlParameter("@ID", chargeAccountID),
                                '    New SqlParameter("@AllotmentBalance", updatedReleased)
                                '}
                                '                            'Execute the Release update
                                '                            transactionLog.AppendLine("Update the Allotment Balance  " & "Budget")
                                '                            For Each param As SqlParameter In transactionupdateParametersReleased
                                '                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                '                            Next

                                '                            If Not funExecuteNoneQueryTransaction(updateCommandReleased, transactionupdateParametersReleased, transaction) Then
                                '                                Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                                '                            End If

                                '                            'update Charges: Add the incurred cost of the item minus tax to Charges
                                '                            Dim updatedCharges As Decimal = getTotalBudgetCharges(transaction, chargeAccountID) + chargeAccountSums(chargeAccountID)
                                '                            Dim updateCommandCharges As String = "Update Budget SET Charges = @Charges WHERE ID = @ID"
                                '                            Dim transactionupdateParametersCharges As SqlParameter() = {
                                '                        New SqlParameter("@ID", chargeAccountID),
                                '                        New SqlParameter("@Charges", updatedCharges)
                                '                        }
                                '                            transactionLog.AppendLine("Update the Charges Balance  " & "Budget")
                                '                            For Each param As SqlParameter In transactionupdateParametersCharges
                                '                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                                '                            Next
                                '                            'Execute the Charges update
                                '                            If Not funExecuteNoneQueryTransaction(updateCommandCharges, transactionupdateParametersCharges, transaction) Then
                                '                                Throw New Exception("Failed to update the Budget table for Charge Account ID: " & chargeAccountID)
                                '                            End If
                                '                        Next
                            End If
                        End If


                        For Each GeneralledgerRow As DataRow In dtGeneralLedgerDV.Rows
                            Dim glLinkID As String = GeneralledgerRow("Link ID").ToString()
                            Dim glFundID As String = GeneralledgerRow("Fund ID").ToString()
                            Dim glFundName As String = GeneralledgerRow("Fund Name").ToString()
                            Dim glItemName As String = GeneralledgerRow("Ledger Item").ToString()
                            Dim glAccountName As String = GeneralledgerRow("Account Name").ToString()
                            Dim glAccountCode As String = GeneralledgerRow("Account Code").ToString()
                            Dim glDebit As Decimal = GeneralledgerRow("Debit").ToString()
                            Dim glCredit As Decimal = GeneralledgerRow("Credit").ToString()

                            Dim insertGeneralLedgerCommand As String = "INSERT INTO [General Ledger] ([Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name], [Posting Period]) " &
                                               "VALUES (@LinkID, @FundID, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocumentTypeName, @postingPeriod)"

                            Dim insertGeneralLedgerParameters As SqlParameter() = {
        New SqlParameter("@LinkID", glLinkID),
        New SqlParameter("@FundID", glFundID),
        New SqlParameter("@FundName", glFundName),
        New SqlParameter("@LedgerItem", glItemName),
        New SqlParameter("@AccountName", glAccountName),
        New SqlParameter("@AccountCode", glAccountCode),
        New SqlParameter("@Debit", glDebit),
        New SqlParameter("@Credit", glCredit),
        New SqlParameter("@CreatedBy", strUser),
        New SqlParameter("@DocumentTypeName", ""),
    New SqlParameter("@postingPeriod", postingDate)
    }
                            transactionLog.AppendLine("Insert Into [General Ledger]  " & "General Ledger")
                            For Each param As SqlParameter In insertGeneralLedgerParameters
                                transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                            Next
                            If Not funExecuteNoneQueryTransaction(insertGeneralLedgerCommand, insertGeneralLedgerParameters, transaction) Then
                                Throw New Exception("Error Critical: General Ledger Error Screenshot then Contact Support Provider")
                            End If
                        Next

                    Else
                        Exit Sub
                    End If


                ElseIf btnApprove.Text = "Approve" Then
                    If numberofApproverperSequence = 0 Then

                    Else

                    End If

                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                    "[Approval Progress] = @ApprovalProgress " &
                                    "WHERE [ID] = @ID"
                End If

                Dim apArUpdateParameters As SqlParameter() = {
                    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                    New SqlParameter("@ApprovalProgress", approvalProgress),
                    New SqlParameter("@InvoiceNumber", newInvoiceNumber),
                    New SqlParameter("@postingDate", postingDate)
                }
                transactionLog.AppendLine("UPDATE [Transaction Table]  " & "Transaction Table")
                For Each param As SqlParameter In apArUpdateParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next

                If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                    Throw New Exception("Failed to update [Transaction Table] table.")
                End If






                Dim docuTransItemsCommand As String = "Update [Transaction Items] Set [Invoice Number] = @invoiceNumber Where [Link ID] = @linkID "
                Dim docuTransItemsParameters As SqlParameter() = {
                    New SqlParameter("@linkID", dgList.Item("Link ID", dgList.CurrentRow.Index).Value),
                    New SqlParameter("@invoiceNumber", newInvoiceNumber)
                    }
                If Not funExecuteNoneQueryTransaction(docuTransItemsCommand, docuTransItemsParameters, transaction) Then
                    Throw New Exception("Failed")
                End If


                approvalAuditCommand = "INSERT INTO [Approval Audit] ([Link ID], [Invoice Link], [Position or Employee], [Position or Employee ID], " &
                       "[Sequence Order], [Approval Order], [Approval Date], [Rejection Date], [Remarks], [Created By], [Created Date], [Approval Version]) " &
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
                transactionLog.AppendLine("INSERT INTO  " & "Approval Audit")
                For Each param As SqlParameter In approvalAuditParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                    Throw New Exception("Failed to update [Approval Audit] table.")
                End If

                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()
                funAuditTrailPlus("Disbursement Voucher", "sorted in script", transactionLog.ToString(), "")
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

    Private Function getTotalBudgetEncumbrance(transaction As SqlTransaction, ID As String) As Decimal
        Dim strBudget As String = "Select [Encumbrance] From Budget Where Active = 1 AND ID = " & ID & " "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Supplemental Budget : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Function getTotalBudgetAllotmentBalance(transaction As SqlTransaction, ID As String) As Decimal
        Dim strBudget As String = "Select [Charged Allotment] From Budget Where Active = 1 AND ID = " & ID & " AND [Department ID] = '" & varDept & "' And Active = 1 "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    If Not IsDBNull(reader(0)) Then
                        Return reader.GetDecimal(0)
                    Else
                        Throw New Exception("Error: Allotment Balance has not been set up. Please review the budget details.")
                    End If
                Else
                    Throw New Exception("Error: Unable to fetch live Release Budget. Contact your service provider.")
                End If
            End Using
        End Using
    End Function

    Private Function getTotalBudgetCharges(transaction As SqlTransaction, ID As String) As Decimal
        Dim strBudget As String = "Select [Charges] From Budget Where Active = 1 AND ID = " & ID & " AND [Department ID] = '" & varDept & "' And Active = 1 "
        Using cmd As New SqlCommand(strBudget, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetDecimal(0)
                Else
                    Throw New Exception("Error: Fetching live Release Budget : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Private Function getBudgetID(transaction As SqlTransaction, accountName As String) As Long
        Dim strBudgetID As String = "Select ID from Budget Where Name = '" & accountName & "' AND [Department ID] = '" & varDept & "' And Active = 1 "
        Using cmd As New SqlCommand(strBudgetID, transaction.Connection, transaction)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Return reader.GetInt64(0)
                Else
                    Throw New Exception("Error: Fetching live Supplemental Budget : Contact Service Provider ")
                End If
            End Using
        End Using
    End Function
    Public Sub subTriggerButtonPrint(dgv As DataGridView)
        updateToGL(dgList)

        If dgv.SelectedRows.Count > 0 Then
            ' Get the selected row
            Dim selectedRow As DataGridViewRow = dgv.SelectedRows(0)
            ' Get the value from the "Name" column
            PrintThe = selectedRow.Cells("Link ID").Value.ToString()

            ' Display the value in a message box or use it as needed
        Else
            MessageBox.Show("Please select a row first.")
        End If


        If txtResp.Text.ToLower().Contains("sangguniang bayan") Then
            Dim strStoredProcedure() As String = {"SP_DisbursementVoucher"}
            Dim strSqlParameter() As String = {"@param"}
            Dim strDataType() As String = {"NVarChar"}
            Dim strDataValue() As String = {PrintThe}
            Dim strReport() As String = {"Disbursement_Voucher_SB.rpt "}
            subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmDisbursementVoucher ")
        Else
            Dim strStoredProcedure() As String = {"SP_DisbursementVoucher"}
            Dim strSqlParameter() As String = {"@param"}
            Dim strDataType() As String = {"NVarChar"}
            Dim strDataValue() As String = {PrintThe}
            Dim strReport() As String = {"Disbursement_Voucher.rpt "}
            subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmDisbursementVoucher ")
        End If



    End Sub
    Public Sub subTriggerButtonPreview(dgv As DataGridView)

        updateToTempGL(dgList)

        If dgv.SelectedRows.Count > 0 Then
            ' Get the selected row
            Dim selectedRow As DataGridViewRow = dgv.SelectedRows(0)
            ' Get the value from the "Name" column
            PrintThe = selectedRow.Cells("Link ID").Value.ToString()

            ' Display the value in a me ssage box or use it as needed
        Else
            MessageBox.Show("Please select a row first.")
        End If

        If txtResp.Text.ToLower().Contains("sangguniang bayan") Then
            Dim strStoredProcedure() As String = {"SP_DisbursementVoucherPreview"}
            Dim strSqlParameter() As String = {"@param"}
            Dim strDataType() As String = {"NVarChar"}
            Dim strDataValue() As String = {PrintThe}
            Dim strReport() As String = {"Disbursement_Voucher_SB.rpt "}
            subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmDisbursementVoucher ")
        Else
            Dim strStoredProcedure() As String = {"SP_DisbursementVoucherPreview"}
            Dim strSqlParameter() As String = {"@param"}
            Dim strDataType() As String = {"NVarChar"}
            Dim strDataValue() As String = {PrintThe}
            Dim strReport() As String = {"Disbursement_Voucher.rpt "}
            subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmDisbursementVoucher ")
        End If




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



    Private Sub saveToTempGL()
        Dim transactionLog As New StringBuilder()
        connectionSQL.Open()
        Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

        Try
            For Each GeneralledgerRow As DataRow In dtGeneralLedgerDV.Rows
                Dim glLinkID As String = GeneralledgerRow("Link ID").ToString()
                Dim glFundID As String = GeneralledgerRow("Fund ID").ToString()
                Dim glFundName As String = GeneralledgerRow("Fund Name").ToString()
                Dim glItemName As String = GeneralledgerRow("Ledger Item").ToString()
                Dim glAccountName As String = GeneralledgerRow("Account Name").ToString()
                Dim glAccountCode As String = GeneralledgerRow("Account Code").ToString()
                Dim glDebit As Decimal = GeneralledgerRow("Debit").ToString()
                Dim glCredit As Decimal = GeneralledgerRow("Credit").ToString()

                Dim insertGeneralLedgerCommand As String = "INSERT INTO [General Ledger Temp] ([Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name], [Posting Period]) " &
                                   "VALUES (@LinkID, @FundID, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocumentTypeName, @postingPeriod)"

                Dim insertGeneralLedgerParameters As SqlParameter() = {
        New SqlParameter("@LinkID", glLinkID),
        New SqlParameter("@FundID", glFundID),
        New SqlParameter("@FundName", glFundName),
        New SqlParameter("@LedgerItem", glItemName),
        New SqlParameter("@AccountName", glAccountName),
        New SqlParameter("@AccountCode", glAccountCode),
        New SqlParameter("@Debit", glDebit),
        New SqlParameter("@Credit", glCredit),
        New SqlParameter("@CreatedBy", strUser),
        New SqlParameter("@DocumentTypeName", ""),
    New SqlParameter("@postingPeriod", DateTime.Now)
    }
                transactionLog.AppendLine("Insert Into [General Ledger Temp]  " & "General Ledger Temp")
                For Each param As SqlParameter In insertGeneralLedgerParameters
                    transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                Next
                If Not funExecuteNoneQueryTransaction(insertGeneralLedgerCommand, insertGeneralLedgerParameters, transaction) Then
                    Throw New Exception("Error Critical: General Ledger Error Screenshot then Contact Support Provider")
                End If
            Next
            transaction.Commit()
            connectionSQL.Close()
            funAuditTrailPlus("Disbursement Voucher", "sorted in script", transactionLog.ToString(), "")

            saveTempGL = "False"
            subFormLoad()

        Catch ex As Exception
            transaction.Rollback()
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            connectionSQL.Close()
        End Try



    End Sub


    Private Sub updateToTempGL(dgv As DataGridView)
        If dgv.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row to replace.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim selectedRow As DataGridViewRow = dgv.SelectedRows(0)
        Dim selectedLinkID As String = selectedRow.Cells("Link ID").Value.ToString()

        Dim transactionLog As New StringBuilder()
        connectionSQL.Open()
        Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

        Try
            ' Step 1: Delete existing records for this Link ID
            Dim deleteCommand As String = "DELETE FROM [General Ledger Temp] WHERE [Link ID] = @LinkID"
            Dim deleteParams As SqlParameter() = {New SqlParameter("@LinkID", selectedLinkID)}

            If Not funExecuteNoneQueryTransaction(deleteCommand, deleteParams, transaction) Then
                'Throw New Exception("Error deleting existing General Ledger Temp records.")
            End If
            transactionLog.AppendLine($"Deleted records where Link ID = {selectedLinkID}")

            ' Step 2: Insert rows from dtGeneralLedgerDV with matching Link ID
            For Each GeneralledgerRow As DataRow In dtGeneralLedgerDV.Rows
                If GeneralledgerRow("Link ID").ToString() = selectedLinkID Then
                    Dim insertCommand As String =
                    "INSERT INTO [General Ledger Temp] " &
                    "([Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name], [Posting Period]) " &
                    "VALUES (@LinkID, @FundID, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocumentTypeName, @postingPeriod)"

                    Dim insertParams As SqlParameter() = {
                    New SqlParameter("@LinkID", selectedLinkID),
                    New SqlParameter("@FundID", GeneralledgerRow("Fund ID").ToString()),
                    New SqlParameter("@FundName", GeneralledgerRow("Fund Name").ToString()),
                    New SqlParameter("@LedgerItem", GeneralledgerRow("Ledger Item").ToString()),
                    New SqlParameter("@AccountName", GeneralledgerRow("Account Name").ToString()),
                    New SqlParameter("@AccountCode", GeneralledgerRow("Account Code").ToString()),
                    New SqlParameter("@Debit", Convert.ToDecimal(GeneralledgerRow("Debit"))),
                    New SqlParameter("@Credit", Convert.ToDecimal(GeneralledgerRow("Credit"))),
                    New SqlParameter("@CreatedBy", strUser),
                    New SqlParameter("@DocumentTypeName", ""),
                    New SqlParameter("@postingPeriod", DateTime.Now)
                }

                    transactionLog.AppendLine("Inserted new General Ledger Temp row")
                    For Each param As SqlParameter In insertParams
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(insertCommand, insertParams, transaction) Then
                        Throw New Exception("Error inserting General Ledger Temp records.")
                    End If
                End If
            Next

            transaction.Commit()
            connectionSQL.Close()
            funAuditTrailPlus("Disbursement Voucher", "replace in script", transactionLog.ToString(), "")

        Catch ex As Exception
            transaction.Rollback()
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            connectionSQL.Close()
        End Try
    End Sub

    Private Sub updateToGL(dgv As DataGridView)
        If dgv.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row to replace.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim selectedRow As DataGridViewRow = dgv.SelectedRows(0)
        Dim selectedLinkID As String = selectedRow.Cells("Link ID").Value.ToString()

        Dim transactionLog As New StringBuilder()
        connectionSQL.Open()
        Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()

        Try
            ' Step 1: Delete existing records for this Link ID
            Dim deleteCommand As String = "DELETE FROM [General Ledger] WHERE [Link ID] = @LinkID"
            Dim deleteParams As SqlParameter() = {New SqlParameter("@LinkID", selectedLinkID)}

            If Not funExecuteNoneQueryTransaction(deleteCommand, deleteParams, transaction) Then
                'Throw New Exception("Error deleting existing General Ledger Temp records.")
            End If
            transactionLog.AppendLine($"Deleted records where Link ID = {selectedLinkID}")

            ' Step 2: Insert rows from dtGeneralLedgerDV with matching Link ID
            For Each GeneralledgerRow As DataRow In dtGeneralLedgerDV.Rows
                If GeneralledgerRow("Link ID").ToString() = selectedLinkID Then
                    Dim insertCommand As String =
                    "INSERT INTO [General Ledger] " &
                    "([Link ID], [Fund ID], [Fund Name], [Ledger Item], [Account Name], [Account Code], [Debit], [Credit], [Created By], [Created Date], [Document Type Name], [Posting Period]) " &
                    "VALUES (@LinkID, @FundID, @FundName, @LedgerItem, @AccountName, @AccountCode, @Debit, @Credit, @CreatedBy, GETDATE(), @DocumentTypeName, @postingPeriod)"

                    Dim insertParams As SqlParameter() = {
                    New SqlParameter("@LinkID", selectedLinkID),
                    New SqlParameter("@FundID", GeneralledgerRow("Fund ID").ToString()),
                    New SqlParameter("@FundName", GeneralledgerRow("Fund Name").ToString()),
                    New SqlParameter("@LedgerItem", GeneralledgerRow("Ledger Item").ToString()),
                    New SqlParameter("@AccountName", GeneralledgerRow("Account Name").ToString()),
                    New SqlParameter("@AccountCode", GeneralledgerRow("Account Code").ToString()),
                    New SqlParameter("@Debit", Convert.ToDecimal(GeneralledgerRow("Debit"))),
                    New SqlParameter("@Credit", Convert.ToDecimal(GeneralledgerRow("Credit"))),
                    New SqlParameter("@CreatedBy", strUser),
                    New SqlParameter("@DocumentTypeName", ""),
                    New SqlParameter("@postingPeriod", DateTime.Now)
                }

                    transactionLog.AppendLine("Inserted new General Ledger Temp row")
                    For Each param As SqlParameter In insertParams
                        transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                    Next

                    If Not funExecuteNoneQueryTransaction(insertCommand, insertParams, transaction) Then
                        Throw New Exception("Error inserting General Ledger Temp records.")
                    End If
                End If
            Next

            transaction.Commit()
            connectionSQL.Close()
            funAuditTrailPlus("Disbursement Voucher", "replace in script", transactionLog.ToString(), "")

        Catch ex As Exception
            transaction.Rollback()
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            connectionSQL.Close()
        End Try
    End Sub

    Private Function funGetID(strDatabaseColumn As String,
                          strDatabaseTable As String,
                          strParam As String,
                          strSecondColumn As String,
                          strSecondParam As String,
                          tran As SqlTransaction) As Integer


        Dim strSQL As String = "SELECT ID FROM " & strDatabaseTable &
                           " WHERE (" & strDatabaseColumn & " = @param1 AND " & strSecondColumn & " = @param2)"

        Dim dt As DataTable = Nothing
        Try
            Using cmd As New SqlCommand(strSQL, connectionSQL, tran)
                cmd.Parameters.AddWithValue("@param1", strParam)
                cmd.Parameters.AddWithValue("@param2", strSecondParam)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    dt = New DataTable()
                    dt.Load(reader)
                End Using
            End Using

            If dt.Rows.Count > 0 Then
                Return Convert.ToInt32(dt.Rows(0)("ID"))
            Else
                MessageBox.Show("No matching record found for " & strParam, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return -1
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return -1
        End Try
    End Function


End Class