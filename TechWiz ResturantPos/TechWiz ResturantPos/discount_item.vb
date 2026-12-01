Public Class discount_item

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Try


            If Not Val(TextBox1.Text) = 0 Then
                Label9.Text = Val(TextBox1.Text) * Val(price.Text) / 100
                TextBox2.Text = (Val(price.Text) * Val(TextBox1.Text) / 100)
            End If

            TextBox3.Text = Val(price.Text) - (Val(price.Text) * Val(TextBox1.Text) / 100)
            Label6.Text = Val(TextBox3.Text) * Val(qty.Text)
            TextBox4.Text = Val(TextBox2.Text) * Val(qty.Text)
        Catch ex As Exception

        End Try
    End Sub

    'Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
    '    TextBox1.Text = (Val(price.Text) / Val(TextBox2.Text) * 100)
    '    TextBox3.Text = Val(price.Text) - (Val(price.Text) * Val(TextBox1.Text) / 100)
    'End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub
    Sub resest()
        TextBox1.Enabled = True
        CheckBox1.Checked = False
        TextBox1.Text = "0"
        TextBox2.Text = "0"
        TextBox3.Text = "0"
        price.Text = "0"
        name1.Text = ""

    End Sub
    Dim state As String
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not state = "Repair" Then
            If CheckBox1.Checked = True Then
                Dim dataGridViewRow As DataGridViewRow = frmPOS.DataGridView3.SelectedRows(0)

                If Not Val(frmPOS.txtTADiscountPer.Text) = 0 Then
                    dataGridViewRow.Cells(4).Value = TextBox1.Text
                    dataGridViewRow.Cells(5).Value = TextBox4.Text

                Else
                    dataGridViewRow.Cells(4).Value = TextBox1.Text
                    dataGridViewRow.Cells(5).Value = TextBox4.Text
                    If Not Val(TextBox1.Text) = 0 Then
                        dataGridViewRow.Cells(18).Value = TextBox1.Text
                    End If
                End If
                frmPOS.Compute()
                frmPOS.Calc1()
                frmPOS.Clear1()
                frmPOS.Clear2()

                Me.Hide()
            ElseIf CheckBox1.Checked = False Then
                '    If Val(TextBox1.Text) > 50 Then
                '    MsgBox("اقصي نسبة خصم %50  ", MsgBoxStyle.Critical, "Error")
                '    Exit Sub
                'End If
                Dim dataGridViewRow As DataGridViewRow = frmPOS.DataGridView3.SelectedRows(0)
                If Not Val(frmPOS.txtTADiscountPer.Text) = 0 Or Not Val(dataGridViewRow.Cells(14).Value) = 0 Then
                    dataGridViewRow.Cells(4).Value += TextBox1.Text
                    dataGridViewRow.Cells(5).Value += TextBox4.Text
                    If Not Val(TextBox1.Text) = 0 Then
                        dataGridViewRow.Cells(18).Value = TextBox1.Text
                    End If
                Else
                    dataGridViewRow.Cells(4).Value = TextBox1.Text
                    dataGridViewRow.Cells(5).Value = TextBox4.Text
                    If Not Val(TextBox1.Text) = 0 Then
                        dataGridViewRow.Cells(18).Value = TextBox1.Text
                    End If
                End If
                frmPOS.Compute()
                frmPOS.Calc1()
                frmPOS.Clear1()
                frmPOS.Clear2()

                Me.Hide()
            Else
                If CheckBox1.Checked = True Then
                    Dim dataGridViewRow As DataGridViewRow = frmRepairWizard.DataGridView3.SelectedRows(0)

                    If Not Val(frmRepairWizard.txtTADiscountPer.Text) = 0 Then
                        dataGridViewRow.Cells(4).Value = TextBox1.Text
                        dataGridViewRow.Cells(5).Value = TextBox4.Text

                    Else
                        dataGridViewRow.Cells(4).Value = TextBox1.Text
                        dataGridViewRow.Cells(5).Value = TextBox4.Text
                        If Not Val(TextBox1.Text) = 0 Then
                            dataGridViewRow.Cells(18).Value = TextBox1.Text
                        End If
                    End If
                    frmRepairWizard.Compute()
                    frmRepairWizard.Calc1()
                    frmRepairWizard.Clear1()
                    frmRepairWizard.Clear2()

                    Me.Hide()
                ElseIf CheckBox1.Checked = False Then
                    '    If Val(TextBox1.Text) > 50 Then
                    '    MsgBox("اقصي نسبة خصم %50  ", MsgBoxStyle.Critical, "Error")
                    '    Exit Sub
                    'End If
                    Dim dataGridViewRow As DataGridViewRow = frmRepairWizard.DataGridView3.SelectedRows(0)
                    If Not Val(frmRepairWizard.txtTADiscountPer.Text) = 0 Or Not Val(dataGridViewRow.Cells(14).Value) = 0 Then
                        dataGridViewRow.Cells(4).Value += TextBox1.Text
                        dataGridViewRow.Cells(5).Value += TextBox4.Text
                        If Not Val(TextBox1.Text) = 0 Then
                            dataGridViewRow.Cells(18).Value = TextBox1.Text
                        End If
                    Else
                        dataGridViewRow.Cells(4).Value = TextBox1.Text
                        dataGridViewRow.Cells(5).Value = TextBox4.Text
                        If Not Val(TextBox1.Text) = 0 Then
                            dataGridViewRow.Cells(18).Value = TextBox1.Text
                        End If
                    End If
                    frmRepairWizard.Compute()
                    frmRepairWizard.Calc1()
                    frmRepairWizard.Clear1()
                    frmRepairWizard.Clear2()

                    Me.Hide()
                End If
            End If
        End If

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            TextBox1.Text = 100
            TextBox2.Text = Val(price.Text)
            TextBox1.Enabled = False
        ElseIf CheckBox1.Checked = False Then
            TextBox1.Text = 0
            TextBox2.Text = 0
            TextBox1.Enabled = True
        End If


    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
        Try

            Try
                If Not Val(TextBox2.Text) = 0 Then
                    TextBox1.Text = Val(TextBox2.Text) / Val(price.Text) * 100
                End If
            Catch ex As Exception

            End Try



        Catch ex As Exception

        End Try
    End Sub
End Class