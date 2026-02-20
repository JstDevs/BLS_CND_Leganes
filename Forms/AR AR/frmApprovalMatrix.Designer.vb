<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmApprovalMatrix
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmApprovalMatrix))
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.gbxDetails = New System.Windows.Forms.GroupBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dgvLineItem = New System.Windows.Forms.DataGridView()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.btnRemoveLineItem = New System.Windows.Forms.Button()
        Me.rbtnPosition = New System.Windows.Forms.RadioButton()
        Me.btnAddLineItem = New System.Windows.Forms.Button()
        Me.cbxEmployee = New System.Windows.Forms.ComboBox()
        Me.cbxPosition = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.rbtnEmployee = New System.Windows.Forms.RadioButton()
        Me.txtAmountTo = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtAmountFrom = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cbxSequenceLevel = New System.Windows.Forms.ComboBox()
        Me.cbxNumberOfApprover = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.rbtnMajority = New System.Windows.Forms.RadioButton()
        Me.rbtnAll = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cbxDocumentType = New System.Windows.Forms.ComboBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.gbxList = New System.Windows.Forms.GroupBox()
        Me.pnlJobDetails = New System.Windows.Forms.Panel()
        Me.dgvList = New System.Windows.Forms.DataGridView()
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
        Me.Panel1.SuspendLayout()
        Me.gbxDetails.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvLineItem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.gbxList.SuspendLayout()
        Me.pnlJobDetails.SuspendLayout()
        CType(Me.dgvList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAdd.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBackground
        Me.Panel1.Controls.Add(Me.gbxDetails)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.gbxList)
        Me.Panel1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 27)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(905, 648)
        Me.Panel1.TabIndex = 1
        Me.Panel1.TabStop = True
        '
        'gbxDetails
        '
        Me.gbxDetails.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.gbxDetails.Controls.Add(Me.GroupBox1)
        Me.gbxDetails.Controls.Add(Me.Panel3)
        Me.gbxDetails.Cursor = System.Windows.Forms.Cursors.Default
        Me.gbxDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbxDetails.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.gbxDetails.Location = New System.Drawing.Point(455, 0)
        Me.gbxDetails.Name = "gbxDetails"
        Me.gbxDetails.Size = New System.Drawing.Size(450, 648)
        Me.gbxDetails.TabIndex = 1
        Me.gbxDetails.TabStop = False
        Me.gbxDetails.Text = "Details"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvLineItem)
        Me.GroupBox1.Controls.Add(Me.Panel4)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(3, 111)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(444, 534)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Approver"
        '
        'dgvLineItem
        '
        Me.dgvLineItem.AllowUserToAddRows = False
        Me.dgvLineItem.AllowUserToDeleteRows = False
        Me.dgvLineItem.AllowUserToOrderColumns = True
        Me.dgvLineItem.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray
        Me.dgvLineItem.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvLineItem.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvLineItem.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvLineItem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLineItem.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvLineItem.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvLineItem.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvLineItem.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvLineItem.Location = New System.Drawing.Point(3, 132)
        Me.dgvLineItem.MultiSelect = False
        Me.dgvLineItem.Name = "dgvLineItem"
        Me.dgvLineItem.ReadOnly = True
        Me.dgvLineItem.RowHeadersVisible = False
        Me.dgvLineItem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLineItem.Size = New System.Drawing.Size(438, 399)
        Me.dgvLineItem.TabIndex = 1
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.btnRemoveLineItem)
        Me.Panel4.Controls.Add(Me.rbtnPosition)
        Me.Panel4.Controls.Add(Me.btnAddLineItem)
        Me.Panel4.Controls.Add(Me.cbxEmployee)
        Me.Panel4.Controls.Add(Me.cbxPosition)
        Me.Panel4.Controls.Add(Me.Label6)
        Me.Panel4.Controls.Add(Me.rbtnEmployee)
        Me.Panel4.Controls.Add(Me.txtAmountTo)
        Me.Panel4.Controls.Add(Me.Label5)
        Me.Panel4.Controls.Add(Me.txtAmountFrom)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(3, 16)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(438, 116)
        Me.Panel4.TabIndex = 0
        '
        'btnRemoveLineItem
        '
        Me.btnRemoveLineItem.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveLineItem.Image = CType(resources.GetObject("btnRemoveLineItem.Image"), System.Drawing.Image)
        Me.btnRemoveLineItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemoveLineItem.Location = New System.Drawing.Point(322, 83)
        Me.btnRemoveLineItem.Name = "btnRemoveLineItem"
        Me.btnRemoveLineItem.Size = New System.Drawing.Size(108, 25)
        Me.btnRemoveLineItem.TabIndex = 7
        Me.btnRemoveLineItem.Text = "&Remove (&2)"
        Me.btnRemoveLineItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRemoveLineItem.UseVisualStyleBackColor = True
        '
        'rbtnPosition
        '
        Me.rbtnPosition.AutoSize = True
        Me.rbtnPosition.Location = New System.Drawing.Point(6, 5)
        Me.rbtnPosition.Name = "rbtnPosition"
        Me.rbtnPosition.Size = New System.Drawing.Size(68, 17)
        Me.rbtnPosition.TabIndex = 2
        Me.rbtnPosition.TabStop = True
        Me.rbtnPosition.Text = "Position :"
        Me.rbtnPosition.UseVisualStyleBackColor = True
        '
        'btnAddLineItem
        '
        Me.btnAddLineItem.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddLineItem.Image = CType(resources.GetObject("btnAddLineItem.Image"), System.Drawing.Image)
        Me.btnAddLineItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAddLineItem.Location = New System.Drawing.Point(229, 83)
        Me.btnAddLineItem.Name = "btnAddLineItem"
        Me.btnAddLineItem.Size = New System.Drawing.Size(87, 25)
        Me.btnAddLineItem.TabIndex = 6
        Me.btnAddLineItem.Text = "&Add (&1)"
        Me.btnAddLineItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddLineItem.UseVisualStyleBackColor = True
        '
        'cbxEmployee
        '
        Me.cbxEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxEmployee.FormattingEnabled = True
        Me.cbxEmployee.Location = New System.Drawing.Point(119, 30)
        Me.cbxEmployee.Name = "cbxEmployee"
        Me.cbxEmployee.Size = New System.Drawing.Size(311, 21)
        Me.cbxEmployee.TabIndex = 5
        '
        'cbxPosition
        '
        Me.cbxPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxPosition.FormattingEnabled = True
        Me.cbxPosition.Location = New System.Drawing.Point(119, 3)
        Me.cbxPosition.Name = "cbxPosition"
        Me.cbxPosition.Size = New System.Drawing.Size(311, 21)
        Me.cbxPosition.TabIndex = 3
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(263, 59)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(29, 13)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "To : "
        '
        'rbtnEmployee
        '
        Me.rbtnEmployee.AutoSize = True
        Me.rbtnEmployee.Location = New System.Drawing.Point(6, 32)
        Me.rbtnEmployee.Name = "rbtnEmployee"
        Me.rbtnEmployee.Size = New System.Drawing.Size(77, 17)
        Me.rbtnEmployee.TabIndex = 4
        Me.rbtnEmployee.TabStop = True
        Me.rbtnEmployee.Text = "Employee :"
        Me.rbtnEmployee.UseVisualStyleBackColor = True
        '
        'txtAmountTo
        '
        Me.txtAmountTo.Location = New System.Drawing.Point(298, 57)
        Me.txtAmountTo.Name = "txtAmountTo"
        Me.txtAmountTo.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtAmountTo.Size = New System.Drawing.Size(132, 20)
        Me.txtAmountTo.TabIndex = 9
        Me.txtAmountTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(3, 59)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(110, 13)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Amount Level  From : "
        '
        'txtAmountFrom
        '
        Me.txtAmountFrom.Location = New System.Drawing.Point(119, 56)
        Me.txtAmountFrom.Name = "txtAmountFrom"
        Me.txtAmountFrom.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtAmountFrom.Size = New System.Drawing.Size(132, 20)
        Me.txtAmountFrom.TabIndex = 7
        Me.txtAmountFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.cbxSequenceLevel)
        Me.Panel3.Controls.Add(Me.cbxNumberOfApprover)
        Me.Panel3.Controls.Add(Me.Label8)
        Me.Panel3.Controls.Add(Me.rbtnMajority)
        Me.Panel3.Controls.Add(Me.rbtnAll)
        Me.Panel3.Controls.Add(Me.Label2)
        Me.Panel3.Controls.Add(Me.cbxDocumentType)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(3, 16)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(444, 95)
        Me.Panel3.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 70)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(115, 13)
        Me.Label3.TabIndex = 14
        Me.Label3.Text = "Number of approvers : "
        '
        'cbxSequenceLevel
        '
        Me.cbxSequenceLevel.BackColor = System.Drawing.SystemColors.Window
        Me.cbxSequenceLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxSequenceLevel.ForeColor = System.Drawing.Color.Black
        Me.cbxSequenceLevel.FormattingEnabled = True
        Me.cbxSequenceLevel.Location = New System.Drawing.Point(122, 40)
        Me.cbxSequenceLevel.Name = "cbxSequenceLevel"
        Me.cbxSequenceLevel.Size = New System.Drawing.Size(311, 21)
        Me.cbxSequenceLevel.TabIndex = 1
        '
        'cbxNumberOfApprover
        '
        Me.cbxNumberOfApprover.BackColor = System.Drawing.SystemColors.Window
        Me.cbxNumberOfApprover.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxNumberOfApprover.ForeColor = System.Drawing.Color.Black
        Me.cbxNumberOfApprover.FormattingEnabled = True
        Me.cbxNumberOfApprover.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9"})
        Me.cbxNumberOfApprover.Location = New System.Drawing.Point(301, 67)
        Me.cbxNumberOfApprover.Name = "cbxNumberOfApprover"
        Me.cbxNumberOfApprover.Size = New System.Drawing.Size(132, 21)
        Me.cbxNumberOfApprover.TabIndex = 14
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(6, 43)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(94, 13)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Sequence Level : "
        '
        'rbtnMajority
        '
        Me.rbtnMajority.AutoSize = True
        Me.rbtnMajority.Location = New System.Drawing.Point(203, 68)
        Me.rbtnMajority.Name = "rbtnMajority"
        Me.rbtnMajority.Size = New System.Drawing.Size(61, 17)
        Me.rbtnMajority.TabIndex = 13
        Me.rbtnMajority.TabStop = True
        Me.rbtnMajority.Text = "Majority"
        Me.rbtnMajority.UseVisualStyleBackColor = True
        '
        'rbtnAll
        '
        Me.rbtnAll.AutoSize = True
        Me.rbtnAll.Location = New System.Drawing.Point(142, 68)
        Me.rbtnAll.Name = "rbtnAll"
        Me.rbtnAll.Size = New System.Drawing.Size(36, 17)
        Me.rbtnAll.TabIndex = 12
        Me.rbtnAll.TabStop = True
        Me.rbtnAll.Text = "All"
        Me.rbtnAll.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(92, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Document Type : "
        '
        'cbxDocumentType
        '
        Me.cbxDocumentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxDocumentType.FormattingEnabled = True
        Me.cbxDocumentType.Location = New System.Drawing.Point(122, 13)
        Me.cbxDocumentType.Name = "cbxDocumentType"
        Me.cbxDocumentType.Size = New System.Drawing.Size(311, 21)
        Me.cbxDocumentType.TabIndex = 3
        '
        'Panel2
        '
        Me.Panel2.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel2.Location = New System.Drawing.Point(445, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(10, 648)
        Me.Panel2.TabIndex = 1
        Me.Panel2.TabStop = True
        '
        'gbxList
        '
        Me.gbxList.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.gbxList.Controls.Add(Me.pnlJobDetails)
        Me.gbxList.Cursor = System.Windows.Forms.Cursors.Default
        Me.gbxList.Dock = System.Windows.Forms.DockStyle.Left
        Me.gbxList.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.gbxList.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.gbxList.Location = New System.Drawing.Point(0, 0)
        Me.gbxList.Name = "gbxList"
        Me.gbxList.Size = New System.Drawing.Size(445, 648)
        Me.gbxList.TabIndex = 0
        Me.gbxList.TabStop = False
        Me.gbxList.Text = "List"
        '
        'pnlJobDetails
        '
        Me.pnlJobDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnlJobDetails.Controls.Add(Me.dgvList)
        Me.pnlJobDetails.Controls.Add(Me.pnlAdd)
        Me.pnlJobDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlJobDetails.Location = New System.Drawing.Point(3, 16)
        Me.pnlJobDetails.Name = "pnlJobDetails"
        Me.pnlJobDetails.Size = New System.Drawing.Size(439, 629)
        Me.pnlJobDetails.TabIndex = 4
        '
        'dgvList
        '
        Me.dgvList.AllowUserToAddRows = False
        Me.dgvList.AllowUserToDeleteRows = False
        Me.dgvList.AllowUserToOrderColumns = True
        Me.dgvList.AllowUserToResizeRows = False
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray
        Me.dgvList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvList.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvList.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ButtonFace
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvList.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgvList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvList.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvList.Location = New System.Drawing.Point(0, 45)
        Me.dgvList.MultiSelect = False
        Me.dgvList.Name = "dgvList"
        Me.dgvList.ReadOnly = True
        Me.dgvList.RowHeadersVisible = False
        Me.dgvList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvList.Size = New System.Drawing.Size(435, 580)
        Me.dgvList.TabIndex = 3
        '
        'pnlAdd
        '
        Me.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAdd.Controls.Add(Me.Label1)
        Me.pnlAdd.Controls.Add(Me.btnSearch)
        Me.pnlAdd.Controls.Add(Me.txtSearch)
        Me.pnlAdd.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlAdd.Location = New System.Drawing.Point(0, 0)
        Me.pnlAdd.Name = "pnlAdd"
        Me.pnlAdd.Size = New System.Drawing.Size(435, 45)
        Me.pnlAdd.TabIndex = 14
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
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.ToolStripSeparator1, Me.btnEdit, Me.btnDelete, Me.ToolStripSeparator4, Me.btnSave, Me.ToolStripSeparator2, Me.btnCancel, Me.ToolStripSeparator3, Me.btnClose})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(905, 27)
        Me.tsDescription.TabIndex = 0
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
        'frmApprovalMatrix
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBackground
        Me.ClientSize = New System.Drawing.Size(905, 675)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.tsDescription)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmApprovalMatrix"
        Me.Text = "Approval Matrix"
        Me.Panel1.ResumeLayout(False)
        Me.gbxDetails.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvLineItem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.gbxList.ResumeLayout(False)
        Me.pnlJobDetails.ResumeLayout(False)
        CType(Me.dgvList, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents pnlJobDetails As Panel
    Friend WithEvents dgvList As DataGridView
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents gbxDetails As GroupBox
    Friend WithEvents cbxDocumentType As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtAmountTo As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtAmountFrom As TextBox
    Friend WithEvents rbtnMajority As RadioButton
    Friend WithEvents rbtnAll As RadioButton
    Friend WithEvents Panel3 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label8 As Label
    Friend WithEvents rbtnPosition As RadioButton
    Friend WithEvents cbxEmployee As ComboBox
    Friend WithEvents rbtnEmployee As RadioButton
    Friend WithEvents cbxPosition As ComboBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents btnRemoveLineItem As Button
    Friend WithEvents btnAddLineItem As Button
    Friend WithEvents dgvLineItem As DataGridView
    Friend WithEvents cbxSequenceLevel As ComboBox
    Friend WithEvents cbxNumberOfApprover As ComboBox
    Friend WithEvents Label3 As Label
End Class
