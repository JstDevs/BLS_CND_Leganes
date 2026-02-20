<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dialogExcelTool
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(dialogExcelTool))
        Me.btnUpload = New System.Windows.Forms.Button()
        Me.txtFileToUpload = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnExportToExcel = New System.Windows.Forms.Button()
        Me.pnlProgress = New System.Windows.Forms.Panel()
        Me.lblProgress = New System.Windows.Forms.Label()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.pnlProgress.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnUpload
        '
        Me.btnUpload.Location = New System.Drawing.Point(375, 81)
        Me.btnUpload.Name = "btnUpload"
        Me.btnUpload.Size = New System.Drawing.Size(29, 23)
        Me.btnUpload.TabIndex = 17
        Me.btnUpload.Text = "...."
        Me.btnUpload.UseVisualStyleBackColor = True
        '
        'txtFileToUpload
        '
        Me.txtFileToUpload.Enabled = False
        Me.txtFileToUpload.Location = New System.Drawing.Point(112, 81)
        Me.txtFileToUpload.Name = "txtFileToUpload"
        Me.txtFileToUpload.ReadOnly = True
        Me.txtFileToUpload.Size = New System.Drawing.Size(257, 20)
        Me.txtFileToUpload.TabIndex = 18
        Me.txtFileToUpload.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(6, 84)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 13)
        Me.Label3.TabIndex = 19
        Me.Label3.Text = "Upload File :"
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
        Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button1.Location = New System.Drawing.Point(112, 40)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(140, 25)
        Me.Button1.TabIndex = 21
        Me.Button1.Text = "Create Excel"
        Me.Button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button1.UseVisualStyleBackColor = True
        '
        'btnExportToExcel
        '
        Me.btnExportToExcel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExportToExcel.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.upload
        Me.btnExportToExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExportToExcel.Location = New System.Drawing.Point(258, 40)
        Me.btnExportToExcel.Name = "btnExportToExcel"
        Me.btnExportToExcel.Size = New System.Drawing.Size(124, 25)
        Me.btnExportToExcel.TabIndex = 20
        Me.btnExportToExcel.Text = "Start &Upload"
        Me.btnExportToExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnExportToExcel.UseVisualStyleBackColor = True
        '
        'pnlProgress
        '
        Me.pnlProgress.Controls.Add(Me.lblProgress)
        Me.pnlProgress.Controls.Add(Me.ProgressBar1)
        Me.pnlProgress.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlProgress.Location = New System.Drawing.Point(0, 125)
        Me.pnlProgress.Name = "pnlProgress"
        Me.pnlProgress.Size = New System.Drawing.Size(441, 54)
        Me.pnlProgress.TabIndex = 22
        '
        'lblProgress
        '
        Me.lblProgress.BackColor = System.Drawing.Color.Transparent
        Me.lblProgress.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblProgress.Location = New System.Drawing.Point(15, 3)
        Me.lblProgress.Name = "lblProgress"
        Me.lblProgress.Size = New System.Drawing.Size(410, 20)
        Me.lblProgress.TabIndex = 19
        Me.lblProgress.Text = "Loading..."
        Me.lblProgress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(15, 26)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(410, 23)
        Me.ProgressBar1.TabIndex = 18
        '
        'dialogExcelTool
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(441, 179)
        Me.Controls.Add(Me.pnlProgress)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnExportToExcel)
        Me.Controls.Add(Me.btnUpload)
        Me.Controls.Add(Me.txtFileToUpload)
        Me.Controls.Add(Me.Label3)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "dialogExcelTool"
        Me.Text = "Excel Tool"
        Me.pnlProgress.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnExportToExcel As Button
    Friend WithEvents btnUpload As Button
    Friend WithEvents txtFileToUpload As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents pnlProgress As Panel
    Friend WithEvents lblProgress As Label
    Friend WithEvents ProgressBar1 As ProgressBar
End Class
