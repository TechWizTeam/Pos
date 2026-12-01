Imports System
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.CompilerServices

Public Class frmDiscountControl

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x0600150A RID: 5386 RVA: 0x00115FA0 File Offset: 0x001141A0



    ' Token: 0x0600150B RID: 5387 RVA: 0x001160A4 File Offset: 0x001142A4
    Private Sub btnDBRestore_Click(sender As Object, e As EventArgs) Handles btnDBRestore.Click
        CategroryTempDiscount.reset()
        CategroryTempDiscount.ShowDialog()
    End Sub

    ' Token: 0x0600150C RID: 5388 RVA: 0x001161E4 File Offset: 0x001143E4
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer2.Enabled = False
    End Sub

    ' Token: 0x0600150D RID: 5389 RVA: 0x00116200 File Offset: 0x00114400


    ' Token: 0x0400064B RID: 1611


    ' Token: 0x04000652 RID: 1618


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        PromoCode.reset()
        PromoCode.ShowDialog()

    End Sub


    Private Sub btnDBBackup_Click(sender As Object, e As EventArgs) Handles btnDBBackup.Click
        ItemTempDiscount.reset()
        ItemTempDiscount.ShowDialog()
    End Sub
End Class