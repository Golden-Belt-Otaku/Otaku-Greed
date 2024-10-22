Public Class FirstSafeHaven
    Dim count As Integer = 0

    Private Sub FirstSafeHaven_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer Player info
        Player1.Text = FirstHalfPlayerScreen.Player1.Text
        Player2.Text = FirstHalfPlayerScreen.Player2.Text
        Player3.Text = FirstHalfPlayerScreen.Player3.Text
        Player4.Text = FirstHalfPlayerScreen.Player4.Text
        Player5.Text = FirstHalfPlayerScreen.Player5.Text

        'play background music
        My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.BackgroundLoop)

        'show Questions5and6PlayerScreen
        Questions5and6PlayerScreen.Show()
    End Sub
    Private Sub EndGame_Click(sender As Object, e As EventArgs) Handles EndGame.Click
        'PostScript
        End
    End Sub

    Private Sub PlayOn_Click(sender As Object, e As EventArgs) Handles PlayOn.Click
        'add one to count
        count += 1

        Select Case count
            Case 2
                'cue terminator sound
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'Show Terminator Rules
                Script.Text = "That's the sound of my friend, but for some of you, it might be your nightmare." & Environment.NewLine & "It's the sound of the Terminator. It gives one player" & Environment.NewLine & "a chance to eliminate another player and take his or her score. Once more," & Environment.NewLine & "the elimminated player's safety net will be reduced to ¥25,000." & Environment.NewLine & "The player can keep the team the way it is, but to sweeten the offer" & Environment.NewLine & "I'm going to offer the selected player ¥10,000, win or lose." & Environment.NewLine & "I'm going to activate the Terminator now."
        End Select

        'enable next
        btnNext.Enabled = True
        EndGame.Enabled = False
        PlayOn.Enabled = False
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                'show ¥200,000 topic to host
                Script.Text = "Up to now, you only need one answer for each question." & Environment.NewLine & "For the rest of your game, all questions will have four answers." & Environment.NewLine & "Now " + Player1.Text + ", you will need all of your teammates to get your four answers." & Environment.NewLine & "Now, the next question is for ¥200,000 which results in a $30 Crunchyroll Gift Card." & Environment.NewLine & "Before you decide if you want to play on," & Environment.NewLine & "I'll going to give you the topic for the ¥200,000 question." & Environment.NewLine & "It's ____________. Do you want to quit" & Environment.NewLine & "or do you feed the need for Otaku Greed?"

                'enable PlayOn and EndGame
                EndGame.Enabled = True
                PlayOn.Enabled = True

                'disable btnNext
                btnNext.Enabled = False
            Case 3
                'stop audio
                My.Computer.Audio.Stop()

                'start Terminator
                Terminator1.Show()

                'close the form
                Hide()
        End Select
    End Sub

End Class