''' <summary>
''' Base class shared by every platformer level form.
''' A level supplies its controls through SetupLevel (or the Get* overrides);
''' physics, input and flag/level transitions are handled here so new levels
''' need minimal code.
''' </summary>
Public Class GameLevel
    Inherits Form

#Region "Physics tuning"

    Private velocidadeY As Single = 0.0F
    Private velocidadeX As Single = 0.0F
    Protected ReadOnly gravidade As Single = 0.8F
    Protected ReadOnly gravidadeMaxima As Single = 18.0F
    Protected ReadOnly velocidadeMaximaParede As Single = 3.5F

    Protected ReadOnly forcaPuloY As Single = -16.0F
    Protected ReadOnly forcaWallJumpX As Single = 8.0F
    Protected ReadOnly forcaWallJumpY As Single = -11.5F
    Protected ReadOnly framesBloqueioWallJump As Integer = 10

    ''' <summary>Quanto do momentum horizontal vira impulso vertical no pulo.</summary>
    Protected ReadOnly fatorMomentumPulo As Single = 0.32F

    ''' <summary>Aceleração horizontal ao acelerar (px/frame²) no chão e no ar.</summary>
    Protected ReadOnly aceleracaoChao As Single = 1.4F
    Protected ReadOnly aceleracaoAr As Single = 0.9F

    ''' <summary>Frenagem/redirecionamento quando o input é oposto ao momentum.</summary>
    Protected ReadOnly frenagemChao As Single = 2.0F
    Protected ReadOnly frenagemAr As Single = 1.3F

    ''' <summary>Retenção de velocidade quando NÃO há input (inércia / coasting).</summary>
    Protected ReadOnly atritoChao As Single = 0.82F
    Protected ReadOnly atritoAr As Single = 0.99F

    ''' <summary>Cortes de altura do pulo ao soltar o botão.</summary>
    Protected ReadOnly cortePulo As Single = 0.55F

    ''' <summary>Frames de tolerância para pular após sair do chão (coyote time).</summary>
    Private Const CoyoteFrames As Integer = 8

    ''' <summary>Frames de buffer para pulo apertado antes de aterrissar.</summary>
    Private Const BufferPuloFrames As Integer = 8

    ''' <summary>Limite de velocidade horizontal do jogador.</summary>
    Protected ReadOnly velocidadeMaximaX As Single = 18.0F

    Protected ReadOnly velocidade As Integer = 5

#End Region

