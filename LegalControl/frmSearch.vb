Imports System.IO

Public Class frmSearch
    Dim _FindId As String
    Dim _AppId As String
    Dim _FindMenu As String
    Dim _FindCon As String
    Dim _FindApp As String

    Public Property FrmAppId() As String
        Get
            Return _AppId
        End Get
        Set(ByVal value As String)
            _AppId = value
        End Set
    End Property

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property

    Public Property FindMenu() As String
        Get
            Return _FindMenu
        End Get
        Set(ByVal value As String)
            _FindMenu = value
        End Set
    End Property

    Public Property FindCon() As String
        Get
            Return _FindCon
        End Get
        Set(ByVal value As String)
            _FindCon = value
        End Set
    End Property
    Public Property FindApp() As String
        Get
            Return _FindApp
        End Get
        Set(ByVal value As String)
            _FindApp = value
        End Set
    End Property

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub GetLoanStatusApp()
        Dim cDBTable As String = "mControl"
        Dim cFieldID As String = "SysValue"
        Dim cFieldName As String = "SysValue2"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " ,''sysdate  Union " _
            & "Select 1," & cFieldID & ",SysValue +' : '+ SysValue2 " & cFieldName & ",sysdate sysdate from " & cDBTable & " where sysdesc1='STATUS'
               and sysdesc2='App' order by sysdate ASC"
        ds1 = GetExecuteDataSet(cSql)
        CmbLoanStatus.DataSource = ds1.Tables(0)
        CmbLoanStatus.ValueMember = cFieldID
        CmbLoanStatus.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub GetLoanStatusCon()
        Dim cDBTable As String = "mControl"
        Dim cFieldID As String = "SysValue"
        Dim cFieldName As String = "SysValue2"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " ,''sysdate  Union " _
            & "Select 1," & cFieldID & ",SysValue +' : '+ SysValue2 " & cFieldName & ",sysdate sysdate from " & cDBTable & " where sysdesc1='STATUS'
               and sysdesc2='Con' order by sysdate ASC"
        ds1 = GetExecuteDataSet(cSql)
        CmbLoanStatus.DataSource = ds1.Tables(0)
        CmbLoanStatus.ValueMember = cFieldID
        CmbLoanStatus.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub InitScreen()
        SelectApp.Text = "" : SelectID.Text = ""
        DgvView.Rows.Clear()
        ClearData()
        cboStatus.SelectedIndex = 0
        cboCollAcceptType.SelectedIndex = 0
        cboConStatus.SelectedIndex = 0
    End Sub

    Private Sub frmSearch0_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim userSQL As String = "select UserID from mUser where GroupID = 'A'"
        Dim dataTB As New DataTable
        Dim TmpAmt As Double = 0

        dataTB = GetExecuteDataTable1(userSQL)

        InitScreen()
        If FindId = "CLEAR" Then
            cboConStatus.Enabled = False
        Else
            txtConNo.Text = FindCon
            SelectID.Text = FindCon
            SelectApp.Text = FindApp
            'Me.WindowState = FormWindowState.Maximized
            '    Me.MaximumSize = New Size(1386, 768)
        End If

        If Trim(SelectID.Text) <> "" Then GetContract()

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        'FindData()
        If CmbLoanStatus.Text <> "" And rbApp.Checked = False And rbCon.Checked = False Then
            MsgBox("Please Select Search Type ", MsgBoxStyle.Information)
            CmbLoanStatus.Focus()
        End If
        SelectID.Text = ""
        SelectApp.Text = ""
        txtConNo.Text = ""
        ShowListContract()
        ClearData()
    End Sub

    Private Sub ShowListContract()
        Dim xCustName As String = ""
        Dim dtb As New DataTable
        Dim cCond As String = ""

        If txtCustID.Text <> "" Then cCond = "AppCIFNo like '%" & txtCustID.Text & "%'"

        If txtConNo.Text <> "" Then
            If cCond <> "" Then
                cCond = cCond & " and ConID like '%" & txtConNo.Text & "%'"
            Else
                cCond = "ConID like '%" & txtConNo.Text & "%'"
            End If
        End If

        If rbApp.Checked = True Then
            If cCond <> "" Then
                cCond = cCond & " and appstatus like '%" & CmbLoanStatus.SelectedValue & "%'"
            Else
                If CmbLoanStatus.Text <> "" Then
                    cCond = "appstatus =  '" & CmbLoanStatus.SelectedValue & "'"
                End If
            End If

        ElseIf rbCon.Checked = True Then
            If cCond <> "" Then
                cCond = cCond & " and ConStatus like '%" & CmbLoanStatus.SelectedValue & "%'"
            Else
                If CmbLoanStatus.Text <> "" Then
                    cCond = "ConStatus = '" & CmbLoanStatus.SelectedValue & "'"
                End If
            End If
        End If

        DgvView.Rows.Clear()
        With DgvView
            cSql = "SELECT  ConID, AppID,appstatus,ConStatus,AppCIFNo, CustFullName as CustName, BorrowName, " &
               "(ApplyType+' '+LoanReqName) as Apply, (LoanType+' '+HireName) as LoanType," &
               "Case PaymentType when '0' then 'Installment' when '1' then 'Monthly Interest' when '2' then 'Non-Installment' end as PayType," &
               "LoanAmount,CollAcceptCode, LoanBalance, substring(conid,len(conid)-3,4) as CYear, " &
               "case substring(CollAcceptCode,1,2) when '04' then '01' else substring(CollAcceptCode,1,2) end as LnGrp, " &
               "Convert(VARCHAR(10), DATEADD(yyyy,+543,CONVERT(nvarchar,FirstPayDate)),103) as Fdate  " &
               "FROM  pAppContract as a LEFT OUTER JOIN  " &
               "dbo.View_Customer as b On a.AppCIFNo = b.Cust_Code LEFT OUTER JOIN " &
               "dbo.mLoanRequest as c on a.ApplyType = c.LoanReqType LEFT OUTER JOIN " &
               "dbo.mLoanType as d on a.LoanType = d.HireID "
            If cCond <> "" Then
                cSql += "where " & cCond & " order by  LnGrp,CYear desc,ConID"
            Else
                cSql += " order by  LnGrp,CYear desc,ConID"
            End If
            dtb = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtb.Rows.Count - 1

                xCustName = ChkNull(dtb.Rows(i).Item("CustName")) & " " & ChkNull(dtb.Rows(i).Item("BorrowName"))

                If dtb.Rows.Count > 0 Then
                    .Rows.Add(ChkNull(dtb.Rows(i).Item("CYear")), dtb.Rows(i).Item("ConID"), ChkNull(dtb.Rows(i).Item("AppID")),
                                        ChkNull(dtb.Rows(i).Item("AppStatus")), ChkNull(dtb.Rows(i).Item("ConStatus")),
                                        dtb.Rows(i).Item("AppCIFNo"), xCustName, ChkNull(dtb.Rows(i).Item("LoanType")),
                                        ShowNumber(dtb.Rows(i).Item("LoanAmount")), ShowNumber(dtb.Rows(i).Item("LoanBalance")),
                                        ChkNull(dtb.Rows(i).Item("Fdate")), ChkNull(dtb.Rows(i).Item("LnGrp")))
                End If
                dtb.Dispose()
            Next

        End With

    End Sub

    Private Sub ShowCountfromDatatable(d As DataTable)
        'lblCount.Text = "ผลการค้นหา : " & d.Rows.Count & " Records"
    End Sub

    Private Sub lvData_DoubleClick(sender As Object, e As EventArgs) Handles lvData2.DoubleClick
        MskDate.Text = lvData2.FocusedItem.SubItems(2).Text()
        GetLoanAmount()
        Dim cFrm As New FrmAppOpen
        If Me.FindId = "CLEAR" Then
            FrmAppId = lvData2.FocusedItem.SubItems(1).Text()
            Me.Close()
        End If

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub BtnViewApp_Click(sender As Object, e As EventArgs) Handles BtnViewApp.Click
        Dim cFrm As New FrmAppOpen
        If Trim(SelectID.Text) = "" Then Exit Sub
        PanelDebt.Visible = False
        PanelDetail.Visible = False
        cFrm.FindId = "Query"
        'cFrm.MdiParent = frmMain
        cFrm.LoadApp(SelectApp.Text)
        cFrm.ShowDialog()

    End Sub

    Private Sub ClearData()
        TextLoan1.Text = "" : TextLoan2.Text = "" : TextLeft.Text = "" : TextDefault.Text = "" : TextNPADate.Visible = False
        TextStart.Text = "" : TextExpiry.Text = "" : TextLastPay.Text = "" : TextNPA.Text = "" : TextNPADate.Text = ""
        TextClose.Text = "" : TextTrans.Text = "" : TextStatus.Text = "" : TextProduct.Text = ""
    End Sub

    Private Sub GetContract()
        Dim TmpAmt As Double = 0
        Dim TmpCIF As String = ""
        Dim TmpDate As String = ""
        Dim dDate1 As Date

        ClearData()
        cSql = "Select * from pAppContract where ConID='" & Trim(SelectID.Text) & "'"
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            TmpCIF = IIf(IsDBNull(dt2.Rows(0).Item("AppCIFNo")), "", dt2.Rows(0).Item("AppCIFNo"))
            txtCustID.Text = TmpCIF
            TmpAmt = IIf(IsDBNull(dt2.Rows(0).Item("LoanAmount")), 0, dt2.Rows(0).Item("LoanAmount"))
            TextLoan1.Text = Format(TmpAmt, "#,##0.00")
            If IsDBNull(dt2.Rows(0).Item("LoanBalance")) = True Then
                TmpAmt = 0
            Else
                TmpAmt = ChkNumber(dt2.Rows(0).Item("LoanBalance"))
            End If
            TextLoan2.Text = Format(TmpAmt, "#,##0.00")
            TextProduct.Text = IIf(IsDBNull(dt2.Rows(0).Item("CollAcceptCode")), "", dt2.Rows(0).Item("CollAcceptCode"))
            TmpDate = IIf(IsDBNull(dt2.Rows(0).Item("StartDate")), "", dt2.Rows(0).Item("StartDate"))
            If TmpDate <> "" Then
                TmpDate = CDate(TmpDate).ToString("dd/MM/yyyy", engDateFormat)
                TextStart.Text = Mid(TmpDate, 1, 6) & Val(Mid(TmpDate, 7, 4)) + 543
            End If
            TmpDate = IIf(IsDBNull(dt2.Rows(0).Item("ExpiryDate")), "", dt2.Rows(0).Item("ExpiryDate"))
            If TmpDate <> "" Then
                TmpDate = CDate(TmpDate).ToString("dd/MM/yyyy", engDateFormat)
                TextExpiry.Text = Mid(TmpDate, 1, 6) & Val(Mid(TmpDate, 7, 4)) + 543
            End If
            TmpDate = IIf(IsDBNull(dt2.Rows(0).Item("LastPayDate")), "", dt2.Rows(0).Item("LastPayDate"))
            If TmpDate <> "" Then
                TmpDate = CDate(TmpDate).ToString("dd/MM/yyyy", engDateFormat)
                TextLastPay.Text = Mid(TmpDate, 1, 6) & Val(Mid(TmpDate, 7, 4)) + 543
            End If
            TextStatus.Text = IIf(IsDBNull(dt2.Rows(0).Item("ConStatus")), "", dt2.Rows(0).Item("ConStatus"))
            TmpDate = IIf(IsDBNull(dt2.Rows(0).Item("CloseDate")), "", dt2.Rows(0).Item("CloseDate"))
            If Trim(TmpDate) = "" Then
                TextClose.Text = ""
            Else
                dDate1 = CDate(dt2.Rows(0).Item("CloseDate"))
                TextClose.Text = dDate1.ToString("dd/MM/yyyy", engDateFormat)
                If Val(Mid(TextClose.Text, 7, 4)) < 2500 Then TextClose.Text = Mid(TextClose.Text, 1, 6) & Val(Mid(TextClose.Text, 7, 4)) + 543
            End If

            TmpDate = IIf(IsDBNull(dt2.Rows(0).Item("EffectiveDate")), "", dt2.Rows(0).Item("EffectiveDate"))
            If Trim(TmpDate) = "" Then
                TextTrans.Text = "__/__/____"
            Else
                If Val(Mid(TmpDate, 7, 4)) < 2500 Then TmpDate = Val(Mid(TmpDate, 1, 4)) + 543 & Mid(TmpDate, 5, 4)
                TextTrans.Text = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4)
            End If
        End If

        CallCustName()

        cSql = "Select * from pAppContract_Detail  where ConID='" & Trim(SelectID.Text) & "'"
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            TextNPA.Text = IIf(IsDBNull(dt2.Rows(0).Item("ChkFlag")), "", dt2.Rows(0).Item("ChkFlag"))
            TmpDate = IIf(IsDBNull(dt2.Rows(0).Item("ChkDate")), "", dt2.Rows(0).Item("ChkDate"))
            If Trim(TmpDate) = "" Then
                TextNPADate.Visible = False
                TextNPADate.Text = ""
            Else
                TextNPADate.Visible = True
                If Val(Mid(TmpDate, 7, 4)) < 2500 Then TmpDate = Val(Mid(TmpDate, 1, 4)) + 543 & Mid(TmpDate, 5, 4)
                TextNPADate.Text = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4)
            End If
        End If
        Me.Refresh
    End Sub

    Private Sub CallCustName()
        Dim dtc As New DataTable
        Dim i As Integer = 0

        cSql = "select CustFullName as Fullname from View_Customer Where Cust_Code='" & Trim(txtCustID.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtCustName.Text = ChkNull(dtc.Rows(0).Item("Fullname").ToString)
        End If

    End Sub

    Private Sub BtnDraw_Click(sender As Object, e As EventArgs) Handles BtnDraw.Click
        If Trim(SelectID.Text) = "" Then Exit Sub
        Dim cFrm As New frmGenConExp
        Dim frmFind As New frmGenConExp
        PanelDebt.Visible = False
        PanelDetail.Visible = False
        frmFind.FindId = "QUERYdraw"
        frmFind.LoadApp(SelectApp.Text)
        frmFind.ShowDialog()
    End Sub

    Private Sub BtnClose_Click(sender As Object, e As EventArgs) Handles BtnClose.Click
        PanelDebt.Visible = False
        lvData2.Clear()
        FindMenu = ""
    End Sub

    Private Sub BtnDebt_Click(sender As Object, e As EventArgs) Handles BtnDebt.Click
        If Trim(SelectID.Text) = "" Then Exit Sub
        BtnExport.Visible = True
        BtnSeq0.Visible = True
        PanelDebt.Visible = True
        PanelDetail.Visible = False
        PanelSumAmount.Visible = True
        LbNAME.Text = "List Payment Period (Expected)"
        TextIntC.Text = "" : TextPrinc.Text = "" : TextTotal.Text = ""
        TextIntPend.Text = "" : TextSumInt.Text = ""
        PanelDebt.BringToFront()
        FindMenu = "PayPeriod"
        FindDebt("CURRENT")
    End Sub

    Private Sub FindDebt(asCall As String)
        HeaderDebt()
        Dim check As Boolean = True
        If asCall = "HISTORY" Then
            cSql = "SELECT  * FROM  pAppIntCalulate_Hist  where ConID='" & SelectID.Text & "' And Monend in ('M','X','R')   " _
                    & " And isnull(PayPno,0) >= 0  And  AppSeq = 0  Order by DayNo "  'And (Round(PrincDEC,2) > 0 or Round(IntDEC,2) > 0) 
        Else
            cSql = "SELECT  * FROM  pAppIntCalulate  where ConID='" & SelectID.Text & "' And Monend in ('M','X','R')   " _
                    & " And isnull(PayPno,0) >= 0  Order by DayNo "  'And (Round(PrincDEC,2) > 0 or Round(IntDEC,2) > 0) 
        End If
        RefreshDebt()
    End Sub

    Private Sub HeaderDebt()
        lvData2.Clear()
        lvData2.View = View.Details
        lvData2.GridLines = True
        lvData2.FullRowSelect = True
        lvData2.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvData2.Columns.Add("", 5, HorizontalAlignment.Left)
        lvData2.Columns.Add("No.", 35, HorizontalAlignment.Left)
        lvData2.Columns.Add("Paydate", 80, HorizontalAlignment.Left)
        lvData2.Columns.Add("Days", 40, HorizontalAlignment.Left)
        lvData2.Columns.Add("PeriodPay", 80, HorizontalAlignment.Right)
        lvData2.Columns.Add("Period Princ", 80, HorizontalAlignment.Right)
        lvData2.Columns.Add("Period Int.", 80, HorizontalAlignment.Right)
        lvData2.Columns.Add("PrincBAL", 90, HorizontalAlignment.Right)
        lvData2.Columns.Add("Principle", 90, HorizontalAlignment.Right)
        lvData2.Columns.Add("Int.Rate", 50, HorizontalAlignment.Right)
        lvData2.Columns.Add("Int.Amt", 0, HorizontalAlignment.Right)
        lvData2.Columns.Add("Int.Sum", 0, HorizontalAlignment.Right)
        lvData2.Columns.Add("Paid", 40, HorizontalAlignment.Right)
        lvData2.Columns.Add("Paiddate", 80, HorizontalAlignment.Left)
        lvData2.Columns.Add("Princ.Paid", 80, HorizontalAlignment.Right)
        lvData2.Columns.Add("Int.Paid", 80, HorizontalAlignment.Right)
    End Sub

    Private Sub RefreshDebt()
        Dim TmpDate As String = ""
        Dim TmpAmt As Double = 0
        lvData2.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(16) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = IIf(IsDBNull(dt1.Rows(i).Item("PayPno")), "", dt1.Rows(i).Item("PayPno"))
            TmpDate = dt1.Rows(i).Item("CalDate")
            If TmpDate <> "" Then str(2) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543 Else str(2) = ""
            str(3) = ChkNull(dt1.Rows(i).Item("DayCal"))
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PayAmtPlan")), 0, dt1.Rows(i).Item("PayAmtPlan"))
            str(4) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PrincDEC")), 0, dt1.Rows(i).Item("PrincDEC"))  'PayPrinc
            str(5) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntDEC")), 0, dt1.Rows(i).Item("IntDEC"))  'PayInt
            str(6) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PrincBAL")), 0, dt1.Rows(i).Item("PrincBAL"))  'Principle
            str(7) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("Principle")), 0, dt1.Rows(i).Item("Principle"))  'Principle
            str(8) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntRate")), 0, dt1.Rows(i).Item("IntRate"))
            str(9) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntINC")), 0, dt1.Rows(i).Item("IntINC"))
            str(10) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntBAL")), 0, dt1.Rows(i).Item("IntBAL"))
            str(11) = Format(TmpAmt, "#,##0.00")
            str(12) = IIf(IsDBNull(dt1.Rows(i).Item("PayFlag")), "", dt1.Rows(i).Item("PayFlag"))
            TmpDate = IIf(IsDBNull(dt1.Rows(i).Item("PaidDate")), "", dt1.Rows(i).Item("PaidDate"))
            str(13) = ""
            If Trim(TmpDate) <> "" Then
                If TmpDate.Count > 8 Then
                    If TmpDate.Count = 10 Then
                        ''เคส 01/01/2550
                        If ChkNumber(TmpDate) = 0 Then
                            If Val(Mid(TmpDate, 7, 4)) > 2500 Then
                                str(13) = Mid(TmpDate, 1, 2) & "/" & Mid(TmpDate, 4, 2) & "/" & Mid(TmpDate, 7, 4)
                            Else
                                str(13) = Mid(TmpDate, 1, 2) & "/" & Mid(TmpDate, 4, 2) & "/" & Mid(TmpDate, 7, 4) + 543
                            End If
                        Else
                            str(13) = TmpDate
                        End If
                    Else
                        str(13) = TmpDate
                    End If
                Else
                    If ChkNumber(TmpDate) = 0 Then
                        str(13) = TmpDate
                    Else
                        If Val(Mid(TmpDate, 7, 4)) > 2500 Then
                            str(13) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4)
                        Else
                            str(13) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
                        End If
                    End If
                End If
            End If
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PayPrinc")), 0, dt1.Rows(i).Item("PayPrinc"))
            str(14) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PayInt")), 0, dt1.Rows(i).Item("PayInt"))
            str(15) = Format(TmpAmt, "#,##0.00")
            itm = New ListViewItem(str)
            lvData2.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub BtnEvent_Click(sender As Object, e As EventArgs) Handles BtnEvent.Click
        If Trim(SelectID.Text) = "" Then Exit Sub
        BtnExport.Visible = False
        BtnSeq0.Visible = False
        PanelDebt.Visible = True
        PanelDetail.Visible = False
        PanelSumAmount.Visible = False
        LbNAME.Text = "List Contract Movements"
        PanelDebt.BringToFront()
        FindEvent()
    End Sub

    Private Sub FindEvent()
        HeaderEvent()
        Dim check As Boolean = True
        cSql = "SELECT   SeqNo, EventDate, EventName,EventSub, EventAmount, EventInterest, PaidReNo," &
               "PaidDesc,UserDate,UserBy  FROM  pAppCardEvent Where AppID = '" & SelectApp.Text & "'  order by SeqNo "
        RefreshEvent()
    End Sub

    Private Sub HeaderEvent()
        lvData2.Clear()
        lvData2.View = View.Details
        lvData2.GridLines = True
        lvData2.FullRowSelect = True
        lvData2.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvData2.Columns.Add("", 5, HorizontalAlignment.Center)
        lvData2.Columns.Add("No.", 40, HorizontalAlignment.Center)
        lvData2.Columns.Add("Eventdate", 80, HorizontalAlignment.Left)
        lvData2.Columns.Add("EventName", 80, HorizontalAlignment.Left)
        lvData2.Columns.Add("EventSub", 80, HorizontalAlignment.Left)
        lvData2.Columns.Add("Amount", 90, HorizontalAlignment.Left)
        lvData2.Columns.Add("PaidDesc", 300, HorizontalAlignment.Left)
        lvData2.Columns.Add("PaidRef", 80, HorizontalAlignment.Center)
        lvData2.Columns.Add("UserDate", 80, HorizontalAlignment.Left)
        lvData2.Columns.Add("UserBy", 45, HorizontalAlignment.Left)
    End Sub

    Private Sub RefreshEvent()
        Dim TmpDate As String = ""
        lvData2.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(10) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("SeqNo")
            TmpDate = dt1.Rows(i).Item("EventDate")
            str(2) = ""
            If TmpDate <> "" And IsNumeric(TmpDate) Then
                str(2) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
            End If
            str(3) = dt1.Rows(i).Item("EventName")
            str(4) = ChkNull(dt1.Rows(i).Item("EventSub"))
            'lvData2.Columns.Add("EventSub", 120, HorizontalAlignment.Left)
            If IsDBNull(dt1.Rows(i).Item("EventAmount")) = True Then
                str(5) = ""
            Else
                str(5) = ShowNumber(dt1.Rows(i).Item("EventAmount"), 2)
            End If
            str(6) = IIf(IsDBNull(dt1.Rows(i).Item("PaidDesc")), "", dt1.Rows(i).Item("PaidDesc"))
            str(7) = IIf(IsDBNull(dt1.Rows(i).Item("PaidReNo")), "", dt1.Rows(i).Item("PaidReNo"))
            Dim cnewdate2 As String = ""
            Dim cHis2 As String = ""
            If Not IsDBNull(dt1.Rows(i).Item("UserDate")) Then
                Dim dDate2 As Date = CDate(dt1.Rows(i).Item("UserDate"))
                cHis2 = dDate2.ToString("yyyyMMdd HH:mm:ss", engDateFormat)
                cnewdate2 = ShowDateTimeTH(cHis2)
                str(8) = cnewdate2
            Else
                cnewdate2 = ""
                str(8) = cnewdate2
            End If
            'str(8) = IIf(IsDBNull(dt1.Rows(i).Item("UserDate")), "", dt1.Rows(i).Item("UserDate"))
            str(9) = IIf(IsDBNull(dt1.Rows(i).Item("UserBy")), "", dt1.Rows(i).Item("UserBy"))
            itm = New ListViewItem(str)
            lvData2.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub BtnInterest_Click(sender As Object, e As EventArgs) Handles BtnInterest.Click
        If Trim(SelectID.Text) = "" Then Exit Sub
        BtnExport.Visible = True
        BtnSeq0.Visible = True
        PanelDebt.Visible = True
        PanelDetail.Visible = False
        PanelSumAmount.Visible = True
        LbNAME.Text = "List Daily Interest Calcultion"
        TextIntC.Text = "" : TextPrinc.Text = "" : TextTotal.Text = "" : MaskSelDate.Text = "__/__/____"
        PanelDebt.BringToFront()
        FindMenu = "AppInt"
        FindIntHist("CURRENT")
    End Sub

    Private Sub FindIntHist(asCall As String)
        Dim DateSel As String = Date2YMDeng(MaskSelDate.Text, "")
        HeaderIntHist()
        Dim check As Boolean = True
        If asCall = "HISTORY" Then
            cSql = "SELECT   *  FROM  pAppIntCalulate_Hist Where ConID = '" & SelectID.Text & "' And AppSeq = 0  order by CalDate "
        ElseIf asCall = "CURRENT-DATE" Then
            cSql = "SELECT   *  FROM  pAppIntCalulate Where ConID = '" & SelectID.Text & "' And CalDate >= '" & DateSel & "'  order by CalDate "
        Else
            cSql = "SELECT   *  FROM  pAppIntCalulate Where ConID = '" & SelectID.Text & "'  order by CalDate "
        End If
        'AppNo, DayNo, ConID, CalDate, Principle, IntRate, IntAmt, AccumInt, SumAmt, SumInt, RunDate, PayDate, PayFlag, PayAmt, PayInt, PayPrinc
        RefreshIntHist()

    End Sub

    Private Sub HeaderIntHist()
        lvData2.Clear()
        lvData2.View = View.Details
        lvData2.GridLines = True
        lvData2.FullRowSelect = True
        lvData2.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvData2.Columns.Add("", 5, HorizontalAlignment.Left)
        lvData2.Columns.Add("No.", 40, HorizontalAlignment.Left)
        lvData2.Columns.Add("Caldate", 85, HorizontalAlignment.Left)
        lvData2.Columns.Add("Flag", 45, HorizontalAlignment.Left)
        lvData2.Columns.Add("PNo", 40, HorizontalAlignment.Left)
        lvData2.Columns.Add("Days", 40, HorizontalAlignment.Left)
        lvData2.Columns.Add("PaidAmt", 90, HorizontalAlignment.Right)
        lvData2.Columns.Add("PaidDate", 85, HorizontalAlignment.Right)
        lvData2.Columns.Add("PeriodPay", 90, HorizontalAlignment.Right)
        lvData2.Columns.Add("PrincDEC", 90, HorizontalAlignment.Right)
        lvData2.Columns.Add("Int.DEC", 85, HorizontalAlignment.Right)
        lvData2.Columns.Add("PrincBAL", 90, HorizontalAlignment.Right)
        lvData2.Columns.Add("Principle", 90, HorizontalAlignment.Right)
        lvData2.Columns.Add("Int.Rate", 70, HorizontalAlignment.Right)
        lvData2.Columns.Add("Int.INC", 85, HorizontalAlignment.Right)
        lvData2.Columns.Add("Int.BAL", 90, HorizontalAlignment.Right)
        lvData2.Columns.Add("SumPayment", 100, HorizontalAlignment.Right)
        lvData2.Columns.Add("CompoundAmt", 100, HorizontalAlignment.Right)
        lvData2.Columns.Add("PrincPending", 100, HorizontalAlignment.Right)
        lvData2.Columns.Add("IntPending", 100, HorizontalAlignment.Right)
        lvData2.Columns.Add("PayPrinc", 100, HorizontalAlignment.Right)
        lvData2.Columns.Add("PayInt", 100, HorizontalAlignment.Right)
    End Sub

    Private Sub RefreshIntHist()
        Dim TmpDate As String = ""
        Dim TmpAmt As Double = 0
        lvData2.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(21) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("DayNo")
            TmpDate = dt1.Rows(i).Item("CalDate")
            If TmpDate <> "" Then str(2) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543

            str(3) = IIf(IsDBNull(dt1.Rows(i).Item("MonEnd")), "", dt1.Rows(i).Item("MonEnd"))
            str(4) = IIf(IsDBNull(dt1.Rows(i).Item("PayPno")), "", dt1.Rows(i).Item("PayPno"))
            str(5) = IIf(IsDBNull(dt1.Rows(i).Item("DayCal")), "", dt1.Rows(i).Item("DayCal"))

            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PaidAmt")), 0, dt1.Rows(i).Item("PaidAmt"))
            If TmpAmt > 0 Then str(6) = Format(TmpAmt, "#,##0.00") Else str(6) = ""
            TmpDate = IIf(IsDBNull(dt1.Rows(i).Item("PaidDate")), "", dt1.Rows(i).Item("PaidDate"))
            str(7) = ""
            If Trim(TmpDate) <> "" Then
                If TmpDate.Count = 8 Then
                    If ChkNumber(TmpDate) = 0 Then
                        If Val(Mid(TmpDate, 7, 4)) > 2500 Then
                            str(7) = Mid(TmpDate, 1, 2) & "/" & Mid(TmpDate, 4, 2) & "/" & Mid(TmpDate, 7, 4)
                        Else
                            str(7) = Mid(TmpDate, 1, 2) & "/" & Mid(TmpDate, 4, 2) & "/" & Mid(TmpDate, 7, 4) + 543
                        End If
                    Else
                        str(7) = TmpDate
                    End If
                Else
                    str(7) = TmpDate
                End If
            End If
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PayAmtPlan")), 0, dt1.Rows(i).Item("PayAmtPlan"))
            If TmpAmt > 0 Then str(8) = Format(TmpAmt, "#,##0.00") Else str(8) = ""
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PrincDEC")), 0, dt1.Rows(i).Item("PrincDEC"))
            If TmpAmt > 0 Then str(9) = Format(TmpAmt, "#,##0.00") Else str(9) = ""
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntDEC")), 0, dt1.Rows(i).Item("IntDEC"))
            str(10) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PrincBAL")), 0, dt1.Rows(i).Item("PrincBAL"))
            str(11) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("Principle")), 0, dt1.Rows(i).Item("Principle"))
            str(12) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntRate")), 0, dt1.Rows(i).Item("IntRate"))
            If TmpAmt > 0 Then str(13) = Format(TmpAmt, "#,##0.00") Else str(13) = ""
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntINC")), 0, dt1.Rows(i).Item("IntINC"))
            str(14) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntBAL")), 0, dt1.Rows(i).Item("IntBAL"))
            str(15) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("SumPrincInt")), 0, dt1.Rows(i).Item("SumPrincInt"))
            str(16) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("CompoundAmt")), 0, dt1.Rows(i).Item("CompoundAmt"))
            str(17) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PrincBF")), 0, dt1.Rows(i).Item("PrincBF"))
            str(18) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntBF")), 0, dt1.Rows(i).Item("IntBF"))
            str(19) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PayPrinc")), 0, dt1.Rows(i).Item("PayPrinc"))
            str(20) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PayInt")), 0, dt1.Rows(i).Item("PayInt"))
            str(21) = Format(TmpAmt, "#,##0.00")
            itm = New ListViewItem(str)
            lvData2.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub BtnOutsPen_Click(sender As Object, e As EventArgs) Handles BtnOutsPen.Click
        If Trim(SelectID.Text) = "" Then Exit Sub
        BtnExport.Visible = False
        BtnSeq0.Visible = False
        PanelDebt.Visible = True
        PanelDetail.Visible = False
        LbNAME.Text = "List Interest Penalty Calculation"
        PanelDebt.BringToFront()
        FindPenalty()
    End Sub

    Private Sub FindPenalty()
        HeaderPenalty()
        Dim check As Boolean = True
        cSql = "SELECT   *  FROM  pPaymentPenalty Where ConID = '" & SelectID.Text & "'  order by CounterRef, Payno "
        RefreshPenalty()

    End Sub

    Private Sub HeaderPenalty()
        lvData2.Clear()
        lvData2.View = View.Details
        lvData2.GridLines = True
        lvData2.FullRowSelect = True
        lvData2.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvData2.Columns.Add("", 2, HorizontalAlignment.Center)
        lvData2.Columns.Add("CounterRef", 83, HorizontalAlignment.Center)
        lvData2.Columns.Add("Pno", 35, HorizontalAlignment.Center)
        lvData2.Columns.Add("PeriodDate", 72, HorizontalAlignment.Left)
        lvData2.Columns.Add("PenaltyDate", 72, HorizontalAlignment.Left)
        lvData2.Columns.Add("Days", 85, HorizontalAlignment.Center)
        lvData2.Columns.Add("Princ.Cal", 90, HorizontalAlignment.Right)
        lvData2.Columns.Add("IntRate", 90, HorizontalAlignment.Right)
        lvData2.Columns.Add("Penalty", 45, HorizontalAlignment.Right)
    End Sub

    Private Sub RefreshPenalty()
        Dim TmpDate As String = ""
        Dim TmpAmt As Double = 0
        'Payno, PeriodDate, CalDate,CalDay,Outs_Amt,  PenRate, Penalty
        lvData2.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(9) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("CounterRef")
            str(2) = dt1.Rows(i).Item("Payno")
            TmpDate = dt1.Rows(i).Item("PeriodDate")
            str(3) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Val(Mid(TmpDate, 1, 4)) + 543
            TmpDate = dt1.Rows(i).Item("CalDate")
            str(4) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Val(Mid(TmpDate, 1, 4)) + 543
            str(5) = Format(dt1.Rows(i).Item("CalDay"), "##0")
            str(6) = Format(dt1.Rows(i).Item("Outs_Amt"), "#,##0.00")
            str(7) = Format(dt1.Rows(i).Item("PenRate"), "#,##0.00")
            str(8) = Format(dt1.Rows(i).Item("Penalty"), "#,##0.00")
            itm = New ListViewItem(str)
            lvData2.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub BtnPaidHist_Click(sender As Object, e As EventArgs) Handles BtnPaidHist.Click
        If Trim(SelectID.Text) = "" Then Exit Sub
        PanelDebt.Visible = False
        PanelDetail.Visible = True
        TextCounter.Text = ""
        ListV.Clear()
        PanelDetail.BringToFront()
        FindPayMain()
        FindPaidDetail("NEW")
    End Sub

    Private Sub FindPayMain()
        HeadPayMain()
        Dim check As Boolean = True
        cSql = "SELECT  *  FROM  pPaymentMain Where ConID = '" & SelectID.Text & "'   order by CounterRef "
        RefreshPayMain()

    End Sub

    Private Sub HeadPayMain()
        ListV.Clear()
        ListV.View = View.Details
        ListV.GridLines = True
        ListV.FullRowSelect = True
        ListV.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListV.Columns.Add("", 2, HorizontalAlignment.Center)
        ListV.Columns.Add("ConID", 83, HorizontalAlignment.Center)
        ListV.Columns.Add("CounterRef", 87, HorizontalAlignment.Center)
        ListV.Columns.Add("Stat", 35, HorizontalAlignment.Center)
        ListV.Columns.Add("PayDate", 72, HorizontalAlignment.Left)
        ListV.Columns.Add("ReceiptNo", 80, HorizontalAlignment.Left)
        ListV.Columns.Add("Princ.Pay", 90, HorizontalAlignment.Right)
        ListV.Columns.Add("Int.Pay", 85, HorizontalAlignment.Right)
        ListV.Columns.Add("Paid Amount", 90, HorizontalAlignment.Right)
        ListV.Columns.Add("PayDesc", 70, HorizontalAlignment.Left)
        ListV.Columns.Add("Flag", 40, HorizontalAlignment.Left)
        ListV.Columns.Add("RunDate", 80, HorizontalAlignment.Left)
        ListV.Columns.Add("Remark", 200, HorizontalAlignment.Left)
        'CounterRef, PayDate, ConID, PayNo, PaidAmt, PrinAmt, IntAmt, ReceiptNo, PayDesc, Flag, RunDate
    End Sub

    Private Sub RefreshPayMain()
        Dim TmpDate As String = ""
        Dim TmpAmt As Double = 0
        ListV.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(13) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("ConID")
            str(2) = dt1.Rows(i).Item("CounterRef")
            str(3) = IIf(IsDBNull(dt1.Rows(i).Item("RecStatus")), "", dt1.Rows(i).Item("RecStatus"))
            TmpDate = dt1.Rows(i).Item("PayDate")
            str(4) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Val(Mid(TmpDate, 1, 4)) + 543
            str(5) = IIf(IsDBNull(dt1.Rows(i).Item("ReceiptNo")), "", dt1.Rows(i).Item("ReceiptNo"))
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PrinAmt")), 0, dt1.Rows(i).Item("PrinAmt"))
            str(6) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntAmt")), 0, dt1.Rows(i).Item("IntAmt"))
            str(7) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PaidAmt")), 0, dt1.Rows(i).Item("PaidAmt"))
            str(8) = Format(TmpAmt, "#,##0.00")
            str(9) = IIf(IsDBNull(dt1.Rows(i).Item("PayDesc")), "", dt1.Rows(i).Item("PayDesc"))
            str(10) = IIf(IsDBNull(dt1.Rows(i).Item("Flag")), "", dt1.Rows(i).Item("Flag"))
            str(11) = IIf(IsDBNull(dt1.Rows(i).Item("UpdateDate")), "__/__/____", Format(dt1.Rows(i).Item("UpdateDate"), "dd/MM/yyyy"))
            str(12) = IIf(IsDBNull(dt1.Rows(i).Item("cRemark")), "", dt1.Rows(i).Item("cRemark"))

            itm = New ListViewItem(str)
            ListV.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub BtnExport_Click(sender As Object, e As EventArgs) Handles BtnExport.Click
        Dim cSource As String = ""
        Dim wk_text As String = ""
        Dim cFileName As String = ""
        Dim TypeGen As String = ""
        Dim SelectConID As String = ""

        If FindMenu = "AppInt" Then
            If MsgBox("Confirm To Export Daily Interest To Excel ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        ElseIf FindMenu = "PayPeriod" Then
            If MsgBox("Confirm To Export Monthly Period To Excel ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        Else
            Exit Sub
        End If

        SelectConID = Replace(SelectID.Text, "/", "_")
        SelectConID = Replace(SelectConID, ".", "")

        TypeGen = ".csv" '.csv = excel .txt = textfile
        cFileName = "\LoanCard_" & Trim(SelectConID) & TypeGen   '& Trim(SelectApp.Text) & TypeGen

        ' Dim sw As New StreamWriter(cSource, False, Encoding.GetEncoding("windows-874"))
        cSource = cPathDoc & cFileName
        Dim se As System.IO.StreamWriter

        Try
            If File.Exists(cSource) Then
                File.Delete(cSource)
            End If
            se = My.Computer.FileSystem.OpenTextFileWriter(cSource, False, System.Text.Encoding.GetEncoding(874))

            If FindMenu = "AppInt" Then
                wk_text = "AppID,ConID,DayNo,CalDate,MonEnd,PayPno," _
                           & "DayCal,PaidAmt,PayAmtPlan,PrincDEC,PrincPend,IntRate,PrincBAL,Principle,IntDEC,IntINC,IntPend,IntBAL," _
                           & "SumPrincInt,CompoundAmt,PayPrinc,PayInt "
                se.WriteLine(wk_text)

                cSql = "select AppID,ConID,DayNo,SUBSTRING(CalDate, 7, 2)+'/'+SUBSTRING(CalDate, 5, 2)+'/'+" _
                               & "cast(cast(substring(convert(char(10),CalDate,103),1,4) as int)+543 as nvarchar)" _
                               & "as CalDate,MonEnd,PayPno," _
                               & "DayCal,PaidAmt,PayAmtPlan,PrincDEC,PrincBF,IntRate,PrincBAL,Principle,IntDEC,IntINC,IntBF,IntBAL," _
                               & "SumPrincInt,CompoundAmt,PayPrinc,PayInt " _
                               & "From pAppIntCalulate where AppID = '" & SelectApp.Text & "' order by DayNo asc "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                For i = 0 To dt1.Rows.Count - 1
                    wk_text = ""
                    For j = 0 To 21
                        wk_text = wk_text & "," & dt1.Rows(i).Item(j)
                    Next
                    wk_text = Mid(wk_text, 2)
                    se.WriteLine(wk_text)
                Next

            ElseIf FindMenu = "PayPeriod" Then
                wk_text = "AppID,ConID,DayNo,CalDate,PayPno," _
                         & "DayCal,PayAmtPlan,PrincDEC,IntRate,PrincBAL,Principle,IntDEC,IntINC,IntBAL," _
                         & "SumPrincInt,CompoundAmt,PlanCompound "
                se.WriteLine(wk_text)

                cSql = "select AppID,ConID,DayNo,SUBSTRING(CalDate, 7, 2)+'/'+SUBSTRING(CalDate, 5, 2)+'/'+" _
                               & "cast(cast(substring(convert(char(10),CalDate,103),1,4) as int)+543 as nvarchar)" _
                               & "as CalDate,PayPno," _
                               & "DayCal,PayAmtPlan,PrincDEC,IntRate,PrincBAL,Principle,IntDEC,IntINC,IntBAL," _
                               & "SumPrincInt,CompoundAmt,PlanCompound " _
                               & "From pAppIntCalulate where AppID = '" & SelectApp.Text & "' and MonEnd='m' and PayPno > 0  order by DayNo asc "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                For i = 0 To dt1.Rows.Count - 1
                    wk_text = ""
                    For j = 0 To 16
                        wk_text = wk_text & "," & dt1.Rows(i).Item(j)
                    Next
                    wk_text = Mid(wk_text, 2)
                    se.WriteLine(wk_text)
                Next
            End If

            se.Flush()
            se.Close()
            dt1.Dispose()
            MsgBox("Export Completed", MsgBoxStyle.Information)
            Process.Start(cSource)

        Catch ex As Exception
            MsgBox("Please Close Old Excel file to Export New Excel File", MsgBoxStyle.Information)
            'MsgBox(ex.ToString(), MsgBoxStyle.Critical)
            If se IsNot Nothing Then
                se.Flush()
                se.Close()
            End If
        End Try

    End Sub

    Private Sub cmdFindCust_Click(sender As Object, e As EventArgs) Handles cmdFindCust.Click

        Dim frmFind As New frmFindCIF
        frmFind.FindId = FindId
        Dim result As DialogResult = frmFind.ShowDialog()
        If result = DialogResult.OK Then
            txtCustID.Text = frmFind.FindId
            txtCustID.Focus()
        End If

        ShowListContract()

    End Sub

    Private Sub txtCustID_TextChanged(sender As Object, e As EventArgs) Handles txtCustID.TextChanged
        CallCustName()
        InitScreen()
        ShowListContract()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        InitScreen()
        SelectID.Text = "" : txtCustID.Text = ""
        SelectApp.Text = "" : txtCustName.Text = ""
        DgvView.Rows.Clear()
        lvData2.Clear()
        rbApp.Checked = False
        rbCon.Checked = False
        CmbLoanStatus.SelectedIndex = -1
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        PanelDetail.Visible = False
    End Sub

    Private Sub ListV2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListV.SelectedIndexChanged
        TextCounter.Text = ListV.FocusedItem.SubItems(2).Text()
        FindPaidDetail("EDIT")
    End Sub

    Private Sub FindPaidDetail(asCall As String)
        HeaderPaidDetail()
        Dim check As Boolean = True
        If Trim(asCall) = "NEW" Then
            TextCounter.Text = ""
            cSql = "SELECT   *  FROM  pPaymentMPaid Where ConID = '" & SelectID.Text & "'  order by CounterRef,PNo "
        Else
            cSql = "SELECT   *  FROM  pPaymentMPaid Where ConID = '" & SelectID.Text & "'  " _
                    & " And CounterRef =  '" & TextCounter.Text & "' order by PNo "
        End If
        RefreshPaidDetail()
    End Sub

    Private Sub HeaderPaidDetail()
        ListV2.Clear()
        ListV2.View = View.Details
        ListV2.GridLines = True
        ListV2.FullRowSelect = True
        ListV2.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListV2.Columns.Add("", 2, HorizontalAlignment.Center)
        ListV2.Columns.Add("RecvNo", 83, HorizontalAlignment.Center)
        ListV2.Columns.Add("Pno", 35, HorizontalAlignment.Center)
        ListV2.Columns.Add("PeriodDate", 72, HorizontalAlignment.Left)
        ListV2.Columns.Add("PayDate", 72, HorizontalAlignment.Left)
        ListV2.Columns.Add("Princ.Pay", 85, HorizontalAlignment.Right)
        ListV2.Columns.Add("Int.Pay", 85, HorizontalAlignment.Right)
        ListV2.Columns.Add("TotalPay", 85, HorizontalAlignment.Right)
        ListV2.Columns.Add("Int.Balance", 80, HorizontalAlignment.Right)
        ListV2.Columns.Add("Penalty Int.", 75, HorizontalAlignment.Right)
        ListV2.Columns.Add("Princ", 0, HorizontalAlignment.Right)
        ListV2.Columns.Add("Princ.Cal", 0, HorizontalAlignment.Right)
        ListV2.Columns.Add("Int.Cal", 0, HorizontalAlignment.Right)
        ListV2.Columns.Add("Int.Pending", 85, HorizontalAlignment.Right)
        ListV2.Columns.Add("Int.Left", 85, HorizontalAlignment.Right)
        ListV2.Columns.Add("PrincLeft", 85, HorizontalAlignment.Right)
        ListV2.Columns.Add("Flag", 35, HorizontalAlignment.Center)
    End Sub

    Private Sub RefreshPaidDetail()
        Dim TmpDate As String = ""
        Dim TmpAmt As Double = 0
        ListV2.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(17) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("CounterRef")
            str(2) = dt1.Rows(i).Item("PNo")
            TmpDate = dt1.Rows(i).Item("PDate")
            str(3) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Val(Mid(TmpDate, 1, 4)) + 543
            TmpDate = dt1.Rows(i).Item("PaidDate")
            If Trim(TmpDate) <> "" Then
                If TmpDate.Count > 8 Then
                    If ChkNumber(TmpDate) = 0 Then
                        If Val(Mid(TmpDate, 7, 4)) > 2500 Then
                            str(4) = Mid(TmpDate, 1, 2) & "/" & Mid(TmpDate, 4, 2) & "/" & Mid(TmpDate, 7, 4)
                        Else
                            str(4) = Mid(TmpDate, 1, 2) & "/" & Mid(TmpDate, 4, 2) & "/" & Mid(TmpDate, 7, 4) + 543
                        End If
                    Else
                        str(4) = TmpDate
                    End If
                Else
                    If ChkNumber(TmpDate) = 0 Then
                        str(4) = TmpDate
                    Else
                        If Val(Mid(TmpDate, 7, 4)) > 2500 Then
                            str(4) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4)
                        Else
                            str(4) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
                        End If

                    End If
                End If
            End If
            str(5) = Format(dt1.Rows(i).Item("PrincPay"), "#,##0.00")
            str(6) = Format(dt1.Rows(i).Item("IntPay"), "#,##0.00")
            str(7) = Format(dt1.Rows(i).Item("PrincPay") + dt1.Rows(i).Item("IntPay"), "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntBalance")), 0, dt1.Rows(i).Item("IntBalance"))
            str(8) = Format(TmpAmt, "#,##0.00")
            str(9) = Format(dt1.Rows(i).Item("Penalty"), "#,##0.00")
            TmpAmt = 0 'IIf(IsDBNull(dt1.Rows(i).Item("Principle")), 0, dt1.Rows(i).Item("Principle"))
            str(10) = Format(TmpAmt, "#,##0.00")
            TmpAmt = 0 ' IIf(IsDBNull(dt1.Rows(i).Item("CalPrinc")), 0, dt1.Rows(i).Item("CalPrinc"))
            str(11) = Format(TmpAmt, "#,##0.00")
            TmpAmt = 0 ' IIf(IsDBNull(dt1.Rows(i).Item("CalInt")), 0, dt1.Rows(i).Item("CalInt"))
            str(12) = Format(TmpAmt, "#,##0.00")
            TmpAmt = 0 ' IIf(IsDBNull(dt1.Rows(i).Item("IntSumAmt")), 0, dt1.Rows(i).Item("IntSumAmt"))
            str(13) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("IntLeft")), 0, dt1.Rows(i).Item("IntLeft"))
            str(14) = Format(TmpAmt, "#,##0.00")
            TmpAmt = IIf(IsDBNull(dt1.Rows(i).Item("PricLeft")), 0, dt1.Rows(i).Item("PricLeft"))
            str(15) = Format(TmpAmt, "#,##0.00")
            str(16) = IIf(IsDBNull(dt1.Rows(i).Item("IntCalFlag")), "", dt1.Rows(i).Item("IntCalFlag"))
            itm = New ListViewItem(str)
            ListV2.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub SendMail(MailTo As String, MailCC As String, MailBCC As String,
                              MailFile1 As String, MailFile2 As String, MailFile3 As String, MailSubject As String,
                              MailMessage As String, MailUserID As String, MailUserPass As String)
        Dim sCommand As String
        Dim aswait As String
        '   "v_saravut@hotmail.com|||SentLetter.pdf|||subject|message|sarawut@is-professional.com|eve2522"
        sCommand = Application.StartupPath & "\" & "CLCSendMailLoan.exe " & MailTo & "|" & MailCC & "|" & MailBCC & "|" & MailFile1 & "|" & MailFile2 & "|" & MailFile3 & "|" & MailSubject & "|" & MailMessage & "|" & MailUserID & "|" & MailUserPass
        aswait = Shell(Trim(sCommand), vbHide, True)
    End Sub

    Private Sub MaskMortDate_MouseDown(sender As Object, e As MouseEventArgs)
        If MaskMortDate.Checked = False Then ClsDTP(MaskMortDate)
    End Sub

    Private Sub MaskMortDate_ValueChanged(sender As Object, e As EventArgs)
        If MaskMortDate.Checked = False Then
            MaskMortDate.CustomFormat = " "
            MaskMortDate.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskMortDate.Value.Year
            Dim yTH As String = ""
            MaskMortDate.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskMortDate.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskMortDate.CustomFormat = yTH
        End If
    End Sub
    Private Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
    End Sub

    Private Sub ShowMortDetails()
        Dim dtd As New DataTable
        ClsDTP(MaskMortDate)

        cSql = "select * from pAppJuControl where ConID = '" & SelectID.Text & "' and AppID = '" & SelectApp.Text & "'  "
        dtd = modCommon.GetExecuteDataTable1(cSql)
        If dtd.Rows.Count > 0 Then
            '' M = ปลอดจำนอง R = ไถ่ถอน P pawn = จำนอง
            If ChkNull(dtd.Rows(0).Item("SendType").ToString) = "M" Then
                cmbMortType.SelectedItem = "ปลอดจำนอง"
            ElseIf ChkNull(dtd.Rows(0).Item("SendType").ToString) = "R" Then
                cmbMortType.SelectedItem = "ไถ่ถอน"
            ElseIf ChkNull(dtd.Rows(0).Item("SendType").ToString) = "P" Then
                cmbMortType.SelectedItem = "จดจำนอง"
            Else
                cmbMortType.SelectedItem = ""
            End If

            If Not IsDBNull(dtd.Rows(0).Item("SentDate")) Then
                MaskMortDate.Checked = True
                MaskMortDate.Value = dtd.Rows(0).Item("SentDate")
            Else
                ClsDTP(MaskMortDate)
            End If

        End If
    End Sub
    'Private Sub ShowTermTemp()
    '    Dim dtd As New DataTable
    '    Dim cTaskName As String = ""
    '    Dim cYearAndMonth As Decimal = 0
    '    Dim cYear As Integer = 0
    '    Dim cMonth As Integer = 0
    '    Dim cYearLocation As Integer = 0
    '    Dim cMonthLocation As Integer = 0
    '    Dim cAllCoBorrow As String = ""
    '    Dim cCoNo As String = ""
    '    Dim cCoName As String = ""

    '    Dim cDrawtype As String = ""
    '    Dim cIntrate As String = ""
    '    dgvTerm.Rows.Clear()
    '    With dgvTerm
    '        If CmbCollReq.SelectedValue = "01" Then
    '            cSql = "select * from pAppTempSetup where AppID ='777777' "
    '        ElseIf CmbCollReq.SelectedValue = "02" Then
    '            cSql = "select * from pAppTempSetup where AppID ='888888' "
    '        ElseIf CmbCollReq.SelectedValue = "03" Then
    '            cSql = "select * from pAppTempSetup where AppID ='999999' "
    '        Else
    '            cSql = "select * from pAppTempSetup where AppID ='777777' "
    '        End If
    '        dtd = GetExecuteDataTable1(cSql)
    '        Dim i As Integer = 0
    '        For i = 0 To dtd.Rows.Count - 1
    '            If dtd.Rows.Count > 0 Then
    '                cTaskName = dtd.Rows(i).Item("Taskdetail")
    '                '==ผู้กู้====
    '                cTaskName = cTaskName.Replace("#borr#", txtCustName.Text)
    '                If DgvCoBorrow.Rows.Count > 0 Then
    '                    For x = 0 To DgvCoBorrow.Rows.Count - 1

    '                        cCoNo = DgvCoBorrow.Rows(x).Cells(0).Value
    '                        cCoNo = ChkNumber(cCoNo) + 1
    '                        cCoName = DgvCoBorrow.Rows(x).Cells(4).Value

    '                        If x = 0 And cCoName <> "" Then
    '                            cAllCoBorrow += vbCrLf & cCoNo & ". " & cCoName & vbCrLf
    '                        ElseIf x <> 0 And cCoName <> "" Then
    '                            cAllCoBorrow += cCoNo & ". " & cCoName & vbCrLf
    '                        End If
    '                    Next

    '                Else
    '                    cAllCoBorrow = ""
    '                End If

    '                cTaskName = cTaskName.Replace("#borrco#", cAllCoBorrow)
    '                cTaskName = cTaskName.Replace("#credit#", txtAppAmount.Text)
    '                If CmbDrawType.SelectedIndex = 0 Then
    '                    cDrawtype = "เบิกรับเงินในวันทำนิติกรรมทั้งจำนวนในคราวเดียว"
    '                ElseIf CmbDrawType.SelectedIndex = 1 Then
    '                    cDrawtype = "เบิกรับเงินในวันทำนิติกรรม จำนวน " & "XXXX" & " บาท" & vbCrLf &
    '                                 "เบิกใช้วงเงินส่วนที่เหลือจำนวน " & "XXXX" & " บาท ภายใน " & "วว/ดด/ปปปป" & " เบิกใช้วงเงินแต่ละครั้งไม่น้อยกว่า " & "XXXXX" & " บาท"
    '                End If
    '                cTaskName = cTaskName.Replace("#drawtype#", cDrawtype)

    '                '===วงเงินสินเชื่อ
    '                cYearAndMonth = ChkNumber(txtPeriod.Text) / 12
    '                cYearLocation = InStr(cYearAndMonth, ".")
    '                If cYearLocation = 0 Then
    '                    cYear = cYearAndMonth
    '                    cMonth = 0
    '                Else
    '                    cYear = Mid(cYearAndMonth, 1, cYearLocation)
    '                    cMonth = txtPeriod.Text - (cYear * 12)
    '                End If

    '                cTaskName = cTaskName.Replace("#pyear#", cYear)
    '                If cMonth <> 0 Then
    '                    cTaskName = cTaskName.Replace("#pmonth#", cMonth & "เดือน")
    '                Else
    '                    cTaskName = cTaskName.Replace("#pmonth#", "")
    '                End If
    '                cTaskName = cTaskName.Replace("#period#", txtPeriod.Text)
    '                cTaskName = cTaskName.Replace("#intrate#", txtIntCur.Text)
    '                cTaskName = cTaskName.Replace("#spread#", txtSpread.Text)

    '                Dim xlastrow As Integer = 0
    '                Dim TmpName2 As String = ""
    '                Dim TmpName As String = ""
    '                Dim cInstallment As String = ""
    '                Dim t As Integer = 0
    '                If CmbCollReq.SelectedValue <> "" And CmbCollReq.SelectedValue <> "02" Then
    '                    cSql = "Select * from  pAppInterestRate where AppID ='" & lblAppID.Text & "' "
    '                    dt1 = GetExecuteDataTable1(cSql)
    '                    For t = 0 To dt1.Rows.Count - 1
    '                        Dim Paytype As String = ""
    '                        xlastrow = dt1.Rows.Count - 1
    '                        If dt1.Rows(t).Item("PayType") = 1 Then
    '                            Paytype = "ชำระเฉพาะดอกเบี้ย"
    '                        ElseIf dt1.Rows(t).Item("PayType") = 0 Then
    '                            'ElseIf dt1.Rows(t).Item("PayType") <> 1 Then
    '                            Paytype = "ชำระงวดละ " & ShowNumber(dt1.Rows(t).Item("PeriodAmt"), 0) & " บาท"
    '                        End If

    '                        If t <> xlastrow Then
    '                            TmpName = "งวดที่" & " " & dt1.Rows(t).Item("MinNo") & " - " & ChkNumber(dt1.Rows(t).Item("MaxNo")) & " " & Paytype & vbCrLf
    '                        ElseIf t = xlastrow Then
    '                            TmpName = "งวดที่" & " " & dt1.Rows(t).Item("MinNo") & " - " & ChkNumber(dt1.Rows(t).Item("MaxNo")) - 1 & " " & Paytype & vbCrLf
    '                        End If
    '                        TmpName2 += TmpName
    '                        dt1.Dispose()
    '                    Next t
    '                ElseIf CmbCollReq.SelectedValue <> "" And CmbCollReq.SelectedValue = "02" Then
    '                    cSql = "Select * from  pAppInterestRate where AppID ='" & lblAppID.Text & "' "
    '                    dt1 = GetExecuteDataTable1(cSql)
    '                    For t = 0 To dt1.Rows.Count - 1
    '                        Dim Paytype As String = ""

    '                        'If dt1.Rows(t).Item("PayType") = 1 Then
    '                        '    Paytype = "ชำระสินไถ่ จำนวน"
    '                        'ElseIf dt1.Rows(t).Item("PayType") = 0 Then
    '                        '    Paytype = "ชำระสินไถ่ จำนวน " & ShowNumber(dt1.Rows(t).Item("PeriodAmt"), 0) & " บาท"
    '                        'End If
    '                        Paytype = "ชำระสินไถ่ จำนวน " & ShowNumber(dt1.Rows(t).Item("PeriodAmt"), 0) & " บาท"

    '                        TmpName = "งวดที่" & " " & dt1.Rows(t).Item("MinNo") & " - " & dt1.Rows(t).Item("MaxNo") & " " & Paytype & vbCrLf

    '                        TmpName2 += TmpName
    '                        dt1.Dispose()
    '                    Next t
    '                End If
    '                '"งวดที่ 1 - XX ชำระเฉพาะดอกเบี้ย
    '                ' งวดที่ XX - XX ชำระงวดละ XXXXXXX บาท
    '                ' งวดสุดท้าย   ชำระเงินต้นและดอกเบี้ยคงเหลือทั้งจำนวน  (โดยประมาณ XXXXXX บาท แสดงค่างวด งวดสุดท้ายที่ต้องชำระโดยประมาณ)
    '                ' ชำระสินไถ่เดือนละ XXXX บาท และเมื่อสัญญาครบกำหนดจะชำระสินไถ่ส่วนที่เหลือ"
    '                If CmbCollReq.SelectedValue <> "" And CmbCollReq.SelectedValue <> "02" Then
    '                    cInstallment = TmpName2 & "งวดสุดท้ายชำระเงินต้นและดอกเบี้ยคงเหลือทั้งจำนวน"
    '                ElseIf CmbCollReq.SelectedValue <> "" And CmbCollReq.SelectedValue = "02" Then
    '                    cInstallment = TmpName2 & "และเมื่อสัญญาครบกำหนด จะชำระสินไถ่ส่วนที่เหลือทั้งจำนวน"
    '                End If
    '                cTaskName = cTaskName.Replace("#installment#", cInstallment)
    '                'กรณีแบบ Fixed rate 
    '                'ร้อยละ #intrate# ต่อปี
    '                'กรณีแบบ Floating rate
    '                'ร้อยละ MLR +#spread# ต่อปี (ปัจจุบันอัตราดอกเบี้ย MLR อยู่ที่ร้อยละ 9.00 ต่อปี)
    '                Dim cIntrate2 As String = ""
    '                cSql = "Select * from  pAppInterestRate where AppID ='" & lblAppID.Text & "' "
    '                dt1 = GetExecuteDataTable1(cSql)
    '                For t = 0 To dt1.Rows.Count - 1
    '                    Dim cSpread As Double
    '                    Dim cBaseIntRate As Double
    '                    Dim cSumIntRate As Double
    '                    Dim cRatetype As String = ""
    '                    cBaseIntRate = dt1.Rows(t).Item("BaseIntRate")
    '                    cSpread = dt1.Rows(t).Item("Spread")
    '                    cSumIntRate = dt1.Rows(t).Item("IntRate")
    '                    cRatetype = dt1.Rows(t).Item("RateType")

    '                    If cRatetype = "Fixed" Or cRatetype = "fixed" Or cRatetype = "fix" Then
    '                        If t = 0 Then
    '                            cIntrate = "กรณีแบบ Fixed rate" & vbCrLf &
    '                                       "ร้อยละ " & cSumIntRate & " ต่อปี"
    '                            cIntrate2 += cIntrate
    '                        Else
    '                            cIntrate = "ร้อยละ " & cSumIntRate & " ต่อปี" & vbCrLf
    '                            cIntrate2 += cIntrate
    '                        End If
    '                        cIntrate2 = cIntrate
    '                    ElseIf cRatetype <> "Fixed" And cRatetype <> "MLR" Then
    '                        If t = 0 Then
    '                            cIntrate = "กรณีแบบ Floating rate" & vbCrLf &
    '                               "ร้อยละ " & cRatetype & " " & cBaseIntRate & " + " & cSpread & " = " & cSumIntRate & " ต่อปี " & vbCrLf
    '                            cIntrate2 += cIntrate
    '                        Else
    '                            cIntrate = "ร้อยละ " & cRatetype & " " & cBaseIntRate & " + " & cSpread & " = " & cSumIntRate & " ต่อปี " & vbCrLf
    '                            cIntrate2 += cIntrate
    '                        End If
    '                        cIntrate2 += cIntrate
    '                    ElseIf cRatetype = "MLR" Then
    '                        '8.25 ต่อปี
    '                        If t = 0 Then
    '                            cIntrate = "กรณีแบบ Floating rate" & vbCrLf &
    '                           "ร้อยละ MLR + " & cSpread & " = " & cSumIntRate & " ต่อปี (ปัจจุบันอัตราดอกเบี้ย MLR อยู่ที่ร้อยละ " & cBaseIntRate & " ต่อปี)" & vbCrLf
    '                            cIntrate2 += cIntrate
    '                        Else
    '                            cIntrate = "ร้อยละ MLR + " & cSpread & " = " & cSumIntRate & " ต่อปี (ปัจจุบันอัตราดอกเบี้ย MLR อยู่ที่ร้อยละ " & cBaseIntRate & " ต่อปี)" & vbCrLf
    '                            cIntrate2 += cIntrate
    '                        End If
    '                    End If
    '                    dt1.Dispose()
    '                Next t

    '                cTaskName = cTaskName.Replace("#interest#", cIntrate2)

    '                .Rows.Add(dtd.Rows(i).Item("SeqNo"), dtd.Rows(i).Item("TaskName"), cTaskName)
    '            End If
    '            If FindId = "CLOSE" Or FindId = "Query" Then
    '                dgvTerm.Columns(3).Visible = False
    '            ElseIf FindId = "APPROVEapp" Or FindId = "PRINT" Then
    '                dgvTerm.Columns(3).Visible = True
    '            End If

    '        Next
    '    End With
    'End Sub

    Private Sub rbApp_CheckedChanged(sender As Object, e As EventArgs) Handles rbApp.CheckedChanged
        If rbApp.Checked = True Then
            GetLoanStatusApp()
        End If
    End Sub

    Private Sub rbCon_CheckedChanged(sender As Object, e As EventArgs) Handles rbCon.CheckedChanged
        If rbCon.Checked = True Then
            GetLoanStatusCon()
        End If
    End Sub

    Private Sub FindHistCont()
        HeaderHistCont()
        Dim check As Boolean = True
        cSql = "SELECT   *  FROM  pAppContractHistory Where ConID = '" & SelectID.Text & "'  order by EventDate "
        RefreshHistCont()

    End Sub

    Private Sub HeaderHistCont()
        lvHist.Clear()
        lvHist.View = View.Details
        lvHist.GridLines = True
        lvHist.FullRowSelect = True
        lvHist.Scrollable = True
        lvHist.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvHist.Columns.Add("", 2, HorizontalAlignment.Center)
        lvHist.Columns.Add("EventDate", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("EventName", 140, HorizontalAlignment.Center)
        lvHist.Columns.Add("AppID", 70, HorizontalAlignment.Center)
        lvHist.Columns.Add("AppDate", 70, HorizontalAlignment.Center)
        lvHist.Columns.Add("ConID", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("AppStatus", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("ConStatus", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("AppCIFNo", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("ApplyType", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("LoanType", 90, HorizontalAlignment.Center)
        lvHist.Columns.Add("LoanPurpose", 90, HorizontalAlignment.Center)
        lvHist.Columns.Add("LoanGroup", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("CollAcceptCode", 100, HorizontalAlignment.Center)
        lvHist.Columns.Add("CollValue", 90, HorizontalAlignment.Right)
        lvHist.Columns.Add("TotalDraw", 90, HorizontalAlignment.Right)
        lvHist.Columns.Add("LoanAmount", 90, HorizontalAlignment.Right)
        lvHist.Columns.Add("LoanBalance", 85, HorizontalAlignment.Right)
        lvHist.Columns.Add("StartDate", 90, HorizontalAlignment.Center)
        lvHist.Columns.Add("ExpiryDate", 90, HorizontalAlignment.Center)
        lvHist.Columns.Add("LoanMonth", 70, HorizontalAlignment.Center)
        lvHist.Columns.Add("InterestType", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("IntBaseRate", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("IntSpread", 70, HorizontalAlignment.Center)
        lvHist.Columns.Add("CurIntRate", 70, HorizontalAlignment.Center)
        lvHist.Columns.Add("IntStartDate", 90, HorizontalAlignment.Center)
        lvHist.Columns.Add("FirstPayDate", 90, HorizontalAlignment.Center)
        lvHist.Columns.Add("AppvDate", 70, HorizontalAlignment.Center)
        lvHist.Columns.Add("TermSheetDate", 90, HorizontalAlignment.Center)
        lvHist.Columns.Add("LastPayDate", 90, HorizontalAlignment.Center)
        lvHist.Columns.Add("LastIntDate", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("FinishDate", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("ExtendSeq", 70, HorizontalAlignment.Center)
        lvHist.Columns.Add("ExtendDate", 80, HorizontalAlignment.Center)
    End Sub

    Private Sub RefreshHistCont()
        Dim TmpDate As String = ""
        Dim TmpAmt As Double = 0
        'Payno, PeriodDate, CalDate,CalDay,Outs_Amt,  PenRate, Penalty
        lvHist.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(34) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            TmpDate = ChkNull(dt1.Rows(i).Item("EventDate"))
            If TmpDate <> "" Then
                str(1) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Val(Mid(TmpDate, 1, 4)) + 543
            End If
            str(2) = ChkNull(dt1.Rows(i).Item("EventName"))
            str(3) = ChkNull(dt1.Rows(i).Item("AppID"))
            If IsDBNull(dt1.Rows(i).Item("AppDate")) = True Then
                str(4) = ""
            Else
                str(4) = dt1.Rows(i).Item("AppDate")
            End If
            str(5) = ChkNull(dt1.Rows(i).Item("ConID"))
            str(6) = ChkNull(dt1.Rows(i).Item("AppStatus"))
            str(7) = ChkNull(dt1.Rows(i).Item("ConStatus"))
            str(8) = ChkNull(dt1.Rows(i).Item("AppCIFNo"))
            str(9) = ChkNull(dt1.Rows(i).Item("ApplyType"))

            str(10) = ChkNull(dt1.Rows(i).Item("LoanType"))
            str(11) = ChkNull(dt1.Rows(i).Item("LoanPurpose"))
            str(12) = ChkNull(dt1.Rows(i).Item("LoanGroup"))
            str(13) = ChkNull(dt1.Rows(i).Item("CollAcceptCode"))

            str(14) = IIf(IsDBNull(dt1.Rows(i).Item("CollValue")), 0, ShowNumber(dt1.Rows(i).Item("CollValue"), 2))
            If IsDBNull(dt1.Rows(i).Item("TotalDraw")) = True Then
                str(15) = ""
            Else
                str(15) = ShowNumber(dt1.Rows(i).Item("TotalDraw"), 2)
            End If
            '  str(15) = IIf(IsDBNull(dt1.Rows(i).Item("TotalDraw")), 0, ShowNumber(dt1.Rows(i).Item("TotalDraw"), 2))
            str(16) = IIf(IsDBNull(dt1.Rows(i).Item("LoanAmount")), 0, ShowNumber(dt1.Rows(i).Item("LoanAmount"), 2))
            If IsDBNull(dt1.Rows(i).Item("LoanBalance")) = True Then
                str(17) = 0
            Else
                str(17) = ShowNumber(ChkNumber(dt1.Rows(i).Item("LoanBalance")), 2)
            End If
            If IsDBNull(dt1.Rows(i).Item("StartDate")) = True Then
                str(18) = ""
            Else
                str(18) = dt1.Rows(i).Item("StartDate")
            End If

            If IsDBNull(dt1.Rows(i).Item("ExpiryDate")) = True Then
                str(19) = ""
            Else
                str(19) = dt1.Rows(i).Item("ExpiryDate")
            End If

            str(20) = ChkNull(dt1.Rows(i).Item("LoanMonth"))
            str(21) = ChkNull(dt1.Rows(i).Item("InterestType"))
            str(22) = ChkNumber(dt1.Rows(i).Item("IntBaseRate"))
            str(23) = ChkNumber(dt1.Rows(i).Item("IntSpread"))
            str(24) = ChkNumber(dt1.Rows(i).Item("CurIntRate"))

            If IsDBNull(dt1.Rows(i).Item("IntStartDate")) = True Then
                str(25) = ""
            Else
                str(25) = dt1.Rows(i).Item("IntStartDate")
            End If

            If IsDBNull(dt1.Rows(i).Item("FirstPayDate")) = True Then
                str(26) = ""
            Else
                str(26) = dt1.Rows(i).Item("FirstPayDate")
            End If

            If IsDBNull(dt1.Rows(i).Item("AppvDate")) = True Then
                str(27) = ""
            Else
                str(27) = dt1.Rows(i).Item("AppvDate")
            End If

            If IsDBNull(dt1.Rows(i).Item("TermSheetDate")) = True Then
                str(28) = ""
            Else
                str(28) = dt1.Rows(i).Item("TermSheetDate")
            End If

            If IsDBNull(dt1.Rows(i).Item("LastPayDate")) = True Then
                str(29) = ""
            Else
                str(29) = dt1.Rows(i).Item("LastPayDate")
            End If

            If IsDBNull(dt1.Rows(i).Item("LastIntDate")) = True Then
                str(30) = ""
            Else
                str(30) = dt1.Rows(i).Item("LastIntDate")
            End If

            If IsDBNull(dt1.Rows(i).Item("FinishDate")) = True Then
                str(31) = ""
            Else
                str(31) = dt1.Rows(i).Item("FinishDate")
            End If

            str(32) = ChkNull(dt1.Rows(i).Item("ExtendSeq"))

            If IsDBNull(dt1.Rows(i).Item("ExtendDate")) = True Then
                str(33) = ""
            Else
                str(33) = dt1.Rows(i).Item("ExtendDate")
            End If

            itm = New ListViewItem(str)
            lvHist.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub FindHistInt()
        HeaderHistInt()
        Dim check As Boolean = True
        cSql = "SELECT   *  FROM  pAppInterestRateHistory Where AppID = '" & SelectApp.Text & "'  order by EventDate "
        RefreshHistInt()

    End Sub

    Private Sub HeaderHistInt()
        lvHist.Clear()
        lvHist.View = View.Details
        lvHist.GridLines = True
        lvHist.FullRowSelect = True
        lvHist.Scrollable = True
        lvHist.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvHist.Columns.Add("", 2, HorizontalAlignment.Center)
        lvHist.Columns.Add("EventDate", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("EventName", 140, HorizontalAlignment.Center)
        lvHist.Columns.Add("AppID", 70, HorizontalAlignment.Center)
        lvHist.Columns.Add("SeqNo", 70, HorizontalAlignment.Center)
        lvHist.Columns.Add("MinNo", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("MaxNo", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("NoMonth", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("RateType", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("BaseIntRate", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("Spread", 90, HorizontalAlignment.Center)
        lvHist.Columns.Add("IntRate", 90, HorizontalAlignment.Center)
        lvHist.Columns.Add("PeriodAmt", 80, HorizontalAlignment.Center)
        lvHist.Columns.Add("PayType", 100, HorizontalAlignment.Center)
        lvHist.Columns.Add("FromDate", 90, HorizontalAlignment.Right)
        lvHist.Columns.Add("ToDate", 90, HorizontalAlignment.Right)
        lvHist.Columns.Add("FromDay", 90, HorizontalAlignment.Right)
        lvHist.Columns.Add("ToDay", 85, HorizontalAlignment.Right)

    End Sub

    Private Sub RefreshHistInt()
        Dim TmpDate As String = ""
        Dim TmpAmt As Double = 0
        'Payno, PeriodDate, CalDate,CalDay,Outs_Amt,  PenRate, Penalty
        lvHist.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(18) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            TmpDate = ChkNull(dt1.Rows(i).Item("EventDate"))
            If TmpDate <> "" Then
                str(1) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Val(Mid(TmpDate, 1, 4)) + 543
            End If
            str(2) = ChkNull(dt1.Rows(i).Item("EventName"))
            str(3) = ChkNull(dt1.Rows(i).Item("AppID"))
            str(4) = ChkNull(dt1.Rows(i).Item("SeqNo"))

            str(5) = ChkNull(dt1.Rows(i).Item("MinNo"))
            str(6) = ChkNumber(dt1.Rows(i).Item("MaxNo"))
            str(7) = ChkNull(dt1.Rows(i).Item("NoMonth"))
            str(8) = ChkNull(dt1.Rows(i).Item("RateType"))

            str(9) = IIf(IsDBNull(dt1.Rows(0).Item("BaseIntRate")), 0, ShowNumber(dt1.Rows(0).Item("BaseIntRate"), 2))
            str(10) = IIf(IsDBNull(dt1.Rows(0).Item("Spread")), 0, ShowNumber(dt1.Rows(0).Item("Spread"), 2))
            str(11) = IIf(IsDBNull(dt1.Rows(0).Item("IntRate")), 0, ShowNumber(dt1.Rows(0).Item("IntRate"), 2))
            str(12) = IIf(IsDBNull(dt1.Rows(0).Item("PeriodAmt")), 0, ShowNumber(dt1.Rows(0).Item("PeriodAmt"), 2))

            str(13) = ChkNull(dt1.Rows(i).Item("PayType"))

            str(14) = ChkNull(dt1.Rows(i).Item("FromDate"))
            str(15) = ChkNull(dt1.Rows(i).Item("ToDate"))
            str(16) = ChkNull(dt1.Rows(i).Item("FromDay"))
            str(17) = ChkNull(dt1.Rows(i).Item("ToDay"))

            itm = New ListViewItem(str)
            lvHist.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub btnSearchHist_Click(sender As Object, e As EventArgs) Handles btnSearchHist.Click
        Select Case cmbHist.SelectedIndex
            Case 0
                FindHistCont()
            Case 1
                FindHistInt()
            Case 2

        End Select
    End Sub

    Private Sub BtnHistory_Click(sender As Object, e As EventArgs) Handles BtnHistory.Click
        PanelHistory.Visible = True
        PanelHistory.BringToFront()
    End Sub

    Private Sub btnXHist_Click(sender As Object, e As EventArgs) Handles btnXHist.Click
        PanelHistory.Visible = False
    End Sub

    Private Sub BtnSeq0_Click(sender As Object, e As EventArgs) Handles BtnSeq0.Click
        If Trim(SelectID.Text) = "" Then Exit Sub
        BtnExport.Visible = True
        BtnSeq0.Visible = True
        PanelDebt.Visible = True
        PanelDetail.Visible = False
        If LbNAME.Text = "List Payment Period (Expected)" Then
            FindMenu = "PayPeriod"
            FindDebt("HISTORY")
        Else
            FindMenu = "AppInt"
            FindIntHist("HISTORY")
        End If
    End Sub
    Private Sub MaskFinish_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskFinish.MouseDown
        If MaskFinish.Checked = False Then ClsDTP(MaskFinish)
    End Sub

    Private Sub MaskFinish_ValueChanged(sender As Object, e As EventArgs) Handles MaskFinish.ValueChanged
        If MaskFinish.Checked = False Then
            MaskFinish.CustomFormat = " "
            MaskFinish.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskFinish.Value.Year
            Dim yTH As String = ""
            MaskFinish.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskFinish.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskFinish.CustomFormat = yTH
        End If
    End Sub

    Private Sub BtnJuStats_Click(sender As Object, e As EventArgs) Handles BtnJuStats.Click
        If Trim(SelectApp.Text) = "" Then
            MsgBox("Please Select App ID .", MsgBoxStyle.Information)
            SelectApp.Focus()
            Exit Sub
        End If

        ShowFinishDate()
        pnJuFinish.Visible = True
        PanelLegal.Visible = True
        PanelLegal.BringToFront()
        'pnJuFinish.Location = New Point(119, 127)
        pnJuFinish.BringToFront()
    End Sub

    Private Sub ShowFinishDate()
        Dim dtd As New DataTable
        ClsDTP(MaskFinish)

        cSql = "select * from pAppContract where  AppID = '" & SelectApp.Text & "'  "
        dtd = modCommon.GetExecuteDataTable1(cSql)
        If dtd.Rows.Count > 0 Then

            If Not IsDBNull(dtd.Rows(0).Item("FinishDate")) Then
                MaskFinish.Checked = True
                MaskFinish.Value = dtd.Rows(0).Item("FinishDate")
            Else
                ClsDTP(MaskFinish)
            End If

        End If
    End Sub

    Private Sub mskDate_Validated(sender As Object, e As EventArgs) Handles MskDate.Validated
        If MskDate.Text <> " /  / " Then
            If chk_Date(MskDate.Text) = 1 Then
                MskDate.Text = " /  / "
                MskDate.Focus()
                MskDate.SelectionStart = 0
            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        GetLoanAmount()
    End Sub

    Private Sub GetLoanAmount()
        Dim SelDate As String = Date2YMD(MskDate.Text, "")
        Dim TmpDate As String = ""
        Dim TmpLast As String = ""
        Dim DayInt As Double = 0
        Dim SumInt As Double = 0
        Dim PrincAmt As Double = 0
        Dim PendINT As Double = 0
        Dim IntLeft As Double = 0
        Dim FromDate As String = ""
        Dim ToDate As String = ""

        If Trim(SelectID.Text) = "" Then
            MsgBox("Please Select Contract No. ", MsgBoxStyle.Information)
            Exit Sub
        End If
        If Trim(SelDate) = "" Then
            MsgBox("Please Input Select Date. ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If Val(Mid(SelDate, 1, 4)) > 2500 Then SelDate = Val(Mid(SelDate, 1, 4)) - 543 & Mid(SelDate, 5, 4)

        TmpLast = GetYear(Mid(SelDate, 1, 4)) & "-" & Mid(SelDate, 5, 2) & "-" & Mid(SelDate, 7, 2)
        TmpDate = DateAdd("d", -1, TmpLast).ToString("yyyyMMdd", engDateFormat)
        ToDate = Mid(SelDate, 1, 6) & "01"

        cSql = "Select Max(PDate) as MDate From pPaymentMPaid   Where ConID = '" & Trim(SelectID.Text) & "'   "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then FromDate = IIf(IsDBNull(dt1.Rows(0).Item("MDate")), "", dt1.Rows(0).Item("MDate"))

        If FromDate <> "" Then
            cSql = "Select IntLeft  From pPaymentMPaid   Where ConID = '" & Trim(SelectID.Text) & "' And PDate = '" & FromDate & "'  "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then IntLeft = IIf(IsDBNull(dt1.Rows(0).Item("IntLeft")), 0, dt1.Rows(0).Item("IntLeft"))
        Else
            FromDate = Date2YMD(TextLastPay.Text, "")
            If Val(Mid(FromDate, 1, 4)) > 2500 Then FromDate = Val(Mid(FromDate, 1, 4)) - 543 & Mid(FromDate, 5, 4)
            TmpLast = GetYear(Mid(FromDate, 1, 4)) & "-" & Mid(FromDate, 5, 2) & "-" & Mid(FromDate, 7, 2)
            FromDate = DateAdd("d", -1, TmpLast).ToString("yyyyMMdd", engDateFormat)
            IntLeft = 0
        End If

        cSql = "Select Sum(IntINC) as IntCal From pAppIntCalulate   Where ConID = '" & Trim(SelectID.Text) & "' " _
                   & "And CalDate > '" & FromDate & "' And CalDate < '" & ToDate & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then PendINT = IIf(IsDBNull(dt1.Rows(0).Item("IntCal")), 0, dt1.Rows(0).Item("IntCal"))
        PendINT = PendINT + IntLeft

        cSql = "Select Sum(IntINC) as IntINC From pAppIntCalulate   Where ConID = '" & Trim(SelectID.Text) & "' " _
                   & "And CalDate >= '" & ToDate & "' And CalDate < '" & SelDate & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then DayInt = IIf(IsDBNull(dt1.Rows(0).Item("IntINC")), 0, dt1.Rows(0).Item("IntINC"))

        PrincAmt = CDec(ChkNumber(TextLoan2.Text))

        SumInt = DayInt + PendINT
        TextIntPend.Text = Format(PendINT, "#,##0.00")
        TextIntC.Text = Format(DayInt, "#,##0.00")
        TextSumInt.Text = Format(SumInt, "#,##0.00")
        TextPrinc.Text = Format(PrincAmt, "#,##0.00")
        TextTotal.Text = Format(SumInt + PrincAmt, "#,##0.00")
    End Sub

    Private Sub BtnPastDue_Click(sender As Object, e As EventArgs) Handles BtnPastDue.Click
        Dim FromDate As String = Date2YMD(MskDate.Text, "")
        Dim dtC As New DataTable
        Dim SumOuts As Double = 0
        Dim SumInts As Double = 0

        If Trim(FromDate) = "" Then
            MsgBox("Please Select Date to Calculate. ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If Val(Mid(FromDate, 1, 4)) > 2500 Then FromDate = Val(Mid(FromDate, 1, 4)) - 543 & Mid(FromDate, 5, 4)

        If TextProduct.Text = "02" Or TextProduct.Text = "03" Then
            CalPastDueHPRP(FromDate, SelectID.Text, "PASTDUE")
        Else
            CalPastDue(FromDate, SelectID.Text, "PASTDUE")
        End If

        cSql = "SELECT Sum(PrincBal) as PrincDEC, Sum(IntBal) as IntDEC FROM  pPaymentBILL  " _
               & "where ConID='" & SelectID.Text & "'  And CalDate = '" & FromDate & "' And BLType = 'PASTDUE'  And PDate < '" & FromDate & "'  "
        dtC = modCommon.GetExecuteDataTable1(cSql)
        If dtC.Rows.Count > 0 Then
            SumOuts = IIf(IsDBNull(dtC.Rows(0).Item("PrincDEC")), 0, dtC.Rows(0).Item("PrincDEC"))
            SumInts = IIf(IsDBNull(dtC.Rows(0).Item("IntDEC")), 0, dtC.Rows(0).Item("IntDEC"))
        End If
        TextPastInt.Text = Format(SumInts, "#,##0.00")
        TextPastPrinc.Text = Format(SumOuts, "#,##0.00")
        TextPastTotal.Text = Format(SumInts + SumOuts, "#,##0.00")

        FindBILLING()

        PanelPastDue.Visible = True

    End Sub

    Private Sub BtnClosePastdue_Click(sender As Object, e As EventArgs) Handles BtnClosePastdue.Click
        PanelPastDue.Visible = False
    End Sub

    Private Sub FindBILLING()
        HeaderBILL()
        Dim check As Boolean = True
        cSql = "SELECT  *  FROM  pPaymentBILL  Where ConID = '" & SelectID.Text & "' And BLType = 'PASTDUE' order by PNo,PDate "
        RefreshBILL()
    End Sub

    Private Sub HeaderBILL()
        LvData5.Clear()
        LvData5.View = View.Details
        LvData5.GridLines = True
        LvData5.FullRowSelect = True
        LvData5.HeaderStyle = ColumnHeaderStyle.Nonclickable
        LvData5.Columns.Add("", 5, HorizontalAlignment.Center)
        LvData5.Columns.Add("PNo.", 40, HorizontalAlignment.Center)
        LvData5.Columns.Add("PDate", 80, HorizontalAlignment.Left)
        LvData5.Columns.Add("FromDate", 80, HorizontalAlignment.Left)
        LvData5.Columns.Add("Princ. Pay", 90, HorizontalAlignment.Right)
        LvData5.Columns.Add("Interest Pay", 90, HorizontalAlignment.Right)
        LvData5.Columns.Add("Period Pay", 90, HorizontalAlignment.Right)
        LvData5.Columns.Add("Principle", 90, HorizontalAlignment.Right)
        LvData5.Columns.Add("Int.Rate", 80, HorizontalAlignment.Right)
        LvData5.Columns.Add("Days", 50, HorizontalAlignment.Center)
        LvData5.Columns.Add("DayINT", 80, HorizontalAlignment.Right)
    End Sub

    Private Sub RefreshBILL()
        Dim TmpDate As String = ""
        Dim TmpAmt As Double = 0
        LvData5.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(10) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("PNo")
            TmpDate = dt1.Rows(i).Item("PDate")
            str(2) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
            TmpDate = dt1.Rows(i).Item("FromDate")
            str(3) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4) + 543
            str(4) = ShowNumber(dt1.Rows(i).Item("PrincBal"), 2)
            str(5) = ShowNumber(dt1.Rows(i).Item("IntBal"), 2)
            str(6) = ShowNumber(dt1.Rows(i).Item("PlanPayment"), 2)
            str(7) = ShowNumber(dt1.Rows(i).Item("Principle"), 2)
            TmpAmt = dt1.Rows(i).Item("IntRate")
            str(8) = Format(TmpAmt, "#0.000")
            str(9) = dt1.Rows(i).Item("CalDay")
            str(10) = ShowNumber(dt1.Rows(i).Item("DayIntINC"), 2)
            itm = New ListViewItem(str)
            LvData5.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub DgvView_CellContentDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvView.CellContentDoubleClick
        If DgvView.Rows.Count = 0 Then Exit Sub
        If e.RowIndex = -1 Then Exit Sub

        Dim TmpAmt As Double = 0
        Dim RunDate = GetDateNow("YMD")
        Dim TmpDate As String = ""
        Dim TmpID As String = ""
        Dim TmpApp As String = ""

        With DgvView.CurrentRow
            SelectID.Text = .Cells(1).Value.ToString
            SelectApp.Text = .Cells(2).Value.ToString
            TmpID = SelectID.Text
            TmpApp = SelectApp.Text
        End With
        txtConNo.Text = SelectID.Text
        If SelectID.Text = "" Then BtnDraw.Enabled = False Else BtnDraw.Enabled = True
        If Trim(SelectID.Text) <> "" Then GetContract()

        TmpDate = Mid(RunDate, 1, 4) & Mid(RunDate, 6, 2) & Mid(RunDate, 9, 2)
        SelectID.Text = TmpID
        SelectApp.Text = TmpApp
    End Sub

    Private Sub btnAppDet_Click(sender As Object, e As EventArgs) Handles btnAppDet.Click

        If Trim(SelectID.Text) = "" Then
            MsgBox("Please Select App Contract ", MsgBoxStyle.Information)
            Exit Sub
        End If

        getAppDetail()
        pnAppDet.Visible = True
        pnAppDet.BringToFront()
    End Sub

    Private Sub CmdFndProv1_Click(sender As Object, e As EventArgs) Handles CmdFndProv1.Click
        Dim frm As New frmFindData
        frm.GroupID = "ค้นหาจังหวัด"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtProv1.Text = frm.FindId
            txtProvName1.Text = frm.FindName
            CmdFndProv1.Focus()
        End If
    End Sub

    Private Sub CmdFndAum1_Click(sender As Object, e As EventArgs) Handles CmdFndAum1.Click
        Dim frm As New frmFindData
        frm.GroupID = "ค้นหาอำเภอ"
        frm.ProvID = txtProv1.Text
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtAum1.Text = frm.FindId
            txtAumName1.Text = frm.FindName
            CmdFndAum1.Focus()
        End If
    End Sub

    Private Sub CmdFndTum1_Click(sender As Object, e As EventArgs) Handles CmdFndTum1.Click
        Dim frm As New frmFindData
        frm.GroupID = "ค้นหาตำบล"
        frm.ProvID = txtProv1.Text
        frm.AumID = txtAum1.Text
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtTum1.Text = frm.FindId
            txtTumName1.Text = frm.FindName
            CmdFndTum1.Focus()
        End If
    End Sub

    Private Sub txtAppAmt_LostFocus(sender As Object, e As EventArgs) Handles txtAppAmt.LostFocus
        txtAppAmt.Text = Format(ChkNumber(txtAppAmt.Text), "#,##0.00")
    End Sub

    Private Sub txtAppAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAppAmt.KeyPress
        e.Handled = KeyNumber(txtAppAmt.Text, e)
    End Sub

    Private Sub btnPnAppDetClose_Click(sender As Object, e As EventArgs) Handles btnPnAppDetClose.Click
        pnAppDet.Visible = False
    End Sub
    Private Sub initAppDetail()
        txtAddr.Text = ""
        txtRoad.Text = ""
        txtProv1.Text = ""
        txtProvName1.Text = ""
        txtAum1.Text = ""
        txtAumName1.Text = ""
        txtTum1.Text = ""
        txtTumName1.Text = ""
        txtArea.Text = ""
        txtAppAmt.Text = ""
    End Sub

    Private Sub getAppDetail()

        cSql = "select * from pAppcontract_Detail where AppID='" & Trim(SelectApp.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtAddr.Text = ChkNull(dt1.Rows(0).Item("Address"))
            txtRoad.Text = ChkNull(dt1.Rows(0).Item("Road"))
            txtProv1.Text = ChkNull(dt1.Rows(0).Item("Province"))
            txtProvName1.Text = ChkNull(dt1.Rows(0).Item("ProvinceName"))
            txtAum1.Text = ChkNull(dt1.Rows(0).Item("Aumphur"))
            txtAumName1.Text = ChkNull(dt1.Rows(0).Item("AumphurName"))
            txtTum1.Text = ChkNull(dt1.Rows(0).Item("Tambol"))
            txtTumName1.Text = ChkNull(dt1.Rows(0).Item("TambolName"))
            txtArea.Text = ChkNull(dt1.Rows(0).Item("Area"))
            txtAppAmt.Text = ShowNumber(ChkNull(dt1.Rows(0).Item("CollAppAmt").ToString), 2)
        Else
            initAppDetail()
        End If
        dt1.Dispose()

    End Sub

    Private Sub btnSaveDet_Click(sender As Object, e As EventArgs) Handles btnSaveDet.Click

        If MsgBox("Confirm To Save ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim CardSeq As Integer = 0
        Dim as_SysDate As String = Now.ToString("yyyyMMdd", engDateFormat)

        cSql = "Select max(SeqNo) as Seq from pAppCardEvent where ConID='" & Trim(SelectID.Text) & "'"
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then CardSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq")) + 1

        cSql = "insert into pAppCardEvent (AppID, ConID, SeqNo, EventDate, EventName, UserDate, UserBy) values ('" _
                & Trim(SelectApp.Text) & "','" & Trim(SelectID.Text) & "'," & CardSeq & ", '" & as_SysDate & "','Coll Detail','" & Trim(as_SysDate) & "','" & Trim(cUserID) & "')"
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        dt2.Dispose()

        Try
            BeginTran()

            cSql = "select * from pAppcontract_Detail where AppID='" & Trim(SelectApp.Text) & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count = 0 Then
                cSql = "insert into pAppcontract_Detail (AppID,ConID,Address,Road,Tambol,TambolName,Province,
                            ProvinceName,Aumphur,AumphurName,Area,CollAppAmt) values ('" & Trim(SelectApp.Text) & "','" _
                           & Trim(SelectID.Text) & "','" & Trim(txtAddr.Text) & "','" & Trim(txtRoad.Text) & "','" _
                           & Trim(txtTum1.Text) & "','" & Trim(txtTumName1.Text) & "','" & Trim(txtProv1.Text) & "','" _
                           & Trim(txtProvName1.Text) & "','" & Trim(txtAum1.Text) & "','" & Trim(txtAumName1.Text) & "','" _
                           & Trim(txtArea.Text) & "','" & ChkNumber(txtAppAmt.Text) & "')"
                GetExecuteNonQueryTran(cSql)
            Else
                cSql = "Update pAppcontract_Detail set ConID ='" & Trim(SelectID.Text) & "',Address ='" & Trim(txtAddr.Text) & "'," _
                  & "Road='" & Trim(txtRoad.Text) & "',Tambol='" & Trim(txtTum1.Text) & "',TambolName='" & Trim(txtTumName1.Text) & "'," _
                  & "Province='" & Trim(txtProv1.Text) & "',ProvinceName='" & Trim(txtProvName1.Text) & "',Aumphur='" & Trim(txtAum1.Text) & "'," _
                  & "AumphurName='" & Trim(txtAumName1.Text) & "',Area='" & Trim(txtArea.Text) & "',CollAppAmt='" & ChkNumber(txtAppAmt.Text) & "' " _
                  & " Where AppID='" & Trim(SelectApp.Text) & "'  "
                GetExecuteNonQueryTran(cSql)

            End If
            dt2.Dispose()

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
            ShowMortDetails()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub btnMortgage_Click(sender As Object, e As EventArgs) Handles btnMortgage.Click
        If Trim(SelectID.Text) = "" Then
            MsgBox("Please Select Contract ID .", MsgBoxStyle.Information)
            SelectID.Focus()
            Exit Sub
        End If
        If Trim(SelectApp.Text) = "" Then
            MsgBox("Please Select App ID .", MsgBoxStyle.Information)
            SelectApp.Focus()
            Exit Sub
        End If
        If Trim(SelectApp.Text) = "" And Trim(SelectID.Text) = "" Then
            MsgBox("Please Select Data First.", MsgBoxStyle.Information)
            Exit Sub
        End If

        ShowMortDetails()
        PanelLegal.Visible = True
        pnMortgage.Visible = True
        PanelLegal.BringToFront()
        pnMortgage.BringToFront()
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

    Private Sub BtnPending_Click(sender As Object, e As EventArgs) Handles BtnPending.Click
        Dim RDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        Dim SDate As String = ""
        Dim TmpDate As String = ""
        Dim FirstFlag As String = ""
        Dim dDate1 As Date
        Dim ConStat As String = ""

        If Trim(SelectID.Text) = "" Then
            MsgBox("Please Select Contract ID .", MsgBoxStyle.Information)
            Exit Sub
        End If

        TextPayLast.Text = "" : TextPayLastShow.Text = ""

        MskRunDate.Text = Mid(RDate, 7, 2) & "/" & Mid(RDate, 5, 2) & "/" & Val(Mid(RDate, 1, 4)) + 543
        SDate = Date2YMDeng(MskRunDate.Text, "")

        cSql = "Select  *  from pAppContract  where ConID = '" & Trim(SelectID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            ConStat = IIf(IsDBNull(dt1.Rows(0).Item("ConStatus")), "", dt1.Rows(0).Item("ConStatus"))
            If IsDBNull(dt1.Rows(0).Item("LastPayDate")) Then
                dDate1 = CDate(dt1.Rows(0).Item("StartDate"))
                TmpDate = dDate1.ToString("yyyyMMdd", engDateFormat)
                FirstFlag = "Y"
            Else
                dDate1 = CDate(dt1.Rows(0).Item("LastPayDate"))
                TmpDate = dDate1.ToString("yyyyMMdd", engDateFormat)
                FirstFlag = "N"
            End If
        End If

        If ConStat <> "A" And ConStat <> "L" Then
            MsgBox("This Contract ID is Not Active .", MsgBoxStyle.Information)
            Exit Sub
        End If

        cSql = "Select Max(PDate) as PDate From  pPaymentPending Where ConID='" & Trim(SelectID.Text) & "'  "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then TmpDate = If(IsDBNull(dt2.Rows(0).Item("PDate")), "", dt2.Rows(0).Item("PDate"))
        If TmpDate = "" Then
            TextMPaid.Text = ""
        Else
            TextMPaid.Text = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Val(Mid(TmpDate, 1, 4)) + 543
        End If


        PanelLoanPay.Visible = True
        PanelLoanPay.BringToFront()

        FindPending("CONT")

        TextIntSum.Text = "" : TextPrincSum.Text = "" : TextTotalPend.Text = ""

        Dim SumINT As Double = 0
        Dim SumPrinc As Double = 0

        cSql = "SELECT Sum(IntBAL) as IntBal,Sum(PrincBal) as PrincBal   " _
                & " FROM  pPaymentPending Where ConID = '" & SelectID.Text & "'  And RecStatus in  ('X')   "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            SumINT = IIf(IsDBNull(dt2.Rows(0).Item("IntBal")), 0, dt2.Rows(0).Item("IntBal"))
            SumPrinc = IIf(IsDBNull(dt2.Rows(0).Item("PrincBal")), 0, dt2.Rows(0).Item("PrincBal"))
        End If

        TextIntSum.Text = Format(SumINT, "#,##0.00")
        TextPrincSum.Text = Format(SumPrinc, "#,##0.00")
        TextTotalPend.Text = Format(SumINT + SumPrinc, "#,##0.00")

        ClearLoanPay()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        PanelLoanPay.Visible = False
    End Sub

    Private Sub ClearLoanPay()
        TextTotINT.Text = "" : TextFMDate.Text = "" : TextFMTo.Text = "" : TextCntDay.Text = "" : TextCalINT.Text = ""
    End Sub

    Private Sub BtnConPay_Click(sender As Object, e As EventArgs) Handles BtnConPay.Click
        Dim RDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        Dim SDate As String = ""

        SDate = Date2YMDeng(MskRunDate.Text, "")
        If Trim(SDate) = "" Then
            MskRunDate.Text = Mid(RDate, 7, 2) & "/" & Mid(RDate, 5, 2) & "/" & Val(Mid(RDate, 1, 4)) + 543
            SDate = Date2YMDeng(MskRunDate.Text, "")
        End If

        CalculatePayment(SDate, SelectID.Text)

    End Sub

    Private Sub CalculatePayment(SDate, ConID)
        ClearLoanPay()

        Dim MaxDate As String = ""
        Dim SumINT As Double = 0
        Dim IntRate As Double = 0
        Dim PrincBAL As Double = 0
        Dim SumPrinc As Double = 0
        Dim CalDay As Integer = 0
        Dim CalINT As Double = 0
        Dim TmpNext As String = ""
        Dim TmpLast As String = ""

        TextFMTo.Text = Mid(SDate, 7, 2) & "/" & Mid(SDate, 5, 2) & "/" & Val(Mid(SDate, 1, 4)) + 543

        cSql = "Select Max(PDate) as PDate From  pPaymentPending Where ConID='" & ConID & "' And RecStatus =  'X'  "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then MaxDate = If(IsDBNull(dt2.Rows(0).Item("PDate")), "", dt2.Rows(0).Item("PDate"))

        cSql = "SELECT Sum(IntBAL) as IntBal,Sum(PrincBal) as PrincBal   " _
                & " FROM  pPaymentPending Where ConID = '" & ConID & "'  And RecStatus =  'X'   "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            SumINT = IIf(IsDBNull(dt2.Rows(0).Item("IntBal")), 0, dt2.Rows(0).Item("IntBal"))
            SumPrinc = IIf(IsDBNull(dt2.Rows(0).Item("PrincBal")), 0, dt2.Rows(0).Item("PrincBal"))
        End If

        TextMPaid.Text = Mid(MaxDate, 7, 2) & "/" & Mid(MaxDate, 5, 2) & "/" & Val(Mid(MaxDate, 1, 4)) + 543

        If MaxDate = "" Then MaxDate = Date2YMDeng(TextStart.Text, "")
        If MaxDate < SDate Then

            cSql = "Select * From pAppIntCalulate Where ConID = '" & ConID & "'  And CalDate = '" & MaxDate & "' "
            dt3 = modCommon.GetExecuteDataTable1(cSql)
            If dt3.Rows.Count > 0 Then IntRate = IIf(IsDBNull(dt3.Rows(0).Item("IntRate")), 0, dt3.Rows(0).Item("IntRate"))

            PrincBAL = CDec(ChkNumber(TextLoan2.Text))

            TmpNext = GetYear(Mid(MaxDate, 1, 4)) & "-" & Mid(MaxDate, 5, 2) & "-" & Mid(MaxDate, 7, 2)
            TmpLast = GetYear(Mid(SDate, 1, 4)) & "-" & Mid(SDate, 5, 2) & "-" & Mid(SDate, 7, 2)
            CalDay = DateDiff("d", TmpNext, TmpLast) + 1
            CalINT = PrincBAL * CalDay * IntRate / 36500
        Else
            CalINT = 0
            CalDay = 0
        End If

        TextTotalPay.Text = Format(SumINT + SumPrinc + CalINT + PrincBAL, "#,##0.00")
        TextFMDate.Text = Mid(MaxDate, 7, 2) & "/" & Mid(MaxDate, 5, 2) & "/" & Val(Mid(MaxDate, 1, 4)) + 543
        TextCntDay.Text = Format(CalDay, "###0")
        TextCalINT.Text = Format(CalINT, "#,##0.00")
        TextTotINT.Text = Format(SumINT + SumPrinc + CalINT, "#,##0.00")

    End Sub

    Private Sub FindPending(asCall As String)
        HeaderPending()
        Dim check As Boolean = True
        cSql = "SELECT   *  FROM  pPaymentPending Where ConID = '" & SelectID.Text & "'  And RecStatus =  'X'  order by CalDate, PDate "
        RefreshPending()

    End Sub

    Private Sub HeaderPending()
        ListView1.Clear()
        ListView1.View = View.Details
        ListView1.GridLines = True
        ListView1.FullRowSelect = True
        ListView1.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListView1.Columns.Add("", 2, HorizontalAlignment.Center)
        ListView1.Columns.Add("RefNo ", 83, HorizontalAlignment.Center)
        ListView1.Columns.Add("CalDate", 72, HorizontalAlignment.Left)
        ListView1.Columns.Add("Pno", 35, HorizontalAlignment.Center)
        ListView1.Columns.Add("FromDate", 72, HorizontalAlignment.Left)
        ListView1.Columns.Add("PeriodDate", 72, HorizontalAlignment.Left)
        ListView1.Columns.Add("Stat", 40, HorizontalAlignment.Center)
        ListView1.Columns.Add("Princ.Left", 95, HorizontalAlignment.Right)
        ListView1.Columns.Add("Int.Left", 95, HorizontalAlignment.Right)
        ListView1.Columns.Add("PlanPayment", 0, HorizontalAlignment.Right)
        ListView1.Columns.Add("Princ.CAL", 0, HorizontalAlignment.Right)
        ListView1.Columns.Add("Int.CAL", 0, HorizontalAlignment.Right)
        ListView1.Columns.Add("Principle", 95, HorizontalAlignment.Right)
        ListView1.Columns.Add("Int.Rate", 95, HorizontalAlignment.Right)
        ListView1.Columns.Add("#Day", 50, HorizontalAlignment.Right)
        ListView1.Columns.Add("IntBAL", 0, HorizontalAlignment.Right)
        ListView1.Columns.Add("CountRef ", 83, HorizontalAlignment.Center)
    End Sub

    Private Sub RefreshPending()
        Dim TmpDate As String = ""
        Dim TmpAmt As Double = 0

        ListView1.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(17) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("PendRefer")
            TmpDate = dt1.Rows(i).Item("CalDate")
            str(2) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Val(Mid(TmpDate, 1, 4)) + 543
            str(3) = dt1.Rows(i).Item("PNo")
            TmpDate = dt1.Rows(i).Item("FromDate")
            str(4) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Val(Mid(TmpDate, 1, 4)) + 543
            TmpDate = dt1.Rows(i).Item("PDate")
            str(5) = Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Val(Mid(TmpDate, 1, 4)) + 543
            str(6) = dt1.Rows(i).Item("RecStatus")
            str(7) = Format(dt1.Rows(i).Item("PrincBal"), "#,##0.00")
            str(8) = Format(dt1.Rows(i).Item("IntBal"), "#,##0.00")
            str(9) = Format(dt1.Rows(i).Item("PlanPayment"), "#,##0.00")
            str(10) = Format(dt1.Rows(i).Item("PrincPending"), "#,##0.00")
            str(11) = Format(dt1.Rows(i).Item("IntPending"), "#,##0.00")
            str(12) = Format(dt1.Rows(i).Item("Principle"), "#,##0.00")
            str(13) = Format(dt1.Rows(i).Item("IntRate"), "###0.000")
            str(14) = Format(dt1.Rows(i).Item("CalDay"), "#,##0")
            str(15) = Format(dt1.Rows(i).Item("IntBalance"), "#,##0.00")
            str(16) = dt1.Rows(i).Item("CounterRef")
            itm = New ListViewItem(str)
            ListView1.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub btnExitJu_Click_1(sender As Object, e As EventArgs) Handles btnExitJu.Click
        PanelLegal.Visible = False
        pnJuFinish.Visible = False
        ClsDTP(MaskFinish)
    End Sub

    Private Sub btnUpdate_Click_1(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Dim dtc As New DataTable
        Dim cCheckConStats As String = ""

        If Trim(MaskFinish.Checked) = False Then
            MsgBox("Please Select the Finish Date", MsgBoxStyle.Information)
            MaskFinish.Focus()
            Exit Sub
        End If

        cSql = "select * from pAppContract where  AppID = '" & SelectApp.Text & "'  "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            cCheckConStats = dtc.Rows(0).Item("ConStatus")
        End If
        dtc.Dispose()

        If cCheckConStats = "A" Or cCheckConStats = "Z" Or cCheckConStats = "X" Then
            MsgBox("Cannot Update Finish Date With This ConStatus", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim cFinish As String
        Dim zFinishTime As String

        cFinish = "L"

        If MaskFinish.Checked = True Then
            zFinishTime = MaskFinish.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MsgBox("Confirm To Finish?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Try
            BeginTran()

            cSql = "update pAppContract Set ConStatus='" & Trim(cFinish) & "',FinishDate=" & IIf(zFinishTime = "", "null", "'" & zFinishTime & "'") & " where AppID='" & Trim(SelectApp.Text) & "' "
            GetExecuteNonQueryTran(cSql)

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
            'SendMailJu()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub btnMortX_Click_1(sender As Object, e As EventArgs) Handles btnMortX.Click
        PanelLegal.Visible = False
        pnMortgage.Visible = False
        cmbMortType.Text = ""
        txtEmail.Text = ""
    End Sub

    Private Sub btnMortMail_Click_1(sender As Object, e As EventArgs) Handles btnMortMail.Click

        If Trim(txtEmail.Text) = "" Then
            MsgBox("Please Insert E-mail Message. ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Confirm To Sent Mail ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub


        Dim MailTo As String = ""
        Dim Subject As String = " "
        Dim Message As String = ""
        Dim MailSender As String = ""
        Dim MailSenderPass As String = ""
        Dim MailCC As String = ""

        cSql = "select * from mControl where sysdesc1= 'MAIL' and sysdesc2= 'LEGAL'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            MailSender = ChkNull(dt1.Rows(0).Item("sysvalue"))
            MailSenderPass = ChkNull(dt1.Rows(0).Item("sysvalue2"))
            Subject = ChkNull(dt1.Rows(0).Item("sysdesc3"))
            MailCC = ChkNull(dt1.Rows(0).Item("sysvalue4"))
            MailTo = ChkNull(dt1.Rows(0).Item("sysvalue3"))
        End If
        dt1.Dispose()
        If MailSender <> "" Then
            SendMail(MailTo, MailCC, "", "", "", "", Subject, txtEmail.Text, MailSender, MailSenderPass)
        End If

    End Sub

    Private Sub btnMortSave_Click_1(sender As Object, e As EventArgs) Handles btnMortSave.Click

        If Trim(cmbMortType.Text) = "" Then
            MsgBox("Please Select Mortgage Type. ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MaskMortDate.Checked = False Then
            MsgBox("Please Select the Mortgage Date", MsgBoxStyle.Information)
            MaskMortDate.Focus()
            Exit Sub
        End If

        If MsgBox("Confirm To Save ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim timeMort As String = ""
        If MaskMortDate.Checked = True Then
            timeMort = MaskMortDate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim cSendingType As String = ""
        Select Case cmbMortType.SelectedItem
            Case "จดจำนอง"
                cSendingType = "P"
            Case "ปลอดจำนอง"
                cSendingType = "M"
            Case "ไถ่ถอน"
                cSendingType = "R"
        End Select

        Dim cStatus As String = ""
        cStatus = "W"

        Try
            BeginTran()
            cSql = "select * from pAppJuControl where AppID='" & Trim(SelectApp.Text) & "' and ConID='" & Trim(SelectID.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count <= 0 Then
                cSql = "insert into pAppJuControl (AppID,ConID,Status,SystemDate,SendType,SentDate) values ('" _
                 & Trim(SelectApp.Text) & "','" & Trim(SelectID.Text) & "','" & Trim(cStatus) & "','" & Trim(GetSaveDate) & "','" _
                & Trim(cSendingType) & "'," & IIf(timeMort = "", "null", "'" & timeMort & "'") & ")"
                GetExecuteNonQueryTran(cSql)
            Else
                cSql = "update pAppJuControl set Status='" & Trim(cStatus) & "',SendType='" & Trim(cSendingType) & "',SystemDate='" & GetSaveDate() & "'," _
                   & "SentDate=" & IIf(timeMort = "", "null", "'" & timeMort & "'") & " " _
                  & "where AppID='" & Trim(SelectApp.Text) & "' and ConID='" & Trim(SelectID.Text) & "'  "
                GetExecuteNonQueryTran(cSql)
            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
            ShowMortDetails()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        If Trim(SelectID.Text) = "" Then Exit Sub

        Dim DateSel As String = Date2YMDeng(MaskSelDate.Text, "")
        If Trim(DateSel) = "" Then Exit Sub

        TextIntC.Text = "" : TextPrinc.Text = "" : TextTotal.Text = ""
        FindMenu = "AppInt"
        FindIntHist("CURRENT-DATE")

    End Sub

End Class