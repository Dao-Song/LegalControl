Public Class FrmLegalResult
    Private Sub FrmLegalResult_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        RefreshListView()
        showStatus()
        showType()
        InitScreen()
        selectNoMax()
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvShow, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.lblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)

        Me.dgvShow.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvShow.ColumnHeadersHeight = 26
        Me.dgvShow.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvShow.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvShow.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvShow.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvShow.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnNew.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnList.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDel.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.Panel4.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Me.lblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        RefreshListView()
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        RefreshListView()
        showStatus()
        InitScreen()
        selectNoMax()
    End Sub
    Private Sub showType()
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
    Private Sub RefreshListView()
        cSql = " SELECT r.LgTypeId, t.LgTypeId+' : '+t.LgTypeName as TypeName"
        cSql &= " ,r.LgFlowID, r.LgFlowID+' : '+s.LgFlowName as FlowName"
        cSql &= " , r.LgresultId, r.LgresultDetail"
        cSql &= " From mLegalResult AS r LEFT OUTER JOIN mLegalStep AS s ON r.LgFlowID = s.LgFlowID "
        cSql &= " LEFT OUTER JOIN mLegalType as t ON r.LgTypeId = t.LgTypeID"
        cSql &= " order by r.LgTypeId "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvShow.DataSource = dt1
        modify()
    End Sub
    Sub modify()
        dgvShow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvShow.Columns(0).Visible = False
        dgvShow.Columns(1).HeaderText = "ประเภทการดำเนินการ"
        dgvShow.Columns(1).Width = 300
        dgvShow.Columns(2).Visible = False
        dgvShow.Columns(3).HeaderText = "ขั้นตอน"
        dgvShow.Columns(3).Width = 300
        dgvShow.Columns(4).HeaderText = "รหัสผลของขั้นตอน"
        dgvShow.Columns(4).Width = 150
        dgvShow.Columns(5).HeaderText = "คำอธิบาย"
        dgvShow.Columns(5).Width = 300
    End Sub


    Private Sub InitScreen()
        txtID.Text = ""
        txtName.Text = ""
        cboType.SelectedIndex = 0
        cboStep.SelectedIndex = 0
        txtID.Enabled = True
        cboStep.Enabled = True
        cboType.Enabled = True
    End Sub
    Private Sub showStatus()
        cSql = "select  LgFlowID,LgFlowID + ' : ' + LgFlowName as LgN"
        cSql &= " from mLegalStep " 'order by abs(LgFlowID) asc"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt2.NewRow()
        row(0) = ""
        row(1) = ""
        dt2.Rows.InsertAt(row, 0)
        cboStep.DataSource = dt2
        cboStep.ValueMember = "LgFlowID"
        cboStep.DisplayMember = "LgN"
        cboStep.SelectedIndex = 0
    End Sub
    Private Sub selectNoMax()
        cSql = "Select Max(CONVERT(INT,(LgresultId))) as No from mLegalResult "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            lblMax.Text = "รหัสล่าสุดคือ " & chkDBNull(dt1.Rows(0).Item("NO"))
        End If
        dt1.Dispose()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim SNo As Integer = 0
        Dim SRec As String = ""

        If Trim(txtID.Text) = "" Then
            MsgBox("กรุณากรอก รหัส", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If

        If Trim(cboStep.Text) = "" Then
            MsgBox("กรุณาเลือกขั้นตอน", MsgBoxStyle.Information)
            cboStep.Focus()
            Exit Sub
        End If

        If Trim(txtName.Text) = "" Then
            MsgBox("กรุณากรอก คำอธิบาย", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If

        cSql = "select * from mLegalResult Where LgresultId ='" & Trim(txtID.Text) & "'"
        'And LgTypeId ='" & Trim(cboType.SelectedValue) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "insert into mLegalResult (LgresultId,LgTypeId,LgFlowID, LgresultDetail) " &
                   "values ('" & Trim(txtID.Text) & "','" & Trim(cboType.SelectedValue) & "','" & Trim(cboStep.SelectedValue) & "','" & Trim(txtName.Text) & "') "
        Else
            If MessageBox.Show("คุณต้องการแก้ไขข้อมูลใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
                cSql = "update mLegalResult set LgresultDetail='" & Trim(txtName.Text) & "',LgFlowID ='" & Trim(cboStep.SelectedValue) & "'   " &
                   " ,LgTypeId ='" & Trim(cboType.SelectedValue) & "' where LgresultId='" & Trim(txtID.Text) & "' "
            Else
                Exit Sub
            End If
        End If
        dt1.Dispose()
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            RefreshListView()
            showStatus()
            InitScreen()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(txtID.Text) = "" Then Exit Sub
        cSql = "select * from mLegalResult Where LgresultId ='" & Trim(txtID.Text) & "' and LgFlowID ='" & Trim(cboStep.SelectedValue) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "delete mLegalResult Where LgresultId ='" & Trim(txtID.Text) & "' and LgFlowID ='" & Trim(cboStep.SelectedValue) & "' "
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                If cErrMsg = "" Then
                    MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                    RefreshListView()
                    showStatus()
                    InitScreen()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If
            End If
        End If
        dt1.Dispose()
    End Sub
    Private Sub dgvShowShow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvShow.CellClick
        Dim r As Integer = dgvShow.CurrentRow.Index
        cboStep.SelectedValue = dgvShow.Rows(r).Cells(2).Value.ToString
        cboType.SelectedValue = chkDBNull(dgvShow.Rows(r).Cells(0).Value.ToString)
        txtID.Text = dgvShow.Rows(r).Cells(4).Value.ToString
        txtName.Text = dgvShow.Rows(r).Cells(5).Value.ToString
        'txtID.Enabled = False
        'cboStep.Enabled = False
        'cboType.Enabled = False
    End Sub

    Private Sub cboStep_KeyDown(sender As Object, e As KeyEventArgs) Handles cboStep.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSave_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtName.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSave_Click(Nothing, Nothing)
        End If
    End Sub
End Class