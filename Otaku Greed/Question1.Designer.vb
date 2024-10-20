<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Question1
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
        Me.components = New System.ComponentModel.Container()
        Me.Clock = New System.Windows.Forms.Label()
        Me.Money = New System.Windows.Forms.Label()
        Me.MasterButton = New System.Windows.Forms.Button()
        Me.QuestionText1 = New System.Windows.Forms.Label()
        Me.QuestionText2 = New System.Windows.Forms.Label()
        Me.QuestionText3 = New System.Windows.Forms.Label()
        Me.Choice1 = New System.Windows.Forms.CheckBox()
        Me.Choice2 = New System.Windows.Forms.CheckBox()
        Me.Choice3 = New System.Windows.Forms.CheckBox()
        Me.Choice4 = New System.Windows.Forms.CheckBox()
        Me.QuestionClock = New System.Windows.Forms.Timer(Me.components)
        Me.Accept = New System.Windows.Forms.Button()
        Me.Reject = New System.Windows.Forms.Button()
        Me.Player1 = New System.Windows.Forms.Label()
        Me.Player5 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Clock
        '
        Me.Clock.AutoSize = True
        Me.Clock.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Clock.Location = New System.Drawing.Point(49, 86)
        Me.Clock.Name = "Clock"
        Me.Clock.Size = New System.Drawing.Size(64, 46)
        Me.Clock.TabIndex = 0
        Me.Clock.Text = "30"
        '
        'Money
        '
        Me.Money.AutoSize = True
        Me.Money.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money.Location = New System.Drawing.Point(248, 86)
        Me.Money.Name = "Money"
        Me.Money.Size = New System.Drawing.Size(163, 46)
        Me.Money.TabIndex = 21
        Me.Money.Text = "¥25,000"
        '
        'MasterButton
        '
        Me.MasterButton.Location = New System.Drawing.Point(853, 462)
        Me.MasterButton.Name = "MasterButton"
        Me.MasterButton.Size = New System.Drawing.Size(134, 23)
        Me.MasterButton.TabIndex = 22
        Me.MasterButton.Text = "Show Question"
        Me.MasterButton.UseVisualStyleBackColor = True
        '
        'QuestionText1
        '
        Me.QuestionText1.AutoSize = True
        Me.QuestionText1.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuestionText1.Location = New System.Drawing.Point(54, 144)
        Me.QuestionText1.Name = "QuestionText1"
        Me.QuestionText1.Size = New System.Drawing.Size(243, 39)
        Me.QuestionText1.TabIndex = 23
        Me.QuestionText1.Text = "QuestionText1"
        Me.QuestionText1.Visible = False
        '
        'QuestionText2
        '
        Me.QuestionText2.AutoSize = True
        Me.QuestionText2.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuestionText2.Location = New System.Drawing.Point(54, 183)
        Me.QuestionText2.Name = "QuestionText2"
        Me.QuestionText2.Size = New System.Drawing.Size(243, 39)
        Me.QuestionText2.TabIndex = 24
        Me.QuestionText2.Text = "QuestionText2"
        Me.QuestionText2.Visible = False
        '
        'QuestionText3
        '
        Me.QuestionText3.AutoSize = True
        Me.QuestionText3.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuestionText3.Location = New System.Drawing.Point(54, 222)
        Me.QuestionText3.Name = "QuestionText3"
        Me.QuestionText3.Size = New System.Drawing.Size(243, 39)
        Me.QuestionText3.TabIndex = 25
        Me.QuestionText3.Text = "QuestionText3"
        Me.QuestionText3.Visible = False
        '
        'Choice1
        '
        Me.Choice1.AutoSize = True
        Me.Choice1.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Choice1.Location = New System.Drawing.Point(61, 292)
        Me.Choice1.Name = "Choice1"
        Me.Choice1.Size = New System.Drawing.Size(163, 43)
        Me.Choice1.TabIndex = 26
        Me.Choice1.Text = "Choice1"
        Me.Choice1.UseVisualStyleBackColor = True
        Me.Choice1.Visible = False
        '
        'Choice2
        '
        Me.Choice2.AutoSize = True
        Me.Choice2.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Choice2.Location = New System.Drawing.Point(557, 292)
        Me.Choice2.Name = "Choice2"
        Me.Choice2.Size = New System.Drawing.Size(163, 43)
        Me.Choice2.TabIndex = 27
        Me.Choice2.Text = "Choice2"
        Me.Choice2.UseVisualStyleBackColor = True
        Me.Choice2.Visible = False
        '
        'Choice3
        '
        Me.Choice3.AutoSize = True
        Me.Choice3.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Choice3.Location = New System.Drawing.Point(61, 374)
        Me.Choice3.Name = "Choice3"
        Me.Choice3.Size = New System.Drawing.Size(163, 43)
        Me.Choice3.TabIndex = 28
        Me.Choice3.Text = "Choice3"
        Me.Choice3.UseVisualStyleBackColor = True
        Me.Choice3.Visible = False
        '
        'Choice4
        '
        Me.Choice4.AutoSize = True
        Me.Choice4.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Choice4.Location = New System.Drawing.Point(557, 374)
        Me.Choice4.Name = "Choice4"
        Me.Choice4.Size = New System.Drawing.Size(163, 43)
        Me.Choice4.TabIndex = 29
        Me.Choice4.Text = "Choice4"
        Me.Choice4.UseVisualStyleBackColor = True
        Me.Choice4.Visible = False
        '
        'QuestionClock
        '
        Me.QuestionClock.Interval = 1000
        '
        'Accept
        '
        Me.Accept.Location = New System.Drawing.Point(221, 462)
        Me.Accept.Name = "Accept"
        Me.Accept.Size = New System.Drawing.Size(75, 23)
        Me.Accept.TabIndex = 30
        Me.Accept.Text = "Accept"
        Me.Accept.UseVisualStyleBackColor = True
        '
        'Reject
        '
        Me.Reject.Location = New System.Drawing.Point(489, 462)
        Me.Reject.Name = "Reject"
        Me.Reject.Size = New System.Drawing.Size(75, 23)
        Me.Reject.TabIndex = 31
        Me.Reject.Text = "Reject"
        Me.Reject.UseVisualStyleBackColor = True
        '
        'Player1
        '
        Me.Player1.AutoSize = True
        Me.Player1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player1.Location = New System.Drawing.Point(459, 25)
        Me.Player1.Name = "Player1"
        Me.Player1.Size = New System.Drawing.Size(94, 29)
        Me.Player1.TabIndex = 18
        Me.Player1.Text = "Player1"
        '
        'Player5
        '
        Me.Player5.AutoSize = True
        Me.Player5.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player5.Location = New System.Drawing.Point(125, 25)
        Me.Player5.Name = "Player5"
        Me.Player5.Size = New System.Drawing.Size(94, 29)
        Me.Player5.TabIndex = 16
        Me.Player5.Text = "Player5"
        '
        'Question1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1068, 537)
        Me.Controls.Add(Me.Reject)
        Me.Controls.Add(Me.Accept)
        Me.Controls.Add(Me.Choice4)
        Me.Controls.Add(Me.Choice3)
        Me.Controls.Add(Me.Choice2)
        Me.Controls.Add(Me.Choice1)
        Me.Controls.Add(Me.QuestionText3)
        Me.Controls.Add(Me.QuestionText2)
        Me.Controls.Add(Me.QuestionText1)
        Me.Controls.Add(Me.MasterButton)
        Me.Controls.Add(Me.Money)
        Me.Controls.Add(Me.Player1)
        Me.Controls.Add(Me.Player5)
        Me.Controls.Add(Me.Clock)
        Me.Name = "Question1"
        Me.Text = "Question 1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Clock As Label
    Friend WithEvents Money As Label
    Friend WithEvents MasterButton As Button
    Friend WithEvents QuestionText1 As Label
    Friend WithEvents QuestionText2 As Label
    Friend WithEvents QuestionText3 As Label
    Friend WithEvents Choice1 As CheckBox
    Friend WithEvents Choice2 As CheckBox
    Friend WithEvents Choice3 As CheckBox
    Friend WithEvents Choice4 As CheckBox
    Friend WithEvents QuestionClock As Timer
    Friend WithEvents Accept As Button
    Friend WithEvents Reject As Button
    Friend WithEvents Player1 As Label
    Friend WithEvents Player5 As Label
End Class
