Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO
Imports Syncfusion.DocIO.DLS
Imports CrystalDecisions.Shared
Public Class ReportCase
    Dim Docp As String = cPathDoc & "\Legal\Documents"
    Dim PathDoc As String = cPathDoc & "\Legal\Template"
    Dim fieldNames As String()
    Dim fieldValues As String()
    Dim GetfileName As String
    Dim Conid As String
    Private headerCheckBox As CheckBox = New CheckBox()
    Dim fTH As New Font(pfTH.Families(0), 14, FontStyle.Bold)
    Dim fAn As New Font(pfTH.Families(0), 14, FontStyle.Bold)

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub
    Private Sub ReportCase_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        txtnumber.Text = GenLEGALNo("LETTER", (Now.ToString("yyyy", engDateFormat) + 543))
        MskDate.Text = GetDateNowTH()
        showLawyer()
        showLawDealer()
        RefreshListView()
    End Sub
    Private Sub LoadFont()
        Me.LblMenu.Font = fAn
        Me.dgvshow.DefaultCellStyle.Font = fTH
        Me.dgvshow.ColumnHeadersHeight = 26
        Me.dgvshow.ColumnHeadersDefaultCellStyle.Font = fTH
        Me.dgvshow.RowsDefaultCellStyle.Font = fTH
        Me.dgvshow.RowHeadersDefaultCellStyle.Font = fTH
        Me.dgvshow.RowTemplate.Height = 28
        Me.dgvshow.Font = fTH
        Me.Panel2.Font = fTH
        Me.btnSearch.Font = fTH
        Me.btnclose.Font = fTH
        Me.btnprint.Font = fTH
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvshow, fTH)

    End Sub
    Public Function GenLEGALNo(asRef As String, asYear As String) As String
        Dim ls_seq As String
        Dim dtG As New DataTable
        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'LEGAL' and sysdesc2 = '" & asRef & "' " &
                " And sysdate = '" & asYear & "'  "
        dtG = modCommon.GetExecuteDataTable2(cSql)
        If dtG.Rows.Count > 0 Then
            ls_seq = Val(dtG.Rows(0).Item("sysvalue")) + 1
        Else
            ls_seq = "001"
        End If
        GenLEGALNo = Val(ls_seq).ToString("00#") & "/" & asYear
        Return GenLEGALNo
    End Function
    Public Sub GenSaveNo(asRef As String, asYear As String)
        Dim ls_para As String
        Dim dtG As New DataTable

        ls_para = Mid(txtnumber.Text, 1, 3)
        cSql = "Select sysvalue From mcontrol Where sysdesc1 = 'LEGAL' and sysdesc2 = '" & asRef & "' " &
                " And sysdate = '" & asYear & "'  "
        dtG = modCommon.GetExecuteDataTable2(cSql)
        If dtG.Rows.Count > 0 Then
            cSql = "Update mControl set sysvalue = '" & ls_para & "' Where sysdesc1 = 'LEGAL' And  " &
                   "sysdesc2 = '" & asRef & "' And sysdate= '" & asYear & "'  "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Else
            cSql = "insert into mControl (sysdesc1, sysdesc2, sysdate, sysvalue, sysvalue2, sysvalue3) " &
                "values ('LEGAL','" & asRef & "','" & asYear & "','" & ls_para & "','','') "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        End If
        dtG.Dispose()

    End Sub
    Private Sub showLawyer()
        Dim dt6 As New DataTable
        cSql = "select  LawID,LawName"
        cSql &= " from mLawyer"
        cSql &= " order by LawID"
        dt6 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt6.NewRow()
        row(0) = ""
        row(1) = ""
        dt6.Rows.InsertAt(row, 0)
        cboLaywer.DataSource = dt6
        cboLaywer.ValueMember = "LawID"
        cboLaywer.DisplayMember = "LawName"
        cboLaywer.SelectedValue = 0
    End Sub
    Private Sub showLawDealer()
        Dim dt7 As New DataTable
        cSql = "select  DealerID,DealerName"
        cSql &= " from mLawDealer"
        cSql &= " order by DealerID"
        dt7 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt7.NewRow()
        row(0) = ""
        row(1) = ""
        dt7.Rows.InsertAt(row, 0)
        cboLawDealer.DataSource = dt7
        cboLawDealer.ValueMember = "DealerID"
        cboLawDealer.DisplayMember = "DealerName"
        cboLawDealer.SelectedValue = 0
    End Sub
    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")
        If Trim(txtnumber.Text.Replace("/", "")) = "" Then
            MsgBox("กรุณากรอก เลขที่ นค.", MsgBoxStyle.Information)
            txtnumber.Focus()
            Exit Sub
        End If
        If Trim(MskDate.Text.Replace("/", "")) <> "" Then
            If chk_Date(MskDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่ออกหนังสือ อีกครั้ง", MsgBoxStyle.Information)
                MskDate.Focus()
                Exit Sub
            End If
        Else
            MsgBox("กรุณากรอก วันที่ออกหนังสือ", MsgBoxStyle.Information)
            MskDate.Focus()
            Exit Sub
        End If
        Dim isChk As Boolean = False
        For Each row As DataGridViewRow In dgvshow.Rows
            If Convert.ToBoolean(row.Cells("chk").EditedFormattedValue) = True Then
                isChk = True
                Exit For
            End If
        Next
        If isChk = False Then
            MsgBox("กรุณาเลือกรายการ", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim fieldNames As String()
        Dim fieldValues As String()
        Dim ContName As String = ""
        Dim Contract As String = ""
        Dim Capital As String = ""
        Dim Court As String = ""
        Dim UCase As String = ""
        Dim Detail As String = ""
        Dim TDay As String = ""
        Dim case1 As String = ""
        Dim ContName1 As String = ""
        Dim ContName2 As String = ""
        Dim Contract1 As String = ""
        Dim Contract2 As String = ""
        Dim Capital1 As String = ""
        Dim Capital2 As String = ""
        Dim ContName3 As String = ""
        Dim textAdd As String = ""
        Dim chktrue As Integer = 0
        Dim Name1 As String = ""
        Dim Name2 As String = ""
        Dim FCase As String = ""

        txtnumber.Text = GenLEGALNo("LETTER", (Now.ToString("yyyy", engDateFormat) + 543))
        GenSaveNo("LETTER", (Now.ToString("yyyy", engDateFormat) + 543))
        '2.	«ContName2» สัญญา «Contract2» ทุนทรัพย์  «Capital2»  บาท 
        'ค่าธรรมเนียมศาล ร้อยละ 2 เป็นเงินจำนวน    xxxxxxxx  บาท 
        cSql = "Select AuthName "
        cSql &= " FROM View_Company "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            Dim AName As String = dt2.Rows(0).Item(0)
            Name1 = Mid(AName, 1, InStr(AName, "และ") - 1)
            Name2 = AName.Replace(Mid(AName, 3, InStr(AName, "และ") + 1), "")
        End If
        Dim DocName As String = ""
        Dim location As Integer = 0
        For Each row As DataGridViewRow In dgvshow.Rows
            If Convert.ToBoolean(row.Cells("chk").EditedFormattedValue) = True Then

                chktrue += 1
                Contract = row.Cells(1).Value.ToString
                cSql = "Select * FROM View_LegalStatusDetail WHERE ConID='" & Trim(Contract) & "'"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    If chktrue = 1 Then
                        location = InStr(Contract, "/")
                        If location <> 0 Then
                            DocName = "รายงานคดี " & Contract.Replace("/", "") & ".docx"
                        Else
                            DocName = "รายงานคดี " & Trim(Contract) & ".docx"
                        End If
                        Conid = Contract
                        ContName = chkNull(dt1.Rows(0).Item("CustName"))  'row.Cells(2).Value.ToString
                        FCase = chkNull(dt1.Rows(0).Item("FSueRecv"))
                        Capital = ShowNumber(row.Cells(4).Value.ToString)
                        Court = "ศาล" & chkNull(dt1.Rows(0).Item("FSueCourtDetail"))
                        FCase = chkNull(dt1.Rows(0).Item("FSueRecv"))
                        UCase = chkNull(dt1.Rows(0).Item("UndecidedCase"))
                        Detail = "PayDate" 'chkNull(dt1.Rows(0).Item("UndecidedCase"))
                        Dim days As String = chkNull(dt1.Rows(0).Item("SueDate"))
                        TDay = TextMonth(SaveDateDBEng(days))
                        Detail = chkNull(dt1.Rows(0).Item("LDetail")).Replace(vbCrLf, " ")
                        Contract1 = Contract
                        ContName1 = ContName
                        Capital1 = Capital

                    Else
                        DocName = "รายงานคดี.docx"
                        'Replace(Request.Form("ชื่อ textra"),vbCrLf,"<br>") 
                        Dim casetext As String = "รายงานคดี" & chkNull(dt1.Rows(0).Item("CustName")) & " คดีหมายเลขดำที่" & chkNull(dt1.Rows(0).Item("UndecidedCase")) & " ศาล" & chkNull(dt1.Rows(0).Item("FSueCourtDetail"))
                        case1 += vbNewLine + casetext
                        Dim days As String = TextMonth(SaveDateDBEng(chkNull(dt1.Rows(0).Item("PayDate"))))
                        ContName3 += "คดีนี้บริษัทฯ ได้ยื่นฟ้อง" & chkNull(dt1.Rows(0).Item("CustName")) & "เป็นจำเลยต่อศาล" & chkNull(dt1.Rows(0).Item("FSueCourtDetail")) &
                            "  เมื่อวันที่ " & chkNull(dt1.Rows(0).Item("SueDate")) & " คดีหมายเลขดำที่" & chkNull(dt1.Rows(0).Item("UndecidedCase")) & "ข้อหา " & chkNull(dt1.Rows(0).Item("FSueRecv")) & " จำนวนทุนทรัพย์ " & ShowNumber(row.Cells(4).Value.ToString) & " บาท " &
                            chkNull(dt1.Rows(0).Item("LDetail")).Replace(vbCrLf, " ")
                        ContName3 &= vbNewLine

                    End If
                End If

            End If
        Next
        Dim filepath As String
        Dim DocTmp As String = "memo รายงานคดี.docx"
        filepath = PathDoc & "\" & DocTmp
        If FileInUse(filepath) = True Then
            MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
            Process.Start(IO.Path.Combine(filepath))
            Exit Sub
        End If
        Using document As WordDocument = New WordDocument(PathDoc & "\memo รายงานคดี.docx")
            'วันที่ «day» เดือน «Month» พ.ศ. «Year»
            'fieldNames = {"No", "day", "LawDealer", "Lawyer", "ContName1",
            '   "Contract1", "Capital1", "ContName2", "Contract2", "Capital2",
            '   "ContName3", "L", "Court", "UCase", "", "Detail", "TDay"}

            'fieldValues = {txtnumber.Text, TextMonth(SaveDateDBEng(MskDate.Text)), cboLawDealer.Text, cboLaywer.Text, ContName1,
            '    Contract1, Capital1, ContName2, Contract2, Capital2,
            '     ContName3, chktrue, Court, UCase, Detail, TDay}
            fieldNames = {"No", "day", "ConName", "Capital1", "suecase", "ContName3", "Court", "Case", "Detail", "TDay", "Name1", "Name2"}

            fieldValues = {txtnumber.Text, TextMonth(SaveDateDBEng(MskDate.Text)), ContName1, Capital,
                 FCase, ContName3, Court + " " & case1, UCase, Detail, TDay, Name1, Name2}

            document.MailMerge.Execute(fieldNames, fieldValues)





            ' & "/" & conid
            'AllDocments
            GetfileName = DocName
            Dim PathFile As String = ""
            If DocName = "รายงานคดี.docx" Then
                saveFileLetter("AllDocments")
                Conid = "AllDocments"

                If Directory.Exists(Docp & "/" & Conid) = False Then 'เช็คว่ามีโฟลเดอร์ไหม
                    Directory.CreateDirectory(Docp & "/" & Conid)
                End If
                If System.IO.File.Exists(Docp & "/" & Conid & "/" & DocName) = True Then
                    'เช็คว่าไฟล์เปิดอยู่หรือไหม
                    filepath = ""
                    filepath = Docp & "/" & Conid & "\" & DocName
                    If FileInUse(filepath) = True Then
                        MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                        Process.Start(IO.Path.Combine(Docp & "/" & Conid & "/", DocName))
                        Exit Sub
                    End If
                    'พบไฟล์ใน Path ที่ระบุ
                    If System.IO.File.Exists(filepath) Then
                        System.IO.File.Delete(filepath)
                    End If
                    document.Save(Docp & "/" & Conid & "/" & DocName)
                Else
                    document.Save(Docp & "/" & Conid & "/" & DocName)
                End If
                Process.Start(IO.Path.Combine(Docp & "/" & Conid & "/" & DocName)) 'เปิดโฟลเดอร์

            Else
                saveFileLetter(Conid)
                location = InStr(Conid, "/")
                If location <> 0 Then
                    Conid = Conid.Replace("/", "")
                Else
                    Conid = Conid
                End If
                If Directory.Exists(Docp & "/" & Conid) = False Then 'เช็คว่ามีโฟลเดอร์ไหม
                    Directory.CreateDirectory(Docp & "/" & Conid)
                End If
                If System.IO.File.Exists(Docp & "/" & Conid & "/" & DocName) = True Then
                    'เช็คว่าไฟล์เปิดอยู่หรือไหม
                    filepath = ""
                    filepath = Docp & "/" & Conid & "\" & DocName
                    If FileInUse(filepath) = True Then
                        MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                        Process.Start(IO.Path.Combine(Docp & "/" & Conid & "/", DocName))
                        Exit Sub
                    End If
                    'พบไฟล์ใน Path ที่ระบุ
                    If System.IO.File.Exists(filepath) Then
                        System.IO.File.Delete(filepath)
                    End If
                    document.Save(Docp & "/" & Conid & "/" & DocName)
                Else
                    ' ไม่พบไฟล์
                    document.Save(Docp & "/" & Conid & "/" & DocName)

                End If

                Process.Start(IO.Path.Combine(Docp & "/" & Conid & "/" & DocName)) 'เปิดโฟลเดอร์
            End If

        End Using



    End Sub

    Public Sub RefreshListView()
        dgvshow.DataSource = Nothing
        dgvshow.Refresh()
        dgvshow.Columns.Clear()

        cSql = "Select l.ConID As Code, c.Cust_Name + ' ' + ISNULL(c.Cust_LastName, N'') AS Name , c.Cust_Code  as CONID ,d.Capital"
        cSql &= " FROM pLegalContract AS l LEFT OUTER JOIN View_Customer AS c ON l.ConCIFNo = c.Cust_Code"
        cSql &= " INNER JOIN pLegalDetail AS d ON l.ConID = d.ConID"
        cSql &= " WHERE Approves='A'"
        If txtCIFNo.Text <> "" Then
            cSql &= " and l.ConID='" & Trim(txtCIFNo.Text) & "'"
        End If
        If txtCustName.Text <> "" Then
            cSql &= " and c.Cust_Name LIKE '%" & Trim(txtCustName.Text) & "%'"
        End If
        dt1 = modCommon.GetExecuteDataTable1(cSql)

        dgvshow.AutoGenerateColumns = True
        dgvshow.DataSource = dt1
        dgvshow.ClearSelection()
        modifyList()
        dgvshow.AutoGenerateColumns = False

        HeadChkBox()

        dt1.Dispose()

    End Sub
    Sub modifyList()
        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).HeaderText = "สัญญาเลขที่"
        dgvshow.Columns(0).Width = 110
        dgvshow.Columns(1).HeaderText = "ชื่อลูกหนี้"
        dgvshow.Columns(1).Width = 250
        dgvshow.Columns(2).Visible = False
        dgvshow.Columns(3).HeaderText = "ทุนทรัพย์"
        dgvshow.Columns(3).Width = 120
        dgvshow.Columns(3).DefaultCellStyle.Format = "N2"
        dgvshow.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        'dgvshow.Columns(3).HeaderText = "ค้างชำระ"
        'dgvshow.Columns(3).Width = 120
        'dgvshow.Columns(3).Visible = False
        'dgvshow.Columns(4).HeaderText = "สถานะ"
        'dgvshow.Columns(4).Width = 120
        'dgvshow.Columns(4).Visible = False
        'dgvshow.Columns(5).HeaderText = "สถานะ"
        'dgvshow.Columns(5).Width = 120
        'dgvshow.Columns(6).HeaderText = "วันที่ดำเนินการ"
        'dgvshow.Columns(6).Width = 120
        'dgvshow.Columns(7).HeaderText = "ผู้ดำเนินการ"
        'dgvshow.Columns(7).Width = 200
        'dgvshow.Columns(8).Visible = False
        'dgvshow.Columns(9).Visible = False
    End Sub
    Private Sub HeadChkBox()
        Dim headerCellLocation As Point = Me.dgvshow.GetCellDisplayRectangle(0, -1, True).Location



        'Add a CheckBox Column to the DataGridView at the first position.
        Dim checkBoxColumn As DataGridViewCheckBoxColumn = New DataGridViewCheckBoxColumn()
        checkBoxColumn.HeaderText = ""
        checkBoxColumn.Width = 50
        checkBoxColumn.Name = "chk"
        dgvshow.Columns.Insert(0, checkBoxColumn)
        'Assign Click event to the DataGridView Cell.
        AddHandler dgvshow.CellContentClick, AddressOf dgvshow_CellClick

        'Place the Header CheckBox in the Location of the Header Cell.
        'headerCheckBox.Location = New Point(headerCellLocation.X + 8, headerCellLocation.Y + 2)
        Dim rect As Rectangle = dgvshow.GetCellDisplayRectangle(0, -1, True)
        headerCheckBox.Size = New Size(18, 18)
        rect.X = rect.Location.X + (rect.Width / 3)
        rect.Y = rect.Location.Y + (rect.Height / 3)
        headerCheckBox.Location = rect.Location
        headerCheckBox.BackColor = Color.White
        headerCheckBox.Checked = False
        'Assign Click event to the Header CheckBox.
        AddHandler headerCheckBox.Click, AddressOf headerCheckBox_Clicked
        dgvshow.Controls.Add(headerCheckBox)



        dgvshow.Columns(0).Frozen = True
    End Sub
    Private Sub headerCheckBox_Clicked(ByVal sender As Object, ByVal e As EventArgs)
        'Necessary to end the edit mode of the Cell.
        dgvshow.EndEdit()
        'Loop and check and uncheck all row CheckBoxes based on Header Cell CheckBox.
        For Each row As DataGridViewRow In dgvshow.Rows
            Dim checkBox As DataGridViewCheckBoxCell = (TryCast(row.Cells("chk"), DataGridViewCheckBoxCell))
            checkBox.Value = headerCheckBox.Checked
        Next
    End Sub

    Private Sub dgvshow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellClick
        If e.RowIndex = -1 Then Exit Sub
        'Check to ensure that the row CheckBox Is clicked.
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then
            'Loop to verify whether all row CheckBoxes are checked or not.
            Dim isChecked As Boolean = True
            For Each row As DataGridViewRow In dgvshow.Rows
                If Convert.ToBoolean(row.Cells("chk").EditedFormattedValue) = False Then
                    isChecked = False
                    Exit For
                End If
            Next
            headerCheckBox.Checked = isChecked
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        RefreshListView()
    End Sub
    Public Function TextMonth(ByVal xDate As String)
        If xDate = "" Then
            Return xDate
            Exit Function
        End If
        Dim MM As String = ""
        Dim ShowData As String = ""
        Dim DDate As String = ""
        If xDate.Length = "10" Then
            DDate = SplitStringTH(xDate)
        Else
            DDate = ShowDateTH(xDate)
        End If

        Select Case Trim(DDate.Substring(3, 2))
            Case "01"
                MM = "มกราคม"
            Case "02"
                MM = "กุมภาพันธ์"
            Case "03"
                MM = "มีนาคม"
            Case "04"
                MM = "เมษายน"
            Case "05"
                MM = "พฤษภาคม"
            Case "06"
                MM = "มิถุนายน"
            Case "07"
                MM = "กรกฎาคม"
            Case "08"
                MM = "สิงหาคม"
            Case "09"
                MM = "กันยายน"
            Case "10"
                MM = "ตุลาคม"
            Case "11"
                MM = "พฤศจิกายน"
            Case "12"
                MM = " ธันวาคม"

        End Select
        ShowData = DDate.Substring(0, 2) & " " & MM & " " & DDate.Substring(6, 4)
        Return ShowData
    End Function
    Public Sub saveFileLetter(conid As String)
        Dim newid As String = GENFileid()
        Dim sql As String = ""
        Dim dtG As New DataTable
        Dim location As Integer = InStr(conid, "/")
        If location <> 0 Then
            conid = conid.Replace("/", "")
        Else
            conid = conid
        End If
        sql = "SELECT * FROM pLegalFile where fileConId='" & Trim(conid) & "' and filenames='" & Trim(GetfileName) & "'"
        dtG = modCommon.GetExecuteDataTable1(sql)
        If dtG.Rows.Count = 0 Then
            sql = "INSERT INTO pLegalFile (fileId,fileCon,fileConId,FileCourt,fileDate,fileStatus,filenames,Remark,fileFlag)"
            sql &= "VALUES ('" & newid & "',"
            sql &= "'" & Trim(conid) & "',"
            sql &= "'" & Trim(conid) & "',"
            sql &= "'" & Trim("") & "',"
            sql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            sql &= "'" & Trim("") & "',"
            sql &= "'" & Trim(GetfileName) & "',"
            sql &= "'',"
            sql &= "'" & Trim("L") & "'"
            sql &= ")"
            cErrMsg = modCommon.GetExecuteNonQuery(sql)
        End If

    End Sub
End Class