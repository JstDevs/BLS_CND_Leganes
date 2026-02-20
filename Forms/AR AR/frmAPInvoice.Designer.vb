Imports Microsoft.Vbe.Interop

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAPInvoice
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer


    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso Components IsNot Nothing Then
                Components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAPInvoice))
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvSearchFields = New System.Windows.Forms.DataGridView()
        Me.gbxDetails = New System.Windows.Forms.GroupBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlAttachment = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.AxAcroPDF1 = New AxAcroPDFLib.AxAcroPDF()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.dgvAttachment = New System.Windows.Forms.DataGridView()
        Me.tlsAttachment = New System.Windows.Forms.ToolStrip()
        Me.ToolStripLabel3 = New System.Windows.Forms.ToolStripLabel()
        Me.btnDownloadFile = New System.Windows.Forms.ToolStripButton()
        Me.btnRemoveFile = New System.Windows.Forms.ToolStripButton()
        Me.btnAttachFile = New System.Windows.Forms.ToolStripButton()
        Me.lblFileName = New System.Windows.Forms.ToolStripLabel()
        Me.motherPanel = New System.Windows.Forms.Panel()
        Me.mainPanel = New System.Windows.Forms.Panel()
        Me.gbxItem = New System.Windows.Forms.GroupBox()
        Me.itemlistpanel = New System.Windows.Forms.Panel()
        Me.dgItemList = New System.Windows.Forms.DataGridView()
        Me.pnlItems = New System.Windows.Forms.Panel()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.txtPriceEx = New System.Windows.Forms.TextBox()
        Me.txtAccountID = New System.Windows.Forms.TextBox()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.txtDiscounts = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.txtTotalDeduction = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.cbxNormalBalance = New System.Windows.Forms.ComboBox()
        Me.txtTaxRate = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cbxTaxCode = New System.Windows.Forms.ComboBox()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.cbxChargeAccount = New System.Windows.Forms.ComboBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.cbxItemlist = New System.Windows.Forms.ComboBox()
        Me.txtBudgetBalance = New System.Windows.Forms.TextBox()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.txtItemPrice = New System.Windows.Forms.TextBox()
        Me.txtPID = New System.Windows.Forms.TextBox()
        Me.txtTaxCodeID = New System.Windows.Forms.TextBox()
        Me.txtBudgetID = New System.Windows.Forms.TextBox()
        Me.txtUnitID = New System.Windows.Forms.TextBox()
        Me.txtItemID = New System.Windows.Forms.TextBox()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.txtSubtotal = New System.Windows.Forms.TextBox()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.btnRemoveSearchField = New System.Windows.Forms.Button()
        Me.btnAddSearchField = New System.Windows.Forms.Button()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.cbxUnitList = New System.Windows.Forms.ComboBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.txtTotalVat = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtTotalDiscount = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtTotalDedutionHeader = New System.Windows.Forms.TextBox()
        Me.Label38 = New System.Windows.Forms.Label()
        Me.txtTotalAmountDue = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.dtpPaymentDue = New System.Windows.Forms.DateTimePicker()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtTaxEx = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtRemainingBalance = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtReference = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtShippingAddress = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtBillingAddress = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtAmountReceived = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cbxPaymentMethod = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cbxVendorCustomer = New System.Windows.Forms.ComboBox()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.dtpInvoiceDate = New System.Windows.Forms.DateTimePicker()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtGrandTotal = New System.Windows.Forms.TextBox()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.txtdisplaynumberstobepaid = New System.Windows.Forms.TextBox()
        Me.labelll = New System.Windows.Forms.Label()
        Me.cbxPaymentTerms = New System.Windows.Forms.ComboBox()
        Me.cbxRequestor = New System.Windows.Forms.ComboBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.txtDepartment = New System.Windows.Forms.TextBox()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.lblNumber = New System.Windows.Forms.Label()
        Me.txtPONumber = New System.Windows.Forms.TextBox()
        Me.txtInvoiceNumber = New System.Windows.Forms.TextBox()
        Me.txtDRNumber = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.ToolStripButton()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.pnlAdd = New System.Windows.Forms.Panel()
        Me.btnClose = New System.Windows.Forms.ToolStripButton()
        Me.btnSave = New System.Windows.Forms.ToolStripButton()
        Me.btnDelete = New System.Windows.Forms.ToolStripButton()
        Me.btnEdit = New System.Windows.Forms.ToolStripButton()
        Me.btnAdd = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripComboBox1 = New System.Windows.Forms.ToolStripComboBox()
        Me.tsDescription = New System.Windows.Forms.ToolStrip()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnReject = New System.Windows.Forms.ToolStripButton()
        Me.btnApprove = New System.Windows.Forms.ToolStripButton()
        Me.gbxList = New System.Windows.Forms.GroupBox()
        CType(Me.dgvSearchFields, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbxDetails.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlAttachment.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.AxAcroPDF1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tlsAttachment.SuspendLayout()
        Me.motherPanel.SuspendLayout()
        Me.mainPanel.SuspendLayout()
        Me.gbxItem.SuspendLayout()
        Me.itemlistpanel.SuspendLayout()
        CType(Me.dgItemList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlItems.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlAdd.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.gbxList.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvSearchFields
        '
        Me.dgvSearchFields.AllowUserToAddRows = False
        Me.dgvSearchFields.AllowUserToDeleteRows = False
        Me.dgvSearchFields.AllowUserToOrderColumns = True
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray
        Me.dgvSearchFields.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvSearchFields.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvSearchFields.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvSearchFields.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSearchFields.Cursor = System.Windows.Forms.Cursors.Default
        Me.dgvSearchFields.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvSearchFields.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvSearchFields.Location = New System.Drawing.Point(3, 61)
        Me.dgvSearchFields.Name = "dgvSearchFields"
        Me.dgvSearchFields.ReadOnly = True
        Me.dgvSearchFields.RowHeadersVisible = False
        Me.dgvSearchFields.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSearchFields.Size = New System.Drawing.Size(459, 623)
        Me.dgvSearchFields.TabIndex = 16
        '
        'gbxDetails
        '
        Me.gbxDetails.Controls.Add(Me.Panel1)
        Me.gbxDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbxDetails.Location = New System.Drawing.Point(465, 29)
        Me.gbxDetails.Name = "gbxDetails"
        Me.gbxDetails.Size = New System.Drawing.Size(895, 687)
        Me.gbxDetails.TabIndex = 10
        Me.gbxDetails.TabStop = False
        Me.gbxDetails.Text = "Details"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.pnlAttachment)
        Me.Panel1.Controls.Add(Me.motherPanel)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 16)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(889, 668)
        Me.Panel1.TabIndex = 0
        '
        'pnlAttachment
        '
        Me.pnlAttachment.Controls.Add(Me.Panel4)
        Me.pnlAttachment.Controls.Add(Me.Panel6)
        Me.pnlAttachment.Controls.Add(Me.dgvAttachment)
        Me.pnlAttachment.Controls.Add(Me.tlsAttachment)
        Me.pnlAttachment.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlAttachment.Location = New System.Drawing.Point(500, 0)
        Me.pnlAttachment.Name = "pnlAttachment"
        Me.pnlAttachment.Size = New System.Drawing.Size(389, 873)
        Me.pnlAttachment.TabIndex = 6
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.AxAcroPDF1)
        Me.Panel4.Controls.Add(Me.PictureBox1)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 142)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(389, 519)
        Me.Panel4.TabIndex = 9
        '
        'AxAcroPDF1
        '
        Me.AxAcroPDF1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AxAcroPDF1.Enabled = True
        Me.AxAcroPDF1.Location = New System.Drawing.Point(0, 0)
        Me.AxAcroPDF1.Name = "AxAcroPDF1"
        Me.AxAcroPDF1.OcxState = CType(resources.GetObject("AxAcroPDF1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxAcroPDF1.Size = New System.Drawing.Size(389, 519)
        Me.AxAcroPDF1.TabIndex = 45
        Me.AxAcroPDF1.Visible = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(389, 519)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 44
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False
        '
        'Panel6
        '
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 132)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(389, 10)
        Me.Panel6.TabIndex = 8
        '
        'dgvAttachment
        '
        Me.dgvAttachment.AllowUserToAddRows = False
        Me.dgvAttachment.AllowUserToDeleteRows = False
        Me.dgvAttachment.AllowUserToOrderColumns = True
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.LightGray
        Me.dgvAttachment.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvAttachment.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvAttachment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAttachment.Cursor = System.Windows.Forms.Cursors.Default
        Me.dgvAttachment.Dock = System.Windows.Forms.DockStyle.Top
        Me.dgvAttachment.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvAttachment.Location = New System.Drawing.Point(0, 27)
        Me.dgvAttachment.Name = "dgvAttachment"
        Me.dgvAttachment.ReadOnly = True
        Me.dgvAttachment.RowHeadersVisible = False
        Me.dgvAttachment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvAttachment.Size = New System.Drawing.Size(389, 105)
        Me.dgvAttachment.TabIndex = 7
        '
        'tlsAttachment
        '
        Me.tlsAttachment.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tlsAttachment.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tlsAttachment.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel3, Me.btnDownloadFile, Me.btnRemoveFile, Me.btnAttachFile, Me.lblFileName})
        Me.tlsAttachment.Location = New System.Drawing.Point(0, 0)
        Me.tlsAttachment.Name = "tlsAttachment"
        Me.tlsAttachment.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.tlsAttachment.Size = New System.Drawing.Size(389, 27)
        Me.tlsAttachment.TabIndex = 6
        Me.tlsAttachment.TabStop = True
        Me.tlsAttachment.Text = "ToolStrip6"
        '
        'ToolStripLabel3
        '
        Me.ToolStripLabel3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel3.Name = "ToolStripLabel3"
        Me.ToolStripLabel3.Size = New System.Drawing.Size(85, 24)
        Me.ToolStripLabel3.Text = "ATTACHMENT : "
        '
        'btnDownloadFile
        '
        Me.btnDownloadFile.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnDownloadFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDownloadFile.Image = CType(resources.GetObject("btnDownloadFile.Image"), System.Drawing.Image)
        Me.btnDownloadFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDownloadFile.Name = "btnDownloadFile"
        Me.btnDownloadFile.Size = New System.Drawing.Size(117, 24)
        Me.btnDownloadFile.Text = "DOWN&LOAD"
        '
        'btnRemoveFile
        '
        Me.btnRemoveFile.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnRemoveFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveFile.Image = CType(resources.GetObject("btnRemoveFile.Image"), System.Drawing.Image)
        Me.btnRemoveFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnRemoveFile.Name = "btnRemoveFile"
        Me.btnRemoveFile.Size = New System.Drawing.Size(89, 24)
        Me.btnRemoveFile.Text = "RE&MOVE"
        '
        'btnAttachFile
        '
        Me.btnAttachFile.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnAttachFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAttachFile.Image = CType(resources.GetObject("btnAttachFile.Image"), System.Drawing.Image)
        Me.btnAttachFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAttachFile.Name = "btnAttachFile"
        Me.btnAttachFile.Size = New System.Drawing.Size(87, 24)
        Me.btnAttachFile.Text = "A&TTACH"
        '
        'lblFileName
        '
        Me.lblFileName.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblFileName.Name = "lblFileName"
        Me.lblFileName.Size = New System.Drawing.Size(59, 13)
        Me.lblFileName.Text = "File Name"
        '
        'motherPanel
        '
        Me.motherPanel.Controls.Add(Me.mainPanel)
        Me.motherPanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.motherPanel.Location = New System.Drawing.Point(0, 0)
        Me.motherPanel.Name = "motherPanel"
        Me.motherPanel.Size = New System.Drawing.Size(500, 668)
        Me.motherPanel.TabIndex = 5
        '
        'mainPanel
        '
        Me.mainPanel.AutoScroll = True
        Me.mainPanel.Controls.Add(Me.gbxItem)
        Me.mainPanel.Controls.Add(Me.Panel3)
        Me.mainPanel.Dock = System.Windows.Forms.DockStyle.Right
        Me.mainPanel.Location = New System.Drawing.Point(3, 0)
        Me.mainPanel.Name = "mainPanel"
        Me.mainPanel.Size = New System.Drawing.Size(497, 668)
        Me.mainPanel.TabIndex = 4
        '
        'gbxItem
        '
        Me.gbxItem.Controls.Add(Me.itemlistpanel)
        Me.gbxItem.Controls.Add(Me.pnlItems)
        Me.gbxItem.Dock = System.Windows.Forms.DockStyle.Top
        Me.gbxItem.Location = New System.Drawing.Point(0, 599)
        Me.gbxItem.Name = "gbxItem"
        Me.gbxItem.Size = New System.Drawing.Size(480, 444)
        Me.gbxItem.TabIndex = 26
        Me.gbxItem.TabStop = False
        Me.gbxItem.Text = "Item Details"
        '
        'itemlistpanel
        '
        Me.itemlistpanel.Controls.Add(Me.dgItemList)
        Me.itemlistpanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.itemlistpanel.Location = New System.Drawing.Point(3, 331)
        Me.itemlistpanel.Name = "itemlistpanel"
        Me.itemlistpanel.Size = New System.Drawing.Size(474, 274)
        Me.itemlistpanel.TabIndex = 1
        '
        'dgItemList
        '
        Me.dgItemList.AllowUserToAddRows = False
        Me.dgItemList.AllowUserToDeleteRows = False
        Me.dgItemList.AllowUserToOrderColumns = True
        Me.dgItemList.AllowUserToResizeRows = False
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray
        Me.dgItemList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgItemList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgItemList.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgItemList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgItemList.Cursor = System.Windows.Forms.Cursors.Default
        Me.dgItemList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgItemList.GridColor = System.Drawing.Color.Gainsboro
        Me.dgItemList.Location = New System.Drawing.Point(0, 0)
        Me.dgItemList.Name = "dgItemList"
        Me.dgItemList.ReadOnly = True
        Me.dgItemList.RowHeadersVisible = False
        Me.dgItemList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgItemList.Size = New System.Drawing.Size(474, 274)
        Me.dgItemList.TabIndex = 8
        '
        'pnlItems
        '
        Me.pnlItems.Controls.Add(Me.Label24)
        Me.pnlItems.Controls.Add(Me.txtPriceEx)
        Me.pnlItems.Controls.Add(Me.txtAccountID)
        Me.pnlItems.Controls.Add(Me.Label39)
        Me.pnlItems.Controls.Add(Me.Label26)
        Me.pnlItems.Controls.Add(Me.txtDiscounts)
        Me.pnlItems.Controls.Add(Me.Label22)
        Me.pnlItems.Controls.Add(Me.txtTotalDeduction)
        Me.pnlItems.Controls.Add(Me.Label19)
        Me.pnlItems.Controls.Add(Me.ComboBox1)
        Me.pnlItems.Controls.Add(Me.Label18)
        Me.pnlItems.Controls.Add(Me.Label16)
        Me.pnlItems.Controls.Add(Me.cbxNormalBalance)
        Me.pnlItems.Controls.Add(Me.txtTaxRate)
        Me.pnlItems.Controls.Add(Me.Label2)
        Me.pnlItems.Controls.Add(Me.cbxTaxCode)
        Me.pnlItems.Controls.Add(Me.Label30)
        Me.pnlItems.Controls.Add(Me.cbxChargeAccount)
        Me.pnlItems.Controls.Add(Me.txtTotal)
        Me.pnlItems.Controls.Add(Me.Label31)
        Me.pnlItems.Controls.Add(Me.cbxItemlist)
        Me.pnlItems.Controls.Add(Me.txtBudgetBalance)
        Me.pnlItems.Controls.Add(Me.Label33)
        Me.pnlItems.Controls.Add(Me.Label37)
        Me.pnlItems.Controls.Add(Me.Label4)
        Me.pnlItems.Controls.Add(Me.Label34)
        Me.pnlItems.Controls.Add(Me.txtItemPrice)
        Me.pnlItems.Controls.Add(Me.txtPID)
        Me.pnlItems.Controls.Add(Me.txtTaxCodeID)
        Me.pnlItems.Controls.Add(Me.txtBudgetID)
        Me.pnlItems.Controls.Add(Me.txtUnitID)
        Me.pnlItems.Controls.Add(Me.txtItemID)
        Me.pnlItems.Controls.Add(Me.Label32)
        Me.pnlItems.Controls.Add(Me.txtSubtotal)
        Me.pnlItems.Controls.Add(Me.Label35)
        Me.pnlItems.Controls.Add(Me.txtQty)
        Me.pnlItems.Controls.Add(Me.btnRemoveSearchField)
        Me.pnlItems.Controls.Add(Me.btnAddSearchField)
        Me.pnlItems.Controls.Add(Me.Label36)
        Me.pnlItems.Controls.Add(Me.cbxUnitList)
        Me.pnlItems.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlItems.Location = New System.Drawing.Point(3, 16)
        Me.pnlItems.Name = "pnlItems"
        Me.pnlItems.Size = New System.Drawing.Size(474, 315)
        Me.pnlItems.TabIndex = 0
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(5, 281)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(130, 13)
        Me.Label24.TabIndex = 84
        Me.Label24.Text = "Item Price Vat Exclusive : "
        '
        'txtPriceEx
        '
        Me.txtPriceEx.Location = New System.Drawing.Point(141, 278)
        Me.txtPriceEx.Name = "txtPriceEx"
        Me.txtPriceEx.Size = New System.Drawing.Size(74, 20)
        Me.txtPriceEx.TabIndex = 83
        Me.txtPriceEx.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtAccountID
        '
        Me.txtAccountID.BackColor = System.Drawing.SystemColors.Control
        Me.txtAccountID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtAccountID.Enabled = False
        Me.txtAccountID.Location = New System.Drawing.Point(115, 10)
        Me.txtAccountID.Name = "txtAccountID"
        Me.txtAccountID.Size = New System.Drawing.Size(35, 13)
        Me.txtAccountID.TabIndex = 82
        Me.txtAccountID.Visible = False
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.Location = New System.Drawing.Point(419, 67)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(22, 18)
        Me.Label39.TabIndex = 81
        Me.Label39.Text = "%"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(419, 143)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(22, 18)
        Me.Label26.TabIndex = 80
        Me.Label26.Text = "%"
        '
        'txtDiscounts
        '
        Me.txtDiscounts.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscounts.ForeColor = System.Drawing.Color.Black
        Me.txtDiscounts.Location = New System.Drawing.Point(237, 142)
        Me.txtDiscounts.Name = "txtDiscounts"
        Me.txtDiscounts.Size = New System.Drawing.Size(176, 20)
        Me.txtDiscounts.TabIndex = 78
        Me.txtDiscounts.Text = "0"
        Me.txtDiscounts.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(234, 126)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(60, 13)
        Me.Label22.TabIndex = 79
        Me.Label22.Text = "Discounts :"
        '
        'txtTotalDeduction
        '
        Me.txtTotalDeduction.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalDeduction.ForeColor = System.Drawing.Color.Red
        Me.txtTotalDeduction.Location = New System.Drawing.Point(237, 104)
        Me.txtTotalDeduction.Name = "txtTotalDeduction"
        Me.txtTotalDeduction.Size = New System.Drawing.Size(204, 20)
        Me.txtTotalDeduction.TabIndex = 76
        Me.txtTotalDeduction.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(234, 88)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(104, 13)
        Me.Label19.TabIndex = 77
        Me.Label19.Text = "Withheld and EWT :"
        '
        'ComboBox1
        '
        Me.ComboBox1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ComboBox1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(16, 183)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(200, 21)
        Me.ComboBox1.TabIndex = 75
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(17, 164)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(92, 13)
        Me.Label18.TabIndex = 74
        Me.Label18.Text = "Choose Account :"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(234, 165)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(91, 13)
        Me.Label16.TabIndex = 73
        Me.Label16.Text = "Normal Balance : "
        '
        'cbxNormalBalance
        '
        Me.cbxNormalBalance.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxNormalBalance.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxNormalBalance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxNormalBalance.FormattingEnabled = True
        Me.cbxNormalBalance.Items.AddRange(New Object() {"Credit", "Debit"})
        Me.cbxNormalBalance.Location = New System.Drawing.Point(237, 184)
        Me.cbxNormalBalance.Name = "cbxNormalBalance"
        Me.cbxNormalBalance.Size = New System.Drawing.Size(204, 21)
        Me.cbxNormalBalance.TabIndex = 72
        '
        'txtTaxRate
        '
        Me.txtTaxRate.Enabled = False
        Me.txtTaxRate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTaxRate.ForeColor = System.Drawing.Color.Red
        Me.txtTaxRate.Location = New System.Drawing.Point(237, 66)
        Me.txtTaxRate.Name = "txtTaxRate"
        Me.txtTaxRate.Size = New System.Drawing.Size(176, 20)
        Me.txtTaxRate.TabIndex = 70
        Me.txtTaxRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(234, 10)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 13)
        Me.Label2.TabIndex = 69
        Me.Label2.Text = "Tax Code : "
        '
        'cbxTaxCode
        '
        Me.cbxTaxCode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxTaxCode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxTaxCode.FormattingEnabled = True
        Me.cbxTaxCode.Location = New System.Drawing.Point(237, 29)
        Me.cbxTaxCode.Name = "cbxTaxCode"
        Me.cbxTaxCode.Size = New System.Drawing.Size(204, 21)
        Me.cbxTaxCode.TabIndex = 68
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Location = New System.Drawing.Point(15, 49)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(40, 13)
        Me.Label30.TabIndex = 65
        Me.Label30.Text = "Total : "
        '
        'cbxChargeAccount
        '
        Me.cbxChargeAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxChargeAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxChargeAccount.FormattingEnabled = True
        Me.cbxChargeAccount.Location = New System.Drawing.Point(16, 140)
        Me.cbxChargeAccount.Name = "cbxChargeAccount"
        Me.cbxChargeAccount.Size = New System.Drawing.Size(200, 21)
        Me.cbxChargeAccount.TabIndex = 63
        '
        'txtTotal
        '
        Me.txtTotal.Enabled = False
        Me.txtTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.ForeColor = System.Drawing.Color.Red
        Me.txtTotal.Location = New System.Drawing.Point(16, 65)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(200, 20)
        Me.txtTotal.TabIndex = 64
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Location = New System.Drawing.Point(16, 125)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(93, 13)
        Me.Label31.TabIndex = 62
        Me.Label31.Text = "Charge Account : "
        '
        'cbxItemlist
        '
        Me.cbxItemlist.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxItemlist.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxItemlist.FormattingEnabled = True
        Me.cbxItemlist.Location = New System.Drawing.Point(16, 101)
        Me.cbxItemlist.Name = "cbxItemlist"
        Me.cbxItemlist.Size = New System.Drawing.Size(200, 21)
        Me.cbxItemlist.TabIndex = 61
        '
        'txtBudgetBalance
        '
        Me.txtBudgetBalance.Enabled = False
        Me.txtBudgetBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBudgetBalance.ForeColor = System.Drawing.Color.Red
        Me.txtBudgetBalance.Location = New System.Drawing.Point(16, 29)
        Me.txtBudgetBalance.Name = "txtBudgetBalance"
        Me.txtBudgetBalance.Size = New System.Drawing.Size(200, 20)
        Me.txtBudgetBalance.TabIndex = 66
        Me.txtBudgetBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Location = New System.Drawing.Point(17, 13)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(92, 13)
        Me.Label33.TabIndex = 67
        Me.Label33.Text = "Budget Balance : "
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Location = New System.Drawing.Point(17, 86)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(36, 13)
        Me.Label37.TabIndex = 60
        Me.Label37.Text = "Item : "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(234, 50)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(57, 13)
        Me.Label4.TabIndex = 71
        Me.Label4.Text = "Tax Rate :"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Location = New System.Drawing.Point(5, 255)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(63, 13)
        Me.Label34.TabIndex = 17
        Me.Label34.Text = "Item Price : "
        '
        'txtItemPrice
        '
        Me.txtItemPrice.Location = New System.Drawing.Point(105, 252)
        Me.txtItemPrice.Name = "txtItemPrice"
        Me.txtItemPrice.Size = New System.Drawing.Size(74, 20)
        Me.txtItemPrice.TabIndex = 8
        Me.txtItemPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPID
        '
        Me.txtPID.BackColor = System.Drawing.SystemColors.Control
        Me.txtPID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPID.Enabled = False
        Me.txtPID.Location = New System.Drawing.Point(209, 247)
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
        Me.txtTaxCodeID.Location = New System.Drawing.Point(358, 10)
        Me.txtTaxCodeID.Name = "txtTaxCodeID"
        Me.txtTaxCodeID.Size = New System.Drawing.Size(35, 13)
        Me.txtTaxCodeID.TabIndex = 46
        Me.txtTaxCodeID.Visible = False
        '
        'txtBudgetID
        '
        Me.txtBudgetID.BackColor = System.Drawing.SystemColors.Control
        Me.txtBudgetID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtBudgetID.Enabled = False
        Me.txtBudgetID.Location = New System.Drawing.Point(40, 213)
        Me.txtBudgetID.Name = "txtBudgetID"
        Me.txtBudgetID.Size = New System.Drawing.Size(35, 13)
        Me.txtBudgetID.TabIndex = 41
        Me.txtBudgetID.Visible = False
        '
        'txtUnitID
        '
        Me.txtUnitID.BackColor = System.Drawing.SystemColors.Control
        Me.txtUnitID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtUnitID.Enabled = False
        Me.txtUnitID.Location = New System.Drawing.Point(378, 10)
        Me.txtUnitID.Name = "txtUnitID"
        Me.txtUnitID.Size = New System.Drawing.Size(35, 13)
        Me.txtUnitID.TabIndex = 40
        Me.txtUnitID.Visible = False
        '
        'txtItemID
        '
        Me.txtItemID.BackColor = System.Drawing.SystemColors.Control
        Me.txtItemID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtItemID.Enabled = False
        Me.txtItemID.Location = New System.Drawing.Point(6, 247)
        Me.txtItemID.Name = "txtItemID"
        Me.txtItemID.Size = New System.Drawing.Size(35, 13)
        Me.txtItemID.TabIndex = 39
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Location = New System.Drawing.Point(185, 255)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(62, 13)
        Me.Label32.TabIndex = 19
        Me.Label32.Text = "Sub-Total : "
        '
        'txtSubtotal
        '
        Me.txtSubtotal.Enabled = False
        Me.txtSubtotal.Location = New System.Drawing.Point(253, 252)
        Me.txtSubtotal.Name = "txtSubtotal"
        Me.txtSubtotal.Size = New System.Drawing.Size(123, 20)
        Me.txtSubtotal.TabIndex = 10
        Me.txtSubtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Location = New System.Drawing.Point(5, 229)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(55, 13)
        Me.Label35.TabIndex = 15
        Me.Label35.Text = "Quantity : "
        '
        'txtQty
        '
        Me.txtQty.Location = New System.Drawing.Point(105, 226)
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New System.Drawing.Size(74, 20)
        Me.txtQty.TabIndex = 4
        Me.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnRemoveSearchField
        '
        Me.btnRemoveSearchField.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveSearchField.Image = CType(resources.GetObject("btnRemoveSearchField.Image"), System.Drawing.Image)
        Me.btnRemoveSearchField.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemoveSearchField.Location = New System.Drawing.Point(347, 285)
        Me.btnRemoveSearchField.Name = "btnRemoveSearchField"
        Me.btnRemoveSearchField.Size = New System.Drawing.Size(108, 25)
        Me.btnRemoveSearchField.TabIndex = 14
        Me.btnRemoveSearchField.Text = "&Remove (&2)"
        Me.btnRemoveSearchField.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRemoveSearchField.UseVisualStyleBackColor = True
        '
        'btnAddSearchField
        '
        Me.btnAddSearchField.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddSearchField.Image = CType(resources.GetObject("btnAddSearchField.Image"), System.Drawing.Image)
        Me.btnAddSearchField.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAddSearchField.Location = New System.Drawing.Point(254, 286)
        Me.btnAddSearchField.Name = "btnAddSearchField"
        Me.btnAddSearchField.Size = New System.Drawing.Size(87, 25)
        Me.btnAddSearchField.TabIndex = 12
        Me.btnAddSearchField.Text = "&Add (&1)"
        Me.btnAddSearchField.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddSearchField.UseVisualStyleBackColor = True
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Location = New System.Drawing.Point(185, 229)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(32, 13)
        Me.Label36.TabIndex = 12
        Me.Label36.Text = "Unit :"
        '
        'cbxUnitList
        '
        Me.cbxUnitList.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxUnitList.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxUnitList.FormattingEnabled = True
        Me.cbxUnitList.Location = New System.Drawing.Point(253, 226)
        Me.cbxUnitList.Name = "cbxUnitList"
        Me.cbxUnitList.Size = New System.Drawing.Size(123, 21)
        Me.cbxUnitList.TabIndex = 6
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.RadioButton2)
        Me.Panel3.Controls.Add(Me.RadioButton1)
        Me.Panel3.Controls.Add(Me.Label29)
        Me.Panel3.Controls.Add(Me.txtTotalVat)
        Me.Panel3.Controls.Add(Me.Label21)
        Me.Panel3.Controls.Add(Me.txtTotalDiscount)
        Me.Panel3.Controls.Add(Me.Label20)
        Me.Panel3.Controls.Add(Me.txtTotalDedutionHeader)
        Me.Panel3.Controls.Add(Me.Label38)
        Me.Panel3.Controls.Add(Me.txtTotalAmountDue)
        Me.Panel3.Controls.Add(Me.Panel2)
        Me.Panel3.Controls.Add(Me.Label13)
        Me.Panel3.Controls.Add(Me.dtpPaymentDue)
        Me.Panel3.Controls.Add(Me.Label15)
        Me.Panel3.Controls.Add(Me.txtTaxEx)
        Me.Panel3.Controls.Add(Me.Label10)
        Me.Panel3.Controls.Add(Me.txtRemainingBalance)
        Me.Panel3.Controls.Add(Me.Label9)
        Me.Panel3.Controls.Add(Me.txtReference)
        Me.Panel3.Controls.Add(Me.Label8)
        Me.Panel3.Controls.Add(Me.txtShippingAddress)
        Me.Panel3.Controls.Add(Me.Label7)
        Me.Panel3.Controls.Add(Me.txtBillingAddress)
        Me.Panel3.Controls.Add(Me.Label5)
        Me.Panel3.Controls.Add(Me.txtAmountReceived)
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Controls.Add(Me.cbxPaymentMethod)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.cbxVendorCustomer)
        Me.Panel3.Controls.Add(Me.lblDate)
        Me.Panel3.Controls.Add(Me.dtpInvoiceDate)
        Me.Panel3.Controls.Add(Me.Label11)
        Me.Panel3.Controls.Add(Me.Label12)
        Me.Panel3.Controls.Add(Me.txtGrandTotal)
        Me.Panel3.Controls.Add(Me.txtRemarks)
        Me.Panel3.Controls.Add(Me.Label25)
        Me.Panel3.Controls.Add(Me.txtdisplaynumberstobepaid)
        Me.Panel3.Controls.Add(Me.labelll)
        Me.Panel3.Controls.Add(Me.cbxPaymentTerms)
        Me.Panel3.Controls.Add(Me.cbxRequestor)
        Me.Panel3.Controls.Add(Me.Label17)
        Me.Panel3.Controls.Add(Me.Label23)
        Me.Panel3.Controls.Add(Me.txtDepartment)
        Me.Panel3.Controls.Add(Me.Label27)
        Me.Panel3.Controls.Add(Me.Label28)
        Me.Panel3.Controls.Add(Me.lblNumber)
        Me.Panel3.Controls.Add(Me.txtPONumber)
        Me.Panel3.Controls.Add(Me.txtInvoiceNumber)
        Me.Panel3.Controls.Add(Me.txtDRNumber)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(480, 599)
        Me.Panel3.TabIndex = 24
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Location = New System.Drawing.Point(75, 576)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(54, 17)
        Me.RadioButton2.TabIndex = 85
        Me.RadioButton2.TabStop = True
        Me.RadioButton2.Text = "Partial"
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Location = New System.Drawing.Point(27, 576)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(41, 17)
        Me.RadioButton1.TabIndex = 84
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "Full"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Location = New System.Drawing.Point(222, 339)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(59, 13)
        Me.Label29.TabIndex = 83
        Me.Label29.Text = "Total Vat : "
        '
        'txtTotalVat
        '
        Me.txtTotalVat.Enabled = False
        Me.txtTotalVat.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalVat.ForeColor = System.Drawing.Color.Red
        Me.txtTotalVat.Location = New System.Drawing.Point(220, 355)
        Me.txtTotalVat.Name = "txtTotalVat"
        Me.txtTotalVat.Size = New System.Drawing.Size(173, 20)
        Me.txtTotalVat.TabIndex = 82
        Me.txtTotalVat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(222, 416)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(90, 13)
        Me.Label21.TabIndex = 81
        Me.Label21.Text = "Total Discounts : "
        '
        'txtTotalDiscount
        '
        Me.txtTotalDiscount.Enabled = False
        Me.txtTotalDiscount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalDiscount.ForeColor = System.Drawing.Color.Red
        Me.txtTotalDiscount.Location = New System.Drawing.Point(221, 432)
        Me.txtTotalDiscount.Name = "txtTotalDiscount"
        Me.txtTotalDiscount.Size = New System.Drawing.Size(173, 20)
        Me.txtTotalDiscount.TabIndex = 80
        Me.txtTotalDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(222, 378)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(134, 13)
        Me.Label20.TabIndex = 79
        Me.Label20.Text = "Total Withheld and EWT : "
        '
        'txtTotalDedutionHeader
        '
        Me.txtTotalDedutionHeader.Enabled = False
        Me.txtTotalDedutionHeader.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalDedutionHeader.ForeColor = System.Drawing.Color.Red
        Me.txtTotalDedutionHeader.Location = New System.Drawing.Point(221, 394)
        Me.txtTotalDedutionHeader.Name = "txtTotalDedutionHeader"
        Me.txtTotalDedutionHeader.Size = New System.Drawing.Size(173, 20)
        Me.txtTotalDedutionHeader.TabIndex = 78
        Me.txtTotalDedutionHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Location = New System.Drawing.Point(222, 497)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(75, 13)
        Me.Label38.TabIndex = 77
        Me.Label38.Text = "Amount Due : "
        '
        'txtTotalAmountDue
        '
        Me.txtTotalAmountDue.Enabled = False
        Me.txtTotalAmountDue.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalAmountDue.ForeColor = System.Drawing.Color.Red
        Me.txtTotalAmountDue.Location = New System.Drawing.Point(220, 513)
        Me.txtTotalAmountDue.Name = "txtTotalAmountDue"
        Me.txtTotalAmountDue.Size = New System.Drawing.Size(173, 20)
        Me.txtTotalAmountDue.TabIndex = 76
        Me.txtTotalAmountDue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Label14)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(480, 45)
        Me.Panel2.TabIndex = 65
        '
        'Label14
        '
        Me.Label14.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(0, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(480, 45)
        Me.Label14.TabIndex = 28
        Me.Label14.Text = "Document Type"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(219, 93)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(80, 13)
        Me.Label13.TabIndex = 64
        Me.Label13.Text = "Payment Due : "
        '
        'dtpPaymentDue
        '
        Me.dtpPaymentDue.Location = New System.Drawing.Point(222, 109)
        Me.dtpPaymentDue.Name = "dtpPaymentDue"
        Me.dtpPaymentDue.Size = New System.Drawing.Size(173, 20)
        Me.dtpPaymentDue.TabIndex = 63
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(222, 299)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(95, 13)
        Me.Label15.TabIndex = 62
        Me.Label15.Text = "Price excl. of Tax: "
        '
        'txtTaxEx
        '
        Me.txtTaxEx.Enabled = False
        Me.txtTaxEx.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTaxEx.ForeColor = System.Drawing.Color.Red
        Me.txtTaxEx.Location = New System.Drawing.Point(221, 315)
        Me.txtTaxEx.Name = "txtTaxEx"
        Me.txtTaxEx.Size = New System.Drawing.Size(173, 20)
        Me.txtTaxEx.TabIndex = 61
        Me.txtTaxEx.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(222, 536)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(108, 13)
        Me.Label10.TabIndex = 58
        Me.Label10.Text = "Remaining Balance : "
        '
        'txtRemainingBalance
        '
        Me.txtRemainingBalance.Enabled = False
        Me.txtRemainingBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemainingBalance.ForeColor = System.Drawing.Color.Red
        Me.txtRemainingBalance.Location = New System.Drawing.Point(220, 552)
        Me.txtRemainingBalance.Name = "txtRemainingBalance"
        Me.txtRemainingBalance.Size = New System.Drawing.Size(173, 20)
        Me.txtRemainingBalance.TabIndex = 57
        Me.txtRemainingBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(220, 174)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(106, 13)
        Me.Label9.TabIndex = 55
        Me.Label9.Text = "Reference Number : "
        '
        'txtReference
        '
        Me.txtReference.Location = New System.Drawing.Point(223, 190)
        Me.txtReference.Name = "txtReference"
        Me.txtReference.Size = New System.Drawing.Size(173, 20)
        Me.txtReference.TabIndex = 56
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(20, 221)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(98, 13)
        Me.Label8.TabIndex = 53
        Me.Label8.Text = "Shipping Address : "
        '
        'txtShippingAddress
        '
        Me.txtShippingAddress.Location = New System.Drawing.Point(22, 237)
        Me.txtShippingAddress.Name = "txtShippingAddress"
        Me.txtShippingAddress.Size = New System.Drawing.Size(173, 20)
        Me.txtShippingAddress.TabIndex = 54
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(22, 178)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(84, 13)
        Me.Label7.TabIndex = 51
        Me.Label7.Text = "Billing Address : "
        '
        'txtBillingAddress
        '
        Me.txtBillingAddress.Location = New System.Drawing.Point(23, 194)
        Me.txtBillingAddress.Name = "txtBillingAddress"
        Me.txtBillingAddress.Size = New System.Drawing.Size(172, 20)
        Me.txtBillingAddress.TabIndex = 52
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(28, 536)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(101, 13)
        Me.Label5.TabIndex = 48
        Me.Label5.Text = "Amount Received : "
        '
        'txtAmountReceived
        '
        Me.txtAmountReceived.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmountReceived.ForeColor = System.Drawing.Color.Red
        Me.txtAmountReceived.Location = New System.Drawing.Point(26, 552)
        Me.txtAmountReceived.Name = "txtAmountReceived"
        Me.txtAmountReceived.Size = New System.Drawing.Size(173, 20)
        Me.txtAmountReceived.TabIndex = 47
        Me.txtAmountReceived.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(222, 259)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(96, 13)
        Me.Label6.TabIndex = 46
        Me.Label6.Text = "Payment Method : "
        '
        'cbxPaymentMethod
        '
        Me.cbxPaymentMethod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxPaymentMethod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxPaymentMethod.FormattingEnabled = True
        Me.cbxPaymentMethod.Location = New System.Drawing.Point(221, 275)
        Me.cbxPaymentMethod.Name = "cbxPaymentMethod"
        Me.cbxPaymentMethod.Size = New System.Drawing.Size(173, 21)
        Me.cbxPaymentMethod.TabIndex = 45
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(23, 134)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(50, 13)
        Me.Label3.TabIndex = 44
        Me.Label3.Text = "Vendor : "
        '
        'cbxVendorCustomer
        '
        Me.cbxVendorCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxVendorCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxVendorCustomer.FormattingEnabled = True
        Me.cbxVendorCustomer.Location = New System.Drawing.Point(25, 150)
        Me.cbxVendorCustomer.Name = "cbxVendorCustomer"
        Me.cbxVendorCustomer.Size = New System.Drawing.Size(170, 21)
        Me.cbxVendorCustomer.TabIndex = 43
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Location = New System.Drawing.Point(221, 54)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(82, 13)
        Me.lblDate.TabIndex = 42
        Me.lblDate.Text = "Request Date : "
        '
        'dtpInvoiceDate
        '
        Me.dtpInvoiceDate.Location = New System.Drawing.Point(224, 70)
        Me.dtpInvoiceDate.Name = "dtpInvoiceDate"
        Me.dtpInvoiceDate.Size = New System.Drawing.Size(173, 20)
        Me.dtpInvoiceDate.TabIndex = 41
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(222, 457)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(72, 13)
        Me.Label11.TabIndex = 40
        Me.Label11.Text = "Grand Total : "
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(20, 259)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(58, 13)
        Me.Label12.TabIndex = 36
        Me.Label12.Text = "Remarks : "
        '
        'txtGrandTotal
        '
        Me.txtGrandTotal.Enabled = False
        Me.txtGrandTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGrandTotal.ForeColor = System.Drawing.Color.Red
        Me.txtGrandTotal.Location = New System.Drawing.Point(220, 473)
        Me.txtGrandTotal.Name = "txtGrandTotal"
        Me.txtGrandTotal.Size = New System.Drawing.Size(173, 20)
        Me.txtGrandTotal.TabIndex = 39
        Me.txtGrandTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(22, 275)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRemarks.Size = New System.Drawing.Size(173, 177)
        Me.txtRemarks.TabIndex = 34
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(328, 214)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(34, 13)
        Me.Label25.TabIndex = 31
        Me.Label25.Text = "Days "
        '
        'txtdisplaynumberstobepaid
        '
        Me.txtdisplaynumberstobepaid.Location = New System.Drawing.Point(331, 230)
        Me.txtdisplaynumberstobepaid.Name = "txtdisplaynumberstobepaid"
        Me.txtdisplaynumberstobepaid.Size = New System.Drawing.Size(62, 20)
        Me.txtdisplaynumberstobepaid.TabIndex = 30
        '
        'labelll
        '
        Me.labelll.AutoSize = True
        Me.labelll.Location = New System.Drawing.Point(218, 214)
        Me.labelll.Name = "labelll"
        Me.labelll.Size = New System.Drawing.Size(89, 13)
        Me.labelll.TabIndex = 25
        Me.labelll.Text = "Payment Terms : "
        '
        'cbxPaymentTerms
        '
        Me.cbxPaymentTerms.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxPaymentTerms.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxPaymentTerms.FormattingEnabled = True
        Me.cbxPaymentTerms.Location = New System.Drawing.Point(220, 230)
        Me.cbxPaymentTerms.Name = "cbxPaymentTerms"
        Me.cbxPaymentTerms.Size = New System.Drawing.Size(105, 21)
        Me.cbxPaymentTerms.TabIndex = 24
        '
        'cbxRequestor
        '
        Me.cbxRequestor.FormattingEnabled = True
        Me.cbxRequestor.Location = New System.Drawing.Point(25, 472)
        Me.cbxRequestor.Name = "cbxRequestor"
        Me.cbxRequestor.Size = New System.Drawing.Size(173, 21)
        Me.cbxRequestor.TabIndex = 0
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(26, 496)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(71, 13)
        Me.Label17.TabIndex = 12
        Me.Label17.Text = "Department : "
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(220, 132)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(77, 13)
        Me.Label23.TabIndex = 0
        Me.Label23.Text = "P.O. Number : "
        '
        'txtDepartment
        '
        Me.txtDepartment.Enabled = False
        Me.txtDepartment.Location = New System.Drawing.Point(25, 509)
        Me.txtDepartment.Name = "txtDepartment"
        Me.txtDepartment.Size = New System.Drawing.Size(173, 20)
        Me.txtDepartment.TabIndex = 2
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Location = New System.Drawing.Point(22, 96)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(78, 13)
        Me.Label27.TabIndex = 2
        Me.Label27.Text = "D.R. Number : "
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Location = New System.Drawing.Point(22, 459)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(74, 13)
        Me.Label28.TabIndex = 13
        Me.Label28.Text = "Prepared By : "
        '
        'lblNumber
        '
        Me.lblNumber.AutoSize = True
        Me.lblNumber.Location = New System.Drawing.Point(20, 54)
        Me.lblNumber.Name = "lblNumber"
        Me.lblNumber.Size = New System.Drawing.Size(91, 13)
        Me.lblNumber.TabIndex = 4
        Me.lblNumber.Text = "Invoice Number : "
        '
        'txtPONumber
        '
        Me.txtPONumber.Location = New System.Drawing.Point(222, 148)
        Me.txtPONumber.Name = "txtPONumber"
        Me.txtPONumber.Size = New System.Drawing.Size(173, 20)
        Me.txtPONumber.TabIndex = 6
        '
        'txtInvoiceNumber
        '
        Me.txtInvoiceNumber.Enabled = False
        Me.txtInvoiceNumber.Location = New System.Drawing.Point(22, 70)
        Me.txtInvoiceNumber.Name = "txtInvoiceNumber"
        Me.txtInvoiceNumber.Size = New System.Drawing.Size(173, 20)
        Me.txtInvoiceNumber.TabIndex = 10
        '
        'txtDRNumber
        '
        Me.txtDRNumber.Location = New System.Drawing.Point(23, 112)
        Me.txtDRNumber.Name = "txtDRNumber"
        Me.txtDRNumber.Size = New System.Drawing.Size(172, 20)
        Me.txtDRNumber.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Search :"
        '
        'btnSearch
        '
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(389, 10)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(37, 23)
        Me.btnSearch.TabIndex = 2
        Me.btnSearch.Text = ". . ."
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel.Image = CType(resources.GetObject("btnCancel.Image"), System.Drawing.Image)
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(86, 26)
        Me.btnCancel.Text = "&CANCEL"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(60, 11)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(328, 20)
        Me.txtSearch.TabIndex = 0
        '
        'pnlAdd
        '
        Me.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAdd.Controls.Add(Me.Label1)
        Me.pnlAdd.Controls.Add(Me.btnSearch)
        Me.pnlAdd.Controls.Add(Me.txtSearch)
        Me.pnlAdd.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlAdd.Location = New System.Drawing.Point(3, 16)
        Me.pnlAdd.Name = "pnlAdd"
        Me.pnlAdd.Size = New System.Drawing.Size(459, 45)
        Me.pnlAdd.TabIndex = 15
        '
        'btnClose
        '
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 26)
        Me.btnClose.Text = "CL&OSE"
        '
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(66, 26)
        Me.btnSave.Text = "&SAVE"
        '
        'btnDelete
        '
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Image = CType(resources.GetObject("btnDelete.Image"), System.Drawing.Image)
        Me.btnDelete.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(79, 26)
        Me.btnDelete.Text = "&DELETE"
        '
        'btnEdit
        '
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(62, 26)
        Me.btnEdit.Text = "&EDIT"
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.Image = CType(resources.GetObject("btnAdd.Image"), System.Drawing.Image)
        Me.btnAdd.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(63, 26)
        Me.btnAdd.Text = "&ADD"
        '
        'ToolStripComboBox1
        '
        Me.ToolStripComboBox1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ToolStripComboBox1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ToolStripComboBox1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ToolStripComboBox1.Items.AddRange(New Object() {"Accounts Payable"})
        Me.ToolStripComboBox1.Name = "ToolStripComboBox1"
        Me.ToolStripComboBox1.Size = New System.Drawing.Size(211, 29)
        '
        'tsDescription
        '
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.ToolStripSeparator1, Me.btnEdit, Me.btnDelete, Me.ToolStripSeparator4, Me.btnSave, Me.ToolStripSeparator2, Me.btnCancel, Me.ToolStripSeparator3, Me.btnClose, Me.ToolStripComboBox1, Me.btnReject, Me.btnApprove})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(1360, 29)
        Me.tsDescription.TabIndex = 8
        Me.tsDescription.Text = "ToolStrip2"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 29)
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 29)
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 29)
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 29)
        '
        'btnReject
        '
        Me.btnReject.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnReject.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReject.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.vecteezy_cross_check_mark_icon_button_and_no_or_wrong_symbol_on_22377715
        Me.btnReject.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnReject.Name = "btnReject"
        Me.btnReject.Size = New System.Drawing.Size(74, 26)
        Me.btnReject.Text = "&Reject"
        '
        'btnApprove
        '
        Me.btnApprove.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnApprove.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnApprove.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.vecteezy_tick_icon_accept_approve_sign_design_10157299
        Me.btnApprove.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Size = New System.Drawing.Size(92, 26)
        Me.btnApprove.Text = "&Approve"
        '
        'gbxList
        '
        Me.gbxList.Controls.Add(Me.dgvSearchFields)
        Me.gbxList.Controls.Add(Me.pnlAdd)
        Me.gbxList.Dock = System.Windows.Forms.DockStyle.Left
        Me.gbxList.Location = New System.Drawing.Point(0, 29)
        Me.gbxList.Name = "gbxList"
        Me.gbxList.Size = New System.Drawing.Size(465, 687)
        Me.gbxList.TabIndex = 9
        Me.gbxList.TabStop = False
        Me.gbxList.Text = "List"
        '
        'frmAPInvoice
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1360, 716)
        Me.Controls.Add(Me.gbxDetails)
        Me.Controls.Add(Me.gbxList)
        Me.Controls.Add(Me.tsDescription)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmAPInvoice"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Accounts Payable Invoice"
        CType(Me.dgvSearchFields, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbxDetails.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.pnlAttachment.ResumeLayout(False)
        Me.pnlAttachment.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        CType(Me.AxAcroPDF1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tlsAttachment.ResumeLayout(False)
        Me.tlsAttachment.PerformLayout()
        Me.motherPanel.ResumeLayout(False)
        Me.mainPanel.ResumeLayout(False)
        Me.gbxItem.ResumeLayout(False)
        Me.itemlistpanel.ResumeLayout(False)
        CType(Me.dgItemList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlItems.ResumeLayout(False)
        Me.pnlItems.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.pnlAdd.ResumeLayout(False)
        Me.pnlAdd.PerformLayout()
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.gbxList.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvSearchFields As DataGridView
    Friend WithEvents gbxDetails As GroupBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pnlAttachment As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents dgvAttachment As DataGridView
    Friend WithEvents tlsAttachment As ToolStrip
    Friend WithEvents ToolStripLabel3 As ToolStripLabel
    Friend WithEvents btnDownloadFile As ToolStripButton
    Friend WithEvents btnRemoveFile As ToolStripButton
    Friend WithEvents btnAttachFile As ToolStripButton
    Friend WithEvents lblFileName As ToolStripLabel
    Friend WithEvents motherPanel As Panel
    Friend WithEvents mainPanel As Panel
    Friend WithEvents gbxItem As GroupBox
    Friend WithEvents dgItemList As DataGridView
    Friend WithEvents pnlItems As Panel
    Friend WithEvents txtPID As TextBox
    Friend WithEvents txtTaxCodeID As TextBox
    Friend WithEvents txtBudgetID As TextBox
    Friend WithEvents txtUnitID As TextBox
    Friend WithEvents txtItemID As TextBox
    Friend WithEvents Label32 As Label
    Friend WithEvents txtSubtotal As TextBox
    Friend WithEvents Label34 As Label
    Friend WithEvents txtItemPrice As TextBox
    Friend WithEvents Label35 As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents btnRemoveSearchField As Button
    Friend WithEvents btnAddSearchField As Button
    Friend WithEvents Label36 As Label
    Friend WithEvents cbxUnitList As ComboBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label15 As Label
    Friend WithEvents txtTaxEx As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtRemainingBalance As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtReference As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtShippingAddress As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtBillingAddress As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtAmountReceived As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents cbxPaymentMethod As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cbxVendorCustomer As ComboBox
    Friend WithEvents lblDate As Label
    Friend WithEvents dtpInvoiceDate As DateTimePicker
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtGrandTotal As TextBox
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents Label25 As Label
    Friend WithEvents txtdisplaynumberstobepaid As TextBox
    Friend WithEvents labelll As Label
    Friend WithEvents cbxPaymentTerms As ComboBox
    Friend WithEvents cbxRequestor As ComboBox
    Friend WithEvents Label17 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents txtDepartment As TextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents lblNumber As Label
    Friend WithEvents txtPONumber As TextBox
    Friend WithEvents txtInvoiceNumber As TextBox
    Friend WithEvents txtDRNumber As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnCancel As ToolStripButton
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents btnClose As ToolStripButton
    Friend WithEvents btnSave As ToolStripButton
    Friend WithEvents btnDelete As ToolStripButton
    Friend WithEvents btnEdit As ToolStripButton
    Friend WithEvents btnAdd As ToolStripButton
    Friend WithEvents ToolStripComboBox1 As ToolStripComboBox
    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents gbxList As GroupBox
    Friend WithEvents Label13 As Label
    Friend WithEvents dtpPaymentDue As DateTimePicker
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents AxAcroPDF1 As AxAcroPDFLib.AxAcroPDF
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents itemlistpanel As Panel
    Friend WithEvents Label14 As Label
    Friend WithEvents Label38 As Label
    Friend WithEvents txtTotalAmountDue As TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents txtTotalVat As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents txtTotalDiscount As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents txtTotalDedutionHeader As TextBox
    Friend WithEvents Label39 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents txtDiscounts As TextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents txtTotalDeduction As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label18 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents cbxNormalBalance As ComboBox
    Friend WithEvents txtTaxRate As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cbxTaxCode As ComboBox
    Friend WithEvents Label30 As Label
    Friend WithEvents cbxChargeAccount As ComboBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents Label31 As Label
    Friend WithEvents cbxItemlist As ComboBox
    Friend WithEvents txtBudgetBalance As TextBox
    Friend WithEvents Label33 As Label
    Friend WithEvents Label37 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents txtAccountID As TextBox
    Friend WithEvents Label24 As Label
    Friend WithEvents txtPriceEx As TextBox
    Friend WithEvents btnReject As ToolStripButton
    Friend WithEvents btnApprove As ToolStripButton
End Class