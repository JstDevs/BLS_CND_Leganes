Imports System.Drawing.Text

Public Class frmChqBLS

    Private Sub frmChqBLS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPayToTheOrderOf.BackColor = Me.BackColor
        txtPeso.BackColor = Me.BackColor



        Label14.Text = ("||""0000507313||""01035-0533|:001802103715||""" + " " + "000")
        ' Load and apply the MICR E-13B font
        Dim pfc As New PrivateFontCollection()


        ' Set the font to the Label


        ' Add the Label to the form
        Me.Controls.Add(Label14)
    End Sub

    Private Sub lblAccntNo_Click(sender As Object, e As EventArgs) Handles lblAccntNo.Click

    End Sub





    ' LINE FOR TEXTBOX METHOD
    public Sub Line(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        DrawLineBasedOnTextBox(e.Graphics, txtPayToTheOrderOf)
        DrawLineBasedOnTextBox(e.Graphics, txtPeso)
        DrawLineBasedOnPictureBox(e.Graphics, PictureBox3)
        DrawLineBasedOnPictureBox(e.Graphics, PictureBox4)
    End Sub




    'LINE FOR TEXTBOX METHOD
    'DRAW A LINE DEPENDS ON HOW LONG is YOUR TEXTBOX
    Public Sub DrawLineBasedOnPictureBox(g As Graphics, textBox As PictureBox)
        ' Create a pen to draw the line
        Dim myPen As New Pen(Color.Black, 2)

        ' Define the starting and ending points of the bottom border
        Dim startPoint As New Point(textBox.Location.X, textBox.Location.Y + textBox.Height)
        Dim endPoint As New Point(textBox.Location.X + textBox.Width, textBox.Location.Y + textBox.Height)

        ' Draw the bottom border
        g.DrawLine(myPen, startPoint, endPoint)

        ' Dispose of the pen
        myPen.Dispose()
    End Sub
    Private Sub DrawLineBasedOnTextBox(g As Graphics, textBox As TextBox)
        ' Create a pen to draw the line
        Dim myPen As New Pen(Color.Black, 2)

        ' Define the starting and ending points of the bottom border
        Dim startPoint As New Point(textBox.Location.X, textBox.Location.Y + textBox.Height)
        Dim endPoint As New Point(textBox.Location.X + textBox.Width, textBox.Location.Y + textBox.Height)

        ' Draw the bottom border
        g.DrawLine(myPen, startPoint, endPoint)

        ' Dispose of the pen
        myPen.Dispose()
    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click

    End Sub
End Class