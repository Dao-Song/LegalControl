Public Class FrmExpenseDetail
    Public stepcourt As String
    Public stepstatus As String
    Public Ecourt As String
    Public Estatus As String
    Public GConID As String
    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub

    Private Sub FrmExpenseDetail_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        RefreshListView()
        GConID = txtconid.Text
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgv, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)

        Me.dgv.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.ColumnHeadersHeight = 26
        Me.dgv.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnNew.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.TableLayoutPanel1.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDel.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.PanelH2.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.TableLayoutPanel3.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub btnlistExpense_Click(sender As Object, e As EventArgs) Handles btnlistExpense.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Expense"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtID.Text = frm.FindId
            txtName.Text = frm.FindName
        End If
    End Sub

    Private Sub txtBalance_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtWithdraw.KeyPress, txtBalance.KeyPress, txtAmount.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("สามารถกรอกได้แค่ตัวเลข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub
    Private Sub ttxtAmount_LostFocus(sender As Object, e As EventArgs) Handles txtWithdraw.LostFocus, txtBalance.LostFocus, txtAmount.LostFocus
        txtAmount.Text = ShowNumber(txtAmount.Text)
        txtWithdraw.Text = ShowNumber(txtWithdraw.Text)
        txtBalance.Text = ShowNumber(txtBalance.Text)
    End Sub

    Private Sub txtBalance_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBalance.KeyDown

    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click

        If Trim(mskTranDate.Text.Replace("/", "")) = "" Then
            MsgBox("กรุณากรอกวันที่ทำรายการ อีกครั้ง", MsgBoxStyle.Information)
            mskTranDate.Focus()
            Exit Sub
        End If
        If chk_Date(mskTranDate.Text) = 1 Then
            MsgBox("กรุณาตรวจสอบ วันที่ทำรายการ อีกครั้ง", MsgBoxStyle.Information)
            mskTranDate.Focus()
            Exit Sub
        End If

        If Trim(txtID.Text) = "" Then
            MsgBox("กรุณากรอก รหัสค่าใชช้จ่าย", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If

        If Trim(txtName.Text) = "" Then
            MsgBox("กรุณากรอก คำอธิบาย", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If
        cSql = "select * from pLegalExpense"
        cSql &= " where ConId='" & Trim(txtconid.Text) & "' and ExpDate='" & SaveDateDBEng(Trim(mskTranDate.Text)) & "'  "
        cSql &= " and ExpCourt='" & Trim(stepcourt) & "' and ExpStep='" & Trim(stepstatus) & "' "
        cSql &= " and ExpID='" & Trim(txtID.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "insert into pLegalExpense (ConId,ExpDate,ExpCourt,ExpStep,ExpId,ExpDetail,ExpAmount,ExpWithdraw,ExpBalance,ExpFlag,CreateUser,CreateDate ) "
            cSql &= " VALUES ('" & Trim(txtconid.Text) & "',"
            cSql &= "'" & SaveDateDBEng(Trim(mskTranDate.Text)) & "',"
            cSql &= "'" & Trim(stepcourt) & "',"
            cSql &= "'" & Trim(stepstatus) & "',"
            cSql &= " " & Trim(txtID.Text) & ","
            cSql &= "'" & Trim(txtName.Text) & "',"
            cSql &= "'" & ChkNumber(Trim(txtAmount.Text)) & "',"
            cSql &= "'" & ChkNumber(Trim(txtWithdraw.Text)) & "',"
            cSql &= "'" & ChkNumber(Trim(txtBalance.Text)) & "',"
            If ChkDebt.Checked = True Then
                cSql &= "'" & Trim("1") & "',"
            Else
                cSql &= "'" & Trim("0") & "',"
            End If
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(GetSaveDate()) & "'"
            cSql &= ")"

        Else
            cSql = "update pLegalExpense set "
            cSql &= " ExpAmount='" & ChkNumber(Trim(txtAmount.Text)) & "',"
            cSql &= " ExpWithdraw='" & ChkNumber(Trim(txtWithdraw.Text)) & "',"
            cSql &= " ExpBalance='" & ChkNumber(Trim(txtBalance.Text)) & "',"
            If ChkDebt.Checked = True Then
                cSql &= " ExpFlag='" & Trim("1") & "',"
            Else
                cSql &= " ExpFlag='" & Trim("0") & "',"
            End If
            cSql &= " UpdateUser='" & Trim(cUserID) & "',"
            cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
            cSql &= " where ConId='" & Trim(txtconid.Text) & "' and ExpDate='" & SaveDateDBEng(Trim(mskTranDate.Text)) & "'  "
            cSql &= " and ExpCourt='" & Trim(Ecourt) & "' and ExpStep='" & Trim(Estatus) & "' "
            cSql &= " and ExpID='" & Trim(txtID.Text) & "'"
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        dt1.Dispose()
        'cSql = ""

        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            RefreshListView()
            InitScreen()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If

    End Sub
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        InitScreen()
        RefreshListView()
        GConID = txtconid.Text
    End Sub
    Private Sub InitScreen()
        txtID.Text = ""
        txtName.Text = ""
        ChkDebt.Checked = False
        txtAmount.Text = ""
        txtWithdraw.Text = ""
        txtBalance.Text = ""
        mskTranDate.Text = ""
        txtconid.Enabled = True
        mskTranDate.Enabled = True
        txtID.Enabled = True
        btnlistExpense.Enabled = True
        txtName.Enabled = True
    End Sub
    Private Sub RefreshListView()

        If txtconid.Text <> "" Then
            cSql = "select ConId"
            cSql &= ",CONVERT(VARCHAR(10), DATEADD(yyyy,+543,ExpDate), 103) as ExpDate"
            cSql &= " ,ExpCourt,LgTypeName,ExpStep,LgFlowName,ExpId,ExpDetail,ExpAmount,ExpWithdraw,ExpBalance,ExpFlag"
            cSql &= " from pLegalExpense "
            cSql &= " LEFT OUTER JOIN mLegalStep ON pLegalExpense.ExpStep = mLegalStep.LgFlowID "
            cSql &= " LEFT OUTER JOIN mLegalType ON pLegalExpense.ExpCourt = mLegalType.LgTypeID"
            cSql &= " where ConId='" & Trim(txtconid.Text) & "' Order By ConId "
        ElseIf txtName.Text <> "" Then
            cSql = "select ConId "
            cSql &= ",CONVERT(VARCHAR(10), DATEADD(yyyy,+543,ExpDate), 103) as ExpDate"
            cSql &= " ,ExpCourt,LgTypeName,ExpStep,LgFlowName,ExpId,ExpDetail,ExpAmount,ExpWithdraw,ExpBalance,ExpFlag"
            cSql &= " from pLegalExpense "
            cSql &= " LEFT OUTER JOIN mLegalStep ON pLegalExpense.ExpStep = mLegalStep.LgFlowID "
            cSql &= " LEFT OUTER JOIN mLegalType ON pLegalExpense.ExpCourt = mLegalType.LgTypeID"
            cSql &= " where ExpDetail='" & Trim(txtName.Text) & "' Order By ConId "
        Else
            cSql = "select ConId "
            cSql &= ",CONVERT(VARCHAR(10), DATEADD(yyyy,+543,ExpDate), 103) as ExpDate"
            cSql &= " ,ExpCourt,LgTypeName,ExpStep,LgFlowName,ExpId,ExpDetail,ExpAmount,ExpWithdraw,ExpBalance,ExpFlag"
            cSql &= " from pLegalExpense "
            cSql &= " LEFT OUTER JOIN mLegalStep ON pLegalExpense.ExpStep = mLegalStep.LgFlowID "
            cSql &= " LEFT OUTER JOIN mLegalType ON pLegalExpense.ExpCourt = mLegalType.LgTypeID"
            cSql &= " Order By ConId "
        End If
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgv.DataSource = dt1
        Modify()
        CalculateNet()
        dt1.Dispose()
    End Sub
    Private Sub Modify()
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(0).HeaderText = "เลขที่สัญญา"
        dgv.Columns(0).Width = 110
        dgv.Columns(0).Frozen = True
        dgv.Columns(1).HeaderText = "วันที่ทำรายการ"
        dgv.Columns(1).Width = 110
        dgv.Columns(1).Frozen = True
        dgv.Columns(2).Visible = False 'idcourt
        dgv.Columns(3).HeaderText = "ประเภทดำเนินการ"
        dgv.Columns(3).Width = 130
        dgv.Columns(4).Visible = False 'idstep
        dgv.Columns(5).HeaderText = "ขั้นตอนดำเนินการ"
        dgv.Columns(5).Width = 140
        dgv.Columns(6).Visible = False 'idExpense
        dgv.Columns(7).HeaderText = "ค่าใช้จ่าย"
        dgv.Columns(7).Width = 130
        dgv.Columns(8).HeaderText = "จำนวนเงิน"
        dgv.Columns(8).Width = 130
        dgv.Columns(8).DefaultCellStyle.Format = "N2"
        dgv.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(9).HeaderText = "ยอดเงินที่เบิก"
        dgv.Columns(9).Width = 130
        dgv.Columns(9).DefaultCellStyle.Format = "N2"
        dgv.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(10).HeaderText = "ยอดคงเหลือ"
        dgv.Columns(10).Width = 130
        dgv.Columns(10).DefaultCellStyle.Format = "N2"
        dgv.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(11).Visible = False 'เรียกเก็บจากลูกหนี้
    End Sub

    Private Sub dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellClick
        Dim r As Integer = dgv.CurrentRow.Index
        txtconid.Enabled = False
        mskTranDate.Enabled = False
        txtID.Enabled = False
        btnlistExpense.Enabled = False
        txtName.Enabled = False
        txtconid.Text = dgv.Rows(r).Cells(0).Value.ToString
        mskTranDate.Text = dgv.Rows(r).Cells(1).Value.ToString
        Ecourt = Trim(dgv.Rows(r).Cells(2).Value.ToString)
        Estatus = Trim(dgv.Rows(r).Cells(4).Value.ToString)
        txtID.Text = Trim(dgv.Rows(r).Cells(6).Value.ToString)
        txtName.Text = Trim(dgv.Rows(r).Cells(7).Value.ToString)
        txtAmount.Text = ShowNumber(dgv.Rows(r).Cells(8).Value.ToString)
        txtWithdraw.Text = ShowNumber(dgv.Rows(r).Cells(9).Value.ToString)
        txtBalance.Text = ShowNumber(dgv.Rows(r).Cells(10).Value.ToString)

        If Trim(dgv.Rows(r).Cells(11).Value.ToString) = "1" Then
            ChkDebt.Checked = True
        Else
            ChkDebt.Checked = False
        End If
    End Sub

    Private Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged
        cal()
    End Sub

    Private Sub txtWithdraw_TextChanged(sender As Object, e As EventArgs) Handles txtWithdraw.TextChanged
        cal()
    End Sub

    Private Sub txtBalance_TextChanged(sender As Object, e As EventArgs) Handles txtBalance.TextChanged
        cal()
    End Sub
    Sub cal()
        If txtAmount.Text <> "" And txtAmount.Text <> "" And IsNumeric(txtWithdraw.Text) And IsNumeric(txtWithdraw.Text) Then
            txtBalance.Text = (ChkNumber(txtAmount.Text) - ChkNumber(txtWithdraw.Text)).ToString("#,##0.00")
        End If
    End Sub

    Private Sub CalculateNet()
        Dim i As Integer = 0
        Dim sumAmount As Double = 0
        Dim sumWithdraw As Double = 0
        Dim sumBalance As Double = 0
        For i = 0 To dgv.Rows.Count - 1
            sumAmount += ChkNumber(dgv.Rows(i).Cells(8).Value.ToString)
            sumWithdraw += ChkNumber(dgv.Rows(i).Cells(9).Value.ToString)
            sumBalance += ChkNumber(dgv.Rows(i).Cells(10).Value.ToString)
        Next
        lblSumAmount.Text = ShowNumber(sumAmount)
        lblWithdraw.Text = ShowNumber(sumWithdraw)
        lblBalance.Text = ShowNumber(sumBalance)
    End Sub

    Private Sub txtWithdraw_KeyDown(sender As Object, e As KeyEventArgs) Handles txtWithdraw.KeyDown

    End Sub


    Private Sub txtBalance_KeyDown_1(sender As Object, e As KeyEventArgs) Handles txtWithdraw.KeyDown, txtBalance.KeyDown, txtAmount.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If

    End Sub

    Private Sub btnOpen_Click(sender As Object, e As EventArgs) Handles btnOpen.Click
        If FrmOpenFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmOpenFile.constatus = "E"
            FrmOpenFile.concourt = "E"
            FrmOpenFile.conid = txtconid.Text
            FrmUploadFile.conRemark = "ค่าใช้จ่าย"
            FrmOpenFile.Show()
        End If
    End Sub

    Private Sub btnUploadfile_Click(sender As Object, e As EventArgs) Handles btnUploadfile.Click
        If FrmUploadFile.Visible = True Then
            MessageBox.Show("ฟอร์มเปิดใช้งานอยู่", "Information", 0, MessageBoxIcon.Information)
            Exit Sub
        Else
            FrmUploadFile.constatus = "E"
            FrmUploadFile.concourt = "E"
            FrmUploadFile.conid = txtconid.Text
            FrmUploadFile.conRemark = "ค่าใช้จ่าย"
            FrmUploadFile.Show()
        End If
    End Sub
End Class