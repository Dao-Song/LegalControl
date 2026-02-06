Public Class FrmSellDebt

    Public tc As TabControl
    Public ts As Integer
    Public statusP As String
    Public statusN As String
    Public statusType As String
    Public TranDetai As String
    Public statusDetai As String
    Public AppID As String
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
        If FindId <> "ShowControl" Then
            Dim frm As New FrmCheck
            OpenChildForms(frm)
        End If
        FlagEdit = "NEW"
        Close()
    End Sub
    Private Sub FrmSellDebt_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        ClsDTP(dtpTranDate)
        ClsDTP(dtpselldete)
        DatePickerYear(dtpTranDate)
        DatePickerYear(dtpselldete)

        showResult()
        'showsteps()
        showCollat()
        showType()
        showstatus()
        showstatusNext()

        cboType.SelectedValue = statusType
        If Trim(txtTransferor.Text) = "" Then
            showcompany()
        End If
        If Trim(txtDebtorName.Text) = "" Then
            showdebtor()
        End If

        showstepDetail()
        RefreshListViewhead()
        RefreshListView()
        If FlagEdit = "NEW" Then
            PanelHL.Enabled = True
        Else
            PanelHL.Enabled = False
        End If
    End Sub
    Private Sub LoadFont()
        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)

        Me.txtDebtorName.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtCourtJudgment.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnOpen.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnUploadfile.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExpense.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.GroupBox1.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvcoll.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)

        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvcoll, New Font(pfTH.Families(0), 14, FontStyle.Bold))
    End Sub
    Private Sub showcompany()
        cSql = " Select CompID as Code,CompName as Name from mCompany"
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            txtTransferor.Text = Trim(dtl.Rows(0).Item(1))
        End If
        dtl.Dispose()
    End Sub
    Private Sub showdebtor()
        Dim CName As String = ""
        cSql = " Select AppID,ConID,AppCIFNo,CIFTitle,CIFName,CIFLName,bCIFCode,bCIFTitle,bCIFName,bCIFLName from View_Contract where Conid='" & Trim(TxtConid.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            For i = 0 To dt1.Rows.Count - 1
                If i = 0 Then
                    CName = chkDBNull(Trim(dt1.Rows(i).Item(3))) + " " + chkDBNull(Trim(dt1.Rows(i).Item(4))) + " " + chkDBNull(Trim(dt1.Rows(i).Item(5)))
                    CName += "," & Trim(chkDBNull(dt1.Rows(i).Item(6))) & " " & Trim(chkDBNull(dt1.Rows(i).Item(7))) & " " & Trim(chkDBNull(dt1.Rows(i).Item(8)))
                Else
                    CName += "," + Trim(chkDBNull(dt1.Rows(i).Item(6))) + " " + Trim(chkDBNull(dt1.Rows(i).Item(7))) + " " + Trim(chkDBNull(dt1.Rows(i).Item(8)))
                End If

            Next
            txtDebtorName.Text = Trim(CName)
        End If
        dt1.Dispose()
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

        cSql = "select *from pCollectionletters"
        cSql &= " Where ConID='" & TxtConid.Text & "' "
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            mskLetter.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("LetTranDate")))
            mskdebt.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("LetDebtDate")))
            MskNoticeDate.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("NotisDate")))
        End If
        dtl.Dispose()


    End Sub

    Private Sub RefreshListView()
        cSql = " SELECT ConId"
        cSql &= " ,Case WHEN ISNULL(TranDate,'') = '' OR TranDate IS NULL  THEN TranDate ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,TranDate), 103) END as TranDate"
        cSql &= ",Transferor"
        cSql &= " ,Transferee"
        cSql &= " ,TransferAmt"
        cSql &= " ,DebtorName"
        cSql &= " ,CourtJudgment"
        cSql &= " ,Case WHEN ISNULL(SellDate,'') = '' OR SellDate IS NULL  THEN SellDate ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,SellDate), 103) END as SellDate"
        cSql &= " From pLegalSellDebt"
        cSql &= " where ConId='" & Trim(TxtConid.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If chkDBNull(dt1.Rows(0).Item("TranDate")) <> "" Then
                dtpTranDate.Text = (dt1.Rows(0).Item(1).ToString)
            Else
                ClsDTP(dtpTranDate)
            End If
            If chkDBNull(dt1.Rows(0).Item("SellDate")) <> "" Then
                dtpselldete.Text = (dt1.Rows(0).Item(7).ToString)
            Else
                ClsDTP(dtpselldete)
            End If
            txtTransferor.Text = chkDBNull(dt1.Rows(0).Item(2))
            txtTransferee.Text = chkDBNull(dt1.Rows(0).Item(3).ToString)
            txtTranferAmt.Text = ShowNumber(ChkNumber(dt1.Rows(0).Item(4).ToString))
            txtDebtorName.Text = chkDBNull(dt1.Rows(0).Item(5).ToString)
            txtCourtJudgment.Text = chkDBNull(dt1.Rows(0).Item(6).ToString)
        End If
    End Sub


    Private Sub ClearText()
        ClsDTP(dtpTranDate)
        cboResult.Text = ""
        txtTransferor.Text = ""
        txtTransferee.Text = ""
        txtTranferAmt.Text = ""
        txtDebtorName.Text = ""
        txtCourtJudgment.Text = ""
        txtPayBeforeContract.Text = ""

    End Sub
    Private Sub showResult()
        cSql = "Select  LgresultId,LgresultDetail"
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
    Private Sub showstatusNext()
        cSql = "select  LgFlowID,LgFlowName"
        cSql &= " from mLegalStep order by LgFlowName" ' order by abs(LgFlowID) asc"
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


    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Trim(cboType.Text) = "" Then
            MsgBox("กรุณาเลือก ประเภทการดำเนินการ", MsgBoxStyle.Information)
            cboType.Focus()
            Exit Sub
        End If
        If Trim(cboNextStatus.Text) = "" Then
            MsgBox("กรุณาเลือก ขั้นตอนถัดไป", MsgBoxStyle.Information)
            cboNextStatus.Focus()
            Exit Sub
        End If
        If FlagEdit = "NEW" Then
            'If Trim(dtpTranDate.Text) = "" Then
            '    MsgBox("กรุณากรอก วันที่ทำรายการ", MsgBoxStyle.Information)
            '    dtpTranDate.Focus()
            '    Exit Sub
            'End If
            cboNextStatus.SelectedValue = cboSteps.SelectedValue
        End If

        cSql = "select ConId from pLegalSellDebt where ConId='" & Trim(TxtConid.Text) & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            ' วันที่ " & dtpTranDate.Text & " 
            If MessageBox.Show("ต้องการแก้ไขข้อมูลรายการนี้ใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
                cSql = " update pLegalSellDebt set "
                cSql &= "TranDate='" & GetDateEng(Trim(dtpTranDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
                If dtpselldete.Checked = True Then
                    cSql &= " SellDate ='" & GetDateEng(Trim(dtpselldete.Value.ToString("yyyyMMdd", engDateFormat))) & "' ,"
                Else
                    cSql &= " SellDate='' ,"
                End If
                cSql &= "Transferor='" & Trim(txtTransferor.Text) & "',"
                cSql &= "Transferee='" & Trim(txtTransferee.Text) & "',"
                cSql &= "DebtorName='" & Trim(txtDebtorName.Text) & "',"
                cSql &= "TransferAmt='" & Trim(ChkNumber(txtTranferAmt.Text)) & "' ,"
                cSql &= "CourtJudgment='" & Trim(txtCourtJudgment.Text) & "',"
                cSql &= "UpdateUser='" & Trim(cUserID) & "',"
                cSql &= "UpdateDate='" & GetSaveDate() & "' "
                cSql &= " where ConId = '" & Trim(TxtConid.Text) & "' "
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            Else
                Exit Sub
            End If

        Else

            cSql = "INSERT INTO pLegalSellDebt(ConId,TranDate,SellDate,Transferor,Transferee,TransferAmt,DebtorName,CourtJudgment"
            cSql &= ",CreateUser,CreateDate)"
            cSql &= " VALUES ('" & TxtConid.Text & "',"
            cSql &= "'" & GetDateEng(Trim(dtpTranDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
            If dtpselldete.Checked = True Then
                cSql &= " '" & GetDateEng(Trim(dtpselldete.Value.ToString("yyyyMMdd", engDateFormat))) & "' ,"
            Else
                cSql &= "'' ,"
            End If
            cSql &= "'" & Trim(txtTransferor.Text) & "',"
            cSql &= "'" & Trim(txtTransferee.Text) & "',"
            cSql &= "'" & Trim(ChkNumber(txtTranferAmt.Text)) & "',"
            cSql &= "'" & Trim(txtDebtorName.Text) & "',"
            cSql &= "'" & Trim(txtCourtJudgment.Text) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(GetSaveDate()) & "')"
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        End If
        dt1.Dispose()

        If FindId <> "ShowControl" Then
            cSql = "select * from  pLegalContract  where  ConID ='" & TxtConid.Text & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = " update pLegalContract set"
                cSql &= " SubStatus = '" & Trim(cboNextStatus.SelectedValue) & "',"
                cSql &= " Court = '" & Trim(cboType.SelectedValue) & "',"
                cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                cSql &= " WHERE ConID ='" & TxtConid.Text & "'"
            End If
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        End If


        cSql = "select * from  pLegalControl  where  ConID ='" & TxtConid.Text & "' and Status ='" & Trim(cboNextStatus.SelectedValue) & "' "
        cSql &= " and Court= '" & Trim(cboType.SelectedValue) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            If FlagEdit = "NEW" Then
                cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,Remarks,StepResults,Guarantee,CurrentRespon, Assignment,CreateUser,CreateDate)"
                cSql &= "  values ("
                cSql &= "'" & Trim(TxtConid.Text) & "',"
                cSql &= "'" & Trim(cboNextStatus.SelectedValue) & "',"
                cSql &= "'" & Trim(cboType.SelectedValue) & "',"
                cSql &= "'" & Trim(GenidControl(TxtConid.Text)) & "',"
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
            cSql &= " Court= '" & Trim(cboType.SelectedValue) & "',"
            'cSql &= " ConSeq='" & GenidControl(Trim(txtConID.Text)) & "',"
            cSql &= " StatusDate = '" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            cSql &= " PrevStatus = '" & Trim(cboSteps.SelectedValue) & "',"
            cSql &= " NextStatus = '" & Trim(cboNextStatus.SelectedValue) & "',"
            cSql &= " Remarks = '" & Trim(txtProcessedDate.Text) & "',"
            cSql &= " StepResults = '" & Trim(cboResult.SelectedValue) & "',"
            cSql &= " Guarantee = '',"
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
            RefreshListView()

        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub


    Private Sub txtTranferAmt_LostFocus(sender As Object, e As EventArgs) Handles txtTranferAmt.LostFocus
        txtTranferAmt.Text = ShowNumber(txtTranferAmt.Text)
    End Sub

    Private Sub btnExpense_Click(sender As Object, e As EventArgs) Handles btnExpense.Click
        Dim frm As New FrmExpenseDetail
        frm.txtconid.Text = TxtConid.Text
        frm.stepcourt = cboType.SelectedValue
        frm.stepstatus = cboSteps.SelectedValue
        frm.ShowDialog()
    End Sub

    Private Sub cboSteps_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSteps.SelectedIndexChanged
        If cboSteps.SelectedIndex > 0 Then
            showstepDetail()
        End If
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


    Private Sub dtpTranDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpTranDate.ValueChanged
        DatePickerYear(dtpTranDate)
    End Sub
    Private Sub dtpTranDate_MouseDown(sender As Object, e As EventArgs) Handles dtpTranDate.MouseDown
        If dtpTranDate.Checked = False Then ClsDTP(dtpTranDate)
    End Sub


    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        Dim trandate As String = ""
        If dtpTranDate.Checked = True Then
            trandate = GetDateEng(dtpTranDate.Value.ToString("yyyyMMdd", engDateFormat))
        End If
        If Trim(TxtConid.Text) = "" And Trim(trandate) = "" Then Exit Sub
        cSql = " select *from pLegalSellDebt where ConId = '" & Trim(TxtConid.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("คุณต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "SELECT *FROM pLegalSellDebt where ConId = '" & Trim(TxtConid.Text) & "'"
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cSql = "delete pLegalSellDebt where ConId = '" & Trim(TxtConid.Text) & "' "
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

    Private Sub txtTranferAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTranferAmt.KeyPress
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

    Private Sub cboType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged
        If cboType.SelectedIndex > 0 Then
            statusType = cboType.SelectedValue
            showsteps()
        End If
    End Sub


    Private Sub dtpselldete_ValueChanged(sender As Object, e As EventArgs) Handles dtpselldete.ValueChanged
        DatePickerYear(dtpselldete)
    End Sub
    Private Sub dtpselldete_MouseDown(sender As Object, e As MouseEventArgs) Handles dtpselldete.MouseDown
        If dtpselldete.Checked = False Then ClsDTP(dtpselldete)
    End Sub

End Class