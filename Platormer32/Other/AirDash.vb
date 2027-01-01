Imports System.Runtime.InteropServices

Partial Public Class GameLevel
    ''' <summary>Dash aéreo: apertar E no ar dispara um impulso horizontal com rastro GDI XOR.</summary>
    Private Const DashForca As Single = 14.0F
    Private Const DashFramesTotais As Integer = 6
    Private Const DashCooldownFrames As Integer = 30
    Private Const DashCaudaMaxima As Integer = 7

    Friend DashAtivo As Boolean = False
    Friend FramesDash As Integer = 0
    Friend CooldownDash As Integer = 0
    Friend DashDirX As Single = 1.0F
    Friend DashPendente As Boolean = False

    ''' <summary>Retângulos atualmente pintados com XOR no DC do form.</summary>
    Private ReadOnly _rastroDesenhado As New List(Of Rectangle)()

    ' R2_XORPEN = 7: pinta com XOR sobre tudo que já está no DC (botões, paredes, etc.)
    Private Const R2_XORPEN As Integer = 7

    <DllImport("user32.dll")>
    Private Shared Function GetDC(hWnd As IntPtr) As IntPtr
    End Function

    <DllImport("user32.dll")>
    Private Shared Function ReleaseDC(hWnd As IntPtr, hDC As IntPtr) As Integer
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function SetROP2(hDC As IntPtr, rop As Integer) As Integer
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function CreateSolidBrush(crColor As UInteger) As IntPtr
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function DeleteObject(hObject As IntPtr) As Boolean
    End Function

    <StructLayout(LayoutKind.Sequential)>
    Private Structure RECT
        Public Left As Integer
        Public Top As Integer
        Public Right As Integer
        Public Bottom As Integer
    End Structure

    <DllImport("user32.dll")>
    Private Shared Function FillRect(hDC As IntPtr, ByRef lprc As RECT, hbr As IntPtr) As Integer
    End Function

    ''' <summary>Captura E mesmo com botões focados (KeyPreview está ativo no SetupLevel).</summary>
    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.E AndAlso Not DashPendente Then
            DashPendente = True
            e.Handled = True
            Return
        End If
        MyBase.OnKeyDown(e)
    End Sub

    ''' <summary>Inicia o dash se o jogador estiver no ar e o cooldown tiver acabado.</summary>
    Protected Sub ProcessarDash(dx As Integer)
        If CooldownDash > 0 Then CooldownDash -= 1

        If DashPendente Then
            DashPendente = False
            If Not noChao AndAlso Not DashAtivo AndAlso CooldownDash = 0 Then
                DashDirX = If(dx <> 0, CSng(dx), If(velocidadeX <> 0.0F, Math.Sign(velocidadeX), 1.0F))
                velocidadeX = DashDirX * DashForca
                velocidadeY = 0.0F
                DashAtivo = True
                FramesDash = DashFramesTotais
                CooldownDash = DashCooldownFrames
            End If
        End If
    End Sub

    ''' <summary>Avança o dash e desenha/atualiza o rastro XOR por cima de todos os controles.</summary>
    Protected Sub AtualizarDash()
        Dim cauda As New List(Of Rectangle)()

        If DashAtivo Then
            FramesDash -= 1
            If FramesDash <= 0 Then
                DashAtivo = False
            ElseIf PlayerControl IsNot Nothing Then
                ' Retângulo do rastro: versão menor do player, centralizada
                Dim w As Integer = Math.Max(4, PlayerControl.Width * 3 \ 4)
                Dim h As Integer = Math.Max(4, PlayerControl.Height * 3 \ 4)
                cauda.Add(New Rectangle(playerPos.X + (PlayerControl.Width - w) \ 2,
                                        playerPos.Y + (PlayerControl.Height - h) \ 2,
                                        w, h))
            End If
        End If

        ' XOR é a própria inversa: redesenhar _rastroDesenhado apaga; desenhar cauda pinta a nova
        If _rastroDesenhado.Count > 0 OrElse cauda.Count > 0 Then
            PintarXor(_rastroDesenhado)
            PintarXor(cauda)
            _rastroDesenhado.Clear()
            _rastroDesenhado.AddRange(cauda)
        End If

        ' Quando o dash termina e o rastro foi apagado, força repaint completo da janela
        If Not DashAtivo AndAlso _rastroDesenhado.Count = 0 Then
            Me.Invalidate(True)
        End If
    End Sub

    Private Sub PintarXor(retangulos As List(Of Rectangle))
        If retangulos.Count = 0 Then Return

        Dim hdc As IntPtr = GetDC(Me.Handle)
        If hdc = IntPtr.Zero Then Return
        Dim brush As IntPtr = CreateSolidBrush(&H00FFFFFFUI) ' branco XOR inverte os pixels
        Try
            Dim anterior As Integer = SetROP2(hdc, R2_XORPEN)
            For Each r In retangulos
                Dim rc As New RECT() With {
                    .Left = r.Left, .Top = r.Top, .Right = r.Right, .Bottom = r.Bottom
                }
                FillRect(hdc, rc, brush)
            Next
            SetROP2(hdc, anterior)
        Finally
            DeleteObject(brush)
            ReleaseDC(Me.Handle, hdc)
        End Try
    End Sub
End Class
