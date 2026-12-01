Imports System.Runtime.CompilerServices
Imports Microsoft.VisualBasic.CompilerServices

Public Class frmChangeRate
    Dim sign_Indicator As Integer = 0
    Dim variable1 As Double
    Dim variable2 As Double
    Dim fl As Boolean = False
    Dim s, x As String
    Public price As String
    Sub reset()
        txtRate.Text = ""
    End Sub
    Private Sub btnOkay_Click(sender As System.Object, e As System.EventArgs) Handles btnOkay.Click
        If Val(txtRate.Text) < Val(price) Then
            MsgBox("لا يمكن تغير السعر لسعر اقل من السعر الحالى استعمل خيار الخصم لتقليل السعر ", MsgBoxStyle.Critical, "Error")
            Me.Hide()
            Exit Sub
        End If
        If Val(txtRate.Text) <= Val(0) Then
            MsgBox("لايمكن تغير السعر الى صفر ", MsgBoxStyle.Critical, "Error")
            Me.Hide()
            Exit Sub
        End If
        Dim flag3 As Boolean = frmPOS.DataGridView3.Rows.Count > 0
        If flag3 Then
            MyBase.Hide()
            Dim dataGridViewRow As DataGridViewRow = frmPOS.DataGridView3.SelectedRows(0)
            frmPOS.txtFoodName.Text = dataGridViewRow.Cells(0).Value.ToString()
            frmPOS.txtRate_Food.Text = Val(txtRate.Text)
            frmPOS.txtQty_Food.Text = dataGridViewRow.Cells(2).Value.ToString()
            frmPOS.txtAmt_Food.Text = dataGridViewRow.Cells(3).Value.ToString()
            frmPOS.txtDiscountPer_Food.Text = dataGridViewRow.Cells(4).Value.ToString()
            frmPOS.txtDiscountAmount_Food.Text = dataGridViewRow.Cells(5).Value.ToString()
            frmPOS.txtServiceTaxPer_Food.Text = dataGridViewRow.Cells(6).Value.ToString()
            frmPOS.txtServiceTaxAmount_Food.Text = dataGridViewRow.Cells(7).Value.ToString()
            frmPOS.txtVATPer_Food.Text = dataGridViewRow.Cells(8).Value.ToString()
            frmPOS.txtVATAmt_Food.Text = dataGridViewRow.Cells(9).Value.ToString()
            frmPOS.txtSCPer.Text = dataGridViewRow.Cells(10).Value.ToString()
            frmPOS.txtSCAmount.Text = dataGridViewRow.Cells(11).Value.ToString()
            frmPOS.txtTotalAmt_Food.Text = dataGridViewRow.Cells(12).Value.ToString()
            frmPOS.txtTempDiscountPer.Text = dataGridViewRow.Cells(14).Value.ToString()
            frmPOS.price.Text = dataGridViewRow.Cells(15).Value.ToString()
            frmPOS.txtCategory_Food.Text = dataGridViewRow.Cells(16).Value.ToString()
            frmPOS.TextBox13.Text = dataGridViewRow.Cells(17).Value.ToString()

            Dim flag12 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(18).Value, "", False)
            If flag12 Then
                ModClasses.cmd.Parameters.AddWithValue("@d15", "")
            Else
                frmPOS.Label50.Text = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(18).Value)
            End If
            '   frmPOS.ImeiC = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(19).Value)
        End If
        frmPOS.Compute()
        Try
            For Each obj As Object In frmPOS.DataGridView3.SelectedRows
                Dim dataGridViewRow2 As DataGridViewRow = CType(obj, DataGridViewRow)
                frmPOS.DataGridView3.Rows.Remove(dataGridViewRow2)
            Next
        Finally
            Dim enumerator As IEnumerator
            If TypeOf enumerator Is IDisposable Then
                TryCast(enumerator, IDisposable).Dispose()
            End If
        End Try

        frmPOS.DataGridView3.Rows.Add(New Object() {frmPOS.txtFoodName.Text, Conversion.Val(frmPOS.txtRate_Food.Text), Conversion.Val(frmPOS.txtQty_Food.Text), Conversion.Val(frmPOS.txtAmt_Food.Text), Conversion.Val(frmPOS.txtDiscountPer_Food.Text), Conversion.Val(frmPOS.txtDiscountAmount_Food.Text), Conversion.Val(frmPOS.txtServiceTaxPer_Food.Text), Conversion.Val(frmPOS.txtServiceTaxAmount_Food.Text), Conversion.Val(frmPOS.txtVATPer_Food.Text), Conversion.Val(frmPOS.txtVATAmt_Food.Text), Conversion.Val(frmPOS.txtSCPer.Text), Conversion.Val(frmPOS.txtSCAmount.Text), Conversion.Val(frmPOS.txtTotalAmt_Food.Text), Me.txtNotes.Text, Conversion.Val(frmPOS.txtTempDiscountPer.Text), Conversion.Val(frmPOS.price.Text), frmPOS.txtCategory_Food.Text, Val(frmPOS.TextBox13.Text), frmPOS.Label50.Text})

        Dim value As Double = frmPOS.GrandTotal_Food2()
        value = Math.Round(value, 2)
        frmPOS.lblBalance1.Text = Conversions.ToString(value)
        frmPOS.txtSubTotal1.Text = Conversions.ToString(value)
        frmPOS.Calc1()
        frmPOS.fillCurrencyTA()
        frmPOS.Clear1()
        frmPOS.Clear2()
        frmPOS.DataGridView3.ClearSelection()

    End Sub

    Private Sub txtRate_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtRate.KeyPress
        Dim keyChar = e.KeyChar

        If Char.IsControl(keyChar) Then
            'Allow all control characters.
        ElseIf Char.IsDigit(keyChar) OrElse keyChar = "."c Then
            Dim text = Me.txtRate.Text
            Dim selectionStart = Me.txtRate.SelectionStart
            Dim selectionLength = Me.txtRate.SelectionLength

            text = text.Substring(0, selectionStart) & keyChar & text.Substring(selectionStart + selectionLength)

            If Integer.TryParse(text, New Integer) AndAlso text.Length > 16 Then
                'Reject an integer that is longer than 16 digits.
                e.Handled = True
            ElseIf Double.TryParse(text, New Double) AndAlso text.IndexOf("."c) < text.Length - 3 Then
                'Reject a real number with two many decimal places.
                e.Handled = False
            End If
        Else
            'Reject all other characters.
            e.Handled = True
        End If
    End Sub

    Private Sub frmChangeRate_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnTA1_Click(sender As System.Object, e As System.EventArgs) Handles btnTA1.Click
        If sign_Indicator = 0 Then
            txtRate.Text = txtRate.Text + Convert.ToString(1)
        ElseIf sign_Indicator = 1 Then
            txtRate.Text = Convert.ToString(1)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA2_Click(sender As System.Object, e As System.EventArgs) Handles btnTA2.Click
        If sign_Indicator = 0 Then
            txtRate.Text = txtRate.Text + Convert.ToString(2)
        ElseIf sign_Indicator = 1 Then
            txtRate.Text = Convert.ToString(2)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA3_Click(sender As System.Object, e As System.EventArgs) Handles btnTA3.Click
        If sign_Indicator = 0 Then
            txtRate.Text = txtRate.Text + Convert.ToString(3)
        ElseIf sign_Indicator = 1 Then
            txtRate.Text = Convert.ToString(3)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA4_Click(sender As System.Object, e As System.EventArgs) Handles btnTA4.Click
        If sign_Indicator = 0 Then
            txtRate.Text = txtRate.Text + Convert.ToString(4)
        ElseIf sign_Indicator = 1 Then
            txtRate.Text = Convert.ToString(4)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA5_Click(sender As System.Object, e As System.EventArgs) Handles btnTA5.Click
        If sign_Indicator = 0 Then
            txtRate.Text = txtRate.Text + Convert.ToString(5)
        ElseIf sign_Indicator = 1 Then
            txtRate.Text = Convert.ToString(5)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA6_Click(sender As System.Object, e As System.EventArgs) Handles btnTA6.Click
        If sign_Indicator = 0 Then
            txtRate.Text = txtRate.Text + Convert.ToString(6)
        ElseIf sign_Indicator = 1 Then
            txtRate.Text = Convert.ToString(6)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA7_Click(sender As System.Object, e As System.EventArgs) Handles btnTA7.Click
        If sign_Indicator = 0 Then
            txtRate.Text = txtRate.Text + Convert.ToString(7)
        ElseIf sign_Indicator = 1 Then
            txtRate.Text = Convert.ToString(7)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA8_Click(sender As System.Object, e As System.EventArgs) Handles btnTA8.Click
        If sign_Indicator = 0 Then
            txtRate.Text = txtRate.Text + Convert.ToString(8)
        ElseIf sign_Indicator = 1 Then
            txtRate.Text = Convert.ToString(8)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA9_Click(sender As System.Object, e As System.EventArgs) Handles btnTA9.Click
        If sign_Indicator = 0 Then
            txtRate.Text = txtRate.Text + Convert.ToString(9)
        ElseIf sign_Indicator = 1 Then
            txtRate.Text = Convert.ToString(9)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTAComma_Click(sender As System.Object, e As System.EventArgs) Handles btnTAComma.Click
        Dim i As Integer = 0
        Dim chr As Char = ControlChars.NullChar
        Dim decimal_Indicator As Integer = 0
        Dim l As Integer = txtRate.Text.Length - 1
        If sign_Indicator <> 1 Then
            For i = 0 To l
                chr = txtRate.Text(i)
                If chr = "."c Then
                    decimal_Indicator = 1
                End If
            Next

            If decimal_Indicator <> 1 Then
                txtRate.Text = txtRate.Text + Convert.ToString(".")
            End If
        End If
    End Sub

    Private Sub btnTA0_Click(sender As System.Object, e As System.EventArgs) Handles btnTA0.Click
        If sign_Indicator = 0 Then
            txtRate.Text = txtRate.Text + Convert.ToString(0)
        ElseIf sign_Indicator = 1 Then
            txtRate.Text = Convert.ToString(0)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTAx_Click(sender As System.Object, e As System.EventArgs) Handles btnTAx.Click
        s = txtRate.Text
        Dim l As Integer = s.Length
        For i As Integer = 0 To l - 2
            x += s(i)
        Next
        txtRate.Text = x
        x = ""
    End Sub

    Private Sub txtRate_TextChanged(sender As Object, e As EventArgs) Handles txtRate.TextChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub btnClear_Click(sender As System.Object, e As System.EventArgs) Handles btnClear.Click
        txtRate.Text = ""
    End Sub

End Class