Public Class ReportRpExpire
    Private Sub ReportRpExpire_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ClsDTP(dtpDate)
        crv1.ShowCloseButton = False
        crv1.ShowCopyButton = False
        crv1.ShowExportButton = True
        crv1.ShowGotoPageButton = False
        crv1.ShowGroupTreeButton = False
        crv1.ShowLogo = False
        crv1.ShowPageNavigateButtons = True
        crv1.ShowParameterPanelButton = False
        crv1.ShowPrintButton = True
        crv1.ShowRefreshButton = False
        crv1.ShowTextSearchButton = False
        crv1.ShowZoomButton = True
        crv1.EnableDrillDown = False
        crv1.EnableRefresh = False
        crv1.EnableToolTips = False
        crv1.AllowDrop = False
        crv1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
    End Sub
    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim rpt As New ReportDocument
        If txtSerialNo.Text <> "" And txtSerialNoTo.Text <> "" Then
            If txtSerialNo.Text > txtSerialNoTo.Text Then
                MessageBox.Show("Serial No. must be less than Serial No. To", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If
        cSql = "Delete tmp_pDepSerialNoLog  where UserCode ='" & uLoginID & "'"
        GetExecuteNonQuery(cSql)

        cSql = " insert into tmp_pDepSerialNoLog (SerialNo,DepositNo,RecStat,Reason,Username,CheckUser,ApproveUser,UserCode)"
        cSql += "select b.SerialNo,a.DepNo,b.RecStat,b.Reason, CreateUser,CheckUser,AppvUser ,'" & uLoginID & "' "
        cSql += " from pDepositMain a inner join pDepSerialNo b on a.DepNo =b.DepositNo"
        If txtSerialNo.Text <> "" And txtSerialNoTo.Text <> "" Then
            If txtSerialNo.Text = txtSerialNoTo.Text Then
                cSql += " Where  b.SerialNo = '" & Trim(txtSerialNo.Text) & "'"
            Else
                cSql += " Where  b.SerialNo >='" & Trim(txtSerialNo.Text) & "' and "
                cSql += " b.SerialNo <='" & Trim(txtSerialNoTo.Text) & "'  "
            End If
        ElseIf txtSerialNo.Text <> "" And txtSerialNoTo.Text = "" Then
            cSql += " Where  b.SerialNo = '" & Trim(txtSerialNo.Text) & "'"
        End If
        GetExecuteNonQuery(cSql)
        cSql = ""
        rpt.Load(Application.StartupPath + "\reports\rptSerialNo.rpt")
        If txtSerialNo.Text <> "" And txtSerialNoTo.Text <> "" Then
            If txtSerialNo.Text = txtSerialNoTo.Text Then
                cSql = "{tmp_pDepSerialNoLog.SerialNo} = '" & Trim(txtSerialNo.Text) & "'"
            Else
                cSql = "{tmp_pDepSerialNoLog.SerialNo} >=  '" & Trim(txtSerialNo.Text) & "'"
                cSql &= " AND {tmp_pDepSerialNoLog.SerialNo} <= '" & Trim(txtSerialNoTo.Text) & "'"
            End If
            cSql &= "AND {tmp_pDepSerialNoLog.UserCode} ='" & uLoginID & "'"
        ElseIf txtSerialNo.Text <> "" And txtSerialNoTo.Text = "" Then
            cSql = "{tmp_pDepSerialNoLog.SerialNo} = '" & Trim(txtSerialNo.Text) & "'"
            cSql &= "AND {tmp_pDepSerialNoLog.UserCode} ='" & uLoginID & "'"
        Else
            cSql = "{tmp_pDepSerialNoLog.UserCode} = '" & Trim(uLoginID) & "'"
        End If

        rpt.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        rpt.RecordSelectionFormula = cSql

        crv1.ReportSource = rpt


    End Sub

    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged
        DatePickerYear(dtpDate)
    End Sub
    Private Sub dtpDate_MouseDown(sender As Object, e As EventArgs) Handles dtpDate.MouseDown
        If dtpDate.Checked = False Then ClsDTP(dtpDate)
    End Sub
End Class