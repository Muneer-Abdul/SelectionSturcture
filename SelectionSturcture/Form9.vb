Public Class Form9
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        lblDisplay.Text = ""
        Dim arrNum() As Integer = {10, 10, 80, 7, 61, 5, 43, 33, 26, 13}
        Dim i As Integer = 1
        Do While i <= arrNum.Length
            lblDisplay.Text &= "Element " & i & " = " & arrNum(i - 1) & vbCrLf
            i += 1
        Loop
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        lblDisplay.Text = ""
        Dim arrNum() As Integer = {10, 10, 80, 7, 61, 5, 43, 33, 26, 13}
        Dim i As Integer = 1
        Do Until i > arrNum.Length
            lblDisplay.Text &= "Element " & i & " = " & arrNum(i - 1) & vbCrLf
            i += 1
        Loop
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        lblDisplay.Text = ""
        Dim arrNum() As Integer = {10, 10, 80, 7, 61, 5, 43, 33, 26, 13}
        Dim i As Integer = 1

        Do
            lblDisplay.Text &= "Element " & i & " = " & arrNum(i - 1) & vbCrLf
            i += 1
        Loop While i <= arrNum.Length
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        lblDisplay.Text = ""
        Dim arrNum() As Integer = {10, 10, 80, 7, 61, 5, 43, 33, 26, 13}
        Dim i As Integer = 1

        Do
            lblDisplay.Text &= "Element " & i & " = " & arrNum(i - 1) & vbCrLf
            i += 1
        Loop Until i > arrNum.Length
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        lblDisplay.Text = ""
        Dim arrNum() As Integer = {10, 10, 80, 7, 61, 5, 43, 33, 26, 13}

        For i As Integer = 1 To arrNum.Length
            lblDisplay.Text &= "Element " & i & " = " & arrNum(i - 1) & vbCrLf
        Next
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub
End Class