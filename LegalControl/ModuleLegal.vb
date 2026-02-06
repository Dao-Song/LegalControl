Imports System.Threading
Imports System.Globalization
Imports System.Data.SqlClient
Imports System.Text
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.CrystalReports.Design
Imports CrystalDecisions.Shared.SharedUtils
Imports System.Math

Module ModuleLegal
    'As At 04/10/2019
    'Define สำหรับ SQL
    'Public cSql As String = "" 'อยู่ใน modCommon.vb
    Public cSql1 As String = ""
    Public cSql2 As String = ""
    Public cSql3 As String = ""
    Public cmd As SqlCommand
    Public conn As New SqlConnection
    Public dr As SqlDataReader
    Public dr2 As SqlDataReader
    Public ds As New DataSet
    'Public ds2 As New DataSet
    Public da As New SqlDataAdapter
    Public da2 As New SqlDataAdapter
    'Public dataTab As New DataTable
    'Public dt2 As New DataTable
    Public TableName As String = ""
    Public sqlErr As String = ""

    Public uLoginID As String
    Public uLevel As String
    Public tChangRate As String = ""
    Public GDate As Date

    'กำหนดค่า รายละเอียดของการรับฝาก CBORenewCLC / TXTRenewCLC.Text 16/01/2020 ยังไม่ได้เอาไปใช้แก้ไข
    '09/04/2020 - แก้ค่า cRenewText จาก 999999999999999 เป็น 999 และแก้ตรง TxtRenewCLC.text ใน frmWithdrawPaid
    '09/04/2020 - แก้ให้ cRenewText ไป Gen ค่า ตอนเข้าโปรแกรม ที่ FrmMenu cSql = "select * from mCompanyAcc where AccountName = 'ต่อใบรับฝากเงิน'"
    Public cRenewCBO As String = "ต่อใบรับฝากเงิน - ."
    'Public cRenewText As String = '999999999999999'
    Public cRenewText As String = "999"

    'Define ตัวแปรสำหรับ DataGridShow
    Public rGridRow As Integer
    Public cGridColumns As Integer
    Public GridName As New DataGridView
    Public GridFieldType As String = ""
    Public sDataRow As Integer 'สำหรับบอกตำแหน่งที่ Click Row บน DataGrid

    'สำหรับ Conver วันที่จาก DataGrid เพื่อนำไปแสดงใน DateTimePicker
    Public GridDate As Date
    Public TextDate As Date

    '16/01/2020 - สำหรับแปรง GridDate
    Public tTempText As String = ""
    Public tTempDate As Date

    'Define ตัวแปรสำหรับ Insert และ Update ค่า SmallDateTime
    Public sDD As Integer = Now.Day
    Public sMM As Integer = Now.Month
    Public sYYYY As Integer = Now.Year
    Public sHH As Integer = Now.Hour
    Public sMIN As Integer = Now.Minute
    Public sSS As Integer = Now.Second
    Public sNN As Integer = 0
    Public cSQLDate As String = "DATETIMEFROMPARTS(" & sYYYY & "," & sMM & "," & sDD & "," & sHH & "," & sMIN & "," & sSS & "," & sNN & ")"

    'Define สำหรับ Customer เพื่อส่งต่อไปทำการเปิดบัญชี
    Public OPCust As String = ""
    Public OPCustType As String = ""
    Public OPACNumber As String = ""
    Public OPACName As String = ""
    Public OPBranch As String = ""
    Public OPACStatus As String = ""
    Public OPACType As String = ""
    Public OPCustCIF1 As String = ""
    Public OPCustID1 As String = ""
    Public OPCustName1 As String = ""
    Public OPCustCIF2 As String = ""
    Public OPCustID2 As String = ""
    Public OPCustName2 As String = ""
    'Public OPCustSurName As String = ""
    Public OPOpenFor As String = ""
    Public OPOpenBy As String = ""
    Public OPSignature As String = ""
    Public OPSignature01 As String = ""
    Public OPSignature02 As String = ""
    Public OPSignature03 As String = ""
    Public OPSignature04 As String = ""
    Public OPSignature05 As String = ""
    Public OPSignature06 As String = ""
    'Public OPOpenDate As String = ""
    'Public OPCreateDate As Date
    Public OPCreateUser As String = ""
    Public OPACAppvStatus As String = ""
    Public OPACAppvReason As String = ""
    Public OPACAppvRemark As String = ""
    Public OPACReInDate As Date
    Public OPACReInUser As String

    Public OPACOpenSEQ As String

    Public OPCustTypeCHK As String = ""
    Public OPBigPicName As String = ""
    '09/10/2019 เพิ่ม เงื่อนไขการสั่งจ่ายและ Sig ของ นิติบุคคล
    Public OPACConPayment As String = ""
    Public OPACSigCorpNum As String = ""
    Public OPACSigCorp1 As String = ""
    Public OPACSigCorp2 As String = ""
    Public OPACSigCorp3 As String = ""
    Public OPACSigCorp4 As String = ""

    'Public OPSigPathServer As String = "C:\CLC_Image\Deposit\Signature\"
    Public OPSigPathServer As String
    Public OPSigPath As String = ""
    Public OpSigPath01 As String = ""
    Public OpSigPath02 As String = ""
    Public OpSigPath03 As String = ""
    Public OpSigPath04 As String = ""
    Public OpSigPath05 As String = ""
    Public OpSigPath06 As String = ""
    Public OPSigName As String = ""
    Public OPSigName01 As String = ""
    Public OPSigName02 As String = ""
    Public OPSigName03 As String = ""
    Public OPSigName04 As String = ""
    Public OPSigName05 As String = ""
    Public OPSigName06 As String = ""
    Public OPACChqRevName As String = ""

    Public SigName As String = ""

    Public OPEven As String = ""


    'Define สำหรับ เลขที่ใบรับฝากเงิน Reference No -  Receiving Deposit Amount
    Public RevRefNo As String = ""
    Public RevDepYY As Integer = Now.Year + 543
    Public RevDepMM As String = "" 'ระยะเวลาการฝาก 12 เดือน หรือ 1 ปี = 01 / 24 เดือน หรือ 2 ปี = 02
    Public RevDepIntPaid As String = "" 'จ่ายรายเดือน = 01 / จ่ายเมื่อครบกำหนด = 13
    Public RevDep7 As String = "/"
    Public RevDepRun As String = ""  ' pReferenceNO  DEP / REV 
    Public RecevEven As String = ""

    Public cRecvName As String = ""
    Public cRecvTotalAmt As Double
    Public cRecvAvalAmt As Double
    Public cRecvUseAmt As Double

    'for pDepReceived
    Public sRecvRefno As String = ""
    Public sRecvDate As Date
    Public sRecvCustCIF As String = ""
    Public sRecvSEQ As String = ""
    Public sRecvType As String = ""
    Public sRecvPayAmount As Double
    Public sRecvPayNo As String = "" 'TR Reference / CQH CheqNumber
    Public sRecvPayDate As Date
    Public sRecvPayTime As String = ""
    Public sRecvPayBank As String = ""
    Public sRecvPayBranch As String = ""
    Public sRecvToOurAC As String = ""
    Public sRecvRemark As String = ""
    Public sRecvAmtUsed As Double
    Public sRecvBalance As Double
    Public sRecvPayStat As String = ""
    Public sRecvPayUpdate As Date
    Public sUserUpdate As String = ""

    'for pDepClearing
    Public sClearRefNo As String = ""
    Public sClearDate As Date
    Public sClearOwnAcc As String = ""
    Public sClearSeq As String = ""
    Public sClearRecvNo As String = ""
    Public sClearCIF As String = ""
    Public sClearRecSeq As String = ""
    Public sClearChqNo As String = ""
    Public sClearChqDate As Date
    Public sClearChqBank As String = ""
    Public sclearChqBranch As String = ""
    Public sClearChqAmt As Double
    Public sClearStatus As String = ""
    Public sClearReason As String = ""
    Public sClearUpDate As Date
    Public sClearUser As String = ""
    'เพิ่มเติม
    Public CHQEvent As String = ""
    Public CHQCustName As String = ""
    Public CHQBankID As String = ""

    'for pReference
    Public SpRefTrans As String = ""
    Public SpRefBran As String = ""
    Public SpRefYear As String = ""
    Public SpRefPrefix As String = ""
    Public SpRefSeq As Integer = 0

    'for InterestTotal
    Public cTotalIntCal As Double
    Public cDepAmount As Double
    Public cDuration As Integer
    Public cIntSeq As Integer
    Public cRateApprove As Double
    Public cTotalInt As Double
    Public cTotalPenInt As Double
    Public cIntPerDay As Double
    Public cIntAmortization As Double
    Public cTaxAccrued As Double
    Public cFirstIntDate As Date
    Public cNextIntDate As Date
    Public cLastIntDate As Date
    Public cPrevIntDate As Date
    Public cPenRate As Double

    Public cDepACNo As String
    Public cDepNo As String
    Public CDepCustCIF As String
    Public cTaxRate As Double
    Public cTaxAmount As Double
    Public cPenTaxAmount As Double
    Public cNetInt As Double

    'for Withdrawal
    Public cDepDue As Date
    Public cDepDate As Date
    Public cPrinWTDAmt As Double = 0.00
    Public cIntWTDAmt As Double = 0.00
    Public cNetPrinAmt As Double
    Public cWTDType As String = ""
    Public cRenewAmt As Double = 0.00
    Public cDepIntPayCond As String = ""
    Public cPrinDeduct As Double = 0.00
    Public cPenNetAmt As Double = 0.00
    Public cPenMinusPaid As Double = 0.00
    Public cWTDDate As Date
    Public cCHKHolidayDate As Date
    Public cWTDDuration As Integer
    Public cWTDDurationExtend As Integer

    Public cExtendInt As Double
    Public cExtendTax As Double
    Public cExtendNetInt As Double
    Public cDepExpiryDate As Date
    'Public cIntperDay As Double
    Public cNetTaxAmt As Double

    'for pDepMonthInt
    Public sDepNo As String = ""
    Public sIntSeq As Integer
    Public sIntDepPeriod As Integer
    Public sIntCaldate As Date
    Public sIntCalFrom As Date
    Public sIntCalTo As Date
    Public sIntDays As Integer
    Public sIntPrinciple As Double
    Public sIntRate As Double
    Public sIntAmount As Double
    Public sIntTaxAmount As Double
    Public sIntNetAmount As Double
    Public sIntStatus As String = ""
    Public sIntCalPrev As Date
    Public sIntPaidBy As String = ""
    Public sIntPaiddate As Date
    Public sIntPaidBank As String = ""
    Public sIntPaidBranch As String = ""
    Public sIntPaidACC As String = ""
    Public sIntPaidStatus As String = ""
    Public sIntPaidRefNo As String = ""
    Public sAppvDate As Date
    Public sAppvUser As String = ""
    'Public sDepACNo As String = "" ใช้ร่วมกัย pDepositMain
    Public sPaidACName As String = ""

    'for pDepositMain ส่วนของ ดอกเบี้ย
    Public sDepAcNo As String = ""
    Public sIntAmortization As Double
    Public sNextIntDate As Date
    Public sLastIntDate As Date
    'Public sIntseq As Integer 'ใช้ร่วมกับ pDepMonthInt
    Public sTaxAccrued As Double
    Public sPrevIntDate As Date
    Public sDepExpiryDate As Date
    Public sDepWTDDate As Date

    'for pDepWTDMain
    Public sWTDDepNo As String = ""
    Public sWTDDate As Date
    Public sWTDType As String = ""
    Public sWTDPrincipleAmt As Double
    Public sWTDInterestAmt As Double
    Public sWTDPrincipleDeduct As Double
    Public sWTDIntTaxAmt As Double
    Public sWTDPrinciple As Double
    Public sWTDInterest As Double
    Public sWTDRenewAmt As Double
    Public sWTDStatus As String = ""
    Public sWTDPaidRef As String = ""
    Public sWTDDepDate As Date
    Public sWTDDepExpiry As Date
    Public sWTDDepACC As String = ""
    Public sCheckUser As String = ""
    Public sCheckDate As Date
    Public sWTDDuration As Integer
    Public sWTDDurationExtend As Integer
    Public sWTDExtendInt As Double
    Public sWTDExtendTax As Double
    Public sWTDIntRate As Double
    Public sWTDPenRate As Double
    Public sWTDAsType As String = ""
    Public sWTDPeriod As Integer
    Public sWTDDepCIF As String = ""

    '08/01/2020-Duration สุดท้ายของการถอน - ลง Table pDepWTDMain
    Public sLastDura As Integer

    Public sPenDura1 As Integer
    Public sPendura2 As Integer
    Public sPenInt1 As Double
    Public sPenInt2 As Double
    Public sPenTax1 As Double
    Public sPenTax2 As Double
    Public sPenNet1 As Double
    Public sPenNet2 As Double
    Public sPaidInt As Double 'ดอกเบี้ยที่จ่ายไปแล้วสำหรับกรณีถอนก่อนครบกำหนด

    'for Payment 
    Public cPaymentAmt As Double

    'for pDepWTDPaid
    Public sPaidRefNo As String = ""
    Public sPaidEventDate As Date
    Public sPaidBy As String = ""
    Public sPaidBankNo As String = ""
    Public sPaidBranchNo As String = ""
    Public sPaidBranchName As String = ""
    Public sPaidACC As String = ""
    Public sPaidName As String = ""
    Public sPaidDate As Date
    Public sPaidAmount As Double = 0.00
    Public sPaidDocNo As String = ""
    Public sDepACCNO As String = ""
    Public sDepCIFNo As String = ""
    'Public sDepNo As String = ""     ' มีอยู่แล้วเรียกใช้ได้เลย
    Public sCLCPaidAcc As String = ""
    Public sChequeDate As Date
    Public sPaidStatus As String = ""
    'Public sWTDType As String = "" ' มีอยู่แล้วเรียกใช้ได้เลย
    Public sRevRefNoRenew As String = ""
    Public sRenewAmount As Double
    Public sCreateUser As String = ""
    Public sCreateDate As Date
    'Public sAppvUser As String = ""  ' มีอยู่แล้วเรียกใช้ได้เลย
    'Public sAppvDate As Date         ' มีอยู่แล้วเรียกใช้ได้เลย
    Public sPaidChqName As String = ""
    '08/01/2020 - เพิ่ม Field
    Public sUpdateCustACC As String = ""
    Public sRenewRef As String = ""
    Public sRenewACC As String = ""
    Public sFullBank As String = ""
    Public sFullBranch As String = ""
    Public sPayDocNo As String = ""

    '08/01/2020 - Inquiry ข้าม Form ของรายการถอน
    Public WDInqID As String = ""
    Public WDDepNo As String = ""

    Sub SetYear()
        'System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US")
        System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("th-TH")
        System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture

    End Sub

    Sub DatePickerYear(DatePickerName As DateTimePicker)
        'DatePickerName.Format = DateTimePickerFormat.Custom
        'Dim yearTH As Integer = DatePickerName.Value.Year + 543 'Value.Year ของ DateTimePicker จะเป็น ปี ค.ศ. เสมอ
        'Dim yTH As String = "dd/MM/" & yearTH & ""
        'DatePickerName.CustomFormat = yTH
        ''DatePickerName.Format = DateTimePickerFormat.Short

        'New from Dao 03/10/2019
        DatePickerName.Format = DateTimePickerFormat.Custom
        If DatePickerName.Checked = False Then
            DatePickerName.CustomFormat = " "
            DatePickerName.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = DatePickerName.Value.Year
            Dim yTH As String = ""
            DatePickerName.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = DatePickerName.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            DatePickerName.CustomFormat = yTH
        End If
    End Sub

    Function ReadGridDateText(GridDateText As String) As Date

        GDate.ToShortDateString()

        If Mid(GridDateText, 7, 4) < 1900 Then
            GDate = New Date(Val(Mid(GridDateText, 7, 4) + 543), Val(Mid(GridDateText, 4, 2)), Val(Mid(GridDateText, 1, 2)))
        ElseIf Mid(GridDateText, 7, 4) > 2500 Then
            GDate = New Date(Val(Mid(GridDateText, 7, 4) - 543), Val(Mid(GridDateText, 4, 2)), Val(Mid(GridDateText, 1, 2)))
        ElseIf Mid(GridDateText, 7, 4) >= 1900 And Mid(tTempText, 7, 4) <= 2500 Then
            GDate = New Date(Val(Mid(GridDateText, 7, 4)), Val(Mid(GridDateText, 4, 2)), Val(Mid(GridDateText, 1, 2)))
        End If


        'If Mid(GridDateText, 7, 4) > 2500 Then
        '    GridDateText = Mid(GridDateText, 1, 6) & Val(Mid(GridDateText, 7, 4) - 543)
        'End If

        Return GDate 'GridDateText
    End Function

    Function ChkTextTODate(tTempDate As Date) As Date
        If tTempDate.Year < 1900 Then
            tTempDate = New Date(tTempDate.Year + 543, tTempDate.Month, tTempDate.Day)
        End If
        If tTempDate.Year > 2500 Then
            tTempDate = New Date(tTempDate.Year - 543, tTempDate.Month, tTempDate.Day)
        End If
        Return tTempDate
    End Function

    'Function GridReadDate(GridDate As Date)
    '    Dim DTPGridYearEN As Integer
    '    If GridDate.Year > 2500 Then
    '        DTPGridYearEN = GridDate.Year - 543
    '        GridDate = GridDate.Day & "/" & GridDate.Month & "/" & DTPGridYearEN
    '    End If
    '    Return GridDate
    'End Function

    Public cTHDate As Date
    Public cENDate As Date
    Function CnvDateTHtoDateENG(cTHDate As Date) As Date
        Dim cENYear As Integer
        If cTHDate.Year > 2500 Then
            cENYear = cTHDate.Year - 543
            'cENDate = cTHDate.Day & "/" & cTHDate.Month & "/" & cENYear
            cENDate = New Date(cENYear, cTHDate.Month, cTHDate.Day)
        Else
            cENDate = cTHDate
        End If
        Return cENDate
    End Function

    Function TextDateCNV(TextDate As Date) As String
        Dim THDate As String = ""
        Dim TextDateYear As Integer
        If TextDate.Year < 2500 Then
            TextDateYear = TextDate.Year + 543
        Else
            TextDateYear = TextDate.Year
        End If

        If TextDate.Month < 10 And TextDate.Day < 10 Then
            THDate = "0" & TextDate.Day & "/0" & TextDate.Month & "/" & TextDateYear
        ElseIf TextDate.Month < 10 And TextDate.Day >= 10 Then
            THDate = TextDate.Day & "/0" & TextDate.Month & "/" & TextDateYear
        ElseIf TextDate.Month >= 10 And TextDate.Day >= 10 Then
            THDate = TextDate.Day & TextDate.Month & "/" & TextDateYear
        ElseIf TextDate.Month >= 10 And TextDate.Day < 10 Then
            THDate = "0" & TextDate.Day & TextDate.Month & "/" & TextDateYear
        End If

        Return THDate
    End Function

    Sub KeyDatePickUP(sender As Object, e As KeyEventArgs)
        e.SuppressKeyPress = True
        'MessageBox.Show("Please select date from DropDown.", "DropDown Pickup Date", 0, MessageBoxIcon.Information)
    End Sub

    Public Function ConnectSQL()
        MainConnect()
        conn = New SqlConnection(" data source = " & cServer & "; initial catalog = " & cDBName & "; user id = " & cDBUser & "; password = " & cDBPass & "; ")
        conn.Open()
        OPSigPathServer = cPathPic & "\Deposit\Signature\"
        Return conn
    End Function

    Function SqlExecuteNonQuery(cSql As String) As String
        sqlErr = ""
        Try
            ConnectSQL()
            cmd = New SqlClient.SqlCommand(cSql, conn)
            cmd.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            sqlErr = ex.Message
            If conn.State = ConnectionState.Open Then conn.Close()
            WriteErrorLog(cSql, ex.Message)
            MessageBox.Show(ex.Message, "SQL Error", 0, MessageBoxIcon.Stop)
        End Try
        Return sqlErr
    End Function

    Function SqlExecuteReader(cSql As String) As String
        sqlErr = ""
        Try
            ConnectSQL()
            cmd = New SqlClient.SqlCommand(cSql, conn)
            dr = cmd.ExecuteReader
        Catch ex As Exception
            sqlErr = ex.Message
            If conn.State = ConnectionState.Open Then conn.Close()
            dr.Close()
            WriteErrorLog(cSql, ex.Message)
            MessageBox.Show(ex.Message, "SQL Error", 0, MessageBoxIcon.Stop)
        End Try
        Return sqlErr
    End Function

    'Function DataGridShow(GridName As DataGridView) As String ', cGridColumns As Integer) As String 'ใช้เช็ค Columns ของ DataReader จาก SQL

    '    'Dim _cultureTHInfo As New Globalization.CultureInfo("th-TH")
    '    'Dim dateThai As DateTime = Convert.ToDateTime(myDateTime, _cultureTHInfo)
    '    'Me.lblThai.Text = dateThai.ToString("dd MMM yyyy", _cultureTHInfo)

    '    sqlErr = ""
    '    Try
    '        GridName.Rows.Clear()
    '        cGridColumns = GridName.Columns.Count

    '        Dim FieldName(dr.FieldCount) As String
    '        'Dim RowData(rGridRow) As String

    '        'Get Field Name
    '        Dim f As Integer = 0 'For Field
    '        For f = 0 To dr.FieldCount - 1
    '            FieldName(f) = dr.GetName(f)
    '        Next


    '        'Show Grid Data ใช้ cGridColumns เพราะ จะแสดงเท่าที่ต้องการตามที่ทำไว้ โดยอาจจะ Select มามากว่า ที่ต้องการแสดง แต่จริง ๆ ครวจะเท่ากัน
    '        Dim c As Integer = 0 'For Column
    '        Do While dr.Read
    '            GridName.Rows.Add()
    '            For c = 0 To cGridColumns - 1

    '                GridFieldType = dr.GetFieldType(c).FullName
    '                'MessageBox.Show(GridFieldType)
    '                If GridFieldType = "System.TimeSpan" Then 'เงื่อนไของ TimeSpan ยังไม่เคยใช้ อาจจะผิดได้นะ - 24/08/2019
    '                    'GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dr(FieldName(c)).ToString, "HH:mm:ss")
    '                    GridName.Item(c, GridName.Rows.Count - 1).Value = dr(dr.GetName(c)).ToString
    '                ElseIf GridFieldType = "System.DateTime" Then
    '                    If GridName.Item(c, GridName.Rows.Count - 1).Style.NullValue = dr(FieldName(c)).ToString Then
    '                        GridName.Item(c, GridName.Rows.Count - 1).Value = dr(FieldName(c)).ToString
    '                    Else
    '                        ' EVE 03/10/2019
    '                        Dim ChkYear As Int16 = Date.Now.ToString("yyyy") 'เช็คปีของเครื่อง
    '                        Dim DateShow As String = Format(dr(FieldName(c)), "dd/MM/yyyy") ' ค่าที่แปลง
    '                        If ChkYear < 2500 Then ' ถ้าปีของเครื่องเป็น ค.ศ +543
    '                            DateShow = Mid(DateShow, 1, 6) & Mid(DateShow, 7, 4) + 543
    '                        Else
    '                            DateShow = Format(dr(FieldName(c)), "dd/MM/yyyy")
    '                        End If
    '                        GridName.Item(c, GridName.Rows.Count - 1).Value = DateShow
    '                        GridName.Columns.Item(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight '64 MiddleRight
    '                    End If
    '                    ' EVE 03/10/2019


    '                    '    'OLD 03/10/2019
    '                    '    Dim dateThai As DateTime
    '                    '    dateThai = Convert.ToDateTime(Format(dr(FieldName(c)), "dd/MM/yyyy")) ', _cultureTHInfo)
    '                    '    Dim dateThaiYear As Integer = dateThai.Year
    '                    '    If dateThaiYear < 2500 Then
    '                    '        dateThaiYear = dateThai.Year + 543
    '                    '    End If
    '                    '    dateThai = dateThai.Day & "/" & dateThai.Month & "/" & dateThaiYear
    '                    '    GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dateThai, "dd/MM/yyyy") 'dateThai.ToString("dd/MM/yyyy", _cultureTHInfo)
    '                    '    'GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dr(FieldName(c)), "dd/MM/yyyy")
    '                    '    GridName.Columns.Item(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight '64 MiddleRight
    '                    'End If
    '                    'OLD 03/10/2019

    '                ElseIf GridFieldType = "System.Double" Then
    '                    If GridName.Item(c, GridName.Rows.Count - 1).Style.NullValue = dr(FieldName(c)).ToString Then
    '                        GridName.Item(c, GridName.Rows.Count - 1).Value = dr(FieldName(c)).ToString
    '                    Else
    '                        GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dr(FieldName(c)), "N2")
    '                        GridName.Columns(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight '64 = MiddleRight
    '                        'GridName.Columns(c).DefaultCellStyle.Format = "N2"
    '                    End If
    '                ElseIf GridFieldType = "System.Int32" Then
    '                    If GridName.Item(c, GridName.Rows.Count - 1).Style.NullValue = dr(FieldName(c)).ToString Then
    '                        GridName.Item(c, GridName.Rows.Count - 1).Value = dr(FieldName(c)).ToString
    '                    Else
    '                        GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dr(FieldName(c)), "N0")
    '                        GridName.Columns(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight '64
    '                    End If
    '                Else
    '                    GridName.Item(c, GridName.Rows.Count - 1).Value = dr(FieldName(c)).ToString
    '                End If

    '            Next
    '        Loop

    '    Catch ex As Exception
    '        sqlErr = ex.Message
    '        If conn.State = ConnectionState.Open Then conn.Close()
    '        dr.Close()
    '        WriteErrorLog(cSql, ex.Message)
    '        MessageBox.Show(ex.Message, "DataGridShow Error", 0, MessageBoxIcon.Stop)
    '    End Try
    '    Return sqlErr

    'End Function

    'Function DepMainGridShow(GridName As DataGridView) As String
    '    sqlErr = ""
    '    Try
    '        GridName.Rows.Clear()
    '        cGridColumns = GridName.Columns.Count

    '        Dim FieldName(dr.FieldCount) As String

    '        'Get Field Name
    '        Dim f As Integer = 0 'For Field
    '        For f = 0 To dr.FieldCount - 1
    '            FieldName(f) = dr.GetName(f)
    '        Next

    '        'Show Grid Data ใช้ cGridColumns เพราะ จะแสดงเท่าที่ต้องการตามที่ทำไว้ โดยอาจจะ Select มามากว่า ที่ต้องการแสดง แต่จริง ๆ ครวจะเท่ากัน
    '        Dim c As Integer = 0 'For Column
    '        Do While dr.Read
    '            GridName.Rows.Add()
    '            For c = 0 To cGridColumns - 1

    '                If FieldName(c).ToString = "DepOpenDate" Or FieldName(c).ToString = "DepExpiryDate" Or FieldName(c).ToString = "DepEventDate" Then
    '                    GridFieldType = "System.DateTime"
    '                Else
    '                    GridFieldType = dr.GetFieldType(c).FullName
    '                End If

    '                'MessageBox.Show(GridFieldType)
    '                If GridFieldType = "System.TimeSpan" Then 'เงื่อนไของ TimeSpan ยังไม่เคยใช้ อาจจะผิดได้นะ - 24/08/2019
    '                    'GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dr(FieldName(c)).ToString, "HH:mm:ss")
    '                    GridName.Item(c, GridName.Rows.Count - 1).Value = dr(dr.GetName(c)).ToString
    '                ElseIf GridFieldType = "System.DateTime" Then
    '                    If GridName.Item(c, GridName.Rows.Count - 1).Style.NullValue = dr(FieldName(c)).ToString Then
    '                        GridName.Item(c, GridName.Rows.Count - 1).Value = dr(FieldName(c)).ToString
    '                    Else
    '                        If FieldName(c).ToString = "FirstIntDate" Or FieldName(c).ToString = "NextIntDate" Or FieldName(c).ToString = "LastIntDate" Then
    '                            ' EVE 03/10/2019
    '                            Dim ChkYear As Int16 = Date.Now.ToString("yyyy") 'เช็คปีของเครื่อง
    '                            Dim DateShow As String = Format(dr(FieldName(c)), "dd/MM/yyyy") ' ค่าที่แปลง
    '                            If ChkYear < 2500 Then ' ถ้าปีของเครื่องเป็น ค.ศ +543
    '                                DateShow = Mid(DateShow, 1, 6) & Mid(DateShow, 7, 4) + 543
    '                            Else
    '                                DateShow = Format(dr(FieldName(c)), "dd/MM/yyyy")
    '                            End If
    '                            GridName.Item(c, GridName.Rows.Count - 1).Value = DateShow
    '                            GridName.Columns.Item(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight '64 MiddleRight
    '                        Else
    '                            ' EVE 03/10/2019
    '                            Dim ChkYear As Int16 = Date.Now.ToString("yyyy") 'เช็คปีของเครื่อง
    '                            'Dim DateShow As String = Format(dr(FieldName(c)), "dd/MM/yyyy") ' ค่าที่แปลง
    '                            Dim DateString As String = dr(FieldName(c))
    '                            Dim DateStringDD As String = Mid(DateString, 7, 2)
    '                            Dim DateStringMM As String = Mid(DateString, 5, 2)
    '                            Dim DateStringYYYY As String = Mid(DateString, 1, 4)
    '                            Dim DateShow As String = DateStringDD & "/" & DateStringMM & "/" & DateStringYYYY
    '                            DateShow = Mid(DateShow, 1, 6) & Mid(DateShow, 7, 4) + 543
    '                            ''Dim DateShow As Date = DateShowString
    '                            ''If DateShow.Year < 1900 Then
    '                            ''    DateShow = Mid(DateShow, 1, 6) & Mid(DateShow, 7, 4) + 543
    '                            ''End If
    '                            'If ChkYear < 2500 Then ' ถ้าปีของเครื่องเป็น ค.ศ +543
    '                            '    DateShow = Mid(DateShow, 1, 6) & Mid(DateShow, 7, 4) + 543
    '                            'Else
    '                            '    'DateShow = Format(dr(FieldName(c)), "dd/MM/yyyy")
    '                            '    'DateShow = DateShow.ToShortDateString
    '                            '    'DateShow = Format(DateShow, "dd/MM/yyyy")
    '                            'End If
    '                            GridName.Item(c, GridName.Rows.Count - 1).Value = DateShow
    '                            GridName.Columns.Item(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight '64 MiddleRight
    '                        End If
    '                    End If
    '                    ' EVE 03/10/2019


    '                    '    'OLD 03/10/2019
    '                    '    Dim dateThai As DateTime
    '                    '    dateThai = Convert.ToDateTime(Format(dr(FieldName(c)), "dd/MM/yyyy")) ', _cultureTHInfo)
    '                    '    Dim dateThaiYear As Integer = dateThai.Year
    '                    '    If dateThaiYear < 2500 Then
    '                    '        dateThaiYear = dateThai.Year + 543
    '                    '    End If
    '                    '    dateThai = dateThai.Day & "/" & dateThai.Month & "/" & dateThaiYear
    '                    '    GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dateThai, "dd/MM/yyyy") 'dateThai.ToString("dd/MM/yyyy", _cultureTHInfo)
    '                    '    'GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dr(FieldName(c)), "dd/MM/yyyy")
    '                    '    GridName.Columns.Item(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight '64 MiddleRight
    '                    'End If
    '                    'OLD 03/10/2019

    '                ElseIf GridFieldType = "System.Double" Then
    '                    If GridName.Item(c, GridName.Rows.Count - 1).Style.NullValue = dr(FieldName(c)).ToString Then
    '                        GridName.Item(c, GridName.Rows.Count - 1).Value = dr(FieldName(c)).ToString
    '                    Else
    '                        If FieldName(c).ToString = "IntPerDay" Then
    '                            GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dr(FieldName(c)), "N8")
    '                            GridName.Columns(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight '64 = MiddleRight
    '                        Else
    '                            GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dr(FieldName(c)), "N2")
    '                            GridName.Columns(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight '64 = MiddleRight
    '                        End If
    '                        'GridName.Columns(c).DefaultCellStyle.Format = "N2"
    '                    End If
    '                ElseIf GridFieldType = "System.Int32" Then
    '                    If GridName.Item(c, GridName.Rows.Count - 1).Style.NullValue = dr(FieldName(c)).ToString Then
    '                        GridName.Item(c, GridName.Rows.Count - 1).Value = dr(FieldName(c)).ToString
    '                    Else
    '                        GridName.Item(c, GridName.Rows.Count - 1).Value = Format(dr(FieldName(c)), "N0")
    '                        GridName.Columns(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight '64
    '                    End If
    '                Else
    '                    GridName.Item(c, GridName.Rows.Count - 1).Value = dr(FieldName(c)).ToString
    '                End If

    '            Next
    '        Loop

    '    Catch ex As Exception
    '        sqlErr = ex.Message
    '        If conn.State = ConnectionState.Open Then conn.Close()
    '        dr.Close()
    '        WriteErrorLog(cSql, ex.Message)
    '        MessageBox.Show(ex.Message, "DataGridShow Error", 0, MessageBoxIcon.Stop)
    '    End Try
    '    Return sqlErr

    'End Function


    'ยัง งง อยู่ เช็คอีกทีก่อนใช้
    '24/08/2019 OK ใช้งานได้แล้ว
    'Function SqlExecuteDataSet(cSql As String, TableName As String) As String
    '    sqlErr = ""
    '    Try
    '        ConnectSQL()
    '        da = New SqlDataAdapter(cSql, conn)
    '        da.Fill(ds, TableName)
    '    Catch ex As Exception
    '        sqlErr = ex.Message
    '        If conn.State = ConnectionState.Open Then conn.Close()
    '        ds.Clear()
    '        WriteErrorLog(cSql, ex.Message)
    '        MessageBox.Show(ex.Message, "SQL Error", 0, MessageBoxIcon.Stop)
    '    End Try
    '    Return sqlErr

    'End Function

    'Function SqlExecuteDataSet2(cSql As String, TableName As String) As String
    '    sqlErr = ""
    '    Try
    '        ConnectSQL()
    '        da2 = New SqlDataAdapter(cSql, conn)
    '        da2.Fill(ds2, TableName)
    '    Catch ex As Exception
    '        sqlErr = ex.Message
    '        If conn.State = ConnectionState.Open Then conn.Close()
    '        ds2.Clear()
    '        WriteErrorLog(cSql, ex.Message)
    '        MessageBox.Show(ex.Message, "SQL Error", 0, MessageBoxIcon.Stop)
    '    End Try
    '    Return sqlErr

    'End Function



    'Function SqlExecuteDataTable(ByVal cSql As String, ByVal TableName As DataTable) As DataTable
    '    'dt = New DataTable
    '    Try
    '        ConnectSQL()
    '        da.SelectCommand = New SqlCommand(cSql, conn)
    '        da.Fill(TableName)
    '    Catch ex As Exception
    '        If conn.State = ConnectionState.Open Then conn.Close()
    '        WriteErrorLog(cSql, ex.Message)
    '        MsgBox(ex.Message)
    '    End Try

    '    Return dt
    'End Function

    Function SerialLength(ByVal txtLength As Integer) As String
        Select Case txtLength
            Case 1
                Return "000000000"
            Case 2
                Return "00000000"
            Case 3
                Return "0000000"
            Case 4
                Return "000000"
            Case 5
                Return "00000"
            Case 6
                Return "0000"
            Case 7
                Return "000"
            Case 8
                Return "00"
            Case 9
                Return "0"
            Case Else
                Return ""
        End Select

    End Function


    Function ChkNumericKey(AsciiKey As Integer) As Boolean
        'ต้นทาง
        'If ChkNumericKey(Asc(e.KeyChar)) = True Then
        '    e.Handled = True
        '    'MessageBox.Show("Please Input Data As Numeric.", "Input Error", 0, MessageBoxIcon.Exclamation)
        '    txtSelSerial.Clear()
        '    txtSelSerial.Focus()
        '    Exit Sub
        'End If

        Select Case AsciiKey
            Case 48 To 57 ' key โค๊ด ของตัวเลขจะอยู่ระหว่าง48-57 48คือเลข0 57คือเลข9ตามลำดับ
                Return False
            Case 8, 13 ' ปุ่ม Backspace = 8,ปุ่ม Enter = 13, ปุ่ม . = 46
                Return False
            Case Else
                'MessageBox.Show("Please Input Data As Numeric.", "Input Error", 0, MessageBoxIcon.Exclamation)
                Return True
        End Select


    End Function

    Sub GetTimeforSQL()
        sDD = Now.Day
        sMM = Now.Month
        sYYYY = Now.Year
        sHH = Now.TimeOfDay.Hours
        sMIN = Now.TimeOfDay.Minutes
        sSS = Now.TimeOfDay.Seconds
        sNN = 0
    End Sub

    Function GetNowDateforSQL(SQLDate As Date) As String
        sDD = Now.Day
        sMM = Now.Month
        sYYYY = Now.Year
        sHH = Now.TimeOfDay.Hours
        sMIN = Now.TimeOfDay.Minutes
        sSS = Now.TimeOfDay.Seconds
        sNN = 0
        Return "DATETIMEFROMPARTS(" & sYYYY & "," & sMM & "," & sDD & "," & sHH & "," & sMIN & "," & sSS & "," & sNN & ")"
    End Function

    Function CnvTHtoEN(CnvTHDate As Date) As String
        sDD = CnvTHDate.Day
        sMM = CnvTHDate.Month
        sYYYY = CnvTHDate.Year
        sHH = 0
        sMIN = 0
        sSS = 0
        sNN = 0
        If sYYYY > 2300 Then
            sYYYY = sYYYY - 543
        End If
        Return "DATETIMEFROMPARTS(" & sYYYY & "," & sMM & "," & sDD & "," & sHH & "," & sMIN & "," & sSS & "," & sNN & ")"
    End Function

    'Function นี้ยังไม่ถูกเรียกใช้งานที่ไหน
    Function SignatureName() As String
        'Dim sHHString As String
        'Dim sMinString As String
        'Dim sDateString As String
        sDD = Now.Day
        sMM = Now.Month
        sYYYY = Now.Year
        sHH = Format(Date.Now, "HHmm")
        'sMIN = Now.TimeOfDay.Minutes
        'sDateString = sYYYY & sMM & sDD
        'sHHString = sHH.ToString
        'sMinString = sHH.ToString
        SigName = sYYYY & sMM & sDD & "-" & sHH
        Return SigName
    End Function

    Function ChkDecimalKey(AsciiKey As Integer) As Boolean
        'ต้นทาง
        'If ChkDecimalKey(Asc(e.KeyChar)) = True Then
        '    e.Handled = True
        '    txtRefNo.Clear()
        '    txtRefNo.Focus()
        '    Exit Sub
        'End If

        Select Case AsciiKey
            Case 45, 48 To 57   ' key โค๊ด ของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 / 57 คือเลข 9 ตามลำดับ 45 คือเครื่องหมาย -
                Return False
            Case 8, 13, 44, 46  ' ปุ่ม Backspace = 8,ปุ่ม Enter = 13, ปุ่ม . = 46
                Return False
            Case Else
                'MessageBox.Show("Please Input Data As Numeric.", "Input Error", 0, MessageBoxIcon.Exclamation)
                Return True
        End Select

    End Function

    Function SQLpRefNo(SpRefTrans As String, SpRefBran As String, SpRefYear As String, SpRefPrefix As String) As Integer
        cSql = "select * from pReferenceNO
   where pRefTrans ='" & SpRefTrans & "' and pRefBran = '" & SpRefBran & "' and pRefYear = '" & SpRefYear & "' and pRefPrefix = '" & SpRefPrefix & "'"

        If SqlExecuteReader(cSql) <> "" Then
            Return -1
            Exit Function
        End If

        If dr.Read Then
            SpRefYear = dr("pRefYear")
            SpRefSeq = dr("pRefSeq")
            dr.Close()
            conn.Close()
        Else
            SpRefSeq = 0
            GetTimeforSQL()
            cSql = "insert into pReferenceNO
                  (pRefTrans, pRefBran, pRefYear, pRefPrefix, pRefSeq, LastUpdate, UserCode)
            values('" & SpRefTrans & "','" & SpRefBran & "','" & SpRefYear & "','" & SpRefPrefix & "','" & SpRefSeq & "'," & cSQLDate & ",'" & uLoginID & "')"
            If SqlExecuteNonQuery(cSql) <> "" Then
                Return -1
                Exit Function
            End If
            'MessageBox.Show("Not Found Reference")
            dr.Close()
            conn.Close()
            Return SpRefSeq
            Exit Function
        End If

        Return SpRefSeq

    End Function

    Sub SqlUpdatepRefNO()
        GetTimeforSQL()
        cSql = "update pReferenceNO set pRefSeq = " & Val(SpRefSeq) & ", LastUpdate = " & cSQLDate & ", UserCode = '" & uLoginID & "'
                where pRefTrans = '" & SpRefTrans & "' and pRefBran = '" & SpRefBran & "' and pRefPrefix = '" & SpRefPrefix & "' and pRefYear = '" & SpRefYear & "'"
        If SqlExecuteNonQuery(cSql) <> "" Then
            Exit Sub
        End If
        SpRefSeq = 0
    End Sub

    'คำนวณ Duration ลงตัวแปร  Return cDuration
    Public cDateStart As Date
    Public cDateEnd As Date
    Function CalDuration(cDateStart As Date, cDateEnd As Date) As Integer
        cDateStart = cDateStart.ToShortDateString
        cDateEnd = cDateEnd.ToShortDateString
        cDuration = DateDiff(DateInterval.Day, cDateStart, cDateEnd)
        cDuration = (Math.Abs(cDuration))
        Return cDuration
    End Function

    Function CalDuration1st(cDateStart As Date, cDateEnd As Date) As Integer
        cDateStart = cDateStart.ToShortDateString
        cDateEnd = cDateEnd.ToShortDateString
        cDuration = DateDiff(DateInterval.Day, cDateStart, cDateEnd) + 1
        cDuration = (Math.Abs(cDuration))
        Return cDuration
    End Function

    Function TotalInt(cDepAmount As Double, cDuration As Integer, cRateApprove As Double) As Double
        cTotalIntCal = cDepAmount * cRateApprove * cDuration / 36500
        Return Math.Round(cTotalIntCal, 2)
    End Function

    'Get Tax Rate
    Function GetTaxRate(cDepCustCif As String) As Double
        cSql = "select * from View_DepCustTaxRate  where Cust_Code = '" & cDepCustCif & "'"
        If SqlExecuteReader(cSql) <> "" Then
            Return cTaxRate = 0.00
            Exit Function
        End If

        If dr.Read Then
            If IsDBNull(dr("TaxRate")) = True Then
                cTaxRate = 0.00
            Else
                cTaxRate = dr("TaxRate")
            End If
        End If
        dr.Close()
        conn.Close()
        Return cTaxRate
    End Function

    Function CalTax(cTotalInt As Double, cTaxRate As Double) As Double
        cTaxAmount = cTotalInt * cTaxRate / 100
        cTaxAmount = Math.Round(cTaxAmount, 2)
        Return cTaxAmount
    End Function

    'หาวันสุดท้ายของเดือน ตาม MyDate ที่ส่งมา
    Public DayInMonth As Integer
    Function DateEndMonth(MyDate As Date) As Integer
        DayInMonth = Date.DaysInMonth(MyDate.Year, MyDate.Month)
        Return DayInMonth
    End Function

    Public Function ConnectReport(ByVal rpt1 As ReportDocument) As ReportDocument
        '-----แก้ไขการกรอกรหัสผ่านทุกครั้ง-----
        Dim tblLogon As CrystalDecisions.CrystalReports.Engine.Table
        Dim rptLogon As CrystalDecisions.Shared.TableLogOnInfo
        For Each tblLogon In rpt1.Database.Tables
            rptLogon = tblLogon.LogOnInfo
            With rptLogon.ConnectionInfo
                .ServerName = cServer
                .UserID = cDBUser
                .Password = cDBPass
                .DatabaseName = cDBName
            End With
            tblLogon.ApplyLogOnInfo(rptLogon)
        Next tblLogon
        '--------------------------------------------
        Return rpt1
    End Function

    'for Check DueDate ที่ตรงกับเสาร์อาทิตย์ และ วันหยดุ
    Public cChkDate As Date
    Public cNewDue As Date
    Public cHoliday As Date
    Public cNewChk As String = ""

    Function ChkDateHoliday(cChkDate As Date) As String
        sDD = cChkDate.Day
        sMM = cChkDate.Month
        sYYYY = cChkDate.Year
        sHH = 0
        sMIN = 0
        sSS = 0
        sNN = 0
        If sYYYY > 2300 Then
            sYYYY = sYYYY - 543
        End If
        Return sYYYY & "-" & sMM & "-" & sDD & " " & sHH & ":" & sMIN & ":" & sSS & ":" & sNN
    End Function

    Public Function ChkHoliday(cChkDate As Date) As Date
        cNewChk = ""
        cNewDue = cChkDate
        ConnectSQL()
        cSql = "select * from mHoliday where Hol_Date = '" & ChkDateHoliday(cNewDue) & "'"
        cmd = New SqlClient.SqlCommand(cSql, conn)
        dr = cmd.ExecuteReader
        If dr.Read Then
            cHoliday = dr("Hol_Date")
        End If
        dr.Close()
        conn.Close()
        Do Until cNewChk = "END"

            If cNewDue.ToShortDateString = cHoliday Then
                cNewDue = cNewDue.AddDays(1)
                cNewChk = ""
            Else
                cNewChk = "END"
            End If

            If cNewDue.DayOfWeek = 6 Then
                cNewDue = cNewDue.AddDays(2)
                cNewChk = ""
            Else
                cNewChk = "END"
            End If

            If cNewDue.DayOfWeek = 0 Then
                cNewDue = cNewDue.AddDays(1)
                cNewChk = ""
            Else
                cNewChk = "END"
            End If
            ConnectSQL()
            cSql = "select * from mHoliday where Hol_Date = '" & ChkDateHoliday(cNewDue) & "'"
            cmd = New SqlClient.SqlCommand(cSql, conn)
            dr = cmd.ExecuteReader
            If dr.Read Then
                cHoliday = dr("Hol_Date")
                cNewChk = ""
            Else
                cNewChk = "END"
            End If
            dr.Close()
            conn.Close()
        Loop

        Return cNewDue.ToShortDateString
    End Function

    Public Function ChkHoliday_Back(as_date As Date) As Date
        Dim NextDate As Date
        Dim Holiday As Boolean
        Dim iDay As Integer

        'as_date ='dd/mm/yyyy'
        iDay = 0 : Holiday = True
        NextDate = as_date
        Do While Holiday = True
            If iDay > 0 Then
                NextDate = NextDate.AddDays(-1)
            End If
            If Weekday(NextDate) = vbSaturday Or Weekday(NextDate) = vbSunday Then
                Holiday = True
            Else
                ConnectSQL()
                cSql = "select * from mHoliday where Hol_Date = '" & ChkDateHoliday(NextDate) & "'"
                cmd = New SqlClient.SqlCommand(cSql, conn)
                dr = cmd.ExecuteReader
                If dr.Read Then
                    Holiday = True
                Else
                    Holiday = False
                End If
                dr.Close()
                conn.Close()
            End If
            iDay = iDay + 1
        Loop
        Return NextDate
    End Function

    'for pDepositTax
    Public sTaxYear As String = ""
    Public sTaxDate As Date
    Public sTaxDepNo As String = ""
    Public sTaxDepACCNo As String = ""
    Public sTaxInterestAmt As Double
    Public sTaxTaxAmt As Double
    Public sTaxCIF1 As String = ""
    Public sTaxCIF2 As String = ""
    Public sTaxCustID1 As String = ""
    Public sTaxCustID2 As String = ""
    Public sTaxACCName As String = ""
    Public sTaxACType As String = ""

    Public cTaxACType As String = ""
    Public cTaxDate As Date
    Public cTaxDepNo As String = ""
    Public cTaxDepACCNo As String = ""
    Public cTaxInterestAmt As Double
    Public cTaxTaxAmt As Double
    Public TaxTable As String = ""

    Public Sub AddTaxTable(TaxTable As String)
        sTaxDate = cTaxDate
        sTaxYear = sTaxDate.Year.ToString
        sTaxDepNo = cTaxDepNo
        sTaxDepACCNo = cTaxDepACCNo
        sTaxInterestAmt = cTaxInterestAmt
        sTaxTaxAmt = cTaxTaxAmt

        cSql = "select ACNumber,ACCustCIF,ACCustIDCard,ACCustCIF01,ACCustIDCard01,ACName,ACType from pDepAccount where ACNumber = '" & sTaxDepACCNo & "'"
        If SqlExecuteReader(cSql) <> "" Then
            Exit Sub
        End If
        If dr.Read = True Then
            sTaxCIF1 = dr("ACCustCIF").ToString
            sTaxCIF2 = dr("ACCustCIF01").ToString
            sTaxACCName = dr("ACName").ToString
            sTaxCustID1 = dr("ACCustIDCard").ToString
            sTaxCustID2 = dr("ACCustIDCard01").ToString
            sTaxACType = dr("ACType").ToString
        End If
        dr.Close()
        conn.Close()

        If sTaxACType = "A" And sTaxCustID2 <> "" Then
            Dim cTaxInterestAmtTemp As Double = sTaxInterestAmt
            Dim cTaxTaxAmtTemp As Double = sTaxTaxAmt
            sTaxInterestAmt = Math.Round(sTaxInterestAmt / 2, 2)
            sTaxTaxAmt = Math.Round(sTaxTaxAmt / 2, 2)
        End If

        cSql = "insert into " & TaxTable & " (TaxYear,TaxDate,TaxDepNo,TaxDepACCNo,TaxInterestAmt,TaxTaxAmt,TaxCIF1,TaxCIF2,TaxCustID1,TaxCustID2,TaxACCName,TaxStatus,TaxACType) " &
          "values('" & sTaxYear & "'," & CnvTHtoEN(sTaxDate) & ",'" & sTaxDepNo & "','" & sTaxDepACCNo & "','" & sTaxInterestAmt &
                  "','" & sTaxTaxAmt & "','" & sTaxCIF1 & "','" & sTaxCIF2 & "','" & sTaxCustID1 & "','" & sTaxCustID2 & "','" & sTaxACCName & "','','" & sTaxACType & "')"
        If SqlExecuteReader(cSql) <> "" Then
            Exit Sub
        End If
        dr.Close()
        conn.Close()

        If sTaxACType = "A" And sTaxCustID2 <> "" Then
            Dim cTaxCIF1Temp As String = sTaxCIF1
            Dim cTaxCustID1Temp As String = sTaxCustID1
            sTaxCIF1 = sTaxCIF2
            sTaxCIF2 = cTaxCIF1Temp
            sTaxCustID1 = sTaxCustID2
            sTaxCustID2 = cTaxCustID1Temp
            sTaxInterestAmt = cTaxInterestAmt - sTaxInterestAmt
            sTaxTaxAmt = cTaxTaxAmt - sTaxTaxAmt
            cSql = "insert into " & TaxTable & " (TaxYear,TaxDate,TaxDepNo,TaxDepACCNo,TaxInterestAmt,TaxTaxAmt,TaxCIF1,TaxCIF2,TaxCustID1,TaxCustID2,TaxACCName,TaxStatus,TaxACType) " &
              "values('" & sTaxYear & "'," & CnvTHtoEN(sTaxDate) & ",'" & sTaxDepNo & "','" & sTaxDepACCNo & "','" & sTaxInterestAmt &
                      "','" & sTaxTaxAmt & "','" & sTaxCIF1 & "','" & sTaxCIF2 & "','" & sTaxCustID1 & "','" & sTaxCustID2 & "','" & sTaxACCName & "','','" & sTaxACType & "')"
            If SqlExecuteReader(cSql) <> "" Then
                Exit Sub
            End If
        End If
        dr.Close()
        conn.Close()

    End Sub

    Sub ChkINTEFFDate()
        cSql = "select * from mDepProduct where mDepStatus = 'W' 
                and Year(mDepEFFDate) = " & Now.Year & " and Month(mDepEFFDate) = " & Now.Month & " and Day(mDepEFFDate) = " & Now.Day
        If SqlExecuteReader(cSql) <> "" Then
            Exit Sub
        End If
        If dr.Read = True Then
            MessageBox.Show("Today have Interest Rate Change." & vbCrLf & "Please update Interest Rate.", "Update Interest Rate", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            dr.Close()
            conn.Close()
            tChangRate = "ChangRate"
        End If
    End Sub

    '### 22/05/2020 - เพิ่มเก็บ Log pDepSerialNo to pDepSerialNoLog
    Public zSerialNo As String
    Function Log_pDepSerialNo(zSerialNo As String)
        cSql = "insert into pDepSerialNoLog select * from pDepserialNo where SerialNo = '" & zSerialNo & "'"
        If SqlExecuteNonQuery(cSql) <> "" Then
            Return zSerialNo
            Exit Function
        End If
        dr.Close()
        conn.Close()
        Return zSerialNo
    End Function



    'ยังใช้งานไม่ได้นะ
    'Function FShowData(cSql As String, GridName As DataGridView) As String
    '    sqlErr = ""
    '    'cSql = "select * from View_CustDepAMO"
    '    'cSql = "SELECT cust.Cust_Code as CustomerCode, cust.Cust_Name + ' ' + cust.Cust_LastName as CustomerName, 
    '    '        dep.DepACNo as DepAcctNo, cust.Cust_RegistID as RegisterID
    '    '        FROM mCustomer as CUST left outer join pDepositMain as DEP on cust.Cust_Code = dep.DepCustCIF"
    '    ''cTableName = "CustDep"
    '    If SqlExecuteReader(cSql) <> "" Then
    '        Exit Function
    '    End If

    '    If DataGridShow(GridName) <> "" Then
    '        Exit Function
    '    End If

    '    'DataGridView1.DataSource = ds.Tables.(SqlExecuteDataSet(cSql))
    '    'Dim column1 As DataGridViewColumn = DataGridView1.Columns(3)
    '    'column1.Width = 150
    '    dr.Close()
    '    conn.Close()
    '    Return sqlErr
    'End Function
    Public Function GetYear(asYear As Integer) As String
        Dim cYear As String = asYear
        If Int(Format(Date.Now, "yyyy")) > 2500 Then
            cYear = asYear + 543
        End If
        Return cYear
    End Function

    Public Function ConvertBuddhistToGregorian(dateStr As String) As Date
        Dim parts() As String = dateStr.Split("/"c)
        Return New Date(CInt(parts(2)) - 543, CInt(parts(1)), CInt(parts(0)))
    End Function

    Public Function ConvertToGregorian(dateStr As String) As Date
        dateStr = dateStr.Trim()

        Dim year As Integer
        Dim month As Integer
        Dim day As Integer

        ' --- รูปแบบ yyyy-MM-dd หรือ yyyy/MM/dd ---
        If dateStr.Contains("-") OrElse dateStr.Contains("/") Then
            Dim sep As Char = If(dateStr.Contains("-"c), "-"c, "/"c)
            Dim parts() As String = dateStr.Split(sep)

            ' ถ้าชิ้นแรกเป็นปี 4 หลัก → yyyy-MM-dd
            If parts(0).Length = 4 Then
                year = CInt(parts(0))
                month = CInt(parts(1))
                day = CInt(parts(2))

                ' ถ้าชิ้นสุดท้ายเป็นปี 4 หลัก → dd/MM/yyyy
            ElseIf parts(2).Length = 4 Then
                day = CInt(parts(0))
                month = CInt(parts(1))
                year = CInt(parts(2))
            Else
                Throw New Exception("รูปแบบวันที่ไม่ถูกต้อง: " & dateStr)
            End If


            'Dim parts() As String

            'If dateStr.Contains("-") Then
            '    parts = dateStr.Split("-"c)
            'Else
            '    parts = dateStr.Split("/"c)
            'End If

            'year = CInt(parts(0))
            'month = CInt(parts(1))
            'day = CInt(parts(2))

        ElseIf dateStr.Length = 8 AndAlso IsNumeric(dateStr) Then
            ' --- รูปแบบ yyyyMMdd ---
            year = CInt(dateStr.Substring(0, 4))
            month = CInt(dateStr.Substring(4, 2))
            day = CInt(dateStr.Substring(6, 2))

        Else
            Throw New Exception("รูปแบบวันที่ไม่ถูกต้อง: " & dateStr)
        End If

        ' --- ตรวจว่าปีเป็นพ.ศ. ---
        If year > 2400 Then
            year -= 543
        End If

        Return New Date(year, month, day)
    End Function
    Public Sub SetLabelFont(ByVal ctrl As Control)
        ' ถ้าคอนโทรลเป็น Label
        If TypeOf ctrl Is Label Then
            ctrl.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        End If

        ' ถ้าคอนโทรลเป็น Container (Panel, GroupBox, TabPage ฯลฯ) ให้ค้นหาคอนโทรลภายใน
        If ctrl.HasChildren Then
            For Each childCtrl As Control In ctrl.Controls
                SetLabelFont(childCtrl) ' เรียกฟังก์ชัน Recursive สำหรับคอนโทรลใน Container
            Next
        End If
    End Sub
    Public Sub SetLabelFont2(ByVal ctrl As Control, ByVal scale As Single)
        If TypeOf ctrl Is Label Then
            Dim baseFontSize As Single = 14
            Dim newFontSize As Single = Math.Max(baseFontSize * scale, 8) ' minimum 8 pt
            ctrl.Font = New Font(pfTH.Families(0), newFontSize, FontStyle.Bold)
        End If

        If ctrl.HasChildren Then
            For Each childCtrl As Control In ctrl.Controls
                SetLabelFont2(childCtrl, scale)
            Next
        End If
    End Sub

    Public Sub ForceDataGridViewFont(dgv As DataGridView, f As Font)

        '=== บังคับฟอนต์ให้ Column Header ===
        dgv.ColumnHeadersDefaultCellStyle.Font = f

        '=== บังคับฟอนต์ให้ Row Header ===
        dgv.RowHeadersDefaultCellStyle.Font = f

        '=== บังคับฟอนต์ให้ทุกคอลัมน์ (สำคัญมากถ้า AutoGenerateColumns) ===
        For Each col As DataGridViewColumn In dgv.Columns
            col.DefaultCellStyle.Font = f
            col.HeaderCell.Style.Font = f
        Next

        '=== บังคับฟอนต์ให้ทุกแถวที่ถูกสร้างแล้ว ===
        For Each row As DataGridViewRow In dgv.Rows
            row.DefaultCellStyle.Font = f

            '— บังคับฟอนต์เซลล์ภายในแถว (Row Detail)
            For Each cell As DataGridViewCell In row.Cells
                cell.Style.Font = f
            Next
        Next

        '=== บังคับฟอนต์ให้ Row Template (แถวใหม่ที่จะถูกเพิ่มใน grid) ===
        dgv.RowTemplate.DefaultCellStyle.Font = f
        'dgv.Dock = DockStyle.Fill
        'dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Public Function EndOfMonth(ByVal xDate As Date) As Date
        Return New Date(xDate.Year, xDate.Month,
                    Date.DaysInMonth(xDate.Year, xDate.Month))
    End Function

    Public Function EndOfMonthThai(ByVal xDate As Date) As String
        Dim lastDate As Date = New Date(xDate.Year, xDate.Month,
                                    Date.DaysInMonth(xDate.Year, xDate.Month))

        Dim thaiMonths() As String = {
        "", "มกราคม", "กุมภาพันธ์", "มีนาคม", "เมษายน", "พฤษภาคม", "มิถุนายน",
        "กรกฎาคม", "สิงหาคม", "กันยายน", "ตุลาคม", "พฤศจิกายน", "ธันวาคม"
    }

        Return lastDate.Day & " " & thaiMonths(lastDate.Month) & " " & lastDate.Year
    End Function
    Public Function GetEndOfMonth(ByVal xDate As String) As String
        If String.IsNullOrWhiteSpace(xDate) Then Return ""

        Dim dt As Date

        ' ถ้าเป็นรูปแบบ 20250201 (8 หลัก)
        If xDate.Length = 8 AndAlso Not xDate.Contains("-") Then
            Dim y As Integer = CInt(xDate.Substring(0, 4))
            Dim m As Integer = CInt(xDate.Substring(4, 2))
            Dim d As Integer = CInt(xDate.Substring(6, 2))
            dt = New Date(y, m, d)

            ' ถ้าเป็นรูปแบบ 2025-02-01 หรืออ่านวันที่ปกติได้
        Else
            dt = Date.Parse(xDate)
        End If

        ' หาวันสิ้นเดือน
        Dim lastDay As Integer = Date.DaysInMonth(dt.Year, dt.Month)
        Dim lastDate As Date = New Date(dt.Year, dt.Month, lastDay)

        ' คืนค่าเป็น yyyy-MM-dd
        Return lastDate.ToString("yyyy-MM-dd")
    End Function

    Public Function GetEndOfMonthThai(ByVal xDate As String) As String
        If String.IsNullOrWhiteSpace(xDate) Then Return ""

        Dim dt As Date

        ' กรณีรูปแบบ 20250201
        If xDate.Length = 8 AndAlso Not xDate.Contains("-") Then
            Dim y As Integer = CInt(xDate.Substring(0, 4))
            Dim m As Integer = CInt(xDate.Substring(4, 2))
            Dim d As Integer = CInt(xDate.Substring(6, 2))
            dt = New Date(y, m, d)
        Else
            ' รูปแบบ 2025-02-01 หรือฟอร์แมตอื่นที่ Parse ได้
            dt = Date.Parse(xDate)
        End If

        ' หาวันสิ้นเดือน
        Dim lastDay As Integer = Date.DaysInMonth(dt.Year, dt.Month)
        Dim lastDate As Date = New Date(dt.Year, dt.Month, lastDay)

        ' ชื่อเดือนภาษาไทย
        Dim thaiMonths() As String = {
        "", "มกราคม", "กุมภาพันธ์", "มีนาคม", "เมษายน", "พฤษภาคม", "มิถุนายน",
        "กรกฎาคม", "สิงหาคม", "กันยายน", "ตุลาคม", "พฤศจิกายน", "ธันวาคม"
    }
        Dim thaiYear As Integer
        If lastDate.Year < 2500 Then
            thaiYear = lastDate.Year + 543
        Else
            thaiYear = lastDate.Year
        End If

        Return $"{lastDate.Day} {thaiMonths(lastDate.Month)} {thaiYear}"

        'Return lastDate.Day & " " & thaiMonths(lastDate.Month) & " " & lastDate.Year + 543
    End Function
    Public Function GetEndOfMonthThaiAuto(ByVal xDate As String) As String
        If String.IsNullOrWhiteSpace(xDate) Then Return ""

        Dim dt As Date

        ' ตรวจสอบรูปแบบ 20250201
        If xDate.Length = 8 AndAlso Not xDate.Contains("-") Then
            Dim y As Integer = CInt(xDate.Substring(0, 4))
            Dim m As Integer = CInt(xDate.Substring(4, 2))
            Dim d As Integer = CInt(xDate.Substring(6, 2))
            dt = New Date(y, m, d)
        Else
            ' ฟอร์แมตอื่น เช่น 2025-02-01 หรือ 2565-02-01
            dt = Date.Parse(xDate)
        End If

        ' หาวันสิ้นเดือน
        Dim lastDay As Integer = Date.DaysInMonth(dt.Year, dt.Month)
        Dim lastDate As Date = New Date(dt.Year, dt.Month, lastDay)

        ' ชื่อเดือนภาษาไทย
        Dim thaiMonths() As String = {
        "", "มกราคม", "กุมภาพันธ์", "มีนาคม", "เมษายน", "พฤษภาคม", "มิถุนายน",
        "กรกฎาคม", "สิงหาคม", "กันยายน", "ตุลาคม", "พฤศจิกายน", "ธันวาคม"
    }

        ' แปลงปีเป็น พ.ศ. อัตโนมัติ
        Dim thaiYear As Integer
        If lastDate.Year < 2500 Then
            thaiYear = lastDate.Year + 543
        Else
            thaiYear = lastDate.Year
        End If

        Return $"{lastDate.Day} {thaiMonths(lastDate.Month)} {thaiYear}"
    End Function
    Public Function GetDateThaiAuto(ByVal xDate As String,
                                Optional ByVal useEndOfMonth As Boolean = True) As String
        If String.IsNullOrWhiteSpace(xDate) Then Return ""

        Dim dt As Date

        ' รองรับรูปแบบ 20250201
        If xDate.Length = 8 AndAlso Not xDate.Contains("-") Then
            Dim y As Integer = CInt(xDate.Substring(0, 4))
            Dim m As Integer = CInt(xDate.Substring(4, 2))
            Dim d As Integer = CInt(xDate.Substring(6, 2))
            dt = New Date(y, m, d)
        Else
            ' ฟอร์แมตอื่น เช่น 2025-02-01 หรือ 2565-02-01
            dt = Date.Parse(xDate)
        End If

        ' เลือกว่าจะใช้วันสิ้นเดือนหรือไม่
        If useEndOfMonth Then
            Dim lastDay As Integer = Date.DaysInMonth(dt.Year, dt.Month)
            dt = New Date(dt.Year, dt.Month, lastDay)
        End If

        ' ชื่อเดือนภาษาไทย
        Dim thaiMonths() As String = {
        "", "มกราคม", "กุมภาพันธ์", "มีนาคม", "เมษายน", "พฤษภาคม", "มิถุนายน",
        "กรกฎาคม", "สิงหาคม", "กันยายน", "ตุลาคม", "พฤศจิกายน", "ธันวาคม"
    }

        ' แปลงปีเป็น พ.ศ. อัตโนมัติ
        Dim thaiYear As Integer
        If dt.Year < 2500 Then
            thaiYear = dt.Year + 543
        Else
            thaiYear = dt.Year
        End If

        Return $"{dt.Day} {thaiMonths(dt.Month)} {thaiYear}"
    End Function

    Public Function FormatThaiFullDate(ByVal xDate As String) As String
        ' กรณีค่าว่าง
        If String.IsNullOrWhiteSpace(xDate) Then
            Return ""
        End If

        Dim displayDate As String = ""
        Dim monthName As String = ""

        ' ตรวจสอบความยาว Input
        If xDate.Length = 10 Then
            displayDate = SplitStringTH(xDate)
        Else
            If Val(Mid(xDate, 1, 4)) < 2500 Then
                displayDate = ShowDateTH(xDate)
            Else
                displayDate = ShowDate(xDate)
            End If
        End If

        ' ป้องกัน error หาก displayDate ความยาวไม่พอ
        If displayDate.Length < 10 Then
            Return displayDate
        End If

        ' แยกค่าจากตำแหน่ง
        Dim dd As String = displayDate.Substring(0, 2)
        Dim mm As String = displayDate.Substring(3, 2)
        Dim yyyy As String = displayDate.Substring(6, 4)

        ' ชื่อเดือนภาษาไทย
        Select Case mm
            Case "01" : monthName = "มกราคม"
            Case "02" : monthName = "กุมภาพันธ์"
            Case "03" : monthName = "มีนาคม"
            Case "04" : monthName = "เมษายน"
            Case "05" : monthName = "พฤษภาคม"
            Case "06" : monthName = "มิถุนายน"
            Case "07" : monthName = "กรกฎาคม"
            Case "08" : monthName = "สิงหาคม"
            Case "09" : monthName = "กันยายน"
            Case "10" : monthName = "ตุลาคม"
            Case "11" : monthName = "พฤศจิกายน"
            Case "12" : monthName = "ธันวาคม"
        End Select

        ' ประกอบข้อมูลกลับ
        Return $"{dd} {monthName} {yyyy}"
    End Function

    Public Function GetThaiYear(xDate As String) As String
        If String.IsNullOrWhiteSpace(xDate) Then Return ""

        Dim dt As Date

        ' รองรับรูปแบบ yyyyMMdd
        If xDate.Length = 8 AndAlso Not xDate.Contains("-") Then
            dt = New Date(
            CInt(xDate.Substring(0, 4)),
            CInt(xDate.Substring(4, 2)),
            CInt(xDate.Substring(6, 2))
        )
        Else
            dt = Date.Parse(xDate)
        End If

        Return (dt.Year + 543).ToString()
    End Function

    Public Function GetCollateral(ByVal ConID As String) As DataTable
        Dim dt As New DataTable
        Dim cSql As String

        cSql = "SELECT " &
           "CASE a.CollType WHEN 'C' THEN N'ห้องชุด' WHEN 'L' THEN N'ที่ดิน' END AS category, " &
           "a.CollNo, a.CollBalance, " &
           "CASE c.CollLevel WHEN '1' THEN N'หลักประกันหลัก' WHEN '2' THEN N'หลักประกันรอง' ELSE '' END AS type, " &
           "CASE JurisType WHEN 'M' THEN N'จำนอง' WHEN 'S' THEN N'จำนองเพิ่ม' END AS JType " &
           "FROM View_AppCollateral a " &
           "INNER JOIN pAppCollateral c ON a.AppID = c.AppID AND a.CollNo = c.CollNo " &
           "LEFT JOIN pAppJuPending p ON a.ConID = p.ConID AND a.CollNo = p.CollNo " &
           "WHERE a.ConID = '" & ConID & "' " &
           "ORDER BY a.CollNo"

        ' ใช้ parameter เพื่อป้องกัน SQL Injection
        dt = modCommon.GetExecuteDataTable1(cSql)

        Return dt
    End Function
    Public Function LoadCompanyAddress(ByVal ComId As String,
                                      ByRef AddrCompany As String,
                                      ByRef AuthName As String) As DataTable

        Dim cSql As String
        Dim dt As DataTable

        cSql = "SELECT CASE " &
               "WHEN AddrProvince = 'กรุงเทพมหานคร' THEN " &
               "CompNo + ' ' + CompRoad + ' แขวง' + AddrTambon + ' เขต' + AddrAumper + ' ' + AddrProvince + ' ' + AddrPostCode " &
               "ELSE " &
               "CompNo + ' ' + CompRoad + ' ตำบล' + AddrTambon + ' อำเภอ' + AddrAumper + ' จังหวัด' + AddrProvince + ' ' + AddrPostCode " &
               "END AS Addr, AuthName " &
               "FROM View_Company " 'WHERE CompID='" & Trim(ComId) & "'"

        dt = modCommon.GetExecuteDataTable1(cSql)

        AddrCompany = ""
        AuthName = ""

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            AddrCompany = chkDBNull(dt.Rows(0)("Addr"))
            AuthName = chkDBNull(dt.Rows(0)("AuthName"))
        End If

        Return dt
    End Function

    Public Function FormatDateToDMY(ByVal yyyymmdd As String) As String
        If yyyymmdd = "" Then Return ""

        Dim d As Date = Date.ParseExact(yyyymmdd, "yyyyMMdd", Nothing)
        Return d.ToString("dd/MM/yyyy")
    End Function


End Module
