<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dialogBeginningBalance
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(dialogBeginningBalance))
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.cbxFunds = New System.Windows.Forms.ComboBox()
        Me.dgvSearchField = New System.Windows.Forms.DataGridView()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtBeginningBalance = New System.Windows.Forms.TextBox()
        Me.lblFunds = New System.Windows.Forms.Label()
        Me.lblBalance = New System.Windows.Forms.Label()
        CType(Me.dgvSearchField, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnSave
        '
        resources.ApplyResources(Me.btnSave, "btnSave")
        Me.btnSave.Name = "btnSave"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        resources.ApplyResources(Me.btnCancel, "btnCancel")
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'cbxFunds
        '
        Me.cbxFunds.FormattingEnabled = True
        resources.ApplyResources(Me.cbxFunds, "cbxFunds")
        Me.cbxFunds.Name = "cbxFunds"
        '
        'dgvSearchField
        '
        Me.dgvSearchField.AllowUserToAddRows = False
        Me.dgvSearchField.AllowUserToDeleteRows = False
        Me.dgvSearchField.AllowUserToResizeColumns = False
        Me.dgvSearchField.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvSearchField.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvSearchField.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight
        Me.dgvSearchField.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgvSearchField.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        resources.ApplyResources(Me.dgvSearchField, "dgvSearchField")
        Me.dgvSearchField.Name = "dgvSearchField"
        Me.dgvSearchField.ReadOnly = True
        Me.dgvSearchField.RowHeadersVisible = False
        Me.dgvSearchField.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        '
        'txtSearch
        '
        Me.txtSearch.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Me.txtSearch, "txtSearch")
        Me.txtSearch.Name = "txtSearch"
        '
        'btnSearch
        '
        resources.ApplyResources(Me.btnSearch, "btnSearch")
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'txtBeginningBalance
        '
        resources.ApplyResources(Me.txtBeginningBalance, "txtBeginningBalance")
        Me.txtBeginningBalance.Name = "txtBeginningBalance"
        '
        'lblFunds
        '
        resources.ApplyResources(Me.lblFunds, "lblFunds")
        Me.lblFunds.Name = "lblFunds"
        '
        'lblBalance
        '
        resources.ApplyResources(Me.lblBalance, "lblBalance")
        Me.lblBalance.Name = "lblBalance"
        '
        'dialogBeginningBalance
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AliceBlue
        Me.CancelButton = Me.btnCancel
        Me.Controls.Add(Me.lblBalance)
        Me.Controls.Add(Me.lblFunds)
        Me.Controls.Add(Me.txtBeginningBalance)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.dgvSearchField)
        Me.Controls.Add(Me.cbxFunds)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnSave)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "dialogBeginningBalance"
        Me.ShowInTaskbar = False
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        CType(Me.dgvSearchField, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents cbxFunds As ComboBox
    Friend WithEvents dgvSearchField As DataGridView
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtBeginningBalance As TextBox
    Friend WithEvents lblFunds As Label
    Friend WithEvents lblBalance As Label
End Class
