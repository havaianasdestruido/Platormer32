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
        Me.BtnStart = New System.Windows.Forms.Button()
        Me.TrackBar1 = New System.Windows.Forms.TrackBar()
        Me.Break1 = New System.Windows.Forms.Button()
        Me.BtnMid = New System.Windows.Forms.Button()
        Me.BtnIce = New System.Windows.Forms.Button()
        Me.Break2 = New System.Windows.Forms.Button()
        Me.WallL = New System.Windows.Forms.Button()
        Me.WallR = New System.Windows.Forms.Button()
        Me.TrackBar2 = New System.Windows.Forms.TrackBar()
        Me.BtnHigh = New System.Windows.Forms.Button()
        Me.BtnGoal = New System.Windows.Forms.Button()
        Me.LabelHint = New System.Windows.Forms.Label()
        CType(Me.TrackBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TrackBar2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Player
        '
        Me.Player.BackColor = System.Drawing.SystemColors.Highlight
        Me.Player.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Player.Location = New System.Drawing.Point(16, 36)
        Me.Player.Name = "Player"
        Me.Player.Size = New System.Drawing.Size(22, 22)
        Me.Player.TabIndex = 0
        Me.Player.UseVisualStyleBackColor = False
        '
        'BtnStart
        '
        Me.BtnStart.Location = New System.Drawing.Point(8, 72)
        Me.BtnStart.Name = "BtnStart"
        Me.BtnStart.Size = New System.Drawing.Size(90, 28)
        Me.BtnStart.TabIndex = 1
        Me.BtnStart.Text = "Start"
        Me.BtnStart.UseVisualStyleBackColor = True
        '
        'TrackBar1 (conveyor right)
        '
        Me.TrackBar1.Location = New System.Drawing.Point(108, 120)
        Me.TrackBar1.Name = "TrackBar1"
        Me.TrackBar1.Size = New System.Drawing.Size(170, 45)
        Me.TrackBar1.TabIndex = 2
        '
        'Break1 (breakable block mid-air after conveyor)
        '
        Me.Break1.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Break1.Location = New System.Drawing.Point(290, 145)
        Me.Break1.Name = "Break1"
        Me.Break1.Size = New System.Drawing.Size(34, 34)
        Me.Break1.TabIndex = 3
        Me.Break1.UseVisualStyleBackColor = False
        '
        'BtnMid
        '
        Me.BtnMid.Location = New System.Drawing.Point(250, 210)
        Me.BtnMid.Name = "BtnMid"
        Me.BtnMid.Size = New System.Drawing.Size(100, 26)
        Me.BtnMid.TabIndex = 4
        Me.BtnMid.Text = "Mid"
        Me.BtnMid.UseVisualStyleBackColor = True
        '
        'BtnIce (long slippery ice floor)
        '
        Me.BtnIce.BackColor = System.Drawing.Color.FromArgb(0, 192, 255)
        Me.BtnIce.Location = New System.Drawing.Point(60, 355)
        Me.BtnIce.Name = "BtnIce"
        Me.BtnIce.Size = New System.Drawing.Size(330, 30)
        Me.BtnIce.TabIndex = 5
        Me.BtnIce.Text = "ice run!"
        Me.BtnIce.UseVisualStyleBackColor = False
        '
        'Break2 (breakable barrier guarding chimney entrance)
        '
        Me.Break2.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Break2.Location = New System.Drawing.Point(455, 315)
        Me.Break2.Name = "Break2"
        Me.Break2.Size = New System.Drawing.Size(36, 36)
        Me.Break2.TabIndex = 6
        Me.Break2.UseVisualStyleBackColor = False
        '
        'WallL (left wall of wall-jump chimney)
        '
        Me.WallL.Location = New System.Drawing.Point(495, 150)
        Me.WallL.Name = "WallL"
        Me.WallL.Size = New System.Drawing.Size(26, 210)
        Me.WallL.TabIndex = 7
        Me.WallL.UseVisualStyleBackColor = True
        '
        'WallR (right wall of wall-jump chimney)
        '
        Me.WallR.Location = New System.Drawing.Point(585, 120)
        Me.WallR.Name = "WallR"
        Me.WallR.Size = New System.Drawing.Size(26, 240)
        Me.WallR.TabIndex = 8
        Me.WallR.UseVisualStyleBackColor = True
        '
        'BtnHigh (top landing after chimney)
        '
        Me.BtnHigh.Location = New System.Drawing.Point(615, 120)
        Me.BtnHigh.Name = "BtnHigh"
        Me.BtnHigh.Size = New System.Drawing.Size(60, 26)
        Me.BtnHigh.TabIndex = 9
        Me.BtnHigh.UseVisualStyleBackColor = True
        '
        'TrackBar2 (reversed conveyor pushing left)
        '
        Me.TrackBar2.Location = New System.Drawing.Point(420, 75)
        Me.TrackBar2.Name = "TrackBar2"
        Me.TrackBar2.Size = New System.Drawing.Size(150, 45)
        Me.TrackBar2.TabIndex = 10
        '
        'BtnGoal (final goal platform)
        '
        Me.BtnGoal.Location = New System.Drawing.Point(690, 95)
        Me.BtnGoal.Name = "BtnGoal"
        Me.BtnGoal.Size = New System.Drawing.Size(90, 26)
        Me.BtnGoal.TabIndex = 11
        Me.BtnGoal.Text = "Goal"
        Me.BtnGoal.UseVisualStyleBackColor = True
        '
        'CheckBox1 (flag)
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(730, 72)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(15, 14)
        Me.CheckBox1.TabIndex = 12
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'LabelHint
        '
        Me.LabelHint.AutoSize = True
        Me.LabelHint.Location = New System.Drawing.Point(62, 395)
        Me.LabelHint.Name = "LabelHint"
        Me.LabelHint.Size = New System.Drawing.Size(270, 15)
        Me.LabelHint.TabIndex = 13
        Me.LabelHint.Text = "conveyor -> ice -> dash -> wall jump!"
        '
        'Fase04
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.LabelHint)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.BtnGoal)
        Me.Controls.Add(Me.TrackBar2)
        Me.Controls.Add(Me.BtnHigh)
        Me.Controls.Add(Me.WallR)
        Me.Controls.Add(Me.WallL)
        Me.Controls.Add(Me.Break2)
        Me.Controls.Add(Me.BtnIce)
        Me.Controls.Add(Me.BtnMid)
        Me.Controls.Add(Me.Break1)
        Me.Controls.Add(Me.TrackBar1)
        Me.Controls.Add(Me.BtnStart)
        Me.Controls.Add(Me.Player)
        Me.Name = "Fase04"
        Me.Text = "Fase04"
        CType(Me.TrackBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TrackBar2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Player As Button
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents BtnStart As Button
    Friend WithEvents TrackBar1 As TrackBar
    Friend WithEvents Break1 As Button
    Friend WithEvents BtnMid As Button
    Friend WithEvents BtnIce As Button
    Friend WithEvents Break2 As Button
    Friend WithEvents WallL As Button
    Friend WithEvents WallR As Button
    Friend WithEvents TrackBar2 As TrackBar
    Friend WithEvents BtnHigh As Button
    Friend WithEvents BtnGoal As Button
    Friend WithEvents LabelHint As Label
End Class
