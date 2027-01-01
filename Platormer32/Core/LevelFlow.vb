Partial Public Class GameLevel

    ''' <summary>Flag tocada: agenda a transição para a próxima fase.</summary>
    Private Sub VerificarFlag()
        If transicaoFaseEmAndamento OrElse FlagControl Is Nothing OrElse Not FlagControl.Visible Then Return

        If RectJogador().IntersectsWith(FlagControl.Bounds) Then
            transicaoFaseEmAndamento = True
            FlagControl.Checked = True
            FlagControl.Invalidate()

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
                fechandoPorTransicao = True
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
            GamepadInput.Vibrar(220, 52000, 42000)
            ReiniciarNivel()
        End If
    End Sub

    ''' <summary>Abre uma nova instância deste mesmo formulário e fecha a atual.</summary>
    Friend Sub ReiniciarNivel()
        If Me.InvokeRequired Then
            Me.Invoke(Sub() ReiniciarNivel())
            Return
        End If

        gameTimer.Stop()

        Dim novoNivel As Form = TryCast(Activator.CreateInstance(Me.GetType()), Form)
        If novoNivel IsNot Nothing Then
            fechandoPorTransicao = True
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

        ' Saída do jogador (clicar no X da fase ou apertar X): grava o save
        ' antes de fechar e volta pra tela inicial em vez de encerrar o app.
        If Not fechandoPorTransicao Then
            SaveGame.SalvarAgora()
            If Not e.Cancel Then VoltarAoTitle(False)
        End If

        MyBase.OnFormClosing(e)
    End Sub

    Private Shared _voltandoAoTitle As Boolean = False

    ''' <summary>Grava o save e retorna à tela inicial, fechando menus/levels abertos.</summary>
    Friend Sub VoltarAoTitle(Optional fecharEsteForm As Boolean = True)
        If _voltandoAoTitle Then Return
        _voltandoAoTitle = True
        Try
            SaveGame.SalvarAgora()
            gameTimer.Stop()
            fechandoPorTransicao = True

            For Each f As Form In Application.OpenForms.Cast(Of Form)().ToList()
                If f IsNot Me AndAlso Not TypeOf f Is Title Then
                    Dim nivel As GameLevel = TryCast(f, GameLevel)
                    If nivel IsNot Nothing Then nivel.fechandoPorTransicao = True
                    f.Hide()
                End If
            Next

            Dim telaInicial As Title = Nothing
            For Each f As Form In Application.OpenForms.Cast(Of Form)()
                If TypeOf f Is Title Then
                    telaInicial = DirectCast(f, Title)
                    Exit For
                End If
            Next

            If telaInicial Is Nothing Then telaInicial = New Title()
            telaInicial.Show()
            telaInicial.BringToFront()
            If fecharEsteForm Then Me.Close()
        Finally
            _voltandoAoTitle = False
        End Try
    End Sub
End Class
