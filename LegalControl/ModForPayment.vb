Module ModForPayment

    Public Sub GenContractCollat(DateSelect As String, SelectID As String)
        Dim dtV As New DataTable
        Dim k As Integer = 0
        Dim TmpDate As String = ""
        Dim SAppID As String = ""
        Dim SConID As String = ""
        Dim CollValue As Double = 0
        Dim CollType As String = ""
        Dim CollNo As String = ""
        Dim AssessDate As String = ""
        Dim PrincPay As Double = 0
        Dim INTPay As Double = 0
        Dim FFlag As String = ""
        Dim Stage As String = ""
        Dim dtC As New DataTable
        Dim TmpFrom As String = ""
        Dim StartDate As String = ""
        Dim dDate1 As Date
        Dim SubStatus As String = ""
        Dim ConStatus As String = ""
        Dim HavetoGen As String = ""
        Dim TmpLast As String = ""
        Dim CollREF As String = ""
        Dim SType As String = ""
        Dim DrawType As String = ""
        Dim eKYC As String = ""
        Dim TmpComPrice As Double = 0
        Dim TmpComDate As String = ""
        Dim ProdSelect As String = ""
        Dim PeriodDate As String = ""
        Dim AppvDate As String = ""

        PeriodDate = DateSelect

        cSql = "Select *  From pAppContract  Where ConId = '" & SelectID & "'   "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            SAppID = IIf(IsDBNull(dt1.Rows(0).Item("AppID")), "", dt1.Rows(0).Item("AppID"))
            '---- Gen data for Collateral
            CollValue = 0
            cSql = "Select  a.CollNo as CollNo, a.CollReferNo as CollRef , a.CollType as CollType, b.CollAppvAmt, " _
                & "CollAppvDate as AssessDate, CombinedFlag as Combine, b.CollAppvAmt as AssessAmt, " _
                & "b.UpdateDate as UpdateDate FROM View_AppCollateral a Left Outer Join  " _
                & "View_Collateral b on a.CollNo = b.CollNo Where AppID = '" & SAppID & "' And LoanAmt > 0  Order by a.CollReferNo, CollNo  "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            If dtV.Rows.Count > 0 Then
                FFlag = IIf(IsDBNull(dtV.Rows(0).Item("Combine")), "", dtV.Rows(0).Item("Combine"))
                If FFlag = "Y" Then  '   Case Combine Amount
                    CollValue = IIf(IsDBNull(dtV.Rows(0).Item("AssessAmt")), 0, dtV.Rows(0).Item("AssessAmt"))
                End If
                If IsDBNull(dtV.Rows(0).Item("AssessDate")) And IsDBNull(dtV.Rows(0).Item("AssessDate")) Then
                    AssessDate = Mid(AppvDate, 1, 4) & Mid(AppvDate, 6, 2) & Mid(AppvDate, 9, 2)
                Else
                    If IsDBNull(dtV.Rows(0).Item("AssessDate")) Then
                        dDate1 = CDate(ChkNull(dtV.Rows(0).Item("UpdateDate")))
                        AssessDate = dDate1.ToString("yyyyMMdd", engDateFormat)
                    Else
                        dDate1 = CDate(ChkNull(dtV.Rows(0).Item("AssessDate")))
                        AssessDate = dDate1.ToString("yyyyMMdd", engDateFormat)
                    End If
                End If
            End If
            If FFlag <> "Y" Then  '--- Not Combine Assessment
                cSql = "Select Sum(CollAppvAmt) as AssessAmt from pAppCollateral  Where  AppID = '" & SAppID & "' And LoanAmt > 0 "
                dtV = modCommon.GetExecuteDataTable1(cSql)
                If dtV.Rows.Count > 0 Then CollValue = IIf(IsDBNull(dtV.Rows(0).Item("AssessAmt")), 0, dtV.Rows(0).Item("AssessAmt"))
            End If

            Dim CollRoad As String = ""
            Dim CollTumbol As String = ""
            Dim CollAumphur As String = ""
            Dim CollProvince As String = ""
            Dim CollArea As Double = 0
            Dim CollDetail As String = ""
            Dim CollAreaPrn As String = ""
            Dim CollPage As String = ""
            Dim LandValue As Double = 0
            Dim LandBalance As Double = 0

            Dim CondoRoad As String = ""
            Dim CondoTumbol As String = ""
            Dim CondoAumphur As String = ""
            Dim CondoProvince As String = ""
            Dim CondoArea As Double = 0
            Dim CondoDetail As String = ""
            Dim CondoValue As Double = 0
            Dim CondoBalance As Double = 0
            Dim TmpData As String = ""

            CollRoad = "" : CollTumbol = "" : CollAumphur = "" : CollProvince = "" : CollDetail = "" : CollArea = 0 : CollAreaPrn = 0
            CondoRoad = "" : CondoTumbol = "" : CondoAumphur = "" : CondoProvince = "" : CondoDetail = "" : CondoArea = 0

            cSql = "Select  Distinct(Road) as Road FROM View_AppCollateral  " _
                    & "Where AppID = '" & SAppID & "' And LoanAmt > 0  And CollType = 'L'  "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dtV.Rows.Count - 1
                TmpData = IIf(IsDBNull(dtV.Rows(i).Item("Road")), "", dtV.Rows(i).Item("Road"))
                If TmpData <> "" Then CollRoad = CollRoad + " " + Trim(TmpData)
            Next
            cSql = "Select distinct(TambolName) as Tambol  FROM View_AppCollateral  " _
                    & "Where AppID = '" & SAppID & "' And LoanAmt > 0   And CollType = 'L'  "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dtV.Rows.Count - 1
                TmpData = IIf(IsDBNull(dtV.Rows(i).Item("Tambol")), "", dtV.Rows(i).Item("Tambol"))
                If TmpData <> "" Then CollTumbol = CollTumbol + " " + Trim(TmpData)
            Next
            cSql = "Select distinct(AumphurName) as Aumphur FROM View_AppCollateral  " _
                 & "Where AppID = '" & SAppID & "' And LoanAmt > 0 And CollType = 'L'   "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dtV.Rows.Count - 1
                TmpData = IIf(IsDBNull(dtV.Rows(i).Item("Aumphur")), "", dtV.Rows(i).Item("Aumphur"))
                If TmpData <> "" Then CollAumphur = CollAumphur + " " + Trim(TmpData)
            Next
            cSql = "Select distinct(ProvinceName) as Province   FROM View_AppCollateral  " _
                    & "Where AppID = '" & SAppID & "' And LoanAmt > 0  And CollType = 'L'  "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dtV.Rows.Count - 1
                TmpData = IIf(IsDBNull(dtV.Rows(i).Item("Province")), "", dtV.Rows(i).Item("Province"))
                If TmpData <> "" Then CollProvince = CollProvince + " " + Trim(TmpData)
            Next

            cSql = "Select  Distinct(Road) as Road FROM View_AppCollateral  " _
                    & "Where AppID = '" & SAppID & "' And LoanAmt > 0  And CollType = 'C'  "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dtV.Rows.Count - 1
                TmpData = IIf(IsDBNull(dtV.Rows(i).Item("Road")), "", dtV.Rows(i).Item("Road"))
                If TmpData <> "" Then CondoRoad = CondoRoad + " " + Trim(TmpData)
            Next
            cSql = "Select distinct(TambolName) as Tambol  FROM View_AppCollateral  " _
                    & "Where AppID = '" & SAppID & "' And LoanAmt > 0   And CollType = 'C'  "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dtV.Rows.Count - 1
                TmpData = IIf(IsDBNull(dtV.Rows(i).Item("Tambol")), "", dtV.Rows(i).Item("Tambol"))
                If TmpData <> "" Then CondoTumbol = CondoTumbol + " " + Trim(TmpData)
            Next
            cSql = "Select distinct(AumphurName) as Aumphur FROM View_AppCollateral  " _
                 & "Where AppID = '" & SAppID & "' And LoanAmt > 0 And CollType = 'C'   "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dtV.Rows.Count - 1
                TmpData = IIf(IsDBNull(dtV.Rows(i).Item("Aumphur")), "", dtV.Rows(i).Item("Aumphur"))
                If TmpData <> "" Then CondoAumphur = CondoAumphur + " " + Trim(TmpData)
            Next
            cSql = "Select distinct(ProvinceName) as Province   FROM View_AppCollateral  " _
                    & "Where AppID = '" & SAppID & "' And LoanAmt > 0  And CollType = 'C'  "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dtV.Rows.Count - 1
                TmpData = IIf(IsDBNull(dtV.Rows(i).Item("Province")), "", dtV.Rows(i).Item("Province"))
                If TmpData <> "" Then CondoProvince = CondoProvince + " " + Trim(TmpData)
            Next

            cSql = "Select * FROM View_AppCollateral " _
                    & "Where AppID = '" & SAppID & "' And LoanAmt > 0  Order by CollType Desc , CollNo  "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            For n = 0 To dtV.Rows.Count - 1
                CollPage = ""
                If dtV.Rows(n).Item("CollType") = "C" Then
                    If n = 0 Then
                        CondoDetail = IIf(IsDBNull(dtV.Rows(n).Item("CondoName")), "", dtV.Rows(n).Item("CondoName")) + " " +
                                                IIf(IsDBNull(dtV.Rows(n).Item("BuildNo")), "", dtV.Rows(n).Item("BuildNo")) + " " +
                                                IIf(IsDBNull(dtV.Rows(n).Item("RoomNo")), "", dtV.Rows(n).Item("RoomNo"))
                        CondoArea = IIf(IsDBNull(dtV.Rows(n).Item("Area")), 0, dtV.Rows(n).Item("Area"))
                    Else
                        CondoDetail = CollDetail + "," + IIf(IsDBNull(dtV.Rows(n).Item("RoomNo")), "", dtV.Rows(n).Item("RoomNo"))
                        CondoArea = CollArea + IIf(IsDBNull(dtV.Rows(n).Item("Area")), 0, dtV.Rows(n).Item("Area"))
                    End If

                Else '---- Land
                    CollPage = IIf(IsDBNull(dtV.Rows(n).Item("SurveyPage")), "", dtV.Rows(n).Item("SurveyPage"))
                    If n = 0 Then
                        CollDetail = "โฉนดเลขที่ " + IIf(IsDBNull(dtV.Rows(n).Item("DeedNo")), "", dtV.Rows(n).Item("DeedNo"))
                        If Trim(CollPage) <> "" Then CollDetail = CollDetail + " หน้าสำรวจ " + Trim(CollPage)
                        CollArea = IIf(IsDBNull(dtV.Rows(n).Item("TotalWah")), 0, dtV.Rows(n).Item("TotalWah"))
                    Else
                        CollDetail = CollDetail + "," + IIf(IsDBNull(dtV.Rows(n).Item("DeedNo")), "", dtV.Rows(n).Item("DeedNo"))
                        If Trim(CollPage) <> "" Then CollDetail = CollDetail + " หน้าสำรวจ " + Trim(CollPage)
                        CollArea = CollArea + IIf(IsDBNull(dtV.Rows(n).Item("TotalWah")), 0, dtV.Rows(n).Item("TotalWah"))
                    End If
                End If
            Next

            If Len(CollDetail) > 2000 Then CollDetail = Mid(CollDetail, 1, 2000)
            If Len(CondoDetail) > 2000 Then CondoDetail = Mid(CondoDetail, 1, 2000)

            LandValue = 0 : LandBalance = 0 : CondoValue = 0 : CondoBalance = 0

            cSql = "Select Sum(CollAppvAmt) as AssessAmt,Sum(CollBalance) as AssessBAL from View_AppCollateral  " _
                    & "Where AppID = '" & SAppID & "' And LoanAmt > 0  And CollType = 'C'  "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            If dtV.Rows.Count > 0 Then
                CondoValue = IIf(IsDBNull(dtV.Rows(0).Item("AssessAmt")), 0, dtV.Rows(0).Item("AssessAmt"))
                CondoBalance = IIf(IsDBNull(dtV.Rows(0).Item("AssessBAL")), 0, dtV.Rows(0).Item("AssessBAL"))
            End If

            cSql = "Select Sum(CollAppvAmt) as AssessAmt,Sum(CollBalance) as AssessBAL from View_AppCollateral  " _
                    & "Where AppID = '" & SAppID & "' And LoanAmt > 0  And CollType = 'L'  "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            If dtV.Rows.Count > 0 Then
                LandValue = IIf(IsDBNull(dtV.Rows(0).Item("AssessAmt")), 0, dtV.Rows(0).Item("AssessAmt"))
                LandBalance = IIf(IsDBNull(dtV.Rows(0).Item("AssessBAL")), 0, dtV.Rows(0).Item("AssessBAL"))
            End If

            Dim TmpRai As Integer = 0
            Dim TmpNgan As Integer = 0
            Dim TmpArea As Double = 0
            Dim TmpCal As Double = 0

            TmpCal = CollArea / 400
            TmpRai = Int(TmpCal)
            TmpArea = CollArea - (TmpRai * 400)

            TmpCal = TmpArea / 100
            TmpNgan = Int(TmpCal)
            TmpArea = TmpArea - (TmpNgan * 100)
            CollAreaPrn = Format(TmpRai, "#0") + "-" + Format(TmpNgan, "#0") + "-" + Format(TmpArea, "#0.00") + " ไร่"

            cSql = "Delete pAppOutCollat Where ConID = '" & SelectID & "' And MonYear =  '" & PeriodDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into pAppOutCollat (MonYear, ConID, LandDetail, LandRoad, LandTumbol, LandAumphur, LandProvince, 
                         LandAreaPrn, LandArea, LandCommittee, LandBalance, CondoDetail, CondoRoad, CondoTumbol, 
                         CondoAumphur, CondoProvince, CondoArea, CondoCommittee, CondoBalance) " _
                    & "values ('" & PeriodDate & "' ,'" & SelectID & "','" & CollDetail & "','" & CollRoad & "','" & CollTumbol & "','" & CollAumphur & "'," _
                    & "'" & CollProvince & "','" & CollAreaPrn & "'," & CollArea & "," & LandValue & "," & LandBalance & ",'" & CondoDetail & "'," _
                    & "'" & CondoRoad & "','" & CondoTumbol & "','" & CondoAumphur & "','" & CondoProvince & "'," & CondoArea & "," & CondoValue & "," & CondoBalance & ") "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        End If

    End Sub

    Public Sub GenPendingAccrued(SelectID As String, asCalDate As String, CounterRef As String)
        Dim PayOuts As Double = 0
        Dim PayInts As Double = 0
        Dim PayPen As Double = 0
        Dim PayPeriod As Double = 0
        Dim k As Integer = 0
        Dim i As Integer = 0
        Dim CalPayOuts As Double = 0
        Dim CalPayInts As Double = 0
        Dim CalPayPen As Double = 0
        Dim MaxPeriod As Integer = 0
        Dim DatePayFrom As String = ""
        Dim dDate1 As Date
        Dim CurrDate As String = ""
        Dim CurrPno As Integer = 0
        Dim CurrIntRate As Double = 0
        Dim PlanPrinc As Double = 0
        Dim PlanInt As Double = 0
        Dim PlanAmt As Double = 0
        Dim PrincBal As Double = 0
        Dim TmpDate As String = ""
        Dim DayIntINC As Double = 0
        Dim PenRefer As String = ""
        Dim TmpDate2 As String = ""
        Dim TmpVal2 As String = ""
        Dim Principle As Double = 0
        Dim FirstDrawDate As String = ""
        Dim DateExpire As String = ""
        Dim DateStart As String = ""
        Dim LastCALDate As String = ""
        Dim DateLastPay As String = ""
        Dim TmpDD As String = ""
        Dim TmpDD1 As String = ""
        Dim LastPurpose As String = ""
        Dim RecStat As String = ""

        If trim(SelectID) = "" Then Exit Sub

        If Val(Mid(asCalDate, 1, 4)) > 2500 Then asCalDate = Val(Mid(asCalDate, 1, 4)) - 543 & Mid(asCalDate, 5, 4)

        cSql = "Select * From pAppContract Where ConID = '" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            Principle = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            dDate1 = CDate(dt3.Rows(0).Item("ExpiryDate"))
            DateExpire = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("StartDate"))
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("LastPayDate"))
            DateLastPay = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If
        cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'  And DayNo = 1 "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then FirstDrawDate = dt3.Rows(0).Item("CalDate")

        cSql = "Select Max(CalDate) as CDate From  pAppIntCalulate Where ConID='" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then LastCALDate = dt3.Rows(0).Item("CDate")

        If DateStart <> FirstDrawDate Then DateStart = FirstDrawDate
        If DateExpire <> LastCALDate Then DateExpire = LastCALDate

        cSql = "Select * From pPaymentCounter Where ConID = '" & SelectID & "'  And  " _
                & "PayRefNo = (Select Max(PayRefNo) From pPaymentCounter " _
                & " Where  ConID = '" & SelectID & "' And PayFlag = 'F' And SubString(PayPurpose,1,1) <> '6' ) "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then LastPurpose = IIf(IsDBNull(dt3.Rows(0).Item("PayPurpose")), "", dt3.Rows(0).Item("PayPurpose"))
        LastPurpose = Mid(LastPurpose, 1, 1)  '  Check Case Loan Purpose = 2,3 

        cSql = "Delete  pAppOutIntCAL Where ConID = '" & SelectID & "' And MonYear =  '" & asCalDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete pPaymentPending Where ConID = '" & SelectID & "' And  CounterRef = '" & CounterRef & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        'cSql = "Insert Into pAppOutIntCAL (MonYear, ConID, CalDate, FromDate, PDate, PayPno, PayAmtPlan,  " _
        '            & "CALPrinc, CALInt, Principle, IntRate, PrincBAL, IntBAL, ReferRef, CounterRef)   " _
        '            & "SELECT '" & asCalDate & "',ConID, CalDate, FromDate, PDate, PNo, PlanPayment, PrincPending, IntPending, " _
        '            & "Principle, IntRate, PrincBal, IntBal, PendRefer, CounterRef  FROM  pPaymentPending  " _
        '            & "Where RecStatus = 'X' And ConID = '" & SelectID & "'  And SubString(CounterRef,1,2) Not in ('RM','RC')"
        'cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        '----- Loop Payment by period   : Product   02= ขายฝาก   03= เช่าซื้อ

        cSql = "Select Max(PDate) as CDate From  pPaymentPending  Where ConID='" & SelectID & "' And RecStatus Not in ('R','Z') "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then TmpDate2 = IIf(IsDBNull(dt3.Rows(0).Item("CDate")), "", dt3.Rows(0).Item("CDate"))

        If Trim(TmpDate2) = "" Then
            cSql = "Select Max(PDate) as CDate From  pPaymentMPaid  Where ConID='" & SelectID & "'  "
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then TmpDate2 = IIf(IsDBNull(dt3.Rows(0).Item("CDate")), "", dt3.Rows(0).Item("CDate"))
        End If

        If Trim(TmpDate2) = "" Then
            DatePayFrom = DateStart
        Else
            DatePayFrom = TmpDate2
        End If

        Dim KeepCurrDate As String = ""

        If LastPurpose = "3" Or LastPurpose = "7" Then
            cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "' And MonEnd in('M','X','R')   " _
                     & " And  CalDate >= '" & DatePayFrom & "' And  CalDate  <= '" & asCalDate & "'  Order by DayNo "  'And  isnull(PayAmtPlan,0) > 0 
        Else
            cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "' And MonEnd in('M','X')   " _
                     & " And  CalDate > '" & DatePayFrom & "' And  CalDate  <= '" & asCalDate & "'  Order by DayNo "   'And  isnull(PayAmtPlan,0) > 0 
        End If
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        For k = 0 To dt2.Rows.Count - 1
            CurrPno = IIf(IsDBNull(dt2.Rows(k).Item("PayPno")), 0, dt2.Rows(k).Item("PayPno"))
            CurrIntRate = IIf(IsDBNull(dt2.Rows(k).Item("IntRate")), 0, dt2.Rows(k).Item("IntRate"))
            CurrDate = IIf(IsDBNull(dt2.Rows(k).Item("CalDate")), "", dt2.Rows(k).Item("CalDate")) 
            PrincBal = Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("Principle")), 0, dt2.Rows(k).Item("Principle")), 2)
            DayIntINC = IIf(IsDBNull(dt2.Rows(k).Item("IntINC")), 0, dt2.Rows(k).Item("IntINC"))
            PayOuts = 0 'Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("PrincDEC")), 0, dt2.Rows(k).Item("PrincDEC")), 2)

            If k > 0 Then
                If k = 1 Then
                    If Mid(DatePayFrom, 7, 2) <> "01" Then
                        TmpDD = GetYear(Mid(KeepCurrDate, 1, 4)) & "-" & Mid(KeepCurrDate, 5, 2) & "-" & Mid(KeepCurrDate, 7, 2)
                        TmpVal2 = DateAdd("d", 1, TmpDD).ToString("yyyyMMdd", engDateFormat)
                        TmpDate = TmpVal2
                    Else
                        TmpDate = Mid(CurrDate, 1, 6) & "01"
                    End If
                Else
                    TmpDate = Mid(CurrDate, 1, 6) & "01"
                End If
            Else
                TmpDD = GetYear(Mid(TmpDate2, 1, 4)) & "-" & Mid(TmpDate2, 5, 2) & "-" & Mid(TmpDate2, 7, 2)
                TmpVal2 = DateAdd("d", 1, TmpDD).ToString("yyyyMMdd", engDateFormat)
                TmpDate = TmpVal2
            End If

            cSql = "Select Sum(IntINC) as Int From  pAppIntCalulate Where ConID='" & SelectID & "'   " _
                     & " And  CalDate >= '" & TmpDate & "' And  CalDate  <= '" & CurrDate & "'  "
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then
                PayInts = Math.Round(IIf(IsDBNull(dt3.Rows(0).Item("Int")), 0, dt3.Rows(0).Item("Int")), 2)
                PayPeriod = Math.Round(PayOuts + PayInts, 2)
            End If

            TmpDD = GetYear(Mid(TmpDate, 1, 4)) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
            TmpDD1 = GetYear(Mid(CurrDate, 1, 4)) & "-" & Mid(CurrDate, 5, 2) & "-" & Mid(CurrDate, 7, 2)

            DayNo = DateDiff("d", TmpDD, TmpDD1) + 1

            'cSql = "Insert Into pAppOutIntCAL (MonYear, ConID, CalDate, FromDate, PDate, PayPno, PayAmtPlan, CALPrinc, CALInt, " _
            '        & "Principle, IntRate, PrincBAL, IntBAL, ReferRef, CounterRef)  values ('" & asCalDate & "','" & SelectID & "','" & asCalDate & "', " _
            '        & "'" & TmpDate & "','" & CurrDate & "'," & CurrPno & "," & PayPeriod & "," & PayOuts & ", " & PayInts & "," & PrincBal & ", " _
            '        & "" & CurrIntRate & "," & PayOuts & "," & PayInts & ",'" & CounterRef & "','" & Trim(CounterRef) & "') "
            'cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            If Mid(CounterRef, 1, 2) = "RC" Or Mid(CounterRef, 1, 2) = "RM" Then RecStat = "X"
            PenRefer = GenVoucherNo("PD", Mid(asCalDate, 1, 4))

            cSql = "Insert into pPaymentPending (PendRefer, ConID, PDate, PNo, RecStatus,PlanPayment, PrincPending, IntPending, " &
                    "PrincBal, IntBal, Principle, IntRate, CalDay, IntBalance, FromDate, CalDate, Flag, CounterRef, DayIntINC) " _
                    & "values ('" & PenRefer & "','" & SelectID & "','" & CurrDate & "'," & CurrPno & ",'" & RecStat & "'," & PayPeriod & "," _
                    & "" & PayOuts & ", " & PayInts & "," & PayOuts & ", " & PayInts & "," & PrincBal & "," & CurrIntRate & "," & DayNo & "," _
                    & "" & PayOuts & ",'" & TmpDate & "','" & asCalDate & "','F','" & CounterRef & "'," & DayIntINC & ") "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            KeepCurrDate = CurrDate

        Next

        '------ Cal Accrued
        Dim AccruAMT As Double = 0
        Dim CountRec As Integer = 0
        Dim Stage As String = ""

        cSql = "Select  Count(distinct(Substring(PDate,1,6))) as Crec  From pAppOutIntCAL " _
                & "Where  MonYear = '" & asCalDate & "' And  ConID = '" & SelectID & "'  "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then CountRec = IIf(IsDBNull(dt2.Rows(0).Item("Crec")), 0, dt2.Rows(0).Item("Crec"))

        cSql = "Select  Sum(IntBAL) as IAmt  From pAppOutIntCAL Where  MonYear = '" & asCalDate & "' And ConID = '" & SelectID & "'   "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then AccruAMT = IIf(IsDBNull(dt2.Rows(0).Item("IAmt")), 0, dt2.Rows(0).Item("IAmt"))

        If CountRec < 1 Then
            Stage = "0"
        ElseIf CountRec >= 1 And CountRec <= 2 Then
            Stage = "1"
        ElseIf CountRec >= 3 And CountRec <= 4 Then
            Stage = "2"
        Else
            Stage = "3"
        End If

        cSql = "Update  pAppOutstanding Set AgeMon = " & CountRec & ", State =  '" & Stage & "' , UnPaidInterest =" & AccruAMT & "  " _
                  & "Where MonYear = '" & asCalDate & "' And ConID='" & Trim(SelectID) & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub GenPendingDataOLD(SelectID As String, asCalDate As String, CounterRef As String)
        Dim dtN As New DataTable
        Dim MaxMPaidDate As String = ""
        Dim ToPeriodDate As String = ""
        Dim FromPendDate As String = ""
        Dim MaxPendDate As String = ""
        Dim Principle As Double = 0
        Dim DayIntINC As Double = 0
        Dim PlanAmt As Double = 0
        Dim CurrPno As Integer = 0
        Dim CurrIntRate As Double = 0
        Dim CurrDate As String = ""
        Dim CurrDayNo As Integer = 0
        Dim PayOuts As Double = 0
        Dim IntBAL As Double = 0
        Dim pType As String = ""
        Dim CountMon As Integer = 0
        Dim SAppID As String = ""
        Dim dDate1 As Date
        Dim DateExpire As String
        Dim TmpVal As String = ""
        Dim DatePayTo As String = ""
        Dim TmpLastPay As String = ""
        Dim FromDate As String = ""
        Dim DateStart As String = ""
        Dim asMonEnd As String = ""
        Dim asMonEnd01 As String = ""
        Dim CountRec As Integer = 0
        Dim FirstDrawDate As String = ""
        Dim LastCALDate As String = ""
        Dim PaidAmount As Double = 0

        cSql = "Select * From pPaymentCounter Where ConID = '" & SelectID & "' And PayRefNo = '" & CounterRef & "'  "
        dtN = modCommon.GetExecuteDataTable1(cSql)
        If dtN.Rows.Count > 0 Then PaidAmount = IIf(IsDBNull(dtN.Rows(0).Item("PaidAmount")), 0, dtN.Rows(0).Item("PaidAmount"))

        cSql = "Select Max(Pdate) as DDate From pPaymentPending Where ConID = '" & SelectID & "' And CounterRef <> '" & CounterRef & "' And RecStatus Not in ('R','Z')  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then MaxPendDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

        cSql = "Select * From pAppContract Where ConID = '" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            Principle = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            SAppID = dt3.Rows(0).Item("AppID")
            dDate1 = CDate(dt3.Rows(0).Item("ExpiryDate"))
            DateExpire = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("StartDate"))
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("LastPayDate"))
            TmpLastPay = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If
        cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'  And DayNo = 1 "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then FirstDrawDate = dt3.Rows(0).Item("CalDate")

        cSql = "Select Max(CalDate) as CDate From  pAppIntCalulate Where ConID='" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then LastCALDate = IIf(IsDBNull(dt3.Rows(0).Item("CDate")), "", dt3.Rows(0).Item("CDate"))

        If DateStart <> FirstDrawDate Then DateStart = FirstDrawDate
        If DateExpire <> LastCALDate Then DateExpire = LastCALDate

        If Val(Mid(asCalDate, 1, 4)) > 2500 Then asCalDate = Val(Mid(asCalDate, 1, 4)) - 543 & Mid(asCalDate, 5, 4)
        asMonEnd = Mid(asCalDate, 1, 6) & MonthEndDate(asCalDate)
        TmpVal = GetYear(Val(Mid(asMonEnd, 1, 4))) & "-" & Mid(asMonEnd, 5, 2) & "-" & Mid(asMonEnd, 7, 2)
        asMonEnd01 = DateAdd("d", 1, TmpVal).ToString("yyyyMMdd", engDateFormat)

        cSql = "Select Max(mEnDate) as PDate  " _
                & " From  mCarlendarDate Where mEnDate <= '" & asCalDate & "'  And mType = 'M'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then ToPeriodDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))

        If Trim(MaxPendDate) = "" Then   '------ No Pending

            If TmpLastPay = DateStart Then
                MaxPendDate = DateStart
                FromPendDate = DateStart
            Else
                cSql = "Select Count(ConID) as CRec From pPaymentPending Where ConID = '" & SelectID & "' And RecStatus Not in ('R','Z')   "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then CountMon = IIf(IsDBNull(dt3.Rows(0).Item("CRec")), 0, dt3.Rows(0).Item("CRec"))

                If CountMon > 0 Then
                    cSql = "Select Max(Pdate) as DDate From pPaymentPending Where ConID = '" & SelectID & "' And RecStatus Not in ('R','Z')   "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then MaxPendDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

                    cSql = "Select Min(mEnDate) as PDate  From  mCarlendarDate Where mEnDate > '" & MaxPendDate & "'   "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then FromPendDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))
                Else
                    MaxPendDate = DateStart
                    FromPendDate = DateStart
                End If

            End If

        Else  '---------------    Have Pending

            cSql = "Select Min(mEnDate) as PDate  From  mCarlendarDate Where mEnDate > '" & MaxPendDate & "'   "
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then FromPendDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))

            If MaxPendDate > ToPeriodDate Then
                cSql = "Select Min(mEnDate) as PDate From  mCarlendarDate Where mEnDate > '" & MaxPendDate & "'  And mType = 'M'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then ToPeriodDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))
            ElseIf MaxPendDate = ToPeriodDate And asCalDate > ToPeriodDate Then
                cSql = "Select RecStatus as CRec From pPaymentPending Where ConID = '" & SelectID & "' And PDate = '" & MaxPendDate & "'    "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then TmpVal = IIf(IsDBNull(dt3.Rows(0).Item("CRec")), "", dt3.Rows(0).Item("CRec"))

                If TmpVal = "F" Then
                    Exit Sub  '---- PayBefore Due
                Else
                    cSql = "Select Min(mEnDate) as PDate From  mCarlendarDate Where mEnDate > '" & MaxPendDate & "'  And mType = 'M'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then ToPeriodDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))
                End If
            End If

        End If

        cSql = "Select Max(Pdate) as DDate From pPaymentMPaid Where ConID = '" & SelectID & "'   "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then MaxMPaidDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

        '------------   Have Pending Left
        cSql = "Select Count(ConID) as CRec From pPaymentPending Where ConID = '" & SelectID & "' And RecStatus in ('A','X')  " _
                            & " And  PDate  >= '" & MaxMPaidDate & "'   "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then CurrDayNo = IIf(IsDBNull(dt3.Rows(0).Item("CRec")), 0, dt3.Rows(0).Item("CRec"))

        If CurrDayNo = 0 Then   '   Count  Pending Record
            cSql = "Select Count(ConID) as CRec From  pAppIntCalulate Where ConID='" & SelectID & "'   And MonEnd = 'M'   " _
                    & "And CalDate >= '" & FromPendDate & "' And CalDate <= '" & ToPeriodDate & "' "
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then CurrDayNo = IIf(IsDBNull(dt3.Rows(0).Item("CRec")), 0, dt3.Rows(0).Item("CRec"))

        Else  '----   Have Pending
            '   Check For Case U ก่อน
            cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'   And MonEnd = 'M'   " _
                            & "And CalDate >= '" & FromPendDate & "' And CalDate <= '" & ToPeriodDate & "'   And PayPNo > 0  Order by CalDate Desc"
            dtN = modCommon.GetExecuteDataTable1(cSql)
            If dtN.Rows.Count > 0 Then
                CountRec = dtN.Rows.Count
                CurrDate = IIf(IsDBNull(dtN.Rows(0).Item("CalDate")), "", dtN.Rows(0).Item("CalDate"))
            End If

            If CurrDate > asCalDate Then
                cSql = "Select Min(mEnDate) as PDate  From  mCarlendarDate Where mEnDate > '" & MaxPendDate & "'  And mType = 'M'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then ToPeriodDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))
            Else   '   > 1 Period
                If CurrDate = asCalDate Then   '  U Only
                    cSql = "Select Max(mEnDate) as PDate  From  mCarlendarDate Where mEnDate < '" & CurrDate & "'  And mType = 'M'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then ToPeriodDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))
                Else
                    cSql = "Select Max(mEnDate) as PDate  From  mCarlendarDate Where mEnDate < '" & asCalDate & "'  And mType = 'M'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then ToPeriodDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))
                End If
            End If

            If MaxPendDate < ToPeriodDate Then
                '  Gen Pending
            Else
                If Mid(MaxPendDate, 1, 6) = Mid(asMonEnd, 1, 6) And CurrDayNo > 0 Then Exit Sub
            End If
        End If   '   Count  Pending Record

        If FromPendDate > ToPeriodDate Then Exit Sub

        cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'   And MonEnd = 'M'   " _
                & "And CalDate >= '" & FromPendDate & "' And CalDate <= '" & ToPeriodDate & "'     Order by CalDate"  'And PayPNo > 0
        dtN = modCommon.GetExecuteDataTable1(cSql)

        If dtN.Rows.Count = 0 Then
            cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'  And CalDate = '" & FromPendDate & "'   "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                CurrPno = 0
                PlanAmt = IIf(IsDBNull(dt1.Rows(0).Item("PayAmtPlan")), 0, dt1.Rows(0).Item("PayAmtPlan"))
                CurrIntRate = IIf(IsDBNull(dt1.Rows(0).Item("IntRate")), 0, dt1.Rows(0).Item("IntRate"))
                PayOuts = Math.Round(IIf(IsDBNull(dt1.Rows(0).Item("Principle")), 0, dt1.Rows(0).Item("Principle")), 2)

                DayIntINC = Principle * (CurrIntRate / 100) / 365
            End If
            GenPendingLoop(SelectID, ToPeriodDate, FromPendDate, SAppID, "X", asCalDate, "F", CounterRef, "F", 0,
                                           DayIntINC, PayOuts, CurrIntRate, PlanAmt, CurrPno, ToPeriodDate, TmpLastPay, TmpLastPay)
        Else
            For i = 0 To dtN.Rows.Count - 1
                CurrDate = IIf(IsDBNull(dtN.Rows(i).Item("CalDate")), "", dtN.Rows(i).Item("CalDate"))
                CurrPno = IIf(IsDBNull(dtN.Rows(i).Item("PayPno")), 0, dtN.Rows(i).Item("PayPno"))
                PlanAmt = IIf(IsDBNull(dtN.Rows(i).Item("PayAmtPlan")), 0, dtN.Rows(i).Item("PayAmtPlan"))
                CurrIntRate = IIf(IsDBNull(dtN.Rows(i).Item("IntRate")), 0, dtN.Rows(i).Item("IntRate"))
                PayOuts = Math.Round(IIf(IsDBNull(dtN.Rows(i).Item("Principle")), 0, dtN.Rows(i).Item("Principle")), 2)

                DayIntINC = Principle * (CurrIntRate / 100) / 365

                If i = 0 Then
                    FromDate = FromPendDate
                Else
                    FromDate = Mid(CurrDate, 1, 6) & "01"
                End If

                If CurrDate = DateExpire Then   ' Case Expiry
                    TmpVal = GetYear(Mid(CurrDate, 1, 4)) & "-" & Mid(CurrDate, 5, 2) & "-" & Mid(CurrDate, 7, 2)
                    DatePayTo = DateAdd("d", -1, TmpVal).ToString("yyyyMMdd", engDateFormat)

                    GenPendingLoop(SelectID, DatePayTo, FromDate, SAppID, "F", asCalDate, "F", CounterRef, "E", i,
                                                   DayIntINC, PayOuts, CurrIntRate, PlanAmt, CurrPno, CurrDate, TmpLastPay, TmpLastPay)
                Else  '   Case Other
                    GenPendingLoop(SelectID, CurrDate, FromDate, SAppID, "F", asCalDate, "F", CounterRef, "F", i,
                                                   DayIntINC, PayOuts, CurrIntRate, PlanAmt, CurrPno, CurrDate, TmpLastPay, TmpLastPay)
                End If
            Next
        End If

    End Sub

    Public Sub GenPendingDATA(SelectID As String, asCalDate As String, CounterRef As String)
        Dim dtN As New DataTable
        Dim MaxMPaidDate As String = ""
        Dim ToPeriodDate As String = ""
        Dim FromPendDate As String = ""
        Dim MaxPendDate As String = ""
        Dim Principle As Double = 0
        Dim DayIntINC As Double = 0
        Dim PlanAmt As Double = 0
        Dim CurrPno As Integer = 0
        Dim CurrIntRate As Double = 0
        Dim CurrDate As String = ""
        Dim CurrDayNo As Integer = 0
        Dim PayOuts As Double = 0
        Dim IntBAL As Double = 0
        Dim pType As String = ""
        Dim CountMon As Integer = 0
        Dim SAppID As String = ""
        Dim dDate1 As Date
        Dim DateExpire As String = ""
        Dim TmpVal As String = ""
        Dim DatePayTo As String = ""
        Dim TmpLastPay As String = ""
        Dim FromDate As String = ""
        Dim DateStart As String = ""
        Dim CallFrom As String = ""
        Dim CountRec As Integer = 0
        Dim FirstDrawDate As String = ""
        Dim LastCALDate As String = ""

        cSql = "Select * From pAppContract Where ConID = '" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            Principle = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            SAppID = dt3.Rows(0).Item("AppID")
            dDate1 = CDate(dt3.Rows(0).Item("ExpiryDate"))
            DateExpire = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("StartDate"))
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("LastPayDate"))
            TmpLastPay = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'  And DayNo = 1 "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then FirstDrawDate = dt3.Rows(0).Item("CalDate")

        cSql = "Select Max(CalDate) as CDate From  pAppIntCalulate Where ConID='" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then LastCALDate = IIf(IsDBNull(dt3.Rows(0).Item("CDate")), "", dt3.Rows(0).Item("CDate"))

        If DateStart <> FirstDrawDate Then DateStart = FirstDrawDate
        If DateExpire <> LastCALDate Then DateExpire = LastCALDate

        If Val(Mid(asCalDate, 1, 4)) > 2500 Then asCalDate = Val(Mid(asCalDate, 1, 4)) - 543 & Mid(asCalDate, 5, 4)

        cSql = "Select Max(Pdate) as DDate From pPaymentPending Where ConID = '" & SelectID & "'  And RecStatus Not in ('R','Z') "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then MaxPendDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

        cSql = "Select Max(mEnDate) as PDate  From  mCarlendarDate Where mEnDate < '" & asCalDate & "'  And  mType = 'M'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then ToPeriodDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))

        Dim PayMonEnd As String = ""
        PayMonEnd = Mid(asCalDate, 1, 6) & MonthEndDate(asCalDate)

        If asCalDate = PayMonEnd Then ToPeriodDate = asCalDate

        If MaxPendDate >= ToPeriodDate Then Exit Sub

        If Trim(MaxPendDate) <> "" Then
            FromDate = MaxPendDate
        Else  ' --- Have Pending
            cSql = "Select Max(Pdate) as DDate From pPaymentMPaid Where ConID = '" & SelectID & "'   "
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then MaxMPaidDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

            If Trim(MaxMPaidDate) = "" Then
                TmpVal = GetYear(Val(Mid(DateStart, 1, 4))) & "-" & Mid(DateStart, 5, 2) & "-" & Mid(DateStart, 7, 2)
                FromDate = DateAdd("d", -1, TmpVal).ToString("yyyyMMdd", engDateFormat)
            Else
                FromDate = MaxMPaidDate
            End If
        End If

        cSql = "Select Min(mEnDate) as PDate  From  mCarlendarDate Where mEnDate > '" & FromDate & "'   "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then FromPendDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))

        cSql = "Delete Tmp_IntCalulate  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into Tmp_IntCalulate  " _
                & "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'   " _
                & "And CalDate >= '" & FromPendDate & "' And CalDate <= '" & ToPeriodDate & "'  Order by CalDate "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update c  Set c.MonEnd = x.mType From Tmp_IntCalulate c INNER JOIN " _
                   & "(Select * From mCarlendarDate) x on c.CalDate = x.mEnDate  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select * From Tmp_IntCalulate  Where ConID='" & SelectID & "'   And MonEnd = 'M'   " _
                & "And CalDate >= '" & FromPendDate & "' And CalDate <= '" & ToPeriodDate & "'  Order by CalDate"
        dtN = modCommon.GetExecuteDataTable1(cSql)

        If dtN.Rows.Count = 0 Then
            cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'  And CalDate = '" & FromPendDate & "'   "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                CurrPno = 0
                PlanAmt = IIf(IsDBNull(dt1.Rows(0).Item("PayAmtPlan")), 0, dt1.Rows(0).Item("PayAmtPlan"))
                CurrIntRate = IIf(IsDBNull(dt1.Rows(0).Item("IntRate")), 0, dt1.Rows(0).Item("IntRate"))
                PayOuts = Math.Round(IIf(IsDBNull(dt1.Rows(0).Item("Principle")), 0, dt1.Rows(0).Item("Principle")), 2)

                DayIntINC = Principle * (CurrIntRate / 100) / 365
            End If
            GenPendingLoop(SelectID, ToPeriodDate, FromPendDate, SAppID, "X", asCalDate, "F", CounterRef, "F", 0,
                                           DayIntINC, PayOuts, CurrIntRate, PlanAmt, CurrPno, ToPeriodDate, TmpLastPay, TmpLastPay)
        Else
            For i = 0 To dtN.Rows.Count - 1
                CurrDate = IIf(IsDBNull(dtN.Rows(i).Item("CalDate")), "", dtN.Rows(i).Item("CalDate"))
                CurrPno = IIf(IsDBNull(dtN.Rows(i).Item("PayPno")), 0, dtN.Rows(i).Item("PayPno"))
                PlanAmt = IIf(IsDBNull(dtN.Rows(i).Item("PayAmtPlan")), 0, dtN.Rows(i).Item("PayAmtPlan"))
                CurrIntRate = IIf(IsDBNull(dtN.Rows(i).Item("IntRate")), 0, dtN.Rows(i).Item("IntRate"))
                PayOuts = Math.Round(IIf(IsDBNull(dtN.Rows(i).Item("Principle")), 0, dtN.Rows(i).Item("Principle")), 2)

                DayIntINC = Principle * (CurrIntRate / 100) / 365

                If i = 0 Then
                    FromDate = FromPendDate
                Else
                    FromDate = Mid(CurrDate, 1, 6) & "01"
                End If

                If CurrDate = DateExpire Then   ' Case Expiry
                    TmpVal = GetYear(Mid(CurrDate, 1, 4)) & "-" & Mid(CurrDate, 5, 2) & "-" & Mid(CurrDate, 7, 2)
                    DatePayTo = DateAdd("d", -1, TmpVal).ToString("yyyyMMdd", engDateFormat)

                    GenPendingLoop(SelectID, DatePayTo, FromDate, SAppID, "F", asCalDate, "F", CounterRef, "E", i,
                                                   DayIntINC, PayOuts, CurrIntRate, PlanAmt, CurrPno, CurrDate, TmpLastPay, TmpLastPay)
                Else  '   Case Other
                    GenPendingLoop(SelectID, CurrDate, FromDate, SAppID, "F", asCalDate, "F", CounterRef, "F", i,
                                                   DayIntINC, PayOuts, CurrIntRate, PlanAmt, CurrPno, CurrDate, TmpLastPay, TmpLastPay)
                End If
            Next
        End If

    End Sub

    Public Sub GenPendingBatch(SelectID As String, asCalDate As String, CounterRef As String)
        Dim dtN As New DataTable
        Dim MaxMPaidDate As String = ""
        Dim ToPeriodDate As String = ""
        Dim FromPendDate As String = ""
        Dim MaxPendDate As String = ""
        Dim Principle As Double = 0
        Dim DayIntINC As Double = 0
        Dim PlanAmt As Double = 0
        Dim CurrPno As Integer = 0
        Dim CurrIntRate As Double = 0
        Dim CurrDate As String = ""
        Dim CurrDayNo As Integer = 0
        Dim PayOuts As Double = 0
        Dim IntBAL As Double = 0
        Dim pType As String = ""
        Dim CountMon As Integer = 0
        Dim SAppID As String = ""
        Dim dDate1 As Date
        Dim DateExpire As String = ""
        Dim TmpVal As String = ""
        Dim DatePayTo As String = ""
        Dim TmpLastPay As String = ""
        Dim FromDate As String = ""
        Dim DateStart As String = ""
        Dim CallFrom As String = ""
        Dim CountRec As Integer = 0
        Dim FirstDrawDate As String = ""
        Dim LastCALDate As String = ""

        cSql = "Select * From pAppContract Where ConID = '" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            Principle = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            SAppID = dt3.Rows(0).Item("AppID")
            dDate1 = CDate(dt3.Rows(0).Item("ExpiryDate"))
            DateExpire = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("StartDate"))
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("LastPayDate"))
            TmpLastPay = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'  And DayNo = 1 "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then FirstDrawDate = dt3.Rows(0).Item("CalDate")

        cSql = "Select Max(CalDate) as CDate From  pAppIntCalulate Where ConID='" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then LastCALDate = IIf(IsDBNull(dt3.Rows(0).Item("CDate")), "", dt3.Rows(0).Item("CDate"))

        If DateStart <> FirstDrawDate Then DateStart = FirstDrawDate
        If DateExpire <> LastCALDate Then DateExpire = LastCALDate

        If Val(Mid(asCalDate, 1, 4)) > 2500 Then asCalDate = Val(Mid(asCalDate, 1, 4)) - 543 & Mid(asCalDate, 5, 4)

        ToPeriodDate = asCalDate

        cSql = "Select Max(Pdate) as DDate From pPaymentPending Where ConID = '" & SelectID & "'  And RecStatus Not in ('R','Z') "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then MaxPendDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

        If MaxPendDate = asCalDate Then Exit Sub

        If Trim(MaxPendDate) <> "" Then
            FromDate = MaxPendDate
        Else  ' --- No Pending
            cSql = "Select Max(Pdate) as DDate From pPaymentMPaid Where ConID = '" & SelectID & "'   "
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then MaxMPaidDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

            If Trim(MaxMPaidDate) = "" Then
                TmpVal = GetYear(Val(Mid(DateStart, 1, 4))) & "-" & Mid(DateStart, 5, 2) & "-" & Mid(DateStart, 7, 2)
                FromDate = DateAdd("d", -1, TmpVal).ToString("yyyyMMdd", engDateFormat)
            Else
                FromDate = MaxMPaidDate
            End If
        End If

        cSql = "Select Min(mEnDate) as PDate  From  mCarlendarDate Where mEnDate > '" & FromDate & "'   "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then FromPendDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))

        cSql = "Delete Tmp_IntCalulate  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into Tmp_IntCalulate  " _
                & "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'   " _
                & "And CalDate >= '" & FromPendDate & "' And CalDate <= '" & ToPeriodDate & "'  Order by CalDate "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update c  Set c.MonEnd = x.mType From Tmp_IntCalulate c INNER JOIN " _
                   & "(Select * From mCarlendarDate) x on c.CalDate = x.mEnDate  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select * From Tmp_IntCalulate  Where ConID='" & SelectID & "'   And MonEnd = 'M'   " _
                & "And CalDate >= '" & FromPendDate & "' And CalDate <= '" & ToPeriodDate & "'  Order by CalDate"
        dtN = modCommon.GetExecuteDataTable1(cSql)

        If dtN.Rows.Count = 0 Then
            cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'  And CalDate = '" & FromPendDate & "'   "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                CurrPno = 0
                PlanAmt = IIf(IsDBNull(dt1.Rows(0).Item("PayAmtPlan")), 0, dt1.Rows(0).Item("PayAmtPlan"))
                CurrIntRate = IIf(IsDBNull(dt1.Rows(0).Item("IntRate")), 0, dt1.Rows(0).Item("IntRate"))
                PayOuts = Math.Round(IIf(IsDBNull(dt1.Rows(0).Item("Principle")), 0, dt1.Rows(0).Item("Principle")), 2)

                DayIntINC = Principle * (CurrIntRate / 100) / 365
            End If
            GenPendingLoop(SelectID, ToPeriodDate, FromPendDate, SAppID, "X", asCalDate, "F", CounterRef, "F", 0,
                                           DayIntINC, PayOuts, CurrIntRate, PlanAmt, CurrPno, ToPeriodDate, TmpLastPay, TmpLastPay)
        Else
            For i = 0 To dtN.Rows.Count - 1
                CurrDate = IIf(IsDBNull(dtN.Rows(i).Item("CalDate")), "", dtN.Rows(i).Item("CalDate"))
                CurrPno = IIf(IsDBNull(dtN.Rows(i).Item("PayPno")), 0, dtN.Rows(i).Item("PayPno"))
                PlanAmt = IIf(IsDBNull(dtN.Rows(i).Item("PayAmtPlan")), 0, dtN.Rows(i).Item("PayAmtPlan"))
                CurrIntRate = IIf(IsDBNull(dtN.Rows(i).Item("IntRate")), 0, dtN.Rows(i).Item("IntRate"))
                PayOuts = Math.Round(IIf(IsDBNull(dtN.Rows(i).Item("Principle")), 0, dtN.Rows(i).Item("Principle")), 2)

                DayIntINC = Principle * (CurrIntRate / 100) / 365

                If i = 0 Then
                    FromDate = FromPendDate
                Else
                    FromDate = Mid(CurrDate, 1, 6) & "01"
                End If

                If CurrDate = DateExpire Then   ' Case Expiry
                    TmpVal = GetYear(Mid(CurrDate, 1, 4)) & "-" & Mid(CurrDate, 5, 2) & "-" & Mid(CurrDate, 7, 2)
                    DatePayTo = DateAdd("d", -1, TmpVal).ToString("yyyyMMdd", engDateFormat)

                    GenPendingLoop(SelectID, DatePayTo, FromDate, SAppID, "F", asCalDate, "F", CounterRef, "E", i,
                                                   DayIntINC, PayOuts, CurrIntRate, PlanAmt, CurrPno, CurrDate, TmpLastPay, TmpLastPay)
                Else  '   Case Other
                    GenPendingLoop(SelectID, CurrDate, FromDate, SAppID, "F", asCalDate, "F", CounterRef, "F", i,
                                                   DayIntINC, PayOuts, CurrIntRate, PlanAmt, CurrPno, CurrDate, TmpLastPay, TmpLastPay)
                End If
            Next
        End If

        cSql = "Update pPaymentPending Set  RecStatus = 'X' " _
                    & "Where CounterRef = '" & Trim(CounterRef) & "'  And  ConID='" & SelectID & "' And RecStatus = 'A'   "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete pPaymentPending Where ConID = '" & SelectID & "' And CalDate = '" & asCalDate & "' And IntPending < 0 " _
               & " And Substring(CounterRef,1,2) in ('RM','RC') "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub GenAccrueHPRP(SelectID As String, asCalDate As String, CounterRef As String)
        Dim dtN As New DataTable
        Dim TmpDate As String = ""
        Dim ToPeriodDate As String = ""
        Dim FromPendDate As String = ""
        Dim MaxPendDate As String = ""
        Dim MaxMPaidDate As String = ""
        Dim Principle As Double = 0
        Dim DayIntINC As Double = 0
        Dim PlanAmt As Double = 0
        Dim CurrPno As Integer = 0
        Dim CurrIntRate As Double = 0
        Dim CurrDate As String = ""
        Dim CurrDayNo As Integer = 0
        Dim IntBAL As Double = 0
        Dim pType As String = ""
        Dim CountMon As Integer = 0
        Dim SAppID As String = ""
        Dim dDate1 As Date
        Dim DateExpire As String
        Dim TmpVal As String = ""
        Dim DatePayTo As String = ""
        Dim TmpLastPay As String = ""
        Dim FromDate As String = ""
        Dim DateStart As String = ""
        Dim PenRefer As String = ""
        Dim IntDEC As Double = 0
        Dim PrincDEC As Double = 0
        Dim CallFrom As String = ""
        Dim asMonEnd As String = ""
        Dim asMonEnd01 As String = ""
        Dim FirstDrawDate As String = ""

        If Mid(CounterRef, 1, 2) = "RC" Or Mid(CounterRef, 1, 2) = "RM" Then
            CallFrom = "BATCH"
            cSql = "Select Max(Pdate) as DDate From pPaymentPending Where ConID = '" & SelectID & "'  And RecStatus Not in ('R','Z') "
        Else
            CallFrom = "PAYMENT"
            cSql = "Select Max(Pdate) as DDate From pPaymentPending Where ConID = '" & SelectID & "' And CounterRef <> '" & CounterRef & "' And RecStatus Not in ('R','Z')  "
        End If
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then MaxPendDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

        cSql = "Select * From pAppContract Where ConID = '" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            Principle = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            SAppID = dt3.Rows(0).Item("AppID")
            dDate1 = CDate(dt3.Rows(0).Item("ExpiryDate"))
            DateExpire = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("StartDate"))
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("LastPayDate"))
            TmpLastPay = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'  And DayNo = 1 "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then FirstDrawDate = dt3.Rows(0).Item("CalDate")

        If DateStart <> FirstDrawDate Then DateStart = FirstDrawDate

        If Val(Mid(asCalDate, 1, 4)) > 2500 Then asCalDate = Val(Mid(asCalDate, 1, 4)) - 543 & Mid(asCalDate, 5, 4)
        asMonEnd = Mid(asCalDate, 1, 6) & MonthEndDate(asCalDate)
        TmpVal = GetYear(Val(Mid(asMonEnd, 1, 4))) & "-" & Mid(asMonEnd, 5, 2) & "-" & Mid(asMonEnd, 7, 2)
        asMonEnd01 = DateAdd("d", 1, TmpVal).ToString("yyyyMMdd", engDateFormat)

        cSql = "Select Max(mEnDate) as PDate  " _
                & " From  mCarlendarDate Where mEnDate <= '" & asCalDate & "'  And mType = 'M'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then ToPeriodDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))

        cSql = "Select Max(Pdate) as DDate From pPaymentMPaid Where ConID = '" & SelectID & "'  And CounterRef <> '" & CounterRef & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then MaxMPaidDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

        If Trim(MaxPendDate) = "" Then
            If TmpLastPay = DateStart Then
                MaxPendDate = DateStart
                FromPendDate = DateStart
            Else
                CountMon = 0
                cSql = "Select Count(ConID) as CRec From pPaymentPending Where ConID = '" & SelectID & "' And RecStatus Not in ('R','Z')  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then CountMon = IIf(IsDBNull(dt3.Rows(0).Item("CRec")), 0, dt3.Rows(0).Item("CRec"))

                If CountMon > 0 Then
                    cSql = "Select Max(Pdate) as DDate From pPaymentPending Where ConID = '" & SelectID & "' And RecStatus Not in ('R','Z') "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then MaxPendDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

                    cSql = "Select Min(mEnDate) as PDate  From  mCarlendarDate Where mEnDate > '" & MaxPendDate & "'   "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then FromPendDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))
                Else
                    MaxPendDate = DateStart
                    FromPendDate = DateStart
                End If

            End If

        Else
            cSql = "Select Max(Pdate) as DDate From pPaymentPending Where ConID = '" & SelectID & "' And RecStatus Not in ('R','Z')  "
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then MaxPendDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

            cSql = "Select Min(mEnDate) as PDate  From  mCarlendarDate Where mEnDate > '" & MaxPendDate & "'   "
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then FromPendDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))

            If MaxPendDate > ToPeriodDate Then
                cSql = "Select Min(mEnDate) as PDate  " _
                        & " From  mCarlendarDate Where mEnDate > '" & MaxPendDate & "'  And mType = 'M'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then ToPeriodDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))
            End If

        End If

        If FromPendDate >= ToPeriodDate Then Exit Sub

        cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'   And MonEnd = 'M'   " _
                            & "And CalDate >= '" & FromPendDate & "' And CalDate <= '" & ToPeriodDate & "'  " _
                            & "And PayPNo > 0  Order by CalDate"
        dtN = modCommon.GetExecuteDataTable1(cSql)

        For i = 0 To dtN.Rows.Count - 1
            CurrDate = IIf(IsDBNull(dtN.Rows(i).Item("CalDate")), "", dtN.Rows(i).Item("CalDate"))
            CurrPno = IIf(IsDBNull(dtN.Rows(i).Item("PayPno")), 0, dtN.Rows(i).Item("PayPno"))
            PlanAmt = IIf(IsDBNull(dtN.Rows(i).Item("PayAmtPlan")), 0, dtN.Rows(i).Item("PayAmtPlan"))
            CurrIntRate = IIf(IsDBNull(dtN.Rows(i).Item("IntRate")), 0, dtN.Rows(i).Item("IntRate"))
            Principle = Math.Round(IIf(IsDBNull(dtN.Rows(i).Item("Principle")), 0, dtN.Rows(i).Item("Principle")), 2)
            IntDEC = Math.Round(IIf(IsDBNull(dtN.Rows(i).Item("IntDEC")), 0, dtN.Rows(i).Item("IntDEC")), 2)
            PrincDEC = Math.Round(IIf(IsDBNull(dtN.Rows(i).Item("PrincDEC")), 0, dtN.Rows(i).Item("PrincDEC")), 2)
            IntBAL = Math.Round(IIf(IsDBNull(dtN.Rows(i).Item("IntBAL")), 0, dtN.Rows(i).Item("IntBAL")), 2)
            DayIntINC = Math.Round(IIf(IsDBNull(dtN.Rows(i).Item("IntINC")), 0, dtN.Rows(i).Item("IntINC")), 2)

            If DayIntINC <= 0 Then DayIntINC = Principle * (CurrIntRate / 100) / 365

            If i = 0 Then
                FromDate = FromPendDate
            Else
                FromDate = Mid(CurrDate, 1, 6) & "01"
            End If

            TmpVal = GetYear(Mid(CurrDate, 1, 4)) & "-" & Mid(CurrDate, 5, 2) & "-" & Mid(CurrDate, 7, 2)
            PenRefer = GenVoucherNo("PD", Mid(CurrDate, 1, 4))  'GenPaymentNo

            cSql = "Insert into pPaymentPending (PendRefer, ConID, PDate, PNo, RecStatus,PlanPayment, PrincPending, IntPending, " &
                        "PrincBal, IntBal, Principle, IntRate, CalDay, IntBalance, FromDate, CalDate, Flag, CounterRef, DayIntINC,PlanAmtPending) values ('" & PenRefer & "','" _
                        & SelectID & "','" & CurrDate & "'," & CurrPno & ",'A'," & PlanAmt & "," & PrincDEC & ", " & IntDEC & "," & PrincDEC & ", " & IntDEC & "," _
                        & Principle & "," & CurrIntRate & "," & Mid(CurrDate, 7, 2) & ",0,'" & FromDate & "','" & asCalDate & "','Y','" & Trim(CounterRef) & "'," & DayIntINC & "," & IntBAL & ") "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Next

        Dim CountRec As Integer = 0
        Dim Stage As String = ""
        Dim AccruAMT As Double = 0
        Dim dtV As New DataTable


        cSql = "Select Max(PDate) as pDate from pPaymentPending where ConID='" & Trim(SelectID) & "'  And  RecStatus =  'X' "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then MaxPendDate = IIf(IsDBNull(dt1.Rows(0).Item("pDate")), "", dt1.Rows(0).Item("pDate"))

        cSql = "Update pPaymentPending  Set  RecStatus = 'Z', princbal=0, intbal = 0 " _
                   & " Where ConID = '" & SelectID & "' And princbal+intbal > 0 And princbal+intbal < 0.05 And RecStatus = 'X' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select  *  from pAppOutstanding  Where  ConID = '" & SelectID & "'  And MonYear = '" & asCalDate & "'   "
        dtV = modCommon.GetExecuteDataTable1(cSql)
        If dtV.Rows.Count = 0 Then Exit Sub

        cSql = "Delete  pAppOutIntCAL Where ConID = '" & SelectID & "' And MonYear =  '" & asCalDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert Into pAppOutIntCAL " _
                    & "SELECT  '" & asCalDate & "','" & SelectID & "', CalDate, FromDate, PDate, PNo,PlanPayment, " _
                    & " PrincPending, IntPending, Principle, IntRate, PrincBal, IntBal, PendRefer,CounterRef   " _
                    & "FROM  pPaymentPending  Where  ConID='" & Trim(SelectID) & "'  And  RecStatus =  'X'  And PDate <= '" & asCalDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        '------ Cal Accrued

        cSql = "Select  Count(distinct(Substring(PDate,1,6))) as Crec  From pAppOutIntCAL  Where  MonYear = '" & asCalDate & "'   "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then CountRec = IIf(IsDBNull(dt2.Rows(0).Item("Crec")), 0, dt2.Rows(0).Item("Crec"))

        cSql = "Select  Sum(IntBAL) as IAmt  From pAppOutIntCAL Where  MonYear = '" & asCalDate & "'   "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then AccruAMT = IIf(IsDBNull(dt2.Rows(0).Item("IAmt")), 0, dt2.Rows(0).Item("IAmt"))

        If CountRec < 1 Then
            Stage = 0
        ElseIf CountRec >= 1 And CountRec <= 2 Then
            Stage = 1
        ElseIf CountRec >= 3 And CountRec <= 4 Then
            Stage = 2
        Else
            Stage = 3
        End If

        cSql = "UpDate  pAppOutstanding Set AgeMon = " & CountRec & ", State =  '" & Stage & "' , UnPaidInterest =" & AccruAMT & "  " _
                  & "Where MonYear = '" & asCalDate & "' And ConID='" & Trim(SelectID) & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub GenPaymentMainCust(asConID As String, asCounterRef As String)
        Dim TmpName As String = ""
        Dim TmpAddr As String = ""
        Dim TmpProv As String = ""
        Dim TmpT1 As String = ""
        Dim TmpA2 As String = ""
        Dim TmpJ3 As String = ""
        Dim TmpPost As String = ""

        cSql = "Select * from View_Customer Where Cust_Code = (Select AppCIFNo From pAppContract Where ConID = '" & asConID & "') "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TmpName = IIf(IsDBNull(dt1.Rows(0).Item("CustFullName")), dt1.Rows(0).Item("Cust_Name"), dt1.Rows(0).Item("CustFullName"))
            TmpProv = IIf(IsDBNull(dt1.Rows(0).Item("Cust_Add1_ProvinceCode")), "10", dt1.Rows(0).Item("Cust_Add1_ProvinceCode"))
            TmpAddr = IIf(IsDBNull(dt1.Rows(0).Item("Cust_Add1_FaceBook")), "", dt1.Rows(0).Item("Cust_Add1_FaceBook"))
            TmpT1 = IIf(IsDBNull(dt1.Rows(0).Item("Cust_Add1_Tambon")), "", dt1.Rows(0).Item("Cust_Add1_Tambon"))
            TmpA2 = IIf(IsDBNull(dt1.Rows(0).Item("Cust_Add1_Aumper")), "", dt1.Rows(0).Item("Cust_Add1_Aumper"))
            TmpJ3 = IIf(IsDBNull(dt1.Rows(0).Item("Cust_Add1_Province")), "", dt1.Rows(0).Item("Cust_Add1_Province"))
            TmpPost = IIf(IsDBNull(dt1.Rows(0).Item("Cust_Add1_PostCode")), "", dt1.Rows(0).Item("Cust_Add1_PostCode"))
        End If
        TmpAddr = Trim(TmpAddr) & vbCrLf
        If Trim(TmpT1) <> "" Then
            If Trim(TmpProv) = "10" Then
                TmpAddr = Trim(TmpAddr) & "แขวง" & Trim(TmpT1)
            Else
                TmpAddr = Trim(TmpAddr) & "ตำบล" & Trim(TmpT1)
            End If
        End If
        If Trim(TmpA2) <> "" Then
            If Trim(TmpProv) = "10" Then
                TmpAddr = Trim(TmpAddr) & "  เขต" & Trim(TmpA2)
            Else
                TmpAddr = Trim(TmpAddr) & "  อำเภอ" & Trim(TmpA2)
            End If
        End If
        If Trim(TmpJ3) <> "" Then
            If Trim(TmpProv) = "10" Then
                TmpAddr = Trim(TmpAddr) & "  " & Trim(TmpJ3)
            Else
                TmpAddr = Trim(TmpAddr) & "  จังหวัด" & Trim(TmpJ3)
            End If
        End If
        TmpAddr = Trim(TmpAddr) & "  " & Trim(TmpPost)

        If Trim(asCounterRef) = "" Then
            cSql = "Update pPaymentMain set CustName = '" & TmpName & "', CustAddr = '" & TmpAddr & "' " _
                    & " Where ConID = '" & asConID & "'    "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            cSql = "Update pPaymentMain set CustName = '" & TmpName & "', CustAddr = '" & TmpAddr & "' " _
                         & " Where CounterRef = '" & asCounterRef & "' And ConID = '" & asConID & "'    "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

    End Sub

    Public Sub GenPaymentMainINT(asConID As String, asCounterRef As String)
        Dim SAppID As String = ""
        Dim SCounterRef As String = ""
        Dim IntRate As String = ""
        Dim SumInt As Double = 0
        Dim TmpVal As String = ""
        Dim XRateType As String = ""
        Dim MIntRate As String = ""
        Dim PayDate As String = ""

        cSql = "Select * from pAppContract Where ConID = '" & asConID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then SAppID = UCase(dt1.Rows(0).Item("AppID"))

        cSql = "Select * From pAppInterestRate Where AppID ='" & SAppID & "'  And  Seqno = 1 "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            SumInt = dt1.Rows(0).Item("Spread")
            TmpVal = Format(SumInt, "#0.00")
            XRateType = UCase(dt1.Rows(0).Item("RateType"))
        End If

        If asCounterRef = "" Then
            cSql = "Select * from pPaymentMain Where ConID = '" & asConID & "' And isnull(FirstPrint,'') <> 'N' "
        Else
            cSql = "Select * from pPaymentMain Where ConID = '" & asConID & "' And CounterRef = '" & asCounterRef & "' "
        End If

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt1.Rows.Count - 1
            SCounterRef = IIf(IsDBNull(dt1.Rows(i).Item("CounterRef")), "", dt1.Rows(i).Item("CounterRef"))

            cSql = "Select Max(PDate) as PDate from pPaymentMPaid Where ConID = '" & asConID & "' And CounterRef = '" & SCounterRef & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then PayDate = IIf(IsDBNull(dt2.Rows(0).Item("PDate")), "", dt2.Rows(0).Item("PDate"))

            If Trim(PayDate) = "" Then
                cSql = "Select * from pPaymentMain Where ConID = '" & asConID & "' And CounterRef = '" & SCounterRef & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then PayDate = IIf(IsDBNull(dt2.Rows(0).Item("PayDate")), "", dt2.Rows(0).Item("PayDate"))
            End If

            cSql = "Select IntRate from pAppIntCalulate Where ConID = '" & asConID & "' And CalDate= '" & PayDate & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then IntRate = Format(dt2.Rows(0).Item("IntRate"), "#0.00")

            If Trim(XRateType) <> "FIXED" Then
                If Math.Round(SumInt, 2) = 0 Then
                    MIntRate = Trim(XRateType)
                Else
                    If SumInt >= 0 Then
                        MIntRate = Trim(XRateType) + " + " & TmpVal
                    Else
                        MIntRate = Trim(XRateType) + " - " & Trim(Mid(TmpVal, 2, 5))
                    End If
                End If
            Else
                MIntRate = IntRate
            End If

            cSql = "Update pPaymentMain set ContMINT = '" & MIntRate & "', ContIntRate = '" & IntRate & "', FirstPrint = 'N'  " _
                         & " Where CounterRef = '" & SCounterRef & "' And ConID = '" & asConID & "'  "   ' And isnull(FirstPrint,'') <> 'N'  
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Next

    End Sub

    Public Function GenerateIRRNew(asConID As String, asLoanAmt As Double) As Double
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
            GenerateIRRNew = CalIRR
            'MsgBox("IRR = " & cal)
        Else
            GenerateIRRNew = 0
        End If
        Return GenerateIRRNew

    End Function

    Public Sub GenEIRPayment(ConID As String, asCall As String)
        Dim NoDay As Integer = 0
        Dim DayCal As Integer = 0
        Dim PayPNo As Integer = 0
        Dim TmpDate As String = ""
        Dim TmpDate2 As String = ""
        Dim LoanAmount As String = ""
        Dim CurIntRate As Double = 0
        Dim MonINT As Double = 0
        Dim Principle As Double = 0
        Dim AccruINT As Double = 0
        Dim PlanINT As Double = 0
        Dim PayLOAN As Double = 0
        Dim PlanPayment As Double = 0
        Dim FirstDate As String = ""
        Dim FirstMonth As String = ""
        Dim FirstPay As String = ""
        Dim dDate1 As Date

        cSql = "Select  *  from pAppContract  where ConID = '" & ConID & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            LoanAmount = IIf(IsDBNull(dt1.Rows(0).Item("LoanAmount")), 0, dt1.Rows(0).Item("LoanAmount"))
            dDate1 = CDate(dt1.Rows(0).Item("FirstPayDate"))
            FirstPay = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Delete pAppIntEIRPay  Where ConID='" & ConID & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into pAppIntEIRPay  Select ConID,PayPno,CalDate,CalDate,PayAmtPlan,PayAmtPlan," _
               & "substring(CalDate,5,2)+'-'+substring(CalDate,1,4)as pFor,IntDEC+IntBAL,PrincDEC,DayCal,IntRate,0,0,0,IntDEC+IntBAL,PrincDEC " _
               & "FROM pAppIntCalulate  Where ConID = '" & ConID & "' And MonEnd = 'M' order by DayNo "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select CalDate,IntRate From pAppIntCalulate Where  ConID='" & ConID & "' And DayNo = 1 "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            FirstDate = dt1.Rows(0).Item("CalDate")
            CurIntRate = IIf(IsDBNull(dt1.Rows(0).Item("IntRate")), 0, dt1.Rows(0).Item("IntRate"))
        End If

        cSql = "Select mEnDate From mCarlendarDate Where mType = 'M' And  mEnDate > '" & FirstDate & "' And " _
                & "mEnDate < (Select MIN(CalDate) as CDate From pAppIntCalulate Where ConID = '" & ConID & "' And MonEnd = 'M' ) "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then FirstMonth = dt1.Rows(0).Item("mEnDate")

        cSql = "Insert into pAppIntEIRPay (ConID, PNo, CalDate, PayDate, PlanAmount, PayAmount, PaidFor, PlanINT, PlanPRINC, " _
                & "NoDays, IntRate, MonINT, AccruINT, Principle, PayINT, PayPRINC ) Values ( '" & ConID & "' ,-1, '" & FirstDate & "'," _
                & "'" & FirstDate & "',0,0,'',0,0,0,0,0,0," & LoanAmount & ",0,0)"
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        TmpDate = GetYear(Mid(FirstDate, 1, 4)) & "-" & Mid(FirstDate, 5, 2) & "-" & Mid(FirstDate, 7, 2)
        TmpDate2 = GetYear(Mid(FirstMonth, 1, 4)) & "-" & Mid(FirstMonth, 5, 2) & "-" & Mid(FirstMonth, 7, 2)
        DayCal = DateDiff("d", TmpDate, TmpDate2) + 1

        TmpDate2 = Mid(FirstMonth, 5, 2) & "-" & Mid(FirstMonth, 1, 4)

        cSql = "Insert into pAppIntEIRPay (ConID, PNo, CalDate, PayDate, PlanAmount, PayAmount, PaidFor, PlanINT, PlanPRINC, " _
                & "NoDays, IntRate, MonINT, AccruINT, Principle, PayINT, PayPRINC) Values ( '" & ConID & "' ,0, '" & FirstMonth & "'," _
                & "'" & FirstMonth & "',0,0,'" & TmpDate2 & "',0,0," & DayCal & "," & CurIntRate & ",0,0," & LoanAmount & ",0,0)"
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If FirstMonth <> FirstPay Then
            TmpDate = GetYear(Mid(FirstMonth, 1, 4)) & "-" & Mid(FirstMonth, 5, 2) & "-" & Mid(FirstMonth, 7, 2)
            TmpDate2 = GetYear(Mid(FirstPay, 1, 4)) & "-" & Mid(FirstPay, 5, 2) & "-" & Mid(FirstPay, 7, 2)
            NoDay = DateDiff("d", TmpDate, TmpDate2)

            cSql = "Update pAppIntEIRPay Set  NoDays = " & NoDay & "  Where ConID = '" & ConID & "' And CalDate = '" & FirstPay & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        cSql = "Delete Tmp_IntEIRPay  where ConID = '" & ConID & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = " Insert into Tmp_IntEIRPay Select  *  from pAppIntEIRPay  where ConID = '" & ConID & "' Order by PNo  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select  *  from Tmp_IntEIRPay  where ConID = '" & ConID & "'  Order by PNo"
        dt1 = modCommon.GetExecuteDataTable1(cSql)

        For i = 0 To dt1.Rows.Count - 1

            PayPNo = IIf(IsDBNull(dt1.Rows(i).Item("PNo")), 0, dt1.Rows(i).Item("PNo"))
            TmpDate = IIf(IsDBNull(dt1.Rows(i).Item("CalDate")), "", dt1.Rows(i).Item("CalDate"))
            PlanPayment = IIf(IsDBNull(dt1.Rows(i).Item("PlanAmount")), 0, dt1.Rows(i).Item("PlanAmount"))
            PlanINT = IIf(IsDBNull(dt1.Rows(i).Item("PlanINT")), 0, dt1.Rows(i).Item("PlanINT"))
            CurIntRate = IIf(IsDBNull(dt1.Rows(i).Item("IntRate")), 0, dt1.Rows(i).Item("IntRate"))
            DayNo = IIf(IsDBNull(dt1.Rows(i).Item("NoDays")), 0, dt1.Rows(i).Item("NoDays"))

            If i = 0 Then
                LoanAmount = IIf(IsDBNull(dt1.Rows(i).Item("Principle")), 0, dt1.Rows(i).Item("Principle"))
                AccruINT = 0 : MonINT = 0
            Else

                MonINT = LoanAmount * CurIntRate / (365 * 100) * DayNo
                PayLOAN = 0

                If PlanPayment = 0 Then
                    AccruINT = MonINT
                Else
                    AccruINT = PlanPayment - PlanINT
                    If AccruINT < 0 Then
                        AccruINT = AccruINT * -1
                    Else
                        AccruINT = 0
                        PayLOAN = PlanPayment - PlanINT
                    End If
                End If

                LoanAmount = LoanAmount - PayLOAN

                cSql = "Update Tmp_IntEIRPay Set  MonINT = " & MonINT & ", AccruINT = " & AccruINT & "," _
                       & " Principle = " & LoanAmount & "  Where ConID = '" & ConID & "' And PNo = " & PayPNo & "   "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

        Next

        cSql = "Delete pAppIntEIRPay  where ConID = '" & ConID & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = " Insert into pAppIntEIRPay Select  *  from Tmp_IntEIRPay  where ConID = '" & ConID & "' Order by PNo  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete Tmp_IntEIRPay  where ConID = '" & ConID & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub GenEIRAccrue(ConID As String, asCall As String)
        Dim DayCal As Integer = 0
        Dim MonFlag As String = ""
        Dim LoanAmount As String = ""
        Dim IntINC As Double = 0
        Dim DeferINT As Double = 0
        Dim CashFlow As Double = 0
        Dim NetBAL As Double = 0
        Dim AccruINT As Double = 0
        Dim OutSBal As Double = 0
        Dim IRRRate As Double = 0
        Dim PlanPayment As Double = 0
        Dim PayINT As Double = 0
        Dim PayLOAN As Double = 0
        Dim FirstDate As String = ""
        Dim LastPayPrinc As Double = 0
        Dim LoanInterest As Double = 0
        Dim SumCashFlow As Double = 0
        Dim LastPayInt As Double = 0
        Dim MaxDay As Integer = 0

        cSql = "Select  *  from pAppContract  where ConID = '" & ConID & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            LoanAmount = IIf(IsDBNull(dt1.Rows(0).Item("LoanAmount")), 0, dt1.Rows(0).Item("LoanAmount"))
            IRRRate = IIf(IsDBNull(dt1.Rows(0).Item("EIRRate")), 0, dt1.Rows(0).Item("EIRRate"))
        End If

        cSql = "Select  CalDate  from pAppIntCalulate_Hist  where ConID = '" & ConID & "' And DayNo = 1 And AppSeq = 0  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then FirstDate = IIf(IsDBNull(dt1.Rows(0).Item("CalDate")), "", dt1.Rows(0).Item("CalDate"))

        cSql = "Select  Sum(PayAmtPlan) as PAmt  from pAppIntCalulate_Hist  " _
                 & " where ConID = '" & ConID & "' And MonEnd in ('M','X')  And AppSeq = 0 "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then SumCashFlow = IIf(IsDBNull(dt1.Rows(0).Item("PAmt")), 0, dt1.Rows(0).Item("PAmt"))

        LoanInterest = SumCashFlow - LoanAmount

        cSql = "Delete pAppIntEIRCal  Where ConID='" & ConID & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into pAppIntEIRCal (ConID, CalDate, DayNo, MonEnd, PlanINT, EIRRate, NetCashFlow, IntINC," _
                & "PayINT, PayLOAN, DeferRev, CashFlow, NetBalance, AccruINT, OutsLOAN)  values ('" & ConID & "'," _
                & "'" & FirstDate & "',1,'',0," & IRRRate & "," & LoanAmount * -1 & ",0,0,0," & LoanInterest & "," _
                & "" & SumCashFlow & "," & LoanAmount & ",0," & LoanAmount & ") "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into pAppIntEIRCal (ConID, DayNo, CalDate, MonEnd, PlanINT, NetCashFlow ) " _
              & "SELECT  ConID, DayNo+1, CalDate, MonEnd, IntDEC,  PayAmtPlan " _
              & "FROM   pAppIntCalulate_Hist where ConID = '" & ConID & "' And AppSeq = 0 order by dayno"
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select DayNo, NetCashFlow, PlanINT from pAppIntEIRCal Where ConID ='" & ConID & "' " _
              & " And DayNo = (select Max(DayNo) from pAppIntEIRCal Where ConID ='" & ConID & "')"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            LastPayPrinc = IIf(IsDBNull(dt1.Rows(0).Item("NetCashFlow")), 0, dt1.Rows(0).Item("NetCashFlow"))
            LastPayInt = IIf(IsDBNull(dt1.Rows(0).Item("PlanINT")), 0, dt1.Rows(0).Item("PlanINT"))
            DayNo = IIf(IsDBNull(dt1.Rows(0).Item("DayNo")), 0, dt1.Rows(0).Item("DayNo"))
        End If

        cSql = "Update pAppIntEIRCal  Set NetCashFlow = " & LastPayPrinc & ", PlanINT = " & LastPayInt & ", MonEnd = 'M'  " _
                & "Where ConID='" & ConID & "' And Dayno = " & DayNo - 1 & " "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete pAppIntEIRCal  Where ConID='" & ConID & "' And Dayno = " & DayNo & " "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update pAppIntEIRCal  Set EIRRate = " & IRRRate & " Where ConID='" & ConID & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select  *  from pAppIntEIRCal  where ConID = '" & ConID & "' And DayNo = 1 "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            LoanAmount = dt1.Rows(0).Item("OutsLOAN")
            IRRRate = dt1.Rows(0).Item("EIRRate")
            DeferINT = dt1.Rows(0).Item("DeferRev")
            CashFlow = dt1.Rows(0).Item("CashFlow")
            NetBAL = dt1.Rows(0).Item("NetBalance")
            OutSBal = dt1.Rows(0).Item("OutsLOAN")
        End If

        cSql = "Delete Tmp_IntEIRCal  where ConID = '" & ConID & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = " Insert into Tmp_IntEIRCal Select  *  from pAppIntEIRCal  where ConID = '" & ConID & "' Order by DayNo  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        MaxDay = 0
        cSql = "Select  *  from Tmp_IntEIRCal  where ConID = '" & ConID & "' And DayNo > 1 Order by DayNo"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then MaxDay = dt1.Rows.Count + 1

        For i = 0 To dt1.Rows.Count - 1

            PayLOAN = 0
            DayCal = IIf(IsDBNull(dt1.Rows(i).Item("DayNo")), 0, dt1.Rows(i).Item("DayNo"))
            PlanPayment = IIf(IsDBNull(dt1.Rows(i).Item("NetCashFlow")), 0, dt1.Rows(i).Item("NetCashFlow"))
            MonFlag = IIf(IsDBNull(dt1.Rows(i).Item("MonEnd")), "", dt1.Rows(i).Item("MonEnd"))

            IntINC = IRRRate * NetBAL

            DeferINT = DeferINT - IntINC

            If MonFlag = "M" Then
                PayINT = AccruINT + IntINC
                PayLOAN = PlanPayment - PayINT
                CashFlow = CashFlow - PlanPayment
                If PayLOAN < 0 Then
                    AccruINT = PayLOAN * -1
                    PayLOAN = 0
                Else
                    AccruINT = 0
                End If
            Else
                AccruINT = AccruINT + IntINC
                CashFlow = CashFlow
                PayLOAN = 0
            End If

            OutSBal = OutSBal - PayLOAN
            NetBAL = CashFlow - DeferINT

            cSql = "Update Tmp_IntEIRCal Set  IntINC = " & IntINC & ", PayINT = " & PayINT & ",PayLOAN = " & PayLOAN & "," _
                   & " DeferRev = " & DeferINT & ", CashFlow = " & CashFlow & ",NetBalance = " & NetBAL & ",AccruINT = " & AccruINT & ", " _
                   & " OutsLOAN = " & OutSBal & "  Where ConID = '" & ConID & "' And DayNo = " & DayCal & "   "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            If MonFlag = "M" Then PayINT = 0 : PayLOAN = 0

        Next

        cSql = "Update Tmp_IntEIRCal Set  DeferRev = 0, CashFlow = 0 ,NetBalance =0 ,AccruINT = 0, " _
                   & " OutsLOAN = 0  Where ConID = '" & ConID & "' And DayNo = " & MaxDay & "   "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete pAppIntEIRCal  where ConID = '" & ConID & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = " Insert into pAppIntEIRCal Select  *  from Tmp_IntEIRCal  where ConID = '" & ConID & "' Order by DayNo  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete Tmp_IntEIRCal  where ConID = '" & ConID & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub GenerateCardPenalty(ConID As String, DefaultDate As String)

        Dim TmpDate As String = ""
        Dim TmpDate2 As String = ""
        Dim PrincipleAmt As Double = 0
        Dim IntAmt As Double = 0
        Dim IntBF As Double = 0
        Dim AccumAmt As Double = 0
        Dim SumPrincInt As Double = 0
        Dim PenaltyRate As Double = 0
        Dim MaxNo As Integer = 0
        Dim i As Integer = 0

        cSql = "select * from mControl where sysdesc1= 'LOAN' and sysdesc2= 'Penalty' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then PenaltyRate = CDec(ChkNumber(dt1.Rows(0).Item("sysvalue")))

        cSql = "select  Max(KeySeq) as MaxSeq from pAppIntCalBackup  where ConID = '" & ConID & "' And  DayNo  = 1  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then MaxNo = IIf(IsDBNull(dt1.Rows(0).Item("MaxSeq")), 0, dt1.Rows(0).Item("MaxSeq"))
        MaxNo = MaxNo + 1

        cSql = "insert into pAppIntCalBackup select Appid,MaxNo,* from pAppIntCalulate Where ConID = '" & ConID & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update  pAppIntCalulate Set IntRate = " & PenaltyRate & " Where ConID = '" & ConID & "' And Caldate > = '" & DefaultDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        TmpDate = GetYear(Mid(DefaultDate, 1, 4)) & "-" & Mid(DefaultDate, 5, 2) & "-" & Mid(DefaultDate, 7, 2)
        TmpDate2 = DateAdd("d", -1, TmpDate).ToString("yyyyMMdd", engDateFormat)

        cSql = "select  * from pAppIntCalulate  where ConID = '" & ConID & "' And Caldate  = '" & TmpDate2 & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then IntBF = IIf(IsDBNull(dt1.Rows(0).Item("IntBAL")), 0, dt1.Rows(0).Item("IntBAL"))

        cSql = "select  * from pAppIntCalulate  where ConID = '" & ConID & "' And Caldate  = '" & DefaultDate & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then PrincipleAmt = IIf(IsDBNull(dt1.Rows(0).Item("Principle")), 0, dt1.Rows(0).Item("Principle"))

        IntAmt = Math.Round(PrincipleAmt * PenaltyRate / 365, 6)

        ' IntBF = AccumInt (Day-1), IntBal = AccumInt,  SumAmt =SumPrincInt, IntAmt = IntINC
        cSql = "select  * from pAppIntCalulate  where ConID = '" & ConID & "' And Caldate  >= '" & DefaultDate & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt1.Rows.Count - 1


        Next

    End Sub

    Public Sub GenerateLegalOuts(ConID As String, asMonDate As String, ViewType As String)
        Dim AppID As String = ""
        Dim LoanMonth As Integer = 0
        Dim TmpDate As String = ""
        Dim cToDate As String = ""
        Dim cRecalDate As String = ""
        Dim PrincipleAmt As Double = 0
        Dim PeriodAmt As Double = 0
        Dim IntRate As Double = 0
        Dim DefaultDate As String = ""
        Dim DefaultDay As Integer = 0
        Dim DefaultPeriod As Integer = 0
        Dim DefaultPrinc As Double = 0
        Dim DefaultIntAmt As Double = 0
        Dim LoanAmt As Double = 0
        Dim CIFNo As String = ""
        Dim StartDate As String = ""
        Dim RateType As String = ""
        Dim RateSpread As Double = 0
        Dim PenaltyRate As Double = 0
        Dim RunDate = GetDateNow("YMD")
        Dim dDate1 As Date
        Dim LastPayDate As String = ""
        Dim NotPayPNo As String = ""
        Dim TmpNo1 As Integer = 0
        Dim TmpNo2 As Integer = 0
        Dim FoundRec As String = ""
        Dim AccruedInterest As Double = 0
        Dim TmpOut As Double = 0
        Dim PayType As String = ""
        Dim CurIntRate As Double = 0

        cSql = "Select  Sum(IntBAL) as PAmt   From pAppOutIntCAL " _
                & "Where  MonYear = '" & asMonDate & "' And  ConID = '" & ConID & "'   "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then TmpOut = IIf(IsDBNull(dt1.Rows(0).Item("PAmt")), 0, dt1.Rows(0).Item("PAmt"))

        cSql = "Select IntRate  From pAppIntCalulate " _
                        & "Where ConID = '" & Trim(ConID) & "'  And  CalDate = '" & asMonDate & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then CurIntRate = IIf(IsDBNull(dt1.Rows(0).Item("IntRate")), 0, dt1.Rows(0).Item("IntRate"))

        cSql = "UPDATE pAppOutstanding  SET AccrueInterest = '" & TmpOut & "', CurIntRate = '" & CurIntRate & "'  " _
                & " Where ConID = '" & ConID & "' And MonYear = '" & asMonDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "select  * from pAppOutstanding  where ConID = '" & ConID & "' And MonYear = '" & asMonDate & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            PrincipleAmt = dt1.Rows(0).Item("LoanBalance")
            dDate1 = CDate(dt1.Rows(0).Item("LastPayDate"))
            LastPayDate = dDate1.ToString("yyyy/MM/dd", engDateFormat)
            AccruedInterest = IIf(IsDBNull(dt1.Rows(0).Item("AccrueInterest")), 0, dt1.Rows(0).Item("AccrueInterest"))
            TmpOut = IIf(IsDBNull(dt1.Rows(0).Item("LegalInterest")), 0, dt1.Rows(0).Item("LegalInterest"))
            IntRate = dt1.Rows(0).Item("CurIntRate")
            FoundRec = "Y"
        End If

        If FoundRec = "" Then Exit Sub

        If TmpOut = 0 Then
            cSql = "Select  Sum(PrincBAL) as PAmt   From pAppOutIntCAL " _
                & "Where  MonYear = '" & asMonDate & "' And  ConID = '" & ConID & "'   "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then TmpOut = IIf(IsDBNull(dt1.Rows(0).Item("PAmt")), 0, dt1.Rows(0).Item("PAmt"))
        End If

        cSql = "Select Count(distinct(Substring(PDate,1,6))) as NNo  From pAppOutIntCAL  Where ConID = '" & ConID & "' And  MonYear = '" & asMonDate & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            DefaultPeriod = IIf(IsDBNull(dt1.Rows(0).Item("NNo")), asMonDate, dt1.Rows(0).Item("NNo"))
        End If

        cSql = "select * from mControl where sysdesc1= 'LOAN' and sysdesc2= 'Penalty' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then PenaltyRate = CDec(ChkNumber(dt1.Rows(0).Item("sysvalue")))
        If PenaltyRate = 0 Then PenaltyRate = 24

        cSql = "select  * from pAppContract  where ConID = '" & ConID & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            AppID = dt1.Rows(0).Item("AppID")
            CIFNo = dt1.Rows(0).Item("AppCIFNo")
            LoanMonth = dt1.Rows(0).Item("LoanMonth")
            LoanAmt = IIf(IsDBNull(dt1.Rows(0).Item("LoanAmount")), 0, dt1.Rows(0).Item("LoanAmount"))
            dDate1 = CDate(dt1.Rows(0).Item("StartDate"))
            StartDate = dDate1.ToString("yyyy-MM-dd", engDateFormat)
        End If

        cSql = "Select PType  From pAppIntCalulate Where ConID = '" & Trim(ConID) & "' And CalDate = '" & asMonDate & "'   "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then PayType = IIf(IsDBNull(dt1.Rows(0).Item("PType")), "0", dt1.Rows(0).Item("PType"))

        cSql = "select  * from pAppInterestRate  where AppID = '" & AppID & "' And   " _
                & "  FromDate <= '" & asMonDate & "'  And ToDate >= '" & asMonDate & "'     "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            RateType = UCase(dt1.Rows(0).Item("RateType"))
            PeriodAmt = IIf(IsDBNull(dt1.Rows(0).Item("PeriodAmt")), 0, dt1.Rows(0).Item("PeriodAmt"))
            RateSpread = IIf(IsDBNull(dt1.Rows(0).Item("Spread")), 0, dt1.Rows(0).Item("Spread"))
        End If

        If PayType = "1" And DefaultPeriod > 0 And AccruedInterest > 0 Then
            PeriodAmt = Math.Round(AccruedInterest / DefaultPeriod, 2)
        End If

        cSql = "Select Min(FromDate) as NFDate, Max(PDate) as NDate, Min(PDate) as NDate, Max(PayPNo) as MNo, " _
                & "Min(PayPNo) as NNo  From pAppOutIntCAL  Where ConID = '" & ConID & "' And  MonYear = '" & asMonDate & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TmpDate = IIf(IsDBNull(dt1.Rows(0).Item("NFDate")), asMonDate, dt1.Rows(0).Item("NFDate"))
            TmpNo1 = IIf(IsDBNull(dt1.Rows(0).Item("NNo")), 0, dt1.Rows(0).Item("NNo"))
            TmpNo2 = IIf(IsDBNull(dt1.Rows(0).Item("MNo")), 0, dt1.Rows(0).Item("MNo"))
        End If
        If TmpNo1 = 0 And TmpNo2 = 0 Then
            NotPayPNo = ""
        ElseIf TmpNo1 = 0 And TmpNo2 <> 0 Then
            NotPayPNo = Format(TmpNo2, "##0")
        ElseIf TmpNo1 <> 0 And TmpNo2 = 0 Then
            NotPayPNo = Format(TmpNo1, "##0")
        Else
            NotPayPNo = Format(TmpNo1, "##0") & "-" & Format(TmpNo2, "##0")
        End If

        cRecalDate = GetYear(Mid(TmpDate, 1, 4)) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)

        cToDate = GetYear(Mid(asMonDate, 1, 4)) & "-" & Mid(asMonDate, 5, 2) & "-" & Mid(asMonDate, 7, 2)
        DefaultDay = DateDiff("d", cRecalDate, cToDate)

        DefaultPrinc = Math.Round(PeriodAmt * DefaultPeriod, 2)
        DefaultIntAmt = Math.Round(PrincipleAmt * (PenaltyRate - IntRate) * DefaultDay / (100 * 365), 2)
        PrincipleAmt = Math.Round(PrincipleAmt, 2)

        If ViewType = "SAVE" Then
            cSql = "UPDATE pAppOutstanding  SET ExtendDate = '" & NotPayPNo & "' " _
                & " Where ConID = '" & ConID & "' And MonYear = '" & asMonDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Select *  From pLoanBalance  Where ConID = '" & ConID & "'  "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = "Update pLoanBalance Set DateTran = '" & asMonDate & "', LoanBalance = " & PrincipleAmt & ", " _
                    & "DefaultInterest = " & DefaultIntAmt & ",OutstandingBalance = " & TmpOut & ", InterestRate = " & IntRate & ",  " _
                    & "AccruedInterest = " & AccruedInterest & ",PeriodCost = " & DefaultPeriod & ", OverdueDays = " & DefaultDay & ",  " _
                    & "LastPayDate ='" & LastPayDate & "',DefaultDate = '" & DefaultDate & "', CalFromDate =  '" & cRecalDate & "',  " _
                    & "CalToDate ='" & cToDate & "',UpdateDate = '" & RunDate & "', IntType =  '" & RateType & "',PeriodAmount = " & PeriodAmt & ", " _
                    & "IntSpread = " & RateSpread & ", FromPNo = " & TmpNo1 & ", ToPNo = " & TmpNo2 & ",LoanMonth = " & LoanMonth & "  " _
                    & " Where ConID = '" & ConID & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            Else
                cSql = "Insert into pLoanBalance (ConID, DateTran, StartDate, ConStatus, SubStatus, ConCIFNo, LoanAmount, LoanBalance, " _
                    & "LoanMonth,PeriodAmount, DefaultInterest, OutstandingBalance, InterestRate,AccruedInterest,PeriodCost, OverdueDays," _
                    & "LastPayDate, DefaultDate,CalFromDate, CalToDate, LegalStatus,UpdateDate,IntType,IntSpread,FromPNo,ToPNo) values ('" _
                    & ConID & "','" & asMonDate & "','" & StartDate & "','Z','F','" & CIFNo & "'," & LoanAmt & "," _
                    & PrincipleAmt & "," & LoanMonth & "," & PeriodAmt & "," & DefaultIntAmt & "," & TmpOut & "," _
                    & IntRate & ", " & AccruedInterest & "," & DefaultPeriod & "," & DefaultDay & ",'" & LastPayDate & "','" & DefaultDate & "','" _
                    & cRecalDate & "','" & cToDate & "','N','" & RunDate & "','" & RateType & "'," & RateSpread & "," & TmpNo1 & "," & TmpNo2 & ") "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
        ElseIf ViewType = "RECALC" Then
            cSql = "Delete TmpLoanBalance where ConID = '" & ConID & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            cSql = "Insert into TmpLoanBalance (ConID, DateTran, StartDate, ConStatus, SubStatus, ConCIFNo, LoanAmount, LoanBalance, " _
                    & "LoanMonth,PeriodAmount, DefaultInterest, OutstandingBalance, InterestRate,AccruedInterest,PeriodCost, OverdueDays," _
                    & "LastPayDate, DefaultDate,CalFromDate, CalToDate, LegalStatus,UpdateDate,IntType,IntSpread,FromPNo,ToPNo) values ('" _
                    & ConID & "','" & asMonDate & "','" & StartDate & "','Z','F','" & CIFNo & "'," & LoanAmt & "," _
                    & PrincipleAmt & "," & LoanMonth & "," & PeriodAmt & "," & DefaultIntAmt & "," & TmpOut & "," _
                    & IntRate & ", " & AccruedInterest & "," & DefaultPeriod & "," & DefaultDay & ",'" & LastPayDate & "','" & DefaultDate & "','" _
                    & cRecalDate & "','" & cToDate & "','N','" & RunDate & "','" & RateType & "'," & RateSpread & "," & TmpNo1 & "," & TmpNo2 & ") "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Else   '----- Case not Save
            cSql = "Delete TmpLoanBAL where ConID = '" & ConID & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into TmpLoanBAL (ConID, DateTran, StartDate, ConStatus, SubStatus, ConCIFNo, LoanAmount, " _
                & " LoanBalance, LoanMonth,PeriodAmount, DefaultInterest, OutstandingBalance, InterestRate,AccruedInterest," _
                & " PeriodCost, OverdueDays,LastPayDate, DefaultDate,CalFromDate, CalToDate, LegalStatus, UpdateDate,IntType,IntSpread,FromPNo,ToPNo) values ('" _
                & ConID & "','" & asMonDate & "','" & StartDate & "','Z','F','" & CIFNo & "'," & LoanAmt & "," _
                & PrincipleAmt & "," & LoanMonth & "," & PeriodAmt & "," & DefaultIntAmt & "," & TmpOut & "," _
                & IntRate & "," & AccruedInterest & "," & DefaultPeriod & "," & DefaultDay & ",'" & LastPayDate & "','" & DefaultDate & "','" _
                & cRecalDate & "','" & cToDate & "','N','" & RunDate & "','" & RateType & "'," & RateSpread & "," & TmpNo1 & "," & TmpNo2 & ") "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

    End Sub

    Public Sub GenerateLegalOutsOLD(ConID As String, AppID As String, LastPayDate As String, AttendDate As String,
                                                         LType As String, ViewType As String)

        Dim LoanMonth As Integer = 0
        Dim TmpDate As String = ""
        Dim TmpDate2 As String = ""
        Dim cToDate As String = ""
        Dim cRecalDate As String = ""
        Dim PrincipleAmt As Double = 0
        Dim PeriodAmt As Double = 0
        Dim IntRate As Double = 0
        Dim DefaultDate As String = ""
        Dim DefaultDay As Integer = 0
        Dim DefaultPeriod As Integer = 0
        Dim DefaultPrinc As Double = 0
        Dim DefaultIntAmt As Double = 0
        Dim LoanAmt As Double = 0
        Dim CIFNo As String = ""
        Dim StartDate As String = ""
        Dim PenaltyRate As Double = 0
        Dim RunDate = GetDateNow("YMD")

        cSql = "select * from mControl where sysdesc1= 'LOAN' and sysdesc2= 'Penalty' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then PenaltyRate = CDec(ChkNumber(dt1.Rows(0).Item("sysvalue")))

        cSql = "select  * from pAppContract  where AppID = '" & AppID & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            CIFNo = dt1.Rows(0).Item("AppCIFNo")
            LoanMonth = dt1.Rows(0).Item("LoanMonth")
            LoanAmt = IIf(IsDBNull(dt1.Rows(0).Item("LoanAmount")), 0, dt1.Rows(0).Item("LoanAmount"))
            TmpDate = IIf(IsDBNull(dt1.Rows(0).Item("StartDate")), "", dt1.Rows(0).Item("StartDate"))
            If TmpDate <> "" Then StartDate = Mid(TmpDate, 7, 4) & "-" & Mid(TmpDate, 4, 2) & "-" & Mid(TmpDate, 1, 2)
        End If

        cSql = "select  * from pAppInterestRate  where AppID = '" & AppID & "' And  SeqNo  = 1  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            IntRate = dt1.Rows(0).Item("IntRate")
            PeriodAmt = IIf(IsDBNull(dt1.Rows(0).Item("PeriodAmt")), 0, dt1.Rows(0).Item("PeriodAmt"))
        End If

        TmpDate = GetYear(Mid(AttendDate, 1, 4)) & "-" & Mid(AttendDate, 5, 2) & "-" & Mid(AttendDate, 7, 2)
        TmpDate2 = DateAdd("m", -1, TmpDate).ToString("yyyyMMdd", engDateFormat)
        TmpDate = MonthEndDate(Mid(TmpDate2, 1, 6))
        cToDate = GetYear(Mid(TmpDate2, 1, 4)) & "-" & Mid(TmpDate2, 5, 2) & "-" & TmpDate

        TmpDate2 = GetYear(Mid(LastPayDate, 1, 4)) & "-" & Mid(LastPayDate, 5, 2) & "-" & Mid(LastPayDate, 7, 2)
        TmpDate = DateAdd("m", 2, TmpDate2).ToString("yyyyMMdd", engDateFormat)
        DefaultDate = GetYear(Mid(TmpDate, 1, 4)) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
        TmpDate = DateAdd("m", 1, TmpDate2).ToString("yyyyMMdd", engDateFormat)
        cRecalDate = GetYear(Mid(TmpDate, 1, 4)) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)

        DefaultDay = DateDiff("d", cRecalDate, cToDate)  'DateDiff("d", DefaultDate, cToDate)
        DefaultPeriod = DateDiff("m", cRecalDate, cToDate) + 1

        TmpDate2 = Mid(DefaultDate, 1, 4) & Mid(DefaultDate, 6, 2) & Mid(DefaultDate, 9, 2)
        cSql = "select  * from pPaymentMain  where ConID = '" & ConID & "' And PayDate = '" & TmpDate2 & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then PrincipleAmt = dt1.Rows(0).Item("Principle")

        DefaultPrinc = Math.Round(PeriodAmt * DefaultPeriod, 2)
        DefaultIntAmt = Math.Round(PrincipleAmt * (PenaltyRate - IntRate) * DefaultDay / (100 * 365), 2)
        PrincipleAmt = Math.Round(PrincipleAmt, 2)

        TmpDate2 = Mid(LastPayDate, 1, 4) & "/" & Mid(LastPayDate, 5, 2) & "/" & Mid(LastPayDate, 7, 2)


        If ViewType = "SAVE" Then
            cSql = "Delete pLoanBalance where ConID = '" & ConID & "' And DateTran = '" & AttendDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into pLoanBalance (ConID, DateTran, StartDate, ConStatus, SubStatus, ConCIFNo, LoanAmount, " _
                    & " LoanBalance, LoanMonth,PeriodAmount, DefaultInterest, OutstandingBalance, InterestRate,AccruedInterest," _
                    & " PeriodCost, OverdueDays,LastPayDate, DefaultDate,CalFromDate, CalToDate, LegalStatus, UpdateDate) values ('" _
                    & ConID & "','" & AttendDate & "','" & StartDate & "','Z','" & LType & "','" & CIFNo & "'," & LoanAmt & "," _
                    & PrincipleAmt & "," & LoanMonth & "," & PeriodAmt & "," & DefaultIntAmt & "," & DefaultPrinc & "," _
                    & IntRate & ",0," & DefaultPeriod & "," & DefaultDay & ",'" & TmpDate2 & "','" & DefaultDate & "','" _
                    & cRecalDate & "','" & cToDate & "','W','" & RunDate & "') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            cSql = "Delete TmpLoanBAL where ConID = '" & ConID & "' And DateTran = '" & AttendDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into TmpLoanBAL (ConID, DateTran, StartDate, ConStatus, SubStatus, ConCIFNo, LoanAmount, " _
                    & " LoanBalance, LoanMonth,PeriodAmount, DefaultInterest, OutstandingBalance, InterestRate,AccruedInterest," _
                    & " PeriodCost, OverdueDays,LastPayDate, DefaultDate,CalFromDate, CalToDate, LegalStatus, UpdateDate) values ('" _
                    & ConID & "','" & AttendDate & "','" & StartDate & "','Z','" & LType & "','" & CIFNo & "'," & LoanAmt & "," _
                    & PrincipleAmt & "," & LoanMonth & "," & PeriodAmt & "," & DefaultIntAmt & "," & DefaultPrinc & "," _
                    & IntRate & ",0," & DefaultPeriod & "," & DefaultDay & ",'" & TmpDate2 & "','" & DefaultDate & "','" _
                    & cRecalDate & "','" & cToDate & "','W','" & RunDate & "') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

    End Sub

    Public Sub GenerateLegal(GenDate As String)
        Dim ConID As String = ""
        Dim AppID As String = ""
        Dim LoanMonth As Integer = 0
        Dim TmpDate As String = ""
        Dim TmpDate2 As String = ""
        Dim LastPayDate As String = ""
        Dim cToDate As String = ""
        Dim cRecalDate As String = ""
        Dim PrincipleAmt As Double = 0
        Dim PeriodAmt As Double = 0
        Dim IntRate As Double = 0
        Dim DefaultDate As String = ""
        Dim DefaultDay As Integer = 0
        Dim DefaultPeriod As Integer = 0
        Dim DefaultPrinc As Double = 0
        Dim DefaultIntAmt As Double = 0
        Dim LoanAmt As Double = 0
        Dim CIFNo As String = ""
        Dim StartDate As String = ""
        Dim PenaltyRate As Double = 0
        Dim RunDate = GetDateNow("YMD")
        Dim AFlag As String = ""
        Dim dtC As New DataTable

        cSql = "select * from mControl where sysdesc1= 'LOAN' and sysdesc2= 'Penalty' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then PenaltyRate = CDec(ChkNumber(dt1.Rows(0).Item("sysvalue")))

        cSql = "Select  * from pAppContract  Where Substring(ConID,1,2) <> 'RP' And ConStatus not in ('T','C')  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt1.Rows.Count - 1
            AppID = dt1.Rows(i).Item("AppID")
            ConID = dt1.Rows(i).Item("ConID")
            CIFNo = dt1.Rows(i).Item("AppCIFNo")
            LoanMonth = dt1.Rows(i).Item("LoanMonth")
            LoanAmt = IIf(IsDBNull(dt1.Rows(i).Item("LoanAmount")), 0, dt1.Rows(i).Item("LoanAmount"))
            PrincipleAmt = IIf(IsDBNull(dt1.Rows(i).Item("LoanBalance")), 0, dt1.Rows(i).Item("LoanBalance"))
            TmpDate = IIf(IsDBNull(dt1.Rows(i).Item("StartDate")), "", dt1.Rows(i).Item("StartDate"))
            If TmpDate <> "" Then StartDate = Mid(TmpDate, 7, 4) & "-" & Mid(TmpDate, 4, 2) & "-" & Mid(TmpDate, 1, 2)

            Dim dDate1 As Date = CDate(dt2.Rows(0).Item("LastPayDate"))
            LastPayDate = dDate1.ToString("yyyyMMdd", engDateFormat)

            cRecalDate = GetYear(Mid(LastPayDate, 1, 4)) & "-" & Mid(LastPayDate, 5, 2) & "-" & Mid(LastPayDate, 7, 2)
            cToDate = GetYear(Mid(GenDate, 1, 4)) & "-" & Mid(GenDate, 5, 2) & "-" & Mid(GenDate, 7, 2)

            DefaultDay = DateDiff("d", cRecalDate, cToDate)
            DefaultPeriod = DateDiff("m", cRecalDate, cToDate)

            cSql = "Select  Min(CalDate) as CDate from pAppIntCalculate  where AppID = '" & AppID & "' And MonEnd = 'M' And PayFlag <> 'F' "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then TmpDate = dtC.Rows(0).Item("CDate")

            TmpDate2 = GetYear(Mid(TmpDate, 1, 4)) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
            DefaultDate = DateAdd("d", 5, TmpDate2).ToString("yyyyMMdd", engDateFormat)
            AFlag = "N"

            If Mid(ConID, 1, 1) = "M" Then
                If GenDate > DefaultDate Then AFlag = "Y"
            ElseIf Mid(ConID, 1, 1) = "M" Then
                If DefaultPeriod > 2 Then AFlag = "Y"
            End If

            If AFlag = "Y" Then

                cSql = "select  * from pAppInterestRate  where AppID = '" & AppID & "' And  SeqNo  = 1  "
                dtC = modCommon.GetExecuteDataTable1(cSql)
                If dtC.Rows.Count > 0 Then
                    IntRate = dtC.Rows(0).Item("IntRate")
                    PeriodAmt = IIf(IsDBNull(dtC.Rows(0).Item("PeriodAmt")), 0, dtC.Rows(0).Item("PeriodAmt"))
                End If

                DefaultPrinc = Math.Round(PeriodAmt * DefaultPeriod, 2)
                DefaultIntAmt = Math.Round(PrincipleAmt * (PenaltyRate - IntRate) * DefaultDay / (100 * 365), 2)
                PrincipleAmt = Math.Round(PrincipleAmt, 2)

                cSql = "Delete pLoanBalance where ConID = '" & ConID & "' And DateTran = '" & GenDate & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                cSql = "Insert into pLoanBalance (ConID, DateTran, StartDate, ConStatus, SubStatus, ConCIFNo, LoanAmount, " _
                        & " LoanBalance, LoanMonth,PeriodAmount, DefaultInterest, OutstandingBalance, InterestRate,AccruedInterest," _
                        & " PeriodCost, OverdueDays,LastPayDate, DefaultDate,CalFromDate, CalToDate, LegalStatus, UpdateDate) values ('" _
                        & ConID & "','" & GenDate & "','" & StartDate & "','Z','L','" & CIFNo & "'," & LoanAmt & "," _
                        & PrincipleAmt & "," & LoanMonth & "," & PeriodAmt & "," & DefaultIntAmt & "," & DefaultPrinc & "," _
                        & IntRate & ",0," & DefaultPeriod & "," & DefaultDay & ",'" & LastPayDate & "','" & DefaultDate & "','" _
                        & cRecalDate & "','" & cToDate & "','W','" & RunDate & "') "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            End If

        Next

    End Sub

    Public Sub UpdateTmpPending(ConID As String, asCounter As String)
        Dim IntPending As Double = 0
        Dim IntBal As Double = 0
        Dim DayInt As Double = 0
        Dim PaidINT As Double = 0
        Dim NoDay As Double = 0
        Dim NoDayInt As Integer = 0
        Dim FDate As String = ""
        Dim PDate As String = ""
        Dim TmpDate As String = ""
        Dim TmpVal As String = ""
        Dim TmpVal1 As String = ""
        Dim TmpFrom As String = ""
        Dim TmpA As String = ""
        Dim TmpB As String = ""
        Dim PendRef As String = ""
        Dim CalIntAmt As Double = 0
        Dim FirstFrom As String = ""
        Dim PrevIntBAL As Double = 0

        cSql = "Select * From  Tmp_IntPending Where ConID='" & ConID & "' And  RecStatus Not in ('F','Z')  Order by CalDate,PDate "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count <= 0 Then Exit Sub
        For i = 0 To dt2.Rows.Count - 1
            IntPending = IIf(IsDBNull(dt2.Rows(i).Item("IntPending")), 0, dt2.Rows(i).Item("IntPending"))
            IntBal = IIf(IsDBNull(dt2.Rows(i).Item("IntBal")), 0, dt2.Rows(i).Item("IntBal"))
            FDate = IIf(IsDBNull(dt2.Rows(i).Item("FromDate")), "", dt2.Rows(i).Item("FromDate"))
            PDate = IIf(IsDBNull(dt2.Rows(i).Item("PDate")), "", dt2.Rows(i).Item("PDate"))
            PendRef = IIf(IsDBNull(dt2.Rows(i).Item("PendRefer")), "", dt2.Rows(i).Item("PendRefer"))
            DayInt = IIf(IsDBNull(dt2.Rows(i).Item("DayIntINC")), 0, dt2.Rows(i).Item("DayIntINC"))
            FirstFrom = IIf(IsDBNull(dt2.Rows(i).Item("FromCal")), "", dt2.Rows(i).Item("FromCal"))
            PrevIntBAL = IIf(IsDBNull(dt2.Rows(i).Item("IntBalance")), 0, dt2.Rows(i).Item("IntBalance"))

            If IntBal = IntPending Then

                cSql = "Update Tmp_IntPending Set RecStatus = 'A'  Where ConID='" & ConID & "' And CounterRef = '" & asCounter & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            Else   ' IntBal <> IntPending 

                cSql = "Select *  From  pPaymentPending_Hist  Where ConID='" & ConID & "'  And  PendRefer = '" & PendRef & "' And  CounterRef <> '" & asCounter & "'   "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then
                    'TmpVal = IIf(IsDBNull(dt3.Rows(0).Item("FromDate")), "", dt3.Rows(0).Item("FromDate"))
                    TmpFrom = IIf(IsDBNull(dt3.Rows(0).Item("FromCal")), "", dt3.Rows(0).Item("FromCal"))
                    If Trim(TmpFrom) = "" Then TmpFrom = IIf(IsDBNull(dt3.Rows(0).Item("FromDate")), "", dt3.Rows(0).Item("FromDate"))
                    TmpVal = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))
                End If

                TmpB = "Y"
                If IntBal < DayInt Then
                    If Math.Round(IntBal, 2) <= 0 Then NoDayInt = 0 Else NoDayInt = 1
                    TmpDate = PDate
                Else
                    Dim NoMonDay As Integer = 0
                    Dim NoPaidDay As Integer = 0
                    NoMonDay = MonthEndDate(PDate)

                    If Mid(FDate, 7, 2) = "01" Then
                        NoDay = (IntPending - IntBal) / DayInt
                        NoPaidDay = Math.Round(NoPaidDay, 0)
                        NoDay = IntBal / DayInt
                        NoDayInt = Math.Round(NoDay, 0)
                        If NoPaidDay + NoDayInt > NoMonDay Then
                            NoDayInt = NoDayInt - (NoPaidDay + NoDayInt)
                        End If
                    Else
                        TmpA = Mid(PDate, 1, 6) & MonthEndDate(PDate)
                        If TmpA = PDate Then
                            NoDay = IntBal / DayInt
                        Else
                            NoDay = IntBal / DayInt + 1
                        End If
                        NoDayInt = Int(NoDay)
                    End If

                    TmpA = GetYear(Mid(TmpVal, 1, 4)) & "-" & Mid(TmpVal, 5, 2) & "-" & Mid(TmpVal, 7, 2)
                    TmpDate = DateAdd("d", (NoDayInt * -1), TmpA).ToString("yyyyMMdd", engDateFormat)

                    cSql = "Select *  From  pPaymentMain  Where ConID='" & ConID & "'  And  " _
                            & "CounterRef = (Select Max(CounterRef)  From  pPaymentMain  Where ConID='" & ConID & "' And  CounterRef <> '" & asCounter & "')   "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then

                        TmpVal1 = IIf(IsDBNull(dt3.Rows(0).Item("ExpCode")), "", dt3.Rows(0).Item("ExpCode"))
                        If InStr(TmpVal1, "บางส่วน") > 0 Then FirstFrom = "PART" Else FirstFrom = "FULL"

                        TmpVal1 = IIf(IsDBNull(dt3.Rows(0).Item("ExtraDate")), "", dt3.Rows(0).Item("ExtraDate"))

                        If Trim(TmpVal1) = "" Or Trim(Replace(TmpVal1, "/", "")) = "" Then
                            If FirstFrom = "PART" Then
                                TmpFrom = TmpDate
                            Else
                                TmpVal1 = GetYear(Val(Mid(TmpDate, 1, 4))) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
                                TmpFrom = DateAdd("d", 1, TmpVal1).ToString("yyyyMMdd", engDateFormat)
                            End If

                        Else
                            TmpFrom = IIf(IsDBNull(dt3.Rows(0).Item("ExtraDate")), "", dt3.Rows(0).Item("ExtraDate"))
                        End If
                    End If
                    If Trim(TmpFrom) <> "" Then
                        If InStr(TmpFrom, "/") > 0 Then
                            TmpVal = Date2YMDeng(TmpFrom, "")
                        Else
                            TmpVal = TmpFrom
                        End If
                        If TmpDate <> TmpVal Then TmpDate = TmpVal
                    End If
                End If

                If TmpB = "Y" Then    'Trim(FirstFrom) = ""
                    cSql = "Update Tmp_IntPending Set RecStatus = 'A', FromDate = '" & TmpDate & "', CalDay = " & NoDayInt & ", FromCal = '" & FDate & "'   " _
                                   & " Where ConID='" & ConID & "' And CounterRef = '" & asCounter & "' And PendRefer = '" & PendRef & "'  "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                Else
                    cSql = "Update Tmp_IntPending Set RecStatus = 'A', FromDate = '" & TmpDate & "', CalDay = " & NoDayInt & "  " _
                                   & " Where ConID='" & ConID & "' And CounterRef = '" & asCounter & "' And PendRefer = '" & PendRef & "'  "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If

            End If
        Next

    End Sub

    Public Sub GenPendingLoopRP(SelectID As String, DateTo As String, DateFrom As String, asCall As String,
                                                           asRefer As String, asCalDate As String)

        Dim CalDateTo As String = GetYear(Mid(DateTo, 1, 4)) & "-" & Mid(DateTo, 5, 2) & "-" & Mid(DateTo, 7, 2)
        Dim DayNo As Integer = 0
        Dim GetDayNo As Integer = 0
        Dim TmpDate As String = ""
        Dim CalDateFrom As String = ""
        Dim PlanPrinc As Double = 0
        Dim PrincBal As Double = 0
        Dim IntBalance As Double = 0
        Dim CalInt As Double = 0
        Dim CalPrinc As Double = 0
        Dim PenRefer As String = 0
        Dim PaidType As String = 0
        Dim DayFlag As String = ""
        Dim RecStat As String = ""
        Dim DateStart As String = ""
        Dim PendFlag As String = ""
        Dim CntRate As Integer = 0
        Dim CntPrinc As Integer = 0
        Dim CurrPno As Integer = 0
        Dim pType As String = ""
        Dim PlanAmt As Double = 0
        Dim CFirstDate As String = ""

        cSql = "Select * From  pAppContract Where ConID='" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            PrincBal = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            Dim dDate1 As Date = CDate(dt3.Rows(0).Item("LastIntDate"))   'StartDate
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("FirstPayDate"))   'StartDate
            CFirstDate = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "select  Max(CounterRef) as pRef  From pPaymentMain a Left Outer Join " _
               & " pPaymentCounter b on a.ConID = b.ConID And a.CounterRef = b.PayRefNo " _
               & "Where a.ConID='" & SelectID & "'  And CounterRef <  '" & asRefer & "' And Substring(PayPurpose,1,1) <> '6'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt3.Rows(0).Item("pRef")), "", dt3.Rows(0).Item("pRef"))

        Dim LastPurpose As String = ""
        Dim MaxPenDate As String = ""
        cSql = "select  * From pPaymentCounter  Where ConID='" & SelectID & "'  And PayRefNo =  '" & TmpDate & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then LastPurpose = IIf(IsDBNull(dt3.Rows(0).Item("PayPurpose")), "", dt3.Rows(0).Item("PayPurpose"))

        cSql = "Select Max(PDate) as DDate From  pPaymentPending Where ConID='" & SelectID & "' And RecStatus Not in ('R','Z')"
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then MaxPenDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

        Dim asCurrDate As String = ""
        Dim asFromDate As String = ""
        Dim CurrIntRate As Double = 0
        Dim PlanInt As Double = 0
        Dim DayIntINC As Double = 0

        cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "' And MonEnd  in('M','X','R')   " _
                       & "  And  CalDate  >= '" & DateFrom & "'  And  CalDate  <= '" & DateTo & "' Order by DayNo "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        For k = 0 To dt2.Rows.Count - 1
            CurrPno = IIf(IsDBNull(dt2.Rows(k).Item("PayPno")), 0, dt2.Rows(k).Item("PayPno"))
            CurrIntRate = dt2.Rows(k).Item("IntRate")
            asCurrDate = dt2.Rows(k).Item("CalDate")
            PlanPrinc = Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("PrincDEC")), 0, dt2.Rows(k).Item("PrincDEC")), 2)
            PlanInt = Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("IntDEC")), 0, dt2.Rows(k).Item("IntDEC")), 2)
            PlanAmt = Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("PayAmtPlan")), 0, dt2.Rows(k).Item("PayAmtPlan")), 2)
            PrincBal = Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("PrincBAL")), 0, dt2.Rows(k).Item("PrincBAL")), 2)
            DayIntINC = IIf(IsDBNull(dt2.Rows(k).Item("IntINC")), 0, dt2.Rows(k).Item("IntINC"))
            PaidType = IIf(IsDBNull(dt2.Rows(0).Item("PType")), "0", dt2.Rows(0).Item("PType"))

            If CurrPno = 0 Then
                cSql = "Select Min(PayPno) as pNo From  pAppIntCalulate " _
                        & " Where ConID='" & SelectID & "' And MonEnd  in('M','X','R')  And  CalDate  > '" & asCurrDate & "'   "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then CurrPno = IIf(IsDBNull(dt3.Rows(0).Item("pNo")), 0, dt3.Rows(0).Item("pNo"))
            End If

            If k = 0 Then
                If Mid(LastPurpose, 1, 1) = "3" Then
                    TmpDate = GetYear(Mid(MaxPenDate, 1, 4)) & "-" & Mid(MaxPenDate, 5, 2) & "-" & Mid(MaxPenDate, 7, 2)
                    DayFlag = DateAdd("d", 1, TmpDate).ToString("yyyyMMdd", engDateFormat)

                    CalDateFrom = GetYear(Mid(DayFlag, 1, 4)) & "-" & Mid(DayFlag, 5, 2) & "-" & Mid(DayFlag, 7, 2)
                    CalDateFrom = GetYear(Mid(asCurrDate, 1, 4)) & "-" & Mid(asCurrDate, 5, 2) & "-" & Mid(asCurrDate, 7, 2)

                    DayNo = DateDiff("d", CalDateFrom, CalDateTo) + 1
                Else
                    DayNo = MonthEndDate(asCurrDate)
                End If

                asFromDate = DateFrom
                CalDateFrom = GetYear(Mid(DateFrom, 1, 4)) & "-" & Mid(DateFrom, 5, 2) & "-" & Mid(DateFrom, 7, 2)
                CalDateTo = GetYear(Mid(asCurrDate, 1, 4)) & "-" & Mid(asCurrDate, 5, 2) & "-" & Mid(asCurrDate, 7, 2)

                DayNo = DateDiff("d", CalDateFrom, CalDateTo) + 1
            Else
                asFromDate = Mid(asCurrDate, 1, 6) & "01"
                DayNo = MonthEndDate(asCurrDate)
            End If

            CalInt = DayIntINC * DayNo

            cSql = "Select Sum(IntINC) as CInt From  pAppIntCalulate Where ConID='" & SelectID & "'    " _
                       & "  And  CalDate  >= '" & asFromDate & "'  And  CalDate  <= '" & asCurrDate & "'  "
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then CalInt = IIf(IsDBNull(dt3.Rows(0).Item("CInt")), 0, dt3.Rows(0).Item("CInt"))

            CalInt = Math.Round(CalInt, 2)
            CalPrinc = 0

            cSql = "Delete pPaymentPending Where ConID = '" & SelectID & "' And pDate = '" & asCurrDate & "' " _
                           & " And Substring(PendRefer,1,2) = 'PD'  And CounterRef = '" & asRefer & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            If Mid(asRefer, 1, 2) = "RC" Or Mid(asRefer, 1, 2) = "RM" Then RecStat = "X" Else RecStat = "A"

            PenRefer = GenVoucherNo("PD", Mid(asCalDate, 1, 4))   'GenPaymentNo("PD", Mid(asCalDate, 1, 4))
            cSql = "Insert into pPaymentPending (PendRefer, ConID, PDate, PNo, RecStatus,PlanPayment, PrincPending, IntPending, " &
                            "PrincBal, IntBal, Principle, IntRate, CalDay, IntBalance, FromDate, CalDate, Flag, CounterRef, DayIntINC) " _
                            & "values ('" & PenRefer & "','" & SelectID & "','" & asCurrDate & "'," & CurrPno & ",'" & RecStat & "'," & PlanAmt & "," _
                            & "" & CalPrinc & ", " & CalInt & "," & CalPrinc & ", " & CalInt & "," & PrincBal & "," & CurrIntRate & "," & DayNo & "," _
                            & "" & IntBalance & ",'" & asFromDate & "','" & asCalDate & "','" & PendFlag & "','" & asRefer & "'," & DayIntINC & ") "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)  ' asFlag to asExpiry

        Next

    End Sub

    Public Sub GenPendingLoopHP(SelectID As String, DateTo As String, DateFrom As String, asCall As String,
                                                           asRefer As String, asCalDate As String)

        Dim CalDateTo As String = GetYear(Mid(DateTo, 1, 4)) & "-" & Mid(DateTo, 5, 2) & "-" & Mid(DateTo, 7, 2)
        Dim DayNo As Integer = 0
        Dim GetDayNo As Integer = 0
        Dim TmpDate As String = ""
        Dim CalDateFrom As String = ""
        Dim PlanPrinc As Double = 0
        Dim PrincBal As Double = 0
        Dim IntBalance As Double = 0
        Dim CalInt As Double = 0
        Dim CalPrinc As Double = 0
        Dim PenRefer As String = 0
        Dim PaidType As String = 0
        Dim DayFlag As String = ""
        Dim RecStat As String = ""
        Dim DateStart As String = ""
        Dim PendFlag As String = ""
        Dim CntRate As Integer = 0
        Dim CntPrinc As Integer = 0
        Dim CurrPno As Integer = 0
        Dim pType As String = ""
        Dim PlanAmt As Double = 0
        Dim CFirstDate As String = ""

        cSql = "Select * From  pAppContract Where ConID='" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            PrincBal = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            Dim dDate1 As Date = CDate(dt3.Rows(0).Item("LastIntDate"))   'StartDate
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("FirstPayDate"))   'StartDate
            CFirstDate = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "select  Max(CounterRef) as pRef  From pPaymentMain  Where ConID='" & SelectID & "'  And CounterRef <  '" & asRefer & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt3.Rows(0).Item("pRef")), "", dt3.Rows(0).Item("pRef"))

        Dim LastPurpose As String = ""
        Dim MaxPenDate As String = ""
        cSql = "select  * From pPaymentCounter  Where ConID='" & SelectID & "'  And PayRefNo =  '" & TmpDate & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then LastPurpose = IIf(IsDBNull(dt3.Rows(0).Item("PayPurpose")), "", dt3.Rows(0).Item("PayPurpose"))

        cSql = "Select Max(PDate) as DDate From  pPaymentPending Where ConID='" & SelectID & "' And RecStatus Not in ('R','Z') "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then MaxPenDate = IIf(IsDBNull(dt3.Rows(0).Item("DDate")), "", dt3.Rows(0).Item("DDate"))

        Dim asCurrDate As String = ""
        Dim CurrIntRate As Double = 0
        Dim PlanInt As Double = 0
        Dim DayIntINC As Double = 0

        cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "' And MonEnd  in('M','X')   " _
                       & "  And  CalDate  >= '" & DateFrom & "'  And  CalDate  <= '" & DateTo & "' Order by DayNo "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        For k = 0 To dt2.Rows.Count - 1
            CurrPno = IIf(IsDBNull(dt2.Rows(k).Item("PayPno")), 0, dt2.Rows(k).Item("PayPno"))
            CurrIntRate = dt2.Rows(k).Item("IntRate")
            asCurrDate = dt2.Rows(k).Item("CalDate")
            PlanPrinc = Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("PrincDEC")), 0, dt2.Rows(k).Item("PrincDEC")), 2)
            PlanInt = Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("IntDEC")), 0, dt2.Rows(k).Item("IntDEC")), 2)
            PlanAmt = Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("PayAmtPlan")), 0, dt2.Rows(k).Item("PayAmtPlan")), 2)
            PrincBal = Math.Round(IIf(IsDBNull(dt2.Rows(k).Item("PrincBAL")), 0, dt2.Rows(k).Item("PrincBAL")), 2)
            DayIntINC = IIf(IsDBNull(dt2.Rows(k).Item("IntINC")), 0, dt2.Rows(k).Item("IntINC"))
            PaidType = IIf(IsDBNull(dt2.Rows(0).Item("PType")), "0", dt2.Rows(0).Item("PType"))

            DayNo = MonthEndDate(asCurrDate)
            CalInt = PlanInt

            CalInt = Math.Round(PlanInt, 2)
            CalPrinc = Math.Round(PlanPrinc, 2)

            cSql = "Delete pPaymentPending Where ConID = '" & SelectID & "' And pDate = '" & asCurrDate & "' " _
                           & " And Substring(PendRefer,1,2) = 'PD'  And CounterRef = '" & asRefer & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            If Mid(asRefer, 1, 2) = "RC" Or Mid(asRefer, 1, 2) = "RM" Then RecStat = "X" Else RecStat = "A"

            PenRefer = GenVoucherNo("PD", Mid(asCalDate, 1, 4))   'GenPaymentNo("PD", Mid(asCalDate, 1, 4))
            cSql = "Insert into pPaymentPending (PendRefer, ConID, PDate, PNo, RecStatus,PlanPayment, PrincPending, IntPending, " &
                            "PrincBal, IntBal, Principle, IntRate, CalDay, IntBalance, FromDate, CalDate, Flag, CounterRef, DayIntINC) " _
                            & "values ('" & PenRefer & "','" & SelectID & "','" & asCurrDate & "'," & CurrPno & ",'" & RecStat & "'," & PlanAmt & "," _
                            & "" & CalPrinc & ", " & CalInt & "," & CalPrinc & ", " & CalInt & "," & PrincBal & "," & CurrIntRate & "," & DayNo & "," _
                            & "" & IntBalance & ",'" & DateFrom & "','" & asCalDate & "','" & PendFlag & "','" & asRefer & "'," & DayIntINC & ") "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)  ' asFlag to asExpiry

        Next

    End Sub

    Public Sub GenPendingLoopINT(SelectID As String, DateTo As String, DateFrom As String, SAppID As String, asCall As String,
                                                      asCalDate As String, asFlag As String, asRefer As String, asExpiry As String,
                                                      asNo As Integer, asIntINC As Double, asPrinciple As Double, asCurrIntRate As Double,
                                                      asPlanAmt As Double, asCurrPno As Integer, asCurrDate As String,
                                                      asLastIntDate As String, asLastPayDate As String)

        Dim CalDateTo As String = GetYear(Mid(DateTo, 1, 4)) & "-" & Mid(DateTo, 5, 2) & "-" & Mid(DateTo, 7, 2)
        Dim DayNo As Integer = 0
        Dim GetDayNo As Integer = 0
        Dim TmpDate As String = ""
        Dim CalDateFrom As String = ""
        Dim PlanPrinc As Double = 0
        Dim PrincBal As Double = 0
        Dim IntBalance As Double = 0
        Dim CalInt As Double = 0
        Dim CalPrinc As Double = 0
        Dim PenRefer As String = 0
        Dim CheckMonEnd As String = ""
        Dim PaidType As String = 0
        Dim DayFlag As String = ""
        Dim RecStat As String = ""
        Dim SumIntINC As Double = 0
        Dim SumDay As Integer = 0
        Dim DateStart As String = ""
        Dim PendFlag As String = ""
        Dim CntRate As Integer = 0
        Dim CntPrinc As Integer = 0
        Dim CXDay As Integer = 0
        Dim CXRate As Double = 0
        Dim CToDate As String = ""
        Dim CFromDate As String = ""
        Dim CXCalInt As Double = 0
        Dim dtV As New DataTable
        Dim dtX As New DataTable
        Dim CurrPno As Integer = 0
        Dim pType As String = ""
        Dim PlanAmt As Double = 0
        Dim TotalInt As Double = 0
        Dim CFirstDate As String = ""

        cSql = "Select * From  pAppContract Where ConID='" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            PrincBal = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            Dim dDate1 As Date = CDate(dt3.Rows(0).Item("LastIntDate"))   'StartDate
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("FirstPayDate"))   'StartDate
            CFirstDate = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select  * From  pAppIntCalulate Where ConID='" & SelectID & "' And  CalDate = '" & DateTo & "'   "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            CurrPno = IIf(IsDBNull(dt2.Rows(0).Item("PayPno")), 0, dt2.Rows(0).Item("PayPno"))
            pType = IIf(IsDBNull(dt2.Rows(0).Item("PType")), "", dt2.Rows(0).Item("PType"))
            PlanAmt = IIf(IsDBNull(dt2.Rows(0).Item("PayAmtPlan")), 0, dt2.Rows(0).Item("PayAmtPlan"))
            CXRate = IIf(IsDBNull(dt2.Rows(0).Item("IntRate")), 0, dt2.Rows(0).Item("IntRate"))
        End If

        cSql = "Select  distinct(Round(IntRate,2)) as Crate From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                  & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "' Order by Round(IntRate,2) "
        dtV = modCommon.GetExecuteDataTable1(cSql)
        If dtV.Rows.Count > 0 Then CntRate = dtV.Rows.Count

        If CntRate > 1 Then

            For i = 0 To dtV.Rows.Count - 1
                CXRate = IIf(IsDBNull(dtV.Rows(i).Item("Crate")), 0, dtV.Rows(i).Item("Crate"))

                cSql = "Select  Max(CalDate) as MxD, Min(CalDate) as MnD, Count(CalDate) as DNo From  pAppIntCalulate " _
                        & "Where ConID='" & SelectID & "' And  IntRate  = " & CXRate & "    " _
                        & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then
                    CToDate = IIf(IsDBNull(dt3.Rows(0).Item("MxD")), "", dt3.Rows(0).Item("MxD"))
                    CFromDate = IIf(IsDBNull(dt3.Rows(0).Item("MnD")), "", dt3.Rows(0).Item("MnD"))
                    CXDay = IIf(IsDBNull(dt3.Rows(0).Item("DNo")), 0, dt3.Rows(0).Item("DNo"))
                End If

                GenCalculateINT(SelectID, CFromDate, CToDate, asRefer, asCalDate, CXRate, asPlanAmt, asExpiry, "INT")

            Next

        Else  '-----------   For 1 Rate

            cSql = "Select  distinct(Round(Principle,2)) as Crate From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                  & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "' Order by Round(Principle,2) "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            If dtV.Rows.Count > 0 Then CntPrinc = dtV.Rows.Count

            If CntPrinc > 1 Then
                GenCalculateINT(SelectID, DateFrom, DateTo, asRefer, asCalDate, CXRate, asPlanAmt, asExpiry, "INT")

            Else
                TmpDate = DateFrom
                If Val(Mid(TmpDate, 1, 4)) > 2500 Then DateFrom = Val(Mid(TmpDate, 1, 4)) - 543 & Mid(TmpDate, 5, 4)
                CalDateFrom = GetYear(Mid(DateFrom, 1, 4)) & "-" & Mid(DateFrom, 5, 2) & "-" & Mid(DateFrom, 7, 2)

                DayNo = DateDiff("d", CalDateFrom, CalDateTo) + 1

                CalInt = asIntINC * DayNo

                cSql = "Select PType From  pAppIntCalulate Where ConID='" & SelectID & "'  And  CalDate = '" & DateTo & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then PaidType = IIf(IsDBNull(dt3.Rows(0).Item("PType")), "0", dt3.Rows(0).Item("PType"))

                If Mid(DateFrom, 7, 2) <> "01" Then

                    cSql = "select  Max(CounterRef) as pRef  From pPaymentMain  Where ConID='" & SelectID & "'  And CounterRef <  '" & asRefer & "'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt3.Rows(0).Item("pRef")), "", dt3.Rows(0).Item("pRef"))

                    Dim ChkPurpose As String = ""
                    cSql = "select  * From pPaymentCounter  Where ConID='" & SelectID & "'  And PayRefNo =  '" & TmpDate & "'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then ChkPurpose = IIf(IsDBNull(dt3.Rows(0).Item("PayPurpose")), "", dt3.Rows(0).Item("PayPurpose"))

                    cSql = "select  Sum(IntLeft) as IntLeft  From pPaymentMPaid  Where ConID='" & SelectID & "'  And CounterRef =  '" & TmpDate & "'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then IntBalance = IIf(IsDBNull(dt3.Rows(0).Item("IntLeft")), "0", dt3.Rows(0).Item("IntLeft"))

                    cSql = "select  Max(PDate) as PDate  From pPaymentMPaid  Where ConID='" & SelectID & "'  And CounterRef <>  '" & asRefer & "'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))

                    RecStat = Mid(DateFrom, 1, 6) & "01"

                    cSql = "Select Sum(IntPending) as IntC From  pPaymentPending Where ConID='" & SelectID & "'  " _
                         & "And  FromDate >= '" & RecStat & "'  And  PDate < '" & DateFrom & "' And RecStatus in ('A','X') "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then SumIntINC = IIf(IsDBNull(dt3.Rows(0).Item("IntC")), "0", dt3.Rows(0).Item("IntC"))

                    If Mid(ChkPurpose, 1, 1) = "3" Then SumIntINC = 0

                Else
                    If CFirstDate = DateTo Then
                        cSql = "Select Sum(IntBAL) as IntC From  pPaymentPending Where ConID='" & SelectID & "' " _
                            & "  And RecStatus in ('X') "
                        dt3 = modCommon.GetExecuteDataTable1(cSql)
                        If dt3.Rows.Count > 0 Then SumIntINC = IIf(IsDBNull(dt3.Rows(0).Item("IntC")), "0", dt3.Rows(0).Item("IntC"))
                    Else
                        SumIntINC = 0 : IntBalance = 0
                    End If
                End If

                CalInt = Math.Round(CalInt, 2)
                CalPrinc = 0

                If asExpiry = "E" Then
                    CalPrinc = 0
                    RecStat = "A"
                    PendFlag = "E"
                Else
                    RecStat = "A"
                    PendFlag = "P"
                End If
                asPlanAmt = Math.Round(asPlanAmt, 2)

                cSql = "Delete pPaymentPending Where ConID = '" & SelectID & "' And pDate = '" & asCurrDate & "' " _
                       & " And Substring(PendRefer,1,2) = 'PD'  And CounterRef = '" & asRefer & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                PenRefer = GenVoucherNo("PD", Mid(asCalDate, 1, 4))   'GenPaymentNo("PD", Mid(asCalDate, 1, 4))
                cSql = "Insert into pPaymentPending (PendRefer, ConID, PDate, PNo, RecStatus,PlanPayment, PrincPending, IntPending, " &
                        "PrincBal, IntBal, Principle, IntRate, CalDay, IntBalance, FromDate, CalDate, Flag, CounterRef, DayIntINC) " _
                        & "values ('" & PenRefer & "','" & SelectID & "','" & asCurrDate & "'," & asCurrPno & ",'" & RecStat & "'," & asPlanAmt & "," _
                        & "" & CalPrinc & ", " & CalInt & "," & CalPrinc & ", " & CalInt & "," & PrincBal & "," & asCurrIntRate & "," & DayNo & "," _
                        & "" & IntBalance & ",'" & DateFrom & "','" & asCalDate & "','" & PendFlag & "','" & asRefer & "'," & asIntINC & ") "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)  ' asFlag to asExpiry
            End If

        End If

    End Sub

    Public Sub GenPendingLoop(SelectID As String, DateTo As String, DateFrom As String, SAppID As String, asCall As String,
                                                      asCalDate As String, asFlag As String, asRefer As String, asExpiry As String,
                                                      asNo As Integer, asIntINC As Double, asPrinciple As Double, asCurrIntRate As Double,
                                                      asPlanAmt As Double, asCurrPno As Integer, asCurrDate As String,
                                                      asLastIntDate As String, asLastPayDate As String)

        Dim CalDateTo As String = GetYear(Mid(DateTo, 1, 4)) & "-" & Mid(DateTo, 5, 2) & "-" & Mid(DateTo, 7, 2)
        Dim DayNo As Integer = 0
        Dim GetDayNo As Integer = 0
        Dim TmpDate As String = ""
        Dim CalDateFrom As String = ""
        Dim PlanPrinc As Double = 0
        Dim PrincBal As Double = 0
        Dim IntBalance As Double = 0
        Dim CalInt As Double = 0
        Dim CalPrinc As Double = 0
        Dim PenRefer As String = 0
        Dim CheckMonEnd As String = ""
        Dim PaidType As String = 0
        Dim DayFlag As String = ""
        Dim RecStat As String = ""
        Dim SumIntINC As Double = 0
        Dim SumDay As Integer = 0
        Dim DateStart As String = ""
        Dim PendFlag As String = ""
        Dim CntRate As Integer = 0
        Dim CntPrinc As Integer = 0
        Dim CXDay As Integer = 0
        Dim CXRate As Double = 0
        Dim CToDate As String = ""
        Dim CFromDate As String = ""
        Dim CXCalInt As Double = 0
        Dim dtV As New DataTable
        Dim dtX As New DataTable
        Dim CurrPno As Integer = 0
        Dim pType As String = ""
        Dim PlanAmt As Double = 0
        Dim TotalInt As Double = 0
        Dim CFirstDate As String = ""

        cSql = "Select * From  pAppContract Where ConID='" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            PrincBal = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            Dim dDate1 As Date = CDate(dt3.Rows(0).Item("LastIntDate"))   'StartDate
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt3.Rows(0).Item("FirstPayDate"))   'StartDate
            CFirstDate = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select  * From  pAppIntCalulate Where ConID='" & SelectID & "' And  CalDate = '" & DateTo & "'   "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            CurrPno = IIf(IsDBNull(dt2.Rows(0).Item("PayPno")), 0, dt2.Rows(0).Item("PayPno"))
            pType = IIf(IsDBNull(dt2.Rows(0).Item("PType")), "", dt2.Rows(0).Item("PType"))
            PlanAmt = IIf(IsDBNull(dt2.Rows(0).Item("PayAmtPlan")), 0, dt2.Rows(0).Item("PayAmtPlan"))
            CXRate = IIf(IsDBNull(dt2.Rows(0).Item("IntRate")), 0, dt2.Rows(0).Item("IntRate"))
        End If

        cSql = "Select  distinct(Round(IntRate,2)) as Crate From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                  & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "' Order by Round(IntRate,2) "
        dtV = modCommon.GetExecuteDataTable1(cSql)
        If dtV.Rows.Count > 0 Then CntRate = dtV.Rows.Count

        If CntRate > 1 Then

            For i = 0 To dtV.Rows.Count - 1
                CXRate = IIf(IsDBNull(dtV.Rows(i).Item("Crate")), 0, dtV.Rows(i).Item("Crate"))

                cSql = "Select  Max(CalDate) as MxD, Min(CalDate) as MnD, Count(CalDate) as DNo From  pAppIntCalulate " _
                        & "Where ConID='" & SelectID & "' And  IntRate  = " & CXRate & "    " _
                        & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then
                    CToDate = IIf(IsDBNull(dt3.Rows(0).Item("MxD")), "", dt3.Rows(0).Item("MxD"))
                    CFromDate = IIf(IsDBNull(dt3.Rows(0).Item("MnD")), "", dt3.Rows(0).Item("MnD"))
                    CXDay = IIf(IsDBNull(dt3.Rows(0).Item("DNo")), 0, dt3.Rows(0).Item("DNo"))
                End If

                GenCalculateINT(SelectID, CFromDate, CToDate, asRefer, asCalDate, CXRate, asPlanAmt, asExpiry, "N")

            Next

        Else  '-----------   For 1 Rate

            cSql = "Select  distinct(Round(Principle,2)) as Crate From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                  & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "' Order by Round(Principle,2) "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            If dtV.Rows.Count > 0 Then CntPrinc = dtV.Rows.Count

            If CntPrinc > 1 Then
                GenCalculateINT(SelectID, DateFrom, DateTo, asRefer, asCalDate, CXRate, asPlanAmt, asExpiry, "N")

            Else
                TmpDate = DateFrom
                If Val(Mid(TmpDate, 1, 4)) > 2500 Then DateFrom = Val(Mid(TmpDate, 1, 4)) - 543 & Mid(TmpDate, 5, 4)
                CalDateFrom = GetYear(Mid(DateFrom, 1, 4)) & "-" & Mid(DateFrom, 5, 2) & "-" & Mid(DateFrom, 7, 2)

                DayNo = DateDiff("d", CalDateFrom, CalDateTo) + 1

                CalInt = asIntINC * DayNo

                cSql = "Select PType From  pAppIntCalulate Where ConID='" & SelectID & "'  And  CalDate = '" & DateTo & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then PaidType = IIf(IsDBNull(dt3.Rows(0).Item("PType")), "0", dt3.Rows(0).Item("PType"))

                If Mid(DateFrom, 7, 2) <> "01" Then

                    cSql = "select  Max(CounterRef) as pRef  From pPaymentMain  Where ConID='" & SelectID & "'  And CounterRef <  '" & asRefer & "'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt3.Rows(0).Item("pRef")), "", dt3.Rows(0).Item("pRef"))

                    Dim ChkPurpose As String = ""
                    cSql = "select  * From pPaymentCounter  Where ConID='" & SelectID & "'  And PayRefNo =  '" & TmpDate & "'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then ChkPurpose = IIf(IsDBNull(dt3.Rows(0).Item("PayPurpose")), "", dt3.Rows(0).Item("PayPurpose"))

                    cSql = "select  Sum(IntLeft) as IntLeft  From pPaymentMPaid  Where ConID='" & SelectID & "'  And CounterRef =  '" & TmpDate & "'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then IntBalance = IIf(IsDBNull(dt3.Rows(0).Item("IntLeft")), "0", dt3.Rows(0).Item("IntLeft"))

                    cSql = "select  Max(PDate) as PDate  From pPaymentMPaid  Where ConID='" & SelectID & "'  And CounterRef <>  '" & asRefer & "'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt3.Rows(0).Item("PDate")), "", dt3.Rows(0).Item("PDate"))

                    RecStat = Mid(DateFrom, 1, 6) & "01"

                    cSql = "Select Sum(IntPending) as IntC From  pPaymentPending Where ConID='" & SelectID & "'  " _
                         & "And  FromDate >= '" & RecStat & "'  And  PDate < '" & DateFrom & "' And RecStatus in ('A','X') "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then SumIntINC = IIf(IsDBNull(dt3.Rows(0).Item("IntC")), "0", dt3.Rows(0).Item("IntC"))

                    If Mid(ChkPurpose, 1, 1) = "3" Then SumIntINC = 0

                Else
                    If CFirstDate = DateTo Then
                        cSql = "Select Sum(IntBAL) as IntC From  pPaymentPending Where ConID='" & SelectID & "' " _
                            & "  And RecStatus in ('X') "
                        dt3 = modCommon.GetExecuteDataTable1(cSql)
                        If dt3.Rows.Count > 0 Then SumIntINC = IIf(IsDBNull(dt3.Rows(0).Item("IntC")), "0", dt3.Rows(0).Item("IntC"))
                    Else
                        SumIntINC = 0 : IntBalance = 0
                    End If
                End If

                CalInt = Math.Round(CalInt, 2)

                CalPrinc = asPlanAmt - (CalInt + SumIntINC + IntBalance)

                If CalPrinc < 0 Then CalPrinc = 0

                Dim asPlanKeep As Double = asPlanAmt

                If PaidType = "1" Then
                    CalPrinc = 0
                    asPlanAmt = CalInt + SumIntINC
                ElseIf PaidType = "2" Then
                    CalPrinc = 0 ': CalInt = asPlanAmt
                End If

                If asExpiry = "E" Then
                    CalPrinc = PrincBal
                    RecStat = "A"
                    PendFlag = "E"
                Else
                    RecStat = "A"
                    CheckMonEnd = Mid(DateTo, 1, 6) & MonthEndDate(DateTo)
                    If DateTo = CheckMonEnd Then
                        PendFlag = "F"
                    Else
                        PendFlag = "P"
                    End If
                End If
                If CalPrinc < 0 Then CalPrinc = 0

                CalPrinc = Math.Round(CalPrinc, 2)
                ' CalInt = Math.Round(CalInt, 2)
                asPlanAmt = Math.Round(asPlanAmt, 2)

                If asCall = "X" Then  '---- Case monthend < first pay Date
                    asPlanAmt = CalInt + SumIntINC
                    CalInt = asPlanAmt : CalPrinc = 0
                End If

                cSql = "Delete pPaymentPending Where ConID = '" & SelectID & "' And pDate = '" & asCurrDate & "' " _
                       & " And Substring(PendRefer,1,2) = 'PD'  And CounterRef = '" & asRefer & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                If Mid(asRefer, 1, 2) = "RC" Or Mid(asRefer, 1, 2) = "RM" Then RecStat = "X"

                PenRefer = GenVoucherNo("PD", Mid(asCalDate, 1, 4))   'GenPaymentNo("PD", Mid(asCalDate, 1, 4))
                cSql = "Insert into pPaymentPending (PendRefer, ConID, PDate, PNo, RecStatus,PlanPayment, PrincPending, IntPending, " &
                        "PrincBal, IntBal, Principle, IntRate, CalDay, IntBalance, FromDate, CalDate, Flag, CounterRef, DayIntINC) " _
                        & "values ('" & PenRefer & "','" & SelectID & "','" & asCurrDate & "'," & asCurrPno & ",'" & RecStat & "'," & asPlanAmt & "," _
                        & "" & CalPrinc & ", " & CalInt & "," & CalPrinc & ", " & CalInt & "," & PrincBal & "," & asCurrIntRate & "," & DayNo & "," _
                        & "" & IntBalance & ",'" & DateFrom & "','" & asCalDate & "','" & PendFlag & "','" & asRefer & "'," & asIntINC & ") "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)  ' asFlag to asExpiry
            End If

        End If

        If Trim(asRefer) = "" Then
            cSql = "Update pAppIntCalulate Set MonEnd = 'Z'  Where ConID = '" & SelectID & "' And CalDate = '" & asCurrDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

    End Sub

    Public Sub GenCalculateINT(SelectID As String, DateFrom As String, DateTo As String, asRefer As String,
                                                     asCalDate As String, CXRate As Double, asPlanAmt As Double, asExpiry As String, asCall As String)

        Dim TmpDate As String = ""
        Dim asIntINC As Double = 0
        Dim PrincBal As Double = 0
        Dim IntBalance As Double = 0
        Dim CalInt As Double = 0
        Dim CalPrinc As Double = 0
        Dim PenRefer As String = 0
        Dim CheckMonEnd As String = ""
        Dim PaidType As String = 0
        Dim RecStat As String = ""
        Dim SumIntINC As Double = 0
        Dim DateStart As String = ""
        Dim PendFlag As String = ""
        Dim CntPrinc As Integer = 0
        Dim CXDay As Integer = 0
        Dim CToDate As String = ""
        Dim CFromDate As String = ""
        Dim CXCalInt As Double = 0
        Dim dtV As New DataTable
        Dim dtX As New DataTable
        Dim CurrPno As Integer = 0
        Dim pType As String = ""
        Dim PlanAmt As Double = 0

        cSql = "Select * From  pAppContract Where ConID='" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            PrincBal = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            Dim dDate1 As Date = CDate(dt3.Rows(0).Item("LastIntDate"))   'StartDate
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select  * From  pAppIntCalulate Where ConID='" & SelectID & "' And  CalDate = '" & DateTo & "'   "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            CurrPno = IIf(IsDBNull(dt2.Rows(0).Item("PayPno")), 0, dt2.Rows(0).Item("PayPno"))
            pType = IIf(IsDBNull(dt2.Rows(0).Item("PType")), "", dt2.Rows(0).Item("PType"))
            PlanAmt = IIf(IsDBNull(dt2.Rows(0).Item("PayAmtPlan")), 0, dt2.Rows(0).Item("PayAmtPlan"))
        End If

        If DateTo = Mid(DateTo, 1, 6) & MonthEndDate(DateTo) Then
            cSql = "Select  distinct(Round(Principle,2)) as Crate From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                      & "And  CalDate >= '" & DateFrom & "'  And  CalDate < '" & DateTo & "' Order by Round(Principle,2)  Desc "
        Else
            cSql = "Select  distinct(Round(Principle,2)) as Crate From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                      & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "' Order by Round(Principle,2)  Desc "
        End If

        dtV = modCommon.GetExecuteDataTable1(cSql)
        If dtV.Rows.Count > 0 Then CntPrinc = dtV.Rows.Count

        For i = 0 To dtV.Rows.Count - 1
            If CntPrinc = 1 Then
                CFromDate = DateFrom
                CToDate = DateTo
                cSql = "Select  Count(CalDate) as DNo From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                            & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then CXDay = IIf(IsDBNull(dt3.Rows(0).Item("DNo")), 0, dt3.Rows(0).Item("DNo"))

            Else
                PrincBal = IIf(IsDBNull(dtV.Rows(i).Item("Crate")), 0, dtV.Rows(i).Item("Crate"))

                cSql = "Select  Max(CalDate) as MxD, Min(CalDate) as MnD, Count(CalDate) as DNo From  pAppIntCalulate " _
                            & "Where ConID='" & SelectID & "' And  Principle  = " & PrincBal & "    " _
                            & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then
                    CToDate = IIf(IsDBNull(dt3.Rows(0).Item("MxD")), "", dt3.Rows(0).Item("MxD"))
                    CFromDate = IIf(IsDBNull(dt3.Rows(0).Item("MnD")), "", dt3.Rows(0).Item("MnD"))
                    CXDay = IIf(IsDBNull(dt3.Rows(0).Item("DNo")), 0, dt3.Rows(0).Item("DNo"))
                End If
            End If

            Dim SumInt As Double = 0

            If CFromDate <> Mid(CFromDate, 1, 6) & "01" And CToDate = Mid(CFromDate, 1, 6) & MonthEndDate(CToDate) Then
                cSql = "Select sum(IntPending) as IntP From pPaymentPending Where ConID = '" & SelectID & "'  " _
                       & " And Substring(pDate,1,6)  = '" & Mid(CFromDate, 1, 6) & "'  And CounterRef = '" & asRefer & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then SumInt = IIf(IsDBNull(dt3.Rows(0).Item("IntP")), 0, dt3.Rows(0).Item("IntP"))
            End If

            asIntINC = PrincBal * (CXRate / 100) / 365
            CXCalInt = asIntINC * CXDay

            CalPrinc = asPlanAmt - (CXCalInt + IntBalance + SumInt)

            If CalPrinc < 0 Then CalPrinc = 0

            If CToDate <> DateTo Then CalPrinc = 0

            If pType = "1" Then
                CalPrinc = 0 : PlanAmt = CXCalInt + IntBalance
            ElseIf pType = "2" Or pType = "" Then
                CalPrinc = 0 ': CalInt = asPlanAmt
            End If

            If asExpiry = "E" Then
                CalPrinc = PrincBal
                RecStat = "A"
                PendFlag = "E"
            Else
                RecStat = "A"
                CheckMonEnd = Mid(CToDate, 1, 6) & MonthEndDate(CToDate)
                If CToDate = CheckMonEnd Then
                    PendFlag = "F"
                Else
                    PendFlag = "P"
                End If
            End If
            If CalPrinc < 0 Then CalPrinc = 0

            If i = 0 Then
                cSql = "Delete pPaymentPending Where ConID = '" & SelectID & "' And pDate = '" & DateTo & "' " _
                          & " And Substring(PendRefer,1,2) = 'PD'  And CounterRef = '" & asRefer & "'   "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                PenRefer = GenVoucherNo("PD", Mid(asCalDate, 1, 4))
            Else

                PenRefer = GenVoucherNo("PD", Mid(asCalDate, 1, 4))   'GenPaymentNo("PD", Mid(asCalDate, 1, 4))
                cSql = "Delete pPaymentPending Where ConID = '" & SelectID & "' And pDate = '" & DateTo & "' " _
                       & " And CounterRef = '" & asRefer & "'  And PendRefer =  '" & PenRefer & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

            If asCall = "INT" Then CalPrinc = 0: RecStat = "X"

            cSql = "Insert into pPaymentPending (PendRefer, ConID, PDate, PNo, RecStatus,PlanPayment, PrincPending, IntPending, " &
                    "PrincBal, IntBal, Principle, IntRate, CalDay, IntBalance, FromDate, CalDate, Flag, CounterRef, DayIntINC) " _
                    & "values ('" & PenRefer & "','" & SelectID & "','" & CToDate & "'," & CurrPno & ",'" & RecStat & "'," & PlanAmt & "," _
                    & "" & CalPrinc & ", " & CXCalInt & "," & CalPrinc & ", " & CXCalInt & "," & PrincBal & "," & CXRate & "," & CXDay & "," _
                    & "" & IntBalance & ",'" & CFromDate & "','" & asCalDate & "','" & PendFlag & "','" & asRefer & "'," & asIntINC & ") "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Next

    End Sub

    Public Sub GenPendingPayment(SelectID As String, DateTo As String, DateFrom As String, SAppID As String, asCall As String,
                                                             asCalDate As String, asFlag As String, asRefer As String, asExpiry As String,
                                                             asIntINC As Double, asLastPayDate As String)
        Dim CalDateTo As String = GetYear(Mid(DateTo, 1, 4)) & "-" & Mid(DateTo, 5, 2) & "-" & Mid(DateTo, 7, 2)
        Dim DayNo As Integer = 0
        Dim GetDayNo As Integer = 0
        Dim TmpDate As String = ""
        Dim CalDateFrom As String = ""
        Dim PlanPrinc As Double = 0
        Dim PrincBal As Double = 0
        Dim IntBalance As Double = 0
        Dim CalInt As Double = 0
        Dim CalPrinc As Double = 0
        Dim PenRefer As String = 0
        Dim CheckMonEnd As String = ""
        Dim PaidType As String = 0
        Dim DayFlag As String = ""
        Dim RecStat As String = ""
        Dim SumIntINC As Double = 0
        Dim SumDay As Integer = 0
        Dim DateStart As String = ""
        Dim PendFlag As String = ""
        Dim CntRate As Integer = 0
        Dim CntPrinc As Integer = 0
        Dim CXDay As Integer = 0
        Dim CXRate As Double = 0
        Dim CToDate As String = ""
        Dim CFromDate As String = ""
        Dim CXCalInt As Double = 0
        Dim dtV As New DataTable
        Dim dtX As New DataTable
        Dim CurrPno As Integer = 0
        Dim pType As String = ""
        Dim PlanAmt As Double = 0
        Dim TotalInt As Double = 0

        cSql = "Select * From  pAppContract Where ConID='" & SelectID & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            PrincBal = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
            Dim dDate1 As Date = CDate(dt3.Rows(0).Item("LastIntDate"))   'StartDate
            DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select  * From  pAppIntCalulate Where ConID='" & SelectID & "' And  CalDate = '" & DateTo & "'   "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            CurrPno = IIf(IsDBNull(dt2.Rows(0).Item("PayPno")), 0, dt2.Rows(0).Item("PayPno"))
            pType = IIf(IsDBNull(dt2.Rows(0).Item("PType")), "", dt2.Rows(0).Item("PType"))
            PlanAmt = IIf(IsDBNull(dt2.Rows(0).Item("PayAmtPlan")), 0, dt2.Rows(0).Item("PayAmtPlan"))
            CXRate = IIf(IsDBNull(dt2.Rows(0).Item("IntRate")), 0, dt2.Rows(0).Item("IntRate"))
        End If

        cSql = "Select  distinct(IntRate) as Crate From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                  & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "' Order by IntRate "
        dtV = modCommon.GetExecuteDataTable1(cSql)
        If dtV.Rows.Count > 0 Then CntRate = dtV.Rows.Count

        If CntRate > 1 Then

            For i = 0 To dtV.Rows.Count - 1
                CXRate = IIf(IsDBNull(dtV.Rows(i).Item("Crate")), 0, dtV.Rows(i).Item("Crate"))

                cSql = "Select  Max(CalDate) as MxD, Min(CalDate) as MnD, Count(CalDate) as DNo From  pAppIntCalulate " _
                        & "Where ConID='" & SelectID & "' And  IntRate  = " & CXRate & "    " _
                        & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then
                    CToDate = IIf(IsDBNull(dt3.Rows(0).Item("MxD")), "", dt3.Rows(0).Item("MxD"))
                    CFromDate = IIf(IsDBNull(dt3.Rows(0).Item("MnD")), "", dt3.Rows(0).Item("MnD"))
                    CXDay = IIf(IsDBNull(dt3.Rows(0).Item("DNo")), 0, dt3.Rows(0).Item("DNo"))
                End If

                GenCalculateINT(SelectID, CFromDate, CToDate, asRefer, asCalDate, CXRate, PlanAmt, asExpiry, "N")

            Next

        Else  '-----------   For 1 Rate

            cSql = "Select  distinct(Round(Principle,2)) as Crate From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                  & "And  CalDate >= '" & DateFrom & "'  And  CalDate <= '" & DateTo & "' Order by Round(Principle,2) "
            dtV = modCommon.GetExecuteDataTable1(cSql)
            If dtV.Rows.Count > 0 Then CntPrinc = dtV.Rows.Count

            If CntPrinc > 1 Then   '    Check One  Principle or Not
                GenCalculateINT(SelectID, DateFrom, DateTo, asRefer, asCalDate, CXRate, 0, asExpiry, "N")

            Else

                Dim DateFlag As String = ""
                Dim CurrDate As String = ""
                Dim DayINT As Double = 0
                Dim CurrIntRate As Double = 0
                Dim SetPlanAmt As Double = 0
                Dim LastMonth As String = ""
                Dim MaxPending As String = ""

                cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "' And  CalDate = '" & DateTo & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then
                    CurrPno = IIf(IsDBNull(dt3.Rows(0).Item("PayPno")), 0, dt3.Rows(0).Item("PayPno"))
                    CurrIntRate = dt3.Rows(0).Item("IntRate")
                    CurrDate = dt3.Rows(0).Item("CalDate")
                    PlanAmt = Math.Round(IIf(IsDBNull(dt3.Rows(0).Item("PayAmtPlan")), 0, dt3.Rows(0).Item("PayAmtPlan")), 2)
                    PlanPrinc = IIf(IsDBNull(dt3.Rows(0).Item("PrincDEC")), 0, dt3.Rows(0).Item("PrincDEC"))
                    PaidType = IIf(IsDBNull(dt3.Rows(0).Item("PType")), 0, dt3.Rows(0).Item("PType"))
                End If

                cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "' And  " _
                        & "CalDate = (Select Max(CalDate) as CDate  From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                        & "And CalDate <= '" & DateTo & "' And MonEnd = 'M')  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then SetPlanAmt = Math.Round(IIf(IsDBNull(dt3.Rows(0).Item("PayAmtPlan")), 0, dt3.Rows(0).Item("PayAmtPlan")), 2)

                If PlanAmt = 0 Then PlanAmt = SetPlanAmt

                TmpDate = DateFrom
                If Val(Mid(TmpDate, 1, 4)) > 2500 Then DateFrom = Val(Mid(TmpDate, 1, 4)) - 543 & Mid(TmpDate, 5, 4)
                LastMonth = GetYear(Val(Mid(DateFrom, 1, 4))) & "-" & Mid(DateFrom, 5, 2) & "-" & Mid(DateFrom, 7, 2)
                TmpDate = DateAdd("d", -1, LastMonth).ToString("yyyyMMdd", engDateFormat)

                cSql = "Select Max(PDate) as MaxDate From  pPaymentPending Where ConID='" & SelectID & "' And RecStatus Not in ('R','Z') "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then MaxPending = IIf(IsDBNull(dt2.Rows(0).Item("MaxDate")), "", dt2.Rows(0).Item("MaxDate"))

                If Trim(MaxPending) = "" Then
                    IntBalance = 0
                    DayFlag = ""
                Else
                    If TmpDate <> MaxPending Then
                        DateFrom = MaxPending
                        DayFlag = "Y"
                        cSql = "Select * From  pPaymentPending Where ConID='" & SelectID & "' And  PDate = '" & MaxPending & "'  "
                        dt3 = modCommon.GetExecuteDataTable1(cSql)
                        If dt3.Rows.Count > 0 Then IntBalance = IIf(IsDBNull(dt3.Rows(0).Item("IntBAL")), 0, dt3.Rows(0).Item("IntBAL"))
                    Else
                        IntBalance = 0
                        DayFlag = ""
                    End If
                End If

                cSql = "Select * From  pAppContract Where ConID='" & SelectID & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then
                    PrincBal = IIf(IsDBNull(dt3.Rows(0).Item("LoanBalance")), 0, dt3.Rows(0).Item("LoanBalance"))
                    Dim dDate1 As Date = CDate(dt3.Rows(0).Item("StartDate"))
                    DateStart = dDate1.ToString("yyyyMMdd", engDateFormat)
                End If

                IntBalance = 0
                DayINT = asIntINC

                cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "' And  CalDate = '" & DateTo & "'  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then
                    CurrPno = IIf(IsDBNull(dt3.Rows(0).Item("PayPno")), 0, dt3.Rows(0).Item("PayPno"))
                    CurrIntRate = dt3.Rows(0).Item("IntRate")
                    CurrDate = dt3.Rows(0).Item("CalDate")
                    PlanAmt = Math.Round(IIf(IsDBNull(dt3.Rows(0).Item("PayAmtPlan")), 0, dt3.Rows(0).Item("PayAmtPlan")), 2)
                    PlanPrinc = IIf(IsDBNull(dt3.Rows(0).Item("PrincDEC")), 0, dt3.Rows(0).Item("PrincDEC"))
                    PaidType = IIf(IsDBNull(dt3.Rows(0).Item("PType")), 0, dt3.Rows(0).Item("PType"))
                End If

                cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "' And  " _
                        & "CalDate = (Select Max(CalDate) as CDate  From  pAppIntCalulate Where ConID='" & SelectID & "' " _
                        & "And CalDate <= '" & DateTo & "' And MonEnd = 'M')  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then SetPlanAmt = Math.Round(IIf(IsDBNull(dt3.Rows(0).Item("PayAmtPlan")), 0, dt3.Rows(0).Item("PayAmtPlan")), 2)

                If PlanAmt = 0 Then PlanAmt = SetPlanAmt

                If CurrPno = 0 Then
                    TmpDate = Mid(asCalDate, 1, 6) & MonthEndDate(asCalDate)
                    cSql = "Select * From  pAppIntCalulate Where ConID='" & SelectID & "'  And  CalDate = '" & TmpDate & "'  "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then CurrPno = IIf(IsDBNull(dt3.Rows(0).Item("PayPno")), 0, dt3.Rows(0).Item("PayPno"))
                End If

                CalDateFrom = GetYear(Mid(DateFrom, 1, 4)) & "-" & Mid(DateFrom, 5, 2) & "-" & Mid(DateFrom, 7, 2)

                DayNo = DateDiff("d", CalDateFrom, CalDateTo) + 1

                If CalDateFrom <> CalDateTo Then
                    DateFlag = "N"
                    If (asExpiry = "E") And asFlag <> "U" Then DayNo = DayNo - 1
                    If (asExpiry = "P") Then
                        LastMonth = GetYear(Val(Mid(TmpDate, 1, 4))) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
                        CurrDate = DateAdd("d", -1, LastMonth).ToString("yyyyMMdd", engDateFormat)
                        If CurrDate = DateTo Then
                            '-------
                        Else
                            If asFlag = "U" Then DayNo = DayNo - 1
                        End If
                    End If '
                    If (asExpiry = "F") And asFlag = "U" Then
                        DayNo = DayNo - 1
                        DateFrom = DateTo
                    End If
                Else
                    DateFlag = "S"
                End If

                If DayNo = 0 Then Exit Sub

                If DayINT = 0 Then
                    CalInt = PrincBal * (CurrIntRate / 100) * (DayNo / 365)
                Else
                    CalInt = DayINT * DayNo
                End If

                If asExpiry = "F" Then
                    CalPrinc = PlanPrinc
                    If PaidType = "1" Then
                        CalPrinc = 0 : PlanAmt = CalInt
                    ElseIf PaidType = "2" Then
                        CalPrinc = 0 : CalInt = PlanAmt
                    End If
                Else
                    CalPrinc = 0
                End If

                If CalPrinc < 0 Then CalPrinc = 0

                If asExpiry = "E" Then
                    CalPrinc = PrincBal
                    RecStat = "A"
                    PendFlag = "E"
                Else
                    RecStat = "A"
                    LastMonth = Mid(DateTo, 1, 6) & MonthEndDate(DateTo)
                    If DateTo = LastMonth Then
                        PendFlag = "F"
                    Else
                        PendFlag = "P"
                        CalPrinc = 0 : PlanAmt = 0
                    End If
                End If

                TmpDate = Mid(DateTo, 1, 6) & MonthEndDate(DateTo)
                If DateFlag = "S" Or asFlag = "U" Then
                    CurrDate = DateTo
                Else
                    If DateTo <> TmpDate Then  ' chk month end date
                        LastMonth = GetYear(Val(Mid(TmpDate, 1, 4))) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
                        CurrDate = DateAdd("d", -1, LastMonth).ToString("yyyyMMdd", engDateFormat)
                        If CurrDate = DateTo Then
                            CurrDate = DateTo
                        Else
                            LastMonth = GetYear(Val(Mid(DateTo, 1, 4))) & "-" & Mid(DateTo, 5, 2) & "-" & Mid(DateTo, 7, 2)
                            CurrDate = DateAdd("d", -1, LastMonth).ToString("yyyyMMdd", engDateFormat)
                        End If
                    End If
                End If
                If asFlag = "O" Then CurrDate = DateTo
                If CalPrinc < 0 Then CalPrinc = 0

                cSql = "Delete pPaymentPending Where ConID = '" & SelectID & "' And pDate = '" & CurrDate & "' " _
                        & "And Substring(PendRefer,1,2) = 'PD'     "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                PenRefer = GenVoucherNo("PD", Mid(asCalDate, 1, 4))   'GenPaymentNo("PD", Mid(asCalDate, 1, 4))

                cSql = "Insert into pPaymentPending (PendRefer, ConID, PDate, PNo, RecStatus,PlanPayment, PrincPending, IntPending, " &
                    "PrincBal, IntBal, Principle, IntRate, CalDay, IntBalance, FromDate, CalDate, Flag, CounterRef,DayIntINC) values ('" & PenRefer & "','" _
                    & SelectID & "','" & CurrDate & "'," & CurrPno & ",'" & RecStat & "'," & PlanAmt & "," & CalPrinc & ", " & CalInt & "," & CalPrinc & ", " & CalInt & "," _
                    & PrincBal & "," & CurrIntRate & "," & DayNo & "," & IntBalance & ",'" & DateFrom & "','" & asCalDate & "','" & PendFlag & "','" & asRefer & "'," & DayINT & ") "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                If Trim(asRefer) = "" Then
                    cSql = "Update pAppIntCalulate Set MonEnd = 'Z'  Where ConID = '" & SelectID & "' And CalDate = '" & CurrDate & "' "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If

            End If
        End If

    End Sub

    Public Sub GenPendBILL(SelectID As String, DateTo As String, DateFrom As String, SAppID As String, asCall As String,
                                                   asCalDate As String, asFlag As String, asRefer As String, asExpiry As String,
                                                   asNo As Integer, asIntINC As Double, asPrinciple As Double, asCurrIntRate As Double,
                                                   asPlanAmt As Double, asCurrPno As Integer, asCurrDate As String,
                                                   asLastIntDate As String, asLastPayDate As String)

        Dim CalDateTo As String = GetYear(Mid(DateTo, 1, 4)) & "-" & Mid(DateTo, 5, 2) & "-" & Mid(DateTo, 7, 2)
        Dim DayNo As Integer = 0
        Dim TmpDate As String = ""
        Dim CalDateFrom As String = ""
        Dim PlanPrinc As Double = 0
        Dim PrincBal As Double = 0
        Dim IntBalance As Double = 0
        Dim CalInt As Double = 0
        Dim CalPrinc As Double = 0
        Dim PenRefer As String = 0
        Dim LastMonth As String = ""
        Dim PaidType As String = 0
        Dim DayFlag As String = ""
        Dim RecStat As String = ""

        TmpDate = DateFrom
        If Val(Mid(TmpDate, 1, 4)) > 2500 Then DateFrom = Val(Mid(TmpDate, 1, 4)) - 543 & Mid(TmpDate, 5, 4)
        CalDateFrom = GetYear(Mid(DateFrom, 1, 4)) & "-" & Mid(DateFrom, 5, 2) & "-" & Mid(DateFrom, 7, 2)

        DayNo = DateDiff("d", CalDateFrom, CalDateTo) + 1

        CalInt = asIntINC * DayNo

        TmpDate = Mid(DateTo, 1, 6) & MonthEndDate(DateTo)
        If DateTo <> TmpDate Then
            LastMonth = GetYear(Val(Mid(DateTo, 1, 4))) & "-" & Mid(DateTo, 5, 2) & "-" & Mid(DateTo, 7, 2)
            asCurrDate = DateAdd("d", -1, LastMonth).ToString("yyyyMMdd", engDateFormat)
        End If

        cSql = "Select PType From  pAppIntCalulate Where ConID='" & SelectID & "'  And  CalDate = '" & DateTo & "'  "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then PaidType = IIf(IsDBNull(dt3.Rows(0).Item("PType")), "0", dt3.Rows(0).Item("PType"))

        CalPrinc = asPlanAmt - (CalInt + IntBalance)

        If CalPrinc < 0 Then CalPrinc = 0

        If PaidType = "1" Then
            CalPrinc = 0 : asPlanAmt = CalInt + IntBalance
        ElseIf PaidType = "2" Then
            CalPrinc = 0 ': CalInt = asPlanAmt
        End If

        If asExpiry = "E" Then
            CalPrinc = PrincBal
            RecStat = "A"
        ElseIf asExpiry = "P" Then
            CalPrinc = 0 : asPlanAmt = CalInt + IntBalance
            RecStat = "P"
        Else
            RecStat = "A"
        End If

        If CalPrinc < 0 Then CalPrinc = 0

        PenRefer = "T" & Mid(asCalDate, 1, 6) & Format(asNo, "00")

        cSql = "Insert into Tmp_IntPendingBL (PendRefer, ConID, PDate, PNo, RecStatus,PlanPayment, PrincPending, IntPending, " &
                    "PrincBal, IntBal, Principle, IntRate, CalDay, IntBalance, FromDate, CalDate, Flag, CounterRef, DayIntINC) " _
                    & "values ('" & PenRefer & "','" & SelectID & "','" & asCurrDate & "'," & asCurrPno & ",'" & RecStat & "'," & asPlanAmt & "," _
                    & "" & CalPrinc & ", " & CalInt & "," & CalPrinc & ", " & CalInt & "," & asPrinciple & "," & asCurrIntRate & "," & DayNo & "," _
                    & "" & IntBalance & ",'" & DateFrom & "','" & asCalDate & "','" & asExpiry & "','" & asRefer & "'," & asIntINC & ") "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)  ' asFlag to asExpiry

    End Sub

End Module
