<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dialogPayees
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
        Me.searchPanel = New System.Windows.Forms.Panel()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.listCitizen = New System.Windows.Forms.ListBox()
        Me.searchPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'searchPanel
        '
        Me.searchPanel.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBlueBackground
        Me.searchPanel.Controls.Add(Me.txtSearch)
        Me.searchPanel.Controls.Add(Me.Label1)
        Me.searchPanel.Controls.Add(Me.btnSearch)
        Me.searchPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.searchPanel.Location = New System.Drawing.Point(0, 0)
        Me.searchPanel.Name = "searchPanel"
        Me.searchPanel.Size = New System.Drawing.Size(685, 45)
        Me.searchPanel.TabIndex = 26
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(64, 14)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(368, 20)
        Me.txtSearch.TabIndex = 15
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label1.Location = New System.Drawing.Point(12, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 13)
        Me.Label1.TabIndex = 17
        Me.Label1.Text = "NAME :"
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.SystemColors.Window
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.btnSearch.Location = New System.Drawing.Point(443, 12)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(230, 23)
        Me.btnSearch.TabIndex = 16
        Me.btnSearch.Text = "SEARCH"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'listCitizen
        '
        Me.listCitizen.BackColor = System.Drawing.SystemColors.Window
        Me.listCitizen.Dock = System.Windows.Forms.DockStyle.Fill
        Me.listCitizen.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.listCitizen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.listCitizen.FormattingEnabled = True
        Me.listCitizen.ItemHeight = 20
        Me.listCitizen.Location = New System.Drawing.Point(0, 45)
        Me.listCitizen.Name = "listCitizen"
        Me.listCitizen.Size = New System.Drawing.Size(685, 472)
        Me.listCitizen.TabIndex = 27
        '
        'dialogPayees
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDark
        Me.ClientSize = New System.Drawing.Size(685, 517)
        Me.Controls.Add(Me.listCitizen)
        Me.Controls.Add(Me.searchPanel)
        Me.ForeColor = System.Drawing.SystemColors.ControlDark
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "dialogPayees"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Payees"
        Me.searchPanel.ResumeLayout(False)
        Me.searchPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents searchPanel As Panel
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents listCitizen As ListBox
End Class
