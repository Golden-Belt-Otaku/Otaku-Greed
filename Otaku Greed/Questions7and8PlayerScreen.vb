Public Class Questions7and8PlayerScreen
    Private Sub Questions7and8PlayerScreen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer Player info
        Player1.Text = Questions5and6PlayerScreen.Player1.Text
        Player2.Text = Questions5and6PlayerScreen.Player2.Text
        Player3.Text = Questions5and6PlayerScreen.Player3.Text
        Player4.Text = Questions5and6PlayerScreen.Player4.Text
        Player5.Text = Questions5and6PlayerScreen.Player5.Text

        'Hide Questions5and6PlayerScreen
        Questions5and6PlayerScreen.Hide()
    End Sub
End Class