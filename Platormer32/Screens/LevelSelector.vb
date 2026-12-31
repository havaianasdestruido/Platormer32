Public Class LevelSelector
    Private Sub LevelSelector_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Debug.Print("LevelSelector screen loaded")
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
        AbrirNivel(New Form1()) ' Tutorial
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        AbrirNivel(New Form2()) ' Level 1
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        AbrirNivel(New Form3()) ' Level 3
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub
End Class
