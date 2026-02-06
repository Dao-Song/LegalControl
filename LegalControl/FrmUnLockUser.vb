Public Class FrmUnLockUser

    Private Sub FrmUnLockUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshListView()
    End Sub

    Private Sub RefreshListView()
        cSql = " SELECT UserName,case UserStatus when 'A' then 'Active' when 'I' then 'InActive' end as Status"
        cSql &= " FROM mUser WHERE FlagIU='" & Trim("Y") & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        dgvShow.DataSource = dt2
        modify()

    End Sub
    Sub modify()
        dgvShow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvShow.Columns(0).HeaderText = "ชื่อผู้ใช้งาน"
        dgvShow.Columns(0).Width = 100
        dgvShow.Columns(0).Frozen = True
        dgvShow.Columns(1).HeaderText = "สถานะ"
        dgvShow.Columns(1).Width = 120

    End Sub

    Private Sub dgvShow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvShow.CellClick
        Dim r As Integer = dgvShow.CurrentRow.Index
        txtUsername.Text = dgvShow.Rows(r).Cells(0).Value.ToString
    End Sub

    Private Sub btnUnLock_Click(sender As Object, e As EventArgs) Handles btnUnLock.Click
        cSql = " UPDATE mUser SET FlagIU='" & Trim("N") & "'"
        cSql &= " WHERE UserName='" & Trim(txtUsername.Text) & "'"
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("แก้ไขข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            RefreshListView()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
        Close()

    End Sub

    Private Sub txtUsername_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsername.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnUnLock_Click(Nothing, Nothing)
        End If
    End Sub
End Class