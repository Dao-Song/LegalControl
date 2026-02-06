Public Class FrmGenOut
    Dim caltext As String = ""
    Public ConID As String = ""
    Public LastPayDate As String = ""

    Private Sub FrmGenOut_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next


        DatePickerYear(dtpSDate)
        ClsDTP(dtpLastPayDate)
        DatePickerYear(dtpLastPayDate)
        txtconid.Text = ""
        txtcifName.Text = ""
        caltext = ""
    End Sub

    Private Sub dtpSDate_MouseDown(sender As Object, e As MouseEventArgs) Handles dtpSDate.MouseDown
        If dtpSDate.Checked = False Then ClsDTP(dtpSDate)
    End Sub
    Private Sub dtpSDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSDate.ValueChanged
        DatePickerYear(dtpSDate)
    End Sub

    Private Sub btnGenOut_Click(sender As Object, e As EventArgs) Handles btnGenOut.Click

        Me.Cursor = Cursors.WaitCursor
        Dim GenDate As String = ""
        Try

            'If txtconid.Text.Trim = "" Then
            '    MsgBox("กรุณากรอกสัญญาเลขที่", MsgBoxStyle.Information)
            '    Me.Cursor = Cursors.Default
            '    Exit Sub
            'End If
            If dtpLastPayDate.Checked = False Then
                MsgBox("กรุณากรอก วันที่สิ้นเดือน", MsgBoxStyle.Information)
                dtpSDate.Focus()
                Exit Sub
            End If
            ConID = txtconid.Text.Trim
            GenDate = (dtpLastPayDate.Value.ToString("yyyyMMdd", engDateFormat))
            If ConID = "" Then
                cSql = "select  * from pAppContract where Conid  <> '' and constatus not in('N','S','U') "
                Dim dtG = modCommon.GetExecuteDataTable1(cSql)
                For i = 0 To dtG.Rows.Count - 1
                    ConID = dtG.Rows(i).Item("ConId")
                    GenerateLegalOuts(ConID, GenDate, "SAVE")
                Next
            Else
                GenerateLegalOuts(ConID, GenDate, "SAVE")
            End If

            UpdatepLegalContract(ConID)
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            Me.Close()

        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Critical)
        End Try
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find CIFContract"
        dtpLastPayDate.Checked = True
        dtpLastPayDate.Value = Now
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtconid.Text = frm.ConID
            txtcifName.Text = frm.FindName
        End If
    End Sub
    Public Sub CalDelayContractLG(asDate As String, asConID As String)
        Dim dtC As New DataTable
        Dim dtL As New DataTable
        Dim dtbal As New DataTable
        Dim SumOuts As Double = 0
        Dim SumInts As Double = 0
        Dim IntLeft As Double = 0
        Dim OutLeft As Double = 0
        Dim TmpFrom As String = ""
        Dim TmpDate As String = ""
        Dim NextDate As String = ""
        Dim LastPay As String = ""
        Dim LastPeriod As String = ""
        Dim DelayDate As String = ""
        Dim SPeriod As Integer = 0
        Dim SDelay As Integer = 0
        Dim SConID As String = ""
        Dim DFlag As String = ""
        Dim DeFromtDate As String = ""
        Dim cToDate As String = ""
        Dim DefaultDate As String = ""
        Dim cRecalDate As String = ""
        Dim IntRate As Double = 0
        Dim PeriodAmt As Double = 0
        Dim PenaltyRate As Double = 0
        Dim PrincipleAmt As Double = 0
        Dim Interest As Double = 0
        Dim AppID As String = ""
        Dim Principle As Double = 0
        'asDate = "20230210"
        'cSql = " Select max(mEnDate) as Edate from mCarlendarDate where mEnDate <='" & asDate & "' and mType='M' "
        'dt2 = modCommon.GetExecuteDataTable1(cSql)
        'If dt2.Rows.Count > 0 Then
        '    asDate = dt2.Rows(0).Item("Edate")
        'End If
        'dt2.Dispose()
        asConID = "M.003/2565"
        cSql = "SELECT  *  From pAppContract  Where  ConID ='" & asConID & "'  "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt2.Rows.Count - 1
            Principle = 0
            PrincipleAmt = 0
            SConID = dt2.Rows(i).Item("ConID")
            AppID = dt2.Rows(i).Item("AppID")
            Principle = IIf(IsDBNull(dt2.Rows(i).Item("LoanBalance")), 0, dt2.Rows(i).Item("LoanBalance"))
            cSql = "Select * from  pPaymentMPaid where  ConID ='" & SConID & "' And  " _
                    & " PDate = (select Max(PDate) as PDate from pPaymentMPaid Where ConID = '" & SConID & "')  "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then
                LastPay = dtC.Rows(0).Item("PaidDate")
                LastPeriod = dtC.Rows(0).Item("PDate")
                OutLeft = dtC.Rows(0).Item("PricLeft")
                IntLeft = dtC.Rows(0).Item("IntLeft")

            End If
            If LastPeriod = "" Then
                cSql = "Select conid ,CONVERT(VARCHAR(10),LastPayDate, 112) AS Ldate from  pAppContract where  ConID ='" & SConID & "' "
                dtL = modCommon.GetExecuteDataTable1(cSql)
                If dtL.Rows.Count > 0 Then
                    LastPeriod = chkDBNull(dtL.Rows(0).Item("Ldate"))
                End If
                dtL.Dispose()
            End If
            TmpDate = GetYear(Mid(LastPeriod, 1, 4)) & "-" & Mid(LastPeriod, 5, 2) & "-" & Mid(LastPeriod, 7, 2)
            NextDate = DateAdd("d", 1, TmpDate).ToString("yyyyMMdd", engDateFormat)

            TmpFrom = GetYear(Mid(LastPeriod, 1, 4)) & "-" & Mid(LastPeriod, 5, 2) & "-" & Mid(LastPeriod, 7, 2)
            TmpDate = GetYear(Mid(asDate, 1, 4)) & "-" & Mid(asDate, 5, 2) & "-" & Mid(asDate, 7, 2)
            SDelay = DateDiff("d", TmpFrom, TmpDate)
            TmpFrom = GetYear(Mid(NextDate, 1, 4)) & "-" & Mid(NextDate, 5, 2) & "-" & Mid(NextDate, 7, 2)
            SPeriod = DateDiff("m", TmpFrom, TmpDate)

            DFlag = "Y"
            DefaultDate = GetYear(Mid(TmpFrom, 1, 4)) & "-" & Mid(TmpFrom, 6, 2) & "-" & Mid(TmpFrom, 9, 2)
            Dim TmpDate2 As String = GetYear(Mid(TmpFrom, 1, 4)) & "-" & Mid(TmpFrom, 6, 2) & "-" & Mid(TmpFrom, 9, 2)
            DeFromtDate = DateAdd("d", 5, TmpDate2).ToString("yyyy-MM-dd", engDateFormat)
            cToDate = TmpDate

            If Mid(NextDate, 1, 6) = Mid(asDate, 1, 6) Then
                If Math.Round(IntLeft + OutLeft, 2) <= 0.01 Then
                    SDelay = 0 : SPeriod = 0 : DelayDate = ""
                    DFlag = "N"
                Else
                    DelayDate = NextDate
                End If
            Else
                DelayDate = NextDate
            End If

            If DFlag = "N" Then
                SumInts = 0 : SumOuts = 0
            Else
                CalPastDue(asDate, SConID, "PASTDUE")

                cSql = "SELECT Sum(PrincBal) as PrincDEC, Sum(IntBal) as IntDEC FROM  pPaymentBILL  " _
                             & "where ConID='" & SConID & "'  And CalDate = '" & asDate & "' And BLType = 'PASTDUE'  "
                dtC = modCommon.GetExecuteDataTable1(cSql)
                If dtC.Rows.Count > 0 Then
                    SumOuts = IIf(IsDBNull(dtC.Rows(0).Item("PrincDEC")), 0, dtC.Rows(0).Item("PrincDEC"))
                    SumInts = IIf(IsDBNull(dtC.Rows(0).Item("IntDEC")), 0, dtC.Rows(0).Item("IntDEC"))
                End If
            End If
            cSql = "SELECT  *  From pLoanBalance where conid ='" & asConID & "' "
            dtbal = modCommon.GetExecuteDataTable1(cSql)
            If dtbal.Rows.Count > 0 Then
                PrincipleAmt = dtbal.Rows(0).Item("LoanBalance")
            End If
            If PrincipleAmt <> Principle Then
                If Principle <> 0 Then
                    PrincipleAmt = Principle
                End If
            End If
            cSql = "select  * from pAppInterestRate  where AppID = '" & AppID & "' order by SeqNo DESC"
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then
                IntRate = dtC.Rows(0).Item("IntRate") 'IntRate
                'PeriodAmt = IIf(IsDBNull(dtC.Rows(0).Item("PeriodAmt")), 0, dtC.Rows(0).Item("PeriodAmt"))
            End If

            ''----คำนวณยอดค้างชำระใหม่------
            Dim loanbal As Double = 0

            cSql = "select * from mControl where sysdesc1= 'LOAN' and sysdesc2= 'PENALTYINT' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then PenaltyRate = CDec(ChkNumber(dt2.Rows(0).Item("sysvalue")))

            SumInts = Math.Round(PrincipleAmt * SDelay * (IntRate) / (100 * 365), 2)
            Interest = Math.Round(PrincipleAmt * (PenaltyRate - IntRate) * SDelay / (100 * 365), 2)
            SumOuts = IIf(IsDBNull(dtbal.Rows(0).Item("PeriodAmount")), 0, dtbal.Rows(0).Item("PeriodAmount")) * SPeriod
            cSql = "Update pLoanBalance set AccruedInterest=" & ChkNumber(SumInts) & "
                                                    ,OverdueDays='" & ChkNumber(SDelay) & "'
                                                    ,LastPayDate='" & LastPay & "'
                                                    ,PeriodCost='" & ChkNumber(SPeriod) & "'
                                                    , DefaultDate='" & DefaultDate & "'
                                                    , CalFromDate='" & DeFromtDate & "'
                                                    ,CalToDate='" & cToDate & "'
                                                    ,LoanBalance='" & PrincipleAmt & "'
                                                    ,DefaultInterest='" & Interest & "'
                                                    "
            If SumOuts <> 0 Then
                cSql += " ,OutstandingBalance='" & ChkNumber(SumOuts) & "'"
            End If
            cSql += " WHERE ConID='" & Trim(SConID) & "'"
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Next

    End Sub
    Public Function CalculateAndUpdateLegalOutstanding() As Boolean
        caltext = "CAL"
        dtpLastPayDate.Checked = False
        Return RunLegalOutstandingUpdate()
    End Function

    Private Function RunLegalOutstandingUpdate() As Boolean
        Me.Cursor = Cursors.WaitCursor

        Dim GenDate As String = ""
        Dim GenConID As String = ""

        Try

            cSql = "select * from pLoanBalance"
            cSql &= " where ConID = '" & ConID & "'"
            dt3 = modCommon.GetExecuteDataTable1(cSql)

            If dt3.Rows.Count > 0 Then
                cSql = "Select max(monyear) as LastMon from pAppOutstanding where MonYear <='" & LastPayDate & "' AND  ConID = '" & ConID & "' " ' เพิ่มflag ดูย้อนหลังหรือปัจจุบัน"
                Dim dtL = modCommon.GetExecuteDataTable1(cSql)
                GenDate = dtL.Rows(0).Item("LastMon")

                GenConID = ConID
                GenerateLegalOuts(GenConID, GenDate, "RECALC")
                'UpdatepLegalContract(GenConID)
            End If

            If cErrMsg = "" Then
                Return True
            Else
                MsgBox(cErrMsg, MsgBoxStyle.Critical)
                Return False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
            Return False
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Function

    Private Function btnUpdateRun() As Boolean
        Me.Cursor = Cursors.WaitCursor

        Dim GenDate As String = ""
        Dim GenConID As String = ""

        Try
            If dtpLastPayDate.Checked = False Then
                MsgBox("กรุณากรอก วันที่สิ้นเดือน", MsgBoxStyle.Information)
                dtpLastPayDate.Focus()
                Return False
            End If

            cSql = "select * from pLoanBalance"
            ConID = txtconid.Text.Trim
            If ConID <> "" Then
                cSql &= " where ConID = '" & ConID & "'"
            End If

            dt3 = modCommon.GetExecuteDataTable1(cSql)

            If dt3.Rows.Count > 0 Then
                GenDate = dtpLastPayDate.Value.ToString("yyyyMMdd", engDateFormat)
                'select max(monyear) from pAppOutstanding where MonYear <='20250531' เพิ่มflag ดูย้อนหลังหรือปัจจุบัน
                For Each dr As DataRow In dt3.Rows
                    GenConID = dr("ConID").ToString()

                    GenerateLegalOuts(GenConID, GenDate, "SAVE")
                    UpdatepLegalContract(GenConID)
                Next
            End If

            If cErrMsg = "" Then
                Return True
            Else
                MsgBox(cErrMsg, MsgBoxStyle.Critical)
                Return False
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
            Return False
        Finally
            Me.Cursor = Cursors.Default
        End Try

    End Function

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Me.Cursor = Cursors.WaitCursor
        Dim GenDate As String = ""
        Dim GenConID As String = ""
        cErrMsg = ""
        Try
            If dtpLastPayDate.Checked = False Then
                MsgBox("กรุณากรอก วันที่สิ้นเดือน", MsgBoxStyle.Information)
                dtpLastPayDate.Focus()
                Exit Sub
            End If
            cSql = "select*from pLoanBalance "
            ConID = txtconid.Text.Trim
            If ConID <> "" Then
                cSql += " where ConID = '" & ConID & "'"
            End If
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then
                GenDate = dtpLastPayDate.Value.ToString("yyyyMMdd", engDateFormat)

                For Each dr As DataRow In dt3.Rows
                    GenConID = dr("ConID").ToString()

                    GenerateLegalOuts(GenConID, GenDate, "SAVE")
                    UpdatepLegalContract(GenConID)

                Next
            End If

            If cErrMsg = "" Then
                If caltext = "" Then
                    MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                    Me.Close()
                End If
            Else
                MsgBox(cErrMsg, MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Critical)
        End Try


        Me.Cursor = Cursors.Default
    End Sub
    Private Sub UpdatepLegalContract(conid As String)
        cSql = " Update c set c.ConAmount=x.LoanAmount,c.ConBalance =x.LoanBalance
                 ,c.PeriodAmount=x.PeriodAmount,c.ConPayDate=x.LastPayDate,c.OutstandingBalance=x.OutstandingBalance
                ,c.InterestRate=x.InterestRate,c.AccruedInterest=x.AccruedInterest
                ,c.PeriodCost=x.PeriodCost,c.OverdueDays=x.OverdueDays,c.DefaultInterest=x.DefaultInterest
                ,c.LoanMonth=x.LoanMonth
                 From pLegalContract c
                 inner Join 
                (Select ConID,LoanAmount,LoanBalance,PeriodAmount,LastPayDate,OutstandingBalance,InterestRate,AccruedInterest
                 ,PeriodCost,OverdueDays,DefaultInterest,LoanMonth From pLoanBalance  Where ConID = '" & conid & "')x  
                On c.ConID =x.ConID
                 Where  c.ConID = '" & conid & "'
               "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
    End Sub
    'หาวันแรกของเดือน ที่เป็นวันทำงาน (จันทร์-ศุกร์) จากวันปัจจุบัน  
    Function GetFirstWorkingDayOfMonth(ByVal CurrentDate As DateTime) As DateTime
        With New DateTime(CurrentDate.Year, CurrentDate.Month, 1)
            If .DayOfWeek = DayOfWeek.Saturday Then
                Return .AddDays(2)
            ElseIf .DayOfWeek = DayOfWeek.Sunday Then
                Return .AddDays(1)
            Else
                Return .AddDays(0)
            End If
        End With
    End Function

    'หาวันสุดท้ายของเดือน จากวันปัจจุบัน  
    Function GetLastDayOfMonth(ByVal CurrentDate As DateTime) As DateTime
        With CurrentDate
            Return (New DateTime(.Year, .Month, Date.DaysInMonth(.Year, .Month)))
        End With
    End Function

    Private Sub dtpLastPayDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpLastPayDate.ValueChanged
        DatePickerYear(dtpLastPayDate)
    End Sub
    Private Sub dtpLastPayDate_MouseDown(sender As Object, e As EventArgs) Handles dtpLastPayDate.MouseDown
        If dtpLastPayDate.Checked = False Then ClsDTP(dtpLastPayDate)
    End Sub

