Imports System.Data.SqlClient
Imports System.IO
Imports System.Text

Imports System.Windows.Documents

Public Class frmMain
    Dim DisbursementStatus As String = "Posted"
    Dim ObligationStatus As String = "Requested"
    Dim TravelOrderStatus As String = ""
    Dim strSQL As String
    Dim dt, dtMain As DataTable
    Dim imgBytes As Byte()
    Dim imgDefault As Image = Image.FromFile(Application.StartupPath & "\Temp\27002.jpg")
    Dim boolDataGridViewCellClick As Boolean
    Dim varAPAR, varLink As String
    Dim approverListDisbursement As New StringBuilder()
    Dim approverListObligation As New StringBuilder()
    Dim approverListTravel As New StringBuilder()
    Dim approvedListDisbursement As New StringBuilder()
    Dim approvedListObligation As New StringBuilder()
    Dim approvedListTravel As New StringBuilder()
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        StartUpdatingTime()
        subWelcomeUser()
        RBAll.Visible = False
        RBSelf.Checked = True
        subArrangeGrid()
        validateAll()

        UpdateApprovalNotification()
    End Sub
    Private Sub validateAll()
        If {1, 2, 3, 4}.Contains(userDepartmentID) Then
            RBAll.Visible = True
        Else
            RBAll.Visible = False
        End If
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
            Dim rejectedColor As Color = Color.Red
            Dim textColor As Color = Color.White

            ' Start painting the cell background
            e.PaintBackground(e.CellBounds, True)

            ' Initialize variables for text drawing
            Dim textX As Integer = e.CellBounds.Left + 4 ' Padding from the left
            Dim textY As Integer = e.CellBounds.Top + (e.CellBounds.Height - e.CellStyle.Font.Height) \ 2 ' Center vertically

            Using postedBrush As New SolidBrush(postedColor), pendingBrush As New SolidBrush(pendingColor), rejectedBrush As New SolidBrush(rejectedColor), textBrush As New SolidBrush(textColor)
                For Each part As String In parts
                    ' Choose background color based on the part text
                    Dim bgBrush As SolidBrush

                    If part.Contains("Posted") AndAlso Not part.Contains("Disbursement Pending") Then
                        bgBrush = postedBrush
                    ElseIf part.Contains("Rejected") OrElse part.Contains("Disbursement Rejected") Then
                        bgBrush = rejectedBrush
                    Else
                        bgBrush = pendingBrush
                    End If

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
    Private Sub dgItemList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            approverListDisbursement.Clear()
            approverListObligation.Clear()
            approverListTravel.Clear()
            varAPAR = dgList.Item("AP AR", dgList.CurrentRow.Index).Value.ToString()
            varLink = dgList.Item("Link ID", dgList.CurrentRow.Index).Value.ToString()

            Select Case varAPAR
                Case "Travel Order"
                    subClickTravelOrder()
                Case "Obligation Request"
                    subClickObligationRequest()
                Case "Disbursement Voucher"
                    subClickDisbursementVoucher()

            End Select
        End If
    End Sub

    Private Sub subClickTravelOrder()
        Dim strTravel As String = "Select a.Status As [Travel], a.[Link ID] As [Travel Link ID], a.[Approval Version] As [Travel Version], e.Cost As [Travel Total], " &
                              "b.Status As [Obligation], b.[Link ID] As [Obligation Request Link ID], b.[Approval Version] As [Obligation Version], b.Total As [Obligation Total], " &
                              "c.Status As [Disbursement], c.[Link ID] As [Disbursement Link ID], c.[Approval Version] As [Disbursement Version], c.Total As [Disbursement Total], " &
                              "d.[Department ID] As [Travel Dept], f.[Department ID] As [Obligation Dept]" &
                              "From [Transaction Table] As a " &
                              "Left Join [Transaction Table] As b On a.[Link ID] = b.[Travel Link] " &
                              "Left Join [Transaction Table] As c On b.[Invoice Number] = c.[Obligation Request Number] " &
                              "Left Join [Employee] As d on a.[Requested By] = d.ID " &
                              "Left Join [Employee] As f on b.[Requested By] = f.ID " &
                              "Left Join [Travel Order] As e on a.[Link ID] = e.[Link ID] " &
                              "Where a.[Link ID] = @LinkID"

        Dim parameters As SqlParameter() = {New SqlParameter("@LinkID", varLink)}
        Dim dtClick As DataTable = funExecuteQueryImage(strTravel, parameters)
        travelAnimation(dtClick)
    End Sub

    Private Sub subClickObligationRequest()
        Dim strObligation As String = "Select a.Status As [Travel], a.[Link ID] As [Travel Link ID], a.[Approval Version] As [Travel Version], e.Cost As [Travel Total], " &
                                  "b.Status As [Obligation], b.[Link ID] As [Obligation Request Link ID], b.[Approval Version] As [Obligation Version], b.Total As [Obligation Total], " &
                                  "c.Status As [Disbursement], c.[Link ID] As [Disbursement Link ID], c.[Approval Version] As [Disbursement Version], c.Total As [Disbursement Total], " &
                               "d.[Department ID] As [Travel Dept], f.[Department ID] As [Obligation Dept] " &
                                  "From [Transaction Table] As b " &
                                  "Left Join [Transaction Table] As a On b.[Travel Link] = a.[Link ID] " &
                                  "Left Join [Transaction Table] As c On b.[Invoice Number] = c.[Obligation Request Number] " &
                                            "Left Join [Employee] As d on a.[Requested By] = d.ID " &
                              "Left Join [Employee] As f on b.[Requested By] = f.ID " &
                                                                 "Left Join [Travel Order] As e on a.[Link ID] = e.[Link ID] " &
                                  "Where b.[Link ID] = @LinkID"

        Dim parameters As SqlParameter() = {New SqlParameter("@LinkID", varLink)}
        Dim dtClick As DataTable = funExecuteQueryImage(strObligation, parameters)
        travelAnimation(dtClick)
    End Sub

    Private Sub subClickDisbursementVoucher()
        Dim strDisbursement As String = "Select a.Status As [Travel], a.[Link ID] As [Travel Link ID], a.[Approval Version] As [Travel Version], e.Cost As [Travel Total]," &
                                    "b.Status As [Obligation], b.[Link ID] As [Obligation Request Link ID], b.[Approval Version] As [Obligation Version], b.Total As [Obligation Total], " &
                                    "c.Status As [Disbursement], c.[Link ID] As [Disbursement Link ID], c.[Approval Version] As [Disbursement Version], c.Total As [Disbursement Total], " &
                                      "d.[Department ID] As [Travel Dept], f.[Department ID] As [Obligation Dept]" &
                                    "From [Transaction Table] As c " &
                                    "Left Join [Transaction Table] As b On c.[Obligation Request Number] = b.[Invoice Number] " &
                                    "Left Join [Transaction Table] As a On b.[Travel Link] = a.[Link ID] " &
                                                              "Left Join [Employee] As d on a.[Requested By] = d.ID " &
                              "Left Join [Employee] As f on b.[Requested By] = f.ID " &
                                                                   "Left Join [Travel Order] As e on a.[Link ID] = e.[Link ID] " &
                                    "Where c.[Link ID] = @LinkID"

        Dim parameters As SqlParameter() = {New SqlParameter("@LinkID", varLink)}
        Dim dtClick As DataTable = funExecuteQueryImage(strDisbursement, parameters)
        travelAnimation(dtClick)
    End Sub
    Private Sub travelAnimation(dtStream As DataTable)

        Dim travel As String = If(IsDBNull(dtStream.Rows(0)("Travel")), "", dtStream.Rows(0)("Travel").ToString())
        Dim obligation As String = If(IsDBNull(dtStream.Rows(0)("Obligation")), "", dtStream.Rows(0)("Obligation").ToString())
        Dim disbursement As String = If(IsDBNull(dtStream.Rows(0)("Disbursement")), "", dtStream.Rows(0)("Disbursement").ToString())

        Dim travelLink As String = If(IsDBNull(dtStream.Rows(0)("Travel Link ID")), "", dtStream.Rows(0)("Travel Link ID").ToString())
        Dim obligationLink As String = If(IsDBNull(dtStream.Rows(0)("Obligation Request Link ID")), "", dtStream.Rows(0)("Obligation Request Link ID").ToString())
        Dim disbursementLink As String = If(IsDBNull(dtStream.Rows(0)("Disbursement Link ID")), "", dtStream.Rows(0)("Disbursement Link ID").ToString())

        Dim travelVersion As String = If(IsDBNull(dtStream.Rows(0)("Travel Version")), "", dtStream.Rows(0)("Travel Version").ToString())
        Dim obligationVersion As String = If(IsDBNull(dtStream.Rows(0)("Obligation Version")), "", dtStream.Rows(0)("Obligation Version").ToString())
        Dim disbursementVersion As String = If(IsDBNull(dtStream.Rows(0)("Disbursement Version")), "", dtStream.Rows(0)("Disbursement Version").ToString())

        Dim travelTotal As Decimal = If(IsDBNull(dtStream.Rows(0)("Travel Total")), 0, dtStream.Rows(0)("Travel Total").ToString())
        Dim obligationTotal As Decimal = If(IsDBNull(dtStream.Rows(0)("Obligation Total")), 0, dtStream.Rows(0)("Obligation Total").ToString())
        Dim disbursementTotal As Decimal = If(IsDBNull(dtStream.Rows(0)("Disbursement Total")), 0, dtStream.Rows(0)("Disbursement Total").ToString())

        Dim travelDept As String = If(IsDBNull(dtStream.Rows(0)("Travel Dept")), "", dtStream.Rows(0)("Travel Dept").ToString())
        Dim obligationDept As String = If(IsDBNull(dtStream.Rows(0)("Obligation Dept")), "", dtStream.Rows(0)("Obligation Dept").ToString())
        If Not travel = "" Then
            travelElements(True)

            lblTravelApprovers.Text = findListedApproversTravel(travelLink, travelVersion, "Travel Order", funNumberofSequence("Travel Order", travelVersion), travelTotal, travelDept)
            findListedApprovedTravel(travelLink, travelVersion, "Travel Order", funNumberofSequence("Travel Order", travelVersion), travelTotal)
        Else
            travelElements(False)
        End If


        If Not obligation = "" Then
            obligationElements(True)
            lblObligationApprovers.Text = findListedApproversObligation(obligationLink, obligationVersion, "Obligation Request", funNumberofSequence("Obligation Request", obligationVersion), obligationTotal, obligationDept)
            findListedApprovedObligation(obligationLink, obligationVersion, "Obligation Request", funNumberofSequence("Obligation Request", obligationVersion), obligationTotal)
        Else
            obligationElements(False)
        End If


        If Not disbursement = "" Then
            disbursementElements(True)
            lblDisbursementApprovers.Text = findListedApproversDisbursement(disbursementLink, disbursementVersion, "Disbursement Voucher", funNumberofSequence("Disbursement Voucher", disbursementVersion), disbursementTotal)
            findListedApprovedDisbursement(disbursementLink, disbursementVersion, "Disbursement Voucher", funNumberofSequence("Disbursement Voucher", disbursementVersion), disbursementTotal)

        Else

            disbursementElements(False)
        End If


    End Sub

    Private Function funNumberofSequence(doctype As String, version As String) As Integer
        Try
            Dim query As String = "
    SELECT a.ID 
    FROM [Approval Matrix] AS a 
    INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID 
    WHERE a.Active = 1 
    AND LOWER(b.[Name]) LIKE @Doctype 
    AND a.[Version] = @Version"

            ' Include wildcards in the parameter value itself
            Dim parameters As SqlParameter() = {
    New SqlParameter("@Doctype", "%" & doctype.ToLower() & "%"),
    New SqlParameter("@Version", version)
}

            Dim dt As DataTable = funExecuteQueryImage(query, parameters)

            Return dt.Rows.Count

        Catch ex As Exception
            Return 0
        End Try
    End Function
    Private Function findListedApproversDisbursement(linkID As String, version As String, doctype As String, maxSequence As String, transTotal As Decimal) As String


        For i As Integer = 1 To maxSequence
            Dim condition As String = i.ToString()

            Dim query As String = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
                          "FROM [Approval Matrix] AS a " &
                          "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
                          "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE @Doctype AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion"

            Dim parameters() As SqlParameter = {
        New SqlParameter("@Doctype", doctype),
        New SqlParameter("@condition", condition),
        New SqlParameter("@ApprovalVersion", version)
    }

            Dim dt As DataTable = funExecuteQueryImage(query, parameters)

            If dt.Rows.Count > 0 Then
                Dim tempLink As String = dt(0)("Link ID").ToString()
                Dim approvalMode As String = dt(0)("All Or Majority").ToString()
                Dim approvalRequired As Integer = CInt(dt(0)("Number of Approver"))

                Dim queryTwo As String = "SELECT [Position or Employee], [Position or Employee ID], [Amount From], [Amount To] " &
                                 "FROM [dbo].[Approvers] WHERE [Link ID] = @tempLink AND [Approval Version] = @ApprovalVersion"

                Dim parametersTwo() As SqlParameter = {
            New SqlParameter("@tempLink", tempLink),
            New SqlParameter("@ApprovalVersion", version)
        }

                Dim dtapproverlist As DataTable = funExecuteQueryImage(queryTwo, parametersTwo)
                For Each row As DataRow In dtapproverlist.Rows
                    Dim positionEmployee As String = row("Position or Employee").ToString()
                    Dim positionEmployeeID As Integer = CInt(row("Position or Employee ID"))
                    Dim amountFrom As Decimal = CDec(row("Amount From"))
                    Dim amountTo As Decimal = CDec(row("Amount To"))

                    If positionEmployee = "Position" Then

                        If transTotal <= amountTo And transTotal >= amountFrom Then
                            approverListDisbursement.AppendLine(getPosition(positionEmployeeID))


                        End If

                    ElseIf positionEmployee = "Employee" Then
                        If transTotal <= amountTo And transTotal >= amountFrom Then

                            approverListDisbursement.AppendLine(getEmployee(positionEmployeeID))

                        End If
                    End If



                Next
            End If
        Next

        Return String.Join(", ", approverListDisbursement)

    End Function
    Private Function findListedApprovedTravel(linkID As String, version As String, doctype As String, maxSequence As String, transTotal As Decimal) As String
        Dim approvedNames As New List(Of String)()

        ' Loop through sequence levels
        For i As Integer = 1 To maxSequence
            Dim condition As String = i.ToString()

            Dim query As String = "
            SELECT 
                CASE 
                    WHEN a.[Position or Employee] = 'Position' THEN b.Name 
                    ELSE c.[First Name] + ' ' + c.[Middle Name] + ' ' + c.[Last Name]
                END AS [Position or Employee]
            FROM 
                [Approval Audit] AS a
            LEFT JOIN 
                Position AS b ON a.[Position or Employee ID] = b.ID AND a.[Position or Employee] = 'Position'
            LEFT JOIN 
                Employee AS c ON a.[Position or Employee ID] = c.ID AND a.[Position or Employee] = 'Employee'
            WHERE 
                a.[Invoice Link] = @LinkID 
                AND a.[Approval Version] = @Version"

            Dim parameters As SqlParameter() = {
            New SqlParameter("@LinkID", linkID),
            New SqlParameter("@Version", version)
        }

            Dim dtAPproved As DataTable = funExecuteQueryImage(query, parameters)

            ' Add names to approved list
            For Each row As DataRow In dtAPproved.Rows
                approvedNames.Add(row("Position or Employee").ToString())
            Next
        Next

        HighlightApprovedNamesTravel(lblTravelApprovers, approvedNames)
        Return String.Join(", ", approvedNames)
    End Function
    Private Function findListedApprovedObligation(linkID As String, version As String, doctype As String, maxSequence As String, transTotal As Decimal) As String
        Dim approvedNames As New List(Of String)()

        ' Loop through sequence levels
        For i As Integer = 1 To maxSequence
            Dim condition As String = i.ToString()

            Dim query As String = "
            SELECT 
                CASE 
                    WHEN a.[Position or Employee] = 'Position' THEN b.Name 
                    ELSE c.[First Name] + ' ' + c.[Middle Name] + ' ' + c.[Last Name]
                END AS [Position or Employee]
            FROM 
                [Approval Audit] AS a
            LEFT JOIN 
                Position AS b ON a.[Position or Employee ID] = b.ID AND a.[Position or Employee] = 'Position'
            LEFT JOIN 
                Employee AS c ON a.[Position or Employee ID] = c.ID AND a.[Position or Employee] = 'Employee'
            WHERE 
                a.[Invoice Link] = @LinkID 
                AND a.[Approval Version] = @Version"

            Dim parameters As SqlParameter() = {
            New SqlParameter("@LinkID", linkID),
            New SqlParameter("@Version", version)
        }

            Dim dtAPproved As DataTable = funExecuteQueryImage(query, parameters)

            ' Add names to approved list
            For Each row As DataRow In dtAPproved.Rows
                approvedNames.Add(row("Position or Employee").ToString())
            Next
        Next

        ' Highlight matched names in lblDisbursementApprovers.Text



        HighlightApprovedNamesObligation(lblObligationApprovers, approvedNames)
        Return String.Join(", ", approvedNames)
    End Function
    Private Function findListedApprovedDisbursement(linkID As String, version As String, doctype As String, maxSequence As String, transTotal As Decimal) As String
        Dim approvedNames As New List(Of String)()

        ' Loop through sequence levels
        For i As Integer = 1 To maxSequence
            Dim condition As String = i.ToString()

            Dim query As String = "
            SELECT 
                CASE 
                    WHEN a.[Position or Employee] = 'Position' THEN b.Name 
                    ELSE c.[First Name] + ' ' + c.[Middle Name] + ' ' + c.[Last Name]
                END AS [Position or Employee]
            FROM 
                [Approval Audit] AS a
            LEFT JOIN 
                Position AS b ON a.[Position or Employee ID] = b.ID AND a.[Position or Employee] = 'Position'
            LEFT JOIN 
                Employee AS c ON a.[Position or Employee ID] = c.ID AND a.[Position or Employee] = 'Employee'
            WHERE 
                a.[Invoice Link] = @LinkID 
                AND a.[Approval Version] = @Version"

            Dim parameters As SqlParameter() = {
            New SqlParameter("@LinkID", linkID),
            New SqlParameter("@Version", version)
        }

            Dim dtAPproved As DataTable = funExecuteQueryImage(query, parameters)

            ' Add names to approved list
            For Each row As DataRow In dtAPproved.Rows
                approvedNames.Add(row("Position or Employee").ToString())
            Next
        Next


        'lblDisbursementApprovers.Text = approversText
        HighlightApprovedNamesDisbursement(lblDisbursementApprovers, approvedNames)
        Return String.Join(", ", approvedNames)
    End Function
    Private Sub HighlightApprovedNamesTravel(rtb As RichTextBox, approvedList As List(Of String))


        Dim allHighlighted As Boolean = True
        For Each name As String In approvedList
            Dim start As Integer = rtb.Text.IndexOf(name)
            Dim isHighlighted As Boolean = False

            While start >= 0
                rtb.Select(start, name.Length)
                rtb.SelectionColor = Color.Black ' Highlight color
                rtb.SelectionFont = New Font(rtb.Font, FontStyle.Bold)
                isHighlighted = True
                start = rtb.Text.IndexOf(name, start + name.Length)
            End While

            If Not isHighlighted Then
                allHighlighted = False
            End If
        Next

        CheckBox1.Checked = allHighlighted
    End Sub
    Private Sub HighlightApprovedNamesObligation(rtb As RichTextBox, approvedList As List(Of String))


        Dim allHighlighted As Boolean = True
        For Each name As String In approvedList
            Dim start As Integer = rtb.Text.IndexOf(name)
            Dim isHighlighted As Boolean = False

            While start >= 0
                rtb.Select(start, name.Length)
                rtb.SelectionColor = Color.Black ' Highlight color
                rtb.SelectionFont = New Font(rtb.Font, FontStyle.Bold)
                isHighlighted = True
                start = rtb.Text.IndexOf(name, start + name.Length)
            End While

            If Not isHighlighted Then
                allHighlighted = False
            End If
        Next

        CheckBox2.Checked = allHighlighted
    End Sub
    Private Sub HighlightApprovedNamesDisbursement(rtb As RichTextBox, approvedList As List(Of String))


        Dim allHighlighted As Boolean

        For Each name As String In approvedList
            Dim start As Integer = rtb.Text.IndexOf(name)
            Dim isHighlighted As Boolean = False

            ' Highlight all occurrences of the current name
            While start >= 0
                rtb.Select(start, name.Length)
                rtb.SelectionColor = Color.Black ' Apply highlight color
                rtb.SelectionFont = New Font(rtb.Font, FontStyle.Bold)
                isHighlighted = True
                start = rtb.Text.IndexOf(name, start + name.Length)
            End While

            ' If this name was not found or highlighted, set allHighlighted to False
            If Not isHighlighted Then
                allHighlighted = False
            End If
        Next

        ' Check CheckBox3 only if all names were highlighted
        CheckBox3.Checked = allHighlighted
    End Sub
    Private Function findListedApproversTravel(linkID As String, version As String, doctype As String, maxSequence As String, transTotal As Decimal, deptID As String) As String
        'Dept budget mayor

        For i As Integer = 1 To maxSequence
            Dim condition As String = i.ToString()

            Dim query As String = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
                          "FROM [Approval Matrix] AS a " &
                          "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
                          "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE @Doctype AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion"

            Dim parameters() As SqlParameter = {
        New SqlParameter("@Doctype", doctype),
        New SqlParameter("@condition", condition),
        New SqlParameter("@ApprovalVersion", version)
    }

            Dim dt As DataTable = funExecuteQueryImage(query, parameters)

            If dt.Rows.Count > 0 Then
                Dim tempLink As String = dt(0)("Link ID").ToString()
                Dim approvalMode As String = dt(0)("All Or Majority").ToString()
                Dim approvalRequired As Integer = CInt(dt(0)("Number of Approver"))

                Dim queryTwo As String = "SELECT [Position or Employee], [Position or Employee ID], [Amount From], [Amount To] " &
                                 "FROM [dbo].[Approvers] WHERE [Link ID] = @tempLink AND [Approval Version] = @ApprovalVersion"

                Dim parametersTwo() As SqlParameter = {
            New SqlParameter("@tempLink", tempLink),
            New SqlParameter("@ApprovalVersion", version)
        }

                Dim dtapproverlist As DataTable = funExecuteQueryImage(queryTwo, parametersTwo)
                For Each row As DataRow In dtapproverlist.Rows
                    Dim positionEmployee As String = row("Position or Employee").ToString()
                    Dim positionEmployeeID As Integer = CInt(row("Position or Employee ID"))
                    Dim amountFrom As Decimal = CDec(row("Amount From"))
                    Dim amountTo As Decimal = CDec(row("Amount To"))

                    If positionEmployee = "Position" Then

                        If transTotal <= amountTo And transTotal >= amountFrom Then
                            approverListTravel.AppendLine(getPosition(positionEmployeeID))

                        End If

                    ElseIf positionEmployee = "Employee" Then
                        If transTotal <= amountTo And transTotal >= amountFrom Then
                            If condition = 1 Then
                                approverListTravel.AppendLine(funFindDepartmentHead(positionEmployeeID, deptID))

                            Else
                                approverListTravel.AppendLine(getEmployee(positionEmployeeID))


                            End If

                        End If
                    End If



                Next
            End If
        Next
        Return String.Join(", ", approverListTravel) ' Combine the list items into a single string if needed
    End Function
    Private Function findListedApproversObligation(linkID As String, version As String, doctype As String, maxSequence As String, transTotal As Decimal, deptID As String) As String
        'Dept budget mayor

        For i As Integer = 1 To maxSequence
            Dim condition As String = i.ToString()

            Dim query As String = "SELECT a.[Link ID], a.[All Or Majority], a.[Number of Approver] " &
                          "FROM [Approval Matrix] AS a " &
                          "INNER JOIN [Document Type] AS b ON a.[Document Type ID] = b.ID " &
                          "WHERE a.Active = 1 AND LOWER(b.[Name]) LIKE @Doctype AND LEFT(a.[Sequence Level], 1) = @condition AND a.[Version] = @ApprovalVersion"

            Dim parameters() As SqlParameter = {
        New SqlParameter("@Doctype", doctype),
        New SqlParameter("@condition", condition),
        New SqlParameter("@ApprovalVersion", version)
    }

            Dim dt As DataTable = funExecuteQueryImage(query, parameters)

            If dt.Rows.Count > 0 Then
                Dim tempLink As String = dt(0)("Link ID").ToString()
                Dim approvalMode As String = dt(0)("All Or Majority").ToString()
                Dim approvalRequired As Integer = CInt(dt(0)("Number of Approver"))

                Dim queryTwo As String = "SELECT [Position or Employee], [Position or Employee ID], [Amount From], [Amount To] " &
                                 "FROM [dbo].[Approvers] WHERE [Link ID] = @tempLink AND [Approval Version] = @ApprovalVersion"

                Dim parametersTwo() As SqlParameter = {
            New SqlParameter("@tempLink", tempLink),
            New SqlParameter("@ApprovalVersion", version)
        }

                Dim dtapproverlist As DataTable = funExecuteQueryImage(queryTwo, parametersTwo)
                For Each row As DataRow In dtapproverlist.Rows
                    Dim positionEmployee As String = row("Position or Employee").ToString()
                    Dim positionEmployeeID As Integer = CInt(row("Position or Employee ID"))
                    Dim amountFrom As Decimal = CDec(row("Amount From"))
                    Dim amountTo As Decimal = CDec(row("Amount To"))

                    If positionEmployee = "Position" Then

                        If transTotal <= amountTo And transTotal >= amountFrom Then
                            approverListObligation.AppendLine(getPosition(positionEmployeeID))

                        End If

                    ElseIf positionEmployee = "Employee" Then
                        If transTotal <= amountTo And transTotal >= amountFrom Then
                            If condition = 1 Then
                                approverListObligation.AppendLine(funFindDepartmentHead(positionEmployeeID, deptID))

                            Else
                                approverListObligation.AppendLine(getEmployee(positionEmployeeID))


                            End If

                        End If
                    End If



                Next
            End If
        Next
        Return String.Join(", ", approverListObligation) ' Combine the list items into a single string if needed
    End Function
    Private Function funFindDepartmentHead(approverID As String, transDept As String) As String
        Dim strdept As String = "SELECT a.[First Name] + ' ' + a.[Middle Name] + ' ' + a.[Last Name] AS [Employee] " &
                            "FROM Employee AS a " &
                            "WHERE a.ID = " & approverID & " AND a.[Department ID] = " & transDept

        Dim deptHead As DataTable = funExecuteQueryImage(strdept)

        ' Check if the DataTable has data and return the employee name, otherwise return an empty string
        If deptHead IsNot Nothing AndAlso deptHead.Rows.Count > 0 AndAlso Not IsDBNull(deptHead(0)("Employee")) Then
            Return deptHead(0)("Employee").ToString()
        End If

        Return ""
    End Function

    Private Function getEmployee(id As String)
        Dim str As String = "Select a.[First Name] + ' ' + a.[Middle Name] + ' ' + a.[Last Name] As [Employee] " &
        "FROM Employee AS a " &
         "WHERE a.ID = @ID "
        Dim parameters() As SqlParameter = {
New SqlParameter("@ID", id)
}
        Dim dtp As DataTable = funExecuteQueryImage(str, parameters)

        Return dtp(0)("Employee")

    End Function
    Private Function getPosition(id As String)
        Dim str As String = "Select a.Name As 'Position' " &
        "FROM Position AS a " &
         "WHERE a.ID = @ID "
        Dim parameters() As SqlParameter = {
New SqlParameter("@ID", id)
}
        Dim dtp As DataTable = funExecuteQueryImage(str, parameters)

        Return dtp(0)("Position")

    End Function
    Private Sub travelElements(condition As Boolean)
        Label11.Visible = condition
        lblTravelApprovers.Visible = condition
        CheckBox1.Visible = condition
        Panel8.Visible = condition
    End Sub
    Private Sub obligationElements(condition As Boolean)
        Label12.Visible = condition
        lblObligationApprovers.Visible = condition
        CheckBox2.Visible = condition

    End Sub
    Private Sub disbursementElements(condition As Boolean)
        Label13.Visible = condition
        lblDisbursementApprovers.Visible = condition
        CheckBox3.Visible = condition
        Panel7.Visible = condition
    End Sub
    Private Sub subArrangeGrid()
        With dgList
            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            .Columns("Requested By").Visible = False
            .Columns("Vendor ID").Visible = False
            .Columns("Resp Center ID").Visible = False
            .Columns("Credit").Visible = False
            .Columns("Debit").Visible = False
            .Columns("Employee ID").Visible = False
            .Columns("Approval Progress").Visible = False
            .Columns("Approval Version").Visible = False
            .Columns("Travel Link").Visible = False

            .Columns("Status").Width = 200

            ' Style the new Approval Action column
            If .Columns.Contains("Approval Action") Then
                .Columns("Approval Action").Width = 150
                .Columns("Approval Action").DefaultCellStyle.BackColor = Color.Yellow
                .Columns("Approval Action").DefaultCellStyle.ForeColor = Color.Red
                .Columns("Approval Action").DefaultCellStyle.Font = New Font(.DefaultCellStyle.Font, FontStyle.Bold)
            End If

            AddHandler .CellPainting, AddressOf dgList_CellPainting
        End With
    End Sub
    Private Sub subLoadListDepartment()
        Dim parameters() As SqlParameter
        strSQL = "
    SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Requested By], a.[Invoice Date], 
           a.[Vendor ID], a.[Invoice Number], a.[Responsibility Center] AS [Resp Center ID], 
           a.[Total], a.Credit, a.Debit, a.[Employee ID], a.[Approval Progress], 
           b.Name As 'Funds', a.[Approval Version], a.[Travel Link],
           CASE 
               WHEN pending_approvals.PendingApprover IS NOT NULL THEN 'NEEDS YOUR APPROVAL'
               ELSE ''
           END AS [Approval Action]
    FROM [Transaction Table] AS a 
    FULL OUTER JOIN Funds AS b ON a.[Funds ID] = b.ID 
    FULL OUTER JOIN Employee AS c ON a.[Requested By] = c.ID 
    FULL OUTER JOIN Department AS d ON c.[Department ID] = d.ID 
    LEFT JOIN (
        -- Subquery to find items needing current user's approval
        SELECT DISTINCT t.[Link ID] as PendingLinkID, 'YES' as PendingApprover
        FROM [Transaction Table] t
        INNER JOIN [Approval Matrix] am ON am.Active = 1
        INNER JOIN [Document Type] dt ON am.[Document Type ID] = dt.ID
        INNER JOIN [Approvers] app ON app.[Link ID] = am.[Link ID] AND app.[Approval Version] = t.[Approval Version]
        LEFT JOIN [Employee] emp ON app.[Position or Employee ID] = emp.ID AND app.[Position or Employee] = 'Employee'
        LEFT JOIN [Position] pos ON app.[Position or Employee ID] = pos.ID AND app.[Position or Employee] = 'Position'
        LEFT JOIN [Employee] current_emp ON current_emp.[Position ID] = pos.ID
        WHERE t.Active = 1 
        AND (t.[Status] LIKE '%Requested%' OR t.[Status] LIKE '%Pending%')
        AND LOWER(dt.[Name]) LIKE LOWER('%' + t.[AP AR] + '%')
        AND t.[Total] BETWEEN app.[Amount From] AND app.[Amount To]
        AND (
            (app.[Position or Employee] = 'Employee' AND app.[Position or Employee ID] = @userID)
            OR 
            (app.[Position or Employee] = 'Position' AND current_emp.ID = @userID)
        )
        AND NOT EXISTS (
            SELECT 1 FROM [Approval Audit] aa 
            WHERE aa.[Invoice Link] = t.[Link ID] 
            AND aa.[Approval Version] = t.[Approval Version]
            AND (
                (aa.[Position or Employee] = 'Employee' AND aa.[Position or Employee ID] = @userID)
                OR
                (aa.[Position or Employee] = 'Position' AND EXISTS (
                    SELECT 1 FROM [Employee] e2 WHERE e2.ID = @userID AND e2.[Position ID] = aa.[Position or Employee ID]
                ))
            )
        )
    ) pending_approvals ON a.[Link ID] = pending_approvals.PendingLinkID
    WHERE a.Active = 1 
    AND (
        c.[Department ID] = @deptID 
        OR pending_approvals.PendingApprover IS NOT NULL
    )
    AND (LOWER(a.[AP AR]) = 'obligation request' OR LOWER(a.[AP AR]) = 'disbursement voucher' OR LOWER(a.[AP AR]) = 'travel order') 
    ORDER BY 
        CASE WHEN pending_approvals.PendingApprover IS NOT NULL THEN 0 ELSE 1 END,
        a.[Created Date] DESC"

        parameters = {
        New SqlParameter("@deptID", userDepartmentID),
        New SqlParameter("@userID", userEmployeeID)
    }

        dtMain = funExecuteQueryImage(strSQL, parameters)
        boolDataGridViewCellClick = False
        dgList.DataSource = dtMain
        boolDataGridViewCellClick = True
    End Sub
    Private Sub subLoadListAll()
        Dim parameters() As SqlParameter
        strSQL = "
    SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Requested By], a.[Invoice Date], 
           a.[Vendor ID], a.[Invoice Number], a.[Responsibility Center] AS [Resp Center ID], 
           a.[Total], a.Credit, a.Debit, a.[Employee ID], a.[Approval Progress], 
           b.Name As 'Funds', a.[Approval Version], a.[Travel Link],
           CASE 
               WHEN pending_approvals.PendingApprover IS NOT NULL THEN 'NEEDS YOUR APPROVAL'
               ELSE ''
           END AS [Approval Action]
    FROM [Transaction Table] AS a 
    FULL OUTER JOIN Funds AS b ON a.[Funds ID] = b.ID 
    FULL OUTER JOIN Employee AS c ON a.[Requested By] = c.ID 
    FULL OUTER JOIN Department AS d ON c.[Department ID] = d.ID 
    LEFT JOIN (
        -- Subquery to find items needing current user's approval
        SELECT DISTINCT t.[Link ID] as PendingLinkID, 'YES' as PendingApprover
        FROM [Transaction Table] t
        INNER JOIN [Approval Matrix] am ON am.Active = 1
        INNER JOIN [Document Type] dt ON am.[Document Type ID] = dt.ID
        INNER JOIN [Approvers] app ON app.[Link ID] = am.[Link ID] AND app.[Approval Version] = t.[Approval Version]
        LEFT JOIN [Employee] emp ON app.[Position or Employee ID] = emp.ID AND app.[Position or Employee] = 'Employee'
        LEFT JOIN [Position] pos ON app.[Position or Employee ID] = pos.ID AND app.[Position or Employee] = 'Position'
        LEFT JOIN [Employee] current_emp ON current_emp.[Position ID] = pos.ID
        WHERE t.Active = 1 
        AND (t.[Status] LIKE '%Requested%' OR t.[Status] LIKE '%Pending%')
        AND LOWER(dt.[Name]) LIKE LOWER('%' + t.[AP AR] + '%')
        AND t.[Total] BETWEEN app.[Amount From] AND app.[Amount To]
        AND (
            (app.[Position or Employee] = 'Employee' AND app.[Position or Employee ID] = @userID)
            OR 
            (app.[Position or Employee] = 'Position' AND current_emp.ID = @userID)
        )
        AND NOT EXISTS (
            SELECT 1 FROM [Approval Audit] aa 
            WHERE aa.[Invoice Link] = t.[Link ID] 
            AND aa.[Approval Version] = t.[Approval Version]
            AND (
                (aa.[Position or Employee] = 'Employee' AND aa.[Position or Employee ID] = @userID)
                OR
                (aa.[Position or Employee] = 'Position' AND EXISTS (
                    SELECT 1 FROM [Employee] e2 WHERE e2.ID = @userID AND e2.[Position ID] = aa.[Position or Employee ID]
                ))
            )
        )
    ) pending_approvals ON a.[Link ID] = pending_approvals.PendingLinkID
    WHERE a.Active = 1 
    AND (LOWER(a.[AP AR]) = 'obligation request' OR LOWER(a.[AP AR]) = 'disbursement voucher' OR LOWER(a.[AP AR]) = 'travel order') 
    ORDER BY 
        CASE WHEN pending_approvals.PendingApprover IS NOT NULL THEN 0 ELSE 1 END,
        a.[Created Date] DESC"

        parameters = {
        New SqlParameter("@userID", userEmployeeID)
    }

        dtMain = funExecuteQueryImage(strSQL, parameters)
        boolDataGridViewCellClick = False
        dgList.DataSource = dtMain
        boolDataGridViewCellClick = True
    End Sub
    Private Sub subLoadListSelf()
        Dim parameters() As SqlParameter
        strSQL = "
    SELECT a.[ID], a.[Link ID], a.[Status], a.[AP AR], a.[Requested By], a.[Invoice Date], 
           a.[Vendor ID], a.[Invoice Number], a.[Responsibility Center] AS [Resp Center ID], 
           a.[Total], a.Credit, a.Debit, a.[Employee ID], a.[Approval Progress], 
           b.Name As 'Funds', a.[Approval Version], a.[Travel Link],
           CASE 
               WHEN pending_approvals.PendingApprover IS NOT NULL THEN 'NEEDS YOUR APPROVAL'
               ELSE ''
           END AS [Approval Action]
    FROM [Transaction Table] AS a 
    FULL OUTER JOIN Funds AS b ON a.[Funds ID] = b.ID 
    FULL OUTER JOIN Employee AS c ON a.[Requested By] = c.ID 
    FULL OUTER JOIN Department AS d ON c.[Department ID] = d.ID 
    LEFT JOIN (
        -- Subquery to find items needing current user's approval
        SELECT DISTINCT t.[Link ID] as PendingLinkID, 'YES' as PendingApprover
        FROM [Transaction Table] t
        INNER JOIN [Approval Matrix] am ON am.Active = 1
        INNER JOIN [Document Type] dt ON am.[Document Type ID] = dt.ID
        INNER JOIN [Approvers] app ON app.[Link ID] = am.[Link ID] AND app.[Approval Version] = t.[Approval Version]
        LEFT JOIN [Employee] emp ON app.[Position or Employee ID] = emp.ID AND app.[Position or Employee] = 'Employee'
        LEFT JOIN [Position] pos ON app.[Position or Employee ID] = pos.ID AND app.[Position or Employee] = 'Position'
        LEFT JOIN [Employee] current_emp ON current_emp.[Position ID] = pos.ID
        WHERE t.Active = 1 
        AND (t.[Status] LIKE '%Requested%' OR t.[Status] LIKE '%Pending%')
        AND LOWER(dt.[Name]) LIKE LOWER('%' + t.[AP AR] + '%')
        AND t.[Total] BETWEEN app.[Amount From] AND app.[Amount To]
        AND (
            (app.[Position or Employee] = 'Employee' AND app.[Position or Employee ID] = @userID)
            OR 
            (app.[Position or Employee] = 'Position' AND current_emp.ID = @userID)
        )
        AND NOT EXISTS (
            SELECT 1 FROM [Approval Audit] aa 
            WHERE aa.[Invoice Link] = t.[Link ID] 
            AND aa.[Approval Version] = t.[Approval Version]
            AND (
                (aa.[Position or Employee] = 'Employee' AND aa.[Position or Employee ID] = @userID)
                OR
                (aa.[Position or Employee] = 'Position' AND EXISTS (
                    SELECT 1 FROM [Employee] e2 WHERE e2.ID = @userID AND e2.[Position ID] = aa.[Position or Employee ID]
                ))
            )
        )
    ) pending_approvals ON a.[Link ID] = pending_approvals.PendingLinkID
    WHERE a.Active = 1 
    AND (
        a.[Requested By] = @condition 
        OR pending_approvals.PendingApprover IS NOT NULL
    )
    AND (LOWER(a.[AP AR]) = 'obligation request' OR LOWER(a.[AP AR]) = 'disbursement voucher' OR LOWER(a.[AP AR]) = 'travel order') 
    ORDER BY 
        CASE WHEN pending_approvals.PendingApprover IS NOT NULL THEN 0 ELSE 1 END,
        a.[Created Date] DESC"

        parameters = {
        New SqlParameter("@condition", userEmployeeID),
        New SqlParameter("@userID", userEmployeeID)
    }

        dtMain = funExecuteQueryImage(strSQL, parameters)
        boolDataGridViewCellClick = False
        dgList.DataSource = dtMain
        boolDataGridViewCellClick = True
    End Sub
    Private Sub RadioButton_CheckedChanged(sender As Object, e As EventArgs) Handles RBAll.CheckedChanged, RBDepartment.CheckedChanged, RBSelf.CheckedChanged
        If RBAll.Checked Then
            subLoadListAll()
            CountStatus()
        ElseIf RBDepartment.Checked Then
            subLoadListDepartment()
            CountStatus()
        ElseIf RBSelf.Checked Then
            subLoadListSelf()
            CountStatus()
        End If

        UpdateApprovalNotification()
    End Sub

    Private Sub subWelcomeUser()
        lblUser.Text = "Welcome " & strUser


        Try
            dt = funExecuteQuery($"SELECT a.Picture, b.Name FROM Employee As a Inner Join Position As b On a.[Position ID] = b.ID WHERE a.ID = {userEmployeeID}")

            lblPosition.Text = dt(0)("Name").ToString()

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim imgData As Byte() = If(Not IsDBNull(dt.Rows(0)("Picture")), DirectCast(dt.Rows(0)("Picture"), Byte()), Nothing)
                If imgData IsNot Nothing AndAlso imgData.Length > 0 Then
                    Using ms As New MemoryStream(imgData)

                        PictureBox1.Image = Image.FromStream(ms)
                        imgBytes = ms.ToArray()
                    End Using
                Else
                    PictureBox1.Image = imgDefault
                End If
            Else
                PictureBox1.Image = imgDefault
            End If
        Catch ex As Exception

            PictureBox1.Image = imgDefault
        End Try


    End Sub


    Private Async Sub StartUpdatingTime()
        While True
            lblTime.Text = DateTime.Now.ToString("MMMM dd, yyyy hh:mm:ss tt")
            Await Task.Delay(1000) ' Wait for 1 second
        End While
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub CheckBox_Paint(sender As Object, e As PaintEventArgs) Handles CheckBox1.Paint, CheckBox2.Paint, CheckBox3.Paint
        Dim chkBox As CheckBox = DirectCast(sender, CheckBox)
        Dim size As Integer = 20 ' Circle diameter

        ' Set color based on status
        Dim fillColor As Brush = Brushes.LightGray
        If chkBox.Tag?.ToString() = "Rejected" Then
            fillColor = Brushes.Red
        ElseIf chkBox.Checked Then
            fillColor = Brushes.Black
        End If

        ' Draw circular background
        e.Graphics.FillEllipse(fillColor, New Rectangle(0, 0, size, size))
    End Sub

    Private Sub CountStatus()
        Dim varApproved As Integer = 0
        Dim varRequested As Integer = 0
        Dim varRejected As Integer = 0

        ' Loop through each row in dtMain
        For Each row As DataRow In dtMain.Rows
            ' Get the first part of the Status column (split by comma if necessary)
            Dim status As String = row("Status").ToString().Split(","c)(0).Trim()

            ' Count occurrences based on the first part of the status
            Select Case status
                Case "Posted"
                    varApproved += 1
                Case "Requested"
                    varRequested += 1
                Case "Rejected"
                    varRejected += 1
            End Select
        Next

        lblApproved.Text = varApproved
        lblRequested.Text = varRequested
        lblRejected.Text = varRejected

        lblTotal.Text = varApproved + varRejected + varRequested

        Dim pendingApprovals As Integer = CountPendingApprovalsForUser()
        If pendingApprovals > 0 Then
            lblUser.Text = $"Welcome {strUser} - {pendingApprovals} approval(s) needed"
            lblUser.ForeColor = Color.Red
        Else
            lblUser.Text = $"Welcome {strUser}"
            lblUser.ForeColor = Color.Black
        End If

    End Sub

    Private approvalTimer As New Timer()

    Private Sub StartApprovalNotificationTimer()
        approvalTimer.Interval = 300000 ' 5 minutes
        AddHandler approvalTimer.Tick, AddressOf ApprovalTimer_Tick
        approvalTimer.Start()
    End Sub

    Private Sub ApprovalTimer_Tick(sender As Object, e As EventArgs)
        UpdateApprovalNotification()
    End Sub

    Private Function CountPendingApprovalsForUser() As Integer
        Dim query As String = "
    SELECT COUNT(DISTINCT t.[Link ID]) as PendingCount
    FROM [Transaction Table] t
    INNER JOIN [Approval Matrix] am ON am.Active = 1
    INNER JOIN [Document Type] dt ON am.[Document Type ID] = dt.ID
    INNER JOIN [Approvers] app ON app.[Link ID] = am.[Link ID] AND app.[Approval Version] = t.[Approval Version]
    LEFT JOIN [Employee] emp ON app.[Position or Employee ID] = emp.ID AND app.[Position or Employee] = 'Employee'
    LEFT JOIN [Position] pos ON app.[Position or Employee ID] = pos.ID AND app.[Position or Employee] = 'Position'
    LEFT JOIN [Employee] current_emp ON current_emp.[Position ID] = pos.ID
    WHERE t.Active = 1 
    AND (t.[Status] LIKE '%Requested%' OR t.[Status] LIKE '%Pending%')
    AND LOWER(dt.[Name]) LIKE LOWER('%' + t.[AP AR] + '%')
    AND t.[Total] BETWEEN app.[Amount From] AND app.[Amount To]
    AND (
        (app.[Position or Employee] = 'Employee' AND app.[Position or Employee ID] = @UserID)
        OR 
        (app.[Position or Employee] = 'Position' AND current_emp.ID = @UserID)
    )
    AND NOT EXISTS (
        SELECT 1 FROM [Approval Audit] aa 
        WHERE aa.[Invoice Link] = t.[Link ID] 
        AND aa.[Approval Version] = t.[Approval Version]
        AND (
            (aa.[Position or Employee] = 'Employee' AND aa.[Position or Employee ID] = @UserID)
            OR
            (aa.[Position or Employee] = 'Position' AND EXISTS (
                SELECT 1 FROM [Employee] e2 WHERE e2.ID = @UserID AND e2.[Position ID] = aa.[Position or Employee ID]
            ))
        )
    )"

        Dim parameters() As SqlParameter = {
            New SqlParameter("@UserID", userEmployeeID)
        }

        Dim result As DataTable = funExecuteQueryImage(query, parameters)
        Return If(result.Rows.Count > 0, CInt(result.Rows(0)("PendingCount")), 0)
    End Function

    Private Sub UpdateApprovalNotification()
        Dim pendingCount As Integer = CountPendingApprovalsForUser()

        If pendingCount > 0 Then
            ' Show notification - pwede ito sa label or sa title bar
            lblApprovalNotification.Text = $"⚠ {pendingCount} pending approval(s)"
            lblApprovalNotification.ForeColor = Color.Red
            lblApprovalNotification.Visible = True

            ' Optional: Change form title to include notification
            Me.Text = $"Transaction System - {pendingCount} approval(s) pending"

            ' Optional: Make label blink or bold
            lblApprovalNotification.Font = New Font(lblApprovalNotification.Font, FontStyle.Bold)

        Else
            lblApprovalNotification.Text = "No pending approvals"
            lblApprovalNotification.ForeColor = Color.Green
            lblApprovalNotification.Visible = True ' or False kung ayaw mo makita
            Me.Text = "Transaction System"
            lblApprovalNotification.Font = New Font(lblApprovalNotification.Font, FontStyle.Regular)
        End If
    End Sub

End Class



