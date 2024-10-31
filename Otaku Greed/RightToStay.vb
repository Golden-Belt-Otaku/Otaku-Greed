Public Class RightToStay
    Friend players(6) As String 'set players as a string array
    Dim count As Integer = 0 'declare count as Integer
    Dim selection As Integer = 0 'declare selection as Integer
    Dim buttonCount As Integer = 0 'declare buttonCount as Integer

    Private Sub RightToStay_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Play Right to Stay Music
        My.Computer.Audio.Stop()
        My.Computer.Audio.Play(My.Resources.Right_to_Stay, AudioPlayMode.BackgroundLoop)

        'pool order
        Pool1.Text = players(0)
        Pool2.Text = players(1)
        Pool3.Text = players(2)
        Pool4.Text = players(3)
        Pool5.Text = players(4)
        Pool6.Text = players(5)

        'Close opening
        Opening.Close()
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        'add one to count
        count += 1

        If count = 1 Then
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
                'disable MasterButton
                MasterButton.Enabled = False
            Case 3
                'disable MasterButton
                MasterButton.Enabled = False
            Case 4
                'disable MasterButton
                MasterButton.Enabled = False
            Case 5
                'disable MasterButton
                MasterButton.Enabled = False
            Case 6
                'disable MasterButton
                MasterButton.Enabled = False
            Case 7
                'transfer data to Team Labels
                FirstHalfPlayerScreen.Player1.Text = FirstHalfPlayerScreen.team(0)
                FirstHalfPlayerScreen.Player2.Text = FirstHalfPlayerScreen.team(1)
                FirstHalfPlayerScreen.Player3.Text = FirstHalfPlayerScreen.team(2)
                FirstHalfPlayerScreen.Player4.Text = FirstHalfPlayerScreen.team(3)
                FirstHalfPlayerScreen.Player5.Text = FirstHalfPlayerScreen.team(4)

                'open mainrules
                MainRules.Show()
        End Select
    End Sub

    Private Sub ButtonA_Click(sender As Object, e As EventArgs) Handles ButtonA.Click
        'add one to button count
        buttonCount += 1

        'check the button count
        'hide button
        ButtonA.Visible = False

        'transfer data
        FirstHalfPlayerScreen.RightToStayA.Text = LabelA.Text

        If LabelA.Text <> "6" Then
            Select Case count
                Case 1
                    Select Case LabelA.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool1.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool1.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool1.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool1.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool1.Text
                    End Select
                Case 2
                    Select Case LabelA.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool2.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool2.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool2.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool2.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool2.Text
                    End Select
                Case 3
                    Select Case LabelA.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool3.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool3.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool3.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool3.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool3.Text
                    End Select
                Case 4
                    Select Case LabelA.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool4.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool4.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool4.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool4.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool4.Text
                    End Select
                Case 5
                    Select Case LabelA.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool5.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool5.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool5.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool5.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool5.Text
                    End Select
                Case 6
                    Select Case LabelA.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool6.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool6.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool6.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool6.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool6.Text
                    End Select
            End Select
        End If

        'enable MasterButton
        MasterButton.Enabled = True
    End Sub

    Private Sub ButtonB_Click(sender As Object, e As EventArgs) Handles ButtonB.Click
        'add one to button count
        buttonCount += 1

        'hide button
        ButtonB.Visible = False

        'transfer data
        FirstHalfPlayerScreen.RightToStayB.Text = LabelB.Text

        If LabelB.Text <> "6" Then
            Select Case count
                Case 1
                    Select Case LabelB.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool1.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool1.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool1.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool1.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool1.Text
                    End Select
                Case 2
                    Select Case LabelB.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool2.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool2.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool2.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool2.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool2.Text
                    End Select
                Case 3
                    Select Case LabelB.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool3.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool3.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool3.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool3.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool3.Text
                    End Select
                Case 4
                    Select Case LabelB.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool4.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool4.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool4.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool4.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool4.Text
                    End Select
                Case 5
                    Select Case LabelB.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool5.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool5.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool5.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool5.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool5.Text
                    End Select
                Case 6
                    Select Case LabelB.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool6.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool6.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool6.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool6.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool6.Text
                    End Select
            End Select
        End If

        'enable MasterButton
        MasterButton.Enabled = True
    End Sub

    Private Sub ButtonC_Click(sender As Object, e As EventArgs) Handles ButtonC.Click
        'add one to button count
        buttonCount += 1

        'hide button
        ButtonC.Visible = False

        'transfer data
        FirstHalfPlayerScreen.RightToStayC.Text = LabelC.Text

        If LabelC.Text <> "6" Then
            Select Case count
                Case 1
                    Select Case LabelC.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool1.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool1.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool1.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool1.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool1.Text
                    End Select
                Case 2
                    Select Case LabelC.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool2.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool2.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool2.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool2.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool2.Text
                    End Select
                Case 3
                    Select Case LabelC.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool3.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool3.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool3.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool3.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool3.Text
                    End Select
                Case 4
                    Select Case LabelC.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool4.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool4.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool4.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool4.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool4.Text
                    End Select
                Case 5
                    Select Case LabelC.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool5.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool5.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool5.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool5.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool5.Text
                    End Select
                Case 6
                    Select Case LabelC.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool6.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool6.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool6.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool6.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool6.Text
                    End Select
            End Select
        End If

        'enable MasterButton
        MasterButton.Enabled = True
    End Sub

    Private Sub ButtonD_Click(sender As Object, e As EventArgs) Handles ButtonD.Click
        'add one to button count
        buttonCount += 1

        'hide button
        ButtonD.Visible = False

        'transfer data
        FirstHalfPlayerScreen.RightToStayD.Text = LabelD.Text

        If LabelD.Text <> "6" Then
            Select Case count
                Case 1
                    Select Case LabelD.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool1.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool1.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool1.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool1.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool1.Text
                    End Select
                Case 2
                    Select Case LabelD.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool2.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool2.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool2.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool2.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool2.Text
                    End Select
                Case 3
                    Select Case LabelD.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool3.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool3.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool3.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool3.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool3.Text
                    End Select
                Case 4
                    Select Case LabelD.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool4.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool4.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool4.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool4.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool4.Text
                    End Select
                Case 5
                    Select Case LabelD.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool5.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool5.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool5.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool5.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool5.Text
                    End Select
                Case 6
                    Select Case LabelD.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool6.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool6.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool6.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool6.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool6.Text
                    End Select
            End Select
        End If

        'enable MasterButton
        MasterButton.Enabled = True
    End Sub

    Private Sub ButtonE_Click(sender As Object, e As EventArgs) Handles ButtonE.Click
        'add one to button count
        buttonCount += 1

        'hide button
        ButtonE.Visible = False

        'transfer data
        FirstHalfPlayerScreen.RightToStayE.Text = LabelE.Text

        If LabelE.Text <> "6" Then
            Select Case count
                Case 1
                    Select Case LabelE.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool1.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool1.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool1.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool1.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool1.Text
                    End Select
                Case 2
                    Select Case LabelE.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool2.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool2.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool2.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool2.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool2.Text
                    End Select
                Case 3
                    Select Case LabelE.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool3.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool3.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool3.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool3.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool3.Text
                    End Select
                Case 4
                    Select Case LabelE.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool4.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool4.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool4.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool4.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool4.Text
                    End Select
                Case 5
                    Select Case LabelE.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool5.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool5.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool5.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool5.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool5.Text
                    End Select
                Case 6
                    Select Case LabelE.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool6.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool6.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool6.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool6.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool6.Text
                    End Select
            End Select
        End If

        'enable MasterButton
        MasterButton.Enabled = True
    End Sub

    Private Sub ButtonF_Click(sender As Object, e As EventArgs) Handles ButtonF.Click
        'add one to button count
        buttonCount += 1

        'hide button
        ButtonF.Visible = False

        'transfer data
        FirstHalfPlayerScreen.RightToStayF.Text = LabelF.Text

        If LabelF.Text <> "6" Then
            Select Case count
                Case 1
                    Select Case LabelF.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool1.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool1.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool1.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool1.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool1.Text
                    End Select
                Case 2
                    Select Case LabelF.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool2.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool2.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool2.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool2.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool2.Text
                    End Select
                Case 3
                    Select Case LabelF.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool3.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool3.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool3.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool3.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool3.Text
                    End Select
                Case 4
                    Select Case LabelF.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool4.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool4.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool4.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool4.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool4.Text
                    End Select
                Case 5
                    Select Case LabelF.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool5.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool5.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool5.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool5.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool5.Text
                    End Select
                Case 6
                    Select Case LabelF.Text
                        Case "1"
                            FirstHalfPlayerScreen.team(0) = Pool6.Text
                        Case "2"
                            FirstHalfPlayerScreen.team(1) = Pool6.Text
                        Case "3"
                            FirstHalfPlayerScreen.team(2) = Pool6.Text
                        Case "4"
                            FirstHalfPlayerScreen.team(3) = Pool6.Text
                        Case "5"
                            FirstHalfPlayerScreen.team(4) = Pool6.Text
                    End Select
            End Select
        End If

        'enable MasterButton
        MasterButton.Enabled = True
    End Sub
End Class