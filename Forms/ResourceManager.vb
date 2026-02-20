Public Class ResourceManager
    Private Shared _instance As ResourceManager

    Public Property activeBackground As Image

    Private Sub New()
        activeBackground = My.Resources.BlankBlueBackground
    End Sub

    Public Shared Function GetInstance() As ResourceManager
        If _instance Is Nothing Then
            _instance = New ResourceManager()
        End If
        Return _instance
    End Function
End Class