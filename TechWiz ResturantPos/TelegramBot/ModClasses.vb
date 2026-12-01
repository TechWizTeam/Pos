Imports System.Data.SqlClient
Module ModClasses
    Public con As SqlConnection = Nothing
    Public con2 As SqlConnection = Nothing
    Public con1 As SqlConnection = Nothing
    Public con3 As SqlConnection = Nothing
    Public con4 As SqlConnection = Nothing
    Public con5 As SqlConnection = Nothing

    Public cmd, cmd1, cmd2, cmd3, cmd4 As SqlCommand
    Public rdr, rdr2, rdr3 As SqlDataReader
    Public ds As DataSet
    Public adp, adp1, adp2, adp3, adp4 As SqlDataAdapter
    Public dtable, dtable1, dtable2, dtable3, dtable4 As DataTable
    Public TempFileNames2 As String
End Module
