Public Class FrmEvidence
    Public statusP As String
    Public statusN As String
    Public statusType As String
    Public AppID As String
    Public TranDetai As String
    Public statusDetai As String
    Public dtl As New DataTable
    Private asDiff As String = ""
    Dim _FindId As String
    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        If FindId <> "ShowControl" Then
            Dim frm As New FrmCheck
            OpenChildForms(frm)
            FlagEdit = "NEW"
        End If
        Close()
    End Sub
    Private Sub FrmElevident_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        ClsDTP(dtpAdvertiseDate)
        ClsDTP(dtpDue)
        ClsDTP(dtpEviHearing)
        ClsDTP(dtpEviDate)
        DatePickerYear(dtpAdvertiseDate)
        DatePickerYear(dtpDue)
        DatePickerYear(dtpEviDate)
        DatePickerYear(dtpEviHearing)
        RefreshListViewhead()
        RefreshListView()
        showResult()
        showType()
        cboType.SelectedValue = statusType
        'showsteps()
        showCollat()
        showstatus()
        showstatusNext()
        GetLegalDetail()
        showHeadDetail()

        If statusType = "60" And statusN = "2" Then
            Panelcourt.Enabled = True
        Else
            Panelcourt.Enabled = False
        End If
        showstepDetail()
        If FlagEdit = "NEW" Then
            PanelHL.Enabled = True
        Else
            PanelHL.Enabled = False
        End If
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgv, New Font(pfTH.Families(0), 14, FontStyle.Bold))
        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)

        Me.dgv.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.ColumnHeadersHeight = 26
        Me.dgv.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnOpen.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnUploadfile.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExpense.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.GroupBox1.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        txtDetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.dgvcoll.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)
    End Sub
    Function Genid()
        Dim sql As String
        Dim id As String = ""
        sql = "select max(EviSqe) as EviSqe FROM pLegalEvidence where ConId = '" & TxtConid.Text & "' "
        dt1 = modCommon.GetExecuteDataTable1(sql)
        If dt1.Rows.Count > 0 Then
            If dt1.Rows(0).Item(0).ToString = "" Then
                id = 1
            Else
                id = (CDbl(dt1.Rows(0).Item("EviSqe").ToString) + 1)
            End If
        End If
        Return id
    End Function
    Private Sub showstepDetail()
        Dim dts As New DataTable
        Dim seq As Integer = 0
        cSql = "select ConSeq,Status,Court,PrevStatus,NextStatus,StepResults,Guarantee,Remarks"
        cSql &= " from pLegalControl"
        cSql &= " Where ConID='" & TxtConid.Text & "' and Court='" & cboType.SelectedValue & "' and  NextStatus ='" & cboSteps.SelectedValue & "'"
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            cboSteps.SelectedValue = dtl.Rows(0).Item("NextStatus")
            'cboNextStatus.SelectedValue = dtl.Rows(0).Item("Status")
            cboResult.SelectedValue = chkDBNull(dtl.Rows(0).Item("StepResults"))
            'txtProcessedDate.Text = chkDBNull(dtl.Rows(0).Item("Remarks"))
            If chkDBNull(dtl.Rows(0).Item("ConSeq")) <> "" Then
                seq = ChkNumber(dtl.Rows(0).Item("ConSeq")) + 1
                cSql = "select ConSeq,Status,Court,PrevStatus,NextStatus,StepResults,Guarantee,Remarks"
                cSql &= " from pLegalControl"
                cSql &= " Where ConID='" & TxtConid.Text & "' and ConSeq='" & seq & "' "
                dts = modCommon.GetExecuteDataTable1(cSql)
                If dts.Rows.Count > 0 Then
                    cboNextStatus.SelectedValue = dts.Rows(0).Item("Status")
                End If
                dts.Dispose()
            End If

        End If
        dtl.Dispose()
    End Sub
    Private Sub GetLegalDetail()
        Dim TmpDate As String = ""
        'cSql = " selsect *from mLegalFlow"
        cSql = "Select * from pLegalDetail where Conid = '" & Trim(TxtConid.Text) & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            txtUndecidedCaseNo.Text = chkDBNull(dt2.Rows(0).Item("UndecidedCase"))
            txtDecidedCase.Text = chkDBNull(dt2.Rows(0).Item("decidedCase"))
            txtProcessedDate.Text = chkDBNull(dt2.Rows(0).Item("ProcessedDate"))
        End If
        dt2.Dispose()

    End Sub
    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Trim(cboType.Text) = "" Then
            MsgBox("กรุณาเลือก ประเภทการดำเนินการ", MsgBoxStyle.Information)
            cboType.Focus()
            Exit Sub
        End If
        If FlagEdit = "NEW" Then
            'If Trim(cboNextStatus.Text) = "" Then
            '    MsgBox("กรุณาเลือก ขั้นตอนถัดไป", MsgBoxStyle.Information)
            '    cboNextStatus.Focus()
            '    Exit Sub
            'End If
            cboNextStatus.SelectedValue = cboSteps.SelectedValue


            If Trim(dtpEviDate.Text.Replace("/", "")) = "" Then
                MsgBox("กรุณากรอก วันที่รายการ", MsgBoxStyle.Information)
                dtpEviDate.Focus()
                Exit Sub
            End If
            'If Trim(dtpEviHearing.Text.Replace("/", "")) = "" Then
            '    MsgBox("กรุณากรอก วันที่นัดสืบ", MsgBoxStyle.Information)
            '    dtpEviHearing.Focus()
            '    Exit Sub
            'End If
            'If txtEviSeq.Text = "" Then
            '    MsgBox("กรุณากรอก ครั้งที่ ", MsgBoxStyle.Information)
            '    txtEviSeq.Focus()
            '    Exit Sub
            'End If
            If chk_Date(dtpEviDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่รายการ อีกครั้ง", MsgBoxStyle.Information)
                dtpEviDate.Focus()
                Exit Sub
            End If
            If chk_Date(dtpEviDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่นัดสืบ อีกครั้ง", MsgBoxStyle.Information)
                dtpEviDate.Focus()
                Exit Sub
            End If
            If Trim(mskLetter.Text.Replace("/", "")) <> "" Then
                If chk_Date(mskLetter.Text) = 1 Then
                    MsgBox("กรุณาตรวจสอบ วันที่ออกจดหมายเตือน อีกครั้ง", MsgBoxStyle.Information)
                    mskLetter.Focus()
                    Exit Sub
                End If
            End If
            If Trim(mskdebt.Text.Replace("/", "")) <> "" Then
                If chk_Date(mskdebt.Text) = 1 Then
                    MsgBox("กรุณาตรวจสอบ วันที่แก้ไขหนี้ อีกครั้ง", MsgBoxStyle.Information)
                    mskdebt.Focus()
                    Exit Sub
                End If
            End If
            If Trim(MskNoticeDate.Text.Replace("/", "")) <> "" Then
                If chk_Date(MskNoticeDate.Text) = 1 Then
                    MsgBox("กรุณาตรวจสอบ วันที่บอกเลิกสัญญา อีกครั้ง", MsgBoxStyle.Information)
                    MskNoticeDate.Focus()
                    Exit Sub
                End If
            End If
        End If


        cSql = "select ConId from pLegalEvidence where ConId='" & Trim(TxtConid.Text) & "' and EviSqe='" & Trim(txtEviSeq.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cSql = " update pLegalEvidence set "
            cSql &= " Trandate='" & GetDateEng(Trim(dtpEviDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            cSql &= " EvidenceDate='" & GetDateEng(Trim(dtpEviHearing.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            cSql &= " CourtsID ='" & Trim(cboType.SelectedValue) & "',"
            cSql &= " EviCourts ='" & Trim(cboType.Text) & "',"
            cSql &= " EviDetail='" & Trim(txtDetail.Text) & "',"
            cSql &= " UpdateUser='" & Trim(cUserID) & "',"
            cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
            cSql &= " where ConId = '" & Trim(TxtConid.Text) & "'and EviSqe='" & Trim(txtEviSeq.Text) & "'"
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        Else
            cSql = "INSERT INTO pLegalEvidence(ConId,Trandate,EvidenceDate,EviSqe,EviDetail,CourtsID,EviCourts,CreateUser,CreateDate)"
            cSql &= " VALUES ('" & TxtConid.Text & "',"
            cSql &= "'" & GetDateEng(Trim(dtpEviDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            cSql &= "'" & GetDateEng(Trim(dtpEviHearing.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            cSql &= "'" & Trim(txtEviSeq.Text) & "',"
            cSql &= "'" & Trim(txtDetail.Text) & "',"
            cSql &= "'" & Trim(cboType.SelectedValue) & "',"
            cSql &= "'" & Trim(cboType.Text) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(GetSaveDate()) & "')"
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        End If
        dt1.Dispose()

        If FindId <> "ShowControl" Then
            cSql = "select * from  pLegalContract  where  ConID ='" & TxtConid.Text & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then

                cSql = " update pLegalContract set "
                cSql &= " SubStatus = '" & Trim(cboNextStatus.SelectedValue) & "',"
                cSql &= " Court = '" & Trim(cboType.SelectedValue) & "',"
                cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                cSql &= " WHERE ConID ='" & TxtConid.Text & "'"

            End If
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        End If

        If FlagEdit = "NEW" Then
            cSql = "select * from  pLegalControl  where  ConID ='" & TxtConid.Text & "' and Status ='" & Trim(cboNextStatus.SelectedValue) & "' "
            cSql &= " and Court='" & cboType.SelectedValue & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,Remarks,StepResults,Guarantee,CurrentRespon, Assignment,CreateUser,CreateDate)"
                cSql &= "  values ("
                cSql &= "'" & Trim(TxtConid.Text) & "',"
                cSql &= "'" & Trim(cboNextStatus.SelectedValue) & "',"
                cSql &= "'" & Trim(cboType.SelectedValue) & "',"
                cSql &= "'" & GenidControl(Trim(TxtConid.Text)) & "',"
                cSql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
                cSql &= "'" & Trim(cboSteps.SelectedValue) & "',"
                cSql &= "'" & Trim(cboNextStatus.SelectedValue) & "',"
                cSql &= "'" & Trim(txtProcessedDate.Text) & "',"
                cSql &= "'" & Trim(cboResult.SelectedValue) & "',"
                cSql &= "'',"
                cSql &= "'" & Trim(cUserID) & "',"
                cSql &= "'" & Trim(cUserID) & "',"
                cSql &= "'" & Trim(cUserID) & "',"
                cSql &= "'" & Trim(GetSaveDate()) & "'"
                cSql &= ")"
            Else
                cSql = " update pLegalControl set "
                cSql &= " Status = '" & cboNextStatus.SelectedValue & "',"
                cSql &= " Court= '" & Trim(cboType.SelectedValue) & "',"
                ' cSql &= " ConSeq='" & GenidControl(Trim(txtConID.Text)) & "',"
                cSql &= " StatusDate = '" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
                cSql &= " PrevStatus = '" & Trim(cboSteps.SelectedValue) & "',"
                cSql &= " NextStatus = '" & Trim(cboNextStatus.SelectedValue) & "',"
                cSql &= " Remarks = '" & Trim(txtProcessedDate.Text) & "',"
                cSql &= " StepResults = '" & Trim(cboResult.SelectedValue) & "',"
                cSql &= " CurrentRespon = '" & Trim(cUserID) & "',"
                cSql &= " Assignment = '" & Trim(cUserID) & "',"
                cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                cSql &= " WHERE ConID='" & Trim(TxtConid.Text) & "' and Status ='" & Trim(cboNextStatus.SelectedValue) & "' "
                cSql &= " and Court= '" & Trim(cboType.SelectedValue) & "'"
            End If
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            dt1.Dispose()

            cSql = "select * from  pLegalControl  where  ConID ='" & TxtConid.Text & "' and Status ='" & Trim(cboSteps.SelectedValue) & "' "
            cSql &= " and Court='" & cboType.SelectedValue & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = " update pLegalControl set "
                cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "',"
                cSql &= " Remarks = '" & Trim(txtProcessedDate.Text) & "'"
                cSql &= " WHERE ConID='" & Trim(TxtConid.Text) & "' and Status ='" & Trim(cboSteps.SelectedValue) & "' "
                cSql &= " and Court= '" & Trim(cboType.SelectedValue) & "'"
            End If
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            dt1.Dispose()

        End If

        cSql = " update pLegalDetail set"
        cSql &= " UndecidedCase='" & Trim(txtUndecidedCaseNo.Text) & "',"
        cSql &= " DecidedCase='" & Trim(txtDecidedCase.Text) & "' "
        cSql &= " WHERE ConID ='" & TxtConid.Text & "'"
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)


        If Trim(dtpAdvertiseDate.Text.Replace("/", "")) <> "" Then
            Dim strDayNow = dtpAdvertiseDate.Value.ToString("dd/MM/yyyy", engDateFormat)
            Dim strDay2Month = DateAdd("m", +2, strDayNow)
            Dim strDay2M As String = strDay2Month.ToString("yyyyMMdd")
            cSql = " update pLegalDetail set "
            cSql &= " AdvertiseDate='" & GetDateEng(Trim(dtpAdvertiseDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            cSql &= " AdvertiseToDate='" & GetDateEng(Trim(strDay2M)) & "'"
            cSql &= " where ConId = '" & Trim(TxtConid.Text) & "' "
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)

            ShowAdvertise()
        End If
        If FlagEdit = "NEW" Then
            'insert pLegalDetail แจ้งแต้ง แก้ไขหนี้ บอกเลิก mskdebt
            InsertNotis(TxtConid.Text.Trim, Trim(SaveDateDBEng(mskLetter.Text)),
                        Trim(SaveDateDBEng(mskdebt.Text)), Trim(SaveDateDBEng(MskNoticeDate.Text)))
        End If

        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            RefreshListView()
            ClearText()

        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If

    End Sub
    Function calDateDiff(as_type As String, FromDate As String, ToDate As String) As String
        calDateDiff = DateDiff(as_type, Date2YMDD(FromDate), Date2YMDD(ToDate))
        asDiff = calDateDiff
    End Function
    Public Function Date2YMDD(as_date As String)
        Date2YMDD = Mid(as_date, 7, 4) & "/" & Mid(as_date, 4, 2) & "/" & Mid(as_date, 1, 2)
    End Function
    Private Sub ShowAdvertise()
        'Dim pre_date As String = "" 'วันที่ส่งฟ้อง
        'Dim ex_date As String = "" 'วันที่ล่าสุด
        'Dim asDate As Date
        'Dim DayD As String = ""
        'cSql = "select AdvertiseDate,AdvertiseToDate"
        'cSql &= " from pLegalDetail"
        'cSql &= " Where ConID='" & TxtConid.Text & "'"
        'dtl = modCommon.GetExecuteDataTable1(cSql)
        'If dtl.Rows.Count > 0 Then
        '    If chkDBNull(dtl.Rows(0).Item("AdvertiseDate")) = "" Then
        '        Exit Sub
        '    End If
        '    pre_date = GetDateNow("DMY")
        '    asDate = ShowDate(chkDBNull(dtl.Rows(0).Item("AdvertiseToDate"))) 'วันที่ล่าสุด
        '    ex_date = asDate.ToString("dd/MM/yyyy", engDateFormat)
        '    DayD = calDateDiff("d", pre_date, ex_date)
        '    'lblAdvertiseDate.Text = "เจ้าหนี้ยื่นขอรับชำระหนี้ก่อน " & ShowDateTH(chkDBNull(dtl.Rows(0).Item("AdvertiseToDate"))) & " เหลือ " & DayD & " วัน"
        '    txtProcessedDate.Text = "เจ้าหนี้ยื่นขอรับชำระหนี้ก่อนวันที่ " & ShowDateTH(chkDBNull(dtl.Rows(0).Item("AdvertiseToDate"))) & " เหลือ " & DayD & " วัน"
        '    txtProcessedDate.ForeColor = Color.Red
        'End If
        Dim pre_date As String = "" 'วันที่ส่งฟ้อง
        Dim ex_date As String = "" 'วันที่ล่าสุด
        Dim asDate As Date
        Dim DayD As String = ""
        Dim Getdate As String = ""
        cSql = "select AdvertiseDate,AdvertiseToDate"
        cSql &= " from pLegalDetail"
        cSql &= " Where ConID='" & TxtConid.Text & "'"
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            If chkDBNull(dtl.Rows(0).Item("AdvertiseDate")) = "" Then
                Exit Sub
            End If
            Getdate = chkDBNull(dtl.Rows(0).Item("AdvertiseToDate"))
            pre_date = GetDateNow("DMY")
            asDate = GetYear2(Mid(Getdate, 1, 4)) & "/" & Mid(Getdate, 5, 2) & "/" & Mid(Getdate, 7, 2) 'วันที่ล่าสุด asDate = ShowDate(chkDBNull(dtl.Rows(0).Item("AdvertiseToDate"))) 
            ex_date = asDate.ToString("dd/MM/yyyy", engDateFormat)
            DayD = calDateDiff("d", pre_date, ex_date)
            'lblAdvertiseDate.Text = "เจ้าหนี้ยื่นขอรับชำระหนี้ก่อน " & ShowDateTH(chkDBNull(dtl.Rows(0).Item("AdvertiseToDate"))) & " เหลือ " & DayD & " วัน"
            If DayD < 0 Then
                txtProcessedDate.Text = "เจ้าหนี้ยื่นขอรับชำระหนี้ก่อนวันที่ " & ShowDateTH(chkDBNull(dtl.Rows(0).Item("AdvertiseToDate")))
            Else
                txtProcessedDate.Text = "เจ้าหนี้ยื่นขอรับชำระหนี้ก่อนวันที่ " & ShowDateTH(chkDBNull(dtl.Rows(0).Item("AdvertiseToDate"))) & " เหลือ " & DayD & " วัน"
            End If
            txtProcessedDate.ForeColor = Color.Red
        End If
        dtl.Dispose()
    End Sub
    Private Sub RefreshListView()
        cSql = " SELECT ConId"
        cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,Trandate), 103) as  Trandate"
        cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,EvidenceDate), 103) as EvidenceDate"
        cSql &= " ,EviSqe,EviCourts,EviDetail From pLegalEvidence "
        cSql &= " where ConId='" & Trim(TxtConid.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgv.DataSource = dt1
        modify()
        txtEviSeq.Text = Genid()
    End Sub

    Sub modify()
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(0).HeaderText = "สัญญาเลขที่"
        dgv.Columns(0).Width = 110
        dgv.Columns(0).Frozen = True
        dgv.Columns(1).HeaderText = "วันที่รายการ"
        dgv.Columns(1).Width = 100
        dgv.Columns(2).HeaderText = "วันที่นัดสืบ"
        dgv.Columns(2).Width = 100
        dgv.Columns(3).HeaderText = "ครั้งที่"
        dgv.Columns(3).Width = 70
        dgv.Columns(4).HeaderText = "ศาล"
        dgv.Columns(4).Width = 100
        dgv.Columns(5).HeaderText = "รายละเอียด"
        dgv.Columns(5).Width = 200
    End Sub
    Private Sub ClearText()
        dtpEviDate.Value = Now
        dtpEviHearing.Value = Now
        txtEviSeq.Text = ""
        txtDetail.Text = ""

    End Sub
    Private Sub showResult()
        cSql = "select  LgresultId,LgresultDetail"
        cSql &= " from mLegalResult where LgFlowID='" & Trim(statusN) & "' and LgTypeId='" & Trim(statusType) & "' "
        cSql &= " order by LgresultId " 'abs(LgresultId) asc"

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            Dim row As DataRow = dt1.NewRow()
            row(0) = ""
            row(1) = ""
            dt1.Rows.InsertAt(row, 0)
            cboResult.DataSource = dt1
            cboResult.ValueMember = "LgresultId"
            cboResult.DisplayMember = "LgresultDetail"
            cboResult.SelectedIndex = 0
        Else
            cSql = "select  LgresultId,LgresultDetail"
            cSql &= " from mLegalResult"
            cSql &= " order by LgresultId " 'abs(LgresultId) asc"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            Dim row As DataRow = dt1.NewRow()
            row(0) = ""
            row(1) = ""
            dt1.Rows.InsertAt(row, 0)
            cboResult.DataSource = dt1
            cboResult.ValueMember = "LgresultId"
            cboResult.DisplayMember = "LgresultDetail"
            cboResult.SelectedIndex = 0
        End If

    End Sub
    Private Sub showstatus()
        cSql = "select  LgFlowID,LgFlowName"
        cSql &= " from mLegalStep" ' order by abs(LgFlowID) asc"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt2.NewRow()
        row(0) = ""
        row(1) = ""
        dt2.Rows.InsertAt(row, 0)
        cboSteps.DataSource = dt2
        cboSteps.ValueMember = "LgFlowID"
        cboSteps.DisplayMember = "LgFlowName"
        cboSteps.SelectedValue = statusN
    End Sub
    Private Sub showstatusNext()
        cSql = "  SELECT f.LgFlowID,s.LgFlowName FROM mLegalFlow f 
                     inner join mLegalStep s on  f.LgFlowID= s.LgFlowID
                     where LgTypeID ='" & Trim(statusType) & "'  
                     Order by LgTypeID,LgFlowSeq "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt2.NewRow()
        row(0) = ""
        row(1) = ""
        dt2.Rows.InsertAt(row, 0)
        cboNextStatus.DataSource = dt2
        cboNextStatus.ValueMember = "LgFlowID"
        cboNextStatus.DisplayMember = "LgFlowName"
        cboNextStatus.SelectedItem = 0
    End Sub

    Private Sub lblShow_Click(sender As Object, e As EventArgs) Handles lblShow.Click
        Dim frm As New frmSearch
        frm.ShowDialog()
    End Sub
    Private Sub RefreshListViewhead()
        Dim TmpDate As String = ""
        Dim PTotal As Double = 0
        Dim SumOut As Double = 0
        Dim SumVat As Double = 0
        Dim pLeft As Double = 0

        cSql = " SELECT ConID,convert(varchar(20),dateadd(year,+543,convert(varchar(20),ConPayDate)),103) as LastPayDate ,ConBalance"
        cSql &= " ,isnull(Cust_Name,'') + ' ' + isnull(Cust_LastName,'') as Custname ,ConStatus,substatus"
        cSql &= " ,ConAmount,ConBalance,LoanMonth,PeriodAmount,OutstandingBalance,InterestRate,AccruedInterest,PeriodCost,OverdueDays,DefaultInterest"
        cSql &= " FROM plegalContract LEFT OUTER JOIN View_Customer ON plegalContract.conCIFNo = View_Customer.Cust_Code"
        cSql &= " where ConStatus in ('L','P','F','O') and plegalContract.ConID ='" & Trim(TxtConid.Text) & "' "

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TxtLease.Text = dt1.Rows(0).Item("CustName")
            txtLoanBalance.Text = ChkNumber(chkDBNull(dt1.Rows(0).Item("ConBalance")))
            TxtLastPay.Text = chkDBNull(dt1.Rows(0).Item("LastPayDate"))
            SumVat = ChkNumber(chkDBNull(dt1.Rows(0).Item("PeriodAmount"))) * ChkNumber(chkDBNull(dt1.Rows(0).Item("PeriodCost")))
            txtLoanBalance.Text = ChkNumber(SumVat).ToString("#,##0.00")
            TxtLeft.Text = chkDBNull(dt1.Rows(0).Item("PeriodCost"))
            TxtVats.Text = ShowNumber(chkDBNull(dt1.Rows(0).Item("AccruedInterest")))
            txtdefaultInterest.Text = ShowNumber(chkDBNull(dt1.Rows(0).Item("DefaultInterest")))


            Dim dr As DataRow = dt1.Rows(0)
            'ยอดรวมเงินต้นค้าง + ดอกเบี้ยค้าง
            Dim sumOutstanding As Double =
            ChkNumber(chkDBNull(dr("AccruedInterest"))) +
            ChkNumber(chkDBNull(dr("OutstandingBalance")))

            TxtVats.Text = ShowNumber(sumOutstanding)
        End If
        dt1.Dispose()

        'cSql = "select *from pCollectionletters"
        'cSql &= " Where ConID='" & TxtConid.Text & "' "
        'dtl = modCommon.GetExecuteDataTable1(cSql)
        'If dtl.Rows.Count > 0 Then
        '    mskLetter.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("LetTranDate")))
        '    mskdebt.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("LetDebtDate")))
        '    MskNoticeDate.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("NotisDate")))
        'End If
        'dtl.Dispose()

        cSql = "select AdvertiseDate,AdvertiseToDate from pLegalDetail"
        cSql &= " Where ConID='" & TxtConid.Text & "' "
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            If chkDBNull(dtl.Rows(0).Item("AdvertiseDate")) <> "" Then
                dtpAdvertiseDate.Value = ShowDateCysth(chkDBNull(dtl.Rows(0).Item("AdvertiseDate")))
                dtpDue.Value = ShowDateCysth(chkDBNull(dtl.Rows(0).Item("AdvertiseToDate")))
                ShowAdvertise()
            End If
        End If
        dtl.Dispose()


    End Sub
    Private Sub showCollat()
        Dim dt5 As New DataTable
        cSql = "Select a.CollNo,a.CollBalance
        ,case c.CollLevel  when '1' then 'หลักประกันหลัก' when '2' then 'หลักประกันรอง' else ''end type 
        ,case JurisType when 'M' then 'จำนอง' when 'S' then 'จำนองเพิ่ม' end JType 
        ,case a.CollType when 'C' then 'ห้องชุด' when 'L' then 'ที่ดิน' end category
        from View_AppCollateral a inner join pAppCollateral c 
        on a.AppID =c.AppID and a.CollNo = c.CollNo
        LEFT JOIN pAppJuPending p on a.ConID = p.ConID and a.CollNo = p.CollNo
        where a.ConID='" & TxtConid.Text.Trim & "' order by a.CollNo"
        dt5 = modCommon.GetExecuteDataTable1(cSql)
        dgvcoll.DataSource = dt5
        dt5.Dispose()

        dgvcoll.Columns(1).DefaultCellStyle.Format = "N2"
    End Sub
    Private Sub showHeadDetail()
        'cSql = "select StepResults"
        'cSql &= " from pLegalControl"
        'cSql &= " Where ConID='" & TxtConid.Text & "' "
        'dtl = modCommon.GetExecuteDataTable1(cSql)
        'If dtl.Rows.Count > 0 Then
        '    cboResult.SelectedValue = dtl.Rows(0).Item("StepResults")
        'End If
        'dtl.Dispose()

        cSql = "select *from pCollectionletters"
        cSql &= " Where ConID='" & TxtConid.Text & "' "
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            mskLetter.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("LetTranDate")))
            mskdebt.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("LetDebtDate")))
            MskNoticeDate.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("NotisDate")))
        Else
            cSql = "select NotisDate,DebtDate,CancelConDate from pLegalContract Where ConID='" & TxtConid.Text & "' "
            dtl = modCommon.GetExecuteDataTable1(cSql)
            If dtl.Rows.Count > 0 Then
                mskLetter.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("NotisDate")))
                mskdebt.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("DebtDate")))
                MskNoticeDate.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("CancelConDate")))
            End If
        End If
        dtl.Dispose()


    End Sub
    Private Sub showsteps()
        Dim dt3 As New DataTable
        Dim dt4 As New DataTable

        'cSql = " SELECT *FROM mLegalFlow where LgTypeID ='" & Trim(statusType) & "' and LgFlowID='" & Trim(statusN) & "' "
        'dt4 = modCommon.GetExecuteDataTable1(cSql)
        'Dim stNaxt As String = ""
        'If dt4.Rows.Count > 0 Then
        '    For i As Integer = 0 To dt4.Rows.Count - 1
        '        Dim t As String = dt4.Rows.Count - 1
        '        Dim y As String = "','"
        '        stNaxt += dt4.Rows(i).Item("LgNextFlowID")
        '        If i <> t Then
        '            stNaxt += y
        '        End If
        '    Next
        'End If
        'If stNaxt <> "" Then
        '    cSql = "select  LgFlowID,LgFlowName"
        '    cSql &= " from mLegalStep where LgFlowID in ('" & Trim(stNaxt) & "')"
        '    'cSql &= " order by abs(LgFlowID) asc"
        'Else
        '    cSql = "select  LgFlowID,LgFlowName"
        '    cSql &= " from mLegalStep"
        'End If
        cSql = "  SELECT f.LgFlowID,s.LgFlowName FROM mLegalFlow f 
                     inner join mLegalStep s on  f.LgFlowID= s.LgFlowID
                     where LgTypeID ='" & Trim(statusType) & "'  
                     Order by LgTypeID,LgFlowSeq "

        dt3 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt3.NewRow()
        row(0) = ""
        row(1) = ""
        dt3.Rows.InsertAt(row, 0)
        cboNextStatus.DataSource = dt3
        cboNextStatus.ValueMember = "LgFlowID"
        cboNextStatus.DisplayMember = "LgFlowName"
        cboNextStatus.SelectedIndex = 0
    End Sub
    Private Sub showType()
        cSql = "select  LgTypeID,LgTypeName"
        cSql &= " from mLegalType order by abs(LgTypeID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cboType.DataSource = dt1
        cboType.ValueMember = "LgTypeID"
        cboType.DisplayMember = "LgTypeName"
        cboType.SelectedIndex = 0
    End Sub

    Private Sub dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgv.CurrentRow.Index
        dtpEviDate.Value = dgv.Rows(r).Cells(1).Value.ToString
        dtpEviHearing.Value = dgv.Rows(r).Cells(2).Value.ToString
        txtEviSeq.Text = dgv.Rows(r).Cells(3).Value.ToString
        txtDetail.Text = dgv.Rows(r).Cells(5).Value.ToString
    End Sub

    Private Sub btnExpense_Click(sender As Object, e As EventArgs) Handles btnExpense.Click
        Dim frm As New FrmExpenseDetail
        frm.txtconid.Text = TxtConid.Text
        frm.stepcourt = cboType.SelectedValue
        frm.stepstatus = cboSteps.SelectedValue
        frm.ShowDialog()
    End Sub
    Private Sub btnUploadfile_Click(sender As Object, e As EventArgs) Handles btnUploadfile.Click
        If FrmUploadFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmUploadFile.constatus = statusN
            FrmUploadFile.concourt = statusType
            FrmUploadFile.conid = TxtConid.Text
            FrmUploadFile.conRemark = ""
            FrmUploadFile.Show()
        End If
    End Sub

    Private Sub btnOpen_Click(sender As Object, e As EventArgs) Handles btnOpen.Click
        If FrmOpenFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmOpenFile.constatus = statusN
            FrmOpenFile.concourt = statusType
            FrmOpenFile.conid = TxtConid.Text
            FrmOpenFile.conRemark = ""
            FrmOpenFile.Show()
        End If
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(TxtConid.Text) = "" And Trim(txtEviSeq.Text) = "" Then Exit Sub
        cSql = " select *from pLegalEvidence where ConID ='" & Trim(TxtConid.Text) & "' and EviSqe='" & Trim(txtEviSeq.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("คุณต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "SELECT *FROM pLegalEvidence where ConId='" & Trim(TxtConid.Text) & "' and EviSqe='" & Trim(txtEviSeq.Text) & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cSql = "delete pLegalEvidence where ConId='" & Trim(TxtConid.Text) & "' and EviSqe='" & Trim(txtEviSeq.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                    If cErrMsg = "" Then
                        MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                        RefreshListView()
                        ClearText()

                    Else
                        MsgBox(cErrMsg, MsgBoxStyle.Critical)
                    End If
                End If
            End If
        End If
        dt1.Dispose()
    End Sub

    Private Sub dtpEviDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpEviDate.ValueChanged
        DatePickerYear(dtpEviDate)
    End Sub

    Private Sub dtpAdvertiseDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpAdvertiseDate.ValueChanged
        DatePickerYear(dtpAdvertiseDate)
        Dim cDateAdd As Date
        cDateAdd = DateAdd(DateInterval.Month, Int(2), dtpAdvertiseDate.Value)
        dtpDue.Value = cDateAdd
    End Sub
    Private Sub dtpAdvertiseDate_MouseDown(sender As Object, e As EventArgs) Handles dtpAdvertiseDate.MouseDown
        If dtpAdvertiseDate.Checked = False Then ClsDTP(dtpAdvertiseDate)
    End Sub

    Private Sub dtpEviHearing_ValueChanged(sender As Object, e As EventArgs) Handles dtpEviHearing.ValueChanged
        DatePickerYear(dtpEviHearing)
    End Sub
    Private Sub dtpEviHearing_MouseDown(sender As Object, e As EventArgs) Handles dtpEviHearing.MouseDown
        If dtpEviHearing.Checked = False Then ClsDTP(dtpEviHearing)
    End Sub


    Private Sub cboType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged
        If cboType.SelectedIndex > 0 Then
            statusType = cboType.SelectedValue
            showstatusNext()
        End If
    End Sub

    Private Sub dtpDue_ValueChanged(sender As Object, e As EventArgs) Handles dtpDue.ValueChanged
        DatePickerYear(dtpDue)
    End Sub
    Private Sub dtpDue_MouseDown(sender As Object, e As EventArgs) Handles dtpDue.MouseDown
        If dtpDue.Checked = False Then ClsDTP(dtpDue)
    End Sub

    Private Sub btnFlowDetail_Click(sender As Object, e As EventArgs) Handles btnFlowDetail.Click
        Dim frm As New FrmFlowDetail
        frm.ConID = TxtConid.Text
        frm.statusN = cboSteps.SelectedValue
        frm.ShowDialog()
    End Sub
End Class