Public Class Form1
    Private valorAtualTB2 As Double = 0.0
    Private inicializadoTB2 As Boolean = False

    Public Sub TB2()
        If Not inicializadoTB2 Then
            valorAtualTB2 = Math.Max(CDbl(Platform3.Minimum), Math.Min(CDbl(Platform3.Maximum), CDbl(Platform3.Value)))
            inicializadoTB2 = True
        End If

        Dim hitboxTB As New Rectangle(
            Platform3.Left - 2,
            Platform3.Top - 2,
            Platform3.Width + 4,
            Platform3.Height + 4
        )

        If Player.Bounds.IntersectsWith(hitboxTB) Then
            ' Posição relativa dentro da TrackBar (em vez de X global da tela)
            Dim relX As Double = (Player.Left - Platform3.Left) / 4.0

            Dim alvo As Double = Math.Max(CDbl(Platform3.Minimum), Math.Min(CDbl(Platform3.Maximum), relX))

            ' Interpolação suave (0.05 a 0.35)
            Dim suavidade As Double = 0.15
            valorAtualTB2 += (alvo - valorAtualTB2) * suavidade
        End If

        Dim valorClipado As Integer = CInt(Math.Round(valorAtualTB2))
        valorClipado = Math.Max(Platform3.Minimum, Math.Min(Platform3.Maximum, valorClipado))

        Platform3.Value = valorClipado
    End Sub
End Class