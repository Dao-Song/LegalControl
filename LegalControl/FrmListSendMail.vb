Public Class FrmListSendMail
    Public ConID As String = ""
    Public ConName As String = ""
    Public FlagSend As String = ""
    Public MailSendPass As String = ""
    Public sendNo As Integer = 0
    Public MailNo As String = ""
    Public GetConID As String = ""
    'Dim _GetStatus As String
    'Public Property GetStatus() As String
    '    Get
    '        Return _GetStatus
    '    End Get
    '    Set(ByVal value As String)
    '        _GetStatus = value
    '    End Set
    'End Property

    'Public Sub New(status As String)
    '    InitializeComponent()
    'End Sub
    Private Sub FrmListSendMail_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        showListView()
        txtCourtfee.Text = 0
        'If FlagSend = "S" Then
        '    LblMenu.Text = "ส่งเมลแจ้งโอนลูกหนี้กฎหมาย"
        'ElseIf FlagSend = "A" Then
        '    LblMenu.Text = "ส่งเมลแจ้งโอนลูกหนี้กฎหมาย" 'ส่งเมลอนุมัติแจ้งโอนกฎหมายลูกหนี้
        'ElseIf FlagSend = "P" Then
        '    LblMenu.Text = "อนุมัติแจ้งโอนกฎหมายลูกหนี้"
        'End If
        If GetConID <> "" Then

            ' แยก ConID หลายค่าออกจากกันด้วยเครื่องหมายคอมมา
            Dim arrConID As String() = GetConID.Split(","c)

            For Each ConID As String In arrConID
                ConID = ConID.Trim()

                ' UPDATE pLegalContract
                cSql = "UPDATE pLegalContract SET ApprvSueNo='" & Trim(txtSendNo.Text) & "' " &
               " WHERE ConID='" & ConID & "'"
                GetExecuteDataTable1(cSql)

                ' UPDATE pLoanBalance
                cSql = "UPDATE pLoanBalance SET Court_Fee='" & CDbl(Trim(txtCourtfee.Text)) & "' WHERE ConID='" & ConID & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            Next

        End If
    End Sub
    Private Sub UnloadMe()
        Me.Close()
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next

        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.Panel2.Font = New Font(pfTH.Families(0), 6, FontStyle.Bold)
        Me.btnsendmail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtMass.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtSub.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub showListView()

        If FlagSend = "A" Then
            MailNo = "Approval"
        Else
            MailNo = "Request"
        End If
        cSql = "select MailPassword from pLegalSendMail where MailSender ='" & Trim(MailNo) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtSendNo.Text = Trim(dt1.Rows(0).Item(0))
        End If
        dt1.Dispose()

        cSql = "select  UserEmail"
        cSql &= " from mUser where UserID='" & cUserID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtSendMail.Text = Trim(dt1.Rows(0).Item(0))
        End If
        dt1.Dispose()
        'cSql = "select MailSender,MailPassword from pLegalSendMail where MailSeadStat ='" & Trim("S") & "'"
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    txtSendMail.Text = Trim(dt1.Rows(0).Item(0))
        '    MailSendPass = Trim(dt1.Rows(0).Item(1))
        '    txtPass.Text = MailSendPass
        'End If
        'dt1.Dispose()


        'Dim searchmail As String = ""
        'If FlagSend = "S" Then
        '    searchmail = "A','P"
        'ElseIf FlagSend = "A" Then
        '    searchmail = "P"
        'Else
        '    searchmail = "S','A','P"
        'End If
        'If FlagSend = "P" Then
        '    cSql = "select DISTINCT MailToCC as 'MailId' ,MailToCC from pLegalSendMail where MailStatus  in ('" & Trim(searchmail) & "') "
        'Else
        '    cSql = "select MailId,MailToCC from pLegalSendMail where MailStatus  in ('" & Trim(searchmail) & "') "
        'End If
        cSql = "select UserID,UserEmail from mUser where UserLevel ='S' and isnull(UserEmail,'') <> '' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        dt1.Rows.InsertAt(row, 0)
        cboReceive.DataSource = dt1
        cboReceive.ValueMember = "UserID"
        cboReceive.DisplayMember = "UserEmail"


        Dim info = BuildMailMessage(
                      cboReceive.SelectedValue.ToString(),
                      FlagSend,
                      MailNo,
                      ConName,
                      GetConID,
                      txtCourtfee.Text
                  )

        txtSub.Text = info.Subject
        txtMass.Text = info.Body
        txtSendNo.Text = info.SendNo

    End Sub

    Private Sub cboReceive_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboReceive.SelectedIndexChanged

        'Dim info = BuildMailMessage(
        '              cboReceive.SelectedValue.ToString(),
        '              FlagSend,
        '              MailNo,
        '              ConName,
        '              GetConID,
        '              txtCourtfee.Text
        '          )

        'txtSub.Text = info.Subject
        'txtMass.Text = info.Body
        'txtSendNo.Text = info.SendNo

    End Sub
    Public Function BuildMailMessage(receiveID As String,
                                 flagSend As String,
                                 mailNo As String,
                                 conName As String,
                                 getConID As String,
                                 courtFeeText As String) As MailResult

        Dim result As New MailResult
        Dim dtUser As DataTable
        Dim dtMail As DataTable
        Dim CName As String = ""
        Dim Sincerely As String = ""
        Dim courtFee As String = ChkNumber(courtFeeText).ToString("#,##")

        '-----------------------------------------
        ' 1) ดึงชื่อผู้รับ — ไม่มีเงื่อนไข receiveID แล้ว
        '-----------------------------------------
        cSql = "Select * from mUser where UserID = '" & receiveID & "'"
        dtUser = modCommon.GetExecuteDataTable1(cSql)

        If dtUser.Rows.Count > 0 Then
            CName = "(" & Trim(dtUser.Rows(0).Item(1)) & ")"
        Else
            CName = ""       ' ไม่มีข้อมูลก็ปล่อยค่าว่าง
        End If
        dtUser.Dispose()

        cSql = "Select * from mUser where UserID = '" & cUserID & "'"
        dtUser = modCommon.GetExecuteDataTable1(cSql)

        If dtUser.Rows.Count > 0 Then
            Sincerely = Trim(dtUser.Rows(0).Item(1))
        Else
            Sincerely = "......."       ' ไม่มีข้อมูลก็ปล่อยค่าว่าง
        End If
        dtUser.Dispose()

        '-----------------------------------------
        ' 2) ดึง template mail จาก pLegalSendMail
        '-----------------------------------------
        cSql = "select * from pLegalSendMail where MailSender = '" & Trim(mailNo) & "'"
        dtMail = modCommon.GetExecuteDataTable1(cSql)

        If dtMail.Rows.Count > 0 Then
            result.Subject = Trim(dtMail.Rows(0).Item(6)) & " สัญญากู้ยืมเงิน " & getConID
            result.SendNo = Trim(dtMail.Rows(0).Item(2))
        Else
            result.Subject = "พิจารณาอนุมัติ สัญญากู้ยืมเงิน " & getConID
            result.SendNo = "1"
        End If

        '-----------------------------------------
        ' 3) สร้าง header "เรียน ..."
        '-----------------------------------------
        Dim recipientName As String
        Select Case flagSend
            Case "P"
                recipientName = "ผู้จัดการใหญ่ (นอกเหนือจากอำนาจอนุมัติของผู้ช่วยผู้จัดการใหญ่)"
            Case "R"
                recipientName = "ผู้จัดการอาวุโสฝ่ายกฎหมาย"
            Case Else
                recipientName = "......"
        End Select

        Dim splitHeader As String = "เรียน " & recipientName & CName & vbCrLf & vbNewLine


        '-----------------------------------------
        ' 4) กำหนด BODY ตามประเภท flagSend
        '-----------------------------------------
        Select Case flagSend

            Case "A"
                result.Body =
                splitHeader &
                "อนุมัติฟ้องคดีลูกหนี้ ตาม" & conName & vbCrLf &
                " และอนุมัติเบิกค่าธรรมเนียมศาล " & courtFee & " บาท เพื่อนำไปชำระในวันที่ยื่นฟ้องคดี " & vbCrLf &
                vbNewLine &
                " ด้วยความนับถือ " & vbNewLine & " " & Sincerely

            Case "P"
                result.Body =
                splitHeader &
                "ขออนุมัติฟ้องคดีลูกหนี้ ตาม" & conName & vbCrLf &
                " และขออนุมัติเบิกค่าธรรมเนียมศาล " & courtFee & " บาท เพื่อนำไปชำระในวันที่ยื่นฟ้องคดี " & vbCrLf &
                " จึงเรียนมาเพื่อขอพิจารณาอนุมัติ" & vbCrLf &
                vbNewLine &
                " ด้วยความนับถือ " & vbNewLine & " " & Sincerely

            Case "R"
                result.Body =
                splitHeader &
                "ขออนุมัติฟ้องคดีลูกหนี้ ตาม" & conName & vbCrLf &
                " และขออนุมัติเบิกค่าธรรมเนียมศาล " & courtFee & " บาท เพื่อนำไปชำระในวันที่ยื่นฟ้องคดี " & vbCrLf &
                " จึงเรียนมาเพื่อขอพิจารณาอนุมัติ" & vbCrLf &
                vbNewLine &
                " ด้วยความนับถือ " & vbNewLine & " " & Sincerely

            Case Else
                result.Body =
                splitHeader &
                "ขออนุมัติฟ้องคดีลูกหนี้ ตาม" & conName & vbCrLf &
                " และขออนุมัติเบิกค่าธรรมเนียมศาล " & courtFee & " บาท เพื่อนำไปชำระในวันที่ยื่นฟ้องคดี " & vbCrLf &
                " จึงเรียนมาเพื่อขอพิจารณาอนุมัติ" & vbCrLf &
                vbNewLine &
                " ด้วยความนับถือ " & vbNewLine & " " & Sincerely

        End Select

        Return result

    End Function



    Private Sub btnsendmail_Click(sender As Object, e As EventArgs) Handles btnsendmail.Click
        If Trim(txtSendMail.Text) = "" Then
            MsgBox("กรุณากรอก อีเมลผู้ส่งจดหมาย", MsgBoxStyle.Information)
            txtSendMail.Focus()
            Exit Sub
        End If
        If Trim(txtPass.Text) = "" Then
            MsgBox("กรุณากรอก รหัสผ่านอีเมลผู้ส่ง", MsgBoxStyle.Information)
            txtPass.Focus()
            Exit Sub
        End If
        If cboReceive.SelectedIndex = 0 Then
            MsgBox("กรุณาเลือก หรือกรอก อีเมลผู้รับจดหมาย", MsgBoxStyle.Information)
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        If GetConID <> "" Then

            ' แยก ConID หลายค่าออกจากกันด้วยเครื่องหมายคอมมา
            Dim arrConID As String() = GetConID.Split(","c)

            For Each ConID As String In arrConID
                ConID = ConID.Trim()

                ' UPDATE pLegalContract
                cSql = "UPDATE pLegalContract SET ApprvSueNo='" & Trim(txtSendNo.Text) & "' " &
               " WHERE ConID='" & ConID & "'"
                GetExecuteDataTable1(cSql)

                ' UPDATE pLoanBalance
                cSql = "UPDATE pLoanBalance SET Court_Fee='" & CDbl(Trim(txtCourtfee.Text)) & "' WHERE ConID='" & ConID & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            Next

        End If


        If txtPass.Text.Trim <> "" Then
            MailSendPass = txtPass.Text.Trim
        End If
        sendmailapprove(txtSendMail.Text, txtCCMail.Text, MailSendPass, Trim(cboReceive.Text), txtSub.Text, txtMass.Text)
        Me.Cursor = Cursors.Default
        sendNo = sendNo + 1

    End Sub

    Private Sub FrmListSendMail_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If MessageBox.Show("คุณต้องการปิดใช่หรือไม่ ?", "ยืนยัน", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.OK Then
            If sendNo = ChkNumber(txtSendNo.Text) Then
                e.Cancel = False
            Else
                If FlagSend = "A" Then
                    If txtSendMail.Text = "" Then
                        e.Cancel = False
                    Else
                        Dim textMag As String = "ส่งเมลแจ้งโอนลูกหนี้กฎหมาย ยังไม่ครบตามจำนวนการส่งเมลที่ตั้งไว้ "
                        MsgBox(textMag & vbCrLf & "กรุณาทำการส่ง E-mail อีกครั้ง ", MsgBoxStyle.Information)
                        e.Cancel = True
                    End If

                End If
            End If
        Else
            e.Cancel = True
        End If
    End Sub

    Private Sub txtCourtfee_LostFocus(sender As Object, e As EventArgs) Handles txtCourtfee.LostFocus
        txtCourtfee.Text = ChkNumber(txtCourtfee.Text).ToString("#,##")
        Dim info = BuildMailMessage(
                      cboReceive.SelectedValue.ToString(),
                      FlagSend,
                      MailNo,
                      ConName,
                      GetConID,
                      txtCourtfee.Text
                  )

        txtSub.Text = info.Subject
        txtMass.Text = info.Body
        txtSendNo.Text = info.SendNo
    End Sub
End Class

Public Class MailResult
    Public Property Subject As String
    Public Property Body As String
    Public Property SendNo As String
End Class