End Class


'Private Sub btnGenOut_Click(sender As Object, e As EventArgs) Handles btnGenOut.Click

'    Me.Cursor = Cursors.WaitCursor
'    Dim ConID As String = ""
'    Dim AppID As String = ""
'    Dim LoanMonth As Integer = 0
'    Dim TmpDate As String = ""
'    Dim TmpDate2 As String = ""
'    Dim LastPayDate As String = ""
'    Dim cToDate As String = ""
'    Dim DefaultDate As String = ""
'    Dim cRecalDate As String = ""
'    Dim PrincipleAmt As Double = 0
'    Dim PeriodAmt As Double = 0
'    Dim IntRate As Double = 0
'    Dim DefaultDay As Integer = 0
'    Dim DefaultPeriod As Integer = 0
'    Dim DefaultPrinc As Double = 0
'    Dim DefaultIntAmt As Double = 0
'    Dim LoanAmt As Double = 0
'    Dim CIFNo As String = ""
'    Dim StartDate As String = ""
'    Dim PenaltyRate As Double = 0
'    Dim RunDate = GetDateNow("YMD")
'    Dim AFlag As String = ""
'    Dim dtC As New DataTable
'    Dim GenDate As String = ""
'    Dim LType As String = "F"
'    Dim LegalStatus As String = ""
'    GenDate = (dtpSDate.Value.ToString("yyyyMMdd", engDateFormat))
'    If txtconid.Text.Trim = "" Then
'        MsgBox("กรุณากรอกสัญญาเลขที่", MsgBoxStyle.Information)
'        Me.Cursor = Cursors.Default
'        Exit Sub
'    End If
'    cSql = " Select max(mEnDate) as Edate from mCarlendarDate where mEnDate <='" & GenDate & "' and mType='M' "
'    dt2 = modCommon.GetExecuteDataTable1(cSql)
'    If dt2.Rows.Count > 0 Then
'        GenDate = dt2.Rows(0).Item("Edate")
'    End If
'    dt2.Dispose()

