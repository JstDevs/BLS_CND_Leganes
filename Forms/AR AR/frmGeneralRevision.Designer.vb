<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmGeneralRevision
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmGeneralRevision))
        Me.txtGeneralRevisionYear = New System.Windows.Forms.TextBox()
        Me.lblGeneralRevision = New System.Windows.Forms.Label()
        Me.chbxGeneralRevision = New System.Windows.Forms.CheckBox()
        Me.lblGeneralRevisionCode = New System.Windows.Forms.Label()
        Me.txtGeneralRevisionCode = New System.Windows.Forms.TextBox()
        Me.lblTDNumber = New System.Windows.Forms.Label()
        Me.txtTDNumber = New System.Windows.Forms.TextBox()
        Me.lblCityOrMunicipalityAssessor = New System.Windows.Forms.Label()
        Me.lblProvincialAssessor = New System.Windows.Forms.Label()
        Me.lblAssisstantCityorMunicipalityAssessor = New System.Windows.Forms.Label()
        Me.lblAssistantProvincialAssessor = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cbxAssistantAssessorProvincial = New System.Windows.Forms.ComboBox()
        Me.cbxAssessorProvincial = New System.Windows.Forms.ComboBox()
        Me.cbxAssistantAssessorMunicipality = New System.Windows.Forms.ComboBox()
        Me.cbxAssessorMunicipality = New System.Windows.Forms.ComboBox()
        Me.btnFindAssistantAssessorProvincial = New System.Windows.Forms.Button()
        Me.btnFindAssessorProvincial = New System.Windows.Forms.Button()
        Me.btnFindAssistantAssessorMunicipality = New System.Windows.Forms.Button()
        Me.btnFindAssessorMunicipality = New System.Windows.Forms.Button()
        Me.tsDescription = New System.Windows.Forms.ToolStrip()
        Me.btnAddGeneralRevision = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnSaveGeneralRevision = New System.Windows.Forms.ToolStripButton()
        Me.btnCancel = New System.Windows.Forms.ToolStripButton()
        Me.pnlGeneralRevisionList = New System.Windows.Forms.Panel()
        Me.dgvGRlist = New System.Windows.Forms.DataGridView()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.ToolStrip2 = New System.Windows.Forms.ToolStrip()
        Me.btnEditGeneralRevision = New System.Windows.Forms.ToolStripButton()
        Me.Panel1.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.pnlGeneralRevisionList.SuspendLayout()
        CType(Me.dgvGRlist, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.ToolStrip2.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtGeneralRevisionYear
        '
        Me.txtGeneralRevisionYear.Location = New System.Drawing.Point(162, 43)
        Me.txtGeneralRevisionYear.Name = "txtGeneralRevisionYear"
        Me.txtGeneralRevisionYear.Size = New System.Drawing.Size(79, 20)
        Me.txtGeneralRevisionYear.TabIndex = 1
        Me.txtGeneralRevisionYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblGeneralRevision
        '
        Me.lblGeneralRevision.AutoSize = True
        Me.lblGeneralRevision.BackColor = System.Drawing.Color.Transparent
        Me.lblGeneralRevision.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblGeneralRevision.Location = New System.Drawing.Point(9, 46)
        Me.lblGeneralRevision.Name = "lblGeneralRevision"
        Me.lblGeneralRevision.Size = New System.Drawing.Size(145, 13)
        Me.lblGeneralRevision.TabIndex = 2
        Me.lblGeneralRevision.Text = "General Revision Date(Year):"
        '
        'chbxGeneralRevision
        '
        Me.chbxGeneralRevision.AutoSize = True
        Me.chbxGeneralRevision.BackColor = System.Drawing.Color.Transparent
        Me.chbxGeneralRevision.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.chbxGeneralRevision.Location = New System.Drawing.Point(247, 46)
        Me.chbxGeneralRevision.Name = "chbxGeneralRevision"
        Me.chbxGeneralRevision.Size = New System.Drawing.Size(81, 17)
        Me.chbxGeneralRevision.TabIndex = 2
        Me.chbxGeneralRevision.Text = "CheckBox1"
        Me.chbxGeneralRevision.UseVisualStyleBackColor = False
        '
        'lblGeneralRevisionCode
        '
        Me.lblGeneralRevisionCode.AutoSize = True
        Me.lblGeneralRevisionCode.BackColor = System.Drawing.Color.Transparent
        Me.lblGeneralRevisionCode.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblGeneralRevisionCode.Location = New System.Drawing.Point(10, 100)
        Me.lblGeneralRevisionCode.Name = "lblGeneralRevisionCode"
        Me.lblGeneralRevisionCode.Size = New System.Drawing.Size(119, 13)
        Me.lblGeneralRevisionCode.TabIndex = 4
        Me.lblGeneralRevisionCode.Text = "General Revision Code:"
        '
        'txtGeneralRevisionCode
        '
        Me.txtGeneralRevisionCode.Location = New System.Drawing.Point(162, 97)
        Me.txtGeneralRevisionCode.Name = "txtGeneralRevisionCode"
        Me.txtGeneralRevisionCode.Size = New System.Drawing.Size(79, 20)
        Me.txtGeneralRevisionCode.TabIndex = 3
        '
        'lblTDNumber
        '
        Me.lblTDNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblTDNumber.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblTDNumber.Location = New System.Drawing.Point(10, 150)
        Me.lblTDNumber.Name = "lblTDNumber"
        Me.lblTDNumber.Size = New System.Drawing.Size(144, 29)
        Me.lblTDNumber.TabIndex = 6
        Me.lblTDNumber.Text = "General Revision Tax Declaration Code:"
        '
        'txtTDNumber
        '
        Me.txtTDNumber.Location = New System.Drawing.Point(162, 154)
        Me.txtTDNumber.Name = "txtTDNumber"
        Me.txtTDNumber.Size = New System.Drawing.Size(79, 20)
        Me.txtTDNumber.TabIndex = 4
        '
        'lblCityOrMunicipalityAssessor
        '
        Me.lblCityOrMunicipalityAssessor.AutoSize = True
        Me.lblCityOrMunicipalityAssessor.BackColor = System.Drawing.Color.Transparent
        Me.lblCityOrMunicipalityAssessor.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblCityOrMunicipalityAssessor.Location = New System.Drawing.Point(9, 220)
        Me.lblCityOrMunicipalityAssessor.Name = "lblCityOrMunicipalityAssessor"
        Me.lblCityOrMunicipalityAssessor.Size = New System.Drawing.Size(144, 13)
        Me.lblCityOrMunicipalityAssessor.TabIndex = 8
        Me.lblCityOrMunicipalityAssessor.Text = "City Or Municipality Assessor:"
        '
        'lblProvincialAssessor
        '
        Me.lblProvincialAssessor.AutoSize = True
        Me.lblProvincialAssessor.BackColor = System.Drawing.Color.Transparent
        Me.lblProvincialAssessor.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblProvincialAssessor.Location = New System.Drawing.Point(10, 323)
        Me.lblProvincialAssessor.Name = "lblProvincialAssessor"
        Me.lblProvincialAssessor.Size = New System.Drawing.Size(101, 13)
        Me.lblProvincialAssessor.TabIndex = 11
        Me.lblProvincialAssessor.Text = "Provincial Assessor:"
        '
        'lblAssisstantCityorMunicipalityAssessor
        '
        Me.lblAssisstantCityorMunicipalityAssessor.BackColor = System.Drawing.Color.Transparent
        Me.lblAssisstantCityorMunicipalityAssessor.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblAssisstantCityorMunicipalityAssessor.Location = New System.Drawing.Point(9, 267)
        Me.lblAssisstantCityorMunicipalityAssessor.Name = "lblAssisstantCityorMunicipalityAssessor"
        Me.lblAssisstantCityorMunicipalityAssessor.Size = New System.Drawing.Size(144, 27)
        Me.lblAssisstantCityorMunicipalityAssessor.TabIndex = 14
        Me.lblAssisstantCityorMunicipalityAssessor.Text = "Assisstant City or Municipality Assessor:"
        '
        'lblAssistantProvincialAssessor
        '
        Me.lblAssistantProvincialAssessor.AutoSize = True
        Me.lblAssistantProvincialAssessor.BackColor = System.Drawing.Color.Transparent
        Me.lblAssistantProvincialAssessor.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblAssistantProvincialAssessor.Location = New System.Drawing.Point(9, 382)
        Me.lblAssistantProvincialAssessor.Name = "lblAssistantProvincialAssessor"
        Me.lblAssistantProvincialAssessor.Size = New System.Drawing.Size(146, 13)
        Me.lblAssistantProvincialAssessor.TabIndex = 17
        Me.lblAssistantProvincialAssessor.Text = "Assistant Provincial Assessor:"
        '
        'Panel1
        '
        Me.Panel1.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.Panel1.Controls.Add(Me.cbxAssistantAssessorProvincial)
        Me.Panel1.Controls.Add(Me.cbxAssessorProvincial)
        Me.Panel1.Controls.Add(Me.cbxAssistantAssessorMunicipality)
        Me.Panel1.Controls.Add(Me.cbxAssessorMunicipality)
        Me.Panel1.Controls.Add(Me.btnFindAssistantAssessorProvincial)
        Me.Panel1.Controls.Add(Me.btnFindAssessorProvincial)
        Me.Panel1.Controls.Add(Me.btnFindAssistantAssessorMunicipality)
        Me.Panel1.Controls.Add(Me.btnFindAssessorMunicipality)
        Me.Panel1.Controls.Add(Me.tsDescription)
        Me.Panel1.Controls.Add(Me.lblAssistantProvincialAssessor)
        Me.Panel1.Controls.Add(Me.txtGeneralRevisionYear)
        Me.Panel1.Controls.Add(Me.lblGeneralRevision)
        Me.Panel1.Controls.Add(Me.chbxGeneralRevision)
        Me.Panel1.Controls.Add(Me.lblAssisstantCityorMunicipalityAssessor)
        Me.Panel1.Controls.Add(Me.lblGeneralRevisionCode)
        Me.Panel1.Controls.Add(Me.txtGeneralRevisionCode)
        Me.Panel1.Controls.Add(Me.lblTDNumber)
        Me.Panel1.Controls.Add(Me.lblProvincialAssessor)
        Me.Panel1.Controls.Add(Me.txtTDNumber)
        Me.Panel1.Controls.Add(Me.lblCityOrMunicipalityAssessor)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel1.Location = New System.Drawing.Point(215, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(376, 450)
        Me.Panel1.TabIndex = 21
        '
        'cbxAssistantAssessorProvincial
        '
        Me.cbxAssistantAssessorProvincial.FormattingEnabled = True
        Me.cbxAssistantAssessorProvincial.Location = New System.Drawing.Point(175, 376)
        Me.cbxAssistantAssessorProvincial.Name = "cbxAssistantAssessorProvincial"
        Me.cbxAssistantAssessorProvincial.Size = New System.Drawing.Size(177, 21)
        Me.cbxAssistantAssessorProvincial.TabIndex = 27
        '
        'cbxAssessorProvincial
        '
        Me.cbxAssessorProvincial.FormattingEnabled = True
        Me.cbxAssessorProvincial.Location = New System.Drawing.Point(175, 323)
        Me.cbxAssessorProvincial.Name = "cbxAssessorProvincial"
        Me.cbxAssessorProvincial.Size = New System.Drawing.Size(177, 21)
        Me.cbxAssessorProvincial.TabIndex = 26
        '
        'cbxAssistantAssessorMunicipality
        '
        Me.cbxAssistantAssessorMunicipality.FormattingEnabled = True
        Me.cbxAssistantAssessorMunicipality.Location = New System.Drawing.Point(175, 269)
        Me.cbxAssistantAssessorMunicipality.Name = "cbxAssistantAssessorMunicipality"
        Me.cbxAssistantAssessorMunicipality.Size = New System.Drawing.Size(177, 21)
        Me.cbxAssistantAssessorMunicipality.TabIndex = 25
        '
        'cbxAssessorMunicipality
        '
        Me.cbxAssessorMunicipality.FormattingEnabled = True
        Me.cbxAssessorMunicipality.Location = New System.Drawing.Point(175, 217)
        Me.cbxAssessorMunicipality.Name = "cbxAssessorMunicipality"
        Me.cbxAssessorMunicipality.Size = New System.Drawing.Size(177, 21)
        Me.cbxAssessorMunicipality.TabIndex = 24
        '
        'btnFindAssistantAssessorProvincial
        '
        Me.btnFindAssistantAssessorProvincial.BackgroundImage = CType(resources.GetObject("btnFindAssistantAssessorProvincial.BackgroundImage"), System.Drawing.Image)
        Me.btnFindAssistantAssessorProvincial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFindAssistantAssessorProvincial.Image = CType(resources.GetObject("btnFindAssistantAssessorProvincial.Image"), System.Drawing.Image)
        Me.btnFindAssistantAssessorProvincial.Location = New System.Drawing.Point(151, 379)
        Me.btnFindAssistantAssessorProvincial.Name = "btnFindAssistantAssessorProvincial"
        Me.btnFindAssistantAssessorProvincial.Size = New System.Drawing.Size(18, 18)
        Me.btnFindAssistantAssessorProvincial.TabIndex = 23
        Me.btnFindAssistantAssessorProvincial.UseVisualStyleBackColor = True
        '
        'btnFindAssessorProvincial
        '
        Me.btnFindAssessorProvincial.BackgroundImage = CType(resources.GetObject("btnFindAssessorProvincial.BackgroundImage"), System.Drawing.Image)
        Me.btnFindAssessorProvincial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFindAssessorProvincial.Image = CType(resources.GetObject("btnFindAssessorProvincial.Image"), System.Drawing.Image)
        Me.btnFindAssessorProvincial.Location = New System.Drawing.Point(151, 323)
        Me.btnFindAssessorProvincial.Name = "btnFindAssessorProvincial"
        Me.btnFindAssessorProvincial.Size = New System.Drawing.Size(18, 18)
        Me.btnFindAssessorProvincial.TabIndex = 22
        Me.btnFindAssessorProvincial.UseVisualStyleBackColor = True
        '
        'btnFindAssistantAssessorMunicipality
        '
        Me.btnFindAssistantAssessorMunicipality.BackgroundImage = CType(resources.GetObject("btnFindAssistantAssessorMunicipality.BackgroundImage"), System.Drawing.Image)
        Me.btnFindAssistantAssessorMunicipality.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFindAssistantAssessorMunicipality.Image = CType(resources.GetObject("btnFindAssistantAssessorMunicipality.Image"), System.Drawing.Image)
        Me.btnFindAssistantAssessorMunicipality.Location = New System.Drawing.Point(151, 269)
        Me.btnFindAssistantAssessorMunicipality.Name = "btnFindAssistantAssessorMunicipality"
        Me.btnFindAssistantAssessorMunicipality.Size = New System.Drawing.Size(18, 18)
        Me.btnFindAssistantAssessorMunicipality.TabIndex = 21
        Me.btnFindAssistantAssessorMunicipality.UseVisualStyleBackColor = True
        '
        'btnFindAssessorMunicipality
        '
        Me.btnFindAssessorMunicipality.BackgroundImage = CType(resources.GetObject("btnFindAssessorMunicipality.BackgroundImage"), System.Drawing.Image)
        Me.btnFindAssessorMunicipality.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFindAssessorMunicipality.Image = CType(resources.GetObject("btnFindAssessorMunicipality.Image"), System.Drawing.Image)
        Me.btnFindAssessorMunicipality.Location = New System.Drawing.Point(151, 218)
        Me.btnFindAssessorMunicipality.Name = "btnFindAssessorMunicipality"
        Me.btnFindAssessorMunicipality.Size = New System.Drawing.Size(18, 18)
        Me.btnFindAssessorMunicipality.TabIndex = 5
        Me.btnFindAssessorMunicipality.UseVisualStyleBackColor = True
        '
        'tsDescription
        '
        Me.tsDescription.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAddGeneralRevision, Me.ToolStripSeparator1, Me.btnSaveGeneralRevision, Me.btnCancel})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(376, 27)
        Me.tsDescription.TabIndex = 2
        Me.tsDescription.Text = "ToolStrip2"
        '
        'btnAddGeneralRevision
        '
        Me.btnAddGeneralRevision.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddGeneralRevision.ForeColor = System.Drawing.Color.White
        Me.btnAddGeneralRevision.Image = CType(resources.GetObject("btnAddGeneralRevision.Image"), System.Drawing.Image)
        Me.btnAddGeneralRevision.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAddGeneralRevision.Name = "btnAddGeneralRevision"
        Me.btnAddGeneralRevision.Size = New System.Drawing.Size(63, 24)
        Me.btnAddGeneralRevision.Text = "&ADD"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
        '
        'btnSaveGeneralRevision
        '
        Me.btnSaveGeneralRevision.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSaveGeneralRevision.ForeColor = System.Drawing.Color.White
        Me.btnSaveGeneralRevision.Image = CType(resources.GetObject("btnSaveGeneralRevision.Image"), System.Drawing.Image)
        Me.btnSaveGeneralRevision.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSaveGeneralRevision.Name = "btnSaveGeneralRevision"
        Me.btnSaveGeneralRevision.Size = New System.Drawing.Size(66, 24)
        Me.btnSaveGeneralRevision.Text = "&SAVE"
        '
        'btnCancel
        '
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel.ForeColor = System.Drawing.Color.White
        Me.btnCancel.Image = CType(resources.GetObject("btnCancel.Image"), System.Drawing.Image)
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(86, 24)
        Me.btnCancel.Text = "&CANCEL"
        '
        'pnlGeneralRevisionList
        '
        Me.pnlGeneralRevisionList.Controls.Add(Me.dgvGRlist)
        Me.pnlGeneralRevisionList.Controls.Add(Me.Panel3)
        Me.pnlGeneralRevisionList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGeneralRevisionList.Location = New System.Drawing.Point(0, 0)
        Me.pnlGeneralRevisionList.Name = "pnlGeneralRevisionList"
        Me.pnlGeneralRevisionList.Size = New System.Drawing.Size(215, 450)
        Me.pnlGeneralRevisionList.TabIndex = 22
        '
        'dgvGRlist
        '
        Me.dgvGRlist.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvGRlist.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders
        Me.dgvGRlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvGRlist.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvGRlist.Location = New System.Drawing.Point(0, 27)
        Me.dgvGRlist.Name = "dgvGRlist"
        Me.dgvGRlist.ReadOnly = True
        Me.dgvGRlist.RowHeadersVisible = False
        Me.dgvGRlist.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvGRlist.Size = New System.Drawing.Size(215, 423)
        Me.dgvGRlist.TabIndex = 21
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.ToolStrip2)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(215, 27)
        Me.Panel3.TabIndex = 2
        '
        'ToolStrip2
        '
        Me.ToolStrip2.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip2.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnEditGeneralRevision})
        Me.ToolStrip2.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip2.Name = "ToolStrip2"
        Me.ToolStrip2.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.ToolStrip2.Size = New System.Drawing.Size(215, 27)
        Me.ToolStrip2.TabIndex = 4
        Me.ToolStrip2.Text = "ToolStrip2"
        '
        'btnEditGeneralRevision
        '
        Me.btnEditGeneralRevision.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEditGeneralRevision.ForeColor = System.Drawing.Color.White
        Me.btnEditGeneralRevision.Image = CType(resources.GetObject("btnEditGeneralRevision.Image"), System.Drawing.Image)
        Me.btnEditGeneralRevision.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEditGeneralRevision.Name = "btnEditGeneralRevision"
        Me.btnEditGeneralRevision.Size = New System.Drawing.Size(62, 24)
        Me.btnEditGeneralRevision.Text = "&EDIT"
        '
        'frmGeneralRevision
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.ClientSize = New System.Drawing.Size(591, 450)
        Me.Controls.Add(Me.pnlGeneralRevisionList)
        Me.Controls.Add(Me.Panel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmGeneralRevision"
        Me.Text = "General Revision"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.pnlGeneralRevisionList.ResumeLayout(False)
        CType(Me.dgvGRlist, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ToolStrip2.ResumeLayout(False)
        Me.ToolStrip2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtGeneralRevisionYear As TextBox
    Friend WithEvents lblGeneralRevision As Label
    Friend WithEvents chbxGeneralRevision As CheckBox
    Friend WithEvents lblGeneralRevisionCode As Label
    Friend WithEvents txtGeneralRevisionCode As TextBox
    Friend WithEvents lblTDNumber As Label
    Friend WithEvents txtTDNumber As TextBox
    Friend WithEvents lblCityOrMunicipalityAssessor As Label
    Friend WithEvents lblProvincialAssessor As Label
    Friend WithEvents lblAssisstantCityorMunicipalityAssessor As Label
    Friend WithEvents lblAssistantProvincialAssessor As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents btnAddGeneralRevision As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents pnlGeneralRevisionList As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents dgvGRlist As DataGridView
    Friend WithEvents ToolStrip2 As ToolStrip
    Friend WithEvents btnFindAssessorMunicipality As Button
    Friend WithEvents btnFindAssistantAssessorProvincial As Button
    Friend WithEvents btnFindAssessorProvincial As Button
    Friend WithEvents btnFindAssistantAssessorMunicipality As Button
    Friend WithEvents cbxAssistantAssessorProvincial As ComboBox
    Friend WithEvents cbxAssessorProvincial As ComboBox
    Friend WithEvents cbxAssistantAssessorMunicipality As ComboBox
    Friend WithEvents cbxAssessorMunicipality As ComboBox
    Friend WithEvents btnEditGeneralRevision As ToolStripButton
    Friend WithEvents btnSaveGeneralRevision As ToolStripButton
    Friend WithEvents btnCancel As ToolStripButton
End Class
