Public Class RightToStay
    Friend players(6) As String 'set players as a string array
    Dim count As Integer = 0 'declare count as Integer
    Dim selection As Integer = 0 'declare selection as Integer
    Dim buttonCount As Integer = 0 'declare buttonCount as Integer

    Private Sub RightToStay_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Play Right to Stay Music
        My.Computer.Audio.Stop()
        My.Computer.Audio.Play(My.Resources.Right_to_Stay, AudioPlayMode.BackgroundLoop)
    End Sub

    Private Sub Script_Click(sender As Object, e As EventArgs) Handles Script.Click
        'close the opening window
        Opening.Close()

        Dim random As New Random
        selection = random.Next(1, 7)

        LabelA.Text = Convert.ToString(selection)

        Do
            selection = random.Next(1, 7)
        Loop Until selection <> CInt(LabelA.Text)

        LabelB.Text = Convert.ToString(selection)

        Do
            selection = random.Next(1, 7)
        Loop Until (selection <> CInt(LabelA.Text) And selection <> CInt(LabelB.Text))

        LabelC.Text = Convert.ToString(selection)

        Do
            selection = random.Next(1, 7)
        Loop Until (selection <> CInt(LabelA.Text) And selection <> CInt(LabelB.Text) And selection <> CInt(LabelC.Text))

        LabelD.Text = Convert.ToString(selection)

        Do
            selection = random.Next(1, 7)
        Loop Until (selection <> CInt(LabelA.Text) And selection <> CInt(LabelB.Text) And selection <> CInt(LabelC.Text) And selection <> CInt(LabelD.Text))

        LabelE.Text = Convert.ToString(selection)

        Do
            selection = random.Next(1, 7)
        Loop Until (selection <> CInt(LabelA.Text) And selection <> CInt(LabelB.Text) And selection <> CInt(LabelC.Text) And selection <> CInt(LabelD.Text) And selection <> CInt(LabelE.Text))

        LabelF.Text = Convert.ToString(selection)
    End Sub


    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        'add one to count
        count += 1

        If count = 1 Then
            'replace Script text with the following
            Script.Text = players(0) + ", you will start the Right to Stay game. Please pick a letter."

            'show boxes
            ButtonA.Visible = True
            ButtonB.Visible = True
            ButtonC.Visible = True
            ButtonD.Visible = True
            ButtonE.Visible = True
            ButtonF.Visible = True

            'show Lables
            LabelA.Visible = True
            LabelB.Visible = True
            LabelC.Visible = True
            LabelD.Visible = True
            LabelE.Visible = True
            LabelF.Visible = True

            'show FirstHalfPlayerScreen Labels
            FirstHalfPlayerScreen.RightToStayA.Visible = True
            FirstHalfPlayerScreen.RightToStayB.Visible = True
            FirstHalfPlayerScreen.RightToStayC.Visible = True
            FirstHalfPlayerScreen.RightToStayD.Visible = True
            FirstHalfPlayerScreen.RightToStayE.Visible = True
            FirstHalfPlayerScreen.RightToStayF.Visible = True

            'disable MasterButton
            MasterButton.Enabled = False
        Else
            'reset buttonCount to Zero
            buttonCount = 0
        End If

        If ButtonA.Visible = False Then
            'hide LabelA
            LabelA.Visible = False
        End If

        If ButtonB.Visible = False Then
            'hide LabelB
            LabelB.Visible = False
        End If

        If ButtonC.Visible = False Then
            'hide LabelC
            LabelC.Visible = False
        End If

        If ButtonD.Visible = False Then
            'hide LabelD
            LabelD.Visible = False
        End If

        If ButtonE.Visible = False Then
            'hide LabelE
            LabelE.Visible = False
        End If

        If ButtonF.Visible = False Then
            'hide LabelF
            LabelF.Visible = False
        End If

        Select Case count
            Case 2
                Script.Text = "Next up Is " + players(1) + ". Please pick a letter."

                'disable MasterButton
                MasterButton.Enabled = False
            Case 3
                Script.Text = "Next up Is " + players(2) + ". Please pick a letter."

                'disable MasterButton
                MasterButton.Enabled = False
            Case 4
                Script.Text = "Next up Is " + players(3) + ". Please pick a letter."

                'disable MasterButton
                MasterButton.Enabled = False
            Case 5
                Script.Text = "Last one picking is" + players(4) + "." & Environment.NewLine & "(One of you will play. The other will go back into" & Environment.NewLine & "the Right to Stay pool for the Second Game time permitting.)" & Environment.NewLine & "Please pick a letter."

                'disable MasterButton
                MasterButton.Enabled = False
            Case 6
                Script.Text = players(5) + ", you got letter _____."

                'disable MasterButton
                MasterButton.Enabled = False
            Case 7
                Script.Text = "We got our players." & Environment.NewLine & "Otaku fans, this is your team for Otaku Greed."
            Case 8
                'transfer data to Team Labels
                FirstHalfPlayerScreen.Player1.Text = FirstHalfPlayerScreen.team(0)
                FirstHalfPlayerScreen.Player2.Text = FirstHalfPlayerScreen.team(1)
                FirstHalfPlayerScreen.Player3.Text = FirstHalfPlayerScreen.team(2)
                FirstHalfPlayerScreen.Player4.Text = FirstHalfPlayerScreen.team(3)
                FirstHalfPlayerScreen.Player5.Text = FirstHalfPlayerScreen.team(5)

                'open mainrules
                MainRules.Show()
        End Select
    End Sub

    Private Sub ButtonA_Click(sender As Object, e As EventArgs) Handles ButtonA.Click
        'add one to button count
        buttonCount += 1

        'check the button count
        If buttonCount = 1 Then
            Script.Text = "Let’s see what is behind Letter A."
        Else
            'hide button
            ButtonA.Visible = False

            'transfer data
            FirstHalfPlayerScreen.RightToStayA.Text = LabelA.Text

            Select Case LabelA.Text
                Case "1"
                    Script.Text = "It’s Number 1. You are the team captain. " & Environment.NewLine & "Your seat at position number 1 in the center."
                Case "2"
                    Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center."
                Case "3"
                    Script.Text = "It’s Number 3. Your seat at position number 3 on the far left."
                Case "4"
                    Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center."
                Case "5"
                    Script.Text = "It’s Number 5. Your seat at position number 5 on the far left."
                Case "6"
                    Script.Text = "It’s Number 6. You are out of this Right to Stay Game."
            End Select

            If LabelA.Text <> "6" Then
                Select Case count
                    Case 1
                        Select Case LabelA.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(0)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(0)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(0)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(0)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(0)
                        End Select
                    Case 2
                        Select Case LabelA.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(1)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(1)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(1)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(1)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(1)
                        End Select
                    Case 3
                        Select Case LabelA.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(2)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(2)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(2)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(2)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(2)
                        End Select
                    Case 4
                        Select Case LabelA.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(3)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(3)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(3)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(3)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(3)
                        End Select
                    Case 5
                        Select Case LabelA.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(4)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(4)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(4)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(4)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(4)
                        End Select
                    Case 6
                        Select Case LabelA.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(5)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(5)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(5)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(5)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(5)
                        End Select
                End Select
            End If

            'enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub ButtonB_Click(sender As Object, e As EventArgs) Handles ButtonB.Click
        'add one to button count
        buttonCount += 1

        'check the button count
        If buttonCount = 1 Then
            Script.Text = "Let’s see what is behind Letter B."
        Else
            'hide button
            ButtonB.Visible = False

            'transfer data
            FirstHalfPlayerScreen.RightToStayB.Text = LabelB.Text

            Select Case LabelB.Text
                Case "1"
                    Script.Text = "It’s Number 1. You are the team captain. " & Environment.NewLine & "Your seat at position number 1 in the center."
                Case "2"
                    Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center."
                Case "3"
                    Script.Text = "It’s Number 3. Your seat at position number 3 on the far left."
                Case "4"
                    Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center."
                Case "5"
                    Script.Text = "It’s Number 5. Your seat at position number 5 on the far left."
                Case "6"
                    Script.Text = "It’s Number 6. You are out of this Right to Stay Game."
            End Select

            If LabelB.Text <> "6" Then
                Select Case count
                    Case 1
                        Select Case LabelB.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(0)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(0)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(0)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(0)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(0)
                        End Select
                    Case 2
                        Select Case LabelB.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(1)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(1)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(1)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(1)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(1)
                        End Select
                    Case 3
                        Select Case LabelB.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(2)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(2)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(2)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(2)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(2)
                        End Select
                    Case 4
                        Select Case LabelB.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(3)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(3)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(3)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(3)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(3)
                        End Select
                    Case 5
                        Select Case LabelB.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(4)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(4)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(4)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(4)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(4)
                        End Select
                    Case 6
                        Select Case LabelB.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(5)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(5)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(5)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(5)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(5)
                        End Select
                End Select
            End If

            'enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub ButtonC_Click(sender As Object, e As EventArgs) Handles ButtonC.Click
        'add one to button count
        buttonCount += 1

        'check the button count
        If buttonCount = 1 Then
            Script.Text = "Let’s see what is behind Letter C."
        Else
            'hide button
            ButtonC.Visible = False

            'transfer data
            FirstHalfPlayerScreen.RightToStayC.Text = LabelC.Text

            Select Case LabelC.Text
                Case "1"
                    Script.Text = "It’s Number 1. You are the team captain. " & Environment.NewLine & "Your seat at position number 1 in the center."
                Case "2"
                    Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center."
                Case "3"
                    Script.Text = "It’s Number 3. Your seat at position number 3 on the far left."
                Case "4"
                    Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center."
                Case "5"
                    Script.Text = "It’s Number 5. Your seat at position number 5 on the far left."
                Case "6"
                    Script.Text = "It’s Number 6. You are out of this Right to Stay Game."
            End Select


            If LabelC.Text <> "6" Then
                Select Case count
                    Case 1
                        Select Case LabelC.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(0)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(0)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(0)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(0)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(0)
                        End Select
                    Case 2
                        Select Case LabelC.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(1)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(1)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(1)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(1)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(1)
                        End Select
                    Case 3
                        Select Case LabelC.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(2)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(2)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(2)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(2)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(2)
                        End Select
                    Case 4
                        Select Case LabelC.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(3)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(3)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(3)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(3)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(3)
                        End Select
                    Case 5
                        Select Case LabelC.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(4)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(4)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(4)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(4)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(4)
                        End Select
                    Case 6
                        Select Case LabelC.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(5)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(5)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(5)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(5)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(5)
                        End Select
                End Select
            End If

            'enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub ButtonD_Click(sender As Object, e As EventArgs) Handles ButtonD.Click
        'add one to button count
        buttonCount += 1

        'check the button count
        If buttonCount = 1 Then
            Script.Text = "Let’s see what is behind Letter D."
        Else
            'hide button
            ButtonD.Visible = False

            'transfer data
            FirstHalfPlayerScreen.RightToStayD.Text = LabelD.Text

            Select Case LabelD.Text
                Case "1"
                    Script.Text = "It’s Number 1. You are the team captain. " & Environment.NewLine & "Your seat at position number 1 in the center."
                Case "2"
                    Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center."
                Case "3"
                    Script.Text = "It’s Number 3. Your seat at position number 3 on the far left."
                Case "4"
                    Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center."
                Case "5"
                    Script.Text = "It’s Number 5. Your seat at position number 5 on the far left."
                Case "6"
                    Script.Text = "It’s Number 6. You are out of this Right to Stay Game."
            End Select


            If LabelD.Text <> "6" Then
                Select Case count
                    Case 1
                        Select Case LabelD.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(0)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(0)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(0)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(0)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(0)
                        End Select
                    Case 2
                        Select Case LabelD.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(1)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(1)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(1)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(1)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(1)
                        End Select
                    Case 3
                        Select Case LabelD.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(2)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(2)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(2)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(2)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(2)
                        End Select
                    Case 4
                        Select Case LabelD.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(3)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(3)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(3)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(3)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(3)
                        End Select
                    Case 5
                        Select Case LabelD.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(4)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(4)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(4)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(4)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(4)
                        End Select
                    Case 6
                        Select Case LabelD.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(5)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(5)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(5)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(5)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(5)
                        End Select
                End Select
            End If

            'enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub ButtonE_Click(sender As Object, e As EventArgs) Handles ButtonE.Click
        'add one to button count
        buttonCount += 1

        'check the button count
        If buttonCount = 1 Then
            Script.Text = "Let’s see what is behind Letter E."
        Else
            'hide button
            ButtonE.Visible = False

            'transfer data
            FirstHalfPlayerScreen.RightToStayE.Text = LabelE.Text

            Select Case LabelE.Text
                Case "1"
                    Script.Text = "It’s Number 1. You are the team captain. " & Environment.NewLine & "Your seat at position number 1 in the center."
                Case "2"
                    Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center."
                Case "3"
                    Script.Text = "It’s Number 3. Your seat at position number 3 on the far left."
                Case "4"
                    Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center."
                Case "5"
                    Script.Text = "It’s Number 5. Your seat at position number 5 on the far left."
                Case "6"
                    Script.Text = "It’s Number 6. You are out of this Right to Stay Game."
            End Select

            If LabelE.Text <> "6" Then
                Select Case count
                    Case 1
                        Select Case LabelE.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(0)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(0)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(0)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(0)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(0)
                        End Select
                    Case 2
                        Select Case LabelE.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(1)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(1)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(1)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(1)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(1)
                        End Select
                    Case 3
                        Select Case LabelE.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(2)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(2)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(2)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(2)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(2)
                        End Select
                    Case 4
                        Select Case LabelE.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(3)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(3)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(3)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(3)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(3)
                        End Select
                    Case 5
                        Select Case LabelE.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(4)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(4)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(4)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(4)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(4)
                        End Select
                    Case 6
                        Select Case LabelE.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(5)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(5)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(5)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(5)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(5)
                        End Select
                End Select
            End If

            'enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub

    Private Sub ButtonF_Click(sender As Object, e As EventArgs) Handles ButtonF.Click
        'add one to button count
        buttonCount += 1

        'check the button count
        If buttonCount = 1 Then
            Script.Text = "Let’s see what is behind Letter F."
        Else
            'hide button
            ButtonF.Visible = False

            'transfer data
            FirstHalfPlayerScreen.RightToStayF.Text = LabelF.Text

            Select Case LabelF.Text
                Case "1"
                    Script.Text = "It’s Number 1. You are the team captain. " & Environment.NewLine & "Your seat at position number 1 in the center."
                Case "2"
                    Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center."
                Case "3"
                    Script.Text = "It’s Number 3. Your seat at position number 3 on the far left."
                Case "4"
                    Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center."
                Case "5"
                    Script.Text = "It’s Number 5. Your seat at position number 5 on the far left."
                Case "6"
                    Script.Text = "It’s Number 6. You are out of this Right to Stay Game."
            End Select

            If LabelF.Text <> "6" Then
                Select Case count
                    Case 1
                        Select Case LabelF.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(0)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(0)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(0)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(0)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(0)
                        End Select
                    Case 2
                        Select Case LabelF.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(1)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(1)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(1)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(1)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(1)
                        End Select
                    Case 3
                        Select Case LabelF.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(2)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(2)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(2)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(2)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(2)
                        End Select
                    Case 4
                        Select Case LabelF.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(3)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(3)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(3)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(3)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(3)
                        End Select
                    Case 5
                        Select Case LabelF.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(4)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(4)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(4)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(4)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(4)
                        End Select
                    Case 6
                        Select Case LabelF.Text
                            Case "1"
                                FirstHalfPlayerScreen.team(0) = players(5)
                            Case "2"
                                FirstHalfPlayerScreen.team(1) = players(5)
                            Case "3"
                                FirstHalfPlayerScreen.team(2) = players(5)
                            Case "4"
                                FirstHalfPlayerScreen.team(3) = players(5)
                            Case "5"
                                FirstHalfPlayerScreen.team(4) = players(5)
                        End Select
                End Select
            End If

            'enable MasterButton
            MasterButton.Enabled = True
        End If
    End Sub
End Class