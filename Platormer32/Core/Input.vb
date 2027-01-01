Partial Public Class GameLevel

    ' Captura setas mesmo com botões/controles no Form
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Dim key As Keys = keyData And Keys.KeyCode

        If key = Keys.Left OrElse key = Keys.Right OrElse key = Keys.Up OrElse key = Keys.Down OrElse
           key = Keys.W OrElse key = Keys.A OrElse key = Keys.S OrElse key = Keys.D Then
            teclasPressionadas.Add(key)
            Return True ' Impede o WinForms de mudar foco com as setas/WASD
        End If

        If key = Keys.X AndAlso (keyData And Keys.Modifiers) = Keys.None Then
            VoltarAoTitle()
            Return True
        End If

        If key = Keys.R AndAlso (keyData And Keys.Modifiers) = Keys.None Then
            ReiniciarNivel()
            Return True
        End If

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub Form_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        teclasPressionadas.Remove(e.KeyCode)
    End Sub

    Private Sub Form_Deactivate(sender As Object, e As EventArgs) Handles MyBase.Deactivate
        teclasPressionadas.Clear()
    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        ' Fixed timestep: o timer roda a ~60 FPS (16ms), mas a física avança
        ' em passos idênticos de 10ms — preserva toda a calibração de momentum.
        AcumuladorMs += gameTimer.Interval
        Dim passos As Integer = 0
        While AcumuladorMs >= PassoFisicaMs AndAlso passos < 3
            AcumuladorMs -= PassoFisicaMs
            loopPrincipal()
            passos += 1
        End While
        If passos = 3 Then AcumuladorMs = 0 ' evita acumular dívida se o form travar
        If passos > 0 AndAlso inicializado AndAlso Not transicaoFaseEmAndamento Then
            AtualizarFragmentos()
            AtualizarDash()
        End If
    End Sub

    ''' <summary>Gerencia coyote time, jump buffer, altura variável do pulo e wall jump.</summary>
    Protected Sub ProcessarPulo(dx As Integer)
        Dim querPularAgora As Boolean = teclasPressionadas.Contains(Keys.Space) OrElse
                                          teclasPressionadas.Contains(Keys.Up) OrElse
                                          teclasPressionadas.Contains(Keys.W) OrElse
                                          GamepadInput.PuloSegurado
        Dim puloPressionadoNesteFrame As Boolean = querPularAgora AndAlso (Not puloSegurado)
        puloSegurado = querPularAgora

        If puloPressionadoNesteFrame Then framesBufferPulo = BufferPuloFrames
        If framesBufferPulo > 0 Then framesBufferPulo -= 1

        ' Variable jump height: soltar o botão durante a subida corta o pulo
        If Not querPularAgora AndAlso velocidadeY < 0.0F Then
            velocidadeY *= cortePulo
        End If

        ' Coyote time: ainda pode pular por alguns frames após deixar o chão
        If noChao Then
            framesCoyote = CoyoteFrames
        ElseIf framesCoyote > 0 Then
            framesCoyote -= 1
        End If

        Dim podePularDoChao As Boolean = (noChao OrElse framesCoyote > 0) AndAlso framesBufferPulo > 0

        If podePularDoChao Then
            ' O momentum horizontal da esteira vira impulso vertical no pulo
            Dim impulsoMomentum As Single = Math.Abs(velocidadeX) * fatorMomentumPulo
            velocidadeY = forcaPuloY - impulsoMomentum
            noChao = False
            StandingOn = Nothing
            framesCoyote = 0
            framesBufferPulo = 0
        ElseIf puloPressionadoNesteFrame Then
            If encostadoEsquerda Then
                velocidadeY = forcaWallJumpY
                velocidadeX = forcaWallJumpX
                framesBloqueioInputX = framesBloqueioWallJump
                framesBufferPulo = 0
            ElseIf encostadoDireita Then
                velocidadeY = forcaWallJumpY
                velocidadeX = -forcaWallJumpX
                framesBloqueioInputX = framesBloqueioWallJump
                framesBufferPulo = 0
            End If
        End If
    End Sub
End Class
