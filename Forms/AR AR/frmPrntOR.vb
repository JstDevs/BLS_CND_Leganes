Imports System.Numerics
Imports System.Windows.Controls

Public Class frmPrntOR
    Dim dtOR, dtOR_Items, dtRFP_Items As DataTable
    Public PrintThe, strSQL As String
    'Dim loc1, loc2, loc3, loc4, loc5, loc6, loc7, loc8, loc9, loc10, loc11, loc12, loc13, loc14, loc15, loc16, loc17, loc18, loc19, loc20, loc21 As Point
    Dim clickCount As Integer = 0
    Dim Clickineso As Boolean = False

    Dim ParamStoredProcedure(0) As String


    Private Sub frmPrntOR_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Text = "Print Form"
        Select Case PrintThe
            Case "Service Invoice"
                Dim linkID As Int64 = 72720241657523530
                Dim DataType As String = "Service Invoice"
                OR_DataTable(DataType, linkID)
                ServiceInvoice_UI()
                ServiceInvoice_Visible()
                Dim ParamIndexStoredProcedure As String = "Testfield"
                ParamStoredProcedure(0) = ParamIndexStoredProcedure
            Case "Request For Payment"
                Dim linkID As Int64 = 72320241204010800
                Dim DataType As String = "Service Invoice"
                RFP_DataTable(DataType, linkID)
                RequestForPayment_UI()
                RequestForPayment_Visible()

            Case Else
                notVisible()
        End Select

    End Sub


    Private Sub OR_DataTable(DocumentType As String, linked_ID As Int64)
        strSQL = "
                    Select  [Payment Method].Name AS 'Payment Method', 
				            [Payment Terms].Name AS 'Payment Terms', 
				            Bank.Name AS 'Bank Name', 
				            [Transaction Table].[AP AR], 
				            [Transaction Table].Total, 
				            [Transaction Table].Remarks, 
				            [Transaction Table].[Invoice Date], 
				            [Transaction Table].[Invoice Number], 
                            [Transaction Table].[Customer Name]
                    from    [Transaction Table] INNER JOIN
                              [Payment Method] ON [Transaction Table].[Payment Method ID] = [Payment Method].ID INNER JOIN
                              [Payment Terms] ON [Transaction Table].[Payment Terms ID] = [Payment Terms].ID INNER JOIN
                              Bank ON [Transaction Table].[Bank ID] = Bank.ID
                    Where   [AP AR] = '" & DocumentType & "' and [Link ID] = '" & linked_ID & "'
                 "
        dtOR = funExecuteQuery(strSQL)

        subDgvItems(linked_ID)
    End Sub

    Private Sub RFP_DataTable(DocumentType As String, linked_ID As Int64)
        strSQL = "
                    SELECT      [AP AR].[Link ID], 
                                    [AP AR].[AP AR], 
                                    [Document Type].Name, 
                                    [AP AR].[Requested By], 
                                    [AP AR].[Requested Date], 
                                    [AP AR].[Reference Number], 
                                    Vendor.Name AS Expr1, 
                                    [AP AR].[Invoice Date], 
                                    [AP AR].[Customer Name], 
                                    [AP AR].[P.O. Number], 
                                    [AP AR].[D.R. Number], 
                                    [AP AR].[Billing Number], 
                                    [AP AR].[Billing Due Date], 
                                    [Payment Method].Name AS 'Payment Method', 
                                    [Payment Terms].Name AS 'Payment Terms', 
                                    [AP AR].Remarks, 
                                    [AP AR].Status, 
                                    [AP AR].Active, [AP AR].[Created By], 
                                    [AP AR].[Created Date]
                    FROM        [AP AR] INNER JOIN
                                    [Document Type] ON [AP AR].[Document Type ID] = [Document Type].ID INNER JOIN
                                    Vendor ON [AP AR].[Vendor ID] = Vendor.ID INNER JOIN
                                    [Payment Method] ON [AP AR].[Payment Method ID] = [Payment Method].ID INNER JOIN
                                    [Payment Terms] ON [AP AR].[Payment Terms ID] = [Payment Terms].ID
				    Where       [AP AR].[Link ID] = '71120241550005030'
                 "
        dtRFP_Items = funExecuteQuery(strSQL)

        subDgvItems(linked_ID)
    End Sub
    Private Sub subDgvItems(linked_ID As Int64)
        strSQL = "
                    SELECT  DISTINCT	
                            Item.Name,
                                [Transaction Items].[Link ID],
                                [Transaction Items].Quantity,
			                    [Tax Code].Code, 
			                    Cast ((([Transaction Table].Total) / (([Tax Code].Rate/100)+1)) AS numeric(18,2)) As Amount 
                    FROM    [Transaction Items] INNER JOIN
                                Item ON [Transaction Items].[Item ID] = Item.ID INNER JOIN
                                [Tax Code] ON Item.[TAX Code ID] = [Tax Code].ID INNER JOIN
                                [Transaction Table] ON [Transaction Items].[Link ID] = [Transaction Table].[Link ID]
                    WHERE   ([Transaction Items].[Link ID] = '" & linked_ID & "')

                 "
        dtOR_Items = funExecuteQuery(strSQL)
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Increment the click count
        Clickineso = Not Clickineso
        clickCount += 1





        ' Update the string based on the click count
        Select Case Clickineso
            Case True

                ' Change string to "wewoy" on the first click
                PrintThe = "Service Invoice"
                frmPrntOR_Load(Me, EventArgs.Empty)
            Case False
                ' Change string to "she she" on the second click
                PrintThe = "Request For Payment"
                frmPrntOR_Load(Me, EventArgs.Empty)
            Case Else
                ' Optional: Handle additional clicks or reset
                ' For example, reset the counter or display a default message
                ' clickCount = 0
                ' TextBox1.Text = "Default Text"
        End Select
    End Sub

    Private Sub ServiceInvoice_UI()
        If dtOR Is Nothing OrElse dtOR.Rows.Count = 0 And dtOR_Items Is Nothing OrElse dtOR_Items.Rows.Count = 0 Then
            MessageBox.Show("There is no data yet.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        Else
            lblTitle.Text = "Service Invoice"
            Label1.Text = "Invoice Number"
            Label2.Text = "Date"
            TextBox2.Text = dtOR(0)("Invoice Date")
            Label3.Text = "Agency"
            TextBox3.Enabled = True
            Label4.Text = "Fund"
            Label5.Text = "Payor"
            TextBox5.Text = dtOR(0)("Customer Name")
            Label6.Text = "Total"
            TextBox6.Text = dtOR(0)("Total")
            Label7.Text = "Payment Method"
            TextBox7.Text = dtOR(0)("Payment Method")
            Label8.Text = "Drawee Bank"
            TextBox8.Text = dtOR(0)("Bank Name")
            Label9.Text = "Number"
            DataGridView.Location = TextBox7.Location
            TextBox23.Text = dtOR(0)("Remarks")
            DataGridView.DataSource = dtOR_Items
        End If

        Me.Height = 600
    End Sub
    Private Sub RequestForPayment_UI()
        lblTitle.Text = "Request For Payment"
        Label1.Text = "Invoice Number"
        Label2.Text = "Billing Date"
        TextBox2.Text = dtOR(0)("Invoice Date")
        Label3.Text = "Billing Due Date"
        TextBox3.Text = dtRFP_Items(0)("Billing Due Date")
        Label4.Text = "Department"
        TextBox4.Enabled = True
        Label5.Text = "Fund"
        Label6.Text = "Vendor"
        TextBox6.Text = dtOR(0)("Customer Name")
        Label7.Text = "Reference No."
        TextBox7.Text = ""
        Label8.Text = "P.O. Number"
        TextBox8.Text = ""
        Label9.Text = "D.R. Number"
        TextBox9.Text = ""
        Label10.Text = "Billing Number"
        TextBox10.Text = ""
        Label11.Text = "Payment Due Date"
        TextBox11.Text = ""
        Label12.Text = "Payment Terms"
        TextBox12.Text = ""
        Label13.Text = "Payment Method"
        TextBox13.Text = ""
        Label14.Text = "Document Type"
        TextBox14.Text = ""
        Label15.Text = "Total"
        TextBox15.Text = ""

        DataGridView.Location = TextBox7.Location
        TextBox23.Text = dtOR(0)("Remarks")
        DataGridView.DataSource = dtOR_Items
        Me.Height = 710
    End Sub

    Private Sub beVisible()
        Label1.Visible = True
        Label2.Visible = True
        Label3.Visible = True
        Label4.Visible = True
        Label5.Visible = True
        Label6.Visible = True
        Label7.Visible = True
        Label8.Visible = True
        Label9.Visible = True
        Label10.Visible = True
        Label11.Visible = True
        Label12.Visible = True
        Label13.Visible = True
        Label14.Visible = True
        Label15.Visible = True
        Label16.Visible = True
        Label17.Visible = True
        Label18.Visible = True
        Label19.Visible = True
        Label20.Visible = True
        Label21.Visible = True
        Label22.Visible = True
        Label23.Visible = True
        TextBox1.Visible = True
        TextBox2.Visible = True
        TextBox3.Visible = True
        TextBox4.Visible = True
        TextBox5.Visible = True
        TextBox6.Visible = True
        TextBox7.Visible = True
        TextBox8.Visible = True
        TextBox9.Visible = True
        TextBox10.Visible = True
        TextBox11.Visible = True
        TextBox12.Visible = True
        TextBox13.Visible = True
        TextBox14.Visible = True
        TextBox15.Visible = True
        TextBox16.Visible = True
        TextBox17.Visible = True
        TextBox18.Visible = True
        TextBox19.Visible = True
        TextBox20.Visible = True
        TextBox21.Visible = True
        TextBox22.Visible = True
        TextBox23.Visible = True
    End Sub
    Private Sub ServiceInvoice_Visible()
        Panel1.Visible = True
        Panel2.Visible = True
        Panel3.Visible = True
        Panel4.Visible = True
        Panel5.Visible = True
        Panel6.Visible = True
        Panel7.Visible = True
        Panel8.Visible = True
        Panel9.Visible = True
        Panel10.Visible = False
        Panel11.Visible = False
        Panel12.Visible = False
        Panel13.Visible = False
        Panel14.Visible = False
        Panel15.Visible = False
        Panel16.Visible = False
        Panel17.Visible = False
        Panel18.Visible = False
        Panel19.Visible = False
        Panel20.Visible = False
        Panel21.Visible = False
        Panel22.Visible = False
        Panel23.Visible = True

        ' Sync the visibility of Labels and TextBoxes
        syncLabelVisibility()
        syncTextBoxVisibility()
    End Sub
    Private Sub RequestForPayment_Visible()
        Panel1.Visible = True
        Panel2.Visible = True
        Panel3.Visible = True
        Panel4.Visible = True
        Panel5.Visible = True
        Panel6.Visible = True
        Panel7.Visible = True
        Panel8.Visible = True
        Panel9.Visible = True
        Panel10.Visible = True
        Panel11.Visible = True
        Panel12.Visible = True
        Panel13.Visible = True
        Panel14.Visible = True
        Panel15.Visible = False
        Panel16.Visible = False
        Panel17.Visible = False
        Panel18.Visible = False
        Panel19.Visible = False
        Panel20.Visible = False
        Panel21.Visible = False
        Panel22.Visible = False
        Panel23.Visible = True
        syncLabelVisibility()
        syncTextBoxVisibility()
    End Sub



    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Select Case PrintThe
            Case "Service Invoice"
                Cursor = Cursors.WaitCursor
                Dim strStoredProcedure() As String = {ParamStoredProcedure(0)}
                Dim strSqlParameter() As String = {"@LinkID"}
                Dim strDataType() As String = {"BigInt"}
                Dim strDataValue() As String = {dtOR_Items(0)("Link ID")}
                Dim strReport() As String = {"Service_Invoice_Report2.rpt"}
                subPrint(strStoredProcedure, strSqlParameter, strDataType, strDataValue, strReport, "frmPrntOR")
                Cursor = Cursors.Default
        End Select
    End Sub



    Private Sub notVisible()
        Label1.Visible = False
        Label2.Visible = False
        Label3.Visible = False
        Label4.Visible = False
        Label5.Visible = False
        Label6.Visible = False
        Label7.Visible = False
        Label8.Visible = False
        Label9.Visible = False
        Label10.Visible = False
        Label11.Visible = False
        Label12.Visible = False
        Label13.Visible = False
        Label14.Visible = False
        Label15.Visible = False
        Label16.Visible = False
        Label17.Visible = False
        Label18.Visible = False
        Label19.Visible = False
        Label20.Visible = False
        Label21.Visible = False
        Label22.Visible = False
        Label23.Visible = False
        syncTextBoxVisibility()


    End Sub
    'Private Sub getLocation()
    '    loc1 = Label1.Location
    '    loc2 = Label2.Location
    '    loc3 = Label3.Location
    '    loc4 = Label4.Location
    '    loc5 = Label5.Location
    '    loc6 = Label6.Location
    '    loc7 = Label7.Location
    '    loc8 = Label8.Location
    '    loc9 = Label9.Location
    '    loc10 = Label10.Location
    '    loc11 = Label11.Location
    '    loc12 = Label12.Location
    '    loc13 = Label13.Location
    '    loc14 = Label14.Location
    '    loc15 = Label15.Location
    '    loc16 = Label16.Location
    '    loc17 = Label17.Location
    '    loc18 = Label18.Location
    '    loc19 = Label19.Location
    '    loc20 = Label20.Location
    '    loc21 = Label21.Location
    'End Sub
    Private Sub syncTextBoxVisibility()
        TextBox1.Visible = Panel1.Visible
        TextBox2.Visible = Panel2.Visible
        TextBox3.Visible = Panel3.Visible
        TextBox4.Visible = Panel4.Visible
        TextBox5.Visible = Panel5.Visible
        TextBox6.Visible = Panel6.Visible
        TextBox7.Visible = Panel7.Visible
        TextBox8.Visible = Panel8.Visible
        TextBox9.Visible = Panel9.Visible
        TextBox10.Visible = Panel10.Visible
        TextBox11.Visible = Panel11.Visible
        TextBox12.Visible = Panel12.Visible
        TextBox13.Visible = Panel13.Visible
        TextBox14.Visible = Panel14.Visible
        TextBox15.Visible = Panel15.Visible
        TextBox16.Visible = Panel16.Visible
        TextBox17.Visible = Panel17.Visible
        TextBox18.Visible = Panel18.Visible
        TextBox19.Visible = Panel19.Visible
        TextBox20.Visible = Panel20.Visible
        TextBox21.Visible = Panel21.Visible
        TextBox22.Visible = Panel22.Visible
        TextBox23.Visible = Panel23.Visible
    End Sub

    Private Sub syncLabelVisibility()
        Label1.Visible = Panel1.Visible
        Label2.Visible = Panel2.Visible
        Label3.Visible = Panel3.Visible
        Label4.Visible = Panel4.Visible
        Label5.Visible = Panel5.Visible
        Label6.Visible = Panel6.Visible
        Label7.Visible = Panel7.Visible
        Label8.Visible = Panel8.Visible
        Label9.Visible = Panel9.Visible
        Label10.Visible = Panel10.Visible
        Label11.Visible = Panel11.Visible
        Label12.Visible = Panel12.Visible
        Label13.Visible = Panel13.Visible
        Label14.Visible = Panel14.Visible
        Label15.Visible = Panel15.Visible
        Label16.Visible = Panel16.Visible
        Label17.Visible = Panel17.Visible
        Label18.Visible = Panel18.Visible
        Label19.Visible = Panel19.Visible
        Label20.Visible = Panel20.Visible
        Label21.Visible = Panel21.Visible
        Label22.Visible = Panel22.Visible
        Label23.Visible = Panel23.Visible
    End Sub
    Friend WithEvents txtSearch As TextBox
End Class