Public Class frmMLawDealer
    Dim cLocFile As String = ""

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        txtID.Text = Genid()
        InitScreen()
        RefreshListView()
    End Sub
    Function Genid()
        Dim sql As String
        Dim id As String = "A001"
        sql = "select max(DealerID) as id FROM mLawDealer"
        dt1 = modCommon.GetExecuteDataTable1(sql)
        If dt1.Rows.Count > 0 Then
            If dt1.Rows(0).Item(0).ToString = "" Then
                id = "A001"
            Else
                id = "A" & CDbl(dt1.Rows(0).Item(0).ToString.Substring(1, 3) + 1).ToString("00#")
            End If
        End If
        Return id
    End Function
    Private Sub InitScreen()
        txtID.Text = Genid()
        txtName.Text = ""
        txtAddr.Text = ""
        cboProvID.Text = ""
        cboAumperID.Text = ""
        cboTambonID.Text = ""
        txtPost.Text = ""
        txtRegist.Text = ""
        dtpIssue.Text = dtpIssue.Text = "  /  /"
        cboBankID.Text = ""
        txtAccNo.Text = ""
        txtBranch.Text = ""
        txtContact.Text = ""
        txtEmail.Text = ""
        txtRemark.Text = ""
        txtMobile.Text = ""
        cboDealerType.Text = ""

    End Sub

    Private Sub frmMDealer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        txtID.Text = Genid()

        ' If cUserLevel = "U" Then btnDel.Enabled = False

        Dim cDBTable As String = "mProvince"
        Dim cFieldID As String = "ProvID"
        Dim cFieldName As String = "ProvName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        cboProvID.DataSource = ds1.Tables(0)
        cboProvID.ValueMember = cFieldID
        cboProvID.DisplayMember = cFieldName
        ds1.Dispose()
        cDBTable = "mBank"
        cFieldID = "BankID"
        cFieldName = "BankName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        cboBankID.DataSource = ds1.Tables(0)
        cboBankID.ValueMember = cFieldID
        cboBankID.DisplayMember = cFieldName
        ds1.Dispose()

        RefreshListView()
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvshow, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.lblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)

        Me.dgvshow.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.ColumnHeadersHeight = 26
        Me.dgvshow.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.btnNew.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnList.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDel.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExit.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.Panel1.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub RefreshListView()

        cSql = "select DealerID,DealerType,case DealerType when 'P' then 'นิติบุคคล' when 'c' then 'บริษัท'  end type" _
            & ",VATFlag,DealerName,DealerAddr,AddrTambon,AddrAumper" _
            & ",AddrProvince,AddrPostCode,DealerCardID,IssueDate,ExpiryDate,RegistCardID " _
            & ",DealerBank,DealerAccNo,BranchName,ContactName,ChequeName,Telephone,Email,MemoNote" _
            & " from mLawDealer order by DealerID "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dt1.Dispose()
        dgvshow.DataSource = dt1
        modify()
    End Sub
    Sub modify()

        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).HeaderText = "รหัส"
        dgvshow.Columns(0).Width = 100
        dgvshow.Columns(1).Visible = False 'รหัสประเภท
        'dgvshow.Columns(1).DefaultCellStyle.Format = "N2"
        'dgvshow.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvshow.Columns(2).HeaderText = "ประเภท"
        dgvshow.Columns(2).Width = 100
        dgvshow.Columns(3).HeaderText = "Vat"
        dgvshow.Columns(3).Width = 100
        dgvshow.Columns(3).Visible = False
        dgvshow.Columns(4).HeaderText = "ชื่อ"
        dgvshow.Columns(4).Width = 340
        dgvshow.Columns(5).Visible = False 'ที่อยู่
        dgvshow.Columns(6).Visible = False 'ตำบล
        dgvshow.Columns(7).Visible = False 'อำเภอ
        dgvshow.Columns(8).Visible = False 'จังหวัด
        dgvshow.Columns(9).Visible = False 'รหัสไปรษณีย์        
        dgvshow.Columns(10).HeaderText = "เลขประจำตัว/เลขผู้เสียภาษี"
        dgvshow.Columns(10).Width = 200
        dgvshow.Columns(11).Visible = False 'วันที่จดทะเบียน
        dgvshow.Columns(12).Visible = False 'วันที่ออกบัตร
        dgvshow.Columns(13).Visible = False 'เลขอ้างอิง
        dgvshow.Columns(14).Visible = False 'ธนาคาร
        dgvshow.Columns(15).Visible = False 'เลขบัญชี
        dgvshow.Columns(16).Visible = False 'สาขา
        dgvshow.Columns(17).Visible = False 'ชื่อผู้ติดต่อ
        dgvshow.Columns(18).Visible = False 'ชื่อสำหรับออกเช็ค
        dgvshow.Columns(19).HeaderText = "เบอร์โทร"
        dgvshow.Columns(19).Width = 100
        dgvshow.Columns(20).HeaderText = "อีเมล"
        dgvshow.Columns(20).Width = 200
        ' dgvshow.Columns(20).Visible = False
        dgvshow.Columns(21).HeaderText = "หมายเหตุ"
        dgvshow.Columns(21).Width = 200

    End Sub
    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        InitScreen()
        RefreshListView()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Trim(txtID.Text) = "" Then
            MsgBox("กรุณากรอก รหัส", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If

        If Trim(txtName.Text) = "" Then
            MsgBox("กรุณากรอก คำอธิบาย", MsgBoxStyle.Information)
            txtName.Focus()
            Exit Sub
        End If
        'If Trim(txtAddr.Text) = "" Then
        '    MsgBox("กรุณากรอก ที่อยู่", MsgBoxStyle.Information)
        '    txtAddr.Focus()
        '    Exit Sub
        'End If

        'If cboProvID.SelectedValue = "" Then
        '    MsgBox("กรุณาเลือก จังหวัด", MsgBoxStyle.Information)
        '    cboProvID.Focus()
        '    Exit Sub
        'End If
        'If cboAumperID.SelectedValue = "" Then
        '    MsgBox("กรุณาเลือก อำเภอ", MsgBoxStyle.Information)
        '    cboAumperID.Focus()
        '    Exit Sub
        'End If
        'If cboTambonID.SelectedValue = "" Then
        '    MsgBox("กรุณาเลือก ตำบล", MsgBoxStyle.Information)
        '    cboTambonID.Focus()
        '    Exit Sub
        'End If
        'If Trim(txtPost.Text) = "" Then
        '    MsgBox("กรุณากรอก รหัสไปษณียร์", MsgBoxStyle.Information)
        '    txtPost.Focus()
        '    Exit Sub
        'End If

        If cboBankID.SelectedValue = "" Then
            MsgBox("กรุณาเลือก ธนาคาร", MsgBoxStyle.Information)
            cboBankID.Focus()
            Exit Sub
        End If
        If Trim(txtAccNo.Text) = "" Then
            MsgBox("กรุณากรอก เลขที่บัญชี", MsgBoxStyle.Information)
            txtAccNo.Focus()
            Exit Sub
        End If
        ''If Trim(txtBranch.Text) = "" Then
        ''    MsgBox("กรุณากรอก สาขา", MsgBoxStyle.Information)
        ''    txtID.Focus()
        ''    Exit Sub
        ''End If
        ''If Trim(txtContact.Text) = "" Then
        ''    MsgBox("กรุณากรอก ชื่อผู้ติดต่อ", MsgBoxStyle.Information)
        ''    txtContact.Focus()
        ''    Exit Sub
        ''End If
        If chk_Date(dtpIssue.Text) = 1 Then
            MsgBox("กรุณาตรวจสอบ วันที่จดทะเบียน อีกครั้ง", MsgBoxStyle.Information)
            Exit Sub
        End If
        Dim cDealType As String = ""
        Dim cPersonFlag As String = ""
        Dim VATFlag As String = ""
        If cboDealerType.Text = "นิติบุคคล" Then
            cDealType = "P"
        Else
            cDealType = "C"
        End If

        cSql = "select * from mLawDealer where DealerID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "insert into mLawDealer (DealerID,DealerType,VATFlag,DealerName,DealerAddr,AddrTambon,AddrAumper,AddrProvince,AddrPostCode," _
                & "RegistCardID,IssueDate,DealerBank,DealerAccNo,BranchName,ContactName,Email,Telephone,MemoNote,DealerCardID) values ('" _
                & Trim(txtID.Text) & "','" & Trim(cDealType) & "','N','" & Trim(txtName.Text) & "','" & Trim(txtAddr.Text) & "','" _
                & cboTambonID.SelectedValue & "','" & cboAumperID.SelectedValue & "','" & cboProvID.SelectedValue & "','" _
                & Trim(txtPost.Text) & "','" & Trim(txtRegist.Text) & "','" & SaveDateDB(dtpIssue.Text) & "','" _
                & cboBankID.SelectedValue & "','" & Trim(txtAccNo.Text) & "','" & Trim(txtBranch.Text) & "','" _
                & Trim(txtContact.Text) & "','" & Trim(txtEmail.Text) & "','" & Trim(txtMobile.Text) & "','" & Trim(txtRemark.Text) & "','" & Trim(txtRegist.Text) & "' ) "
        Else
            cSql = "update mLawDealer set DealerName='" & Trim(txtName.Text) & "',DealerAddr='" & Trim(txtAddr.Text) & "'," _
                & "AddrTambon='" & cboTambonID.SelectedValue & "',AddrAumper='" & cboAumperID.SelectedValue & "'," _
                & "AddrProvince='" & cboProvID.SelectedValue & "',AddrPostCode='" & Trim(txtPost.Text) & "'," _
                & "RegistCardID='" & Trim(txtRegist.Text) & "',IssueDate='" & SaveDateDB(dtpIssue.Text) & "'," _
                & "DealerBank='" & cboBankID.SelectedValue & "',DealerAccNo='" & Trim(txtAccNo.Text) & "'," _
                & "BranchName='" & Trim(txtBranch.Text) & "',ContactName='" & Trim(txtContact.Text) & "'," _
                & "Email='" & Trim(txtEmail.Text) & "',Telephone='" & txtMobile.Text & "' 
                ,MemoNote ='" & txtRemark.Text & "' ,DealerCardID ='" & txtRegist.Text & "'
                where DealerID='" & Trim(txtID.Text) & "' "
        End If
        dt1.Dispose()
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            RefreshListView()
            InitScreen()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(txtID.Text) = "" Then Exit Sub
        cSql = "select * from mLawDealer where DealerID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If checkAppl("DealerID", txtID.Text) = True Then
                MsgBox(GetMsgboxDel, MsgBoxStyle.Information)
                Exit Sub
            End If
            If checkAppl("AppName", txtID.Text) = True Then
                MsgBox(GetMsgboxDel, MsgBoxStyle.Information)
                Exit Sub
            End If
            If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "delete mLawDealer where DealerID='" & Trim(txtID.Text) & "' "
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                If cErrMsg = "" Then
                    MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                    RefreshListView()
                    InitScreen()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If
            End If
        End If
        dt1.Dispose()
    End Sub


    Private Sub txtID_LostFocus(sender As Object, e As EventArgs) Handles txtID.LostFocus
        If Trim(txtID.Text) = "" Then Exit Sub
        cSql = "select DealerID,DealerType,DealerName,DealerAddr,AddrTambon,AddrAumper,AddrProvince,AddrPostCode,RegistCardID," _
            & "IssueDate,DealerBank,DealerAccNo,BranchName,ContactName,Email,Telephone,MemoNote " _
            & "from mLawDealer where DealerID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtName.Text = ChkNull(dt1.Rows(0).Item("DealerName").ToString)
            txtAddr.Text = ChkNull(dt1.Rows(0).Item("DealerAddr").ToString)
            cboProvID.SelectedValue = dt1.Rows(0).Item("AddrProvince")
            GetAumper()
            cboAumperID.SelectedValue = dt1.Rows(0).Item("AddrAumper")
            GetTambon()
            GetTambon()
            cboTambonID.SelectedValue = dt1.Rows(0).Item("AddrTambon")

            txtPost.Text = ChkNull(dt1.Rows(0).Item("AddrPostCode").ToString)
            txtRegist.Text = ChkNull(dt1.Rows(0).Item("RegistCardID").ToString)
            If Not IsDBNull(dt1.Rows(0).Item("IssueDate")) Then
                dtpIssue.Text = modCommon.ShowDate(dt1.Rows(0).Item("IssueDate"))
            End If
            cboBankID.SelectedValue = ChkNull(dt1.Rows(0).Item("DealerBank").ToString)
            txtAccNo.Text = ChkNull(dt1.Rows(0).Item("DealerAccNo").ToString)
            txtBranch.Text = ChkNull(dt1.Rows(0).Item("BranchName").ToString)
            txtContact.Text = ChkNull(dt1.Rows(0).Item("ContactName").ToString)
            txtEmail.Text = ChkNull(dt1.Rows(0).Item("Email").ToString)
            txtRemark.Text = ChkNull(dt1.Rows(0).Item("MemoNote").ToString)
            If dt1.Rows(0).Item("DealerType") = "P" Then
                cboDealerType.Text = "นิติบุคคล"
            Else
                cboDealerType.Text = "บริษัท"
            End If
        End If
        dt1.Dispose()
    End Sub


    Private Sub cboProvID_LostFocus(sender As Object, e As EventArgs) Handles cboProvID.LostFocus
        GetAumper()
    End Sub

    Private Sub GetAumper()
        Dim cDBTable As String = "mAumper"
        Dim cFieldID As String = "AumperID"
        Dim cFieldName As String = "AumperName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where ProvID='" & cboProvID.SelectedValue & "' "
        ds1 = GetExecuteDataSet(cSql)
        cboAumperID.DataSource = ds1.Tables(0)
        cboAumperID.ValueMember = cFieldID
        cboAumperID.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub cboAumperID_LostFocus(sender As Object, e As EventArgs) Handles cboAumperID.LostFocus
        GetTambon()
    End Sub

    Private Sub GetTambon()
        Dim cDBTable As String = "mTambon"
        Dim cFieldID As String = "TambonID"
        Dim cFieldName As String = "TambonName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable _
            & " where ProvID='" & cboProvID.SelectedValue & "' and AumperID='" & cboAumperID.SelectedValue & "' "
        ds1 = GetExecuteDataSet(cSql)
        cboTambonID.DataSource = ds1.Tables(0)
        cboTambonID.ValueMember = cFieldID
        cboTambonID.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub
    Private Sub cboTambonID_LostFocus(sender As Object, e As EventArgs) Handles cboTambonID.LostFocus
        GetPostCode()
    End Sub
    Private Sub GetPostCode()
        cSql = "select PostCode from mTambon where ProvID='" & cboProvID.SelectedValue & "' " _
            & "and AumperID='" & cboAumperID.SelectedValue & "' and TambonID='" & cboTambonID.SelectedValue & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtPost.Text = IIf(IsDBNull(dt1.Rows(0).Item("PostCode")), "", dt1.Rows(0).Item("PostCode"))
        End If
        dt1.Dispose()
    End Sub

    Private Sub txtRegist_LostFocus(sender As Object, e As EventArgs) Handles txtRegist.LostFocus
        If Trim(txtRegist.Text) = "" Then Exit Sub

        cSql = "select * from mLawDealer where DealerID='" & Trim(txtID.Text) & "' and RegistCardID='" & Trim(txtRegist.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            MsgBox("เลขบัตรมีในระบบแล้ว ไม่สามารถใช้ได้", MsgBoxStyle.Critical)
            txtRegist.Text = ""
        End If
        dt1.Dispose()
    End Sub

    Private Sub dtpIssue_Validated(sender As Object, e As EventArgs) Handles dtpIssue.Validated
        If chk_Date(dtpIssue.Text) = 1 Then
            dtpIssue.Text = "  /  /"
            dtpIssue.Focus()
            dtpIssue.SelectionStart = 0
        End If
    End Sub

    Private Sub txtName_LostFocus(sender As Object, e As EventArgs) Handles txtName.LostFocus
        txtContact.Text = txtName.Text
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Dim frm As New frmMainFind
        frm.GroupID = "ค้นหาจังหวัด"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            cboProvID.SelectedValue = frm.FindId
            GetAumper()
        End If
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        Dim frm As New frmMainFind
        frm.GroupID = "ค้นหาอำเภอ"
        frm.ProvID = cboProvID.SelectedValue
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            cboAumperID.SelectedValue = frm.FindId
            GetTambon()
        End If
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        Dim frm As New frmMainFind
        frm.GroupID = "ค้นหาตำบล"
        frm.ProvID = cboProvID.SelectedValue
        frm.AumID = cboAumperID.SelectedValue
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            cboTambonID.SelectedValue = frm.FindId
            GetPostCode()
        End If
    End Sub
    Public Function ChkNull(str As String)
        If IsDBNull(str) Then
            Return ""
        Else : Return str
        End If
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frm As New frmMainFind
        frm.GroupID = "ค้นหาสำนักงานทนายความ"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtID.Text = frm.FindId.ToString
            txtID.Focus()
            txtName.Focus()
        End If
    End Sub

    Private Sub dgvshow_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellContentClick
        Dim r As Integer = dgvshow.CurrentRow.Index
        If dgvshow.Rows.Count > 0 Then
            txtID.Text = dgvshow.Rows(r).Cells(0).Value.ToString
            txtName.Text = dgvshow.Rows(r).Cells(4).Value.ToString
            txtAddr.Text = dgvshow.Rows(r).Cells(0).Value.ToString
            cboProvID.SelectedValue = dgvshow.Rows(r).Cells(8).Value.ToString
            GetAumper()
            cboAumperID.SelectedValue = dgvshow.Rows(r).Cells(7).Value.ToString
            GetTambon()
            cboTambonID.SelectedValue = dgvshow.Rows(r).Cells(6).Value.ToString
            txtPost.Text = dgvshow.Rows(r).Cells(9).Value.ToString
            txtRegist.Text = dgvshow.Rows(r).Cells(13).Value.ToString
            dtpIssue.Text = ShowDate(dgvshow.Rows(r).Cells(11).Value).ToString
            cboBankID.SelectedValue = dgvshow.Rows(r).Cells(14).Value.ToString
            txtAccNo.Text = dgvshow.Rows(r).Cells(15).Value.ToString
            txtBranch.Text = dgvshow.Rows(r).Cells(16).Value.ToString
            txtContact.Text = dgvshow.Rows(r).Cells(17).Value.ToString
            txtMobile.Text = dgvshow.Rows(r).Cells(19).Value.ToString
            txtEmail.Text = dgvshow.Rows(r).Cells(20).Value.ToString
            txtRemark.Text = dgvshow.Rows(r).Cells(21).Value.ToString
            If dgvshow.Rows(r).Cells(1).Value.ToString = "P" Then
                cboDealerType.Text = "นิติบุคคล"
            Else
                cboDealerType.Text = "บุคคล"
            End If
        End If


    End Sub

End Class