Public Class FrmCloseAccount
    Public statusP As String
    Public statusN As String
    Public statusType As String
    Public AppID As String
    Public CustID As String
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
        If FindId <> "ShowControl" Then
            Dim frm As New FrmCheck
            OpenChildForms(frm)
        End If
        FlagEdit = "NEW"
        Close()

    End Sub
    Private Sub FrmCloseAccount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        showType()
        showstatus()
        showResult()
        RefreshListView()
        showsteps()
        showCollat()
        showDetail()
        showHeadDetail()
        GetLegalDetail()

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
        ForceDataGridViewFont(Me.dgvcoll, New Font(pfTH.Families(0), 12, FontStyle.Bold))
        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.TxtRemark.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.TxtRemark.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnOpen.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnUploadfile.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExpense.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.dgvcoll.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)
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
        cboType.SelectedValue = statusType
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
    'เลขที่หลักประกัน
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
        If cboType.SelectedIndex > 0 Then
            If cboType.SelectedValue = "9" Then
                cboNextStatus.SelectedValue = cboType.SelectedValue
            ElseIf cboType.SelectedValue = "35" Then
                cboNextStatus.SelectedValue = cboType.SelectedValue
            Else
                cboNextStatus.SelectedIndex = 0
            End If
        End If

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

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click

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

        If cboSteps.SelectedValue = "9" Then
            'View_Customer
            cSql = "select * from  View_Customer  where  Cust_Code ='" & CustID & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                If dt1.Rows(0).Item("Cust_Type") = "Corporate" Then
                    cSql = "select * from  mControl  where  sysdesc1 ='" & "Legal" & "' and sysdesc2 ='" & "CLOSE" & "' and sysvalue ='" & "Corporate" & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If dt2.Rows.Count > 0 Then
                        If ChkNumber(txtdebt.Text) > ChkNumber(chkDBNull(dt2.Rows(0).Item("sysvalue2"))) Then

                        ElseIf ChkNumber(txtdebt.Text) < ChkNumber(chkDBNull(dt2.Rows(0).Item("sysvalue2"))) Then
                            MsgBox("ยอดหนี้ไม่พอชำระหนี้ ไม่สามารถปิดบัญชี/ตัดหนี้สูญได้", MsgBoxStyle.Information)
                            Exit Sub
                        ElseIf ChkNumber(txtdebt.Text) = ChkNumber(chkDBNull(dt2.Rows(0).Item("sysvalue2"))) Then

                        End If

                    End If
                    dt2.Dispose()

                ElseIf dt1.Rows(0).Item("Cust_Type") = "Personal" Then
                    cSql = "select * from  mControl  where  sysdesc1 ='" & "Legal" & "' and sysdesc2 ='" & "CLOSE" & "' and sysvalue ='" & "Personal" & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If dt2.Rows.Count > 0 Then
                        Dim sysvalue As Double = ChkNumber(chkDBNull(dt2.Rows(0).Item("sysvalue2")))
                        If sysvalue > ChkNumber(txtdebt.Text) Then
                            MsgBox("ยอดหนี้ไม่พอชำระหนี้ ไม่สามารถปิดบัญชี/ตัดหนี้สูญได้", MsgBoxStyle.Information)
                            Exit Sub
                        ElseIf sysvalue < ChkNumber(txtdebt.Text) Then

                        ElseIf ChkNumber(txtdebt.Text) = sysvalue Then

                        End If

                    End If
                    dt2.Dispose()
                End If
            End If
            dt1.Dispose()
        End If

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
                If cboSteps.SelectedValue = "9" Then
                    cSql &= " Approves='" & Trim("T") & "',"
                Else
                    cSql &= " Approves='" & Trim("E") & "',"
                End If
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

        cSql = " update pLegalDetail set"
        cSql &= " UndecidedCase='" & Trim(txtUndecidedCaseNo.Text) & "',"
        cSql &= " DecidedCase='" & Trim(txtDecidedCase.Text) & "' "
        cSql &= " WHERE ConID ='" & TxtConid.Text & "'"
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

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
            cSql = "Insert into pLegalDetail (ConID,CloseAccountDate,WriteOffAmount,CloseAccountRemark"
            cSql &= ")"
            cSql &= "  values ("
            cSql &= "'" & Trim(TxtConid.Text) & "',"
            cSql &= "'" & SaveDateDBEng(Trim(mskTranDate.Text)) & "',"
            cSql &= "'" & ChkNumber(txtdebt.Text) & "',"
            cSql &= "'" & Trim(TxtRemark.Text) & "'"
            cSql &= ")"
        ElseIf dt1.Rows.Count > 0 Then
            If cboSteps.SelectedValue = "9" Then
                cSql = "Update  pLegalDetail set "
                cSql &= " CloseAccountDate = '" & SaveDateDBEng(Trim(mskTranDate.Text)) & "',"
                cSql &= " WriteOffAmount = '" & ChkNumber(Trim(txtdebt.Text)) & "',"
                cSql &= " CloseAccountRemark = '" & Trim(TxtRemark.Text) & "' "
                cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"

            ElseIf cboSteps.SelectedValue = "35" Then
                'CloseCaseDate,CloseCaseRemark
                cSql = "Update  pLegalDetail set "
                cSql &= " CloseCaseDate = '" & SaveDateDBEng(Trim(mskTranDate.Text)) & "',"
                cSql &= " CloseCaseRemark = '" & Trim(TxtRemark.Text) & "'"
                cSql &= " WHERE  ConID ='" & TxtConid.Text & "'"
            End If

        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

    End Sub
    Private Sub cboSteps_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSteps.SelectedIndexChanged
        If cboSteps.SelectedIndex > 0 Then
            If cboSteps.SelectedValue = "9" And statusN = "9" Then
                lbldebt.Enabled = True
                txtdebt.Enabled = True
            ElseIf cboSteps.SelectedValue = "35" And statusN = "35" Then
                lbldebt.Enabled = False
                txtdebt.Enabled = False
            End If
        End If
    End Sub
    Private Sub showDetail()
        cSql = "select CloseAccountDate,WriteOffAmount,CloseAccountRemark,CloseCaseDate,CloseCaseRemark"
        cSql &= " from pLegalDetail"
        cSql &= " Where ConID='" & TxtConid.Text & "' "
        dtl = modCommon.GetExecuteDataTable1(cSql)
        If dtl.Rows.Count > 0 Then
            'TxtConid.Text = ""
            If cboSteps.SelectedValue = "9" Then
                mskTranDate.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("CloseAccountDate")))
                txtdebt.Text = ShowNumber(chkDBNull(dtl.Rows(0).Item("WriteOffAmount")))
                TxtRemark.Text = chkDBNull(dtl.Rows(0).Item("CloseAccountRemark"))
            Else
                mskTranDate.Text = ShowDateTH(chkDBNull(dtl.Rows(0).Item("CloseCaseDate")))
                txtdebt.Text = ""
                TxtRemark.Text = chkDBNull(dtl.Rows(0).Item("CloseCaseRemark"))
            End If

        End If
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

    Private Sub txtdebt_LostFocus(sender As Object, e As EventArgs) Handles txtdebt.LostFocus
        txtdebt.Text = ShowNumber(txtdebt.Text)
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