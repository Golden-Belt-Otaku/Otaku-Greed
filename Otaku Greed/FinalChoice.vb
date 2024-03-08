Public Class FinalChoice
    Friend finalPlayers As Integer = 1
    Dim count As Integer = 0

    Private Sub FinalChoice_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer players
        Player1.Text = Questions7and8PlayerScreen.Player1.Text
        Player2.Text = Questions7and8PlayerScreen.Player2.Text
        Player3.Text = Questions7and8PlayerScreen.Player3.Text
        Player4.Text = Questions7and8PlayerScreen.Player4.Text
        Player5.Text = Questions7and8PlayerScreen.Player5.Text

        'play background music
        My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.BackgroundLoop)

        If Player2.Text <> "" Then
            finalPlayers += 1
        End If

        If Player3.Text <> "" Then
            finalPlayers += 1
        End If

        If Player4.Text <> "" Then
            finalPlayers += 1
        End If

        If Player5.Text <> "" Then
            finalPlayers += 1
        End If
    End Sub

    Private Sub PlayOn_Click(sender As Object, e As EventArgs) Handles PlayOn.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                'check if players is showen
                If Player2.Text <> "" Then
                    Dim player2Result As DialogResult = MessageBox.Show("Did " + Player2.Text + " decided to Played on?", "Player 2 Choice", MessageBoxButtons.YesNo)

                    If player2Result = DialogResult.No Then
                        finalPlayers -= 1

                        'turn Player2 Into red
                        Player2.BackColor = Color.Red
                        Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor
                        Player2.ForeColor = Color.White
                        Questions7and8PlayerScreen.Player2.ForeColor = Player2.ForeColor
                    Else
                        'turn Player2 Into Green
                        Player2.BackColor = Color.Green
                        Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor
                        Player2.ForeColor = Color.White
                        Questions7and8PlayerScreen.Player2.ForeColor = Player2.ForeColor
                    End If
                End If

                If Player3.Text <> "" Then
                    Dim player3Result As DialogResult = MessageBox.Show("Did " + Player3.Text + " decided to Played on?", "Player 3 Choice", MessageBoxButtons.YesNo)

                    If player3Result = DialogResult.No Then
                        finalPlayers -= 1

                        'turn Player3 Into red
                        Player3.BackColor = Color.Red
                        Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor
                        Player3.ForeColor = Color.White
                        Questions7and8PlayerScreen.Player3.ForeColor = Player3.ForeColor
                    Else
                        'turn Player3 Into Green
                        Player3.BackColor = Color.Green
                        Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor
                        Player3.ForeColor = Color.White
                        Questions7and8PlayerScreen.Player3.ForeColor = Player3.ForeColor
                    End If
                End If

                If Player4.Text <> "" Then
                    Dim player4Result As DialogResult = MessageBox.Show("Did " + Player4.Text + " decided to Played on?", "Player 4 Choice", MessageBoxButtons.YesNo)

                    If player4Result = DialogResult.No Then
                        finalPlayers -= 1

                        'turn Player4 Into red
                        Player4.BackColor = Color.Red
                        Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor
                        Player4.ForeColor = Color.White
                        Questions7and8PlayerScreen.Player4.ForeColor = Player4.ForeColor
                    Else
                        'turn Player4 Into Green
                        Player4.BackColor = Color.Green
                        Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor
                        Player4.ForeColor = Color.White
                        Questions7and8PlayerScreen.Player4.ForeColor = Player4.ForeColor
                    End If
                End If

                If Player5.Text <> "" Then
                    Dim player5Result As DialogResult = MessageBox.Show("Did " + Player5.Text + " decided to Played on?", "Player 5 Choice", MessageBoxButtons.YesNo)

                    If player5Result = DialogResult.No Then
                        finalPlayers -= 1

                        'turn Player5 Into red
                        Player5.BackColor = Color.Red
                        Questions7and8PlayerScreen.Player5.BackColor = Player5.BackColor
                        Player5.ForeColor = Color.White
                        Questions7and8PlayerScreen.Player5.ForeColor = Player5.ForeColor
                    Else
                        'turn Player5 Into Green
                        Player5.BackColor = Color.Green
                        Questions7and8PlayerScreen.Player5.BackColor = Player5.BackColor
                        Player5.ForeColor = Color.White
                        Questions7and8PlayerScreen.Player5.ForeColor = Player5.ForeColor
                    End If
                End If

                'check Player 1 wants to play
                Dim player1Result As DialogResult = MessageBox.Show("Did " + Player1.Text + " decided to Played on?", "Player 1 Choice", MessageBoxButtons.YesNo)

                If player1Result = DialogResult.No Then
                    finalPlayers -= 1

                    'turn Player1 Into red
                    Player1.BackColor = Color.Red
                    Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor
                    Player1.ForeColor = Color.White
                    Questions7and8PlayerScreen.Player1.ForeColor = Player1.ForeColor
                Else
                    'turn Player1 Into Green
                    Player1.BackColor = Color.Green
                    Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor
                    Player1.ForeColor = Color.White
                    Questions7and8PlayerScreen.Player1.ForeColor = Player1.ForeColor
                End If
            Case 2
                If finalPlayers = 0 Then
                    'end the game
                    End
                Else
                    'play tense music
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(My.Resources.Final_Choice, AudioPlayMode.Background)

                    'script
                    Script.Text = "Please go to Jackpot Hill as we continue the game." & Environment.NewLine & "Now, we know who is playing for what everyone is playing for a $100 Crunchyroll Gift Card." & Environment.NewLine & "The time limit for the question is 30 seconds for thinking" & Environment.NewLine & "and 10 seconds to give the 4 answers (which only one of you will do that part)." & Environment.NewLine & "The clock starts when I finish reading the last answer or after Freebie usage." & Environment.NewLine & "You can work together, but once the four answers are in," & Environment.NewLine & "they are locked. Here is your ¥2,000,000 question."
                End If
            Case 3
                'show question8
                Question8.Show()

                'hide
                Hide()
        End Select
    End Sub
End Class