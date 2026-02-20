<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Collection_Reciept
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Collection_Reciept))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.txtInoiceNumber = New System.Windows.Forms.Label()
        Me.lblInvoiceNumber = New System.Windows.Forms.Label()
        Me.btnRemoveSearchField = New System.Windows.Forms.Button()
        Me.btnAddSearchField = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblPayeeSignature = New System.Windows.Forms.Label()
        Me.rtbReceipt = New System.Windows.Forms.RichTextBox()
        Me.btnGenerateReceipt = New System.Windows.Forms.Button()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.txtReceiptNumber = New System.Windows.Forms.TextBox()
        Me.lblReceiptNumber = New System.Windows.Forms.Label()
        Me.dtpTransactionDate = New System.Windows.Forms.DateTimePicker()
        Me.lblTransactionDate = New System.Windows.Forms.Label()
        Me.txtPaymentMethod = New System.Windows.Forms.TextBox()
        Me.lblPaymentMethod = New System.Windows.Forms.Label()
        Me.txtAmountPaid = New System.Windows.Forms.TextBox()
        Me.lblAmountPaid = New System.Windows.Forms.Label()
        Me.txtPayeeAddress = New System.Windows.Forms.TextBox()
        Me.lblPayeeAddress = New System.Windows.Forms.Label()
        Me.txtPayeeName = New System.Windows.Forms.TextBox()
        Me.lblPayeeName = New System.Windows.Forms.Label()
        Me.txtPayerAddress = New System.Windows.Forms.TextBox()
        Me.lblPayerAddress = New System.Windows.Forms.Label()
        Me.txtPayerName = New System.Windows.Forms.TextBox()
        Me.lblPayerName = New System.Windows.Forms.Label()
        Me.pnlAttachment = New System.Windows.Forms.Panel()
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.gbxItem = New System.Windows.Forms.GroupBox()
        Me.pnlItems = New System.Windows.Forms.Panel()
        Me.dgItemList = New System.Windows.Forms.DataGridView()
        Me.gbxDetails = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.dgvSearchFields = New System.Windows.Forms.DataGridView()
        Me.pnlAdd = New System.Windows.Forms.Panel()
        Me.gbxList = New System.Windows.Forms.GroupBox()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsDescription = New System.Windows.Forms.ToolStrip()
        Me.btnAdd = New System.Windows.Forms.ToolStripButton()
        Me.btnEdit = New System.Windows.Forms.ToolStripButton()
        Me.btnDelete = New System.Windows.Forms.ToolStripButton()
        Me.btnSave = New System.Windows.Forms.ToolStripButton()
        Me.btnCancel = New System.Windows.Forms.ToolStripButton()
        Me.btnClose = New System.Windows.Forms.ToolStripButton()
        Me.Panel9.SuspendLayout()
        Me.pnlAttachment.SuspendLayout()
        CType(Me.AxAcroPDF1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tlsAttachment.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.gbxItem.SuspendLayout()
        Me.pnlItems.SuspendLayout()
        CType(Me.dgItemList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbxDetails.SuspendLayout()
        CType(Me.dgvSearchFields, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAdd.SuspendLayout()
        Me.gbxList.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.txtInoiceNumber)
        Me.Panel9.Controls.Add(Me.lblInvoiceNumber)
        Me.Panel9.Controls.Add(Me.btnRemoveSearchField)
        Me.Panel9.Controls.Add(Me.btnAddSearchField)
        Me.Panel9.Controls.Add(Me.Label2)
        Me.Panel9.Controls.Add(Me.lblPayeeSignature)
        Me.Panel9.Controls.Add(Me.rtbReceipt)
        Me.Panel9.Controls.Add(Me.btnGenerateReceipt)
        Me.Panel9.Controls.Add(Me.txtDescription)
        Me.Panel9.Controls.Add(Me.lblDescription)
        Me.Panel9.Controls.Add(Me.txtReceiptNumber)
        Me.Panel9.Controls.Add(Me.lblReceiptNumber)
        Me.Panel9.Controls.Add(Me.dtpTransactionDate)
        Me.Panel9.Controls.Add(Me.lblTransactionDate)
        Me.Panel9.Controls.Add(Me.txtPaymentMethod)
        Me.Panel9.Controls.Add(Me.lblPaymentMethod)
        Me.Panel9.Controls.Add(Me.txtAmountPaid)
        Me.Panel9.Controls.Add(Me.lblAmountPaid)
        Me.Panel9.Controls.Add(Me.txtPayeeAddress)
        Me.Panel9.Controls.Add(Me.lblPayeeAddress)
        Me.Panel9.Controls.Add(Me.txtPayeeName)
        Me.Panel9.Controls.Add(Me.lblPayeeName)
        Me.Panel9.Controls.Add(Me.txtPayerAddress)
        Me.Panel9.Controls.Add(Me.lblPayerAddress)
        Me.Panel9.Controls.Add(Me.txtPayerName)
        Me.Panel9.Controls.Add(Me.lblPayerName)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel9.Location = New System.Drawing.Point(0, 0)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(385, 605)
        Me.Panel9.TabIndex = 23
        '
        'txtInoiceNumber
        '
        Me.txtInoiceNumber.AutoSize = True
        Me.txtInoiceNumber.Font = New System.Drawing.Font("Modern No. 20", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInoiceNumber.ForeColor = System.Drawing.Color.Red
        Me.txtInoiceNumber.Location = New System.Drawing.Point(283, 73)
        Me.txtInoiceNumber.Name = "txtInoiceNumber"
        Me.txtInoiceNumber.Size = New System.Drawing.Size(92, 31)
        Me.txtInoiceNumber.TabIndex = 109
        Me.txtInoiceNumber.Text = "000001"
        '
        'lblInvoiceNumber
        '
        Me.lblInvoiceNumber.AutoSize = True
        Me.lblInvoiceNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInvoiceNumber.Location = New System.Drawing.Point(238, 78)
        Me.lblInvoiceNumber.Name = "lblInvoiceNumber"
        Me.lblInvoiceNumber.Size = New System.Drawing.Size(48, 25)
        Me.lblInvoiceNumber.TabIndex = 108
        Me.lblInvoiceNumber.Text = "No."
        '
        'btnRemoveSearchField
        '
        Me.btnRemoveSearchField.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveSearchField.Image = CType(resources.GetObject("btnRemoveSearchField.Image"), System.Drawing.Image)
        Me.btnRemoveSearchField.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemoveSearchField.Location = New System.Drawing.Point(271, 574)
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
        Me.btnAddSearchField.Location = New System.Drawing.Point(178, 574)
        Me.btnAddSearchField.Name = "btnAddSearchField"
        Me.btnAddSearchField.Size = New System.Drawing.Size(87, 25)
        Me.btnAddSearchField.TabIndex = 12
        Me.btnAddSearchField.Text = "&Add (&1)"
        Me.btnAddSearchField.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddSearchField.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(93, 27)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(228, 29)
        Me.Label2.TabIndex = 42
        Me.Label2.Text = "Collection Reciept"
        '
        'lblPayeeSignature
        '
        Me.lblPayeeSignature.AutoSize = True
        Me.lblPayeeSignature.Location = New System.Drawing.Point(150, 554)
        Me.lblPayeeSignature.Name = "lblPayeeSignature"
        Me.lblPayeeSignature.Size = New System.Drawing.Size(88, 13)
        Me.lblPayeeSignature.TabIndex = 41
        Me.lblPayeeSignature.Text = "Payee Signature:"
        '
        'rtbReceipt
        '
        Me.rtbReceipt.Location = New System.Drawing.Point(45, 470)
        Me.rtbReceipt.Name = "rtbReceipt"
        Me.rtbReceipt.ReadOnly = True
        Me.rtbReceipt.Size = New System.Drawing.Size(308, 81)
        Me.rtbReceipt.TabIndex = 40
        Me.rtbReceipt.Text = ""
        '
        'btnGenerateReceipt
        '
        Me.btnGenerateReceipt.Location = New System.Drawing.Point(153, 406)
        Me.btnGenerateReceipt.Name = "btnGenerateReceipt"
        Me.btnGenerateReceipt.Size = New System.Drawing.Size(200, 23)
        Me.btnGenerateReceipt.TabIndex = 39
        Me.btnGenerateReceipt.Text = "Generate Receipt"
        Me.btnGenerateReceipt.UseVisualStyleBackColor = True
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(153, 340)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(200, 60)
        Me.txtDescription.TabIndex = 38
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Location = New System.Drawing.Point(45, 343)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(63, 13)
        Me.lblDescription.TabIndex = 37
        Me.lblDescription.Text = "Description:"
        '
        'txtReceiptNumber
        '
        Me.txtReceiptNumber.Location = New System.Drawing.Point(153, 315)
        Me.txtReceiptNumber.Name = "txtReceiptNumber"
        Me.txtReceiptNumber.ReadOnly = True
        Me.txtReceiptNumber.Size = New System.Drawing.Size(200, 20)
        Me.txtReceiptNumber.TabIndex = 36
        '
        'lblReceiptNumber
        '
        Me.lblReceiptNumber.AutoSize = True
        Me.lblReceiptNumber.Location = New System.Drawing.Point(45, 318)
        Me.lblReceiptNumber.Name = "lblReceiptNumber"
        Me.lblReceiptNumber.Size = New System.Drawing.Size(87, 13)
        Me.lblReceiptNumber.TabIndex = 35
        Me.lblReceiptNumber.Text = "Receipt Number:"
        '
        'dtpTransactionDate
        '
        Me.dtpTransactionDate.Location = New System.Drawing.Point(153, 285)
        Me.dtpTransactionDate.Name = "dtpTransactionDate"
        Me.dtpTransactionDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpTransactionDate.TabIndex = 34
        '
        'lblTransactionDate
        '
        Me.lblTransactionDate.AutoSize = True
        Me.lblTransactionDate.Location = New System.Drawing.Point(45, 288)
        Me.lblTransactionDate.Name = "lblTransactionDate"
        Me.lblTransactionDate.Size = New System.Drawing.Size(92, 13)
        Me.lblTransactionDate.TabIndex = 33
        Me.lblTransactionDate.Text = "Transaction Date:"
        '
        'txtPaymentMethod
        '
        Me.txtPaymentMethod.Location = New System.Drawing.Point(153, 251)
        Me.txtPaymentMethod.Name = "txtPaymentMethod"
        Me.txtPaymentMethod.Size = New System.Drawing.Size(200, 20)
        Me.txtPaymentMethod.TabIndex = 32
        '
        'lblPaymentMethod
        '
        Me.lblPaymentMethod.AutoSize = True
        Me.lblPaymentMethod.Location = New System.Drawing.Point(45, 254)
        Me.lblPaymentMethod.Name = "lblPaymentMethod"
        Me.lblPaymentMethod.Size = New System.Drawing.Size(90, 13)
        Me.lblPaymentMethod.TabIndex = 31
        Me.lblPaymentMethod.Text = "Payment Method:"
        '
        'txtAmountPaid
        '
        Me.txtAmountPaid.Location = New System.Drawing.Point(153, 225)
        Me.txtAmountPaid.Name = "txtAmountPaid"
        Me.txtAmountPaid.Size = New System.Drawing.Size(200, 20)
        Me.txtAmountPaid.TabIndex = 30
        '
        'lblAmountPaid
        '
        Me.lblAmountPaid.AutoSize = True
        Me.lblAmountPaid.Location = New System.Drawing.Point(45, 228)
        Me.lblAmountPaid.Name = "lblAmountPaid"
        Me.lblAmountPaid.Size = New System.Drawing.Size(70, 13)
        Me.lblAmountPaid.TabIndex = 29
        Me.lblAmountPaid.Text = "Amount Paid:"
        '
        'txtPayeeAddress
        '
        Me.txtPayeeAddress.Location = New System.Drawing.Point(153, 199)
        Me.txtPayeeAddress.Name = "txtPayeeAddress"
        Me.txtPayeeAddress.Size = New System.Drawing.Size(200, 20)
        Me.txtPayeeAddress.TabIndex = 28
        '
        'lblPayeeAddress
        '
        Me.lblPayeeAddress.AutoSize = True
        Me.lblPayeeAddress.Location = New System.Drawing.Point(45, 202)
        Me.lblPayeeAddress.Name = "lblPayeeAddress"
        Me.lblPayeeAddress.Size = New System.Drawing.Size(81, 13)
        Me.lblPayeeAddress.TabIndex = 27
        Me.lblPayeeAddress.Text = "Payee Address:"
        '
        'txtPayeeName
        '
        Me.txtPayeeName.Location = New System.Drawing.Point(153, 173)
        Me.txtPayeeName.Name = "txtPayeeName"
        Me.txtPayeeName.Size = New System.Drawing.Size(200, 20)
        Me.txtPayeeName.TabIndex = 26
        '
        'lblPayeeName
        '
        Me.lblPayeeName.AutoSize = True
        Me.lblPayeeName.Location = New System.Drawing.Point(45, 176)
        Me.lblPayeeName.Name = "lblPayeeName"
        Me.lblPayeeName.Size = New System.Drawing.Size(71, 13)
        Me.lblPayeeName.TabIndex = 25
        Me.lblPayeeName.Text = "Payee Name:"
        '
        'txtPayerAddress
        '
        Me.txtPayerAddress.Location = New System.Drawing.Point(153, 147)
        Me.txtPayerAddress.Name = "txtPayerAddress"
        Me.txtPayerAddress.Size = New System.Drawing.Size(200, 20)
        Me.txtPayerAddress.TabIndex = 24
        '
        'lblPayerAddress
        '
        Me.lblPayerAddress.AutoSize = True
        Me.lblPayerAddress.Location = New System.Drawing.Point(45, 150)
        Me.lblPayerAddress.Name = "lblPayerAddress"
        Me.lblPayerAddress.Size = New System.Drawing.Size(78, 13)
        Me.lblPayerAddress.TabIndex = 23
        Me.lblPayerAddress.Text = "Payer Address:"
        '
        'txtPayerName
        '
        Me.txtPayerName.Location = New System.Drawing.Point(153, 121)
        Me.txtPayerName.Name = "txtPayerName"
        Me.txtPayerName.Size = New System.Drawing.Size(200, 20)
        Me.txtPayerName.TabIndex = 22
        '
        'lblPayerName
        '
        Me.lblPayerName.AutoSize = True
        Me.lblPayerName.Location = New System.Drawing.Point(45, 124)
        Me.lblPayerName.Name = "lblPayerName"
        Me.lblPayerName.Size = New System.Drawing.Size(68, 13)
        Me.lblPayerName.TabIndex = 21
        Me.lblPayerName.Text = "Payer Name:"
        '
        'pnlAttachment
        '
        Me.pnlAttachment.Controls.Add(Me.AxAcroPDF1)
        Me.pnlAttachment.Controls.Add(Me.PictureBox1)
        Me.pnlAttachment.Controls.Add(Me.Panel6)
        Me.pnlAttachment.Controls.Add(Me.dgvAttachment)
        Me.pnlAttachment.Controls.Add(Me.tlsAttachment)
        Me.pnlAttachment.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlAttachment.Location = New System.Drawing.Point(395, 0)
        Me.pnlAttachment.Name = "pnlAttachment"
        Me.pnlAttachment.Size = New System.Drawing.Size(368, 873)
        Me.pnlAttachment.TabIndex = 6
        '
        'AxAcroPDF1
        '
        Me.AxAcroPDF1.Dock = System.Windows.Forms.DockStyle.Top
        Me.AxAcroPDF1.Enabled = True
        Me.AxAcroPDF1.Location = New System.Drawing.Point(0, 271)
        Me.AxAcroPDF1.Name = "AxAcroPDF1"
        Me.AxAcroPDF1.OcxState = CType(resources.GetObject("AxAcroPDF1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxAcroPDF1.Size = New System.Drawing.Size(368, 310)
        Me.AxAcroPDF1.TabIndex = 40
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.PictureBox1.Location = New System.Drawing.Point(0, 142)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(368, 129)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 39
        Me.PictureBox1.TabStop = False
        '
        'Panel6
        '
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 132)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(368, 10)
        Me.Panel6.TabIndex = 8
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
        Me.dgvAttachment.Dock = System.Windows.Forms.DockStyle.Top
        Me.dgvAttachment.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvAttachment.Location = New System.Drawing.Point(0, 27)
        Me.dgvAttachment.Name = "dgvAttachment"
        Me.dgvAttachment.ReadOnly = True
        Me.dgvAttachment.RowHeadersVisible = False
        Me.dgvAttachment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvAttachment.Size = New System.Drawing.Size(368, 105)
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
        Me.tlsAttachment.Size = New System.Drawing.Size(368, 27)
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
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.Controls.Add(Me.pnlAttachment)
        Me.Panel1.Controls.Add(Me.Panel7)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 16)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(780, 835)
        Me.Panel1.TabIndex = 0
        '
        'Panel7
        '
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel7.Location = New System.Drawing.Point(385, 0)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(10, 873)
        Me.Panel7.TabIndex = 7
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.gbxItem)
        Me.Panel4.Controls.Add(Me.Panel9)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(385, 873)
        Me.Panel4.TabIndex = 5
        '
        'gbxItem
        '
        Me.gbxItem.Controls.Add(Me.pnlItems)
        Me.gbxItem.Dock = System.Windows.Forms.DockStyle.Top
        Me.gbxItem.Location = New System.Drawing.Point(0, 605)
        Me.gbxItem.Name = "gbxItem"
        Me.gbxItem.Size = New System.Drawing.Size(385, 383)
        Me.gbxItem.TabIndex = 22
        Me.gbxItem.TabStop = False
        Me.gbxItem.Text = "Item Details"
        '
        'pnlItems
        '
        Me.pnlItems.Controls.Add(Me.dgItemList)
        Me.pnlItems.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlItems.Location = New System.Drawing.Point(3, 16)
        Me.pnlItems.Name = "pnlItems"
        Me.pnlItems.Size = New System.Drawing.Size(379, 196)
        Me.pnlItems.TabIndex = 0
        '
        'dgItemList
        '
        Me.dgItemList.AllowUserToAddRows = False
        Me.dgItemList.AllowUserToDeleteRows = False
        Me.dgItemList.AllowUserToOrderColumns = True
        Me.dgItemList.AllowUserToResizeRows = False
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.LightGray
        Me.dgItemList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle2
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
        Me.dgItemList.Size = New System.Drawing.Size(379, 196)
        Me.dgItemList.TabIndex = 8
        '
        'gbxDetails
        '
        Me.gbxDetails.Controls.Add(Me.Panel1)
        Me.gbxDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbxDetails.Location = New System.Drawing.Point(457, 27)
        Me.gbxDetails.Name = "gbxDetails"
        Me.gbxDetails.Size = New System.Drawing.Size(786, 854)
        Me.gbxDetails.TabIndex = 7
        Me.gbxDetails.TabStop = False
        Me.gbxDetails.Text = "Details"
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
        'dgvSearchFields
        '
        Me.dgvSearchFields.AllowUserToAddRows = False
        Me.dgvSearchFields.AllowUserToDeleteRows = False
        Me.dgvSearchFields.AllowUserToOrderColumns = True
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray
        Me.dgvSearchFields.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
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
        Me.dgvSearchFields.Size = New System.Drawing.Size(451, 790)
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
        'gbxList
        '
        Me.gbxList.Controls.Add(Me.dgvSearchFields)
        Me.gbxList.Controls.Add(Me.pnlAdd)
        Me.gbxList.Dock = System.Windows.Forms.DockStyle.Left
        Me.gbxList.Location = New System.Drawing.Point(0, 27)
        Me.gbxList.Name = "gbxList"
        Me.gbxList.Size = New System.Drawing.Size(457, 854)
        Me.gbxList.TabIndex = 6
        Me.gbxList.TabStop = False
        Me.gbxList.Text = "List"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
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
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
        '
        'tsDescription
        '
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.ToolStripSeparator1, Me.btnEdit, Me.btnDelete, Me.ToolStripSeparator4, Me.btnSave, Me.ToolStripSeparator2, Me.btnCancel, Me.ToolStripSeparator3, Me.btnClose})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(1243, 27)
        Me.tsDescription.TabIndex = 5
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
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(66, 24)
        Me.btnSave.Text = "&SAVE"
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
        'btnClose
        '
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 24)
        Me.btnClose.Text = "CL&OSE"
        '
        'Collection_Reciept
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1243, 881)
        Me.Controls.Add(Me.gbxDetails)
        Me.Controls.Add(Me.gbxList)
        Me.Controls.Add(Me.tsDescription)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Collection_Reciept"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Collection Reciept"
        Me.Panel9.ResumeLayout(False)
        Me.Panel9.PerformLayout()
        Me.pnlAttachment.ResumeLayout(False)
        Me.pnlAttachment.PerformLayout()
        CType(Me.AxAcroPDF1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvAttachment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tlsAttachment.ResumeLayout(False)
        Me.tlsAttachment.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.gbxItem.ResumeLayout(False)
        Me.pnlItems.ResumeLayout(False)
        CType(Me.dgItemList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbxDetails.ResumeLayout(False)
        CType(Me.dgvSearchFields, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAdd.ResumeLayout(False)
        Me.pnlAdd.PerformLayout()
        Me.gbxList.ResumeLayout(False)
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel9 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents pnlAttachment As Panel
    Friend WithEvents AxAcroPDF1 As AxAcroPDFLib.AxAcroPDF
    Friend WithEvents Panel6 As Panel
    Friend WithEvents dgvAttachment As DataGridView
    Friend WithEvents tlsAttachment As ToolStrip
    Friend WithEvents ToolStripLabel3 As ToolStripLabel
    Friend WithEvents btnDownloadFile As ToolStripButton
    Friend WithEvents btnRemoveFile As ToolStripButton
    Friend WithEvents btnAttachFile As ToolStripButton
    Friend WithEvents lblFileName As ToolStripLabel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents gbxItem As GroupBox
    Friend WithEvents pnlItems As Panel
    Friend WithEvents btnRemoveSearchField As Button
    Friend WithEvents btnAddSearchField As Button
    Friend WithEvents gbxDetails As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents dgvSearchFields As DataGridView
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents gbxList As GroupBox
    Friend WithEvents btnClose As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents btnCancel As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents btnSave As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents btnDelete As ToolStripButton
    Friend WithEvents btnEdit As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnAdd As ToolStripButton
    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents lblPayeeSignature As Label
    Friend WithEvents rtbReceipt As RichTextBox
    Friend WithEvents btnGenerateReceipt As Button
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents lblDescription As Label
    Friend WithEvents txtReceiptNumber As TextBox
    Friend WithEvents lblReceiptNumber As Label
    Friend WithEvents dtpTransactionDate As DateTimePicker
    Friend WithEvents lblTransactionDate As Label
    Friend WithEvents txtPaymentMethod As TextBox
    Friend WithEvents lblPaymentMethod As Label
    Friend WithEvents txtAmountPaid As TextBox
    Friend WithEvents lblAmountPaid As Label
    Friend WithEvents txtPayeeAddress As TextBox
    Friend WithEvents lblPayeeAddress As Label
    Friend WithEvents txtPayeeName As TextBox
    Friend WithEvents lblPayeeName As Label
    Friend WithEvents txtPayerAddress As TextBox
    Friend WithEvents lblPayerAddress As Label
    Friend WithEvents txtPayerName As TextBox
    Friend WithEvents lblPayerName As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents dgItemList As DataGridView
    Friend WithEvents txtInoiceNumber As Label
    Friend WithEvents lblInvoiceNumber As Label
End Class
