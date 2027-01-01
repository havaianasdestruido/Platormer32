Partial Public Class GameLevel
    ''' <summary>Cor que marca um bloco como quebrável ao ser tocado pelo player.</summary>
    Private Shared ReadOnly CorBlocoQuebravel As Color = Color.FromArgb(255, 128, 0)
    Private Shared ReadOnly ArgbBlocoQuebravel As Integer = CorBlocoQuebravel.ToArgb()

    ''' <summary>Um dos quatro mini-blocos gerados quando um bloco quebrável se divide.</summary>
    Private Class FragmentoBloco
        Public Rect As RectangleF
        Public Velocidade As PointF
        Public Alpha As Integer = 255
        Public FramesAteFade As Integer = 5
        Public Angulo As Single = 0.0F
        Public VelocidadeAngular As Single = 0.0F

        Public Sub New(rect As Rectangle, dirX As Single, dirY As Single)
            Me.Rect = New RectangleF(rect.X, rect.Y, rect.Width, rect.Height)
            ' Mesmo tamanho do bloco original; separam-se nas 4 diagonais
            Me.Velocidade = New PointF(dirX * 2.6F, dirY * 2.6F - 1.0F)
            ' Cada pedaço gira no ar, com sentidos opostos nas diagonais
            Me.VelocidadeAngular = dirX * dirY * 7.0F
        End Sub
    End Class

    Private ReadOnly _fragmentos As New List(Of FragmentoBloco)()
    Private ReadOnly _blocosParaQuebrar As New List(Of Control)()

    ''' <summary>
    ''' Superfície onde os fragmentos são desenhados: a PictureBox de fundo do
    ''' nível (ou o próprio form, se o nível não tiver uma).
    ''' NÃO usar um Panel transparente por cima do fundo: no WinForms a
    ''' transparência de um controle só mostra o pai dele, nunca os irmãos
    ''' embaixo — um overlay Dock=Fill sobre a PictureBox pinta a tela toda
    ''' de preto assim que o primeiro brick quebra. Desenhar direto no Paint
    ''' do fundo mantém os fragmentos acima da imagem e abaixo dos controles.
    ''' </summary>
    Private _fundoFragmentos As Control = Nothing
    Private ReadOnly _brushFragmentos As New SolidBrush(CorBlocoQuebravel)

    ''' <summary>True quando o controle é um bloco quebrável (BackColor 255; 128; 0).</summary>
    Protected Function EhBlocoQuebravel(ctrl As Control) As Boolean
        If ctrl Is Nothing Then Return False
        Return ctrl.BackColor.ToArgb() = ArgbBlocoQuebravel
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

    ''' <summary>Encontra a PictureBox de fundo e assina o Paint dela uma única vez.</summary>
    Private Sub GarantirSuperficieFragmentos()
        If _fundoFragmentos IsNot Nothing Then Return

        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is PictureBox Then
                _fundoFragmentos = ctrl
                Exit For
            End If
        Next
        If _fundoFragmentos Is Nothing Then _fundoFragmentos = Me

        AddHandler _fundoFragmentos.Paint, AddressOf FundoFragmentos_Paint
    End Sub

    ''' <summary>Converte um retângulo em coordenadas do form para coordenadas da superfície de desenho.</summary>
    Private Function ParaSuperficie(rect As RectangleF) As RectangleF
        If _fundoFragmentos Is Nothing OrElse _fundoFragmentos Is Me Then Return rect
        Return New RectangleF(rect.X - _fundoFragmentos.Left,
                              rect.Y - _fundoFragmentos.Top,
                              rect.Width, rect.Height)
    End Function

    ''' <summary>Repinta só a região ocupada pelos fragmentos (nunca o fundo inteiro).</summary>
    Private Sub InvalidarFragmentos()
        If _fundoFragmentos Is Nothing OrElse _fragmentos.Count = 0 Then Return

        Dim regiao As RectangleF = ParaSuperficie(_fragmentos(0).Rect)
        For i As Integer = 1 To _fragmentos.Count - 1
            regiao = RectangleF.Union(regiao, ParaSuperficie(_fragmentos(i).Rect))
        Next
        Dim diagonal As Single = Math.Max(regiao.Width, regiao.Height) * 0.5F + 6.0F
        regiao.Inflate(diagonal, diagonal)
        _fundoFragmentos.Invalidate(Rectangle.Ceiling(regiao))
    End Sub

    ''' <summary>
    ''' Divide o bloco em quatro mini-blocos do mesmo tamanho, que se afastam
    ''' nas diagonais e depois desaparecem com fade out.
    ''' </summary>
    Protected Sub QuebrarBloco(ctrl As Control)
        If ctrl Is Nothing OrElse Not ctrl.Visible Then Return

        GarantirSuperficieFragmentos()

        Dim bounds As Rectangle = ctrl.Bounds
        ctrl.Visible = False
        SaveGame.RegistrarBlocoQuebrado()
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

        InvalidarFragmentos()
    End Sub

    ''' <summary>Avança a separação e o fade out dos fragmentos.</summary>
    Protected Sub AtualizarFragmentos()
        If _fragmentos.Count = 0 Then Return

        ' Uma única invalidação cobrindo posições antigas e novas (evita rastro sem repintar 2x)
        Dim regiao As RectangleF = ParaSuperficie(_fragmentos(0).Rect)

        For i As Integer = _fragmentos.Count - 1 To 0 Step -1
            Dim f = _fragmentos(i)
            regiao = RectangleF.Union(regiao, ParaSuperficie(f.Rect))
            f.Rect.X += f.Velocidade.X
            f.Rect.Y += f.Velocidade.Y
            f.Velocidade.Y += 0.18F ' gravidade leve nos fragmentos
            f.Angulo += f.VelocidadeAngular
            regiao = RectangleF.Union(regiao, ParaSuperficie(f.Rect))

            If f.FramesAteFade > 0 Then
                f.FramesAteFade -= 1
            Else
                f.Alpha -= 18
            End If

            If f.Alpha <= 0 Then _fragmentos.RemoveAt(i)
        Next

        If _fundoFragmentos IsNot Nothing Then
            ' Folga para cobrir os cantos quando o fragmento está girado ~45°
            Dim diagonal As Single = Math.Max(regiao.Width, regiao.Height) * 0.5F + 6.0F
            regiao.Inflate(diagonal, diagonal)
            _fundoFragmentos.Invalidate(Rectangle.Ceiling(regiao))
        End If
    End Sub

    ''' <summary>Desenha os fragmentos com alpha real sobre a imagem de fundo, sob os controles de jogo.</summary>
    Private Sub FundoFragmentos_Paint(sender As Object, e As PaintEventArgs)
        If _fragmentos.Count = 0 Then Return
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias

        For Each f In _fragmentos
            If f.Alpha <= 0 Then Continue For
            Dim rect As RectangleF = ParaSuperficie(f.Rect)
            Dim cx As Single = rect.X + rect.Width / 2.0F
            Dim cy As Single = rect.Y + rect.Height / 2.0F

            Dim estado As System.Drawing.Drawing2D.GraphicsState = e.Graphics.Save()
            e.Graphics.TranslateTransform(cx, cy)
            e.Graphics.RotateTransform(f.Angulo)
            _brushFragmentos.Color = Color.FromArgb(f.Alpha, CorBlocoQuebravel)
            e.Graphics.FillRectangle(_brushFragmentos, -rect.Width / 2.0F, -rect.Height / 2.0F, rect.Width, rect.Height)
            e.Graphics.Restore(estado)
        Next
    End Sub
End Class
