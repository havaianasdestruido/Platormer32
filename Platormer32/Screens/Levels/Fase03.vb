Public Class Fase03
    Inherits GameLevel

    Private Sub Fase03_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupLevel(Player,
                   CheckBox1,
                   Function() New Fase04(),
                   {Platform1, Platform3, Wall,
                    Button1, Button2, Button3, Button4, Button5, Button6,
                    Button7, Button8, Button9, Button10, Button11},
                   {Wall, Button1, Button3, Button4, Button5, Button6,
                    Button7, Button8, Button9, Button10},
                   {Platform1, Platform3},
                   New Point(12, 12))
    End Sub

    Private Sub Player_Click(sender As Object, e As EventArgs) Handles Player.Click
        MessageBox.Show("Look mom! im small now!")
    End Sub
End Class
