Imports System.ComponentModel
Imports System.Threading
Imports System.Globalization


Public Class FrmLogin
    Dim passchar As String = ""
    Private asDiff As String = ""
    Private cPassword As String
    'Private WithEvents hideTimer As New Timer()
    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Panelchange.Visible = False
        MainConnect()
        'FrmMenu.ShowDialog()

        Showfont()
    End Sub
    Private Sub Showfont()
        pfAn.AddFontFile(Application.StartupPath & "\FontAn\Anantason-Condensed.ttf")
        pfTH.AddFontFile(Application.StartupPath & "\FontAn\TH-Sa\THSarabun Bold.ttf")
        openFileDoc = cPathDoc & "\Legal\Documents"

        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next

        Me.btnChangePass.Font = New Font(pfAn.Families(0), 9, FontStyle.Regular)
        Me.Label1.Font = New Font(pfTH.Families(0), 18, FontStyle.Bold)
        Me.Label3.Font = New Font(pfTH.Families(0), 18, FontStyle.Bold)
        Me.txtUserID.Font = New Font(pfTH.Families(0), 18, FontStyle.Bold)
        Me.txtUserPass.Font = New Font(pfTH.Families(0), 18, FontStyle.Bold)
        Me.txtOldPass.Font = New Font(pfTH.Families(0), 18, FontStyle.Bold)
        Me.txtNewPass.Font = New Font(pfTH.Families(0), 18, FontStyle.Bold)
        Me.txtConPass.Font = New Font(pfTH.Families(0), 18, FontStyle.Bold)

    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click

        If txtUserID.Text = "" Then
            MsgBox("กรุณากรอก " & "User ผู้ใช้งาน", vbInformation + vbOKOnly)
            Exit Sub
        End If
        If txtUserPass.Text = "" Then
            MsgBox("กรุณากรอก Password ผู้ใช้งาน" & lblPass.Text, vbInformation + vbOKOnly)
            Exit Sub
        End If
        MainConnect()

        'Dim sd = DecryptPassword("0537853408365132163227")
        Dim as_enPass As String = ""
        cSql = "Select * from mUser where UserID ='" & txtUserID.Text & "'"
        modCommon.GetExecuteDataTable1(cSql)
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            dt1.Dispose()
            MsgBox("ไม่มีผู้ใช้งานนี้ในระบบ ", vbInformation + vbOKOnly)
            Exit Sub
        Else
            as_enPass = EncryptPassword(txtUserPass.Text)
            If dt1.Rows(0).Item("UserStatus").ToString.Equals("I") Then
                dt1.Dispose()
                MsgBox("รหัสผู้ใช้นี้เลิกใช้งานแล้ว", vbInformation + vbOKOnly)
                Exit Sub
                FrmUnLockUser.ShowDialog()
            End If
            'ชื่อผู้ใช้นี้ถูกล็อค
            If dt1.Rows(0).Item("FlagIU").ToString.Equals("L") Then
                dt1.Dispose()
                MsgBox("ชื่อผู้ใช้นี้ถูกล็อค", vbInformation + vbOKOnly)
                Exit Sub
            End If

            If Not IsDBNull(dt1.Rows(0).Item("UserPassExpire")) Then
                Dim pre_date As String = ""
                Dim ex_date As String = ""
                Dim asDate As Date
                pre_date = GetDateNow("DMY")
                asDate = dt1.Rows(0).Item("UserPassExpire")
                ex_date = asDate.ToString("dd/MM/yyyy", engDateFormat)
                If calDateDiff("d", pre_date, ex_date) > 0 And calDateDiff("d", pre_date, ex_date) <= 10 Then
                    MsgBox("รหัสผ่านจะหมดอายุใน " & asDiff & " วัน กรุณาเปลี่ยนรหัสผ่าน ", vbInformation + vbOKOnly)
                ElseIf calDateDiff("d", pre_date, ex_date) < 0 Then
                    cSql = "update mUser set UserStatus ='D',FlagIU ='L', UserLockDate ='" & GetSmallDateNow("YMD") & "' where userID='" & (Trim(txtUserID.Text)) & "'"
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    MsgBox("ผู้ใช้หมดอายุ โปรดรีเซ็ตรหัสผ่านของคุณ ", vbInformation + vbOKOnly)
                    dt2.Dispose()
                    Exit Sub
                End If
            End If

            If dt1.Rows(0).Item("FlagIU").ToString.Equals("U") Then
                dt1.Dispose()
                MsgBox("รหัสผู้ใช้งานนี้มีการใช้งานอยู่", vbInformation + vbOKOnly)
            ElseIf dt1.Rows(0).Item("UserPassword") = as_enPass Then
                cUserID = dt1.Rows(0).Item("UserID")
                cUserName = dt1.Rows(0).Item("UserName")
                uLoginID = dt1.Rows(0).Item("UserID")
                cUserGroup = dt1.Rows(0).Item("GroupID")
                cUserLevel = dt1.Rows(0).Item("UserLevel")
                cUserRole = dt1.Rows(0).Item("UserRole")
                dt1.Dispose()
                cSql = "update mUser set FlagIU = 'U',LockNo = '0',UserLockDate = NULL where UserID = '" & txtUserID.Text & "'"
                modCommon.GetExecuteNonQuery(cSql)
                'FrmMenu.ShowDialog()
                'ChangeStatusPcontrol()
                FrmMainMenu.ShowDialog()
            Else
                Dim lockno As Double = 0
                If IIf(IsDBNull(dt1.Rows(0).Item("lockno")), 0, dt1.Rows(0).Item("lockno")) = 3 Then
                    MsgBox("ชื่อผู้ใช้นี้ถูกล็อค", vbInformation + vbOKOnly)
                    Exit Sub
                Else
                    lockno = IIf(IsDBNull(dt1.Rows(0).Item("lockno")), 0, dt1.Rows(0).Item("lockno")) + 1
                    cSql = "Update mUser SET LockNo = " & lockno & ",UserLockDate = '" & GetSmallDateNow("YMD") & "' " _
                        & "where userID='" & UCase(Trim(txtUserID.Text)) & "' "
                    modCommon.GetExecuteNonQuery(cSql)
                    If lockno > 0 And lockno < 3 Then
                        MsgBox("รหัสผ่านไม่ถูกต้อง ", vbInformation + vbOKOnly)
                    Else
                        cSql = "Update mUser SET LockNo = " & lockno & ",UserLockDate = '" & GetSmallDateNow("YMD") & "', " _
                        & "FlagIU = 'L' where userID='" & UCase(Trim(txtUserID.Text)) & "' "
                        modCommon.GetExecuteNonQuery(cSql)
                        MsgBox("รหัสผ่านไม่ถูกต้อง ", vbInformation + vbOKOnly)
                        MsgBox("ชื่อผู้ใช้นี้ถูกล็อค", vbInformation + vbOKOnly)
                    End If
                End If
                dt1.Dispose()

                Exit Sub
            End If

        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Close()
    End Sub

    Private Sub txtUserPass_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUserPass.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnOK_Click(Nothing, Nothing)
        End If
    End Sub
    Private MouseIsDown As Boolean = False
    Private MouseIsDownLoc As Point = Nothing
    Private Sub FrmLogin_MouseMove(sender As Object, e As MouseEventArgs) Handles MyBase.MouseMove
        If e.Button = MouseButtons.Left Then
            If MouseIsDown = False Then
                MouseIsDown = True
                MouseIsDownLoc = New Point(e.X, e.Y)
            End If

            Me.Location = New Point(Me.Location.X + e.X - MouseIsDownLoc.X, Me.Location.Y + e.Y - MouseIsDownLoc.Y)
        End If
    End Sub

    Private Sub FrmLogin_MouseUp(sender As Object, e As MouseEventArgs) Handles MyBase.MouseUp
        MouseIsDown = False
    End Sub
    Public Function GetSmallDateNow(as_type As String) As String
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
            cSDate = cDateNow.ToString("yyyy-MM-dd", engDateFormat) & " " & Format(Now, "HH:mm:ss")
        Else
            cSDate = cDateNow.ToString("dd-MM-yyyy", engDateFormat) & " " & Format(Now, "HH:mm:ss")
        End If
        Return cSDate
    End Function
    Function calDateDiff(as_type As String, FromDate As String, ToDate As String) As String
        calDateDiff = DateDiff(as_type, Date2YMD(FromDate), Date2YMD(ToDate))
        asDiff = calDateDiff
    End Function
    Public Function Date2YMD(as_date As String)
        Date2YMD = Mid(as_date, 7, 4) & "/" & Mid(as_date, 4, 2) & "/" & Mid(as_date, 1, 2)
    End Function
    Private Sub btnChangePass_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles btnChangePass.LinkClicked
        PanelLogin.Visible = False
        Panelchange.Visible = True
        Dim cPassword As String = ""
        Dim as_enPass As String = ""
        If txtUserID.Text = "" Then
            MsgBox("กรุณากรอกรหัสผู้ใช้งาน ", vbInformation + vbOKOnly)
            txtUserID.Focus()
            Exit Sub
        End If
        If txtUserPass.Text = "" Then
            MsgBox("กรุณากรอกรหัสผ่าน  ", vbInformation + vbOKOnly)
            txtUserPass.Focus()
            Exit Sub
        End If
        MainConnect()
        cSql = "Select * from mUser where UserID ='" & txtUserID.Text & "'"
        modCommon.GetExecuteDataTable1(cSql)
        dt1 = modCommon.GetExecuteDataTable1(cSql)

        If dt1.Rows.Count = 0 Then
            dt1.Dispose()
            MsgBox("รหัสชื่อผู้ใช้ไม่ถูกต้อง ", vbInformation + vbOKOnly)
            txtUserID.Focus()
            Exit Sub
        Else
            as_enPass = EncryptPassword(txtUserPass.Text)
            If dt1.Rows(0).Item("UserPassword") = as_enPass Then
                If dt1.Rows(0).Item("UserStatus").ToString.Equals("I") Then
                    dt1.Dispose()
                    MsgBox("ชื่อผู้ใช้นี้ไม่ได้ใช้งาน ", vbInformation + vbOKOnly)
                    Exit Sub
                End If
                If dt1.Rows(0).Item("FlagIU").ToString.Equals("L") Then
                    dt1.Dispose()
                    MsgBox("ชื่อผู้ใช้นี้ถูกล็อก", vbInformation + vbOKOnly)
                    Exit Sub
                End If
                If dt1.Rows(0).Item("FlagIU").ToString.Equals("U") Then
                    dt1.Dispose()
                    MsgBox("ชื่อผู้ใช้นี้ ถูกใช้งานอยู่", vbInformation + vbOKOnly)
                    Exit Sub
                End If
                If Not IsDBNull(dt1.Rows(0).Item("UserPassExpire")) Then
                    Dim pre_date As String = ""
                    Dim ex_date As String = ""
                    Dim asDate As Date
                    pre_date = GetDateNow("DMY")
                    asDate = dt1.Rows(0).Item("UserPassExpire")
                    ex_date = asDate.ToString("dd/MM/yyyy", engDateFormat)
                    If calDateDiff("d", pre_date, ex_date) > 0 And calDateDiff("d", pre_date, ex_date) <= 10 Then
                        MsgBox("รหัสผ่านจะหมดอายุใน " & asDiff & " วันกรุณาเปลี่ยนรหัสผ่าน", vbInformation + vbOKOnly)
                    ElseIf calDateDiff("d", pre_date, ex_date) < 0 Then
                        cSql = "update mUser set UserStatus ='D',FlagIU ='L', UserLockDate ='" & GetSmallDateNow("YMD") & "' where userID='" & (Trim(txtUserID.Text)) & "'"
                        dt2 = modCommon.GetExecuteDataTable1(cSql)
                        MsgBox("ผู้ใช้หมดอายุโปรดรีเซ็ตรหัสผ่านของคุณ", vbInformation + vbOKOnly)
                        dt2.Dispose()
                        Exit Sub
                    End If
                End If
                cUserID = dt1.Rows(0).Item("UserID")
                cPassword = dt1.Rows(0).Item("UserPassword")
                cPassword = dt1.Rows(0).Item("UserPassword")
                GenPassword(cPassword)
                Panelchange.Visible = True
                dt1.Dispose()
                ClearText()
                txtUserPass.Focus()
            Else
                Dim lockno As Double = 0
                If IIf(IsDBNull(dt1.Rows(0).Item("lockno")), 0, dt1.Rows(0).Item("lockno")) = 3 Then
                    MsgBox("ชื่อผู้ใช้นี้ถูกล็อก", vbInformation + vbOKOnly)
                    Exit Sub
                Else
                    lockno = IIf(IsDBNull(dt1.Rows(0).Item("lockno")), 0, dt1.Rows(0).Item("lockno")) + 1
                    cSql = "Update mUser SET LockNo = " & lockno & ",UserLockDate = '" & GetSmallDateNow("YMD") & "' " _
                        & "where userID='" & UCase(Trim(txtUserID.Text)) & "' "
                    modCommon.GetExecuteNonQuery(cSql)
                    If lockno > 0 And lockno < 3 Then
                        MsgBox("รหัสผ่านไม่ถูกต้อง", vbInformation + vbOKOnly)
                    Else
                        cSql = "Update mUser SET LockNo = " & lockno & ",UserLockDate = '" & GetSmallDateNow("YMD") & "', " _
                        & "FlagIU = 'L' where userID='" & UCase(Trim(txtUserID.Text)) & "' "
                        modCommon.GetExecuteNonQuery(cSql)
                        MsgBox("รหัสผ่านไม่ถูกต้อง", vbInformation + vbOKOnly)
                        MsgBox("ชื่อผู้ใช้นี้ถูกล็อก", vbInformation + vbOKOnly)
                    End If
                End If
                txtUserPass.Text = ""
                txtUserPass.Focus()
                dt1.Dispose()
                Exit Sub
            End If
        End If

        SendAlert()
    End Sub
    Sub ClearText()
        txtUserPass.Text = ""
    End Sub
    Sub SendAlert()
        txtOldPass.PasswordChar = Nothing
        Me.txtOldPass.Font = New Font(pfTH.Families(0), 18, FontStyle.Bold)
        txtOldPass.Text = "กรอกรหัสผ่านเก่า"
        txtOldPass.ForeColor = Color.Gray

        txtNewPass.PasswordChar = Nothing
        Me.txtNewPass.Font = New Font(pfTH.Families(0), 18, FontStyle.Bold)
        txtNewPass.Text = "กรอกรหัสผ่านใหม่"
        txtNewPass.ForeColor = Color.Gray

        txtConPass.PasswordChar = Nothing
        Me.txtConPass.Font = New Font(pfTH.Families(0), 18, FontStyle.Bold)
        txtConPass.Text = "กรอกยืนยันรหัสผ่าน"
        txtConPass.ForeColor = Color.Gray
    End Sub

    Private Sub btnchangeCancel_Click(sender As Object, e As EventArgs) Handles btnchangeCancel.Click
        Panelchange.Visible = False
        PanelLogin.Visible = True
        lbl2.ForeColor = Color.Beige
        lbl3.ForeColor = Color.Beige
    End Sub

    Private Sub txtOldPass_TextChanged(sender As Object, e As EventArgs) Handles txtOldPass.TextChanged
        If txtOldPass.Text <> "กรอกรหัสผ่านเก่า" Then
            txtOldPass.PasswordChar = "*"
            passchar = "*"
        End If
    End Sub

    Private Sub txtNewPass_TextChanged(sender As Object, e As EventArgs) Handles txtNewPass.TextChanged
        If txtNewPass.Text <> "กรอกรหัสผ่านใหม่" Then
            txtNewPass.PasswordChar = "*"
            passchar = "*"
        End If
    End Sub

    Private Sub txtConPass_TextChanged(sender As Object, e As EventArgs) Handles txtConPass.TextChanged
        If txtConPass.Text <> "กรอกยืนยันรหัสผ่าน" Then
            txtConPass.PasswordChar = "*"
            passchar = "*"
        End If
    End Sub

    Private Sub txtOldPass_Click(sender As Object, e As EventArgs) Handles txtOldPass.Click
        txtOldPass.Text = ""
    End Sub

    Private Sub txtNewPass_Click(sender As Object, e As EventArgs) Handles txtNewPass.Click
        txtNewPass.Text = ""
    End Sub
    Private Sub txtConPass_Click(sender As Object, e As EventArgs) Handles txtConPass.Click
        txtConPass.Text = ""
    End Sub

    Private Sub btnlookpass_Click(sender As Object, e As EventArgs) Handles btnlookpass.Click
        If passchar = "*" Then
            txtOldPass.PasswordChar = Nothing
            txtNewPass.PasswordChar = Nothing
            txtConPass.PasswordChar = Nothing
            passchar = ""
        Else
            txtOldPass.PasswordChar = "*"
            txtNewPass.PasswordChar = "*"
            txtConPass.PasswordChar = "*"
            passchar = "*"
        End If
    End Sub
    Function calDateAdd(as_type As String, as_num As Integer, as_date As String) As String
        Dim cDateAdd As Date
        cDateAdd = DateAdd(as_type, as_num, Date2YMD(as_date))
        calDateAdd = Format(cDateAdd, "yyyy") & "-" & Format(cDateAdd, "MM") & "-" & Format(cDateAdd, "dd")
    End Function
    Sub GenPassword(asPass As String)
        cPassword = asPass
    End Sub
    Private Sub btnchangeOK_Click(sender As Object, e As EventArgs) Handles btnchangeOK.Click
        Dim as_enPass As String = ""
        Dim pre_date As String = ""
        Dim ex_date As String = ""
        Dim SeqNo As Double = 0
        Dim asPass1 As String = ""
        Dim asPass2 As String = ""
        Dim asPass3 As String = ""
        Dim enc_pwdCon As String = EncryptPassword(txtConPass.Text)
        Dim enc_pwdNew As String = EncryptPassword(txtNewPass.Text)
        If txtOldPass.Text = "" Or txtOldPass.Text = "กรอกรหัสผ่านเก่า" Then
            MsgBox("กรุณากรอก รหัสผ่านเก่า", vbInformation + vbOKOnly)
            txtOldPass.Focus()
            Exit Sub
        End If
        If txtNewPass.Text = "" Or txtNewPass.Text = "กรอกรหัสผ่านใหม่" Then
            MsgBox("กรุณากรอก รหัสผ่านใหม่", vbInformation + vbOKOnly)
            txtNewPass.Focus()
            Exit Sub
        End If
        If txtConPass.Text = "" Or txtConPass.Text = "กรอกยืนยันรหัสผ่าน" Then
            MsgBox("กรุณากรอก ยืนยันรหัสผ่าน", vbInformation + vbOKOnly)
            txtConPass.Focus()
            Exit Sub
        End If

        cSql = "Select * from mUser where UserID ='" & cUserID & "'"
        modCommon.GetExecuteDataTable1(cSql)
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim Dec_pwd As String = DecryptPassword(cPassword)

        If txtOldPass.Text <> Dec_pwd Then
            MsgBox("รหัสผ่านเก่าไม่ถูกต้อง", vbInformation + vbOKOnly)
            txtOldPass.Focus()
            Exit Sub
        End If
        If txtNewPass.Text.Length < 6 Then
            MsgBox("รหัสผ่านต้องไม่น้อยกว่า 6", vbInformation + vbOKOnly)
            txtNewPass.Focus()
            Exit Sub
        End If

        If (ContainsSpecialChars(txtNewPass.Text) = False) Then
            MsgBox("Password must included at least one special character", vbInformation + vbOKOnly)
            txtNewPass.Focus()
            Exit Sub
        ElseIf (ContainsSpecialCharsMis(txtNewPass.Text) = True) Then
            MsgBox("Password must not included special character ' ", vbInformation + vbOKOnly)
            txtNewPass.Focus()
            Exit Sub
        ElseIf (ContainsNumric(txtNewPass.Text) = False) Then
            MsgBox("Password must included at least one numeric", vbInformation + vbOKOnly)
            txtNewPass.Focus()
            Exit Sub
        ElseIf (ContainsUpperChars(txtNewPass.Text) = False) Then
            MsgBox("Password must included at least one upper character", vbInformation + vbOKOnly)
            txtNewPass.Focus()
            Exit Sub
        ElseIf (ContainsLowerChars(txtNewPass.Text) = False) Then
            MsgBox("Password must included at least one lower character", vbInformation + vbOKOnly)
            txtNewPass.Focus()
            Exit Sub
        ElseIf (ContainsSpace(txtNewPass.Text) = True) Then
            MsgBox("Password must not included space character", vbInformation + vbOKOnly)
            txtNewPass.Focus()
            Exit Sub
        End If

        Dim chkSeq As Integer
        chkSeq = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
        If txtOldPass.Text = txtNewPass.Text And chkSeq = 0 Then
            MsgBox("ไม่สามารถใช้รหัสผ่านเก่าได้", vbInformation + vbOKOnly)
            txtNewPass.Focus()
            Exit Sub
        End If
        If enc_pwdCon = IIf(IsDBNull(dt1.Rows(0).Item("UserPassword1")), "", dt1.Rows(0).Item("UserPassword1")) Then
            'รหัสผ่านนี้เคยถูกใช้แล้วไม่สามารถใช้ได้
            MsgBox("รหัสผ่านนี้ถูกใช้เป็นครั้งแรกแล้ว ไม่สามารถใช้ได้ กรุณาเปลี่ยนรหัสผ่าน", vbInformation + vbOKOnly)
            dt1.Dispose()
            Exit Sub
        ElseIf enc_pwdCon = IIf(IsDBNull(dt1.Rows(0).Item("UserPassword2")), "", dt1.Rows(0).Item("UserPassword2")) Then
            MsgBox("รหัสผ่านนี้ถูกใช้เป็นครั้งที่สองแล้ว ไม่สามารถใช้ได้ กรุณาเปลี่ยนรหัสผ่าน", vbInformation + vbOKOnly)
            dt1.Dispose()
            Exit Sub
        ElseIf enc_pwdCon = IIf(IsDBNull(dt1.Rows(0).Item("UserPassword3")), "", dt1.Rows(0).Item("UserPassword3")) Then
            MsgBox("รหัสผ่านนี้ถูกใช้ไปแล้วในครั้งที่สาม ไม่สามารถใช้ได้ กรุณาเปลี่ยนรหัสผ่าน", vbInformation + vbOKOnly)
            dt1.Dispose()
            Exit Sub
        ElseIf txtNewPass.Text = txtConPass.Text Then
            If dt1.Rows(0).Item("UserStatus").ToString.Equals("I") Then
                dt1.Dispose()
                MsgBox("ผู้ใช้งานรายนี้ไม่ได้ใช้งาน", vbInformation + vbOKOnly)
                Exit Sub
            End If
            pre_date = GetDateNow("DMY")
            ex_date = calDateAdd("d", 30, pre_date)
            If dt1.Rows(0).Item("FlagIU").ToString.Equals("F") Then
                SeqNo = 1
            Else
                SeqNo = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo")) + 1
            End If
            If SeqNo = 1 Then
                dt1.Rows(0).Item("UserPassword1") = enc_pwdCon
            ElseIf SeqNo = 2 Then
                dt1.Rows(0).Item("UserPassword2") = enc_pwdCon
            ElseIf SeqNo = 3 Then
                dt1.Rows(0).Item("UserPassword3") = enc_pwdCon
            ElseIf SeqNo >= 4 Then
                SeqNo = 1
                dt1.Rows(0).Item("UserPassword1") = enc_pwdCon
                dt1.Rows(0).Item("UserPassword2") = ""
                dt1.Rows(0).Item("UserPassword3") = ""
            End If
            If dt1.Rows(0).Item("FlagIU").ToString.Equals("F") Then
                cSql = "Update mUser Set UserPassword = '" & enc_pwdNew & "',FlagIU = 'N',UserPassExpire='" & ex_date & "', " _
                        & " UserPasswordChangeDate = '" & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat) & "', " _
                        & " UpdateDate = '" & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat) & "', " _
                        & " UserPassword1 = '" & dt1.Rows(0).Item("UserPassword1") & "', SeqNo = '" & SeqNo & "' " _
                        & " where UserID = '" & cUserID & "' and UserStatus = 'A' and FlagIU in ('F','U','N') "
                modCommon.GetExecuteDataTable1(cSql)
                MsgBox("เปลี่ยนรหัสผ่านเรียบร้อย", vbInformation + vbOKOnly)
                Panelchange.Visible = False
            Else
                cSql = "Update mUser Set UserPassword = '" & enc_pwdNew & "',UserPassExpire='" & ex_date & "', " _
                        & " UserPasswordChangeDate = '" & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat) & "', " _
                        & " UpdateDate = '" & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat) & "', " _
                        & " UserPassword1 = '" & dt1.Rows(0).Item("UserPassword1") & "',UserPassword2 = '" & dt1.Rows(0).Item("UserPassword2") & "', " _
                        & " UserPassword3 = '" & dt1.Rows(0).Item("UserPassword3") & "', " _
                        & " SeqNo = '" & SeqNo & "' " _
                        & " where UserID = '" & cUserID & "' and UserStatus = 'A' and FlagIU in ('F','U','N') "
                modCommon.GetExecuteDataTable1(cSql)
                MsgBox("เปลี่ยนรหัสผ่านเรียบร้อย", vbInformation + vbOKOnly)
                Panelchange.Visible = False
            End If
        Else
            lbl2.ForeColor = Color.Red
            lbl3.ForeColor = Color.Red
            MsgBox("รหัสผ่านใหม่ ไม่เหมือนกับ ยืนยันรหัสผ่าน", vbInformation + vbOKOnly)
            txtConPass.Focus()
            Exit Sub
        End If
        PanelLogin.Visible = True
        Panelchange.Visible = False
    End Sub
    Function ContainsSpecialChars(s As String) As Boolean
        Return s.IndexOfAny("[~`!@#$%^&*()-+=|{}:;.,<>/?'] ".ToCharArray) <> -1
    End Function
    Function ContainsNumric(s As String) As Boolean
        Return s.IndexOfAny("0123456789".ToCharArray) <> -1
    End Function
    Function ContainsUpperChars(s As String) As Boolean
        Return s.IndexOfAny("ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray) <> -1
    End Function
    Function ContainsLowerChars(s As String) As Boolean
        Return s.IndexOfAny("abcdefghijklmnopqrstuvwxyz".ToCharArray) <> -1
    End Function
    Function ContainsSpace(s As String) As Boolean
        Return s.IndexOfAny(" ".ToCharArray) <> -1
    End Function
    Function ContainsSpecialCharsMis(s As String) As Boolean
        Return s.IndexOfAny("'".ToCharArray) <> -1
    End Function

    Private Sub txtUserID_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUserID.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub btnLookPassLogin_Click(sender As Object, e As EventArgs) Handles btnlookpasslogin.Click
        ' แสดงรหัสผ่าน
        txtUserPass.PasswordChar = vbNullChar

        ' เริ่มจับเวลา 1 วินาที
        tmrShowPass.Interval = 1000
        tmrShowPass.Start()
    End Sub
    Private Sub tmrShowPass_Tick(sender As Object, e As EventArgs) Handles tmrShowPass.Tick
        ' กลับไปซ่อนรหัส
        txtUserPass.PasswordChar = "*"c

        ' หยุด Timer ไม่ให้ทำงานซ้ำ
        tmrShowPass.Stop()
    End Sub


End Class