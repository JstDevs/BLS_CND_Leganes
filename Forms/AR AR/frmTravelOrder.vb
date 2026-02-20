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



Public Class frmTravelOrder
    Dim strSQL As String
    Dim dt, dtAtt As DataTable
    Dim commandSQL As SqlCommand
    Dim bytImageData As Byte()
    Public Property PrintThe As String
    Dim boolAdd, boolMake, boolExecuteNoneQuery, boolDataGridViewCellClick, boolDataGridViewCellClickAttachment, boolDataGridViewCellClickItem As Boolean
    Dim lngDataGridIndex As Long
    Dim lngAccessID As Long = 29
    Dim startIncDate, endIncDate, timeDifference As DateTime
    Dim intTemp As Int32
    Dim strLinkMainID As Int64

    Dim docName, docType, docLoca As List(Of String)
    Dim docMain As List(Of Byte)
    Dim docChange As List(Of Boolean)

    Dim editingTravelOrder As Boolean = False
    Private toolTip As New ToolTip()
    Dim monthToText As String() = {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}
    Dim varLink, varLinkID, varTransactionApprovalVersion, approvalText, varStatus, varTotal, varApprovalLink As String
    Dim totalApprover, approvalProgress, approvalOrder, numberOfApprover, numberofApproverperSequence As Integer

    Private Sub frmTravelOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        SetPanelBackgroundImages()

        boolMake = True
        subdatagridviewload()
        HideApprovalButtons()
        'setNoOfDays(startIncDate, endIncDate)
        'dtpDateOfFiling.Value = DateTime.Now
        dtpInclusiveDatesStart.Value = DateTime.Now
        dtpInclusiveDatesEnd.Value = DateTime.Now
        txtTotalEstimatedCost.Text = "0.00"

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

        pnlRecords.Enabled = False
        pnlAttachmentAppend.Enabled = False
        dgList.ForeColor = Color.Black
        dgAttachments.ForeColor = Color.Black
    End Sub

    Private Sub txtTotalEstimatedCost_TextChanged(sender As Object, e As EventArgs) Handles txtTotalEstimatedCost.TextChanged
        If boolMake Then
            ' Remove any non-numeric characters (if any)
            Dim input As String = txtTotalEstimatedCost.Text
            input = String.Concat(input.Where(AddressOf Char.IsDigit))

            ' Handle cases where input length is 2 or more digits
            If input.Length > 2 Then
                ' If input is greater than 2 digits, insert the decimal point correctly
                input = input.Insert(input.Length - 2, ".")
            Else
                ' If input is less than 3 digits, assume it's a decimal fraction
                input = "0." & input.PadLeft(2, "0"c)
            End If

            ' Convert the numeric string to a Double
            Dim value As Double
            If Double.TryParse(input, value) Then
                ' Format the value with commas for thousands separator and 2 decimal places
                input = value.ToString("#,0.00")
            End If

            ' Set the formatted value back to the textbox
            txtTotalEstimatedCost.Text = input
            txtTotalEstimatedCost.SelectionStart = txtTotalEstimatedCost.Text.Length ' Keep the cursor at the end
        End If
    End Sub
    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If gbAttachments IsNot Nothing Then
            gbAttachments.BackgroundImage = resourcesManager.activeBackground
            gbAttachments.BackgroundImageLayout = ImageLayout.Stretch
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

        If ToolStrip1 IsNot Nothing Then
            ToolStrip1.BackgroundImage = resourcesManager.activeBackground
            ToolStrip1.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub

    Private Sub dtpInclusiveDatesStart_ValueChanged(sender As Object, e As EventArgs) Handles dtpInclusiveDatesStart.ValueChanged
        If dtpInclusiveDatesEnd.Value < dtpInclusiveDatesStart.Value Then
            dtpInclusiveDatesEnd.Value = dtpInclusiveDatesStart.Value
        End If

        startIncDate = dtpInclusiveDatesStart.Value
        endIncDate = dtpInclusiveDatesEnd.Value

        'setNoOfDays(startIncDate, endIncDate)

        'MessageBox.Show(shortenInclusiveDates(startIncDate, endIncDate))
    End Sub

    'Private Sub txtTotalEstimatedCost_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTotalEstimatedCost.KeyPress
    '    If Char.IsControl(e.KeyChar) Then
    '        Exit Sub
    '    End If

    '    If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
    '        e.Handled = True
    '        Exit Sub
    '    End If

    '    Dim textBox As TextBox = CType(sender, TextBox)

    '    If e.KeyChar = "."c AndAlso textBox.Text.Contains(".") Then
    '        e.Handled = True
    '        Exit Sub
    '    End If

    '    If textBox.Text.Contains(".") Then
    '        Dim parts() As String = textBox.Text.Split("."c)
    '        If parts.Length > 1 AndAlso parts(1).Length >= 2 AndAlso textBox.SelectionStart > textBox.Text.IndexOf("."c) Then
    '            e.Handled = True
    '        End If
    '    End If
    'End Sub

    Private Sub dgList_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgList.CellClick
        'MessageBox.Show(dgList.SelectedRows(0).Cells(6).Value.ToString)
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
		INNER JOIN [Transaction Table] AS trt ON trt.[Link ID] = tvo.[Link ID]
        INNER JOIN Employee AS emp ON emp.ID = tvo.[Traveler ID]
        INNER JOIN Position AS pos ON pos.ID = emp.[Position ID]
        INNER JOIN Budget AS bud ON bud.ID = tvo.[Budget ID]
        INNER JOIN Department AS dep ON dep.ID = emp.[Department ID]
        WHERE tvo.[Invoice Number] = '{dgList.CurrentRow.Cells(6).Value.ToString}'
            AND (CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) LIKE '%{txtSearch.Text}%'
            OR dep.Name LIKE '%{txtSearch.Text}%' 
            OR tvo.[Invoice Number] LIKE '%{txtSearch.Text}%' 
            OR tvo.[Inclusives Date] LIKE '%{txtSearch.Text}%')"

        clickDT = funExecuteQuery(strSQL)

        If clickDT.Rows.Count > 0 Then

            varTransactionApprovalVersion = dgList.Item("Approval Version", dgList.CurrentRow.Index).Value.ToString()
            varStatus = dgList.Item("Status", dgList.CurrentRow.Index).Value.ToString()
            varLink = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()
            varLinkID = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()

            pnlRecords.Enabled = True
            dtpInclusiveDatesStart.Value = clickDT.Rows(0)("Date Start")
            dtpInclusiveDatesEnd.Value = clickDT.Rows(0)("Date End")
            txtPurposeOfTravel.Text = clickDT.Rows(0)("Purpose")
            txtToBeVisited.Text = clickDT.Rows(0)("Place")
            txtVenueDestination.Text = clickDT.Rows(0)("Venue")
            txtTotalEstimatedCost.Text = clickDT.Rows(0)("Cost")
            'txtDocumentsRequired.Text = clickDT.Rows(0)("Required Documents")
            'cbxSourceOfFund.Text = clickDT.Rows(0)("")
            txtRemarks.Text = clickDT.Rows(0)("Remarks")
            strLinkMainID = clickDT.Rows(0)("Link ID")
            approvalOrder = dgList.Item("Approval Version", dgList.CurrentRow.Index).Value.ToString()
            approvalProgress = dgList.Item("Approval Progress", dgList.CurrentRow.Index).Value.ToString() + 1
            If varStatus = "Posted" Then
                HideApprovalButtons()
                btnPrint.Visible = True
                btnEdit.Enabled = False
                funGetReason(varStatus, lblStatus)
            ElseIf varStatus = "Rejected" Then
                lblStatus.Text = "Rejected"
                funGetReason(varStatus, lblStatus)
                btnEdit.Enabled = True
                btnPrint.Visible = True
            Else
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

            pnlRecords.Enabled = False
        Else
            MessageBox.Show("that's not right")
        End If

        'MessageBox.Show(strLinkID)
        strSQL = $"SELECT [Data Name] AS [File Name], [Data Type] AS [File Type] FROM Attachment WHERE [Link ID] = {strLinkMainID}"
        clickDT = funExecuteQuery(strSQL)
        dtAtt = clickDT

        If clickDT IsNot Nothing Then
            If dt.Rows.Count > 0 Then
                dgAttachments.DataSource = clickDT
            Else
                dgAttachments.DataSource = Nothing
                dgAttachments.Refresh()
            End If
        End If

        'strSQL = $"SELECT [Data Image] FROM Attachment WHERE [Link ID] = {strLinkID}"
        'dt = funExecuteQuery(strSQL)

        'If dt IsNot Nothing Then
        '    If dt.Rows.Count > 0 Then
        '        For i = 0 To dt.Rows.Count - 1
        '            'docMain.Add(dt.Rows(i)("Data Image"))
        '            docLoca.Add("TO-00000")
        '        Next
        '    End If
        'End If

        'strSQL =
        '    $"SELECT emp.[First Name], emp.[Middle Name], emp.[Last Name], dep.Name, bud.Name AS Budget
        '        FROM [Transaction Table] AS trt
        '        INNER JOIN Employee AS emp ON emp.ID = trt.[Requested By]
        '        INNER JOIN Department AS dep ON dep.ID = emp.[Department ID]
        '        INNER JOIN [Travel Order] AS tvo ON tvo.[Invoice Number] = trt.[Invoice Number]
        '  INNER JOIN Budget AS bud ON bud.ID = tvo.[Budget ID]
        '        WHERE trt.[Invoice Number] = '{dgList.SelectedRows(0).Cells(6).Value.ToString}'"

        strSQL = $"
            SELECT
                emp.[First Name],
                emp.[Middle Name],
                emp.[Last Name],
                dep.Name,
                bud.Name AS Budget
            FROM [Travel Order] AS tvo
            INNER JOIN Employee AS emp ON emp.ID = tvo.[Traveler ID]
            INNER JOIN Department AS dep ON dep.ID = emp.[Department ID]
            INNER JOIN Budget AS bud ON bud.ID = tvo.[Budget ID]
            WHERE tvo.[Invoice Number] = '{dgList.CurrentRow.Cells(6).Value.ToString}'
            AND (CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) LIKE '%{txtSearch.Text}%'
            OR dep.Name LIKE '%{txtSearch.Text}%' 
            OR tvo.[Invoice Number] LIKE '%{txtSearch.Text}%' 
            OR tvo.[Inclusives Date] LIKE '%{txtSearch.Text}%')
        "

        cbxOffice.DropDownStyle = ComboBoxStyle.DropDown
        cbxName.DropDownStyle = ComboBoxStyle.DropDown
        cbxSourceOfFund.DropDownStyle = ComboBoxStyle.DropDown

        clickDT = funExecuteQuery(strSQL)
        If clickDT.Rows.Count > 0 Then
            pnlRecords.Enabled = True
            cbxSourceOfFund.Text = clickDT.Rows(0)("Budget")
            cbxOffice.Text = clickDT.Rows(0)("Name")
            cbxName.Text = clickDT.Rows(0)("First Name") + " " + clickDT.Rows(0)("Middle Name") + " " + clickDT.Rows(0)("Last Name")
            pnlRecords.Enabled = False
        End If

        strSQL = $"
            SELECT
                emp.[First Name],
                emp.[Middle Name],
                emp.[Last Name],
                dep.Name,
                bud.Name AS Budget
            FROM [Travel Order] AS tvo
            INNER JOIN Employee AS emp ON emp.ID = tvo.[Traveler ID]
            INNER JOIN Department AS dep ON dep.ID = emp.[Department ID]
            INNER JOIN Budget AS bud ON bud.ID = tvo.[Budget ID]
            WHERE tvo.[Invoice Number] = '{dgList.CurrentRow.Cells(6).Value.ToString}'
            AND (CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) LIKE '%{txtSearch.Text}%'
            OR dep.Name LIKE '%{txtSearch.Text}%' 
            OR tvo.[Invoice Number] LIKE '%{txtSearch.Text}%' 
            OR tvo.[Inclusives Date] LIKE '%{txtSearch.Text}%')
        "

        clickDT = funExecuteQuery(strSQL)
        If clickDT.Rows.Count > 0 Then
            pnlRecords.Enabled = True
            cbxOffice.Text = clickDT.Rows(0)("Name")
            cbxName.Text = clickDT.Rows(0)("First Name") + " " + clickDT.Rows(0)("Middle Name") + " " + clickDT.Rows(0)("Last Name")
            pnlRecords.Enabled = False
        End If
    End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click


        If funAccess(3, "[Edit]") Then
            boolMake = True
            If dgList.CurrentRow Is Nothing Then
                MessageBox.Show("No Travel Order selected!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                'strSQL = $"
                '    SELECT att.[Data Name], att.[Data Type] FROM [Travel Order] AS tvo
                '        INNER JOIN Attachment AS att ON tvo.[Link ID] = att.[Link ID]
                '        WHERE tvo.[Invoice Number] = 'TO-00003'
                '        "

                strSQL = $"SELECT * FROM [Travel Order] WHERE [Invoice Number] = '{dgList.CurrentRow.Cells(6).Value.ToString}'"
                dt = funExecuteQuery(strSQL)

                If dt.Rows.Count > 0 Then
                    'strSQL = $"DELETE FROM [Travel Order] WHERE [Link ID] = {dt.Rows(0)("Link ID")}"
                    'dt = funExecuteQuery(strSQL)

                    strLinkMainID = dt.Rows(0)("Link ID")
                End If

                strSQL = $"SELECT * FROM Attachment WHERE [Link ID] = {strLinkMainID}"
                dt = funExecuteQuery(strSQL)

                If dt.Rows.Count > 0 Then
                    For i = 0 To dt.Rows.Count - 1
                        docLoca.Add("")
                        docChange.Add(False)
                        docName.Add(dt.Rows(i)("Data Name"))
                        docType.Add(dt.Rows(i)("Data Type"))
                    Next
                End If

                If docLoca.Count = 0 Then
                    MessageBox.Show("You can only edit Travel Orders with attachments!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                editingTravelOrder = True
                pnlAttachmentAppend.Enabled = True

                subButtonEnable(False, False, False, True, True, False)
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim deleteLinkID As Int64

        If funAccess(3, "[Delete]") Then
            If dgList.CurrentRow IsNot Nothing Then
                'MessageBox.Show(dgList.CurrentRow.Cells(6).Value.ToString)
                strSQL = $"SELECT * FROM [Travel Order] WHERE [Invoice Number] = '{dgList.CurrentRow.Cells(6).Value.ToString}'"
                dt = funExecuteQuery(strSQL)

                deleteLinkID = dt.Rows(0)("Link ID")

                strSQL = $"DELETE FROM [Travel Order] WHERE [Invoice Number] = '{dgList.CurrentRow.Cells(6).Value.ToString}'"
                dt = funExecuteQuery(strSQL)

                strSQL = $"DELETE FROM [Attachment] WHERE [Link ID] = {deleteLinkID}"
                dt = funExecuteQuery(strSQL)

                pnlDisplay.Visible = False

                MessageBox.Show($"{dgList.CurrentRow.Cells(6).Value.ToString} has been successfully deleted!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                subdatagridviewload()
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(3, "[Add]") Then
            pnlRecords.Enabled = True
            pnlAttachmentAppend.Enabled = True

            subButtonEnable(False, False, False, True, True, False)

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
            cbxName.Items.Clear()

            cbxOffice.DropDownStyle = ComboBoxStyle.DropDownList
            cbxName.DropDownStyle = ComboBoxStyle.DropDownList
            cbxSourceOfFund.DropDownStyle = ComboBoxStyle.DropDownList

            gbList.Enabled = False

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subButtonEnable(True, True, True, False, False, True)

        boolMake = False
        removeAllValues()
        editingTravelOrder = False

        docLoca.Clear()
        docChange.Clear()
        dtAtt.Clear()

        dgAttachments.DataSource = Nothing
        dgAttachments.Refresh()

        dgList.ClearSelection()
        dgList.CurrentCell = Nothing

        pnlRecords.Enabled = False
        pnlAttachmentAppend.Enabled = False
        gbList.Enabled = True

        strLinkMainID = 0
    End Sub

    Private Sub dtpInclusiveDatesEnd_ValueChanged(sender As Object, e As EventArgs) Handles dtpInclusiveDatesEnd.ValueChanged
        If dtpInclusiveDatesEnd.Value < dtpInclusiveDatesStart.Value Then
            dtpInclusiveDatesStart.Value = dtpInclusiveDatesEnd.Value
        End If

        startIncDate = dtpInclusiveDatesStart.Value
        endIncDate = dtpInclusiveDatesEnd.Value

        'setNoOfDays(startIncDate, endIncDate)

        'MessageBox.Show(shortenInclusiveDates(startIncDate, endIncDate))
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        removeAllValues()
        Me.Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim travelerID, budgetID, departmentID As Integer
        Dim strLinkID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")
        connectionSQL.Close()
        Dim transaction As SqlTransaction
        Dim saveDT As DataTable

        connectionSQL.Open()
        transaction = connectionSQL.BeginTransaction()

        If editingTravelOrder Then
            '
            'MessageBox.Show(docLoca.Count)
            'MessageBox.Show(docChange.Count)
            'For Each i In docLoca
            '    MessageBox.Show(i)
            '    MessageBox.Show("a")
            'Next
            'For Each i In docChange
            '    MessageBox.Show(i)
            '    MessageBox.Show("b")
            'Next
            'For Each i In docName
            '    MessageBox.Show(i)
            '    MessageBox.Show("c")
            'Next
            'For Each i In docType
            '    MessageBox.Show(i)
            '    MessageBox.Show("d")
            'Next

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

            dgAttachments.DataSource = Nothing
            dgAttachments.Refresh()

            dgList.ClearSelection()
            dgList.CurrentCell = Nothing

            pnlRecords.Enabled = False
            pnlAttachmentAppend.Enabled = False
            gbList.Enabled = True

            strLinkMainID = 0

            MessageBox.Show("Travel Order updated!")
        Else
            connectionSQL.Close()
            If isInfoPass() Then
                strSQL = $"SELECT * FROM Department ORDER BY ID OFFSET {cbxOffice.SelectedIndex} ROWS FETCH NEXT 1 ROW ONLY"
                saveDT = funExecuteQuery(strSQL)
                If saveDT.Rows.Count > 0 Then
                    departmentID = saveDT.Rows(0)("ID")
                End If

                strSQL = $"SELECT * FROM Employee WHERE [Department ID] = {departmentID} ORDER BY ID OFFSET {cbxName.SelectedIndex} ROWS FETCH NEXT 1 ROW ONLY"
                saveDT = funExecuteQuery(strSQL)
                If saveDT.Rows.Count > 0 Then
                    travelerID = saveDT.Rows(0)("ID")
                End If

                strSQL = $"SELECT * FROM Budget ORDER BY ID OFFSET {cbxSourceOfFund.SelectedIndex} ROWS FETCH NEXT 1 ROW ONLY"
                saveDT = funExecuteQuery(strSQL)
                If saveDT.Rows.Count > 0 Then
                    budgetID = saveDT.Rows(0)("ID")
                End If

                'MessageBox.Show($"Your information is a passed!")
                strSQL = $"
            INSERT INTO [Travel Order] 
             ([Link ID], 
             [Invoice Number],
             [Created By], 
             [Traveler ID], 
             [Budget ID], 
             [Date Created], 
             [Date Start], 
             [Date End], 
             [No. of Days], 
             [Inclusives Date], 
             Purpose, 
             Place, 
             Venue, 
             Cost, 
             Remarks, 
             Plane, 
             Vessels, 
             PUV, 
             [Service Vehicle], 
             [Rented Vehicle], [Approval Progress], [Approval Version]) 
            VALUES 
             ({strLinkID},
             '{makeNewInvoiceNumber()}',
             {lngUser},
             {travelerID},
             {budgetID},
             GETDATE(),
             '{dtpInclusiveDatesStart.Value}',
             '{dtpInclusiveDatesEnd.Value}',
             {setNoOfDays(dtpInclusiveDatesEnd.Value, dtpInclusiveDatesStart.Value)},
             '{shortenInclusiveDates(dtpInclusiveDatesEnd.Value, dtpInclusiveDatesStart.Value)}',
             '{txtPurposeOfTravel.Text}',
             '{txtToBeVisited.Text}',
             '{txtVenueDestination.Text}',
             {Decimal.Parse(txtTotalEstimatedCost.Text)},
             '{txtRemarks.Text}',
             {Convert.ToInt16(chbxTransportationPlane.Checked)},
             {Convert.ToInt16(chbxTransportationShipBoat.Checked)},
             {Convert.ToInt16(chbxTransportationPUV.Checked)},
             {Convert.ToInt16(chbxTransportationServiceVehicle.Checked)},
             {Convert.ToInt16(chbxVehicleForRent.Checked)}, 0, {getLatestApprovalVersion()})
                     "

                'ADD TRAVEL ORDER HERE
                'MessageBox.Show(strSQL)
                saveDT = funExecuteQuery(strSQL)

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
	                    ,'{makeNewInvoiceNumber()}'
	                    ,1
	                    ,'{strUser}'
	                    ,GETDATE()
	                    ,0
	                    ,{getLatestApprovalVersion()}
                        ,{getTotalCost()}
	                    )
                "
                saveDT = funExecuteQuery(strSQL)

                If dgAttachments.Rows.Count > 0 Then
                    For i = 0 To dgAttachments.Rows.Count - 1
                        If docLoca(i) = Nothing Then
                            strSQL = $"
                        INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type])
                        VALUES ({strLinkID}, NULL, '{dgAttachments.Rows(i).Cells(0).Value.ToString}', '{dgAttachments.Rows(i).Cells(1).Value.ToString}')
                                "

                            saveDT = funExecuteQuery(strSQL)
                            'MessageBox.Show(strSQL)
                        Else
                            strSQL = $"
                        INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type])
                        VALUES ({strLinkID}, @DataImage, '{dgAttachments.Rows(i).Cells(0).Value.ToString}', '{dgAttachments.Rows(i).Cells(1).Value.ToString}')
                                "

                            connectionSQL = New SqlConnection(strConnection)
                            commandSQL = New SqlCommand(strSQL, connectionSQL)

                            'We are passing File Name and Image byte data as sql parameters.
                            commandSQL.Parameters.Add(New SqlParameter("@DataImage", DirectCast(File.ReadAllBytes(docLoca(i)), Object)))

                            'Execute the Query
                            connectionSQL.Open()
                            commandSQL.ExecuteNonQuery()
                            connectionSQL.Close()

                            strSQL = $"
                            
                        "

                            'dt = funExecuteQuery(strSQL)
                            'MessageBox.Show(strSQL)
                        End If

                        'ADD TRAVEL ATTACHMENTS HERE
                        'MessageBox.Show(strSQL)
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

                dgAttachments.DataSource = Nothing
                dgAttachments.Refresh()

                pnlRecords.Enabled = False
                pnlAttachmentAppend.Enabled = False
                gbList.Enabled = True

                subdatagridviewload()
            Else
                MessageBox.Show($"Invalid Information!")
            End If
        End If
    End Sub
    Private Function getTotalCost() As Decimal
        ' Ensure the input values are valid
        If Not IsNumeric(txtTotalEstimatedCost.Text) Then
            Return 0 ' or handle error, as needed
        End If

        ' Get the values
        Dim startDate As DateTime = dtpInclusiveDatesStart.Value
        Dim endDate As DateTime = dtpInclusiveDatesEnd.Value
        Dim totalEstimatedCost As Decimal = Convert.ToDecimal(txtTotalEstimatedCost.Text)

        ' Calculate the difference in days
        Dim dateDifference As Integer = (endDate - startDate).Days

        ' Ensure the difference is not negative
        If dateDifference < 0 Then
            Return 0 ' or handle error if needed
        End If

        ' Calculate total cost (days difference * cost per day)
        Dim totalCost As Decimal = dateDifference * totalEstimatedCost

        ' Return the calculated total cost
        Return totalCost
    End Function


    Private Sub btnRemoveDoc_Click(sender As Object, e As EventArgs) Handles btnRemoveDoc.Click
        dgAttachments.ClearSelection()

        For i = 0 To dgAttachments.Rows.Count - 1
            If dgAttachments.Rows(i).Cells(0).Value.ToString = txtDocumentsRequired.Text Then
                'MessageBox.Show($"The index is a {i}")
                dgAttachments.Rows.RemoveAt(i)
                docLoca.RemoveAt(i)
                Exit For
            End If
        Next
    End Sub

    Private Sub dgAttachments_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgAttachments.CellClick
        'MessageBox.Show($"{dgAttachments.CurrentRow.Cells(0).Value.ToString}")
        OpenFileDialog.Reset()
        txtFileToUpload.Text = ""
        txtDocumentsRequired.Text = dgAttachments.CurrentRow.Cells(0).Value.ToString
    End Sub

    Private Sub cbxOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxOffice.SelectedIndexChanged
        intTemp = 0

        cbxName.Text = ""

        strSQL = $"SELECT ID FROM Department ORDER BY ID OFFSET {cbxOffice.SelectedIndex} ROWS FETCH NEXT 1 ROWS ONLY"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            intTemp = dt.Rows(0)("ID")
        End If

        If intTemp > 0 Then
            strSQL = $"SELECT emp.[First Name], emp.[Middle Name], emp.[Last Name] FROM Employee AS emp INNER JOIN Department AS dep ON emp.[Department ID] = dep.ID WHERE dep.ID = {intTemp}"
            dt = funExecuteQuery(strSQL)

            cbxName.Items.Clear()
            If dt.Rows.Count > 0 Then
                For i = 0 To dt.Rows.Count - 1
                    cbxName.Items.Add($"{dt.Rows(i)("First Name")} {dt.Rows(i)("Middle Name")} {dt.Rows(i)("Last Name")}")
                Next
            End If
        End If

        intTemp = Nothing
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subdatagridviewload()
    End Sub

    Private Sub btnRemoveFile_Click(sender As Object, e As EventArgs) Handles btnRemoveFile.Click
        pnlDisplay.Visible = False
    End Sub

    Private Sub btnAttachFile_Click(sender As Object, e As EventArgs) Handles btnAttachFile.Click
        Dim strLinkID As Int64

        If dgAttachments.CurrentRow IsNot Nothing And dgList.CurrentRow IsNot Nothing Then

            strSQL = $"SELECT * FROM [Travel Order] WHERE [Invoice Number] = '{dgList.CurrentRow.Cells(6).Value.ToString}'"
            dt = funExecuteQuery(strSQL)

            If dt.Rows.Count > 0 Then
                strLinkID = dt.Rows(0)("Link ID")
            End If

            strSQL = $"SELECT [Data Image], [Data Type] FROM Attachment WHERE [Link ID] = {strLinkID} AND [Data Name] = '{dgAttachments.CurrentRow.Cells(0).Value.ToString}'"
            dt = funExecuteQuery(strSQL)

            If dt.Rows.Count > 0 Then
                If dt.Rows(0)("Data Type") = "" Then
                    MessageBox.Show("No appended document!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    bytImageData = dt.Rows(0)("Data Image")
                    subPreview(dt.Rows(0)("Data Type"))
                End If
            End If
        Else
            MessageBox.Show("No attachments selected!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Function subPreview(strFileType As String)
        If strFileType = ".pdf" Then
            pbDisplay.Visible = False
            pnlDisplay.Visible = True
            pbDisplay.Dock = DockStyle.Top
            'pnlDisplay.Dock = DockStyle.Fill

            If File.Exists(Application.StartupPath & "\Temp\TVO_Display") Then
                File.Delete(Application.StartupPath & "\Temp\TVO_Display")
            End If

            File.WriteAllBytes("Temp\TVO_Display", bytImageData)

            AxAcroPDF.src = Application.StartupPath & "\Temp\TVO_Display"
            'pnlPDF.Enabled = False

            System.Threading.Thread.Sleep(500)
            pnlDisplay.Enabled = False

            pnlDisplay.Enabled = True
        Else
            pnlDisplay.Visible = False
            pbDisplay.Visible = True
            'pnlDisplay.Dock = DockStyle.Top
            pbDisplay.Dock = DockStyle.Fill
            Dim bytData As Byte() = bytImageData

            If strFileType = ".txt" Then
                bytData = File.ReadAllBytes(Application.StartupPath & "\Default Image\Text.png")
            ElseIf strFileType = ".ppt" Or
                    strFileType = ".pptx" Then
                bytData = File.ReadAllBytes(Application.StartupPath & "\Default Image\Power Point.png")
            ElseIf strFileType = ".doc" Or
                    strFileType = ".docm" Or
                    strFileType = ".docx" Or
                    strFileType = ".dot" Or
                    strFileType = ".dotm" Or
                    strFileType = ".dotx" Or
                    strFileType = ".htm" Or
                    strFileType = ".html" Or
                    strFileType = ".mht" Or
                    strFileType = ".mhtml" Or
                    strFileType = ".odt" Or
                    strFileType = ".rtf" Or
                    strFileType = ".wps" Or
                    strFileType = ".xml" Or
                    strFileType = ".xps" Then
                bytData = File.ReadAllBytes(Application.StartupPath & "\Default Image\Word.png")
            ElseIf strFileType = ".csv" Or
                    strFileType = ".dbf" Or
                    strFileType = ".dif" Or
                    strFileType = ".ods" Or
                    strFileType = ".prn" Or
                    strFileType = ".slk" Or
                    strFileType = ".xla" Or
                    strFileType = ".xlam" Or
                    strFileType = ".xls" Or
                    strFileType = ".xlsb" Or
                    strFileType = ".xlsm" Or
                    strFileType = ".xlsx" Or
                    strFileType = ".xlt" Or
                    strFileType = ".xltm" Or
                    strFileType = ".xltx" Or
                    strFileType = ".xlw" Then
                bytData = File.ReadAllBytes(Application.StartupPath & "\Default Image\Excel.png")
            ElseIf strFileType <> ".jpg" And
                strFileType <> ".jpeg" And
                strFileType <> ".png" And
                strFileType <> ".gif" Then
                bytData = File.ReadAllBytes(Application.StartupPath & "\Default Image\Default Image.png")
            End If

            Dim memorybits As New MemoryStream(bytData)
            Dim bitmap As New Bitmap(memorybits)
            pbDisplay.Image = bitmap
        End If
    End Function

    Private Sub btnDownloadFile_Click(sender As Object, e As EventArgs) Handles btnDownloadFile.Click
        Me.Cursor = Cursors.WaitCursor

        Try
            If Not bytImageData Is Nothing Then

                If File.Exists(Application.StartupPath & "\Temp\TVO_Display") Then
                    File.WriteAllBytes("Temp\TVO_Display", bytImageData)

                    Process.Start("Temp\TVO_Display")
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If funAccess(lngAccessID, "[Print]") Then

            subTriggerButtonPrint(dgList)
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If (OpenFileDialog.ShowDialog() = DialogResult.OK) Then
            txtFileToUpload.Text = OpenFileDialog.FileName
        Else  'Cancel                
            Exit Sub
        End If
    End Sub

    Private Sub btnAppendDoc_Click(sender As Object, e As EventArgs) Handles btnAppendDoc.Click
        Dim repeatExist = False
        Dim haveUpdated = False
        For i = 0 To dgAttachments.Rows.Count - 1
            If dgAttachments.Rows(i).Cells(0).Value.ToString = txtDocumentsRequired.Text Then
                haveUpdated = True
                repeatExist = True
                If Not txtFileToUpload.Text = "" Then
                    If OpenFileDialog.CheckFileExists Then
                        dtAtt.Rows(i)("File Name") = txtDocumentsRequired.Text
                        dtAtt.Rows(i)("File Type") = Path.GetExtension(OpenFileDialog.FileName)
                        docLoca(i) = (OpenFileDialog.FileName)
                        If editingTravelOrder Then
                            docChange(i) = True
                            docType(i) = Path.GetExtension(OpenFileDialog.FileName)
                        End If

                        boolDataGridViewCellClick = False
                        dgAttachments.DataSource = dtAtt
                        boolDataGridViewCellClick = True

                        OpenFileDialog.Reset()
                    End If
                Else
                    dtAtt.Rows(i)("File Name") = txtDocumentsRequired.Text
                    dtAtt.Rows(i)("File Type") = ""
                    docLoca(i) = ""
                    If editingTravelOrder Then
                        docChange(i) = True
                        docType(i) = ""
                    End If

                    boolDataGridViewCellClick = False
                    dgAttachments.DataSource = dtAtt
                    boolDataGridViewCellClick = True
                End If
            End If
        Next
        If Not repeatExist Then
            If Not txtDocumentsRequired.Text = "" Then
                If Not txtFileToUpload.Text = "" Then
                    If OpenFileDialog.CheckFileExists Then
                        'MessageBox.Show($"File name is a {OpenFileDialog.FileName}")
                        'MessageBox.Show($"Title is a {OpenFileDialog.SafeFileName}")
                        'MessageBox.Show($"Extension is a {Path.GetExtension(OpenFileDialog.FileName)}")

                        'dtAtt.Rows.Add(OpenFileDialog.SafeFileName, Path.GetExtension(OpenFileDialog.FileName))
                        dtAtt.Rows.Add(txtDocumentsRequired.Text, Path.GetExtension(OpenFileDialog.FileName))
                        docLoca.Add(OpenFileDialog.FileName)

                        boolDataGridViewCellClick = False
                        dgAttachments.DataSource = dtAtt
                        boolDataGridViewCellClick = True

                        OpenFileDialog.Reset()
                    End If
                Else
                    dtAtt.Rows.Add(txtDocumentsRequired.Text, "")
                    docLoca.Add("")

                    boolDataGridViewCellClick = False
                    dgAttachments.DataSource = dtAtt
                    boolDataGridViewCellClick = True
                End If
            Else
                MessageBox.Show("Please enter a name for the required document!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            'Else
            '    MessageBox.Show($"Document Name already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        ElseIf txtDocumentsRequired.Text = "" And Not haveUpdated Then
            MessageBox.Show("File Name doesn't exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        ElseIf Not haveUpdated Then
            MessageBox.Show("You cannot add any new documents to existing Travel Orders!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub



    Private Sub subdatagridviewload()
        'Dim parameters() As SqlParameter
        'Dim condition As String = "SELECT
        ' dep.Name AS Office,
        ' trt.[Invoice Date] AS [Date of Filing],
        ' trt.[Invoice Number] AS [Travel Order No.],
        ' CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) AS [Full Name],
        ' pos.Name AS [Position/Designation],
        ' tvo.[Inclusives Date] AS [Inclusive Dates],
        ' tvo.[No. of Days]
        'FROM [Transaction Table] AS trt
        'INNER JOIN Employee AS emp ON emp.ID = trt.[Requested By]
        'INNER JOIN Department AS dep ON dep.ID = emp.[Department ID]
        'INNER JOIN Position AS pos ON pos.ID = emp.[Position ID]
        'INNER JOIN [Travel Order] AS tvo ON tvo.[Invoice Number] = trt.[Invoice Number]"

        Dim condition As String = $"SELECT 
tvo.[Link ID], trt.Status, trt.[Approval Progress], trt.[Approval Version],	      
dep.Name AS Office,
	        tvo.[Date Created] AS [Date of Filing],
	        tvo.[Invoice Number] AS [Travel Order No.],
	        CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) AS [Full Name],
	        pos.Name AS [Position/Designation],
	        tvo.[Inclusives Date] AS [Inclusive Dates],
	        tvo.[No. of Days]
        FROM [Travel Order] AS tvo
		INNER JOIN [Transaction Table] AS trt ON trt.[Link ID] = tvo.[Link ID]
        INNER JOIN Employee AS emp ON emp.ID = tvo.[Traveler ID]
        INNER JOIN Department AS dep ON dep.ID = emp.[Department ID]
        INNER JOIN Position AS pos ON pos.ID = emp.[Position ID]
        WHERE CONCAT(emp.[First Name], ' ', emp.[Middle Name], ' ', emp.[Last Name]) LIKE '%{txtSearch.Text}%'
         OR dep.Name LIKE '%{txtSearch.Text}%' 
         OR tvo.[Invoice Number] LIKE '%{txtSearch.Text}%' 
         OR tvo.[Inclusives Date] LIKE '%{txtSearch.Text}%'
        ORDER BY tvo.ID"

        'dt = funExecuteQueryImage(strSQL, parameters)
        dt = funExecuteQuery(condition)

        boolDataGridViewCellClick = False
        dgList.DataSource = dt
        boolDataGridViewCellClick = True
        'subDataGridViewCellClick()

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False, True)
            If lngDataGridIndex < dt.Rows.Count Then
                dgList.CurrentCell = dgList.Rows(lngDataGridIndex).Cells(6)
            End If

        Else
            subButtonEnable(True, False, False, False, False, True)
            ' Handle case when dtAttachments.Rows.Count <= 0
        End If
        subArrangeGrid()

    End Sub
    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White


            .Columns("Link ID").Visible = False
            .Columns("Approval Progress").Visible = False
            .Columns("Approval Version").Visible = False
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

        cbxOffice.DropDownStyle = ComboBoxStyle.DropDown
        cbxName.DropDownStyle = ComboBoxStyle.DropDown
        cbxSourceOfFund.DropDownStyle = ComboBoxStyle.DropDown

        cbxOffice.Text = ""
        cbxName.Text = ""
        cbxSourceOfFund.Text = ""

        dtpInclusiveDatesStart.Value = DateTime.Now
        dtpInclusiveDatesEnd.Value = DateTime.Now

        txtPurposeOfTravel.Text = ""
        txtToBeVisited.Text = ""
        txtVenueDestination.Text = ""
        txtTotalEstimatedCost.Text = "0.00"

        txtDocumentsRequired.Text = ""
        txtRemarks.Text = ""
        txtFileToUpload.Text = ""

        chbxTransportationPlane.Checked = False
        chbxTransportationShipBoat.Checked = False
        chbxTransportationPUV.Checked = False
        chbxVehicleForRent.Checked = False
        chbxTransportationServiceVehicle.Checked = False

        If docLoca IsNot Nothing Then
            docLoca.Clear()
        End If
        If docMain IsNot Nothing Then
            docMain.Clear()
        End If
        If docName IsNot Nothing Then
            docName.Clear()
        End If
        If docType IsNot Nothing Then
            docType.Clear()
        End If
    End Function

    Private Function isInfoPass() As Boolean
        Dim passValue = True

        If cbxOffice.Text = "" Then
            passValue = False
        End If
        If cbxName.Text = "" Then
            passValue = False
        End If
        If cbxSourceOfFund.Text = "" Then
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
        If txtTotalEstimatedCost.Text = "" Then
            passValue = False
        End If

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
        Dim newInvoiceNumber As String = "invoice number test"
        Dim prefixNumber As String() = {"00000", "0000", "000", "00", "0", ""}
        Dim newInvoiceValue

        strSQL = "SELECT * FROM [Document Type] WHERE Code = 'TO'"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            newInvoiceValue = dt.Rows(0)("Current Number") + 1

            If newInvoiceValue < 10 Then
                newInvoiceNumber = dt.Rows(0)("Prefix") + "-" + prefixNumber(1).ToString + newInvoiceValue.ToString
            ElseIf newInvoiceValue < 100 Then
                newInvoiceNumber = dt.Rows(0)("Prefix") + "-" + prefixNumber(2).ToString + newInvoiceValue.ToString
            ElseIf newInvoiceValue < 1000 Then
                newInvoiceNumber = dt.Rows(0)("Prefix") + "-" + prefixNumber(3).ToString + newInvoiceValue.ToString
            ElseIf newInvoiceValue < 10000 Then
                newInvoiceNumber = dt.Rows(0)("Prefix") + "-" + prefixNumber(4).ToString + newInvoiceValue.ToString
            ElseIf newInvoiceValue < 100000 Then
                newInvoiceNumber = dt.Rows(0)("Prefix") + "-" + prefixNumber(5).ToString + newInvoiceValue.ToString
            End If
        End If

        'strSQL = "SELECT MAX(ID) AS [Max Number] FROM [Travel Order]"
        'dt = funExecuteQuery(strSQL)

        'If dt.Rows.Count > 0 Then
        '    newInvoiceValue = dt.Rows(0)("Max Number") + 1

        '    If newInvoiceValue < 10 Then
        '        newInvoiceNumber = "TO-" + prefixNumber(1).ToString + newInvoiceValue.ToString
        '    ElseIf newInvoiceValue < 100 Then
        '        newInvoiceNumber = "TO-" + prefixNumber(2).ToString + newInvoiceValue.ToString
        '    ElseIf newInvoiceValue < 1000 Then
        '        newInvoiceNumber = "TO-" + prefixNumber(3).ToString + newInvoiceValue.ToString
        '    ElseIf newInvoiceValue < 10000 Then
        '        newInvoiceNumber = "TO-" + prefixNumber(4).ToString + newInvoiceValue.ToString
        '    ElseIf newInvoiceValue < 100000 Then
        '        newInvoiceNumber = "TO-" + prefixNumber(5).ToString + newInvoiceValue.ToString
        '    End If
        'Else
        '    newInvoiceNumber = "TO-00001"
        'End If

        Return newInvoiceNumber & "-" & userDepartmentCode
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


                ElseIf btnApprove.Text = "Approve" Then
                    If numberofApproverperSequence = 0 Then

                    Else
                        approvalProgress -= 1
                    End If

                    apArUpdateCommand = "UPDATE [Transaction Table] SET " &
                                    "[Approval Progress] = @DocumentType " &
                                    "WHERE [Link ID] = @ID"
                End If

                Dim apArUpdateParameters As SqlParameter() = {
                New SqlParameter("@ID", dgList.Item(0, dgList.CurrentRow.Index).Value),
                New SqlParameter("@DocumentType", approvalProgress)
            }
                'test error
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
                subdatagridviewload()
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