'    cSql = "select * from mControl where sysdesc1= 'LOAN' and sysdesc2= 'PENALTYINT' "
'    dt2 = modCommon.GetExecuteDataTable1(cSql)
'    If dt2.Rows.Count > 0 Then PenaltyRate = CDec(ChkNumber(dt2.Rows(0).Item("sysvalue")))

'    cSql = "Select  * from pAppContract  Where  
'                ConStatus in ('Z') and LegalLetter in ('L','F')"
'    If txtconid.Text.Trim <> "" Then
'        cSql &= " and ConID='" & txtconid.Text.Trim & "' "
'    End If
'    dt1 = modCommon.GetExecuteDataTable1(cSql)
'    If dt1.Rows.Count = 0 Then
'        MsgBox("ไม่พบข้อมูลสินเชื่อ", MsgBoxStyle.Information) '
'        Me.Cursor = Cursors.Default
'        Exit Sub
'    End If
'    For i = 0 To dt1.Rows.Count - 1
'        StartDate = ""
'        LastPayDate = ""
'        AppID = dt1.Rows(i).Item("AppID")
'        ConID = dt1.Rows(i).Item("ConID")
'        CIFNo = dt1.Rows(i).Item("AppCIFNo")
'        LoanMonth = dt1.Rows(i).Item("LoanMonth")
'        LoanAmt = IIf(IsDBNull(dt1.Rows(i).Item("LoanAmount")), 0, dt1.Rows(i).Item("LoanAmount"))
'        PrincipleAmt = IIf(IsDBNull(dt1.Rows(i).Item("LoanBalance")), 0, dt1.Rows(i).Item("LoanBalance"))
'        Dim stdate As New Date
'        If Not IsDBNull(dt1.Rows(i).Item("StartDate")) Then
'            stdate = IIf(IsDBNull(dt1.Rows(i).Item("StartDate")), "", dt1.Rows(i).Item("StartDate"))
'            StartDate = stdate.ToString("yyyy-MM-dd", engDateFormat)
'        Else
'            StartDate = ""
'        End If
'        'TmpDate = IIf(IsDBNull(dt1.Rows(i).Item("StartDate")), "", dt1.Rows(i).Item("StartDate"))
'        'If TmpDate <> "" Then StartDate = Mid(TmpDate, 7, 4) & "-" & Mid(TmpDate, 4, 2) & "-" & Mid(TmpDate, 1, 2)

