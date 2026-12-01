Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.CompilerServices



Public Class frmWalletList



    Public Sub FillWallet()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT RTRIM(WalletType) from Wallet order by 1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpTables.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Button = New Button()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                button.TextAlign = ContentAlignment.MiddleCenter
                Dim royalBlue As Color = Color.RoyalBlue
                button.BackColor = royalBlue
                button.ForeColor = Color.White
                button.FlatStyle = FlatStyle.Popup
                button.Width = 180
                button.Height = 80
                button.Font = New Font("Microsoft Sans Serif", 15.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                Me.UserButtons.Add(button)
                Me.flpTables.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.Button2_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    Private UserButtons As List(Of Button)
    ' Token: 0x060014BB RID: 5307 RVA: 0x001134B8 File Offset: 0x001116B8
    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Try
            Dim flag As Boolean = Operators.CompareString(Me.lblSet.Text, "Takeaway", False) = 0
            If flag Then
                Dim button As Button = CType(sender, Button)
                Dim text As String = button.Text.Trim()
                frmPOS.lblPaymentMode1.Text = text
                MyBase.Hide()
                frmPOS.Show()
            End If
            Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "Express Billing", False) = 0
            If flag2 Then
                Dim button2 As Button = CType(sender, Button)
                Dim text2 As String = button2.Text.Trim()
                frmPOS.lblPaymentMode3.Text = text2
                MyBase.Hide()
                frmPOS.Show()
            End If
            Dim flag3 As Boolean = Operators.CompareString(Me.lblSet.Text, "Home Delivery", False) = 0
            If flag3 Then
                Dim button3 As Button = CType(sender, Button)
                Dim text3 As String = button3.Text.Trim()
                frmPOS.lblPaymentMode2.Text = text3
                MyBase.Hide()
                frmPOS.Show()
            End If
            Dim flag4 As Boolean = Operators.CompareString(Me.lblSet.Text, "KOT", False) = 0
            If flag4 Then
                Dim button4 As Button = CType(sender, Button)
                Dim text4 As String = button4.Text.Trim()
                frmPOS.lblPaymentMode.Text = text4
                MyBase.Hide()
                frmPOS.Show()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060014BC RID: 5308 RVA: 0x00113698 File Offset: 0x00111898
    Private Sub frmTables_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FillWallet()
    End Sub

    ' Token: 0x060014BD RID: 5309 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnLogout_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub flpTables_Paint(sender As Object, e As PaintEventArgs) Handles flpTables.Paint

    End Sub
End Class