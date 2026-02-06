Public Class frmChangeIntAdjust
    Dim BeforeRate As Double = 0
    Dim RunDate As String = ""
    Dim _FindId As String
    Dim _FindConId As String
    Dim _FindFrom As String
    Dim _FindEvent As String
    Dim _FindNewExp As Date
    Dim SaveFlag As String

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property

    Public Property FindConId() As String
        Get
            Return _FindConId
        End Get
        Set(ByVal value As String)
            _FindConId = value
        End Set
    End Property

    Public Property FindFrom() As String
        Get
            Return _FindFrom
        End Get
        Set(ByVal value As String)
            _FindFrom = value
        End Set
    End Property

    Public Property FindEvent() As String
        Get
            Return _FindEvent
        End Get
        Set(ByVal value As String)
            _FindEvent = value
        End Set
    End Property

    Public Property FindNewExp() As Date
        Get
            Return _FindNewExp
        End Get
        Set(ByVal value As Date)
            _FindNewExp = value
        End Set
    End Property

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If SaveFlag = "N" Then
            If MsgBox("Data is Not Saved, Confirm To Exit This Adjustment ? ", vbYesNo + vbQuestion) = vbYes Then
                Close()
            End If
        Else
            Close()
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearIntDetail()
    End Sub

    Private Function getCDate() As String
        Dim as_date As String = Now.ToString("yyyyMMdd", engDateFormat)
        If as_date <> "" And Not IsDBNull(as_date) Then
            as_date = Mid(as_date, 7, 2) & "/" & Mid(as_date, 5, 2) & "/" & 543 + CDbl(Mid(as_date, 1, 4))
        End If
        Return as_date
    End Function

    Public Function SaveDate(as_DMYDate As String) As String
        Dim as_date As String = ""
        If as_DMYDate <> "" And Not IsDBNull(as_DMYDate) And Trim(Replace(as_DMYDate, "/", "")) <> "" And as_DMYDate <> "  /  /" Then
            as_date = Mid(as_DMYDate, 7, 4) & Mid(as_DMYDate, 4, 2) & Mid(as_DMYDate, 1, 2)
        End If
        Return as_date
    End Function

    Public Function SaveDatemn(as_DMYDate As String) As String
        Dim as_date As String = ""
        If as_DMYDate <> "" And Not IsDBNull(as_DMYDate) And Trim(Replace(as_DMYDate, "/", "")) <> "" And as_DMYDate <> "  /  /" Then
            as_date = Mid(as_DMYDate, 7, 4) & Mid(as_DMYDate, 4, 2) & Mid(as_DMYDate, 1, 2)
        End If
        Dim theYear As String = as_date.Substring(0, 4)
        Dim theMonth As String = as_date.Substring(4, 2)
        Dim theDay As String = as_date.Substring(6, 2)
        Dim result As String = theMonth & "/" & theDay & "/" & theYear
        Return CDate(result).AddDays(-1).ToString("yyyyMMdd")
    End Function

    Private Sub InitScreen()
        MskRecal.Text = "__/__/____" : TextName.Text = "" : TextStart.Text = "" : TextEnd.Text = ""
        PanelMon.Visible = False
        LvData3.Clear()
        ClearIntDetail()
    End Sub

    Private Sub ClearIntDetail()
        TextBase.Text = "" : TextAdd.Text = "" : TextIntRate.Text = "" : TextPayPeriod.Text = ""
        TextSeq.Text = "" : TextType.Text = "" : TextAdd.Text = "" : TextPay.Text = "" : TextPeriod.Text = ""
        MskFrom.Text = "__/__/____" : MskTo.Text = "__/__/____" : TextFrom.Text = "" : TextTo.Text = ""
        TextMon.Text = "" : TextMin.Text = "" : TextMax.Text = "" : MskNew.Text = "__/__/____" : TextMaxPend.Text = ""
    End Sub

    Private Sub frmChangeIntAdjust_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim as_SysDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        Dim dDate1 As Date
        Dim TmpNewExp As Date
        Dim TmpLastPay As Date
        Dim cExpiryDate As Date
        RunDate = as_SysDate
        InitScreen()
        TextConID.Text = FindConId
        TextApp.Text = FindId
        GetDataOuts()
        SaveFlag = "N"

        cSql = "select * from pAppContract where ConID ='" & ChkNull(FindConId) & "' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            If Not IsDBNull(dt2.Rows(0).Item("LastPayDate")) Then
                TmpLastPay = dt2.Rows(0).Item("LastPayDate")
            End If
            txtLastPayDate.Text = TmpLastPay.ToString("dd/MM/yyyy", THDateFormat)
            If Val(Mid(txtLastPayDate.Text, 7, 4)) < 2500 Then
                txtLastPayDate.Text = Mid(txtLastPayDate.Text, 1, 6) & Mid(txtLastPayDate.Text, 7, 4) + 543
            End If
        Else
            txtLastPayDate.Text = ""
        End If
        dt2.Dispose()

        If FindEvent = "ADJUST EXTEND" Or FindEvent = "EXTEND" Or FindEvent = "EDIT COLLATERAL" Then
            PnNewexp.Visible = True
            If Mid(FindConId, 1, 3) = "RP." Then
                TmpNewExp = FindNewExp
            Else
                TmpNewExp = ChkHoliday(FindNewExp)
            End If
            txtNewExp.Text = TmpNewExp.ToString("dd/MM/yyyy", THDateFormat)
            If Val(Mid(txtNewExp.Text, 7, 4)) < 2500 Then
                txtNewExp.Text = Mid(txtNewExp.Text, 1, 6) & Mid(txtNewExp.Text, 7, 4) + 543
            End If
        Else
            PnNewexp.Visible = False
        End If

        If FindFrom = "OPENapp" Then
            BtnInsert.Enabled = True : BtnRemove.Enabled = True
            BtnSave.Enabled = True
            PanelExpire.Enabled = True : PanelRecal.Enabled = True
        Else
            BtnInsert.Enabled = False : BtnRemove.Enabled = False
            BtnSave.Enabled = False
            PanelExpire.Enabled = False : PanelRecal.Enabled = False
        End If
    End Sub

    Private Sub GetDataOuts()
        Dim as_SysDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        Dim dDate1 As Date

        If TextConID.Text <> "" Then
            cSql = "SELECT  CustFullName as CustName, StartDate, ExpiryDate, LoanMonth FROM  pAppContract as a  INNER  JOIN  " &
                        "dbo.View_Customer as b On a.AppCIFNo = b.Cust_Code  Where ConID = '" & TextConID.Text & "'  "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                TextName.Text = IIf(IsDBNull(dt2.Rows(0).Item("CustName")), "", dt2.Rows(0).Item("CustName"))
                dDate1 = CDate(dt2.Rows(0).Item("StartDate"))
                TextStart.Text = dDate1.ToString("dd/MM/yyyy", THDateFormat)
                If Val(Mid(TextStart.Text, 7, 4)) < 2300 Then
                    TextStart.Text = Mid(TextStart.Text, 1, 6) & Mid(TextStart.Text, 7, 4) + 543
                End If
                dDate1 = CDate(dt2.Rows(0).Item("ExpiryDate"))
                TextEnd.Text = dDate1.ToString("dd/MM/yyyy", THDateFormat)
                If Val(Mid(TextEnd.Text, 7, 4)) < 2300 Then
                    TextEnd.Text = Mid(TextEnd.Text, 1, 6) & Mid(TextEnd.Text, 7, 4) + 543
                End If
                TextPeriod.Text = dt2.Rows(0).Item("LoanMonth")
            End If
        End If

        Dim TmpDate As String = ""
        cSql = "Select Max(PDate) as PDate  from  pPaymentPending " _
                & " Where ConID ='" & TextConID.Text & "'   And RecStatus Not in ('R','Z') "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then TmpDate = IIf(IsDBNull(dt1.Rows(0).Item("PDate")), "", dt1.Rows(0).Item("PDate"))

        If TmpDate <> "" Then
            TextMaxPend.Text = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
        End If

        'If FindId <> "" Then
        '    Dim checkformdate As String = ""
        '    cSql = "Select * from pAppInterestRate where AppID ='" & FindId & "' and SeqNo ='1' "
        '    dt1 = GetExecuteDataTable1(cSql)
        '    If dt1.Rows.Count > 0 Then
        '        If Not IsDBNull(dt1.Rows(0).Item("FromDate")) Then
        '            checkformdate = "Y"
        '        Else
        '            checkformdate = ""
        '        End If
        '    End If
        'Else
        '    'FindContract()
        'End If

        cSql = "Delete Tmp_InterestRate  Where AppID = '" & TextApp.Text & "'   "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into Tmp_InterestRate Select  * From pAppInterestRate  Where AppID = '" & TextApp.Text & "' Order by SeqNo "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        FindContract()
        FindContractTmp()
    End Sub

    Private Sub btnExit_Click_1(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub FindContract()
        HeaderContract()
        cSql = "SELECT  ConID,a.AppID,SeqNo,NoMonth,RateType,BaseIntRate,Spread, IntRate,PeriodAmt,FromDate,ToDate,PayType, " &
                "MaxNo,MinNo  FROM  pAppInterestRate  as a  Left Outer Join pAppContract as b on a.AppID = b.AppID " &
                "Where a.AppID = '" & TextApp.Text & "'  order by SeqNo"
        RefreshContract()
    End Sub

    Private Sub HeaderContract()
        ListSusp.Clear()
        ListSusp.View = View.Details
        ListSusp.GridLines = True
        ListSusp.FullRowSelect = True
        ListSusp.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListSusp.Columns.Add("", 25, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Con.ID", 90, HorizontalAlignment.Left)
        ListSusp.Columns.Add("AppID", 0, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Seq", 40, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Period", 60, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Month", 45, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Type", 55, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Base", 60, HorizontalAlignment.Right)
        ListSusp.Columns.Add("+/-", 60, HorizontalAlignment.Right)
        ListSusp.Columns.Add("Int.Rate", 60, HorizontalAlignment.Right)
        ListSusp.Columns.Add("Amount", 75, HorizontalAlignment.Right)
        ListSusp.Columns.Add("From", 75, HorizontalAlignment.Center)
        ListSusp.Columns.Add("To", 75, HorizontalAlignment.Center)
        ListSusp.Columns.Add("PayFor", 35, HorizontalAlignment.Center)
    End Sub

    Private Sub RefreshContract()
        Dim TmpAmt As Double = 0
        Dim TmpDate As String = ""
        ListSusp.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(14) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = IIf(IsDBNull(dt1.Rows(i).Item("ConID")), "", dt1.Rows(i).Item("ConID"))
            str(2) = ChkNull(dt1.Rows(i).Item("AppID"))
            str(3) = ChkNull(dt1.Rows(i).Item("SeqNo"))
            str(4) = ChkNull(dt1.Rows(i).Item("MinNo")) & "-" & ChkNull(dt1.Rows(i).Item("MaxNo"))
            str(5) = ChkNull(dt1.Rows(i).Item("NoMonth"))
            str(6) = ChkNull(dt1.Rows(i).Item("RateType"))
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("BaseIntRate")), 0, dt1.Rows(i).Item("BaseIntRate"))
            str(7) = Format(TmpAmt, "#,##0.0000")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("Spread")), 0, dt1.Rows(i).Item("Spread"))
            str(8) = Format(TmpAmt, "#,##0.0000")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntRate")), 0, dt1.Rows(i).Item("IntRate"))
            str(9) = Format(TmpAmt, "#,##0.0000")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PeriodAmt")), 0, dt1.Rows(i).Item("PeriodAmt"))
            str(10) = Format(TmpAmt, "#,##0.00")
            TmpDate = IIf(IsDBNull(dt1.Rows(i).Item("FromDate")), "", dt1.Rows(i).Item("FromDate"))
            If TmpDate = "" Then
                str(11) = ""
            Else
                str(11) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
            End If
            TmpDate = IIf(IsDBNull(dt1.Rows(i).Item("ToDate")), "", dt1.Rows(i).Item("ToDate"))
            If TmpDate = "" Then
                str(12) = ""
            Else
                str(12) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
            End If
            str(13) = ChkNull(dt1.Rows(i).Item("PayType"))
            itm = New ListViewItem(str)
            ListSusp.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub ListSusp_DoubleClick(sender As Object, e As EventArgs) Handles ListSusp.DoubleClick
        'TextSeq.Text = ListSusp.FocusedItem.SubItems(3).Text()
        'GetDetailInt("APP")
    End Sub

    Private Sub ListSuspX_DoubleClick(sender As Object, e As EventArgs) Handles ListSuspX.DoubleClick
        TextSeq.Text = ListSuspX.FocusedItem.SubItems(3).Text()
        GetDetailInt("TMP")
    End Sub

    Private Sub GetDetailInt(asCall As String)
        Dim TmpFlag As String = ""
        Dim TmpAmt As Double = 0

        If asCall = "APP" Then
            cSql = "Select * From pAppInterestRate  Where AppID = '" & TextApp.Text & "' And  SeqNo = " & Val(TextSeq.Text) & ""
        Else
            cSql = "Select * From Tmp_InterestRate  Where AppID = '" & TextApp.Text & "' And  SeqNo = " & Val(TextSeq.Text) & ""
        End If

        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            TextMin.Text = IIf(IsDBNull(dt2.Rows(0).Item("MinNo")), 0, dt2.Rows(0).Item("MinNo"))
            TextMax.Text = IIf(IsDBNull(dt2.Rows(0).Item("MaxNo")), 0, dt2.Rows(0).Item("MaxNo"))
            TextMon.Text = IIf(IsDBNull(dt2.Rows(0).Item("NoMonth")), 0, dt2.Rows(0).Item("NoMonth"))
            TmpAmt = IIf(IsDBNull(dt2.Rows(0).Item("IntRate")), 0, dt2.Rows(0).Item("IntRate"))
            TextIntRate.Text = Format(TmpAmt, "##0.000")
            TextFrom.Text = IIf(IsDBNull(dt2.Rows(0).Item("FromDate")), "", dt2.Rows(0).Item("FromDate"))
            MskFrom.Text = Mid(TextFrom.Text, 7, 2) & "/" & Mid(TextFrom.Text, 5, 2) & "/" & Val(Mid(TextFrom.Text, 1, 4)) + 543
            TextTo.Text = IIf(IsDBNull(dt2.Rows(0).Item("ToDate")), "", dt2.Rows(0).Item("ToDate"))
            MskTo.Text = Mid(TextTo.Text, 7, 2) & "/" & Mid(TextTo.Text, 5, 2) & "/" & Val(Mid(TextTo.Text, 1, 4)) + 543
            TmpAmt = IIf(IsDBNull(dt2.Rows(0).Item("BaseIntRate")), 0, dt2.Rows(0).Item("BaseIntRate"))
            TextBase.Text = Format(TmpAmt, "##0.000")
            TmpAmt = IIf(IsDBNull(dt2.Rows(0).Item("Spread")), 0, dt2.Rows(0).Item("Spread"))
            TextAdd.Text = Format(TmpAmt, "##0.000")
            TmpAmt = IIf(IsDBNull(dt2.Rows(0).Item("PeriodAmt")), 0, dt2.Rows(0).Item("PeriodAmt"))
            TextPayPeriod.Text = Format(TmpAmt, "#,##0.00")
            TextPay.Text = IIf(IsDBNull(dt2.Rows(0).Item("PayType")), "0", dt2.Rows(0).Item("PayType"))
            CmbPayType2.SelectedIndex = TextPay.Text
            TextType.Text = IIf(IsDBNull(dt2.Rows(0).Item("RateType")), "", dt2.Rows(0).Item("RateType"))
        End If

        If Trim(UCase(TextType.Text)) = "FIXED" Then
            TextAdd.Text = "" : TextAdd.Enabled = False
        Else
            TextAdd.Enabled = True
        End If
    End Sub

    Private Sub FindContractTmp()
        HeaderContractTmp()
        cSql = "SELECT  a.AppID,ConID,SeqNo,NoMonth,RateType,BaseIntRate,Spread, IntRate,PeriodAmt,FromDate,ToDate,PayType, " &
                "MaxNo,MinNo  FROM  Tmp_InterestRate  as a  Left Outer Join pAppContract as b on a.AppID = b.AppID " &
                "Where a.AppID = '" & TextApp.Text & "'  order by SeqNo Desc"
        RefreshContractTmp()
    End Sub

    Private Sub HeaderContractTmp()
        ListSuspX.Clear()
        ListSuspX.View = View.Details
        ListSuspX.GridLines = True
        ListSuspX.FullRowSelect = True
        ListSuspX.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListSuspX.Columns.Add("", 25, HorizontalAlignment.Left)
        ListSuspX.Columns.Add("Con.ID", 90, HorizontalAlignment.Left)
        ListSuspX.Columns.Add("AppID", 0, HorizontalAlignment.Left)
        ListSuspX.Columns.Add("Seq", 40, HorizontalAlignment.Left)
        ListSuspX.Columns.Add("Period", 60, HorizontalAlignment.Left)
        ListSuspX.Columns.Add("Month", 45, HorizontalAlignment.Left)
        ListSuspX.Columns.Add("Type", 55, HorizontalAlignment.Left)
        ListSuspX.Columns.Add("Base", 60, HorizontalAlignment.Right)
        ListSuspX.Columns.Add("+/-", 60, HorizontalAlignment.Right)
        ListSuspX.Columns.Add("Int.Rate", 60, HorizontalAlignment.Right)
        ListSuspX.Columns.Add("Amount", 75, HorizontalAlignment.Right)
        ListSuspX.Columns.Add("From", 75, HorizontalAlignment.Center)
        ListSuspX.Columns.Add("To", 75, HorizontalAlignment.Center)
        ListSuspX.Columns.Add("PayFor", 35, HorizontalAlignment.Center)
    End Sub

    Private Sub RefreshContractTmp()
        Dim TmpAmt As Double = 0
        Dim TmpDate As String = ""
        ListSuspX.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(14) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = IIf(IsDBNull(dt1.Rows(i).Item("ConID")), "", dt1.Rows(i).Item("ConID"))
            str(2) = ChkNull(dt1.Rows(i).Item("AppID"))
            str(3) = ChkNull(dt1.Rows(i).Item("SeqNo"))
            str(4) = ChkNull(dt1.Rows(i).Item("MinNo")) & "-" & ChkNull(dt1.Rows(i).Item("MaxNo"))
            str(5) = ChkNull(dt1.Rows(i).Item("NoMonth"))
            str(6) = ChkNull(dt1.Rows(i).Item("RateType"))
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("BaseIntRate")), 0, dt1.Rows(i).Item("BaseIntRate"))
            str(7) = Format(TmpAmt, "#,##0.0000")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("Spread")), 0, dt1.Rows(i).Item("Spread"))
            str(8) = Format(TmpAmt, "#,##0.0000")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntRate")), 0, dt1.Rows(i).Item("IntRate"))
            str(9) = Format(TmpAmt, "#,##0.0000")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PeriodAmt")), 0, dt1.Rows(i).Item("PeriodAmt"))
            str(10) = Format(TmpAmt, "#,##0.00")
            TmpDate = IIf(IsDBNull(dt1.Rows(i).Item("FromDate")), "", dt1.Rows(i).Item("FromDate"))
            If TmpDate = "" Then
                str(11) = ""
            Else
                str(11) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
            End If
            TmpDate = IIf(IsDBNull(dt1.Rows(i).Item("ToDate")), "", dt1.Rows(i).Item("ToDate"))
            If TmpDate = "" Then
                str(12) = ""
            Else
                str(12) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
            End If
            str(13) = ChkNull(dt1.Rows(i).Item("PayType"))
            itm = New ListViewItem(str)
            ListSuspX.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        Dim ChangeDate As String = Date2YMD(MskRecal.Text, "")

        If TextConID.Text = "" Then
            MsgBox("Please Select Contract ID. To Adjust Interest", MsgBoxStyle.Information)
            Exit Sub
        End If

        If Trim(ChangeDate) = "" Then
            MsgBox("Please Confirm Start Recal Date", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Confirm To Save this Adjustment ? ", vbYesNo + vbQuestion) = vbNo Then
            Exit Sub
        End If

        Dim CardSeq As Integer = 0
        Dim CardDesc As String = ""
        Dim TmpDate As String = ""
        Dim MaxSeq As Integer = 0

        If Val(Mid(ChangeDate, 1, 4)) > 2500 Then ChangeDate = Val(Mid(ChangeDate, 1, 4)) - 543 & Mid(ChangeDate, 5, 4)

        CardSeq = 0
        cSql = "select max(SeqHistoryNo) as Seq from pAppInterestRateHistory where  AppID = '" & TextApp.Text & "' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then CardSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))

        cSql = "select * from Tmp_InterestRate where  AppID = '" & TextApp.Text & "' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then

            MaxSeq = 0
            cSql = "Select SeqHistoryNo as Seq from pAppInterestRateHistory where AppID='" & TextApp.Text & "' " _
                & "And EventDate ='" & ChangeDate & "' And EventName = 'Adjust-INT'  "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then MaxSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))

            If MaxSeq = 0 Then
                cSql = "Select Max(SeqHistoryNo) as Seq from pAppInterestRateHistory where AppID='" & TextApp.Text & "' "
                dt2 = GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then MaxSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))
                MaxSeq = MaxSeq + 1
            End If

            cSql = "Delete pAppInterestRateHistory  Where AppID = '" & TextApp.Text & "' And EventDate ='" & ChangeDate & "' " _
                    & "And EventName = 'Adjust-INT'  And SeqHistoryNo = " & MaxSeq & " "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into pAppInterestRateHistory  " &
                    "Select   '" & ChangeDate & "'," & MaxSeq & ",'Adjust-INT',* From pAppInterestRate Where AppID = '" & TextApp.Text & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Delete pAppInterestRate  Where AppID = '" & TextApp.Text & "'   "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Insert into pAppInterestRate Select  * From Tmp_InterestRate  Where AppID = '" & TextApp.Text & "' Order by SeqNo "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            cSql = "Update pAppContract Set RecalDate = '" & ChangeDate & "'  Where AppID = '" & TextApp.Text & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            Dim CSysDate As String = Now.ToString("yyyyMMdd", engDateFormat)
            CardSeq = 0 : CardDesc = ""
            cSql = "select max(SeqNo) as Seq from pAppCardEvent where  AppID = '" & TextApp.Text & "' "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then CardSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))

            CardSeq = CardSeq + 1
            CardDesc = "Adjust Rate " & TextAdd.Text & "-" & TextBase.Text & " -- " & TextPayPeriod.Text
            cSql = "insert into pAppCardEvent (AppID,ConID, SeqNo, EventDate, EventName, EventAmount, EventInterest,PaidDesc, " _
                       & "ExtendPeriod,UserDate,UserBy ) values ('" & Trim(TextApp.Text) & "','" & Trim(TextConID.Text) & "'," & CardSeq & ", '" _
                       & Trim(RunDate) & "','Adjust Interest', " & ChkNumber(TextAdd.Text) & ", " & ChkNumber(TextIntRate.Text) & ",'" _
                       & Trim(CardDesc) & "'," & Val(TextMax.Text) & ",'" & Trim(CSysDate) & "','" & Trim(cUserID) & "')"
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

            MsgBox("Update Adjust Interest Details Complete  ", MsgBoxStyle.Information)
        End If

        cSql = "Delete Tmp_InterestRate  Where AppID = '" & TextApp.Text & "'   "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        SaveFlag = "Y"

        FindContract()
        ListSusp.Clear()

    End Sub

    Private Sub UpdateInterestDate()
        Dim dDate1 As Date
        Dim StartDate As String = ""
        Dim EndDate As String = ""
        Dim FsPayDate As String = ""

        cSql = "Update c Set c.FromDate=a.SDate, c.ToDate = a.EDate  From [dbo].pAppInterestRate c  inner Join " &
                  "(Select AppID, Convert(Char(8), StartDate, 112) As SDate , convert(Char(8), ExpiryDate, 112) As EDate " &
                  " From pAppContract Group By AppID, StartDate, ExpiryDate) a on c.AppID =a.AppID  " &
                  " Where c.AppID  = '" & Trim(TextApp.Text) & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Select  *  from pAppContract  where AppID = '" & TextApp.Text & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            dDate1 = CDate(dt1.Rows(0).Item("StartDate"))   'IntStartDate
            StartDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt1.Rows(0).Item("ExpiryDate"))
            EndDate = dDate1.ToString("yyyyMMdd", engDateFormat)
            dDate1 = CDate(dt1.Rows(0).Item("FirstPayDate"))
            FsPayDate = dDate1.ToString("yyyyMMdd", engDateFormat)
        End If
        GenInterestDate(TextApp.Text, TextConID.Text, StartDate, EndDate, FsPayDate, "", 0, 0, "CONF")

    End Sub

    Private Sub BtnRecal_Click(sender As Object, e As EventArgs) Handles BtnRecal.Click
        Dim ChangeDate As String = ""
        ChangeDate = Date2YMD(MskRecal.Text, "")
        GenDailyAccruePayment(Trim(TextConID.Text), ChangeDate, 0, "ADJUSTINT", 0)
    End Sub


    Private Sub Button8_Click(sender As Object, e As EventArgs)
        Dim frm As New frmFindData
        Dim TmpVal As Double = 0
        frm.GroupID = "ค้นหา Rate Type"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TextType.Text = frm.FindId
            TextType.Focus()
        End If
        If Trim(TextType.Text) = "MLR" Then
            cSql = "Select IRate_Rate From pIntRate Where  IRate_Prod = 'LOAN' And IRate_Code = 'MLR' And " _
                 & "IRate_EffDate = (select Max(IRate_EffDate) From pIntRate Where  IRate_Prod = 'LOAN' And IRate_Code = 'MLR')"
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then TmpVal = IIf(IsDBNull(dt2.Rows(0).Item("IRate_Rate")), 0, dt2.Rows(0).Item("IRate_Rate"))
        End If
        TextBase.Text = Format(TmpVal, "#0.000")
    End Sub

    Private Sub BtnInsert_Click(sender As Object, e As EventArgs) Handles BtnInsert.Click
        ' Check Data
        If TextSeq.Text = "" Then
            MsgBox("Please Input SeqNo", MsgBoxStyle.Information)
            Exit Sub
        End If

        If Trim(CmbPayType2.SelectedIndex) = -1 Then
            MsgBox("Please Select Pay For", MsgBoxStyle.Information)
            CmbPayType2.Focus()
            Exit Sub
        End If

        If TextFrom.Text = "" And TextTo.Text = "" Then
            MsgBox("Please Input From Date and To Date ", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim TmpFrom As String = Date2YMD(MskFrom.Text, "")
        Dim Tmpto As String = Date2YMD(MskTo.Text, "")

        If Tmpto < TmpFrom Then
            MsgBox("Interest To Date must be >= From Date", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim FindData = ""
        Dim ChangeDate As String = Date2YMD(MskFrom.Text, "")
        Dim CardSeq As Integer = 0
        Dim CardDesc As String = ""
        Dim TmpDate As String = ""

        If Trim(TextPay.Text) = "" Then TextPay.Text = "0"
        If Val(Mid(MskTo.Text, 7, 4)) > 2500 Then
            TextTo.Text = Val(Mid(MskTo.Text, 7, 4)) - 543 & Mid(MskTo.Text, 4, 2) & Mid(MskTo.Text, 1, 2)
        Else
            TextTo.Text = Val(Mid(MskTo.Text, 7, 4)) & Mid(MskTo.Text, 4, 2) & Mid(MskTo.Text, 1, 2)
        End If
        If Val(Mid(MskFrom.Text, 7, 4)) > 2500 Then
            TextFrom.Text = Val(Mid(MskFrom.Text, 7, 4)) - 543 & Mid(MskFrom.Text, 4, 2) & Mid(MskFrom.Text, 1, 2)
        Else
            TextFrom.Text = Val(Mid(MskFrom.Text, 7, 4)) & Mid(MskFrom.Text, 4, 2) & Mid(MskFrom.Text, 1, 2)
        End If

        TextPay.Text = Val(Mid(CmbPayType2.Text, 1, 1)) - 1

        cSql = "Select * from Tmp_InterestRate where AppID='" & TextApp.Text & "'  And  SeqNo = " & Val(TextSeq.Text) & " "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            'RateType, BaseIntRate, Spread, IntRate, PeriodAmt, PayType, FromDate, ToDate
            cSql = "Update Tmp_InterestRate  Set RateType = '" & TextType.Text & "', PayType =  '" & TextPay.Text & "'," _
                     & "Spread = " & CDec(ChkNumber(TextAdd.Text)) & ", IntRate = " & CDec(ChkNumber(TextIntRate.Text)) & ", " _
                     & "PeriodAmt = " & CDec(ChkNumber(TextPayPeriod.Text)) & ", BaseIntRate = " & CDec(ChkNumber(TextBase.Text)) & ",  " _
                     & "FromDate = '" & TextFrom.Text & "', ToDate =  '" & TextTo.Text & "' ," _
                     & "MinNo = " & Val(TextMin.Text) & ", MaxNo =  " & Val(TextMax.Text) & " ,NoMonth =  " & Val(TextMon.Text) & " " _
                     & "Where AppID = '" & TextApp.Text & "'  And  SeqNo = " & Val(TextSeq.Text) & " "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            cSql = "Insert into Tmp_InterestRate (AppID, SeqNo, MinNo, MaxNo, NoMonth, RateType, BaseIntRate, Spread, IntRate, " _
                   & "PeriodAmt, PayType,FromDate, ToDate, FromDay, ToDay) values ('" & TextApp.Text & "'," & Val(TextSeq.Text) & "," & Val(TextMin.Text) & "," _
                   & Val(TextMax.Text) & "," & Val(TextMon.Text) & ",'" & TextType.Text & "', " & CDec(ChkNumber(TextBase.Text)) & "," _
                   & CDec(ChkNumber(TextAdd.Text)) & "," & CDec(ChkNumber(TextIntRate.Text)) & ", " & CDec(ChkNumber(TextPayPeriod.Text)) & ",'" _
                   & TextPay.Text & "','" & TextFrom.Text & "','" & TextTo.Text & "',0,0) "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If
        MsgBox("Save Data Complete ", MsgBoxStyle.Information)
        FindContractTmp()

    End Sub

    Private Sub BtnRemove_Click(sender As Object, e As EventArgs) Handles BtnRemove.Click
        If TextSeq.Text = "" Then
            MsgBox("Please Input SeqNo", MsgBoxStyle.Information)
            Exit Sub
        End If
        If MsgBox("Confirm To Delete This Sequence? ", vbYesNo + vbQuestion) = vbNo Then
            Exit Sub
        End If

        cSql = "Delete Tmp_InterestRate where AppID='" & TextApp.Text & "'  And  SeqNo = " & Val(TextSeq.Text) & " "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        MsgBox("Delete  Data Complete ", MsgBoxStyle.Information)
        FindContractTmp()

    End Sub


    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim ChangeDate As String = Date2YMD(MskNew.Text, "")

        If TextConID.Text = "" Then
            MsgBox("Please Select Contract ID. To Update", MsgBoxStyle.Information)
            Exit Sub
        End If

        If Trim(ChangeDate) = "" Then
            MsgBox("Please New Expiry Date", MsgBoxStyle.Information)
            Exit Sub
        End If
        If Val(Mid(ChangeDate, 1, 4)) > 2500 Then ChangeDate = Val(Mid(ChangeDate, 1, 4)) - 543 & Mid(ChangeDate, 5, 4)

        cSql = "Update pAppContract Set TermSheetCreDate = '" & ChangeDate & "'  Where AppID = '" & TextApp.Text & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Private Sub Button8_Click_1(sender As Object, e As EventArgs) Handles Button8.Click
        Dim frm As New frmFindData
        Dim TmpVal As Double = 0
        frm.GroupID = "ค้นหา Rate Type"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TextType.Text = frm.FindId
            TextType.Focus()
        End If
        If UCase(Trim(TextType.Text)) <> "fixed" Then
            cSql = "Select IRate_Rate From pIntRate Where  IRate_Prod = 'LOAN' And IRate_Code = '" & Trim(TextType.Text) & "' And " _
                 & "IRate_EffDate = (select Max(IRate_EffDate) From pIntRate Where  IRate_Prod = 'LOAN' And IRate_Code = '" & Trim(TextType.Text) & "')"
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then TmpVal = IIf(IsDBNull(dt2.Rows(0).Item("IRate_Rate")), 0, dt2.Rows(0).Item("IRate_Rate"))
        End If
        TextBase.Text = Format(TmpVal, "#0.000")
    End Sub

    Private Sub BtnListMon_Click(sender As Object, e As EventArgs) Handles BtnListMon.Click
        PanelMon.Visible = True
        PanelMon.BringToFront()
        'PanelMon.Location = New Point(490, 364)
        FindInstallment("MON")
    End Sub

    Private Sub FindInstallment(asCall As String)
        HeaderInstall()
        cSql = "Select *  From pAppIntCalulate  where ConID ='" & TextConID.Text & "' " &
                      "And ((Monend ='M'  And isnull(PayPno,0) > 0) Or Monend in ('X','R') )  order by CalDate "
        RefreshInstall()
    End Sub

    Private Sub HeaderInstall()
        LvData3.Clear()
        LvData3.View = View.Details
        LvData3.GridLines = True
        LvData3.FullRowSelect = True
        LvData3.HeaderStyle = ColumnHeaderStyle.Nonclickable
        LvData3.Columns.Add("", 3, HorizontalAlignment.Left)
        LvData3.Columns.Add("No", 35, HorizontalAlignment.Left)
        LvData3.Columns.Add("PayDate", 80, HorizontalAlignment.Left)
        LvData3.Columns.Add("PeriodPay", 80, HorizontalAlignment.Right)
        LvData3.Columns.Add("MonEnd", 70, HorizontalAlignment.Center)
    End Sub

    Private Sub RefreshInstall()
        Dim TmpDate As String = ""
        Dim TmpAmt As Double = 0
        Dim TmpNo As Integer = 0

        LvData3.Items.Clear()
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(4) As String
        Dim itm As ListViewItem
        For i = 0 To dt3.Rows.Count - 1
            TmpNo = IIf(IsDBNull(dt3.Rows(i).Item("PayPno")), 0, dt3.Rows(i).Item("PayPno"))
            If TmpNo = 0 Then str(1) = "" Else str(1) = TmpNo
            TmpDate = IIf(IsDBNull(dt3.Rows(i).Item("CalDate")), "", dt3.Rows(i).Item("CalDate"))
            If Trim(TmpDate) <> "" Then
                If Val(Mid(TmpDate, 1, 4)) > 2500 Then
                    str(2) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4)
                Else
                    str(2) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
                End If
            Else
                str(2) = ""
            End If
            TmpAmt = IIf(IsDBNull(dt3.Rows(i).Item("PayAmtPlan")), 0, dt3.Rows(i).Item("PayAmtPlan"))
            If TmpAmt = 0 Then str(3) = "" Else str(3) = Format(TmpAmt, "#,##0.00")
            itm = New ListViewItem(str)
            LvData3.Items.Add(itm)
            itm = Nothing
        Next
        dt3.Dispose()
    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        PanelMon.Visible = False
        PanelMon.SendToBack()
        LvData3.Clear()
    End Sub

    Private Sub BtnRestore_Click(sender As Object, e As EventArgs) Handles BtnRestore.Click
        Dim ChangeDate As String = Date2YMD(MskRecal.Text, "")

        If TextConID.Text = "" Then
            MsgBox("Please Select Contract ID. to Restore Data", MsgBoxStyle.Information)
            Exit Sub
        End If

        If Trim(ChangeDate) = "" Then
            MsgBox("Please Select  Recal Date to Restore Data", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Confirm To Restore Data ? ", vbYesNo + vbQuestion) = vbNo Then
            Exit Sub
        End If

        Dim MaxSeq As Integer = 0

        If Val(Mid(ChangeDate, 1, 4)) > 2500 Then ChangeDate = Val(Mid(ChangeDate, 1, 4)) - 543 & Mid(ChangeDate, 5, 4)
        ClearIntDetail()

        cSql = "Delete pAppInterestRate  Where AppID = '" & TextApp.Text & "'   "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into pAppInterestRate " _
                & "Select  AppID, SeqNo, MinNo, MaxNo, NoMonth, RateType, BaseIntRate, Spread, IntRate, PeriodAmt, PayType,  " _
                & "FromDate, ToDate, FromDay, ToDay, ProgessFlag  From pAppInterestRateHistory  Where AppID = '" & TextApp.Text & "' " _
                & "And EventDate ='" & ChangeDate & "' And EventName = 'Adjust-INT'   Order by SeqNo "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Delete Tmp_InterestRate  Where AppID = '" & TextApp.Text & "'   "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        MsgBox("Restore Data Complete  ", MsgBoxStyle.Information)

        FindContract()
        ListSusp.Clear()

    End Sub

    Private Sub MskFrom_Validated(sender As Object, e As EventArgs) Handles MskFrom.Validated
        If MskFrom.Text <> "  /  /" Then
            If chk_Date(MskFrom.Text) = 1 Then
                MskFrom.Text = "  /  /"
                MskFrom.Focus()
                MskFrom.SelectionStart = 0
            End If
        End If
        If Val(Mid(MskFrom.Text, 7, 4)) > 2500 Then
            TextFrom.Text = Val(Mid(MskFrom.Text, 7, 4)) - 543 & Mid(MskFrom.Text, 4, 2) & Mid(MskFrom.Text, 1, 2)
        Else
            TextFrom.Text = Val(Mid(MskFrom.Text, 7, 4)) & Mid(MskFrom.Text, 4, 2) & Mid(MskFrom.Text, 1, 2)
        End If
    End Sub

    Private Sub MskTo_Validated(sender As Object, e As EventArgs) Handles MskTo.Validated
        If MskTo.Text <> "  /  /" Then
            If chk_Date(MskTo.Text) = 1 Then
                MskTo.Text = "  /  /"
                MskTo.Focus()
                MskTo.SelectionStart = 0
            End If
        End If
        If Val(Mid(MskTo.Text, 7, 4)) > 2500 Then
            TextTo.Text = Val(Mid(MskTo.Text, 7, 4)) - 543 & Mid(MskTo.Text, 4, 2) & Mid(MskTo.Text, 1, 2)
        Else
            TextTo.Text = Val(Mid(MskTo.Text, 7, 4)) & Mid(MskTo.Text, 4, 2) & Mid(MskTo.Text, 1, 2)
        End If
    End Sub

    Private Sub MskNew_Validated(sender As Object, e As EventArgs) Handles MskNew.Validated
        If MskNew.Text <> "  /  /" Then
            If chk_Date(MskNew.Text) = 1 Then
                MskNew.Text = "  /  /"
                MskNew.Focus()
                MskNew.SelectionStart = 0
            End If
        End If
    End Sub

    Private Sub MskRecal_Validated(sender As Object, e As EventArgs) Handles MskRecal.Validated
        If MskRecal.Text <> "  /  /" Then
            If chk_Date(MskRecal.Text) = 1 Then
                MskRecal.Text = "  /  /"
                MskRecal.Focus()
                MskRecal.SelectionStart = 0
            End If
        End If
    End Sub

    Private Sub TextPayPeriod_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextPayPeriod.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("This field is only Numeric", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub
    Private Sub TextPayPeriod_LostFocus(sender As Object, e As EventArgs) Handles TextPayPeriod.LostFocus
        If Trim(TextPayPeriod.Text) <> "" Then
            TextPayPeriod.Text = Format(CDbl(TextPayPeriod.Text), "#,##0.00")
        End If
    End Sub

    Private Sub TextAdd_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextAdd.KeyPress
        e.Handled = KeyNumber(TextAdd.Text, e)
    End Sub

    Private Sub TextAdd_LostFocus(sender As Object, e As EventArgs) Handles TextAdd.LostFocus
        TextAdd.Text = ShowNumber(ChkNumber(TextAdd.Text), 4)
        TextIntRate.Text = ShowNumber(ChkNumber(TextBase.Text) + ChkNumber(TextAdd.Text), 4)
    End Sub

    Private Sub TextBase_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBase.KeyPress
        e.Handled = KeyNumber(TextBase.Text, e)
    End Sub
    Private Sub TextBase_LostFocus(sender As Object, e As EventArgs) Handles TextBase.LostFocus
        TextBase.Text = ShowNumber(ChkNumber(TextBase.Text), 4)
        TextIntRate.Text = ShowNumber(ChkNumber(TextBase.Text) + ChkNumber(TextAdd.Text), 4)
    End Sub

    Private Sub TextPay_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextPay.KeyPress
        Dim allowedChars As String = "0123"
        If e.KeyChar <> ControlChars.Back Then
            If allowedChars.IndexOf(e.KeyChar) = -1 Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub TextMin_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextMin.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("This field is only Numeric", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub
    Private Sub TextMin_LostFocus(sender As Object, e As EventArgs) Handles TextMin.LostFocus
        TextMin.Text = ShowNumber(ChkNumber(TextMin.Text), 0)
    End Sub

    Private Sub TextMax_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextMax.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("This field is only Numeric", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub
    Private Sub TextMax_LostFocus(sender As Object, e As EventArgs) Handles TextMax.LostFocus
        TextMax.Text = ShowNumber(ChkNumber(TextMax.Text), 0)
        If Val(TextMax.Text) < Val(TextMin.Text) Then
            MessageBox.Show("Max Period must > Min    ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            TextMon.Text = Val(TextMax.Text) - Val(TextMin.Text) + 1
        End If
    End Sub

End Class