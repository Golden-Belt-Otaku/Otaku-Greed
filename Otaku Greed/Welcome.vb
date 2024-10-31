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

    Private Sub EnterPlayersFile_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles EnterPlayersFile.FileOk
        'load up players array
        EnterPlayersFile.OpenFile()

        'read the topic file names
        RightToStay.players = IO.File.ReadAllLines(EnterPlayersFile.FileName)

        'show the opening and player windows
        Opening.Show()
        FirstHalfPlayerScreen.Show()
    End Sub
End Class
