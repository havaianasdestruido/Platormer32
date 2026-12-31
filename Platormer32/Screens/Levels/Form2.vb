Public Class Form2
    Inherits GameLevel

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupLevel(Player,
                   CheckBox1,
                   Nothing, ' próxima fase: defina aqui quando Form3 existir, ex: Function() New Form3()
                   {Floor, Wall, Platform1},
                   {Wall, Platform1},
                   {Platform1},
                   New Point(10, 240))

#If DEBUG Then
        glassWindow() ' trasparencia do fundo
#End If
    End Sub
End Class
