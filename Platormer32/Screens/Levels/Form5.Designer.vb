<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
    Inherits GameLevel

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Player = New System.Windows.Forms.Button()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.Platform1 = New System.Windows.Forms.TrackBar()
        Me.Platform2 = New System.Windows.Forms.TrackBar()
        Me.Floor = New System.Windows.Forms.Button()
        Me.Upstairs = New System.Windows.Forms.Button()
        Me.Ceiling = New System.Windows.Forms.Button()
        Me.GuessWhat = New System.Windows.Forms.Button()
        Me.Concrete = New System.Windows.Forms.Button()
        Me.LittleGreyWall = New System.Windows.Forms.Button()
        Me.SafetyFloor = New System.Windows.Forms.Button()
        Me.SafetyWall = New System.Windows.Forms.Button()
        Me.WallLeft = New System.Windows.Forms.Button()
        Me.WallRight = New System.Windows.Forms.Button()
        Me.Brick1 = New System.Windows.Forms.Button()
        Me.Brick2 = New System.Windows.Forms.Button()
        Me.Brick3 = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Platform2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Player
        '
        Me.Player.Location = New System.Drawing.Point(12, 240)
        Me.Player.Name = "Player"
        Me.Player.Size = New System.Drawing.Size(35, 35)
        Me.Player.TabIndex = 0
        Me.Player.Text = ":)"
        Me.Player.UseVisualStyleBackColor = True
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(1478, 161)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(50, 19)
        Me.CheckBox1.TabIndex = 1
        Me.CheckBox1.Text = "Flag"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'Platform1
        '
        Me.Platform1.Location = New System.Drawing.Point(330, 287)
        Me.Platform1.Maximum = 10
        Me.Platform1.Name = "Platform1"
        Me.Platform1.Size = New System.Drawing.Size(243, 45)
        Me.Platform1.TabIndex = 2
        '
        'Platform2
        '
        Me.Platform2.Location = New System.Drawing.Point(1280, 180)
        Me.Platform2.Maximum = 50
        Me.Platform2.Name = "Platform2"
        Me.Platform2.Size = New System.Drawing.Size(243, 45)
        Me.Platform2.TabIndex = 3
        '
        'Floor
        '
        Me.Floor.Location = New System.Drawing.Point(12, 287)
        Me.Floor.Name = "Floor"
        Me.Floor.Size = New System.Drawing.Size(243, 45)
        Me.Floor.TabIndex = 4
        Me.Floor.Text = "F L O O R (the sequel)"
        Me.Floor.UseVisualStyleBackColor = True
        '
        'Upstairs
        '
        Me.Upstairs.Location = New System.Drawing.Point(12, 180)
        Me.Upstairs.Name = "Upstairs"
        Me.Upstairs.Size = New System.Drawing.Size(180, 33)
        Me.Upstairs.TabIndex = 5
        Me.Upstairs.Text = "Guess what (upstairs)"
        Me.Upstairs.UseVisualStyleBackColor = True
        '
        'Ceiling
        '
        Me.Ceiling.Location = New System.Drawing.Point(330, 12)
        Me.Ceiling.Name = "Ceiling"
        Me.Ceiling.Size = New System.Drawing.Size(500, 33)
        Me.Ceiling.TabIndex = 6
        Me.Ceiling.Text = "CEILING (it followed you)"
        Me.Ceiling.UseVisualStyleBackColor = True
        '
        'GuessWhat
        '
        Me.GuessWhat.Location = New System.Drawing.Point(700, 287)
        Me.GuessWhat.Name = "GuessWhat"
        Me.GuessWhat.Size = New System.Drawing.Size(120, 33)
        Me.GuessWhat.TabIndex = 7
        Me.GuessWhat.Text = "Guess what"
        Me.GuessWhat.UseVisualStyleBackColor = True
        '
        'Concrete
        '
        Me.Concrete.Location = New System.Drawing.Point(820, 287)
        Me.Concrete.Name = "Concrete"
        Me.Concrete.Size = New System.Drawing.Size(200, 45)
        Me.Concrete.TabIndex = 8
        Me.Concrete.Text = "Concrete (the sequel)"
        Me.Concrete.UseVisualStyleBackColor = True
        '
        'LittleGreyWall
        '
        Me.LittleGreyWall.Location = New System.Drawing.Point(950, 180)
        Me.LittleGreyWall.Name = "LittleGreyWall"
        Me.LittleGreyWall.Size = New System.Drawing.Size(56, 107)
        Me.LittleGreyWall.TabIndex = 9
        Me.LittleGreyWall.Text = "Little grey wall"
        Me.LittleGreyWall.UseVisualStyleBackColor = True
        '
        'SafetyFloor
        '
        Me.SafetyFloor.Location = New System.Drawing.Point(12, 393)
        Me.SafetyFloor.Name = "SafetyFloor"
        Me.SafetyFloor.Size = New System.Drawing.Size(1214, 45)
        Me.SafetyFloor.TabIndex = 10
        Me.SafetyFloor.Text = "down here. trust me. (safety floor)"
        Me.SafetyFloor.UseVisualStyleBackColor = True
        '
        'SafetyWall
        '
        Me.SafetyWall.Location = New System.Drawing.Point(700, 320)
        Me.SafetyWall.Name = "SafetyWall"
        Me.SafetyWall.Size = New System.Drawing.Size(36, 73)
        Me.SafetyWall.TabIndex = 11
        Me.SafetyWall.Text = "W" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "A" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "L" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "L"
        Me.SafetyWall.UseVisualStyleBackColor = True
        '
        'WallLeft
        '
        Me.WallLeft.Location = New System.Drawing.Point(1070, 87)
        Me.WallLeft.Name = "WallLeft"
        Me.WallLeft.Size = New System.Drawing.Size(36, 233)
        Me.WallLeft.TabIndex = 12
        Me.WallLeft.Text = "W" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "A" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "L" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "L"
        Me.WallLeft.UseVisualStyleBackColor = True
        '
        'WallRight
        '
        Me.WallRight.Location = New System.Drawing.Point(1190, 87)
        Me.WallRight.Name = "WallRight"
        Me.WallRight.Size = New System.Drawing.Size(36, 306)
        Me.WallRight.TabIndex = 13
        Me.WallRight.Text = "W" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "A" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "L" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "L"
        Me.WallRight.UseVisualStyleBackColor = True
        '
        'Brick1
        '
        Me.Brick1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Brick1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick1.Location = New System.Drawing.Point(220, 180)
        Me.Brick1.Name = "Brick1"
        Me.Brick1.Size = New System.Drawing.Size(40, 40)
        Me.Brick1.TabIndex = 14
        Me.Brick1.Text = "BRI" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "CK"
        Me.Brick1.UseVisualStyleBackColor = False
        '
        'Brick2
        '
        Me.Brick2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Brick2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick2.Location = New System.Drawing.Point(820, 247)
        Me.Brick2.Name = "Brick2"
        Me.Brick2.Size = New System.Drawing.Size(40, 40)
        Me.Brick2.TabIndex = 15
        Me.Brick2.Text = "BRI" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "CK"
        Me.Brick2.UseVisualStyleBackColor = False
        '
        'Brick3
        '
        Me.Brick3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Brick3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Brick3.Location = New System.Drawing.Point(1128, 200)
        Me.Brick3.Name = "Brick3"
        Me.Brick3.Size = New System.Drawing.Size(40, 40)
        Me.Brick3.TabIndex = 16
        Me.Brick3.Text = "BRI" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "CK"
        Me.Brick3.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1540, 450)
        Me.PictureBox1.TabIndex = 17
        Me.PictureBox1.TabStop = False
        '
        'Form5
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1540, 450)
        Me.Controls.Add(Me.Player)
        Me.Controls.Add(Me.Brick1)
        Me.Controls.Add(Me.Brick2)
        Me.Controls.Add(Me.Brick3)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.Platform1)
        Me.Controls.Add(Me.Platform2)
        Me.Controls.Add(Me.Floor)
        Me.Controls.Add(Me.Upstairs)
        Me.Controls.Add(Me.Ceiling)
        Me.Controls.Add(Me.GuessWhat)
        Me.Controls.Add(Me.Concrete)
        Me.Controls.Add(Me.LittleGreyWall)
        Me.Controls.Add(Me.SafetyFloor)
        Me.Controls.Add(Me.SafetyWall)
        Me.Controls.Add(Me.WallLeft)
        Me.Controls.Add(Me.WallRight)
        Me.Controls.Add(Me.PictureBox1)
        Me.Name = "Form5"
        Me.Text = "Form5"
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Platform2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Player As Button
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Platform1 As TrackBar
    Friend WithEvents Platform2 As TrackBar
    Friend WithEvents Floor As Button
    Friend WithEvents Upstairs As Button
    Friend WithEvents Ceiling As Button
    Friend WithEvents GuessWhat As Button
    Friend WithEvents Concrete As Button
    Friend WithEvents LittleGreyWall As Button
    Friend WithEvents SafetyFloor As Button
    Friend WithEvents SafetyWall As Button
    Friend WithEvents WallLeft As Button
    Friend WithEvents WallRight As Button
    Friend WithEvents Brick1 As Button
    Friend WithEvents Brick2 As Button
    Friend WithEvents Brick3 As Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
