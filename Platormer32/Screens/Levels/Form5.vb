Public Class Form5
    Inherits GameLevel

    ' Level 5: the long one got a sequel. Same elements as Form1-Form4, nothing new:
    ' conveyor TrackBars (Platform1 is fast, Maximum=10; Platform2 runs BACKWARDS),
    ' orange bricks (auto-registered by BlockBreak), wall-jump shaft, safety floor.
    ' Route: fast conveyor -> Guess what -> break the brick door -> over the little
    ' grey wall -> drop to the safety floor -> under WallLeft -> wall-jump the shaft
    ' (brick in the middle) -> out over WallRight -> walk against the backwards
    ' conveyor to the flag.
    ' PictureBox1 is EMPTY on purpose: the ghost background goes there.
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PictureBox1.SendToBack() ' fundo em runtime (o designer usa a ordem inversa de Controls.Add)

        SetupLevel(Player,
                   CheckBox1,
                   Nothing,
                   {Floor, Upstairs, Ceiling, GuessWhat, Concrete, LittleGreyWall,
                    SafetyFloor, SafetyWall, WallLeft, WallRight,
                    Platform1, Platform2},
                   {Floor, Ceiling, Concrete, LittleGreyWall,
                    SafetyFloor, SafetyWall, WallLeft, WallRight},
                   {Platform1, Platform2},
                   New Point(12, 240),
                   {Platform2})
    End Sub

    Private Sub Player_Click(sender As Object, e As EventArgs) Handles Player.Click
        MessageBox.Show("still small. still a button.")
    End Sub

    Private Sub Floor_Click(sender As Object, e As EventArgs) Handles Floor.Click
        MessageBox.Show("the sequel is never as good as the original. except this floor.")
    End Sub
End Class
