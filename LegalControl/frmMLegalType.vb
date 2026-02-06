Public Class frmMLegalType

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        InitScreen()
    End Sub

    Private Sub InitScreen()
        txtID.Text = ""
        txtName.Text = ""
        txtID.Enabled = True
    End Sub

    Private Sub frmMLegalType_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        If cUserLevel = "A" Then
            btnDel.Enabled = True
        Else
            btnDel.Enabled = False
        End If
        lvData.View = View.Details
        lvData.GridLines = True
        lvData.FullRowSelect = True
        lvData.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvData.Columns.Add("", 5, HorizontalAlignment.Left)
        lvData.Columns.Add("รหัส", 90, HorizontalAlignment.Left)
        lvData.Columns.Add("คำอธิบาย", 440, HorizontalAlignment.Left)
        lvData.Columns(0).DisplayIndex = lvData.Columns.Count - 3
        'lvData.FocusedItem.BackColor = Color.Aquamarine
        RefreshListView()
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        'ForceDataGridViewFont(Me.dgvshow, fTH)

        Me.lblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.lvData.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.btnNew.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnList.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDel.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExit.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.Panel4.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub RefreshListView()
        lvData.Items.Clear()
        cSql = "select * from mLegalType  order by LgTypeID "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(3) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("LgTypeID")
            str(2) = dt1.Rows(i).Item("LgTypeName")
            itm = New ListViewItem(str)
            lvData.Items.Add(itm)
            'If i Mod 2 = 1 Then lvData.FocusedItem.BackColor = Color.Salmon
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        RefreshListView()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim SNo As Integer = 0
        Dim SRec As String = ""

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

        cSql = "select * from mLegalType Where LgTypeID ='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "insert into mLegalType (LgTypeID, LgTypeName) " & _
                   "values ('" & Trim(txtID.Text) & "','" & Trim(txtName.Text) & "') "
        Else
            cSql = "update mLegalType set LgTypeName='" & Trim(txtName.Text) & "' where " & _
                   "LgTypeID='" & Trim(txtID.Text) & "'  "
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
        cSql = "select * from mLegalType Where LgTypeID ='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "delete mLegalType Where LgTypeID ='" & Trim(txtID.Text) & "' "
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
        If Trim(txtID.Text) = "" Then Exit Sub
        cSql = "select * from mLegalType Where LgTypeID ='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtName.Text = dt1.Rows(0).Item("LgTypeName")
        End If
        dt1.Dispose()
    End Sub

    Private Sub lvData_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvData.SelectedIndexChanged
        If cUserID = "admin" And cUserID = "ispm" Then
            btnDel.Enabled = True
        Else
            btnDel.Enabled = False
        End If
        txtID.Text = lvData.FocusedItem.SubItems(1).Text()
        txtName.Text = lvData.FocusedItem.SubItems(2).Text()
        txtID.Enabled = False
    End Sub

    'Private Sub dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellClick
    '    txtID.Text = dgv.Rows(e.RowIndex).Cells(1).Value
    '    txtName.Text = dgv.Rows(e.RowIndex).Cells(2).Value
    '    txtID.Enabled = False

    'End Sub
End Class