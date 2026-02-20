<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPropertyClassification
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPropertyClassification))
        Me.dgvClassification = New System.Windows.Forms.DataGridView()
        Me.pnlClassificationInput = New System.Windows.Forms.Panel()
        Me.cbxGeneralRevision = New System.Windows.Forms.ComboBox()
        Me.lblGeneralRevisionYear = New System.Windows.Forms.Label()
        Me.txtClassification = New System.Windows.Forms.TextBox()
        Me.lblClassification = New System.Windows.Forms.Label()
        Me.pnlSubClassificationDetails = New System.Windows.Forms.Panel()
        Me.pnlSubClassificationInput = New System.Windows.Forms.Panel()
        Me.btnRemoveSubClassification = New System.Windows.Forms.Button()
        Me.btnAddSubClassification = New System.Windows.Forms.Button()
        Me.lblSubClassification = New System.Windows.Forms.Label()
        Me.txtSubClassification = New System.Windows.Forms.TextBox()
        Me.dgvSubClassification = New System.Windows.Forms.DataGridView()
        Me.tsDescription = New System.Windows.Forms.ToolStrip()
        Me.btnAddClassificaiton = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnEditClassification = New System.Windows.Forms.ToolStripButton()
        Me.btnDeleteCLassification = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnSaveClassification = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnCancelClassification = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnCloseClassifiaction = New System.Windows.Forms.ToolStripButton()
        CType(Me.dgvClassification, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlClassificationInput.SuspendLayout()
        Me.pnlSubClassificationDetails.SuspendLayout()
        Me.pnlSubClassificationInput.SuspendLayout()
        CType(Me.dgvSubClassification, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tsDescription.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvClassification
        '
        Me.dgvClassification.AllowUserToAddRows = False
        Me.dgvClassification.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvClassification.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.dgvClassification.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvClassification.Dock = System.Windows.Forms.DockStyle.Left
        Me.dgvClassification.Location = New System.Drawing.Point(0, 27)
        Me.dgvClassification.Name = "dgvClassification"
        Me.dgvClassification.ReadOnly = True
        Me.dgvClassification.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvClassification.Size = New System.Drawing.Size(281, 344)
        Me.dgvClassification.TabIndex = 2
        '
        'pnlClassificationInput
        '
        Me.pnlClassificationInput.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.pnlClassificationInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlClassificationInput.Controls.Add(Me.cbxGeneralRevision)
        Me.pnlClassificationInput.Controls.Add(Me.lblGeneralRevisionYear)
        Me.pnlClassificationInput.Controls.Add(Me.txtClassification)
        Me.pnlClassificationInput.Controls.Add(Me.lblClassification)
        Me.pnlClassificationInput.Controls.Add(Me.pnlSubClassificationDetails)
        Me.pnlClassificationInput.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlClassificationInput.Location = New System.Drawing.Point(281, 27)
        Me.pnlClassificationInput.Name = "pnlClassificationInput"
        Me.pnlClassificationInput.Size = New System.Drawing.Size(277, 344)
        Me.pnlClassificationInput.TabIndex = 32
        '
        'cbxGeneralRevision
        '
        Me.cbxGeneralRevision.FormattingEnabled = True
        Me.cbxGeneralRevision.Location = New System.Drawing.Point(161, 8)
        Me.cbxGeneralRevision.Name = "cbxGeneralRevision"
        Me.cbxGeneralRevision.Size = New System.Drawing.Size(108, 21)
        Me.cbxGeneralRevision.TabIndex = 5
        '
        'lblGeneralRevisionYear
        '
        Me.lblGeneralRevisionYear.AutoSize = True
        Me.lblGeneralRevisionYear.BackColor = System.Drawing.Color.Transparent
        Me.lblGeneralRevisionYear.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGeneralRevisionYear.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.lblGeneralRevisionYear.Location = New System.Drawing.Point(9, 10)
        Me.lblGeneralRevisionYear.Name = "lblGeneralRevisionYear"
        Me.lblGeneralRevisionYear.Size = New System.Drawing.Size(146, 16)
        Me.lblGeneralRevisionYear.TabIndex = 4
        Me.lblGeneralRevisionYear.Text = "General Revision Year:"
        '
        'txtClassification
        '
        Me.txtClassification.Location = New System.Drawing.Point(107, 35)
        Me.txtClassification.Name = "txtClassification"
        Me.txtClassification.Size = New System.Drawing.Size(162, 20)
        Me.txtClassification.TabIndex = 3
        '
        'lblClassification
        '
        Me.lblClassification.AutoSize = True
        Me.lblClassification.BackColor = System.Drawing.Color.Transparent
        Me.lblClassification.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClassification.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.lblClassification.Location = New System.Drawing.Point(12, 36)
        Me.lblClassification.Name = "lblClassification"
        Me.lblClassification.Size = New System.Drawing.Size(89, 16)
        Me.lblClassification.TabIndex = 1
        Me.lblClassification.Text = "Classification:"
        '
        'pnlSubClassificationDetails
        '
        Me.pnlSubClassificationDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnlSubClassificationDetails.Controls.Add(Me.pnlSubClassificationInput)
        Me.pnlSubClassificationDetails.Controls.Add(Me.dgvSubClassification)
        Me.pnlSubClassificationDetails.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlSubClassificationDetails.Location = New System.Drawing.Point(0, 64)
        Me.pnlSubClassificationDetails.Name = "pnlSubClassificationDetails"
        Me.pnlSubClassificationDetails.Size = New System.Drawing.Size(275, 278)
        Me.pnlSubClassificationDetails.TabIndex = 0
        '
        'pnlSubClassificationInput
        '
        Me.pnlSubClassificationInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSubClassificationInput.Controls.Add(Me.btnRemoveSubClassification)
        Me.pnlSubClassificationInput.Controls.Add(Me.btnAddSubClassification)
        Me.pnlSubClassificationInput.Controls.Add(Me.lblSubClassification)
        Me.pnlSubClassificationInput.Controls.Add(Me.txtSubClassification)
        Me.pnlSubClassificationInput.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSubClassificationInput.Location = New System.Drawing.Point(0, 0)
        Me.pnlSubClassificationInput.Name = "pnlSubClassificationInput"
        Me.pnlSubClassificationInput.Size = New System.Drawing.Size(271, 33)
        Me.pnlSubClassificationInput.TabIndex = 36
        '
        'btnRemoveSubClassification
        '
        Me.btnRemoveSubClassification.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveSubClassification.Image = CType(resources.GetObject("btnRemoveSubClassification.Image"), System.Drawing.Image)
        Me.btnRemoveSubClassification.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemoveSubClassification.Location = New System.Drawing.Point(239, 0)
        Me.btnRemoveSubClassification.Name = "btnRemoveSubClassification"
        Me.btnRemoveSubClassification.Size = New System.Drawing.Size(27, 28)
        Me.btnRemoveSubClassification.TabIndex = 37
        Me.btnRemoveSubClassification.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRemoveSubClassification.UseVisualStyleBackColor = True
        '
        'btnAddSubClassification
        '
        Me.btnAddSubClassification.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddSubClassification.Image = CType(resources.GetObject("btnAddSubClassification.Image"), System.Drawing.Image)
        Me.btnAddSubClassification.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAddSubClassification.Location = New System.Drawing.Point(208, 0)
        Me.btnAddSubClassification.Name = "btnAddSubClassification"
        Me.btnAddSubClassification.Size = New System.Drawing.Size(25, 28)
        Me.btnAddSubClassification.TabIndex = 36
        Me.btnAddSubClassification.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddSubClassification.UseVisualStyleBackColor = True
        '
        'lblSubClassification
        '
        Me.lblSubClassification.AutoSize = True
        Me.lblSubClassification.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubClassification.Location = New System.Drawing.Point(9, 7)
        Me.lblSubClassification.Name = "lblSubClassification"
        Me.lblSubClassification.Size = New System.Drawing.Size(117, 16)
        Me.lblSubClassification.TabIndex = 6
        Me.lblSubClassification.Text = "Sub-Classification:"
        '
        'txtSubClassification
        '
        Me.txtSubClassification.Location = New System.Drawing.Point(125, 6)
        Me.txtSubClassification.Name = "txtSubClassification"
        Me.txtSubClassification.Size = New System.Drawing.Size(77, 20)
        Me.txtSubClassification.TabIndex = 7
        '
        'dgvSubClassification
        '
        Me.dgvSubClassification.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvSubClassification.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.dgvSubClassification.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSubClassification.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.dgvSubClassification.Location = New System.Drawing.Point(0, 34)
        Me.dgvSubClassification.Name = "dgvSubClassification"
        Me.dgvSubClassification.RowHeadersVisible = False
        Me.dgvSubClassification.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSubClassification.Size = New System.Drawing.Size(271, 240)
        Me.dgvSubClassification.TabIndex = 34
        '
        'tsDescription
        '
        Me.tsDescription.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAddClassificaiton, Me.ToolStripSeparator1, Me.btnEditClassification, Me.btnDeleteCLassification, Me.ToolStripSeparator4, Me.btnSaveClassification, Me.ToolStripSeparator2, Me.btnCancelClassification, Me.ToolStripSeparator3, Me.btnCloseClassifiaction})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(558, 27)
        Me.tsDescription.TabIndex = 31
        Me.tsDescription.Text = "ToolStrip2"
        '
        'btnAddClassificaiton
        '
        Me.btnAddClassificaiton.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddClassificaiton.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnAddClassificaiton.Image = CType(resources.GetObject("btnAddClassificaiton.Image"), System.Drawing.Image)
        Me.btnAddClassificaiton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAddClassificaiton.Name = "btnAddClassificaiton"
        Me.btnAddClassificaiton.Size = New System.Drawing.Size(63, 24)
        Me.btnAddClassificaiton.Text = "&ADD"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
        '
        'btnEditClassification
        '
        Me.btnEditClassification.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEditClassification.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnEditClassification.Image = CType(resources.GetObject("btnEditClassification.Image"), System.Drawing.Image)
        Me.btnEditClassification.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEditClassification.Name = "btnEditClassification"
        Me.btnEditClassification.Size = New System.Drawing.Size(62, 24)
        Me.btnEditClassification.Text = "&EDIT"
        '
        'btnDeleteCLassification
        '
        Me.btnDeleteCLassification.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteCLassification.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnDeleteCLassification.Image = CType(resources.GetObject("btnDeleteCLassification.Image"), System.Drawing.Image)
        Me.btnDeleteCLassification.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDeleteCLassification.Name = "btnDeleteCLassification"
        Me.btnDeleteCLassification.Size = New System.Drawing.Size(79, 24)
        Me.btnDeleteCLassification.Text = "&DELETE"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 27)
        '
        'btnSaveClassification
        '
        Me.btnSaveClassification.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSaveClassification.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnSaveClassification.Image = CType(resources.GetObject("btnSaveClassification.Image"), System.Drawing.Image)
        Me.btnSaveClassification.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSaveClassification.Name = "btnSaveClassification"
        Me.btnSaveClassification.Size = New System.Drawing.Size(66, 24)
        Me.btnSaveClassification.Text = "&SAVE"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
        '
        'btnCancelClassification
        '
        Me.btnCancelClassification.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancelClassification.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnCancelClassification.Image = CType(resources.GetObject("btnCancelClassification.Image"), System.Drawing.Image)
        Me.btnCancelClassification.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancelClassification.Name = "btnCancelClassification"
        Me.btnCancelClassification.Size = New System.Drawing.Size(86, 24)
        Me.btnCancelClassification.Text = "&CANCEL"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
        '
        'btnCloseClassifiaction
        '
        Me.btnCloseClassifiaction.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCloseClassifiaction.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.btnCloseClassifiaction.Image = CType(resources.GetObject("btnCloseClassifiaction.Image"), System.Drawing.Image)
        Me.btnCloseClassifiaction.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCloseClassifiaction.Name = "btnCloseClassifiaction"
        Me.btnCloseClassifiaction.Size = New System.Drawing.Size(75, 24)
        Me.btnCloseClassifiaction.Text = "CL&OSE"
        '
        'frmPropertyClassification
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(558, 371)
        Me.Controls.Add(Me.pnlClassificationInput)
        Me.Controls.Add(Me.dgvClassification)
        Me.Controls.Add(Me.tsDescription)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmPropertyClassification"
        Me.Text = "Property Classification"
        CType(Me.dgvClassification, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlClassificationInput.ResumeLayout(False)
        Me.pnlClassificationInput.PerformLayout()
        Me.pnlSubClassificationDetails.ResumeLayout(False)
        Me.pnlSubClassificationInput.ResumeLayout(False)
        Me.pnlSubClassificationInput.PerformLayout()
        CType(Me.dgvSubClassification, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvClassification As DataGridView
    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents btnAddClassificaiton As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnEditClassification As ToolStripButton
    Friend WithEvents btnDeleteCLassification As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents btnSaveClassification As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents btnCancelClassification As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents btnCloseClassifiaction As ToolStripButton
    Friend WithEvents pnlClassificationInput As Panel
    Friend WithEvents pnlSubClassificationDetails As Panel
    Friend WithEvents dgvSubClassification As DataGridView
    Friend WithEvents lblClassification As Label
    Friend WithEvents cbxGeneralRevision As ComboBox
    Friend WithEvents lblGeneralRevisionYear As Label
    Friend WithEvents txtClassification As TextBox
    Friend WithEvents pnlSubClassificationInput As Panel
    Friend WithEvents txtSubClassification As TextBox
    Friend WithEvents lblSubClassification As Label
    Friend WithEvents btnAddSubClassification As Button
    Friend WithEvents btnRemoveSubClassification As Button
End Class
