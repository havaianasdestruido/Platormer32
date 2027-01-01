<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Fase04
    Inherits GameLevel

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Player = New System.Windows.Forms.Button()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.FloorStart = New System.Windows.Forms.Button()
        Me.Platform1 = New System.Windows.Forms.TrackBar()
        Me.FloorIce1 = New System.Windows.Forms.Button()
        Me.FloorMid = New System.Windows.Forms.Button()
        Me.FloorChimney = New System.Windows.Forms.Button()
        Me.FloorGoal = New System.Windows.Forms.Button()
        Me.WallL = New System.Windows.Forms.Button()
        Me.WallR = New System.Windows.Forms.Button()
        Me.Upper1 = New System.Windows.Forms.Button()
        Me.Upper2 = New System.Windows.Forms.Button()
        Me.Upper3 = New System.Windows.Forms.Button()
        Me.Platform2 = New System.Windows.Forms.TrackBar()
        Me.Brick1 = New System.Windows.Forms.Button()
        Me.Brick2 = New System.Windows.Forms.Button()
        Me.Brick3 = New System.Windows.Forms.Button()
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Platform2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Player (35x35, spawn em (24, 345) sobre FloorStart)
        '
        Me.Player.Location = New System.Drawing.Point(24, 345)
        Me.Player.Name = "Player"
        Me.Player.Size = New System.Drawing.Size(35, 35)
        Me.Player.TabIndex = 0
        Me.Player.Text = ":)"
        Me.Player.UseVisualStyleBackColor = True
        '
        'FloorStart (Ki: início seguro)
        '
        Me.FloorStart.Location = New System.Drawing.Point(12, 393)
        Me.FloorStart.Name = "FloorStart"
        Me.FloorStart.Size = New System.Drawing.Size(130, 45)
        Me.FloorStart.TabIndex = 1
        Me.FloorStart.Text = My.Resources.Strings.FloorLabel
        Me.FloorStart.Tag = "FloorLabel"
        Me.FloorStart.UseVisualStyleBackColor = True
        '
        'Platform1 (Ki: esteira rápida Maximum=8 -> ~15 px/step para direita)
        '
        Me.Platform1.Location = New System.Drawing.Point(148, 393)
        Me.Platform1.Maximum = 8
        Me.Platform1.Name = "Platform1"
        Me.Platform1.Size = New System.Drawing.Size(243, 45)
        Me.Platform1.TabIndex = 2
        '
        'Brick1 (cabeçada de baixo p/ cima: fundo em y=305, 88px acima do chão)
        '
        Me.Brick1.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Brick1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick1.Location = New System.Drawing.Point(280, 265)
        Me.Brick1.Name = "Brick1"
        Me.Brick1.Size = New System.Drawing.Size(40, 40)
        Me.Brick1.TabIndex = 3
        Me.Brick1.Text = My.Resources.Strings.BrickLabel
        Me.Brick1.Tag = "BrickLabel"
        Me.Brick1.UseVisualStyleBackColor = False
        '
        'FloorIce1 (Sho: gelo preserva toda a velocidade da esteira)
        '
        Me.FloorIce1.BackColor = System.Drawing.Color.FromArgb(255, 173, 216, 230)
        Me.FloorIce1.Location = New System.Drawing.Point(397, 393)
        Me.FloorIce1.Name = "FloorIce1"
        Me.FloorIce1.Size = New System.Drawing.Size(300, 45)
        Me.FloorIce1.TabIndex = 4
        Me.FloorIce1.Text = My.Resources.Strings.Form4LongFloorJoke
        Me.FloorIce1.Tag = "Form4LongFloorJoke"
        Me.FloorIce1.UseVisualStyleBackColor = False
        '
        'FloorMid (gap de 103px do gelo, fácil com momentum ou dash)
        '
        Me.FloorMid.Location = New System.Drawing.Point(800, 393)
        Me.FloorMid.Name = "FloorMid"
        Me.FloorMid.Size = New System.Drawing.Size(120, 45)
        Me.FloorMid.TabIndex = 5
        Me.FloorMid.Text = My.Resources.Strings.Form4Concrete
        Me.FloorMid.Tag = "Form4Concrete"
        Me.FloorMid.UseVisualStyleBackColor = True
        '
        'FloorChimney (piso dentro da chaminé de wall-jump)
        '
        Me.FloorChimney.Location = New System.Drawing.Point(926, 393)
        Me.FloorChimney.Name = "FloorChimney"
        Me.FloorChimney.Size = New System.Drawing.Size(166, 45)
        Me.FloorChimney.TabIndex = 6
        Me.FloorChimney.Text = My.Resources.Strings.Form4GuessWhat
        Me.FloorChimney.Tag = "Form4GuessWhat"
        Me.FloorChimney.UseVisualStyleBackColor = True
        '
        'FloorGoal (Ketsu: pista final segura com a flag)
        '
        Me.FloorGoal.Location = New System.Drawing.Point(1098, 393)
        Me.FloorGoal.Name = "FloorGoal"
        Me.FloorGoal.Size = New System.Drawing.Size(430, 45)
        Me.FloorGoal.TabIndex = 7
        Me.FloorGoal.Text = My.Resources.Strings.FloorLabel
        Me.FloorGoal.Tag = "FloorLabel"
        Me.FloorGoal.UseVisualStyleBackColor = True
        '
        'WallL (Ten: entrada aberta embaixo de y=300..393 = 93px de folga!)
        '
        Me.WallL.Location = New System.Drawing.Point(926, 100)
        Me.WallL.Name = "WallL"
        Me.WallL.Size = New System.Drawing.Size(36, 200)
        Me.WallL.TabIndex = 8
        Me.WallL.Text = My.Resources.Strings.WallVertical
        Me.WallL.Tag = "WallVertical"
        Me.WallL.UseVisualStyleBackColor = True
        '
        'WallR (Ten: vão interno 1056 - 962 = 94px, ideal p/ player 35x35)
        '
        Me.WallR.Location = New System.Drawing.Point(1056, 125)
        Me.WallR.Name = "WallR"
        Me.WallR.Size = New System.Drawing.Size(36, 262)
        Me.WallR.TabIndex = 9
        Me.WallR.Text = My.Resources.Strings.WallVertical
        Me.WallR.Tag = "WallVertical"
        Me.WallR.UseVisualStyleBackColor = True
        '
        'Brick3 (cabeçada saindo do topo da chaminé)
        '
        Me.Brick3.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Brick3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick3.Location = New System.Drawing.Point(989, 105)
        Me.Brick3.Name = "Brick3"
        Me.Brick3.Size = New System.Drawing.Size(40, 40)
        Me.Brick3.TabIndex = 10
        Me.Brick3.Text = My.Resources.Strings.BrickLabel
        Me.Brick3.Tag = "BrickLabel"
        Me.Brick3.UseVisualStyleBackColor = False
        '
        'Upper1 (Rota alta de velocidade — só topo sólido p/ não travar embaixo)
        '
        Me.Upper1.Location = New System.Drawing.Point(370, 225)
        Me.Upper1.Name = "Upper1"
        Me.Upper1.Size = New System.Drawing.Size(140, 28)
        Me.Upper1.TabIndex = 11
        Me.Upper1.Text = ">"
        Me.Upper1.UseVisualStyleBackColor = True
        '
        'Brick2 (cabeçada opcional acima de Upper1 -> 85px de folga)
        '
        Me.Brick2.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Brick2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick2.Location = New System.Drawing.Point(530, 100)
        Me.Brick2.Name = "Brick2"
        Me.Brick2.Size = New System.Drawing.Size(40, 40)
        Me.Brick2.TabIndex = 12
        Me.Brick2.Text = My.Resources.Strings.BrickLabel
        Me.Brick2.Tag = "BrickLabel"
        Me.Brick2.UseVisualStyleBackColor = False
        '
        'Upper2 (Rota alta)
        '
        Me.Upper2.Location = New System.Drawing.Point(595, 175)
        Me.Upper2.Name = "Upper2"
        Me.Upper2.Size = New System.Drawing.Size(140, 28)
        Me.Upper2.TabIndex = 13
        Me.Upper2.Text = ">>"
        Me.Upper2.UseVisualStyleBackColor = True
        '
        'Upper3 (Rota alta alinhada com o topo da chaminé)
        '
        Me.Upper3.Location = New System.Drawing.Point(790, 130)
        Me.Upper3.Name = "Upper3"
        Me.Upper3.Size = New System.Drawing.Size(130, 28)
        Me.Upper3.TabIndex = 14
        Me.Upper3.Text = ">>>"
        Me.Upper3.UseVisualStyleBackColor = True
        '
        'Platform2 (Ketsu: esteira rápida final Maximum=6 -> ~16 px/step)
        '
        Me.Platform2.Location = New System.Drawing.Point(1098, 125)
        Me.Platform2.Maximum = 6
        Me.Platform2.Name = "Platform2"
        Me.Platform2.Size = New System.Drawing.Size(243, 45)
        Me.Platform2.TabIndex = 15
        '
        'CheckBox1 (Flag padrão Fase03: 12px da borda direita)
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(1478, 368)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(50, 19)
        Me.CheckBox1.TabIndex = 16
        Me.CheckBox1.Text = My.Resources.Strings.FlagLabel
        Me.CheckBox1.Tag = "FlagLabel"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'Fase04
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1540, 450)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.Platform2)
        Me.Controls.Add(Me.Upper3)
        Me.Controls.Add(Me.Upper2)
        Me.Controls.Add(Me.Brick2)
        Me.Controls.Add(Me.Upper1)
        Me.Controls.Add(Me.Brick3)
        Me.Controls.Add(Me.WallR)
        Me.Controls.Add(Me.WallL)
        Me.Controls.Add(Me.FloorGoal)
        Me.Controls.Add(Me.FloorChimney)
        Me.Controls.Add(Me.FloorMid)
        Me.Controls.Add(Me.FloorIce1)
        Me.Controls.Add(Me.Brick1)
        Me.Controls.Add(Me.Platform1)
        Me.Controls.Add(Me.FloorStart)
        Me.Controls.Add(Me.Player)
        Me.Name = "Fase04"
        Me.Text = "Fase04"
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Platform2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Player As Button
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents FloorStart As Button
    Friend WithEvents Platform1 As TrackBar
    Friend WithEvents FloorIce1 As Button
    Friend WithEvents FloorMid As Button
    Friend WithEvents FloorChimney As Button
    Friend WithEvents FloorGoal As Button
    Friend WithEvents WallL As Button
    Friend WithEvents WallR As Button
    Friend WithEvents Upper1 As Button
    Friend WithEvents Upper2 As Button
    Friend WithEvents Upper3 As Button
    Friend WithEvents Platform2 As TrackBar
    Friend WithEvents Brick1 As Button
    Friend WithEvents Brick2 As Button
    Friend WithEvents Brick3 As Button
End Class
