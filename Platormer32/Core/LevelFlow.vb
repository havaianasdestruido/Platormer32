Partial Public Class GameLevel

    ''' <summary>Flag tocada: agenda a transição para a próxima fase.</summary>
    Private Sub VerificarFlag()
        If transicaoFaseEmAndamento OrElse FlagControl Is Nothing OrElse Not FlagControl.Visible Then Return

        If RectJogador().IntersectsWith(FlagControl.Bounds) Then
            transicaoFaseEmAndamento = True
            FlagControl.Checked = True
            FlagControl.Refresh()

            delayTransicao = New Timer() With {.Interval = DelayTransicaoMs}
            AddHandler delayTransicao.Tick, AddressOf AvancarFase
            delayTransicao.Start()
        End If
    End Sub

    ''' <summary>Abre a próxima fase configurada (ou permanece se não houver).</summary>
    Private Sub AvancarFase(sender As Object, e As EventArgs)
        If delayTransicao IsNot Nothing Then
            delayTransicao.Stop()
            RemoveHandler delayTransicao.Tick, AddressOf AvancarFase
            delayTransicao.Dispose()
            delayTransicao = Nothing
        End If

        If Me.InvokeRequired Then
            Me.Invoke(Sub() AvancarFase(sender, e))
            Return
        End If

        gameTimer.Stop()

        If proximaFaseFactory IsNot Nothing Then
            Dim proximaFase As Form = proximaFaseFactory()
            If proximaFase IsNot Nothing Then
                proximaFase.Show()
                Me.Close()
                Return
            End If
        End If

        ' Sem próxima fase configurada: permanece na fase atual.
        transicaoFaseEmAndamento = False
    End Sub

    ''' <summary>Se o jogador cair para baixo do mapa, reinicia o nível atual.</summary>
    Private Sub VerificarQuedaForaDoMapa()
        If transicaoFaseEmAndamento Then Return
        If playerPos.Y > LimiteQueda Then
            transicaoFaseEmAndamento = True
            ReiniciarNivel()
        End If
    End Sub

    ''' <summary>Abre uma nova instância deste mesmo formulário e fecha a atual.</summary>
    Private Sub ReiniciarNivel()
        If Me.InvokeRequired Then
            Me.Invoke(Sub() ReiniciarNivel())
            Return
        End If

        gameTimer.Stop()

        Dim novoNivel As Form = TryCast(Activator.CreateInstance(Me.GetType()), Form)
        If novoNivel IsNot Nothing Then
            novoNivel.Show()
            Me.Close()
        Else
            transicaoFaseEmAndamento = False
        End If
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        gameTimer.Stop()
        If delayTransicao IsNot Nothing Then
            delayTransicao.Stop()
            RemoveHandler delayTransicao.Tick, AddressOf AvancarFase
            delayTransicao.Dispose()
            delayTransicao = Nothing
        End If
        MyBase.OnFormClosing(e)
    End Sub
End Class
