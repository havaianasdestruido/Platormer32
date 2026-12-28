Public Class Form1
    ' Sequência de animação: começa pequena (.), passa por -, cresce até @ e volta
    Private ReadOnly quadrosAscii As String() = {
        ".",
        "-",
        "--",
        "=-",
        "==-",
        "~==-",
        "#~==-",
        "@#~==-"
    }

    Private indiceQuadro As Integer = 0
    Private direcao As Integer = 1 ' 1 = adicionando/avançando, -1 = removendo/voltando

    Public Sub ListLol()
        Platform2.BeginUpdate()
        Try
            If Platform2.Items.Count = 0 Then
                Platform2.Items.Add(quadrosAscii(0))
            End If

            ' Atualiza o primeiro item para o quadro atual
            Platform2.Items(0) = quadrosAscii(indiceQuadro)

            ' Opcional: adiciona um "rastro" extra quando avança e remove quando volta
            If direcao = 1 Then
                If Platform2.Items.Count < 10 Then
                    Platform2.Items.Add("  " & quadrosAscii(indiceQuadro))
                End If
            Else
                If Platform2.Items.Count > 1 Then
                    Platform2.Items.RemoveAt(Platform2.Items.Count - 1)
                End If
            End If

            ' Avança ou volta o índice da animação
            indiceQuadro += direcao
            If indiceQuadro >= quadrosAscii.Length - 1 Then
                indiceQuadro = quadrosAscii.Length - 1
                direcao = -1
            ElseIf indiceQuadro <= 0 Then
                indiceQuadro = 0
                direcao = 1
            End If
        Finally
            Platform2.EndUpdate()
        End Try
    End Sub
End Class