'        LegalStatus = IIf(IsDBNull(dt1.Rows(i).Item("LegalLetter")), 0, dt1.Rows(i).Item("LegalLetter"))
'        Dim dDate1 As Date
'        If IsDBNull(dt1.Rows(i).Item("LastPayDate")) Then
'            If StartDate <> "" Then
'                dDate1 = CDate(dt1.Rows(i).Item("StartDate"))
'            End If
'            LastPayDate = dDate1.ToString("yyyyMMdd", engDateFormat)
'        Else
'            dDate1 = CDate(dt1.Rows(i).Item("LastPayDate")) 'null = startdate
'            LastPayDate = dDate1.ToString("yyyyMMdd", engDateFormat)
'        End If

'        If LastPayDate <> "" Then
'            cRecalDate = Mid(LastPayDate, 1, 4) & "-" & Mid(LastPayDate, 5, 2) & "-" & Mid(LastPayDate, 7, 2)
'            cToDate = Mid(GenDate, 1, 4) & "-" & Mid(GenDate, 5, 2) & "-" & Mid(GenDate, 7, 2)
'        Else
'            cRecalDate = ""
'            cToDate = ""
'        End If

'        If StartDate <> "" Then
'            DefaultDay = DateDiff("d", cRecalDate, cToDate)
'            DefaultPeriod = DateDiff("m", cRecalDate, cToDate)
'        Else
'            DefaultDay = 0
'            DefaultPeriod = 0
'        End If


'        cSql = "Select  * from pAppIntCalulate  where AppID = '" & AppID & "' "
'        dt2 = modCommon.GetExecuteDataTable1(cSql)
'        If dt2.Rows.Count > 0 Then

