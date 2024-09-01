Public Class Question4
    Dim choice As String
    Dim answer As String
    Dim seconds As Integer = 60
    Dim count As Integer = 0
    Dim change As String = "No"

    Private Sub Question3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer Player1 and Player5 data
        Player1.Text = SeventyFiveWon.Player1.Text
        Player2.Text = SeventyFiveWon.Player2.Text

        'play question 4
        My.Computer.Audio.Stop()
        My.Computer.Audio.Play(My.Resources.Question_4_Think_Cue, AudioPlayMode.Background)

        'Load Data
        QuestionText1.Text = ""
        QuestionText2.Text = "“"Tenchi Muyo! War on Geminar”" is known by what Japanese Name."
        QuestionText3.Text = ""
        Choice1.Text = "Tenchimuyō! U~indōzu-jō no sensō"
        Choice2.Text = "Tenchimuyō! Locatations no sensō"
        Choice3.Text = "Isekai no Seikishi Monogatari"
        Choice4.Text = "Tenchimuyō! Tōmorokoshi no sensō"
        Choice5.Text = "Tenchi Muyō! Ryōōki"
        answer = "Isekai no Seikishi Monogatari"
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        'add one to count
        count += 1

        Select Case count
            Case 1
                'transfer data to FirstHalfPlayerScreen.QuestionText
                FirstHalfPlayerScreen.QuestionText1.Text = QuestionText1.Text
                FirstHalfPlayerScreen.QuestionText2.Text = QuestionText2.Text
                FirstHalfPlayerScreen.QuestionText3.Text = QuestionText3.Text

                'show question
                QuestionText1.Visible = True
                FirstHalfPlayerScreen.QuestionText1.Visible = True
                QuestionText2.Visible = True
                FirstHalfPlayerScreen.QuestionText2.Visible = True
                QuestionText3.Visible = True
                FirstHalfPlayerScreen.QuestionText3.Visible = True

                'Change to Show Choice 1 on MasterButton
                MasterButton.Text = "Show Choice 1"
            Case 2
                'transfer choice1 to FirstHalfPlayerScreen.Choice1
                FirstHalfPlayerScreen.Choice1.Text = Choice1.Text

                'show choice 1
                Choice1.Visible = True
                FirstHalfPlayerScreen.Choice1.Visible = True

                'Change to Show Choice 2 on MasterButton
                MasterButton.Text = "Show Choice 2"
            Case 3
                'transfer choice2 to FirstHalfPlayerScreen.Choice2
                FirstHalfPlayerScreen.Choice2.Text = Choice2.Text

                'show choice 2
                Choice2.Visible = True
                FirstHalfPlayerScreen.Choice2.Visible = True

                'Change to Show Choice 3 on MasterButton
                MasterButton.Text = "Show Choice 3"
            Case 4
                'transfer choice3 to FirstHalfPlayerScreen.Choice3
                FirstHalfPlayerScreen.Choice3.Text = Choice3.Text

                'show choice 3
                Choice3.Visible = True
                FirstHalfPlayerScreen.Choice3.Visible = True

                'Change to Show Choice 4 on MasterButton
                MasterButton.Text = "Show Choice 4"
            Case 5
                'transfer choice4 to FirstHalfPlayerScreen.Choice4
                FirstHalfPlayerScreen.Choice4.Text = Choice4.Text

                'show choice 4
                Choice4.Visible = True
                FirstHalfPlayerScreen.Choice4.Visible = True

                'Change to Show Choice 5 on MasterButton
                MasterButton.Text = "Show Choice 5"
            Case 6
                'transfer choice5 to FirstHalfPlayerScreen.QChoice5
                FirstHalfPlayerScreen.Choice5.Text = Choice5.Text

                'show choice 5
                Choice5.Visible = True
                FirstHalfPlayerScreen.Choice5.Visible = True

                'Change to Start Clock on MasterButton
                MasterButton.Text = "Start Clock"
            Case 7
                'start QuestionClock
                QuestionClock.Start()

                'disable masterbutton
                MasterButton.Enabled = False

                'Change to Is Correct
                MasterButton.Text = "Is Correct?"
            Case 8
                'stop music
                My.Computer.Audio.Stop()

                If choice = answer Then
                    'perform correct
                    correct()

                    'Change to 100 Won
                    MasterButton.Text = "100 Won"

                    'play background music
                    My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)
                Else
                    'perform incorrect
                    incorrect()

                    'play background music
                    My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)
                End If
            Case 9
                If choice = answer Then
                    'First YT Break and Fourth Choice
                    FirstSafeHaven.Show()

                    'hide
                    Hide()
                Else
                    'perform correct
                    correct()

                    'Change to Post Script
                    MasterButton.Text = "Post Script"
                End If
            Case 10
                'end the game
                End
        End Select
    End Sub

    Private Sub Choice1_CheckedChanged(sender As Object, e As EventArgs) Handles Choice1.CheckedChanged
        'change choice1 to Blue
        Choice1.BackColor = Color.Blue
        Choice1.ForeColor = Color.White
        FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor
        FirstHalfPlayerScreen.Choice1.ForeColor = Choice1.ForeColor

        'choice
        choice = Choice1.Text

        'check if the clock is less than 30 seconds
        If seconds < 30 Then
            'stop QuestiionClock
            QuestionClock.Stop()

            'reset clock to 30
            seconds = 30
            Clock.Text = Convert.ToString(seconds)

            'restart QuestionClock
            QuestionClock.Start()
        End If

        If change = "Yes" Then
            'reset rejected answers
            Choice2.BackColor = DefaultBackColor
            Choice2.ForeColor = DefaultForeColor
            Choice3.BackColor = DefaultBackColor
            Choice3.ForeColor = DefaultForeColor
            Choice4.BackColor = DefaultBackColor
            Choice4.ForeColor = DefaultForeColor
            Choice5.BackColor = DefaultBackColor
            Choice5.ForeColor = DefaultForeColor
            FirstHalfPlayerScreen.Choice2.BackColor = Choice2.BackColor
            FirstHalfPlayerScreen.Choice2.ForeColor = Choice2.ForeColor
            FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor
            FirstHalfPlayerScreen.Choice3.ForeColor = Choice3.ForeColor
            FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor
            FirstHalfPlayerScreen.Choice4.ForeColor = Choice4.ForeColor
            FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor
            FirstHalfPlayerScreen.Choice5.ForeColor = Choice5.ForeColor

            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True

            'show rejected answer if hidden
            Select Case choice
                Case Choice1.Text
                    Choice1.Visible = True
                    FirstHalfPlayerScreen.Choice1.Visible = True
                Case Choice2.Text
                    Choice2.Visible = True
                    FirstHalfPlayerScreen.Choice2.Visible = True
                Case Choice3.Text
                    Choice3.Visible = True
                    FirstHalfPlayerScreen.Choice3.Visible = True
                Case Choice4.Text
                    Choice4.Visible = True
                    FirstHalfPlayerScreen.Choice4.Visible = True
                Case Choice5.Text
                    Choice5.Visible = True
                    FirstHalfPlayerScreen.Choice5.Visible = True
            End Select
        End If
    End Sub

    Private Sub Choice2_CheckedChanged(sender As Object, e As EventArgs) Handles Choice2.CheckedChanged
        'change choice2 to Blue
        Choice2.BackColor = Color.Blue
        Choice2.ForeColor = Color.White
        FirstHalfPlayerScreen.Choice2.BackColor = Choice2.BackColor
        FirstHalfPlayerScreen.Choice2.ForeColor = Choice2.ForeColor

        'choice
        choice = Choice2.Text

        'check if the clock is less than 30 seconds
        If seconds < 30 Then
            'stop QuestiionClock
            QuestionClock.Stop()

            'reset clock to 30
            seconds = 30
            Clock.Text = Convert.ToString(seconds)

            'restart QuestionClock
            QuestionClock.Start()
        End If

        If change = "Yes" Then
            'reset rejected answers
            Choice1.BackColor = DefaultBackColor
            Choice1.ForeColor = DefaultForeColor
            Choice3.BackColor = DefaultBackColor
            Choice3.ForeColor = DefaultForeColor
            Choice4.BackColor = DefaultBackColor
            Choice4.ForeColor = DefaultForeColor
            Choice5.BackColor = DefaultBackColor
            Choice5.ForeColor = DefaultForeColor
            FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor
            FirstHalfPlayerScreen.Choice1.ForeColor = Choice1.ForeColor
            FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor
            FirstHalfPlayerScreen.Choice3.ForeColor = Choice3.ForeColor
            FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor
            FirstHalfPlayerScreen.Choice4.ForeColor = Choice4.ForeColor
            FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor
            FirstHalfPlayerScreen.Choice5.ForeColor = Choice5.ForeColor

            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True

            'show rejected answer if hidden
            Select Case choice
                Case Choice1.Text
                    Choice1.Visible = True
                    FirstHalfPlayerScreen.Choice1.Visible = True
                Case Choice2.Text
                    Choice2.Visible = True
                    FirstHalfPlayerScreen.Choice2.Visible = True
                Case Choice3.Text
                    Choice3.Visible = True
                    FirstHalfPlayerScreen.Choice3.Visible = True
                Case Choice4.Text
                    Choice4.Visible = True
                    FirstHalfPlayerScreen.Choice4.Visible = True
                Case Choice5.Text
                    Choice5.Visible = True
                    FirstHalfPlayerScreen.Choice5.Visible = True
            End Select
        End If
    End Sub

    Private Sub Choice3_CheckedChanged(sender As Object, e As EventArgs) Handles Choice3.CheckedChanged
        'change Choice3 to Blue
        Choice3.BackColor = Color.Blue
        Choice3.ForeColor = Color.White
        FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor
        FirstHalfPlayerScreen.Choice3.ForeColor = Choice3.ForeColor

        'choice
        choice = Choice3.Text

        'check if the clock is less than 30 seconds
        If seconds < 30 Then
            'stop QuestiionClock
            QuestionClock.Stop()

            'reset clock to 30
            seconds = 30
            Clock.Text = Convert.ToString(seconds)

            'restart QuestionClock
            QuestionClock.Start()
        End If

        If change = "Yes" Then
            'reset rejected answers
            Choice1.BackColor = DefaultBackColor
            Choice1.ForeColor = DefaultForeColor
            Choice2.BackColor = DefaultBackColor
            Choice2.ForeColor = DefaultForeColor
            Choice4.BackColor = DefaultBackColor
            Choice4.ForeColor = DefaultForeColor
            Choice5.BackColor = DefaultBackColor
            Choice5.ForeColor = DefaultForeColor
            FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor
            FirstHalfPlayerScreen.Choice1.ForeColor = Choice1.ForeColor
            FirstHalfPlayerScreen.Choice2.BackColor = Choice2.BackColor
            FirstHalfPlayerScreen.Choice2.ForeColor = Choice2.ForeColor
            FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor
            FirstHalfPlayerScreen.Choice4.ForeColor = Choice4.ForeColor
            FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor
            FirstHalfPlayerScreen.Choice5.ForeColor = Choice5.ForeColor

            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True

            'show rejected answer if hidden
            Select Case choice
                Case Choice1.Text
                    Choice1.Visible = True
                    FirstHalfPlayerScreen.Choice1.Visible = True
                Case Choice2.Text
                    Choice2.Visible = True
                    FirstHalfPlayerScreen.Choice2.Visible = True
                Case Choice3.Text
                    Choice3.Visible = True
                    FirstHalfPlayerScreen.Choice3.Visible = True
                Case Choice4.Text
                    Choice4.Visible = True
                    FirstHalfPlayerScreen.Choice4.Visible = True
                Case Choice5.Text
                    Choice5.Visible = True
                    FirstHalfPlayerScreen.Choice5.Visible = True
            End Select
        End If
    End Sub

    Private Sub Choice4_CheckedChanged(sender As Object, e As EventArgs) Handles Choice4.CheckedChanged
        'change Choice4 to Blue
        Choice4.BackColor = Color.Blue
        Choice4.ForeColor = Color.White
        FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor
        FirstHalfPlayerScreen.Choice4.ForeColor = Choice4.ForeColor

        'choice
        choice = Choice4.Text

        'check if the clock is less than 30 seconds
        If seconds < 30 Then
            'stop QuestiionClock
            QuestionClock.Stop()

            'reset clock to 30
            seconds = 30
            Clock.Text = Convert.ToString(seconds)

            'restart QuestionClock
            QuestionClock.Start()
        End If

        If change = "Yes" Then
            'reset rejected answers
            Choice1.BackColor = DefaultBackColor
            Choice1.ForeColor = DefaultForeColor
            Choice2.BackColor = DefaultBackColor
            Choice2.ForeColor = DefaultForeColor
            Choice3.BackColor = DefaultBackColor
            Choice3.ForeColor = DefaultForeColor
            Choice5.BackColor = DefaultBackColor
            Choice5.ForeColor = DefaultForeColor
            FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor
            FirstHalfPlayerScreen.Choice1.ForeColor = Choice1.ForeColor
            FirstHalfPlayerScreen.Choice2.BackColor = Choice2.BackColor
            FirstHalfPlayerScreen.Choice2.ForeColor = Choice2.ForeColor
            FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor
            FirstHalfPlayerScreen.Choice3.ForeColor = Choice3.ForeColor
            FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor
            FirstHalfPlayerScreen.Choice5.ForeColor = Choice5.ForeColor

            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True

            'show rejected answer if hidden
            Select Case choice
                Case Choice1.Text
                    Choice1.Visible = True
                    FirstHalfPlayerScreen.Choice1.Visible = True
                Case Choice2.Text
                    Choice2.Visible = True
                    FirstHalfPlayerScreen.Choice2.Visible = True
                Case Choice3.Text
                    Choice3.Visible = True
                    FirstHalfPlayerScreen.Choice3.Visible = True
                Case Choice4.Text
                    Choice4.Visible = True
                    FirstHalfPlayerScreen.Choice4.Visible = True
                Case Choice5.Text
                    Choice5.Visible = True
                    FirstHalfPlayerScreen.Choice5.Visible = True
            End Select
        End If
    End Sub

    Private Sub Choice5_CheckedChanged(sender As Object, e As EventArgs) Handles Choice5.CheckedChanged
        'change Choice5 to Blue
        Choice5.BackColor = Color.Blue
        Choice5.ForeColor = Color.White
        FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor
        FirstHalfPlayerScreen.Choice5.ForeColor = Choice5.ForeColor

        'choice
        choice = Choice5.Text

        'check if the clock is less than 30 seconds
        If seconds < 30 Then
            'stop QuestiionClock
            QuestionClock.Stop()

            'reset clock to 30
            seconds = 30
            Clock.Text = Convert.ToString(seconds)

            'restart QuestionClock
            QuestionClock.Start()
        End If

        If change = "Yes" Then
            'reset rejected answers
            Choice1.BackColor = DefaultBackColor
            Choice1.ForeColor = DefaultForeColor
            Choice2.BackColor = DefaultBackColor
            Choice2.ForeColor = DefaultForeColor
            Choice3.BackColor = DefaultBackColor
            Choice3.ForeColor = DefaultForeColor
            Choice4.BackColor = DefaultBackColor
            Choice4.ForeColor = DefaultForeColor
            FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor
            FirstHalfPlayerScreen.Choice1.ForeColor = Choice1.ForeColor
            FirstHalfPlayerScreen.Choice2.BackColor = Choice2.BackColor
            FirstHalfPlayerScreen.Choice2.ForeColor = Choice2.ForeColor
            FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor
            FirstHalfPlayerScreen.Choice3.ForeColor = Choice3.ForeColor
            FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor
            FirstHalfPlayerScreen.Choice4.ForeColor = Choice4.ForeColor

            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True

            'show rejected answer if hidden
            Select Case choice
                Case Choice1.Text
                    Choice1.Visible = True
                    FirstHalfPlayerScreen.Choice1.Visible = True
                Case Choice2.Text
                    Choice2.Visible = True
                    FirstHalfPlayerScreen.Choice2.Visible = True
                Case Choice3.Text
                    Choice3.Visible = True
                    FirstHalfPlayerScreen.Choice3.Visible = True
                Case Choice4.Text
                    Choice4.Visible = True
                    FirstHalfPlayerScreen.Choice4.Visible = True
                Case Choice5.Text
                    Choice5.Visible = True
                    FirstHalfPlayerScreen.Choice5.Visible = True
            End Select
        End If
    End Sub

    Private Sub QuestionClock_Tick(sender As Object, e As EventArgs) Handles QuestionClock.Tick
        If seconds > 0 Then
            'take away one from Seconds
            seconds -= 1

            'transfer to QuestionTime
            Clock.Text = Convert.ToString(seconds)
            FirstHalfPlayerScreen.Clock.Text = Clock.Text
        Else
            'stop QuestionClock
            QuestionClock.Stop()

            'Enable MasterButton
            MasterButton.Enabled = True

            'show rejected answer if hidden
            Select Case choice
                Case Choice1.Text
                    Choice1.Visible = True
                    FirstHalfPlayerScreen.Choice1.Visible = True
                Case Choice2.Text
                    Choice2.Visible = True
                    FirstHalfPlayerScreen.Choice2.Visible = True
                Case Choice3.Text
                    Choice3.Visible = True
                    FirstHalfPlayerScreen.Choice3.Visible = True
                Case Choice4.Text
                    Choice4.Visible = True
                    FirstHalfPlayerScreen.Choice4.Visible = True
                Case Choice5.Text
                    Choice5.Visible = True
                    FirstHalfPlayerScreen.Choice5.Visible = True
            End Select
        End If
    End Sub

    Sub correct()
        Select Case choice
            Case Choice1.Text
                'turn choice1 to green
                Choice1.BackColor = Color.Green
                FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor
            Case Choice2.Text
                'turn choice2 to green
                Choice2.BackColor = Color.Green
                FirstHalfPlayerScreen.Choice2.BackColor = Choice1.BackColor
            Case Choice3.Text
                'turn choice3 to green
                Choice3.BackColor = Color.Green
                FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor
            Case Choice4.Text
                'turn choice4 to green
                Choice4.BackColor = Color.Green
                FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor
            Case Choice5.Text
                'turn choice5 to green
                Choice5.BackColor = Color.Green
                FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor
        End Select
    End Sub

    Sub incorrect()
        Select Case choice
            Case Choice1.Text
                'turn choice1 to red
                Choice1.BackColor = Color.Red
                FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor
            Case Choice2.Text
                'turn choice2 to red
                Choice2.BackColor = Color.Red
                FirstHalfPlayerScreen.Choice2.BackColor = Choice1.BackColor
            Case Choice3.Text
                'turn choice3 to red
                Choice3.BackColor = Color.Red
                FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor
            Case Choice4.Text
                'turn choice4 to red
                Choice4.BackColor = Color.Red
                FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor
            Case Choice5.Text
                'turn choice5 to red
                Choice5.BackColor = Color.Red
                FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor
        End Select
    End Sub

    Private Sub Accept_Click(sender As Object, e As EventArgs) Handles Accept.Click
        'stop QuestionClock
        QuestionClock.Stop()

        'Enable MasterButton
        MasterButton.Enabled = True
    End Sub

    Private Sub Reject_Click(sender As Object, e As EventArgs) Handles Reject.Click
        'change change to yes
        change = "yes"

        'hide selected answer
        Select Case choice
            Case Choice1.Text
                Choice1.Visible = False
                FirstHalfPlayerScreen.Choice1.Visible = False
            Case Choice2.Text
                Choice2.Visible = False
                FirstHalfPlayerScreen.Choice2.Visible = False
            Case Choice3.Text
                Choice3.Visible = False
                FirstHalfPlayerScreen.Choice3.Visible = False
            Case Choice4.Text
                Choice4.Visible = False
                FirstHalfPlayerScreen.Choice4.Visible = False
            Case Choice5.Text
                Choice5.Visible = False
                FirstHalfPlayerScreen.Choice5.Visible = False
        End Select
    End Sub

End Class