Imports HireLegal
Public Class FrmCheckAtt

    Public frmLiti As Integer = 0
    Public frmCollect As Integer = 0
    Public tc As TabControl
    Public ts As Integer
    Public conID As String = ""
    Public Coll As Integer
    Private headerCheckBox As CheckBox = New CheckBox()
    Public SueDate As String = ""
    Public PSControl As String = ""
    Public mailStatus As String = ""
    Public ConNameCIF As String = ""
    Public GetConID As String = ""
    Public FlagAppv As String = ""
    Public SubStatus As String = ""
    Public AppStatus As String = ""

    Dim _FindId As String
    Dim _GetStatus As String

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property
    Public Property GetStatus() As String
        Get
            Return _GetStatus
        End Get
        Set(ByVal value As String)
            _GetStatus = value
        End Set
    End Property
    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub
    Public Sub New(status As String)
        InitializeComponent()
        _GetStatus = status
    End Sub
    Private Sub FrmCheckAtt_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()

        '============================
        ' ตรวจสอบสิทธิ User
        '============================
        'CheckUserPermission()

        '============================
        ' Override ตามเมนูที่เรียก (GetStatus)
        '============================
        Select Case GetStatus

            Case "TransferLegal"
                ' ขออนุมัติฟ้อง
                btnSue.Visible = False
                btnapproval.Visible = True
                btnSave.Enabled = True
                btnSueSendmail.Visible = True
                AppStatus = "W"
            Case "ProsecutionAppr"
                ' อนุมัติรายการฟ้อง
                btnSue.Visible = True
                btnSave.Enabled = False
                btnapproval.Visible = False
                btnSueSendmail.Visible = False
                chkPass.Text = "อนุมัติส่งฟ้อง"
                chkNotPass.Text = "ไม่อนุมัติส่งฟ้อง"
                AppStatus = "R"

            Case "ApproveProsecution"
                ' อนุมัติฟ้อง
                btnSue.Visible = True
                btnSave.Enabled = False
                btnapproval.Visible = False
                btnSueSendmail.Visible = False
                AppStatus = "A"
        End Select

        '============================
        ' ส่วนอื่น ๆ ของการ Load ฟอร์ม
        '============================

        DatePickerYear(dtpSueDate)
        PanelSue.Visible = False
        PanelShowDetail.Visible = False
        ChkMailAuth()
        RefreshListView()
        showStatus()
        txtConID.Focus()
    End Sub

    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvshow, New Font(pfTH.Families(0), 13, FontStyle.Bold))
        ForceDataGridViewFont(Me.dgv, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.btnsaveSue.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.dgvshow.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.ColumnHeadersHeight = 26
        Me.dgvshow.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 13, FontStyle.Bold)
        Me.dgvshow.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 13, FontStyle.Bold)
        Me.dgvshow.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 13, FontStyle.Bold)

        Me.dgv.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.ColumnHeadersHeight = 24

        Me.btnReset.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExit.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtDetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

    End Sub
    Private Sub CheckUserPermission()
        Dim cSql As String
        Dim dtUser As DataTable

        cSql = "SELECT UserLevel FROM mUser WHERE UserID='" & cUserID & "'"
        dtUser = modCommon.GetExecuteDataTable1(cSql)

        ' ค่า Default
        btnSue.Visible = False
        btnSave.Enabled = True

        If dtUser.Rows.Count > 0 Then
            Dim level As String = chkDBNull(dtUser.Rows(0)("UserLevel"))

            Select Case level
                Case "S"   ' Super User หรือสิทธิสูงสุด
                    btnSue.Visible = True
                    btnSave.Enabled = False

                Case Else  ' ผู้ใช้ทั่วไป
                    btnSue.Visible = False
                    btnSave.Enabled = True
            End Select
        End If

        dtUser.Dispose()
    End Sub

    Private Sub showStatus()
        cSql = "select  LgFlowID,LgFlowID + ' : ' + LgFlowName as LgN"
        cSql &= " from mLegalStep " 'order by abs(LgFlowID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cbostatus.DataSource = dt1
        cbostatus.ValueMember = "LgFlowID"
        cbostatus.DisplayMember = "LgN"
        cbostatus.SelectedItem = 0
    End Sub
    Private Sub ChkMailAuth()
        'เช็คผู้มีอำนาจอนุมัติ
        cSql = "select MailStatus from  pLegalSendMail  where  ApprovalUser ='" & Trim(cUserID) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If IsDBNull(dt1.Rows(0).Item(0)) Then
                mailStatus = ""
            Else
                mailStatus = dt1.Rows(0).Item(0)
            End If
        Else
            mailStatus = ""
        End If
    End Sub
    Private Sub RefreshListView()
        'T = บอกเลิกสัญญาแล้ว
        'N = แจ้งบอกเลิกลูกหนี้แล้ว
        'L = เตรียมดำเนินคดี
        'TH = บอกเลิกสัญญาเช่าซื้อ
        'TS-TR = ส่งมอบการครอบครอง


        dgvshow.DataSource = Nothing
        dgvshow.Refresh()
        dgvshow.Columns.Clear()
        '           "       WHEN 'N' THEN 'บอกเลิกสัญญา' " &
        cSql = ""
        cSql = " SELECT  '',a.ConID, ISNULL(c.Cust_Name,'') + ' ' + ISNULL(c.Cust_LastName,'') AS Custname,a.ConBalance,''" &
           " ,a.SubStatus, CASE a.SubStatus" &
           "       WHEN 'C' THEN 'บอกเลิกสัญญา' " &
           "       WHEN 'F' THEN 'ขออนุมัติส่งฟ้อง' " &
           "       WHEN 'L' THEN 'ขออนุมัติส่งฟ้องขับไล่' END AS Sub " &
           " ,CONVERT(VARCHAR(10), DATEADD(yyyy, +543, a.ConDate), 103) AS Trandate " &
           " ,CASE a.Approves" &
           "       WHEN 'W' THEN 'ขออนุมัติส่งฟ้อง' " &
           "       WHEN 'R' THEN 'อนุมัติรายการฟ้อง' " &
           "       WHEN 'M' THEN 'ไกล่เกลี่ยก่อนฟ้อง' " &
           "       WHEN 'A' THEN 'อนุมัติส่งฟ้อง' " &
           "       WHEN 'C' THEN 'ไม่ผ่านการอนุมัติ' " &
           "       WHEN 'TH' THEN 'บอกเลิกสัญญา' " &
           "       WHEN 'TR' THEN 'ส่งมอบการครอบครอง' " &
           " END AS ApprovesName, " &
           " u.UserName, a.Approves AS StaApprv " &
           " FROM pLegalContract AS a " &
           " LEFT JOIN mUser AS u ON a.CreateUser = u.UserID " &
           " LEFT JOIN View_Customer AS c ON a.ConCIFNo = c.Cust_Code " &
           " WHERE a.ConStatus='L' AND a.SubStatus IN ('F','L') AND a.ConID <> '' "

        ' Filter: Status dropdown
        If Trim(cbostatus.SelectedValue) <> "" Then
            cSql &= " AND a.Substatus = '" & cbostatus.SelectedValue & "' "
        End If

        ' Filter: ConID textbox
        If txtConID.Text <> "" Then
            cSql &= " AND a.ConID LIKE '%" & txtConID.Text & "%' "
        End If

        ' ============================================================
        '   เปลี่ยน cUserRole → ใช้ GetStatus จากเมนูที่เปิด FrmCheckAtt
        ' ============================================================
        Select Case GetStatus

            Case "ApproveProsecution"
                ' อนุมัติส่งฟ้อง (ขั้นสุดท้าย)
                ' เห็นเฉพาะที่พร้อมอนุมัติ
                cSql &= " AND a.Approves IN ('R') " ','W','A'

            Case "ProsecutionAppr"
                ' อนุมัติรายการฟ้อง
                ' เห็นเฉพาะงานที่รอตรวจรายการ
                cSql &= " AND a.Approves IN ('W') "

            Case "TransferLegal"
                ' ขออนุมัติส่งฟ้อง
                ' เห็นทั้งหมด
                cSql &= " AND a.Approves IN ('M','W','A','R','TH','TR') "

        End Select

        cSql &= " ORDER BY a.Approves, a.ConID "

        dt1 = modCommon.GetExecuteDataTable1(cSql)

        ' แจ้งเตือนเมื่อล็อกกรองแล้วไม่มีข้อมูล
        If txtConID.Text <> "" Or Trim(cbostatus.SelectedValue) <> "" Then
            If dt1.Rows.Count = 0 Then
                MsgBox("ไม่มีข้อมูลที่ค้นหา", MsgBoxStyle.Information)
            End If
        End If

        ' แสดงผลใน DataGridView
        dgvshow.AutoGenerateColumns = True
        dgvshow.DataSource = dt1
        dgvshow.ClearSelection()
        modifyList()
        AddHandler dgvshow.CellFormatting, AddressOf dgvshow_CellFormatting

        dgvshow.AutoGenerateColumns = False

        HeadChkBox()

        ' ปุ่ม "แสดง" (ค้างชำระ)
        Dim btn As New DataGridViewButtonColumn()
        btn.HeaderText = "ค้างชำระ"
        btn.Text = "แสดง"
        btn.Name = "btn_Show"
        btn.UseColumnTextForButtonValue = True
        dgvshow.Columns.Insert(4, btn)

        dt1.Dispose()
        CalculateNet()

    End Sub
    Private Sub dgvshow_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)

        ' ทำงานเฉพาะคอลัมน์ที่ 8 (อนุมัติส่งฟ้อง)
        If e.ColumnIndex = 10 Then
            Dim row As DataGridViewRow = dgvshow.Rows(e.RowIndex)

            ' ตรวจค่าในคอลัมน์ที่ 10
            Dim val As String = row.Cells(12).Value.ToString().Trim()

            If val = "A" Then
                e.CellStyle.ForeColor = Color.Green   ' สีเขียว
            Else
                e.CellStyle.ForeColor = Color.Red     ' สีแดง
            End If
        End If

    End Sub



    Private Sub ckBox_CheckedChanged()
        Dim i As Integer = 0
        For j As Integer = 0 To Me.dgvshow.RowCount - 1
            Me.dgvshow(0, j).Value = True
        Next
    End Sub
    Private Sub HeadChkBox()
        Dim headerCellLocation As Point = Me.dgvshow.GetCellDisplayRectangle(0, -1, True).Location



        'Add a CheckBox Column to the DataGridView at the first position.
        Dim checkBoxColumn As DataGridViewCheckBoxColumn = New DataGridViewCheckBoxColumn()
        checkBoxColumn.HeaderText = ""
        checkBoxColumn.Width = 50
        checkBoxColumn.Name = "chk"
        dgvshow.Columns.Insert(0, checkBoxColumn)
        'Assign Click event to the DataGridView Cell.
        AddHandler dgvshow.CellContentClick, AddressOf dgvshow_CellClick

        'Place the Header CheckBox in the Location of the Header Cell.
        'headerCheckBox.Location = New Point(headerCellLocation.X + 8, headerCellLocation.Y + 2)
        Dim rect As Rectangle = dgvshow.GetCellDisplayRectangle(0, -1, True)
        headerCheckBox.Size = New Size(18, 18)
        rect.X = rect.Location.X + (rect.Width / 3)
        rect.Y = rect.Location.Y + (rect.Height / 3)
        headerCheckBox.Location = rect.Location
        headerCheckBox.BackColor = Color.White
        headerCheckBox.Checked = False
        'Assign Click event to the Header CheckBox.
        AddHandler headerCheckBox.Click, AddressOf headerCheckBox_Clicked
        dgvshow.Controls.Add(headerCheckBox)



        dgvshow.Columns(0).Frozen = True
    End Sub
    Private Sub headerCheckBox_Clicked(ByVal sender As Object, ByVal e As EventArgs)
        'Necessary to end the edit mode of the Cell.
        dgvshow.EndEdit()
        'Loop and check and uncheck all row CheckBoxes based on Header Cell CheckBox.
        For Each row As DataGridViewRow In dgvshow.Rows
            Dim checkBox As DataGridViewCheckBoxCell = (TryCast(row.Cells("chk"), DataGridViewCheckBoxCell))
            checkBox.Value = headerCheckBox.Checked
        Next
        txtConID.Text = ""
    End Sub

    Sub modifyList()
        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).HeaderText = "เลือก"
        dgvshow.Columns(0).Width = 80
        dgvshow.Columns(0).Visible = False
        dgvshow.Columns(1).HeaderText = "สัญญาเลขที่"
        dgvshow.Columns(1).Width = 110
        dgvshow.Columns(2).HeaderText = "ชื่อลูกหนี้"
        dgvshow.Columns(2).Width = 250
        dgvshow.Columns(3).HeaderText = "ยอดเงินต้นที่เหลือ"
        dgvshow.Columns(3).Width = 130
        dgvshow.Columns(3).DefaultCellStyle.Format = "N3"
        dgvshow.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvshow.Columns(4).HeaderText = "ค้างชำระ"
        dgvshow.Columns(4).Width = 120
        dgvshow.Columns(4).Visible = False
        dgvshow.Columns(5).HeaderText = "สถานะ"
        dgvshow.Columns(5).Width = 120
        dgvshow.Columns(5).Visible = False
        dgvshow.Columns(6).HeaderText = "สถานะ"
        dgvshow.Columns(6).Width = 120
        dgvshow.Columns(7).HeaderText = "วันที่ดำเนินการ"
        dgvshow.Columns(7).Width = 120
        dgvshow.Columns(8).HeaderText = "อนุมัติส่งฟ้อง"
        dgvshow.Columns(8).Width = 130
        'dgvshow.Columns(8).DefaultCellStyle.ForeColor = Color.Red
        dgvshow.Columns(9).HeaderText = "ผู้ดำเนินการ"
        dgvshow.Columns(9).Width = 120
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

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click

        RefreshListView()
    End Sub

    Private Sub dgvshow_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellDoubleClick
        If e.RowIndex = -1 Then Exit Sub
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtConID.Text = ""
        chkPass.Checked = False
        chkNotPass.Checked = False
        RefreshListView()
        dtpSueDate.Value = Now
    End Sub

    Private Sub dgvshow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvshow.CurrentRow.Index
        Dim grid = DirectCast(sender, DataGridView)

        'เช็คถ้าไม่ได้เลือก CheckBox =false
        For index As Integer = 0 To dgvshow.Rows.Count - 1
            Dim cell As New DataGridViewCheckBoxCell
            If Convert.ToBoolean(dgvshow.Rows(e.RowIndex).Cells(0).EditedFormattedValue) = True Then
                cell = dgvshow.Rows(e.RowIndex).Cells(0)
            Else
                cell = dgvshow.Rows(index).Cells(0)
            End If
            If cell.Value = True Then
                cell.Value = True
            Else
                cell.Value = False
                'If index = r Then
                '    cell.Value = True
                'Else
                '    If cell.Value = True Then
                '        cell.Value = True
                '    Else
                '        cell.Value = False
                '    End If
                'End If
            End If

        Next
        'แสดงข้อมูล
        If e.ColumnIndex = -1 Then Exit Sub
        If Convert.ToBoolean(dgvshow.Rows(r).Cells(0).EditedFormattedValue) = True Then
            txtConID.Text = dgvshow.Rows(r).Cells(2).Value.ToString
            ConNameCIF = dgvshow.Rows(r).Cells(2).Value.ToString & " " & dgvshow.Rows(r).Cells(3).Value.ToString
            FlagAppv = Trim(dgvshow.Rows(r).Cells(12).Value.ToString)
        Else
            FlagAppv = ""
            ConNameCIF = ""
            txtConID.Text = ""
        End If


        '------------แสดงรายละเอียด---------------------
        If TypeOf grid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn Then
            If grid.Columns(e.ColumnIndex).Name = "btn_Show" Then
                conID = dgvshow.Rows(r).Cells(2).Value.ToString
                ListView()
                'FrmShowLetterout.Show()
                PanelShowDetail.Visible = True
            End If
        End If
        ''**************************************
        'Check to ensure that the row CheckBox Is clicked.
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then
            'Loop to verify whether all row CheckBoxes are checked or not.
            Dim isChecked As Boolean = True
            For Each row As DataGridViewRow In dgvshow.Rows
                If Convert.ToBoolean(row.Cells("chk").EditedFormattedValue) = False Then
                    isChecked = False
                    Exit For
                End If
            Next
            headerCheckBox.Checked = isChecked
        End If
        ''***************************************
        ''Check to ensure that the row CheckBox is clicked.
        'If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then
        '    Dim isChecked As Boolean = True

        '    'Reference the GridView Row.
        '    Dim row As DataGridViewRow = dgvshow.Rows(e.RowIndex)
        '    'Set the CheckBox selection.
        '    row.Cells("chk").Value = Convert.ToBoolean(row.Cells("chk").EditedFormattedValue)
        '    'If CheckBox is checked, display Message Box.
        '    If Convert.ToBoolean(row.Cells("chk").Value) Then
        '        If MessageBox.Show("คุณต้องการ โอนเป็นลูกหนี้กฎหมาย ใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
        '            cSql = " update pLegalContract set"
        '            cSql &= " ConStatus = 'L',"
        '            cSql &= " SubStatus = 'N'"
        '            cSql &= " WHERE ConID ='" & txtConID.Text & "'"
        '            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        '            btnReset_Click(Nothing, Nothing)
        '            txtConID.Text = ""
        '        Else
        '            isChecked = False
        '            row.Cells("chk").Value = False
        '            Exit Sub
        '        End If
        '    End If
        '    headerCheckBox.Checked = isChecked
        'End If


    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        PanelShowDetail.Visible = False
    End Sub
    Private Sub ListView()

        cSql = " SELECT  OutstandingBalance ,AccruedInterest,InterestRate,PeriodCost,OverdueDays"
        cSql &= " ,CONVERT(VARCHAR(20), DATEADD(yyyy,+543,CONVERT(VARCHAR(20),LastPayDate)), 103) as LastPayDate "
        cSql &= " FROM pLoanBalance "
        cSql &= " where  ConID ='" & Trim(conID) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgv.DataSource = dt1
        modifys()
        dt1.Dispose()

    End Sub
    Sub modifys()
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(0).HeaderText = "เงินต้นค้างชำระ"
        dgv.Columns(0).Width = 120
        dgv.Columns(0).DefaultCellStyle.Format = "N2"
        dgv.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(1).HeaderText = "ดอกเบี้ยค้างชำระ"
        dgv.Columns(1).Width = 130
        dgv.Columns(1).DefaultCellStyle.Format = "N2"
        dgv.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(2).HeaderText = "อัตราดอกเบี้ย/ต่อปี(%)"
        dgv.Columns(2).Width = 155
        dgv.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(3).HeaderText = "จำนวนงวดที่ค้าง"
        dgv.Columns(3).Width = 125
        dgv.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(4).HeaderText = "จำนวนวันที่ค้าง"
        dgv.Columns(4).Width = 120
        dgv.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(5).HeaderText = "วันที่ชำระครั้งสุดท้าย"
        dgv.Columns(5).Width = 145
        dgv.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim isChk As Boolean = False
        For i = 0 To dgvshow.RowCount - 1
            If Convert.ToBoolean(dgvshow.Rows(i).Cells("chk").Value) = True Then
                isChk = True
                Exit For
            End If
        Next
        If isChk = False Then
            MsgBox("กรุณาเลือกรายการ", MsgBoxStyle.Information)
            Exit Sub
        End If
        If MessageBox.Show("คุณต้องการโอนเป็นลูกหนี้กฎหมายใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            For Each row As DataGridViewRow In dgvshow.Rows
                If Convert.ToBoolean(row.Cells("chk").EditedFormattedValue) = True Then
                    conID = row.Cells(2).Value.ToString
                    txtConID.Text = conID
                    cSql = " SELECT Approves FROM pLegalContract "
                    cSql &= " where  ConID ='" & Trim(conID) & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        If IIf(chkDBNull(dt1.Rows(0).Item("Approves")) = "", "N", dt1.Rows(0).Item("Approves")) <> "A" Then
                            MsgBox("กรุณารอการอนุมัติส่งฟ้องก่อนทำการโอนลูกหนี้กฏหมาย", MsgBoxStyle.Information)
                            Exit Sub
                        End If
                    End If
                    dt1.Dispose()

                    cSql = " update pLoanBalance Set"
                    cSql &= " LegalStatus = 'I' "
                    cSql &= " WHERE ConID ='" & txtConID.Text & "'"
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                    cSql = " update pLegalContract set"
                    cSql &= " ConDate='" & Now.ToString("yyyyMMdd", engDateFormat) & "' ,"
                    cSql &= " ConStatus = 'L',"
                    cSql &= " Court = '10',"
                    cSql &= " SubStatus = '1'," 'cSql &= " SubStatus = 'N',"
                    cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                    cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                    cSql &= " WHERE ConID ='" & Trim(conID) & "'"
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                    ''update plagalBalance legalStatus L = V 
                    'cSql = " SELECT legalStatus FROM pLoanBalance where  ConID ='" & Trim(conID) & "' "
                    'dt1 = modCommon.GetExecuteDataTable1(cSql)
                    'If dt1.Rows.Count > 0 Then
                    '    If dt1.Rows(0).Item(0) = "L" Then
                    '        cSql = " update pLoanBalance set"
                    '        cSql &= " LegalStatus = 'V' "
                    '        cSql &= " WHERE ConID ='" & Trim(conID) & "'and LegalStatus='L' "
                    '        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    '    ElseIf dt1.Rows(0).Item(0) = "F" Then
                    '        cSql = " update pLoanBalance set"
                    '        cSql &= " LegalStatus = 'W' "
                    '        cSql &= " WHERE ConID ='" & Trim(conID) & "'and LegalStatus='F' "
                    '        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    '    End If
                    'End If

                    PSControl = "Law"
                    _FindId = conID
                    pcontrol()
                End If
            Next
        Else
            Exit Sub
        End If

        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            txtConID.Text = ""
            btnReset_Click(Nothing, Nothing)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If

    End Sub
    Private Sub pcontrol()
        Dim court As String = ""
        Dim NStatus As String = ""
        If PSControl = "Sue" Then
            court = "5"
            NStatus = AppStatus '"A"
        Else
            court = "10"
            NStatus = "1" 'AppStatus '"N"
            SueDate = Now.ToString("yyyyMMdd", engDateFormat)
        End If
        conID = Me.FindId
        SueDate = Now.ToString("yyyyMMdd", engDateFormat)
        cSql = "select * from  pLegalControl  where  ConID ='" & Trim(conID) & "' and PrevStatus = 'L' "
        cSql &= " and Court = '" & Trim(court) & "' and Status = '0' and NextStatus='" & Trim(NStatus) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,CreateUser,CreateDate,CurrentRespon,Assignment,Remarks,UpdateUser,UpdateDate)"
            cSql &= "  values ("
            cSql &= "'" & Trim(conID) & "',"
            cSql &= "'" & Trim(0) & "',"
            cSql &= "'" & Trim(court) & "',"
            cSql &= "'" & GenidControl(Trim(txtConID.Text)) & "',"
            cSql &= "'" & Trim(SueDate) & "',"
            cSql &= "'" & Trim("L") & "',"
            cSql &= "'" & Trim(NStatus) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(GetSaveDate()) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(GetSaveDate()) & "' "
            cSql &= ")"
        Else
            cSql = " update pLegalControl set"
            cSql &= " Status = '" & 0 & "',"
            'cSql &= " ConSeq='" & GenidControl(Trim(txtConID.Text)) & "',"
            cSql &= " StatusDate = '" & Trim(SueDate) & "',"
            cSql &= " PrevStatus = '" & Trim("L") & "',"
            cSql &= " NextStatus = '" & Trim(NStatus) & "', "
            cSql &= " Remarks = '' ,"
            cSql &= " UpdateUser = '" & Trim(cUserID) & "',"
            cSql &= " UpdateDate = '" & Trim(GetSaveDate) & "', "
            cSql &= " CurrentRespon = '" & Trim(cUserID) & "',"
            cSql &= " Assignment = '" & Trim(cUserID) & "' "
            cSql &= " WHERE ConID='" & Trim(conID) & "' and Status = '0'  and Court= '" & Trim(court) & "' "
        End If
        dt1.Dispose()
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
    End Sub

    Private Sub btnSue_Click(sender As Object, e As EventArgs) Handles btnSue.Click
        Dim dtc As New DataTable
        Dim isChk As Boolean = False

        For i = 0 To dgvshow.RowCount - 1
            If Convert.ToBoolean(dgvshow.Rows(i).Cells("chk").Value) = True Then
                isChk = True
                Exit For
            End If
        Next
        If isChk = False Then
            MsgBox("กรุณาเลือกรายการ ที่ต้องการทำการอนุมัติส่งฟ้อง ", MsgBoxStyle.Information)
            Exit Sub
        End If
        Dim AppName As String = ""
        ConNameCIF = ""
        For i = 0 To dgvshow.RowCount - 1
            conID = dgvshow.Rows(i).Cells(2).Value
            cSql = "select isnull(ApprovesName,''),isnull(ApprovesName2,''),isnull(ApprovesName3,'') from  pLegalContract  where  ConID ='" & Trim(conID) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                If dt1.Rows(0).Item(1) = "" And dt1.Rows(0).Item(2) = "" Then
                    AppName = dt1.Rows(0).Item(0)
                ElseIf dt1.Rows(0).Item(2) = "" Then
                    AppName = dt1.Rows(0).Item(0)
                End If
            End If
            dt1.Dispose()

            AppName = AppName.ToUpper()
            cUserID = cUserID.ToUpper()
            If Convert.ToBoolean(dgvshow.Rows(i).Cells("chk").Value) = True And
                (dgvshow.Rows(i).Cells("StaApprv").Value = "W" And AppName = cUserID) Then
                'Dim cell As New DataGridViewCheckBoxCell
                'cell = dgvshow.Rows(i).Cells(0)
                'cell.Value = False
            End If

            If Convert.ToBoolean(dgvshow.Rows(i).Cells("chk").Value) = True Then
                cSql = " SELECT "
                cSql &= " ConCIFNo,cust_title+ ' '+  Cust_Name+' '+Cust_LastName AS CustName"
                cSql &= " FROM pLoanBalance LEFT OUTER JOIN"
                cSql &= " View_Customer On pLoanBalance.ConCIFNo = View_Customer.Cust_Code "
                cSql &= " where pLoanBalance.ConId='" & dgvshow.Rows(i).Cells(2).Value & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                GetConID += txtConID.Text & ","
                ConNameCIF += "สัญญากู้ยืมเงิน " & conID & " " & chkNull(dtc.Rows(0).Item("CustName")) & vbNewLine
            End If

        Next
        GetConID = GetConID.TrimEnd(","c)

        'If txtConID.Text = "" Then
        '    MsgBox("กรุณาเลือกรายการ ที่ต้องการทำการอนุมัติส่งฟ้อง", MsgBoxStyle.Information)
        '    txtConID.Focus()
        '    Exit Sub
        'End If
        dtpSueDate.Text = ""
        dtpSueDate.Focus()


        ' ตรวจสอบสิทธิ์และสถานะผู้ใช้งาน
        If Not headerCheckBox.Checked Then
            Select Case GetStatus
                Case "ProsecutionAppr"  ' เดิม LG002
                    If FlagAppv = "N" Or FlagAppv = "W" Then
                        txtDetail.Text = ConNameCIF
                        btnsaveSue.Enabled = True
                    ElseIf FlagAppv = "W" And AppName = cUserID Then
                        btnsaveSue.Enabled = False
                        showappv()
                    End If

                Case "ApproveProsecution"  ' เดิม LG003
                    If FlagAppv = "R" Or FlagAppv = "" Then
                        txtDetail.Text = ConNameCIF
                        btnsaveSue.Enabled = True
                    Else
                        btnsaveSue.Enabled = False
                        showappv()
                    End If
            End Select
        Else
            btnsaveSue.Enabled = True
            txtDetail.Text = ConNameCIF
        End If



        PanelSue.Visible = True

    End Sub
    Sub showappv()
        cSql = "select ApproveDeta,Approves,ApproveDetail from  pLegalContract  where  ConID ='" & Trim(conID) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If dt1.Rows(0).Item(1) = "W" Then
                chkPass.Checked = True
                chkNotPass.Checked = False
            ElseIf dt1.Rows(0).Item(1) = "C" Then
                chkPass.Checked = False
                chkNotPass.Checked = True
            End If
            dtpSueDate.Checked = True
            dtpSueDate.Value = ShowDateCysth(chkDBNull(dt1.Rows(0).Item("ApproveDeta")))
            txtDetail.Text = dt1.Rows(0).Item(2)
        End If
        dt1.Dispose()
    End Sub
    Private Sub btncloseSue_Click(sender As Object, e As EventArgs) Handles btncloseSue.Click

        txtConID.Text = ""
        dtpSueDate.Text = ""
        txtDetail.Text = ""
        PanelSue.Visible = False
        btnReset_Click(Nothing, Nothing)
        chkPass.Checked = False
        chkNotPass.Checked = False
        PanelSue.Visible = False
        RefreshListView()
    End Sub

    Private Sub btnsaveSue_Click(sender As Object, e As EventArgs) Handles btnsaveSue.Click

        ' ยืนยันการบันทึก
        If MsgBox("ต้องการบันทึกการอนุมัติส่งฟ้องใช่หรือไม่", vbQuestion + vbYesNo) = vbNo Then Exit Sub

        ' ตรวจสอบเลือกข้อมูล
        If headerCheckBox.Checked = False AndAlso txtConID.Text = "" Then
            MsgBox("กรุณาเลือกรายการ ที่ต้องการทำการอนุมัติส่งฟ้อง", MsgBoxStyle.Information)
            txtConID.Focus()
            Exit Sub
        End If

        ' ตรวจสอบวันที่
        If Trim(dtpSueDate.Text.Replace("/", "")) = "" Then
            MsgBox("กรุณากรอก วันที่อนุมัติส่งฟ้อง อีกครั้ง", MsgBoxStyle.Information)
            dtpSueDate.Focus()
            Exit Sub
        End If
        If chk_Date(dtpSueDate.Text) = 1 Then
            MsgBox("กรุณาตรวจสอบ วันที่อนุมัติส่งฟ้อง อีกครั้ง", MsgBoxStyle.Information)
            dtpSueDate.Focus()
            Exit Sub
        End If

        ' ตรวจสอบรายละเอียดถ้าไม่ผ่านการอนุมัติ
        If chkNotPass.Checked AndAlso txtDetail.Text.Trim = "" Then
            MsgBox("กรุณากรอกหมายเหตุ / รายละเอียดการอนุมัติส่งฟ้อง", MsgBoxStyle.Information)
            txtDetail.Focus()
            Exit Sub
        End If

        ' กำหนดวันที่ SueDate
        Dim SueDate As String = If(Trim(dtpSueDate.Text.Replace("/", "")) = "", Now.ToString("yyyyMMdd"), GetDateEng(dtpSueDate.Value.ToString("yyyyMMdd")))

        ' กำหนดสถานะ Approves ตาม GetStatus
        Dim ApprvStatus As String = ""
        Select Case GetStatus
            Case "TransferLegal"
                ApprvStatus = If(chkPass.Checked, "W", If(chkNotPass.Checked, "C", ""))
            Case "ProsecutionAppr"
                ApprvStatus = If(chkPass.Checked, "R", If(chkNotPass.Checked, "C", ""))
            Case "ApproveProsecution"
                ApprvStatus = If(chkPass.Checked, "A", If(chkNotPass.Checked, "C", ""))
        End Select

        ' Loop ผ่าน DataGridView เพื่อบันทึกแต่ละสัญญา
        dt1.Dispose()
        For Each row As DataGridViewRow In dgvshow.Rows
            If Convert.ToBoolean(row.Cells("chk").EditedFormattedValue) = True Then
                Dim conID As String = row.Cells(2).Value.ToString
                Dim apprNo As Integer = 1

                ' ดึงเลข Approve ปัจจุบัน
                cSql = "SELECT ISNULL(ApproveNo,0) FROM pLegalContract WHERE ConID='" & conID & "'"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    apprNo = CDbl(dt1.Rows(0).Item(0)) + 1
                End If
                dt1.Dispose()

                ' Update pLegalContract
                cSql = "UPDATE pLegalContract SET " &
                   "ConDate='" & Now.ToString("yyyyMMdd") & "', " &
                   "Approves='" & ApprvStatus & "', " &
                   IIf(ApprvStatus = "C", "ApproveNo=NULL, ", "ApproveNo='" & apprNo & "', ") &
                   "ApproveDeta='" & SueDate & "', " &
                   "ApproveDetail='" & txtDetail.Text.Trim & "', " &
                   "UpdateUser='" & cUserID & "', UpdateDate='" & GetSaveDate() & "' " &
                   "WHERE ConID='" & conID & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                ' ถ้าไม่ผ่านการอนุมัติ
                If ApprvStatus = "C" Then
                    cSql = "UPDATE mLegalReason SET SysStatus='I' WHERE ConID='" & conID & "'"
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                    cSql = "UPDATE pLoanBalance SET LegalStatus='C', AppvStatus='A' WHERE ConID='" & conID & "'"
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)


                End If

                ' Insert/Update log mLegalReason
                cSql = "SELECT * FROM mLegalReason WHERE ConID='" & conID & "' AND Seq='" & apprNo & "' AND SysStatus='A'"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count = 0 Then
                    cSql = "INSERT INTO mLegalReason (ConID, Seq, ReasonStatus, ReasonDeta, ReasonDetail, SysStatus, CreateUser, CreateDate) " &
                       "VALUES ('" & conID & "', '" & apprNo & "', '" & ApprvStatus & "', '" & SueDate & "', '" & txtDetail.Text.Trim & "', 'A', '" & cUserID & "', '" & GetSaveDate() & "')"
                Else
                    cSql = "UPDATE mLegalReason SET ReasonStatus='" & ApprvStatus & "', ReasonDeta='" & SueDate & "', ReasonDetail='" & txtDetail.Text.Trim & "', " &
                       "CreateUser='" & cUserID & "', CreateDate='" & GetSaveDate() & "' " &
                       "WHERE ConID='" & conID & "' AND Seq='" & apprNo & "' AND SysStatus='A'"
                End If
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                dt1.Dispose()

                ' Control หลังบันทึก
                PSControl = "Sue"
                _FindId = conID
                pcontrol()

                If GetStatus = "ProsecutionAppr" Then
                    'อนุมัติส่งฟ้อง
                    If ApprvStatus = "A" Then
                        cSql = " update pLoanBalance Set"
                        cSql &= " LegalStatus = 'L' "
                        cSql &= " WHERE ConID ='" & txtConID.Text & "'"
                        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                    End If
                End If

                If GetStatus = "ApproveProsecution" Then
                    'อนุมัติส่งฟ้อง
                    If ApprvStatus = "A" Then
                        cSql = " update pLoanBalance Set"
                        cSql &= " LegalStatus = 'L' "
                        cSql &= " WHERE ConID ='" & txtConID.Text & "'"
                        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                        cSql = " update pLegalContract set"
                        cSql &= " ConDate='" & Now.ToString("yyyyMMdd", engDateFormat) & "' ,"
                        cSql &= " ConStatus = 'L',"
                        cSql &= " Court = '10',"
                        cSql &= " SubStatus = '1'," 'cSql &= " SubStatus = 'N',"
                        cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                        cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                        cSql &= " WHERE ConID ='" & Trim(conID) & "'"
                        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                        'โอนเข้าส่งฟ้อง
                        PSControl = "Law"
                        _FindId = conID
                        pcontrol()
                    End If
                End If

            End If
        Next
        txtConID.Text = ""
        'RefreshListView()

        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If

    End Sub

    Private Sub dtpSueDate_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            btnsaveSue_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub txtDetail_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDetail.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnsaveSue_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub dtpSueDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSueDate.ValueChanged
        DatePickerYear(dtpSueDate)
    End Sub

    Private Sub btnsendmail_Click(sender As Object, e As EventArgs) Handles btnsendmail.Click
        If GetStatus = "ApproveProsecution" Then
            mailStatus = "A"
        Else
            mailStatus = "P"
        End If
        CIFNAme()
    End Sub

    Private Sub CIFNAme()
        Dim dtC As New DataTable

        Dim frm As New FrmListSendMail
        frm.ConID = txtConID.Text.Trim
        frm.FlagSend = mailStatus
        For i = 0 To dgvshow.RowCount - 1
            cSql = " SELECT "
            cSql &= " ConCIFNo,cust_title+ ' '+  Cust_Name+' '+Cust_LastName AS CustName"
            cSql &= " FROM pLoanBalance LEFT OUTER JOIN"
            cSql &= " View_Customer On pLoanBalance.ConCIFNo = View_Customer.Cust_Code "
            cSql &= " where pLoanBalance.ConId='" & dgvshow.Rows(i).Cells(2).Value & "' "
            dtC = modCommon.GetExecuteDataTable1(cSql)
            If Convert.ToBoolean(dgvshow.Rows(i).Cells("chk").Value) = True Then
                frm.GetConID += dgvshow.Rows(i).Cells(2).Value & ","
                frm.ConName += "สัญญากู้ยืมเงิน " & dgvshow.Rows(i).Cells(2).Value & " " & chkNull(dtC.Rows(0).Item("CustName")) & vbNewLine
            End If
        Next
        If frm.GetConID = "" Then
            frm.GetConID = GetConID
        End If
        If frm.ConName = "" Then
            frm.ConName = ConNameCIF
        End If
        frm.GetConID = frm.GetConID.TrimEnd(","c)
        frm.Show()

    End Sub
    Function Genid(GetID As String)
        Dim sql As String
        Dim id As String = ""
        Dim dtG As New DataTable
        sql = "Select max(LetSeq) As LetSeq FROM pCollectionletters where ConId = '" & GetID & "' "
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
    Private Sub btnapproval_Click(sender As Object, e As EventArgs) Handles btnapproval.Click
        ' ยืนยันการขออนุมัติฟ้อง
        If MessageBox.Show("คุณต้องการขออนุมัติฟ้องใช่หรือไม่?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) <> DialogResult.Yes Then Exit Sub

        Dim isChk As Boolean = False
        Dim RunDate As String = GetDateNowTH()

        ' ตรวจสอบว่ามีการเลือกอย่างน้อย 1 แถว
        For i = 0 To dgvshow.RowCount - 1
            If Convert.ToBoolean(dgvshow.Rows(i).Cells("chk").Value) = True Then
                isChk = True
                Exit For
            End If
        Next

        If Not isChk Then
            MsgBox("กรุณาเลือกรายการ ที่ต้องการขออนุมัติส่งฟ้อง ", MsgBoxStyle.Information)
            Exit Sub
        End If

        ' Loop ผ่านแต่ละแถวที่ถูกเลือก
        For i = 0 To dgvshow.RowCount - 1
            If Convert.ToBoolean(dgvshow.Rows(i).Cells("chk").Value) = True Then



                Dim status As String = dgvshow.Rows(i).Cells(12).Value.ToString.Trim
                ' ข้ามถ้า Approves = "A" หรือ "R"
                If status = "A" OrElse status = "R" Then
                    Continue For ' ข้ามแถวนี้ไปแถวถัดไป
                End If

                Dim conID As String = dgvshow.Rows(i).Cells(2).Value.ToString
                Dim dtb As DataTable = modCommon.GetExecuteDataTable1("SELECT SubStatus FROM pLoanBalance WHERE ConID='" & Trim(conID) & "'")
                'get ส่งเมล
                cSql = " SELECT "
                cSql &= " ConCIFNo,cust_title+ ' '+  Cust_Name+' '+Cust_LastName AS CustName"
                cSql &= " FROM pLoanBalance LEFT OUTER JOIN"
                cSql &= " View_Customer On pLoanBalance.ConCIFNo = View_Customer.Cust_Code "
                cSql &= " where pLoanBalance.ConId='" & dgvshow.Rows(i).Cells(2).Value & "' "
                Dim dtc = modCommon.GetExecuteDataTable1(cSql)
                GetConID += conID & ","
                ConNameCIF += "สัญญากู้ยืมเงิน " & conID & " " & chkNull(dtc.Rows(0).Item("CustName")) & vbNewLine



                ' กำหนด SubStatus
                SubStatus = If(dtb.Rows.Count > 0 AndAlso Not IsDBNull(dtb.Rows(0)("SubStatus")), dtb.Rows(0)("SubStatus").ToString, "L")
                dtb.Dispose()

                ' อัปเดต pLoanBalance
                cSql = "UPDATE pLoanBalance SET LegalStatus='" & SubStatus.Trim & "' WHERE ConID='" & conID & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                ' ตรวจสอบ pCollectionLetters
                dt1 = modCommon.GetExecuteDataTable1("SELECT * FROM pCollectionletters WHERE ConID='" & conID & "'")
                If dt1.Rows.Count > 0 Then
                    cSql = "UPDATE pCollectionletters SET " &
                       "NotisDate='" & SaveDateDBEng(RunDate) & "', " &
                       "LetSeq='" & Trim(Genid(conID)) & "', " &
                       "LetStatus='I', " &
                       "LetContract='F', " &
                       "UpdateUser='" & cUserID & "', " &
                       "UpdateDate='" & GetSaveDate() & "' " &
                       "WHERE ConID='" & conID & "'"
                Else
                    cSql = "INSERT INTO pCollectionletters (ConID, NotisDate, LetStatus, LetContract, CreateUser, CreateDate) VALUES (" &
                       "'" & conID & "', '" & SaveDateDBEng(RunDate) & "', 'I', 'F', '" & cUserID & "', '" & GetSaveDate() & "')"
                End If
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                dt1.Dispose()

                ' ตรวจสอบ update ขออนุมัติส่งฟ้อง pLegalContract
                dt1 = modCommon.GetExecuteDataTable1("SELECT * FROM pLegalContract WHERE ConID='" & conID & "'")
                If dt1.Rows.Count = 0 Then
                    cSql = "INSERT INTO pLegalContract (ConID, ConDate, Court, ConStatus, SubStatus, ConCIFNo, ConAmount, ConBalance, PeriodAmount, CreateUser, CreateDate, ConPayDate, OutstandingBalance, InterestRate, AccruedInterest, PeriodCost, OverdueDays, DefaultInterest, LoanMonth, Approves) " &
                       "SELECT ConID, '" & SaveDateDBEng(RunDate) & "', '', 'L', SubStatus, ConCIFNo, LoanAmount, LoanBalance, PeriodAmount, '" & cUserID & "', '" & GetSaveDate() & "', LastPayDate, OutstandingBalance, InterestRate, AccruedInterest, PeriodCost, OverdueDays, DefaultInterest, LoanMonth, 'W' " &
                       "FROM pLoanBalance WHERE ConID='" & conID & "'"
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                Else
                    cSql = "UPDATE pLegalContract SET " &
                       "Approves='W', " &
                       "UpdateUser='" & cUserID & "', " &
                       "UpdateDate='" & GetSaveDate() & "' " &
                       "WHERE ConID='" & conID & "'"
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                End If
                dt1.Dispose()

                ' รีเฟรช control หลังบันทึก
                PSControl = "Sue"
                _FindId = conID
                pcontrol()
            End If
        Next

        MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
        RefreshListView()
    End Sub

    Private Sub btnSueSendmail_Click(sender As Object, e As EventArgs) Handles btnSueSendmail.Click
        mailStatus = "R"
        CIFNAme()
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find CIFContract"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtConID.Text = frm.ConID
            RefreshListView()
        End If
    End Sub
End Class