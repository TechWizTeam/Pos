Imports System.IO
Module ConnectionString
    Dim st As String
    Public Function ReadCS() As String
        Using sr As StreamReader = New StreamReader(Application.StartupPath & "\SQLSettings.dat")
            st = sr.ReadLine()
        End Using
        Return st
    End Function
    Public Function ReadCS12() As String
        Using sr As StreamReader = New StreamReader(Application.StartupPath & "\Printersettings.dat")
            st = sr.ReadLine()
        End Using
        Return st
    End Function
    Public Function ReadCS22() As String
        Using sr As StreamReader = New StreamReader(Application.StartupPath & "\Telegram.dat")
            st = sr.ReadLine()
        End Using
        Return st
    End Function
    Public cs As String = ReadCS()
    Public cs2 As String
    Public cs3 As String
    Public cs4 As String
    Public cs5 As String = ReadCS()
    Dim st1 As String
    Public Function ReadCS1() As String
        Using sr As StreamReader = New StreamReader(Application.StartupPath & "\SQLSettings1.dat")
            st = sr.ReadLine()
        End Using
        Return st
    End Function
    Public ReadOnly cs1 As String = ReadCS1()
    Public ReadOnly PrinterName As String = ReadCS12()
    Public ReadOnly Telegram As String = ReadCS22()
End Module
