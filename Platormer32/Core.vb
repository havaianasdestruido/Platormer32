Public Class Form1
    Public Sub loopPrincipal()
        Dim dx As Integer = 0
        Dim dy As Integer = 0

        If teclasPressionadas.Contains(Keys.Left) Then dx -= 1
        If teclasPressionadas.Contains(Keys.Right) Then dx += 1
        If teclasPressionadas.Contains(Keys.Up) Then dy -= 1
        If teclasPressionadas.Contains(Keys.Down) Then dy += 1

        tratarInput(dx, dy)
    End Sub
End Class
