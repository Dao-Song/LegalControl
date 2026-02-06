Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO
Imports Syncfusion.DocIO.DLS
Imports CrystalDecisions.Shared
Public Class frmMAttorney
    Dim tranflag As String = ""
    Dim AddrCompany As String = ""
    Dim AuthName As String = ""
    Dim ComId As String = ""
    Dim AttorneyAddr As String = ""
    Dim OrAttorneyAddr As String = ""
    'Dim Docp As String = Application.StartupPath & "/Documents"
    'Dim PathDoc As String = Application.StartupPath & "/Template"
    Dim Docp As String = cPathDoc & "\Legal\Documents"
    Dim PathDoc As String = cPathDoc & "\Legal\Template"
    Public listEdit As String = ""
    Private Sub frmMAttorney_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        ClsDTP(MaskJu)
        DatePickerYear(MaskJu)
        showLawyer()
        RefreshListView()
        'showlvData()
        'ShowLawType()
        'RefreshListView()
        'ShowProvince()
        tranflag = "ADD"
        btnprint.Enabled = False
        txtAttorneyId.Enabled = True
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgv, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.lblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.dgv.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.ColumnHeadersHeight = 26
        Me.dgv.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.TableLayoutPanel2.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnNew.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnList.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDel.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExit.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnprint.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub showLawyer()
        Dim dt6 As New DataTable
        cSql = "select  LawID,LawName"
        cSql &= " from mLawyer"
        cSql &= " order by LawID"
        dt6 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt6.NewRow()
        row(0) = ""
        row(1) = ""
        dt6.Rows.InsertAt(row, 0)
        cboJointAttorney.DataSource = dt6
        cboJointAttorney.ValueMember = "LawID"
        cboJointAttorney.DisplayMember = "LawName"
        cboJointAttorney.SelectedValue = 0
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        RefreshListView()
    End Sub

    Private Sub MaskJu_ValueChanged(sender As Object, e As EventArgs) Handles MaskJu.ValueChanged
        DatePickerYear(MaskJu)
        'If MaskJu.Checked = False Then
        '    MaskJu.CustomFormat = " "
        '    MaskJu.Format = DateTimePickerFormat.Custom
        'Else
        '    Dim yearTH As Integer = MaskJu.Value.Year
        '    Dim yTH As String = ""
        '    MaskJu.Format = DateTimePickerFormat.Custom
        '    If yearTH < 2500 Then
        '        yearTH = MaskJu.Value.Year + 543
        '    End If
        '    yTH = "dd/MM/" & yearTH & ""
        '    MaskJu.CustomFormat = yTH
        'End If
    End Sub

    Private Sub MaskJu_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskJu.MouseDown
        If MaskJu.Checked = False Then ClsDTP(MaskJu)
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If Trim(txtAttorneyId.Text) = "" Then
            MsgBox("กรุณากรอก รหัสชื่อผู้รับมอบอำนาจ(บริษัท)", MsgBoxStyle.Information)
            txtAttorneyId.Focus()
            Exit Sub
        End If
        If Trim(txtName.Text) = "" Then
            MsgBox("กรุณากรอก ชื่อผู้รับมอบอำนาจ(บริษัท)", MsgBoxStyle.Information)
            txtName.Focus()
            Exit Sub
        End If
        If chk_Date(MaskJu.Text) = 1 Then
            MsgBox("กรุณาตรวจสอบ วันที่ทำนิติกรรม อีกครั้ง", MsgBoxStyle.Information)
            MaskJu.Focus()
            Exit Sub
        End If

        Dim timejuris As String = ""

        If MaskJu.Checked = True Then
            timejuris = (MaskJu.Value.ToString("yyyyMMdd", engDateFormat)) 'SaveDateDBEng.AddYears(-543)
        End If
        Dim phone As String = ""
        If Trim(txtTel.Text.Replace("-    -     ,    -    -", "")) = "" Then
            phone = ""
        Else
            phone = Trim(txtTel.Text)
        End If
        cSql = "select AttorneyId from mLegalAttorney where AttorneyId='" & Trim(txtAttorneyId.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If MsgBox("คุณต้องการแก้ไขข้อมูลใช่หรือไม่?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
            cSql = " update mLegalAttorney set "
            'cSql &= " AttorneyName='" & Trim(txtName.Text) & "',"
            cSql &= " JointAttorney='" & Trim(cboJointAttorney.SelectedValue) & "',"
            'cSql &= " RegistID='" & Trim(txtRegistID.Text) & "',"
            'cSql &= " Race='" & Trim(txtRace.Text) & "',"
            'cSql &= " Nation='" & Trim(txtNation.Text) & "',"
            'cSql &= " Age='" & Trim(txtAge.Text) & "',"
            'cSql &= " Telephone='" & Trim(phone) & "',"
            cSql &= " Director='" & Trim(txtDirector.Text) & "',"
            'cSql &= " Address='" & Trim(txtAddress.Text) & "',"
            'cSql &= " Road='" & Trim(txtRoad.Text) & "',"
            'cSql &= " Soi='" & Trim(txtSoi.Text) & "',"
            'cSql &= " Moo='" & Trim(txtMoo.Text) & "',"
            'cSql &= " Province='" & Trim(txtProvince.Text) & "',"
            'cSql &= " Aumper='" & Trim(txtAumper.Text) & "',"
            'cSql &= " Tambon='" & Trim(txtTambon.Text) & "',"
            'cSql &= " PostCode='" & Trim(txtPost.Text) & "',"
            cSql &= " EventDate='" & timejuris & "',"
            cSql &= " Header='" & Trim(txtHead.Text) & "',"
            cSql &= " HeadBy='" & Trim(txtBy.Text) & "',"
            cSql &= " Detail='" & Trim(txtDetail.Text) & "',"
            cSql &= " CompanyId='" & Trim(ComId) & "',"
            cSql &= " At='" & Trim(txtAt.Text) & "',"
            cSql &= " Witness1='" & Trim(txtWit1.Text) & "',"
            cSql &= " Witness2='" & Trim(txtWit2.Text) & "'"
            cSql &= " where AttorneyId = '" & Trim(txtAttorneyId.Text) & "' "
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        Else
            'cSql = "INSERT INTO mLegalAttorney(AttorneyId,AttorneyName,JointAttorney,CompanyId,At,RegistID,Race,Nation,Age,Telephone,Director,Address,Road,Soi"
            'cSql &= ",Moo,Province,Aumper,Tambon,PostCode,EventDate,Header,HeadBy,Detail,Witness1,Witness2)"
            cSql = "INSERT INTO mLegalAttorney(AttorneyId,JointAttorney,CompanyId,At,Director"
            cSql &= ",EventDate,Header,HeadBy,Detail,Witness1,Witness2)"
            cSql &= " VALUES ('" & txtAttorneyId.Text & "',"
            cSql &= " '" & Trim(cboJointAttorney.SelectedValue) & "',"
            cSql &= " '" & Trim(ComId) & "',"
            cSql &= " '" & Trim(txtAt.Text) & "',"
            cSql &= " '" & Trim(txtDirector.Text) & "',"
            cSql &= " '" & Trim(timejuris) & "',"
            cSql &= " '" & Trim(txtHead.Text) & "',"
            cSql &= " '" & Trim(txtBy.Text) & "',"
            cSql &= " '" & Trim(txtDetail.Text) & "',"
            cSql &= " '" & Trim(txtWit1.Text) & "',"
            cSql &= " '" & Trim(txtWit2.Text) & "')"
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        End If
        dt1.Dispose()
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            RefreshListView()
            ClearText()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub


    Private Sub txtPost_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPost.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("สามารถกรอกได้แค่ตัวเลข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub

    Private Sub txtAge_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAge.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("สามารถกรอกได้แค่ตัวเลข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearText()
        RefreshListView()
    End Sub
    Private Sub ClearText()
        btnprint.Enabled = False
        Me.txtAttorneyId.Enabled = True
        txtAttorneyId.Text = ""
        cboJointAttorney.SelectedIndex = 0
        ClsDTP(MaskJu)
        'DatePickerYear(MaskJu)
        txtDirector.Text = ""
        txtName.Text = ""
        txtRegistID.Text = ""
        txtRace.Text = ""
        txtNation.Text = ""
        txtAge.Text = ""
        txtTel.Text = ""
        txtAt.Text = ""
        'txtParent.Text = ""
        txtAddress.Text = ""
        txtRoad.Text = ""
        txtSoi.Text = ""
        txtMoo.Text = ""
        txtProvince.Text = ""
        txtAumper.Text = ""
        txtTambon.Text = ""
        txtPost.Text = ""
        'MaskJu.Text = Now
        txtHead.Text = ""
        txtBy.Text = ""
        txtDetail.Text = ""
        txtWit1.Text = ""
        txtWit2.Text = ""
        tranflag = "ADD"
    End Sub
    Private Sub RefreshListView()
        cSql = " SELECT AttorneyId"
        cSql &= " , Director"
        cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,EventDate), 103) as  ate" 'Case WHEN EventDate = '' OR EventDate IS NULL  THEN EventDate ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,EventDate), 103) END as EventDate"
        'cSql &= " , convert(varchar(10),dateadd(year,+543, convert(varchar(20),EventDate)),103)"
        cSql &= " , Header"
        cSql &= " , HeadBy,EventDate"
        cSql &= "  From mLegalAttorney"
        'cSql &= " where AttorneyId ='" & Trim(txtAttorneyId.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgv.DataSource = dt1
        modify()
    End Sub

    Sub modify()
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(0).HeaderText = "รหัสผู้รับมอบอำนาจ"
        dgv.Columns(0).Width = 150
        dgv.Columns(0).Frozen = True
        dgv.Columns(1).HeaderText = "กรรมการผู้มีอำนาจ"
        dgv.Columns(1).Width = 350
        dgv.Columns(2).HeaderText = "วันที่ทำนิติกรรม"
        dgv.Columns(2).Width = 120
        dgv.Columns(3).HeaderText = "เรื่อง"
        dgv.Columns(3).Width = 250
        dgv.Columns(4).HeaderText = "โดย"
        dgv.Columns(4).Width = 150
        dgv.Columns(5).Visible = False
    End Sub
    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(txtAttorneyId.Text) = "" Then Exit Sub
        cSql = " select * from mLegalAttorney where AttorneyId='" & Trim(txtAttorneyId.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "delete mLegalAttorney where AttorneyId='" & Trim(txtAttorneyId.Text) & "' "
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                If cErrMsg = "" Then
                    MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                    ClearText()
                    RefreshListView()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If
            End If
        End If
        dt1.Dispose()
    End Sub

    Private Sub dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellClick
        If e.RowIndex = -1 Then Exit Sub
        tranflag = "EDIT"
        btnprint.Enabled = True
        Dim AttorID As String = ""
        'Me.txtAttorneyId.ReadOnly = True
        Me.txtAttorneyId.Enabled = True
        Dim UserSelectRow As Integer = 0
        UserSelectRow = CInt(Me.dgv.CurrentRow.Index.ToString)
        AttorID = Me.dgv.Rows.Item(UserSelectRow).Cells(0).Value.ToString

        If chkDBNull(Me.dgv.Rows.Item(UserSelectRow).Cells(5).Value.ToString) <> "" Then
            MaskJu.Checked = True
            MaskJu.Value = ShowDateCysth(chkDBNull(Me.dgv.Rows.Item(UserSelectRow).Cells(5).Value.ToString))
        Else
            ClsDTP(MaskJu)
        End If
        Me.txtHead.Text = Me.dgv.Rows.Item(UserSelectRow).Cells(3).Value.ToString
        Me.txtBy.Text = Me.dgv.Rows.Item(UserSelectRow).Cells(4).Value.ToString
        If txtAttorneyId.Text = "" Then
            cSql = "select * from mLegalAttorney where AttorneyId='" & Trim(AttorID) & "'"
            txtAttorneyId.Text = AttorID
        ElseIf AttorID <> txtAttorneyId.Text Then
            cSql = "select * from mLegalAttorney where AttorneyId='" & Trim(txtAttorneyId.Text) & "'"
        ElseIf txtAttorneyId.Text <> "" Then
            cSql = "select * from mLegalAttorney where AttorneyId='" & Trim(AttorID) & "'"
            txtAttorneyId.Text = AttorID
        End If

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtDirector.Text = dt1.Rows(0).Item("Director")
            cboJointAttorney.SelectedValue = Trim(dt1.Rows(0).Item("JointAttorney"))
            'txtRace.Text = dt1.Rows(0).Item("Race")
            'txtNation.Text = dt1.Rows(0).Item("Nation")
            'txtAge.Text = dt1.Rows(0).Item("Age")
            ''txtParent.Text = dt1.Rows(0).Item("ParentName")
            'txtAddress.Text = dt1.Rows(0).Item("Address")
            'txtRoad.Text = dt1.Rows(0).Item("Road")
            'txtSoi.Text = dt1.Rows(0).Item("Soi")
            'txtMoo.Text = dt1.Rows(0).Item("Moo")
            'txtProvince.Text = dt1.Rows(0).Item("Province")
            'txtAumper.Text = dt1.Rows(0).Item("Aumper")
            'txtTambon.Text = dt1.Rows(0).Item("Tambon")
            'txtPost.Text = dt1.Rows(0).Item("PostCode")
            txtDetail.Text = dt1.Rows(0).Item("Detail")
            txtWit1.Text = dt1.Rows(0).Item("Witness1")
            txtWit2.Text = dt1.Rows(0).Item("Witness2")
            ComId = chkDBNull(dt1.Rows(0).Item("CompanyId"))
            txtAt.Text = chkDBNull(dt1.Rows(0).Item("At"))
            If ComId <> "" Then
                cSql = "Select Case when AddrProvince = 'กรุงเทพมหานคร' then CompNo+' ' +CompRoad+' แขวง'+AddrTambon+' เขต'+AddrAumper+' '+AddrProvince+' '+AddrPostCode "
                cSql &= " when AddrProvince <> 'กรุงเทพมหานคร' then CompNo+' ' +CompRoad+' ตำบล'+AddrTambon+' อำเภอ'+AddrAumper+' จังหวัด'+AddrProvince+' '+AddrPostCode end Addr,AuthName "
                cSql &= " FROM View_Company where CompID='" & Trim(ComId) & "'"
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    AddrCompany = chkDBNull(dt2.Rows(0).Item("Addr"))
                    AuthName = chkDBNull(dt2.Rows(0).Item("AuthName"))
                End If
                dt2.Dispose()
            End If

            'cSql = "Select Case when Province = 'กรุงเทพมหานคร' then Address+' '+ IIF(Road ='', '', 'ถนน'+ Road) +' แขวง'+Tambon+' เขต'+Aumper+' '+Province+' '+PostCode"
            'cSql &= " when Province <> 'กรุงเทพมหานคร' then Address+' ' +IIF(Road ='', '', 'ถนน'+ Road)+' ตำบล'+Tambon+' อำเภอ'+Aumper+' จังหวัด'+Province+' '+PostCode end Addr"
            'cSql &= " FROM mLegalAttorney where AttorneyId='" & Trim(txtAttorneyId.Text) & "'"
            'dt2 = modCommon.GetExecuteDataTable1(cSql)
            'If dt2.Rows.Count > 0 Then
            '    AttorneyAddr = chkDBNull(dt2.Rows(0).Item("Addr"))
            'End If
            'dt2.Dispose()
            cSql = " Select Case when AddrProvince = 'กรุงเทพมหานคร' then DealerAddr+' '+ IIF(AddrMoo ='', '', 'หมู่'+ AddrMoo)"
            cSql &= " +' '+ IIF(Road ='', '', 'ซอย'+ Road) +' '+ IIF(Alley ='', '', 'ถนน'+ Alley) +' แขวง'+AddrTambon"
            cSql &= " +' เขต'+AddrAumper+' '+AddrProvince+' '+AddrPostCode "
            cSql &= " when AddrProvince <> 'กรุงเทพมหานคร' then DealerAddr+' '+ IIF(AddrMoo ='', '', 'หมู่'+ AddrMoo)"
            cSql &= " +' '+ IIF(Road ='', '', 'ซอย'+ Road)+' ' +IIF(Road ='', '', 'ถนน'+ Road)+' ตำบล'+AddrTambon"
            cSql &= " +' อำเภอ'+AddrAumper+' จังหวัด'+AddrProvince+' '+AddrPostCode end Addr "
            cSql &= " FROM View_AddrAuthorized where DealerID='" & Trim(txtAttorneyId.Text) & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                AttorneyAddr = chkDBNull(dt2.Rows(0).Item("Addr"))
            End If
            dt2.Dispose()

            cSql = "SELECT Case when P.ProvName = 'กรุงเทพมหานคร' then L.LawAddress+' '+ IIF(L.LawRoad ='', '', 'ถนน'+ L.LawRoad) +' แขวง'+T.TambonName+' เขต'+A.AumperName+' '+P.ProvName+' '+PostCode "
            cSql &= " when P.ProvName <> 'กรุงเทพมหานคร' then L.LawAddress+' ' +IIF(L.LawRoad ='', '', 'ถนน'+ L.LawRoad)+' ตำบล'+T.TambonName+' อำเภอ'+A.AumperName+' จังหวัด'+P.ProvName+' '+PostCode end Addr"
            cSql &= " FROM  mTambon AS T INNER JOIN mProvince AS P ON T.ProvID = P.ProvID"
            cSql &= " INNER JOIN mAumper AS A ON P.ProvID = A.ProvID AND T.AumperID = A.AumperID"
            cSql &= " RIGHT OUTER JOIN mLawyer AS L ON P.ProvID = L.LawProvId"
            cSql &= " AND T.TambonID = L.LawSubdistrict AND A.AumperID = L.LawDistrict where not LawType = 'A'"
            cSql &= " and  L.LawID ='" & Trim(cboJointAttorney.SelectedValue) & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                OrAttorneyAddr = chkDBNull(dt2.Rows(0).Item("Addr"))
            End If
            dt2.Dispose()
            Dim dts As New DataTable
            cSql = "select * from mAuthDealer where DealerID='" & Trim(txtAttorneyId.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                txtName.Text = chkDBNull(dt1.Rows(0).Item("DealerName").ToString)
                txtRegistID.Text = chkDBNull(dt1.Rows(0).Item("RegistCardID").ToString)
                txtAge.Text = chkDBNull(dt1.Rows(0).Item("Age").ToString)
                txtNation.Text = chkDBNull(dt1.Rows(0).Item("Nationality").ToString)
                txtRace.Text = chkDBNull(dt1.Rows(0).Item("Race").ToString)
                txtTel.Text = chkDBNull(dt1.Rows(0).Item("Telephone").ToString)
                txtAddress.Text = chkDBNull(dt1.Rows(0).Item("DealerAddr").ToString)
                txtRoad.Text = chkDBNull(dt1.Rows(0).Item("Road").ToString)
                txtSoi.Text = chkDBNull(dt1.Rows(0).Item("Alley").ToString)
                txtMoo.Text = chkDBNull(dt1.Rows(0).Item("AddrMoo").ToString)
                txtPost.Text = chkDBNull(dt1.Rows(0).Item("AddrPostCode").ToString)

                cSql = "select ProvName from mProvince where  ProvID = '" & dt1.Rows(0).Item("AddrProvince") & "' "
                dts = modCommon.GetExecuteDataTable1(cSql)
                If dts.Rows.Count > 0 Then
                    txtProvince.Text = dts.Rows(0).Item("ProvName")
                End If
                dts.Dispose()

                cSql = "select AumperName from mAumper where  ProvID = '" & dt1.Rows(0).Item("AddrProvince") & "' "
                cSql &= " AND AumperID = '" & dt1.Rows(0).Item("AddrAumper") & "' "
                dts = modCommon.GetExecuteDataTable1(cSql)
                If dts.Rows.Count > 0 Then
                    txtAumper.Text = dts.Rows(0).Item("AumperName")
                End If
                dts.Dispose()

                cSql = "select TambonName from mTambon where  ProvID = '" & dt1.Rows(0).Item("AddrProvince") & "' "
                cSql &= " AND AumperID = '" & dt1.Rows(0).Item("AddrAumper") & "' AND  TambonID = '" & dt1.Rows(0).Item("AddrTambon") & "' "
                dts = modCommon.GetExecuteDataTable1(cSql)
                If dts.Rows.Count > 0 Then
                    txtTambon.Text = dts.Rows(0).Item("TambonName")
                End If
                dts.Dispose()
            Else

                cboJointAttorney.SelectedIndex = 0
                'txtDirector.Text = ""
                txtName.Text = ""
                txtRegistID.Text = ""
                txtRace.Text = ""
                txtNation.Text = ""
                txtAge.Text = ""
                txtTel.Text = ""
                'txtParent.Text = ""
                txtAddress.Text = ""
                txtRoad.Text = ""
                txtSoi.Text = ""
                txtMoo.Text = ""
                txtProvince.Text = ""
                txtAumper.Text = ""
                txtTambon.Text = ""
                txtPost.Text = ""
                MaskJu.Text = Now

            End If
            dt1.Dispose()

        End If
        dt1.Dispose()

    End Sub

    Private Sub txtWit2_KeyDown(sender As Object, e As KeyEventArgs) Handles txtWit1.KeyDown, txtTel.KeyDown, txtSoi.KeyDown, txtRoad.KeyDown, txtRegistID.KeyDown, txtRace.KeyDown, txtProvince.KeyDown, txtPost.KeyDown, txtNation.KeyDown, txtName.KeyDown, txtMoo.KeyDown, txtHead.KeyDown, txtBy.KeyDown, txtAumper.KeyDown, txtAttorneyId.KeyDown, txtAge.KeyDown, txtAddress.KeyDown, MaskJu.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub
    Public Function FileInUse(ByVal sFile As String) As Boolean
        FileInUse = False
        If System.IO.File.Exists(sFile) Then
            Try
                Using F As New IO.FileStream(sFile, FileMode.Open, FileAccess.ReadWrite, FileShare.None)
                    '// FileInUse = False
                End Using
            Catch
                FileInUse = True
            End Try
        End If
    End Function
    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")
        'Using document As WordDocument = New WordDocument(PathDoc & "\หนังสือเตือน ครั้งที่ 1.docx")
        If Trim(txtAttorneyId.Text) = "" Then
            MsgBox("กรุณาเลือกรายการที่ต้องการพิมพ์", MsgBoxStyle.Information)
            Exit Sub
        End If
        Dim fieldNames As String()
        Dim fieldValues As String()
        Dim timejuris As String = ""
        Dim DocName As String = "" '"หนังสือให้แก้ไขหนี้" & txtConID.Text.Replace("/", "") & ".docx"
        Dim filepath As String
        If MaskJu.Checked = True Then
            If tranflag = "EDIT" Then
                timejuris = MaskJu.Value.AddYears(-543).ToString("yyyyMMdd", engDateFormat)
            Else
                timejuris = MaskJu.Value.ToString("yyyyMMdd", engDateFormat) '.AddYears(-543)
            End If

        End If
        'g=H
        DocName = "หนังสือมอบอำนาจฟ้องคดี.docx"
        filepath = Docp & "\" & DocName
        If FileInUse(filepath) = True Then
            MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
            Process.Start(IO.Path.Combine(Docp & "/", DocName))
            Exit Sub
        End If

        Using document As WordDocument = New WordDocument(PathDoc & "\หนังสือมอบอำนาจฟ้องคดี.docx")
            'วันที่ «day» เดือน «Month» พ.ศ. «Year»
            'If txtSoi.Text <> "" Then
            '    AttorneyAddr = "ซอย" & txtSoi.Text
            'End If
            'If txtSoi.Text <> "" Then
            '    AttorneyAddr += " แขวง" & txtTambon.Text
            'End If

            fieldNames = {"day", "By", "AttorneyName", "Address", "Soi",
               "Road", "Moo", "Tambon", "Aumper", "Province",
               "Detail", "Wit1", "Wit2", "AddrCompany", "Director", "AttorneyAddr",
               "OrAttorneyName", "OrAttorneyAddr", "Attorney", "RecipientName", "at"}

            fieldValues = {TextMonth(timejuris), txtBy.Text, txtName.Text, txtAddress.Text, txtSoi.Text,
                txtRoad.Text, txtMoo.Text, txtTambon.Text, txtAumper.Text, txtProvince.Text,
                 Trim(txtDetail.Text), txtWit1.Text, txtWit2.Text, AddrCompany, AuthName, AttorneyAddr,
                 cboJointAttorney.Text, OrAttorneyAddr, txtBy.Text & " โดยนาย" & vbCrLf & txtDirector.Text & " " & Label4.Text,
                 txtName.Text & "," & cboJointAttorney.Text, txtAt.Text}

            document.MailMerge.Execute(fieldNames, fieldValues)

            DocName = "หนังสือมอบอำนาจฟ้องคดี.docx"
            If Directory.Exists(Docp) = False Then 'เช็คว่ามีโฟลเดอร์ไหม
                Directory.CreateDirectory(Docp)
            End If

            If System.IO.File.Exists(Docp & "/" & DocName) = True Then
                ' พบไฟล์ใน path ที่ระบุ
                'Dim filepath As String
                filepath = Docp & "\" & DocName

                If System.IO.File.Exists(filepath) Then
                    System.IO.File.Delete(filepath)
                End If
                document.Save(Docp & "/" & DocName)

                'File.Copy(Docpath, Docp & "/" & DocName, True)
            Else
                ' ไม่พบไฟล์
                document.Save(Docp & "/" & DocName)
                'File.Copy(Docpath, Docp & "/" & DocName, True)
            End If
            'document.Save(DocName)
            'Process.Start(IO.Path.Combine(Application.StartupPath & "/Documents/", DocName)) 'เปิดโฟลเดอร์
            Process.Start(IO.Path.Combine(Docp & "/", DocName)) 'เปิดโฟลเดอร์
        End Using
    End Sub
    Public Function TextMonth(ByVal xDate As String)
        If xDate = "" Then
            Return xDate
            Exit Function
        End If
        Dim MM As String = ""
        Dim ShowData As String = ""
        Dim DDate As String = ""
        If xDate.Length = "10" Then
            DDate = SplitStringTH(xDate)
        Else
            DDate = ShowDateTH(xDate)
        End If

        Select Case Trim(DDate.Substring(3, 2))
            Case "01"
                MM = "มกราคม"
            Case "02"
                MM = "กุมภาพันธ์"
            Case "03"
                MM = "มีนาคม"
            Case "04"
                MM = "เมษายน"
            Case "05"
                MM = "พฤษภาคม"
            Case "06"
                MM = "มิถุนายน"
            Case "07"
                MM = "กรกฎาคม"
            Case "08"
                MM = "สิงหาคม"
            Case "09"
                MM = "กันยายน"
            Case "10"
                MM = "ตุลาคม"
            Case "11"
                MM = "พฤศจิกายน"
            Case "12"
                MM = " ธันวาคม"

        End Select
        ShowData = "วันที่ " & DDate.Substring(0, 2) & " " & MM & " พ.ศ. " & DDate.Substring(6, 4)
        Return ShowData
    End Function

    Private Sub btncompany_Click(sender As Object, e As EventArgs) Handles btncompany.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Company"

        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtBy.Text = frm.FindName
            ComId = frm.FindId
            cSql = "Select Case when AddrProvince = 'กรุงเทพมหานคร' then CompNo+' ' +CompRoad+' แขวง'+AddrTambon+' เขต'+AddrAumper+' '+AddrProvince+' '+AddrPostCode "
            cSql &= "when AddrProvince <> 'กรุงเทพมหานคร' then CompNo+' ' +CompRoad+' ตำบล'+AddrTambon+' อำเภอ'+AddrAumper+' จังหวัด'+AddrProvince+' '+AddrPostCode end Addr,AuthName "
            cSql &= " FROM View_Company where CompID='" & Trim(ComId) & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                AddrCompany = chkDBNull(dt2.Rows(0).Item("Addr"))
                AuthName = chkDBNull(dt2.Rows(0).Item("AuthName"))
                If txtDirector.Text = "" Then
                    txtDirector.Text = AuthName
                End If
            End If
            dt2.Dispose()
        End If
    End Sub

    Private Sub btnSearchAuth_Click(sender As Object, e As EventArgs) Handles btnSearchAuth.Click
        txtAttorneyId.Text = ""
        Dim frm As New frmMainFind
        frm.GroupID = "srcAuthDealer"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtAttorneyId.Text = frm.FindId.ToString
            txtAttorneyId.Focus()
            txtName.Focus()
        End If
    End Sub

    Private Sub txtAttorneyId_LostFocus(sender As Object, e As EventArgs) Handles txtAttorneyId.LostFocus
        Dim dts As New DataTable
        If Trim(txtAttorneyId.Text) = "" Then Exit Sub
        cSql = "select * from mAuthDealer where DealerID='" & Trim(txtAttorneyId.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtName.Text = chkDBNull(dt1.Rows(0).Item("DealerName").ToString)
            txtRegistID.Text = chkDBNull(dt1.Rows(0).Item("RegistCardID").ToString)
            txtAge.Text = chkDBNull(dt1.Rows(0).Item("Age").ToString)
            txtNation.Text = chkDBNull(dt1.Rows(0).Item("Nationality").ToString)
            txtRace.Text = chkDBNull(dt1.Rows(0).Item("Race").ToString)
            txtTel.Text = chkDBNull(dt1.Rows(0).Item("Telephone").ToString)
            txtAddress.Text = chkDBNull(dt1.Rows(0).Item("DealerAddr").ToString)
            txtRoad.Text = chkDBNull(dt1.Rows(0).Item("Road").ToString)
            txtSoi.Text = chkDBNull(dt1.Rows(0).Item("Alley").ToString)
            txtMoo.Text = chkDBNull(dt1.Rows(0).Item("AddrMoo").ToString)
            txtPost.Text = chkDBNull(dt1.Rows(0).Item("AddrPostCode").ToString)

            cSql = "select ProvName from mProvince where  ProvID = '" & dt1.Rows(0).Item("AddrProvince") & "' "
            dts = modCommon.GetExecuteDataTable1(cSql)
            If dts.Rows.Count > 0 Then
                txtProvince.Text = dts.Rows(0).Item("ProvName")
            End If
            dts.Dispose()

            cSql = "select AumperName from mAumper where  ProvID = '" & dt1.Rows(0).Item("AddrProvince") & "' "
            cSql &= " AND AumperID = '" & dt1.Rows(0).Item("AddrAumper") & "' "
            dts = modCommon.GetExecuteDataTable1(cSql)
            If dts.Rows.Count > 0 Then
                txtAumper.Text = dts.Rows(0).Item("AumperName")
            End If
            dts.Dispose()

            cSql = "select TambonName from mTambon where  ProvID = '" & dt1.Rows(0).Item("AddrProvince") & "' "
            cSql &= " AND AumperID = '" & dt1.Rows(0).Item("AddrAumper") & "' AND  TambonID = '" & dt1.Rows(0).Item("AddrTambon") & "' "
            dts = modCommon.GetExecuteDataTable1(cSql)
            If dts.Rows.Count > 0 Then
                txtTambon.Text = dts.Rows(0).Item("TambonName")
            End If
            dts.Dispose()

        End If
        dt1.Dispose()

        cSql = "select * from mLegalAttorney where AttorneyId='" & Trim(txtAttorneyId.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            MaskJu.Text = ShowDateTH(chkDBNull(dt1.Rows(0).Item("EventDate")))
            txtHead.Text = dt1.Rows(0).Item("Header")
            txtBy.Text = dt1.Rows(0).Item("HeadBy")
            txtDirector.Text = dt1.Rows(0).Item("Director")
            txtDetail.Text = dt1.Rows(0).Item("Detail")
            txtWit1.Text = dt1.Rows(0).Item("Witness1")
            txtWit2.Text = dt1.Rows(0).Item("Witness2")
            ComId = chkDBNull(dt1.Rows(0).Item("CompanyId"))
            txtAt.Text = chkDBNull(dt1.Rows(0).Item("At"))
            cboJointAttorney.SelectedValue = Trim(dt1.Rows(0).Item("JointAttorney"))
        End If
        dt1.Dispose()
        If ComId <> "" Then
            cSql = "Select Case when AddrProvince = 'กรุงเทพมหานคร' then CompNo+' ' +CompRoad+' แขวง'+AddrTambon+' เขต'+AddrAumper+' '+AddrProvince+' '+AddrPostCode "
            cSql &= " when AddrProvince <> 'กรุงเทพมหานคร' then CompNo+' ' +CompRoad+' ตำบล'+AddrTambon+' อำเภอ'+AddrAumper+' จังหวัด'+AddrProvince+' '+AddrPostCode end Addr,AuthName "
            cSql &= " FROM View_Company where CompID='" & Trim(ComId) & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                AddrCompany = chkDBNull(dt2.Rows(0).Item("Addr"))
                AuthName = chkDBNull(dt2.Rows(0).Item("AuthName"))
            End If
            dt2.Dispose()
        End If

        'cSql = "Select Case when Province = 'กรุงเทพมหานคร' then Address+' '+ IIF(Road ='', '', 'ถนน'+ Road) +' แขวง'+Tambon+' เขต'+Aumper+' '+Province+' '+PostCode"
        'cSql &= " when Province <> 'กรุงเทพมหานคร' then Address+' ' +IIF(Road ='', '', 'ถนน'+ Road)+' ตำบล'+Tambon+' อำเภอ'+Aumper+' จังหวัด'+Province+' '+PostCode end Addr"
        cSql = " Select Case when AddrProvince = 'กรุงเทพมหานคร' then DealerAddr+' '+ IIF(AddrMoo ='', '', 'หมู่'+ AddrMoo)"
        cSql &= " +' '+ IIF(Road ='', '', 'ซอย'+ Road) +' '+ IIF(Alley ='', '', 'ถนน'+ Alley) +' แขวง'+AddrTambon"
        cSql &= " +' เขต'+AddrAumper+' '+AddrProvince+' '+AddrPostCode "
        cSql &= " when AddrProvince <> 'กรุงเทพมหานคร' then DealerAddr+' '+ IIF(AddrMoo ='', '', 'หมู่'+ AddrMoo)"
        cSql &= " +' '+ IIF(Road ='', '', 'ซอย'+ Road)+' ' +IIF(Road ='', '', 'ถนน'+ Road)+' ตำบล'+AddrTambon"
        cSql &= " +' อำเภอ'+AddrAumper+' จังหวัด'+AddrProvince+' '+AddrPostCode end Addr "
        cSql &= " FROM View_AddrAuthorized where DealerID='" & Trim(txtAttorneyId.Text) & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            AttorneyAddr = chkDBNull(dt2.Rows(0).Item("Addr"))
        End If
        dt2.Dispose()

        cSql = "SELECT Case when P.ProvName = 'กรุงเทพมหานคร' then L.LawAddress+' '+ IIF(L.LawRoad ='', '', 'ถนน'+ L.LawRoad) +' แขวง'+T.TambonName+' เขต'+A.AumperName+' '+P.ProvName+' '+PostCode "
        cSql &= " when P.ProvName <> 'กรุงเทพมหานคร' then L.LawAddress+' ' +IIF(L.LawRoad ='', '', 'ถนน'+ L.LawRoad)+' ตำบล'+T.TambonName+' อำเภอ'+A.AumperName+' จังหวัด'+P.ProvName+' '+PostCode end Addr"
        cSql &= " FROM  mTambon AS T INNER JOIN mProvince AS P ON T.ProvID = P.ProvID"
        cSql &= " INNER JOIN mAumper AS A ON P.ProvID = A.ProvID AND T.AumperID = A.AumperID"
        cSql &= " RIGHT OUTER JOIN mLawyer AS L ON P.ProvID = L.LawProvId"
        cSql &= " AND T.TambonID = L.LawSubdistrict AND A.AumperID = L.LawDistrict where not LawType = 'A'"
        cSql &= " and  L.LawID ='" & Trim(cboJointAttorney.SelectedValue) & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            OrAttorneyAddr = chkDBNull(dt2.Rows(0).Item("Addr"))
        End If
        dt2.Dispose()

    End Sub
End Class