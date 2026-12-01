Imports System
Imports System.Collections
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmChangeQty
    Dim sign_Indicator As Integer = 0
    Dim variable1 As Double
    Dim variable2 As Double
    Dim fl As Boolean = False
    Dim s, x As String
    Private Sub btnOkay_Click(sender As System.Object, e As System.EventArgs) Handles btnOkay.Click
        Try
            Dim flag As Boolean = Operators.CompareString(Me.txtQty.Text, "", False) = 0
            If flag Then
                MessageBox.Show("Please enter the quantity", "Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.txtQty.Focus()
            Else
                Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "Takeaway", False) = 0
                If flag2 Then
                    Dim flag3 As Boolean = frmPOS.DataGridView3.Rows.Count > 0
                    If flag3 Then
                        MyBase.Hide()
                        Dim dataGridViewRow As DataGridViewRow = frmPOS.DataGridView3.SelectedRows(0)
                        frmPOS.txtFoodName.Text = dataGridViewRow.Cells(0).Value.ToString()
                        frmPOS.txtRate_Food.Text = dataGridViewRow.Cells(1).Value.ToString()
                        frmPOS.txtQty_Food.Text = Conversions.ToString(Conversion.Val(Me.txtQty.Text))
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
                        frmPOS.txtQty_Food.Text = Conversions.ToString(Conversion.Val(Me.txtQty.Text))
                        frmPOS.TextBox13.Text = Val(dataGridViewRow.Cells(16).Value.ToString()) - Val(txtQty.Text)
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


                    frmPOS.DataGridView3.Rows.Add(New Object() {frmPOS.txtFoodName.Text, Conversion.Val(frmPOS.txtRate_Food.Text), Conversion.Val(frmPOS.txtQty_Food.Text), Conversion.Val(frmPOS.txtAmt_Food.Text), Conversion.Val(frmPOS.txtDiscountPer_Food.Text), Conversion.Val(frmPOS.txtDiscountAmount_Food.Text), Conversion.Val(frmPOS.txtServiceTaxPer_Food.Text), Conversion.Val(frmPOS.txtServiceTaxAmount_Food.Text), Conversion.Val(frmPOS.txtVATPer_Food.Text), Conversion.Val(frmPOS.txtVATAmt_Food.Text), Conversion.Val(frmPOS.txtSCPer.Text), Conversion.Val(frmPOS.txtSCAmount.Text), Conversion.Val(frmPOS.txtTotalAmt_Food.Text), Me.txtNotes.Text, Conversion.Val(frmPOS.txtDiscountPer_Food.Text), Conversion.Val(frmPOS.price.Text), frmPOS.txtCategory_Food.Text, Val(frmPOS.TextBox13.Text)})

                    Dim value As Double = frmPOS.GrandTotal_Food2()
                    value = Math.Round(value, 2)
                    frmPOS.lblBalance1.Text = Conversions.ToString(value)
                    frmPOS.txtSubTotal1.Text = Conversions.ToString(value)
                    frmPOS.Calc1()
                    frmPOS.fillCurrencyTA()
                    frmPOS.Clear1()
                    frmPOS.Clear2()
                    frmPOS.DataGridView3.ClearSelection()
                    frmPOS.txtTADiscountPer.Text = Me.txtQ.Text
                    Me.txtQty.Text = ""
                    Me.txtQ.Text = ""
                    Me.txtNotes.Text = ""
                End If


                Dim flag22 As Boolean = Operators.CompareString(Me.lblSet.Text, "Repair", False) = 0
                If flag22 Then
                    Dim flag3 As Boolean = frmRepairWizard.DataGridView3.Rows.Count > 0
                    If flag3 Then
                        MyBase.Hide()
                        Dim dataGridViewRow As DataGridViewRow = frmRepairWizard.DataGridView3.SelectedRows(0)
                        frmRepairWizard.txtFoodName.Text = dataGridViewRow.Cells(0).Value.ToString()
                        frmRepairWizard.txtRate_Food.Text = dataGridViewRow.Cells(1).Value.ToString()
                        frmRepairWizard.txtQty_Food.Text = Conversions.ToString(Conversion.Val(Me.txtQty.Text))
                        frmRepairWizard.txtAmt_Food.Text = dataGridViewRow.Cells(3).Value.ToString()
                        frmRepairWizard.txtDiscountPer_Food.Text = dataGridViewRow.Cells(4).Value.ToString()
                        frmRepairWizard.txtDiscountAmount_Food.Text = dataGridViewRow.Cells(5).Value.ToString()
                        frmRepairWizard.txtServiceTaxPer_Food.Text = dataGridViewRow.Cells(6).Value.ToString()
                        frmRepairWizard.txtServiceTaxAmount_Food.Text = dataGridViewRow.Cells(7).Value.ToString()
                        frmRepairWizard.txtVATPer_Food.Text = dataGridViewRow.Cells(8).Value.ToString()
                        frmRepairWizard.txtVATAmt_Food.Text = dataGridViewRow.Cells(9).Value.ToString()
                        frmRepairWizard.txtSCPer.Text = dataGridViewRow.Cells(10).Value.ToString()
                        frmRepairWizard.txtSCAmount.Text = dataGridViewRow.Cells(11).Value.ToString()
                        frmRepairWizard.txtTotalAmt_Food.Text = dataGridViewRow.Cells(12).Value.ToString()
                        frmRepairWizard.txtTempDiscountPer.Text = dataGridViewRow.Cells(14).Value.ToString()
                        frmRepairWizard.price.Text = dataGridViewRow.Cells(15).Value.ToString()
                        frmRepairWizard.txtCategory_Food.Text = dataGridViewRow.Cells(16).Value.ToString()
                        frmRepairWizard.txtQty_Food.Text = Conversions.ToString(Conversion.Val(Me.txtQty.Text))
                        frmRepairWizard.TextBox13.Text = Val(dataGridViewRow.Cells(16).Value.ToString()) - Val(txtQty.Text)
                    End If
                    frmRepairWizard.Compute()
                    Try
                        For Each obj As Object In frmRepairWizard.DataGridView3.SelectedRows
                            Dim dataGridViewRow2 As DataGridViewRow = CType(obj, DataGridViewRow)
                            frmRepairWizard.DataGridView3.Rows.Remove(dataGridViewRow2)
                        Next
                    Finally
                        Dim enumerator As IEnumerator
                        If TypeOf enumerator Is IDisposable Then
                            TryCast(enumerator, IDisposable).Dispose()
                        End If
                    End Try


                    frmRepairWizard.DataGridView3.Rows.Add(New Object() {frmRepairWizard.txtFoodName.Text, Conversion.Val(frmRepairWizard.txtRate_Food.Text), Conversion.Val(frmRepairWizard.txtQty_Food.Text), Conversion.Val(frmRepairWizard.txtAmt_Food.Text), Conversion.Val(frmRepairWizard.txtDiscountPer_Food.Text), Conversion.Val(frmRepairWizard.txtDiscountAmount_Food.Text), Conversion.Val(frmRepairWizard.txtServiceTaxPer_Food.Text), Conversion.Val(frmRepairWizard.txtServiceTaxAmount_Food.Text), Conversion.Val(frmRepairWizard.txtVATPer_Food.Text), Conversion.Val(frmRepairWizard.txtVATAmt_Food.Text), Conversion.Val(frmRepairWizard.txtSCPer.Text), Conversion.Val(frmRepairWizard.txtSCAmount.Text), Conversion.Val(frmRepairWizard.txtTotalAmt_Food.Text), Me.txtNotes.Text, Conversion.Val(frmRepairWizard.txtDiscountPer_Food.Text), Conversion.Val(frmRepairWizard.price.Text), frmRepairWizard.txtCategory_Food.Text, Val(frmRepairWizard.TextBox13.Text)})

                    Dim value As Double = frmRepairWizard.GrandTotal_Food2()
                    value = Math.Round(value, 2)
                    frmRepairWizard.lblBalance1.Text = Conversions.ToString(value)
                    frmRepairWizard.txtSubTotal1.Text = Conversions.ToString(value)
                    frmRepairWizard.Calc1()
                    frmRepairWizard.fillCurrencyTA()
                    frmRepairWizard.Clear1()
                    frmRepairWizard.Clear2()
                    frmRepairWizard.DataGridView3.ClearSelection()
                    frmRepairWizard.txtTADiscountPer.Text = Me.txtQ.Text
                    Me.txtQty.Text = ""
                    Me.txtQ.Text = ""
                    Me.txtNotes.Text = ""
                End If

                Dim flag4 As Boolean = Operators.CompareString(Me.lblSet.Text, "Express Billing", False) = 0
                If flag4 Then
                    Dim flag5 As Boolean = frmPOS.DataGridView5.Rows.Count > 0
                    If flag5 Then
                        MyBase.Hide()
                        Dim dataGridViewRow3 As DataGridViewRow = frmPOS.DataGridView5.SelectedRows(0)
                        frmPOS.txtFoodName.Text = dataGridViewRow3.Cells(0).Value.ToString()
                        frmPOS.txtRate_Food.Text = dataGridViewRow3.Cells(1).Value.ToString()
                        frmPOS.txtQty_Food.Text = Conversions.ToString(Conversion.Val(Me.txtQty.Text))
                        frmPOS.txtAmt_Food.Text = dataGridViewRow3.Cells(3).Value.ToString()
                        frmPOS.txtDiscountPer_Food.Text = dataGridViewRow3.Cells(4).Value.ToString()
                        frmPOS.txtDiscountAmount_Food.Text = dataGridViewRow3.Cells(5).Value.ToString()
                        frmPOS.txtServiceTaxPer_Food.Text = dataGridViewRow3.Cells(6).Value.ToString()
                        frmPOS.txtServiceTaxAmount_Food.Text = dataGridViewRow3.Cells(7).Value.ToString()
                        frmPOS.txtVATPer_Food.Text = dataGridViewRow3.Cells(8).Value.ToString()
                        frmPOS.txtVATAmt_Food.Text = dataGridViewRow3.Cells(9).Value.ToString()
                        frmPOS.txtSCPer.Text = dataGridViewRow3.Cells(10).Value.ToString()
                        frmPOS.txtSCAmount.Text = dataGridViewRow3.Cells(11).Value.ToString()
                        frmPOS.txtTotalAmt_Food.Text = dataGridViewRow3.Cells(12).Value.ToString()
                        frmPOS.txtTempDiscountPer.Text = dataGridViewRow3.Cells(14).Value.ToString()
                    End If
                    frmPOS.Compute()
                    Try
                        For Each obj2 As Object In frmPOS.DataGridView5.SelectedRows
                            Dim dataGridViewRow4 As DataGridViewRow = CType(obj2, DataGridViewRow)
                            frmPOS.DataGridView5.Rows.Remove(dataGridViewRow4)
                        Next
                    Finally
                        Dim enumerator2 As IEnumerator
                        If TypeOf enumerator2 Is IDisposable Then
                            TryCast(enumerator2, IDisposable).Dispose()
                        End If
                    End Try
                    frmPOS.DataGridView5.Rows.Add(New Object() {frmPOS.txtFoodName.Text, Conversion.Val(frmPOS.txtRate_Food.Text), Conversion.Val(frmPOS.txtQty_Food.Text), Conversion.Val(frmPOS.txtAmt_Food.Text), Conversion.Val(frmPOS.txtDiscountPer_Food.Text), Conversion.Val(frmPOS.txtDiscountAmount_Food.Text), Conversion.Val(frmPOS.txtServiceTaxPer_Food.Text), Conversion.Val(frmPOS.txtServiceTaxAmount_Food.Text), Conversion.Val(frmPOS.txtVATPer_Food.Text), Conversion.Val(frmPOS.txtVATAmt_Food.Text), Conversion.Val(frmPOS.txtSCPer.Text), Conversion.Val(frmPOS.txtSCAmount.Text), Conversion.Val(frmPOS.txtTotalAmt_Food.Text), Me.txtNotes.Text, Conversion.Val(frmPOS.txtTempDiscountPer.Text)})
                    Dim value2 As Double = frmPOS.GrandTotal_Food4()
                    value2 = Math.Round(value2, 2)
                    frmPOS.lblBalance3.Text = Conversions.ToString(value2)
                    frmPOS.txtGrandTotal3.Text = Conversions.ToString(value2)
                    frmPOS.Calc3()
                    frmPOS.fillCurrencyEB()
                    frmPOS.Clear1()
                    frmPOS.Clear4()
                    frmPOS.DataGridView5.ClearSelection()
                    frmPOS.txtEBDiscountPer.Text = Me.txtQ.Text
                    Me.txtQty.Text = ""
                    Me.txtQ.Text = ""
                    Me.txtNotes.Text = ""
                End If
                Dim flag6 As Boolean = Operators.CompareString(Me.lblSet.Text, "Home Delivery", False) = 0
                If flag6 Then
                    Dim flag7 As Boolean = frmPOS.DataGridView4.Rows.Count > 0
                    If flag7 Then
                        MyBase.Hide()
                        Dim dataGridViewRow5 As DataGridViewRow = frmPOS.DataGridView4.SelectedRows(0)
                        frmPOS.txtFoodName.Text = dataGridViewRow5.Cells(0).Value.ToString()
                        frmPOS.txtRate_Food.Text = dataGridViewRow5.Cells(1).Value.ToString()
                        frmPOS.txtQty_Food.Text = Conversions.ToString(Conversion.Val(Me.txtQty.Text))
                        frmPOS.txtAmt_Food.Text = dataGridViewRow5.Cells(3).Value.ToString()
                        frmPOS.txtDiscountPer_Food.Text = dataGridViewRow5.Cells(4).Value.ToString()
                        frmPOS.txtDiscountAmount_Food.Text = dataGridViewRow5.Cells(5).Value.ToString()
                        frmPOS.txtServiceTaxPer_Food.Text = dataGridViewRow5.Cells(6).Value.ToString()
                        frmPOS.txtServiceTaxAmount_Food.Text = dataGridViewRow5.Cells(7).Value.ToString()
                        frmPOS.txtVATPer_Food.Text = dataGridViewRow5.Cells(8).Value.ToString()
                        frmPOS.txtVATAmt_Food.Text = dataGridViewRow5.Cells(9).Value.ToString()
                        frmPOS.txtSCPer.Text = dataGridViewRow5.Cells(10).Value.ToString()
                        frmPOS.txtSCAmount.Text = dataGridViewRow5.Cells(11).Value.ToString()
                        frmPOS.txtTotalAmt_Food.Text = dataGridViewRow5.Cells(12).Value.ToString()
                        frmPOS.txtTempDiscountPer.Text = dataGridViewRow5.Cells(14).Value.ToString()
                    End If
                    frmPOS.Compute()
                    Try
                        For Each obj3 As Object In frmPOS.DataGridView4.SelectedRows
                            Dim dataGridViewRow6 As DataGridViewRow = CType(obj3, DataGridViewRow)
                            frmPOS.DataGridView4.Rows.Remove(dataGridViewRow6)
                        Next
                    Finally
                        Dim enumerator3 As IEnumerator
                        If TypeOf enumerator3 Is IDisposable Then
                            TryCast(enumerator3, IDisposable).Dispose()
                        End If
                    End Try
                    frmPOS.DataGridView4.Rows.Add(New Object() {frmPOS.txtFoodName.Text, Conversion.Val(frmPOS.txtRate_Food.Text), Conversion.Val(frmPOS.txtQty_Food.Text), Conversion.Val(frmPOS.txtAmt_Food.Text), Conversion.Val(frmPOS.txtDiscountPer_Food.Text), Conversion.Val(frmPOS.txtDiscountAmount_Food.Text), Conversion.Val(frmPOS.txtServiceTaxPer_Food.Text), Conversion.Val(frmPOS.txtServiceTaxAmount_Food.Text), Conversion.Val(frmPOS.txtVATPer_Food.Text), Conversion.Val(frmPOS.txtVATAmt_Food.Text), Conversion.Val(frmPOS.txtSCPer.Text), Conversion.Val(frmPOS.txtSCAmount.Text), Conversion.Val(frmPOS.txtTotalAmt_Food.Text), Me.txtNotes.Text, Conversion.Val(frmPOS.txtTempDiscountPer.Text)})
                    Dim value3 As Double = frmPOS.GrandTotal_Food3()
                    value3 = Math.Round(value3, 2)
                    frmPOS.lblBalance2.Text = Conversions.ToString(value3)
                    frmPOS.txtSubTotal.Text = Conversions.ToString(value3)
                    frmPOS.Calc2()
                    frmPOS.Clear1()
                    frmPOS.Clear3()
                    frmPOS.DataGridView4.ClearSelection()
                    frmPOS.txtHDDiscountPer.Text = Me.txtQ.Text
                    Me.txtQty.Text = ""
                    Me.txtQ.Text = ""
                    Me.txtNotes.Text = ""
                End If
                Dim flag8 As Boolean = Operators.CompareString(Me.lblSet.Text, "KOT", False) = 0
                If flag8 Then
                    Dim flag9 As Boolean = frmPOS.DataGridView1.Rows.Count > 0
                    If flag9 Then
                        MyBase.Hide()
                        Dim dataGridViewRow7 As DataGridViewRow = frmPOS.DataGridView1.SelectedRows(0)
                        frmPOS.txtFoodName.Text = dataGridViewRow7.Cells(0).Value.ToString()
                        frmPOS.txtRate_Food.Text = dataGridViewRow7.Cells(1).Value.ToString()
                        frmPOS.txtQty_Food.Text = Conversions.ToString(Conversion.Val(Me.txtQty.Text))
                        frmPOS.txtAmt_Food.Text = dataGridViewRow7.Cells(3).Value.ToString()
                        frmPOS.txtDiscountPer_Food.Text = dataGridViewRow7.Cells(4).Value.ToString()
                        frmPOS.txtDiscountAmount_Food.Text = dataGridViewRow7.Cells(5).Value.ToString()
                        frmPOS.txtServiceTaxPer_Food.Text = dataGridViewRow7.Cells(6).Value.ToString()
                        frmPOS.txtServiceTaxAmount_Food.Text = dataGridViewRow7.Cells(7).Value.ToString()
                        frmPOS.txtVATPer_Food.Text = dataGridViewRow7.Cells(8).Value.ToString()
                        frmPOS.txtVATAmt_Food.Text = dataGridViewRow7.Cells(9).Value.ToString()
                        frmPOS.txtSCPer.Text = dataGridViewRow7.Cells(10).Value.ToString()
                        frmPOS.txtSCAmount.Text = dataGridViewRow7.Cells(11).Value.ToString()
                        frmPOS.txtTotalAmt_Food.Text = dataGridViewRow7.Cells(12).Value.ToString()
                    End If
                    frmPOS.Compute()
                    Try
                        For Each obj4 As Object In frmPOS.DataGridView1.SelectedRows
                            Dim dataGridViewRow8 As DataGridViewRow = CType(obj4, DataGridViewRow)
                            frmPOS.DataGridView1.Rows.Remove(dataGridViewRow8)
                        Next
                    Finally
                        Dim enumerator4 As IEnumerator
                        If TypeOf enumerator4 Is IDisposable Then
                            TryCast(enumerator4, IDisposable).Dispose()
                        End If
                    End Try
                    frmPOS.DataGridView1.Rows.Add(New Object() {frmPOS.txtFoodName.Text, Conversion.Val(frmPOS.txtRate_Food.Text), Conversion.Val(frmPOS.txtQty_Food.Text), Conversion.Val(frmPOS.txtAmt_Food.Text), Conversion.Val(frmPOS.txtDiscountPer_Food.Text), Conversion.Val(frmPOS.txtDiscountAmount_Food.Text), Conversion.Val(frmPOS.txtServiceTaxPer_Food.Text), Conversion.Val(frmPOS.txtServiceTaxAmount_Food.Text), Conversion.Val(frmPOS.txtVATPer_Food.Text), Conversion.Val(frmPOS.txtVATAmt_Food.Text), Conversion.Val(frmPOS.txtSCPer.Text), Conversion.Val(frmPOS.txtSCAmount.Text), Conversion.Val(frmPOS.txtTotalAmt_Food.Text), Me.txtNotes.Text, Conversion.Val(Me.txtQ.Text)})
                    Dim value4 As Double = frmPOS.GrandTotal_Food()
                    value4 = Math.Round(value4, 2)
                    frmPOS.lblBalance.Text = Conversions.ToString(value4)
                    frmPOS.Clear()
                    frmPOS.Clear1()
                    frmPOS.DataGridView1.ClearSelection()
                    Me.txtQty.Text = ""
                    Me.txtNotes.Text = ""
                    Me.txtQ.Text = ""
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub txtRate_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtQty.KeyPress
        If (e.KeyChar < Chr(48) Or e.KeyChar > Chr(57)) And e.KeyChar <> Chr(8) Then
            e.Handled = True
        End If
    End Sub

    Private Sub frmChangeRate_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnTA1_Click(sender As System.Object, e As System.EventArgs) Handles btnTA1.Click
        If sign_Indicator = 0 Then
            txtQty.Text = txtQty.Text + Convert.ToString(1)
        ElseIf sign_Indicator = 1 Then
            txtQty.Text = Convert.ToString(1)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA2_Click(sender As System.Object, e As System.EventArgs) Handles btnTA2.Click
        If sign_Indicator = 0 Then
            txtQty.Text = txtQty.Text + Convert.ToString(2)
        ElseIf sign_Indicator = 1 Then
            txtQty.Text = Convert.ToString(2)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA3_Click(sender As System.Object, e As System.EventArgs) Handles btnTA3.Click
        If sign_Indicator = 0 Then
            txtQty.Text = txtQty.Text + Convert.ToString(3)
        ElseIf sign_Indicator = 1 Then
            txtQty.Text = Convert.ToString(3)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA4_Click(sender As System.Object, e As System.EventArgs) Handles btnTA4.Click
        If sign_Indicator = 0 Then
            txtQty.Text = txtQty.Text + Convert.ToString(4)
        ElseIf sign_Indicator = 1 Then
            txtQty.Text = Convert.ToString(4)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA5_Click(sender As System.Object, e As System.EventArgs) Handles btnTA5.Click
        If sign_Indicator = 0 Then
            txtQty.Text = txtQty.Text + Convert.ToString(5)
        ElseIf sign_Indicator = 1 Then
            txtQty.Text = Convert.ToString(5)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA6_Click(sender As System.Object, e As System.EventArgs) Handles btnTA6.Click
        If sign_Indicator = 0 Then
            txtQty.Text = txtQty.Text + Convert.ToString(6)
        ElseIf sign_Indicator = 1 Then
            txtQty.Text = Convert.ToString(6)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA7_Click(sender As System.Object, e As System.EventArgs) Handles btnTA7.Click
        If sign_Indicator = 0 Then
            txtQty.Text = txtQty.Text + Convert.ToString(7)
        ElseIf sign_Indicator = 1 Then
            txtQty.Text = Convert.ToString(7)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA8_Click(sender As System.Object, e As System.EventArgs) Handles btnTA8.Click
        If sign_Indicator = 0 Then
            txtQty.Text = txtQty.Text + Convert.ToString(8)
        ElseIf sign_Indicator = 1 Then
            txtQty.Text = Convert.ToString(8)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub btnTA9_Click(sender As System.Object, e As System.EventArgs) Handles btnTA9.Click
        If sign_Indicator = 0 Then
            txtQty.Text = txtQty.Text + Convert.ToString(9)
        ElseIf sign_Indicator = 1 Then
            txtQty.Text = Convert.ToString(9)
            sign_Indicator = 0
        End If
        fl = True
    End Sub


    Private Sub btnTA0_Click(sender As System.Object, e As System.EventArgs) Handles btnTA0.Click
        If sign_Indicator = 0 Then
            txtQty.Text = txtQty.Text + Convert.ToString(0)
        ElseIf sign_Indicator = 1 Then
            txtQty.Text = Convert.ToString(0)
            sign_Indicator = 0
        End If
        fl = True
    End Sub


    Private Sub btnX_Click(sender As System.Object, e As System.EventArgs) Handles btnX.Click
        s = txtQty.Text
        Dim l As Integer = s.Length
        For i As Integer = 0 To l - 2
            x += s(i)
        Next
        txtQty.Text = x
        x = ""
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged

    End Sub

    Private Sub btnClear_Click(sender As System.Object, e As System.EventArgs) Handles btnClear.Click
        txtQty.Text = ""
    End Sub
End Class