Imports System.Data.SqlClient
Imports System.Text
Imports System.IO
Imports System.Drawing.Text

Module modCommon
    Public cPathName As String = Application.StartupPath()
    Public cFileName As String = cPathName & "\AppControl.ini"

    Public pfTH As New PrivateFontCollection()
    Public pfAn As New PrivateFontCollection()
    Public PathTemp As String = Application.StartupPath & "/Template"

    Public cSql As String = ""
    Public Trans As SqlTransaction
    Public db2cm1 As New SqlCommand
    Public dt As New DataTable

    Public cntrn As New SqlConnection
    Public cmdtrn As New SqlCommand
    Public cPathDoc As String = ""
    Public openFileDoc As String = ""
    Public strcn1 As String = ""
    Public db2cn1 As New SqlConnection
    Public db2da1 As New SqlDataAdapter
    Public dt1 As New DataTable
    Public ds1 As New DataSet

    Public strcn2 As String = ""
    Public db2cn2 As New SqlConnection
    Public db2da2 As New SqlDataAdapter
    Public dt2 As New DataTable
    Public ds2 As New DataSet

    Public strcn3 As String = ""
    Public db2cn3 As New SqlConnection
    Public db2da3 As New SqlDataAdapter
    Public dt3 As New DataTable
    Public ds3 As New DataSet

    Public strcn9 As String = ""
    Public db2cn9 As New SqlConnection
    Public db2da9 As New SqlDataAdapter

    Public cRPName As String = ""
    Public cDBName As String = ""
    Public cDBUser As String = ""
    Public cDBPass As String = ""
    Public cServer As String = ""
    Public cPath As String = ""
    Public cPathPic As String = ""

    Public cFolderSIn As String = ""
    Public cFolderLog As String = ""
    Public swerr As StreamWriter
    Public cErrFile As String = ""
    Public cDetail As String = ""
    Public cFolderBack As String = ""
    Public cUserID As String = ""
    Public cUserName As String = ""
    Public cUserGroup As String = ""
    Public cUserLevel As String = ""
    Public cUserRole As String = ""

    Public engDateFormat As IFormatProvider = New Globalization.CultureInfo("en-US").DateTimeFormat
    Public THDateFormat As IFormatProvider = New Globalization.CultureInfo("th-TH").DateTimeFormat
    Public cErrMsg As String = ""
    Public cFindRef As String = ""
    Public cFieldName As String = ""
    Public cSysDate As String = ""
    Public Penalty As Double
    Public Attend As Double
    Public Claim As Double
    Public AttendVat As Double
    Public ClaimVat As Double
    Public cPayDate As String = ""
    Public Days As Integer = 0
    Public SumCal As Double = 0
    Public CalAmt As Double = 0
    Public FrmDate As String = ""
    Public Mrr As Double = 0
    Public SumOuts As Double = 0
    Public LeftPay As Double = 0
    Public TierNo As String = 0
    Public cFlag As String = ""
    Public pRate As Double = 0
    Public RPlus As Double = 0
    Public RMax As Double = 0
    Public RVat As Double = 0
    Public Total As Double = 0
    Public cFormLoad As String = ""
    'Define ตัวแปรสำหรับ Insert และ Update ค่า SmallDateTime
    Public sDD As Integer = Now.Day
    Public sMM As Integer = Now.Month
    Public sYYYY As Integer = Now.Year
    Public sHH As Integer = Now.Hour
    Public sMIN As Integer = Now.Minute
    Public sSS As Integer = Now.Second
    Public sNN As Integer = 0
    Public FlagEdit As String = "NEW"
    Public cSQLDate As String = "DATETIMEFROMPARTS(" & sYYYY & "," & sMM & "," & sDD & "," & sHH & "," & sMIN & "," & sSS & "," & sNN & ")"
    Public pAppID As String = ""
    Public asDiff As String = ""
    Public ChkNumeric As Boolean
    Public _FormStatus As String

    Public Property FormStatus() As String
        Get
            Return _FormStatus
        End Get
        Set(ByVal value As String)
            _FormStatus = value
        End Set
    End Property
    Public Function CreateDailyGL(prDate As String) As String

        Dim dtP As New DataTable
        Dim dtC As New DataTable
        Dim SConId As String = ""
        Dim DPay1 As Double = 0
        Dim DPay2 As Double = 0
        Dim DPay3 As Double = 0
        Dim DPay4 As Double = 0
        Dim CPay1 As Double = 0
        Dim CPay2 As Double = 0
        Dim CPay3 As Double = 0
        Dim CPay4 As Double = 0
        Dim CPay5 As Double = 0
        Dim CPay6 As Double = 0
        Dim CPay7 As Double = 0
        Dim CPay8 As Double = 0
        Dim CPay9 As Double = 0
        Dim CPay10 As Double = 0
        Dim CDesc6 As String = ""
        Dim CDesc7 As String = ""
        Dim CDesc8 As String = ""
        Dim j As Integer = 0
        Dim k As Integer = 0
        Dim TrSeq As Integer = 0
        Dim TrStatus As String = ""
        Dim TrAccCode As String = ""
        Dim TrDate As String = ""
        Dim TrCode As String = ""
        Dim TrBank As String = ""
        Dim TrVouch As String = ""
        Dim TrNature As String = ""
        Dim TrAmt As Double = 0
        Dim TrRefNo As String = ""
        Dim TrRemark As String = ""
        Dim TmpCond As String = ""
        Dim TmpText As String = ""
        Dim TmpValue As String = ""

        cSql = "select top 1 * from pDailyPosting  where TranDate = '" & prDate & "' "
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count > 0 Then TrStatus = dtC.Rows(0).Item("TranStatus")
        dtC.Dispose()
        If TrStatus = "P" Then
            Return "ERROR"
            Exit Function
        End If

        cSql = "Delete pDailyPosting where TranDate = '" & prDate & "' And TranStatus = 'N' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "select * from pDailyTran  where TranDate = '" & prDate & "' Order by TranCode,ConID"
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count <= 0 Then
            dtC.Dispose()
            Return "NODATA"
            Exit Function
        End If
        For j = 0 To dtC.Rows.Count - 1
            SConId = dtC.Rows(j).Item("ConID")
            TrDate = dtC.Rows(j).Item("TranDate")
            TrCode = dtC.Rows(j).Item("TranCode")
            TrRefNo = dtC.Rows(j).Item("ConID")
            TrBank = IIf(IsDBNull(dtC.Rows(j).Item("BankNo")), "", dtC.Rows(j).Item("BankNo"))
            TrRemark = dtC.Rows(j).Item("ConName") & " - " & dtC.Rows(j).Item("ConCar")
            DPay1 = dtC.Rows(j).Item("DAmt01")
            DPay2 = dtC.Rows(j).Item("DAmt02")
            DPay3 = dtC.Rows(j).Item("DAmt03")
            DPay4 = dtC.Rows(j).Item("DAmt04")
            CPay1 = dtC.Rows(j).Item("CAmt01")
            CPay2 = dtC.Rows(j).Item("CAmt02")
            CPay3 = dtC.Rows(j).Item("CAmt03")
            CPay4 = dtC.Rows(j).Item("CAmt04")
            CPay5 = dtC.Rows(j).Item("CAmt05")
            CPay6 = dtC.Rows(j).Item("CAmt06")
            CPay7 = dtC.Rows(j).Item("CAmt07")
            CPay8 = dtC.Rows(j).Item("CAmt08")
            CPay9 = dtC.Rows(j).Item("CAmt09")
            CPay10 = dtC.Rows(j).Item("CAmt10")
            CDesc6 = IIf(IsDBNull(dtC.Rows(j).Item("CType6")), "", dtC.Rows(j).Item("CType6"))
            CDesc7 = IIf(IsDBNull(dtC.Rows(j).Item("CType7")), "", dtC.Rows(j).Item("CType7"))
            CDesc8 = IIf(IsDBNull(dtC.Rows(j).Item("CType8")), "", dtC.Rows(j).Item("CType8"))

            TrVouch = GenerateRunningVoucherNo("VC", TrDate)

            cSql = "SELECT  AccTran, AccSeq, AccCode, AccNature, AccCond, AccValue, AccAmt  " &
                  " FROM mSetGenGL  where AccTran = '" & Trim(TrCode) & "' Order by AccSeq "
            dtP = modCommon.GetExecuteDataTable1(cSql)
            For k = 0 To dtP.Rows.Count - 1
                TrSeq = dtP.Rows(k).Item("AccSeq")
                TrAccCode = dtP.Rows(k).Item("AccCode")
                TrNature = dtP.Rows(k).Item("AccNature")
                TmpText = dtP.Rows(k).Item("AccAmt")
                TmpCond = dtP.Rows(k).Item("AccCond")

                TmpValue = IIf(IsDBNull(dtP.Rows(k).Item("AccValue")), "", dtP.Rows(k).Item("AccValue"))
                If Trim(TmpValue) <> "" Then TrAccCode = TmpValue
                If Trim(TmpCond) = "B" Then
                    cSql = "select sysdate,sysvalue,sysvalue2 from mControl where sysdesc1 = 'GLBANK' " &
                        " And sysdesc2 = 'BANK' and sysdate = '" & Trim(TrBank) & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If dt2.Rows.Count > 0 Then TrAccCode = Trim(dt2.Rows(0).Item("sysvalue"))
                    dt2.Dispose()
                End If

                Select Case Trim(TmpText)
                    Case "DAMT01"
                        TrAmt = DPay1
                    Case "DAMT02"
                        TrAmt = DPay2
                    Case "DAMT03"
                        TrAmt = DPay3
                    Case "DAMT04"
                        TrAmt = DPay4
                    Case "CAMT01"
                        TrAmt = CPay1
                    Case "CAMT02"
                        TrAmt = CPay2
                    Case "CAMT03"
                        TrAmt = CPay3
                    Case "CAMT04"
                        TrAmt = CPay4
                    Case "CAMT05"
                        TrAmt = CPay5
                    Case "CAMT06"
                        TrAmt = CPay6
                    Case "CAMT07"
                        TrAmt = CPay7
                    Case "CAMT08"
                        TrAmt = CPay8
                    Case "CAMT09"
                        TrAmt = CPay9
                    Case "CAMT10"
                        TrAmt = CPay10
                End Select

                If TrAmt > 0 Then
                    cSql = "insert into pDailyPosting (TranDate,TranVouchNo,TranCode, " _
                        & "TranSeq,AccCode,AccNature,TranAmt,TranRefNo,TranRemark,TranStatus,TranNote) values ('" _
                        & TrDate & "','" & TrVouch & "','" & TrCode & "'," & TrSeq & ",'" & TrAccCode & "','" & TrNature & "', " _
                        & TrAmt & ",'" & TrRefNo & "','" & TrRemark & "','N','" & TrBank & "') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If

            Next    '--K
            dtP.Dispose()

        Next   '---J
        dtC.Dispose()

        Return "COMPLETE"

    End Function

    Public Sub CreateDailyTran(prDate As String, prPaid As String)
        ' CAll From DayEnd Process
        Dim dtP As New DataTable
        Dim dtC As New DataTable
        Dim ConName As String = ""
        Dim ConID As String = ""
        Dim ConCar As String = ""
        Dim AppDate As String = ""
        Dim AccDate As String = ""
        Dim DAmt1 As Double = 0
        Dim DAmt2 As Double = 0
        Dim DAmt3 As Double = 0
        Dim DAmt4 As Double = 0
        Dim CAmt1 As Double = 0
        Dim CAmt2 As Double = 0
        Dim CAmt3 As Double = 0
        Dim CAmt4 As Double = 0
        Dim CAmt5 As Double = 0
        Dim CAmt6 As Double = 0
        Dim CAmt7 As Double = 0
        Dim CAmt8 As Double = 0
        Dim CAmt9 As Double = 0
        Dim CAmt10 As Double = 0
        Dim PayWord As String = ""
        Dim SAppID As String = ""
        Dim CTyp6 As String = ""
        Dim CTyp7 As String = ""
        Dim CTyp8 As String = ""
        Dim Batch As String = ""
        Dim TranCD As String = ""
        Dim j As Integer = 0
        Dim n As Integer = 0
        Dim Cnt As Integer = 0
        Dim SysRun As String = Now.ToString("yyyyMMdd", engDateFormat)

        cSql = "Delete pDailyTran where TranDate = '" & prDate & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "select * from pAppExpense where ExpAppvDate = '" & prDate & "' "
        dtP = modCommon.GetExecuteDataTable1(cSql)
        For j = 0 To dtP.Rows.Count - 1
            DAmt1 = dtP.Rows(j).Item("ExpNetAmt1") + dtP.Rows(j).Item("ExpWithTax") - dtP.Rows(j).Item("ExpComm")
            DAmt2 = dtP.Rows(j).Item("ExpComm")
            CAmt3 = dtP.Rows(j).Item("ExpenseAmt") - dtP.Rows(j).Item("ExpCarTax")
            CAmt4 = dtP.Rows(j).Item("ExpWithTax")
            CAmt5 = dtP.Rows(j).Item("ExpCarTax")
            CAmt6 = dtP.Rows(j).Item("ExpNetAmt2")
            AccDate = dtP.Rows(j).Item("DealChqDate")
            AppDate = dtP.Rows(j).Item("ExpAppvDate")
            ConID = dtP.Rows(j).Item("ConID")
            SAppID = dtP.Rows(j).Item("AppID")
            CTyp6 = dtP.Rows(j).Item("DealChqBank")
            CTyp8 = dtP.Rows(j).Item("DealChqNo")

            cSql = "SELECT e.Conid,isnull(Custname,'') + ' ' + isnull(CustLastname,'') as Custname," _
               & "isnull(b.BrandName,'') BrandName,a.LicenceNo as License " _
               & "FROM dbo.pApplication AS a LEFT OUTER JOIN  " _
               & "dbo.mCarBrand AS b ON a.CarBrandID = b.BrandID LEFT OUTER JOIN " _
               & "dbo.vCust0 ON a.AppID = dbo.vCust0.AppID LEFT OUTER JOIN  " _
               & "dbo.pContract AS e ON a.AppID = e.AppID Where a.AppID = '" & SAppID & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                ConName = dt2.Rows(0).Item("Custname")
                ConCar = Trim(dt2.Rows(0).Item("BrandName")) & " " & Trim(dt2.Rows(0).Item("License"))
            End If
            dt2.Dispose()

            cSql = "insert into pDailyTran " _
                 & "(TranDate,PostDate,TranStatus,TranCode,ConID,ConName,ConCar,DAmt01,DAmt02,DAmt03,DAmt04,CAmt01," _
                 & "CAmt02,CAmt03,CAmt04,CAmt05,CAmt06,CAmt07,CAmt08,CAmt09,CAmt10,GenDate,CType6,CType8) values ('" _
                 & AppDate & "','" & AccDate & "','N','CONTRACT','" & ConID & "','" & ConName & "','" & ConCar & "'," _
                 & DAmt1 & "," & DAmt2 & ",0,0,0,0," & CAmt3 & "," & CAmt4 & "," & CAmt5 & "," _
                 & CAmt6 & ",0,0,0,0,'" & SysRun & "','" & CTyp6 & "','" & CTyp8 & "') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Next j
        dtP.Dispose()

        cSql = "select * from pPaymentHeader where PayDate = '" & prDate & "' And Flag = 'F' "
        dtP = modCommon.GetExecuteDataTable1(cSql)

        For j = 0 To dtP.Rows.Count - 1

            DAmt1 = dtP.Rows(j).Item("PaidAmt")
            AccDate = dtP.Rows(j).Item("PayDate")
            AppDate = dtP.Rows(j).Item("PayDate")
            ConID = dtP.Rows(j).Item("ConID")
            Batch = dtP.Rows(j).Item("BankNo")
            If Batch = "SUSPENSE" Then
                TranCD = "PAY-SUSP"
            ElseIf Batch = "BEGIN" Or Batch = "COUNTER" Then
                TranCD = "PAY-DEBT"
            ElseIf Batch = "MANUAL" Or Batch = "O-CONTRACT" Then
                TranCD = "PAY-MAN"
            ElseIf Batch = "BATCH" Then
                TranCD = "PAY-BANK"
            End If

            cSql = "SELECT  top 1 *  FROM View_DetailPayment " _
                 & " where PaidRefNo = '" & dtP.Rows(j).Item("PaidRefNo") & "'  "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then Batch = dt2.Rows(0).Item("BatchType")
            dt2.Dispose()

            cSql = "select AppID from pContract where ConID = '" & ConID & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then SAppID = dt2.Rows(0).Item("AppID")
            dt2.Dispose()

            cSql = "SELECT e.Conid,isnull(Custname,'') + ' ' + isnull(CustLastname,'') as Custname," _
               & "isnull(b.BrandName,'') BrandName,a.LicenceNo as License  " _
               & "FROM dbo.pApplication AS a LEFT OUTER JOIN  " _
               & "dbo.mCarBrand AS b ON a.CarBrandID = b.BrandID LEFT OUTER JOIN " _
               & "dbo.vCust0 ON a.AppID = dbo.vCust0.AppID LEFT OUTER JOIN  " _
               & "dbo.pContract AS e ON a.AppID = e.AppID Where a.AppID = '" & SAppID & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then ConName = dt2.Rows(0).Item("Custname")
            dt2.Dispose()
            ConCar = dtP.Rows(j).Item("PaidRefNo")

            cSql = "SELECT  sum(Paid_Out) as Outs FROM View_DetailPayment " _
                 & " where PaidRefNo = '" & dtP.Rows(j).Item("PaidRefNo") & "' And  Payno <> 0 "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then
                CAmt1 = IIf(IsDBNull(dtC.Rows(0).Item("Outs")), 0, dtC.Rows(0).Item("Outs"))
                CAmt1 = Math.Round(CAmt1, 2)
            End If
            dtC.Dispose()

            cSql = "SELECT  Sum(Paid_Vat) as Vats , Sum(Paid_Discount) as Disc FROM View_DetailPayment " _
                 & " where PaidRefNo = '" & dtP.Rows(j).Item("PaidRefNo") & "'  "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then
                DAmt2 = IIf(IsDBNull(dtC.Rows(0).Item("Disc")), 0, dtC.Rows(0).Item("Disc"))
                CAmt2 = IIf(IsDBNull(dtC.Rows(0).Item("Vats")), 0, dtC.Rows(0).Item("Vats"))
                CAmt2 = Math.Round(CAmt2, 2)
            End If
            dtC.Dispose()

            cSql = "SELECT * FROM View_DetailPayment " _
                 & " where PaidRefNo = '" & dtP.Rows(j).Item("PaidRefNo") & "' And  Payno = 0 "
            dtC = modCommon.GetExecuteDataTable1(cSql)

            For n = 0 To dtC.Rows.Count - 1

                PayWord = IIf(IsDBNull(dtC.Rows(n).Item("PaidType")), "", dtC.Rows(n).Item("PaidType"))
                Select Case PayWord
                    Case "ค่าปรับล่าช้า"
                        CAmt3 = IIf(IsDBNull(dtC.Rows(n).Item("Paid_Penalty")), 0, dtC.Rows(n).Item("Paid_Penalty"))
                    Case "ค่าทวงถาม"
                        CAmt4 = IIf(IsDBNull(dtC.Rows(n).Item("Paid_Out")), 0, dtC.Rows(n).Item("Paid_Out"))
                    Case "ค่าติดตาม"
                        CAmt5 = IIf(IsDBNull(dtC.Rows(n).Item("Paid_Out")), 0, dtC.Rows(n).Item("Paid_Out"))
                    Case Else
                        If Cnt = 0 Then
                            CAmt6 = IIf(IsDBNull(dtC.Rows(n).Item("Paid_Out")), 0, dtC.Rows(n).Item("Paid_Out"))
                            CTyp6 = IIf(IsDBNull(dtC.Rows(n).Item("PaidType")), "", dtC.Rows(n).Item("PaidType"))
                        ElseIf Cnt = 1 Then
                            CAmt7 = IIf(IsDBNull(dtC.Rows(n).Item("Paid_Out")), 0, dtC.Rows(n).Item("Paid_Out"))
                            CTyp7 = IIf(IsDBNull(dtC.Rows(n).Item("PaidType")), "", dtC.Rows(n).Item("PaidType"))
                        ElseIf Cnt = 2 Then
                            CAmt8 = IIf(IsDBNull(dtC.Rows(n).Item("Paid_Out")), 0, dtC.Rows(n).Item("Paid_Out"))
                            CTyp8 = IIf(IsDBNull(dtC.Rows(n).Item("PaidType")), "", dtC.Rows(n).Item("PaidType"))
                        ElseIf Cnt = 3 Then
                            CAmt9 = IIf(IsDBNull(dtC.Rows(n).Item("Paid_Out")), 0, dtC.Rows(n).Item("Paid_Out"))
                        ElseIf Cnt = 4 Then
                            CAmt10 = IIf(IsDBNull(dtC.Rows(n).Item("Paid_Out")), 0, dtC.Rows(n).Item("Paid_Out"))
                        End If
                        Cnt = Cnt + 1
                End Select
            Next n
            dtC.Dispose()

            cSql = "insert into pDailyTran " _
                 & "(TranDate,PostDate,TranStatus,TranCode,ConID,ConName,ConCar,DAmt01,DAmt02,DAmt03,DAmt04, " _
                 & "CAmt01,CAmt02,CAmt03,CAmt04,CAmt05,CAmt06,CAmt07,CAmt08,CAmt09,CAmt10,GenDate, " _
                 & "CType6, CType7, CType8, BankNo) values ('" _
                 & AppDate & "','" & AccDate & "','N','" & TranCD & "','" & ConID & "','" & ConName & "','" & ConCar & "'," _
                 & DAmt1 & "," & DAmt2 & ",0,0," & CAmt1 & "," & CAmt2 & "," & CAmt3 & "," & CAmt4 & "," & CAmt5 & "," & CAmt6 & ",0,0,0,0,'" _
                 & SysRun & "','" & CTyp6 & "','" & CTyp7 & "','" & CTyp8 & "','" & Batch & "') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Next j
        dtP.Dispose()

        cSql = "SELECT  conid, Paydate, paidamount, paymentmethod, ChequeBank, ChequeBranch, ChequeNo, ChequeDate  " _
              & "FROM ppaymentPrepare  WHERE  Paydate= '" & prDate & "' ORDER BY conid "
        dtP = modCommon.GetExecuteDataTable3(cSql)
        For j = 0 To dtP.Rows.Count - 1
            DAmt1 = dtP.Rows(j).Item("paidamount")
            DAmt2 = dtP.Rows(j).Item("paidamount")
            CAmt1 = dtP.Rows(j).Item("paidamount")
            CAmt2 = 0
            AccDate = dtP.Rows(j).Item("ChequeDate")
            AppDate = dtP.Rows(j).Item("Paydate")
            ConID = dtP.Rows(j).Item("ConID")
            Batch = dtP.Rows(j).Item("paymentmethod")
            CTyp6 = dtP.Rows(j).Item("ChequeBank")
            CTyp7 = dtP.Rows(j).Item("ChequeBranch")
            CTyp8 = dtP.Rows(j).Item("ChequeNo")
            If Batch = "ชำระBeginning" Then
                TranCD = "CT-BEGIN"
                CAmt1 = Math.Round((DAmt2 * 100 / 107), 2)
                CAmt2 = Math.Round(DAmt1 - CAmt1, 2)
            ElseIf Batch = "ชำระเงินสด" Then
                TranCD = "CT-CASH"
            ElseIf Batch = "ชำระเชค" Then
                TranCD = "CT-CHEQ"
            Else
                TranCD = "CT-SUSP"
            End If

            cSql = "select AppID from pContract where ConID = '" & ConID & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then SAppID = dt2.Rows(0).Item("AppID")
            dt2.Dispose()

            cSql = "SELECT e.Conid,isnull(Custname,'') + ' ' + isnull(CustLastname,'') as Custname," _
               & "isnull(b.BrandName,'') BrandName,a.LicenceNo as License  " _
               & "FROM dbo.pApplication AS a LEFT OUTER JOIN  " _
               & "dbo.mCarBrand AS b ON a.CarBrandID = b.BrandID LEFT OUTER JOIN " _
               & "dbo.vCust0 ON a.AppID = dbo.vCust0.AppID LEFT OUTER JOIN  " _
               & "dbo.pContract AS e ON a.AppID = e.AppID Where a.AppID = '" & SAppID & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                ConName = dt2.Rows(0).Item("Custname")
                ConCar = Trim(dt2.Rows(0).Item("BrandName")) & " " & Trim(dt2.Rows(0).Item("License"))
            End If
            dt2.Dispose()

            cSql = "insert into pDailyTran " _
                 & "(TranDate,PostDate,TranStatus,TranCode,ConID,ConName,ConCar,DAmt01,DAmt02,DAmt03,DAmt04, " _
                 & "CAmt01,CAmt02,CAmt03,CAmt04,CAmt05,CAmt06,CAmt07,CAmt08,CAmt09,CAmt10,GenDate, " _
                 & "CType6, CType7, CType8, BankNo) values ('" _
                 & AppDate & "','" & AccDate & "','N','" & TranCD & "','" & ConID & "','" & ConName & "','" & ConCar & "'," _
                 & DAmt1 & ",0,0,0," & CAmt1 & "," & CAmt2 & ",0,0,0,0,0,0,0,0,'" & SysRun & "','" _
                 & CTyp6 & "','" & CTyp7 & "','','" & Batch & "') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Next
        dtP.Dispose()

    End Sub

    Public Sub CreateInvoiceFile(prDate As String, prPaid As String)
        Dim SConId As String = ""
        Dim TmpDate As String = ""
        Dim SAppID As String = ""
        Dim TmpLeft As Double = 0
        Dim ToTalAmt As Double = 0
        Dim PAmt As Double = 0
        Dim dtP As New DataTable
        Dim dtC As New DataTable
        Dim RepName As String = ""
        Dim RepCar As String = ""
        Dim RepRegist As String = ""
        Dim RepType As String = ""
        Dim RepConId As String = ""
        Dim RepDate As String = ""
        Dim PayOuts As Double = 0
        Dim PaySOuts As Double = 0
        Dim PayPen As Double = 0
        Dim PayClaim As Double = 0
        Dim PayAttend As Double = 0
        Dim PayExp As Double = 0
        Dim TotAmt As Double = 0
        Dim SumTotal As Double = 0
        Dim PayWord As String = ""
        Dim Penalty As String = ""

        cSql = "Delete TmpInvoice where PaidRef = '" & prPaid & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "select * from View_DetailPayment  where PaidRefNo ='" & prPaid & "' "
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count > 0 Then
            RepConId = dtC.Rows(0).Item("ConID")
            RepDate = dtC.Rows(0).Item("Paydate")
        End If
        dtC.Dispose()

        cSql = "select ConID,LastPayDate,AppID from pContract  where  ConID ='" & RepConId & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then SAppID = dt2.Rows(0).Item("AppID")
        dt2.Dispose()

        Dim RVat As Double = 0
        cSql = "select sysdate,sysvalue from mControl where sysdesc1 = 'RATE' And sysdesc2 = 'VAT'" &
               "and sysdate = (select Max(sysdate) from mControl where sysdesc1 = 'RATE' And sysdesc2 = 'VAT') "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then RVat = Val(dt3.Rows(0).Item("sysvalue"))
        dt3.Dispose()

        Dim SPeriod As Integer = 0
        Dim SDate As String = ""
        Dim SumOut As Double = 0
        Dim SumVat As Double = 0
        Dim PEOuts As Double = 0
        Dim PEVats As Double = 0

        cSql = "SELECT e.Conid,isnull(Custname,'') + ' ' + isnull(CustLastname,'') as Custname,PPayAmt, PPayVatAmt," _
               & "isnull(b.BrandName,'') BrandName,a.LicenceNo as License,e.OutsAmt as Outs,e.OutsVat as Vats  , CustCardID  " _
               & "FROM dbo.pApplication AS a LEFT OUTER JOIN  " _
               & "dbo.mCarBrand AS b ON a.CarBrandID = b.BrandID LEFT OUTER JOIN " _
               & "dbo.vCust0 ON a.AppID = dbo.vCust0.AppID LEFT OUTER JOIN  " _
               & "dbo.pContract AS e ON a.AppID = e.AppID Where a.AppID = '" & SAppID & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            RepName = dt2.Rows(0).Item("Custname")
            RepRegist = dt2.Rows(0).Item("License")
            RepCar = dt2.Rows(0).Item("CustCardID") & RepConId & Mid(RepConId, 7, 2)
            PEOuts = dt2.Rows(0).Item("PPayAmt")
            PEVats = dt2.Rows(0).Item("PPayVatAmt")
        End If
        dt2.Dispose()


        cSql = "select Sum(Outs_VatValue) as Outs, Sum(Outs_Vatperiod) as Vats from pPaymentPartial_Det " &
            " where  ConID ='" & RepConId & "' And  PPayPeriodDate <= '" & RepDate & "'  "

        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            SumOut = dt2.Rows(0).Item("Outs")
            SumVat = dt2.Rows(0).Item("Vats")
            SumTotal = dt2.Rows(0).Item("Outs") + dt2.Rows(0).Item("Vats")
        End If
        dt2.Dispose()

        cSql = "SELECT sum(Outs_Other+Outs_OtherVat+Outs_Other2+Outs_OtherVat2+Outs_Other3+" &
              "Outs_OtherVat3+Outs_Other4+Outs_OtherVat4+Outs_Other5+Outs_OtherVat5) as SumExp" &
              " FROM pPaymentCollect  where conid = '" & RepConId & "' and isnull(paystatus,'N') = 'N'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            If IsDBNull(dt2.Rows(0).Item("SumExp")) Then
                PayExp = 0
            Else
                PayExp = dt2.Rows(0).Item("SumExp")
            End If
        End If
        dt2.Dispose()

        cSql = "SELECT sum(Outs_attention+ Outs_attentionVat) as SumExp" &
              " FROM pPaymentCollect  where conid = '" & RepConId & "' and isnull(paystatus,'N') = 'N'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            If IsDBNull(dt2.Rows(0).Item("SumExp")) Then
                PayAttend = 0
            Else
                PayAttend = dt2.Rows(0).Item("SumExp")
            End If
        End If

        dt2.Dispose()

        Penalty = CalulatePenaltyView(RepConId, RepDate, "V") 'SearchPenalty(SelectID.Text, SelectDate.Text)
        CalulatePeriod(RepConId, RepDate)
        PayClaim = Claim * (100 + RVat) / 100

        If Mid(RepConId, 1, 5) < "30858" Then
            Dim LeftP As Double = 0
            Dim TierN As String = ""
            LeftP = SumOut / PEOuts
            cSql = "select * from mControl where cast(sysValue as float) <=" & LeftP & " And  cast(sysValue2 as float) >=" & LeftP & " And sysDesc1 = 'TIER' "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then TierN = dtC.Rows(0).Item("sysValue3") Else TierN = "TIER1"
            dtC.Dispose()

            cSql = "select * from mControl where  sysDesc1 = 'CHARGE' And sysDesc2 ='" & TierN & "' "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then Claim = dtC.Rows(0).Item("sysValue") Else Claim = 0
            dtC.Dispose()
            PayClaim = Claim * (100 + RVat) / 100
        End If

        Dim pNo As Integer = 0
        Dim NextDate As String = ""
        Dim Note2 As String = ""

        cSql = "select top 1 ConID, Payno, PPayPeriodDate, Sum_outs  from  pPaymentPartial_Det " &
            " where  ConID ='" & RepConId & "' And  PPayPeriodDate > '" & RepDate & "'  "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            NextDate = dt2.Rows(0).Item("PPayPeriodDate")
            pNo = dt2.Rows(0).Item("Payno")
            PayOuts = dt2.Rows(0).Item("Sum_outs")
        End If
        dt2.Dispose()

        cSql = "insert into TmpInvoice " _
            & "(PaidRef,PayDate,ConID,PayNo,PeriodDate,PayAmt,SPayAmt,Penalty,Claim,Attend,Expense,ConName,ConRegist,ConCar) values ('" _
            & prPaid & "','" & RepDate & "','" & RepConId & "'," & pNo & ",'" & NextDate & "'," & PayOuts & "," & SumTotal & "," & CDec(ChkNumber(Penalty)) & "," _
            & PayClaim & "," & PayAttend & "," & PayExp & ",'" & RepName & "','" & RepRegist & "','" & RepCar & "') "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub CreateReceiptFile(prDate As String, prPaid As String)
        ' CAll From DayEnd Process
        Dim dtP As New DataTable
        Dim dtC As New DataTable
        Dim RepNo As String = ""
        Dim RepType As String = ""
        Dim RepNote As String = ""
        Dim RepBank As String = ""
        Dim RepBatch As String = ""
        Dim RepConId As String = ""
        Dim PayOuts As Double = 0
        Dim PayVats As Double = 0
        Dim PayPen As Double = 0
        Dim PayDisc As Double = 0
        Dim TotAmt As Double = 0
        Dim SumOutAmt As Double = 0
        Dim PeriodPay As Double = 0
        Dim PayWord As String = ""
        Dim Seq As Integer = 0
        Dim Lne As Integer = 0
        Dim Note1 As String = ""
        Dim RepDate As String = ""
        Dim VatDate As String = ""
        Dim GOut As Double = 0
        Dim GVat As Double = 0
        Dim PenType As String = ""
        Dim DiscType As String = ""
        Dim MaxR As Double = 0
        Dim MinR As Double = 0
        Dim PayBy As String = ""

        cSql = "Delete TmpPayHead where PaidRef = '" & prPaid & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        cSql = "Delete TmpPayDet where PaidRef = '" & prPaid & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "select * from View_DetailPayment  where PaidRefNo ='" & prPaid & "' "
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count > 0 Then
            RepConId = dtC.Rows(0).Item("ConID")
            RepDate = dtC.Rows(0).Item("Paydate")
            RepBank = dtC.Rows(0).Item("BatchType")
            RepBatch = dtC.Rows(0).Item("BankNo")
        End If
        dtC.Dispose()
        If RepBank = "" Then
            PayBy = "หักชำระงวดแรก"
        Else
            PayBy = "ชำระโดยโอนเงินผ่าน " & RepBank
        End If

        cSql = "select distinct(ReceiptNo) as Receipt from View_DetailPayment " &
               " where PaidRefNo = '" & prPaid & "' And ReceiptNo <> ''" &
               " Union select distinct(ReceiptVat) as Receipt from View_DetailPayment " &
               " where PaidRefNo = '" & prPaid & "' And ReceiptVat <> ''"
        dtP = modCommon.GetExecuteDataTable1(cSql)
        If dtP.Rows.Count > 0 Then  '---- Get Period Payment
            cSql = "select a.ConID,b.AppId,PPayTotal,PPayAmt from pContract a, pApplication b " &
                   " where a.AppID = b.AppID And ConID='" & RepConId & "' "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then PeriodPay = dtC.Rows(0).Item("PPayAmt")
            dtC.Dispose()
        End If
        For n = 0 To dtP.Rows.Count - 1
            RepNo = dtP.Rows(n).Item("Receipt")
            RepType = Mid(RepNo, 1, 3)
            If RepType = "RPE" Then    '  Other Expense
                If Seq = 2 Then Seq = 1 Else Seq = Seq + 1
                Lne = 0
                cSql = "select sum(Paid_Out) as SOut, sum(Paid_Vat) as SVat from pPaymentDetail where PaidRefNo = '" & prPaid & "' " &
                       "And ConID = '" & RepConId & "' And ReceiptNo = '" & RepNo & "' And PayNo = 0  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then
                    GOut = IIf(IsDBNull(dt3.Rows(0).Item("SOut")), 0, dt3.Rows(0).Item("SOut"))
                    GVat = IIf(IsDBNull(dt3.Rows(0).Item("SVat")), 0, dt3.Rows(0).Item("SVat"))
                End If
                dt3.Dispose()

                TotAmt = Math.Round(GOut + GVat, 2)
                PayWord = GetAmtThaiWord(Format(TotAmt, "#0.00"))
                If GVat = 0 Then
                    RepNote = "ใบเสร็จรับเงิน"
                Else
                    RepNote = "ใบเสร็จรับเงิน/ใบกำกับภาษี"
                End If

                cSql = "insert into TmpPayHead (ConID, Paydate, Payseq, DocNumber, DocHead, DocAmount, PaidRef, HeadFlag, DocTotal, PaidBy) values ('" _
                    & RepConId & "','" & RepDate & "',1,'" & RepNo & "','" & RepNote & "','" & PayWord & "','" & prPaid & "'," & Seq & "," & TotAmt & ",'" & PayBy & "') "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                cSql = "select * from pPaymentDetail where PaidRefNo = '" & prPaid & "' " &
                       "And ConID = '" & RepConId & "' And ReceiptNo = '" & RepNo & "' And PayNo = 0 order by LnNo "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                For j = 0 To dt3.Rows.Count - 1
                    Lne = Lne + 1
                    Note1 = dt3.Rows(j).Item("PaidType")
                    PayOuts = dt3.Rows(j).Item("Paid_Out")
                    PayVats = dt3.Rows(j).Item("Paid_Vat")
                    cSql = "insert into TmpPayDet (ConID, DocNumber, DocSeq, DocDetail, DocAmt, DocVat, PaidRef) values ('" _
                        & RepConId & "','" & RepNo & "'," & Lne & ",'" & Note1 & "'," & PayOuts & "," & PayVats & ",'" & prPaid & "') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                Next    '   nextj
                dt3.Dispose()

            ElseIf RepType = "RCH" Then  '-----------Pay Period Amount and Penalty
                Seq = Seq + 1
                Lne = 0
                cSql = "select sum(Paid_Out) as SOut from pPaymentDetail where PaidRefNo = '" & prPaid & "' " &
                       "And ConID = '" & RepConId & "' And ReceiptNo = '" & RepNo & "' And PayNo <> 0  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then SumOutAmt = IIf(IsDBNull(dt3.Rows(0).Item("SOut")), 0, dt3.Rows(0).Item("SOut"))
                dt3.Dispose()

                cSql = "select  Paid_Penalty, Paid_Discount,PaidType from pPaymentDetail where PaidRefNo = '" & prPaid & "' " &
                       "And ConID = '" & RepConId & "' And ReceiptNo = '" & RepNo & "' And PayNo = 0  "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                For j = 0 To dt3.Rows.Count - 1
                    GOut = IIf(IsDBNull(dt3.Rows(0).Item("Paid_Penalty")), 0, dt3.Rows(0).Item("Paid_Penalty"))
                    GVat = IIf(IsDBNull(dt3.Rows(0).Item("Paid_Discount")), 0, dt3.Rows(0).Item("Paid_Discount"))
                    If GOut > 0 Then PayPen = GOut : PenType = IIf(IsDBNull(dt3.Rows(0).Item("PaidType")), "", dt3.Rows(0).Item("PaidType"))
                    If GVat > 0 Then PayDisc = GVat : DiscType = IIf(IsDBNull(dt3.Rows(0).Item("PaidType")), "", dt3.Rows(0).Item("PaidType"))
                Next
                dt3.Dispose()

                TotAmt = Math.Round(SumOutAmt + PayPen - PayDisc, 2)
                PayWord = GetAmtThaiWord(Format(TotAmt, "#0.00"))
                RepNote = "ใบเสร็จรับเงินค่างวด"
                SumOutAmt = 0

                cSql = "insert into TmpPayHead (ConID, Paydate, Payseq, DocNumber, DocHead, DocAmount, PaidRef, HeadFlag, DocTotal,PaidBy) values ('" _
                    & RepConId & "','" & RepDate & "',1,'" & RepNo & "','" & RepNote & "','" & PayWord & "','" & prPaid & "'," & Seq & "," & TotAmt & ",'" & PayBy & "') "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                cSql = "select  min(payno) as Mn, max(payno) as Mx  from View_DetailPayment where PaidRefNo = '" & prPaid & "' " &
                       "And ConID = '" & RepConId & "' And ReceiptNo = '" & RepNo & "' And PayNo <> 0  And Paid_Out > 0"
                dtC = modCommon.GetExecuteDataTable1(cSql)
                If dtC.Rows.Count > 0 Then
                    MinR = IIf(IsDBNull(dtC.Rows(0).Item("Mn")), 0, dtC.Rows(0).Item("Mn"))
                    MaxR = IIf(IsDBNull(dtC.Rows(0).Item("Mx")), 0, dtC.Rows(0).Item("Mx"))
                End If
                dtC.Dispose()

                cSql = "select Paid_Out as Paid_Out from pPaymentDetail where PaidRefNo = '" & prPaid & "' " &
                       "And ConID = '" & RepConId & "' And ReceiptNo = '" & RepNo & "' And PayNo = " & MaxR & " "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then

                    PayOuts = dt3.Rows(0).Item("Paid_Out")

                    If PayOuts <> PeriodPay Then
                        Lne = Lne + 1
                        cSql = "select sum(Paid_Out) as Paid_Out from pPaymentDetail where PaidRefNo = '" & prPaid & "' " &
                               "And ConID = '" & RepConId & "' And ReceiptNo = '" & RepNo & "' " &
                               " And PayNo >= " & MinR & " And PayNo < " & MaxR & " "
                        dtC = modCommon.GetExecuteDataTable1(cSql)
                        If dtC.Rows.Count > 0 Then
                            Lne = Lne + 1
                            PayVats = dtC.Rows(0).Item("Paid_Out")
                            Note1 = " ค่างวด งวดที่ " & MinR & " - " & MaxR - 1
                            cSql = "insert into TmpPayDet (ConID, DocNumber, DocSeq, DocDetail, DocAmt, DocVat, PaidRef) values ('" _
                                    & RepConId & "','" & RepNo & "'," & Lne & ",'" & Note1 & "'," & PayVats & ",0,'" & prPaid & "') "
                            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                        End If
                        dtC.Dispose()

                        Lne = Lne + 1
                        Note1 = " ค่างวด งวดที่ " & MaxR & " บางส่วน"
                        cSql = "insert into TmpPayDet (ConID, DocNumber, DocSeq, DocDetail, DocAmt, DocVat, PaidRef) values ('" _
                            & RepConId & "','" & RepNo & "'," & Lne & ",'" & Note1 & "'," & PayOuts & ",0,'" & prPaid & "') "
                        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    Else   '----- Case Max Period Full 
                        cSql = "select sum(Paid_Out) as Paid_Out from pPaymentDetail where PaidRefNo = '" & prPaid & "' " &
                               "And ConID = '" & RepConId & "' And ReceiptNo = '" & RepNo & "' " &
                               " And PayNo >= " & MinR & " And PayNo <= " & MaxR & " "
                        dtC = modCommon.GetExecuteDataTable1(cSql)
                        If dtC.Rows.Count > 0 Then
                            Lne = Lne + 1
                            PayOuts = dtC.Rows(0).Item("Paid_Out")
                            If PayOuts <> PeriodPay Then
                                Note1 = " งวดที่ " & MinR & " - " & MaxR - 1
                                cSql = "insert into TmpPayDet (ConID, DocNumber, DocSeq, DocDetail, DocAmt, DocVat, PaidRef) values ('" _
                                    & RepConId & "','" & RepNo & "'," & Lne & ",'" & Note1 & "'," & PayOuts & ",0,'" & prPaid & "') "
                                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                            End If
                        End If
                        dtC.Dispose()
                    End If
                End If
                dt3.Dispose()

                If PayPen > 0 Then
                    Lne = Lne + 1
                    cSql = "insert into TmpPayDet (ConID, DocNumber, DocSeq, DocDetail, DocAmt, DocVat, PaidRef) values ('" _
                        & RepConId & "','" & RepNo & "'," & Lne & ",'" & PenType & "'," & PayPen & ",0,'" & prPaid & "') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If
                If PayDisc > 0 Then
                    Lne = Lne + 1
                    cSql = "insert into TmpPayDet (ConID, DocNumber, DocSeq, DocDetail, DocAmt, DocVat, PaidRef) values ('" _
                        & RepConId & "','" & RepNo & "'," & Lne & ",'" & DiscType & "'," & PayDisc & ",0,'" & prPaid & "') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If

            ElseIf RepType = "RCV" Or RepType = "ROV" Then
                Lne = 1
                If Seq = 2 Then Seq = 1 Else Seq = Seq + 1

                cSql = "select  PayNo, Paid_Vat,PeriodDate,Paydate from View_DetailPayment where PaidRefNo = '" & prPaid & "' " &
                       "And ConID = '" & RepConId & "' And ReceiptVat = '" & RepNo & "' "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then
                    Note1 = " ภาษีมูลค่าเพิ่มงวดที่ " & dt3.Rows(0).Item("PayNo")
                    PayOuts = dt3.Rows(0).Item("Paid_Vat")
                    TotAmt = Math.Round(PayOuts, 2)
                    PayWord = GetAmtThaiWord(Format(TotAmt, "#0.00"))
                    RepNote = "ใบกำกับภาษีค่างวด"
                    If RepType = "ROV" Then
                        VatDate = dt3.Rows(0).Item("PeriodDate")
                    Else
                        VatDate = dt3.Rows(0).Item("Paydate")
                    End If

                    cSql = "insert into TmpPayHead (ConID, Paydate, Payseq, DocNumber, DocHead, DocAmount, PaidRef, HeadFlag,DocTotal,PaidBy) values ('" _
                        & RepConId & "','" & RepDate & "',1,'" & RepNo & "','" & RepNote & "','" & PayWord & "','" & prPaid & "'," & Seq & "," & TotAmt & ",'" & PayBy & "') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    'cSql = "insert into TmpPayDet (ConID, DocNumber, DocSeq, DocDetail, DocAmt, DocVat, PaidRef) values ('" _
                    '    & RepConId & "','" & RepNo & "'," & Lne & ",'" & Note1 & "'," & PayOuts & ",0,'" & prPaid & "') "
                    cSql = "insert into TmpPayDet (ConID, DocNumber, DocSeq, DocDetail, DocAmt, DocVat, PaidRef) values ('" _
                        & RepConId & "','" & RepNo & "'," & Lne & ",'" & Note1 & "'," & PeriodPay & "," & PayOuts & ",'" & prPaid & "') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                End If
                dt3.Dispose()

            End If

        Next
        dtP.Dispose()

    End Sub

    Public Function CalulatePenaltyView(cConID As String, RDate As String, cMode As String) As String
        Dim PenAdjust As Double = 0
        Dim PenPayable As Double = 0
        Dim PenFlag As String = ""
        Dim SumAmt As Double = 0
        Dim TmpAmt As Double = 0
        Dim LastDate As String = ""
        Dim LastPaidDate As String = ""
        Dim LastOutsDate As String = ""
        Dim UpFromDate As String = ""
        Dim TmpDate As String = ""
        Dim PayNo As Double = 0
        Dim dtP As New DataTable
        Dim SAppID As String = ""
        Dim LoanAmt As Double = 0
        Dim TotalAmt As Double = 0
        Dim ChkAmt As Double = 0

        cSql = "select AppID,isnull(PENALTYCAL,0) as LeftAmt,isnull(PENALTYPAID,0) as PayableAmt, isnull(PenFlag,'N') as PenFlag, " &
            " isnull(LastPayDate,'') as LastPay, isnull(updatePenaltyDate,'') as LastOuts from pContract where ConID='" & cConID & "' "
        dtP = modCommon.GetExecuteDataTable1(cSql)
        If dtP.Rows.Count > 0 Then
            PenAdjust = 0 'Val(dtP.Rows(0).Item("LeftAmt"))
            PenPayable = Val(dtP.Rows(0).Item("PayableAmt"))
            PenFlag = dtP.Rows(0).Item("PenFlag")
            SAppID = dtP.Rows(0).Item("AppID")
            LastPaidDate = dtP.Rows(0).Item("LastPay")
            LastOutsDate = dtP.Rows(0).Item("LastOuts")
        End If
        dtP.Dispose()

        cSql = "select PPayAmt, PPayVatAmt, PPayTotal from pApplication  where  AppID ='" & SAppID & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            LoanAmt = dt2.Rows(0).Item("PPayAmt")
            TotalAmt = dt2.Rows(0).Item("PPayTotal")
        End If
        dt2.Dispose()

        SumCal = 0

        cSql = "select * from mControl where sysdesc1 = 'RATE' And sysdesc2 = 'PENALTY'  "
        dtP = modCommon.GetExecuteDataTable1(cSql)
        If dtP.Rows.Count > 0 Then
            RPlus = Val(dtP.Rows(0).Item("sysvalue"))
            RMax = Val(dtP.Rows(0).Item("sysvalue2"))
        End If
        dtP.Dispose()
        cSql = "select sysdate,sysvalue from mControl where sysdesc1 = 'RATE' And sysdesc2 = 'VAT'" &
            "and sysdate = (select Max(sysdate) from mControl where sysdesc1 = 'RATE' And sysdesc2 = 'VAT') "
        dtP = modCommon.GetExecuteDataTable1(cSql)
        If dtP.Rows.Count > 0 Then RVat = Val(dtP.Rows(0).Item("sysvalue"))
        dtP.Dispose()

        cPayDate = Val(Mid(RDate, 1, 4)) - 543 & "-" & Mid(RDate, 5, 2) & "-" & Mid(RDate, 7, 2)

        If Mid(cConID, 1, 5) < "30858" Then   ' Check Old Contract
            cFlag = "S" : pRate = 0
        Else
            cFlag = "N"
            cSql = "select PEffRate  from pContract where ConID='" & cConID & "' "
            dtP = modCommon.GetExecuteDataTable1(cSql)
            If dtP.Rows.Count > 0 Then
                pRate = Val(Format(dtP.Rows(0).Item("PEffRate"), "#0.0000")) + RPlus
                If pRate > RMax Then pRate = RMax
            End If
            dtP.Dispose()
        End If

        If cMode = "V" Then
            cSql = "Delete pOutsPenalty  where ConID='" & cConID & "' And OType = 'V' "
        Else
            cSql = "Delete pOutsPenalty  where ConID='" & cConID & "' And UpdateDate = '" & RDate & "' And  OType <> 'V' "
        End If
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If cFlag = "S" Then   'Old Contract
            cSql = "select Payno, PPayPeriodDate, Status, Outs_Vatperiod, Outs_VatValue, Sum_outs, UpdateDate  " &
               "from pPaymentPartial_Det where ConID='" & cConID & "' And  PPayPeriodDate <= '" & RDate & "' And Sum_outs > 0 "
            dtP = modCommon.GetExecuteDataTable1(cSql)
            For n = 0 To dtP.Rows.Count - 1
                PayNo = dtP.Rows(n).Item("Payno")
                TmpDate = dtP.Rows(n).Item("PPayPeriodDate")
                ChkAmt = dtP.Rows(n).Item("Sum_outs")

                cSql = "select MRR10PC from mMRR where MRRDATEFROM <='" & TmpDate & "' And  MRRDATETO >='" & TmpDate & "' "
                dt3 = modCommon.GetExecuteDataTable1(cSql)
                If dt3.Rows.Count > 0 Then Mrr = Val(dt3.Rows(0).Item("MRR10PC")) Else Mrr = 17.12
                dt3.Dispose()

                FrmDate = Val(Mid(dtP.Rows(n).Item("PPayPeriodDate"), 1, 4)) - 543 & "-" & Mid(dtP.Rows(n).Item("PPayPeriodDate"), 5, 2) _
                         & "-" & Mid(dtP.Rows(n).Item("PPayPeriodDate"), 7, 2)
                TmpDate = LastPaidDate
                If TmpDate = "" Then  '(ChkAmt = LoanAmt) Or
                    LastDate = FrmDate
                Else
                    If LastPaidDate < dtP.Rows(n).Item("PPayPeriodDate") Then
                        LastDate = FrmDate
                    Else
                        'If (ChkAmt = LoanAmt) Then
                        '    LastDate = FrmDate
                        'Else
                        LastDate = Val(Mid(TmpDate, 1, 4)) - 543 & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
                        'End If
                    End If
                End If
                UpFromDate = Val(Mid(LastDate, 1, 4)) + 543 & Mid(LastDate, 6, 2) & Mid(LastDate, 9, 2)

                Days = DateDiff("d", LastDate, cPayDate)   'DateDiff("d", FrmDate, cPayDate)
                If Days > 0 Then
                    CalAmt = Val(Format((dtP.Rows(n).Item("Outs_VatValue") * (100 + RVat) / 100) * (Days / 365) * (Mrr / 100), "#0.000"))
                    cSql = "insert into pOutsPenalty (ConID,Payno,OType,PPayPeriodDate,Outs_VatValue,CalDay,Penalty,UpdateDate,SumPenalty,PaidPenalty,PenRate) values ('" _
                & cConID & "','" & dtP.Rows(n).Item("Payno") & "','" & cMode & "','" & UpFromDate & "','" _
                & dtP.Rows(n).Item("Outs_VatValue") & "'," & Days & "," & CalAmt & ",'" & RDate & "'," & PenAdjust & "," & PenPayable & "," & pRate & ") "
                    'cSql = "insert into pOutsPenalty (ConID,Payno,OType,PPayPeriodDate,Outs_VatValue,CalDay,Penalty,UpdateDate,SumPenalty,PaidPenalty,PenRate) values ('" _
                    '    & cConID & "','" & dtP.Rows(n).Item("Payno") & "','V','" & dtP.Rows(n).Item("PPayPeriodDate") & "','" _
                    '    & dtP.Rows(n).Item("Outs_VatValue") & "'," & Days & "," & CalAmt & ",'" & RDate & "'," & PenAdjust & "," & PenPayable & "," & pRate & ") "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    SumCal = SumCal + CalAmt
                    SumOuts = SumOuts + dtP.Rows(n).Item("Sum_outs")
                End If
            Next
            dtP.Dispose()
        Else    '----   Case New Contract
            cSql = "select Payno, PPayPeriodDate, LastCal, Outs_Vatperiod, Outs_VatValue, Sum_outs, UpdateDate  " &
               "from pPaymentPartial_Det where ConID='" & cConID & "' And  PPayPeriodDate <= '" & RDate & "' And Sum_outs > 0 "
            dtP = modCommon.GetExecuteDataTable1(cSql)
            For n = 0 To dtP.Rows.Count - 1
                PayNo = dtP.Rows(n).Item("Payno")
                ChkAmt = dtP.Rows(n).Item("Sum_outs")
                FrmDate = Val(Mid(dtP.Rows(n).Item("PPayPeriodDate"), 1, 4)) - 543 & "-" & Mid(dtP.Rows(n).Item("PPayPeriodDate"), 5, 2) _
                         & "-" & Mid(dtP.Rows(n).Item("PPayPeriodDate"), 7, 2)
                'TmpDate = IIf(IsDBNull(dtP.Rows(n).Item("UpdateDate")), "", dtP.Rows(n).Item("UpdateDate"))
                TmpDate = LastPaidDate
                If TmpDate = "" Then   '(ChkAmt = TotalAmt) Or 
                    LastDate = FrmDate
                Else
                    If LastPaidDate < dtP.Rows(n).Item("PPayPeriodDate") Then
                        LastDate = FrmDate
                    Else
                        'If (ChkAmt = TotalAmt) Then
                        '    LastDate = FrmDate
                        'Else
                        LastDate = Val(Mid(TmpDate, 1, 4)) - 543 & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
                        'End If
                    End If
                End If
                UpFromDate = Val(Mid(LastDate, 1, 4)) + 543 & Mid(LastDate, 6, 2) & Mid(LastDate, 9, 2)

                Days = DateDiff("d", LastDate, cPayDate)   'DateDiff("d", FrmDate, cPayDate)
                If Days > 0 Then
                    CalAmt = Val(Format((dtP.Rows(n).Item("Sum_outs") * (Days / 365) * (pRate / 100)), "#0.000"))
                    cSql = "insert into pOutsPenalty (ConID, Payno,OType, PPayPeriodDate, Outs_VatValue, CalDay, Penalty, UpdateDate,SumPenalty,PaidPenalty,PenRate) values ('" _
                & cConID & "','" & dtP.Rows(n).Item("Payno") & "','" & cMode & "','" & UpFromDate & "','" _
                & dtP.Rows(n).Item("Sum_outs") & "'," & Days & "," & CalAmt & ",'" & RDate & "'," & PenAdjust & "," & PenPayable & "," & pRate & ") "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    SumCal = SumCal + CalAmt     'Math.Round(CalAmt, 0)
                    SumOuts = SumOuts + dtP.Rows(n).Item("Sum_outs")
                End If
            Next
            dtP.Dispose()
        End If
        TmpAmt = Math.Round(SumCal, 0) '- PenAdjust + PenPayable
        Penalty = Format(TmpAmt, "#,##0.00")    'Format(SumCal, "#,##0.00")
        CalulatePenaltyView = Format(Penalty, "#,##0.00")

    End Function

    Public Sub CalulatePeriod(cConID As String, RDate As String)
        Dim dtC As New DataTable
        Dim LastPay As String = ""
        Dim FirstPay As String = ""
        Dim SumAmt As Double = 0
        Dim PeriodAmt As Double = 0

        cSql = "select LastPayDate from pContract  where  ConID='" & cConID & "' "
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count > 0 Then LastPay = IIf(IsDBNull(dtC.Rows(0).Item("LastPayDate")), "", dtC.Rows(0).Item("LastPayDate")) Else LastPay = ""
        dtC.Dispose()

        If Mid(LastPay, 1, 6) = Mid(RDate, 1, 6) Then
            Claim = 0 : Attend = 0
            ClaimVat = 0 : AttendVat = 0
            Exit Sub
        End If

        cSql = "select a.ConID,b.AppId,PPayTotal,PPayFirstDate,PPayAmt from pContract a, pApplication b " &
               " where a.AppID = b.AppID And ConID='" & cConID & "' "
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count > 0 Then
            Total = dtC.Rows(0).Item("PPayTotal")
            PeriodAmt = dtC.Rows(0).Item("PPayAmt")
            FirstPay = IIf(IsDBNull(dtC.Rows(0).Item("PPayFirstDate")), "", dtC.Rows(0).Item("PPayFirstDate"))
        Else
            Total = 0 : PeriodAmt = 0
        End If
        dtC.Dispose()
        If FirstPay = "" Then FirstPay = RDate

        If Mid(FirstPay, 7, 2) = Mid(RDate, 7, 2) Then
            cSql = "select ISNULL(sum(Sum_outs),0) as Sum_Outs, ISNULL(sum( Outs_VatValue),0) as Outs from pPaymentPartial_Det " &
                   " where ConID='" & cConID & "' And  PPayPeriodDate < '" & RDate & "' And Sum_Outs > 0 "
        Else
            cSql = "select ISNULL(sum(Sum_outs),0) as Sum_Outs, ISNULL(sum( Outs_VatValue),0) as Outs from pPaymentPartial_Det " &
                   " where ConID='" & cConID & "' And  PPayPeriodDate <= '" & RDate & "' And Sum_Outs > 0 "
        End If
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count > 0 Then
            SumOuts = IIf(IsDBNull(dtC.Rows(0).Item("Sum_outs")), 0, dtC.Rows(0).Item("Sum_outs"))
            SumAmt = IIf(IsDBNull(dtC.Rows(0).Item("Outs")), 0, dtC.Rows(0).Item("Outs"))
        Else
            SumOuts = 0 : SumAmt = 0
        End If
        dtC.Dispose()

        If Mid(cConID, 1, 5) >= "30858" Then
            LeftPay = Format((SumOuts / Total), "#0.00")
        Else
            LeftPay = Format((SumAmt / PeriodAmt), "#0.00")
        End If

        If LeftPay >= 1 Then
            cSql = "select * from mControl where cast(sysValue as float) <=" & LeftPay & " And  cast(sysValue2 as float) >=" & LeftPay & " And sysDesc1 = 'TIER' "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then TierNo = dtC.Rows(0).Item("sysValue3") Else TierNo = "TIER1"
            dtC.Dispose()

            cSql = "select * from mControl where  sysDesc1 = 'CHARGE' And sysDesc2 ='" & TierNo & "' "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If dtC.Rows.Count > 0 Then
                If Mid(cConID, 1, 5) < "30858" Then  ' Old Contract
                    If IsDBNull(dtC.Rows(0).Item("sysValue3")) Or Trim(dtC.Rows(0).Item("sysValue3")) = "" Then
                        Claim = 0
                    Else
                        Claim = CDec(dtC.Rows(0).Item("sysValue3"))
                    End If
                Else
                    If IsDBNull(dtC.Rows(0).Item("sysValue")) Or Trim(dtC.Rows(0).Item("sysValue")) = "" Then
                        Claim = 0
                    Else
                        Claim = CDec(dtC.Rows(0).Item("sysValue"))
                    End If
                End If
                If IsDBNull(dtC.Rows(0).Item("sysValue2")) Or Trim(dtC.Rows(0).Item("sysValue2")) = "" Then
                    Attend = 0
                Else
                    Attend = CDec(dtC.Rows(0).Item("sysValue2"))
                End If
                ClaimVat = Claim * RVat / 100
                AttendVat = Attend * RVat / 100
            End If
            dtC.Dispose()
        Else
            Claim = 0 : Attend = 0
            ClaimVat = 0 : AttendVat = 0
        End If

    End Sub

    Public Sub CalDelayPay(asConID As String, asPayDate As String, asFrom As String)
        Dim OVats As Double = 0
        Dim OOuts As Double = 0
        Dim OSums As Double = 0
        Dim Total As Double = 0
        Dim cLeft As Double = 0
        Dim LType As String = ""
        Dim LPenalty As String = ""
        Dim cName As String = ""
        Dim cLName As String = ""
        Dim cMail As String = ""
        Dim cFullName As String = ""
        Dim cOldFlag As String = ""
        Dim asNextDate As String = ""
        Dim TmpNext As String = ""
        Dim xDate As String = ""
        Dim FirstPay As String = ""

        TmpNext = Val(Mid(asPayDate, 1, 4)) - 543 & "-" & Mid(asPayDate, 5, 2) & "-" & Mid(asPayDate, 7, 2)
        If asFrom = "END" Then
            xDate = DateAdd("d", 1, TmpNext).ToString("yyyyMMdd", engDateFormat)
        Else
            xDate = DateAdd("d", 0, TmpNext).ToString("yyyyMMdd", engDateFormat)
        End If
        asNextDate = Val(Mid(xDate, 1, 4)) + 543 & Mid(xDate, 5, 2) & Mid(xDate, 7, 2)

        If Mid(asConID, 1, 5) < "30858" Then Exit Sub

        'cSql = "select a.ConId, a.AppId, b.PPayTotal as pTotal, isnull(OldFlag,'') as OldFlag from pContract a, pApplication b " & _
        '       " where a.AppID = b.AppID  And  ConID ='" & asConID & "' "
        'dt2 = modCommon.GetExecuteDataTable1(cSql)
        'If dt2.Rows.Count > 0 Then
        '    Total = dt2.Rows(0).Item("pTotal")
        '    cOldFlag = dt2.Rows(0).Item("OldFlag")
        'End If
        'dt2.Dispose()

        'cSql = "select sum(Outs_Vatperiod) as Vats,sum(Outs_VatValue) as Outs, sum(Sum_outs) as Sums from pPaymentPartial_Det  " & _
        '       " where ConID='" & asConID & "' And PPayPeriodDate <='" & asPayDate & "' And Sum_outs > '0' "
        'dt2 = modCommon.GetExecuteDataTable1(cSql)
        'If dt2.Rows.Count > 0 Then
        '    OVats = IIf(IsDBNull(dt2.Rows(0).Item("Vats")), 0, dt2.Rows(0).Item("Vats"))
        '    OOuts = IIf(IsDBNull(dt2.Rows(0).Item("Outs")), 0, dt2.Rows(0).Item("Outs"))
        '    OSums = IIf(IsDBNull(dt2.Rows(0).Item("Sums")), 0, dt2.Rows(0).Item("Sums"))
        'End If
        'dt2.Dispose()

        'If OSums > 0 Then
        '    cLeft = Val(Format(OSums / Total, "#0.00"))
        'Else
        '    cLeft = 0
        'End If

        cSql = "select a.ConID,b.AppId,PPayTotal,PPayFirstDate,PPayAmt from pContract a, pApplication b " &
               " where a.AppID = b.AppID And ConID='" & asConID & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            Total = dt2.Rows(0).Item("PPayTotal")  'dtC.Rows(0).Item("PPayAmt")   
            FirstPay = IIf(IsDBNull(dt2.Rows(0).Item("PPayFirstDate")), "", dt2.Rows(0).Item("PPayFirstDate"))
        Else
            Total = 0
        End If
        dt2.Dispose()

        If FirstPay = "" Then FirstPay = asPayDate

        If Mid(FirstPay, 7, 2) = Mid(asPayDate, 7, 2) Then
            cSql = "select ISNULL(sum(Sum_outs),0) as Sum_Outs from pPaymentPartial_Det " &
                   " where ConID='" & asConID & "' And  PPayPeriodDate < '" & asPayDate & "' And Sum_Outs > 0 "
        Else
            cSql = "select ISNULL(sum(Sum_outs),0) as Sum_Outs from pPaymentPartial_Det " &
                   " where ConID='" & asConID & "' And  PPayPeriodDate <= '" & asPayDate & "' And Sum_Outs > 0 "
        End If
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then SumOuts = IIf(IsDBNull(dt2.Rows(0).Item("Sum_outs")), "", dt2.Rows(0).Item("Sum_outs")) Else SumOuts = 0
        dt2.Dispose()
        cLeft = Math.Round(SumOuts / Total, 2)


        If cLeft > 0 Then

            cSql = "select CustName,CustLastName,AddrEMail from vCust0 a, pContract b " _
                 & "where a.AppID = b.AppID and b.ConID = '" & asConID & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cName = IIf(IsDBNull(dt2.Rows(0).Item("CustName")), "", dt2.Rows(0).Item("CustName"))
                cLName = IIf(IsDBNull(dt2.Rows(0).Item("CustLastName")), "", dt2.Rows(0).Item("CustLastName"))
                cMail = IIf(IsDBNull(dt2.Rows(0).Item("AddrEMail")), "", dt2.Rows(0).Item("AddrEMail"))
            End If
            dt2.Dispose()

            cFullName = "คุณ" & cName & " " & cLName
            If cLeft = 1 Then LType = "A" Else LType = "B"
            LPenalty = CalulatePenaltyView(asConID, asNextDate, "V")

            CalulatePeriod(asConID, asPayDate)

            cSql = "Delete TmpDelayLetter where ConID = '" & asConID & "' And  RunDate = '" & asPayDate & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            cSql = "insert into TmpDelayLetter (ConID, RunDate, RunType, Period, OutValue, OutVat, Penalty, " _
                & " Claim, Attend, Other, Flag, CustName, CustEmail) values ('" _
                & asConID & "','" & asPayDate & "','" & LType & "','" & cLeft & "', round(" & OOuts & ",2), round(" & OVats & ",2)," _
                & Val(LPenalty) & "," & Claim & "," & Attend & ",0,'N','" & cFullName & "','" & cMail & "') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

    End Sub

    Public Sub CalculateManual(sConId As String, sPayDate As String, sPayAmt As Double, sVat As Double, sMeth As String, sHeadRef As String,
                                       AttPay As Double, AttVat As Double, ClmPay As Double, ClmVat As Double,
                                       PenaltyAmt As Double, DiscAmt As Double,
                                       OType As String, Other As Double, OVat As Double,
                                       OType2 As String, Other2 As Double, OVat2 As Double,
                                       OType3 As String, Other3 As Double, OVat3 As Double,
                                       OType4 As String, Other4 As Double, OVat4 As Double,
                                       OType5 As String, Other5 As Double, OVat5 As Double,
                                       CalPen As Double, BnkSeq As String, Callby As String)
        Dim PayAmt As Double = 0
        Dim OutsPay As Double = 0
        Dim VatPay As Double = 0
        Dim TmpAmt As Double = 0
        Dim TmpVat As Double = 0
        Dim UpdRec As Integer = 0
        Dim j As Integer = 0
        Dim FFlag As String = ""
        Dim Receipt As String = ""
        Dim ReceiptNo As String = ""
        Dim Receipt1 As String = ""
        Dim LnReceipt As String = ""
        Dim ExpFlag As String = ""
        Dim ExpVat As String = ""
        Dim Note As String = ""
        Dim Note1 As String = ""
        Dim PayHeadNo As String = ""
        Dim Accum As Double = 0
        Dim Paid As Double = 0
        Dim NewPenalty As Double = 0
        Dim LeftPenalty As Double = 0
        Dim GenHead As String = ""
        Dim PeriodDate As String = ""
        Dim Line As Integer = 0
        Dim PayNo1 As Integer = 0
        Dim SysRun As String = Now.ToString("yyyyMMdd", engDateFormat)

        PayAmt = sPayAmt + DiscAmt
        Line = 0
        If PayAmt > 0 Then
            PayHeadNo = sHeadRef
            GenHead = "N"
        End If

        'NewPenalty = CalulatePenaltyView(sConId, sPayDate)
        CalPen = PenaltyAmt

        TmpAmt = Other + Other2 + Other3 + Other4 + Other5 + OVat + OVat2 + OVat3 + OVat4 + OVat5
        If TmpAmt > 0 Then ExpFlag = "E"
        PayAmt = PayAmt - TmpAmt    '----   pay expense

        TmpAmt = AttPay + AttVat + ClmPay + ClmVat
        If TmpAmt > 0 Then ExpFlag = "X"
        PayAmt = PayAmt - TmpAmt      '----- Pay Attend & Claim

        TmpAmt = OVat + OVat2 + OVat3 + OVat4 + OVat5 + AttVat + ClmVat
        If TmpAmt > 0 Then ExpVat = "Y"
        '-----  Gen Receipt for Expense not  iclude Attend, claim
        Dim AGen As String = ""
        If ExpFlag = "E" Or ExpFlag = "X" Then
            If Other + Other2 + Other3 + Other4 + Other5 > 0 Then
                If OVat + OVat2 + OVat3 + OVat4 + OVat5 > 0 Then
                    Receipt1 = GenReceiptNo("RPE", Mid(sPayDate, 1, 4))
                    AGen = "Y"
                Else
                    Receipt = GenReceiptNo("RPM", Mid(sPayDate, 1, 4))
                End If
            End If
            If ClmPay + AttPay > 0 And AGen = "" Then
                Receipt1 = GenReceiptNo("RPE", Mid(sPayDate, 1, 4))
                AGen = "Y"
            End If
            cSql = "insert into pPaymentHeader " _
                & "(PaidRefNo, BankNo, BankSeq, ConID, Paydate, Payseq, PaidAmt, Penalty, ReceiptExp, " _
                & "ReceiptNo,ReceiptVat,UpdateDate, UpdateUser, PayNote, PayDesc,ReceiptExpVat,Flag,RunDate) values ('" _
                & PayHeadNo & "','" & Callby & "','" & BnkSeq & "','" & sConId & "','" & sPayDate & "',1," & sPayAmt & "," & CalPen & ",'" _
                & Receipt & "','','','" & sPayDate & "','AUTO','','" & sMeth & "','" & Receipt1 & "','N','" & SysRun & "') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            GenHead = "Y"
            If ExpFlag = "E" Then
                If Other > 0 Then
                    Line = Line + 1
                    If OVat > 0 Then LnReceipt = Receipt Else LnReceipt = Receipt1
                    cSql = "insert into pPaymentDetail " _
                            & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                            & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                            & PayHeadNo & "','" & sConId & "','" & sPayDate & "',1," & PayNo1 & "," _
                            & sPayAmt & "," & Other & "," & OVat & ",0,0,'" & LnReceipt & "',''," & Line & ",'" & OType & "') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If
            End If
            If Other2 > 0 Then
                Line = Line + 1
                If OVat2 > 0 Then LnReceipt = Receipt Else LnReceipt = Receipt1
                cSql = "insert into pPaymentDetail " _
                        & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                        & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                        & PayHeadNo & "','" & sConId & "','" & sPayDate & "',1," & PayNo1 & "," _
                        & sPayAmt & "," & Other2 & "," & OVat2 & ",0,0,'" & LnReceipt & "',''," & Line & ",'" & OType2 & "') "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
            If Other3 > 0 Then
                Line = Line + 1
                If OVat3 > 0 Then LnReceipt = Receipt Else LnReceipt = Receipt1
                cSql = "insert into pPaymentDetail " _
                        & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                        & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                        & PayHeadNo & "','" & sConId & "','" & sPayDate & "',1," & PayNo1 & "," _
                        & sPayAmt & "," & Other3 & "," & OVat3 & ",0,0,'" & LnReceipt & "',''," & Line & ",'" & OType3 & "') "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
            If Other4 > 0 Then
                Line = Line + 1
                If OVat4 > 0 Then LnReceipt = Receipt Else LnReceipt = Receipt1
                cSql = "insert into pPaymentDetail " _
                        & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                        & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                        & PayHeadNo & "','" & sConId & "','" & sPayDate & "',1," & PayNo1 & "," _
                        & sPayAmt & "," & Other4 & "," & OVat4 & ",0,0,'" & LnReceipt & "',''," & Line & ",'" & OType4 & "') "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
            If Other5 > 0 Then
                Line = Line + 1
                If OVat5 > 0 Then LnReceipt = Receipt Else LnReceipt = Receipt1
                cSql = "insert into pPaymentDetail " _
                        & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                        & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                        & PayHeadNo & "','" & sConId & "','" & sPayDate & "',1," & PayNo1 & "," _
                        & sPayAmt & "," & Other5 & "," & OVat5 & ",0,0,'" & LnReceipt & "',''," & Line & ",'" & OType5 & "') "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
            If AttPay > 0 Then
                Line = Line + 1
                LnReceipt = Receipt1
                cSql = "insert into pPaymentDetail " _
                        & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                        & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                        & PayHeadNo & "','" & sConId & "','" & sPayDate & "',1," & PayNo1 & "," _
                        & sPayAmt & "," & AttPay & "," & AttVat & ",0,0,'" & LnReceipt & "',''," & Line & ",'ค่าติดตาม') "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
            If ClmPay > 0 Then
                Line = Line + 1
                LnReceipt = Receipt1
                cSql = "insert into pPaymentDetail " _
                        & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                        & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                        & PayHeadNo & "','" & sConId & "','" & sPayDate & "',1," & PayNo1 & "," _
                        & sPayAmt & "," & ClmPay & "," & ClmVat & ",0,0,'" & LnReceipt & "',''," & Line & ",'ค่าทวงถาม') "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
        End If
        If PenaltyAmt > 0 And PayAmt > 0 Then
            If PayAmt > PenaltyAmt Then
                TmpAmt = PenaltyAmt
            Else
                TmpAmt = PayAmt
                LeftPenalty = PenaltyAmt - PayAmt
            End If
            PayAmt = PayAmt - PenaltyAmt     '  Pay Penalty

            ReceiptNo = GenReceiptNo("RCH", Mid(sPayDate, 1, 4))
            If GenHead = "N" Then
                Receipt = ""
                cSql = "insert into pPaymentHeader " _
                    & "(PaidRefNo, BankNo, BankSeq, ConID, Paydate, Payseq, PaidAmt,Penalty, ReceiptVAT, " _
                    & "ReceiptExp,ReceiptNo,UpdateDate, UpdateUser, PayNote, PayDesc,Flag,RunDate,PenaltyLeft) values ('" _
                    & PayHeadNo & "','" & Callby & "','" & BnkSeq & "','" & sConId & "','" & sPayDate & "',1," & sPayAmt & "," & CalPen & ",'" _
                    & Receipt & "','','','" & sPayDate & "','AUTO','','" & sMeth & "','N','" & SysRun & "'," & LeftPenalty & ") "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                GenHead = "Y"
            Else
                cSql = "Update pPaymentHeader Set PenaltyLeft = " & LeftPenalty & " Where PaidRefNo= '" & PayHeadNo & "' "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
            Line = Line + 1
            LnReceipt = ReceiptNo
            cSql = "insert into pPaymentDetail " _
                    & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                    & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                    & PayHeadNo & "','" & sConId & "','" & sPayDate & "',1," & PayNo1 & "," _
                    & sPayAmt & ",0,0," & TmpAmt & "," & DiscAmt & ",'" & LnReceipt & "',''," & Line & ",'ค่าปรับล่าช้า') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        If PayAmt > 0 Then             ' Get VAT that was not pay  before LESS PERIOD & ON PERIOD
            cSql = "select Payno, PPayPeriodDate, Outs_Vatperiod, Outs_VatValue, Sum_outs, UpdateUser " &
                   "from pPaymentPartial_Det where ConID='" & sConId & "' And  PPayPeriodDate <= '" & sPayDate & "' " &
                   "And  Outs_Vatperiod > 0 order by payno"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                If GenHead = "N" Then
                    Receipt = ""
                    cSql = "insert into pPaymentHeader " _
                        & "(PaidRefNo, BankNo, BankSeq, ConID, Paydate, Payseq, PaidAmt,Penalty, ReceiptVAT, " _
                        & "ReceiptExp,ReceiptNo,UpdateDate, UpdateUser, PayNote, PayDesc,Flag,RunDate) values ('" _
                        & PayHeadNo & "','" & Callby & "','" & BnkSeq & "','" & sConId & "','" & sPayDate & "',1," & sPayAmt & "," & CalPen & ",'" _
                        & Receipt & "','','','" & sPayDate & "','AUTO','','" & sMeth & "','N','" & SysRun & "') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    GenHead = "Y"
                End If
            End If
            For j = 0 To dt1.Rows.Count - 1
                Line = Line + 1
                PeriodDate = dt1.Rows(j).Item("PPayPeriodDate")
                If PayAmt > 0 Then
                    If PayAmt > dt1.Rows(j).Item("Outs_Vatperiod") Then
                        VatPay = dt1.Rows(j).Item("Outs_Vatperiod")
                        PayAmt = PayAmt - VatPay
                        '-------  Gen receipt for VAT
                        If Mid(dt1.Rows(j).Item("PPayPeriodDate"), 1, 6) < Mid(sPayDate, 1, 6) Then  '--- Get OldVat 
                            Receipt = dt1.Rows(j).Item("UpdateUser")
                            If Trim(Receipt) = "" Then Receipt = GenReceiptNo("ROV", Mid(sPayDate, 1, 4))
                        Else
                            Receipt = GenReceiptNo("RCV", Mid(sPayDate, 1, 4))
                        End If
                    Else
                        VatPay = PayAmt
                        PayAmt = 0
                        Receipt = ""
                    End If
                    If VatPay > 0 Then
                        cSql = "insert into pPaymentDetail " _
                            & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                            & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                            & PayHeadNo & "','" & sConId & "','" & PeriodDate & "',1," & dt1.Rows(j).Item("Payno") & "," _
                            & sPayAmt & ",0," & VatPay & ",0,0,'','" & Receipt & "'," & Line & ",'') "
                        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    End If
                Else
                    Exit For
                End If
            Next
            dt1.Dispose()
        End If

        If PayAmt > 0 Then            ' Get Outs that was not pay  LESS PERIOD
            cSql = "select Payno, PPayPeriodDate, Status, Outs_Vatperiod, Outs_VatValue, Sum_outs  " &
                   "from pPaymentPartial_Det where ConID='" & sConId & "' And Outs_VatValue > 0 " &
                   "And PPayPeriodDate < '" & sPayDate & "' order by PayNo "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                If ReceiptNo = "" Then ReceiptNo = GenReceiptNo("RCH", Mid(sPayDate, 1, 4))
                If GenHead = "N" Then
                    cSql = "insert into pPaymentHeader " _
                            & "(PaidRefNo, BankNo, BankSeq, ConID, Paydate, Payseq, PaidAmt,Penalty, ReceiptNo, " _
                            & "ReceiptExp,ReceiptVAT,UpdateDate, UpdateUser, PayNote, PayDesc,Flag,RunDate) values ('" _
                            & PayHeadNo & "','" & Callby & "','" & BnkSeq & "','" & sConId & "','" & sPayDate & "',1," & sPayAmt & "," & CalPen & ",'" _
                            & ReceiptNo & "','','" & Receipt & "','" & sPayDate & "','AUTO','','" & sMeth & "','N','" & SysRun & "') "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    GenHead = "Y"
                Else
                    cSql = "Update pPaymentHeader set ReceiptNo = '" & ReceiptNo & "' ,ReceiptVat = '" & Receipt & "' " _
                             & " Where PaidRefNo = '" & PayHeadNo & "' And ConID = '" & sConId & "' "
                    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                End If
            End If
            For j = 0 To dt1.Rows.Count - 1
                Line = Line + 1
                PeriodDate = dt1.Rows(j).Item("PPayPeriodDate")
                If PayAmt > 0 Then
                    Note = CStr(dt1.Rows(0).Item("Payno"))
                    If PayAmt > dt1.Rows(j).Item("Outs_VatValue") Then
                        Note1 = CStr(dt1.Rows(j).Item("Payno"))
                        OutsPay = dt1.Rows(j).Item("Outs_VatValue")
                        PayAmt = PayAmt - OutsPay
                        FFlag = 1
                    Else
                        Note1 = CStr(dt1.Rows(j).Item("Payno")) & " บางส่วน"
                        OutsPay = PayAmt
                        PayAmt = 0 : FFlag = 0
                    End If
                    If OutsPay > 0 Then
                        cSql = "select PayNo from pPaymentDetail where  ConID ='" & sConId & "' " &
                              " And Paydate='" & PeriodDate & "' And Payseq = 1 And PaidRefNo = '" & PayHeadNo & "'  " &
                              " And Payno = " & dt1.Rows(j).Item("Payno") & ""
                        dt2 = modCommon.GetExecuteDataTable1(cSql)
                        If dt2.Rows.Count > 0 Then UpdRec = Val(dt2.Rows(0).Item("PayNo")) Else UpdRec = 0
                        dt2.Dispose()

                        If UpdRec = 0 Then
                            cSql = "insert into pPaymentDetail " _
                                    & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                                    & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                                    & PayHeadNo & "','" & sConId & "','" & PeriodDate & "',1," & dt1.Rows(j).Item("Payno") & "," _
                                    & sPayAmt & "," & OutsPay & ",0,0,0,'" & ReceiptNo & "',''," & Line & ",'') "
                            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                        Else
                            cSql = "Update pPaymentDetail set  Paid_Out = " & OutsPay & ", ReceiptNo = '" & ReceiptNo & "' " &
                                   " where ConID='" & sConId & "' And Paydate='" & PeriodDate & "' And Payseq = 1  " &
                                   " And PaidRefNo ='" & PayHeadNo & "'  And Payno= " & dt1.Rows(j).Item("Payno") & ""
                            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                        End If    'MaxRec = 0

                    End If   'OutsPay > 0
                Else
                    Exit For
                End If   'PayAmt > 0  in loop
            Next
            dt1.Dispose()
        End If    'PayAmt > 0   Get  on period Data

        If PayAmt > 0 Then            '-----   pay Outs for ON PERIOD *******************
            cSql = "select Payno, PPayPeriodDate, Status, Outs_Vatperiod, Outs_VatValue, Sum_outs  " &
                   "from pPaymentPartial_Det where ConID ='" & sConId & "' And Sum_outs > 0 " &
                   "And PPayPeriodDate = '" & sPayDate & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then

                Line = Line + 1
                PeriodDate = dt1.Rows(0).Item("PPayPeriodDate")
                Receipt = ""
                If PayAmt > dt1.Rows(0).Item("Outs_VatValue") Then
                    Note1 = CStr(dt1.Rows(0).Item("Payno"))
                    OutsPay = dt1.Rows(0).Item("Outs_VatValue")
                    PayAmt = PayAmt - dt1.Rows(0).Item("Outs_VatValue")
                Else
                    Note1 = CStr(dt1.Rows(0).Item("Payno")) & "  บางส่วน"
                    OutsPay = PayAmt : PayAmt = 0
                End If

                If OutsPay > 0 Then
                    If ReceiptNo = "" Then ReceiptNo = GenReceiptNo("RCH", Mid(sPayDate, 1, 4))
                    If GenHead = "N" Then
                        cSql = "insert into pPaymentHeader " _
                                & "(PaidRefNo, BankNo, BankSeq, ConID, Paydate, Payseq, PaidAmt,Penalty, ReceiptNo, " _
                                & "ReceiptExp,ReceiptVAT,UpdateDate, UpdateUser, PayNote, PayDesc,Flag,RunDate) values ('" _
                                & PayHeadNo & "','" & Callby & "','" & BnkSeq & "','" & sConId & "','" & sPayDate & "',1," & sPayAmt & "," & CalPen & ",'" _
                                & ReceiptNo & "','','" & Receipt & "','" & sPayDate & "','AUTO','','" & sMeth & "','N','" & SysRun & "') "
                        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                        GenHead = "Y"
                    Else
                        cSql = "Update pPaymentHeader set ReceiptNo = '" & ReceiptNo & "' ,ReceiptVat = '" & Receipt & "' " _
                                 & " Where PaidRefNo = '" & PayHeadNo & "' And ConID = '" & sConId & "' "
                        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    End If

                    cSql = "select PayNo from pPaymentDetail where  ConID ='" & sConId & "' " &
                          " And Paydate='" & PeriodDate & "' And Payseq = 1 And PaidRefNo = '" & PayHeadNo & "'  " &
                          " And Payno = " & dt1.Rows(0).Item("Payno") & ""
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If dt2.Rows.Count > 0 Then UpdRec = Val(dt2.Rows(0).Item("PayNo")) Else UpdRec = 0
                    dt2.Dispose()

                    If UpdRec = 0 Then
                        cSql = "insert into pPaymentDetail " _
                                & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                                & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                                & PayHeadNo & "','" & sConId & "','" & PeriodDate & "',1," & dt1.Rows(0).Item("Payno") & "," _
                                & sPayAmt & "," & OutsPay & ",0,0,0,'" & ReceiptNo & "',''," & Line & ",'') "
                        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    Else
                        cSql = "Update pPaymentDetail set  Paid_Out = " & OutsPay & ", ReceiptNo = '" & ReceiptNo & "' " &
                               " where ConID='" & sConId & "' And Paydate='" & PeriodDate & "' And Payseq = 1  " &
                               " And PaidRefNo ='" & PayHeadNo & "'  And Payno= " & dt1.Rows(0).Item("Payno") & ""
                        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    End If    'MaxRec = 0

                End If
            End If
            dt1.Dispose()
        End If

        If PayAmt > 0 Then            '-----   pay for ADVANCE period *********
            cSql = "select Payno, PPayPeriodDate, Status, Outs_Vatperiod, Outs_VatValue, Sum_outs  " &
               "from pPaymentPartial_Det where ConID='" & sConId & "' And Sum_outs > 0  " &
               " And  PPayPeriodDate > '" & sPayDate & "' order by payno "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            For j = 0 To dt1.Rows.Count - 1
                Line = Line + 1
                PeriodDate = dt1.Rows(j).Item("PPayPeriodDate")
                If PayAmt > 0 Then
                    If PayAmt > dt1.Rows(j).Item("Sum_outs") Then
                        Note1 = CStr(dt1.Rows(j).Item("Payno"))
                        Receipt = GenReceiptNo("RCV", Mid(sPayDate, 1, 4))
                        VatPay = dt1.Rows(j).Item("Outs_Vatperiod")
                        OutsPay = dt1.Rows(j).Item("Outs_VatValue")
                        PayAmt = PayAmt - dt1.Rows(j).Item("Sum_outs")
                        FFlag = 1
                    Else
                        Note1 = CStr(dt1.Rows(j).Item("Payno")) & "  บางส่วน"
                        OutsPay = PayAmt * 100 / 107
                        VatPay = PayAmt - OutsPay
                        PayAmt = 0 : FFlag = 0 : Receipt = ""
                    End If
                    If ReceiptNo = "" Then ReceiptNo = GenReceiptNo("RCH", Mid(sPayDate, 1, 4))
                    If GenHead = "N" And (VatPay > 0 Or OutsPay > 0) Then
                        cSql = "insert into pPaymentHeader " _
                                & "(PaidRefNo, BankNo, BankSeq, ConID, Paydate, Payseq, PaidAmt,Penalty, ReceiptNo, " _
                                & "ReceiptExp,ReceiptVAT,UpdateDate, UpdateUser, PayNote, PayDesc,Flag,RunDate) values ('" _
                                & PayHeadNo & "','" & Callby & "','" & BnkSeq & "','" & sConId & "','" & sPayDate & "',1," & sPayAmt & "," & CalPen & ",'" _
                                & ReceiptNo & "','','" & Receipt & "','" & sPayDate & "','AUTO','','" & sMeth & "','N','" & SysRun & "') "
                        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                        GenHead = "Y"
                    End If
                    If VatPay > 0 Or OutsPay > 0 Then
                        cSql = "insert into pPaymentDetail " _
                                & "(PaidRefNo, ConID, Paydate, Payseq, Payno, PaidAmt, Paid_Out, Paid_Vat," _
                                & "Paid_Penalty, Paid_Discount,ReceiptNo,ReceiptVat,LnNo,PaidType) values ('" _
                                & PayHeadNo & "','" & sConId & "','" & PeriodDate & "',1," & dt1.Rows(j).Item("Payno") & "," _
                                & sPayAmt & "," & OutsPay & "," & VatPay & ",0,0,'" & ReceiptNo & "','" & Receipt & "'," & Line & ",'') "
                        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                    End If
                Else
                    Exit For
                End If
            Next
            dt1.Dispose()
        End If

        Note = "งวดที่ " & Note & " - " & Note1
        cSql = "Update pPaymentHeader set PayNote = PayNote + '" & Note & "' " _
             & " Where PaidRefNo = '" & PayHeadNo & "' And ConID = '" & sConId & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Public Sub ConfirmManual(sConId As String, sPayDate As String, sRefNo As String, CalPen As Double, PayPen As Double)
        Dim OutsPay As Double = 0
        Dim VatPay As Double = 0
        Dim TmpPen As Double = 0
        Dim UpdPen As Double = 0
        Dim LeftPen As Double = 0
        Dim FullPen As Double = 0
        Dim j As Integer = 0
        Dim PayNo1 As Integer = 0
        Dim GenHead As String = ""
        Dim KeepFlag As String = ""
        Dim KeepAdjust As Double = 0
        Dim KeepLeft As Double = 0
        Dim KeepDate As String = ""
        Dim SAppID As String = ""
        Dim OutPeriod As Double = 0
        Dim OutsFlag As String = ""

        cSql = "select  LastPayDate, isnull(PENALTYCAL,0) as AdjustAmt,isnull(PENALTYPAID,0) as PayableAmt, " &
            " isnull(PenFlag,'N') as PenFlag, AppID  from pContract  where  ConID ='" & sConId & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            KeepFlag = dt2.Rows(0).Item("PenFlag")
            KeepAdjust = dt2.Rows(0).Item("AdjustAmt")
            KeepLeft = dt2.Rows(0).Item("PayableAmt")
            KeepDate = IIf(IsDBNull(dt2.Rows(0).Item("LastPayDate")), "", dt2.Rows(0).Item("LastPayDate"))
            SAppID = dt2.Rows(0).Item("AppID")
        End If
        dt2.Dispose()
        cSql = "select PPayAmt, PPayVatAmt, PPayTotal from pApplication  where  AppID ='" & SAppID & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then OutPeriod = dt2.Rows(0).Item("PPayTotal")
        dt2.Dispose()
        '----  Backup pContract
        cSql = "insert into pPaymentKeep " _
            & "(PaidRefNo, Paydate, LastPayDate, PenFlag, PenaltyAdjust, PenaltyLeft) values ('" _
            & sRefNo & "','" & sPayDate & "','" & KeepDate & "','" & KeepFlag & "'," & KeepAdjust & "," & KeepLeft & ") "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "select * from pPaymentHeader where ConID='" & sConId & "' And PaidRefNo = '" & sRefNo & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            GenHead = dt1.Rows(0).Item("flag")
            LeftPen = IIf(IsDBNull(dt1.Rows(0).Item("PenaltyLeft")), 0, dt1.Rows(0).Item("PenaltyLeft"))
        End If
        dt1.Dispose()

        If GenHead = "P" Or GenHead = "R" Then
            MsgBox("Cannot Confirm this Payment ", MsgBoxStyle.Information)
            Exit Sub
        End If

        cSql = "Update pPaymentHeader set Flag = 'F' where PaidRefNo = '" & sRefNo & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "select PayNo from pPaymentDetail where ConID='" & sConId & "' And PaidRefNo = '" & sRefNo & "' And PayNo > 0 "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then OutsFlag = "Y" Else OutsFlag = "N"
        dt1.Dispose()

        cSql = "select * from pPaymentDetail where ConID='" & sConId & "' And PaidRefNo = '" & sRefNo & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("No Detail,Cannot Confirm this Payment ", MsgBoxStyle.Information)
            dt1.Dispose()
            Exit Sub
        End If

        For j = 0 To dt1.Rows.Count - 1
            PayNo1 = dt1.Rows(j).Item("PayNo")
            VatPay = dt1.Rows(j).Item("Paid_Vat")
            OutsPay = dt1.Rows(j).Item("Paid_Out")

            If PayNo1 > 0 Then

                cSql = "Update pPaymentPartial_Det set UpdateDate = '" & sPayDate & "', " &
                       "Outs_Vatperiod = round(Outs_Vatperiod -" & VatPay & ",2)," &
                       "Outs_VatValue = round(Outs_VatValue - " & OutsPay & ",2), " &
                       "Sum_outs = round(Sum_outs - " & OutsPay & "-" & VatPay & ",2) " &
                       " where ConID='" & sConId & "' And Payno = " & dt1.Rows(j).Item("Payno") & ""
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

        Next
        dt1.Dispose()

        Dim xOuts As Double = 0
        Dim xVats As Double = 0
        Dim xSums As Double = 0
        cSql = "Select sum(Outs_Vatperiod) as Vats, sum(Outs_VatValue) as Outs, Sum(Sum_outs) as Sums " _
            & "From  pPaymentPartial_Det where ConID='" & sConId & "' "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then
            xOuts = dt3.Rows(0).Item("Outs")
            xVats = dt3.Rows(0).Item("Vats")
            xSums = dt3.Rows(0).Item("Sums")
        End If
        dt3.Dispose()
        'cal left penalty
        If Mid(sConId, 1, 5) < "30858" Then LeftPen = 0

        If OutsFlag = "Y" Then
            cSql = "Update pContract set CalPenalty = " & CalPen & ",LastPayDate = '" & sPayDate & "', " &
                   "ConOutAmt = " & xSums & ",OutsAmt = " & xOuts & ",OutsVat = " & xVats & ", " &
                   "PENALTYPAID = isnull(PENALTYPAID,0) +" & LeftPen & ",updatePenaltyDate = '" & sPayDate & "' " &
                   " where ConID='" & sConId & "' "
        Else
            cSql = "Update pContract set CalPenalty = " & CalPen & ",LastPayDate = '" & sPayDate & "', " &
                   "ConOutAmt = " & xSums & ",OutsAmt = " & xOuts & ",OutsVat = " & xVats & ", " &
                   "PENALTYPAID = isnull(PENALTYPAID,0) +" & LeftPen & "  where ConID='" & sConId & "' "
        End If

        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Update pPaymentPartial_Det set CalFinishflag = 1  where ConID='" & sConId & "' And Sum_outs = 0 "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub
    Public Function GenerateRunningVoucherNo(asRef As String, asYear As String) As String
        Dim ls_para As String
        Dim ls_seq As Integer
        Dim Up_Seq As String = ""
        Dim dtG As New DataTable
        Dim result As String

        ls_para = Mid(asYear, 1, 4) & "0101"

        cSql = "SELECT sysvalue FROM mcontrol WHERE sysdesc1 = 'RUNNO' " &
           "AND sysdesc2 = '" & asRef & "' " &
           "AND SUBSTRING(sysdate,1,4) = '" & Mid(asYear, 1, 4) & "' "

        dtG = modCommon.GetExecuteDataTable2(cSql)

        If dtG.Rows.Count > 0 Then
            ls_seq = Val(dtG.Rows(0).Item("sysvalue")) + 1
            Up_Seq = Format(ls_seq, "#0")

            cSql = "UPDATE mControl SET sysvalue = '" & Up_Seq & "' " &
               "WHERE sysdesc1 = 'RUNNO' AND sysdesc2 = '" & asRef & "' " &
               "AND sysdate = '" & ls_para & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Else
            ls_seq = 1
            cSql = "INSERT INTO mControl (sysdesc1, sysdesc2, sysdate, sysvalue, sysvalue2, sysvalue3) " &
               "VALUES ('RUNNO','" & asRef & "','" & ls_para & "','1','','') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If

        dtG.Dispose()

        ' สร้างเลข voucher
        result = asRef & Mid(asYear, 3, 4) & Format(ls_seq, "000000")

        Return result
    End Function


    Public Function GenPaymentBatch(asRef As String, asYear As String) As String
        Dim ls_para As String
        Dim ls_seq As Integer
        Dim Up_Seq As String = ""
        Dim dtG As New DataTable

        ls_para = asYear & "0101"
        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'RUNNO' and sysdesc2 = '" & asRef & "' " & _
                " And substring(sysdate,1,4) = '" & asYear & "'  "
        dtG = modCommon.GetExecuteDataTable2(cSql)
        If dtG.Rows.Count > 0 Then
            ls_seq = Val(dtG.Rows(0).Item("sysvalue")) + 1
            Up_Seq = Format(ls_seq, "#0")
            cSql = "Update mControl set sysvalue = '" & Up_Seq & "' Where sysdesc1 = 'RUNNO' And  " & _
                   "sysdesc2 = '" & asRef & "' And sysdate= '" & ls_para & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            ls_seq = 1
            cSql = "insert into mControl (sysdesc1, sysdesc2, sysdate, sysvalue, sysvalue2, sysvalue3) " & _
                "values ('RUNNO','" & asRef & "','" & ls_para & "','1','','') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If
        dtG.Dispose()
        GenPaymentBatch = asRef & Mid(asYear, 3, 2) & Format(ls_seq, "0000000")

        Return GenPaymentBatch

    End Function

    Public Function GenPaymentNo(asRef As String, asYear As String) As String
        Dim ls_para As String
        Dim ls_seq As Integer
        Dim Up_Seq As String = ""
        Dim dtG As New DataTable

        ls_para = asYear & "0101"
        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'RUNNO' and sysdesc2 = '" & asRef & "' " & _
                " And substring(sysdate,1,4) = '" & asYear & "'  "
        dtG = modCommon.GetExecuteDataTable2(cSql)
        If dtG.Rows.Count > 0 Then
            ls_seq = Val(dtG.Rows(0).Item("sysvalue")) + 1
            Up_Seq = Format(ls_seq, "#0")
            cSql = "Update mControl set sysvalue = '" & Up_Seq & "' Where sysdesc1 = 'RUNNO' And  " & _
                   "sysdesc2 = '" & asRef & "' And sysdate= '" & ls_para & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            ls_seq = 1
            cSql = "insert into mControl (sysdesc1, sysdesc2, sysdate, sysvalue, sysvalue2, sysvalue3) " & _
                "values ('RUNNO','" & asRef & "','" & ls_para & "','1','','') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If
        dtG.Dispose()
        GenPaymentNo = asRef & Mid(asYear, 3, 2) & Format(ls_seq, "0000000")

        Return GenPaymentNo

    End Function

    Public Function GenReceiptNo(asRef As String, asYear As String) As String
        Dim ls_para As String
        Dim ls_seq As Integer
        Dim Up_Seq As String = ""
        Dim dtG As New DataTable

        ls_para = asYear & "0101"
        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'RUNNO' and sysdesc2 = '" & asRef & "' " & _
                " And substring(sysdate,1,4) = '" & asYear & "'  "
        dtG = modCommon.GetExecuteDataTable2(cSql)
        If dtG.Rows.Count > 0 Then
            ls_seq = Val(dtG.Rows(0).Item("sysvalue")) + 1
            Up_Seq = Format(ls_seq, "#0")
            cSql = "Update mControl set sysvalue = '" & Up_Seq & "' Where sysdesc1 = 'RUNNO' And  " & _
                   "sysdesc2 = '" & asRef & "' And sysdate= '" & ls_para & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            ls_seq = 1
            cSql = "insert into mControl (sysdesc1, sysdesc2, sysdate, sysvalue, sysvalue2, sysvalue3) " & _
                "values ('RUNNO','" & asRef & "','" & ls_para & "','1','','') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If
        dtG.Dispose()

        GenReceiptNo = asRef & Mid(asYear, 3, 2) & Format(ls_seq, "000000")

        Return GenReceiptNo

    End Function

    Public Sub GenOVatReceipt(SConID As String, sPayDate As String)

        Dim TmpVat As Double = 0
        Dim gPayno As Integer = 0
        Dim gConID As String = ""
        Dim j As Integer = 0
        Dim Receipt As String = ""
        Dim gDate As String = ""
        Dim dtG As New DataTable

        If SConID = "" Then
            cSql = "SELECT ConID, Payno, PPayPeriodDate, Status, Outs_Vatperiod, CalFinishflag, UpdateDate, UpdateUser" _
                  & "  FROM View_MaxVat where PPayPeriodDate <= '" & sPayDate & "' And isnull(UpdateUser,'') = '' order by ConID, Payno"
            dtG = modCommon.GetExecuteDataTable1(cSql)
            For j = 0 To dtG.Rows.Count - 1
                gConID = dtG.Rows(j).Item("ConID")
                gPayno = dtG.Rows(j).Item("Payno")
                gDate = dtG.Rows(j).Item("PPayPeriodDate")
                Receipt = GenReceiptNo("ROV", Mid(sPayDate, 1, 4))

                cSql = "Update pPaymentPartial_Det set UpdateTime = '" & sPayDate & "', " & _
                       "UpdateUser = '" & Receipt & "' " & _
                       " where ConID='" & gConID & "' And Payno = " & gPayno & " And PPayPeriodDate='" & gDate & "'"
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            Next
            dtG.Dispose()
        Else
            cSql = "SELECT ConID, Payno, PPayPeriodDate, Status, Outs_Vatperiod, CalFinishflag, UpdateDate, UpdateUser" _
                  & "  FROM View_MaxVat where ConID = '" & SConID & "' And PPayPeriodDate <= '" & sPayDate & "' And isnull(UpdateUser,'') = '' order by Payno"
            dtG = modCommon.GetExecuteDataTable1(cSql)
            If dtG.Rows.Count > 0 Then
                gPayno = dtG.Rows(j).Item("Payno")
                gDate = dtG.Rows(j).Item("PPayPeriodDate")
                Receipt = GenReceiptNo("ROV", Mid(sPayDate, 1, 4))

                cSql = "Update pPaymentPartial_Det set UpdateTime = '" & sPayDate & "', " & _
                       "UpdateUser = '" & Receipt & "' " & _
                       " where ConID='" & SConID & "' And Payno = " & gPayno & " And PPayPeriodDate='" & gDate & "'"
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
                dtG.Dispose()
            End If
        End If

    End Sub

    Public Function GetExecuteNonQuery(ByVal SQLStr As String) As String
        Dim err As String = ""
        Try
            db2cn1.ConnectionString = strcn1
            db2cn1.Open()
            db2cm1 = New SqlCommand(SQLStr, db2cn1)
            db2cm1.ExecuteNonQuery()
            db2cn1.Close()
        Catch Ex As Exception
            err = Ex.Message
            If db2cn1.State = ConnectionState.Open Then db2cn1.Close()
            If db2cn2.State = ConnectionState.Open Then db2cn2.Close()
            If db2cn3.State = ConnectionState.Open Then db2cn3.Close()
            WriteErrorLog(SQLStr, Ex.Message)
            MsgBox(Ex.Message)
            'Throw New System.Exception(Ex.Message)
        End Try
        Return err
    End Function

    Public Function GetExecuteDataTable1(ByVal SQLStr As String) As DataTable
        dt = New DataTable
        Try
            db2cn1.ConnectionString = strcn1
            db2da1.SelectCommand = New SqlCommand(SQLStr, db2cn1)
            db2da1.Fill(dt)
        Catch Ex As Exception
            If db2cn1.State = ConnectionState.Open Then db2cn1.Close()
            If db2cn2.State = ConnectionState.Open Then db2cn2.Close()
            If db2cn3.State = ConnectionState.Open Then db2cn3.Close()
            WriteErrorLog(SQLStr, Ex.Message)
            MsgBox(Ex.Message)
            ' Throw New System.Exception(Ex.Message)
        End Try
        Return dt
    End Function
    Public Function GetparaExecuteDataTable1(SQLStr As String, ParamArray parameters() As SqlClient.SqlParameter) As DataTable
        Dim dt As New DataTable

        Try
            Using cn As New SqlClient.SqlConnection(strcn1)
                Using cmd As New SqlClient.SqlCommand(SQLStr, cn)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters)
                    End If

                    Using da As New SqlClient.SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using

        Catch ex As Exception
            WriteErrorLog(SQLStr, ex.Message)
            MsgBox(ex.Message)
        End Try

        Return dt
    End Function


    Public Function GetExecuteDataTable2(ByVal SQLStr As String) As DataTable
        dt = New DataTable
        Try
            db2cn2.ConnectionString = strcn2
            db2da2.SelectCommand = New SqlCommand(SQLStr, db2cn2)
            db2da2.Fill(dt)
        Catch Ex As Exception
            If db2cn1.State = ConnectionState.Open Then db2cn1.Close()
            If db2cn2.State = ConnectionState.Open Then db2cn2.Close()
            If db2cn3.State = ConnectionState.Open Then db2cn3.Close()
            WriteErrorLog(SQLStr, Ex.Message)
            'MsgBox(Ex.Message)
            'Throw New System.Exception(Ex.Message)
        End Try
        Return dt
    End Function

    Public Function GetExecuteDataTable3(ByVal SQLStr As String) As DataTable
        dt = New DataTable
        Try
            db2cn3.ConnectionString = strcn1
            db2da3.SelectCommand = New SqlCommand(SQLStr, db2cn3)
            db2da3.Fill(dt)
        Catch Ex As Exception
            If db2cn1.State = ConnectionState.Open Then db2cn1.Close()
            If db2cn2.State = ConnectionState.Open Then db2cn2.Close()
            If db2cn3.State = ConnectionState.Open Then db2cn3.Close()
            WriteErrorLog(SQLStr, Ex.Message)
            MsgBox(Ex.Message)
            ' Throw New System.Exception(Ex.Message)
        End Try
        Return dt
    End Function
    Public Sub WriteErrorLog(ByVal cPara1 As String, ByVal cPara2 As String)
        'swerr = New StreamWriter(cErrFile, True, System.Text.Encoding.Default)
        'cDetail = ""
        'swerr.WriteLine(cDetail)
        'swerr.Flush()
        'swerr.WriteLine(Now & " SQLCommand : " & cPara1 & " CommandError : " & cPara2)
        'swerr.Flush()
        'swerr.Close()
        'End
    End Sub
    Public Function DateToGrid(MaskDate As Date) As String
        Dim cStart As String = ""
        cStart = MaskDate.ToString("dd/MM/yyyy", engDateFormat)

        cStart = Mid(cStart, 1, 6) & Int(Mid(cStart, 7, 4)) + 543

        Return cStart
    End Function

    'Public Function GridReadDate(GridDate As String) As String
    '    Dim cYear As Int16 = Mid(GridDate, 7, 4)
    '    Dim ShowDate As String
    '    Dim Dnow As String = Format(Date.Now, "yyyy")
    '    If Dnow > 2500 Then
    '        cYear = cYear
    '    Else
    '        cYear = cYear - 543
    '    End If
    '    ShowDate = cYear & "/" & Mid(GridDate, 4, 2) & "/" & Mid(GridDate, 1, 2)

    '    Return ShowDate
    'End Function
    Public Function GridReadDate(GridDate As String) As String
        Dim cYear As Int16 = Mid(GridDate, 7, 4)
        Dim ShowDate As String
        Dim cDateNow As Date
        Dim Dnow As String = Format(Date.Now, "yyyy")
        If Dnow > 2500 Then

            cYear = cYear - 543
        Else
            cYear = cYear
        End If
        ShowDate = cYear & "/" & Mid(GridDate, 4, 2) & "/" & Mid(GridDate, 1, 2)
        'cDateNow = ShowDate.ToString("yyyyMMdd", engDateFormat)
        Return ShowDate
    End Function
    Public Function GetDateNow(as_type As String) As String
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
            cSDate = cDateNow.ToString("yyyy/MM/dd", engDateFormat)
        Else
            cSDate = cDateNow.ToString("dd/MM/yyyy", engDateFormat)
        End If
        Return cSDate
    End Function
    Public Function GetSaveDate() As String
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
        cSDate = cDateNow.ToString("yyyy/MM/dd HH:mm:ss", engDateFormat)
        Return cSDate
    End Function
    Public Function GenCounterid(asRef As String, asYY As String) As String
        Dim DRef As String = ""
        Dim id As String = ""
        Dim ls_para As String
        Dim ls_seq As Integer
        Dim Up_Seq As String = ""
        Dim dtG As New DataTable

        DRef = asRef & Mid(asYY, 3, 2)

        ls_para = asYY

        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'RUNNO' and sysdesc2 = '" & asRef & "' " &
                " And substring(sysdate,1,4) = '" & asYY & "'  "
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

        id = DRef & Format(ls_seq, "000000")

        Return id

    End Function
    Public Sub WriteErrorLog2(ByVal cPara1 As String, ByVal cPara2 As String)
        swerr = New StreamWriter(cErrFile, True, System.Text.Encoding.Default)
        cDetail = ""
        swerr.WriteLine(cDetail)
        swerr.Flush()
        swerr.WriteLine("SQLCommand : " & cPara1 & " CommandError : " & cPara2)
        swerr.Flush()
        swerr.Close()
    End Sub
    Public Function Date2YMD(ByVal as_DMYDate As String, ByVal as_sign As String) As String
        Dim as_date As String = ""
        If as_DMYDate <> "" And Not IsDBNull(as_DMYDate) Then
            as_date = Mid(as_DMYDate, 7, 4) & as_sign & Mid(as_DMYDate, 4, 2) & as_sign & Mid(as_DMYDate, 1, 2)
        End If
        Return as_date
    End Function
    Public Function ShowDateTH(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            as_date = Mid(as_YMDDate, 7, 2) & "/" & Mid(as_YMDDate, 5, 2) & "/" & (CDbl(Mid(as_YMDDate, 1, 4)) + 543)
        End If
        Return as_date
    End Function
    Public Function ShowDate(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            as_date = Mid(as_YMDDate, 7, 2) & "/" & Mid(as_YMDDate, 5, 2) & "/" & Mid(as_YMDDate, 1, 4)
        End If
        Return as_date
    End Function
    Public Function ShowDateDB(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            as_date = Mid(as_YMDDate, 1, 2) & "/" & Mid(as_YMDDate, 3, 2) & "/" & Mid(as_YMDDate, 5, 4)
        End If
        Return as_date
    End Function
    Public Function ShowDateEng(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            as_date = Mid(as_YMDDate, 1, 2) & "/" & Mid(as_YMDDate, 4, 2) & "/" & (CDbl(Mid(as_YMDDate, 7, 4)) - 543)
        End If
        Return as_date
    End Function
    Public Function GetDateNowEng() As String
        Dim as_date As String = Now.ToString("yyyyMMdd", engDateFormat)
        If as_date <> "" And Not IsDBNull(as_date) Then
            as_date = Mid(as_date, 7, 2) & "/" & Mid(as_date, 5, 2) & "/" & Mid(as_date, 1, 4)
        End If
        Return as_date
    End Function
    Public Function GetDateNowTH() As String
        Dim as_date As String = Now.ToString("yyyyMMdd", engDateFormat)
        If as_date <> "" And Not IsDBNull(as_date) Then
            as_date = Mid(as_date, 7, 2) & "/" & Mid(as_date, 5, 2) & "/" & 543 + CDbl(Mid(as_date, 1, 4))
        End If
        Return as_date
    End Function
    Public Function GetDateNowTHMDY() As String
        Dim as_date As String = Now.ToString("yyyyMMdd", engDateFormat)
        If as_date <> "" And Not IsDBNull(as_date) Then
            as_date = Mid(as_date, 5, 2) & "/" & Mid(as_date, 7, 2) & "/" & 543 + CDbl(Mid(as_date, 1, 4))
        End If
        Return as_date
    End Function
    Public Function GetDateNowTHYMD() As String
        Dim as_date As String = Now.ToString("yyyyMMdd", engDateFormat)
        If as_date <> "" And Not IsDBNull(as_date) Then
            as_date = 543 + CDbl(Mid(as_date, 1, 4)) & "/" & Mid(as_date, 5, 2) & "/" & Mid(as_date, 7, 2)
        End If
        Return as_date
    End Function
    Public Function GetDateNowTHYMD1() As String
        Dim as_date As String = Now.ToString("yyyyMMdd", engDateFormat)
        If as_date <> "" And Not IsDBNull(as_date) Then
            as_date = 543 + CDbl(Mid(as_date, 1, 4)) & Mid(as_date, 5, 2) & Mid(as_date, 7, 2)
        End If
        Return as_date
    End Function
    Public Function ShowDateTimeTH(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            as_date = Mid(as_YMDDate, 7, 2) & "/" & Mid(as_YMDDate, 5, 2) & "/" & (CDbl(Mid(as_YMDDate, 1, 4)) + 543) & " " & Mid(as_YMDDate, 10, 8)
        End If
        Return as_date
    End Function
    Public Function Date2YMDeng(ByVal as_DMYDate As String, ByVal as_sign As String) As String
        Dim as_date As String = ""
        If Not String.IsNullOrEmpty(as_DMYDate) AndAlso as_DMYDate.Length >= 10 Then
            as_date = Mid(as_DMYDate, 7, 4) - 543 & as_sign & Mid(as_DMYDate, 4, 2) & as_sign & Mid(as_DMYDate, 1, 2)
        End If
        Return as_date
    End Function
    Public Function GetExecuteDataSet(ByVal SQLStr As String) As DataSet
        Dim ds As New DataSet()
        Try
            db2cn1.ConnectionString = strcn1
            db2da1.SelectCommand = New SqlCommand(SQLStr, db2cn1)
            db2da1.Fill(ds)
            db2da1.Dispose()
            db2cn1.Close()
        Catch Ex As Exception
            If db2cn1.State = ConnectionState.Open Then db2cn1.Close()
            If db2cn2.State = ConnectionState.Open Then db2cn2.Close()
            'WriteErrorLog(SQLStr, Ex.Message)
            MsgBox(Ex.Message)
            Throw New System.Exception(Ex.Message)
        End Try
        Return ds
    End Function
    Public Function KeyNumber(cTextKey As String, e As KeyPressEventArgs, Optional ByVal cInteger As Boolean = False) As Boolean
        Dim cHandled As Boolean = False
        Dim cNumber As String = ""
        If cInteger = True Then cNumber = "0123456789" Else cNumber = "0123456789."
        If InStr(cNumber, e.KeyChar.ToString) = 0 And Asc(e.KeyChar) <> 8 Then
            cHandled = True
        ElseIf InStr(cTextKey, e.KeyChar.ToString) <> 0 And e.KeyChar.ToString = "." Then
            cHandled = True
        End If
        Return cHandled
    End Function
    Public Function KeyNumber2(cTextKey As String, e As KeyPressEventArgs, Optional ByVal cInteger As Boolean = False) As Boolean
        Dim cHandled As Boolean = False
        Dim cNumber As String = ""
        If cInteger = True Then cNumber = "0123456789" Else cNumber = "-0123456789."
        If InStr(cNumber, e.KeyChar.ToString) = 0 And Asc(e.KeyChar) <> 8 Then
            cHandled = True
        ElseIf InStr(cTextKey, e.KeyChar.ToString) <> 0 And (e.KeyChar.ToString = "." Or e.KeyChar.ToString = "-") Then
            cHandled = True
        End If
        Return cHandled
    End Function
    Public Function ChkNumber(as_num As String) As Double
        If Not IsNumeric(as_num) Then
            ChkNumber = 0
        Else
            ChkNumber = CDbl(as_num)
        End If
    End Function
    Public Function CheckNumeric(ByVal Expression As Object) As Boolean
        If IsNumeric(Expression) Then
            CheckNumeric = True
        Else
            CheckNumeric = False
        End If
        ChkNumeric = CheckNumeric
    End Function
    Public Function ShowNumber(as_num As String, Optional as_digit As Integer = 2) As String
        If Not IsNumeric(as_num) Or as_num = "" Or as_num = "0" Then
            ShowNumber = "0"
        Else
            ShowNumber = FormatNumber(as_num, as_digit)
        End If
    End Function
    Public Function fFindName(ByVal cFile As String, ByVal cSub As String) As String
        Dim cDesPath As String = cPathPic & cSub
        Dim cDesName As String = cFile
        Do While True
            cDesName = Mid(cDesName, InStr(cDesName, "\") + 1)
            If InStr(cDesName, "\") = 0 Then Exit Do
        Loop
        If System.IO.File.Exists(cFile) Then
            If System.IO.Directory.Exists(cDesPath) Then
                System.IO.File.Copy(cFile, cDesPath & cDesName, True)
            Else
                System.IO.Directory.CreateDirectory(cDesPath)
                System.IO.File.Copy(cFile, cDesPath & cDesName, True)
            End If

        End If
        Return cDesPath & cDesName
    End Function
    Public Function fFindAddr(ByVal c2 As String, ByVal c3 As String, ByVal c4 As String, ByVal c5 As String) As String
        'Dim cD, ByVal c1 As String, 
        Dim cT, cA, cP, cC As String
        'If IsDBNull(c1) Then
        '    cD = ""
        'Else
        '    cD = c1
        'End If
        If IsDBNull(c2) Then
            cT = ""
        Else
            cT = c2
        End If
        If IsDBNull(c3) Then
            cA = ""
        Else
            cA = c3
        End If
        If IsDBNull(c4) Then
            cP = ""
        Else
            cP = c4
        End If
        Dim cAddr As String = ""
        cSql = "select t.TambonName as Tambon,a.AumperName as Aumper,p.ProvName as Province from mProvince as p, mAumper as a, mTambon as t " _
            & "where p.ProvID=a.ProvID and p.ProvID=t.ProvID and a.AumperID=t.AumperID " _
            & "and p.ProvID='" & cP & "' and a.AumperID='" & cA & "' and t.TambonID='" & cT & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        Dim printProv As String = ""
        Dim printAum As String = ""
        Dim printTam As String = ""
        If dt2.Rows.Count > 0 Then
            If dt2.Rows(0).Item("Province").ToString.Contains("กรุงเทพมหานคร") Then
                If Not dt2.Rows(0).Item("Province").ToString.StartsWith("จังหวัด") Then
                    printProv = "จังหวัด" & dt2.Rows(0).Item("Province").ToString
                Else
                    printProv = dt2.Rows(0).Item("Province").ToString
                End If
                If Not dt2.Rows(0).Item("Aumper").ToString.StartsWith("เขต") Then
                    printAum = "เขต" & dt2.Rows(0).Item("Aumper").ToString
                Else
                    printAum = dt2.Rows(0).Item("Aumper").ToString
                End If
                If Not dt2.Rows(0).Item("Tambon").ToString.StartsWith("แขวง") Then
                    printTam = "แขวง" & dt2.Rows(0).Item("Tambon").ToString
                Else
                    printTam = dt2.Rows(0).Item("Tambon").ToString
                End If
            Else
                If Not dt2.Rows(0).Item("Province").ToString.StartsWith("จังหวัด") Then
                    printProv = "จังหวัด" & dt2.Rows(0).Item("Province").ToString
                Else
                    printProv = dt2.Rows(0).Item("Province").ToString
                End If
                If Not dt2.Rows(0).Item("Aumper").ToString.StartsWith("อำเภอ") Then
                    printAum = "อำเภอ" & dt2.Rows(0).Item("Aumper").ToString
                Else
                    printAum = dt2.Rows(0).Item("Aumper").ToString
                End If
                If Not dt2.Rows(0).Item("Tambon").ToString.StartsWith("ตำบล") Then
                    printTam = "ตำบล" & dt2.Rows(0).Item("Tambon").ToString
                Else
                    printTam = dt2.Rows(0).Item("Tambon").ToString
                End If
            End If
            cAddr = printTam & " " & printAum & " " & printProv
        End If

        dt2.Dispose()
        If IsDBNull(c5) Then
            cC = ""
        Else
            cC = c5
        End If
        cAddr &= " " & cC
        'Return IIf(Trim(cD & " " & cAddr & " " & cC) = "", "", Trim(cD & " " & cAddr & " " & cC))
        'Return IIf(Trim(cAddr & " " & cC) = "", "", Trim(cAddr & " " & cC))
        Return cAddr
    End Function

    'Function chk_Date(mytext As String) As Integer
    '    Dim eyear As Double = 0
    '    Dim mday, dday As String
    '    chk_Date = 0
    '    If (Trim(mytext) = "") Or ((mytext) = "  /  /") Or (Trim(mytext) = "//") Then
    '        Exit Function
    '    End If
    '    eyear = (Val(Right(mytext, 4))) ''-543
    '    mday = Mid(mytext, 4, 2)
    '    dday = Mid(mytext, 1, 2)
    '    Select Case mday
    '        Case "01", "03", "05", "07", "08", "10", "12"
    '            If Val(dday) > 31 Or Val(dday) = 0 Then
    '                MsgBox("Invalid date", vbExclamation, "Warning")
    '                chk_Date = 1
    '                Exit Function
    '            End If
    '        Case "02"
    '            If Val(dday) = 0 Or Val(dday) > 29 Or Val(dday) = 29 And (Val(eyear Mod 4) <> 0) Then
    '                MsgBox("Invalid date", vbExclamation, "Warning")
    '                chk_Date = 1
    '                Exit Function
    '            End If
    '        Case "04", "06", "09", "11"
    '            If Val(dday) = 0 Or Val(dday) > 30 Then
    '                MsgBox("Invalid date", vbExclamation, "Warning")
    '                chk_Date = 1
    '                Exit Function
    '            End If
    '        Case Else
    '            MsgBox("Invalid date", vbExclamation, "Warning")
    '            chk_Date = 1
    '            Exit Function
    '    End Select
    '    If eyear < 1897 Then
    '        MsgBox("Invalid date", vbExclamation, "Warning")
    '        chk_Date = 1
    '        Exit Function
    '    ElseIf eyear > 2078 Then
    '        MsgBox("Invalid date", vbExclamation, "Warning")
    '        chk_Date = 1
    '        Exit Function
    '    End If
    '    chk_Date = 0
    'End Function

    Public Function SaveDateDB(as_DMYDate As String) As String
        Dim as_date As String = ""
        If as_DMYDate <> "" And Not IsDBNull(as_DMYDate) And Trim(Replace(as_DMYDate, "/", "")) <> "" And as_DMYDate <> "  /  /" Then
            as_date = Mid(as_DMYDate, 7, 4) & Mid(as_DMYDate, 4, 2) & Mid(as_DMYDate, 1, 2)
        End If
        Return as_date
    End Function
    Public Function SaveDateDBEng(as_DMYDate As String) As String
        Dim as_date As String = ""
        If as_DMYDate <> "" And Not IsDBNull(as_DMYDate) And Trim(Replace(as_DMYDate, "/", "")) <> "" And as_DMYDate <> "  /  /" Then
            as_date = (CDbl(Mid(as_DMYDate, 7, 4)) - 543) & Mid(as_DMYDate, 4, 2) & Mid(as_DMYDate, 1, 2)
        End If
        Return as_date
    End Function

    Function chk_Date(mytext As String) As Integer
        Dim eyear As Double = 0
        Dim mday, dday As String
        'check date in thai format mytext ="dd/mm/yyyy"
        'call function format ------ if chk_date(maskedbox1.text) = 0 then "ok" else "not ok"
        If (Trim(mytext) = "") Or ((mytext) = "  /  /") Or (Trim(mytext) = "//") Then
            chk_Date = 0
            Exit Function
        End If
        eyear = (Val(Right(mytext, 4)))
        mday = Mid(mytext, 4, 2)
        dday = Mid(mytext, 1, 2)

        If Val(eyear) < 2400 Then
            If IsDate(mytext) Then  'eyear & mday & dday
                MsgBox("กรุณากรอกปีเป็น พุทธศักราช", vbInformation, "Warning")
                chk_Date = 1
                Exit Function
            Else
                MsgBox("วันที่ไม่ถูกต้อง,กรูณาป้อนวันที่ใหม่", vbInformation, "Warning")
                chk_Date = 1
                Exit Function
            End If
        End If
        Select Case mday
            Case "01", "03", "05", "07", "08", "10", "12"
                If Val(dday) > 31 Or Val(dday) = 0 Then
                    MsgBox("วันที่ไม่ถูกต้อง,กรูณาป้อนวันที่ใหม่", vbInformation, "Warning")
                    chk_Date = 1
                    Exit Function
                End If
            Case "02"
                If Val(dday) = 0 Or Val(dday) > 29 Or Val(dday) = 29 And (Val((eyear - 543) Mod 4) <> 0) Then
                    MsgBox("วันที่ไม่ถูกต้อง,กรูณาป้อนวันที่ใหม่", vbInformation, "Warning")
                    chk_Date = 1
                    Exit Function
                End If
            Case "04", "06", "09", "11"
                If Val(dday) = 0 Or Val(dday) > 30 Then
                    MsgBox("วันที่ไม่ถูกต้อง,กรูณาป้อนวันที่ใหม่", vbInformation, "Warning")
                    chk_Date = 1
                    Exit Function
                End If
            Case Else
                MsgBox("วันที่ไม่ถูกต้อง,กรูณาป้อนวันที่ใหม่", vbInformation, "Warning")
                chk_Date = 1
                Exit Function
        End Select
        chk_Date = 0
    End Function

    Public Function checkAppl(ByVal as_field As String, as_value As String) As Boolean
        Dim chk As Boolean = False
        cSql = "Select * from pApplication Where " & as_field & " = '" & as_value & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            chk = True
        End If
        dt2.Dispose()
        Return chk
    End Function
    Public Function GetMsgboxDel() As String
        Dim cMsg As String = "ข้อมูลถูกนำไปใช้แล้ว ไม่สามารถลบได้"
        Return cMsg
    End Function
    Function con_num_char(Text As String) As String
        Dim N As Integer
        Dim decm As Integer
        Dim j As Integer
        Dim Txtword As String = ""
        Dim state(20) As String, sword(20) As String
        con_num_char = ""
        If Val(Text) = 0 Then
            con_num_char = "ศูนย์"
            Exit Function
        End If
        If Text <> "" Then
            N% = Len(Text)
            Txtword = ""
            For i = N% To 1 Step -1
                Select Case Mid$(Text, i, 1)
                    Case "0"
                        sword(i) = "d"
                    Case "1"
                        If i = N% Then
                            If Len(Text) = 1 Then
                                sword(i) = "หนึ่ง"
                            Else
                                If Mid$(Text, i - 1, 1) <> "0" Or i = N% - 7 Or i = N% Then
                                    If Mid$(Text, i - 1, 1) = "0" And decm = 1 Then 'case decimal
                                        sword(i) = "หนึ่ง"
                                    Else
                                        sword(i) = "เอ็ด"
                                    End If
                                Else
                                    sword(i) = "หนึ่ง"
                                End If
                            End If
                        Else
                            If (i = N% - 6 And Len(Text) > 7) Or (i = N% - 12 And N% <> 13) Then
                                sword(i) = "เอ็ด"
                            Else
                                If i = N% - 1 Or i = N% - 7 Or i = N% - 13 Then
                                    sword(i) = ""
                                Else
                                    sword(i) = "หนึ่ง"
                                End If
                            End If
                        End If
                    Case "2"
                        If i = N% - 1 Or i = N% - 7 Or i = N% - 13 Then
                            sword(i) = "ยี่"
                        Else
                            sword(i) = "สอง"
                        End If

                    Case "3"
                        sword(i) = "สาม"
                    Case "4"
                        sword(i) = "สี่"
                    Case "5"
                        sword(i) = "ห้า"
                    Case "6"
                        sword(i) = "หก"
                    Case "7"
                        sword(i) = "เจ็ด"
                    Case "8"
                        sword(i) = "แปด"
                    Case "9"
                        sword(i) = "เก้า"
                End Select
            Next i
            state(1) = ""
            state(2) = "สิบ"
            state(3) = "ร้อย"
            state(4) = "พัน"
            state(5) = "หมื่น"
            state(6) = "แสน"
            state(7) = "ล้าน"
            state(8) = "สิบ"
            state(9) = "ร้อย"
            state(10) = "พัน"
            state(11) = "หมื่น"
            state(12) = "แสน"
            state(13) = "ล้าน"
            state(14) = "สิบ"
            state(15) = "ร้อย"
            state(16) = "พัน"
            state(17) = "หมื่น"
            j% = 0
            For i = N% To 1 Step -1
                j% = j% + 1
                If sword(i) <> "d" Or j% = 7 Or j% = 13 Then
                    If j% <> 7 Then
                        If sword(i) = "d" Then
                            Txtword = state(j%) + Txtword
                        Else
                            Txtword = sword(i) + state(j%) + Txtword
                        End If
                    Else
                        If sword(i) <> "d" Then
                            Txtword = sword(i) + state(j%) + Txtword
                        Else
                            Txtword = state(j%) + Txtword
                        End If
                    End If
                End If
            Next i
            con_num_char = Txtword
        End If
        Return con_num_char
    End Function
    Public Function FileInUse(ByVal sFile As String) As Boolean
        FileInUse = False
        If System.IO.File.Exists(sFile) Then
            Try
                Using F As New IO.FileStream(sFile, FileMode.Open, FileAccess.ReadWrite, FileShare.None)
                    '// FileInUse = False
                End Using
            Catch
                FileInUse = True
            End Try
        End If
    End Function
    Public Function GenidControl(ConID As String) As String
        Dim dtG As New DataTable
        Dim sql As String
        Dim id As String = "1"
        sql = "select max(ConSeq) as Seq FROM pLegalControl where ConID = '" & Trim(ConID) & "' "
        dtG = modCommon.GetExecuteDataTable1(sql)
        If dtG.Rows.Count > 0 Then
            If dtG.Rows(0).Item(0).ToString = "" Then
                id = 1
            Else
                id = (CDbl(dtG.Rows(0).Item("Seq").ToString) + 1)
            End If
        End If
        Return id
    End Function
    Public Function GetAmtThaiWord(as_text As String) As String
        Dim d As Integer = 0
        Dim tmp As String = ""
        Dim xFont As String = ""
        Dim xBack As String = ""
        Dim stang As String = ""
        Dim xStr As String = ""

        d% = InStr(as_text, ".")
        tmp$ = Format(ChkNumber(as_text), "#0.00")
        xFont$ = tmp$
        If d% > 0 Then
            xFont$ = Mid(tmp$, 1, InStr(tmp$, ".") - 1)
            xBack$ = Mid(tmp$, InStr(tmp$, ".") + 1) 'Right(tmp$, Len(tmp$) - d%)
            stang$ = con_num_char(xBack$) & "สตางค์"
            If stang = "ศูนย์สตางค์" Then stang = ""
        ElseIf d% = 0 Then
            xFont$ = Format(ChkNumber(tmp$), "#0")
        End If
        xStr$ = con_num_char(xFont$) & "บาท" & IIf(stang$ = "", "ถ้วน", "" & stang$)
        Return xStr$
    End Function

    Public Sub UpdateMRRRate()
        Dim cEffRate As String = ""
        Dim cStrDate As String = ""
        Dim cmsg As String = ""
        '--หา rate ที่ Effective date ครั้งสุดท้าย ที่ไม่เกินวันที่ปัจจุบัน
        cSql = "select top 1 IRate_Rate from pIntrate " _
            & "where IRate_Code='MRR' And IRate_EffDate < = '" & GetDateNowTHYMD.Replace("/", "") & "' and IRate_EndDate IS NULL " _
            & "Order by IRate_EffDate desc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cEffRate = dt1.Rows(0).Item("IRate_Rate")
        End If
        dt1.Dispose()
        If cEffRate <> "" Then
            cSql = "Update mControl set sysdate = '" & GetDateNowTHYMD().Replace("/", "") & "',sysvalue =" & cEffRate & " Where sysdesc1='RATE' and sysdesc2='MRR'"
            cmsg = modCommon.GetExecuteNonQuery(cSql)
        End If
    End Sub
    Public Function GetMRRRate(as_date As String) As Double
        Dim cEffRate As Double = 7.875
        Dim cmsg As String = ""
        '--หา rate ที่ Effective date < = as_date ('yyyymmdd')
        cSql = "select top 1 IRate_Rate from pIntrate " _
            & "where IRate_Code='MRR' And IRate_EffDate < = '" & as_date & "' " _
            & "Order by IRate_EffDate desc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cEffRate = CDbl(dt1.Rows(0).Item("IRate_Rate"))
        End If
        dt1.Dispose()
        Return cEffRate
    End Function

    Public Function SaveDateTime() As String
        Try
            Dim strSql As String = "select current_timestamp as cstrdate"
            Dim dt As New DataTable
            Dim cSysDate As String = ""
            Dim cSysDate2 As Date
            Dim myear As String = ""
            dt1 = modCommon.GetExecuteDataTable1(strSql)
            cSysDate2 = dt1.Rows(0).Item("cstrdate")
            cSysDate = cSysDate2.ToString("yyyyMMdd HH:mm:ss", engDateFormat)
            Return cSysDate
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Sub BeginTran()
        cntrn.ConnectionString = strcn1
        cntrn.Open()
        Trans = cntrn.BeginTransaction
        cmdtrn = New SqlCommand
        cmdtrn.Connection = cntrn
        cmdtrn.Transaction = Trans
    End Sub

    Public Sub GetExecuteNonQueryTran(ByVal SQLStr As String)
        cmdtrn.CommandText = SQLStr
        cmdtrn.ExecuteNonQuery()
    End Sub

    Public Sub CommitTran()
        Trans.Commit()
        cntrn.Close()
    End Sub

    Public Sub RollbackTran()
        Trans.Rollback()
        cntrn.Close()
    End Sub
    Public Function chkDBNull(ByRef nullString As Object) As String
        If IsDBNull(nullString) Then
            Return ""
        Else
            Return nullString.ToString()
        End If

    End Function
    Public Function chkNull(ByRef nullString As Object) As String
        If IsDBNull(nullString) Then
            Return ""
        Else
            Return nullString.ToString()
        End If

    End Function
    Public currentform As Form = Nothing
    Public Sub OpenChildForms(ChildForm As Form)
        If currentform IsNot Nothing Then currentform.Close()
        currentform = ChildForm
        ChildForm.TopLevel = False
        ChildForm.FormBorderStyle = FormBorderStyle.None
        ChildForm.Dock = DockStyle.Fill
        FrmMainMenu.MenueExecutionProceeding.Controls.Add(ChildForm)
        FrmMainMenu.MenueExecutionProceeding.Tag = ChildForm
        ChildForm.BringToFront()
        ChildForm.Show()
    End Sub
    Public Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
    End Sub

    Public Function chkReplace(ByRef ReString As Object) As String
        ReString = Trim(ReString.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbCrLf, ""))
        Return ReString
    End Function
    Public Function SplitString(ByVal xString As String)

        Dim str As String
        Dim myDate As String
        Dim strArr() As String
        str = xString
        strArr = str.Split("/") ' แยกสตริงด้วยเครื่องหมาย -
        myDate = strArr(2) & "-" & strArr(1) & "-" & strArr(0) & " "
        'myDate &= strArr(2) & "-" & strArr(2) & "-" & strArr(4) ' เอากลับมารวมใหม่
        Return myDate ' ส่งค่ากลับ
    End Function
    Public Function SplitStringTH(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            If CDbl(Mid(as_YMDDate, 1, 4)) > 2500 Then
                as_date = Mid(as_YMDDate, 9, 2) & "/" & Mid(as_YMDDate, 6, 2) & "/" & Mid(as_YMDDate, 1, 4)
            Else
                as_date = Mid(as_YMDDate, 9, 2) & "/" & Mid(as_YMDDate, 6, 2) & "/" & (CDbl(Mid(as_YMDDate, 1, 4)) + 543)
            End If

        End If
        Return as_date
    End Function

    Public Function TextMonth(ByVal xDate As String)
        If xDate = "" Then
            Return xDate
            Exit Function
        End If
        Dim MM As String = ""
        Dim ShowData As String = ""
        Dim DDate As String = ""
        If xDate.Length = "10" Then
            DDate = SplitStringTH(xDate)
        Else
            If Mid(xDate, 1, 4) < 2500 Then
                DDate = ShowDateTH(xDate)
            Else
                DDate = ShowDate(xDate)
            End If

        End If

        Select Case Trim(DDate.Substring(3, 2))
            Case "01"
                MM = "มกราคม"
            Case "02"
                MM = "กุมภาพันธ์"
            Case "03"
                MM = "มีนาคม"
            Case "04"
                MM = "เมษายน"
            Case "05"
                MM = "พฤษภาคม"
            Case "06"
                MM = "มิถุนายน"
            Case "07"
                MM = "กรกฎาคม"
            Case "08"
                MM = "สิงหาคม"
            Case "09"
                MM = "กันยายน"
            Case "10"
                MM = "ตุลาคม"
            Case "11"
                MM = "พฤศจิกายน"
            Case "12"
                MM = " ธันวาคม"

        End Select
        ShowData = Trim(DDate.Substring(0, 2)) & " " & MM.Trim & " " & DDate.Substring(6, 4)
        Return ShowData
    End Function

    Public Function GetYear2(asYear As Integer) As String
        Dim cYear As String = asYear
        If Int(Format(Date.Now, "yyyy")) > 2500 Then
            cYear = asYear + 543
        End If
        Return cYear
    End Function
    Public Function checkAssessDealer(ByVal as_field As String, as_value As String) As Boolean
        Dim chk As Boolean = False
        cSql = "Select * from pCollAssessment Where " & as_field & " = '" & as_value & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            chk = True
        End If
        dt2.Dispose()
        Return chk
    End Function
    Public Function checkInsureDealer(ByVal as_field As String, as_value As String) As Boolean
        Dim chk As Boolean = False
        cSql = "Select * from pCollInsurance Where " & as_field & " = '" & as_value & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            chk = True
        End If
        dt2.Dispose()
        Return chk
    End Function
    Public Function checkpAppContract(ByVal as_field As String, as_value As String) As Boolean
        Dim chk As Boolean = False
        cSql = "Select * from pAppContract Where " & as_field & " = '" & as_value & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            chk = True
        End If
        dt2.Dispose()
        Return chk
    End Function
    Public Function ShowDateCysth(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        Dim Yyear As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            Yyear = Mid(as_YMDDate, 1, 4)
            If Yyear < 2500 Then
                If Date.Now.ToString("yyyy") > 2500 Then
                    Yyear = Yyear + 543
                Else
                    Yyear = Yyear '+ 543
                End If

            End If
            as_date = Mid(as_YMDDate, 7, 2) & "/" & Mid(as_YMDDate, 5, 2) & "/" & Yyear
        End If
        Return as_date
    End Function
    Public Function GetDateEng(ByVal as_YMDDate As String) As String
        Dim as_date As String = ""
        If as_YMDDate <> "" And Not IsDBNull(as_YMDDate) Then
            'as_date = Mid(as_YMDDate, 1, 2) & Mid(as_YMDDate, 4, 2) & (CDbl(Mid(as_YMDDate, 7, 4)) - 543)
            Dim EngYYYY As String = ""
            EngYYYY = Mid(as_YMDDate, 1, 4)
            If EngYYYY > 2500 Then
                as_date = (CDbl(Mid(as_YMDDate, 1, 4)) - 543) & Mid(as_YMDDate, 5, 2) & Mid(as_YMDDate, 7, 2)
            Else
                as_date = (CDbl(Mid(as_YMDDate, 1, 4))) & Mid(as_YMDDate, 5, 2) & Mid(as_YMDDate, 7, 2)
            End If

        End If
        Return as_date
    End Function

    Function calDateDiff(as_type As String, FromDate As Date, ToDate As Date) As String
        calDateDiff = DateDiff(as_type, FromDate, ToDate)
        asDiff = calDateDiff
    End Function
    ''---------------------Loan------------------------------------------------------------------------
    Public Sub SavePathFileTemp(ByVal cStartFile As String, ByVal cDesFile As String)
        Dim cTempPath As String = "C:\temp"
        If Not Directory.Exists(cTempPath) Then
            Directory.CreateDirectory(cTempPath)
        End If

        If System.IO.File.Exists(cStartFile) Then
            If System.IO.File.Exists(cDesFile) Then
                System.IO.File.Delete(cDesFile)
            End If
            System.IO.File.Copy(cStartFile, cDesFile, True)
        End If
    End Sub
    Public Sub SavePathFile(ByVal cFile As String, ByVal cSub As String)
        Dim cDesPath As String = cPathDoc & cSub
        Dim cDesName As String = cFile
        If Not Directory.Exists(cDesPath) Then
            Directory.CreateDirectory(cDesPath)
        End If
        Do While True
            cDesName = Mid(cDesName, InStr(cDesName, "\") + 1)
            If InStr(cDesName, "\") = 0 Then Exit Do
        Loop
        If System.IO.File.Exists(cFile) Then
            If System.IO.Directory.Exists(cDesPath) Then
                System.IO.File.Copy(cFile, cDesPath & pAppID & " " & cDesName, True)
            Else
                System.IO.Directory.CreateDirectory(cDesPath)
                System.IO.File.Copy(cFile, cDesPath & pAppID & cDesName, True)
            End If
        End If
    End Sub
    Public Sub sendmailapprove(ByVal MailSender As String, ByVal MailCC As String, MailSenderPass As String, MailTo As String _
                               , Subject As String, Message As String) 'Approve As String

        If MsgBox("Confirm To Sent Mail ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        SendMail(MailTo, MailCC, "", "", "", "", Subject, Message, MailSender, MailSenderPass)
        'Dim MailTo As String = ""
        'Dim Subject As String = " "
        'Dim Message As String = ""
        'Dim MailSender As String = ""
        'Dim MailSenderPass As String = ""

        'cSql = "select * from mControl where sysdesc1= 'MAIL' and sysdesc2 = 'LEGAL-IN' and sysvalue2 not in ('Head') and sysvalue4='" & Trim(Approve) & "'  "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    For i = 0 To dt1.Rows.Count - 1
        '        MailSender = chkNull(dt1.Rows(i).Item("sysvalue"))
        '        MailSenderPass = chkNull(dt1.Rows(i).Item("sysvalue2"))
        '        Subject = chkNull(dt1.Rows(i).Item("sysdesc3"))
        '        Message = chkNull(dt1.Rows(i).Item("sysdesc4"))
        '        MailTo = chkNull(dt1.Rows(i).Item("sysvalue3"))
        '        If MailSender <> "" Then
        '            SendMail(MailTo, "", "", "", "", "", Subject, Message, MailSender, MailSenderPass)
        '        End If
        '    Next

        'End If
        'dt1.Dispose()


        '*********************************
    End Sub
    Public Sub SendMail(MailTo As String, MailCC As String, MailBCC As String,
                              MailFile1 As String, MailFile2 As String, MailFile3 As String, MailSubject As String,
                              MailMessage As String, MailUserID As String, MailUserPass As String)
        Dim sCommand As String
        Dim aswait As String
        Try
            '   "v_saravut@hotmail.com|||SentLetter.pdf|||subject|message|sarawut@is-professional.com|eve2522"
            sCommand = Application.StartupPath & "\" & "CLCSendMailLoan.exe " & MailTo & "|" & MailCC & "|" & MailBCC & "|" & MailFile1 & "|" & MailFile2 & "|" & MailFile3 & "|" & MailSubject & "|" & MailMessage & "|" & MailUserID & "|" & MailUserPass
            aswait = Shell(Trim(sCommand), vbHide, True)
        Catch ex As Exception

        End Try

    End Sub
    Public Sub InsertNotis(ConID As String, Trandate As String, DebtDate As String, CenDate As String)
        'insert pDetail ออกจดหมาย แก้ไข บอกเลิก
        cSql = "select * from  pLegalContract  where  ConID ='" & ConID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cSql = " update pLegalContract set "
            cSql &= " NotisDate='" & Trandate & "',"
            cSql &= " DebtDate='" & DebtDate & "',"
            cSql &= " CancelConDate='" & CenDate & "' "
            cSql &= " WHERE ConID ='" & ConID & "'"
        Else

            cSql = "Insert into pLegalContract (ConID, NotisDate, DebtDate, CancelConDate,CreateUser, CreateDate)"
            cSql &= "  values ("
            cSql &= "'" & Trim(ConID) & "',"
            cSql &= "'" & Trim(Trandate) & "',"
            cSql &= "'',"
            cSql &= "'',"
            cSql &= " '" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(GetSaveDate()) & "' )"

        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        dt1.Dispose()

        cSql = "select *from pCollectionletters"
        cSql &= " Where ConID='" & ConID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cSql = " update pCollectionletters set "
            cSql &= " LetTranDate='" & Trandate & "',"
            cSql &= " LetDebtDate='" & DebtDate & "',"
            cSql &= " NotisDate='" & CenDate & "' "
            cSql &= " WHERE ConID ='" & ConID & "'"
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        dt1.Dispose()


    End Sub
    Public Function GENFileid()
        Dim dtG As DataTable
        Dim sql As String
        Dim id As String = ""
        sql = "SELECT max(fileId) as id FROM pLegalFile"
        dtG = modCommon.GetExecuteDataTable1(sql)
        If dtG.Rows.Count > 0 Then
            If dtG.Rows(0).Item(0).ToString = "" Then
                id = "0001"
            Else
                id = CDbl(dtG.Rows(0).Item(0).ToString + 1).ToString("000#")
            End If
        Else
            id = "0001"
        End If
        Return id
    End Function
    Public Sub ChangeStatusPcontrol()
        Dim dtchk As New DataTable
        Dim court As String = "R"
        Dim Conid As String = ""
        Dim NStatus As String = ""
        Dim SueDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        cSql = "select * from  pLoanBalance  where  LegalStatus = 'R' "
        dtchk = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dtchk.Rows.Count - 1
            Conid = dtchk.Rows(i).Item("ConID")
            cSql = "select * from  pLegalControl  where  ConID ='" & Trim(Conid) & "' and PrevStatus = 'R' "
            cSql &= " and Court = 'R' and Status = 'R' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,CreateUser,CreateDate,CurrentRespon,Assignment,Remarks)"
                cSql &= "  values ("
                cSql &= "'" & Trim(Conid) & "',"
                cSql &= "'R',"
                cSql &= "'" & Trim(court) & "',"
                cSql &= "'" & GenidControl(Trim(Conid)) & "',"
                cSql &= "'" & Trim(SueDate) & "',"
                cSql &= "'" & Trim("R") & "',"
                cSql &= "'" & Trim(NStatus) & "',"
                cSql &= "'" & Trim(cUserID) & "',"
                cSql &= "'" & Trim(GetSaveDate()) & "',"
                cSql &= "'" & Trim(cUserID) & "',"
                cSql &= "'" & Trim(cUserID) & "',"
                cSql &= "''"
                cSql &= ")"
            Else
                cSql = " update pLegalControl set"
                cSql &= " Status = 'R',"
                cSql &= " StatusDate = '" & Trim(SueDate) & "',"
                cSql &= " PrevStatus = '" & Trim("R") & "',"
                cSql &= " NextStatus = '" & Trim(NStatus) & "', "
                cSql &= " Remarks = '' ,"
                cSql &= " UpdateUser = '" & Trim(cUserID) & "',"
                cSql &= " UpdateDate = '" & Trim(GetSaveDate) & "', "
                cSql &= " CurrentRespon = '" & Trim(cUserID) & "',"
                cSql &= " Assignment = '" & Trim(cUserID) & "' "
                cSql &= " WHERE ConID='" & Trim(Conid) & "' and Status = 'R'  and Court= '" & Trim(Conid) & "' "
            End If
            dt1.Dispose()
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        Next
        dtchk.Dispose()
    End Sub
    Public Function GenReferenceNo(asMode As String, asCode As String) As String
        Dim dtgen As New DataTable
        Dim c_Year As String
        Dim c_SaveDate As String
        Dim c_Seq As Integer = 0
        c_Year = Mid(GetDateNow("YMD"), 1, 4)
        c_SaveDate = GetSaveDate()

        cSql = "Select * From pReferenceNo where pRefTrans ='" & asMode & "' and pRefPrefix ='" & asCode & "' " _
            & "and pRefBran ='CLC' "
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
                & "and pRefBran ='CLC' "

        End If
        dtgen.Dispose()
        GetExecuteNonQueryTran(cSql)
        Return c_Seq

    End Function
    Public Sub GetExecuteNonQueryTranPara(ByVal SQLStr As String, ByVal param() As SqlParameter)
        cmdtrn.CommandType = CommandType.Text
        cmdtrn.CommandText = SQLStr
        cmdtrn.Parameters.AddRange(param)
        cmdtrn.ExecuteNonQuery()
    End Sub

End Module
