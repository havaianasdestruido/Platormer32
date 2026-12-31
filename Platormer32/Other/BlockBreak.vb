Partial Public Class GameLevel
    ''' <summary>Cor que marca um bloco como quebrável ao ser tocado pelo player.</summary>
    Private Shared ReadOnly CorBlocoQuebravel As Color = Color.FromArgb(255, 128, 0)

    ''' <summary>Panel transparente onde os fragmentos são desenhados (acima do fundo, abaixo dos controles).</summary>
    Private Class FragmentOverlay
        Inherits Panel

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.UserPaint Or
                     ControlStyles.DoubleBuffer Or
                     ControlStyles.SupportsTransparentBackColor, True)
            BackColor = Color.Transparent
            Dock = DockStyle.Fill
            TabStop = False
        End Sub

        Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
            ' Não pinta nada: mantém a transparência sobre o fundo do nível
        End Sub
    End Class

    ''' <summary>Um dos quatro mini-blocos gerados quando um bloco quebrável se divide.</summary>
    Private Class FragmentoBloco
        Public Rect As RectangleF
        Public Velocidade As PointF
        Public Alpha As Integer = 255
        Public FramesAteFade As Integer = 5

        Public Sub New(rect As Rectangle, dirX As Single, dirY As Single)
            Me.Rect = New RectangleF(rect.X, rect.Y, rect.Width, rect.Height)
            ' Mesmo tamanho do bloco original; separam-se nas 4 diagonais
            Me.Velocidade = New PointF(dirX * 2.6F, dirY * 2.6F - 1.0F)
        End Sub
    End Class

    Private ReadOnly _fragmentos As New List(Of FragmentoBloco)()
    Private ReadOnly _blocosParaQuebrar As New List(Of Control)()
    Private _overlayFragmentos As FragmentOverlay = Nothing

    ''' <summary>True quando o controle é um bloco quebrável (BackColor 255; 128; 0).</summary>
    Protected Function EhBlocoQuebravel(ctrl As Control) As Boolean
        If ctrl Is Nothing Then Return False
        Return ctrl.BackColor.ToArgb() = CorBlocoQuebravel.ToArgb()
    End Function

    ''' <summary>
    ''' Adiciona automaticamente aos sólidos qualquer controle do form pintado
    ''' com BackColor 255; 128; 0 (exceto o próprio player e a flag).
    ''' </summary>
    Protected Sub RegistrarBlocosQuebraveis()
        For Each ctrl As Control In Me.Controls
            If ctrl Is PlayerControl OrElse ctrl Is FlagControl Then Continue For
            If EhBlocoQuebravel(ctrl) Then
                ' Com UseVisualStyleBackColor=True o WinForms ignora BackColor ao pintar;
                ' desliga para o laranja ficar visível no bloco quebrável.
                Dim btn = TryCast(ctrl, Button)
                If btn IsNot Nothing AndAlso btn.UseVisualStyleBackColor Then btn.UseVisualStyleBackColor = False
                If Not obstaculosCenario.Contains(ctrl) Then obstaculosCenario.Add(ctrl)
            End If
        Next
    End Sub

    ''' <summary>Agenda a quebra para após o loop de colisão (evita modificar a coleção durante For Each).</summary>
    Protected Sub AgendarQuebra(ctrl As Control)
        If ctrl Is Nothing Then Return
        If Not _blocosParaQuebrar.Contains(ctrl) Then _blocosParaQuebrar.Add(ctrl)
    End Sub

    ''' <summary>Executa as quebras agendadas.</summary>
    Protected Sub ProcessarQuebras()
        If _blocosParaQuebrar.Count = 0 Then Return
        Dim lista As Control() = _blocosParaQuebrar.ToArray()
        _blocosParaQuebrar.Clear()
        For Each ctrl In lista
            QuebrarBloco(ctrl)
        Next
    End Sub

    ''' <summary>Garante o overlay de desenho acima do fundo e abaixo dos controles de jogo.</summary>
    Private Sub GarantirOverlayFragmentos()
        If _overlayFragmentos IsNot Nothing AndAlso _overlayFragmentos.IsHandleCreated Then Return

        _overlayFragmentos = New FragmentOverlay()
        AddHandler _overlayFragmentos.Paint, AddressOf OverlayFragmentos_Paint
        Me.Controls.Add(_overlayFragmentos)

        ' ControlCollection: índice 0 = frente, último = fundo.
        ' Coloca o overlay logo atrás dos controles de jogo e à frente do fundo (PictureBox).
        Dim indiceFundo As Integer = -1
        For i As Integer = 0 To Me.Controls.Count - 1
            If TypeOf Me.Controls(i) Is PictureBox AndAlso Me.Controls(i).Dock = DockStyle.Fill Then
                indiceFundo = i
                Exit For
            End If
        Next

        If indiceFundo >= 0 Then
            ' Logo antes do fundo (mais à frente que ele, atrás de todos os outros)
            Me.Controls.SetChildIndex(_overlayFragmentos, indiceFundo)
        Else
            ' Sem fundo: coloca no fim (fundo do form)
            Me.Controls.SetChildIndex(_overlayFragmentos, Me.Controls.Count - 1)
        End If
    End Sub

    ''' <summary>
    ''' Divide o bloco em quatro mini-blocos do mesmo tamanho, que se afastam
    ''' nas diagonais e depois desaparecem com fade out.
    ''' </summary>
    Protected Sub QuebrarBloco(ctrl As Control)
        If ctrl Is Nothing OrElse Not ctrl.Visible Then Return

        GarantirOverlayFragmentos()

        Dim bounds As Rectangle = ctrl.Bounds
        ctrl.Visible = False
        obstaculosCenario.Remove(ctrl)
        paredesCenario.Remove(ctrl)
        Dim tb = TryCast(ctrl, TrackBar)
        If tb IsNot Nothing Then
            trackBarsAnimados.Remove(tb)
            _velocidadeSuavizadaEsteira.Remove(tb)
        End If
        If Object.ReferenceEquals(StandingOn, ctrl) Then StandingOn = Nothing

        _fragmentos.Add(New FragmentoBloco(bounds, -1.0F, -1.0F)) ' ↖
        _fragmentos.Add(New FragmentoBloco(bounds, 1.0F, -1.0F))  ' ↗
        _fragmentos.Add(New FragmentoBloco(bounds, -1.0F, 1.0F))  ' ↙
        _fragmentos.Add(New FragmentoBloco(bounds, 1.0F, 1.0F))   ' ↘

        If _overlayFragmentos IsNot Nothing Then _overlayFragmentos.Invalidate()
    End Sub

    ''' <summary>Avança a separação e o fade out dos fragmentos.</summary>
    Protected Sub AtualizarFragmentos()
        If _fragmentos.Count = 0 Then Return

        For i As Integer = _fragmentos.Count - 1 To 0 Step -1
            Dim f = _fragmentos(i)
            f.Rect.X += f.Velocidade.X
            f.Rect.Y += f.Velocidade.Y
            f.Velocidade.Y += 0.18F ' gravidade leve nos fragmentos

            If f.FramesAteFade > 0 Then
                f.FramesAteFade -= 1
            Else
                f.Alpha -= 18
            End If

            If f.Alpha <= 0 Then _fragmentos.RemoveAt(i)
        Next

        If _overlayFragmentos IsNot Nothing Then _overlayFragmentos.Invalidate()
    End Sub

    ''' <summary>Desenha os fragmentos com alpha real sobre o fundo, sob os controles de jogo.</summary>
    Private Sub OverlayFragmentos_Paint(sender As Object, e As PaintEventArgs)
        If _fragmentos.Count = 0 Then Return
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias

        For Each f In _fragmentos
            If f.Alpha <= 0 Then Continue For
            Using brush As New SolidBrush(Color.FromArgb(f.Alpha, CorBlocoQuebravel))
                e.Graphics.FillRectangle(brush, f.Rect.X, f.Rect.Y, f.Rect.Width, f.Rect.Height)
            End Using
        Next
    End Sub
End Class
