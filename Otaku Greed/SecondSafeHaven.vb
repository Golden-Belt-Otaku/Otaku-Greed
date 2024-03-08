Public Class SecondSafeHaven
    Private Sub SecondSafeHaven_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer players
        Player1.Text = Questions5and6PlayerScreen.Player1.Text
        Player2.Text = Questions5and6PlayerScreen.Player2.Text
        Player3.Text = Questions5and6PlayerScreen.Player3.Text
        Player4.Text = Questions5and6PlayerScreen.Player4.Text
        Player5.Text = Questions5and6PlayerScreen.Player5.Text

        'play background music
        My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.BackgroundLoop)

        'show Questions7and8PlayerScreen
        Questions7and8PlayerScreen.Show()
    End Sub

    Private Sub PlayOn_Click(sender As Object, e As EventArgs) Handles PlayOn.Click
        'stop audio
        My.Computer.Audio.Stop()

        'terminator3
        Terminator3.Show()

        'hide
        Hide()
    End Sub

    Private Sub EndGame_Click(sender As Object, e As EventArgs) Handles EndGame.Click
        'PostScript
        End

        'hide
        Hide()
    End Sub
End Class