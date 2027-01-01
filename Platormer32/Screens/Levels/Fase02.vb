Public Class Fase02
    Inherits GameLevel

    Private Sub Fase02_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PictureBox1.SendToBack() ' fundo em runtime (o designer usa a ordem inversa de Controls.Add)

        SetupLevel(Player,
                   CheckBox1,
                   Function() New Fase03(),
                   {Platform1, TrackBar1, Wall, Button1},
                   {Platform1, TrackBar1, Wall, Button1},
                   {Platform1, TrackBar1},
                   New Point(12, 12))
    End Sub
End Class
