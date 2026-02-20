<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPPACodeInput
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtPPA = New System.Windows.Forms.TextBox()
        Me.btnOk = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "PPA Code :"
        '
        'txtPPA
        '
        Me.txtPPA.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPPA.Location = New System.Drawing.Point(12, 50)
        Me.txtPPA.Name = "txtPPA"
        Me.txtPPA.Size = New System.Drawing.Size(220, 20)
        Me.txtPPA.TabIndex = 1
        '
        'btnOk
        '
        Me.btnOk.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnOk.BackgroundImage = Global.BLS_International_Digitization_System.My.Resources.Resources.BlankBackground
        Me.btnOk.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnOk.Location = New System.Drawing.Point(49, 76)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(147, 26)
        Me.btnOk.TabIndex = 2
        Me.btnOk.Text = "PRINT"
        Me.btnOk.UseVisualStyleBackColor = True
        '
        'frmPPACodeInput
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(244, 114)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.txtPPA)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPPACodeInput"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Input PPA Code"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtPPA As TextBox
    Friend WithEvents btnOk As Button
End Class
