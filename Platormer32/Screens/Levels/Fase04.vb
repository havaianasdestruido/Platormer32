Public Class Fase04
    Inherits GameLevel

    Private Sub Fase04_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Rotas verificadas com a física real:
        ' - Rota alta (velocidade/Celeste): Platform1 -> cabeçada Brick1 -> Upper1 -> Upper2 -> Upper3 -> Platform2 -> FloorGoal
        ' - Rota baixa (gelo + wall-jump):  Platform1 -> FloorIce1 -> FloorMid -> chaminé (94px) -> Brick3 -> Platform2 -> FloorGoal
        SetupLevel(Player,
                   CheckBox1,
                   Nothing,
                   {FloorStart, FloorIce1, FloorMid, FloorChimney, FloorGoal,
                    WallL, WallR,
                    Upper1, Upper2, Upper3,
                    Platform1, Platform2,
                    Brick1, Brick2, Brick3},
                   {WallL, WallR},
                   {Platform1, Platform2},
                   New Point(24, 345))
    End Sub

    Private Sub Player_Click(sender As Object, e As EventArgs) Handles Player.Click
        MessageBox.Show("Gotta go fast... or bounce up the chimney!")
    End Sub
End Class
