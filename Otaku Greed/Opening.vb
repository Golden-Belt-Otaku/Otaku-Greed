Public Class Opening
    Friend players(6) As String 'set players as a string array
    Dim count As Integer = 0 'declare count as Integer

    Private Sub Opening_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'close welcome
        Welcome.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'add one to count
        count += 1

        'check if count is at 7
        If count = 8 Then
            RightToStay.Show()
        Else
            'perform annouce player
            annoucePlayer()
        End If
    End Sub

    Sub annoucePlayer()
        Select Case count
            Case 0
                'play opeining theme
                My.Computer.Audio.Play(My.Resources.Ending_Theme, AudioPlayMode.Background)
            Case 1
                'play theme song
                My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.BackgroundLoop)

                'show opening script
                OpeningScript.Visible = True
            Case 2 To 7
                'show openingscript
                OpeningScript.Visible = True
        End Select
    End Sub

End Class