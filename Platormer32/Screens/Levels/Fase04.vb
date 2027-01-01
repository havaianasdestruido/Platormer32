Public Class Fase04
    Inherits GameLevel

    Private Sub Fase04_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupLevel(Player,
                   CheckBox1,
                   Nothing,
                   {FloorStart, FloorMid, FloorIce, FloorGoal,
                    WallL, WallR,
                    Platform1, Platform2, Platform3,
                    Brick1, Brick2, BrickDash, BrickAir,
                    BlockA, BlockB, CeilingTop},
                   {FloorMid, WallL, WallR, FloorGoal, BlockA, BlockB},
                   {Platform1, Platform2, Platform3},
                   New Point(32, 260))
    End Sub

    Private Sub Player_Click(sender As Object, e As EventArgs) Handles Player.Click
        MessageBox.Show("Final stretch... stay cool!")
    End Sub
End Class
