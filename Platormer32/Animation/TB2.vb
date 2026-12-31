Partial Public Class GameLevel
    ''' <summary>
    ''' Animates a TrackBar using the player's position relative to the bar's left edge.
    ''' </summary>
    Protected Sub AnimarTrackBarRelativo(tb As TrackBar, player As Control)
        AnimarTrackBar(tb, player, useRelativeX:=True)
    End Sub
End Class
