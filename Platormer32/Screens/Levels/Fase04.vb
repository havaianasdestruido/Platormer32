Public Class Fase04
    Inherits GameLevel

    Private Sub Fase04_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupLevel(Player,
                   CheckBox1,
                   Nothing,
                   {BtnStart, BtnMid, BtnIce, BtnHigh, BtnGoal,
                    WallL, WallR,
                    Break1, Break2,
                    TrackBar1, TrackBar2},
                   {WallL, WallR, BtnMid, BtnHigh},
                   {TrackBar1, TrackBar2},
                   New Point(16, 36),
                   {TrackBar2})
    End Sub

    Private Sub Player_Click(sender As Object, e As EventArgs) Handles Player.Click
        MessageBox.Show("Final stretch... stay cool!")
    End Sub
End Class
