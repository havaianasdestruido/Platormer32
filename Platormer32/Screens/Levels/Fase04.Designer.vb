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
        Me.Platform1 = New System.Windows.Forms.TrackBar()
        Me.Platform2 = New System.Windows.Forms.TrackBar()
        Me.Platform3 = New System.Windows.Forms.TrackBar()
        Me.FloorLeft = New System.Windows.Forms.Button()
        Me.FloorMid = New System.Windows.Forms.Button()
        Me.FloorIce = New System.Windows.Forms.Button()
        Me.FloorGoal = New System.Windows.Forms.Button()
        Me.WallStart = New System.Windows.Forms.Button()
        Me.WallCorridor = New System.Windows.Forms.Button()
        Me.WallChimneyL = New System.Windows.Forms.Button()
        Me.WallChimneyR = New System.Windows.Forms.Button()
        Me.WallEnd = New System.Windows.Forms.Button()
        Me.Ceiling1 = New System.Windows.Forms.Button()
        Me.Ceiling2 = New System.Windows.Forms.Button()
        Me.Brick1 = New System.Windows.Forms.Button()
        Me.Brick2 = New System.Windows.Forms.Button()
        Me.Brick3 = New System.Windows.Forms.Button()
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Platform2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Platform3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Player
        '
        Me.Player.Location = New System.Drawing.Point(12, 12)
        Me.Player.Name = "Player"
        Me.Player.Size = New System.Drawing.Size(35, 35)
        Me.Player.TabIndex = 0
        Me.Player.Text = ":)"
        Me.Player.UseVisualStyleBackColor = True
        '
        'Platform1 (starting conveyor right)
        '
        Me.Platform1.Location = New System.Drawing.Point(12, 87)
        Me.Platform1.Maximum = 50
        Me.Platform1.Name = "Platform1"
        Me.Platform1.Size = New System.Drawing.Size(243, 45)
        Me.Platform1.TabIndex = 1
        '
        'FloorLeft
        '
        Me.FloorLeft.Location = New System.Drawing.Point(12, 138)
        Me.FloorLeft.Name = "FloorLeft"
        Me.FloorLeft.Size = New System.Drawing.Size(131, 300)
        Me.FloorLeft.TabIndex = 2
        Me.FloorLeft.Text = My.Resources.Strings.Form4WallJoke
        Me.FloorLeft.Tag = "Form4WallJoke"
        Me.FloorLeft.UseVisualStyleBackColor = True
        '
        'WallStart
        '
        Me.WallStart.Location = New System.Drawing.Point(261, 87)
        Me.WallStart.Name = "WallStart"
        Me.WallStart.Size = New System.Drawing.Size(226, 45)
        Me.WallStart.TabIndex = 3
        Me.WallStart.Text = My.Resources.Strings.WallSpacedFloor
        Me.WallStart.Tag = "WallSpacedFloor"
        Me.WallStart.UseVisualStyleBackColor = True
        '
        'Brick1
        '
        Me.Brick1.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Brick1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick1.Location = New System.Drawing.Point(350, 178)
        Me.Brick1.Name = "Brick1"
        Me.Brick1.Size = New System.Drawing.Size(40, 40)
        Me.Brick1.TabIndex = 4
        Me.Brick1.Text = My.Resources.Strings.BrickLabel
        Me.Brick1.Tag = "BrickLabel"
        Me.Brick1.UseVisualStyleBackColor = False
        '
        'FloorIce (long ice floor connecting the whole stage)
        '
        Me.FloorIce.BackColor = System.Drawing.Color.FromArgb(255, 173, 216, 230)
        Me.FloorIce.Location = New System.Drawing.Point(149, 393)
        Me.FloorIce.Name = "FloorIce"
        Me.FloorIce.Size = New System.Drawing.Size(1070, 45)
        Me.FloorIce.TabIndex = 5
        Me.FloorIce.Text = My.Resources.Strings.Form4LongFloorJoke
        Me.FloorIce.Tag = "Form4LongFloorJoke"
        Me.FloorIce.UseVisualStyleBackColor = False
        '
        'Ceiling1 (bem alto, só para guiar visualmente sem travar pulo)
        '
        Me.Ceiling1.Location = New System.Drawing.Point(495, 12)
        Me.Ceiling1.Name = "Ceiling1"
        Me.Ceiling1.Size = New System.Drawing.Size(340, 28)
        Me.Ceiling1.TabIndex = 6
        Me.Ceiling1.Text = My.Resources.Strings.CeilingLabel
        Me.Ceiling1.Tag = "CeilingLabel"
        Me.Ceiling1.UseVisualStyleBackColor = True
        '
        'WallCorridor
        '
        Me.WallCorridor.Location = New System.Drawing.Point(560, 165)
        Me.WallCorridor.Name = "WallCorridor"
        Me.WallCorridor.Size = New System.Drawing.Size(36, 222)
        Me.WallCorridor.TabIndex = 7
        Me.WallCorridor.Text = My.Resources.Strings.WallVertical
        Me.WallCorridor.Tag = "WallVertical"
        Me.WallCorridor.UseVisualStyleBackColor = True
        '
        'Platform2 (reversed conveyor pushing left)
        '
        Me.Platform2.Location = New System.Drawing.Point(598, 242)
        Me.Platform2.Maximum = 50
        Me.Platform2.Name = "Platform2"
        Me.Platform2.Size = New System.Drawing.Size(243, 45)
        Me.Platform2.TabIndex = 8
        '
        'Brick2
        '
        Me.Brick2.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Brick2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick2.Location = New System.Drawing.Point(710, 125)
        Me.Brick2.Name = "Brick2"
        Me.Brick2.Size = New System.Drawing.Size(40, 40)
        Me.Brick2.TabIndex = 9
        Me.Brick2.Text = My.Resources.Strings.BrickLabel
        Me.Brick2.Tag = "BrickLabel"
        Me.Brick2.UseVisualStyleBackColor = False
        '
        'FloorMid
        '
        Me.FloorMid.Location = New System.Drawing.Point(847, 242)
        Me.FloorMid.Name = "FloorMid"
        Me.FloorMid.Size = New System.Drawing.Size(140, 145)
        Me.FloorMid.TabIndex = 10
        Me.FloorMid.Text = My.Resources.Strings.Form4Concrete
        Me.FloorMid.Tag = "Form4Concrete"
        Me.FloorMid.UseVisualStyleBackColor = True
        '
        'WallChimneyL (topo em y=150 -> folga de 110px abaixo do teto)
        '
        Me.WallChimneyL.Location = New System.Drawing.Point(1045, 150)
        Me.WallChimneyL.Name = "WallChimneyL"
        Me.WallChimneyL.Size = New System.Drawing.Size(36, 175)
        Me.WallChimneyL.TabIndex = 11
        Me.WallChimneyL.Text = My.Resources.Strings.WallVertical
        Me.WallChimneyL.Tag = "WallVertical"
        Me.WallChimneyL.UseVisualStyleBackColor = True
        '
        'WallChimneyR
        '
        Me.WallChimneyR.Location = New System.Drawing.Point(1165, 180)
        Me.WallChimneyR.Name = "WallChimneyR"
        Me.WallChimneyR.Size = New System.Drawing.Size(36, 207)
        Me.WallChimneyR.TabIndex = 12
        Me.WallChimneyR.Text = My.Resources.Strings.WallVertical
        Me.WallChimneyR.Tag = "WallVertical"
        Me.WallChimneyR.UseVisualStyleBackColor = True
        '
        'Ceiling2 (mais fino para dar bastante altura de pulo)
        '
        Me.Ceiling2.Location = New System.Drawing.Point(940, 12)
        Me.Ceiling2.Name = "Ceiling2"
        Me.Ceiling2.Size = New System.Drawing.Size(580, 28)
        Me.Ceiling2.TabIndex = 13
        Me.Ceiling2.Text = My.Resources.Strings.CeilingLabel
        Me.Ceiling2.Tag = "CeilingLabel"
        Me.Ceiling2.UseVisualStyleBackColor = True
        '
        'Brick3
        '
        Me.Brick3.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Brick3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick3.Location = New System.Drawing.Point(1225, 165)
        Me.Brick3.Name = "Brick3"
        Me.Brick3.Size = New System.Drawing.Size(40, 40)
        Me.Brick3.TabIndex = 14
        Me.Brick3.Text = My.Resources.Strings.BrickLabel
        Me.Brick3.Tag = "BrickLabel"
        Me.Brick3.UseVisualStyleBackColor = False
        '
        'Platform3 (final conveyor right)
        '
        Me.Platform3.Location = New System.Drawing.Point(1210, 260)
        Me.Platform3.Maximum = 50
        Me.Platform3.Name = "Platform3"
        Me.Platform3.Size = New System.Drawing.Size(243, 45)
        Me.Platform3.TabIndex = 15
        '
        'FloorGoal
        '
        Me.FloorGoal.Location = New System.Drawing.Point(1285, 393)
        Me.FloorGoal.Name = "FloorGoal"
        Me.FloorGoal.Size = New System.Drawing.Size(243, 45)
        Me.FloorGoal.TabIndex = 16
        Me.FloorGoal.Text = My.Resources.Strings.Form4GuessWhat
        Me.FloorGoal.Tag = "Form4GuessWhat"
        Me.FloorGoal.UseVisualStyleBackColor = True
        '
        'WallEnd
        '
        Me.WallEnd.Location = New System.Drawing.Point(1492, 63)
        Me.WallEnd.Name = "WallEnd"
        Me.WallEnd.Size = New System.Drawing.Size(36, 324)
        Me.WallEnd.TabIndex = 17
        Me.WallEnd.Text = My.Resources.Strings.WallVertical
        Me.WallEnd.Tag = "WallVertical"
        Me.WallEnd.UseVisualStyleBackColor = True
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(1425, 368)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(50, 19)
        Me.CheckBox1.TabIndex = 18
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
        Me.Controls.Add(Me.WallEnd)
        Me.Controls.Add(Me.FloorGoal)
        Me.Controls.Add(Me.Platform3)
        Me.Controls.Add(Me.Brick3)
        Me.Controls.Add(Me.Ceiling2)
        Me.Controls.Add(Me.WallChimneyR)
        Me.Controls.Add(Me.WallChimneyL)
        Me.Controls.Add(Me.FloorMid)
        Me.Controls.Add(Me.Brick2)
        Me.Controls.Add(Me.Platform2)
        Me.Controls.Add(Me.WallCorridor)
        Me.Controls.Add(Me.Ceiling1)
        Me.Controls.Add(Me.FloorIce)
        Me.Controls.Add(Me.Brick1)
        Me.Controls.Add(Me.WallStart)
        Me.Controls.Add(Me.FloorLeft)
        Me.Controls.Add(Me.Platform1)
        Me.Controls.Add(Me.Player)
        Me.Name = "Fase04"
        Me.Text = "Fase04"
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Platform2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Platform3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Player As Button
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Platform1 As TrackBar
    Friend WithEvents Platform2 As TrackBar
    Friend WithEvents Platform3 As TrackBar
    Friend WithEvents FloorLeft As Button
    Friend WithEvents FloorMid As Button
    Friend WithEvents FloorIce As Button
    Friend WithEvents FloorGoal As Button
    Friend WithEvents WallStart As Button
    Friend WithEvents WallCorridor As Button
    Friend WithEvents WallChimneyL As Button
    Friend WithEvents WallChimneyR As Button
    Friend WithEvents WallEnd As Button
    Friend WithEvents Ceiling1 As Button
    Friend WithEvents Ceiling2 As Button
    Friend WithEvents Brick1 As Button
    Friend WithEvents Brick2 As Button
    Friend WithEvents Brick3 As Button
End Class
