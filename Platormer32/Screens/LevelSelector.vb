Public Class LevelSelector
    Private WithEvents _gamepadTimer As New Timer() With {.Interval = 50}

    Private Sub LevelSelector_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Debug.Print("LevelSelector screen loaded")
        _gamepadTimer.Start()
    End Sub

    Private Sub _gamepadTimer_Tick(sender As Object, e As EventArgs) Handles _gamepadTimer.Tick
        GamepadInput.ProcessarMenu(Me)
    End Sub

    Private _fechandoTudo As Boolean = False

    Private Sub LevelSelector_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If _fechandoTudo OrElse e.Cancel Then Return
        _fechandoTudo = True
        ' Fecha todos os forms (inclusive o Title escondido) para encerrar o processo
        For Each f As Form In Application.OpenForms.Cast(Of Form)().ToList()
            If f IsNot Me Then f.Close()
        Next
    End Sub

    Private Sub imAshamedThatIAddedTooManyLevels()
        MessageBox.Show("Currently I haven't added this level to the game. Yet.", ":(", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ''' <summary>Abre um nível a partir do menu, escondendo o seletor.</summary>
    Private Sub AbrirNivel(nivel As Form)
        Me.Hide()
        nivel.Show()
    End Sub

    Private Sub Tutorial_Click(sender As Object, e As EventArgs) Handles Tutorial.Click
        AbrirNivel(New Tutorial()) ' Tutorial
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        AbrirNivel(New Fase01()) ' Level 1
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        AbrirNivel(New Fase02()) ' Level 3
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        AbrirNivel(New Fase03()) ' Level 4
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        AbrirNivel(New Fase04()) ' Level 5
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub
End Class
