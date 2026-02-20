<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTravellingOrder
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTravellingOrder))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblTravelOrderNumber = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.contextMenuDGV = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.menuAdd = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuDelete = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnApprove = New System.Windows.Forms.ToolStripButton()
        Me.btnReject = New System.Windows.Forms.ToolStripButton()
        Me.btnPrint = New System.Windows.Forms.ToolStripButton()
        Me.btnClose = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnCancel = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnDelete = New System.Windows.Forms.ToolStripButton()
        Me.btnEdit = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnAdd = New System.Windows.Forms.ToolStripButton()
        Me.tsDescription = New System.Windows.Forms.ToolStrip()
        Me.btnSave = New System.Windows.Forms.ToolStripButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pnlAdd = New System.Windows.Forms.Panel()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.gbList = New System.Windows.Forms.GroupBox()
        Me.dgList = New System.Windows.Forms.DataGridView()
        Me.Panel32 = New System.Windows.Forms.Panel()
        Me.btnDownloadFile = New System.Windows.Forms.ToolStripButton()
        Me.btnRemoveFile = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton()
        Me.ToolStrip2 = New System.Windows.Forms.ToolStrip()
        Me.dgvAttachment = New System.Windows.Forms.DataGridView()
        Me.Panel33 = New System.Windows.Forms.Panel()
        Me.Panel34 = New System.Windows.Forms.Panel()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.AxAcroPDF2 = New AxAcroPDFLib.AxAcroPDF()
        Me.Panel35 = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlRecords = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblOffice = New System.Windows.Forms.Label()
        Me.cbxOffice = New System.Windows.Forms.ComboBox()
        Me.chbxVehicleForRent = New System.Windows.Forms.CheckBox()
        Me.chbxTransportationServiceVehicle = New System.Windows.Forms.CheckBox()
        Me.lblMeansOfTransportation = New System.Windows.Forms.Label()
        Me.chbxTransportationPUV = New System.Windows.Forms.CheckBox()
        Me.chbxTransportationShipBoat = New System.Windows.Forms.CheckBox()
        Me.chbxTransportationPlane = New System.Windows.Forms.CheckBox()
        Me.lblRemarks = New System.Windows.Forms.Label()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.txtPurposeOfTravel = New System.Windows.Forms.TextBox()
        Me.lblPurposeOfTravel = New System.Windows.Forms.Label()
        Me.txtVenueDestination = New System.Windows.Forms.TextBox()
        Me.lblVenueDestination = New System.Windows.Forms.Label()
        Me.txtToBeVisited = New System.Windows.Forms.TextBox()
        Me.lblToBeVisited = New System.Windows.Forms.Label()
        Me.lblInclusiveDatesEnd = New System.Windows.Forms.Label()
        Me.dtpInclusiveDatesEnd = New System.Windows.Forms.DateTimePicker()
        Me.lblInclusiveDatesStart = New System.Windows.Forms.Label()
        Me.dtpInclusiveDatesStart = New System.Windows.Forms.DateTimePicker()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.TabControl = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.btnRemoveSearchFieldOne = New System.Windows.Forms.Button()
        Me.btnAddSearchFieldOne = New System.Windows.Forms.Button()
        Me.dgTravelers = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbxEmployees = New System.Windows.Forms.ComboBox()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cbxSourceOfFund = New System.Windows.Forms.ComboBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.btnRemoveSearchFieldTwo = New System.Windows.Forms.Button()
        Me.btnAddSearchFieldTwo = New System.Windows.Forms.Button()
        Me.rdbOneTimePayment = New System.Windows.Forms.RadioButton()
        Me.rdbPerDay = New System.Windows.Forms.RadioButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtPayment = New System.Windows.Forms.TextBox()
        Me.dgExpenses = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.btnRemoveSearchFieldThree = New System.Windows.Forms.Button()
        Me.btnAddSearchFieldThree = New System.Windows.Forms.Button()
        Me.txtDocument = New System.Windows.Forms.TextBox()
        Me.dgDocuments = New System.Windows.Forms.DataGridView()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.contextMenuDGV.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlAdd.SuspendLayout()
        Me.gbList.SuspendLayout()
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel32.SuspendLayout()
        Me.ToolStrip2.SuspendLayout()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel33.SuspendLayout()
        Me.Panel34.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AxAcroPDF2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel35.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlRecords.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.TabControl.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.dgTravelers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.dgExpenses, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
        CType(Me.dgDocuments, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTravelOrderNumber
        '
        Me.lblTravelOrderNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblTravelOrderNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTravelOrderNumber.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblTravelOrderNumber.Location = New System.Drawing.Point(286, 32)
        Me.lblTravelOrderNumber.Name = "lblTravelOrderNumber"
        Me.lblTravelOrderNumber.Size = New System.Drawing.Size(200, 30)
        Me.lblTravelOrderNumber.TabIndex = 59
        Me.lblTravelOrderNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label13
        '
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label13.Location = New System.Drawing.Point(3, 5)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(514, 40)
        Me.Label13.TabIndex = 58
        Me.Label13.Text = "TRAVEL ORDER"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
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
        'btnReject
        '
        Me.btnReject.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnReject.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReject.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnReject.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.vecteezy_cross_check_mark_icon_button_and_no_or_wrong_symbol_on_22377715
        Me.btnReject.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnReject.Name = "btnReject"
        Me.btnReject.Size = New System.Drawing.Size(74, 24)
        Me.btnReject.Text = "&Reject"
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
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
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
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 27)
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
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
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
        'tsDescription
        '
        Me.tsDescription.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.ToolStripSeparator1, Me.btnEdit, Me.btnDelete, Me.ToolStripSeparator4, Me.btnSave, Me.ToolStripSeparator2, Me.btnCancel, Me.ToolStripSeparator3, Me.btnClose, Me.btnPrint, Me.btnReject, Me.btnApprove})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(1125, 27)
        Me.tsDescription.TabIndex = 7
        Me.tsDescription.Text = "ToolStrip2"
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
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.tsDescription)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1125, 25)
        Me.Panel2.TabIndex = 0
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
        Me.pnlAdd.Size = New System.Drawing.Size(598, 45)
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
        'gbList
        '
        Me.gbList.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbList.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.gbList.Controls.Add(Me.dgList)
        Me.gbList.Controls.Add(Me.pnlAdd)
        Me.gbList.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.gbList.Location = New System.Drawing.Point(0, 0)
        Me.gbList.Name = "gbList"
        Me.gbList.Size = New System.Drawing.Size(604, 301)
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
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray
        Me.dgList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgList.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgList.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ButtonFace
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgList.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgList.GridColor = System.Drawing.Color.Gainsboro
        Me.dgList.Location = New System.Drawing.Point(3, 61)
        Me.dgList.Name = "dgList"
        Me.dgList.ReadOnly = True
        Me.dgList.RowHeadersVisible = False
        Me.dgList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgList.Size = New System.Drawing.Size(598, 237)
        Me.dgList.TabIndex = 16
        '
        'Panel32
        '
        Me.Panel32.AutoScroll = True
        Me.Panel32.Controls.Add(Me.gbList)
        Me.Panel32.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel32.Location = New System.Drawing.Point(0, 0)
        Me.Panel32.Name = "Panel32"
        Me.Panel32.Size = New System.Drawing.Size(605, 301)
        Me.Panel32.TabIndex = 0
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
        'btnRemoveFile
        '
        Me.btnRemoveFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveFile.Image = CType(resources.GetObject("btnRemoveFile.Image"), System.Drawing.Image)
        Me.btnRemoveFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnRemoveFile.Name = "btnRemoveFile"
        Me.btnRemoveFile.Size = New System.Drawing.Size(89, 31)
        Me.btnRemoveFile.Text = "RE&MOVE"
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
        'ToolStrip2
        '
        Me.ToolStrip2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip2.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripButton1, Me.btnRemoveFile, Me.btnDownloadFile})
        Me.ToolStrip2.Location = New System.Drawing.Point(104, 0)
        Me.ToolStrip2.Name = "ToolStrip2"
        Me.ToolStrip2.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.ToolStrip2.Size = New System.Drawing.Size(499, 34)
        Me.ToolStrip2.TabIndex = 10
        Me.ToolStrip2.Text = "ToolStrip2"
        '
        'dgvAttachment
        '
        Me.dgvAttachment.AllowUserToAddRows = False
        Me.dgvAttachment.AllowUserToDeleteRows = False
        Me.dgvAttachment.AllowUserToOrderColumns = True
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray
        Me.dgvAttachment.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvAttachment.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvAttachment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvAttachment.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvAttachment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAttachment.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvAttachment.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgvAttachment.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvAttachment.Location = New System.Drawing.Point(0, 36)
        Me.dgvAttachment.Name = "dgvAttachment"
        Me.dgvAttachment.ReadOnly = True
        Me.dgvAttachment.RowHeadersVisible = False
        Me.dgvAttachment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvAttachment.Size = New System.Drawing.Size(605, 315)
        Me.dgvAttachment.TabIndex = 17
        '
        'Panel33
        '
        Me.Panel33.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel33.Controls.Add(Me.dgvAttachment)
        Me.Panel33.Controls.Add(Me.Panel34)
        Me.Panel33.Location = New System.Drawing.Point(0, 301)
        Me.Panel33.Name = "Panel33"
        Me.Panel33.Size = New System.Drawing.Size(605, 351)
        Me.Panel33.TabIndex = 1
        '
        'Panel34
        '
        Me.Panel34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel34.Controls.Add(Me.ToolStrip2)
        Me.Panel34.Controls.Add(Me.Label20)
        Me.Panel34.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel34.Location = New System.Drawing.Point(0, 0)
        Me.Panel34.Name = "Panel34"
        Me.Panel34.Size = New System.Drawing.Size(605, 36)
        Me.Panel34.TabIndex = 0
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
        'Panel4
        '
        Me.Panel4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel4.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.Panel4.Controls.Add(Me.Panel33)
        Me.Panel4.Controls.Add(Me.Panel32)
        Me.Panel4.Location = New System.Drawing.Point(520, 25)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(605, 652)
        Me.Panel4.TabIndex = 2
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(241, 445)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(10, 10)
        Me.PictureBox1.TabIndex = 44
        Me.PictureBox1.TabStop = False
        '
        'AxAcroPDF2
        '
        Me.AxAcroPDF2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.AxAcroPDF2.Enabled = True
        Me.AxAcroPDF2.Location = New System.Drawing.Point(289, 203)
        Me.AxAcroPDF2.Name = "AxAcroPDF2"
        Me.AxAcroPDF2.OcxState = CType(resources.GetObject("AxAcroPDF2.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxAcroPDF2.Size = New System.Drawing.Size(552, 310)
        Me.AxAcroPDF2.TabIndex = 43
        '
        'Panel35
        '
        Me.Panel35.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel35.Controls.Add(Me.AxAcroPDF2)
        Me.Panel35.Controls.Add(Me.PictureBox1)
        Me.Panel35.Enabled = False
        Me.Panel35.Location = New System.Drawing.Point(1214, 653)
        Me.Panel35.Name = "Panel35"
        Me.Panel35.Size = New System.Drawing.Size(0, 10)
        Me.Panel35.TabIndex = 3
        Me.Panel35.Visible = False
        '
        'Panel1
        '
        Me.Panel1.AutoSize = True
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.pnlRecords)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.Panel35)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1125, 677)
        Me.Panel1.TabIndex = 3
        '
        'pnlRecords
        '
        Me.pnlRecords.AutoSize = True
        Me.pnlRecords.Controls.Add(Me.Panel6)
        Me.pnlRecords.Controls.Add(Me.Panel5)
        Me.pnlRecords.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlRecords.Location = New System.Drawing.Point(0, 25)
        Me.pnlRecords.Name = "pnlRecords"
        Me.pnlRecords.Size = New System.Drawing.Size(520, 652)
        Me.pnlRecords.TabIndex = 1
        '
        'Panel6
        '
        Me.Panel6.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.Panel6.Controls.Add(Me.lblStatus)
        Me.Panel6.Controls.Add(Me.lblOffice)
        Me.Panel6.Controls.Add(Me.cbxOffice)
        Me.Panel6.Controls.Add(Me.chbxVehicleForRent)
        Me.Panel6.Controls.Add(Me.chbxTransportationServiceVehicle)
        Me.Panel6.Controls.Add(Me.lblMeansOfTransportation)
        Me.Panel6.Controls.Add(Me.chbxTransportationPUV)
        Me.Panel6.Controls.Add(Me.chbxTransportationShipBoat)
        Me.Panel6.Controls.Add(Me.chbxTransportationPlane)
        Me.Panel6.Controls.Add(Me.lblRemarks)
        Me.Panel6.Controls.Add(Me.txtRemarks)
        Me.Panel6.Controls.Add(Me.txtPurposeOfTravel)
        Me.Panel6.Controls.Add(Me.lblPurposeOfTravel)
        Me.Panel6.Controls.Add(Me.txtVenueDestination)
        Me.Panel6.Controls.Add(Me.lblVenueDestination)
        Me.Panel6.Controls.Add(Me.txtToBeVisited)
        Me.Panel6.Controls.Add(Me.lblToBeVisited)
        Me.Panel6.Controls.Add(Me.lblInclusiveDatesEnd)
        Me.Panel6.Controls.Add(Me.dtpInclusiveDatesEnd)
        Me.Panel6.Controls.Add(Me.lblInclusiveDatesStart)
        Me.Panel6.Controls.Add(Me.dtpInclusiveDatesStart)
        Me.Panel6.Controls.Add(Me.lblTravelOrderNumber)
        Me.Panel6.Controls.Add(Me.Label13)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(520, 332)
        Me.Panel6.TabIndex = 37
        '
        'lblStatus
        '
        Me.lblStatus.BackColor = System.Drawing.Color.Transparent
        Me.lblStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblStatus.Location = New System.Drawing.Point(286, 68)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(200, 30)
        Me.lblStatus.TabIndex = 154
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblOffice
        '
        Me.lblOffice.AutoSize = True
        Me.lblOffice.BackColor = System.Drawing.Color.Transparent
        Me.lblOffice.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.lblOffice.Location = New System.Drawing.Point(48, 61)
        Me.lblOffice.Name = "lblOffice"
        Me.lblOffice.Size = New System.Drawing.Size(44, 13)
        Me.lblOffice.TabIndex = 153
        Me.lblOffice.Text = "Office : "
        '
        'cbxOffice
        '
        Me.cbxOffice.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxOffice.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxOffice.FormattingEnabled = True
        Me.cbxOffice.Location = New System.Drawing.Point(38, 77)
        Me.cbxOffice.Name = "cbxOffice"
        Me.cbxOffice.Size = New System.Drawing.Size(200, 21)
        Me.cbxOffice.TabIndex = 152
        '
        'chbxVehicleForRent
        '
        Me.chbxVehicleForRent.AutoSize = True
        Me.chbxVehicleForRent.BackColor = System.Drawing.Color.Transparent
        Me.chbxVehicleForRent.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.chbxVehicleForRent.Location = New System.Drawing.Point(384, 273)
        Me.chbxVehicleForRent.Name = "chbxVehicleForRent"
        Me.chbxVehicleForRent.Size = New System.Drawing.Size(102, 17)
        Me.chbxVehicleForRent.TabIndex = 148
        Me.chbxVehicleForRent.Text = "Vehicle for Rent"
        Me.chbxVehicleForRent.UseVisualStyleBackColor = False
        '
        'chbxTransportationServiceVehicle
        '
        Me.chbxTransportationServiceVehicle.AutoSize = True
        Me.chbxTransportationServiceVehicle.BackColor = System.Drawing.Color.Transparent
        Me.chbxTransportationServiceVehicle.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.chbxTransportationServiceVehicle.Location = New System.Drawing.Point(253, 273)
        Me.chbxTransportationServiceVehicle.Name = "chbxTransportationServiceVehicle"
        Me.chbxTransportationServiceVehicle.Size = New System.Drawing.Size(125, 17)
        Me.chbxTransportationServiceVehicle.TabIndex = 150
        Me.chbxTransportationServiceVehicle.Text = "LGU Service Vehicle"
        Me.chbxTransportationServiceVehicle.UseVisualStyleBackColor = False
        '
        'lblMeansOfTransportation
        '
        Me.lblMeansOfTransportation.AutoSize = True
        Me.lblMeansOfTransportation.BackColor = System.Drawing.Color.Transparent
        Me.lblMeansOfTransportation.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.lblMeansOfTransportation.Location = New System.Drawing.Point(49, 257)
        Me.lblMeansOfTransportation.Name = "lblMeansOfTransportation"
        Me.lblMeansOfTransportation.Size = New System.Drawing.Size(131, 13)
        Me.lblMeansOfTransportation.TabIndex = 151
        Me.lblMeansOfTransportation.Text = "Means of Transportation : "
        '
        'chbxTransportationPUV
        '
        Me.chbxTransportationPUV.AutoSize = True
        Me.chbxTransportationPUV.BackColor = System.Drawing.Color.Transparent
        Me.chbxTransportationPUV.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.chbxTransportationPUV.Location = New System.Drawing.Point(191, 273)
        Me.chbxTransportationPUV.Name = "chbxTransportationPUV"
        Me.chbxTransportationPUV.Size = New System.Drawing.Size(48, 17)
        Me.chbxTransportationPUV.TabIndex = 149
        Me.chbxTransportationPUV.Text = "PUV"
        Me.chbxTransportationPUV.UseVisualStyleBackColor = False
        '
        'chbxTransportationShipBoat
        '
        Me.chbxTransportationShipBoat.AutoSize = True
        Me.chbxTransportationShipBoat.BackColor = System.Drawing.Color.Transparent
        Me.chbxTransportationShipBoat.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.chbxTransportationShipBoat.Location = New System.Drawing.Point(106, 273)
        Me.chbxTransportationShipBoat.Name = "chbxTransportationShipBoat"
        Me.chbxTransportationShipBoat.Size = New System.Drawing.Size(74, 17)
        Me.chbxTransportationShipBoat.TabIndex = 146
        Me.chbxTransportationShipBoat.Text = "Ship/Boat"
        Me.chbxTransportationShipBoat.UseVisualStyleBackColor = False
        '
        'chbxTransportationPlane
        '
        Me.chbxTransportationPlane.AutoSize = True
        Me.chbxTransportationPlane.BackColor = System.Drawing.Color.Transparent
        Me.chbxTransportationPlane.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.chbxTransportationPlane.Location = New System.Drawing.Point(39, 273)
        Me.chbxTransportationPlane.Name = "chbxTransportationPlane"
        Me.chbxTransportationPlane.Size = New System.Drawing.Size(53, 17)
        Me.chbxTransportationPlane.TabIndex = 147
        Me.chbxTransportationPlane.Text = "Plane"
        Me.chbxTransportationPlane.UseVisualStyleBackColor = False
        '
        'lblRemarks
        '
        Me.lblRemarks.AutoSize = True
        Me.lblRemarks.BackColor = System.Drawing.Color.Transparent
        Me.lblRemarks.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.lblRemarks.Location = New System.Drawing.Point(49, 178)
        Me.lblRemarks.Name = "lblRemarks"
        Me.lblRemarks.Size = New System.Drawing.Size(58, 13)
        Me.lblRemarks.TabIndex = 145
        Me.lblRemarks.Text = "Remarks : "
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(39, 194)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(200, 60)
        Me.txtRemarks.TabIndex = 144
        '
        'txtPurposeOfTravel
        '
        Me.txtPurposeOfTravel.Location = New System.Drawing.Point(286, 194)
        Me.txtPurposeOfTravel.Multiline = True
        Me.txtPurposeOfTravel.Name = "txtPurposeOfTravel"
        Me.txtPurposeOfTravel.Size = New System.Drawing.Size(200, 60)
        Me.txtPurposeOfTravel.TabIndex = 138
        '
        'lblPurposeOfTravel
        '
        Me.lblPurposeOfTravel.AutoSize = True
        Me.lblPurposeOfTravel.BackColor = System.Drawing.Color.Transparent
        Me.lblPurposeOfTravel.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.lblPurposeOfTravel.Location = New System.Drawing.Point(296, 178)
        Me.lblPurposeOfTravel.Name = "lblPurposeOfTravel"
        Me.lblPurposeOfTravel.Size = New System.Drawing.Size(100, 13)
        Me.lblPurposeOfTravel.TabIndex = 139
        Me.lblPurposeOfTravel.Text = "Purpose of Travel : "
        '
        'txtVenueDestination
        '
        Me.txtVenueDestination.Location = New System.Drawing.Point(286, 155)
        Me.txtVenueDestination.Name = "txtVenueDestination"
        Me.txtVenueDestination.Size = New System.Drawing.Size(200, 20)
        Me.txtVenueDestination.TabIndex = 142
        '
        'lblVenueDestination
        '
        Me.lblVenueDestination.AutoSize = True
        Me.lblVenueDestination.BackColor = System.Drawing.Color.Transparent
        Me.lblVenueDestination.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.lblVenueDestination.Location = New System.Drawing.Point(296, 139)
        Me.lblVenueDestination.Name = "lblVenueDestination"
        Me.lblVenueDestination.Size = New System.Drawing.Size(105, 13)
        Me.lblVenueDestination.TabIndex = 143
        Me.lblVenueDestination.Text = "Venue/Destination : "
        '
        'txtToBeVisited
        '
        Me.txtToBeVisited.Location = New System.Drawing.Point(286, 116)
        Me.txtToBeVisited.Name = "txtToBeVisited"
        Me.txtToBeVisited.Size = New System.Drawing.Size(200, 20)
        Me.txtToBeVisited.TabIndex = 140
        '
        'lblToBeVisited
        '
        Me.lblToBeVisited.AutoSize = True
        Me.lblToBeVisited.BackColor = System.Drawing.Color.Transparent
        Me.lblToBeVisited.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.lblToBeVisited.Location = New System.Drawing.Point(296, 100)
        Me.lblToBeVisited.Name = "lblToBeVisited"
        Me.lblToBeVisited.Size = New System.Drawing.Size(137, 13)
        Me.lblToBeVisited.TabIndex = 141
        Me.lblToBeVisited.Text = "Place/Office to be Visited : "
        '
        'lblInclusiveDatesEnd
        '
        Me.lblInclusiveDatesEnd.AutoSize = True
        Me.lblInclusiveDatesEnd.BackColor = System.Drawing.Color.Transparent
        Me.lblInclusiveDatesEnd.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.lblInclusiveDatesEnd.Location = New System.Drawing.Point(49, 139)
        Me.lblInclusiveDatesEnd.Name = "lblInclusiveDatesEnd"
        Me.lblInclusiveDatesEnd.Size = New System.Drawing.Size(58, 13)
        Me.lblInclusiveDatesEnd.TabIndex = 137
        Me.lblInclusiveDatesEnd.Text = "End Date :"
        '
        'dtpInclusiveDatesEnd
        '
        Me.dtpInclusiveDatesEnd.Location = New System.Drawing.Point(39, 155)
        Me.dtpInclusiveDatesEnd.Name = "dtpInclusiveDatesEnd"
        Me.dtpInclusiveDatesEnd.Size = New System.Drawing.Size(200, 20)
        Me.dtpInclusiveDatesEnd.TabIndex = 136
        '
        'lblInclusiveDatesStart
        '
        Me.lblInclusiveDatesStart.AutoSize = True
        Me.lblInclusiveDatesStart.BackColor = System.Drawing.Color.Transparent
        Me.lblInclusiveDatesStart.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.lblInclusiveDatesStart.Location = New System.Drawing.Point(49, 100)
        Me.lblInclusiveDatesStart.Name = "lblInclusiveDatesStart"
        Me.lblInclusiveDatesStart.Size = New System.Drawing.Size(64, 13)
        Me.lblInclusiveDatesStart.TabIndex = 135
        Me.lblInclusiveDatesStart.Text = "Start Date : "
        '
        'dtpInclusiveDatesStart
        '
        Me.dtpInclusiveDatesStart.Location = New System.Drawing.Point(39, 116)
        Me.dtpInclusiveDatesStart.Name = "dtpInclusiveDatesStart"
        Me.dtpInclusiveDatesStart.Size = New System.Drawing.Size(200, 20)
        Me.dtpInclusiveDatesStart.TabIndex = 134
        '
        'Panel5
        '
        Me.Panel5.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.Panel5.Controls.Add(Me.TabControl)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel5.Location = New System.Drawing.Point(0, 332)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(520, 320)
        Me.Panel5.TabIndex = 29
        '
        'TabControl
        '
        Me.TabControl.Controls.Add(Me.TabPage1)
        Me.TabControl.Controls.Add(Me.TabPage2)
        Me.TabControl.Controls.Add(Me.TabPage3)
        Me.TabControl.Location = New System.Drawing.Point(3, 3)
        Me.TabControl.Multiline = True
        Me.TabControl.Name = "TabControl"
        Me.TabControl.SelectedIndex = 0
        Me.TabControl.Size = New System.Drawing.Size(514, 314)
        Me.TabControl.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.btnRemoveSearchFieldOne)
        Me.TabPage1.Controls.Add(Me.btnAddSearchFieldOne)
        Me.TabPage1.Controls.Add(Me.dgTravelers)
        Me.TabPage1.Controls.Add(Me.Label1)
        Me.TabPage1.Controls.Add(Me.cbxEmployees)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(506, 288)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Travelers"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'btnRemoveSearchFieldOne
        '
        Me.btnRemoveSearchFieldOne.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveSearchFieldOne.Image = CType(resources.GetObject("btnRemoveSearchFieldOne.Image"), System.Drawing.Image)
        Me.btnRemoveSearchFieldOne.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemoveSearchFieldOne.Location = New System.Drawing.Point(369, 29)
        Me.btnRemoveSearchFieldOne.Name = "btnRemoveSearchFieldOne"
        Me.btnRemoveSearchFieldOne.Size = New System.Drawing.Size(108, 25)
        Me.btnRemoveSearchFieldOne.TabIndex = 161
        Me.btnRemoveSearchFieldOne.Text = "&Remove (&2)"
        Me.btnRemoveSearchFieldOne.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRemoveSearchFieldOne.UseVisualStyleBackColor = True
        '
        'btnAddSearchFieldOne
        '
        Me.btnAddSearchFieldOne.BackColor = System.Drawing.SystemColors.Control
        Me.btnAddSearchFieldOne.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddSearchFieldOne.Image = CType(resources.GetObject("btnAddSearchFieldOne.Image"), System.Drawing.Image)
        Me.btnAddSearchFieldOne.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAddSearchFieldOne.Location = New System.Drawing.Point(276, 30)
        Me.btnAddSearchFieldOne.Name = "btnAddSearchFieldOne"
        Me.btnAddSearchFieldOne.Size = New System.Drawing.Size(87, 25)
        Me.btnAddSearchFieldOne.TabIndex = 160
        Me.btnAddSearchFieldOne.Text = "&Add (&1)"
        Me.btnAddSearchFieldOne.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddSearchFieldOne.UseVisualStyleBackColor = False
        '
        'dgTravelers
        '
        Me.dgTravelers.AllowUserToAddRows = False
        Me.dgTravelers.AllowUserToDeleteRows = False
        Me.dgTravelers.AllowUserToOrderColumns = True
        Me.dgTravelers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgTravelers.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgTravelers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgTravelers.Location = New System.Drawing.Point(30, 70)
        Me.dgTravelers.MultiSelect = False
        Me.dgTravelers.Name = "dgTravelers"
        Me.dgTravelers.ReadOnly = True
        Me.dgTravelers.RowHeadersVisible = False
        Me.dgTravelers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgTravelers.Size = New System.Drawing.Size(447, 202)
        Me.dgTravelers.TabIndex = 159
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(39, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(67, 13)
        Me.Label1.TabIndex = 158
        Me.Label1.Text = "Employees : "
        '
        'cbxEmployees
        '
        Me.cbxEmployees.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxEmployees.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxEmployees.ForeColor = System.Drawing.SystemColors.WindowText
        Me.cbxEmployees.FormattingEnabled = True
        Me.cbxEmployees.Location = New System.Drawing.Point(29, 33)
        Me.cbxEmployees.Name = "cbxEmployees"
        Me.cbxEmployees.Size = New System.Drawing.Size(203, 21)
        Me.cbxEmployees.TabIndex = 157
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.Label6)
        Me.TabPage2.Controls.Add(Me.cbxSourceOfFund)
        Me.TabPage2.Controls.Add(Me.txtTotal)
        Me.TabPage2.Controls.Add(Me.btnRemoveSearchFieldTwo)
        Me.TabPage2.Controls.Add(Me.btnAddSearchFieldTwo)
        Me.TabPage2.Controls.Add(Me.rdbOneTimePayment)
        Me.TabPage2.Controls.Add(Me.rdbPerDay)
        Me.TabPage2.Controls.Add(Me.Label5)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Controls.Add(Me.txtPayment)
        Me.TabPage2.Controls.Add(Me.dgExpenses)
        Me.TabPage2.Controls.Add(Me.Label2)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(506, 288)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Expenses"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(230, 252)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(40, 13)
        Me.Label6.TabIndex = 169
        Me.Label6.Text = "Total : "
        '
        'cbxSourceOfFund
        '
        Me.cbxSourceOfFund.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxSourceOfFund.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxSourceOfFund.ForeColor = System.Drawing.SystemColors.WindowText
        Me.cbxSourceOfFund.FormattingEnabled = True
        Me.cbxSourceOfFund.Location = New System.Drawing.Point(276, 32)
        Me.cbxSourceOfFund.Name = "cbxSourceOfFund"
        Me.cbxSourceOfFund.Size = New System.Drawing.Size(203, 21)
        Me.cbxSourceOfFund.TabIndex = 168
        '
        'txtTotal
        '
        Me.txtTotal.Location = New System.Drawing.Point(276, 249)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(200, 20)
        Me.txtTotal.TabIndex = 167
        '
        'btnRemoveSearchFieldTwo
        '
        Me.btnRemoveSearchFieldTwo.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveSearchFieldTwo.Image = CType(resources.GetObject("btnRemoveSearchFieldTwo.Image"), System.Drawing.Image)
        Me.btnRemoveSearchFieldTwo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemoveSearchFieldTwo.Location = New System.Drawing.Point(369, 64)
        Me.btnRemoveSearchFieldTwo.Name = "btnRemoveSearchFieldTwo"
        Me.btnRemoveSearchFieldTwo.Size = New System.Drawing.Size(108, 25)
        Me.btnRemoveSearchFieldTwo.TabIndex = 166
        Me.btnRemoveSearchFieldTwo.Text = "&Remove (&2)"
        Me.btnRemoveSearchFieldTwo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRemoveSearchFieldTwo.UseVisualStyleBackColor = True
        '
        'btnAddSearchFieldTwo
        '
        Me.btnAddSearchFieldTwo.BackColor = System.Drawing.SystemColors.Control
        Me.btnAddSearchFieldTwo.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddSearchFieldTwo.Image = CType(resources.GetObject("btnAddSearchFieldTwo.Image"), System.Drawing.Image)
        Me.btnAddSearchFieldTwo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAddSearchFieldTwo.Location = New System.Drawing.Point(276, 65)
        Me.btnAddSearchFieldTwo.Name = "btnAddSearchFieldTwo"
        Me.btnAddSearchFieldTwo.Size = New System.Drawing.Size(87, 25)
        Me.btnAddSearchFieldTwo.TabIndex = 165
        Me.btnAddSearchFieldTwo.Text = "&Add (&1)"
        Me.btnAddSearchFieldTwo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddSearchFieldTwo.UseVisualStyleBackColor = False
        '
        'rdbOneTimePayment
        '
        Me.rdbOneTimePayment.AutoSize = True
        Me.rdbOneTimePayment.Location = New System.Drawing.Point(32, 72)
        Me.rdbOneTimePayment.Name = "rdbOneTimePayment"
        Me.rdbOneTimePayment.Size = New System.Drawing.Size(115, 17)
        Me.rdbOneTimePayment.TabIndex = 164
        Me.rdbOneTimePayment.TabStop = True
        Me.rdbOneTimePayment.Text = "One Time Payment"
        Me.rdbOneTimePayment.UseVisualStyleBackColor = True
        '
        'rdbPerDay
        '
        Me.rdbPerDay.AutoSize = True
        Me.rdbPerDay.Location = New System.Drawing.Point(153, 72)
        Me.rdbPerDay.Name = "rdbPerDay"
        Me.rdbPerDay.Size = New System.Drawing.Size(63, 17)
        Me.rdbPerDay.TabIndex = 163
        Me.rdbPerDay.TabStop = True
        Me.rdbPerDay.Text = "Per Day"
        Me.rdbPerDay.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label5.Location = New System.Drawing.Point(39, 56)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(40, 13)
        Me.Label5.TabIndex = 162
        Me.Label5.Text = "Type : "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label4.Location = New System.Drawing.Point(289, 17)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(89, 13)
        Me.Label4.TabIndex = 161
        Me.Label4.Text = "Source of Fund : "
        '
        'txtPayment
        '
        Me.txtPayment.Location = New System.Drawing.Point(32, 33)
        Me.txtPayment.Name = "txtPayment"
        Me.txtPayment.Size = New System.Drawing.Size(200, 20)
        Me.txtPayment.TabIndex = 160
        '
        'dgExpenses
        '
        Me.dgExpenses.AllowUserToAddRows = False
        Me.dgExpenses.AllowUserToDeleteRows = False
        Me.dgExpenses.AllowUserToOrderColumns = True
        Me.dgExpenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgExpenses.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgExpenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgExpenses.Location = New System.Drawing.Point(30, 100)
        Me.dgExpenses.MultiSelect = False
        Me.dgExpenses.Name = "dgExpenses"
        Me.dgExpenses.ReadOnly = True
        Me.dgExpenses.RowHeadersVisible = False
        Me.dgExpenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgExpenses.Size = New System.Drawing.Size(447, 143)
        Me.dgExpenses.TabIndex = 159
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(39, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(52, 13)
        Me.Label2.TabIndex = 158
        Me.Label2.Text = "Amount : "
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.btnRemoveSearchFieldThree)
        Me.TabPage3.Controls.Add(Me.btnAddSearchFieldThree)
        Me.TabPage3.Controls.Add(Me.txtDocument)
        Me.TabPage3.Controls.Add(Me.dgDocuments)
        Me.TabPage3.Controls.Add(Me.Label3)
        Me.TabPage3.Location = New System.Drawing.Point(4, 22)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Size = New System.Drawing.Size(506, 288)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Documents Required"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'btnRemoveSearchFieldThree
        '
        Me.btnRemoveSearchFieldThree.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveSearchFieldThree.Image = CType(resources.GetObject("btnRemoveSearchFieldThree.Image"), System.Drawing.Image)
        Me.btnRemoveSearchFieldThree.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemoveSearchFieldThree.Location = New System.Drawing.Point(369, 29)
        Me.btnRemoveSearchFieldThree.Name = "btnRemoveSearchFieldThree"
        Me.btnRemoveSearchFieldThree.Size = New System.Drawing.Size(108, 25)
        Me.btnRemoveSearchFieldThree.TabIndex = 163
        Me.btnRemoveSearchFieldThree.Text = "&Remove (&2)"
        Me.btnRemoveSearchFieldThree.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRemoveSearchFieldThree.UseVisualStyleBackColor = True
        '
        'btnAddSearchFieldThree
        '
        Me.btnAddSearchFieldThree.BackColor = System.Drawing.SystemColors.Control
        Me.btnAddSearchFieldThree.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddSearchFieldThree.Image = CType(resources.GetObject("btnAddSearchFieldThree.Image"), System.Drawing.Image)
        Me.btnAddSearchFieldThree.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAddSearchFieldThree.Location = New System.Drawing.Point(276, 29)
        Me.btnAddSearchFieldThree.Name = "btnAddSearchFieldThree"
        Me.btnAddSearchFieldThree.Size = New System.Drawing.Size(87, 25)
        Me.btnAddSearchFieldThree.TabIndex = 162
        Me.btnAddSearchFieldThree.Text = "&Add (&1)"
        Me.btnAddSearchFieldThree.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddSearchFieldThree.UseVisualStyleBackColor = False
        '
        'txtDocument
        '
        Me.txtDocument.Location = New System.Drawing.Point(30, 33)
        Me.txtDocument.Name = "txtDocument"
        Me.txtDocument.Size = New System.Drawing.Size(200, 20)
        Me.txtDocument.TabIndex = 161
        '
        'dgDocuments
        '
        Me.dgDocuments.AllowUserToAddRows = False
        Me.dgDocuments.AllowUserToDeleteRows = False
        Me.dgDocuments.AllowUserToOrderColumns = True
        Me.dgDocuments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgDocuments.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgDocuments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgDocuments.Location = New System.Drawing.Point(30, 70)
        Me.dgDocuments.MultiSelect = False
        Me.dgDocuments.Name = "dgDocuments"
        Me.dgDocuments.ReadOnly = True
        Me.dgDocuments.RowHeadersVisible = False
        Me.dgDocuments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgDocuments.Size = New System.Drawing.Size(447, 202)
        Me.dgDocuments.TabIndex = 159
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(39, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(96, 13)
        Me.Label3.TabIndex = 158
        Me.Label3.Text = "Document Name : "
        '
        'frmTravellingOrder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(1125, 677)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmTravellingOrder"
        Me.Text = "Travel Order"
        Me.contextMenuDGV.ResumeLayout(False)
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.pnlAdd.ResumeLayout(False)
        Me.pnlAdd.PerformLayout()
        Me.gbList.ResumeLayout(False)
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel32.ResumeLayout(False)
        Me.ToolStrip2.ResumeLayout(False)
        Me.ToolStrip2.PerformLayout()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel33.ResumeLayout(False)
        Me.Panel34.ResumeLayout(False)
        Me.Panel34.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AxAcroPDF2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel35.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlRecords.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.TabControl.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        CType(Me.dgTravelers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        CType(Me.dgExpenses, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        CType(Me.dgDocuments, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTravelOrderNumber As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents contextMenuDGV As ContextMenuStrip
    Friend WithEvents menuAdd As ToolStripMenuItem
    Friend WithEvents menuDelete As ToolStripMenuItem
    Friend WithEvents btnApprove As ToolStripButton
    Friend WithEvents btnReject As ToolStripButton
    Friend WithEvents btnPrint As ToolStripButton
    Friend WithEvents btnClose As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents btnCancel As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents btnDelete As ToolStripButton
    Friend WithEvents btnEdit As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnAdd As ToolStripButton
    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents btnSave As ToolStripButton
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents Label37 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents gbList As GroupBox
    Friend WithEvents dgList As DataGridView
    Friend WithEvents Panel32 As Panel
    Friend WithEvents btnDownloadFile As ToolStripButton
    Friend WithEvents btnRemoveFile As ToolStripButton
    Friend WithEvents ToolStripButton1 As ToolStripButton
    Friend WithEvents ToolStrip2 As ToolStrip
    Friend WithEvents dgvAttachment As DataGridView
    Friend WithEvents Panel33 As Panel
    Friend WithEvents Panel34 As Panel
    Friend WithEvents Label20 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents AxAcroPDF2 As AxAcroPDFLib.AxAcroPDF
    Friend WithEvents Panel35 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pnlRecords As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents lblInclusiveDatesEnd As Label
    Friend WithEvents dtpInclusiveDatesEnd As DateTimePicker
    Friend WithEvents lblInclusiveDatesStart As Label
    Friend WithEvents dtpInclusiveDatesStart As DateTimePicker
    Friend WithEvents txtPurposeOfTravel As TextBox
    Friend WithEvents lblPurposeOfTravel As Label
    Friend WithEvents txtVenueDestination As TextBox
    Friend WithEvents lblVenueDestination As Label
    Friend WithEvents txtToBeVisited As TextBox
    Friend WithEvents lblToBeVisited As Label
    Friend WithEvents lblRemarks As Label
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents chbxVehicleForRent As CheckBox
    Friend WithEvents chbxTransportationServiceVehicle As CheckBox
    Friend WithEvents lblMeansOfTransportation As Label
    Friend WithEvents chbxTransportationPUV As CheckBox
    Friend WithEvents chbxTransportationShipBoat As CheckBox
    Friend WithEvents chbxTransportationPlane As CheckBox
    Friend WithEvents lblOffice As Label
    Friend WithEvents cbxOffice As ComboBox
    Friend WithEvents TabControl As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents dgTravelers As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents cbxEmployees As ComboBox
    Friend WithEvents dgExpenses As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents dgDocuments As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPayment As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents rdbOneTimePayment As RadioButton
    Friend WithEvents rdbPerDay As RadioButton
    Friend WithEvents txtDocument As TextBox
    Friend WithEvents btnRemoveSearchFieldOne As Button
    Friend WithEvents btnAddSearchFieldOne As Button
    Friend WithEvents btnRemoveSearchFieldTwo As Button
    Friend WithEvents btnAddSearchFieldTwo As Button
    Friend WithEvents btnRemoveSearchFieldThree As Button
    Friend WithEvents btnAddSearchFieldThree As Button
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents cbxSourceOfFund As ComboBox
    Friend WithEvents Label6 As Label
End Class
