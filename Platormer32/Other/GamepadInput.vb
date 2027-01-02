Imports System.Runtime.InteropServices

''' <summary>
''' Suporte básico a controle Xbox 360 via XInput (sem dependências externas).
''' Analógico esquerdo ou D-Pad movem; A/D-Pad Cima pula; X/B/RB/LB dá dash; Back volta ao título.
''' </summary>
Public Module GamepadInput
    Private Const XINPUT_GAMEPAD_DPAD_UP As UShort = &H1
    Private Const XINPUT_GAMEPAD_DPAD_DOWN As UShort = &H2
    Private Const XINPUT_GAMEPAD_DPAD_LEFT As UShort = &H4
    Private Const XINPUT_GAMEPAD_DPAD_RIGHT As UShort = &H8
    Private Const XINPUT_GAMEPAD_START As UShort = &H10
    Private Const XINPUT_GAMEPAD_BACK As UShort = &H20
    Private Const XINPUT_GAMEPAD_LEFT_SHOULDER As UShort = &H100
    Private Const XINPUT_GAMEPAD_RIGHT_SHOULDER As UShort = &H200
    Private Const XINPUT_GAMEPAD_A As UShort = &H1000
    Private Const XINPUT_GAMEPAD_B As UShort = &H2000
    Private Const XINPUT_GAMEPAD_X As UShort = &H4000

    Private Const DEADZONE_ESQUERDO As Short = 7849
    Private Const ERROR_SUCCESS As UInteger = 0

    <StructLayout(LayoutKind.Sequential)>
    Private Structure XINPUT_GAMEPAD
        Public wButtons As UShort
        Public bLeftTrigger As Byte
        Public bRightTrigger As Byte
        Public sThumbLX As Short
        Public sThumbLY As Short
        Public sThumbRX As Short
        Public sThumbRY As Short
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Private Structure XINPUT_STATE
        Public dwPacketNumber As UInteger
        Public Gamepad As XINPUT_GAMEPAD
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Private Structure XINPUT_VIBRATION
        Public wLeftMotorSpeed As UShort
        Public wRightMotorSpeed As UShort
    End Structure

    <DllImport("xinput1_4.dll", EntryPoint:="XInputGetState")>
    Private Function XInputGetState14(dwUserIndex As UInteger, ByRef pState As XINPUT_STATE) As UInteger
    End Function

    <DllImport("xinput9_1_0.dll", EntryPoint:="XInputGetState")>
    Private Function XInputGetState910(dwUserIndex As UInteger, ByRef pState As XINPUT_STATE) As UInteger
    End Function

    <DllImport("xinput1_4.dll", EntryPoint:="XInputSetState")>
    Private Function XInputSetState14(dwUserIndex As UInteger, ByRef pVibration As XINPUT_VIBRATION) As UInteger
    End Function

    <DllImport("xinput9_1_0.dll", EntryPoint:="XInputSetState")>
    Private Function XInputSetState910(dwUserIndex As UInteger, ByRef pVibration As XINPUT_VIBRATION) As UInteger
    End Function

    Private _vibracaoTimer As Timer = Nothing

    Private _usarFallback910 As Boolean = False
    Private _indisponivel As Boolean = False

    Private _conectado As Boolean = False
    Private _botoesAnteriores As UShort = 0
    Private _eixoX As Integer = 0
    Private _puloSegurado As Boolean = False
    Private _dashPressionado As Boolean = False
    Private _voltarPressionado As Boolean = False
    Private _reiniciarPressionado As Boolean = False
    Private _cimaAnterior As Boolean = False
    Private _baixoAnterior As Boolean = False
    Private _cimaPressionado As Boolean = False
    Private _baixoPressionado As Boolean = False
    Private _confirmarPressionado As Boolean = False

    Public ReadOnly Property Conectado As Boolean
        Get
            Return _conectado
        End Get
    End Property

    Public ReadOnly Property EixoX As Integer
        Get
            Return _eixoX
        End Get
    End Property

    Public ReadOnly Property PuloSegurado As Boolean
        Get
            Return _puloSegurado
        End Get
    End Property

    ''' <summary>Consome o evento de dash do frame atual.</summary>
    Public Function ConsumirDash() As Boolean
        Dim v As Boolean = _dashPressionado
        _dashPressionado = False
        Return v
    End Function

    ''' <summary>Consome o evento de voltar ao título (botão Back).</summary>
    Public Function ConsumirVoltar() As Boolean
        Dim v As Boolean = _voltarPressionado
        _voltarPressionado = False
        Return v
    End Function

    ''' <summary>Consome o evento de reiniciar o nível (botão Start).</summary>
    Public Function ConsumirReiniciar() As Boolean
        Dim v As Boolean = _reiniciarPressionado
        _reiniciarPressionado = False
        Return v
    End Function

    ''' <summary>Aciona vibração curta no controle XInput 0 (ex.: ao quebrar um brick).</summary>
    Public Sub Vibrar(Optional duracaoMs As Integer = 120,
                      Optional forcaEsquerda As UShort = 28000,
                      Optional forcaDireita As UShort = 18000)
        If _indisponivel OrElse Not _conectado Then Return

        Dim vib As New XINPUT_VIBRATION() With {
            .wLeftMotorSpeed = forcaEsquerda,
            .wRightMotorSpeed = forcaDireita
        }
        DefinirVibracaoSegura(0UI, vib)

        If _vibracaoTimer Is Nothing Then
            _vibracaoTimer = New Timer()
            AddHandler _vibracaoTimer.Tick, AddressOf PararVibracao
        End If
        _vibracaoTimer.Stop()
        _vibracaoTimer.Interval = Math.Max(20, duracaoMs)
        _vibracaoTimer.Start()
        Debug.Print("Vibracão!")
    End Sub

    Private Sub PararVibracao(sender As Object, e As EventArgs)
        If _vibracaoTimer IsNot Nothing Then _vibracaoTimer.Stop()
        If _indisponivel Then Return
        Dim zero As New XINPUT_VIBRATION() With {.wLeftMotorSpeed = 0, .wRightMotorSpeed = 0}
        DefinirVibracaoSegura(0UI, zero)
    End Sub

    Private Sub DefinirVibracaoSegura(indice As UInteger, ByRef vib As XINPUT_VIBRATION)
        If Not _usarFallback910 Then
            Try
                XInputSetState14(indice, vib)
                Return
            Catch ex As DllNotFoundException
                _usarFallback910 = True
            End Try
        End If

        Try
            XInputSetState910(indice, vib)
        Catch ex As DllNotFoundException
            _indisponivel = True
        End Try
    End Sub

    ''' <summary>Navega botões de um menu com D-Pad/analógico (cima/baixo) e confirma com X/A.</summary>
    Public Sub ProcessarMenu(form As Form)
        If form Is Nothing OrElse Not form.Visible Then Return
        Atualizar()

        If _cimaPressionado Then
            _cimaPressionado = False
            form.SelectNextControl(form.ActiveControl, False, True, True, True)
        ElseIf _baixoPressionado Then
            _baixoPressionado = False
            form.SelectNextControl(form.ActiveControl, True, True, True, True)
        End If

        If _confirmarPressionado Then
            _confirmarPressionado = False
            Dim btn = TryCast(form.ActiveControl, Button)
            If btn IsNot Nothing AndAlso btn.Enabled Then btn.PerformClick()
        End If
    End Sub

    ''' <summary>Lê o estado do primeiro controle XInput conectado (índice 0).</summary>
    Public Sub Atualizar()
        _eixoX = 0
        _puloSegurado = False
        _dashPressionado = False
        _voltarPressionado = False
        _reiniciarPressionado = False
        _cimaPressionado = False
        _baixoPressionado = False
        _confirmarPressionado = False

        If _indisponivel Then Return

        Dim estado As New XINPUT_STATE()
        Dim resultado As UInteger = LerEstadoSeguro(0UI, estado)
        If resultado <> ERROR_SUCCESS Then
            _conectado = False
            _botoesAnteriores = 0
            _cimaAnterior = False
            _baixoAnterior = False
            Return
        End If

        _conectado = True
        Dim btn As UShort = estado.Gamepad.wButtons
        Dim recemPressionados As UShort = btn And Not _botoesAnteriores
        _botoesAnteriores = btn

        ' Movimento horizontal: D-Pad ou analógico esquerdo
        If (btn And XINPUT_GAMEPAD_DPAD_LEFT) <> 0 OrElse estado.Gamepad.sThumbLX < -DEADZONE_ESQUERDO Then
            _eixoX -= 1
        End If
        If (btn And XINPUT_GAMEPAD_DPAD_RIGHT) <> 0 OrElse estado.Gamepad.sThumbLX > DEADZONE_ESQUERDO Then
            _eixoX += 1
        End If

        ' Navegação vertical em menus: D-Pad ou analógico esquerdo (borda de descida)
        Dim cimaAgora As Boolean = (btn And XINPUT_GAMEPAD_DPAD_UP) <> 0 OrElse estado.Gamepad.sThumbLY > DEADZONE_ESQUERDO
        Dim baixoAgora As Boolean = (btn And XINPUT_GAMEPAD_DPAD_DOWN) <> 0 OrElse estado.Gamepad.sThumbLY < -DEADZONE_ESQUERDO
        _cimaPressionado = cimaAgora AndAlso Not _cimaAnterior
        _baixoPressionado = baixoAgora AndAlso Not _baixoAnterior
        _cimaAnterior = cimaAgora
        _baixoAnterior = baixoAgora

        ' Pulo: botão A ou D-Pad Cima
        _puloSegurado = (btn And (XINPUT_GAMEPAD_A Or XINPUT_GAMEPAD_DPAD_UP)) <> 0

        ' Confirmar em menus: X ou A
        _confirmarPressionado = (recemPressionados And (XINPUT_GAMEPAD_X Or XINPUT_GAMEPAD_A)) <> 0

        ' Dash: X, B, LB ou RB (borda de descida / novo clique)
        Const mascaraDash As UShort = XINPUT_GAMEPAD_X Or XINPUT_GAMEPAD_B Or XINPUT_GAMEPAD_LEFT_SHOULDER Or XINPUT_GAMEPAD_RIGHT_SHOULDER
        _dashPressionado = (recemPressionados And mascaraDash) <> 0

        ' Voltar ao título: Back
        _voltarPressionado = (recemPressionados And XINPUT_GAMEPAD_BACK) <> 0

        ' Reiniciar nível: Start
        _reiniciarPressionado = (recemPressionados And XINPUT_GAMEPAD_START) <> 0
    End Sub

    Private Function LerEstadoSeguro(indice As UInteger, ByRef estado As XINPUT_STATE) As UInteger
        If Not _usarFallback910 Then
            Try
                Return XInputGetState14(indice, estado)
            Catch ex As DllNotFoundException
                _usarFallback910 = True
            End Try
        End If

        Try
            Return XInputGetState910(indice, estado)
        Catch ex As DllNotFoundException
            _indisponivel = True
            Return 1167UI ' ERROR_DEVICE_NOT_CONNECTED
        End Try
    End Function
End Module
