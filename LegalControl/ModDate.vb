Imports System.Data.SqlClient
Imports System.Text
Imports System.IO

Module ModDate

    Public Function DateToGrid(MaskDate As Date) As String
        Dim cStart As String = ""
        cStart = MaskDate.ToString("dd/MM/yyyy", engDateFormat)

        cStart = Mid(cStart, 1, 6) & Int(Mid(cStart, 7, 4)) + 543

        Return cStart
    End Function

    Public Function GridReadDate(GridDate As String) As String
        Dim cYear As Int16 = Mid(GridDate, 7, 4)
        Dim ShowDate As String
        Dim Dnow As String = Format(Date.Now, "yyyy")
        If Dnow > 2500 Then
            cYear = cYear
        Else
            cYear = cYear - 543
        End If
        ShowDate = cYear & "/" & Mid(GridDate, 4, 2) & "/" & Mid(GridDate, 1, 2)

        Return ShowDate
    End Function

    Public Function SaveDateDB(as_DMYDate As String) As String
        Dim as_date As String = ""
        If as_DMYDate <> "" And Not IsDBNull(as_DMYDate) And Trim(Replace(as_DMYDate, "/", "")) <> "" And as_DMYDate <> "  /  /" Then
            as_date = Mid(as_DMYDate, 7, 4) & Mid(as_DMYDate, 4, 2) & Mid(as_DMYDate, 1, 2)
        End If
        Return as_date
    End Function

    Function chk_Date(mytext As String) As Integer
        Dim eyear As Double = 0
        Dim mday, dday As String
        'check date in thai format mytext ="dd/mm/yyyy"
        'call function format ------ if chk_date(maskedbox1.text) = 0 then "ok" else "not ok"
        If (Trim(mytext) = "") Or ((mytext) = "  /  /") Or (Trim(mytext) = "//") Then
            chk_Date = 0
            Exit Function
        End If
        eyear = (Val(Right(mytext, 4)))
        mday = Mid(mytext, 4, 2)
        dday = Mid(mytext, 1, 2)

        If Val(eyear) < 2400 Then
            If IsDate(mytext) Then  'eyear & mday & dday
                MsgBox("กรุณากรอกปีเป็น พุทธศักราช", vbInformation, "Warning")
                chk_Date = 1
                Exit Function
            Else
                MsgBox("วันที่ไม่ถูกต้อง,กรูณาป้อนวันที่ใหม่", vbInformation, "Warning")
                chk_Date = 1
                Exit Function
            End If
        End If
        Select Case mday
            Case "01", "03", "05", "07", "08", "10", "12"
                If Val(dday) > 31 Or Val(dday) = 0 Then
                    MsgBox("วันที่ไม่ถูกต้อง,กรูณาป้อนวันที่ใหม่", vbInformation, "Warning")
                    chk_Date = 1
                    Exit Function
                End If
            Case "02"
                If Val(dday) = 0 Or Val(dday) > 29 Or Val(dday) = 29 And (Val((eyear - 543) Mod 4) <> 0) Then
                    MsgBox("วันที่ไม่ถูกต้อง,กรูณาป้อนวันที่ใหม่", vbInformation, "Warning")
                    chk_Date = 1
                    Exit Function
                End If
            Case "04", "06", "09", "11"
                If Val(dday) = 0 Or Val(dday) > 30 Then
                    MsgBox("วันที่ไม่ถูกต้อง,กรูณาป้อนวันที่ใหม่", vbInformation, "Warning")
                    chk_Date = 1
                    Exit Function
                End If
            Case Else
                MsgBox("วันที่ไม่ถูกต้อง,กรูณาป้อนวันที่ใหม่", vbInformation, "Warning")
                chk_Date = 1
                Exit Function
        End Select
        chk_Date = 0
    End Function

    Public Function GetDateNow(as_type As String) As String
        'date time  from server
        Dim cDateNow As Date
        Dim cSDate As String
        Dim dtD As New DataTable
        cSql = "select current_timestamp as timestamp "
        dtD = GetExecuteDataTable1(cSql)
        If dtD.Rows.Count > 0 Then
            cDateNow = dtD.Rows(0).Item("timestamp")
        Else
            cDateNow = Date.Now
        End If
        dtD.Dispose()
        If as_type = "YMD" Then
            cSDate = cDateNow.ToString("yyyy/MM/dd", engDateFormat)
        Else
            cSDate = cDateNow.ToString("dd/MM/yyyy", engDateFormat)
        End If
        Return cSDate
    End Function

    Public Function GetTimeNow() As String
        'date time  from server
        Dim cTimeNow As String = ""
        Dim cDateNow As Date
        Dim dtD As New DataTable
        cSql = "select convert(char(5),current_timestamp,114) as cstrtime"
        dtD = GetExecuteDataTable1(cSql)
        If dtD.Rows.Count > 0 Then
            cDateNow = dtD.Rows(0).Item("cstrtime") 'Format(rstmp!cstrtime, "hh:mm:ss")
        Else
            cDateNow = Date.Now.ToString("HH:mm:ss")
        End If
        dtD.Dispose()
        cTimeNow = cDateNow.ToString("HH:mm:ss")
        Return cTimeNow
    End Function

    Public Function GetSaveDate() As String
        Dim cDateNow As Date
        Dim cSDate As String
        Dim dtD As New DataTable
        cSql = "select current_timestamp as timestamp "
        dtD = GetExecuteDataTable1(cSql)
        If dtD.Rows.Count > 0 Then
            cDateNow = dtD.Rows(0).Item("timestamp")
        Else
            cDateNow = Date.Now
        End If
        dtD.Dispose()
        cSDate = cDateNow.ToString("yyyy/MM/dd HH:mm:ss", engDateFormat)
        Return cSDate
    End Function


    Public Function Date2YMD(ByVal as_DMYDate As String, ByVal as_sign As String) As String
        Dim as_date As String = ""
        If as_DMYDate <> "" And Not IsDBNull(as_DMYDate) Then
            as_date = Mid(as_DMYDate, 7, 4) & as_sign & Mid(as_DMYDate, 4, 2) & as_sign & Mid(as_DMYDate, 1, 2)
        End If
        Return as_date
    End Function

    Public Function ShowDateTH(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            as_date = Mid(as_YMDDate, 7, 2) & "/" & Mid(as_YMDDate, 5, 2) & "/" & (CDbl(Mid(as_YMDDate, 1, 4)) + 543)
        End If
        Return as_date
    End Function

    Public Function ShowDate(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            as_date = Mid(as_YMDDate, 7, 2) & "/" & Mid(as_YMDDate, 5, 2) & "/" & Mid(as_YMDDate, 1, 4)
        End If
        Return as_date
    End Function

    Public Function ShowDateDB(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            as_date = Mid(as_YMDDate, 1, 2) & "/" & Mid(as_YMDDate, 3, 2) & "/" & Mid(as_YMDDate, 5, 4)
        End If
        Return as_date
    End Function

    Public Function ShowDateEng(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            as_date = Mid(as_YMDDate, 1, 2) & "/" & Mid(as_YMDDate, 4, 2) & "/" & (CDbl(Mid(as_YMDDate, 7, 4)) - 543)
        End If
        Return as_date
    End Function

    Public Function GetDateNowEng() As String
        Dim as_date As String = Now.ToString("yyyyMMdd", engDateFormat)
        If as_date <> "" And Not IsDBNull(as_date) Then
            as_date = Mid(as_date, 7, 2) & "/" & Mid(as_date, 5, 2) & "/" & Mid(as_date, 1, 4)
        End If
        Return as_date
    End Function

    Public Function GetDateNowTH() As String
        Dim as_date As String = Now.ToString("yyyyMMdd", engDateFormat)
        If as_date <> "" And Not IsDBNull(as_date) Then
            as_date = Mid(as_date, 7, 2) & "/" & Mid(as_date, 5, 2) & "/" & 543 + CDbl(Mid(as_date, 1, 4))
        End If
        Return as_date
    End Function

    Public Function GetDateNowTHMDY() As String
        Dim as_date As String = Now.ToString("yyyyMMdd", engDateFormat)
        If as_date <> "" And Not IsDBNull(as_date) Then
            as_date = Mid(as_date, 5, 2) & "/" & Mid(as_date, 7, 2) & "/" & 543 + CDbl(Mid(as_date, 1, 4))
        End If
        Return as_date
    End Function

    Public Function GetDateNowTHYMD() As String
        Dim as_date As String = Now.ToString("yyyyMMdd", engDateFormat)
        If as_date <> "" And Not IsDBNull(as_date) Then
            as_date = 543 + CDbl(Mid(as_date, 1, 4)) & "/" & Mid(as_date, 5, 2) & "/" & Mid(as_date, 7, 2)
        End If
        Return as_date
    End Function

    Public Function ShowDateTimeTH(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            as_date = Mid(as_YMDDate, 7, 2) & "/" & Mid(as_YMDDate, 5, 2) & "/" & (CDbl(Mid(as_YMDDate, 1, 4)) + 543) & " " & Mid(as_YMDDate, 10, 8)
        End If
        Return as_date
    End Function

End Module
