Public Class frmSearchOuts
    Dim _FindId As String
    Dim _AppId As String
    Dim Total As Double
    Dim SAppID As String = ""

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property

    Private Sub InitScreen()
        TxtNetPay.Text = "" : TxtLeft.Text = ""
        TxtExpense.Text = "" : TxtOuts.Text = "" : PanelHist.Visible = False
        TextFor.Text = cboPaid.Text : PanelSusp.Visible = False
        TxtOStatus.Text = "" : TextMonPay.Text = ""
        TextApply.Text = "" : MskLastPay.Text = "__/__/____"
        TextStatus.Text = "" : TextLoan.Text = "" : TextName.Text = "" : TextOrigin.Text = ""
        MskStart.Text = "__/__/____" : MskExpiry.Text = "__/__/____"
        TextPayType.Text = "" : TextMonPay.Text = "" : TextFirst.Text = "" : TextPeriod.Text = ""
    End Sub

    Private Sub frmSearchOuts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim userSQL As String = "select UserID from mUser where GroupID = 'A'"
        Dim dataTB As New DataTable
        dataTB = GetExecuteDataTable1(userSQL)
        MskRunDate.Text = GetDateNowTH()
        InitScreen()
        SelectID.Text = FindId
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub btnExit_Click1(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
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

    Private Sub btnSave_Click_1(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim SConId As String = ""

        If (SelectID.Text) = "" Then
            MsgBox("Please fill in Contract ID. ", MsgBoxStyle.Information)
            SelectID.Focus()
            SelectID.SelectionStart = 0
            Exit Sub
        End If
        If cboPaid.Text = "" Then
            MsgBox("Please Select Objective  ", MsgBoxStyle.Information)
            Exit Sub
        End If
        cSql = "Select *  from pAppContract  where  ConID ='" & SelectID.Text & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            SConId = dt2.Rows(0).Item("ConID")
        End If
        dt2.Dispose()

        If SConId = "" Then
            MsgBox("Not Found Contract ID. in System", MsgBoxStyle.Information)
            SelectID.Text = ""
            SelectID.Focus()
            SelectID.SelectionStart = 0
            Exit Sub
        End If
        If MskRunDate.Text = "" Or MskRunDate.Text = "  /  /    " Then
            MsgBox("Please Insert as of Date", MsgBoxStyle.Information)
            SelectID.Text = ""
            SelectID.Focus()
            SelectID.SelectionStart = 0
            Exit Sub
        End If
        ShowContract(SelectID.Text, cboPaid.Text)

    End Sub

    Public Sub ShowContract(asConID As String, QType As String)
        Dim TmpLast As String = ""
        Dim RateType As String = ""
        Dim PayType As String = ""

        cboPaid.Text = QType

        cSql = "SELECT AppID,ConID,ConStatus,AppCIFNo, (Cust_Name +' '+Cust_LastName) as CustName, " &
               "(ApplyType+' '+LoanReqName) as Apply, (LoanType+' '+HireName) as LoanType, LoanAmount," &
               "LoanBalance, DayofPayment, StartDate, ExpiryDate,LoanMonth,PeriodAmount,PaymentType, " &
               "LastPayDate, LastIntDate, CurIntRate,InterestType, IntStartDate  " &
               "FROM pAppContract as a LEFT OUTER JOIN  " &
               "dbo.mCustomer as b On a.AppCIFNo = b.Cust_Code LEFT OUTER JOIN " &
               "dbo.mLoanRequest as c on a.ApplyType = c.LoanReqType LEFT OUTER JOIN " &
               "dbo.mLoanType as d on a.LoanType = d.HireID where ConID='" & SelectID.Text & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            SAppID = IIf(IsDBNull(dt2.Rows(0).Item("AppID")), "", dt2.Rows(0).Item("AppID"))
            TextStatus.Text = IIf(IsDBNull(dt2.Rows(0).Item("ConStatus")), "", dt2.Rows(0).Item("ConStatus"))
            TextName.Text = IIf(IsDBNull(dt2.Rows(0).Item("CustName")), "", dt2.Rows(0).Item("CustName"))
            TextApply.Text = IIf(IsDBNull(dt2.Rows(0).Item("Apply")), "", dt2.Rows(0).Item("Apply"))
            TextLoan.Text = IIf(IsDBNull(dt2.Rows(0).Item("LoanType")), "", dt2.Rows(0).Item("LoanType"))
            TextOrigin.Text = IIf(IsDBNull(dt2.Rows(0).Item("LoanAmount")), "0.00", Format(dt2.Rows(0).Item("LoanAmount"), "#,##0.00"))
            TextBalance.Text = IIf(IsDBNull(dt2.Rows(0).Item("LoanBalance")), "0.00", Format(dt2.Rows(0).Item("LoanBalance"), "#,##0.00"))
            PayType = IIf(IsDBNull(dt2.Rows(0).Item("PaymentType")), "", dt2.Rows(0).Item("PaymentType"))
            RateType = IIf(IsDBNull(dt2.Rows(0).Item("InterestType")), "", dt2.Rows(0).Item("InterestType"))
            TextIntRate.Text = IIf(IsDBNull(dt2.Rows(0).Item("CurIntRate")), "0.0000", Format(dt2.Rows(0).Item("CurIntRate"), "##0.0000"))
            TextMonPay.Text = IIf(IsDBNull(dt2.Rows(0).Item("PeriodAmount")), "0.00", Format(dt2.Rows(0).Item("PeriodAmount"), "#,##0.00"))
            TextPeriod.Text = IIf(IsDBNull(dt2.Rows(0).Item("LoanMonth")), "", dt2.Rows(0).Item("LoanMonth"))
            TextFirst.Text = IIf(IsDBNull(dt2.Rows(0).Item("DayofPayment")), "", dt2.Rows(0).Item("DayofPayment"))
            MskStart.Text = IIf(IsDBNull(dt2.Rows(0).Item("StartDate")), "__/__/____", dt2.Rows(0).Item("StartDate"))
            MskExpiry.Text = IIf(IsDBNull(dt2.Rows(0).Item("ExpiryDate")), "__/__/____", dt2.Rows(0).Item("ExpiryDate"))
            'TmpLast = IIf(IsDBNull(dt2.Rows(0).Item("LastPayDate")), "", dt2.Rows(0).Item("LastPayDate"))
            MskLastPay.Text = IIf(IsDBNull(dt2.Rows(0).Item("LastPayDate")), "", dt2.Rows(0).Item("LastPayDate"))
            If MskLastPay.Text = "" Or MskLastPay.Text = "__/__/____" Or MskLastPay.Text = "  /  /" Then
                MskLastPay.Text = IIf(IsDBNull(dt2.Rows(0).Item("IntStartDate")), "", dt2.Rows(0).Item("IntStartDate"))
            End If
        End If
        dt2.Dispose()
        LvData3.Clear()
        If PayType = "0" Then
            TextPayType.Text = "Installment"
            FindInstallment()
        Else
            TextPayType.Text = "NonInstallment"
        End If
        ListInt.Clear()
        If RateType = "TIER" Then FindIntRate()

        Me.Refresh()
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub FindIntRate()
        HeaderIntRate()
        Dim check As Boolean = True
        cSql = "SELECT * FROM  pAppInterestRate where AppID='" & SAppID & "' Order by SeqNo"
        RefreshIntRate()
    End Sub

    Private Sub HeaderIntRate()
        ListInt.Clear()
        ListInt.View = View.Details
        ListInt.GridLines = True
        ListInt.FullRowSelect = True
        ListInt.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListInt.Columns.Add("", 5, HorizontalAlignment.Left)
        ListInt.Columns.Add("No", 50, HorizontalAlignment.Left)
        ListInt.Columns.Add("#Month", 50, HorizontalAlignment.Left)
        ListInt.Columns.Add("RateType", 70, HorizontalAlignment.Right)
        ListInt.Columns.Add("BaseRate", 70, HorizontalAlignment.Right)
        ListInt.Columns.Add("Spread", 70, HorizontalAlignment.Right)
        ListInt.Columns.Add("IntRate", 70, HorizontalAlignment.Right)
    End Sub

    Private Sub RefreshIntRate()
        ListInt.Items.Clear()
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(7) As String
        Dim itm As ListViewItem
        For i = 0 To dt3.Rows.Count - 1
            str(1) = dt3.Rows(i).Item("SeqNo")
            str(2) = dt3.Rows(i).Item("NoMonth")
            str(3) = dt3.Rows(i).Item("RateType")
            str(4) = Format(dt3.Rows(i).Item("BaseIntRate"), "#,##0.0000")
            str(5) = Format(dt3.Rows(i).Item("Spread"), "#,##0.0000")
            str(6) = Format(dt3.Rows(i).Item("IntRate"), "#,##0.0000")
            itm = New ListViewItem(str)
            ListInt.Items.Add(itm)
            itm = Nothing
        Next
        dt3.Dispose()
    End Sub

    Private Sub FindInstallment()
        HeaderInstall()
        Dim check As Boolean = True
        cSql = "select a.ConID as ConID, a.Pno as Pno, a.PayDate as PayDate, a.NoDays as NoDays, " _
             & "Principle, IntRate, PayAmt, IntPay, PrincPay, PaidFlag, PaidDate FROM  pAppPaymentDet as a " _
             & "left outer join  pAppPaymentPaid As b On a.conid = b.conid And a.pNo = b.pNo  " _
             & "where a.ConID ='" & SelectID.Text & "' Order by a.Pno"
        RefreshInstall()
    End Sub

    Private Sub HeaderInstall()
        LvData3.Clear()
        LvData3.View = View.Details
        LvData3.GridLines = True
        LvData3.FullRowSelect = True
        LvData3.HeaderStyle = ColumnHeaderStyle.Nonclickable
        LvData3.Columns.Add("", 5, HorizontalAlignment.Left)
        LvData3.Columns.Add("No", 35, HorizontalAlignment.Left)
        LvData3.Columns.Add("PayDate", 80, HorizontalAlignment.Left)
        LvData3.Columns.Add("NoDay", 50, HorizontalAlignment.Center)
        LvData3.Columns.Add("Principle", 80, HorizontalAlignment.Right)
        LvData3.Columns.Add("IntRate", 65, HorizontalAlignment.Right)
        LvData3.Columns.Add("PrincPay", 80, HorizontalAlignment.Right)
        LvData3.Columns.Add("IntPay", 80, HorizontalAlignment.Right)
        LvData3.Columns.Add("Flag", 450, HorizontalAlignment.Center)
        LvData3.Columns.Add("PaidDate", 80, HorizontalAlignment.Center)
    End Sub

    Private Sub RefreshInstall()
        LvData3.Items.Clear()
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(10) As String
        Dim itm As ListViewItem
        For i = 0 To dt3.Rows.Count - 1
            str(1) = dt3.Rows(i).Item("Pno")
            str(2) = dt3.Rows(i).Item("PayDate")
            str(3) = dt3.Rows(i).Item("NoDays")
            str(4) = Format(dt3.Rows(i).Item("Principle"), "#,##0.00")
            str(5) = Format(dt3.Rows(i).Item("IntRate"), "#,##0.0000")
            str(6) = Format(dt3.Rows(i).Item("PrincPay"), "#,##0.00")
            str(7) = Format(dt3.Rows(i).Item("IntPay"), "#,##0.00")
            str(8) = IIf(IsDBNull(dt3.Rows(i).Item("PaidFlag")), "", dt3.Rows(i).Item("PaidFlag"))
            str(9) = IIf(IsDBNull(dt3.Rows(i).Item("PaidDate")), "", dt3.Rows(i).Item("PaidDate"))
            itm = New ListViewItem(str)
            LvData3.Items.Add(itm)
            itm = Nothing
        Next
        dt3.Dispose()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LvData3.Items.Clear()
        InitScreen()
        SelectDate.Text = ""
        SelectID.Text = ""
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        PanelHist.Visible = True
        ListV2.Clear()
        LNAME.Text = "Paymant History"
        FindPayHist()
    End Sub

    Private Sub CheckClose_CheckedChanged(sender As Object, e As EventArgs) Handles CheckClose.CheckedChanged
        If CheckClose.Checked = True Then
            cboPaid.Text = "รายการปิดบัญชี"
            cboPaid.Enabled = False
        Else
            cboPaid.Enabled = True
            cboPaid.Text = "รายการค้างชำระ"
        End If
        TextFor.Text = cboPaid.Text
    End Sub

    Private Sub cboPaid_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPaid.SelectedIndexChanged
        If cboPaid.Text = "รายการปิดบัญชี" Then
            CheckClose.Checked = True : cboPaid.Enabled = False
        Else
            CheckClose.Checked = False : cboPaid.Enabled = True
        End If
        TextFor.Text = cboPaid.Text
    End Sub

    Private Sub FindPayHist()
        cSql = "Select ConID, Paydate, PaidRefNo, PayNo,  PaidAmt, PrinAmt, IntAmt,IntPenalty,  " _
            & "PayDesc, PayNote, ReceiptNo, UpdateDate  FROM  pPaymentMain " _
            & "where ConID='" & SelectID.Text & "' Order by PayDate,PaidRefNo "
        RefreshPaymentH()
    End Sub

    Private Sub HeaderPaymentH()
        ListV2.Clear()
        ListV2.View = View.Details
        ListV2.GridLines = True
        ListV2.FullRowSelect = True
        ListV2.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListV2.Columns.Add("", 3, HorizontalAlignment.Left)
        ListV2.Columns.Add("Con.ID", 90, HorizontalAlignment.Left)
        ListV2.Columns.Add("PayDate", 90, HorizontalAlignment.Left)
        ListV2.Columns.Add("PaidRef", 120, HorizontalAlignment.Left)
        ListV2.Columns.Add("Seq", 0, HorizontalAlignment.Right)
        ListV2.Columns.Add("Paid Amt.", 100, HorizontalAlignment.Right)
        ListV2.Columns.Add("Princ.", 100, HorizontalAlignment.Right)
        ListV2.Columns.Add("Int.", 90, HorizontalAlignment.Right)
        ListV2.Columns.Add("Penalty", 90, HorizontalAlignment.Right)
        ListV2.Columns.Add("PayBy", 90, HorizontalAlignment.Left)
        ListV2.Columns.Add("Receipt", 110, HorizontalAlignment.Left)
        ListV2.Columns.Add("Note", 130, HorizontalAlignment.Left)
    End Sub

    Private Sub RefreshPaymentH()
        Dim TmpPay As String = ""
        LvData3.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(12) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("ConID")
            TmpPay = dt1.Rows(i).Item("Paydate")
            str(2) = Mid(TmpPay, 7, 2) & "/" & Mid(TmpPay, 5, 2) & "/" & Mid(TmpPay, 1, 4)
            str(3) = dt1.Rows(i).Item("PaidRefNo")
            str(4) = dt1.Rows(i).Item("PayNo")
            str(5) = Format(dt1.Rows(i).Item("PaidAmt"), "#,##0.00")
            str(6) = Format(dt1.Rows(i).Item("PrinAmt"), "#,##0.00")
            str(7) = Format(dt1.Rows(i).Item("IntAmt"), "#,##0.00")
            str(8) = Format(dt1.Rows(i).Item("IntPenalty"), "#,##0.00")
            str(9) = IIf(IsDBNull(dt1.Rows(i).Item("PayDesc")), "", dt1.Rows(i).Item("PayDesc"))
            str(10) = IIf(IsDBNull(dt1.Rows(i).Item("ReceiptNo")), "", dt1.Rows(i).Item("ReceiptNo"))
            str(11) = IIf(IsDBNull(dt1.Rows(i).Item("PayNote")), "", dt1.Rows(i).Item("PayNote"))
            itm = New ListViewItem(str)
            ListV2.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Public Function showdateList(dateint As String) As String
        Dim res As String = ""
        If dateint = "        " Then
            res = ""
        Else
            res = dateint.Substring(6, 2) & "/" & dateint.Substring(4, 2) & "/" & dateint.Substring(0, 4)
        End If
        Return res
    End Function

    Private Sub BtnFindConID_Click(sender As Object, e As EventArgs) Handles BtnFindConID.Click
        PanelSusp.Visible = True
        PanelHist.Visible = False
        ListSusp.Clear()
        FindContract()
    End Sub

    Private Sub FindContract()
        HeaderContract()
        Dim check As Boolean = True
        cSql = "SELECT  ConID, AppID,ConStatus,AppCIFNo, (Cust_Name +' '+Cust_LastName) as CustName, " &
               "(ApplyType+' '+LoanReqName) as Apply, (LoanType+' '+HireName) as LoanType, LoanAmount," &
               " LoanBalance, FirstPayDate  FROM  pAppContract as a LEFT OUTER JOIN  " &
               "dbo.mCustomer as b On a.AppCIFNo = b.Cust_Code LEFT OUTER JOIN " &
               "dbo.mLoanRequest as c on a.ApplyType = c.LoanReqType LEFT OUTER JOIN " &
               "dbo.mLoanType as d on a.LoanType = d.HireID " &
               " Where isnull(ConID,'') <> '' order by AppID "
        RefreshContract()
    End Sub

    Private Sub HeaderContract()
        ListSusp.Clear()
        ListSusp.View = View.Details
        ListSusp.GridLines = True
        ListSusp.FullRowSelect = True
        ListSusp.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListSusp.Columns.Add("", 5, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Con.ID", 100, HorizontalAlignment.Left)
        ListSusp.Columns.Add("AppID", 0, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Status", 50, HorizontalAlignment.Left)
        ListSusp.Columns.Add("CIF No", 80, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Customer Name", 130, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Apply For", 90, HorizontalAlignment.Left)
        ListSusp.Columns.Add("LoanType", 90, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Loan Amt.", 90, HorizontalAlignment.Right)
        ListSusp.Columns.Add("Balance", 90, HorizontalAlignment.Right)
        ListSusp.Columns.Add("First Pay", 90, HorizontalAlignment.Center)
    End Sub

    Private Sub RefreshContract()
        ListSusp.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(11) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = IIf(IsDBNull(dt1.Rows(i).Item("ConID")), "", dt1.Rows(i).Item("ConID"))
            str(2) = dt1.Rows(i).Item("AppID")
            str(3) = IIf(IsDBNull(dt1.Rows(i).Item("ConStatus")), "", dt1.Rows(i).Item("ConStatus"))
            str(4) = dt1.Rows(i).Item("AppCIFNo")
            str(5) = dt1.Rows(i).Item("CustName")
            str(6) = dt1.Rows(i).Item("Apply")
            str(7) = dt1.Rows(i).Item("LoanType")
            str(8) = Format(dt1.Rows(i).Item("LoanAmount"), "#,##0.00")
            str(9) = Format(dt1.Rows(i).Item("LoanBalance"), "#,##0.00")
            str(10) = IIf(IsDBNull(dt1.Rows(i).Item("FirstPayDate")), "", dt1.Rows(i).Item("FirstPayDate"))
            itm = New ListViewItem(str)
            ListSusp.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub BtnCloseSusp_Click(sender As Object, e As EventArgs) Handles BtnCloseSusp.Click
        PanelSusp.Visible = False
    End Sub

    Private Sub ListSusp_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListSusp.SelectedIndexChanged
        Dim TmpDay As String = ""
        SelectID.Text = ListSusp.FocusedItem.SubItems(1).Text()
        PanelSusp.Visible = False
        cboPaid.Text = "รายการค้างชำระ"
        ShowContract(SelectID.Text, cboPaid.Text)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        PanelHist.Visible = False
    End Sub
End Class