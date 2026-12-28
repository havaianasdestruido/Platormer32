Public Class Form1
    Public Sub TBAnim()
        Dim valorAtual As Double = 0.0
        Dim inicializado As Boolean = False


        If Not inicializado Then
            valorAtual = Math.Max(CDbl(Platform1.Minimum), Math.Min(CDbl(Platform1.Maximum), CDbl(Platform1.Value)))
            inicializado = True
        End If

        ' Só segue quando o Player encosta na TrackBar (com folga de 2px para não falhar na borda)
        Dim hitboxTB As New Rectangle(
        Platform1.Left - 2,
        Platform1.Top - 2,
        Platform1.Width + 4,
        Platform1.Height + 4
    )

        If Player.Bounds.IntersectsWith(hitboxTB) Then
            Dim alvo As Double = Player.Left / 4.0

            If alvo < Platform1.Minimum Then
                alvo = Platform1.Minimum
            ElseIf alvo > Platform1.Maximum Then
                alvo = Platform1.Maximum
            End If

            ' Interpolação suave (ajuste entre 0.05 e 0.35)
            Dim suavidade As Double = 0.15
            valorAtual += (alvo - valorAtual) * suavidade
        End If

        Dim valorClipado As Integer = CInt(Math.Round(valorAtual))
        valorClipado = Math.Max(Platform1.Minimum, Math.Min(Platform1.Maximum, valorClipado))

        Platform1.Value = valorClipado
    End Sub
End Class