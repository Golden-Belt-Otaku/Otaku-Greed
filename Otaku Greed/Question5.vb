Public Class Question5
    Dim answers(4) As String
    Dim answerChoice(4) As String
    Dim seconds As Integer = 120
    Dim count As Integer = 0
    Dim answerCount As Integer = 0
    Friend freebieUsed As Integer = 0

    Private Sub Question5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer players
        Player1.Text = Questions5and6PlayerScreen.Player1.Text
        Player2.Text = Questions5and6PlayerScreen.Player2.Text
        Player3.Text = Questions5and6PlayerScreen.Player3.Text
        Player4.Text = Questions5and6PlayerScreen.Player4.Text
        Player5.Text = Questions5and6PlayerScreen.Player5.Text

        'play question 5 music
        My.Computer.Audio.Stop()
        My.Computer.Audio.Play(My.Resources.Questions_5_and_8_Think_Cue, AudioPlayMode.BackgroundLoop)

        'Load Data
        QuestionText1.Text = ""
        QuestionText2.Text = ""
        QuestionText3.Text = ""
        Choice1.Text = ""
        Choice2.Text = ""
        Choice3.Text = ""
        Choice4.Text = ""
        Choice5.Text = ""
        Choice6.Text = ""
        answers(0) = ""
        answers(1) = ""
        answers(2) = ""
        answers(3) = ""
        answerChoice(0) = ""
        answerChoice(1) = ""
        answerChoice(2) = ""
        answerChoice(3) = ""
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                'transfer data to Questions5and6PlayerScreen.QuestionText
                Questions5and6PlayerScreen.QuestionText1.Text = QuestionText1.Text
                Questions5and6PlayerScreen.QuestionText2.Text = QuestionText2.Text
                Questions5and6PlayerScreen.QuestionText3.Text = QuestionText3.Text

                'show question
                QuestionText1.Visible = True
                Questions5and6PlayerScreen.QuestionText1.Visible = True
                QuestionText2.Visible = True
                Questions5and6PlayerScreen.QuestionText2.Visible = True
                QuestionText3.Visible = True
                Questions5and6PlayerScreen.QuestionText3.Visible = True

                'Change to Show Choice 1 on MasterButton
                MasterButton.Text = "Show Choice 1"
            Case 2
                'transfer choice1 to Questions5and6PlayerScreen.Choice1
                Questions5and6PlayerScreen.Choice1.Text = Choice1.Text

                'show choice 1
                Choice1.Visible = True
                Questions5and6PlayerScreen.Choice1.Visible = True

                'Change to Show Choice 2 on MasterButton
                MasterButton.Text = "Show Choice 2"
            Case 3
                'transfer choice2 to Questions5and6PlayerScreen.Choice2
                Questions5and6PlayerScreen.Choice2.Text = Choice2.Text

                'show choice 2
                Choice2.Visible = True
                Questions5and6PlayerScreen.Choice2.Visible = True

                'Change to Show Choice 3 on MasterButton
                MasterButton.Text = "Show Choice 3"
            Case 4
                'transfer choice3 to Questions5and6PlayerScreen.Choice3
                Questions5and6PlayerScreen.Choice3.Text = Choice3.Text

                'show choice 3
                Choice3.Visible = True
                Questions5and6PlayerScreen.Choice3.Visible = True

                'Change to Show Choice 4 on MasterButton
                MasterButton.Text = "Show Choice 4"
            Case 5
                'transfer choice4 to Questions5and6PlayerScreen.Choice4
                Questions5and6PlayerScreen.Choice4.Text = Choice4.Text

                'show choice 4
                Choice4.Visible = True
                Questions5and6PlayerScreen.Choice4.Visible = True

                'Change to Show Choice 5 on MasterButton
                MasterButton.Text = "Show Choice 5"
            Case 6
                'transfer choice5 to Questions5and6PlayerScreen.Choice5
                Questions5and6PlayerScreen.Choice5.Text = Choice5.Text

                'show choice 5
                Choice5.Visible = True
                Questions5and6PlayerScreen.Choice5.Visible = True

                'Change to Show Choice 6 on MasterButton
                MasterButton.Text = "Show Choice 6"
            Case 7
                'transfer choice6 to Questions5and6PlayerScreen.Choice6
                Questions5and6PlayerScreen.Choice6.Text = Choice6.Text

                'show choice 6
                Choice6.Visible = True
                Questions5and6PlayerScreen.Choice6.Visible = True

                'enable Freebie
                btnFreebie.Enabled = True

                'Change to Start Clock on MasterButton
                MasterButton.Text = "Start Clock"
            Case 8
                'start QuestionClock
                QuestionClock.Start()

                'disable masterbutton
                MasterButton.Enabled = False

                'check if freebie is enabled
                If btnFreebie.Enabled = True Then
                    btnFreebie.Enabled = False
                End If

                'Change to Show First Correct Answer
                MasterButton.Text = "Show First Correct Answer"
            Case 9
                If answerChoice(0) = answers(0) Or answerChoice(0) = answers(1) Or answerChoice(0) = answers(2) Or answerChoice(0) = answers(3) Then
                    'perform correct
                    correct()

                    'Change to Show Second Correct Answer
                    MasterButton.Text = "Show Second Correct Answer"
                Else
                    'perform incorrect
                    incorrect()

                    'play background music
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                    'reveal Correct Answers
                    MasterButton.Text = "Show Correct Answers"

                    'bump count up to 12
                    count = 12
                End If
            Case 10
                If answerChoice(1) = answers(0) Or answerChoice(1) = answers(1) Or answerChoice(1) = answers(2) Or answerChoice(1) = answers(3) Then
                    'perform correct
                    correct()

                    'Change to Show Third Correct Answer
                    MasterButton.Text = "Show Third Correct Answer"
                Else
                    'perform incorrect
                    incorrect()

                    'play background music
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                    'reveal Correct Answers
                    MasterButton.Text = "Show Correct Answers"

                    'bump count up to 12
                    count = 12
                End If
            Case 11
                If answerChoice(2) = answers(0) Or answerChoice(2) = answers(1) Or answerChoice(2) = answers(2) Or answerChoice(2) = answers(3) Then
                    'perform correct
                    correct()

                    'play Final Choice
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(My.Resources.Final_Choice, AudioPlayMode.Background)

                    'Change to Show Forth Correct Answer
                    MasterButton.Text = "Show Forth Correct Answer"
                Else
                    'perform incorrect
                    incorrect()

                    'play background music
                    My.Computer.Audio.Stop()
                    My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)

                    'reveal Correct Answers
                    MasterButton.Text = "Show Correct Answers"

                    'bump count up to 12
                    count = 12
                End If
            Case 12
                If answerChoice(3) = answers(0) Or answerChoice(3) = answers(1) Or answerChoice(3) = answers(2) Or answerChoice(3) = answers(3) Then
                    'perform correct
                    correct()

                    'Change to Show Third Correct Answer
                    MasterButton.Text = "Show Third Correct Answer"
                Else
                    'perform incorrect
                    incorrect()

                    'reveal Correct Answers
                    MasterButton.Text = "Show Correct Answers"
                End If

                'play background music
                My.Computer.Audio.Stop()
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)
            Case 13
                If MasterButton.Text = "200 Won" Then
                    'Second YT Break and Fifth Choice
                    TwoHundrandWon.Show()

                    'hide
                    Hide()
                Else
                    'perform correct
                    correct()

                    'Change to Post Script
                    MasterButton.Text = "Post Script"
                End If
            Case 14
                'end the game
                End
        End Select
    End Sub

    Private Sub Choice1_CheckedChanged(sender As Object, e As EventArgs) Handles Choice1.CheckedChanged
        'change choice1 to Blue
        Choice1.BackColor = Color.Blue
        Choice1.ForeColor = Color.White
        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
        Questions5and6PlayerScreen.Choice1.ForeColor = Choice1.ForeColor

        'choice check
        Select Case answerCount
            Case 0
                answerChoice(0) = Choice1.Text
            Case 1
                answerChoice(1) = Choice1.Text
            Case 2
                answerChoice(2) = Choice1.Text
            Case 3
                answerChoice(3) = Choice1.Text
        End Select

        'add one to answerCount
        answerCount += 1

        If answerCount = 4 Then
            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub Choice2_CheckedChanged(sender As Object, e As EventArgs) Handles Choice2.CheckedChanged
        'change choice2 to Blue
        Choice2.BackColor = Color.Blue
        Choice2.ForeColor = Color.White
        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
        Questions5and6PlayerScreen.Choice2.ForeColor = Choice2.ForeColor

        'choice check
        Select Case answerCount
            Case 0
                answerChoice(0) = Choice2.Text
            Case 1
                answerChoice(1) = Choice2.Text
            Case 2
                answerChoice(2) = Choice2.Text
            Case 3
                answerChoice(3) = Choice2.Text
        End Select

        'add one to answerCount
        answerCount += 1

        If answerCount = 4 Then
            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub Choice3_CheckedChanged(sender As Object, e As EventArgs) Handles Choice3.CheckedChanged
        'change Choice3 to Blue
        Choice3.BackColor = Color.Blue
        Choice3.ForeColor = Color.White
        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
        Questions5and6PlayerScreen.Choice3.ForeColor = Choice3.ForeColor

        'choice check
        Select Case answerCount
            Case 0
                answerChoice(0) = Choice3.Text
            Case 1
                answerChoice(1) = Choice3.Text
            Case 2
                answerChoice(2) = Choice3.Text
            Case 3
                answerChoice(3) = Choice3.Text
        End Select

        'add one to answerCount
        answerCount += 1

        If answerCount = 4 Then
            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub Choice4_CheckedChanged(sender As Object, e As EventArgs) Handles Choice4.CheckedChanged
        'change Choice4 to Blue
        Choice4.BackColor = Color.Blue
        Choice4.ForeColor = Color.White
        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
        Questions5and6PlayerScreen.Choice4.ForeColor = Choice4.ForeColor

        'choice check
        Select Case answerCount
            Case 0
                answerChoice(0) = Choice4.Text
            Case 1
                answerChoice(1) = Choice4.Text
            Case 2
                answerChoice(2) = Choice4.Text
            Case 3
                answerChoice(3) = Choice4.Text
        End Select

        'add one to answerCount
        answerCount += 1

        If answerCount = 4 Then
            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub Choice5_CheckedChanged(sender As Object, e As EventArgs) Handles Choice5.CheckedChanged
        'change Choice5 to Blue
        Choice5.BackColor = Color.Blue
        Choice5.ForeColor = Color.White
        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
        Questions5and6PlayerScreen.Choice5.ForeColor = Choice5.ForeColor

        'choice check
        Select Case answerCount
            Case 0
                answerChoice(0) = Choice5.Text
            Case 1
                answerChoice(1) = Choice5.Text
            Case 2
                answerChoice(2) = Choice5.Text
            Case 3
                answerChoice(3) = Choice5.Text
        End Select

        'add one to answerCount
        answerCount += 1

        If answerCount = 4 Then
            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub Choice6_CheckedChanged(sender As Object, e As EventArgs) Handles Choice6.CheckedChanged
        'change Choice6 to Blue
        Choice6.BackColor = Color.Blue
        Choice6.ForeColor = Color.White
        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
        Questions5and6PlayerScreen.Choice6.ForeColor = Choice6.ForeColor

        'choice check
        Select Case answerCount
            Case 0
                answerChoice(0) = Choice6.Text
            Case 1
                answerChoice(1) = Choice6.Text
            Case 2
                answerChoice(2) = Choice6.Text
            Case 3
                answerChoice(3) = Choice6.Text
        End Select

        'add one to answerCount
        answerCount += 1

        If answerCount = 4 Then
            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub QuestionClock_Tick(sender As Object, e As EventArgs) Handles QuestionClock.Tick
        If seconds > 0 Then
            'take away one from Seconds
            seconds -= 1

            'transfer to QuestionTime
            Clock.Text = Convert.ToString(seconds)
            Questions5and6PlayerScreen.Clock.Text = Clock.Text
        Else
            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Sub correct()
        Select Case count
            Case 9
                Select Case answerChoice(0)
                    Case Choice1.Text
                        'turn choice1 to green
                        Choice1.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to green
                        Choice2.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to green
                        Choice3.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to green
                        Choice4.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to green
                        Choice5.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to green
                        Choice6.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select
            Case 10
                Select Case answerChoice(1)
                    Case Choice1.Text
                        'turn choice1 to green
                        Choice1.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to green
                        Choice2.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to green
                        Choice3.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to green
                        Choice4.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to green
                        Choice5.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to green
                        Choice6.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select
            Case 11
                Select Case answerChoice(2)
                    Case Choice1.Text
                        'turn choice1 to green
                        Choice1.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to green
                        Choice2.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to green
                        Choice3.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to green
                        Choice4.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to green
                        Choice5.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to green
                        Choice6.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select
            Case 12
                Select Case answerChoice(3)
                    Case Choice1.Text
                        'turn choice1 to green
                        Choice1.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to green
                        Choice2.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to green
                        Choice3.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to green
                        Choice4.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to green
                        Choice5.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to green
                        Choice6.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select
            Case 13
                Select Case answerChoice(0)
                    Case Choice1.Text
                        'turn choice1 to green
                        Choice1.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to green
                        Choice2.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to green
                        Choice3.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to green
                        Choice4.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to green
                        Choice5.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to green
                        Choice6.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select
            Case Else
                Select Case answers(1)
                    Case Choice1.Text
                        'turn choice1 to green
                        Choice1.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to green
                        Choice2.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to green
                        Choice3.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to green
                        Choice4.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to green
                        Choice5.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to green
                        Choice6.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select

                Select Case answers(2)
                    Case Choice1.Text
                        'turn choice1 to green
                        Choice1.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to green
                        Choice2.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to green
                        Choice3.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to green
                        Choice4.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to green
                        Choice5.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to green
                        Choice6.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select

                Select Case answers(3)
                    Case Choice1.Text
                        'turn choice1 to green
                        Choice1.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to green
                        Choice2.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to green
                        Choice3.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to green
                        Choice4.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to green
                        Choice5.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to green
                        Choice6.BackColor = Color.Green
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select
        End Select
    End Sub

    Sub incorrect()
        Select Case count
            Case 9
                Select Case answerChoice(0)
                    Case Choice1.Text
                        'turn choice1 to red
                        Choice1.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to red
                        Choice2.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to red
                        Choice3.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to red
                        Choice4.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to red
                        Choice5.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to red
                        Choice6.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select

                Select Case answerChoice(1)
                    Case Choice1.Text
                        'turn choice1 to red
                        Choice1.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to red
                        Choice2.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to red
                        Choice3.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to red
                        Choice4.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to red
                        Choice5.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to red
                        Choice6.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select

                Select Case answerChoice(2)
                    Case Choice1.Text
                        'turn choice1 to red
                        Choice1.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to red
                        Choice2.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to red
                        Choice3.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to red
                        Choice4.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to red
                        Choice5.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to red
                        Choice6.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select

                Select Case answerChoice(3)
                    Case Choice1.Text
                        'turn choice1 to red
                        Choice1.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to red
                        Choice2.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to red
                        Choice3.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to red
                        Choice4.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to red
                        Choice5.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to red
                        Choice6.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select
            Case 10
                Select Case answerChoice(1)
                    Case Choice1.Text
                        'turn choice1 to red
                        Choice1.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to red
                        Choice2.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to red
                        Choice3.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to red
                        Choice4.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to red
                        Choice5.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to red
                        Choice6.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select

                Select Case answerChoice(2)
                    Case Choice1.Text
                        'turn choice1 to red
                        Choice1.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to red
                        Choice2.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to red
                        Choice3.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to red
                        Choice4.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to red
                        Choice5.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to red
                        Choice6.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select

                Select Case answerChoice(3)
                    Case Choice1.Text
                        'turn choice1 to red
                        Choice1.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to red
                        Choice2.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to red
                        Choice3.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to red
                        Choice4.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to red
                        Choice5.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to red
                        Choice6.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select
            Case 11
                Select Case answerChoice(2)
                    Case Choice1.Text
                        'turn choice1 to red
                        Choice1.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to red
                        Choice2.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to red
                        Choice3.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to red
                        Choice4.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to red
                        Choice5.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to red
                        Choice6.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select

                Select Case answerChoice(3)
                    Case Choice1.Text
                        'turn choice1 to red
                        Choice1.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to red
                        Choice2.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to red
                        Choice3.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to red
                        Choice4.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to red
                        Choice5.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to red
                        Choice6.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select
            Case 12
                Select Case answerChoice(3)
                    Case Choice1.Text
                        'turn choice1 to red
                        Choice1.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor
                    Case Choice2.Text
                        'turn choice2 to red
                        Choice2.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor
                    Case Choice3.Text
                        'turn choice3 to red
                        Choice3.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor
                    Case Choice4.Text
                        'turn choice4 to red
                        Choice4.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor
                    Case Choice5.Text
                        'turn choice5 to red
                        Choice5.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor
                    Case Choice6.Text
                        'turn choice6 to red
                        Choice6.BackColor = Color.Red
                        Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor
                End Select
        End Select
    End Sub

    Private Sub btnFreebie_Click(sender As Object, e As EventArgs) Handles btnFreebie.Click
        'add one to freebie used
        freebieUsed += 1

        Dim wrongAnswerSelector As Integer
        Dim computer As New Random

        Do Until wrongAnswerSelector <> answers(0) And wrongAnswerSelector <> answers(1) And wrongAnswerSelector <> answers(2) And wrongAnswerSelector <> answers(3)
            wrongAnswerSelector = computer.Next(1, 7)
        Loop

        Select Case wrongAnswerSelector
            Case 1
                'hide Choice1
                Choice1.Visible = False
                Questions5and6PlayerScreen.Choice1.Visible = False
            Case 2
                'hide Choice2
                Choice2.Visible = False
                Questions5and6PlayerScreen.Choice2.Visible = False
            Case 3
                'hide Choice3
                Choice3.Visible = False
                Questions5and6PlayerScreen.Choice3.Visible = False
            Case 4
                'hide Choice4
                Choice4.Visible = False
                Questions5and6PlayerScreen.Choice4.Visible = False
            Case 5
                'hide Choice5
                Choice5.Visible = False
                Questions5and6PlayerScreen.Choice5.Visible = False
            Case 6
                'hide Choice6
                Choice6.Visible = False
                Questions5and6PlayerScreen.Choice6.Visible = False
        End Select

        'disable freebie button
        btnFreebie.Enabled = False
    End Sub
End Class