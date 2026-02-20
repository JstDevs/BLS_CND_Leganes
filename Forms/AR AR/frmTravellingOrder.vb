Imports System.Data.SqlClient
Imports System.IO
Imports MS.Internal
Imports System.Runtime.InteropServices.ComTypes
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar
Imports System.Windows.Forms.AxHost
Imports System.Runtime.CompilerServices.RuntimeHelpers
Imports System.Web.Services
Imports System.Data.Odbc
Imports CrystalDecisions.Shared
Imports System.Windows.Forms.LinkLabel
Imports System.Diagnostics.Contracts
Imports Org.BouncyCastle.Ocsp
Imports System.Text



Public Class frmTravellingOrder
    Dim strSQL, strSQLPopulate As String
    Dim dt, dtAtt, dtTravelers, dtExpenses, dtDocuments, dtAttachments, dtAdd As DataTable
    Dim commandSQL As SqlCommand
    Dim bytImageData As Byte()
    Public Property PrintThe As String
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAttachment, boolDataGridViewCellClickItem, boolDataGridViewCellClickTraveler, boolDataGridViewCellClickExpenses, boolDataGridViewCellClickDocuments As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 29
    Dim startIncDate, endIncDate, timeDifference As DateTime
    Dim strLinkMainID As Int64
    Dim travelTotal, selectedPayment As Double
    Dim selectedType As Boolean

    Dim docName, docType, docLoca As List(Of String)
    Dim docMain As List(Of Byte)
    Dim docChange As List(Of Boolean)

    Dim editingTravelOrder As Boolean = False
    Private toolTip As New ToolTip()
    Dim monthToText As String() = {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}
    Dim varLink, varLinkID, varTransactionApprovalVersion, approvalText, varStatus, varTotal, varApprovalLink As String
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence, departmentID As Integer

    Private Sub frmTravellingOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        SetPanelBackgroundImages()
        subdatagridviewload()
        HideApprovalButtons()
        'setNoOfDays(startIncDate, endIncDate)
        'dtpDateOfFiling.Value = DateTime.Now
        dtpInclusiveDatesStart.Value = DateTime.Now
        dtpInclusiveDatesEnd.Value = DateTime.Now

        'MessageBox.Show($"Show me {lngUser}")

        dtAtt = New DataTable("Thing")
        dtAtt.Columns.Add("File Name", GetType(String))
        dtAtt.Columns.Add("File Type", GetType(String))

        docLoca = New List(Of String)
        docName = New List(Of String)
        docType = New List(Of String)
        docChange = New List(Of Boolean)

        dgList.ClearSelection()
        dgList.CurrentCell = Nothing

        Panel6.Enabled = False
        TabPage1.Enabled = False
        TabPage2.Enabled = False
        TabPage3.Enabled = False

        dgAttachmentListPopulate()
        dgTravelersListPopulate()
        dgExpensesListPopulate()
        dgDocumentsListPopulate()
        With dgTravelers
            .Columns("ID").Visible = False
        End With
        With dgExpenses
            .Columns("ID").Visible = False
        End With

        'dtTravelers.Columns.Add("Travelers")

        'dtDocuments.Columns.Add("Documents")

        dgList.ForeColor = Color.Black
        dgvAttachment.ForeColor = Color.Black
    End Sub
    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If Panel6 IsNot Nothing Then
            Panel6.BackgroundImage = resourcesManager.activeBackground
            Panel6.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If tsDescription IsNot Nothing Then
            tsDescription.BackgroundImage = resourcesManager.activeBackground
            tsDescription.BackgroundImageLayout = ImageLayout.Stretch
        End If

        If gbList IsNot Nothing Then
            gbList.BackgroundImage = resourcesManager.activeBackground
            gbList.BackgroundImageLayout = ImageLayout.Stretch
        End If

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

        If Panel5 IsNot Nothing Then
            Panel5.BackgroundImage = resourcesManager.activeBackground
            Panel5.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub
    Private Sub dgvAttachment_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAttachment.CellClick
        If e.RowIndex >= 0 Then
            Try
                Dim row As DataGridViewRow = dgvAttachment.Rows(e.RowIndex)
                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
                Dim fileName As String = row.Cells("Data Name").Value.ToString()
                Dim fileType As String = row.Cells("Data Type").Value.ToString().ToLower()

                Dim viewerForm As New frmAttachmentViewer()
                viewerForm.LoadAttachment(fileData, fileType, fileName)
                viewerForm.ShowDialog()

            Catch ex As Exception
                MessageBox.Show("Error displaying attachment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
    Private Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
        Dim reasonForRejection As String = String.Empty
        Try
            If dgList.CurrentCell Is Nothing Then
                MessageBox.Show("Please select a cell to edit.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If


            If MessageBox.Show("Are you sure you want to reject this?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                reasonForRejection = InputBox("Please provide a reason for rejection:", "Rejection Reason")
                connectionSQL.Open()
                Dim transaction As SqlTransaction = connectionSQL.BeginTransaction()
                Dim apArUpdateCommand As String
                Try
                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                                  "Status = 'Rejected', " &
                                                  "[Approval Progress] = 0 " &
                                                  "WHERE [Link ID] = @ID"
                    Dim apArUpdateParameters As SqlParameter() = {
                    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value)
                }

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

                    If Not funExecuteNoneQueryTransaction(approvalAuditCommand, approvalAuditParameters, transaction) Then
                        Throw New Exception("Failed to update [Approval Audit] table.")
                    End If

                    transaction.Commit()
                    MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    connectionSQL.Close()
                    subdatagridviewload()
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
        Dim isDepHR As Boolean = IIf(userDepartmentID = 6, True, False)
        Dim isHrUpdates As String = "False"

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

                If btnApprove.Text = "Post" Then 'edited to approve reedit to post later


                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                        "[Approval Progress] = @DocumentType, Status = 'Posted' " &
                                        "WHERE [Link ID] = @ID"


                ElseIf btnApprove.Text = "Assign TO Number" Then


                    If isDepHR Then
                        Dim inputForm As New frmPPACodeInput()
                        inputForm.PPAHeader = "Input Travel Order Invoice Number"
                        inputForm.PPALabel = "TO Nummber : "
                        inputForm.PPAButton = "Done"
                        If inputForm.ShowDialog() = DialogResult.OK Then

                            apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                            "[Invoice Number] = '" & inputForm.PPAValue & "' " &
                                            "WHERE [Link ID] = @ID"

                            isHrUpdates = "True"
                        Else
                            transaction.Rollback()
                            connectionSQL.Close()
                            Exit Sub
                        End If

                    Else
                        MessageBox.Show("Only HR can assign TO Number.", "Oops!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                    '

                ElseIf btnApprove.Text = "Approve" Then
                    If numberofApproverperSequence = 0 Then

                    Else

                    End If


                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                            "[Approval Progress] = @DocumentType " &
                                            "WHERE [Link ID] = @ID"

                Else
                        apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                    "[Approval Progress] = @DocumentType " &
                                    "WHERE [Link ID] = @ID"

                    End If

                Dim apArUpdateParameters As SqlParameter() = {
                    New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                    New SqlParameter("@DocumentType", approvalProgress)
                }


                If Not funExecuteNoneQueryTransaction(apArUpdateCommand, apArUpdateParameters, transaction) Then
                    Throw New Exception("Failed to update [Transaction Table] table.")
                End If

                If isHrUpdates = "False" Then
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
                End If
                transaction.Commit()
                MessageBox.Show("Data saved successfully.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                connectionSQL.Close()
                subdatagridviewload()
            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                connectionSQL.Close()
            End Try
        End If
    End Sub
    Private Sub subdatagridviewload()
        travelTotal = 0.00
        Dim condition As String = $"SELECT 
            tvo.[Link ID], trt.Status, trt.[Approval Progress], trt.[Approval Version],	      
            dep.Name AS Office,
	        tvo.[Date Created] AS [Date of Filing],
	        trt.[Invoice Number] AS [Travel Order No.],
	        CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) AS [Full Name],
	        pos.Name AS [Position/Designation],
	        tvo.[Inclusives Date] AS [Inclusive Dates],
	        tvo.[No. of Days]
        FROM [Travel Order] AS tvo
		LEFT JOIN [Transaction Table] AS trt ON trt.[Link ID] = tvo.[Link ID]
	    LEFT JOIN Travelers	AS trv ON tvo.[Link ID] = trv.[Link ID]
        LEFT JOIN Employee AS emp ON emp.ID = trv.[Traveler ID]
        LEFT JOIN Department AS dep ON dep.ID = emp.[Department ID]
        LEFT JOIN Position AS pos ON pos.ID = emp.[Position ID]
        WHERE CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) LIKE '%{txtSearch.Text}%'
         OR dep.Name LIKE '%{txtSearch.Text}%' 
         OR tvo.[Invoice Number] LIKE '%{txtSearch.Text}%' 
         OR tvo.[Inclusives Date] LIKE '%{txtSearch.Text}%'
        ORDER BY tvo.[Date Created] Desc"

        dt = funExecuteQuery(condition)

        boolDataGridViewCellClick = False
        dgList.DataSource = dt
        boolDataGridViewCellClick = True

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False, True)
            If lngDataGridIndex < dt.Rows.Count Then
                dgList.CurrentCell = dgList.Rows(lngDataGridIndex).Cells(6)
            End If

        Else
            subButtonEnable(True, False, False, False, False, True)
        End If
        subArrangeGrid()

    End Sub
    Private Sub subArrangeGrid()
        With dgList

            .Columns("Link ID").Visible = False
            .Columns("Approval Progress").Visible = False
            .Columns("Approval Version").Visible = False
            .Columns("Inclusive Dates").Visible = False

            .Columns("Full Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            .Columns("Position/Designation").Width = 200
        End With
    End Sub
    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
ByVal save As Boolean, ByVal cancel As Boolean, ByVal print As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
        btnPrint.Enabled = print
    End Sub
    Private Sub txtPayment_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPayment.KeyPress
        If Char.IsControl(e.KeyChar) Then
            Exit Sub
        End If

        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
            Exit Sub
        End If

        Dim textBox As TextBox = CType(sender, TextBox)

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

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub dgList_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgList.CellClick
        'MessageBox.Show(dgList.SelectedRows(0).Cells(6).Value.ToString)
        Dim isDepHR As Boolean = IIf(userDepartmentID = 6, True, False)

        Dim depString, nameString, budgetString As String
        Dim strLinkID As Int64
        Dim clickDT As DataTable

        lblTravelOrderNumber.Text = dgList.CurrentRow.Cells(6).Value.ToString


        strSQL = $"
        SELECT 
            tvo.[Link ID],
            trt.[Link ID] as [Transaction Link],
			trt.Status,
			trt.[Approval Progress],
			trt.[Approval Version],
            tvo.[Date Created],
            tvo.[Invoice Number],
            tvo.[Date Start],
            tvo.[Date End],
            tvo.[Inclusives Date],
            tvo.[No. of Days],
            tvo.Purpose,
            tvo.Place,
            tvo.Venue,
            tvo.Cost,
            tvo.Plane,
            tvo.Vessels,
            tvo.PUV,
            tvo.[Service Vehicle],
            tvo.[Rented Vehicle],
            tvo.Remarks,
            emp.[First Name],
            emp.[Middle Name],
            emp.[Last Name],
            pos.Name
        FROM [Travel Order] AS tvo
		LEFT JOIN [Transaction Table] AS trt ON trt.[Link ID] = tvo.[Link ID]
        LEFT JOIN Employee AS emp ON emp.ID = tvo.[Traveler ID]
        LEFT JOIN Position AS pos ON pos.ID = emp.[Position ID]
        LEFT JOIN Budget AS bud ON bud.ID = tvo.[Budget ID]
        LEFT JOIN Department AS dep ON dep.ID = emp.[Department ID]
        WHERE trt.[Invoice Number] = '{dgList.CurrentRow.Cells(6).Value.ToString}'
            AND (CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) LIKE '%{txtSearch.Text}%'
            OR dep.Name LIKE '%{txtSearch.Text}%' 
            OR tvo.[Invoice Number] LIKE '%{txtSearch.Text}%' 
            OR tvo.[Inclusives Date] LIKE '%{txtSearch.Text}%')"

        clickDT = funExecuteQuery(strSQL)

        'MessageBox.Show(dgList.CurrentRow.Cells(6).Value.ToString)

        If clickDT.Rows.Count > 0 Then

            varTransactionApprovalVersion = dgList.Item("Approval Version", dgList.CurrentRow.Index).Value.ToString()
            varStatus = dgList.Item("Status", dgList.CurrentRow.Index).Value.ToString()
            varLink = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()
            varLinkID = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()

            Panel6.Enabled = True
            cbxOffice.Text = dgList.Item("Office", dgList.CurrentRow.Index).Value.ToString()
            dtpInclusiveDatesStart.Value = clickDT.Rows(0)("Date Start").ToString()
            dtpInclusiveDatesEnd.Value = clickDT.Rows(0)("Date End").ToString()
            txtPurposeOfTravel.Text = clickDT.Rows(0)("Purpose").ToString()
            txtToBeVisited.Text = clickDT.Rows(0)("Place").ToString()
            txtVenueDestination.Text = clickDT.Rows(0)("Venue").ToString()
            'txtTotal.Text = clickDT.Rows(0)("Cost").ToString()
            'txtDocumentsRequired.Text = clickDT.Rows(0)("Required Documents").ToString()
            'cbxSourceOfFund.Text = clickDT.Rows(0)("").ToString()
            txtRemarks.Text = clickDT.Rows(0)("Remarks").ToString()
            strLinkMainID = clickDT.Rows(0)("Link ID")
            approvalOrder = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString()
            approvalProgress = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString() + 1


            btnPrint.Visible = True

            If varStatus = "Posted" Then
                btnPrint.Text = "Print"
                HideApprovalButtons()
                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)
            ElseIf varStatus = "Rejected" Then
                btnPrint.Text = "Preview"
                lblStatus.Text = "Rejected"
                funGetReason(varStatus, lblStatus)
                btnEdit.Enabled = True
            Else
                btnPrint.Text = "Preview"
                btnEdit.Enabled = False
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


            If btnApprove.Text = "Post" Then
                If lblTravelOrderNumber.Text = "" Then
                    btnApprove.Text = "Assign TO Number"
                    If isDepHR Then
                        btnApprove.Visible = True
                    End If
                Else
                    btnApprove.Text = "Post"
                End If
            End If


            If clickDT.Rows(0)("Plane") Then
                chbxTransportationPlane.Checked = True
            Else
                chbxTransportationPlane.Checked = False
            End If
            If clickDT.Rows(0)("Vessels") Then
                chbxTransportationShipBoat.Checked = True
            Else
                chbxTransportationShipBoat.Checked = False
            End If
            If clickDT.Rows(0)("PUV") Then
                chbxTransportationPUV.Checked = True
            Else
                chbxTransportationPUV.Checked = False
            End If
            If clickDT.Rows(0)("Service Vehicle") Then
                chbxTransportationServiceVehicle.Checked = True
            Else
                chbxTransportationServiceVehicle.Checked = False
            End If
            If clickDT.Rows(0)("Rented Vehicle") Then
                chbxVehicleForRent.Checked = True
            Else
                chbxVehicleForRent.Checked = False
            End If

            Panel6.Enabled = False
        Else
            MessageBox.Show("that's not right")
        End If

        strSQL = $"
            SELECT
                emp.[First Name],
                emp.[Middle Name],
                emp.[Last Name],
                dep.Name,
                bud.Name AS Budget
            FROM [Travel Order] AS tvo
            LEFT JOIN Employee AS emp ON emp.ID = tvo.[Traveler ID]
            LEFT JOIN Department AS dep ON dep.ID = emp.[Department ID]
            LEFT JOIN Budget AS bud ON bud.ID = tvo.[Budget ID]
            WHERE tvo.[Invoice Number] = '{dgList.CurrentRow.Cells(6).Value.ToString}'
            AND (CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) LIKE '%{txtSearch.Text}%'
            OR dep.Name LIKE '%{txtSearch.Text}%' 
            OR tvo.[Invoice Number] LIKE '%{txtSearch.Text}%' 
            OR tvo.[Inclusives Date] LIKE '%{txtSearch.Text}%')
        "

        cbxOffice.DropDownStyle = ComboBoxStyle.DropDown
        'cbxEmployees.DropDownStyle = ComboBoxStyle.DropDown
        'cbxSourceOfFund.DropDownStyle = ComboBoxStyle.DropDown

        clickDT = funExecuteQuery(strSQL)
        If clickDT.Rows.Count > 0 Then
            Panel6.Enabled = True
            'cbxSourceOfFund.Text = clickDT.Rows(0)("Budget")
            'cbxOffice.Text = clickDT.Rows(0)("Name")
            'cbxEmployees.Text = clickDT.Rows(0)("First Name") + " " + clickDT.Rows(0)("Middle Name") + " " + clickDT.Rows(0)("Last Name")
            Panel6.Enabled = False
        End If

        strSQL = $"
            SELECT
                emp.[First Name],
                emp.[Middle Name],
                emp.[Last Name],
                dep.Name,
                bud.Name AS Budget
            FROM [Travel Order] AS tvo
            LEFT JOIN Employee AS emp ON emp.ID = tvo.[Traveler ID]
            LEFT JOIN Department AS dep ON dep.ID = emp.[Department ID]
            LEFT JOIN Budget AS bud ON bud.ID = tvo.[Budget ID]
            WHERE tvo.[Invoice Number] = '{dgList.CurrentRow.Cells(6).Value.ToString}'
            AND (CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) LIKE '%{txtSearch.Text}%'
            OR dep.Name LIKE '%{txtSearch.Text}%' 
            OR tvo.[Invoice Number] LIKE '%{txtSearch.Text}%' 
            OR tvo.[Inclusives Date] LIKE '%{txtSearch.Text}%')
        "

        clickDT = funExecuteQuery(strSQL)
        If clickDT.Rows.Count > 0 Then
            Panel6.Enabled = True
            'cbxOffice.Text = clickDT.Rows(0)("Name")
            'cbxEmployees.Text = clickDT.Rows(0)("First Name") + " " + clickDT.Rows(0)("Middle Name") + " " + clickDT.Rows(0)("Last Name")
            Panel6.Enabled = False
        End If


        strSQLPopulate = "
            Select CONCAT([First Name], ' ', LEFT([Middle Name], 1), '. ', [Last Name]) As Name, 0 As ID 
            FROM [Travelers]	AS tra
            INNER JOIN Employee AS emp ON emp.ID = tra.[Traveler ID]
            Where [Link ID] = " & varLinkID

        dtTravelers = funExecuteQuery(strSQLPopulate)

        boolDataGridViewCellClickTraveler = False
        dgTravelers.DataSource = dtTravelers
        boolDataGridViewCellClickTraveler = True



        strSQLPopulate = "
            Select trp.[Amount], trp.[Type] AS [Single Payment], bud.Name As Budget, 0 As ID 
            FROM [Travel Payment] AS trp
            INNER JOIN Budget AS bud ON bud.ID = trp.[Budget ID]
            Where [Link ID] = " & varLinkID

        dtExpenses = funExecuteQuery(strSQLPopulate)

        boolDataGridViewCellClickExpenses = False
        dgExpenses.DataSource = dtExpenses
        boolDataGridViewCellClickExpenses = True


        strSQLPopulate = "Select [Name] FROM [Travel Documents] Where [Link ID] = " & varLinkID

        dtDocuments = funExecuteQuery(strSQLPopulate)

        boolDataGridViewCellClickDocuments = False
        dgDocuments.DataSource = dtDocuments
        boolDataGridViewCellClickDocuments = True


        With dgTravelers
            .Columns("ID").Visible = False
        End With
        With dgExpenses
            .Columns("ID").Visible = False
        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(29, "[Add]") Then
            Panel6.Enabled = True
            TabPage1.Enabled = True
            TabPage2.Enabled = True
            TabPage3.Enabled = True

            subButtonEnable(False, False, False, True, True, False)

            'strSQL = $"SELECT * FROM Department where ID = " & userDepartmentID & " "
            strSQL = $"SELECT * FROM Department"
            dt = funExecuteQuery(strSQL)

            cbxOffice.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    cbxOffice.Items.Add(dt.Rows(i)("Name"))
                Next
            End If

            'strSQL = $"SELECT * FROM Budget WHERE Name LIKE 'Traveling%'"
            strSQL = $"SELECT * FROM Budget"
            dt = funExecuteQuery(strSQL)

            cbxSourceOfFund.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    cbxSourceOfFund.Items.Add(dt.Rows(i)("Name"))
                Next
            End If

            removeAllValues()
            cbxEmployees.Items.Clear()
            rdbOneTimePayment.Checked = True

            cbxOffice.DropDownStyle = ComboBoxStyle.DropDown
            'cbxEmployees.DropDownStyle = ComboBoxStyle.DropDown
            'cbxSourceOfFund.DropDownStyle = ComboBoxStyle.DropDown

            gbList.Enabled = False
            txtTotal.Text = "0.00"
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subButtonEnable(True, True, True, False, False, True)

        removeAllValues()
        editingTravelOrder = False

        docLoca.Clear()
        docChange.Clear()
        dtAtt.Clear()

        'dgAttachments.DataSource = Nothing
        'dgAttachments.Refresh()

        dgList.ClearSelection()
        dgList.CurrentCell = Nothing

        Panel6.Enabled = False
        TabPage1.Enabled = False
        TabPage2.Enabled = False
        TabPage3.Enabled = False
        gbList.Enabled = True

        strLinkMainID = 0

        dgTravelers.DataSource = Nothing
        dgTravelers.Refresh()
        dgExpenses.DataSource = Nothing
        dgExpenses.Refresh()
        dgDocuments.DataSource = Nothing
        dgDocuments.Refresh()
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
      "[Office] LIKE '%{0}%' OR " &
      "[Travel Order No.] LIKE '%{0}%' OR " &
      "[Position/Designation] LIKE '%{0}%' OR " &
      "CONVERT([No. of Days], 'System.String') LIKE '%{0}%' OR " &
      "CONVERT([Date of Filing], 'System.String') LIKE '%{0}%'",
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

    End Sub

    Private Sub btnAddSearchFieldOne_Click(sender As Object, e As EventArgs) Handles btnAddSearchFieldOne.Click
        Try

            Dim travelerID As Integer
            Dim travelerName As String = cbxEmployees.Text

            If cbxEmployees.Items.Contains(travelerName) Then
                strSQL = $"SELECT * FROM Employee WHERE [Department ID] = {departmentID} ORDER BY ID OFFSET {cbxEmployees.SelectedIndex} ROWS FETCH NEXT 1 ROW ONLY"
                dtAdd = funExecuteQuery(strSQL)
                If dtAdd.Rows.Count > 0 Then
                    travelerID = dtAdd.Rows(0)("ID")
                End If

                dtTravelers.Rows.Add(travelerName, travelerID)
                cbxEmployees.Text = ""
            Else
                MessageBox.Show(MessageBoxIcon.Error, "Name not found!", "Error!")
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnRemoveSearchFieldOne_Click(sender As Object, e As EventArgs) Handles btnRemoveSearchFieldOne.Click
        ' Check if any row is selected
        If dgTravelers.SelectedRows.Count > 0 Then
            ' Remove the selected row from the DataTable
            For Each row As DataGridViewRow In dgTravelers.SelectedRows
                dtTravelers.Rows.RemoveAt(row.Index)
            Next
        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        dgTravelers.DataSource = dtTravelers
    End Sub
    Private Sub btnAddSearchFieldTwo_Click(sender As Object, e As EventArgs) Handles btnAddSearchFieldTwo.Click
        Try
            Dim budgetID As Integer
            Dim budgetName As String = cbxSourceOfFund.Text
            Dim expenseAmount As Double = txtPayment.Text
            Dim expenseType As Boolean = rdbOneTimePayment.Checked
            'dtExpenses.Rows.Add(budgetName)

            strSQL = $"SELECT * FROM Budget WHERE [Department ID] = {departmentID} ORDER BY ID OFFSET {cbxSourceOfFund.SelectedIndex} ROWS FETCH NEXT 1 ROW ONLY"
            dtAdd = funExecuteQuery(strSQL)
            If dtAdd.Rows.Count > 0 Then
                budgetID = dtAdd.Rows(0)("ID")
            End If

            dtExpenses.Rows.Add(expenseAmount, expenseType, budgetName, budgetID)
            txtPayment.Text = ""
            cbxSourceOfFund.Text = ""

            If expenseType Then
                travelTotal += expenseAmount
            Else
                travelTotal += expenseAmount * setNoOfDays(dtpInclusiveDatesStart.Value, dtpInclusiveDatesEnd.Value)
            End If
            txtTotal.Text = travelTotal
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnRemoveFile_Click(sender As Object, e As EventArgs) Handles btnRemoveFile.Click
        ' Check if any row is selected
        If dgvAttachment.SelectedRows.Count > 0 Then
            ' Remove the selected row from the DataTable
            For Each row As DataGridViewRow In dgvAttachment.SelectedRows
                dtAttachments.Rows.RemoveAt(row.Index)
            Next
        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        dgvAttachment.DataSource = dtAttachments
    End Sub

    Private Sub btnRemoveSearchFieldTwo_Click(sender As Object, e As EventArgs) Handles btnRemoveSearchFieldTwo.Click
        ' Check if any row is selected
        If dgExpenses.SelectedRows.Count > 0 Then
            ' Remove the selected row from the DataTable
            For Each row As DataGridViewRow In dgExpenses.SelectedRows
                If selectedType Then
                    travelTotal -= selectedPayment
                Else
                    travelTotal -= selectedPayment * setNoOfDays(dtpInclusiveDatesStart.Value, dtpInclusiveDatesEnd.Value)
                End If
                Debug.Print(selectedPayment)
                txtTotal.Text = travelTotal
                dtExpenses.Rows.RemoveAt(row.Index)
            Next
        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        dgExpenses.DataSource = dtExpenses
    End Sub

    Private Sub dgvAttachment_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAttachment.CellContentClick
        ' Ensure the clicked cell is not a header cell
        If e.RowIndex >= 0 Then
            Try
                ' Get the selected row
                Dim row As DataGridViewRow = dgvAttachment.Rows(e.RowIndex)
                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
                Dim fileName As String = row.Cells("Data Name").Value.ToString()
                Dim fileType As String = row.Cells("Data Type").Value.ToString().ToLower()

                ' Handle the display based on file type
                Select Case fileType
                    Case "pdf"
                        ' Display PDF in AxAcroPDF
                        DisplayPDF(fileData, fileName)
                    Case "jpg", "jpeg", "png", "bmp", "gif"
                        ' Display image in PictureBox
                        DisplayImage(fileData)
                    Case Else
                        ' Display default message or image
                        DisplayDefault()
                End Select
            Catch ex As Exception
                MessageBox.Show("Error displaying attachment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnAddSearchFieldThree_Click(sender As Object, e As EventArgs) Handles btnAddSearchFieldThree.Click
        Try
            Dim travelerName As String = txtDocument.Text
            dtDocuments.Rows.Add(travelerName)

            txtDocument.Text = ""
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnRemoveSearchFieldThree_Click(sender As Object, e As EventArgs) Handles btnRemoveSearchFieldThree.Click
        ' Check if any row is selected
        If dgDocuments.SelectedRows.Count > 0 Then
            ' Remove the selected row from the DataTable
            For Each row As DataGridViewRow In dgDocuments.SelectedRows
                dtDocuments.Rows.RemoveAt(row.Index)
            Next
        Else
            MessageBox.Show("Please select a row to remove.", "Remove Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Refresh the DataGridView
        dgDocuments.DataSource = dtDocuments
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click

        Using ofd As New OpenFileDialog
            ' Set the file dialog properties
            ofd.Filter = "All Files (*.*)|*.*"
            ofd.Multiselect = False

            ' Show the dialog and check if the user selected a file
            If ofd.ShowDialog() = DialogResult.OK Then
                Try
                    ' Get the selected file
                    Dim filePath As String = ofd.FileName
                    Dim fileName As String = Path.GetFileName(filePath)
                    Dim fileType As String = Path.GetExtension(filePath).TrimStart(".")
                    Dim fileData As Byte() = File.ReadAllBytes(filePath)

                    ' Add the file data to the DataTable
                    dtAttachments.Rows.Add(fileData, fileName, fileType)

                    ' Refresh the DataGridView
                    dgvAttachment.DataSource = dtAttachments
                Catch ex As Exception
                    MessageBox.Show("Error attaching file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    Private Sub dgExpenses_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgExpenses.CellClick
        selectedPayment = dgExpenses.SelectedRows(0).Cells("Amount").Value
        selectedType = dgExpenses.SelectedRows(0).Cells("Single Payment").Value
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim travelerID, budgetID, departmentIDx As Integer
        Dim strLinkID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")
        connectionSQL.Close()
        Dim transaction As SqlTransaction
        Dim saveDT As DataTable
        Dim transactionLog As New StringBuilder()
        Dim invoiceText, appVersion As String
        Dim linkID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")

        connectionSQL.Open()
        transaction = connectionSQL.BeginTransaction()

        If editingTravelOrder Then

            For i = 0 To docLoca.Count - 1
                If docChange(i) Then
                    strSQL = $"UPDATE Attachment SET [Data Image] = @DataImage WHERE [Link ID] = {strLinkMainID} AND [Data Name] = '{docName(i)}'"

                    'strSQL = $"SELECT * FROM Attachment WHERE [Link ID] = {strLinkMainID} AND [Data Name] = '{docName(i)}'"
                    'MessageBox.Show(strSQL)
                    connectionSQL = New SqlConnection(strConnection)
                    commandSQL = New SqlCommand(strSQL, connectionSQL)

                    'We are passing File Name and Image byte data as sql parameters.
                    commandSQL.Parameters.Add(New SqlParameter("@DataImage", DirectCast(File.ReadAllBytes(docLoca(i)), Object)))

                    'Execute the Query
                    connectionSQL.Open()
                    commandSQL.ExecuteNonQuery()
                    connectionSQL.Close()

                    ', [Data Type] = '{docType(i)}'
                    strSQL = $"UPDATE Attachment SET [Data Type] = '{docType(i)}' WHERE [Link ID] = {strLinkMainID} AND [Data Name] = '{docName(i)}'"
                    dt = funExecuteQuery(strSQL)
                End If
            Next

            'strSQL = $"DELETE FROM [Attachment] WHERE [Link ID] = {strLinkMainID}"
            'dt = funExecuteQuery(strSQL)

            subButtonEnable(True, True, True, False, False, True)

            removeAllValues()
            editingTravelOrder = False

            docLoca.Clear()
            docChange.Clear()
            dtAtt.Clear()

            dgTravelers.DataSource = Nothing
            dgTravelers.Refresh()
            dgExpenses.DataSource = Nothing
            dgExpenses.Refresh()
            dgDocuments.DataSource = Nothing
            dgDocuments.Refresh()

            dgList.ClearSelection()
            dgList.CurrentCell = Nothing

            Panel6.Enabled = False
            TabPage1.Enabled = False
            TabPage2.Enabled = False
            TabPage3.Enabled = False
            gbList.Enabled = True

            strLinkMainID = 0

            MessageBox.Show("Travel Order updated!")
        Else
            connectionSQL.Close()
            If isInfoPass() Then
                'strSQL = $"SELECT * FROM Department ORDER BY ID OFFSET {cbxOffice.SelectedIndex} ROWS FETCH NEXT 1 ROW ONLY"
                'saveDT = funExecuteQuery(strSQL)
                'If saveDT.Rows.Count > 0 Then
                '    departmentID = saveDT.Rows(0)("ID")
                'End If

                'strSQL = $"SELECT * FROM Budget ORDER BY ID OFFSET {cbxSourceOfFund.SelectedIndex} ROWS FETCH NEXT 1 ROW ONLY"
                'saveDT = funExecuteQuery(strSQL)
                'If saveDT.Rows.Count > 0 Then
                '    budgetID = saveDT.Rows(0)("ID")
                'End If

                invoiceText = makeNewInvoiceNumber()
                appVersion = getLatestApprovalVersion()

                'connectionSQL.Open()
                'departmentID = funGetID("Name", "Department", cbxOffice)

                strSQL = $"
                    INSERT INTO [Transaction Table]
	                    ([Link ID]
	                    ,Status
	                    ,[AP AR]
	                    ,[Document Type ID]
	                    ,[Requested By]
	                    ,[Invoice Date]
	                    ,[Invoice Number]
	                    ,Active
	                    ,[Created By]
	                    ,[Created Date]
	                    ,[Approval Progress]
	                    ,[Approval Version]
                        ,Total
	                ) VALUES
	                    ({strLinkID}
	                    ,'Requested'
	                    ,'Travel Order'
	                    ,15
	                    ,{userEmployeeID}
	                    ,GETDATE()
	                    ,'{invoiceText}'
	                    ,1
	                    ,'{strUser}'
	                    ,GETDATE()
	                    ,0
	                    ,{appVersion}
                        ,{travelTotal}
	                    )
                "
                saveDT = funExecuteQuery(strSQL)
                'MessageBox.Show("Travel Order added to Transaction Table")


                strSQL = $"
                    INSERT INTO [Travel Order] 
                     ([Link ID], 
                     [Invoice Number],
                     [Created By], 
                     [Budget ID],
                     [Date Created], 
                     [Date Start], 
                     [Date End], 
                     [No. of Days], 
                     [Inclusives Date], 
                     Purpose, 
                     Place, 
                     Venue, 
                     Remarks, 
                     Plane, 
                     Vessels, 
                     PUV, 
                     [Service Vehicle], 
                     [Rented Vehicle], 
                     [Approval Progress], 
                     [Approval Version]) 
                    VALUES 
                     ({strLinkID},
                     '{invoiceText}',
                     {lngUser},
                     {departmentID},
                     GETDATE(),
                     '{dtpInclusiveDatesStart.Value.ToString("yyyy-MM-dd")}',
                     '{dtpInclusiveDatesEnd.Value.ToString("yyyy-MM-dd")}',
                     {setNoOfDays(dtpInclusiveDatesEnd.Value, dtpInclusiveDatesStart.Value)},
                     '{shortenInclusiveDates(dtpInclusiveDatesEnd.Value, dtpInclusiveDatesStart.Value)}',
                     '{txtPurposeOfTravel.Text}',
                     '{txtToBeVisited.Text}',
                     '{txtVenueDestination.Text}',
                     '{txtRemarks.Text}',
                     {Convert.ToInt16(chbxTransportationPlane.Checked)},
                     {Convert.ToInt16(chbxTransportationShipBoat.Checked)},
                     {Convert.ToInt16(chbxTransportationPUV.Checked)},
                     {Convert.ToInt16(chbxTransportationServiceVehicle.Checked)},
                     {Convert.ToInt16(chbxVehicleForRent.Checked)}, 
                     0, 
                     {appVersion})
                     "
                saveDT = funExecuteQuery(strSQL)

                'Debug.Print(strSQL)
                'MessageBox.Show(strSQL)
                'MessageBox.Show("Travel Order added to Travel Order Table")

                For Each row As DataGridViewRow In dgTravelers.Rows
                    strSQL =
                    $"
                        INSERT INTO Travelers 
                        ([Link ID], [Traveler ID]) 
                        VALUES ({strLinkID}, {row.Cells(1).Value})
                     "
                    saveDT = funExecuteQuery(strSQL)
                Next
                For Each row As DataGridViewRow In dgExpenses.Rows
                    strSQL =
                    $"
                        INSERT INTO [Travel Payment] 
                        ([Link ID], Amount, Type, [Budget ID]) 
                        VALUES ({strLinkID}, {row.Cells(0).Value}, {Convert.ToInt16(row.Cells(1).Value)}, {row.Cells(3).Value})
                     "
                    saveDT = funExecuteQuery(strSQL)
                Next
                For Each row As DataGridViewRow In dgDocuments.Rows
                    strSQL =
                    $"
                        INSERT INTO [Travel Documents] 
                        ([Link ID], Name) 
                        VALUES ({strLinkID}, '{row.Cells(0).Value}')
                     "
                    saveDT = funExecuteQuery(strSQL)
                Next

                If dgvAttachment.Rows.Count > 0 Then
                    connectionSQL.Open()
                    transaction = connectionSQL.BeginTransaction()
                    For Each attachmentRow As DataRow In dtAttachments.Rows
                        Dim imageData As Byte() = DirectCast(attachmentRow("Data Image"), Byte())
                        Dim dataName As String = attachmentRow("Data Name").ToString()
                        Dim dataType As String = attachmentRow("Data Type").ToString()

                        Dim attachmentInsertCommand As String = "INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) " &
                                                                "VALUES (@LinkID, @DataImage, @DataName, @DataType)"

                        Dim attachmentParameters As SqlParameter() = {
                            New SqlParameter("@LinkID", linkID),
                            New SqlParameter("@DataImage", imageData),
                            New SqlParameter("@DataName", dataName),
                            New SqlParameter("@DataType", dataType)
                        }
                        transactionLog.AppendLine("Update Status for posting " & "Attachment")
                        For Each param As SqlParameter In attachmentParameters
                            transactionLog.AppendLine($"{param.ParameterName} = {If(param.Value Is DBNull.Value, "NULL", param.Value.ToString())}")
                        Next
                        If Not funExecuteNoneQueryTransaction(attachmentInsertCommand, attachmentParameters, transaction) Then
                            Throw New Exception("Failed to insert into Attachment table.")
                        End If
                    Next
                End If

                strSQL = "SELECT * FROM [Document Type] WHERE Code = 'TO'"
                saveDT = funExecuteQuery(strSQL)

                If dt.Rows.Count > 0 Then
                    strSQL = $"UPDATE [Document Type] SET [Current Number] = {saveDT.Rows(0)("Current Number") + 1} WHERE Code = 'TO'"
                    saveDT = funExecuteQuery(strSQL)
                End If

                MessageBox.Show($"Travel Order has been recorded!")

                subButtonEnable(True, True, True, False, False, True)

                removeAllValues()

                docLoca.Clear()
                dtAtt.Clear()
                docChange.Clear()

                dgTravelers.DataSource = Nothing
                dgTravelers.Refresh()
                dgExpenses.DataSource = Nothing
                dgExpenses.Refresh()
                dgDocuments.DataSource = Nothing
                dgDocuments.Refresh()

                Panel6.Enabled = False
                TabPage1.Enabled = False
                TabPage2.Enabled = False
                TabPage3.Enabled = False
                gbList.Enabled = True

                subdatagridviewload()
            Else
                MessageBox.Show($"Invalid Information!")
            End If
            connectionSQL.Close()
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If funAccess(lngAccessID, "[Print]") Then
            subTriggerButtonPrint(dgList)
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub btnDownloadFile_Click(sender As Object, e As EventArgs) Handles btnDownloadFile.Click
        ' Check if any row is selected
        If dgvAttachment.SelectedRows.Count = 1 Then
            Try
                ' Get the selected row
                Dim row As DataGridViewRow = dgvAttachment.SelectedRows(0)
                Dim fileData As Byte() = CType(row.Cells("Data Image").Value, Byte())
                Dim fileName As String = row.Cells("Data Name").Value.ToString()
                Dim fileType As String = row.Cells("Data Type").Value.ToString()

                ' Show the SaveFileDialog to specify where to save the file
                Using sfd As New SaveFileDialog()
                    sfd.FileName = fileName
                    sfd.Filter = $"{fileType.ToUpper()} Files|*.{fileType}|All Files|*.*"

                    ' Save the file if the user clicks OK
                    If sfd.ShowDialog() = DialogResult.OK Then
                        File.WriteAllBytes(sfd.FileName, fileData)
                        MessageBox.Show("File downloaded successfully.", "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error downloading file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("Please select a row to download.", "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub cbxEmployees_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxEmployees.SelectedIndexChanged

    End Sub

    Private Sub cbxOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxOffice.SelectedIndexChanged
        departmentID = 0

        cbxEmployees.Text = ""

        strSQL = $"SELECT ID FROM Department ORDER BY ID OFFSET {cbxOffice.SelectedIndex} ROWS FETCH NEXT 1 ROWS ONLY"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            departmentID = dt.Rows(0)("ID")
        End If

        If departmentID > 0 Then
            strSQL = $"SELECT emp.[First Name], emp.[Middle Name], emp.[Last Name] FROM Employee AS emp INNER JOIN Department AS dep ON emp.[Department ID] = dep.ID WHERE dep.ID = {departmentID}"
            dt = funExecuteQuery(strSQL)

            cbxEmployees.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    cbxEmployees.Items.Add($"{dt.Rows(i)("First Name")} {dt.Rows(i)("Middle Name")} {dt.Rows(i)("Last Name")}")
                Next
            End If

            strSQL = $"SELECT Name FROM Budget WHERE [Department ID] = {departmentID}"
            dt = funExecuteQuery(strSQL)

            cbxSourceOfFund.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    cbxSourceOfFund.Items.Add($"{dt.Rows(i)("Name")}")
                Next
            End If
        End If
    End Sub

    Private Sub dtpInclusiveDatesStart_ValueChanged(sender As Object, e As EventArgs) Handles dtpInclusiveDatesStart.ValueChanged
        If dtpInclusiveDatesEnd.Value < dtpInclusiveDatesStart.Value Then
            dtpInclusiveDatesEnd.Value = dtpInclusiveDatesStart.Value
        End If

        startIncDate = dtpInclusiveDatesStart.Value
        endIncDate = dtpInclusiveDatesEnd.Value
    End Sub
    Private Sub dtpInclusiveDatesEnd_ValueChanged(sender As Object, e As EventArgs) Handles dtpInclusiveDatesEnd.ValueChanged
        If dtpInclusiveDatesEnd.Value < dtpInclusiveDatesStart.Value Then
            dtpInclusiveDatesStart.Value = dtpInclusiveDatesEnd.Value
        End If

        startIncDate = dtpInclusiveDatesStart.Value
        endIncDate = dtpInclusiveDatesEnd.Value
    End Sub
    Private Function shortenInclusiveDates(startDate As DateTime, endDate As DateTime) As String
        Dim displayInclusiveDates As String = "Nothing..."

        If startDate.Year = endDate.Year Then
            If startDate.Month = endDate.Month Then
                If startDate.Day = endDate.Day Then
                    displayInclusiveDates = $"{monthToText(startIncDate.Month - 1)} {startIncDate.Day}, {endIncDate.Year}"
                Else
                    displayInclusiveDates = $"{monthToText(startIncDate.Month - 1)} {startIncDate.Day} - {endIncDate.Day}, {endIncDate.Year}"
                End If
            Else
                displayInclusiveDates = $"{monthToText(startIncDate.Month - 1)} {startIncDate.Day} - {monthToText(endIncDate.Month - 1)} {endIncDate.Day}, {endIncDate.Year}"
            End If
        Else
            displayInclusiveDates = $"{monthToText(startIncDate.Month - 1)} {startIncDate.Day}, {startIncDate.Year} - {monthToText(endIncDate.Month - 1)} {endIncDate.Day}, {endIncDate.Year}"
        End If

        Return displayInclusiveDates
    End Function
    Private Function setNoOfDays(startDate As DateTime, endDate As DateTime) As Integer
        Dim yearDays = 0
        Dim dayDays = 0
        Dim leapCount = 0

        dayDays = endIncDate.DayOfYear - startIncDate.DayOfYear

        For i = startDate.Year To endDate.Year
            If i Mod 4 = 0 Then
                leapCount += 1
            End If
        Next

        If endDate.Year Mod 4 = 0 Then
            leapCount -= 1
        End If

        yearDays = (endDate.Year - startDate.Year) * 365 + leapCount

        Return (dayDays + yearDays + 1)
    End Function

    Private Function removeAllValues()
        lblTravelOrderNumber.Text = ""
        lblStatus.Text = ""

        cbxOffice.DropDownStyle = ComboBoxStyle.DropDown
        'cbxEmployees.DropDownStyle = ComboBoxStyle.DropDown
        'cbxSourceOfFund.DropDownStyle = ComboBoxStyle.DropDown

        cbxOffice.Text = ""
        cbxEmployees.Text = ""
        cbxSourceOfFund.Text = ""

        dtpInclusiveDatesStart.Value = DateTime.Now
        dtpInclusiveDatesEnd.Value = DateTime.Now

        txtPurposeOfTravel.Text = ""
        txtToBeVisited.Text = ""
        txtVenueDestination.Text = ""
        txtTotal.Text = "0.00"

        txtDocument.Text = ""
        txtRemarks.Text = ""
        'txtFileToUpload.Text = ""

        chbxTransportationPlane.Checked = False
        chbxTransportationShipBoat.Checked = False
        chbxTransportationPUV.Checked = False
        chbxVehicleForRent.Checked = False
        chbxTransportationServiceVehicle.Checked = False

        rdbOneTimePayment.Checked = False
        rdbPerDay.Checked = False

        'If docLoca IsNot Nothing Then
        '    docLoca.Clear()
        'End If
        'If docMain IsNot Nothing Then
        '    docMain.Clear()
        'End If
        'If docName IsNot Nothing Then
        '    docName.Clear()
        'End If
        'If docType IsNot Nothing Then
        '    docType.Clear()
        'End If
    End Function

    Private Function isInfoPass() As Boolean
        Dim passValue = True

        If cbxOffice.Text = "" Then
            passValue = False
        End If
        If txtPurposeOfTravel.Text = "" Then
            passValue = False
        End If
        If txtToBeVisited.Text = "" Then
            passValue = False
        End If
        If txtVenueDestination.Text = "" Then
            passValue = False
        End If

        'ADD all new DGVs to clear

        If Not chbxTransportationPlane.Checked Then
            If Not chbxTransportationShipBoat.Checked Then
                If Not chbxTransportationPUV.Checked Then
                    If Not chbxTransportationServiceVehicle.Checked Then
                        If Not chbxVehicleForRent.Checked Then
                            passValue = False
                        End If
                    End If
                End If
            End If
        End If

        Return passValue
    End Function

    Private Function makeNewInvoiceNumber() As String
        ' Disable for Leganes
        Return ""


        'Dim newInvoiceNumber As String = "invoice number test"
        'Dim prefixNumber As String() = {"00000", "0000", "000", "00", "0", ""}
        'Dim newInvoiceValue

        'strSQL = "SELECT * FROM [Document Type] WHERE Code = 'TO'"
        'dt = funExecuteQuery(strSQL)

        'If dt.Rows.Count > 0 Then
        '    newInvoiceValue = dt.Rows(0)("Current Number") + 1

        '    If newInvoiceValue < 10 Then
        '        newInvoiceNumber = dt.Rows(0)("Prefix") + "-" + prefixNumber(1).ToString + newInvoiceValue.ToString
        '    ElseIf newInvoiceValue < 100 Then
        '        newInvoiceNumber = dt.Rows(0)("Prefix") + "-" + prefixNumber(2).ToString + newInvoiceValue.ToString
        '    ElseIf newInvoiceValue < 1000 Then
        '        newInvoiceNumber = dt.Rows(0)("Prefix") + "-" + prefixNumber(6).ToString + newInvoiceValue.ToString
        '    ElseIf newInvoiceValue < 10000 Then
        '        newInvoiceNumber = dt.Rows(0)("Prefix") + "-" + prefixNumber(4).ToString + newInvoiceValue.ToString
        '    ElseIf newInvoiceValue < 100000 Then
        '        newInvoiceNumber = dt.Rows(0)("Prefix") + "-" + prefixNumber(5).ToString + newInvoiceValue.ToString
        '    End If
        'End If

        'Return newInvoiceNumber & "-" & userDepartmentCode
    End Function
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


        Dim strStoredProcedure() As String = {"SP_TravelOrder"}
        Dim strSqlParameter() As String = {"@param"}
        Dim strDataType() As String = {"NVarChar"}
        Dim strDataValue() As String = {PrintThe}
        Dim strReport() As String = {"Travel_Order.rpt"}
        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmTravelOrder")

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
LOWER(b.[Name]) LIKE '%Travel Order%' And a.[Version] = " & varTransactionApprovalVersion & ""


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
    Private Function getLatestApprovalVersion()
        Try


            Dim query As String = "Select MAX(a.[Version]) As [Latest Version] From [Approval Matrix] As a " &
                          "Inner Join [Document Type] As b On a.[Document Type ID] = b.ID " &
                          "Where a.Active = 1 And LOWER(b.[Name]) LIKE '%Allotment Release Order%'"
            Dim dt As DataTable = funExecuteQueryImage(query)
            Dim version As String = dt(0)("Latest Version")
            If version = "" Then
                Throw New Exception("Version of Approval Workflow doesnt Exist, Create an approval for the document type first!")
            Else
                Return version
            End If
        Catch ex As Exception
            MessageBox.Show("The approval Matrix has not been set!.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Function
    Private Sub subApproval()
        ' Get required approval conditions

        Dim normalizedApprovalText As String = approvalText.Split(" "c)(0).Trim()
        Dim query As String = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
        "FROM [Approval Matrix] AS a " &
        "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
        "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE '%Travel Order%' AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion "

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
                        btnApprove.Text = "Post"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then

                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    ElseIf funNumberofApproverperSequence(varApprovalLink) > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        btnApprove.Text = "Approve"

                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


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
                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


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
                        btnApprove.Text = "Post"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If
                    ElseIf approvalRequired > funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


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
                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


                                ShowApprovalButtons()
                            Else
                                HideApprovalButtons()
                            End If
                        Else
                            HideApprovalButtons()
                        End If

                    ElseIf funNumberofApproverperSequence(varApprovalLink) < funNumberofApprovedperSequence(varApprovalLink, approvalProgress, varLinkID) Then
                        btnApprove.Text = "Approve"
                        If funListedAsApprover(varApprovalLink) Then
                            If Not funListedAsApproved(varApprovalLink) Then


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
    Private Sub DisplayImage(fileData As Byte())
        Try
            ' Convert the byte array to an image
            Using ms As New MemoryStream(fileData)
                PictureBox1.Image = Image.FromStream(ms)
            End Using

            ' Display the image in the PictureBox
            PictureBox1.Visible = True
            AxAcroPDF2.Visible = False
        Catch ex As Exception
            MessageBox.Show("Error displaying image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgvAttachment_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgvAttachment.DataError
        ' Suppress data errors to avoid the default error dialog
        e.ThrowException = False
    End Sub

    Private Sub DisplayPDF(fileData As Byte(), fileName As String)
        Try
            ' Save the PDF to a temporary file
            Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), fileName)
            File.WriteAllBytes(tempFilePath, fileData)

            ' Load the PDF in the AxAcroPDF control
            AxAcroPDF2.LoadFile(tempFilePath)
            AxAcroPDF2.Visible = True
            PictureBox1.Visible = False
        Catch ex As Exception
            MessageBox.Show("Error displaying PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub DisplayDefault()
        ' Hide both AxAcroPDF and PictureBox controls
        AxAcroPDF2.Visible = False
        PictureBox1.Visible = False

        ' Display a default message or image
        MessageBox.Show("This file type is not supported for preview.", "Unsupported File Type", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    'Private Sub dgTravelTagsPopulate()
    '    If dg Then
    'End Sub
    Private Sub dgAttachmentListPopulate()
        strSQLPopulate = "Select [Data Image], [Data Name], [Data type] FROM Attachment Where [Link ID] = " & 1 & ""

        dtAttachments = funExecuteQuery(strSQLPopulate)

        boolDataGridViewCellClickAttachment = False
        dgvAttachment.DataSource = dtAttachments
        boolDataGridViewCellClickAttachment = True

    End Sub
    Private Sub dgTravelersListPopulate()
        strSQLPopulate = "
            Select CONCAT([First Name], ' ', LEFT([Middle Name], 1), '. ', [Last Name]) As Name, 0 As ID 
            FROM [Travelers]	AS tra
            INNER JOIN Employee AS emp ON emp.ID = tra.[Traveler ID]
            Where [Link ID] = " & 1

        dtTravelers = funExecuteQuery(strSQLPopulate)

        boolDataGridViewCellClickTraveler = False
        dgTravelers.DataSource = dtTravelers
        boolDataGridViewCellClickTraveler = True

    End Sub
    Private Sub dgExpensesListPopulate()
        strSQLPopulate = "
            Select trp.[Amount], trp.[Type] AS [Single Payment], bud.Name As Budget, 0 As ID 
            FROM [Travel Payment] AS trp
            INNER JOIN Budget AS bud ON bud.ID = trp.[Budget ID]
            Where [Link ID] = " & 1

        dtExpenses = funExecuteQuery(strSQLPopulate)

        boolDataGridViewCellClickExpenses = False
        dgExpenses.DataSource = dtExpenses
        boolDataGridViewCellClickExpenses = True

    End Sub
    Private Sub dgDocumentsListPopulate()
        strSQLPopulate = "Select [Name] FROM [Travel Documents] Where [Link ID] = " & 1

        dtDocuments = funExecuteQuery(strSQLPopulate)

        boolDataGridViewCellClickDocuments = False
        dgDocuments.DataSource = dtDocuments
        boolDataGridViewCellClickDocuments = True

    End Sub
    Private Function funGetDepartmentName()
        Dim strSQLdep As String
        Dim dtDep As DataTable

        strSQLdep = "SELECT Name FROM Department WHERE ID = " & userDepartmentID
        dtDep = funExecuteQuery(strSQLdep)

        If dtDep.Rows.Count > 0 Then
            Return dtDep.Rows(0)("Name")
        Else
            Return "%" ' Or any default value to indicate no ID found
        End If
    End Function
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox, transaction As SqlTransaction) As Long
        If boolDataGridViewCellClick Then
            Dim query As String = "SELECT ID FROM [" & strDatabaseTable & "] WHERE ([" & strDatabaseColumn & "] = @ParamText)"
            Using cmd As New SqlCommand(query, transaction.Connection, transaction)
                cmd.Parameters.AddWithValue("@ParamText", cbxParam.Text)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Return reader.GetInt64(0)
                    Else
                        Throw New Exception("ID not found.")
                    End If
                End Using
            End Using
        Else
            Return 0
        End If
    End Function
End Class