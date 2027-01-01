Partial Public Class GameLevel

    ''' <summary>Retângulo atual do jogador em coordenadas do Form.</summary>
    Protected Function RectJogador() As Rectangle
        Return New Rectangle(playerPos.X, playerPos.Y, PlayerControl.Width, PlayerControl.Height)
    End Function

    ''' <summary>Retângulo do jogador numa posição arbitrária.</summary>
    Protected Function RectJogador(x As Integer, y As Integer) As Rectangle
        Return New Rectangle(x, y, PlayerControl.Width, PlayerControl.Height)
    End Function

    ''' <summary>Sincroniza o controle do jogador com playerPos.</summary>
    Protected Sub SincronizarJogador()
        If PlayerControl Is Nothing Then Return
        If PlayerControl.Left <> playerPos.X Then PlayerControl.Left = playerPos.X
        If PlayerControl.Top <> playerPos.Y Then PlayerControl.Top = playerPos.Y
    End Sub

    ''' <summary>Lê o eixo horizontal (-1, 0, +1) a partir das teclas pressionadas.</summary>
    Protected Function LerEixoX() As Integer
        Dim dx As Integer = 0
        If teclasPressionadas.Contains(Keys.Left) OrElse teclasPressionadas.Contains(Keys.A) Then dx -= 1
        If teclasPressionadas.Contains(Keys.Right) OrElse teclasPressionadas.Contains(Keys.D) Then dx += 1
        If dx = 0 Then dx = GamepadInput.EixoX
        Return dx
    End Function

    ''' <summary>Verifica contato lateral com paredes para wall slide / wall jump.</summary>
    Protected Sub verificarContatoParede()
        encostadoEsquerda = False
        encostadoDireita = False

        Dim margemY As Integer = Math.Min(6, PlayerControl.Height \ 4)
        Dim alturaSonda As Integer = Math.Max(1, PlayerControl.Height - margemY * 2)

        Dim probeEsquerda As New Rectangle(playerPos.X - 2, playerPos.Y + margemY, 2, alturaSonda)
        Dim probeDireita As New Rectangle(playerPos.X + PlayerControl.Width, playerPos.Y + margemY, 2, alturaSonda)

        For Each parede In paredesCenario
            If parede Is Nothing OrElse Not parede.Visible Then Continue For
            If probeEsquerda.IntersectsWith(parede.Bounds) Then encostadoEsquerda = True
            If probeDireita.IntersectsWith(parede.Bounds) Then encostadoDireita = True
        Next
    End Sub
End Class
