Public Class Title
    Private ReadOnly _baseSizes As New Dictionary(Of Button, Size)()
    Private ReadOnly _baseLocations As New Dictionary(Of Button, Point)()
    Private ReadOnly _baseFonts As New Dictionary(Of Button, Font)()
    Private ReadOnly _hoverFonts As New Dictionary(Of Button, Font)()
    Private ReadOnly _currentScales As New Dictionary(Of Button, Double)()
    Private ReadOnly _targetScales As New Dictionary(Of Button, Double)()

    Private Const RestScale As Double = 1.0
    Private Const HoverScale As Double = 1.1
    Private Const Suavidade As Double = 0.15

    Private Sub Title_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Debug.Print("Title screen loaded")
        Label1.ForeColor = Color.Black

        Timer1.Interval = 50
        Timer1.Enabled = True

        Localization.LocalizeForm(Me)
        Dim tip As New ToolTip()
        tip.SetToolTip(Button7, My.Resources.Strings.LanguageToggleTooltip)

        Dim buttons As Button() = {Button1, Button2, Button3, Button4, Button5, Button6, Button7}
        For Each btn As Button In buttons
            btn.AutoSize = False
            _baseSizes(btn) = btn.Size
            _baseLocations(btn) = btn.Location
            _baseFonts(btn) = btn.Font
            _hoverFonts(btn) = New Font(btn.Font.FontFamily, CSng(btn.Font.Size * HoverScale), btn.Font.Style)
            _currentScales(btn) = RestScale
            _targetScales(btn) = RestScale

            AddHandler btn.MouseEnter, AddressOf HoverButton_MouseEnter
        Next
    End Sub

    Private Sub HoverButton_MouseEnter(sender As Object, e As EventArgs)
        Dim btn = TryCast(sender, Button)
        If btn Is Nothing Then Return

        btn.BringToFront()
        _targetScales(btn) = HoverScale
        If Not ReferenceEquals(btn.Font, _hoverFonts(btn)) Then
            btn.Font = _hoverFonts(btn)
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        UpdateRainbowLabel()
        UpdateButtonScales()
        GamepadInput.ProcessarMenu(Me)
#If DEBUG Then
        'Debug.Print($"Label color: {Label1.ForeColor}, Button1 scale: {_currentScales(Button1):F2}")
#End If
    End Sub

    Private Sub UpdateRainbowLabel()
        Dim t As Double = Environment.TickCount * 0.002

        Dim r As Integer = ClampByte(CInt((Math.Sin(t) + 1.0) * 127.5))
        Dim g As Integer = ClampByte(CInt((Math.Sin(t + 2.0943951) + 1.0) * 127.5)) ' +2π/3
        Dim b As Integer = ClampByte(CInt((Math.Sin(t + 4.1887902) + 1.0) * 127.5)) ' +4π/3

        Label1.ForeColor = Color.FromArgb(255, r, g, b)
    End Sub

    Private Sub UpdateButtonScales()
        Dim cursorPos As Point = Cursor.Position

        For Each btn As Button In _targetScales.Keys.ToList()
            ' Authoritative hover check using screen bounds (avoids MouseLeave jitter)
            Dim hovered As Boolean = btn.Visible AndAlso btn.Enabled AndAlso btn.RectangleToScreen(btn.ClientRectangle).Contains(cursorPos)
            Dim alvo As Double = If(hovered, HoverScale, RestScale)
            _targetScales(btn) = alvo

            If Not hovered AndAlso Not ReferenceEquals(btn.Font, _baseFonts(btn)) Then
                btn.Font = _baseFonts(btn)
            End If

            Dim atual As Double = _currentScales(btn)
            atual += (alvo - atual) * Suavidade
            If Math.Abs(alvo - atual) < 0.002 Then atual = alvo
            _currentScales(btn) = atual

            Dim baseSize As Size = _baseSizes(btn)
            Dim baseLoc As Point = _baseLocations(btn)

            ' Compute delta from base size so both axes stay symmetric
            Dim deltaW As Integer = CInt(Math.Round((baseSize.Width * atual - baseSize.Width) / 2.0)) * 2
            Dim deltaH As Integer = CInt(Math.Round((baseSize.Height * atual - baseSize.Height) / 2.0)) * 2

            Dim newSize As New Size(baseSize.Width + deltaW, baseSize.Height + deltaH)
            Dim newLoc As New Point(baseLoc.X - deltaW \ 2, baseLoc.Y - deltaH \ 2)

            If btn.Bounds <> New Rectangle(newLoc, newSize) Then
                btn.SuspendLayout()
                btn.Bounds = New Rectangle(newLoc, newSize)
                btn.ResumeLayout()
            End If
        Next
    End Sub

    Private Function ClampByte(value As Integer) As Integer
        If value < 0 Then Return 0
        If value > 255 Then Return 255
        Return value
    End Function

    Private Sub Title_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Timer1.Stop()
        SaveGame.SalvarAgora()
        For Each f As Font In _hoverFonts.Values
            f.Dispose()
        Next
        _hoverFonts.Clear()

        ' Fecha qualquer menu/nível escondido para não deixar o processo vivo em segundo plano
        If Not e.Cancel Then
            For Each f As Form In Application.OpenForms.Cast(Of Form)().ToList()
                If f IsNot Me Then f.Close()
            Next
        End If
    End Sub

    Private ReadOnly _labelClicks As String() = { ' funni
    My.Resources.Strings.ClickJoke01,
    My.Resources.Strings.ClickJoke02,
    My.Resources.Strings.ClickJoke03,
    My.Resources.Strings.ClickJoke04,
    My.Resources.Strings.ClickJoke05,
    My.Resources.Strings.ClickJoke06,
    My.Resources.Strings.ClickJoke07,
    My.Resources.Strings.ClickJoke08,
    My.Resources.Strings.ClickJoke09,
    My.Resources.Strings.ClickJoke10,
    My.Resources.Strings.ClickJoke11
}
    Private _labelClickIndex As Integer = 0

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Label1.Text = _labelClicks(_labelClickIndex)

        ' Advance and wrap around at the end (use Clamp/If instead if you want it to stop)
        _labelClickIndex = (_labelClickIndex + 1) Mod _labelClicks.Length
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' close title and open Tutorial (first game level)
        Debug.Print("Starting game...")
        Me.Hide()
        Dim Tutorial As New Tutorial()
        Tutorial.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Debug.Print("Starting lvl selector menu...")
        Me.Hide()
        Dim levelSelector As New LevelSelector()
        levelSelector.Show()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        MessageBox.Show("Thanks for playing!" & Environment.NewLine & "This game was made by: " & Environment.NewLine & "PatoFlamejanteTV")
    End Sub
End Class