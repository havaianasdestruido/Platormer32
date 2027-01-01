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
        Me.CeilingTop = New System.Windows.Forms.Button()
        Me.FloorStart = New System.Windows.Forms.Button()
        Me.Platform1 = New System.Windows.Forms.TrackBar()
        Me.BlockA = New System.Windows.Forms.Button()
        Me.BrickAir = New System.Windows.Forms.Button()
        Me.FloorMid = New System.Windows.Forms.Button()
        Me.Brick1 = New System.Windows.Forms.Button()
        Me.Parkour1 = New System.Windows.Forms.Button()
        Me.Parkour2 = New System.Windows.Forms.Button()
        Me.Parkour3 = New System.Windows.Forms.Button()
        Me.FloorIce = New System.Windows.Forms.Button()
        Me.BlockB = New System.Windows.Forms.Button()
        Me.BrickDash = New System.Windows.Forms.Button()
        Me.WallL = New System.Windows.Forms.Button()
        Me.WallR = New System.Windows.Forms.Button()
        Me.Brick2 = New System.Windows.Forms.Button()
        Me.Platform2 = New System.Windows.Forms.TrackBar()
        Me.FloorGoal = New System.Windows.Forms.Button()
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Platform2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CeilingTop (enquadramento superior estilo Fase03, com muita folga abaixo)
        '
        Me.CeilingTop.Location = New System.Drawing.Point(12, 12)
        Me.CeilingTop.Name = "CeilingTop"
        Me.CeilingTop.Size = New System.Drawing.Size(1516, 24)
        Me.CeilingTop.TabIndex = 0
        Me.CeilingTop.Text = My.Resources.Strings.CeilingLabel
        Me.CeilingTop.Tag = "CeilingLabel"
        Me.CeilingTop.UseVisualStyleBackColor = True
        '
        'Player
        '
        Me.Player.Location = New System.Drawing.Point(32, 260)
        Me.Player.Name = "Player"
        Me.Player.Size = New System.Drawing.Size(35, 35)
        Me.Player.TabIndex = 1
        Me.Player.Text = ":)"
        Me.Player.UseVisualStyleBackColor = True
        '
        'FloorStart
        '
        Me.FloorStart.Location = New System.Drawing.Point(12, 305)
        Me.FloorStart.Name = "FloorStart"
        Me.FloorStart.Size = New System.Drawing.Size(160, 133)
        Me.FloorStart.TabIndex = 2
        Me.FloorStart.Text = My.Resources.Strings.Form4WallJoke
        Me.FloorStart.Tag = "Form4WallJoke"
        Me.FloorStart.UseVisualStyleBackColor = True
        '
        'Platform1 (conveyor right)
        '
        Me.Platform1.Location = New System.Drawing.Point(180, 305)
        Me.Platform1.Maximum = 50
        Me.Platform1.Name = "Platform1"
        Me.Platform1.Size = New System.Drawing.Size(243, 45)
        Me.Platform1.TabIndex = 3
        '
        'BlockA (suporte abaixo da esteira inicial)
        '
        Me.BlockA.Location = New System.Drawing.Point(180, 356)
        Me.BlockA.Name = "BlockA"
        Me.BlockA.Size = New System.Drawing.Size(243, 82)
        Me.BlockA.TabIndex = 4
        Me.BlockA.Text = My.Resources.Strings.Form4Concrete
        Me.BlockA.Tag = "Form4Concrete"
        Me.BlockA.UseVisualStyleBackColor = True
        '
        'BrickAir (tijolo bônus aéreo para quem pula cedo da esteira)
        '
        Me.BrickAir.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.BrickAir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BrickAir.Location = New System.Drawing.Point(340, 185)
        Me.BrickAir.Name = "BrickAir"
        Me.BrickAir.Size = New System.Drawing.Size(40, 40)
        Me.BrickAir.TabIndex = 5
        Me.BrickAir.Text = My.Resources.Strings.BrickLabel
        Me.BrickAir.Tag = "BrickLabel"
        Me.BrickAir.UseVisualStyleBackColor = False
        '
        'FloorMid
        '
        Me.FloorMid.Location = New System.Drawing.Point(430, 305)
        Me.FloorMid.Name = "FloorMid"
        Me.FloorMid.Size = New System.Drawing.Size(150, 133)
        Me.FloorMid.TabIndex = 6
        Me.FloorMid.Text = My.Resources.Strings.Form4Concrete
        Me.FloorMid.Tag = "Form4Concrete"
        Me.FloorMid.UseVisualStyleBackColor = True
        '
        'Brick1 (tijolo no caminho principal)
        '
        Me.Brick1.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Brick1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick1.Location = New System.Drawing.Point(485, 259)
        Me.Brick1.Name = "Brick1"
        Me.Brick1.Size = New System.Drawing.Size(40, 40)
        Me.Brick1.TabIndex = 7
        Me.Brick1.Text = My.Resources.Strings.BrickLabel
        Me.Brick1.Tag = "BrickLabel"
        Me.Brick1.UseVisualStyleBackColor = False
        '
        'Parkour1 / Parkour2 / Parkour3 (rota alta de parkour em velocidade)
        '
        Me.Parkour1.Location = New System.Drawing.Point(540, 195)
        Me.Parkour1.Name = "Parkour1"
        Me.Parkour1.Size = New System.Drawing.Size(75, 24)
        Me.Parkour1.TabIndex = 8
        Me.Parkour1.Text = ">"
        Me.Parkour1.UseVisualStyleBackColor = True
        '
        Me.Parkour2.Location = New System.Drawing.Point(685, 145)
        Me.Parkour2.Name = "Parkour2"
        Me.Parkour2.Size = New System.Drawing.Size(75, 24)
        Me.Parkour2.TabIndex = 18
        Me.Parkour2.Text = ">>"
        Me.Parkour2.UseVisualStyleBackColor = True
        '
        Me.Parkour3.Location = New System.Drawing.Point(830, 105)
        Me.Parkour3.Name = "Parkour3"
        Me.Parkour3.Size = New System.Drawing.Size(90, 24)
        Me.Parkour3.TabIndex = 19
        Me.Parkour3.Text = ">>>"
        Me.Parkour3.UseVisualStyleBackColor = True
        '
        'FloorIce (slide right to build speed)
        '
        Me.FloorIce.BackColor = System.Drawing.Color.FromArgb(255, 173, 216, 230)
        Me.FloorIce.Location = New System.Drawing.Point(600, 305)
        Me.FloorIce.Name = "FloorIce"
        Me.FloorIce.Size = New System.Drawing.Size(280, 45)
        Me.FloorIce.TabIndex = 9
        Me.FloorIce.Text = My.Resources.Strings.Form4LongFloorJoke
        Me.FloorIce.Tag = "Form4LongFloorJoke"
        Me.FloorIce.UseVisualStyleBackColor = False
        '
        'BlockB (base estrutural abaixo do gelo)
        '
        Me.BlockB.Location = New System.Drawing.Point(600, 356)
        Me.BlockB.Name = "BlockB"
        Me.BlockB.Size = New System.Drawing.Size(280, 82)
        Me.BlockB.TabIndex = 10
        Me.BlockB.Text = My.Resources.Strings.Form4Concrete
        Me.BlockB.Tag = "Form4Concrete"
        Me.BlockB.UseVisualStyleBackColor = True
        '
        'BrickDash (tijolo para quebrar com dash aéreo vindo do gelo)
        '
        Me.BrickDash.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.BrickDash.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BrickDash.Location = New System.Drawing.Point(855, 195)
        Me.BrickDash.Name = "BrickDash"
        Me.BrickDash.Size = New System.Drawing.Size(40, 40)
        Me.BrickDash.TabIndex = 11
        Me.BrickDash.Text = My.Resources.Strings.BrickLabel
        Me.BrickDash.Tag = "BrickLabel"
        Me.BrickDash.UseVisualStyleBackColor = False
        '
        'WallL (step up / wall-jump left wall)
        '
        Me.WallL.Location = New System.Drawing.Point(920, 210)
        Me.WallL.Name = "WallL"
        Me.WallL.Size = New System.Drawing.Size(36, 228)
        Me.WallL.TabIndex = 12
        Me.WallL.Text = My.Resources.Strings.WallVertical
        Me.WallL.Tag = "WallVertical"
        Me.WallL.UseVisualStyleBackColor = True
        '
        'WallR (step up / wall-jump right wall)
        '
        Me.WallR.Location = New System.Drawing.Point(1055, 145)
        Me.WallR.Name = "WallR"
        Me.WallR.Size = New System.Drawing.Size(36, 293)
        Me.WallR.TabIndex = 13
        Me.WallR.Text = My.Resources.Strings.WallVertical
        Me.WallR.Tag = "WallVertical"
        Me.WallR.UseVisualStyleBackColor = True
        '
        'Brick2
        '
        Me.Brick2.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Brick2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick2.Location = New System.Drawing.Point(1185, 99)
        Me.Brick2.Name = "Brick2"
        Me.Brick2.Size = New System.Drawing.Size(40, 40)
        Me.Brick2.TabIndex = 14
        Me.Brick2.Text = My.Resources.Strings.BrickLabel
        Me.Brick2.Tag = "BrickLabel"
        Me.Brick2.UseVisualStyleBackColor = False
        '
        'Platform2 (high conveyor right to goal)
        '
        Me.Platform2.Location = New System.Drawing.Point(1098, 145)
        Me.Platform2.Maximum = 50
        Me.Platform2.Name = "Platform2"
        Me.Platform2.Size = New System.Drawing.Size(243, 45)
        Me.Platform2.TabIndex = 15
        '
        'FloorGoal
        '
        Me.FloorGoal.Location = New System.Drawing.Point(1355, 220)
        Me.FloorGoal.Name = "FloorGoal"
        Me.FloorGoal.Size = New System.Drawing.Size(173, 218)
        Me.FloorGoal.TabIndex = 16
        Me.FloorGoal.Text = My.Resources.Strings.Form4GuessWhat
        Me.FloorGoal.Tag = "Form4GuessWhat"
        Me.FloorGoal.UseVisualStyleBackColor = True
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(1418, 195)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(50, 19)
        Me.CheckBox1.TabIndex = 17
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
        Me.Controls.Add(Me.FloorGoal)
        Me.Controls.Add(Me.Platform2)
        Me.Controls.Add(Me.Brick2)
        Me.Controls.Add(Me.WallR)
        Me.Controls.Add(Me.WallL)
        Me.Controls.Add(Me.BrickDash)
        Me.Controls.Add(Me.BlockB)
        Me.Controls.Add(Me.FloorIce)
        Me.Controls.Add(Me.Parkour3)
        Me.Controls.Add(Me.Parkour2)
        Me.Controls.Add(Me.Parkour1)
        Me.Controls.Add(Me.Brick1)
        Me.Controls.Add(Me.FloorMid)
        Me.Controls.Add(Me.BrickAir)
        Me.Controls.Add(Me.BlockA)
        Me.Controls.Add(Me.Platform1)
        Me.Controls.Add(Me.FloorStart)
        Me.Controls.Add(Me.Player)
        Me.Controls.Add(Me.CeilingTop)
        Me.Name = "Fase04"
        Me.Text = "Fase04"
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Platform2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Player As Button
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CeilingTop As Button
    Friend WithEvents FloorStart As Button
    Friend WithEvents Platform1 As TrackBar
    Friend WithEvents BlockA As Button
    Friend WithEvents BrickAir As Button
    Friend WithEvents FloorMid As Button
    Friend WithEvents Brick1 As Button
    Friend WithEvents Parkour1 As Button
    Friend WithEvents Parkour2 As Button
    Friend WithEvents Parkour3 As Button
    Friend WithEvents FloorIce As Button
    Friend WithEvents BlockB As Button
    Friend WithEvents BrickDash As Button
    Friend WithEvents WallL As Button
    Friend WithEvents WallR As Button
    Friend WithEvents Brick2 As Button
    Friend WithEvents Platform2 As TrackBar
    Friend WithEvents FloorGoal As Button
End Class
