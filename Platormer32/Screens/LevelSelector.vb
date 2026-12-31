Public Class LevelSelector
    Private Sub LevelSelector_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Debug.Print("LevelSelector screen loaded")
    End Sub

    Private Sub imAshamedThatIAddedTooManyLevels()
        MessageBox.Show("Currently I haven't added this level to the game. Yet.", ":(", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


    Private Sub Tutorial_Click(sender As Object, e As EventArgs) Handles Tutorial.Click
        Me.Hide()
        Dim form1 As New Form1()
        form1.Show()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        imAshamedThatIAddedTooManyLevels()
    End Sub
End Class