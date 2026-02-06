Public Class FrmExpense
    Private Sub FrmExpense_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        RefreshListView()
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
        Me.btnList.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDel.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.PanelH2.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        RefreshListView()
        InitScreen()
    End Sub
    Private Sub InitScreen()
        txtID.Text = ""
        txtName.Text = ""
        txtID.Enabled = True
    End Sub
    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        RefreshListView()
    End Sub
    Private Sub RefreshListView()

        If txtID.Text <> "" Then
            cSql = "select ExpenseID,ExpenseName from mExpense where ExpenseID='" & Trim(txtID.Text) & "' Order By ExpenseID "
        ElseIf txtName.Text <> "" Then
            cSql = "select ExpenseID,ExpenseName from mExpense where ExpenseName='" & Trim(txtName.Text) & "' Order By ExpenseID "
        Else
            cSql = "select ExpenseID,ExpenseName from mExpense Order By ExpenseID "
        End If
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgv.DataSource = dt1
        Modify()
        dt1.Dispose()
    End Sub
    Private Sub Modify()
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(0).HeaderText = "รหัสค่าใช้จ่าย"
        dgv.Columns(0).Width = 110
        dgv.Columns(0).Frozen = True
        dgv.Columns(1).HeaderText = "คำอธิบาย"
        dgv.Columns(1).Width = 400

    End Sub
    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(txtID.Text) = "" Then Exit Sub
        cSql = "select * from mExpense Where ExpenseID  ='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "delete mExpense Where ExpenseID ='" & Trim(txtID.Text) & "' "
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                If cErrMsg = "" Then
                    MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                    InitScreen()
                    RefreshListView()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If
            End If
        End If
        dt1.Dispose()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Trim(txtID.Text) = "" Then
            MsgBox("กรุณากรอก รหัส", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If

        If Trim(txtName.Text) = "" Then
            MsgBox("กรุณากรอก คำอธิบาย", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If

        cSql = "select * from mExpense Where ExpenseID ='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "insert into mExpense (ExpenseID, ExpenseName) " &
                   "values ('" & Trim(txtID.Text) & "','" & Trim(txtName.Text) & "') "
        Else
            cSql = "update mExpense set ExpenseName='" & Trim(txtName.Text) & "' where " &
                   " ExpenseID='" & Trim(txtID.Text) & "'  "
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        dt1.Dispose()
        'cSql = ""

        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            InitScreen()
            RefreshListView()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgv.CurrentRow.Index
        txtID.Enabled = False
        txtID.Text = dgv.Rows(r).Cells(0).Value.ToString
        txtName.Text = dgv.Rows(r).Cells(1).Value.ToString

    End Sub

    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtName.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
            txtID.Focus()
            btnsave_Click(Nothing, Nothing)
        End If
    End Sub
End Class