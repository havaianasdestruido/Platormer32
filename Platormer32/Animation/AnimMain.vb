Partial Public Class GameLevel
    ''' <summary>
    ''' Runs the animations for every TrackBar registered by the level.
    ''' Levels can override this to add level-specific animations.
    ''' </summary>
    Public Overridable Sub doAnimation()
        For Each tb In RegisteredTrackBars()
            AnimarTrackBar(tb, PlayerControl, useRelativeX:=IsRelativeTrackBar(tb))
        Next
    End Sub
End Class
