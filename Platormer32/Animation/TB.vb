Partial Public Class GameLevel
    ''' <summary>
    ''' Smaller Maximum-Minimum range = faster conveyor belt. At range 50 the player
    ''' is pushed ~0.8px/frame; at range 10 ~4px/frame.
    ''' </summary>
    Private Const ReferenciaRange As Integer = 50
    Private Const VelocidadeBase As Double = 0.8
    Private Const VelocidadeMaxima As Double = 5.0
    Private Const SuavidadeEsteira As Double = 0.15

    ''' <summary>Smoothed actual push speed per TrackBar, in pixels/frame.</summary>
    Private ReadOnly _velocidadeSuavizadaEsteira As New Dictionary(Of TrackBar, Double)()

    ''' <summary>
    ''' Conveyor-belt behaviour: the TrackBar itself never moves. When the player
    ''' stands on top of it, the player is carried slowly across its surface.
    ''' </summary>
    Protected Sub MoverPlataformaTrackBar(tb As TrackBar)
        If tb Is Nothing Then Return

        Dim range As Integer = Math.Max(1, tb.Maximum - tb.Minimum)
        Dim velocidadeAlvo As Double = Math.Min(VelocidadeMaxima, VelocidadeBase * (CDbl(ReferenciaRange) / range))

        velocidadeAlvo *= If(IsConveyorReversed(tb), -1, 1)

        ' Interpolação suave (smooth following) da velocidade da esteira
        Dim velocidadeAtual As Double = 0.0
        If Not _velocidadeSuavizadaEsteira.TryGetValue(tb, velocidadeAtual) Then
            velocidadeAtual = velocidadeAlvo
        End If
        velocidadeAtual += (velocidadeAlvo - velocidadeAtual) * SuavidadeEsteira
        If Math.Abs(velocidadeAlvo - velocidadeAtual) < 0.001 Then velocidadeAtual = velocidadeAlvo
        _velocidadeSuavizadaEsteira(tb) = velocidadeAtual

        ' Só empurra o jogador quando ele está em cima desta esteira
        If PlayerControl Is Nothing OrElse Not Object.ReferenceEquals(StandingOn, tb) Then Return

        Dim deltaX As Integer = CInt(Math.Round(velocidadeAtual))
        If deltaX = 0 Then Return

        ' Empurra como uma caixa numa esteira: ao sair da borda, o jogador cai naturalmente
        Dim novoX As Integer = playerPos.X + deltaX
        Dim rectDestino As New Rectangle(novoX, playerPos.Y, PlayerControl.Width, PlayerControl.Height)

        ' Não empurra o jogador para dentro de outros sólidos
        For Each obs In obstaculosCenario
            If obs Is Nothing OrElse Not obs.Visible OrElse Object.ReferenceEquals(obs, tb) Then Continue For
            If rectDestino.IntersectsWith(obs.Bounds) Then Return
        Next

        playerPos.X = novoX
        PlayerControl.Left = playerPos.X
    End Sub
End Class
