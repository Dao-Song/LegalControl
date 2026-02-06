Public Class frmSChangeAssign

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
        TxtOUser.Text = ""
        SelectID.Text = ""
        SelectST.Text = ""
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

    Private Sub FindData()
        HeaderApp()
        Dim check As Boolean = True
        cSql = "SELECT isnull(e.ConID,'') as ConID,isnull(Custname,'') + ' ' + isnull(CustLastname,'') as Custname, " _
            & "LicenceNo, isnull(e.ConStatus,'') as ConStatus, " _
            & "isnull(e.SubStatus,'') as SubStatus,isnull(e.AssignUser,'') as AssignUser,AssignDate,LatePeriod " _
            & "FROM dbo.pContract AS e LEFT OUTER JOIN " _
            & "dbo.pApplication AS a  ON a.AppID = e.AppID LEFT OUTER JOIN " _
            & "dbo.vCust0 ON a.AppID = dbo.vCust0.AppID  "

        If Trim(SelectID.Text) <> "" Then
            cSql += " where ConID like '%" & Trim(SelectID.Text) & "%' "
            If SelectST.Text <> "" Then
                cSql += " And SubStatus = '" & Trim(SelectST.Text) & "' order by e.ConId"
            Else
                cSql += " where ConStatus not IN('T','W')  order by e.ConId"
            End If
        Else
            If SelectST.Text <> "" Then
                cSql += " where SubStatus = '" & Trim(UCase(SelectST.Text)) & "' order by e.ConId"
            Else
                cSql += " where ConStatus not IN('T','W')  order by e.ConId"
            End If
        End If

        RefreshApp()
        'cboFuelType.SelectedValue
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs)
        FindData()
    End Sub

    Private Sub HeaderApp()
        lvData2.Clear()
        lvData2.View = View.Details
        lvData2.GridLines = True
        lvData2.FullRowSelect = True
        lvData2.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvData2.Columns.Add("", 5, HorizontalAlignment.Left)
        lvData2.Columns.Add("Con.ID", 90, HorizontalAlignment.Left)
        lvData2.Columns.Add("Name-Surname", 150, HorizontalAlignment.Left)
        lvData2.Columns.Add("Plate", 80, HorizontalAlignment.Left)
        lvData2.Columns.Add("Status", 60, HorizontalAlignment.Right)
        lvData2.Columns.Add("Man 3", 60, HorizontalAlignment.Right)
        lvData2.Columns.Add("Ass.User", 80, HorizontalAlignment.Right)
        lvData2.Columns.Add("Ass.Date", 80, HorizontalAlignment.Right)
        lvData2.Columns.Add("Late", 70, HorizontalAlignment.Right)
    End Sub

    Private Sub RefreshApp()
        lvData2.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(9) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("ConID")
            str(2) = dt1.Rows(i).Item("Custname")
            str(3) = dt1.Rows(i).Item("LicenceNo")
            str(4) = dt1.Rows(i).Item("ConStatus")
            str(5) = IIf(IsDBNull(dt1.Rows(i).Item("SubStatus")), "", dt1.Rows(i).Item("SubStatus"))
            str(6) = IIf(IsDBNull(dt1.Rows(i).Item("AssignUser")), "", dt1.Rows(i).Item("AssignUser"))
            str(7) = IIf(IsDBNull(dt1.Rows(i).Item("AssignDate")), "", dt1.Rows(i).Item("AssignDate"))
            str(8) = IIf(IsDBNull(dt1.Rows(i).Item("LatePeriod")), "", dt1.Rows(i).Item("LatePeriod"))
            itm = New ListViewItem(str)
            lvData2.Items.Add(itm)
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

    Private Sub lvData2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvData2.SelectedIndexChanged
        'Exit Sub
        SelectID.Text = lvData2.FocusedItem.SubItems(1).Text()
        SelectST.Text = lvData2.FocusedItem.SubItems(5).Text() 'SubStatus
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        Dim AppDate As String = "__/__/____"
        Dim sPayDate As String = ""
        Dim ToDate As String = ""
        Dim NxDate As String = ""
        Dim HoldMon As Integer = 0
        Dim xDate As String = ""
        Dim NxStatus As String = ""

        If (SelectID.Text) = "" Then
            MsgBox("Please Select Contract No. to process ", MsgBoxStyle.Information)
            SelectID.Focus()
            SelectID.SelectionStart = 0
            Exit Sub
        End If
        If Trim(cboLoan.Text) = "" Then
            MsgBox("Please fill in New User or Man 3 Status ", MsgBoxStyle.Information)
            cboLoan.Focus()
            cboLoan.SelectionStart = 0
            Exit Sub
        End If

        AppDate = GetDateNowTH()
        sPayDate = Mid(AppDate, 7, 4) & Mid(AppDate, 4, 2) & Mid(AppDate, 1, 2)

        ToDate = Val(Mid(sPayDate, 1, 4)) - 543 & "-" & Mid(sPayDate, 5, 2) & "-" & Mid(sPayDate, 7, 2)
        'xDate = DateAdd("d", 1, ToDate).ToString("yyyyMMdd", engDateFormat)
        'asNextDate = Val(Mid(xDate, 1, 4)) + 543 & Mid(xDate, 5, 2) & Mid(xDate, 7, 2)
        'MaxDate = Val(Mid(dt2.Rows(0).Item("PPayPeriodDate"), 1, 4)) - 543 & "-" & Mid(dt2.Rows(0).Item("PPayPeriodDate"), 5, 2)
        'MonNo = DateDiff("m", MaxDate, ToDate) - 1

        xDate = DateAdd("m", HoldMon, ToDate).ToString("yyyyMMdd", engDateFormat)
        NxDate = Val(Mid(xDate, 1, 4)) + 543 & Mid(xDate, 5, 2) & Mid(xDate, 7, 2)

        'cSql = "insert into pLegalControl " _
        '        & "(ConID, Status, StatusDate, HoldDay, NextDate, PrevStatus, NextStatus, Remarks) values ('" _
        '        & SelectID.Text & "','" & TxtStatus.Text & "','" & sPayDate & "'," & HoldMon & ",'" _
        '        & NxDate & "','" & SelectST.Text & "','" & NxStatus & "','Transfer to Legal Dept') "
        'cErrMsg &= modCommon.GetExecuteNonQuery(cSql)


        MsgBox("Update Data Complete ", MsgBoxStyle.Information)
        InitScreen()
    End Sub

    Private Sub SelectID_LostFocus(sender As Object, e As EventArgs) Handles SelectID.LostFocus
        Dim check As Boolean = True
        Dim TmpDate As String = ""

        cboLoan.SelectedIndex = 0
        cSql = "SELECT isnull(e.ConID,'') as ConID,isnull(Custname,'') + ' ' + isnull(CustLastname,'') as Custname, " _
            & "LicenceNo, a.PPurchase, a.PPayPeriod, a.PPayTotal, a.PRate,isnull(e.ConStatus,'') as ConStatus, " _
            & "isnull(e.SubStatus,'') as SubStatus,isnull(e.AssignUser,'') as AssignUser,AssignDate,LatePeriod, " _
            & "isnull(e.VatFlag,'') as VatFlag, isnull(e.CarFlag,'') as MapFlag, CarDate  " _
            & "FROM dbo.pContract AS e LEFT OUTER JOIN " _
            & "dbo.pApplication AS a  ON a.AppID = e.AppID LEFT OUTER JOIN " _
            & "dbo.vCust0 ON a.AppID = dbo.vCust0.AppID  " _
            & "where ConID  = '" & Trim(SelectID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            SelectID.Text = dt1.Rows(0).Item("ConID")
            SelectST.Text = dt1.Rows(0).Item("ConStatus")
            TxtOUser.Text = IIf(IsDBNull(dt1.Rows(0).Item("AssignUser")), "", dt1.Rows(0).Item("AssignUser"))
            TmpDate = IIf(IsDBNull(dt1.Rows(0).Item("CarDate")), "", dt1.Rows(0).Item("CarDate"))
        Else
            SelectID.Text = ""
            SelectST.Text = ""
            TxtOUser.Text = ""
        End If
        dt1.Dispose()
    End Sub

    Private Sub btnSearch_Click_1(sender As Object, e As EventArgs) Handles btnSearch.Click
        FindData()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        InitScreen()
        lvData2.Clear()
        Me.Refresh()
    End Sub


End Class