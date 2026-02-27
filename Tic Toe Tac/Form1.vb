Imports Guna.UI2.WinForms

Public Class GameForm

    Private currentPlayer As String = "X"
    Private gameOver As Boolean = False
    Private scoreX As Integer = 0
    Private scoreO As Integer = 0
    Private buttons() As Guna2Button

    Private Sub GameForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim tempButtons As New List(Of Guna2Button)
        For i As Integer = 1 To 9
            Dim c() As Control = Me.Controls.Find("btn" & i, True)
            If c.Length > 0 AndAlso TypeOf c(0) Is Guna2Button Then
                tempButtons.Add(DirectCast(c(0), Guna2Button))
            End If
        Next
        buttons = tempButtons.ToArray()
        lblPlayerXScore.Text = scoreX.ToString()
        lblPlayerOScore.Text = scoreO.ToString()

    End Sub

    Private Sub Button_Click(sender As Object, e As EventArgs) Handles btn1.Click, btn2.Click, btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click
        Dim btn As Guna2Button = CType(sender, Guna2Button)

        If currentPlayer = "X" Then
            btn.ForeColor = Color.White
        Else
            btn.ForeColor = Color.Black
        End If

        If currentPlayer = "X" Then
            lblTurn.Text = "Player O's Turn"
        Else
            lblTurn.Text = "Player X's Turn"
        End If

        If btn.Text = "" AndAlso Not gameOver Then
            btn.Text = currentPlayer

            If CheckWinner() Then
                MessageBox.Show("Player " & currentPlayer & " Wins!")
                gameOver = True

                If currentPlayer = "X" Then
                    scoreX += 1
                    lblPlayerXScore.Text = scoreX.ToString()
                Else
                    scoreO += 1
                    lblPlayerOScore.Text = scoreO.ToString()
                End If

            ElseIf IsDraw() Then
                MessageBox.Show("It's a Draw!")
                gameOver = True
            Else
                currentPlayer = If(currentPlayer = "X", "O", "X")
            End If
        End If
    End Sub

    Private Function CheckWinner() As Boolean
        Dim b() As Guna2Button = buttons

        For i As Integer = 0 To 6 Step 3
            If b(i).Text <> "" AndAlso b(i).Text = b(i + 1).Text AndAlso b(i).Text = b(i + 2).Text Then
                Return True
            End If
        Next
        For i As Integer = 0 To 2
            If b(i).Text <> "" AndAlso b(i).Text = b(i + 3).Text AndAlso b(i).Text = b(i + 6).Text Then
                Return True
            End If
        Next
        If b(0).Text <> "" AndAlso b(0).Text = b(4).Text AndAlso b(0).Text = b(8).Text Then Return True
        If b(2).Text <> "" AndAlso b(2).Text = b(4).Text AndAlso b(2).Text = b(6).Text Then Return True
        Return False
    End Function

    Private Function IsDraw() As Boolean
        For Each btn As Guna2Button In buttons
            If btn.Text = "" Then Return False
        Next
        Return True
    End Function

    Private Sub btnResetBoard_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        For Each btn As Guna2Button In buttons
            btn.Text = ""
        Next
        currentPlayer = "X"
        gameOver = False
    End Sub

    Private Sub btnResetAll_Click(sender As Object, e As EventArgs) Handles btnResetAll.Click
        For Each btn As Guna2Button In buttons
            btn.Text = ""
        Next
        currentPlayer = "X"
        gameOver = False
        scoreX = 0
        scoreO = 0
        lblPlayerXScore.Text = scoreX.ToString()
        lblPlayerOScore.Text = scoreO.ToString()
    End Sub

    Private Sub lblTurn_Click(sender As Object, e As EventArgs) Handles lblTurn.Click

    End Sub

    Private Sub Guna2HtmlLabel1_Click(sender As Object, e As EventArgs) Handles Guna2HtmlLabel1.Click

    End Sub
End Class
