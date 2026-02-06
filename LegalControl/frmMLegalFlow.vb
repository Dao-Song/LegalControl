Public Class frmMLegalFlow

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
    Private Sub frmMLegalFlow_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        'If cUserLevel = "U" Then btnDel.Enabled = False
        showType()
        showStep()
        showchangeStep()
        RefreshListView()


    End Sub
    Private Sub LoadFont()

        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgv, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.lblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)

        Me.dgv.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.ColumnHeadersHeight = 26
        Me.dgv.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.btnNew.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnList.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDel.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExit.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.Panel9.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        InitScreen()
        RefreshListView()
    End Sub

    Private Sub InitScreen()
        txtID.Text = ""
        CboStep.SelectedIndex = 0
        CboType.SelectedIndex = 0
        CboStat.SelectedIndex = 0
        lblMax.Text = ""
    End Sub


    'Private Sub modify()
    '    lvData.View = View.Details
    '    lvData.GridLines = True
    '    lvData.FullRowSelect = True
    '    lvData.HeaderStyle = ColumnHeaderStyle.Nonclickable
    '    lvData.Columns.Add("", 5, HorizontalAlignment.Left)
    '    lvData.Columns.Add("รหัสประเภท", 90, HorizontalAlignment.Left)
    '    lvData.Columns.Item(1).Width = 0
    '    lvData.Columns.Add("ประเภทดำเนินการ", 120, HorizontalAlignment.Left)
    '    lvData.Columns.Add("รหัสขั้นตอน", 50, HorizontalAlignment.Left)
    '    lvData.Columns.Item(3).Width = 0
    '    lvData.Columns.Add("ขั้นตอนการดำเนินการ", 200, HorizontalAlignment.Left)
    '    lvData.Columns.Add("ลำดับขั้นตอน", 100, HorizontalAlignment.Left)
    '    lvData.Columns.Add("เปลี่ยนสถานะสัญญาเป็น", 120, HorizontalAlignment.Left)
    '    lvData.Columns.Item(6).Width = 0
    '    lvData.Columns.Add("เปลี่ยนสถานะสัญญาเป็น", 200, HorizontalAlignment.Left)
    '    'lvData.FocusedItem.BackColor = Color.Aquamarine
    'End Sub
    Private Sub showType()
        cSql = "select  LgTypeID,LgTypeID + ' : ' + LgTypeName as LyN"
        cSql &= " from mLegalType order by abs(LgTypeID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        CboType.DataSource = dt1
        CboType.ValueMember = "LgTypeID"
        CboType.DisplayMember = "LyN"
        CboType.SelectedIndex = 0
    End Sub
    Private Sub showStep()
        cSql = "select  LgFlowID,LgFlowID + ' : ' + LgFlowName as LFN"
        cSql &= " from mLegalStep " 'order by abs(LgFlowID) asc"
        cSql &= " where LgFlowID not in ('N') ORDER BY abs(LgFlowID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        CboStep.DataSource = dt1
        CboStep.ValueMember = "LgFlowID"
        CboStep.DisplayMember = "LFN"
        CboStep.SelectedIndex = 0

    End Sub
    Private Sub showchangeStep()
        cSql = "select  LgFlowID,LgFlowID + ' : ' + LgFlowName as LFN"
        cSql &= " from mLegalStep " 'order by abs(LgFlowID) asc"
        cSql &= " where LgFlowID not in ('N') ORDER BY abs(LgFlowID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        CboStat.DataSource = dt1
        CboStat.ValueMember = "LgFlowID"
        CboStat.DisplayMember = "LFN"
        CboStat.SelectedIndex = 0
    End Sub

    Private Sub RefreshListView()
        'lvData.Items.Clear()
        cSql = " SELECT F.LgTypeID, F.LgTypeID + ' : ' + T.LgTypeName AS TypeName, F.LgFlowID, F.LgFlowID + ' : ' + S.LgFlowName AS FlowName"
        cSql &= " , F.LgFlowSeq, F.LgNextFlowID, F.LgNextFlowID + ' : ' + N.LgFlowName AS NextName"
        cSql &= " FROM mLegalFlow AS F LEFT OUTER JOIN"
        cSql &= " mLegalStep AS N ON F.LgNextFlowID = N.LgFlowID LEFT OUTER JOIN"
        cSql &= " mLegalStep AS S ON F.LgFlowID = S.LgFlowID LEFT OUTER JOIN"
        cSql &= " mLegalType AS T ON F.LgTypeID = T.LgTypeID"
        cSql &= " Order by ABS(F.LgTypeID) ASC ,F.LgFlowSeq"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgv.DataSource = dt1
        'Dim str(8) As String
        'Dim itm As ListViewItem
        'For i = 0 To dt1.Rows.Count - 1
        '    str(1) = chkDBNull(dt1.Rows(i).Item("LgTypeID"))
        '    str(2) = chkDBNull(dt1.Rows(i).Item("TypeName"))
        '    str(3) = chkDBNull(dt1.Rows(i).Item("LgFlowID"))
        '    str(4) = chkDBNull(dt1.Rows(i).Item("FlowName"))
        '    str(5) = IIf(IsDBNull(dt1.Rows(i).Item("LgFlowSeq")), "", dt1.Rows(i).Item("LgFlowSeq"))
        '    str(6) = IIf(IsDBNull(dt1.Rows(i).Item("LgNextFlowID")), "", dt1.Rows(i).Item("LgNextFlowID"))
        '    str(7) = IIf(IsDBNull(dt1.Rows(i).Item("NextName")), "", dt1.Rows(i).Item("NextName"))
        '    itm = New ListViewItem(str)
        '    lvData.Items.Add(itm)
        '    'If i Mod 2 = 1 Then lvData.FocusedItem.BackColor = Color.Salmon
        '    itm = Nothing
        'Next
        modify()
        dt1.Dispose()
    End Sub
    Sub modify()
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(0).HeaderText = "รหัสประเภท"
        dgv.Columns(0).Width = 100
        dgv.Columns(0).Visible = False
        dgv.Columns(1).HeaderText = "ประเภทดำเนินการ"
        dgv.Columns(1).Width = 300
        dgv.Columns(2).HeaderText = "รหัสขั้นตอน"
        dgv.Columns(2).Width = 80
        dgv.Columns(2).Visible = False
        dgv.Columns(3).HeaderText = "ขั้นตอนการดำเนินการ"
        dgv.Columns(3).Width = 325
        dgv.Columns(4).HeaderText = "ลำดับขั้นตอน"
        dgv.Columns(4).Width = 120
        dgv.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(5).HeaderText = "เปลี่ยนสถานะสัญญาเป็น"
        dgv.Columns(5).Width = 120
        dgv.Columns(5).Visible = False
        dgv.Columns(6).HeaderText = "เปลี่ยนสถานะสัญญาเป็น"
        dgv.Columns(6).Width = 325
        dgv.Columns(6).Visible = False

    End Sub
    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        RefreshListView()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If Trim(CboType.Text) = "" Then
            MsgBox("กรุณาเลือก ประเภท", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If
        If Trim(CboStep.Text) = "" Then
            MsgBox("กรุณาเลือกขั้นตอนการดำเนินการ", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If
        If Trim(txtID.Text) = "" Then
            MsgBox("กรุณากรอก ลำดับขั้นตอน", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If

        'If Trim(CboStat.Text) = "" Then
        '    MsgBox("กรุณาเลือก เปลี่ยนสถานะสัญญาเป็น", MsgBoxStyle.Information)
        '    txtID.Focus()
        '    Exit Sub
        'End If

        cSql = "select * from mLegalFlow Where LgTypeID = '" & Trim(CboType.SelectedValue) & "' and LgFlowID ='" & Trim(CboStep.SelectedValue) & "' "
        cSql &= " and LgFlowSeq='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = " insert into mLegalFlow(LgTypeID,LgFlowID,LgFlowSeq,LgNextFlowID)"
            cSql &= "values("
            cSql &= " '" & Trim(CboType.SelectedValue) & "',"
            cSql &= " '" & Trim(CboStep.SelectedValue) & "',"
            cSql &= " '" & Trim(txtID.Text) & "',"
            cSql &= " '" & Trim(CboStat.SelectedValue) & "'"
            cSql &= ")"
        Else
            cSql &= "update mLegalFlow set"
            cSql &= " LgFlowSeq='" & Trim(txtID.Text) & "',"
            cSql &= " LgNextFlowID='" & Trim(CboStat.SelectedValue) & "' "
            cSql &= " where LgTypeID='" & Trim(CboType.SelectedValue) & "' and LgFlowID='" & Trim(CboStep.SelectedValue) & "' "
            cSql &= "  and LgFlowSeq='" & Trim(txtID.Text) & "' "
        End If
        dt1.Dispose()
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            RefreshListView()
            InitScreen()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(txtID.Text) = "" Then Exit Sub
        cSql = "select * from mLegalFlow Where LgTypeID = '" & Trim(CboType.SelectedValue) & "' and LgFlowID ='" & Trim(CboStep.SelectedValue) & "' "
        cSql &= " and LgFlowSeq='" & Trim(txtID.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "delete mLegalFlow Where LgTypeID = '" & Trim(CboType.SelectedValue) & "' and LgFlowID ='" & Trim(CboStep.SelectedValue) & "' "
                cSql &= " and LgFlowSeq='" & Trim(txtID.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                If cErrMsg = "" Then
                    MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                    RefreshListView()
                    InitScreen()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If
            End If
        End If
        dt1.Dispose()
    End Sub

    Private Sub txtID_LostFocus(sender As Object, e As EventArgs) Handles txtID.LostFocus
        'If Trim(txtID.Text) = "" Then Exit Sub
        'cSql = "select * from mControlFlow Where sysdesc1 = 'LEGAL' And sysdesc2 ='" & Trim(CboType.Text) & "' And sysdesc3 ='" & Trim(txtID.Text) & "'  "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    txtName.Text = dt1.Rows(0).Item("sysvalue4")
        'End If
        'dt1.Dispose()
    End Sub

    'Private Sub lvData_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvData.SelectedIndexChanged
    '    CboType.SelectedValue = lvData.FocusedItem.SubItems(1).Text()
    '    CboStep.SelectedValue = lvData.FocusedItem.SubItems(3).Text()
    '    txtID.Text = lvData.FocusedItem.SubItems(5).Text()
    '    CboStat.SelectedValue = lvData.FocusedItem.SubItems(6).Text()
    'End Sub



    Private Sub dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellClick
        If e.RowIndex = -1 Then Exit Sub
        CboType.SelectedValue = dgv.Rows(e.RowIndex).Cells(0).Value
        CboStep.SelectedValue = dgv.Rows(e.RowIndex).Cells(2).Value
        txtID.Text = dgv.Rows(e.RowIndex).Cells(4).Value
        CboStat.SelectedValue = dgv.Rows(e.RowIndex).Cells(5).Value
    End Sub

    Private Sub CboStat_KeyDown(sender As Object, e As KeyEventArgs) Handles CboStat.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
            CboType.Focus()
            btnSave_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub CboType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CboType.SelectedIndexChanged
        selectNoMax()
    End Sub
    Private Sub selectNoMax()

        If CboType.SelectedIndex > 0 Then

            cSql = "SELECT MAX(LgFlowSeq) AS MaxNo FROM mLegalFlow " &
                   "WHERE LgTypeID = '" & Trim(CboType.SelectedValue) & "'"

            dt1 = modCommon.GetExecuteDataTable1(cSql)

            If dt1.Rows.Count > 0 Then

                Dim maxNo As Integer = 0

                If Not IsDBNull(dt1.Rows(0)("MaxNo")) AndAlso dt1.Rows(0)("MaxNo").ToString() <> "" Then
                    maxNo = CInt(dt1.Rows(0)("MaxNo"))
                End If

                lblMax.Text = "ลำดับล่าสุดคือ " & maxNo
                txtID.Text = (maxNo + 1).ToString()

            Else
                lblMax.Text = "ลำดับล่าสุดคือ 0"
                txtID.Text = "1"
            End If

            dt1.Dispose()

        End If

    End Sub

End Class