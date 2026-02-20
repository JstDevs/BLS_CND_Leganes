Imports System.IO
Imports System.Data.SqlClient
Imports System.Windows.Documents

Public Class frmDocuments

    Dim dt, dtSearchFields As DataTable
    Dim bytImageData As Byte()
    Dim commandSQL As SqlCommand
    Dim connectionSQL As SqlConnection
    Dim strID, strSQL, strLinkID, strFilePath, strFileType, strArchive, strDepartmentCode, strSubdepartmentCode,
        strFields(12), strComboBoxSearchField, strComboBoxSearchFieldDate As String
    Dim boolAdd, boolLoadFirstOrFromSave, boolConfidential, boolExecuteNoneQuery, boolDataGridViewCellClick, boolAttachmentCellClick,
        boolArchive, boolShowTextColumn(10), boolShowDateColumn(10), boolLoadComboBoxSearch As Boolean
    Dim lngComboBoxDepartmentID, lngComboBoxSubdepartmentID, lngDataGridIndex As Long

    Private Sub frmDocuments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Top = 0
            Left = 0
            Width = 1390
            Height = 830

            dtSearchFields = New DataTable()
            dtSearchFields.Columns.Add("Search Fields", GetType(String))
            dgvSearchFields.DataSource = dtSearchFields
            btnRemoveSearchField.Enabled = False

            subDeleteTempFiles()

            AxAcroPDF.Dock = DockStyle.Fill
            dgvDocuments.Dock = DockStyle.Fill

            boolAdd = True
            bytImageData = Nothing
            txtSearch.Text = ""
            txtDepartment.Text = ""
            txtSubdepartment.Text = ""
            chbxIncludeArchive.Checked = False
            chbxPreviewPane.Checked = False
            subClearFields()
            subComboBoxDepartmentLoad()
            pnlDepartment.Enabled = True
            gbxFields.Enabled = False

            txtSearch.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub subDeleteTempFiles()
        For Each deleteFile In Directory.GetFiles(Application.StartupPath & "\Temp", "*.*", SearchOption.TopDirectoryOnly)
            Try
                File.Delete(deleteFile)
            Catch ex As Exception
            End Try
        Next
    End Sub

    Private Sub subFormLoad()
        boolAdd = True
        bytImageData = Nothing
        subDefaultValues()
        subDataGridViewLoad(funReplace(txtSearch.Text))
        pnlDepartment.Enabled = True
        gbxFields.Enabled = False
        txtSearch.Focus()
    End Sub

    Private Sub subDataGridViewLoad(ByVal search_param As String)
        If cbxSearchDateField.Text <> "None" And cbxSearchDateField.Text <> "" And dtpFrom.Value > dtpTo.Value Then
            MessageBox.Show("Date from must be less than date to.", "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If cbxSearchField.Text <> "All" And cbxSearchField.Text <> "" And dtSearchFields.Rows.Count = 0 Then
            MessageBox.Show("Please select fields to be searched.", "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        subLabelTextLoad()
        boolConfidential = funDocumentAccess(strLinkID, "Confidential")

        strSQL = "SELECT ID, [Link ID], [Data Name], [Data Type], [File Name], [File Date], Text1, Date1, Text2, Date2, Text3, " &
        "Date3, Text4, Date4, Text5, Date5, Text6, Date6, Text7, Date7, Text8, Date8, Text9, Date9, Text10, Date10, Expiration, " &
        "[Expiration Date], Confidential, Remarks FROM [Documents] WHERE (Active = 1) AND " &
        "([Link ID] = " & strLinkID & ") And " &
        IIf(boolConfidential, "", "(Confidential = 0) AND ") &
        IIf(chbxIncludeArchive.Checked, "", IIf(boolArchive, "([File Date] > Dateadd(DAY,-" & strArchive & ",GETDATE())) AND ", "")) &
        IIf(cbxSearchDateField.Text <> "None" And cbxSearchDateField.Text <> "", "(" & strComboBoxSearchFieldDate & " BETWEEN '" & dtpFrom.Value & "' AND '" & dtpTo.Value & "') AND ", "") &
        IIf(cbxSearchField.Text <> "All" And cbxSearchField.Text <> "", "(" & funSearchFields() & ")",
        "(([File Name] LIKE N'%" & txtSearch.Text & "%')" &
        IIf(boolShowTextColumn(0), " OR (Text1 LIKE N'%" & txtSearch.Text & "%')", "") &
        IIf(boolShowTextColumn(1), " OR (Text2 LIKE N'%" & txtSearch.Text & "%')", "") &
        IIf(boolShowTextColumn(2), " OR (Text3 LIKE N'%" & txtSearch.Text & "%')", "") &
        IIf(boolShowTextColumn(3), " OR (Text4 LIKE N'%" & txtSearch.Text & "%')", "") &
        IIf(boolShowTextColumn(4), " OR (Text5 LIKE N'%" & txtSearch.Text & "%')", "") &
        IIf(boolShowTextColumn(5), " OR (Text6 LIKE N'%" & txtSearch.Text & "%')", "") &
        IIf(boolShowTextColumn(6), " OR (Text7 LIKE N'%" & txtSearch.Text & "%')", "") &
        IIf(boolShowTextColumn(7), " OR (Text8 LIKE N'%" & txtSearch.Text & "%')", "") &
        IIf(boolShowTextColumn(8), " OR (Text9 LIKE N'%" & txtSearch.Text & "%')", "") &
        IIf(boolShowTextColumn(9), " OR (Text10 LIKE N'%" & txtSearch.Text & "%')", "") &
        ")")

        dt = funExecuteQuery(strSQL)

        boolDataGridViewCellClick = False
        dgvDocuments.DataSource = dt
        subArrangeGrid()
        boolDataGridViewCellClick = True

        If dt.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False, False, True)

            boolLoadFirstOrFromSave = True
            If lngDataGridIndex < dt.Rows.Count Then
                dgvDocuments.CurrentCell = dgvDocuments.Rows(lngDataGridIndex).Cells("File Name")
            Else
                subDataGridViewCellClick()
            End If
            boolLoadFirstOrFromSave = False
        Else
            dgvDocuments.DataSource = Nothing
            dgvAttachment.DataSource = Nothing
            subButtonEnable(True, False, False, False, False, False, False)
        End If
    End Sub

    Private Sub subLoadImage()
        strSQL = "SELECT [Data Image] FROM " & IIf(btnSave.Enabled, "Attachment_Temp", "Attachment") & " WHERE (ID = " & dgvAttachment.Item("ID", dgvAttachment.CurrentRow.Index).Value & ")"

        dt = funExecuteQuery(strSQL)

        bytImageData = dt.Rows(0)("Data Image")

        subPreview()
    End Sub

    Private Sub subLoadAttachment(strTable As String)
        strSQL = "SELECT ID, [Data Name], [Data Type] FROM " & strTable & " WHERE ([Link ID] = " & strID & ")"

        dt = funExecuteQuery(strSQL)

        boolDataGridViewCellClick = False

        dgvAttachment.DataSource = dt

        With dgvAttachment
            .Columns("ID").Visible = False
        End With

        boolDataGridViewCellClick = True

        If dt.Rows.Count > 0 Then
            If dgvAttachment.CurrentCell Is Nothing Then
                dgvAttachment.CurrentCell = dgvAttachment.Rows(dt.Rows.Count - 1).Cells(1)
            Else
                subAttachmentCellClick()
            End If

            If btnSave.Enabled Then
                btnRemoveFile.Enabled = True
            End If
        Else
            strFileType = ""
            lblFileName.Text = ""

            If btnSave.Enabled Then
                btnRemoveFile.Enabled = False
            End If
        End If
    End Sub

    Private Sub subDataGridViewCellClick()
        If dgvDocuments.CurrentCell IsNot Nothing Then
            If (lngDataGridIndex <> dgvDocuments.CurrentCell.RowIndex Or
            lngDataGridIndex + dgvDocuments.CurrentCell.RowIndex = 0) Or boolLoadFirstOrFromSave Then
                dgvDocuments.Columns("Link ID").Visible = False
                lngDataGridIndex = dgvDocuments.CurrentCell.RowIndex
                strID = dgvDocuments.Item("ID", dgvDocuments.CurrentRow.Index).Value
                txtDefaultText.Text = dgvDocuments.Item("File Name", dgvDocuments.CurrentRow.Index).Value
                dtpDefaultDate.Value = dgvDocuments.Item("File Date", dgvDocuments.CurrentRow.Index).Value
                txtField1.Text = dgvDocuments.Item("Text1", dgvDocuments.CurrentRow.Index).Value
                dtpDate1.Value = dgvDocuments.Item("Date1", dgvDocuments.CurrentRow.Index).Value
                txtField2.Text = dgvDocuments.Item("Text2", dgvDocuments.CurrentRow.Index).Value
                dtpDate2.Value = dgvDocuments.Item("Date2", dgvDocuments.CurrentRow.Index).Value
                txtField3.Text = dgvDocuments.Item("Text3", dgvDocuments.CurrentRow.Index).Value
                dtpDate3.Value = dgvDocuments.Item("Date3", dgvDocuments.CurrentRow.Index).Value
                txtField4.Text = dgvDocuments.Item("Text4", dgvDocuments.CurrentRow.Index).Value
                dtpDate4.Value = dgvDocuments.Item("Date4", dgvDocuments.CurrentRow.Index).Value
                txtField5.Text = dgvDocuments.Item("Text5", dgvDocuments.CurrentRow.Index).Value
                dtpDate5.Value = dgvDocuments.Item("Date5", dgvDocuments.CurrentRow.Index).Value
                txtField6.Text = dgvDocuments.Item("Text6", dgvDocuments.CurrentRow.Index).Value
                dtpDate6.Value = dgvDocuments.Item("Date6", dgvDocuments.CurrentRow.Index).Value
                txtField7.Text = dgvDocuments.Item("Text7", dgvDocuments.CurrentRow.Index).Value
                dtpDate7.Value = dgvDocuments.Item("Date7", dgvDocuments.CurrentRow.Index).Value
                txtField8.Text = dgvDocuments.Item("Text8", dgvDocuments.CurrentRow.Index).Value
                dtpDate8.Value = dgvDocuments.Item("Date8", dgvDocuments.CurrentRow.Index).Value
                txtField9.Text = dgvDocuments.Item("Text9", dgvDocuments.CurrentRow.Index).Value
                dtpDate9.Value = dgvDocuments.Item("Date9", dgvDocuments.CurrentRow.Index).Value
                txtField10.Text = dgvDocuments.Item("Text10", dgvDocuments.CurrentRow.Index).Value
                dtpDate10.Value = dgvDocuments.Item("Date10", dgvDocuments.CurrentRow.Index).Value

                chbxExpiration.Checked = dgvDocuments.Item("Expiration", dgvDocuments.CurrentRow.Index).Value
                dtpExpiration.Value = dgvDocuments.Item("Expiration Date", dgvDocuments.CurrentRow.Index).Value
                chbxConfidential.Checked = dgvDocuments.Item("Confidential", dgvDocuments.CurrentRow.Index).Value
                txtRemarks.Text = dgvDocuments.Item("Remarks", dgvDocuments.CurrentRow.Index).Value
            End If
            subLoadAttachment("Attachment")
        End If
    End Sub

    Private Sub subButtonEnable(ByVal add As Boolean, ByVal edit As Boolean, ByVal delete As Boolean,
    ByVal save As Boolean, ByVal cancel As Boolean, ByVal attachfile As Boolean, downloadfile As Boolean)
        btnAdd.Enabled = add
        btnEdit.Enabled = edit
        btnDelete.Enabled = delete
        btnSave.Enabled = save
        btnCancel.Enabled = cancel
        btnAttachFile.Enabled = attachfile
        btnRemoveFile.Enabled = attachfile
        btnDownloadFile.Enabled = downloadfile
    End Sub

    Private Sub subArrangeGrid()
        With dgvDocuments
            .Columns("ID").Visible = False
            .Columns("Link ID").Visible = False
            '.Columns("Data Image").Visible = False
            .Columns("Data Name").Visible = False
            .Columns("Data Type").Visible = False
            .Columns("File Name").HeaderText = strFields(10)
            .Columns("File Date").HeaderText = strFields(11)

            .Columns("Text1").HeaderText = strFields(0)
            .Columns("Date1").HeaderText = strFields(0)
            .Columns("Text2").HeaderText = strFields(1)
            .Columns("Date2").HeaderText = strFields(1)
            .Columns("Text3").HeaderText = strFields(2)
            .Columns("Date3").HeaderText = strFields(2)
            .Columns("Text4").HeaderText = strFields(3)
            .Columns("Date4").HeaderText = strFields(3)
            .Columns("Text5").HeaderText = strFields(4)
            .Columns("Date5").HeaderText = strFields(4)
            .Columns("Text6").HeaderText = strFields(5)
            .Columns("Date6").HeaderText = strFields(5)
            .Columns("Text7").HeaderText = strFields(6)
            .Columns("Date7").HeaderText = strFields(6)
            .Columns("Text8").HeaderText = strFields(7)
            .Columns("Date8").HeaderText = strFields(7)
            .Columns("Text9").HeaderText = strFields(8)
            .Columns("Date9").HeaderText = strFields(8)
            .Columns("Text10").HeaderText = strFields(9)
            .Columns("Date10").HeaderText = strFields(9)

            .Columns("Text1").Visible = boolShowTextColumn(0)
            .Columns("Date1").Visible = boolShowDateColumn(0)
            .Columns("Text2").Visible = boolShowTextColumn(1)
            .Columns("Date2").Visible = boolShowDateColumn(1)
            .Columns("Text3").Visible = boolShowTextColumn(2)
            .Columns("Date3").Visible = boolShowDateColumn(2)
            .Columns("Text4").Visible = boolShowTextColumn(3)
            .Columns("Date4").Visible = boolShowDateColumn(3)
            .Columns("Text5").Visible = boolShowTextColumn(4)
            .Columns("Date5").Visible = boolShowDateColumn(4)
            .Columns("Text6").Visible = boolShowTextColumn(5)
            .Columns("Date6").Visible = boolShowDateColumn(5)
            .Columns("Text7").Visible = boolShowTextColumn(6)
            .Columns("Date7").Visible = boolShowDateColumn(6)
            .Columns("Text8").Visible = boolShowTextColumn(7)
            .Columns("Date8").Visible = boolShowDateColumn(7)
            .Columns("Text9").Visible = boolShowTextColumn(8)
            .Columns("Date9").Visible = boolShowDateColumn(8)
            .Columns("Text10").Visible = boolShowTextColumn(9)
            .Columns("Date10").Visible = boolShowDateColumn(9)
        End With
    End Sub

    Private Sub subLabelTextLoad()
        strSQL = "SELECT [Field Number], Active, Description, [Data Type] FROM Fields WHERE ([Link ID] = " & strLinkID & ") ORDER BY [Field Number]"
        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            'Load Fields
            strFields(10) = dt.Rows(0)("Description")
            strFields(11) = dt.Rows(1)("Description")
            lblDefaultTextField.Text = dt.Rows(0)("Description") & " : "
            lblDefaultDateField.Text = dt.Rows(1)("Description") & " : "


            If dt.Rows(2)("Active") Then
                strFields(0) = dt.Rows(2)("Description")
                lblText1.Text = dt.Rows(2)("Description") & " : "
                lblDate1.Text = dt.Rows(2)("Description") & " : "
                If dt.Rows(2)("Data Type") = "Text" Then
                    boolShowTextColumn(0) = True
                    pnlText1.Visible = True
                    pnlText1.BringToFront()
                Else
                    boolShowDateColumn(0) = True
                    pnlDate1.Visible = True
                    pnlDate1.BringToFront()
                End If
            End If

            If dt.Rows(3)("Active") Then
                strFields(1) = dt.Rows(3)("Description")
                lblText2.Text = dt.Rows(3)("Description") & " : "
                lblDate2.Text = dt.Rows(3)("Description") & " : "
                If dt.Rows(3)("Data Type") = "Text" Then
                    boolShowTextColumn(1) = True
                    pnlText2.Visible = True
                    pnlText2.BringToFront()
                Else
                    boolShowDateColumn(1) = True
                    pnlDate2.Visible = True
                    pnlDate2.BringToFront()
                End If
            End If

            If dt.Rows(4)("Active") Then
                strFields(2) = dt.Rows(4)("Description")
                lblText3.Text = dt.Rows(4)("Description") & " : "
                lblDate3.Text = dt.Rows(4)("Description") & " : "
                If dt.Rows(4)("Data Type") = "Text" Then
                    boolShowTextColumn(2) = True
                    pnlText3.Visible = True
                    pnlText3.BringToFront()
                Else
                    boolShowDateColumn(2) = True
                    pnlDate3.Visible = True
                    pnlDate3.BringToFront()
                End If
            End If

            If dt.Rows(5)("Active") Then
                strFields(3) = dt.Rows(5)("Description")
                lblText4.Text = dt.Rows(5)("Description") & " : "
                lblDate4.Text = dt.Rows(5)("Description") & " : "
                If dt.Rows(5)("Data Type") = "Text" Then
                    boolShowTextColumn(3) = True
                    pnlText4.Visible = True
                    pnlText4.BringToFront()
                Else
                    boolShowDateColumn(3) = True
                    pnlDate4.Visible = True
                    pnlDate4.BringToFront()
                End If
            End If

            If dt.Rows(6)("Active") Then
                strFields(4) = dt.Rows(6)("Description")
                lblText5.Text = dt.Rows(6)("Description") & " : "
                lblDate5.Text = dt.Rows(6)("Description") & " : "
                If dt.Rows(6)("Data Type") = "Text" Then
                    boolShowTextColumn(4) = True
                    pnlText5.Visible = True
                    pnlText5.BringToFront()
                Else
                    boolShowDateColumn(4) = True
                    pnlDate5.Visible = True
                    pnlDate5.BringToFront()
                End If
            End If

            If dt.Rows(7)("Active") Then
                strFields(5) = dt.Rows(7)("Description")
                lblText6.Text = dt.Rows(7)("Description") & " : "
                lblDate6.Text = dt.Rows(7)("Description") & " : "
                If dt.Rows(7)("Data Type") = "Text" Then
                    boolShowTextColumn(5) = True
                    pnlText6.Visible = True
                    pnlText6.BringToFront()
                Else
                    boolShowDateColumn(5) = True
                    pnlDate6.Visible = True
                    pnlDate6.BringToFront()
                End If
            End If

            If dt.Rows(8)("Active") Then
                strFields(6) = dt.Rows(8)("Description")
                lblText7.Text = dt.Rows(8)("Description") & " : "
                lblDate7.Text = dt.Rows(8)("Description") & " : "
                If dt.Rows(8)("Data Type") = "Text" Then
                    boolShowTextColumn(6) = True
                    pnlText7.Visible = True
                    pnlText7.BringToFront()
                Else
                    boolShowDateColumn(6) = True
                    pnlDate7.Visible = True
                    pnlDate7.BringToFront()
                End If
            End If

            If dt.Rows(9)("Active") Then
                strFields(7) = dt.Rows(9)("Description")
                lblText8.Text = dt.Rows(9)("Description") & " : "
                lblDate8.Text = dt.Rows(9)("Description") & " : "
                If dt.Rows(9)("Data Type") = "Text" Then
                    boolShowTextColumn(7) = True
                    pnlText8.Visible = True
                    pnlText8.BringToFront()
                Else
                    boolShowDateColumn(7) = True
                    pnlDate8.Visible = True
                    pnlDate8.BringToFront()
                End If
            End If

            If dt.Rows(10)("Active") Then
                strFields(8) = dt.Rows(10)("Description")
                lblText9.Text = dt.Rows(10)("Description") & " : "
                lblDate9.Text = dt.Rows(10)("Description") & " : "
                If dt.Rows(10)("Data Type") = "Text" Then
                    boolShowTextColumn(8) = True
                    pnlText9.Visible = True
                    pnlText9.BringToFront()
                Else
                    boolShowDateColumn(8) = True
                    pnlDate9.Visible = True
                    pnlDate9.BringToFront()
                End If
            End If

            If dt.Rows(11)("Active") Then
                strFields(9) = dt.Rows(11)("Description")
                lblText10.Text = dt.Rows(11)("Description") & " : "
                lblDate10.Text = dt.Rows(11)("Description") & " : "
                If dt.Rows(11)("Data Type") = "Text" Then
                    boolShowTextColumn(9) = True
                    pnlText10.Visible = True
                    pnlText10.BringToFront()
                Else
                    boolShowDateColumn(9) = True
                    pnlDate10.Visible = True
                    pnlDate10.BringToFront()
                End If
            End If

            If dt.Rows(12)("Active") Then
                boolArchive = True
                strArchive = dt.Rows(12)("Description")
            End If

            pnlExpiration.Visible = True
            pnlExpiration.BringToFront()
            pnlConfidential.Visible = True
            pnlConfidential.BringToFront()
            pnlRemarks.Visible = True
            pnlRemarks.BringToFront()

            If boolLoadComboBoxSearch Then
                'Load Fields and Date Combo Box
                cbxSearchField.Items.Clear()
                cbxSearchDateField.Items.Clear()
                cbxSearchField.Items.Add("All")
                cbxSearchDateField.Items.Add("None")

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("Active") And (dt.Rows(i)("Data Type") = "Text" Or dt.Rows(i)("Data Type") = "Date") Then
                        If dt.Rows(i)("Data Type") = "Text" Then
                            cbxSearchField.Items.Add(dt.Rows(i)("Description") & "")
                        Else
                            cbxSearchDateField.Items.Add(dt.Rows(i)("Description") & "")
                        End If
                    End If
                Next
                cbxSearchField.SelectedIndex = 0
                cbxSearchDateField.SelectedIndex = 0
            End If
        End If
    End Sub

    Private Sub subClearSearchFields()
        dtSearchFields.Rows.Clear()
        btnRemoveSearchField.Enabled = False
    End Sub

    Private Sub subClearFields()

        boolShowTextColumn(0) = False
        boolShowTextColumn(1) = False
        boolShowTextColumn(2) = False
        boolShowTextColumn(3) = False
        boolShowTextColumn(4) = False
        boolShowTextColumn(5) = False
        boolShowTextColumn(6) = False
        boolShowTextColumn(7) = False
        boolShowTextColumn(8) = False
        boolShowTextColumn(9) = False

        boolShowDateColumn(0) = False
        boolShowDateColumn(1) = False
        boolShowDateColumn(2) = False
        boolShowDateColumn(3) = False
        boolShowDateColumn(4) = False
        boolShowDateColumn(5) = False
        boolShowDateColumn(6) = False
        boolShowDateColumn(7) = False
        boolShowDateColumn(8) = False
        boolShowDateColumn(9) = False

        pnlText1.Visible = False
        pnlText2.Visible = False
        pnlText3.Visible = False
        pnlText4.Visible = False
        pnlText5.Visible = False
        pnlText6.Visible = False
        pnlText7.Visible = False
        pnlText8.Visible = False
        pnlText9.Visible = False
        pnlText10.Visible = False

        pnlDate1.Visible = False
        pnlDate2.Visible = False
        pnlDate3.Visible = False
        pnlDate4.Visible = False
        pnlDate5.Visible = False
        pnlDate6.Visible = False
        pnlDate7.Visible = False
        pnlDate8.Visible = False
        pnlDate9.Visible = False
        pnlDate10.Visible = False
        pnlExpiration.Visible = False
        pnlConfidential.Visible = False
        pnlRemarks.Visible = False

        boolArchive = False
        strArchive = "0"

        strFields(0) = ""
        strFields(1) = ""
        strFields(2) = ""
        strFields(3) = ""
        strFields(4) = ""
        strFields(5) = ""
        strFields(6) = ""
        strFields(7) = ""
        strFields(8) = ""
        strFields(9) = ""
        strFields(10) = ""
    End Sub

    Private Sub subDefaultValues()
        txtDefaultText.Text = ""
        txtField1.Text = ""
        txtField2.Text = ""
        txtField3.Text = ""
        txtField4.Text = ""
        txtField5.Text = ""
        txtField6.Text = ""
        txtField7.Text = ""
        txtField8.Text = ""
        txtField9.Text = ""
        txtField10.Text = ""
        txtRemarks.Text = ""

        dt = funExecuteQuery("SELECT GETDATE()")

        dtpDefaultDate.Value = dt.Rows(0)(0)
        dtpDate1.Value = dt.Rows(0)(0)
        dtpDate2.Value = dt.Rows(0)(0)
        dtpDate3.Value = dt.Rows(0)(0)
        dtpDate4.Value = dt.Rows(0)(0)
        dtpDate5.Value = dt.Rows(0)(0)
        dtpDate6.Value = dt.Rows(0)(0)
        dtpDate7.Value = dt.Rows(0)(0)
        dtpDate8.Value = dt.Rows(0)(0)
        dtpDate9.Value = dt.Rows(0)(0)
        dtpDate10.Value = dt.Rows(0)(0)
        dtpExpiration.Value = dt.Rows(0)(0)

        chbxExpiration.Checked = False
        dtpExpiration.Checked = False
        chbxConfidential.Checked = False

        lblFileName.Text = ""
        pnlPDF.Visible = False
        PictureBox.Visible = False
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funDocumentAccess(strLinkID, "[Add]") Then
            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True, True, False)
            pnlDepartment.Enabled = False
            gbxFields.Enabled = True
            subDefaultValues()
            strID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")
            txtDefaultText.Text = strDepartmentCode & "-" & strSubdepartmentCode & "-" & strID
            subLoadAttachment("Attachment_Temp")
            txtDefaultText.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funDocumentAccess(strLinkID, "Edit") Then
            boolAdd = False
            subButtonEnable(False, False, False, True, True, True, False)
            pnlDepartment.Enabled = False
            gbxFields.Enabled = True
            subInsertDeleteAttachement("UpdateAttachmentTemp")
            dgvAttachment.DataSource = Nothing
            subLoadAttachment("Attachment_Temp")
            subPreview()
            txtDefaultText.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If funDocumentAccess(strLinkID, "[Delete]") Then
            If MessageBox.Show("Delete Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE [Documents] SET Active = 0, [Created Date] = GETDATE(), [Created By] = '" & strUser &
                                     "' WHERE (ID = " & strID & ")"
                strSQL = strSQL + funAuditTrail(Me.Text, "DELETE", funReplace(strSQL), "")
                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)
                If boolExecuteNoneQuery Then
                    lngDataGridIndex = 0
                    subFormLoad()
                    MessageBox.Show("Deleted successfully!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub subDownloadFile()
        Me.Cursor = Cursors.WaitCursor

        Try
            If Not bytImageData Is Nothing Then

                subFileExist()

                'Open File
                File.WriteAllBytes("Temp\" & lblFileName.Text, bytImageData)

                Process.Start("Temp\" & lblFileName.Text)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub btnDownloadFile_Click(sender As Object, e As EventArgs) Handles btnDownloadFile.Click
        If funDocumentAccess(strLinkID, "[Print]") Then
            subDownloadFile()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnAddSubdepartment_Click(sender As Object, e As EventArgs) Handles btnAddSearchField.Click
        Dim qryIfDataExist = dtSearchFields.AsEnumerable.Where(Function(dr) dr("Search Fields").ToString = cbxSearchField.Text).ToList

        If qryIfDataExist.Count = 0 Then
            dtSearchFields.Rows.Add(cbxSearchField.Text)
            'dgvSearchFields.DataSource = dtSearchFields
        End If

        If btnRemoveSearchField.Enabled = False Then
            btnRemoveSearchField.Enabled = True
        End If
    End Sub

    Private Sub btnRemoveSubdepartment_Click(sender As Object, e As EventArgs) Handles btnRemoveSearchField.Click
        dtSearchFields.Rows.RemoveAt(dgvSearchFields.CurrentRow.Index)
        'dgvSearchFields.DataSource = dtSearchFields
        If dtSearchFields.Rows.Count = 0 Then
            btnRemoveSearchField.Enabled = False
        End If
    End Sub

    Private Sub btnAttachFile_Click(sender As Object, e As EventArgs) Handles btnAttachFile.Click
        Try
            Me.Cursor = Cursors.WaitCursor
            strFilePath = ""
            If (OpenFileDialog.ShowDialog = DialogResult.OK) Then
                strFilePath = OpenFileDialog.FileName

                If strFilePath <> "" Then
                    strFileType = System.IO.Path.GetExtension(strFilePath)
                    lblFileName.Text = System.IO.Path.GetFileName(strFilePath)
                    bytImageData = File.ReadAllBytes(strFilePath)

                    subInsertDeleteAttachement("Insert")
                    subLoadAttachment("Attachment_Temp")
                    subPreview()
                End If
            End If
            Me.Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, "System Message.", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub chbxPreviewPane_CheckedChanged(sender As Object, e As EventArgs) Handles chbxPreviewPane.CheckedChanged
        If chbxPreviewPane.Checked Then
            If dgvAttachment.Rows.Count > 0 Then
                subLoadImage()
            End If
        Else
            pnlPDF.Visible = False
            PictureBox.Visible = False
        End If
    End Sub

    Private Sub chbxIncludeArchive_CheckedChanged(sender As Object, e As EventArgs) Handles chbxIncludeArchive.CheckedChanged
        subDataGridViewLoad(funReplace(txtSearch.Text))
    End Sub

    Private Sub btnRemoveFile_Click(sender As Object, e As EventArgs) Handles btnRemoveFile.Click
        subInsertDeleteAttachement("Delete")
        subLoadAttachment("Attachment_Temp")
        subPreview()
    End Sub

    Private Sub cbxSearchField_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSearchField.SelectedIndexChanged
        If cbxSearchField.Text = "All" Then
            pnlSearchFields.Enabled = False
        Else
            pnlSearchFields.Enabled = True
        End If
    End Sub

    Private Function funSearchFields() As String
        For w = 0 To dtSearchFields.Rows.Count - 1
            If dtSearchFields.Rows(w)("Search Fields") = strFields(10) Then
                If w = 0 Then
                    strComboBoxSearchField = "([File Name]" & " LIKE N'%" & txtSearch.Text & "%')"
                Else
                    strComboBoxSearchField = strComboBoxSearchField & " OR ([File Name]" & " LIKE N'%" & txtSearch.Text & "%')"
                End If
            Else
                For x = 0 To 9
                    If strFields(x) = dtSearchFields.Rows(w)("Search Fields") Then
                        If w = 0 Then
                            strComboBoxSearchField = "(Text" & x + 1 & " LIKE N'%" & txtSearch.Text & "%')"
                        Else
                            strComboBoxSearchField = strComboBoxSearchField & " OR (Text" & x + 1 & " LIKE N'%" & txtSearch.Text & "%')"
                        End If
                        'Exit For
                    End If
                Next
            End If
        Next
        Return strComboBoxSearchField
    End Function

    Private Sub subFileExist()
        If File.Exists(Application.StartupPath & "\Temp\" & lblFileName.Text) Then
            File.Delete(Application.StartupPath & "\Temp\" & lblFileName.Text)
        End If
    End Sub

    Private Sub subPreview()
        If chbxPreviewPane.Checked = True Then
            If strFileType = ".pdf" Then
                PictureBox.Visible = False
                pnlPDF.Visible = True
                PictureBox.Dock = DockStyle.Top
                pnlPDF.Dock = DockStyle.Fill

                subFileExist()

                File.WriteAllBytes("Temp\" & lblFileName.Text, bytImageData)

                AxAcroPDF.src = Application.StartupPath & "\Temp\" & lblFileName.Text
                'pnlPDF.Enabled = False

                System.Threading.Thread.Sleep(500)
                pnlPDF.Enabled = False
                dgvDocuments.Focus()

                pnlPDF.Enabled = True
            Else
                pnlPDF.Visible = False
                PictureBox.Visible = True
                pnlPDF.Dock = DockStyle.Top
                PictureBox.Dock = DockStyle.Fill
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
                PictureBox.Image = bitmap

            End If
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtDefaultText.Text = "" Then
            MessageBox.Show("Please fill-up " & strFields(10) & ".", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If bytImageData Is Nothing Then
            MessageBox.Show("Please select document file.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then
                    dt = funExecuteQuery("SELECT ID FROM [Documents] WHERE ([File Name] = N'" & funReplace(txtDefaultText.Text) &
                                                            "') AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtDefaultText.Focus()
                        MessageBox.Show(strFields(10) & " already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "INSERT INTO [Documents] (ID, [Link ID], [File Name], " &
                            "[File Date], Text1, Date1, Text2, Date2, Text3, Date3, Text4, Date4, Text5, Date5, " &
                        "Text6, Date6, Text7, Date7, Text8, Date8, Text9, Date9, Text10, Date10, Expiration, " &
                        "[Expiration Date], Confidential, Remarks, Active, [Created By], [Created Date], [Page Count]) " &
                        "VALUES ( " & strID &
                        ", " & strLinkID &
                        ", N'" & funReplace(txtDefaultText.Text) &
                        "', '" & dtpDefaultDate.Value &
                        "', N'" & funReplace(txtField1.Text) &
                        "', '" & dtpDate1.Value &
                        "', N'" & funReplace(txtField2.Text) &
                        "', '" & dtpDate2.Value &
                        "', N'" & funReplace(txtField3.Text) &
                        "', '" & dtpDate3.Value &
                        "', N'" & funReplace(txtField4.Text) &
                        "', '" & dtpDate4.Value &
                        "', N'" & funReplace(txtField5.Text) &
                        "', '" & dtpDate5.Value &
                        "', N'" & funReplace(txtField6.Text) &
                        "', '" & dtpDate6.Value &
                        "', N'" & funReplace(txtField7.Text) &
                        "', '" & dtpDate7.Value &
                        "', N'" & funReplace(txtField8.Text) &
                        "', '" & dtpDate8.Value &
                        "', N'" & funReplace(txtField9.Text) &
                        "', '" & dtpDate9.Value &
                        "', N'" & funReplace(txtField10.Text) &
                        "', '" & dtpDate10.Value &
                        "', " & IIf(chbxExpiration.Checked, 1, 0) &
                        ", '" & dtpExpiration.Value &
                        "', " & IIf(chbxConfidential.Checked, 1, 0) &
                        ", N'" & funReplace(txtRemarks.Text) & "', 1, '" & strUser & "', GETDATE(), 1)"
                        strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL), "")
                    End If
                Else
                    dt = funExecuteQuery("SELECT ID FROM [Documents] WHERE ([File Name] = N'" & funReplace(txtDefaultText.Text) &
                                                            "') AND (ID <> " & strID &
                                                            ") AND (Active = 1)")

                    If dt.Rows.Count > 0 Then
                        txtDefaultText.Focus()
                        MessageBox.Show(strFields(10) & " already exist!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else
                        strSQL = "UPDATE [Documents] SET [Link ID] = " & strLinkID &
                            ", [File Name] = N'" & funReplace(txtDefaultText.Text) &
                            "', [File Date] = '" & dtpDefaultDate.Value &
                            "', Text1 = N'" & funReplace(txtField1.Text) &
                            "', Date1 = '" & dtpDate1.Value &
                            "', Text2 = N'" & funReplace(txtField2.Text) &
                            "', Date2 = '" & dtpDate2.Value &
                            "', Text3 = N'" & funReplace(txtField3.Text) &
                            "', Date3 = '" & dtpDate3.Value &
                            "', Text4 = N'" & funReplace(txtField4.Text) &
                            "', Date4 = '" & dtpDate4.Value &
                            "', Text5 = N'" & funReplace(txtField5.Text) &
                            "', Date5 = '" & dtpDate5.Value &
                            "', Text6 = N'" & funReplace(txtField6.Text) &
                            "', Date6 = '" & dtpDate6.Value &
                            "', Text7 = N'" & funReplace(txtField7.Text) &
                            "', Date7 = '" & dtpDate7.Value &
                            "', Text8 = N'" & funReplace(txtField8.Text) &
                            "', Date8 = '" & dtpDate8.Value &
                            "', Text9 = N'" & funReplace(txtField9.Text) &
                            "', Date9 = '" & dtpDate9.Value &
                            "', Text10 = N'" & funReplace(txtField10.Text) &
                            "', Date10 = '" & dtpDate10.Value &
                            "', Expiration = " & IIf(chbxExpiration.Checked, 1, 0) &
                            ", [Expiration Date] = '" & dtpExpiration.Value &
                            "', Confidential = " & IIf(chbxConfidential.Checked, 1, 0) &
                            ", Remarks = N'" & funReplace(txtRemarks.Text) &
                            "', [Created By] = N'" & strUser & "', [Created Date] = GETDATE() " &
                            "WHERE (ID = " & strID & ")"
                        strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL), "")
                    End If
                End If

                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                If boolExecuteNoneQuery Then
                    strSQL = "DELETE FROM Attachment WHERE ([Link ID] = " & strID &
                        ") INSERT INTO Attachment ([Link ID], [Data Image], [Data Name], [Data Type]) SELECT [Link ID], [Data Image], [Data Name], [Data Type] " &
                    "FROM Attachment_Temp WHERE ([Link ID] = " & strID & ")"

                    funExecuteNoneQuery(strSQL)
                    subInsertDeleteAttachement("DeleteAll")
                    boolLoadFirstOrFromSave = True
                    subFormLoad()
                    boolLoadFirstOrFromSave = False
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subInsertDeleteAttachement("DeleteAll")
        subFormLoad()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub subInsertDeleteAttachement(strParam As String)
        Try
            If strParam = "Insert" Then
                strSQL = "INSERT INTO Attachment_Temp ([Link ID], [Data Image], [Data Name], [Data Type]) " &
                "VALUES (" & strID & ", @DataImage, N'" & lblFileName.Text &
                    "', N'" & strFileType & "')"

                connectionSQL = New SqlConnection(strConnection)
                commandSQL = New SqlCommand(strSQL, connectionSQL)

                'We are passing File Name and Image byte data as sql parameters.
                commandSQL.Parameters.Add(New SqlParameter("@DataImage", DirectCast(bytImageData, Object)))

                'Execute the Query
                connectionSQL.Open()
                commandSQL.ExecuteNonQuery()
                connectionSQL.Close()
            ElseIf strParam = "UpdateAttachmentTemp" Then
                strSQL = "INSERT INTO Attachment_Temp ([Link ID], [Data Image], [Data Name], [Data Type]) SELECT [Link ID], [Data Image], [Data Name], [Data Type] " &
                    "FROM Attachment WHERE ([Link ID] = " & strID & ")"

                funExecuteNoneQuery(strSQL)
            ElseIf strParam = "Delete" Then
                strSQL = "DELETE FROM Attachment_Temp WHERE (ID = " & dgvAttachment.Item("ID", dgvAttachment.CurrentRow.Index).Value & ")"

                funExecuteNoneQuery(strSQL)
            ElseIf strParam = "DeleteAll" Then
                strSQL = "DELETE FROM Attachment_Temp WHERE ([Link ID] = " & strID & ")"

                funExecuteNoneQuery(strSQL)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.ToString(), "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub subComboBoxDepartmentLoad()
        strSQL = "SELECT DISTINCT b.Name " &
        "FROM [Assign Subdepartment] AS a INNER JOIN Department AS b ON a.[Department ID] = b.ID INNER JOIN Subdepartment AS c " &
        "ON a.[Subdepartment ID] = c.ID INNER JOIN [Document Access] AS d ON a.[Link ID] = d.[Link ID] " &
        "WHERE (a.Active = 1) And (d.[View] = 1) And (d.Active = 1) And (d.[User ID] = " & lngUser & ") ORDER BY b.Name"

        dt = funExecuteQuery(strSQL)

        cbxDepartment.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxDepartment.Items.Add(dt.Rows(i)("Name") & "")
            Next
            cbxDepartment.SelectedIndex = 0
        Else
            subButtonEnable(False, False, False, False, False, False, False)
        End If
    End Sub

    Private Sub subComboBoxSubdepartmentLoad()
        strSQL = "SELECT c.Name " &
        "FROM [Assign Subdepartment] AS a INNER JOIN Department AS b ON a.[Department ID] = b.ID INNER JOIN Subdepartment AS c " &
        "ON a.[Subdepartment ID] = c.ID INNER JOIN [Document Access] AS d ON a.[Link ID] = d.[Link ID] " &
        "WHERE (a.Active = 1) And (d.[View] = 1) And (d.Active = 1) " &
        "And (b.ID = " & lngComboBoxDepartmentID & ") And (d.[User ID] = " & lngUser & ") ORDER BY c.Name"

        dt = funExecuteQuery(strSQL)

        cbxSubdepartment.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxSubdepartment.Items.Add(dt.Rows(i)("Name") & "")
            Next
            cbxSubdepartment.SelectedIndex = 0
        Else
            subButtonEnable(False, False, False, False, False, False, False)
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subDataGridViewLoad(funReplace(txtSearch.Text))
    End Sub

    Private Sub chbxExpiration_CheckedChanged(sender As Object, e As EventArgs) Handles chbxExpiration.CheckedChanged
        dtpExpiration.Enabled = chbxExpiration.Checked
    End Sub

    Private Sub cbxSearchDateField_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSearchDateField.SelectedIndexChanged
        If cbxSearchDateField.Text = "None" Or cbxSearchDateField.Text = "" Then
            dtpFrom.Enabled = False
            dtpTo.Enabled = False
        Else
            dtpFrom.Enabled = True
            dtpTo.Enabled = True

            If cbxSearchDateField.Text = strFields(11) Then
                strComboBoxSearchFieldDate = "[File Date]"
            Else
                For x = 0 To 9
                    If strFields(x) = cbxSearchDateField.Text Then
                        strComboBoxSearchFieldDate = "Date" & x + 1
                        Exit For
                    End If
                Next
            End If
        End If
    End Sub

    Private Sub cbxDepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxDepartment.SelectedIndexChanged
        strSQL = "SELECT ID, Code FROM Department WHERE (Active = 1) And (Name = N'" & funReplace(cbxDepartment.Text) & "')"

        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            lngComboBoxDepartmentID = dt.Rows(0)("ID")
            strDepartmentCode = ""
            strDepartmentCode = dt.Rows(0)("Code")
            txtDepartment.Text = cbxDepartment.Text
            subComboBoxSubdepartmentLoad()
        End If
    End Sub

    Private Sub cbxSubdepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSubdepartment.SelectedIndexChanged
        strSQL = "SELECT a.[Link ID], b.ID, b.Code, c.Confidential FROM [Assign Subdepartment] AS a INNER JOIN Subdepartment AS b ON a.[Subdepartment ID] = b.ID " &
            "INNER JOIN [Document Access] AS c ON a.[Link ID] = c.[Link ID]" &
        "WHERE (a.Active = 1) AND (a.[Department ID] = " & lngComboBoxDepartmentID & ") And " &
        "(b.Name = N'" & funReplace(cbxSubdepartment.Text) & "')"

        dt = funExecuteQuery(strSQL)

        If dt.Rows.Count > 0 Then
            strLinkID = dt.Rows(0)("Link ID")
            boolConfidential = dt.Rows(0)("Confidential")
            lngComboBoxSubdepartmentID = dt.Rows(0)("ID")
            'strSubdepartmentCode = ""
            strSubdepartmentCode = dt.Rows(0)("Code")
            txtSubdepartment.Text = cbxSubdepartment.Text
            subClearFields()
            subDefaultValues()
            subClearSearchFields()
            boolLoadComboBoxSearch = True
            subDataGridViewLoad(funReplace(txtSearch.Text))
            boolLoadComboBoxSearch = False
        End If
    End Sub

    Private Sub dgvDocuments_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvDocuments.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub

    Private Sub dgvDocuments_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvDocuments.KeyDown
        If e.KeyCode = Keys.Tab Then
            tlsAttachment.Focus()
            btnDownloadFile.Select()
        End If
    End Sub

    Private Sub frmDocuments_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If btnSave.Enabled Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            Else
                subInsertDeleteAttachement("DeleteAll")
                subDeleteTempFiles()
                Me.Dispose()
            End If
        Else
            subInsertDeleteAttachement("DeleteAll")
            subDeleteTempFiles()
            Me.Dispose()
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subDataGridViewLoad(funReplace(txtSearch.Text))
        End If
    End Sub

    Private Sub dgvAttachment_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvAttachment.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subAttachmentCellClick()
        End If
    End Sub

    Private Sub subAttachmentCellClick()
        If dgvAttachment.CurrentCell IsNot Nothing Then
            lblFileName.Text = dgvAttachment.Item("Data Name", dgvAttachment.CurrentRow.Index).Value
            strFileType = dgvAttachment.Item("Data Type", dgvAttachment.CurrentRow.Index).Value
            If chbxPreviewPane.Checked = True Then
                subLoadImage()
            End If
        End If
    End Sub
End Class