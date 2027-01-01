Partial Public Class GameLevel

    ' Captura setas mesmo com botões/controles no Form
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Dim key As Keys = keyData And Keys.KeyCode

        If key = Keys.Left OrElse key = Keys.Right OrElse key = Keys.Up OrElse key = Keys.Down Then
            teclasPressionadas.Add(key)
            Return True ' Impede o WinForms de mudar foco com as setas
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
        loopPrincipal()
    End Sub

    ''' <summary>Gerencia coyote time, jump buffer, altura variável do pulo e wall jump.</summary>
    Protected Sub ProcessarPulo(dx As Integer)
        Dim querPularAgora As Boolean = teclasPressionadas.Contains(Keys.Space) OrElse teclasPressionadas.Contains(Keys.Up)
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
