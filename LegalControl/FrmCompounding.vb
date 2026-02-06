Public Class FrmCompounding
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
    Private Sub FrmCompounding_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        ClsDTP(dtpTranDate)
        ClsDTP(dtpComproDate)
        ClsDTP(dtpDefaultDate)
        ClsDTP(dtpPaymentDate)
        ClsDTP(dtpJudgmDate)
        DatePickerYear(dtpTranDate)
        DatePickerYear(dtpComproDate)
        DatePickerYear(dtpDefaultDate)
        DatePickerYear(dtpPaymentDate)
        DatePickerYear(dtpJudgmDate)
        RefreshListViewhead()
        RefreshListView()
        showResult()
        'showsteps()
        showCollat()
        showType()
        showstatusNext()
        showstatus()
        GetLegalDetail()
        cboComProcedure.Items.Insert("0", "--เลือก--")
        cboComProcedure.SelectedIndex = 0
        cboComRequest.Items.Insert("0", "--เลือก--")
        cboComRequest.SelectedIndex = 0
        cboComPayDebt.Items.Insert("0", "--เลือก--")
        cboComPayDebt.SelectedIndex = 0

        showstepDetail()
        If FlagEdit = "NEW" Then
            PanelHL.Enabled = True
        Else
            PanelHL.Enabled = False
        End If
        If cboType.SelectedIndex > 0 Then
            If cboType.SelectedValue = "10" Or cboType.SelectedValue = "20" Or cboType.SelectedValue = "30" Then
                PanelCourtFirst.Visible = True
            Else
                PanelCourtFirst.Visible = False
            End If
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

        Me.dgvcoll.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)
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
    Private Sub RefreshListView()
        cSql = " SELECT ConId"
        cSql &= " ,Case WHEN ComTranDate = '' OR ComTranDate IS NULL OR LEN (TRIM (ComTranDate))  = 0 THEN ComTranDate ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,ComTranDate), 103) END as ComTranDate"
        cSql &= ",ComProcedure"
        cSql &= " ,case ComProcedure when '1' then 'ก่อนฟ้อง' when '2' then 'หลังฟ้อง' else ''  end ComProcedure"
        cSql &= " ,ComRequest,ComPayDebt,case ComPayDebt when '1' then 'ลูกหนี้ชำระหนี้เสร็จ' when '2' then 'ลูกหนี้ไม่ชำระหนี้' else ''  end ComPayDebt"
        cSql &= " ,Case WHEN JudgementDate = '' OR JudgementDate IS NULL OR LEN (TRIM (JudgementDate))  = 0 THEN JudgementDate ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,JudgementDate), 103) END as JudgementDate"
        cSql &= " ,Case WHEN ComproDate = '' OR ComproDate IS NULL OR LEN (TRIM (ComproDate))  = 0 THEN ComproDate ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,ComproDate), 103) END as ComproDate"
        cSql &= " ,VerdictCost,LawyerFee,CostsOfAction"
        cSql &= " ,Case WHEN PaymentDate = '' OR PaymentDate IS NULL OR LEN (TRIM (PaymentDate))  = 0 THEN PaymentDate ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,PaymentDate), 103) END as PaymentDate"
        cSql &= " ,Case WHEN DefaultDate = '' OR DefaultDate IS NULL OR LEN (TRIM (DefaultDate))  = 0 THEN DefaultDate ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,DefaultDate), 103) END as DefaultDate"
        cSql &= " ,PayBeforeContract"
        cSql &= " From pLegalCompounding"
        cSql &= " where ConId='" & Trim(TxtConid.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgv.DataSource = dt1
        modify()
    End Sub

    Sub modify()
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(0).HeaderText = "สัญญาเลขที่"
        dgv.Columns(0).Width = 110
        dgv.Columns(0).Frozen = True
        dgv.Columns(1).HeaderText = "วันที่ทำรายการ"
        dgv.Columns(1).Width = 120
        dgv.Columns(2).HeaderText = "ระหว่างขั้นตอน"
        dgv.Columns(2).Width = 120
        dgv.Columns(2).Visible = False
        dgv.Columns(3).HeaderText = "ระหว่างขั้นตอน"
        dgv.Columns(3).Width = 120
        dgv.Columns(4).Visible = False
        dgv.Columns(5).HeaderText = "ลูกหนี้ชำระหนี้"
        dgv.Columns(5).Width = 120
        dgv.Columns(5).Visible = False
        dgv.Columns(6).HeaderText = "ลูกหนี้ชำระหนี้"
        dgv.Columns(6).Width = 120
        dgv.Columns(7).HeaderText = "พิพากษาตามยอม"
        dgv.Columns(7).Width = 130
        dgv.Columns(8).Visible = False
        dgv.Columns(9).Visible = False
        dgv.Columns(10).Visible = False
        dgv.Columns(11).Visible = False
        dgv.Columns(12).Visible = False
        dgv.Columns(13).Visible = False
        dgv.Columns(14).Visible = False
    End Sub
    Private Sub ClearText()
        ClsDTP(dtpTranDate)
        cboComProcedure.SelectedIndex = 0
        cboResult.Text = ""
        cboComPayDebt.SelectedIndex = 0
        ClsDTP(dtpJudgmDate)
        ClsDTP(dtpComproDate)
        txtVerdictCost.Text = ""
        txtLawyerFee.Text = ""
        txtCostsOfAction.Text = ""
        ClsDTP(dtpPaymentDate)
        ClsDTP(dtpDefaultDate)
        txtPayBeforeContract.Text = ""
        cboComRequest.SelectedIndex = 0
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
    Private Sub showstatusNext()
        cSql = "select  LgFlowID,LgFlowName"
        cSql &= " from mLegalStep order by CONVERT(INT,(replace(LgFlowID,'N',0))) " ' order by abs(LgFlowID) asc"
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
        'cboNextStatus.SelectedIndex = 0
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
        cboType.SelectedValue = statusType
    End Sub

    Private Sub dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgv.CurrentRow.Index
        TxtConid.Text = dgv.Rows(r).Cells(0).Value.ToString
        If chkDBNull(dgv.Rows(r).Cells(1).Value.ToString) <> "" Then
            dtpTranDate.Value = dgv.Rows(r).Cells(1).Value.ToString
        Else
            ClsDTP(dtpTranDate)
        End If
        cboComProcedure.SelectedIndex = dgv.Rows(r).Cells(2).Value.ToString
        cboComRequest.SelectedIndex = dgv.Rows(r).Cells(4).Value.ToString
        cboComPayDebt.SelectedIndex = dgv.Rows(r).Cells(5).Value.ToString
        If chkDBNull(dgv.Rows(r).Cells(7).Value.ToString) <> "" Then
            dtpJudgmDate.Text = dgv.Rows(r).Cells(7).Value.ToString
        Else
            ClsDTP(dtpJudgmDate)
        End If
        If chkDBNull(dgv.Rows(r).Cells(8).Value.ToString) <> "" Then
            dtpComproDate.Value = dgv.Rows(r).Cells(8).Value.ToString
        Else
            ClsDTP(dtpComproDate)
        End If

        txtVerdictCost.Text = ShowNumber(dgv.Rows(r).Cells(9).Value.ToString)
        txtLawyerFee.Text = ShowNumber(dgv.Rows(r).Cells(10).Value.ToString)
        txtCostsOfAction.Text = ShowNumber(dgv.Rows(r).Cells(11).Value.ToString)
        If chkDBNull(dgv.Rows(r).Cells(12).Value.ToString) <> "" Then
            dtpPaymentDate.Value = dgv.Rows(r).Cells(12).Value.ToString
        Else
            ClsDTP(dtpPaymentDate)
        End If
        If chkDBNull(dgv.Rows(r).Cells(13).Value.ToString) <> "" Then
            dtpDefaultDate.Value = dgv.Rows(r).Cells(13).Value.ToString
        Else
            ClsDTP(dtpDefaultDate)
        End If
        txtPayBeforeContract.Text = ShowNumber(dgv.Rows(r).Cells(14).Value.ToString)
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

        'If Trim(dtpJudgmDate.Text) = "" Then
        '    MsgBox("กรุณากรอก พิพากษาตามยอม", MsgBoxStyle.Information)
        '    dtpJudgmDate.Focus()
        '    Exit Sub
        'End If


        cSql = "select ConId from pLegalCompounding where ConId='" & Trim(TxtConid.Text) & "' and ComTranDate='" & GetDateEng(Trim(dtpTranDate.Value.ToString("yyyMMdd", engDateFormat))) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If MessageBox.Show("ต้องการแก้ไขข้อมูลรายการนี้ วันที่ " & dtpTranDate.Text & " ใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
                cSql = " update pLegalCompounding set "
                cSql &= "CourtID='" & Trim(cboType.SelectedValue) & "',"
                cSql &= "ComTranDate='" & GetDateEng(Trim(dtpTranDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
                cSql &= "ComProcedure='" & Trim(cboComProcedure.SelectedIndex) & "',"
                cSql &= "ComRequest='" & Trim(cboComRequest.SelectedIndex) & "',"
                cSql &= "ComPayDebt='" & Trim(cboComPayDebt.SelectedIndex) & "',"
                If dtpJudgmDate.Checked = True Then
                    cSql &= "JudgementDate='" & GetDateEng(Trim(dtpJudgmDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "JudgementDate='',"
                End If
                If dtpComproDate.Checked = True Then
                    cSql &= "ComproDate='" & GetDateEng(Trim(dtpComproDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "ComproDate='',"
                End If
                cSql &= "VerdictCost='" & ChkNumber(Trim(txtVerdictCost.Text)) & "',"
                cSql &= "LawyerFee='" & ChkNumber(Trim(txtLawyerFee.Text)) & "',"
                cSql &= "CostsOfAction='" & ChkNumber(Trim(txtCostsOfAction.Text)) & "',"
                If dtpPaymentDate.Checked = True Then
                    cSql &= "PaymentDate='" & GetDateEng(Trim(dtpPaymentDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "PaymentDate='',"
                End If
                If dtpDefaultDate.Checked = True Then
                    cSql &= "DefaultDate='" & GetDateEng(Trim(dtpDefaultDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
                Else
                    cSql &= "DefaultDate='',"
                End If
                cSql &= "PayBeforeContract='" & ChkNumber(Trim(txtPayBeforeContract.Text)) & "',"
                cSql &= "CreateUser='" & Trim(cUserID) & "',"
                cSql &= "CreateDate='" & Trim(GetSaveDate()) & "' "
                cSql &= " where ConId = '" & Trim(TxtConid.Text) & "' and ComTranDate='" & GetDateEng(Trim(dtpTranDate.Value.ToString("yyyMMdd", engDateFormat))) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            Else
                Exit Sub
            End If

        Else

            cSql = "INSERT INTO pLegalCompounding(ConId,ComTranDate,CourtID,ComProcedure,ComRequest,ComPayDebt,JudgementDate,ComproDate,VerdictCost"
            cSql &= ",LawyerFee,CostsOfAction,PaymentDate,DefaultDate,PayBeforeContract,CreateUser,CreateDate)"
            cSql &= " VALUES ('" & TxtConid.Text & "',"
            cSql &= "'" & GetDateEng(Trim(dtpTranDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
            cSql &= "'" & Trim(cboType.SelectedValue) & "',"
            cSql &= "'" & Trim(cboComProcedure.SelectedIndex) & "',"
            cSql &= "'" & Trim(cboComRequest.SelectedIndex) & "',"
            cSql &= "'" & Trim(cboComPayDebt.SelectedIndex) & "',"
            If dtpJudgmDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpJudgmDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            If dtpComproDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpComproDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & ChkNumber(Trim(txtVerdictCost.Text)) & "',"
            cSql &= "'" & ChkNumber(Trim(txtLawyerFee.Text)) & "',"
            cSql &= "'" & ChkNumber(Trim(txtCostsOfAction.Text)) & "',"
            If dtpPaymentDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpPaymentDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            If dtpPaymentDate.Checked = True Then
                cSql &= "'" & GetDateEng(Trim(dtpDefaultDate.Value.ToString("yyyMMdd", engDateFormat))) & "',"
            Else
                cSql &= "'',"
            End If
            cSql &= "'" & ChkNumber(Trim(txtPayBeforeContract.Text)) & "',"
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

    Private Sub txtPayBeforeContract_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtVerdictCost.KeyPress, txtPayBeforeContract.KeyPress, txtLawyerFee.KeyPress, txtCostsOfAction.KeyPress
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
    Private Sub txtPayBeforeContract_LostFocus(sender As Object, e As EventArgs) Handles txtVerdictCost.LostFocus, txtPayBeforeContract.LostFocus, txtLawyerFee.LostFocus, txtCostsOfAction.LostFocus
        txtVerdictCost.Text = ShowNumber(txtVerdictCost.Text)
        txtPayBeforeContract.Text = ShowNumber(txtPayBeforeContract.Text)
        txtLawyerFee.Text = ShowNumber(txtLawyerFee.Text)
        txtCostsOfAction.Text = ShowNumber(txtCostsOfAction.Text)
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
            statusType = cboType.SelectedValue
            showsteps()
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

    Private Sub dtpPaymentDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpPaymentDate.ValueChanged
        DatePickerYear(dtpPaymentDate)
    End Sub
    Private Sub dtpPaymentDate_MouseDown(sender As Object, e As EventArgs) Handles dtpPaymentDate.MouseDown
        If dtpPaymentDate.Checked = False Then ClsDTP(dtpPaymentDate)
    End Sub

    Private Sub dtpudgmDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpJudgmDate.ValueChanged
        DatePickerYear(dtpJudgmDate)
    End Sub
    Private Sub dtpudgmDate_MouseDown(sender As Object, e As EventArgs) Handles dtpJudgmDate.MouseDown
        If dtpJudgmDate.Checked = False Then ClsDTP(dtpJudgmDate)
    End Sub

    Private Sub dtpComproDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpComproDate.ValueChanged
        DatePickerYear(dtpComproDate)
    End Sub
    Private Sub dtpComproDate_MouseDown(sender As Object, e As EventArgs) Handles dtpComproDate.MouseDown
        If dtpComproDate.Checked = False Then ClsDTP(dtpComproDate)
    End Sub

    Private Sub dtpTranDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpTranDate.ValueChanged
        DatePickerYear(dtpTranDate)
    End Sub
    Private Sub dtpTranDate_MouseDown(sender As Object, e As EventArgs) Handles dtpTranDate.MouseDown
        If dtpTranDate.Checked = False Then ClsDTP(dtpTranDate)
    End Sub
    Private Sub dtpDefaultDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDefaultDate.ValueChanged
        DatePickerYear(dtpDefaultDate)
    End Sub
    Private Sub dtpDefaultDate_MouseDown(sender As Object, e As EventArgs) Handles dtpDefaultDate.MouseDown
        If dtpDefaultDate.Checked = False Then ClsDTP(dtpDefaultDate)
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        Dim trandate As String = ""
        If dtpTranDate.Checked = True Then
            trandate = GetDateEng(dtpTranDate.Value.ToString("yyyyMMdd", engDateFormat))
        End If
        If Trim(TxtConid.Text) = "" And Trim(trandate) = "" Then Exit Sub
        cSql = " select *from pLegalCompounding where ConId = '" & Trim(TxtConid.Text) & "' and ComTranDate='" & trandate & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("คุณต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "SELECT *FROM pLegalCompounding where ConId = '" & Trim(TxtConid.Text) & "' and ComTranDate='" & trandate & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cSql = "delete pLegalCompounding where ConId = '" & Trim(TxtConid.Text) & "' and ComTranDate='" & trandate & "'"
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

End Class