'            cSql = "Select  Min(CalDate) as CDate from pAppIntCalulate  where AppID = '" & AppID & "'
'                        And MonEnd = 'M' And PayFlag <> 'F' "
'            dtC = modCommon.GetExecuteDataTable1(cSql)
'            If dtC.Rows.Count > 0 Then TmpDate = chkDBNull(dtC.Rows(0).Item("CDate"))

'            If TmpDate = "" Then
'                cSql = "Select  Min(CalDate) as CDate from pAppIntCalulate  where AppID = '" & AppID & "' 
'                            And MonEnd = 'M' and isnull(PayPno,0) = 1 "
'                dtC = modCommon.GetExecuteDataTable1(cSql)
'                If dtC.Rows.Count > 0 Then TmpDate = chkDBNull(dtC.Rows(0).Item("CDate"))
'                If TmpDate = "" Then
'                    cSql = "Select  Min(CalDate) as CDate from pAppIntCalulate  where AppID = '" & AppID & "'
'                                And MonEnd = 'M' "
'                    dtC = modCommon.GetExecuteDataTable1(cSql)
'                    If dtC.Rows.Count > 0 Then TmpDate = chkDBNull(dtC.Rows(0).Item("CDate"))
'                End If

'            End If
'            TmpDate2 = GetYear(Mid(TmpDate, 1, 4)) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
'            DefaultDate = DateAdd("d", 5, TmpDate2).ToString("yyyyMMdd", engDateFormat)
'            AFlag = "N"

'            If Mid(ConID, 1, 1) = "M" Then
'                If GenDate > DefaultDate Then AFlag = "Y"
'            ElseIf Mid(ConID, 1, 1) = "M" Then
'                If DefaultPeriod > 2 Then AFlag = "Y"
'            End If

'            cSql = "select  * from pAppInterestRate  where AppID = '" & AppID & "' And  SeqNo  = 1  "
'            dtC = modCommon.GetExecuteDataTable1(cSql)
'            If dtC.Rows.Count > 0 Then
'                IntRate = dtC.Rows(0).Item("IntRate")
'                PeriodAmt = IIf(IsDBNull(dtC.Rows(0).Item("PeriodAmt")), 0, dtC.Rows(0).Item("PeriodAmt"))
'            End If

'            DefaultPrinc = Math.Round(PeriodAmt * DefaultPeriod, 2)
'            DefaultIntAmt = Math.Round(PrincipleAmt * (PenaltyRate - IntRate) * DefaultDay / (100 * 365), 2)
'            PrincipleAmt = Math.Round(PrincipleAmt, 2)

'            ''cSql = "Delete pLoanBalance where ConID = '" & ConID & "' And DateTran = '" & GenDate & "' "
'            ''cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
'            cSql = "select*from pLoanBalance where ConID = '" & ConID & "'"
'            dt3 = modCommon.GetExecuteDataTable1(cSql)
'            If dt3.Rows.Count > 0 Then
'                cSql = "Update pLoanBalance set LoanAmount='" & LoanAmt & "', " _
'                                                  & " LoanBalance='" & PrincipleAmt & "', LoanMonth='" & LoanMonth & "',PeriodAmount='" & PeriodAmt & "', DefaultInterest='" & DefaultIntAmt & "'" _
'                                                  & " , OutstandingBalance='" & DefaultPrinc & "', InterestRate='" & IntRate & "',AccruedInterest='0'," _
'                                                  & " PeriodCost='" & DefaultPeriod & "', OverdueDays='" & DefaultDay & "',LastPayDate='" & LastPayDate & "', DefaultDate='" & DefaultDate & "',CalFromDate='" & cRecalDate & "'," _
'                                                  & " CalToDate='" & cToDate & "', UpdateDate ='" & RunDate & "' " _
'                                                  & " WHERE ConID='" & Trim(ConID) & "' "
'            Else
'                cSql = "Insert into pLoanBalance (ConID, DateTran, StartDate, ConStatus, SubStatus, ConCIFNo, LoanAmount, " _
'                                                   & " LoanBalance, LoanMonth,PeriodAmount, DefaultInterest, OutstandingBalance, InterestRate,AccruedInterest," _
'                                                   & " PeriodCost, OverdueDays,LastPayDate, DefaultDate,CalFromDate, CalToDate, LegalStatus, UpdateDate) values ('" _
'                                                   & ConID & "','" & GenDate & "','" & StartDate & "','Z','" & LegalStatus & "','" & CIFNo & "'," & LoanAmt & "," _
'                                                   & PrincipleAmt & "," & LoanMonth & "," & PeriodAmt & "," & DefaultIntAmt & "," & DefaultPrinc & "," _
'                                                   & IntRate & ",0," & DefaultPeriod & "," & DefaultDay & ",'" & LastPayDate & "','" & DefaultDate & "','" _
'                                                   & cRecalDate & "','" & cToDate & "','A','" & RunDate & "') "
'            End If
'            dt3.Dispose()
'            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)


'            cSql = "Select  Min(CalDate) as CDate from pAppIntCalulate  where ConID = '" & txtconid.Text.Trim & "'
'                        And MonEnd = 'M' And PayFlag <> 'F' "
'            dtC = modCommon.GetExecuteDataTable1(cSql)
'            If dtC.Rows.Count > 0 Then TmpDate = chkDBNull(dtC.Rows(0).Item("CDate"))

'            If TmpDate = "" Then
'                cSql = "Select  Min(CalDate) as CDate from pAppIntCalulate  where ConID = '" & txtconid.Text.Trim & "' 
'                            And MonEnd = 'M' and isnull(PayPno,0) = 1 "
'                dtC = modCommon.GetExecuteDataTable1(cSql)
'                If dtC.Rows.Count > 0 Then TmpDate = chkDBNull(dtC.Rows(0).Item("CDate"))
'                If TmpDate = "" Then
'                    cSql = "Select  Min(CalDate) as CDate from pAppIntCalulate  where ConID = '" & txtconid.Text.Trim & "'
'                                And MonEnd = 'M' "
'                    dtC = modCommon.GetExecuteDataTable1(cSql)
'                    If dtC.Rows.Count > 0 Then TmpDate = chkDBNull(dtC.Rows(0).Item("CDate"))
'                End If

