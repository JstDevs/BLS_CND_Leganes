<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dialogItem
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(dialogItem))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.gbxItem = New System.Windows.Forms.GroupBox()
        Me.pnlItems = New System.Windows.Forms.Panel()
        Me.cbxNormalBalance = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtParticulars = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.checkBoxVatable = New System.Windows.Forms.CheckBox()
        Me.txtFPP = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtDiscounts = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.txtTotalDeduction = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtAccountID = New System.Windows.Forms.TextBox()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.txtItemPrice = New System.Windows.Forms.TextBox()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.txtPID = New System.Windows.Forms.TextBox()
        Me.txtTaxCodeID = New System.Windows.Forms.TextBox()
        Me.txtTaxRate = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cbxTaxCode = New System.Windows.Forms.ComboBox()
        Me.txtBudgetID = New System.Windows.Forms.TextBox()
        Me.txtUnitID = New System.Windows.Forms.TextBox()
        Me.txtItemID = New System.Windows.Forms.TextBox()
        Me.cbxChargeAccount = New System.Windows.Forms.ComboBox()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.cbxItemlist = New System.Windows.Forms.ComboBox()
        Me.txtSubtotal = New System.Windows.Forms.TextBox()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.btnAddSearchField = New System.Windows.Forms.Button()
        Me.cbxUnitList = New System.Windows.Forms.ComboBox()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.Panel1.SuspendLayout()
        Me.gbxItem.SuspendLayout()
        Me.pnlItems.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.gbxItem)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(399, 456)
        Me.Panel1.TabIndex = 0
        '
        'gbxItem
        '
        Me.gbxItem.Controls.Add(Me.pnlItems)
        Me.gbxItem.Dock = System.Windows.Forms.DockStyle.Top
        Me.gbxItem.Location = New System.Drawing.Point(0, 0)
        Me.gbxItem.Name = "gbxItem"
        Me.gbxItem.Size = New System.Drawing.Size(399, 475)
        Me.gbxItem.TabIndex = 27
        Me.gbxItem.TabStop = False
        Me.gbxItem.Text = "Item Details"
        '
        'pnlItems
        '
        Me.pnlItems.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.pnlItems.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pnlItems.Controls.Add(Me.cbxNormalBalance)
        Me.pnlItems.Controls.Add(Me.Label7)
        Me.pnlItems.Controls.Add(Me.Label6)
        Me.pnlItems.Controls.Add(Me.txtParticulars)
        Me.pnlItems.Controls.Add(Me.Label5)
        Me.pnlItems.Controls.Add(Me.checkBoxVatable)
        Me.pnlItems.Controls.Add(Me.txtFPP)
        Me.pnlItems.Controls.Add(Me.Label3)
        Me.pnlItems.Controls.Add(Me.txtRemarks)
        Me.pnlItems.Controls.Add(Me.Label1)
        Me.pnlItems.Controls.Add(Me.txtDiscounts)
        Me.pnlItems.Controls.Add(Me.Label22)
        Me.pnlItems.Controls.Add(Me.txtTotalDeduction)
        Me.pnlItems.Controls.Add(Me.Label19)
        Me.pnlItems.Controls.Add(Me.txtAccountID)
        Me.pnlItems.Controls.Add(Me.Label36)
        Me.pnlItems.Controls.Add(Me.Label32)
        Me.pnlItems.Controls.Add(Me.txtItemPrice)
        Me.pnlItems.Controls.Add(Me.Label34)
        Me.pnlItems.Controls.Add(Me.txtPID)
        Me.pnlItems.Controls.Add(Me.txtTaxCodeID)
        Me.pnlItems.Controls.Add(Me.txtTaxRate)
        Me.pnlItems.Controls.Add(Me.Label2)
        Me.pnlItems.Controls.Add(Me.cbxTaxCode)
        Me.pnlItems.Controls.Add(Me.txtBudgetID)
        Me.pnlItems.Controls.Add(Me.txtUnitID)
        Me.pnlItems.Controls.Add(Me.txtItemID)
        Me.pnlItems.Controls.Add(Me.cbxChargeAccount)
        Me.pnlItems.Controls.Add(Me.Label31)
        Me.pnlItems.Controls.Add(Me.cbxItemlist)
        Me.pnlItems.Controls.Add(Me.txtSubtotal)
        Me.pnlItems.Controls.Add(Me.Label35)
        Me.pnlItems.Controls.Add(Me.txtQty)
        Me.pnlItems.Controls.Add(Me.btnAddSearchField)
        Me.pnlItems.Controls.Add(Me.cbxUnitList)
        Me.pnlItems.Controls.Add(Me.Label37)
        Me.pnlItems.Controls.Add(Me.Label4)
        Me.pnlItems.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlItems.Location = New System.Drawing.Point(3, 16)
        Me.pnlItems.Name = "pnlItems"
        Me.pnlItems.Size = New System.Drawing.Size(393, 440)
        Me.pnlItems.TabIndex = 0
        '
        'cbxNormalBalance
        '
        Me.cbxNormalBalance.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxNormalBalance.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxNormalBalance.FormattingEnabled = True
        Me.cbxNormalBalance.Items.AddRange(New Object() {"Debit", "Credit"})
        Me.cbxNormalBalance.Location = New System.Drawing.Point(243, 273)
        Me.cbxNormalBalance.Name = "cbxNormalBalance"
        Me.cbxNormalBalance.Size = New System.Drawing.Size(130, 21)
        Me.cbxNormalBalance.TabIndex = 107
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label7.Location = New System.Drawing.Point(240, 255)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(122, 15)
        Me.Label7.TabIndex = 106
        Me.Label7.Text = "Normal Balance : "
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.Label6.Location = New System.Drawing.Point(16, 386)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(157, 15)
        Me.Label6.TabIndex = 105
        Me.Label6.Text = "(check if adjust to 1.12)"
        '
        'txtParticulars
        '
        Me.txtParticulars.Location = New System.Drawing.Point(19, 179)
        Me.txtParticulars.Name = "txtParticulars"
        Me.txtParticulars.Size = New System.Drawing.Size(200, 20)
        Me.txtParticulars.TabIndex = 94
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label5.Location = New System.Drawing.Point(3, 419)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(287, 15)
        Me.Label5.TabIndex = 92
        Me.Label5.Text = "*If Item is vatable add the price vat included"
        '
        'checkBoxVatable
        '
        Me.checkBoxVatable.AutoSize = True
        Me.checkBoxVatable.BackColor = System.Drawing.Color.Transparent
        Me.checkBoxVatable.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold)
        Me.checkBoxVatable.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.checkBoxVatable.Location = New System.Drawing.Point(18, 368)
        Me.checkBoxVatable.Name = "checkBoxVatable"
        Me.checkBoxVatable.Size = New System.Drawing.Size(74, 19)
        Me.checkBoxVatable.TabIndex = 91
        Me.checkBoxVatable.Text = "Vatable"
        Me.checkBoxVatable.UseVisualStyleBackColor = False
        '
        'txtFPP
        '
        Me.txtFPP.Enabled = False
        Me.txtFPP.Location = New System.Drawing.Point(19, 138)
        Me.txtFPP.Multiline = True
        Me.txtFPP.Name = "txtFPP"
        Me.txtFPP.Size = New System.Drawing.Size(200, 20)
        Me.txtFPP.TabIndex = 90
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label3.Location = New System.Drawing.Point(17, 118)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(45, 15)
        Me.Label3.TabIndex = 89
        Me.Label3.Text = "FPP : "
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(19, 53)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(200, 65)
        Me.txtRemarks.TabIndex = 88
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label1.Location = New System.Drawing.Point(16, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 15)
        Me.Label1.TabIndex = 87
        Me.Label1.Text = "Remarks : "
        '
        'txtDiscounts
        '
        Me.txtDiscounts.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscounts.ForeColor = System.Drawing.Color.Black
        Me.txtDiscounts.Location = New System.Drawing.Point(240, 212)
        Me.txtDiscounts.Name = "txtDiscounts"
        Me.txtDiscounts.Size = New System.Drawing.Size(204, 20)
        Me.txtDiscounts.TabIndex = 56
        Me.txtDiscounts.Text = "0"
        Me.txtDiscounts.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscounts.Visible = False
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.BackColor = System.Drawing.Color.Transparent
        Me.Label22.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label22.Location = New System.Drawing.Point(237, 196)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(94, 15)
        Me.Label22.TabIndex = 57
        Me.Label22.Text = "Discounts : %"
        Me.Label22.Visible = False
        '
        'txtTotalDeduction
        '
        Me.txtTotalDeduction.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalDeduction.ForeColor = System.Drawing.Color.Red
        Me.txtTotalDeduction.Location = New System.Drawing.Point(240, 174)
        Me.txtTotalDeduction.Name = "txtTotalDeduction"
        Me.txtTotalDeduction.Size = New System.Drawing.Size(204, 20)
        Me.txtTotalDeduction.TabIndex = 54
        Me.txtTotalDeduction.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTotalDeduction.Visible = False
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.BackColor = System.Drawing.Color.Transparent
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label19.Location = New System.Drawing.Point(237, 158)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(132, 15)
        Me.Label19.TabIndex = 55
        Me.Label19.Text = "Withheld and EWT :"
        Me.Label19.Visible = False
        '
        'txtAccountID
        '
        Me.txtAccountID.BackColor = System.Drawing.SystemColors.Control
        Me.txtAccountID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtAccountID.Location = New System.Drawing.Point(262, 318)
        Me.txtAccountID.Name = "txtAccountID"
        Me.txtAccountID.Size = New System.Drawing.Size(18, 13)
        Me.txtAccountID.TabIndex = 53
        Me.txtAccountID.Visible = False
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.BackColor = System.Drawing.Color.Transparent
        Me.Label36.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label36.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label36.Location = New System.Drawing.Point(240, 237)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(41, 15)
        Me.Label36.TabIndex = 12
        Me.Label36.Text = "Unit :"
        Me.Label36.Visible = False
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.BackColor = System.Drawing.Color.Transparent
        Me.Label32.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label32.Location = New System.Drawing.Point(16, 323)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(81, 15)
        Me.Label32.TabIndex = 19
        Me.Label32.Text = "Sub-Total : "
        '
        'txtItemPrice
        '
        Me.txtItemPrice.Location = New System.Drawing.Point(19, 295)
        Me.txtItemPrice.Name = "txtItemPrice"
        Me.txtItemPrice.Size = New System.Drawing.Size(200, 20)
        Me.txtItemPrice.TabIndex = 8
        Me.txtItemPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.BackColor = System.Drawing.Color.Transparent
        Me.Label34.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label34.Location = New System.Drawing.Point(16, 279)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(84, 15)
        Me.Label34.TabIndex = 17
        Me.Label34.Text = "Item Price : "
        '
        'txtPID
        '
        Me.txtPID.BackColor = System.Drawing.SystemColors.Control
        Me.txtPID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPID.Enabled = False
        Me.txtPID.Location = New System.Drawing.Point(214, 438)
        Me.txtPID.Name = "txtPID"
        Me.txtPID.Size = New System.Drawing.Size(35, 13)
        Me.txtPID.TabIndex = 47
        Me.txtPID.Visible = False
        '
        'txtTaxCodeID
        '
        Me.txtTaxCodeID.BackColor = System.Drawing.SystemColors.Control
        Me.txtTaxCodeID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTaxCodeID.Enabled = False
        Me.txtTaxCodeID.Location = New System.Drawing.Point(252, 321)
        Me.txtTaxCodeID.Name = "txtTaxCodeID"
        Me.txtTaxCodeID.Size = New System.Drawing.Size(17, 13)
        Me.txtTaxCodeID.TabIndex = 46
        Me.txtTaxCodeID.Visible = False
        '
        'txtTaxRate
        '
        Me.txtTaxRate.Enabled = False
        Me.txtTaxRate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTaxRate.ForeColor = System.Drawing.Color.Red
        Me.txtTaxRate.Location = New System.Drawing.Point(240, 136)
        Me.txtTaxRate.Name = "txtTaxRate"
        Me.txtTaxRate.Size = New System.Drawing.Size(204, 20)
        Me.txtTaxRate.TabIndex = 44
        Me.txtTaxRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTaxRate.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label2.Location = New System.Drawing.Point(237, 80)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(79, 15)
        Me.Label2.TabIndex = 43
        Me.Label2.Text = "Tax Code : "
        Me.Label2.Visible = False
        '
        'cbxTaxCode
        '
        Me.cbxTaxCode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxTaxCode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxTaxCode.FormattingEnabled = True
        Me.cbxTaxCode.Location = New System.Drawing.Point(240, 99)
        Me.cbxTaxCode.Name = "cbxTaxCode"
        Me.cbxTaxCode.Size = New System.Drawing.Size(204, 21)
        Me.cbxTaxCode.TabIndex = 42
        Me.cbxTaxCode.Visible = False
        '
        'txtBudgetID
        '
        Me.txtBudgetID.BackColor = System.Drawing.SystemColors.Control
        Me.txtBudgetID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtBudgetID.Enabled = False
        Me.txtBudgetID.Location = New System.Drawing.Point(237, 342)
        Me.txtBudgetID.Name = "txtBudgetID"
        Me.txtBudgetID.Size = New System.Drawing.Size(17, 13)
        Me.txtBudgetID.TabIndex = 41
        Me.txtBudgetID.Visible = False
        '
        'txtUnitID
        '
        Me.txtUnitID.BackColor = System.Drawing.SystemColors.Control
        Me.txtUnitID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtUnitID.Enabled = False
        Me.txtUnitID.Location = New System.Drawing.Point(293, 318)
        Me.txtUnitID.Name = "txtUnitID"
        Me.txtUnitID.Size = New System.Drawing.Size(17, 13)
        Me.txtUnitID.TabIndex = 40
        Me.txtUnitID.Visible = False
        '
        'txtItemID
        '
        Me.txtItemID.BackColor = System.Drawing.SystemColors.Control
        Me.txtItemID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtItemID.Enabled = False
        Me.txtItemID.Location = New System.Drawing.Point(148, 447)
        Me.txtItemID.Name = "txtItemID"
        Me.txtItemID.Size = New System.Drawing.Size(35, 13)
        Me.txtItemID.TabIndex = 39
        '
        'cbxChargeAccount
        '
        Me.cbxChargeAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxChargeAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxChargeAccount.FormattingEnabled = True
        Me.cbxChargeAccount.Location = New System.Drawing.Point(19, 215)
        Me.cbxChargeAccount.Name = "cbxChargeAccount"
        Me.cbxChargeAccount.Size = New System.Drawing.Size(200, 21)
        Me.cbxChargeAccount.TabIndex = 26
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.BackColor = System.Drawing.Color.Transparent
        Me.Label31.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label31.Location = New System.Drawing.Point(19, 200)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(119, 15)
        Me.Label31.TabIndex = 25
        Me.Label31.Text = "Charge Account : "
        '
        'cbxItemlist
        '
        Me.cbxItemlist.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxItemlist.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxItemlist.Enabled = False
        Me.cbxItemlist.FormattingEnabled = True
        Me.cbxItemlist.Location = New System.Drawing.Point(9, 393)
        Me.cbxItemlist.Name = "cbxItemlist"
        Me.cbxItemlist.Size = New System.Drawing.Size(200, 21)
        Me.cbxItemlist.TabIndex = 24
        Me.cbxItemlist.Visible = False
        '
        'txtSubtotal
        '
        Me.txtSubtotal.Enabled = False
        Me.txtSubtotal.ForeColor = System.Drawing.Color.SpringGreen
        Me.txtSubtotal.Location = New System.Drawing.Point(19, 339)
        Me.txtSubtotal.Name = "txtSubtotal"
        Me.txtSubtotal.Size = New System.Drawing.Size(200, 20)
        Me.txtSubtotal.TabIndex = 10
        Me.txtSubtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.BackColor = System.Drawing.Color.Transparent
        Me.Label35.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label35.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label35.Location = New System.Drawing.Point(16, 243)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(71, 15)
        Me.Label35.TabIndex = 15
        Me.Label35.Text = "Quantity : "
        '
        'txtQty
        '
        Me.txtQty.Location = New System.Drawing.Point(19, 259)
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New System.Drawing.Size(200, 20)
        Me.txtQty.TabIndex = 4
        Me.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnAddSearchField
        '
        Me.btnAddSearchField.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddSearchField.Image = CType(resources.GetObject("btnAddSearchField.Image"), System.Drawing.Image)
        Me.btnAddSearchField.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAddSearchField.Location = New System.Drawing.Point(243, 302)
        Me.btnAddSearchField.Name = "btnAddSearchField"
        Me.btnAddSearchField.Size = New System.Drawing.Size(130, 57)
        Me.btnAddSearchField.TabIndex = 12
        Me.btnAddSearchField.Text = "&Add (&1)"
        Me.btnAddSearchField.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddSearchField.UseVisualStyleBackColor = True
        '
        'cbxUnitList
        '
        Me.cbxUnitList.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxUnitList.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxUnitList.FormattingEnabled = True
        Me.cbxUnitList.Location = New System.Drawing.Point(240, 254)
        Me.cbxUnitList.Name = "cbxUnitList"
        Me.cbxUnitList.Size = New System.Drawing.Size(204, 21)
        Me.cbxUnitList.TabIndex = 6
        Me.cbxUnitList.Visible = False
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.BackColor = System.Drawing.Color.Transparent
        Me.Label37.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label37.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label37.Location = New System.Drawing.Point(20, 161)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(88, 15)
        Me.Label37.TabIndex = 8
        Me.Label37.Text = "Particulars : "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label4.Location = New System.Drawing.Point(237, 120)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 15)
        Me.Label4.TabIndex = 45
        Me.Label4.Text = "Tax Rate : %"
        Me.Label4.Visible = False
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(567, 296)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(8, 8)
        Me.FlowLayoutPanel1.TabIndex = 1
        '
        'dialogItem
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(399, 456)
        Me.Controls.Add(Me.FlowLayoutPanel1)
        Me.Controls.Add(Me.Panel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "dialogItem"
        Me.Text = "dialogItem"
        Me.Panel1.ResumeLayout(False)
        Me.gbxItem.ResumeLayout(False)
        Me.pnlItems.ResumeLayout(False)
        Me.pnlItems.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents gbxItem As GroupBox
    Friend WithEvents pnlItems As Panel
    Friend WithEvents txtDiscounts As TextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents txtTotalDeduction As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents txtAccountID As TextBox
    Friend WithEvents Label36 As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents txtItemPrice As TextBox
    Friend WithEvents Label34 As Label
    Friend WithEvents txtPID As TextBox
    Friend WithEvents txtTaxCodeID As TextBox
    Friend WithEvents txtTaxRate As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cbxTaxCode As ComboBox
    Friend WithEvents txtBudgetID As TextBox
    Friend WithEvents txtUnitID As TextBox
    Friend WithEvents txtItemID As TextBox
    Friend WithEvents cbxChargeAccount As ComboBox
    Friend WithEvents Label31 As Label
    Friend WithEvents cbxItemlist As ComboBox
    Friend WithEvents txtSubtotal As TextBox
    Friend WithEvents Label35 As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents btnAddSearchField As Button
    Friend WithEvents cbxUnitList As ComboBox
    Friend WithEvents Label37 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtFPP As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents checkBoxVatable As CheckBox
    Friend WithEvents txtParticulars As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents cbxNormalBalance As ComboBox
    Friend WithEvents Label7 As Label
End Class
