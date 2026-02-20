<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPurchaseRequestForPayment
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPurchaseRequestForPayment))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.tsDescription = New System.Windows.Forms.ToolStrip()
        Me.btnAdd = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnEdit = New System.Windows.Forms.ToolStripButton()
        Me.btnDelete = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnSave = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnCancel = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnClose = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton()
        Me.gbxList = New System.Windows.Forms.GroupBox()
        Me.dgvSearchFields = New System.Windows.Forms.DataGridView()
        Me.pnlAdd = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.gbxDetails = New System.Windows.Forms.GroupBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlAttachment = New System.Windows.Forms.Panel()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.txtTaxRate = New System.Windows.Forms.TextBox()
        Me.cbxTaxCode = New System.Windows.Forms.ComboBox()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.AxAcroPDF1 = New AxAcroPDFLib.AxAcroPDF()
        Me.dgvAttachment = New System.Windows.Forms.DataGridView()
        Me.tlsAttachment = New System.Windows.Forms.ToolStrip()
        Me.ToolStripLabel3 = New System.Windows.Forms.ToolStripLabel()
        Me.btnDownloadFile = New System.Windows.Forms.ToolStripButton()
        Me.btnRemoveFile = New System.Windows.Forms.ToolStripButton()
        Me.btnAttachFile = New System.Windows.Forms.ToolStripButton()
        Me.lblFileName = New System.Windows.Forms.ToolStripLabel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.gbxItem = New System.Windows.Forms.GroupBox()
        Me.dgItemList = New System.Windows.Forms.DataGridView()
        Me.pnlItems = New System.Windows.Forms.Panel()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.txtBudgetID = New System.Windows.Forms.TextBox()
        Me.txtUnitID = New System.Windows.Forms.TextBox()
        Me.txtItemID = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.cbxChargeAccount = New System.Windows.Forms.ComboBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.cbxItemlist = New System.Windows.Forms.ComboBox()
        Me.txtBudgetBalance = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtSubtotal = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtItemPrice = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.btnRemoveSearchField = New System.Windows.Forms.Button()
        Me.btnAddSearchField = New System.Windows.Forms.Button()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.cbxUnitList = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.txtTaxCodeID = New System.Windows.Forms.TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.cbxPaymentMethod = New System.Windows.Forms.ComboBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtGrandTotal = New System.Windows.Forms.TextBox()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.txtdisplaynumberstobepaid = New System.Windows.Forms.TextBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.cbxApprover = New System.Windows.Forms.ComboBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.labelll = New System.Windows.Forms.Label()
        Me.cbxPaymentTerms = New System.Windows.Forms.ComboBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.dtpRequestDate = New System.Windows.Forms.DateTimePicker()
        Me.cbxRequestor = New System.Windows.Forms.ComboBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtReferenceNumber = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtDepartment = New System.Windows.Forms.TextBox()
        Me.dtpBillingDueDate = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dtpBillingDate = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtPONumber = New System.Windows.Forms.TextBox()
        Me.txtBillingNumber = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtDRNumber = New System.Windows.Forms.TextBox()
        Me.cbxVendorCustomer = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.tsDescription.SuspendLayout()
        Me.gbxList.SuspendLayout()
        CType(Me.dgvSearchFields, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAdd.SuspendLayout()
        Me.gbxDetails.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlAttachment.SuspendLayout()
        Me.Panel6.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AxAcroPDF1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tlsAttachment.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.gbxItem.SuspendLayout()
        CType(Me.dgItemList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlItems.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'tsDescription
        '
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.ToolStripSeparator1, Me.btnEdit, Me.btnDelete, Me.ToolStripSeparator4, Me.btnSave, Me.ToolStripSeparator2, Me.btnCancel, Me.ToolStripSeparator3, Me.btnClose, Me.ToolStripButton1})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(1399, 27)
        Me.tsDescription.TabIndex = 1
        Me.tsDescription.Text = "ToolStrip2"
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.Image = CType(resources.GetObject("btnAdd.Image"), System.Drawing.Image)
        Me.btnAdd.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(63, 24)
        Me.btnAdd.Text = "&ADD"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
        '
        'btnEdit
        '
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(62, 24)
        Me.btnEdit.Text = "&EDIT"
        '
        'btnDelete
        '
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Image = CType(resources.GetObject("btnDelete.Image"), System.Drawing.Image)
        Me.btnDelete.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(79, 24)
        Me.btnDelete.Text = "&DELETE"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 27)
        '
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(66, 24)
        Me.btnSave.Text = "&SAVE"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
        '
        'btnCancel
        '
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel.Image = CType(resources.GetObject("btnCancel.Image"), System.Drawing.Image)
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(86, 24)
        Me.btnCancel.Text = "&CANCEL"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
        '
        'btnClose
        '
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 24)
        Me.btnClose.Text = "CL&OSE"
        '
        'ToolStripButton1
        '
        Me.ToolStripButton1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ToolStripButton1.Image = CType(resources.GetObject("ToolStripButton1.Image"), System.Drawing.Image)
        Me.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New System.Drawing.Size(88, 24)
        Me.ToolStripButton1.Text = "&INVOICE"
        '
        'gbxList
        '
        Me.gbxList.Controls.Add(Me.dgvSearchFields)
        Me.gbxList.Controls.Add(Me.pnlAdd)
        Me.gbxList.Dock = System.Windows.Forms.DockStyle.Left
        Me.gbxList.Location = New System.Drawing.Point(0, 27)
        Me.gbxList.Name = "gbxList"
        Me.gbxList.Size = New System.Drawing.Size(457, 640)
        Me.gbxList.TabIndex = 3
        Me.gbxList.TabStop = False
        Me.gbxList.Text = "List"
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
        Me.dgvSearchFields.Size = New System.Drawing.Size(451, 576)
        Me.dgvSearchFields.TabIndex = 16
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
        Me.pnlAdd.Size = New System.Drawing.Size(451, 45)
        Me.pnlAdd.TabIndex = 15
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
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(60, 11)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(328, 20)
        Me.txtSearch.TabIndex = 0
        '
        'gbxDetails
        '
        Me.gbxDetails.Controls.Add(Me.Panel1)
        Me.gbxDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbxDetails.Location = New System.Drawing.Point(457, 27)
        Me.gbxDetails.Name = "gbxDetails"
        Me.gbxDetails.Size = New System.Drawing.Size(942, 640)
        Me.gbxDetails.TabIndex = 4
        Me.gbxDetails.TabStop = False
        Me.gbxDetails.Text = "Details"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.pnlAttachment)
        Me.Panel1.Controls.Add(Me.Panel7)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 16)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(936, 621)
        Me.Panel1.TabIndex = 0
        '
        'pnlAttachment
        '
        Me.pnlAttachment.Controls.Add(Me.TextBox1)
        Me.pnlAttachment.Controls.Add(Me.txtTaxRate)
        Me.pnlAttachment.Controls.Add(Me.cbxTaxCode)
        Me.pnlAttachment.Controls.Add(Me.Panel6)
        Me.pnlAttachment.Controls.Add(Me.dgvAttachment)
        Me.pnlAttachment.Controls.Add(Me.tlsAttachment)
        Me.pnlAttachment.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlAttachment.Location = New System.Drawing.Point(430, 0)
        Me.pnlAttachment.Name = "pnlAttachment"
        Me.pnlAttachment.Size = New System.Drawing.Size(506, 624)
        Me.pnlAttachment.TabIndex = 6
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.SystemColors.Control
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox1.Enabled = False
        Me.TextBox1.Location = New System.Drawing.Point(232, 760)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(35, 13)
        Me.TextBox1.TabIndex = 48
        '
        'txtTaxRate
        '
        Me.txtTaxRate.BackColor = System.Drawing.SystemColors.Control
        Me.txtTaxRate.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTaxRate.Enabled = False
        Me.txtTaxRate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTaxRate.ForeColor = System.Drawing.Color.Red
        Me.txtTaxRate.Location = New System.Drawing.Point(63, 685)
        Me.txtTaxRate.Name = "txtTaxRate"
        Me.txtTaxRate.Size = New System.Drawing.Size(166, 13)
        Me.txtTaxRate.TabIndex = 46
        Me.txtTaxRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTaxRate.Visible = False
        '
        'cbxTaxCode
        '
        Me.cbxTaxCode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxTaxCode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxTaxCode.BackColor = System.Drawing.SystemColors.Control
        Me.cbxTaxCode.Enabled = False
        Me.cbxTaxCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbxTaxCode.FormattingEnabled = True
        Me.cbxTaxCode.Location = New System.Drawing.Point(63, 658)
        Me.cbxTaxCode.Name = "cbxTaxCode"
        Me.cbxTaxCode.Size = New System.Drawing.Size(166, 21)
        Me.cbxTaxCode.TabIndex = 45
        Me.cbxTaxCode.Visible = False
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.PictureBox1)
        Me.Panel6.Controls.Add(Me.AxAcroPDF1)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 132)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(506, 492)
        Me.Panel6.TabIndex = 8
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(615, 489)
        Me.PictureBox1.TabIndex = 51
        Me.PictureBox1.TabStop = False
        '
        'AxAcroPDF1
        '
        Me.AxAcroPDF1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AxAcroPDF1.Enabled = True
        Me.AxAcroPDF1.Location = New System.Drawing.Point(0, 0)
        Me.AxAcroPDF1.Name = "AxAcroPDF1"
        Me.AxAcroPDF1.OcxState = CType(resources.GetObject("AxAcroPDF1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxAcroPDF1.Size = New System.Drawing.Size(506, 492)
        Me.AxAcroPDF1.TabIndex = 50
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
        Me.dgvAttachment.Size = New System.Drawing.Size(506, 105)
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
        Me.tlsAttachment.Size = New System.Drawing.Size(506, 27)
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
        Me.lblFileName.Size = New System.Drawing.Size(59, 24)
        Me.lblFileName.Text = "File Name"
        '
        'Panel7
        '
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel7.Location = New System.Drawing.Point(420, 0)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(10, 621)
        Me.Panel7.TabIndex = 7
        '
        'Panel4
        '
        Me.Panel4.AutoScroll = True
        Me.Panel4.Controls.Add(Me.gbxItem)
        Me.Panel4.Controls.Add(Me.Panel9)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(420, 621)
        Me.Panel4.TabIndex = 5
        '
        'gbxItem
        '
        Me.gbxItem.Controls.Add(Me.dgItemList)
        Me.gbxItem.Controls.Add(Me.pnlItems)
        Me.gbxItem.Dock = System.Windows.Forms.DockStyle.Top
        Me.gbxItem.Location = New System.Drawing.Point(0, 565)
        Me.gbxItem.Name = "gbxItem"
        Me.gbxItem.Size = New System.Drawing.Size(403, 383)
        Me.gbxItem.TabIndex = 22
        Me.gbxItem.TabStop = False
        Me.gbxItem.Text = "Item Details"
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
        Me.dgItemList.Location = New System.Drawing.Point(3, 257)
        Me.dgItemList.Name = "dgItemList"
        Me.dgItemList.ReadOnly = True
        Me.dgItemList.RowHeadersVisible = False
        Me.dgItemList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgItemList.Size = New System.Drawing.Size(397, 123)
        Me.dgItemList.TabIndex = 7
        '
        'pnlItems
        '
        Me.pnlItems.Controls.Add(Me.ComboBox1)
        Me.pnlItems.Controls.Add(Me.Label27)
        Me.pnlItems.Controls.Add(Me.txtBudgetID)
        Me.pnlItems.Controls.Add(Me.txtUnitID)
        Me.pnlItems.Controls.Add(Me.txtItemID)
        Me.pnlItems.Controls.Add(Me.Label15)
        Me.pnlItems.Controls.Add(Me.cbxChargeAccount)
        Me.pnlItems.Controls.Add(Me.txtTotal)
        Me.pnlItems.Controls.Add(Me.Label11)
        Me.pnlItems.Controls.Add(Me.cbxItemlist)
        Me.pnlItems.Controls.Add(Me.txtBudgetBalance)
        Me.pnlItems.Controls.Add(Me.Label18)
        Me.pnlItems.Controls.Add(Me.Label21)
        Me.pnlItems.Controls.Add(Me.txtSubtotal)
        Me.pnlItems.Controls.Add(Me.Label17)
        Me.pnlItems.Controls.Add(Me.txtItemPrice)
        Me.pnlItems.Controls.Add(Me.Label14)
        Me.pnlItems.Controls.Add(Me.txtQty)
        Me.pnlItems.Controls.Add(Me.btnRemoveSearchField)
        Me.pnlItems.Controls.Add(Me.btnAddSearchField)
        Me.pnlItems.Controls.Add(Me.Label12)
        Me.pnlItems.Controls.Add(Me.cbxUnitList)
        Me.pnlItems.Controls.Add(Me.Label6)
        Me.pnlItems.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlItems.Location = New System.Drawing.Point(3, 16)
        Me.pnlItems.Name = "pnlItems"
        Me.pnlItems.Size = New System.Drawing.Size(397, 241)
        Me.pnlItems.TabIndex = 0
        '
        'ComboBox1
        '
        Me.ComboBox1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ComboBox1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(103, 111)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(273, 21)
        Me.ComboBox1.TabIndex = 43
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Location = New System.Drawing.Point(5, 114)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(96, 13)
        Me.Label27.TabIndex = 42
        Me.Label27.Text = "Second Account : "
        '
        'txtBudgetID
        '
        Me.txtBudgetID.BackColor = System.Drawing.SystemColors.Control
        Me.txtBudgetID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtBudgetID.Enabled = False
        Me.txtBudgetID.Location = New System.Drawing.Point(47, 163)
        Me.txtBudgetID.Name = "txtBudgetID"
        Me.txtBudgetID.Size = New System.Drawing.Size(35, 13)
        Me.txtBudgetID.TabIndex = 41
        '
        'txtUnitID
        '
        Me.txtUnitID.BackColor = System.Drawing.SystemColors.Control
        Me.txtUnitID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtUnitID.Enabled = False
        Me.txtUnitID.Location = New System.Drawing.Point(53, 168)
        Me.txtUnitID.Name = "txtUnitID"
        Me.txtUnitID.Size = New System.Drawing.Size(35, 13)
        Me.txtUnitID.TabIndex = 40
        '
        'txtItemID
        '
        Me.txtItemID.BackColor = System.Drawing.SystemColors.Control
        Me.txtItemID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtItemID.Enabled = False
        Me.txtItemID.Location = New System.Drawing.Point(9, 168)
        Me.txtItemID.Name = "txtItemID"
        Me.txtItemID.Size = New System.Drawing.Size(35, 13)
        Me.txtItemID.TabIndex = 39
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(4, 34)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(40, 13)
        Me.Label15.TabIndex = 35
        Me.Label15.Text = "Total : "
        '
        'cbxChargeAccount
        '
        Me.cbxChargeAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxChargeAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxChargeAccount.FormattingEnabled = True
        Me.cbxChargeAccount.Location = New System.Drawing.Point(103, 84)
        Me.cbxChargeAccount.Name = "cbxChargeAccount"
        Me.cbxChargeAccount.Size = New System.Drawing.Size(273, 21)
        Me.cbxChargeAccount.TabIndex = 26
        '
        'txtTotal
        '
        Me.txtTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.ForeColor = System.Drawing.Color.Red
        Me.txtTotal.Location = New System.Drawing.Point(103, 31)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(273, 20)
        Me.txtTotal.TabIndex = 33
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(5, 87)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(93, 13)
        Me.Label11.TabIndex = 25
        Me.Label11.Text = "Charge Account : "
        '
        'cbxItemlist
        '
        Me.cbxItemlist.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxItemlist.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxItemlist.FormattingEnabled = True
        Me.cbxItemlist.Location = New System.Drawing.Point(103, 57)
        Me.cbxItemlist.Name = "cbxItemlist"
        Me.cbxItemlist.Size = New System.Drawing.Size(273, 21)
        Me.cbxItemlist.TabIndex = 24
        '
        'txtBudgetBalance
        '
        Me.txtBudgetBalance.Enabled = False
        Me.txtBudgetBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBudgetBalance.ForeColor = System.Drawing.Color.Red
        Me.txtBudgetBalance.Location = New System.Drawing.Point(103, 5)
        Me.txtBudgetBalance.Name = "txtBudgetBalance"
        Me.txtBudgetBalance.Size = New System.Drawing.Size(273, 20)
        Me.txtBudgetBalance.TabIndex = 37
        Me.txtBudgetBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(185, 178)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(62, 13)
        Me.Label18.TabIndex = 19
        Me.Label18.Text = "Sub-Total : "
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(4, 8)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(92, 13)
        Me.Label21.TabIndex = 38
        Me.Label21.Text = "Budget Balance : "
        '
        'txtSubtotal
        '
        Me.txtSubtotal.Enabled = False
        Me.txtSubtotal.Location = New System.Drawing.Point(253, 175)
        Me.txtSubtotal.Name = "txtSubtotal"
        Me.txtSubtotal.Size = New System.Drawing.Size(123, 20)
        Me.txtSubtotal.TabIndex = 10
        Me.txtSubtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(5, 178)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(63, 13)
        Me.Label17.TabIndex = 17
        Me.Label17.Text = "Item Price : "
        '
        'txtItemPrice
        '
        Me.txtItemPrice.Location = New System.Drawing.Point(105, 175)
        Me.txtItemPrice.Name = "txtItemPrice"
        Me.txtItemPrice.Size = New System.Drawing.Size(74, 20)
        Me.txtItemPrice.TabIndex = 8
        Me.txtItemPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(5, 152)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(55, 13)
        Me.Label14.TabIndex = 15
        Me.Label14.Text = "Quantity : "
        '
        'txtQty
        '
        Me.txtQty.Location = New System.Drawing.Point(105, 149)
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
        Me.btnRemoveSearchField.Location = New System.Drawing.Point(278, 213)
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
        Me.btnAddSearchField.Location = New System.Drawing.Point(185, 213)
        Me.btnAddSearchField.Name = "btnAddSearchField"
        Me.btnAddSearchField.Size = New System.Drawing.Size(87, 25)
        Me.btnAddSearchField.TabIndex = 12
        Me.btnAddSearchField.Text = "&Add (&1)"
        Me.btnAddSearchField.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddSearchField.UseVisualStyleBackColor = True
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(185, 152)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(32, 13)
        Me.Label12.TabIndex = 12
        Me.Label12.Text = "Unit :"
        '
        'cbxUnitList
        '
        Me.cbxUnitList.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxUnitList.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxUnitList.FormattingEnabled = True
        Me.cbxUnitList.Location = New System.Drawing.Point(253, 149)
        Me.cbxUnitList.Name = "cbxUnitList"
        Me.cbxUnitList.Size = New System.Drawing.Size(123, 21)
        Me.cbxUnitList.TabIndex = 6
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(5, 60)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(36, 13)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Item : "
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.Panel2)
        Me.Panel9.Controls.Add(Me.txtTaxCodeID)
        Me.Panel9.Controls.Add(Me.Label23)
        Me.Panel9.Controls.Add(Me.Label20)
        Me.Panel9.Controls.Add(Me.cbxPaymentMethod)
        Me.Panel9.Controls.Add(Me.Label13)
        Me.Panel9.Controls.Add(Me.txtGrandTotal)
        Me.Panel9.Controls.Add(Me.txtRemarks)
        Me.Panel9.Controls.Add(Me.Label25)
        Me.Panel9.Controls.Add(Me.txtdisplaynumberstobepaid)
        Me.Panel9.Controls.Add(Me.Label24)
        Me.Panel9.Controls.Add(Me.cbxApprover)
        Me.Panel9.Controls.Add(Me.Label22)
        Me.Panel9.Controls.Add(Me.labelll)
        Me.Panel9.Controls.Add(Me.cbxPaymentTerms)
        Me.Panel9.Controls.Add(Me.Label19)
        Me.Panel9.Controls.Add(Me.dtpRequestDate)
        Me.Panel9.Controls.Add(Me.cbxRequestor)
        Me.Panel9.Controls.Add(Me.Label16)
        Me.Panel9.Controls.Add(Me.txtReferenceNumber)
        Me.Panel9.Controls.Add(Me.Label8)
        Me.Panel9.Controls.Add(Me.Label2)
        Me.Panel9.Controls.Add(Me.Label10)
        Me.Panel9.Controls.Add(Me.txtDepartment)
        Me.Panel9.Controls.Add(Me.dtpBillingDueDate)
        Me.Panel9.Controls.Add(Me.Label3)
        Me.Panel9.Controls.Add(Me.dtpBillingDate)
        Me.Panel9.Controls.Add(Me.Label7)
        Me.Panel9.Controls.Add(Me.Label4)
        Me.Panel9.Controls.Add(Me.txtPONumber)
        Me.Panel9.Controls.Add(Me.txtBillingNumber)
        Me.Panel9.Controls.Add(Me.Label5)
        Me.Panel9.Controls.Add(Me.txtDRNumber)
        Me.Panel9.Controls.Add(Me.cbxVendorCustomer)
        Me.Panel9.Controls.Add(Me.Label9)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel9.Location = New System.Drawing.Point(0, 0)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(403, 565)
        Me.Panel9.TabIndex = 23
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Label26)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(403, 52)
        Me.Panel2.TabIndex = 67
        '
        'Label26
        '
        Me.Label26.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label26.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(0, 0)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(403, 52)
        Me.Label26.TabIndex = 27
        Me.Label26.Text = "Request for Payment"
        Me.Label26.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtTaxCodeID
        '
        Me.txtTaxCodeID.BackColor = System.Drawing.SystemColors.Control
        Me.txtTaxCodeID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTaxCodeID.Enabled = False
        Me.txtTaxCodeID.Location = New System.Drawing.Point(256, 546)
        Me.txtTaxCodeID.Name = "txtTaxCodeID"
        Me.txtTaxCodeID.Size = New System.Drawing.Size(35, 13)
        Me.txtTaxCodeID.TabIndex = 47
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(9, 364)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(96, 13)
        Me.Label23.TabIndex = 66
        Me.Label23.Text = "Payment Method : "
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(7, 420)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(72, 13)
        Me.Label20.TabIndex = 40
        Me.Label20.Text = "Grand Total : "
        '
        'cbxPaymentMethod
        '
        Me.cbxPaymentMethod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxPaymentMethod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxPaymentMethod.FormattingEnabled = True
        Me.cbxPaymentMethod.Location = New System.Drawing.Point(108, 361)
        Me.cbxPaymentMethod.Name = "cbxPaymentMethod"
        Me.cbxPaymentMethod.Size = New System.Drawing.Size(271, 21)
        Me.cbxPaymentMethod.TabIndex = 65
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(7, 452)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(58, 13)
        Me.Label13.TabIndex = 36
        Me.Label13.Text = "Remarks : "
        '
        'txtGrandTotal
        '
        Me.txtGrandTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGrandTotal.ForeColor = System.Drawing.Color.Red
        Me.txtGrandTotal.Location = New System.Drawing.Point(106, 417)
        Me.txtGrandTotal.Name = "txtGrandTotal"
        Me.txtGrandTotal.Size = New System.Drawing.Size(273, 20)
        Me.txtGrandTotal.TabIndex = 39
        Me.txtGrandTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(106, 449)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRemarks.Size = New System.Drawing.Size(273, 88)
        Me.txtRemarks.TabIndex = 34
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(324, 338)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(34, 13)
        Me.Label25.TabIndex = 31
        Me.Label25.Text = "Days "
        '
        'txtdisplaynumberstobepaid
        '
        Me.txtdisplaynumberstobepaid.Location = New System.Drawing.Point(226, 334)
        Me.txtdisplaynumberstobepaid.Name = "txtdisplaynumberstobepaid"
        Me.txtdisplaynumberstobepaid.Size = New System.Drawing.Size(97, 20)
        Me.txtdisplaynumberstobepaid.TabIndex = 30
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(8, 391)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(92, 13)
        Me.Label24.TabIndex = 29
        Me.Label24.Text = "Document Type : "
        '
        'cbxApprover
        '
        Me.cbxApprover.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxApprover.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxApprover.FormattingEnabled = True
        Me.cbxApprover.Location = New System.Drawing.Point(106, 388)
        Me.cbxApprover.Name = "cbxApprover"
        Me.cbxApprover.Size = New System.Drawing.Size(273, 21)
        Me.cbxApprover.TabIndex = 28
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(164, 55)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(40, 13)
        Me.Label22.TabIndex = 26
        Me.Label22.Text = "Status "
        '
        'labelll
        '
        Me.labelll.AutoSize = True
        Me.labelll.Location = New System.Drawing.Point(8, 337)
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
        Me.cbxPaymentTerms.Location = New System.Drawing.Point(106, 334)
        Me.cbxPaymentTerms.Name = "cbxPaymentTerms"
        Me.cbxPaymentTerms.Size = New System.Drawing.Size(114, 21)
        Me.cbxPaymentTerms.TabIndex = 24
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(8, 102)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(82, 13)
        Me.Label19.TabIndex = 21
        Me.Label19.Text = "Request Date : "
        '
        'dtpRequestDate
        '
        Me.dtpRequestDate.Location = New System.Drawing.Point(106, 98)
        Me.dtpRequestDate.Name = "dtpRequestDate"
        Me.dtpRequestDate.Size = New System.Drawing.Size(273, 20)
        Me.dtpRequestDate.TabIndex = 1
        '
        'cbxRequestor
        '
        Me.cbxRequestor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxRequestor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxRequestor.FormattingEnabled = True
        Me.cbxRequestor.Location = New System.Drawing.Point(106, 71)
        Me.cbxRequestor.Name = "cbxRequestor"
        Me.cbxRequestor.Size = New System.Drawing.Size(273, 21)
        Me.cbxRequestor.TabIndex = 0
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(8, 181)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(86, 13)
        Me.Label16.TabIndex = 19
        Me.Label16.Text = "Reference No. : "
        '
        'txtReferenceNumber
        '
        Me.txtReferenceNumber.Location = New System.Drawing.Point(106, 178)
        Me.txtReferenceNumber.Name = "txtReferenceNumber"
        Me.txtReferenceNumber.Size = New System.Drawing.Size(273, 20)
        Me.txtReferenceNumber.TabIndex = 5
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(8, 127)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(71, 13)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "Department : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 207)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 13)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "P.O. Number : "
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(8, 286)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(69, 13)
        Me.Label10.TabIndex = 16
        Me.Label10.Text = "Billing Date : "
        '
        'txtDepartment
        '
        Me.txtDepartment.Enabled = False
        Me.txtDepartment.Location = New System.Drawing.Point(106, 124)
        Me.txtDepartment.Name = "txtDepartment"
        Me.txtDepartment.Size = New System.Drawing.Size(273, 20)
        Me.txtDepartment.TabIndex = 2
        '
        'dtpBillingDueDate
        '
        Me.dtpBillingDueDate.Location = New System.Drawing.Point(106, 308)
        Me.dtpBillingDueDate.Name = "dtpBillingDueDate"
        Me.dtpBillingDueDate.Size = New System.Drawing.Size(273, 20)
        Me.dtpBillingDueDate.TabIndex = 14
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(8, 233)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "D.R. Number : "
        '
        'dtpBillingDate
        '
        Me.dtpBillingDate.Location = New System.Drawing.Point(106, 282)
        Me.dtpBillingDate.Name = "dtpBillingDate"
        Me.dtpBillingDate.Size = New System.Drawing.Size(273, 20)
        Me.dtpBillingDate.TabIndex = 12
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(8, 75)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(65, 13)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "Requestor : "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(8, 259)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(83, 13)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Billing Number : "
        '
        'txtPONumber
        '
        Me.txtPONumber.Location = New System.Drawing.Point(106, 204)
        Me.txtPONumber.Name = "txtPONumber"
        Me.txtPONumber.Size = New System.Drawing.Size(273, 20)
        Me.txtPONumber.TabIndex = 6
        '
        'txtBillingNumber
        '
        Me.txtBillingNumber.Location = New System.Drawing.Point(106, 256)
        Me.txtBillingNumber.Name = "txtBillingNumber"
        Me.txtBillingNumber.Size = New System.Drawing.Size(273, 20)
        Me.txtBillingNumber.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(8, 154)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(50, 13)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Vendor : "
        '
        'txtDRNumber
        '
        Me.txtDRNumber.Location = New System.Drawing.Point(106, 230)
        Me.txtDRNumber.Name = "txtDRNumber"
        Me.txtDRNumber.Size = New System.Drawing.Size(273, 20)
        Me.txtDRNumber.TabIndex = 8
        '
        'cbxVendorCustomer
        '
        Me.cbxVendorCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxVendorCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxVendorCustomer.FormattingEnabled = True
        Me.cbxVendorCustomer.Location = New System.Drawing.Point(106, 151)
        Me.cbxVendorCustomer.Name = "cbxVendorCustomer"
        Me.cbxVendorCustomer.Size = New System.Drawing.Size(273, 21)
        Me.cbxVendorCustomer.TabIndex = 4
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(8, 312)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(106, 13)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "Payment Due Date : "
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(1176, -6)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(211, 37)
        Me.lblStatus.TabIndex = 27
        Me.lblStatus.Text = "Create Request"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmPurchaseRequestForPayment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1399, 667)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.gbxDetails)
        Me.Controls.Add(Me.gbxList)
        Me.Controls.Add(Me.tsDescription)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPurchaseRequestForPayment"
        Me.Text = "Request for Payment"
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.gbxList.ResumeLayout(False)
        CType(Me.dgvSearchFields, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAdd.ResumeLayout(False)
        Me.pnlAdd.PerformLayout()
        Me.gbxDetails.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.pnlAttachment.ResumeLayout(False)
        Me.pnlAttachment.PerformLayout()
        Me.Panel6.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AxAcroPDF1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tlsAttachment.ResumeLayout(False)
        Me.tlsAttachment.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.gbxItem.ResumeLayout(False)
        CType(Me.dgItemList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlItems.ResumeLayout(False)
        Me.pnlItems.PerformLayout()
        Me.Panel9.ResumeLayout(False)
        Me.Panel9.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents btnAdd As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnEdit As ToolStripButton
    Friend WithEvents btnDelete As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents btnSave As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents btnCancel As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents btnClose As ToolStripButton
    Friend WithEvents gbxList As GroupBox
    Friend WithEvents dgvSearchFields As DataGridView
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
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
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents gbxItem As GroupBox
    Friend WithEvents dgItemList As DataGridView
    Friend WithEvents pnlItems As Panel
    Friend WithEvents cbxChargeAccount As ComboBox
    Friend WithEvents Label11 As Label
    Friend WithEvents cbxItemlist As ComboBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txtSubtotal As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtItemPrice As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents btnRemoveSearchField As Button
    Friend WithEvents btnAddSearchField As Button
    Friend WithEvents Label12 As Label
    Friend WithEvents cbxUnitList As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel9 As Panel
    Friend WithEvents lblStatus As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents labelll As Label
    Friend WithEvents cbxPaymentTerms As ComboBox
    Friend WithEvents Label19 As Label
    Friend WithEvents dtpRequestDate As DateTimePicker
    Friend WithEvents cbxRequestor As ComboBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtReferenceNumber As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txtDepartment As TextBox
    Friend WithEvents dtpBillingDueDate As DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpBillingDate As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPONumber As TextBox
    Friend WithEvents txtBillingNumber As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtDRNumber As TextBox
    Friend WithEvents cbxVendorCustomer As ComboBox
    Friend WithEvents Label25 As Label
    Friend WithEvents txtdisplaynumberstobepaid As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents txtBudgetBalance As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents txtGrandTotal As TextBox
    Friend WithEvents txtUnitID As TextBox
    Friend WithEvents txtItemID As TextBox
    Friend WithEvents txtBudgetID As TextBox
    Friend WithEvents Label24 As Label
    Friend WithEvents cbxApprover As ComboBox
    Friend WithEvents ToolStripButton1 As ToolStripButton
    Friend WithEvents txtTaxRate As TextBox
    Friend WithEvents cbxTaxCode As ComboBox
    Friend WithEvents txtTaxCodeID As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents cbxPaymentMethod As ComboBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label26 As Label
    Friend WithEvents AxAcroPDF1 As AxAcroPDFLib.AxAcroPDF
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label27 As Label
End Class
