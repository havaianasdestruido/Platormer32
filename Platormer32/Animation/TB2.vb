Partial Public Class GameLevel
    ''' <summary>
    ''' Kept for compatibility; moving platforms are now driven by MoverPlataformaTrackBar.
    ''' </summary>
    Protected Sub AnimarTrackBarRelativo(tb As TrackBar, player As Control)
        MoverPlataformaTrackBar(tb)
    End Sub
End Class
