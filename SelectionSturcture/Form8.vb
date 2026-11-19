Public Class Form8

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        lblDisplay.Text = ""

        Dim intnum As Integer
        intnum = Double.Parse(txtNum.Text)
        For i As Integer = 1 To 10
            Dim result As Integer = intnum * i
            lblDisplay.Text &= intnum & " x " & i & " = " & result & vbCrLf
        Next
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        lblDisplay.Text = ""

        Dim intnum As Integer
        intnum = Double.Parse(txtNum.Text)

        Dim i As Integer = 1
        Do While i <= 10
            Dim result As Integer
            result = intnum * i
            lblDisplay.Text &= intnum & " x " & i & " = " & result & vbCrLf
            i += 1
        Loop
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class