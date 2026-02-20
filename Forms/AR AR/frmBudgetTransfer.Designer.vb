<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmBudgetTransfer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBudgetTransfer))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.contextMenuDGV = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.menuAdd = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuDelete = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel2 = New System.Windows.Forms.Panel()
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
        Me.btnPrint = New System.Windows.Forms.ToolStripButton()
        Me.btnReject = New System.Windows.Forms.ToolStripButton()
        Me.btnApprove = New System.Windows.Forms.ToolStripButton()
        Me.Panel35 = New System.Windows.Forms.Panel()
        Me.AxAcroPDF2 = New AxAcroPDFLib.AxAcroPDF()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Panel33 = New System.Windows.Forms.Panel()
        Me.dgvAttachment = New System.Windows.Forms.DataGridView()
        Me.Panel34 = New System.Windows.Forms.Panel()
        Me.ToolStrip2 = New System.Windows.Forms.ToolStrip()
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton()
        Me.btnRemoveFile = New System.Windows.Forms.ToolStripButton()
        Me.btnDownloadFile = New System.Windows.Forms.ToolStripButton()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Panel32 = New System.Windows.Forms.Panel()
        Me.gbList = New System.Windows.Forms.GroupBox()
        Me.dgList = New System.Windows.Forms.DataGridView()
        Me.pnlAdd = New System.Windows.Forms.Panel()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.pnlJobDetails = New System.Windows.Forms.Panel()
        Me.dgBudget = New System.Windows.Forms.DataGridView()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Label44 = New System.Windows.Forms.Label()
        Me.cbxChartofAccountsFilter = New System.Windows.Forms.ComboBox()
        Me.Label43 = New System.Windows.Forms.Label()
        Me.cbxSubDepartmentFilter = New System.Windows.Forms.ComboBox()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.cbxDepartmentFilter = New System.Windows.Forms.ComboBox()
        Me.searchPanel = New System.Windows.Forms.Panel()
        Me.txtBudgetSearch = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.lblInvoiceNumber1 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtAppropriation1 = New System.Windows.Forms.TextBox()
        Me.txtAllotment1 = New System.Windows.Forms.TextBox()
        Me.txtAllotmentBalance1 = New System.Windows.Forms.TextBox()
        Me.txtProject1 = New System.Windows.Forms.TextBox()
        Me.txtFund1 = New System.Windows.Forms.TextBox()
        Me.txtChartOfAccounts1 = New System.Windows.Forms.TextBox()
        Me.txtSubDepartment1 = New System.Windows.Forms.TextBox()
        Me.txtAmount1 = New System.Windows.Forms.TextBox()
        Me.txtAppropriationBalance1 = New System.Windows.Forms.TextBox()
        Me.txtDepartment1 = New System.Windows.Forms.TextBox()
        Me.txtRemarks1 = New System.Windows.Forms.TextBox()
        Me.txtFiscalYear1 = New System.Windows.Forms.TextBox()
        Me.txtBudgetName1 = New System.Windows.Forms.TextBox()
        Me.lblInvoiceNumber = New System.Windows.Forms.Label()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblInvoiceNumber2 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.txtAppropriation2 = New System.Windows.Forms.TextBox()
        Me.txtAllotment2 = New System.Windows.Forms.TextBox()
        Me.txtAllotmentBalance2 = New System.Windows.Forms.TextBox()
        Me.txtProject2 = New System.Windows.Forms.TextBox()
        Me.txtFund2 = New System.Windows.Forms.TextBox()
        Me.txtChartOfAccounts2 = New System.Windows.Forms.TextBox()
        Me.txtSubDepartment2 = New System.Windows.Forms.TextBox()
        Me.txtAmount2 = New System.Windows.Forms.TextBox()
        Me.txtAppropriationBalance2 = New System.Windows.Forms.TextBox()
        Me.txtDepartment2 = New System.Windows.Forms.TextBox()
        Me.txtRemarks2 = New System.Windows.Forms.TextBox()
        Me.txtFiscalYear2 = New System.Windows.Forms.TextBox()
        Me.txtBudgetName2 = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.contextMenuDGV.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.Panel35.SuspendLayout()
        CType(Me.AxAcroPDF2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel33.SuspendLayout()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel34.SuspendLayout()
        Me.ToolStrip2.SuspendLayout()
        Me.Panel32.SuspendLayout()
        Me.gbList.SuspendLayout()
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAdd.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.pnlJobDetails.SuspendLayout()
        CType(Me.dgBudget, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        Me.searchPanel.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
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
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.tsDescription)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1399, 25)
        Me.Panel2.TabIndex = 0
        '
        'tsDescription
        '
        Me.tsDescription.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.ToolStripSeparator1, Me.btnEdit, Me.btnDelete, Me.ToolStripSeparator4, Me.btnSave, Me.ToolStripSeparator2, Me.btnCancel, Me.ToolStripSeparator3, Me.btnClose, Me.btnPrint, Me.btnReject, Me.btnApprove})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(1399, 27)
        Me.tsDescription.TabIndex = 7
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
        'btnPrint
        '
        Me.btnPrint.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnPrint.Image = CType(resources.GetObject("btnPrint.Image"), System.Drawing.Image)
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(74, 24)
        Me.btnPrint.Text = "PRINT"
        '
        'btnReject
        '
        Me.btnReject.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnReject.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReject.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnReject.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.vecteezy_cross_check_mark_icon_button_and_no_or_wrong_symbol_on_22377715
        Me.btnReject.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnReject.Name = "btnReject"
        Me.btnReject.Size = New System.Drawing.Size(74, 24)
        Me.btnReject.Text = "Reject"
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
        Me.btnApprove.Text = "Approve"
        '
        'Panel35
        '
        Me.Panel35.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel35.Controls.Add(Me.AxAcroPDF2)
        Me.Panel35.Controls.Add(Me.PictureBox1)
        Me.Panel35.Location = New System.Drawing.Point(1389, 532)
        Me.Panel35.Name = "Panel35"
        Me.Panel35.Size = New System.Drawing.Size(10, 10)
        Me.Panel35.TabIndex = 3
        '
        'AxAcroPDF2
        '
        Me.AxAcroPDF2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.AxAcroPDF2.Enabled = True
        Me.AxAcroPDF2.Location = New System.Drawing.Point(85, 40)
        Me.AxAcroPDF2.Name = "AxAcroPDF2"
        Me.AxAcroPDF2.OcxState = CType(resources.GetObject("AxAcroPDF2.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxAcroPDF2.Size = New System.Drawing.Size(552, 310)
        Me.AxAcroPDF2.TabIndex = 43
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(101, 40)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(10, 10)
        Me.PictureBox1.TabIndex = 44
        Me.PictureBox1.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.AutoSize = True
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.Panel35)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1399, 634)
        Me.Panel1.TabIndex = 3
        '
        'Panel4
        '
        Me.Panel4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel4.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.Panel4.Controls.Add(Me.Panel33)
        Me.Panel4.Controls.Add(Me.Panel32)
        Me.Panel4.Location = New System.Drawing.Point(838, 25)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(561, 609)
        Me.Panel4.TabIndex = 2
        '
        'Panel33
        '
        Me.Panel33.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel33.Controls.Add(Me.dgvAttachment)
        Me.Panel33.Controls.Add(Me.Panel34)
        Me.Panel33.Location = New System.Drawing.Point(0, 507)
        Me.Panel33.Name = "Panel33"
        Me.Panel33.Size = New System.Drawing.Size(560, 102)
        Me.Panel33.TabIndex = 1
        '
        'dgvAttachment
        '
        Me.dgvAttachment.AllowUserToAddRows = False
        Me.dgvAttachment.AllowUserToDeleteRows = False
        Me.dgvAttachment.AllowUserToOrderColumns = True
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray
        Me.dgvAttachment.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvAttachment.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvAttachment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvAttachment.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvAttachment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAttachment.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.Desktop
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvAttachment.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvAttachment.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvAttachment.Location = New System.Drawing.Point(0, 34)
        Me.dgvAttachment.Name = "dgvAttachment"
        Me.dgvAttachment.ReadOnly = True
        Me.dgvAttachment.RowHeadersVisible = False
        Me.dgvAttachment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvAttachment.Size = New System.Drawing.Size(559, 68)
        Me.dgvAttachment.TabIndex = 17
        '
        'Panel34
        '
        Me.Panel34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel34.Controls.Add(Me.ToolStrip2)
        Me.Panel34.Controls.Add(Me.Label20)
        Me.Panel34.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel34.Location = New System.Drawing.Point(0, 0)
        Me.Panel34.Name = "Panel34"
        Me.Panel34.Size = New System.Drawing.Size(560, 36)
        Me.Panel34.TabIndex = 0
        '
        'ToolStrip2
        '
        Me.ToolStrip2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip2.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripButton1, Me.btnRemoveFile, Me.btnDownloadFile})
        Me.ToolStrip2.Location = New System.Drawing.Point(104, 0)
        Me.ToolStrip2.Name = "ToolStrip2"
        Me.ToolStrip2.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.ToolStrip2.Size = New System.Drawing.Size(454, 34)
        Me.ToolStrip2.TabIndex = 10
        Me.ToolStrip2.Text = "ToolStrip2"
        '
        'ToolStripButton1
        '
        Me.ToolStripButton1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ToolStripButton1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripButton1.Image = CType(resources.GetObject("ToolStripButton1.Image"), System.Drawing.Image)
        Me.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New System.Drawing.Size(103, 31)
        Me.ToolStripButton1.Text = "Attach File"
        '
        'btnRemoveFile
        '
        Me.btnRemoveFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveFile.Image = CType(resources.GetObject("btnRemoveFile.Image"), System.Drawing.Image)
        Me.btnRemoveFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnRemoveFile.Name = "btnRemoveFile"
        Me.btnRemoveFile.Size = New System.Drawing.Size(89, 31)
        Me.btnRemoveFile.Text = "RE&MOVE"
        '
        'btnDownloadFile
        '
        Me.btnDownloadFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDownloadFile.Image = CType(resources.GetObject("btnDownloadFile.Image"), System.Drawing.Image)
        Me.btnDownloadFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDownloadFile.Name = "btnDownloadFile"
        Me.btnDownloadFile.Size = New System.Drawing.Size(117, 31)
        Me.btnDownloadFile.Text = "DOWN&LOAD"
        '
        'Label20
        '
        Me.Label20.Dock = System.Windows.Forms.DockStyle.Left
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(0, 0)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(104, 34)
        Me.Label20.TabIndex = 0
        Me.Label20.Text = "Attachment List"
        Me.Label20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel32
        '
        Me.Panel32.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel32.AutoScroll = True
        Me.Panel32.Controls.Add(Me.gbList)
        Me.Panel32.Location = New System.Drawing.Point(0, 0)
        Me.Panel32.Name = "Panel32"
        Me.Panel32.Size = New System.Drawing.Size(560, 530)
        Me.Panel32.TabIndex = 0
        '
        'gbList
        '
        Me.gbList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbList.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.gbList.Controls.Add(Me.dgList)
        Me.gbList.Controls.Add(Me.pnlAdd)
        Me.gbList.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.gbList.Location = New System.Drawing.Point(0, 0)
        Me.gbList.Name = "gbList"
        Me.gbList.Size = New System.Drawing.Size(560, 530)
        Me.gbList.TabIndex = 10
        Me.gbList.TabStop = False
        Me.gbList.Text = "List"
        '
        'dgList
        '
        Me.dgList.AllowUserToAddRows = False
        Me.dgList.AllowUserToDeleteRows = False
        Me.dgList.AllowUserToOrderColumns = True
        Me.dgList.AllowUserToResizeRows = False
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray
        Me.dgList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgList.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgList.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ButtonFace
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgList.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgList.GridColor = System.Drawing.Color.Gainsboro
        Me.dgList.Location = New System.Drawing.Point(3, 61)
        Me.dgList.Name = "dgList"
        Me.dgList.ReadOnly = True
        Me.dgList.RowHeadersVisible = False
        Me.dgList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgList.Size = New System.Drawing.Size(554, 463)
        Me.dgList.TabIndex = 16
        '
        'pnlAdd
        '
        Me.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAdd.Controls.Add(Me.Label37)
        Me.pnlAdd.Controls.Add(Me.btnSearch)
        Me.pnlAdd.Controls.Add(Me.txtSearch)
        Me.pnlAdd.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlAdd.Location = New System.Drawing.Point(3, 16)
        Me.pnlAdd.Name = "pnlAdd"
        Me.pnlAdd.Size = New System.Drawing.Size(554, 45)
        Me.pnlAdd.TabIndex = 15
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label37.Location = New System.Drawing.Point(7, 15)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(47, 13)
        Me.Label37.TabIndex = 4
        Me.Label37.Text = "Search :"
        '
        'btnSearch
        '
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(291, 10)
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
        Me.txtSearch.Size = New System.Drawing.Size(225, 20)
        Me.txtSearch.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.AutoSize = True
        Me.Panel3.Controls.Add(Me.Panel6)
        Me.Panel3.Location = New System.Drawing.Point(0, 25)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1399, 609)
        Me.Panel3.TabIndex = 1
        '
        'Panel6
        '
        Me.Panel6.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.Panel6.Controls.Add(Me.Panel5)
        Me.Panel6.Controls.Add(Me.Panel7)
        Me.Panel6.Controls.Add(Me.searchPanel)
        Me.Panel6.Controls.Add(Me.TabControl1)
        Me.Panel6.Controls.Add(Me.Label13)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(835, 609)
        Me.Panel6.TabIndex = 37
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.GroupBox1)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(0, 353)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(835, 256)
        Me.Panel5.TabIndex = 62
        '
        'GroupBox1
        '
        Me.GroupBox1.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.GroupBox1.Controls.Add(Me.pnlJobDetails)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(835, 256)
        Me.GroupBox1.TabIndex = 26
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Budget List"
        '
        'pnlJobDetails
        '
        Me.pnlJobDetails.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlJobDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlJobDetails.Controls.Add(Me.dgBudget)
        Me.pnlJobDetails.Location = New System.Drawing.Point(3, 16)
        Me.pnlJobDetails.Name = "pnlJobDetails"
        Me.pnlJobDetails.Size = New System.Drawing.Size(829, 237)
        Me.pnlJobDetails.TabIndex = 4
        '
        'dgBudget
        '
        Me.dgBudget.AllowUserToAddRows = False
        Me.dgBudget.AllowUserToDeleteRows = False
        Me.dgBudget.AllowUserToOrderColumns = True
        Me.dgBudget.AllowUserToResizeRows = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.LightGray
        Me.dgBudget.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgBudget.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgBudget.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgBudget.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgBudget.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgBudget.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ButtonFace
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgBudget.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgBudget.GridColor = System.Drawing.Color.Gainsboro
        Me.dgBudget.Location = New System.Drawing.Point(0, 0)
        Me.dgBudget.Name = "dgBudget"
        Me.dgBudget.ReadOnly = True
        Me.dgBudget.RowHeadersVisible = False
        Me.dgBudget.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgBudget.Size = New System.Drawing.Size(827, 236)
        Me.dgBudget.TabIndex = 3
        '
        'Panel7
        '
        Me.Panel7.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.Panel7.Controls.Add(Me.Label44)
        Me.Panel7.Controls.Add(Me.cbxChartofAccountsFilter)
        Me.Panel7.Controls.Add(Me.Label43)
        Me.Panel7.Controls.Add(Me.cbxSubDepartmentFilter)
        Me.Panel7.Controls.Add(Me.Label42)
        Me.Panel7.Controls.Add(Me.cbxDepartmentFilter)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel7.Location = New System.Drawing.Point(0, 323)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(835, 30)
        Me.Panel7.TabIndex = 61
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.BackColor = System.Drawing.Color.Transparent
        Me.Label44.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label44.Location = New System.Drawing.Point(516, 9)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(92, 13)
        Me.Label44.TabIndex = 84
        Me.Label44.Text = "Chart of Accounts"
        '
        'cbxChartofAccountsFilter
        '
        Me.cbxChartofAccountsFilter.FormattingEnabled = True
        Me.cbxChartofAccountsFilter.Location = New System.Drawing.Point(614, 5)
        Me.cbxChartofAccountsFilter.Name = "cbxChartofAccountsFilter"
        Me.cbxChartofAccountsFilter.Size = New System.Drawing.Size(123, 21)
        Me.cbxChartofAccountsFilter.TabIndex = 83
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.BackColor = System.Drawing.Color.Transparent
        Me.Label43.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label43.Location = New System.Drawing.Point(297, 9)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(84, 13)
        Me.Label43.TabIndex = 82
        Me.Label43.Text = "Sub Department"
        '
        'cbxSubDepartmentFilter
        '
        Me.cbxSubDepartmentFilter.FormattingEnabled = True
        Me.cbxSubDepartmentFilter.Location = New System.Drawing.Point(387, 5)
        Me.cbxSubDepartmentFilter.Name = "cbxSubDepartmentFilter"
        Me.cbxSubDepartmentFilter.Size = New System.Drawing.Size(114, 21)
        Me.cbxSubDepartmentFilter.TabIndex = 81
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.BackColor = System.Drawing.Color.Transparent
        Me.Label42.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label42.Location = New System.Drawing.Point(97, 9)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(62, 13)
        Me.Label42.TabIndex = 80
        Me.Label42.Text = "Department"
        '
        'cbxDepartmentFilter
        '
        Me.cbxDepartmentFilter.FormattingEnabled = True
        Me.cbxDepartmentFilter.Location = New System.Drawing.Point(165, 5)
        Me.cbxDepartmentFilter.Name = "cbxDepartmentFilter"
        Me.cbxDepartmentFilter.Size = New System.Drawing.Size(121, 21)
        Me.cbxDepartmentFilter.TabIndex = 79
        '
        'searchPanel
        '
        Me.searchPanel.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.searchPanel.Controls.Add(Me.txtBudgetSearch)
        Me.searchPanel.Controls.Add(Me.Label1)
        Me.searchPanel.Controls.Add(Me.Button1)
        Me.searchPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.searchPanel.Location = New System.Drawing.Point(0, 293)
        Me.searchPanel.Name = "searchPanel"
        Me.searchPanel.Size = New System.Drawing.Size(835, 30)
        Me.searchPanel.TabIndex = 29
        '
        'txtBudgetSearch
        '
        Me.txtBudgetSearch.Location = New System.Drawing.Point(64, 3)
        Me.txtBudgetSearch.Name = "txtBudgetSearch"
        Me.txtBudgetSearch.Size = New System.Drawing.Size(328, 20)
        Me.txtBudgetSearch.TabIndex = 15
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label1.Location = New System.Drawing.Point(11, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 17
        Me.Label1.Text = "Search :"
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(393, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(37, 23)
        Me.Button1.TabIndex = 16
        Me.Button1.Text = ". . ."
        Me.Button1.UseVisualStyleBackColor = True
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.TabControl1.Location = New System.Drawing.Point(0, 40)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(835, 253)
        Me.TabControl1.TabIndex = 60
        '
        'TabPage1
        '
        Me.TabPage1.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.TabPage1.Controls.Add(Me.Label17)
        Me.TabPage1.Controls.Add(Me.lblInvoiceNumber1)
        Me.TabPage1.Controls.Add(Me.Label9)
        Me.TabPage1.Controls.Add(Me.Label10)
        Me.TabPage1.Controls.Add(Me.Label11)
        Me.TabPage1.Controls.Add(Me.Label12)
        Me.TabPage1.Controls.Add(Me.Label14)
        Me.TabPage1.Controls.Add(Me.Label15)
        Me.TabPage1.Controls.Add(Me.Label8)
        Me.TabPage1.Controls.Add(Me.Label7)
        Me.TabPage1.Controls.Add(Me.Label6)
        Me.TabPage1.Controls.Add(Me.Label5)
        Me.TabPage1.Controls.Add(Me.Label4)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Controls.Add(Me.Label16)
        Me.TabPage1.Controls.Add(Me.txtAppropriation1)
        Me.TabPage1.Controls.Add(Me.txtAllotment1)
        Me.TabPage1.Controls.Add(Me.txtAllotmentBalance1)
        Me.TabPage1.Controls.Add(Me.txtProject1)
        Me.TabPage1.Controls.Add(Me.txtFund1)
        Me.TabPage1.Controls.Add(Me.txtChartOfAccounts1)
        Me.TabPage1.Controls.Add(Me.txtSubDepartment1)
        Me.TabPage1.Controls.Add(Me.txtAmount1)
        Me.TabPage1.Controls.Add(Me.txtAppropriationBalance1)
        Me.TabPage1.Controls.Add(Me.txtDepartment1)
        Me.TabPage1.Controls.Add(Me.txtRemarks1)
        Me.TabPage1.Controls.Add(Me.txtFiscalYear1)
        Me.TabPage1.Controls.Add(Me.txtBudgetName1)
        Me.TabPage1.Controls.Add(Me.lblInvoiceNumber)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(827, 227)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Account Source"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'Label17
        '
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label17.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Label17.Location = New System.Drawing.Point(6, 3)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(109, 27)
        Me.Label17.TabIndex = 88
        Me.Label17.Text = "Source :"
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblInvoiceNumber1
        '
        Me.lblInvoiceNumber1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInvoiceNumber1.ForeColor = System.Drawing.SystemColors.Control
        Me.lblInvoiceNumber1.Location = New System.Drawing.Point(330, 3)
        Me.lblInvoiceNumber1.Name = "lblInvoiceNumber1"
        Me.lblInvoiceNumber1.Size = New System.Drawing.Size(209, 27)
        Me.lblInvoiceNumber1.TabIndex = 86
        Me.lblInvoiceNumber1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label9.Location = New System.Drawing.Point(331, 192)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(52, 13)
        Me.Label9.TabIndex = 85
        Me.Label9.Text = "Balance :"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label10.Location = New System.Drawing.Point(277, 167)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(106, 13)
        Me.Label10.TabIndex = 84
        Me.Label10.Text = "Released Allotments:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label11.Location = New System.Drawing.Point(331, 140)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(52, 13)
        Me.Label11.TabIndex = 83
        Me.Label11.Text = "Balance :"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label12.Location = New System.Drawing.Point(308, 114)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(75, 13)
        Me.Label12.TabIndex = 82
        Me.Label12.Text = "Appropriation :"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label14.Location = New System.Drawing.Point(328, 62)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(55, 13)
        Me.Label14.TabIndex = 81
        Me.Label14.Text = "Remarks :"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label15.Location = New System.Drawing.Point(331, 36)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(52, 13)
        Me.Label15.TabIndex = 80
        Me.Label15.Text = "Transfer :"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label8.Location = New System.Drawing.Point(69, 192)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(46, 13)
        Me.Label8.TabIndex = 79
        Me.Label8.Text = "Project :"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label7.Location = New System.Drawing.Point(78, 167)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(37, 13)
        Me.Label7.TabIndex = 78
        Me.Label7.Text = "Fund :"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label6.Location = New System.Drawing.Point(17, 140)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(98, 13)
        Me.Label6.TabIndex = 77
        Me.Label6.Text = "Chart of Accounts :"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label5.Location = New System.Drawing.Point(28, 114)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(87, 13)
        Me.Label5.TabIndex = 76
        Me.Label5.Text = "SubDepartment :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label4.Location = New System.Drawing.Point(47, 88)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(68, 13)
        Me.Label4.TabIndex = 75
        Me.Label4.Text = "Department :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label3.Location = New System.Drawing.Point(50, 62)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 13)
        Me.Label3.TabIndex = 74
        Me.Label3.Text = "Fiscal Year :"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label16.Location = New System.Drawing.Point(37, 36)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(78, 13)
        Me.Label16.TabIndex = 73
        Me.Label16.Text = "Budget Name :"
        '
        'txtAppropriation1
        '
        Me.txtAppropriation1.Enabled = False
        Me.txtAppropriation1.Location = New System.Drawing.Point(389, 111)
        Me.txtAppropriation1.Name = "txtAppropriation1"
        Me.txtAppropriation1.Size = New System.Drawing.Size(150, 20)
        Me.txtAppropriation1.TabIndex = 72
        '
        'txtAllotment1
        '
        Me.txtAllotment1.Enabled = False
        Me.txtAllotment1.Location = New System.Drawing.Point(389, 164)
        Me.txtAllotment1.Name = "txtAllotment1"
        Me.txtAllotment1.Size = New System.Drawing.Size(150, 20)
        Me.txtAllotment1.TabIndex = 71
        '
        'txtAllotmentBalance1
        '
        Me.txtAllotmentBalance1.Enabled = False
        Me.txtAllotmentBalance1.Location = New System.Drawing.Point(389, 189)
        Me.txtAllotmentBalance1.Name = "txtAllotmentBalance1"
        Me.txtAllotmentBalance1.Size = New System.Drawing.Size(150, 20)
        Me.txtAllotmentBalance1.TabIndex = 70
        '
        'txtProject1
        '
        Me.txtProject1.Enabled = False
        Me.txtProject1.Location = New System.Drawing.Point(121, 189)
        Me.txtProject1.Name = "txtProject1"
        Me.txtProject1.Size = New System.Drawing.Size(150, 20)
        Me.txtProject1.TabIndex = 69
        '
        'txtFund1
        '
        Me.txtFund1.Enabled = False
        Me.txtFund1.Location = New System.Drawing.Point(121, 163)
        Me.txtFund1.Name = "txtFund1"
        Me.txtFund1.Size = New System.Drawing.Size(150, 20)
        Me.txtFund1.TabIndex = 68
        '
        'txtChartOfAccounts1
        '
        Me.txtChartOfAccounts1.Enabled = False
        Me.txtChartOfAccounts1.Location = New System.Drawing.Point(121, 137)
        Me.txtChartOfAccounts1.Name = "txtChartOfAccounts1"
        Me.txtChartOfAccounts1.Size = New System.Drawing.Size(150, 20)
        Me.txtChartOfAccounts1.TabIndex = 66
        '
        'txtSubDepartment1
        '
        Me.txtSubDepartment1.Enabled = False
        Me.txtSubDepartment1.Location = New System.Drawing.Point(121, 111)
        Me.txtSubDepartment1.Name = "txtSubDepartment1"
        Me.txtSubDepartment1.Size = New System.Drawing.Size(150, 20)
        Me.txtSubDepartment1.TabIndex = 67
        '
        'txtAmount1
        '
        Me.txtAmount1.Location = New System.Drawing.Point(389, 33)
        Me.txtAmount1.Name = "txtAmount1"
        Me.txtAmount1.Size = New System.Drawing.Size(150, 20)
        Me.txtAmount1.TabIndex = 62
        '
        'txtAppropriationBalance1
        '
        Me.txtAppropriationBalance1.Enabled = False
        Me.txtAppropriationBalance1.Location = New System.Drawing.Point(389, 137)
        Me.txtAppropriationBalance1.Name = "txtAppropriationBalance1"
        Me.txtAppropriationBalance1.Size = New System.Drawing.Size(150, 20)
        Me.txtAppropriationBalance1.TabIndex = 60
        '
        'txtDepartment1
        '
        Me.txtDepartment1.Enabled = False
        Me.txtDepartment1.Location = New System.Drawing.Point(121, 85)
        Me.txtDepartment1.Name = "txtDepartment1"
        Me.txtDepartment1.Size = New System.Drawing.Size(150, 20)
        Me.txtDepartment1.TabIndex = 65
        '
        'txtRemarks1
        '
        Me.txtRemarks1.Location = New System.Drawing.Point(389, 59)
        Me.txtRemarks1.Multiline = True
        Me.txtRemarks1.Name = "txtRemarks1"
        Me.txtRemarks1.Size = New System.Drawing.Size(150, 46)
        Me.txtRemarks1.TabIndex = 64
        '
        'txtFiscalYear1
        '
        Me.txtFiscalYear1.Enabled = False
        Me.txtFiscalYear1.Location = New System.Drawing.Point(121, 59)
        Me.txtFiscalYear1.Name = "txtFiscalYear1"
        Me.txtFiscalYear1.Size = New System.Drawing.Size(150, 20)
        Me.txtFiscalYear1.TabIndex = 61
        '
        'txtBudgetName1
        '
        Me.txtBudgetName1.Enabled = False
        Me.txtBudgetName1.Location = New System.Drawing.Point(121, 33)
        Me.txtBudgetName1.Name = "txtBudgetName1"
        Me.txtBudgetName1.Size = New System.Drawing.Size(150, 20)
        Me.txtBudgetName1.TabIndex = 63
        '
        'lblInvoiceNumber
        '
        Me.lblInvoiceNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInvoiceNumber.Location = New System.Drawing.Point(342, 3)
        Me.lblInvoiceNumber.Name = "lblInvoiceNumber"
        Me.lblInvoiceNumber.Size = New System.Drawing.Size(209, 27)
        Me.lblInvoiceNumber.TabIndex = 59
        Me.lblInvoiceNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TabPage2
        '
        Me.TabPage2.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.TabPage2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.TabPage2.Controls.Add(Me.Label2)
        Me.TabPage2.Controls.Add(Me.lblInvoiceNumber2)
        Me.TabPage2.Controls.Add(Me.Label18)
        Me.TabPage2.Controls.Add(Me.Label19)
        Me.TabPage2.Controls.Add(Me.Label21)
        Me.TabPage2.Controls.Add(Me.Label22)
        Me.TabPage2.Controls.Add(Me.Label23)
        Me.TabPage2.Controls.Add(Me.Label24)
        Me.TabPage2.Controls.Add(Me.Label25)
        Me.TabPage2.Controls.Add(Me.Label26)
        Me.TabPage2.Controls.Add(Me.Label27)
        Me.TabPage2.Controls.Add(Me.Label28)
        Me.TabPage2.Controls.Add(Me.Label29)
        Me.TabPage2.Controls.Add(Me.Label30)
        Me.TabPage2.Controls.Add(Me.Label31)
        Me.TabPage2.Controls.Add(Me.txtAppropriation2)
        Me.TabPage2.Controls.Add(Me.txtAllotment2)
        Me.TabPage2.Controls.Add(Me.txtAllotmentBalance2)
        Me.TabPage2.Controls.Add(Me.txtProject2)
        Me.TabPage2.Controls.Add(Me.txtFund2)
        Me.TabPage2.Controls.Add(Me.txtChartOfAccounts2)
        Me.TabPage2.Controls.Add(Me.txtSubDepartment2)
        Me.TabPage2.Controls.Add(Me.txtAmount2)
        Me.TabPage2.Controls.Add(Me.txtAppropriationBalance2)
        Me.TabPage2.Controls.Add(Me.txtDepartment2)
        Me.TabPage2.Controls.Add(Me.txtRemarks2)
        Me.TabPage2.Controls.Add(Me.txtFiscalYear2)
        Me.TabPage2.Controls.Add(Me.txtBudgetName2)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(827, 227)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Account Target"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label2.Location = New System.Drawing.Point(6, 3)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(109, 27)
        Me.Label2.TabIndex = 87
        Me.Label2.Text = "Target :"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblInvoiceNumber2
        '
        Me.lblInvoiceNumber2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInvoiceNumber2.ForeColor = System.Drawing.SystemColors.Control
        Me.lblInvoiceNumber2.Location = New System.Drawing.Point(330, 3)
        Me.lblInvoiceNumber2.Name = "lblInvoiceNumber2"
        Me.lblInvoiceNumber2.Size = New System.Drawing.Size(209, 27)
        Me.lblInvoiceNumber2.TabIndex = 86
        Me.lblInvoiceNumber2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label18.Location = New System.Drawing.Point(331, 192)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(52, 13)
        Me.Label18.TabIndex = 85
        Me.Label18.Text = "Balance :"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label19.Location = New System.Drawing.Point(277, 167)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(106, 13)
        Me.Label19.TabIndex = 84
        Me.Label19.Text = "Released Allotments:"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label21.Location = New System.Drawing.Point(331, 140)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(52, 13)
        Me.Label21.TabIndex = 83
        Me.Label21.Text = "Balance :"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label22.Location = New System.Drawing.Point(308, 114)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(75, 13)
        Me.Label22.TabIndex = 82
        Me.Label22.Text = "Appropriation :"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label23.Location = New System.Drawing.Point(328, 62)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(55, 13)
        Me.Label23.TabIndex = 81
        Me.Label23.Text = "Remarks :"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label24.Location = New System.Drawing.Point(331, 36)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(52, 13)
        Me.Label24.TabIndex = 80
        Me.Label24.Text = "Transfer :"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label25.Location = New System.Drawing.Point(69, 192)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(46, 13)
        Me.Label25.TabIndex = 79
        Me.Label25.Text = "Project :"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label26.Location = New System.Drawing.Point(78, 167)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(37, 13)
        Me.Label26.TabIndex = 78
        Me.Label26.Text = "Fund :"
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label27.Location = New System.Drawing.Point(17, 140)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(98, 13)
        Me.Label27.TabIndex = 77
        Me.Label27.Text = "Chart of Accounts :"
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label28.Location = New System.Drawing.Point(28, 114)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(87, 13)
        Me.Label28.TabIndex = 76
        Me.Label28.Text = "SubDepartment :"
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label29.Location = New System.Drawing.Point(47, 88)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(68, 13)
        Me.Label29.TabIndex = 75
        Me.Label29.Text = "Department :"
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label30.Location = New System.Drawing.Point(50, 62)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(65, 13)
        Me.Label30.TabIndex = 74
        Me.Label30.Text = "Fiscal Year :"
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label31.Location = New System.Drawing.Point(37, 36)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(78, 13)
        Me.Label31.TabIndex = 73
        Me.Label31.Text = "Budget Name :"
        '
        'txtAppropriation2
        '
        Me.txtAppropriation2.Enabled = False
        Me.txtAppropriation2.Location = New System.Drawing.Point(389, 111)
        Me.txtAppropriation2.Name = "txtAppropriation2"
        Me.txtAppropriation2.Size = New System.Drawing.Size(150, 20)
        Me.txtAppropriation2.TabIndex = 72
        '
        'txtAllotment2
        '
        Me.txtAllotment2.Enabled = False
        Me.txtAllotment2.Location = New System.Drawing.Point(389, 164)
        Me.txtAllotment2.Name = "txtAllotment2"
        Me.txtAllotment2.Size = New System.Drawing.Size(150, 20)
        Me.txtAllotment2.TabIndex = 71
        '
        'txtAllotmentBalance2
        '
        Me.txtAllotmentBalance2.Enabled = False
        Me.txtAllotmentBalance2.Location = New System.Drawing.Point(389, 189)
        Me.txtAllotmentBalance2.Name = "txtAllotmentBalance2"
        Me.txtAllotmentBalance2.Size = New System.Drawing.Size(150, 20)
        Me.txtAllotmentBalance2.TabIndex = 70
        '
        'txtProject2
        '
        Me.txtProject2.Enabled = False
        Me.txtProject2.Location = New System.Drawing.Point(121, 189)
        Me.txtProject2.Name = "txtProject2"
        Me.txtProject2.Size = New System.Drawing.Size(150, 20)
        Me.txtProject2.TabIndex = 69
        '
        'txtFund2
        '
        Me.txtFund2.Enabled = False
        Me.txtFund2.Location = New System.Drawing.Point(121, 163)
        Me.txtFund2.Name = "txtFund2"
        Me.txtFund2.Size = New System.Drawing.Size(150, 20)
        Me.txtFund2.TabIndex = 68
        '
        'txtChartOfAccounts2
        '
        Me.txtChartOfAccounts2.Enabled = False
        Me.txtChartOfAccounts2.Location = New System.Drawing.Point(121, 137)
        Me.txtChartOfAccounts2.Name = "txtChartOfAccounts2"
        Me.txtChartOfAccounts2.Size = New System.Drawing.Size(150, 20)
        Me.txtChartOfAccounts2.TabIndex = 66
        '
        'txtSubDepartment2
        '
        Me.txtSubDepartment2.Enabled = False
        Me.txtSubDepartment2.Location = New System.Drawing.Point(121, 111)
        Me.txtSubDepartment2.Name = "txtSubDepartment2"
        Me.txtSubDepartment2.Size = New System.Drawing.Size(150, 20)
        Me.txtSubDepartment2.TabIndex = 67
        '
        'txtAmount2
        '
        Me.txtAmount2.Location = New System.Drawing.Point(389, 33)
        Me.txtAmount2.Name = "txtAmount2"
        Me.txtAmount2.Size = New System.Drawing.Size(150, 20)
        Me.txtAmount2.TabIndex = 62
        '
        'txtAppropriationBalance2
        '
        Me.txtAppropriationBalance2.Enabled = False
        Me.txtAppropriationBalance2.Location = New System.Drawing.Point(389, 137)
        Me.txtAppropriationBalance2.Name = "txtAppropriationBalance2"
        Me.txtAppropriationBalance2.Size = New System.Drawing.Size(150, 20)
        Me.txtAppropriationBalance2.TabIndex = 60
        '
        'txtDepartment2
        '
        Me.txtDepartment2.Enabled = False
        Me.txtDepartment2.Location = New System.Drawing.Point(121, 85)
        Me.txtDepartment2.Name = "txtDepartment2"
        Me.txtDepartment2.Size = New System.Drawing.Size(150, 20)
        Me.txtDepartment2.TabIndex = 65
        '
        'txtRemarks2
        '
        Me.txtRemarks2.Location = New System.Drawing.Point(389, 59)
        Me.txtRemarks2.Multiline = True
        Me.txtRemarks2.Name = "txtRemarks2"
        Me.txtRemarks2.Size = New System.Drawing.Size(150, 46)
        Me.txtRemarks2.TabIndex = 64
        '
        'txtFiscalYear2
        '
        Me.txtFiscalYear2.Enabled = False
        Me.txtFiscalYear2.Location = New System.Drawing.Point(121, 59)
        Me.txtFiscalYear2.Name = "txtFiscalYear2"
        Me.txtFiscalYear2.Size = New System.Drawing.Size(150, 20)
        Me.txtFiscalYear2.TabIndex = 61
        '
        'txtBudgetName2
        '
        Me.txtBudgetName2.Enabled = False
        Me.txtBudgetName2.Location = New System.Drawing.Point(121, 33)
        Me.txtBudgetName2.Name = "txtBudgetName2"
        Me.txtBudgetName2.Size = New System.Drawing.Size(150, 20)
        Me.txtBudgetName2.TabIndex = 63
        '
        'Label13
        '
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label13.Location = New System.Drawing.Point(0, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(835, 40)
        Me.Label13.TabIndex = 58
        Me.Label13.Text = "BUDGET TRANSFER REQUEST"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmBudgetTransfer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(1399, 634)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmBudgetTransfer"
        Me.Text = "Budget Transfer"
        Me.contextMenuDGV.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.Panel35.ResumeLayout(False)
        CType(Me.AxAcroPDF2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel33.ResumeLayout(False)
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel34.ResumeLayout(False)
        Me.Panel34.PerformLayout()
        Me.ToolStrip2.ResumeLayout(False)
        Me.ToolStrip2.PerformLayout()
        Me.Panel32.ResumeLayout(False)
        Me.gbList.ResumeLayout(False)
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAdd.ResumeLayout(False)
        Me.pnlAdd.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.pnlJobDetails.ResumeLayout(False)
        CType(Me.dgBudget, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.searchPanel.ResumeLayout(False)
        Me.searchPanel.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblInvoiceNumber As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents contextMenuDGV As ContextMenuStrip
    Friend WithEvents menuAdd As ToolStripMenuItem
    Friend WithEvents menuDelete As ToolStripMenuItem
    Friend WithEvents btnPrint As ToolStripButton
    Friend WithEvents btnClose As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents btnCancel As ToolStripButton
    Friend WithEvents btnSave As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents btnDelete As ToolStripButton
    Friend WithEvents btnEdit As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents btnAdd As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents Panel2 As Panel
    Friend WithEvents gbList As GroupBox
    Friend WithEvents dgList As DataGridView
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents Label37 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Panel32 As Panel
    Friend WithEvents Label20 As Label
    Friend WithEvents btnDownloadFile As ToolStripButton
    Friend WithEvents btnRemoveFile As ToolStripButton
    Friend WithEvents ToolStripButton1 As ToolStripButton
    Friend WithEvents dgvAttachment As DataGridView
    Friend WithEvents ToolStrip2 As ToolStrip
    Friend WithEvents Panel34 As Panel
    Friend WithEvents Panel33 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents AxAcroPDF2 As AxAcroPDFLib.AxAcroPDF
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel35 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents lblInvoiceNumber1 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents txtAppropriation1 As TextBox
    Friend WithEvents txtAllotment1 As TextBox
    Friend WithEvents txtAllotmentBalance1 As TextBox
    Friend WithEvents txtProject1 As TextBox
    Friend WithEvents txtFund1 As TextBox
    Friend WithEvents txtChartOfAccounts1 As TextBox
    Friend WithEvents txtSubDepartment1 As TextBox
    Friend WithEvents txtAmount1 As TextBox
    Friend WithEvents txtAppropriationBalance1 As TextBox
    Friend WithEvents txtDepartment1 As TextBox
    Friend WithEvents txtRemarks1 As TextBox
    Friend WithEvents txtFiscalYear1 As TextBox
    Friend WithEvents txtBudgetName1 As TextBox
    Friend WithEvents lblInvoiceNumber2 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents txtAppropriation2 As TextBox
    Friend WithEvents txtAllotment2 As TextBox
    Friend WithEvents txtAllotmentBalance2 As TextBox
    Friend WithEvents txtProject2 As TextBox
    Friend WithEvents txtFund2 As TextBox
    Friend WithEvents txtChartOfAccounts2 As TextBox
    Friend WithEvents txtSubDepartment2 As TextBox
    Friend WithEvents txtAmount2 As TextBox
    Friend WithEvents txtAppropriationBalance2 As TextBox
    Friend WithEvents txtDepartment2 As TextBox
    Friend WithEvents txtRemarks2 As TextBox
    Friend WithEvents txtFiscalYear2 As TextBox
    Friend WithEvents txtBudgetName2 As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnReject As ToolStripButton
    Friend WithEvents btnApprove As ToolStripButton
    Friend WithEvents searchPanel As Panel
    Friend WithEvents txtBudgetSearch As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel5 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents pnlJobDetails As Panel
    Friend WithEvents dgBudget As DataGridView
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Label44 As Label
    Friend WithEvents cbxChartofAccountsFilter As ComboBox
    Friend WithEvents Label43 As Label
    Friend WithEvents cbxSubDepartmentFilter As ComboBox
    Friend WithEvents Label42 As Label
    Friend WithEvents cbxDepartmentFilter As ComboBox
End Class