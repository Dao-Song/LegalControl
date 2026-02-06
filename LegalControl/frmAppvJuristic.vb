
Public Class frmAppvJuristic

    Dim _FindId As String
    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        cFormLoad = "N"
        Close()
    End Sub

    Private Sub frmAppvLoan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        FormatDgvView()
        FindData()
        cFormLoad = "Y"
        ClsDTP(MaskFinish)
        If FindId = "REDEEM" Then
            LabelHead.Text = "   Collateral Redemption"
        ElseIf FindId = "CONFIRM" Then
            LabelHead.Text = "   Confirm Redemption"
        End If

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        Call FindData()
    End Sub
    Public Sub FindData(Optional cBack As Boolean = False)
        Dim cCond As String = ""


        Dim xSearch As String = ""

        Dim cCheck As Boolean = True
        Dim xSearchType As String = ""
        Dim xSearchDesc As String = ""

        If rbSearchAll.Checked = True Then
            xSearchType = ""
            xSearchDesc = ""
            cCheck = False
        ElseIf rbSearchF.Checked = True Then
            xSearchType = "F"
            xSearchDesc = " And a.Status ='F'"
        ElseIf rbSearchW.Checked = True Then
            xSearchType = "W"
            xSearchDesc = " And a.Status ='W'"
        End If

        If txtID.Text <> "" And cCheck = False Then
            xSearch = ""
        ElseIf txtID.Text <> "" And xSearchType <> "" Then
            xSearch = "where a.ConID like '%" & txtConID.Text & "%' " & xSearchDesc & ""
        ElseIf txtID.Text = "" And xSearchType <> "" Then
            xSearch = "where a.Status ='" & xSearchType & "' "
        End If

        cSql = "SELECT distinct a.conid,a.SendType,b.CustFullname,a.SentDate,
            a.Status,a.systemdate,a.FinishDate,b.appid from pAppJuControl as a inner join View_Contract as b on a.ConID = b.ConID " & xSearch

        'noinner just appstatus only
        '' fix insure search

        Dim cTotal As Integer = 0

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cTotal = dt1.Rows.Count
        End If
        DgvView.DataSource = dt1
        dt1.Dispose()
        lbltotal.Text = "Total : " & cTotal & " Records"

    End Sub


    Private Sub FormatDgvView()
        Try

            Dim i As Integer = 0
            With DgvView

                .EnableHeadersVisualStyles = False
                .AutoGenerateColumns = False

                Dim imgedit As New DataGridViewImageColumn()
                imgedit.HeaderText = "Edit"
                imgedit.Width = 35
                imgedit.Image = My.Resources.file_edit_s
                .Columns.Add(imgedit)

                .Columns.Add("ConID", "Con. No")
                .Columns.Add("SendType", "SendType")
                .Columns.Add("CustFullname", "CIF Name")
                .Columns.Add("SentDate", "SentDate")
                .Columns.Add("Status", "Status")
                .Columns.Add("SystemDate", "SystemDate")
                .Columns.Add("FinishDate", "FinishDate")
                '.Columns.Add("Appid", "")

                '.Columns.Add("AppLO", "App. LO")

                '.Columns.Add("LoanTypeName", "Loan. Type")
                '.Columns.Add("LoanPurpose", "Loan. Purpose")
                '.Columns.Add("CollAcceptCode", "Coll. AcceptCode")


                i += 1
                .Columns(i).Width = 120
                .Columns(i).DataPropertyName = "ConID"

                i += 1
                .Columns(i).Width = 120 '
                .Columns(i).DataPropertyName = "SendType"


                i += 1
                .Columns(i).Width = 120 '
                .Columns(i).DataPropertyName = "CustFullname"

                i += 1
                .Columns(i).Width = 120 '
                .Columns(i).DataPropertyName = "SentDate"

                i += 1
                .Columns(i).Width = 100 '
                .Columns(i).DataPropertyName = "Status"


                i += 1
                .Columns(i).Width = 120 '
                .Columns(i).DataPropertyName = "SystemDate"


                i += 1
                .Columns(i).Width = 120 '
                .Columns(i).DataPropertyName = "FinishDate"


            End With
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub DgvView_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvView.CellDoubleClick
        If DgvView.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If
        Dim cColltype As String = ""
        With DgvView.CurrentRow
            txtID.Text = .Cells(1).Value.ToString
            If .Cells(7).Value.ToString = "" Then
                MaskFinish.Text = ""
            Else
                MaskFinish.Text = .Cells(7).Value.ToString
            End If
        End With
    End Sub

    Private Sub DgvView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvView.CellContentClick
        If DgvView.Rows.Count = 0 Then

            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If
        Me.Cursor = Cursors.WaitCursor
        Dim dAppID As String = ""
        Dim cConID As String = ""

        If DgvView IsNot Nothing And DgvView.CurrentCell IsNot Nothing And DgvView.CurrentCell.ColumnIndex = 0 Then
            Dim rw As DataRowView = DgvView.CurrentRow.DataBoundItem
            dAppID = rw("AppID")

            Dim frmFind As New frmAppJuristic
            frmFind.FindId = FindId
            frmFind.LoadApp(dAppID)
            frmFind.ShowDialog()

        End If

        'Catch ex As Exception
        '    MessageBox.Show(ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End Try
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        pnJucontrol.Visible = True
        pnJucontrol.BringToFront()
        ShowJuControl()
    End Sub

    Private Sub btnXpnJu_Click(sender As Object, e As EventArgs) Handles btnXpnJu.Click
        pnJucontrol.Visible = False
        txtConID.Text = ""
    End Sub
    Private Sub ShowJuControl()
        Dim dtd As New DataTable
        dgvJuControl.Rows.Clear()
        With dgvJuControl
            If txtConID.Text <> "" Then
                cSql = "select * from pAppJuControl where ConID like '%" & txtConID.Text & "%' order by SystemDate"
            Else
                cSql = "select * from pAppJuControl order by SystemDate"
            End If
            dtd = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtd.Rows.Count - 1

                Dim cnewdate1 As String = ""
                Dim cHis1 As String = ""
                If Not IsDBNull(dtd.Rows(i).Item("SentDate")) Then
                    Dim dDate1 As Date = CDate(dtd.Rows(i).Item("SentDate"))
                    cHis1 = dDate1.ToString("yyyyMMdd HH:mm:ss", engDateFormat)
                    cnewdate1 = ShowDateTimeTH(cHis1)
                Else
                    cnewdate1 = ""
                End If


                Dim cnewdate2 As String = ""
                Dim cHis2 As String = ""
                If Not IsDBNull(dtd.Rows(i).Item("SystemDate")) Then
                    Dim dDate2 As Date = CDate(dtd.Rows(i).Item("SystemDate"))
                    cHis2 = dDate2.ToString("yyyyMMdd HH:mm:ss", engDateFormat)
                    cnewdate2 = ShowDateTimeTH(cHis2)
                Else
                    cnewdate2 = ""
                End If


                Dim cnewdate3 As String = ""
                Dim cHis3 As String = ""
                If Not IsDBNull(dtd.Rows(i).Item("FinishDate")) Then
                    Dim dDate3 As Date = CDate(dtd.Rows(i).Item("FinishDate"))
                    cHis3 = dDate3.ToString("yyyyMMdd HH:mm:ss", engDateFormat)
                    cnewdate3 = ShowDateTimeTH(cHis3)
                Else
                    cnewdate3 = ""
                End If

                If dtd.Rows.Count > 0 Then
                    .Rows.Add(ChkNull(dtd.Rows(i).Item("AppID")), ChkNull(dtd.Rows(i).Item("ConID")), ChkNull(dtd.Rows(i).Item("SendType")),
                              ChkNull(dtd.Rows(i).Item("CollNo")), cnewdate1, ChkNull(dtd.Rows(i).Item("Status")), cnewdate2,
                                cnewdate3)
                End If
            Next
        End With
    End Sub

    Private Sub btnSearchJu_Click(sender As Object, e As EventArgs) Handles btnSearchJu.Click
        ShowJuControl()
    End Sub

    Public Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
    End Sub

    Private Sub MaskFinish_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskFinish.MouseDown
        If MaskFinish.Checked = False Then ClsDTP(MaskFinish)
    End Sub

    Private Sub MaskFinish_ValueChanged(sender As Object, e As EventArgs) Handles MaskFinish.ValueChanged
        If MaskFinish.Checked = False Then
            MaskFinish.CustomFormat = " "
            MaskFinish.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskFinish.Value.Year
            Dim yTH As String = ""
            MaskFinish.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskFinish.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskFinish.CustomFormat = yTH
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If MsgBox("Confirm To Update?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim cFinish As String
        Dim timefinish As String

        cFinish = "A"

        If Trim(txtID.Text) = "" Then
            MsgBox("Please Select Con ID", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If

        If MaskFinish.Checked = True Then
            timefinish = MaskFinish.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Try
            BeginTran()

            cSql = "update pAppContract Set ConStatus='" & Trim(cFinish) & "',FinishDate=" & IIf(timefinish = "", "null", "'" & timefinish & "'") & " where ConID='" & Trim(txtConID.Text) & "' "
            GetExecuteNonQueryTran(cSql)
            CommitTran()
            MsgBox("Update Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub
End Class