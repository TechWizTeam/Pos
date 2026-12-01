Imports System
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.CompilerServices

Public Class frmDatabase

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x0600150A RID: 5386 RVA: 0x00115FA0 File Offset: 0x001141A0
    Public Sub Backup()
        Try
            Dim fileName As String = "RPOS_DB2 " + DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss") + ".bak"
            Dim saveFileDialog As SaveFileDialog = New SaveFileDialog()
            saveFileDialog.FileName = fileName
            saveFileDialog.ShowDialog()
            Me.Filename = saveFileDialog.FileName
            Me.Cursor = Cursors.WaitCursor
            Me.Timer2.Enabled = True
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "backup database RPOS_DB2 to disk='" + Me.Filename + "'with init,stats=10"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteReader()
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600150B RID: 5387 RVA: 0x001160A4 File Offset: 0x001142A4
    Private Sub btnDBRestore_Click(sender As Object, e As EventArgs) Handles btnDBRestore.Click
        Try
            Dim openFileDialog As OpenFileDialog = Me.OpenFileDialog1
            openFileDialog.Filter = "DB Backup File|*.bak;"
            openFileDialog.FilterIndex = 4
            Me.OpenFileDialog1.FileName = ""
            Dim flag As Boolean = Me.OpenFileDialog1.ShowDialog() = DialogResult.OK
            If flag Then
                Me.Cursor = Cursors.WaitCursor
                Me.Timer2.Enabled = True
                SqlConnection.ClearAllPools()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "USE Master ALTER DATABASE RPOS_DB2 SET Single_User WITH Rollback Immediate Restore database RPOS_DB2 FROM disk='" + Me.OpenFileDialog1.FileName + "' WITH REPLACE ALTER DATABASE RPOS_DB2 SET Multi_User "
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                Dim st As String = "Sucessfully performed the restore"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully performed", "Database Restore", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600150C RID: 5388 RVA: 0x001161E4 File Offset: 0x001143E4
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer2.Enabled = False
    End Sub

    ' Token: 0x0600150D RID: 5389 RVA: 0x00116200 File Offset: 0x00114400
    Private Sub btnDBBackup_Click(sender As Object, e As EventArgs) Handles btnDBBackup.Click
        Me.Backup()
    End Sub

    ' Token: 0x0400064B RID: 1611


    ' Token: 0x04000652 RID: 1618
    Private Filename As String

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        backupsetting.ShowDialog()
    End Sub

    Private Sub frmDatabase_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class