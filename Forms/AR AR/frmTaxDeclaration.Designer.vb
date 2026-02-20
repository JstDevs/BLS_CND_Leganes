<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTaxDeclaration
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTaxDeclaration))
        Me.dgvPropertyList = New System.Windows.Forms.DataGridView()
        Me.pnlInput = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtAmountInWords = New System.Windows.Forms.TextBox()
        Me.FlowLayoutPanel3 = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblTdNo = New System.Windows.Forms.Label()
        Me.txtTDnumber = New System.Windows.Forms.TextBox()
        Me.lblOwner = New System.Windows.Forms.Label()
        Me.cbxOwner = New System.Windows.Forms.ComboBox()
        Me.lblOwnerAddress = New System.Windows.Forms.Label()
        Me.txtOwnerAddress = New System.Windows.Forms.TextBox()
        Me.lblAdministratorOrBeneficialUser = New System.Windows.Forms.Label()
        Me.cbxAdminOrBen = New System.Windows.Forms.ComboBox()
        Me.lblBeneficialOrAdministratorAddress = New System.Windows.Forms.Label()
        Me.txtAdminOrBenAddress = New System.Windows.Forms.TextBox()
        Me.lblOCTTCTCLNo = New System.Windows.Forms.Label()
        Me.txtOCTTCTCLOA = New System.Windows.Forms.TextBox()
        Me.lblCCT = New System.Windows.Forms.Label()
        Me.txtCCT = New System.Windows.Forms.TextBox()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.txtDated = New System.Windows.Forms.TextBox()
        Me.FlowLayoutPanel4 = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblPIN = New System.Windows.Forms.Label()
        Me.txtPIN = New System.Windows.Forms.TextBox()
        Me.lbOwnerlTIN = New System.Windows.Forms.Label()
        Me.txtOwnerTIN = New System.Windows.Forms.TextBox()
        Me.lblOwnerTelephoneNo = New System.Windows.Forms.Label()
        Me.txtOwnerNumber = New System.Windows.Forms.TextBox()
        Me.lblBeneficialOrAdminTIN = New System.Windows.Forms.Label()
        Me.txtBenOrAdminTIN = New System.Windows.Forms.TextBox()
        Me.lblTelephoneNo = New System.Windows.Forms.Label()
        Me.txtAdminOrBenNumber = New System.Windows.Forms.TextBox()
        Me.lblSurveyNo = New System.Windows.Forms.Label()
        Me.txtSurvey = New System.Windows.Forms.TextBox()
        Me.lblLot = New System.Windows.Forms.Label()
        Me.txtLot = New System.Windows.Forms.TextBox()
        Me.lblBlock = New System.Windows.Forms.Label()
        Me.txtBlock = New System.Windows.Forms.TextBox()
        Me.gbxBounderies = New System.Windows.Forms.GroupBox()
        Me.chbxTaxable = New System.Windows.Forms.CheckBox()
        Me.lblNorth = New System.Windows.Forms.Label()
        Me.txtNorth = New System.Windows.Forms.TextBox()
        Me.lblEast = New System.Windows.Forms.Label()
        Me.txtEast = New System.Windows.Forms.TextBox()
        Me.lblSouth = New System.Windows.Forms.Label()
        Me.txtSouth = New System.Windows.Forms.TextBox()
        Me.lblWest = New System.Windows.Forms.Label()
        Me.txtWest = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtPreviousAssessedValue = New System.Windows.Forms.TextBox()
        Me.lblPreviousOwner = New System.Windows.Forms.Label()
        Me.txtCancelOwner = New System.Windows.Forms.TextBox()
        Me.lblTDcancel = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtEffectivity = New System.Windows.Forms.TextBox()
        Me.cbxTDNumber = New System.Windows.Forms.ComboBox()
        Me.pnlSubProperties = New System.Windows.Forms.Panel()
        Me.txtStoreys = New System.Windows.Forms.TextBox()
        Me.txtKind = New System.Windows.Forms.TextBox()
        Me.lblStoreys = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.lblKind = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cbxKind = New System.Windows.Forms.ComboBox()
        Me.ActualUsePlaceholder = New System.Windows.Forms.Label()
        Me.cbxActualUse = New System.Windows.Forms.ComboBox()
        Me.cbxClassification = New System.Windows.Forms.ComboBox()
        Me.btnRemoveSubClassification = New System.Windows.Forms.Button()
        Me.btnAddSubProperty = New System.Windows.Forms.Button()
        Me.dgvSubProperty = New System.Windows.Forms.DataGridView()
        Me.lblClassification = New System.Windows.Forms.Label()
        Me.lblArea = New System.Windows.Forms.Label()
        Me.txtAreaSize = New System.Windows.Forms.TextBox()
        Me.lblMarketValue = New System.Windows.Forms.Label()
        Me.txtMarketValue = New System.Windows.Forms.TextBox()
        Me.lblActualUse = New System.Windows.Forms.Label()
        Me.AssessmentLevel = New System.Windows.Forms.Label()
        Me.txtAssessmentLvl = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtMemoranda = New System.Windows.Forms.TextBox()
        Me.tsDescription = New System.Windows.Forms.ToolStrip()
        Me.btnAddTaxDeclaration = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnEditTaxDeclaration = New System.Windows.Forms.ToolStripButton()
        Me.btnDeleteTaxDeclaration = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnSaveTaxDeclaration = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnCancelTaxDeclaration = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnCloseTaxDeclaration = New System.Windows.Forms.ToolStripButton()
        Me.tstrpcbxGeneralRevision = New System.Windows.Forms.ToolStripComboBox()
        CType(Me.dgvPropertyList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlInput.SuspendLayout()
        Me.FlowLayoutPanel3.SuspendLayout()
        Me.FlowLayoutPanel4.SuspendLayout()
        Me.gbxBounderies.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlSubProperties.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.dgvSubProperty, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tsDescription.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvPropertyList
        '
        Me.dgvPropertyList.AllowUserToAddRows = False
        Me.dgvPropertyList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPropertyList.Dock = System.Windows.Forms.DockStyle.Left
        Me.dgvPropertyList.Location = New System.Drawing.Point(0, 27)
        Me.dgvPropertyList.Name = "dgvPropertyList"
        Me.dgvPropertyList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPropertyList.Size = New System.Drawing.Size(296, 625)
        Me.dgvPropertyList.TabIndex = 2
        '
        'pnlInput
        '
        Me.pnlInput.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.pnlInput.Controls.Add(Me.Label1)
        Me.pnlInput.Controls.Add(Me.txtAmountInWords)
        Me.pnlInput.Controls.Add(Me.FlowLayoutPanel3)
        Me.pnlInput.Controls.Add(Me.FlowLayoutPanel4)
        Me.pnlInput.Controls.Add(Me.gbxBounderies)
        Me.pnlInput.Controls.Add(Me.Panel2)
        Me.pnlInput.Controls.Add(Me.pnlSubProperties)
        Me.pnlInput.Controls.Add(Me.Label3)
        Me.pnlInput.Controls.Add(Me.txtMemoranda)
        Me.pnlInput.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlInput.Location = New System.Drawing.Point(296, 27)
        Me.pnlInput.Name = "pnlInput"
        Me.pnlInput.Size = New System.Drawing.Size(814, 625)
        Me.pnlInput.TabIndex = 33
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(13, 528)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(96, 13)
        Me.Label1.TabIndex = 98
        Me.Label1.Text = "Amounts in Words:"
        '
        'txtAmountInWords
        '
        Me.txtAmountInWords.Location = New System.Drawing.Point(115, 525)
        Me.txtAmountInWords.Name = "txtAmountInWords"
        Me.txtAmountInWords.Size = New System.Drawing.Size(695, 20)
        Me.txtAmountInWords.TabIndex = 97
        '
        'FlowLayoutPanel3
        '
        Me.FlowLayoutPanel3.Controls.Add(Me.lblTdNo)
        Me.FlowLayoutPanel3.Controls.Add(Me.txtTDnumber)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblOwner)
        Me.FlowLayoutPanel3.Controls.Add(Me.cbxOwner)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblOwnerAddress)
        Me.FlowLayoutPanel3.Controls.Add(Me.txtOwnerAddress)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblAdministratorOrBeneficialUser)
        Me.FlowLayoutPanel3.Controls.Add(Me.cbxAdminOrBen)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblBeneficialOrAdministratorAddress)
        Me.FlowLayoutPanel3.Controls.Add(Me.txtAdminOrBenAddress)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblOCTTCTCLNo)
        Me.FlowLayoutPanel3.Controls.Add(Me.txtOCTTCTCLOA)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblCCT)
        Me.FlowLayoutPanel3.Controls.Add(Me.txtCCT)
        Me.FlowLayoutPanel3.Controls.Add(Me.lblDate)
        Me.FlowLayoutPanel3.Controls.Add(Me.txtDated)
        Me.FlowLayoutPanel3.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.FlowLayoutPanel3.Location = New System.Drawing.Point(6, 3)
        Me.FlowLayoutPanel3.Name = "FlowLayoutPanel3"
        Me.FlowLayoutPanel3.Size = New System.Drawing.Size(200, 319)
        Me.FlowLayoutPanel3.TabIndex = 93
        '
        'lblTdNo
        '
        Me.lblTdNo.AutoSize = True
        Me.lblTdNo.Location = New System.Drawing.Point(3, 0)
        Me.lblTdNo.Name = "lblTdNo"
        Me.lblTdNo.Size = New System.Drawing.Size(42, 13)
        Me.lblTdNo.TabIndex = 34
        Me.lblTdNo.Text = "TD No."
        '
        'txtTDnumber
        '
        Me.txtTDnumber.Location = New System.Drawing.Point(3, 16)
        Me.txtTDnumber.Name = "txtTDnumber"
        Me.txtTDnumber.Size = New System.Drawing.Size(186, 20)
        Me.txtTDnumber.TabIndex = 1
        '
        'lblOwner
        '
        Me.lblOwner.AutoSize = True
        Me.lblOwner.Location = New System.Drawing.Point(3, 39)
        Me.lblOwner.Name = "lblOwner"
        Me.lblOwner.Size = New System.Drawing.Size(41, 13)
        Me.lblOwner.TabIndex = 36
        Me.lblOwner.Text = "Owner:"
        '
        'cbxOwner
        '
        Me.cbxOwner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxOwner.FormattingEnabled = True
        Me.cbxOwner.Location = New System.Drawing.Point(3, 55)
        Me.cbxOwner.Name = "cbxOwner"
        Me.cbxOwner.Size = New System.Drawing.Size(186, 21)
        Me.cbxOwner.TabIndex = 3
        '
        'lblOwnerAddress
        '
        Me.lblOwnerAddress.AutoSize = True
        Me.lblOwnerAddress.Location = New System.Drawing.Point(3, 79)
        Me.lblOwnerAddress.Name = "lblOwnerAddress"
        Me.lblOwnerAddress.Size = New System.Drawing.Size(48, 13)
        Me.lblOwnerAddress.TabIndex = 37
        Me.lblOwnerAddress.Text = "Address:"
        '
        'txtOwnerAddress
        '
        Me.txtOwnerAddress.Location = New System.Drawing.Point(3, 95)
        Me.txtOwnerAddress.Name = "txtOwnerAddress"
        Me.txtOwnerAddress.Size = New System.Drawing.Size(186, 20)
        Me.txtOwnerAddress.TabIndex = 5
        '
        'lblAdministratorOrBeneficialUser
        '
        Me.lblAdministratorOrBeneficialUser.AutoSize = True
        Me.lblAdministratorOrBeneficialUser.Location = New System.Drawing.Point(3, 118)
        Me.lblAdministratorOrBeneficialUser.Name = "lblAdministratorOrBeneficialUser"
        Me.lblAdministratorOrBeneficialUser.Size = New System.Drawing.Size(146, 13)
        Me.lblAdministratorOrBeneficialUser.TabIndex = 35
        Me.lblAdministratorOrBeneficialUser.Text = "Beneficial/Administrator User:"
        '
        'cbxAdminOrBen
        '
        Me.cbxAdminOrBen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxAdminOrBen.FormattingEnabled = True
        Me.cbxAdminOrBen.Location = New System.Drawing.Point(3, 134)
        Me.cbxAdminOrBen.Name = "cbxAdminOrBen"
        Me.cbxAdminOrBen.Size = New System.Drawing.Size(186, 21)
        Me.cbxAdminOrBen.TabIndex = 7
        '
        'lblBeneficialOrAdministratorAddress
        '
        Me.lblBeneficialOrAdministratorAddress.AutoSize = True
        Me.lblBeneficialOrAdministratorAddress.Location = New System.Drawing.Point(3, 158)
        Me.lblBeneficialOrAdministratorAddress.Name = "lblBeneficialOrAdministratorAddress"
        Me.lblBeneficialOrAdministratorAddress.Size = New System.Drawing.Size(162, 13)
        Me.lblBeneficialOrAdministratorAddress.TabIndex = 34
        Me.lblBeneficialOrAdministratorAddress.Text = "Beneficial/Administrator Address:"
        '
        'txtAdminOrBenAddress
        '
        Me.txtAdminOrBenAddress.Location = New System.Drawing.Point(3, 174)
        Me.txtAdminOrBenAddress.Name = "txtAdminOrBenAddress"
        Me.txtAdminOrBenAddress.Size = New System.Drawing.Size(186, 20)
        Me.txtAdminOrBenAddress.TabIndex = 9
        '
        'lblOCTTCTCLNo
        '
        Me.lblOCTTCTCLNo.AutoSize = True
        Me.lblOCTTCTCLNo.Location = New System.Drawing.Point(3, 197)
        Me.lblOCTTCTCLNo.Name = "lblOCTTCTCLNo"
        Me.lblOCTTCTCLNo.Size = New System.Drawing.Size(106, 13)
        Me.lblOCTTCTCLNo.TabIndex = 39
        Me.lblOCTTCTCLNo.Text = "OCT/TCTCLOA No.."
        '
        'txtOCTTCTCLOA
        '
        Me.txtOCTTCTCLOA.Location = New System.Drawing.Point(3, 213)
        Me.txtOCTTCTCLOA.Name = "txtOCTTCTCLOA"
        Me.txtOCTTCTCLOA.Size = New System.Drawing.Size(186, 20)
        Me.txtOCTTCTCLOA.TabIndex = 11
        '
        'lblCCT
        '
        Me.lblCCT.AutoSize = True
        Me.lblCCT.Location = New System.Drawing.Point(3, 236)
        Me.lblCCT.Name = "lblCCT"
        Me.lblCCT.Size = New System.Drawing.Size(28, 13)
        Me.lblCCT.TabIndex = 40
        Me.lblCCT.Text = "CCT"
        '
        'txtCCT
        '
        Me.txtCCT.Location = New System.Drawing.Point(3, 252)
        Me.txtCCT.Name = "txtCCT"
        Me.txtCCT.Size = New System.Drawing.Size(186, 20)
        Me.txtCCT.TabIndex = 13
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Location = New System.Drawing.Point(3, 275)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(39, 13)
        Me.lblDate.TabIndex = 42
        Me.lblDate.Text = "Dated:"
        '
        'txtDated
        '
        Me.txtDated.Location = New System.Drawing.Point(3, 291)
        Me.txtDated.Name = "txtDated"
        Me.txtDated.Size = New System.Drawing.Size(186, 20)
        Me.txtDated.TabIndex = 15
        '
        'FlowLayoutPanel4
        '
        Me.FlowLayoutPanel4.Controls.Add(Me.lblPIN)
        Me.FlowLayoutPanel4.Controls.Add(Me.txtPIN)
        Me.FlowLayoutPanel4.Controls.Add(Me.lbOwnerlTIN)
        Me.FlowLayoutPanel4.Controls.Add(Me.txtOwnerTIN)
        Me.FlowLayoutPanel4.Controls.Add(Me.lblOwnerTelephoneNo)
        Me.FlowLayoutPanel4.Controls.Add(Me.txtOwnerNumber)
        Me.FlowLayoutPanel4.Controls.Add(Me.lblBeneficialOrAdminTIN)
        Me.FlowLayoutPanel4.Controls.Add(Me.txtBenOrAdminTIN)
        Me.FlowLayoutPanel4.Controls.Add(Me.lblTelephoneNo)
        Me.FlowLayoutPanel4.Controls.Add(Me.txtAdminOrBenNumber)
        Me.FlowLayoutPanel4.Controls.Add(Me.lblSurveyNo)
        Me.FlowLayoutPanel4.Controls.Add(Me.txtSurvey)
        Me.FlowLayoutPanel4.Controls.Add(Me.lblLot)
        Me.FlowLayoutPanel4.Controls.Add(Me.txtLot)
        Me.FlowLayoutPanel4.Controls.Add(Me.lblBlock)
        Me.FlowLayoutPanel4.Controls.Add(Me.txtBlock)
        Me.FlowLayoutPanel4.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.FlowLayoutPanel4.Location = New System.Drawing.Point(212, 3)
        Me.FlowLayoutPanel4.Name = "FlowLayoutPanel4"
        Me.FlowLayoutPanel4.Size = New System.Drawing.Size(200, 319)
        Me.FlowLayoutPanel4.TabIndex = 94
        '
        'lblPIN
        '
        Me.lblPIN.AutoSize = True
        Me.lblPIN.Location = New System.Drawing.Point(3, 0)
        Me.lblPIN.Name = "lblPIN"
        Me.lblPIN.Size = New System.Drawing.Size(129, 13)
        Me.lblPIN.TabIndex = 35
        Me.lblPIN.Text = "Property Identification No."
        '
        'txtPIN
        '
        Me.txtPIN.Location = New System.Drawing.Point(3, 16)
        Me.txtPIN.Name = "txtPIN"
        Me.txtPIN.Size = New System.Drawing.Size(186, 20)
        Me.txtPIN.TabIndex = 2
        '
        'lbOwnerlTIN
        '
        Me.lbOwnerlTIN.AutoSize = True
        Me.lbOwnerlTIN.Location = New System.Drawing.Point(3, 39)
        Me.lbOwnerlTIN.Name = "lbOwnerlTIN"
        Me.lbOwnerlTIN.Size = New System.Drawing.Size(28, 13)
        Me.lbOwnerlTIN.TabIndex = 38
        Me.lbOwnerlTIN.Text = "TIN:"
        '
        'txtOwnerTIN
        '
        Me.txtOwnerTIN.Location = New System.Drawing.Point(3, 55)
        Me.txtOwnerTIN.Name = "txtOwnerTIN"
        Me.txtOwnerTIN.Size = New System.Drawing.Size(186, 20)
        Me.txtOwnerTIN.TabIndex = 24
        '
        'lblOwnerTelephoneNo
        '
        Me.lblOwnerTelephoneNo.AutoEllipsis = True
        Me.lblOwnerTelephoneNo.AutoSize = True
        Me.lblOwnerTelephoneNo.Location = New System.Drawing.Point(3, 78)
        Me.lblOwnerTelephoneNo.Name = "lblOwnerTelephoneNo"
        Me.lblOwnerTelephoneNo.Size = New System.Drawing.Size(112, 13)
        Me.lblOwnerTelephoneNo.TabIndex = 36
        Me.lblOwnerTelephoneNo.Text = "Owner Telephone No."
        '
        'txtOwnerNumber
        '
        Me.txtOwnerNumber.Location = New System.Drawing.Point(3, 94)
        Me.txtOwnerNumber.Name = "txtOwnerNumber"
        Me.txtOwnerNumber.Size = New System.Drawing.Size(186, 20)
        Me.txtOwnerNumber.TabIndex = 6
        '
        'lblBeneficialOrAdminTIN
        '
        Me.lblBeneficialOrAdminTIN.AutoSize = True
        Me.lblBeneficialOrAdminTIN.Location = New System.Drawing.Point(3, 117)
        Me.lblBeneficialOrAdminTIN.Name = "lblBeneficialOrAdminTIN"
        Me.lblBeneficialOrAdminTIN.Size = New System.Drawing.Size(136, 13)
        Me.lblBeneficialOrAdminTIN.TabIndex = 38
        Me.lblBeneficialOrAdminTIN.Text = "Beneficial/Admin User TIN:"
        '
        'txtBenOrAdminTIN
        '
        Me.txtBenOrAdminTIN.Location = New System.Drawing.Point(3, 133)
        Me.txtBenOrAdminTIN.Name = "txtBenOrAdminTIN"
        Me.txtBenOrAdminTIN.Size = New System.Drawing.Size(186, 20)
        Me.txtBenOrAdminTIN.TabIndex = 8
        '
        'lblTelephoneNo
        '
        Me.lblTelephoneNo.AutoSize = True
        Me.lblTelephoneNo.Location = New System.Drawing.Point(3, 156)
        Me.lblTelephoneNo.Name = "lblTelephoneNo"
        Me.lblTelephoneNo.Size = New System.Drawing.Size(192, 13)
        Me.lblTelephoneNo.TabIndex = 37
        Me.lblTelephoneNo.Text = "Beneficial/Administrator Telephone No."
        '
        'txtAdminOrBenNumber
        '
        Me.txtAdminOrBenNumber.Location = New System.Drawing.Point(3, 172)
        Me.txtAdminOrBenNumber.Name = "txtAdminOrBenNumber"
        Me.txtAdminOrBenNumber.Size = New System.Drawing.Size(186, 20)
        Me.txtAdminOrBenNumber.TabIndex = 10
        '
        'lblSurveyNo
        '
        Me.lblSurveyNo.AutoSize = True
        Me.lblSurveyNo.Location = New System.Drawing.Point(3, 195)
        Me.lblSurveyNo.Name = "lblSurveyNo"
        Me.lblSurveyNo.Size = New System.Drawing.Size(60, 13)
        Me.lblSurveyNo.TabIndex = 39
        Me.lblSurveyNo.Text = "Survey No."
        '
        'txtSurvey
        '
        Me.txtSurvey.Location = New System.Drawing.Point(3, 211)
        Me.txtSurvey.Name = "txtSurvey"
        Me.txtSurvey.Size = New System.Drawing.Size(186, 20)
        Me.txtSurvey.TabIndex = 12
        '
        'lblLot
        '
        Me.lblLot.AutoSize = True
        Me.lblLot.Location = New System.Drawing.Point(3, 234)
        Me.lblLot.Name = "lblLot"
        Me.lblLot.Size = New System.Drawing.Size(42, 13)
        Me.lblLot.TabIndex = 44
        Me.lblLot.Text = "Lot No."
        '
        'txtLot
        '
        Me.txtLot.Location = New System.Drawing.Point(3, 250)
        Me.txtLot.Name = "txtLot"
        Me.txtLot.Size = New System.Drawing.Size(186, 20)
        Me.txtLot.TabIndex = 14
        '
        'lblBlock
        '
        Me.lblBlock.AutoSize = True
        Me.lblBlock.Location = New System.Drawing.Point(3, 273)
        Me.lblBlock.Name = "lblBlock"
        Me.lblBlock.Size = New System.Drawing.Size(54, 13)
        Me.lblBlock.TabIndex = 46
        Me.lblBlock.Text = "Block No."
        '
        'txtBlock
        '
        Me.txtBlock.Location = New System.Drawing.Point(3, 289)
        Me.txtBlock.Name = "txtBlock"
        Me.txtBlock.Size = New System.Drawing.Size(186, 20)
        Me.txtBlock.TabIndex = 16
        '
        'gbxBounderies
        '
        Me.gbxBounderies.Controls.Add(Me.chbxTaxable)
        Me.gbxBounderies.Controls.Add(Me.lblNorth)
        Me.gbxBounderies.Controls.Add(Me.txtNorth)
        Me.gbxBounderies.Controls.Add(Me.lblEast)
        Me.gbxBounderies.Controls.Add(Me.txtEast)
        Me.gbxBounderies.Controls.Add(Me.lblSouth)
        Me.gbxBounderies.Controls.Add(Me.txtSouth)
        Me.gbxBounderies.Controls.Add(Me.lblWest)
        Me.gbxBounderies.Controls.Add(Me.txtWest)
        Me.gbxBounderies.Location = New System.Drawing.Point(6, 328)
        Me.gbxBounderies.Name = "gbxBounderies"
        Me.gbxBounderies.Size = New System.Drawing.Size(406, 99)
        Me.gbxBounderies.TabIndex = 95
        Me.gbxBounderies.TabStop = False
        Me.gbxBounderies.Text = "Boundaries:"
        '
        'chbxTaxable
        '
        Me.chbxTaxable.AutoSize = True
        Me.chbxTaxable.Location = New System.Drawing.Point(335, 12)
        Me.chbxTaxable.Name = "chbxTaxable"
        Me.chbxTaxable.Size = New System.Drawing.Size(60, 17)
        Me.chbxTaxable.TabIndex = 75
        Me.chbxTaxable.Text = "taxable"
        Me.chbxTaxable.UseVisualStyleBackColor = True
        '
        'lblNorth
        '
        Me.lblNorth.AutoSize = True
        Me.lblNorth.Location = New System.Drawing.Point(6, 19)
        Me.lblNorth.Name = "lblNorth"
        Me.lblNorth.Size = New System.Drawing.Size(36, 13)
        Me.lblNorth.TabIndex = 68
        Me.lblNorth.Text = "North:"
        '
        'txtNorth
        '
        Me.txtNorth.Location = New System.Drawing.Point(6, 35)
        Me.txtNorth.Name = "txtNorth"
        Me.txtNorth.Size = New System.Drawing.Size(186, 20)
        Me.txtNorth.TabIndex = 17
        '
        'lblEast
        '
        Me.lblEast.AutoSize = True
        Me.lblEast.Location = New System.Drawing.Point(6, 58)
        Me.lblEast.Name = "lblEast"
        Me.lblEast.Size = New System.Drawing.Size(31, 13)
        Me.lblEast.TabIndex = 70
        Me.lblEast.Text = "East:"
        '
        'txtEast
        '
        Me.txtEast.Location = New System.Drawing.Point(6, 74)
        Me.txtEast.Name = "txtEast"
        Me.txtEast.Size = New System.Drawing.Size(186, 20)
        Me.txtEast.TabIndex = 19
        '
        'lblSouth
        '
        Me.lblSouth.AutoSize = True
        Me.lblSouth.Location = New System.Drawing.Point(212, 19)
        Me.lblSouth.Name = "lblSouth"
        Me.lblSouth.Size = New System.Drawing.Size(38, 13)
        Me.lblSouth.TabIndex = 72
        Me.lblSouth.Text = "South:"
        '
        'txtSouth
        '
        Me.txtSouth.Location = New System.Drawing.Point(212, 35)
        Me.txtSouth.Name = "txtSouth"
        Me.txtSouth.Size = New System.Drawing.Size(186, 20)
        Me.txtSouth.TabIndex = 18
        '
        'lblWest
        '
        Me.lblWest.AutoSize = True
        Me.lblWest.Location = New System.Drawing.Point(212, 58)
        Me.lblWest.Name = "lblWest"
        Me.lblWest.Size = New System.Drawing.Size(35, 13)
        Me.lblWest.TabIndex = 74
        Me.lblWest.Text = "West:"
        '
        'txtWest
        '
        Me.txtWest.Location = New System.Drawing.Point(212, 74)
        Me.txtWest.Name = "txtWest"
        Me.txtWest.Size = New System.Drawing.Size(186, 20)
        Me.txtWest.TabIndex = 20
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.txtPreviousAssessedValue)
        Me.Panel2.Controls.Add(Me.lblPreviousOwner)
        Me.Panel2.Controls.Add(Me.txtCancelOwner)
        Me.Panel2.Controls.Add(Me.lblTDcancel)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.txtEffectivity)
        Me.Panel2.Controls.Add(Me.cbxTDNumber)
        Me.Panel2.Location = New System.Drawing.Point(6, 433)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(406, 86)
        Me.Panel2.TabIndex = 96
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(212, 42)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(129, 13)
        Me.Label6.TabIndex = 84
        Me.Label6.Text = "Previous Assessed Value:"
        '
        'txtPreviousAssessedValue
        '
        Me.txtPreviousAssessedValue.Location = New System.Drawing.Point(212, 58)
        Me.txtPreviousAssessedValue.Name = "txtPreviousAssessedValue"
        Me.txtPreviousAssessedValue.Size = New System.Drawing.Size(186, 20)
        Me.txtPreviousAssessedValue.TabIndex = 24
        '
        'lblPreviousOwner
        '
        Me.lblPreviousOwner.AutoSize = True
        Me.lblPreviousOwner.Location = New System.Drawing.Point(3, 42)
        Me.lblPreviousOwner.Name = "lblPreviousOwner"
        Me.lblPreviousOwner.Size = New System.Drawing.Size(41, 13)
        Me.lblPreviousOwner.TabIndex = 82
        Me.lblPreviousOwner.Text = "Owner:"
        '
        'txtCancelOwner
        '
        Me.txtCancelOwner.Location = New System.Drawing.Point(6, 58)
        Me.txtCancelOwner.Name = "txtCancelOwner"
        Me.txtCancelOwner.Size = New System.Drawing.Size(183, 20)
        Me.txtCancelOwner.TabIndex = 23
        '
        'lblTDcancel
        '
        Me.lblTDcancel.AutoSize = True
        Me.lblTDcancel.Location = New System.Drawing.Point(3, 2)
        Me.lblTDcancel.Name = "lblTDcancel"
        Me.lblTDcancel.Size = New System.Drawing.Size(162, 13)
        Me.lblTDcancel.TabIndex = 80
        Me.lblTDcancel.Text = "This Declaration cancels TD No."
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(212, 2)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(198, 13)
        Me.Label2.TabIndex = 74
        Me.Label2.Text = "Effectivity of Assessment/Reassessment"
        '
        'txtEffectivity
        '
        Me.txtEffectivity.Location = New System.Drawing.Point(212, 18)
        Me.txtEffectivity.Name = "txtEffectivity"
        Me.txtEffectivity.Size = New System.Drawing.Size(186, 20)
        Me.txtEffectivity.TabIndex = 22
        '
        'cbxTDNumber
        '
        Me.cbxTDNumber.FormattingEnabled = True
        Me.cbxTDNumber.Location = New System.Drawing.Point(6, 17)
        Me.cbxTDNumber.Name = "cbxTDNumber"
        Me.cbxTDNumber.Size = New System.Drawing.Size(183, 21)
        Me.cbxTDNumber.TabIndex = 21
        '
        'pnlSubProperties
        '
        Me.pnlSubProperties.Controls.Add(Me.txtStoreys)
        Me.pnlSubProperties.Controls.Add(Me.txtKind)
        Me.pnlSubProperties.Controls.Add(Me.lblStoreys)
        Me.pnlSubProperties.Controls.Add(Me.Label5)
        Me.pnlSubProperties.Controls.Add(Me.txtDescription)
        Me.pnlSubProperties.Controls.Add(Me.lblKind)
        Me.pnlSubProperties.Controls.Add(Me.Panel4)
        Me.pnlSubProperties.Location = New System.Drawing.Point(421, 3)
        Me.pnlSubProperties.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlSubProperties.Name = "pnlSubProperties"
        Me.pnlSubProperties.Size = New System.Drawing.Size(390, 523)
        Me.pnlSubProperties.TabIndex = 90
        '
        'txtStoreys
        '
        Me.txtStoreys.Location = New System.Drawing.Point(198, 19)
        Me.txtStoreys.Name = "txtStoreys"
        Me.txtStoreys.Size = New System.Drawing.Size(186, 20)
        Me.txtStoreys.TabIndex = 26
        '
        'txtKind
        '
        Me.txtKind.Location = New System.Drawing.Point(3, 17)
        Me.txtKind.Name = "txtKind"
        Me.txtKind.Size = New System.Drawing.Size(186, 20)
        Me.txtKind.TabIndex = 25
        '
        'lblStoreys
        '
        Me.lblStoreys.AutoSize = True
        Me.lblStoreys.Location = New System.Drawing.Point(201, -1)
        Me.lblStoreys.Name = "lblStoreys"
        Me.lblStoreys.Size = New System.Drawing.Size(97, 13)
        Me.lblStoreys.TabIndex = 56
        Me.lblStoreys.Text = "Number of Storeys:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.SystemColors.Control
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(9, 40)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(63, 13)
        Me.Label5.TabIndex = 54
        Me.Label5.Text = "Description:"
        '
        'txtDescription
        '
        Me.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDescription.Location = New System.Drawing.Point(3, 56)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(381, 71)
        Me.txtDescription.TabIndex = 27
        '
        'lblKind
        '
        Me.lblKind.AutoSize = True
        Me.lblKind.Location = New System.Drawing.Point(9, -1)
        Me.lblKind.Name = "lblKind"
        Me.lblKind.Size = New System.Drawing.Size(31, 13)
        Me.lblKind.TabIndex = 53
        Me.lblKind.Text = "Kind:"
        '
        'Panel4
        '
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel4.Controls.Add(Me.Label4)
        Me.Panel4.Controls.Add(Me.cbxKind)
        Me.Panel4.Controls.Add(Me.ActualUsePlaceholder)
        Me.Panel4.Controls.Add(Me.cbxActualUse)
        Me.Panel4.Controls.Add(Me.cbxClassification)
        Me.Panel4.Controls.Add(Me.btnRemoveSubClassification)
        Me.Panel4.Controls.Add(Me.btnAddSubProperty)
        Me.Panel4.Controls.Add(Me.dgvSubProperty)
        Me.Panel4.Controls.Add(Me.lblClassification)
        Me.Panel4.Controls.Add(Me.lblArea)
        Me.Panel4.Controls.Add(Me.txtAreaSize)
        Me.Panel4.Controls.Add(Me.lblMarketValue)
        Me.Panel4.Controls.Add(Me.txtMarketValue)
        Me.Panel4.Controls.Add(Me.lblActualUse)
        Me.Panel4.Controls.Add(Me.AssessmentLevel)
        Me.Panel4.Controls.Add(Me.txtAssessmentLvl)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel4.Location = New System.Drawing.Point(0, 133)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(390, 390)
        Me.Panel4.TabIndex = 43
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(31, 13)
        Me.Label4.TabIndex = 57
        Me.Label4.Text = "Kind:"
        '
        'cbxKind
        '
        Me.cbxKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxKind.FormattingEnabled = True
        Me.cbxKind.Items.AddRange(New Object() {"IMPROVEMENT", "LAND"})
        Me.cbxKind.Location = New System.Drawing.Point(3, 15)
        Me.cbxKind.Name = "cbxKind"
        Me.cbxKind.Size = New System.Drawing.Size(175, 21)
        Me.cbxKind.TabIndex = 43
        '
        'ActualUsePlaceholder
        '
        Me.ActualUsePlaceholder.AutoSize = True
        Me.ActualUsePlaceholder.BackColor = System.Drawing.SystemColors.Control
        Me.ActualUsePlaceholder.Location = New System.Drawing.Point(78, 116)
        Me.ActualUsePlaceholder.Name = "ActualUsePlaceholder"
        Me.ActualUsePlaceholder.Size = New System.Drawing.Size(0, 13)
        Me.ActualUsePlaceholder.TabIndex = 42
        '
        'cbxActualUse
        '
        Me.cbxActualUse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxActualUse.FormattingEnabled = True
        Me.cbxActualUse.ItemHeight = 13
        Me.cbxActualUse.Location = New System.Drawing.Point(196, 13)
        Me.cbxActualUse.Name = "cbxActualUse"
        Me.cbxActualUse.Size = New System.Drawing.Size(175, 21)
        Me.cbxActualUse.TabIndex = 32
        '
        'cbxClassification
        '
        Me.cbxClassification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxClassification.FormattingEnabled = True
        Me.cbxClassification.Location = New System.Drawing.Point(4, 53)
        Me.cbxClassification.Name = "cbxClassification"
        Me.cbxClassification.Size = New System.Drawing.Size(175, 21)
        Me.cbxClassification.TabIndex = 28
        '
        'btnRemoveSubClassification
        '
        Me.btnRemoveSubClassification.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveSubClassification.Image = CType(resources.GetObject("btnRemoveSubClassification.Image"), System.Drawing.Image)
        Me.btnRemoveSubClassification.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemoveSubClassification.Location = New System.Drawing.Point(284, 124)
        Me.btnRemoveSubClassification.Name = "btnRemoveSubClassification"
        Me.btnRemoveSubClassification.Size = New System.Drawing.Size(87, 28)
        Me.btnRemoveSubClassification.TabIndex = 34
        Me.btnRemoveSubClassification.Text = "DELETE"
        Me.btnRemoveSubClassification.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRemoveSubClassification.UseVisualStyleBackColor = True
        '
        'btnAddSubProperty
        '
        Me.btnAddSubProperty.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddSubProperty.Image = CType(resources.GetObject("btnAddSubProperty.Image"), System.Drawing.Image)
        Me.btnAddSubProperty.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAddSubProperty.Location = New System.Drawing.Point(196, 124)
        Me.btnAddSubProperty.Name = "btnAddSubProperty"
        Me.btnAddSubProperty.Size = New System.Drawing.Size(87, 28)
        Me.btnAddSubProperty.TabIndex = 33
        Me.btnAddSubProperty.Text = "ADD"
        Me.btnAddSubProperty.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddSubProperty.UseVisualStyleBackColor = True
        '
        'dgvSubProperty
        '
        Me.dgvSubProperty.AllowUserToOrderColumns = True
        Me.dgvSubProperty.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSubProperty.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.dgvSubProperty.Location = New System.Drawing.Point(0, 154)
        Me.dgvSubProperty.Name = "dgvSubProperty"
        Me.dgvSubProperty.RowHeadersVisible = False
        Me.dgvSubProperty.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSubProperty.Size = New System.Drawing.Size(386, 232)
        Me.dgvSubProperty.TabIndex = 35
        '
        'lblClassification
        '
        Me.lblClassification.AutoSize = True
        Me.lblClassification.Location = New System.Drawing.Point(7, 37)
        Me.lblClassification.Name = "lblClassification"
        Me.lblClassification.Size = New System.Drawing.Size(71, 13)
        Me.lblClassification.TabIndex = 36
        Me.lblClassification.Text = "Classification:"
        '
        'lblArea
        '
        Me.lblArea.AutoSize = True
        Me.lblArea.Location = New System.Drawing.Point(199, 37)
        Me.lblArea.Name = "lblArea"
        Me.lblArea.Size = New System.Drawing.Size(55, 13)
        Me.lblArea.TabIndex = 39
        Me.lblArea.Text = "Area Size:"
        '
        'txtAreaSize
        '
        Me.txtAreaSize.Location = New System.Drawing.Point(196, 53)
        Me.txtAreaSize.Name = "txtAreaSize"
        Me.txtAreaSize.Size = New System.Drawing.Size(175, 20)
        Me.txtAreaSize.TabIndex = 29
        '
        'lblMarketValue
        '
        Me.lblMarketValue.AutoSize = True
        Me.lblMarketValue.Location = New System.Drawing.Point(196, 77)
        Me.lblMarketValue.Name = "lblMarketValue"
        Me.lblMarketValue.Size = New System.Drawing.Size(73, 13)
        Me.lblMarketValue.TabIndex = 38
        Me.lblMarketValue.Text = "Market Value:"
        '
        'txtMarketValue
        '
        Me.txtMarketValue.Location = New System.Drawing.Point(196, 93)
        Me.txtMarketValue.Name = "txtMarketValue"
        Me.txtMarketValue.Size = New System.Drawing.Size(175, 20)
        Me.txtMarketValue.TabIndex = 31
        '
        'lblActualUse
        '
        Me.lblActualUse.AutoSize = True
        Me.lblActualUse.Location = New System.Drawing.Point(196, 1)
        Me.lblActualUse.Name = "lblActualUse"
        Me.lblActualUse.Size = New System.Drawing.Size(62, 13)
        Me.lblActualUse.TabIndex = 40
        Me.lblActualUse.Text = "Actual Use:"
        '
        'AssessmentLevel
        '
        Me.AssessmentLevel.AutoSize = True
        Me.AssessmentLevel.Location = New System.Drawing.Point(3, 78)
        Me.AssessmentLevel.Name = "AssessmentLevel"
        Me.AssessmentLevel.Size = New System.Drawing.Size(95, 13)
        Me.AssessmentLevel.TabIndex = 41
        Me.AssessmentLevel.Text = "Assessment Level:"
        '
        'txtAssessmentLvl
        '
        Me.txtAssessmentLvl.Location = New System.Drawing.Point(3, 95)
        Me.txtAssessmentLvl.Name = "txtAssessmentLvl"
        Me.txtAssessmentLvl.Size = New System.Drawing.Size(175, 20)
        Me.txtAssessmentLvl.TabIndex = 30
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 558)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(66, 13)
        Me.Label3.TabIndex = 92
        Me.Label3.Text = "Memoranda:"
        '
        'txtMemoranda
        '
        Me.txtMemoranda.Location = New System.Drawing.Point(15, 576)
        Me.txtMemoranda.Multiline = True
        Me.txtMemoranda.Name = "txtMemoranda"
        Me.txtMemoranda.Size = New System.Drawing.Size(795, 45)
        Me.txtMemoranda.TabIndex = 91
        '
        'tsDescription
        '
        Me.tsDescription.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAddTaxDeclaration, Me.ToolStripSeparator1, Me.btnEditTaxDeclaration, Me.btnDeleteTaxDeclaration, Me.ToolStripSeparator4, Me.btnSaveTaxDeclaration, Me.ToolStripSeparator2, Me.btnCancelTaxDeclaration, Me.ToolStripSeparator3, Me.btnCloseTaxDeclaration, Me.tstrpcbxGeneralRevision})
        Me.tsDescription.Location = New System.Drawing.Point(0, 0)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(1110, 27)
        Me.tsDescription.TabIndex = 32
        Me.tsDescription.Text = "ToolStrip2"
        '
        'btnAddTaxDeclaration
        '
        Me.btnAddTaxDeclaration.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddTaxDeclaration.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnAddTaxDeclaration.Image = CType(resources.GetObject("btnAddTaxDeclaration.Image"), System.Drawing.Image)
        Me.btnAddTaxDeclaration.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAddTaxDeclaration.Name = "btnAddTaxDeclaration"
        Me.btnAddTaxDeclaration.Size = New System.Drawing.Size(63, 24)
        Me.btnAddTaxDeclaration.Text = "&ADD"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
        '
        'btnEditTaxDeclaration
        '
        Me.btnEditTaxDeclaration.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEditTaxDeclaration.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnEditTaxDeclaration.Image = CType(resources.GetObject("btnEditTaxDeclaration.Image"), System.Drawing.Image)
        Me.btnEditTaxDeclaration.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEditTaxDeclaration.Name = "btnEditTaxDeclaration"
        Me.btnEditTaxDeclaration.Size = New System.Drawing.Size(62, 24)
        Me.btnEditTaxDeclaration.Text = "&EDIT"
        '
        'btnDeleteTaxDeclaration
        '
        Me.btnDeleteTaxDeclaration.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteTaxDeclaration.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnDeleteTaxDeclaration.Image = CType(resources.GetObject("btnDeleteTaxDeclaration.Image"), System.Drawing.Image)
        Me.btnDeleteTaxDeclaration.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDeleteTaxDeclaration.Name = "btnDeleteTaxDeclaration"
        Me.btnDeleteTaxDeclaration.Size = New System.Drawing.Size(79, 24)
        Me.btnDeleteTaxDeclaration.Text = "&DELETE"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 27)
        '
        'btnSaveTaxDeclaration
        '
        Me.btnSaveTaxDeclaration.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSaveTaxDeclaration.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnSaveTaxDeclaration.Image = CType(resources.GetObject("btnSaveTaxDeclaration.Image"), System.Drawing.Image)
        Me.btnSaveTaxDeclaration.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSaveTaxDeclaration.Name = "btnSaveTaxDeclaration"
        Me.btnSaveTaxDeclaration.Size = New System.Drawing.Size(66, 24)
        Me.btnSaveTaxDeclaration.Text = "&SAVE"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
        '
        'btnCancelTaxDeclaration
        '
        Me.btnCancelTaxDeclaration.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancelTaxDeclaration.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnCancelTaxDeclaration.Image = CType(resources.GetObject("btnCancelTaxDeclaration.Image"), System.Drawing.Image)
        Me.btnCancelTaxDeclaration.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancelTaxDeclaration.Name = "btnCancelTaxDeclaration"
        Me.btnCancelTaxDeclaration.Size = New System.Drawing.Size(86, 24)
        Me.btnCancelTaxDeclaration.Text = "&CANCEL"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
        '
        'btnCloseTaxDeclaration
        '
        Me.btnCloseTaxDeclaration.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCloseTaxDeclaration.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnCloseTaxDeclaration.Image = CType(resources.GetObject("btnCloseTaxDeclaration.Image"), System.Drawing.Image)
        Me.btnCloseTaxDeclaration.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCloseTaxDeclaration.Name = "btnCloseTaxDeclaration"
        Me.btnCloseTaxDeclaration.Size = New System.Drawing.Size(75, 24)
        Me.btnCloseTaxDeclaration.Text = "CL&OSE"
        '
        'tstrpcbxGeneralRevision
        '
        Me.tstrpcbxGeneralRevision.Name = "tstrpcbxGeneralRevision"
        Me.tstrpcbxGeneralRevision.Size = New System.Drawing.Size(121, 27)
        '
        'frmTaxDeclaration
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1110, 652)
        Me.Controls.Add(Me.pnlInput)
        Me.Controls.Add(Me.dgvPropertyList)
        Me.Controls.Add(Me.tsDescription)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmTaxDeclaration"
        Me.Text = "frmTaxDeclaration"
        CType(Me.dgvPropertyList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlInput.ResumeLayout(False)
        Me.pnlInput.PerformLayout()
        Me.FlowLayoutPanel3.ResumeLayout(False)
        Me.FlowLayoutPanel3.PerformLayout()
        Me.FlowLayoutPanel4.ResumeLayout(False)
        Me.FlowLayoutPanel4.PerformLayout()
        Me.gbxBounderies.ResumeLayout(False)
        Me.gbxBounderies.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.pnlSubProperties.ResumeLayout(False)
        Me.pnlSubProperties.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.dgvSubProperty, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvPropertyList As DataGridView
    Friend WithEvents tsDescription As ToolStrip
    Friend WithEvents btnAddTaxDeclaration As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnEditTaxDeclaration As ToolStripButton
    Friend WithEvents btnDeleteTaxDeclaration As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents btnSaveTaxDeclaration As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents btnCancelTaxDeclaration As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents btnCloseTaxDeclaration As ToolStripButton
    Friend WithEvents pnlInput As Panel
    Friend WithEvents pnlSubProperties As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents btnRemoveSubClassification As Button
    Friend WithEvents btnAddSubProperty As Button
    Friend WithEvents dgvSubProperty As DataGridView
    Friend WithEvents lblClassification As Label
    Friend WithEvents lblArea As Label
    Friend WithEvents txtAreaSize As TextBox
    Friend WithEvents lblMarketValue As Label
    Friend WithEvents txtMarketValue As TextBox
    Friend WithEvents lblActualUse As Label
    Friend WithEvents AssessmentLevel As Label
    Friend WithEvents txtAssessmentLvl As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtMemoranda As TextBox
    Friend WithEvents FlowLayoutPanel3 As FlowLayoutPanel
    Friend WithEvents lblTdNo As Label
    Friend WithEvents txtTDnumber As TextBox
    Friend WithEvents lblOwner As Label
    Friend WithEvents lblOwnerAddress As Label
    Friend WithEvents txtOwnerAddress As TextBox
    Friend WithEvents lblAdministratorOrBeneficialUser As Label
    Friend WithEvents lblBeneficialOrAdministratorAddress As Label
    Friend WithEvents txtAdminOrBenAddress As TextBox
    Friend WithEvents lblOCTTCTCLNo As Label
    Friend WithEvents txtOCTTCTCLOA As TextBox
    Friend WithEvents lblCCT As Label
    Friend WithEvents txtCCT As TextBox
    Friend WithEvents lblDate As Label
    Friend WithEvents txtDated As TextBox
    Friend WithEvents FlowLayoutPanel4 As FlowLayoutPanel
    Friend WithEvents lblPIN As Label
    Friend WithEvents txtPIN As TextBox
    Friend WithEvents lbOwnerlTIN As Label
    Friend WithEvents txtOwnerTIN As TextBox
    Friend WithEvents lblOwnerTelephoneNo As Label
    Friend WithEvents txtOwnerNumber As TextBox
    Friend WithEvents lblBeneficialOrAdminTIN As Label
    Friend WithEvents txtBenOrAdminTIN As TextBox
    Friend WithEvents lblTelephoneNo As Label
    Friend WithEvents txtAdminOrBenNumber As TextBox
    Friend WithEvents lblSurveyNo As Label
    Friend WithEvents txtSurvey As TextBox
    Friend WithEvents lblLot As Label
    Friend WithEvents txtLot As TextBox
    Friend WithEvents lblBlock As Label
    Friend WithEvents txtBlock As TextBox
    Friend WithEvents gbxBounderies As GroupBox
    Friend WithEvents lblNorth As Label
    Friend WithEvents txtNorth As TextBox
    Friend WithEvents lblEast As Label
    Friend WithEvents txtEast As TextBox
    Friend WithEvents lblSouth As Label
    Friend WithEvents txtSouth As TextBox
    Friend WithEvents lblWest As Label
    Friend WithEvents txtWest As TextBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents txtPreviousAssessedValue As TextBox
    Friend WithEvents lblPreviousOwner As Label
    Friend WithEvents txtCancelOwner As TextBox
    Friend WithEvents lblTDcancel As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtEffectivity As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtAmountInWords As TextBox
    Friend WithEvents cbxOwner As ComboBox
    Friend WithEvents cbxAdminOrBen As ComboBox
    Friend WithEvents cbxTDNumber As ComboBox
    Friend WithEvents tstrpcbxGeneralRevision As ToolStripComboBox
    Friend WithEvents cbxClassification As ComboBox
    Friend WithEvents cbxActualUse As ComboBox
    Friend WithEvents txtStoreys As TextBox
    Friend WithEvents lblStoreys As Label
    Friend WithEvents txtKind As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents lblKind As Label
    Friend WithEvents ActualUsePlaceholder As Label
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents chbxTaxable As CheckBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cbxKind As ComboBox
End Class
