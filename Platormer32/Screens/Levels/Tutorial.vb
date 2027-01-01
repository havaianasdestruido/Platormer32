Public Class Tutorial
    Inherits GameLevel

    Private Sub Tutorial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupLevel(Player,
                   CheckBox1,
                   Function() New Fase01(),
                   {Floor, Wall, Platform1, Platform2, Platform3},
                   {Wall, Platform1, Platform2, Platform3},
                   {Platform1, Platform3},
                   New Point(10, 240))

        '#If DEBUG Then
        '        glassWindow() ' trasparencia do fundo
        '#End If
    End Sub

    Private Sub Floor_Click(sender As Object, e As EventArgs) Handles Floor.Click
#If DEBUG Then
        Title.Show()
#End If
    End Sub

    Private Sub Wall_Click(sender As Object, e As EventArgs) Handles Wall.Click
        MessageBox.Show("Punching walls hurts my hands.. Your cursor pointer must have Hulk hands!")
    End Sub

    Private Sub Player_Click(sender As Object, e As EventArgs) Handles Player.Click
        MessageBox.Show("Despite everything, it's still you...")
    End Sub

    Private Sub Platform2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Platform2.SelectedIndexChanged

    End Sub

    Private Sub Platform1_Scroll(sender As Object, e As EventArgs) Handles Platform1.Scroll

    End Sub

    Private Sub Platform3_Scroll(sender As Object, e As EventArgs) Handles Platform3.Scroll

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        'MessageBox.Show("Hope you liked my level design!")
    End Sub
End Class
