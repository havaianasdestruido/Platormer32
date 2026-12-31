Partial Public Class GameLevel
    ''' <summary>
    ''' Runs the moving-platform animation for every registered TrackBar.
    ''' Levels can override this to add level-specific animations.
    ''' </summary>
    Public Overridable Sub doAnimation()
        For Each tb In RegisteredTrackBars()
            MoverPlataformaTrackBar(tb)
        Next
    End Sub
End Class
