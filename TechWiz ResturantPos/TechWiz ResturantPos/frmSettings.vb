Public Class frmSettings

    Private Sub btnPrinterSetting_Click(sender As Object, e As EventArgs) Handles btnPrinterSetting.Click
        frmPrinterSetting.Reset()
        frmPrinterSetting.ShowDialog()
    End Sub

    ' Token: 0x06001641 RID: 5697 RVA: 0x001216B8 File Offset: 0x0011F8B8
    Private Sub btnOtherCharges_Click(sender As Object, e As EventArgs) Handles btnOtherCharges.Click
        frmOthersSetting.Reset()
        frmOthersSetting.lblUser.Text = Me.lblUser.Text
        frmOthersSetting.ShowDialog()
    End Sub

    ' Token: 0x06001642 RID: 5698 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x06001643 RID: 5699 RVA: 0x00121706 File Offset: 0x0011F906
    Private Sub btnEmailSetting_Click(sender As Object, e As EventArgs) Handles btnEmailSetting.Click
        frmEmailSetting.Reset()
        frmEmailSetting.ShowDialog()
    End Sub

    ' Token: 0x06001644 RID: 5700 RVA: 0x00121729 File Offset: 0x0011F929
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frmSMSSetting.Reset()
        frmSMSSetting.ShowDialog()
    End Sub

    Private Sub frmSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class