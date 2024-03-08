Public Class Welcome
    Private Sub EnterPlayers_Click(sender As Object, e As EventArgs) Handles EnterPlayers.Click
        EnterPlayersFile.Title = "Player File"
        EnterPlayersFile.Filter = "Text Files|*.txt"

        'show topic open file box
        EnterPlayersFile.ShowDialog()
    End Sub

    Private Sub Quit_Click(sender As Object, e As EventArgs) Handles Quit.Click
        End
    End Sub
End Class
