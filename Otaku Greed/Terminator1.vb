Public Class Terminator1
    Dim count As Integer = 0
    Friend players As Integer = 5
    Friend selector As Integer = 0

    Private Sub Terminator1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer players
        Player1.Text = Questions5and6PlayerScreen.Player1.Text
        Player2.Text = Questions5and6PlayerScreen.Player2.Text
        Player3.Text = Questions5and6PlayerScreen.Player3.Text
        Player4.Text = Questions5and6PlayerScreen.Player4.Text
        Player5.Text = Questions5and6PlayerScreen.Player5.Text

        'play Terminator Selection cue
        My.Computer.Audio.Play(My.Resources.Terminator_Cue, AudioPlayMode.WaitToComplete)

        'perform random selection
        Dim TerminatorChallenger As New Random
        selector = TerminatorChallenger.Next(1, 6)

        'change background of selected player
        Select Case selector
            Case 1
                Player1.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player1.BackColor = Player1.BackColor

                'play Terminator Theme cue
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'script change
                Script.Text = Player1.Text + ", the Terminator has chosen you." & Environment.NewLine & "Now, here's the question, do you want to call someone" & Environment.NewLine & "out for ¥10,000 win or loose."
            Case 2
                Player2.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player2.BackColor = Player2.BackColor

                'play Terminator Theme cue
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'script change
                Script.Text = Player2.Text + ", the Terminator has chosen you." & Environment.NewLine & "Now, here's the question, do you want to call someone" & Environment.NewLine & "out for ¥10,000 win or loose."
            Case 3
                Player3.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player3.BackColor = Player3.BackColor

                'play Terminator Theme cue
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'script change
                Script.Text = Player3.Text + ", the Terminator has chosen you." & Environment.NewLine & "Now, here's the question, do you want to call someone" & Environment.NewLine & "out for ¥10,000 win or loose."
            Case 4
                Player4.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player4.BackColor = Player4.BackColor

                'play Terminator Theme cue
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'script change
                Script.Text = Player4.Text + ", the Terminator has chosen you." & Environment.NewLine & "Now, here's the question, do you want to call someone" & Environment.NewLine & "out for ¥10,000 win or loose."
            Case 5
                Player5.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player5.BackColor = Player5.BackColor

                'play Terminator Theme cue
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'script change
                Script.Text = Player5.Text + ", the Terminator has chosen you." & Environment.NewLine & "Now, here's the question, do you want to call someone" & Environment.NewLine & "out for ¥10,000 win or loose."
        End Select
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        'add one to count
        count += 1

        'select case the count
        Select Case count
            Case 1
                'set count to second to last number
                count = 3

                'set script
                Script.Text = "Okay. We'll keep it as is. Everyone is going for ¥40,000 for their scores." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."

                'set button to question 5
                MasterButton.Text = "Question 5"
            Case 2
                'set script
                Script.Text = "Now, here is how this works." & Environment.NewLine & "I'm going to ask a non-otaku related question" & Environment.NewLine & "that only has two choices. One of which is the correct answer." & Environment.NewLine & "If you know the answer at anytime, buzz in;" & Environment.NewLine & "however, if I did not finish the question," & Environment.NewLine & "you must give me the answer that is on the card." & Environment.NewLine & "The winner will take the loser share" & Environment.NewLine & "of the pot and played for ¥80,000." & Environment.NewLine & "The loser will lose the safety net and will be out of the game."

                'disable Master button
                MasterButton.Enabled = False
            Case 4
                'question 5
                Question5.Show()

                'hide
                Hide()
        End Select
    End Sub

    Private Sub Player1_Click(sender As Object, e As EventArgs) Handles Player1.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Player1.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player1.BackColor = Player1.BackColor

                'script detail
                Script.Text = "Okay, please let me give you the buzz controlers that you will be using in this question."

                'button Rules
                MasterButton.Text = "Rules"
            Case 3
                'take one from players
                players -= 1

                If Player2.BackColor = Color.Orange Then
                    'reset player2 backcolor
                    Player2.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player2.BackColor = Player2.BackColor

                    'transfer player2 text to player 1
                    Player1.Text = Player2.Text
                    Questions5and6PlayerScreen.Player1.Text = Player1.Text

                    'hide Player2
                    Player2.Text = ""
                    Questions5and6PlayerScreen.Player2.Text = Player2.Text
                ElseIf Player3.BackColor = Color.Orange Then
                    'reset player3 backcolor
                    Player3.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player3.BackColor = Player3.BackColor

                    'transfer player3 text to player 1
                    Player1.Text = Player3.Text
                    Questions5and6PlayerScreen.Player1.Text = Player1.Text

                    'hide Player3
                    Player3.Text = ""
                    Questions5and6PlayerScreen.Player3.Text = Player3.Text
                ElseIf Player4.BackColor = Color.Orange Then
                    'reset player4 backcolor
                    Player4.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player4.BackColor = Player4.BackColor

                    'transfer player4 text to player 1
                    Player1.Text = Player4.Text
                    Questions5and6PlayerScreen.Player1.Text = Player1.Text

                    'hide Player4
                    Player4.Text = ""
                    Questions5and6PlayerScreen.Player4.Text = Player4.Text
                Else
                    'reset player5 backcolor
                    Player5.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player2.BackColor = Player5.BackColor

                    'transfer player5 text to player 1
                    Player1.Text = Player5.Text
                    Questions5and6PlayerScreen.Player1.Text = Player1.Text

                    'hide Player5
                    Player5.Text = ""
                    Questions5and6PlayerScreen.Player5.Text = Player5.Text
                End If

                'reset player1 backcolor
                Player1.BackColor = DefaultBackColor
                Questions5and6PlayerScreen.Player1.BackColor = Player1.BackColor

                'stop terminator music and play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                'script
                Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player1.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."

                'set button to question 5 and enable it
                MasterButton.Text = "Question 5"
                MasterButton.Enabled = True
        End Select
    End Sub

    Private Sub Player2_Click(sender As Object, e As EventArgs) Handles Player2.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Player2.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player2.BackColor = Player2.BackColor

                'script detail
                Script.Text = "Okay, please let me give you the buzz controlers that you will be using in this question."

                'button Rules
                MasterButton.Text = "Rules"
            Case 3
                'take one from players
                players -= 1

                'hide Player2
                Player2.Text = ""
                Questions5and6PlayerScreen.Player2.Text = Player2.Text

                'reset player2 backcolor
                Player2.BackColor = DefaultBackColor
                Questions5and6PlayerScreen.Player2.BackColor = Player2.BackColor

                'stop terminator music and play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                If Player1.BackColor = Color.Orange Then
                    'reset player1 backcolor
                    Player1.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player1.BackColor = Player1.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player1.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                ElseIf Player3.BackColor = Color.Orange Then
                    'reset player3 backcolor
                    Player3.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player3.BackColor = Player3.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player3.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                ElseIf Player4.BackColor = Color.Orange Then
                    'reset player4 backcolor
                    Player4.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player4.BackColor = Player4.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player4.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                Else
                    'reset player5 backcolor
                    Player5.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player2.BackColor = Player5.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player5.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                End If

                'set button to question 5 and enable it
                MasterButton.Text = "Question 5"
                MasterButton.Enabled = True
        End Select
    End Sub

    Private Sub Player3_Click(sender As Object, e As EventArgs) Handles Player3.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Player3.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player3.BackColor = Player3.BackColor

                'script detail
                Script.Text = "Okay, please let me give you the buzz controlers that you will be using in this question."

                'button Rules
                MasterButton.Text = "Rules"
            Case 3
                'take one from players
                players -= 1

                'hide Player3
                Player3.Text = ""
                Questions5and6PlayerScreen.Player3.Text = Player3.Text

                'reset player1 backcolor
                Player3.BackColor = DefaultBackColor
                Questions5and6PlayerScreen.Player3.BackColor = Player3.BackColor

                'stop terminator music and play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                If Player1.BackColor = Color.Orange Then
                    'reset player1 backcolor
                    Player1.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player1.BackColor = Player1.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player1.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                ElseIf Player2.BackColor = Color.Orange Then
                    'reset player2 backcolor
                    Player2.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player2.BackColor = Player2.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player2.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                ElseIf Player4.BackColor = Color.Orange Then
                    'reset player4 backcolor
                    Player4.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player4.BackColor = Player4.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player4.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                Else
                    'reset player5 backcolor
                    Player5.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player2.BackColor = Player5.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player5.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                End If

                'set button to question 5 and enable it
                MasterButton.Text = "Question 5"
                MasterButton.Enabled = True
        End Select
    End Sub

    Private Sub Player4_Click(sender As Object, e As EventArgs) Handles Player4.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Player4.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player4.BackColor = Player4.BackColor

                'script detail
                Script.Text = "Okay, please let me give you the buzz controlers that you will be using in this question."

                'button Rules
                MasterButton.Text = "Rules"
            Case 3
                'take one from players
                players -= 1

                'hide Player4
                Player4.Text = ""
                Questions5and6PlayerScreen.Player4.Text = Player4.Text

                'reset player4 backcolor
                Player4.BackColor = DefaultBackColor
                Questions5and6PlayerScreen.Player4.BackColor = Player4.BackColor

                'stop terminator music and play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                If Player1.BackColor = Color.Orange Then
                    'reset player1 backcolor
                    Player1.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player1.BackColor = Player1.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player1.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                ElseIf Player2.BackColor = Color.Orange Then
                    'reset player2 backcolor
                    Player2.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player2.BackColor = Player2.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player2.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                ElseIf Player3.BackColor = Color.Orange Then
                    'reset player3 backcolor
                    Player3.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player3.BackColor = Player3.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player3.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                Else
                    'reset player5 backcolor
                    Player5.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player2.BackColor = Player5.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player5.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                End If

                'set button to question 5 and enable it
                MasterButton.Text = "Question 5"
                MasterButton.Enabled = True
        End Select
    End Sub

    Private Sub Player5_Click(sender As Object, e As EventArgs) Handles Player5.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Player5.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player5.BackColor = Player5.BackColor

                'script detail
                Script.Text = "Okay, please let me give you the buzz controlers that you will be using in this question."

                'button Rules
                MasterButton.Text = "Rules"
            Case 3
                'take one from players
                players -= 1

                'hide Player5
                Player5.Text = ""
                Questions5and6PlayerScreen.Player5.Text = Player5.Text

                'reset player5 backcolor
                Player5.BackColor = DefaultBackColor
                Questions5and6PlayerScreen.Player5.BackColor = Player5.BackColor

                'stop terminator music and play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                If Player1.BackColor = Color.Orange Then
                    'reset player1 backcolor
                    Player1.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player1.BackColor = Player1.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player1.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                ElseIf Player2.BackColor = Color.Orange Then
                    'reset player2 backcolor
                    Player2.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player2.BackColor = Player2.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player2.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                ElseIf Player3.BackColor = Color.Orange Then
                    'reset player3 backcolor
                    Player3.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player3.BackColor = Player3.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player3.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                Else
                    'reset player4 backcolor
                    Player4.BackColor = DefaultBackColor
                    Questions5and6PlayerScreen.Player4.BackColor = Player4.BackColor

                    'script
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Everyone is going for ¥40,000 for their scores" & Environment.NewLine & "expect for" + Player4.Text + "who is playing for ¥80,000. Now" + Player1.Text + ", since there are four players, you will need to help fill in the answers." & Environment.NewLine & "For the ¥200,000 question, you have 120 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥200,000 question."
                End If

                'set button to question 5 and enable it
                MasterButton.Text = "Question 5"
                MasterButton.Enabled = True
        End Select
    End Sub
End Class