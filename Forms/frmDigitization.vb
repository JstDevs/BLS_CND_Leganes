Imports System.Resources

Public Class frmDigitization
    Private Sub frmDigitization_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        subReadConfig()

        frmLoad()
    End Sub

    Private Sub frmLoad()

        Dim resourcesManager = ResourceManager.GetInstance()

        If Panel1 IsNot Nothing Then
            Panel1.BackgroundImage = resourcesManager.activeBackground
            Panel1.BackgroundImageLayout = ImageLayout.Stretch
        End If


        Me.Text = "Collection and Disbursement"

        BackgroundColor()

        MenuStrip1.Visible = False


        SettingsToolStripMenuItem.Visible = False
        DepartmentToolStripMenuItem.Visible = False
        SubdepartmentToolStripMenuItem.Visible = False

        UserSetingsToolStripMenuItem.Visible = False
        UserAccessToolStripMenuItem1.Visible = False
        UserToolStripMenuItem1.Visible = False

        LocationSettingsToolStripMenuItem.Visible = False
        BarangayToolStripMenuItem.Visible = False
        MunicipalityToolStripMenuItem.Visible = False
        RegionToolStripMenuItem.Visible = False

        AccountingSettingsToolStripMenuItem.Visible = False
        BankToolStripMenuItem.Visible = False
        BankToolStripMenuItem1.Visible = False
        CurrencyToolStripMenuItem.Visible = False
        DocumentDetailsToolStripMenuItem.Visible = False
        DocumentTypeToolStripMenuItem.Visible = False
        DocumentTypeCategoryToolStripMenuItem.Visible = False
        TransactionSettingsToolStripMenuItem.Visible = False
        ItemListToolStripMenuItem.Visible = False
        ItemUnitsToolStripMenuItem.Visible = False

        ProjectToolStripMenuItem1.Visible = False
        FinancialStatementToolStripMenuItem1.Visible = False
        FiscalYearToolStripMenuItem1.Visible = False
        TaxCodeToolStripMenuItem1.Visible = False
        ModeOfPaymentToolStripMenuItem.Visible = False
        PaymentTermsToolStripMenuItem1.Visible = False
        IndustryToolStripMenuItem1.Visible = False
        LGUMaintenanceToolStripMenuItem.Visible = False
        ChartOfAccountSettingsToolStripMenuItem.Visible = False
        ChartOfAccountsToolStripMenuItem2.Visible = False

        VendorSettingsToolStripMenuItem.Visible = False
        VendorDetailsToolStripMenuItem1.Visible = False
        VendorCustomerTypeToolStripMenu.Visible = False
        VendorTypeToolStripMenu.Visible = False

        EmployeeToolStripMenuItem2.Visible = False
        EmployeeDetailsToolStripMenuItem.Visible = False
        EmploymentStatusToolStripMenuItem1.Visible = False
        NationalityToolStripMenuItem1.Visible = False
        PositionToolStripMenuItem1.Visible = False
        CustomerToolStripMenuItem1.Visible = False
        DisbursementToolStripMenuItem.Visible = False
        DisbursementVoucherToolStripMenuItem.Visible = False
        ObligationRequestToolStripMenuItem.Visible = False
        TravelOrderToolStripMenuItem.Visible = False
        JournalEntryVoucherToolStripMenuItem.Visible = False
        CollectionsToolStripMenuItem.Visible = False
        CommunityTaxToolStripMenuItem.Visible = False
        GeneralServiceInvoiceToolStripMenuItem1.Visible = False
        BurialServiceInvoiceToolStripMenuItem.Visible = False
        MarriageServiceInvoiceToolStripMenuItem.Visible = False
        ApplicationsToolStripMenuItem.Visible = False
        BusinessPermitToolStripMenuItem.Visible = False
        ChequeGeneratorToolStripMenuItem.Visible = False
        BudgetToolStripMenuItem1.Visible = False
        BudgetDetailsToolStripMenuItem2.Visible = False
        BudgetAllotmentToolStripMenuItem.Visible = False
        BudgetSummaryToolStripMenuItem3.Visible = False
        BudgetSupplementalToolStripMenuItem.Visible = False
        BudgetTransferToolStripMenuItem.Visible = False
        BudgetReportToolStripMenuItem.Visible = False
        FundsToolStripMenuItem1.Visible = False

        RealPropertySettingsToolStripMenuItem.Visible = False
        RealPropertyTaxToolStripMenuItem.Visible = False
        TaxDeclarationToolStripMenuItem.Visible = False
        BaseUnitValueToolStripMenuItem.Visible = False
        GeneralServiceInvoiceToolStripMenuItem1.Visible = False
        PropertyClassificationToolStripMenuItem.Visible = False
        CheckCashJournalsToolStripMenuItem.Visible = False
        GeneralJournalToolStripMenuItem.Visible = False
        ConsolidatedStatementToolStripMenuItem.Visible = False
        CashbookToolStripMenuItem.Visible = False

        ReportsToolStripMenuItem.Visible = False
        GeneralLedgerToolStripMenuItem.Visible = False
        SubsidiaryLedgerToolStripMenuItem.Visible = False
        TrialBalanceToolStripMenuItem.Visible = False
        InvoiceChargeAccountsToolStripMenuItem.Visible = False
        ProvinceToolStripMenuItem.Visible = False
        FundTransferToolStripMenuItem.Visible = False
        ConsolidatedFinancialStatementPositionToolStripMenuItem.Visible = False
        StatementOfFinancialPositionToolStripMenuItem.Visible = False
        StatementOfAppropriationsAllotmentObligationBalancesToolStripMenuItem.Visible = False
        BeginningBalanceToolStripMenuItem.Visible = False
        CommunityTaxCorporationToolStripMenuItem.Visible = False

        BIRReportsToolStripMenuItem.Visible = False
        BIRToolStripMenuItem.Visible = False
        PurchaseRequestToolStripMenuItem.Visible = False
        frmLogin.MdiParent = Me
        frmLogin.Show()
    End Sub


    Private Sub ShowForm(formType As Type, formForm As Form, formName As String, accessCode As Integer)
        If funAccess(accessCode, "[View]") Then
            For Each child As Form In Me.MdiChildren
                If child IsNot Me Then
                    If Not child.GetType() = formType Then
                        child.Close()
                    End If
                End If
            Next

            formForm.MdiParent = Me
            formForm.StartPosition = FormStartPosition.CenterScreen
            formForm.Dock = DockStyle.Fill
            formForm.Show()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub ShowFormWithoutClosing(formForm As Form, formName As String, accessCode As Integer)
        If funAccess(accessCode, "[View]") Then
            formForm.MdiParent = Me
            formForm.StartPosition = FormStartPosition.CenterScreen
            formForm.BringToFront()
            formForm.Show()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub BackgroundColor()
        Dim child As Control
        For Each child In Me.Controls
            If TypeOf child Is MdiClient Then
                child.BackColor = Color.WhiteSmoke
                Exit For
            End If
        Next
        child = Nothing
    End Sub

    Private Sub frmDigitization_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If MessageBox.Show("Exit application?", "System Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
        Else
            End
        End If
    End Sub

    Private Sub ExitApplicationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitApplicationToolStripMenuItem.Click
        Close()
    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        For Each frmClose As Form In Me.MdiChildren


            frmClose.Dispose()
        Next

        frmLoad()
    End Sub

    Private Sub ChangePasswordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChangePasswordToolStripMenuItem.Click
        frmChangePassword.BringToFront()
        frmChangePassword.MdiParent = Me
        frmChangePassword.Show()
    End Sub

    Private Sub UserToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UserToolStripMenuItem1.Click
        'ShowForm(GetType(frmUser), frmUser, "User", 1)
        ShowFormWithoutClosing(frmUser, "User", 1)
    End Sub

    Private Sub UserAccessToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UserAccessToolStripMenuItem1.Click
        ShowForm(GetType(frmUserAccess), frmUserAccess, "UserAccess", 2)
    End Sub

    Private Sub DepartmentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DepartmentToolStripMenuItem.Click
        'ShowForm(GetType(frmDepartment), frmDepartment, "Department", 3)
        ShowFormWithoutClosing(frmDepartment, "Department", 3)
    End Sub

    Private Sub ApprovalMatrixToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ApprovalMatrixToolStripMenuItem.Click
        ShowForm(GetType(frmApprovalMatrix), frmApprovalMatrix, "ApprovalMatrix", 4)
    End Sub
    Private Sub SubdepartmentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SubdepartmentToolStripMenuItem.Click
        'ShowForm(GetType(frmSubdepartment), frmSubdepartment, "Subdepartment", 5)
        ShowFormWithoutClosing(frmSubdepartment, "Subdepartment", 5)
    End Sub



    Private Sub BarangayToolStripMenuItem_Click_2(sender As Object, e As EventArgs) Handles BarangayToolStripMenuItem.Click
        'ShowForm(GetType(frmBarangay), frmBarangay, "Barangay", 6)
        ShowFormWithoutClosing(frmBarangay, "Barangay", 6)

    End Sub

    Private Sub MunicipalityToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MunicipalityToolStripMenuItem.Click
        'ShowForm(GetType(frmMunicipality), frmMunicipality, "Municipality", 7)
        ShowFormWithoutClosing(frmMunicipality, "Municipality", 7)
    End Sub

    Private Sub RegionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegionToolStripMenuItem.Click
        'ShowForm(GetType(frmRegion), frmRegion, "Region", 8)
        ShowFormWithoutClosing(frmRegion, "Region", 8)
    End Sub


    Private Sub LGUMaintenanceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LGUMaintenanceToolStripMenuItem.Click
        'ShowForm(GetType(frmLGUMaintenance), frmLGUMaintenance, "LGUMaintenance", 9)
        ShowFormWithoutClosing(frmLGUMaintenance, "LGUMaintenance", 9)

    End Sub

    Private Sub BankToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles BankToolStripMenuItem1.Click
        ShowForm(GetType(frmBank), frmBank, "Bank", 10)
    End Sub

    Private Sub CurrencyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CurrencyToolStripMenuItem.Click
        'ShowForm(GetType(frmCurrency), frmCurrency, "Currency", 11)
        ShowFormWithoutClosing(frmCurrency, "Currency", 11)
    End Sub

    Private Sub DocumentTypeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DocumentTypeToolStripMenuItem.Click
        'ShowForm(GetType(frmDocumentType), frmDocumentType, "DocumentType", 12)
        ShowFormWithoutClosing(frmDocumentType, "DocumentType", 12)
    End Sub

    Private Sub DocumentTypeCategoryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DocumentTypeCategoryToolStripMenuItem.Click
        'ShowForm(GetType(frmDocumentTypeCategory), frmDocumentTypeCategory, "DocumentTypeCategory", 13)
        ShowFormWithoutClosing(frmDocumentTypeCategory, "DocumentTypeCategory", 13)
    End Sub

    Private Sub ItemListToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ItemListToolStripMenuItem.Click
        ShowForm(GetType(frmItem), frmItem, "Item", 14)
    End Sub

    Private Sub ItemUnitsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ItemUnitsToolStripMenuItem.Click
        'ShowForm(GetType(frmItemUnit), frmItemUnit, "ItemUnits", 15)
        ShowFormWithoutClosing(frmItemUnit, "ItemUnits", 15)
    End Sub
    Private Sub ProjectToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ProjectToolStripMenuItem1.Click
        'ShowForm(GetType(frmProject), frmProject, "Project", 16)
    End Sub

    Private Sub FinancialStatementToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles FinancialStatementToolStripMenuItem1.Click
        'ShowForm(GetType(frmFinancialStatement), frmFinancialStatement, "FinancialStatement", 17)
        ShowFormWithoutClosing(frmFinancialStatement, "FinancialStatement", 17)
    End Sub
    Private Sub FiscalYearToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles FiscalYearToolStripMenuItem1.Click
        'ShowForm(GetType(frmFiscalYear), frmFiscalYear, "FiscalYear", 18)
        ShowFormWithoutClosing(frmFiscalYear, "FiscalYear", 18)
    End Sub

    Private Sub TaxCodeToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles TaxCodeToolStripMenuItem1.Click
        ShowForm(GetType(frmTaxCode), frmTaxCode, "TaxCode", 19)
    End Sub
    Private Sub ModeOfPaymentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ModeOfPaymentToolStripMenuItem.Click
        'ShowForm(GetType(frmPaymentMethod), frmPaymentMethod, "ModeOfPayment", 20)
        ShowFormWithoutClosing(frmPaymentMethod, "ModeOfPayment", 20)
    End Sub
    Private Sub PaymentTermsToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PaymentTermsToolStripMenuItem1.Click
        'ShowForm(GetType(frmPaymentTerms), frmPaymentTerms, "PaymentTerms", 21)
        ShowFormWithoutClosing(frmPaymentTerms, "PaymentTerms", 21)
    End Sub
    Private Sub IndustryToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles IndustryToolStripMenuItem1.Click
        'ShowForm(GetType(frmIndustryType), frmIndustryType, "IndustryType", 22)
        ShowFormWithoutClosing(frmIndustryType, "IndustryType", 22)
    End Sub
    Private Sub ChartOfAccountsToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ChartOfAccountsToolStripMenuItem2.Click
        ShowForm(GetType(frmChartofAccounts), frmChartofAccounts, "ChartofAccounts", 23)
    End Sub
    Private Sub VendorDetailsToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles VendorDetailsToolStripMenuItem1.Click
        ShowForm(GetType(frmVendor), frmVendor, "Vendor", 24)
    End Sub
    Private Sub EmployeeDetailsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EmployeeDetailsToolStripMenuItem.Click
        ShowForm(GetType(frmEmployee), frmEmployee, "EmployeeDetails", 25)
    End Sub
    Private Sub CustomerToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CustomerToolStripMenuItem1.Click
        ShowForm(GetType(frmCustomer), frmCustomer, "Customer", 26)
    End Sub

    Private Sub ObligationRequestToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ObligationRequestToolStripMenuItem.Click
        ShowForm(GetType(frmObligation), frmObligation, "ObligationRequest", 27)
    End Sub

    Private Sub DisbursementVoucherToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DisbursementVoucherToolStripMenuItem.Click
        ShowForm(GetType(frmDisbursementVoucher), frmDisbursementVoucher, "DisbursementVoucher", 28)
    End Sub
    Private Sub TravelOrderToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TravelOrderToolStripMenuItem.Click
        ShowForm(GetType(frmTravelOrder), frmTravellingOrder, "TravelOrder", 29)
    End Sub
    Private Sub JournalEntryVoucherToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles JournalEntryVoucherToolStripMenuItem.Click
        ShowForm(GetType(frmJournalEntryVouchers), frmJournalEntryVouchers, "JournalEntryVoucher", 30)
    End Sub

    Private Sub CommunityTaxToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CommunityTaxToolStripMenuItem.Click
        ShowForm(GetType(frmCommunityTaxCertificate), frmCommunityTaxCertificate, "CommunityTaxCertificate", 31)

    End Sub

    Private Sub GeneralServiceInvoiceToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles GeneralServiceInvoiceToolStripMenuItem1.Click
        ShowForm(GetType(frmGeneralOR), frmGeneralOR, "GeneralServiceInvoice", 32)
    End Sub

    Private Sub BurialServiceInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BurialServiceInvoiceToolStripMenuItem.Click
        ShowForm(GetType(frmBurialOR), frmBurialOR, "BurialServiceInvoice", 33)
    End Sub

    Private Sub MarriageServiceInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MarriageServiceInvoiceToolStripMenuItem.Click
        ShowForm(GetType(frmMarriageOR), frmMarriageOR, "MarriageServiceInvoice", 34)
    End Sub
    Private Sub BusinessPermitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BusinessPermitToolStripMenuItem.Click
        ShowForm(GetType(frmBusinessApplication), frmBusinessApplication, "BusinessPermit", 35)
    End Sub

    Private Sub ChequeGeneratorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChequeGeneratorToolStripMenuItem.Click
        ShowForm(GetType(frmCheque), frmCheque, "ChequeGenerator", 36)
    End Sub

    Private Sub BudgetToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles BudgetDetailsToolStripMenuItem2.Click
        ShowForm(GetType(frmBudget), frmBudget, "BudgetDetails", 37)
    End Sub

    Private Sub BudgetAllotmentToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles BudgetAllotmentToolStripMenuItem.Click
        ShowForm(GetType(frmBudgetAllotment), frmBudgetAllotment, "BudgetAllotment", 38)
    End Sub
    Private Sub BudgetSummaryToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles BudgetSummaryToolStripMenuItem3.Click
        ShowForm(GetType(frmBudgetSummary), frmBudgetSummary, "BudgetSummary", 39)
    End Sub

    Private Sub BudgetSupplementalToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles BudgetSupplementalToolStripMenuItem.Click
        ShowForm(GetType(frmBudgetSupplemental), frmBudgetSupplemental, "BudgetSupplemental", 40)
    End Sub

    Private Sub BudgetTransferToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles BudgetTransferToolStripMenuItem.Click
        ShowForm(GetType(frmBudgetTransfer), frmBudgetTransfer, "BudgetTransfer", 41)
    End Sub

    Private Sub FundsToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles FundsToolStripMenuItem1.Click
        ShowForm(GetType(frmFunds), frmFunds, "Funds", 42)
    End Sub

    Private Sub EmploymentStatusToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles EmploymentStatusToolStripMenuItem1.Click
        'ShowForm(GetType(frmEmploymentStatus), frmEmploymentStatus, "EmployementStatus", 25)
        ShowFormWithoutClosing(frmEmploymentStatus, "EmployementStatus", 25)
    End Sub

    Private Sub NationalityToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles NationalityToolStripMenuItem1.Click
        'ShowForm(GetType(frmNationality), frmNationality, "Nationality", 25)
        ShowFormWithoutClosing(frmNationality, "Nationality", 25)
    End Sub

    Private Sub PositionToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PositionToolStripMenuItem1.Click
        'ShowForm(GetType(frmPosition), frmPosition, "Position", 25)
        ShowFormWithoutClosing(frmPosition, "Position", 25)
    End Sub

    Private Sub VendorCustomerTypeToolStripMenu_Click(sender As Object, e As EventArgs) Handles VendorCustomerTypeToolStripMenu.Click
        'ShowForm(GetType(frmVendorCustomerType), frmVendorCustomerType, "VendorCustomerType", 24)
        ShowFormWithoutClosing(frmVendorCustomerType, "VendorCustomerType", 24)
    End Sub

    Private Sub VendorTypeToolStripMenu_Click(sender As Object, e As EventArgs) Handles VendorTypeToolStripMenu.Click
        'ShowForm(GetType(frmVendorType), frmVendorType, "VendorType", 24)
        ShowFormWithoutClosing(frmVendorType, "VendorType", 24)
    End Sub

    Private Sub AccountTypeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AccountTypeToolStripMenuItem.Click
        'ShowForm(GetType(frmAccountType), frmAccountType, "AccountType", 23)
        ShowFormWithoutClosing(frmAccountType, "AccountType", 23)
    End Sub

    Private Sub MajorAccountGroupToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MajorAccountGroupToolStripMenuItem.Click
        'ShowForm(GetType(frmAccountSubType), frmAccountSubType, "AccountSubType", 23)
        ShowFormWithoutClosing(frmAccountSubType, "AccountSubType", 23)
    End Sub

    Private Sub SubMajorAccountGroupToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SubMajorAccountGroupToolStripMenuItem.Click
        'ShowForm(GetType(frmAccountCategory), frmAccountCategory, "AccountCategory", 23)
        ShowFormWithoutClosing(frmAccountCategory, "AccountCategory", 23)
    End Sub

    Private Sub RealPropertyTaxToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RealPropertyTaxToolStripMenuItem.Click
        ShowForm(GetType(RPTOR), RPTOR, "RealPropertyTax", 43)
    End Sub

    Private Sub TaxDeclarationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TaxDeclarationToolStripMenuItem.Click
        ShowForm(GetType(frmTaxDeclaration), frmTaxDeclaration, "TaxDeclaration", 44)
    End Sub

    Private Sub BaseUnitValueToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BaseUnitValueToolStripMenuItem.Click
        ShowForm(GetType(frmBaseUnitValue), frmBaseUnitValue, "BaseUnitValue", 45)

    End Sub

    Private Sub GeneralToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GeneralToolStripMenuItem.Click
        ShowForm(GetType(frmGeneralRevision), frmGeneralRevision, "GeneralRevision", 46)

    End Sub

    Private Sub PropertyClassificationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PropertyClassificationToolStripMenuItem.Click
        If funAccess(47, "[View]") Then
            frmPropertyClassification.BringToFront()
            frmPropertyClassification.MdiParent = Me
            frmPropertyClassification.Show()
        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub CheckCashJournalsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CheckCashJournalsToolStripMenuItem.Click
        ShowForm(GetType(frmCheckCashJournal), frmCheckCashJournal, "CheckCashJournals", 48)
    End Sub

    Private Sub GeneralJournalToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GeneralJournalToolStripMenuItem.Click
        ShowForm(GetType(frmGeneralJournal), frmGeneralJournal, "GeneralJournal", 49)
    End Sub

    Private Sub ConsolidatedStatementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConsolidatedStatementToolStripMenuItem.Click
        ShowForm(GetType(frmSCBAA), frmSCBAA, "StatementOfComparison", 50)
    End Sub

    Private Sub CashbookToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CashbookToolStripMenuItem.Click
        ShowForm(GetType(frmCashbook), frmCashbook, "CashBook", 51)
    End Sub

    Private Sub GeneralLedgerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GeneralLedgerToolStripMenuItem.Click
        ShowForm(GetType(frmGeneralLedger), frmGeneralLedger, "GeneralLedger", 52)
    End Sub

    Private Sub SubsidiaryLedgerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SubsidiaryLedgerToolStripMenuItem.Click

        ShowForm(GetType(frmSubsidiaryLedger), frmSubsidiaryLedger, "SubsidiaryLedger", 53)
    End Sub

    Private Sub TrialBalanceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TrialBalanceToolStripMenuItem.Click
        ShowForm(GetType(frmTrialBalance), frmTrialBalance, "TrialBalance", 54)
    End Sub

    Private Sub InvoiceChargeAccountsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InvoiceChargeAccountsToolStripMenuItem.Click
        'ShowForm(GetType(frmInvoiceAccounts), frmInvoiceAccounts, "InvoiceChargeAccounts", 55)
        ShowFormWithoutClosing(frmInvoiceAccounts, "InvoiceChargeAccounts", 55)
    End Sub

    Private Sub ProfileToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProfileToolStripMenuItem.Click
        frmDashboard.MdiParent = Me
        frmDashboard.BringToFront()
        frmDashboard.Show()
    End Sub

    Private Sub FundTransferToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FundTransferToolStripMenuItem.Click
        ShowForm(GetType(frmFundTransfer), frmFundTransfer, "FundTransfer", 57)

    End Sub

    Private Sub ProvinceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProvinceToolStripMenuItem.Click
        'ShowForm(GetType(frmProvince), frmProvince, "Province", 56)
        ShowFormWithoutClosing(frmProvince, "Province", 56)
    End Sub

    Private Sub ConsolidatedFinancialStatementPositionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConsolidatedFinancialStatementPositionToolStripMenuItem.Click
        ShowForm(GetType(frmConsolidatedFSP), frmConsolidatedFSP, "ConsolidatedComparison", 58)
    End Sub

    Private Sub StatementOfFinancialPositionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StatementOfFinancialPositionToolStripMenuItem.Click
        If funAccess(59, "[View]") Then
            frmFinancialPosition.BringToFront()
            frmFinancialPosition.MdiParent = Me
            frmFinancialPosition.Show()

        Else
            MessageBox.Show("Access denied!", "System Message", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub StatementOfAppropriationsAllotmentObligationBalancesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StatementOfAppropriationsAllotmentObligationBalancesToolStripMenuItem.Click
        ShowForm(GetType(frmSAAOB), frmSAAOB, "StatementOfAppropriation", 60)
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles BIRToolStripMenuItem.Click

        ShowForm(GetType(frm2307), frm2307, "2307", 61)
    End Sub

    Private Sub BudgetReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BudgetReportToolStripMenuItem.Click
        ShowForm(GetType(frmBudgetReport), frmBudgetReport, "BudgetReport", 63)
    End Sub

    Private Sub BeginningBalanceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BeginningBalanceToolStripMenuItem.Click
        ShowForm(GetType(frmBeginningBalance), frmBeginningBalance, "BeginningBalance", 62)
    End Sub

    Private Sub CommunityTaxCorporationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CommunityTaxCorporationToolStripMenuItem.Click
        ShowForm(GetType(frmCommunityTaxCorp), frmCommunityTaxCorp, "CommunityTaxCorp", 64)
    End Sub

    Private Sub PurchaseRequestToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PurchaseRequestToolStripMenuItem.Click
        ShowForm(GetType(frmPurchaseRequest), frmPurchaseRequest, "PurchaseRequest", 65)
    End Sub

    Private Sub CollectionReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CollectionReportToolStripMenuItem.Click
        ShowForm(GetType(frmCollectionReport), frmCollectionReport, "CollectionReport", 52)
    End Sub

    Private Sub SubFundsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SubFundsToolStripMenuItem.Click
        ShowForm(GetType(frmSubFund), frmSubFund, "SubFund", 42)
    End Sub

    Private Sub PublicMarketTicketingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PublicMarketTicketingToolStripMenuItem.Click
        ShowForm(GetType(frmPublicMarketTicket), frmPublicMarketTicket, "PublicMarketTicketing", 66)
    End Sub

    Private Sub PPECategoryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PPECategoriesToolStripMenuItem.Click
        'ShowForm(GetType(frmPPECategory), frmPPECategory, "PPECategories", 67)
        ShowFormWithoutClosing(frmPPECategory, "PPECategories", 67)
    End Sub

    Private Sub PPEListToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PPEListToolStripMenuItem.Click
        ShowForm(GetType(frmPPEList), frmPPEList, "PPEList", 67)
    End Sub

    Private Sub PPESupplierToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PPESuppliersToolStripMenuItem.Click
        'ShowForm(GetType(frmPPESupplier), frmPPESupplier, "PPESuppliers", 67)
        ShowFormWithoutClosing(frmPPESupplier, "PPESuppliers", 67)
    End Sub
    Private Sub FundUtilizationRequestToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FundUtilizationRequestToolStripMenuItem.Click
        ShowForm(GetType(frmFURS), frmFURS, "FundUtilizationRequest", 68)
    End Sub

    Private Sub ProjectDetailsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProjectDetailsToolStripMenuItem.Click
        ShowFormWithoutClosing(frmProject, "Project", 16)
    End Sub

    Private Sub ProjectTypeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProjectTypeToolStripMenuItem.Click
        ShowFormWithoutClosing(frmProjectType, "Project Type", 16)
    End Sub

    Private Sub ReportOfChecksIssuedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReportOfChecksIssuedToolStripMenuItem.Click
        ShowForm(GetType(frmRCI), frmRCI, "ReportChecksIssued", 36)
    End Sub
End Class