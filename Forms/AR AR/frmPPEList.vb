Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports CrystalDecisions.Shared

Public Class frmPPEList

    Private mainForm As frmDigitization


    Dim strSQL, strSQLtoTransactionTable As String
    Dim dt As DataTable
    Dim dtb As DataTable
    Dim boolAdd, boolExecuteNoneQuery, boolDataGridViewCellClick As Boolean
    Dim lngDataGridIndex As Long
    Dim numberPattern As String = "^\d+$"
    Dim lngAccessID As Long = 12
    Dim strTable As String = "[PPE]"
    Dim varCategory, varSupplier, varUnit, varDescription, varBarcode As String
    Dim varCost As Decimal
    Dim varQuantityn, varEstimatedLife As Int32


    Private Sub txtCost_Leave(sender As Object, e As EventArgs) Handles txtCost.Leave
        If txtCost.Text = "" Then
            txtCost.Text = "0.00"
        End If


    End Sub
    Private Sub txtCost_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCost.KeyPress
        If Char.IsControl(e.KeyChar) Then
            Return
        End If

        Dim textBox As TextBox = DirectCast(sender, TextBox)
        If Not (Char.IsDigit(e.KeyChar) Or (e.KeyChar = "."c And Not textBox.Text.Contains("."))) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtQuantity_Leave(sender As Object, e As EventArgs) Handles txtQuantity.Leave
        If txtQuantity.Text = "" Then
            txtQuantity.Text = "0"
        End If


    End Sub
    Private Sub txtQuantity_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQuantity.KeyPress
        If Char.IsControl(e.KeyChar) Then
            Return
        End If

        Dim textBox As TextBox = DirectCast(sender, TextBox)
        If Not (Char.IsDigit(e.KeyChar) Or (e.KeyChar = "."c And Not textBox.Text.Contains("."))) Then
            e.Handled = True
        End If
    End Sub


    Private Sub txtLife_Leave(sender As Object, e As EventArgs) Handles txtLife.Leave
        If txtLife.Text = "" Then
            txtLife.Text = "0"
        End If


    End Sub
    Private Sub txtLife_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLife.KeyPress
        If Char.IsControl(e.KeyChar) Then
            Return
        End If

        Dim textBox As TextBox = DirectCast(sender, TextBox)
        If Not (Char.IsDigit(e.KeyChar) Or (e.KeyChar = "."c And Not textBox.Text.Contains("."))) Then
            e.Handled = True
        End If
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        If gbDescription IsNot Nothing Then
            gbDescription.BackgroundImage = resourcesManager.activeBackground
            gbDescription.BackgroundImageLayout = ImageLayout.Stretch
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

    Private Sub frmSubdepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon


        SetPanelBackgroundImages()


        Top = 0
        Left = 0

        AddHandler txtCost.TextChanged, AddressOf CalculateDepreciation
        AddHandler txtLife.TextChanged, AddressOf CalculateDepreciation
        AddHandler dtpDateAcquired.ValueChanged, AddressOf CalculateDepreciation

        txtSearch.Text = ""
        subFormLoad()
        dgList.ForeColor = Color.Black
    End Sub
    Private Function funValidate(email As String, validatedEmail As TextBox, validator As String, aliasName As String)

        If Regex.IsMatch(email, validator) Then
            validatedEmail.BackColor = SystemColors.Window ' Reset to default color if valid
            validatedEmail.ForeColor = SystemColors.WindowText
            Return True
        Else
            validatedEmail.BackColor = Color.LightCoral ' Light red background
            validatedEmail.ForeColor = Color.Black ' Black text color
            MessageBox.Show($"Invalid format for {aliasName}.", "Validation Result", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
    End Function
    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If btnSave.Enabled Then
            If MessageBox.Show("Do you want to discard changes?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            Else
                Me.Dispose()
            End If
        Else
            Me.Dispose()
        End If
    End Sub

    Private Sub subFormLoad()
        txtUnit.Text = ""
        subComboBoxLoad("Name", "[PPE Category]", cbxCategory)
        subComboBoxLoad("Name", "[PPE Supplier]", cbxSupplier)
        subDataGridViewLoad()
        subArrangeGrid()
        updateDepreciation()
        gbDescription.Enabled = False
        gbList.Enabled = True
        boolAdd = True
        txtSearch.Focus()
    End Sub

    Private Sub updateDepreciation()
        Try
            Dim dt As DataTable = funExecuteQuery("SELECT ID, Cost, [Estimated Useful Life], [Date Acquired] FROM PPE WHERE Active = 1")

            For Each row As DataRow In dt.Rows
                Dim id As Integer = Convert.ToInt32(row("ID"))
                Dim cost As Decimal = Convert.ToDecimal(row("Cost"))
                Dim usefulLife As Integer = Convert.ToInt32(row("Estimated Useful Life"))
                Dim dateAcquired As Date = Convert.ToDateTime(row("Date Acquired"))

                If usefulLife <= 0 Then Continue For

                Dim depreciationRate As Decimal = 100D / usefulLife
                Dim annualDepreciation As Decimal = cost / usefulLife

                Dim yearsDepreciated As Integer = CInt(DateDiff(DateInterval.Year, dateAcquired, DateTime.Now))

                Dim netBookValue As Decimal = cost - (annualDepreciation * yearsDepreciated)

                If netBookValue < 0 Then netBookValue = 0

                Dim updateQuery As String = "UPDATE PPE SET [Depreciation Rate] = " & depreciationRate &
                                            ", [Depreciation Value] = " & annualDepreciation &
                                            ", [Net Book Value] = " & netBookValue &
                                            " WHERE ID = " & id

                funExecuteQuery(updateQuery)
            Next


        Catch ex As Exception
            MessageBox.Show("Error updating depreciation values: " & ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub subDataGridViewLoad()
        strSQL = "SELECT a.ID, a.[Category ID], a.[Supplier ID], a.[PPE Number], a.Unit, a.Description, b.Name AS 'Category', c.Name as Supplier, a.Cost, a.Barcode, a.Quantity, a.[Date Acquired], a.[Estimated Useful Life] as [Estimated Useful Life (in years)], a.[Depreciation Rate] as [Depreciation Rate (%)], a.[Depreciation Value], a.[Net Book Value], a.[PO Number], a.[PR Number], a.[Invoice Number], a.[AIR Number], a.[RIS Number], a.Remarks " &
        " FROM " & strTable & " As a" &
        " INNER JOIN [PPE Category] As b On a.[Category ID] = b.ID " &
        " INNER JOIN [PPE Supplier] As c On a.[Supplier ID] = c.ID " &
        "WHERE (a.Active = 1) ORDER BY a.Unit"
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
            dgList.CurrentCell = dgList.Rows(lngDataGridIndex).Cells(3)
        End If
    End Sub
    Private Sub subComboBoxLoad(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox)
        strSQL = "SELECT " & strDatabaseColumn & " FROM " & strDatabaseTable & " WHERE Active = 1"

        dt = funExecuteQuery(strSQL)

        cbxParam.Items.Clear()
        If dt.Rows.Count > 0 Then
            For i = 0 To dt.Rows.Count - 1
                cbxParam.Items.Add(dt.Rows(i)(strDatabaseColumn) & "")
            Next
            cbxParam.SelectedIndex = 0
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

    Private Sub subArrangeGrid()
        With dgList

            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White

            .Columns("ID").Visible = False
            .Columns("Category ID").Visible = False
            .Columns("Supplier ID").Visible = False
            .Columns("PPE Number").Width = 150
            .Columns("Unit").Width = 150
            .Columns("Description").Width = 250
            .Columns("Supplier").Width = 250
            .Columns("Category").Width = 250
            .Columns("Cost").Width = 100
            .Columns("Barcode").Width = 100
            .Columns("Quantity").Width = 90
            .Columns("Estimated Useful Life (in years)").Width = 100
            .Columns("Depreciation Rate (%)").Width = 120
            .Columns("Depreciation Value").Width = 120
            .Columns("Net Book Value").Width = 120
            .Columns("PO Number").Width = 120
            .Columns("PR Number").Width = 120
            .Columns("Invoice Number").Width = 120
            .Columns("AIR Number").Width = 120
            .Columns("RIS Number").Width = 120
            .Columns("Remarks").Width = 200

        End With
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If funAccess(lngAccessID, "[Add]") Then
            txtSearch.Text = ""


            subClearFields()

            Dim currentYear As String = Now.Year.ToString.Substring(2, 2)
            Dim currentMonth As String = Now.Month.ToString("D2")

            Dim query As String = "SELECT COUNT(*) FROM [PPE] WHERE YEAR([Created Date]) = " & Now.Year & " AND MONTH([Created Date]) = " & Now.Month
            Dim dt As DataTable = funExecuteQuery(query)

            Dim recordCount As Integer = 0
            If dt.Rows.Count > 0 Then
                recordCount = Convert.ToInt32(dt.Rows(0)(0)) + 1
            End If

            Dim ppeNumber As String = ""

            Do
                Dim formattedCount As String = recordCount.ToString("D4")
                ppeNumber = currentYear & "-" & currentMonth & "-" & formattedCount

                Dim checkQuery As String = "SELECT COUNT(*) FROM [PPE] WHERE [PPE Number] = N'" & ppeNumber & "'"
                Dim checkDt As DataTable = funExecuteQuery(checkQuery)

                If Convert.ToInt32(checkDt.Rows(0)(0)) > 0 Then
                    recordCount += 1
                Else
                    Exit Do
                End If
            Loop
            txtPPENumber.Text = ppeNumber

            lngDataGridIndex = 0
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtUnit.Text = ""
            txtLife.Text = ""
            cbxCategory.Focus()




        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If funAccess(lngAccessID, "Edit") Then
            lngDataGridIndex = dgList.CurrentCell.RowIndex
            boolAdd = False
            subButtonEnable(False, False, False, True, True)
            gbDescription.Enabled = True
            gbList.Enabled = False
            txtUnit.Focus()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If funAccess(lngAccessID, "[Delete]") Then


            If MessageBox.Show("Delete this Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                strSQL = "UPDATE " & strTable & " SET Active = 0, [Modified Date] = GETDATE(), [Modified By] = '" & strUser &
                                     "' WHERE (ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value & ")"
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
    Private Function funGetID(strDatabaseColumn As String, strDatabaseTable As String, cbxParam As ComboBox) As Integer
        If boolDataGridViewCellClick Then
            strSQL = "SELECT ID FROM " & strDatabaseTable & " WHERE (" & strDatabaseColumn & " = N'" & cbxParam.Text & "')"
            dt = funExecuteQuery(strSQL)
            Return dt.Rows(0)("ID")
        End If
        Return dt.Rows(0)("ID")
    End Function
    Private Sub subClearFields()
        txtUnit.Text = ""
        txtBarcode.Text = ""
        txtCost.Text = ""
        txtDescription.Text = ""
        txtQuantity.Text = ""
        cbxCategory.Text = ""
        txtLife.Text = ""
        txtDeprecationRate.Text = ""
        txtDepreciationValue.Text = ""
        txtNetBookValue.Text = ""
        txtPONumber.Text = ""
        txtPRNumber.Text = ""
        txtInvoiceNumber.Text = ""
        txtAIRNumber.Text = ""
        txtRISNumber.Text = ""
        txtRemarks.Text = ""
        dtpDateAcquired.Value = funGetServerDateTime()


    End Sub





    Private Sub CalculateDepreciation(sender As Object, e As EventArgs)
        If String.IsNullOrEmpty(txtCost.Text) OrElse
       String.IsNullOrEmpty(txtLife.Text) OrElse
       Not IsNumeric(txtCost.Text) OrElse
       Not IsNumeric(txtLife.Text) Then
            txtDeprecationRate.Text = ""
            txtDepreciationValue.Text = ""
            txtNetBookValue.Text = ""
            Exit Sub
        End If


        Dim cost As Decimal = Convert.ToDecimal(txtCost.Text)
        Dim usefulLife As Integer = Convert.ToInt32(txtLife.Text)

        If usefulLife <= 0 Then
            txtDeprecationRate.Text = ""
            txtDepreciationValue.Text = ""
            txtNetBookValue.Text = ""
            Exit Sub
        End If


        Dim depreciationRate As Decimal = 100D / usefulLife
        txtDeprecationRate.Text = depreciationRate.ToString("0.00")


        Dim depreciationValue As Decimal = cost / usefulLife
        txtDepreciationValue.Text = depreciationValue.ToString("0.00")


        Dim yearsElapsed As Integer = DateTime.Now.Year - dtpDateAcquired.Value.Year
        Dim netBookValue As Decimal = cost - (depreciationValue * yearsElapsed)


        If netBookValue < 0 Then netBookValue = 0
        txtNetBookValue.Text = netBookValue.ToString("0.00")
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        subTriggerButtonPrint()
    End Sub

    Public Sub subTriggerButtonPrint()
        With dgList
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 99)
            .DefaultCellStyle.SelectionForeColor = Color.White
        End With
        Dim strStoredProcedure() As String = {"SP_PPE_Life"}
        Dim strSqlParameter() As String = {}
        Dim strDataType() As String = {}
        Dim strDataValue() As String = {}

        subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, {"PPE.rpt"}, "Table of Estimated Useful Life of Property, Plant and Equipment")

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

    Private Sub btnCafoa_Click(sender As Object, e As EventArgs) Handles btnCafoa.Click
        dialogAcknowledgement.ppe_selected = dgList.SelectedRows(0).Cells("ID").Value.ToString()
        dialogAcknowledgement.ShowDialog()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtUnit.Text = "" Or txtBarcode.Text = "" Or txtCost.Text = "" Or txtDescription.Text = "" Or txtQuantity.Text = "" Or cbxCategory.Text = "" Then

            MessageBox.Show("Please fill-up the form.", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim linkID = funGetServerDateTime.ToString("MMddyyyyHHmmssffff")

        Dim costValue As String = If(IsNumeric(txtCost.Text), txtCost.Text, "0.00")
        Dim quantityValue As String = If(IsNumeric(txtQuantity.Text), txtQuantity.Text, "0")
        Dim lifeValue As String = If(IsNumeric(txtLife.Text), txtLife.Text, "0")

        Dim dateAcquired As Date = DateTime.Parse(dtpDateAcquired.Value)


        Dim cost As Decimal = Decimal.Parse(txtCost.Text)
        Dim usefulLife As Integer = Integer.Parse(txtLife.Text)


        Dim depreciationRate As Decimal = 100D / usefulLife
        Dim annualDepreciation As Decimal = cost / usefulLife

        Dim yearsDepreciated As Integer = CInt(DateDiff(DateInterval.Year, dateAcquired, DateTime.Now))

        Dim netBookValue As Decimal = cost - (annualDepreciation * yearsDepreciated)

        If netBookValue < 0 Then netBookValue = 0

        Dim Status, DocumentType As String
        Status = "Posted"
        DocumentType = "Property, Plant and Equiptment"

        Try
            If MessageBox.Show("Save Data?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

                If boolAdd Then

                    dt = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Unit = N'" & funReplace(txtUnit.Text) &
                                                            "')) AND (Active = 1)")

                    dtb = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ((Barcode = N'" & funReplace(txtBarcode.Text) &
                                                            "')) AND (Active = 1)")









                    strSQL = "INSERT INTO " & strTable & " ([Link ID], [Category ID], [Supplier ID], [PPE Number], Unit, Description, Cost, Barcode, Quantity, [Date Acquired], [Estimated Useful Life], [Depreciation Rate], [Depreciation Value], [Net Book Value], [PO Number], [PR Number], [Invoice Number], [AIR Number], [RIS Number], Remarks,  Active, [Created By], [Created Date]) " &
"VALUES (" & linkID & ", " &
funGetID("Name", "[PPE Category]", cbxCategory) & ", " &
funGetID("Name", "[PPE Supplier]", cbxSupplier) & ", " &
"N'" & txtPPENumber.Text.Replace("'", "''") & "', " &
"N'" & txtUnit.Text.Replace("'", "''") & "', " &
"N'" & txtDescription.Text.Replace("'", "''") & "', " &
"CAST(" & cost & " AS DECIMAL(10,2)), " &
"N'" & txtBarcode.Text.Replace("'", "''") & "', " &
"CAST(" & txtQuantity.Text & " AS INT), " &
"'" & Convert.ToDateTime(dtpDateAcquired.Text).ToString("yyyy-MM-dd HH:mm:ss") & "', " &
"CAST(" & usefulLife & " AS INT), " &
"CAST(" & depreciationRate & " AS DECIMAL(10,2)), " &
"CAST(" & annualDepreciation & " AS DECIMAL(10,2)), " &
"CAST(" & netBookValue & " AS DECIMAL(10,2)), " &
"N'" & txtPONumber.Text.Replace("'", "''") & "', " &
"N'" & txtPRNumber.Text.Replace("'", "''") & "', " &
"N'" & txtInvoiceNumber.Text.Replace("'", "''") & "', " &
"N'" & txtAIRNumber.Text.Replace("'", "''") & "', " &
"N'" & txtRISNumber.Text.Replace("'", "''") & "', " &
"N'" & txtRemarks.Text.Replace("'", "''") & "', " &
"1, '" & strUser & "', GETDATE())"

                    strSQL = strSQL + funAuditTrail(Me.Text, "ADD", funReplace(strSQL), "")

                    strSQLtoTransactionTable = String.Format("
                INSERT INTO [Transaction Table] 
                ([Link ID], [Status], [AP AR], [Document Type ID], [Invoice Date])
                VALUES ('{0}', '{1}', '{2}', '{3}', '{4}')",
       linkID.Replace("'", "''"),
       Status.Replace("'", "''"),
       DocumentType.Replace("'", "''"),
       "32",
       funGetServerDateTime().ToString("yyyy-MM-dd"))

                    funExecuteNoneQuery(strSQLtoTransactionTable)



                Else



                    Dim dtPPE As DataTable = funExecuteQuery("SELECT ID FROM " & strTable & " WHERE ([PPE Number] = N'" & txtPPENumber.Text.Replace("'", "''") & "') " &
                                          "AND (ID <> " & dgList.Item(0, dgList.CurrentRow.Index).Value & ") " &
                                          "AND (Active = 1)")



                    If dtPPE.Rows.Count > 0 Then
                        txtPPENumber.Focus()
                        MessageBox.Show("PPE Number already exists!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Exit Sub
                    Else


                        strSQL = "UPDATE " & strTable & " SET " &
"[PPE Number] = N'" & txtPPENumber.Text.Replace("'", "''") & "', " &
"Unit = N'" & txtUnit.Text.Replace("'", "''") & "', " &
"[Category ID] = " & funGetID("Name", "[PPE Category]", cbxCategory) & ", " &
"[Supplier ID] = " & funGetID("Name", "[PPE Supplier]", cbxSupplier) & ", " &
"Description = N'" & txtDescription.Text.Replace("'", "''") & "', " &
"Cost = CAST(" & cost & " AS DECIMAL(10,2)), " &
"Barcode = N'" & txtBarcode.Text.Replace("'", "''") & "', " &
"Quantity = CAST(" & txtQuantity.Text & " AS INT), " &
"[Date Acquired] = N'" & Convert.ToDateTime(dtpDateAcquired.Text).ToString("yyyy-MM-dd HH:mm:ss") & "', " &
"[Estimated Useful Life] = CAST(" & usefulLife & " AS INT), " &
"[Depreciation Rate] = CAST(" & depreciationRate & " AS DECIMAL(10,2)), " &
"[Depreciation Value] = CAST(" & annualDepreciation & " AS DECIMAL(10,2)), " &
"[Net Book Value] = CAST(" & netBookValue & " AS DECIMAL(10,2)), " &
"[PO Number] = N'" & txtPONumber.Text.Replace("'", "''") & "', " &
"[PR Number] = N'" & txtPRNumber.Text.Replace("'", "''") & "', " &
"[Invoice Number] = N'" & txtInvoiceNumber.Text.Replace("'", "''") & "', " &
"[AIR Number] = N'" & txtAIRNumber.Text.Replace("'", "''") & "', " &
"[RIS Number] = N'" & txtRISNumber.Text.Replace("'", "''") & "', " &
"Remarks = N'" & txtRemarks.Text.Replace("'", "''") & "', " &
"[Modified By] = '" & strUser & "', " &
"[Modified Date] = GETDATE() " &
"WHERE ID = " & dgList.Item(0, dgList.CurrentRow.Index).Value

                        strSQL = strSQL + funAuditTrail(Me.Text, "EDIT", funReplace(strSQL), "")

                    End If

                End If

                boolExecuteNoneQuery = funExecuteNoneQuery(strSQL)

                If boolExecuteNoneQuery Then
                    subFormLoad()
                    MessageBox.Show("Data Saved!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    If strSourceForm = frmAllocation.Text Then
                        frmAllocation.subSubdepartmentComboBoxLoad()
                    End If
                End If

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, "System Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        subFormLoad()
    End Sub



    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub




    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        subSearch()
    End Sub

    Private Sub dgList_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgList.CurrentCellChanged
        If boolDataGridViewCellClick Then
            subDataGridViewCellClick()
        End If
    End Sub
    Private Sub subSearch()
        TryCast(dgList.DataSource, DataTable).DefaultView.RowFilter = String.Format("Unit like '%" & txtSearch.Text & "%' Or Barcode like '%" & txtSearch.Text & "%' Or Description like '%" & txtSearch.Text & "%' Or Category like '%" & txtSearch.Text & "%' Or [PPE Number] like '%" & txtSearch.Text & "%'")
        If dgList.Rows.Count > 0 Then
            subButtonEnable(True, True, True, False, False)
        Else
            subButtonEnable(True, False, False, False, False)
        End If


    End Sub
    Private Sub subDataGridViewCellClick()
        If Not dgList.CurrentCell Is Nothing Then
            txtPPENumber.Text = If(Convert.IsDBNull(dgList.Item("PPE Number", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("PPE Number", dgList.CurrentRow.Index).Value.ToString())
            txtUnit.Text = If(Convert.IsDBNull(dgList.Item("Unit", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Unit", dgList.CurrentRow.Index).Value.ToString())
            txtDescription.Text = If(Convert.IsDBNull(dgList.Item("Description", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Description", dgList.CurrentRow.Index).Value.ToString())
            cbxCategory.Text = If(Convert.IsDBNull(dgList.Item("Category", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Category", dgList.CurrentRow.Index).Value.ToString())
            cbxSupplier.Text = If(Convert.IsDBNull(dgList.Item("Supplier", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Supplier", dgList.CurrentRow.Index).Value.ToString())
            txtCost.Text = If(Convert.IsDBNull(dgList.Item("Cost", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Cost", dgList.CurrentRow.Index).Value.ToString())
            txtBarcode.Text = If(Convert.IsDBNull(dgList.Item("Barcode", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Barcode", dgList.CurrentRow.Index).Value.ToString())
            txtQuantity.Text = If(Convert.IsDBNull(dgList.Item("Quantity", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Quantity", dgList.CurrentRow.Index).Value.ToString())
            Dim dateValue As Object = dgList.Item("Date Acquired", dgList.CurrentRow.Index).Value
            If Not IsDBNull(dateValue) AndAlso Not String.IsNullOrEmpty(dateValue.ToString()) Then
                dtpDateAcquired.Value = Convert.ToDateTime(dateValue)
            Else
                dtpDateAcquired.Value = DateTime.Now
            End If
            txtLife.Text = If(Convert.IsDBNull(dgList.Item("Estimated Useful Life (in years)", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Estimated Useful Life (in years)", dgList.CurrentRow.Index).Value.ToString())
            txtDeprecationRate.Text = If(Convert.IsDBNull(dgList.Item("Depreciation Rate (%)", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Depreciation Rate (%)", dgList.CurrentRow.Index).Value.ToString())
            txtDepreciationValue.Text = If(Convert.IsDBNull(dgList.Item("Depreciation Value", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Depreciation Value", dgList.CurrentRow.Index).Value.ToString())
            txtNetBookValue.Text = If(Convert.IsDBNull(dgList.Item("Net Book Value", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Net Book Value", dgList.CurrentRow.Index).Value.ToString())
            txtPONumber.Text = If(Convert.IsDBNull(dgList.Item("PO Number", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("PO Number", dgList.CurrentRow.Index).Value.ToString())
            txtPRNumber.Text = If(Convert.IsDBNull(dgList.Item("PR Number", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("PR Number", dgList.CurrentRow.Index).Value.ToString())
            txtInvoiceNumber.Text = If(Convert.IsDBNull(dgList.Item("Invoice Number", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Invoice Number", dgList.CurrentRow.Index).Value.ToString())
            txtAIRNumber.Text = If(Convert.IsDBNull(dgList.Item("AIR Number", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("AIR Number", dgList.CurrentRow.Index).Value.ToString())
            txtRISNumber.Text = If(Convert.IsDBNull(dgList.Item("RIS Number", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("RIS Number", dgList.CurrentRow.Index).Value.ToString())
            txtRemarks.Text = If(Convert.IsDBNull(dgList.Item("Remarks", dgList.CurrentRow.Index).Value), String.Empty, dgList.Item("Remarks", dgList.CurrentRow.Index).Value.ToString())

        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            subSearch()
        End If
    End Sub
End Class