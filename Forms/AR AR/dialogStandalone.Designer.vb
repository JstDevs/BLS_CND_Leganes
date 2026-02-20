<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dialogStandalone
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(dialogStandalone))
        Me.contextMenuDGV = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.menuAdd = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuDelete = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.IconMenuItem1 = New FontAwesome.Sharp.IconMenuItem()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel15 = New System.Windows.Forms.Panel()
        Me.Panel16 = New System.Windows.Forms.Panel()
        Me.Panel30 = New System.Windows.Forms.Panel()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtChargeTotal = New System.Windows.Forms.TextBox()
        Me.lblChargeAccount = New System.Windows.Forms.Label()
        Me.txtChargeBalance = New System.Windows.Forms.TextBox()
        Me.txtEmployee = New System.Windows.Forms.TextBox()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.Panel14 = New System.Windows.Forms.Panel()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.dgvSearchFields = New System.Windows.Forms.DataGridView()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.Panel37 = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel38 = New System.Windows.Forms.Panel()
        Me.ComboBox3 = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cbxFunds = New System.Windows.Forms.ComboBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.btnRemoveSearchField = New System.Windows.Forms.Button()
        Me.btnAddSearchField = New System.Windows.Forms.Button()
        Me.Panel36 = New System.Windows.Forms.Panel()
        Me.cbxResponsibility = New System.Windows.Forms.ComboBox()
        Me.txtResponsibility = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.TxtAddress = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.txtVendor = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.contextMenuDGV.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel15.SuspendLayout()
        Me.Panel16.SuspendLayout()
        Me.Panel30.SuspendLayout()
        Me.Panel12.SuspendLayout()
        Me.Panel14.SuspendLayout()
        Me.Panel13.SuspendLayout()
        Me.Panel11.SuspendLayout()
        CType(Me.dgvSearchFields, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel10.SuspendLayout()
        Me.Panel37.SuspendLayout()
        Me.Panel38.SuspendLayout()
        Me.Panel36.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'contextMenuDGV
        '
        Me.contextMenuDGV.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.menuAdd, Me.menuDelete})
        Me.contextMenuDGV.Name = "contextMenuDGV"
        Me.contextMenuDGV.Size = New System.Drawing.Size(108, 48)
        '
        'menuAdd
        '
        Me.menuAdd.Name = "menuAdd"
        Me.menuAdd.Size = New System.Drawing.Size(107, 22)
        Me.menuAdd.Text = "Add"
        '
        'menuDelete
        '
        Me.menuDelete.Name = "menuDelete"
        Me.menuDelete.Size = New System.Drawing.Size(107, 22)
        Me.menuDelete.Text = "Delete"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'IconMenuItem1
        '
        Me.IconMenuItem1.IconChar = FontAwesome.Sharp.IconChar.None
        Me.IconMenuItem1.IconColor = System.Drawing.Color.Black
        Me.IconMenuItem1.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.IconMenuItem1.Name = "IconMenuItem1"
        Me.IconMenuItem1.Size = New System.Drawing.Size(32, 19)
        Me.IconMenuItem1.Text = "IconMenuItem1"
        '
        'Panel3
        '
        Me.Panel3.AutoScroll = True
        Me.Panel3.Controls.Add(Me.Panel15)
        Me.Panel3.Controls.Add(Me.Panel12)
        Me.Panel3.Controls.Add(Me.Panel11)
        Me.Panel3.Controls.Add(Me.Panel10)
        Me.Panel3.Controls.Add(Me.Panel9)
        Me.Panel3.Controls.Add(Me.Panel8)
        Me.Panel3.Controls.Add(Me.Panel5)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(574, 814)
        Me.Panel3.TabIndex = 1
        '
        'Panel15
        '
        Me.Panel15.Controls.Add(Me.Panel16)
        Me.Panel15.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel15.Location = New System.Drawing.Point(0, 540)
        Me.Panel15.Name = "Panel15"
        Me.Panel15.Size = New System.Drawing.Size(574, 274)
        Me.Panel15.TabIndex = 6
        '
        'Panel16
        '
        Me.Panel16.Controls.Add(Me.Panel30)
        Me.Panel16.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel16.Location = New System.Drawing.Point(0, 0)
        Me.Panel16.Name = "Panel16"
        Me.Panel16.Size = New System.Drawing.Size(574, 274)
        Me.Panel16.TabIndex = 0
        '
        'Panel30
        '
        Me.Panel30.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel30.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.Panel30.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel30.Controls.Add(Me.lblStatus)
        Me.Panel30.Controls.Add(Me.Label9)
        Me.Panel30.Controls.Add(Me.Label8)
        Me.Panel30.Controls.Add(Me.txtChargeTotal)
        Me.Panel30.Controls.Add(Me.lblChargeAccount)
        Me.Panel30.Controls.Add(Me.txtChargeBalance)
        Me.Panel30.Controls.Add(Me.txtEmployee)
        Me.Panel30.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel30.Location = New System.Drawing.Point(0, 0)
        Me.Panel30.Name = "Panel30"
        Me.Panel30.Size = New System.Drawing.Size(574, 274)
        Me.Panel30.TabIndex = 3
        '
        'lblStatus
        '
        Me.lblStatus.BackColor = System.Drawing.Color.Transparent
        Me.lblStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblStatus.Location = New System.Drawing.Point(329, 1)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(243, 25)
        Me.lblStatus.TabIndex = 16
        Me.lblStatus.Text = "Status"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label9.Location = New System.Drawing.Point(32, 121)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(289, 25)
        Me.Label9.TabIndex = 15
        Me.Label9.Text = "Charge Account Sub-Total"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.75!, System.Drawing.FontStyle.Bold)
        Me.Label8.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label8.Location = New System.Drawing.Point(27, 14)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(265, 25)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Charge Account Balance :"
        '
        'txtChargeTotal
        '
        Me.txtChargeTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChargeTotal.ForeColor = System.Drawing.Color.Lime
        Me.txtChargeTotal.Location = New System.Drawing.Point(32, 149)
        Me.txtChargeTotal.Multiline = True
        Me.txtChargeTotal.Name = "txtChargeTotal"
        Me.txtChargeTotal.ReadOnly = True
        Me.txtChargeTotal.Size = New System.Drawing.Size(152, 37)
        Me.txtChargeTotal.TabIndex = 12
        '
        'lblChargeAccount
        '
        Me.lblChargeAccount.AutoSize = True
        Me.lblChargeAccount.BackColor = System.Drawing.Color.Transparent
        Me.lblChargeAccount.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChargeAccount.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblChargeAccount.Location = New System.Drawing.Point(27, 39)
        Me.lblChargeAccount.Name = "lblChargeAccount"
        Me.lblChargeAccount.Size = New System.Drawing.Size(97, 25)
        Me.lblChargeAccount.TabIndex = 11
        Me.lblChargeAccount.Text = "Account"
        '
        'txtChargeBalance
        '
        Me.txtChargeBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChargeBalance.ForeColor = System.Drawing.Color.Lime
        Me.txtChargeBalance.Location = New System.Drawing.Point(32, 67)
        Me.txtChargeBalance.Multiline = True
        Me.txtChargeBalance.Name = "txtChargeBalance"
        Me.txtChargeBalance.ReadOnly = True
        Me.txtChargeBalance.Size = New System.Drawing.Size(152, 37)
        Me.txtChargeBalance.TabIndex = 10
        '
        'txtEmployee
        '
        Me.txtEmployee.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.txtEmployee.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmployee.Location = New System.Drawing.Point(0, 244)
        Me.txtEmployee.Name = "txtEmployee"
        Me.txtEmployee.Size = New System.Drawing.Size(570, 26)
        Me.txtEmployee.TabIndex = 9
        '
        'Panel12
        '
        Me.Panel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel12.Controls.Add(Me.Panel14)
        Me.Panel12.Controls.Add(Me.Panel13)
        Me.Panel12.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel12.Location = New System.Drawing.Point(0, 519)
        Me.Panel12.Name = "Panel12"
        Me.Panel12.Size = New System.Drawing.Size(574, 21)
        Me.Panel12.TabIndex = 5
        '
        'Panel14
        '
        Me.Panel14.Controls.Add(Me.txtTotal)
        Me.Panel14.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel14.Location = New System.Drawing.Point(431, 0)
        Me.Panel14.Name = "Panel14"
        Me.Panel14.Size = New System.Drawing.Size(138, 19)
        Me.Panel14.TabIndex = 1
        '
        'txtTotal
        '
        Me.txtTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.25!)
        Me.txtTotal.Location = New System.Drawing.Point(0, 2)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.ReadOnly = True
        Me.txtTotal.Size = New System.Drawing.Size(137, 21)
        Me.txtTotal.TabIndex = 5
        '
        'Panel13
        '
        Me.Panel13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel13.Controls.Add(Me.Label6)
        Me.Panel13.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel13.Location = New System.Drawing.Point(0, 0)
        Me.Panel13.Name = "Panel13"
        Me.Panel13.Size = New System.Drawing.Size(431, 19)
        Me.Panel13.TabIndex = 0
        '
        'Label6
        '
        Me.Label6.Dock = System.Windows.Forms.DockStyle.Right
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.Label6.Location = New System.Drawing.Point(380, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(49, 17)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Total :"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Panel11
        '
        Me.Panel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel11.Controls.Add(Me.dgvSearchFields)
        Me.Panel11.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel11.Location = New System.Drawing.Point(0, 203)
        Me.Panel11.Name = "Panel11"
        Me.Panel11.Size = New System.Drawing.Size(574, 316)
        Me.Panel11.TabIndex = 4
        '
        'dgvSearchFields
        '
        Me.dgvSearchFields.AllowUserToAddRows = False
        Me.dgvSearchFields.AllowUserToDeleteRows = False
        Me.dgvSearchFields.AllowUserToOrderColumns = True
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray
        Me.dgvSearchFields.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvSearchFields.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvSearchFields.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvSearchFields.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSearchFields.ContextMenuStrip = Me.contextMenuDGV
        Me.dgvSearchFields.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvSearchFields.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvSearchFields.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvSearchFields.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvSearchFields.Location = New System.Drawing.Point(0, 0)
        Me.dgvSearchFields.Name = "dgvSearchFields"
        Me.dgvSearchFields.RowHeadersVisible = False
        Me.dgvSearchFields.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSearchFields.Size = New System.Drawing.Size(572, 314)
        Me.dgvSearchFields.TabIndex = 20
        '
        'Panel10
        '
        Me.Panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel10.Controls.Add(Me.Panel37)
        Me.Panel10.Controls.Add(Me.Panel36)
        Me.Panel10.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel10.Location = New System.Drawing.Point(0, 97)
        Me.Panel10.Name = "Panel10"
        Me.Panel10.Size = New System.Drawing.Size(574, 106)
        Me.Panel10.TabIndex = 3
        '
        'Panel37
        '
        Me.Panel37.Controls.Add(Me.Button1)
        Me.Panel37.Controls.Add(Me.Panel38)
        Me.Panel37.Controls.Add(Me.btnRemoveSearchField)
        Me.Panel37.Controls.Add(Me.btnAddSearchField)
        Me.Panel37.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel37.Location = New System.Drawing.Point(0, 24)
        Me.Panel37.Name = "Panel37"
        Me.Panel37.Size = New System.Drawing.Size(572, 81)
        Me.Panel37.TabIndex = 1
        '
        'Button1
        '
        Me.Button1.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button1.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button1.Location = New System.Drawing.Point(458, 47)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(87, 25)
        Me.Button1.TabIndex = 18
        Me.Button1.Text = "Embed"
        Me.Button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Panel38
        '
        Me.Panel38.Controls.Add(Me.ComboBox3)
        Me.Panel38.Controls.Add(Me.Label10)
        Me.Panel38.Controls.Add(Me.ComboBox2)
        Me.Panel38.Controls.Add(Me.Label7)
        Me.Panel38.Controls.Add(Me.cbxFunds)
        Me.Panel38.Controls.Add(Me.Label21)
        Me.Panel38.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel38.Location = New System.Drawing.Point(0, 0)
        Me.Panel38.Name = "Panel38"
        Me.Panel38.Size = New System.Drawing.Size(206, 81)
        Me.Panel38.TabIndex = 17
        '
        'ComboBox3
        '
        Me.ComboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox3.FormattingEnabled = True
        Me.ComboBox3.Location = New System.Drawing.Point(56, 55)
        Me.ComboBox3.Name = "ComboBox3"
        Me.ComboBox3.Size = New System.Drawing.Size(145, 21)
        Me.ComboBox3.TabIndex = 12
        '
        'Label10
        '
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label10.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.Label10.Location = New System.Drawing.Point(-2, 57)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(58, 15)
        Me.Label10.TabIndex = 11
        Me.Label10.Text = "Project :"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ComboBox2
        '
        Me.ComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(56, 31)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(145, 21)
        Me.ComboBox2.TabIndex = 10
        '
        'Label7
        '
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label7.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.Label7.Location = New System.Drawing.Point(-2, 25)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(50, 30)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Fiscal " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Year:"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cbxFunds
        '
        Me.cbxFunds.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxFunds.FormattingEnabled = True
        Me.cbxFunds.Location = New System.Drawing.Point(56, 6)
        Me.cbxFunds.Name = "cbxFunds"
        Me.cbxFunds.Size = New System.Drawing.Size(145, 21)
        Me.cbxFunds.TabIndex = 8
        '
        'Label21
        '
        Me.Label21.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label21.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.Label21.Location = New System.Drawing.Point(0, 0)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(50, 30)
        Me.Label21.TabIndex = 7
        Me.Label21.Text = "Funds :"
        Me.Label21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnRemoveSearchField
        '
        Me.btnRemoveSearchField.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.btnRemoveSearchField.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRemoveSearchField.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnRemoveSearchField.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveSearchField.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemoveSearchField.Location = New System.Drawing.Point(344, 47)
        Me.btnRemoveSearchField.Name = "btnRemoveSearchField"
        Me.btnRemoveSearchField.Size = New System.Drawing.Size(108, 25)
        Me.btnRemoveSearchField.TabIndex = 16
        Me.btnRemoveSearchField.Text = "&Remove (&2)"
        Me.btnRemoveSearchField.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRemoveSearchField.UseVisualStyleBackColor = True
        '
        'btnAddSearchField
        '
        Me.btnAddSearchField.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.btnAddSearchField.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnAddSearchField.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnAddSearchField.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddSearchField.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAddSearchField.Location = New System.Drawing.Point(251, 48)
        Me.btnAddSearchField.Name = "btnAddSearchField"
        Me.btnAddSearchField.Size = New System.Drawing.Size(87, 25)
        Me.btnAddSearchField.TabIndex = 15
        Me.btnAddSearchField.Text = "&Add (&1)"
        Me.btnAddSearchField.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddSearchField.UseVisualStyleBackColor = True
        '
        'Panel36
        '
        Me.Panel36.Controls.Add(Me.cbxResponsibility)
        Me.Panel36.Controls.Add(Me.txtResponsibility)
        Me.Panel36.Controls.Add(Me.Label5)
        Me.Panel36.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel36.Location = New System.Drawing.Point(0, 0)
        Me.Panel36.Name = "Panel36"
        Me.Panel36.Size = New System.Drawing.Size(572, 24)
        Me.Panel36.TabIndex = 0
        '
        'cbxResponsibility
        '
        Me.cbxResponsibility.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxResponsibility.FormattingEnabled = True
        Me.cbxResponsibility.Location = New System.Drawing.Point(66, 2)
        Me.cbxResponsibility.Name = "cbxResponsibility"
        Me.cbxResponsibility.Size = New System.Drawing.Size(506, 21)
        Me.cbxResponsibility.TabIndex = 13
        '
        'txtResponsibility
        '
        Me.txtResponsibility.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.txtResponsibility.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.25!)
        Me.txtResponsibility.Location = New System.Drawing.Point(66, 3)
        Me.txtResponsibility.Name = "txtResponsibility"
        Me.txtResponsibility.ReadOnly = True
        Me.txtResponsibility.Size = New System.Drawing.Size(506, 21)
        Me.txtResponsibility.TabIndex = 7
        Me.txtResponsibility.Visible = False
        '
        'Label5
        '
        Me.Label5.Dock = System.Windows.Forms.DockStyle.Left
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.Label5.Location = New System.Drawing.Point(0, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(66, 24)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Office :"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel9
        '
        Me.Panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel9.Controls.Add(Me.TxtAddress)
        Me.Panel9.Controls.Add(Me.Label4)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel9.Location = New System.Drawing.Point(0, 71)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(574, 26)
        Me.Panel9.TabIndex = 2
        '
        'TxtAddress
        '
        Me.TxtAddress.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TxtAddress.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.25!)
        Me.TxtAddress.Location = New System.Drawing.Point(66, 3)
        Me.TxtAddress.Name = "TxtAddress"
        Me.TxtAddress.ReadOnly = True
        Me.TxtAddress.Size = New System.Drawing.Size(506, 21)
        Me.TxtAddress.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.Dock = System.Windows.Forms.DockStyle.Left
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.Label4.Location = New System.Drawing.Point(0, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(66, 24)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Address :"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel8
        '
        Me.Panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel8.Controls.Add(Me.txtVendor)
        Me.Panel8.Controls.Add(Me.Label3)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel8.Location = New System.Drawing.Point(0, 45)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(574, 26)
        Me.Panel8.TabIndex = 1
        '
        'txtVendor
        '
        Me.txtVendor.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.txtVendor.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.25!)
        Me.txtVendor.Location = New System.Drawing.Point(66, 3)
        Me.txtVendor.Name = "txtVendor"
        Me.txtVendor.ReadOnly = True
        Me.txtVendor.Size = New System.Drawing.Size(506, 21)
        Me.txtVendor.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.Dock = System.Windows.Forms.DockStyle.Left
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.Label3.Location = New System.Drawing.Point(0, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(66, 24)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Payee :"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.Panel6)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel5.Location = New System.Drawing.Point(0, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(574, 45)
        Me.Panel5.TabIndex = 0
        '
        'Panel6
        '
        Me.Panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel6.Controls.Add(Me.Label1)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(574, 45)
        Me.Panel6.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(572, 43)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "STANDALONE REQUEST"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(575, 814)
        Me.Panel1.TabIndex = 0
        '
        'dialogStandalone
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(575, 814)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "dialogStandalone"
        Me.Text = "Standalone Request"
        Me.contextMenuDGV.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel15.ResumeLayout(False)
        Me.Panel16.ResumeLayout(False)
        Me.Panel30.ResumeLayout(False)
        Me.Panel30.PerformLayout()
        Me.Panel12.ResumeLayout(False)
        Me.Panel14.ResumeLayout(False)
        Me.Panel14.PerformLayout()
        Me.Panel13.ResumeLayout(False)
        Me.Panel11.ResumeLayout(False)
        CType(Me.dgvSearchFields, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel10.ResumeLayout(False)
        Me.Panel37.ResumeLayout(False)
        Me.Panel38.ResumeLayout(False)
        Me.Panel36.ResumeLayout(False)
        Me.Panel36.PerformLayout()
        Me.Panel9.ResumeLayout(False)
        Me.Panel9.PerformLayout()
        Me.Panel8.ResumeLayout(False)
        Me.Panel8.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents contextMenuDGV As ContextMenuStrip
    Friend WithEvents menuAdd As ToolStripMenuItem
    Friend WithEvents menuDelete As ToolStripMenuItem
    Friend WithEvents IconMenuItem1 As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel15 As Panel
    Friend WithEvents Panel16 As Panel
    Friend WithEvents Panel30 As Panel
    Friend WithEvents lblStatus As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtChargeTotal As TextBox
    Friend WithEvents lblChargeAccount As Label
    Friend WithEvents txtChargeBalance As TextBox
    Friend WithEvents txtEmployee As TextBox
    Friend WithEvents Panel12 As Panel
    Friend WithEvents Panel14 As Panel
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents Panel13 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel11 As Panel
    Public WithEvents dgvSearchFields As DataGridView
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Panel37 As Panel
    Friend WithEvents Panel38 As Panel
    Friend WithEvents ComboBox3 As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents cbxFunds As ComboBox
    Friend WithEvents Label21 As Label
    Friend WithEvents btnRemoveSearchField As Button
    Friend WithEvents btnAddSearchField As Button
    Friend WithEvents Panel36 As Panel
    Friend WithEvents cbxResponsibility As ComboBox
    Friend WithEvents txtResponsibility As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Panel9 As Panel
    Friend WithEvents TxtAddress As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel8 As Panel
    Friend WithEvents txtVendor As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button1 As Button
End Class
