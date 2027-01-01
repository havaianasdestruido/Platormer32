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
        Me.FloorMid = New System.Windows.Forms.Button()
        Me.Brick1 = New System.Windows.Forms.Button()
        Me.FloorIce = New System.Windows.Forms.Button()
        Me.WallL = New System.Windows.Forms.Button()
        Me.WallR = New System.Windows.Forms.Button()
        Me.Brick2 = New System.Windows.Forms.Button()
        Me.Platform2 = New System.Windows.Forms.TrackBar()
        Me.FloorGoal = New System.Windows.Forms.Button()
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Platform2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Player
        '
        Me.Player.Location = New System.Drawing.Point(32, 260)
        Me.Player.Name = "Player"
        Me.Player.Size = New System.Drawing.Size(35, 35)
        Me.Player.TabIndex = 0
        Me.Player.Text = ":)"
        Me.Player.UseVisualStyleBackColor = True
        '
        'FloorStart
        '
        Me.FloorStart.Location = New System.Drawing.Point(12, 305)
        Me.FloorStart.Name = "FloorStart"
        Me.FloorStart.Size = New System.Drawing.Size(160, 133)
        Me.FloorStart.TabIndex = 1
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
        Me.Platform1.TabIndex = 2
        '
        'FloorMid
        '
        Me.FloorMid.Location = New System.Drawing.Point(430, 305)
        Me.FloorMid.Name = "FloorMid"
        Me.FloorMid.Size = New System.Drawing.Size(150, 133)
        Me.FloorMid.TabIndex = 3
        Me.FloorMid.Text = My.Resources.Strings.Form4Concrete
        Me.FloorMid.Tag = "Form4Concrete"
        Me.FloorMid.UseVisualStyleBackColor = True
        '
        'Brick1
        '
        Me.Brick1.BackColor = System.Drawing.Color.FromArgb(255, 128, 0)
        Me.Brick1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick1.Location = New System.Drawing.Point(485, 259)
        Me.Brick1.Name = "Brick1"
        Me.Brick1.Size = New System.Drawing.Size(40, 40)
        Me.Brick1.TabIndex = 4
        Me.Brick1.Text = My.Resources.Strings.BrickLabel
        Me.Brick1.Tag = "BrickLabel"
        Me.Brick1.UseVisualStyleBackColor = False
        '
        'FloorIce (slide right to build speed)
        '
        Me.FloorIce.BackColor = System.Drawing.Color.FromArgb(255, 173, 216, 230)
        Me.FloorIce.Location = New System.Drawing.Point(600, 305)
        Me.FloorIce.Name = "FloorIce"
        Me.FloorIce.Size = New System.Drawing.Size(280, 45)
        Me.FloorIce.TabIndex = 5
        Me.FloorIce.Text = My.Resources.Strings.Form4LongFloorJoke
        Me.FloorIce.Tag = "Form4LongFloorJoke"
        Me.FloorIce.UseVisualStyleBackColor = False
        '
        'WallL (step up / wall-jump left wall)
        '
        Me.WallL.Location = New System.Drawing.Point(920, 210)
        Me.WallL.Name = "WallL"
        Me.WallL.Size = New System.Drawing.Size(36, 228)
        Me.WallL.TabIndex = 6
        Me.WallL.Text = My.Resources.Strings.WallVertical
        Me.WallL.Tag = "WallVertical"
        Me.WallL.UseVisualStyleBackColor = True
        '
        'WallR (step up / wall-jump right wall)
        '
        Me.WallR.Location = New System.Drawing.Point(1055, 145)
        Me.WallR.Name = "WallR"
        Me.WallR.Size = New System.Drawing.Size(36, 293)
        Me.WallR.TabIndex = 7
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
        Me.Brick2.TabIndex = 8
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
        Me.Platform2.TabIndex = 9
        '
        'FloorGoal
        '
        Me.FloorGoal.Location = New System.Drawing.Point(1355, 220)
        Me.FloorGoal.Name = "FloorGoal"
        Me.FloorGoal.Size = New System.Drawing.Size(173, 218)
        Me.FloorGoal.TabIndex = 10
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
        Me.CheckBox1.TabIndex = 11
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
        Me.Controls.Add(Me.FloorIce)
        Me.Controls.Add(Me.Brick1)
        Me.Controls.Add(Me.FloorMid)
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
    Friend WithEvents FloorMid As Button
    Friend WithEvents Brick1 As Button
    Friend WithEvents FloorIce As Button
    Friend WithEvents WallL As Button
    Friend WithEvents WallR As Button
    Friend WithEvents Brick2 As Button
    Friend WithEvents Platform2 As TrackBar
    Friend WithEvents FloorGoal As Button
End Class
