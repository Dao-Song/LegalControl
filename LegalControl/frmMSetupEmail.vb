Public Class frmMSetupEmail

    Dim THDateFormat As IFormatProvider = New Globalization.CultureInfo("th-TH").DateTimeFormat
    Private _NMail As Integer
    Public Property Number() As Integer
        Get
            Return _NMail
        End Get
        Set(ByVal value As Integer)
            _NMail = value
        End Set
    End Property
    Private _Flag As String
    Public Property FlagS() As String
        Get
            Return _Flag
        End Get
        Private Set(ByVal value As String)
            _Flag = value
        End Set
    End Property
    Private _MailEdit As String
    Public Property MailID() As String
        Get
            Return _MailEdit
        End Get
        Private Set(ByVal value As String)
            _MailEdit = value
        End Set
    End Property

    Private pwd As Char = "*"
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
    Private Sub frmMSetupEmail_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'cSql = "select * from mControl where sysdesc1= 'MAIL' and sysdesc2= 'LEGAL-IN' and sysvalue2='Head'  "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count = 0 Then
        '    cSql = "insert into mControl (sysdesc1,sysdesc2,sysdate,sysvalue,sysvalue2) values " _
        '                & " ('MAIL','LEGAL-IN','" & DateTime.Now.ToString("yyyy", engDateFormat) & "','1','Head') "
        '    GetExecuteDataTable1(cSql)
        'End If
        'dt1.Dispose()
        FlagS = "NEW"
        LoadFont()
        InitScreen()
        showUser()
        'ShowEmail()
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.DgvMail, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.DgvMail.AlternatingRowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.DgvMail.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.DgvMail.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.DgvMail.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.DgvMail.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.DgvMail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    'Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
    '    cleartext()
    '    InitScreen()
    'End Sub
    Private Sub btnExit_Click_1(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        FlagS = "NEW"
        InitScreen()
    End Sub
    Sub cleartext()
        FlagS = "NEW"
        Number = 0
        txtSendNo.Text = ""
        txtSendMail.Text = ""
        txtPass.Text = ""
        txtSub.Text = ""
        txtMass.Text = ""
        txtReceiveID.Text = ""
        chkLaw.Checked = False
        chkSue.Checked = False
        chkAuthority.Checked = False
        cboAsignID.SelectedIndex = 0
    End Sub
    Private Sub showUser()
        cSql = "select  UserID,UserName"
        cSql &= " from mUser Where UserLevel='S' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cboAsignID.DataSource = dt1
        cboAsignID.ValueMember = "UserID"
        cboAsignID.DisplayMember = "UserName"
        cboAsignID.SelectedIndex = 0

    End Sub
    Private Sub InitScreen()
        cSql = "select MailID
                ,case MailStatus when'R' then 'ขออนุมัติส่งฟ้อง' when'A' then 'ผู้มีอำนาจในการอนุมัติส่งฟ้อง' end MStatus
                ,MailPassword
                ,MailToCC
                ,Subject
                ,Message
                ,MailSender
                ,ApprovalUser
                ,MailSeadStat
                ,MailStatus
                from pLegalSendMail 
                where MailSender not in ('MAILNo') order by MailID"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        DgvMail.DataSource = dt1
        modify()
        dt1.Dispose()
    End Sub

    Sub modify()
        DgvMail.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        DgvMail.Columns(0).Visible = False
        DgvMail.Columns(1).HeaderText = "Type"
        DgvMail.Columns(1).Width = 200
        DgvMail.Columns(2).HeaderText = "Mail No."
        DgvMail.Columns(2).Width = 100
        DgvMail.Columns(3).HeaderText = "Detail"
        DgvMail.Columns(3).Width = 200
        DgvMail.Columns(3).Visible = False
        DgvMail.Columns(4).HeaderText = "Subject"
        DgvMail.Columns(4).Width = 250
        DgvMail.Columns(5).HeaderText = "Massage"
        DgvMail.Columns(5).Width = 400
        DgvMail.Columns(6).Visible = False
        DgvMail.Columns(7).Visible = False
        DgvMail.Columns(8).Visible = False
        DgvMail.Columns(9).Visible = False
    End Sub
    Private Sub ShowEmail()
        Dim GetName1 As String = ""
        Dim coType As String = ""
        Dim coTypeDesc As String = ""

        DgvMail.Rows.Clear()
        With DgvMail
            cSql = "select * from mControl where sysdesc1= 'MAIL' and sysdesc2 IN ('LEGAL-IN') and sysvalue2 not in ('Head')"
            dt1 = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dt1.Rows.Count - 1
                .Rows.Add(dt1.Rows(i).Item("sysvalue"), dt1.Rows(i).Item("sysvalue3"), dt1.Rows(i).Item("sysdesc2"), dt1.Rows(i).Item("sysdesc4"))
            Next
        End With
        dt1.Dispose()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If chkLaw.Checked = False Then
            If chkAuthority.Checked = False And chkSue.Checked = False Then
                MsgBox("กรุณเลือกา " & chkAuthority.Text & " หรือ " & chkSue.Text, MsgBoxStyle.Information)
                chkLaw.Focus()
                Exit Sub
            End If
        End If

        'If Trim(txtSendMail.Text) = "" Then
        '    MsgBox("กรุณากรอก อีเมลผู้ส่งจดหมาย", MsgBoxStyle.Information)
        '    txtSendMail.Focus()
        '    Exit Sub
        'End If
        'If Trim(txtPass.Text) = "" Then
        '    MsgBox("กรุณากรอก รหัสผ่านอีเมลผู้ส่ง", MsgBoxStyle.Information)
        '    txtPass.Focus()
        '    Exit Sub
        'End If
        'If chkLaw.Checked = False Then
        '    If Trim(txtReceiveID.Text) = "" Then
        '        MsgBox("กรุณากรอก อีเมลผู้รับจดหมาย ", MsgBoxStyle.Information)
        '        txtSub.Focus()
        '        Exit Sub
        '    End If
        'End If

        If Trim(txtSub.Text) = "" Then
            MsgBox("กรุณากรอก Subject ", MsgBoxStyle.Information)
            txtSub.Focus()
            Exit Sub
        End If
        If Trim(txtMass.Text) = "" Then
            MsgBox("กรุณากรอก Massage", MsgBoxStyle.Information)
            txtMass.Focus()
            Exit Sub
        End If
        Dim flagSue As String = ""
        Dim flagSend As String = ""
        Dim MailNo As String = ""
        If chkLaw.Checked = True Then
            flagSend = "S"
        End If
        If chkSue.Checked = True Then
            flagSue = "R"
            MailNo = "Request"
        ElseIf chkAuthority.Checked = True Then
            flagSue = "A"
            MailNo = "Approval"
        End If
        Try
            BeginTran()
            Dim NoMail As Integer = 1

            'cSql = "select * from pLegalSendMail where MailSender= '" & MailNo & "' "
            'dt1 = modCommon.GetExecuteDataTable1(cSql)
            'If dt1.Rows.Count > 0 Then
            '    'If CDbl(dt1.Rows(0).Item("sysvalue").ToString) <> 1 Then
            '    '    NoMail = (CDbl(dt1.Rows(0).Item("sysvalue").ToString) + 1)
            '    'End If
            '    cSql = "Update pLegalSendMail SET MailPassword='" & Trim(txtSendNo.Text) & "' ,MailToCC='จำนวนที่ต้องการส่ง' "
            '    cSql &= " ,UpdateUser = '" & Trim(cUserID) & "' "
            '    cSql &= " ,UpdateDate = '" & Trim(Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat)) & "' "
            '    cSql += " WHERE MailSender='" & MailNo & "' "
            '    GetExecuteDataTable1(cSql)
            'Else
            '    cSql = "insert into pLegalSendMail (MailSender,MailPassword,MailToCC,CreateUser,CreateDate)"
            '    cSql &= "  values ("
            '    cSql &= "'" & MailNo & "',"
            '    cSql &= "'" & Trim(txtSendNo.Text) & "',"
            '    cSql &= "'จำนวนที่ต้องการส่ง' ,"
            '    cSql &= "'" & Trim(cUserID) & "',"
            '    cSql &= "'" & Trim(Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat)) & "' "
            '    cSql &= ")"
            '    GetExecuteDataTable1(cSql)
            'End If
            'dt1.Dispose()
            cSql = "select * from pLegalSendMail where MailSender= '" & MailNo & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then

                cSql = " update pLegalSendMail set"
                cSql &= " MailSender = '" & MailNo & "',"
                cSql &= " MailPassword = '" & Trim(txtSendNo.Text) & "',"
                cSql &= " MailToCC = 'จำนวนที่ต้องการส่ง',"
                cSql &= " MailSeadStat = '', "
                cSql &= " MailStatus = '" & Trim(flagSue) & "', "
                cSql &= " Subject = '" & Trim(txtSub.Text) & "' ,"
                cSql &= " Message = '" & Trim(txtMass.Text) & "',"
                cSql &= " ApprovalUser = '" & Trim(cboAsignID.SelectedValue) & "',"
                cSql &= " UpdateUser = '" & Trim(cUserID) & "', "
                cSql &= " UpdateDate = '" & Trim(Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat)) & "' "
                cSql &= " WHERE MailID='" & Trim(MailID) & "'  "

                GetExecuteDataTable1(cSql)
            Else
                cSql = "insert into pLegalSendMail (MailSender,MailPassword,MailToCC,MailSeadStat,
                        MailStatus,Subject,Message,ApprovalUser,CreateUser,CreateDate)"
                cSql &= "  values ("
                cSql &= " '" & MailNo & "',"
                cSql &= " '" & Trim(txtSendNo.Text) & "',"
                cSql &= " 'จำนวนที่ต้องการส่ง',"
                cSql &= " '',"
                cSql &= " '" & Trim(flagSue) & "',"
                cSql &= " '" & Trim(txtSub.Text) & "',"
                cSql &= " '" & Trim(txtMass.Text) & "',"
                cSql &= " '', "
                cSql &= " '" & Trim(cUserID) & "',"
                cSql &= " '" & Trim(Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat)) & "' "
                cSql &= ")"
                GetExecuteDataTable1(cSql)
            End If
            dt1.Dispose()

            CommitTran()
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)

            cleartext()
            InitScreen()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try


    End Sub


    Private Sub DgvMail_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvMail.CellClick
        If DgvMail.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If
        FlagS = "Edit"
        With DgvMail.CurrentRow
            MailID = DgvMail.Rows(e.RowIndex).Cells(0).Value.ToString
            txtSendNo.Text = DgvMail.Rows(e.RowIndex).Cells(2).Value.ToString
            'Number = DgvMail.Rows(e.RowIndex).Cells(2).Value.ToString
            txtSendMail.Text = DgvMail.Rows(e.RowIndex).Cells(1).Value.ToString
            txtPass.Text = DgvMail.Rows(e.RowIndex).Cells(2).Value.ToString
            txtReceiveID.Text = DgvMail.Rows(e.RowIndex).Cells(3).Value.ToString
            txtSub.Text = DgvMail.Rows(e.RowIndex).Cells(4).Value.ToString
            txtMass.Text = DgvMail.Rows(e.RowIndex).Cells(5).Value.ToString
            cboAsignID.SelectedValue = DgvMail.Rows(e.RowIndex).Cells(7).Value.ToString
            If Trim(DgvMail.Rows(e.RowIndex).Cells(6).Value) = "R" Then
                chkSue.Checked = True
                ' chkLaw.Checked = False
                chkAuthority.Checked = False
            ElseIf Trim(DgvMail.Rows(e.RowIndex).Cells(9).Value) = "A" Then
                chkAuthority.Checked = True
                'chkLaw.Checked = False
                chkSue.Checked = False
            Else
                chkAuthority.Checked = False
                ' chkLaw.Checked = False
                chkSue.Checked = True
            End If
            If Trim(IsDBNull(DgvMail.Rows(e.RowIndex).Cells(8).Value)) Then
                chkLaw.Checked = False
            ElseIf Trim(DgvMail.Rows(e.RowIndex).Cells(8).Value) = "S" Then
                chkLaw.Checked = True
            Else
                chkLaw.Checked = False
            End If


        End With
        'cSql = "select MailPassword from pLegalSendMail where MailSender ='MAILNo' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    txtSendNo.Text = Trim(dt1.Rows(0).Item(0))
        'End If

    End Sub
    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(txtSendMail.Text) = "" Then Exit Sub
        If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            cSql = " select * from pLegalSendMail WHERE MailID='" & Trim(MailID) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = "Delete pLegalSendMail WHERE MailID='" & Trim(MailID) & "' "
                GetExecuteDataTable1(cSql)

            End If
            MsgBox("Delete Complete", MsgBoxStyle.Information)
            Number = 0
            cleartext()
            chkLaw.Checked = False
            chkSue.Checked = False
            InitScreen()
        End If

    End Sub

    Private Sub btnListAsign_Click(sender As Object, e As EventArgs) Handles btnListAsign.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find User"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            cboAsignID.SelectedValue = frm.FindId
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        cleartext()
        InitScreen()
    End Sub


    'Private Sub DgvMail_CellFormatting(ByVal sender As Object, ByVal e As DataGridViewCellFormattingEventArgs) Handles DgvMail.CellFormatting
    '    If FlagS = "NEW" Then
    '        If (e.ColumnIndex = 4) Then
    '            DgvMail.Rows(e.RowIndex).Cells(4).Value = New String(pwd, DgvMail.Rows(e.RowIndex).Cells(4).Value.ToString.Length)
    '        End If
    '    End If

    'End Sub
    'Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
    '    If chkLaw.Checked = False Then
    '        If chkAuthority.Checked = False And chkSue.Checked = False Then
    '            MsgBox("กรุณเลือกา " & chkAuthority.Text & " หรือ " & chkSue.Text, MsgBoxStyle.Information)
    '            chkLaw.Focus()
    '            Exit Sub
    '        End If
    '    End If

    '    If Trim(txtSendMail.Text) = "" Then
    '        MsgBox("กรุณากรอก อีเมลผู้ส่งจดหมาย", MsgBoxStyle.Information)
    '        txtSendMail.Focus()
    '        Exit Sub
    '    End If
    '    If Trim(txtPass.Text) = "" Then
    '        MsgBox("กรุณากรอก รหัสผ่านอีเมลผู้ส่ง", MsgBoxStyle.Information)
    '        txtPass.Focus()
    '        Exit Sub
    '    End If
    '    If chkLaw.Checked = False Then
    '        If Trim(txtReceiveID.Text) = "" Then
    '            MsgBox("กรุณากรอก อีเมลผู้รับจดหมาย ", MsgBoxStyle.Information)
    '            txtSub.Focus()
    '            Exit Sub
    '        End If
    '    End If

    '    If Trim(txtSub.Text) = "" Then
    '        MsgBox("กรุณากรอก Subject ", MsgBoxStyle.Information)
    '        txtSub.Focus()
    '        Exit Sub
    '    End If
    '    If Trim(txtMass.Text) = "" Then
    '        MsgBox("กรุณากรอก Massage", MsgBoxStyle.Information)
    '        txtMass.Focus()
    '        Exit Sub
    '    End If
    '    Dim flagSue As String = ""
    '    Dim flagSend As String = ""
    '    If chkLaw.Checked = True Then
    '        flagSend = "S"
    '    End If
    '    If chkSue.Checked = True Then
    '        flagSue = "A"
    '    ElseIf chkAuthority.Checked = True Then
    '        flagSue = "P"
    '    End If
    '    Try
    '        BeginTran()
    '        Dim NoMail As Integer = 1
    '        cSql = "select * from pLegalSendMail where MailSender= 'MAILNo'"
    '        dt1 = modCommon.GetExecuteDataTable1(cSql)
    '        If dt1.Rows.Count > 0 Then
    '            'If CDbl(dt1.Rows(0).Item("sysvalue").ToString) <> 1 Then
    '            '    NoMail = (CDbl(dt1.Rows(0).Item("sysvalue").ToString) + 1)
    '            'End If
    '            cSql = "Update pLegalSendMail SET MailPassword='" & Trim(txtSendNo.Text) & "' ,MailToCC='จำนวนที่ต้องการส่ง' "
    '            cSql &= " ,UpdateUser = '" & Trim(cUserID) & "' "
    '            cSql &= " ,UpdateDate = '" & Trim(Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat)) & "' "
    '            cSql += " WHERE MailSender='MAILNo' "
    '            GetExecuteDataTable1(cSql)
    '        Else
    '            cSql = "insert into pLegalSendMail (MailSender,MailPassword,MailToCC,CreateUser,CreateDate)"
    '            cSql &= "  values ("
    '            cSql &= "'MAILNo',"
    '            cSql &= "'" & Trim(txtSendNo.Text) & "',"
    '            cSql &= "'จำนวนที่ต้องการส่ง' ,"
    '            cSql &= "'" & Trim(cUserID) & "',"
    '            cSql &= "'" & Trim(Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat)) & "' "
    '            cSql &= ")"
    '            GetExecuteDataTable1(cSql)
    '        End If
    '        dt1.Dispose()

    '        If FlagS = "Edit" Then
    '            cSql = " update pLegalSendMail set"
    '            cSql &= " MailSender = '" & Trim(txtSendMail.Text) & "',"
    '            cSql &= " MailPassword = '" & Trim(txtPass.Text) & "',"
    '            cSql &= " MailToCC = '" & Trim(txtReceiveID.Text) & "',"
    '            cSql &= " MailSeadStat = '" & Trim(flagSend) & "', "
    '            cSql &= " MailStatus = '" & Trim(flagSue) & "', "
    '            cSql &= " Subject = '" & Trim(txtSub.Text) & "' ,"
    '            cSql &= " Message = '" & Trim(txtMass.Text) & "',"
    '            cSql &= " ApprovalUser = '" & Trim(cboAsignID.SelectedValue) & "',"
    '            cSql &= " UpdateUser = '" & Trim(cUserID) & "', "
    '            cSql &= " UpdateDate = '" & Trim(Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat)) & "' "
    '            cSql &= " WHERE MailID='" & Trim(MailID) & "'  "

    '            GetExecuteDataTable1(cSql)
    '        Else
    '            cSql = "insert into pLegalSendMail (MailSender,MailPassword,MailToCC,MailSeadStat,
    '                    MailStatus,Subject,Message,ApprovalUser,CreateUser,CreateDate)"
    '            cSql &= "  values ("
    '            cSql &= "'" & Trim(txtSendMail.Text) & "',"
    '            cSql &= "'" & Trim(txtPass.Text) & "',"
    '            cSql &= "'" & Trim(txtReceiveID.Text) & "',"
    '            cSql &= "'" & Trim(flagSend) & "',"
    '            cSql &= "'" & Trim(flagSue) & "',"
    '            cSql &= "'" & Trim(txtSub.Text) & "',"
    '            cSql &= "'" & Trim(txtMass.Text) & "',"
    '            cSql &= "'" & Trim(cboAsignID.SelectedValue) & "', "
    '            cSql &= "'" & Trim(cUserID) & "',"
    '            cSql &= "'" & Trim(Now.ToString("yyyy-MM-dd HH:mm:ss", engDateFormat)) & "' "
    '            cSql &= ")"
    '            GetExecuteDataTable1(cSql)
    '        End If

    '        CommitTran()
    '        MsgBox("Save Complete", MsgBoxStyle.Information)

    '        cleartext()
    '        InitScreen()
    '    Catch ex As Exception
    '        RollbackTran()
    '        MsgBox(ex.ToString(), MsgBoxStyle.Critical)
    '    End Try


    'End Sub
End Class