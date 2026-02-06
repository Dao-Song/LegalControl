Imports System.Data.SqlClient
Imports System.Text
Imports System.IO
Module ModMain
    Public Sub MainConnect()
        If File.Exists(cFileName) Then
            Dim sr As New StreamReader(cFileName, False)
            While Not sr.EndOfStream
                cDetail = sr.ReadLine()
                If InStr(cDetail, "HOST=") = 1 Then
                    cServer = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "RPNAME=") = 1 Then
                    cRPName = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "DBNAME=") = 1 Then
                    cDBName = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "USER=") = 1 Then
                    cDBUser = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "PASS=") = 1 Then
                    'cDBPass = decryp(Trim(Mid(cDetail, InStr(cDetail, "=") + 1)))
                    cDBPass = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "PATH=") = 1 Then
                    cPath = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "PATHPIC=") = 1 Then
                    cPathPic = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "PATHDOC=") = 1 Then
                    cPathDoc = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                End If
            End While
            sr.Close()
            'cUserID = "1"
            strcn1 = "Database=" & cDBName & ";User ID=" & cDBUser & ";Password=" & cDBPass & ";Server=" & cServer & ";Persist Security Info=True"
            strcn2 = "Database=" & cDBName & ";User ID=" & cDBUser & ";Password=" & cDBPass & ";Server=" & cServer & ";Persist Security Info=True"
        End If
    End Sub
End Module
