Public Class Fase01
    Inherits GameLevel

    Private Sub Fase01_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PictureBox1.SendToBack() ' fundo em runtime (o designer usa a ordem inversa de Controls.Add)

        ' i luv this little helper
        SetupLevel(Player,
                   CheckBox1,
                   Function() New Fase02(),
                   {Floor, Wall, Platform1},
                   {Wall, Platform1},
                   {Platform1},
                   New Point(10, 240))
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        MessageBox.Show("Hey! You might know me already, but I’m here to introduce myself as the most famous man on the internet. The main question though, what does a simple man like me do for a living?")
    End Sub
End Class
