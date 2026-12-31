Partial Public Class GameLevel
    ''' <summary>
    ''' Smoothly drives a TrackBar toward the player's position when overlapped.
    ''' Works with any TrackBar on any level.
    ''' </summary>
    Private ReadOnly _valorAtualTrackBar As New Dictionary(Of TrackBar, Double)()

    Protected Sub AnimarTrackBar(tb As TrackBar,
                                 player As Control,
                                 Optional useRelativeX As Boolean = False,
                                 Optional suavidade As Double = 0.15,
                                 Optional divisao As Double = 4.0)
        If tb Is Nothing OrElse player Is Nothing Then Return

        Dim valorAtual As Double
        If Not _valorAtualTrackBar.TryGetValue(tb, valorAtual) Then
            valorAtual = Math.Max(CDbl(tb.Minimum), Math.Min(CDbl(tb.Maximum), CDbl(tb.Value)))
        End If

        ' Só segue quando o Player encosta na TrackBar (com folga de 2px para não falhar na borda)
        Dim hitboxTB As New Rectangle(tb.Left - 2, tb.Top - 2, tb.Width + 4, tb.Height + 4)

        If player.Bounds.IntersectsWith(hitboxTB) Then
            Dim posX As Double = If(useRelativeX, CDbl(player.Left - tb.Left), CDbl(player.Left))
            Dim alvo As Double = posX / divisao
            alvo = Math.Max(CDbl(tb.Minimum), Math.Min(CDbl(tb.Maximum), alvo))
            valorAtual += (alvo - valorAtual) * suavidade
        End If

        Dim valorClipado As Integer = CInt(Math.Round(valorAtual))
        valorClipado = Math.Max(tb.Minimum, Math.Min(tb.Maximum, valorClipado))

        _valorAtualTrackBar(tb) = valorAtual
        tb.Value = valorClipado
    End Sub
End Class
