<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmBaseUnitValue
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBaseUnitValue))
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
        Me.dgvSearchfield = New System.Windows.Forms.DataGridView()
        Me.lblActualUse = New System.Windows.Forms.Label()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.txtLocation = New System.Windows.Forms.TextBox()
        Me.lblUnit = New System.Windows.Forms.Label()
        Me.cbxUnit = New System.Windows.Forms.ComboBox()
        Me.cbxClassification = New System.Windows.Forms.ComboBox()
        Me.lblPropertyClass = New System.Windows.Forms.Label()
        Me.pnlClass = New System.Windows.Forms.Panel()
        Me.cbxSubClassification = New System.Windows.Forms.ComboBox()
        Me.lblClass = New System.Windows.Forms.Label()
        Me.txtUnitValue = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pnlInput = New System.Windows.Forms.FlowLayoutPanel()
        Me.txtActualUse = New System.Windows.Forms.TextBox()
        Me.cbxGeneralRevision = New System.Windows.Forms.ComboBox()
        Me.lblGeneralRevision = New System.Windows.Forms.Label()
        Me.tsDescription.SuspendLayout()
        CType(Me.dgvSearchfield, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlClass.SuspendLayout()
        Me.pnlInput.SuspendLayout()
        Me.SuspendLayout()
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
        Me.tsDescription.Size = New System.Drawing.Size(745, 27)
        Me.tsDescription.TabIndex = 30
        Me.tsDescription.Text = "ToolStrip2"
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.SystemColors.ControlLight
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
        Me.btnEdit.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(62, 24)
        Me.btnEdit.Text = "&EDIT"
        '
        'btnDelete
        '
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.SystemColors.ControlLight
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
        Me.btnClose.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 24)
        Me.btnClose.Text = "CL&OSE"
        '
        'dgvSearchfield
        '
        Me.dgvSearchfield.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvSearchfield.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.dgvSearchfield.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSearchfield.Dock = System.Windows.Forms.DockStyle.Left
        Me.dgvSearchfield.Location = New System.Drawing.Point(0, 27)
        Me.dgvSearchfield.Name = "dgvSearchfield"
        Me.dgvSearchfield.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSearchfield.Size = New System.Drawing.Size(469, 423)
        Me.dgvSearchfield.TabIndex = 59
        '
        'lblActualUse
        '
        Me.lblActualUse.AutoSize = True
        Me.lblActualUse.Location = New System.Drawing.Point(3, 40)
        Me.lblActualUse.Name = "lblActualUse"
        Me.lblActualUse.Size = New System.Drawing.Size(62, 13)
        Me.lblActualUse.TabIndex = 62
        Me.lblActualUse.Text = "Actual Use:"
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Location = New System.Drawing.Point(3, 137)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(119, 13)
        Me.lblDescription.TabIndex = 73
        Me.lblDescription.Text = "Location or Description:"
        '
        'txtLocation
        '
        Me.txtLocation.Location = New System.Drawing.Point(3, 153)
        Me.txtLocation.Multiline = True
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.Size = New System.Drawing.Size(248, 70)
        Me.txtLocation.TabIndex = 7
        '
        'lblUnit
        '
        Me.lblUnit.AutoSize = True
        Me.lblUnit.Location = New System.Drawing.Point(3, 0)
        Me.lblUnit.Name = "lblUnit"
        Me.lblUnit.Size = New System.Drawing.Size(32, 13)
        Me.lblUnit.TabIndex = 66
        Me.lblUnit.Text = "Unit :"
        '
        'cbxUnit
        '
        Me.cbxUnit.FormattingEnabled = True
        Me.cbxUnit.Items.AddRange(New Object() {"Square Meter", "Hectars"})
        Me.cbxUnit.Location = New System.Drawing.Point(3, 16)
        Me.cbxUnit.Name = "cbxUnit"
        Me.cbxUnit.Size = New System.Drawing.Size(248, 21)
        Me.cbxUnit.TabIndex = 6
        '
        'cbxClassification
        '
        Me.cbxClassification.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbxClassification.FormattingEnabled = True
        Me.cbxClassification.Location = New System.Drawing.Point(478, 102)
        Me.cbxClassification.Name = "cbxClassification"
        Me.cbxClassification.Size = New System.Drawing.Size(248, 21)
        Me.cbxClassification.TabIndex = 2
        '
        'lblPropertyClass
        '
        Me.lblPropertyClass.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPropertyClass.AutoSize = True
        Me.lblPropertyClass.BackColor = System.Drawing.Color.Transparent
        Me.lblPropertyClass.ForeColor = System.Drawing.Color.White
        Me.lblPropertyClass.Location = New System.Drawing.Point(481, 84)
        Me.lblPropertyClass.Name = "lblPropertyClass"
        Me.lblPropertyClass.Size = New System.Drawing.Size(71, 13)
        Me.lblPropertyClass.TabIndex = 70
        Me.lblPropertyClass.Text = "Classification:"
        '
        'pnlClass
        '
        Me.pnlClass.Controls.Add(Me.cbxSubClassification)
        Me.pnlClass.Controls.Add(Me.lblClass)
        Me.pnlClass.Controls.Add(Me.txtUnitValue)
        Me.pnlClass.Controls.Add(Me.Label1)
        Me.pnlClass.Location = New System.Drawing.Point(3, 82)
        Me.pnlClass.Name = "pnlClass"
        Me.pnlClass.Size = New System.Drawing.Size(250, 52)
        Me.pnlClass.TabIndex = 73
        '
        'cbxSubClassification
        '
        Me.cbxSubClassification.FormattingEnabled = True
        Me.cbxSubClassification.Location = New System.Drawing.Point(3, 25)
        Me.cbxSubClassification.Name = "cbxSubClassification"
        Me.cbxSubClassification.Size = New System.Drawing.Size(86, 21)
        Me.cbxSubClassification.TabIndex = 95
        '
        'lblClass
        '
        Me.lblClass.AutoSize = True
        Me.lblClass.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClass.Location = New System.Drawing.Point(1, 7)
        Me.lblClass.Name = "lblClass"
        Me.lblClass.Size = New System.Drawing.Size(74, 13)
        Me.lblClass.TabIndex = 94
        Me.lblClass.Text = "Sub Class No."
        '
        'txtUnitValue
        '
        Me.txtUnitValue.Location = New System.Drawing.Point(95, 25)
        Me.txtUnitValue.Name = "txtUnitValue"
        Me.txtUnitValue.Size = New System.Drawing.Size(153, 20)
        Me.txtUnitValue.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(105, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(56, 13)
        Me.Label1.TabIndex = 87
        Me.Label1.Text = "Unit Value"
        '
        'pnlInput
        '
        Me.pnlInput.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlInput.Controls.Add(Me.lblUnit)
        Me.pnlInput.Controls.Add(Me.cbxUnit)
        Me.pnlInput.Controls.Add(Me.lblActualUse)
        Me.pnlInput.Controls.Add(Me.txtActualUse)
        Me.pnlInput.Controls.Add(Me.pnlClass)
        Me.pnlInput.Controls.Add(Me.lblDescription)
        Me.pnlInput.Controls.Add(Me.txtLocation)
        Me.pnlInput.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.pnlInput.Location = New System.Drawing.Point(475, 129)
        Me.pnlInput.Name = "pnlInput"
        Me.pnlInput.Size = New System.Drawing.Size(255, 309)
        Me.pnlInput.TabIndex = 76
        '
        'txtActualUse
        '
        Me.txtActualUse.Location = New System.Drawing.Point(3, 56)
        Me.txtActualUse.Name = "txtActualUse"
        Me.txtActualUse.Size = New System.Drawing.Size(250, 20)
        Me.txtActualUse.TabIndex = 79
        '
        'cbxGeneralRevision
        '
        Me.cbxGeneralRevision.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbxGeneralRevision.FormattingEnabled = True
        Me.cbxGeneralRevision.Location = New System.Drawing.Point(475, 53)
        Me.cbxGeneralRevision.Name = "cbxGeneralRevision"
        Me.cbxGeneralRevision.Size = New System.Drawing.Size(251, 21)
        Me.cbxGeneralRevision.TabIndex = 1
        '
        'lblGeneralRevision
        '
        Me.lblGeneralRevision.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblGeneralRevision.AutoSize = True
        Me.lblGeneralRevision.BackColor = System.Drawing.Color.Transparent
        Me.lblGeneralRevision.ForeColor = System.Drawing.Color.White
        Me.lblGeneralRevision.Location = New System.Drawing.Point(481, 34)
        Me.lblGeneralRevision.Name = "lblGeneralRevision"
        Me.lblGeneralRevision.Size = New System.Drawing.Size(116, 13)
        Me.lblGeneralRevision.TabIndex = 78
        Me.lblGeneralRevision.Text = "General Revision Year:"
        '
        'frmBaseUnitValue
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.ClientSize = New System.Drawing.Size(745, 450)
        Me.Controls.Add(Me.lblGeneralRevision)
        Me.Controls.Add(Me.cbxGeneralRevision)
        Me.Controls.Add(Me.pnlInput)
        Me.Controls.Add(Me.cbxClassification)
        Me.Controls.Add(Me.lblPropertyClass)
        Me.Controls.Add(Me.dgvSearchfield)
        Me.Controls.Add(Me.tsDescription)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmBaseUnitValue"
        Me.Text = "Unit Value"
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        CType(Me.dgvSearchfield, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlClass.ResumeLayout(False)
        Me.pnlClass.PerformLayout()
        Me.pnlInput.ResumeLayout(False)
        Me.pnlInput.PerformLayout()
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
    Friend WithEvents dgvSearchfield As DataGridView
    Friend WithEvents lblActualUse As Label
    Friend WithEvents lblUnit As Label
    Friend WithEvents cbxUnit As ComboBox
    Friend WithEvents cbxClassification As ComboBox
    Friend WithEvents lblPropertyClass As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents txtLocation As TextBox
    Friend WithEvents pnlClass As Panel
    Friend WithEvents lblClass As Label
    Friend WithEvents txtUnitValue As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents pnlInput As FlowLayoutPanel
    Friend WithEvents cbxGeneralRevision As ComboBox
    Friend WithEvents lblGeneralRevision As Label
    Friend WithEvents txtActualUse As TextBox
    Friend WithEvents cbxSubClassification As ComboBox
End Class
