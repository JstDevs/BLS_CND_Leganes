Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports GemBox.Pdf.Content

Public Class frmDashboard
    Dim DisbursementStatus As String = "Posted"
    Dim ObligationStatus As String = "Requested"
    Dim TravelOrderStatus As String = ""
    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Top = 0
        Left = 0
        frmBudgetDashboard.Close()
        frmCollectionDashboard.Close()
        frmDisbursementDashboard.Close()
        frmMain.TopLevel = False
        pnlDash.Controls.Add(frmMain)
        frmMain.Dock = DockStyle.Fill
        frmMain.BringToFront()

        frmMain.Show()
    End Sub

    Private Sub IconToolStripButton2_Click(sender As Object, e As EventArgs) Handles IconToolStripButton2.Click
        'Main User
        frmDisbursementDashboard.Close()
        frmCollectionDashboard.Close()
        frmBudgetDashboard.Close()
        frmMain.TopLevel = False
        pnlDash.Controls.Add(frmMain)
        frmMain.Dock = DockStyle.Fill
        frmMain.BringToFront()

        frmMain.Show()
    End Sub

    Private Sub IconToolStripButton4_Click(sender As Object, e As EventArgs) Handles IconToolStripButton4.Click
        'Budget
        frmMain.Close()
        frmCollectionDashboard.Close()
        frmDisbursementDashboard.Close()
        frmBudgetDashboard.TopLevel = False
        pnlDash.Controls.Add(frmBudgetDashboard)
        frmBudgetDashboard.Dock = DockStyle.Fill
        frmBudgetDashboard.BringToFront()

        frmBudgetDashboard.Show()
    End Sub

    Private Sub IconToolStripButton3_Click(sender As Object, e As EventArgs) Handles IconToolStripButton3.Click
        'Disbursement
        frmMain.Close()
        frmCollectionDashboard.Close()
        frmBudgetDashboard.Close()
        frmDisbursementDashboard.TopLevel = False
        pnlDash.Controls.Add(frmDisbursementDashboard)
        frmDisbursementDashboard.Dock = DockStyle.Fill
        frmDisbursementDashboard.BringToFront()

        frmDisbursementDashboard.Show()
    End Sub

    Private Sub IconToolStripButton5_Click(sender As Object, e As EventArgs) Handles IconToolStripButton5.Click
        'Collection
        frmMain.Close()
        frmDisbursementDashboard.Close()
        frmBudgetDashboard.Close()

        frmCollectionDashboard.TopLevel = False
        pnlDash.Controls.Add(frmCollectionDashboard)
        frmCollectionDashboard.Dock = DockStyle.Fill
        frmCollectionDashboard.BringToFront()

        frmCollectionDashboard.Show()

    End Sub
End Class