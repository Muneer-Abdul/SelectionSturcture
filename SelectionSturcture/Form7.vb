Imports System.Drawing.Text

Public Class Form7
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim doughnutAmount As Double
        Dim coffeeAmount As Double

        If RadioButton1.Checked Then
            doughnutAmount = 1.05
        ElseIf RadioButton2.Checked Then
            doughnutAmount = 1.05
        ElseIf RadioButton3.Checked Then
            doughnutAmount = 1.25
        ElseIf RadioButton4.Checked Then
            doughnutAmount = 1.5
        Else
            MessageBox.Show("Please select a doughnut type.")
        End If


        If RadioButton5.Checked Then
            coffeeAmount = 0.00
        ElseIf RadioButton6.Checked Then
            coffeeAmount = 1.5
        ElseIf RadioButton7.Checked Then
            coffeeAmount = 2.75
        Else
            MessageBox.Show("Please select a coffee type.")
        End If

        CalculateTotal(doughnutAmount, coffeeAmount)
        lblDisplaySalesTax.Text = GetSalesTax(doughnutAmount + coffeeAmount).ToString("F2")
        lblDisplayTotalDue.Text = (doughnutAmount + coffeeAmount + GetSalesTax(doughnutAmount + coffeeAmount)).ToString("F2")

    End Sub

    Private Sub CalculateTotal(ByVal doughnutAmount As Double, ByVal coffeeAmount As Double)
        Dim totalAmount As Double = doughnutAmount + coffeeAmount
        lblDisplaySubTotal.Text = ("Total Amount: $" & totalAmount.ToString("F2"))
    End Sub

    Private Function GetSalesTax(ByVal subtotal As Double) As Double
        Dim salesTaxRate As Double = 0.06 ' 6% sales tax
        Return subtotal * salesTaxRate
    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class