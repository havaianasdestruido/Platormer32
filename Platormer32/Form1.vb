Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Drawing
Imports System.Windows.Forms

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

        Debug.WriteLine("Jogo carregado")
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

    Public Sub tratarInput(dx As Integer, dy As Integer)
        If dx = 0 AndAlso dy = 0 Then Exit Sub

        'calcular colisão (Player e Floor)

        If Player.Bounds.IntersectsWith(Floor.Bounds) Then
            Debug.WriteLine("boop.")

            If dy > 0 Then ' Movendo para baixo
                playerPos.Y = Floor.Top - Player.Height
            ElseIf dy < 0 Then ' Movendo para cima
                playerPos.Y = Floor.Bottom
            End If
        End If

        playerPos.X += dx * velocidade
        playerPos.Y += dy * velocidade

        'Button1.Location = playerPos
        Player.Left = playerPos.X
        Player.Top = playerPos.Y

#If DEBUG Then
        nerdisse()
#End If
        Debug.WriteLine($"Input tratado -> X={playerPos.X}, Y={playerPos.Y}")
    End Sub
    Private Sub nerdisse()
        'change title
        Me.Text = $"Input tratado -> X={playerPos.X}, Y={playerPos.Y}"
    End Sub

    Public Sub loopPrincipal()
        Dim dx As Integer = 0
        Dim dy As Integer = 0

        If teclasPressionadas.Contains(Keys.Left) Then dx -= 1
        If teclasPressionadas.Contains(Keys.Right) Then dx += 1
        If teclasPressionadas.Contains(Keys.Up) Then dy -= 1
        If teclasPressionadas.Contains(Keys.Down) Then dy += 1

        tratarInput(dx, dy)
    End Sub
End Class