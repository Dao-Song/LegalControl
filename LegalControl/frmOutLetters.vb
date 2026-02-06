Imports System.IO
Imports Syncfusion.DocIO.DLS
Imports System.Text.RegularExpressions
Imports System.Globalization


'Imports Syncfusion.DocIO.WinForms
Public Class frmOutLetter


    Dim Docpath As String
    'Dim Docp As String = Application.StartupPath & "/Documents"
    'Dim PathDoc As String = Application.StartupPath & "/Template"
    Public ConID As String = ""
    Public ConCIFNo As String = ""
    Public Letstat As String = ""
    Public SubStatus As String = ""
    Dim Docp As String = cPathDoc & "\Legal\Documents"
    Dim PathDoc As String = cPathDoc & "\Legal\Template"
    Public custid As String = ""
    Dim fieldNames As String()
    Dim fieldValues As String()
    Dim GetfileName As String
    Public personal1 As String
    Dim personal2 As String = ""
    Dim personal3 As String = ""
    Dim letAddAt As String = ""
    Dim LetterNo As String = ""
    Dim CollType As String = ""
    Dim dt3 As New DataTable
    Dim dtG As New DataTable
    Dim dtTable As DataTable = New DataTable("TableName")
    Dim mindate As String = ""
    Dim maxdate As String = ""
    Public ConType As String = ""
    Dim dtTableJ As New DataTable
    Public monthBF As String = ""
    Public monthPay As String = ""
    Public PayAmtText As String = ""
    Public PDatePay As String = ""
    Public AName As String = ""
    Dim GetStatus As String = ""
    Dim GetLetRpt As Integer = 0
    Dim BorrowName As String = ""
    Dim DateReceive As String = ""
    Private isHandlingDateEvent As Boolean = False
    Private isLoadingData As Boolean = False
    Private lastHandledMonth As String = ""
    Dim GetcoBorrower As List(Of String)
    Dim GetMortgagoInfo As List(Of String)
    Dim GetGuarantorInfo As List(Of String)
    Dim Getmortgagor As String = ""
    Dim GetBor_Mor As String = ""
    Dim GetOldBorrowName As String = ""
    Dim GetGuarantor As String = ""
    Dim GetPRFlag As String
    Public AppID As String = ""

    Private Sub LoadFont()
        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.btnDebt.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnContract.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExit.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        For Each ctrl As Control In Me.Controls
            SetLabelFontout(ctrl)
        Next

    End Sub
    Public Sub SetLabelFontout(ByVal ctrl As Control)
        ' ถ้าคอนโทรลเป็น Label
        If TypeOf ctrl Is Label Then
            ctrl.Font = New Font(pfTH.Families(0), 13, FontStyle.Bold)
        End If

        ' ถ้าคอนโทรลเป็น Container (Panel, GroupBox, TabPage ฯลฯ) ให้ค้นหาคอนโทรลภายใน
        If ctrl.HasChildren Then
            For Each childCtrl As Control In ctrl.Controls
                SetLabelFont(childCtrl) ' เรียกฟังก์ชัน Recursive สำหรับคอนโทรลใน Container
            Next
        End If
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim frm As New FrmLetterOut
        OpenChildForms(frm)
        Close()
    End Sub
    Private Sub frmOutLetter_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitForm()
        InitCombo()
        LoadCompanyAuthName()
        InitLetterInfo()
        LoadContractInfo()
        LoadRelatedData()
        HandleLetterStatus()
        HandleMortgageCase()
        LoadCompany()
        SetContractDates(txtConID.Text)

    End Sub
    ' 1. ตั้งค่าเริ่มต้นฟอร์ม
    Private Sub InitForm()
        LoadFont()
        ClsDTP(dtpDateReceive)
        'ClsDTP(dtpDate)

        MskRunDate.Text = GetDateNowTH()
        ddlType.SelectedIndex = 0
        ddlConStatus.SelectedIndex = 0


        DatePickerYear(dtpDateReceive)
        DatePickerYear(dtpDate)
    End Sub

    ' 2. โหลด Combo / ผู้ใช้งาน
    Private Sub InitCombo()
        'Dim cSql As String =
        '"SELECT 0 AS UserID, '' AS UserName " &
        '"UNION " &
        '"SELECT UserID, UserID + ':' + UserName " &
        '"FROM mUser WHERE UserStatus = 'A'"
        Dim cDBTable As String = ""
        Dim cFieldID As String = ""
        Dim cFieldName As String = ""
        Dim cComboBox As ComboBox

        Dim userSQL As String = "select UserID from mUser where GroupID = 'A'"
        Dim dataTB As New DataTable
        dataTB = GetExecuteDataTable1(userSQL)
        DatePickerYear(dtpDate)
        cDBTable = "mUser"
        cFieldID = "UserID"
        cFieldName = "UserName"
        cComboBox = ddlAsignID
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",UserID +':'+ UserName " & cFieldName & " from " & cDBTable & " where UserStatus = 'A'"
        ds1 = GetExecuteDataSet(cSql)

        ddlAsignID.DataSource = ds1.Tables(0)
        ddlAsignID.ValueMember = "UserID"
        ddlAsignID.DisplayMember = "UserName"
        ddlAsignID.SelectedValue = cUserID

        ds1.Dispose()
        ddlConStatus.SelectedIndex = 2

    End Sub

    ' 3. โหลดชื่อบริษัท
    Private Sub LoadCompanyAuthName()
        Dim cSql As String = "SELECT AuthName FROM View_Company"
        dt2 = modCommon.GetExecuteDataTable1(cSql)

        If dt2.Rows.Count > 0 Then
            AName = dt2.Rows(0).Item(0).ToString()
        End If

        dt2.Dispose()
    End Sub

    ' 4. ตั้งค่าหนังสือ / เลขที่
    Private Sub InitLetterInfo()
        txtLetterNo.Text = Genid()

        ConType = Mid(txtConID.Text, 1, 1)

        Dim location As Integer = InStr(txtConID.Text, "/")
        If location <> 0 Then
            ConID = txtConID.Text.Replace("/", "")
        End If
    End Sub

    ' 5. โหลดข้อมูลสัญญา / หลักประกัน
    Private Sub LoadContractInfo()
        Dim cSql As String =
        "SELECT CollAcceptCode " &
        "FROM pAppContract " &
        "WHERE ConID = '" & txtConID.Text & "'"

        dt1 = modCommon.GetExecuteDataTable1(cSql)

        If dt1.Rows.Count > 0 Then
            CollType = dt1.Rows(0).Item(0).ToString()
        End If

        dt1.Dispose()
    End Sub

    ' 6. โหลดข้อมูลประกอบ
    Private Sub LoadRelatedData()
        CIFJuPending()
        ShowHier()
        showAttorney()

        SetUIByConType(ConType) 'CollType

        LoadDataAddrType()
        FillBorrowerInfo(txtConID.Text, txtmortgagor_name, txtguarantor_name, GetBor_Mor)
    End Sub

    ' 7. จัดการสถานะหนังสือ
    Private Sub HandleLetterStatus()
        Dim yearThai As Integer = CInt(Now.ToString("yyyy")) + 543

        If Letstat = "W" OrElse Letstat = "D" OrElse Letstat = "C" Then
            txtnumber.Text = GenLEGALNo("LETTER", yearThai.ToString())
        End If

        If Letstat = "C" Then
            ddlType.SelectedItem = "หนังสือบอกเลิก"
        End If
    End Sub

    '8. กรณี “จำนอง (M)”
    Private Sub HandleMortgageCase()
        If ConType <> "M" Then Exit Sub

        Dim cSql As String =
        "SELECT NextStatus FROM pLegalControl " &
        "WHERE ConID = '" & txtConID.Text & "' " &
        "AND NextStatus = 'D'"

        dt1 = modCommon.GetExecuteDataTable1(cSql)

        If dt1.Rows.Count > 0 Then
            btnDebt.Enabled = True
            btnCancel.Enabled = True

            Dim yearThai As Integer = CInt(Now.ToString("yyyy")) + 543
            txtnumber.Text = GenLEGALNo("LETTER", yearThai.ToString())
        End If

        dt1.Dispose()
    End Sub
    Private Sub LoadCompany()
        Dim AddrCompany As String = ""
        Dim AuthName As String = ""

        Dim dtCompany As DataTable = LoadCompanyAddress(ConID, AddrCompany, AuthName)

        If txtDirector.Text = "" Then
            txtDirector.Text = AuthName
        End If
    End Sub
    Public Function GetCompoundAmt(ByVal appID As String, ByVal conID As String) As Decimal
        Dim result As Decimal = 0
        Dim cSql As String
        Dim dt As DataTable
        cSql = "SELECT CompoundAmt 
                FROM pAppIntCalulate 
                WHERE ConID = '" & conID & "'
                  AND DayNo = 1"
        dt = modCommon.GetExecuteDataTable1(cSql)
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)("CompoundAmt")) Then
            result = Convert.ToDecimal(dt.Rows(0)("CompoundAmt"))
        End If
        Return result
        Exit Function
        '-----------------------------------

        '1. ดึง EventDate
        cSql = "SELECT EventDate FROM pAppApprove WHERE AppID = '" & appID & "'"
        dt = modCommon.GetExecuteDataTable1(cSql)

        '2. เช็คว่ามี EventDate หรือไม่
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)("EventDate")) Then

            Dim eventDate As Date = CDate(dt.Rows(0)("EventDate"))
            Dim eventDateStr As String = eventDate.ToString("yyyyMMdd")

            'กรณีมี EventDate
            cSql = "SELECT CompoundAmt 
                FROM pAppIntCalulate 
                WHERE ConID = '" & conID & "'
                  AND CONVERT(char(8), CalDate, 112) = '" & eventDateStr & "'"

        Else
            'กรณีไม่มี EventDate
            cSql = "SELECT CompoundAmt 
                FROM pAppIntCalulate 
                WHERE ConID = '" & conID & "'
                  AND DayNo = 1"
        End If

        '3. Execute
        dt = modCommon.GetExecuteDataTable1(cSql)
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)("CompoundAmt")) Then
            result = Convert.ToDecimal(dt.Rows(0)("CompoundAmt"))
        End If

        Return result
    End Function
    Private Sub SetUIByConType(conType As String)

        ' ค่าเริ่มต้น
        btnMediation.Visible = False
        lblMediation.Visible = False

        Select Case conType

        '================ เช่าซื้อ =================
            Case "H"
                SetHirePurchaseUI()
                LoadCompoundAmount()

        '================ ครบกำหนด ขายฝาก=================
            Case "R", "P"
                btnDebt.Visible = False
                SetMaturedContractUI()

                '================ อื่น ๆ =================
            Case Else
                btnMediation.Visible = True
                lblMediation.Visible = True
        End Select

    End Sub
    Private Sub SetHirePurchaseUI()
        btnPrintLetter.Text = "ออกหนังสือเตือนชำระค่างวด"
        btnPrintLetter.Width = 195

        btnDebt.Text = "แก้ไขเหตุแห่งการผิดสัญญา"
        btnDebt.Width = 200

        btnCancel.Text = "บอกเลิกสัญญา/แจ้งขนย้าย"
        btnCancel.Width = 190

        PayDetail()
    End Sub
    Private Sub LoadCompoundAmount()

        Dim cSql As String = "SELECT AppID FROM pAppContract WHERE ConID = '" & txtConID.Text & "'"
        Dim dt As DataTable = modCommon.GetExecuteDataTable1(cSql)

        If dt.Rows.Count = 0 Then
            txtCompoundAmt.Text = "0.00"
            Exit Sub
        End If

        Dim appID As String = dt.Rows(0)("AppID").ToString()
        Dim compoundAmt As Decimal = GetCompoundAmt(appID, txtConID.Text)

        txtCompoundAmt.Text = compoundAmt.ToString("#,##0.00")
    End Sub
    Private Sub SetMaturedContractUI()
        btnPrintLetter.Text = "แจ้งสัญญาครบกำหนด"
        btnPrintLetter.Width = 190

        btnCancel.Text = "แจ้งขนย้าย/ส่งมอบการครอบครอง"
        btnCancel.Width = 200
    End Sub

    Private Sub showAttorney()
        Dim dt3 As New DataTable
        Dim dt4 As New DataTable
        cSql = "  SELECT DealerID,DealerName FROM mAuthDealer order by DealerName"
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt3.NewRow()
        row(0) = ""
        row(1) = ""
        dt3.Rows.InsertAt(row, 0)
        cboAttor.DataSource = dt3
        cboAttor.ValueMember = "DealerID"
        cboAttor.DisplayMember = "DealerName"
        cboAttor.SelectedIndex = 0
    End Sub
    Private Sub CIFJuPending()
        Dim CIFM As String = ""
        dtTable = New DataTable
        dtTable.Columns.Add(New DataColumn("CIF", GetType(String)))
        dtTable.Columns.Add(New DataColumn("Name", GetType(String)))
        dtTable.Columns.Add(New DataColumn("JType", GetType(String))) ' คอลัมน์นี้ยังไม่ได้ใช้ แต่เก็บไว้
        ' ดึง BorrowName
        Dim cSql As String = $"SELECT BorrowName FROM pAppContract WHERE ConID = '{txtConID.Text}'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1?.Rows.Count > 0 Then
            BorrowName = dt1.Rows(0).Item(0).ToString().Trim()
            BorrowName = Regex.Replace(BorrowName, "^(และ|,)\s*", "")
            BorrowName = "ได้ร่วมกับ" & BorrowName
        End If
        GetOldBorrowName = BorrowName

        cSql = " SELECT AppCIFNo, isnull(CIFTitle,'')+' '+isnull(CIFName,'')+' '+isnull(CIFLName,'') as AppName, " &
           " bCIFCode, isnull(bCIFTitle,'')+' '+isnull(bCIFName,'')+' '+isnull(bCIFLName,'') as HolderName " &
           " FROM View_Contract_NoCollat " &
           " WHERE ConID = '" & txtConID.Text & "'"

        dt1 = modCommon.GetExecuteDataTable1(cSql)

        ' เก็บค่าของ AppCIFNo ที่เพิ่มแล้ว เพื่อไม่เพิ่มซ้ำ
        Dim addedAppCIFNo As New HashSet(Of String)

        For i As Integer = 0 To dt1.Rows.Count - 1
            Dim appCIFNo As String = Trim(chkDBNull(dt1.Rows(i).Item("AppCIFNo")))
            Dim appName As String = Trim(chkDBNull(dt1.Rows(i).Item("AppName")))
            Dim bCIFCode As String = Trim(chkDBNull(dt1.Rows(i).Item("bCIFCode")))
            Dim holderName As String = Trim(chkDBNull(dt1.Rows(i).Item("HolderName")))

            ' เพิ่มข้อมูล AppCIFNo กับ AppName ครั้งเดียว (ถ้ายังไม่เคยเพิ่ม)
            If Not addedAppCIFNo.Contains(appCIFNo) Then
                dtTable.Rows.Add(appCIFNo, appName, "") ' JType เว้นว่างไว้ หรือใส่ค่าตามต้องการ
                addedAppCIFNo.Add(appCIFNo)
            End If

            ' เพิ่มข้อมูล bCIFCode กับ HolderName ทุกแถว
            If bCIFCode <> "" Then
                dtTable.Rows.Add(bCIFCode, holderName, "")
            End If
        Next
        If dtTable.Rows.Count > 0 Then
            txtmortgagor_name.Text = dtTable.Rows(0)("Name").ToString().Trim()
            txtguarantor_name.Text = String.Join(" ", dtTable.Rows.Cast(Of DataRow).Skip(1).Select(Function(r) r("Name").ToString().Trim()))
        End If


    End Sub
    Private Sub PayDetail()
        Dim dtpay As New DataTable
        Dim caldate As String = ""
        Dim PayText As String = ""
        Dim PayTextLast As String = ""
        Dim lastP As Integer = 0
        '''สิ้นสุดตามตาราง
        'cSql = " Select max(CalDate) as caldate From pAppIntCalulate_Hist Where ConID = '" & txtConID.Text.Trim & "' and monend='M' and AppSeq='0' "
        'dtpay = modCommon.GetExecuteDataTable1(cSql)
        ''สิ้นสุดตามสัญญา
        cSql = "select CONVERT(varchar(8), ExpiryDate, 112) AS  caldate from pAppContract where ConID = '" & txtConID.Text.Trim & "' "
        dtpay = modCommon.GetExecuteDataTable1(cSql)

        If dtpay.Rows.Count > 0 AndAlso Not IsDBNull(dtpay.Rows(0)("caldate")) Then
            caldate = chkDBNull(dtpay.Rows(0).Item("caldate"))
            If caldate <> "" Then
                caldate = FormatThaiFullDate(caldate)
            End If
            cSql = " Select PayPno  From pAppIntCalulate_Hist Where ConID = '" & txtConID.Text.Trim & "' and monend='M' and AppSeq='0'  and  CalDate = '" & chkDBNull(dtpay.Rows(0).Item("caldate")) & "' "
            dtpay = modCommon.GetExecuteDataTable1(cSql)
            If dtpay IsNot Nothing AndAlso dtpay.Rows.Count > 0 Then
                If Not IsDBNull(dtpay.Rows(0)("PayPno")) Then
                    lastP = dtpay.Rows(0)("PayPno").ToString()
                End If
            Else
                ' No data returned → handle it safely
                lastP = 0
            End If
        End If
        dtpay.Dispose()

        PayAmtText = ""
        cSql = "SELECT  
                    MIN(PayPno) AS pmin,
                    MAX(PayPno) AS pmax,
                    ROUND(PayAmtPlan, 2) AS payamt
                FROM pAppIntCalulate_Hist
                WHERE ConID = '" & txtConID.Text.Trim & "'
                    AND monend = 'M'
                    AND AppSeq = '0'
                    AND PayPno <> 0
                GROUP BY ROUND(PayAmtPlan, 2)
                ORDER BY pmin"
        dtpay = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dtpay.Rows.Count - 1
            Dim pmin As Integer = dtpay.Rows(i).Item("pmin")
            Dim pmax As Integer = dtpay.Rows(i).Item("pmax")
            Dim amt As String = ShowNumber(dtpay.Rows(i).Item("payamt"))

            Dim rangeTxt As String = ""
            If pmin = pmax Then
                rangeTxt = "งวดที่ " & pmin
            Else
                rangeTxt = "งวดที่ " & pmin & " ถึงงวดที่ " & pmax
            End If

            '--------------------------------------------------------
            '           เริ่มจัดเงื่อนไขข้อความสรุปค่างวด
            '--------------------------------------------------------

            '✔ กลุ่มงวดแรก (เริ่มที่งวด 1)
            If pmin = 1 Then
                PayText += rangeTxt & " ผ่อนชำระงวดละ " & amt & " บาท "

                '✔ งวดสุดท้าย pmin = lastP
            ElseIf pmin = lastP Then
                PayTextLast = "งวดสุดท้าย" & rangeTxt.Replace("งวดที่", "งวดที่") &
                       " ชำระส่วนที่เหลือทั้งหมด " & amt & " บาท " &
                       " โดยตกลงชำระค่าเช่าซื้อให้เสร็จสิ้นภายในวันที่ " & caldate

                '✔ กลุ่มงวดทั่วไป
            Else
                PayAmtText += rangeTxt & " ผ่อนชำระงวดละ " & amt & " บาท "
            End If
        Next

        PayAmtText = PayText & PayAmtText & PayTextLast

        txtPayDetail.Text = PayAmtText
        dtpay.Dispose()

        Dim dtEdate As DataTable
        cSql = "select * from  pLoanBalance  where  ConID ='" & txtConID.Text & "'"
        dtEdate = modCommon.GetExecuteDataTable1(cSql)
        If dtEdate.Rows.Count > 0 Then
            Dim mon As String = FormatThaiFullDate(chkDBNull(dtEdate.Rows(0).Item("CalFromDate")))
            monthBF = Mid(mon, 3)
            mindate = monthBF
            txtMonth.Text = Mid(mon, 3)
            mon = FormatThaiFullDate(chkDBNull(dtEdate.Rows(0).Item("CalToDate")))
            txtToMonth.Text = Mid(mon, 3)
            maxdate = txtToMonth.Text
            txtPeriod.Text = chkDBNull(dtEdate.Rows(0).Item("PeriodCost"))


        End If
        dtEdate.Dispose()
        Dim pdate As String = ""
        cSql = "select PDate,PlanAmt,pType,(PlanAmt - (PricLeft + IntLeft)) as AmtLeft from pPaymentMPaid 
                            Where ConID='" & txtConID.Text & "' and PDate =(select max(PDate) from pPaymentMPaid  Where ConID='" & txtConID.Text & "' )"
        dtEdate = modCommon.GetExecuteDataTable1(cSql)
        If dtEdate.Rows.Count > 0 Then
            pdate = FormatThaiFullDate(dtEdate.Rows(0).Item("Pdate")) & " " & IIf(dtEdate.Rows(0).Item("pType") = "P", "(บางส่วน) " & ShowNumber(dtEdate.Rows(0).Item("AmtLeft")) & " บาท", "")
            PDatePay = pdate.Trim
        End If
        dtEdate.Dispose()



    End Sub

    Public Sub sendEvent()
        'Dim c2 As New FrmLetterOut
        'c2.sendEvent()
    End Sub
    Public Function GenLEGALNo(asRef As String, asYear As String) As String
        Dim ls_seq As String
        Dim dtG As New DataTable
        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'LEGAL' and sysdesc2 = '" & asRef & "' " &
                " And sysdate = '" & asYear & "'  "
        dtG = modCommon.GetExecuteDataTable2(cSql)
        If dtG.Rows.Count > 0 Then
            ls_seq = Val(dtG.Rows(0).Item("sysvalue")) + 1
        Else
            ls_seq = "001"
        End If
        GenLEGALNo = Val(ls_seq).ToString("00#") & "/" & asYear
        Return GenLEGALNo
    End Function
    Public Sub GenSaveNo(asRef As String, asYear As String)
        Dim ls_para As String
        Dim dtG As New DataTable

        ls_para = Mid(txtnumber.Text, 1, 3)
        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'LEGAL' and sysdesc2 = '" & asRef & "' " &
                " And sysdate = '" & asYear & "'  "
        dtG = modCommon.GetExecuteDataTable2(cSql)
        If dtG.Rows.Count > 0 Then
            cSql = "Update mControl set sysvalue = '" & ls_para & "' Where sysdesc1 = 'LEGAL' And  " &
                   "sysdesc2 = '" & asRef & "' And sysdate= '" & asYear & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            cSql = "insert into mControl (sysdesc1, sysdesc2, sysdate, sysvalue, sysvalue2, sysvalue3) " &
                "values ('LEGAL','" & asRef & "','" & asYear & "','" & ls_para & "','','') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If
        dtG.Dispose()

    End Sub

    Function EncodeUTF8(ByRef Str As String) As String
        Dim latinEnc As System.Text.Encoding = System.Text.Encoding.Default 'GetEncoding("TIS-620")
        Dim thaiEnc As System.Text.Encoding = System.Text.Encoding.GetEncoding("UTF-8")
        Dim bytes As Byte() = latinEnc.GetBytes(Str)
        Dim textResult As String = thaiEnc.GetString(bytes)
        Return textResult
    End Function
    'Private Sub SetContractDates(ByVal conID As String)

    '    Dim signDate As String = ""
    '    Dim expiryDate As String = ""

    '    ' โหลดข้อมูลสัญญา (ใช้ร่วมกัน)
    '    Dim dtContract As DataTable = LoadContractInfo(conID)
    '    If dtContract Is Nothing OrElse dtContract.Rows.Count = 0 Then Exit Sub

    '    '---------------- วันที่ลงนาม ----------------
    '    signDate = GetSignDate(conID, dtContract)

    '    '---------------- วันครบกำหนด ----------------
    '    expiryDate = GetExpiryDateFormatted(conID)

    '    '---------------- ใส่ค่าให้ TextBox ----------------
    '    txtSignDate.Text = signDate
    '    txtExpiryDate.Text = expiryDate

    'End Sub
    Private Sub SetContractDates(ByVal conID As String)

        Dim signDate As String = ""
        Dim expiryDate As String = ""

        Dim cSql As String = "
        SELECT 
            CONVERT(char(8), MAX(ConSignDate), 112) AS SignDate,
            CONVERT(char(8), ExpiryDate, 112) AS ExpiryDate,
            CONVERT(char(8), StartDate, 112) AS StartDate
        FROM pAppContract
        WHERE ConID = '" & conID.Trim() & "'
        GROUP BY ExpiryDate, StartDate"

        Dim dt As DataTable = modCommon.GetExecuteDataTable1(cSql)

        If dt Is Nothing OrElse dt.Rows.Count = 0 Then Exit Sub

        '------ วันที่ลงนาม ------
        Dim rawSignDate As String = chkDBNull(dt.Rows(0)("SignDate"))
        If rawSignDate <> "" Then
            signDate = FormatDateToDMY(rawSignDate)
        Else
            signDate = FormatDateToDMY(chkDBNull(dt.Rows(0)("StartDate")))
        End If

        '------ วันครบกำหนด ------
        Dim rawExpiryDate As String = chkDBNull(dt.Rows(0)("ExpiryDate"))
        expiryDate = FormatDateToDMY(rawExpiryDate)

        '------ ใส่ค่าให้ TextBox ------
        txtSignDate.Text = signDate
        txtExpiryDate.Text = expiryDate

    End Sub



    Private Sub ShowHier()
        isLoadingData = True

        Try

            Dim dtEdate As New DataTable
            cSql = "SELECT max(CalDate) maxdate,min(CalDate) mindate FROM pAppIntCalulate WHERE ConID ='" & Trim(txtConID.Text) & "'  "
            cSql &= " AND isnull(PayFlag,'') <>'F' AND MonEnd='M' "
            dtEdate = modCommon.GetExecuteDataTable1(cSql)
            If dtEdate.Rows.Count > 0 Then
                If Trim(chkDBNull(dtEdate.Rows(0).Item("maxdate"))) <> "" Then
                    Dim mDATE As String = Trim(chkDBNull(dtEdate.Rows(0).Item("maxdate")))
                    maxdate = FormatThaiFullDate(mDATE)
                Else

                    maxdate = ""
                End If
                If Trim(chkDBNull(dtEdate.Rows(0).Item("mindate"))) <> "" Then
                    Dim mDATE As String = Trim(chkDBNull(dtEdate.Rows(0).Item("mindate")))
                    mindate = FormatThaiFullDate(mDATE)
                Else

                    mindate = ""
                End If
            End If

            dtEdate.Dispose()
            cSql = "select * from  pLoanBalance  where  ConID ='" & txtConID.Text & "'"
            dtEdate = modCommon.GetExecuteDataTable1(cSql)
            If dtEdate.Rows.Count > 0 Then
                Dim mon As String = FormatThaiFullDate(chkDBNull(dtEdate.Rows(0).Item("CalFromDate")))
                monthBF = Mid(mon, 3)
                txtMonth.Text = Mid(mon, 3)
                mon = FormatThaiFullDate(chkDBNull(dtEdate.Rows(0).Item("CalToDate")))
                txtToMonth.Text = Mid(mon, 3)
                txtWPeriod.Text = chkDBNull(dtEdate.Rows(0).Item("PeriodCost"))
                Dim sumOutstanding As Double =
                ChkNumber(chkDBNull(dtEdate.Rows(0).Item("AccruedInterest"))) +
                ChkNumber(chkDBNull(dtEdate.Rows(0).Item("OutstandingBalance")))
                Dim s As String = dtEdate.Rows(0).Item("DateTran")

                ' แปลง yyyymmdd → Date
                Dim Getdate As Date = Date.ParseExact(s, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture)

                dtpDate.Value = Getdate
                DatePickerYear(dtpDate)

                txtloanbalance.Text = ShowNumber(ChkNumber(dtEdate.Rows(0).Item("LoanBalance")))
                txtOutBalance.Text = ShowNumber(ChkNumber(dtEdate.Rows(0).Item("OutstandingBalance")))
                txtAccInterest.Text = ShowNumber(ChkNumber(dtEdate.Rows(0).Item("AccruedInterest")))

                Dim mDATE As Date = Trim(chkDBNull(dtEdate.Rows(0).Item("LastPayDate")))
                mindate = FormatThaiFullDate(mDATE.ToString("yyyyMMdd"))

            End If
            dtEdate.Dispose()


        Finally
            isLoadingData = False
        End Try

    End Sub

    Private Sub btnPrintLetter_Click(sender As Object, e As EventArgs) Handles btnPrintLetter.Click

        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")
        ddlType.SelectedItem = "หนังสือเตือน"
        ' -----------------------------
        ' กรณี: หนังสือเตือน
        ' -----------------------------
        If Not CheckEmpty(txtnumber, "กรุณากรอก เลขที่ นค.") Then Exit Sub

        If ddlType.Text = "หนังสือเตือน" Then

            ' เช็คว่ามีหนังสือเดิมของ loan หรือยัง
            cSql = "SELECT * FROM pLegalControl WHERE ConID = '" & txtConID.Text & "' AND PrevStatus = 'F'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)

            If dt1.Rows.Count > 0 Then
                cSql = "DELETE FROM pCollectionLetters WHERE ConID = '" & txtConID.Text & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            End If
            dt1.Dispose()

            LetterNo = Genid()

            ' ข้อความยืนยันที่ต้องการแสดง
            Dim warnlet As String = "คุณต้องการออกหนังสือแจ้งเตือน " & "ครั้งที่ " & Genid()
            If ConType = "R" Then
                warnlet = "คุณต้องการออกหนังสือแจ้งสัญญาครบกำหนด "
            Else
                warnlet = "คุณต้องการออกหนังสือ" & btnPrintLetter.Text & "ครั้งที่ " & Genid()
            End If

            If MessageBox.Show(warnlet & " ใช่หรือไม่?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then

                ' -----------------------------
                ' Validate วันที่
                ' -----------------------------
                If Not ValidateLetDate() Then Exit Sub

                ' -----------------------------
                ' Validate เฉพาะ ConType ≠ R
                ' -----------------------------
                If ConType <> "R" Then
                    If Not CheckEmpty(txtbank, "กรุณาเลือก บัญชี") Then Exit Sub
                    If Not CheckEmpty(txtnumber, "กรุณากรอก เลขที่ นค.") Then Exit Sub
                End If

                ' -----------------------------
                ' Validate เฉพาะเช่าซื้อ (CollType = 03)
                ' -----------------------------
                If ConType = "H" AndAlso Letstat = "W" Then
                    If Not CheckEmpty(txtMonth, "กรุณากรอก งวดประจำเดือน") Then Exit Sub
                    If Not CheckEmpty(txtToMonth, "กรุณากรอก ถึงเดือน") Then Exit Sub
                    If Not CheckEmpty(txtWPeriod, "กรุณากรอก งวด") Then Exit Sub
                    If Not CheckEmpty(txtOutBalance, "กรุณากรอก จำนวนเงินที่ค้างชำระ") Then Exit Sub
                    If Not CheckEmpty(txtAccInterest, "กรุณากรอก ค่าเบี้ยปรับ") Then Exit Sub
                End If

                ' -----------------------------
                ' Validate ทนายความ
                ' -----------------------------
                If cboAttor.SelectedIndex = 0 Then
                    MsgBox("กรุณาเลือกทนายความผู้รับมอบอำนาจ", MsgBoxStyle.Information)
                    cboAttor.Focus()
                    Exit Sub
                End If
                ' -----------------------------
                ' เลือกไฟล์ Word Template
                ' -----------------------------
                Dim PathDocWord As String = ""

                If ConType = "H" Then
                    PathDocWord = PathDoc & "\หนังสือเตือนเช่าชื้อ.docx"
                ElseIf ConType = "R" Then
                    PathDocWord = PathDoc & "\แจ้งสัญญาครบกำหนด.docx"
                Else
                    PathDocWord = PathDoc & "\หนังสือเตือน ครั้งที่ 1.docx"
                End If

                If FileInUse(PathDocWord) Then
                    MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                    Process.Start(PathDocWord)
                    Exit Sub
                End If


                ' -----------------------------
                ' กระบวนการหลังบันทึก
                ' -----------------------------
                GetStatus = "W"
                GetLetRpt = 1
                'Letter1s()
                ' -----------------------------
                ' บันทึกข้อมูลลง pCollectionLetters
                ' -----------------------------
                SaveCollectionLetter("W")
                GenerateLetterDocument()
                LetterReport()
                pcontrol()


                'btnExit_Click(Nothing, Nothing)
                txtLetterNo.Text = Genid()
                Exit Sub
            Else
                Exit Sub
            End If

            ' -----------------------------
            ' END หนังสือเตือน
            ' -----------------------------
            Return
        End If
    End Sub
    Private Function ValidateLetDate() As Boolean
        If Trim(MskRunDate.Text.Replace("/", "")) = "" Then
            MsgBox("กรุณากรอก วันที่ออกหนังสือ", MsgBoxStyle.Information)
            MskRunDate.Focus()
            Return False
        End If
        If MskRunDate.Text.Length = 10 Then
            If chk_Date(MskRunDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่ออกหนังสือ อีกครั้ง", MsgBoxStyle.Information)
                MskRunDate.Focus()
                Return False
            End If

        End If

        Return True
    End Function
    Private Function CheckEmpty(ctrl As Control, msg As String) As Boolean
        Dim txt As String = Trim(ctrl.Text)

        ' เช็คค่าว่าง
        If txt = "" Then
            MsgBox(msg, MsgBoxStyle.Information)
            ctrl.Focus()
            Return False
        End If

        ' เช็คหากเป็นรูปแบบ ___/____ (ไม่กรอกจริง)
        If txt = "___/____" Then
            MsgBox(msg, MsgBoxStyle.Information)
            ctrl.Focus()
            Return False
        End If
        ' เช็คกรณีพิมพ์แค่ "/"
        If txt = "/" Then
            MsgBox(msg, MsgBoxStyle.Information)
            ctrl.Focus()
            Return False
        End If


        Return True
    End Function

    Private Function CheckEmptys(ctrl As Control, msg As String) As Boolean
        If Not (TypeOf ctrl Is TextBox OrElse TypeOf ctrl Is MaskedTextBox OrElse TypeOf ctrl Is ComboBox) Then
            Return True ' ไม่ใช่ control ประเภทข้อความ → ถือว่าผ่าน
        End If

        If Trim(ctrl.Text) = "" Then
            MsgBox(msg, MsgBoxStyle.Information)
            ctrl.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub SaveCollectionLetter(cStatus As String)

        Dim sql As String
        Dim dt As DataTable

        sql = "SELECT * FROM pCollectionLetters WHERE ConID='" & Trim(txtConID.Text) & "'"
        dt = modCommon.GetExecuteDataTable1(sql)

        Dim LetDate As String = SaveDateDBEng(MskRunDate.Text)
        Dim UserNow As String = Trim(cUserID)
        Dim SaveDt As String = Trim(GetSaveDate())
        Dim LetSeq As String = Trim(Genid())

        '==== เลือก field วันที่ตาม Status ====
        Dim DateField As String = ""
        Select Case cStatus
            Case "W"
                DateField = "NotisDate"
            Case "D"
                DateField = "LetDebtDate"
            Case "C"
                DateField = "CancelDate"
            Case "M"
                DateField = "MediationDate"
        End Select

        If dt.Rows.Count > 0 Then
            '==== UPDATE ====
            sql = "UPDATE pCollectionLetters SET " &
              DateField & "='" & LetDate & "', " &
              "LetSeq='" & LetSeq & "', " &
              "LetStatus='" & cStatus & "', " &
              "LetContract='" & Trim(ddlAsignID.SelectedValue) & "', " &
              "UpdateUser='" & UserNow & "', " &
              "UpdateDate='" & SaveDt & "' " &
              "WHERE ConID='" & Trim(txtConID.Text) & "'"
        Else
            '==== INSERT ====
            sql = "INSERT INTO pCollectionLetters " &
              "(ConID," & DateField & ",LetStatus,LetContract,CreateUser,CreateDate) VALUES (" &
              "'" & Trim(txtConID.Text) & "', " &
              "'" & LetDate & "', " &
              "'" & cStatus & "', " &
              "'" & Trim(ddlAsignID.SelectedValue) & "', " &
              "'" & UserNow & "', " &
              "'" & SaveDt & "')"
        End If

        modCommon.GetExecuteNonQuery(sql)
        dt.Dispose()
    End Sub
    Private Sub InsertLegalContractIfNotExist(Approves As String)

        Dim sql As String
        Dim dt As DataTable

        ' ตรวจสอบว่ามี record อยู่หรือยัง
        sql = "SELECT * FROM pLegalContract WHERE ConID = '" & txtConID.Text & "'"
        dt = modCommon.GetExecuteDataTable1(sql)

        If dt.Rows.Count = 0 Then

            sql = "
                    INSERT INTO pLegalContract 
                    (ConID, ConDate, Court, ConStatus, SubStatus, ConCIFNo, ConAmount,
                     ConBalance, PeriodAmount, CreateUser, CreateDate, ConPayDate,
                     OutstandingBalance, InterestRate, AccruedInterest, PeriodCost, 
                     OverdueDays, DefaultInterest, LoanMonth, Approves)
                    SELECT 
                        ConID,
                        '" & SaveDateDBEng(MskRunDate.Text) & "',
                        '',
                        'L',
                        SubStatus,
                        ConCIFNo,
                        LoanAmount,
                        LoanBalance,
                        PeriodAmount,
                        '" & cUserID & "',
                        '" & GetSaveDate() & "',
                        LastPayDate,
                        OutstandingBalance,
                        InterestRate,
                        AccruedInterest,
                        PeriodCost,
                        OverdueDays,
                        DefaultInterest,
                        LoanMonth,
                        '" & Approves & "'
                    FROM pLoanBalance 
                    WHERE ConID = '" & txtConID.Text & "'
                "

            modCommon.GetExecuteNonQuery(sql)
        Else
            Dim cSql As String =
            "UPDATE pLegalContract SET SubStatus = '" & SubStatus & "',Approves='" & Approves & "' WHERE ConID = '" & txtConID.Text & "'"
            modCommon.GetExecuteNonQuery(cSql)
        End If

        dt.Dispose()

    End Sub

    Private Function GetCancelDocPath() As String
        If ConType = "H" Then
            Return PathDoc & "\หนังสือขอให้ขนย้ายทรัพย์สินและบริวารออกจากที่ตั้งทรัพย์.docx"
        ElseIf ConType = "R" Then
            Return PathDoc & "\แจ้งให้ขนย้ายทรัพย์สินออกจากทรัพย์.docx"
        Else
            Return PathDoc & "\หนังสือบอกกล่าวบังคับจำนอง.docx"
        End If
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(
        "MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")
        ddlType.SelectedItem = "หนังสือบอกเลิก"
        ' =============================
        ' ยืนยันการบอกเลิกสัญญา
        ' =============================
        If MessageBox.Show("คุณต้องการ " & btnCancel.Text & " ใช่หรือไม่?",
                       "ยืนยัน", MessageBoxButtons.YesNo,
                       MessageBoxIcon.Information) = DialogResult.No Then Exit Sub

        ' =============================
        ' Validate วันที่ + เลขที่ นค.
        ' =============================
        If Not ValidateLetDate() Then Exit Sub
        If Not CheckEmpty(txtnumber, "กรุณากรอก เลขที่ นค.") Then Exit Sub

        '' =============================
        '' เฉพาะเช่าซื้อ (CollType = 03)
        '' =============================
        'If ConType = "H" Then
        '    If Not CheckEmpty(txtCAmt, "กรุณากรอก คิดเป็นเงิน") Then Exit Sub
        'End If

        ' =============================
        ' Validate ทนายความ
        ' =============================
        If cboAttor.SelectedIndex = 0 Then
            MsgBox("กรุณาเลือกทนายความผู้รับมอบอำนาจ", MsgBoxStyle.Information)
            cboAttor.Focus()
            Exit Sub
        End If

        ' =============================
        ' เลือก Template เอกสาร Word
        ' =============================
        Dim PathDocWord As String = GetCancelDocPath()

        If FileInUse(PathDocWord) Then
            MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
            Exit Sub
        End If

        ' =============================
        ' Reset ค่าใน pLoanBalance (จากโค้ดเดิม)
        ' =============================
        Dim cSql As String =
        "UPDATE pLoanBalance SET LegalStatus = '' WHERE ConID = '" & txtConID.Text & "'"
        Dim cErrMsg As String = modCommon.GetExecuteNonQuery(cSql)

        ' =============================
        ' อัปเดตสถานะ SubStatus
        ' =============================
        If SubStatus = "L" Then
            SubStatus = "S"
        Else
            SubStatus = Trim(SubStatus)
        End If

        UpdateLoanBalanceStatus(SubStatus)

        ' =============================
        ' บันทึก pCollectionLetters (LetStatus = C)
        ' =============================
        SaveCollectionLetter("C")   ' จากโค้ดชุดแรก

        '' =============================
        '' Insert ลง pLegalContract ถ้ายังไม่มี T = บอกเลิกสัญญาแล้ว
        '' =============================
        'Dim ContractType As String = If(ConType = "H", "TH", If(ConType = "R", "TR", ""))
        Dim ContractType As String = If(ConType = "H", "H", If(ConType = "R", "R", ""))
        If ConType <> "M" Then InsertLegalContractIfNotExist(ContractType)

        ' =============================
        ' หลังบันทึกทั้งหมด
        ' =============================
        GetStatus = "C"
        GetLetRpt = 3
        'pcontrol()  ' ปิดไว้เพราะโค้ดชุดหลังไม่ใช้
        'incontrolsue(SubStatus)

        LetterReport()
        SaveLegalControl("C")
        ' ปิดหน้าจอ/ออกจากฟอร์ม
        'btnExit_Click(Nothing, Nothing)

    End Sub

    Private Sub UpdateLoanBalanceStatus(newStatus As String)
        Dim sql As String =
        "UPDATE pLoanBalance SET LegalStatus='" & newStatus &
        "' WHERE ConID='" & txtConID.Text & "'"

        modCommon.GetExecuteNonQuery(sql)
    End Sub

    Private Sub Countmortgage()
        dtTable = New DataTable
        dtTable.Columns.Add(New DataColumn("AcctCode", GetType(String)))

        cSql = " SELECT JurisType,+AppCIF,HolderCIF FROM pAppJuPending  where  ConID ='" & txtConID.Text & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then

        End If
        dtTable.Rows.Add("1130-05")
    End Sub
    Private Function GetValue(row As DataRow, columnName As String) As String
        If row Is Nothing OrElse row.IsNull(columnName) Then
            Return String.Empty
        End If
        Return row(columnName).ToString()
    End Function
    Public Function GetCollTypeDescription(collType As String) As String
        If String.IsNullOrEmpty(collType) Then Return ""

        Dim typeText As String

        Select Case collType.Trim().ToUpper()
            Case "C"
                typeText = "ห้องชุด"
            Case "L"
                typeText = "ที่ดิน"
            Case "M"
                typeText = "จำนอง"
            Case "S"
                typeText = "จำนองเพิ่ม"
            Case Else
                typeText = ""
        End Select

        Return typeText
    End Function
    Private Sub AddJuristicRow(
    table As DataTable,
    sourceRow As DataRow,
    rowIndex As Integer,
    Optional subDistrictCol As String = "nTambol"
    )

        If rowIndex > 0 Then
            table.Rows.Add(table.NewRow())
        End If

        With table.Rows(rowIndex)
            .Item("AddMortgage") = GetValue(sourceRow, "JType")
            .Item("DeedNo") = GetValue(sourceRow, "DeedNo")
            .Item("SubDistrict") = GetValue(sourceRow, subDistrictCol)
            .Item("District") = GetValue(sourceRow, "nAumphur")
            .Item("Province") = GetValue(sourceRow, "nProvince")
            .Item("land") = GetValue(sourceRow, "Type")
            .Item("Type") = GetValue(sourceRow, "Category")
        End With

    End Sub
    Private Function GetRowType(sourceRow As DataRow) As String
        Dim collType As String = ""

        If sourceRow.Table.Columns.Contains("JuCollType") Then
            collType = chkDBNull(sourceRow("JuCollType"))
        ElseIf sourceRow.Table.Columns.Contains("CollType") Then
            collType = chkDBNull(sourceRow("CollType"))
        ElseIf sourceRow.Table.Columns.Contains("JurisType") Then
            collType = chkDBNull(sourceRow("JurisType"))
        End If

        Return GetCollTypeDescription(collType)
    End Function
    Private Sub HPtype()
        '==== Columns ====
        dtTableJ = New DataTable
        dtTableJ.Columns.Clear()
        dtTableJ.Columns.Add("Type", GetType(String))

        Dim typeList As New List(Of String)

        '==== SELECT Collateral (ใช้ทุกกรณี) ====
        cSql = "SELECT DISTINCT CollType FROM View_AppCollateral " &
           "WHERE ConID='" & Trim(txtConID.Text) & "' "
        Dim dtColl As DataTable = modCommon.GetExecuteDataTable1(cSql)

        '==== ถ้า ConType = "H" ไม่ต้องใช้ JurisType ====
        If Trim(ConType) = "H" Then
            For Each cr As DataRow In dtColl.Rows
                Dim collText As String = GetRowType(cr)
                If Not String.IsNullOrEmpty(collText) AndAlso Not typeList.Contains(collText) Then
                    typeList.Add(collText)
                End If
            Next

        Else
            '==== กรณีอื่น ใช้ JurisType + CollType ====
            cSql = "SELECT DISTINCT JurisType FROM View_SelectJuristic " &
               "WHERE ConID='" & Trim(txtConID.Text) & "' "
            Dim dtJuris As DataTable = modCommon.GetExecuteDataTable1(cSql)

            If dtJuris.Rows.Count > 0 AndAlso dtColl.Rows.Count > 0 Then
                For Each jr As DataRow In dtJuris.Rows
                    Dim jurisText As String = GetRowType(jr)
                    If String.IsNullOrEmpty(jurisText) Then Continue For

                    For Each cr As DataRow In dtColl.Rows
                        Dim collText As String = GetRowType(cr)
                        If String.IsNullOrEmpty(collText) Then Continue For

                        Dim fullText As String = jurisText & collText
                        If Not typeList.Contains(fullText) Then
                            typeList.Add(fullText)
                        End If
                    Next
                Next
            End If

            dtJuris.Dispose()
        End If

        '==== เติมลง DataTable ====
        For Each t As String In typeList
            Dim newRow As DataRow = dtTableJ.NewRow()
            newRow("Type") = t
            dtTableJ.Rows.Add(newRow)
        Next

        dtColl.Dispose()
    End Sub


    Private Sub HPtype1()
        '==== Columns ====
        dtTableJ = New DataTable
        dtTableJ.Columns.Clear()
        dtTableJ.Columns.Add("Type", GetType(String))

        ' เก็บค่าชั่วคราวก่อนใส่ DataTable
        Dim typeList As New List(Of String)

        '==== Query Juristic ====JurisType when 'M' then 'จำนอง' when 'S' then 'จำนองเพิ่ม'
        cSql = "SELECT DISTINCT JurisType FROM View_SelectJuristic " &
           "WHERE ConID='" & Trim(txtConID.Text) & "' "

        dt1 = modCommon.GetExecuteDataTable1(cSql)

        If dt1.Rows.Count > 0 Then
            For Each dr As DataRow In dt1.Rows
                Dim typeText As String = GetRowType(dr)
                If Not String.IsNullOrEmpty(typeText) AndAlso Not typeList.Contains(typeText) Then
                    typeList.Add(typeText)
                End If
            Next

            cSql = "SELECT DISTINCT CollType FROM View_AppCollateral WHERE ConID='" & Trim(txtConID.Text) & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)

            For Each dr As DataRow In dt1.Rows
                Dim typeText As String = GetRowType(dr)
                If Not String.IsNullOrEmpty(typeText) AndAlso Not typeList.Contains(typeText) Then
                    typeList.Add(typeText)
                End If
            Next
        Else
            '==== Fallback AppCollateral ====
            cSql = "SELECT DISTINCT CollType FROM View_AppCollateral WHERE ConID='" & Trim(txtConID.Text) & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)

            For Each dr As DataRow In dt1.Rows
                Dim typeText As String = GetRowType(dr)
                If Not String.IsNullOrEmpty(typeText) AndAlso Not typeList.Contains(typeText) Then
                    typeList.Add(typeText)
                End If
            Next
        End If

        ' เติมลง DataTable
        For Each t As String In typeList
            Dim newRow As DataRow = dtTableJ.NewRow()
            newRow("Type") = t
            dtTableJ.Rows.Add(newRow)
        Next


        dt1.Dispose()
    End Sub



    'Private Sub HPtype()

    '    '==== Columns ===='
    '    With dtTableJ.Columns
    '        .Add("AddMortgage", GetType(String))
    '        .Add("DeedNo", GetType(String))
    '        .Add("SubDistrict", GetType(String))
    '        .Add("District", GetType(String))
    '        .Add("Province", GetType(String))
    '        .Add("land", GetType(String))
    '        .Add("Type", GetType(String))
    '    End With

    '    dtTableJ.Rows.Add(dtTableJ.NewRow())

    '    '==== Query Juristic ===='
    '    cSql = "Select JurisType,DeedNo,nProvince,nTambol,nAumphur," &
    '       "case JuCollType when 'C' then 'ห้องชุด' when 'L' then 'ที่ดิน' end Type," &
    '       "case JuCollType when 'C' then 'ห้องชุด' when 'L' then 'โฉนด' end Category," &
    '       "case JurisType when 'M' then 'จำนอง' when 'S' then 'จำนองเพิ่ม' end JType " &
    '       "From View_SelectJuristic where ConID='" & Trim(txtConID.Text) & "' order by JurisSeq"

    '    dt1 = modCommon.GetExecuteDataTable1(cSql)

    '    If dt1.Rows.Count > 0 Then
    '        For i As Integer = 0 To dt1.Rows.Count - 1
    '            AddJuristicRow(dtTableJ, dt1.Rows(i), i)
    '        Next

    '    Else
    '        '==== Fallback AppCollateral ===='
    '        cSql = "Select DeedNo," &
    '           "case CollType when 'C' then 'ห้องชุด' when 'L' then 'ที่ดิน' end Type," &
    '           "case CollType when 'C' then 'ห้องชุด' when 'L' then 'โฉนด' end Category," &
    '           "case CollType when 'M' then 'จำนอง' when 'S' then 'จำนองเพิ่ม' end JType," &
    '           "case CollType when 'C' then 
    '            'เลขที่ ' + RoomNo + ' ' + CondoName end Room
    '            From View_AppCollateral 
    '            where ConID='" & Trim(txtConID.Text) & "'"

    '        dt1 = modCommon.GetExecuteDataTable1(cSql)

    '        For i As Integer = 0 To dt1.Rows.Count - 1
    '            AddJuristicRow(dtTableJ, dt1.Rows(i), i, "Room")
    '        Next
    '    End If

    '    dt1.Dispose()

    'End Sub

    Private Sub Heading1(textUn As String)

        Dim word As String = textUn
        Dim Uline As String = "¯"
        Dim value As Int32 = Len(word)

        'FileOpen(5, printPath, OpenMode.Output)

        While Len(Uline) < value
            Uline += "¯"
        End While
        textUn = word.ToUpper & vbCrLf & Uline

    End Sub
    Public Shared Function Underline(ByVal value As String) As String
        If Not String.IsNullOrEmpty(value) Then
            Return "<u>" & value & "</u>"
        End If
        Return value
    End Function

    Private Sub btnDebt_Click(sender As Object, e As EventArgs) Handles btnDebt.Click

        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")

        If MessageBox.Show("คุณต้องการแจ้งแก้ไขหนี้ / แก้ไขเหตุแห่งการผิดสัญญา ใช่หรือไม่?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.No Then
            Exit Sub
        End If

        ' -------------------------------
        ' Validate วันที่ + เลขที่ นค.
        ' -------------------------------
        If Not ValidateLetDate() Then Exit Sub
        If Not CheckEmpty(txtnumber, "กรุณากรอก เลขที่ นค.") Then Exit Sub

        ' -------------------------------
        ' Validate เฉพาะเช่าซื้อ และสถานะ D
        ' -------------------------------
        If ConType = "H" AndAlso Letstat = "D" Then
            If Not CheckEmpty(txtMonth, "กรุณากรอก งวดประจำเดือน") Then Exit Sub
            If Not CheckEmpty(txtToMonth, "กรุณากรอก ถึงเดือน") Then Exit Sub
            If Not CheckEmpty(txtWPeriod, "กรุณากรอก งวด") Then Exit Sub
            If Not CheckEmpty(txtOutBalance, "กรุณากรอก จำนวนเงินที่ค้างชำระ") Then Exit Sub
            If Not CheckEmpty(txtAccInterest, "กรุณากรอก ค่าเบี้ยปรับ") Then Exit Sub
        End If

        ' -------------------------------
        ' Validate ทนาย
        ' -------------------------------
        If cboAttor.SelectedIndex = 0 Then
            MsgBox("กรุณาเลือกทนายความผู้รับมอบอำนาจ", MsgBoxStyle.Information)
            cboAttor.Focus()
            Exit Sub
        End If

        ' -------------------------------
        ' เลือกไฟล์ Word Template
        ' -------------------------------
        Dim PathDocWord As String =
        If(ConType = "H",
           PathDoc & "\หนังสือแก้ไขเหตุแห่งการผิดสัญญา.docx",
           PathDoc & "\หนังสือให้แก้ไขหนี้.docx")

        If FileInUse(PathDocWord) Then
            MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
            Process.Start(PathDocWord)
            Exit Sub
        End If

        ' -------------------------------
        ' บันทึก pCollectionLetters  (สถานะ D = แก้ไขหนี้/ขนย้าย)
        ' -------------------------------
        SaveCollectionLetter("D")
        ' -------------------------------
        ' หลังบันทึก
        ' -------------------------------
        GetStatus = "D"
        GetLetRpt = 2
        LetterReport()
        pcontrol()


        'btnExit_Click(Nothing, Nothing)

    End Sub

    Function Genid()
        Dim sql As String
        Dim id As String = ""
        sql = "select max(LetSeq) as LetSeq FROM pCollectionletters where ConID = '" & txtConID.Text & "' "
        dtG = modCommon.GetExecuteDataTable1(sql)
        If dtG.Rows.Count > 0 Then
            If dtG.Rows(0).Item(0).ToString = "" Then
                id = 1
            Else
                id = (CDbl(dtG.Rows(0).Item("LetSeq").ToString) + 1)
            End If
        End If
        Return id
    End Function


    'Private Sub SendMail(MailTo As String, MailCC As String, MailBCC As String,
    '                              MailFile1 As String, MailFile2 As String, MailFile3 As String, MailSubject As String,
    '                              MailMessage As String, MailUserID As String, MailUserPass As String)
    '    Dim sCommand As String
    '    Dim aswait As String
    '    '   "v_saravut@hotmail.com|||SentLetter.pdf|||subject|message|sarawut@is-professional.com|eve2522"
    '    sCommand = Application.StartupPath & "\" & "CLCSendMailLoan.exe " & MailTo & "|" & MailCC & "|" & MailBCC & "|" & MailFile1 & "|" & MailFile2 & "|" & MailFile3 & "|" & MailSubject & "|" & MailMessage & "|" & MailUserID & "|" & MailUserPass
    '    aswait = Shell(Trim(sCommand), vbHide, True)
    '    'CLCSendMailLoan.exe 
    'End Sub

    Private Sub ddlType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlType.SelectedIndexChanged

    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Dim frm As New FrmFindBank
        frm.GroupID = "Find Bank"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtbank.Text = frm.FindName
            txtbookbank.Text = frm.AccountName
            txtType.Text = frm.Type
            txtBranch.Text = frm.AccBranch
            txtAccountNo.Text = frm.AccountNo
        End If
    End Sub

    Private Sub btnContract_Click(sender As Object, e As EventArgs) Handles btnContract.Click
        Dim frm As New frmSearch
        frm.Show()
    End Sub
    Private Function GetCourtByStatus(ByVal letstat As String) As String
        Select Case letstat
            Case "D" : Return "2"   ' แก้ไขหนี้
            Case "C" : Return "3"   ' บอกเลิก
            Case "M" : Return "4"   ' ไกล่เกลี่ยก่อนฟ้อง
            Case Else : Return "1"  ' ออกจดหมาย
        End Select
    End Function

    Private Function GetNextStatus(ByVal letstat As String) As String
        Select Case letstat
            Case "D" : Return "D"
            Case "C" : Return "C"
            Case "M" : Return "M"
            Case Else : Return "L" & Trim(Genid() - 1)
        End Select
    End Function

    Private Sub pcontrol()

        Dim Letstat As String = GetStatus
        Dim Court As String = GetCourtByStatus(Letstat)
        Dim PrevStatus As String = "L"
        Dim NextStatus As String = GetNextStatus(Letstat)

        '=========================
        ' 1) Check existing record
        '=========================
        cSql = "SELECT * FROM pLegalControl WHERE ConID='" & txtConID.Text &
           "' AND PrevStatus='L' AND Court='" & Court &
           "' AND Status='0' AND NextStatus='" & NextStatus & "'"

        dt1 = modCommon.GetExecuteDataTable1(cSql)

        If dt1.Rows.Count = 0 Then
            '=========================
            ' 2) INSERT NEW RECORD
            '=========================
            cSql = "INSERT INTO pLegalControl " &
               "(ConID, Status, Court, ConSeq, StatusDate, PrevStatus, NextStatus, " &
               " CreateUser, CreateDate, CurrentRespon, Assignment, Remarks)" &
               " VALUES (" &
               "'" & txtConID.Text.Trim() & "'," &
               "'0'," &
               "'" & Court & "'," &
               "'" & GenidControl(txtConID.Text.Trim()) & "'," &
               "'" & SaveDateDBEng(MskRunDate.Text).Trim() & "'," &
               "'" & PrevStatus & "'," &
               "'" & NextStatus & "'," &
               "'" & cUserID.Trim() & "'," &
               "'" & GetSaveDate().Trim() & "'," &
               "'" & cUserID.Trim() & "'," &
               "'" & cUserID.Trim() & "'," &
               "''" &
               ")"

        Else
            '=========================
            ' 3) UPDATE RECORD
            '=========================
            cSql = "UPDATE pLegalControl SET " &
               "Status='0'," &
               "StatusDate='" & SaveDateDBEng(MskRunDate.Text).Trim() & "'," &
               "PrevStatus='L'," &
               "NextStatus='" & NextStatus & "'," &
               "Remarks=''," &
               "UpdateUser='" & cUserID.Trim() & "'," &
               "UpdateDate='" & GetSaveDate().Trim() & "'," &
               "CurrentRespon='" & cUserID.Trim() & "'," &
               "Assignment='" & cUserID.Trim() & "'" &
               " WHERE ConID='" & txtConID.Text.Trim() &
               "' AND Status='0' AND Court='" & Court & "'"
        End If

        dt1.Dispose()
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Private Sub incontrolsue(Status As String)
        'insert ขออนุมัติส่งฟ้อง

        cSql = "select * from  pLegalControl  where  ConID ='" & txtConID.Text & "' and PrevStatus = 'L' "
        If Letstat = "D" Then 'แก้ไขหนี้
            cSql &= " and Court = '2'"
        ElseIf Letstat = "C" Then 'บอกเลิก
            cSql &= " and Court = '3'"
        Else
            cSql &= " and Court = '1'"
        End If
        cSql &= " and Status = '0' and NextStatus='" & Status & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,CreateUser,CreateDate,CurrentRespon,Assignment,Remarks)"
            cSql &= "  values ("
            cSql &= "'" & Trim(txtConID.Text) & "',"
            cSql &= "'" & Trim(0) & "',"
            If Letstat = "D" Then
                cSql &= "'2',"
            ElseIf Letstat = "C" Then
                cSql &= "'3',"
            Else
                cSql &= "'1',"
            End If
            cSql &= "'" & GenidControl(Trim(txtConID.Text)) & "',"
            cSql &= "'" & Trim(SaveDateDBEng(MskRunDate.Text)) & "',"
            cSql &= "'" & Trim("L") & "',"
            If Letstat = "D" Then 'แก้ไขหนี้
                cSql &= "'" & Status & "',"
            ElseIf Letstat = "C" Then 'บอกเลิก
                cSql &= "'" & Status & "',"
            Else
                cSql &= "'" & Status & Trim(Genid() - 1) & "',"
            End If

            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(GetSaveDate()) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "''"
            cSql &= ")"
        Else
            cSql = " update pLegalControl set "
            cSql &= " Status = '" & 0 & "',"
            cSql &= " StatusDate = '" & Trim(SaveDateDBEng(MskRunDate.Text)) & "',"
            cSql &= " PrevStatus = '" & Trim("L") & "',"
            If Letstat = "D" Then 'แก้ไขหนี้
                cSql &= " NextStatus = '" & Status & "', "
            ElseIf Letstat = "C" Then 'บอกเลิก
                cSql &= " NextStatus = '" & Status & "', "
            Else
                cSql &= " NextStatus = '" & Status & Trim(Genid() - 1) & "', "
            End If
            cSql &= " Remarks = '' ,"
            ' cSql &= " ConSeq='" & GenidControl(Trim(txtConID.Text)) & "',"
            cSql &= " UpdateUser = '" & Trim(cUserID) & "',"
            cSql &= " UpdateDate = '" & Trim(GetSaveDate) & "', "
            cSql &= " CurrentRespon = '" & Trim(cUserID) & "',"
            cSql &= " Assignment ='" & Trim(cUserID) & "' "
            cSql &= " WHERE ConID='" & Trim(txtConID.Text) & "' and Status = '0'  and NextStatus='" & Status & "' "
        End If
        dt1.Dispose()
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
    End Sub
    Private Sub MskRunDate_LostFocus(sender As Object, e As EventArgs) Handles MskRunDate.LostFocus
        'If MskRunDate.Text.Length = 10 Then
        '    If Trim(MskRunDate.Text.Replace("/", "")) <> "" Then
        '        If chk_Date(MskRunDate.Text) = 1 Then
        '            MsgBox("กรุณาตรวจสอบ วันที่ทำรายการ อีกครั้ง", MsgBoxStyle.Information)
        '            MskRunDate.Focus()
        '            Exit Sub
        '        End If
        '    End If
        'End If
    End Sub
    Private Function GetCourtByLetStat() As String
        Select Case Letstat
            Case "D" : Return "2"  'แก้ไขหนี้
            Case "C" : Return "3"  'บอกเลิก
            Case "M" : Return "4"  'ไกล่เกลี่ยก่อนฟ้อง
            Case Else : Return "1" 'หนังสือเตือน
        End Select
    End Function

    Private Sub SaveLegalControl(NextStatus As String)

        Dim court As String = GetCourtByLetStat()
        Dim prevStatus As String = "L"
        Dim genSeq As String = GenidControl(Trim(txtConID.Text))

        'สำหรับหนังสือประเภท L ต้องมี L & Genid()-1
        Dim nextStatusFinal As String
        If Letstat = "L" Then
            nextStatusFinal = NextStatus & Trim(Genid() - 1)
        Else
            nextStatusFinal = NextStatus
        End If

        ' --------------------------
        ' ตรวจว่ามี record เดิมหรือไม่
        ' --------------------------
        cSql = "SELECT * FROM pLegalControl WHERE " &
           "ConID='" & txtConID.Text & "' AND " &
           "PrevStatus='L' AND Court='" & court & "' AND " &
           "Status='0' AND NextStatus='" & nextStatusFinal & "'"

        dt1 = modCommon.GetExecuteDataTable1(cSql)

        Dim dateRun As String = Trim(SaveDateDBEng(MskRunDate.Text))
        Dim userNow As String = Trim(cUserID)
        Dim saveDate As String = Trim(GetSaveDate())

        If dt1.Rows.Count = 0 Then

            ' ========== INSERT ==========
            cSql = "INSERT INTO pLegalControl (" &
               "ConID, Status, Court, ConSeq, StatusDate, PrevStatus, NextStatus, " &
               "CreateUser, CreateDate, CurrentRespon, Assignment, Remarks) VALUES (" &
               "'" & txtConID.Text & "'," &
               "'0'," &
               "'" & court & "'," &
               "'" & genSeq & "'," &
               "'" & dateRun & "'," &
               "'" & prevStatus & "'," &
               "'" & nextStatusFinal & "'," &
               "'" & userNow & "'," &
               "'" & saveDate & "'," &
               "'" & userNow & "'," &
               "'" & userNow & "'," &
               "'' )"

        Else

            ' ========== UPDATE ==========
            cSql = "UPDATE pLegalControl SET " &
               "Status='0'," &
               "StatusDate='" & dateRun & "'," &
               "PrevStatus='L'," &
               "NextStatus='" & nextStatusFinal & "'," &
               "Remarks=''," &
               "UpdateUser='" & userNow & "'," &
               "UpdateDate='" & saveDate & "'," &
               "CurrentRespon='" & userNow & "'," &
               "Assignment='" & userNow & "' " &
               "WHERE ConID='" & txtConID.Text & "' AND " &
               "Status='0' AND NextStatus='" & nextStatusFinal & "'"
        End If

        dt1.Dispose()
        modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Function GENFileid() As String
        Dim sql As String = "SELECT MAX(fileId) AS id FROM pLegalFile"
        Dim dt As DataTable = modCommon.GetExecuteDataTable1(sql)

        Dim lastId As String = "0000"

        If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)("id")) Then
            lastId = dt.Rows(0)("id").ToString()
        End If

        ' แปลงเป็นตัวเลข
        Dim num As Integer
        If Integer.TryParse(lastId, num) Then
            num += 1
        Else
            num = 1
        End If

        ' Format 4 หลัก
        Return num.ToString("0000")
    End Function

    Public Sub saveFileLetter(NConID As String, GetfileName As String)

        Dim newId As String = GENFileid()
        Dim sql As String = ""

        ' ชื่อไฟล์ที่ต้องบันทึก
        Dim fileName As String = Trim(GetfileName)

        ' ตรวจว่ามีไฟล์นี้อยู่แล้วหรือไม่ (อิง ConID เดิมที่มี /)
        sql = "SELECT * FROM pLegalFile WHERE fileConId='" & Trim(txtConID.Text) & "' " &
          "AND filenames='" & fileName & "'"

        Dim dt As DataTable = modCommon.GetExecuteDataTable1(sql)

        If dt.Rows.Count = 0 Then
            sql = "INSERT INTO pLegalFile " &
              "(fileId, fileCon, fileConId, FileCourt, fileDate, fileStatus, filenames, Remark, fileFlag) " &
              "VALUES (" &
              "'" & newId & "', " &
              "'" & Trim(NConID) & "', " &            ' ← ใช้ ConID ที่ Normalize แล้ว
              "'" & Trim(txtConID.Text) & "', " &     ' ← เก็บ ConID แบบเดิม
              "'', " &
              "'" & Now.ToString("yyyyMMdd", engDateFormat) & "', " &
              "'', " &
              "'" & fileName & "', " &
              "'', " &
              "'L')"

            cErrMsg = modCommon.GetExecuteNonQuery(sql)
        End If

    End Sub

    Private Sub btnListAsign_Click(sender As Object, e As EventArgs) Handles btnListAsign.Click

        Dim frm As New frmFindData
        frm.GroupID = "Find User"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            ddlAsignID.SelectedValue = frm.FindId
        End If
    End Sub

    Private Sub txtWOutBalance_Leave(sender As Object, e As EventArgs) Handles txtOutBalance.Leave
        'If txtWOutBalance.Text <> "" Then
        '    txtWOutBalance.Text = ShowNumber(txtWOutBalance.Text)
        'End If
        If Trim(txtOutBalance.Text) <> "" Then
            Dim myNumber As Integer = txtOutBalance.Text
            txtOutBalance.Text = (myNumber.ToString("N2"))
            calwAmt()
        End If

    End Sub

    Private Sub txtWadjustAmt_Leave(sender As Object, e As EventArgs) Handles txtAccInterest.Leave
        If txtAccInterest.Text <> "" Then
            txtAccInterest.Text = ShowNumber(txtAccInterest.Text)
        End If
        calwAmt()
    End Sub

    Private Sub txtWadjustAmt_TextChanged(sender As Object, e As EventArgs) Handles txtAccInterest.TextChanged
        calwAmt()
    End Sub

    Private Sub txtWOutBalance_TextChanged(sender As Object, e As EventArgs) Handles txtOutBalance.TextChanged
        calwAmt()
    End Sub

    Sub calwAmt()
        Dim wOutBal As Decimal = ChkNumber(txtOutBalance.Text)
        Dim wIntBala As Decimal = ChkNumber(txtAccInterest.Text)
        Dim wIntinc As Decimal = ChkNumber(txtintinc.Text)

        ' ค่างวดค้างชำระ
        Dim wtotal As Decimal = ChkNumber(txtTotalOutInst.Text)
        Dim totalout As Decimal = wOutBal + wIntBala
        txtSumOutInst.Text = ShowNumber(totalout)

        ' รวมยอดดอกเบี้ย
        Dim total As Decimal = wIntBala + wIntinc
        ' แสดงผลรวมยอดดอกเบี้ย
        txtTotalOutInst.Text = ShowNumber(total)

        ' รวมยอดดหนี้รวม
        Dim Bala As Decimal = ChkNumber(txtloanbalance.Text)
        'Dim sumout As Decimal = ChkNumber(txtsumout.Text)
        Dim sumtotal As Decimal = Bala + total
        txtTotal.Text = ShowNumber(sumtotal)

    End Sub

    Private Sub txtWadjustAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTotalOutInst.KeyPress, txtOutBalance.KeyPress, txtAccInterest.KeyPress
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

    Private Sub txtCTotal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCTotal.KeyPress, txtCAmt.KeyPress, txtContractLateFee.KeyPress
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

    Private Sub txtCAmt_Leave(sender As Object, e As EventArgs) Handles txtCAmt.Leave
        If txtCAmt.Text <> "" Then
            txtCAmt.Text = ShowNumber(txtCAmt.Text)
        End If

    End Sub

    Private Sub txtCadjustAmt_Leave(sender As Object, e As EventArgs) Handles txtContractLateFee.Leave
        If txtContractLateFee.Text <> "" Then
            txtContractLateFee.Text = ShowNumber(txtContractLateFee.Text)
        End If

    End Sub

    Sub calCAmt()
        If Trim(txtCAmt.Text) <> "" And Trim(txtContractLateFee.Text) <> "" Then
            txtCTotal.Text = ChkNumber(txtCAmt.Text) + ChkNumber(txtContractLateFee.Text)
        Else
            If Trim(txtCAmt.Text) <> "" Then
                txtCTotal.Text = ChkNumber(txtCAmt.Text)
            Else
                txtCTotal.Text = ChkNumber(txtContractLateFee.Text)
            End If
        End If
        txtCTotal.Text = ShowNumber(txtCTotal.Text)
    End Sub


    Private Sub txtCAmt_TextChanged(sender As Object, e As EventArgs) Handles txtCAmt.TextChanged
        calCAmt()
    End Sub

    Private Sub txtCadjustAmt_TextChanged(sender As Object, e As EventArgs) Handles txtContractLateFee.TextChanged
        calCAmt()
    End Sub

    'Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged
    '    If isHandlingDateEvent OrElse isLoadingData Then Exit Sub

    '    Try
    '        isHandlingDateEvent = True
    '        DatePickerYear(dtpDate)
    '    Finally
    '        isHandlingDateEvent = False
    '    End Try
    'End Sub
    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged
        If isLoadingData Then Exit Sub
        DatePickerYear(dtpDate) ' แสดง พ.ศ. อย่างเดียว
    End Sub

    Private Sub dtpDate_CloseUp(sender As Object, e As EventArgs) Handles dtpDate.CloseUp
        RunAfterDateSelected(dtpDate.Value)
    End Sub

    Private Sub RunAfterDateSelected(selectedDate As Date)
        If isHandlingDateEvent OrElse isLoadingData Then Exit Sub

        Try
            isHandlingDateEvent = True

            Dim currentMonth As Date = New Date(Now.Year, Now.Month, 1)
            Dim selectedMonth As Date = New Date(selectedDate.Year, selectedDate.Month, 1)

            ' ทำงานเฉพาะย้อนหลัง
            If selectedMonth >= currentMonth Then Exit Sub

            ' กันทำซ้ำเดือนเดิม
            Dim monthKey As String = selectedMonth.ToString("yyyyMM")
            If monthKey = lastHandledMonth Then Exit Sub
            lastHandledMonth = monthKey

            Dim conId As String = txtConID.Text.Trim()
            If conId = "" Then
                MsgBox("กรุณากรอก ConID", MsgBoxStyle.Information)
                Exit Sub
            End If

            Dim lastPayDate As String =
            selectedDate.ToString("yyyyMMdd", Globalization.CultureInfo.InvariantCulture)

            Dim cSql As String =
            "SELECT MAX(monyear) AS LastMon " &
            "FROM pAppOutstanding " &
            "WHERE MonYear <= '" & lastPayDate & "' " &
            "AND ConID = '" & conId & "'"

            Dim dtL As DataTable = modCommon.GetExecuteDataTable1(cSql)

            If dtL.Rows.Count = 0 OrElse IsDBNull(dtL.Rows(0)("LastMon")) Then
                MsgBox("ไม่พบข้อมูลย้อนหลัง", MsgBoxStyle.Information)
                Exit Sub
            End If

            FrmGenOut.ConID = conId
            FrmGenOut.LastPayDate = lastPayDate

            If FrmGenOut.CalculateAndUpdateLegalOutstanding() Then
                LoadLegalOutstandingData(conId)
            End If

        Finally
            isHandlingDateEvent = False
        End Try
    End Sub

    Private Sub LoadLegalOutstandingData(conId As String)
        ' Query ข้อมูลย้อนหลัง แล้วแสดงผล
        Dim sql As String = "SELECT * FROM TmpLoanBalance WHERE ConID = '" & conId & "'"
        Dim dtRe As DataTable = modCommon.GetExecuteDataTable1(sql)
        If dtRe.Rows.Count = 0 Then Exit Sub

        Dim row As DataRow = dtRe.Rows(0)

        ' แสดงวันที่คำนวณ
        Dim calFromDate As String = chkDBNull(row.Item("CalFromDate")) 'Date
        Dim calToDate As String = chkDBNull(row.Item("CalToDate"))

        txtMonth.Text = GetEndOfMonthThaiAuto(calFromDate) 'Mid(FormatThaiFullDate(calFromDate), 3)
        txtToMonth.Text = FormatThaiFullDate(calToDate) 'Mid(FormatThaiFullDate(calToDate), 3)

        ' แสดงจำนวนงวด
        txtWPeriod.Text = chkDBNull(row.Item("PeriodCost"))

        ' คำนวณ Outstanding รวมดอกเบี้ย
        Dim accruedInterest As Double = ChkNumber(chkDBNull(row.Item("AccruedInterest")))
        Dim outstandingBalance As Double = ChkNumber(chkDBNull(row.Item("OutstandingBalance")))
        Dim sumOutstanding As Double = accruedInterest + outstandingBalance

        ' แสดงข้อมูลตัวเลข
        txtloanbalance.Text = ShowNumber(ChkNumber(row.Item("LoanBalance")))
        txtOutBalance.Text = ShowNumber(outstandingBalance)
        txtAccInterest.Text = ShowNumber(accruedInterest)

        ' แสดงวันที่ LastPayDate
        Dim lastPayDate As Date
        If Date.TryParse(chkDBNull(row.Item("LastPayDate")), lastPayDate) Then
            mindate = FormatThaiFullDate(lastPayDate.ToString("yyyyMMdd"))
        End If

        dtRe.Dispose()
    End Sub

    Private Sub HandleRunDateChanged()
        If Not ValidateRunDate() Then Exit Sub
        CalculateLegalOutstandingByDate()
    End Sub
    Private Function ValidateRunDate() As Boolean
        If MskRunDate.Text.Length = 10 Then
            If chk_Date(MskRunDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่ออกหนังสือ อีกครั้ง", MsgBoxStyle.Information)
                MskRunDate.Focus()
                Return False
            End If
        End If

        Return True
    End Function
    Private Sub CalculateLegalOutstandingByDate()
        Dim lastPayDate As String = dtpDate.Value.ToString("yyyyMMdd", engDateFormat)

        FrmGenOut.ConID = txtConID.Text
        FrmGenOut.LastPayDate = lastPayDate
        FrmGenOut.CalculateAndUpdateLegalOutstanding()
    End Sub

    Private Sub dgvMail_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then

        End If
    End Sub

    Private Sub RefreshGridMail()

        'dgvMail.DataSource = Nothing
        'dgvMail.Refresh()
        'dgvMail.Columns.Clear()
        'cSql = "select '',sysvalue,sysvalue2,sysvalue3,sysdesc3,sysdesc4"
        'cSql += " from mControl where sysdesc1= 'MAIL' and sysdesc2 = 'LEGAL-IN' and sysvalue2 not in ('Head') and sysvalue4='S'  "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'dgvMail.AutoGenerateColumns = True
        'dgvMail.DataSource = dt1
        'dgvMail.ClearSelection()
        'modifyList()
        'dgvMail.AutoGenerateColumns = False

        'Dim img As New DataGridViewImageColumn()
        'Dim inImg As Image = My.Resources.send 'Image.FromFile("")
        'img.Image = inImg
        ''dgvMail.Columns.Add(img)
        'img.HeaderText = "Send Mail"
        'img.Name = "img"
        'dgvMail.Columns.Insert(0, img)

        'Dim btn As New DataGridViewButtonColumn()
        'btn.HeaderText = "Send Mail"
        'btn.Text = "ส่งเมล"
        'btn.Name = "btn_Show"
        'btn.DefaultCellStyle.ForeColor = Color.Blue
        'btn.UseColumnTextForButtonValue = True
        'dgvMail.Columns.Insert(0, btn)
        'dt.Dispose()


    End Sub


    Private Sub txtToMonth_KeyDown(sender As Object, e As KeyEventArgs) Handles txtTotalOutInst.KeyDown, txtWPeriod.KeyDown, txtOutBalance.KeyDown, txtAccInterest.KeyDown, txtToMonth.KeyDown, txtMonth.KeyDown, btnCancel.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtPeriod_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPeriod.KeyDown, txtCTotal.KeyDown, txtCAmt.KeyDown, txtContractLateFee.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub btnAttor_Click(sender As Object, e As EventArgs) Handles btnAttor.Click
        Dim frm As New frmFindData
        frm.GroupID = "FindAttorney"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            cboAttor.SelectedValue = frm.FindId
        End If
    End Sub

    Private Sub btnMediation_Click(sender As Object, e As EventArgs) Handles btnMediation.Click
        ' -----------------------------
        ' กรณี: หนังสือเตือน
        ' -----------------------------

        If MessageBox.Show("คุณต้องการแจ้งไกล่เกลี่ยก่อนฟ้อง " & " ใช่หรือไม่?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then

            ' -----------------------------
            ' Validate วันที่
            ' -----------------------------
            If Not ValidateLetDate() Then Exit Sub
            If dtpDateReceive.Checked = False Then
                MsgBox("กรุณากรอกวันที่รับหนังสือบอกกล่าว", MsgBoxStyle.Information)
                Exit Sub
            End If
            ' =============================
            ' Validate ทนายความ
            ' =============================
            If cboAttor.SelectedIndex = 0 Then
                MsgBox("กรุณาเลือกทนายความผู้รับมอบอำนาจ", MsgBoxStyle.Information)
                cboAttor.Focus()
                Exit Sub
            End If

            ' -----------------------------
            ' เลือกไฟล์ Word Template
            ' -----------------------------
            Dim PathDocWord As String = ""
            PathDocWord = PathDoc & "\ไกล่เกลี่ยก่อนฟ้อง.docx"

            If FileInUse(PathDocWord) Then
                MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                Exit Sub
            End If

            ' -----------------------------
            ' บันทึกข้อมูลลง pCollectionLetters
            ' -----------------------------
            SaveCollectionLetter("M")

            ' =============================
            ' อัปเดตสถานะ SubStatus
            ' =============================
            SubStatus = "L"
            UpdateLoanBalanceStatus(SubStatus)

            ' =============================
            ' Insert ลง pLegalContract ถ้ายังไม่มี -->ขอส่งฟ้อง 
            ' =============================
            Dim ContractType As String = If(ConType = "H", "TH", "M") 'เพื่อเช่าซื้อ
            InsertLegalContractIfNotExist("M")
            ' -----------------------------
            ' กระบวนการหลังบันทึก
            ' -----------------------------
            GetStatus = "M"
            GetLetRpt = 4
            pcontrol()
            LetterReport()

        Else
            Exit Sub
        End If


    End Sub

    Private Sub btnCal_Click(sender As Object, e As EventArgs) Handles btnCal.Click
        If MskRunDate.Text.Length = 10 Then
            If chk_Date(MskRunDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่ออกหนังสือ อีกครั้ง", MsgBoxStyle.Information)
                MskRunDate.Focus()
                Exit Sub
            End If

        End If
        'คำนวณดอกเบี้ยส่วนเพิ่ม
        Dim getdate As String = SaveDateDBEng(MskRunDate.Text)
        Dim enddate As String = dtpDate.Value.ToString("yyyyMMdd", engDateFormat)
        txtintinc.Text = 0

        Dim s As String = dtpDate.Value.ToString("yyyyMMdd", engDateFormat)
        ' แปลง yyyymmdd → Date
        Dim Getstatus As Date = Date.ParseExact(s, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture)
        Dim GetEnd As Date = Date.ParseExact(getdate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture)
        Dim isDay As Integer = 0
        Dim dtediff As Integer = DateDiff("d", Getstatus, GetEnd)

        cSql = "select top 1 * from pAppIntCalulate where ConID='" & txtConID.Text.Trim & "' AND CalDate = '" & (enddate) & "' order by CalDate" ' AND  CalDate <='" & getdate & "'"
        Dim dtG = modCommon.GetExecuteDataTable1(cSql)
        If dtG.Rows.Count > 0 Then
            Dim val As Decimal = If(IsDBNull(dtG.Rows(0).Item("intinc")), 0D, CDec(dtG.Rows(0).Item("intinc")))

            txtintinc.Text = ShowNumber((val * dtediff))

        End If
        calwAmt()
    End Sub

    Private Sub txtsumout_TextChanged(sender As Object, e As EventArgs) Handles txtSumOutInst.TextChanged
        calwAmt()
    End Sub

    Private Sub txtWTotal_TextChanged(sender As Object, e As EventArgs) Handles txtTotalOutInst.TextChanged
        calwAmt()
    End Sub
    ''===========================================================
    'Aฟังก์ชันโหลด Template ตามประเภทสัญญา / Letter
    Private Function GetTemplatePath(letterType As Integer, ConType As String) As String
        Dim currentRole As String = GetSaveAddrType()
        Select Case letterType
            Case 1 ' Letter1
                If rdois_guarantor.Checked Then
                    Return PathDoc & "\หนังสือเตือนผู้คำประกัน.docx"
                Else
                    If ConType = "H" Then
                        Return PathDoc & "\หนังสือเตือนเช่าชื้อ.docx"
                    ElseIf ConType = "R" Then
                        Return PathDoc & "\แจ้งสัญญาครบกำหนด.docx"
                    Else
                        Return PathDoc & "\หนังสือเตือน ครั้งที่ 1.docx"
                    End If
                End If


            Case 2 ' Letter2
                If rdois_guarantor.Checked Then
                    Return PathDoc & "\หนังสือแจ้งแก้ไขหนี้ผู้ค้ำประกัน.docx"
                Else
                    If ConType = "H" Then
                        Return PathDoc & "\หนังสือแก้ไขเหตุแห่งการผิดสัญญา.docx"
                    Else
                        Return PathDoc & "\หนังสือให้แก้ไขหนี้.docx"
                    End If
                End If

            Case 3 ' Letter3
                If ConType = "H" Then
                    Return PathDoc & "\หนังสือขอให้ขนย้ายทรัพย์สินและบริวารออกจากที่ตั้งทรัพย์.docx"
                ElseIf ConType = "R" Then
                    Return PathDoc & "\แจ้งให้ขนย้ายทรัพย์สินออกจากทรัพย์.docx"
                Else
                    If currentRole = "M" Then
                        Return PathDoc & "\หนังสือบอกกล่าวบังคับจำนอง2.docx"
                    Else
                        Return PathDoc & "\หนังสือบอกกล่าวบังคับจำนอง.docx"
                    End If
                End If
            Case 4
                If rdois_guarantor.Checked Then
                    Return PathDoc & "\ไกล่เกลี่ยก่อนฟ้องผู้ค้ำประกัน.docx"
                Else
                    Return PathDoc & "\ไกล่เกลี่ยก่อนฟ้อง.docx"
                End If

        End Select
        Return ""
    End Function
    'B: โหลดข้อมูลหลักของสัญญา pLoanBalance 
    Private Function LoadContractInfo(ConID As String) As DataTable
        Dim sql As String =
        "SELECT B.ConID, C.LetTranDate, C.LetDebtDate, C.NotisDate,c.CancelDate,c.MediationDate,B.StartDate, B.ConCIFNo, " &
        "B.LoanAmount, B.LoanBalance, B.LoanMonth, B.PeriodAmount, B.DefaultInterest, " &
        "B.OutstandingBalance, B.InterestRate, B.PeriodCost, B.OverdueDays, B.LastPayDate, " &
        "B.DefaultDate, B.CalFromDate, B.CalToDate " &
        "FROM pLoanBalance B LEFT JOIN pCollectionletters C ON B.ConID = C.ConID " &
        "WHERE B.ConID='" & ConID & "'"

        Return modCommon.GetExecuteDataTable1(sql)
    End Function

    'C ฟังก์ชันสร้าง dtTableJ (ใช้ร่วมกันได้ทั้ง 3 Letter)
    Private Function BuildCollateralTable(ConID As String) As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("AddMortgage")
        dt.Columns.Add("DeedNo")
        dt.Columns.Add("SubDistrict")
        dt.Columns.Add("District")
        dt.Columns.Add("Province")
        dt.Columns.Add("Land")
        dt.Columns.Add("Type")

        Dim sql As String =
        "SELECT ConID, CollType, CIFNo, HolderCIF, DeedNo, CollNo,
                CASE CollType WHEN 'C' THEN 'ห้องชุด' WHEN 'L' THEN 'ที่ดิน' END AS type,
                CASE CollType WHEN 'C' THEN 'ห้องชุด' WHEN 'L' THEN 'โฉนด' END AS category,
                CASE CollType WHEN 'M' THEN 'จำนอง' WHEN 'S' THEN 'จำนองเพิ่ม' END AS JType,
                CASE CollType 
                    WHEN 'C' THEN 
                        'เลขที่ ' + RoomNo + ' ชื่ออาคารชุด ' + CondoName +
                        ' ทะเบียนอาคารชุดเลขที่ ' + RegistNo +
                        ' เนื้อที่ประมาณ ' + CONVERT(NVARCHAR(20), Area) + 
                        ' ตารางเมตร ตำบล' + Tambol + 
                        ' อำเภอ' + Aumphur +
                        ' จังหวัด' + Province 
                END AS room,
                CollType AS TypeName
         FROM View_AppCollateral 
         WHERE ConID='" & ConID & "'"

        Dim raw As DataTable = modCommon.GetExecuteDataTable1(sql)
        If raw.Rows.Count = 0 Then Return dt

        For Each r As DataRow In raw.Rows

            Dim nr As DataRow = dt.NewRow()

            Dim collType As String = chkDBNull(r("type")) ' ห้องชุด / ที่ดิน

            If collType = "ห้องชุด" Then
                ' ------- กรณีห้องชุด (คอนโด) -------
                nr("AddMortgage") = chkDBNull(r("JType"))
                nr("DeedNo") = chkDBNull(r("DeedNo"))
                nr("SubDistrict") = chkDBNull(r("room"))   ' full description
                nr("District") = ""
                nr("Province") = ""
                nr("Land") = chkDBNull(r("TypeName"))      ' C
                nr("Type") = chkDBNull(r("category"))      ' ห้องชุด

            Else
                ' ------- กรณีที่ดิน -------
                nr("AddMortgage") = chkDBNull(r("JType"))
                nr("DeedNo") = chkDBNull(r("DeedNo"))
                nr("SubDistrict") = chkDBNull(r("room"))
                nr("District") = ""
                nr("Province") = ""
                nr("Land") = chkDBNull(r("TypeName"))      ' L
                nr("Type") = chkDBNull(r("category"))      ' โฉนด
            End If

            dt.Rows.Add(nr)
        Next

        Return dt
    End Function
    Private Function GetCollateralData(ByVal CustID As String) As DataTable
        Dim dt As New DataTable
        Dim sql As String = "
        SELECT *
        FROM vw_LgCollateralDetail
        WHERE CIFNo = '" & CustID & "'"

        dt = modCommon.GetExecuteDataTable1(sql)
        Return dt
    End Function
    'Function D: สร้างชื่อไฟล์อัตโนมัติ
    Private Function BuildOutputDocName(letterType As Integer, ConID As String, letterNo As String, conType As String) As String
        Dim AddrType As String = GetAddrType()
        AddrType = AddrType.Replace("/", "")
        Dim id As String = ConID.Replace("/", "")

        Select Case letterType
            Case 1
                Select Case conType
                    Case "H"
                        Return $"หนังสือเตือนค้างชำระ ครั้งที่ {letterNo} {id}-{AddrType}.docx"
                    Case "R"
                        Return $"แจ้งสัญญาครบกำหนด ครั้งที่ {letterNo} {id}-{AddrType}.docx"
                    Case Else
                        Return $"หนังสือเตือน ครั้งที่ {letterNo} {id}-{AddrType}.docx"
                End Select

            Case 2
                If Trim(conType) <> "H" Then
                    Return $"หนังสือให้แก้ไขหนี้ {id}.docx"
                Else
                    Return $"หนังสือขอให้ขนย้ายทรัพย์สินและบริวารออกจากที่ตั้งทรัพย์ {id}-{AddrType}.docx"
                End If
            Case 3 ' Letter3
                If conType = "H" Then
                    Return $"หนังสือขอให้ขนย้ายทรัพย์สินและบริวารออกจากที่ตั้งทรัพย์ {id}-{AddrType}.docx"
                ElseIf conType = "R" Then
                    Return $"แจ้งให้ขนย้ายทรัพย์สินออกจากทรัพย์ {id}-{AddrType}.docx"
                Else
                    Return $"หนังสือบอกกล่าวบังคับจำนอง {id}-{AddrType}.docx"
                End If
            Case 4
                Return $"ไกล่เกลี่ยก่อนฟ้อง {id}-{AddrType}.docx"
            Case Else
                ' กรณี letterType อื่น ๆ
                Return $"เอกสาร {id}-{AddrType}.docx"
        End Select
    End Function


    'ฟังก์ชันสร้างชื่อไฟล์ผลลัพธ์
    Private Function NormalizeConID(ConID As String) As String
        Return ConID.Replace("/", "")
    End Function

    Public Function GetSignDate(ConID As String, dt1 As DataTable) As String
        Dim cSql As String
        Dim dtEdate As DataTable
        Dim result As String = ""

        '--- ดึงวันเซ็นสัญญา ---'
        cSql = "SELECT CONVERT(char(10), max(ConSignDate),112) SignDate 
            FROM pAppContract 
            WHERE ConID ='" & Trim(ConID) & "'"

        dtEdate = modCommon.GetExecuteDataTable1(cSql)

        If dtEdate.Rows.Count > 0 Then
            Dim rawDate = Trim(chkDBNull(dtEdate.Rows(0).Item("SignDate")))
            If rawDate <> "" Then
                result = FormatThaiFullDate(rawDate)
            Else
                result = FormatThaiFullDate(chkDBNull(dt1.Rows(0).Item("StartDate")))
            End If
        End If

        dtEdate.Dispose()
        Return result
    End Function
    Public Function GetSignDate(ConID As String) As String
        Dim cSql As String
        Dim dtEdate As DataTable
        Dim result As String = ""

        ' โหลดข้อมูลสัญญา (แทน dt1)
        Dim dtLoanBalance As DataTable = LoadContractInfo(ConID)

        '--- ดึงวันเซ็นสัญญา ---'
        cSql = "SELECT CONVERT(char(10), max(ConSignDate),112) SignDate 
            FROM pAppContract 
            WHERE ConID ='" & Trim(ConID) & "'"

        dtEdate = modCommon.GetExecuteDataTable1(cSql)

        If dtEdate.Rows.Count > 0 Then
            Dim rawDate = Trim(chkDBNull(dtEdate.Rows(0).Item("SignDate")))

            If rawDate <> "" Then
                result = FormatThaiFullDate(rawDate)
            Else
                result = FormatThaiFullDate(chkDBNull(dtLoanBalance.Rows(0).Item("StartDate")))
            End If
        End If

        dtEdate.Dispose()
        Return result
    End Function
    Public Function GetSignDateYear(ConID As String) As String
        Dim cSql As String
        Dim dtEdate As DataTable
        Dim result As String = ""

        ' โหลดข้อมูลสัญญา (แทน dt1)
        Dim dtLoanBalance As DataTable = LoadContractInfo(ConID)

        '--- ดึงวันเซ็นสัญญา ---'
        cSql = "SELECT CONVERT(char(10), max(ConSignDate),112) SignDate 
            FROM pAppContract 
            WHERE ConID ='" & Trim(ConID) & "'"

        dtEdate = modCommon.GetExecuteDataTable1(cSql)

        If dtEdate.Rows.Count > 0 Then
            Dim rawDate = Trim(chkDBNull(dtEdate.Rows(0).Item("SignDate")))

            If rawDate <> "" Then
                result = GetThaiYear(rawDate)
            Else
                result = GetThaiYear(chkDBNull(dtLoanBalance.Rows(0).Item("StartDate")))
            End If
        End If

        dtEdate.Dispose()
        Return result
    End Function
    Public Function GetTimeDate(ConID As String) As String
        Dim cSql As String
        Dim dtDate As DataTable
        Dim dtEdate As DataTable
        Dim result As String = ""

        ' โหลดข้อมูลสัญญา (แทน dt1)
        Dim dtLoanBalance As DataTable = LoadContractInfo(ConID)

        '--- หา max(CalDate) ---'
        cSql = "SELECT max(CalDate) Cdate 
            FROM pAppIntCalulate 
            WHERE ConID ='" & Trim(ConID) & "'"

        dtDate = modCommon.GetExecuteDataTable1(cSql)

        If dtDate.Rows.Count > 0 Then

            Dim rawCalDate = Trim(chkDBNull(dtDate.Rows(0).Item("Cdate")))

            If rawCalDate <> "" Then
                result = FormatThaiFullDate(rawCalDate)

            Else
                '--- หา ExpiryDate ถ้าไม่พบ Cdate ---'
                cSql = "SELECT CONVERT(char(10), max(ExpiryDate),112) Edate 
                    FROM pAppContract 
                    WHERE ConID ='" & Trim(ConID) & "'"

                dtEdate = modCommon.GetExecuteDataTable1(cSql)

                If dtEdate.Rows.Count > 0 Then
                    Dim rawExp = Trim(chkDBNull(dtEdate.Rows(0).Item("Edate")))
                    If rawExp <> "" Then
                        result = FormatThaiFullDate(rawExp)
                    Else
                        result = FormatThaiFullDate(Now.ToString("yyyyMMdd", engDateFormat))
                    End If
                End If

                dtEdate.Dispose()
            End If
        End If

        dtDate.Dispose()
        Return result
    End Function
    Public Function GetTimeDateYear(ConID As String) As String
        Dim cSql As String
        Dim dtDate As DataTable
        Dim dtEdate As DataTable
        Dim result As String = ""

        ' โหลดข้อมูลสัญญา (แทน dt1)
        Dim dtLoanBalance As DataTable = LoadContractInfo(ConID)

        '--- หา max(CalDate) ---'
        cSql = "SELECT max(CalDate) Cdate 
            FROM pAppIntCalulate 
            WHERE ConID ='" & Trim(ConID) & "'"

        dtDate = modCommon.GetExecuteDataTable1(cSql)

        If dtDate.Rows.Count > 0 Then

            Dim rawCalDate = Trim(chkDBNull(dtDate.Rows(0).Item("Cdate")))

            If rawCalDate <> "" Then
                result = GetThaiYear(rawCalDate)

            Else
                '--- หา ExpiryDate ถ้าไม่พบ Cdate ---'
                cSql = "SELECT CONVERT(char(10), max(ExpiryDate),112) Edate 
                    FROM pAppContract 
                    WHERE ConID ='" & Trim(ConID) & "'"

                dtEdate = modCommon.GetExecuteDataTable1(cSql)

                If dtEdate.Rows.Count > 0 Then
                    Dim rawExp = Trim(chkDBNull(dtEdate.Rows(0).Item("Edate")))
                    If rawExp <> "" Then
                        result = GetThaiYear(rawExp)
                    Else
                        result = GetThaiYear(Now.ToString("yyyyMMdd", engDateFormat))
                    End If
                End If

                dtEdate.Dispose()
            End If
        End If

        dtDate.Dispose()
        Return result
    End Function
    Private Function GetAddrType() As String
        If rdois_borrower.Checked Then
            Return "ผู้กู้"
        ElseIf rdois_bor_mor.Checked Then
            Return "ผู้กู้ /ผู้จำนอง"
        ElseIf rdois_mortgagor.Checked Then
            Return "ผู้จำนอง"
        ElseIf rdois_guarantor.Checked Then
            Return "ผู้ค้ำประกัน"
        End If
        Return ""
    End Function
    Private Function GetNameType() As String
        If rdois_borrower.Checked Then
            Return personal1
        ElseIf rdois_bor_mor.Checked Then
            Return If(GetBor_Mor = "", Getmortgagor, GetBor_Mor) 'personal1
        ElseIf rdois_mortgagor.Checked Then
            Return txtmortgagor_name.Text.Trim
        ElseIf rdois_guarantor.Checked Then
            Return txtguarantor_name.Text.Trim
        End If
        Return personal1
    End Function
    ' ฟังก์ชันดึงวันสิ้นสุดสัญญา และแปลงรูปแบบวันที่
    Public Function GetExpiryDateFormatted(ByVal contractId As String) As String
        Dim sqlQuery As String
        Dim dataResult As DataTable
        Dim rawDate As String = ""
        Dim formattedDate As String = ""

        Try
            sqlQuery = "SELECT CONVERT(varchar(8), ExpiryDate, 112) AS caldate " &
                   "FROM pAppContract WHERE ConID = '" & contractId.Trim() & "' "
            dataResult = modCommon.GetExecuteDataTable1(sqlQuery)
            If dataResult IsNot Nothing AndAlso dataResult.Rows.Count > 0 Then
                rawDate = chkDBNull(dataResult.Rows(0)("caldate"))

                If rawDate <> "" Then
                    formattedDate = FormatThaiFullDate(rawDate)
                End If

            End If

        Catch ex As Exception
            formattedDate = ""
        End Try

        Return formattedDate
    End Function
    Public Function GetExpiryDateFormattedY(ByVal contractId As String) As String
        Dim sqlQuery As String
        Dim dataResult As DataTable
        Dim rawDate As String = ""
        Dim formattedDate As String = ""

        Try
            sqlQuery = "SELECT CONVERT(varchar(8), ExpiryDate, 112) AS caldate " &
                   "FROM pAppContract WHERE ConID = '" & contractId.Trim() & "' "
            dataResult = modCommon.GetExecuteDataTable1(sqlQuery)
            If dataResult IsNot Nothing AndAlso dataResult.Rows.Count > 0 Then
                rawDate = chkDBNull(dataResult.Rows(0)("caldate"))

                If rawDate <> "" Then
                    formattedDate = GetThaiYear(rawDate)
                End If

            End If

        Catch ex As Exception
            formattedDate = ""
        End Try

        Return formattedDate
    End Function
    Private Function GetTop3Names(dt As DataTable) As String()
        Dim list = {"", "", ""}
        If dt Is Nothing Then Return list

        For i = 0 To Math.Min(dt.Rows.Count - 1, 2)
            list(i) = chkDBNull(dt.Rows(i)("Name"))
        Next

        Return list
        'รวมทุกชื่อเป็นข้อความเดียว
        'If dt Is Nothing Then Return ""

        'Dim names = dt.AsEnumerable().
        '    Select(Function(r) chkDBNull(r("Name"))).
        '    ToArray()

        'Return String.Join(", ", names)

    End Function
    Private Function BuildCollateralString(dt As DataTable) As String
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then Return ""

        Dim tmp As New List(Of String)
        For Each r As DataRow In dt.Rows
            tmp.Add(chkDBNull(r("Type")) & " " & chkDBNull(r("SubDistrict")))
        Next
        Return String.Join(" , ", tmp)
    End Function
    Function GetMLRText(conID As String, Optional returnFullText As Boolean = False) As String
        Dim cSql As String
        Dim dt As DataTable
        Dim SAppID As String = ""

        '1) หา AppID จาก Contract
        cSql = "SELECT AppID FROM pAppContract WHERE ConID='" & conID.Trim() & "'"
        dt = modCommon.GetExecuteDataTable1(cSql)
        If dt.Rows.Count = 0 Then Return ""

        SAppID = dt.Rows(0)("AppID").ToString()

        '2) Load rate ตาม AppID
        cSql = "SELECT * FROM pAppInterestRate WHERE AppID='" & SAppID & "' ORDER BY SeqNo"
        dt = modCommon.GetExecuteDataTable1(cSql)
        If dt.Rows.Count = 0 Then Return ""

        Dim rateType As String = chkDBNull(dt.Rows(0)("RateType"))
        Dim baseRate As Double = ChkNumber(dt.Rows(0)("BaseIntRate"))
        Dim spread As Double = ChkNumber(dt.Rows(0)("Spread"))
        Dim intRate As Double = ChkNumber(dt.Rows(0)("IntRate"))

        '3) ถ้าไม่ใช่ MLR → return ดอกเบี้ยปกติ
        If rateType <> "MLR" Then
            Return intRate.ToString()
        End If

        '======================
        ' รูปแบบสั้น : MLR / MLR + x
        '======================
        If Not returnFullText Then
            If spread < 0 Then
                Return "MLR - " & Math.Abs(spread)
            ElseIf spread > 0 Then
                Return "MLR + " & spread
            Else
                Return "MLR"
            End If
        End If

        '======================
        ' รูปแบบข้อความเต็ม
        '======================
        Dim result As String = "ขณะทำสัญญากู้ยืมเงิน " & rateType & " อยู่ที่อัตราร้อยละ " & baseRate
        result &= " ต่อปี"

        Return result
    End Function
    Function GetDrawdownEventDateThai(conID As String) As String
        Dim cSql As String
        Dim dt As DataTable

        cSql = "SELECT EventDate " &
           "FROM pAppDrawdown " &
           "WHERE ConID='" & conID.Trim() & "' " &
           "AND SeqNo='1'"

        dt = modCommon.GetExecuteDataTable1(cSql)

        If dt.Rows.Count = 0 OrElse IsDBNull(dt.Rows(0)("EventDate")) Then
            Return ""
        End If

        Dim eventDate As Date = CDate(dt.Rows(0)("EventDate"))
        Return FormatThaiFullDate(eventDate.ToString("yyyy-MM-dd", engDateFormat))
    End Function
    Function GetRedeemed(CIFNo As String) As String
        Dim cSql As String
        Dim dt As DataTable
        Dim result As New List(Of String)

        cSql = "
            SELECT ConfirmRedeemDate,
                   CASE b.CollType 
	                    WHEN 'C' THEN 'ห้องชุด ' + ISNULL(RoomNo,'') 
	                    WHEN 'L' THEN 'ที่ดิน ' + ISNULL(DeedNo,'') 
                   END AS type
            FROM pCollatMain a
            LEFT JOIN View_CollateralwithOther b ON a.CIFNo = b.CIFNo 
            WHERE a.CIFNo = '" & CIFNo.Trim() & "'
              AND ConfirmRedeemDate IS NOT NULL
        "
        dt = modCommon.GetExecuteDataTable1(cSql)
        If dt.Rows.Count = 0 Then
            Return ""
        End If
        For Each row As DataRow In dt.Rows
            If Not IsDBNull(row("ConfirmRedeemDate")) Then
                Dim eventDate As Date = CDate(row("ConfirmRedeemDate"))
                Dim getDate As String = FormatThaiFullDate(
                eventDate.ToString("yyyy-MM-dd", engDateFormat)
            )
                result.Add(row("type").ToString() & " เมื่อวันที่ " & getDate)
            End If
        Next
        If result.Count = 0 Then
            Return ""
        End If

        Return "และได้ไถ่ถอนจำนอง" & String.Join(", ", result)
    End Function
    Private Sub GenerateLetterDocument()

        Dim conID As String = txtConID.Text.Trim()
        Dim template As String = GetTemplatePath(GetLetRpt, ConType)

        '================ โหลดข้อมูล =================
        Dim dtLoan As DataTable = LoadContractInfo(conID)
        If dtLoan Is Nothing OrElse dtLoan.Rows.Count = 0 Then
            MsgBox("ไม่พบข้อมูลสัญญา", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If FileHelper.FileInUse(template) Then
            MsgBox("ไฟล์กำลังถูกใช้งาน กรุณาปิดไฟล์ก่อน")
            Process.Start(template)
            Exit Sub
        End If

        Dim row As DataRow = dtLoan.Rows(0)
        Dim dtCollateral As DataTable = GetCollateralData(custid)

        '================ เตรียมข้อมูลหลัก =================
        Dim persons() As String = GetTop3Names(dtTable)
        Dim loanAmt As Double = chkDBNull(row("LoanAmount"))
        Dim totalAmt As Double = chkDBNull(txtTotal.Text)

        Dim merge As New Dictionary(Of String, Object) From {
        {"No", txtnumber.Text},
        {"TranDate", FormatThaiFullDate(SaveDateDBEng(MskRunDate.Text))},
        {"ConID", conID},
        {"ContractName", persons(0)},
        {"First_Name", persons(0)},
        {"First_Name2", persons(1)},
        {"First_Name3", persons(2)},
        {"LoanAmount", ShowNumber(loanAmt)},
        {"Text", GetAmtThaiWord(loanAmt)},
        {"Interest", GetMLRText(conID)},
        {"LoanMonth", chkDBNull(row("LoanMonth"))},
        {"Bank", txtbank.Text},
        {"BookName", txtbookbank.Text},
        {"Branch", txtBranch.Text},
        {"AccountNumber", txtAccountNo.Text},
        {"BorrowName", BuildBorrowName()},
        {"AddMortgage", BuildCollateralText(dtCollateral)}
    }

        '================ ค่าเฉพาะแต่ละแบบจดหมาย =================
        Select Case GetLetRpt
            Case 1
                merge("ExprilyDate") = GetExpiryDateFormatted(conID)
                merge("SumTotal") = ShowNumber(totalAmt)
                merge("Text3") = GetAmtThaiWord(totalAmt)

            Case 2
                merge("Paydate") = FormatThaiFullDate(SaveDateDBEng(MskRunDate.Text))
                merge("LoanBalance") = ShowNumber(txtloanbalance.Text)

            Case 3
                merge("NoticeDate") = If(IsDBNull(row("NotisDate")), "", FormatThaiFullDate(row("NotisDate")))
                merge("isRedeemed") = GetRedeemed(custid)

            Case 4
                merge("DateReceive") = DateReceive
        End Select

        '================ สร้างเอกสาร (ผู้กู้หลัก) =================
        CreateLetter(template, conID, BuildOutputDocName(GetLetRpt, conID, LetterNo, ConType), merge)

        '================ ผู้กู้ร่วม =================
        For Each borrower In GetBorrowerList()
            Dim data = New Dictionary(Of String, Object)(merge)
            data("First_Name") = borrower
            data("ContractName") = borrower
            data("BorrowName") = BuildBorrowName(borrower)

            CreateLetter(template, conID,
                     $"{merge("No")} {borrower}.docx",
                     data)
        Next

        '================ อัปเดตเลขหนังสือ =================
        Dim yearThai As String = (Now.Year + 543).ToString()
        txtnumber.Text = GenLEGALNo("LETTER", yearThai)
        GenSaveNo("LETTER", yearThai)

    End Sub
    Private Sub CreateLetter(template As String, conID As String, docName As String, data As Dictionary(Of String, Object))

        Dim id As String = conID.Replace("/", "")
        saveFileLetter(id, docName)

        Using doc As New WordDocument(template)
            doc.MailMerge.Execute(
            data.Keys.ToArray(),
            data.Values.Select(Function(x) x.ToString()).ToArray()
        )

            For Each s In doc.Sections
                For Each p In s.Paragraphs
                    For Each t In p.ChildEntities.OfType(Of WTextRange)
                        t.CharacterFormat.FontName = "Cordia New"
                        t.CharacterFormat.FontSize = 14.5F
                    Next
                Next
            Next

            Dim outFile = Path.Combine(Docp, id, docName)
            If FileHelper.PrepareFileForSave(Docp, id, docName) Then
                doc.Save(outFile)
                Process.Start(outFile)
            End If
        End Using

    End Sub
    Private Function BuildCollateralText(dt As DataTable) As String
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then Return ""
        Return String.Join(Environment.NewLine,
        dt.AsEnumerable().
        Select(Function(r) $"{r("AppName")}{r("CDetail")}{r("LDetail")}{r("SDetail")}"))
    End Function
    Private Function GetBorrowerList() As List(Of String)
        If rdois_borrower.Checked Then Return GetcoBorrower
        If rdois_mortgagor.Checked Then Return GetMortgagoInfo
        If rdois_guarantor.Checked Then Return GetGuarantorInfo
        Return New List(Of String)
    End Function
    Private Function BuildBorrowName(Optional currentBorrower As String = "") As String

        ' ชื่อผู้กู้หลัก
        Dim mainName As String = GetNameType()

        ' รายชื่อผู้เกี่ยวข้องทั้งหมด
        Dim names As New List(Of String)

        If rdois_borrower.Checked Then
            names = GetcoBorrower.ToList()

        ElseIf rdois_mortgagor.Checked Then
            names = GetMortgagoInfo.ToList()

        ElseIf rdois_guarantor.Checked Then
            names = GetGuarantorInfo.ToList()
        End If

        ' ตัดชื่อว่าง + ชื่อปัจจุบันออก (กรณีออกจดหมายให้รายบุคคล)
        names = names.
        Where(Function(x) Not String.IsNullOrWhiteSpace(x) AndAlso x <> currentBorrower).
        ToList()

        ' ไม่มีชื่อร่วม
        If names.Count = 0 Then
            Return If(GetOldBorrowName = "ได้ร่วมกับ", "", GetOldBorrowName)
        End If

        ' มีชื่อร่วม
        Return "ได้ร่วมกับ" & mainName & " และ " & String.Join(", ", names)

    End Function


    Private Sub LetterReport()

        '==============================
        ' โหลดข้อมูลพื้นฐาน
        '==============================
        Dim conID As String = Trim(txtConID.Text)
        Dim template As String = GetTemplatePath(GetLetRpt, ConType)
        Dim dtLoan As DataTable = LoadContractInfo(conID)
        Dim dtCol As DataTable = BuildCollateralTable(conID)
        Dim dtCollateral As DataTable = GetCollateralData(custid)
        Dim docName As String = BuildOutputDocName(GetLetRpt, conID, LetterNo, ConType)
        HPtype()


        '==============================
        ' ตรวจสอบข้อมูล
        '==============================
        If dtLoan Is Nothing OrElse dtLoan.Rows.Count = 0 Then
            MsgBox("ไม่พบข้อมูลสัญญา", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        Dim row As DataRow = dtLoan.Rows(0)

        Dim vNoticeDate As String = If(
            IsDBNull(row("NotisDate")),
            "",
            FormatThaiFullDate(row("NotisDate"))
        )



        If FileHelper.FileInUse(template) Then
            MsgBox("ไฟล์กำลังถูกใช้งาน กรุณาปิดไฟล์ก่อน", MsgBoxStyle.Information)
            Process.Start(template)
            Exit Sub
        End If



        '==============================
        ' เตรียมข้อมูลบุคคล (3 คน)
        '==============================
        Dim personal() As String = GetTop3Names(dtTable)

        '==============================
        ' เก็บค่าที่ใช้ใน MailMerge
        '==============================
        Dim vNo As String = txtnumber.Text
        Dim vNo1 As String = ""
        Dim vNo3 As String = ""

        Dim vTranDate As String = FormatThaiFullDate(SaveDateDBEng(MskRunDate.Text)) 'row("LetTranDate")
        '======Bank========
        Dim vBank As String = txtbank.Text
        Dim vBookBank As String = txtbookbank.Text
        Dim vType As String = txtType.Text
        Dim vBranch As String = txtBranch.Text
        Dim vAccountNo As String = txtAccountNo.Text

        '==============
        Dim ContractName As String = personal1
        Dim vPer1 As String = personal(0)
        vPer1 = GetNameType()

        Dim vPer2 As String = personal(1)
        Dim vPer3 As String = personal(2)

        Dim vConID As String = conID
        Dim vSignDate As String = GetSignDate(conID)
        Dim vSignDateYear As String = GetSignDateYear(conID)

        GetPRFlag = GetSaveAddrType()

        If rdois_bor_mor.Checked Then
            Dim parts As List(Of String) = GetcoBorrower.ToList() ' ← clone

            Dim filteredParts = parts.Where(Function(x) x <> GetBor_Mor AndAlso Not String.IsNullOrWhiteSpace(x)).ToList()

            BorrowName = If(filteredParts.Any(), "ได้ร่วมกับ" & ContractName & String.Join(", ", filteredParts), "")
            ContractName = vPer1
            'ElseIf rdois_mortgagor.Checked Then
            '    ContractName = vPer1
        Else
            BorrowName = If(GetOldBorrowName = "ได้ร่วมกับ", "", GetOldBorrowName)
        End If

        Dim loanAmount As Double = chkDBNull(row("LoanAmount"))
        Dim vLoanAmount As String = ShowNumber(loanAmount)
        Dim vLoanAmountText As String = GetAmtThaiWord(loanAmount)

        Dim vInterest As String = chkDBNull(row("InterestRate"))
        Dim vLoanMonth As String = chkDBNull(row("LoanMonth"))
        Dim vPeriodAmount As String = ShowNumber(row("PeriodAmount"))

        Dim vCalFromDate As String = GetEndOfMonthThai(row("CalFromDate"))
        Dim vCalToDate As String = GetEndOfMonthThai(row("CalToDate"))
        Dim vPeriodCost As String = Trim(txtWPeriod.Text)

        Dim sumOutInst As Double = chkDBNull(txtSumOutInst.Text)
        Dim vSumOutInst As String = ShowNumber(sumOutInst)
        Dim vSumOutInstText As String = GetAmtThaiWord(sumOutInst)

        Dim accInt As Double = chkDBNull(txtAccInterest.Text)
        Dim totalInst As Double = chkDBNull(txtTotalOutInst.Text)

        Dim vTotalOutInst As String = ShowNumber(totalInst)
        Dim vTotalOutInstText As String = GetAmtThaiWord(totalInst)

        Dim Gtotal As Double = If(ConType = "H", txtCompoundAmt.Text, chkDBNull(txtTotal.Text))
        Dim vTotal As String = ShowNumber(Gtotal)
        Dim vTotalText As String = GetAmtThaiWord(Gtotal)

        Dim loanbalance As Double = chkDBNull(txtloanbalance.Text)
        Dim vLoanbalance As String = ShowNumber(loanbalance)
        Dim vLoanbalanceText As String = GetAmtThaiWord(loanbalance)

        Dim ContLateFee As Double = chkDBNull(If(txtContractLateFee.Text = "", 0, txtContractLateFee.Text))
        Dim vContLateFee As String = ShowNumber(ContLateFee)
        Dim vContLateFeeText As String = GetAmtThaiWord(ContLateFee)

        Dim HPGrandTotal As Double = sumOutInst + ContLateFee
        Dim vHPGrandTotal As Double = ShowNumber(HPGrandTotal)
        Dim vHPGrandTotalText As String = GetAmtThaiWord(HPGrandTotal)


        Dim vLastPayDate As String = mindate
        Dim vAddAt As String = letAddAt
        Dim vTimeDate As String = GetTimeDate(conID)

        Dim vMonthBF As String = monthBF
        Dim vAttor As String = cboAttor.Text
        If GetLetRpt = 1 Then 'OrElse ConType = "P"
            Dim result As String = If(ConType = "R", txtDirector.Text, vAttor)
            vAttor = result
        End If


        Dim vAddr As String = ""
        Dim vConType As String = ""

        If dtTableJ IsNot Nothing AndAlso dtTableJ.Rows.Count > 0 Then
            vConType = chkDBNull(dtTableJ.Rows(0)("Type"))
            'vAddr = chkDBNull(dtTableJ.Rows(0)("Type")) & " " &
            '    chkDBNull(dtTableJ.Rows(0)("SubDistrict"))
        End If

        Dim vAddrType As String = ""
        vAddrType = GetAddrType()
        Dim vExpiryDate As String = GetExpiryDateFormatted(conID)
        Dim vExpiryDateY As String = GetExpiryDateFormattedY(conID)
        'Dim vRTypeAddr As String = BuildCollateralString(dtCol)

        Dim vRTypeAddr As String = ""
        Dim vPayDate As String = FormatThaiFullDate(SaveDateDBEng(MskRunDate.Text))
        Dim vMLR As String = GetMLRText(txtConID.Text)
        Dim vMLRText As String = GetMLRText(txtConID.Text, True)
        Dim vDrwDate As String = GetDrawdownEventDateThai(txtConID.Text)
        Dim vHAgreement As String = "และท่านได้ทำบันทึกข้อตกลงแก้ไขเพิ่มเติมสัญญาเช่าซื้อ"
        Dim vAgreement As String = vHAgreement & ""
        Dim vRedeemed As String = GetRedeemed(custid)

        'Dim fNames As String()
        'Dim fValues As String()
        Dim fNames As New List(Of String)
        Dim fValues As New List(Of Object)

        'รายละเอียดหลักประกัน  
        If dtCollateral IsNot Nothing AndAlso dtCollateral.Rows.Count > 0 Then
            Dim GRTypeAddr As New System.Text.StringBuilder()
            Dim i As Integer = 1   ' ตัวแปรลำดับ
            Dim rowCount As Integer = dtCollateral.Rows.Count

            For Each dr As DataRow In dtCollateral.Rows
                Dim appName As String = If(IsDBNull(dr("AppName")), "", dr("AppName").ToString())
                Dim cDetial As String = If(IsDBNull(dr("CDetail")), "", dr("CDetail").ToString())
                Dim LDetial As String = If(IsDBNull(dr("LDetail")), "", dr("LDetail").ToString())
                Dim sDetial As String = If(IsDBNull(dr("SDetail")), "", dr("SDetail").ToString())
                Dim line As String
                ' รวมชื่อและรายละเอียดของแต่ละหลักประกัน พร้อมลำดับ
                If ConType = "H" Then
                    line = cDetial & LDetial & sDetial
                Else
                    line = "(" & i.ToString() & ") " & appName & " " & cDetial & LDetial & sDetial
                End If

                If rdois_guarantor.Checked Then
                    If GetLetRpt = 3 Then
                        line = appName & cDetial & LDetial & sDetial
                        'If (rdois_borrower.Checked, appName, "") Then
                    End If
                End If

                'เพิ่มขึ้นบรรทัดใหม่
                'GRTypeAddr.AppendLine(line)
                ' ถ้าเป็นบรรทัดสุดท้าย ใช้ Append ธรรมดา ไม่ขึ้นบรรทัดใหม่
                If i < rowCount Then
                    GRTypeAddr.AppendLine(line)
                Else
                    GRTypeAddr.Append(line)
                End If

                i += 1
            Next

            vRTypeAddr = GRTypeAddr.ToString()
        End If

        '==============================
        ' สร้างชุดข้อมูลตามประเภทสัญญา
        '==============================
        ' ==============================
        ' Common Fields (ใช้ร่วมกัน)
        ' ==============================
        fNames.AddRange({
                "No", "No1", "No3", "TranDate", "ContractName",
                "First_Name", "First_Name2", "First_Name3",
                "ConID", "DefaultDate",
                "LoanAmount", "Text", "Interest", "LoanMonth",
                "PeriodAmount", "CalFromDate", "CalToDate", "PeriodCost",
                "SumOutInst", "Text2",
                "Bank", "BookName", "Type", "Branch", "AccountNumber",
                "LastPayDate", "AddAt", "TimeDate", "ConType",
                "CalFromBF", "Name"
        })

        fValues.AddRange({
            vNo, vNo1, vNo3, vTranDate, ContractName,
            vPer1, vPer2, vPer3,
            vConID, vSignDate,
            vLoanAmount, vLoanAmountText, vMLR, vLoanMonth,
            vPeriodAmount, vCalFromDate, vCalToDate, vPeriodCost,
            vSumOutInst, vSumOutInstText,
            vBank, vBookBank, vType, vBranch, vAccountNo,
            vLastPayDate, vAddAt, vTimeDate, vConType,
            vMonthBF, vAttor
        })

        Select Case GetLetRpt

            Case 1
                fNames.AddRange({
            "Sum", "Text2", "AddresseeType", "ExprilyDate",
            "StartDate", "SintaiAmt", "SintaiText",
            "SumTotal", "Text3", "BorrowName",
            "ContractLateFee", "Text4", "AddMortgage",
            "SumTotalNet", "TextNet"
        })

                fValues.AddRange({
            vTotalOutInst, vTotalOutInstText, vAddrType, vExpiryDate,
            vSignDate, 0, GetAmtThaiWord(0),
            vHPGrandTotal, vHPGrandTotalText, BorrowName,
            vContLateFee, vContLateFeeText, vRTypeAddr,
            vTotal, vTotalText
        })

            Case 2
                fNames.AddRange({
            "AddresseeType", "ExprilyDate", "Paydate", "LoanBalance",
            "OutInst", "SumTotal", "Text3", "MLR",
            "StartDateYear", "ExprilyDateY", "BorrowName",
            "AddMortgage", "SumTotalNet", "TextNet"
        })

                fValues.AddRange({
            vAddrType, vExpiryDate, vPayDate, vLoanbalance,
            vTotalOutInst, vTotal, vTotalText, vMLR,
            vSignDateYear, vExpiryDateY, BorrowName,
            vRTypeAddr, vTotal, vTotalText
        })

            Case 3
                fNames.AddRange({
            "AddresseeType", "ExprilyDate", "Paydate", "LoanBalance",
            "OutInst", "SumTotal", "Text3", "MLR",
            "OverdueDebt", "TextDebt", "BorrowName",
            "AddMortgage", "Loan_MLR", "DrwDate",
            "isRedeemed", "NoticeDate", "SumTotalNet", "TextNet"
        })

                fValues.AddRange({
            vAddrType, vExpiryDate, vPayDate, vLoanbalance,
            vTotalOutInst, vTotal, vTotalText, vMLR,
            vTotal, vTotalText, BorrowName,
            vRTypeAddr, vMLRText, vDrwDate,
            vRedeemed, vNoticeDate, vTotal, vTotalText
        })

            Case 4
                fNames.AddRange({
            "AddresseeType", "ExprilyDate", "Paydate", "LoanBalance",
            "OutInst", "SumTotal", "Text3", "MLR",
            "AddDetail", "Addcontract", "BorrowName", "DateReceive"
        })

                fValues.AddRange({
            vAddrType, vExpiryDate, vPayDate, vLoanbalance,
            vTotalOutInst, vTotal, vTotalText, vMLR,
            "", vRTypeAddr, BorrowName, DateReceive
        })

        End Select


        '==============================
        ' Merge + Save
        '==============================
        'Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("GRBR4-J4N3M-KTX9C-JM4PJ-J8HPT")

        ' --------- รอบแรก: ผู้กู้หลัก ---------
        Dim id As String = conID.Replace("/", "")
        saveFileLetter(id, docName)

        Using doc As New WordDocument(template)
            Dim fNamesArr As String() = fNames.ToArray()
            Dim fValuesArr As Object() = fValues.Select(Function(x) If(x Is Nothing, "", x)).ToArray()

            Dim fValuesCopy As Object() = fValues.Select(Function(x) x.ToString()).ToArray()

            doc.MailMerge.Execute(fNamesArr, fValuesCopy)
            For Each section As IWSection In doc.Sections
                For Each paragraph As IWParagraph In section.Paragraphs
                    For Each child In paragraph.ChildEntities
                        If TypeOf child Is WTextRange Then
                            Dim txt = CType(child, WTextRange)
                            txt.CharacterFormat.FontName = "Cordia New"
                            txt.CharacterFormat.FontSize = 14.5F
                        End If
                    Next
                Next
            Next

            Dim folder = Path.Combine(Docp, id)
            Dim outFile = Path.Combine(folder, docName)

            If Not FileHelper.PrepareFileForSave(Docp, id, docName) Then Exit Sub

            doc.Save(outFile)
            Process.Start(outFile)
        End Using

        ' --------- รอบสอง: ผู้กู้ร่วม ---------
        Dim GetBorrowerInfo As New List(Of String)
        'GetBorrowerInfo = If(rdois_borrower.Checked, GetcoBorrower, If(rdois_guarantor.Checked, "", ""))
        If rdois_borrower.Checked Then
            GetBorrowerInfo = GetcoBorrower
        ElseIf rdois_mortgagor.Checked Then
            GetBorrowerInfo = GetMortgagoInfo
            If GetMortgagoInfo.Count = 1 Then
                Exit Sub
            End If
        ElseIf rdois_guarantor.Checked Then
            GetBorrowerInfo = GetGuarantorInfo
        Else
            GetBorrowerInfo = New List(Of String)
        End If

        For Each borrower As String In GetBorrowerInfo
            Dim borrowerId As String = id 'borrower.Replace(" ", "") ' ใช้ชื่อผู้กู้สร้าง folder/file
            Dim borrowerDocName As String = $" {docName.Replace(".docx", "")} {borrower}.docx"
            saveFileLetter(id, borrowerDocName)
            Dim folder = Path.Combine(Docp, borrowerId)
            If Not Directory.Exists(folder) Then
                Directory.CreateDirectory(folder)
            End If

            If FileHelper.PrepareFileForSave(Docp, borrowerId, borrowerDocName) Then
                Using doc As New WordDocument(template)
                    Dim fNamesArr As String() = fNames.ToArray()
                    Dim fValuesArr As Object() = fValues.Select(Function(x) If(x Is Nothing, "", x.ToString())).ToArray() 'fValues.Select(Function(x) If(x Is Nothing, "", x)).ToArray()
                    'Dim fValuesCopy As Object() = fValues.Select(Function(x) x.ToString()).ToArray()
                    ' ---------- เปลี่ยนชื่อผู้กู้ ----------
                    Dim firstIndex As Integer = fNames.IndexOf("First_Name")
                    If firstIndex >= 0 Then fValuesArr(firstIndex) = borrower

                    Dim contIndex As Integer = fNames.IndexOf("ContractName")
                    If contIndex >= 0 Then fValuesArr(contIndex) = borrower

                    ' ---------- ประเภทผู้รับหนังสือ ----------
                    If rdois_borrower.Checked Then
                        Dim typeIndex As Integer = fNames.IndexOf("AddresseeType")
                        If typeIndex >= 0 AndAlso GetMortgagoInfo.Contains(borrower) Then
                            fValuesArr(typeIndex) = "ผู้กู้ /ผู้จำนอง"
                        End If
                    End If

                    ' ---------- ชื่อผู้กู้ร่วม ----------
                    Dim borrowIndex As Integer = fNames.IndexOf("BorrowName")
                    If borrowIndex >= 0 Then
                        Dim others = GetBorrowerInfo.
                Where(Function(x) x <> borrower AndAlso Not String.IsNullOrWhiteSpace(x)).
                ToList()

                        fValuesArr(borrowIndex) =
                If(others.Any(),
                   $"ได้ร่วมกับ{ContractName} และ{String.Join(", ", others)}",
                   "")
                    End If

                    doc.MailMerge.Execute(fNamesArr, fValuesArr)

                    'doc.MailMerge.Execute(fNames, fValues.Select(Function(x) x.ToString()).ToArray())
                    Dim outFile = Path.Combine(folder, borrowerDocName)
                    doc.Save(outFile)
                    Process.Start(outFile)
                End Using
            End If
        Next
        '==============================
        ' อัปเดตเลขหนังสือ
        '==============================
        Dim yearCE As String = Now.ToString("yyyy", CultureInfo.InvariantCulture)
        Dim yearThai As String = yearCE + 543
        txtnumber.Text = GenLEGALNo("LETTER", yearThai)
        GenSaveNo("LETTER", yearThai)

    End Sub

    Private Sub FillLoanInfoToWord(ByVal document As WordDocument,
                               ByVal dt1 As DataTable,
                               ByVal ConType As String,
                               ByVal dtTableJ As DataTable,
                               ByVal personal1 As String,
                               ByVal personal2 As String,
                               ByVal personal3 As String,
                               ByVal No1 As String,
                               ByVal No2 As String,
                               ByVal No3 As String,
                               ByVal sumamount As Double,
                               ByVal TimeDate As String,
                               ByVal letAddAt As String,
                               ByVal AName As String, ByVal RTypeAddr As String)

        Dim fieldNames() As String
        Dim fieldValues() As String
        Dim AmtCon As Double = ChkNumber(dt1.Rows(0).Item("LoanAmount"))

        If ConType = "R" Then
            '------ ขายฝาก -------
            RTypeAddr = chkDBNull(dtTableJ.Rows(0)("land")) &
                                  chkDBNull(dtTableJ.Rows(0)("Type")) & " " &
                                  chkDBNull(dtTableJ.Rows(0)("SubDistrict"))

            fieldNames = {
            "TranDate", "First_Name", "First_Name2", "First_Name3",
            "StartDate", "ConType", "LoanAmount", "Text",
            "SintaiAmt", "SintaiText", "SumAmt", "SumText",
            "TimeDate", "Name"
        }

            fieldValues = {
            FormatThaiFullDate(chkDBNull(dt1.Rows(0)("LetTranDate"))),
            personal1, personal2, personal3,
            FormatThaiFullDate(chkDBNull(dt1.Rows(0)("StartDate"))),
            RTypeAddr,
            ShowNumber(AmtCon), GetAmtThaiWord(AmtCon),
            ShowNumber(AmtCon), GetAmtThaiWord(AmtCon),
            ShowNumber(sumamount), GetAmtThaiWord(sumamount),
            TimeDate, AName
        }

        Else
            '------ ปกติ หรือ จำนอง -------
            fieldNames = {
            "No", "No1", "No3", "TranDate", "First_Name", "First_Name2",
            "First_Name3", "DefaultDate", "LoanAmount", "Text", "Interest",
            "LoanMonth", "CalFromDate", "CalToDate", "PeriodCost",
            "Outstanding", "Text3", "DefaultInterest", "Text4", "Sum",
            "Sum1", "Text2", "Bank", "BookName", "Type", "Branch",
            "AccountNumber", "AddAt", "TimeDate", "Name"
        }

            fieldValues = {
            Trim(No1), Trim(No2), Trim(No3),
            FormatThaiFullDate(chkDBNull(dt1.Rows(0)("LetTranDate"))),
            personal1, personal2, personal3,
            FormatThaiFullDate(chkDBNull(dt1.Rows(0)("StartDate"))),
            ShowNumber(chkDBNull(dt1.Rows(0)("LoanAmount"))),
            GetAmtThaiWord(chkDBNull(dt1.Rows(0)("LoanAmount"))),
            chkDBNull(dt1.Rows(0)("InterestRate")),
            ShowNumber(chkDBNull(dt1.Rows(0)("LoanMonth")), 0),
            FormatThaiFullDate(chkDBNull(dt1.Rows(0)("CalFromDate"))),
            FormatThaiFullDate(chkDBNull(dt1.Rows(0)("CalToDate"))),
            chkDBNull(dt1.Rows(0)("PeriodCost")),
            ShowNumber(chkDBNull(dt1.Rows(0)("OutstandingBalance"))),
            GetAmtThaiWord(chkDBNull(dt1.Rows(0)("OutstandingBalance"))),
            ShowNumber(chkDBNull(dt1.Rows(0)("DefaultInterest"))),
            GetAmtThaiWord(chkDBNull(dt1.Rows(0)("DefaultInterest"))),
            ShowNumber(sumamount),
            ShowNumber(sumamount),
            GetAmtThaiWord(sumamount),
            txtbank.Text, txtbookbank.Text, txtType.Text,
            txtBranch.Text, txtAccountNo.Text,
            letAddAt, TimeDate, AName
        }
        End If

        document.MailMerge.Execute(fieldNames, fieldValues)
    End Sub


    Private Sub isHirePurchase() 'เช่าซื้อ

    End Sub
    Private Sub isSaleWithRedemption() 'ขายฝาก

    End Sub
    Private Sub isMortgage() 'จดจำนอง

    End Sub
    Private Sub dtpLastPayDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDateReceive.ValueChanged
        DatePickerYear(dtpDateReceive)
    End Sub
    Private Sub dtpLastPayDate_MouseDown(sender As Object, e As EventArgs) Handles dtpDateReceive.MouseDown
        If dtpDateReceive.Checked = False Then ClsDTP(dtpDateReceive)
    End Sub

    Private Function GetSaveAddrType() As String
        If rdois_borrower.Checked Then 'ผู้กู้
            Return "B"
        ElseIf rdois_bor_mor.Checked Then 'ผู้กู้ /ผู้จำนอง
            Return "X"
        ElseIf rdois_mortgagor.Checked Then 'ผู้จำนอง
            Return "M"
        ElseIf rdois_guarantor.Checked Then 'ผู้ค้ำประกัน
            Return "G"
        End If
        Return ""
    End Function
    Private Sub ShowAddrType(addrType As String)

        Select Case addrType
            Case "B"        ' ผู้กู้
                rdois_borrower.Checked = True

            Case "X"        ' ผู้กู้/ผู้จำนอง
                rdois_bor_mor.Checked = True

            Case "M"        ' ผู้จำนอง
                rdois_mortgagor.Checked = True

            Case "G"        ' ผู้ค้ำประกัน
                rdois_guarantor.Checked = True

            Case Else
                ' เผื่อไว้กรณีไม่มีค่าหรือผิด
                rdois_borrower.Checked = False
                rdois_bor_mor.Checked = False
                rdois_mortgagor.Checked = False
                rdois_guarantor.Checked = False
        End Select

    End Sub
    Private Function ShowAddrTypes(addrType As String) As Boolean
        ' เริ่มจาก uncheck ทั้งหมดก่อน
        rdois_borrower.Checked = False
        rdois_bor_mor.Checked = False
        rdois_mortgagor.Checked = False
        rdois_guarantor.Checked = False

        Select Case addrType
            Case "B"
                rdois_borrower.Checked = True
                Return True
            Case "X"
                rdois_bor_mor.Checked = True
                Return True
            Case "M"
                rdois_mortgagor.Checked = True
                Return True
            Case "G"
                rdois_guarantor.Checked = True
                Return True
            Case Else
                ' ค่าไม่ถูกต้อง
                Return False
        End Select
    End Function
    Private Sub LoadDataAddrType()
        Try
            '-----------------------------------------
            ' 1) ดึงค่าจำนวนวันจากตาราง mcontrol
            '-----------------------------------------
            Dim cSql As String = "Select sysvalue From mcontrol Where sysdesc1 = 'LEGAL' and sysdesc2 = 'LDAY'"
            Dim dtG As DataTable = modCommon.GetExecuteDataTable2(cSql)

            Dim addDays As Integer = 0

            If dtG.Rows.Count > 0 Then
                Integer.TryParse(dtG.Rows(0)("sysvalue").ToString(), addDays)
            End If

            ' ถ้าไม่มีค่าหรือ parse ไม่ได้ ให้ default = 60
            If addDays <= 0 Then addDays = 60

            '-----------------------------------------
            ' 2) ดึงข้อมูลหลัก
            '-----------------------------------------
            Dim sql As String =
            "SELECT DateReceive, PRFlag, Name1, Name2 
             FROM pLoanBalance 
             WHERE ConID = '" & txtConID.Text & "'"

            Dim dt As DataTable = modCommon.GetExecuteDataTable1(sql)

            If dt.Rows.Count > 0 Then

                '--- DateReceive ---
                If Not IsDBNull(dt.Rows(0)("DateReceive")) Then

                    Dim receiveDate As Date = CDate(dt.Rows(0)("DateReceive"))
                    dtpDateReceive.Value = receiveDate
                    dtpDateReceive.Checked = True

                    'คำนวณวันที่ + จำนวนวันจาก mcontrol
                    Dim mediationDate As Date = receiveDate.AddDays(addDays + 1)
                    DateReceive = GetDateThaiAuto(mediationDate.ToString("dd/MM/yyyy"), False)
                    lblMediation.Text = "ให้ดำเนินการไกล่เกลี่ย ภายในวันที่ " &
                                    mediationDate.ToString("dd/MM/yyyy")

                Else
                    dtpDateReceive.Checked = False
                    lblMediation.Text = ""
                End If
                '--- PRFlag ---
                ShowAddrType(dt.Rows(0)("PRFlag").ToString())
                Dim dbPRFlag As String = dt.Rows(0)("PRFlag").ToString()

                If Not ShowAddrTypes(dbPRFlag) Then
                    ' ถ้าไม่ถูกต้อง ใช้ค่า GetPRFlag แทน
                    ShowAddrTypes(GetPRFlag)
                End If

                '--- Name1 / Name2 ---
                Dim name1 As String = dt.Rows(0)("Name1").ToString()
                Dim name2 As String = dt.Rows(0)("Name2").ToString()
                txtmortgagor_name.Text = If(String.IsNullOrEmpty(name1), GetBor_Mor, name1)
                txtguarantor_name.Text = If(String.IsNullOrEmpty(name2), GetGuarantor, name2)

            End If


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Private Sub FillBorrowerInfo(conID As String,
                             txtMortgagor As TextBox,
                             txtGuarantor As TextBox,
                             ByRef GetBor_Mor As String)
        ' ดึงข้อมูลผู้กู้
        Dim info As BorrowerResult = GetBorrowerInfo(conID)

        ' ถ้า TextBox ว่าง ให้เติมค่า
        If String.IsNullOrEmpty(txtMortgagor.Text) AndAlso String.IsNullOrEmpty(txtGuarantor.Text) Then
            txtGuarantor.Text = info.Guarantor
            txtMortgagor.Text = info.Mortgagor
        End If
        GetGuarantor = info.Guarantor
        Getmortgagor = info.Mortgagor
        ' คืนค่า CoBorrower ผ่าน ByRef
        GetBor_Mor = info.CoBorrower
    End Sub

    Public Structure BorrowerResult
        Public Guarantor As String
        Public CoBorrower As String
        Public Mortgagor As String
    End Structure

    Public Function GetBorrowerInfo(ByVal conID As String) As BorrowerResult

        Dim result As New BorrowerResult
        Dim guarantors As New List(Of String)
        Dim coborrowers As New List(Of String)
        Dim mortgagors As New List(Of String)

        '================= ผู้ค้ำ / ผู้กู้ร่วม =================
        Dim sql As String =
                "SELECT b.Type,
                        CONCAT(ISNULL(c.Cust_Title,N''),' ',
                               ISNULL(c.Cust_Name,N''),' ',
                               ISNULL(c.Cust_LastName,N'')) AS AppName
                 FROM pAppContract a
                 INNER JOIN pAppCollBorrow b ON a.AppID = b.AppID
                 INNER JOIN View_Customer c ON b.CIFCode = c.Cust_Code
                 WHERE a.ConID = '" & txtConID.Text & "' "

        Dim dtbg As DataTable = modCommon.GetExecuteDataTable1(sql)

        For Each r As DataRow In dtbg.Rows
            Dim name As String = r("AppName").ToString().Trim()
            Select Case r("Type").ToString().Trim()
                Case "G" : guarantors.Add(name)
                Case "B" : coborrowers.Add(name)
            End Select
        Next
        GetcoBorrower = coborrowers
        GetGuarantorInfo = guarantors
        '================= ผู้จำนอง =================
        sql =
            "SELECT DISTINCT HolderCIF,
            (CASE 
                WHEN b.Cust_Title = 'บจก.' THEN 'บริษัท'
                WHEN b.Cust_Title = 'บมจ.' THEN 'บริษัท'
                ELSE ISNULL(b.Cust_Title, '')
             END)
             + ' ' + ISNULL(b.Cust_Name, '') 
             + ' ' + ISNULL(b.Cust_LastName, '') 
             + ' ' +
             (CASE
                WHEN b.Cust_Title = 'บจก.' THEN 'จำกัด'
                WHEN b.Cust_Title = 'บมจ.' THEN 'จำกัด มหาชน'
                ELSE ''
             END) AS AppName
             FROM pCollatLand a
             INNER JOIN View_Customer b ON a.HolderCIF = b.Cust_Code
             WHERE a.CIFNo = '" & custid & "' "

        Dim dtMor As DataTable = modCommon.GetExecuteDataTable1(sql)

        For Each r As DataRow In dtMor.Rows
            mortgagors.Add(r("AppName").ToString().Trim())
        Next
        GetMortgagoInfo = mortgagors
        '========== รวม + ตัดซ้ำ ==========
        'Dim allBorMor =
        'coborrowers.Concat(mortgagors).
        'Select(Function(n) n.Trim()).
        'Where(Function(n) n <> "").
        'Distinct().
        'ToList()

        'result.CoBorrower = String.Join(" ", allBorMor)
        '=============ซ้ำ===============
        Dim allNames =
        coborrowers.Concat(mortgagors).
        Select(Function(n) n.Trim()).
        Where(Function(n) n <> "").
        ToList()

        Dim dupNames =
        allNames.
        GroupBy(Function(n) n).
        Where(Function(g) g.Count() > 1).
        Select(Function(g) g.Key).
        ToList()

        result.CoBorrower = String.Join(" ", dupNames)


        '================= Set Result =================
        result.Guarantor = String.Join(" ", guarantors)
        'result.CoBorrower = String.Join(" ", coborrowers)
        result.Mortgagor = String.Join(" ", mortgagors)

        Return result
    End Function


    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Try
            If dtpDateReceive.Checked = True Then
                'Dim receiveDate As String = dtpDateReceive.Value.ToString("yyyy-MM-dd HH:mm")

                Dim ci As New CultureInfo("en-US")
                ci.DateTimeFormat.Calendar = New GregorianCalendar()

                'Dim receiveDate As String = dtpDateReceive.Value.ToString("yyyy-MM-dd HH:mm", ci)

                Dim receiveDate As String = dtpDateReceive.Value.ToString(
                    "yyyy-MM-dd HH:mm",
                    CultureInfo.InvariantCulture
                )

                Dim sql As String =
                "UPDATE pLoanBalance SET DateReceive = '" & receiveDate & "' WHERE ConID = '" & txtConID.Text & "'"
                modCommon.GetExecuteNonQuery(sql)
            End If
            Dim PRFlag As String = GetSaveAddrType()
            Dim cSql As String =
            "UPDATE pLoanBalance 
             SET PRFlag = '" & PRFlag & "',
                 Name1 = '" & txtmortgagor_name.Text.Replace("'", "''") & "',
                 Name2 = '" & txtguarantor_name.Text.Replace("'", "''") & "'
             WHERE ConID = '" & txtConID.Text & "'"

            modCommon.GetExecuteNonQuery(cSql)
            LoadDataAddrType()
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Information)
        End Try

    End Sub

End Class