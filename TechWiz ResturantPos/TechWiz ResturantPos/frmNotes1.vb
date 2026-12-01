Imports System.Data.SqlClient
Public Class frmNotes1
    Declare Function Wow64DisableWow64FsRedirection Lib "kernel32" (ByRef oldvalue As Long) As Boolean
    Declare Function Wow64EnableWow64FsRedirection Lib "kernel32" (ByRef oldvalue As Long) As Boolean

    Private Sub btnClose_Click(sender As System.Object, e As System.EventArgs)
        Me.Close()
    End Sub
    Public Sub Getdata()

        Try

        Catch ex As Exception

        End Try
    End Sub
    Private Sub btnGetData_Click(sender As System.Object, e As System.EventArgs) Handles btnOkay.Click
        If Len(Trim(txtNotes.Text)) = 0 Then
            MessageBox.Show("Please enter notes", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNotes.Focus()
            Exit Sub
        End If
        Try
            frmPOS.txtNotes.Text = txtNotes.Text
            Me.Close()
        Catch ex As Exception

        End Try
        'Try
        '    con = New SqlConnection(cs)
        '    con.Open()
        '    Dim ct As String = "select Notes from NotesMaster where Notes=@d1"
        '    cmd = New SqlCommand(ct)
        '    cmd.Connection = con
        '    cmd.Parameters.AddWithValue("@d1", txtNotes.Text)
        '    rdr = cmd.ExecuteReader()

        '    If rdr.Read() Then
        '        MessageBox.Show("Notes Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        '        txtNotes.Text = ""
        '        txtNotes.Focus()
        '        If (rdr IsNot Nothing) Then
        '            rdr.Close()
        '        End If
        '        Return
        '    End If

        '    con = New SqlConnection(cs)
        '    con.Open()

        '    Dim cb As String = "insert into NotesMaster(Notes) VALUES (@d1)"
        '    cmd = New SqlCommand(cb)
        '    cmd.Connection = con
        '    cmd.Parameters.AddWithValue("@d1", txtNotes.Text)
        '    cmd.ExecuteReader()
        '    con.Close()
        '    Dim st As String = "added the new Notes '" & txtNotes.Text & "'"
        '    LogFunc(frmLogin.UserID.Text, st)
        '    MessageBox.Show("Successfully saved", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)

        '    Getdata()
        'Catch ex As Exception
        '    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        'End Try
    End Sub
    Sub Reset()
        txtNotes.Text = ""
    End Sub
    Private Sub btnKeyboard_Click(sender As System.Object, e As System.EventArgs) Handles btnKeyboard.Click
        Process.Start("osk.exe")
    End Sub

    Private Sub dgw_MouseClick(sender As System.Object, e As System.Windows.Forms.MouseEventArgs)
        Try
            If dgw.Rows.Count > 0 Then
                Dim dr As DataGridViewRow = dgw.SelectedRows(0)
                txtNotes.Text = dr.Cells(0).Value.ToString()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgw_RowPostPaint(sender As Object, e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs)
        Dim strRowNumber As String = (e.RowIndex + 1).ToString()
        Dim size As SizeF = e.Graphics.MeasureString(strRowNumber, Me.Font)
        If dgw.RowHeadersWidth < Convert.ToInt32((size.Width + 20)) Then
            dgw.RowHeadersWidth = Convert.ToInt32((size.Width + 20))
        End If
        Dim b As Brush = SystemBrushes.ControlText
        e.Graphics.DrawString(strRowNumber, Me.Font, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2))

    End Sub

    Private Sub frmNotes_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Getdata()
    End Sub
End Class