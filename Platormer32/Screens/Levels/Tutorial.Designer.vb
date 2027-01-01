<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Tutorial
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
        Me.Floor = New System.Windows.Forms.Button()
        Me.Wall = New System.Windows.Forms.Button()
        Me.Platform2 = New System.Windows.Forms.CheckedListBox()
        Me.Platform1 = New System.Windows.Forms.TrackBar()
        Me.Platform3 = New System.Windows.Forms.TrackBar()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Platform3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Player
        '
        Me.Player.Location = New System.Drawing.Point(12, 12)
        Me.Player.Name = "Player"
        Me.Player.Size = New System.Drawing.Size(75, 69)
        Me.Player.TabIndex = 0
        Me.Player.Text = My.Resources.Strings.PlayerLabel
        Me.Player.Tag = "PlayerLabel"
        Me.Player.UseVisualStyleBackColor = True
        '
        'Floor
        '
        Me.Floor.Location = New System.Drawing.Point(13, 415)
        Me.Floor.Name = "Floor"
        Me.Floor.Size = New System.Drawing.Size(775, 23)
        Me.Floor.TabIndex = 1
        Me.Floor.Text = My.Resources.Strings.FloorLabel
        Me.Floor.Tag = "FloorLabel"
        Me.Floor.UseVisualStyleBackColor = True
        '
        'Wall
        '
        Me.Wall.Location = New System.Drawing.Point(383, 240)
        Me.Wall.Name = "Wall"
        Me.Wall.Size = New System.Drawing.Size(36, 169)
        Me.Wall.TabIndex = 2
        Me.Wall.Text = My.Resources.Strings.WallVertical
        Me.Wall.Tag = "WallVertical"
        Me.Wall.UseVisualStyleBackColor = True
        '
        'Platform2
        '
        Me.Platform2.FormattingEnabled = True
        Me.Platform2.Items.AddRange(New Object() {My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.WallItem, My.Resources.Strings.EasterEggItem})
        Me.Platform2.Tag = "WallItem|WallItem|WallItem|WallItem|WallItem|WallItem|WallItem|WallItem|WallItem|WallItem|WallItem|WallItem|EasterEggItem"
        Me.Platform2.Location = New System.Drawing.Point(517, 12)
        Me.Platform2.Name = "Platform2"
        Me.Platform2.Size = New System.Drawing.Size(68, 184)
        Me.Platform2.TabIndex = 3
        '
        'Platform1
        '
        Me.Platform1.Location = New System.Drawing.Point(12, 293)
        Me.Platform1.Maximum = 50
        Me.Platform1.Name = "Platform1"
        Me.Platform1.Size = New System.Drawing.Size(243, 45)
        Me.Platform1.TabIndex = 5
        '
        'Platform3
        '
        Me.Platform3.Location = New System.Drawing.Point(545, 293)
        Me.Platform3.Maximum = 50
        Me.Platform3.Name = "Platform3"
        Me.Platform3.Size = New System.Drawing.Size(243, 45)
        Me.Platform3.TabIndex = 6
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(738, 12)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(50, 19)
        Me.CheckBox1.TabIndex = 13
        Me.CheckBox1.Text = My.Resources.Strings.FlagLabel
        Me.CheckBox1.Tag = "FlagLabel"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'Tutorial
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.Platform3)
        Me.Controls.Add(Me.Platform1)
        Me.Controls.Add(Me.Platform2)
        Me.Controls.Add(Me.Wall)
        Me.Controls.Add(Me.Floor)
        Me.Controls.Add(Me.Player)
        Me.Name = "Tutorial"
        Me.Text = "Tutorial"
        CType(Me.Platform1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Platform3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Player As Button
    Friend WithEvents Floor As Button
    Friend WithEvents Wall As Button
    Friend WithEvents Platform2 As CheckedListBox
    Friend WithEvents Platform1 As TrackBar
    Friend WithEvents Platform3 As TrackBar
    Friend WithEvents CheckBox1 As CheckBox
End Class
