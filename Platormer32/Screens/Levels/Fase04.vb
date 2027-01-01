Public Class Fase04
    Inherits GameLevel

    Private Sub Fase04_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupLevel(Player,
                   CheckBox1,
                   Nothing,
                   {FloorLeft, FloorMid, FloorIce, FloorGoal,
                    WallStart, WallCorridor, WallChimneyL, WallChimneyR, WallEnd,
                    Ceiling1, Ceiling2,
                    Platform1, Platform2, Platform3,
                    Brick1, Brick2, Brick3},
                   {WallStart, WallCorridor, WallChimneyL, WallChimneyR, WallEnd, FloorMid},
                   {Platform1, Platform2, Platform3},
                   New Point(12, 12),
                   {Platform2})
    End Sub

    Private Sub Player_Click(sender As Object, e As EventArgs) Handles Player.Click
        MessageBox.Show("Final stretch... stay cool!")
    End Sub
End Class