'            End If
'            If TmpDate2 <> "" Then
'                TmpDate2 = GetYear(Mid(TmpDate, 1, 4)) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
'                DefaultDate = DateAdd("d", 5, TmpDate2).ToString("yyyyMMdd", engDateFormat)
'                AFlag = "N"
'            Else
'                DefaultDate = ""
'            End If


'            If Mid(ConID, 1, 1) = "M" Then
'                If GenDate > DefaultDate Then AFlag = "Y"
'            ElseIf Mid(ConID, 1, 1) = "M" Then
'                If DefaultPeriod > 2 Then AFlag = "Y"
'            End If

'            cSql = "select  * from pAppInterestRate  where AppID = '" & AppID & "' And  SeqNo  = 1  "
'            dtC = modCommon.GetExecuteDataTable1(cSql)
'            If dtC.Rows.Count > 0 Then
'                IntRate = dtC.Rows(0).Item("IntRate")
'                PeriodAmt = IIf(IsDBNull(dtC.Rows(0).Item("PeriodAmt")), 0, dtC.Rows(0).Item("PeriodAmt"))
'            End If

'            DefaultPrinc = Math.Round(PeriodAmt * DefaultPeriod, 2)
'            DefaultIntAmt = Math.Round(PrincipleAmt * (PenaltyRate - IntRate) * DefaultDay / (100 * 365), 2)
'            PrincipleAmt = Math.Round(PrincipleAmt, 2)

'            cSql = "select*from pLoanBalance where ConID = '" & ConID & "'"
'            dt3 = modCommon.GetExecuteDataTable1(cSql)
'            If dt3.Rows.Count > 0 Then
'                cSql = "Update pLoanBalance set LoanAmount='" & LoanAmt & "', " _
'                                                  & " LoanBalance='" & PrincipleAmt & "', LoanMonth='" & LoanMonth & "',PeriodAmount='" & PeriodAmt & "', DefaultInterest='" & DefaultIntAmt & "'" _
'                                                  & " , OutstandingBalance='" & DefaultPrinc & "', InterestRate='" & IntRate & "',AccruedInterest='0'," _
'                                                  & " PeriodCost='" & DefaultPeriod & "', OverdueDays='" & DefaultDay & "',LastPayDate='" & LastPayDate & "', DefaultDate='" & DefaultDate & "',CalFromDate='" & cRecalDate & "'," _
'                                                  & " CalToDate='" & cToDate & "', UpdateDate ='" & RunDate & "' " _
'                                                  & " WHERE ConID='" & Trim(ConID) & "' "
'            Else
'                cSql = "Insert into pLoanBalance (ConID, DateTran, StartDate, ConStatus, SubStatus, ConCIFNo, LoanAmount, " _
'                                                   & " LoanBalance, LoanMonth,PeriodAmount, DefaultInterest, OutstandingBalance, InterestRate,AccruedInterest," _
'                                                   & " PeriodCost, OverdueDays,LastPayDate, DefaultDate,CalFromDate, CalToDate, LegalStatus, UpdateDate) values ('" _
'                                                   & ConID & "','" & GenDate & "','" & StartDate & "','Z','" & LegalStatus & "','" & CIFNo & "'," & LoanAmt & "," _
'                                                   & PrincipleAmt & "," & LoanMonth & "," & PeriodAmt & "," & DefaultIntAmt & "," & DefaultPrinc & "," _
'                                                   & IntRate & ",0," & DefaultPeriod & "," & DefaultDay & ",'" & LastPayDate & "','" & DefaultDate & "','" _
'                                                   & cRecalDate & "','" & cToDate & "','A','" & RunDate & "') "
'            End If
'            dt3.Dispose()
'            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

'            'update ยอด
'            CalDelayContractLG(GenDate, txtconid.Text)

'        End If
'        dt2.Dispose()
'        UpdatepLegalContract(ConID)
'    Next

'    If cErrMsg = "" Then
'        MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
'    Else
'        MsgBox(cErrMsg, MsgBoxStyle.Critical)
'    End If
'    Me.Cursor = Cursors.Default
'End Sub

'Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

'    Dim asDate As String = (dtpSDate.Value.ToString("yyyyMMdd", engDateFormat)) 'Now.ToString("yyyyMMdd", engDateFormat)
'    Dim dtC As New DataTable
'    Dim dtL As New DataTable
'    Dim dtbal As New DataTable
'    Dim AppID As String = ""
'    Dim SumOuts As Double = 0
'    Dim SumInts As Double = 0
'    Dim IntLeft As Double = 0
'    Dim OutLeft As Double = 0
'    Dim TmpFrom As String = ""
'    Dim TmpDate As String = ""
'    Dim NextDate As String = ""
'    Dim LastPay As String = ""
'    Dim LastPeriod As String = ""
'    Dim DelayDate As String = ""
'    Dim SPeriod As Integer = 0
'    Dim SDelay As Integer = 0
'    Dim SConID As String = ""
'    Dim DFlag As String = ""
'    Dim DeFromtDate As String = ""
'    Dim cToDate As String = ""
'    Dim IntRate As Double = 0
'    Dim PeriodAmt As Double = 0
'    Dim PenaltyRate As Double = 0
'    Dim PrincipleAmt As Double = 0
'    Dim Interest As Double = 0
'    Me.Cursor = Cursors.WaitCursor

