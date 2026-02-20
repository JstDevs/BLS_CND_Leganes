<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDepartment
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(frmDepartment))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        ToolStrip1 = New ToolStrip()
        btnAdd = New ToolStripButton()
        ToolStripSeparator1 = New ToolStripSeparator()
        btnEdit = New ToolStripButton()
        ToolStripSeparator2 = New ToolStripSeparator()
        btnDelete = New ToolStripButton()
        ToolStripSeparator3 = New ToolStripSeparator()
        btnSave = New ToolStripButton()
        ToolStripSeparator4 = New ToolStripSeparator()
        btnCancel = New ToolStripButton()
        ToolStripSeparator5 = New ToolStripSeparator()
        btnClose = New ToolStripButton()
        pnlDescription = New Panel()
        txtDescription = New TextBox()
        Label1 = New Label()
        Panel5 = New Panel()
        btnSearch = New Button()
        txtSearch = New TextBox()
        Label6 = New Label()
        dgvData = New DataGridView()
        pnlData = New Panel()
        ToolStrip1.SuspendLayout()
        pnlDescription.SuspendLayout()
        Panel5.SuspendLayout()
        CType(dgvData, ComponentModel.ISupportInitialize).BeginInit()
        pnlData.SuspendLayout()
        SuspendLayout()
        ' 
        ' ToolStrip1
        ' 
        ToolStrip1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        ToolStrip1.Items.AddRange(New ToolStripItem() {btnAdd, ToolStripSeparator1, btnEdit, ToolStripSeparator2, btnDelete, ToolStripSeparator3, btnSave, ToolStripSeparator4, btnCancel, ToolStripSeparator5, btnClose})
        ToolStrip1.Location = New Point(0, 0)
        ToolStrip1.Name = "ToolStrip1"
        ToolStrip1.Size = New Size(502, 25)
        ToolStrip1.TabIndex = 1
        ToolStrip1.Text = "ToolStrip1"
        ' 
        ' btnAdd
        ' 
        btnAdd.Image = CType(resources.GetObject("btnAdd.Image"), Image)
        btnAdd.ImageTransparentColor = Color.Magenta
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(49, 22)
        btnAdd.Text = "&Add"
        ' 
        ' ToolStripSeparator1
        ' 
        ToolStripSeparator1.Name = "ToolStripSeparator1"
        ToolStripSeparator1.Size = New Size(6, 25)
        ' 
        ' btnEdit
        ' 
        btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), Image)
        btnEdit.ImageTransparentColor = Color.Magenta
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(48, 22)
        btnEdit.Text = "&Edit"
        ' 
        ' ToolStripSeparator2
        ' 
        ToolStripSeparator2.Name = "ToolStripSeparator2"
        ToolStripSeparator2.Size = New Size(6, 25)
        ' 
        ' btnDelete
        ' 
        btnDelete.Image = CType(resources.GetObject("btnDelete.Image"), Image)
        btnDelete.ImageTransparentColor = Color.Magenta
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(65, 22)
        btnDelete.Text = "&Delete"
        ' 
        ' ToolStripSeparator3
        ' 
        ToolStripSeparator3.Name = "ToolStripSeparator3"
        ToolStripSeparator3.Size = New Size(6, 25)
        ' 
        ' btnSave
        ' 
        btnSave.Image = CType(resources.GetObject("btnSave.Image"), Image)
        btnSave.ImageTransparentColor = Color.Magenta
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(54, 22)
        btnSave.Text = "&Save"
        ' 
        ' ToolStripSeparator4
        ' 
        ToolStripSeparator4.Name = "ToolStripSeparator4"
        ToolStripSeparator4.Size = New Size(6, 25)
        ' 
        ' btnCancel
        ' 
        btnCancel.Image = CType(resources.GetObject("btnCancel.Image"), Image)
        btnCancel.ImageTransparentColor = Color.Magenta
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(63, 22)
        btnCancel.Text = "&Cancel"
        ' 
        ' ToolStripSeparator5
        ' 
        ToolStripSeparator5.Name = "ToolStripSeparator5"
        ToolStripSeparator5.Size = New Size(6, 25)
        ' 
        ' btnClose
        ' 
        btnClose.Image = CType(resources.GetObject("btnClose.Image"), Image)
        btnClose.ImageTransparentColor = Color.Magenta
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(56, 22)
        btnClose.Text = "Cl&ose"
        ' 
        ' pnlDescription
        ' 
        pnlDescription.Controls.Add(txtDescription)
        pnlDescription.Controls.Add(Label1)
        pnlDescription.Dock = DockStyle.Top
        pnlDescription.Location = New Point(0, 25)
        pnlDescription.Name = "pnlDescription"
        pnlDescription.Size = New Size(502, 43)
        pnlDescription.TabIndex = 2
        ' 
        ' txtDescription
        ' 
        txtDescription.Location = New Point(94, 9)
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(396, 23)
        txtDescription.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(76, 15)
        Label1.TabIndex = 0
        Label1.Text = "Description : "
        ' 
        ' Panel5
        ' 
        Panel5.Controls.Add(btnSearch)
        Panel5.Controls.Add(txtSearch)
        Panel5.Controls.Add(Label6)
        Panel5.Dock = DockStyle.Top
        Panel5.Location = New Point(0, 0)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(502, 46)
        Panel5.TabIndex = 3
        ' 
        ' btnSearch
        ' 
        btnSearch.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        btnSearch.Location = New Point(415, 10)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(75, 23)
        btnSearch.TabIndex = 2
        btnSearch.Text = ". . ."
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(94, 10)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(320, 23)
        txtSearch.TabIndex = 1
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(12, 13)
        Label6.Name = "Label6"
        Label6.Size = New Size(51, 15)
        Label6.TabIndex = 0
        Label6.Text = "Search : "
        ' 
        ' dgvData
        ' 
        dgvData.AllowUserToAddRows = False
        dgvData.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = Color.WhiteSmoke
        dgvData.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvData.GridColor = Color.Gainsboro
        dgvData.Location = New Point(0, 46)
        dgvData.Name = "dgvData"
        dgvData.ReadOnly = True
        dgvData.RowHeadersVisible = False
        dgvData.RowTemplate.Height = 25
        dgvData.Size = New Size(502, 312)
        dgvData.TabIndex = 4
        ' 
        ' pnlData
        ' 
        pnlData.Controls.Add(dgvData)
        pnlData.Controls.Add(Panel5)
        pnlData.Dock = DockStyle.Fill
        pnlData.Location = New Point(0, 68)
        pnlData.Name = "pnlData"
        pnlData.Size = New Size(502, 532)
        pnlData.TabIndex = 5
        ' 
        ' frmDepartment
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(502, 600)
        Controls.Add(pnlData)
        Controls.Add(pnlDescription)
        Controls.Add(ToolStrip1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmDepartment"
        Text = "Department"
        ToolStrip1.ResumeLayout(False)
        ToolStrip1.PerformLayout()
        pnlDescription.ResumeLayout(False)
        pnlDescription.PerformLayout()
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        CType(dgvData, ComponentModel.ISupportInitialize).EndInit()
        pnlData.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents btnAdd As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnEdit As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents btnDelete As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents btnSave As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents btnCancel As ToolStripButton
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents btnClose As ToolStripButton
    Friend WithEvents pnlDescription As Panel
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents dgvData As DataGridView
    Friend WithEvents pnlData As Panel
End Class
