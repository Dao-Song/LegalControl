Public Class FrmFlowDetail
    Public TranDetai As String
    Public ConID As String
    Public statusDetai As String
    Public statusN As String

    Private Sub FrmFlowDetail_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next

        Me.lblmenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.btnDel.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsavedetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnNew.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.TxtNote.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        DatePickerYear(dtpDate)
        FindHistory()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        TranDetai = "Add"
        TxtNote.Text = "" : TxtNoteRef.Text = ""
        DatePickerYear(dtpDate)
        FindHistory()
    End Sub
    Private Sub FindHistory()
        HeaderHistory()
        Dim check As Boolean = True
        cSql = "SELECT ConID, Status, NoteDate,NoteRef, NoteText,Status as Status1  " &
                "FROM  pLegalNote where ConID='" & Trim(ConID) & "' Order by Status, NoteDate "
        RefreshHistory()
    End Sub

    Private Sub HeaderHistory()
        LvData.Clear()
        LvData.View = View.Details
        LvData.GridLines = True
        LvData.FullRowSelect = True
        LvData.HeaderStyle = ColumnHeaderStyle.Nonclickable
        LvData.Columns.Add("", 5, HorizontalAlignment.Left)
        LvData.Columns.Add("Con.ID", 80, HorizontalAlignment.Left)
        LvData.Columns.Add("Status", 150, HorizontalAlignment.Left)
        LvData.Columns.Add("Date", 80, HorizontalAlignment.Left)
        LvData.Columns.Add("RefNo", 80, HorizontalAlignment.Left)
        LvData.Columns.Add("Details", 350, HorizontalAlignment.Left)
        LvData.Columns.Add("Status1", 0, HorizontalAlignment.Left)
    End Sub
    Private Sub RefreshHistory()
        Dim TmpDate As String = ""
        LvData.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(7) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = dt1.Rows(i).Item("ConID")
            str(2) = showLegalStep(dt1.Rows(i).Item("Status"))
            TmpDate = dt1.Rows(i).Item("NoteDate")
            str(3) = ShowDateCysth(TmpDate) 'Mid(TmpDate, 7, 2) & "/" & Mid(TmpDate, 5, 2) & "/" & Mid(TmpDate, 1, 4)
            str(4) = dt1.Rows(i).Item("NoteRef")
            str(5) = dt1.Rows(i).Item("NoteText")
            str(6) = dt1.Rows(i).Item("Status1")
            itm = New ListViewItem(str)
            LvData.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub
    Function showLegalStep(lStep As String) As String
        Dim dts As New DataTable
        cSql = "SELECT *FROM  mLegalStep where LgFlowID='" & Trim(lStep) & "' "
        dts = modCommon.GetExecuteDataTable1(cSql)
        Dim r As String = ""
        If dts.Rows.Count > 0 Then
            r = dts.Rows(0).Item("LgFlowName")
        End If
        showLegalStep = r
    End Function
    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(TxtNoteRef.Text) = "" Then
            MsgBox("Please Select Data to Delete", MsgBoxStyle.Information)
            Exit Sub
        End If
        cSql = "Delete  pLegalNote where ConID = '" & Trim(ConID) & "' And NoteRef= '" & TxtNoteRef.Text & "' "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("Delete Remarks Data Complete ", MsgBoxStyle.Information)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
        FindHistory()
        TxtNoteRef.Text = ""
        TxtNote.Text = ""
    End Sub

    Private Sub btnsavedetail_Click(sender As Object, e As EventArgs) Handles btnsavedetail.Click
        Dim DateSelect As String = GetDateEng(dtpDate.Value.ToString("yyyyMMdd", engDateFormat))
        Dim TmpSeq As Integer = 0
        Dim TmpData As String = ""

        If dtpDate.Checked = False Then
            MsgBox("กรุณากรอก วันที่", MsgBoxStyle.Information)
            dtpDate.Focus()
            Exit Sub
        End If
        If TxtNote.Text = "" Then
            MsgBox("กรุณากรอกรายละเอียด", MsgBoxStyle.Information)
            TxtNote.Focus()
            Exit Sub
        End If
        If TranDetai = "Edit" Then
            cSql = " select *from pLegalNote where ConID = '" & Trim(ConID) & "' and NoteRef='" & Trim(TxtNoteRef.Text) & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = " update pLegalNote set"
                cSql &= " Status='" & Trim(statusDetai) & "' ,"
                cSql &= " NoteDate='" & Trim(DateSelect) & "' ,"
                cSql &= " NoteText='" & Trim(TxtNote.Text) & "' "
                cSql &= " WHERE ConID='" & Trim(ConID) & "' and NoteRef='" & Trim(TxtNoteRef.Text) & "' "
            Else
                cSql = "Insert into pLegalNote (ConID, NoteRef, Status, NoteDate, NoteText)  values ('" _
                   & Trim(ConID) & "','" _
                   & TxtNoteRef.Text & "','" _
                   & Trim(statusN) & "','" _
                   & Trim(DateSelect) & "','" _
                   & Trim(TxtNote.Text) & "') "
            End If
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        Else
            cSql = "Select Max(NoteRef) as NoteRef  from pLegalNote WHERE ConId='" & Trim(ConID) & "' " &
               "And Substring(NoteRef,1,6) = '" & Mid(DateSelect, 1, 6) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                TmpData = IIf(IsDBNull(dt1.Rows(0).Item("NoteRef")), "", dt1.Rows(0).Item("NoteRef"))
            Else
                TmpData = ""
            End If
            dt1.Dispose()
            If TmpData = "" Then
                TmpSeq = 1
            Else
                TmpSeq = Val(Mid(TmpData, 7, 4)) + 1
            End If
            TxtNoteRef.Text = Mid(DateSelect, 1, 6) & Format(TmpSeq, "000#")
            cSql = "Insert into pLegalNote (ConID, Status, NoteDate, NoteText, NoteRef)  values ('" _
                   & Trim(ConID) & "','" & Trim(statusN) & "','" & DateSelect & "','" _
                   & Trim(TxtNote.Text) & "','" & TxtNoteRef.Text & "') "
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        End If

        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
        TranDetai = "Add"
        DatePickerYear(dtpDate)
        TxtNoteRef.Text = ""
        TxtNote.Text = ""
        FindHistory()
    End Sub
    Private Sub LvData_SelectedIndexChanged(sender As Object, e As EventArgs) Handles LvData.SelectedIndexChanged
        TranDetai = "Edit"
        If chkDBNull(LvData.FocusedItem.SubItems(3).Text()) <> "" Then
            dtpDate.Value = ConvertToGregorian(LvData.FocusedItem.SubItems(3).Text())
        Else
            DatePickerYear(dtpDate)
        End If
        TxtNote.Text = LvData.FocusedItem.SubItems(5).Text()
        TxtNoteRef.Text = LvData.FocusedItem.SubItems(4).Text()
        statusDetai = LvData.FocusedItem.SubItems(6).Text()
    End Sub
    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged
        DatePickerYear(dtpDate)
    End Sub
End Class