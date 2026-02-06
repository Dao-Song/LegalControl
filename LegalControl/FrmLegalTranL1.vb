Public Class FrmLegalTranL1
    Public tc As TabControl
    Public ts As Integer
    Public statusP As String
    Public statusN As String
    Public statusType As String
    Public AppID As String
    Public TranDetai As String
    Public statusDetai As String
    Public dtl As New DataTable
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

    Private Sub FrmLegalTranL1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        chkdatepicker()
        showstatus()
        showResult()
        RefreshListView()
        GetLegalDetail()
        showsteps()
        showCollat()
        showLawyer()
        showLawDealer()
        showDetail()
        showHeadDetail()
        showType()
        If txtCapitalSue.Text = "" Then
            CalCapitalSue()
        End If
        cboType.SelectedValue = "10"
        'If cboSteps.SelectedValue = "N" Then
        '    PanelSue.Enabled = False
        '    Panelevident.Enabled = False
        '    PanelAdjudge.Enabled = False
        'ElseIf cboSteps.SelectedValue = "1" Then
        '    PanelSue.Enabled = True
        '    Panelevident.Enabled = False
        '    PanelAdjudge.Enabled = False
        'ElseIf cboSteps.SelectedValue = "14" Then
        '    PanelSue.Enabled = False
        '    Panelevident.Enabled = True
        '    PanelAdjudge.Enabled = False
        'ElseIf cboSteps.SelectedValue = "3" Then
        '    PanelSue.Enabled = False
        '    Panelevident.Enabled = False
        '    PanelAdjudge.Enabled = True
        'Else
        '    PanelSue.Enabled = False
        '    Panelevident.Enabled = False
        '    PanelAdjudge.Enabled = False
        'End If
        TabCourtofFirst.TabPages.Remove(TabCompounding)
        'If Trim(TxtStep.Text) = "V" Then
        '    Panel01.Visible = True
        '    PanelM.Enabled = True
        'ElseIf Trim(TxtStep.Text) = "M" Then
        '    Panel01.Visible = True
        '    PanelM.Enabled = False
        'ElseIf Trim(TxtStep.Text) = "N" Then
        '    Panel01.Visible = True
        '    PanelM.Enabled = False

        'End If
        showstepDetail()
        'If FlagEdit = "NEW" Then
        '    PanelHL.Enabled = True
        'Else
        '    PanelHL.Enabled = False
        'End If
    End Sub
    Sub chkdatepicker()
        ClsDTP(dtpfinalJudgment)
        ClsDTP(dtpJudTran)
        ClsDTP(dtpwritofextDate)
        ClsDTP(dtpCourtIssued)
        ClsDTP(dtpExecutionDate)
        ClsDTP(dtpJudDate)
        ClsDTP(dtpAppmCourtDate)
        ClsDTP(dtpSueDate)
        ClsDTP(dtpSDate)

        DatePickerYear(dtpfinalJudgment)
        DatePickerYear(dtpJudTran)
        DatePickerYear(dtpwritofextDate)
        DatePickerYear(dtpCourtIssued)
        DatePickerYear(dtpExecutionDate)
        DatePickerYear(dtpJudDate)
        DatePickerYear(dtpAppmCourtDate)
        DatePickerYear(dtpSueDate)
        DatePickerYear(dtpSDate)
    End Sub
    Private Sub LoadFont()

        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvcoll, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.btnOpen.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnUploadfile.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExpense.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.TabCourtofFirst.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.PanelSue.Font = New Font(pfTH.Families(0), 10, FontStyle.Bold)
        Me.Panelcom.Font = New Font(pfTH.Families(0), 10, FontStyle.Bold)
        'Me.Panel2.Font = New Font(pfTH.Families(0), 10, FontStyle.Bold)
        Me.txtJudgment.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.dgvcoll.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)

    End Sub

    Private Sub showstepDetail()
        Dim dts As New DataTable
        Dim seq As Integer = 0
        'Guarantee เก็บหลักประกัน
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
    Private Sub showResult()
        cSql = "select  LgresultId,LgresultDetail"
        cSql &= " from mLegalResult where LgFlowID='" & Trim(statusN) & "' and LgTypeID='" & Trim(statusType) & "' "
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
            ' cSql &= " order by abs(LgresultId) asc"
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
    'เลขที่หลักประกัน
    Private Sub showCollat()

        Dim dtColl As DataTable = GetCollateral(TxtConid.Text.Trim)
        dgvcoll.DataSource = dtColl

        ' ปรับรูปแบบ column
        dgvcoll.Columns("CollBalance").DefaultCellStyle.Format = "N2"
        dgvcoll.Columns(2).DefaultCellStyle.Format = "N2"

        'Dim dt5 As New DataTable
        'cSql = "Select case a.CollType when 'C' then 'ห้องชุด' when 'L' then 'ที่ดิน' end category,a.CollNo,a.CollBalance
        ',case c.CollLevel  when '1' then 'หลักประกันหลัก' when '2' then 'หลักประกันรอง' else ''end type 
        ',case JurisType when 'M' then 'จำนอง' when 'S' then 'จำนองเพิ่ม' end JType 

        'from View_AppCollateral a inner join pAppCollateral c 
        'on a.AppID =c.AppID and a.CollNo = c.CollNo
        'LEFT JOIN pAppJuPending p on a.ConID = p.ConID and a.CollNo = p.CollNo
        'where a.ConID='" & TxtConid.Text.Trim & "' order by a.CollNo"
        'dt5 = modCommon.GetExecuteDataTable1(cSql)
        'dgvcoll.DataSource = dt5
        'dt5.Dispose()




        'dgvcoll.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        'dgvcoll.Columns(0).HeaderText = "รหัส"
        'dgvcoll.Columns(1).HeaderText = "ชื่อ / รายละเอียด"


        'cSql = "select  CollNo"
        'cSql &= " from View_AppCollateral  where ConID='" & Trim(TxtConid.Text) & "' "
        'cSql &= " order by CollNo"
        'dt5 = modCommon.GetExecuteDataTable1(cSql)
        'Dim row As DataRow = dt5.NewRow()
        'row(0) = ""
        ''row(1) = ""
        'dt5.Rows.InsertAt(row, 0)
        'cboCollat.DataSource = dt5
        'cboCollat.ValueMember = "CollNo"
        'cboCollat.DisplayMember = "CollNo"
        'cboCollat.SelectedValue = statusN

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
    Private Sub showLawyer()
        Dim dt6 As New DataTable
        cSql = "select  LawID,LawName"
        cSql &= " from mLawyer "
        If cboLawDealer.SelectedIndex <> 0 Then
            cSql &= " where DealerID ='" & Trim(cboLawDealer.SelectedValue) & "' "
        End If

        cSql &= " order by LawID"
        dt6 = modCommon.GetExecuteDataTable1(cSql)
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

    Private Sub GetLegalDetail()
        Dim TmpDate As String = ""
        'cSql = " selsect *from mLegalFlow"
        cSql = "Select * from pLegalDetail where Conid = '" & Trim(TxtConid.Text) & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then

        End If
        dt2.Dispose()

    End Sub
    Private Sub showDetail()
        cSql = "select FSueTranDate,FSueCapitalSue,FSueLawName,FSueDate,FSueRecv,FSueCourtDate,FSueCourtTime,UndecidedCase,FSueDealerId,FSueCourtDetail "
        cSql &= ",FEviTranDate,FEviHearingDate,FEviSeq,FJudTranDate,FJudDate,DecidedCase,FJudgment,FExecutionDate,Fwritofexecution,FfinalJudgment,AmountRefund"
        cSql &= ",Interestrate,Principle,FDecidedCase,ProcessedDate,CourtIssued"
        'cSql &= ",JudgementDate,ComproDate,VerdictCost,LawyerFee,CostsOfAction,PaymentDate,DefaultDate,PayBeforeContract"
        cSql &= " from pLegalDetail"
        cSql &= " Where ConID='" & TxtConid.Text & "' "
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            'TxtConid.Text = ""

            cboLawDealer.SelectedValue = chkDBNull(dtl.Rows(0).Item("FSueDealerId"))
            If chkDBNull(dtl.Rows(0).Item("FSueTranDate")) <> "" Then
                dtpSDate.Checked = True
                dtpSDate.Value = ShowDateCysth(dtl.Rows(0).Item("FSueTranDate"))
            Else
                ClsDTP(dtpSDate)
            End If
            txtCapitalSue.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("FSueCapitalSue")))
            txtCharge.Text = chkDBNull(dtl.Rows(0).Item("FSueRecv"))
            cboLaywer.Text = chkDBNull(dtl.Rows(0).Item("FSueLawName"))
            If chkDBNull(dtl.Rows(0).Item("FSueDate")) <> "" Then
                dtpSueDate.Checked = True
                dtpSueDate.Value = ShowDateCysth(dtl.Rows(0).Item("FSueDate"))
            Else
                ClsDTP(dtpSueDate)
            End If

            txtUndecidedCaseNo.Text = chkDBNull(dtl.Rows(0).Item("UndecidedCase"))
            txtCourt.Text = chkDBNull(dtl.Rows(0).Item("FSueCourtDetail"))
            If chkDBNull(dtl.Rows(0).Item("FSueCourtDate")) <> "" Then
                dtpAppmCourtDate.Checked = True
                dtpAppmCourtDate.Value = ShowDateCysth(dtl.Rows(0).Item("FSueCourtDate"))
            Else
                ClsDTP(dtpAppmCourtDate)
            End If
            txtAppmCourtTime.Text = chkDBNull(dtl.Rows(0).Item("FSueCourtTime"))
            If chkDBNull(dtl.Rows(0).Item("FJudTranDate")) <> "" Then
                dtpJudTran.Checked = True
                dtpJudTran.Value = ShowDateCysth(dtl.Rows(0).Item("FJudTranDate"))
            Else
                ClsDTP(dtpJudTran)
            End If
            If chkDBNull(dtl.Rows(0).Item("FJudDate")) <> "" Then
                dtpJudDate.Checked = True
                dtpJudDate.Value = ShowDateCysth(dtl.Rows(0).Item("FJudDate"))
            Else
                ClsDTP(dtpJudDate)
            End If

            txtDecidedCase.Text = chkDBNull(dtl.Rows(0).Item("DecidedCase"))
            txtJudgment.Text = chkDBNull(dtl.Rows(0).Item("FJudgment"))
            If chkDBNull(dtl.Rows(0).Item("FExecutionDate")) <> "" Then
                dtpExecutionDate.Checked = True
                dtpExecutionDate.Value = ShowDateCysth(dtl.Rows(0).Item("FExecutionDate"))
            Else
                ClsDTP(dtpExecutionDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("Fwritofexecution")) <> "" Then
                dtpwritofextDate.Checked = True
                dtpwritofextDate.Value = ShowDateCysth(dtl.Rows(0).Item("Fwritofexecution"))
            Else
                ClsDTP(dtpwritofextDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("FfinalJudgment")) <> "" Then
                dtpfinalJudgment.Checked = True
                dtpfinalJudgment.Value = ShowDateCysth(dtl.Rows(0).Item("FfinalJudgment"))
            Else
                ClsDTP(dtpfinalJudgment)
            End If
            txtAmountRefund.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("AmountRefund")))
            txtInterestrate.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("Interestrate")))
            txtPrinciple.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("Principle")))
            If dtpJudDate.Checked = True Then

            Else
                txtFDecidedCase.Text = chkDBNull(dtl.Rows(0).Item("FDecidedCase"))
            End If
            txtProcessedDate.Text = chkDBNull(dtl.Rows(0).Item("ProcessedDate"))
            If chkDBNull(dtl.Rows(0).Item("CourtIssued")) <> "" Then
                dtpCourtIssued.Checked = True
                dtpCourtIssued.Value = ShowDateCysth(dtl.Rows(0).Item("CourtIssued"))
            Else
                ClsDTP(dtpCourtIssued)
            End If

            'mskComproDate.Text = ShowDateTH(dtl.Rows(0).Item("ComproDate"))
            'txtVerdictCost.Text = ChkNumber(dtl.Rows(0).Item("VerdictCost")).ToString("#,##0.00")
            'txtLawyerFee.Text = ChkNumber(dtl.Rows(0).Item("LawyerFee")).ToString("#,##0.00")
            'txtCostsOfAction.Text = ChkNumber(dtl.Rows(0).Item("CostsOfAction")).ToString("#,##0.00")
            'mskPaymentDate.Text = ShowDateTH(dtl.Rows(0).Item("PaymentDate"))
            'mskDefaultDate.Text = ShowDateTH(dtl.Rows(0).Item("DefaultDate"))
            'txtPayBeforeContract.Text = ChkNumber(dtl.Rows(0).Item("PayBeforeContract")).ToString("#,##0.00")


        End If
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
    Private Sub RefreshListView()
        Dim TmpDate As String = ""
        Dim PTotal As Double = 0
        Dim SumOut As Double = 0
        Dim SumVat As Double = 0
        Dim pLeft As Double = 0
        cSql = " SELECT ConID,convert(varchar(20),dateadd(year,+543,convert(varchar(20),ConPayDate)),103) as LastPayDate ,ConBalance"
        cSql &= " ,isnull(Cust_Name,'') + ' ' + isnull(Cust_LastName,'') as Custname ,ConStatus,substatus"
        cSql &= " ,ConAmount,LoanMonth,PeriodAmount,OutstandingBalance,InterestRate,AccruedInterest,PeriodCost,OverdueDays,DefaultInterest"
        cSql &= " FROM plegalContract LEFT OUTER JOIN View_Customer ON plegalContract.conCIFNo = View_Customer.Cust_Code"
        cSql &= " where ConStatus in ('L','P','F','O') and plegalContract.ConID ='" & Trim(TxtConid.Text) & "' "

        dt1 = modCommon.GetExecuteDataTable1(cSql)

        If dt1.Rows.Count > 0 Then

            Dim dr As DataRow = dt1.Rows(0)

            'ชื่อลูกค้า
            TxtLease.Text = chkDBNull(dr("CustName"))

            'ยอดเงินต้นคงเหลือ (ตามฐานข้อมูล)
            txtLoanBalance.Text = ShowNumber(dr("ConBalance"))

            'วันที่ชำระล่าสุด
            TxtLastPay.Text = chkDBNull(dr("LastPayDate"))

            'คำนวณยอดงวดค้าง (PeriodAmount × PeriodCost)
            Dim periodAmt As Double = ChkNumber(chkDBNull(dr("PeriodAmount")))
            Dim periodCost As Double = ChkNumber(chkDBNull(dr("PeriodCost")))
            SumVat = periodAmt * periodCost

            TxtLeft.Text = periodCost.ToString()
            txtLoanBalance.Text = SumVat.ToString("#,##0.00")  ' << ถ้าต้องการ TextBox นี้

            'ยอดรวมเงินต้นค้าง + ดอกเบี้ยค้าง
            Dim sumOutstanding As Double =
            ChkNumber(chkDBNull(dr("AccruedInterest"))) +
            ChkNumber(chkDBNull(dr("OutstandingBalance")))

            TxtVats.Text = ShowNumber(sumOutstanding)

            'ดอกเบี้ยผิดนัด
            txtdefaultInterest.Text = ShowNumber(chkDBNull(dr("DefaultInterest")))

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

        Dim Department As String = ""

        'Department = cboLaywer.SelectedItem

        'If Trim(Department) = "" Then
        '    MsgBox("กรุณาเลือกหน่วยงานทนาย", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        Dim DateSelect As String = GetDateEng(dtpSDate.Value.ToString("yyyyMMdd", engDateFormat))
        Dim TmpSeq As Integer = 0
        Dim TmpData As String = ""
        If cboSteps.SelectedValue = "1" Then
            If dtpSDate.Checked = False Then
                MsgBox("กรุณากรอก วันที่ทำรายการส่งฟ้อง", MsgBoxStyle.Information)
                dtpSDate.Focus()
                Exit Sub
            End If


        ElseIf cboSteps.SelectedValue = "3" Then
            If dtpJudTran.Checked = False Then
                MsgBox("กรุณากรอก วันที่ทำรายการพิพากษา", MsgBoxStyle.Information)
                dtpJudTran.Focus()
                Exit Sub
            End If

        ElseIf cboSteps.SelectedValue = "20" Then
            If Trim(mskJudgmDate.Text.Replace("/", "")) <> "" Then
                If chk_Date(mskJudgmDate.Text) = 1 Then
                    MsgBox("กรุณาตรวจสอบ พิพากษาตามยอม อีกครั้ง", MsgBoxStyle.Information)
                    mskJudgmDate.Focus()
                    Exit Sub
                End If
            End If
            If Trim(mskComproDate.Text.Replace("/", "")) <> "" Then
                If chk_Date(mskComproDate.Text) = 1 Then
                    MsgBox("กรุณาตรวจสอบ วันที่ทำสัญญาประนีประนอมยอมความ อีกครั้ง", MsgBoxStyle.Information)
                    mskComproDate.Focus()
                    Exit Sub
                End If
            End If
            If Trim(mskPaymentDate.Text.Replace("/", "")) <> "" Then
                If chk_Date(mskPaymentDate.Text) = 1 Then
                    MsgBox("กรุณาตรวจสอบ วันที่เริ่มชำระ อีกครั้ง", MsgBoxStyle.Information)
                    mskPaymentDate.Focus()
                    Exit Sub
                End If
            End If
            If Trim(mskDefaultDate.Text.Replace("/", "")) <> "" Then
                If chk_Date(mskDefaultDate.Text) = 1 Then
                    MsgBox("กรุณาตรวจสอบ วันทีนัดสืบ อีกครั้ง", MsgBoxStyle.Information)
                    mskDefaultDate.Focus()
                    Exit Sub
                End If
            End If
        End If


        'If chk_Date(MskNoticeDate.Text) = 1 Then
        '    MsgBox("กรุณาตรวจสอบ วันที่จดทะเบียน อีกครั้ง", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        'cSql = "Select Max(NoteRef) as NoteRef  from pLegalNote WHERE ConId='" & Trim(TxtConid.Text) & "' " &
        '       "And Substring(NoteRef,1,6) = '" & Mid(DateSelect, 1, 6) & "' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    TmpData = IIf(IsDBNull(dt1.Rows(0).Item("NoteRef")), "", dt1.Rows(0).Item("NoteRef"))
        'Else
        '    TmpData = ""
        'End If
        'dt1.Dispose()
        'If TmpData = "" Then
        '    TmpSeq = 1
        'Else
        '    TmpSeq = Val(Mid(TmpData, 7, 4)) + 1
        'End If
        'TxtNoteRef.Text = Trim(Mid(DateSelect, 1, 6) & Format(TmpSeq, "000#"))
        'cSql = " select *from pLegalNote where ConID = '" & Trim(TxtConid.Text) & "' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    cSql = " update pLegalNote set"
        '    cSql &= " Status='" & Trim(statusN) & "' ,"
        '    cSql &= " NoteDate='" & Trim(DateSelect) & "' ,"
        '    cSql &= " NoteText='" & Trim(TxtNote.Text) & "' "
        '    cSql &= " WHERE ConID='" & Trim(TxtConid.Text) & "' and NoteRef='" & Trim(TxtNoteRef.Text) & "' "
        'Else
        '    cSql = "Insert into pLegalNote (ConID, NoteRef, Status, NoteDate, NoteText)  values ('" _
        '           & Trim(TxtConid.Text) & "','" _
        '           & TxtNoteRef.Text & "','" _
        '           & Trim(statusN) & "','" _
        '           & Trim(DateSelect) & "','" _
        '           & Trim(TxtNote.Text) & "') "
        'End If
        'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        statusType = cboType.SelectedValue
        savepLegalDetail()
        If FlagEdit = "NEW" Then
            'insert pLegalDetail แจ้งแต้ง แก้ไขหนี้ บอกเลิก mskdebt
            InsertNotis(TxtConid.Text.Trim, Trim(SaveDateDBEng(mskLetter.Text)),
                        Trim(SaveDateDBEng(mskdebt.Text)), Trim(SaveDateDBEng(MskNoticeDate.Text)))
        End If

        If FindId <> "ShowControl" Then
            cSql = "select * from  pLegalContract  where  ConID ='" & TxtConid.Text & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = " update pLegalContract set"
                cSql &= " SubStatus = '" & Trim(cboNextStatus.SelectedValue) & "',"
                cSql &= " Court='" & cboType.SelectedValue & "',"
                cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                cSql &= " WHERE ConID ='" & TxtConid.Text & "'" ' and AppID = '" & AppID & "'"
            End If
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)

        End If

        cSql = "select * from  pLegalControl  where  ConID ='" & TxtConid.Text & "' and Status ='" & Trim(cboNextStatus.SelectedValue) & "' "
        cSql &= " and Court='" & cboType.SelectedValue & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            If FlagEdit = "NEW" Then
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
            End If

        Else
            cSql = " update pLegalControl set"
            cSql &= " Status = '" & cboNextStatus.SelectedValue & "',"
            cSql &= " Court= '" & Trim(cboType.SelectedValue) & "',"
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
            cSql = "Insert into pLegalDetail (ConID,UndecidedCase,DecidedCase,ProcessedDate,Capital,AmountRefund,Interestrate,Principle,LgStatusDate,VLawType,FSueTranDate,FSueCapitalSue,FSueLawName,FSueDate,FSueRecv,FSueCourtDate,FSueCourtTime,FSueDealerId,FSueCourtDetail"
            cSql &= ",FJudTranDate,FJudDate,FJudgment,FExecutionDate,Fwritofexecution,FfinalJudgment,FDecidedCase"
            'cSql &= ",JudgementDate,ComproDate,VerdictCost,LawyerFee,CostsOfAction,PaymentDate,DefaultDate,PayBeforeContract"
            cSql &= ")"
            cSql &= "  values ("
            cSql &= "'" & Trim(TxtConid.Text) & "',"
            cSql &= "'" & Trim(txtUndecidedCaseNo.Text) & "',"
            cSql &= "'" & Trim(txtDecidedCase.Text) & "',"
            cSql &= "'" & (txtProcessedDate.Text) & "',"
            cSql &= "'" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
            cSql &= "'" & ChkNumber(Trim(txtAmountRefund.Text)) & "',"
            cSql &= "'" & ChkNumber(Trim(txtInterestrate.Text)) & "',"
            cSql &= "'" & ChkNumber(Trim(txtPrinciple.Text)) & "',"
            If dtpSDate.Checked = True Then
                cSql &= "'" & GetDateEng(dtpSDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(statusType) & "',"
            If dtpSDate.Checked = True Then
                cSql &= "'" & GetDateEng(dtpSDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
            cSql &= "'" & Trim(cboLaywer.Text) & "',"
            If dtpSueDate.Checked = True Then
                cSql &= "'" & GetDateEng(dtpSueDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(txtCharge.Text) & "',"
            If dtpAppmCourtDate.Checked = True Then
                cSql &= "'" & GetDateEng(dtpAppmCourtDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(txtAppmCourtTime.Text) & "',"
            cSql &= "'" & Trim(cboLawDealer.SelectedValue) & "',"
            cSql &= "'" & Trim(txtCourt.Text) & "',"
            If dtpJudTran.Checked = True Then
                cSql &= "'" & GetDateEng(dtpJudTran.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            If dtpJudDate.Checked = True Then
                cSql &= "'" & GetDateEng(dtpJudDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(txtJudgment.Text) & "',"
            If dtpExecutionDate.Checked = True Then
                cSql &= "'" & GetDateEng(dtpExecutionDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            If dtpwritofextDate.Checked = True Then
                cSql &= "'" & GetDateEng(dtpwritofextDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            If dtpfinalJudgment.Checked = True Then
                cSql &= "'" & GetDateEng(dtpfinalJudgment.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(txtFDecidedCase.Text) & "' "
            'cSql &= "'" & SaveDateDBEng(Trim(mskComproDate.Text)) & "',"
            'cSql &= "'" & ChkNumber(Trim(txtVerdictCost.Text)) & "',"
            'cSql &= "'" & ChkNumber(Trim(txtLawyerFee.Text)) & "',"
            'cSql &= "'" & ChkNumber(Trim(txtCostsOfAction.Text)) & "',"
            'cSql &= "'" & SaveDateDBEng(Trim(mskPaymentDate.Text)) & "',"
            'cSql &= "'" & SaveDateDBEng(Trim(mskDefaultDate.Text)) & "',"
            'cSql &= "'" & ChkNumber(Trim(txtPayBeforeContract.Text)) & "'"
            cSql &= ")"
        ElseIf dt1.Rows.Count > 0 Then
            cSql = "Update  pLegalDetail set "
            If dtpSDate.Checked = True Then
                cSql &= "LgStatusDate='" & GetDateEng(dtpSDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "LgStatusDate='',"
            End If
            cSql &= "ProcessedDate='" & Trim(txtProcessedDate.Text) & "',"
            cSql &= "Capital='" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
            cSql &= "AmountRefund='" & ChkNumber(Trim(txtAmountRefund.Text)) & "',"
            cSql &= "Interestrate='" & ChkNumber(Trim(txtInterestrate.Text)) & "',"
            cSql &= "Principle='" & ChkNumber(Trim(txtPrinciple.Text)) & "',"
            If dtpSDate.Checked = True Then
                cSql &= "FSueTranDate='" & GetDateEng(dtpSDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "FSueTranDate='',"
            End If
            cSql &= "FSueCapitalSue='" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
            cSql &= "FSueLawName='" & Trim(cboLaywer.Text) & "',"
            If dtpSueDate.Checked = True Then
                cSql &= "FSueDate='" & GetDateEng(dtpSueDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "FSueDate='',"
            End If
            cSql &= "FSueRecv='" & Trim(txtCharge.Text) & "',"
            If dtpAppmCourtDate.Checked = True Then
                cSql &= "FSueCourtDate='" & GetDateEng(dtpAppmCourtDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "FSueCourtDate='',"
            End If

            cSql &= "FSueCourtTime='" & Trim(txtAppmCourtTime.Text) & "',"
            cSql &= "UndecidedCase='" & Trim(txtUndecidedCaseNo.Text) & "',"
            cSql &= "FSueDealerId='" & Trim(cboLawDealer.SelectedValue) & "',"
            cSql &= "FSueCourtDetail='" & Trim(txtCourt.Text) & "',"

            If dtpJudTran.Checked = True Then
                cSql &= "FJudTranDate='" & GetDateEng(dtpJudTran.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "FJudTranDate='',"
            End If
            If dtpJudDate.Checked = True Then
                cSql &= "FJudDate='" & GetDateEng(dtpJudDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "FJudDate='',"
            End If
            cSql &= "DecidedCase='" & Trim(txtDecidedCase.Text) & "',"
            cSql &= "FJudgment='" & Trim(txtJudgment.Text) & "',"
            If dtpExecutionDate.Checked = True Then
                cSql &= "FExecutionDate='" & GetDateEng(dtpExecutionDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "FExecutionDate='',"
            End If
            If dtpwritofextDate.Checked = True Then
                cSql &= "Fwritofexecution='" & GetDateEng(dtpwritofextDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "Fwritofexecution='',"
            End If
            If dtpfinalJudgment.Checked = True Then
                cSql &= "FfinalJudgment='" & GetDateEng(dtpfinalJudgment.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "FfinalJudgment='',"
            End If
            If dtpCourtIssued.Checked = True Then
                cSql &= "CourtIssued='" & GetDateEng(dtpCourtIssued.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "CourtIssued='',"
            End If
            cSql &= "FDecidedCase='" & Trim(txtFDecidedCase.Text) & "' "
            'cSql &= "ComproDate='" & SaveDateDBEng(Trim(mskComproDate.Text)) & "',"
            'cSql &= "VerdictCost='" & ChkNumber(Trim(txtVerdictCost.Text)) & "',"
            'cSql &= "LawyerFee='" & ChkNumber(Trim(txtLawyerFee.Text)) & "',"
            'cSql &= "CostsOfAction='" & ChkNumber(Trim(txtCostsOfAction.Text)) & "',"
            'cSql &= "PaymentDate='" & SaveDateDBEng(Trim(mskPaymentDate.Text)) & "',"
            'cSql &= "DefaultDate='" & SaveDateDBEng(Trim(mskDefaultDate.Text)) & "',"
            'cSql &= "PayBeforeContract='" & ChkNumber(Trim(txtPayBeforeContract.Text)) & "'"
            cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"

        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

        If cErrMsg = "" Then

        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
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


    Private Sub MskCurDate_LostFocus(sender As Object, e As EventArgs)
        Dim DateSelect As String = ""  ' Date2YMD(MskCurDate.Text, "")
        Dim ShowDateTHB As String = (Mid(DateSelect, 1, 4)) - 543 & "-" & Mid(DateSelect, 5, 2) & "-" & Mid(DateSelect, 7, 2)
        Dim calDate As String = ""

        'calDate = DateAdd(DateInterval.Month, CDec(ChkNumber(TxtHold.Text)), CDate(ShowDateTHB)).ToString("yyyyMMdd")
        'MskNextDate.Text = Mid(calDate, 7, 2) & "/" & Mid(calDate, 5, 2) & "/" & (Mid(calDate, 1, 4)) + 543
    End Sub

    Private Sub lblShow_Click(sender As Object, e As EventArgs) Handles lblShow.Click
        Dim frm As New frmSearch
        frm.ShowDialog()
    End Sub

    Private Sub PanelM_Paint(sender As Object, e As PaintEventArgs) Handles PanelSue.Paint

    End Sub

    Private Sub cboNextStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboNextStatus.SelectedIndexChanged
        'If cboNextStatus.SelectedIndex > 0 Then
        '    If cboNextStatus.SelectedValue = "1" Then
        '        PanelSue.Enabled = True
        '        PanelAdjudge.Enabled = False
        '        Panelevident.Enabled = False
        '    ElseIf cboNextStatus.SelectedValue = "14" Then
        '        PanelSue.Enabled = False
        '        PanelAdjudge.Enabled = False
        '        Panelevident.Enabled = True
        '    ElseIf cboNextStatus.SelectedValue = "3" Then
        '        PanelSue.Enabled = False
        '        PanelAdjudge.Enabled = True
        '        Panelevident.Enabled = False
        '    End If
        'End If
        'If cboNextStatus.SelectedIndex > 0 Then
        '    If cboNextStatus.SelectedValue = "5" Then
        '        cboType.SelectedValue = "50"
        '    End If
        'End If
    End Sub

    Private Sub cboSteps_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSteps.SelectedIndexChanged
        If cboSteps.SelectedIndex > 0 Then
            If cboSteps.SelectedValue = "1" And statusN = "1" Then
                TabCourtofFirst.SelectedTab = TabSue
                PanelSue.Enabled = True
                PanelAdjudge.Enabled = False
                Panelevident.Enabled = False
                Panelcom.Enabled = False
            ElseIf cboSteps.SelectedValue = "14" And statusN = "14" Then
                TabCourtofFirst.SelectedTab = TabSue
                PanelSue.Enabled = False
                PanelAdjudge.Enabled = False
                Panelevident.Enabled = True
                Panelcom.Enabled = False
            ElseIf cboSteps.SelectedValue = "3" And statusN = "3" Then
                TabCourtofFirst.SelectedTab = TabAdjudge
                PanelSue.Enabled = False
                PanelAdjudge.Enabled = True
                Panelevident.Enabled = False
                Panelcom.Enabled = False
            ElseIf cboSteps.SelectedValue = "20" And statusN = "20" Then
                TabCourtofFirst.SelectedTab = TabCompounding
                PanelSue.Enabled = False
                PanelAdjudge.Enabled = True
                Panelevident.Enabled = False
                Panelcom.Enabled = True
                PanelAdjudge.Enabled = False
            End If
            showstepDetail()
        End If
    End Sub

    Private Sub btnExpense_Click(sender As Object, e As EventArgs) Handles btnExpense.Click
        Dim frm As New FrmExpenseDetail
        frm.txtconid.Text = TxtConid.Text
        frm.stepcourt = cboType.SelectedValue
        frm.stepstatus = cboSteps.SelectedValue
        frm.ShowDialog()
    End Sub

    Private Sub txtAmountRefund_LostFocus(sender As Object, e As EventArgs) Handles txtAmountRefund.LostFocus, txtInterestrate.LostFocus, txtPrinciple.LostFocus
        txtAmountRefund.Text = ShowNumber(txtAmountRefund.Text)
        txtInterestrate.Text = ShowNumber(txtInterestrate.Text)
        txtPrinciple.Text = ShowNumber(txtPrinciple.Text)
    End Sub

    Private Sub btnUploadfile_Click(sender As Object, e As EventArgs) Handles btnUploadfile.Click
        If FrmUploadFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmUploadFile.constatus = statusN
            FrmUploadFile.conid = TxtConid.Text
            FrmUploadFile.concourt = statusType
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

    Private Sub txtCapitalSue_LostFocus(sender As Object, e As EventArgs) Handles txtCapitalSue.LostFocus
        txtCapitalSue.Text = ShowNumber(txtCapitalSue.Text)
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

    Private Sub dtpSDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSDate.ValueChanged
        DatePickerYear(dtpSDate)
    End Sub
    Private Sub dtpSDate_MouseDown(sender As Object, e As EventArgs) Handles dtpSDate.MouseDown
        If dtpSDate.Checked = False Then ClsDTP(dtpSDate)
    End Sub

    Private Sub dtpSueDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSueDate.ValueChanged
        DatePickerYear(dtpSueDate)
    End Sub
    Private Sub dtpSueDate_MouseDown(sender As Object, e As EventArgs) Handles dtpSueDate.MouseDown
        If dtpSueDate.Checked = False Then ClsDTP(dtpSueDate)
    End Sub

    Private Sub dtpAppmCourtDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpAppmCourtDate.ValueChanged
        DatePickerYear(dtpAppmCourtDate)
    End Sub
    Private Sub dtpAppmCourtDate_MouseDown(sender As Object, e As EventArgs) Handles dtpAppmCourtDate.MouseDown
        If dtpAppmCourtDate.Checked = False Then ClsDTP(dtpAppmCourtDate)
    End Sub

    Private Sub dtpJudDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpJudDate.ValueChanged
        DatePickerYear(dtpJudDate)
        If dtpJudDate.Checked = True Then
            txtFDecidedCase.Text = dtpJudDate.Value.AddDays(+30).Date
            If Mid(txtFDecidedCase.Text, 7, 4) > "2500" Then

            Else
                txtFDecidedCase.Text = Mid(txtFDecidedCase.Text, 1, 6) & "/" & GetYear2(Int(Mid(txtFDecidedCase.Text, 7, 4)) + 543)
            End If

        End If
    End Sub
    Private Sub dtpJudDate_MouseDown(sender As Object, e As EventArgs) Handles dtpJudDate.MouseDown
        If dtpJudDate.Checked = False Then ClsDTP(dtpJudDate)
    End Sub

    Private Sub dtpExecutionDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpExecutionDate.ValueChanged
        DatePickerYear(dtpExecutionDate)
    End Sub
    Private Sub dtpExecutionDate_MouseDown(sender As Object, e As EventArgs) Handles dtpExecutionDate.MouseDown
        If dtpExecutionDate.Checked = False Then ClsDTP(dtpExecutionDate)
    End Sub

    Private Sub dtpwritofextDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpwritofextDate.ValueChanged
        DatePickerYear(dtpwritofextDate)
    End Sub
    Private Sub dtpwritofextDate_MouseDown(sender As Object, e As EventArgs) Handles dtpwritofextDate.MouseDown
        If dtpwritofextDate.Checked = False Then ClsDTP(dtpwritofextDate)
    End Sub
    Private Sub dtpCourtIssued_ValueChanged(sender As Object, e As EventArgs) Handles dtpCourtIssued.ValueChanged
        DatePickerYear(dtpCourtIssued)
    End Sub
    Private Sub dtpCourtIssued_MouseDown(sender As Object, e As EventArgs) Handles dtpCourtIssued.MouseDown
        If dtpCourtIssued.Checked = False Then ClsDTP(dtpCourtIssued)
    End Sub

    Private Sub cboLawDealer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboLawDealer.SelectedIndexChanged
        If cboLawDealer.Text <> "" Then
            showLawyer()
        End If
    End Sub

    Private Sub dtpJudTran_ValueChanged(sender As Object, e As EventArgs) Handles dtpJudTran.ValueChanged
        DatePickerYear(dtpJudTran)
    End Sub
    Private Sub dtpJudTran_MouseDown(sender As Object, e As EventArgs) Handles dtpJudTran.MouseDown
        If dtpJudTran.Checked = False Then ClsDTP(dtpJudTran)
    End Sub

    Private Sub dtpfinalJudgment_ValueChanged(sender As Object, e As EventArgs) Handles dtpfinalJudgment.ValueChanged
        DatePickerYear(dtpfinalJudgment)
    End Sub
    Private Sub dtpfinalJudgment_MouseDown(sender As Object, e As EventArgs) Handles dtpfinalJudgment.MouseDown
        If dtpfinalJudgment.Checked = False Then ClsDTP(dtpfinalJudgment)
    End Sub

    Private Sub btnFlowDetail_Click(sender As Object, e As EventArgs) Handles btnFlowDetail.Click
        Dim frm As New FrmFlowDetail
        frm.ConID = TxtConid.Text
        frm.statusN = cboSteps.SelectedValue
        frm.ShowDialog()
    End Sub

    Private Sub cboType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged
        If cboType.SelectedIndex > 0 Then
            statusType = cboType.SelectedValue
            showsteps()
        End If

    End Sub


    Private Sub txtPrinciple_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPrinciple.KeyPress, txtInterestrate.KeyPress, txtAmountRefund.KeyPress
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

    Private Sub txtAmountRefund_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPrinciple.KeyDown, txtInterestrate.KeyDown, txtAmountRefund.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub
End Class