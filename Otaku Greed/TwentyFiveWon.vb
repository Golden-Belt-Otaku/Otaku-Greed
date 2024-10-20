Public Class TwentyFiveWon
    Dim count As Integer = 0

    Private Sub TwentyFiveWon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        Script.Text = "All right we are going on to the ¥50,000 question." & Environment.NewLine & "Since the ¥25,000 question was answer by the number 5 player," & Environment.NewLine & "the ¥50,000 question will be answered by player that" & Environment.NewLine & "selected number 4 in the Right to Stay Game" & Environment.NewLine & "which is" + Player4.Text + "." & Environment.NewLine & Player4.Text + " welcome to greed. Now, if I give you ¥2,000,000," & Environment.NewLine & "what would you spend it on?"

        'hide EndGame and PlayOn Buttons
        EndGame.Visible = False
        PlayOn.Visible = False

        'show Question2 Button
        MasterButton.Visible = True
    End Sub

    Private Sub MasterButtonShow_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Script.Text = "Okay. Here is your ¥50,000 question."
            Case 2
                'open question2
                Question2.Show()
        End Select
    End Sub
End Class