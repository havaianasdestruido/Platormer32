<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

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
        Me.SuspendLayout()
        '
        'Player
        '
        Me.Player.Location = New System.Drawing.Point(12, 12)
        Me.Player.Name = "Player"
        Me.Player.Size = New System.Drawing.Size(75, 69)
        Me.Player.TabIndex = 0
        Me.Player.Text = "Player"
        Me.Player.UseVisualStyleBackColor = True
        '
        'Floor
        '
        Me.Floor.Location = New System.Drawing.Point(13, 415)
        Me.Floor.Name = "Floor"
        Me.Floor.Size = New System.Drawing.Size(775, 23)
        Me.Floor.TabIndex = 1
        Me.Floor.Text = "Chão"
        Me.Floor.UseVisualStyleBackColor = True
        '
        'Wall
        '
        Me.Wall.Location = New System.Drawing.Point(363, 240)
        Me.Wall.Name = "Wall"
        Me.Wall.Size = New System.Drawing.Size(75, 169)
        Me.Wall.TabIndex = 2
        Me.Wall.Text = "Parede"
        Me.Wall.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Wall)
        Me.Controls.Add(Me.Floor)
        Me.Controls.Add(Me.Player)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Player As Button
    Friend WithEvents Floor As Button
    Friend WithEvents Wall As Button
End Class
