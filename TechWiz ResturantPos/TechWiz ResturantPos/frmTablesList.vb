Imports System.Data.SqlClient
Public Class frmTablesList
    Dim UserButtons As List(Of Guna.UI2.WinForms.Guna2Button) = New List(Of Guna.UI2.WinForms.Guna2Button)
    Sub FillAvailableTables()
        Try

            out = False
            con = New SqlConnection(cs)
            con.Open()
            Dim cmdText1 As String = "SELECT  rtrim(R_Table.TableNo), R_Table.BkColor, Sum(TempRestaurantPOS_OrderInfoKOT.GrandTotal) 
FROM TempRestaurantPOS_OrderInfoKOT RIGHT JOIN R_Table ON TempRestaurantPOS_OrderInfoKOT.TableNo = R_Table.TableNo Where R_Table.Status='Activate'
GROUP BY R_Table.TableNo, R_Table.BkColor,R_Table.ID order by R_Table.ID;"
            cmd = New SqlCommand(cmdText1)
            cmd.Connection = con
            rdr = cmd.ExecuteReader()
            flpTables.Controls.Clear()
            Do While (rdr.Read())
                Dim btn As New Guna.UI2.WinForms.Guna2Button
                btn.Text = rdr.GetValue(0) & Environment.NewLine & rdr.GetValue(2)
                Dim back As Color
                Dim font As Color
                If Val(rdr.GetValue(1)) = "-65536" Then
                    back = Color.FromArgb(12, 83, 251)
                    font = Color.White
                Else
                    back = Color.White
                    font = Color.FromArgb(12, 83, 251)
                End If

                btn.FillColor = back
                btn.BackColor = Color.Transparent

                btn.BorderColor = Color.FromArgb(12, 83, 251)
                btn.ForeColor = font
                btn.BorderRadius = 10
                btn.Animated = True
                btn.HoverState.BorderColor = Color.Navy
                btn.HoverState.FillColor = Color.FromArgb(12, 83, 251)
                btn.HoverState.ForeColor = Color.White

                btn.BorderThickness = 1
                btn.Width = 180
                btn.Height = 80
                btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
                UserButtons.Add(btn)
                flpTables.Controls.Add(btn)
                AddHandler btn.Click, AddressOf Me.Button2_Click
            Loop
            con.Close()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not State.Text = "ChangeTbl" Then

            Try
                frmPOS.lblTableNo.Text = ""
                Dim button As Guna.UI2.WinForms.Guna2Button = CType(sender, Guna.UI2.WinForms.Guna2Button)
                Dim expression As String = button.Text.Trim()
                Dim array As String() = Strings.Split(expression, vbCrLf, -1, CompareMethod.Binary)
                frmPOS.lblTableNo.Text = array(0)
                frmPOS.cmbGroup.Enabled = True
                frmPOS.FillGroup()
                MyBase.Hide()

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try

        Else
            Try
                Dim button As Guna.UI2.WinForms.Guna2Button = CType(sender, Guna.UI2.WinForms.Guna2Button)
                Dim expression As String = button.Text.Trim()
                Dim array As String() = Strings.Split(expression, vbCrLf, -1, CompareMethod.Binary)

                frmPOS.NewTable = array(0)
                MyBase.Hide()
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub frmTables_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        FillAvailableTables()
    End Sub
    Public out As Boolean = False
    Private Sub btnLogout_Click(sender As System.Object, e As System.EventArgs)
        out = True
        Me.Close()
    End Sub

    Private Sub btnRefresh_Click(sender As System.Object, e As System.EventArgs)
        FillAvailableTables()
    End Sub

    Private Sub flpTables_Paint(sender As Object, e As PaintEventArgs) Handles flpTables.Paint

    End Sub
End Class