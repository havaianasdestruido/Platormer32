Partial Public Class GameLevel

    ''' <summary>Y abaixo do qual o jogador é considerado fora do mapa e o nível reinicia.</summary>
    Protected Overridable ReadOnly Property LimiteQueda As Integer
        Get
            Return Me.ClientSize.Height + 100
        End Get
    End Property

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
        SincronizarJogador()

        SaveGame.GarantirArquivo()
        InicializarCenario(solids, walls, animatedTrackBars, reversedConveyors)
        RegistrarBlocosQuebraveis()
        RegistrarBlocosDeGelo()

        ' ~60 FPS de tick WinForms; a física roda em passos fixos de 10ms via acumulador
        gameTimer.Interval = 16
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
End Class
