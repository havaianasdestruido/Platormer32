Partial Class Form1
    Private velocidadeY As Single = 0.0F
    Private gravidade As Single = 0.8F
    Private ReadOnly gravidadeMaxima As Single = 18.0F
    Private noChao As Boolean = False

    Public Sub loopPrincipal()
        Dim dx As Integer = 0
        Dim dy As Integer = 0

        If teclasPressionadas.Contains(Keys.Left) Then dx -= 1
        If teclasPressionadas.Contains(Keys.Right) Then dx += 1

        If (teclasPressionadas.Contains(Keys.Space) OrElse teclasPressionadas.Contains(Keys.Up)) AndAlso noChao Then
            velocidadeY = -12.0F ' valor alto = pulo maior; valor baixo = pulo menor
            noChao = False
        End If

        tratarInput(dx, dy)
        calcularGravidade()
    End Sub

    Public Sub tratarInput(dx As Integer, dy As Integer)
        If dx = 0 AndAlso dy = 0 Then Exit Sub

        Dim obstaculos As Control() = {Floor, Wall}

        ' 1. Movimento e colisão no eixo X
        Dim proximoX As Integer = playerPos.X + dx * velocidade
        Dim rectX As New Rectangle(proximoX, playerPos.Y, Player.Width, Player.Height)

        For Each obs In obstaculos
            If rectX.IntersectsWith(obs.Bounds) Then
#If DEBUG Then
                Debug.WriteLine($"boop X em {obs.Name}.")
#End If
                If dx > 0 Then
                    proximoX = obs.Left - Player.Width
                ElseIf dx < 0 Then
                    proximoX = obs.Right
                End If
                rectX.X = proximoX
            End If
        Next
        playerPos.X = proximoX

        ' 2. Movimento e colisão no eixo Y
        Dim proximoY As Integer = playerPos.Y + dy * velocidade
        Dim rectY As New Rectangle(playerPos.X, proximoY, Player.Width, Player.Height)

        For Each obs In obstaculos
            If rectY.IntersectsWith(obs.Bounds) Then
#If DEBUG Then
                Debug.WriteLine($"boop Y em {obs.Name}.")
#End If
                If dy > 0 Then
                    proximoY = obs.Top - Player.Height
                ElseIf dy < 0 Then
                    proximoY = obs.Bottom
                End If
                rectY.Y = proximoY
            End If
        Next
        playerPos.Y = proximoY

        Player.Left = playerPos.X
        Player.Top = playerPos.Y

#If DEBUG Then
        nerdisse()
        Debug.WriteLine($"Input tratado -> X={playerPos.X}, Y={playerPos.Y}")
#End If
    End Sub

    Private Sub calcularGravidade()
        Dim obstaculos As Control() = {Floor, Wall}

        velocidadeY = Math.Min(velocidadeY + gravidade, gravidadeMaxima)

        Dim passoY As Integer = CInt(Math.Ceiling(velocidadeY))
        Dim proximoY As Integer = playerPos.Y + passoY
        Dim rectY As New Rectangle(playerPos.X, proximoY, Player.Width, Player.Height)

        noChao = False

        For Each obs In obstaculos
            If rectY.IntersectsWith(obs.Bounds) Then
                If passoY >= 0 Then
                    proximoY = obs.Top - Player.Height
                    velocidadeY = 0.0F
                    noChao = True
                Else
                    proximoY = obs.Bottom
                    velocidadeY = 0.0F
                End If
                rectY.Y = proximoY
            End If
        Next

        playerPos.Y = proximoY
        Player.Top = playerPos.Y
    End Sub
End Class