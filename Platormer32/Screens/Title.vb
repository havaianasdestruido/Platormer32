Public Class Title
    Private ReadOnly _baseSizes As New Dictionary(Of Button, Size)()
    Private ReadOnly _baseLocations As New Dictionary(Of Button, Point)()
    Private ReadOnly _baseFonts As New Dictionary(Of Button, Font)()
    Private ReadOnly _hoverFonts As New Dictionary(Of Button, Font)()
    Private ReadOnly _hoveredButtons As New HashSet(Of Button)()

    Private Const HoverScale As Single = 1.1F

    Private Sub Title_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Debug.Print("Title screen loaded")
        Label1.ForeColor = Color.Black

        Timer1.Interval = 20 ' ~50 FPS
        Timer1.Enabled = True

        Dim buttons As Button() = {Button1, Button2, Button3, Button4, Button5, Button6}
        For Each btn As Button In buttons
            _baseSizes(btn) = btn.Size
            _baseLocations(btn) = btn.Location
            _baseFonts(btn) = btn.Font
            _hoverFonts(btn) = New Font(btn.Font.FontFamily, btn.Font.Size * HoverScale, btn.Font.Style)

            AddHandler btn.MouseEnter, AddressOf HoverButton_MouseEnter
            AddHandler btn.MouseLeave, AddressOf HoverButton_MouseLeave
        Next
    End Sub

    Private Sub HoverButton_MouseEnter(sender As Object, e As EventArgs)
        Dim btn = TryCast(sender, Button)
        If btn Is Nothing OrElse _hoveredButtons.Contains(btn) Then Return

        _hoveredButtons.Add(btn)

        Dim baseSize = _baseSizes(btn)
        Dim baseLoc = _baseLocations(btn)

        Dim newWidth As Integer = CInt(baseSize.Width * HoverScale)
        Dim newHeight As Integer = CInt(baseSize.Height * HoverScale)
        Dim offsetX As Integer = (newWidth - baseSize.Width) \ 2
        Dim offsetY As Integer = (newHeight - baseSize.Height) \ 2

        btn.Size = New Size(newWidth, newHeight)
        btn.Location = New Point(baseLoc.X - offsetX, baseLoc.Y - offsetY)
        btn.Font = _hoverFonts(btn)
    End Sub

    Private Sub HoverButton_MouseLeave(sender As Object, e As EventArgs)
        Dim btn = TryCast(sender, Button)
        If btn Is Nothing Then Return

        ' Avoid resetting when the cursor is still inside the expanded button
        If btn.ClientRectangle.Contains(btn.PointToClient(Cursor.Position)) Then Return

        _hoveredButtons.Remove(btn)
        btn.Size = _baseSizes(btn)
        btn.Location = _baseLocations(btn)
        btn.Font = _baseFonts(btn)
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

    Private Sub Title_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        For Each f As Font In _hoverFonts.Values
            f.Dispose()
        Next
    End Sub
End Class