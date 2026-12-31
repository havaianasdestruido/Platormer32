Partial Public Class GameLevel
    Public Sub glassWindow()
        ' makes the background of the form transparent
        ' by using a specifc color and setting it as the transparency key

        Me.BackColor = Color.FromArgb(255, 0, 255) ' Magenta color
        Me.TransparencyKey = Me.BackColor
    End Sub

End Class
