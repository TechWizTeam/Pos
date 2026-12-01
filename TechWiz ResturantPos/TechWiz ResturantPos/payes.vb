Public Class payes

    Private Sub txtDeliveryCharges_TextChanged(sender As Object, e As EventArgs) Handles txtChargesPer.TextChanged
        Try

            If Not Val(txtChargesPer.Text) = 0 Then
                txtChargesAmt.Text = Val(txtChargesPer.Text) * Val(txtSubtotal.Text) / 100
            End If
            calc()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub PayCount_TextChanged(sender As Object, e As EventArgs) Handles PayCount.TextChanged
        Try
            state = "count"
            calc()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub PayAmt_TextChanged(sender As Object, e As EventArgs) Handles PayAmt.TextChanged
        Try
            state = "amt"
            calc()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtChargesAmt_TextChanged(sender As Object, e As EventArgs) Handles txtChargesAmt.TextChanged
        Try

            If Not Val(txtChargesAmt.Text) = 0 Then
                txtChargesPer.Text = Val(txtChargesAmt.Text) / Val(txtSubtotal.Text) * 100
            End If
            calc()

        Catch ex As Exception

        End Try
    End Sub

    Sub reset()
        txtChargesPer.Text = 10
        FirstPay.Text = 0
        PayCount.Text = 1
        days.Text = 30

    End Sub
    Dim state As String
    Sub calc()

        remAmt.Text = (Val(txtChargesAmt.Text) + Val(txtSubtotal.Text)) - Val(FirstPay.Text)
        If state = "amt" Then
            PayCount.Text = Val(remAmt.Text) / Val(PayAmt.Text)
        ElseIf state = "count" Then
            PayAmt.Text = Val(remAmt.Text) / Val(PayCount.Text)

        End If

    End Sub

    Private Sub FirstPay_TextChanged(sender As Object, e As EventArgs) Handles FirstPay.TextChanged
        calc()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Val(sell_id.Text) = 0 Then
            MsgBox("يجب اختيار ضامن اولا", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If
        Dim result As DialogResult = MessageBox.Show("هل متاكد من حفظ الفاتورة بالتقسيط",
                            "Warning",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.No Then
            Me.Close()
        ElseIf result = DialogResult.Yes Then
            frmPOS.lblPaymentMode1.Text = "تقسيط"
            frmPOS.txtCash1.Text = frmPOS.txtGrandTotal1.Text
            Call frmPOS.btnSave2_Click(sender, e)
            Me.Close()
        End If

    End Sub

    Private Sub days_TextChanged(sender As Object, e As EventArgs) Handles days.TextChanged

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        frmMemberList2.Reset()
        frmMemberList2.state.Text = "sell"
        frmMemberList2.ShowDialog()
    End Sub
End Class