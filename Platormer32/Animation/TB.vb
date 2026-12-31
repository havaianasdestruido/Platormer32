Partial Public Class GameLevel
    ''' <summary>
    ''' Per-TrackBar moving-platform state.
    ''' </summary>
    Private Class TrackBarPlatform
        Public ReadOnly Bar As TrackBar
        Public ReadOnly LeftInicial As Integer
        Public ReadOnly LeftMaximo As Integer
        Public XAtual As Double
        Public XAlvo As Double
        Public Direcao As Integer = 1

        Public Sub New(bar As TrackBar, formWidth As Integer)
            Me.Bar = bar
            Me.LeftInicial = bar.Left
            ' Mantém a plataforma dentro da largura do Form
            Me.LeftMaximo = Math.Min(bar.Left + CursoPlataforma, Math.Max(bar.Left, formWidth - bar.Width - 4))
            Me.XAtual = CDbl(bar.Left)
            Me.XAlvo = CDbl(bar.Left)
        End Sub
    End Class

    ''' <summary>
    ''' Smaller Maximum-Minimum range = faster platform. At range 50 the platform
    ''' moves ~0.8px/frame; at range 10 it moves ~4px/frame.
    ''' </summary>
    Private Const ReferenciaRange As Integer = 50
    Private Const VelocidadeBase As Double = 0.8
    Private Const VelocidadeMaxima As Double = 5.0
    Private Const SuavidadePlataforma As Double = 0.15
    Private Const CursoPlataforma As Integer = 180 ' distância total de ida e volta em pixels

    Private ReadOnly _plataformasTrackBar As New Dictionary(Of TrackBar, TrackBarPlatform)()

    ''' <summary>
    ''' Moves a TrackBar horizontally as a platform. When the player is standing on
    ''' top of it, the platform carries/pushes the player along with the same delta.
    ''' </summary>
    Protected Sub MoverPlataformaTrackBar(tb As TrackBar)
        If tb Is Nothing Then Return

        Dim plat As TrackBarPlatform = Nothing
        If Not _plataformasTrackBar.TryGetValue(tb, plat) Then
            plat = New TrackBarPlatform(tb, Me.ClientSize.Width)
            _plataformasTrackBar(tb) = plat
        End If

        Dim range As Integer = Math.Max(1, tb.Maximum - tb.Minimum)
        Dim velocidadePx As Double = Math.Min(VelocidadeMaxima, VelocidadeBase * (CDbl(ReferenciaRange) / range))

        ' Avança o alvo e reverte nos limites do curso da plataforma
        plat.XAlvo += velocidadePx * plat.Direcao
        If plat.XAlvo >= plat.LeftMaximo Then
            plat.XAlvo = plat.LeftMaximo
            plat.Direcao = -1
        ElseIf plat.XAlvo <= plat.LeftInicial Then
            plat.XAlvo = plat.LeftInicial
            plat.Direcao = 1
        End If

        ' Interpolação suave (smooth following)
        plat.XAtual += (plat.XAlvo - plat.XAtual) * SuavidadePlataforma
        If Math.Abs(plat.XAlvo - plat.XAtual) < 0.001 Then plat.XAtual = plat.XAlvo

        Dim novoLeft As Integer = CInt(Math.Round(plat.XAtual))
        Dim deltaX As Integer = novoLeft - tb.Left

        ' Reflete a posição no Value da TrackBar (dentro de Minimum..Maximum)
        Dim frac As Double = (plat.XAtual - plat.LeftInicial) / Math.Max(1.0, CDbl(plat.LeftMaximo - plat.LeftInicial))
        Dim valor As Integer = CInt(Math.Round(tb.Minimum + frac * (tb.Maximum - tb.Minimum)))
        valor = Math.Max(tb.Minimum, Math.Min(tb.Maximum, valor))
        tb.Value = valor

        If deltaX = 0 Then Return

        Dim leftAnterior As Integer = tb.Left
        tb.Left = novoLeft

        ' Empurra o jogador somente quando ele está em cima desta plataforma
        If PlayerControl IsNot Nothing AndAlso Object.ReferenceEquals(StandingOn, tb) Then
            Dim novoX As Integer = playerPos.X + deltaX

            ' Não empurra o jogador para dentro de outros sólidos
            Dim rectDestino As New Rectangle(novoX, playerPos.Y, PlayerControl.Width, PlayerControl.Height)
            Dim bloqueado As Boolean = False
            For Each obs In obstaculosCenario
                If obs Is Nothing OrElse Not obs.Visible OrElse Object.ReferenceEquals(obs, tb) Then Continue For
                If rectDestino.IntersectsWith(obs.Bounds) Then
                    bloqueado = True
                    Exit For
                End If
            Next

            If Not bloqueado Then
                playerPos.X = novoX
                PlayerControl.Left = playerPos.X
            Else
                ' Se não pode empurrar, a plataforma não avança sobre o jogador
                tb.Left = leftAnterior
                plat.XAtual = CDbl(leftAnterior)
                plat.XAlvo = CDbl(leftAnterior)
                plat.Direcao *= -1
            End If
        End If
    End Sub
End Class
