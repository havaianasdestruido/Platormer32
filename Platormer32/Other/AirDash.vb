Imports System.Runtime.InteropServices

Partial Public Class GameLevel
    ''' <summary>Dash aéreo: apertar E no ar dispara um impulso horizontal com rastro colorido GDI por cima de tudo.</summary>
    Private Const DashForca As Single = 14.0F
    Private Const DashFramesTotais As Integer = 6
    Private Const DashCooldownFrames As Integer = 30
    Private Const DashCaudaMaxima As Integer = 7

    Friend DashAtivo As Boolean = False
    Friend FramesDash As Integer = 0
    Friend CooldownDash As Integer = 0
    Friend DashDirX As Single = 1.0F
    Friend DashPendente As Boolean = False

    ''' <summary>Retângulos da cauda do dash (do mais antigo ao mais recente).</summary>
    Private ReadOnly _cauda As New List(Of Rectangle)()
    ''' <summary>Retângulos efetivamente desenhados no frame anterior (para limpar via Invalidate).</summary>
    Private ReadOnly _rastroDesenhado As New List(Of Rectangle)()

    ' PATINVERT (0x005A0049): equivalente de SRCINVERT para brush colorido (inverte destino com a cor do brush)
    Private Const PATINVERT As Integer = &H5A0049

    <DllImport("user32.dll")>
    Private Shared Function GetDC(hWnd As IntPtr) As IntPtr
    End Function

    <DllImport("user32.dll")>
    Private Shared Function ReleaseDC(hWnd As IntPtr, hDC As IntPtr) As Integer
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function CreateSolidBrush(crColor As UInteger) As IntPtr
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function SelectObject(hDC As IntPtr, hObject As IntPtr) As IntPtr
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function DeleteObject(hObject As IntPtr) As Boolean
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function PatBlt(hDC As IntPtr, x As Integer, y As Integer, width As Integer, height As Integer, rop As Integer) As Boolean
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
                Dim velAtualMesmaDirecao As Single = If(Math.Sign(velocidadeX) = Math.Sign(DashDirX), Math.Abs(velocidadeX), 0.0F)
                Dim novaVelX As Single = Math.Min(velocidadeMaximaX, Math.Max(DashForca, velAtualMesmaDirecao + DashForca * 0.35F))
                velocidadeX = DashDirX * novaVelX
                ' Preserva o impulso de subida se ainda estiver subindo
                If velocidadeY > 0.0F Then velocidadeY = 0.0F
                DashAtivo = True
                FramesDash = DashFramesTotais
                CooldownDash = DashCooldownFrames
            End If
        End If
    End Sub

    ''' <summary>Cores do rastro (COLORREF = 0x00BBGGRR) e brushes GDI em cache para não recriar a cada frame.</summary>
    Private Shared ReadOnly CoresRastro As UInteger() = {
        &H00804000UI, ' azul escuro (cauda)
        &H00C08000UI, ' azul médio
        &H00FFFF00UI, ' ciano
        &H00FFFF80UI  ' ciano claro (cabeça)
    }
    Private Shared ReadOnly BrushesRastro As IntPtr() = {
        CreateSolidBrush(CoresRastro(0)),
        CreateSolidBrush(CoresRastro(1)),
        CreateSolidBrush(CoresRastro(2)),
        CreateSolidBrush(CoresRastro(3))
    }

    ''' <summary>Avança o dash e desenha o rastro colorido sobre todos os controles.</summary>
    Protected Sub AtualizarDash()
        ' Repaint LOCALIZADO em uma única chamada (evita múltiplos passeios nos controles filhos)
        If _rastroDesenhado.Count > 0 Then
            Dim uniao As Rectangle = _rastroDesenhado(0)
            For i As Integer = 1 To _rastroDesenhado.Count - 1
                uniao = Rectangle.Union(uniao, _rastroDesenhado(i))
            Next
            uniao.Inflate(2, 2)
            Me.Invalidate(uniao, True)
        End If

        If DashAtivo Then
            FramesDash -= 1
            If FramesDash <= 0 Then
                DashAtivo = False
            ElseIf PlayerControl IsNot Nothing Then
                Dim w As Integer = Math.Max(4, PlayerControl.Width * 3 \ 4)
                Dim h As Integer = Math.Max(4, PlayerControl.Height * 3 \ 4)
                _cauda.Add(New Rectangle(playerPos.X + (PlayerControl.Width - w) \ 2,
                                         playerPos.Y + (PlayerControl.Height - h) \ 2,
                                         w, h))
                While _cauda.Count > DashCaudaMaxima
                    _cauda.RemoveAt(0)
                End While
            End If
        ElseIf _cauda.Count > 0 Then
            ' Após o dash terminar, encolhe a cauda um segmento por frame
            _cauda.RemoveAt(0)
        End If

        If _cauda.Count > 0 Then PintarRastro(_cauda)
        _rastroDesenhado.Clear()
        _rastroDesenhado.AddRange(_cauda)
    End Sub

    ''' <summary>Pinta a cauda no DC da tela com PATINVERT para passar por cima dos controles filhos.</summary>
    Private Sub PintarRastro(retangulos As List(Of Rectangle))
        Dim hdc As IntPtr = GetDC(IntPtr.Zero)
        If hdc = IntPtr.Zero Then Return

        Dim limiteCliente As Rectangle = Me.RectangleToScreen(Me.ClientRectangle)
        Dim antigo As IntPtr = IntPtr.Zero

        Try
            For i As Integer = 0 To retangulos.Count - 1
                Dim r As Rectangle = Me.RectangleToScreen(retangulos(i))
                r.Intersect(limiteCliente)
                If r.IsEmpty Then Continue For

                Dim idx As Integer = Math.Min(BrushesRastro.Length - 1, i * BrushesRastro.Length \ Math.Max(1, retangulos.Count))
                Dim brush As IntPtr = BrushesRastro(idx)
                If brush = IntPtr.Zero Then Continue For
                Dim prev As IntPtr = SelectObject(hdc, brush)
                If antigo = IntPtr.Zero Then antigo = prev
                PatBlt(hdc, r.Left, r.Top, r.Width, r.Height, PATINVERT)
            Next
        Finally
            If antigo <> IntPtr.Zero Then SelectObject(hdc, antigo)
            ReleaseDC(IntPtr.Zero, hdc)
        End Try
    End Sub
End Class
