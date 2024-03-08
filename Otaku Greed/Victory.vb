Public Class Victory
    Private Sub Victory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer players
        Player1.Text = Questions7and8PlayerScreen.Player1.Text
        Player2.Text = Questions7and8PlayerScreen.Player2.Text
        Player3.Text = Questions7and8PlayerScreen.Player3.Text
        Player4.Text = Questions7and8PlayerScreen.Player4.Text
        Player5.Text = Questions7and8PlayerScreen.Player5.Text

        'play background music
        My.Computer.Audio.Play(My.Resources.Background_Music, AudioPlayMode.Background)
    End Sub

    Private Sub PlayOn_Click(sender As Object, e As EventArgs) Handles PlayOn.Click
        'play ending theme
        My.Computer.Audio.Play(My.Resources.Ending_Theme, AudioPlayMode.WaitToComplete)

        'end  the game
        End
    End Sub
End Class