Public Class Terminator3
    Dim count As Integer = 0
    Dim players As Integer
    Dim selector As Integer = 0

    Private Sub Terminator3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer players
        Player1.Text = Questions7and8PlayerScreen.Player1.Text
        Player2.Text = Questions7and8PlayerScreen.Player2.Text
        Player3.Text = Questions7and8PlayerScreen.Player3.Text
        Player4.Text = Questions7and8PlayerScreen.Player4.Text
        Player5.Text = Questions7and8PlayerScreen.Player5.Text

        'transfer players data
        players = Terminator2.players

        'terminator randomizer
        terminatorRandomizer()

        'terminator chosen
        terminatorchosen()
    End Sub
    Sub terminatorRandomizer()
        If players = 5 Then
            'play Terminator Selection cue
            My.Computer.Audio.Play(My.Resources.Terminator_Cue, AudioPlayMode.WaitToComplete)

            'perform random selection
            Dim TerminatorChallenger As New Random
            selector = TerminatorChallenger.Next(1, 6)
        Else
            Do While (Player2.Text = "" Or Player3.Text = "" Or Player4.Text = "" Or Player5.Text = "")
                'play Terminator Selection cue
                My.Computer.Audio.Play(My.Resources.Terminator_Cue, AudioPlayMode.WaitToComplete)

                'perform random selection
                Dim TerminatorChallenger As New Random
                selector = TerminatorChallenger.Next(1, 6)

                'check if player has text
                Select Case selector
                    Case 1
                        Exit Do
                    Case 2
                        If Player2.Text <> "" Then
                            Exit Do
                        End If
                    Case 3
                        If Player3.Text <> "" Then
                            Exit Do
                        End If
                    Case 4
                        If Player4.Text <> "" Then
                            Exit Do
                        End If
                    Case 5
                        If Player5.Text <> "" Then
                            Exit Do
                        End If
                End Select
            Loop
        End If
    End Sub

    Sub terminatorchosen()
        'change background of selected player
        Select Case selector
            Case 1
                Player1.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player1.BackColor = Player1.BackColor

                'play Terminator Theme cue
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'script change
                If selector = Terminator1.selector And players < 5 Then
                    Script.Text = Player1.Text + ", the Terminator has chosen you again." & Environment.NewLine & "Now, you can get one bonus, but do you still want to call someone" & Environment.NewLine & "out? That player will get ¥10,000 win or loose."
                Else
                    Script.Text = Player1.Text + ", the Terminator has chosen you." & Environment.NewLine & "Now, here's the question, do you want to call someone" & Environment.NewLine & "out for ¥10,000 win or loose."
                End If
            Case 2
                Player2.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player2.BackColor = Player2.BackColor

                'play Terminator Theme cue
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'script change
                If selector = Terminator1.selector And players < 5 Then
                    Script.Text = Player2.Text + ", the Terminator has chosen you again." & Environment.NewLine & "Now, you can get one bonus, but do you still want to call someone" & Environment.NewLine & "out? That player will get ¥10,000 win or loose."
                Else
                    Script.Text = Player2.Text + ", the Terminator has chosen you." & Environment.NewLine & "Now, here's the question, do you want to call someone" & Environment.NewLine & "out for ¥10,000 win or loose."
                End If
            Case 3
                Player3.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player3.BackColor = Player3.BackColor

                'play Terminator Theme cue
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'script change
                If selector = Terminator1.selector And players < 5 Then
                    Script.Text = Player3.Text + ", the Terminator has chosen you again." & Environment.NewLine & "Now, you can get one bonus, but do you still want to call someone" & Environment.NewLine & "out? That player will get ¥10,000 win or loose."
                Else
                    Script.Text = Player3.Text + ", the Terminator has chosen you." & Environment.NewLine & "Now, here's the question, do you want to call someone" & Environment.NewLine & "out for ¥10,000 win or loose."
                End If
            Case 4
                Player4.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player4.BackColor = Player4.BackColor

                'play Terminator Theme cue
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'script change
                If selector = Terminator1.selector And players < 5 Then
                    Script.Text = Player4.Text + ", the Terminator has chosen you again." & Environment.NewLine & "Now, you can get one bonus, but do you still want to call someone" & Environment.NewLine & "out? That player will get ¥10,000 win or loose."
                Else
                    Script.Text = Player4.Text + ", the Terminator has chosen you." & Environment.NewLine & "Now, here's the question, do you want to call someone" & Environment.NewLine & "out for ¥10,000 win or loose."
                End If
            Case 5
                Player5.BackColor = Color.Orange
                Questions5and6PlayerScreen.Player5.BackColor = Player5.BackColor

                'play Terminator Theme cue
                My.Computer.Audio.Play(My.Resources.Terminator_Theme, AudioPlayMode.Background)

                'script change
                If selector = Terminator1.selector And players < 5 Then
                    Script.Text = Player5.Text + ", the Terminator has chosen you again." & Environment.NewLine & "Now, you can get one bonus, but do you still want to call someone" & Environment.NewLine & "out? That player will get ¥10,000 win or loose."
                Else
                    Script.Text = Player5.Text + ", the Terminator has chosen you." & Environment.NewLine & "Now, here's the question, do you want to call someone" & Environment.NewLine & "out for ¥10,000 win or loose."
                End If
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
                Script.Text = "Okay. We'll keep it as is. For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."

                'set button to Question 7
                MasterButton.Text = "Question 7"
            Case 2
                'set script
                Script.Text = "Now, here is how this works." & Environment.NewLine & "I'm going to ask an otaku related question" & Environment.NewLine & "that only has two choices. One of which is the correct answer." & Environment.NewLine & "If you know the answer at anytime, buzz in;" & Environment.NewLine & "however, if I did not finish the question," & Environment.NewLine & "you must give me the answer that is on the card." & Environment.NewLine & "The winner may take the loser share" & Environment.NewLine & "of the pot and played for ¥400,000 (¥600,000) [¥800,000]." & Environment.NewLine & "The loser may fall to the safety net and may be out of the game."

                'disable Master button
                MasterButton.Enabled = False
            Case 4
                'Question 7
                Question7.Show()

                'close terminators
                Terminator1.Close()
                Terminator2.Close()
                Close()
        End Select
    End Sub

    Private Sub Player1_Click(sender As Object, e As EventArgs) Handles Player1.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Player1.BackColor = Color.Orange
                Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor

                'script detail
                Script.Text = "Okay, please let me give you the buzz controlers that you may be using in this question."

                'button Rules
                MasterButton.Text = "Rules"
            Case 3
                'take one from players
                players -= 1

                If Player2.BackColor = Color.Orange Then
                    'reset player2 backcolor
                    Player2.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor

                    'transfer player2 text to player 1
                    Player1.Text = Player2.Text
                    Questions7and8PlayerScreen.Player1.Text = Player1.Text

                    'hide Player2
                    Player2.Text = ""
                    Questions7and8PlayerScreen.Player2.Text = Player2.Text
                ElseIf Player3.BackColor = Color.Orange Then
                    'reset player3 backcolor
                    Player3.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor

                    'transfer player3 text to player 1
                    Player1.Text = Player3.Text
                    Questions7and8PlayerScreen.Player1.Text = Player1.Text

                    'hide Player3
                    Player3.Text = ""
                    Questions7and8PlayerScreen.Player3.Text = Player3.Text
                ElseIf Player4.BackColor = Color.Orange Then
                    'reset player4 backcolor
                    Player4.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor

                    'transfer player4 text to player 1
                    Player1.Text = Player4.Text
                    Questions7and8PlayerScreen.Player1.Text = Player1.Text

                    'hide Player4
                    Player4.Text = ""
                    Questions7and8PlayerScreen.Player4.Text = Player4.Text
                Else
                    'reset player5 backcolor
                    Player5.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor

                    'transfer player5 text to player 1
                    Player1.Text = Player5.Text
                    Questions7and8PlayerScreen.Player1.Text = Player1.Text

                    'hide Player5
                    Player5.Text = ""
                    Questions7and8PlayerScreen.Player5.Text = Player5.Text
                End If

                'reset player1 backcolor
                Player1.BackColor = DefaultBackColor
                Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor

                'stop terminator music and play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                'script
                If players = 4 Then
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                Else
                    Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                End If

                'set button to Question 7 and enable it
                MasterButton.Text = "Question 7"
                MasterButton.Enabled = True
        End Select
    End Sub

    Private Sub Player2_Click(sender As Object, e As EventArgs) Handles Player2.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Player2.BackColor = Color.Orange
                Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor

                'script detail
                Script.Text = "Okay, please let me give you the buzz controlers that you may be using in this question."

                'button Rules
                MasterButton.Text = "Rules"
            Case 3
                'take one from players
                players -= 1

                'hide Player2
                Player2.Text = ""
                Questions7and8PlayerScreen.Player2.Text = Player2.Text

                'reset player2 backcolor
                Player2.BackColor = DefaultBackColor
                Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor

                'stop terminator music and play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                If Player1.BackColor = Color.Orange Then
                    'reset player1 backcolor
                    Player1.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                ElseIf Player3.BackColor = Color.Orange Then
                    'reset player3 backcolor
                    Player3.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                ElseIf Player4.BackColor = Color.Orange Then
                    'reset player4 backcolor
                    Player4.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                Else
                    'reset player5 backcolor
                    Player5.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                End If

                'set button to Question 7 and enable it
                MasterButton.Text = "Question 7"
                MasterButton.Enabled = True
        End Select
    End Sub

    Private Sub Player3_Click(sender As Object, e As EventArgs) Handles Player3.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Player3.BackColor = Color.Orange
                Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor

                'script detail
                Script.Text = "Okay, please let me give you the buzz controlers that you may be using in this question."

                'button Rules
                MasterButton.Text = "Rules"
            Case 3
                'take one from players
                players -= 1

                'hide Player3
                Player3.Text = ""
                Questions7and8PlayerScreen.Player3.Text = Player3.Text

                'reset player1 backcolor
                Player3.BackColor = DefaultBackColor
                Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor

                'stop terminator music and play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                If Player1.BackColor = Color.Orange Then
                    'reset player1 backcolor
                    Player1.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                ElseIf Player2.BackColor = Color.Orange Then
                    'reset player2 backcolor
                    Player2.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                ElseIf Player4.BackColor = Color.Orange Then
                    'reset player4 backcolor
                    Player4.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                Else
                    'reset player5 backcolor
                    Player5.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                End If

                'set button to Question 7 and enable it
                MasterButton.Text = "Question 7"
                MasterButton.Enabled = True
        End Select
    End Sub

    Private Sub Player4_Click(sender As Object, e As EventArgs) Handles Player4.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Player4.BackColor = Color.Orange
                Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor

                'script detail
                Script.Text = "Okay, please let me give you the buzz controlers that you may be using in this question."

                'button Rules
                MasterButton.Text = "Rules"
            Case 3
                'take one from players
                players -= 1

                'hide Player4
                Player4.Text = ""
                Questions7and8PlayerScreen.Player4.Text = Player4.Text

                'reset player4 backcolor
                Player4.BackColor = DefaultBackColor
                Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor

                'stop terminator music and play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                If Player1.BackColor = Color.Orange Then
                    'reset player1 backcolor
                    Player1.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                ElseIf Player2.BackColor = Color.Orange Then
                    'reset player2 backcolor
                    Player2.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                ElseIf Player3.BackColor = Color.Orange Then
                    'reset player3 backcolor
                    Player3.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                Else
                    'reset player5 backcolor
                    Player5.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                End If

                'set button to Question 7 and enable it
                MasterButton.Text = "Question 7"
                MasterButton.Enabled = True
        End Select
    End Sub

    Private Sub Player5_Click(sender As Object, e As EventArgs) Handles Player5.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                Player5.BackColor = Color.Orange
                Questions7and8PlayerScreen.Player5.BackColor = Player5.BackColor

                'script detail
                Script.Text = "Okay, please let me give you the buzz controlers that you may be using in this question."

                'button Rules
                MasterButton.Text = "Rules"
            Case 3
                'take one from players
                players -= 1

                'hide Player5
                Player5.Text = ""
                Questions7and8PlayerScreen.Player5.Text = Player5.Text

                'reset player5 backcolor
                Player5.BackColor = DefaultBackColor
                Questions7and8PlayerScreen.Player5.BackColor = Player5.BackColor

                'stop terminator music and play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                If Player1.BackColor = Color.Orange Then
                    'reset player1 backcolor
                    Player1.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                ElseIf Player2.BackColor = Color.Orange Then
                    'reset player2 backcolor
                    Player2.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                ElseIf Player3.BackColor = Color.Orange Then
                    'reset player3 backcolor
                    Player3.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                Else
                    'reset player4 backcolor
                    Player4.BackColor = DefaultBackColor
                    Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor

                    'script
                    If players = 4 Then
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    Else
                        Script.Text = "Wow, that was a good showdown." & Environment.NewLine & "For the ¥1,000,000 question, you have 240 seconds " & Environment.NewLine & "to give me your four answers." & Environment.NewLine & "Here is the ¥1,000,000 question."
                    End If
                End If

                'set button to question 7 and enable it
                MasterButton.Text = "Question 7"
                MasterButton.Enabled = True
        End Select
    End Sub
End Class