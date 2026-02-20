<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmJobDetails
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmJobDetails))
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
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
        Me.gbList = New System.Windows.Forms.GroupBox()
        Me.pnlJobDetails = New System.Windows.Forms.Panel()
        Me.dgList = New System.Windows.Forms.DataGridView()
        Me.pnlAdd = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.gbDetails = New System.Windows.Forms.GroupBox()
        Me.dtpClosingDate = New System.Windows.Forms.DateTimePicker()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtQualifications = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtContactDetails = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.cbxContactPerson = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.cbxWorkExperience = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cbxEducation = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtMonthlySalary = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cbxClassification = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cbxTitle = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cbxPlaceOfAssignment = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.tsDescription.SuspendLayout()
        Me.gbList.SuspendLayout()
        Me.pnlJobDetails.SuspendLayout()
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAdd.SuspendLayout()
        Me.gbDetails.SuspendLayout()
        Me.SuspendLayout()
        '
        'tsDescription
        '
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.ToolStripSeparator1, Me.btnEdit, Me.btnDelete, Me.ToolStripSeparator4, Me.btnSave, Me.ToolStripSeparator2, Me.btnCancel, Me.ToolStripSeparator3, Me.btnClose})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(894, 27)
        Me.tsDescription.TabIndex = 0
        Me.tsDescription.Text = "ToolStrip2"
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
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
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(62, 24)
        Me.btnEdit.Text = "&EDIT"
        '
        'btnDelete
        '
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 24)
        Me.btnClose.Text = "CL&OSE"
        '
        'gbList
        '
        Me.gbList.Controls.Add(Me.pnlJobDetails)
        Me.gbList.Dock = System.Windows.Forms.DockStyle.Left
        Me.gbList.Location = New System.Drawing.Point(0, 27)
        Me.gbList.Name = "gbList"
        Me.gbList.Size = New System.Drawing.Size(487, 423)
        Me.gbList.TabIndex = 4
        Me.gbList.TabStop = False
        Me.gbList.Text = "List"
        '
        'pnlJobDetails
        '
        Me.pnlJobDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlJobDetails.Controls.Add(Me.dgList)
        Me.pnlJobDetails.Controls.Add(Me.pnlAdd)
        Me.pnlJobDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlJobDetails.Location = New System.Drawing.Point(3, 16)
        Me.pnlJobDetails.Name = "pnlJobDetails"
        Me.pnlJobDetails.Size = New System.Drawing.Size(481, 404)
        Me.pnlJobDetails.TabIndex = 4
        '
        'dgList
        '
        Me.dgList.AllowUserToAddRows = False
        Me.dgList.AllowUserToDeleteRows = False
        Me.dgList.AllowUserToOrderColumns = True
        Me.dgList.AllowUserToResizeRows = False
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.LightGray
        Me.dgList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle2
        Me.dgList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgList.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgList.Cursor = System.Windows.Forms.Cursors.Default
        Me.dgList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgList.GridColor = System.Drawing.Color.Gainsboro
        Me.dgList.Location = New System.Drawing.Point(0, 45)
        Me.dgList.Name = "dgList"
        Me.dgList.ReadOnly = True
        Me.dgList.RowHeadersVisible = False
        Me.dgList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgList.Size = New System.Drawing.Size(479, 357)
        Me.dgList.TabIndex = 3
        '
        'pnlAdd
        '
        Me.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAdd.Controls.Add(Me.Label1)
        Me.pnlAdd.Controls.Add(Me.btnSearch)
        Me.pnlAdd.Controls.Add(Me.txtSearch)
        Me.pnlAdd.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlAdd.Location = New System.Drawing.Point(0, 0)
        Me.pnlAdd.Name = "pnlAdd"
        Me.pnlAdd.Size = New System.Drawing.Size(479, 45)
        Me.pnlAdd.TabIndex = 14
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Search :"
        '
        'btnSearch
        '
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(437, 10)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(37, 23)
        Me.btnSearch.TabIndex = 2
        Me.btnSearch.Text = ". . ."
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(60, 11)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(371, 20)
        Me.txtSearch.TabIndex = 0
        '
        'gbDetails
        '
        Me.gbDetails.Controls.Add(Me.dtpClosingDate)
        Me.gbDetails.Controls.Add(Me.Label12)
        Me.gbDetails.Controls.Add(Me.txtDescription)
        Me.gbDetails.Controls.Add(Me.Label11)
        Me.gbDetails.Controls.Add(Me.txtQualifications)
        Me.gbDetails.Controls.Add(Me.Label10)
        Me.gbDetails.Controls.Add(Me.txtContactDetails)
        Me.gbDetails.Controls.Add(Me.Label9)
        Me.gbDetails.Controls.Add(Me.cbxContactPerson)
        Me.gbDetails.Controls.Add(Me.Label8)
        Me.gbDetails.Controls.Add(Me.cbxWorkExperience)
        Me.gbDetails.Controls.Add(Me.Label7)
        Me.gbDetails.Controls.Add(Me.cbxEducation)
        Me.gbDetails.Controls.Add(Me.Label6)
        Me.gbDetails.Controls.Add(Me.txtMonthlySalary)
        Me.gbDetails.Controls.Add(Me.Label5)
        Me.gbDetails.Controls.Add(Me.cbxClassification)
        Me.gbDetails.Controls.Add(Me.Label4)
        Me.gbDetails.Controls.Add(Me.cbxTitle)
        Me.gbDetails.Controls.Add(Me.Label3)
        Me.gbDetails.Controls.Add(Me.cbxPlaceOfAssignment)
        Me.gbDetails.Controls.Add(Me.Label2)
        Me.gbDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbDetails.Location = New System.Drawing.Point(497, 27)
        Me.gbDetails.Name = "gbDetails"
        Me.gbDetails.Size = New System.Drawing.Size(397, 423)
        Me.gbDetails.TabIndex = 5
        Me.gbDetails.TabStop = False
        Me.gbDetails.Text = "Details"
        '
        'dtpClosingDate
        '
        Me.dtpClosingDate.Location = New System.Drawing.Point(126, 392)
        Me.dtpClosingDate.Name = "dtpClosingDate"
        Me.dtpClosingDate.Size = New System.Drawing.Size(256, 20)
        Me.dtpClosingDate.TabIndex = 21
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(8, 396)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(73, 13)
        Me.Label12.TabIndex = 20
        Me.Label12.Text = "Closing Date :"
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(126, 313)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDescription.Size = New System.Drawing.Size(256, 74)
        Me.txtDescription.TabIndex = 19
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(9, 316)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(66, 13)
        Me.Label11.TabIndex = 18
        Me.Label11.Text = "Description :"
        '
        'txtQualifications
        '
        Me.txtQualifications.Location = New System.Drawing.Point(126, 233)
        Me.txtQualifications.Multiline = True
        Me.txtQualifications.Name = "txtQualifications"
        Me.txtQualifications.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtQualifications.Size = New System.Drawing.Size(256, 74)
        Me.txtQualifications.TabIndex = 17
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(9, 236)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(76, 13)
        Me.Label10.TabIndex = 16
        Me.Label10.Text = "Qualifications :"
        '
        'txtContactDetails
        '
        Me.txtContactDetails.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtContactDetails.Enabled = False
        Me.txtContactDetails.Location = New System.Drawing.Point(126, 207)
        Me.txtContactDetails.Name = "txtContactDetails"
        Me.txtContactDetails.Size = New System.Drawing.Size(256, 20)
        Me.txtContactDetails.TabIndex = 15
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(9, 210)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(85, 13)
        Me.Label9.TabIndex = 14
        Me.Label9.Text = "Contact Details :"
        '
        'cbxContactPerson
        '
        Me.cbxContactPerson.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxContactPerson.FormattingEnabled = True
        Me.cbxContactPerson.Location = New System.Drawing.Point(126, 180)
        Me.cbxContactPerson.Name = "cbxContactPerson"
        Me.cbxContactPerson.Size = New System.Drawing.Size(256, 21)
        Me.cbxContactPerson.TabIndex = 13
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(9, 183)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(86, 13)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "Contact Person :"
        '
        'cbxWorkExperience
        '
        Me.cbxWorkExperience.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxWorkExperience.FormattingEnabled = True
        Me.cbxWorkExperience.Location = New System.Drawing.Point(126, 153)
        Me.cbxWorkExperience.Name = "cbxWorkExperience"
        Me.cbxWorkExperience.Size = New System.Drawing.Size(256, 21)
        Me.cbxWorkExperience.TabIndex = 11
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(9, 155)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(95, 13)
        Me.Label7.TabIndex = 10
        Me.Label7.Text = "Work Experience :"
        '
        'cbxEducation
        '
        Me.cbxEducation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxEducation.FormattingEnabled = True
        Me.cbxEducation.Location = New System.Drawing.Point(126, 126)
        Me.cbxEducation.Name = "cbxEducation"
        Me.cbxEducation.Size = New System.Drawing.Size(256, 21)
        Me.cbxEducation.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(9, 128)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(61, 13)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Education :"
        '
        'txtMonthlySalary
        '
        Me.txtMonthlySalary.Location = New System.Drawing.Point(126, 100)
        Me.txtMonthlySalary.Name = "txtMonthlySalary"
        Me.txtMonthlySalary.Size = New System.Drawing.Size(256, 20)
        Me.txtMonthlySalary.TabIndex = 7
        Me.txtMonthlySalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(9, 103)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(82, 13)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Monthly Salary :"
        '
        'cbxClassification
        '
        Me.cbxClassification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxClassification.FormattingEnabled = True
        Me.cbxClassification.Location = New System.Drawing.Point(126, 73)
        Me.cbxClassification.Name = "cbxClassification"
        Me.cbxClassification.Size = New System.Drawing.Size(256, 21)
        Me.cbxClassification.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(9, 76)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(74, 13)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Classification :"
        '
        'cbxTitle
        '
        Me.cbxTitle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxTitle.FormattingEnabled = True
        Me.cbxTitle.Location = New System.Drawing.Point(126, 46)
        Me.cbxTitle.Name = "cbxTitle"
        Me.cbxTitle.Size = New System.Drawing.Size(256, 21)
        Me.cbxTitle.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(9, 49)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(33, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Title :"
        '
        'cbxPlaceOfAssignment
        '
        Me.cbxPlaceOfAssignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxPlaceOfAssignment.FormattingEnabled = True
        Me.cbxPlaceOfAssignment.Location = New System.Drawing.Point(126, 19)
        Me.cbxPlaceOfAssignment.Name = "cbxPlaceOfAssignment"
        Me.cbxPlaceOfAssignment.Size = New System.Drawing.Size(256, 21)
        Me.cbxPlaceOfAssignment.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 21)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(54, 13)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Location :"
        '
        'Panel1
        '
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(487, 27)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(10, 423)
        Me.Panel1.TabIndex = 6
        '
        'frmJobDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(894, 450)
        Me.Controls.Add(Me.gbDetails)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.gbList)
        Me.Controls.Add(Me.tsDescription)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmJobDetails"
        Me.Text = "Job Details"
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.gbList.ResumeLayout(False)
        Me.pnlJobDetails.ResumeLayout(False)
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAdd.ResumeLayout(False)
        Me.pnlAdd.PerformLayout()
        Me.gbDetails.ResumeLayout(False)
        Me.gbDetails.PerformLayout()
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
    Friend WithEvents gbList As GroupBox
    Friend WithEvents pnlJobDetails As Panel
    Friend WithEvents dgList As DataGridView
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents gbDetails As GroupBox
    Friend WithEvents cbxPlaceOfAssignment As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents dtpClosingDate As DateTimePicker
    Friend WithEvents Label12 As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtQualifications As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtContactDetails As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents cbxContactPerson As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents cbxWorkExperience As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents cbxEducation As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtMonthlySalary As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cbxClassification As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cbxTitle As ComboBox
    Friend WithEvents Label3 As Label
End Class
