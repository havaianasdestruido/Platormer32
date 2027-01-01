Imports System.Runtime.InteropServices

''' <summary>
''' Suporte básico a controle Xbox 360 via XInput (sem dependências externas).
''' Analógico esquerdo ou D-Pad movem; A/D-Pad Cima pula; X/B/RB/LB dá dash; Back volta ao título.
''' </summary>
Public Module GamepadInput
    Private Const XINPUT_GAMEPAD_DPAD_UP As UShort = &H1
    Private Const XINPUT_GAMEPAD_DPAD_LEFT As UShort = &H4
    Private Const XINPUT_GAMEPAD_DPAD_RIGHT As UShort = &H8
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

    <DllImport("xinput1_4.dll", EntryPoint:="XInputGetState")>
    Private Function XInputGetState14(dwUserIndex As UInteger, ByRef pState As XINPUT_STATE) As UInteger
    End Function

    <DllImport("xinput9_1_0.dll", EntryPoint:="XInputGetState")>
    Private Function XInputGetState910(dwUserIndex As UInteger, ByRef pState As XINPUT_STATE) As UInteger
    End Function

    Private _usarFallback910 As Boolean = False
    Private _indisponivel As Boolean = False

    Private _conectado As Boolean = False
    Private _botoesAnteriores As UShort = 0
    Private _eixoX As Integer = 0
    Private _puloSegurado As Boolean = False
    Private _dashPressionado As Boolean = False
    Private _voltarPressionado As Boolean = False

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

    ''' <summary>Lê o estado do primeiro controle XInput conectado (índice 0).</summary>
    Public Sub Atualizar()
        _eixoX = 0
        _puloSegurado = False
        _dashPressionado = False
        _voltarPressionado = False

        If _indisponivel Then Return

        Dim estado As New XINPUT_STATE()
        Dim resultado As UInteger = LerEstadoSeguro(0UI, estado)
        If resultado <> ERROR_SUCCESS Then
            _conectado = False
            _botoesAnteriores = 0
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

        ' Pulo: botão A ou D-Pad Cima
        _puloSegurado = (btn And (XINPUT_GAMEPAD_A Or XINPUT_GAMEPAD_DPAD_UP)) <> 0

        ' Dash: X, B, LB ou RB (borda de descida / novo clique)
        Const mascaraDash As UShort = XINPUT_GAMEPAD_X Or XINPUT_GAMEPAD_B Or XINPUT_GAMEPAD_LEFT_SHOULDER Or XINPUT_GAMEPAD_RIGHT_SHOULDER
        _dashPressionado = (recemPressionados And mascaraDash) <> 0

        ' Voltar ao título: Back
        _voltarPressionado = (recemPressionados And XINPUT_GAMEPAD_BACK) <> 0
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
