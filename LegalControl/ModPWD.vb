Module ModPWD
    Public Function EncryptPassword(ByVal cText As String) As String
        Dim cPWd As String = ""
        Dim pwd0 As String = ""
        Dim pwd1 As String = ""
        Dim pwd2 As String = ""
        Dim pwd3 As String = ""
        Dim pwd4 As String = ""
        Dim pwd5 As String = ""
        Dim pwd6 As String = ""
        Dim pwd7 As String = ""
        Dim pwd8 As String = ""
        Dim pwd9 As String = ""
        Dim pwdA As String = ""
        Dim pwdB As String = ""
        Dim pwdC As String = ""
        Dim pwdD As String = ""
        Dim pwdE As String = ""
        Dim pwdF As String = ""
        Dim pwdG As String = ""
        Dim iamt As Int16 = 0
        Dim iLng As Int16 = 0
        cText = Replace(Replace(cText, vbTab, ""), " ", "")
        cText = Replace(Replace(cText, Chr(34), ""), Chr(39), "")
        'cText = Replace(cText, "&", "")
        iLng = Len(cText)
        If iLng = 0 Then
            Return ""
        Else
            If iLng < 10 Then
                pwd0 = "0" & Trim(Str(iLng))
            Else
                pwd0 = Trim(Str(iLng))
            End If
            pwd1 = (Val(Asc(Mid(cText, 1, 1)) * 8)) + 9
            iamt = Len(pwd1)
            pwd1 = Trim(Str(iamt)) & Trim(Str(pwd1))
            If iLng >= 2 Then
                pwd2 = (Val(Asc(Mid(cText, 2, 1)) + 2)) * 4
                iamt = Len(pwd2)
                pwd2 = Trim(Str(iamt)) & Trim(Str(pwd2))
            End If
            If iLng >= 3 Then
                pwd3 = (Val(Asc(Mid(cText, 3, 1)) * 6)) - 3
                iamt = Len(pwd3)
                pwd3 = Trim(Str(iamt)) & Trim(Str(pwd3))
            End If
            If iLng >= 4 Then
                pwd4 = (Val(Asc(Mid(cText, 4, 1)) + 3)) * 2
                iamt = Len(pwd4)
                pwd4 = Trim(Str(iamt)) & Trim(Str(pwd4))
            End If
            If iLng >= 5 Then
                pwd5 = (Val(Asc(Mid(cText, 5, 1)) * 2)) + 7
                iamt = Len(pwd5)
                pwd5 = Trim(Str(iamt)) & Trim(Str(pwd5))
            End If
            If iLng >= 6 Then
                pwd6 = (Val(Asc(Mid(cText, 6, 1)) + 5)) * 2
                iamt = Len(pwd6)
                pwd6 = Trim(Str(iamt)) & Trim(Str(pwd6))
            End If
            If iLng >= 7 Then
                pwd7 = (Val(Asc(Mid(cText, 7, 1)) * 4)) - 10
                iamt = Len(pwd7)
                pwd7 = Trim(Str(iamt)) & Trim(Str(pwd7))
            End If
            If iLng >= 8 Then
                pwd8 = (Val(Asc(Mid(cText, 8, 1)) + 2)) * 6
                iamt = Len(pwd8)
                pwd8 = Trim(Str(iamt)) & Trim(Str(pwd8))
            End If
            If iLng >= 9 Then
                pwd9 = (Val(Asc(Mid(cText, 9, 1)) * 3)) + 8
                iamt = Len(pwd9)
                pwd9 = Trim(Str(iamt)) & Trim(Str(pwd9))
            End If
            If iLng >= 10 Then
                pwdA = (Val(Asc(Mid(cText, 10, 1)) + 5)) * 4
                iamt = Len(pwdA)
                pwdA = Trim(Str(iamt)) & Trim(Str(pwdA))
            End If
            If iLng >= 11 Then
                pwdB = (Val(Asc(Mid(cText, 11, 1)) * 7)) - 6
                iamt = Len(pwdB)
                pwdB = Trim(Str(iamt)) & Trim(Str(pwdB))
            End If
            If iLng >= 12 Then
                pwdC = (Val(Asc(Mid(cText, 12, 1)) + 9)) * 2
                iamt = Len(pwdC)
                pwdC = Trim(Str(iamt)) & Trim(Str(pwdC))
            End If
            If iLng >= 13 Then
                pwdD = (Val(Asc(Mid(cText, 13, 1)) * 2)) + 9
                iamt = Len(pwdD)
                pwdD = Trim(Str(iamt)) & Trim(Str(pwdD))
            End If
            If iLng >= 14 Then
                pwdE = (Val(Asc(Mid(cText, 14, 1)) + 4)) * 3
                iamt = Len(pwdE)
                pwdE = Trim(Str(iamt)) & Trim(Str(pwdE))
            End If
            If iLng >= 15 Then
                pwdF = (Val(Asc(Mid(cText, 15, 1)) * 5)) - 11
                iamt = Len(pwdF)
                pwdF = Trim(Str(iamt)) & Trim(Str(pwdF))
            End If
            If iLng >= 16 Then
                pwdG = (Val(Asc(Mid(cText, 16, 1)) + 3)) * 7
                iamt = Len(pwdG)
                pwdG = Trim(Str(iamt)) & Trim(Str(pwdG))
            End If
            Return pwd0 & pwd1 & pwd2 & pwd3 & pwd4 & pwd5 & pwd6 & pwd7 & pwd8 & pwd9 & pwdA & pwdB & pwdC & pwdD & pwdE & pwdF & pwdG
        End If
    End Function
    Public Function DecryptPassword(ByVal cText As String) As String
        cText = Trim(cText)
        Dim asc1 As String = ""
        Dim asc2 As String = ""
        Dim asc3 As String = ""
        Dim asc4 As String = ""
        Dim asc5 As String = ""
        Dim asc6 As String = ""
        Dim asc7 As String = ""
        Dim asc8 As String = ""
        Dim asc9 As String = ""
        Dim ascA As String = ""
        Dim ascB As String = ""
        Dim ascC As String = ""
        Dim ascD As String = ""
        Dim ascE As String = ""
        Dim ascF As String = ""
        Dim ascG As String = ""
        Dim iamt As Int16 = 0
        Dim iTot As Int16 = 0
        Dim iPtr As Int16 = 0
        Dim iLng As Int16 = 0
        iLng = Len(cText)
        If iLng = 0 Then
            Return ""
        Else
            iTot = Val(Mid(cText, 1, 2))
            cText = Mid(cText, 3)
            iPtr = 1
            iamt = Val(Mid(cText, 1, 1))
            asc1 = Chr((Val(Mid(cText, iPtr + 1, iamt)) - 9) / 8)

            If iTot > 1 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                asc2 = Chr((Val(Mid(cText, iPtr + 1, iamt)) / 4) - 2)
            End If

            If iTot > 2 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                asc3 = Chr((Val(Mid(cText, iPtr + 1, iamt)) + 3) / 6)
            End If

            If iTot > 3 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                asc4 = Chr((Val(Mid(cText, iPtr + 1, iamt)) / 2) - 3)
            End If

            If iTot > 4 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                asc5 = Chr((Val(Mid(cText, iPtr + 1, iamt)) - 7) / 2)
            End If

            If iTot > 5 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                asc6 = Chr((Val(Mid(cText, iPtr + 1, iamt)) / 2) - 5)
            End If

            If iTot > 6 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                asc7 = Chr((Val(Mid(cText, iPtr + 1, iamt)) + 10) / 4)
            End If

            If iTot > 7 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                asc8 = Chr((Val(Mid(cText, iPtr + 1, iamt)) / 6) - 2)
            End If

            If iTot > 8 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                asc9 = Chr((Val(Mid(cText, iPtr + 1, iamt)) - 8) / 3)
            End If

            If iTot > 9 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                ascA = Chr((Val(Mid(cText, iPtr + 1, iamt)) / 4) - 5)
            End If

            If iTot > 10 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                ascB = Chr((Val(Mid(cText, iPtr + 1, iamt)) + 6) / 7)
            End If

            If iTot > 11 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                ascC = Chr((Val(Mid(cText, iPtr + 1, iamt)) / 2) - 9)
            End If

            If iTot > 12 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                ascD = Chr((Val(Mid(cText, iPtr + 1, iamt)) - 9) / 2)
            End If

            If iTot > 13 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                ascE = Chr((Val(Mid(cText, iPtr + 1, iamt)) / 3) - 4)
            End If

            If iTot > 14 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                ascF = Chr((Val(Mid(cText, iPtr + 1, iamt)) + 11) / 5)
            End If

            If iTot > 15 Then
                iPtr = iPtr + iamt + 1
                iamt = Val(Mid(cText, iPtr, 1))
                ascG = Chr((Val(Mid(cText, iPtr + 1, iamt)) / 7) - 3)
            End If
        End If
        Return asc1 & asc2 & asc3 & asc4 & asc5 & asc6 & asc7 & asc8 & asc9 & ascA & ascB & ascC & ascD & ascE & ascF & ascG
    End Function
End Module
