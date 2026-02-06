Public Class modStanding
    'Public Shared Function IDCardCheckDigit(IDValue As String) As String
    '    Dim AVal As Double
    '    Dim CVal As Integer
    '    Dim DMod As Integer
    '    Dim Cnt As Integer

    '    Cnt = Len(IDValue)
    '    If Cnt < 12 Then
    '        IDCardCheckDigit = "E"
    '        Exit Function
    '    End If
    '    AVal = CDec(Mid(IDValue, 1, 1)) * 13 + CDec(Mid(IDValue, 2, 1)) * 12 +
    '           CDec(Mid(IDValue, 3, 1)) * 11 + CDec(Mid(IDValue, 4, 1)) * 10 +
    '           CDec(Mid(IDValue, 5, 1)) * 9 + CDec(Mid(IDValue, 6, 1)) * 8 +
    '           CDec(Mid(IDValue, 7, 1)) * 7 + CDec(Mid(IDValue, 8, 1)) * 6 +
    '           CDec(Mid(IDValue, 9, 1)) * 5 + CDec(Mid(IDValue, 10, 1)) * 4 +
    '           CDec(Mid(IDValue, 11, 1)) * 3 + +CDec(Mid(IDValue, 12, 1)) * 2
    '    DMod = AVal Mod 11
    '    CVal = 11 - DMod
    '    If Len(CVal.ToString()) = 1 Then
    '        IDCardCheckDigit = CVal
    '    Else
    '        IDCardCheckDigit = Mid(CVal.ToString(), 2, 1)
    '    End If
    'End Function

    Public Shared Function GridReadDate(GridDate As Date)
        Dim DTPGridYearEN As Integer
        If GridDate.Year > 2500 Then
            DTPGridYearEN = GridDate.Year - 543
            GridDate = GridDate.Day & "/" & GridDate.Month & "/" & DTPGridYearEN
        End If
        Return GridDate
    End Function

    Public Shared Function IDCardCheckDigit(IDValue As String) As Boolean
        Dim AVal As Double
        Dim CVal As Integer
        Dim DMod As Integer
        Dim Cnt As Integer
        Dim chkValue As Boolean = False
        Dim IDCardDigit As String = ""
        Dim LastValue As String = ""
        LastValue = IDValue.Substring(IDValue.Length - 1, 1)
        Cnt = Len(IDValue)
        If Cnt > 12 Then
            AVal = CDec(Mid(IDValue, 1, 1)) * 13 + CDec(Mid(IDValue, 2, 1)) * 12 +
                   CDec(Mid(IDValue, 3, 1)) * 11 + CDec(Mid(IDValue, 4, 1)) * 10 +
                   CDec(Mid(IDValue, 5, 1)) * 9 + CDec(Mid(IDValue, 6, 1)) * 8 +
                   CDec(Mid(IDValue, 7, 1)) * 7 + CDec(Mid(IDValue, 8, 1)) * 6 +
                   CDec(Mid(IDValue, 9, 1)) * 5 + CDec(Mid(IDValue, 10, 1)) * 4 +
                   CDec(Mid(IDValue, 11, 1)) * 3 + +CDec(Mid(IDValue, 12, 1)) * 2
            DMod = AVal Mod 11
            CVal = 11 - DMod
            If Len(CVal.ToString()) = 1 Then
                IDCardDigit = CVal
            Else
                IDCardDigit = Mid(CVal.ToString(), 2, 1)
            End If
            If IDCardDigit = LastValue Then
                chkValue = True
            End If
        End If
        Return chkValue
    End Function

    Public Shared Function FindFileName(ByVal cFile As String) As String
        Dim cDesName As String = cFile
        Do While True
            cDesName = Mid(cDesName, InStr(cDesName, "\") + 1)
            If InStr(cDesName, "\") = 0 Then Exit Do
        Loop
        Return cDesName
    End Function

End Class