'    ' asDate = "20220810"
'    'cSql = " Select max(mEnDate) as Edate from mCarlendarDate where mEnDate <='" & asDate & "' and mType='M' "
'    'dt2 = modCommon.GetExecuteDataTable1(cSql)
'    'If dt2.Rows.Count > 0 Then
'    '    asDate = dt2.Rows(0).Item("Edate")
'    'End If
'    'dt2.Dispose()

'    cSql = "SELECT  *  From pLoanBalance where conid not in (Select ConID From pLegalContract where ISNULL(Approves,'') in ('T','E'))"
'    If txtconid.Text <> "" Then
'        cSql += " and  ConID ='" & txtconid.Text.Trim & "' "
'    End If
'    dt1 = modCommon.GetExecuteDataTable1(cSql)
'    For i = 0 To dt1.Rows.Count - 1
'        SConID = dt1.Rows(i).Item("ConID")
'        'If SConID = "M.003/2565" Then
'        '    SConID = dt1.Rows(i).Item("ConID")
'        'End If
'        PrincipleAmt = dt1.Rows(i).Item("LoanBalance")
'        cSql = "Select * from  pPaymentMPaid where  ConID ='" & SConID & "' And  " _
'                    & " PDate = (select Max(PDate) as PDate from pPaymentMPaid Where ConID = '" & SConID & "')  "
'        dtC = modCommon.GetExecuteDataTable1(cSql)
'        If dtC.Rows.Count > 0 Then
'            LastPay = dtC.Rows(0).Item("PaidDate")
'            LastPeriod = dtC.Rows(0).Item("PDate")
'            OutLeft = dtC.Rows(0).Item("PricLeft")
'            IntLeft = dtC.Rows(0).Item("IntLeft")
'        End If
'        If LastPeriod = "" Then
'            cSql = "Select conid ,CONVERT(VARCHAR(10),LastPayDate, 112) AS Ldate from  pAppContract where  ConID ='" & SConID & "' "
'            dtL = modCommon.GetExecuteDataTable1(cSql)
'            If dtL.Rows.Count > 0 Then
'                LastPeriod = chkDBNull(dtL.Rows(0).Item("Ldate"))
'            End If
'            dtL.Dispose()
'        End If
'        If dtpLastPayDate.Checked = True Then
'            LastPeriod = dtpLastPayDate.Value.ToString("yyyyMMdd", engDateFormat)
'            LastPay = dtpLastPayDate.Value.ToString("yyyyMMdd", engDateFormat)
'        End If

'        TmpDate = GetYear(Mid(LastPeriod, 1, 4)) & "-" & Mid(LastPeriod, 5, 2) & "-" & Mid(LastPeriod, 7, 2)
'        NextDate = DateAdd("d", 1, TmpDate).ToString("yyyyMMdd", engDateFormat)
'        TmpFrom = GetYear(Mid(NextDate, 1, 4)) & "-" & Mid(NextDate, 5, 2) & "-" & Mid(NextDate, 7, 2)
'        TmpDate = GetYear(Mid(asDate, 1, 4)) & "-" & Mid(asDate, 5, 2) & "-" & Mid(asDate, 7, 2)
'        SPeriod = DateDiff("m", TmpFrom, TmpDate)
'        DFlag = "Y"
'        asDate = (dtpSDate.Value.ToString("yyyyMMdd", engDateFormat))
'        TmpFrom = GetYear(Mid(LastPeriod, 1, 4)) & "-" & Mid(LastPeriod, 5, 2) & "-" & Mid(LastPeriod, 7, 2)
'        TmpDate = GetYear(Mid(asDate, 1, 4)) & "-" & Mid(asDate, 5, 2) & "-" & Mid(asDate, 7, 2)
'        SDelay = DateDiff("d", TmpFrom, TmpDate)

'        Dim TmpDate2 As String = GetYear(Mid(TmpFrom, 1, 4)) & "-" & Mid(TmpFrom, 6, 2) & "-" & Mid(TmpFrom, 9, 2)
'        Dim oaDate As New DateTime '= DateTime.FromOADate(0)
'        oaDate = New DateTime(GetYear(Mid(TmpFrom, 1, 4)), Mid(TmpFrom, 6, 2), 1, 0, 0, 0)
'        oaDate = GetLastDayOfMonth(oaDate)
'        If TmpDate2 = oaDate.ToString("yyyy-MM-dd") Then
'            DeFromtDate = TmpDate2
'        Else
'            DeFromtDate = DateAdd("d", 5, TmpDate2).ToString("yyyy-MM-dd", engDateFormat)
'        End If
'        DeFromtDate = DateAdd("d", 5, TmpDate2).ToString("yyyy-MM-dd", engDateFormat)
'        cToDate = TmpDate

'        If Mid(NextDate, 1, 6) = Mid(asDate, 1, 6) Then
'            If Math.Round(IntLeft + OutLeft, 2) <= 0.01 Then
'                SDelay = 0 : SPeriod = 0 : DelayDate = ""
'                DFlag = "N"
'            Else
'                DelayDate = NextDate
'            End If
'        Else
'            DelayDate = NextDate
'        End If

'        If DFlag = "N" Then
'            SumInts = 0 : SumOuts = 0
'        Else
'            ''----------------------------------------------------------

'            CalPastDue(asDate, SConID, "PASTDUE")

'            cSql = "SELECT Sum(PrincBal) as PrincDEC, Sum(IntBal) as IntDEC FROM  pPaymentBILL  " _
'                             & "where ConID='" & SConID & "'  And CalDate = '" & asDate & "' And BLType = 'PASTDUE'  "
'            dtC = modCommon.GetExecuteDataTable1(cSql)
'            If dtC.Rows.Count > 0 Then
'                SumOuts = IIf(IsDBNull(dtC.Rows(0).Item("PrincDEC")), 0, dtC.Rows(0).Item("PrincDEC"))
'                SumInts = IIf(IsDBNull(dtC.Rows(0).Item("IntDEC")), 0, dtC.Rows(0).Item("IntDEC"))

