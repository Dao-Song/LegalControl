Public Class FrmLegalTranOther

    Public tc As TabControl
    Public ts As Integer
    Public statusP As String
    Public statusN As String
    Public statusType As String
    Public TranDetai As String
    Public statusDetai As String
    Public AppID As String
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
        'Close()
        If MessageBox.Show("คุณต้องการ Exit ใช่หรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
            If FindId <> "ShowControl" Then
                Dim frm As New FrmCheck
                OpenChildForms(frm)
            End If
            FlagEdit = "NEW"
            Close()
        End If
    End Sub

    Private Sub FrmLegalTranHold_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        chkpickerdate()
        showstatus()
        showResult()
        RefreshListView()
        GetLegalDetail()

        showsteps()
        showCollat()
        showLawyer()
        showLawDealer()
        showEscortLawyer()
        showEscortLawDealer()
        showDetail()
        showHeadDetail()
        showType()
        statusType = "60"
        cboType.SelectedValue = statusType
        If txtCapitalSue.Text = "" Then
            CalCapitalSue()
        End If
        'If Trim(TxtType.Text) = "12" Then
        '    PanelEvident.Visible = True
        '    PanelBrtSue.Visible = True
        '    Panel_H.Visible = True
        '    'Panel6.Visible = True
        '    TabBankruptcy.TabPages.Remove(TabPage2)
        'ElseIf Trim(TxtType.Text) = "LK" Then
        '    PanelEvident.Visible = False
        '    PanelBrtSue.Visible = False
        '    Panel_H.Visible = True
        'Else

        'End If
        'If cboSteps.SelectedValue = "12" Then
        '    TabBankruptcy.Enabled = True
        '    PanelBrtSue.Enabled = False
        '    'PanelEvident.Enabled = False
        '    TabSue.Enabled = False
        '    TabFirstMeeting.Enabled = False
        '    TabRequestRepay.Enabled = False
        '    TabRepayment.Enabled = False
        'End If
        TabBankruptcy.TabPages.Remove(TabRepayment)
        TabBankruptcy.TabPages.Remove(TabFirstMeeting)
        showstepDetail()
        ShowAdvertise()
        showProcess()
        ListViewOther()
        'If FlagEdit = "NEW" Then
        '    PanelHL.Enabled = True
        'Else
        '    PanelHL.Enabled = False
        'End If

    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvOther, New Font(pfTH.Families(0), 14, FontStyle.Bold))
        ForceDataGridViewFont(Me.dgvcoll, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.btnOpen.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnUploadfile.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExpense.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)



        Me.TabBankruptcy.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtMeetRemark.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)
        Me.txtRepayRemark.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)
        Me.txtRequestRemark.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)

        Me.btnsaveother.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnnewother.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDelother.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtDetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvOther.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvOther.ColumnHeadersHeight = 26
        Me.dgvOther.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvOther.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvOther.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvOther.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.dgvcoll.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)

    End Sub
    Private Sub chkpickerdate()

        ClsDTP(dtpTranDate)
        ClsDTP(dtpMeetActionDate)
        ClsDTP(dtpMeetTranDate)
        ClsDTP(dtpRepayDate)
        ClsDTP(dtpRepayTranDate)
        ClsDTP(dtpReqPetitionDate)
        ClsDTP(dtpAppmCourtDate)
        ClsDTP(dtpSueDate)
        ClsDTP(dtpSDate)
        ClsDTP(dtpEscortSueDate)
        ClsDTP(dtpEscortCourtDate)
        ClsDTP(dtpescortdate)


        DatePickerYear(dtpTranDate)
        DatePickerYear(dtpMeetActionDate)
        DatePickerYear(dtpMeetTranDate)
        DatePickerYear(dtpRepayDate)
        DatePickerYear(dtpRepayTranDate)
        DatePickerYear(dtpReqPetitionDate)
        DatePickerYear(dtpAppmCourtDate)
        DatePickerYear(dtpSueDate)
        DatePickerYear(dtpSDate)
        DatePickerYear(dtpEscortSueDate)
        DatePickerYear(dtpEscortCourtDate)
        DatePickerYear(dtpescortdate)
    End Sub
    Private Sub ShowAdvertise()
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
    Function calDateDiff(as_type As String, FromDate As String, ToDate As String) As String
        calDateDiff = DateDiff(as_type, Date2YMDD(FromDate), Date2YMDD(ToDate))
        asDiff = calDateDiff
    End Function
    Public Function Date2YMDD(as_date As String)
        Date2YMDD = Mid(as_date, 7, 4) & "/" & Mid(as_date, 4, 2) & "/" & Mid(as_date, 1, 2)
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
            txtProcessedDate.Text = chkDBNull(dtl.Rows(0).Item("Remarks"))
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

    Private Sub showType()
        cSql = "select  LgTypeID,LgTypeName"
        cSql &= " from mLegalType WHERE LgTypeID not in ('10','20','30','40','50')  order by abs(LgTypeID) asc"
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
    Private Sub showResult()
        cSql = "select  LgresultId,LgresultDetail"
        cSql &= " from mLegalResult where LgFlowID='" & Trim(statusN) & "' and LgTypeId='" & Trim(statusType) & "' "
        'cSql &= " order by abs(LgresultId) asc"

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
            'cSql &= " order by abs(LgresultId) asc"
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
        cSql &= " where LgFlowID not in ('N') ORDER BY abs(LgFlowID) asc"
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
    '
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
    Private Sub showsteps()
        Dim dt3 As New DataTable
        Dim dt4 As New DataTable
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
    Private Sub showProcess()
        Dim dt3 As New DataTable
        Dim dt4 As New DataTable

        cSql = " SELECT f.LgFlowID,s.LgFlowName FROM mLegalFlow f 
                     inner join mLegalStep s on  f.LgFlowID= s.LgFlowID"
        If cboType.SelectedIndex > 0 Then
            cSql &= " where LgTypeID ='" & Trim(statusType) & "' "
        End If
        cSql &= " Order by LgTypeID,LgFlowSeq "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt3.NewRow()
        row(0) = ""
        row(1) = ""
        dt3.Rows.InsertAt(row, 0)
        cboProcessStep.DataSource = dt3
        cboProcessStep.ValueMember = "LgFlowID"
        cboProcessStep.DisplayMember = "LgFlowName"
        cboProcessStep.SelectedValue = cboSteps.SelectedValue
    End Sub
    Private Sub showLawyer()
        Dim dt6 As New DataTable
        cSql = "select  LawID,LawName"
        cSql &= " from mLawyer"
        If cboLawDealer.SelectedIndex <> 0 Then
            cSql &= " where DealerID ='" & Trim(cboLawDealer.SelectedValue) & "' "
        End If
        cSql &= " order by LawID"
        dt6 = modCommon.GetExecuteDataTable1(cSql)
        If dt6.Rows.Count = 0 Then
            cSql = "select  LawID,LawName"
            cSql &= " from mLawyer"
            cSql &= " order by LawID"
            dt6 = modCommon.GetExecuteDataTable1(cSql)
        End If
        Dim row As DataRow = dt6.NewRow()
        row(0) = ""
        row(1) = ""
        dt6.Rows.InsertAt(row, 0)
        cboLaywer.DataSource = dt6
        cboLaywer.ValueMember = "LawID"
        cboLaywer.DisplayMember = "LawName"
        cboLaywer.SelectedValue = 0
    End Sub
    Private Sub showLawDealer()
        Dim dt7 As New DataTable
        cSql = "select  DealerID,DealerName"
        cSql &= " from mLawDealer"
        cSql &= " order by DealerID"
        dt7 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt7.NewRow()
        row(0) = ""
        row(1) = ""
        dt7.Rows.InsertAt(row, 0)
        cboLawDealer.DataSource = dt7
        cboLawDealer.ValueMember = "DealerID"
        cboLawDealer.DisplayMember = "DealerName"
        cboLawDealer.SelectedValue = 0
    End Sub
    Private Sub showEscortLawyer()
        Dim dt6 As New DataTable
        cSql = "select  LawID,LawName"
        cSql &= " from mLawyer"
        If cboLawDealer.SelectedIndex <> 0 Then
            cSql &= " where DealerID ='" & Trim(cboLawDealer.SelectedValue) & "' "
        End If
        cSql &= " order by LawID"
        dt6 = modCommon.GetExecuteDataTable1(cSql)
        If dt6.Rows.Count = 0 Then
            cSql = "select  LawID,LawName"
            cSql &= " from mLawyer"
            cSql &= " order by LawID"
            dt6 = modCommon.GetExecuteDataTable1(cSql)
        End If
        Dim row As DataRow = dt6.NewRow()
        row(0) = ""
        row(1) = ""
        dt6.Rows.InsertAt(row, 0)
        cboEscLaw.DataSource = dt6
        cboEscLaw.ValueMember = "LawID"
        cboEscLaw.DisplayMember = "LawName"
        cboEscLaw.SelectedValue = 0
    End Sub
    Private Sub showEscortLawDealer()
        Dim dt7 As New DataTable
        cSql = "select  DealerID,DealerName"
        cSql &= " from mLawDealer"
        cSql &= " order by DealerID"
        dt7 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt7.NewRow()
        row(0) = ""
        row(1) = ""
        dt7.Rows.InsertAt(row, 0)
        cboEscDealer.DataSource = dt7
        cboEscDealer.ValueMember = "DealerID"
        cboEscDealer.DisplayMember = "DealerName"
        cboEscDealer.SelectedValue = 0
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
    Private Sub showDetail()
        cSql = "select BrtSueTranDate,BrtSueLawName,BrtSueDate,BrtCapitalSue,BrtSueRecv,BrtSueCourtDate,BrtSueCourtTime"
        cSql &= ",BrtSueDealerId,BrtSueCourtDetail,BrtJudTranDate,BrtJudDate,BrtDetail"
        cSql &= ",RequestTranDate, RequestPetitionDate, RequestSeq, RequestCourt"
        cSql &= ",RepayTranDate, RepayDate, RepaySeq, RepayCourt"
        cSql &= ",MeetTranDate, MeetSeq, MeetCourt, MeetResults, MeetActionDate, MeetActionResult,RequestRemark,RepayRemark,MeetRemark"
        cSql &= ",EscortTranDate,EscortCapitalSue,EscortDealerId,EscortLawName,EscortSueRecv,EscortSueDate"
        cSql &= ",EscortCourtName,EscortCourtDate,EscortCourtTime"
        cSql &= " ,Plaintiff, Defendant, AmtPeriod, PayDebtName, DebtNo"
        cSql &= " from pLegalDetail"
        cSql &= " Where ConID='" & TxtConid.Text & "' "
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            'TxtConid.Text = "" 
            cboLawDealer.SelectedValue = chkDBNull(dtl.Rows(0).Item("BrtSueDealerId"))
            If chkDBNull(dtl.Rows(0).Item("BrtSueTranDate")) <> "" Then
                dtpSDate.Checked = True
                dtpSDate.Value = ShowDateCysth(dtl.Rows(0).Item("BrtSueTranDate"))
            Else
                ClsDTP(dtpSDate)
            End If
            txtCapitalSue.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("BrtCapitalSue")))
            txtCharge.Text = chkDBNull(dtl.Rows(0).Item("BrtSueRecv"))
            cboLaywer.Text = chkDBNull(dtl.Rows(0).Item("BrtSueLawName"))
            If chkDBNull(dtl.Rows(0).Item("BrtSueDate")) <> "" Then
                dtpSueDate.Checked = True
                dtpSueDate.Text = ShowDateCysth(dtl.Rows(0).Item("BrtSueDate"))
            Else
                ClsDTP(dtpSueDate)
            End If

            txtCourt.Text = chkDBNull(dtl.Rows(0).Item("BrtSueCourtDetail"))
            If chkDBNull(dtl.Rows(0).Item("BrtSueCourtDate")) <> "" Then
                dtpAppmCourtDate.Checked = True
                dtpAppmCourtDate.Value = ShowDateCysth(dtl.Rows(0).Item("BrtSueCourtDate"))
            Else
                ClsDTP(dtpAppmCourtDate)
            End If
            txtAppmCourtTime.Text = chkDBNull(dtl.Rows(0).Item("BrtSueCourtTime"))
            If chkDBNull(dtl.Rows(0).Item("RequestTranDate")) <> "" Then
                dtpReqTranDate.Checked = True
                dtpReqTranDate.Value = ShowDateCysth(dtl.Rows(0).Item("RequestTranDate"))
            Else
                ClsDTP(dtpReqTranDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("RequestPetitionDate")) <> "" Then
                dtpReqPetitionDate.Checked = True
                dtpReqPetitionDate.Value = ShowDateCysth(dtl.Rows(0).Item("RequestPetitionDate"))
            Else
                ClsDTP(dtpReqPetitionDate)
            End If
            txtRequestSeq.Text = chkDBNull(dtl.Rows(0).Item("RequestSeq"))
            txtRequestCourt.Text = chkDBNull(dtl.Rows(0).Item("RequestCourt"))
            txtPlaintiff.Text = chkDBNull(dtl.Rows(0).Item("Plaintiff"))
            txtDefendant.Text = chkDBNull(dtl.Rows(0).Item("Defendant"))
            txtAmtPeriod.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("AmtPeriod")))
            txtPayDebtName.Text = chkDBNull(dtl.Rows(0).Item("PayDebtName"))
            txtDebtNo.Text = chkDBNull(dtl.Rows(0).Item("DebtNo"))

            If chkDBNull(dtl.Rows(0).Item("RepayTranDate")) <> "" Then
                dtpRepayTranDate.Checked = True
                dtpRepayTranDate.Value = ShowDateCysth(dtl.Rows(0).Item("RepayTranDate"))
            Else
                ClsDTP(dtpRepayTranDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("RepayDate")) <> "" Then
                dtpRepayDate.Checked = True
                dtpRepayDate.Value = ShowDateCysth(dtl.Rows(0).Item("RepayDate"))
            Else
                ClsDTP(dtpRepayDate)
            End If
            txtRepaySeq.Text = chkDBNull(dtl.Rows(0).Item("RepaySeq"))
            txtRepayCourt.Text = chkDBNull(dtl.Rows(0).Item("RepayCourt"))
            If chkDBNull(dtl.Rows(0).Item("MeetTranDate")) <> "" Then
                dtpMeetTranDate.Checked = True
                dtpMeetTranDate.Value = ShowDateCysth(dtl.Rows(0).Item("MeetTranDate"))
            Else
                ClsDTP(dtpMeetTranDate)
            End If
            txtMeetSeq.Text = chkDBNull(dtl.Rows(0).Item("MeetSeq"))
            txtMeetCourt.Text = chkDBNull(dtl.Rows(0).Item("MeetCourt"))
            cboMeetResults.Text = chkDBNull(dtl.Rows(0).Item("MeetResults"))
            If chkDBNull(dtl.Rows(0).Item("MeetActionDate")) <> "" Then
                dtpMeetActionDate.Checked = True
                dtpMeetActionDate.Value = ShowDateCysth(dtl.Rows(0).Item("MeetActionDate"))
            Else
                ClsDTP(dtpMeetActionDate)
            End If
            cboMeetActionResult.Text = chkDBNull(dtl.Rows(0).Item("MeetActionResult"))
            txtRequestRemark.Text = chkDBNull(dtl.Rows(0).Item("RequestRemark"))
            txtRepayRemark.Text = chkDBNull(dtl.Rows(0).Item("RepayRemark"))
            txtMeetRemark.Text = chkDBNull(dtl.Rows(0).Item("MeetRemark"))
            'mskJudTran.Text = ShowDateTH(dtl.Rows(0).Item("FJudTranDate"))
            'mskJudDate.Text = ShowDateTH(dtl.Rows(0).Item("FJudDate"))
            'txtDecidedCase.Text = dtl.Rows(0).Item("FJudDecidedCase")
            'txtJudgment.Text = dtl.Rows(0).Item("FJudgment")


            If chkDBNull(dtl.Rows(0).Item("EscortTranDate")) <> "" Then
                dtpescortdate.Checked = True
                dtpescortdate.Value = ShowDateCysth(dtl.Rows(0).Item("EscortTranDate"))
            Else
                ClsDTP(dtpescortdate)
            End If
            txtEscortCapitalSue.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("EscortCapitalSue")))
            cboEscDealer.SelectedValue = chkDBNull(dtl.Rows(0).Item("EscortDealerId"))
            cboEscLaw.Text = chkDBNull(dtl.Rows(0).Item("EscortLawName"))
            txtEscortRecv.Text = chkDBNull(dtl.Rows(0).Item("EscortSueRecv"))

            If chkDBNull(dtl.Rows(0).Item("EscortSueDate")) <> "" Then
                dtpEscortSueDate.Checked = True
                dtpEscortSueDate.Text = ShowDateCysth(dtl.Rows(0).Item("EscortSueDate"))
            Else
                ClsDTP(dtpEscortSueDate)
            End If

            txtEscortCourt.Text = chkDBNull(dtl.Rows(0).Item("EscortCourtName"))
            If chkDBNull(dtl.Rows(0).Item("EscortCourtDate")) <> "" Then
                dtpEscortCourtDate.Checked = True
                dtpEscortCourtDate.Value = ShowDateCysth(dtl.Rows(0).Item("EscortCourtDate"))
            Else
                ClsDTP(dtpEscortCourtDate)
            End If
            txtEscortCourtTime.Text = chkDBNull(dtl.Rows(0).Item("EscortCourtTime"))
        End If
    End Sub

    Private Sub showHeadDetail()

        cSql = "select NotisDate,DebtDate,CancelConDate from pLegalContract Where ConID='" & TxtConid.Text & "' "
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            mskLetter.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("NotisDate")))
            mskdebt.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("DebtDate")))
            MskNoticeDate.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("CancelConDate")))
        End If
        dtl.Dispose()

    End Sub
    Private Sub RefreshListView()
        Dim TmpDate As String = ""
        Dim PTotal As Double = 0
        Dim SumOut As Double = 0
        Dim SumVat As Double = 0
        Dim pLeft As Double = 0
        cSql = " SELECT ConID,convert(varchar(20),dateadd(year,+543,convert(varchar(20),ConPayDate)),103) as LastPayDate ,ConBalance"
        cSql &= " ,isnull(Cust_Name,'') + ' ' + isnull(Cust_LastName,'') as Custname ,ConStatus,substatus"
        cSql &= " ,ConAmount,ConBalance,LoanMonth,PeriodAmount,OutstandingBalance,InterestRate,AccruedInterest,PeriodCost,OverdueDays,DefaultInterest"
        cSql &= " FROM plegalContract LEFT OUTER JOIN View_Customer ON plegalContract.conCIFNo = View_Customer.Cust_Code"
        cSql &= " where ConStatus ='L' and plegalContract.ConID ='" & Trim(TxtConid.Text) & "' "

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
        CalCapitalSue()
        CheckNextStatus()

    End Sub
    Private Sub CalCapitalSue()
        txtCapitalSue.Text = ShowNumber(ChkNumber(txtLoanBalance.Text) + ChkNumber(TxtVats.Text) + ChkNumber(txtdefaultInterest.Text))
    End Sub
    Private Sub CheckNextStatus()
        'If Trim(TxtMan3.Text) = "K" Then
        '    TxtNextStatus.Text = "ติดตามส่วนขาดจำหน่ายรถยึด"
        'ElseIf Trim(TxtMan3.Text) = "L" Then
        '    TxtNextStatus.Text = "จำหน่ายรถยึด"
        'ElseIf Trim(TxtMan3.Text) = "V" Then
        '    TxtNextStatus.Text = "ส่งทนาย"
        'ElseIf Trim(TxtMan3.Text) = "M" Then
        '    TxtNextStatus.Text = "รับฟ้อง"
        'ElseIf Trim(TxtMan3.Text) = "N" Then
        '    TxtNextStatus.Text = "รับผลคดี"
        'ElseIf Trim(TxtMan3.Text) = "O" Then
        '    TxtNextStatus.Text = "พิพากษา"
        'ElseIf Trim(TxtMan3.Text) = "P" Then
        '    TxtNextStatus.Text = "สืบทรัพย์/สืบไม่มีทรัพย์"
        'ElseIf Trim(TxtMan3.Text) = "Q" Then
        '    TxtNextStatus.Text = "ตั้งเรื่องยึดอายัด"
        'ElseIf Trim(TxtMan3.Text) = "R" Then
        '    TxtNextStatus.Text = "ยึดทรัพย์/อายัด"
        'ElseIf Trim(TxtMan3.Text) = "S" Or Trim(TxtMan3.Text) = "T" Then
        '    TxtNextStatus.Text = "ยึดทรัพย์/อายัด"
        'ElseIf Trim(TxtMan3.Text) = "W" Then
        '    TxtNextStatus.Text = "สืบไม่มีทรัพย์"
        'End If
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
        End If

        Dim Department As String = ""

        Dim DateSelect As String = GetDateEng(dtpSDate.Value.ToString("yyyyMMdd", engDateFormat))
        Dim TmpSeq As Integer = 0
        Dim TmpData As String = ""
        If cboSteps.SelectedValue = "13" Then
            If dtpSDate.Checked = False Then
                MsgBox("กรุณากรอก วันทีทำรายการส่งฟ้อง", MsgBoxStyle.Information)
                dtpSDate.Focus()
                Exit Sub
            End If
            'ElseIf cboSteps.SelectedValue = "15" Then
            '    If dtpRepayTranDate.Checked = False Then
            '        MsgBox("กรุณากรอก วันที่ทำรายการ", MsgBoxStyle.Information)
            '        dtpRepayTranDate.Focus()
            '        Exit Sub
            '    End If

            'ElseIf cboSteps.SelectedValue = "16" Then
            '    If dtpRepayTranDate.Checked = False Then
            '        MsgBox("กรุณากรอก วันที่ทำรายการ", MsgBoxStyle.Information)
            '        dtpRepayTranDate.Focus()
            '        Exit Sub
            '    End If

            'ElseIf cboSteps.SelectedValue = "17" Then
            '    If dtpMeetTranDate.Checked = False Then
            '        MsgBox("กรุณากรอก วันทีทำรายการ", MsgBoxStyle.Information)
            '        dtpMeetTranDate.Focus()
            '        Exit Sub
            '    End If
        End If

        savepLegalDetail()

        cSql = " update pLegalDetail set"
        cSql &= " UndecidedCase='" & Trim(txtUndecidedCaseNo.Text) & "',"
        cSql &= " DecidedCase='" & Trim(txtDecidedCase.Text) & "' "
        cSql &= " WHERE ConID ='" & TxtConid.Text & "'"
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

        If FindId <> "ShowControl" Then
            cSql = "select * from  pLegalContract  where  ConID ='" & TxtConid.Text & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = " update pLegalContract set"
                cSql &= " SubStatus = '" & Trim(cboNextStatus.SelectedValue) & "',"
                cSql &= " Court='" & cboType.SelectedValue & "',"
                cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                cSql &= " WHERE ConID ='" & TxtConid.Text & "' "
            End If
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        End If

        If FlagEdit = "NEW" Then
            cSql = "select * from  pLegalControl  where  ConID ='" & TxtConid.Text & "' and Status ='" & Trim(cboNextStatus.SelectedValue) & "' "
            cSql &= " and Court='" & cboType.SelectedValue & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                If FlagEdit = "NEW" Then
                    cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,Remarks,StepResults,Guarantee,CurrentRespon, Assignment,CreateUser,CreateDate)"
                    cSql &= "  values ("
                    cSql &= "'" & Trim(TxtConid.Text) & "',"
                    cSql &= "'" & Trim(cboNextStatus.SelectedValue) & "',"
                    If cboType.Text = "" Then
                        cSql &= "'" & Trim("12") & "',"
                    Else
                        cSql &= "'" & Trim(cboType.SelectedValue) & "',"
                    End If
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
                End If

            Else
                cSql = " update pLegalControl set "
                cSql &= " Status = '" & cboNextStatus.SelectedValue & "',"
                If cboType.Text = "" Then
                    cSql &= " Court= '" & Trim("12") & "',"
                Else
                    cSql &= "Court='" & Trim(cboType.SelectedValue) & "',"
                End If
                'cSql &= " ConSeq='" & GenidControl(Trim(txtConID.Text)) & "',"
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
            dt1.Dispose()
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)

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


        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If

    End Sub
    Public Sub savepLegalDetail()

        cSql = "select * from  pLegalDetail  where  ConID ='" & TxtConid.Text & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "Insert into pLegalDetail (ConID,Capital,LgStatusDate,VLawType,BrtSueTranDate,BrtCapitalSue,BrtSueLawName,BrtSueDate,BrtSueRecv,BrtSueCourtDate"
            cSql &= ",BrtSueCourtTime,BrtSueDealerId,BrtSueCourtDetail"
            'cSql &= ",BrtJudTranDate,BrtJudDate,BrtJudSeq,BrtSueResults,BrtDetail"
            cSql &= ")"
            cSql &= "  values ("
            cSql &= "'" & Trim(TxtConid.Text) & "',"
            cSql &= "'" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
            cSql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            cSql &= "'" & Trim(statusType) & "',"
            If dtpSDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpSDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
            cSql &= "'" & Trim(cboLaywer.Text) & "',"
            If dtpSueDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpSueDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(txtCharge.Text) & "',"
            If dtpAppmCourtDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpAppmCourtDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(txtAppmCourtTime.Text) & "',"
            cSql &= "'" & Trim(cboLawDealer.SelectedValue) & "',"
            cSql &= "'" & Trim(txtCourt.Text) & "' "
            'cSql &= "'" & Trim(cboResult.Text) & "'"
            'cSql &= "'" & SaveDateDBEng(Trim(mskBrtJudTranDate.Text)) & "',"
            'cSql &= "'" & SaveDateDBEng(Trim(mskBrtJudDate.Text)) & "',"
            'cSql &= "'" & Trim(txtSeq.Text) & "',"
            'cSql &= "'" & Trim(txtBrtDetail.Text) & "'"
            cSql &= ")"
        ElseIf dt1.Rows.Count > 0 Then
            If cboSteps.SelectedValue = "13" Or cboSteps.SelectedValue = "1" Then
                cSql = "Update  pLegalDetail set "
                cSql &= "LgStatusDate='" & Trim(Now.ToString("yyyyMMdd", engDateFormat)) & "',"
                cSql &= "Capital='" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
                If dtpSDate.Checked = True Then
                    cSql &= "BrtSueTranDate='" & GetDateEng(Trim(dtpSDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "BrtSueTranDate='',"
                End If
                cSql &= "BrtCapitalSue='" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
                cSql &= "BrtSueLawName='" & Trim(cboLaywer.Text) & "',"
                If dtpSueDate.Checked = True Then
                    cSql &= "BrtSueDate='" & GetDateEng(Trim(dtpSueDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "BrtSueDate='',"
                End If
                cSql &= "BrtSueRecv='" & Trim(txtCharge.Text) & "',"
                If dtpAppmCourtDate.Checked = True Then
                    cSql &= "BrtSueCourtDate='" & GetDateEng(Trim(dtpAppmCourtDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "BrtSueCourtDate='',"
                End If
                cSql &= "BrtSueCourtTime='" & Trim(txtAppmCourtTime.Text) & "',"
                cSql &= "BrtSueDealerId='" & Trim(cboLawDealer.SelectedValue) & "',"
                cSql &= "BrtSueCourtDetail='" & Trim(txtCourt.Text) & "' "
                'cSql &= "BrtJudTranDate='" & SaveDateDBEng(Trim(mskBrtJudTranDate.Text)) & "',"
                'cSql &= "BrtJudDate='" & SaveDateDBEng(Trim(mskBrtJudDate.Text)) & "',"
                'cSql &= "BrtJudSeq='" & Trim(txtSeq.Text) & "',"
                'cSql &= "BrtSueResults='" & Trim(cboResult.Text) & "',"
                'cSql &= "BrtDetail='" & Trim(txtBrtDetail.Text) & "'"
                cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"

            ElseIf cboSteps.SelectedValue = "14" Then
                cSql = "Update  pLegalDetail set "
                cSql &= "LgStatusDate='" & Trim(Now.ToString("yyyyMMdd", engDateFormat)) & "',"
                If dtpReqTranDate.Checked = True Then
                    cSql &= "RequestTranDate='" & GetDateEng(Trim(dtpReqTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "RequestTranDate='',"
                End If
                If dtpReqPetitionDate.Checked = True Then
                    cSql &= "RequestPetitionDate='" & GetDateEng(Trim(dtpReqPetitionDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "RequestPetitionDate='',"
                End If
                cSql &= "RequestSeq='" & Trim(txtRequestSeq.Text) & "',"
                cSql &= "RequestRemark='" & Trim(txtRequestRemark.Text) & "',"
                cSql &= "RequestCourt='" & Trim(txtRequestCourt.Text) & "',"
                cSql &= " Plaintiff = '" & Trim(txtPlaintiff.Text) & "',"
                cSql &= " Defendant = '" & Trim(txtDefendant.Text) & "',"
                cSql &= " AmtPeriod = '" & Trim(ChkNumber(txtAmtPeriod.Text)) & "',"
                cSql &= " PayDebtName = '" & Trim(txtPayDebtName.Text) & "',"
                cSql &= " DebtNo = '" & Trim(ChkNumber(txtDebtNo.Text)) & "' "

                cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"
            ElseIf cboSteps.SelectedValue = "15" Then
                cSql = "Update  pLegalDetail set "
                cSql &= "LgStatusDate='" & Trim(Now.ToString("yyyyMMdd", engDateFormat)) & "',"
                If dtpRepayTranDate.Checked = True Then
                    cSql &= "RepayTranDate='" & GetDateEng(Trim(dtpRepayTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "RepayTranDate='',"
                End If
                If dtpRepayDate.Checked = True Then
                    cSql &= "RepayDate='" & GetDateEng(Trim(dtpRepayDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "RepayDate='',"
                End If
                cSql &= "RepaySeq='" & Trim(txtRepaySeq.Text) & "',"
                cSql &= "RepayRemark='" & Trim(txtRepayRemark.Text) & "',"
                cSql &= "RepayCourt='" & Trim(txtRepayCourt.Text) & "'"
                cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"
            ElseIf cboSteps.SelectedValue = "16" Then
                cSql = "Update  pLegalDetail set "
                cSql &= "LgStatusDate='" & Trim(Now.ToString("yyyyMMdd", engDateFormat)) & "',"
                If dtpMeetTranDate.Checked = True Then
                    cSql &= "MeetTranDate='" & GetDateEng(Trim(dtpMeetTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "MeetTranDate='',"
                End If
                cSql &= "MeetSeq='" & Trim(txtMeetSeq.Text) & "',"
                cSql &= "MeetCourt='" & Trim(txtMeetCourt.Text) & "',"
                cSql &= "MeetResults='" & Trim(cboMeetResults.Text) & "',"
                If dtpMeetActionDate.Checked = True Then
                    cSql &= "MeetActionDate='" & GetDateEng(Trim(dtpMeetActionDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "MeetActionDate='',"
                End If
                cSql &= "MeetRemark='" & Trim(txtMeetRemark.Text) & "',"
                cSql &= "MeetActionResult='" & Trim(cboMeetActionResult.Text) & "'"
                cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"

            ElseIf cboSteps.SelectedValue = "40" Then

                cSql = "Update  pLegalDetail set "
                cSql &= "LgStatusDate='" & Trim(Now.ToString("yyyyMMdd", engDateFormat)) & "',"
                cSql &= "Capital='" & ChkNumber(Trim(txtEscortCapitalSue.Text)) & "',"
                If dtpescortdate.Checked = True Then
                    cSql &= "EscortTranDate='" & GetDateEng(Trim(dtpescortdate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "EscortTranDate='',"
                End If
                cSql &= "EscortCapitalSue='" & ChkNumber(Trim(txtEscortCapitalSue.Text)) & "',"
                cSql &= "EscortDealerId='" & Trim(cboEscDealer.SelectedValue) & "',"
                cSql &= "EscortLawName='" & Trim(cboEscLaw.Text) & "',"
                cSql &= "EscortSueRecv='" & Trim(txtCharge.Text) & "',"
                If dtpEscortSueDate.Checked = True Then
                    cSql &= "EscortSueDate='" & GetDateEng(Trim(dtpEscortSueDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "EscortSueDate='',"
                End If
                cSql &= "EscortCourtName='" & Trim(txtEscortCourt.Text) & "', "
                If dtpEscortCourtDate.Checked = True Then
                    cSql &= "EscortCourtDate='" & GetDateEng(Trim(dtpEscortCourtDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "EscortCourtDate='',"
                End If
                cSql &= "EscortCourtTime='" & Trim(txtEscortCourtTime.Text) & "' "
                cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"
            End If

        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

    End Sub
    Private Sub txtSueholddate_KeyPress(sender As Object, e As KeyPressEventArgs)
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("ป้อนข้อมูลตัวเลขเท่านั้น", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub



    Private Sub lblShow_Click(sender As Object, e As EventArgs) Handles lblShow.Click
        Dim frm As New frmSearch
        frm.ShowDialog()
    End Sub

    Private Sub cboNextStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboNextStatus.SelectedIndexChanged
        'If cboNextStatus.SelectedIndex > 0 Then
        '    cboProcessStep.SelectedValue = cboNextStatus.SelectedValue
        'End If

    End Sub

    Private Sub cboSteps_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSteps.SelectedIndexChanged
        If cboSteps.SelectedIndex > 0 Then

            If cboSteps.SelectedValue = "13" And statusN = "13" Then
                TLPOther.Enabled = False
                TabBankruptcy.SelectedTab = TabSue
                TabBankruptcy.Enabled = True
                TabSue.Enabled = True

                'PanelEvident.Enabled = False
                PanelBrtSue.Enabled = True

                TabRequestRepay.Enabled = False
                TabRepayment.Enabled = False
                TabFirstMeeting.Enabled = False
                TabReceivershipOrder.Enabled = False
            ElseIf cboSteps.SelectedValue = "14" And statusN = "14" Then
                TabBankruptcy.Enabled = True
                TabBankruptcy.SelectedTab = TabRequestRepay
                PanelBrtSue.Enabled = True
                'PanelEvident.Enabled = False
                TabRequestRepay.Enabled = True
                TabSue.Enabled = False
                TabRepayment.Enabled = False
                TabFirstMeeting.Enabled = False
                TabReceivershipOrder.Enabled = False
            ElseIf cboSteps.SelectedValue = "15" And statusN = "15" Then
                TabBankruptcy.Enabled = True 'tab รวม
                TabBankruptcy.SelectedTab = TabRepayment
                TabRequestRepay.Enabled = False
                TabSue.Enabled = False
                TabRepayment.Enabled = True
                TabFirstMeeting.Enabled = False

            ElseIf cboSteps.SelectedValue = "16" And statusN = "16" Then
                TabBankruptcy.Enabled = True
                TabBankruptcy.SelectedTab = TabFirstMeeting
                TabRequestRepay.Enabled = False
                TabSue.Enabled = False
                TabRepayment.Enabled = False
                TabFirstMeeting.Enabled = True
                TLPOther.Enabled = False
            ElseIf cboSteps.SelectedValue = "17" And statusN = "17" Then
                TabBankruptcy.Enabled = True
                TabBankruptcy.SelectedTab = TabRepayment
                TabRequestRepay.Enabled = False
                TabSue.Enabled = False
                TabRepayment.Enabled = True
                TabFirstMeeting.Enabled = False
                TLPOther.Enabled = False
            ElseIf cboSteps.SelectedValue = "40" Then
                TabBankruptcy.SelectedTab = TabReceivershipOrder
                TLPOther.Enabled = False
                TabOthers.Enabled = False
                TabRequestRepay.Enabled = False
                TabSue.Enabled = False
                TabRepayment.Enabled = False
                TabFirstMeeting.Enabled = False
                TabReceivershipOrder.Enabled = True
            Else
                TabBankruptcy.SelectedTab = TabOthers
                TLPOther.Enabled = True
                TabOthers.Enabled = True
                TabBankruptcy.Enabled = True
                TabRequestRepay.Enabled = False
                TabSue.Enabled = False
                TabRepayment.Enabled = False
                TabFirstMeeting.Enabled = False
                TabReceivershipOrder.Enabled = False
            End If
            showstepDetail()
        End If
        If cboSteps.SelectedIndex > 0 Then
            cboProcessStep.SelectedValue = cboSteps.SelectedValue
        End If
    End Sub

    Private Sub btnExpense_Click(sender As Object, e As EventArgs) Handles btnExpense.Click
        Dim frm As New FrmExpenseDetail
        frm.txtconid.Text = TxtConid.Text
        frm.stepcourt = cboType.SelectedValue
        frm.stepstatus = cboSteps.SelectedValue
        frm.ShowDialog()
    End Sub

    Private Sub btnnewother_Click(sender As Object, e As EventArgs) Handles btnnewother.Click

        clearIn()
    End Sub
    Sub clearIn()
        ClsDTP(dtpTranDate)
        cboProcessStep.SelectedIndex = 0
        txtDetail.Text = ""
    End Sub

    Private Sub btnDelother_Click(sender As Object, e As EventArgs) Handles btnDelother.Click
        If dtpTranDate.Checked = False Then
            MsgBox("กรุณาเลือกรายการที่ต้องการลบ", MsgBoxStyle.Information)
            Exit Sub
        End If
        cSql = "Delete  pLegalBankruptcy where ConID = '" & Trim(TxtConid.Text) & "' And BkcProcess= '" & cboProcessStep.SelectedValue & "' "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("ลบรายการเรียบร้อย", MsgBoxStyle.Information)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
        ListViewOther()
        clearIn()
    End Sub
    Private Sub ListViewOther()
        Dim dtin As New DataTable
        cSql = "SELECT CONVERT(VARCHAR(10), DATEADD(yyyy,+543,BkcTranDate), 103) as BkcDate"
        cSql &= ",BkcProcess,LgFlowName,BkcDetail "
        cSql &= " FROM pLegalBankruptcy LEFT OUTER JOIN mLegalStep ON pLegalBankruptcy.BkcProcess = mLegalStep.LgFlowID"
        cSql &= " where ConId ='" & Trim(TxtConid.Text) & "' "
        dtin = modCommon.GetExecuteDataTable1(cSql)
        dgvOther.DataSource = dtin
        ModifyOther()
    End Sub

    Private Sub ModifyOther()
        dgvOther.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvOther.Columns(0).HeaderText = "วันที่ทำรายการ"
        dgvOther.Columns(0).Width = 110
        dgvOther.Columns(0).Frozen = True
        dgvOther.Columns(1).HeaderText = "รหัสกระบวนการ"
        dgvOther.Columns(1).Width = 100
        dgvOther.Columns(1).Visible = False
        dgvOther.Columns(2).HeaderText = "กระบวน"
        dgvOther.Columns(2).Width = 200
        dgvOther.Columns(3).HeaderText = "รายละเอียด"
        dgvOther.Columns(3).Width = 450
    End Sub
    Private Sub btnsaveother_Click(sender As Object, e As EventArgs) Handles btnsaveother.Click
        If dtpTranDate.Checked = False Then
            MsgBox("กรุณากรอก วันที่ทำรายการ ", MsgBoxStyle.Information)
            dtpTranDate.Focus()
            Exit Sub
        End If
        If cboProcessStep.SelectedIndex = 0 Then
            MsgBox("กรุณาเลือก กระบวนการ", MsgBoxStyle.Information)
            cboProcessStep.Focus()
            Exit Sub
        End If
        cSql = " select *from  pLegalBankruptcy where ConID = '" & Trim(TxtConid.Text) & "' And BkcProcess= '" & cboProcessStep.SelectedValue & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cSql = " update pLegalBankruptcy set"
            If dtpTranDate.Checked = True Then
                cSql &= " BkcTranDate='" & GetDateEng(Trim(dtpTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "' ,"
            Else
                cSql &= " BkcTranDate='' ,"
            End If
            cSql &= " BkcDetail='" & Trim(txtDetail.Text) & "' ,"
            cSql &= " UpdateUser='" & Trim(cUserID) & "' ,"
            cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "' "
            cSql &= " WHERE ConID='" & Trim(TxtConid.Text) & "' and BkcProcess= '" & cboProcessStep.SelectedValue & "' "
        Else
            cSql = "Insert into pLegalBankruptcy (ConId,BkcProcess,BkcTranDate,BkcDetail,CreateUser,CreateDate)  values ('" _
                   & Trim(TxtConid.Text) & "','" _
                   & Trim(cboProcessStep.SelectedValue) & "',"
            If dtpTranDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "' ,"
            Else
                cSql &= "'' ,"
            End If
            cSql &= "'" & Trim(txtDetail.Text) & "','" _
                   & Trim(cUserID) & "','" _
                   & Trim(GetSaveDate()) & "') "
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            ListViewOther()
            clearIn()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub dgvOther_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvOther.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvOther.CurrentRow.Index
        dtpTranDate.Value = dgvOther.Rows(r).Cells(0).Value.ToString
        cboProcessStep.SelectedValue = dgvOther.Rows(r).Cells(1).Value.ToString
        txtDetail.Text = dgvOther.Rows(r).Cells(3).Value.ToString
    End Sub

    Private Sub txtCapitalSue_LostFocus(sender As Object, e As EventArgs) Handles txtCapitalSue.LostFocus
        txtCapitalSue.Text = ShowNumber(txtCapitalSue.Text)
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

    Private Sub txtCapitalSue_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCapitalSue.KeyPress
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

    Private Sub cboLawDealer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboLawDealer.SelectedIndexChanged
        If cboLawDealer.SelectedIndex <> 0 Then
            showLawyer()
        End If
    End Sub
    Private Sub dtpSDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSDate.ValueChanged
        DatePickerYear(dtpSDate)
    End Sub

    Private Sub dtpSueDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSueDate.ValueChanged
        DatePickerYear(dtpSueDate)
    End Sub

    Private Sub dtpAppmCourtDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpAppmCourtDate.ValueChanged
        DatePickerYear(dtpAppmCourtDate)
    End Sub

    Private Sub dtpReqTranDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpReqTranDate.ValueChanged
        DatePickerYear(dtpReqTranDate)
    End Sub

    Private Sub dtpRequestPetitionDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpReqPetitionDate.ValueChanged
        DatePickerYear(dtpReqPetitionDate)
    End Sub

    Private Sub dtpRepayTranDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpRepayTranDate.ValueChanged
        DatePickerYear(dtpRepayTranDate)
    End Sub

    Private Sub dtpRepayDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpRepayDate.ValueChanged
        DatePickerYear(dtpRepayDate)
    End Sub

    Private Sub dtpMeetTranDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpMeetTranDate.ValueChanged
        DatePickerYear(dtpMeetTranDate)
    End Sub

    Private Sub dtpMeetActionDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpMeetActionDate.ValueChanged
        DatePickerYear(dtpMeetActionDate)
    End Sub

    Private Sub dtpTranDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpTranDate.ValueChanged
        DatePickerYear(dtpTranDate)
    End Sub
    Private Sub dtpSDate_MouseDown(sender As Object, e As EventArgs) Handles dtpSDate.MouseDown
        If dtpSDate.Checked = False Then ClsDTP(dtpSDate)
    End Sub

    Private Sub dtpSueDate_MouseDown(sender As Object, e As EventArgs) Handles dtpSueDate.MouseDown
        If dtpSueDate.Checked = False Then ClsDTP(dtpSueDate)
    End Sub

    Private Sub dtpAppmCourtDate_MouseDown(sender As Object, e As EventArgs) Handles dtpAppmCourtDate.MouseDown
        If dtpAppmCourtDate.Checked = False Then ClsDTP(dtpAppmCourtDate)
    End Sub

    Private Sub dtpReqTranDate_MouseDown(sender As Object, e As EventArgs) Handles dtpReqTranDate.MouseDown
        If dtpReqTranDate.Checked = False Then ClsDTP(dtpReqTranDate)
    End Sub

    Private Sub dtpRequestPetitionDate_MouseDown(sender As Object, e As EventArgs) Handles dtpReqPetitionDate.MouseDown
        If dtpReqPetitionDate.Checked = False Then ClsDTP(dtpReqPetitionDate)
    End Sub

    Private Sub dtpRepayTranDate_MouseDown(sender As Object, e As EventArgs) Handles dtpRepayTranDate.MouseDown
        If dtpRepayTranDate.Checked = False Then ClsDTP(dtpRepayTranDate)
    End Sub

    Private Sub dtpRepayDate_MouseDown(sender As Object, e As EventArgs) Handles dtpRepayDate.MouseDown
        If dtpRepayDate.Checked = False Then ClsDTP(dtpRepayDate)
    End Sub

    Private Sub dtpMeetTranDate_MouseDown(sender As Object, e As EventArgs) Handles dtpMeetTranDate.MouseDown
        If dtpMeetTranDate.Checked = False Then ClsDTP(dtpMeetTranDate)
    End Sub

    Private Sub dtpMeetActionDate_MouseDown(sender As Object, e As EventArgs) Handles dtpMeetActionDate.MouseDown
        If dtpMeetActionDate.Checked = False Then ClsDTP(dtpMeetActionDate)
    End Sub

    Private Sub dtpTranDate_MouseDown(sender As Object, e As EventArgs) Handles dtpTranDate.MouseDown
        If dtpTranDate.Checked = False Then ClsDTP(dtpTranDate)
    End Sub

    Private Sub txtEscortCapitalSue_LostFocus(sender As Object, e As EventArgs) Handles txtEscortCapitalSue.LostFocus
        If Trim(txtEscortCapitalSue.Text) <> "" Then
            txtEscortCapitalSue.Text = ShowNumber(txtEscortCapitalSue.Text)
        End If
    End Sub

    Private Sub dtpEscortCourtDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpEscortCourtDate.ValueChanged
        DatePickerYear(dtpEscortCourtDate)
    End Sub

    Private Sub dtpEscortSueDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpEscortSueDate.ValueChanged
        DatePickerYear(dtpEscortSueDate)
    End Sub

    Private Sub dtpescortdate_ValueChanged(sender As Object, e As EventArgs) Handles dtpescortdate.ValueChanged
        DatePickerYear(dtpescortdate)
    End Sub

    Private Sub dtpescortdate_MouseDown(sender As Object, e As MouseEventArgs) Handles dtpEscortSueDate.MouseDown, dtpescortdate.MouseDown, dtpEscortCourtDate.MouseDown
        If dtpEscortSueDate.Checked = False Then ClsDTP(dtpEscortSueDate)
        If dtpescortdate.Checked = False Then ClsDTP(dtpescortdate)
        If dtpEscortCourtDate.Checked = False Then ClsDTP(dtpEscortCourtDate)
    End Sub

    Private Sub cboType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged
        If cboType.SelectedIndex > 0 Then
            statusType = cboType.SelectedValue
            showsteps()
            showProcess()
        End If
    End Sub

    Private Sub btnFlowDetail_Click(sender As Object, e As EventArgs) Handles btnFlowDetail.Click
        Dim frm As New FrmFlowDetail
        frm.ConID = TxtConid.Text
        frm.statusN = cboSteps.SelectedValue
        frm.ShowDialog()
    End Sub

    Private Sub txtAmtPeriod_LostFocus(sender As Object, e As EventArgs) Handles txtAmtPeriod.LostFocus
        If txtAmtPeriod.Text.Trim <> "" Then
            txtAmtPeriod.Text = ShowNumber(txtAmtPeriod.Text.Trim)
        End If
    End Sub


    Private Sub txtAmtPeriod_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDebtNo.KeyPress, txtAmtPeriod.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("ป้อนข้อมูลตัวเลขเท่านั้น", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub


End Class