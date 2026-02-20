<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmTravelOrder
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTravelOrder))
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.cbxOffice = New System.Windows.Forms.ComboBox()
        Me.lblOffice = New System.Windows.Forms.Label()
        Me.chbxTransportationShipBoat = New System.Windows.Forms.CheckBox()
        Me.chbxTransportationPlane = New System.Windows.Forms.CheckBox()
        Me.chbxVehicleForRent = New System.Windows.Forms.CheckBox()
        Me.chbxTransportationPUV = New System.Windows.Forms.CheckBox()
        Me.chbxTransportationServiceVehicle = New System.Windows.Forms.CheckBox()
        Me.cbxName = New System.Windows.Forms.ComboBox()
        Me.lblName = New System.Windows.Forms.Label()
        Me.dtpInclusiveDatesStart = New System.Windows.Forms.DateTimePicker()
        Me.lblInclusiveDatesStart = New System.Windows.Forms.Label()
        Me.txtPurposeOfTravel = New System.Windows.Forms.TextBox()
        Me.lblPurposeOfTravel = New System.Windows.Forms.Label()
        Me.txtToBeVisited = New System.Windows.Forms.TextBox()
        Me.lblToBeVisited = New System.Windows.Forms.Label()
        Me.cbxSourceOfFund = New System.Windows.Forms.ComboBox()
        Me.lblSourceOfFund = New System.Windows.Forms.Label()
        Me.txtDocumentsRequired = New System.Windows.Forms.TextBox()
        Me.lblDocumentsRequired = New System.Windows.Forms.Label()
        Me.txtTotalEstimatedCost = New System.Windows.Forms.TextBox()
        Me.lblTotalEstimatedCost = New System.Windows.Forms.Label()
        Me.txtVenueDestination = New System.Windows.Forms.TextBox()
        Me.lblVenueDestination = New System.Windows.Forms.Label()
        Me.lblMeansOfTransportation = New System.Windows.Forms.Label()
        Me.lblRemarks = New System.Windows.Forms.Label()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.dtpInclusiveDatesEnd = New System.Windows.Forms.DateTimePicker()
        Me.pnlRecords = New System.Windows.Forms.Panel()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblTravelOrderNumber = New System.Windows.Forms.Label()
        Me.lblInclusiveDatesEnd = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.btnRemoveDoc = New System.Windows.Forms.Button()
        Me.btnAppendDoc = New System.Windows.Forms.Button()
        Me.txtFileToUpload = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.gbList = New System.Windows.Forms.GroupBox()
        Me.pnlJobDetails = New System.Windows.Forms.Panel()
        Me.dgList = New System.Windows.Forms.DataGridView()
        Me.pnlAdd = New System.Windows.Forms.Panel()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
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
        Me.btnPrint = New System.Windows.Forms.ToolStripButton()
        Me.btnApprove = New System.Windows.Forms.ToolStripButton()
        Me.btnReject = New System.Windows.Forms.ToolStripButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.gbAttachments = New System.Windows.Forms.GroupBox()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.dgAttachments = New System.Windows.Forms.DataGridView()
        Me.OpenFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.pnlAttachmentAppend = New System.Windows.Forms.Panel()
        Me.pnlDisplay = New System.Windows.Forms.Panel()
        Me.AxAcroPDF = New AxAcroPDFLib.AxAcroPDF()
        Me.pbDisplay = New System.Windows.Forms.PictureBox()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.btnDownloadFile = New System.Windows.Forms.ToolStripButton()
        Me.btnRemoveFile = New System.Windows.Forms.ToolStripButton()
        Me.btnAttachFile = New System.Windows.Forms.ToolStripButton()
        Me.pnlRecords.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.gbList.SuspendLayout()
        Me.pnlJobDetails.SuspendLayout()
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAdd.SuspendLayout()
        Me.tsDescription.SuspendLayout()
        Me.gbAttachments.SuspendLayout()
        Me.Panel5.SuspendLayout()
        CType(Me.dgAttachments, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAttachmentAppend.SuspendLayout()
        Me.pnlDisplay.SuspendLayout()
        CType(Me.AxAcroPDF, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbDisplay, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cbxOffice
        '
        Me.cbxOffice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxOffice.Location = New System.Drawing.Point(19, 105)
        Me.cbxOffice.Name = "cbxOffice"
        Me.cbxOffice.Size = New System.Drawing.Size(200, 21)
        Me.cbxOffice.TabIndex = 58
        '
        'lblOffice
        '
        Me.lblOffice.AutoSize = True
        Me.lblOffice.Location = New System.Drawing.Point(29, 89)
        Me.lblOffice.Name = "lblOffice"
        Me.lblOffice.Size = New System.Drawing.Size(44, 13)
        Me.lblOffice.TabIndex = 59
        Me.lblOffice.Text = "Office : "
        '
        'chbxTransportationShipBoat
        '
        Me.chbxTransportationShipBoat.AutoSize = True
        Me.chbxTransportationShipBoat.Location = New System.Drawing.Point(78, 391)
        Me.chbxTransportationShipBoat.Name = "chbxTransportationShipBoat"
        Me.chbxTransportationShipBoat.Size = New System.Drawing.Size(74, 17)
        Me.chbxTransportationShipBoat.TabIndex = 88
        Me.chbxTransportationShipBoat.Text = "Ship/Boat"
        Me.chbxTransportationShipBoat.UseVisualStyleBackColor = True
        '
        'chbxTransportationPlane
        '
        Me.chbxTransportationPlane.AutoSize = True
        Me.chbxTransportationPlane.Location = New System.Drawing.Point(19, 391)
        Me.chbxTransportationPlane.Name = "chbxTransportationPlane"
        Me.chbxTransportationPlane.Size = New System.Drawing.Size(53, 17)
        Me.chbxTransportationPlane.TabIndex = 89
        Me.chbxTransportationPlane.Text = "Plane"
        Me.chbxTransportationPlane.UseVisualStyleBackColor = True
        '
        'chbxVehicleForRent
        '
        Me.chbxVehicleForRent.AutoSize = True
        Me.chbxVehicleForRent.Location = New System.Drawing.Point(343, 391)
        Me.chbxVehicleForRent.Name = "chbxVehicleForRent"
        Me.chbxVehicleForRent.Size = New System.Drawing.Size(102, 17)
        Me.chbxVehicleForRent.TabIndex = 90
        Me.chbxVehicleForRent.Text = "Vehicle for Rent"
        Me.chbxVehicleForRent.UseVisualStyleBackColor = True
        '
        'chbxTransportationPUV
        '
        Me.chbxTransportationPUV.AutoSize = True
        Me.chbxTransportationPUV.Location = New System.Drawing.Point(158, 391)
        Me.chbxTransportationPUV.Name = "chbxTransportationPUV"
        Me.chbxTransportationPUV.Size = New System.Drawing.Size(48, 17)
        Me.chbxTransportationPUV.TabIndex = 91
        Me.chbxTransportationPUV.Text = "PUV"
        Me.chbxTransportationPUV.UseVisualStyleBackColor = True
        '
        'chbxTransportationServiceVehicle
        '
        Me.chbxTransportationServiceVehicle.AutoSize = True
        Me.chbxTransportationServiceVehicle.Location = New System.Drawing.Point(212, 391)
        Me.chbxTransportationServiceVehicle.Name = "chbxTransportationServiceVehicle"
        Me.chbxTransportationServiceVehicle.Size = New System.Drawing.Size(125, 17)
        Me.chbxTransportationServiceVehicle.TabIndex = 92
        Me.chbxTransportationServiceVehicle.Text = "LGU Service Vehicle"
        Me.chbxTransportationServiceVehicle.UseVisualStyleBackColor = True
        '
        'cbxName
        '
        Me.cbxName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxName.Location = New System.Drawing.Point(19, 145)
        Me.cbxName.Name = "cbxName"
        Me.cbxName.Size = New System.Drawing.Size(200, 21)
        Me.cbxName.TabIndex = 95
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(29, 129)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(44, 13)
        Me.lblName.TabIndex = 96
        Me.lblName.Text = "Name : "
        '
        'dtpInclusiveDatesStart
        '
        Me.dtpInclusiveDatesStart.Location = New System.Drawing.Point(256, 105)
        Me.dtpInclusiveDatesStart.Name = "dtpInclusiveDatesStart"
        Me.dtpInclusiveDatesStart.Size = New System.Drawing.Size(200, 20)
        Me.dtpInclusiveDatesStart.TabIndex = 97
        '
        'lblInclusiveDatesStart
        '
        Me.lblInclusiveDatesStart.AutoSize = True
        Me.lblInclusiveDatesStart.Location = New System.Drawing.Point(266, 89)
        Me.lblInclusiveDatesStart.Name = "lblInclusiveDatesStart"
        Me.lblInclusiveDatesStart.Size = New System.Drawing.Size(64, 13)
        Me.lblInclusiveDatesStart.TabIndex = 98
        Me.lblInclusiveDatesStart.Text = "Start Date : "
        '
        'txtPurposeOfTravel
        '
        Me.txtPurposeOfTravel.Location = New System.Drawing.Point(19, 299)
        Me.txtPurposeOfTravel.Multiline = True
        Me.txtPurposeOfTravel.Name = "txtPurposeOfTravel"
        Me.txtPurposeOfTravel.Size = New System.Drawing.Size(200, 60)
        Me.txtPurposeOfTravel.TabIndex = 105
        '
        'lblPurposeOfTravel
        '
        Me.lblPurposeOfTravel.AutoSize = True
        Me.lblPurposeOfTravel.Location = New System.Drawing.Point(29, 282)
        Me.lblPurposeOfTravel.Name = "lblPurposeOfTravel"
        Me.lblPurposeOfTravel.Size = New System.Drawing.Size(100, 13)
        Me.lblPurposeOfTravel.TabIndex = 106
        Me.lblPurposeOfTravel.Text = "Purpose of Travel : "
        '
        'txtToBeVisited
        '
        Me.txtToBeVisited.Location = New System.Drawing.Point(19, 204)
        Me.txtToBeVisited.Name = "txtToBeVisited"
        Me.txtToBeVisited.Size = New System.Drawing.Size(200, 20)
        Me.txtToBeVisited.TabIndex = 107
        '
        'lblToBeVisited
        '
        Me.lblToBeVisited.AutoSize = True
        Me.lblToBeVisited.Location = New System.Drawing.Point(29, 188)
        Me.lblToBeVisited.Name = "lblToBeVisited"
        Me.lblToBeVisited.Size = New System.Drawing.Size(137, 13)
        Me.lblToBeVisited.TabIndex = 108
        Me.lblToBeVisited.Text = "Place/Office to be Visited : "
        '
        'cbxSourceOfFund
        '
        Me.cbxSourceOfFund.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxSourceOfFund.Location = New System.Drawing.Point(256, 242)
        Me.cbxSourceOfFund.Name = "cbxSourceOfFund"
        Me.cbxSourceOfFund.Size = New System.Drawing.Size(200, 21)
        Me.cbxSourceOfFund.TabIndex = 117
        '
        'lblSourceOfFund
        '
        Me.lblSourceOfFund.AutoSize = True
        Me.lblSourceOfFund.Location = New System.Drawing.Point(266, 226)
        Me.lblSourceOfFund.Name = "lblSourceOfFund"
        Me.lblSourceOfFund.Size = New System.Drawing.Size(89, 13)
        Me.lblSourceOfFund.TabIndex = 118
        Me.lblSourceOfFund.Text = "Source of Fund : "
        '
        'txtDocumentsRequired
        '
        Me.txtDocumentsRequired.Location = New System.Drawing.Point(26, 31)
        Me.txtDocumentsRequired.Multiline = True
        Me.txtDocumentsRequired.Name = "txtDocumentsRequired"
        Me.txtDocumentsRequired.Size = New System.Drawing.Size(324, 20)
        Me.txtDocumentsRequired.TabIndex = 115
        '
        'lblDocumentsRequired
        '
        Me.lblDocumentsRequired.AutoSize = True
        Me.lblDocumentsRequired.Location = New System.Drawing.Point(36, 15)
        Me.lblDocumentsRequired.Name = "lblDocumentsRequired"
        Me.lblDocumentsRequired.Size = New System.Drawing.Size(116, 13)
        Me.lblDocumentsRequired.TabIndex = 116
        Me.lblDocumentsRequired.Text = "Documents Required : "
        '
        'txtTotalEstimatedCost
        '
        Me.txtTotalEstimatedCost.Location = New System.Drawing.Point(256, 203)
        Me.txtTotalEstimatedCost.Name = "txtTotalEstimatedCost"
        Me.txtTotalEstimatedCost.Size = New System.Drawing.Size(200, 20)
        Me.txtTotalEstimatedCost.TabIndex = 113
        '
        'lblTotalEstimatedCost
        '
        Me.lblTotalEstimatedCost.AutoSize = True
        Me.lblTotalEstimatedCost.Location = New System.Drawing.Point(266, 187)
        Me.lblTotalEstimatedCost.Name = "lblTotalEstimatedCost"
        Me.lblTotalEstimatedCost.Size = New System.Drawing.Size(127, 13)
        Me.lblTotalEstimatedCost.TabIndex = 114
        Me.lblTotalEstimatedCost.Text = "Estimated Cost Per Day : "
        '
        'txtVenueDestination
        '
        Me.txtVenueDestination.Location = New System.Drawing.Point(19, 243)
        Me.txtVenueDestination.Name = "txtVenueDestination"
        Me.txtVenueDestination.Size = New System.Drawing.Size(200, 20)
        Me.txtVenueDestination.TabIndex = 109
        '
        'lblVenueDestination
        '
        Me.lblVenueDestination.AutoSize = True
        Me.lblVenueDestination.Location = New System.Drawing.Point(29, 227)
        Me.lblVenueDestination.Name = "lblVenueDestination"
        Me.lblVenueDestination.Size = New System.Drawing.Size(105, 13)
        Me.lblVenueDestination.TabIndex = 110
        Me.lblVenueDestination.Text = "Venue/Destination : "
        '
        'lblMeansOfTransportation
        '
        Me.lblMeansOfTransportation.AutoSize = True
        Me.lblMeansOfTransportation.Location = New System.Drawing.Point(29, 375)
        Me.lblMeansOfTransportation.Name = "lblMeansOfTransportation"
        Me.lblMeansOfTransportation.Size = New System.Drawing.Size(131, 13)
        Me.lblMeansOfTransportation.TabIndex = 119
        Me.lblMeansOfTransportation.Text = "Means of Transportation : "
        '
        'lblRemarks
        '
        Me.lblRemarks.AutoSize = True
        Me.lblRemarks.Location = New System.Drawing.Point(266, 283)
        Me.lblRemarks.Name = "lblRemarks"
        Me.lblRemarks.Size = New System.Drawing.Size(58, 13)
        Me.lblRemarks.TabIndex = 130
        Me.lblRemarks.Text = "Remarks : "
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(256, 299)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(200, 60)
        Me.txtRemarks.TabIndex = 129
        '
        'dtpInclusiveDatesEnd
        '
        Me.dtpInclusiveDatesEnd.Location = New System.Drawing.Point(256, 144)
        Me.dtpInclusiveDatesEnd.Name = "dtpInclusiveDatesEnd"
        Me.dtpInclusiveDatesEnd.Size = New System.Drawing.Size(200, 20)
        Me.dtpInclusiveDatesEnd.TabIndex = 131
        '
        'pnlRecords
        '
        Me.pnlRecords.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlRecords.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnlRecords.Controls.Add(Me.lblStatus)
        Me.pnlRecords.Controls.Add(Me.txtPurposeOfTravel)
        Me.pnlRecords.Controls.Add(Me.lblPurposeOfTravel)
        Me.pnlRecords.Controls.Add(Me.lblTravelOrderNumber)
        Me.pnlRecords.Controls.Add(Me.lblInclusiveDatesEnd)
        Me.pnlRecords.Controls.Add(Me.Panel4)
        Me.pnlRecords.Controls.Add(Me.chbxVehicleForRent)
        Me.pnlRecords.Controls.Add(Me.chbxTransportationServiceVehicle)
        Me.pnlRecords.Controls.Add(Me.lblMeansOfTransportation)
        Me.pnlRecords.Controls.Add(Me.chbxTransportationPUV)
        Me.pnlRecords.Controls.Add(Me.lblRemarks)
        Me.pnlRecords.Controls.Add(Me.dtpInclusiveDatesEnd)
        Me.pnlRecords.Controls.Add(Me.chbxTransportationShipBoat)
        Me.pnlRecords.Controls.Add(Me.txtRemarks)
        Me.pnlRecords.Controls.Add(Me.lblOffice)
        Me.pnlRecords.Controls.Add(Me.chbxTransportationPlane)
        Me.pnlRecords.Controls.Add(Me.cbxOffice)
        Me.pnlRecords.Controls.Add(Me.cbxSourceOfFund)
        Me.pnlRecords.Controls.Add(Me.lblSourceOfFund)
        Me.pnlRecords.Controls.Add(Me.lblName)
        Me.pnlRecords.Controls.Add(Me.cbxName)
        Me.pnlRecords.Controls.Add(Me.txtTotalEstimatedCost)
        Me.pnlRecords.Controls.Add(Me.lblInclusiveDatesStart)
        Me.pnlRecords.Controls.Add(Me.lblTotalEstimatedCost)
        Me.pnlRecords.Controls.Add(Me.dtpInclusiveDatesStart)
        Me.pnlRecords.Controls.Add(Me.txtVenueDestination)
        Me.pnlRecords.Controls.Add(Me.lblVenueDestination)
        Me.pnlRecords.Controls.Add(Me.txtToBeVisited)
        Me.pnlRecords.Controls.Add(Me.lblToBeVisited)
        Me.pnlRecords.Location = New System.Drawing.Point(497, 31)
        Me.pnlRecords.Name = "pnlRecords"
        Me.pnlRecords.Size = New System.Drawing.Size(478, 424)
        Me.pnlRecords.TabIndex = 132
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(252, 60)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(149, 24)
        Me.lblStatus.TabIndex = 135
        Me.lblStatus.Text = "Travel Number"
        '
        'lblTravelOrderNumber
        '
        Me.lblTravelOrderNumber.AutoSize = True
        Me.lblTravelOrderNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTravelOrderNumber.Location = New System.Drawing.Point(15, 60)
        Me.lblTravelOrderNumber.Name = "lblTravelOrderNumber"
        Me.lblTravelOrderNumber.Size = New System.Drawing.Size(149, 24)
        Me.lblTravelOrderNumber.TabIndex = 134
        Me.lblTravelOrderNumber.Text = "Travel Number"
        '
        'lblInclusiveDatesEnd
        '
        Me.lblInclusiveDatesEnd.AutoSize = True
        Me.lblInclusiveDatesEnd.Location = New System.Drawing.Point(266, 128)
        Me.lblInclusiveDatesEnd.Name = "lblInclusiveDatesEnd"
        Me.lblInclusiveDatesEnd.Size = New System.Drawing.Size(58, 13)
        Me.lblInclusiveDatesEnd.TabIndex = 133
        Me.lblInclusiveDatesEnd.Text = "End Date :"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.Label26)
        Me.Panel4.Location = New System.Drawing.Point(3, 4)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(472, 58)
        Me.Panel4.TabIndex = 132
        '
        'Label26
        '
        Me.Label26.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label26.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(0, 0)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(472, 58)
        Me.Label26.TabIndex = 28
        Me.Label26.Text = "Travel Order"
        Me.Label26.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnRemoveDoc
        '
        Me.btnRemoveDoc.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveDoc.Location = New System.Drawing.Point(356, 54)
        Me.btnRemoveDoc.Name = "btnRemoveDoc"
        Me.btnRemoveDoc.Size = New System.Drawing.Size(100, 24)
        Me.btnRemoveDoc.TabIndex = 137
        Me.btnRemoveDoc.Text = "Remove"
        Me.btnRemoveDoc.UseVisualStyleBackColor = True
        '
        'btnAppendDoc
        '
        Me.btnAppendDoc.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAppendDoc.Location = New System.Drawing.Point(356, 28)
        Me.btnAppendDoc.Name = "btnAppendDoc"
        Me.btnAppendDoc.Size = New System.Drawing.Size(100, 24)
        Me.btnAppendDoc.TabIndex = 136
        Me.btnAppendDoc.Text = "Append"
        Me.btnAppendDoc.UseVisualStyleBackColor = True
        '
        'txtFileToUpload
        '
        Me.txtFileToUpload.Location = New System.Drawing.Point(26, 57)
        Me.txtFileToUpload.Multiline = True
        Me.txtFileToUpload.Name = "txtFileToUpload"
        Me.txtFileToUpload.Size = New System.Drawing.Size(281, 20)
        Me.txtFileToUpload.TabIndex = 135
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(313, 55)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(37, 23)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = ". . ."
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.AutoSize = True
        Me.Panel2.Location = New System.Drawing.Point(7, 28)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(470, 427)
        Me.Panel2.TabIndex = 133
        '
        'gbList
        '
        Me.gbList.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbList.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.gbList.Controls.Add(Me.pnlJobDetails)
        Me.gbList.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.gbList.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gbList.Location = New System.Drawing.Point(7, 27)
        Me.gbList.Name = "gbList"
        Me.gbList.Size = New System.Drawing.Size(470, 428)
        Me.gbList.TabIndex = 9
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
        Me.pnlJobDetails.Size = New System.Drawing.Size(464, 409)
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
        Me.dgList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgList.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgList.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgList.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgList.GridColor = System.Drawing.Color.Gainsboro
        Me.dgList.Location = New System.Drawing.Point(0, 45)
        Me.dgList.Name = "dgList"
        Me.dgList.ReadOnly = True
        Me.dgList.RowHeadersVisible = False
        Me.dgList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgList.Size = New System.Drawing.Size(462, 362)
        Me.dgList.TabIndex = 3
        '
        'pnlAdd
        '
        Me.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAdd.Controls.Add(Me.btnSearch)
        Me.pnlAdd.Controls.Add(Me.txtSearch)
        Me.pnlAdd.Controls.Add(Me.Label1)
        Me.pnlAdd.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlAdd.Location = New System.Drawing.Point(0, 0)
        Me.pnlAdd.Name = "pnlAdd"
        Me.pnlAdd.Size = New System.Drawing.Size(462, 45)
        Me.pnlAdd.TabIndex = 14
        '
        'btnSearch
        '
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(219, 10)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(37, 23)
        Me.btnSearch.TabIndex = 6
        Me.btnSearch.Text = ". . ."
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(60, 12)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(153, 20)
        Me.txtSearch.TabIndex = 5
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
        'tsDescription
        '
        Me.tsDescription.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.tsDescription.Dock = System.Windows.Forms.DockStyle.None
        Me.tsDescription.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsDescription.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsDescription.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.ToolStripSeparator1, Me.btnEdit, Me.btnDelete, Me.ToolStripSeparator4, Me.btnSave, Me.ToolStripSeparator2, Me.btnCancel, Me.ToolStripSeparator3, Me.btnClose, Me.btnPrint, Me.btnApprove, Me.btnReject})
        Me.tsDescription.Location = New System.Drawing.Point(9, 1)
        Me.tsDescription.Name = "tsDescription"
        Me.tsDescription.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsDescription.Size = New System.Drawing.Size(698, 27)
        Me.tsDescription.TabIndex = 7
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
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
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
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 27)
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
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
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
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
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
        'btnPrint
        '
        Me.btnPrint.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnPrint.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.vecteezy_print_line_icon_12909519
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(74, 24)
        Me.btnPrint.Text = "&PRINT"
        '
        'btnApprove
        '
        Me.btnApprove.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnApprove.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnApprove.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnApprove.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.vecteezy_tick_icon_accept_approve_sign_design_10157299
        Me.btnApprove.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Size = New System.Drawing.Size(92, 24)
        Me.btnApprove.Text = "&Approve"
        '
        'btnReject
        '
        Me.btnReject.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnReject.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReject.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnReject.Image = Global.BLS_International_Digitization_System.My.Resources.Resources.vecteezy_cross_check_mark_icon_button_and_no_or_wrong_symbol_on_22377715
        Me.btnReject.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnReject.Name = "btnReject"
        Me.btnReject.Size = New System.Drawing.Size(74, 24)
        Me.btnReject.Text = "&Reject"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.AutoSize = True
        Me.Panel1.Location = New System.Drawing.Point(0, 8)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(470, 190)
        Me.Panel1.TabIndex = 134
        '
        'gbAttachments
        '
        Me.gbAttachments.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbAttachments.AutoSize = True
        Me.gbAttachments.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.gbAttachments.Controls.Add(Me.Panel5)
        Me.gbAttachments.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.gbAttachments.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gbAttachments.Location = New System.Drawing.Point(9, 461)
        Me.gbAttachments.Name = "gbAttachments"
        Me.gbAttachments.Size = New System.Drawing.Size(470, 178)
        Me.gbAttachments.TabIndex = 9
        Me.gbAttachments.TabStop = False
        Me.gbAttachments.Text = "Attachments"
        '
        'Panel5
        '
        Me.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel5.Controls.Add(Me.dgAttachments)
        Me.Panel5.Controls.Add(Me.Panel1)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(3, 16)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(464, 159)
        Me.Panel5.TabIndex = 4
        '
        'dgAttachments
        '
        Me.dgAttachments.AllowUserToAddRows = False
        Me.dgAttachments.AllowUserToDeleteRows = False
        Me.dgAttachments.AllowUserToOrderColumns = True
        Me.dgAttachments.AllowUserToResizeRows = False
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGray
        Me.dgAttachments.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgAttachments.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgAttachments.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgAttachments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgAttachments.Cursor = System.Windows.Forms.Cursors.Default
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgAttachments.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgAttachments.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgAttachments.GridColor = System.Drawing.Color.Gainsboro
        Me.dgAttachments.Location = New System.Drawing.Point(0, 0)
        Me.dgAttachments.Name = "dgAttachments"
        Me.dgAttachments.ReadOnly = True
        Me.dgAttachments.RowHeadersVisible = False
        Me.dgAttachments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgAttachments.Size = New System.Drawing.Size(462, 157)
        Me.dgAttachments.TabIndex = 3
        '
        'OpenFileDialog
        '
        Me.OpenFileDialog.FileName = "OpenFileDialog1"
        '
        'pnlAttachmentAppend
        '
        Me.pnlAttachmentAppend.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlAttachmentAppend.Controls.Add(Me.lblDocumentsRequired)
        Me.pnlAttachmentAppend.Controls.Add(Me.btnRemoveDoc)
        Me.pnlAttachmentAppend.Controls.Add(Me.txtDocumentsRequired)
        Me.pnlAttachmentAppend.Controls.Add(Me.Button1)
        Me.pnlAttachmentAppend.Controls.Add(Me.btnAppendDoc)
        Me.pnlAttachmentAppend.Controls.Add(Me.txtFileToUpload)
        Me.pnlAttachmentAppend.Location = New System.Drawing.Point(496, 461)
        Me.pnlAttachmentAppend.Name = "pnlAttachmentAppend"
        Me.pnlAttachmentAppend.Size = New System.Drawing.Size(478, 178)
        Me.pnlAttachmentAppend.TabIndex = 138
        '
        'pnlDisplay
        '
        Me.pnlDisplay.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlDisplay.Controls.Add(Me.AxAcroPDF)
        Me.pnlDisplay.Controls.Add(Me.pbDisplay)
        Me.pnlDisplay.Location = New System.Drawing.Point(999, 31)
        Me.pnlDisplay.Name = "pnlDisplay"
        Me.pnlDisplay.Size = New System.Drawing.Size(273, 608)
        Me.pnlDisplay.TabIndex = 139
        Me.pnlDisplay.TabStop = True
        '
        'AxAcroPDF
        '
        Me.AxAcroPDF.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AxAcroPDF.Enabled = True
        Me.AxAcroPDF.Location = New System.Drawing.Point(0, 0)
        Me.AxAcroPDF.Name = "AxAcroPDF"
        Me.AxAcroPDF.OcxState = CType(resources.GetObject("AxAcroPDF.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxAcroPDF.Size = New System.Drawing.Size(273, 608)
        Me.AxAcroPDF.TabIndex = 1
        '
        'pbDisplay
        '
        Me.pbDisplay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pbDisplay.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbDisplay.Location = New System.Drawing.Point(0, 0)
        Me.pbDisplay.Name = "pbDisplay"
        Me.pbDisplay.Size = New System.Drawing.Size(273, 608)
        Me.pbDisplay.TabIndex = 0
        Me.pbDisplay.TabStop = False
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ToolStrip1.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnDownloadFile, Me.btnRemoveFile, Me.btnAttachFile})
        Me.ToolStrip1.Location = New System.Drawing.Point(979, 1)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(293, 26)
        Me.ToolStrip1.TabIndex = 0
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'btnDownloadFile
        '
        Me.btnDownloadFile.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnDownloadFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDownloadFile.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnDownloadFile.Image = CType(resources.GetObject("btnDownloadFile.Image"), System.Drawing.Image)
        Me.btnDownloadFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDownloadFile.Name = "btnDownloadFile"
        Me.btnDownloadFile.Size = New System.Drawing.Size(113, 23)
        Me.btnDownloadFile.Text = "DOWN&LOAD"
        '
        'btnRemoveFile
        '
        Me.btnRemoveFile.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnRemoveFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveFile.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnRemoveFile.Image = CType(resources.GetObject("btnRemoveFile.Image"), System.Drawing.Image)
        Me.btnRemoveFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnRemoveFile.Name = "btnRemoveFile"
        Me.btnRemoveFile.Size = New System.Drawing.Size(85, 23)
        Me.btnRemoveFile.Text = "RE&MOVE"
        '
        'btnAttachFile
        '
        Me.btnAttachFile.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnAttachFile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAttachFile.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnAttachFile.Image = CType(resources.GetObject("btnAttachFile.Image"), System.Drawing.Image)
        Me.btnAttachFile.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAttachFile.Name = "btnAttachFile"
        Me.btnAttachFile.Size = New System.Drawing.Size(83, 23)
        Me.btnAttachFile.Text = "A&TTACH"
        '
        'frmTravelOrder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.ClientSize = New System.Drawing.Size(1281, 651)
        Me.Controls.Add(Me.gbAttachments)
        Me.Controls.Add(Me.gbList)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.tsDescription)
        Me.Controls.Add(Me.pnlDisplay)
        Me.Controls.Add(Me.pnlAttachmentAppend)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.pnlRecords)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmTravelOrder"
        Me.Text = "Travel Order"
        Me.pnlRecords.ResumeLayout(False)
        Me.pnlRecords.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.gbList.ResumeLayout(False)
        Me.pnlJobDetails.ResumeLayout(False)
        CType(Me.dgList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAdd.ResumeLayout(False)
        Me.pnlAdd.PerformLayout()
        Me.tsDescription.ResumeLayout(False)
        Me.tsDescription.PerformLayout()
        Me.gbAttachments.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        CType(Me.dgAttachments, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAttachmentAppend.ResumeLayout(False)
        Me.pnlAttachmentAppend.PerformLayout()
        Me.pnlDisplay.ResumeLayout(False)
        CType(Me.AxAcroPDF, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbDisplay, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cbxOffice As ComboBox
    Friend WithEvents lblOffice As Label
    Friend WithEvents chbxTransportationShipBoat As CheckBox
    Friend WithEvents chbxTransportationPlane As CheckBox
    Friend WithEvents chbxVehicleForRent As CheckBox
    Friend WithEvents chbxTransportationPUV As CheckBox
    Friend WithEvents chbxTransportationServiceVehicle As CheckBox
    Friend WithEvents cbxName As ComboBox
    Friend WithEvents lblName As Label
    Friend WithEvents dtpInclusiveDatesStart As DateTimePicker
    Friend WithEvents lblInclusiveDatesStart As Label
    Friend WithEvents txtPurposeOfTravel As TextBox
    Friend WithEvents lblPurposeOfTravel As Label
    Friend WithEvents txtToBeVisited As TextBox
    Friend WithEvents lblToBeVisited As Label
    Friend WithEvents cbxSourceOfFund As ComboBox
    Friend WithEvents lblSourceOfFund As Label
    Friend WithEvents txtDocumentsRequired As TextBox
    Friend WithEvents lblDocumentsRequired As Label
    Friend WithEvents txtTotalEstimatedCost As TextBox
    Friend WithEvents lblTotalEstimatedCost As Label
    Friend WithEvents txtVenueDestination As TextBox
    Friend WithEvents lblVenueDestination As Label
    Friend WithEvents lblMeansOfTransportation As Label
    Friend WithEvents lblRemarks As Label
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents dtpInclusiveDatesEnd As DateTimePicker
    Friend WithEvents pnlRecords As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents gbList As GroupBox
    Friend WithEvents pnlJobDetails As Panel
    Friend WithEvents dgList As DataGridView
    Friend WithEvents pnlAdd As Panel
    Friend WithEvents Label1 As Label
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
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label26 As Label
    Friend WithEvents btnPrint As ToolStripButton
    Friend WithEvents lblInclusiveDatesEnd As Label
    Friend WithEvents lblTravelOrderNumber As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents txtFileToUpload As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents gbAttachments As GroupBox
    Friend WithEvents Panel5 As Panel
    Friend WithEvents dgAttachments As DataGridView
    Friend WithEvents btnRemoveDoc As Button
    Friend WithEvents btnAppendDoc As Button
    Friend WithEvents OpenFileDialog As OpenFileDialog
    Friend WithEvents pnlAttachmentAppend As Panel
    Friend WithEvents pnlDisplay As Panel
    Friend WithEvents AxAcroPDF As AxAcroPDFLib.AxAcroPDF
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnApprove As ToolStripButton
    Friend WithEvents btnReject As ToolStripButton
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents btnDownloadFile As ToolStripButton
    Friend WithEvents btnRemoveFile As ToolStripButton
    Friend WithEvents btnAttachFile As ToolStripButton
    Friend WithEvents pbDisplay As PictureBox
End Class
