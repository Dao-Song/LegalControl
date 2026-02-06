Public Class Form1
    'Private Sub btnExit_Click_1(sender As Object, e As EventArgs) Handles btnExit.Click
    '    Dim allclose As Boolean = True
    '    For Each x As Form In My.Application.OpenForms
    '        If x.IsHandleCreated And Not x.Name.Contains("Form1") And Not x.Name.Contains("frmMain") And Not x.Name.Contains("FrmLogin") Then
    '            allclose = False
    '        End If
    '    Next
    '    If allclose Then
    '        cSql = "update mUser set FlagIU = 'N' where UserID = '" & cUserID & "'"
    '        modCommon.GetExecuteDataTable1(cSql)
    '        End
    '    Else
    '        MsgBox("กรุณาปิดหน้าจอทั้งหมดก่อนออกจากโปรแกรม")
    '    End If

    'End Sub

    'Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '    MainConnect()
    '    FrmLogin.Hide()
    '    HideSubMunu()
    'End Sub
    'Private Sub HideSubMunu()
    '    PanelSystemSideMenu.Visible = False
    '    PanelTraceSideMenu.Visible = False
    '    PanelLegalProcessMenu.Visible = False
    '    PanelQueyReportMenu.Visible = False
    'End Sub
    'Private Sub ShowSubMunu(submenu As Panel)
    '    If submenu.Visible = False Then
    '        HideSubMunu()
    '        submenu.Visible = True
    '    Else
    '        submenu.Visible = False
    '    End If
    'End Sub
    'Private currentform As Form = Nothing
    'Private Sub OpenChildForm(ChildForm As Form)
    '    If currentform IsNot Nothing Then currentform.Close()
    '    currentform = ChildForm
    '    ChildForm.TopLevel = False
    '    ChildForm.FormBorderStyle = FormBorderStyle.None
    '    ChildForm.Dock = DockStyle.Fill
    '    PanelChildform.Controls.Add(ChildForm)
    '    PanelChildform.Tag = ChildForm
    '    ChildForm.BringToFront()
    '    ChildForm.Show()
    'End Sub
    'Private Sub MenuSystem_Click(sender As Object, e As EventArgs) Handles MenuSystem.Click
    '    ShowSubMunu(PanelSystemSideMenu)
    'End Sub

    'Private Sub MenuTrace_Click(sender As Object, e As EventArgs) Handles MenuTrace.Click
    '    ShowSubMunu(PanelTraceSideMenu)
    'End Sub

    'Private Sub MenuMAttorney_Click(sender As Object, e As EventArgs) Handles MenuMAttorney.Click

    '    OpenChildForm(New frmMAttorney())

    '    HideSubMunu()
    'End Sub

    'Private Sub MenuMLawDealer_Click(sender As Object, e As EventArgs) Handles MenuMLawDealer.Click
    '    OpenChildForm(New frmMLawDealer())

    '    HideSubMunu()
    'End Sub

    'Private Sub MenuMLawer_Click(sender As Object, e As EventArgs) Handles MenuMLawer.Click
    '    OpenChildForm(New frmMLawer())

    '    HideSubMunu()
    'End Sub

    'Private Sub MenuMLegalType_Click(sender As Object, e As EventArgs) Handles MenuMLegalType.Click
    '    OpenChildForm(New FrmCheck())

    '    HideSubMunu()
    'End Sub

    'Private Sub MenuMLegalStep_Click(sender As Object, e As EventArgs) Handles MenuMLegalStep.Click
    '    OpenChildForm(New FrmCheck())

    '    HideSubMunu()
    'End Sub

    'Private Sub MenuMLegalFlow_Click(sender As Object, e As EventArgs) Handles MenuMLegalFlow.Click
    '    OpenChildForm(New FrmCheck())

    '    HideSubMunu()
    'End Sub

    'Private Sub MenulegalResult_Click(sender As Object, e As EventArgs) Handles MenulegalResult.Click
    '    OpenChildForm(New FrmCheck())

    '    HideSubMunu()
    'End Sub

    'Private Sub MenuLegalProcess_Click(sender As Object, e As EventArgs) Handles MenuLegalProcess.Click
    '    ShowSubMunu(PanelLegalProcessMenu)
    'End Sub

    'Private Sub MemuQueyReport_Click(sender As Object, e As EventArgs) Handles MemuQueyReport.Click
    '    ShowSubMunu(PanelQueyReportMenu)
    'End Sub

    'Private Sub MenuTransfer_Click(sender As Object, e As EventArgs) Handles MenuTransfer.Click
    '    OpenChildForm(New FrmTransfer())

    '    HideSubMunu()
    'End Sub

    'Private Sub MenuAssignWork_Click(sender As Object, e As EventArgs) Handles MenuAssignWork.Click

    'End Sub

    'Private Sub MenuLedalProcess_Click(sender As Object, e As EventArgs) Handles MenuLedalProcess.Click
    '    OpenChildForm(New FrmCheck())

    '    HideSubMunu()
    'End Sub

    'Private Sub MenuLetterOut_Click(sender As Object, e As EventArgs) Handles MenuLetterOut.Click
    '    OpenChildForm(New frmrpLetterOut())

    '    HideSubMunu()
    'End Sub
End Class
