Public Class Title
    Private Sub Title_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Debug.Print("Title screen loaded")
        Label1.ForeColor = Color.Black

        Timer1.Interval = 20 ' ~50 FPS
        Timer1.Enabled = True
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim t As Double = Environment.TickCount * 0.002

        Dim r As Integer = ClampByte(CInt((Math.Sin(t) + 1.0) * 127.5))
        Dim g As Integer = ClampByte(CInt((Math.Sin(t + 2.0943951) + 1.0) * 127.5)) ' +2π/3
        Dim b As Integer = ClampByte(CInt((Math.Sin(t + 4.1887902) + 1.0) * 127.5)) ' +4π/3

        Label1.ForeColor = Color.FromArgb(255, r, g, b)
    End Sub

    Private Function ClampByte(value As Integer) As Integer
        If value < 0 Then Return 0
        If value > 255 Then Return 255
        Return value
    End Function
End Class