Imports System.IO
Imports Syncfusion.DocIO.DLS
Public Class FrmUploadFile
    Dim dtG As New DataTable
    Public conid As String = ""
    Public Getconid As String = ""
    Public constatus As String = ""
    Public concourt As String = ""
    Public conRemark As String = ""
    Dim EditRemark As String = ""
    Dim Editfileid As String = ""
    Dim EditfileName As String = ""
    Dim Tranflag As String = ""
    Dim Filename As String
    Dim Filepath As String
    Dim fName As String
    Dim fType As String
    Private MouseIsDown As Boolean = False
    Private MouseIsDownLoc As Point = Nothing
    Dim Filemodify As Boolean = False  'เช็ดว่ามีการเปลี่ยนรูปหรือไม่
    'Dim FilleStorage As String = cPathDoc 'Application.StartupPath & "/Documents"
    Dim FilleStorage As String = cPathDoc & "\Legal\Documents"
    Dim fTH As New Font(pfTH.Families(0), 14, FontStyle.Bold)
    Dim fAn As New Font(pfTH.Families(0), 14, FontStyle.Bold)

    Private Sub FrmUploadFile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        Getconid = conid
        Dim location As Integer = InStr(conid, "/")
        If location <> 0 Then
            conid = conid.Replace("/", "")
        Else
            conid = conid
        End If
        Tranflag = "New"
        RefreshListView()
    End Sub

    Private Sub LoadFont()
        Me.LblMenu.Font = fAn
        Me.btnUpLoad.Font = fAn
        Me.dgvfile.DefaultCellStyle.Font = fTH
        Me.dgvfile.ColumnHeadersDefaultCellStyle.Font = fTH
        Me.dgvfile.RowsDefaultCellStyle.Font = fTH
        Me.dgvfile.RowHeadersDefaultCellStyle.Font = fTH
        Me.dgvfile.Font = fTH
        Me.Panel21.Font = fTH
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvfile, fTH)
    End Sub
    Private Sub FrmUploadFile_MouseMove(sender As Object, e As MouseEventArgs) Handles MyBase.MouseMove
        If e.Button = MouseButtons.Left Then
            If MouseIsDown = False Then
                MouseIsDown = True
                MouseIsDownLoc = New Point(e.X, e.Y)
            End If

            Me.Location = New Point(Me.Location.X + e.X - MouseIsDownLoc.X, Me.Location.Y + e.Y - MouseIsDownLoc.Y)
        End If
    End Sub

    Private Sub FrmUploadFile_MouseUp(sender As Object, e As MouseEventArgs) Handles MyBase.MouseUp
        MouseIsDown = False
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()


    End Sub
    Function GENid()
        Dim sql As String
        Dim id As String = ""
        sql = "SELECT max(fileId) as id FROM pLegalFile"
        dtG = modCommon.GetExecuteDataTable1(sql)
        If dtG.Rows.Count > 0 Then
            If dtG.Rows(0).Item(0).ToString = "" Then
                id = "0001"
            Else
                id = CDbl(dtG.Rows(0).Item(0).ToString + 1).ToString("000#")
            End If
        Else
            id = "0001"
        End If
        Return id
    End Function
    Function IsValidImage(filename As String) As Boolean
        Try
            Dim img As System.Drawing.Image = System.Drawing.Image.FromFile(filename)
        Catch generatedExceptionName As OutOfMemoryException
            Return False
        End Try
        Return True
    End Function
    Private Sub btnUpLoad_Click(sender As Object, e As EventArgs) Handles btnUpLoad.Click
        If rdopic.Checked = False And rdofile.Checked = False Then
            MsgBox("กรุณาเลือก รูปหรือไฟล์", MsgBoxStyle.Information)
            Exit Sub
        End If
        Dim dlgImage As OpenFileDialog = New OpenFileDialog()
        '/ Open File Dialog
        If rdopic.Checked = True Then
            With dlgImage
                .Title = "Select images"
                '/ Image types.
                .Filter = "Images types (*.jpg;*.png;*.gif;*.bmp)|*.jpg;*.png;*.gif;*.bmp"
                .FilterIndex = 1
                .RestoreDirectory = True
            End With
            '/ Select OK after Browse ...
            If dlgImage.ShowDialog() = DialogResult.OK Then
                '/ Valid Images.
                If Not IsValidImage(dlgImage.FileName) Then
                    MessageBox.Show("กรุณาเลือกรูป นามสกุล *.jpg;*.png;*.gif;*.bmp", "Report Status", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Return
                End If
                Filemodify = True
                Filename = dlgImage.SafeFileName
                Filepath = dlgImage.FileName
                txtfile.Text = Filename
            End If
        ElseIf rdofile.Checked = True Then
            With dlgImage
                .Title = "Select file"
                '/ Image types.
                .Filter = "file types (*.pdf;*.doc;*.docx;*.xlsx)|*.pdf;*.doc;*.docx;*.xlsx"
                .FilterIndex = 1
                .RestoreDirectory = True
            End With
            '/ Select OK after Browse ...
            If dlgImage.ShowDialog() = DialogResult.OK Then
                Filemodify = True
                Filename = dlgImage.SafeFileName
                Filepath = dlgImage.FileName
                txtfile.Text = Filename
                Dim dbfName As String = ""
                dbfName = Filename
                Dim sArr() As String
                sArr = Split(dbfName, "")
                Dim TCount As Integer = dbfName.Length
                Dim sNo As String = (InStrRev(sArr(UBound(sArr)), ".") - 1)
                Dim MCount As String = TCount - ChkNumber(sNo)
                If MCount = "5" Then
                    fType = dbfName.Substring(sNo, 5)
                ElseIf MCount = "4" Then
                    fType = dbfName.Substring(sNo, 4)
                End If

                fName = Microsoft.VisualBasic.Left(sArr(UBound(sArr)), (InStrRev(sArr(UBound(sArr)), ".") - 1))
                End If
            End If
    End Sub


    Public Sub SavePathFile(ByVal cFile As String, ByVal cSub As String)
        Dim cDesPath As String = cPathPic & cSub
        Dim cDesName As String = cFile
        If Not Directory.Exists(cDesPath) Then
            Directory.CreateDirectory(cDesPath)
        End If
        Do While True
            cDesName = Mid(cDesName, InStr(cDesName, "\") + 1)
            If InStr(cDesName, "\") = 0 Then Exit Do
        Loop
        If System.IO.File.Exists(cFile) Then
            If System.IO.Directory.Exists(cDesPath) Then
                System.IO.File.Copy(cFile, cDesPath & cDesName, True)
            Else
                System.IO.Directory.CreateDirectory(cDesPath)
                System.IO.File.Copy(cFile, cDesPath & cDesName, True)
            End If
        End If
    End Sub
    Public Function FindFileName(ByVal cFile As String) As String
        Dim cDesName As String = cFile
        Do While True
            cDesName = Mid(cDesName, InStr(cDesName, "\") + 1)
            If InStr(cDesName, "\") = 0 Then Exit Do
        Loop
        Return cDesName
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Trim(mskDate.Text.Replace("/", "")) <> "" Then
            If chk_Date(mskDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่อัพโหลดไฟล์ อีกครั้ง", MsgBoxStyle.Information)
                mskDate.Focus()
                Exit Sub
            End If
        Else
            MsgBox("กรุณากรอก วันที่อัพโหลดไฟล์ ", MsgBoxStyle.Information)
            mskDate.Focus()
            Exit Sub
        End If
        If Trim(txtfile.Text) = "" Then
            MsgBox("กรุณาเลือกไฟล์", MsgBoxStyle.Information)
            txtfile.Focus()
            Exit Sub
        End If
        Dim sf As String = ""
        If rdopic.Checked = True Then
            sf = "P"
        ElseIf rdofile.Checked = True Then
            sf = "F"
        End If
        Me.Cursor = Cursors.WaitCursor
        If Tranflag = "EDIT" Then
            If MessageBox.Show("คุณต้องการแก้ไขข้อมูลใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Dim sql As String
                If System.IO.File.Exists(FilleStorage & "/" & conid & "/" & Filename) = True Then

                    txtfile.Text = fName & " " & Now.ToString("ddMMyy H.mm", engDateFormat) & fType
                    Filename = txtfile.Text
                End If

                sql = "UPDATE pLegalFile SET fileDate='" & SaveDateDBEng(Trim(mskDate.Text)) & "',"
                If EditRemark = "" Then
                    sql &= "Remark='" & Trim(conRemark) & "',"
                Else
                    sql &= "Remark='" & Trim(EditRemark) & "',"
                End If
                sql &= " fileConId='" & Trim(Getconid) & "',"
                sql &= " FileCourt='" & Trim(concourt) & "',"
                sql &= " filenames='" & Trim(txtfile.Text) & "',"
                sql &= " fileFlag='" & Trim(sf) & "'"
                sql &= " WHERE fileId='" & Trim(Editfileid) & "' and fileCon ='" & Trim(conid) & "' "
                cErrMsg = modCommon.GetExecuteNonQuery(sql)
                'เช็คชื่อไฟล์เหมือนกันหรือไหม่
                If EditfileName <> Filename Then
                    If System.IO.File.Exists(FilleStorage & "/" & conid & "/" & EditfileName) = True Then
                        ' พบไฟล์ใน path ที่ระบุ
                        Dim fpath As String
                        fpath = FilleStorage & "/" & conid & "\" & EditfileName
                        If System.IO.File.Exists(fpath) Then
                            System.IO.File.Delete(fpath)
                        End If
                    End If
                End If

                If Filemodify = True Then
                    If Directory.Exists(FilleStorage & "/" & conid) = False Then
                        Directory.CreateDirectory(FilleStorage & "/" & conid)
                    End If
                    File.Copy(Filepath, FilleStorage & "/" & conid & "/" & Filename, True)
                    Filemodify = False
                End If


                If cErrMsg = "" Then
                    MessageBox.Show("แก้ไขข้อมูลเรียบร้อยแล้ว", "ยืนยัน", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    RefreshListView()
                    ClearText()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If

            Else
                Exit Sub
            End If
        Else
            If MessageBox.Show("คุณต้องการอัพโหลดไฟล์ใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Dim newid As String = GENid()
                Dim sql As String = ""

                If System.IO.File.Exists(FilleStorage & "/" & conid & "/" & Filename) = True Then

                    txtfile.Text = fName & " " & Now.ToString("ddMMyy H.mm", engDateFormat) & fType
                    Filename = txtfile.Text
                End If

                sql = "INSERT INTO pLegalFile (fileId,fileCon,fileConId,FileCourt,fileDate,fileStatus,filenames,Remark,fileFlag)"
                sql &= "VALUES ('" & newid & "',"
                sql &= "'" & Trim(conid) & "',"
                sql &= "'" & Trim(Getconid) & "',"
                sql &= "'" & Trim(concourt) & "',"
                sql &= "'" & SaveDateDBEng(Trim(mskDate.Text)) & "',"
                sql &= "'" & Trim(constatus) & "',"
                sql &= "'" & Trim(txtfile.Text) & "',"
                sql &= "'" & Trim(conRemark) & "',"
                sql &= "'" & Trim(sf) & "'"
                sql &= ")"
                cErrMsg = modCommon.GetExecuteNonQuery(sql)

                If Filemodify = True Then
                    If Directory.Exists(FilleStorage & "/" & conid) = False Then
                        Directory.CreateDirectory(FilleStorage & "/" & conid)
                    End If
                    File.Copy(Filepath, FilleStorage & "/" & conid & "/" & Filename, True)
                    Filemodify = False
                End If

                If cErrMsg = "" Then
                    MessageBox.Show("บันทึกข้อมูลเรียบร้อยแล้ว", "ยืนยัน", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    RefreshListView()
                    ClearText()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If


            Else
                Exit Sub
            End If
        End If
        Me.Cursor = Cursors.Default
    End Sub
    Private Sub RefreshListView()

        cSql = " SELECT fileId"
        cSql &= " ,fileCon"
        cSql &= " ,CONVERT(VARCHAR(10), DATEADD(yyyy,+543,fileDate), 103) as fileDate"
        cSql &= " ,fileStatus,filenames,Remark,fileFlag From pLegalFile "
        cSql &= " where fileCon='" & Trim(conid) & "' and fileStatus ='" & Trim(constatus) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvfile.DataSource = dt1
        modify()
    End Sub

    Sub modify()
        dgvfile.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvfile.Columns(0).HeaderText = "รหัสไฟล์"
        dgvfile.Columns(0).Width = 110
        dgvfile.Columns(0).Visible = False
        dgvfile.Columns(1).HeaderText = "เลขที่สัญญา"
        dgvfile.Columns(1).Width = 100
        dgvfile.Columns(1).Visible = False
        dgvfile.Columns(2).HeaderText = "วันที่อัพโหลดไฟล์"
        dgvfile.Columns(2).Width = 150
        dgvfile.Columns(3).Visible = False
        dgvfile.Columns(4).HeaderText = "ชื่อไฟล์"
        dgvfile.Columns(4).Width = 350
        dgvfile.Columns(5).Visible = False
        dgvfile.Columns(6).Visible = False
    End Sub
    Private Sub ClearText()
        mskDate.Text = ""
        txtfile.Text = ""
        Tranflag = "NEW"
        rdofile.Checked = False
        rdopic.Checked = False
    End Sub


    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs)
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

    Private Sub dgvfile_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvfile.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Tranflag = "EDIT"
        Dim r As Integer = dgvfile.CurrentRow.Index
        Editfileid = dgvfile.Rows(r).Cells(0).Value.ToString
        mskDate.Text = dgvfile.Rows(r).Cells(2).Value.ToString
        txtfile.Text = dgvfile.Rows(r).Cells(4).Value.ToString
        EditfileName = dgvfile.Rows(r).Cells(4).Value.ToString
        EditRemark = dgvfile.Rows(r).Cells(5).Value.ToString
        If dgvfile.Rows(r).Cells(6).Value.ToString = "F" Then
            rdofile.Checked = True
        Else
            rdopic.Checked = True
        End If
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(mskDate.Text.Replace("/", "")) = "" Then
            MsgBox("กรุณาเลือกรายการที่ต้องการลบ", MsgBoxStyle.Information)
            mskDate.Focus()
            Exit Sub
        End If
        cSql = "select * from pLegalFile Where fileId='" & Trim(Editfileid) & "' and fileCon ='" & Trim(conid) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                'ลบไฟล์
                Dim fpath As String
                fpath = FilleStorage & "/" & conid & "\" & EditfileName
                If System.IO.File.Exists(fpath) Then
                    System.IO.File.Delete(fpath)
                End If

                cSql = "delete pLegalFile Where fileId='" & Trim(Editfileid) & "' and fileCon ='" & Trim(conid) & "' "
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                If cErrMsg = "" Then
                    MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                    ClearText()
                    RefreshListView()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If
            End If
        End If
        dt1.Dispose()
    End Sub
End Class