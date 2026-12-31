Partial Public Class GameLevel
    ''' <summary>
    ''' Smaller Maximum-Minimum range = faster conveyor belt. At range 50 the belt
    ''' drives ~2.4px/frame; at range 3 it hits the 16px/frame cap.
    ''' </summary>
    Private Const ReferenciaRange As Integer = 50
    Private Const VelocidadeBase As Double = 2.4
    Private Const VelocidadeMaxima As Double = 16.0
    Private Const SuavidadeEsteira As Double = 0.15

    ''' <summary>Velocidade alvo (px/frame) que uma esteira impõe ao jogador.</summary>
    Protected Function VelocidadeEsteira(ctrl As Control) As Single
        Dim tb = TryCast(ctrl, TrackBar)
        If tb Is Nothing OrElse Not trackBarsAnimados.Contains(tb) Then Return 0.0F
        Dim range As Integer = Math.Max(1, tb.Maximum - tb.Minimum)
        Dim velocidadeAlvo As Double = Math.Min(VelocidadeMaxima, VelocidadeBase * (CDbl(ReferenciaRange) / range))
        Return CSng(velocidadeAlvo * If(IsConveyorReversed(tb), -1, 1))
    End Function

    ''' <summary>Smoothed belt velocity applied to the player, per TrackBar.</summary>
    Private ReadOnly _velocidadeSuavizadaEsteira As New Dictionary(Of TrackBar, Single)()

    ''' <summary>
    ''' Conveyor-belt behaviour: the TrackBar itself never moves. When the player
    ''' stands on top of it, the belt smoothly accelerates the player's momentum
    ''' toward its target speed; that momentum carries over into the jump.
    ''' </summary>
    Protected Sub MoverPlataformaTrackBar(tb As TrackBar)
        If tb Is Nothing Then Return

        Dim velocidadeAlvo As Single = VelocidadeEsteira(tb)
        Dim velocidadeAtual As Single = 0.0F
        If Not _velocidadeSuavizadaEsteira.TryGetValue(tb, velocidadeAtual) Then
            velocidadeAtual = velocidadeAlvo
        End If

        ' Interpolação suave (smooth following) da velocidade da esteira
        velocidadeAtual += CSng((velocidadeAlvo - velocidadeAtual) * SuavidadeEsteira)
        If Math.Abs(velocidadeAlvo - velocidadeAtual) < 0.01F Then velocidadeAtual = velocidadeAlvo
        _velocidadeSuavizadaEsteira(tb) = velocidadeAtual

        If PlayerControl Is Nothing OrElse Not Object.ReferenceEquals(StandingOn, tb) Then Return

        ' Input do jogador tem prioridade: não força a esteira contra uma direção oposta
        Dim dx As Integer = 0
        If teclasPressionadas.Contains(Keys.Left) Then dx -= 1
        If teclasPressionadas.Contains(Keys.Right) Then dx += 1
        If dx <> 0 AndAlso Math.Sign(dx) <> Math.Sign(velocidadeAtual) Then Return

        ' A esteira acelera o momentum do jogador até a sua velocidade
        If Math.Abs(velocidadeAtual) > Math.Abs(velocidadeX) Then
            If velocidadeAtual > 0.0F Then
                velocidadeX = Math.Min(velocidadeAtual, velocidadeX + Math.Abs(velocidadeAtual) * SuavidadeEsteira)
            Else
                velocidadeX = Math.Max(velocidadeAtual, velocidadeX - Math.Abs(velocidadeAtual) * SuavidadeEsteira)
            End If
            velocidadeX = Math.Max(-velocidadeMaximaX, Math.Min(velocidadeMaximaX, velocidadeX))
        End If
    End Sub
End Class
