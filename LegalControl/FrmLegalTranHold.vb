Public Class FrmLegalTranHold

    Public tc As TabControl
    Public ts As Integer
    Public statusP As String
    Public statusN As String
    Public statusType As String
    Public TranDetai As String
    Public statusDetai As String
    Public AppID As String
    Public CustID As String
    Public dtl As New DataTable
    Private asDiff As String = ""
    Dim InteresPrin As Double = 0 'ดอกเบี้ย+เงินต้น
    Dim saleseq As String = ""
    Public ConfileID As String
    Dim fileid As String = ""
    Dim fileName As String = ""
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

    Private Sub FrmLegalTranHold_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadFont()
        clearText()
        chkdatepicker()
        showstatus()
        showResult()
        showLawyer()
        showLawDealer()
        ShowLawEviction()
        showAppLawDealer()
        showAppLawyer()
        showSupLawyer()
        showSupLawDealer()
        RefreshListView()
        GetLegalDetail()
        showsteps()
        showCollat()
        showDetail()
        showHeadDetail()
        showSaleDetail()
        DatePickerYear(dtpTranDate)
        showType()
        ListViewInvestigate()
        showProcess()
        ListViewOther()
        clearOther()

        cboType.SelectedValue = "50"
        'If Trim(TxtType.Text) = "5" Then
        '    TabAuction.Enabled = False
        '    If Trim(TxtStep.Text) = "LE" Then
        '    Else
        '    End If
        'ElseIf Trim(TxtType.Text) = "8" Then
        '    TabAuction.Enabled = True
        '    TabExecution.Enabled = False
        '    PanelAuction.Visible = True
        '    Label1.Visible = False
        '    txtExJudgement.Visible = False
        'ElseIf Trim(TxtType.Text) = "4" Then
        '    TabAuction.Enabled = False
        '    TabExecution.Enabled = True
        'End If
        ' TabControlInfor.TabPages.Remove(TabRecPayAccount)
        cboRemarks.SelectedIndex = 0
        showstepDetail()
        ListViewSaleProperty()
        'checkDatecal()
        RefreshListViewfile()
        'If FlagEdit = "NEW" Then
        '    PanelHL.Enabled = True
        'Else
        '    PanelHL.Enabled = False
        'End If
        ' TabExecutProcess.TabPages.Remove(TabEviction)
        TabExecutProcess.TabPages.Remove(TabAccDeposit)

    End Sub
    Sub chkdatepicker()
        ClsDTP(dtpAuctionDate)
        ClsDTP(dtpAuctionTranDate)
        ClsDTP(dtpExSeizureDate)
        ClsDTP(dtpExecutionDate)
        ClsDTP(dtpEviDate)
        ClsDTP(dtpSeizureDate)
        ClsDTP(dtpSaleDate)
        ClsDTP(dtpDateMatch)
        ClsDTP(dtpEviction)
        ClsDTP(dtpEvictionClose)
        ClsDTP(dtpEvictionDue)
        ClsDTP(dtpPossession)
        ClsDTP(dtpPetitioner)
        ClsDTP(dtpProtest)
        ClsDTP(dtpcourtIng)
        ClsDTP(dtpArrestWarrant)
        ClsDTP(dtpBailiff)
        ClsDTP(dtpCourtDate)

        ClsDTP(dtpSDate)
        ClsDTP(dtpAppCourtDate)
        ClsDTP(dtpDateAppeal)
        ClsDTP(dtpReDateApp)
        ClsDTP(dtpJudDate)
        ClsDTP(dtpPetTranDate)
        ClsDTP(dtpReDateApp)
        ClsDTP(dtpSupTranDate)
        ClsDTP(dtpPetSupDate)
        ClsDTP(dtpPetReDate)
        ClsDTP(dtpSupCourtDate)

        DatePickerYear(dtpExSeizureDate)
        DatePickerYear(dtpExecutionDate)
        DatePickerYear(dtpEviDate)
        DatePickerYear(dtpSeizureDate)
        DatePickerYear(dtpDateMatch)
        DatePickerYear(dtpAuctionDate)
        DatePickerYear(dtpAuctionTranDate)
        DatePickerYear(dtpEviction)
        DatePickerYear(dtpEvictionClose)
        DatePickerYear(dtpEvictionDue)
        DatePickerYear(dtpPossession)
        DatePickerYear(dtpPetitioner)
        DatePickerYear(dtpProtest)
        DatePickerYear(dtpcourtIng)
        DatePickerYear(dtpBailiff)
        DatePickerYear(dtpArrestWarrant)
        DatePickerYear(dtpCourtDate)

        DatePickerYear(dtpSDate)
        DatePickerYear(dtpAppCourtDate)
        DatePickerYear(dtpDateAppeal)
        DatePickerYear(dtpReDateApp)
        DatePickerYear(dtpAppCourtDate)
        DatePickerYear(dtpPetTranDate)
        DatePickerYear(dtpReDateApp)
        DatePickerYear(dtpSupTranDate)
        DatePickerYear(dtpPetSupDate)
        DatePickerYear(dtpPetReDate)
        DatePickerYear(dtpSupCourtDate)

    End Sub
    Private Sub LoadFont()

        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvSaleProperty, New Font(pfTH.Families(0), 14, FontStyle.Bold))
        ForceDataGridViewFont(Me.dgvfile, New Font(pfTH.Families(0), 14, FontStyle.Bold))
        ForceDataGridViewFont(Me.dgvOther, New Font(pfTH.Families(0), 14, FontStyle.Bold))
        ForceDataGridViewFont(Me.dgvMatch, New Font(pfTH.Families(0), 14, FontStyle.Bold))
        ForceDataGridViewFont(Me.dgvcoll, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)

        Me.btnopenin.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnopenin.ColumnHeadersHeight = 26
        Me.btnopenin.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnopenin.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnopenin.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnopenin.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.btnOpen.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnUploadfile.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExpense.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.GroupBox1.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.TabControlInfor.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtExecutionDetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtExJudgement.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtDetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)


        Me.btnsaveIngate.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnnewIn.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDelIn.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnNew.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtSeizureDetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtAuPublicDetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.GroupBox1.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.Panel2.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.dgvSaleProperty.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvSaleProperty.ColumnHeadersHeight = 26
        Me.dgvSaleProperty.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvSaleProperty.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvSaleProperty.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvSaleProperty.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.btnSavesalePro.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnNewProp.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btndelprop.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.Tablelistsell.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)


        Me.dgvfile.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvfile.ColumnHeadersHeight = 28
        Me.dgvfile.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvfile.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvfile.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvfile.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.dgvOther.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvOther.ColumnHeadersHeight = 28
        Me.dgvOther.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvOther.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvOther.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvOther.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.dgvMatch.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvMatch.ColumnHeadersHeight = 28
        Me.dgvMatch.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvMatch.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvMatch.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvMatch.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvcoll.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)


    End Sub
    Private Sub showLawyer()
        Dim dt6 As New DataTable
        cSql = "select  LawID,LawName"
        cSql &= " from mLawyer"
        If cboAppLawDealer.SelectedIndex <> 0 Then
            cSql &= " where DealerID ='" & Trim(cboAppLawDealer.SelectedValue) & "' "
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
        cboAppLaywer.DataSource = dt6
        cboAppLaywer.ValueMember = "LawID"
        cboAppLaywer.DisplayMember = "LawName"
        cboAppLaywer.SelectedValue = 0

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
        cboAppLawDealer.DataSource = dt7
        cboAppLawDealer.ValueMember = "DealerID"
        cboAppLawDealer.DisplayMember = "DealerName"
        cboAppLawDealer.SelectedValue = 0
    End Sub
    Private Sub showAppLawyer()
        Dim dt6 As New DataTable
        cSql = "select  LawID,LawName"
        cSql &= " from mLawyer"
        If cboAppLawDealer.SelectedIndex <> 0 Then
            cSql &= " where DealerID ='" & Trim(cboAppLawDealer.SelectedValue) & "' "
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
    Private Sub showAppLawDealer()
        Dim dt7 As New DataTable
        cSql = "select  DealerID,DealerName"
        cSql &= " from mLawDealer"
        cSql &= " order by DealerID"
        dt7 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt7.NewRow()
        row(0) = ""
        row(1) = ""
        dt7.Rows.InsertAt(row, 0)
        cboDealer.DataSource = dt7
        cboDealer.ValueMember = "DealerID"
        cboDealer.DisplayMember = "DealerName"
        cboDealer.SelectedValue = 0
    End Sub
    Private Sub showSupLawyer()
        Dim dt6 As New DataTable
        cSql = "select  LawID,LawName"
        cSql &= " from mLawyer"
        If cboAppLawDealer.SelectedIndex <> 0 Then
            cSql &= " where DealerID ='" & Trim(cboAppLawDealer.SelectedValue) & "' "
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
        cboSupLawID.DataSource = dt6
        cboSupLawID.ValueMember = "LawID"
        cboSupLawID.DisplayMember = "LawName"
        cboSupLawID.SelectedValue = 0
    End Sub
    Private Sub showSupLawDealer()
        Dim dt7 As New DataTable
        cSql = "select  DealerID,DealerName"
        cSql &= " from mLawDealer"
        cSql &= " order by DealerID"
        dt7 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt7.NewRow()
        row(0) = ""
        row(1) = ""
        dt7.Rows.InsertAt(row, 0)
        cboSupDealerID.DataSource = dt7
        cboSupDealerID.ValueMember = "DealerID"
        cboSupDealerID.DisplayMember = "DealerName"
        cboSupDealerID.SelectedValue = 0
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
                    If FindId = "ShowControl" Then
                        cboNextStatus.SelectedValue = dts.Rows(0).Item("Status")
                    End If
                End If
                dts.Dispose()
            End If

        End If
        dtl.Dispose()
    End Sub

    Private Sub showType()
        cSql = "select  LgTypeID,LgTypeName"
        cSql &= " from mLegalType WHERE LgTypeID not in ('10','20','30','40') order by abs(LgTypeID) asc"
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
        ''cSql &= " order by abs(LgresultId) asc"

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
    Private Sub showCollat() 'ควรสร้างตัวกลาง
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

        'cSql = " SELECT *FROM mLegalStep  order by CONVERT(INT,(replace(LgFlowID,'N',0))) "
        cSql = "  SELECT f.LgFlowID,s.LgFlowName FROM mLegalFlow f 
                         inner join mLegalStep s on  f.LgFlowID= s.LgFlowID
                         where LgTypeID ='" & Trim(statusType) & "'  
                         Order by LgTypeID,LgFlowSeq "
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
    Public Sub clearText()
        txtAmtJudgmentDebt.Text = ""
        txtAmtAttorneyFee.Text = ""
        txtAmtInterest.Text = ""
        txtAmtTotalDebt.Text = ""
        txtPayOf.Text = ""
        txtAmtDebtBalance.Text = ""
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
        cSql = "select ConID,ExecutionDate,ExSeizureDate,ExecutionDetail"
        cSql &= ",SeizureDate,CostEstExecution,CostEstCentral,CostEstCompany,ExJudgement,SeizureDetail,FJudgment"
        'cSql &= " ,InvEvidence,InvRemark,InvDetail"
        'cSql &= " ,SaleBuyer,SaleDate,SalesAmount,PendingDebt ,PayOffDebt,BalanceDebt"
        cSql &= " ,AmtJudgmentDebt, AmtAttorneyFee, AmtInterest, AmtTotalDebt, PayOf, AmtDebtBal, EvictionDate, EvictionClose, EvictionDue, PossessionDate, EvictionDetail"
        cSql &= " , PosDetail,PosRemark, PetitionerDate, CourtIngDate, ProtestDate,PetCourtDate , RemarkPetit,  ArrestWarrant, Bailiff, RemarkNoPetit
                   ,PetTranDate, PetJudTranDate, PetJudRemark, PetAppTranDate, PetDateAppeal, PetReDateAppeal, PetCourtTime, PetLawID, PetDealerID, PetRemark, 
                  PetSupTranDate, PetSupDate, PetReDate, PetSupCourtDate, PetSupCourtTime, PetSupLawID, PetSupDealerID, PetSupRemark, PetAppCourtDate 
                   ,PetAppLawID,PetAppDealerID"
        cSql &= " from pLegalDetail"
        cSql &= " Where ConID='" & TxtConid.Text & "' "
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            'TxtConid.Text = ""

            If chkDBNull(dtl.Rows(0).Item("ExecutionDate")) <> "" Then
                dtpExecutionDate.Checked = True
                dtpExecutionDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("ExecutionDate")))
            Else
                ClsDTP(dtpExecutionDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("ExSeizureDate")) <> "" Then
                dtpExSeizureDate.Checked = True
                dtpExSeizureDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("ExSeizureDate")))
            Else
                ClsDTP(dtpExSeizureDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("SeizureDate")) <> "" Then
                dtpSeizureDate.Checked = True
                dtpSeizureDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("SeizureDate"))) 'ShowDateCysth(chkDBNull(dtl.Rows(0).Item("SeizureDate")))
            Else
                ClsDTP(dtpSeizureDate)
            End If
            txtExecutionDetail.Text = chkDBNull(dtl.Rows(0).Item("ExecutionDetail"))
            txtCostEstExecution.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("CostEstExecution")))
            txtCostEstCentral.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("CostEstCentral")))
            txtCostEstCompany.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("CostEstCompany")))
            If chkDBNull(dtl.Rows(0).Item("ExJudgement")) <> "" Then

                txtExJudgement.Text = chkDBNull(dtl.Rows(0).Item("ExJudgement"))
            Else
                txtExJudgement.Text = chkDBNull(dtl.Rows(0).Item("FJudgment"))
            End If
            If chkDBNull(dtl.Rows(0).Item("ExJudgement")) <> "" Then
                txtExJudgement.Text = chkDBNull(dtl.Rows(0).Item("ExJudgement"))
            Else
                txtExJudgement.Text = chkDBNull(dtl.Rows(0).Item("FJudgment"))
            End If
            txtSeizureDetail.Text = chkDBNull(dtl.Rows(0).Item("SeizureDetail"))


            'mskEviDate.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("InvEvidence")))
            'cboRemarks.Text = chkDBNull(dtl.Rows(0).Item("InvRemark"))
            'txtDetail.Text = chkDBNull(dtl.Rows(0).Item("InvDetail"))
            ',SaleBuyer,SaleDate,SalesAmount,PendingDebt ,PayOffDebt,BalanceDebt
            txtAmtJudgmentDebt.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("AmtJudgmentDebt")))
            txtAmtAttorneyFee.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("AmtAttorneyFee")))
            txtAmtInterest.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("AmtInterest")))
            txtAmtTotalDebt.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("AmtTotalDebt")))
            txtPayOf.Text = chkDBNull(dtl.Rows(0).Item("PayOf"))
            txtAmtDebtBalance.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("AmtDebtBal")))



            If chkDBNull(dtl.Rows(0).Item("EvictionDate")) <> "" Then
                dtpEviction.Checked = True
                dtpEviction.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("EvictionDate")))
            Else
                ClsDTP(dtpEviction)
            End If
            If chkDBNull(dtl.Rows(0).Item("EvictionClose")) <> "" Then
                dtpEvictionClose.Checked = True
                dtpEvictionClose.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("EvictionClose")))
            Else
                ClsDTP(dtpEvictionClose)
            End If
            If chkDBNull(dtl.Rows(0).Item("EvictionDue")) <> "" Then
                dtpEvictionDue.Checked = True
                dtpEvictionDue.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("EvictionDue")))
            Else
                ClsDTP(dtpEvictionDue)
            End If
            If chkDBNull(dtl.Rows(0).Item("PossessionDate")) <> "" Then
                dtpPossession.Checked = True
                dtpPossession.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PossessionDate")))
            Else
                ClsDTP(dtpPossession)
            End If
            txtEvictionDetail.Text = chkDBNull(dtl.Rows(0).Item("EvictionDetail"))

            txtPostDetail.Text = chkDBNull(dtl.Rows(0).Item("PosDetail"))
            txtPossRemark.Text = chkDBNull(dtl.Rows(0).Item("PosRemark"))
            If chkDBNull(dtl.Rows(0).Item("PetitionerDate")) <> "" Then
                dtpPetitioner.Checked = True
                dtpPetitioner.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetitionerDate")))
            Else
                ClsDTP(dtpPetitioner)
            End If
            If chkDBNull(dtl.Rows(0).Item("CourtIngDate")) <> "" Then
                dtpcourtIng.Checked = True
                dtpcourtIng.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("CourtIngDate")))
            Else
                ClsDTP(dtpcourtIng)
            End If
            If chkDBNull(dtl.Rows(0).Item("ProtestDate")) <> "" Then
                dtpProtest.Checked = True
                dtpProtest.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("ProtestDate")))
            Else
                ClsDTP(dtpProtest)
            End If
            If chkDBNull(dtl.Rows(0).Item("PetCourtDate")) <> "" Then
                dtpCourtDate.Checked = True
                dtpCourtDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetCourtDate")))
            Else
                ClsDTP(dtpCourtDate)
            End If
            txtRemarkPetit.Text = chkDBNull(dtl.Rows(0).Item("RemarkPetit"))

            If chkDBNull(dtl.Rows(0).Item("ArrestWarrant")) <> "" Then
                dtpArrestWarrant.Checked = True
                dtpArrestWarrant.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("ArrestWarrant")))
            Else
                ClsDTP(dtpArrestWarrant)
            End If
            If chkDBNull(dtl.Rows(0).Item("Bailiff")) <> "" Then
                dtpBailiff.Checked = True
                dtpBailiff.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("Bailiff")))
            Else
                ClsDTP(dtpBailiff)
            End If
            txtRemarkNoPetit.Text = chkDBNull(dtl.Rows(0).Item("RemarkNoPetit"))

            If chkDBNull(dtl.Rows(0).Item("PetTranDate")) <> "" Then
                dtpPetTranDate.Checked = True
                dtpPetTranDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetTranDate")))
            Else
                ClsDTP(dtpPetTranDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("PetJudTranDate")) <> "" Then
                dtpJudDate.Checked = True
                dtpJudDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetJudTranDate")))
            Else
                ClsDTP(dtpJudDate)
            End If
            txtjudremark.Text = chkDBNull(dtl.Rows(0).Item("PetJudRemark"))
            If chkDBNull(dtl.Rows(0).Item("PetAppTranDate")) <> "" Then
                dtpSDate.Checked = True
                dtpSDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetAppTranDate")))
            Else
                ClsDTP(dtpSDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("PetDateAppeal")) <> "" Then
                dtpDateAppeal.Checked = True
                dtpDateAppeal.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetDateAppeal")))
            Else
                ClsDTP(dtpDateAppeal)
            End If
            If chkDBNull(dtl.Rows(0).Item("PetReDateAppeal")) <> "" Then
                dtpReDateApp.Checked = True
                dtpReDateApp.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetReDateAppeal")))
            Else
                ClsDTP(dtpReDateApp)
            End If
            If chkDBNull(dtl.Rows(0).Item("PetAppCourtDate")) <> "" Then
                dtpAppCourtDate.Checked = True
                dtpAppCourtDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetAppCourtDate")))
            Else
                ClsDTP(dtpAppCourtDate)
            End If
            txtAppmCourtTime.Text = chkDBNull(dtl.Rows(0).Item("PetCourtTime"))
            If chkDBNull(dtl.Rows(0).Item("PetLawID")) <> "" Then
                cboLaywer.SelectedValue = chkDBNull(dtl.Rows(0).Item("PetLawID"))
            Else
                cboLaywer.SelectedIndex = 0
            End If
            If chkDBNull(dtl.Rows(0).Item("PetDealerID")) <> "" Then
                cboDealer.SelectedValue = chkDBNull(dtl.Rows(0).Item("PetDealerID"))
            Else
                cboDealer.SelectedIndex = 0
            End If

            If chkDBNull(dtl.Rows(0).Item("PetAppLawID")) <> "" Then
                cboAppLaywer.SelectedValue = chkDBNull(dtl.Rows(0).Item("PetAppLawID"))
            Else
                cboAppLaywer.SelectedIndex = 0
            End If
            If chkDBNull(dtl.Rows(0).Item("PetAppDealerID")) <> "" Then
                cboAppLawDealer.SelectedValue = chkDBNull(dtl.Rows(0).Item("PetAppDealerID"))
            Else
                cboAppLawDealer.SelectedIndex = 0
            End If
            txtAppRemark.Text = chkDBNull(dtl.Rows(0).Item("PetRemark"))
            If chkDBNull(dtl.Rows(0).Item("PetSupTranDate")) <> "" Then
                dtpSupTranDate.Checked = True
                dtpSupTranDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetSupTranDate")))
            Else
                ClsDTP(dtpSupTranDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("PetSupDate")) <> "" Then
                dtpPetSupDate.Checked = True
                dtpPetSupDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetSupDate")))
            Else
                ClsDTP(dtpPetSupDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("PetReDate")) <> "" Then
                dtpPetReDate.Checked = True
                dtpPetReDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetReDate")))
            Else
                ClsDTP(dtpPetReDate)
            End If
            If chkDBNull(dtl.Rows(0).Item("PetSupCourtDate")) <> "" Then
                dtpSupCourtDate.Checked = True
                dtpSupCourtDate.Value = ConvertToGregorian(chkDBNull(dtl.Rows(0).Item("PetSupCourtDate")))
            Else
                ClsDTP(dtpSupCourtDate)
            End If
            txtSupTime.Text = chkDBNull(dtl.Rows(0).Item("PetSupCourtTime"))
            If chkDBNull(dtl.Rows(0).Item("PetSupLawID")) <> "" Then
                cboSupLawID.SelectedValue = chkDBNull(dtl.Rows(0).Item("PetSupLawID"))
            Else
                cboSupLawID.SelectedIndex = 0
            End If
            If chkDBNull(dtl.Rows(0).Item("PetSupDealerID")) <> "" Then
                cboSupDealerID.SelectedValue = chkDBNull(dtl.Rows(0).Item("PetSupDealerID"))
            Else
                cboSupDealerID.SelectedIndex = 0
            End If
            txtSupRemark.Text = chkDBNull(dtl.Rows(0).Item("PetSupRemark"))

        End If
    End Sub
    Private Sub showHeadDetail()
        'cSql = "select NoticeDate,Court,CapitalSue,PrevStatus,NextStatus,StepResults,Remarks"
        'cSql &= " from pLegalContract"
        'cSql &= " Where ConID='" & TxtConid.Text & "' "
        'dtl = modCommon.GetExecuteDataTable1(cSql)
        'If dtl.Rows.Count > 0 Then
        '    'MskNoticeDate.Text = ShowDateTH(dtl.Rows(0).Item("NoticeDate"))
        '    ''txtLCourt.Text = dtl.Rows(0).Item("Court")
        '    'txtCapitalSue.Text = dtl.Rows(0).Item("CapitalSue")
        '    cboSteps.SelectedValue = dtl.Rows(0).Item("PrevStatus")
        '    cboNextStatus.SelectedValue = dtl.Rows(0).Item("NextStatus")
        '    cboResult.SelectedValue = dtl.Rows(0).Item("StepResults")
        '    'MskSueDate.Text = dtl.Rows(0).Item("Remarks")

        'End If
        'dtl.Dispose()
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
        End If

        Dim Department As String = ""

        Dim DateSelect As String = ""
        Dim TmpSeq As Integer = 0
        Dim TmpData As String = ""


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
        'TxtNoteRef.Text = Mid(DateSelect, 1, 6) & Format(TmpSeq, "000#")
        'cSql = " select *from pLegalNote where ConID = '" & Trim(TxtConid.Text) & "' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    cSql = " update pLegalNote set"
        '    cSql &= " Status='" & Trim(statusN) & "' ,"
        '    cSql &= " NoteDate='" & Trim(DateSelect) & "' ,"
        '    cSql &= " Court='" & Trim(statusType) & "' ,"
        '    cSql &= " NoteText='" & Trim(TxtNote.Text) & "' "
        '    cSql &= " WHERE ConID='" & Trim(TxtConid.Text) & "' and NoteRef='" & Trim(TxtNoteRef.Text) & "' "
        'Else
        '    cSql = "Insert into pLegalNote (ConID, NoteRef, Status,Court, NoteDate, NoteText)  values ('" _
        '           & Trim(TxtConid.Text) & "','" _
        '           & TxtNoteRef.Text & "','" _
        '           & Trim(statusN) & "','" _
        '           & Trim(statusType) & "','" _
        '           & Trim(DateSelect) & "','" _
        '           & Trim(TxtNote.Text) & "') "
        'End If
        'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cboSteps.SelectedValue = "4" Then
            'If dtpSeizureDate.Checked = False Then
            '    MsgBox("กรุณากรอก วันที่ยึดทรัพย์", MsgBoxStyle.Information)
            '    dtpSeizureDate.Focus()
            '    Exit Sub
            'End If


        ElseIf cboSteps.SelectedValue = "4" Then
            If dtpExecutionDate.Checked = False Then
                MsgBox("กรุณากรอก วันที่ส่งบังคับคดี", MsgBoxStyle.Information)
                dtpExecutionDate.Focus()
                Exit Sub
            End If

            'ElseIf cboSteps.SelectedValue = "8" Then
            'If Trim(dtpAuctionTranDate.Checked) = False Then
            '    MsgBox("กรุณากรอก วันที่รายการ", MsgBoxStyle.Information)
            '    dtpAuctionTranDate.Focus()
            '    Exit Sub
            'End If

        End If
        'If cboSteps.SelectedValue = "23" Then
        '    If cboBuyer.SelectedIndex = 0 Then
        '        MsgBox("กรุณาเลือกผู้ซื้อ", MsgBoxStyle.Information)
        '        cboBuyer.Focus()
        '        Exit Sub
        '    End If

        'End If
        Dim chacksaleday As String = ""

        ''*****************check Customer*****************''

        ''**********************************''

        statusType = cboType.SelectedValue
        If cboSteps.SelectedValue = "45" Then

        Else
            savepLegalDetail()
        End If



        'ConId,NatId,SDate,SMonth,SYear pLegalSalesDetails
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
            cSql &= " Remarks = '" & Trim(txtProcessedDate.Text) & "' ,"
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
            cSql = "Insert into pLegalDetail (ConID,ExecutionDate,ExSeizureDate,ExecutionDetail"
            cSql &= ",SeizureDate,CostEstExecution,CostEstCentral,CostEstCompany,ExJudgement"
            cSql &= ")"
            cSql &= "  values ("
            cSql &= "'" & Trim(TxtConid.Text) & "',"
            If dtpAuctionTranDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpExecutionDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            If dtpAuctionTranDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpExSeizureDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(txtExecutionDetail.Text) & "',"
            If dtpSeizureDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpSeizureDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & ChkNumber(txtCostEstExecution.Text) & "',"
            cSql &= "'" & ChkNumber(txtCostEstCentral.Text) & "',"
            cSql &= "'" & ChkNumber(txtCostEstCompany.Text) & "',"
            cSql &= "'" & Trim(txtExJudgement.Text) & "'"
            cSql &= ")"
        ElseIf dt1.Rows.Count > 0 Then

            cSql = "Update  pLegalDetail set "
            If dtpExecutionDate.Checked = True Then
                cSql &= " ExecutionDate = '" & GetDateEng(Trim(dtpExecutionDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= " ExecutionDate = '',"
            End If
            If dtpExSeizureDate.Checked = True Then
                cSql &= " ExSeizureDate = '" & GetDateEng(Trim(dtpExSeizureDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= " ExSeizureDate = '',"
            End If
            If dtpSeizureDate.Checked = True Then
                cSql &= " SeizureDate = '" & GetDateEng(Trim(dtpSeizureDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= " SeizureDate = '',"
            End If
            cSql &= " ExecutionDetail = '" & Trim(txtExecutionDetail.Text) & "',"
            cSql &= " CostEstExecution = '" & ChkNumber(txtCostEstExecution.Text) & "',"
            cSql &= " CostEstCentral = '" & ChkNumber(txtCostEstCentral.Text) & "',"
            cSql &= " CostEstCompany = '" & ChkNumber(txtCostEstCompany.Text) & "',"
            cSql &= " SeizureDetail = '" & Trim(txtSeizureDetail.Text) & "',"
            cSql &= " ExJudgement = '" & Trim(txtExJudgement.Text) & "'"

            cSql &= " ,AmtJudgmentDebt = '" & ChkNumber(txtAmtJudgmentDebt.Text) & "' "
            cSql &= " ,AmtAttorneyFee = '" & ChkNumber(txtAmtAttorneyFee.Text) & "' "
            cSql &= " ,AmtInterest = '" & ChkNumber(txtAmtInterest.Text) & "' "
            cSql &= " ,AmtTotalDebt = '" & ChkNumber(txtAmtTotalDebt.Text) & "' "
            cSql &= " ,PayOf = '" & Trim(txtPayOf.Text) & "' "
            cSql &= " ,AmtDebtBal = '" & ChkNumber(txtAmtDebtBalance.Text) & "' "

            If dtpEviction.Checked = True Then
                cSql &= " ,EvictionDate = '" & GetDateEng(Trim(dtpEviction.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,EvictionDate = '' "
            End If
            If dtpEvictionClose.Checked = True Then
                cSql &= " ,EvictionClose = '" & GetDateEng(Trim(dtpEvictionClose.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,EvictionClose = '' "
            End If
            If dtpEvictionDue.Checked = True Then
                cSql &= " ,EvictionDue = '" & GetDateEng(Trim(dtpEvictionDue.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,EvictionDue = '' "
            End If
            If dtpPossession.Checked = True Then
                cSql &= " ,PossessionDate = '" & GetDateEng(Trim(dtpPossession.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PossessionDate = '' "
            End If
            cSql &= " ,EvictionDetail = '" & txtEvictionDetail.Text.Trim & "' "
            cSql &= " ,PosDetail = '" & txtPostDetail.Text.Trim & "' "
            cSql &= " ,PosRemark = '" & txtPossRemark.Text.Trim & "' "

            If dtpPetitioner.Checked = True Then
                cSql &= " ,PetitionerDate = '" & GetDateEng(Trim(dtpPetitioner.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetitionerDate = '' "
            End If
            If dtpcourtIng.Checked = True Then
                cSql &= " ,CourtIngDate = '" & GetDateEng(Trim(dtpcourtIng.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,CourtIngDate = '' "
            End If
            If dtpProtest.Checked = True Then
                cSql &= " ,ProtestDate = '" & GetDateEng(Trim(dtpProtest.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,ProtestDate = '' "
            End If
            If dtpCourtDate.Checked = True Then
                cSql &= " ,PetCourtDate = '" & GetDateEng(Trim(dtpCourtDate.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetCourtDate = '' "
            End If
            cSql &= " ,RemarkPetit = '" & txtRemarkPetit.Text.Trim & "' "

            If dtpArrestWarrant.Checked = True Then
                cSql &= " ,ArrestWarrant = '" & GetDateEng(Trim(dtpArrestWarrant.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,ArrestWarrant = '' "
            End If
            If dtpBailiff.Checked = True Then
                cSql &= " ,Bailiff = '" & GetDateEng(Trim(dtpBailiff.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,Bailiff = '' "
            End If
            cSql &= " ,RemarkNoPetit = '" & txtRemarkNoPetit.Text.Trim & "' "

            If cboLaywer.SelectedIndex > 0 Then
                cSql &= " ,PetLawID = '" & cboLaywer.SelectedValue & "' "
            End If
            If cboDealer.SelectedIndex > 0 Then
                cSql &= " ,PetDealerID = '" & cboDealer.SelectedValue & "' "
            End If
            If dtpPetTranDate.Checked = True Then
                cSql &= " ,PetTranDate = '" & GetDateEng(Trim(dtpPetTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetTranDate = '' "
            End If
            If dtpJudDate.Checked = True Then
                cSql &= " ,PetJudTranDate = '" & GetDateEng(Trim(dtpJudDate.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetJudTranDate = '' "
            End If
            cSql &= " ,PetJudRemark = '" & txtjudremark.Text.Trim & "' "
            If dtpSDate.Checked = True Then
                cSql &= " ,PetAppTranDate = '" & GetDateEng(Trim(dtpSDate.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetAppTranDate = '' "
            End If
            If dtpDateAppeal.Checked = True Then
                cSql &= " ,PetDateAppeal = '" & GetDateEng(Trim(dtpDateAppeal.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetDateAppeal = '' "
            End If
            If dtpReDateApp.Checked = True Then
                cSql &= " ,PetReDateAppeal = '" & GetDateEng(Trim(dtpReDateApp.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetReDateAppeal = '' "
            End If
            If dtpAppCourtDate.Checked = True Then
                cSql &= " ,PetAppCourtDate = '" & GetDateEng(Trim(dtpAppCourtDate.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetAppCourtDate = '' "
            End If
            cSql &= " ,PetCourtTime = '" & txtAppmCourtTime.Text.Trim & "' "
            If cboAppLaywer.SelectedIndex > 0 Then
                cSql &= " ,PetAppLawID = '" & cboAppLaywer.SelectedValue & "' "
            End If
            If cboAppLawDealer.SelectedIndex > 0 Then
                cSql &= " ,PetAppDealerID = '" & cboAppLawDealer.SelectedValue & "' "
            End If
            cSql &= " ,PetRemark = '" & txtAppRemark.Text.Trim & "' "
            If dtpSupTranDate.Checked = True Then
                cSql &= " ,PetSupTranDate = '" & GetDateEng(Trim(dtpSupTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetSupTranDate = '' "
            End If
            If dtpPetSupDate.Checked = True Then
                cSql &= " ,PetSupDate = '" & GetDateEng(Trim(dtpPetSupDate.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetSupDate = '' "
            End If
            If dtpPetReDate.Checked = True Then
                cSql &= " ,PetReDate = '" & GetDateEng(Trim(dtpPetReDate.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetReDate = '' "
            End If
            If dtpSupCourtDate.Checked = True Then
                cSql &= " ,PetSupCourtDate = '" & GetDateEng(Trim(dtpSupCourtDate.Value.ToString("yyyyMMdd", engDateFormat))) & "'"
            Else
                cSql &= " ,PetSupCourtDate = '' "
            End If
            cSql &= " ,PetSupCourtTime = '" & txtSupTime.Text.Trim & "' "
            If cboSupLawID.SelectedIndex > 0 Then
                cSql &= " ,PetSupLawID = '" & cboSupLawID.SelectedValue & "' "
            End If
            If cboSupDealerID.SelectedIndex > 0 Then
                cSql &= " ,PetSupDealerID = '" & cboSupDealerID.SelectedValue & "' "
            End If
            cSql &= " ,PetSupRemark = '" & txtSupRemark.Text.Trim & "' "
            cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

    End Sub
    Public Sub saveInquisitorial()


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

    Private Sub cboNextStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboNextStatus.SelectedIndexChanged
        'If cboNextStatus.SelectedIndex > 0 Then
        '    If cboNextStatus.SelectedValue = "12" Then
        '        cboType.SelectedValue = "60"
        '    End If
        'End If
    End Sub

    Private Sub cboSteps_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSteps.SelectedIndexChanged
        If cboSteps.SelectedIndex > 0 Then
            If cboSteps.SelectedValue = "4" And statusN = "4" Then
                TabControlInfor.SelectedTab = TabExecution
                TabEnable()
                TabExecution.Enabled = True
                Label1.Visible = True
                txtExJudgement.Visible = True
            ElseIf cboSteps.SelectedValue = "5" And statusN = "5" Or cboSteps.SelectedValue = "1" And statusN = "1" Then
                TabControlInfor.SelectedTab = TabExecution
                TabEnable()
                TabExecution.Enabled = True
                Label1.Visible = True
                txtExJudgement.Visible = True
            ElseIf cboSteps.SelectedValue = "8" And statusN = "8" Then
                TabControlInfor.SelectedTab = TabAuction
                TabEnable()
                TabAuction.Enabled = True
            ElseIf cboSteps.SelectedValue = "10" And statusN = "10" Then
                TabControlInfor.SelectedTab = TabInvestigate
                TabEnable()
                TlpInvestigate.Enabled = True

            ElseIf cboSteps.SelectedValue = "23" And statusN = "23" Then
                TabControlInfor.SelectedTab = TabSaleProperty
                TabEnable()
                TabSaleProperty.Enabled = True
            ElseIf cboSteps.SelectedValue = "30" And statusN = "30" Then
                TabControlInfor.SelectedTab = TabRecAccount
                TabEnable()
                TabRecAccount.Enabled = True
            ElseIf cboSteps.SelectedValue = "47" And statusN = "47" Then
                TabExecutProcess.SelectedTab = TabEviction
                TCTEviction.SelectedTab = TabSubEviction
                TabEnable()
                TabSubEviction.Enabled = True

            ElseIf cboSteps.SelectedValue = "48" And statusN = "48" Then

                TabExecutProcess.SelectedTab = TabEviction
                TCTEviction.SelectedTab = TabPetitioner
                TabSupPet.SelectedTab = TabSubPetitioner
                TabEnable()
                TabPetitioner.Enabled = True
                TabSubPetitioner.Enabled = True
            ElseIf cboSteps.SelectedValue = "49" And statusN = "49" Then

                TabExecutProcess.SelectedTab = TabEviction
                TCTEviction.SelectedTab = TabNoPetitioner
                TabEnable()
                TabNoPetitioner.Enabled = True
            ElseIf cboSteps.SelectedValue = "50" And statusN = "50" Then
                TabExecutProcess.SelectedTab = TabEviction
                TCTEviction.SelectedTab = TabPossession
                TabEnable()
                TabPossession.Enabled = True
            ElseIf cboSteps.SelectedValue = "48" And statusN = "48" Then 'ศาลสั่งรับคำร้องและนัดไต่สวน
                TabExecutProcess.SelectedTab = TabEviction
                TCTEviction.SelectedTab = TabPossession
                TabEnable()
                TabPossession.Enabled = True
            ElseIf (cboSteps.SelectedValue = "6" And statusN = "6") Or
                (cboSteps.SelectedValue = "7" And statusN = "7") Or
                (cboSteps.SelectedValue = "32" And statusN = "32") Or
                (cboSteps.SelectedValue = "42" And statusN = "42") Then 'ยื่นฟ้องอุทธรณ์

                TabExecutProcess.SelectedTab = TabEviction
                TabExecutProcess.SelectedTab = TabEviction
                TCTEviction.SelectedTab = TabPetitioner
                TabSupPet.SelectedTab = TabAppeal
                TabEnable()
                TabPetitioner.Enabled = True
                TabAppeal.Enabled = True

            ElseIf (cboSteps.SelectedValue = "21" And statusN = "21") Or
            (cboSteps.SelectedValue = "31" And statusN = "31") Or
            (cboSteps.SelectedValue = "33" And statusN = "33") Or
            (cboSteps.SelectedValue = "34" And statusN = "34") Then 'ยื่นฟ้องฎีกา

                TabExecutProcess.SelectedTab = TabEviction
                TCTEviction.SelectedTab = TabPetitioner
                TabSupPet.SelectedTab = TabSupremeCourt
                TabEnable()
                TabPetitioner.Enabled = True
                TabSupremeCourt.Enabled = True

            ElseIf cboSteps.SelectedValue = "3" And statusN = "3" Then 'พิพากษา
                TabExecutProcess.SelectedTab = TabEviction
                TCTEviction.SelectedTab = TabPetitioner
                TabSupPet.SelectedTab = TabPetJudgment
                TabEnable()
                TabPetitioner.Enabled = True
                TabPetJudgment.Enabled = True


            Else
                TabControlInfor.SelectedTab = TabHOthers
                TabEnable()
                TabHOthers.Enabled = True
            End If
            showstepDetail()
        End If
        If cboSteps.SelectedIndex > 0 Then
            cboProcessStep.SelectedValue = cboSteps.SelectedValue
        End If
    End Sub
    Private Sub TabEnable()
        TabSubEviction.Enabled = False
        Tablelistsell.Enabled = False
        TlpInvestigate.Enabled = False
        TabAuction.Enabled = False
        TabExecution.Enabled = False
        Label1.Visible = False
        txtExJudgement.Visible = False
        TabRecAccount.Enabled = False
        TabHOthers.Enabled = False
        'TabPetitioner.Enabled = False
        TabNoPetitioner.Enabled = False
        TabPossession.Enabled = False

        TabSupPet.Enabled = True
        TabSubPetitioner.Enabled = False
        TabPetJudgment.Enabled = False
        TabAppeal.Enabled = False
        TabSupremeCourt.Enabled = False
    End Sub
    Private Sub txtyear1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtday.KeyPress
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

    Private Sub txtCostEstExecution_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCostEstExecution.KeyPress, txtCostEstCompany.KeyPress, txtCostEstCentral.KeyPress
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
    Private Sub txtCostEstExecution_LostFocus(sender As Object, e As EventArgs) Handles txtCostEstExecution.LostFocus, txtCostEstCompany.LostFocus, txtCostEstCentral.LostFocus
        txtCostEstExecution.Text = ShowNumber(txtCostEstExecution.Text)
        txtCostEstCompany.Text = ShowNumber(txtCostEstCompany.Text)
        txtCostEstCentral.Text = ShowNumber(txtCostEstCentral.Text)
    End Sub

    Private Sub txtAuctionValue_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAuctionValue.KeyPress, txtAuctionDeposit.KeyPress

    End Sub
    Private Sub txtAuctionValue_LostFocus(sender As Object, e As EventArgs) Handles txtAuctionValue.LostFocus, txtAuctionDeposit.LostFocus
        txtAuctionValue.Text = ShowNumber(txtAuctionValue.Text)
        txtAuctionDeposit.Text = ShowNumber(txtAuctionDeposit.Text)
    End Sub

    Private Sub btnsaveIngate_Click(sender As Object, e As EventArgs) Handles btnsaveIngate.Click
        'If Trim(dtpEviDate.Text.Replace("/", "")) <> "" Then
        '    If chk_Date(dtpEviDate.Text) = 1 Then
        '        MsgBox("กรุณาตรวจสอบ วันที่สืบทรัพย์ อีกครั้ง", MsgBoxStyle.Information)
        '        dtpEviDate.Focus()
        '        Exit Sub
        '    End If
        'End If
        If txtSeqIn.Text = "" Then
            MsgBox("กรุณากรอกครั้งที่", MsgBoxStyle.Information)
            txtSeqIn.Focus()
            Exit Sub
        End If
        If cboRemarks.SelectedIndex = 0 Then
            MsgBox("กรุณาเลือก หมายเหตุ", MsgBoxStyle.Information)
            cboRemarks.Focus()
            Exit Sub
        End If
        cSql = " select *from  pLegalInvestigate where ConID = '" & Trim(TxtConid.Text) & "' And InSeq= '" & txtSeqIn.Text & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If MessageBox.Show("คุณต้องการแก้ไขข้อมูลครั้งที่ " & txtSeqIn.Text & " ใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
                cSql = " update pLegalInvestigate set"
                If dtpEviDate.Checked = True Then
                    cSql &= " InvEvidence='" & GetDateEng(Trim(dtpEviDate.Value.ToString("yyyyMMdd", engDateFormat))) & "' ,"
                Else
                    cSql &= " InvEvidence='' ,"
                End If
                cSql &= " InvRemark='" & Trim(cboRemarks.SelectedItem) & "' ,"
                cSql &= " InvDetail='" & Trim(txtDetail.Text) & "' ,"
                cSql &= " UpdateUser='" & Trim(cUserID) & "' ,"
                cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "' "
                cSql &= " WHERE ConID='" & Trim(TxtConid.Text) & "' and InSeq= '" & txtSeqIn.Text & "' "
            Else
                Exit Sub
            End If

        Else
            cSql = "Insert into pLegalInvestigate (ConID,InSeq,InvEvidence,InvRemark,InvDetail,CreateUser,CreateDate)  values ('" _
                   & Trim(TxtConid.Text) & "','" _
                   & Trim(txtSeqIn.Text) & "',"
            If dtpEviDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpEviDate.Value.ToString("yyyyMMdd", engDateFormat))) & "' ,"
            Else
                cSql &= " '' ,"
            End If
            cSql &= "'" & Trim(cboRemarks.SelectedItem) & "','" _
                   & Trim(txtDetail.Text) & "','" _
                   & Trim(cUserID) & "','" _
                   & Trim(GetSaveDate()) & "') "
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            ListViewInvestigate()
            clearIn()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub btnnewIn_Click(sender As Object, e As EventArgs) Handles btnnewIn.Click
        clearIn()
    End Sub
    Sub clearIn()
        ClsDTP(dtpEviDate)
        txtSeqIn.Text = ""
        cboRemarks.SelectedIndex = 0
        txtDetail.Text = ""
    End Sub
    Private Sub btnDelIn_Click(sender As Object, e As EventArgs) Handles btnDelIn.Click
        If Trim(dtpEviDate.Text.Replace("/", "")) = "" Then
            MsgBox("กรุณาเลือกรายการที่ต้องการลบ", MsgBoxStyle.Information)
            Exit Sub
        End If
        cSql = "Delete  pLegalInvestigate where ConID = '" & Trim(TxtConid.Text) & "' And InSeq= '" & txtSeqIn.Text & "' "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("ลบรายการเรียบร้อย", MsgBoxStyle.Information)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
        ListViewInvestigate()
        clearIn()
    End Sub

    Private Sub dgvInvestigate_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles btnopenin.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = btnopenin.CurrentRow.Index
        If chkDBNull(btnopenin.Rows(r).Cells(0).Value.ToString) <> "" Then
            dtpEviDate.Value = btnopenin.Rows(r).Cells(0).Value.ToString
        End If
        txtSeqIn.Text = btnopenin.Rows(r).Cells(1).Value.ToString
        cboRemarks.SelectedItem = btnopenin.Rows(r).Cells(2).Value.ToString
        txtDetail.Text = btnopenin.Rows(r).Cells(3).Value.ToString

    End Sub
    Private Sub ListViewInvestigate()
        Dim dtin As New DataTable
        cSql = "SELECT CONVERT(VARCHAR(10), DATEADD(yyyy,+543,InvEvidence), 103) as InvEvidence,InSeq"
        cSql &= ",InvRemark,InvDetail FROM pLegalInvestigate where ConId ='" & Trim(TxtConid.Text) & "' "
        dtin = modCommon.GetExecuteDataTable1(cSql)
        btnopenin.DataSource = dtin
        ModifyInvestigate()
    End Sub

    Private Sub ModifyInvestigate()
        btnopenin.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        btnopenin.Columns(0).HeaderText = "วันที่สืบทรัพย์"
        btnopenin.Columns(0).Width = 110
        btnopenin.Columns(0).Frozen = True
        btnopenin.Columns(1).HeaderText = "ครั้งที่"
        btnopenin.Columns(1).Width = 100
        btnopenin.Columns(2).HeaderText = "หมายเหตุ"
        btnopenin.Columns(2).Width = 100
        btnopenin.Columns(3).HeaderText = "รายละเอียด"
        btnopenin.Columns(3).Width = 200
    End Sub

    Private Sub btnExpense_Click(sender As Object, e As EventArgs) Handles btnExpense.Click
        Dim frm As New FrmExpenseDetail
        frm.txtconid.Text = TxtConid.Text
        frm.stepcourt = cboType.SelectedValue
        frm.stepstatus = cboSteps.SelectedValue
        frm.ShowDialog()
    End Sub
    Function calDateDiff(as_type As String, FromDate As String, ToDate As String) As String
        calDateDiff = DateDiff(as_type, Date2YMDD(FromDate), Date2YMDD(ToDate))
        asDiff = calDateDiff
    End Function
    Public Function Date2YMDD(as_date As String)
        Date2YMDD = Mid(as_date, 7, 4) & "/" & Mid(as_date, 4, 2) & "/" & Mid(as_date, 1, 2)
    End Function
    Public Function SaveCDBEng(as_DMYDate As String) As String
        Dim as_date As String = ""
        If as_DMYDate <> "" And Not IsDBNull(as_DMYDate) And Trim(Replace(as_DMYDate, "/", "")) <> "" And as_DMYDate <> "  /  /" Then
            as_date = Mid(as_DMYDate, 1, 2) & "/" & Mid(as_DMYDate, 4, 2) & "/" & (CDbl(Mid(as_DMYDate, 7, 4)) - 543)
        End If
        Return as_date
    End Function
    Private Sub checkDatecal()
        If dtpSaleDate.Checked = True Then
            If chk_Date(dtpSaleDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่ที่ขายทรัพย์ได้ อีกครั้ง", MsgBoxStyle.Information)
                dtpSaleDate.Focus()
                Exit Sub
            End If
        End If

        Dim pre_date As String = "" 'วันที่ส่งฟ้อง
        Dim ex_date As String = "" 'วันที่ล่าสุด
        Dim WaitToPay As Double = 0 'รอชำระ
        Dim Interes As Double = 0 'ดอกเบี้ยที่คำนวนได้
        Dim Inter As Double = 0 'ดอกเบี้ย%
        Dim Withdraw As Double = 0 'ค่าใช้จ่าย


        Dim asDate As Date
        Dim DayD As String = "0"
        cSql = "Select * from pLegalDetail where ConID ='" & TxtConid.Text & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtAmountRefund.Text = ShowNumber(chkDBNull(dt1.Rows(0).Item("AmountRefund")))
            If chkDBNull(dt1.Rows(0).Item("FSueDate")) <> "" Then
                pre_date = ChkHoliday(ShowDate(chkDBNull(dt1.Rows(0).Item("FSueDate"))))
                Inter = ChkNumber(chkDBNull(dt1.Rows(0).Item("Interestrate")))
                'pre_date = GetDateNow("DMY") 'วันที่ส่งฟ้อง
                asDate = GetDateEng(dtpSaleDate.Value.ToString("yyyyMMdd", engDateFormat)) 'วันที่ล่าสุด

                ex_date = asDate.ToString("dd/MM/yyyy", engDateFormat)
                DayD = calDateDiff("d", pre_date, ex_date)
                ''*********************Expense***************************''
                cSql = "Select sum(ExpWithdraw) as Withdraws  from pLegalExpense where ConID ='" & TxtConid.Text & "' and ExpFlag='1'"
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    Withdraw = ChkNumber(chkDBNull(dt2.Rows(0).Item("Withdraws")))
                End If
                ''************************************************''
                Dim Principle As String = ChkNumber(chkDBNull(dt1.Rows(0).Item("Principle")))
                Interes = ChkNumber(Principle) * (DayD / 365) * (Inter / 100)
                WaitToPay = ChkNumber(chkDBNull(dt1.Rows(0).Item("AmountRefund"))) + (Interes) + (Withdraw)
                txtWaitToPay.Text = ShowNumber(WaitToPay)
                InteresPrin = Interes + ChkNumber(chkDBNull(dt1.Rows(0).Item("Principle")))
            End If

        Else
            dt1.Dispose()
        End If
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
    Private Sub txtSalesAmount_LostFocus(sender As Object, e As EventArgs) Handles txtSalesAmount.LostFocus
        txtSalesAmount.Text = ShowNumber(txtSalesAmount.Text)
    End Sub
    Private Sub txtAmountRefund_LostFocus(sender As Object, e As EventArgs) Handles txtAmountRefund.LostFocus
        txtAmountRefund.Text = ShowNumber(txtAmountRefund.Text)
    End Sub
    Private Sub txtSalesAmount_TextChanged(sender As Object, e As EventArgs) Handles txtSalesAmount.TextChanged
        ' Sellcal()
        If dtpSaleDate.Checked = True Then
            'checkDatecal()
            'Sellcal()
        End If
        SellcalDebt()
    End Sub

    Private Sub txtWaitToPay_TextChanged(sender As Object, e As EventArgs) Handles txtWaitToPay.TextChanged
        If dtpSaleDate.Checked = True Then
            'checkDatecal()
            'Sellcal()
        End If
    End Sub

    Private Sub txtPayDebts_TextChanged(sender As Object, e As EventArgs) Handles txtPayDebts.TextChanged
        If dtpSaleDate.Checked = True Then
            'checkDatecal()
            'Sellcal()
            SellcalDebt()
        End If

    End Sub
    Private Sub Sellcal()
        If txtSalesAmount.Text <> "" And txtWaitToPay.Text <> "" And IsNumeric(txtSalesAmount.Text) And IsNumeric(txtWaitToPay.Text) Then
            txtPayDebts.Text = (ChkNumber(txtSalesAmount.Text) - ChkNumber(txtWaitToPay.Text)).ToString("#,##0.00")
        End If
    End Sub
    Private Sub SellcalDebt()
        'If txtAmountRefund.Text <> "" And txtSalesAmount.Text <> "" And IsNumeric(txtAmountRefund.Text) And IsNumeric(txtSalesAmount.Text) Then
        '    txtbalance.Text = (ChkNumber(txtAmountRefund.Text) - ChkNumber(txtSalesAmount.Text)).ToString("#,##0.00")
        'End If
    End Sub

    Private Sub txtbalance_LostFocus(sender As Object, e As EventArgs) Handles txtbalance.LostFocus
        txtbalance.Text = ShowNumber(txtbalance.Text)
    End Sub
    Private Sub txtPayDebts_LostFocus(sender As Object, e As EventArgs) Handles txtPayDebts.LostFocus
        txtPayDebts.Text = ShowNumber(txtPayDebts.Text)
    End Sub
    Private Sub mskSaleDate_LostFocus(sender As Object, e As EventArgs)
        'If Trim(mskSaleDate.Text.Replace("/", "")) <> "" Then
        '    checkDatecal()

        'End If
    End Sub
    Private Sub txtWaitToPay_LostFocus(sender As Object, e As EventArgs) Handles txtWaitToPay.LostFocus
        txtWaitToPay.Text = ShowNumber(txtWaitToPay.Text)
    End Sub

    Private Sub btnNewProp_Click(sender As Object, e As EventArgs) Handles btnNewProp.Click
        ListViewSaleProperty()
    End Sub

    Private Sub btndelprop_Click(sender As Object, e As EventArgs) Handles btndelprop.Click
        If dtpSaleDate.Checked = False Then
            MsgBox("กรุณาเลือกรายการที่ต้องการลบ", MsgBoxStyle.Information)
            Exit Sub
        End If
        cSql = "Delete  PLegalSaleProperty where ConID = '" & Trim(TxtConid.Text) & "' And SaleDate= '" _
            & GetDateEng(Trim(dtpSaleDate.Value.ToString("yyyyMMdd", engDateFormat))) & "' "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("ลบรายการเรียบร้อย", MsgBoxStyle.Information)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
        ListViewSaleProperty()
        clearSaleProperty()
    End Sub

    Private Sub btnSavesalePro_Click(sender As Object, e As EventArgs) Handles btnSavesalePro.Click
        If Trim(dtpSaleDate.Text.Replace("/", "")) <> "" Then
            If chk_Date(dtpSaleDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่ที่ขายทรัพย์ได้ อีกครั้ง", MsgBoxStyle.Information)
                dtpSaleDate.Focus()
                Exit Sub
            End If
        End If

        If cboBuyer.SelectedIndex = 0 Then
            MsgBox("กรุณาเลือก ผู้ชื่อ", MsgBoxStyle.Information)
            cboBuyer.Focus()
            Exit Sub
        End If
        cSql = " select *from  PLegalSaleProperty where ConID = '" & Trim(TxtConid.Text) & "' And SaleSeq= '" & Trim(saleseq) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If MessageBox.Show("คุณต้องการแก้ไขข้อมูลครั้งที่ " & txtSeqIn.Text & " ใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
                cSql = "Update  PLegalSaleProperty set "
                cSql &= " SaleBuyer = '" & Trim(cboBuyer.SelectedItem) & "',"
                cSql &= " AmountRefund = '" & ChkNumber(txtAmountRefund.Text) & "',"
                If dtpSaleDate.Checked = True Then
                    cSql &= " SaleDate='" & GetDateEng(Trim(dtpSaleDate.Value.ToString("yyyyMMdd", engDateFormat))) & " ',"
                Else
                    cSql &= " SaleDate='',"
                End If
                cSql &= " SalesAmount = '" & ChkNumber(txtSalesAmount.Text) & "',"
                cSql &= " PendingDebt = '" & ChkNumber(txtWaitToPay.Text) & "',"
                cSql &= " PayOffDebt = '" & ChkNumber(txtPayDebts.Text) & "',"
                cSql &= " BalanceDebt = '" & ChkNumber(txtbalance.Text) & "',"
                cSql &= " UpdateUser='" & Trim(cUserID) & "' ,"
                cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "' "
                cSql &= " WHERE  ConID ='" & TxtConid.Text & "' and SaleSeq= '" & Trim(saleseq) & "' "
            Else
                Exit Sub
            End If

        Else
            cSql = "Insert into PLegalSaleProperty (ConID,SaleSeq,SaleBuyer,SaleDate,AmountRefund,SalesAmount,PendingDebt ,PayOffDebt,BalanceDebt,CreateUser,CreateDate)  values ('" _
                   & Trim(TxtConid.Text) & "','" _
                   & Trim(saleseq) & "','" _
                   & Trim(cboBuyer.SelectedItem) & "', "
            If dtpSaleDate.Checked = True Then
                cSql &= " '" & GetDateEng(Trim(dtpSaleDate.Value.ToString("yyyyMMdd", engDateFormat))) & " ',"
            Else
                cSql &= " '',"
            End If

            cSql &= " '" & ChkNumber(txtAmountRefund.Text) & "','" _
                   & ChkNumber(txtSalesAmount.Text) & "','" _
                   & ChkNumber(txtWaitToPay.Text) & "','" _
                   & ChkNumber(txtPayDebts.Text) & "','" _
                   & ChkNumber(txtbalance.Text) & "','" _
                   & Trim(cUserID) & "','" _
                   & Trim(GetSaveDate()) & "') "
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            ListViewSaleProperty()
            clearSaleProperty()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If


    End Sub
    Sub clearSaleProperty()
        saleseq = GenSaleid()
        ClsDTP(dtpSaleDate)
        cboBuyer.SelectedIndex = 0
        ClsDTP(dtpSaleDate)
        txtSalesAmount.Text = ""
        txtWaitToPay.Text = ""
        txtPayDebts.Text = ""
        txtbalance.Text = ""
        txtAmountRefund.Text = ""
    End Sub
    Function GenSaleid()
        Dim sql As String
        Dim id As String = "1"
        sql = "select max(SaleSeq) as id FROM pLegalSaleProperty where ConID='" & Trim(TxtConid.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(sql)
        If dt1.Rows.Count > 0 Then
            If dt1.Rows(0).Item(0).ToString = "" Then
                id = "1"
            Else
                id = CDbl(dt1.Rows(0).Item(0).ToString) + 1
            End If
        End If
        Return id
    End Function
    Private Sub ListViewSaleProperty()
        clearSaleProperty()
        Dim dtin As New DataTable

        cSql = "SELECT Case WHEN SaleDate = '' OR SaleDate IS NULL  THEN SaleDate ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,SaleDate), 103) END as TranDate"
        cSql &= ",SaleBuyer,AmountRefund, SalesAmount, PendingDebt, PayOffDebt, BalanceDebt,SaleSeq FROM PLegalSaleProperty where ConId ='" & Trim(TxtConid.Text) & "' "
        dtin = modCommon.GetExecuteDataTable1(cSql)
        dgvSaleProperty.DataSource = dtin
        ModifySaleProperty()
    End Sub

    Private Sub ModifySaleProperty()
        dgvSaleProperty.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvSaleProperty.Columns(0).HeaderText = "วันที่ที่ขายทรัพย์ได้"
        dgvSaleProperty.Columns(0).Width = 135
        dgvSaleProperty.Columns(0).Frozen = True
        dgvSaleProperty.Columns(1).HeaderText = "ผู้ชื้อ"
        dgvSaleProperty.Columns(1).Width = 100
        dgvSaleProperty.Columns(1).Frozen = True
        dgvSaleProperty.Columns(2).HeaderText = "ยอดหนี้ตามคำพิพากษา"
        dgvSaleProperty.Columns(2).Width = 170
        dgvSaleProperty.Columns(2).DefaultCellStyle.Format = "N2"
        dgvSaleProperty.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvSaleProperty.Columns(3).HeaderText = "ราคายอดเงินที่ขายได้"
        dgvSaleProperty.Columns(3).Width = 170
        dgvSaleProperty.Columns(3).DefaultCellStyle.Format = "N2"
        dgvSaleProperty.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvSaleProperty.Columns(4).HeaderText = "ยอดหนี้รอชำระรวม"
        dgvSaleProperty.Columns(4).Width = 170
        dgvSaleProperty.Columns(4).DefaultCellStyle.Format = "N2"
        dgvSaleProperty.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvSaleProperty.Columns(5).HeaderText = "รับชำระหนี้ได้"
        dgvSaleProperty.Columns(5).Width = 170
        dgvSaleProperty.Columns(5).DefaultCellStyle.Format = "N2"
        dgvSaleProperty.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvSaleProperty.Columns(6).HeaderText = "ยอดหนี้คงเหลือ"
        dgvSaleProperty.Columns(6).Width = 170
        dgvSaleProperty.Columns(6).DefaultCellStyle.Format = "N2"
        dgvSaleProperty.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvSaleProperty.Columns(7).Visible = False
    End Sub

    Private Sub ddgvSaleProperty_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSaleProperty.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvSaleProperty.CurrentRow.Index
        'mskSaleDate.Enabled = False
        If chkDBNull(dgvSaleProperty.Rows(r).Cells(0).Value.ToString) <> "" Then
            dtpSaleDate.Value = dgvSaleProperty.Rows(r).Cells(0).Value.ToString
        Else
            ClsDTP(dtpSaleDate)
        End If
        cboBuyer.SelectedItem = dgvSaleProperty.Rows(r).Cells(1).Value.ToString
        txtAmountRefund.Text = ShowNumber(dgvSaleProperty.Rows(r).Cells(2).Value.ToString)
        txtSalesAmount.Text = ShowNumber(dgvSaleProperty.Rows(r).Cells(3).Value.ToString)
        txtWaitToPay.Text = ShowNumber(dgvSaleProperty.Rows(r).Cells(4).Value.ToString)
        txtPayDebts.Text = ShowNumber(dgvSaleProperty.Rows(r).Cells(5).Value.ToString)
        txtbalance.Text = ShowNumber(dgvSaleProperty.Rows(r).Cells(6).Value.ToString)
        saleseq = Trim(dgvSaleProperty.Rows(r).Cells(7).Value.ToString)
    End Sub

    Private Sub txtPayDebts_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtWaitToPay.KeyPress, txtSalesAmount.KeyPress, txtPayDebts.KeyPress, txtbalance.KeyPress, txtAmountRefund.KeyPress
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


    Private Sub txtAmountRefund_Enter(sender As Object, e As EventArgs) Handles txtWaitToPay.Enter, txtSalesAmount.Enter, txtPayDebts.Enter, txtbalance.Enter, txtAmountRefund.Enter
        'SendKeys.Send("{Tab}")
    End Sub

    Private Sub txtAmountRefund_KeyDown(sender As Object, e As KeyEventArgs) Handles txtWaitToPay.KeyDown, txtSalesAmount.KeyDown, txtPayDebts.KeyDown, txtbalance.KeyDown, txtAmountRefund.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub txtCostEstCompany_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCostEstExecution.KeyDown, txtCostEstCompany.KeyDown, txtCostEstCentral.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub btnFile_Click(sender As Object, e As EventArgs)
        FrmUploadFile.constatus = statusN
        FrmUploadFile.conid = TxtConid.Text
        FrmUploadFile.conRemark = txtAmtDebtBalance.Text
        FrmUploadFile.Show()
    End Sub
    Private Sub uploadfile()
        FrmUploadFile.constatus = statusN
        FrmUploadFile.conid = TxtConid.Text
        FrmUploadFile.conRemark = txtSeqIn.Text
        FrmUploadFile.Show()
    End Sub


    Private Sub dgvfile_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvfile.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvfile.CurrentRow.Index
        fileid = dgvfile.Rows(r).Cells(1).Value.ToString
        fileName = dgvfile.Rows(r).Cells(5).Value.ToString
        txtAmtDebtBalance.Text = ShowNumber(dgvfile.Rows(r).Cells(6).Value.ToString)

        If fileName = "" Then
            MessageBox.Show("กรุณาเลือกรายการที่ต้องการเปิดไฟล์", "ยืนยัน", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If e.ColumnIndex = 0 Then
            If MessageBox.Show("คุณต้องการเปิดไฟล์ข้อมูลใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Dim grid = DirectCast(sender, DataGridView)
                If grid.Columns(e.ColumnIndex).Name = "openfile" Then
                    If System.IO.File.Exists(openFileDoc & "/" & ConfileID & "/" & fileName) = False Then
                        MessageBox.Show("ไม่พบไฟล์ กรุณาเลือกรายการใหม่", "ยืนยัน", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                End If
                Process.Start(IO.Path.Combine(openFileDoc & "/" & ConfileID & "/", fileName))
            End If

        End If
    End Sub
    Public Sub RefreshListViewfile()

        dgvfile.DataSource = Nothing
        dgvfile.Refresh()
        dgvfile.Columns.Clear()

        ConfileID = TxtConid.Text
        Dim location As Integer = InStr(ConfileID, "/")
        If location <> 0 Then
            ConfileID = ConfileID.Replace("/", "")
        Else
            ConfileID = ConfileID
        End If
        cSql = " SELECT fileId"
        cSql &= " ,fileCon"
        cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,fileDate), 103) as fileDate"
        cSql &= " ,fileStatus,filenames,Remark,fileFlag From pLegalFile "
        cSql &= " where fileCon='" & Trim(ConfileID) & "' and fileStatus ='" & Trim(statusN) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvfile.DataSource = dt1
        dgvfile.AutoGenerateColumns = True
        dgvfile.DataSource = dt1
        dgvfile.ClearSelection()
        modifyfile()
        dgvfile.AutoGenerateColumns = False

        Dim imgedit As New DataGridViewImageColumn()
        imgedit.HeaderText = "เปิดไฟล์"
        imgedit.Width = 80
        imgedit.Name = "openfile"
        imgedit.Image = My.Resources.folder
        'imgedit.UseColumnTextForButtonValue = True
        dgvfile.Columns.Insert(0, imgedit)

    End Sub

    Sub modifyfile()
        dgvfile.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvfile.Columns(0).HeaderText = "รหัสไฟล์"
        dgvfile.Columns(0).Width = 110
        dgvfile.Columns(0).Visible = False
        dgvfile.Columns(1).HeaderText = "เลขที่สัญญา"
        dgvfile.Columns(1).Width = 100
        dgvfile.Columns(1).Visible = False
        dgvfile.Columns(2).HeaderText = "วันที่อัพโหลดไฟล์"
        dgvfile.Columns(2).Width = 135
        dgvfile.Columns(3).Visible = False
        dgvfile.Columns(4).HeaderText = "ชื่อไฟล์"
        dgvfile.Columns(4).Width = 300
        dgvfile.Columns(5).HeaderText = "ยอดที่ได้"
        dgvfile.Columns(5).Width = 100
        dgvfile.Columns(5).DefaultCellStyle.Format = "N2"
        dgvfile.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvfile.Columns(6).Visible = False


    End Sub

    Private Sub btnfileIn_Click(sender As Object, e As EventArgs)
        If FrmUploadFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            uploadfile()
        End If
    End Sub

    Private Sub btnInOpen_Click(sender As Object, e As EventArgs)
        If FrmOpenFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmOpenFile.constatus = statusN
            FrmOpenFile.conid = TxtConid.Text
            FrmOpenFile.conRemark = txtSeqIn.Text
            FrmOpenFile.Show()
        End If
    End Sub

    Private Sub btnConfiupload_Click(sender As Object, e As EventArgs)
        If FrmUploadFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmUploadFile.constatus = statusN
            FrmUploadFile.conid = TxtConid.Text
            If statusN = "30" Then
                FrmUploadFile.conRemark = txtAmtDebtBalance.Text
            ElseIf statusN = "10" Then
                FrmUploadFile.conRemark = txtSeqIn.Text
            Else
                FrmUploadFile.conRemark = ""
            End If
            FrmUploadFile.Show()
        End If
    End Sub

    Private Sub btnConfiOpen_Click(sender As Object, e As EventArgs)
        If FrmOpenFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmOpenFile.constatus = statusN
            FrmOpenFile.conid = TxtConid.Text
            FrmOpenFile.conRemark = txtSeqIn.Text
            FrmOpenFile.Show()
        End If
    End Sub
    Private Sub btnUploadfile_Click(sender As Object, e As EventArgs) Handles btnUploadfile.Click
        If FrmUploadFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmUploadFile.constatus = statusN
            FrmUploadFile.conid = TxtConid.Text
            FrmUploadFile.concourt = statusType
            If cboSteps.SelectedValue = "30" Then
                FrmUploadFile.conRemark = txtAmtDebtBalance.Text
            Else
                FrmUploadFile.conRemark = ""
            End If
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
            If cboSteps.SelectedValue = "30" Then
                FrmUploadFile.conRemark = txtAmtDebtBalance.Text
            Else
                FrmUploadFile.conRemark = ""
            End If
            FrmOpenFile.Show()
        End If
    End Sub

    Public Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        RefreshListViewfile()
    End Sub

    Private Sub dtpExSeizureDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpExSeizureDate.ValueChanged
        DatePickerYear(dtpExSeizureDate)
    End Sub
    Private Sub dtpExSeizureDate_MouseDown(sender As Object, e As EventArgs) Handles dtpExSeizureDate.MouseDown
        If dtpExSeizureDate.Checked = False Then ClsDTP(dtpExSeizureDate)
    End Sub
    Private Sub dtpExecutionDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpExecutionDate.ValueChanged
        DatePickerYear(dtpExecutionDate)
    End Sub
    Private Sub dtpExecutionDate_MouseDown(sender As Object, e As EventArgs) Handles dtpExecutionDate.MouseDown
        If dtpExecutionDate.Checked = False Then ClsDTP(dtpExecutionDate)
    End Sub

    Private Sub dtpEviDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpEviDate.ValueChanged
        DatePickerYear(dtpEviDate)
    End Sub

    Private Sub dtpSeizureDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSeizureDate.ValueChanged
        DatePickerYear(dtpSeizureDate)
    End Sub
    Private Sub dtpSeizureDate_MouseDown(sender As Object, e As EventArgs) Handles dtpSeizureDate.MouseDown
        If dtpSeizureDate.Checked = False Then ClsDTP(dtpSeizureDate)
    End Sub
    Private Sub dtpAuctionDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpAuctionDate.ValueChanged
        DatePickerYear(dtpAuctionDate)
    End Sub
    Private Sub dtpAuctionDate_MouseDown(sender As Object, e As EventArgs) Handles dtpAuctionDate.MouseDown
        If dtpAuctionDate.Checked = False Then ClsDTP(dtpAuctionDate)
    End Sub
    Private Sub dtpAuctionTranDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpAuctionTranDate.ValueChanged
        DatePickerYear(dtpAuctionTranDate)
    End Sub
    Private Sub dtpAuctionTranDate_MouseDown(sender As Object, e As EventArgs) Handles dtpAuctionTranDate.MouseDown
        If dtpAuctionTranDate.Checked = False Then ClsDTP(dtpAuctionTranDate)

    End Sub

    Private Sub dtpSaleDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSaleDate.ValueChanged
        DatePickerYear(dtpSaleDate)
    End Sub


    Private Sub dtpEviDate_MouseDown(sender As Object, e As MouseEventArgs) Handles dtpEviDate.MouseDown
        If dtpEviDate.Checked = False Then ClsDTP(dtpEviDate)
    End Sub


    Private Sub dtpSaleDate_MouseDown(sender As Object, e As MouseEventArgs) Handles dtpSaleDate.MouseDown
        If dtpSaleDate.Checked = False Then ClsDTP(dtpSaleDate)
    End Sub

    Sub clearOther()
        ClsDTP(dtpTranDate)
        cboProcessStep.SelectedIndex = 0
        txtOtherDetail.Text = ""
    End Sub
    Private Sub btnnewother_Click(sender As Object, e As EventArgs) Handles btnnewother.Click
        clearOther()
    End Sub

    Private Sub btnDelother_Click(sender As Object, e As EventArgs) Handles btnDelother.Click
        If dtpTranDate.Checked = False Then
            MsgBox("กรุณาเลือกรายการที่ต้องการลบ", MsgBoxStyle.Information)
            Exit Sub
        End If
        cSql = "Delete  pLeagalOtherLaw where ConID = '" & Trim(TxtConid.Text) & "' And Process= '" & cboProcessStep.SelectedValue & "' "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("ลบรายการเรียบร้อย", MsgBoxStyle.Information)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
        ListViewOther()
        clearOther()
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
        cSql = " select *from  pLeagalOtherLaw where ConID = '" & Trim(TxtConid.Text) & "' And Process= '" & cboProcessStep.SelectedValue & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cSql = " update pLeagalOtherLaw set"
            If dtpTranDate.Checked = True Then
                cSql &= " TranDate='" & GetDateEng(Trim(dtpTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "' ,"
            Else
                cSql &= " TranDate='' ,"
            End If
            cSql &= " BkcDetail='" & Trim(txtOtherDetail.Text) & "' ,"
            cSql &= " UpdateUser='" & Trim(cUserID) & "' ,"
            cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "' "
            cSql &= " WHERE ConID='" & Trim(TxtConid.Text) & "' and Process= '" & cboProcessStep.SelectedValue & "' "
        Else
            cSql = "Insert into pLeagalOtherLaw (ConId,Process,TranDate,BkcDetail,CreateUser,CreateDate)  values ('" _
                   & Trim(TxtConid.Text) & "','" _
                   & Trim(cboProcessStep.SelectedValue) & "',"
            If dtpTranDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "' ,"
            Else
                cSql &= "'' ,"
            End If
            cSql &= "'" & Trim(txtOtherDetail.Text) & "','" _
                   & Trim(cUserID) & "','" _
                   & Trim(GetSaveDate()) & "') "
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            ListViewOther()
            clearOther()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub
    Private Sub ListViewOther()
        Dim dtin As New DataTable
        cSql = "SELECT CONVERT(VARCHAR(10), DATEADD(yyyy,+543,TranDate), 103) as BkcDate"
        cSql &= ",Process,LgFlowName,BkcDetail "
        cSql &= " FROM pLeagalOtherLaw LEFT OUTER JOIN mLegalStep ON pLeagalOtherLaw.Process = mLegalStep.LgFlowID"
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
    Private Sub dgvOther_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvOther.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvOther.CurrentRow.Index
        dtpTranDate.Value = dgvOther.Rows(r).Cells(0).Value.ToString
        cboProcessStep.SelectedValue = dgvOther.Rows(r).Cells(1).Value.ToString
        txtOtherDetail.Text = dgvOther.Rows(r).Cells(3).Value.ToString
    End Sub

    Private Sub dtpTranDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpTranDate.ValueChanged
        DatePickerYear(dtpTranDate)
    End Sub
    Private Sub dtpTranDate_MouseDown(sender As Object, e As EventArgs) Handles dtpTranDate.MouseDown
        If dtpTranDate.Checked = False Then ClsDTP(dtpTranDate)
    End Sub

    Private Sub btnFlowDetail_Click(sender As Object, e As EventArgs) Handles btnFlowDetail.Click
        Dim frm As New FrmFlowDetail
        frm.ConID = TxtConid.Text
        frm.statusN = cboSteps.SelectedValue
        frm.ShowDialog()
    End Sub

    Private Sub dtpAuctionTranDate_MouseDown(sender As Object, e As MouseEventArgs) Handles dtpAuctionTranDate.MouseDown

    End Sub
    Private Sub btnsavedetail_Click(sender As Object, e As EventArgs) Handles btnsavedetail.Click
        If Trim(txtday.Text) = "" Then
            MsgBox("กรุณากรอกนัดที่", MsgBoxStyle.Information)
            txtday.Focus()
            Exit Sub
        End If
        If Trim(dtpDateMatch.Text) = "" Then
            MsgBox("กรุณากรอกวัน / เดือน / ปี นัดที่", MsgBoxStyle.Information)
            dtpDateMatch.Focus()
            Exit Sub
        End If
        If Trim(txtAuctionSeq.Text) = "" Then
            MsgBox("กรุณากรอกครั้งที่", MsgBoxStyle.Information)
            txtAuctionSeq.Focus()
            Exit Sub
        End If
        If Trim(dtpAuctionTranDate.Text) = "" Then
            MsgBox("กรุณากรอกวันที่ทำรายการ", MsgBoxStyle.Information)
            dtpAuctionTranDate.Focus()
            Exit Sub
        End If
        SaveSalesDetails()
    End Sub
    Public Sub SaveSalesDetails()
        cSql = "select * from  pLegalSalesDetails  where  ConID ='" & TxtConid.Text & "'
                    and MatchId='" & Trim(txtday.Text) & "'  and Seq='" & Trim(txtAuctionSeq.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "Insert into pLegalSalesDetails (ConId, MatchId, Seq, DateMatch, TranDate, AuctionDate, AuctionDeposit, AuctionValue"
            cSql &= " ,AuctionPlace, AuctionDetail, CreateUser, CreateDate
                      , OutsCollatDep, ReCollatDep, AppraiPriceLegal, AssetsPrice, AssetsOfficial"
            cSql &= ")"
            cSql &= "  values ("
            cSql &= "'" & Trim(TxtConid.Text) & "',"
            cSql &= "'" & Trim(txtday.Text) & "',"
            cSql &= "'" & Trim(txtAuctionSeq.Text) & "',"
            If dtpDateMatch.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpDateMatch.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            If dtpAuctionTranDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpAuctionTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            If dtpAuctionTranDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpAuctionDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & Trim(ChkNumber(txtAuctionDeposit.Text)) & "',"
            cSql &= "'" & Trim(ChkNumber(txtAuctionValue.Text)) & "',"
            cSql &= "'" & Trim(txtAuctionPlace.Text) & "',"
            cSql &= "'" & Trim(txtAuPublicDetail.Text) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(GetSaveDate()) & "',"
            cSql &= "'" & Trim(ChkNumber(txtOutsCollatDep.Text)) & "',"
            cSql &= "'" & Trim(ChkNumber(txtReCollatDep.Text)) & "',"
            cSql &= "'" & Trim(ChkNumber(txtAppraiPriceLegal.Text)) & "',"
            cSql &= "'" & Trim(ChkNumber(txtAssetsPrice.Text)) & "',"
            cSql &= "'" & Trim(ChkNumber(txtAssetsOfficial.Text)) & "'"
            cSql &= ")"
        Else
            cSql = " update pLegalSalesDetails set "
            If dtpDateMatch.Checked = True Then
                cSql &= " DateMatch='" & GetDateEng(Trim(dtpDateMatch.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= " DateMatch='',"
            End If
            If dtpAuctionTranDate.Checked = True Then
                cSql &= " TranDate='" & GetDateEng(Trim(dtpAuctionTranDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= " TranDate='',"
            End If
            If dtpAuctionDate.Checked = True Then
                cSql &= " AuctionDate='" & GetDateEng(Trim(dtpAuctionDate.Value.ToString("yyyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= " AuctionDate='',"
            End If
            cSql &= " AuctionDeposit='" & Trim(ChkNumber(txtAuctionDeposit.Text)) & "',"
            cSql &= " AuctionValue='" & Trim(ChkNumber(txtAuctionValue.Text)) & "',"
            cSql &= " AuctionPlace='" & Trim(txtAuctionPlace.Text) & "',"
            cSql &= " AuctionDetail='" & Trim(txtAuPublicDetail.Text) & "',"
            cSql &= " UpdateUser='" & Trim(cUserID) & "',"
            cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "',"
            cSql &= " OutsCollatDep = '" & Trim(ChkNumber(txtOutsCollatDep.Text)) & "',"
            cSql &= " ReCollatDep = '" & Trim(ChkNumber(txtReCollatDep.Text)) & "',"
            cSql &= " AppraiPriceLegal = '" & Trim(ChkNumber(txtAppraiPriceLegal.Text)) & "',"
            cSql &= " AssetsPrice = '" & Trim(ChkNumber(txtAssetsPrice.Text)) & "',"
            cSql &= " AssetsOfficial = '" & Trim(ChkNumber(txtAssetsOfficial.Text)) & "'"
            cSql &= " WHERE ConID='" & Trim(TxtConid.Text) & "' and MatchId='" & Trim(txtday.Text) & "' 
                          AND Seq='" & Trim(txtAuctionSeq.Text) & "' "
        End If
        dt1.Dispose()
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            showSaleDetail()
            cleartextsell()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub
    Private Sub showSaleDetail()
        Dim dtsele As New DataTable
        cSql = "select MatchId, Seq
                    ,CASE WHEN DateMatch = '' OR DateMatch IS NULL THEN '' 
                        else CONVERT(VARCHAR(10), DATEADD(yyyy,+543,DateMatch), 103)   end MDate  
                    ,CASE WHEN TranDate = '' OR TranDate IS NULL THEN '' 
                        else CONVERT(VARCHAR(10), DATEADD(yyyy,+543,TranDate), 103)   end TDate 
                    ,CASE WHEN AuctionDate = '' OR AuctionDate IS NULL THEN '' 
                        else CONVERT(VARCHAR(10), DATEADD(yyyy,+543,AuctionDate), 103)   end ADate
                    , AuctionDeposit, AuctionValue, AuctionPlace, AuctionDetail 
                , OutsCollatDep, ReCollatDep, AppraiPriceLegal, AssetsPrice, AssetsOfficial
                from pLegalSalesDetails"
        cSql &= " Where ConId='" & TxtConid.Text & "' order by MatchId,Seq "
        dtsele = modCommon.GetExecuteDataTable1(cSql)
        dgvMatch.DataSource = dtsele
        dtsele.Dispose()
        modifySale()
    End Sub
    Sub modifySale()
        dgvMatch.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvMatch.Columns(0).HeaderText = "นัดที่"
        dgvMatch.Columns(0).Width = 65
        dgvMatch.Columns(0).Frozen = True
        dgvMatch.Columns(1).HeaderText = "ครั้งที่"
        dgvMatch.Columns(1).Width = 65
        dgvMatch.Columns(1).Frozen = True
        dgvMatch.Columns(2).HeaderText = "วันที่นัด"
        dgvMatch.Columns(2).Width = 90
        dgvMatch.Columns(2).Frozen = True
        dgvMatch.Columns(3).HeaderText = "วันที่ทำรายการ"
        dgvMatch.Columns(3).Width = 115
        dgvMatch.Columns(4).HeaderText = "วันที่ขายทอดตลาด"
        dgvMatch.Columns(4).Width = 135
        dgvMatch.Columns(5).HeaderText = "วางเงินประกัน"
        dgvMatch.Columns(5).Width = 120
        dgvMatch.Columns(5).DefaultCellStyle.Format = "N2"
        dgvMatch.Columns(5).Visible = False
        dgvMatch.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvMatch.Columns(6).HeaderText = "มูลค่าการขายทอดตลาด"
        dgvMatch.Columns(6).Width = 160
        dgvMatch.Columns(6).DefaultCellStyle.Format = "N2"
        dgvMatch.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvMatch.Columns(7).HeaderText = "สถานที่ขายทอดตลาด"
        dgvMatch.Columns(7).Width = 150
        dgvMatch.Columns(8).HeaderText = "รายละเอียด"
        dgvMatch.Columns(8).Width = 250
        dgvMatch.Columns(9).HeaderText = "บุคคลภายนอกวางเงินหลักประกัน"
        dgvMatch.Columns(9).Width = 220
        dgvMatch.Columns(9).DefaultCellStyle.Format = "N2"
        dgvMatch.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvMatch.Columns(10).HeaderText = "ผู้รับจำนองวางเงินหลักประกัน"
        dgvMatch.Columns(10).Width = 190
        dgvMatch.Columns(10).DefaultCellStyle.Format = "N2"
        dgvMatch.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvMatch.Columns(11).HeaderText = "ราคาประเมินของเจ้าพนักงาน"
        dgvMatch.Columns(11).Width = 190
        dgvMatch.Columns(11).DefaultCellStyle.Format = "N2"
        dgvMatch.Columns(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvMatch.Columns(12).Visible = False
        dgvMatch.Columns(13).Visible = False

    End Sub
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        cleartextsell()
        showSaleDetail()
    End Sub
    Sub cleartextsell()
        ClsDTP(dtpDateMatch)
        ClsDTP(dtpAuctionTranDate)
        ClsDTP(dtpAuctionDate)

        DatePickerYear(dtpDateMatch)
        DatePickerYear(dtpAuctionTranDate)
        DatePickerYear(dtpAuctionDate)
        txtday.Text = ""
        txtAuctionSeq.Text = ""
        txtAuctionValue.Text = ""
        txtAuctionDeposit.Text = ""
        txtAuctionPlace.Text = ""
        txtAuPublicDetail.Text = ""
        txtOutsCollatDep.Text = ""
        txtReCollatDep.Text = ""
        txtAppraiPriceLegal.Text = ""
        txtAssetsPrice.Text = ""
        txtAssetsOfficial.Text = ""

    End Sub
    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(TxtConid.Text) = "" And Trim(txtday.Text) = "" And Trim(txtAuctionSeq.Text) = "" Then Exit Sub

        cSql = " select *from pLegalSalesDetails where ConID ='" & Trim(TxtConid.Text) & "'
                     and MatchId='" & Trim(txtday.Text) & "'  and Seq='" & Trim(txtAuctionSeq.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("คุณต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "SELECT *FROM pLegalSalesDetails where ConId='" & Trim(TxtConid.Text) & "' 
                            and MatchId='" & Trim(txtday.Text) & "'  and Seq='" & Trim(txtAuctionSeq.Text) & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cSql = "delete pLegalSalesDetails where ConId='" & Trim(TxtConid.Text) & "' 
                               and MatchId='" & Trim(txtday.Text) & "'  and Seq='" & Trim(txtAuctionSeq.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                    If cErrMsg = "" Then
                        MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                        showSaleDetail()
                        cleartextsell()
                    Else
                        MsgBox(cErrMsg, MsgBoxStyle.Critical)
                    End If
                End If
            End If
        End If
        dt1.Dispose()
    End Sub

    Private Sub dtpDateMatch_ValueChanged(sender As Object, e As EventArgs) Handles dtpDateMatch.ValueChanged
        DatePickerYear(dtpDateMatch)
    End Sub

    Private Sub dgvMatch_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMatch.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvMatch.CurrentRow.Index
        txtday.Text = chkDBNull(dgvMatch.Rows(r).Cells(0).Value.ToString)
        txtAuctionSeq.Text = chkDBNull(dgvMatch.Rows(r).Cells(1).Value.ToString)
        If chkDBNull(dgvMatch.Rows(r).Cells(2).Value.ToString) <> "" Then
            dtpDateMatch.Checked = True
            dtpDateMatch.Value = dgvMatch.Rows(r).Cells(2).Value.ToString
        Else
            ClsDTP(dtpDateMatch)
        End If
        If chkDBNull(dgvMatch.Rows(r).Cells(3).Value.ToString) <> "" Then
            dtpAuctionTranDate.Checked = True
            dtpAuctionTranDate.Value = dgvMatch.Rows(r).Cells(3).Value.ToString
        Else
            ClsDTP(dtpAuctionTranDate)
        End If
        If chkDBNull(dgvMatch.Rows(r).Cells(4).Value.ToString) <> "" Then
            dtpAuctionDate.Checked = True
            dtpAuctionDate.Value = dgvMatch.Rows(r).Cells(4).Value.ToString
        Else
            ClsDTP(dtpAuctionDate)
        End If
        txtAuctionDeposit.Text = ShowNumber(chkDBNull(dgvMatch.Rows(r).Cells(5).Value.ToString))
        txtAuctionValue.Text = ShowNumber(chkDBNull(dgvMatch.Rows(r).Cells(6).Value.ToString))
        txtAuctionPlace.Text = chkDBNull(dgvMatch.Rows(r).Cells(7).Value.ToString)
        txtAuPublicDetail.Text = chkDBNull(dgvMatch.Rows(r).Cells(8).Value.ToString)

        txtOutsCollatDep.Text = ShowNumber(chkDBNull(dgvMatch.Rows(r).Cells(9).Value.ToString))
        txtReCollatDep.Text = ShowNumber(chkDBNull(dgvMatch.Rows(r).Cells(10).Value.ToString))
        txtAppraiPriceLegal.Text = ShowNumber(chkDBNull(dgvMatch.Rows(r).Cells(11).Value.ToString))
        txtAssetsPrice.Text = ShowNumber(chkDBNull(dgvMatch.Rows(r).Cells(12).Value.ToString))
        txtAssetsOfficial.Text = ShowNumber(chkDBNull(dgvMatch.Rows(r).Cells(13).Value.ToString))
    End Sub

    Private Sub txtday_KeyDown(sender As Object, e As KeyEventArgs) Handles txtday.KeyDown, txtAuctionValue.KeyDown,
            txtAuctionSeq.KeyDown, txtAuctionPlace.KeyDown, txtAuctionDeposit.KeyDown, dtpDateMatch.KeyDown _
            , dtpAuctionTranDate.KeyDown, dtpAuctionDate.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub cboType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged
        If cboType.SelectedIndex > 0 Then
            statusType = cboType.SelectedValue
            showsteps()
            showProcess()
        End If
    End Sub

    Private Sub txtDebtNo_KeyPress(sender As Object, e As KeyPressEventArgs)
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

    Private Sub txtAmtJudgmentDebt_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub txtAmtDebtBalance_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub dtpEviction_ValueChanged(sender As Object, e As EventArgs) Handles dtpEviction.ValueChanged
        DatePickerYear(dtpEviction)
    End Sub
    Private Sub dtpEviction_MouseDown(sender As Object, e As EventArgs) Handles dtpEviction.MouseDown
        If dtpEviction.Checked = False Then ClsDTP(dtpEviction)
    End Sub
    Private Sub dtpEvictionClose_ValueChanged(sender As Object, e As EventArgs) Handles dtpEvictionClose.ValueChanged
        DatePickerYear(dtpEvictionClose)
    End Sub
    Private Sub dtpEvictionClose_MouseDown(sender As Object, e As EventArgs) Handles dtpEvictionClose.MouseDown
        If dtpEvictionClose.Checked = False Then ClsDTP(dtpEvictionClose)
    End Sub
    Private Sub dtpEvictionDue_ValueChanged(sender As Object, e As EventArgs) Handles dtpEvictionDue.ValueChanged
        DatePickerYear(dtpEvictionDue)
    End Sub
    Private Sub dtpEvictionDue_MouseDown(sender As Object, e As EventArgs) Handles dtpEvictionDue.MouseDown
        If dtpEvictionDue.Checked = False Then ClsDTP(dtpEvictionDue)
    End Sub
    Private Sub dtpPossession_ValueChanged(sender As Object, e As EventArgs) Handles dtpPossession.ValueChanged
        DatePickerYear(dtpPossession)
    End Sub
    Private Sub dtpPossession_MouseDown(sender As Object, e As EventArgs) Handles dtpPossession.MouseDown
        If dtpPossession.Checked = False Then ClsDTP(dtpPossession)
    End Sub

    Private Sub txtAmtDebtBalance_KeyDown_1(sender As Object, e As KeyEventArgs) Handles txtPayOf.KeyDown, txtAmtTotalDebt.KeyDown, txtAmtJudgmentDebt.KeyDown, txtAmtInterest.KeyDown, txtAmtDebtBalance.KeyDown, txtAmtAttorneyFee.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub txtAmtDebtBalance_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmtDebtBalance.KeyPress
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

    Private Sub txtAmtAttorneyFee_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmtAttorneyFee.KeyPress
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

    Private Sub txtAmtInterest_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmtInterest.KeyPress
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

    Private Sub txtAmtTotalDebt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmtTotalDebt.KeyPress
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

    Private Sub txtAmtJudgmentDebt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmtJudgmentDebt.KeyPress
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

    Private Sub txtAmtJudgmentDebt_LostFocus(sender As Object, e As EventArgs) Handles txtAmtJudgmentDebt.LostFocus
        txtAmtJudgmentDebt.Text = ShowNumber(txtAmtJudgmentDebt.Text)
    End Sub

    Private Sub txtAmtAttorneyFee_LostFocus(sender As Object, e As EventArgs) Handles txtAmtAttorneyFee.LostFocus
        txtAmtAttorneyFee.Text = ShowNumber(txtAmtAttorneyFee.Text)
    End Sub

    Private Sub txtAmtInterest_LostFocus(sender As Object, e As EventArgs) Handles txtAmtInterest.LostFocus
        txtAmtInterest.Text = ShowNumber(txtAmtInterest.Text)
    End Sub

    Private Sub txtAmtTotalDebt_LostFocus(sender As Object, e As EventArgs) Handles txtAmtTotalDebt.LostFocus
        txtAmtTotalDebt.Text = ShowNumber(txtAmtTotalDebt.Text)
    End Sub

    Private Sub txtAmtDebtBalance_LostFocus(sender As Object, e As EventArgs) Handles txtAmtDebtBalance.LostFocus
        txtAmtDebtBalance.Text = ShowNumber(txtAmtDebtBalance.Text)
    End Sub

    Private Sub dtpPetitioner_ValueChanged(sender As Object, e As EventArgs) Handles dtpPetitioner.ValueChanged
        DatePickerYear(dtpPetitioner)
    End Sub
    Private Sub dtpPetitioner_MouseDown(sender As Object, e As EventArgs) Handles dtpPetitioner.MouseDown
        If dtpPetitioner.Checked = False Then ClsDTP(dtpPetitioner)
    End Sub
    Private Sub dtpProtest_ValueChanged(sender As Object, e As EventArgs) Handles dtpProtest.ValueChanged
        DatePickerYear(dtpProtest)
    End Sub
    Private Sub dtpProtest_MouseDown(sender As Object, e As EventArgs) Handles dtpProtest.MouseDown
        If dtpProtest.Checked = False Then ClsDTP(dtpProtest)
    End Sub
    Private Sub dtpcourtIng_ValueChanged(sender As Object, e As EventArgs) Handles dtpcourtIng.ValueChanged
        DatePickerYear(dtpcourtIng)
    End Sub
    Private Sub dtpcourtIng_MouseDown(sender As Object, e As EventArgs) Handles dtpcourtIng.MouseDown
        If dtpcourtIng.Checked = False Then ClsDTP(dtpcourtIng)
    End Sub


    Private Sub dtpBailiff_ValueChanged(sender As Object, e As EventArgs) Handles dtpBailiff.ValueChanged
        DatePickerYear(dtpBailiff)
    End Sub
    Private Sub dtpBailiff_MouseDown(sender As Object, e As EventArgs) Handles dtpBailiff.MouseDown
        If dtpBailiff.Checked = False Then ClsDTP(dtpBailiff)
    End Sub
    Private Sub dtpArrestWarrant_ValueChanged(sender As Object, e As EventArgs) Handles dtpArrestWarrant.ValueChanged
        DatePickerYear(dtpArrestWarrant)
    End Sub
    Private Sub dtpArrestWarrant_MouseDown(sender As Object, e As EventArgs) Handles dtpArrestWarrant.MouseDown
        If dtpArrestWarrant.Checked = False Then ClsDTP(dtpArrestWarrant)
    End Sub


    Private Sub dtpCourtDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpCourtDate.ValueChanged
        DatePickerYear(dtpCourtDate)
    End Sub
    Private Sub dtpCourtDate_MouseDown(sender As Object, e As EventArgs) Handles dtpCourtDate.MouseDown
        If dtpCourtDate.Checked = False Then ClsDTP(dtpCourtDate)
    End Sub


    Private Sub txtOutsCollatDep_LostFocus(sender As Object, e As EventArgs) Handles txtOutsCollatDep.LostFocus
        txtOutsCollatDep.Text = ShowNumber(txtOutsCollatDep.Text)
    End Sub
    Private Sub txtReCollatDep_LostFocus(sender As Object, e As EventArgs) Handles txtReCollatDep.LostFocus
        txtReCollatDep.Text = ShowNumber(txtReCollatDep.Text)
    End Sub
    Private Sub txtAppraiPriceLegal_LostFocus(sender As Object, e As EventArgs) Handles txtAppraiPriceLegal.LostFocus
        txtAppraiPriceLegal.Text = ShowNumber(txtAppraiPriceLegal.Text)

    End Sub
    Private Sub txtAssetsPrice_LostFocus(sender As Object, e As EventArgs) Handles txtAssetsPrice.LostFocus

        txtAssetsPrice.Text = ShowNumber(txtAssetsPrice.Text)
    End Sub
    Private Sub txtAssetsOfficial_LostFocus(sender As Object, e As EventArgs) Handles txtAssetsOfficial.LostFocus
        txtAssetsOfficial.Text = ShowNumber(txtAssetsOfficial.Text)
    End Sub

    Private Sub txtOutsCollatDep_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtOutsCollatDep.KeyPress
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

    Private Sub txtReCollatDep_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtReCollatDep.KeyPress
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

    Private Sub txtAppraiPriceLegal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAppraiPriceLegal.KeyPress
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

    Private Sub txtAssetsPrice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAssetsPrice.KeyPress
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

    Private Sub txtAssetsOfficial_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAssetsOfficial.KeyPress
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
    Private Sub ShowLawEviction()

        cSql = "select  CONVERT(VARCHAR(10), DATEADD(yyyy,+543,TranDate), 103) as TranDate"
        cSql &= " ,CASE WHEN DateAppeal is Null or DateAppeal ='' THEN '' ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,DateAppeal), 103) END as DateAppeal"
        cSql &= " ,Plaint,CASE WHEN CourtDate is Null or CourtDate ='' THEN '' ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,CourtDate), 103) END as CourtDate"
        cSql &= " ,CourtTime,CapitalSue,LawID,DealerID,UndecidedCaseNo,CourtName,LawStep"
        cSql &= " from plegalLawsuit where LawType in ('E') and ConID='" & Trim(TxtConid.Text) & "' "

        cSql &= "order by TranDate DESC"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If chkDBNull(dt1.Rows(0).Item("TranDate")) <> "" Then
                dtpSDate.Checked = True
                dtpSDate.Value = dt1.Rows(0).Item("TranDate")
            Else
                ClsDTP(dtpSDate)
            End If
            If chkDBNull(dt1.Rows(0).Item("DateAppeal")) <> "" Then
                dtpDateAppeal.Checked = True
                dtpDateAppeal.Value = dt1.Rows(0).Item("DateAppeal")
            Else
                ClsDTP(dtpDateAppeal)
            End If
            If chkDBNull(dt1.Rows(0).Item("CourtDate")) <> "" Then
                dtpAppCourtDate.Checked = True
                dtpAppCourtDate.Value = dt1.Rows(0).Item("CourtDate")
            Else
                ClsDTP(dtpAppCourtDate)
            End If
            If chkDBNull(dt1.Rows(0).Item("LawID")) <> "" Then
                cboAppLaywer.SelectedValue = dt1.Rows(0).Item("LawID")
            Else
                cboAppLaywer.SelectedIndex = 0
            End If
            If chkDBNull(dt1.Rows(0).Item("DealerID")) <> "" Then
                cboAppLawDealer.SelectedValue = dt1.Rows(0).Item("DealerID")
            Else
                cboAppLawDealer.SelectedIndex = 0
            End If
            txtAppmCourtTime.Text = chkDBNull(dt1.Rows(0).Item("CourtTime"))
        End If

    End Sub

    Private Sub cboLawDealer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAppLawDealer.SelectedIndexChanged
        If cboAppLawDealer.SelectedIndex <> 0 Then
            ShowLawEviction()
        End If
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
    Private Sub dtpJudDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpJudDate.ValueChanged
        DatePickerYear(dtpJudDate)
    End Sub
    Private Sub dtpJudDate_MouseDown(sender As Object, e As EventArgs) Handles dtpJudDate.MouseDown
        If dtpJudDate.Checked = False Then ClsDTP(dtpJudDate)
    End Sub
    Private Sub dtpPetTranDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpPetTranDate.ValueChanged
        DatePickerYear(dtpPetTranDate)
    End Sub
    Private Sub dtpPetTranDate_MouseDown(sender As Object, e As EventArgs) Handles dtpPetTranDate.MouseDown
        If dtpPetTranDate.Checked = False Then ClsDTP(dtpPetTranDate)
    End Sub
    Private Sub dtpReDateApp_ValueChanged(sender As Object, e As EventArgs) Handles dtpReDateApp.ValueChanged
        DatePickerYear(dtpReDateApp)
    End Sub
    Private Sub dtpReDateApp_MouseDown(sender As Object, e As EventArgs) Handles dtpReDateApp.MouseDown
        If dtpReDateApp.Checked = False Then ClsDTP(dtpReDateApp)
    End Sub
    Private Sub dtpSupTranDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSupTranDate.ValueChanged
        DatePickerYear(dtpSupTranDate)
    End Sub
    Private Sub dtpSupTranDate_MouseDown(sender As Object, e As EventArgs) Handles dtpSupTranDate.MouseDown
        If dtpSupTranDate.Checked = False Then ClsDTP(dtpSupTranDate)
    End Sub
    Private Sub dtpPetSupDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpPetSupDate.ValueChanged
        DatePickerYear(dtpPetSupDate)
    End Sub
    Private Sub dtpPetSupDate_MouseDown(sender As Object, e As EventArgs) Handles dtpPetSupDate.MouseDown
        If dtpPetSupDate.Checked = False Then ClsDTP(dtpPetSupDate)
    End Sub
    Private Sub dtpPetReDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpPetReDate.ValueChanged
        DatePickerYear(dtpPetReDate)
    End Sub
    Private Sub dtpPetReDate_MouseDown(sender As Object, e As EventArgs) Handles dtpPetReDate.MouseDown
        If dtpPetReDate.Checked = False Then ClsDTP(dtpPetReDate)
    End Sub
    Private Sub dtpSupCourtDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSupCourtDate.ValueChanged
        DatePickerYear(dtpSupCourtDate)
    End Sub
    Private Sub dtpSupCourtDate_MouseDown(sender As Object, e As EventArgs) Handles dtpSupCourtDate.MouseDown
        If dtpSupCourtDate.Checked = False Then ClsDTP(dtpSupCourtDate)
    End Sub
    Private Sub Petitioner()
        If dtpSDate.Checked = False Then
            MsgBox("กรุณากรอกวันที่ทำรายการ", MsgBoxStyle.Information)
            dtpSDate.Focus()
            Exit Sub
        End If
        Dim trandate As String = GetDateEng(dtpSDate.Value.ToString("yyyMMdd", engDateFormat))
        cSql = "select * from  plegalLawsuit  where  ConID ='" & TxtConid.Text & "' and TranDate='" & trandate & "'"
        cSql &= " and LawStep='" & cboSteps.SelectedValue & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count = 0 Then
        '    cSql = "Insert into plegalLawsuit (ConID,TranDate,LawStep,CapitalSue,DealerID,LawID,Plaint,DateAppeal,UndecidedCaseNo,CourtName,CourtDate,CourtTime,LawType,CreateUser,CreateDate"
        '    cSql &= ")"
        '    cSql &= "  values ("
        '    cSql &= " '" & Trim(TxtConid.Text) & "',"
        '    cSql &= " '" & trandate & "',"
        '    cSql &= " '" & Trim(cboSteps.SelectedValue) & "',"
        '    cSql &= " '" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
        '    cSql &= " '" & Trim(cboLawDealer.SelectedValue) & "',"
        '    cSql &= " '" & Trim(cboLaywer.SelectedValue) & "',"
        '    cSql &= " '" & Trim(txtPlaint.Text) & "',"
        '    If dtpDateAppeal.Checked = True Then
        '        cSql &= "'" & GetDateEng(dtpDateAppeal.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
        '    Else
        '        cSql &= "'',"
        '    End If
        '    cSql &= "'" & Trim(Trim(txtUndecidedCaseNo.Text)) & "',"
        '    cSql &= "'" & Trim(txtCourt.Text) & "',"
        '    If dtpAppCourtDate.Checked = True Then
        '        cSql &= "'" & GetDateEng(dtpAppCourtDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
        '    Else
        '        cSql &= "'',"
        '    End If
        '    cSql &= "'" & Trim(txtAppmCourtTime.Text) & "',"
        '    cSql &= "'E',"
        '    cSql &= " '" & Trim(cUserID) & "',"
        '    cSql &= " '" & Trim(GetSaveDate()) & "'"
        '    cSql &= ")"
        'ElseIf dt1.Rows.Count > 0 Then
        '    If MessageBox.Show("คุณต้องการแก้ไขข้อมูลใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
        '        cSql = "Update  plegalLawsuit set "
        '        cSql &= " CapitalSue='" & ChkNumber(Trim(txtCapitalSue.Text)) & "',"
        '        cSql &= " DealerID='" & Trim(cboLawDealer.SelectedValue) & "',"
        '        cSql &= " LawID='" & Trim(cboLaywer.SelectedValue) & "',"
        '        cSql &= " Plaint='" & Trim(txtPlaint.Text) & "',"
        '        If dtpDateAppeal.Checked = True Then
        '            cSql &= " DateAppeal='" & GetDateEng(dtpDateAppeal.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
        '        Else
        '            cSql &= " DateAppeal='',"
        '        End If
        '        cSql &= " UndecidedCaseNo='" & Trim(txtUndecidedCaseNo.Text) & "',"
        '        cSql &= " CourtName='" & Trim(txtCourt.Text) & "',"
        '        If dtpAppCourtDate.Checked = True Then
        '            cSql &= " CourtDate='" & GetDateEng(dtpAppCourtDate.Value.ToString("yyyyMMdd", engDateFormat)) & "',"
        '        Else
        '            cSql &= " CourtDate='',"
        '        End If
        '        cSql &= " CourtTime='" & Trim(txtAppmCourtTime.Text) & "',"
        '        cSql &= " LawType='E',"
        '        cSql &= " UpdateUser='" & Trim(cUserID) & "',"
        '        cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
        '        cSql &= " WHERE ConID ='" & TxtConid.Text & "' and TranDate='" & trandate & "'"
        '        cSql &= " and LawStep='" & cboSteps.SelectedValue & "'"
        '    Else
        '        Exit Sub
        '    End If

        'End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย ", MsgBoxStyle.Information)
            ShowLawEviction()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub


End Class
