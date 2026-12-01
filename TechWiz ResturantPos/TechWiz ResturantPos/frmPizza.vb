Public Class frmPizza

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        MyBase.Close()
    End Sub

    ' Token: 0x06000250 RID: 592 RVA: 0x00014804 File Offset: 0x00012A04
    Private Sub btnPizzaSize_Click(sender As Object, e As EventArgs) Handles btnPizzaSize.Click
        frmPizzaSize.Reset()
        frmPizzaSize.lblUser.Text = Me.lblUser.Text
        frmPizzaSize.ShowDialog()
    End Sub

    ' Token: 0x06000251 RID: 593 RVA: 0x00014854 File Offset: 0x00012A54
    Private Sub btnPizzaToppings_Click(sender As Object, e As EventArgs) Handles btnPizzaToppings.Click
        frmPizzaToppings.Reset()
        frmPizzaToppings.lblUser.Text = Me.lblUser.Text
        frmPizzaToppings.ShowDialog()
    End Sub

    ' Token: 0x06000252 RID: 594 RVA: 0x000148A4 File Offset: 0x00012AA4
    Private Sub btnPizzaMaster_Click(sender As Object, e As EventArgs) Handles btnPizzaMaster.Click
        frmPizzaMaster.Reset()
        frmPizzaMaster.lblUser.Text = Me.lblUser.Text
        frmPizzaMaster.ShowDialog()
    End Sub

End Class