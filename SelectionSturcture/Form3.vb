Public Class Form3
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim studyMode As String

        If RadioButton1.Checked = True Then
            studyMode = "Face to Face"
        ElseIf RadioButton2.Checked = True Then
            studyMode = "Online"
        ElseIf RadioButton3.Checked = True Then
            studyMode = "Blended"
        End If

        Dim interest As String

        If CheckBox1.Checked = True Then
            interest += "Programming "
        End If

        If CheckBox2.Checked = True Then
            interest += "Networking "
        End If

        If CheckBox3.Checked = True Then
            interest += "Database "
        End If

        If CheckBox4.Checked = True Then
            interest += "Cybersecurity "
        End If

        lblDisplay.Text = "You are interested in " & interest & " and you prefer to study " & studyMode
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        RadioButton3.Checked = False

        CheckBox1.Checked = False
        CheckBox2.Checked = False
        CheckBox3.Checked = False
        CheckBox4.Checked = False

        lblDisplay.Text = ""

        RadioButton1.Focus()
        CheckBox1.Focus()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class