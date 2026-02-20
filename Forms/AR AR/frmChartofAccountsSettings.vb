Imports System.Runtime.CompilerServices.RuntimeHelpers

Public Class frmChartofAccountsSettings
    Private Sub frmChartofAccountsSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon ' Set the icon from MDI parent
        SetPanelBackgroundImages()
    End Sub
    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()
        If Panel2 IsNot Nothing Then
            Panel2.BackgroundImage = resourcesManager.activeBackground
            Panel2.BackgroundImageLayout = ImageLayout.Stretch
        End If
        If ToolStrip1 IsNot Nothing Then
            ToolStrip1.BackgroundImage = resourcesManager.activeBackground
            ToolStrip1.BackgroundImageLayout = ImageLayout.Stretch
        End If
        If panelControl IsNot Nothing Then
            panelControl.BackgroundImage = resourcesManager.activeBackground
            panelControl.BackgroundImageLayout = ImageLayout.Stretch
        End If

    End Sub
    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        Dim coa As New frmChartofAccounts
        coa.subFormLoad()
        panelControl.Controls.Clear()
        Dim accntfrm As New frmAccountType
        accntfrm.TopLevel = False
        accntfrm.FormBorderStyle = FormBorderStyle.None
        accntfrm.Dock = DockStyle.Fill
        panelControl.Controls.Add(accntfrm)
        accntfrm.Show()
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        Dim coa As New frmChartofAccounts
        coa.subFormLoad()
        panelControl.Controls.Clear()
        Dim accntsbfrm As New frmAccountSubType
        accntsbfrm.TopLevel = False
        accntsbfrm.FormBorderStyle = FormBorderStyle.None
        accntsbfrm.Dock = DockStyle.Fill
        panelControl.Controls.Add(accntsbfrm)
        accntsbfrm.Show()
    End Sub
    Private Sub frmSubdepartment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Dim coa As New frmChartofAccounts
        coa.subFormLoad()
    End Sub
    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        Dim coa As New frmChartofAccounts
        coa.subFormLoad()
        panelControl.Controls.Clear()
        Dim accntctgryfrm As New frmAccountCategory
        accntctgryfrm.TopLevel = False
        accntctgryfrm.FormBorderStyle = FormBorderStyle.None
        accntctgryfrm.Dock = DockStyle.Fill
        panelControl.Controls.Add(accntctgryfrm)
        accntctgryfrm.Show()
    End Sub


End Class