<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDigitization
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(frmDigitization))
        Panel1 = New Panel()
        Label1 = New Label()
        Panel2 = New Panel()
        MenuStrip1 = New MenuStrip()
        FileToolStripMenuItem = New ToolStripMenuItem()
        DocumentsToolStripMenuItem = New ToolStripMenuItem()
        ChangePasswordToolStripMenuItem = New ToolStripMenuItem()
        LogOutToolStripMenuItem = New ToolStripMenuItem()
        ExitApplicationToolStripMenuItem = New ToolStripMenuItem()
        SettingsToolStripMenuItem = New ToolStripMenuItem()
        DepartmentManagementToolStripMenuItem = New ToolStripMenuItem()
        UserAccessManagementToolStripMenuItem = New ToolStripMenuItem()
        UserManagementToolStripMenuItem = New ToolStripMenuItem()
        Label2 = New Label()
        Panel1.SuspendLayout()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), Image)
        Panel1.BackgroundImageLayout = ImageLayout.Stretch
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(Panel2)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1595, 54)
        Panel1.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Calibri", 26.25F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.Location = New Point(89, 5)
        Label1.Name = "Label1"
        Label1.Size = New Size(487, 43)
        Label1.TabIndex = 1
        Label1.Text = "Digitization System"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Transparent
        Panel2.BackgroundImage = CType(resources.GetObject("Panel2.BackgroundImage"), Image)
        Panel2.BackgroundImageLayout = ImageLayout.Stretch
        Panel2.Location = New Point(13, 5)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(61, 43)
        Panel2.TabIndex = 0
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem, SettingsToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 54)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1595, 24)
        MenuStrip1.TabIndex = 2
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FileToolStripMenuItem
        ' 
        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DocumentsToolStripMenuItem, ChangePasswordToolStripMenuItem, LogOutToolStripMenuItem, ExitApplicationToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(38, 20)
        FileToolStripMenuItem.Text = "&File"
        ' 
        ' DocumentsToolStripMenuItem
        ' 
        DocumentsToolStripMenuItem.Name = "DocumentsToolStripMenuItem"
        DocumentsToolStripMenuItem.Size = New Size(180, 22)
        DocumentsToolStripMenuItem.Text = "&Documents"
        ' 
        ' ChangePasswordToolStripMenuItem
        ' 
        ChangePasswordToolStripMenuItem.Name = "ChangePasswordToolStripMenuItem"
        ChangePasswordToolStripMenuItem.Size = New Size(180, 22)
        ChangePasswordToolStripMenuItem.Text = "&Change Password"
        ' 
        ' LogOutToolStripMenuItem
        ' 
        LogOutToolStripMenuItem.Name = "LogOutToolStripMenuItem"
        LogOutToolStripMenuItem.Size = New Size(180, 22)
        LogOutToolStripMenuItem.Text = "Log &Out"
        ' 
        ' ExitApplicationToolStripMenuItem
        ' 
        ExitApplicationToolStripMenuItem.Name = "ExitApplicationToolStripMenuItem"
        ExitApplicationToolStripMenuItem.Size = New Size(180, 22)
        ExitApplicationToolStripMenuItem.Text = "E&xit Application"
        ' 
        ' SettingsToolStripMenuItem
        ' 
        SettingsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DepartmentManagementToolStripMenuItem, UserAccessManagementToolStripMenuItem, UserManagementToolStripMenuItem})
        SettingsToolStripMenuItem.Name = "SettingsToolStripMenuItem"
        SettingsToolStripMenuItem.Size = New Size(65, 20)
        SettingsToolStripMenuItem.Text = "&Settings"
        ' 
        ' DepartmentManagementToolStripMenuItem
        ' 
        DepartmentManagementToolStripMenuItem.Name = "DepartmentManagementToolStripMenuItem"
        DepartmentManagementToolStripMenuItem.Size = New Size(220, 22)
        DepartmentManagementToolStripMenuItem.Text = "&Department Management"
        ' 
        ' UserAccessManagementToolStripMenuItem
        ' 
        UserAccessManagementToolStripMenuItem.Name = "UserAccessManagementToolStripMenuItem"
        UserAccessManagementToolStripMenuItem.Size = New Size(220, 22)
        UserAccessManagementToolStripMenuItem.Text = "User &Access Management"
        ' 
        ' UserManagementToolStripMenuItem
        ' 
        UserManagementToolStripMenuItem.Name = "UserManagementToolStripMenuItem"
        UserManagementToolStripMenuItem.Size = New Size(220, 22)
        UserManagementToolStripMenuItem.Text = "&User Management"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(392, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(41, 15)
        Label2.TabIndex = 4
        Label2.Text = "Label2"
        ' 
        ' frmDigitization
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1595, 796)
        Controls.Add(Label2)
        Controls.Add(MenuStrip1)
        Controls.Add(Panel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        IsMdiContainer = True
        Name = "frmDigitization"
        Text = "Digitization System"
        WindowState = FormWindowState.Maximized
        Panel1.ResumeLayout(False)
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SettingsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChangePasswordToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogOutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitApplicationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UserAccessManagementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UserManagementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DocumentsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DepartmentManagementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label2 As Label
End Class
