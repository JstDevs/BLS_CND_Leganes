Imports System.Data.SqlClient

Public Class frmLogin
    Dim strSQL As String
    Dim dt As DataTable
    Dim dtLoginCredentials As DataTable
    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = frmDigitization.Icon
        SetPanelBackgroundImages()
        txtUserName.Focus()
    End Sub

    Private Sub SetPanelBackgroundImages()
        Dim resourcesManager = ResourceManager.GetInstance()

        Me.BackgroundImage = resourcesManager.activeBackground
        Me.BackgroundImageLayout = ImageLayout.Stretch

    End Sub

    Private Sub frmLogin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If MessageBox.Show("Exit application?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            End
        Else
            e.Cancel = True
            txtUserName.Focus()
        End If
    End Sub

    Private Sub subAccessValidate()
        strSQL = "SELECT a.ID, a.[User Name], a.[Employee ID], b.[Position ID], b.[Department ID], c.[Code] " &
        "FROM Users As a " &
        "INNER JOIN Employee As b On a.[Employee ID] = b.ID " &
        "INNER JOIN Department As c On b.[Department ID] = c.ID " &
        "WHERE (a.Active = 1) AND " &
        "(BINARY_CHECKSUM(a.[User Name]) = BINARY_CHECKSUM(@user)) AND (a.Password = N'" & funEncrypt(txtPassword.Text) & "')"
        Dim Parameters() As SqlParameter = {
        New SqlParameter("@user", txtUserName.Text)
        }
        dtLoginCredentials = funExecuteQueryImage(strSQL, Parameters)

        If dtLoginCredentials.Rows.Count > 0 Then
            strUser = dtLoginCredentials.Rows(0)("User Name")
            lngUser = dtLoginCredentials.Rows(0)("ID")
            userEmployeeID = dtLoginCredentials.Rows(0)("Employee ID")
            userPositionID = dtLoginCredentials.Rows(0)("Position ID")
            userDepartmentID = dtLoginCredentials.Rows(0)("Department ID")
            userDepartmentCode = dtLoginCredentials.Rows(0)("Code")
            frmDigitization.Text = "Collection and Disbursement - " & strUser

            frmDigitization.MenuStrip1.Visible = True



            If funAccess(1, "[View]") Or
                funAccess(2, "[View]") Or
                funAccess(3, "[View]") Or
                funAccess(4, "[View]") Or
                funAccess(5, "[View]") Or
                funAccess(6, "[View]") Or
                funAccess(7, "[View]") Or
                funAccess(8, "[View]") Or
                funAccess(9, "[View]") Or
                funAccess(10, "[View]") Or
                funAccess(11, "[View]") Or
                funAccess(12, "[View]") Or
                funAccess(13, "[View]") Or
                funAccess(14, "[View]") Or
                funAccess(15, "[View]") Or
                funAccess(16, "[View]") Or
                funAccess(17, "[View]") Or
                funAccess(18, "[View]") Or
                funAccess(19, "[View]") Or
                funAccess(20, "[View]") Or
                funAccess(21, "[View]") Or
                funAccess(22, "[View]") Or
                funAccess(23, "[View]") Or
                funAccess(24, "[View]") Or
                funAccess(25, "[View]") Or
                funAccess(26, "[View]") Then
                frmDigitization.SettingsToolStripMenuItem.Visible = True
            End If
            If funAccess(27, "[View]") Or
                    funAccess(28, "[View]") Or
                    funAccess(29, "[View]") Or
                    funAccess(48, "[View]") Or
                    funAccess(49, "[View]") Or
                    funAccess(30, "[View]") Or
                    funAccess(65, "[View]") Or
                    funAccess(62, "[View]") Then
                frmDigitization.DisbursementToolStripMenuItem.Visible = True
            End If
            If funAccess(31, "[View]") Or
                    funAccess(32, "[View]") Or
                    funAccess(33, "[View]") Or
                    funAccess(34, "[View]") Or
                    funAccess(51, "[View]") Or
                    funAccess(64, "[View]") Or
                    funAccess(43, "[View]") Then
                frmDigitization.CollectionsToolStripMenuItem.Visible = True
            End If

            If funAccess(35, "[View]") Or
                    funAccess(36, "[View]") Then
                frmDigitization.ApplicationsToolStripMenuItem.Visible = True
            End If

            If funAccess(37, "[View]") Or
                    funAccess(38, "[View]") Or
                    funAccess(39, "[View]") Or
                    funAccess(40, "[View]") Or
                    funAccess(41, "[View]") Or
                    funAccess(50, "[View]") Or
                    funAccess(57, "[View]") Or
                    funAccess(60, "[View]") Or
                    funAccess(42, "[View]") Or
                    funAccess(63, "[View]") Then
                frmDigitization.BudgetToolStripMenuItem1.Visible = True
            End If

            If funAccess(1, "[View]") Or
                    funAccess(2, "[View]") Or
                    funAccess(4, "[View]") Then
                frmDigitization.UserSetingsToolStripMenuItem.Visible = True
            End If

            If funAccess(6, "[View]") Or
                    funAccess(7, "[View]") Or
                    funAccess(56, "[View]") Or
                    funAccess(8, "[View]") Then
                frmDigitization.LocationSettingsToolStripMenuItem.Visible = True
            End If

            If funAccess(10, "[View]") Or
                    funAccess(11, "[View]") Or
                    funAccess(12, "[View]") Or
                    funAccess(13, "[View]") Or
                    funAccess(14, "[View]") Or
                    funAccess(15, "[View]") Or
                    funAccess(16, "[View]") Or
                    funAccess(17, "[View]") Or
                    funAccess(18, "[View]") Or
                    funAccess(19, "[View]") Or
                    funAccess(20, "[View]") Or
                    funAccess(21, "[View]") Or
                    funAccess(55, "[View]") Or
                    funAccess(22, "[View]") Then
                frmDigitization.AccountingSettingsToolStripMenuItem.Visible = True
            End If
            If funAccess(52, "[View]") Or
                    funAccess(54, "[View]") Or
                    funAccess(58, "[View]") Or
                    funAccess(59, "[View]") Or
               funAccess(53, "[View]") Then
                frmDigitization.ReportsToolStripMenuItem.Visible = True
            End If

            If funAccess(10, "[View]") Or
               funAccess(11, "[View]") Then
                frmDigitization.BankToolStripMenuItem.Visible = True
            End If
            If funAccess(61, "[View]") Then
                frmDigitization.BIRReportsToolStripMenuItem.Visible = True
            End If

            If funAccess(12, "[View]") Or
                    funAccess(55, "[View]") Or
               funAccess(13, "[View]") Then
                frmDigitization.DocumentDetailsToolStripMenuItem.Visible = True
            End If

            If funAccess(14, "[View]") Or
                    funAccess(55, "[View]") Or
               funAccess(15, "[View]") Then
                frmDigitization.TransactionSettingsToolStripMenuItem.Visible = True
            End If

            If funAccess(44, "[View]") Or
               funAccess(45, "[View]") Or
               funAccess(46, "[View]") Or
               funAccess(47, "[View]") Then
                frmDigitization.RealPropertySettingsToolStripMenuItem.Visible = True
            End If

            If funAccess(43, "[View]") Then
                frmDigitization.RealPropertyTaxToolStripMenuItem.Visible = True
            End If

            If funAccess(44, "[View]") Then
                frmDigitization.TaxDeclarationToolStripMenuItem.Visible = True
            End If
            If funAccess(55, "[View]") Then
                frmDigitization.InvoiceChargeAccountsToolStripMenuItem.Visible = True
            End If

            If funAccess(45, "[View]") Then
                frmDigitization.BaseUnitValueToolStripMenuItem.Visible = True
            End If

            If funAccess(46, "[View]") Then
                frmDigitization.GeneralToolStripMenuItem.Visible = True
            End If

            If funAccess(47, "[View]") Then
                frmDigitization.GeneralToolStripMenuItem.Visible = True
            End If

            If funAccess(23, "[View]") Then
                    frmDigitization.ChartOfAccountSettingsToolStripMenuItem.Visible = True
                End If

                If funAccess(24, "[View]") Then
                    frmDigitization.VendorSettingsToolStripMenuItem.Visible = True
                End If

                If funAccess(25, "[View]") Then
                    frmDigitization.EmployeeToolStripMenuItem2.Visible = True
                End If

                If funAccess(26, "[View]") Then
                    frmDigitization.CustomerToolStripMenuItem1.Visible = True
                End If

                If funAccess(1, "[View]") Then
                    frmDigitization.UserToolStripMenuItem1.Visible = True
                End If

                If funAccess(2, "[View]") Then
                    frmDigitization.UserAccessToolStripMenuItem1.Visible = True
                End If

                If funAccess(3, "[View]") Then
                    frmDigitization.DepartmentToolStripMenuItem.Visible = True
                End If

                If funAccess(4, "[View]") Then
                    frmDigitization.ApprovalMatrixToolStripMenuItem.Visible = True
                End If

                If funAccess(5, "[View]") Then
                    frmDigitization.SubdepartmentToolStripMenuItem.Visible = True
                End If

                If funAccess(6, "[View]") Then
                    frmDigitization.BarangayToolStripMenuItem.Visible = True
                End If

                If funAccess(7, "[View]") Then
                    frmDigitization.MunicipalityToolStripMenuItem.Visible = True
                End If

                If funAccess(8, "[View]") Then
                    frmDigitization.RegionToolStripMenuItem.Visible = True
                End If

                If funAccess(9, "[View]") Then
                    frmDigitization.LGUMaintenanceToolStripMenuItem.Visible = True
                End If

                If funAccess(10, "[View]") Then
                    frmDigitization.BankToolStripMenuItem1.Visible = True
                End If

                If funAccess(11, "[View]") Then
                    frmDigitization.CurrencyToolStripMenuItem.Visible = True
                End If

                If funAccess(12, "[View]") Then
                frmDigitization.DocumentTypeToolStripMenuItem.Visible = True
            End If

                If funAccess(13, "[View]") Then
                    frmDigitization.DocumentTypeCategoryToolStripMenuItem.Visible = True
                End If

                If funAccess(14, "[View]") Then
                    frmDigitization.ItemListToolStripMenuItem.Visible = True
                End If

                If funAccess(15, "[View]") Then
                    frmDigitization.ItemUnitsToolStripMenuItem.Visible = True
                End If

                If funAccess(16, "[View]") Then
                    frmDigitization.ProjectToolStripMenuItem1.Visible = True
                End If

                If funAccess(17, "[View]") Then
                    frmDigitization.FinancialStatementToolStripMenuItem1.Visible = True
                End If

                If funAccess(18, "[View]") Then
                    frmDigitization.FiscalYearToolStripMenuItem1.Visible = True
                End If

                If funAccess(19, "[View]") Then
                    frmDigitization.TaxCodeToolStripMenuItem1.Visible = True
                End If

                If funAccess(20, "[View]") Then
                    frmDigitization.ModeOfPaymentToolStripMenuItem.Visible = True
                End If

                If funAccess(21, "[View]") Then
                    frmDigitization.PaymentTermsToolStripMenuItem1.Visible = True
                End If

                If funAccess(22, "[View]") Then
                    frmDigitization.IndustryToolStripMenuItem1.Visible = True
                End If

                If funAccess(23, "[View]") Then
                    frmDigitization.ChartOfAccountsToolStripMenuItem2.Visible = True
                End If

                If funAccess(24, "[View]") Then
                    frmDigitization.VendorDetailsToolStripMenuItem1.Visible = True
                    frmDigitization.VendorCustomerTypeToolStripMenu.Visible = True
                    frmDigitization.VendorTypeToolStripMenu.Visible = True
                End If

                If funAccess(25, "[View]") Then
                    frmDigitization.EmployeeDetailsToolStripMenuItem.Visible = True
                    frmDigitization.EmploymentStatusToolStripMenuItem1.Visible = True
                    frmDigitization.NationalityToolStripMenuItem1.Visible = True
                    frmDigitization.PositionToolStripMenuItem1.Visible = True
                End If

                If funAccess(26, "[View]") Then
                    frmDigitization.CustomerToolStripMenuItem1.Visible = True
                End If

                If funAccess(27, "[View]") Then
                    frmDigitization.ObligationRequestToolStripMenuItem.Visible = True
                End If

                If funAccess(28, "[View]") Then
                    frmDigitization.DisbursementVoucherToolStripMenuItem.Visible = True
                End If

                If funAccess(29, "[View]") Then
                    frmDigitization.TravelOrderToolStripMenuItem.Visible = True
                End If

                If funAccess(30, "[View]") Then
                    frmDigitization.JournalEntryVoucherToolStripMenuItem.Visible = True
                End If

                If funAccess(31, "[View]") Then
                    frmDigitization.CommunityTaxToolStripMenuItem.Visible = True
                End If

                If funAccess(32, "[View]") Then
                    frmDigitization.GeneralServiceInvoiceToolStripMenuItem1.Visible = True
                End If

                If funAccess(33, "[View]") Then
                    frmDigitization.BurialServiceInvoiceToolStripMenuItem.Visible = True
                End If

                If funAccess(34, "[View]") Then
                    frmDigitization.MarriageServiceInvoiceToolStripMenuItem.Visible = True
                End If

                If funAccess(35, "[View]") Then
                    frmDigitization.BusinessPermitToolStripMenuItem.Visible = True
                End If

                If funAccess(36, "[View]") Then
                    frmDigitization.ChequeGeneratorToolStripMenuItem.Visible = True
                End If

                If funAccess(37, "[View]") Then
                    frmDigitization.BudgetDetailsToolStripMenuItem2.Visible = True
                End If

                If funAccess(38, "[View]") Then
                    frmDigitization.BudgetAllotmentToolStripMenuItem.Visible = True
                End If

                If funAccess(39, "[View]") Then
                    frmDigitization.BudgetSummaryToolStripMenuItem3.Visible = True
                End If

                If funAccess(40, "[View]") Then
                    frmDigitization.BudgetSupplementalToolStripMenuItem.Visible = True
                End If

                If funAccess(41, "[View]") Then
                    frmDigitization.BudgetTransferToolStripMenuItem.Visible = True
                End If

            If funAccess(42, "[View]") Then
                frmDigitization.FundsToolStripMenuItem1.Visible = True
            End If
            If funAccess(63, "[View]") Then
                frmDigitization.BudgetReportToolStripMenuItem.Visible = True
            End If
            If funAccess(48, "[View]") Then
                frmDigitization.CheckCashJournalsToolStripMenuItem.Visible = True
            End If
            If funAccess(49, "[View]") Then
                frmDigitization.GeneralJournalToolStripMenuItem.Visible = True
            End If
            If funAccess(50, "[View]") Then
                frmDigitization.ConsolidatedStatementToolStripMenuItem.Visible = True
            End If
            If funAccess(51, "[View]") Then
                frmDigitization.CashbookToolStripMenuItem.Visible = True
            End If
            If funAccess(52, "[View]") Then
                frmDigitization.GeneralLedgerToolStripMenuItem.Visible = True
            End If
            If funAccess(53, "[View]") Then
                frmDigitization.SubsidiaryLedgerToolStripMenuItem.Visible = True
            End If
            If funAccess(54, "[View]") Then
                frmDigitization.TrialBalanceToolStripMenuItem.Visible = True
            End If
            If funAccess(55, "[View]") Then
                frmDigitization.InvoiceChargeAccountsToolStripMenuItem.Visible = True
            End If
            If funAccess(56, "[View]") Then
                frmDigitization.ProvinceToolStripMenuItem.Visible = True
            End If
            If funAccess(57, "[View]") Then
                frmDigitization.FundTransferToolStripMenuItem.Visible = True
            End If
            If funAccess(58, "[View]") Then
                frmDigitization.ConsolidatedFinancialStatementPositionToolStripMenuItem.Visible = True
            End If
            If funAccess(59, "[View]") Then
                frmDigitization.FinancialStatementToolStripMenuItem1.Visible = True
            End If
            If funAccess(60, "[View]") Then
                frmDigitization.StatementOfAppropriationsAllotmentObligationBalancesToolStripMenuItem.Visible = True
            End If
            If funAccess(61, "[View]") Then
                frmDigitization.BIRToolStripMenuItem.Visible = True
            End If
            If funAccess(62, "[View]") Then
                frmDigitization.BeginningBalanceToolStripMenuItem.Visible = True
            End If
            If funAccess(64, "[View]") Then
                frmDigitization.CommunityTaxCorporationToolStripMenuItem.Visible = True
            End If
            If funAccess(65, "[View]") Then
                frmDigitization.PurchaseRequestToolStripMenuItem.Visible = True
            End If
            Me.Dispose()
            Else
                MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Text = ""
            txtUserName.Text = ""
            txtUserName.Focus()
        End If
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        subAccessValidate()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Close()
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyValue = Keys.Enter Then
            subAccessValidate()
        End If
    End Sub

    Private Sub txtUserName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUserName.KeyDown
        If e.KeyValue = Keys.Enter Then
            txtPassword.Focus()
        End If
    End Sub
End Class