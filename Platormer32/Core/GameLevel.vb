''' <summary>
''' Base class shared by every platformer level form.
''' A level supplies its controls through SetupLevel (or the Get* overrides);
''' physics, input and flag/level transitions are handled here so new levels
''' need minimal code.
''' </summary>
Public Class GameLevel
    Inherits Form

#Region "Physics tuning"

    ''' <summary>Velocidade vertical/horizontal atual do jogador (px/frame).</summary>
    Friend velocidadeY As Single = 0.0F
    Friend velocidadeX As Single = 0.0F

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
    Friend Const CoyoteFrames As Integer = 8

    ''' <summary>Frames de buffer para pulo apertado antes de aterrissar.</summary>
    Friend Const BufferPuloFrames As Integer = 8

    ''' <summary>Limite de velocidade horizontal do jogador.</summary>
    Protected ReadOnly velocidadeMaximaX As Single = 18.0F

    Protected ReadOnly velocidade As Integer = 5

    ''' <summary>Passo fixo da física (ms). O timer dispara a ~60 FPS (16ms) e acumula até este passo.</summary>
    Friend Const PassoFisicaMs As Integer = 10
    Friend AcumuladorMs As Integer = 0

#End Region

#Region "State"

    Friend noChao As Boolean = False
    Friend encostadoEsquerda As Boolean = False
    Friend encostadoDireita As Boolean = False
    Friend framesBloqueioInputX As Integer = 0
    Friend puloSegurado As Boolean = False
    Friend framesCoyote As Integer = 0
    Friend framesBufferPulo As Integer = 0
    Friend transicaoFaseEmAndamento As Boolean = False
    Friend delayTransicao As Timer
    Friend inicializado As Boolean = False

    Protected ReadOnly teclasPressionadas As New HashSet(Of Keys)()
    Friend WithEvents gameTimer As New Timer()

    ''' <summary>Player position in form coordinates, kept in sync with PlayerControl.</summary>
    Protected playerPos As Point = New Point(10, 240)

    ''' <summary>The movable player control (concrete levels assign this in SetupLevel).</summary>
    Protected Property PlayerControl As Control

    ''' <summary>The flag/checkpoint control that advances to the next level (optional).</summary>
    Protected Property FlagControl As CheckBox

    ''' <summary>All solid controls (floors, walls, platforms).</summary>
    Friend ReadOnly obstaculosCenario As New List(Of Control)()

    ''' <summary>Solids that allow wall slide / wall jump.</summary>
    Friend ReadOnly paredesCenario As New List(Of Control)()

    ''' <summary>TrackBars acting as conveyor belts (fixed in place, carry the player on top).</summary>
    Friend ReadOnly trackBarsAnimados As New List(Of TrackBar)()

    ''' <summary>The solid the player is currently standing on (set by gravity collision).</summary>
    Protected Property StandingOn As Control

    ''' <summary>TrackBars whose conveyor pushes the player to the left instead of the right.</summary>
    Private ReadOnly _conveyoresInvertidos As New HashSet(Of TrackBar)()

    Protected Function IsConveyorReversed(tb As TrackBar) As Boolean
        Return _conveyoresInvertidos.Contains(tb)
    End Function

    ''' <summary>Factory for the next level; Nothing means the flag is disabled.</summary>
    Friend proximaFaseFactory As Func(Of Form)

    ''' <summary>Delay in ms between touching the flag and switching levels.</summary>
    Private ReadOnly _delayTransicaoMs As Integer = 250

    Friend ReadOnly Property DelayTransicaoMs As Integer
        Get
            Return _delayTransicaoMs
        End Get
    End Property

#End Region
End Class
