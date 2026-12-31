Public Class Form1
    Private ReadOnly teclasPressionadas As New HashSet(Of Keys)()
    Private WithEvents gameTimer As New Timer()

    Private playerPos As Point = New Point(10, 240) 'Point(100, 100)
    Private Const velocidade As Integer = 5

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        Me.DoubleBuffered = True

        gameTimer.Interval = 10 '16
        gameTimer.Start()

        Player.Left = playerPos.X
        Player.Top = playerPos.Y

        InicializarCenario()

        Debug.WriteLine("Jogo carregado")

#If DEBUG Then
        glassWindow() ' trasparencia do fundo
#End If
    End Sub

    ' Captura setas mesmo com botões/controles no Form
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Dim key As Keys = keyData And Keys.KeyCode

        If key = Keys.Left OrElse key = Keys.Right OrElse key = Keys.Up OrElse key = Keys.Down Then
            teclasPressionadas.Add(key)
            Return True ' Impede o WinForms de mudar foco com as setas
        End If

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub Form1_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        teclasPressionadas.Remove(e.KeyCode)
    End Sub

    Private Sub Form1_Deactivate(sender As Object, e As EventArgs) Handles MyBase.Deactivate
        teclasPressionadas.Clear()
    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        loopPrincipal()
    End Sub

    Private Sub Floor_Click(sender As Object, e As EventArgs) Handles Floor.Click
#If DEBUG Then
        Title.Show()
#End If
    End Sub
End Class