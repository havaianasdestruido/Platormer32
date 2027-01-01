Partial Public Class GameLevel

    ''' <summary>Um tick do jogo: entrada → pulo → movimento → gravidade → animações → flag/queda.</summary>
    Public Sub loopPrincipal()
        If Not inicializado OrElse transicaoFaseEmAndamento Then Return
        If PlayerControl Is Nothing Then Return
        If obstaculosCenario.Count = 0 Then InicializarCenario(GetSolids(), GetWallSolids(), GetAnimatedTrackBars())

        GamepadInput.Atualizar()
        If GamepadInput.ConsumirVoltar() Then
            VoltarAoTitle()
            Return
        End If
        If GamepadInput.ConsumirReiniciar() Then
            ReiniciarNivel()
            Return
        End If
        If GamepadInput.ConsumirDash() Then DashPendente = True

        Dim dx As Integer = LerEixoX()
        Dim dy As Integer = 0

        verificarContatoParede()
        AtualizarContatoComGelo()
        ProcessarPulo(dx)
        ProcessarDash(dx)

        tratarInput(dx, dy)
        calcularGravidade()
        ProcessarQuebras()
        doAnimation() ' animação dos controles
        VerificarFlag()
        VerificarQuedaForaDoMapa()
    End Sub

    ''' <summary>Aceleração/momentum horizontal e colisão no eixo X.</summary>
    Public Sub tratarInput(dx As Integer, dy As Integer)
        Dim passoX As Integer
        If DashAtivo Then
            ' Durante o dash a velocidade é fixa (sem aceleração nem atrito)
            passoX = CInt(Math.Round(velocidadeX))
        ElseIf EmContatoComGelo AndAlso Math.Abs(velocidadeX) > 0.05F Then
            ' No gelo não há aceleração nem atrito: preserva exatamente a velocidade atual
            passoX = CInt(Math.Round(velocidadeX))
        ElseIf framesBloqueioInputX > 0 Then
            framesBloqueioInputX -= 1
            If framesBloqueioInputX < framesBloqueioWallJump \ 2 AndAlso dx <> 0 Then
                velocidadeX = (velocidadeX * 0.7F) + (dx * velocidade * 0.3F)
            End If
        Else
            ' Alvo: input do jogador; a esteira acelera o momentum separadamente (TB.vb)
            Dim alvoX As Single = dx * velocidade
            Dim naEsteira As Boolean = (noChao AndAlso StandingOn IsNot Nothing AndAlso Math.Abs(VelocidadeEsteira(StandingOn)) > 0.0F)

            If alvoX <> 0.0F Then
                ' Input sempre tem prioridade: acelera ou freia/redireciona com taxa própria
                Dim taxa As Single
                If Math.Sign(velocidadeX) <> 0 AndAlso Math.Sign(velocidadeX) <> Math.Sign(alvoX) Then
                    ' Trocar de direção / frear: responsivo tanto no chão quanto no ar
                    taxa = If(noChao, frenagemChao, frenagemAr)
                ElseIf Math.Abs(velocidadeX) <= Math.Abs(alvoX) Then
                    taxa = If(noChao, aceleracaoChao, aceleracaoAr)
                Else
                    ' Já está mais rápido que o alvo no mesmo sentido: preserva momentum
                    ' (na esteira mantém a velocidade da esteira; no ar só perde um pouco)
                    taxa = If(noChao, 0.0F, 0.15F)
                End If

                If velocidadeX < alvoX Then
                    velocidadeX = Math.Min(alvoX, velocidadeX + taxa)
                ElseIf velocidadeX > alvoX Then
                    velocidadeX = Math.Max(alvoX, velocidadeX - taxa)
                End If
            ElseIf Not naEsteira Then
                ' Sem input: inércia / coasting (no ar quase não perde velocidade)
                velocidadeX *= If(noChao, atritoChao, atritoAr)
                If Math.Abs(velocidadeX) < 0.05F Then velocidadeX = 0.0F
            End If

            velocidadeX = Math.Max(-velocidadeMaximaX, Math.Min(velocidadeMaximaX, velocidadeX))
        End If

        passoX = CInt(Math.Round(velocidadeX))

        ' 1. Movimento e colisão no eixo X
        If passoX <> 0 Then
            Dim proximoX As Integer = playerPos.X + passoX
            Dim rectX As Rectangle = RectJogador(proximoX, playerPos.Y)

            For Each obs In obstaculosCenario
                If obs Is Nothing OrElse Not obs.Visible Then Continue For
                If rectX.IntersectsWith(obs.Bounds) Then
                    If DashAtivo AndAlso EhBlocoQuebravel(obs) Then
                        AgendarQuebra(obs)
                        Continue For
                    End If
                    If passoX > 0 Then
                        proximoX = obs.Left - PlayerControl.Width
                    Else
                        proximoX = obs.Right
                    End If
                    velocidadeX = 0.0F
                    framesBloqueioInputX = 0
                    rectX.X = proximoX
                End If
            Next
            playerPos.X = proximoX
        End If

        ' 2. Movimento vertical livre apenas no chão (se ainda usar)
        If dy <> 0 AndAlso noChao Then
            Dim proximoY As Integer = playerPos.Y + dy * velocidade
            Dim rectY As Rectangle = RectJogador(playerPos.X, proximoY)

            For Each obs In obstaculosCenario
                If obs Is Nothing OrElse Not obs.Visible Then Continue For
                If rectY.IntersectsWith(obs.Bounds) Then
                    If dy > 0 Then
                        proximoY = obs.Top - PlayerControl.Height
                    Else
                        proximoY = obs.Bottom
                    End If
                    rectY.Y = proximoY
                End If
            Next
            playerPos.Y = proximoY
        End If

        SincronizarJogador()
    End Sub
End Class
