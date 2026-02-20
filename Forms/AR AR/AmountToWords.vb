Public Class AmountToWords
    Public Shared Function ConvertAmountToWords(a As Decimal)
        Dim amountPaid As Decimal
        Dim LabelText As String
        If Decimal.TryParse(a, amountPaid) Then
            LabelText = NumberToWords(amountPaid)
            Return LabelText
        Else
            LabelText = String.Empty
            Return LabelText
        End If
    End Function
    Private Shared Function NumberToWords(amount As Decimal) As String

        Dim integerPart As Integer = Math.Floor(amount)
        Dim decimalPart As Integer = Math.Round((amount - integerPart) * 100)


        Dim words As String = ConvertIntegerToWords(integerPart) & " pesos"


        If decimalPart > 0 Then
            words &= " and " & ConvertIntegerToWords(decimalPart) & " centavos"
        End If

        Return words
    End Function
    Private Shared Function ConvertIntegerToWords(number As Integer) As String
        Dim words As String = String.Empty

        If number = 0 Then
            Return "zero"
        End If

        If number < 0 Then
            Return "minus " & ConvertIntegerToWords(Math.Abs(number))
        End If

        Dim unitsMap() As String = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"}
        Dim tensMap() As String = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"}


        If (number \ 1000000000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000000000) & " million "
            number = number Mod 1000000000
        End If

        If (number \ 1000) > 0 Then
            words &= ConvertIntegerToWords(number \ 1000) & " thousand "
            number = number Mod 1000
        End If

        If (number \ 100) > 0 Then
            words &= ConvertIntegerToWords(number \ 100) & " hundred "
            number = number Mod 100
        End If



        If number > 0 Then
            If words <> String.Empty Then
                words &= "and "
            End If

            If number < 20 Then
                words &= unitsMap(number)
            Else
                words &= tensMap(number \ 10)
                If (number Mod 10) > 0 Then
                    words &= "-" & unitsMap(number Mod 10)
                End If
            End If
        End If

        Return words
    End Function
End Class
