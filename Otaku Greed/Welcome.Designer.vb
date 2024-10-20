<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Welcome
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
        Me.EnterPlayers = New System.Windows.Forms.Button()
        Me.Quit = New System.Windows.Forms.Button()
        Me.EnterPlayersFile = New System.Windows.Forms.OpenFileDialog()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'EnterPlayers
        '
        Me.EnterPlayers.Location = New System.Drawing.Point(869, 87)
        Me.EnterPlayers.Name = "EnterPlayers"
        Me.EnterPlayers.Size = New System.Drawing.Size(315, 268)
        Me.EnterPlayers.TabIndex = 0
        Me.EnterPlayers.Text = "Enter Players"
        Me.EnterPlayers.UseVisualStyleBackColor = True
        '
        'Quit
        '
        Me.Quit.Location = New System.Drawing.Point(869, 361)
        Me.Quit.Name = "Quit"
        Me.Quit.Size = New System.Drawing.Size(315, 268)
        Me.Quit.TabIndex = 1
        Me.Quit.Text = "Quit"
        Me.Quit.UseVisualStyleBackColor = True
        '
        'EnterPlayersFile
        '
        Me.EnterPlayersFile.FileName = "Players"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Otaku_Greed.My.Resources.Resources.Otaku_Greed__Software_
        Me.PictureBox1.Location = New System.Drawing.Point(47, 60)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(711, 569)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'Welcome
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 681)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Quit)
        Me.Controls.Add(Me.EnterPlayers)
        Me.Name = "Welcome"
        Me.Text = "Welcome"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents EnterPlayers As Button
    Friend WithEvents Quit As Button
    Friend WithEvents EnterPlayersFile As OpenFileDialog
    Friend WithEvents PictureBox1 As PictureBox
End Class
