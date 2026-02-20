<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmGeneralOR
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmGeneralOR))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.contextMenuDGV = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.menuAdd = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuDelete = New System.Windows.Forms.ToolStripMenuItem()
        Me.gbxDetails = New System.Windows.Forms.GroupBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlAttachment = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.tlsAttachment = New System.Windows.Forms.ToolStrip()
        Me.ToolStripLabel3 = New System.Windows.Forms.ToolStripLabel()
        Me.btnDownloadFile = New System.Windows.Forms.ToolStripButton()
        Me.btnRemoveFile = New System.Windows.Forms.ToolStripButton()
        Me.btnAttachFile = New System.Windows.Forms.ToolStripButton()
        Me.lblFileName = New System.Windows.Forms.ToolStripLabel()
        Me.dgvAttachment = New System.Windows.Forms.DataGridView()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.AxAcroPDF2 = New AxAcroPDFLib.AxAcroPDF()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.txtBudgetID = New System.Windows.Forms.TextBox()
        Me.txtUnitID = New System.Windows.Forms.TextBox()
        Me.motherPanel = New System.Windows.Forms.Panel()
        Me.mainPanel = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblStat = New System.Windows.Forms.Label()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.Panel23 = New System.Windows.Forms.Panel()
        Me.dtpInvoiceDate = New System.Windows.Forms.DateTimePicker()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Panel22 = New System.Windows.Forms.Panel()
        Me.lblInvoiceNumber = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.pnl_BodyDetails = New System.Windows.Forms.Panel()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.btnIndividual = New System.Windows.Forms.Button()
        Me.txtVendor = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.cbxFunds = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtAgency = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.pnl_CollectingOfficer = New System.Windows.Forms.Panel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.lblCollectingOfficer = New System.Windows.Forms.Label()
        Me.lbl_CollectingOfficerName = New System.Windows.Forms.Label()
        Me.lbl_CollectingOfficer = New System.Windows.Forms.Label()
        Me.pnl_DateOfMoneyOrder = New System.Windows.Forms.Panel()
        Me.dtpMoneyOrder = New System.Windows.Forms.DateTimePicker()
        Me.lbl_DateOfMoneyOrder = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Panel18 = New System.Windows.Forms.Panel()
        Me.Panel21 = New System.Windows.Forms.Panel()
        Me.dtpCheckDate = New System.Windows.Forms.DateTimePicker()
        Me.Panel20 = New System.Windows.Forms.Panel()
        Me.txtNumber = New System.Windows.Forms.TextBox()
        Me.Panel19 = New System.Windows.Forms.Panel()
        Me.txtDraweeBank = New System.Windows.Forms.TextBox()
        Me.Panel14 = New System.Windows.Forms.Panel()
        Me.Panel17 = New System.Windows.Forms.Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Panel16 = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Panel15 = New System.Windows.Forms.Panel()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.pnl_OrderNumber = New System.Windows.Forms.Panel()
        Me.txtOrderNumber = New System.Windows.Forms.TextBox()
        Me.lbl_OrderNumber = New System.Windows.Forms.Label()
        Me.pnl_paymentMethod = New System.Windows.Forms.Panel()
        Me.rbCash = New System.Windows.Forms.RadioButton()
        Me.rbMoneyOrder = New System.Windows.Forms.RadioButton()
        Me.rbTreasuryWarrant = New System.Windows.Forms.RadioButton()
        Me.rbCheck = New System.Windows.Forms.RadioButton()
        Me.pnl_ItemList = New System.Windows.Forms.Panel()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.txtWords = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pnl_header = New System.Windows.Forms.Panel()
        Me.btnAttachment = New System.Windows.Forms.Button()
        Me.lbl_OFFICIALRECEIPT = New System.Windows.Forms.Label()
        Me.lbl_OfficeOfTheTreasurer = New System.Windows.Forms.Label()
        Me.lbl_ProvinceOf = New System.Windows.Forms.Label()
        Me.lbl_RepublicOfThePhilippines = New System.Windows.Forms.Label()
        Me.gbxList = New System.Windows.Forms.GroupBox()
        Me.dgvSearchFields = New System.Windows.Forms.DataGridView()
        Me.pnlAdd = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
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
        Me.btnReject = New System.Windows.Forms.ToolStripButton()
        Me.btnApprove = New System.Windows.Forms.ToolStripButton()
        Me.btnPrint = New System.Windows.Forms.ToolStripButton()
        Me.btnShowList = New System.Windows.Forms.ToolStripButton()
        Me.contextMenuDGV.SuspendLayout()
        Me.gbxDetails.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlAttachment.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.tlsAttachment.SuspendLayout()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.AxAcroPDF2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.motherPanel.SuspendLayout()
        Me.mainPanel.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel13.SuspendLayout()
        Me.Panel23.SuspendLayout()
        Me.Panel22.SuspendLayout()
        Me.pnl_BodyDetails.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel10.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.pnl_CollectingOfficer.SuspendLayout()
        Me.pnl_DateOfMoneyOrder.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel18.SuspendLayout()
        Me.Panel21.SuspendLayout()
        Me.Panel20.SuspendLayout()
        Me.Panel19.SuspendLayout()
        Me.Panel14.SuspendLayout()
        Me.Panel17.SuspendLayout()
        Me.Panel16.SuspendLayout()
        Me.Panel15.SuspendLayout()
        Me.pnl_OrderNumber.SuspendLayout()
        Me.pnl_paymentMethod.SuspendLayout()
        Me.pnl_ItemList.SuspendLayout()
        Me.Panel12.SuspendLayout()
        Me.Panel11.SuspendLayout()
        Me.Panel7.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.pnl_header.SuspendLayout()
        Me.gbxList.SuspendLayout()
        CType(Me.dgvSearchFields, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAdd.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.SuspendLayout()
        '
        'contextMenuDGV
        '
        Me.contextMenuDGV.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.menuAdd, Me.menuDelete})
        Me.contextMenuDGV.Name = "contextMenuDGV"
        Me.contextMenuDGV.Size = New System.Drawing.Size(108, 48)
        '
        'menuAdd
        '
        Me.menuAdd.Name = "menuAdd"
        Me.menuAdd.Size = New System.Drawing.Size(107, 22)
        Me.menuAdd.Text = "Add"
        '
        'menuDelete
        '
        Me.menuDelete.Name = "menuDelete"
        Me.menuDelete.Size = New System.Drawing.Size(107, 22)
        Me.menuDelete.Text = "Delete"
        '
        'gbxDetails
        '
        Me.gbxDetails.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.gbxDetails.Controls.Add(Me.Panel1)
        Me.gbxDetails.Dock = System.Windows.Forms.DockStyle.Right
        Me.gbxDetails.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gbxDetails.Location = New System.Drawing.Point(839, 27)
        Me.gbxDetails.Name = "gbxDetails"
        Me.gbxDetails.Size = New System.Drawing.Size(521, 673)
        Me.gbxDetails.TabIndex = 8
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
        Me.Panel1.Size = New System.Drawing.Size(515, 654)
        Me.Panel1.TabIndex = 0
        '
        'pnlAttachment
        '
        Me.pnlAttachment.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlAttachment.Controls.Add(Me.Panel6)
        Me.pnlAttachment.Controls.Add(Me.dgvAttachment)
        Me.pnlAttachment.Controls.Add(Me.Panel4)
        Me.pnlAttachment.Location = New System.Drawing.Point(798, 545)
        Me.pnlAttachment.Name = "pnlAttachment"
        Me.pnlAttachment.Size = New System.Drawing.Size(0, 10)
        Me.pnlAttachment.TabIndex = 6
        '
        'Panel6
        '
        Me.Panel6.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel6.Controls.Add(Me.tlsAttachment)
        Me.Panel6.Location = New System.Drawing.Point(0, 132)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(366, 164)
        Me.Panel6.TabIndex = 8
        '
        'tlsAttachment
        '
        Me.tlsAttachment.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tlsAttachment.Dock = System.Windows.Forms.DockStyle.None
        Me.tlsAttachment.Enabled = False
        Me.tlsAttachment.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tlsAttachment.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tlsAttachment.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel3, Me.btnDownloadFile, Me.btnRemoveFile, Me.btnAttachFile, Me.lblFileName})
        Me.tlsAttachment.Location = New System.Drawing.Point(158, 30)
        Me.tlsAttachment.Name = "tlsAttachment"
        Me.tlsAttachment.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.tlsAttachment.Size = New System.Drawing.Size(75, 27)
        Me.tlsAttachment.TabIndex = 6
        Me.tlsAttachment.TabStop = True
        Me.tlsAttachment.Text = "ToolStrip6"
        Me.tlsAttachment.Visible = False
        '
        'ToolStripLabel3
        '
        Me.ToolStripLabel3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel3.Name = "ToolStripLabel3"
        Me.ToolStripLabel3.Size = New System.Drawing.Size(0, 24)
        '
        'btnDownloadFile
        '
        Me.btnDownloadFile.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnDownloadFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDownloadFile.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btnDownloadFile.Image = CType(resources.GetObject("btnDownloadFile.Image"), System.Drawing.Image)
        Me.btnDownloadFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDownloadFile.Name = "btnDownloadFile"
        Me.btnDownloadFile.Size = New System.Drawing.Size(24, 24)
        '
        'btnRemoveFile
        '
        Me.btnRemoveFile.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnRemoveFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveFile.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btnRemoveFile.Image = CType(resources.GetObject("btnRemoveFile.Image"), System.Drawing.Image)
        Me.btnRemoveFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnRemoveFile.Name = "btnRemoveFile"
        Me.btnRemoveFile.Size = New System.Drawing.Size(24, 24)
        '
        'btnAttachFile
        '
        Me.btnAttachFile.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnAttachFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAttachFile.Image = CType(resources.GetObject("btnAttachFile.Image"), System.Drawing.Image)
        Me.btnAttachFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAttachFile.Name = "btnAttachFile"
        Me.btnAttachFile.Size = New System.Drawing.Size(24, 24)
        '
        'lblFileName
        '
        Me.lblFileName.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblFileName.Name = "lblFileName"
        Me.lblFileName.Size = New System.Drawing.Size(0, 24)
        '
        'dgvAttachment
        '
        Me.dgvAttachment.AllowUserToAddRows = False
        Me.dgvAttachment.AllowUserToDeleteRows = False
        Me.dgvAttachment.AllowUserToOrderColumns = True
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray
        Me.dgvAttachment.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvAttachment.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvAttachment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAttachment.Cursor = System.Windows.Forms.Cursors.Default
        Me.dgvAttachment.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvAttachment.Location = New System.Drawing.Point(0, 27)
        Me.dgvAttachment.Name = "dgvAttachment"
        Me.dgvAttachment.ReadOnly = True
        Me.dgvAttachment.RowHeadersVisible = False
        Me.dgvAttachment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvAttachment.Size = New System.Drawing.Size(376, 105)
        Me.dgvAttachment.TabIndex = 7
        '
        'Panel4
        '
        Me.Panel4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel4.Controls.Add(Me.AxAcroPDF2)
        Me.Panel4.Controls.Add(Me.PictureBox1)
        Me.Panel4.Controls.Add(Me.txtBudgetID)
        Me.Panel4.Controls.Add(Me.txtUnitID)
        Me.Panel4.Location = New System.Drawing.Point(175, 556)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(0, 10)
        Me.Panel4.TabIndex = 9
        '
        'AxAcroPDF2
        '
        Me.AxAcroPDF2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.AxAcroPDF2.Enabled = True
        Me.AxAcroPDF2.Location = New System.Drawing.Point(281, 129)
        Me.AxAcroPDF2.Name = "AxAcroPDF2"
        Me.AxAcroPDF2.OcxState = CType(resources.GetObject("AxAcroPDF2.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxAcroPDF2.Size = New System.Drawing.Size(552, 310)
        Me.AxAcroPDF2.TabIndex = 45
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.Location = New System.Drawing.Point(171, 282)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(0, 10)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 41
        Me.PictureBox1.TabStop = False
        '
        'txtBudgetID
        '
        Me.txtBudgetID.BackColor = System.Drawing.SystemColors.Control
        Me.txtBudgetID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtBudgetID.Enabled = False
        Me.txtBudgetID.Location = New System.Drawing.Point(-186, 337)
        Me.txtBudgetID.Name = "txtBudgetID"
        Me.txtBudgetID.Size = New System.Drawing.Size(35, 13)
        Me.txtBudgetID.TabIndex = 41
        '
        'txtUnitID
        '
        Me.txtUnitID.BackColor = System.Drawing.SystemColors.Control
        Me.txtUnitID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtUnitID.Enabled = False
        Me.txtUnitID.Location = New System.Drawing.Point(-436, 298)
        Me.txtUnitID.Name = "txtUnitID"
        Me.txtUnitID.Size = New System.Drawing.Size(35, 13)
        Me.txtUnitID.TabIndex = 40
        '
        'motherPanel
        '
        Me.motherPanel.BackColor = System.Drawing.Color.Transparent
        Me.motherPanel.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.motherPanel.Controls.Add(Me.mainPanel)
        Me.motherPanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.motherPanel.Location = New System.Drawing.Point(0, 0)
        Me.motherPanel.Name = "motherPanel"
        Me.motherPanel.Size = New System.Drawing.Size(513, 654)
        Me.motherPanel.TabIndex = 5
        '
        'mainPanel
        '
        Me.mainPanel.AutoScroll = True
        Me.mainPanel.Controls.Add(Me.Panel3)
        Me.mainPanel.Controls.Add(Me.Panel2)
        Me.mainPanel.Dock = System.Windows.Forms.DockStyle.Right
        Me.mainPanel.Location = New System.Drawing.Point(-3, 0)
        Me.mainPanel.Name = "mainPanel"
        Me.mainPanel.Size = New System.Drawing.Size(516, 654)
        Me.mainPanel.TabIndex = 4
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.SystemColors.Control
        Me.Panel3.Controls.Add(Me.lblStat)
        Me.Panel3.Controls.Add(Me.Panel13)
        Me.Panel3.Controls.Add(Me.pnl_BodyDetails)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 96)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(499, 726)
        Me.Panel3.TabIndex = 1
        '
        'lblStat
        '
        Me.lblStat.AutoSize = True
        Me.lblStat.Location = New System.Drawing.Point(10, 11)
        Me.lblStat.Name = "lblStat"
        Me.lblStat.Size = New System.Drawing.Size(47, 13)
        Me.lblStat.TabIndex = 3
        Me.lblStat.Text = "lblStatus"
        '
        'Panel13
        '
        Me.Panel13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel13.Controls.Add(Me.Panel23)
        Me.Panel13.Controls.Add(Me.Panel22)
        Me.Panel13.Location = New System.Drawing.Point(6, 27)
        Me.Panel13.Name = "Panel13"
        Me.Panel13.Size = New System.Drawing.Size(487, 51)
        Me.Panel13.TabIndex = 2
        '
        'Panel23
        '
        Me.Panel23.Controls.Add(Me.dtpInvoiceDate)
        Me.Panel23.Controls.Add(Me.Label11)
        Me.Panel23.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel23.Location = New System.Drawing.Point(311, 0)
        Me.Panel23.Name = "Panel23"
        Me.Panel23.Size = New System.Drawing.Size(175, 49)
        Me.Panel23.TabIndex = 1
        '
        'dtpInvoiceDate
        '
        Me.dtpInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpInvoiceDate.Location = New System.Drawing.Point(0, 26)
        Me.dtpInvoiceDate.Name = "dtpInvoiceDate"
        Me.dtpInvoiceDate.Size = New System.Drawing.Size(178, 20)
        Me.dtpInvoiceDate.TabIndex = 2
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(-3, -1)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(40, 16)
        Me.Label11.TabIndex = 1
        Me.Label11.Text = "Date"
        '
        'Panel22
        '
        Me.Panel22.Controls.Add(Me.lblInvoiceNumber)
        Me.Panel22.Controls.Add(Me.Label7)
        Me.Panel22.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel22.Location = New System.Drawing.Point(0, 0)
        Me.Panel22.Name = "Panel22"
        Me.Panel22.Size = New System.Drawing.Size(311, 49)
        Me.Panel22.TabIndex = 0
        '
        'lblInvoiceNumber
        '
        Me.lblInvoiceNumber.AutoSize = True
        Me.lblInvoiceNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblInvoiceNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInvoiceNumber.Location = New System.Drawing.Point(107, 17)
        Me.lblInvoiceNumber.Name = "lblInvoiceNumber"
        Me.lblInvoiceNumber.Size = New System.Drawing.Size(108, 25)
        Me.lblInvoiceNumber.TabIndex = 6
        Me.lblInvoiceNumber.Text = "12345676"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(1, 17)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(93, 25)
        Me.Label7.TabIndex = 5
        Me.Label7.Text = "No. PGI"
        '
        'pnl_BodyDetails
        '
        Me.pnl_BodyDetails.Controls.Add(Me.Panel8)
        Me.pnl_BodyDetails.Controls.Add(Me.pnl_CollectingOfficer)
        Me.pnl_BodyDetails.Controls.Add(Me.pnl_DateOfMoneyOrder)
        Me.pnl_BodyDetails.Controls.Add(Me.Panel5)
        Me.pnl_BodyDetails.Controls.Add(Me.pnl_OrderNumber)
        Me.pnl_BodyDetails.Controls.Add(Me.pnl_paymentMethod)
        Me.pnl_BodyDetails.Controls.Add(Me.pnl_ItemList)
        Me.pnl_BodyDetails.Location = New System.Drawing.Point(6, 78)
        Me.pnl_BodyDetails.Name = "pnl_BodyDetails"
        Me.pnl_BodyDetails.Size = New System.Drawing.Size(487, 603)
        Me.pnl_BodyDetails.TabIndex = 1
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.Panel10)
        Me.Panel8.Controls.Add(Me.Panel9)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel8.Location = New System.Drawing.Point(0, 0)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(487, 89)
        Me.Panel8.TabIndex = 50
        '
        'Panel10
        '
        Me.Panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel10.Controls.Add(Me.Button2)
        Me.Panel10.Controls.Add(Me.btnIndividual)
        Me.Panel10.Controls.Add(Me.txtVendor)
        Me.Panel10.Controls.Add(Me.Label3)
        Me.Panel10.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel10.Location = New System.Drawing.Point(0, 40)
        Me.Panel10.Name = "Panel10"
        Me.Panel10.Size = New System.Drawing.Size(487, 49)
        Me.Panel10.TabIndex = 1
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(385, 22)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 6
        Me.Button2.Text = "Corporation"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'btnIndividual
        '
        Me.btnIndividual.Location = New System.Drawing.Point(385, -1)
        Me.btnIndividual.Name = "btnIndividual"
        Me.btnIndividual.Size = New System.Drawing.Size(75, 23)
        Me.btnIndividual.TabIndex = 5
        Me.btnIndividual.Text = "Individual"
        Me.btnIndividual.UseVisualStyleBackColor = True
        '
        'txtVendor
        '
        Me.txtVendor.Location = New System.Drawing.Point(68, 15)
        Me.txtVendor.Name = "txtVendor"
        Me.txtVendor.Size = New System.Drawing.Size(287, 20)
        Me.txtVendor.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(-1, 13)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(48, 16)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Payor"
        '
        'Panel9
        '
        Me.Panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel9.Controls.Add(Me.cbxFunds)
        Me.Panel9.Controls.Add(Me.Label4)
        Me.Panel9.Controls.Add(Me.txtAgency)
        Me.Panel9.Controls.Add(Me.Label2)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel9.Location = New System.Drawing.Point(0, 0)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(487, 40)
        Me.Panel9.TabIndex = 0
        '
        'cbxFunds
        '
        Me.cbxFunds.FormattingEnabled = True
        Me.cbxFunds.Location = New System.Drawing.Point(365, 15)
        Me.cbxFunds.Name = "cbxFunds"
        Me.cbxFunds.Size = New System.Drawing.Size(121, 21)
        Me.cbxFunds.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(403, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(41, 16)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Fund"
        '
        'txtAgency
        '
        Me.txtAgency.Location = New System.Drawing.Point(68, 15)
        Me.txtAgency.Name = "txtAgency"
        Me.txtAgency.Size = New System.Drawing.Size(287, 20)
        Me.txtAgency.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(-1, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 16)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = " Agency"
        '
        'pnl_CollectingOfficer
        '
        Me.pnl_CollectingOfficer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnl_CollectingOfficer.Controls.Add(Me.Label12)
        Me.pnl_CollectingOfficer.Controls.Add(Me.txtRemarks)
        Me.pnl_CollectingOfficer.Controls.Add(Me.lblCollectingOfficer)
        Me.pnl_CollectingOfficer.Controls.Add(Me.lbl_CollectingOfficerName)
        Me.pnl_CollectingOfficer.Controls.Add(Me.lbl_CollectingOfficer)
        Me.pnl_CollectingOfficer.Location = New System.Drawing.Point(216, 471)
        Me.pnl_CollectingOfficer.Name = "pnl_CollectingOfficer"
        Me.pnl_CollectingOfficer.Size = New System.Drawing.Size(262, 132)
        Me.pnl_CollectingOfficer.TabIndex = 49
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(3, 8)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(55, 13)
        Me.Label12.TabIndex = 37
        Me.Label12.Text = "Remarks :"
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(3, 24)
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(241, 20)
        Me.txtRemarks.TabIndex = 36
        '
        'lblCollectingOfficer
        '
        Me.lblCollectingOfficer.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCollectingOfficer.Location = New System.Drawing.Point(31, 59)
        Me.lblCollectingOfficer.Name = "lblCollectingOfficer"
        Me.lblCollectingOfficer.Size = New System.Drawing.Size(213, 26)
        Me.lblCollectingOfficer.TabIndex = 35
        Me.lblCollectingOfficer.Text = "COLLECTING OFFICER"
        Me.lblCollectingOfficer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbl_CollectingOfficerName
        '
        Me.lbl_CollectingOfficerName.AutoSize = True
        Me.lbl_CollectingOfficerName.Location = New System.Drawing.Point(65, 47)
        Me.lbl_CollectingOfficerName.Name = "lbl_CollectingOfficerName"
        Me.lbl_CollectingOfficerName.Size = New System.Drawing.Size(0, 13)
        Me.lbl_CollectingOfficerName.TabIndex = 34
        '
        'lbl_CollectingOfficer
        '
        Me.lbl_CollectingOfficer.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_CollectingOfficer.Location = New System.Drawing.Point(47, 85)
        Me.lbl_CollectingOfficer.Name = "lbl_CollectingOfficer"
        Me.lbl_CollectingOfficer.Size = New System.Drawing.Size(181, 17)
        Me.lbl_CollectingOfficer.TabIndex = 33
        Me.lbl_CollectingOfficer.Text = "COLLECTING OFFICER"
        Me.lbl_CollectingOfficer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnl_DateOfMoneyOrder
        '
        Me.pnl_DateOfMoneyOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnl_DateOfMoneyOrder.Controls.Add(Me.dtpMoneyOrder)
        Me.pnl_DateOfMoneyOrder.Controls.Add(Me.lbl_DateOfMoneyOrder)
        Me.pnl_DateOfMoneyOrder.Location = New System.Drawing.Point(12, 537)
        Me.pnl_DateOfMoneyOrder.Name = "pnl_DateOfMoneyOrder"
        Me.pnl_DateOfMoneyOrder.Size = New System.Drawing.Size(198, 66)
        Me.pnl_DateOfMoneyOrder.TabIndex = 48
        '
        'dtpMoneyOrder
        '
        Me.dtpMoneyOrder.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpMoneyOrder.Location = New System.Drawing.Point(3, 41)
        Me.dtpMoneyOrder.Name = "dtpMoneyOrder"
        Me.dtpMoneyOrder.Size = New System.Drawing.Size(190, 20)
        Me.dtpMoneyOrder.TabIndex = 33
        '
        'lbl_DateOfMoneyOrder
        '
        Me.lbl_DateOfMoneyOrder.Location = New System.Drawing.Point(7, 9)
        Me.lbl_DateOfMoneyOrder.Name = "lbl_DateOfMoneyOrder"
        Me.lbl_DateOfMoneyOrder.Size = New System.Drawing.Size(181, 31)
        Me.lbl_DateOfMoneyOrder.TabIndex = 32
        Me.lbl_DateOfMoneyOrder.Text = "Date of Treasury Warrant, Check, Money Order"
        '
        'Panel5
        '
        Me.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel5.Controls.Add(Me.Panel18)
        Me.Panel5.Controls.Add(Me.Panel14)
        Me.Panel5.Location = New System.Drawing.Point(133, 374)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(345, 91)
        Me.Panel5.TabIndex = 47
        '
        'Panel18
        '
        Me.Panel18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel18.Controls.Add(Me.Panel21)
        Me.Panel18.Controls.Add(Me.Panel20)
        Me.Panel18.Controls.Add(Me.Panel19)
        Me.Panel18.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel18.Location = New System.Drawing.Point(0, 39)
        Me.Panel18.Name = "Panel18"
        Me.Panel18.Size = New System.Drawing.Size(343, 51)
        Me.Panel18.TabIndex = 1
        '
        'Panel21
        '
        Me.Panel21.Controls.Add(Me.dtpCheckDate)
        Me.Panel21.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel21.Location = New System.Drawing.Point(221, 0)
        Me.Panel21.Name = "Panel21"
        Me.Panel21.Size = New System.Drawing.Size(124, 49)
        Me.Panel21.TabIndex = 2
        '
        'dtpCheckDate
        '
        Me.dtpCheckDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpCheckDate.Location = New System.Drawing.Point(0, 26)
        Me.dtpCheckDate.Name = "dtpCheckDate"
        Me.dtpCheckDate.Size = New System.Drawing.Size(122, 20)
        Me.dtpCheckDate.TabIndex = 0
        '
        'Panel20
        '
        Me.Panel20.Controls.Add(Me.txtNumber)
        Me.Panel20.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel20.Location = New System.Drawing.Point(106, 0)
        Me.Panel20.Name = "Panel20"
        Me.Panel20.Size = New System.Drawing.Size(115, 49)
        Me.Panel20.TabIndex = 1
        '
        'txtNumber
        '
        Me.txtNumber.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.txtNumber.Location = New System.Drawing.Point(0, 0)
        Me.txtNumber.Multiline = True
        Me.txtNumber.Name = "txtNumber"
        Me.txtNumber.Size = New System.Drawing.Size(115, 49)
        Me.txtNumber.TabIndex = 1
        '
        'Panel19
        '
        Me.Panel19.Controls.Add(Me.txtDraweeBank)
        Me.Panel19.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel19.Location = New System.Drawing.Point(0, 0)
        Me.Panel19.Name = "Panel19"
        Me.Panel19.Size = New System.Drawing.Size(106, 49)
        Me.Panel19.TabIndex = 0
        '
        'txtDraweeBank
        '
        Me.txtDraweeBank.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.txtDraweeBank.Location = New System.Drawing.Point(0, 0)
        Me.txtDraweeBank.Multiline = True
        Me.txtDraweeBank.Name = "txtDraweeBank"
        Me.txtDraweeBank.Size = New System.Drawing.Size(106, 49)
        Me.txtDraweeBank.TabIndex = 0
        '
        'Panel14
        '
        Me.Panel14.Controls.Add(Me.Panel17)
        Me.Panel14.Controls.Add(Me.Panel16)
        Me.Panel14.Controls.Add(Me.Panel15)
        Me.Panel14.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel14.Location = New System.Drawing.Point(0, 0)
        Me.Panel14.Name = "Panel14"
        Me.Panel14.Size = New System.Drawing.Size(343, 39)
        Me.Panel14.TabIndex = 0
        '
        'Panel17
        '
        Me.Panel17.Controls.Add(Me.Label10)
        Me.Panel17.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel17.Location = New System.Drawing.Point(222, 0)
        Me.Panel17.Name = "Panel17"
        Me.Panel17.Size = New System.Drawing.Size(122, 39)
        Me.Panel17.TabIndex = 2
        '
        'Label10
        '
        Me.Label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label10.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(0, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(122, 39)
        Me.Label10.TabIndex = 3
        Me.Label10.Text = "Date"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel16
        '
        Me.Panel16.Controls.Add(Me.Label9)
        Me.Panel16.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel16.Location = New System.Drawing.Point(107, 0)
        Me.Panel16.Name = "Panel16"
        Me.Panel16.Size = New System.Drawing.Size(115, 39)
        Me.Panel16.TabIndex = 1
        '
        'Label9
        '
        Me.Label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label9.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(0, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(115, 39)
        Me.Label9.TabIndex = 3
        Me.Label9.Text = "Number"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel15
        '
        Me.Panel15.Controls.Add(Me.Label8)
        Me.Panel15.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel15.Location = New System.Drawing.Point(0, 0)
        Me.Panel15.Name = "Panel15"
        Me.Panel15.Size = New System.Drawing.Size(107, 39)
        Me.Panel15.TabIndex = 0
        '
        'Label8
        '
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label8.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(0, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(107, 39)
        Me.Label8.TabIndex = 2
        Me.Label8.Text = "Drawee" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Bank" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnl_OrderNumber
        '
        Me.pnl_OrderNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnl_OrderNumber.Controls.Add(Me.txtOrderNumber)
        Me.pnl_OrderNumber.Controls.Add(Me.lbl_OrderNumber)
        Me.pnl_OrderNumber.Location = New System.Drawing.Point(12, 471)
        Me.pnl_OrderNumber.Name = "pnl_OrderNumber"
        Me.pnl_OrderNumber.Size = New System.Drawing.Size(198, 60)
        Me.pnl_OrderNumber.TabIndex = 46
        '
        'txtOrderNumber
        '
        Me.txtOrderNumber.Location = New System.Drawing.Point(-1, 38)
        Me.txtOrderNumber.Name = "txtOrderNumber"
        Me.txtOrderNumber.Size = New System.Drawing.Size(198, 20)
        Me.txtOrderNumber.TabIndex = 32
        Me.txtOrderNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lbl_OrderNumber
        '
        Me.lbl_OrderNumber.Location = New System.Drawing.Point(7, 4)
        Me.lbl_OrderNumber.Name = "lbl_OrderNumber"
        Me.lbl_OrderNumber.Size = New System.Drawing.Size(181, 31)
        Me.lbl_OrderNumber.TabIndex = 31
        Me.lbl_OrderNumber.Text = "Treasury Warrant, Check, Money Order Number"
        '
        'pnl_paymentMethod
        '
        Me.pnl_paymentMethod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnl_paymentMethod.Controls.Add(Me.rbCash)
        Me.pnl_paymentMethod.Controls.Add(Me.rbMoneyOrder)
        Me.pnl_paymentMethod.Controls.Add(Me.rbTreasuryWarrant)
        Me.pnl_paymentMethod.Controls.Add(Me.rbCheck)
        Me.pnl_paymentMethod.Location = New System.Drawing.Point(12, 374)
        Me.pnl_paymentMethod.Name = "pnl_paymentMethod"
        Me.pnl_paymentMethod.Size = New System.Drawing.Size(122, 91)
        Me.pnl_paymentMethod.TabIndex = 45
        '
        'rbCash
        '
        Me.rbCash.AutoSize = True
        Me.rbCash.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbCash.Location = New System.Drawing.Point(3, 1)
        Me.rbCash.Name = "rbCash"
        Me.rbCash.Size = New System.Drawing.Size(45, 16)
        Me.rbCash.TabIndex = 13
        Me.rbCash.TabStop = True
        Me.rbCash.Text = "Cash"
        Me.rbCash.UseVisualStyleBackColor = True
        '
        'rbMoneyOrder
        '
        Me.rbMoneyOrder.AutoSize = True
        Me.rbMoneyOrder.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!)
        Me.rbMoneyOrder.Location = New System.Drawing.Point(3, 67)
        Me.rbMoneyOrder.Name = "rbMoneyOrder"
        Me.rbMoneyOrder.Size = New System.Drawing.Size(77, 16)
        Me.rbMoneyOrder.TabIndex = 16
        Me.rbMoneyOrder.TabStop = True
        Me.rbMoneyOrder.Text = "Money Order"
        Me.rbMoneyOrder.UseVisualStyleBackColor = True
        '
        'rbTreasuryWarrant
        '
        Me.rbTreasuryWarrant.AutoSize = True
        Me.rbTreasuryWarrant.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!)
        Me.rbTreasuryWarrant.Location = New System.Drawing.Point(3, 23)
        Me.rbTreasuryWarrant.Name = "rbTreasuryWarrant"
        Me.rbTreasuryWarrant.Size = New System.Drawing.Size(94, 16)
        Me.rbTreasuryWarrant.TabIndex = 14
        Me.rbTreasuryWarrant.TabStop = True
        Me.rbTreasuryWarrant.Text = "Treasury Warrant"
        Me.rbTreasuryWarrant.UseVisualStyleBackColor = True
        '
        'rbCheck
        '
        Me.rbCheck.AutoSize = True
        Me.rbCheck.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!)
        Me.rbCheck.Location = New System.Drawing.Point(3, 45)
        Me.rbCheck.Name = "rbCheck"
        Me.rbCheck.Size = New System.Drawing.Size(50, 16)
        Me.rbCheck.TabIndex = 15
        Me.rbCheck.TabStop = True
        Me.rbCheck.Text = "Check"
        Me.rbCheck.UseVisualStyleBackColor = True
        '
        'pnl_ItemList
        '
        Me.pnl_ItemList.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnl_ItemList.Controls.Add(Me.Panel12)
        Me.pnl_ItemList.Controls.Add(Me.Panel11)
        Me.pnl_ItemList.Controls.Add(Me.Panel7)
        Me.pnl_ItemList.Location = New System.Drawing.Point(10, 95)
        Me.pnl_ItemList.Name = "pnl_ItemList"
        Me.pnl_ItemList.Size = New System.Drawing.Size(470, 273)
        Me.pnl_ItemList.TabIndex = 44
        '
        'Panel12
        '
        Me.Panel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel12.Controls.Add(Me.txtTotal)
        Me.Panel12.Controls.Add(Me.Label5)
        Me.Panel12.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel12.Location = New System.Drawing.Point(0, 209)
        Me.Panel12.Name = "Panel12"
        Me.Panel12.Size = New System.Drawing.Size(466, 30)
        Me.Panel12.TabIndex = 20
        '
        'txtTotal
        '
        Me.txtTotal.Location = New System.Drawing.Point(174, 8)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.ReadOnly = True
        Me.txtTotal.Size = New System.Drawing.Size(287, 20)
        Me.txtTotal.TabIndex = 5
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(-2, 10)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(38, 16)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Total"
        '
        'Panel11
        '
        Me.Panel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel11.Controls.Add(Me.txtWords)
        Me.Panel11.Controls.Add(Me.Label6)
        Me.Panel11.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel11.Location = New System.Drawing.Point(0, 239)
        Me.Panel11.Name = "Panel11"
        Me.Panel11.Size = New System.Drawing.Size(466, 30)
        Me.Panel11.TabIndex = 19
        '
        'txtWords
        '
        Me.txtWords.Location = New System.Drawing.Point(127, -1)
        Me.txtWords.Multiline = True
        Me.txtWords.Name = "txtWords"
        Me.txtWords.ReadOnly = True
        Me.txtWords.Size = New System.Drawing.Size(334, 30)
        Me.txtWords.TabIndex = 6
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(-2, 12)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(123, 16)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Amount in Words"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.DataGridView1)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel7.Location = New System.Drawing.Point(0, 0)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(466, 212)
        Me.Panel7.TabIndex = 18
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.AllowUserToOrderColumns = True
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.LightGray
        Me.DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.ContextMenuStrip = Me.contextMenuDGV
        Me.DataGridView1.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridView1.GridColor = System.Drawing.Color.Gainsboro
        Me.DataGridView1.Location = New System.Drawing.Point(0, 0)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(466, 212)
        Me.DataGridView1.TabIndex = 17
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.Control
        Me.Panel2.Controls.Add(Me.pnl_header)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(499, 96)
        Me.Panel2.TabIndex = 0
        '
        'pnl_header
        '
        Me.pnl_header.Controls.Add(Me.btnAttachment)
        Me.pnl_header.Controls.Add(Me.lbl_OFFICIALRECEIPT)
        Me.pnl_header.Controls.Add(Me.lbl_OfficeOfTheTreasurer)
        Me.pnl_header.Controls.Add(Me.lbl_ProvinceOf)
        Me.pnl_header.Controls.Add(Me.lbl_RepublicOfThePhilippines)
        Me.pnl_header.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnl_header.Location = New System.Drawing.Point(0, 0)
        Me.pnl_header.Name = "pnl_header"
        Me.pnl_header.Size = New System.Drawing.Size(499, 94)
        Me.pnl_header.TabIndex = 26
        '
        'btnAttachment
        '
        Me.btnAttachment.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.btnAttachment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnAttachment.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnAttachment.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAttachment.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnAttachment.Location = New System.Drawing.Point(22, 33)
        Me.btnAttachment.Name = "btnAttachment"
        Me.btnAttachment.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.btnAttachment.Size = New System.Drawing.Size(111, 31)
        Me.btnAttachment.TabIndex = 46
        Me.btnAttachment.Text = "Attachments"
        Me.btnAttachment.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnAttachment.UseVisualStyleBackColor = True
        '
        'lbl_OFFICIALRECEIPT
        '
        Me.lbl_OFFICIALRECEIPT.AutoSize = True
        Me.lbl_OFFICIALRECEIPT.Font = New System.Drawing.Font("Times New Roman", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_OFFICIALRECEIPT.Location = New System.Drawing.Point(212, 0)
        Me.lbl_OFFICIALRECEIPT.Name = "lbl_OFFICIALRECEIPT"
        Me.lbl_OFFICIALRECEIPT.Size = New System.Drawing.Size(208, 24)
        Me.lbl_OFFICIALRECEIPT.TabIndex = 0
        Me.lbl_OFFICIALRECEIPT.Text = "OFFICIAL RECEIPT"
        Me.lbl_OFFICIALRECEIPT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbl_OfficeOfTheTreasurer
        '
        Me.lbl_OfficeOfTheTreasurer.AutoSize = True
        Me.lbl_OfficeOfTheTreasurer.Font = New System.Drawing.Font("Franklin Gothic Medium", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_OfficeOfTheTreasurer.Location = New System.Drawing.Point(203, 65)
        Me.lbl_OfficeOfTheTreasurer.Margin = New System.Windows.Forms.Padding(0)
        Me.lbl_OfficeOfTheTreasurer.Name = "lbl_OfficeOfTheTreasurer"
        Me.lbl_OfficeOfTheTreasurer.Size = New System.Drawing.Size(223, 21)
        Me.lbl_OfficeOfTheTreasurer.TabIndex = 3
        Me.lbl_OfficeOfTheTreasurer.Text = "OFFICE OF THE TREASURER"
        Me.lbl_OfficeOfTheTreasurer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbl_ProvinceOf
        '
        Me.lbl_ProvinceOf.AutoSize = True
        Me.lbl_ProvinceOf.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_ProvinceOf.Location = New System.Drawing.Point(234, 45)
        Me.lbl_ProvinceOf.Name = "lbl_ProvinceOf"
        Me.lbl_ProvinceOf.Size = New System.Drawing.Size(84, 19)
        Me.lbl_ProvinceOf.TabIndex = 2
        Me.lbl_ProvinceOf.Text = "Province of"
        Me.lbl_ProvinceOf.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbl_RepublicOfThePhilippines
        '
        Me.lbl_RepublicOfThePhilippines.AutoSize = True
        Me.lbl_RepublicOfThePhilippines.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_RepublicOfThePhilippines.Location = New System.Drawing.Point(235, 26)
        Me.lbl_RepublicOfThePhilippines.Name = "lbl_RepublicOfThePhilippines"
        Me.lbl_RepublicOfThePhilippines.Size = New System.Drawing.Size(153, 15)
        Me.lbl_RepublicOfThePhilippines.TabIndex = 1
        Me.lbl_RepublicOfThePhilippines.Text = "Republic of the Philippines"
        Me.lbl_RepublicOfThePhilippines.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'gbxList
        '
        Me.gbxList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbxList.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.gbxList.Controls.Add(Me.dgvSearchFields)
        Me.gbxList.Controls.Add(Me.pnlAdd)
        Me.gbxList.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gbxList.Location = New System.Drawing.Point(0, 27)
        Me.gbxList.Name = "gbxList"
        Me.gbxList.Size = New System.Drawing.Size(839, 673)
        Me.gbxList.TabIndex = 7
        Me.gbxList.TabStop = False
        Me.gbxList.Text = "List"
        '
        'dgvSearchFields
        '
        Me.dgvSearchFields.AllowUserToAddRows = False
        Me.dgvSearchFields.AllowUserToDeleteRows = False
        Me.dgvSearchFields.AllowUserToOrderColumns = True
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.LightGray
        Me.dgvSearchFields.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvSearchFields.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.dgvSearchFields.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.dgvSearchFields.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvSearchFields.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSearchFields.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvSearchFields.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgvSearchFields.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvSearchFields.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvSearchFields.Location = New System.Drawing.Point(3, 61)
        Me.dgvSearchFields.Name = "dgvSearchFields"
        Me.dgvSearchFields.ReadOnly = True
        Me.dgvSearchFields.RowHeadersVisible = False
        Me.dgvSearchFields.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSearchFields.Size = New System.Drawing.Size(833, 609)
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
        Me.pnlAdd.Size = New System.Drawing.Size(833, 45)
        Me.pnlAdd.TabIndex = 15
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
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
        'tsDescription
        '
        Me.tsDescription.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.ToolStripSeparator1, Me.btnEdit, Me.btnDelete, Me.ToolStripSeparator4, Me.btnSave, Me.ToolStripSeparator2, Me.btnCancel, Me.ToolStripSeparator3, Me.btnClose, Me.btnReject, Me.btnApprove, Me.btnPrint, Me.btnShowList})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(1360, 27)
        Me.tsDescription.TabIndex = 6
        Me.tsDescription.Text = "ToolStrip2"
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.SystemColors.ButtonFace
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
        Me.btnEdit.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(62, 24)
        Me.btnEdit.Text = "&EDIT"
        '
        'btnDelete
        '
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.SystemColors.ButtonFace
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
        Me.btnSave.ForeColor = System.Drawing.SystemColors.ButtonFace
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
        Me.btnCancel.ForeColor = System.Drawing.SystemColors.ButtonFace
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
        Me.btnClose.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 24)
        Me.btnClose.Text = "CL&OSE"
        '
        'btnReject
        '
        Me.btnReject.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnReject.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReject.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnReject.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.vecteezy_cross_check_mark_icon_button_and_no_or_wrong_symbol_on_22377715
        Me.btnReject.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnReject.Name = "btnReject"
        Me.btnReject.Size = New System.Drawing.Size(63, 24)
        Me.btnReject.Text = "&Void"
        '
        'btnApprove
        '
        Me.btnApprove.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnApprove.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnApprove.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnApprove.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.vecteezy_tick_icon_accept_approve_sign_design_10157299
        Me.btnApprove.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Size = New System.Drawing.Size(92, 24)
        Me.btnApprove.Text = "&Approve"
        '
        'btnPrint
        '
        Me.btnPrint.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnPrint.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnPrint.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnPrint.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.vecteezy_print_line_icon_12909519
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(65, 24)
        Me.btnPrint.Text = "&Print"
        '
        'btnShowList
        '
        Me.btnShowList.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnShowList.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnShowList.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnShowList.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.clipart1523163
        Me.btnShowList.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnShowList.Name = "btnShowList"
        Me.btnShowList.Size = New System.Drawing.Size(95, 24)
        Me.btnShowList.Text = "&Show List"
        '
        'frmGeneralOR
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1360, 700)
        Me.Controls.Add(Me.gbxDetails)
        Me.Controls.Add(Me.gbxList)
        Me.Controls.Add(Me.tsDescription)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmGeneralOR"
        Me.Text = "General Service Receipt"
        Me.contextMenuDGV.ResumeLayout(False)
        Me.gbxDetails.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.pnlAttachment.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.tlsAttachment.ResumeLayout(False)
        Me.tlsAttachment.PerformLayout()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.AxAcroPDF2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.motherPanel.ResumeLayout(False)
        Me.mainPanel.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel13.ResumeLayout(False)
        Me.Panel23.ResumeLayout(False)
        Me.Panel23.PerformLayout()
        Me.Panel22.ResumeLayout(False)
        Me.Panel22.PerformLayout()
        Me.pnl_BodyDetails.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.Panel10.ResumeLayout(False)
        Me.Panel10.PerformLayout()
        Me.Panel9.ResumeLayout(False)
        Me.Panel9.PerformLayout()
        Me.pnl_CollectingOfficer.ResumeLayout(False)
        Me.pnl_CollectingOfficer.PerformLayout()
        Me.pnl_DateOfMoneyOrder.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel18.ResumeLayout(False)
        Me.Panel21.ResumeLayout(False)
        Me.Panel20.ResumeLayout(False)
        Me.Panel20.PerformLayout()
        Me.Panel19.ResumeLayout(False)
        Me.Panel19.PerformLayout()
        Me.Panel14.ResumeLayout(False)
        Me.Panel17.ResumeLayout(False)
        Me.Panel16.ResumeLayout(False)
        Me.Panel15.ResumeLayout(False)
        Me.pnl_OrderNumber.ResumeLayout(False)
        Me.pnl_OrderNumber.PerformLayout()
        Me.pnl_paymentMethod.ResumeLayout(False)
        Me.pnl_paymentMethod.PerformLayout()
        Me.pnl_ItemList.ResumeLayout(False)
        Me.Panel12.ResumeLayout(False)
        Me.Panel12.PerformLayout()
        Me.Panel11.ResumeLayout(False)
        Me.Panel11.PerformLayout()
        Me.Panel7.ResumeLayout(False)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.pnl_header.ResumeLayout(False)
        Me.pnl_header.PerformLayout()
        Me.gbxList.ResumeLayout(False)
        CType(Me.dgvSearchFields, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAdd.ResumeLayout(False)
        Me.pnlAdd.PerformLayout()
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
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
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnReject As ToolStripButton
    Friend WithEvents btnApprove As ToolStripButton
    Friend WithEvents btnPrint As ToolStripButton
    Friend WithEvents btnShowList As ToolStripButton
    Friend WithEvents gbxDetails As GroupBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pnlAttachment As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents AxAcroPDF2 As AxAcroPDFLib.AxAcroPDF
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtBudgetID As TextBox
    Friend WithEvents txtUnitID As TextBox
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
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnl_header As Panel
    Friend WithEvents lbl_OFFICIALRECEIPT As Label
    Friend WithEvents lbl_OfficeOfTheTreasurer As Label
    Friend WithEvents lbl_ProvinceOf As Label
    Friend WithEvents lbl_RepublicOfThePhilippines As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents pnl_BodyDetails As Panel
    Friend WithEvents pnl_CollectingOfficer As Panel
    Friend WithEvents lbl_CollectingOfficerName As Label
    Friend WithEvents lbl_CollectingOfficer As Label
    Friend WithEvents pnl_DateOfMoneyOrder As Panel
    Friend WithEvents lbl_DateOfMoneyOrder As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents pnl_OrderNumber As Panel
    Friend WithEvents txtOrderNumber As TextBox
    Friend WithEvents lbl_OrderNumber As Label
    Friend WithEvents pnl_paymentMethod As Panel
    Friend WithEvents rbCash As RadioButton
    Friend WithEvents rbMoneyOrder As RadioButton
    Friend WithEvents rbTreasuryWarrant As RadioButton
    Friend WithEvents rbCheck As RadioButton
    Friend WithEvents pnl_ItemList As Panel
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents txtVendor As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtAgency As TextBox
    Friend WithEvents Panel11 As Panel
    Friend WithEvents Panel12 As Panel
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtWords As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel13 As Panel
    Friend WithEvents Panel14 As Panel
    Friend WithEvents Panel17 As Panel
    Friend WithEvents Panel16 As Panel
    Friend WithEvents Panel15 As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents Panel18 As Panel
    Friend WithEvents Panel21 As Panel
    Friend WithEvents Panel20 As Panel
    Friend WithEvents Panel19 As Panel
    Friend WithEvents txtDraweeBank As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents dtpCheckDate As DateTimePicker
    Friend WithEvents txtNumber As TextBox
    Friend WithEvents btnIndividual As Button
    Friend WithEvents cbxFunds As ComboBox
    Friend WithEvents Panel23 As Panel
    Friend WithEvents dtpInvoiceDate As DateTimePicker
    Friend WithEvents Label11 As Label
    Friend WithEvents Panel22 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents contextMenuDGV As ContextMenuStrip
    Friend WithEvents menuAdd As ToolStripMenuItem
    Friend WithEvents menuDelete As ToolStripMenuItem
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents lblCollectingOfficer As Label
    Friend WithEvents lblInvoiceNumber As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents dtpMoneyOrder As DateTimePicker
    Friend WithEvents lblStat As Label
    Friend WithEvents btnAttachment As Button
End Class
