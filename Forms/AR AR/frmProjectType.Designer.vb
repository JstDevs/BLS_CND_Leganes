<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmProjectType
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmProjectType))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.dgList = New System.Windows.Forms.DataGridView()
        Me.pnlAdd = New System.Windows.Forms.Panel()
        Me.pnlJobDetails = New System.Windows.Forms.Panel()
        Me.gbList = New System.Windows.Forms.GroupBox()
        Me.gbDescription = New System.Windows.Forms.GroupBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtProjectType = New System.Windows.Forms.TextBox()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsDescription = New System.Windows.Forms.ToolStrip()
        Me.btnAdd = New System.Windows.Forms.ToolStripButton()
        Me.btnEdit = New System.Windows.Forms.ToolStripButton()
        Me.btnDelete = New System.Windows.Forms.ToolStripButton()
        Me.btnSave = New System.Windows.Forms.ToolStripButton()
        Me.btnCancel = New System.Windows.Forms.ToolStripButton()
        Me.btnClose = New System.Windows.Forms.ToolStripButton()
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAdd.SuspendLayout()
        Me.pnlJobDetails.SuspendLayout()
        Me.gbList.SuspendLayout()
        Me.gbDescription.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.SuspendLayout()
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
        Me.btnSearch.Location = New System.Drawing.Point(389, 10)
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
        Me.txtSearch.Size = New System.Drawing.Size(328, 20)
        Me.txtSearch.TabIndex = 0
        '
        'dgList
        '
        Me.dgList.AllowUserToAddRows = False
        Me.dgList.AllowUserToDeleteRows = False
        Me.dgList.AllowUserToOrderColumns = True
        Me.dgList.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray
        Me.dgList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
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
        Me.dgList.Size = New System.Drawing.Size(463, 369)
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
        Me.pnlAdd.Size = New System.Drawing.Size(463, 45)
        Me.pnlAdd.TabIndex = 14
        '
        'pnlJobDetails
        '
        Me.pnlJobDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlJobDetails.Controls.Add(Me.dgList)
        Me.pnlJobDetails.Controls.Add(Me.pnlAdd)
        Me.pnlJobDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlJobDetails.Location = New System.Drawing.Point(3, 16)
        Me.pnlJobDetails.Name = "pnlJobDetails"
        Me.pnlJobDetails.Size = New System.Drawing.Size(465, 416)
        Me.pnlJobDetails.TabIndex = 4
        '
        'gbList
        '
        Me.gbList.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.gbList.Controls.Add(Me.pnlJobDetails)
        Me.gbList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbList.ForeColor = System.Drawing.SystemColors.Control
        Me.gbList.Location = New System.Drawing.Point(0, 165)
        Me.gbList.Name = "gbList"
        Me.gbList.Size = New System.Drawing.Size(471, 435)
        Me.gbList.TabIndex = 11
        Me.gbList.TabStop = False
        Me.gbList.Text = "List"
        '
        'gbDescription
        '
        Me.gbDescription.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.gbDescription.Controls.Add(Me.Label8)
        Me.gbDescription.Controls.Add(Me.txtDescription)
        Me.gbDescription.Controls.Add(Me.Label3)
        Me.gbDescription.Controls.Add(Me.txtProjectType)
        Me.gbDescription.Dock = System.Windows.Forms.DockStyle.Top
        Me.gbDescription.Location = New System.Drawing.Point(0, 27)
        Me.gbDescription.Name = "gbDescription"
        Me.gbDescription.Size = New System.Drawing.Size(471, 138)
        Me.gbDescription.TabIndex = 10
        Me.gbDescription.TabStop = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.ForeColor = System.Drawing.SystemColors.Control
        Me.Label8.Location = New System.Drawing.Point(19, 46)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(69, 13)
        Me.Label8.TabIndex = 31
        Me.Label8.Text = "Description : "
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(94, 43)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(343, 78)
        Me.txtDescription.TabIndex = 30
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.ForeColor = System.Drawing.SystemColors.Control
        Me.Label3.Location = New System.Drawing.Point(12, 20)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(76, 13)
        Me.Label3.TabIndex = 29
        Me.Label3.Text = "Project Type : "
        '
        'txtProjectType
        '
        Me.txtProjectType.Location = New System.Drawing.Point(94, 17)
        Me.txtProjectType.Name = "txtProjectType"
        Me.txtProjectType.Size = New System.Drawing.Size(343, 20)
        Me.txtProjectType.TabIndex = 28
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 27)
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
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
        Me.tsDescription.Size = New System.Drawing.Size(471, 27)
        Me.tsDescription.TabIndex = 9
        Me.tsDescription.Text = "ToolStrip2"
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.SystemColors.Control
        Me.btnAdd.Image = CType(resources.GetObject("btnAdd.Image"), System.Drawing.Image)
        Me.btnAdd.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(63, 24)
        Me.btnAdd.Text = "&ADD"
        '
        'btnEdit
        '
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.ForeColor = System.Drawing.SystemColors.Control
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(62, 24)
        Me.btnEdit.Text = "&EDIT"
        '
        'btnDelete
        '
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.SystemColors.Control
        Me.btnDelete.Image = CType(resources.GetObject("btnDelete.Image"), System.Drawing.Image)
        Me.btnDelete.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(79, 24)
        Me.btnDelete.Text = "&DELETE"
        '
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.ForeColor = System.Drawing.SystemColors.Control
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(66, 24)
        Me.btnSave.Text = "&SAVE"
        '
        'btnCancel
        '
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel.ForeColor = System.Drawing.SystemColors.Control
        Me.btnCancel.Image = CType(resources.GetObject("btnCancel.Image"), System.Drawing.Image)
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(86, 24)
        Me.btnCancel.Text = "&CANCEL"
        '
        'btnClose
        '
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.SystemColors.Control
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 24)
        Me.btnClose.Text = "CL&OSE"
        '
        'frmProjectType
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(471, 600)
        Me.Controls.Add(Me.gbList)
        Me.Controls.Add(Me.gbDescription)
        Me.Controls.Add(Me.tsDescription)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmProjectType"
        Me.Text = "Project Type"
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAdd.ResumeLayout(False)
        Me.pnlAdd.PerformLayout()
        Me.pnlJobDetails.ResumeLayout(False)
        Me.gbList.ResumeLayout(False)
        Me.gbDescription.ResumeLayout(False)
        Me.gbDescription.PerformLayout()
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnClose As ToolStripButton
    Friend WithEvents btnSave As ToolStripButton
    Friend WithEvents btnDelete As ToolStripButton
    Friend WithEvents btnEdit As ToolStripButton
    Friend WithEvents btnAdd As ToolStripButton
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents dgList As DataGridView
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents pnlJobDetails As Panel
    Friend WithEvents btnCancel As ToolStripButton
    Friend WithEvents gbList As GroupBox
    Friend WithEvents gbDescription As GroupBox
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents Label8 As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtProjectType As TextBox
End Class
