<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dialogAttachment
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(dialogAttachment))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.tlsAttachment = New System.Windows.Forms.ToolStrip()
        Me.ToolStripLabel3 = New System.Windows.Forms.ToolStripLabel()
        Me.btnDownloadFile = New System.Windows.Forms.ToolStripButton()
        Me.btnRemoveFile = New System.Windows.Forms.ToolStripButton()
        Me.btnAttachFile = New System.Windows.Forms.ToolStripButton()
        Me.lblFileName = New System.Windows.Forms.ToolStripLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnAttachment = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.AxAcroPDF2 = New AxAcroPDFLib.AxAcroPDF()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.dgPublicAttachment = New System.Windows.Forms.DataGridView()
        Me.tlsAttachment.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.AxAcroPDF2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.dgPublicAttachment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tlsAttachment
        '
        Me.tlsAttachment.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.tlsAttachment.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tlsAttachment.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tlsAttachment.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel3, Me.btnDownloadFile, Me.btnRemoveFile, Me.btnAttachFile, Me.lblFileName})
        Me.tlsAttachment.Location = New System.Drawing.Point(0, 0)
        Me.tlsAttachment.Name = "tlsAttachment"
        Me.tlsAttachment.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.tlsAttachment.Size = New System.Drawing.Size(1000, 27)
        Me.tlsAttachment.TabIndex = 7
        Me.tlsAttachment.TabStop = True
        Me.tlsAttachment.Text = "ToolStrip6"
        '
        'ToolStripLabel3
        '
        Me.ToolStripLabel3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel3.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.ToolStripLabel3.Name = "ToolStripLabel3"
        Me.ToolStripLabel3.Size = New System.Drawing.Size(85, 24)
        Me.ToolStripLabel3.Text = "ATTACHMENT : "
        '
        'btnDownloadFile
        '
        Me.btnDownloadFile.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnDownloadFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDownloadFile.ForeColor = System.Drawing.SystemColors.ButtonFace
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
        Me.btnRemoveFile.ForeColor = System.Drawing.SystemColors.ButtonFace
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
        Me.btnAttachFile.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnAttachFile.Image = CType(resources.GetObject("btnAttachFile.Image"), System.Drawing.Image)
        Me.btnAttachFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAttachFile.Name = "btnAttachFile"
        Me.btnAttachFile.Size = New System.Drawing.Size(87, 24)
        Me.btnAttachFile.Text = "A&TTACH"
        '
        'lblFileName
        '
        Me.lblFileName.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblFileName.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblFileName.Name = "lblFileName"
        Me.lblFileName.Size = New System.Drawing.Size(59, 24)
        Me.lblFileName.Text = "File Name"
        '
        'Panel1
        '
        Me.Panel1.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.Panel1.Controls.Add(Me.btnAttachment)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 27)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1000, 629)
        Me.Panel1.TabIndex = 8
        '
        'btnAttachment
        '
        Me.btnAttachment.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.btnAttachment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnAttachment.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnAttachment.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAttachment.Location = New System.Drawing.Point(817, 574)
        Me.btnAttachment.Name = "btnAttachment"
        Me.btnAttachment.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.btnAttachment.Size = New System.Drawing.Size(169, 46)
        Me.btnAttachment.TabIndex = 3
        Me.btnAttachment.Text = "Close"
        Me.btnAttachment.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnAttachment.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel3.Controls.Add(Me.AxAcroPDF2)
        Me.Panel3.Controls.Add(Me.PictureBox1)
        Me.Panel3.Location = New System.Drawing.Point(282, 3)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(706, 565)
        Me.Panel3.TabIndex = 1
        '
        'AxAcroPDF2
        '
        Me.AxAcroPDF2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AxAcroPDF2.Enabled = True
        Me.AxAcroPDF2.Location = New System.Drawing.Point(0, 0)
        Me.AxAcroPDF2.Name = "AxAcroPDF2"
        Me.AxAcroPDF2.OcxState = CType(resources.GetObject("AxAcroPDF2.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxAcroPDF2.Size = New System.Drawing.Size(702, 561)
        Me.AxAcroPDF2.TabIndex = 46
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PictureBox1.Location = New System.Drawing.Point(-2, -2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(704, 560)
        Me.PictureBox1.TabIndex = 45
        Me.PictureBox1.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.dgPublicAttachment)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(277, 629)
        Me.Panel2.TabIndex = 0
        '
        'dgPublicAttachment
        '
        Me.dgPublicAttachment.AllowUserToAddRows = False
        Me.dgPublicAttachment.AllowUserToDeleteRows = False
        Me.dgPublicAttachment.AllowUserToOrderColumns = True
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray
        Me.dgPublicAttachment.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgPublicAttachment.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgPublicAttachment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgPublicAttachment.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgPublicAttachment.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgPublicAttachment.Dock = System.Windows.Forms.DockStyle.Top
        Me.dgPublicAttachment.GridColor = System.Drawing.Color.Gainsboro
        Me.dgPublicAttachment.Location = New System.Drawing.Point(0, 0)
        Me.dgPublicAttachment.Name = "dgPublicAttachment"
        Me.dgPublicAttachment.ReadOnly = True
        Me.dgPublicAttachment.RowHeadersVisible = False
        Me.dgPublicAttachment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgPublicAttachment.Size = New System.Drawing.Size(277, 629)
        Me.dgPublicAttachment.TabIndex = 8
        '
        'dialogAttachment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBackground
        Me.ClientSize = New System.Drawing.Size(1000, 656)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.tlsAttachment)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "dialogAttachment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Attachment"
        Me.tlsAttachment.ResumeLayout(False)
        Me.tlsAttachment.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.AxAcroPDF2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        CType(Me.dgPublicAttachment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tlsAttachment As ToolStrip
    Friend WithEvents ToolStripLabel3 As ToolStripLabel
    Friend WithEvents btnDownloadFile As ToolStripButton
    Friend WithEvents btnRemoveFile As ToolStripButton
    Friend WithEvents btnAttachFile As ToolStripButton
    Friend WithEvents lblFileName As ToolStripLabel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents dgPublicAttachment As DataGridView
    Friend WithEvents Panel3 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents AxAcroPDF2 As AxAcroPDFLib.AxAcroPDF
    Friend WithEvents btnAttachment As Button
End Class
