Public Class Questions5and6PlayerScreen
    Private Sub Questions5and6PlayerScreen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer Player info
        Player1.Text = FirstHalfPlayerScreen.Player1.Text
        Player2.Text = FirstHalfPlayerScreen.Player2.Text
        Player3.Text = FirstHalfPlayerScreen.Player3.Text
        Player4.Text = FirstHalfPlayerScreen.Player4.Text
        Player5.Text = FirstHalfPlayerScreen.Player5.Text

        'Hide FirstHalfPlayerScreen
        FirstHalfPlayerScreen.Hide()
    End Sub
End Class