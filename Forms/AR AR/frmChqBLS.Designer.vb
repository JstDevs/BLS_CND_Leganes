<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmChqBLS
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChqBLS))
        Me.lblTtleAccntNo = New System.Windows.Forms.Label()
        Me.lblAccntNo = New System.Windows.Forms.Label()
        Me.lblTtlAccntName = New System.Windows.Forms.Label()
        Me.lblTtlMember = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtPayToTheOrderOf = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPeso = New System.Windows.Forms.TextBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.DateChequeDate = New System.Windows.Forms.DateTimePicker()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTtleAccntNo
        '
        Me.lblTtleAccntNo.AutoSize = True
        Me.lblTtleAccntNo.Location = New System.Drawing.Point(12, 9)
        Me.lblTtleAccntNo.Name = "lblTtleAccntNo"
        Me.lblTtleAccntNo.Size = New System.Drawing.Size(67, 13)
        Me.lblTtleAccntNo.TabIndex = 0
        Me.lblTtleAccntNo.Text = "Account No."
        '
        'lblAccntNo
        '
        Me.lblAccntNo.AutoSize = True
        Me.lblAccntNo.Location = New System.Drawing.Point(13, 27)
        Me.lblAccntNo.Name = "lblAccntNo"
        Me.lblAccntNo.Size = New System.Drawing.Size(39, 13)
        Me.lblAccntNo.TabIndex = 1
        Me.lblAccntNo.Text = "Label2"
        '
        'lblTtlAccntName
        '
        Me.lblTtlAccntName.AutoSize = True
        Me.lblTtlAccntName.Location = New System.Drawing.Point(286, 9)
        Me.lblTtlAccntName.Name = "lblTtlAccntName"
        Me.lblTtlAccntName.Size = New System.Drawing.Size(78, 13)
        Me.lblTtlAccntName.TabIndex = 2
        Me.lblTtlAccntName.Text = "Account Name"
        '
        'lblTtlMember
        '
        Me.lblTtlMember.AutoSize = True
        Me.lblTtlMember.Location = New System.Drawing.Point(12, 63)
        Me.lblTtlMember.Name = "lblTtlMember"
        Me.lblTtlMember.Size = New System.Drawing.Size(86, 13)
        Me.lblTtlMember.TabIndex = 3
        Me.lblTtlMember.Text = """Member: PDIC"""
        '
        'Label1
        '
        Me.Label1.AutoEllipsis = True
        Me.Label1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 87)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(114, 46)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "PAY TO THE ORDER   OF "
        Me.Label1.UseMnemonic = False
        '
        'txtPayToTheOrderOf
        '
        Me.txtPayToTheOrderOf.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPayToTheOrderOf.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPayToTheOrderOf.Location = New System.Drawing.Point(123, 96)
        Me.txtPayToTheOrderOf.Name = "txtPayToTheOrderOf"
        Me.txtPayToTheOrderOf.Size = New System.Drawing.Size(584, 37)
        Me.txtPayToTheOrderOf.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoEllipsis = True
        Me.Label2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(8, 165)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 23)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "PESOS"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label2.UseMnemonic = False
        '
        'txtPeso
        '
        Me.txtPeso.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPeso.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPeso.Location = New System.Drawing.Point(75, 153)
        Me.txtPeso.Name = "txtPeso"
        Me.txtPeso.Size = New System.Drawing.Size(947, 37)
        Me.txtPeso.TabIndex = 7
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(104, 219)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(247, 48)
        Me.PictureBox2.TabIndex = 9
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(12, 207)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(86, 80)
        Me.PictureBox1.TabIndex = 8
        Me.PictureBox1.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoEllipsis = True
        Me.Label3.AutoSize = True
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(104, 267)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(184, 16)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "PASEO DE ROXAS BRANCH"
        Me.Label3.UseMnemonic = False
        '
        'Label4
        '
        Me.Label4.AutoEllipsis = True
        Me.Label4.AutoSize = True
        Me.Label4.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(104, 283)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(291, 16)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "ASIA TOWER COND., PASEO DE ROXAS COR"
        Me.Label4.UseMnemonic = False
        '
        'Label5
        '
        Me.Label5.AutoEllipsis = True
        Me.Label5.AutoSize = True
        Me.Label5.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(104, 299)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(171, 16)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "BENAVIDEZ STS., MAKATI"
        Me.Label5.UseMnemonic = False
        '
        'TextBox1
        '
        Me.TextBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(745, 93)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(265, 40)
        Me.TextBox1.TabIndex = 13
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(721, 100)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(22, 23)
        Me.Label6.TabIndex = 14
        Me.Label6.Text = "₱ "
        '
        'Label7
        '
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(722, 67)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(55, 23)
        Me.Label7.TabIndex = 15
        Me.Label7.Text = "DATE"
        '
        'DateChequeDate
        '
        Me.DateChequeDate.Location = New System.Drawing.Point(781, 66)
        Me.DateChequeDate.MinDate = New Date(1955, 12, 31, 0, 0, 0, 0)
        Me.DateChequeDate.Name = "DateChequeDate"
        Me.DateChequeDate.Size = New System.Drawing.Size(227, 20)
        Me.DateChequeDate.TabIndex = 127
        '
        'PictureBox3
        '
        Me.PictureBox3.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.PictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox3.Location = New System.Drawing.Point(512, 240)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(241, 79)
        Me.PictureBox3.TabIndex = 128
        Me.PictureBox3.TabStop = False
        '
        'PictureBox4
        '
        Me.PictureBox4.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.PictureBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox4.Location = New System.Drawing.Point(781, 240)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(241, 79)
        Me.PictureBox4.TabIndex = 129
        Me.PictureBox4.TabStop = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(780, 9)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(63, 13)
        Me.Label8.TabIndex = 130
        Me.Label8.Text = "CHECK No."
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.SystemColors.ButtonShadow
        Me.Label9.Location = New System.Drawing.Point(980, 9)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(36, 12)
        Me.Label9.TabIndex = 132
        Me.Label9.Text = "BRSTN"
        '
        'Label11
        '
        Me.Label11.AutoEllipsis = True
        Me.Label11.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(781, 22)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(112, 23)
        Me.Label11.TabIndex = 134
        Me.Label11.Text = "0000000000"
        Me.Label11.UseMnemonic = False
        '
        'Label10
        '
        Me.Label10.AutoEllipsis = True
        Me.Label10.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(974, 22)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(48, 18)
        Me.Label10.TabIndex = 135
        Me.Label10.Text = "00000"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.Label10.UseMnemonic = False
        '
        'Label12
        '
        Me.Label12.AutoEllipsis = True
        Me.Label12.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(978, 39)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(44, 18)
        Me.Label12.TabIndex = 136
        Me.Label12.Text = "0000"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.Label12.UseMnemonic = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(420, 193)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(602, 13)
        Me.Label13.TabIndex = 137
        Me.Label13.Text = """I/We allow the electronic clearing of this check and herebt waive the presentati" &
    "on for payment of this original to LANDBANK"""
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(79, 367)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(0, 37)
        Me.Label14.TabIndex = 138
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(606, 8)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(45, 13)
        Me.Label15.TabIndex = 139
        Me.Label15.Text = "Label15"
        '
        'frmChqBLS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1034, 423)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.PictureBox4)
        Me.Controls.Add(Me.PictureBox3)
        Me.Controls.Add(Me.DateChequeDate)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtPayToTheOrderOf)
        Me.Controls.Add(Me.txtPeso)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblTtlMember)
        Me.Controls.Add(Me.lblTtlAccntName)
        Me.Controls.Add(Me.lblAccntNo)
        Me.Controls.Add(Me.lblTtleAccntNo)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label7)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(1050, 462)
        Me.Name = "frmChqBLS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds
        Me.Text = "Cheque"
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTtleAccntNo As Label
    Friend WithEvents lblAccntNo As Label
    Friend WithEvents lblTtlAccntName As Label
    Friend WithEvents lblTtlMember As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtPayToTheOrderOf As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPeso As TextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents DateChequeDate As DateTimePicker
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
End Class
