Public Class frmMDocument

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        InitScreenNew()
    End Sub

    Private Sub InitScreen()
        txtID.Text = ""
        txtName.Text = ""
        'cboTypeID.Text = ""
    End Sub

    Private Sub InitScreenNew()
        txtID.Text = ""
        txtName.Text = ""
        cboTypeID.Text = ""
    End Sub
    Private Sub frmMDocument_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If cUserLevel = "U" Then btnDel.Enabled = False
        Dim cDBTable As String = "mGroup"
        Dim cFieldID As String = "GroupID"
        Dim cFieldName As String = "GroupName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        cboTypeID.DataSource = ds1.Tables(0)
        cboTypeID.ValueMember = cFieldID
        cboTypeID.DisplayMember = cFieldName
        lvData.View = View.Details
        lvData.GridLines = True
        lvData.FullRowSelect = True
        lvData.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvData.Columns.Add("", 5, HorizontalAlignment.Left)
        lvData.Columns.Add("รหัส", 90, HorizontalAlignment.Left)
        lvData.Columns.Add("คำอธิบาย", 200, HorizontalAlignment.Left)
        lvData.Columns.Add("กลุ่มงาน", 150, HorizontalAlignment.Left)
        lvData.Columns(0).DisplayIndex = lvData.Columns.Count - 4
        'lvData.FocusedItem.BackColor = Color.Aquamarine
        'RefreshListView()
    End Sub

    Private Sub RefreshListView()
        lvData.Items.Clear()
        If cboTypeID.SelectedValue = "" Then
            cSql = "select DocID,DocName,GroupName from mGroup as a,mDocument as b " _
            & "where a.GroupID=b.GroupID order by DocID "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            Dim str(4) As String
            Dim itm As ListViewItem
            For i = 0 To dt1.Rows.Count - 1
                str(1) = dt1.Rows(i).Item("DocID")
                str(2) = dt1.Rows(i).Item("DocName")
                str(3) = dt1.Rows(i).Item("GroupName")
                itm = New ListViewItem(str)
                lvData.Items.Add(itm)
                'If i Mod 2 = 1 Then lvData.FocusedItem.BackColor = Color.Salmon
                itm = Nothing
            Next
            dt1.Dispose()
        Else
            cSql = "select DocID,DocName,GroupName from mGroup as a,mDocument as b " _
            & "where a.GroupID=b.GroupID and b.groupID = '" & cboTypeID.SelectedValue & "' order by DocID "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            Dim str(4) As String
            Dim itm As ListViewItem
            For i = 0 To dt1.Rows.Count - 1
                str(1) = dt1.Rows(i).Item("DocID")
                str(2) = dt1.Rows(i).Item("DocName")
                str(3) = dt1.Rows(i).Item("GroupName")
                itm = New ListViewItem(str)
                lvData.Items.Add(itm)
                'If i Mod 2 = 1 Then lvData.FocusedItem.BackColor = Color.Salmon
                itm = Nothing
            Next
            dt1.Dispose()
        End If
        
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        RefreshListView()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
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
        If Trim(cboTypeID.Text) = "" Then
            MsgBox("กรุณาเลือก กลุ่มงาน", MsgBoxStyle.Information)
            cboTypeID.Focus()
            Exit Sub
        End If
        cSql = "select * from mDocument where DocID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "insert into mDocument (DocID,DocName,GroupID) values ('" & Trim(txtID.Text) & "','" _
                & Trim(txtName.Text) & "','" & cboTypeID.SelectedValue & "') "
        Else
            cSql = "update mDocument set DocName='" & Trim(txtName.Text) & "',GroupID='" & cboTypeID.SelectedValue & "' " _
                & "where DocID='" & Trim(txtID.Text) & "' "
        End If
        dt1.Dispose()
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            InitScreen()
            RefreshListView()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(txtID.Text) = "" Then Exit Sub
        cSql = "select * from mDocument where DocID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "delete mDocument where DocID='" & Trim(txtID.Text) & "' "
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

    Private Sub lvData_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvData.SelectedIndexChanged
        txtID.Text = lvData.FocusedItem.SubItems(1).Text()
        txtName.Text = lvData.FocusedItem.SubItems(2).Text()
        cboTypeID.Text = lvData.FocusedItem.SubItems(3).Text()
    End Sub

    Private Sub txtID_LostFocus(sender As Object, e As EventArgs) Handles txtID.LostFocus
        If Trim(txtID.Text) = "" Then Exit Sub
        cSql = "select DocName,GroupName from mGroup as a,mDocument as b " _
            & "where a.GroupID=b.GroupID and DocID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtName.Text = dt1.Rows(0).Item("DocName")
            cboTypeID.Text = dt1.Rows(0).Item("GroupName")
        End If
        dt1.Dispose()
    End Sub
End Class