#Region "State"

    Private noChao As Boolean = False
    Private encostadoEsquerda As Boolean = False
    Private encostadoDireita As Boolean = False
    Private framesBloqueioInputX As Integer = 0
    Private puloSegurado As Boolean = False
    Private framesCoyote As Integer = 0
    Private framesBufferPulo As Integer = 0
    Private transicaoFaseEmAndamento As Boolean = False
    Private delayTransicao As Timer
    Private inicializado As Boolean = False

    Protected ReadOnly teclasPressionadas As New HashSet(Of Keys)()
    Private WithEvents gameTimer As New Timer()

    ''' <summary>Player position in form coordinates, kept in sync with PlayerControl.</summary>
    Protected playerPos As Point = New Point(10, 240)

    ''' <summary>The movable player control (concrete levels assign this in SetupLevel).</summary>
    Protected Property PlayerControl As Control

    ''' <summary>The flag/checkpoint control that advances to the next level (optional).</summary>
    Protected Property FlagControl As CheckBox

    ''' <summary>All solid controls (floors, walls, platforms).</summary>
    Private ReadOnly obstaculosCenario As New List(Of Control)()

    ''' <summary>Solids that allow wall slide / wall jump.</summary>
    Private ReadOnly paredesCenario As New List(Of Control)()

    ''' <summary>TrackBars acting as conveyor belts (fixed in place, carry the player on top).</summary>
    Private ReadOnly trackBarsAnimados As New List(Of TrackBar)()

    ''' <summary>The solid the player is currently standing on (set by gravity collision).</summary>
    Protected Property StandingOn As Control

    ''' <summary>TrackBars whose conveyor pushes the player to the left instead of the right.</summary>
    Private ReadOnly _conveyoresInvertidos As New HashSet(Of TrackBar)()

    Protected Function IsConveyorReversed(tb As TrackBar) As Boolean
        Return _conveyoresInvertidos.Contains(tb)
    End Function

    ''' <summary>Factory for the next level; Nothing means the flag is disabled.</summary>
    Private proximaFaseFactory As Func(Of Form)

    ''' <summary>Delay in ms between touching the flag and switching levels.</summary>
    Private ReadOnly _delayTransicaoMs As Integer = 250

    ''' <summary>Y abaixo do qual o jogador é considerado fora do mapa e o nível reinicia.</summary>
    Protected Overridable ReadOnly Property LimiteQueda As Integer
        Get
            Return Me.ClientSize.Height + 100
        End Get
    End Property

#End Region

#Region "Level setup"

    ''' <summary>
    ''' Called once by each level's Load handler. Registers the level's controls and
    ''' starts the game loop. Arguments may be Nothing where a level has no such control.
    ''' </summary>
    Protected Sub SetupLevel(player As Control,
                             flag As CheckBox,
                             proximaFase As Func(Of Form),
                             Optional solids As IEnumerable(Of Control) = Nothing,
                             Optional walls As IEnumerable(Of Control) = Nothing,
                             Optional animatedTrackBars As IEnumerable(Of TrackBar) = Nothing,
                             Optional startPos As Point = Nothing,
                             Optional reversedConveyors As IEnumerable(Of TrackBar) = Nothing)
        Me.KeyPreview = True
        Me.DoubleBuffered = True

        PlayerControl = player
        FlagControl = flag
        proximaFaseFactory = proximaFase

        If startPos <> Point.Empty Then playerPos = startPos
        If PlayerControl IsNot Nothing Then
            PlayerControl.Left = playerPos.X
            PlayerControl.Top = playerPos.Y
        End If

        SaveGame.GarantirArquivo()
        InicializarCenario(solids, walls, animatedTrackBars, reversedConveyors)
        RegistrarBlocosQuebraveis()

        gameTimer.Interval = 10
        gameTimer.Start()

        inicializado = True
        Debug.WriteLine("Level loaded: " & Me.Name)
    End Sub

    ''' <summary>Override to supply controls by name without listing every one at the call site.</summary>
    Protected Overridable Function GetSolids() As IEnumerable(Of Control)
        Return Nothing
    End Function

    Protected Overridable Function GetWallSolids() As IEnumerable(Of Control)
        Return Nothing
    End Function

    Protected Overridable Function GetAnimatedTrackBars() As IEnumerable(Of TrackBar)
        Return Nothing
    End Function

    ''' <summary>Returns the registered animated TrackBars for the animation helper.</summary>
    Protected Function RegisteredTrackBars() As IEnumerable(Of TrackBar)
        Return trackBarsAnimados
    End Function

    Protected Overridable Function GetFlagControl() As CheckBox
        Return Nothing
    End Function

    Protected Overridable Function GetPlayerControl() As Control
        Return Nothing
    End Function

    Protected Overridable Function CreateNextLevel() As Form
        Return Nothing
    End Function

    ''' <summary>Convenience overload: discovers controls via the overridable Get* methods.</summary>
    Protected Sub SetupLevel()
        SetupLevel(GetPlayerControl(),
                   GetFlagControl(),
                   AddressOf CreateNextLevel,
                   GetSolids(),
                   GetWallSolids(),
                   GetAnimatedTrackBars())
    End Sub

    Private Sub InicializarCenario(solids As IEnumerable(Of Control),
                                   walls As IEnumerable(Of Control),
                                   animatedTrackBars As IEnumerable(Of TrackBar),
                                   Optional reversedConveyors As IEnumerable(Of TrackBar) = Nothing)
        obstaculosCenario.Clear()
        paredesCenario.Clear()
        trackBarsAnimados.Clear()
        _conveyoresInvertidos.Clear()

        If solids IsNot Nothing Then
            For Each ctrl In solids
                If ctrl IsNot Nothing AndAlso Not obstaculosCenario.Contains(ctrl) Then
                    obstaculosCenario.Add(ctrl)
                End If
            Next
        End If

        If walls IsNot Nothing Then
            For Each ctrl In walls
                If ctrl IsNot Nothing AndAlso Not paredesCenario.Contains(ctrl) Then
                    paredesCenario.Add(ctrl)
                End If
            Next
        End If

        If animatedTrackBars IsNot Nothing Then
            For Each tb In animatedTrackBars
                If tb IsNot Nothing Then
                    If Not trackBarsAnimados.Contains(tb) Then trackBarsAnimados.Add(tb)
                    ' Conveyor TrackBars are platforms: always solid so the player can stand on them.
                    If Not obstaculosCenario.Contains(tb) Then obstaculosCenario.Add(tb)
                End If
            Next
        End If

        If reversedConveyors IsNot Nothing Then
            For Each tb In reversedConveyors
                If tb IsNot Nothing Then _conveyoresInvertidos.Add(tb)
            Next
        End If
    End Sub

