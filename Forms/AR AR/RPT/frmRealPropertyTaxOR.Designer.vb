<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmRealPropertyTaxOR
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRealPropertyTaxOR))
        Me.dgvTransactionList = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtMunicipality = New System.Windows.Forms.TextBox()
        Me.txtPreviousPayment = New System.Windows.Forms.TextBox()
        Me.txtReceivedFrom = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtCheckNumber = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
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
        Me.dgvPropertyList = New System.Windows.Forms.DataGridView()
        Me.cbxOwner = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.dgvOwnedPropertyList = New System.Windows.Forms.DataGridView()
        Me.btnRemoveProperty = New System.Windows.Forms.Button()
        Me.dgvCurrentYear = New System.Windows.Forms.DataGridView()
        Me.dgvPayment = New System.Windows.Forms.DataGridView()
        Me.txtGrandTotal = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtAmountReceived = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtAmountInWords = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.rdbInstallment = New System.Windows.Forms.RadioButton()
        Me.rdbFullPayment = New System.Windows.Forms.RadioButton()
        Me.chbxAdvance = New System.Windows.Forms.CheckBox()
        Me.txtAdvance = New System.Windows.Forms.TextBox()
        CType(Me.dgvTransactionList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tsDescription.SuspendLayout()
        CType(Me.dgvPropertyList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvOwnedPropertyList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCurrentYear, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvTransactionList
        '
        Me.dgvTransactionList.AllowUserToAddRows = False
        Me.dgvTransactionList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTransactionList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.dgvTransactionList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransactionList.Location = New System.Drawing.Point(2, 31)
        Me.dgvTransactionList.Name = "dgvTransactionList"
        Me.dgvTransactionList.ReadOnly = True
        Me.dgvTransactionList.RowHeadersVisible = False
        Me.dgvTransactionList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTransactionList.Size = New System.Drawing.Size(262, 678)
        Me.dgvTransactionList.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.ForeColor = System.Drawing.SystemColors.Control
        Me.Label1.Location = New System.Drawing.Point(267, 34)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Municipality"
        '
        'txtMunicipality
        '
        Me.txtMunicipality.Location = New System.Drawing.Point(270, 50)
        Me.txtMunicipality.Name = "txtMunicipality"
        Me.txtMunicipality.Size = New System.Drawing.Size(182, 20)
        Me.txtMunicipality.TabIndex = 2
        '
        'txtPreviousPayment
        '
        Me.txtPreviousPayment.Location = New System.Drawing.Point(643, 50)
        Me.txtPreviousPayment.Name = "txtPreviousPayment"
        Me.txtPreviousPayment.Size = New System.Drawing.Size(170, 20)
        Me.txtPreviousPayment.TabIndex = 3
        '
        'txtReceivedFrom
        '
        Me.txtReceivedFrom.Location = New System.Drawing.Point(826, 50)
        Me.txtReceivedFrom.Name = "txtReceivedFrom"
        Me.txtReceivedFrom.Size = New System.Drawing.Size(170, 20)
        Me.txtReceivedFrom.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.ForeColor = System.Drawing.SystemColors.Control
        Me.Label3.Location = New System.Drawing.Point(647, 34)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(92, 13)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Previous Payment"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.ForeColor = System.Drawing.SystemColors.Control
        Me.Label4.Location = New System.Drawing.Point(830, 34)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 13)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Received From"
        '
        'txtCheckNumber
        '
        Me.txtCheckNumber.Location = New System.Drawing.Point(462, 50)
        Me.txtCheckNumber.Name = "txtCheckNumber"
        Me.txtCheckNumber.Size = New System.Drawing.Size(170, 20)
        Me.txtCheckNumber.TabIndex = 13
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.ForeColor = System.Drawing.SystemColors.Control
        Me.Label7.Location = New System.Drawing.Point(470, 34)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(126, 13)
        Me.Label7.TabIndex = 15
        Me.Label7.Text = "Check Number(Optional):"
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
        Me.tsDescription.Size = New System.Drawing.Size(1008, 27)
        Me.tsDescription.TabIndex = 29
        Me.tsDescription.Text = "ToolStrip2"
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.SystemColors.ControlLightLight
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
        Me.btnEdit.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(62, 24)
        Me.btnEdit.Text = "&EDIT"
        '
        'btnDelete
        '
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.SystemColors.ControlLightLight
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
        Me.btnSave.ForeColor = System.Drawing.SystemColors.ControlLightLight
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
        Me.btnCancel.ForeColor = System.Drawing.SystemColors.ControlLight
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
        Me.btnClose.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 24)
        Me.btnClose.Text = "CL&OSE"
        '
        'dgvPropertyList
        '
        Me.dgvPropertyList.AllowUserToAddRows = False
        Me.dgvPropertyList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPropertyList.Location = New System.Drawing.Point(467, 139)
        Me.dgvPropertyList.Name = "dgvPropertyList"
        Me.dgvPropertyList.ReadOnly = True
        Me.dgvPropertyList.RowHeadersVisible = False
        Me.dgvPropertyList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPropertyList.Size = New System.Drawing.Size(531, 160)
        Me.dgvPropertyList.TabIndex = 30
        '
        'cbxOwner
        '
        Me.cbxOwner.FormattingEnabled = True
        Me.cbxOwner.Location = New System.Drawing.Point(270, 112)
        Me.cbxOwner.Name = "cbxOwner"
        Me.cbxOwner.Size = New System.Drawing.Size(182, 21)
        Me.cbxOwner.TabIndex = 33
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.ForeColor = System.Drawing.SystemColors.Control
        Me.Label5.Location = New System.Drawing.Point(276, 96)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(41, 13)
        Me.Label5.TabIndex = 34
        Me.Label5.Text = "Owner:"
        '
        'dgvOwnedPropertyList
        '
        Me.dgvOwnedPropertyList.AllowUserToAddRows = False
        Me.dgvOwnedPropertyList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvOwnedPropertyList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.dgvOwnedPropertyList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvOwnedPropertyList.Location = New System.Drawing.Point(279, 139)
        Me.dgvOwnedPropertyList.Name = "dgvOwnedPropertyList"
        Me.dgvOwnedPropertyList.ReadOnly = True
        Me.dgvOwnedPropertyList.RowHeadersVisible = False
        Me.dgvOwnedPropertyList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvOwnedPropertyList.Size = New System.Drawing.Size(182, 160)
        Me.dgvOwnedPropertyList.TabIndex = 35
        '
        'btnRemoveProperty
        '
        Me.btnRemoveProperty.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveProperty.Image = CType(resources.GetObject("btnRemoveProperty.Image"), System.Drawing.Image)
        Me.btnRemoveProperty.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemoveProperty.Location = New System.Drawing.Point(918, 105)
        Me.btnRemoveProperty.Name = "btnRemoveProperty"
        Me.btnRemoveProperty.Size = New System.Drawing.Size(80, 28)
        Me.btnRemoveProperty.TabIndex = 38
        Me.btnRemoveProperty.Text = "Delete"
        Me.btnRemoveProperty.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRemoveProperty.UseVisualStyleBackColor = True
        '
        'dgvCurrentYear
        '
        Me.dgvCurrentYear.AllowUserToAddRows = False
        Me.dgvCurrentYear.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCurrentYear.Location = New System.Drawing.Point(8, 32)
        Me.dgvCurrentYear.Name = "dgvCurrentYear"
        Me.dgvCurrentYear.ReadOnly = True
        Me.dgvCurrentYear.RowHeadersVisible = False
        Me.dgvCurrentYear.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCurrentYear.Size = New System.Drawing.Size(508, 167)
        Me.dgvCurrentYear.TabIndex = 39
        '
        'dgvPayment
        '
        Me.dgvPayment.AllowUserToAddRows = False
        Me.dgvPayment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPayment.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.dgvPayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPayment.Location = New System.Drawing.Point(522, 32)
        Me.dgvPayment.Name = "dgvPayment"
        Me.dgvPayment.ReadOnly = True
        Me.dgvPayment.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.dgvPayment.RowHeadersVisible = False
        Me.dgvPayment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPayment.Size = New System.Drawing.Size(204, 167)
        Me.dgvPayment.TabIndex = 42
        '
        'txtGrandTotal
        '
        Me.txtGrandTotal.Location = New System.Drawing.Point(886, 529)
        Me.txtGrandTotal.Name = "txtGrandTotal"
        Me.txtGrandTotal.Size = New System.Drawing.Size(114, 20)
        Me.txtGrandTotal.TabIndex = 43
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(783, 533)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(102, 13)
        Me.Label2.TabIndex = 44
        Me.Label2.Text = "Remaining Balance:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(278, 529)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(95, 13)
        Me.Label6.TabIndex = 46
        Me.Label6.Text = "Amount Received:"
        '
        'txtAmountReceived
        '
        Me.txtAmountReceived.Location = New System.Drawing.Point(375, 529)
        Me.txtAmountReceived.Name = "txtAmountReceived"
        Me.txtAmountReceived.Size = New System.Drawing.Size(136, 20)
        Me.txtAmountReceived.TabIndex = 45
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(278, 562)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(89, 13)
        Me.Label8.TabIndex = 48
        Me.Label8.Text = "Amount In Words"
        '
        'txtAmountInWords
        '
        Me.txtAmountInWords.Location = New System.Drawing.Point(375, 558)
        Me.txtAmountInWords.Name = "txtAmountInWords"
        Me.txtAmountInWords.Size = New System.Drawing.Size(623, 20)
        Me.txtAmountInWords.TabIndex = 47
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI Black", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.SystemColors.Desktop
        Me.Label9.Location = New System.Drawing.Point(12, 3)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(88, 17)
        Me.Label9.TabIndex = 49
        Me.Label9.Text = "Current Year"
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.dgvPayment)
        Me.Panel1.Controls.Add(Me.dgvCurrentYear)
        Me.Panel1.Location = New System.Drawing.Point(270, 305)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(733, 206)
        Me.Panel1.TabIndex = 50
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
        Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button1.Location = New System.Drawing.Point(436, 3)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(80, 28)
        Me.Button1.TabIndex = 50
        Me.Button1.Text = "Delete"
        Me.Button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button1.UseVisualStyleBackColor = True
        '
        'rdbInstallment
        '
        Me.rdbInstallment.AutoSize = True
        Me.rdbInstallment.Location = New System.Drawing.Point(517, 535)
        Me.rdbInstallment.Name = "rdbInstallment"
        Me.rdbInstallment.Size = New System.Drawing.Size(75, 17)
        Me.rdbInstallment.TabIndex = 51
        Me.rdbInstallment.TabStop = True
        Me.rdbInstallment.Text = "Installment"
        Me.rdbInstallment.UseVisualStyleBackColor = True
        '
        'rdbFullPayment
        '
        Me.rdbFullPayment.AutoSize = True
        Me.rdbFullPayment.Location = New System.Drawing.Point(517, 517)
        Me.rdbFullPayment.Name = "rdbFullPayment"
        Me.rdbFullPayment.Size = New System.Drawing.Size(41, 17)
        Me.rdbFullPayment.TabIndex = 52
        Me.rdbFullPayment.TabStop = True
        Me.rdbFullPayment.Text = "Full"
        Me.rdbFullPayment.UseVisualStyleBackColor = True
        '
        'chbxAdvance
        '
        Me.chbxAdvance.AutoSize = True
        Me.chbxAdvance.Location = New System.Drawing.Point(626, 511)
        Me.chbxAdvance.Name = "chbxAdvance"
        Me.chbxAdvance.Size = New System.Drawing.Size(69, 17)
        Me.chbxAdvance.TabIndex = 55
        Me.chbxAdvance.Text = "Advance"
        Me.chbxAdvance.UseVisualStyleBackColor = True
        '
        'txtAdvance
        '
        Me.txtAdvance.Enabled = False
        Me.txtAdvance.Location = New System.Drawing.Point(614, 529)
        Me.txtAdvance.Name = "txtAdvance"
        Me.txtAdvance.Size = New System.Drawing.Size(150, 20)
        Me.txtAdvance.TabIndex = 56
        '
        'frmRealPropertyTaxOR
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.ClientSize = New System.Drawing.Size(1008, 608)
        Me.Controls.Add(Me.txtAdvance)
        Me.Controls.Add(Me.chbxAdvance)
        Me.Controls.Add(Me.rdbFullPayment)
        Me.Controls.Add(Me.rdbInstallment)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtAmountInWords)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtAmountReceived)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtGrandTotal)
        Me.Controls.Add(Me.btnRemoveProperty)
        Me.Controls.Add(Me.dgvOwnedPropertyList)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.cbxOwner)
        Me.Controls.Add(Me.dgvPropertyList)
        Me.Controls.Add(Me.tsDescription)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtCheckNumber)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtReceivedFrom)
        Me.Controls.Add(Me.txtPreviousPayment)
        Me.Controls.Add(Me.txtMunicipality)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvTransactionList)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmRealPropertyTaxOR"
        Me.Text = "Real Property Tax OR"
        CType(Me.dgvTransactionList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        CType(Me.dgvPropertyList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvOwnedPropertyList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCurrentYear, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvPayment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvTransactionList As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents txtMunicipality As TextBox
    Friend WithEvents txtPreviousPayment As TextBox
    Friend WithEvents txtReceivedFrom As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtCheckNumber As TextBox
    Friend WithEvents Label7 As Label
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
    Friend WithEvents dgvPropertyList As DataGridView
    Friend WithEvents cbxOwner As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents dgvOwnedPropertyList As DataGridView
    Friend WithEvents btnRemoveProperty As Button
    Friend WithEvents dgvCurrentYear As DataGridView
    Friend WithEvents dgvPayment As DataGridView
    Friend WithEvents txtGrandTotal As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtAmountReceived As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtAmountInWords As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents rdbInstallment As RadioButton
    Friend WithEvents rdbFullPayment As RadioButton
    Friend WithEvents chbxAdvance As CheckBox
    Friend WithEvents txtAdvance As TextBox
End Class
