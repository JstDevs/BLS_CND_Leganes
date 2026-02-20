<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmBatchExcelUpload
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBatchExcelUpload))
        Me.cbxSubdepartment = New System.Windows.Forms.ComboBox()
        Me.cbxDepartment = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnUpload = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtFileToUpload = New System.Windows.Forms.TextBox()
        Me.btnExportToExcel = New System.Windows.Forms.Button()
        Me.OpenFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.lblProgess = New System.Windows.Forms.Label()
        Me.pnlMain = New System.Windows.Forms.Panel()
        Me.lblPages = New System.Windows.Forms.Label()
        Me.lblDocuments = New System.Windows.Forms.Label()
        Me.pnlProgress = New System.Windows.Forms.Panel()
        Me.pnlMain.SuspendLayout()
        Me.pnlProgress.SuspendLayout()
        Me.SuspendLayout()
        '
        'cbxSubdepartment
        '
        Me.cbxSubdepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxSubdepartment.FormattingEnabled = True
        Me.cbxSubdepartment.Location = New System.Drawing.Point(119, 41)
        Me.cbxSubdepartment.Name = "cbxSubdepartment"
        Me.cbxSubdepartment.Size = New System.Drawing.Size(292, 21)
        Me.cbxSubdepartment.TabIndex = 6
        '
        'cbxDepartment
        '
        Me.cbxDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxDepartment.FormattingEnabled = True
        Me.cbxDepartment.Location = New System.Drawing.Point(119, 14)
        Me.cbxDepartment.Name = "cbxDepartment"
        Me.cbxDepartment.Size = New System.Drawing.Size(292, 21)
        Me.cbxDepartment.TabIndex = 5
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(13, 44)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(88, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Subdepartment : "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(13, 17)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Department : "
        '
        'btnUpload
        '
        Me.btnUpload.Location = New System.Drawing.Point(382, 68)
        Me.btnUpload.Name = "btnUpload"
        Me.btnUpload.Size = New System.Drawing.Size(29, 23)
        Me.btnUpload.TabIndex = 9
        Me.btnUpload.Text = "...."
        Me.btnUpload.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(13, 71)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 13)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "Upload File :"
        '
        'txtFileToUpload
        '
        Me.txtFileToUpload.Enabled = False
        Me.txtFileToUpload.Location = New System.Drawing.Point(119, 68)
        Me.txtFileToUpload.Name = "txtFileToUpload"
        Me.txtFileToUpload.ReadOnly = True
        Me.txtFileToUpload.Size = New System.Drawing.Size(257, 20)
        Me.txtFileToUpload.TabIndex = 10
        Me.txtFileToUpload.TabStop = False
        '
        'btnExportToExcel
        '
        Me.btnExportToExcel.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExportToExcel.Image = CType(resources.GetObject("btnExportToExcel.Image"), System.Drawing.Image)
        Me.btnExportToExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExportToExcel.Location = New System.Drawing.Point(142, 100)
        Me.btnExportToExcel.Name = "btnExportToExcel"
        Me.btnExportToExcel.Size = New System.Drawing.Size(124, 25)
        Me.btnExportToExcel.TabIndex = 16
        Me.btnExportToExcel.Text = "Start &Upload"
        Me.btnExportToExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnExportToExcel.UseVisualStyleBackColor = True
        '
        'OpenFileDialog
        '
        Me.OpenFileDialog.FileName = "OpenFileDialog1"
        Me.OpenFileDialog.Filter = """Excel File|*.xlsx;*.xls"""
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(15, 26)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(586, 23)
        Me.ProgressBar1.TabIndex = 18
        '
        'lblProgess
        '
        Me.lblProgess.BackColor = System.Drawing.Color.Transparent
        Me.lblProgess.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblProgess.Location = New System.Drawing.Point(15, 0)
        Me.lblProgess.Name = "lblProgess"
        Me.lblProgess.Size = New System.Drawing.Size(586, 23)
        Me.lblProgess.TabIndex = 19
        Me.lblProgess.Text = "Label1"
        Me.lblProgess.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlMain
        '
        Me.pnlMain.Controls.Add(Me.lblPages)
        Me.pnlMain.Controls.Add(Me.lblDocuments)
        Me.pnlMain.Controls.Add(Me.cbxDepartment)
        Me.pnlMain.Controls.Add(Me.Label4)
        Me.pnlMain.Controls.Add(Me.Label5)
        Me.pnlMain.Controls.Add(Me.btnExportToExcel)
        Me.pnlMain.Controls.Add(Me.cbxSubdepartment)
        Me.pnlMain.Controls.Add(Me.btnUpload)
        Me.pnlMain.Controls.Add(Me.txtFileToUpload)
        Me.pnlMain.Controls.Add(Me.Label3)
        Me.pnlMain.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlMain.Location = New System.Drawing.Point(0, 0)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Size = New System.Drawing.Size(613, 134)
        Me.pnlMain.TabIndex = 0
        '
        'lblPages
        '
        Me.lblPages.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblPages.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPages.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblPages.Location = New System.Drawing.Point(417, 71)
        Me.lblPages.Name = "lblPages"
        Me.lblPages.Size = New System.Drawing.Size(184, 54)
        Me.lblPages.TabIndex = 18
        Me.lblPages.Text = "Pages"
        Me.lblPages.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblDocuments
        '
        Me.lblDocuments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblDocuments.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDocuments.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblDocuments.Location = New System.Drawing.Point(417, 14)
        Me.lblDocuments.Name = "lblDocuments"
        Me.lblDocuments.Size = New System.Drawing.Size(184, 54)
        Me.lblDocuments.TabIndex = 17
        Me.lblDocuments.Text = "Documents"
        Me.lblDocuments.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlProgress
        '
        Me.pnlProgress.Controls.Add(Me.lblProgess)
        Me.pnlProgress.Controls.Add(Me.ProgressBar1)
        Me.pnlProgress.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlProgress.Location = New System.Drawing.Point(0, 134)
        Me.pnlProgress.Name = "pnlProgress"
        Me.pnlProgress.Size = New System.Drawing.Size(613, 54)
        Me.pnlProgress.TabIndex = 2
        '
        'frmBatchExcelUpload
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(613, 208)
        Me.Controls.Add(Me.pnlProgress)
        Me.Controls.Add(Me.pnlMain)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmBatchExcelUpload"
        Me.Text = "Batch Excel Upload"
        Me.pnlMain.ResumeLayout(False)
        Me.pnlMain.PerformLayout()
        Me.pnlProgress.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents cbxSubdepartment As ComboBox
    Friend WithEvents cbxDepartment As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnUpload As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents txtFileToUpload As TextBox
    Friend WithEvents btnExportToExcel As Button
    Friend WithEvents OpenFileDialog As OpenFileDialog
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents lblProgess As Label
    Friend WithEvents pnlMain As Panel
    Friend WithEvents pnlProgress As Panel
    Friend WithEvents lblPages As Label
    Friend WithEvents lblDocuments As Label
End Class
