Imports System.Data.OleDb
Imports System.Xml
Imports System.IO
Public Class FrmTransfer

    Public tc As TabControl
    Public ts As Integer
    Public conid As String = ""
    Dim GetfileName As String
    Dim Docp As String = cPathDoc & "\Legal\Documents"
    Dim dtG As New DataTable
    Public constatus As String = ""
    Public condate As String = ""
    Public AppId As String = ""
    Dim fTH As New Font(pfTH.Families(0), 14, FontStyle.Bold)
    Dim fAn As New Font(pfTH.Families(0), 9, FontStyle.Bold)

    Private Sub FrmTransfer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        Dim cDBTable As String = ""
        Dim cFieldID As String = ""
        Dim cFieldName As String = ""
        Dim FStat As String = ""
        'btnBackState.Enabled = False

        FStat = cbostatus.SelectedIndex
        If FStat <> "" Then
            txtget.Text = cbostatus.SelectedIndex
            RefreshListView()
        End If
        showStatus()
        showOStatus()
        showFlow()
        showNStatus()
        showUser()
        cSql = "select  UserID,UserName"
        cSql &= " from mUser where UserID='" & cUserID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TxtOUser.Text = dt1.Rows(0).Item("UserName")
        End If
        If LblMenu.Text = "รับเรื่องมาดำเนินคดี" Then
            getthestory()
        End If
    End Sub
    Private Sub LoadFont()
        Me.LblMenu.Font = fAn
        Me.btnReset.Font = fTH
        Me.btncancel.Font = fTH
        Me.btnsearch.Font = fTH
        Me.btnsave.Font = fTH
        Me.btnclose.Font = fTH
        Me.btnStatus.Font = fTH
        Me.btnDetail.Font = fTH

        Me.TableLayoutPanel1.Font = fTH
        Me.Panel7.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)

        Me.dgvshow.DefaultCellStyle.Font = fTH
        Me.dgvshow.ColumnHeadersHeight = 26
        Me.dgvshow.ColumnHeadersDefaultCellStyle.Font = fTH
        Me.dgvshow.RowsDefaultCellStyle.Font = fTH
        Me.dgvshow.RowHeadersDefaultCellStyle.Font = fTH
        Me.dgvshow.Font = fTH
        Me.dgvshow.RowTemplate.Height = 26

        Me.dgvQuery.DefaultCellStyle.Font = fTH
        Me.dgvQuery.ColumnHeadersHeight = 26
        Me.dgvQuery.ColumnHeadersDefaultCellStyle.Font = fTH
        Me.dgvQuery.RowsDefaultCellStyle.Font = fTH
        Me.dgvQuery.RowHeadersDefaultCellStyle.Font = fTH
        Me.dgvQuery.Font = fTH
        Me.lblList.Font = New Font(pfTH.Families(0), 16, FontStyle.Bold)

        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvshow, fTH)
        ForceDataGridViewFont(Me.dgvQuery, fTH)

    End Sub
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtConID.Text = ""
        rdoGetStatus.Checked = False
        cbostatus.SelectedIndex = 0
        RefreshListView()
        PanelQuery.Visible = False
        PanelDetail.Visible = False
    End Sub
    Private Sub showUser()
        cSql = "select  UserID,UserName"
        cSql &= " from mUser"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cboLoan.DataSource = dt1
        cboLoan.ValueMember = "UserID"
        cboLoan.DisplayMember = "UserName"
        cboLoan.SelectedValue = Trim(cUserID)

    End Sub
    Private Sub showFlow()
        cSql = "select  LgTypeID,LgTypeName"
        cSql &= " from mLegalType order by abs(LgTypeID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cboType.DataSource = dt1
        cboType.ValueMember = "LgTypeID"
        cboType.DisplayMember = "LgTypeName"
        cboType.SelectedIndex = 0
    End Sub
    Private Sub showStatus()
        cSql = "select  LgFlowID,LgFlowID + ' : ' + LgFlowName as LgN"
        cSql &= " from mLegalStep order by CONVERT(INT,(replace(LgFlowID,'N',0))) " 'order by abs(LgFlowID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cbostatus.DataSource = dt1
        cbostatus.ValueMember = "LgFlowID"
        cbostatus.DisplayMember = "LgN"
        cbostatus.SelectedIndex = 0
    End Sub
    Private Sub showOStatus()
        cSql = "select  LgFlowID,LgFlowID + ' : ' + LgFlowName as LgN"
        cSql &= " from mLegalStep order by CONVERT(INT,(replace(LgFlowID,'N',0))) " 'order by abs(LgFlowID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cboOStatus.DataSource = dt1
        cboOStatus.ValueMember = "LgFlowID"
        cboOStatus.DisplayMember = "LgN"
        cboOStatus.SelectedIndex = 0
    End Sub
    Private Sub showNStatus()
        cSql = ""
        cSql = "  SELECT f.LgFlowID,s.LgFlowName FROM mLegalFlow f 
                     inner join mLegalStep s on  f.LgFlowID= s.LgFlowID "
        If cboType.SelectedIndex > 0 Then
            cSql &= "  where LgTypeID ='" & Trim(cboType.SelectedValue) & "'  "
        End If
        cSql &= "  Order by LgTypeID,LgFlowSeq "
        'cSql = "select  LgFlowID,LgFlowID + ' : ' + LgFlowName as LgN"
        'cSql &= " from mLegalStep "
        ''If cboOStatus.SelectedIndex <> 0 Then
        ''    If cboOStatus.SelectedValue = "N" Then
        ''        If cboType.SelectedValue = "10" And cboType.SelectedItem IsNot Nothing Then
        ''            cSql &= " where LgFlowID in ('1','N')"
        ''            cSql &= " or LgFlowID in (SELECT LgNextFlowID From mLegalFlow where LgTypeID='10' ) "
        ''        End If
        ''    Else
        ''        If cboType.SelectedValue = "10" And cboType.SelectedItem IsNot Nothing Then
        ''            cSql &= " where LgFlowID in ('1')"
        ''            cSql &= " or LgFlowID in (SELECT LgNextFlowID From mLegalFlow where LgTypeID='10' ) "
        ''        End If
        ''    End If
        ''End If
        'If cboType.SelectedValue = "10" And cboType.SelectedItem IsNot Nothing Then
        '    cSql &= " where LgFlowID in ('1','N')"
        '    cSql &= " or LgFlowID in (SELECT LgNextFlowID From mLegalFlow where LgTypeID='10' ) "
        'End If
        'If cboType.SelectedIndex <> 0 Then
        '    If cboType.SelectedValue <> "10" And cboType.SelectedItem IsNot Nothing Then
        '        cSql &= " where LgFlowID in (SELECT LgNextFlowID From mLegalFlow where LgTypeID='" & cboType.SelectedValue & "') "
        '        ' cSql &= " Or LgFlowID in (SELECT LgFlowID From mLegalFlow where LgFlowID='" & cboOStatus.SelectedValue & "')  "
        '    End If
        'End If
        'cSql &= " order by CONVERT(INT,(replace(LgFlowID,'N',0))) " 'order by abs(LgFlowID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cboNStatus.DataSource = dt1
        cboNStatus.ValueMember = "LgFlowID"
        cboNStatus.DisplayMember = "LgFlowName"
        'If cboType.SelectedIndex = 0 Then
        '    cboNStatus.SelectedIndex = 0
        'Else
        '    If cboOStatus.SelectedValue = "N" And cboType.SelectedValue = "10" Then
        '        cboNStatus.SelectedValue = "1"
        '    End If
        'End If

    End Sub

    Private Sub RefreshList()
        cSql = " SELECT AppID,convert(varchar(20),dateadd(year,+543,convert(varchar(20),AppDate)),103) as AppDate"
        cSql &= " ,ConStatus,SubStatus,AppCIFNo,LoanType,StartDate"
        cSql &= " FROM pAppContract  where ConStatus='L' and SubStatus not in ('N')"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvshow.DataSource = dt1
        dt1.Dispose()
        CalculateNet()
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        If txtConID.Text <> "" And cbostatus.Text <> "" Then
            RefreshListView()
        Else
            If txtConID.Text = "" Then
                If cbostatus.SelectedIndex >= 0 Then
                    RefreshListView()
                Else
                    'MsgBox("ไม่มีข้อมูลที่ค้นหา", MsgBoxStyle.Information)
                End If
            Else
                RefreshListView()
            End If

        End If
        txtConID.Text = ""
        CalculateNet()
    End Sub

    Private Sub txtConID_KeyDown(sender As Object, e As KeyEventArgs) Handles txtConID.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnsearch_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub cbostatus_KeyDown(sender As Object, e As KeyEventArgs) Handles cbostatus.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnsearch_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub Refreshsearch()

        txtget.Text = cbostatus.Text
        cSql = " SELECT  a.ConID, ISNULL(c.Cust_Name, N'') + ' ' + ISNULL(c.Cust_LastName, N'') AS Custname, a.SubStatus, s.LgFlowName"
        cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,d.LgStatusDate), 103) as LgStatusDate, CONVERT(VARCHAR(10), DATEADD(yyyy,+543,l.NotisDate), 103) as NotisDate, CONVERT(VARCHAR(10), DATEADD(yyyy,+543,d.RequestPetitionDate), 103) as RequestPetitionDate, d.Capital, d.CreateUser"
        cSql &= " ,case a.Approves when 'A' then 'ดำเนินการอยู่' when 'T' then 'ปิดบัญชี' when 'E' then 'ปิดคดี' end Approve,a.Court"
        cSql &= " FROM pLegalContract AS a LEFT OUTER JOIN pLegalDetail AS d ON a.ConID = d.ConID "
        cSql &= " LEFT OUTER JOIN  mLegalStep AS s ON a.SubStatus = s.LgFlowID "
        cSql &= " LEFT OUTER JOIN  View_Customer AS c ON a.ConCIFNo = c.Cust_Code"
        cSql &= " LEFT OUTER JOIN  pCollectionletters  AS l ON a.ConID = l.ConId "
        cSql &= " where a.ConStatus='L' and a.SubStatus not in ('F','L') " 'and a.SubStatus ='N'"
        If Trim(txtget.Text) <> "" Then
            cSql &= " and a.Substatus = '" & cbostatus.SelectedValue & "' "
        End If
        If txtConID.Text <> "" Then
            cSql &= " and a.ConID LIKE '%" & txtConID.Text & "%'  "
        End If
        cSql &= " Order by a.UpdateDate DESC"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvshow.DataSource = dt1
        If dt1.Rows.Count = 0 Then
            'MsgBox("ไม่มีข้อมูลที่ค้นหา", MsgBoxStyle.Information)
        End If
        dt1.Dispose()
        modifyList()
        CalculateNet()

    End Sub
    Private Sub RefreshListView()
        If txtConID.Text <> "" And cbostatus.Text <> "" Then
            Refreshsearch()
        Else
            If txtConID.Text = "" Then
                Refreshsearch()
            Else
                cSql = " SELECT  a.ConID, ISNULL(c.Cust_Name, N'') + ' ' + ISNULL(c.Cust_LastName, N'') AS Custname, a.SubStatus, s.LgFlowName"
                cSql &= " , CONVERT(VARCHAR(10), DATEADD(yyyy,+543,d.LgStatusDate), 103) as LgStatusDate, CONVERT(VARCHAR(10), DATEADD(yyyy,+543,l.NotisDate), 103) as NotisDate, CONVERT(VARCHAR(10), DATEADD(yyyy,+543,d.RequestPetitionDate), 103) as RequestPetitionDate, d.Capital, d.CreateUser"
                cSql &= " ,case a.Approves when 'A' then 'ดำเนินการอยู่' when 'T' then 'ปิดบัญชี' when 'E' then 'ปิดคดี' end Approve,a.Court"
                cSql &= " FROM pLegalContract AS a LEFT OUTER JOIN pLegalDetail AS d ON a.ConID = d.ConID "
                cSql &= " LEFT OUTER JOIN  mLegalStep AS s ON a.SubStatus = s.LgFlowID "
                cSql &= " LEFT OUTER JOIN  View_Customer AS c ON a.ConCIFNo = c.Cust_Code"
                cSql &= " LEFT OUTER JOIN  pCollectionletters  AS l ON a.ConID = l.ConId "
                cSql &= " where a.ConStatus='L' and a.SubStatus not in ('F') and a.ConID LIKE '%" & txtConID.Text & "%' and not a.ConID ='' "
                cSql &= " Order by a.UpdateDate DESC"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                dgvshow.DataSource = dt1
            End If
        End If
        dt1.Dispose()
        modifyList()
        CalculateNet()

    End Sub
    Sub modifyList()
        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).HeaderText = "สัญญาเลขที่"
        dgvshow.Columns(0).Width = 110
        dgvshow.Columns(1).HeaderText = "ชื่อลูกหนี้"
        dgvshow.Columns(1).Width = 250
        dgvshow.Columns(2).HeaderText = "สถานะ"
        dgvshow.Columns(2).Width = 100
        dgvshow.Columns(2).Visible = False
        dgvshow.Columns(3).HeaderText = "สถานะ"
        dgvshow.Columns(3).Width = 250
        dgvshow.Columns(4).HeaderText = "วันที่ดำเนินคดี"
        dgvshow.Columns(4).Width = 120
        dgvshow.Columns(5).HeaderText = "วันที่ยื่นโนติส"
        dgvshow.Columns(5).Width = 120
        dgvshow.Columns(6).HeaderText = "วันที่ยื่นฟ้อง"
        dgvshow.Columns(6).Width = 120
        dgvshow.Columns(7).HeaderText = "ทุนทรัพย์ที่ยืนฟ้อง"
        dgvshow.Columns(7).Width = 140
        dgvshow.Columns(8).HeaderText = "ผู้ดำเนินการ"
        dgvshow.Columns(8).Width = 120
        dgvshow.Columns(9).HeaderText = "สถานะเลขที่สัญญา"
        dgvshow.Columns(9).Width = 140
        dgvshow.Columns(10).Visible = False
    End Sub
    Private Sub CalculateNet()
        Dim i As Integer = 0
        Dim tmpNetTotal As Double = 0
        For i = 0 To dgvshow.Rows.Count - 1
            tmpNetTotal += 1
        Next
        lbltotal.Text = tmpNetTotal
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        If MessageBox.Show("คุณต้องการ Exit ใช่หรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
            If LblMenu.Text = "รับเรื่องมาดำเนินคดี" Then
                Dim frm As New FrmCheck
                frm.cboType.SelectedValue = 10
                OpenChildForms(frm)
            End If
            Close()
        End If
    End Sub

    Private Sub cbostatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbostatus.SelectedIndexChanged
        txtget.Text = cbostatus.SelectedIndex
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Trim(cboType.Text) = "" Then
            MsgBox("กรุณาเลือก ประเภทการดำเนินการ", MsgBoxStyle.Information)
            cboType.Focus()
            Exit Sub
        End If
        'If Trim(cboNStatus.Text) = "" Then
        '    MsgBox("กรุณาเลือก สถานะที่โอนรายการ (ขั้นตอนถัดไป)", MsgBoxStyle.Information)
        '    cboNStatus.Focus()
        '    Exit Sub
        'End If

        Dim AppDate As String = "__/__/____"
        Dim sPayDate As String = ""
        Dim ToDate As String = ""
        Dim NxDate As String = ""
        Dim HoldMon As Integer = 0
        Dim xDate As String = ""
        Dim NxStatus As String = ""
        Dim xUser As String = ""

        If (txtconNo.Text) = "" Then Exit Sub

        If Trim(cboLoan.Text) = "" Then
            MsgBox("Please fill in New User ", MsgBoxStyle.Information)
            cboLoan.Focus()
            cboLoan.SelectionStart = 0
            Exit Sub
        End If
        xUser = cboLoan.SelectedValue

        If rdoGetStatus.Checked Then
            'เก็บค่าสถานะปัจจุบัน  → FlagGetStatus = 'Y' แถวอื่นของสัญญาเดียวกัน → FlagGetStatus = 'N'
            Dim r As Integer = dgvshow.CurrentRow.Index

            Dim conID As String = Trim(txtconNo.Text)
            Dim status As String = Trim(dgvshow.Rows(r).Cells(2).Value.ToString())
            Dim court As String = Trim(dgvshow.Rows(r).Cells(10).Value.ToString())

            Dim cSql As String = "

                UPDATE pLegalControl
                SET FlagGetStatus =
                    CASE 
                        WHEN Status = '" & status & "' AND Court = '" & court & "' THEN 'Y'
                        ELSE 'N'
                    END
                WHERE ConID = '" & conID & "'
            "

            cErrMsg = modCommon.GetExecuteNonQuery(cSql)

        End If

        'If Trim(xUser) = "" Then
        '    xUser = "AM01"
        'End If

        AppDate = GetDateNowTH()
        sPayDate = Mid(AppDate, 7, 4) & Mid(AppDate, 4, 2) & Mid(AppDate, 1, 2)
        sPayDate = SaveDateDBEng(AppDate)
        If Mid(sPayDate, 1, 4) > 2500 Then
            ToDate = Val(Mid(sPayDate, 1, 4)) - 543 & "-" & Mid(sPayDate, 5, 2) & "-" & Mid(sPayDate, 7, 2)
        Else
            ToDate = Val(Mid(sPayDate, 1, 4)) & "-" & Mid(sPayDate, 5, 2) & "-" & Mid(sPayDate, 7, 2)
        End If



        xDate = DateAdd("m", HoldMon, ToDate)
        xDate = SaveDateDB(xDate)
        NxDate = Val(Mid(xDate, 1, 4)) + 543 & Mid(xDate, 5, 2) & Mid(xDate, 7, 2)

        cSql = "select * from  pLegalControl  where  ConID ='" & txtconNo.Text & "' and Status = '" & cboNStatus.SelectedValue & "' "
        cSql &= " and Court = '" & cboType.SelectedValue & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,CreateUser,CreateDate,CurrentRespon,Assignment,Remarks)"
            cSql &= "  values ("
            cSql &= "'" & Trim(txtconNo.Text) & "',"
            cSql &= "'" & Trim(cboNStatus.SelectedValue) & "',"
            cSql &= "'" & Trim(cboType.SelectedValue) & "',"
            cSql &= "'" & GenidControl(Trim(txtconNo.Text)) & "',"
            cSql &= "'" & Trim(sPayDate) & "',"
            cSql &= "'" & Trim(cboOStatus.SelectedValue) & "',"
            cSql &= "'" & Trim(cboNStatus.SelectedValue) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(GetSaveDate()) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(cboLoan.SelectedValue) & "',"
            cSql &= "'" & Trim(TextRemark.Text) & "'"
            cSql &= ")"
        Else
            cSql = " update pLegalControl set"
            cSql &= " Status = '" & cboNStatus.SelectedValue & "',"
            cSql &= "StatusDate = '" & Trim(sPayDate) & "',"
            'cSql &= " ConSeq='" & GenidControl(Trim(txtconNo.Text)) & "',"
            cSql &= "PrevStatus = '" & Trim(cboOStatus.SelectedValue) & "',"
            cSql &= "NextStatus = '" & Trim(cboNStatus.SelectedValue) & "', "
            cSql &= "Remarks = '" & Trim(TextRemark.Text) & "' ,"
            cSql &= "UpdateUser = '" & Trim(cUserID) & "',"
            cSql &= "UpdateDate = '" & Trim(GetSaveDate) & "', "
            cSql &= "CurrentRespon = '" & Trim(cUserID) & "',"
            cSql &= "Assignment = '" & Trim(cboLoan.SelectedValue) & "' "
            cSql &= " WHERE ConID='" & Trim(txtconNo.Text) & "' and Status = '" & cboNStatus.SelectedValue & "'  and Court= '" & Trim(cboType.SelectedValue) & "'"
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        dt1.Dispose()


        cSql = "select * from  pLegalContract  where  ConID ='" & txtconNo.Text & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cSql = " update pLegalContract set"
            cSql &= " SubStatus = '" & Trim(cboNStatus.SelectedValue) & "',"
            cSql &= " Court = '" & Trim(cboType.SelectedValue) & "'"
            cSql &= " WHERE ConID ='" & txtconNo.Text & "'" 'and AppID = '" & AppId & "'"
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)


        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            If LblMenu.Text = "รับเรื่องมาดำเนินคดี" Then
                Dim frm As New FrmCheck
                OpenChildForms(frm)
                Close()
            End If
            btncancel_Click(Nothing, Nothing)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If

    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        InitSubScreen()
        PanelDetail.Visible = False
        RefreshListView()
    End Sub

    Private Sub InitSubScreen()
        cboLoan.Text = ""
        cboNStatus.SelectedIndex = 0
        TxtOUser.Text = ""
        cboOStatus.SelectedIndex = 0
        txtconNo.Text = ""
    End Sub

    Private Sub FindContract()
        cSql = " SELECT isnull(e.ConID,'') as ConID,isnull(Custname,'') + ' ' + isnull(CustLastname,'') as Custname " _
            & " , LicenceNo, a.PPurchase, a.PPayPeriod, a.PPayTotal, a.PRate,isnull(e.ConStatus,'') as ConStatus," _
            & " isnull(e.SubStatus,'') as SubStatus,isnull(e.AppvUser,'') as AppvUser,e.AppvDate,PeriodAmount" _
            & " FROM pAppContract AS e LEFT OUTER JOIN pApplication AS a  ON a.AppID = e.AppID" _
            & " LEFT OUTER JOIN vCust0 ON a.AppID = vCust0.AppID" _
            & " where ConID  = '" & Trim(txtconNo.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtconNo.Text = dt1.Rows(0).Item("ConID")
            cboOStatus.SelectedValue = IIf(IsDBNull(Trim(dt1.Rows(0).Item("SubStatus"))), "", Trim(dt1.Rows(0).Item("SubStatus")))
            'TxtOUser.Text = IIf(IsDBNull(dt1.Rows(0).Item("AssignUser")), "", dt1.Rows(0).Item("AssignUser"))
        End If
        cSql = "select * from mLegalStep where LgFlowID ='" & Trim(constatus) & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            cboOStatus.SelectedValue = IIf(IsDBNull(dt2.Rows(0).Item("LgFlowID")), "", dt2.Rows(0).Item("LgFlowID"))
        End If
        dt2.Dispose()

        dt1.Dispose()
    End Sub
    Private Sub getthestory()
        For i As Integer = 0 To dgvshow.Rows.Count - 1
            If dgvshow.Rows(i).Cells(0).Value.ToString.Equals(txtConID.Text) Then
                InitSubScreen()
                rdoGetStatus.Checked = False
                txtconNo.Text = dgvshow.Rows(i).Cells(0).Value
                cboOStatus.SelectedValue = dgvshow.Rows(i).Cells(2).Value
                constatus = dgvshow.Rows(i).Cells(2).Value
                condate = chkDBNull(dgvshow.Rows(i).Cells(4).Value)
                AppId = "" 'dgvshow.Rows(e.RowIndex).Cells(0).Value
                cboLoan.SelectedValue = Trim(cUserID)
                cSql = "select max(Court) as c from pLegalControl where ConID  = '" & Trim(txtconNo.Text) & "'"
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cboType.SelectedValue = IIf(IsDBNull(dt2.Rows(0).Item("c")), 0, dt2.Rows(0).Item("c"))
                End If
                dt2.Dispose()

                If cboOStatus.SelectedValue = "N" Then
                    cboType.SelectedValue = "10"
                    cboNStatus.SelectedValue = "1"
                End If

                cSql = "select  UserID,UserName"
                cSql &= " from mUser where UserID='" & cUserID & "'"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    TxtOUser.Text = dt1.Rows(0).Item("UserName")
                End If
                dt1.Dispose()
                'FindContract()

                cSql = "select c.ConID, t.LgTypeName, s.LgFlowName FROM pLegalControl AS c INNER JOIN mLegalType AS t ON c.Court = t.LgTypeID"
                cSql &= " INNER JOIN mLegalStep AS s ON c.Status = s.LgFlowID"
                cSql &= " where  ConID ='" & txtconNo.Text & "' and FlagGetStatus = 'Y' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    lblShowStatus.Text = dt2.Rows(0).Item(1) & " " & dt2.Rows(0).Item(2)
                End If
                dt2.Dispose()

                PanelDetail.Visible = True
            End If
        Next
    End Sub
    Private Sub dgvshow_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellDoubleClick
        InitSubScreen()
        rdoGetStatus.Checked = False
        txtconNo.Text = dgvshow.Rows(e.RowIndex).Cells(0).Value
        cboOStatus.SelectedValue = dgvshow.Rows(e.RowIndex).Cells(2).Value
        constatus = dgvshow.Rows(e.RowIndex).Cells(2).Value
        condate = chkDBNull(dgvshow.Rows(e.RowIndex).Cells(4).Value)
        AppId = "" 'dgvshow.Rows(e.RowIndex).Cells(0).Value
        cboLoan.SelectedValue = Trim(cUserID)
        cSql = "select max(Court) as c from pLegalControl where ConID  = '" & Trim(txtconNo.Text) & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            cboType.SelectedValue = IIf(IsDBNull(dt2.Rows(0).Item("c")), 0, dt2.Rows(0).Item("c"))
        End If
        dt2.Dispose()

        If cboOStatus.SelectedValue = "N" Then
            cboType.SelectedValue = "10"
            cboNStatus.SelectedValue = "1"
        End If

        cSql = "select  UserID,UserName"
        cSql &= " from mUser where UserID='" & cUserID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TxtOUser.Text = dt1.Rows(0).Item("UserName")
        End If
        dt1.Dispose()
        'FindContract()

        cSql = "select c.ConID, t.LgTypeName, s.LgFlowName FROM pLegalControl AS c INNER JOIN mLegalType AS t ON c.Court = t.LgTypeID"
        cSql &= " INNER JOIN mLegalStep AS s ON c.Status = s.LgFlowID"
        cSql &= " where  ConID ='" & txtconNo.Text & "' and FlagGetStatus = 'Y' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            lblShowStatus.Text = dt2.Rows(0).Item(1) & " " & dt2.Rows(0).Item(2)
        End If
        dt2.Dispose()

        PanelDetail.Visible = True
    End Sub

    Private Sub btnStatus_Click(sender As Object, e As EventArgs) Handles btnStatus.Click

        PanelQuery.Visible = True
        FindLegal()
        If Trim(txtConID.Text) = "" Then
            conid = "AllExcel"
        End If
    End Sub

    Private Sub FindLegal()

        cSql = "SELECT l.ConID ,case l.court when '0' then 'ออกหนังสือเตือน' when '1' then 'ออกหนังสือเตือน' "
        cSql &= " when '2' then 'ออกหนังสือเตือน' when '3' then 'ออกหนังสือเตือน' when '4' then 'อนุมัติส่งฟ้อง' when '5' then 'โอนลูกหนี้กฏหมาย' else t.LgTypeName  end LgTypeName"
        cSql &= ", CONVERT(VARCHAR(10), DATEADD(yyyy,+543,l.StatusDate), 103) as tranDate,Remarks"
        cSql &= ", st.LgFlowName as FlowName"
        cSql &= ", case l.NextStatus when 'L0' then 'ส่งคืนสินเชื่อ' when 'L1' then 'ออกจดหมายเตือน 1'"
        cSql &= " when 'L2' then 'ออกจดหมายเตือน 2' when 'L3' then 'ออกจดหมายเตือน 3'"
        cSql &= " when 'L4' then 'ออกจดหมายเตือน 4' when 'L5' then 'ออกจดหมายเตือน 5' when 'L6' then 'ออกจดหมายเตือน 6'"
        cSql &= " when 'D' then 'แจ้งแก้ไขหนี้' when 'C' then 'บอกเลิกสัญญา' "
        cSql &= "  when 'F' then 'ขออนุมัติส่งฟ้อง' when 'L' then 'ขออนุมัติส่งฟ้องขับไล่'  when 'A' then 'อนุมัติส่งฟ้อง' else s.LgFlowName  end  FlowNames"
        cSql &= ", us.UserName as responsibleName , u.UserName AS CurrentNames ,l.Court,l.NextStatus"
        cSql &= " FROM  pLegalControl AS l LEFT OUTER JOIN mUser AS u ON l.CreateUser = u.UserID "
        cSql &= " LEFT OUTER JOIN mUser AS us ON l.Assignment = us.UserID "
        cSql &= " LEFT OUTER JOIN mLegalStep AS s ON l.NextStatus = s.LgFlowID "
        cSql &= " LEFT OUTER JOIN mLegalStep AS st ON l.PrevStatus = st.LgFlowID "
        cSql &= " LEFT OUTER JOIN mLegalType AS t ON l.Court = t.LgTypeID"
        If txtConID.Text <> "" Then
            cSql &= " WHERE l.ConID ='" & txtConID.Text & "' "
        End If
        If cbostatus.Text <> "" Then
            If cSql.Contains("WHERE") Then
                cSql &= " AND l.Status='" & cbostatus.SelectedValue & "' "
            Else
                cSql &= " WHERE l.Status='" & cbostatus.SelectedValue & "' "
            End If
        End If
        cSql &= " Order by l.CreateDate desc" 'ABS(l.Court) Asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvQuery.DataSource = dt1
        modifyQuery()
        LBName.Text = "LEGAL PROCESS    "
        dt1.Dispose()

    End Sub

    Private Sub modifyQuery()
        dgvQuery.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvQuery.Columns(0).HeaderText = "สัญญาเลขที่"
        dgvQuery.Columns(0).Width = 100
        dgvQuery.Columns(0).Frozen = True
        dgvQuery.Columns(1).HeaderText = "ประเภท"
        dgvQuery.Columns(1).Width = 120
        dgvQuery.Columns(1).Frozen = True
        dgvQuery.Columns(2).HeaderText = "วันที่ทำรายการ"
        dgvQuery.Columns(2).Width = 120
        dgvQuery.Columns(2).Frozen = True
        dgvQuery.Columns(3).HeaderText = "วันที่นัด/วันที่ฟ้อง"
        dgvQuery.Columns(3).Width = 135
        dgvQuery.Columns(4).HeaderText = "สถานะเดิม"
        dgvQuery.Columns(4).Width = 250
        dgvQuery.Columns(5).HeaderText = "สถานะการดำเนินการ"
        dgvQuery.Columns(5).Width = 250
        dgvQuery.Columns(6).HeaderText = "ผู้รับมอบงาน"
        dgvQuery.Columns(6).Width = 120
        dgvQuery.Columns(7).HeaderText = "ผู้รับผิดชอบปัจจุบัน"
        dgvQuery.Columns(7).Width = 140
        dgvQuery.Columns(8).Visible = False
        dgvQuery.Columns(9).Visible = False
    End Sub

    Private Sub btnQuery_Click(sender As Object, e As EventArgs) Handles btnQuery.Click
        PanelQuery.Visible = False
    End Sub

    Private Sub btnDetail_Click(sender As Object, e As EventArgs) Handles btnDetail.Click
        PanelDetail.Visible = True
        PanelQuery.Visible = False
    End Sub
    Private MouseIsDown As Boolean = False
    Private MouseIsDownLoc As Point = Nothing
    Private Sub PanelHead_MouseDown(sender As Object, e As MouseEventArgs) Handles PanelHead.MouseDown

    End Sub

    Private Sub PanelHead_MouseMove(sender As Object, e As MouseEventArgs) Handles PanelHead.MouseMove
        'If e.Button = MouseButtons.Left Then
        '    If MouseIsDown = False Then
        '        MouseIsDown = True
        '        MouseIsDownLoc = New Point(e.X, e.Y)
        '    End If

        '    Me.Location = New Point(Me.Location.X + e.X - MouseIsDownLoc.X, Me.Location.Y + e.Y - MouseIsDownLoc.Y)
        'End If
    End Sub

    Private Sub PanelHead_MouseUp(sender As Object, e As MouseEventArgs) Handles PanelHead.MouseUp
        'MouseIsDown = False
    End Sub

    Private Sub dgvshow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellClick
        If e.RowIndex = -1 Then Exit Sub
        txtConID.Text = dgvshow.Rows(e.RowIndex).Cells(0).Value
        conid = txtConID.Text
    End Sub

    Private Sub dgvQuery_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvQuery.CellDoubleClick
        If e.RowIndex = -1 Then Exit Sub
        '6','7','32','31','33','34','21'
        FlagEdit = "Edit"

        If (Trim(dgvQuery.Rows(e.RowIndex).Cells(8).Value) = "10" And
            Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "6" Or
            Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "7" Or
            Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "32") Then
            Exit Sub
        ElseIf (Trim(dgvQuery.Rows(e.RowIndex).Cells(8).Value) = "20" And Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "31" Or
           Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "33" Or
           Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "34") Then
            Exit Sub
        ElseIf (Trim(dgvQuery.Rows(e.RowIndex).Cells(8).Value) = "10" And Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "5") Or
            (Trim(dgvQuery.Rows(e.RowIndex).Cells(8).Value) = "20" And Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "5") Or
            (Trim(dgvQuery.Rows(e.RowIndex).Cells(8).Value) = "30" And Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "5") Or
            (Trim(dgvQuery.Rows(e.RowIndex).Cells(8).Value) = "40" And Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "5") Or
            (Trim(dgvQuery.Rows(e.RowIndex).Cells(8).Value) = "50" And Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) = "12") Then

            Exit Sub

        End If

        Dim sd As String = ""
        Dim sc As String = ""
        sc = Trim(dgvQuery.Rows(e.RowIndex).Cells(8).Value)

        cSql = "Select * from  pLegalControl  where  ConID ='" & dgvQuery.Rows(e.RowIndex).Cells(0).Value & "' and NextStatus ='" & Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value) & "' "
        If sc <> "" Then
            cSql += " AND Court='" & sc & "' "
        End If

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If dt1.Rows(0).Item("Court") = "10" And Trim(dt1.Rows(0).Item("Status")) = "2" Or
                dt1.Rows(0).Item("Court") = "20" And Trim(dt1.Rows(0).Item("Status")) = "2" Or
                dt1.Rows(0).Item("Court") = "30" And Trim(dt1.Rows(0).Item("Status")) = "2" Or
                dt1.Rows(0).Item("Court") = "40" And Trim(dt1.Rows(0).Item("Status")) = "2" Or
                dt1.Rows(0).Item("Court") = "50" And Trim(dt1.Rows(0).Item("Status")) = "2" Or
                dt1.Rows(0).Item("Court") = "60" And Trim(dt1.Rows(0).Item("Status")) = "2" Or
                dt1.Rows(0).Item("Court") <> "" And Trim(dt1.Rows(0).Item("Status")) = "2" Then
                ''สืบพยาน
                Dim frm As New FrmEvidence
                frm.TxtConid.Text = dgvQuery.Rows(e.RowIndex).Cells(0).Value
                frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.statusType = dt1.Rows(0).Item("Court")
                frm.AppID = dgvQuery.Rows(e.RowIndex).Cells(3).Value
                frm.FindId = "ShowControl"
                'frm.LblMenu.Text = MenuName
                OpenChildForms(frm)
                PanelQuery.Visible = False
            ElseIf dt1.Rows(0).Item("Court") = "10" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") = "20" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") = "30" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") = "40" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") = "50" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") = "60" And Trim(dt1.Rows(0).Item("Status")) = "19" Then
                ''สืบทรัพย์
                Dim frm As New FrmCompounding
                frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.statusType = dt1.Rows(0).Item("Court")
                frm.TxtConid.Text = dgvQuery.Rows(e.RowIndex).Cells(0).Value
                frm.FindId = "ShowControl"
                OpenChildForms(frm)
                PanelQuery.Visible = False
            ElseIf dt1.Rows(0).Item("Court") = "10" And Trim(dt1.Rows(0).Item("Status")) = "22" Or
               dt1.Rows(0).Item("Court") = "20" And Trim(dt1.Rows(0).Item("Status")) = "22" Or
               dt1.Rows(0).Item("Court") = "30" And Trim(dt1.Rows(0).Item("Status")) = "22" Or
               dt1.Rows(0).Item("Court") = "40" And Trim(dt1.Rows(0).Item("Status")) = "22" Or
               dt1.Rows(0).Item("Court") = "50" And Trim(dt1.Rows(0).Item("Status")) = "22" Or
               dt1.Rows(0).Item("Court") = "60" And Trim(dt1.Rows(0).Item("Status")) = "22" Or
               dt1.Rows(0).Item("Court") <> "" And Trim(dt1.Rows(0).Item("Status")) = "22" Then
                ''ศาลนัดไต่สวนคำร้อง (ศาลรับคำร้อง)
                Dim frm As New FrmInquisitorial
                frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.statusType = dt1.Rows(0).Item("Court")
                frm.TxtConid.Text = dgvQuery.Rows(e.RowIndex).Cells(0).Value
                frm.FindId = "ShowControl"
                OpenChildForms(frm)
                PanelQuery.Visible = False
                '19
            ElseIf dt1.Rows(0).Item("Court") = "10" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") = "20" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") = "30" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") = "40" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") = "50" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") = "60" And Trim(dt1.Rows(0).Item("Status")) = "19" Or
                   dt1.Rows(0).Item("Court") <> "" And Trim(dt1.Rows(0).Item("Status")) = "19" Then
                ''ศาลนัดไต่สวนคำร้อง (ศาลรับคำร้อง)
                Dim frm As New FrmCompounding
                frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(3).Value)
                frm.statusType = dt1.Rows(0).Item("Court")
                frm.TxtConid.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(0).Value)
                frm.FindId = "ShowControl"
                OpenChildForms(frm)
                PanelQuery.Visible = False

            ElseIf dt1.Rows(0).Item("Court") = "10" And Trim(dt1.Rows(0).Item("Status")) = "9" Or
                   dt1.Rows(0).Item("Court") = "20" And Trim(dt1.Rows(0).Item("Status")) = "9" Or
                   dt1.Rows(0).Item("Court") = "30" And Trim(dt1.Rows(0).Item("Status")) = "9" Or
                   dt1.Rows(0).Item("Court") = "40" And Trim(dt1.Rows(0).Item("Status")) = "9" Or
                   dt1.Rows(0).Item("Court") = "50" And Trim(dt1.Rows(0).Item("Status")) = "9" Or
                   dt1.Rows(0).Item("Court") = "60" And Trim(dt1.Rows(0).Item("Status")) = "9" Or
                   dt1.Rows(0).Item("Court") <> "" And Trim(dt1.Rows(0).Item("Status")) = "9" Or
                   dt1.Rows(0).Item("Court") = "10" And Trim(dt1.Rows(0).Item("Status")) = "35" Or
                   dt1.Rows(0).Item("Court") = "20" And Trim(dt1.Rows(0).Item("Status")) = "35" Or
                   dt1.Rows(0).Item("Court") = "30" And Trim(dt1.Rows(0).Item("Status")) = "35" Or
                   dt1.Rows(0).Item("Court") = "40" And Trim(dt1.Rows(0).Item("Status")) = "35" Or
                   dt1.Rows(0).Item("Court") = "50" And Trim(dt1.Rows(0).Item("Status")) = "35" Or
                   dt1.Rows(0).Item("Court") = "60" And Trim(dt1.Rows(0).Item("Status")) = "35" Or
                   dt1.Rows(0).Item("Court") <> "" And Trim(dt1.Rows(0).Item("Status")) = "35" Then
                Dim CustID As String = ""

                cSql = "select * from  pLegalContract  where  ConID ='" & txtConID.Text & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    CustID = chkDBNull(dt2.Rows(0).Item("ConCIFNo"))
                End If

                Dim frm As New FrmCloseAccount
                frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.statusType = dt1.Rows(0).Item("Court")
                frm.TxtConid.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(0).Value)
                frm.CustID = Trim(CustID)
                frm.FindId = "ShowControl"
                OpenChildForms(frm)

                PanelQuery.Visible = False

            ElseIf dt1.Rows(0).Item("Court") = "60" And dt1.Rows(0).Item("Status") = "22" Then
                Dim frm As New FrmInquisitorial
                frm.TxtConid.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(0).Value)
                frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.statusType = "60"
                frm.FindId = "ShowControl"
                OpenChildForms(frm)
                PanelQuery.Visible = False

            ElseIf dt1.Rows(0).Item("Court") = "10" And Trim(dt1.Rows(0).Item("Status")) = "37" Or
                       dt1.Rows(0).Item("Court") = "20" And Trim(dt1.Rows(0).Item("Status")) = "37" Or
                       dt1.Rows(0).Item("Court") = "30" And Trim(dt1.Rows(0).Item("Status")) = "37" Or
                       dt1.Rows(0).Item("Court") = "40" And Trim(dt1.Rows(0).Item("Status")) = "37" Or
                       dt1.Rows(0).Item("Court") = "50" And Trim(dt1.Rows(0).Item("Status")) = "37" Or
                       dt1.Rows(0).Item("Court") = "60" And Trim(dt1.Rows(0).Item("Status")) = "37" Or
                       dt1.Rows(0).Item("Court") <> "" And Trim(dt1.Rows(0).Item("Status")) = "37" Then
                ''ขายหนี้
                Dim frm As New FrmSellDebt
                frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.statusType = dt1.Rows(0).Item("Court")
                frm.TxtConid.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(0).Value)
                frm.AppID = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.FindId = "ShowControl"
                OpenChildForms(frm)

                PanelQuery.Visible = False


            ElseIf dt1.Rows(0).Item("Court") = "10" Then
                Dim frm As New FrmLegalTranL1
                frm.TxtConid.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(0).Value)
                frm.TxtConid.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(0).Value)
                frm.TxtStep.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.statusType = Trim(dt1.Rows(0).Item("Court"))
                frm.AppID = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.FindId = "ShowControl"

                OpenChildForms(frm)
                PanelQuery.Visible = False
            ElseIf dt1.Rows(0).Item("Court") = "20" Or dt1.Rows(0).Item("Court") = "30" Then
                Dim frm As New FrmLegalTranL23
                If dt1.Rows(0).Item("Court") = "20" Then
                    frm.LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์"
                    frm.TxtConid.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(0).Value)
                    'frm.txtLCourt.Text = dgvQuery.Rows(e.RowIndex).Cells(1).Value
                    frm.TxtStep.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                    frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                    frm.statusType = dt1.Rows(0).Item("Court")
                    frm.AppID = dgvQuery.Rows(e.RowIndex).Cells(3).Value
                    frm.FindId = "ShowControl"
                    'frm.LblMenu.Text = MenuName
                    OpenChildForms(frm)
                    PanelQuery.Visible = False
                Else
                    frm.LblMenu.Text = "ข้อมูลดำเนินคดีศาลฎีกา"
                    frm.TxtConid.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(0).Value)
                    'frm.txtLCourt.Text = dgvQuery.Rows(e.RowIndex).Cells(1).Value
                    frm.TxtStep.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                    frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                    frm.statusType = dt1.Rows(0).Item("Court")
                    frm.AppID = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                    frm.FindId = "ShowControl"
                    'frm.LblMenu.Text = MenuName
                    OpenChildForms(frm)
                    PanelQuery.Visible = False
                End If

            ElseIf dt1.Rows(0).Item("Court") = "50" Then
                Dim CustID As String = ""
                cSql = "select * from  pLegalContract  where  ConID ='" & txtConID.Text & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    CustID = chkDBNull(dt2.Rows(0).Item("ConCIFNo"))
                End If

                Dim frm As New FrmLegalTranHold
                frm.TxtConid.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(0).Value)
                frm.TxtStep.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.statusType = "50"
                frm.TxtType.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.CustID = Trim(CustID)
                frm.FindId = "ShowControl"
                OpenChildForms(frm)
                PanelQuery.Visible = False
            ElseIf dt1.Rows(0).Item("Court") = "60" Then
                Dim frm As New FrmLegalTranOther
                frm.LblMenu.Text = "ข้อมูลฟ้องล้มละลาย"
                frm.TxtConid.Text = Trim(dgvQuery.Rows(e.RowIndex).Cells(0).Value)
                frm.statusN = Trim(dgvQuery.Rows(e.RowIndex).Cells(9).Value)
                frm.FindId = "ShowControl"
                frm.statusType = "60"
                OpenChildForms(frm)
                PanelQuery.Visible = False
            End If
        Else

        End If

        txtConID.Text = ""
    End Sub

    Private Sub cboType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged
        If cboType.SelectedIndex <> 0 Then

            showNStatus()
            'If cboType.SelectedValue = 10 Then
            '    cboNStatus.SelectedValue = "1"
            'Else
            '    showNStatus()
            'End If
        End If
    End Sub

    Public Sub saveFileLetter()
        Dim newid As String = GENFileid()
        Dim sql As String = ""
        Dim location As Integer = InStr(txtConID.Text, "/")
        If location <> 0 Then
            conid = txtConID.Text.Replace("/", "")
        ElseIf Trim(txtConID.Text) <> "" Then
            conid = txtConID.Text
        ElseIf Trim(txtConID.Text) = "" Then
            conid = "AllExcel"
        End If
        sql = "select *from pLegalFile where filenames='" & Trim(GetfileName) & "' AND fileConId ='" & Trim(txtConID.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(sql)
        If dt1.Rows.Count = 0 Then
            sql = "INSERT INTO pLegalFile (fileId,fileCon,fileConId,FileCourt,fileDate,fileStatus,filenames,Remark,fileFlag)"
            sql &= "VALUES ('" & newid & "',"
            sql &= "'" & Trim(conid) & "',"
            sql &= "'" & Trim(txtConID.Text) & "',"
            sql &= "'" & Trim("") & "',"
            sql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            sql &= "'" & Trim("") & "',"
            sql &= "'" & Trim(GetfileName) & "',"
            sql &= "'',"
            sql &= "'" & Trim("E") & "'"
            sql &= ")"
        Else
            sql = "UPDATE pLegalFile SET"
            sql &= " fileCon='" & Trim(conid) & "',"
            sql &= " FileCourt='" & Trim("") & "',"
            sql &= " fileDate='" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            sql &= " fileStatus='" & Trim("") & "',"
            sql &= " filenames='" & Trim(GetfileName) & "',"
            sql &= " Remark='',"
            sql &= " fileFlag='" & Trim("E") & "'"
            sql &= " WHERE filenames='" & Trim(GetfileName) & "' AND fileConId ='" & Trim(txtConID.Text) & "'"
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(sql)

    End Sub
    Private Sub btnExpExcel_Click(sender As Object, e As EventArgs) Handles btnExpExcel.Click
        Dim location As Integer = InStr(txtConID.Text, "/")
        Dim DocName As String = ""
        Dim PathFileEx As String = ""
        Dim ExcelText As String = ""
        If location <> 0 Then
            DocName = "Execlการดำเนินคดีสัญญา " & txtConID.Text.Replace("/", "") & ".csv"
        ElseIf Trim(txtConID.Text) <> "" Then
            DocName = "Execlการดำเนินคดีสัญญา " & txtConID.Text & ".csv"
        ElseIf Trim(txtConID.Text) = "" Then
            conid = "AllExcel"
            DocName = "รวม Execl การดำเนินคดีตามเลขที่สัญญา.csv"
        End If
        If Trim(txtConID.Text) <> "" Then
            cSql = "SELECT * FROM  pLegalControl "
            If txtConID.Text <> "" Then
                cSql &= " WHERE ConID ='" & txtConID.Text & "' "
            End If
            If cbostatus.Text <> "" Then
                If cSql.Contains("WHERE") Then
                    cSql &= " AND Status='" & cbostatus.SelectedValue & "' "
                Else
                    cSql &= " WHERE Status='" & cbostatus.SelectedValue & "' "
                End If
            End If
            cSql &= " Order by conid,ConSeq"

            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                MsgBox("ไม่พบข้อมูลให้ export ", MsgBoxStyle.Information)
                Exit Sub
            End If
            dt1.Dispose()
        End If


        GetfileName = DocName
        saveFileLetter()

        Dim exp As System.IO.StreamWriter

        If Trim(txtConID.Text) <> "" Then
            PathFileEx = Docp & "/" & conid & "/" & DocName
            If Directory.Exists(Docp & "/" & conid) = False Then 'เช็คว่ามีโฟลเดอร์ไหม
                Directory.CreateDirectory(Docp & "/" & conid)
            End If

            If System.IO.File.Exists(Docp & "/" & conid & "/" & DocName) = True Then
                'เช็คว่าไฟล์เปิดอยู่หรือไหม
                Dim filepath As String
                filepath = Docp & "/" & conid & "\" & DocName
                If FileInUse(filepath) = True Then
                    MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                    Process.Start(IO.Path.Combine(Docp & "/" & conid & "/", DocName))
                    Exit Sub
                End If
                'พบไฟล์ใน Path ที่ระบุ ให้ลบออก
                If System.IO.File.Exists(filepath) Then
                    System.IO.File.Delete(filepath)
                End If
                exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))

            Else
                ' ไม่พบไฟล์ให้สร้างไฟล์
                exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))

            End If
        Else 'ไม่ได้เลือกเลขที่สัญญา

            PathFileEx = Docp & "/" & conid & "/" & DocName
            If Directory.Exists(Docp & "/" & conid) = False Then 'เช็คว่ามีโฟลเดอร์ไหม
                Directory.CreateDirectory(Docp & "/" & conid)
            End If

            If System.IO.File.Exists(Docp & "/" & conid & "/" & DocName) = True Then

                'เช็คว่าไฟล์เปิดอยู่หรือไหม
                Dim filepath As String
                filepath = Docp & "/" & conid & "\" & DocName
                If FileInUse(filepath) = True Then
                    MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                    Process.Start(IO.Path.Combine(Docp & "/" & conid & "/", DocName))
                End If
                'พบไฟล์ใน Path ที่ระบุ
                If System.IO.File.Exists(filepath) Then
                    System.IO.File.Delete(filepath)
                End If
                exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))

            Else
                ' ไม่พบไฟล์ให้สร้างไฟล์
                exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))
            End If

        End If

        Me.Cursor = Cursors.WaitCursor
        Try
            '------------------witeline---------------------
            ExcelText = "สัญญาเลขที่,ประเภท,วันที่ทำรายการ,วันที่นัด/วันที่ฟ้อง,สถานะเดิม,สถานะการดำเนินการ,ผู้รับมอบงาน,ผู้รับผิดชอบปัจจุบัน"
            exp.WriteLine(ExcelText)
            cSql = "SELECT l.ConID ,case l.court when '0' then 'ออกหนังสือเตือน' when '1' then 'ออกหนังสือเตือน' "
            cSql &= " when '2' then 'ออกหนังสือเตือน' when '3' then 'ออกหนังสือเตือน' when '4' then 'อนุมัติส่งฟ้อง' when '5' then 'โอนลูกหนี้กฏหมาย' else t.LgTypeName  end LgTypeName"
            cSql &= ", CONVERT(VARCHAR(10), DATEADD(yyyy,+543,l.StatusDate), 103) as tranDate,Remarks"
            cSql &= ", st.LgFlowName as FlowName"
            cSql &= ", case l.NextStatus when 'L0' then 'ส่งคืนสินเชื่อ' when 'L1' then 'ออกจดหมายเตือน' when 'L2' then 'แจ้งแก้ไขหนี้' "
            cSql &= " when 'L3' then 'บอกเลิกสัญญา' when 'A' then 'อนุมัติส่งฟ้อง' else s.LgFlowName  end  FlowNames"
            cSql &= ", us.UserName as responsibleName , u.UserName AS CurrentNames"
            cSql &= " FROM  pLegalControl AS l LEFT OUTER JOIN mUser AS u ON l.CreateUser = u.UserID "
            cSql &= " LEFT OUTER JOIN mUser AS us ON l.Assignment = us.UserID "
            cSql &= " LEFT OUTER JOIN mLegalStep AS s ON l.NextStatus = s.LgFlowID "
            cSql &= " LEFT OUTER JOIN mLegalStep AS st ON l.PrevStatus = st.LgFlowID "
            cSql &= " LEFT OUTER JOIN mLegalType AS t ON l.Court = t.LgTypeID"
            If txtConID.Text <> "" Then
                cSql &= " WHERE l.ConID ='" & txtConID.Text & "' "
            End If
            If cbostatus.Text <> "" Then
                If cSql.Contains("WHERE") Then
                    cSql &= " AND l.Status='" & cbostatus.SelectedValue & "' "
                Else
                    cSql &= " WHERE l.Status='" & cbostatus.SelectedValue & "' "
                End If
            End If
            cSql &= " Order by conid,ConSeq"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dt1.Rows.Count - 1
                ExcelText = ""
                For j = 0 To 7
                    ExcelText = ExcelText & "," & dt1.Rows(i).Item(j)
                Next
                ExcelText = Mid(ExcelText, 2)
                exp.WriteLine(ExcelText)
            Next
            dt1.Dispose()
            exp.Flush() : exp.Close()
            Process.Start(PathFileEx)

        Catch ex As Exception
            exp.Flush() : exp.Close()
            MsgBox("Error Export Excel", MsgBoxStyle.Information)
            Me.Cursor = Cursors.Default
            Exit Sub
        End Try
        Me.Cursor = Cursors.Default
        MsgBox("Export Excel เรียบร้อย", MsgBoxStyle.Information)

    End Sub

    Private Sub cboOStatus_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboOStatus.SelectedValueChanged
        If cboOStatus.SelectedIndex <> 0 And cboOStatus.SelectedIndex <> -1 Then
            If cboOStatus.SelectedValue = "N" Then
                cboType.SelectedValue = "10"
                cboNStatus.SelectedValue = "1"
            End If
        End If
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        'Dim frm As New frmFindData
        'frm.GroupID = "Find CIFAllConID"
        'If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
        '    txtConID.Text = frm.ConID
        'End If
        Dim frm As New FrmFindLegal
        frm.GroupID = "Find CIFAllConID"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtConID.Text = frm.ConID
        End If
    End Sub

    Private Sub rdoGetStatus_CheckedChanged(sender As Object, e As EventArgs) Handles rdoGetStatus.CheckedChanged
        If rdoGetStatus.Checked = True Then
            ''เก็บค่าสถานะปัจจุบัน  
            'Dim r As Integer = dgvshow.CurrentRow.Index
            'txtConID.Text = dgvshow.Rows(r).Cells(0).Value
            'cSql = " update pLegalControl set"
            'cSql &= " FlagGetStatus = 'Y' "
            'cSql &= " WHERE ConID='" & Trim(txtconNo.Text) & "' and Status = '" & dgvshow.Rows(r).Cells(2).Value & "' 
            '          and Court= '" & Trim(dgvshow.Rows(r).Cells(10).Value) & "'"
            'cErrMsg = modCommon.GetExecuteNonQuery(cSql)

            'cSql = " update pLegalControl set"
            'cSql &= " FlagGetStatus = 'N' "
            'cSql &= " WHERE ConID='" & Trim(txtconNo.Text) & "'
            '          and (not  Status = '" & dgvshow.Rows(r).Cells(2).Value & "' or not Court= '" & Trim(dgvshow.Rows(r).Cells(10).Value) & "')"
            'cErrMsg = modCommon.GetExecuteNonQuery(cSql)

            '    btnBackState.Enabled = True
            'Else
            '    btnBackState.Enabled = False
        End If
    End Sub

    Private Sub btnBackState_Click(sender As Object, e As EventArgs) Handles btnBackState.Click
        cSql = "select * from  pLegalControl  where  ConID ='" & txtconNo.Text & "' and FlagGetStatus = 'Y' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            cboType.SelectedValue = dt2.Rows(0).Item("Court")
            cboNStatus.SelectedValue = dt2.Rows(0).Item("Status")
            rdoGetStatus.Checked = True
        Else
            rdoGetStatus.Checked = False
        End If
        dt2.Dispose()
    End Sub

    Private Sub btnresetstatus_Click(sender As Object, e As EventArgs) Handles btnresetstatus.Click
        'คืนค่าสถานะปัจจุบัน  
        Dim r As Integer = dgvshow.CurrentRow.Index
        txtConID.Text = dgvshow.Rows(r).Cells(0).Value
        cSql = " update pLegalControl set"
        cSql &= " FlagGetStatus = 'N' "
        cSql &= " WHERE ConID='" & Trim(txtconNo.Text) & "' "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        lblShowStatus.Text = ""
    End Sub

End Class