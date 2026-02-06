Module ModForLoan
    Public opf As New OpenFileDialog
    Public opfPath As String = ""
    Public opfName As String = ""
    Public opfFull As String = ""
    Public opfPic As String = ""
    Public collstats As String = ""
    Public DayNo As Integer = 0

    Public Function IDCardCheckDigit(IDValue As String) As String
        Dim AVal As Double
        Dim CVal As Double
        Dim DMod As Integer
        Dim Cnt As Integer

        Cnt = Len(IDValue)
        If Cnt < 12 Then
            IDCardCheckDigit = "E"
            Exit Function
        End If
        AVal = CDec(Mid(IDValue, 1, 1)) * 13 + CDec(Mid(IDValue, 2, 1)) * 12 +
               CDec(Mid(IDValue, 3, 1)) * 11 + CDec(Mid(IDValue, 4, 1)) * 10 +
               CDec(Mid(IDValue, 5, 1)) * 9 + CDec(Mid(IDValue, 6, 1)) * 8 +
               CDec(Mid(IDValue, 7, 1)) * 7 + CDec(Mid(IDValue, 8, 1)) * 6 +
               CDec(Mid(IDValue, 9, 1)) * 5 + CDec(Mid(IDValue, 10, 1)) * 4 +
               CDec(Mid(IDValue, 11, 1)) * 3 + +CDec(Mid(IDValue, 12, 1)) * 2
        DMod = AVal Mod 11
        CVal = 11 - DMod
        If Len(CVal) = 1 Then
            IDCardCheckDigit = CVal
        Else
            IDCardCheckDigit = Mid(CVal, 2, 1)
        End If

    End Function

    Public Function LeapYear(myYear As Integer) As Double
        Dim bbResult As Double = 0
        Dim bbInt As Integer = 0

        bbResult = myYear / 4
        bbInt = Int(bbResult)

        LeapYear = bbResult - bbInt

    End Function

    Public Function MonthEndDate(mytext As String) As String
        '  Lastdate = MonthEndDate(“201907”)  'find last day in month format mytext = "yyyymm"
        Dim mday As String
        Dim eyear As String = ""

        MonthEndDate = ""   'MonthEndDate = eyear & mday & "31"
        eyear = (Val(Left(mytext, 4)))
        mday = Mid(mytext, 5, 2)
        Select Case mday
            Case "01", "03", "05", "07", "08", "10", "12"
                MonthEndDate = "31"
            Case "02"
                If (Val((eyear) Mod 4) = 0) Then
                    MonthEndDate = "29"
                Else
                    MonthEndDate = "28"
                End If
            Case "04", "06", "09", "11"
                MonthEndDate = "30"
            Case Else
        End Select

    End Function

    Public Function THAIDate(myDate As String) As String   '( dd/mm/yyyy)
        Dim Mon As String = ""
        Dim Dday As Integer = 0

        Dday = Mid(myDate, 1, 2)
        Select Case Mid(myDate, 4, 2)
            Case "01"
                Mon = " ม.ค. "
            Case "02"
                Mon = " ก.พ. "
            Case "03"
                Mon = " มี.ค. "
            Case "04"
                Mon = " เม.ย. "
            Case "05"
                Mon = " พ.ค. "
            Case "06"
                Mon = " มิ.ย. "
            Case "07"
                Mon = " ก.ค. "
            Case "08"
                Mon = " ส.ค. "
            Case "09"
                Mon = " ก.ย. "
            Case "10"
                Mon = " ต.ค. "
            Case "11"
                Mon = " พ.ย. "
            Case "12"
                Mon = " ธ.ค. "
        End Select
        THAIDate = Format(Dday, "#0") & Mon & Mid(myDate, 9, 2)
    End Function

    Public Function THAIDateFull(myDate As String) As String   '( dd/mm/yyyy)
        Dim Mon As String = ""
        Dim Dday As Integer = 0

        Dday = Mid(myDate, 1, 2)
        Select Case Mid(myDate, 4, 2)
            Case "01"
                Mon = " มกราคม "
            Case "02"
                Mon = " กุมภาพันธ์ "
            Case "03"
                Mon = " มีนาคม "
            Case "04"
                Mon = " เมษายน "
            Case "05"
                Mon = " พฤษภาคม "
            Case "06"
                Mon = " มิถุนายน "
            Case "07"
                Mon = " กรกฎาคม "
            Case "08"
                Mon = " สิงหาคม "
            Case "09"
                Mon = " กันยายน "
            Case "10"
                Mon = " ตุลาคม "
            Case "11"
                Mon = " พฤศจิกายน "
            Case "12"
                Mon = " ธันวาคม "
        End Select
        THAIDateFull = Format(Dday, "#0") & Mon & Mid(myDate, 7, 4)
    End Function

    Public Function THAIMonth(SendDate As String) As String   '( yyyymmdd)
        Select Case Mid(SendDate, 5, 2)
            Case "01"
                THAIMonth = "มกราคม"
            Case "02"
                THAIMonth = "กุมภาพันธ์"
            Case "03"
                THAIMonth = "มีนาคม"
            Case "04"
                THAIMonth = "เมษายน"
            Case "05"
                THAIMonth = "พฤษภาคม"
            Case "06"
                THAIMonth = "มิถุนายน"
            Case "07"
                THAIMonth = "กรกฎาคม"
            Case "08"
                THAIMonth = "สิงหาคม"
            Case "09"
                THAIMonth = "กันยายน"
            Case "10"
                THAIMonth = "ตุลาคม"
            Case "11"
                THAIMonth = "พฤศจิกายน"
            Case "12"
                THAIMonth = "ธันวาคม"
        End Select
    End Function

    Public Function GenCollNo(as_CIF As String) As String
        Dim dtgen As New DataTable
        Dim c_Year As String
        Dim c_SaveDate As String
        Dim c_Check As String
        Dim c_Seq As Integer = 0
        c_Year = Mid(GetDateNow("YMD"), 1, 4)
        c_SaveDate = GetSaveDate()

        cSql = "Select max(collNo) as CollNo From pCollatMain where CIFNo ='" & as_CIF & "'  "
        dtgen = GetExecuteDataTable1(cSql)
        If dtgen.Rows.Count = 0 Then
            c_Seq = "0001"
        Else
            c_Check = IIf(IsDBNull(dtgen.Rows(0).Item("CollNo")), "0000000000", dtgen.Rows(0).Item("CollNo"))
            c_Seq = Int(Mid(c_Check, 7, 4)) + 1
        End If
        dtgen.Dispose()
        Return as_CIF & Format(c_Seq, "0000")

    End Function

    Public Function GenCollReferNo(asMode As String, asCode As String) As String
        Dim dtgen As New DataTable
        Dim c_Year As String
        Dim c_SaveDate As String
        Dim c_Seq As Integer = 0
        Dim CollReferNo As String = ""
        c_Year = Mid(GetDateNow("YMD"), 1, 4)
        c_SaveDate = GetSaveDate()

        cSql = "Select * From pReferenceNo where pRefTrans ='" & asMode & "' and pRefPrefix ='" & asCode & "' " _
            & "and  pRefYear = '" & c_Year & "' and pRefBran ='CLC' "
        dtgen = GetExecuteDataTable1(cSql)
        If dtgen.Rows.Count = 0 Then
            c_Seq = 1
            cSql = "Insert into pReferenceNo (pRefTrans,pRefPrefix,pRefYear,pRefSeq,LastUpdate,UserCode,pRefBran) " _
                & "values('" & asMode & "','" & asCode & "','" & c_Year & "','" & c_Seq & "', " _
                & "'" & c_SaveDate & "','" & cUserID & "', 'CLC' )"
        Else
            c_Seq = Int(dtgen.Rows(0).Item("pRefSeq")) + 1
            cSql = "Update pReferenceNo set pRefSeq =" & c_Seq & ",LastUpdate ='" & c_SaveDate & "', UserCode ='" & cUserID & "' " _
                & "Where pRefTrans ='" & asMode & "' and pRefPrefix ='" & asCode & "' " _
                & "and  pRefYear = '" & c_Year & "' and pRefBran ='CLC' "

        End If
        dtgen.Dispose()
        GetExecuteNonQueryTran(cSql)

        CollReferNo = "CL" & Mid(c_Year, 3, 2) & c_Seq.ToString("000000")
        Return CollReferNo

    End Function

    Public Function GenAppNo(as_Year As String) As String
        Dim dtgen2 As New DataTable
        Dim c_Year As String ''appno = A62000001
        Dim c_SaveDate As String
        Dim c_Check As String
        Dim c_Seq As Integer = 0
        c_Year = Mid(GetDateNow("YMD"), 1, 4)
        c_SaveDate = GetSaveDate()

        cSql = "Select max(AppId) as AppID From pAppContract where substring(AppID,2,2) ='" & Mid(as_Year, 3, 2) & "'  "
        dtgen2 = GetExecuteDataTable1(cSql)
        If dtgen2.Rows.Count = 0 Then
            c_Seq = "000001"
        Else
            c_Check = IIf(IsDBNull(dtgen2.Rows(0).Item("AppID")), "000000000", dtgen2.Rows(0).Item("AppID"))
            c_Check = Mid(c_Check, 4, 6)
            c_Seq = Val(c_Check) + 1
        End If
        dtgen2.Dispose()
        Return "A" & Mid(as_Year, 3, 2) & Format(c_Seq, "000000")

    End Function

    Public Function GenVoucherNo(asRef As String, asYear As String) As String
        Dim ls_para As String
        Dim ls_seq As Integer
        Dim Up_Seq As String = ""
        Dim dtG As New DataTable

        ls_para = Mid(asYear, 1, 4) & "0101"
        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'RUNNO' and sysdesc2 = '" & asRef & "'  And sysdate = '" & ls_para & "'  "
        dtG = modCommon.GetExecuteDataTable2(cSql)
        If dtG.Rows.Count > 0 Then
            ls_seq = Val(dtG.Rows(0).Item("sysvalue")) + 1
            Up_Seq = Format(ls_seq, "#0")
            cSql = "Update mControl set sysvalue = '" & Up_Seq & "' Where sysdesc1 = 'RUNNO' And  " &
                   "sysdesc2 = '" & asRef & "' And sysdate= '" & ls_para & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            ls_seq = 1
            cSql = "insert into mControl (sysdesc1, sysdesc2, sysdate, sysvalue, sysvalue2, sysvalue3) " &
                "values ('RUNNO','" & asRef & "','" & ls_para & "','1','','') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If
        dtG.Dispose()

        GenVoucherNo = asRef & Mid(asYear, 3, 4) & Format(ls_seq, "000000")

        Return GenVoucherNo

    End Function

    Public Function GenPaymentNo(asRef As String, asYear As String) As String
        Dim ls_para As String
        Dim ls_seq As Integer
        Dim Up_Seq As String = ""
        Dim dtG As New DataTable

        ls_para = asYear & "0101"
        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'RUNNO' and sysdesc2 = '" & asRef & "' " &
                " And substring(sysdate,1,4) = '" & asYear & "'  "
        dtG = modCommon.GetExecuteDataTable2(cSql)
        If dtG.Rows.Count > 0 Then
            ls_seq = Val(dtG.Rows(0).Item("sysvalue")) + 1
            Up_Seq = Format(ls_seq, "#0")
            cSql = "Update mControl set sysvalue = '" & Up_Seq & "' Where sysdesc1 = 'RUNNO' And  " &
                   "sysdesc2 = '" & asRef & "' And sysdate= '" & ls_para & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            ls_seq = 1
            cSql = "insert into mControl (sysdesc1, sysdesc2, sysdate, sysvalue, sysvalue2, sysvalue3) " &
                "values ('RUNNO','" & asRef & "','" & ls_para & "','1','','') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If
        dtG.Dispose()
        GenPaymentNo = asRef & Mid(asYear, 3, 2) & Format(ls_seq, "000000")

        Return GenPaymentNo

    End Function

    Public Function GenContractNo(asMode As String, asCode As String, asYear As String) As String
        Dim dtgen As New DataTable
        Dim c_Year As String
        Dim c_SaveDate As String
        Dim c_Seq As Integer = 0

        'c_Year = Mid(GetDateNow("YMD"), 1, 4)
        c_Year = asYear
        c_SaveDate = GetSaveDate()

        cSql = "Select * From pReferenceNo where pRefTrans ='" & asMode & "' and pRefPrefix ='" & asCode & "' " _
            & "and  pRefYear = '" & c_Year & "' "
        dtgen = GetExecuteDataTable1(cSql)
        If dtgen.Rows.Count = 0 Then
            c_Seq = 1
            cSql = "Insert into pReferenceNo (pRefTrans, pRefBran, pRefPrefix, pRefYear, pRefSeq, LastUpdate, UserCode) " _
                & "values('" & asMode & "','" & asMode & "','" & asCode & "','" & c_Year & "'," & c_Seq & ",'" & c_SaveDate & "','" & cUserID & "')"
        Else
            c_Seq = Int(dtgen.Rows(0).Item("pRefSeq")) + 1
            cSql = "Update pReferenceNo set pRefSeq =" & c_Seq & ",LastUpdate ='" & c_SaveDate & "', UserCode ='" & cUserID & "' " _
                & "Where pRefTrans ='" & asMode & "' and pRefPrefix ='" & asCode & "' " _
                & "and  pRefYear = '" & c_Year & "' "
        End If
        GetExecuteNonQuery(cSql)
        dtgen.Dispose()

        GenContractNo = asCode & Format(c_Seq, "000") & "/" & Format(c_Year + 543, "0000")

        Return GenContractNo

    End Function

    Public Function GenReceiptNo(asRef As String, asYear As String) As String
        Dim ls_para As String
        Dim ls_seq As Integer
        Dim Up_Seq As String = ""
        Dim dtG As New DataTable

        ls_para = asYear
        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'RUNNO' and sysdesc2 = '" & asRef & "' " &
                " And substring(sysdate,1,6) = '" & asYear & "'  "
        dtG = modCommon.GetExecuteDataTable2(cSql)
        If dtG.Rows.Count > 0 Then
            ls_seq = Val(dtG.Rows(0).Item("sysvalue")) + 1
            Up_Seq = Format(ls_seq, "#0")
            cSql = "Update mControl set sysvalue = '" & Up_Seq & "' Where sysdesc1 = 'RUNNO' And  " &
                   "sysdesc2 = '" & asRef & "' And sysdate= '" & ls_para & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            ls_seq = 1
            cSql = "insert into mControl (sysdesc1, sysdesc2, sysdate, sysvalue, sysvalue2, sysvalue3) " &
                "values ('RUNNO','" & asRef & "','" & ls_para & "','1','','') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If
        dtG.Dispose()

        GenReceiptNo = asRef & Mid(asYear, 3, 4) & Format(ls_seq, "000")

        Return GenReceiptNo

    End Function

    Public Function ConVDate8YMDtoTH(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            If Mid(as_YMDDate, 1, 4) > 2500 Then
                If Mid(as_YMDDate, 1, 4) > 3000 Then
                    as_date = (CDbl(Mid(as_YMDDate, 1, 4)) - 543) & Mid(as_YMDDate, 5, 2) & Mid(as_YMDDate, 7, 2)
                Else
                    as_date = Mid(as_YMDDate, 1, 4) & Mid(as_YMDDate, 5, 2) & Mid(as_YMDDate, 7, 2)
                End If
            Else
                as_date = (CDbl(Mid(as_YMDDate, 1, 4)) + 543) & Mid(as_YMDDate, 5, 2) & Mid(as_YMDDate, 7, 2)
            End If
        End If
            Return as_date
    End Function

    Public Sub GenAuditRiskReport(UserSelect As String, DateSelect As String)
        Dim SysRun As String = Now.ToString("yyyyMMdd", THDateFormat)
        Dim ShowDateB As String = GetYear(Mid(DateSelect, 1, 4)) & "-" & Mid(DateSelect, 5, 2) & "-" & Mid(DateSelect, 7, 2)
        Dim dtV As New DataTable
        Dim k As Integer = 0
        Dim TmpDate As String = ""
        Dim LastPaid As String = ""
        Dim FirstPaid As String = ""
        Dim PeriodDate As String = ""
        Dim Noday As Integer = 0
        Dim StartDate As String = ""
        Dim ExpiryDate As String = ""
        Dim IntStartDate As String = ""
        Dim LastIntDate As String = ""
        Dim SAppID As String = ""
        Dim CollValue As Double = 0
        Dim CollType As String = ""
        Dim InsureName As String = ""
        Dim InsureStart As String = ""
        Dim InsureEnd As String = ""
        Dim CsType As String = ""
        Dim CsInvParty As String = ""
        Dim CsCsType As String = ""
        Dim CsBuType As String = ""
        Dim CsBuBOT As String = ""
        Dim CsNation As String = ""
        Dim NPLStat As String = ""
        Dim CLCInvest As Double = 0
        Dim CollNo As String = ""
        Dim CLCCap As Double = 0
        Dim CLCDate As String = ""
        Dim LoanBalance As Double = 0
        Dim SLL As Double = 0
        Dim LTV As Double = 0
        Dim SumLoan As Double = 0
        Dim CsGroup As String = ""
        Dim GroupBalance As Double = 0
        Dim Stage As String = ""
        Dim InsureAmt As Double = 0
        Dim dDate1 As Date
        Dim CoBorrow As String = ""
        Dim SumGroup As String = ""
        Dim AppvDate As String = ""
        Dim ComB As String = ""
        Dim maxCompDate As String = ""
        Dim cMonthyear As String = ""
        Dim cPeriodDate As String = ""
        Dim OutMonth As String = ""
        Dim ChkMon As String = ""

        PeriodDate = DateSelect
        cPeriodDate = Mid(DateSelect, 7, 2) & "/" & Mid(DateSelect, 5, 2) & "/" & Mid(DateSelect, 1, 4) - 543

        TmpDate = GetYear(Mid(DateSelect, 1, 4) - 543) & Mid(DateSelect, 5, 2) & Mid(DateSelect, 7, 2)
        ChkMon = Mid(TmpDate, 1, 6) & MonthEndDate(TmpDate)
        If TmpDate = ChkMon Then
            OutMonth = ChkMon
        Else
            TmpDate = GetYear(Mid(DateSelect, 1, 4) - 543) & "-" & Mid(DateSelect, 5, 2) & "-" & Mid(DateSelect, 7, 2)
            LastPaid = DateAdd("m", -1, TmpDate).ToString("yyyyMMdd", engDateFormat)
            OutMonth = Mid(LastPaid, 1, 6) & MonthEndDate(LastPaid)
        End If

        cMonthyear = Mid(DateSelect, 1, 4) - 543 & Mid(DateSelect, 5, 2)

        cSql = "Select max(MonthYear) as MaxDate from mCompanyCap where MonthYear <='" & cMonthyear & "'  "
        dtV = modCommon.GetExecuteDataTable1(cSql)
        If dtV.Rows.Count > 0 Then
            maxCompDate = IIf(IsDBNull(dtV.Rows(0).Item("MaxDate")), "", dtV.Rows(0).Item("MaxDate"))
        Else
            maxCompDate = ""
        End If
        dtV.Dispose()

        cSql = "Select * from mCompanyCap where Monthyear ='" & maxCompDate & "'"
        dtV = modCommon.GetExecuteDataTable1(cSql)
        If dtV.Rows.Count > 0 Then
            'clccap read from monthyear
            'select max date <= select monthyear from 
            CLCCap = IIf(IsDBNull(dtV.Rows(0).Item("CLCCapital")), 0, dtV.Rows(0).Item("CLCCapital"))
            Dim cNewDate1 As String = ""
            Dim cNewDate2 As String = ""
            If IsDBNull(dtV.Rows(0).Item("MonthYear")) Then
                CLCDate = SysRun
            Else
                cNewDate1 = (dtV.Rows(0).Item("MonthYear"))
                cNewDate2 = Mid(cNewDate1, 1, 4) + 543 & Mid(cNewDate1, 5, 2) & MonthEndDate(cNewDate1)
                CLCDate = cNewDate2
            End If
            'clccapdate = month
        End If
        If CLCCap = 0 Then CLCCap = 240000000

        '---- Gen data for View_CollAssessTemp
        cSql = "Delete TmpInvoice  Where PayDate = 'COLLNO' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        cSql = "insert into TmpInvoice (PaidRef, ConID, PayDate) (select Max(EventDate) as DD,CollNo, 'COLLNO'  " _
                    & "From  pCollAssessment group by CollReferNo, CollNo) "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update c  set c.CollReferNo = x.CollReferNo From pAppCollateral c inner Join  " _
                & " (Select CollReferNo, CollNo From pCollatMain) x  On c.CollNo = x.CollNo where isnull(c.CollReferNo,'') = ''  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "update c set c.CollAppvAmt = x.CollAppvAmt from pAppCollateral c inner join " _
                   & "(select CollAppvAmt,CollNo from  View_CollAssessTemp) x  on c.CollNo = x.CollNo "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete  Tmp_AppOutstanding "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select * from pAppOutstanding where MonYear =  '" & OutMonth & "'  "
        dtV = modCommon.GetExecuteDataTable1(cSql)
        If dtV.Rows.Count = 0 Then NPLStat = "N"

        If NPLStat = "N" Then
            cSql = "Select Max(MonYear) as Mon  from pAppOutstanding   "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            If dtV.Rows.Count > 0 Then OutMonth = dtV.Rows(0).Item("Mon")
        End If

        cSql = "Insert Into  Tmp_AppOutstanding  Select * from pAppOutstanding Where MonYear =  '" & OutMonth & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete  Tmp_LoanAuditRisk  Where  RepDate =  '" & PeriodDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        'chk appv date
        cSql = "Select a.AppID as AppID, a.ConID as ConID, a.AppStatus as AppStatus, a.ConStatus as ConStatus, a.SubStatus as SubStatus," _
                   & "a.AppCIFNo as AppCIFNo, a.LoanPurpose, a.ApplyType + ' ' + c.LoanReqName as ApplyType, a.LoanType + ' ' + b.HireName as LoanType," _
                   & "a.CollAcceptCode + ' ' + d.HireName as CollAcceptCode , a.LoanAmount as LoanAmount, x.LoanBalance as LoanBalance, " _
                   & "a.StartDate as StartDate, a.ExpiryDate as ExpiryDate, a.PeriodAmount as PeriodAmount, a.InterestType as InterestType, " _
                   & "a.IntBaseRate as IntBaseRate, a.IntSpread as IntSpread,a.CurIntRate as CurIntRate, a.IntStartDate as IntStartDate," _
                   & "a.FirstPayDate as FirstPayDate, x.LastPayDate as LastPayDate,a.LastIntDate as LastIntDate, isnull(a.TermSheetCreUser,'') as CsGroup," _
                   & "a.State as State, isnull(a.AccountBalance,0) as AccountBalance,a.BorrowName as BorrowName,a.AppvDate as AppvDate, " _
                   & "x.TotalDraw  as TDraw From pAppContract as a left outer join " _
                   & "Tmp_AppOutstanding as x on a.ConID = x.ConID  left outer join " _
                   & "mLoanType as b on a.LoanType = b.HireID left outer join " _
                   & "mLoanRequest as c on a.ApplyType = c.LoanReqType left outer join " _
                   & "mCollHireReq as d on a.CollAcceptCode = d.HireID " _
                   & "Where a.ConId <> '' and x.ConStatus <> 'T' and AppvDate is not Null  order by ConId  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)   'And a.Conid = 'Rp.001/2564'

        For k = 0 To dt1.Rows.Count - 1
            Dim xAppvDate As Date
            Dim zAppvDate As String = ""
            Dim cAppvDrawDate As Date
            Dim zAppvDrawDate As String = ""
            Dim sDateCount As Integer = 0
            Dim sDateCount2 As Integer = 0
            cSql = "Select * from pAppApprove where AppID ='" & dt1.Rows(k).Item("AppID") & "' and SeqNo='1'"
            dtV = modCommon.GetExecuteDataTable1(cSql)
            If dtV.Rows.Count > 0 Then
                xAppvDate = dtV.Rows(0).Item("AppvDate")
                zAppvDate = xAppvDate.ToString("dd/MM/yyyy", engDateFormat)
                sDateCount = DateDiff(DateInterval.Day, CDate(zAppvDate), CDate(cPeriodDate))
            Else
                sDateCount = -1
            End If
            dtV.Dispose()
            If sDateCount > 0 Then
                If Mid(zAppvDate, 7, 4) > 2022 Then
                    cSql = "Select * from pappdrawdown where conid ='" & dt1.Rows(k).Item("ConID") & "' and SeqNo =1"
                    dtV = modCommon.GetExecuteDataTable1(cSql)
                    If dtV.Rows.Count > 0 Then
                        If Not IsDBNull(dtV.Rows(0).Item("EventDate")) Then
                            cAppvDrawDate = dtV.Rows(0).Item("EventDate")
                            zAppvDrawDate = cAppvDrawDate.ToString("dd/MM/yyyy", engDateFormat)
                            sDateCount2 = DateDiff(DateInterval.Day, CDate(zAppvDrawDate), CDate(cPeriodDate))
                        Else
                            sDateCount2 = -1
                        End If
                    End If
                Else
                    sDateCount2 = 1
                End If
            End If
            If sDateCount > 0 And sDateCount2 > 0 Then
                'if check appv < or = do
                CollValue = 0 : CollType = "" : InsureName = "" : InsureStart = "" : CollNo = ""
                InsureEnd = "" : CsType = "" : CsInvParty = "" : CsCsType = "" : AppvDate = ""
                CsBuType = "" : CsNation = "" : NPLStat = "" : CLCInvest = 0 : CsBuBOT = ""

                SAppID = dt1.Rows(k).Item("AppID")
                CoBorrow = IIf(IsDBNull(dt1.Rows(k).Item("BorrowName")), "", dt1.Rows(k).Item("BorrowName"))

                LoanBalance = IIf(IsDBNull(dt1.Rows(k).Item("LoanBalance")), 0, dt1.Rows(k).Item("LoanBalance"))
                CsGroup = IIf(IsDBNull(dt1.Rows(k).Item("CsGroup")), "", dt1.Rows(k).Item("CsGroup"))
                If Trim(CsGroup) = "" Or CsGroup = dt1.Rows(k).Item("ConID") Then CsGroup = "NONE"
                If CsGroup = "ispa" Or CsGroup = "ISPM" Then CsGroup = "NONE"
                If CsGroup = "NONE" Then SumGroup = dt1.Rows(k).Item("ConId") Else SumGroup = CsGroup

                TmpDate = IIf(IsDBNull(dt1.Rows(k).Item("StartDate")), "", dt1.Rows(k).Item("StartDate"))
                If TmpDate <> "" Then TmpDate = CDate(dt1.Rows(k).Item("StartDate")).ToString("yyyyMMdd", THDateFormat)
                If Trim(TmpDate) <> "" Then StartDate = ConVDate8YMDtoTH(TmpDate)

                'TmpDate = IIf(IsDBNull(dt1.Rows(k).Item("AppvDate")), "", dt1.Rows(k).Item("AppvDate"))
                'If TmpDate <> "" Then TmpDate = CDate(dt1.Rows(k).Item("AppvDate")).ToString("yyyyMMdd", THDateFormat)
                'If Trim(TmpDate) <> "" Then AppvDate = ConVDate8YMDtoTH(TmpDate) Else AppvDate = StartDate
                If Date2YMD(zAppvDate, "") = "" Then
                    AppvDate = StartDate
                Else
                    AppvDate = Mid(zAppvDate, 7, 4) + 543 & Mid(zAppvDate, 4, 2) & Mid(zAppvDate, 1, 2)   '31/05/2017
                End If

                TmpDate = IIf(IsDBNull(dt1.Rows(k).Item("ExpiryDate")), "", dt1.Rows(k).Item("ExpiryDate"))
                If TmpDate <> "" Then TmpDate = CDate(dt1.Rows(k).Item("ExpiryDate")).ToString("yyyyMMdd", THDateFormat)
                If Trim(TmpDate) <> "" Then ExpiryDate = ConVDate8YMDtoTH(TmpDate)

                TmpDate = IIf(IsDBNull(dt1.Rows(k).Item("IntStartDate")), "", dt1.Rows(k).Item("IntStartDate"))
                If TmpDate <> "" Then TmpDate = CDate(dt1.Rows(k).Item("IntStartDate")).ToString("yyyyMMdd", THDateFormat)
                If Trim(TmpDate) <> "" Then IntStartDate = ConVDate8YMDtoTH(TmpDate)

                TmpDate = IIf(IsDBNull(dt1.Rows(k).Item("LastIntDate")), "", dt1.Rows(k).Item("LastIntDate"))
                If TmpDate <> "" Then TmpDate = CDate(dt1.Rows(k).Item("LastIntDate")).ToString("yyyyMMdd", THDateFormat)
                If Trim(TmpDate) <> "" Then LastIntDate = ConVDate8YMDtoTH(TmpDate)

                TmpDate = IIf(IsDBNull(dt1.Rows(k).Item("FirstPayDate")), "", dt1.Rows(k).Item("FirstPayDate"))
                If TmpDate <> "" Then TmpDate = CDate(dt1.Rows(k).Item("FirstPayDate")).ToString("yyyyMMdd", THDateFormat)
                If Trim(TmpDate) <> "" Then FirstPaid = ConVDate8YMDtoTH(TmpDate)

                TmpDate = IIf(IsDBNull(dt1.Rows(k).Item("LastPayDate")), "", dt1.Rows(k).Item("LastPayDate"))
                If TmpDate <> "" Then TmpDate = CDate(dt1.Rows(k).Item("LastPayDate")).ToString("yyyyMMdd", engDateFormat)
                If Trim(TmpDate) <> "" Then
                    TmpDate = ConVDate8YMDtoTH(TmpDate)
                    LastPaid = GetYear(Val(Mid(TmpDate, 1, 4)) + 543) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
                Else
                    LastPaid = GetYear(Val(Mid(FirstPaid, 1, 4)) + 543) & "-" & Mid(FirstPaid, 5, 2) & "-" & Mid(FirstPaid, 7, 2)
                End If

                Noday = DateDiff("d", LastPaid, ShowDateB)
                If Noday > 30 And Noday < 90 Then
                    NPLStat = "O" : Stage = "2"
                ElseIf Noday >= 90 Then
                    NPLStat = "P" : Stage = "3"
                Else
                    NPLStat = "A" : Stage = "1"
                End If

                cSql = "Select  *  from mCustomer  Where  Cust_Code = '" & dt1.Rows(k).Item("AppCIFNo") & "' "
                dtV = modCommon.GetExecuteDataTable1(cSql)
                If dtV.Rows.Count > 0 Then
                    CsType = IIf(IsDBNull(dtV.Rows(0).Item("Cust_Type")), "", dtV.Rows(0).Item("Cust_Type"))
                    CsInvParty = IIf(IsDBNull(dtV.Rows(0).Item("Cust_InvParty")), "", dtV.Rows(0).Item("Cust_InvParty"))
                    CsCsType = IIf(IsDBNull(dtV.Rows(0).Item("Cust_CsType")), "", dtV.Rows(0).Item("Cust_CsType"))
                    CsBuType = IIf(IsDBNull(dtV.Rows(0).Item("Cust_BuType")), "", dtV.Rows(0).Item("Cust_BuType"))
                    CsNation = IIf(IsDBNull(dtV.Rows(0).Item("Cust_Nation")), "", dtV.Rows(0).Item("Cust_Nation"))
                    'CLCInvest = IIf(IsDBNull(dtV.Rows(0).Item("Cust_CLCInvest")), 0, dtV.Rows(0).Item("Cust_CLCInvest"))
                    CsBuBOT = Mid(CsBuType, 1, 1) & "000000"
                End If

                CLCInvest = 0
                cSql = "Select  *  from mCustomer_Invest  Where  Cust_Code = '" & dt1.Rows(k).Item("AppCIFNo") & "' " _
                            & "And ConID = '" & dt1.Rows(k).Item("ConID") & "' Order by MonYear Desc "
                dtV = modCommon.GetExecuteDataTable1(cSql)
                If dtV.Rows.Count > 0 Then CLCInvest = IIf(IsDBNull(dtV.Rows(0).Item("Cust_CLCInvest")), 0, dtV.Rows(0).Item("Cust_CLCInvest"))

                'If CsGroup <> dt1.Rows(k).Item("ConID") Then

                '    cSql = "Delete TmpDelayDue  Where Flag =  '" & CsGroup & "'   "
                '    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                '    cSql = "INSERT TmpDelayDue  " _
                '    & "SELECT AppCIFNo,AppID,'" & CsGroup & "' FROM pAppContract WHERE TermSheetCreUser = '" & CsGroup & "' " _
                '    & "UNION  SELECT b.CIFCode,a.AppID,'" & CsGroup & "'  FROM pAppContract as a Right Outer Join " _
                '    & "pAppCollBorrow as b on a.AppID = b.AppID  WHERE TermSheetCreUser = '" & CsGroup & "'  "
                '    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                '    cSql = "Select  Sum(Cust_CLCInvest) as CAmt  FROM TmpDelayDue as a left Outer Join " _
                '        & "mCustomer as b on a.PayDate = b.Cust_Code Where a.Flag = '" & CsGroup & "' "
                '    dtV = modCommon.GetExecuteDataTable1(cSql)
                '    If dtV.Rows.Count > 0 Then CLCInvest = CLCInvest + IIf(IsDBNull(dtV.Rows(0).Item("CAmt")), 0, dtV.Rows(0).Item("CAmt"))
                'End If

                cSql = "Select  a.CollNo as CollNo,b.CollReferNo as CollRef ,a.CollType as CollType, b.CollAppvAmt," _
                        & "b.CollAppvDate as AssessDate, b.CombinedFlag as Combine, b.CombinedAppvAmt as AssessAmt," _
                        & "b.UpdateDate as UpdateDate  FROM  pAppCollateral as a INNER JOIN " _
                         & "View_CollAssessTemp as b  on a.CollNo = b.CollNo Where  a.AppID = '" & SAppID & "' order by SeqNo  "
                dtV = modCommon.GetExecuteDataTable1(cSql)
                If dtV.Rows.Count > 0 Then
                    CollType = IIf(IsDBNull(dtV.Rows(0).Item("CollType")), "", dtV.Rows(0).Item("CollType"))
                    CollNo = IIf(IsDBNull(dtV.Rows(0).Item("CollNo")), "", dtV.Rows(0).Item("CollNo"))
                    ComB = IIf(IsDBNull(dtV.Rows(0).Item("Combine")), "", dtV.Rows(0).Item("Combine"))
                    If ComB = "Y" Then CollValue = IIf(IsDBNull(dtV.Rows(0).Item("AssessAmt")), 0, dtV.Rows(0).Item("AssessAmt"))
                End If

                If ComB <> "Y" Then  '--- Not Combine Assessment
                    cSql = "Select Sum(CollAppvAmt) as AssessAmt from pAppCollateral  Where  AppID = '" & SAppID & "' "
                    dtV = modCommon.GetExecuteDataTable1(cSql)
                    If dtV.Rows.Count > 0 Then CollValue = IIf(IsDBNull(dtV.Rows(0).Item("AssessAmt")), 0, dtV.Rows(0).Item("AssessAmt"))
                End If

                cSql = "Select * from pCollInsurance  Where  CollNo = '" & CollNo & "' "
                dtV = modCommon.GetExecuteDataTable1(cSql)
                If dtV.Rows.Count > 0 Then
                    InsureName = IIf(IsDBNull(dtV.Rows(0).Item("InsureComp")), "", dtV.Rows(0).Item("InsureComp"))
                    InsureAmt = IIf(IsDBNull(dtV.Rows(0).Item("ProtectLimit")), 0, dtV.Rows(0).Item("ProtectLimit"))

                    dDate1 = CDate(dtV.Rows(0).Item("StartDate"))
                    TmpDate = dDate1.ToString("dd/MM/yyyy", engDateFormat)
                    If Val(Mid(TmpDate, 7, 4)) < 2500 Then InsureStart = Mid(TmpDate, 1, 6) & Val(Mid(TmpDate, 7, 4)) + 543

                    dDate1 = CDate(dtV.Rows(0).Item("ExpiryDate"))
                    TmpDate = dDate1.ToString("dd/MM/yyyy", engDateFormat)
                    If Val(Mid(TmpDate, 7, 4)) < 2500 Then InsureEnd = Mid(TmpDate, 1, 6) & Val(Mid(TmpDate, 7, 4)) + 543

                End If

                cSql = "Select Sum(LoanBalance) as BaL from pAppContract  Where  AppCIFNo = '" & dt1.Rows(k).Item("AppCIFNo") & "' "
                dtV = modCommon.GetExecuteDataTable1(cSql)
                If dtV.Rows.Count > 0 Then SumLoan = IIf(IsDBNull(dtV.Rows(0).Item("BaL")), 0, dtV.Rows(0).Item("BaL"))

                If CsGroup = "NONE" Then
                    GroupBalance = LoanBalance
                Else
                    cSql = "Select Sum(LoanBalance) as BaL from pAppContract  Where  isnull(TermSheetCreUser,'') = '" & CsGroup & "' "
                    dtV = modCommon.GetExecuteDataTable1(cSql)
                    If dtV.Rows.Count > 0 Then GroupBalance = IIf(IsDBNull(dtV.Rows(0).Item("BaL")), 0, dtV.Rows(0).Item("BaL"))
                End If

                SLL = Math.Round((GroupBalance + CLCInvest) / CLCCap, 2) * 100

                If CollValue = 0 Then
                    LTV = 0
                Else
                    LTV = Math.Round(LoanBalance / CollValue, 2) * 100
                End If

                Dim xChkFlag As String = ""
                Dim xChkDate As String = ""
                cSql = "Select * from pAppcontract_Detail  Where  ConID = '" & dt1.Rows(k).Item("ConID") & "' "
                dtV = modCommon.GetExecuteDataTable1(cSql)
                If dtV.Rows.Count > 0 Then
                    xChkFlag = IIf(IsDBNull(dtV.Rows(0).Item("ChkFlag")), "", dtV.Rows(0).Item("ChkFlag"))
                    xChkDate = IIf(IsDBNull(dtV.Rows(0).Item("ChkDate")), "", dtV.Rows(0).Item("ChkDate"))
                End If

                If xChkFlag <> "" Then
                    Dim zChkDate As String = ""
                    zChkDate = Mid(xChkDate, 7, 2) & "/" & Mid(xChkDate, 5, 2) & "/" & Mid(xChkDate, 1, 4) - 543
                    Dim xDateCount As Integer = 0
                    xDateCount = DateDiff(DateInterval.Day, CDate(cPeriodDate), CDate(zChkDate))
                    If xDateCount > 0 Then
                        xChkFlag = ""
                    End If
                End If

                If Trim(xChkFlag) = "" Then
                    cSql = "Insert into Tmp_LoanAuditRisk (RepDate, CustGroup, CustCIF, CIFBusCode, ContID, ContDate, LoanAmt, " _
                                & "LoanBalance, LoanAccept, LoanType, LoanStat, CLCInvestment, LastPayDate, DelayDay, PastDueDate, " _
                                & "TDRStart, TDREnd, CollValue, CollType, InsureName, InsureStart, InsureEnd, CLCCapital, CLCCapDate," _
                                & "GroupOuts, SLL, LTV,State, ACBalance, BOTClass,InsureAmount,Appid,BorrowName,SumGroup,AppvDate) " _
                                & "Values('" & PeriodDate & "','" & CsGroup & "','" & dt1.Rows(k).Item("AppCIFNo") & "'," _
                                & "'" & CsBuType & "','" & dt1.Rows(k).Item("ConId") & "','" & StartDate & "'," & dt1.Rows(k).Item("TDraw") & "," _
                                & "" & LoanBalance & ",'" & dt1.Rows(k).Item("CollAcceptCode") & "','" & dt1.Rows(k).Item("LoanType") & "'," _
                                & "'" & NPLStat & "'," & CLCInvest & ",'" & Replace(LastPaid, "-", "") & "'," & Noday & ",'" & LastIntDate & "'," _
                                & "'" & StartDate & "','" & ExpiryDate & "'," & CollValue & ",'" & CollType & "','" & InsureName & "','" & InsureStart & "'," _
                                & "'" & InsureEnd & "'," & CLCCap & ",'" & CLCDate & "'," & GroupBalance & "," & SLL & "," & LTV & "," _
                                & "'" & Stage & "'," & dt1.Rows(k).Item("AccountBalance") & ",'" & CsBuBOT & "'," & InsureAmt & "," _
                                & "'" & SAppID & "','" & Trim(CoBorrow) & "','" & SumGroup & "','" & AppvDate & "') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If
            End If
            'end appvdate check > not do
        Next
        dt1.Dispose()

        cSql = "Delete TmpTopGroup Where RepDate = '" & PeriodDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert Into TmpTopGroup " _
            & "Select '" & PeriodDate & "',SumGroup,sum(loanbalance) as LoanLalance, CustGroup, Sum(ACBalance) as ACBAL,Sum(DelayDay) as DDay  " _
            & "From  Tmp_LoanAuditRisk  Where RepDate = '" & PeriodDate & "'  group by SumGroup,CustGroup order by LoanLalance desc "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update c  set c.DelayDay = x.Row#  From TmpTopGroup c  INNER JOIN (Select Max(DelayDay) AS Row#,SumGroup " _
                & "From Tmp_LoanAuditRisk Where CustGroup <> 'NONE' group by CustGroup,Sumgroup) x on c.CsGroup = x.SumGroup " _
                & " Where RepDate = '" & PeriodDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub SetMonthEnd(ConID As String, StartDate As String, EndDate As String, FirstDate As String)
        Dim CntDay As Integer = 0
        Dim LastDay As Integer = 0
        Dim DayNo As Integer = 0
        Dim TmpDate As String = ""
        Dim TmpDate2 As String = ""
        Dim MonDate As String = ""
        Dim cToDate As String = ""
        Dim pNo As Integer = 0
        Dim i As Integer = 0

        cSql = "Update pAppIntCalulate Set PayPno = 0 where ConID = '" & ConID & "' And DayNo = 1 "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If Mid(StartDate, 1, 6) < Mid(FirstDate, 1, 6) Then
            TmpDate = MonthEndDate(Mid(StartDate, 1, 6))
            MonDate = Mid(StartDate, 1, 4) & Mid(StartDate, 5, 2) & TmpDate
            cSql = "Update pAppIntCalulate Set PayPno = 0 where ConID = '" & ConID & "' And CalDate = '" & MonDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        cToDate = MonDate

        Do While cToDate < EndDate
            TmpDate = GetYear(Mid(cToDate, 1, 4)) & "-" & Mid(cToDate, 5, 2) & "-" & Mid(cToDate, 7, 2)
            TmpDate2 = DateAdd("m", 1, TmpDate).ToString("yyyyMMdd", engDateFormat)
            TmpDate = MonthEndDate(Mid(TmpDate2, 1, 6))
            cToDate = Mid(TmpDate2, 1, 4) & Mid(TmpDate2, 5, 2) & TmpDate

            pNo = pNo + 1
            cSql = "Update pAppIntCalulate Set PayPno = " & pNo & ", MonEnd = 'M'  " _
                    & "Where ConID = '" & ConID & "' And CalDate = '" & cToDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Loop

        cSql = "Update pAppIntCalulate Set PayPno = " & pNo + 1 & " , MonEnd = 'M'  " _
                & "Where ConID = '" & ConID & "' And CalDate = '" & EndDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "select  * from pAppIntCalulate  Where ConID = '" & ConID & "' And MonEnd = 'M'  Order by DayNo "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt1.Rows.Count - 1
            pNo = IIf(IsDBNull(dt1.Rows(i).Item("PayPno")), 0, dt1.Rows(i).Item("PayPno"))
            DayNo = IIf(IsDBNull(dt1.Rows(i).Item("DayNo")), 0, dt1.Rows(i).Item("DayNo"))
            If pNo = 1 Then
                CntDay = IIf(IsDBNull(dt1.Rows(i).Item("DayNo")), 0, dt1.Rows(i).Item("DayNo")) + 1
            Else
                cSql = "select  * from pAppIntCalulate  where ConID = '" & ConID & "' And MonEnd = 'M'  And PayPno = " & pNo - 1 & "  "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then LastDay = IIf(IsDBNull(dt2.Rows(0).Item("DayNo")), 0, dt2.Rows(0).Item("DayNo"))
                CntDay = DayNo - LastDay
            End If
            cSql = "Update pAppIntCalulate Set DayCal = " & CntDay & " Where ConID = '" & ConID & "'  And DayNo = " & DayNo & "  And MonEnd = 'M' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Next

    End Sub

    Public Sub GenInstallDate(AppNo As String, StDate As String, EndDate As String, FPayDate As String)

        cSql = "Delete TmpIRR where IRRAppNo = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into TmpIRR(IRRAppNo,IRRSeq, IRRDate) " _
             & "( Select '" & AppNo & "' ,ROW_NUMBER() OVER(ORDER BY mEnDate) as rowN, mEnDate  " _
             & "  FROM mCarlendarDate where mEnDate >= '" & FPayDate & "' and mEnDate <= '" & EndDate & "' And mType = 'M'  ) "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update c set  c.PaidDate = x.IRRDate  from pAppPayCalculate c  inner Join " _
            & "(Select IRRAppNo, IRRSeq, IRRDate from TmpIRR ) x  " _
            & " On c.AppID=x.IRRAppNo And c.Pno=x.IRRSeq where AppID ='" & AppNo & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update pAppPayCalculate Set PaidDate = '" & EndDate & "'  " _
                & " Where Pno = (Select Max(Pno) as MNo from pAppPayCalculate where AppID ='" & AppNo & "') "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub GenInstallmentExtend(AppNo As String, LoanAmt As Double, PaidAmt As Double, PayNo As Integer)
        Dim CalPrinc As Double = 0
        Dim IntPay As Double = 0
        Dim AmtPay As Double = 0
        Dim TotPay As Double = 0
        Dim IntRate As Double = 0
        Dim LastSeq As Integer = 0
        Dim MaxSeq As Integer = 0
        Dim IntPayNo As Integer = 0
        Dim CntPayNo As Integer = 0
        Dim ToPayNo As Integer = 0
        Dim TotalMonth As Integer = 0
        Dim LoanMonth As Integer = 0
        Dim PeriodAmt As Double = 0
        Dim AppPeriodAmt As Double = 0
        Dim PayFor As String = ""
        Dim ExpireDate As String = ""
        Dim TmpDate As String = ""
        Dim TmpDate2 As String = ""
        Dim IntRateSave As Double = 0
        Dim CompoundInt As Double = 0
        Dim SumInterest As Double = 0
        Dim i As Integer = 0
        Dim monNo As Integer = 0

        cSql = "Select  ExtendSeq as MaxSeq,LoanMonth   From pAppContract  Where AppID = '" & AppNo & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            LastSeq = dt1.Rows(0).Item("MaxSeq")
            TotalMonth = dt1.Rows(0).Item("LoanMonth")
        End If

        cSql = "Select  *  From pAppCardEvent  Where AppID = '" & AppNo & "' And EventName = 'EXTEND'  And ExtendSeq = " & LastSeq & " "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            MaxSeq = IIf(IsDBNull(dt1.Rows(0).Item("EventInterest")), "0", dt1.Rows(0).Item("EventInterest")) + 1
            LoanMonth = TotalMonth - dt1.Rows(0).Item("LoanPeriod")
            IntPayNo = dt1.Rows(0).Item("LoanPeriod")
            ExpireDate = dt1.Rows(0).Item("ExpiryDate")
        End If

        cSql = "select  *  from pAppInterestRate  where AppID = '" & AppNo & "' And  SeqNo = '" & MaxSeq & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then IntRate = dt1.Rows(0).Item("IntRate")

        CompoundInt = Math.Round(LoanAmt * IntRate / 100, 2)
        LastSeq = IntPayNo

        cSql = "Select  max(pNo) as MaxSeq From pAppPayCalculate  Where AppID = '" & AppNo & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then LastSeq = IIf(IsDBNull(dt1.Rows(0).Item("MaxSeq")), "0", dt1.Rows(0).Item("MaxSeq"))

        cSql = "Delete pAppPayCalculate where AppID = '" & AppNo & "' And pNo >  " & LastSeq & " "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        CntPayNo = 1
        CalPrinc = LoanAmt

        Do While CntPayNo <= LoanMonth

            If CalPrinc < 0 Then Exit Do
            monNo = CntPayNo + LastSeq

            cSql = "select  * from pAppInterestRate  where AppID = '" & AppNo & "' And  SeqNo >= '" & MaxSeq & "'" _
                 & "  And ( " & monNo & " >= MinNo  And  " & monNo & " <= MaxNo )"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                IntRateSave = dt1.Rows(0).Item("IntRate")
                IntRate = dt1.Rows(0).Item("IntRate") / 1200
                PeriodAmt = IIf(IsDBNull(dt1.Rows(0).Item("PeriodAmt")), AppPeriodAmt, dt1.Rows(0).Item("PeriodAmt"))
                PayFor = IIf(IsDBNull(dt1.Rows(0).Item("PayType")), "0", dt1.Rows(0).Item("PayType"))
            End If

            IntPay = Math.Round(CalPrinc * IntRate, 2)

            If CntPayNo = LoanMonth Then
                AmtPay = CalPrinc
                If PayFor = "2" Then
                    cSql = "Select  Sum(IntPay) as IntPay  from pAppPayCalculate  where AppID = '" & AppNo & "' And  Pno > '" & LastSeq & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If dt2.Rows.Count > 0 Then SumInterest = dt2.Rows(0).Item("IntPay")
                    IntPay = CompoundInt - SumInterest   'CompoundInt - (PeriodAmt * (LoanMonth - 1))
                End If
            Else
                If PayFor = "0" Then   '--- เงินงวด ต้น+ดอก'
                    If Math.Round(CalPrinc + IntPay, 2) < Math.Round(PeriodAmt, 2) Then
                        AmtPay = Math.Round(CalPrinc - IntPay, 2)
                    Else
                        AmtPay = Math.Round(PeriodAmt - IntPay, 2)
                    End If
                ElseIf PayFor = "1" Then  '--- ดอกเบี้ยอย่างเดียว
                    AmtPay = 0
                ElseIf PayFor = "2" Then  '--- ดอกเบี้ยอย่างเดียว by period
                    IntPay = PeriodAmt
                    AmtPay = 0
                End If
            End If
            TotPay = Math.Round(AmtPay + IntPay, 2)

            ToPayNo = LastSeq + CntPayNo
            cSql = "insert into pAppPayCalculate (AppID, Pno, Principle, IntRate, PayAmt, IntPay, PrincPay) values ('" _
                        & AppNo & "', " & ToPayNo & ", " & CalPrinc & "," & IntRateSave & "," & TotPay & ", " & IntPay & ", " & AmtPay & ") "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            CalPrinc = Math.Round(CalPrinc - AmtPay, 2)
            CntPayNo = CntPayNo + 1
        Loop

    End Sub

    Public Sub GenInstallmentPay(AppNo As String, LoanAmt As Double, PaidAmt As Double, PayNo As Integer)
        Dim CalPrinc As Double = 0
        Dim IntPay As Double = 0
        Dim AmtPay As Double = 0
        Dim TotPay As Double = 0
        Dim IntRate As Double = 0
        Dim IntPayNo As Integer = 0
        Dim CntPayNo As Integer = 0
        Dim ToPayNo As Integer = 0
        Dim LoanMonth As Integer = 0
        Dim PeriodAmt As Double = 0
        Dim AppPeriodAmt As Double = 0
        Dim PayFor As String = ""
        Dim IntRateSave As Double = 0
        Dim CompoundInt As Double = 0
        Dim SumInterest As Double = 0
        Dim i As Integer = 0
        Dim k As Integer = 0

        cSql = "select  * from pAppContract  where AppID = '" & AppNo & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            LoanMonth = dt1.Rows(0).Item("LoanMonth")
            IntRate = dt1.Rows(0).Item("CurIntRate")
        End If
        CompoundInt = Math.Round(LoanAmt * IntRate / 100, 2)

        cSql = "Delete pAppPayCalculate where AppID = '" & AppNo & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        CntPayNo = 1
        CalPrinc = LoanAmt

        Do While CntPayNo <= LoanMonth

            If CalPrinc < 0 Then Exit Do

            cSql = "select  * from pAppInterestRate  where AppID = '" & AppNo & "' " _
                 & " And   " & CntPayNo & " >= MinNo  And  " & CntPayNo & " <= MaxNo "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                IntRateSave = dt1.Rows(0).Item("IntRate")
                IntRate = dt1.Rows(0).Item("IntRate") / 1200
                PeriodAmt = IIf(IsDBNull(dt1.Rows(0).Item("PeriodAmt")), AppPeriodAmt, dt1.Rows(0).Item("PeriodAmt"))
                PayFor = IIf(IsDBNull(dt1.Rows(0).Item("PayType")), "0", dt1.Rows(0).Item("PayType"))
            End If

            IntPay = Math.Round(CalPrinc * IntRate, 2)

            If CntPayNo = LoanMonth Then
                AmtPay = CalPrinc
                If PayFor = "2" Then
                    cSql = "Select  Sum(IntPay) as IntPay  from pAppPayCalculate  where AppID = '" & AppNo & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If dt2.Rows.Count > 0 Then SumInterest = dt2.Rows(0).Item("IntPay")
                    IntPay = CompoundInt - SumInterest   'CompoundInt - (PeriodAmt * (LoanMonth - 1))
                End If
            Else
                If PayFor = "0" Then   '--- เงินงวด ต้น+ดอก'
                    If Math.Round(CalPrinc + IntPay, 2) < Math.Round(PeriodAmt, 2) Then
                        AmtPay = Math.Round(CalPrinc - IntPay, 2)
                    Else
                        AmtPay = Math.Round(PeriodAmt - IntPay, 2)
                    End If
                ElseIf PayFor = "1" Then  '--- ดอกเบี้ยอย่างเดียว
                    AmtPay = 0
                ElseIf PayFor = "2" Then  '--- ดอกเบี้ยอย่างเดียว by period
                    IntPay = PeriodAmt
                    AmtPay = 0
                End If
            End If
            TotPay = Math.Round(AmtPay + IntPay, 2)

            cSql = "insert into pAppPayCalculate (AppID, Pno, Principle, IntRate, PayAmt, IntPay, PrincPay) values ('" _
                        & AppNo & "', " & CntPayNo & ", " & CalPrinc & "," & IntRateSave & "," & TotPay & ", " & IntPay & ", " & AmtPay & ") "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            CalPrinc = Math.Round(CalPrinc - AmtPay, 2)
            CntPayNo = CntPayNo + 1
        Loop

    End Sub

    Public Sub GenInterestSeq0(AppID As String, ConID As String)
        Dim pDate As String = ""
        Dim newDate As String = ""

        cSql = "Insert into pAppInterestRate(AppID, SeqNo, MinNo, MaxNo, NoMonth, RateType, BaseIntRate, Spread, " _
               & " IntRate, PeriodAmt, PayType, FromDate, ToDate, FromDay, Today) " _
               & "((select AppID,0,1,1,1,RateType, BaseIntRate, Spread, IntRate, PeriodAmt, PayType, FromDate, ToDate, " _
               & "FromDay, 31  From pAppInterestRate Where AppID = '" & AppID & "' And SeqNo = 1)) "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select CalDate From pAppIntCalulate  Where   ConID = '" & ConID & "' And MonEnd = 'M'  And isnull(PayPno,0) = 1 "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then pDate = dt1.Rows(0).Item("CalDate")

        cSql = "Select min(CalDate) as PayDate  From   pAppIntCalulate  " _
                & "Where  AppID = '" & AppID & "' And  CalDate >  '" & pDate & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then newDate = dt1.Rows(0).Item("PayDate")

        cSql = "Update pAppInterestRate Set MinNo = 2, MaxNo = MaxNo - 1, NoMonth = NoMonth - 1, Today = Today - 31, " _
                & "FromDay =  FromDay + 31, FromDate = '" & newDate & "'   Where AppID = '" & AppID & "' And SeqNo = 1"
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub GenInterestDate(AppNo As String, ConID As String, StDate As String, ExpDate As String, FsDate As String,
                               PayDay As String, PayType As Integer, PeriodAmt As Double, AsType As String)
        Dim MonNo As Integer = 0
        Dim TmpDate As String = ""
        Dim TmpEnd As String = ""
        Dim ToDate As String = ""
        Dim FromDate As String = ""
        Dim TmpMon As Integer = 0
        Dim i As Integer = 0
        Dim Cnt As Integer = 0
        Dim Seq As Integer = 0
        Dim PayMonth As Double = 0
        Dim found As String = ""
        Dim pType As String = ""   '  0= เงินต้น+ดอกเบี้ย  ,  1 = ดอกเบี้ย,    2 = เงินต้น
        Dim pLoop As Integer = 0
        Dim pDays As Integer = 0
        Dim pLast As Integer = 0
        Dim MinR As Integer = 0
        Dim MaxR As Integer = 0
        Dim LMinR As Integer = 0
        Dim LMaxR As Integer = 0
        Dim CalIntRate As Double = 0
        Dim TmpFrom As String = ""
        Dim FsMonEnd As String = ""
        Dim dDate1 As Date
        Dim ConStart As Double = 0

        cSql = "Select  * From pAppInterestRate  Where AppID = '" & AppNo & "' Order by SeqNo"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then Exit Sub

        If AsType = "OPEN" Then

            cSql = "Delete pAppPayCalculate where AppID = '" & AppNo & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Select  * from pAppInterestRate  where AppID = '" & AppNo & "' Order by SeqNo"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dt1.Rows.Count - 1

                pType = dt1.Rows(i).Item("PayType")
                If dt1.Rows(i).Item("MinNo") = 1 Then MinR = 1 Else MinR = pLast + 1

                pLoop = dt1.Rows(i).Item("MinNo")

                Do While pLoop <= dt1.Rows(i).Item("MaxNo")
                    pDays = MaxPeriodDay(pLoop, "MONTH")
                    pLast = pLast + pDays
                    pLoop = pLoop + 1
                Loop

                MaxR = pLast
                CalIntRate = dt1.Rows(i).Item("IntRate")
                PayMonth = dt1.Rows(i).Item("PeriodAmt")
                LMinR = dt1.Rows(i).Item("MinNo")
                LMaxR = dt1.Rows(i).Item("MaxNo")

                cSql = "Update pAppInterestRate Set FromDay = '" & MinR & "',  ToDay  ='" & MaxR & "' " _
                       & " Where AppID = '" & AppNo & "' And SeqNo = " & i + 1 & " "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                pLoop = LMinR

                Do While pLoop <= LMaxR
                    pDays = MaxPeriodDay(pLoop, "MONTH")
                    cSql = "Insert into pAppPayCalculate (AppID, Pno, Principle, IntRate, PayAmt, IntPay, PrincPay,PaidDate) values ('" _
                            & AppNo & "', " & pLoop & ",0," & CalIntRate & "," & PayMonth & ",0,0,'') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    pLoop = pLoop + 1
                Loop

            Next
            dt1.Dispose()

        ElseIf AsType = "EXTEND" Then  '---------------------else astype  to   ExpDate

            ToDate = ExpDate

            cSql = "Select ToDate from pAppInterestRate  where AppID = '" & AppNo & "' And " _
                   & " SeqNo = (Select Max(SeqNo) as SeqNo  from pAppInterestRate  where AppID = '" & AppNo & "' And Isnull(FromDate,'') <> '' ) "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt1.Rows(0).Item("ToDate")), "", dt1.Rows(0).Item("ToDate"))

            If Trim(TmpDate) = "" Then
                FromDate = StDate
            Else
                TmpEnd = GetYear(Mid(TmpDate, 1, 4)) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
                FromDate = DateAdd("d", 1, TmpEnd).ToString("yyyyMMdd", engDateFormat)
            End If

            cSql = "Update pAppInterestRate Set FromDate = '" & FromDate & "',  ToDate  ='" & ToDate & "' " _
                    & " Where AppID = '" & AppNo & "' And SeqNo = " & i + 1 & " "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        ElseIf AsType = "CONF" Or AsType = "RECAL" Then  '---------------------else astype  to   ExpDate

            FromDate = StDate
            FsMonEnd = Mid(FsDate, 1, 6) & MonthEndDate(FsDate)  '  Day 1 of First Pay Date month
            If FsDate <> FsMonEnd Then FsDate = FsMonEnd
            TmpEnd = Mid(FsDate, 1, 6) & "01"

            If AsType = "CONF" Then
                cSql = "Select  *  from pAppContract  where ConID = '" & ConID & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    If IsDBNull(dt1.Rows(0).Item("IntStartDate")) Then
                        dDate1 = CDate(dt1.Rows(0).Item("StartDate"))
                    Else
                        dDate1 = CDate(dt1.Rows(0).Item("IntStartDate"))
                    End If
                    ConStart = dDate1.ToString("yyyyMMdd", engDateFormat)
                End If
                TmpEnd = ConStart
            End If

            cSql = "Select  * from pAppInterestRate  where AppID = '" & AppNo & "' Order by SeqNo"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dt1.Rows.Count - 1

                Seq = i
                MonNo = dt1.Rows(i).Item("NoMonth")

                If i = 0 Then TmpEnd = Mid(FsDate, 1, 6) & "01"

                TmpDate = GetYear(Mid(TmpEnd, 1, 4)) & "-" & Mid(TmpEnd, 5, 2) & "-" & Mid(TmpEnd, 7, 2)
                ToDate = DateAdd("m", MonNo, TmpDate).ToString("yyyyMMdd", engDateFormat)

                TmpEnd = ToDate
                TmpDate = GetYear(Mid(TmpEnd, 1, 4)) & "-" & Mid(TmpEnd, 5, 2) & "-" & Mid(TmpEnd, 7, 2)
                ToDate = DateAdd("d", -1, TmpDate).ToString("yyyyMMdd", engDateFormat)

                cSql = "Update pAppInterestRate Set FromDate = '" & FromDate & "',  ToDate  ='" & ToDate & "' " _
                    & " Where AppID = '" & AppNo & "' And SeqNo = " & i + 1 & " "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                FromDate = TmpEnd

            Next
            dt1.Dispose()

            TmpEnd = ExpDate
            TmpDate = GetYear(Mid(TmpEnd, 1, 4)) & "-" & Mid(TmpEnd, 5, 2) & "-" & Mid(TmpEnd, 7, 2)
            ToDate = DateAdd("d", 0, TmpDate).ToString("yyyyMMdd", engDateFormat)

            cSql = "Update pAppInterestRate Set ToDate  ='" & ToDate & "'  Where AppID = '" & AppNo & "' And SeqNo = " & Seq + 1 & " "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        End If  '---- for astype

    End Sub

    Public Sub GenDailyAccrue(AppNo As String, ConID As String, LoanAmt As Double, LPeriod As Integer, IntRate As Double,
                              StartDate As String, EndDate As String, FsPayDate As String, asCall As String)

        Dim as_SysDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        Dim k As Integer = 0
        Dim dDate1 As Date
        Dim cDate2 As String = ""
        Dim cDate1 As String = ""
        Dim StartCalDate As String = ""
        Dim EndCalDate As String = ""
        Dim CalIntRate As Double = 0
        Dim MonthPay As String = ""
        Dim CalPrincAmt As Double = 0
        Dim PlanPayment As Double = 0
        Dim ChkDayPay As String = ""
        Dim pType As String = ""
        Dim MaxDate As String = ""
        Dim MinDate As String = ""
        Dim CardSeq As Integer = 0
        Dim CardDesc As String = ""
        Dim IntCode As String = ""
        Dim Spread As Double = 0
        Dim ExpiryDate As String = ""
        Dim PayNo As Integer = 0

        cSql = "Select  *  from pAppContract  where ConID = '" & ConID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            CalPrincAmt = If(IsDBNull(dt1.Rows(0).Item("LoanBalance")), 0, dt1.Rows(0).Item("LoanBalance"))
            ChkDayPay = Format(dt1.Rows(0).Item("DayofPayment"), "00")

            dDate1 = CDate(dt1.Rows(0).Item("FirstPayDate"))
            FsPayDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt1.Rows(0).Item("IntStartDate"))
            StartDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt1.Rows(0).Item("ExpiryDate"))
            ExpiryDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt1.Rows(0).Item("TermSheetCreDate"))
            EndDate = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        If ExpiryDate <> EndDate Then
            cSql = "Select Max(SeqNo) as MSeq From pAppInterestRate  where AppID = '" & AppNo & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then PayNo = IIf(IsDBNull(dt2.Rows(0).Item("MSeq")), 1, dt2.Rows(0).Item("MSeq"))
            cSql = "Update pAppInterestRate Set ToDate = '" & EndDate & "' where AppID = '" & AppNo & "' And SeqNo = " & PayNo & " "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        If asCall = "CONF-R" Then CalPrincAmt = 0
        If CalPrincAmt = 0 Then CalPrincAmt = LoanAmt

        cSql = "Select  Min(FromDate) as MinD ,Max(ToDate) As MaxD  from pAppInterestRate  where AppID = '" & AppNo & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            StartCalDate = IIf(IsDBNull(dt1.Rows(0).Item("MinD")), "", dt1.Rows(0).Item("MinD"))
            EndCalDate = IIf(IsDBNull(dt1.Rows(0).Item("MaxD")), "", dt1.Rows(0).Item("MaxD"))
        End If
        If StartDate <> StartCalDate Then StartCalDate = StartDate
        If EndCalDate = "" Then
            StartCalDate = StartDate
            EndCalDate = EndDate
        End If

        cSql = "Delete Tmp_IntCalulate where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into Tmp_IntCalulate(AppID, ConID, Penalty, DayNo, CalDate, MonEnd) " _
             & "( select '" & AppNo & "','" & ConID & "', 0, ROW_NUMBER() OVER(ORDER BY mEnDate) as rowN, mEnDate, mType " _
             & "  FROM mCarlendarDate where mEnDate >= '" & StartCalDate & "' and mEnDate <= '" & EndCalDate & "' ) "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "select * from Tmp_IntCalulate  where AppID = '" & AppNo & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("Cannot Calculate , Please Check Drawdown - End date ", MsgBoxStyle.Information)
            Exit Sub
        End If
        dt1.Dispose()

        cSql = "Update Tmp_IntCalulate Set  PrincINC = " & CalPrincAmt & "  Where AppID = '" & AppNo & "' And Dayno = 1 "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If ChkDayPay <> "99" Then
            cSql = "Update Tmp_IntCalulate Set  MonEnd = '' Where AppID = '" & AppNo & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            cSql = "Update Tmp_IntCalulate Set  MonEnd = 'M'  Where AppID = '" & AppNo & "' And substring(CalDate,7,2) = '" & ChkDayPay & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If
        If Mid(ConID, 1, 2) = "RP" Then
            cSql = "Update Tmp_IntCalulate Set  MonEnd = ''  Where AppID = '" & AppNo & "'   And  CalDate < '" & FsPayDate & "' And  MonEnd = 'M' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            cSql = "Update Tmp_IntCalulate Set  MonEnd = ''  Where AppID = '" & AppNo & "'   And  CalDate < '" & FsPayDate & "' And  MonEnd = 'M' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        cSql = "Select * from pAppInterestRate  where AppID = '" & AppNo & "' Order by SeqNo "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt1.Rows.Count - 1

            MaxDate = dt1.Rows(i).Item("ToDate")
            MinDate = dt1.Rows(i).Item("FromDate")
            CalIntRate = dt1.Rows(i).Item("IntRate")
            pType = dt1.Rows(i).Item("PayType")
            PlanPayment = dt1.Rows(i).Item("PeriodAmt")
            IntCode = dt1.Rows(i).Item("RateType")
            Spread = dt1.Rows(i).Item("Spread")

            cSql = "Update Tmp_IntCalulate Set  IntRate = " & CalIntRate & ", PType = '" & pType & "' " _
                   & "Where AppID = '" & AppNo & "' And CalDate >= '" & MinDate & "'  And CalDate <= '" & MaxDate & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Update Tmp_IntCalulate Set  PayAmtPlan = " & PlanPayment & "   Where AppID = '" & AppNo & "'  And MonEnd = 'M'   " _
                   & " And CalDate >= '" & MinDate & "'  And CalDate <= '" & MaxDate & "'  "  'And CalDate >= '" & FsPayDate & "'
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            '--- Update case RP  Paid on DueDate
            If pType = "4" And Mid(ConID, 1, 2) = "RP" Then
                cSql = "Update Tmp_IntCalulate Set  MonEnd = ''   Where AppID = '" & AppNo & "'  And MonEnd = 'M'   " _
                       & " And CalDate >= '" & MinDate & "'  And CalDate >= '" & MinDate & "' And CalDate <= '" & MaxDate & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                cSql = "Update Tmp_IntCalulate Set  MonEnd = 'M'   Where AppID = '" & AppNo & "'  And CalDate = '" & EndCalDate & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

        Next

        '***********************
        GenDailyInterest(ConID, AppNo, StartCalDate, EndCalDate, CalPrincAmt, LPeriod, StartDate, FsPayDate, "ACCRUE", 0, 0, 0, 0, "")
        '***********************

        cSql = "Delete pAppIntCalulate where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into pAppIntCalulate  Select  * From Tmp_IntCalulate Where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete Tmp_IntCalulate where ConID = '" & ConID & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Dim IntIRR As Double = 0

        IntIRR = GenerateIRR(ConID, LoanAmt)
        IntIRR = IntIRR * 100
        cSql = "Update pAppContract Set EIRRate = " & IntIRR & "  where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete pAppIntCalulate_Hist Where AppID = '" & AppNo & "'  And  AppSeq = 0 "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into  pAppIntCalulate_Hist  " &
                    "Select   '" & AppNo & "',0,*  From pAppIntCalulate Where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Function ChkDayInYear(ConID As String, asCall As String, asFromDate As String, asToDate As String) As Integer
        Dim cDate2 As String = ""
        Dim TmpDate As String = ""
        Dim TmpDate1 As String = ""
        Dim TmpDate2 As String = ""
        Dim TmpD1 As String = ""
        Dim TmpD2 As String = ""
        Dim DayInYear As Integer = 0
        Dim RPLoanDay As Integer = 0
        Dim pDays As Integer = 0

        If asCall = "ACCRUE" Or asCall = "EXTEND" Then
            cDate2 = asFromDate
            TmpDate2 = asFromDate

        Else  ' Not ACCRUE , Extend

            cSql = "Select  *  from pAppIntCalulate  where ConID = '" & ConID & "' And DayNo = 1 "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then cDate2 = dt1.Rows(0).Item("CalDate")

            If asFromDate = cDate2 Then
                TmpDate2 = asFromDate
            Else

                cSql = "Select max(SeqNo) as Seq from pAppCardEvent where ConID='" & ConID & "' " _
                              & "And EventName in ('EXTEND')  "
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then pDays = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))

                If pDays = 0 Then
                    TmpDate2 = cDate2
                Else
                    cSql = "Select  *  from pAppCardEvent  where ConID = '" & ConID & "' " _
                                   & " And EventName in( 'EXTEND')  And SeqNo = '" & pDays & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then cDate2 = IIf(IsDBNull(dt1.Rows(0).Item("ExpiryDate")), "", dt1.Rows(0).Item("ExpiryDate"))
                    TmpDate = GetYear(Mid(cDate2, 1, 4)) & "-" & Mid(cDate2, 5, 2) & "-" & Mid(cDate2, 7, 2)
                    'TmpDate2 = DateAdd("d", 1, TmpDate).ToString("yyyyMMdd", engDateFormat)
                    TmpDate2 = DateAdd("d", 0, TmpDate).ToString("yyyyMMdd", engDateFormat)
                End If
            End If
        End If

        TmpDate = GetYear(Mid(TmpDate2, 1, 4)) & "-" & Mid(TmpDate2, 5, 2) & "-" & Mid(TmpDate2, 7, 2)  ' FromDate
        TmpDate1 = GetYear(Mid(asToDate, 1, 4)) & "-" & Mid(asToDate, 5, 2) & "-" & Mid(asToDate, 7, 2)
        DayInYear = DateDiff("d", TmpDate, TmpDate1)

        If DayInYear = 0 Then DayInYear = 365
        RPLoanDay = DayInYear

        If DayInYear > 366 Then
            TmpDate = GetYear(Mid(TmpDate2, 1, 4)) & "-01-01"
            TmpDate1 = GetYear(Mid(TmpDate2, 1, 4)) & "-12-31"
            TmpD1 = DateDiff("d", TmpDate, TmpDate1) + 1
            TmpDate = GetYear(Mid(asToDate, 1, 4)) & "-01-01"
            TmpDate1 = GetYear(Mid(asToDate, 1, 4)) & "-12-31"
            TmpD2 = DateDiff("d", TmpDate, TmpDate1) + 1

            If Mid(TmpDate2, 5, 2) > "02" And Mid(asToDate, 5, 2) > "02" Then
                DayInYear = TmpD2
            ElseIf Mid(TmpDate2, 5, 2) <= "02" And Mid(asToDate, 5, 2) >= "02" Then
                If TmpD1 = TmpD2 Then
                    DayInYear = TmpD1
                ElseIf TmpD1 > TmpD2 Then
                    DayInYear = TmpD1
                Else
                    DayInYear = TmpD2
                End If
            ElseIf Mid(TmpDate2, 5, 2) < "02" And Mid(asToDate, 5, 2) < "02" Then
                DayInYear = TmpD1
            Else
                DayInYear = 365
            End If
        End If
        ChkDayInYear = DayInYear

    End Function

    Public Sub GenDailyInterest(ConID As String, AppNo As String, asFromDate As String, asToDate As String, LoanAmt As Double,
                                                    LPeriod As Integer, StartDate As String, FsPayDate As String, asCall As String, asPayNo As Integer,
                                                    OIntBAL As Double, asPending As Double, asExtend As Integer, asExtDue As String)

        Dim as_SysDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        Dim k As Integer = 0
        Dim dDate1 As Date
        Dim cDate2 As String = ""
        Dim cDate1 As String = ""
        Dim TmpDate As String = ""
        Dim TmpDate1 As String = ""
        Dim TmpDate2 As String = ""
        Dim IntCalDate As String = ""
        Dim CalIntRate As Double = 0
        Dim MonthPay As String = ""
        Dim pDays As Integer = 0
        Dim PayNo As Integer = 0
        Dim PlanPayment As Double = 0
        Dim DayIntAmt As Double = 0
        Dim CalPrincAmt As Double = 0
        Dim SumInt As Double = 0
        Dim MonInt As Double = 0
        Dim MonLeftInt As Double = 0
        Dim SumPrincInt As Double = 0
        Dim InterestDec As Double = 0
        Dim PrincDec As Double = 0
        Dim CompoundAmt As Double = 0
        Dim CompoundINT As Double = 0
        Dim TmpIntAmt As Double = 0
        Dim ChkDayPay As String = ""
        Dim pType As String = ""   '  0= เงินต้น+ดอกเบี้ย ,  1 = ดอกเบี้ยตามจริง ,    2 = ดอกเบี้ย ตามกำหนด
        Dim ChkLoan As String = ""
        Dim FsPay As String = ""
        Dim KeepIntBAL As Double = 0
        Dim StartPeriod As String = ""
        Dim TmpStartPeriod As String = ""
        Dim CaseFlag As String = asExtDue
        Dim PayTypeFlag As String = ""
        Dim DayInYear As Integer = 0
        Dim TmpD1 As Integer = 0
        Dim TmpD2 As Integer = 0
        Dim RPLoanDay As Integer = 0
        Dim RPDayInt As Double = 0
        Dim RPPaidAmt As Double = 0

        If Trim(Mid(ConID, 1, 2)) = "HP" Then   '03 = HP   3=เช่าซื้อ (HP)
            ChkLoan = "03"
            DayInYear = 365

        ElseIf Trim(Mid(ConID, 1, 2)) = "RP" Then      '02 = RP   2=ขายฝาก (RP) , 
            ChkLoan = "02"
            If asCall = "ACCRUE" Then
                TmpDate = GetYear(Mid(StartDate, 1, 4)) & "-" & Mid(StartDate, 5, 2) & "-" & Mid(StartDate, 7, 2)
                TmpDate1 = GetYear(Val(Mid(StartDate, 1, 4)) + 1) & "-" & Mid(StartDate, 5, 2) & "-" & Mid(StartDate, 7, 2)
            Else
                cSql = "Select * From  pAppCardEvent Where ConID = '" & ConID & "' And EventName in( 'EXTEND')  " _
                        & "And EventDate = (Select Max(EventDate) as DDate from pAppCardEvent  " _
                        & "Where ConID = '" & ConID & "'  And EventName in( 'EXTEND'))  "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    TmpDate = IIf(IsDBNull(dt1.Rows(0).Item("ExpiryDate")), "", dt1.Rows(0).Item("ExpiryDate"))
                    TmpDate1 = IIf(IsDBNull(dt1.Rows(0).Item("NewExpiryDate")), "", dt1.Rows(0).Item("NewExpiryDate"))
                End If

                If Trim(TmpDate) = "" Then
                    cSql = "Select * From  pAppContract Where ConID = '" & ConID & "'  "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        dDate1 = CDate(dt1.Rows(0).Item("ExpiryDate"))
                        TmpDate1 = dDate1.ToString("yyyyMMdd", engDateFormat)
                    End If
                    TmpDate = Val(Mid(TmpDate1, 1, 4)) - 1 & Mid(TmpDate1, 5, 4)
                End If

                TmpDate = GetYear(Mid(TmpDate, 1, 4)) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
                TmpDate1 = GetYear(Mid(TmpDate1, 1, 4)) & "-" & Mid(TmpDate1, 5, 2) & "-" & Mid(TmpDate1, 7, 2)
            End If

            DayInYear = DateDiff("d", TmpDate, TmpDate1)
            '*******DayInYear = ChkDayInYear(ConID, asCall, asFromDate, asToDate)

        Else      ' 01  Mid(ConID, 1, 1) = "M"  1=จำนอง (M)
            ChkLoan = "01"
            DayInYear = 365
        End If

        k = 0 : SumPrincInt = 0 : PayNo = 0 : KeepIntBAL = 0

        If asCall = "ACCRUE" Then
            SumInt = 0 : MonInt = 0
        ElseIf asCall = "PAYMENT" Then
            If Mid(asFromDate, 7, 2) = "01" Then
                If asExtend = 6 Then
                    SumInt = OIntBAL : MonInt = OIntBAL
                Else
                    SumInt = 0 : MonInt = 0
                End If
            Else
                SumInt = OIntBAL : MonInt = OIntBAL
            End If
        Else
            SumInt = OIntBAL : MonInt = OIntBAL
        End If

        PayNo = asPayNo
        CalPrincAmt = LoanAmt

        If asCall = "ACCRUE" Then
            StartPeriod = asFromDate   'StartDate
            cSql = "Select * from Tmp_IntCalulate  where AppID = '" & AppNo & "' order by DayNo "
        Else  '----- not  "ACCRUE"
            If asCall = "PAYMENT" Then
                If asExtend = 6 Or asExtend = 5 Then
                    StartDate = asFromDate
                Else
                    TmpDate = GetYear(Mid(asFromDate, 1, 4)) & "-" & Mid(asFromDate, 5, 2) & "-" & Mid(asFromDate, 7, 2)
                    StartDate = DateAdd("d", 0, TmpDate).ToString("yyyyMMdd", engDateFormat)  '-1
                End If
            Else
                StartDate = asFromDate
            End If

            cSql = "Select * from Tmp_IntCalulate  where AppID = '" & AppNo & "' And CalDate >= '" & StartDate & "'order by DayNo "
        End If

        dt2 = modCommon.GetExecuteDataTable1(cSql)

        For k = 0 To dt2.Rows.Count - 1

            IntCalDate = dt2.Rows(k).Item("CalDate")
            MonthPay = IIf(IsDBNull(dt2.Rows(k).Item("MonEnd")), "", dt2.Rows(k).Item("MonEnd"))
            CalIntRate = IIf(IsDBNull(dt2.Rows(k).Item("IntRate")), 0, dt2.Rows(k).Item("IntRate"))
            pType = IIf(IsDBNull(dt2.Rows(k).Item("PType")), "0", dt2.Rows(k).Item("PType"))
            PlanPayment = IIf(IsDBNull(dt2.Rows(k).Item("PayAmtPlan")), 0, dt2.Rows(k).Item("PayAmtPlan"))
            PayTypeFlag = "N"

            If MonthPay = "M" Then
                If pType = "3" Then
                    PayTypeFlag = "N"
                ElseIf pType = "1" Then
                    PayTypeFlag = "Y"
                Else
                    If Math.Round(PlanPayment, 2) = 0 Then PayTypeFlag = "N" Else PayTypeFlag = "Y"
                End If
            End If

            'If Trim(Mid(ConID, 1, 2)) = "RP" Then  '  Check 365,366  By Day
            '    TmpDate = GetYear(Mid(IntCalDate, 1, 4)) & "-01-01"
            '    TmpDate1 = GetYear(Mid(IntCalDate, 1, 4)) & "-12-31"
            '    DayInYear = DateDiff("d", TmpDate, TmpDate1) + 1
            '    If k = 0 Then RPDayInt = Math.Round(CalPrincAmt * (CalIntRate / 100), 8)
            'End If

            DayIntAmt = Math.Round(CalPrincAmt * (CalIntRate / 100) * (1 / DayInYear), 8)

            If Trim(Mid(ConID, 1, 2)) = "RP" And OIntBAL < 0 And asCall = "EXTEND" And k = 0 Then
                RPPaidAmt = 0
                cSql = "Select * From pPaymentMPaid Where ConID = '" & ConID & "' And Pdate = '" & asFromDate & "'  "
                dt3 = GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then RPPaidAmt = IIf(IsDBNull(dt3.Rows(0).Item("IntPay")), 0, dt3.Rows(0).Item("IntPay"))

                MonInt = MonInt + DayIntAmt - RPPaidAmt
                SumInt = SumInt + DayIntAmt - RPPaidAmt
            Else
                MonInt = MonInt + DayIntAmt
                SumInt = SumInt + DayIntAmt
            End If

            SumPrincInt = CalPrincAmt + MonInt

            cSql = "Update Tmp_IntCalulate Set Principle = " & CalPrincAmt & " , PrincBAL= " & CalPrincAmt & ", " _
                     & "IntINC = " & DayIntAmt & ",SumPrincInt = " & SumPrincInt & ",IntBAL = " & SumInt & ",RunDate ='" & as_SysDate & "' " _
                     & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And CalDate = '" & IntCalDate & "'"
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            If MonthPay = "M" And IntCalDate >= StartDate And PayTypeFlag = "Y" Then

                If IntCalDate >= FsPayDate Then  ' ====Monend  < firstpaydat  ===  Not Monthend to pay

                    Select Case asCall
                        Case "ACCRUE", "EXTEND", "ADJUSTEXT"
                            If PayNo = 0 Or FsPay = "" Then
                                TmpDate = GetYear(Mid(StartDate, 1, 4)) & "-" & Mid(StartDate, 5, 2) & "-" & Mid(StartDate, 7, 2)
                                TmpDate1 = GetYear(Mid(IntCalDate, 1, 4)) & "-" & Mid(IntCalDate, 5, 2) & "-" & Mid(IntCalDate, 7, 2)
                                pDays = DateDiff("d", TmpDate, TmpDate1) + 1
                                FsPay = "N"
                            Else
                                If IntCalDate = asToDate Then
                                    pDays = Mid(IntCalDate, 7, 2) - 1
                                Else
                                    pDays = MonthEndDate(IntCalDate)      'MaxPeriodDay(Mid(IntCalDate, 5, 2), "MONTH")
                                End If
                            End If

                        Case Else

                            If IntCalDate = FsPayDate Then  '=First Month End
                                If asCall = "PAYMENT" Then
                                    cSql = "Select Sum(IntINC) as IntINC, Count(IntINC) as IntCnt  from Tmp_IntCalulate  Where ConID='" & ConID & "'   " _
                                                & "And CalDate < '" & IntCalDate & "'  And CalDate >= '" & StartDate & "'   "
                                ElseIf PayNo = 0 Or FsPay = "" Then
                                    cSql = "Select Sum(IntINC) as IntINC, Count(IntINC) as IntCnt  from Tmp_IntCalulate  Where ConID='" & ConID & "'   " _
                                                & "And CalDate < '" & IntCalDate & "'  And CalDate >= '" & StartDate & "'   "
                                Else
                                    cSql = "Select Sum(IntINC) as IntINC, Count(IntINC) as IntCnt  from Tmp_IntCalulate   " _
                                                & "Where ConID='" & ConID & "'  And CalDate <= '" & IntCalDate & "'    "
                                End If
                                dt3 = GetExecuteDataTable1(cSql)
                                If dt3.Rows.Count > 0 Then
                                    MonInt = IIf(IsDBNull(dt3.Rows(0).Item("IntINC")), 0, dt3.Rows(0).Item("IntINC")) + DayIntAmt
                                    pDays = IIf(IsDBNull(dt3.Rows(0).Item("IntCnt")), 0, dt3.Rows(0).Item("IntCnt")) + 1
                                End If
                            Else
                                pDays = MaxPeriodDay(Mid(IntCalDate, 5, 2), "MONTH")
                            End If
                    End Select

                    PayNo = PayNo + 1
                    If pType = 1 Then PlanPayment = MonInt
                    If pType = 2 And IntCalDate = asToDate Then PlanPayment = MonInt

                    cSql = "Update Tmp_IntCalulate Set PayPno = " & PayNo & ", DayCal = " & pDays & ", PayAmtPlan = " & PlanPayment & ", " _
                            & "Principle = " & CalPrincAmt & " , IntINC = " & DayIntAmt & ", RunDate =  '" & as_SysDate & "',  PaidAmt = 0  " _
                            & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And CalDate = '" & IntCalDate & "'"
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                    Select Case ChkLoan
                        Case "02"   '---ขายฝาก 
                            If pType = "1" Then                     '--- PType = 1    pay int Only Interest from Calculate
                                InterestDec = MonInt : MonLeftInt = 0
                            Else
                                InterestDec = PlanPayment
                                MonLeftInt = MonInt - PlanPayment
                            End If
                            If InterestDec < 0 Then InterestDec = 0         'If MonLeftInt < 0 Then MonLeftInt = 0
                            KeepIntBAL = MonLeftInt
                            SumPrincInt = CalPrincAmt + PlanPayment
                            cSql = "Update Tmp_IntCalulate Set PrincBAL= " & CalPrincAmt & ",IntBAL = " & MonLeftInt & ", " _
                                   & " IntDEC = " & InterestDec & ", Penalty = " & MonLeftInt & ",  PaidAmt = 0    " _
                                   & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And CalDate = '" & IntCalDate & "'"
                            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                        Case Else  ' ---- ChkLoan = "03" ,"01","04"  'เช่าซื้อ & จำนอง 
                            If pType = "1" Then  '--- PType = 1        pay  Interest from Calculate
                                InterestDec = MonInt
                                SumPrincInt = CalPrincAmt + MonInt   'IntBAL = " & SumInt & ", 
                                cSql = "Update Tmp_IntCalulate Set PrincBAL= " & CalPrincAmt & ",IntBAL = 0, " _
                                    & " IntDEC = " & MonInt & ", PayAmtPlan = " & InterestDec & ", PaidAmt = 0   " _
                                    & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And CalDate = '" & IntCalDate & "'"
                                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                            ElseIf pType = "2" Then  '--- PType = 2 ,     pay int = fix Pay from Setup
                                MonLeftInt = PlanPayment - MonInt
                                SumPrincInt = CalPrincAmt + PlanPayment
                                KeepIntBAL = MonLeftInt
                                If KeepIntBAL <= 0 Then
                                    TmpIntAmt = MonLeftInt * -1
                                    KeepIntBAL = TmpIntAmt
                                    cSql = "Update Tmp_IntCalulate Set PrincBAL= " & CalPrincAmt & ",IntBAL = " & TmpIntAmt & ", " _
                                            & " IntDEC = " & PlanPayment & ", Penalty = " & MonLeftInt & " , PaidAmt = 0    " _
                                            & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And CalDate = '" & IntCalDate & "'"
                                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                                Else
                                    TmpIntAmt = CalPrincAmt - MonLeftInt
                                    cSql = "Update Tmp_IntCalulate Set PrincBAL= " & TmpIntAmt & ",IntBAL = 0 , " _
                                            & " IntDEC = " & MonInt & ", PrincDEC = " & MonLeftInt & ", Penalty = " & MonLeftInt & " , PaidAmt = 0     " _
                                            & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And CalDate = '" & IntCalDate & "'"
                                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                                    CalPrincAmt = TmpIntAmt
                                    KeepIntBAL = 0
                                End If

                            ElseIf pType = "0" Then  '--- PType = 0 pay int = princ

                                If OIntBAL > 0 Then   '   Case There are Intbal for first monend
                                    MonInt = MonInt + OIntBAL
                                    OIntBAL = 0
                                End If

                                If PlanPayment < MonInt Then
                                    KeepIntBAL = MonInt - PlanPayment
                                    MonInt = PlanPayment
                                    PrincDec = 0
                                Else
                                    KeepIntBAL = 0
                                    PrincDec = PlanPayment - MonInt
                                End If

                                If k = 0 And CaseFlag = "EXTRA" Then  '  Principle Already Decrease And Adjust Pending
                                    CalPrincAmt = CalPrincAmt
                                    cSql = "Update pPaymentPending Set  PrincPending = " & PrincDec & " , IntPending= " & MonInt & ",  PaidAmt = 0 , " _
                                           & " PrincBal = " & PrincDec & " , IntBal = " & MonInt & "  Where  ConID = '" & ConID & "' And PDate = '" & IntCalDate & "' "
                                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                                Else
                                    CalPrincAmt = CalPrincAmt - PrincDec
                                End If

                                SumPrincInt = CalPrincAmt + MonInt

                                cSql = "Update Tmp_IntCalulate Set PrincBAL= " & CalPrincAmt & ",IntBAL =  " & KeepIntBAL & " ,  " _
                                    & " PrincDEC= " & PrincDec & ", IntDEC = " & MonInt & ",SumPrincInt = " & SumPrincInt & ",  PaidAmt = 0  " _
                                    & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And CalDate = '" & IntCalDate & "'"
                                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                                CaseFlag = ""
                            End If
                    End Select

                    SumInt = KeepIntBAL : MonInt = KeepIntBAL  '   Clear Sum Monthly Int.

                End If
            End If

        Next

        Dim TmpIntRate As Double = 0
        Dim TotalDraw As Double = 0
        Dim TotalCompD As Double = 0
        Dim TmpCompLeft As Double = 0
        Dim TmpCompound As Double = 0

        If asCall = "ACCRUE" Then

            If ChkLoan = "02" Then
                CompoundINT = Math.Round(RPDayInt)
                CompoundAmt = Math.Round(CalPrincAmt + CompoundINT, 2)
            Else
                cSql = "Select Sum(IntINC) as IntINC  from Tmp_IntCalulate where ConID='" & ConID & "'  " _
                                & " And CalDate > '" & asFromDate & "' And CalDate <= '" & asToDate & "' "
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then CompoundINT = IIf(IsDBNull(dt2.Rows(0).Item("IntINC")), 0, dt2.Rows(0).Item("IntINC"))
                CompoundAmt = Math.Round(LoanAmt + CompoundINT, 2)
            End If

            If ChkLoan = "02" And asCall = "ACCRUE" Then  '  RP
                cSql = "Update pAppContract Set  InterestPenalty = " & CompoundAmt & " , InterestPending = " & CompoundAmt & ", " _
                        & "TopUpAmount = " & CompoundAmt & "  Where  ConID = '" & ConID & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            Else
                cSql = "Update pAppContract Set  InterestPenalty = " & CompoundAmt & "  Where  ConID = '" & ConID & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

        ElseIf asCall = "ADJUSTINTPAY" And ChkLoan = "02" And asExtend = 99 Then  '  RP

            cSql = "Select Sum(IntINC) as IntINC  from Tmp_IntCalulate where ConID='" & ConID & "'  " _
                            & " And CalDate > '" & asFromDate & "' And CalDate <= '" & asToDate & "' "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then CompoundINT = IIf(IsDBNull(dt2.Rows(0).Item("IntINC")), 0, dt2.Rows(0).Item("IntINC"))

            CompoundAmt = Math.Round(CalPrincAmt + CompoundINT, 2)
            cSql = "Update pAppContract Set  InterestPenalty = " & CompoundAmt & "  Where  ConID = '" & ConID & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        ElseIf asCall = "EXTEND" Then

            cSql = "Select TotalDraw,InterestPending, TopUpAmount From pAppContract where ConID='" & ConID & "'   "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                TotalDraw = IIf(IsDBNull(dt2.Rows(0).Item("TotalDraw")), 0, dt2.Rows(0).Item("TotalDraw"))
                TmpCompLeft = IIf(IsDBNull(dt2.Rows(0).Item("InterestPending")), 0, dt2.Rows(0).Item("InterestPending"))
                TmpCompound = IIf(IsDBNull(dt2.Rows(0).Item("TopUpAmount")), 0, dt2.Rows(0).Item("TopUpAmount"))
            End If

            cSql = "Select Max(PaidDate) as CDate from pPaymentMPaid  where ConID='" & ConID & "'  "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt2.Rows(0).Item("CDate")), "", dt2.Rows(0).Item("CDate"))

            cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & TmpCompLeft & ",PlanCompound = " & TmpCompLeft & "  " _
                    & " Where  ConID = '" & ConID & "'  And CalDate >= '" & TmpDate & "' And CalDate <= '" & asFromDate & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Select Sum(IntINC) as IntINC  from Tmp_IntCalulate where ConID='" & ConID & "'  " _
                    & " And CalDate > '" & asFromDate & "' And CalDate <= '" & asToDate & "' "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then CompoundINT = IIf(IsDBNull(dt2.Rows(0).Item("IntINC")), 0, dt2.Rows(0).Item("IntINC"))

            CompoundAmt = Math.Round(TmpCompLeft + CompoundINT, 2)  'Math.Round(CalPrincAmt + CompoundINT, 2)

            cSql = "Update pAppContract Set  TopUpAmount = " & CompoundAmt & ",InterestPending = " & CompoundAmt & "  " _
                    & " Where  ConID = '" & ConID & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Select IntRate from Tmp_IntCalulate  where ConID='" & ConID & "'  " _
                  & " And CalDate = (Select Max(CalDate) as CalDate from Tmp_IntCalulate  where ConID='" & ConID & "' " _
                  & " And CalDate < '" & asFromDate & "' )"
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then TmpIntRate = IIf(IsDBNull(dt2.Rows(0).Item("IntRate")), 0, dt2.Rows(0).Item("IntRate"))

            If Math.Round(TmpIntRate, 2) <> Math.Round(CalIntRate, 2) Then  '  RP Case Extend Change Int Rate

                TotalCompD = TotalDraw + (Math.Round(TotalDraw * (CalIntRate / 100) * (asExtend / 12), 2))

                cSql = "Update pAppContract Set  InterestPenalty = " & TotalCompD & "  Where  ConID = '" & ConID & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

        End If

        '-**********************   Clear Last Period
        Dim LastMonDate As String = ""
        Dim LastCalDate As String = ""
        Dim EndCalDate As String = ""
        Dim EndMonDate As String = ""
        Dim LastMonInt As Double = 0
        Dim LastPrincAmt As Double = 0
        Dim CalDate As String = ""
        Dim CalDate1 As String = ""
        Dim LasIntBal As Double = 0
        Dim NotAdjust As String = ""
        Dim CountRec As Integer = 0
        Dim RPLastInt As Double = 0

        MonLeftInt = 0

        cSql = "Select max(CalDate) as cDate, max(PayPno) as pNo from Tmp_IntCalulate " _
                 & " where ConID='" & ConID & "' And  MonEnd in ('M','X') and isnull(PayPno,0) > 0 "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            LastMonDate = IIf(IsDBNull(dt2.Rows(0).Item("cDate")), "", dt2.Rows(0).Item("cDate"))
            PayNo = IIf(IsDBNull(dt2.Rows(0).Item("pNo")), 0, dt2.Rows(0).Item("pNo"))
        End If

        cSql = "Select Count(MonEnd) as pNo from Tmp_IntCalulate  where ConID='" & ConID & "'  " _
                 & " And CalDate >= '" & asFromDate & "' And CalDate <= '" & LastMonDate & "' And MonEnd = 'M' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then CountRec = IIf(IsDBNull(dt2.Rows(0).Item("pNo")), 0, dt2.Rows(0).Item("pNo"))

        If LastMonDate = asToDate And CountRec = 1 Then NotAdjust = "Y"
        If CountRec = 0 Then LastMonDate = asToDate

        EndMonDate = Mid(LastMonDate, 1, 6) & MonthEndDate(LastMonDate)

        cSql = "Select max(CalDate) as cDate  from Tmp_IntCalulate where ConID='" & ConID & "'  "  'Select EndDate
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then LastCalDate = IIf(IsDBNull(dt2.Rows(0).Item("cDate")), "", dt2.Rows(0).Item("cDate"))
        EndCalDate = LastCalDate

        If ChkLoan = "02" Then '---------- case RP 

            If asExtDue = "UNPAID" And asCall = "EXTEND" Then
                pDays = MonthEndDate(Mid(LastMonDate, 1, 6))
                TmpDate = Mid(asFromDate, 1, 6) & "01"   'CalDate >= '" & asFromDate & "' 
                cSql = "Select Sum(IntDEC) as IntINC  from Tmp_IntCalulate where ConID='" & ConID & "'  " _
                       & " And CalDate >= '" & TmpDate & "' And CalDate < '" & LastMonDate & "' And MonEnd = 'M' "
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then TmpIntAmt = IIf(IsDBNull(dt2.Rows(0).Item("IntINC")), 0, dt2.Rows(0).Item("IntINC"))
            Else
                pDays = Val(Mid(asToDate, 7, 2)) - 1
                If asExtend = 99 Then  '  Case Pay on Due only 1 Period
                    cSql = "Select Sum(IntINC) as IntINC  from Tmp_IntCalulate where ConID='" & ConID & "'  " _
                            & " And CalDate > '" & asFromDate & "' And CalDate <= '" & LastCalDate & "' "
                Else
                    cSql = "Select Sum(IntDEC) as IntINC  from Tmp_IntCalulate where ConID='" & ConID & "'  " _
                              & " And CalDate > '" & asFromDate & "' And CalDate < '" & LastCalDate & "' And MonEnd = 'M' "
                End If
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then TmpIntAmt = IIf(IsDBNull(dt2.Rows(0).Item("IntINC")), 0, dt2.Rows(0).Item("IntINC"))
            End If
            If asExtend = 99 Then
                MonInt = Math.Round(TmpIntAmt, 2)
            Else
                MonInt = CompoundINT - TmpIntAmt
            End If
            LastMonInt = MonInt
        End If  '   check Case RP

        'date error 
        CalDate1 = GetYear(Val(Mid(LastCalDate, 1, 4))) & "-" & Mid(LastCalDate, 5, 2) & "-" & Mid(LastCalDate, 7, 2)
        CalDate = DateAdd("d", -1, CalDate1).ToString("yyyyMMdd", engDateFormat)
        cSql = "Select * from Tmp_IntCalulate where ConID='" & ConID & "'  And CalDate =  '" & CalDate & "' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then LastPrincAmt = IIf(IsDBNull(dt2.Rows(0).Item("Principle")), 0, dt2.Rows(0).Item("Principle"))

        If EndMonDate = LastCalDate Then  '------------ Last Period is MonthEnd 

            cSql = "Select Max(CalDate) as cDate  from Tmp_IntCalulate where ConID='" & ConID & "' " _
                   & " And MonEnd in ('M','X')  and CalDate <  '" & EndCalDate & "' "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then TmpDate2 = IIf(IsDBNull(dt2.Rows(0).Item("cDate")), "", dt2.Rows(0).Item("cDate"))

            cSql = "Select IntBAL from Tmp_IntCalulate where ConID='" & ConID & "' And CalDate = '" & TmpDate2 & "'  "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then LasIntBal = IIf(IsDBNull(dt2.Rows(0).Item("IntBAL")), 0, dt2.Rows(0).Item("IntBAL"))

            If ChkLoan <> "02" Then '---------- case  Not  RP
                cSql = "Select Sum(IntINC) as IntINC, Count(IntINC) as IntCnt  from Tmp_IntCalulate where ConID='" & ConID & "'  " _
                          & " And CalDate > '" & TmpDate2 & "' And CalDate < '" & EndCalDate & "' "
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    MonInt = IIf(IsDBNull(dt2.Rows(0).Item("IntINC")), 0, dt2.Rows(0).Item("IntINC"))
                    pDays = IIf(IsDBNull(dt2.Rows(0).Item("IntCnt")), 0, dt2.Rows(0).Item("IntCnt"))
                    MonInt = MonInt + MonLeftInt + LasIntBal
                End If
            Else
                RPLastInt = MonInt
                If MonInt < 0 Then MonInt = 0
            End If

            cSql = "Update Tmp_IntCalulate Set  PayAmtPlan = " & LastPrincAmt & " + " & RPLastInt & ", PrincBAL=0, IntINC = 0, IntBAL =0, MonEnd = 'M', " _
                & "DayCal =" & pDays & ", PrincDEC= " & LastPrincAmt & "  , IntDEC = " & MonInt & ", SumPrincInt = " & LastPrincAmt & "  + " & RPLastInt & "  " _
                & " Where  ConID = '" & ConID & "' And CalDate = '" & EndCalDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Else    ' ------------ Last Period is not MonthEnd 

            If ChkLoan <> "02" Then '---------- case  Not  RP
                cSql = "Select Max(CalDate) as CDate  from Tmp_IntCalulate where ConID='" & ConID & "' " _
                         & " And MonEnd = 'M'  And CalDate < '" & EndCalDate & "' "
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then EndMonDate = IIf(IsDBNull(dt2.Rows(0).Item("CDate")), "", dt2.Rows(0).Item("CDate"))

                cSql = "Select IntBAL from Tmp_IntCalulate where ConID='" & ConID & "' And CalDate = '" & EndMonDate & "'  "
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then LasIntBal = IIf(IsDBNull(dt2.Rows(0).Item("IntBAL")), 0, dt2.Rows(0).Item("IntBAL"))

                cSql = "Select Sum(IntINC) as IntINC  from Tmp_IntCalulate where ConID='" & ConID & "' " _
                         & " And CalDate > '" & EndMonDate & "' And CalDate < '" & EndCalDate & "' "
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then MonInt = IIf(IsDBNull(dt2.Rows(0).Item("IntINC")), 0, dt2.Rows(0).Item("IntINC"))
                MonInt = MonInt + MonLeftInt + LasIntBal
                cDate1 = GetYear(Mid(EndMonDate, 1, 4)) & "-" & Mid(EndMonDate, 5, 2) & "-" & Mid(EndMonDate, 7, 2)
                cDate2 = GetYear(Mid(EndCalDate, 1, 4)) & "-" & Mid(EndCalDate, 5, 2) & "-" & Mid(EndCalDate, 7, 2)
                pDays = DateDiff("d", cDate1, cDate2)

                If asCall = "ADJEXPIRE" Then
                    cSql = "Update Tmp_IntCalulate Set DayCal =" & pDays & ",MonEnd = 'M', PrincBAL=0, " _
                        & "PayAmtPlan = " & LastPrincAmt & " + " & MonInt & ", PrincDEC= " & LastPrincAmt & " , IntDEC =  " & MonInt & " ,IntINC =0, IntBAL = 0,   " _
                        & "SumPrincInt =  " & LastPrincAmt & " + " & MonInt & "    Where  ConID = '" & ConID & "' And CalDate = '" & EndCalDate & "' "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                Else
                    cSql = "Update Tmp_IntCalulate Set PayPno = " & PayNo + 1 & " ,DayCal =" & pDays & ",MonEnd = 'M', PrincBAL=0, " _
                        & "PayAmtPlan = " & LastPrincAmt & " + " & MonInt & ", PrincDEC= " & LastPrincAmt & " , IntDEC =  " & MonInt & " ,IntINC =0, IntBAL = 0,   " _
                        & "SumPrincInt =  " & LastPrincAmt & " + " & MonInt & "    Where  ConID = '" & ConID & "' And CalDate = '" & EndCalDate & "' "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If

            Else   '---- Case RP
                If MonInt < 0 Then MonInt = 0

                If NotAdjust = "Y" Then  '   For Case Pay on DueDate
                    cSql = "Update Tmp_IntCalulate Set  PayAmtPlan = IntDEC + " & LastPrincAmt & " ,IntINC =0, IntBAL = 0,   " _
                        & "PrincDec = " & LastPrincAmt & " , SumPrincInt = IntDEC + " & LastPrincAmt & "  " _
                        & " Where  ConID = '" & ConID & "' And CalDate = '" & EndCalDate & "' "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                Else
                    cSql = "Update Tmp_IntCalulate Set  DayCal =" & pDays & ",MonEnd = 'M', PrincBAL=0," _
                        & "PayAmtPlan = " & LastPrincAmt & " + " & MonInt & ", PrincDEC= " & LastPrincAmt & " , IntDEC =  " & MonInt & " ,IntINC =0, IntBAL = 0,   " _
                        & "SumPrincInt =  " & LastPrincAmt & " + " & MonInt & "    Where  ConID = '" & ConID & "' And CalDate = '" & EndCalDate & "' "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)   ' PaypNo = " & PayNo + 1 & " ,
                End If
            End If

        End If
        '--- check Drawdown not delete when total draw amt <> loan amt
        Dim DrawTot As Double = 0
        Dim LoanTot As Double = 0

        cSql = "Select *  from pAppContract where ConID='" & ConID & "' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            DrawTot = IIf(IsDBNull(dt2.Rows(0).Item("TotalDraw")), 0, dt2.Rows(0).Item("TotalDraw"))
            LoanTot = IIf(IsDBNull(dt2.Rows(0).Item("LoanAmount")), 0, dt2.Rows(0).Item("LoanAmount"))
        End If
        If Math.Round(LoanTot, 2) = Math.Round(DrawTot, 2) And (asCall = "DRAWDOWN" Or asCall = "ACCRUE") Then
            cSql = "Delete Tmp_IntCalulate where ConID = '" & ConID & "'  And Principle <= 0 "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        '----------------------------------------
        If ChkLoan = "01" Or ChkLoan = "04" Then   '---- จำนอง

            cSql = "Update Tmp_IntCalulate Set  CompoundAmt = 0,  PlanCompound = 0   " _
                    & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        ElseIf ChkLoan = "02" Then   '----- ขายฝาก คิดค่าสินไถ่

            If asCall <> "PAYMENT" Then

                If asCall = "EXTEND" Then
                    cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & CompoundAmt & ",  PlanCompound =" & CompoundAmt & ",  " _
                            & " PayAmtPlan = 0, PrincDEC = 0 Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And CalDate = '" & asFromDate & "' "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                Else
                    cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & CompoundAmt & ",  PlanCompound =" & CompoundAmt & "  " _
                            & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And DayNo = 1 "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If

                cSql = "select * From Tmp_IntCalulate Where ConID='" & ConID & "'  And CalDate >= '" & asFromDate & "' Order by CalDate "
                dt2 = GetExecuteDataTable1(cSql)
                For i = 0 To dt2.Rows.Count - 1
                    TmpDate = IIf(IsDBNull(dt2.Rows(i).Item("CalDate")), "", dt2.Rows(i).Item("CalDate"))
                    MonLeftInt = IIf(IsDBNull(dt2.Rows(i).Item("PayAmtPlan")), 0, dt2.Rows(i).Item("PayAmtPlan"))
                    cDate2 = IIf(IsDBNull(dt2.Rows(i).Item("MonEnd")), "", dt2.Rows(i).Item("MonEnd"))

                    If Trim(cDate2) = "M" Then
                        CompoundAmt = Math.Round(CompoundAmt - MonLeftInt, 2)
                    End If

                    cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & CompoundAmt & ", PlanCompound = " & CompoundAmt & "  " _
                            & "  Where  ConID = '" & ConID & "' And CalDate = '" & TmpDate & "' "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                Next

            Else '--- Case Payment

                If asFromDate = StartDate Then  ' Regen Compound

                    cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & CompoundAmt & ",  PlanCompound =" & CompoundAmt & "  " _
                            & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And DayNo = 1 "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                    cSql = "select * From Tmp_IntCalulate Where ConID='" & ConID & "'  And CalDate >= '" & asFromDate & "' Order by CalDate "
                    dt2 = GetExecuteDataTable1(cSql)
                    For i = 0 To dt2.Rows.Count - 1
                        TmpDate = IIf(IsDBNull(dt2.Rows(i).Item("CalDate")), "", dt2.Rows(i).Item("CalDate"))
                        MonLeftInt = IIf(IsDBNull(dt2.Rows(i).Item("PayAmtPlan")), 0, dt2.Rows(i).Item("PayAmtPlan"))
                        cDate2 = IIf(IsDBNull(dt2.Rows(i).Item("MonEnd")), "", dt2.Rows(i).Item("MonEnd"))

                        If Trim(cDate2) = "M" Then
                            CompoundAmt = Math.Round(CompoundAmt - MonLeftInt, 2)
                        End If

                        cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & CompoundAmt & ", PlanCompound = " & CompoundAmt & "  " _
                                & "  Where  ConID = '" & ConID & "' And CalDate = '" & TmpDate & "' "
                        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    Next

                End If

            End If


        ElseIf ChkLoan = "03" Then  '----- เช่าซื้อ  ราคาเช่าซื้อ

            cSql = "select Max(CalDate) as cDate From Tmp_IntCalulate Where ConID='" & ConID & "'  "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt2.Rows(0).Item("cDate")), "", dt2.Rows(0).Item("cDate"))

            cSql = "Update Tmp_IntCalulate Set  PayAmtPlan = PrincDEC + IntDEC  " _
                    & " Where  ConID = '" & ConID & "' And CalDate = '" & TmpDate & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "select round(sum(PayAmtPlan),2) as cAmt From Tmp_IntCalulate Where ConID='" & ConID & "'  And MonEnd = 'M' "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then CompoundAmt = IIf(IsDBNull(dt2.Rows(0).Item("cAmt")), 0, dt2.Rows(0).Item("cAmt"))

            cSql = "select InterestPenalty  as cAmt From pAppContract Where ConID='" & ConID & "'   "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then CompoundAmt = IIf(IsDBNull(dt2.Rows(0).Item("cAmt")), 0, dt2.Rows(0).Item("cAmt"))

            If asCall = "ACCRUE" Then
                cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & CompoundAmt & ",  PlanCompound =" & CompoundAmt & "  " _
                    & " Where AppID = '" & AppNo & "' And  ConID = '" & ConID & "' And DayNo = 1 "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            ElseIf asCall = "ADJUSTEXT" Then
                cSql = "select * From pAppIntCalulate Where ConID='" & ConID & "'  And CalDate = '" & asFromDate & "' "
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    CompoundINT = IIf(IsDBNull(dt2.Rows(0).Item("CompoundAmt")), 0, dt2.Rows(0).Item("CompoundAmt"))
                End If
                CompoundAmt = Math.Round(CompoundAmt - CompoundINT, 2)

            Else   'ElseIf asCall = "ADJUSTINT" Then

                cSql = "Select Sum(IntINC) as cInt  from Tmp_IntCalulate  where ConID='" & ConID & "' And  CalDate >='" & asFromDate & "'  "
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then CompoundINT = IIf(IsDBNull(dt2.Rows(0).Item("cInt")), 0, dt2.Rows(0).Item("cInt"))
                CompoundAmt = Math.Round(CalPrincAmt + CompoundINT, 2)

            End If

            cSql = "select * From Tmp_IntCalulate Where ConID='" & ConID & "'  And CalDate >= '" & asFromDate & "' Order by CalDate "
            dt2 = GetExecuteDataTable1(cSql)
            For i = 0 To dt2.Rows.Count - 1
                TmpDate = IIf(IsDBNull(dt2.Rows(i).Item("CalDate")), "", dt2.Rows(i).Item("CalDate"))
                MonLeftInt = IIf(IsDBNull(dt2.Rows(i).Item("IntDEC")), 0, dt2.Rows(i).Item("IntDEC")) +
                                      IIf(IsDBNull(dt2.Rows(i).Item("PrincDEC")), 0, dt2.Rows(i).Item("PrincDEC"))
                CompoundAmt = Math.Round(CompoundAmt - MonLeftInt, 2)

                cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & CompoundAmt & ", PlanCompound = " & CompoundAmt & "  " _
                        & "  Where  ConID = '" & ConID & "' And CalDate = '" & TmpDate & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            Next

        End If
        '----  Clear Value on ExpiryDate-------------

        cSql = "Select max(CalDate) as cDate  from Tmp_IntCalulate where ConID='" & ConID & "'  "  'Select EndDate
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then EndCalDate = IIf(IsDBNull(dt2.Rows(0).Item("cDate")), "", dt2.Rows(0).Item("cDate"))

        cSql = "Update Tmp_IntCalulate Set  SumPrincInt =  PrincBal + IntBAL  Where  ConID = '" & ConID & "' And MonEnd = 'M' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update Tmp_IntCalulate Set  MonEnd = 'M' ,IntINC = 0, IntBal = 0 ,SumPrincInt = 0 ,Principle = 0, PrincBal = 0   " _
                & " Where  ConID = '" & ConID & "' And CalDate = '" & EndCalDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update Tmp_IntCalulate Set  Principle = 0, PrincBal = 0, PrincDEC = 0, IntDEC = 0, IntINC = 0, IntBAL = 0, SumPrincInt = 0  " _
                & "  Where  ConID = '" & ConID & "' And IntINC < 0 "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If ChkLoan = "02" Then  '---------- case RP 
            cSql = "Select max(CalDate) as cDate  from Tmp_IntCalulate where ConID='" & ConID & "' And CalDate < '" & EndCalDate & "' "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt2.Rows(0).Item("cDate")), "", dt2.Rows(0).Item("cDate"))

            cSql = "Select * from Tmp_IntCalulate where ConID='" & ConID & "'  And CalDate =  '" & TmpDate & "' "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                SumInt = Math.Round(IIf(IsDBNull(dt2.Rows(0).Item("IntBAL")), 0, dt2.Rows(0).Item("IntBAL")), 2)
            End If
            CompoundAmt = CalPrincAmt + SumInt

            If asCall = "ACCRUE" Then
                cSql = "Update Tmp_IntCalulate Set  IntDEC = " & SumInt & ", PayAmtPlan = " & CompoundAmt & " , " _
                        & "SumPrincInt = 0 ,CompoundAmt = 0, PlanCompound = 0   " _
                        & " Where  ConID = '" & ConID & "' And CalDate = '" & EndCalDate & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            Else

                cSql = "Update Tmp_IntCalulate Set  PayAmtPlan = " & CompoundAmt & ",PrincBAL=0, IntINC = 0, IntBAL =0, MonEnd = 'M', " _
                        & "DayCal =" & pDays & ", PrincDEC= " & CalPrincAmt & " , IntDEC = " & SumInt & ", SumPrincInt = 0 ,CompoundAmt = 0, PlanCompound = 0   " _
                        & " Where  ConID = '" & ConID & "' And CalDate = '" & EndCalDate & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

        End If

    End Sub

    Public Function GenerateIRR(asConID As String, asLoanAmt As Double) As Double
        Dim guess As Double = 0
        Dim rowCount As Integer = 0
        Dim CalIRR As Double = 0
        Dim MaxSeq As Integer = 0
        Dim LastAmt As Double = 0

        cSql = "Delete  TmpIRR"
        GetExecuteNonQuery(cSql)

        cSql = "Insert into TmpIRR(IRRSeq,IRRAmt) "
        cSql += "SELECT row_number() OVER (ORDER BY dayNo) n,
                       isnull(payamtplan, 0) From pAppIntCalulate_Hist  Where ConID = '" & asConID & "' and AppSeq = 0"
        GetExecuteNonQuery(cSql)
        cSql = "Update TmpIRR set IRRSeq = IRRSeq +1"
        GetExecuteNonQuery(cSql)
        '---------Insert Seq =1------
        cSql = "Insert into TmpIRR(IRRSeq,IRRAmt)Values(1," & asLoanAmt * -1 & ")"
        GetExecuteNonQuery(cSql)

        cSql = "Select Max(IRRSeq) as MaxSeq  from TmpIRR "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then MaxSeq = dt1.Rows(0).Item("MaxSeq")

        cSql = "Select IRRAmt  from TmpIRR Where IRRSeq = " & MaxSeq & " "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then LastAmt = IIf(IsDBNull(dt1.Rows(0).Item("IRRAmt")), 0, dt1.Rows(0).Item("IRRAmt"))

        cSql = "Update TmpIRR set IRRAmt = " & LastAmt & " Where IRRSeq = " & MaxSeq - 1 & " "
        GetExecuteNonQuery(cSql)

        cSql = "Delete  TmpIRR Where IRRSeq = " & MaxSeq & " "
        GetExecuteNonQuery(cSql)

        cSql = "Select * from TmpIRR Order by IRRSeq "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            Dim values(dt.Rows.Count) As Double
            For i = 0 To dt.Rows.Count - 1
                values(i + 1) = IIf(IsDBNull(dt1.Rows(i).Item("IRRAmt")), 0, dt1.Rows(i).Item("IRRAmt"))
            Next
            CalIRR = IRR(values, guess)
            GenerateIRR = CalIRR
            'MsgBox("IRR = " & cal)
        Else
            GenerateIRR = 0
        End If
        Return GenerateIRR
    End Function

    Public Sub GenDailyAccruePayment(ConID As String, asRecal As String, RecalAmt As Double, asCallRecal As String, asExtSeq As Integer)
        Dim as_SysDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        Dim k As Integer = 0
        Dim AppNo As String = ""
        Dim StartDate As String = ""
        Dim EndDate As String = ""
        Dim FsPayDate As String = ""
        Dim LoanAmt As Double = 0
        Dim LPeriod As Integer = 0
        Dim dDate1 As Date
        Dim cDate2 As String = ""
        Dim cDate1 As String = ""
        Dim RecalDate As String = ""
        Dim TmpDate As String = ""
        Dim TmpDate1 As String = ""
        Dim CalIntRate As Double = 0
        Dim MonthPay As String = ""
        Dim CalPrincAmt As Double = 0
        Dim ContPrincAmt As Double = 0
        Dim PlanPayment As Double = 0
        Dim ChkDayPay As String = ""
        Dim pType As String = ""
        Dim MaxDate As String = ""
        Dim MinDate As String = ""
        Dim CardSeq As Integer = 0
        Dim CardDesc As String = ""
        Dim IntCode As String = ""
        Dim Spread As Double = 0
        Dim RowNo As Integer = 0
        Dim PayNo As Integer = 0
        Dim RecalIntBAL As Double = 0
        Dim PendingInt As Double = 0
        Dim asExtend As Integer = 0
        Dim asExtLast As String = ""
        Dim asExtDue As String = ""
        Dim LastExpire As String = ""
        Dim SaveRecal As String = ""
        Dim RecalType As String = ""
        Dim LastIntDate As String = ""
        Dim PaidMonEnd As String = ""
        Dim MEndFlag As String = ""
        Dim OldExpiry As String = ""
        Dim DayINT As Double = 0
        Dim TmpAmount As Double = 0
        Dim LastRow As Integer = 0
        Dim ExpiryDate As String = ""
        Dim ProdCode As String = ""
        Dim TmpRef As String = ""
        Dim TmpDDate As String = ""
        Dim TmpDDate2 As String = ""
        Dim KeepRecalDate As String = ""
        Dim KeepRecalAmt As String = ""

        cSql = "Select  *  from pAppContract  where ConID = '" & ConID & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            AppNo = dt2.Rows(0).Item("AppID")
            LPeriod = dt2.Rows(0).Item("LoanMonth")
            ContPrincAmt = Math.Round(dt2.Rows(0).Item("LoanBalance"), 2)
            ChkDayPay = Format(dt2.Rows(0).Item("DayofPayment"), "00")
            dDate1 = CDate(dt2.Rows(0).Item("StartDate"))
            StartDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt2.Rows(0).Item("ExpiryDate"))
            ExpiryDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt2.Rows(0).Item("TermSheetCreDate"))
            EndDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt2.Rows(0).Item("FirstPayDate"))
            FsPayDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            SaveRecal = IIf(IsDBNull(dt2.Rows(0).Item("RecalDate")), asRecal, dt2.Rows(0).Item("RecalDate"))
            dDate1 = CDate(dt2.Rows(0).Item("LastIntDate"))
            LastIntDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            ProdCode = dt2.Rows(0).Item("CollAcceptCode")
        End If

        KeepRecalAmt = RecalAmt

        If ExpiryDate <> EndDate Then
            cSql = "Select Max(SeqNo) as MSeq From pAppInterestRate  where AppID = '" & AppNo & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then PayNo = IIf(IsDBNull(dt2.Rows(0).Item("MSeq")), 1, dt2.Rows(0).Item("MSeq"))
            If ExpiryDate > EndDate Then
                cSql = "Update pAppInterestRate Set ToDate = '" & ExpiryDate & "' where AppID = '" & AppNo & "' And SeqNo = " & PayNo & " "
            Else
                cSql = "Update pAppInterestRate Set ToDate = '" & EndDate & "' where AppID = '" & AppNo & "' And SeqNo = " & PayNo & " "
            End If
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        If asCallRecal = "ADJUSTINT" Then
            cSql = "Select  Max(SeqNo) as SeqNo  from pAppCardEvent  where ConID = '" & ConID & "' And EventName = 'ADJUST EXTEND'  "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then RowNo = dt2.Rows(0).Item("SeqNo")

            cSql = "Select  *  from pAppCardEvent  where ConID = '" & ConID & "' And EventName = 'ADJUST EXTEND'  And SeqNo = " & RowNo & " "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then OldExpiry = dt2.Rows(0).Item("ExpiryDate")
        End If

        If asCallRecal = "ADJUSTINTPAY" Then
            cSql = "Select  Max(SeqNo) as SeqNo  from pAppCardEvent  where ConID = '" & ConID & "' And EventName = 'ADJUST PAYMENT & INTEREST'  "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then RowNo = dt2.Rows(0).Item("SeqNo")

            cSql = "Select  *  from pAppCardEvent  where ConID = '" & ConID & "' And EventName = 'ADJUST PAYMENT & INTEREST'  And SeqNo = " & RowNo & " "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then OldExpiry = dt2.Rows(0).Item("ExpiryDate")
        End If

        TmpDate = Mid(asRecal, 1, 6) & MonthEndDate(asRecal)
        If TmpDate = asRecal Then
            TmpDate1 = asRecal
        Else
            cDate1 = GetYear(Mid(asRecal, 1, 4)) & "-" & Mid(asRecal, 5, 2) & "-" & Mid(asRecal, 7, 2)
            TmpDate1 = DateAdd("d", -1, cDate1).ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select  *  from pAppIntCalulate  where ConID = '" & ConID & "' And  CalDate = '" & TmpDate1 & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then CalPrincAmt = dt1.Rows(0).Item("PrincBAL")

        If RecalAmt = 999 Or RecalAmt = 888 Then     'Case Overdue And Cal on 
            CalPrincAmt = ContPrincAmt
            RecalAmt = 0
        End If

        If asCallRecal = "PAYMENT" Then
            CardSeq = 2 : RecalDate = asRecal
        ElseIf asCallRecal = "CHANGEINT" Or asCallRecal = "ADJUSTCAL" Then
            CardSeq = 2 : RecalDate = asRecal
        ElseIf asCallRecal = "ADJPAID" Or asCallRecal = "ADJEXPIRE" Then
            CardSeq = 3 : RecalDate = asRecal
        ElseIf asCallRecal = "ADJUSTINT" Or asCallRecal = "ADJUSTINTPAY" Then
            CardSeq = 4
            If asRecal <= OldExpiry Then
                RecalDate = asRecal
            Else
                cDate1 = GetYear(Mid(asRecal, 1, 4)) & "-" & Mid(asRecal, 5, 2) & "-" & Mid(asRecal, 7, 2)
                RecalDate = DateAdd("d", -1, cDate1).ToString("yyyyMMdd", engDateFormat)
            End If
        Else
            CardSeq = 4 : RecalDate = SaveRecal
        End If

        If Val(Mid(asRecal, 1, 4)) > 2500 Then RecalDate = Val(Mid(asRecal, 1, 4)) - 543 & Mid(asRecal, 5, 2) & Mid(asRecal, 7, 2)

        PaidMonEnd = Mid(asRecal, 1, 6) & MonthEndDate(asRecal)
        If PaidMonEnd = asRecal Then   ' on MonthEnd
            RecalType = "M"
            TmpDate = asRecal
        Else
            RecalType = "X"
            cDate1 = GetYear(Mid(RecalDate, 1, 4)) & "-" & Mid(RecalDate, 5, 2) & "-" & Mid(RecalDate, 7, 2)
            TmpDate = DateAdd("d", -1, cDate1).ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select  *  from pAppIntCalulate  where ConID = '" & ConID & "' And CalDate = '" & TmpDate & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            RecalIntBAL = IIf(IsDBNull(dt1.Rows(0).Item("IntBAL")), 0, dt1.Rows(0).Item("IntBAL"))  '            CalPrincAmt = dt1.Rows(0).Item("PrincBAL")
            If Math.Round(RecalIntBAL, 2) < 0 Then RecalIntBAL = 0
        End If

        If asCallRecal = "PAYMENT" Then
            MEndFlag = "N"
            If asExtSeq = 9 Then
                RecalType = "X"
                RecalDate = asRecal
                RecalIntBAL = 0
                asExtend = 9

            ElseIf asExtSeq = 3 Then  ' Recal With New PrincBalance
                RecalDate = asRecal
                cSql = "Select  *  from pAppContract  where ConID = '" & ConID & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    CalPrincAmt = IIf(IsDBNull(dt2.Rows(0).Item("LoanBalance")), 0, dt2.Rows(0).Item("LoanBalance"))
                End If
                cDate1 = Mid(asRecal, 1, 6) & "01"
                cSql = "Select  Sum(IntINC) as IntBAL  from pAppIntCalulate  where ConID = '" & ConID & "' " _
                                & " And CalDate >= '" & cDate1 & "' And CalDate < '" & asRecal & "'"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    RecalIntBAL = IIf(IsDBNull(dt1.Rows(0).Item("IntBAL")), 0, dt1.Rows(0).Item("IntBAL"))
                    If Math.Round(RecalIntBAL, 2) < 0 Then RecalIntBAL = 0
                End If

            ElseIf asExtSeq = 5 Then  ' Recal Fixdate RP
                RecalDate = asRecal
                RecalIntBAL = 0
                asExtend = 5

            ElseIf asExtSeq = 6 Then  ' Recal Pay beforedue  princ=0 And have IntLeft
                RecalIntBAL = 0

            ElseIf asExtSeq = 7 Then  ' Recal PrincBAL HP
                RecalDate = asRecal
                cDate1 = Mid(asRecal, 1, 6) & "01"
                cSql = "Select  Sum(IntINC) as IntBAL  from pAppIntCalulate  where ConID = '" & ConID & "' " _
                                & " And CalDate >= '" & cDate1 & "' And CalDate < '" & asRecal & "'"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    RecalIntBAL = IIf(IsDBNull(dt1.Rows(0).Item("IntBAL")), 0, dt1.Rows(0).Item("IntBAL"))
                    If Math.Round(RecalIntBAL, 2) < 0 Then RecalIntBAL = 0
                End If

            ElseIf asExtSeq = 8 Then  'pay this monthend  for previous monthend
                RecalDate = asRecal
                asExtDue = "EXTRA"
                cDate1 = Mid(asRecal, 1, 6) & "01"
                cSql = "Select  Sum(IntINC) as IntBAL  from pAppIntCalulate  where ConID = '" & ConID & "' " _
                          & " And CalDate >= '" & cDate1 & "' And CalDate < '" & asRecal & "'"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    RecalIntBAL = dt1.Rows(0).Item("IntBAL")
                    If Math.Round(RecalIntBAL, 2) < 0 Then RecalIntBAL = 0
                End If

            Else  ' case = 0

                If asRecal = PaidMonEnd Or Mid(asRecal, 7, 2) = "01" Then   '  case pay on monthend  or pay on 01
                    CalPrincAmt = ContPrincAmt
                    MEndFlag = "Y"
                    If PaidMonEnd = asRecal Then
                        cDate1 = GetYear(Mid(asRecal, 1, 4)) & "-" & Mid(asRecal, 5, 2) & "-" & Mid(asRecal, 7, 2)
                        RecalDate = DateAdd("d", 1, cDate1).ToString("yyyyMMdd", engDateFormat)
                        RecalType = "M"
                    Else
                        If Mid(asRecal, 7, 2) = "01" And asRecal < PaidMonEnd Then
                            RecalDate = asRecal
                            RecalType = "M"
                        Else
                            RecalDate = asRecal
                            RecalType = "S"
                        End If
                    End If
                    RecalIntBAL = 0
                Else
                    MEndFlag = "N"
                    RecalDate = asRecal
                    cDate1 = Mid(asRecal, 1, 6) & "01"
                    cSql = "Select  Sum(IntINC) as IntBAL  from pAppIntCalulate  where ConID = '" & ConID & "' " _
                                & " And CalDate >= '" & cDate1 & "' And CalDate < '" & asRecal & "'"
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        RecalIntBAL = dt1.Rows(0).Item("IntBAL")
                        If Math.Round(RecalIntBAL, 2) < 0 Then RecalIntBAL = 0
                    End If
                End If

            End If  '  check asextebd Code 

            If KeepRecalAmt = 888 Then RecalDate = asRecal  '--- Case Recal Pay Only Principle

        ElseIf asCallRecal = "ADJEXPIRE" Then

            cDate1 = GetYear(Mid(asRecal, 1, 4)) & "-" & Mid(asRecal, 5, 2) & "-" & Mid(asRecal, 7, 2)
            RecalDate = DateAdd("d", 1, cDate1).ToString("yyyyMMdd", engDateFormat)
            RecalIntBAL = 0
            cSql = "Select  *  from pAppIntCalulate  where ConID = '" & ConID & "' And  CalDate = '" & asRecal & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then CalPrincAmt = dt1.Rows(0).Item("PrincBAL")

        End If   'End Check asCallRecal

        If Mid(ConID, 1, 2) = "RP" Then
            cSql = "Select  Max(PayPno) as PNo  from pAppIntCalulate  where ConID = '" & ConID & "' " _
                     & " And CalDate <= '" & RecalDate & "' And MonEnd in ('M','R','X')  "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then PayNo = IIf(IsDBNull(dt1.Rows(0).Item("PNo")), 0, dt1.Rows(0).Item("PNo"))
        Else
            cSql = "Select  Max(PayPno) as PNo  from pAppIntCalulate  where ConID = '" & ConID & "' " _
                     & " And CalDate < '" & RecalDate & "' And MonEnd = 'M'  "    'And CalDate <= '" & RecalDate & "'
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then PayNo = IIf(IsDBNull(dt1.Rows(0).Item("PNo")), 0, dt1.Rows(0).Item("PNo"))
            If RecalType = "S" Then PayNo = PayNo + 1
        End If

        cSql = "Delete pAppIntCalulate_Hist where AppID = '" & AppNo & "' and AppSeq = " & CardSeq & " "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into  pAppIntCalulate_Hist  " &
                    "Select   '" & AppNo & "'," & CardSeq & ",* From pAppIntCalulate Where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete Tmp_IntCalulate where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into Tmp_IntCalulate  Select *  from pAppIntCalulate  where ConID = '" & ConID & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If (asCallRecal = "ADJUSTINT" Or asCallRecal = "ADJUSTINTPAY") And OldExpiry < EndDate Then  ' Case AdjustInt and Extend

            If asRecal < OldExpiry Then
                cDate1 = GetYear(Mid(RecalDate, 1, 4)) & "-" & Mid(RecalDate, 5, 2) & "-" & Mid(RecalDate, 7, 2)
            Else
                cDate1 = GetYear(Mid(OldExpiry, 1, 4)) & "-" & Mid(OldExpiry, 5, 2) & "-" & Mid(OldExpiry, 7, 2)
            End If
            TmpDate1 = DateAdd("d", -1, cDate1).ToString("yyyyMMdd", engDateFormat)

            cSql = "Select  * from pAppIntCalulate  where ConID = '" & ConID & "' And CalDate = '" & TmpDate1 & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                TmpAmount = dt1.Rows(0).Item("Principle")
                LastRow = dt1.Rows(0).Item("DayNo") + 1
                If asRecal < OldExpiry Then
                    DayINT = dt1.Rows(0).Item("IntINC")
                    RecalIntBAL = dt1.Rows(0).Item("IntBAL")
                Else
                    DayINT = dt1.Rows(0).Item("IntINC")
                    RecalIntBAL = dt1.Rows(0).Item("IntBAL") + DayINT
                    CalIntRate = ChkNumber(ChkNull(dt1.Rows(0).Item("PayAmtPlan"))) - RecalIntBAL
                    If CalIntRate < 0 Then CalIntRate = 0
                    If dt1.Rows(0).Item("Principle") = "0" Then
                        PlanPayment = dt1.Rows(0).Item("Principle") - CalIntRate
                    Else
                        PlanPayment = 0
                    End If
                End If
                If Math.Round(RecalIntBAL, 2) < 0 Then RecalIntBAL = 0
            End If

            If asExtSeq = 9 Then
                '---- OldExpiry is not MonthEnd
            End If

            cDate1 = Mid(TmpDate1, 1, 6) & MonthEndDate(TmpDate1)

            If cDate1 = OldExpiry Then ' OldExpiry is Monthend

                cSql = "Select  * from pAppInterestRate  where AppID = '" & AppNo & "' And '" & OldExpiry & "' >= FromDate   And  '" & OldExpiry & "' <= ToDate "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    PlanPayment = dt1.Rows(0).Item("PeriodAmt")
                    If dt1.Rows(0).Item("PeriodAmt") = 0 Then
                        CalIntRate = PlanPayment - RecalIntBAL
                    Else
                        CalIntRate = 0
                        PlanPayment = RecalIntBAL
                    End If
                End If
                cSql = "Update Tmp_IntCalulate Set  PrincBAL= Principle , PrincDEC = " & CalIntRate & ", " _
                        & " PayAmtPlan = " & PlanPayment & ", IntDEC = " & RecalIntBAL & "  " _
                        & " Where AppID = '" & AppNo & "'   And  CalDate = '" & OldExpiry & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            Else
                cSql = "Update Tmp_IntCalulate Set  MonEnd = '', IntINC = " & DayINT & ", IntBAL = " & RecalIntBAL & ",PrincBAL= " & TmpAmount & ", " _
                        & "Principle = " & TmpAmount & ", PrincDEC = 0, IntDEC = 0, PayAmtPlan = 0, PayPno = 0, DayCal = Null, PaidAmt = 0   " _
                        & " Where AppID = '" & AppNo & "'   And  CalDate = '" & OldExpiry & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

            If asRecal < OldExpiry Then
                TmpDate1 = RecalDate
            Else
                TmpDate1 = OldExpiry
            End If

            cSql = "Delete Tmp_IntCalulate Where AppID = '" & AppNo & "'   And  CalDate > '" & TmpDate1 & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into Tmp_IntCalulate(AppID, ConID, Penalty, DayNo, CalDate, MonEnd) " _
                 & "( select '" & AppNo & "','" & ConID & "', 0, " & LastRow & " + ROW_NUMBER() OVER(ORDER BY mEnDate) as rowN, " _
                 & " mEnDate, mType  FROM mCarlendarDate where mEnDate > '" & TmpDate1 & "' and mEnDate <= '" & EndDate & "' ) "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            If ChkDayPay <> "99" Then
                cSql = "Update Tmp_IntCalulate Set  MonEnd = '' Where AppID = '" & AppNo & "'   And  CalDate >= '" & TmpDate1 & "'"
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                cSql = "Update Tmp_IntCalulate Set  MonEnd = 'M'  Where AppID = '" & AppNo & "'   And CalDate >= '" & TmpDate1 & "'" &
                           " And substring(CalDate,7,2) = '" & ChkDayPay & "'  And isnull(MonEnd,'') <> 'X'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
        End If

        'StartDate = RecalDate
        TmpDate = Mid(RecalDate, 1, 4) & "-" & Mid(RecalDate, 5, 2) & "-" & Mid(RecalDate, 7, 2)

        cSql = "Select  *  from pAppIntCalulate  where ConID = '" & ConID & "' And  CalDate = '" & RecalDate & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If Not (asCallRecal = "PAYMENT" And asExtSeq = 3) Then
                If MEndFlag = "N" Then CalPrincAmt = dt1.Rows(0).Item("PrincBAL")
            End If
            RowNo = dt1.Rows(0).Item("DayNo") - 1
        End If

        If ProdCode = "03" And asCallRecal = "PAYMENT" And asExtSeq = 7 Then  ' Pre Recal HP
            CalPrincAmt = CalPrincAmt
        Else
            CalPrincAmt = CalPrincAmt + RecalAmt
        End If

        If asCallRecal = "ADJUSTINT" Or asCallRecal = "CHANGEINT" Or asCallRecal = "ADJUSTINTPAY" Then

            cSql = "Select * from pAppInterestRate  where AppID = '" & AppNo & "' And isnull(ToDate,'') >= '" & StartDate & "' Order by SeqNo "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dt1.Rows.Count - 1
                MaxDate = dt1.Rows(i).Item("ToDate")
                MinDate = dt1.Rows(i).Item("FromDate")
                If MinDate < StartDate Then MinDate = StartDate
                CalIntRate = dt1.Rows(i).Item("IntRate")
                pType = dt1.Rows(i).Item("PayType")
                PlanPayment = dt1.Rows(i).Item("PeriodAmt")

                cSql = "Update Tmp_IntCalulate Set  IntRate = " & CalIntRate & ", PType = '" & pType & "' " _
                       & "Where AppID = '" & AppNo & "' And CalDate >= '" & MinDate & "'  And CalDate <= '" & MaxDate & "' And CalDate >= '" & RecalDate & "'   "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                cSql = "Update Tmp_IntCalulate Set  PayAmtPlan = " & PlanPayment & "   Where AppID = '" & AppNo & "'  And MonEnd = 'M'   " _
                       & " And CalDate >= '" & RecalDate & "'  And CalDate >= '" & MinDate & "' And CalDate <= '" & MaxDate & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                If pType = "3" And Mid(ConID, 1, 2) = "RP" Then
                    cSql = "Update Tmp_IntCalulate Set  MonEnd = '', PayPNo = 0   Where AppID = '" & AppNo & "'  And MonEnd in ('M','X')   " _
                           & " And CalDate >= '" & RecalDate & "'  And CalDate >= '" & MinDate & "' And CalDate <= '" & MaxDate & "'  "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If

                '--- Update case RP  Paid on DueDate
                If pType = "4" And Mid(ConID, 1, 2) = "RP" Then
                    cSql = "Update Tmp_IntCalulate Set  MonEnd = '',PayPNo = 0   Where AppID = '" & AppNo & "'  And MonEnd = 'M'   " _
                           & " And CalDate >= '" & RecalDate & "'  And CalDate >= '" & MinDate & "' And CalDate <= '" & MaxDate & "'  "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    cSql = "Update Tmp_IntCalulate Set  MonEnd = 'M'   Where AppID = '" & AppNo & "'  And CalDate = '" & EndDate & "'  "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    asExtend = 99
                End If
            Next
        End If

        If asCallRecal = "PAYMENT" And asExtSeq = 6 Then

            cSql = "Select Max(counterref) As cRef from ppaymentmain where conid ='" & ConID & "' and paydate = '" & asRecal & "'  "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then TmpRef = IIf(IsDBNull(dt1.Rows(0).Item("cRef")), "", dt1.Rows(0).Item("cRef"))
            TmpDDate = Mid(asRecal, 1, 6) & MonthEndDate(asRecal)
            TmpDDate2 = GetYear(Val(Mid(TmpDDate, 1, 4))) & "-" & Mid(TmpDDate, 5, 2) & "-" & Mid(TmpDDate, 7, 2)
            RecalDate = DateAdd("d", 1, TmpDDate2).ToString("yyyyMMdd", engDateFormat)

            cSql = "Select IntLeft from pPaymentMPaid where counterref = '" & TmpRef & "'  And " _
                    & "pDate = (Select max(pDate) As pDate from pPaymentMPaid where counterref = '" & TmpRef & "') "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then RecalIntBAL = IIf(IsDBNull(dt1.Rows(0).Item("IntLeft")), 0, dt1.Rows(0).Item("IntLeft"))
            asExtend = asExtSeq
        End If

        If asCallRecal = "PAYMENT" Then
            cSql = "Update Tmp_IntCalulate Set  Principle =0 ,PrincBAL =0 ,PrincDEC =0, IntDEC =0 , IntBAL =0,  IntINC =0,  SumPrincInt =0  " _
                & " Where AppID = '" & AppNo & "'  And CalDate > '" & RecalDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        If ProdCode = "03" And asCallRecal = "PAYMENT" And asExtSeq = 7 Then  ' Pre Recal HP

            KeepRecalDate = RecalDate
            CalPrincAmt = ContPrincAmt - RecalAmt   'CalPrincAmt - RecalAmt
            cSql = "Update Tmp_IntCalulate Set  Principle =Principle - " & RecalAmt & " ,PrincBAL =PrincBAL - " & RecalAmt & "," _
                    & "PayAmtPlan = PayAmtPlan  + " & RecalAmt & ", PrincDEC = PayPrinc +" & RecalAmt & ",PaidDate = '" & RecalDate & "', " _
                    & "PaidAmt = PaidAmt  + " & RecalAmt & ", PayPrinc = PayPrinc +" & RecalAmt & ",IntDEC = PayInt, MonEnd = 'R'   " _
                    & "Where AppID = '" & AppNo & "'  And CalDate = '" & RecalDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Update Tmp_IntCalulate Set MonEnd = 'M'  " _
                           & "Where  ConID = '" & ConID & "' And CalDate >= '" & RecalDate & "' And MonEnd in ('X') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            TmpDDate = Mid(RecalDate, 1, 6) & MonthEndDate(RecalDate)
            If RecalDate = TmpDDate Then
                RecalIntBAL = 0
                TmpDDate2 = GetYear(Val(Mid(TmpDDate, 1, 4))) & "-" & Mid(TmpDDate, 5, 2) & "-" & Mid(TmpDDate, 7, 2)
                RecalDate = DateAdd("d", 1, TmpDDate2).ToString("yyyyMMdd", engDateFormat)
                StartDate = RecalDate
                cSql = "Update Tmp_IntCalulate Set  IntBAL = 0 Where AppID = '" & AppNo & "'  And CalDate = '" & RecalDate & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                cSql = "Select  *  from pAppIntCalulate  where ConID = '" & ConID & "' And  CalDate = '" & KeepRecalDate & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then PayNo = dt1.Rows(0).Item("PayPno") + 1
            Else
                PayNo = PayNo + 1
            End If
        End If

        If CalPrincAmt = 0 And asCallRecal = "ADJUSTINTPAY" Then
            cSql = "Select Principle  from pAppIntCalulate where  ConID='" & ConID & "'  And CalDate = '" & RecalDate & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then CalPrincAmt = IIf(IsDBNull(dt1.Rows(0).Item("Principle")), 0, dt1.Rows(0).Item("Principle"))
        End If

        ' Call Gen Daily Interest 
        GenDailyInterest(ConID, AppNo, RecalDate, EndDate, CalPrincAmt, LPeriod, StartDate, FsPayDate,
                                     asCallRecal, PayNo, RecalIntBAL, PendingInt, asExtend, asExtDue)
        '********* **********

        If asCallRecal = "PAYMENT" And asExtSeq = 7 Then  ' Pre Recal HP
            Dim FlagMonEnd As String = ""
            Dim MaxExpD As String = ""
            Dim TotalComp As Double = 0
            Dim LeftComp As Double = 0

            If KeepRecalDate <> RecalDate Then RecalDate = KeepRecalDate

            cSql = "Select Min(CalDate) as pDate  from Tmp_IntCalulate  where ConID='" & ConID & "' And  PrincBAL <= 0  "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then MaxExpD = IIf(IsDBNull(dt2.Rows(0).Item("pDate")), 0, dt2.Rows(0).Item("pDate"))

            cSql = "Delete Tmp_IntCalulate where ConID='" & ConID & "'  and CalDate >'" & MaxExpD & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Update Tmp_IntCalulate Set  IntINC = 0, PayAmtPlan =0 , IntBAL = 0  Where  ConID = '" & ConID & "' And CalDate = '" & MaxExpD & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            TmpDate1 = Mid(MaxExpD, 1, 6) & "01"
            cSql = "Select Sum(IntINC) as cInt  from Tmp_IntCalulate  where ConID='" & ConID & "'  And CalDate >=  '" & TmpDate1 & "'  "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then PendingInt = IIf(IsDBNull(dt2.Rows(0).Item("cInt")), 0, dt2.Rows(0).Item("cInt"))

            cSql = "Select Principle as cInt  from Tmp_IntCalulate  where ConID='" & ConID & "'  And CalDate =  '" & MaxExpD & "'  "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then TmpAmount = IIf(IsDBNull(dt2.Rows(0).Item("cInt")), 0, dt2.Rows(0).Item("cInt"))

            cSql = "Update Tmp_IntCalulate Set  IntDEC = " & PendingInt & ", PayAmtPlan = " & Math.Round(TmpAmount + PendingInt, 2) & " , " _
                    & " PrincBAL = 0  Where  ConID = '" & ConID & "' And CalDate = '" & MaxExpD & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Select Sum(PayAmtPlan) as cInt  from Tmp_IntCalulate  where ConID='" & ConID & "'   "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then PendingInt = IIf(IsDBNull(dt2.Rows(0).Item("cInt")), 0, dt2.Rows(0).Item("cInt"))
            TotalComp = PendingInt

            TmpDDate = Mid(RecalDate, 1, 6) & MonthEndDate(RecalDate)
            If RecalDate = TmpDDate Then
                FlagMonEnd = "Y"
                TmpDDate2 = GetYear(Val(Mid(TmpDDate, 1, 4))) & "-" & Mid(TmpDDate, 5, 2) & "-" & Mid(TmpDDate, 7, 2)
                TmpDate = DateAdd("d", 1, TmpDDate2).ToString("yyyyMMdd", engDateFormat)
            Else
                FlagMonEnd = "N"
                TmpDate = Mid(RecalDate, 1, 6) & "01"
            End If

            cSql = "Select Sum(IntINC) as cInt  from Tmp_IntCalulate  where ConID='" & ConID & "' And  CalDate >='" & TmpDate & "'  "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then DayINT = IIf(IsDBNull(dt2.Rows(0).Item("cInt")), 0, dt2.Rows(0).Item("cInt"))
            TmpAmount = Math.Round(CalPrincAmt + DayINT, 2)
            LeftComp = TmpAmount

            cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & TmpAmount & ", PlanCompound = " & TmpAmount & ",  " _
                    & "Penalty = " & PendingInt & "   Where  ConID = '" & ConID & "' And CalDate = '" & RecalDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "select * From Tmp_IntCalulate Where ConID='" & ConID & "'  And CalDate > '" & RecalDate & "' Order by CalDate "
            dt2 = GetExecuteDataTable1(cSql)
            For i = 0 To dt2.Rows.Count - 1
                TmpDate = IIf(IsDBNull(dt2.Rows(i).Item("CalDate")), "", dt2.Rows(i).Item("CalDate"))
                Spread = IIf(IsDBNull(dt2.Rows(i).Item("IntDEC")), 0, dt2.Rows(i).Item("IntDEC")) +
                                IIf(IsDBNull(dt2.Rows(i).Item("PrincDEC")), 0, dt2.Rows(i).Item("PrincDEC"))
                TmpAmount = Math.Round(TmpAmount - Spread, 2)

                cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & TmpAmount & ", PlanCompound = " & TmpAmount & "  " _
                        & "  Where  ConID = '" & ConID & "' And CalDate = '" & TmpDate & "' And CalDate <> '" & MaxExpD & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            Next

            If FlagMonEnd = "Y" Then
                cSql = "Update Tmp_IntCalulate Set  PrincDEC = 0,IntDEC = 0   Where  ConID = '" & ConID & "' And CalDate = '" & RecalDate & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

            cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & LeftComp & ", PlanCompound = " & LeftComp & ", Penalty = " & TotalComp & " ,  " _
                        & "SumPrincInt = 0  Where  ConID = '" & ConID & "' And CalDate =  '" & MaxExpD & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Delete pAppIntCalulate_Hist where AppID = '" & AppNo & "' and AppSeq = 777  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into  pAppIntCalulate_Hist  " &
                        "Select   '" & AppNo & "',777,* From Tmp_IntCalulate Where AppID = '" & AppNo & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Else

            cSql = "Delete pAppIntCalulate where AppID = '" & AppNo & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into pAppIntCalulate  Select  * From Tmp_IntCalulate Where AppID = '" & AppNo & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        End If

        If ProdCode = "02" And asCallRecal = "PAYMENT" And asExtSeq = 5 Then

            cSql = "select * From Tmp_IntCalulate Where ConID='" & ConID & "'  And CalDate = '" & RecalDate & "'  "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then TmpAmount = IIf(IsDBNull(dt2.Rows(0).Item("CompoundAmt")), 0, dt2.Rows(0).Item("CompoundAmt"))

            cSql = "select * From Tmp_IntCalulate Where ConID='" & ConID & "'  And CalDate > '" & RecalDate & "' Order by CalDate "
            dt2 = GetExecuteDataTable1(cSql)
            For i = 0 To dt2.Rows.Count - 1
                TmpDate = IIf(IsDBNull(dt2.Rows(i).Item("CalDate")), "", dt2.Rows(i).Item("CalDate"))
                Spread = IIf(IsDBNull(dt2.Rows(i).Item("PayAmtPlan")), 0, dt2.Rows(i).Item("PayAmtPlan"))
                cDate2 = IIf(IsDBNull(dt2.Rows(i).Item("MonEnd")), "", dt2.Rows(i).Item("MonEnd"))

                If Trim(cDate2) = "M" Then
                    TmpAmount = Math.Round(TmpAmount - Spread, 2)
                End If

                cSql = "Update Tmp_IntCalulate Set  CompoundAmt = " & TmpAmount & ", PlanCompound = " & TmpAmount & "  " _
                        & "  Where  ConID = '" & ConID & "' And CalDate = '" & TmpDate & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            Next
        End If

        cSql = "Delete Tmp_IntCalulate where ConID = '" & ConID & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub GenDailyAccrueRecal(ConID As String, asRecal As String, RecalAmt As Double, asCallRecal As String, asExtSeq As Integer)
        Dim as_SysDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        Dim k As Integer = 0
        Dim AppNo As String = ""
        Dim StartDate As String = ""
        Dim EndDate As String = ""
        Dim FsPayDate As String = ""
        Dim LoanAmt As Double = 0
        Dim LPeriod As Integer = 0
        Dim dDate1 As Date
        Dim cDate2 As String = ""
        Dim cDate1 As String = ""
        Dim RecalDate As String = ""
        Dim TmpDate As String = ""
        Dim TmpDate1 As String = ""
        Dim CalIntRate As Double = 0
        Dim MonthPay As String = ""
        Dim CalPrincAmt As Double = 0
        Dim PlanPayment As Double = 0
        Dim ChkDayPay As String = ""
        Dim pType As String = ""
        Dim MaxDate As String = ""
        Dim MinDate As String = ""
        Dim CardSeq As Integer = 0
        Dim CardDesc As String = ""
        Dim IntCode As String = ""
        Dim Spread As Double = 0
        Dim RowNo As Integer = 0
        Dim PayNo As Integer = 0
        Dim RecalIntBAL As Double = 0
        Dim PendingInt As Double = 0
        Dim asExtend As Integer = 0
        Dim asExtLast As String = ""
        Dim asExtDue As String = ""
        Dim LastExpire As String = ""
        Dim TmpVAL As Integer = 0
        Dim ExpiryDate As String = ""
        Dim SaveRecal As String = ""
        Dim asRecalKeep As String = asRecal
        Dim TmpRate As Double = 0
        Dim LeftCompound As Double = 0
        Dim LastPlanAmt As Double = 0
        Dim LastPaymentD As String = ""
        Dim ExtendDate As String = ""

        cSql = "Select  *  from pAppContract  where ConID = '" & ConID & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            AppNo = dt2.Rows(0).Item("AppID")
            LPeriod = dt2.Rows(0).Item("LoanMonth")
            CalPrincAmt = IIf(IsDBNull(dt2.Rows(0).Item("LoanBalance")), 0, dt2.Rows(0).Item("LoanBalance"))
            If CalPrincAmt = 0 Then CalPrincAmt = dt2.Rows(0).Item("LoanAmount")
            ChkDayPay = Format(dt2.Rows(0).Item("DayofPayment"), "00")
            dDate1 = CDate(dt2.Rows(0).Item("ExpiryDate"))
            ExpiryDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt2.Rows(0).Item("TermSheetCreDate"))
            EndDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt2.Rows(0).Item("FirstPayDate"))
            FsPayDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            SaveRecal = IIf(IsDBNull(dt2.Rows(0).Item("RecalDate")), asRecal, dt2.Rows(0).Item("RecalDate"))
            LeftCompound = IIf(IsDBNull(dt2.Rows(0).Item("InterestPending")), 0, dt2.Rows(0).Item("InterestPending"))
            dDate1 = CDate(dt2.Rows(0).Item("LastPayDate"))
            LastPaymentD = dDate1.ToString("yyyy-MM-dd", engDateFormat)
            dDate1 = CDate(dt2.Rows(0).Item("AppvDate"))
            ExtendDate = dDate1.ToString("yyyy-MM-dd", engDateFormat)
        End If

        If ExpiryDate <> EndDate Then
            cSql = "Select Max(SeqNo) as MSeq From pAppInterestRate  where AppID = '" & AppNo & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then PayNo = IIf(IsDBNull(dt2.Rows(0).Item("MSeq")), 1, dt2.Rows(0).Item("MSeq"))
            cSql = "Update pAppInterestRate Set ToDate = '" & EndDate & "' where AppID = '" & AppNo & "' And SeqNo = " & PayNo & " "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        If asCallRecal = "EXTEND" And asRecal <> SaveRecal Then
            asRecal = SaveRecal
        End If
        RecalDate = asRecal
        If Val(Mid(asRecal, 1, 4)) > 2500 Then RecalDate = Val(Mid(asRecal, 1, 4)) - 543 & Mid(asRecal, 5, 2) & Mid(asRecal, 7, 2)

        cDate1 = GetYear(Mid(RecalDate, 1, 4)) & "-" & Mid(RecalDate, 5, 2) & "-" & Mid(RecalDate, 7, 2)
        TmpDate = DateAdd("d", -1, cDate1).ToString("yyyyMMdd", engDateFormat)

        cSql = "Select  *  from pAppIntCalulate  where ConID = '" & ConID & "' And CalDate = '" & TmpDate & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then RecalIntBAL = dt1.Rows(0).Item("IntBAL")

        PendingInt = 0

        CardSeq = 1
        cSql = "Delete pAppIntCalulate_Hist where AppID = '" & AppNo & "' and AppSeq = 1 "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into  pAppIntCalulate_Hist  " &
                    "Select   '" & AppNo & "'," & CardSeq & ",* From pAppIntCalulate Where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete Tmp_IntCalulate where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into Tmp_IntCalulate  Select *  from pAppIntCalulate  where ConID = '" & ConID & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        StartDate = RecalDate

        Select Case asCallRecal

            Case "EXTEND"
                cSql = "Select  Max(CalDate) as Mdate  From  pAppIntCalulate  where ConID = '" & ConID & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then TmpDate = dt1.Rows(0).Item("Mdate")

                cSql = "Select  IntDEC  From  pAppIntCalulate  where ConID = '" & ConID & "' And CalDate = '" & TmpDate & "'  "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then LastPlanAmt = IIf(IsDBNull(dt1.Rows(0).Item("IntDEC")), 0, dt1.Rows(0).Item("IntDEC"))

                cSql = "Select  *  from pAppCardEvent  where ConID = '" & ConID & "' " _
                        & " And EventName in( 'EXTEND')  And  isnull(ExtendSeq,0) = '" & asExtSeq & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    asExtend = dt1.Rows(0).Item("ExtendPeriod")
                    LastExpire = IIf(IsDBNull(dt1.Rows(0).Item("ExpiryDate")), "", dt1.Rows(0).Item("ExpiryDate"))
                    asExtLast = IIf(IsDBNull(dt1.Rows(0).Item("LastPayDate")), "", dt1.Rows(0).Item("LastPayDate"))
                    asExtDue = IIf(IsDBNull(dt1.Rows(0).Item("EventSub")), "", dt1.Rows(0).Item("EventSub"))
                    FsPayDate = IIf(IsDBNull(dt1.Rows(0).Item("FirstPayDate")), "", dt1.Rows(0).Item("FirstPayDate"))
                End If

                cSql = "Update Tmp_IntCalulate Set Penalty = '" & asExtSeq & "'  Where AppID = '" & AppNo & "' And CalDate >= '" & asRecal & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                'cDate1 = GetYear(Mid(LastExpire, 1, 4)) & "-" & Mid(LastExpire, 5, 2) & "-" & Mid(LastExpire, 7, 2)
                'TmpDate = DateAdd("d", -1, cDate1).ToString("yyyyMMdd", engDateFormat)
                'cSql = "Update Tmp_IntCalulate Set IntBAL = 0  Where AppID = '" & AppNo & "' And CalDate = '" & TmpDate & "' "
                'cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                cSql = "Select  DayNo  from pAppIntCalulate  where ConID = '" & ConID & "' And CalDate = '" & LastExpire & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then RowNo = dt1.Rows(0).Item("DayNo")

                PendingInt = 0  'RecalIntBAL = 0 :

            Case "DRAWDOWN"

                cSql = "Select  *  from pAppIntCalulate  where ConID = '" & ConID & "' And  " _
                       & " CalDate = (Select Max(CalDate) as cDate From pAppIntCalulate  where ConID = '" & ConID & "'  And CalDate < '" & RecalDate & "') "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    CalPrincAmt = dt1.Rows(0).Item("PrincBAL")  'Principle
                    RowNo = dt1.Rows(0).Item("DayNo")
                End If
                CalPrincAmt = CalPrincAmt + RecalAmt

        End Select

        If asCallRecal = "EXTEND" Then
            StartDate = asRecalKeep

            cSql = "Select  *  from pAppIntCalulate  where ConID = '" & ConID & "' And CalDate = '" & LastExpire & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then TmpRate = dt1.Rows(0).Item("IntRate")

            cSql = "Select * from pAppInterestRate  where AppID = '" & AppNo & "' " _
                     & " And  '" & LastExpire & "' >=  FromDate   And  '" & LastExpire & "' <=  ToDate   "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then CalIntRate = dt1.Rows(0).Item("IntRate")

            If TmpRate <> CalIntRate Then
                PlanPayment = Math.Round(CalPrincAmt * (CalIntRate / 100) * (1 / 365), 8)
                cSql = "Update Tmp_IntCalulate Set  IntRate = " & CalIntRate & ", IntINC = " & PlanPayment & ", IntBAL = " & PlanPayment & "   " _
                        & "Where AppID = '" & AppNo & "' And CalDate = '" & LastExpire & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

            cSql = "Update Tmp_IntCalulate Set  IntDEC = 0, PrincDEC = 0 , PrincBAL = " & CalPrincAmt & ", Principle = " & CalPrincAmt & "    " _
                        & "Where AppID = '" & AppNo & "' And CalDate = '" & LastExpire & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Delete Tmp_IntCalulate where AppID = '" & AppNo & "' And  CalDate > '" & StartDate & "'   "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into Tmp_IntCalulate(AppID, ConID, Penalty, DayNo, CalDate, MonEnd) " _
                 & "( select '" & AppNo & "','" & ConID & "', 0, " & RowNo & " + ROW_NUMBER() OVER(ORDER BY mEnDate) as rowN, " _
                 & " mEnDate, mType  FROM mCarlendarDate where mEnDate > '" & StartDate & "' and mEnDate <= '" & EndDate & "' ) "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Else   '------ Not Extend

            cSql = "Delete Tmp_IntCalulate where AppID = '" & AppNo & "' And  CalDate >= '" & StartDate & "'   "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into Tmp_IntCalulate(AppID, ConID, Penalty, DayNo, CalDate, MonEnd) " _
                 & "( select '" & AppNo & "','" & ConID & "', 0, " & RowNo & " + ROW_NUMBER() OVER(ORDER BY mEnDate) as rowN, " _
                 & " mEnDate, mType  FROM mCarlendarDate where mEnDate >= '" & StartDate & "' and mEnDate <= '" & EndDate & "' ) "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        End If  '   End Check EXTEND

        If asCallRecal <> "EXTEND" Then
            cSql = "Update Tmp_IntCalulate Set  MonEnd = '' Where AppID = '" & AppNo & "'   And  CalDate < '" & FsPayDate & "' And  MonEnd = 'M' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            cSql = "Update Tmp_IntCalulate Set  MonEnd = '' Where AppID = '" & AppNo & "'  And  MonEnd = 'M'  " _
                   & " And  CalDate < '" & FsPayDate & "' And CalDate > '" & asRecal & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        If ChkDayPay <> "99" Then
            cSql = "Update Tmp_IntCalulate Set  MonEnd = '' Where AppID = '" & AppNo & "'   And  CalDate >= '" & StartDate & "'"
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            cSql = "Update Tmp_IntCalulate Set  MonEnd = 'M'  Where AppID = '" & AppNo & "'   And CalDate >= '" & StartDate & "'" &
                       " And substring(CalDate,7,2) = '" & ChkDayPay & "'  And isnull(MonEnd,'') <> 'X'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        cSql = "Select Max(DayNo) as MSeq From Tmp_IntCalulate where AppID = '" & AppNo & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then TmpVAL = dt1.Rows(0).Item("MSeq")

        cSql = "Update Tmp_IntCalulate Set   MonEnd = 'M'   Where AppID = '" & AppNo & "'   And  DayNo = " & TmpVAL & " "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If asCallRecal = "DRAWDOWN" Then
            cSql = "Update Tmp_IntCalulate Set PrincBAL = '" & CalPrincAmt & "',Principle = '" & CalPrincAmt & "'  Where AppID = '" & AppNo & "' And CalDate = '" & RecalDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        cSql = "Update Tmp_IntCalulate Set  PayAmtPlan = 0   Where AppID = '" & AppNo & "'  And  MonEnd = 'X'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Dim KeepDate As String = asRecal

        If asCallRecal = "EXTEND" Then
            cSql = "Select * from pAppInterestRate  where AppID = '" & AppNo & "' " _
                    & " And   '" & asRecal & "' <= ToDate  And  FromDate >=  '" & asRecal & "' Order by SeqNo "
        Else
            TmpDate = Mid(EndDate, 1, 6) & MonthEndDate(EndDate)   'EndDate 
            cSql = "Select * from pAppInterestRate  where AppID = '" & AppNo & "' " _
                    & " And isnull(ToDate,'') >= '" & StartDate & "' And isnull(ToDate,'') <= '" & TmpDate & "'  Order by SeqNo "  '
        End If
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt1.Rows.Count - 1

            MaxDate = dt1.Rows(i).Item("ToDate")
            MinDate = dt1.Rows(i).Item("FromDate")
            CalIntRate = dt1.Rows(i).Item("IntRate")
            pType = dt1.Rows(i).Item("PayType")
            PlanPayment = dt1.Rows(i).Item("PeriodAmt")

            If MinDate >= StartDate Then
                If MinDate < StartDate Then MinDate = StartDate
                cSql = "Update Tmp_IntCalulate Set  IntRate = " & CalIntRate & ", PType = '" & pType & "' " _
                       & "Where AppID = '" & AppNo & "' And CalDate >= '" & MinDate & "'  And CalDate <= '" & MaxDate & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                If i = 0 Then   'LastExpire = asRecal And KeepDate <= MinDate
                    cSql = "Update Tmp_IntCalulate Set  PayAmtPlan = " & PlanPayment & "   Where AppID = '" & AppNo & "'  And MonEnd = 'M'   " _
                           & " And CalDate > '" & StartDate & "' And CalDate <= '" & MaxDate & "'  "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                Else
                    cSql = "Update Tmp_IntCalulate Set  PayAmtPlan = " & PlanPayment & "   Where AppID = '" & AppNo & "'  And MonEnd = 'M'   " _
                           & " And CalDate >= '" & MinDate & "'  And CalDate <= '" & MaxDate & "'  "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If
            Else
                cSql = "Update Tmp_IntCalulate Set  IntRate = " & CalIntRate & ", PType = '" & pType & "' " _
                       & "Where AppID = '" & AppNo & "' And CalDate >= '" & StartDate & "'  And CalDate <= '" & MaxDate & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                cSql = "Update Tmp_IntCalulate Set  PayAmtPlan = " & PlanPayment & "   Where AppID = '" & AppNo & "'  And MonEnd = 'M'   " _
                       & " And CalDate >= '" & MinDate & "'  And CalDate >= '" & StartDate & "' And CalDate <= '" & MaxDate & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
            KeepDate = MaxDate
            '--- Update case RP  Paid on DueDate
            If pType = "4" And Mid(ConID, 1, 2) = "RP" And asCallRecal = "EXTEND" Then
                cSql = "Update Tmp_IntCalulate Set  MonEnd = ''   Where AppID = '" & AppNo & "'  And MonEnd = 'M'   " _
                       & " And CalDate >= '" & MinDate & "'  And CalDate >= '" & StartDate & "' And CalDate <= '" & MaxDate & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                cSql = "Update Tmp_IntCalulate Set  MonEnd = 'M'   Where AppID = '" & AppNo & "'  And CalDate = '" & EndDate & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

        Next

        If Mid(ConID, 1, 2) = "RP" And asCallRecal = "EXTEND" Then
            cSql = "Update Tmp_IntCalulate Set  IntRate = " & CalIntRate & ", PType = '" & pType & "'  Where AppID = '" & AppNo & "'   " _
                       & " And CalDate > '" & MaxDate & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        cSql = "Update c  Set c.MonEnd = x.MonEnd, c.PayAmtPlan = x.PayAmtPlan,c.PayPno = x.PayPno from Tmp_IntCalulate c inner join " &
                 "(select CalDate,MonEnd,PayAmtPlan,AppID,DayNo,PayPno from pAppIntCalulate where Monend = 'X'  " &
                 "group by CalDate, AppID, DayNo, MonEnd, PayAmtPlan,PayPno) x   On c.AppID = x.AppID And c.DayNo = x.DayNo"
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select  Max(PayPno) as PNo  from Tmp_IntCalulate  where ConID = '" & ConID & "' " &
                   "And MonEnd in ('M','X') And   CalDate <=  '" & asRecal & "' "  'isnull(PayPno,0) > 0 
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then PayNo = IIf(IsDBNull(dt1.Rows(0).Item("PNo")), 0, dt1.Rows(0).Item("PNo"))

        If asCallRecal = "ADJPAID" Then PayNo = PayNo + asExtSeq

        If asCallRecal = "EXTEND" Then

            cSql = "Select  Max(PayPno) as PNo  from Tmp_IntCalulate  where ConID = '" & ConID & "' " &
                   "And MonEnd in ('M','X') And   CalDate <=  '" & asRecal & "' "  'isnull(PayPno,0) > 0 
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then PayNo = IIf(IsDBNull(dt1.Rows(0).Item("PNo")), 0, dt1.Rows(0).Item("PNo"))

            cSql = "Update Tmp_IntCalulate Set   MonEnd = '', PayAmtPlan = 0   Where AppID = '" & AppNo & "' " _
                & " And CalDate > '" & LastExpire & "'   And CalDate < '" & FsPayDate & "' And MonEnd = 'M'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            StartDate = RecalDate

            If asExtDue = "UNPAID" Then
                cSql = "Update Tmp_IntCalulate Set  MonEnd = '' ,PayAmtPlan = 0, Principle = " & CalPrincAmt & ",  PrincBAL = " & CalPrincAmt & " , " _
                        & "IntDEC = 0, PrincDEC = 0  Where AppID = '" & AppNo & "' And CalDate = '" & LastExpire & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                TmpDate = Mid(asRecal, 1, 6) & "01"
                cSql = "Select Sum(IntINC) as IntC from pAppIntCalulate  where AppID = '" & AppNo & "' " _
                      & " And CalDate >= '" & TmpDate & "' And CalDate <  '" & LastExpire & "'  "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then RecalIntBAL = IIf(IsDBNull(dt1.Rows(0).Item("IntC")), 0, dt1.Rows(0).Item("IntC"))
                StartDate = asRecal
            Else
                cDate1 = GetYear(Mid(LastExpire, 1, 4)) & "-" & Mid(LastExpire, 5, 2) & "-" & Mid(LastExpire, 7, 2)
                TmpDate = DateAdd("d", -1, cDate1).ToString("yyyyMMdd", engDateFormat)
                RecalDate = LastExpire     'RecalDate = SaveRecal  
                StartDate = RecalDate
            End If

            cSql = "Update pAppContract Set TermSheetCreUser = '" & RecalDate & "'  Where AppID = '" & AppNo & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        End If

        ' Call Gen Daily Interest 
        GenDailyInterest(ConID, AppNo, RecalDate, EndDate, CalPrincAmt, LPeriod, StartDate, FsPayDate,
                                     asCallRecal, PayNo, RecalIntBAL, PendingInt, asExtend, asExtDue)

        If asCallRecal = "EXTEND" And asExtDue = "PAID" Then
            cSql = "Update Tmp_IntCalulate Set  MonEnd = 'M',  PayAmtPlan = " & LastPlanAmt & "  " _
                    & "Where AppID = '" & AppNo & "' And CalDate = '" & LastExpire & "'  "   'And MonEnd = 'X' 
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        cSql = "Delete pAppIntCalulate where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into pAppIntCalulate  Select  * From Tmp_IntCalulate Where AppID = '" & AppNo & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete Tmp_IntCalulate where ConID = '" & ConID & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If asCallRecal = "EXTEND" Then
            Dim CalAmount As Double = 0
            TmpDate = Mid(RecalDate, 1, 4) & "-" & Mid(RecalDate, 5, 2) & "-" & Mid(RecalDate, 7, 2)
            PayNo = DateDiff("d", TmpDate, ExtendDate)

            If PayNo > 30 Then
                TmpDate = Mid(LastPaymentD, 1, 4) & Mid(LastPaymentD, 6, 2) & Mid(LastPaymentD, 9, 2)

                cSql = "Select  Sum(IntINC) as AInt  from pAppIntCalulate  where ConID = '" & ConID & "' " _
                    & " And CalDate > '" & TmpDate & "'  And CalDate < '" & RecalDate & "'"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then CalAmount = dt1.Rows(0).Item("AInt")

                LastPaymentD = GetYear(Mid(LastPaymentD, 1, 4)) & Mid(LastPaymentD, 5, 6)
                cDate1 = DateAdd("d", 1, LastPaymentD).ToString("yyyyMMdd", engDateFormat)

                cSql = "Select  *  from pAppIntCalulate  where ConID = '" & ConID & "' And CalDate = '" & cDate1 & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then PlanPayment = Math.Round(dt1.Rows(0).Item("IntBAL"), 2)

                LeftCompound = CalAmount + PlanPayment

                cSql = "Select  *  from pAppContract  where ConID = '" & ConID & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then PlanPayment = Math.Round(dt1.Rows(0).Item("InterestPending"), 2)

                cSql = "Update pAppContract set  InterestPending = InterestPending +" & LeftCompound & ", " _
                        & " InterestPenalty = TopUpAmount   Where ConID = '" & ConID & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            End If

        End If

    End Sub

    Public Function FindFileName(ByVal cFile As String) As String
        Dim cDesName As String = cFile
        Do While True
            cDesName = Mid(cDesName, InStr(cDesName, " \ ") + 1)
            If InStr(cDesName, " \ ") = 0 Then Exit Do
        Loop
        Return cDesName
    End Function

    Public Function MaxPeriodDay(asPeriod As Integer, asType As String) As Integer
        Dim cVal As Integer = 0
        Dim cMod As Integer = 0
        Dim CDays As Integer = 0

        If asType = "YEAR" Then
            cVal = Int(asPeriod / 12)
            cMod = asPeriod Mod 12
            If cMod = 0 Then
                CDays = cVal * 365
            Else
                CDays = (cVal * 365) + 181
            End If
        Else
            cMod = asPeriod Mod 12
            If cMod = 2 Then
                CDays = "28"
            ElseIf cMod = 4 Or cMod = 6 Or cMod = 9 Or cMod = 11 Then
                CDays = 30
            Else
                CDays = 31
            End If
        End If

        MaxPeriodDay = CDays

    End Function

    Public Sub CalDelayContract(asDate As String, asConID As String)
        Dim RunDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        Dim dtC As New DataTable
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

        ' asDate = "20220810"

        cSql = "Delete TmpNoticeDoc Where RunDate  = '" & asDate & "' And ConID ='" & asConID & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If asConID = "ALL" Then
            cSql = "SELECT  *  From pAppContract  Where ConStatus in ('A','L') Order by ConID "
        Else
            cSql = "SELECT  *  From pAppContract  Where  ConID ='" & asConID & "'  "   ' ConID in ('M.001/2565','HP.001/2561') "
        End If
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt2.Rows.Count - 1

            SConID = dt2.Rows(i).Item("ConID")

            cSql = "Select * from  pPaymentMPaid where  ConID ='" & SConID & "' And  " _
                    & " PDate = (select Max(PDate) as PDate from pPaymentMPaid Where ConID = '" & SConID & "')  "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then
                LastPay = dtC.Rows(0).Item("PaidDate")
                LastPeriod = dtC.Rows(0).Item("PDate")
                OutLeft = dtC.Rows(0).Item("PricLeft")
                IntLeft = dtC.Rows(0).Item("IntLeft")
            End If

            If LastPeriod <> "" Then
                TmpDate = GetYear(Mid(LastPeriod, 1, 4)) & "-" & Mid(LastPeriod, 5, 2) & "-" & Mid(LastPeriod, 7, 2)
                NextDate = DateAdd("d", 1, TmpDate).ToString("yyyyMMdd", engDateFormat)

                TmpFrom = GetYear(Mid(LastPeriod, 1, 4)) & "-" & Mid(LastPeriod, 5, 2) & "-" & Mid(LastPeriod, 7, 2)
                TmpDate = GetYear(Mid(asDate, 1, 4)) & "-" & Mid(asDate, 5, 2) & "-" & Mid(asDate, 7, 2)
                SDelay = DateDiff("d", TmpFrom, TmpDate)
                SPeriod = DateDiff("m", TmpFrom, TmpDate)
                DFlag = "Y"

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
                    cSql = "SELECT Sum(PrincDEC) as PrincDEC, Sum(IntDEC) as IntDEC FROM  pAppIntCalulate  " _
                             & "where ConID='" & SConID & "'  And CalDate > '" & DelayDate & "' And CalDate < '" & asDate & "' And MonEnd = 'M'  "
                    dtC = modCommon.GetExecuteDataTable1(cSql)
                    If dtC.Rows.Count > 0 Then
                        SumOuts = IIf(IsDBNull(dtC.Rows(0).Item("PrincDEC")), 0, dtC.Rows(0).Item("PrincDEC")) + OutLeft
                        SumInts = IIf(IsDBNull(dtC.Rows(0).Item("IntDEC")), 0, dtC.Rows(0).Item("IntDEC")) + IntLeft
                    End If
                End If

                cSql = "insert into TmpNoticeDoc " _
                           & "(ConID, RunDate, OutsAmount, OutsInterest, LastPayDate, DelayDate, DelayPeriod, DelayDay) values ('" _
                           & SConID & "','" & asDate & "'," & SumOuts & "," & SumInts & ",'" & LastPay & "','" & DelayDate & "'," & SPeriod & "," & SDelay & ") "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

        Next

    End Sub

    Public Sub UpdateContractRate(RepDate As String)
        Dim SAppID As String = ""
        Dim dtC As New DataTable
        Dim Base As Double = 0
        Dim Spread As Double = 0
        Dim IntR As Double = 0
        Dim RType As String = ""

        cSql = "SELECT  *  From pAppContract  Where ConStatus in ('A','L') And isnull(ConID,'') <> ''  Order by ConID "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt2.Rows.Count - 1
            SAppID = dt2.Rows(i).Item("AppID")

            cSql = "Select BaseIntRate,Spread,IntRate,RateType  from pappinterestrate where AppID = '" & SAppID & "'  " _
                    & "And  '" & RepDate & "' >= FromDate And '" & RepDate & "' <= ToDate"
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then
                Base = IIf(IsDBNull(dtC.Rows(0).Item("BaseIntRate")), 0, dtC.Rows(0).Item("BaseIntRate"))
                Spread = IIf(IsDBNull(dtC.Rows(0).Item("Spread")), 0, dtC.Rows(0).Item("Spread"))
                IntR = IIf(IsDBNull(dtC.Rows(0).Item("IntRate")), 0, dtC.Rows(0).Item("IntRate"))
                RType = IIf(IsDBNull(dtC.Rows(0).Item("RateType")), "", dtC.Rows(0).Item("RateType"))
            End If
            cSql = "update  pAppContract  set  IntBaseRate=" & Base & ", IntSpread=" & Spread & ",InterestType = '" & RType & "', " _
                    & "CurIntRate=" & IntR & "  From pAppContract  where AppID = '" & SAppID & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Next

    End Sub

    Public Sub CalPastDue(asDate As String, asConID As String, asCall As String)
        Dim RunDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        Dim dtC As New DataTable
        Dim dtN As New DataTable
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
        Dim SAppID As String = ""
        Dim DFlag As String = ""
        Dim MaxPendDate As String = ""
        Dim CounterNo As String = ""
        Dim asFromDate As String = ""
        Dim DayIntINC As Double = 0
        Dim IntRate As Double = 0
        Dim LastMonEnd As String = ""
        Dim CurrPno As Integer = 0
        Dim PlanAmt As Double = 0
        Dim PayOuts As Double = 0
        Dim DateExpire As String = ""
        Dim dDate1 As Date

        cSql = "Delete Tmp_IntPendingBL Where CounterRef  = '" & asCall & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "SELECT  *  From pAppContract  Where  ConID ='" & asConID & "'  "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            SConID = dt2.Rows(0).Item("ConID")
            SAppID = dt2.Rows(0).Item("AppID")
            dDate1 = CDate(dt2.Rows(0).Item("ExpiryDate"))
            DateExpire = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If
        '-----  Process Pending Table
        cSql = "Delete Tmp_IntPendingBL Where ConID='" & SConID & "'   "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into Tmp_IntPendingBL " _
            & "Select * From pPaymentPending Where ConID='" & SConID & "' And (Round(IntBAL,2) > 0 Or Round(PrincBal,2) > 0) " _
            & " And  RecStatus Not in ('F','Z','A')  And PendRefer Not in ('PCONV0009')  Order by CalDate,PDate"
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "DELETE Tmp_IntPendingBL  Where ConID='" & SConID & "'  And RecStatus "

        cSql = "Update Tmp_IntPendingBL Set  CounterRef = '" & asCall & "',CalDate = '" & asDate & "'  Where ConID='" & SConID & "'   "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select Max(PDate) as pDate From  Tmp_IntPendingBL Where ConID='" & SConID & "'  "
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count > 0 Then MaxPendDate = IIf(IsDBNull(dtC.Rows(0).Item("pDate")), "", dtC.Rows(0).Item("pDate"))

        OutLeft = 0 : IntLeft = 0

        cSql = "Select Max(PayDate) as pDate From  pPaymentMain Where ConID='" & SConID & "'  "
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count > 0 Then LastPay = IIf(IsDBNull(dtC.Rows(0).Item("pDate")), "", dtC.Rows(0).Item("pDate"))

        If MaxPendDate <> "" Then   '   มี ดบ. ค้าง
            asFromDate = MaxPendDate
        Else
            If LastPay = "" Then  ' Never Paid
                DFlag = "F"
                cSql = "Select * From  pAppIntCalulate Where ConID='" & SConID & "'  And DayNo = 1 "
                dtC = modCommon.GetExecuteDataTable1(cSql)
                If dtC.Rows.Count > 0 Then asFromDate = IIf(IsDBNull(dtC.Rows(0).Item("CalDate")), "", dtC.Rows(0).Item("CalDate"))

            Else
                cSql = "Select CounterRef From  pPaymentMain Where ConID='" & SConID & "'  And PayDate='" & LastPay & "' "
                dtC = modCommon.GetExecuteDataTable1(cSql)
                If dtC.Rows.Count > 0 Then CounterNo = IIf(IsDBNull(dtC.Rows(0).Item("CounterRef")), "", dtC.Rows(0).Item("CounterRef"))

                cSql = "Select Max(PDate) as pDate From  pPaymentMPaid Where ConID='" & SConID & "' And CounterRef = '" & CounterNo & "'  "
                dtC = modCommon.GetExecuteDataTable1(cSql)
                If dtC.Rows.Count > 0 Then LastPeriod = IIf(IsDBNull(dtC.Rows(0).Item("pDate")), "", dtC.Rows(0).Item("pDate"))

                asFromDate = LastPeriod

            End If

        End If

        If Trim(asFromDate) = "" Then Exit Sub

        If DFlag = "F" Then   ' Never Paid
            NextDate = asFromDate
        Else
            LastMonEnd = Mid(LastPay, 1, 6) & MonthEndDate(LastPay)
            If LastPay = LastMonEnd Then
                cSql = "Select * From  pAppIntCalulate Where ConID='" & SConID & "' And  CalDate = '" & LastPay & "'  "
                dtC = modCommon.GetExecuteDataTable1(cSql)
                If dtC.Rows.Count > 0 Then DelayDate = IIf(IsDBNull(dtC.Rows(0).Item("PayFlag")), "", dtC.Rows(0).Item("PayFlag"))
            End If
            If DelayDate = "F" Then
                TmpDate = GetYear(Mid(asFromDate, 1, 4)) & "-" & Mid(asFromDate, 5, 2) & "-" & Mid(asFromDate, 7, 2)
                NextDate = DateAdd("d", 1, TmpDate).ToString("yyyyMMdd", engDateFormat)
            Else
                TmpDate = GetYear(Mid(asFromDate, 1, 4)) & "-" & Mid(asFromDate, 5, 2) & "-" & Mid(asFromDate, 7, 2)
                NextDate = LastPay   'DateAdd("d", -1, TmpDate).ToString("yyyyMMdd", engDateFormat)
            End If
            asFromDate = DateAdd("d", 1, TmpDate).ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select * From  pAppIntCalulate Where ConID='" & SConID & "' And  CalDate = '" & NextDate & "'  "
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count > 0 Then
            DayIntINC = IIf(IsDBNull(dtC.Rows(0).Item("IntINC")), 0, dtC.Rows(0).Item("IntINC"))
            PayOuts = Math.Round(IIf(IsDBNull(dtC.Rows(0).Item("Principle")), 0, dtC.Rows(0).Item("Principle")), 2)
        End If

        cSql = "Select * From  pAppIntCalulate Where ConID='" & SConID & "'   And MonEnd = 'M'   " _
                & "And CalDate >= '" & asFromDate & "' And CalDate <= '" & asDate & "' And PayPNo > 0  Order by CalDate"
        dtN = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dtN.Rows.Count - 1
            LastMonEnd = IIf(IsDBNull(dtN.Rows(i).Item("CalDate")), "", dtN.Rows(i).Item("CalDate"))
            CurrPno = IIf(IsDBNull(dtN.Rows(i).Item("PayPno")), 0, dtN.Rows(i).Item("PayPno"))
            IntRate = IIf(IsDBNull(dtN.Rows(i).Item("IntRate")), 0, dtN.Rows(i).Item("IntRate"))
            PlanAmt = IIf(IsDBNull(dtN.Rows(i).Item("PayAmtPlan")), 0, dtN.Rows(i).Item("PayAmtPlan"))

            If i = 0 Then TmpDate = asFromDate Else TmpDate = Mid(LastMonEnd, 1, 6) & "01"

            If LastMonEnd > asDate Then
                ' exit loop
            Else
                If LastMonEnd = DateExpire Then
                    GenPendBILL(SConID, LastMonEnd, TmpDate, SAppID, "F", asDate, "F", asCall, "E", i,
                                                DayIntINC, PayOuts, IntRate, PlanAmt, CurrPno, LastMonEnd, LastPeriod, LastPay)
                Else
                    GenPendBILL(SConID, LastMonEnd, TmpDate, SAppID, "F", asDate, "F", asCall, "F", i,
                                                DayIntINC, PayOuts, IntRate, PlanAmt, CurrPno, LastMonEnd, LastPeriod, LastPay)
                End If
            End If

        Next

        If asCall = "GENBILL" Then
            cSql = "Delete pPaymentBILL where ConId = '" & SConID & "' And BLType = '" & asCall & "' And CalDate = '" & asDate & "'  "
        Else
            cSql = "Delete pPaymentBILL where ConId = '" & SConID & "' And BLType = '" & asCall & "' And CalDate <= '" & asDate & "'  "
        End If
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert Into  pPaymentBILL " _
                & "Select  '" & asCall & "',CalDate, ConID, PDate, FromDate, PNo, PrincBal, IntBal, Principle, IntRate, CalDay, PlanPayment, " _
                & "DayIntINC, PendRefer From Tmp_IntPendingBL where ConId = '" & SConID & "' And CounterRef = '" & asCall & "' order by pdate "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If asFromDate <> "" Then
            TmpDate = GetYear(Mid(asFromDate, 1, 4)) & "-" & Mid(asFromDate, 5, 2) & "-" & Mid(asFromDate, 7, 2)
            NextDate = DateAdd("d", 1, TmpDate).ToString("yyyyMMdd", engDateFormat)

            TmpFrom = GetYear(Mid(asFromDate, 1, 4)) & "-" & Mid(asFromDate, 5, 2) & "-" & Mid(asFromDate, 7, 2)
            TmpDate = GetYear(Mid(asDate, 1, 4)) & "-" & Mid(asDate, 5, 2) & "-" & Mid(asDate, 7, 2)
            SDelay = DateDiff("d", TmpFrom, TmpDate)
            SPeriod = DateDiff("m", TmpFrom, TmpDate)
        End If

    End Sub

    Public Sub CalPastDueHPRP(DatePay As String, asConID As String, asCall As String)
        Dim k As Integer = 0
        Dim FromDate As String = ""
        Dim DatePayFrom As String = ""
        Dim CurrDate As String = ""
        Dim CurrPno As Integer = 0
        Dim CurrIntRate As Double = 0
        Dim PlanPrinc As Double = 0
        Dim PlanInt As Double = 0
        Dim PlanAmt As Double = 0
        Dim PrincBal As Double = 0
        Dim DayIntINC As Double = 0
        Dim DayNo As Integer = 0
        Dim PenRefer As String = ""
        Dim PayPrinc As Double = 0
        Dim PayInt As Double = 0

        cSql = "Select Min(CalDate) as CalDate From  pAppIntCalulate Where ConID='" & asConID & "' And MonEnd = 'M' " _
                & "And isnull(PayFlag,'') <> 'F'  And isnull(PayPno,0) > 0  "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then DatePayFrom = IIf(IsDBNull(dt2.Rows(k).Item("CalDate")), "", dt2.Rows(k).Item("CalDate"))
        If DatePayFrom = "" Then
            cSql = "Select  CalDate From  pAppIntCalulate Where ConID='" & asConID & "' And  DayNo =1  "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then DatePayFrom = IIf(IsDBNull(dt2.Rows(k).Item("CalDate")), "", dt2.Rows(k).Item("CalDate"))
        End If

        cSql = "Select * From  pAppIntCalulate Where ConID='" & asConID & "' And MonEnd = 'M' " _
                 & "  And  CalDate  >= '" & DatePayFrom & "'  And  CalDate  <= '" & DatePay & "'  Order by DayNo "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        For k = 0 To dt2.Rows.Count - 1

            CurrPno = IIf(IsDBNull(dt2.Rows(k).Item("PayPno")), 0, dt2.Rows(k).Item("PayPno"))
            CurrIntRate = IIf(IsDBNull(dt2.Rows(k).Item("IntRate")), 0, dt2.Rows(k).Item("IntRate"))
            CurrDate = IIf(IsDBNull(dt2.Rows(k).Item("CalDate")), "", dt2.Rows(k).Item("CalDate"))
            DayNo = IIf(IsDBNull(dt2.Rows(k).Item("DayCal")), 0, dt2.Rows(k).Item("DayCal"))
            If DayNo = 0 Then DayNo = MonthEndDate(CurrDate)
            If CurrPno = 1 Then
                FromDate = DatePayFrom
            Else
                FromDate = Mid(CurrDate, 1, 6) & "01"
            End If
            PlanPrinc = IIf(IsDBNull(dt2.Rows(k).Item("PrincDEC")), 0, dt2.Rows(k).Item("PrincDEC"))
            PlanInt = IIf(IsDBNull(dt2.Rows(k).Item("IntDEC")), 0, dt2.Rows(k).Item("IntDEC"))
            PlanAmt = IIf(IsDBNull(dt2.Rows(k).Item("PayAmtPlan")), 0, dt2.Rows(k).Item("PayAmtPlan"))
            PrincBal = Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("Principle")), 0, dt2.Rows(k).Item("Principle")), 2)
            DayIntINC = IIf(IsDBNull(dt2.Rows(k).Item("IntINC")), 0, dt2.Rows(k).Item("IntINC"))
            PayPrinc = IIf(IsDBNull(dt2.Rows(k).Item("PayPrinc")), 0, dt2.Rows(k).Item("PayPrinc"))
            PayInt = IIf(IsDBNull(dt2.Rows(k).Item("PayInt")), 0, dt2.Rows(k).Item("PayInt"))

            'PlanPrinc = Math.Round(PlanPrinc - PayPrinc, 2)
            'PlanInt = Math.Round(PlanInt - PayInt, 2)
            PlanAmt = Math.Round(PlanAmt - (PayPrinc + PayInt), 2)

            If k = 0 Then
                cSql = "Delete pPaymentBILL where ConId = '" & asConID & "' And BLType = '" & asCall & "' And CalDate = '" & DatePay & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

            PenRefer = "T" & Mid(DatePay, 1, 6) & Format(k, "00")
            cSql = "Insert Into  pPaymentBILL (BLType, CalDate, ConID, PDate, FromDate, PNo, PrincBal, IntBal, Principle, " _
                    & "IntRate, CalDay, PlanPayment, DayIntINC, CounterRef)  values ('" & asCall & "','" & DatePay & "','" _
                    & asConID & "','" & CurrDate & "','" & FromDate & "'," & CurrPno & "," & PlanPrinc & ", " & PlanInt & "," _
                    & PrincBal & "," & CurrIntRate & "," & DayNo & ", " & PlanAmt & "," & DayIntINC & ",'" & PenRefer & "') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Next

    End Sub

End Module
