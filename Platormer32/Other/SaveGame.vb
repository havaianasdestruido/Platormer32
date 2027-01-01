Imports System.IO

''' <summary>
''' Save do jogador num arquivo de texto simples (save.txt, do lado do .exe).
''' Formato: um valor por linha, sempre na mesma ordem. Linha nova = stat novo,
''' então dá pra ir adicionando (tempo por fase, etc.) sem quebrar save antigo:
'''
'''   linha 1: total de blocos quebrados
'''   linha 2: moedas (placeholder, ainda não tem moeda no jogo)
'''
''' Linhas além da 2 são preservadas do jeito que estiverem no arquivo.
''' </summary>
Public Module SaveGame

    Private ReadOnly CaminhoSave As String = Path.Combine(Application.StartupPath, "save.txt")

    Private _blocosQuebrados As Integer = 0
    Private _moedas As Integer = 0
    Private _linhasExtras As New List(Of String)()
    Private _carregado As Boolean = False
    Private _saveTimer As Timer = Nothing

    ''' <summary>Total de blocos quebrados (linha 1 do save.txt).</summary>
    Public ReadOnly Property BlocosQuebrados As Integer
        Get
            GarantirCarregado()
            Return _blocosQuebrados
        End Get
    End Property

    ''' <summary>Moedas (linha 2 do save.txt). Placeholder: nada no jogo mexe nisso ainda.</summary>
    Public ReadOnly Property Moedas As Integer
        Get
            GarantirCarregado()
            Return _moedas
        End Get
    End Property

    ''' <summary>Cria o save.txt se não existir (com os valores atuais) e carrega ele.</summary>
    Public Sub GarantirArquivo()
        GarantirCarregado()
        Salvar()
    End Sub

    ''' <summary>Soma 1 no total de blocos quebrados e já grava no arquivo.</summary>
    Public Sub RegistrarBlocoQuebrado()
        GarantirCarregado()
        _blocosQuebrados += 1
        Salvar()
    End Sub

    ''' <summary>Placeholder pra quando moeda existir: soma e grava.</summary>
    Public Sub AdicionarMoedas(quantidade As Integer)
        GarantirCarregado()
        _moedas += quantidade
        Salvar()
    End Sub

    Private Sub GarantirCarregado()
        If _carregado Then Return
        _carregado = True

        Try
            If Not File.Exists(CaminhoSave) Then Return

            Dim linhas As String() = File.ReadAllLines(CaminhoSave)
            If linhas.Length >= 1 Then Integer.TryParse(linhas(0).Trim(), _blocosQuebrados)
            If linhas.Length >= 2 Then Integer.TryParse(linhas(1).Trim(), _moedas)
            For i As Integer = 2 To linhas.Length - 1
                _linhasExtras.Add(linhas(i))
            Next
        Catch ex As Exception
            ' Save ilegível não pode travar o jogo: começa do zero.
            Debug.WriteLine("SaveGame: não deu pra ler o save: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Agenda a gravação para não bloquear o loop do jogo (100 FPS) com I/O de disco.
    ''' </summary>
    Private Sub Salvar()
        If _saveTimer Is Nothing Then
            _saveTimer = New Timer() With {.Interval = 150}
            AddHandler _saveTimer.Tick, AddressOf FlushSave
        End If
        _saveTimer.Stop()
        _saveTimer.Start()
    End Sub

    Private Sub FlushSave(sender As Object, e As EventArgs)
        If _saveTimer IsNot Nothing Then _saveTimer.Stop()
        Try
            Dim linhas As New List(Of String) From {
                _blocosQuebrados.ToString(),
                _moedas.ToString()
            }
            linhas.AddRange(_linhasExtras)
            File.WriteAllLines(CaminhoSave, linhas)
        Catch ex As Exception
            Debug.WriteLine("SaveGame: não deu pra gravar o save: " & ex.Message)
        End Try
    End Sub

End Module
