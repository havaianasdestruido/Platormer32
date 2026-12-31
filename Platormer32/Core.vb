Public Class Form1
    Private velocidadeY As Single = 0.0F
    Private velocidadeX As Single = 0.0F
    Private gravidade As Single = 0.8F
    Private ReadOnly gravidadeMaxima As Single = 18.0F
    Private ReadOnly velocidadeMaximaParede As Single = 3.5F

    Private ReadOnly forcaPuloY As Single = -16.0F
    Private ReadOnly forcaWallJumpX As Single = 8.0F
    Private ReadOnly forcaWallJumpY As Single = -11.5F
    Private ReadOnly framesBloqueioWallJump As Integer = 10

    Private noChao As Boolean = False
    Private encostadoEsquerda As Boolean = False
    Private encostadoDireita As Boolean = False
    Private framesBloqueioInputX As Integer = 0
    Private puloSegurado As Boolean = False
    Private transicaoFaseEmAndamento As Boolean = False
    Private delayTransicao As Timer

    ' Listas de colisão do cenário
    Private obstaculosCenario As New List(Of Control)()
    Private paredesCenario As New List(Of Control)()

    Private Sub InicializarCenario()
        obstaculosCenario.Clear()
        paredesCenario.Clear()

        ' Todos os sólidos (chão, paredes e plataformas)
        obstaculosCenario.AddRange({Floor, Wall, Platform1, Platform2, Platform3})

        ' Objetos que permitem wall slide / wall jump
        paredesCenario.AddRange({Wall, Platform1, Platform2, Platform3})
    End Sub

    'Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    'InicializarCenario()
    'End Sub

    Public Sub loopPrincipal()
        If transicaoFaseEmAndamento Then Return
        If obstaculosCenario.Count = 0 Then InicializarCenario()

        Dim dx As Integer = 0
        Dim dy As Integer = 0

        If teclasPressionadas.Contains(Keys.Left) Then dx -= 1
        If teclasPressionadas.Contains(Keys.Right) Then dx += 1

        verificarContatoParede()

        Dim querPularAgora As Boolean = teclasPressionadas.Contains(Keys.Space) OrElse teclasPressionadas.Contains(Keys.Up)
        Dim puloPressionadoNesteFrame As Boolean = querPularAgora AndAlso (Not puloSegurado)
        puloSegurado = querPularAgora

        If puloPressionadoNesteFrame Then
            If noChao Then
                velocidadeY = forcaPuloY
                noChao = False
            ElseIf encostadoEsquerda Then
                velocidadeY = forcaWallJumpY
                velocidadeX = forcaWallJumpX
                framesBloqueioInputX = framesBloqueioWallJump
            ElseIf encostadoDireita Then
                velocidadeY = forcaWallJumpY
                velocidadeX = -forcaWallJumpX
                framesBloqueioInputX = framesBloqueioWallJump
            End If
        End If

        tratarInput(dx, dy)
        calcularGravidade()
        doAnimation() ' animação dos controles
        VerificarCheckBox1()
    End Sub

    Private Sub VerificarCheckBox1()
        If transicaoFaseEmAndamento OrElse CheckBox1 Is Nothing OrElse Not CheckBox1.Visible Then Return

        Dim rectPlayer As New Rectangle(playerPos.X, playerPos.Y, Player.Width, Player.Height)

        If rectPlayer.IntersectsWith(CheckBox1.Bounds) Then
            transicaoFaseEmAndamento = True
            CheckBox1.Checked = True
            CheckBox1.Refresh()

            delayTransicao = New Timer() With {.Interval = 250}
            AddHandler delayTransicao.Tick, AddressOf AbrirForm2EFecharForm1
            delayTransicao.Start()
        End If
    End Sub

    Private Sub AbrirForm2EFecharForm1(sender As Object, e As EventArgs)
        If delayTransicao IsNot Nothing Then
            delayTransicao.Stop()
            RemoveHandler delayTransicao.Tick, AddressOf AbrirForm2EFecharForm1
            delayTransicao.Dispose()
            delayTransicao = Nothing
        End If

        If Me.InvokeRequired Then
            Me.Invoke(Sub() AbrirForm2EFecharForm1(sender, e))
            Return
        End If

        Dim f2 As New Form2()
        f2.Show()
        Me.Close()
    End Sub

    Private Sub verificarContatoParede()
        encostadoEsquerda = False
        encostadoDireita = False

        Dim margemY As Integer = Math.Min(6, Player.Height \ 4)
        Dim alturaSonda As Integer = Math.Max(1, Player.Height - margemY * 2)

        Dim probeEsquerda As New Rectangle(playerPos.X - 2, playerPos.Y + margemY, 2, alturaSonda)
        Dim probeDireita As New Rectangle(playerPos.X + Player.Width, playerPos.Y + margemY, 2, alturaSonda)

        For Each parede In paredesCenario
            If parede Is Nothing OrElse Not parede.Visible Then Continue For
            If probeEsquerda.IntersectsWith(parede.Bounds) Then encostadoEsquerda = True
            If probeDireita.IntersectsWith(parede.Bounds) Then encostadoDireita = True
        Next
    End Sub

    Public Sub tratarInput(dx As Integer, dy As Integer)
        Dim passoX As Integer
        If framesBloqueioInputX > 0 Then
            framesBloqueioInputX -= 1
            If framesBloqueioInputX < framesBloqueioWallJump \ 2 AndAlso dx <> 0 Then
                velocidadeX = (velocidadeX * 0.7F) + (dx * velocidade * 0.3F)
            End If
            passoX = CInt(Math.Round(velocidadeX))
        Else
            velocidadeX = dx * velocidade
            passoX = dx * velocidade
        End If

        ' 1. Movimento e colisão no eixo X
        If passoX <> 0 Then
            Dim proximoX As Integer = playerPos.X + passoX
            Dim rectX As New Rectangle(proximoX, playerPos.Y, Player.Width, Player.Height)

            For Each obs In obstaculosCenario
                If obs Is Nothing OrElse Not obs.Visible Then Continue For
                If rectX.IntersectsWith(obs.Bounds) Then
