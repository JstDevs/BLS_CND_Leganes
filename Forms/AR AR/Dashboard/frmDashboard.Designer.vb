<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDashboard))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.tsDescription = New System.Windows.Forms.ToolStrip()
        Me.IconToolStripButton2 = New FontAwesome.Sharp.IconToolStripButton()
        Me.IconToolStripButton4 = New FontAwesome.Sharp.IconToolStripButton()
        Me.IconToolStripButton3 = New FontAwesome.Sharp.IconToolStripButton()
        Me.IconToolStripButton5 = New FontAwesome.Sharp.IconToolStripButton()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.NotifyIcon1 = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.pnlDash = New System.Windows.Forms.Panel()
        Me.IconToolStripButton1 = New FontAwesome.Sharp.IconToolStripButton()
        Me.Panel1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.DimGray
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(256, 703)
        Me.Panel1.TabIndex = 0
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.tsDescription)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 99)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(256, 604)
        Me.Panel4.TabIndex = 1
        '
        'tsDescription
        '
        Me.tsDescription.AutoSize = False
        Me.tsDescription.BackColor = System.Drawing.Color.Transparent
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.IconToolStripButton2, Me.IconToolStripButton4, Me.IconToolStripButton3, Me.IconToolStripButton5})
        Me.tsDescription.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(256, 616)
        Me.tsDescription.TabIndex = 4
        Me.tsDescription.Text = "ToolStrip2"
        '
        'IconToolStripButton2
        '
        Me.IconToolStripButton2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.IconToolStripButton2.IconChar = FontAwesome.Sharp.IconChar.User
        Me.IconToolStripButton2.IconColor = System.Drawing.Color.Black
        Me.IconToolStripButton2.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.IconToolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.IconToolStripButton2.Margin = New System.Windows.Forms.Padding(0)
        Me.IconToolStripButton2.Name = "IconToolStripButton2"
        Me.IconToolStripButton2.Padding = New System.Windows.Forms.Padding(10)
        Me.IconToolStripButton2.Size = New System.Drawing.Size(254, 44)
        Me.IconToolStripButton2.Text = "User"
        Me.IconToolStripButton2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.IconToolStripButton2.ToolTipText = "Population"
        '
        'IconToolStripButton4
        '
        Me.IconToolStripButton4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.IconToolStripButton4.IconChar = FontAwesome.Sharp.IconChar.Vault
        Me.IconToolStripButton4.IconColor = System.Drawing.Color.Black
        Me.IconToolStripButton4.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.IconToolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.IconToolStripButton4.Margin = New System.Windows.Forms.Padding(0)
        Me.IconToolStripButton4.Name = "IconToolStripButton4"
        Me.IconToolStripButton4.Padding = New System.Windows.Forms.Padding(10)
        Me.IconToolStripButton4.Size = New System.Drawing.Size(254, 44)
        Me.IconToolStripButton4.Text = "Budget"
        Me.IconToolStripButton4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'IconToolStripButton3
        '
        Me.IconToolStripButton3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.IconToolStripButton3.IconChar = FontAwesome.Sharp.IconChar.MoneyBill
        Me.IconToolStripButton3.IconColor = System.Drawing.Color.Black
        Me.IconToolStripButton3.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.IconToolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.IconToolStripButton3.Margin = New System.Windows.Forms.Padding(0)
        Me.IconToolStripButton3.Name = "IconToolStripButton3"
        Me.IconToolStripButton3.Padding = New System.Windows.Forms.Padding(10)
        Me.IconToolStripButton3.Size = New System.Drawing.Size(254, 44)
        Me.IconToolStripButton3.Text = "Disbursement"
        Me.IconToolStripButton3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'IconToolStripButton5
        '
        Me.IconToolStripButton5.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.IconToolStripButton5.IconChar = FontAwesome.Sharp.IconChar.MoneyBillTrendUp
        Me.IconToolStripButton5.IconColor = System.Drawing.Color.Black
        Me.IconToolStripButton5.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.IconToolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.IconToolStripButton5.Margin = New System.Windows.Forms.Padding(0)
        Me.IconToolStripButton5.Name = "IconToolStripButton5"
        Me.IconToolStripButton5.Padding = New System.Windows.Forms.Padding(10)
        Me.IconToolStripButton5.Size = New System.Drawing.Size(254, 44)
        Me.IconToolStripButton5.Text = "Collection"
        Me.IconToolStripButton5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Black
        Me.Panel3.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.leganes_background
        Me.Panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.PictureBox1)
        Me.Panel3.Controls.Add(Me.Label2)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(256, 99)
        Me.Panel3.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label3.Location = New System.Drawing.Point(111, 83)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(139, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Powered by BLS Philippines"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.Leganes_Municipal_Seal
        Me.PictureBox1.Location = New System.Drawing.Point(0, 23)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(47, 43)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.DarkGray
        Me.Label2.Font = New System.Drawing.Font("Impact", 13.25!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label2.Location = New System.Drawing.Point(54, 34)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(168, 22)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Leganes Dashboard"
        '
        'Panel2
        '
        Me.Panel2.Location = New System.Drawing.Point(1141, 12)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(245, 669)
        Me.Panel2.TabIndex = 1
        '
        'NotifyIcon1
        '
        Me.NotifyIcon1.Text = "NotifyIcon1"
        Me.NotifyIcon1.Visible = True
        '
        'pnlDash
        '
        Me.pnlDash.BackColor = System.Drawing.Color.Transparent
        Me.pnlDash.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDash.Location = New System.Drawing.Point(256, 0)
        Me.pnlDash.Name = "pnlDash"
        Me.pnlDash.Size = New System.Drawing.Size(1142, 703)
        Me.pnlDash.TabIndex = 2
        '
        'IconToolStripButton1
        '
        Me.IconToolStripButton1.IconChar = FontAwesome.Sharp.IconChar.None
        Me.IconToolStripButton1.IconColor = System.Drawing.Color.Black
        Me.IconToolStripButton1.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.IconToolStripButton1.Name = "IconToolStripButton1"
        Me.IconToolStripButton1.Size = New System.Drawing.Size(23, 23)
        Me.IconToolStripButton1.Text = "IconToolStripButton1"
        '
        'frmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1398, 703)
        Me.Controls.Add(Me.pnlDash)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDashboard"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.Text = "Dashboard"
        Me.Panel1.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents NotifyIcon1 As NotifyIcon
    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents IconToolStripButton2 As FontAwesome.Sharp.IconToolStripButton
    Friend WithEvents IconToolStripButton4 As FontAwesome.Sharp.IconToolStripButton
    Friend WithEvents IconToolStripButton5 As FontAwesome.Sharp.IconToolStripButton
    Friend WithEvents IconToolStripButton3 As FontAwesome.Sharp.IconToolStripButton
    Friend WithEvents pnlDash As Panel
    Friend WithEvents IconToolStripButton1 As FontAwesome.Sharp.IconToolStripButton
End Class
