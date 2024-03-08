Public Class FiftyWon
    Dim count As Integer = 0

    Private Sub FiftyWon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer Player info
        Player1.Text = FirstHalfPlayerScreen.Player1.Text
        Player2.Text = FirstHalfPlayerScreen.Player2.Text
        Player3.Text = FirstHalfPlayerScreen.Player3.Text
        Player4.Text = FirstHalfPlayerScreen.Player4.Text
        Player5.Text = FirstHalfPlayerScreen.Player5.Text

        'play background music
        My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.BackgroundLoop)
    End Sub

    Private Sub EndGame_Click(sender As Object, e As EventArgs) Handles EndGame.Click
        'PostScript
        End
    End Sub

    Private Sub PlayOn_Click(sender As Object, e As EventArgs) Handles PlayOn.Click
        'script
        Script.Text = "All right we are going on to the ¥75,000 question." & Environment.NewLine & "The ¥75,000 question will be answered by player that" & Environment.NewLine & "selected number 3 in the Right to Stay Game" & Environment.NewLine & "which is " + Player3.Text + "." & Environment.NewLine & Player3.Text + " welcome to greed. Now, if I give you ¥2,000,000," & Environment.NewLine & "what would you spend it on?"

        'hide EndGame and PlayOn Buttons
        EndGame.Visible = False
        PlayOn.Visible = False

        'show Question3 Button
        MasterButton.Visible = True
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Script.Text = "For the next two questions, you have 60 seconds to give me your answer." & Environment.NewLine & "The captin has the remainder of the time with a miminum of 30 seconds to accept or reject." & Environment.NewLine & "Okay. Here is your ¥75,000 question."
            Case 2
                'open question3
                Question3.Show()
        End Select
    End Sub
End Class