Public Class FrmOpenFile
    Public conid As String = ""
    Public constatus As String = ""
    Public ConfileID As String
    Public conRemark As String = ""
    Public concourt As String = ""
    Dim fileid As String = ""
    Dim fileName As String = ""
    Private Sub FrmOpenFile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        RefreshListViewfile()
    End Sub
    Private Sub LoadFont()
        Me.dgvfile.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvfile.ColumnHeadersHeight = 26
        Me.dgvfile.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvfile.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvfile.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvfile.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        ForceDataGridViewFont(Me.dgvfile, New Font(pfTH.Families(0), 14, FontStyle.Bold))
    End Sub
    Private Sub dgvfile_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvfile.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvfile.CurrentRow.Index
        fileid = dgvfile.Rows(r).Cells(1).Value.ToString
        fileName = dgvfile.Rows(r).Cells(5).Value.ToString

        If fileName = "" Then
            MessageBox.Show("กรุณาเลือกรายการที่ต้องการเปิดไฟล์", "ยืนยัน", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If e.ColumnIndex = 0 Then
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
                    MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                    Exit Sub
                    Process.Start(IO.Path.Combine(openFileDoc & "/" & ConfileID & "/", fileName))
                End If
                Process.Start(IO.Path.Combine(openFileDoc & "/" & ConfileID & "/", fileName))
            End If

        End If
    End Sub
    Private Sub RefreshListViewfile()
        ConfileID = conid
        Dim location As Integer = InStr(ConfileID, "/")
        If location <> 0 Then
            ConfileID = ConfileID.Replace("/", "")
        Else
            ConfileID = ConfileID
        End If
        cSql = " SELECT fileId"
        cSql &= " ,fileCon"
        cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,fileDate), 103) as fileDate"
        cSql &= " ,fileStatus,filenames,Remark,fileFlag From pLegalFile "
        cSql &= " where fileCon='" & Trim(ConfileID) & "' and fileStatus ='" & Trim(constatus) & "' and FileCourt='" & Trim(concourt) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvfile.DataSource = dt1
        dgvfile.AutoGenerateColumns = True
        dgvfile.DataSource = dt1
        dgvfile.ClearSelection()
        modifyfile()
        dgvfile.AutoGenerateColumns = False

        Dim imgedit As New DataGridViewImageColumn()
        imgedit.HeaderText = "เปิดไฟล์"
        imgedit.Width = 80
        imgedit.Name = "openfile"
        imgedit.Image = My.Resources.folder
        'imgedit.UseColumnTextForButtonValue = True
        dgvfile.Columns.Insert(0, imgedit)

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
        dgvfile.Columns(4).Width = 350
        dgvfile.Columns(5).HeaderText = "ยอดที่ได้"
        dgvfile.Columns(5).Width = 100
        dgvfile.Columns(5).Visible = False
        dgvfile.Columns(5).DefaultCellStyle.Format = "N2"
        dgvfile.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvfile.Columns(6).Visible = False


    End Sub
End Class