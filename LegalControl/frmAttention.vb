Public Class frmAttention

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        InitScreen()
    End Sub

    Private Sub frmAttention_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        InitScreen()
    End Sub
    Private Sub LoadFont()
        Me.lblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Panel1.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtdetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtfollow.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.ListView1.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub InitScreen()
        Dim cDBTable As String = ""
        Dim cFieldID As String = ""
        Dim cFieldName As String = ""
        Dim cComboBox As ComboBox

        'SelectID.Text = ""
        'Maskdate.Text = "__/__/____"
        txtCIFName.Text = "" : TextSeq.Text = ""
        txtConId.Text = "" : txtLoanBalance.Text = ""
        txtdetail.Text = "" : txtfollow.Text = ""
        txtsep.Text = "" : TextMode.Text = ""
        cboIDLoan.Text = ""
        cboFrom.Text = "" : CboPlace.Text = ""
        MskNextDate.Text = "__/__/____"

        'ผู้แจ้ง
        cDBTable = "mUser"
        cFieldID = "UserID"
        cFieldName = "UserName"
        cComboBox = cboIDLoan
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",UserID +':'+ UserName " & cFieldName & " from " & cDBTable & " where GroupID = 'L'"
        ds1 = GetExecuteDataSet(cSql)
        cComboBox.DataSource = ds1.Tables(0)
        cComboBox.ValueMember = cFieldID
        cComboBox.DisplayMember = cFieldName
        ds1.Dispose()
        Maskdate.Text = Now.ToString("dd/MM/") & Now.ToString("yyyy", engDateFormat) + 543
        ListView1.Items.Clear()

    End Sub

    Private Sub ClearAttend()
        txtdetail.Text = "" : txtfollow.Text = ""
        cboIDLoan.Text = "" : TextMode.Text = ""
        cboFrom.Text = "" : CboPlace.Text = "" : TextSeq.Text = ""
        MskNextDate.Text = "__/__/____"
    End Sub

    Private Sub Buttonsave_Click(sender As Object, e As EventArgs) Handles Buttonsave.Click
        Dim SConId As String = ""
        Dim TmpDate As String = ""

        If (txtAppId.Text) = "" Then
            MsgBox("กรุณากรอก ConID", MsgBoxStyle.Information)
            txtAppId.Focus()
            txtAppId.SelectionStart = 0
            Exit Sub
        End If

        cSql = "select ConID from pContract where ConID ='" & txtAppId.Text & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            SConId = dt2.Rows(0).Item("ConID")
        End If
        dt2.Dispose()

        If SConId = "" Then
            MsgBox("Not found ConID in Database ", MsgBoxStyle.Information)
            txtAppId.Text = ""
            txtAppId.Focus()
            txtAppId.SelectionStart = 0
            Exit Sub
        End If

        If Trim(Maskdate.Text) = "" Then
            MsgBox("กรุณากรอกวันที่", MsgBoxStyle.Information)
            Maskdate.Focus()
            Exit Sub
        End If
        If Trim(txtdetail.Text) = "" Then
            MsgBox("กรุณากรอกรายละเอียดการติดตาม", MsgBoxStyle.Information)
            txtdetail.Focus()
            Exit Sub
        End If
        cSql = "select * from pContract_Attention where ConID ='" & txtAppId.Text & "' and ConStatus='L' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            If TextMode.Text = "NEW" Then
                cSql = "insert into pContract_Attention (ConID, TranSeq,ConStatus, FollowDate, ConUser, ConPerson, ConPlace, " _
                     & "ConProvince, ConNextDate, ConDetail, ConResult, UpDateDate, UpDateUser)  Values "
                cSql &= "('" & Trim(txtAppId.Text) & "',"
                cSql &= " '" & Trim(TextSeq.Text) & "',"
                cSql &= " 'A',"
                cSql &= " '" & SaveDateDBEng(Maskdate.Text) & "',"
                cSql &= " '" & Trim(cboIDLoan.Text) & "',"
                cSql &= " '" & Trim(cboFrom.Text) & "',"
                cSql &= " '" & Trim(CboPlace.Text) & "',"
                cSql &= " '',"
                cSql &= " '" & SaveDateDBEng(MskNextDate.Text) & "',"
                cSql &= " '" & Trim(txtdetail.Text) & "',"
                cSql &= " '" & Trim(txtfollow.Text) & "',"
                cSql &= " '" & Trim(DateString) & "',"
                cSql &= " '" & Trim(Now.ToString("HH:mm:ss")) & "',"
                cSql &= " '" & Trim(cUserID) & "')"

            Else
                cSql = "update pContract_Attention set ConDetail ='" & Trim(txtdetail.Text) & "',FollowDate ='" & Trim(SaveDateDBEng(Maskdate.Text)) & "'," _
                     & "ConResult ='" & Trim(txtfollow.Text) & "',ConUser ='" & Trim(cboIDLoan.Text) & "', " _
                     & "ConPerson ='" & Trim(cboFrom.Text) & "',ConPlace ='" & Trim(CboPlace.Text) & "', " _
                     & "ConProvince ='',ConNextDate ='" & SaveDateDBEng(MskNextDate.Text) & "', " _
                     & "UpdateUser ='" & Trim(cUserID) & "', UpdateDate ='" & DateString & " " & Now.ToString("HH:mm:ss") & "' " _
                     & "where ConID='" & Trim(txtAppId.Text) & "' And TranSeq = '" & Trim(TextSeq.Text) & "' and ConStatus = 'L' "
            End If
        Else
            cSql = "update pContract_Attention set ConDetail ='" & Trim(txtdetail.Text) & "',FollowDate ='" & Trim(SaveDateDBEng(Maskdate.Text)) & "'," _
                   & "ConResult ='" & Trim(txtfollow.Text) & "',ConUser ='" & Trim(cboIDLoan.Text) & "', " _
                   & "ConPerson ='" & Trim(cboFrom.Text) & "',ConPlace ='" & Trim(CboPlace.Text) & "', " _
                   & "ConProvince ='',ConNextDate ='" & SaveDateDBEng(MskNextDate.Text) & "', " _
                   & "UpdateUser ='" & Trim(cUserID) & "', UpdateDate ='" & DateString & " " & Now.ToString("HH:mm:ss") & "' " _
                   & "where ConID='" & Trim(txtAppId.Text) & "' And TranSeq = '" & Trim(TextSeq.Text) & "' and ConStatus = 'L' "
        End If
        dt2.Dispose()

        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

        If cErrMsg = "" Then
            MsgBox("Save data successfully.", MsgBoxStyle.Information)
            RefreshListViewCollect()
            ClearAttend()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub Maskdate_GotFocus(sender As Object, e As EventArgs) Handles Maskdate.GotFocus
        Maskdate.SelectionStart = 0
    End Sub

    Private Sub Maskdate_Validated(sender As Object, e As EventArgs) Handles Maskdate.Validated
        If Maskdate.Text <> "  /  /" Then
            If chk_Date(Maskdate.Text) = 1 Then
                Maskdate.Text = "  /  /"
                Maskdate.Focus()
                Maskdate.SelectionStart = 0
            End If
        End If
    End Sub

    Private Sub Buttonclose_Click(sender As Object, e As EventArgs) Handles Buttonclose.Click
        Close()
    End Sub

    Private Sub RefreshListViewCollect()
        ListView1.Items.Clear()
        HeaderApp()

        cSql = "SELECT ConID, TranSeq, FollowDate, ConUser, ConPerson, ConPlace, ConProvince, ConNextDate, ConDetail, " _
            & " ConResult, UpDateDate, UpDateUser,ConStatus " _
            & " FROM dbo.pContract_Attention  where ConID = '" & Trim(txtAppId.Text) & "' order by TranSeq"

        RefreshApp()

    End Sub
    Private Sub RefreshApp()

        ListView1.Items.Clear()
        Dim str(13) As String
        Dim itm As ListViewItem
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt1.Rows.Count - 1
            str(1) = IIf(IsDBNull(dt1.Rows(i).Item("TranSeq")), "", dt1.Rows(i).Item("TranSeq"))
            str(2) = ShowDate(IIf(IsDBNull(dt1.Rows(i).Item("FollowDate")), "", dt1.Rows(i).Item("FollowDate")))
            str(3) = IIf(IsDBNull(dt1.Rows(i).Item("ConUser")), "", dt1.Rows(i).Item("ConUser"))
            str(4) = IIf(IsDBNull(dt1.Rows(i).Item("ConPerson")), "", dt1.Rows(i).Item("ConPerson"))
            str(5) = IIf(IsDBNull(dt1.Rows(i).Item("ConPlace")), "", dt1.Rows(i).Item("ConPlace"))
            str(6) = IIf(IsDBNull(dt1.Rows(i).Item("ConProvince")), "", dt1.Rows(i).Item("ConProvince"))
            str(7) = ShowDate(IIf(IsDBNull(dt1.Rows(i).Item("ConNextDate")), "", dt1.Rows(i).Item("ConNextDate")))
            str(8) = IIf(IsDBNull(dt1.Rows(i).Item("ConDetail")), "", dt1.Rows(i).Item("ConDetail"))
            str(9) = IIf(IsDBNull(dt1.Rows(i).Item("ConResult")), "", dt1.Rows(i).Item("ConResult"))
            str(10) = IIf(IsDBNull(dt1.Rows(i).Item("UpDateDate")), "", dt1.Rows(i).Item("UpDateDate"))
            str(11) = IIf(IsDBNull(dt1.Rows(i).Item("ConStatus")), "", dt1.Rows(i).Item("ConStatus"))
            itm = New ListViewItem(str)
            ListView1.Items.Add(itm)
            itm = Nothing
        Next

        dt1.Dispose()
    End Sub

    Private Sub HeaderApp()
        ListView1.Clear()
        ListView1.View = View.Details
        ListView1.GridLines = True
        ListView1.FullRowSelect = True
        ListView1.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListView1.Columns.Add("", 5, HorizontalAlignment.Left)
        ListView1.Columns.Add("Seq", 40, HorizontalAlignment.Left)
        ListView1.Columns.Add("วันที่", 80, HorizontalAlignment.Left)
        ListView1.Columns.Add("พนักงาน", 100, HorizontalAlignment.Left)
        ListView1.Columns.Add("ติดตามจาก", 80, HorizontalAlignment.Left)
        ListView1.Columns.Add("สถานที่ติดตาม", 80, HorizontalAlignment.Left)
        ListView1.Columns.Add("จังหวัด", 80, HorizontalAlignment.Left)
        ListView1.Columns.Add("วันนัดชำระ", 90, HorizontalAlignment.Left)
        ListView1.Columns.Add("รายละเอียด", 300, HorizontalAlignment.Left)
        ListView1.Columns.Add("ผลการติดตาม", 300, HorizontalAlignment.Left)
        ListView1.Columns.Add("TranSeq", 0, HorizontalAlignment.Left)
        ListView1.Columns.Add("ConStatus", 0, HorizontalAlignment.Left)
    End Sub

    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged

        TextMode.Text = "EDIT"
        TextSeq.Text = ListView1.FocusedItem.SubItems(1).Text()
        txtdetail.Text = Trim(ListView1.FocusedItem.SubItems(8).Text)
        txtfollow.Text = Trim(ListView1.FocusedItem.SubItems(9).Text)
        Maskdate.Text = Trim(ListView1.FocusedItem.SubItems(2).Text)
        MskNextDate.Text = Trim(ListView1.FocusedItem.SubItems(7).Text)
        cboIDLoan.Text = Trim(ListView1.FocusedItem.SubItems(3).Text)
        cboFrom.Text = Trim(ListView1.FocusedItem.SubItems(4).Text)
        CboPlace.Text = Trim(ListView1.FocusedItem.SubItems(5).Text)

    End Sub

    Private Sub ShowContract()
        Dim custFName As String = ""
        Dim custcar As String = ""
        Dim custregist As String = ""
        cSql = "SELECT isnull(A.AppID,'') as AppID,ConID,isnull( C.Cust_Name,'') + ' ' + isnull(C.Cust_LastName,'') as Custname, " _
         & " A.LoanAmount, A.LoanBalance, A.LastPayDate " _
             & "FROM pAppContract AS A LEFT OUTER JOIN " _
             & " View_Customer AS C ON A.AppCIFNo = C.Cust_Code " _
             & " where A.AppID = '" & Trim(txtAppId.Text) & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            custFName = IIf(IsDBNull(dt2.Rows(0).Item("CustName")), "", dt2.Rows(0).Item("CustName"))
            txtCIFName.Text = custFName
            txtLoanAmount.Text = IIf(IsDBNull(dt2.Rows(0).Item("LoanAmount")), 0, dt2.Rows(0).Item("LoanAmount"))
            txtLoanBalance.Text = IIf(IsDBNull(dt2.Rows(0).Item("LoanBalance")), 0, dt2.Rows(0).Item("LoanBalance"))
            txtConId.Text = IIf(IsDBNull(dt2.Rows(0).Item("ConID")), "", dt2.Rows(0).Item("ConID"))
        End If
    End Sub

    Private Sub Buttonnew_Click(sender As Object, e As EventArgs) Handles Buttonnew.Click
        Dim TmpSeq As Integer = 0
        InitScreen()
        txtAppId.Text = ""
    End Sub

    Private Sub SelectID_Lostfocus(sender As Object, e As EventArgs) Handles txtAppId.LostFocus

        InitScreen()
        ShowContract()
        RefreshListViewCollect()

    End Sub

    Private Sub MskNextDate_GotFocus(sender As Object, e As EventArgs) Handles MskNextDate.GotFocus
        MskNextDate.SelectionStart = 0
    End Sub

    Private Sub MskNextDate_Validated(sender As Object, e As EventArgs) Handles MskNextDate.Validated
        If MskNextDate.Text <> "  /  /" Then
            If chk_Date(MskNextDate.Text) = 1 Then
                MskNextDate.Text = "  /  /"
                MskNextDate.Focus()
                MskNextDate.SelectionStart = 0
            End If
        End If
    End Sub

    Private Sub TextSeq_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextSeq.KeyPress
        e.Handled = KeyNumber(TextSeq.Text, e)
    End Sub
    Private Sub TextSeq_LostFocus(sender As Object, e As EventArgs) Handles TextSeq.LostFocus
        TextSeq.Text = FormatNumber(ChkNumber(TextSeq.Text), 0)
    End Sub

    Private Sub cboIDLoan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboIDLoan.SelectedIndexChanged
        'cboIDLoan.SelectedValue
        'cboIDLoan.Text = cboIDLoan.SelectedValue
    End Sub


    Private Sub CboProvince_SelectedIndexChanged(sender As Object, e As EventArgs)
        'CboProvince.Text = CboProvince.SelectedValue
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim TmpSeq As Integer = 0
        TextMode.Text = "NEW"
        cSql = "select Max(TranSeq) as Seq from pContract_Attention where ConID='" & Trim(txtAppId.Text) & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            TmpSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))
            TextSeq.Text = Format(TmpSeq + 1, "##0")
        Else
            TextSeq.Text = "1"
        End If
        dt2.Dispose()
        Maskdate.Text = Now.ToString("dd/MM/") & Now.ToString("yyyy", engDateFormat) + 543
        Me.Refresh()
    End Sub


    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim frmFind As New frmSearchOuts
        frmFind.ShowDialog()
    End Sub

    Private Sub Buttondelect_Click(sender As Object, e As EventArgs) Handles Buttondelect.Click

    End Sub
End Class
