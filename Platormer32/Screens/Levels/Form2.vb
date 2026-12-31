Public Class Form2
    Inherits GameLevel

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PictureBox1.SendToBack() ' fundo em runtime (o designer usa a ordem inversa de Controls.Add)

        SetupLevel(Player,
                   CheckBox1,
                   Nothing, ' próxima fase: defina aqui quando Form3 existir, ex: Function() New Form3()
                   {Floor, Wall, Platform1},
                   {Wall, Platform1},
                   {Platform1},
                   New Point(10, 240))
    End Sub
End Class
