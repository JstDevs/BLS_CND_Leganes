<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPropert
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPropert))
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.FlowLayoutPanel3 = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblKind = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.lblClassification = New System.Windows.Forms.Label()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.lblArea = New System.Windows.Forms.Label()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.lblMarketValue = New System.Windows.Forms.Label()
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.lblActualUse = New System.Windows.Forms.Label()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.AssessmentLevel = New System.Windows.Forms.Label()
        Me.TextBox7 = New System.Windows.Forms.TextBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.FlowLayoutPanel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Left
        Me.DataGridView1.Location = New System.Drawing.Point(0, 0)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(296, 450)
        Me.DataGridView1.TabIndex = 0
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.FlowLayoutPanel1.Controls.Add(Me.FlowLayoutPanel3)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(296, 0)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(504, 450)
        Me.FlowLayoutPanel1.TabIndex = 1
        '
        'FlowLayoutPanel3
        '
        Me.FlowLayoutPanel3.Controls.Add(Me.lblKind)
        Me.FlowLayoutPanel3.Controls.Add(Me.TextBox1)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblClassification)
        Me.FlowLayoutPanel3.Controls.Add(Me.TextBox2)
        Me.FlowLayoutPanel3.Controls.Add(Me.Label3)
        Me.FlowLayoutPanel3.Controls.Add(Me.TextBox3)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblArea)
        Me.FlowLayoutPanel3.Controls.Add(Me.TextBox4)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblMarketValue)
        Me.FlowLayoutPanel3.Controls.Add(Me.TextBox5)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblActualUse)
        Me.FlowLayoutPanel3.Controls.Add(Me.TextBox6)
        Me.FlowLayoutPanel3.Controls.Add(Me.AssessmentLevel)
        Me.FlowLayoutPanel3.Controls.Add(Me.TextBox7)
        Me.FlowLayoutPanel3.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.FlowLayoutPanel3.Location = New System.Drawing.Point(3, 3)
        Me.FlowLayoutPanel3.Name = "FlowLayoutPanel3"
        Me.FlowLayoutPanel3.Size = New System.Drawing.Size(200, 435)
        Me.FlowLayoutPanel3.TabIndex = 1
        '
        'lblKind
        '
        Me.lblKind.AutoSize = True
        Me.lblKind.Location = New System.Drawing.Point(3, 0)
        Me.lblKind.Name = "lblKind"
        Me.lblKind.Size = New System.Drawing.Size(31, 13)
        Me.lblKind.TabIndex = 6
        Me.lblKind.Text = "Kind:"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(3, 16)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(186, 20)
        Me.TextBox1.TabIndex = 0
        '
        'lblClassification
        '
        Me.lblClassification.AutoSize = True
        Me.lblClassification.Location = New System.Drawing.Point(3, 39)
        Me.lblClassification.Name = "lblClassification"
        Me.lblClassification.Size = New System.Drawing.Size(71, 13)
        Me.lblClassification.TabIndex = 7
        Me.lblClassification.Text = "Classification:"
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(3, 55)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(186, 20)
        Me.TextBox2.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(3, 78)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(90, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "SubClassification:"
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(3, 94)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(186, 20)
        Me.TextBox3.TabIndex = 2
        '
        'lblArea
        '
        Me.lblArea.AutoSize = True
        Me.lblArea.Location = New System.Drawing.Point(3, 117)
        Me.lblArea.Name = "lblArea"
        Me.lblArea.Size = New System.Drawing.Size(55, 13)
        Me.lblArea.TabIndex = 10
        Me.lblArea.Text = "Area Size:"
        '
        'TextBox4
        '
        Me.TextBox4.Location = New System.Drawing.Point(3, 133)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(186, 20)
        Me.TextBox4.TabIndex = 3
        '
        'lblMarketValue
        '
        Me.lblMarketValue.AutoSize = True
        Me.lblMarketValue.Location = New System.Drawing.Point(3, 156)
        Me.lblMarketValue.Name = "lblMarketValue"
        Me.lblMarketValue.Size = New System.Drawing.Size(73, 13)
        Me.lblMarketValue.TabIndex = 9
        Me.lblMarketValue.Text = "Market Value:"
        '
        'TextBox5
        '
        Me.TextBox5.Location = New System.Drawing.Point(3, 172)
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Size = New System.Drawing.Size(186, 20)
        Me.TextBox5.TabIndex = 4
        '
        'lblActualUse
        '
        Me.lblActualUse.AutoSize = True
        Me.lblActualUse.Location = New System.Drawing.Point(3, 195)
        Me.lblActualUse.Name = "lblActualUse"
        Me.lblActualUse.Size = New System.Drawing.Size(62, 13)
        Me.lblActualUse.TabIndex = 11
        Me.lblActualUse.Text = "Actual Use:"
        '
        'TextBox6
        '
        Me.TextBox6.Location = New System.Drawing.Point(3, 211)
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Size = New System.Drawing.Size(186, 20)
        Me.TextBox6.TabIndex = 5
        '
        'AssessmentLevel
        '
        Me.AssessmentLevel.AutoSize = True
        Me.AssessmentLevel.Location = New System.Drawing.Point(3, 234)
        Me.AssessmentLevel.Name = "AssessmentLevel"
        Me.AssessmentLevel.Size = New System.Drawing.Size(95, 13)
        Me.AssessmentLevel.TabIndex = 12
        Me.AssessmentLevel.Text = "Assessment Level:"
        '
        'TextBox7
        '
        Me.TextBox7.Location = New System.Drawing.Point(3, 250)
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.Size = New System.Drawing.Size(186, 20)
        Me.TextBox7.TabIndex = 13
        '
        'frmPropert
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.FlowLayoutPanel1)
        Me.Controls.Add(Me.DataGridView1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmPropert"
        Me.Text = "Property"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.FlowLayoutPanel3.ResumeLayout(False)
        Me.FlowLayoutPanel3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents FlowLayoutPanel3 As FlowLayoutPanel
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents lblKind As Label
    Friend WithEvents lblClassification As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblArea As Label
    Friend WithEvents lblMarketValue As Label
    Friend WithEvents lblActualUse As Label
    Friend WithEvents AssessmentLevel As Label
    Friend WithEvents TextBox7 As TextBox
End Class
