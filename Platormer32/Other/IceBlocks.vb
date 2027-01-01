Partial Public Class GameLevel
    ''' <summary>Cor que marca uma plataforma de gelo (azul claro: 173, 216, 230).</summary>
    Private Shared ReadOnly CorGelo As Color = Color.FromArgb(255, 173, 216, 230)
    Private Shared ReadOnly ArgbGelo As Integer = CorGelo.ToArgb()

    ''' <summary>Conjunto de blocos de gelo registrados neste nível.</summary>
    Private ReadOnly _blocosGelo As New HashSet(Of Control)()

    ''' <summary>True enquanto o player tem contato direto com alguma plataforma de gelo.</summary>
    Protected Property EmContatoComGelo As Boolean = False

    ''' <summary>True quando o controle é uma plataforma de gelo.</summary>
    Protected Function EhBlocoDeGelo(ctrl As Control) As Boolean
        If ctrl Is Nothing Then Return False
        Return ctrl.BackColor.ToArgb() = ArgbGelo
    End Function

    ''' <summary>
    ''' Registra automaticamente controles azul-claro como sólidos de gelo
    ''' (e desliga UseVisualStyleBackColor para a cor aparecer no designer/jogo).
    ''' </summary>
    Protected Sub RegistrarBlocosDeGelo()
        For Each ctrl As Control In Me.Controls
            If ctrl Is PlayerControl OrElse ctrl Is FlagControl Then Continue For
            If EhBlocoDeGelo(ctrl) Then
                Dim btn = TryCast(ctrl, Button)
                If btn IsNot Nothing AndAlso btn.UseVisualStyleBackColor Then btn.UseVisualStyleBackColor = False
                _blocosGelo.Add(ctrl)
                If Not obstaculosCenario.Contains(ctrl) Then obstaculosCenario.Add(ctrl)
            End If
        Next
    End Sub

    ''' <summary>
    ''' Verifica contato direto do player com gelo (em cima, nas laterais ou qualquer
    ''' sobreposição de 1px). Enquanto houver contato, o momentum horizontal é mantido.
    ''' </summary>
    Protected Sub AtualizarContatoComGelo()
        EmContatoComGelo = False
        If _blocosGelo.Count = 0 OrElse PlayerControl Is Nothing Then Return

        Dim rect As Rectangle = RectJogador()
        For Each gelo In _blocosGelo
            If gelo Is Nothing OrElse Not gelo.Visible Then Continue For
            Dim r As Rectangle = gelo.Bounds
            ' Sonda de 1px ao redor detecta contato direto sem exigir sobreposição profunda
            Dim sonda As Rectangle = New Rectangle(rect.X - 1, rect.Y - 1, rect.Width + 2, rect.Height + 2)
            If sonda.IntersectsWith(r) Then
                EmContatoComGelo = True
                Return
            End If
        Next
    End Sub
End Class
