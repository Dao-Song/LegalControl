Imports System.Drawing.Text
Public Class FrmMainMenu

    Dim pfc As New PrivateFontCollection()
    Dim pfcH As New PrivateFontCollection()
    'Private DefaultControlSizes As New Dictionary(Of Control, CtrlInfo)
    'Private FormDefaultClientSize As Size
    'Private originalFormSize As Size
    'Private originalControlBounds As New Dictionary(Of Control, RectangleF)

    Dim isMax, isEvntSus As Boolean
    Dim fW, fH As Integer
    Dim strFntName As String

    Dim fnt As Font
    Dim reScale As Double

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim allclose As Boolean = True
        For Each x As Form In My.Application.OpenForms
            If x.IsHandleCreated And Not x.Name.Contains("FrmMainMenu") And Not x.Name.Contains("FrmMainMenu") And Not x.Name.Contains("FrmLogin") Then
                allclose = False
            End If
        Next
        If allclose Then
            cSql = "update mUser set FlagIU = 'N' where UserID = '" & cUserID & "'"
            modCommon.GetExecuteDataTable1(cSql)
            End
        Else
            MsgBox("กรุณาปิดหน้าจอทั้งหมดก่อนออกจากโปรแกรม")

        End If

    End Sub
    ''================================================================
    Private Sub FrmMainMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.WindowState = FormWindowState.Maximized

        MainConnect()
        FrmLogin.Hide()
        HideSubMunu()
        LoadFont()
        SetMDIMenu()
        'TextDateCNV(Format(Date.Now, "dd/MM/yyyy")) & vbCrLf & 
        lblUserUse.Text = "ผู้ใช้งาน : " & cUserName
        '-------------------------------------------------------------
        '' เก็บขนาด Form ต้นฉบับ
        'originalFormSize = Me.Size
        'StoreControlBounds(Me)
        '-------------------------------------------------------------
        'Dim cName As String = ""
        'Dim Split As String = ""
        'cName = Command$()
        'If cName = "" Then
        '    MsgBox("Error for Open this Program", MsgBoxStyle.Critical)
        '    End
        'End If

        'cUserID = Strings.Left(cName, InStr(1, cName, " ", vbTextCompare) - 1)
        'Split = Strings.Right(cName, (Len(cName) - Len(cUserID) - 1))
        'cUserGroup = Strings.Left(Split, InStr(1, Split, " ", vbTextCompare) - 1)
        'Split = Strings.Right(Split, (Len(Split) - Len(cUserGroup) - 1))
        'cUserLevel = Strings.Left(Split, InStr(1, Split, " ", vbTextCompare) - 1)
        'cUserRole = Strings.Right(Split, (Len(Split) - Len(cUserLevel) - 1))
        ''----------------------------------------------------------------
        ''cUserID = "ISPM"
        ''cUserGroup = "X"
        ''cUserLevel = "A"
        ''cUserRole = "ALL"
        'LoadEmbeddedFont()
    End Sub
    Private pfTH As New PrivateFontCollection()

    Private Sub LoadEmbeddedFont()
        '' อ่านฟอนต์จาก Resource เป็น Byte Array
        'Dim fontData() As Byte = My.Resources.AnantasonCondensed
        'Dim fontPtr As IntPtr = Marshal.AllocCoTaskMem(fontData.Length)
        'Marshal.Copy(fontData, 0, fontPtr, fontData.Length)

        '' โหลดฟอนต์ลง PrivateFontCollection
        'pfTH.AddMemoryFont(fontPtr, fontData.Length)

        '' ปล่อย memory pointer
        'Marshal.FreeCoTaskMem(fontPtr)
    End Sub

    'Private Sub FrmMainMenu_Closed(sender As Object, e As EventArgs) Handles MyBase.Closed
    '    Dim allclose As Boolean = True
    '    For Each x As Form In My.Application.OpenForms
    '        If x.IsHandleCreated And Not x.Name.Contains("FrmMainMenu") And Not x.Name.Contains("frmMain") And Not x.Name.Contains("FrmLogin") Then
    '            allclose = False
    '        End If
    '    Next
    '    If allclose Then
    '        cSql = "update mUser set FlagIU = 'N' where UserID = '" & cUserID & "'"
    '        modCommon.GetExecuteDataTable1(cSql)
    '        End
    '    Else
    '        If MessageBox.Show("คุณต้องการปิดโปรแกรมใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
    '            cSql = "update mUser set FlagIU = 'N' where UserID = '" & cUserID & "'"
    '            modCommon.GetExecuteDataTable1(cSql)
    '            End
    '        Else
    '            Dim frmForm2 As New FrmMainMenu
    '            frmForm2.ShowDialog()

    '        End If
    '    End If

    'End Sub
    Private Sub FrmMainMenu_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing

        If MessageBox.Show("คุณต้องการปิดโปรแกรมใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            cSql = "update mUser set FlagIU = 'N' where UserID = '" & cUserID & "'"
            modCommon.GetExecuteDataTable1(cSql)
            Application.Exit()
        Else
            e.Cancel = True
        End If

    End Sub
    Private Sub SetMDIMenu()
        Hide_All_Menu()
        SetAuthMenu("C")
    End Sub
    Private Sub Hide_All_Menu()
        HideMunu()
    End Sub

    Private Sub SetAuthMenu(asGrop)
        Dim chkSeqM As Integer = 1
        Dim chkM As Integer = 0
        cSql = "Select Substring(a.MenuID,1,1) as MeunID,MenuLink from mAuth a,
                   mMenu b where a.MenuID = b.Menuid 
                   And ltrim(rtrim(a.RoleID)) ='" & Trim(cUserRole) & "' 
                   And a.MenuGroup='" & asGrop & "' 
                   Order by b.MenuID  "
        dt1 = GetExecuteDataTable1(cSql)
        If cUserRole = "ALL" Then
            ShowMunu()
        Else
            For i = 0 To dt1.Rows.Count - 1
                If dt1.Rows(i).Item(0) = "1" Then
                    MenuSystem.Visible = True
                    SetSeparatorMenu(asGrop, dt1.Rows(i).Item(0))
                ElseIf dt1.Rows(i).Item(0) = "2" Then
                    MenuTrace.Visible = True
                    SetSeparatorMenu(asGrop, dt1.Rows(i).Item(0))
                ElseIf dt1.Rows(i).Item(0) = "3" Then
                    MenuLegalProcess.Visible = True
                    SetSeparatorMenu(asGrop, dt1.Rows(i).Item(0))
                ElseIf dt1.Rows(i).Item(0) = "4" Then
                    MemuJuristic.Visible = True
                    SetSeparatorMenu(asGrop, dt1.Rows(i).Item(0))
                ElseIf dt1.Rows(i).Item(0) = "5" Then
                    MemuQueyReport.Visible = True
                    SetSeparatorMenu(asGrop, dt1.Rows(i).Item(0))
                End If
            Next
        End If

        dt1.Dispose()
    End Sub
    Private buttonContextMenu As ContextMenu
    Private Sub SetSeparatorMenu(asGrop As String, MenuID As String)
        cSql = "SELECT b.MenuID,MenuLink from mMenu b
                        where b.MenuGroup='" & asGrop & "'  and Substring(b.MenuID,1,1) ='" & Trim(MenuID) & "'
                        and b.MenuID not in "
        cSql &= "(Select a.MenuID from mAuth a,
                   mMenu b where a.MenuID = b.Menuid 
                   And ltrim(rtrim(a.RoleID)) ='" & Trim(cUserRole) & "' 
                   And a.MenuGroup='" & asGrop & "'  and Substring(a.MenuID,1,1) ='" & Trim(MenuID) & "'
                   ) Order by b.MenuID  "
        dt2 = GetExecuteDataTable1(cSql)
        For i = 0 To dt2.Rows.Count - 1
            Dim ctrl As Control = Me.GetNextControl(Me, True)
            Do Until ctrl Is Nothing
                If TypeOf ctrl Is Button AndAlso ctrl.Name = Trim(dt2.Rows(i).Item(1)) Then
                    ctrl.Visible = False
                End If
                ctrl = Me.GetNextControl(ctrl, True)
            Loop
        Next
        dt2.Dispose()

    End Sub


    ''=====================================================
    Private Sub LoadFont()
        pfcH.AddFontFile(Application.StartupPath & "\FontAn\Anantason-Condensed.ttf")
        lblUserUse.Font = New Font(pfcH.Families(0), 8, FontStyle.Bold)
        Me.btnExit.Font = New Font(pfcH.Families(0), 9, FontStyle.Bold)
        Me.MenuSystem.Font = New Font(pfcH.Families(0), 9, FontStyle.Bold)
        Me.MenuTrace.Font = New Font(pfcH.Families(0), 9, FontStyle.Bold)
        Me.MenuLegalProcess.Font = New Font(pfcH.Families(0), 9, FontStyle.Bold)
        Me.MemuQueyReport.Font = New Font(pfcH.Families(0), 9, FontStyle.Bold)
        Me.MemuJuristic.Font = New Font(pfcH.Families(0), 9, FontStyle.Bold)

        'FontStyle.Regular
        pfc.AddFontFile(Application.StartupPath & "\FontAn\Anantason-Condensed.ttf")
        Me.MenuCheckLoan.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuMAttorney.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuMLawDealer.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuMLawer.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuMLegalType.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuMLegalStep.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuMLegalFlow.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenulegalResult.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuExpense.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuLetterOut.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuTransferlegal.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuTransfer.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuLedalProcess.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuProcessAdjudge.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuLawGroup.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuDocuments.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuCase.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuContractJuristic.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuOtherReport.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuOtherDocument.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuMAuthDealer.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuSetupEmail.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuProsecutionAppr.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
        Me.MenuApproveProsecution.Font = New Font(pfc.Families(0), 9, FontStyle.Bold)
    End Sub
    Private Sub HideMunu()
        MenuSystem.Visible = False
        MenuTrace.Visible = False
        MenuLegalProcess.Visible = False
        MemuJuristic.Visible = False
        MemuQueyReport.Visible = False
    End Sub
    Private Sub ShowMunu()
        MenuSystem.Visible = True
        MenuTrace.Visible = True
        MenuLegalProcess.Visible = True
        MemuJuristic.Visible = True
        MemuQueyReport.Visible = True
    End Sub
    Private Sub HideSubMunu()
        PanelSystemSideMenu.Visible = False
        PanelTraceSideMenu.Visible = False
        PanelLegalProcessMenu.Visible = False
        PanelQueyReportMenu.Visible = False
        PanelContractJuristicMenu.Visible = False
    End Sub
    Private Sub ShowSubMunu(submenu As Panel)
        If submenu.Visible = False Then
            HideSubMunu()
            submenu.Visible = True
        Else
            submenu.Visible = False
        End If
    End Sub
    Private currentform As Form = Nothing
    Public ChForm As Form
    'Private Sub OpenChildForm(ChildForm As Form)
    '    ChForm = ChildForm
    '    If currentform IsNot Nothing Then currentform.Close()
    '    currentform = ChildForm
    '    ChildForm.TopLevel = False
    '    ChildForm.FormBorderStyle = FormBorderStyle.None
    '    ChildForm.Dock = DockStyle.Fill
    '    MenueExecutionProceeding.Controls.Add(ChildForm)
    '    MenueExecutionProceeding.Tag = ChildForm
    '    ChildForm.BringToFront()
    '    ChildForm.Show()
    'End Sub
    Private Sub OpenChildForm(ChildForm As Form)
        If currentform IsNot Nothing Then
            currentform.Close()
            currentform.Dispose()
        End If

        currentform = ChildForm

        With ChildForm
            .TopLevel = False
            .FormBorderStyle = FormBorderStyle.None
            .Dock = DockStyle.Fill
        End With

        MenueExecutionProceeding.Controls.Clear()
        MenueExecutionProceeding.Controls.Add(ChildForm)
        MenueExecutionProceeding.Tag = ChildForm
        ChildForm.Show()
        ChildForm.BringToFront()
    End Sub
    Private Sub MenuSystem_Click(sender As Object, e As EventArgs) Handles MenuSystem.Click
        ShowSubMunu(PanelSystemSideMenu)
    End Sub

    Private Sub MenuTrace_Click(sender As Object, e As EventArgs) Handles MenuTrace.Click
        ShowSubMunu(PanelTraceSideMenu)
    End Sub

    Private Sub MenuMAttorney_Click(sender As Object, e As EventArgs) Handles MenuMAttorney.Click

        OpenChildForm(New frmMAttorney())

        HideSubMunu()
    End Sub

    Private Sub MenuMLawDealer_Click(sender As Object, e As EventArgs) Handles MenuMLawDealer.Click
        OpenChildForm(New frmMLawDealer())

        HideSubMunu()
    End Sub

    Private Sub MenuMLawer_Click(sender As Object, e As EventArgs) Handles MenuMLawer.Click
        OpenChildForm(New frmMLawer())

        HideSubMunu()
    End Sub

    Private Sub MenuMLegalType_Click(sender As Object, e As EventArgs) Handles MenuMLegalType.Click
        OpenChildForm(New frmMLegalType())

        HideSubMunu()
    End Sub

    Private Sub MenuMLegalStep_Click(sender As Object, e As EventArgs) Handles MenuMLegalStep.Click
        OpenChildForm(New frmMLegalStep())

        HideSubMunu()
    End Sub

    Private Sub MenuMLegalFlow_Click(sender As Object, e As EventArgs) Handles MenuMLegalFlow.Click
        OpenChildForm(New frmMLegalFlow())

        HideSubMunu()
    End Sub

    Private Sub MenulegalResult_Click(sender As Object, e As EventArgs) Handles MenulegalResult.Click
        OpenChildForm(New FrmLegalResult())

        HideSubMunu()
    End Sub

    Private Sub MenuLegalProcess_Click(sender As Object, e As EventArgs) Handles MenuLegalProcess.Click
        ShowSubMunu(PanelLegalProcessMenu)
    End Sub

    Private Sub MemuQueyReport_Click(sender As Object, e As EventArgs) Handles MemuQueyReport.Click
        ShowSubMunu(PanelQueyReportMenu)
    End Sub
    Private Sub MemuJuristic_Click(sender As Object, e As EventArgs) Handles MemuJuristic.Click
        ShowSubMunu(PanelContractJuristicMenu)
    End Sub

    Private Sub MenuTransfer_Click(sender As Object, e As EventArgs) Handles MenuTransfer.Click
        OpenChildForm(New FrmTransfer())

        HideSubMunu()
    End Sub

    Private Sub MenuLedalProcess_Click(sender As Object, e As EventArgs) Handles MenuLedalProcess.Click
        OpenChildForm(New FrmCheck())

        HideSubMunu()
    End Sub

    Private Sub MenuProcessAdjudge_Click(sender As Object, e As EventArgs) Handles MenuProcessAdjudge.Click
        OpenChildForm(New FrmCheckAdjudge())

        HideSubMunu()
    End Sub

    Private Sub MenuLetterOut_Click(sender As Object, e As EventArgs) Handles MenuLetterOut.Click
        'ออกหนังสือแจ้งเตือน
        Dim frm As New FrmLetterOut
        frm.LblMenu.Text = "ออกหนังสือแจ้งเตือน"
        OpenChildForm(frm)

        HideSubMunu()
    End Sub

    'Private Sub MenuDebtCorrection_Click(sender As Object, e As EventArgs) Handles MenuDebtCorrection.Click
    '    'แจ้งแก้ไขหนี้
    '    Dim frm As New FrmLetterOut
    '    frm.LblMenu.Text = "เแจ้งแก้ไขหนี้"
    '    OpenChildForm(frm)

    '    HideSubMunu()
    'End Sub

    Private Sub MenuTransferlegal_Click(sender As Object, e As EventArgs) Handles MenuTransferlegal.Click
        OpenChildForm(New FrmCheckAtt("TransferLegal"))

        HideSubMunu()
    End Sub
    Private Sub MenuProsecutionAppr_Click(sender As Object, e As EventArgs) Handles MenuProsecutionAppr.Click
        OpenChildForm(New FrmCheckAtt("ProsecutionAppr"))

        HideSubMunu()
    End Sub

    Private Sub MenuApproveProsecution_Click(sender As Object, e As EventArgs) Handles MenuApproveProsecution.Click
        OpenChildForm(New FrmCheckAtt("ApproveProsecution"))

        HideSubMunu()
    End Sub

    'Private Sub MenuAssignment_Click(sender As Object, e As EventArgs) Handles MenuAssignment.Click

    'End Sub

    'Private Sub MenuFollow_Click(sender As Object, e As EventArgs) Handles MenuFollow.Click

    'End Sub

    Private Sub MenuExecutionProceeding_Click(sender As Object, e As EventArgs)
        OpenChildForm(New FrmTransfer())

        HideSubMunu()
    End Sub
    Private Sub MenuBankrupt_Click(sender As Object, e As EventArgs)
        OpenChildForm(New FrmTransfer())

        HideSubMunu()
    End Sub

    Private Sub MenuCheckLoan_Click(sender As Object, e As EventArgs) Handles MenuCheckLoan.Click
        OpenChildForm(New FrmCheckLoan())

        HideSubMunu()
    End Sub

    Private Sub MenuExpense_Click(sender As Object, e As EventArgs) Handles MenuExpense.Click
        OpenChildForm(New FrmExpense())

        HideSubMunu()
    End Sub

    Private Sub MenuDocuments_Click(sender As Object, e As EventArgs) Handles MenuDocuments.Click
        OpenChildForm(New ReportOpenFile())

        HideSubMunu()
    End Sub

    Private Sub MenuLawGroup_Click(sender As Object, e As EventArgs) Handles MenuLawGroup.Click
        OpenChildForm(New FrmLawGroup())

        HideSubMunu()
    End Sub

    Private Sub MenuCase_Click(sender As Object, e As EventArgs) Handles MenuCase.Click
        OpenChildForm(New ReportCase())

        HideSubMunu()
    End Sub

    Private Sub MenuContractJuristic_Click(sender As Object, e As EventArgs) Handles MenuContractJuristic.Click
        OpenChildForm(New frmAppvJuristic())

        HideSubMunu()
    End Sub

    Private Sub MenuOtherReport_Click(sender As Object, e As EventArgs) Handles MenuOtherReport.Click
        OpenChildForm(New frmReportAuth())

        HideSubMunu()
    End Sub

    Private Sub MenuOtherDocument_Click(sender As Object, e As EventArgs) Handles MenuOtherDocument.Click
        OpenChildForm(New frmCollOtherDoc())

        HideSubMunu()
    End Sub

    Private Sub MenuCustomer_Click(sender As Object, e As EventArgs) Handles MenuCustomer.Click
        OpenChildForm(New frmmCustList())

        HideSubMunu()
    End Sub

    Private Sub MenuGroupCase_Click(sender As Object, e As EventArgs) Handles MenuGroupCase.Click
        OpenChildForm(New FrmLawGroupCase())

        HideSubMunu()
    End Sub

    Private Sub MenuMAuthDealer_Click(sender As Object, e As EventArgs) Handles MenuMAuthDealer.Click
        OpenChildForm(New frmMAuthDealer())
        'OpenChildForm(New frmMAttorney())
        HideSubMunu()
    End Sub

    Private Sub MenuSetupEmail_Click(sender As Object, e As EventArgs) Handles MenuSetupEmail.Click
        OpenChildForm(New frmMSetupEmail())

        HideSubMunu()
    End Sub
    'Private Sub FrmMainMenu_ResizeEnd(sender As Object, e As System.EventArgs) Handles Me.ResizeEnd
    '    If isEvntSus Then Exit Sub
    '    Dim K, L As Integer
    '    K = ClientSize.Width : L = ClientSize.Height
    '    If K = fW And L = fH Then
    '        Exit Sub
    '    ElseIf K = fW And Not L = fH Then
    '        ClientSize = New Size(CInt(L / 0.75), L)
    '    ElseIf Not K = fW And L = fH Then
    '        ClientSize = New Size(K, CInt(K * 0.75))
    '    ElseIf Not K = fW And Not L = fH Then
    '        If K / L < 1.333333 Then
    '            ClientSize = New Size(K, CInt(K * 0.75))
    '        Else
    '            ClientSize = New Size(CInt(L / 0.75), L)
    '        End If
    '    End If
    '    ' My.Settings.FrmSz = ClientSize.Width.ToString & "," & ClientSize.Height.ToString

    '    Invalidate()
    'End Sub
    'Private Sub FrmMainMenu_SizeChanged(sender As Object, e As System.EventArgs) Handles Me.SizeChanged
    '    If WindowState = FormWindowState.Minimized Then Exit Sub
    '    If isMax Then
    '        isMax = False
    '        Invalidate()
    '    End If
    '    If WindowState = FormWindowState.Maximized Then
    '        isMax = True
    '        Invalidate()
    '    End If
    'End Sub
    ''==========ย่อ/ขยาย Controls อัตโนมัติเมื่อ Form ขนาดเปลี่ยน=========================================
    'Private Sub StoreControlBounds(parent As Control)
    '    For Each ctrl As Control In parent.Controls
    '        ' ใช้ RectangleF เพื่อคำนวณ float
    '        originalControlBounds(ctrl) = New RectangleF(ctrl.Left / originalFormSize.Width,
    '                                                ctrl.Top / originalFormSize.Height,
    '                                                ctrl.Width / originalFormSize.Width,
    '                                                ctrl.Height / originalFormSize.Height)
    '        If ctrl.Controls.Count > 0 Then
    '            StoreControlBounds(ctrl)
    '        End If
    '    Next

    'End Sub
    'Private Sub FrmMainMenu_Resize(sender As Object, e As EventArgs) Handles Me.Resize
    '    Dim wRatio As Single = Me.Width / originalFormSize.Width
    '    Dim hRatio As Single = Me.Height / originalFormSize.Height
    '    Dim scale As Single = Math.Min(wRatio, hRatio) ' ปรับ font ตามสัดส่วนที่เล็กที่สุด

    '    For Each ctrl As Control In originalControlBounds.Keys
    '        Dim r As RectangleF = originalControlBounds(ctrl)
    '        ctrl.SetBounds(CInt(r.X * Me.Width),
    '                   CInt(r.Y * Me.Height),
    '                   CInt(r.Width * Me.Width),
    '                   CInt(r.Height * Me.Height))
    '        ' ปรับ font scale
    '        If ctrl.Font IsNot Nothing Then
    '            ctrl.Font = New Font(ctrl.Font.FontFamily, ctrl.Font.Size * scale, ctrl.Font.Style)
    '        End If
    '    Next
    'End Sub
    'Private Sub FrmMainMenu_Resize(sender As Object, e As EventArgs) Handles Me.Resize
    '    Dim widthRatio As Single = If(originalFormSize.Width > 0, Me.Width / originalFormSize.Width, 1)
    '    Dim heightRatio As Single = If(originalFormSize.Height > 0, Me.Height / originalFormSize.Height, 1)
    '    Dim scale As Single = Math.Min(widthRatio, heightRatio)

    '    ' ปรับตำแหน่งและขนาด Controls
    '    For Each ctrl As Control In originalControlBounds.Keys
    '        Dim r As RectangleF = originalControlBounds(ctrl)
    '        ctrl.SetBounds(CInt(r.X * Me.Width), CInt(r.Y * Me.Height),
    '                   CInt(r.Width * Me.Width), CInt(r.Height * Me.Height))
    '    Next
    '    If scale <= 0 Then scale = 0.1F
    '    ' ปรับ font ของ Label / Button
    '    SetLabelFont2(Me, scale)

    '    ' ปรับ DataGridView ให้พอดี
    '    For Each dgv As DataGridView In Me.Controls.OfType(Of DataGridView)
    '        dgv.Dock = DockStyle.Fill
    '        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    '        dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    '    Next
    'End Sub



End Class