#If DEBUG Then
                    Debug.WriteLine($"boop X em {obs.Name}.")
#End If
                    If passoX > 0 Then
                        proximoX = obs.Left - Player.Width
                    Else
                        proximoX = obs.Right
                    End If
                    velocidadeX = 0.0F
                    framesBloqueioInputX = 0
                    rectX.X = proximoX
                End If
            Next
            playerPos.X = proximoX
        End If

        ' 2. Movimento vertical livre apenas no chão (se ainda usar)
        If dy <> 0 AndAlso noChao Then
            Dim proximoY As Integer = playerPos.Y + dy * velocidade
            Dim rectY As New Rectangle(playerPos.X, proximoY, Player.Width, Player.Height)

            For Each obs In obstaculosCenario
                If obs Is Nothing OrElse Not obs.Visible Then Continue For
                If rectY.IntersectsWith(obs.Bounds) Then
                    If dy > 0 Then
                        proximoY = obs.Top - Player.Height
                    Else
                        proximoY = obs.Bottom
                    End If
                    rectY.Y = proximoY
                End If
            Next
            playerPos.Y = proximoY
        End If

        Player.Left = playerPos.X
        Player.Top = playerPos.Y

#If DEBUG Then
        nerdisse()
        Debug.WriteLine($"Input tratado -> X={playerPos.X}, Y={playerPos.Y}, L={encostadoEsquerda}, R={encostadoDireita}, lock={framesBloqueioInputX}")
#End If
    End Sub

    Private Sub calcularGravidade()
        velocidadeY = Math.Min(velocidadeY + gravidade, gravidadeMaxima)

        Dim deslizandoNaParede As Boolean = (Not noChao) AndAlso velocidadeY > 0.0F AndAlso (encostadoEsquerda OrElse encostadoDireita)
        If deslizandoNaParede AndAlso velocidadeY > velocidadeMaximaParede Then
            velocidadeY = velocidadeMaximaParede
        End If

        Dim passoY As Integer = CInt(Math.Ceiling(velocidadeY))
        Dim proximoY As Integer = playerPos.Y + passoY
        Dim rectY As New Rectangle(playerPos.X, proximoY, Player.Width, Player.Height)

        noChao = False

        For Each obs In obstaculosCenario
            If obs Is Nothing OrElse Not obs.Visible Then Continue For
            If rectY.IntersectsWith(obs.Bounds) Then
                If passoY >= 0 Then
                    proximoY = obs.Top - Player.Height
                    velocidadeY = 0.0F
                    noChao = True
                Else
                    proximoY = obs.Bottom
                    velocidadeY = 0.0F
                End If
                rectY.Y = proximoY
            End If
        Next

        playerPos.Y = proximoY
        Player.Top = playerPos.Y
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If delayTransicao IsNot Nothing Then
            delayTransicao.Stop()
            RemoveHandler delayTransicao.Tick, AddressOf AbrirForm2EFecharForm1
            delayTransicao.Dispose()
            delayTransicao = Nothing
        End If
        MyBase.OnFormClosing(e)
    End Sub
End Class