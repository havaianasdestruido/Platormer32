Public Class Form3
    Inherits GameLevel

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PictureBox1.SendToBack() ' fundo em runtime (o designer usa a ordem inversa de Controls.Add)

        SetupLevel(Player,
                   CheckBox1,
                   Nothing, ' próxima fase: defina aqui quando Form4 existir, ex: Function() New Form4()
                   {Platform1, TrackBar1, Wall, Button1},
                   {Platform1, TrackBar1, Wall, Button1},
                   {Platform1, TrackBar1},
                   New Point(12, 12))
    End Sub
End Class
