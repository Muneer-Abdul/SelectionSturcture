Public Class Form2
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim type As String

        If RadioButton1.Checked = True Then
            type = "Coffee"
        ElseIf RadioButton2.Checked = True Then
            type = "Tea"
        End If

        Dim size As String

        If RadioButton3.Checked = True Then
            size = "Small"
        ElseIf RadioButton4.Checked = True Then
            size = "Medium"
        ElseIf RadioButton5.Checked = True Then
            size = "Large"
        End If

        lblDisplay.Text = "You ordered a " & size & " " & type
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class