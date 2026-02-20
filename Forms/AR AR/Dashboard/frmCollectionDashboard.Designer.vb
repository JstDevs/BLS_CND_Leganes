<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCollectionDashboard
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
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series2 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim ChartArea3 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend3 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series3 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim ChartArea4 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend4 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series4 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.chrtPiechart3 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.chrtPiechart2 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.chrtPiechart1 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblGeneralTotal = New System.Windows.Forms.Label()
        Me.lblMarriageTotal = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.lblBurialTotal = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.chrtPiechart4 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblCedula = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        CType(Me.chrtPiechart3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chrtPiechart2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chrtPiechart1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chrtPiechart4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'chrtPiechart3
        '
        ChartArea1.Name = "ChartArea1"
        Me.chrtPiechart3.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.chrtPiechart3.Legends.Add(Legend1)
        Me.chrtPiechart3.Location = New System.Drawing.Point(21, 328)
        Me.chrtPiechart3.Name = "chrtPiechart3"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Me.chrtPiechart3.Series.Add(Series1)
        Me.chrtPiechart3.Size = New System.Drawing.Size(317, 258)
        Me.chrtPiechart3.TabIndex = 0
        Me.chrtPiechart3.Text = "Chart1"
        '
        'chrtPiechart2
        '
        ChartArea2.Name = "ChartArea1"
        Me.chrtPiechart2.ChartAreas.Add(ChartArea2)
        Legend2.Name = "Legend1"
        Me.chrtPiechart2.Legends.Add(Legend2)
        Me.chrtPiechart2.Location = New System.Drawing.Point(393, 328)
        Me.chrtPiechart2.Name = "chrtPiechart2"
        Series2.ChartArea = "ChartArea1"
        Series2.Legend = "Legend1"
        Series2.Name = "Series1"
        Me.chrtPiechart2.Series.Add(Series2)
        Me.chrtPiechart2.Size = New System.Drawing.Size(317, 258)
        Me.chrtPiechart2.TabIndex = 1
        Me.chrtPiechart2.Text = "Chart2"
        '
        'chrtPiechart1
        '
        ChartArea3.Name = "ChartArea1"
        Me.chrtPiechart1.ChartAreas.Add(ChartArea3)
        Legend3.Name = "Legend1"
        Me.chrtPiechart1.Legends.Add(Legend3)
        Me.chrtPiechart1.Location = New System.Drawing.Point(767, 328)
        Me.chrtPiechart1.Name = "chrtPiechart1"
        Series3.ChartArea = "ChartArea1"
        Series3.Legend = "Legend1"
        Series3.Name = "Series1"
        Me.chrtPiechart1.Series.Add(Series3)
        Me.chrtPiechart1.Size = New System.Drawing.Size(317, 258)
        Me.chrtPiechart1.TabIndex = 2
        Me.chrtPiechart1.Text = "Chart3"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label1.Location = New System.Drawing.Point(17, 292)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(199, 20)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "General Service Invoice"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label2.Location = New System.Drawing.Point(389, 292)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(205, 20)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Marriage Service Invoice"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label3.Location = New System.Drawing.Point(763, 292)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(181, 20)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Burial Service Invoice"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label4.Location = New System.Drawing.Point(780, 9)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(105, 25)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Revenue"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label5.Location = New System.Drawing.Point(796, 39)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(199, 20)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "General Service Invoice"
        '
        'lblGeneralTotal
        '
        Me.lblGeneralTotal.AutoSize = True
        Me.lblGeneralTotal.BackColor = System.Drawing.Color.Transparent
        Me.lblGeneralTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGeneralTotal.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblGeneralTotal.Location = New System.Drawing.Point(840, 70)
        Me.lblGeneralTotal.Name = "lblGeneralTotal"
        Me.lblGeneralTotal.Size = New System.Drawing.Size(119, 16)
        Me.lblGeneralTotal.TabIndex = 8
        Me.lblGeneralTotal.Text = "00000000000000"
        '
        'lblMarriageTotal
        '
        Me.lblMarriageTotal.AutoSize = True
        Me.lblMarriageTotal.BackColor = System.Drawing.Color.Transparent
        Me.lblMarriageTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMarriageTotal.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblMarriageTotal.Location = New System.Drawing.Point(840, 128)
        Me.lblMarriageTotal.Name = "lblMarriageTotal"
        Me.lblMarriageTotal.Size = New System.Drawing.Size(103, 16)
        Me.lblMarriageTotal.TabIndex = 10
        Me.lblMarriageTotal.Text = "000000000000"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label8.Location = New System.Drawing.Point(796, 95)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(205, 20)
        Me.Label8.TabIndex = 9
        Me.Label8.Text = "Marriage Service Invoice"
        '
        'lblBurialTotal
        '
        Me.lblBurialTotal.AutoSize = True
        Me.lblBurialTotal.BackColor = System.Drawing.Color.Transparent
        Me.lblBurialTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBurialTotal.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblBurialTotal.Location = New System.Drawing.Point(840, 186)
        Me.lblBurialTotal.Name = "lblBurialTotal"
        Me.lblBurialTotal.Size = New System.Drawing.Size(95, 16)
        Me.lblBurialTotal.TabIndex = 12
        Me.lblBurialTotal.Text = "00000000000"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label10.Location = New System.Drawing.Point(796, 153)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(181, 20)
        Me.Label10.TabIndex = 11
        Me.Label10.Text = "Burial Service Invoice"
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"Year", "Month", "Day"})
        Me.ComboBox1.Location = New System.Drawing.Point(907, 9)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(121, 21)
        Me.ComboBox1.TabIndex = 13
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label6.Location = New System.Drawing.Point(12, 9)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(103, 25)
        Me.Label6.TabIndex = 14
        Me.Label6.Text = "CEDULA"
        '
        'chrtPiechart4
        '
        ChartArea4.Name = "ChartArea1"
        Me.chrtPiechart4.ChartAreas.Add(ChartArea4)
        Legend4.Name = "Legend1"
        Me.chrtPiechart4.Legends.Add(Legend4)
        Me.chrtPiechart4.Location = New System.Drawing.Point(21, 39)
        Me.chrtPiechart4.Name = "chrtPiechart4"
        Series4.ChartArea = "ChartArea1"
        Series4.Legend = "Legend1"
        Series4.Name = "Series1"
        Me.chrtPiechart4.Series.Add(Series4)
        Me.chrtPiechart4.Size = New System.Drawing.Size(388, 219)
        Me.chrtPiechart4.TabIndex = 15
        Me.chrtPiechart4.Text = "Chart3"
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.BackColor = System.Drawing.Color.Transparent
        Me.lblTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblTotal.Location = New System.Drawing.Point(533, 146)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(167, 29)
        Me.lblTotal.TabIndex = 16
        Me.lblTotal.Text = "00000000000"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label9.Location = New System.Drawing.Point(495, 70)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(65, 25)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "Total"
        '
        'lblCedula
        '
        Me.lblCedula.AutoSize = True
        Me.lblCedula.BackColor = System.Drawing.Color.Transparent
        Me.lblCedula.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCedula.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblCedula.Location = New System.Drawing.Point(840, 248)
        Me.lblCedula.Name = "lblCedula"
        Me.lblCedula.Size = New System.Drawing.Size(95, 16)
        Me.lblCedula.TabIndex = 19
        Me.lblCedula.Text = "00000000000"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label12.Location = New System.Drawing.Point(796, 215)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(65, 20)
        Me.Label12.TabIndex = 18
        Me.Label12.Text = "Cedula"
        '
        'frmCollectionDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1110, 625)
        Me.Controls.Add(Me.lblCedula)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.chrtPiechart4)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.lblBurialTotal)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.lblMarriageTotal)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.lblGeneralTotal)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.chrtPiechart1)
        Me.Controls.Add(Me.chrtPiechart2)
        Me.Controls.Add(Me.chrtPiechart3)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmCollectionDashboard"
        Me.Text = "Collection"
        CType(Me.chrtPiechart3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chrtPiechart2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chrtPiechart1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chrtPiechart4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents chrtPiechart3 As DataVisualization.Charting.Chart
    Friend WithEvents chrtPiechart1 As DataVisualization.Charting.Chart
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblGeneralTotal As Label
    Friend WithEvents lblMarriageTotal As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblBurialTotal As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents chrtPiechart2 As DataVisualization.Charting.Chart
    Friend WithEvents Label6 As Label
    Friend WithEvents chrtPiechart4 As DataVisualization.Charting.Chart
    Friend WithEvents lblTotal As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents lblCedula As Label
    Friend WithEvents Label12 As Label
End Class
