<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVendor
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmVendor))
        Me.gbList = New System.Windows.Forms.GroupBox()
        Me.pnlJobDetails = New System.Windows.Forms.Panel()
        Me.dgList = New System.Windows.Forms.DataGridView()
        Me.pnlAdd = New System.Windows.Forms.Panel()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.gbDescription = New System.Windows.Forms.GroupBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.checkboxVatable = New System.Windows.Forms.CheckBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.txtContactPerson = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.cbxVendorType = New System.Windows.Forms.ComboBox()
        Me.cbxIndustryType = New System.Windows.Forms.ComboBox()
        Me.cbxTaxCode = New System.Windows.Forms.ComboBox()
        Me.txtDeliveryLeadTime = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtRevenueDistrictOffice = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cbxPaymentMethod = New System.Windows.Forms.ComboBox()
        Me.cbxPaymentTerms = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.cbxProvince = New System.Windows.Forms.ComboBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.txtZip = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.cbxRegion = New System.Windows.Forms.ComboBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.cbxMunicipality = New System.Windows.Forms.ComboBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.cbxBarangay = New System.Windows.Forms.ComboBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtWebsite = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtMobileNumber = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtPhoneNumber = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtTIN = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsDescription = New System.Windows.Forms.ToolStrip()
        Me.btnAdd = New System.Windows.Forms.ToolStripButton()
        Me.btnEdit = New System.Windows.Forms.ToolStripButton()
        Me.btnDelete = New System.Windows.Forms.ToolStripButton()
        Me.btnSave = New System.Windows.Forms.ToolStripButton()
        Me.btnCancel = New System.Windows.Forms.ToolStripButton()
        Me.btnClose = New System.Windows.Forms.ToolStripButton()
        Me.searchPanel = New System.Windows.Forms.Panel()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.gbList.SuspendLayout()
        Me.pnlJobDetails.SuspendLayout()
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbDescription.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.searchPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'gbList
        '
        Me.gbList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbList.Controls.Add(Me.pnlJobDetails)
        Me.gbList.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.gbList.Location = New System.Drawing.Point(5, 312)
        Me.gbList.Name = "gbList"
        Me.gbList.Size = New System.Drawing.Size(1031, 207)
        Me.gbList.TabIndex = 14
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
        Me.pnlJobDetails.Size = New System.Drawing.Size(1025, 188)
        Me.pnlJobDetails.TabIndex = 4
        '
        'dgList
        '
        Me.dgList.AllowUserToAddRows = False
        Me.dgList.AllowUserToDeleteRows = False
        Me.dgList.AllowUserToOrderColumns = True
        Me.dgList.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray
        Me.dgList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgList.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgList.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgList.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgList.GridColor = System.Drawing.Color.Gainsboro
        Me.dgList.Location = New System.Drawing.Point(0, 0)
        Me.dgList.Name = "dgList"
        Me.dgList.ReadOnly = True
        Me.dgList.RowHeadersVisible = False
        Me.dgList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgList.Size = New System.Drawing.Size(1023, 186)
        Me.dgList.TabIndex = 3
        '
        'pnlAdd
        '
        Me.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAdd.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlAdd.Location = New System.Drawing.Point(0, 0)
        Me.pnlAdd.Name = "pnlAdd"
        Me.pnlAdd.Size = New System.Drawing.Size(1023, 40)
        Me.pnlAdd.TabIndex = 14
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 27)
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
        '
        'gbDescription
        '
        Me.gbDescription.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbDescription.Controls.Add(Me.Panel2)
        Me.gbDescription.Controls.Add(Me.Panel3)
        Me.gbDescription.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.gbDescription.Location = New System.Drawing.Point(4, 65)
        Me.gbDescription.Name = "gbDescription"
        Me.gbDescription.Size = New System.Drawing.Size(1031, 241)
        Me.gbDescription.TabIndex = 13
        Me.gbDescription.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.checkboxVatable)
        Me.Panel2.Controls.Add(Me.Label24)
        Me.Panel2.Controls.Add(Me.txtContactPerson)
        Me.Panel2.Controls.Add(Me.Label11)
        Me.Panel2.Controls.Add(Me.cbxVendorType)
        Me.Panel2.Controls.Add(Me.cbxIndustryType)
        Me.Panel2.Controls.Add(Me.cbxTaxCode)
        Me.Panel2.Controls.Add(Me.txtDeliveryLeadTime)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.txtRevenueDistrictOffice)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.cbxPaymentMethod)
        Me.Panel2.Controls.Add(Me.cbxPaymentTerms)
        Me.Panel2.Controls.Add(Me.Label10)
        Me.Panel2.Controls.Add(Me.Label12)
        Me.Panel2.Controls.Add(Me.Label8)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.Label13)
        Me.Panel2.Controls.Add(Me.Label9)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel2.Location = New System.Drawing.Point(518, 16)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(510, 222)
        Me.Panel2.TabIndex = 38
        '
        'checkboxVatable
        '
        Me.checkboxVatable.AutoSize = True
        Me.checkboxVatable.Location = New System.Drawing.Point(288, 90)
        Me.checkboxVatable.Name = "checkboxVatable"
        Me.checkboxVatable.Size = New System.Drawing.Size(219, 17)
        Me.checkboxVatable.TabIndex = 87
        Me.checkboxVatable.Text = "Check if Vatable, Uncheck if not Vatable"
        Me.checkboxVatable.UseVisualStyleBackColor = True
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(0, 0)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(71, 13)
        Me.Label24.TabIndex = 83
        Me.Label24.Text = " Information : "
        '
        'txtContactPerson
        '
        Me.txtContactPerson.Location = New System.Drawing.Point(103, 141)
        Me.txtContactPerson.Name = "txtContactPerson"
        Me.txtContactPerson.Size = New System.Drawing.Size(121, 20)
        Me.txtContactPerson.TabIndex = 78
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(10, 29)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(77, 13)
        Me.Label11.TabIndex = 76
        Me.Label11.Text = "Vendor Type : "
        '
        'cbxVendorType
        '
        Me.cbxVendorType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxVendorType.FormattingEnabled = True
        Me.cbxVendorType.Location = New System.Drawing.Point(93, 26)
        Me.cbxVendorType.Name = "cbxVendorType"
        Me.cbxVendorType.Size = New System.Drawing.Size(131, 21)
        Me.cbxVendorType.TabIndex = 73
        '
        'cbxIndustryType
        '
        Me.cbxIndustryType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbxIndustryType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbxIndustryType.FormattingEnabled = True
        Me.cbxIndustryType.Location = New System.Drawing.Point(69, 57)
        Me.cbxIndustryType.Name = "cbxIndustryType"
        Me.cbxIndustryType.Size = New System.Drawing.Size(155, 21)
        Me.cbxIndustryType.TabIndex = 72
        '
        'cbxTaxCode
        '
        Me.cbxTaxCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxTaxCode.FormattingEnabled = True
        Me.cbxTaxCode.Location = New System.Drawing.Point(288, 56)
        Me.cbxTaxCode.Name = "cbxTaxCode"
        Me.cbxTaxCode.Size = New System.Drawing.Size(213, 21)
        Me.cbxTaxCode.TabIndex = 71
        '
        'txtDeliveryLeadTime
        '
        Me.txtDeliveryLeadTime.Location = New System.Drawing.Point(160, 167)
        Me.txtDeliveryLeadTime.Name = "txtDeliveryLeadTime"
        Me.txtDeliveryLeadTime.Size = New System.Drawing.Size(64, 20)
        Me.txtDeliveryLeadTime.TabIndex = 69
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(11, 170)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(149, 13)
        Me.Label6.TabIndex = 70
        Me.Label6.Text = "Delivery Lead Time ( day/s ) : "
        '
        'txtRevenueDistrictOffice
        '
        Me.txtRevenueDistrictOffice.Location = New System.Drawing.Point(350, 27)
        Me.txtRevenueDistrictOffice.Name = "txtRevenueDistrictOffice"
        Me.txtRevenueDistrictOffice.Size = New System.Drawing.Size(151, 20)
        Me.txtRevenueDistrictOffice.TabIndex = 66
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(230, 31)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(126, 13)
        Me.Label5.TabIndex = 67
        Me.Label5.Text = "Revenue District Office : "
        '
        'cbxPaymentMethod
        '
        Me.cbxPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxPaymentMethod.FormattingEnabled = True
        Me.cbxPaymentMethod.Location = New System.Drawing.Point(103, 114)
        Me.cbxPaymentMethod.Name = "cbxPaymentMethod"
        Me.cbxPaymentMethod.Size = New System.Drawing.Size(121, 21)
        Me.cbxPaymentMethod.TabIndex = 65
        '
        'cbxPaymentTerms
        '
        Me.cbxPaymentTerms.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxPaymentTerms.FormattingEnabled = True
        Me.cbxPaymentTerms.Location = New System.Drawing.Point(103, 87)
        Me.cbxPaymentTerms.Name = "cbxPaymentTerms"
        Me.cbxPaymentTerms.Size = New System.Drawing.Size(121, 21)
        Me.cbxPaymentTerms.TabIndex = 64
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(230, 61)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(62, 13)
        Me.Label10.TabIndex = 75
        Me.Label10.Text = "Tax Code : "
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(10, 60)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(53, 13)
        Me.Label12.TabIndex = 77
        Me.Label12.Text = "Industry : "
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(10, 117)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(99, 13)
        Me.Label8.TabIndex = 80
        Me.Label8.Text = "Mode of Payment : "
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(10, 90)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(89, 13)
        Me.Label7.TabIndex = 79
        Me.Label7.Text = "Payment Terms : "
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(10, 144)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(89, 13)
        Me.Label13.TabIndex = 81
        Me.Label13.Text = "Contact Person : "
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(236, 91)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(52, 13)
        Me.Label9.TabIndex = 74
        Me.Label9.Text = "Vatable : "
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel3.Controls.Add(Me.cbxProvince)
        Me.Panel3.Controls.Add(Me.Label25)
        Me.Panel3.Controls.Add(Me.Label23)
        Me.Panel3.Controls.Add(Me.txtZip)
        Me.Panel3.Controls.Add(Me.Label22)
        Me.Panel3.Controls.Add(Me.cbxRegion)
        Me.Panel3.Controls.Add(Me.Label21)
        Me.Panel3.Controls.Add(Me.cbxMunicipality)
        Me.Panel3.Controls.Add(Me.Label20)
        Me.Panel3.Controls.Add(Me.cbxBarangay)
        Me.Panel3.Controls.Add(Me.Label19)
        Me.Panel3.Controls.Add(Me.txtAddress)
        Me.Panel3.Controls.Add(Me.Label18)
        Me.Panel3.Controls.Add(Me.txtWebsite)
        Me.Panel3.Controls.Add(Me.Label17)
        Me.Panel3.Controls.Add(Me.txtEmail)
        Me.Panel3.Controls.Add(Me.Label16)
        Me.Panel3.Controls.Add(Me.txtMobileNumber)
        Me.Panel3.Controls.Add(Me.Label15)
        Me.Panel3.Controls.Add(Me.txtPhoneNumber)
        Me.Panel3.Controls.Add(Me.Label14)
        Me.Panel3.Controls.Add(Me.txtTIN)
        Me.Panel3.Controls.Add(Me.Label4)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.txtCode)
        Me.Panel3.Controls.Add(Me.Label2)
        Me.Panel3.Controls.Add(Me.txtName)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel3.Location = New System.Drawing.Point(3, 16)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(490, 222)
        Me.Panel3.TabIndex = 37
        '
        'cbxProvince
        '
        Me.cbxProvince.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxProvince.FormattingEnabled = True
        Me.cbxProvince.Location = New System.Drawing.Point(88, 109)
        Me.cbxProvince.Name = "cbxProvince"
        Me.cbxProvince.Size = New System.Drawing.Size(182, 21)
        Me.cbxProvince.TabIndex = 83
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(32, 112)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(58, 13)
        Me.Label25.TabIndex = 84
        Me.Label25.Text = "Province : "
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(3, 0)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(71, 13)
        Me.Label23.TabIndex = 82
        Me.Label23.Text = " Information : "
        '
        'txtZip
        '
        Me.txtZip.Location = New System.Drawing.Point(349, 163)
        Me.txtZip.Name = "txtZip"
        Me.txtZip.Size = New System.Drawing.Size(106, 20)
        Me.txtZip.TabIndex = 81
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(284, 166)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(59, 13)
        Me.Label22.TabIndex = 80
        Me.Label22.Text = "Zip Code : "
        '
        'cbxRegion
        '
        Me.cbxRegion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxRegion.FormattingEnabled = True
        Me.cbxRegion.Location = New System.Drawing.Point(88, 82)
        Me.cbxRegion.Name = "cbxRegion"
        Me.cbxRegion.Size = New System.Drawing.Size(182, 21)
        Me.cbxRegion.TabIndex = 78
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(40, 87)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(50, 13)
        Me.Label21.TabIndex = 79
        Me.Label21.Text = "Region : "
        '
        'cbxMunicipality
        '
        Me.cbxMunicipality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxMunicipality.FormattingEnabled = True
        Me.cbxMunicipality.Location = New System.Drawing.Point(88, 136)
        Me.cbxMunicipality.Name = "cbxMunicipality"
        Me.cbxMunicipality.Size = New System.Drawing.Size(182, 21)
        Me.cbxMunicipality.TabIndex = 76
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(19, 139)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(71, 13)
        Me.Label20.TabIndex = 77
        Me.Label20.Text = "Municipality : "
        '
        'cbxBarangay
        '
        Me.cbxBarangay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxBarangay.FormattingEnabled = True
        Me.cbxBarangay.Location = New System.Drawing.Point(88, 163)
        Me.cbxBarangay.Name = "cbxBarangay"
        Me.cbxBarangay.Size = New System.Drawing.Size(182, 21)
        Me.cbxBarangay.TabIndex = 74
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(29, 166)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(61, 13)
        Me.Label19.TabIndex = 75
        Me.Label19.Text = "Barangay : "
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(88, 190)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(182, 20)
        Me.txtAddress.TabIndex = 72
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(5, 193)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(85, 13)
        Me.Label18.TabIndex = 73
        Me.Label18.Text = "Street Address : "
        '
        'txtWebsite
        '
        Me.txtWebsite.Location = New System.Drawing.Point(331, 108)
        Me.txtWebsite.Name = "txtWebsite"
        Me.txtWebsite.Size = New System.Drawing.Size(147, 20)
        Me.txtWebsite.TabIndex = 70
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(284, 110)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(55, 13)
        Me.Label17.TabIndex = 71
        Me.Label17.Text = "Website : "
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(331, 82)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(147, 20)
        Me.txtEmail.TabIndex = 68
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(284, 84)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(41, 13)
        Me.Label16.TabIndex = 69
        Me.Label16.Text = "Email : "
        '
        'txtMobileNumber
        '
        Me.txtMobileNumber.Location = New System.Drawing.Point(364, 57)
        Me.txtMobileNumber.Name = "txtMobileNumber"
        Me.txtMobileNumber.Size = New System.Drawing.Size(114, 20)
        Me.txtMobileNumber.TabIndex = 66
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(281, 61)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(87, 13)
        Me.Label15.TabIndex = 67
        Me.Label15.Text = "Mobile Number : "
        '
        'txtPhoneNumber
        '
        Me.txtPhoneNumber.Location = New System.Drawing.Point(364, 31)
        Me.txtPhoneNumber.Name = "txtPhoneNumber"
        Me.txtPhoneNumber.Size = New System.Drawing.Size(114, 20)
        Me.txtPhoneNumber.TabIndex = 64
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(281, 34)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(87, 13)
        Me.Label14.TabIndex = 65
        Me.Label14.Text = "Phone Number : "
        '
        'txtTIN
        '
        Me.txtTIN.Location = New System.Drawing.Point(167, 31)
        Me.txtTIN.Name = "txtTIN"
        Me.txtTIN.Size = New System.Drawing.Size(103, 20)
        Me.txtTIN.TabIndex = 59
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(136, 34)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(34, 13)
        Me.Label4.TabIndex = 60
        Me.Label4.Text = "TIN : "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(5, 59)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 13)
        Me.Label3.TabIndex = 58
        Me.Label3.Text = "Name : "
        '
        'txtCode
        '
        Me.txtCode.Location = New System.Drawing.Point(53, 31)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(77, 20)
        Me.txtCode.TabIndex = 55
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(7, 34)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(41, 13)
        Me.Label2.TabIndex = 57
        Me.Label2.Text = "Code : "
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(53, 57)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(217, 20)
        Me.txtName.TabIndex = 56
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
        Me.tsDescription.Size = New System.Drawing.Size(1043, 27)
        Me.tsDescription.TabIndex = 12
        Me.tsDescription.Text = "ToolStrip2"
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnAdd.Image = CType(resources.GetObject("btnAdd.Image"), System.Drawing.Image)
        Me.btnAdd.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(63, 24)
        Me.btnAdd.Text = "&ADD"
        '
        'btnEdit
        '
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(62, 24)
        Me.btnEdit.Text = "&EDIT"
        '
        'btnDelete
        '
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnDelete.Image = CType(resources.GetObject("btnDelete.Image"), System.Drawing.Image)
        Me.btnDelete.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(79, 24)
        Me.btnDelete.Text = "&DELETE"
        '
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(66, 24)
        Me.btnSave.Text = "&SAVE"
        '
        'btnCancel
        '
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnCancel.Image = CType(resources.GetObject("btnCancel.Image"), System.Drawing.Image)
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(86, 24)
        Me.btnCancel.Text = "&CANCEL"
        '
        'btnClose
        '
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 24)
        Me.btnClose.Text = "CL&OSE"
        '
        'searchPanel
        '
        Me.searchPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.searchPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.searchPanel.Controls.Add(Me.txtSearch)
        Me.searchPanel.Controls.Add(Me.Label1)
        Me.searchPanel.Controls.Add(Me.btnSearch)
        Me.searchPanel.Location = New System.Drawing.Point(3, 30)
        Me.searchPanel.Name = "searchPanel"
        Me.searchPanel.Size = New System.Drawing.Size(1031, 32)
        Me.searchPanel.TabIndex = 19
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(64, 3)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(328, 20)
        Me.txtSearch.TabIndex = 15
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(11, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 17
        Me.Label1.Text = "Search :"
        '
        'btnSearch
        '
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(393, 2)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(37, 23)
        Me.btnSearch.TabIndex = 16
        Me.btnSearch.Text = ". . ."
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'frmVendor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1043, 524)
        Me.Controls.Add(Me.searchPanel)
        Me.Controls.Add(Me.gbDescription)
        Me.Controls.Add(Me.tsDescription)
        Me.Controls.Add(Me.gbList)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmVendor"
        Me.Text = "Vendor"
        Me.gbList.ResumeLayout(False)
        Me.pnlJobDetails.ResumeLayout(False)
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbDescription.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.searchPanel.ResumeLayout(False)
        Me.searchPanel.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gbList As GroupBox
    Friend WithEvents pnlJobDetails As Panel
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents gbDescription As GroupBox
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents btnAdd As ToolStripButton
    Friend WithEvents btnEdit As ToolStripButton
    Friend WithEvents btnDelete As ToolStripButton
    Friend WithEvents btnSave As ToolStripButton
    Friend WithEvents btnCancel As ToolStripButton
    Friend WithEvents btnClose As ToolStripButton
    Friend WithEvents dgList As DataGridView
    Friend WithEvents Panel2 As Panel
    Friend WithEvents checkboxVatable As CheckBox
    Friend WithEvents Label24 As Label
    Friend WithEvents txtContactPerson As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents cbxVendorType As ComboBox
    Friend WithEvents cbxIndustryType As ComboBox
    Friend WithEvents cbxTaxCode As ComboBox
    Friend WithEvents txtDeliveryLeadTime As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtRevenueDistrictOffice As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cbxPaymentMethod As ComboBox
    Friend WithEvents cbxPaymentTerms As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label23 As Label
    Friend WithEvents txtZip As TextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents cbxRegion As ComboBox
    Friend WithEvents Label21 As Label
    Friend WithEvents cbxMunicipality As ComboBox
    Friend WithEvents Label20 As Label
    Friend WithEvents cbxBarangay As ComboBox
    Friend WithEvents Label19 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txtWebsite As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtMobileNumber As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtTIN As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtCode As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents searchPanel As Panel
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents cbxProvince As ComboBox
    Friend WithEvents Label25 As Label
End Class
