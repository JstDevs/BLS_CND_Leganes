<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChangePassword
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(frmChangePassword))
        Label1 = New Label()
        txtCurrent = New TextBox()
        txtNew = New TextBox()
        Label2 = New Label()
        txtConfirm = New TextBox()
        Label3 = New Label()
        btnOK = New Button()
        btnCancel = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 15)
        Label1.TabIndex = 0
        Label1.Text = "Current : "
        ' 
        ' txtCurrent
        ' 
        txtCurrent.Location = New Point(78, 12)
        txtCurrent.Name = "txtCurrent"
        txtCurrent.Size = New Size(263, 23)
        txtCurrent.TabIndex = 1
        ' 
        ' txtNew
        ' 
        txtNew.Location = New Point(78, 41)
        txtNew.Name = "txtNew"
        txtNew.Size = New Size(263, 23)
        txtNew.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 44)
        Label2.Name = "Label2"
        Label2.Size = New Size(37, 15)
        Label2.TabIndex = 2
        Label2.Text = "New :"
        ' 
        ' txtConfirm
        ' 
        txtConfirm.Location = New Point(78, 70)
        txtConfirm.Name = "txtConfirm"
        txtConfirm.Size = New Size(263, 23)
        txtConfirm.TabIndex = 5
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 73)
        Label3.Name = "Label3"
        Label3.Size = New Size(60, 15)
        Label3.TabIndex = 4
        Label3.Text = "Confirm : "
        ' 
        ' btnOK
        ' 
        btnOK.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        btnOK.Location = New Point(151, 99)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(92, 37)
        btnOK.TabIndex = 6
        btnOK.Text = "&OK"
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        btnCancel.Location = New Point(249, 99)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(92, 37)
        btnCancel.TabIndex = 7
        btnCancel.Text = "&Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' frmChangePassword
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(353, 144)
        Controls.Add(btnCancel)
        Controls.Add(btnOK)
        Controls.Add(txtConfirm)
        Controls.Add(Label3)
        Controls.Add(txtNew)
        Controls.Add(Label2)
        Controls.Add(txtCurrent)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmChangePassword"
        Text = "Change Password"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtCurrent As TextBox
    Friend WithEvents txtNew As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtConfirm As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnOK As Button
    Friend WithEvents btnCancel As Button
End Class
