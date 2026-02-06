Module modPass
    Public Function encryp(ByVal strPwd As String) As String
        Dim runNo As Int16 = 0
        Dim pwd1, pwd2, pwd3, pwd4, pwd5, pwd6, pwd7, pwd8 As String
        Dim amt As Int16 = 0
        runNo = Len(Trim(strPwd))
        pwd8 = ""
        pwd7 = ""
        pwd6 = ""
        pwd5 = ""
        pwd4 = ""
        pwd3 = ""
        pwd2 = ""
        pwd1 = (Val(Asc(Mid(strPwd, 1, 1)) * 8) + 9)
        amt = Len(pwd1)
        pwd1 = Trim(Str(amt)) & Trim(Str(pwd1))
        If runNo >= 2 Then
            pwd2 = (Val(Asc(Mid(strPwd, 2, 1)) + 2)) * 4
            amt = Len(pwd2)
            pwd2 = Trim(Str(amt)) & Trim(Str(pwd2))
            If runNo >= 3 Then
                pwd3 = (Val(Asc(Mid(strPwd, 3, 1)) * 6)) - 3
                amt = Len(pwd3)
                pwd3 = Trim(Str(amt)) & Trim(Str(pwd3))
                If runNo >= 4 Then
                    pwd4 = (Val(Asc(Mid(strPwd, 4, 1)) + 3)) * 2
                    amt = Len(pwd4)
                    pwd4 = Trim(Str(amt)) & Trim(Str(pwd4))
                    If runNo >= 5 Then
                        pwd5 = (Val(Asc(Mid(strPwd, 5, 1)) * 2)) + 7
                        amt = Len(pwd5)
                        pwd5 = Trim(Str(amt)) & Trim(Str(pwd5))
                        If runNo >= 6 Then
                            pwd6 = (Val(Asc(Mid(strPwd, 6, 1)) + 5)) * 2
                            amt = Len(pwd6)
                            pwd6 = Trim(Str(amt)) & Trim(Str(pwd6))
                            If runNo >= 7 Then
                                pwd7 = (Val(Asc(Mid(strPwd, 7, 1)) * 4)) - 10
                                amt = Len(pwd7)
                                pwd7 = Trim(Str(amt)) & Trim(Str(pwd7))
                                If runNo >= 8 Then
                                    pwd8 = (Val(Asc(Mid(strPwd, 8, 1)) + 2)) * 6
                                    amt = Len(pwd8)
                                    pwd8 = Trim(Str(amt)) & Trim(Str(pwd8))
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        End If
        encryp = Trim(Str(runNo) & pwd1 & pwd2 & pwd3 & pwd4 & pwd5 & pwd6 & pwd7 & pwd8)
    End Function

    Public Function decryp(ByVal pw_ref As String) As String
        pw_ref = Trim(pw_ref)
        Dim asc1, asc2, asc3, asc4, asc5, asc6, asc7, asc8 As String
        asc1 = ""
        asc2 = ""
        asc3 = ""
        asc4 = ""
        asc5 = ""
        asc6 = ""
        asc7 = ""
        asc8 = ""
        Dim total As Int16 = 0
        total = Val(Mid(pw_ref, 1, 1))
        If total = 0 Then GoTo endfunc
        Dim ptr As Int16 = 0
        Dim amt As Int16 = 0
        pw_ref = Right(pw_ref, Len(pw_ref) - 1)
        ptr = 1
        amt = Val(Mid(pw_ref, 1, 1))
        asc1 = Chr((Val(Mid(pw_ref, ptr + 1, amt)) - 9) / 8)

        total = total - 1
        If total = 0 Then GoTo endfunc
        ptr = ptr + amt + 1
        amt = Val(Mid(pw_ref, ptr, 1))
        asc2 = Chr((Val(Mid(pw_ref, ptr + 1, amt)) / 4) - 2)

        total = total - 1
        If total = 0 Then GoTo endfunc
        ptr = ptr + amt + 1
        amt = Val(Mid(pw_ref, ptr, 1))
        asc3 = Chr((Val(Mid(pw_ref, ptr + 1, amt)) + 3) / 6)

        total = total - 1
        If total = 0 Then GoTo endfunc
        ptr = ptr + amt + 1
        amt = Val(Mid(pw_ref, ptr, 1))
        asc4 = Chr((Val(Mid(pw_ref, ptr + 1, amt)) / 2) - 3)

        total = total - 1
        If total = 0 Then GoTo endfunc
        ptr = ptr + amt + 1
        amt = Val(Mid(pw_ref, ptr, 1))
        asc5 = Chr((Val(Mid(pw_ref, ptr + 1, amt)) - 7) / 2)

        total = total - 1
        If total = 0 Then GoTo endfunc
        ptr = ptr + amt + 1
        amt = Val(Mid(pw_ref, ptr, 1))
        asc6 = Chr((Val(Mid(pw_ref, ptr + 1, amt)) / 2) - 5)

        total = total - 1
        If total = 0 Then GoTo endfunc
        ptr = ptr + amt + 1
        amt = Val(Mid(pw_ref, ptr, 1))
        asc7 = Chr((Val(Mid(pw_ref, ptr + 1, amt)) + 10) / 4)

        total = total - 1
        If total = 0 Then GoTo endfunc
        ptr = ptr + amt + 1
        amt = Val(Mid(pw_ref, ptr, 1))
        asc8 = Chr((Val(Mid(pw_ref, ptr + 1, amt)) / 6) - 2)

endfunc:
        decryp = asc1 & asc2 & asc3 & asc4 & asc5 & asc6 & asc7 & asc8
    End Function

End Module
