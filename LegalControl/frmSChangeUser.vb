Public Class frmSChangeUser
    Dim _FindId As String
    Dim _AppId As String
    Dim Total As Double

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property

    Private Sub btnExit_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub InitScreen()
        cboLoan.Text = ""
        SelectID.Text = ""
        TxtName.Text = ""
        TextLast.Text = ""
        TextVPAL.Text = ""
        MskRunDate.Text = "__/__/____" : MskCalDate.Text = "__/__/____"
        TextOuts.Text = "" : TextVats.Text = "" : TextPAL.Text = ""
        TextCAmt.Text = ""
        CheckClose.Checked = False : CheckLaw.Checked = False
    End Sub

    Private Sub frmSChangeUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim cDBTable As String = ""
        Dim cFieldID As String = ""
        Dim cFieldName As String = ""
        Dim cComboBox As ComboBox

        Dim userSQL As String = "select UserID from mUser where GroupID = 'A'"
        Dim dataTB As New DataTable
        dataTB = GetExecuteDataTable1(userSQL)

        cDBTable = "mUser"
        cFieldID = "UserID"
        cFieldName = "UserName"
        cComboBox = cboLoan
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",UserID +':'+ UserName " & cFieldName & " from " & cDBTable & " " _
            & " where UserStatus = 'A' And substring(UserID,1,1) in ('C','F','L') "
        ds1 = GetExecuteDataSet(cSql)
        cComboBox.DataSource = ds1.Tables(0)
        cComboBox.ValueMember = cFieldID
        cComboBox.DisplayMember = cFieldName
        ds1.Dispose()

        'FindData()
        InitScreen()
        Me.WindowState = FormWindowState.Maximized

    End Sub

    Private Sub FindLog()
        HeaderLog()
        Dim check As Boolean = True
        If Trim(SelectID.Text) = "" Then
            cSql = "SELECT ConID, MoveDate, MoveType, FromMan3, FromStatus, ToMan3, ToStat, ToUser, OutsCont, OutsMove, " _
                 & "OutsVat, UnBookPL, FinPL, CalDate FROM pContractStatus order by ConID, MoveDate "
        Else
            cSql = "SELECT ConID, MoveDate, MoveType, FromMan3, FromStatus, ToMan3, ToStat, ToUser, OutsCont, OutsMove, " _
                 & "OutsVat, UnBookPL, FinPL, CalDate  FROM pContractStatus where ConID = '" & Trim(SelectID.Text) & "' order by MoveDate "
        End If

        RefreshLog()
    End Sub

    Private Sub HeaderLog()
        LvData1.Clear()
        LvData1.View = View.Details
        LvData1.GridLines = True
        LvData1.FullRowSelect = True
        LvData1.HeaderStyle = ColumnHeaderStyle.Nonclickable
        LvData1.Columns.Add("", 5, HorizontalAlignment.Left)
        LvData1.Columns.Add("ConID ", 68, HorizontalAlignment.Left)
        LvData1.Columns.Add("Date ", 70, HorizontalAlignment.Left)
        LvData1.Columns.Add("Type", 50, HorizontalAlignment.Left)
        LvData1.Columns.Add("Man3", 50, HorizontalAlignment.Center)
        LvData1.Columns.Add("Stat", 50, HorizontalAlignment.Center)
        LvData1.Columns.Add("NMan3", 50, HorizontalAlignment.Center)
        LvData1.Columns.Add("NStat", 50, HorizontalAlignment.Center)
        LvData1.Columns.Add("OutsCont", 80, HorizontalAlignment.Right)
        LvData1.Columns.Add("OutsMove", 80, HorizontalAlignment.Right)
        LvData1.Columns.Add("OutsVat", 80, HorizontalAlignment.Right)
        LvData1.Columns.Add("UnBookPL", 80, HorizontalAlignment.Right)
        LvData1.Columns.Add("FinPL", 80, HorizontalAlignment.Right)
        LvData1.Columns.Add("OutDate ", 68, HorizontalAlignment.Left)
        LvData1.Columns.Add("ToUser", 60, HorizontalAlignment.Right)
    End Sub

    Private Sub RefreshLog()
        LvData1.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(14) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("ConID")
            str(2) = dt1.Rows(i).Item("MoveDate")
            str(3) = dt1.Rows(i).Item("MoveType")
            str(4) = dt1.Rows(i).Item("FromMan3")
            str(5) = dt1.Rows(i).Item("FromStatus")
            str(6) = dt1.Rows(i).Item("ToMan3")
            str(7) = dt1.Rows(i).Item("ToStat")
            str(8) = IIf(IsDBNull(dt1.Rows(i).Item("OutsCont")), "", Format(dt1.Rows(i).Item("OutsCont"), "#,##0.00"))
            str(9) = IIf(IsDBNull(dt1.Rows(i).Item("OutsMove")), "", Format(dt1.Rows(i).Item("OutsMove"), "#,##0.00"))
            str(10) = IIf(IsDBNull(dt1.Rows(i).Item("OutsVat")), "", Format(dt1.Rows(i).Item("OutsVat"), "#,##0.00"))
            str(11) = IIf(IsDBNull(dt1.Rows(i).Item("UnBookPL")), "", Format(dt1.Rows(i).Item("UnBookPL"), "#,##0.00"))
            str(12) = IIf(IsDBNull(dt1.Rows(i).Item("FinPL")), "", Format(dt1.Rows(i).Item("FinPL"), "#,##0.00"))
            str(13) = IIf(IsDBNull(dt1.Rows(i).Item("CalDate")), "", dt1.Rows(i).Item("CalDate"))
            str(14) = dt1.Rows(i).Item("ToUser")
            itm = New ListViewItem(str)
            LvData1.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub btnExit_Click1(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        Dim AppDate As String = "__/__/____"
        Dim sPayDate As String = ""
        Dim ToDate As String = ""
        Dim NxDate As String = ""
        Dim HoldMon As Integer = 0
        Dim xDate As String = ""
        Dim NxStatus As String = ""
        Dim TxtDate As String = ""
        Dim CalDate As String = ""
        Dim UpMan3 As String = ""
        Dim UpStat As String = ""
        Dim UpType As String = ""
        Dim UpFlag As String = ""

        If (SelectID.Text) = "" Then
            MsgBox("Please Select Contract No. to process ", MsgBoxStyle.Information)
            SelectID.Focus()
            SelectID.SelectionStart = 0
            Exit Sub
        End If
        If CheckClose.Checked = False And CheckLaw.Checked = False Then
            MsgBox("Please Select Option to Change ", MsgBoxStyle.Information)
            Exit Sub
        End If
        If CheckLaw.Checked = True Then
            If TextOuts.Text = "" Or _
                TextVats.Text = "" Or TextPAL.Text = "" Then
                MsgBox("Please fill in Amount Details ", MsgBoxStyle.Information)
                Exit Sub
            End If
        End If

        AppDate = GetDateNowTH()
        sPayDate = Mid(AppDate, 7, 4) & Mid(AppDate, 4, 2) & Mid(AppDate, 1, 2)
        TxtDate = Mid(MskRunDate.Text, 7, 4) & Mid(MskRunDate.Text, 4, 2) & Mid(MskRunDate.Text, 1, 2)
        CalDate = Mid(MskCalDate.Text, 7, 4) & Mid(MskCalDate.Text, 4, 2) & Mid(MskCalDate.Text, 1, 2)


        If CheckClose.Checked = True Or CheckLaw.Checked = True Then
            cSql = "Update pContract set AssignUser = '" & cboLoan.SelectedValue & "',AssignDate = '" & TxtDate & "', " & _
                   "SubStatus = '" & Trim(UpMan3) & "', ConStatus = '" & Trim(UpStat) & "'  where ConID='" & SelectID.Text & "' "
        End If
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If CheckClose.Checked = False Then
            UpType = "Close" : UpFlag = "Y"
        ElseIf CheckLaw.Checked = False Then
            UpType = "Legal" : UpFlag = "Y"
        End If

        'cSql = "insert into pContractStatus(ConID, MoveDate, MoveType, FromMan3, FromStatus,ToMan3, ToStat, " _
        '        & "ToUser, OutsCont, OutsMove, OutsVat, UnBookPL, FinPL,CalDate,ACFlag,GenFlag,GenDate) values ('" _
        '        & SelectID.Text & "','" & TxtDate & "','" & UpType & "','" & TxtMan3.Text & "','" _
        '        & TxtStat.Text & "','" & TxtNMan3.Text & "','" & TxtNStat.Text & "','" & cboLoan.SelectedValue & "'," _
        '        & CDec(ChkNumber(TextAmt.Text)) & "," & CDec(ChkNumber(TextOuts.Text)) & "," _
        '        & CDec(ChkNumber(TextVats.Text)) & "," & CDec(ChkNumber(TextPAL.Text)) & "," _
        '        & CDec(ChkNumber(TextVPAL.Text)) & ",'" & CalDate & "','" & UpFlag & "','N','') "
        'cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        'If Trim(TxtNStat.Text) = "L" Then

        '    ToDate = Val(Mid(sPayDate, 1, 4)) - 543 & "-" & Mid(sPayDate, 5, 2) & "-" & Mid(sPayDate, 7, 2)

        '    If TxtNMan3.Text = "K" Then
        '        cSql = "select * from pLegalFlow where Status = 'K' And FlowID = 'B01' "
        '    Else
        '        cSql = "select * from pLegalFlow where Status ='" & TxtNMan3.Text & "' And FlowID = 'A01' "
        '    End If
        '    dt2 = modCommon.GetExecuteDataTable1(cSql)
        '    If dt2.Rows.Count > 0 Then
        '        HoldMon = IIf(IsDBNull(dt2.Rows(0).Item("HoldDay")), 0, dt2.Rows(0).Item("HoldDay"))
        '        NxStatus = IIf(IsDBNull(dt2.Rows(0).Item("NextStatus")), "", dt2.Rows(0).Item("NextStatus"))
        '    End If
        '    dt2.Dispose()

        '    xDate = DateAdd("m", HoldMon, ToDate).ToString("yyyyMMdd", engDateFormat)
        '    NxDate = Val(Mid(xDate, 1, 4)) + 543 & Mid(xDate, 5, 2) & Mid(xDate, 7, 2)

        '    cSql = "insert into pLegalControl " _
        '            & "(ConID, Status, StatusDate, HoldDay, NextDate, PrevStatus, NextStatus, Remarks) values ('" _
        '            & SelectID.Text & "','" & TxtNMan3.Text & "','" & sPayDate & "'," & HoldMon & ",'" _
        '            & NxDate & "','" & SelectST.Text & "','" & NxStatus & "','Transfer to Legal Dept') "
        '    cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        'End If

        MsgBox("Update Data Complete ", MsgBoxStyle.Information)
        FindLog()
        InitScreen()

    End Sub

    Private Sub SelectID_LostFocus(sender As Object, e As EventArgs) Handles SelectID.LostFocus

        GetContract()

    End Sub

    Private Sub GetContract()
        Dim check As Boolean = True
        Dim TmpDate As String = ""
        Dim AppDate As String = ""

        cboLoan.SelectedIndex = 0
        cSql = "SELECT isnull(e.ConID,'') as ConID,isnull(Custname,'') + ' ' + isnull(CustLastname,'') as Custname, " _
            & "isnull(b.BrandName,'') BrandName,a.PPurchase, a.PPayPeriod, isnull(updatePenaltyDate,'') as LastOuts ,  " _
            & "LicenceNo, a.PPayTotal, a.PPayAmt, a.PPayVatAmt, a.PRate,isnull(e.ConStatus,'') as ConStatus, " _
            & "isnull(e.SubStatus,'') as SubStatus,isnull(e.AssignUser,'') as AssignUser,AssignDate,LatePeriod, " _
            & "isnull(e.VatFlag,'') as VatFlag, isnull(e.CarFlag,'') as MapFlag, CarDate, LastPayDate " _
            & "FROM dbo.pContract AS e LEFT OUTER JOIN " _
            & "dbo.pApplication AS a  ON a.AppID = e.AppID LEFT OUTER JOIN " _
            & "dbo.mCarBrand AS b ON a.CarBrandID = b.BrandID LEFT OUTER JOIN " _
            & "dbo.vCust0 ON a.AppID = dbo.vCust0.AppID  " _
            & "where ConID  = '" & Trim(SelectID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            SelectID.Text = dt1.Rows(0).Item("ConID")
            'TxtStat.Text = dt1.Rows(0).Item("ConStatus")
            'TxtName.Text = dt1.Rows(0).Item("Custname")
            'TxtMan3.Text = IIf(IsDBNull(dt1.Rows(0).Item("SubStatus")), "", dt1.Rows(0).Item("SubStatus"))
            'TxtUser.Text = IIf(IsDBNull(dt1.Rows(0).Item("AssignUser")), "", dt1.Rows(0).Item("AssignUser"))
            'TextSOut.Text = Format(dt1.Rows(0).Item("PpayAmt"), "#,##0.00")
            'TextSVat.Text = Format(dt1.Rows(0).Item("PPayVatAmt"), "#,##0.00")
            TextCAmt.Text = Format(dt1.Rows(0).Item("PpayAmt") * dt1.Rows(0).Item("PPayPeriod"), "#,##0.00")
            TmpDate = IIf(IsDBNull(dt1.Rows(0).Item("LastPayDate")), "", dt1.Rows(0).Item("LastPayDate"))
            If TmpDate <> "" Then TextLast.Text = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4)

            TmpDate = IIf(IsDBNull(dt1.Rows(0).Item("CarDate")), "", dt1.Rows(0).Item("CarDate"))
            'If TmpDate = "" Then
            '    MskRunDate.Text = "__/__/____"
            'Else
            '    MskRunDate.Text = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4)
            'End If
        Else
            SelectID.Text = ""
        End If
        dt1.Dispose()

        FindLog()
        AppDate = GetDateNowTH()
        TmpDate = Mid(AppDate, 7, 4) & Mid(AppDate, 4, 2) & Mid(AppDate, 1, 2)
        MskRunDate.Text = Mid(AppDate, 1, 2) & "/" & Mid(AppDate, 4, 2) & "/" & Mid(AppDate, 7, 4)
        MskCalDate.Text = Mid(AppDate, 1, 2) & "/" & Mid(AppDate, 4, 2) & "/" & Mid(AppDate, 7, 4)

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        InitScreen()
        LvData1.Clear()
        Me.Refresh()
    End Sub

    Private Sub MskRunDate_GotFocus(sender As Object, e As EventArgs) Handles MskRunDate.GotFocus
        MskRunDate.SelectionStart = 0
    End Sub

    Private Sub MskRunDate_Validated(sender As Object, e As EventArgs) Handles MskRunDate.Validated
        If MskRunDate.Text <> "  /  /" Then
            If chk_Date(MskRunDate.Text) = 1 Then
                MskRunDate.Text = "  /  /"
                MskRunDate.Focus()
                MskRunDate.SelectionStart = 0
            End If
        End If
    End Sub

    Private Sub MskCalDate_GotFocus(sender As Object, e As EventArgs) Handles MskCalDate.GotFocus
        MskCalDate.SelectionStart = 0
    End Sub

    Private Sub MskCalDate_Validated(sender As Object, e As EventArgs) Handles MskCalDate.Validated
        If MskCalDate.Text <> "  /  /" Then
            If chk_Date(MskCalDate.Text) = 1 Then
                MskCalDate.Text = "  /  /"
                MskCalDate.Focus()
                MskCalDate.SelectionStart = 0
            End If
        End If
    End Sub

    Private Sub CheckMap_CheckedChanged(sender As Object, e As EventArgs)
        PanelData.Enabled = True
        GetOutsatanding()
    End Sub

    Private Sub CheckLaw_CheckedChanged(sender As Object, e As EventArgs) Handles CheckLaw.CheckedChanged
        PanelData.Enabled = True
        GetOutsatanding()
    End Sub

    Private Sub CheckClose_CheckedChanged(sender As Object, e As EventArgs) Handles CheckClose.CheckedChanged
        PanelData.Enabled = False
        TextOuts.Text = ""
        TextVats.Text = "" : TextPAL.Text = "" : TextVPAL.Text = ""
    End Sub

    Private Sub GetOutsatanding()
        Dim DateSelect As String = ""
        Dim SumOut As Double = 0
        Dim SumVat As Double = 0
        Dim LeftPayNo As Integer = 0

        TextOuts.Text = "" : TextVats.Text = "" : TextPAL.Text = "" : TextVPAL.Text = ""

        cSql = "select Sum(Outs_VatValue) as Outs, Sum(Outs_Vatperiod) as Vats from pPaymentPartial_Det " & _
           " where  ConID ='" & SelectID.Text & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            SumOut = IIf(IsDBNull(dt2.Rows(0).Item("Outs")), 0, dt2.Rows(0).Item("Outs"))
            SumVat = IIf(IsDBNull(dt2.Rows(0).Item("Vats")), 0, dt2.Rows(0).Item("Vats"))
        End If
        dt2.Dispose()

        DateSelect = Date2YMD(MskCalDate.Text, "") 'Date2YMD(MskRunDate.Text, "")

        cSql = "select ChgAmt from pContract_Calculate where ConID ='" & SelectID.Text & "' " _
             & " And substring(duedate,1,6) = '" & Mid(DateSelect, 1, 6) & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            TextPAL.Text = Format(dt2.Rows(0).Item("ChgAmt"), "#,##0.00")
        Else
            TextPAL.Text = "0.00"
        End If
        dt2.Dispose()

        SearchOuts()

        TextOuts.Text = Format(CDec(ChkNumber(TextPAL.Text)), "#,##0.00")

        cSql = "select min(Payno) as PayNo from pPaymentPartial_Det  where  ConID ='" & SelectID.Text & "' And Sum_outs > 0"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            LeftPayNo = IIf(IsDBNull(dt2.Rows(0).Item("PayNo")), 0, dt2.Rows(0).Item("PayNo"))
        End If
        dt2.Dispose()

        Dim LeftDec As String = ""
        Dim PosN As Integer = 0
        Dim FinAmt As Double = 0
        Dim EffAmt As Double = 0
        Dim TmpCal As Double = 0

        cSql = "select ChgAmt,EffAmt from pContract_Calculate where ConID ='" & SelectID.Text & "' And PeriodNo = '" & Format(LeftPayNo, "##") & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            FinAmt = dt2.Rows(0).Item("ChgAmt")
            EffAmt = dt2.Rows(0).Item("EffAmt")
        End If
        dt2.Dispose()

        TmpCal = EffAmt * (1 - CDec(LeftDec) / 100)
        TextVPAL.Text = Format(FinAmt + TmpCal, "#,##0.00")

    End Sub

    Private Sub SearchOuts()
        Dim DateSelect As String = ""
        Dim TmpDate As String = ""
        Dim TmpLeft As Double = 0
        Dim ToTalAmt As Double = 0
        Dim PAmt As Double = 0
        Dim TmpDate2 As String = ""
        Dim SDate As String = ""
        Dim SumOut As Double = 0
        Dim SumVat As Double = 0
        Dim RVat As Double = 0
        Dim LeftP As Double = 0

        DateSelect = Date2YMD(MskCalDate.Text, "") 'Date2YMD(MskRunDate.Text, "")

        cSql = "select sysdate,sysvalue from mControl where sysdesc1 = 'RATE' And sysdesc2 = 'VAT'" & _
               "and sysdate = (select Max(sysdate) from mControl where sysdesc1 = 'RATE' And sysdesc2 = 'VAT') "
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        If dt3.Rows.Count > 0 Then RVat = Val(dt3.Rows(0).Item("sysvalue"))
        dt3.Dispose()

        cSql = "select Sum(Outs_VatValue) as Outs, Sum(Outs_Vatperiod) as Vats from pPaymentPartial_Det " & _
            " where  ConID ='" & SelectID.Text & "' And  PPayPeriodDate <= '" & DateSelect & "'  "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            SumOut = IIf(IsDBNull(dt2.Rows(0).Item("Outs")), 0, dt2.Rows(0).Item("Outs"))
            SumVat = IIf(IsDBNull(dt2.Rows(0).Item("Vats")), 0, dt2.Rows(0).Item("Vats"))
        End If
        dt2.Dispose()

        LeftP = 0

        If CheckClose.Checked = True Then
            cSql = "select Sum(Outs_VatValue) as Outs, Sum(Outs_Vatperiod) as Vats from pPaymentPartial_Det " & _
                " where  ConID ='" & SelectID.Text & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                SumOut = IIf(IsDBNull(dt2.Rows(0).Item("Outs")), 0, dt2.Rows(0).Item("Outs"))
                SumVat = IIf(IsDBNull(dt2.Rows(0).Item("Vats")), 0, dt2.Rows(0).Item("Vats"))
            End If
            dt2.Dispose()
        End If

        Penalty = CalulatePenaltyView(SelectID.Text, DateSelect, "V")

        CalulatePeriod(SelectID.Text, DateSelect)

        Dim TmpPen As Double = 0
        cSql = "SELECT Outs_attention, Outs_attentionVat, Outs_Claim, Outs_ClaimVat, Outs_penalty,Discount " & _
               " FROM pPaymentCollect  where conid = '" & SelectID.Text & "' and isnull(paystatus,'N') = 'N'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            TmpPen = IIf(IsDBNull(dt2.Rows(0).Item("Outs_penalty")), 0, dt2.Rows(0).Item("Outs_penalty"))
        End If
        dt2.Dispose()

    End Sub

    Private Sub TextOuts_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextOuts.KeyPress
        e.Handled = KeyNumber(TextOuts.Text, e)
    End Sub
    Private Sub TextOuts_lostfocus(sender As Object, e As EventArgs) Handles TextOuts.LostFocus
        TextOuts.Text = FormatNumber(ChkNumber(TextOuts.Text), 2)
    End Sub

    Private Sub TextVats_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextVats.KeyPress
        e.Handled = KeyNumber(TextVats.Text, e)
    End Sub
    Private Sub TextVats_lostfocus(sender As Object, e As EventArgs) Handles TextVats.LostFocus
        TextVats.Text = FormatNumber(ChkNumber(TextVats.Text), 2)
    End Sub

    Private Sub TextPAL_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextPAL.KeyPress
        e.Handled = KeyNumber(TextVats.Text, e)
    End Sub
    Private Sub TextPAL_lostfocus(sender As Object, e As EventArgs) Handles TextPAL.LostFocus
        TextPAL.Text = FormatNumber(ChkNumber(TextPAL.Text), 2)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FindLog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim PDate As String = ""
        Dim PRefNo As String = ""
        Dim TmpRef As String = ""
        Dim PPenalty As Double = 0
        Dim PAttend As Double = 0
        Dim PClaim As Double = 0
        Dim PExpense As Double = 0
        Dim J As Integer = 0
        Me.Cursor = Cursors.WaitCursor
        cSql = "SELECT distinct(Paydate+PaidRefNo) as SelDoc FROM View_DetailPayment " & _
               "Where Payno = 0 And ConID ='" & SelectID.Text & "' And Flag = 'F' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        For J = 0 To dt2.Rows.Count - 1
            TmpRef = IIf(IsDBNull(dt2.Rows(J).Item("SelDoc")), "", dt2.Rows(J).Item("SelDoc"))
            If Trim(TmpRef) <> "" Then
                PDate = Mid(TmpRef, 1, 8)
                PRefNo = Mid(TmpRef, 9, 12)
                cSql = "Delete TmpPayExpense Where PaidRef = '" & PRefNo & "' And PaidDate = '" & PDate & "'"
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                cSql = "SELECT Paid_Penalty FROM View_DetailPayment Where Payno = 0 And PaidType = 'ค่าปรับล่าช้า' " _
                       & " And PaidRefNo = '" & PRefNo & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then PPenalty = dt1.Rows(0).Item("Paid_Penalty")
                dt1.Dispose()
                cSql = "SELECT Paid_Out+Paid_Vat as Paid_Out  FROM View_DetailPayment  Where Payno = 0 " _
                       & " And PaidType = 'ค่าทวงถาม' And PaidRefNo = '" & PRefNo & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then PClaim = dt1.Rows(0).Item("Paid_Out")
                dt1.Dispose()
                cSql = "SELECT Paid_Out+Paid_Vat as Paid_Out  FROM View_DetailPayment  Where Payno = 0 " _
                      & " And PaidType = 'ค่าติดตาม' And PaidRefNo = '" & PRefNo & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then PAttend = dt1.Rows(0).Item("Paid_Out")
                dt1.Dispose()
                cSql = "SELECT Sum(Paid_Out+Paid_Vat) as Paid_Out  FROM View_DetailPayment  Where Payno = 0 " _
                     & "And PaidType Not in('ค่าติดตาม','ค่าทวงถาม','ค่าปรับล่าช้า') And PaidRefNo = '" & PRefNo & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then PExpense = IIf(IsDBNull(dt1.Rows(0).Item("Paid_Out")), 0, dt1.Rows(0).Item("Paid_Out"))
                dt1.Dispose()

                cSql = "insert into TmpPayExpense (PaidRef, PaidDate, Attend, Claim, Penalty, Expense) values ('" _
                       & PRefNo & "','" & PDate & "'," & PAttend & "," & PClaim & "," & PPenalty & "," & PExpense & ") "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If
        Next
        dt2.Dispose()
        frmReport.PrintBlueCard(SelectID.Text, "rpHoldContract.rpt")
        frmReport.ShowDialog()
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        GetOutsatanding()

    End Sub

End Class