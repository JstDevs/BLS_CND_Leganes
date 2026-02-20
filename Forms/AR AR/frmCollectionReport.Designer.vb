<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCollectionReport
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCollectionReport))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.dgList = New System.Windows.Forms.DataGridView()
        Me.tcInfo = New System.Windows.Forms.TabControl()
        Me.tpDaily = New System.Windows.Forms.TabPage()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpDaily = New System.Windows.Forms.DateTimePicker()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.tpMonthly = New System.Windows.Forms.TabPage()
        Me.cbxMYear = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cbxMonth = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.tpQuarterly = New System.Windows.Forms.TabPage()
        Me.cbxQYear = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cbxQuarter = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Button8 = New System.Windows.Forms.Button()
        Me.Button9 = New System.Windows.Forms.Button()
        Me.tpFlexible = New System.Windows.Forms.TabPage()
        Me.cbxNote = New System.Windows.Forms.ComboBox()
        Me.Button10 = New System.Windows.Forms.Button()
        Me.Button11 = New System.Windows.Forms.Button()
        Me.Button12 = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.dtpEnd = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dtpStart = New System.Windows.Forms.DateTimePicker()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.cbxTicket = New System.Windows.Forms.CheckBox()
        Me.cbxRPT = New System.Windows.Forms.CheckBox()
        Me.cbxGeneral = New System.Windows.Forms.CheckBox()
        Me.cbxBurial = New System.Windows.Forms.CheckBox()
        Me.cbxMarriage = New System.Windows.Forms.CheckBox()
        Me.cbxCTC = New System.Windows.Forms.CheckBox()
        Me.Panel1.SuspendLayout()
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tcInfo.SuspendLayout()
        Me.tpDaily.SuspendLayout()
        Me.tpMonthly.SuspendLayout()
        Me.tpQuarterly.SuspendLayout()
        Me.tpFlexible.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.dgList)
        Me.Panel1.Location = New System.Drawing.Point(12, 185)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(772, 458)
        Me.Panel1.TabIndex = 2
        '
        'dgList
        '
        Me.dgList.AllowUserToAddRows = False
        Me.dgList.AllowUserToDeleteRows = False
        Me.dgList.AllowUserToOrderColumns = True
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray
        Me.dgList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgList.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgList.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgList.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgList.GridColor = System.Drawing.Color.Gainsboro
        Me.dgList.Location = New System.Drawing.Point(0, 0)
        Me.dgList.Name = "dgList"
        Me.dgList.ReadOnly = True
        Me.dgList.RowHeadersVisible = False
        Me.dgList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgList.Size = New System.Drawing.Size(768, 454)
        Me.dgList.TabIndex = 17
        '
        'tcInfo
        '
        Me.tcInfo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tcInfo.Controls.Add(Me.tpDaily)
        Me.tcInfo.Controls.Add(Me.tpMonthly)
        Me.tcInfo.Controls.Add(Me.tpQuarterly)
        Me.tcInfo.Controls.Add(Me.tpFlexible)
        Me.tcInfo.Location = New System.Drawing.Point(12, 25)
        Me.tcInfo.Name = "tcInfo"
        Me.tcInfo.SelectedIndex = 0
        Me.tcInfo.Size = New System.Drawing.Size(573, 154)
        Me.tcInfo.TabIndex = 5
        '
        'tpDaily
        '
        Me.tpDaily.Controls.Add(Me.Label4)
        Me.tpDaily.Controls.Add(Me.dtpDaily)
        Me.tpDaily.Controls.Add(Me.Button2)
        Me.tpDaily.Controls.Add(Me.Button1)
        Me.tpDaily.Controls.Add(Me.Button3)
        Me.tpDaily.Location = New System.Drawing.Point(4, 22)
        Me.tpDaily.Name = "tpDaily"
        Me.tpDaily.Padding = New System.Windows.Forms.Padding(3)
        Me.tpDaily.Size = New System.Drawing.Size(565, 128)
        Me.tpDaily.TabIndex = 0
        Me.tpDaily.Text = "Daily Report"
        Me.tpDaily.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(6, 3)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(34, 13)
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "Date"
        '
        'dtpDaily
        '
        Me.dtpDaily.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDaily.Location = New System.Drawing.Point(9, 19)
        Me.dtpDaily.Name = "dtpDaily"
        Me.dtpDaily.Size = New System.Drawing.Size(162, 20)
        Me.dtpDaily.TabIndex = 19
        '
        'Button2
        '
        Me.Button2.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button2.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button2.Location = New System.Drawing.Point(455, 72)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(107, 36)
        Me.Button2.TabIndex = 18
        Me.Button2.Text = "Export to Excel"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button1.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button1.Location = New System.Drawing.Point(229, 72)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(107, 36)
        Me.Button1.TabIndex = 17
        Me.Button1.Text = "View"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button3.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button3.Location = New System.Drawing.Point(342, 72)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(107, 36)
        Me.Button3.TabIndex = 16
        Me.Button3.Text = "Generate Journal"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'tpMonthly
        '
        Me.tpMonthly.Controls.Add(Me.cbxMYear)
        Me.tpMonthly.Controls.Add(Me.Label2)
        Me.tpMonthly.Controls.Add(Me.cbxMonth)
        Me.tpMonthly.Controls.Add(Me.Label1)
        Me.tpMonthly.Controls.Add(Me.Button4)
        Me.tpMonthly.Controls.Add(Me.Button5)
        Me.tpMonthly.Controls.Add(Me.Button6)
        Me.tpMonthly.Location = New System.Drawing.Point(4, 22)
        Me.tpMonthly.Name = "tpMonthly"
        Me.tpMonthly.Padding = New System.Windows.Forms.Padding(3)
        Me.tpMonthly.Size = New System.Drawing.Size(565, 128)
        Me.tpMonthly.TabIndex = 1
        Me.tpMonthly.Text = "Monthly Report"
        Me.tpMonthly.UseVisualStyleBackColor = True
        '
        'cbxMYear
        '
        Me.cbxMYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxMYear.FormattingEnabled = True
        Me.cbxMYear.Items.AddRange(New Object() {"2015", "2016", "2017", "2018", "2019", "2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030"})
        Me.cbxMYear.Location = New System.Drawing.Point(9, 59)
        Me.cbxMYear.Name = "cbxMYear"
        Me.cbxMYear.Size = New System.Drawing.Size(121, 21)
        Me.cbxMYear.TabIndex = 25
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 43)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(33, 13)
        Me.Label2.TabIndex = 24
        Me.Label2.Text = "Year"
        '
        'cbxMonth
        '
        Me.cbxMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxMonth.FormattingEnabled = True
        Me.cbxMonth.Items.AddRange(New Object() {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"})
        Me.cbxMonth.Location = New System.Drawing.Point(9, 19)
        Me.cbxMonth.Name = "cbxMonth"
        Me.cbxMonth.Size = New System.Drawing.Size(121, 21)
        Me.cbxMonth.TabIndex = 23
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 3)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 13)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "Month"
        '
        'Button4
        '
        Me.Button4.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button4.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button4.Location = New System.Drawing.Point(455, 72)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(107, 36)
        Me.Button4.TabIndex = 21
        Me.Button4.Text = "Export to Excel"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button5.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button5.Location = New System.Drawing.Point(229, 72)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(107, 36)
        Me.Button5.TabIndex = 20
        Me.Button5.Text = "View"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Button6
        '
        Me.Button6.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button6.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button6.Location = New System.Drawing.Point(342, 72)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(107, 36)
        Me.Button6.TabIndex = 19
        Me.Button6.Text = "Generate Journal"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'tpQuarterly
        '
        Me.tpQuarterly.Controls.Add(Me.cbxQYear)
        Me.tpQuarterly.Controls.Add(Me.Label3)
        Me.tpQuarterly.Controls.Add(Me.cbxQuarter)
        Me.tpQuarterly.Controls.Add(Me.Label5)
        Me.tpQuarterly.Controls.Add(Me.Button7)
        Me.tpQuarterly.Controls.Add(Me.Button8)
        Me.tpQuarterly.Controls.Add(Me.Button9)
        Me.tpQuarterly.Location = New System.Drawing.Point(4, 22)
        Me.tpQuarterly.Name = "tpQuarterly"
        Me.tpQuarterly.Size = New System.Drawing.Size(565, 128)
        Me.tpQuarterly.TabIndex = 2
        Me.tpQuarterly.Text = "Quarterly Report"
        Me.tpQuarterly.UseVisualStyleBackColor = True
        '
        'cbxQYear
        '
        Me.cbxQYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxQYear.FormattingEnabled = True
        Me.cbxQYear.Items.AddRange(New Object() {"2015", "2016", "2017", "2018", "2019", "2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030"})
        Me.cbxQYear.Location = New System.Drawing.Point(9, 59)
        Me.cbxQYear.Name = "cbxQYear"
        Me.cbxQYear.Size = New System.Drawing.Size(121, 21)
        Me.cbxQYear.TabIndex = 28
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(6, 43)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(33, 13)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = "Year"
        '
        'cbxQuarter
        '
        Me.cbxQuarter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxQuarter.FormattingEnabled = True
        Me.cbxQuarter.Items.AddRange(New Object() {"1st Quarter", "2nd Quarter", "3rd Quarter", "4th Quarter"})
        Me.cbxQuarter.Location = New System.Drawing.Point(9, 19)
        Me.cbxQuarter.Name = "cbxQuarter"
        Me.cbxQuarter.Size = New System.Drawing.Size(121, 21)
        Me.cbxQuarter.TabIndex = 26
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(6, 3)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(49, 13)
        Me.Label5.TabIndex = 25
        Me.Label5.Text = "Quarter"
        '
        'Button7
        '
        Me.Button7.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button7.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button7.Location = New System.Drawing.Point(455, 72)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(107, 36)
        Me.Button7.TabIndex = 21
        Me.Button7.Text = "Export to Excel"
        Me.Button7.UseVisualStyleBackColor = True
        '
        'Button8
        '
        Me.Button8.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button8.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button8.Location = New System.Drawing.Point(229, 72)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(107, 36)
        Me.Button8.TabIndex = 20
        Me.Button8.Text = "View"
        Me.Button8.UseVisualStyleBackColor = True
        '
        'Button9
        '
        Me.Button9.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button9.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button9.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button9.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button9.Location = New System.Drawing.Point(342, 72)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(107, 36)
        Me.Button9.TabIndex = 19
        Me.Button9.Text = "Generate Journal"
        Me.Button9.UseVisualStyleBackColor = True
        '
        'tpFlexible
        '
        Me.tpFlexible.Controls.Add(Me.cbxNote)
        Me.tpFlexible.Controls.Add(Me.Button10)
        Me.tpFlexible.Controls.Add(Me.Button11)
        Me.tpFlexible.Controls.Add(Me.Button12)
        Me.tpFlexible.Controls.Add(Me.Label7)
        Me.tpFlexible.Controls.Add(Me.dtpEnd)
        Me.tpFlexible.Controls.Add(Me.Label6)
        Me.tpFlexible.Controls.Add(Me.dtpStart)
        Me.tpFlexible.Location = New System.Drawing.Point(4, 22)
        Me.tpFlexible.Name = "tpFlexible"
        Me.tpFlexible.Size = New System.Drawing.Size(565, 128)
        Me.tpFlexible.TabIndex = 3
        Me.tpFlexible.Text = "Flexible Report"
        Me.tpFlexible.UseVisualStyleBackColor = True
        '
        'cbxNote
        '
        Me.cbxNote.FormattingEnabled = True
        Me.cbxNote.Location = New System.Drawing.Point(9, 88)
        Me.cbxNote.Name = "cbxNote"
        Me.cbxNote.Size = New System.Drawing.Size(162, 21)
        Me.cbxNote.TabIndex = 29
        '
        'Button10
        '
        Me.Button10.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button10.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button10.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button10.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button10.Location = New System.Drawing.Point(455, 72)
        Me.Button10.Name = "Button10"
        Me.Button10.Size = New System.Drawing.Size(107, 36)
        Me.Button10.TabIndex = 28
        Me.Button10.Text = "Export to Excel"
        Me.Button10.UseVisualStyleBackColor = True
        '
        'Button11
        '
        Me.Button11.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button11.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button11.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button11.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button11.Location = New System.Drawing.Point(229, 72)
        Me.Button11.Name = "Button11"
        Me.Button11.Size = New System.Drawing.Size(107, 36)
        Me.Button11.TabIndex = 27
        Me.Button11.Text = "View"
        Me.Button11.UseVisualStyleBackColor = True
        '
        'Button12
        '
        Me.Button12.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Button12.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.Scandi_Desk_Name_Strip
        Me.Button12.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button12.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button12.Location = New System.Drawing.Point(342, 72)
        Me.Button12.Name = "Button12"
        Me.Button12.Size = New System.Drawing.Size(107, 36)
        Me.Button12.TabIndex = 26
        Me.Button12.Text = "Generate Journal"
        Me.Button12.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(6, 72)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(58, 13)
        Me.Label7.TabIndex = 25
        Me.Label7.Text = "Noted by"
        '
        'dtpEnd
        '
        Me.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEnd.Location = New System.Drawing.Point(9, 45)
        Me.dtpEnd.Name = "dtpEnd"
        Me.dtpEnd.Size = New System.Drawing.Size(162, 20)
        Me.dtpEnd.TabIndex = 24
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(6, 3)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(34, 13)
        Me.Label6.TabIndex = 23
        Me.Label6.Text = "Date"
        '
        'dtpStart
        '
        Me.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpStart.Location = New System.Drawing.Point(9, 19)
        Me.dtpStart.Name = "dtpStart"
        Me.dtpStart.Size = New System.Drawing.Size(162, 20)
        Me.dtpStart.TabIndex = 22
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.Controls.Add(Me.cbxTicket)
        Me.Panel2.Controls.Add(Me.cbxRPT)
        Me.Panel2.Controls.Add(Me.cbxGeneral)
        Me.Panel2.Controls.Add(Me.cbxBurial)
        Me.Panel2.Controls.Add(Me.cbxMarriage)
        Me.Panel2.Controls.Add(Me.cbxCTC)
        Me.Panel2.Location = New System.Drawing.Point(591, 47)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(193, 132)
        Me.Panel2.TabIndex = 6
        '
        'cbxTicket
        '
        Me.cbxTicket.AutoSize = True
        Me.cbxTicket.Checked = True
        Me.cbxTicket.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cbxTicket.Location = New System.Drawing.Point(15, 108)
        Me.cbxTicket.Name = "cbxTicket"
        Me.cbxTicket.Size = New System.Drawing.Size(138, 17)
        Me.cbxTicket.TabIndex = 5
        Me.cbxTicket.Text = "Public Market Ticketing"
        Me.cbxTicket.UseVisualStyleBackColor = True
        '
        'cbxRPT
        '
        Me.cbxRPT.AutoSize = True
        Me.cbxRPT.Checked = True
        Me.cbxRPT.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cbxRPT.Location = New System.Drawing.Point(15, 88)
        Me.cbxRPT.Name = "cbxRPT"
        Me.cbxRPT.Size = New System.Drawing.Size(149, 17)
        Me.cbxRPT.TabIndex = 4
        Me.cbxRPT.Text = "Real Property Tax Invoice"
        Me.cbxRPT.UseVisualStyleBackColor = True
        '
        'cbxGeneral
        '
        Me.cbxGeneral.AutoSize = True
        Me.cbxGeneral.Checked = True
        Me.cbxGeneral.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cbxGeneral.Location = New System.Drawing.Point(15, 68)
        Me.cbxGeneral.Name = "cbxGeneral"
        Me.cbxGeneral.Size = New System.Drawing.Size(140, 17)
        Me.cbxGeneral.TabIndex = 3
        Me.cbxGeneral.Text = "General Service Invoice"
        Me.cbxGeneral.UseVisualStyleBackColor = True
        '
        'cbxBurial
        '
        Me.cbxBurial.AutoSize = True
        Me.cbxBurial.Checked = True
        Me.cbxBurial.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cbxBurial.Location = New System.Drawing.Point(15, 48)
        Me.cbxBurial.Name = "cbxBurial"
        Me.cbxBurial.Size = New System.Drawing.Size(102, 17)
        Me.cbxBurial.TabIndex = 2
        Me.cbxBurial.Text = "Burial Certificate"
        Me.cbxBurial.UseVisualStyleBackColor = True
        '
        'cbxMarriage
        '
        Me.cbxMarriage.AutoSize = True
        Me.cbxMarriage.Checked = True
        Me.cbxMarriage.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cbxMarriage.Location = New System.Drawing.Point(15, 28)
        Me.cbxMarriage.Name = "cbxMarriage"
        Me.cbxMarriage.Size = New System.Drawing.Size(117, 17)
        Me.cbxMarriage.TabIndex = 1
        Me.cbxMarriage.Text = "Marriage Certificate"
        Me.cbxMarriage.UseVisualStyleBackColor = True
        '
        'cbxCTC
        '
        Me.cbxCTC.AutoSize = True
        Me.cbxCTC.Checked = True
        Me.cbxCTC.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cbxCTC.Location = New System.Drawing.Point(15, 8)
        Me.cbxCTC.Name = "cbxCTC"
        Me.cbxCTC.Size = New System.Drawing.Size(148, 17)
        Me.cbxCTC.TabIndex = 0
        Me.cbxCTC.Text = "Community Tax Certificate"
        Me.cbxCTC.UseVisualStyleBackColor = True
        '
        'frmCollectionReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.ClientSize = New System.Drawing.Size(796, 669)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.tcInfo)
        Me.Controls.Add(Me.Panel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCollectionReport"
        Me.Text = "Collection Report"
        Me.Panel1.ResumeLayout(False)
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tcInfo.ResumeLayout(False)
        Me.tpDaily.ResumeLayout(False)
        Me.tpDaily.PerformLayout()
        Me.tpMonthly.ResumeLayout(False)
        Me.tpMonthly.PerformLayout()
        Me.tpQuarterly.ResumeLayout(False)
        Me.tpQuarterly.PerformLayout()
        Me.tpFlexible.ResumeLayout(False)
        Me.tpFlexible.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents dgList As DataGridView
    Friend WithEvents tcInfo As TabControl
    Friend WithEvents tpDaily As TabPage
    Friend WithEvents tpMonthly As TabPage
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents tpQuarterly As TabPage
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents dtpDaily As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents cbxMonth As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents cbxQuarter As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cbxMYear As ComboBox
    Friend WithEvents cbxQYear As ComboBox
    Friend WithEvents tpFlexible As TabPage
    Friend WithEvents Label6 As Label
    Friend WithEvents dtpStart As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents dtpEnd As DateTimePicker
    Friend WithEvents cbxNote As ComboBox
    Friend WithEvents Button10 As Button
    Friend WithEvents Button11 As Button
    Friend WithEvents Button12 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents cbxCTC As CheckBox
    Friend WithEvents cbxTicket As CheckBox
    Friend WithEvents cbxRPT As CheckBox
    Friend WithEvents cbxGeneral As CheckBox
    Friend WithEvents cbxBurial As CheckBox
    Friend WithEvents cbxMarriage As CheckBox
End Class
