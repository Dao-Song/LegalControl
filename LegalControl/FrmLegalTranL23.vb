Public Class FrmLegalTranL23

    Public tc As TabControl
    Public ts As Integer
    Public statusP As String
    Public statusN As String
    Public statusType As String
    Public TranDetai As String
    Public statusDetai As String
    Public AppID As String
    Public dtl As New DataTable
    Public Contype As String = ""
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

    Private Sub FrmLegalTranLHold_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        ChkDatepicker()
        showstatus()
        showResult()
        RefreshListView()
        showCollat()
        showLawyer()
        showLawDealer()
        showDetail()
        showHeadDetail()
        showType()
        showsteps()
        GetLegalDetail()

        If txtCapitalSue.Text = "" Then
            CalCapitalSue()
        End If
        If statusType = "20" Then
            cboType.SelectedValue = "20"
        ElseIf statusType = "30" Then
            lblLawdate.Text = "วันที่" & cboSteps.Text
            TabPlainAppellate.Text = "ยื่นฎีกา"
            cboType.SelectedValue = "30"
        End If
        showstepDetail()
        If LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์" Then
            If cboSteps.SelectedValue <> "3" Then
                TabPlainAppellate.Text = cboSteps.Text '"ยื่นอุทธรณ์"
                lblLawdate.Text = "วันที่" & cboSteps.Text
            End If
            lblLawdate.Text = "วันที่" & cboSteps.Text
            ShowLawType()
        Else
            If cboSteps.SelectedValue <> "3" Then
                TabPlainAppellate.Text = cboSteps.Text '"ยื่นฎีกา"
                lblLawdate.Text = "วันที่" & cboSteps.Text
            End If
            lblLawdate.Text = "วันที่" & cboSteps.Text
            TabPlainAppellate.Text = "ยื่นฎีกา"
            ShowLawType()
        End If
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
        ForceDataGridViewFont(Me.dgvLaw, New Font(pfTH.Families(0), 14, FontStyle.Bold))
        ForceDataGridViewFont(Me.dgvcoll, New Font(pfTH.Families(0), 14, FontStyle.Bold))


        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.btnOpen.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnUploadfile.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExpense.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)


        Me.TabControlCourt.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.PanelSue.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.PanelJudgment.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtJudgment.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.dgvLaw.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvLaw.ColumnHeadersHeight = 26
        Me.dgvLaw.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvLaw.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvLaw.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvLaw.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvLaw.RowTemplate.Height = 26

        Me.dgvcoll.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)

    End Sub
    Private Sub ChkDatepicker()
        ClsDTP(dtpSDate)
        ClsDTP(dtpAppCourtDate)
        ClsDTP(dtpDateAppeal)
        ClsDTP(dtpJudTran)
        ClsDTP(dtpJudDate)
        ClsDTP(dtpfinalJudgment)
        ClsDTP(dtpExecutionDate)
        ClsDTP(dtpwritofextDate)


        DatePickerYear(dtpSDate)
        DatePickerYear(dtpAppCourtDate)
        DatePickerYear(dtpDateAppeal)
        DatePickerYear(dtpJudTran)
        DatePickerYear(dtpJudDate)
        DatePickerYear(dtpfinalJudgment)
        DatePickerYear(dtpExecutionDate)
        DatePickerYear(dtpwritofextDate)
    End Sub

    Private Sub showType()
        If LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์" Then
            cSql = "select  LgTypeID,LgTypeName"
            cSql &= " from mLegalType WHERE LgTypeID not in ('10') order by abs(LgTypeID) asc"
        Else
            cSql = "select  LgTypeID,LgTypeName"
            cSql &= " from mLegalType WHERE LgTypeID not in ('10','20') order by abs(LgTypeID) asc"
        End If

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

    Private Sub GetLegalDetail()
        Dim TmpDate As String = ""
        'cSql = " selsect *from mLegalFlow"
        cSql = "Select * from pLegalDetail where Conid = '" & Trim(TxtConid.Text) & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            txtUndecidedCaseNo.Text = chkDBNull(dt2.Rows(0).Item("UndecidedCase"))
            txtDecidedCase.Text = chkDBNull(dt2.Rows(0).Item("DecidedCase"))
            txtProcessedDate.Text = chkDBNull(dt2.Rows(0).Item("ProcessedDate"))
        End If
        dt2.Dispose()

    End Sub
    Private Sub showDetail()
        If LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์" Then
            cSql = "select "
            cSql &= "AppJudTranDate,AppJudDate,DecidedCase,AppJudgment,AppExecutionDate
                    ,Appwritofexecution,AppfinalJudgment,AmountRefund"
            cSql &= " ,Interestrate,Principle"
            cSql &= " from pLegalDetail"
            cSql &= " Where ConID='" & TxtConid.Text & "' "
            dtl = modCommon.GetExecuteDataTable1(cSql)
            If dtl.Rows.Count > 0 Then
                'TxtConid.Text = ""
                'cboLawDealer.SelectedValue = dtl.Rows(0).Item("AppSueDealerId")
                'If chkDBNull(dtl.Rows(0).Item("AppSueTranDate")) <> "" Then
                '    dtpSDate.Value = ShowDateCysth(dtl.Rows(0).Item("AppSueTranDate"))
                'Else
                '    ClsDTP(dtpSDate)
                'End If
                'txtCapitalSue.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("AppCapitalSue")))
                'txtPlaint.Text = chkDBNull(dtl.Rows(0).Item("AppSueRecv"))
                'cboLaywer.Text = chkDBNull(dtl.Rows(0).Item("AppSueLawName"))
                'If chkDBNull(dtl.Rows(0).Item("AppSueDate")) <> "" Then
                '    dtpDateAppeal.Value = ShowDateCysth(dtl.Rows(0).Item("AppSueDate"))
                'Else
                '    ClsDTP(dtpDateAppeal)
                'End If
                'txtUndecidedCaseNo.Text = chkDBNull(dtl.Rows(0).Item("AppUndecidedCaseNo"))
                'txtCourt.Text = chkDBNull(dtl.Rows(0).Item("AppSueCourtDetail"))
                'If chkDBNull(dtl.Rows(0).Item("AppSueCourtDate")) <> "" Then
                '    dtpAppCourtDate.Value = ShowDateCysth(dtl.Rows(0).Item("AppSueCourtDate"))
                'Else
                '    ClsDTP(dtpAppCourtDate)
                'End If

                'txtAppmCourtTime.Text = chkDBNull(dtl.Rows(0).Item("AppSueCourtTime"))
                If chkDBNull(dtl.Rows(0).Item("AppJudTranDate")) <> "" Then
                    dtpJudTran.Checked = True
                    dtpJudTran.Text = ShowDateCysth(dtl.Rows(0).Item("AppJudTranDate"))
                Else
                    ClsDTP(dtpJudTran)
                End If
                If chkDBNull(dtl.Rows(0).Item("AppJudDate")) <> "" Then
                    dtpJudDate.Checked = True
                    dtpJudDate.Value = ShowDateCysth(chkDBNull(dtl.Rows(0).Item("AppJudDate")))
                Else
                    ClsDTP(dtpJudTran)
                End If
                txtDecidedCase.Text = chkDBNull(dtl.Rows(0).Item("DecidedCase"))
                txtJudgment.Text = chkDBNull(dtl.Rows(0).Item("AppJudgment"))
                If chkDBNull(dtl.Rows(0).Item("AppExecutionDate")) <> "" Then
                    dtpExecutionDate.Checked = True
                    dtpExecutionDate.Value = ShowDateCysth(dtl.Rows(0).Item("AppExecutionDate"))
                Else
                    ClsDTP(dtpExecutionDate)
                End If
                If chkDBNull(dtl.Rows(0).Item("Appwritofexecution")) <> "" Then
                    dtpwritofextDate.Checked = True
                    dtpwritofextDate.Value = ShowDateCysth(dtl.Rows(0).Item("Appwritofexecution"))
                Else
                    ClsDTP(dtpwritofextDate)
                End If
                If chkDBNull(dtl.Rows(0).Item("AppfinalJudgment")) <> "" Then
                    dtpfinalJudgment.Checked = True
                    dtpfinalJudgment.Value = ShowDateCysth(dtl.Rows(0).Item("AppfinalJudgment"))
                Else
                    ClsDTP(dtpfinalJudgment)
                End If
                txtAmountRefund.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("AmountRefund")))

                txtInterestrate.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("Interestrate")))
                txtPrinciple.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("Principle")))
            End If
        Else
            cSql = "select SupSueTranDate,SupCapitalSue,SupSueLawName,SupSueDate,SupSueRecv,SupSueCourtDate
                    ,SupSueCourtTime,SupSueDealerId,SupSueCourtDetail "
            cSql &= ",SupJudTranDate,SupJudDate,DecidedCase,SupJudgment,SupExecutionDate
                    ,Supwritofexecution,SupfinalJudgment,AmountRefund"
            cSql &= " ,Interestrate,Principle"
            cSql &= " from pLegalDetail"
            cSql &= " Where ConID='" & TxtConid.Text & "' "
            dtl = modCommon.GetExecuteDataTable1(cSql)
            If dtl.Rows.Count > 0 Then
                'TxtConid.Text = ""
                cboLawDealer.SelectedValue = chkDBNull(dtl.Rows(0).Item("SupSueDealerId"))
                If chkDBNull(dtl.Rows(0).Item("SupSueTranDate")) <> "" Then
                    dtpSDate.Checked = True
                    dtpSDate.Value = ShowDateCysth(dtl.Rows(0).Item("SupSueTranDate"))
                Else
                    ClsDTP(dtpSDate)
                End If
                txtCapitalSue.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("SupCapitalSue")))
                txtPlaint.Text = chkDBNull(dtl.Rows(0).Item("SupSueRecv"))
                cboLaywer.Text = chkDBNull(dtl.Rows(0).Item("SupSueLawName"))
                If chkDBNull(dtl.Rows(0).Item("SupSueTranDate")) <> "" Then
                    dtpDateAppeal.Checked = True
                    dtpDateAppeal.Value = ShowDateCysth(dtl.Rows(0).Item("SupSueDate"))
                Else
                    ClsDTP(dtpDateAppeal)
                End If
                txtCourt.Text = chkDBNull(dtl.Rows(0).Item("SupSueCourtDetail"))
                If chkDBNull(dtl.Rows(0).Item("SupSueCourtDate")) <> "" Then
                    dtpAppCourtDate.Checked = True
                    dtpAppCourtDate.Value = ShowDateCysth(dtl.Rows(0).Item("SupSueCourtDate"))
                Else
                    ClsDTP(dtpAppCourtDate)
                End If
                txtAppmCourtTime.Text = chkDBNull(dtl.Rows(0).Item("SupSueCourtTime"))
                If chkDBNull(dtl.Rows(0).Item("SupJudTranDate")) <> "" Then
                    dtpJudTran.Checked = True
                    dtpJudTran.Value = ShowDateCysth(dtl.Rows(0).Item("SupJudTranDate"))
                Else
                    ClsDTP(dtpJudTran)
                End If

                If chkDBNull(dtl.Rows(0).Item("SupJudDate")) <> "" Then
                    dtpJudDate.Checked = True
                    dtpJudDate.Value = ShowDateCysth(dtl.Rows(0).Item("SupJudDate"))
                Else

                End If
                txtDecidedCase.Text = chkDBNull(dtl.Rows(0).Item("DecidedCase"))
                txtJudgment.Text = chkDBNull(dtl.Rows(0).Item("SupJudgment"))
                If chkDBNull(dtl.Rows(0).Item("SupExecutionDate")) <> "" Then
                    dtpExecutionDate.Checked = True
                    dtpExecutionDate.Value = ShowDateCysth(dtl.Rows(0).Item("SupExecutionDate"))
                Else
                    ClsDTP(dtpExecutionDate)
                End If

                If chkDBNull(dtl.Rows(0).Item("Supwritofexecution")) <> "" Then
                    dtpwritofextDate.Checked = True
                    dtpwritofextDate.Value = ShowDateCysth(dtl.Rows(0).Item("Supwritofexecution"))
                Else
                    ClsDTP(dtpwritofextDate)
                End If

                If chkDBNull(dtl.Rows(0).Item("SupfinalJudgment")) <> "" Then
                    dtpfinalJudgment.Checked = True
                    dtpfinalJudgment.Text = ShowDateCysth(dtl.Rows(0).Item("SupfinalJudgment"))
                Else
                    ClsDTP(dtpfinalJudgment)
                End If

                txtAmountRefund.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("AmountRefund")))

                txtInterestrate.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("Interestrate")))
                txtPrinciple.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("Principle")))
            End If
        End If

    End Sub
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
    Private Sub showHeadDetail()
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
        CalCapitalSue()
        CheckNextStatus()



    End Sub

    Private Sub CheckNextStatus()
        'If Trim(TxtMan3.Text) = "K" Then
        '    '    TxtNextStatus.Text = "ติดตามส่วนขาดจำหน่ายรถยึด"
        '    'ElseIf Trim(TxtMan3.Text) = "L" Then
        '    '    TxtNextStatus.Text = "จำหน่ายรถยึด"
        '    'ElseIf Trim(TxtMan3.Text) = "V" Then
        '    '    TxtNextStatus.Text = "ส่งทนาย"
        '    'ElseIf Trim(TxtMan3.Text) = "M" Then
        '    '    TxtNextStatus.Text = "รับฟ้อง"
        '    'ElseIf Trim(TxtMan3.Text) = "N" Then
        '    '    TxtNextStatus.Text = "รับผลคดี"
        '    'ElseIf Trim(TxtMan3.Text) = "O" Then
        '    '    TxtNextStatus.Text = "พิพากษา"
        '    'ElseIf Trim(TxtMan3.Text) = "P" Then
        '    '    TxtNextStatus.Text = "สืบทรัพย์/สืบไม่มีทรัพย์"
        '    'ElseIf Trim(TxtMan3.Text) = "Q" Then
        '    '    TxtNextStatus.Text = "ตั้งเรื่องยึดอายัด"
        '    'ElseIf Trim(TxtMan3.Text) = "R" Then
        '    '    TxtNextStatus.Text = "ยึดทรัพย์/อายัด"
        '    'ElseIf Trim(TxtMan3.Text) = "S" Or Trim(TxtMan3.Text) = "T" Then
        '    '    TxtNextStatus.Text = "ยึดทรัพย์/อายัด"
        '    'ElseIf Trim(TxtMan3.Text) = "W" Then
        '    '    TxtNextStatus.Text = "สืบไม่มีทรัพย์"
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

        'If statusType = "20" Then

        'ElseIf statusType = "30" Then

        'End If
        If cboSteps.SelectedValue = "1" Then
            'If dtpSDate.Checked = False Then
            '    MsgBox("กรุณากรอก วันทีทำรายการส่งฟ้อง", MsgBoxStyle.Information)
            '    dtpSDate.Focus()
            '    Exit Sub
            'End If

        ElseIf cboSteps.SelectedValue = "3" Then
            If dtpJudTran.Checked = False Then
                MsgBox("กรุณากรอก วันทีทำรายการพิพากษา", MsgBoxStyle.Information)
                dtpJudTran.Focus()
                Exit Sub
            End If
        End If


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
                cSql &= " WHERE ConID ='" & TxtConid.Text & "'"
            End If
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        End If


        cSql = "select * from  pLegalControl  where  ConID ='" & TxtConid.Text & "' and Status ='" & Trim(cboNextStatus.SelectedValue) & "' "
        cSql &= " and Court='" & cboType.SelectedValue & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            If FlagEdit = "NEW" Then
                cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,StepResults,Remarks,Guarantee,CurrentRespon, Assignment,CreateUser,CreateDate)"
                cSql &= "  values ("
                cSql &= "'" & Trim(TxtConid.Text) & "',"
                cSql &= "'" & Trim(cboNextStatus.SelectedValue) & "',"
                If statusType = "20" Then
                    cSql &= "'" & Trim("20") & "',"
                ElseIf statusType = "30" Then
                    cSql &= "'" & Trim("30") & "',"
                Else
                    cSql &= "'" & Trim(statusType) & "',"
                End If
                cSql &= "'" & GenidControl(Trim(TxtConid.Text)) & "',"
                cSql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
                cSql &= "'" & Trim(cboSteps.SelectedValue) & "',"
                cSql &= "'" & Trim(cboNextStatus.SelectedValue) & "',"
                cSql &= "'" & Trim(cboResult.SelectedValue) & "',"
                cSql &= "'" & Trim(txtProcessedDate.Text) & "',"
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
            If statusType = "20" Then
                cSql &= " Court= '" & Trim("20") & "',"
            ElseIf statusType = "30" Then
                cSql &= " Court= '" & Trim("30") & "',"
            Else
                cSql &= "Court='" & Trim(statusType) & "',"
            End If
            'cSql &= " ConSeq='" & GenidControl(Trim(txtConID.Text)) & "',"
            cSql &= " StatusDate = '" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            cSql &= " PrevStatus = '" & Trim(cboSteps.SelectedValue) & "',"
            cSql &= " NextStatus = '" & Trim(cboNextStatus.SelectedValue) & "',"
            cSql &= " StepResults = '" & Trim(cboResult.SelectedValue) & "',"
            cSql &= " Remarks = '" & Trim(txtProcessedDate.Text) & "',"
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
        If LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์" Then
            cSql = "select * from  pLegalDetail  where  ConID ='" & TxtConid.Text & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                cSql = "Insert into pLegalDetail (ConID,LgStatusDate,VLawType,UndecidedCase"
                cSql &= ",AppJudTranDate,AppJudDate,DecidedCase,AppJudgment,AppExecutionDate,Appwritofexecution,AppfinalJudgment"
                cSql &= ")"
                cSql &= "  values ("
                cSql &= "'" & Trim(TxtConid.Text) & "',"
                cSql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
                cSql &= "'" & Trim(statusType) & "',"
                cSql &= "'" & Trim(txtUndecidedCaseNo.Text) & "',"
                If dtpJudTran.Checked = True Then
                    cSql &= "'" & GetDateEng(Trim(dtpJudTran.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "'',"
                End If
                If dtpJudDate.Checked = True Then
                    cSql &= "'" & GetDateEng(Trim(dtpJudDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "'',"
                End If
                cSql &= "'" & Trim(txtDecidedCase.Text) & "',"
                cSql &= "'" & Trim(txtJudgment.Text) & "',"
                If dtpExecutionDate.Checked = True Then
                    cSql &= "'" & GetDateEng(Trim(dtpExecutionDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "'',"
                End If
                If dtpwritofextDate.Checked = True Then
                    cSql &= "'" & GetDateEng(Trim(dtpwritofextDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "'',"
                End If
                If dtpfinalJudgment.Checked = True Then
                    cSql &= "'" & GetDateEng(Trim(dtpfinalJudgment.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
                Else
                    cSql &= "''"
                End If
                cSql &= ")"
            ElseIf dt1.Rows.Count > 0 Then
                cSql = "Update  pLegalDetail set "
                cSql &= "LgStatusDate='" & Trim(Now.ToString("yyyyMMdd", engDateFormat)) & "',"
                cSql &= "Capital='" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
                cSql &= "AmountRefund='" & ChkNumber(Trim(txtAmountRefund.Text)) & "',"
                cSql &= "Interestrate='" & ChkNumber(Trim(txtInterestrate.Text)) & "',"
                cSql &= "Principle='" & ChkNumber(Trim(txtPrinciple.Text)) & "',"
                If dtpJudTran.Checked = True Then
                    cSql &= "AppJudTranDate='" & GetDateEng(Trim(dtpJudTran.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "AppJudTranDate='',"
                End If
                If dtpJudDate.Checked = True Then
                    cSql &= "AppJudDate='" & GetDateEng(Trim(dtpJudDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "AppJudDate='',"
                End If
                cSql &= "UndecidedCase='" & Trim(txtUndecidedCaseNo.Text) & "',"
                cSql &= "DecidedCase='" & Trim(txtDecidedCase.Text) & "',"
                cSql &= "AppJudgment='" & Trim(txtJudgment.Text) & "',"
                If dtpExecutionDate.Checked = True Then
                    cSql &= "AppExecutionDate='" & GetDateEng(Trim(dtpExecutionDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "AppExecutionDate='',"
                End If
                If dtpwritofextDate.Checked = True Then
                    cSql &= "Appwritofexecution='" & GetDateEng(Trim(dtpwritofextDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "Appwritofexecution='',"
                End If
                If dtpwritofextDate.Checked = True Then
                    cSql &= "AppfinalJudgment='" & GetDateEng(Trim(dtpfinalJudgment.Value.ToString("yyyyMMdd", engDateFormat))) & "' "
                Else
                    cSql &= "AppfinalJudgment='' "
                End If
                cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"
            End If
        Else
            cSql = "select * from  pLegalDetail  where  ConID ='" & TxtConid.Text & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                cSql = "Insert into pLegalDetail (ConID,LgStatusDate,VLawType"
                cSql &= ",SupJudTranDate,SupJudDate,DecidedCase,SupJudgment,SupExecutionDate,Supwritofexecution,SupfinalJudgment"
                cSql &= ")"
                cSql &= "  values ("
                cSql &= "'" & Trim(TxtConid.Text) & "',"
                cSql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
                cSql &= "'" & Trim(statusType) & "',"
                If dtpJudTran.Checked = True Then
                    cSql &= "'" & GetDateEng(Trim(dtpJudTran.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "'',"
                End If
                If dtpJudDate.Checked = True Then
                    cSql &= "'" & GetDateEng(Trim(dtpJudDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "'',"
                End If
                cSql &= "'" & Trim(txtDecidedCase.Text) & "',"
                cSql &= "'" & Trim(txtJudgment.Text) & "',"
                If dtpExecutionDate.Checked = True Then
                    cSql &= "'" & GetDateEng(Trim(dtpExecutionDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "'',"
                End If
                If dtpwritofextDate.Checked = True Then
                    cSql &= "'" & GetDateEng(Trim(dtpwritofextDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "'',"
                End If
                If dtpfinalJudgment.Checked = True Then
                    cSql &= "'" & GetDateEng(Trim(dtpfinalJudgment.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
                Else
                    cSql &= "''"
                End If
                cSql &= ")"
            ElseIf dt1.Rows.Count > 0 Then
                cSql = "Update  pLegalDetail set "
                cSql &= "LgStatusDate='" & Trim(Now.ToString("yyyyMMdd", engDateFormat)) & "',"
                cSql &= "Capital='" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
                cSql &= "AmountRefund='" & ChkNumber(Trim(txtAmountRefund.Text)) & "',"
                cSql &= "Interestrate='" & ChkNumber(Trim(txtInterestrate.Text)) & "',"
                cSql &= "Principle='" & ChkNumber(Trim(txtPrinciple.Text)) & "',"
                If dtpJudTran.Checked = True Then
                    cSql &= "SupJudTranDate='" & GetDateEng(Trim(dtpJudTran.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "SupJudTranDate='',"
                End If
                If dtpJudDate.Checked = True Then
                    cSql &= "SupJudDate='" & GetDateEng(Trim(dtpJudDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "SupJudDate='',"
                End If
                cSql &= "UndecidedCase='" & Trim(txtUndecidedCaseNo.Text) & "',"
                cSql &= "DecidedCase='" & Trim(txtDecidedCase.Text) & "',"
                cSql &= "SupJudgment='" & Trim(txtJudgment.Text) & "',"
                If dtpExecutionDate.Checked = True Then
                    cSql &= "SupExecutionDate='" & GetDateEng(Trim(dtpExecutionDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "SupExecutionDate='',"
                End If
                If dtpwritofextDate.Checked = True Then
                    cSql &= "Supwritofexecution='" & GetDateEng(Trim(dtpwritofextDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "Supwritofexecution='',"
                End If
                If dtpwritofextDate.Checked = True Then
                    cSql &= "SupfinalJudgment='" & GetDateEng(Trim(dtpfinalJudgment.Value.ToString("yyyyMMdd", engDateFormat))) & "' "
                Else
                    cSql &= "SupfinalJudgment='' "
                End If
                cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"
            End If
        End If

        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

        If cErrMsg = "" Then
            'MsgBox("Save Data Complete ", MsgBoxStyle.Information)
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

    'Private Sub MskCurDate_GotFocus(sender As Object, e As EventArgs)
    '    MskCurDate.SelectionStart = 0
    'End Sub

    'Private Sub MskCurDate_Validated(sender As Object, e As EventArgs)
    '    If MskCurDate.Text <> "  /  /" Then
    '        If chk_Date(MskCurDate.Text) = 1 Then
    '            MskCurDate.Text = "  /  /"
    '            MskCurDate.Focus()
    '            MskCurDate.SelectionStart = 0
    '        End If
    '    End If
    'End Sub

    Private Sub MskNextDate_GotFocus(sender As Object, e As EventArgs)
        'MskNextDate.SelectionStart = 0
    End Sub

    Private Sub MskNextDate_Validated(sender As Object, e As EventArgs)
        'If MskNextDate.Text <> "  /  /" Then
        '    If chk_Date(MskNextDate.Text) = 1 Then
        '        MskNextDate.Text = "  /  /"
        '        MskNextDate.Focus()
        '        MskNextDate.SelectionStart = 0
        '    End If
        'End If
    End Sub
    Private Sub lblShow_Click(sender As Object, e As EventArgs) Handles lblShow.Click
        Dim frm As New frmSearch
        frm.ShowDialog()
    End Sub

    Private Sub cboSteps_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

    End Sub

    Private Sub cboSteps_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles cboSteps.SelectedIndexChanged
        If cboSteps.SelectedIndex > 0 Then
            If cboSteps.SelectedValue = "1" And statusN = "1" Then
                PanelSue.Enabled = True
                PanelJudgment.Enabled = False
                TabControlCourt.SelectedTab = TabPlainAppellate
            ElseIf cboSteps.SelectedValue = "3" And statusN = "3" Then
                PanelSue.Enabled = False
                'Paneldecide.Enabled = True
                PanelJudgment.Enabled = True
                TabControlCourt.SelectedTab = TabDecide
            End If
            showstepDetail()
        End If

    End Sub


    Private Sub CalCapitalSue()
        txtCapitalSue.Text = ShowNumber(ChkNumber(txtLoanBalance.Text) + ChkNumber(TxtVats.Text) + ChkNumber(txtdefaultInterest.Text))
    End Sub

    Private Sub cboNextStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboNextStatus.SelectedIndexChanged
        'If cboNextStatus.SelectedIndex > 0 Then
        '    If cboNextStatus.SelectedValue = "5" Then
        '        cboType.SelectedValue = "50"
        '    End If
        'End If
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

    Private Sub dtpSDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSDate.ValueChanged
        DatePickerYear(dtpSDate)
    End Sub
    Private Sub dtpSDate_MouseDown(sender As Object, e As EventArgs) Handles dtpSDate.MouseDown
        If dtpSDate.Checked = False Then ClsDTP(dtpSDate)
    End Sub

    Private Sub dtpDateAppeal_ValueChanged(sender As Object, e As EventArgs) Handles dtpDateAppeal.ValueChanged
        DatePickerYear(dtpDateAppeal)
    End Sub
    Private Sub dtpDateAppeal_MouseDown(sender As Object, e As EventArgs) Handles dtpDateAppeal.MouseDown
        If dtpDateAppeal.Checked = False Then ClsDTP(dtpDateAppeal)
    End Sub

    Private Sub dtpAppmCourtDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpAppCourtDate.ValueChanged
        DatePickerYear(dtpAppCourtDate)
    End Sub
    Private Sub dtpAppCourtDate_MouseDown(sender As Object, e As EventArgs) Handles dtpAppCourtDate.MouseDown
        If dtpAppCourtDate.Checked = False Then ClsDTP(dtpAppCourtDate)
    End Sub
    Private Sub ShowLawType()
        If LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์" Then
            cSql = "select  CONVERT(VARCHAR(10), DATEADD(yyyy,+543,TranDate), 103) as TranDate"
            cSql &= " ,CASE WHEN DateAppeal is Null or DateAppeal ='' THEN '' ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,DateAppeal), 103) END as DateAppeal"
            cSql &= " ,Plaint,CASE WHEN CourtDate is Null or CourtDate ='' THEN '' ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,CourtDate), 103) END as CourtDate"
            cSql &= " ,CourtTime,CapitalSue,LawID,DealerID,UndecidedCaseNo,CourtName,LawStep"
            cSql &= " from plegalLawsuit where LawType in ('A') and ConID='" & Trim(TxtConid.Text) & "' "

            cSql &= "order by TranDate DESC"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            dgvLaw.DataSource = dt1
        Else
            cSql = "select  CONVERT(VARCHAR(10), DATEADD(yyyy,+543,TranDate), 103) as TranDate"
            cSql &= " ,CASE WHEN DateAppeal is Null or DateAppeal ='' THEN '' ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,DateAppeal), 103) END as DateAppeal"
            cSql &= " ,Plaint,CASE WHEN CourtDate is Null or CourtDate ='' THEN '' ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,CourtDate), 103) END as CourtDate"
            cSql &= " ,CourtTime,CapitalSue,LawID,DealerID,UndecidedCaseNo,CourtName,LawStep"
            cSql &= " from plegalLawsuit where LawType in ('P') and ConID='" & Trim(TxtConid.Text) & "' "

            cSql &= "order by TranDate DESC"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            dgvLaw.DataSource = dt1
        End If
        modifyLaw()
    End Sub
    Sub modifyLaw()
        dgvLaw.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvLaw.Columns(0).HeaderText = "วันที่ทำรายการ"
        dgvLaw.Columns(0).Width = 120
        dgvLaw.Columns(0).Frozen = True
        If LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์" Then
            dgvLaw.Columns(1).HeaderText = "วันที่ยื่นอุทธรณ์"
            dgvLaw.Columns(1).Width = 120
        Else
            dgvLaw.Columns(1).HeaderText = "วันที่ยื่นฎีกา"
            dgvLaw.Columns(1).Width = 120

        End If
        dgvLaw.Columns(2).HeaderText = "ข้อหา"
        dgvLaw.Columns(2).Width = 150
        dgvLaw.Columns(3).HeaderText = "วันที่ศาลนัด"
        dgvLaw.Columns(3).Width = 120
        dgvLaw.Columns(4).HeaderText = "เวลา"
        dgvLaw.Columns(4).Width = 100
        dgvLaw.Columns(5).HeaderText = "ทุนทรัพย์ที่ฟ้อง"
        dgvLaw.Columns(5).Width = 120
        dgvLaw.Columns(5).Visible = False
        dgvLaw.Columns(6).HeaderText = "ทนายความรับผิดชอบ"
        dgvLaw.Columns(6).Width = 12
        dgvLaw.Columns(6).Visible = False
        dgvLaw.Columns(7).HeaderText = "สำนักงานทนายความ"
        dgvLaw.Columns(7).Width = 140
        dgvLaw.Columns(7).Visible = False
        dgvLaw.Columns(8).HeaderText = "หมายเลขคดีดำ"
        dgvLaw.Columns(8).Width = 120
        dgvLaw.Columns(8).Visible = False
        dgvLaw.Columns(9).HeaderText = "ศาล"
        dgvLaw.Columns(9).Width = 140
        dgvLaw.Columns(9).Visible = False
        dgvLaw.Columns(10).Visible = False
    End Sub
    Private Sub btnApplSave_Click(sender As Object, e As EventArgs) Handles btnApplSave.Click
        If dtpSDate.Checked = False Then
            MsgBox("กรุณากรอกวันที่ทำรายการ", MsgBoxStyle.Information)
            dtpSDate.Focus()
            Exit Sub
        End If
        Dim trandate As String = GetDateEng(dtpSDate.Value.ToString("yyyMMdd", engDateFormat))
        cSql = "select * from  plegalLawsuit  where  ConID ='" & TxtConid.Text & "' and TranDate='" & trandate & "'"
        cSql &= " and LawStep='" & cboSteps.SelectedValue & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "Insert into plegalLawsuit (ConID,TranDate,LawStep,CapitalSue,DealerID,LawID,Plaint,DateAppeal,UndecidedCaseNo,CourtName,CourtDate,CourtTime,LawType,CreateUser,CreateDate"
            cSql &= ")"
            cSql &= "  values ("
            cSql &= " '" & Trim(TxtConid.Text) & "',"
            cSql &= " '" & trandate & "',"
            cSql &= " '" & Trim(cboSteps.SelectedValue) & "',"
            cSql &= " '" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
            cSql &= " '" & Trim(cboLawDealer.SelectedValue) & "',"
            cSql &= " '" & Trim(cboLaywer.SelectedValue) & "',"
            cSql &= " '" & Trim(txtPlaint.Text) & "',"
            If dtpDateAppeal.Checked = True Then
                cSql &= "'" & GetDateEng(dtpDateAppeal.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(Trim(txtUndecidedCaseNo.Text)) & "',"
            cSql &= "'" & Trim(txtCourt.Text) & "',"
            If dtpAppCourtDate.Checked = True Then
                cSql &= "'" & GetDateEng(dtpAppCourtDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(txtAppmCourtTime.Text) & "',"
            If LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์" Then
                cSql &= "'A',"
            Else
                cSql &= "'P',"
            End If
            cSql &= " '" & Trim(cUserID) & "',"
            cSql &= " '" & Trim(GetSaveDate()) & "'"
            cSql &= ")"
        ElseIf dt1.Rows.Count > 0 Then
            If MessageBox.Show("คุณต้องการแก้ไขข้อมูลใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
                cSql = "Update  plegalLawsuit set "
                cSql &= " CapitalSue='" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
                cSql &= " DealerID='" & Trim(cboLawDealer.SelectedValue) & "',"
                cSql &= " LawID='" & Trim(cboLaywer.SelectedValue) & "',"
                cSql &= " Plaint='" & Trim(txtPlaint.Text) & "',"
                If dtpDateAppeal.Checked = True Then
                    cSql &= " DateAppeal='" & GetDateEng(dtpDateAppeal.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
                Else
                    cSql &= " DateAppeal='',"
                End If
                cSql &= " UndecidedCaseNo='" & Trim(txtUndecidedCaseNo.Text) & "',"
                cSql &= " CourtName='" & Trim(txtCourt.Text) & "',"
                If dtpAppCourtDate.Checked = True Then
                    cSql &= " CourtDate='" & GetDateEng(dtpAppCourtDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
                Else
                    cSql &= " CourtDate='',"
                End If
                cSql &= " CourtTime='" & Trim(txtAppmCourtTime.Text) & "',"
                If LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์" Then
                    cSql &= " LawType='A',"
                Else
                    cSql &= " LawType='P',"
                End If
                cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                cSql &= " WHERE ConID ='" & TxtConid.Text & "' and TranDate='" & trandate & "'"
                cSql &= " and LawStep='" & cboSteps.SelectedValue & "'"
            Else
                Exit Sub
            End If

        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย ", MsgBoxStyle.Information)
            clearAppellate()
            ShowLawType()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub
    Sub clearAppellate()

        ClsDTP(dtpSDate)
        ClsDTP(dtpDateAppeal)
        ClsDTP(dtpAppCourtDate)
        cboLawDealer.SelectedIndex = 0
        cboLaywer.SelectedIndex = 0
        txtPlaint.Text = ""
        txtUndecidedCaseNo.Text = ""
        txtCourt.Text = ""
        ClsDTP(dtpAppCourtDate)
        txtAppmCourtTime.Text = ""
        txtCapitalSue.Text = ""
    End Sub

    Private Sub btnApplNew_Click(sender As Object, e As EventArgs) Handles btnApplNew.Click
        clearAppellate()
        ShowLawType()
        showLawyer()
        showLawDealer()
    End Sub

    Private Sub btnApplDel_Click(sender As Object, e As EventArgs) Handles btnApplDel.Click
        If dtpSDate.Checked = False Then
            MsgBox("กรุณาเลืกรายการที่ต้องการลบ", MsgBoxStyle.Information)
            dtpSDate.Focus()
            Exit Sub
        End If
        Dim typedel As String = ""
        If LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์" Then
            typedel = "A"
        Else
            typedel = "P"
        End If
        Dim trandate As String = GetDateEng(dtpSDate.Value.ToString("yyyMMdd", engDateFormat))
        cSql = "Delete  plegalLawsuit "
        cSql &= " WHERE ConID ='" & TxtConid.Text & "' and TranDate='" & trandate & "'"
        cSql &= " and LawStep='" & Contype & "' and LawType='" & typedel & "'"
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            clearAppellate()
            ShowLawType()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub cboLawDealer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboLawDealer.SelectedIndexChanged
        If cboLawDealer.SelectedIndex <> 0 Then
            showLawyer()
        End If
    End Sub

    Private Sub dgvLaw_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLaw.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvLaw.CurrentRow.Index
        If dgvLaw.Rows.Count > 0 Then
            If chkDBNull(dgvLaw.Rows(r).Cells(0).Value.ToString) <> "" Then
                dtpSDate.Checked = True
                dtpSDate.Value = dgvLaw.Rows(r).Cells(0).Value.ToString
            Else
                ClsDTP(dtpSDate)
            End If
            If chkDBNull(dgvLaw.Rows(r).Cells(1).Value.ToString) <> "" Then
                dtpDateAppeal.Checked = True
                dtpDateAppeal.Value = dgvLaw.Rows(r).Cells(1).Value.ToString
            Else
                ClsDTP(dtpDateAppeal)
            End If
            If chkDBNull(dgvLaw.Rows(r).Cells(3).Value.ToString) <> "" Then
                dtpAppCourtDate.Checked = True
                dtpAppCourtDate.Value = dgvLaw.Rows(r).Cells(3).Value.ToString
            Else
                ClsDTP(dtpAppCourtDate)
            End If
            If chkDBNull(dgvLaw.Rows(r).Cells(7).Value.ToString) <> "" Then
                cboLawDealer.SelectedValue = dgvLaw.Rows(r).Cells(7).Value.ToString
            Else
                cboLawDealer.SelectedIndex = 0
            End If
            If chkDBNull(dgvLaw.Rows(r).Cells(6).Value.ToString) <> "" Then
                cboLaywer.SelectedValue = dgvLaw.Rows(r).Cells(6).Value.ToString
            Else
                cboLaywer.SelectedIndex = 0
            End If
            Contype = chkDBNull(dgvLaw.Rows(r).Cells(10).Value.ToString)
            txtPlaint.Text = chkDBNull(dgvLaw.Rows(r).Cells(2).Value.ToString)
            txtUndecidedCaseNo.Text = chkDBNull(dgvLaw.Rows(r).Cells(8).Value.ToString)
            txtCourt.Text = chkDBNull(dgvLaw.Rows(r).Cells(9).Value.ToString)
            txtAppmCourtTime.Text = chkDBNull(dgvLaw.Rows(r).Cells(4).Value.ToString)
            txtCapitalSue.Text = ShowNumber(chkDBNull(dgvLaw.Rows(r).Cells(5).Value.ToString))
            cSql = "select LawStep,LgFlowName from  plegalLawsuit l inner join mLegalStep s on l.LawStep = s.LgFlowID
            where  ConID ='" & TxtConid.Text & "' 
            and TranDate='" & SaveDateDBEng(dgvLaw.Rows(r).Cells(0).Value.ToString) & "'"
            cSql &= " and LawStep='" & dgvLaw.Rows(r).Cells(10).Value.ToString & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                If chkNull(dt1.Rows(0).Item(1)) <> "" Then
                    TabPlainAppellate.Text = dt1.Rows(0).Item(1)
                    lblLawdate.Text = "วันที่" & dt1.Rows(0).Item(1)
                End If
                dt1.Dispose()
            End If
        End If
    End Sub

    Private Sub dtpwritofextDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpwritofextDate.ValueChanged
        DatePickerYear(dtpwritofextDate)
    End Sub

    Private Sub dtpExecutionDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpExecutionDate.ValueChanged
        DatePickerYear(dtpExecutionDate)
    End Sub

    Private Sub dtpfinalJudgment_ValueChanged(sender As Object, e As EventArgs) Handles dtpfinalJudgment.ValueChanged
        DatePickerYear(dtpfinalJudgment)
    End Sub

    Private Sub dtpJudDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpJudDate.ValueChanged
        DatePickerYear(dtpJudDate)
    End Sub

    Private Sub dtpJudTran_ValueChanged(sender As Object, e As EventArgs) Handles dtpJudTran.ValueChanged
        DatePickerYear(dtpJudTran)
    End Sub
    Private Sub dtpwritofextDate_MouseDown(sender As Object, e As EventArgs) Handles dtpwritofextDate.MouseDown
        If dtpwritofextDate.Checked = False Then ClsDTP(dtpwritofextDate)
    End Sub

    Private Sub dtpExecutionDate_MouseDown(sender As Object, e As EventArgs) Handles dtpExecutionDate.MouseDown
        If dtpExecutionDate.Checked = False Then ClsDTP(dtpExecutionDate)
    End Sub

    Private Sub dtpfinalJudgment_MouseDown(sender As Object, e As EventArgs) Handles dtpfinalJudgment.MouseDown
        If dtpfinalJudgment.Checked = False Then ClsDTP(dtpfinalJudgment)
    End Sub

    Private Sub dtpJudDate_MouseDown(sender As Object, e As EventArgs) Handles dtpJudDate.MouseDown
        If dtpJudDate.Checked = False Then ClsDTP(dtpJudDate)
    End Sub

    Private Sub dtpJudTran_MouseDown(sender As Object, e As EventArgs) Handles dtpJudTran.MouseDown
        If dtpJudTran.Checked = False Then ClsDTP(dtpJudTran)
    End Sub

    Private Sub cboType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged
        If cboType.SelectedIndex > 0 Then
            statusType = cboType.SelectedValue
            showsteps()
        End If
    End Sub

    Private Sub btnFlowDetail_Click(sender As Object, e As EventArgs) Handles btnFlowDetail.Click
        Dim frm As New FrmFlowDetail
        frm.ConID = TxtConid.Text
        frm.statusN = cboSteps.SelectedValue
        frm.ShowDialog()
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