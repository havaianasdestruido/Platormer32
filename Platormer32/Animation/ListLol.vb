Partial Public Class GameLevel
    ' Sequência de animação: começa pequena (.), passa por -, cresce até @ e volta
    Private ReadOnly quadrosAscii As String() = {
        "@",
        "%",
        "#",
        "*",
        "+",
        "=",
        "-",
        ":",
        "."
    }

    Private ReadOnly _indiceQuadroLista As New Dictionary(Of CheckedListBox, Integer)()
    Private ReadOnly _direcaoLista As New Dictionary(Of CheckedListBox, Integer)()

    ''' <summary>ASCII pulse animation for any CheckedListBox; unused unless a level calls it.</summary>
    Protected Sub AnimarListaAscii(lista As CheckedListBox)
        If lista Is Nothing Then Return

        Dim indiceQuadro As Integer = 0
        Dim direcao As Integer = 1

        If Not _indiceQuadroLista.TryGetValue(lista, indiceQuadro) Then
            _indiceQuadroLista(lista) = 0
            _direcaoLista(lista) = 1
        End If
        direcao = _direcaoLista(lista)

        lista.BeginUpdate()
        Try
            If lista.Items.Count = 0 Then
                lista.Items.Add(quadrosAscii(0))
            End If

            ' Atualiza o primeiro item para o quadro atual
            lista.Items(0) = quadrosAscii(indiceQuadro)

            ' Opcional: adiciona um "rastro" extra quando avança e remove quando volta
            If direcao = 1 Then
                If lista.Items.Count < 10 Then
                    lista.Items.Add("  " & quadrosAscii(indiceQuadro))
                End If
            Else
                If lista.Items.Count > 1 Then
                    lista.Items.RemoveAt(lista.Items.Count - 1)
                End If
            End If

            ' Avança ou volta o índice do quadro
            indiceQuadro += direcao
            If indiceQuadro >= quadrosAscii.Length - 1 Then
                indiceQuadro = quadrosAscii.Length - 1
                direcao = -1
            ElseIf indiceQuadro <= 0 Then
                indiceQuadro = 0
                direcao = 1
            End If

            _indiceQuadroLista(lista) = indiceQuadro
            _direcaoLista(lista) = direcao
        Finally
            lista.EndUpdate()
        End Try
    End Sub
End Class
