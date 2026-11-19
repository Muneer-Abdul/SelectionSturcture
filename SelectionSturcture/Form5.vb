Public Class Form5
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim amountDue As Integer

        If CheckBox1.Checked = True Then
            amountDue += 150
        End If

        If CheckBox2.Checked = True Then
            amountDue += 125
        End If

        If CheckBox3.Checked = True Then
            amountDue += 135
        End If

        lblDisplay.Text = "Amount Due: " & amountDue.ToString("C")
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class