'            End If
'            SumOuts = IIf(IsDBNull(dt1.Rows(i).Item("PeriodAmount")), 0, dt1.Rows(i).Item("PeriodAmount")) * SPeriod
'            ''----------------------------------------------

'            'cSql = "SELECT Sum(PrincDEC) as PrincDEC, Sum(IntDEC) as IntDEC FROM  pAppIntCalulate  " _
'            '         & "where ConID='" & SConID & "'  And CalDate > '" & DelayDate & "' And CalDate < '" & asDate & "' And MonEnd = 'M'  "
'            'dtC = modCommon.GetExecuteDataTable1(cSql)
'            'If dtC.Rows.Count > 0 Then
'            '    SumOuts = IIf(IsDBNull(dtC.Rows(0).Item("PrincDEC")), 0, dtC.Rows(0).Item("PrincDEC")) + OutLeft
'            '    SumInts = IIf(IsDBNull(dtC.Rows(0).Item("IntDEC")), 0, dtC.Rows(0).Item("IntDEC")) + IntLeft
'            'End If
'        End If
'        cSql = "Select  * from pAppContract  Where "
'        If txtconid.Text.Trim <> "" Then
'            cSql &= " ConID='" & txtconid.Text.Trim & "' "
'        Else
'            cSql &= " ConID='" & SConID & "' "
'        End If
'        Dim Principle As Double = 0
'        dt2 = modCommon.GetExecuteDataTable1(cSql)
'        If dt2.Rows.Count > 0 Then
'            AppID = dt2.Rows(0).Item("AppID")
'            Principle = IIf(IsDBNull(dt2.Rows(0).Item("LoanBalance")), 0, dt2.Rows(0).Item("LoanBalance"))
'        End If
'        If PrincipleAmt <> Principle Then
'            If Principle <> 0 Then
'                PrincipleAmt = Principle
'            End If
'        End If

'        cSql = "select  * from pAppInterestRate  where AppID = '" & AppID & "' order by SeqNo DESC"
'        dtC = modCommon.GetExecuteDataTable1(cSql)
'        If dtC.Rows.Count > 0 Then
'            IntRate = dtC.Rows(0).Item("IntRate") 'IntRate
'            PeriodAmt = IIf(IsDBNull(dtC.Rows(0).Item("PeriodAmt")), 0, dtC.Rows(0).Item("PeriodAmt"))
'        End If


'        ''----คำนวณยอดค้างชำระใหม่------
'        Dim loanbal As Double = 0

'        cSql = "select * from mControl where sysdesc1= 'LOAN' and sysdesc2= 'PENALTYINT' "
'        dt2 = modCommon.GetExecuteDataTable1(cSql)
'        If dt2.Rows.Count > 0 Then PenaltyRate = CDec(ChkNumber(dt2.Rows(0).Item("sysvalue")))

'        SumInts = Math.Round(PrincipleAmt * SDelay * (IntRate) / (100 * 365), 2) 'ดอกเบี้ยค้างชำระ
'        Interest = Math.Round(PrincipleAmt * (PenaltyRate - IntRate) * SDelay / (100 * 365), 2) 'ดอกเบี้ยผิดนัด

'        cSql = "Update pLoanBalance set AccruedInterest=" & ChkNumber(SumInts) & "
'                                                    ,OverdueDays='" & ChkNumber(SDelay) & "'
'                                                    ,LastPayDate='" & LastPay & "'
'                                                    ,PeriodCost='" & ChkNumber(SPeriod) & "'
'                                                    , CalFromDate='" & DeFromtDate & "'
'                                                    ,CalToDate='" & cToDate & "'
'                                                    , InterestRate='" & IntRate & "'
'                                                    ,LoanBalance='" & PrincipleAmt & "'
'                                                    ,DefaultInterest='" & Interest & "'
'                                                    ,DefaultInterest='" & Interest & "'
'                                                    ,PeriodAmount='" & PeriodAmt & "'
'                                                    "
'        If SumOuts <> 0 Then
'            cSql += " ,OutstandingBalance='" & ChkNumber(SumOuts) & "'"
'        End If
'        cSql += " WHERE ConID='" & Trim(SConID) & "'"
'        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

'        Dim dtchk As New DataTable
'        cSql = "Select  * from pAppContract  Where ConID='" & Trim(SConID) & "'"
'        dtchk = modCommon.GetExecuteDataTable1(cSql)
'        If dtchk.Rows.Count > 0 Then
'            Dim LoanAmt As Double = IIf(IsDBNull(dtchk.Rows(0).Item("LoanAmount")), 0, dtchk.Rows(0).Item("LoanAmount"))
'            'IIf(IsDBNull(dtchk.Rows(0).Item("TopUpAmount")), 0, dtchk.Rows(0).Item("TopUpAmount"))

'            cSql = "Update pLoanBalance set LoanMonth=" & dtchk.Rows(0).Item("LoanMonth") & " "
'            If LoanAmt <> 0 Then
'                cSql += "  ,LoanAmount='" & ChkNumber(LoanAmt) & "' "
'            Else
'                LoanAmt = IIf(IsDBNull(dtchk.Rows(0).Item("LoanAmount")), 0, dtchk.Rows(0).Item("LoanAmount"))
'                cSql += "  ,LoanAmount='" & ChkNumber(LoanAmt) & "' "
'            End If

'            cSql += " WHERE ConID='" & Trim(SConID) & "'"
'            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
'        End If
'        UpdatepLegalContract(SConID)
'    Next



'    If cErrMsg = "" Then
'        If caltext = "" Then
'            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
'        End If
'    Else
'        MsgBox(cErrMsg, MsgBoxStyle.Critical)
'    End If
'    Me.Cursor = Cursors.Default
'End Sub