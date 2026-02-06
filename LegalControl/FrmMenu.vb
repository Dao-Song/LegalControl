Imports System.Drawing
Imports System.Windows.Forms
Public Class FrmMenu

    Public status As Integer

    Private Sub FrmMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MainConnect()
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is MdiClient Then
                ctrl.BackColor = Color.WhiteSmoke
            End If
        Next
        FrmLogin.Hide()
    End Sub

    Private Sub ExitProgramToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitProgramToolStripMenuItem.Click
        Dim allclose As Boolean = True
        For Each x As Form In My.Application.OpenForms
            If x.IsHandleCreated And Not x.Name.Contains("FrmMenu") And Not x.Name.Contains("frmMain") And Not x.Name.Contains("FrmLogin") Then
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

    Private Sub lbllogout_Click(sender As Object, e As EventArgs)
        Dim allclose As Boolean = True
        For Each x As Form In My.Application.OpenForms
            If x.IsHandleCreated And Not x.Name.Contains("FrmMenu") And Not x.Name.Contains("frmMain") And Not x.Name.Contains("FrmLogin") Then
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

    Private Sub tsmCheck_Click(sender As Object, e As EventArgs) Handles tsmCheck.Click
        FrmCheck.MdiParent = Me
        FrmCheck.FindId = "SUE-L1"
        FrmCheck.Show()
    End Sub

    Private Sub MenuPrintContract_Click(sender As Object, e As EventArgs)
        FrmPrintContract.MdiParent = Me
        FrmPrintContract.Show()
    End Sub

    Private Sub MenuTransfer_Click(sender As Object, e As EventArgs) Handles MenuTransfer.Click
        FrmTransfer.MdiParent = Me

        FrmTransfer.Show()
        'FrmCheckAtt.MdiParent = Me
        'FrmCheckAtt.FindId = "TRANSFER"
        'FrmCheckAtt.Show()
    End Sub

    Private Sub PrintToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrintToolStripMenuItem.Click
        FrmPrintContract.MdiParent = Me
        FrmPrintContract.Show()
    End Sub

    Private Sub QueryOutstandingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QueryOutsToolStripMenuItem.Click
        frmSearch.MdiParent = Me
        frmSearch.Show()
    End Sub

    Private Sub MenuFollow_Click(sender As Object, e As EventArgs) Handles MenuFollow.Click
        FrmCheckAtt.MdiParent = Me
        FrmCheckAtt.FindId = "FOLLOW"
        FrmCheckAtt.Show()
    End Sub

    Private Sub MenuMLawDealer_Click(sender As Object, e As EventArgs) Handles MenuMLawDealer.Click
        frmMLawDealer.MdiParent = Me
        frmMLawDealer.Show()
    End Sub

    Private Sub MenuMAttorney_Click(sender As Object, e As EventArgs) Handles MenuMAttorney.Click
        frmMAttorney.MdiParent = Me
        frmMAttorney.Show()
    End Sub

    Private Sub MenuMLawer_Click(sender As Object, e As EventArgs) Handles MenuMLawer.Click
        frmMLawer.MdiParent = Me
        frmMLawer.Show()
    End Sub


    Private Sub MenuTransferlegal_Click(sender As Object, e As EventArgs) Handles MenuTransferlegal.Click

        FrmCheckAtt.MdiParent = Me
        FrmCheckAtt.FindId = "LEGAL"
        FrmCheckAtt.Show()
    End Sub

    Private Sub MenuMLegalType_Click(sender As Object, e As EventArgs) Handles MenuMLegalType.Click
        frmMLegalType.MdiParent = Me
        frmMLegalType.Show()
    End Sub

    Private Sub MenuMLegalFlow_Click(sender As Object, e As EventArgs) Handles MenuMLegalFlow.Click
        frmMLegalFlow.MdiParent = Me
        frmMLegalFlow.Show()
    End Sub

    Private Sub MenuLetterOut_Click(sender As Object, e As EventArgs) Handles MenuLetterOut.Click
        frmOutLetter.MdiParent = Me
        frmOutLetter.Show()
    End Sub

    Private Sub MenuMLegalStep_Click(sender As Object, e As EventArgs) Handles MenuMLegalStep.Click
        frmMLegalStep.MdiParent = Me
        frmMLegalStep.Show()
    End Sub

    Private Sub MenuAssignment_Click(sender As Object, e As EventArgs) Handles MenuAssignment.Click
        frmSChangeAssign.MdiParent = Me
        frmSChangeAssign.Show()
    End Sub

    Private Sub MenulegalResult_Click(sender As Object, e As EventArgs) Handles MenulegalResult.Click
        FrmLegalResult.MdiParent = Me
        FrmLegalResult.Show()
    End Sub


End Class