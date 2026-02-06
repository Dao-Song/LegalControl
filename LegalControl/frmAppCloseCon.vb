Public Class frmAppclosecon
    Dim _FindId As String = ""

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property


    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If MsgBox("Confirm to Close Contract?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        If Trim(txtReason.Text) = "" Then
            MsgBox("Please Select the Close Reason", MsgBoxStyle.Information)
            btnReview.Focus()
            Exit Sub
        End If

        If Trim(txtRemark.Text) = "" Then
            MsgBox("Please Insert the Close Contract Remark", MsgBoxStyle.Information)
            txtRemark.Focus()
            Exit Sub
        End If

        Dim cConstatus As String = ""
        cConstatus = "E"

        Dim time1 As String = ""

        Dim xUpdateDate As String = ""
        xUpdateDate = GetSaveDate()

        Dim xEventDate As String = ""
        If MaskCloseDate.Checked = True Then
            time1 = MaskCloseDate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        xEventDate = Replace(time1, "/", "")

        Dim xEventName As String = ""
        Dim cEventSub As String = ""
        xEventName = "Close Contract"
        cEventSub = "Confirm"

        Dim cUpDate As String
        Dim cSeq As Integer = 0

        cUpDate = GetSaveDate()

        Try
            BeginTran()

            cSql = "select MAX(SeqNo) as SeqNo from pAppCardEvent where AppID='" & Trim(lblAppNo.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSeq = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
                cSeq = cSeq + 1
            Else
                cSeq = 1
            End If

            cSql = "select * from pAppContract where AppID='" & Trim(lblAppNo.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = "update pAppContract set CloseReason='" & Trim(txtReason.Text) & "',CloseDate=" & IIf(time1 = "", "null", "'" & time1 & "'") & "," _
                          & "ConStatus='" & Trim(cConstatus) & "',CloseRem='" & Trim(txtRemark.Text) & "',CloseUpdUser='" & Trim(cUserID) & "'," _
                          & "CloseUpdDate='" & Trim(cUpDate) & "' where AppID='" & Trim(lblAppNo.Text) & "' "
                GetExecuteNonQueryTran(cSql)
            End If

            cSql = "select * from pAppCardEvent " _
                & "where AppID='" & Trim(lblAppNo.Text) & "' and SeqNo='" & cSeq & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count = 0 Then
                cSql = "insert into pAppCardEvent (AppID,SeqNo,EventDate,EventName,EventSub,UserDate,UserBy) values ('" & Trim(lblAppNo.Text) & "','" _
                             & Trim(cSeq) & "','" & Trim(xEventDate) & "','" & Trim(xEventName) & "','" & Trim(cEventSub) & "','" _
                              & Trim(xUpdateDate) & "','" & Trim(cUserID) & "')"
                GetExecuteNonQueryTran(cSql)
            Else
                cSql = "update pAppCardEvent set EventDate='" & Trim(xEventDate) & "',EventName='" & Trim(xEventName) & "'," _
                  & "EventSub='" & Trim(cEventSub) & "',UserDate='" & Trim(xUpdateDate) & "',UserBy='" & Trim(cUserID) & "' " _
                  & "where AppID ='" & Trim(lblAppNo.Text) & "' and SeqNo='" & cSeq & "' "
                GetExecuteNonQueryTran(cSql)
            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try


    End Sub
    Private Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
    End Sub
    Private Sub MaskCloseDate_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskCloseDate.MouseDown
        If MaskCloseDate.Checked = False Then ClsDTP(MaskCloseDate)
    End Sub

    Private Sub MaskCloseDate_ValueChanged(sender As Object, e As EventArgs) Handles MaskCloseDate.ValueChanged
        If MaskCloseDate.Checked = False Then
            MaskCloseDate.CustomFormat = " "
            MaskCloseDate.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskCloseDate.Value.Year
            Dim yTH As String = ""
            MaskCloseDate.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskCloseDate.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskCloseDate.CustomFormat = yTH
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
    Public Sub LoadAppClose(as_Code As String)
        Dim dtb As New DataTable
        lblAppNo.Text = as_Code

        ClsDTP(MaskCloseDate)

        cSql = "select * from pAppContract Where AppID='" & Trim(lblAppNo.Text) & "' "
        dtb = modCommon.GetExecuteDataTable1(cSql)
        If dtb.Rows.Count > 0 Then
            txtReason.Text = ChkNull(dtb.Rows(0).Item("CloseReason").ToString)
            If Not IsDBNull(dtb.Rows(0).Item("CloseDate")) Then
                MaskCloseDate.Checked = True
                MaskCloseDate.Value = dtb.Rows(0).Item("CloseDate")
            Else
                ClsDTP(MaskCloseDate)
            End If
            txtRemark.Text = ChkNull(dtb.Rows(0).Item("CloseRem").ToString)
        End If

    End Sub

    Private Sub btnReview_Click(sender As Object, e As EventArgs) Handles btnReview.Click
        Dim frm As New frmFindData
        frm.GroupID = "ค้นหาเหตุผล"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtReCode.Text = frm.FindId
            txtReason.Text = frm.FindName
            txtReCode.Focus()
        End If
    End Sub

    Private Sub frmAppclosecon_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BtnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click

        If MsgBox("Confirm to Reject Contract?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim cConstatus As String = ""
        cConstatus = "A"

        Dim time1 As String = ""
        time1 = GetSaveDate()
        time1 = Mid(time1, 1, 10)

        Dim xEventDate As String = ""
        xEventDate = Replace(time1, "/", "")

        Dim xEventName As String = ""
        Dim cEventSub As String = ""
        xEventName = "Close Contract"
        cEventSub = "Reject"

        Dim cUpDate As String
        Dim cSeq As Integer = 0

        cUpDate = GetSaveDate()

        Try
            BeginTran()

            cSql = "select MAX(SeqNo) as SeqNo from pAppCardEvent where AppID='" & Trim(lblAppNo.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSeq = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
                cSeq = cSeq + 1
            Else
                cSeq = 1
            End If

            cSql = "select * from pAppContract where AppID='" & Trim(lblAppNo.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = "update pAppContract set ConStatus='" & Trim(cConstatus) & "' where AppID='" & Trim(lblAppNo.Text) & "' "
                GetExecuteNonQueryTran(cSql)
            End If

            cSql = "select * from pAppCardEvent " _
                & "where AppID='" & Trim(lblAppNo.Text) & "' and SeqNo='" & cSeq & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                cSql = "insert into pAppCardEvent (AppID,SeqNo,EventDate,EventName,EventSub,UserDate,UserBy) values ('" & Trim(lblAppNo.Text) & "','" _
                             & Trim(cSeq) & "','" & Trim(xEventDate) & "','" & Trim(xEventName) & "','" & Trim(cEventSub) & "','" _
                              & Trim(cUpDate) & "','" & Trim(cUserID) & "')"
                GetExecuteNonQueryTran(cSql)
            Else
                cSql = "update pAppCardEvent set EventDate='" & Trim(xEventDate) & "',EventName='" & Trim(xEventName) & "'," _
                  & "EventSub='" & Trim(cEventSub) & "',UserDate='" & Trim(cUpDate) & "',UserBy='" & Trim(cUserID) & "' " _
                  & "where AppID ='" & Trim(lblAppNo.Text) & "' and SeqNo='" & cSeq & "' "
                GetExecuteNonQueryTran(cSql)
            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub
End Class