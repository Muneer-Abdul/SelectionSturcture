Public Class Form6
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim edition As String
        Dim price As Double

        If RadioButton1.Checked = True Then
            edition = "Ultimate"
            price = 899.99
        ElseIf RadioButton2.Checked = True Then
            edition = "Professional"
            price = 599.99
        ElseIf RadioButton3.Checked = True Then
            edition = "Student"
            price = 99.99
        End If

        Dim discount As Double = 0
        Dim totalPrice As Double

        If RadioButton4.Checked = True Then
            discount = 0
        ElseIf RadioButton5.Checked = True And RadioButton1.Checked = True Then
            discount = 0.1
            totalPrice = price - (price * discount)
        ElseIf RadioButton6.Checked = True And RadioButton3.Checked = True Then
            discount = 0.2
            totalPrice = price - (price * discount)
        End If


        lblDisplay.Text = "Edition: " & edition & vbCrLf & "Price:
        " & price.ToString("C") & vbCrLf & "Discount: 
        " & (discount * 100).ToString("F0") & "%" & vbCrLf & "Total Price: 
        " & totalPrice.ToString("C")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class