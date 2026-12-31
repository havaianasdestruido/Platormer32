Public Class Form1
    Inherits GameLevel

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupLevel(Player,
                   CheckBox1,
                   Function() New Form2(),
                   {Floor, Wall, Platform1, Platform2, Platform3},
                   {Wall, Platform1, Platform2, Platform3},
                   {Platform1, Platform3},
                   New Point(10, 240),
                   {Platform3})

        '#If DEBUG Then
        '        glassWindow() ' trasparencia do fundo
        '#End If
    End Sub

    Private Sub Floor_Click(sender As Object, e As EventArgs) Handles Floor.Click
#If DEBUG Then
        Title.Show()
#End If
    End Sub
End Class
