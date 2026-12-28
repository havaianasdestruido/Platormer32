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

    Public Sub tratarInput(dx As Integer, dy As Integer)
        If dx = 0 AndAlso dy = 0 Then Exit Sub

        'calcular colisão (Player e Floor)

        If Player.Bounds.IntersectsWith(Floor.Bounds) Then
#If DEBUG Then
            Debug.WriteLine("boop.")
#End If

            If dy > 0 Then ' Movendo para baixo
                playerPos.Y = Floor.Top - Player.Height
            ElseIf dy < 0 Then ' Movendo para cima
                playerPos.Y = Floor.Bottom
            End If
        End If

        playerPos.X += dx * velocidade
        playerPos.Y += dy * velocidade

        'Button1.Location = playerPos
        Player.Left = playerPos.X
        Player.Top = playerPos.Y

#If DEBUG Then
        nerdisse()

        Debug.WriteLine($"Input tratado -> X={playerPos.X}, Y={playerPos.Y}")
#End If
    End Sub
End Class
