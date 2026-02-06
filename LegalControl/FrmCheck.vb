Imports LegalControl
Imports System.Data.OleDb
Imports System.Xml
Imports System.IO
Imports System.Text
Public Class FrmCheck

    Public frmCollect As Integer = 0
    Public frmV As Integer = 0
    Public frmM As Integer = 0
    Public tc As TabControl
    Public ts As Integer
    Public Coll As Integer
    Public V As Integer
    Public M As Integer
    Public test_word As String
    Public statusId As String = ""
    Dim NoteRef As String = ""
    Dim StatusStep As String = ""
    Dim GetfileName As String
    Dim Docp As String = cPathDoc & "\Legal\Documents"
    Dim fTH As New Font(pfTH.Families(0), 14, FontStyle.Bold)
    Dim fAn As New Font(pfTH.Families(0), 16, FontStyle.Bold)
    Dim dtG As New DataTable
    'Anantason Condensed, 9.75pt, style=Bold
    Dim _ConId As String

    ''ConStatus ='L' ศาลชั้นต้น,อุทธรณ์,ศาลฎีกา อุทรณ P พิพากษา F บังคับคดี O ล้มละลาย
    Public Property ConId() As String
        Get
            Return _ConId
        End Get
        Set(ByVal value As String)
            _ConId = value
        End Set
    End Property

    Private Sub FrmCheck_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.Dock = DockStyle.Fill

        modCommon.FormStatus = "NEW"

        LoadFont()
        InitializeForm()

        'FlowLayoutPanel1.FlowDirection = FlowDirection.TopDown
        'FlowLayoutPanel1.WrapContents = False
        'FlowLayoutPanel1.AutoScroll = True


    End Sub
    Private Sub InitializeForm()
        modCommon.FormStatus = "NEW"
        lblTranStatus.Text = "NEW"
        showFlow()
        showStatus()
        showSteps()
        'RefreshListView()
        RefreshListViewAllCase()
        cboType.SelectedIndex = 0
        cboStep.SelectedIndex = 9
        DatePickerYear(dtpDate)
        lblInfor.Text = "        การดำเนินคดีทางกฎหมาย"
        lblInfor.ForeColor = Color.SaddleBrown
    End Sub
    Private Sub showSteps()
        'cSql = "select  LgFlowID,LgFlowID + ' : ' + LgFlowName AS Name"
        'cSql &= " from mLegalStep Order By CONVERT(INT,(replace(LgFlowID,'N',0))) "
        'dt2 = modCommon.GetExecuteDataTable1(cSql)
        'Dim row As DataRow = dt2.NewRow()
        'row(0) = ""
        'row(1) = ""
        'dt2.Rows.InsertAt(row, 0)
        'cboSteps.DataSource = dt2
        'cboSteps.ValueMember = "LgFlowID"
        'cboSteps.DisplayMember = "Name"

        Dim dt3 As New DataTable
        Dim dt4 As New DataTable
        If cboTypeLegal.SelectedIndex > 0 Then
            cSql = "  SELECT f.LgFlowID,s.LgFlowName FROM mLegalFlow f 
                         inner join mLegalStep s on  f.LgFlowID= s.LgFlowID
                         where LgTypeID ='" & Trim(cboTypeLegal.SelectedValue) & "'  
                         ORDER BY s.LgFlowName COLLATE Thai_CI_AS "
        Else
            cSql = "select  LgFlowID,LgFlowID + ' : ' + LgFlowName AS LgFlowName"
            cSql &= " from mLegalStep Order By CONVERT(INT,(replace(LgFlowID,'N',0))) "
        End If
        dt3 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt3.NewRow()
        row(0) = ""
        row(1) = ""
        dt3.Rows.InsertAt(row, 0)
        cboSteps.DataSource = dt3
        cboSteps.ValueMember = "LgFlowID"
        cboSteps.DisplayMember = "LgFlowName"
        cboSteps.SelectedIndex = 0

    End Sub
    'Private Sub SetLabelFont(ByVal ctrl As Control)
    '    ' ถ้าคอนโทรลเป็น Label
    '    If TypeOf ctrl Is Label Then
    '        ctrl.Font = fTH
    '    End If

    '    ' ถ้าคอนโทรลเป็น Container (Panel, GroupBox, TabPage ฯลฯ) ให้ค้นหาคอนโทรลภายใน
    '    If ctrl.HasChildren Then
    '        For Each childCtrl As Control In ctrl.Controls
    '            SetLabelFont(childCtrl) ' เรียกฟังก์ชัน Recursive สำหรับคอนโทรลใน Container
    '        Next
    '    End If
    'End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next

        ForceDataGridViewFont(Me.dgvshow, New Font(pfTH.Families(0), 12, FontStyle.Bold))
        ForceDataGridViewFont(Me.dgvLegalProcess, New Font(pfTH.Families(0), 12, FontStyle.Bold))


        Me.LblMenu.Font = fAn
        Me.dgvshow.DefaultCellStyle.Font = fTH
        Me.dgvshow.ColumnHeadersHeight = 26
        Me.dgvshow.ColumnHeadersDefaultCellStyle.Font = fTH
        Me.dgvshow.RowsDefaultCellStyle.Font = fTH
        Me.dgvshow.RowHeadersDefaultCellStyle.Font = fTH
        Me.dgvshow.RowTemplate.Height = 20
        Me.dgvLegalProcess.DefaultCellStyle.Font = fTH
        Me.dgvLegalProcess.ColumnHeadersHeight = 26
        Me.dgvLegalProcess.ColumnHeadersDefaultCellStyle.Font = fTH
        Me.dgvLegalProcess.RowsDefaultCellStyle.Font = fTH
        Me.dgvLegalProcess.RowHeadersDefaultCellStyle.Font = fTH
        Me.dgvLegalProcess.RowTemplate.Height = 22

        Me.PanelSchTop.Font = fTH
        Me.btnReset.Font = fTH
        Me.btnDetail.Font = fTH
        Me.btnsearch.Font = fTH
        Me.btnclose.Font = fTH
        Me.lblList.Font = New Font(pfTH.Families(0), 16, FontStyle.Bold)
        Me.lblTranStatus.Font = New Font(pfTH.Families(0), 16, FontStyle.Bold)
        Me.lblSechCondt.Font = fTH
        Me.lblInfor.Font = fTH
        Me.lbllegalCase.Font = fTH
        Me.TxtNote.Font = fTH
        Me.btnOpen.Font = fTH
        Me.btnUploadfile.Font = fTH
        Me.btnNew.Font = fTH
        Me.btnsavedetail.Font = fTH
        Me.btnclose.Font = fTH





    End Sub

    Private Sub showFlow()
        cSql = "select  LgTypeID,LgTypeName"
        cSql &= " from mLegalType order by abs(LgTypeID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = "----เลือก------"
        dt1.Rows.InsertAt(row, 0)
        cboType.DataSource = dt1
        cboType.ValueMember = "LgTypeID"
        cboType.DisplayMember = "LgTypeName"
        'cboType.SelectedIndex = 0
        'dt1.Dispose()

        cSql = "select  LgTypeID,LgTypeName"
        cSql &= " from mLegalType order by abs(LgTypeID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row2 As DataRow = dt1.NewRow()
        row2(0) = ""
        row2(1) = ""
        dt1.Rows.InsertAt(row2, 0)
        cboTypeLegal.DataSource = dt1
        cboTypeLegal.ValueMember = "LgTypeID"
        cboTypeLegal.DisplayMember = "LgTypeName"
        'cboTypeLegal.SelectedIndex = 0
        'dt1.Dispose()
    End Sub


    Private Sub showStatus()
        cSql = ""
        cSql = "  SELECT f.LgFlowID,s.LgFlowName FROM mLegalFlow f 
                         inner join mLegalStep s on  f.LgFlowID= s.LgFlowID "
        If cboType.SelectedIndex > 0 Then
            cSql &= "  where LgTypeID ='" & Trim(cboType.SelectedValue) & "'  "
        End If
        cSql &= "  Order by LgTypeID,LgFlowSeq "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt2.NewRow()
        row(0) = ""
        row(1) = ""
        dt2.Rows.InsertAt(row, 0)
        cboStep.DataSource = dt2
        cboStep.ValueMember = "LgFlowID"
        cboStep.DisplayMember = "LgFlowName"
        cboStep.SelectedIndex = 0
    End Sub
    Private Sub RefreshList()
        cSql = " SELECT ConID,AppID,convert(varchar(20),dateadd(year,+543,convert(varchar(20),AppDate)),103) as AppDate"
        cSql &= " ,ConStatus,substatus,ReferConID"
        cSql &= " FROM pAppContract where ConStatus in ('L','P','F','O')  order by ConStatus, Substatus, ConID  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvshow.DataSource = dt1
        dt1.Dispose()
        modify()
        CalculateNet()
    End Sub
    Sub modify()
        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).Visible = False
        dgvshow.Columns(1).HeaderText = "ขั้นตอน"
        dgvshow.Columns(1).Width = 300
        dgvshow.Columns(2).HeaderText = "รหัสผลของขั้นตอน"
        dgvshow.Columns(2).Width = 150
        dgvshow.Columns(3).HeaderText = "คำอธิบาย"
        dgvshow.Columns(3).Width = 300
    End Sub
    Sub modifyList()
        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).HeaderText = "สัญญาเลขที่"
        dgvshow.Columns(0).Width = 110
        dgvshow.Columns(0).Frozen = True
        dgvshow.Columns(1).HeaderText = "ชื่อลูกหนี้"
        dgvshow.Columns(1).Width = 250
        dgvshow.Columns(1).Frozen = True
        dgvshow.Columns(2).HeaderText = "ศาล"
        dgvshow.Columns(2).Width = 100
        dgvshow.Columns(3).HeaderText = "สถานะ"
        dgvshow.Columns(3).Width = 100
        dgvshow.Columns(3).Visible = False
        dgvshow.Columns(4).HeaderText = "สถานะ"
        dgvshow.Columns(4).Width = 250
        dgvshow.Columns(5).HeaderText = "วันที่ดำเนินคดี"
        dgvshow.Columns(5).Width = 120
        dgvshow.Columns(6).HeaderText = "วันที่ยื่นโนติส"
        dgvshow.Columns(6).Width = 120
        dgvshow.Columns(7).HeaderText = "วันที่ยื่นฟ้อง"
        dgvshow.Columns(7).Width = 120
        dgvshow.Columns(8).HeaderText = "ทุนทรัพย์ที่ยืนฟ้อง"
        dgvshow.Columns(8).Width = 140
        dgvshow.Columns(9).HeaderText = "ผู้ดำเนินการ"
        dgvshow.Columns(9).Width = 150
        dgvshow.Columns(10).Visible = False
        dgvshow.Columns(11).Visible = False
        '12
        dgvshow.Columns(12).HeaderText = "สถานะเลขที่สัญญา"
        dgvshow.Columns(12).Width = 140
    End Sub
    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        clearSearch()
        lblInfor.Text = "        การดำเนินคดีทางกฎหมาย"
        lblInfor.ForeColor = Color.SaddleBrown
        'If txtConID.Text = "" And cboType.Text = "" And cboStep.Text = "" Then
        '    MsgBox("กรุณากรอกเลขที่สัญญา หรือเลือกประเภทการดำเนินการ เลือกขั้นตอนดำเนินการ", MsgBoxStyle.Information)
        '    Exit Sub
        'ElseIf txtConID.Text = "" Then
        '    MsgBox("กรุณากรอกเลขที่สัญญา", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        If txtConID.Text <> "" Or cboStep.Text <> "" Or cboType.Text <> "" Then
            'RefreshListView()
            RefreshListViewAllCase()
        Else
            If txtConID.Text = "" Then
                If cboStep.Text <> "" Or cboType.Text <> "" Then
                    'RefreshListView()
                    RefreshListViewAllCase()
                Else
                    MsgBox("ไม่มีข้อมูลที่ค้นหา", MsgBoxStyle.Information)
                End If
            Else
                'RefreshListView()
                RefreshListViewAllCase()
            End If

        End If

        CalculateNet()
    End Sub

    Private Sub RefreshListView()

        If txtConID.Text = "" And cboStep.Text = "" And cboType.Text = "" Or cboType.Text = "รับเรื่องมาดำเนินคดี" Then
            Refreshsearch()
        Else
            cSql = " SELECT  a.ConID, ISNULL(c.Cust_Name, '') + ' ' + ISNULL(c.Cust_LastName, '') AS Custname,t.LgTypeName,a.SubStatus, s.LgFlowName"
            cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,a.ConDate), 103) as LgStatusDate"
            cSql &= " , CONVERT(VARCHAR(10), DATEADD(yyyy,+543,l.NotisDate), 103) as NotisDate "
            cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,d.RequestPetitionDate), 103) as RequestPetitionDate"
            cSql &= " ,d.Capital"
            cSql &= " ,isnull(r.UserName,u.UserName) as Cuser,Court,c.Cust_Code"
            cSql &= " ,case a.Approves when 'A' then 'ดำเนินการอยู่' when 'T' then 'ปิดบัญชี' when 'E' then 'ปิดคดี' end Approve"
            cSql &= " FROM pLegalContract AS a LEFT OUTER JOIN pLegalDetail AS d ON a.ConID = d.ConID "
            cSql &= " LEFT OUTER JOIN  mLegalStep AS s ON a.SubStatus = s.LgFlowID "
            cSql &= " LEFT OUTER JOIN  View_Customer AS c ON a.ConCIFNo = c.Cust_Code"
            cSql &= " LEFT OUTER JOIN  pCollectionletters  AS l ON a.ConID = l.ConId "
            cSql &= " LEFT OUTER JOIN mLegalType AS t ON a.Court = t.LgTypeID"
            cSql &= " LEFT OUTER JOIN mUser AS r ON a.UpdateUser = r.UserID "
            cSql &= " LEFT OUTER JOIN mUser AS u ON a.CreateUser = u.UserID"
            cSql &= " Where a.ConStatus in ('L','P','F','O') and a.SubStatus not in ('F','N','L','E','T') "
            If txtConID.Text <> "" Then
                cSql &= " and a.ConID LIKE '%" & txtConID.Text & "%' "
            End If
            'cSql &= " And (a.SubStatus not in ('6','7','32') and a.Court not in ('10')) And (a.SubStatus not in ('21','31','33','34') and a.Court not in ('20')) "
            'cSql &= " And (a.SubStatus not in ('12') and a.Court not in ('50')) And (a.SubStatus not in ('5') and a.Court not in ('10','20','40'))"
            If cboType.SelectedIndex <> 0 Then
                'cSql += " and a.Court ='" & cboType.SelectedValue & "' "
                If cboType.SelectedValue = "10" Then
                    cSql += " and (a.SubStatus not in ('6','7','32','21','31','33','34','5','12') AND a.Court ='" & cboType.SelectedValue & "') "
                ElseIf cboType.SelectedValue = "20" Then
                    cSql += " and (a.SubStatus not in ('21','31','33','34','5','12') AND a.Court ='" & cboType.SelectedValue & "') "
                ElseIf cboType.SelectedValue = "30" Then
                    cSql += " and (a.SubStatus not in ('5','12') AND a.Court ='" & cboType.SelectedValue & "') "
                ElseIf cboType.SelectedValue = "40" Then
                    cSql += " and (a.SubStatus not in ('5','12') AND a.Court ='" & cboType.SelectedValue & "') "
                ElseIf cboType.SelectedValue = "50" Then
                    cSql += " and (a.SubStatus not in ('12') AND a.Court ='" & cboType.SelectedValue & "') "
                ElseIf cboType.SelectedValue = "60" Then
                    cSql += " and (a.SubStatus not in ('5') AND a.Court ='" & cboType.SelectedValue & "') "
                Else
                    cSql += "  AND a.Court ='" & cboType.SelectedValue & "'"
                End If
            End If
            If cboStep.SelectedIndex <> 0 Then
                cSql += " and (a.SubStatus ='" & cboStep.SelectedValue & "') "
            End If
            cSql &= " and not a.ConID='' or a.ConID is null order by a.UpdateDate desc  "
            'cSql &= " And a.ConStatus ='L' and a.SubStatus not in ('F','N','L','6','7','32','31','21','33','34','5','12') order by a.UpdateDate desc  "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            dgvshow.DataSource = dt1
            modifyList()

            If dt1.Rows.Count = 0 Then
                MsgBox("ไม่มีข้อมูลที่ค้นหา", MsgBoxStyle.Information)
            End If

        End If
        dt1.Dispose()
        CalculateNet()

    End Sub
    Private Sub txtConID_KeyDown(sender As Object, e As KeyEventArgs) Handles txtConID.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnsearch_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub cboStep_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            btnsearch_Click(Nothing, Nothing)
        End If
    End Sub
    Private Sub Refreshsearch()

        cSql = " SELECT  a.ConID, ISNULL(c.Cust_Name, '') + ' ' + ISNULL(c.Cust_LastName, '') AS Custname, t.LgTypeName, a.SubStatus, s.LgFlowName"
        cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,a.ConDate), 103) as LgStatusDate"
        cSql &= " , CONVERT(VARCHAR(10), DATEADD(yyyy,+543,l.NotisDate), 103) as NotisDate"
        cSql &= " , CONVERT(VARCHAR(10), DATEADD(yyyy,+543,d.RequestPetitionDate), 103) as RequestPetitionDate"
        cSql &= " , d.Capital"
        cSql &= " ,isnull(r.UserName,u.UserName) as cuser,Court,c.Cust_Code"
        cSql &= " ,case a.Approves when 'A' then 'ดำเนินการอยู่' when 'T' then 'ปิดบัญชี' when 'E' then 'ปิดคดี' end Approve"
        cSql &= " FROM pLegalContract AS a LEFT OUTER JOIN pLegalDetail AS d ON a.ConID = d.ConID "
        cSql &= " LEFT OUTER JOIN  mLegalStep AS s ON a.SubStatus = s.LgFlowID "
        cSql &= " LEFT OUTER JOIN  View_Customer AS c ON a.ConCIFNo = c.Cust_Code"
        cSql &= " LEFT OUTER JOIN  pCollectionletters  AS l ON a.ConID = l.ConId "
        cSql &= " LEFT OUTER JOIN mLegalType AS t ON a.Court = t.LgTypeID"
        cSql &= " LEFT OUTER JOIN mUser AS r ON a.UpdateUser = r.UserID "
        cSql &= " LEFT OUTER JOIN mUser AS u ON a.CreateUser = u.UserID"
        cSql &= " WHERE a.ConStatus in ('L','P','F','O') and a.SubStatus not in ('F','L','E','T') and (not  a.ConID='' or  a.ConID is null) and a.substatus in ('N') " ','5'
        'cSql &= " WHERE a.ConStatus ='L' and a.SubStatus not in ('F','N','L','6','7','32','31','33','34','21','12')" ','5'
        'cSql &= " And (a.SubStatus not in ('6','7','32') and a.Court not in ('10')) And (a.SubStatus not in ('21','31','33','34') and a.Court not in ('20')) "
        'cSql &= " And (a.SubStatus not in ('12') and a.Court not in ('50')) And (a.SubStatus not in ('5') and a.Court not in ('10','20','40'))"
        If txtConID.Text <> "" Then
            cSql &= " and a.ConID LIKE '%" & txtConID.Text & "%' "
        End If
        If cboType.SelectedIndex <> 0 Then
            'cSql += " and a.Court ='" & cboType.SelectedValue & "' "
            If cboType.SelectedValue = "10" Then
                cSql += " and (a.SubStatus not in ('6','7','32','21','31','33','34','5','12') AND a.Court ='" & cboType.SelectedValue & "') "
            ElseIf cboType.SelectedValue = "20" Then
                cSql += " and (a.SubStatus not in ('21','31','33','34','5','12') AND a.Court ='" & cboType.SelectedValue & "') "
            ElseIf cboType.SelectedValue = "30" Then
                cSql += " and (a.SubStatus not in ('5','12') AND a.Court ='" & cboType.SelectedValue & "') "
            ElseIf cboType.SelectedValue = "40" Then
                cSql += " and (a.SubStatus not in ('5','12') AND a.Court ='" & cboType.SelectedValue & "') "
            ElseIf cboType.SelectedValue = "50" Then
                cSql += " and (a.SubStatus not in ('12') AND a.Court ='" & cboType.SelectedValue & "') "
            ElseIf cboType.SelectedValue = "60" Then
                cSql += " and (a.SubStatus not in ('5') AND a.Court ='" & cboType.SelectedValue & "') "
            End If
        End If
        If cboStep.SelectedIndex <> 0 Then
            cSql += " and a.SubStatus ='" & cboStep.SelectedValue & "' "
        End If
        cSql &= "   order by a.UpdateDate desc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            'MsgBox("ไม่มีข้อมูลที่ค้นหา", MsgBoxStyle.Information)
        End If
        dgvshow.DataSource = dt1
        modifyList()
        dt1.Dispose()
        CalculateNet()

    End Sub

    Private Sub CalculateNet()
        Dim i As Integer = 0
        Dim tmpNetTotal As Double = 0
        For i = 0 To dgvshow.Rows.Count - 1
            tmpNetTotal += 1
        Next
        lbltotal.Text = tmpNetTotal
    End Sub

    Private Sub dgvshow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellClick
        If e.RowIndex = -1 Then Exit Sub
        modCommon.FormStatus = "EDIT"
        lblTranStatus.Text = "EDIT"
        txtContractNo.Text = dgvshow.Rows(e.RowIndex).Cells(0).Value


        If lblInfor.Text = "        ข้อมูลคดี/กระบวนการดำเนินคดี" Then
            cboType.SelectedIndex = 0
            ''ค้าหาหลัก
            cboTypeLegal.SelectedValue = Trim(dgvshow.Rows(e.RowIndex).Cells(9).Value)
            showSteps()
            cboSteps.SelectedValue = Trim(dgvshow.Rows(e.RowIndex).Cells(10).Value)

            FindHistory(txtConID.Text, Trim(dgvshow.Rows(e.RowIndex).Cells(10).Value), Trim(dgvshow.Rows(e.RowIndex).Cells(9).Value))
        End If

    End Sub
    Private Sub FindHistory(ConId As String, Status As String, Court As String)
        Dim check As Boolean = True
        cSql = "SELECT ConID, NoteRef, Court, Status, NoteDate, NoteText  " &
                "FROM  pLegalNote 
                    WHERE ConID='" & Trim(Me.ConId) & "' 
                    AND Status='" & Status & "' 
                    AND Court='" & Court & "' 
                    Order by Status, NoteDate "

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            'Status='" & Trim(StatusStep)
            If chkDBNull(dt1.Rows(0).Item("NoteDate")) <> "" Then
                dtpDate.Value = ConvertToGregorian(dt1.Rows(0).Item("NoteDate"))
            Else
                DatePickerYear(dtpDate)
            End If
            TxtNote.Text = chkDBNull(dt1.Rows(0).Item("NoteText"))
            NoteRef = chkDBNull(dt1.Rows(0).Item("NoteRef"))
            StatusStep = Trim(chkDBNull(dt1.Rows(0).Item("Status")))
            If chkDBNull(dt1.Rows(0).Item("Court")) <> "" Then
                cboTypeLegal.SelectedValue = Trim(dt1.Rows(0).Item("Court"))
                showSteps()
            End If
            If StatusStep <> "" Then
                cboSteps.SelectedValue = StatusStep
            End If

        Else
            TxtNote.Text = "" : NoteRef = ""
            dtpDate.Value = Date.Now
            DatePickerYear(dtpDate)
            'cboSteps.SelectedIndex = 0
            'cboTypeLegal.SelectedIndex = 0
        End If


    End Sub
    Private Sub FindHistoryShow(ConId As String, Status As String, Court As String)
        Dim check As Boolean = True
        cSql = "SELECT ConID, NoteRef, Court, Status, NoteDate, NoteText  " &
                "FROM  pLegalNote 
                    WHERE ConID='" & Trim(Me.ConId) & "' 
                    AND Status='" & Status & "' 
                    AND Court='" & Court & "' 
                    Order by Status, NoteDate "

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TxtNote.Text = chkDBNull(dt1.Rows(0).Item("NoteText"))
        End If

    End Sub
    Private Sub dgvshow_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellDoubleClick
        Exit Sub
        If e.RowIndex = -1 Then Exit Sub

        lblTranStatus.Text = "EDIT"
        modCommon.FormStatus = "EDIT"

        Dim row = dgvshow.Rows(e.RowIndex)
        Dim action As String = Trim(row.Cells(1).Value)

        ' ถ้าเป็นรายการที่ไม่ต้องแก้ไข 
        If action = "ออกหนังสือเตือน" Or action = "อนุมัติส่งฟ้อง" Or action = "เตรียมการส่งฟ้อง" Then Exit Sub

        Dim sc As String, NextStatus As String, CustID As String
        If lblInfor.Text = "        ข้อมูลคดี/กระบวนการดำเนินคดี" Then
            sc = Trim(row.Cells(9).Value)
            NextStatus = Trim(row.Cells(10).Value)
            CustID = Trim(row.Cells(11).Value)
        Else
            NextStatus = Trim(row.Cells(3).Value)
            sc = Trim(row.Cells(10).Value)
            CustID = Trim(row.Cells(11).Value)
        End If

        ' ดึงข้อมูลจากฐานข้อมูล
        Dim cSql As String = $"SELECT * FROM pLegalControl WHERE ConID='{Me.ConId}' AND NextStatus='{NextStatus}'"
        If sc <> "" Then cSql &= $" AND Court='{sc}'"

        Dim dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then Exit Sub

        Dim court = dt1.Rows(0).Item("Court").ToString()
        Dim status = Trim(dt1.Rows(0).Item("Status").ToString())

        ' ฟังก์ชันช่วยเปิดฟอร์ม
        Dim OpenForm = Sub(frm As Form)
                           OpenChildForms(frm)
                       End Sub

        ' จัดกลุ่มเงื่อนไขที่ซ้ำกัน
        If status = "2" Then
            Dim frm As New FrmEvidence With {.statusN = NextStatus, .statusType = court, .AppID = NextStatus}
            frm.TxtConid.Text = row.Cells(0).Value
            OpenForm(frm)
        ElseIf status = "19" Then
            Dim frm As New FrmCompounding With {.statusN = NextStatus, .statusType = court}
            frm.TxtConid.Text = row.Cells(0).Value
            OpenForm(frm)
        ElseIf status = "22" Or status = "46" Then
            Dim frm As New FrmInquisitorial With {.statusN = NextStatus, .statusType = court}
            frm.TxtConid.Text = row.Cells(0).Value
            OpenForm(frm)
        ElseIf status = "37" Then
            Dim frm As New FrmSellDebt With {.statusN = NextStatus, .statusType = court, .AppID = NextStatus}
            frm.TxtConid.Text = row.Cells(0).Value
            OpenForm(frm)
        ElseIf status = "9" Or status = "35" Then
            Dim frm As New FrmCloseAccount With {.statusN = NextStatus, .statusType = court, .CustID = CustID}
            frm.TxtConid.Text = row.Cells(0).Value
            OpenForm(frm)
        Else
            ' สำหรับคดีศาลตามเลข Court
            Select Case court
                Case "10"
                    Dim frm As New FrmLegalTranL1 With {.statusN = NextStatus, .statusType = court, .AppID = NextStatus}
                    frm.TxtConid.Text = row.Cells(0).Value
                    frm.TxtStep.Text = NextStatus
                    frm.LblMenu.Text = "ข้อมูลดำเนินคดีศาลชั้นต้น"
                    OpenForm(frm)
                Case "20"
                    Dim frm As New FrmLegalTranL23 With {.statusN = NextStatus, .statusType = court, .AppID = NextStatus}
                    frm.TxtConid.Text = row.Cells(0).Value
                    frm.TxtStep.Text = NextStatus
                    frm.LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์"
                    OpenForm(frm)
                Case "50"
                    Dim frm As New FrmLegalTranHold With {.statusN = NextStatus, .statusType = "50", .CustID = CustID}
                    frm.TxtConid.Text = row.Cells(0).Value
                    frm.TxtStep.Text = NextStatus
                    frm.TxtType.Text = NextStatus
                    OpenForm(frm)
                Case "60"
                    Dim frm As New FrmLegalTranOther With {.statusN = NextStatus, .statusType = "60"}
                    frm.TxtConid.Text = row.Cells(0).Value
                    frm.LblMenu.Text = "ข้อมูลฟ้องล้มละลาย"
                    OpenForm(frm)
            End Select
        End If

        txtConID.Text = ""
        btnclose_Click(Nothing, Nothing)
    End Sub

    Private Sub btnDetail_Click(sender As Object, e As EventArgs) Handles btnDetail.Click

        Dim StepID As String = ""
        Dim TypeID As String = ""

        ' ตัวอย่างการใช้ตัวแปร (ยังไม่ได้ลบออกเพราะอาจมีการ Debug)
        test_word = "ศาลอุทธรณ์"
        Dim location As Integer = InStr(cboSteps.Text, test_word)
        Dim location2 As Integer = InStr(cboSteps.Text, test_word)
        Dim location3 As Integer = InStrRev(cboSteps.Text, test_word)

        Dim name As String = "Suphachai Somphanit"
        Dim rtn As Long = Len("name")
        test_word = rtn

        ' --------------------------
        ' ตรวจสอบข้อมูลที่ต้องกรอก
        ' --------------------------
        If (txtContractNo.Text = "" And cboSteps.Text = "" And cboTypeLegal.Text = "") Or
       (cboTypeLegal.Text = "" And cboSteps.Text = "") Or
       (cboSteps.Text = "") Then

            If txtContractNo.Text = "" Then
                txtContractNo.Focus()
                MsgBox("กรุณากรอกข้อมูล เลขที่สัญญา", MsgBoxStyle.Information)

            ElseIf cboTypeLegal.Text = "" Then
                cboTypeLegal.Focus()
                MsgBox("กรุณาเลือกข้อมูล ประเภทการดำเนินการ", MsgBoxStyle.Information)

            ElseIf cboSteps.Text = "" Then
                cboSteps.Focus()
                MsgBox("กรุณาเลือกข้อมูล ขั้นตอนดำเนินการ", MsgBoxStyle.Information)

            End If

            Exit Sub

        ElseIf txtContractNo.Text = "" Then

            MsgBox("กรุณากรอกข้อมูล เลขที่สัญญา", MsgBoxStyle.Information)
            Exit Sub

        End If

        StepID = cboSteps.SelectedValue
        TypeID = cboTypeLegal.SelectedValue

        ' ---------------------------------------------------------
        ' กลุ่มการเลือกเปิดฟอร์มตามประเภทคดี (TypeID) และ Step
        ' ---------------------------------------------------------

        ' กลุ่มเปิด FrmEvidence
        If (TypeID = "10" Or TypeID = "20" Or TypeID = "30" Or TypeID = "40" Or TypeID = "50" Or TypeID = "60") And
       Trim(cboSteps.SelectedValue) = "2" Then

            Dim frm As New FrmEvidence
            frm.statusN = cboSteps.SelectedValue
            frm.statusType = TypeID
            frm.TxtConid.Text = txtContractNo.Text
            OpenChildForms(frm)

            ' กลุ่มเปิด FrmInquisitorial
        ElseIf (TypeID = "10" Or TypeID = "20" Or TypeID = "30" Or TypeID = "40" Or TypeID = "50" Or TypeID <> "") And
           (Trim(cboSteps.SelectedValue) = "22" Or Trim(cboSteps.SelectedValue) = "45") Then

            Dim frm As New FrmInquisitorial
            frm.statusN = cboSteps.SelectedValue
            frm.statusType = TypeID
            frm.TxtConid.Text = txtContractNo.Text
            OpenChildForms(frm)

            ' เปิดฟอร์มปรับโครงสร้างหนี้
        ElseIf (TypeID = "10" Or TypeID = "20" Or TypeID = "30" Or TypeID = "40" Or TypeID = "50" Or TypeID = "60") And
            Trim(cboSteps.SelectedValue) = "19" Then

            Dim frm As New FrmCompounding
            frm.statusN = cboSteps.SelectedValue
            frm.statusType = TypeID
            frm.TxtConid.Text = txtContractNo.Text
            OpenChildForms(frm)

            ' เปิดปิดบัญชี 9
        ElseIf (TypeID <> "") And Trim(cboSteps.SelectedValue) = "9" Then

            Dim frm As New FrmCloseAccount
            frm.statusN = cboSteps.SelectedValue
            frm.statusType = TypeID
            frm.TxtConid.Text = txtContractNo.Text
            OpenChildForms(frm)

            ' เปิดปิดบัญชี 35
        ElseIf (TypeID <> "") And Trim(cboSteps.SelectedValue) = "35" Then

            Dim frm As New FrmCloseAccount
            frm.statusN = cboSteps.SelectedValue
            frm.statusType = TypeID
            frm.TxtConid.Text = txtContractNo.Text
            OpenChildForms(frm)

            ' ขายหนี้
        ElseIf (TypeID <> "") And Trim(cboSteps.SelectedValue) = "37" Then

            Dim frm As New FrmSellDebt
            frm.TxtConid.Text = txtContractNo.Text
            frm.statusN = Trim(cboSteps.SelectedValue)
            frm.statusType = TypeID
            OpenChildForms(frm)

            ' -------- ศาลชั้นต้น --------
        ElseIf TypeID = "10" Then

            Dim frm As New FrmLegalTranL1
            frm.TxtStep.Text = StepID
            frm.TxtType.Text = TypeID
            frm.statusN = cboSteps.SelectedValue
            frm.statusType = TypeID
            frm.TxtConid.Text = txtContractNo.Text
            OpenChildForms(frm)

            ' -------- ศาลอุทธรณ์ / ศาลฎีกา --------
        ElseIf TypeID = "20" Or TypeID = "30" Then

            Dim frm As New FrmLegalTranL23
            frm.TxtStep.Text = StepID
            frm.TxtType.Text = TypeID

            If TypeID = "20" Then
                frm.LblMenu.Text = "ข้อมูลดำเนินคดีศาลอุทธรณ์"
            Else
                frm.LblMenu.Text = "ข้อมูลดำเนินคดีศาลฎีกา"
            End If

            frm.statusN = cboSteps.SelectedValue
            frm.statusType = TypeID
            frm.TxtConid.Text = txtContractNo.Text
            OpenChildForms(frm)

            ' -------- บังคับคดี --------
        ElseIf TypeID = "50" Then

            Dim frm As New FrmLegalTranHold
            frm.TxtStep.Text = StepID
            frm.TxtType.Text = TypeID
            frm.LblMenu.Text = "ข้อมูลการบังคับคดี"
            frm.TxtConid.Text = txtContractNo.Text
            frm.statusN = cboSteps.SelectedValue
            OpenChildForms(frm)

            ' -------- คดีล้มละลาย / TDR --------
        ElseIf TypeID = "60" Or TypeID = "LK" Then

            Dim frm As New FrmLegalTranOther
            frm.TxtConid.Text = txtContractNo.Text
            frm.statusN = cboSteps.SelectedValue

            If TypeID = "60" Then
                frm.LblMenu.Text = "ข้อมูลฟ้องล้มละลาย"
            Else
                frm.LblMenu.Text = "ข้อมูลการทำ TDR"
            End If

            OpenChildForms(frm)

        Else
            Dim frm As New Frm1
            OpenChildForms(frm)
        End If

    End Sub


    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtConID.Text = ""
        lblInfor.Text = "        การดำเนินคดีทางกฎหมาย"
        cboType.SelectedIndex = 0
        cboStep.SelectedIndex = 0
        clearSearch()
        ClearDataGridView(dgvshow)
        'RefreshListView()
        RefreshListViewAllCase()
        StatusStep = ""
        TxtNote.Text = "" : NoteRef = ""
        txtContractNo.Text = ""
        txtUndecidedCaseNo.Text = ""
        txtDecidedCase.Text = ""
        txtBranchNo.Text = ""
        txtBchCaseRedNo.Text = ""
        cboTypeLegal.SelectedIndex = 0
        showSteps()
        cboSteps.SelectedIndex = 0
    End Sub
    Private Sub ClearDataGridView(dgv As DataGridView)
        ' ล้างแถวทั้งหมด
        dgv.DataSource = Nothing
        dgv.Rows.Clear()

        ' ล้างคอลัมน์ถ้าต้องการ (Optional)
        dgv.Columns.Clear()

        ' ล้างการเลือกทั้งหมด
        dgv.ClearSelection()
    End Sub
    Private Sub cboType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged
        If cboType.SelectedIndex <> 0 Then
            showStatus()
        End If
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Dim frm As New FrmFindLegal
        frm.GroupID = "Find CIFAllConID"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtConID.Text = frm.ConID
            Me.ConId = frm.ConID
        End If
    End Sub

    '''===========================================
    'Private Sub LoadImages()
    '    FlowLayoutPanel1.Controls.Clear()
    '    FlowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight
    '    FlowLayoutPanel1.WrapContents = True
    '    FlowLayoutPanel1.AutoScroll = True

    '    For i As Integer = 1 To 6
    '        Dim pic As New PictureBox()
    '        pic.Width = 100
    '        pic.Height = 100
    '        pic.SizeMode = PictureBoxSizeMode.Zoom
    '        pic.BorderStyle = BorderStyle.FixedSingle
    '        'pic.Image = Image.FromFile("C:\Images\Image" & i & ".jpg")
    '        AddHandler pic.Click, AddressOf Picture_Click
    '        FlowLayoutPanel1.Controls.Add(pic)
    '    Next
    'End Sub

    'Private Sub Picture_Click(sender As Object, e As EventArgs)
    '    Dim pic As PictureBox = CType(sender, PictureBox)
    '    MessageBox.Show("คุณคลิกรูปภาพ")
    'End Sub

    'Private Sub LoadMenuButtons()
    '    FlowLayoutPanel1.Controls.Clear()
    '    Dim menuItems As String() = {"Home", "Member", "Sales", "Report"}

    '    For Each item As String In menuItems
    '        Dim btn As New Button()
    '        btn.Text = item
    '        btn.Width = 120
    '        btn.Height = 50
    '        AddHandler btn.Click, AddressOf MenuButton_Click
    '        FlowLayoutPanel1.Controls.Add(btn)
    '    Next
    'End Sub

    Private Sub MenuButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        MessageBox.Show("เปิดเมนู: " & btn.Text)
    End Sub


    ''=========================


    Private Sub btnnewother_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        modCommon.FormStatus = "NEW"
        lblTranStatus.Text = "NEW"
        TxtNote.Text = ""
        'InitializeForm()
        'NoteRef = ""
        'TxtNote.Text = "" : NoteRef = ""
        'txtContractNo.Text = ""
        'txtUndecidedCaseNo.Text = ""
        'txtDecidedCase.Text = ""
        'txtBranchNo.Text = ""
        'cboTypeLegal.SelectedIndex = 0
        'showSteps()
        'cboSteps.SelectedIndex = 0
    End Sub
    Private Sub clearSearch()
        modCommon.FormStatus = "NEW"
        lblTranStatus.Text = "NEW"
        TxtNote.Text = "" : NoteRef = ""
        txtContractNo.Text = ""
        txtUndecidedCaseNo.Text = ""
        txtDecidedCase.Text = ""
        txtBranchNo.Text = ""
        cboTypeLegal.SelectedIndex = 0
        cboSteps.SelectedIndex = 0
    End Sub
    Private Sub btnDelother_Click(sender As Object, e As EventArgs) Handles btnDel.Click

    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsavedetail.Click
        ' ตรวจสอบข้อมูลก่อนบันทึก
        If dtpDate.Checked = False Then
            MsgBox("กรุณากรอก วันที่", MsgBoxStyle.Information)
            dtpDate.Focus()
            Exit Sub
        End If

        If cboTypeLegal.SelectedIndex = 0 Then
            MsgBox("กรุณาเลือก ประเภทการดำเนินการ", MsgBoxStyle.Information)
            cboTypeLegal.Focus()
            Exit Sub
        End If

        If cboSteps.SelectedIndex = 0 Then
            MsgBox("กรุณาเลือก ขั้นตอนดำเนินการ", MsgBoxStyle.Information)
            cboSteps.Focus()
            Exit Sub
        End If

        'If TxtNote.Text.Trim() = "" Then
        '    MsgBox("กรุณากรอกรายละเอียด", MsgBoxStyle.Information)
        '    TxtNote.Focus()
        '    Exit Sub
        'End If

        ' กำหนดค่าที่จำเป็น
        Me.ConId = txtContractNo.Text.Trim()
        Dim DateSelect As String = GetDateEng(dtpDate.Value.ToString("yyyyMMdd", engDateFormat))
        Dim StatusStep As String = If(cboSteps.SelectedIndex > 0, cboSteps.SelectedValue, "")

        ' บันทึกข้อมูล note
        If modCommon.FormStatus = "EDIT" Then
            SaveEditNote(StatusStep, DateSelect)
        Else
            SaveNewNote(StatusStep, DateSelect)
        End If

        UpdateLegalContract()
        ' อัพเดทข้อมูล detail
        UpdateLegalDetail()

        ' บันทึก control อื่นๆ
        SaveLegalControl()

        MsgBox(If(String.IsNullOrEmpty(cErrMsg), "บันทึกข้อมูลเรียบร้อย", cErrMsg),
           If(String.IsNullOrEmpty(cErrMsg), MsgBoxStyle.Information, MsgBoxStyle.Critical))

        ' รีเซ็ต form

        RefreshListView()
        FindLegalProcess()
        modCommon.FormStatus = "EDIT"
        lblTranStatus.Text = "EDIT"
    End Sub

    '================ Helper Functions =================
    Private Sub SaveEditNote(StatusStep As String, DateSelect As String)
        Dim cSql As String
        Dim TmpSeq As Integer
        Dim TmpData As String = ""
        Dim dt1 As DataTable
        If NoteRef = "" Then
            cSql = "SELECT Max(NoteRef) as NoteRef FROM pLegalNote WHERE ConId='" & Me.ConId & "' " &
           "AND Substring(NoteRef,1,6)='" & Mid(DateSelect, 1, 6) & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            TmpData = If(dt1.Rows.Count > 0 AndAlso Not IsDBNull(dt1.Rows(0)("NoteRef")), dt1.Rows(0)("NoteRef"), "")
            TmpSeq = If(TmpData = "", 1, Val(Mid(TmpData, 7, 4)) + 1)
            NoteRef = Mid(DateSelect, 1, 6) & Format(TmpSeq, "000#")
        End If
        cSql = "SELECT * FROM pLegalNote WHERE ConID='" & Me.ConId & "' AND NoteRef='" & NoteRef & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)

        If dt1.Rows.Count > 0 Then
            ' Update existing note
            cSql = $"UPDATE pLegalNote SET Status='{StatusStep}', NoteDate='{DateSelect}', NoteText='{TxtNote.Text.Trim()}' " &
               $"WHERE ConID='{Me.ConId}' AND NoteRef='{NoteRef}'"
        Else
            ' Insert new note
            cSql = $"INSERT INTO pLegalNote (ConID, NoteRef, Status, NoteDate, NoteText, Court) " &
               $"VALUES ('{Me.ConId}','{NoteRef}','{StatusStep}','{DateSelect}','{TxtNote.Text.Trim()}','{cboTypeLegal.SelectedValue}')"
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Private Sub SaveNewNote(StatusStep As String, DateSelect As String)
        Dim TmpSeq As Integer
        Dim TmpData As String = ""
        Dim dt1 As DataTable

        cSql = "SELECT Max(NoteRef) as NoteRef FROM pLegalNote WHERE ConId='" & Me.ConId & "' " &
           "AND Substring(NoteRef,1,6)='" & Mid(DateSelect, 1, 6) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        TmpData = If(dt1.Rows.Count > 0 AndAlso Not IsDBNull(dt1.Rows(0)("NoteRef")), dt1.Rows(0)("NoteRef"), "")
        TmpSeq = If(TmpData = "", 1, Val(Mid(TmpData, 7, 4)) + 1)
        NoteRef = Mid(DateSelect, 1, 6) & Format(TmpSeq, "000#")

        cSql = $"INSERT INTO pLegalNote (ConID, Status, NoteDate, NoteText, NoteRef, Court) " &
           $"VALUES ('{Me.ConId}','{StatusStep}','{DateSelect}','{TxtNote.Text.Trim()}','{NoteRef}','{cboTypeLegal.SelectedValue}')"
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        UpdateLegalContract()
    End Sub

    Private Sub UpdateLegalContract()
        Dim cSql As String
        Dim dt1 As DataTable

        cSql = $"SELECT * FROM pLegalContract WHERE ConID='{Me.ConId}'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)

        If dt1.Rows.Count > 0 Then
            cSql = $"UPDATE pLegalContract SET " &
               $"SubStatus='{cboSteps.SelectedValue}', Court='{cboTypeLegal.SelectedValue}', " &
               $"UpdateUser='{cUserID}', UpdateDate='{GetSaveDate()}' " &
               $"WHERE ConID='{Me.ConId}'"
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        End If
    End Sub

    Private Sub UpdateLegalDetail()
        Dim conID As String = txtContractNo.Text.Trim()
        Dim undecidedCase As String = txtUndecidedCaseNo.Text.Trim()
        Dim decidedCase As String = txtDecidedCase.Text.Trim()
        Dim bchBlkNo As String = txtBranchNo.Text.Trim()
        Dim bchRedNo As String = txtBchCaseRedNo.Text.Trim()

        '1) เช็กว่ามีข้อมูลอยู่แล้วหรือไม่
        Dim cSqlCheck As String = $"SELECT COUNT(*) FROM pLegalDetail WHERE ConID='{conID}'"
        Dim dt As DataTable = modCommon.GetExecuteDataTable1(cSqlCheck)

        If dt.Rows.Count > 0 AndAlso Convert.ToInt32(dt.Rows(0)(0)) > 0 Then
            'มีอยู่ → UPDATE
            Dim cSqlUpdate As String = $"UPDATE pLegalDetail SET " &
                $"UndecidedCase='{undecidedCase}', " &
                $"DecidedCase='{decidedCase}', " &
                $"BchCaseBlkNo='{bchBlkNo}', " &
                $"BchCaseRedNo='{bchRedNo}' " &
                $"WHERE ConID='{conID}'"
            cErrMsg = modCommon.GetExecuteNonQuery(cSqlUpdate)
        Else
            'ไม่มี → INSERT
            Dim cSqlInsert As String = $"INSERT INTO pLegalDetail " &
                $"(ConID, UndecidedCase, DecidedCase, BchCaseBlkNo, BchCaseRedNo) VALUES " &
                $"('{conID}', '{undecidedCase}', '{decidedCase}', '{bchBlkNo}', '{bchRedNo}')"
            cErrMsg = modCommon.GetExecuteNonQuery(cSqlInsert)
        End If
        'Dim cSql As String
        'cSql = $"UPDATE pLegalDetail SET " &
        '   $"UndecidedCase='{txtUndecidedCaseNo.Text.Trim()}', " &
        '   $"DecidedCase='{txtDecidedCase.Text.Trim()}', " &
        '   $"BchCaseBlkNo='{txtBranchNo.Text.Trim()}', " &
        '   $"BchCaseRedNo='{txtBchCaseRedNo.Text.Trim()}' " &
        '   $"WHERE ConID='{txtContractNo.Text}'"
        'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        'เพิ่มอัพเดท UndecidedCase อื่นด้วย
    End Sub

    Private Sub RefreshListViewAllCase()
        cSql = " SELECT  a.ConID, ISNULL(c.Cust_Name, N'') + ' ' + ISNULL(c.Cust_LastName, N'') AS Custname, a.SubStatus, s.LgFlowName"
        cSql &= " , CONVERT(VARCHAR(10), DATEADD(yyyy,+543,d.LgStatusDate), 103) as LgStatusDate, 
                        CONVERT(VARCHAR(10), DATEADD(yyyy,+543,l.NotisDate), 103) as NotisDate, CONVERT(VARCHAR(10), DATEADD(yyyy,+543,d.RequestPetitionDate), 103) as RequestPetitionDate
                        , d.Capital, d.CreateUser"
        cSql &= " ,case a.Approves when 'A' then 'ดำเนินการอยู่' when 'T' then 'ปิดบัญชี' when 'E' then 'ปิดคดี' end Approve,a.Court"
        cSql &= " FROM pLegalContract AS a LEFT OUTER JOIN pLegalDetail AS d ON a.ConID = d.ConID "
        cSql &= " LEFT OUTER JOIN  mLegalStep AS s ON a.SubStatus = s.LgFlowID "
        cSql &= " LEFT OUTER JOIN  View_Customer AS c ON a.ConCIFNo = c.Cust_Code"
        cSql &= " LEFT OUTER JOIN  pCollectionletters  AS l ON a.ConID = l.ConId "
        cSql &= " where a.ConStatus='L' and a.SubStatus not in ('F') and not a.ConID ='' "
        If txtConID.Text <> "" Then
            cSql &= " and a.ConID LIKE '%" & txtConID.Text & "%' and not a.ConID ='' "
        End If
        If Trim(cboType.SelectedIndex) > 0 Then
            cSql &= " and a.Court = '" & cboType.SelectedValue & "' "
        End If

        If Trim(cboStatus.Text) <> "" Then
            cSql &= " and a.Substatus = '" & cboStatus.SelectedValue & "' "
        End If

        cSql &= " Order by a.UpdateDate DESC"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvLegalProcess.DataSource = dt1
        ForceDataGridViewFont(dgvLegalProcess, fTH)
        dt1.Dispose()
        modifyListAllCase()
        CaseCalculateNet()

    End Sub
    Sub modifyListAllCase()
        dgvLegalProcess.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvLegalProcess.Columns(0).HeaderText = "สัญญาเลขที่"
        dgvLegalProcess.Columns(0).Width = 110
        dgvLegalProcess.Columns(1).HeaderText = "ชื่อลูกหนี้"
        dgvLegalProcess.Columns(1).Width = 250
        dgvLegalProcess.Columns(2).HeaderText = "สถานะ"
        dgvLegalProcess.Columns(2).Width = 100
        dgvLegalProcess.Columns(2).Visible = False
        dgvLegalProcess.Columns(3).HeaderText = "สถานะ"
        dgvLegalProcess.Columns(3).Width = 250
        dgvLegalProcess.Columns(4).HeaderText = "วันที่ดำเนินคดี"
        dgvLegalProcess.Columns(4).Width = 120
        dgvLegalProcess.Columns(5).HeaderText = "วันที่ยื่นโนติส"
        dgvLegalProcess.Columns(5).Width = 120
        dgvLegalProcess.Columns(6).HeaderText = "วันที่ยื่นฟ้อง"
        dgvLegalProcess.Columns(6).Width = 120
        dgvLegalProcess.Columns(7).HeaderText = "ทุนทรัพย์ที่ยืนฟ้อง"
        dgvLegalProcess.Columns(7).Width = 140
        dgvLegalProcess.Columns(8).HeaderText = "ผู้ดำเนินการ"
        dgvLegalProcess.Columns(8).Width = 120
        dgvLegalProcess.Columns(9).HeaderText = "สถานะเลขที่สัญญา"
        dgvLegalProcess.Columns(9).Width = 140
        dgvLegalProcess.Columns(10).Visible = False
    End Sub
    Private Sub CaseCalculateNet()
        Dim i As Integer = 0
        Dim tmpNetTotal As Double = 0
        For i = 0 To dgvLegalProcess.Rows.Count - 1
            tmpNetTotal += 1
        Next
        lblSumLGCase.Text = tmpNetTotal
    End Sub
    Private Sub dgvLegalProcess_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLegalProcess.CellClick
        If e.RowIndex = -1 Then Exit Sub
        modCommon.FormStatus = "EDIT"
        lblTranStatus.Text = "EDIT"
        lblInfor.Text = "        ข้อมูลคดี/กระบวนการดำเนินคดี"
        lblInfor.ForeColor = Color.Navy 'Color.FromArgb(0, 0, 64)
        txtContractNo.Text = dgvLegalProcess.Rows(e.RowIndex).Cells(0).Value
        Me.ConId = txtContractNo.Text
        getCourtCaseNumber()
        FindLegalProcess()

    End Sub
    Private Sub getCourtCaseNumber()
        Dim dtq As New DataTable
        cSql = "SELECT  UndecidedCase,DecidedCase,BchCaseBlkNo,BchCaseRedNo,Court,SubStatus 
                    FROM 
                      pLegalContract a 
                      LEFT JOIN pLegalDetail b ON a.ConID = b.ConID
                    WHERE a.ConID ='" & Me.ConId & "' "
        dtq = modCommon.GetExecuteDataTable1(cSql)
        If dtq.Rows.Count > 0 Then
            txtUndecidedCaseNo.Text = chkDBNull(dtq.Rows(0).Item("UndecidedCase"))
            txtDecidedCase.Text = chkDBNull(dtq.Rows(0).Item("DecidedCase"))
            txtBranchNo.Text = chkDBNull(dtq.Rows(0).Item("BchCaseBlkNo"))
            txtBchCaseRedNo.Text = chkDBNull(dtq.Rows(0).Item("BchCaseRedNo"))
            cboTypeLegal.SelectedValue = Trim(chkDBNull(dtq.Rows(0).Item("Court")))
            showSteps()
            cboSteps.SelectedValue = Trim(chkDBNull(dtq.Rows(0).Item("SubStatus")))
            StatusStep = cboSteps.SelectedValue
            FindHistory(Me.ConId, cboSteps.SelectedValue, cboTypeLegal.SelectedValue)
        End If
        dtq.Dispose()
    End Sub
    Private Sub FindLegalProcess()

        cSql = "SELECT l.ConID, "
        cSql &= "CASE l.court "
        cSql &= "WHEN '0' THEN 'ออกหนังสือเตือน' WHEN '1' THEN 'ออกหนังสือเตือน' "
        cSql &= "WHEN '2' THEN 'ออกหนังสือเตือน' WHEN '3' THEN 'ออกหนังสือเตือน' "
        cSql &= "WHEN '4' THEN 'ออกหนังสือเตือน' "
        cSql &= "WHEN '5' THEN 'เตรียมการส่งฟ้อง' WHEN '6' THEN 'อนุมัติส่งฟ้อง' " 'โอนลูกหนี้กฏหมาย
        cSql &= "ELSE t.LgTypeName END AS LgTypeName, "

        cSql &= "CASE WHEN l.StatusDate IS NULL OR l.StatusDate = '' THEN '' "
        cSql &= "ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,l.StatusDate),103) END AS tranDate, "

        cSql &= "Remarks, st.LgFlowName AS FlowName, "

        '----------- ตรงนี้คือส่วนที่ปรับให้ง่ายขึ้น -----------'
        cSql &= "CASE "
        cSql &= "WHEN l.court = '6' AND l.NextStatus = 'R' THEN 'ส่งฟ้อง' "
        cSql &= "WHEN l.NextStatus = 'L0' THEN 'ส่งคืนสินเชื่อ' "
        cSql &= "WHEN l.NextStatus LIKE 'L[0-9]' AND SUBSTRING(l.NextStatus,2,1) BETWEEN '1' AND '6' "
        cSql &= "     THEN 'ออกจดหมายเตือน ' + SUBSTRING(l.NextStatus,2,1) "
        cSql &= "WHEN l.NextStatus = 'D' THEN 'แจ้งแก้ไขหนี้' "
        cSql &= "WHEN l.NextStatus = 'C' THEN 'บอกเลิกสัญญา' "
        cSql &= "WHEN l.NextStatus = 'F' THEN 'ขออนุมัติส่งฟ้อง' "
        cSql &= "WHEN l.NextStatus = 'L' THEN 'ขออนุมัติส่งฟ้องขับไล่' "
        cSql &= "WHEN l.NextStatus = 'A' THEN 'อนุมัติส่งฟ้อง' "
        cSql &= "WHEN l.NextStatus = 'M' THEN 'ไกล่เกลี่ยก่อนฟ้อง' "
        cSql &= "WHEN l.NextStatus = 'W' THEN 'ขออนุมัติส่งฟ้อง' "
        cSql &= "WHEN l.NextStatus = 'R' THEN 'อนุมัติรายการฟ้อง' "
        cSql &= "ELSE s.LgFlowName END AS FlowNames, "
        '--------------------------------------------------------'

        cSql &= "n.NoteText, us.UserName AS responsibleName, u.UserName AS CurrentNames, "
        cSql &= "l.Court, l.NextStatus, lc.ConCIFNo, "

        cSql &= "CASE WHEN l.StatusDate IS NULL OR l.StatusDate = '' THEN '' "
        cSql &= "ELSE l.StatusDate END AS ShowDate "

        cSql &= "FROM pLegalControl AS l "
        cSql &= "LEFT JOIN mUser AS u ON l.CreateUser = u.UserID "
        cSql &= "LEFT JOIN mUser AS us ON l.Assignment = us.UserID "
        cSql &= "LEFT JOIN mLegalStep AS s ON l.NextStatus = s.LgFlowID "
        cSql &= "LEFT JOIN mLegalStep AS st ON l.PrevStatus = st.LgFlowID "
        cSql &= "LEFT JOIN mLegalType AS t ON l.Court = t.LgTypeID "
        cSql &= "LEFT JOIN pLegalContract AS lc ON l.ConID = lc.ConID "
        cSql &= "LEFT JOIN pLegalNote AS n ON l.ConID = n.ConID AND l.NextStatus = n.Status AND l.Court = n.Court "

        If txtContractNo.Text <> "" Then
            cSql &= "WHERE l.ConID = '" & txtContractNo.Text & "' "
        End If



        'If cboSteps.Text <> "" Then
        '    If cSql.Contains("WHERE") Then
        '        cSql &= " AND l.Status='" & cboSteps.SelectedValue & "' "
        '    Else
        '        cSql &= " WHERE l.Status='" & cboSteps.SelectedValue & "' "
        '    End If
        'End If
        cSql &= "ORDER BY ShowDate DESC,COALESCE(l.UpdateDate, l.CreateDate) DESC" 'ABS(l.Court) Asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvshow.ClearSelection()
        dgvshow.DataSource = dt1
        modifyQuery()
        dt1.Dispose()
        CalculateNet()
    End Sub
    Private Sub modifyQuery()
        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).HeaderText = "สัญญาเลขที่"
        dgvshow.Columns(0).Width = 100
        dgvshow.Columns(0).Frozen = True
        dgvshow.Columns(1).HeaderText = "ประเภท"
        dgvshow.Columns(1).Width = 120
        dgvshow.Columns(1).Frozen = True
        dgvshow.Columns(2).HeaderText = "วันที่ทำรายการ"
        dgvshow.Columns(2).Width = 120
        dgvshow.Columns(2).Frozen = True
        dgvshow.Columns(3).HeaderText = "วันที่นัด/วันที่ฟ้อง"
        dgvshow.Columns(3).Width = 135
        dgvshow.Columns(3).Visible = False
        dgvshow.Columns(4).HeaderText = "สถานะเดิม"
        dgvshow.Columns(4).Width = 250
        dgvshow.Columns(4).Visible = False
        dgvshow.Columns(5).HeaderText = "สถานะการดำเนินการ"
        dgvshow.Columns(5).Width = 250
        dgvshow.Columns(6).HeaderText = "รายละเอียด"
        dgvshow.Columns(6).Width = 350
        dgvshow.Columns(7).HeaderText = "ผู้รับมอบงาน"
        dgvshow.Columns(7).Width = 120
        dgvshow.Columns(7).Visible = False
        dgvshow.Columns(8).HeaderText = "ผู้รับผิดชอบปัจจุบัน"
        dgvshow.Columns(8).Width = 140
        dgvshow.Columns(9).Visible = False
        dgvshow.Columns(10).Visible = False
        dgvshow.Columns(11).Visible = False
        dgvshow.Columns(12).Visible = False
    End Sub

    Private Sub btnOpen_Click(sender As Object, e As EventArgs) Handles btnOpen.Click
        If FrmOpenFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmOpenFile.constatus = If(cboSteps.SelectedIndex > 0, cboSteps.SelectedValue, "")
            FrmOpenFile.concourt = If(cboTypeLegal.SelectedIndex > 0, cboTypeLegal.SelectedValue, "")
            FrmOpenFile.conid = Me.ConId
            FrmUploadFile.conRemark = ""
            FrmOpenFile.Show()
        End If
    End Sub

    Private Sub btnUploadfile_Click(sender As Object, e As EventArgs) Handles btnUploadfile.Click
        If FrmUploadFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmUploadFile.constatus = If(cboSteps.SelectedIndex > 0, cboSteps.SelectedValue, "")
            FrmUploadFile.conid = Me.ConId
            FrmUploadFile.concourt = If(cboTypeLegal.SelectedIndex > 0, cboTypeLegal.SelectedValue, "")
            FrmUploadFile.conRemark = ""
            FrmUploadFile.Show()
        End If
    End Sub
    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged
        DatePickerYear(dtpDate)
    End Sub

    Private Sub btnlistContractNo_Click(sender As Object, e As EventArgs) Handles btnlistContractNo.Click
        Dim frm As New FrmFindLegal
        frm.GroupID = "Find CIFAllConID"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtContractNo.Text = frm.ConID
            Me.ConId = frm.ConID
        End If
    End Sub

    Private Sub SaveLegalControl()
        cSql = "select * from  pLegalControl  where  ConID ='" & Trim(txtContractNo.Text) & "' and Status ='" & Trim(cboSteps.SelectedValue) & "' "
        cSql &= " and Court='" & cboTypeLegal.SelectedValue & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            If FlagEdit = "NEW" Then
                cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,Remarks,StepResults,Guarantee,CurrentRespon, Assignment,CreateUser,CreateDate)"
                cSql &= "  values ("
                cSql &= "'" & Trim(txtContractNo.Text) & "',"
                cSql &= "'" & Trim(cboSteps.SelectedValue) & "',"
                cSql &= "'" & Trim(cboTypeLegal.SelectedValue) & "',"
                cSql &= "'" & GenidControl(Trim(txtConID.Text)) & "',"
                cSql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
                cSql &= "'" & Trim(cboSteps.SelectedValue) & "',"
                cSql &= "'" & Trim(cboSteps.SelectedValue) & "',"
                cSql &= "'',"
                cSql &= "'',"
                cSql &= "'',"
                cSql &= "'" & Trim(cUserID) & "',"
                cSql &= "'" & Trim(cUserID) & "',"
                cSql &= "'" & Trim(cUserID) & "',"
                cSql &= "'" & Trim(GetSaveDate()) & "'"
                cSql &= ")"
            End If

        Else
            cSql = " update pLegalControl set"
            cSql &= " Status = '" & cboSteps.SelectedValue & "',"
            cSql &= " Court= '" & Trim(cboTypeLegal.SelectedValue) & "',"
            'cSql &= " ConSeq='" & GenidControl(Trim(txtConID.Text)) & "',"
            cSql &= " StatusDate = '" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            cSql &= " PrevStatus = '" & Trim(cboSteps.SelectedValue) & "',"
            cSql &= " NextStatus = '" & Trim(cboSteps.SelectedValue) & "',"
            cSql &= " Remarks = '',"
            cSql &= " StepResults = '',"
            cSql &= " CurrentRespon = '" & Trim(cUserID) & "',"
            cSql &= " Assignment = '" & Trim(cUserID) & "',"
            cSql &= " UpdateUser='" & Trim(cUserID) & "',"
            cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
            cSql &= " WHERE ConID='" & Trim(txtContractNo.Text) & "' and Status ='" & Trim(cboSteps.SelectedValue) & "' "
            cSql &= " and Court= '" & Trim(cboTypeLegal.SelectedValue) & "'"
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        dt1.Dispose()

    End Sub

    Private Sub btnExpExcel_Click(sender As Object, e As EventArgs) Handles btnExpExcel.Click

        '==============================
        '   1) ตั้งชื่อไฟล์เอกสาร
        '==============================
        Dim contract As String = Trim(txtContractNo.Text)
        Dim DocName As String
        If contract.Contains("/") Then
            DocName = "Execlการดำเนินคดีสัญญา " & contract.Replace("/", "") & ".csv"
        ElseIf contract <> "" Then
            DocName = "Execlการดำเนินคดีสัญญา " & contract & ".csv"
        Else
            ConId = "AllExcel"
            DocName = "รวม Execl การดำเนินคดีตามเลขที่สัญญา.csv"
        End If

        GetfileName = DocName
        saveFileLetter()

        '==============================
        '   2) Query Data เพื่อตรวจว่ามีข้อมูลหรือไม่
        '==============================
        If contract <> "" Then
            cSql = "SELECT * FROM pLegalControl WHERE ConID='" & contract & "'"

            If cboStatus.Text <> "" Then
                cSql &= " AND Status='" & cboStatus.SelectedValue & "'"
            End If

            cSql &= " ORDER BY ConID, ConSeq"

            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                MsgBox("ไม่พบข้อมูลให้ Export", MsgBoxStyle.Information)
                Exit Sub
            End If

            dt1.Dispose()
        End If

        '==============================
        '   3) เตรียม Path / ตรวจว่ามีไฟล์อยู่แล้วหรือไม่
        '==============================
        Dim folderPath As String = Docp & "/" & ConId
        Dim filePath As String = folderPath & "/" & DocName
        Dim exp As StreamWriter

        If Not Directory.Exists(folderPath) Then
            Directory.CreateDirectory(folderPath)
        End If

        ' ถ้ามีไฟล์เดิม → เช็คว่าเปิดอยู่ไหม → ลบ
        If File.Exists(filePath) Then
            If FileInUse(filePath) Then
                MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์ก่อน", MsgBoxStyle.Information)
                Process.Start(filePath)
                Exit Sub
            End If
            File.Delete(filePath)
        End If

        ' เขียนไฟล์ใหม่
        exp = New StreamWriter(filePath, False, New System.Text.UTF8Encoding(True))

        '==============================
        '   4) Header ของ Excel
        '==============================
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim header As String =
            "สัญญาเลขที่,ประเภท,วันที่ทำรายการ,สถานะการดำเนินการ,รายละเอียด,ผู้รับมอบงาน,ผู้รับผิดชอบปัจจุบัน"
            exp.WriteLine(header)

            '==============================
            '   5) Query Data สำหรับ Export
            '==============================
            cSql = ""
            cSql = "SELECT l.ConID, "
            cSql &= "CASE l.court "
            cSql &= "WHEN '0' THEN 'ออกหนังสือเตือน' WHEN '1' THEN 'ออกหนังสือเตือน' "
            cSql &= "WHEN '2' THEN 'ออกหนังสือเตือน' WHEN '3' THEN 'ออกหนังสือเตือน' "
            cSql &= "WHEN '4' THEN 'ออกหนังสือเตือน' "
            cSql &= "WHEN '5' THEN 'เตรียมการส่งฟ้อง' WHEN '6' THEN 'อนุมัติส่งฟ้อง' " 'โอนลูกหนี้กฏหมาย
            cSql &= "ELSE t.LgTypeName END AS LgTypeName, "

            cSql &= "CASE WHEN l.StatusDate IS NULL OR l.StatusDate = '' THEN '' "
            cSql &= "ELSE CONVERT(VARCHAR(10), DATEADD(yyyy,+543,l.StatusDate),103) END AS tranDate, "

            '----------- ตรงนี้คือส่วนที่ปรับให้ง่ายขึ้น -----------'
            cSql &= "CASE "
            cSql &= "WHEN l.court = '6' AND l.NextStatus = 'R' THEN 'ส่งฟ้อง' "
            cSql &= "WHEN l.NextStatus = 'L0' THEN 'ส่งคืนสินเชื่อ' "
            cSql &= "WHEN l.NextStatus LIKE 'L[0-9]' AND SUBSTRING(l.NextStatus,2,1) BETWEEN '1' AND '6' "
            cSql &= "     THEN 'ออกจดหมายเตือน ' + SUBSTRING(l.NextStatus,2,1) "
            cSql &= "WHEN l.NextStatus = 'D' THEN 'แจ้งแก้ไขหนี้' "
            cSql &= "WHEN l.NextStatus = 'C' THEN 'บอกเลิกสัญญา' "
            cSql &= "WHEN l.NextStatus = 'F' THEN 'ขออนุมัติส่งฟ้อง' "
            cSql &= "WHEN l.NextStatus = 'L' THEN 'ขออนุมัติส่งฟ้องขับไล่' "
            cSql &= "WHEN l.NextStatus = 'A' THEN 'อนุมัติส่งฟ้อง' "
            cSql &= "WHEN l.NextStatus = 'M' THEN 'ไกล่เกลี่ยก่อนฟ้อง' "
            cSql &= "WHEN l.NextStatus = 'W' THEN 'ขออนุมัติส่งฟ้อง' "
            cSql &= "WHEN l.NextStatus = 'R' THEN 'อนุมัติรายการฟ้อง' "
            cSql &= "ELSE s.LgFlowName END AS FlowNames, "
            '--------------------------------------------------------'

            cSql &= "n.NoteText, us.UserName AS responsibleName, u.UserName AS CurrentNames "

            cSql &= " FROM pLegalControl AS l "
            cSql &= "LEFT JOIN mUser AS u ON l.CreateUser = u.UserID "
            cSql &= "LEFT JOIN mUser AS us ON l.Assignment = us.UserID "
            cSql &= "LEFT JOIN mLegalStep AS s ON l.NextStatus = s.LgFlowID "
            cSql &= "LEFT JOIN mLegalStep AS st ON l.PrevStatus = st.LgFlowID "
            cSql &= "LEFT JOIN mLegalType AS t ON l.Court = t.LgTypeID "
            cSql &= "LEFT JOIN pLegalContract AS lc ON l.ConID = lc.ConID "
            cSql &= "LEFT JOIN pLegalNote AS n ON l.ConID = n.ConID AND l.NextStatus = n.Status AND l.Court = n.Court "

            If contract <> "" Then
                cSql &= " WHERE l.ConID='" & contract & "'"
            End If

            If cboStatus.Text <> "" Then
                If cSql.Contains("WHERE") Then
                    cSql &= " AND l.Status='" & cboStatus.SelectedValue & "'"
                Else
                    cSql &= " WHERE l.Status='" & cboStatus.SelectedValue & "'"
                End If
            End If

            cSql &= " ORDER BY ConID, ConSeq"

            dt1 = modCommon.GetExecuteDataTable1(cSql)

            '==============================
            '   6) Loop เขียนข้อมูลลง CSV
            '==============================
            For Each r As DataRow In dt1.Rows
                Dim line As String = ""

                For j As Integer = 0 To dt1.Columns.Count - 1
                    Dim value As String = r.Item(j).ToString()
                    ' ป้องกันคอมม่า เพี้ยน → ใส่เครื่องหมาย " ครอบ
                    value = value.Replace("""", """""")
                    line &= ",""" & value & """"
                Next

                line = line.Substring(1)
                exp.WriteLine(line)
            Next
            'For Each r As DataRow In dt1.Rows
            '    Dim line As String = ""
            '    For j As Integer = 0 To 6
            '        line &= "," & r.Item(j).ToString()
            '    Next
            '    line = line.Substring(1) ' ตัด , ตัวแรกออก
            '    exp.WriteLine(line)
            'Next

            exp.Close()
            dt1.Dispose()

            Process.Start(filePath)

        Catch ex As Exception
            exp.Close()
            MsgBox("Error Export Excel", MsgBoxStyle.Information)
            Me.Cursor = Cursors.Default
            Exit Sub
        End Try

        Me.Cursor = Cursors.Default
        MsgBox("Export Excel เรียบร้อย", MsgBoxStyle.Information)

    End Sub


    Public Sub saveFileLetter()
        Dim newid As String = GENFileid()
        Dim sql As String = ""
        Dim location As Integer = InStr(txtContractNo.Text, "/")
        If location <> 0 Then
            ConId = txtContractNo.Text.Replace("/", "")
        ElseIf Trim(txtContractNo.Text) <> "" Then
            ConId = txtContractNo.Text
        ElseIf Trim(txtContractNo.Text) = "" Then
            ConId = "AllExcel"
        End If
        sql = "select *from pLegalFile where filenames='" & Trim(GetfileName) & "' AND fileConId ='" & Trim(txtContractNo.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(sql)
        If dt1.Rows.Count = 0 Then
            sql = "INSERT INTO pLegalFile (fileId,fileCon,fileConId,FileCourt,fileDate,fileStatus,filenames,Remark,fileFlag)"
            sql &= "VALUES ('" & newid & "',"
            sql &= "'" & Trim(ConId) & "',"
            sql &= "'" & Trim(txtContractNo.Text) & "',"
            sql &= "'" & Trim("") & "',"
            sql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            sql &= "'" & Trim("") & "',"
            sql &= "'" & Trim(GetfileName) & "',"
            sql &= "'',"
            sql &= "'" & Trim("E") & "'"
            sql &= ")"
        Else
            sql = "UPDATE pLegalFile SET"
            sql &= " fileCon='" & Trim(ConId) & "',"
            sql &= " FileCourt='" & Trim("") & "',"
            sql &= " fileDate='" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            sql &= " fileStatus='" & Trim("") & "',"
            sql &= " filenames='" & Trim(GetfileName) & "',"
            sql &= " Remark='',"
            sql &= " fileFlag='" & Trim("E") & "'"
            sql &= " WHERE filenames='" & Trim(GetfileName) & "' AND fileConId ='" & Trim(txtContractNo.Text) & "'"
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(sql)

    End Sub

    Private Sub cboTypeLegal_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTypeLegal.SelectedIndexChanged
        If cboSteps.SelectedIndex > 0 Then
            showSteps()
        End If
    End Sub

    'Private Sub cboSteps_LostFocus(sender As Object, e As EventArgs) Handles cboSteps.LostFocus
    '    If lblTranStatus.Text = "EDIT" Then
    '        If cboSteps.SelectedIndex > 0 Then
    '            If StatusStep <> cboSteps.SelectedValue Then
    '                TxtNote.Text = ""
    '                NoteRef = ""
    '            End If
    '        End If
    '    End If

    'End Sub

    Private Sub cboSteps_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSteps.SelectedIndexChanged
        If lblTranStatus.Text = "EDIT" Then
            If cboSteps.SelectedIndex > 0 Then
                If StatusStep <> cboSteps.SelectedValue Then
                    TxtNote.Text = ""
                    NoteRef = ""
                    FindHistoryShow(txtConID.Text, Trim(cboSteps.SelectedValue), Trim(cboTypeLegal.SelectedValue))
                Else
                    FindHistoryShow(txtConID.Text, Trim(cboSteps.SelectedValue), Trim(cboTypeLegal.SelectedValue))
                End If
            End If
        End If
    End Sub

    Private Sub btnExpense_Click(sender As Object, e As EventArgs) Handles btnExpense.Click
        Dim frm As New FrmExpenseDetail
        frm.txtconid.Text = txtContractNo.Text
        frm.stepcourt = cboTypeLegal.SelectedValue
        frm.stepstatus = cboSteps.SelectedValue
        frm.ShowDialog()
    End Sub


    'Private Sub cboSteps_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSteps.LostFocus
    '    If StatusStep <> "" Then

    '    End If
    'End Sub
End Class
