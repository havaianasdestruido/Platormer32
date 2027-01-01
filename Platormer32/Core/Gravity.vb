Partial Public Class GameLevel

    ''' <summary>Gravidade, wall slide e colisão vertical (chão, teto e nuca em blocos quebráveis).</summary>
    Private Sub calcularGravidade()
        velocidadeY = Math.Min(velocidadeY + gravidade, gravidadeMaxima)

        Dim deslizandoNaParede As Boolean = (Not noChao) AndAlso velocidadeY > 0.0F AndAlso (encostadoEsquerda OrElse encostadoDireita)
        If deslizandoNaParede AndAlso velocidadeY > velocidadeMaximaParede Then
            velocidadeY = velocidadeMaximaParede
        End If

        Dim passoY As Integer = CInt(Math.Ceiling(velocidadeY))
        Dim proximoY As Integer = playerPos.Y + passoY
        Dim rectY As Rectangle = RectJogador(playerPos.X, proximoY)

        noChao = False
        StandingOn = Nothing

        For Each obs In obstaculosCenario
            If obs Is Nothing OrElse Not obs.Visible Then Continue For
            If rectY.IntersectsWith(obs.Bounds) Then
                ' Só quebra quando o player sobe (passoY < 0) e bate a nuca no fundo do bloco
                If passoY < 0 AndAlso playerPos.Y >= obs.Bottom AndAlso EhBlocoQuebravel(obs) Then
                    AgendarQuebra(obs)
                    Continue For
                End If
                If passoY >= 0 Then
                    proximoY = obs.Top - PlayerControl.Height
                    velocidadeY = 0.0F
                    noChao = True
                    StandingOn = obs
                Else
                    proximoY = obs.Bottom
                    velocidadeY = 0.0F
                End If
                rectY.Y = proximoY
            End If
        Next

        playerPos.Y = proximoY
        SincronizarJogador()
    End Sub
End Class
