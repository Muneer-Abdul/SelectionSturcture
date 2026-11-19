Public Class Form4
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim CablePackage As String
        Dim monthlyCharge As Double

        If RadioButton1.Checked = True Then
            CablePackage = "Basic"
            monthlyCharge = 24.99
        ElseIf RadioButton2.Checked = True Then
            CablePackage = "Silver"
            monthlyCharge = 42.99
        ElseIf RadioButton3.Checked = True Then
            CablePackage = "Gold"
            monthlyCharge = 84.99
        ElseIf RadioButton4.Checked = True Then
            CablePackage = "Diamond"
            monthlyCharge = 99.99
        End If

        Dim additionalFeatures As String

        If CheckBox1.Checked = True Then
            additionalFeatures += "Cinematic Movies channels "
            monthlyCharge += 9.5
        End If

        If CheckBox2.Checked = True Then
            additionalFeatures += "HBI movie channels "
            monthlyCharge += 9.5
        End If

        If CheckBox3.Checked = True Then
            additionalFeatures += "Showtimer movie channels "
            monthlyCharge += 10.5
        End If

        If CheckBox4.Checked = True Then
            additionalFeatures += "Local stations "
            monthlyCharge += 6.0
        End If

        lblDiplay.Text = "Your total is: " & monthlyCharge
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class