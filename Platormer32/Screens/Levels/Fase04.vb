Public Class Fase04
    Inherits GameLevel

    Private Sub Fase04_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupLevel(Player,
                   CheckBox1,
                   Nothing,
                   {FloorStart, FloorMid, FloorIce, FloorGoal,
                    WallL, WallR,
                    Platform1, Platform2,
                    Brick1, Brick2, BrickDash, BrickAir,
                    BlockA, BlockB, CeilingTop,
                    Parkour1, Parkour2, Parkour3},
                   {FloorMid, WallL, WallR, FloorGoal, BlockA, BlockB, Parkour1, Parkour2, Parkour3},
                   {Platform1, Platform2},
                   New Point(32, 260))
    End Sub

    Private Sub Player_Click(sender As Object, e As EventArgs) Handles Player.Click
        MessageBox.Show("Final stretch... stay cool!")
    End Sub
End Class
