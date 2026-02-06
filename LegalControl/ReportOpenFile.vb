Public Class ReportOpenFile
    Dim fTH As New Font(pfTH.Families(0), 14, FontStyle.Bold)
    Dim fAn As New Font(pfTH.Families(0), 14, FontStyle.Bold)

    Public conid As String = ""
    Public constatus As String = ""
    Public ConfileID As String
    Public conRemark As String = ""
    Public concourt As String = ""
    Dim fileid As String = ""
    Dim fileName As String = ""
    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub
    Private Sub ReportOpenFile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        RefreshListViewfile()
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvfile, fTH)
        Me.LblMenu.Font = fAn
        Me.dgvfile.DefaultCellStyle.Font = fTH
        Me.dgvfile.ColumnHeadersHeight = 26
        Me.dgvfile.ColumnHeadersDefaultCellStyle.Font = fTH
        Me.dgvfile.RowsDefaultCellStyle.Font = fTH
        Me.dgvfile.RowHeadersDefaultCellStyle.Font = fTH
        Me.dgvfile.Font = fTH
        Me.Panel2.Font = fTH
        Me.btnSearch.Font = fTH
        Me.btnclose.Font = fTH
        Me.btnReset.Font = fTH
    End Sub
    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find fileCon"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtCIFNo.Text = frm.FindId
            txtCustName.Text = frm.FindName
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If rdoLetter.Checked = False And rdopic.Checked = False And rdofile.Checked = False And rdoAll.Checked = False And rdoExcel.Checked = False Then
            MsgBox("กรุณาเลือก ออกจดหมายเตือน รูปหรือไฟล์", MsgBoxStyle.Information)
            Exit Sub
        End If
        'If txtCIFNo.Text = "" Then
        '    MsgBox("กรุณาเลือกเลขที่สัญญา ", MsgBoxStyle.Information)
        '    txtCIFNo.Focus()
        '    Exit Sub
        'End If
        Dim location As Integer = InStr(txtCIFNo.Text, "/")
        If location <> 0 Then
            ConfileID = txtCIFNo.Text.Replace("/", "")
        Else
            ConfileID = txtCIFNo.Text
        End If
        RefreshListViewfile()
    End Sub
    Private Sub dgvfile_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvfile.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvfile.CurrentRow.Index
        fileid = dgvfile.Rows(r).Cells(0).Value.ToString
        fileName = dgvfile.Rows(r).Cells(4).Value.ToString
        ConfileID = dgvfile.Rows(r).Cells(1).Value.ToString
        If fileName = "" Then
            MessageBox.Show("กรุณาเลือกรายการที่ต้องการเปิดไฟล์", "ยืนยัน", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If e.ColumnIndex = 7 Then
            If MessageBox.Show("คุณต้องการเปิดไฟล์ข้อมูลใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Dim grid = DirectCast(sender, DataGridView)
                If grid.Columns(e.ColumnIndex).Name = "openfile" Then
                    If System.IO.File.Exists(openFileDoc & "/" & ConfileID & "/" & fileName) = False Then
                        MessageBox.Show("ไม่พบไฟล์ กรุณาเลือกรายการใหม่", "ยืนยัน", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                End If
                Dim filepath As String
                filepath = openFileDoc & "/" & ConfileID & "/" & fileName
                If FileInUse(filepath) = True Then
                    MsgBox("ไฟล์เปิดใช้งานอยู่", MsgBoxStyle.Information)
                    'Exit Sub
                    Process.Start(IO.Path.Combine(openFileDoc & "/" & ConfileID & "/", fileName))
                Else
                    Process.Start(IO.Path.Combine(openFileDoc & "/" & ConfileID & "/", fileName))
                End If

            End If

        End If
        If e.ColumnIndex = 8 Then
            If MessageBox.Show("คุณต้องการลบไฟล์ข้อมูลใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Dim grid = DirectCast(sender, DataGridView)
                If grid.Columns(e.ColumnIndex).Name = "Deletefile" Then
                    If System.IO.File.Exists(openFileDoc & "/" & ConfileID & "/" & fileName) = False Then
                        MessageBox.Show("ไม่พบไฟล์ กรุณาเลือกรายการใหม่", "ยืนยัน", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                    cSql = "select * from pLegalFile Where fileId='" & Trim(fileid) & "' and fileCon ='" & Trim(ConfileID) & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count = 0 Then
                        MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
                    Else
                        If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                            'ลบไฟล์
                            Dim fpath As String
                            fpath = openFileDoc & "/" & ConfileID & "/" & fileName
                            If System.IO.File.Exists(fpath) Then
                                System.IO.File.Delete(fpath)
                            End If

                            cSql = "delete pLegalFile Where fileId='" & Trim(fileid) & "' and fileCon ='" & Trim(ConfileID) & "' "
                            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                            If cErrMsg = "" Then
                                MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                                RefreshListViewfile()
                            Else
                                MsgBox(cErrMsg, MsgBoxStyle.Critical)
                            End If
                        End If
                    End If
                    dt1.Dispose()
                End If
            End If

        End If
    End Sub
    Private Sub RefreshListViewfile()
        dgvfile.DataSource = Nothing
        dgvfile.Refresh()
        dgvfile.Columns.Clear()

        cSql = " SELECT fileId"
        cSql &= " ,fileCon"
        cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,fileDate), 103) as fileDate"
        cSql &= " ,fileStatus,filenames,Remark,fileFlag From pLegalFile "

        If txtCIFNo.Text <> "" Then
            cSql &= " WHERE fileConId='" & Trim(txtCIFNo.Text) & "'"
        End If
        If txtfileName.Text <> "" Then
            If cSql.Contains("WHERE") Then
                cSql &= " and filenames like '%" & txtfileName.Text & "%' "
            Else
                cSql &= " WHERE filenames like '%" & txtfileName.Text & "%' "
            End If
        End If
        If rdoLetter.Checked = True Then
            If cSql.Contains("WHERE") Then
                cSql &= " and fileFlag='L' "
            Else
                cSql &= " WHERE fileFlag='L' "
            End If

        End If
        If rdopic.Checked = True Then
            If cSql.Contains("WHERE") Then
                cSql &= " and fileFlag='P' "
            Else
                cSql &= " WHERE fileFlag='P' "
            End If

        End If
        If rdofile.Checked = True Then
            If cSql.Contains("WHERE") Then
                cSql &= " and fileFlag='F' "
            Else
                cSql &= " WHERE fileFlag='F' "
            End If

        End If
        If rdoExcel.Checked = True Then
            If cSql.Contains("WHERE") Then
                cSql &= " and fileFlag='E' "
            Else
                cSql &= " WHERE fileFlag='E' "
            End If

        End If

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MessageBox.Show("ไม่พบข้อมูล กรุณาเลือกรายการใหม่", "ยืนยัน", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        dgvfile.DataSource = dt1
        dgvfile.AutoGenerateColumns = True
        dgvfile.DataSource = dt1
        dgvfile.ClearSelection()
        modifyfile()
        dgvfile.AutoGenerateColumns = False

        Dim imgedit As New DataGridViewImageColumn()
        imgedit.HeaderText = "เปิดไฟล์"
        imgedit.Width = 70
        imgedit.Name = "openfile"
        imgedit.Image = My.Resources.folder
        'imgedit.UseColumnTextForButtonValue = True
        dgvfile.Columns.Insert(7, imgedit)
        imgedit = New DataGridViewImageColumn()
        imgedit.HeaderText = "ลบไฟล์"
        imgedit.Width = 70
        imgedit.Name = "Deletefile"
        imgedit.Image = My.Resources.delete__1_
        'imgedit.UseColumnTextForButtonValue = True
        dgvfile.Columns.Insert(8, imgedit)

    End Sub

    Sub modifyfile()
        dgvfile.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvfile.Columns(0).HeaderText = "รหัสไฟล์"
        dgvfile.Columns(0).Width = 110
        dgvfile.Columns(0).Visible = False
        dgvfile.Columns(1).HeaderText = "เลขที่สัญญา"
        dgvfile.Columns(1).Width = 100
        dgvfile.Columns(1).Visible = False
        dgvfile.Columns(2).HeaderText = "วันที่อัพโหลดไฟล์"
        dgvfile.Columns(2).Width = 135
        dgvfile.Columns(3).Visible = False
        dgvfile.Columns(4).HeaderText = "ชื่อไฟล์"
        dgvfile.Columns(4).Width = 500
        dgvfile.Columns(5).HeaderText = "ยอดที่ได้"
        dgvfile.Columns(5).Width = 100
        dgvfile.Columns(5).Visible = False
        dgvfile.Columns(5).DefaultCellStyle.Format = "N2"
        dgvfile.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvfile.Columns(6).Visible = False


    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        rdoLetter.Checked = False
        rdopic.Checked = False
        rdofile.Checked = False
        rdoAll.Checked = False
        txtCIFNo.Text = ""
        txtCustName.Text = ""
        txtfileName.Text = ""
        RefreshListViewfile()
    End Sub

End Class