#End Region

#Region "Input"

    ' Captura setas mesmo com botões/controles no Form
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Dim key As Keys = keyData And Keys.KeyCode

        If key = Keys.Left OrElse key = Keys.Right OrElse key = Keys.Up OrElse key = Keys.Down Then
            teclasPressionadas.Add(key)
            Return True ' Impede o WinForms de mudar foco com as setas
        End If

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub Form_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        teclasPressionadas.Remove(e.KeyCode)
    End Sub

    Private Sub Form_Deactivate(sender As Object, e As EventArgs) Handles MyBase.Deactivate
        teclasPressionadas.Clear()
    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        loopPrincipal()
    End Sub

#End Region

#Region "Game loop"

    Public Sub loopPrincipal()
        If Not inicializado OrElse transicaoFaseEmAndamento Then Return
        If PlayerControl Is Nothing Then Return
        If obstaculosCenario.Count = 0 Then InicializarCenario(GetSolids(), GetWallSolids(), GetAnimatedTrackBars())

        Dim dx As Integer = 0
        Dim dy As Integer = 0

        If teclasPressionadas.Contains(Keys.Left) Then dx -= 1
        If teclasPressionadas.Contains(Keys.Right) Then dx += 1

        verificarContatoParede()

        Dim querPularAgora As Boolean = teclasPressionadas.Contains(Keys.Space) OrElse teclasPressionadas.Contains(Keys.Up)
        Dim puloPressionadoNesteFrame As Boolean = querPularAgora AndAlso (Not puloSegurado)
        puloSegurado = querPularAgora

        If puloPressionadoNesteFrame Then framesBufferPulo = BufferPuloFrames
        If framesBufferPulo > 0 Then framesBufferPulo -= 1

        ' Variable jump height: soltar o botão durante a subida corta o pulo
        If Not querPularAgora AndAlso velocidadeY < 0.0F Then
            velocidadeY *= cortePulo
        End If

        ' Coyote time: ainda pode pular por alguns frames após deixar o chão
        If noChao Then
            framesCoyote = CoyoteFrames
        ElseIf framesCoyote > 0 Then
            framesCoyote -= 1
        End If

        Dim podePularDoChao As Boolean = (noChao OrElse framesCoyote > 0) AndAlso framesBufferPulo > 0

        If podePularDoChao Then
            ' O momentum horizontal da esteira vira impulso vertical no pulo
            Dim impulsoMomentum As Single = Math.Abs(velocidadeX) * fatorMomentumPulo
            velocidadeY = forcaPuloY - impulsoMomentum
            noChao = False
            StandingOn = Nothing
            framesCoyote = 0
            framesBufferPulo = 0
        ElseIf puloPressionadoNesteFrame Then
            If encostadoEsquerda Then
                velocidadeY = forcaWallJumpY
                velocidadeX = forcaWallJumpX
                framesBloqueioInputX = framesBloqueioWallJump
                framesBufferPulo = 0
            ElseIf encostadoDireita Then
                velocidadeY = forcaWallJumpY
                velocidadeX = -forcaWallJumpX
                framesBloqueioInputX = framesBloqueioWallJump
                framesBufferPulo = 0
            End If
        End If

        tratarInput(dx, dy)
        calcularGravidade()
        ProcessarQuebras()
        doAnimation() ' animação dos controles
        AtualizarFragmentos()
        VerificarFlag()
        VerificarQuedaForaDoMapa()
    End Sub

    ''' <summary>Se o jogador cair para baixo do mapa, reinicia o nível atual.</summary>
    Private Sub VerificarQuedaForaDoMapa()
        If transicaoFaseEmAndamento Then Return
        If playerPos.Y > LimiteQueda Then
            transicaoFaseEmAndamento = True
            ReiniciarNivel()
        End If
    End Sub

    ''' <summary>Abre uma nova instância deste mesmo formulário e fecha a atual.</summary>
    Private Sub ReiniciarNivel()
        If Me.InvokeRequired Then
            Me.Invoke(Sub() ReiniciarNivel())
            Return
        End If

        gameTimer.Stop()

        Dim novoNivel As Form = TryCast(Activator.CreateInstance(Me.GetType()), Form)
        If novoNivel IsNot Nothing Then
            novoNivel.Show()
            Me.Close()
        Else
            transicaoFaseEmAndamento = False
        End If
    End Sub

    Private Sub VerificarFlag()
        If transicaoFaseEmAndamento OrElse FlagControl Is Nothing OrElse Not FlagControl.Visible Then Return

        Dim rectPlayer As New Rectangle(playerPos.X, playerPos.Y, PlayerControl.Width, PlayerControl.Height)

        If rectPlayer.IntersectsWith(FlagControl.Bounds) Then
            transicaoFaseEmAndamento = True
            FlagControl.Checked = True
            FlagControl.Refresh()

            delayTransicao = New Timer() With {.Interval = _delayTransicaoMs}
            AddHandler delayTransicao.Tick, AddressOf AvancarFase
            delayTransicao.Start()
        End If
    End Sub

    Private Sub AvancarFase(sender As Object, e As EventArgs)
        If delayTransicao IsNot Nothing Then
            delayTransicao.Stop()
            RemoveHandler delayTransicao.Tick, AddressOf AvancarFase
            delayTransicao.Dispose()
            delayTransicao = Nothing
        End If

        If Me.InvokeRequired Then
            Me.Invoke(Sub() AvancarFase(sender, e))
            Return
        End If

        gameTimer.Stop()

        If proximaFaseFactory IsNot Nothing Then
            Dim proximaFase As Form = proximaFaseFactory()
            If proximaFase IsNot Nothing Then
                proximaFase.Show()
                Me.Close()
                Return
            End If
        End If

        ' Sem próxima fase configurada: permanece na fase atual.
        transicaoFaseEmAndamento = False
    End Sub

    Private Sub verificarContatoParede()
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

    Public Sub tratarInput(dx As Integer, dy As Integer)
        Dim passoX As Integer
        If framesBloqueioInputX > 0 Then
            framesBloqueioInputX -= 1
            If framesBloqueioInputX < framesBloqueioWallJump \ 2 AndAlso dx <> 0 Then
                velocidadeX = (velocidadeX * 0.7F) + (dx * velocidade * 0.3F)
            End If
        Else
            ' Alvo: input do jogador; a esteira acelera o momentum separadamente (TB.vb)
            Dim alvoX As Single = dx * velocidade
            Dim naEsteira As Boolean = (noChao AndAlso StandingOn IsNot Nothing AndAlso Math.Abs(VelocidadeEsteira(StandingOn)) > 0.0F)

            If alvoX <> 0.0F Then
                ' Input sempre tem prioridade: acelera ou freia/redireciona com taxa própria
                Dim taxa As Single
                If Math.Sign(velocidadeX) <> 0 AndAlso Math.Sign(velocidadeX) <> Math.Sign(alvoX) Then
                    ' Trocar de direção / frear: responsivo tanto no chão quanto no ar
                    taxa = If(noChao, frenagemChao, frenagemAr)
                ElseIf Math.Abs(velocidadeX) <= Math.Abs(alvoX) Then
                    taxa = If(noChao, aceleracaoChao, aceleracaoAr)
                Else
                    ' Já está mais rápido que o alvo no mesmo sentido: preserva momentum
                    ' (na esteira mantém a velocidade da esteira; no ar só perde um pouco)
                    taxa = If(noChao, 0.0F, 0.15F)
                End If

                If velocidadeX < alvoX Then
                    velocidadeX = Math.Min(alvoX, velocidadeX + taxa)
                ElseIf velocidadeX > alvoX Then
                    velocidadeX = Math.Max(alvoX, velocidadeX - taxa)
                End If
            ElseIf Not naEsteira Then
                ' Sem input: inércia / coasting (no ar quase não perde velocidade)
                velocidadeX *= If(noChao, atritoChao, atritoAr)
                If Math.Abs(velocidadeX) < 0.05F Then velocidadeX = 0.0F
            End If

            velocidadeX = Math.Max(-velocidadeMaximaX, Math.Min(velocidadeMaximaX, velocidadeX))
        End If

        passoX = CInt(Math.Round(velocidadeX))

        ' 1. Movimento e colisão no eixo X
        If passoX <> 0 Then
            Dim proximoX As Integer = playerPos.X + passoX
            Dim rectX As New Rectangle(proximoX, playerPos.Y, PlayerControl.Width, PlayerControl.Height)

            For Each obs In obstaculosCenario
                If obs Is Nothing OrElse Not obs.Visible Then Continue For
                If rectX.IntersectsWith(obs.Bounds) Then
                    '#If DEBUG Then
                    'Debug.WriteLine($"boop X em {obs.Name}.")
                    '#End If
                    If EhBlocoQuebravel(obs) Then
                        AgendarQuebra(obs)
                        Continue For
                    End If
                    If passoX > 0 Then
                        proximoX = obs.Left - PlayerControl.Width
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
            Dim rectY As New Rectangle(playerPos.X, proximoY, PlayerControl.Width, PlayerControl.Height)

            For Each obs In obstaculosCenario
                If obs Is Nothing OrElse Not obs.Visible Then Continue For
                If rectY.IntersectsWith(obs.Bounds) Then
                    If EhBlocoQuebravel(obs) Then
                        AgendarQuebra(obs)
                        Continue For
                    End If
                    If dy > 0 Then
                        proximoY = obs.Top - PlayerControl.Height
                    Else
                        proximoY = obs.Bottom
                    End If
                    rectY.Y = proximoY
                End If
            Next
            playerPos.Y = proximoY
        End If

        PlayerControl.Left = playerPos.X
        PlayerControl.Top = playerPos.Y
        'not needed anymore
        '#If DEBUG Then
        'nerdisse()
        'Debug.WriteLine($"Input tratado -> X={playerPos.X}, Y={playerPos.Y}, L={encostadoEsquerda}, R={encostadoDireita}, lock={framesBloqueioInputX}")
        '#End If
    End Sub

    Private Sub calcularGravidade()
        velocidadeY = Math.Min(velocidadeY + gravidade, gravidadeMaxima)

        Dim deslizandoNaParede As Boolean = (Not noChao) AndAlso velocidadeY > 0.0F AndAlso (encostadoEsquerda OrElse encostadoDireita)
        If deslizandoNaParede AndAlso velocidadeY > velocidadeMaximaParede Then
            velocidadeY = velocidadeMaximaParede
        End If

        Dim passoY As Integer = CInt(Math.Ceiling(velocidadeY))
        Dim proximoY As Integer = playerPos.Y + passoY
        Dim rectY As New Rectangle(playerPos.X, proximoY, PlayerControl.Width, PlayerControl.Height)

        noChao = False
        StandingOn = Nothing

        For Each obs In obstaculosCenario
            If obs Is Nothing OrElse Not obs.Visible Then Continue For
            If rectY.IntersectsWith(obs.Bounds) Then
                If EhBlocoQuebravel(obs) Then
                    AgendarQuebra(obs)
                    Continue For
                End If
                If passoY >= 0 Then
                    proximoY = obs.Top - PlayerControl.Height
                    velocidadeY = 0.0F
                    noChao = True
                    StandingOn = obs
                Else
                    proximoY = obs.Bottom
                    velocidadeY = 0.0F
                End If
                rectY.Y = proximoY
            End If
        Next

        playerPos.Y = proximoY
        PlayerControl.Top = playerPos.Y
    End Sub

#End Region

#Region "Cleanup"

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        gameTimer.Stop()
        If delayTransicao IsNot Nothing Then
            delayTransicao.Stop()
            RemoveHandler delayTransicao.Tick, AddressOf AvancarFase
            delayTransicao.Dispose()
            delayTransicao = Nothing
        End If
        MyBase.OnFormClosing(e)
    End Sub

#End Region
End Class
