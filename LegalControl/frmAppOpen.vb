Imports System.IO
Imports Syncfusion.DocIO.DLS

Imports Excel = Microsoft.Office.Interop.Excel

Public Class FrmAppOpen
    Dim _FindId As String
    Dim _FindType As String
    Dim xTopup As Double
    Dim xOldContract As String
    Dim xEventINT As String
    Dim xMaxINT As String
    Dim xCheckExtend As Boolean = True
    Dim xOldAppID As String
    Dim xCheckCombinedColl As Boolean = False
    Dim xCollRequest As String

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property

    Public Property FindType() As String
        Get
            Return _FindType
        End Get
        Set(ByVal value As String)
            _FindType = value
        End Set
    End Property

    Private Sub FrmAppOpen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PnAppDetail.Size = New Size(1173, 521)
        PnCollateInfo.Size = New Size(1173, 521)
        PnAttach.Size = New Size(1173, 521)
        PnApproved.Size = New Size(1173, 521)
        PnCustInfo.Size = New Size(1173, 521)
        pnConfirmLoan.Size = New Size(1173, 521)
        MenuPrintCon.Visible = False
        MenuSignCon.Visible = False

        TabApprove.TabPages.RemoveAt(1)

        If FindId = "APPROVEapp" Or FindId = "PRINT" Or FindId = "SIGNcontract" Then
            lblConNo.Enabled = True
        Else
            lblConNo.Enabled = False
        End If
        If FindId = "SENDapp" Then
            LabelHead.Text = "   Pending Approval Application"
            btnSend.Text = "Send"
            btnSend.Enabled = True
            btnSendBackConfirm.Visible = True
            'btnSendBackHis.Visible = False
            cmbSendBackTo.Items.Remove("Pending Approval Application")
            pnBorrowDet.Enabled = False
            btnSave.Enabled = False
            btnPrint.Enabled = False
            PanelColl.Enabled = False
            dgvSelectColl.Enabled = True
            TCollDetail.Enabled = False
            PanelAppInfo.Enabled = False
            PanelAppinf.Enabled = False
            PanelBorrow.Enabled = False
            cmdFindCust.Enabled = False
            MaskAppDate.Enabled = False
            CmbLoanOff.Enabled = False

            LockPanelInt()
            lblcon.Visible = False
            lblConNo.Visible = False
            PanelOneInt.Enabled = False
            PanelJudge.Visible = True
            btnClearInt.Visible = False
            'findidapprove
        ElseIf FindId = "REVIEWapp" Then
            LabelHead.Text = "   Review Application"
            btnSend.Text = "Review"
            btnSend.Enabled = True
            btnSendBackConfirm.Visible = True

            cmbSendBackTo.Items.Remove("Pending Approval Application")
            cmbSendBackTo.Items.Remove("Review Loan Application")
            pnBorrowDet.Enabled = False
            btnSave.Enabled = False
            btnPrint.Enabled = False
            PanelColl.Enabled = False
            dgvSelectColl.Enabled = True

            TCollDetail.Enabled = False
            PanelAppInfo.Enabled = False
            PanelAppinf.Enabled = False
            PanelBorrow.Enabled = False
            cmdFindCust.Enabled = False
            MaskAppDate.Enabled = False
            CmbLoanOff.Enabled = False

            LockPanelInt()

            lblcon.Visible = False
            lblConNo.Visible = False
            PanelOneInt.Enabled = False
            PanelJudge.Visible = True
            btnClearInt.Visible = False
            'findidapprove
        ElseIf FindId = "APPROVEapp" Then
            LabelHead.Text = "   Approval details "
            dgvApproveHis.Columns(13).Visible = True

            btnCLsendback.Text = "Un-Review"
            btnSave.Enabled = False
            btnPrint.Enabled = False

            pnBorrowDet.Enabled = False
            PanelColl.Enabled = False
            dgvSelectColl.Enabled = True
            TCollDetail.Enabled = False
            PanelAppInfo.Enabled = False
            PanelBorrow.Enabled = False
            cmdFindCust.Enabled = False
            MaskAppDate.Enabled = False
            CmbLoanOff.Enabled = False
            LockPanelInt()

            lblcon.Visible = True
            lblConNo.Visible = True
            PanelOneInt.Enabled = False
            PanelJudge.Visible = True

            btnClearInt.Visible = False

            PnApproved.Visible = True
            PnApproved.Location = New Point(2, 2)
            TabMainControl.SelectedIndex = 3

            'ElseIf FindId = "SIGNapp" And txtStatus.Text = "A" Then
        ElseIf FindId = "PRINT" Then
            LabelHead.Text = "   Print Contract Process"
            MenuPrintCon.Visible = True
            MenuSignCon.Visible = False
            MenuQuerySign.Visible = False

            'txtAppraisalPrice.Enabled = False
            'txtAppraisalDate.Enabled = False

            PanelJudge.Visible = True
            'แบบเก่า PanelJudge.Visible = False
            pnBorrowDet.Enabled = False
            btnSave.Enabled = False
            btnPrint.Enabled = False
            PanelColl.Enabled = False
            dgvSelectColl.Enabled = True

            TCollDetail.Enabled = False
            PanelAppInfo.Enabled = False
            PanelBorrow.Enabled = False
            cmdFindCust.Enabled = False
            MaskAppDate.Enabled = True
            CmbLoanOff.Enabled = False
            PanelAppinf.Enabled = False
            PanelDraw.Visible = True

            'btnSaveDraw.Enabled = True
            If CmbDrawType.SelectedIndex = 0 Then
                btnSaveDraw.Enabled = False
                PanelDraw.Enabled = False
                DgvDraw.Columns(4).Visible = False
            Else
                btnSaveDraw.Enabled = True
                PanelDraw.Enabled = True
                DgvDraw.Columns(4).Visible = True
            End If

            LockPanelInt()

            lblcon.Visible = True
            lblConNo.Visible = True
            PanelOneInt.Enabled = False

            btnClearInt.Visible = False

            pnConfirmLoan.Visible = True
            pnConfirmLoan.Location = New Point(108, 150)
            pnConfirmLoan.Size = New Size(710, 321)
            pnConfirmLoan.BringToFront()
            btnPrintWord.Visible = True
            lblConfirm.Text = " Print Contract"

            MaskStart.Enabled = True
            MaskExpiry.Enabled = True
            MaskSign.Enabled = False
            MaskFinishInt.Enabled = False
            lblConfirm.Text = "Print Confirmation "

        ElseIf FindId = "SIGNcontract" Then
            LabelHead.Text = "   Complete Contract Process"
            PanelJudge.Visible = True
            MenuPrintCon.Visible = False
            MenuSignCon.Visible = True
            MenuQuerySign.Visible = False

            pnBorrowDet.Enabled = False
            btnSave.Enabled = False
            btnPrint.Enabled = False
            PanelColl.Enabled = False
            dgvSelectColl.Enabled = True

            TCollDetail.Enabled = False
            PanelAppInfo.Enabled = False
            PanelBorrow.Enabled = False
            cmdFindCust.Enabled = False
            MaskAppDate.Enabled = False
            CmbLoanOff.Enabled = False
            PanelAppinf.Enabled = False
            PanelDraw.Visible = True

            If CmbDrawType.SelectedIndex = 0 Then
                btnSaveDraw.Enabled = False
                PanelDraw.Enabled = False
                DgvDraw.Columns(4).Visible = False
            Else
                btnSaveDraw.Enabled = True
                PanelDraw.Enabled = True
                DgvDraw.Columns(4).Visible = True
            End If

            LockPanelInt()

            lblcon.Visible = True
            lblConNo.Visible = True
            PanelOneInt.Enabled = False
            btnClearInt.Visible = False

            pnConfirmLoan.Visible = True
            pnConfirmLoan.Location = New Point(108, 150)
            pnConfirmLoan.Size = New Size(710, 321)
            pnConfirmLoan.BringToFront()
            btnPrintWord.Visible = False
            lblConfirm.Text = " Complete Contract"
            MaskStart.Enabled = True
            MaskExpiry.Enabled = True
            MaskFinishInt.Enabled = True
            MaskSign.Enabled = True

            lblConfirm.Text = "Complete Contract Confirmation "

        ElseIf FindId = "OPENapp" Then
            LabelHead.Text = "    Application Entry"
            btnAppDone.Enabled = True
            PanelAppinf.Enabled = False

            If ChkMaincon.Checked = True Then
                unLockPanelInt()

                PanelOneInt.Enabled = False
            Else
                PanelOneInt.Enabled = True
                'LockPanelInt()
            End If
            lblcon.Visible = True
            lblConNo.Visible = True
            If txtSubEvent.Text = "RESTRUCTURE" Then
                lblConNo.Enabled = True
            End If
            PanelJudge.Visible = True

            CmbPayType.SelectedIndex = 0
            btnClearInt.Visible = True
            If CmbIntRate2.SelectedValue = "Fixed" Or CmbIntRate2.SelectedValue = "MLRF" Then
                txtBaseInt.Enabled = True
            Else
                txtBaseInt.Enabled = False
            End If
            If txtSubEvent.Text = "ISSUE" Or txtSubEvent.Text = "" Or txtSubEvent.Text = "ISSUE-R" Then
                lblConNo.Enabled = True
            End If
        ElseIf FindId = "Newapp" Then
            LabelHead.Text = "   New Application Entry"

            btnAppDone.Enabled = True
            rbAp1.Checked = True
            Dim saveDate As Date
            Dim GetDate As String = GetSaveDate()
            If Format(Now, "yyyy") > 2500 Then
                saveDate = Mid(GetDate, 1, 4) + 543 & Mid(GetDate, 5)
                'saveDate = GetDate
            Else
                saveDate = GetDate
            End If
            MaskAppDate.Value = saveDate

            If ChkMaincon.Checked = True Then
                unLockPanelInt()

                PanelOneInt.Enabled = False
            Else
                PanelOneInt.Enabled = True
                'LockPanelInt()
            End If

            lblcon.Visible = True
            lblConNo.Visible = True
            lblcon.Enabled = True
            lblConNo.Enabled = True
            PanelJudge.Visible = True
            PanelAppinf.Enabled = False

            CmbPayType.SelectedIndex = 0
            btnClearInt.Visible = True
            If CmbIntRate2.SelectedValue = "Fixed" Or CmbIntRate2.SelectedValue = "MLRF" Then
                txtBaseInt.Enabled = True
            Else
                txtBaseInt.Enabled = False
            End If
            If txtSubEvent.Text = "ISSUE" Or txtSubEvent.Text = "" Or txtSubEvent.Text = "ISSUE-R" Then
                lblConNo.Enabled = True
            End If
        ElseIf FindId = "COMPROMISE" Then
            LabelHead.Text = "   Loan Compromise Entry"

            PanelColl.Enabled = False

            Dim saveDate1 As Date
            Dim GetDate1 As String = GetSaveDate()
            If Format(Now, "yyyy") > 2500 Then
                saveDate1 = Mid(GetDate1, 1, 4) + 543 & Mid(GetDate1, 5)                'saveDate = GetDate
            Else
                saveDate1 = GetDate1
            End If
            MaskAppDate.Value = saveDate1

            If ChkMaincon.Checked = True Then
                unLockPanelInt()
                PanelOneInt.Enabled = False
            Else
                PanelOneInt.Enabled = True
                'LockPanelInt()
            End If

            'GetApplyTypeCompromise()
            txtAppPrice.ReadOnly = True
            txtAppAmount.ReadOnly = False

            lblcon.Visible = True
            lblConNo.Visible = True

            cmdFindCust.Enabled = False
            PanelBorrow.Enabled = False
            PanelJudge.Visible = True
            PanelAppinf.Enabled = False

            ShowBorrow()

            CmbPayType.SelectedIndex = 0
            btnClearInt.Visible = True
            If CmbIntRate2.SelectedValue = "Fixed" Or CmbIntRate2.SelectedValue = "MLRF" Then
                txtBaseInt.Enabled = True
            Else
                txtBaseInt.Enabled = False
            End If

        ElseIf FindId = "NewCompromise" Then
            LabelHead.Text = "   Loan Compromise Entry"

            Dim saveDate2 As Date
            Dim GetDate2 As String = GetSaveDate()
            If Format(Now, "yyyy") > 2500 Then
                saveDate2 = Mid(GetDate2, 1, 4) + 543 & Mid(GetDate2, 5)                'saveDate = GetDate
            Else
                saveDate2 = GetDate2
            End If
            MaskAppDate.Value = saveDate2

            If ChkMaincon.Checked = True Then
                unLockPanelInt()
                PanelOneInt.Enabled = False
            Else
                PanelOneInt.Enabled = True
                'LockPanelInt()
            End If
            PanelAppinf.Enabled = False
            lblcon.Visible = True
            lblConNo.Visible = True

            cmdFindCust.Enabled = False

            txtAppPrice.ReadOnly = True
            txtAppAmount.ReadOnly = False
            PanelColl.Enabled = False
            PanelBorrow.Enabled = False
            PanelJudge.Visible = True
            ShowBorrow()

            CmbPayType.SelectedIndex = 0
            btnClearInt.Visible = True
            If CmbIntRate2.SelectedValue = "Fixed" Or CmbIntRate2.SelectedValue = "MLRF" Then
                txtBaseInt.Enabled = True
            Else
                txtBaseInt.Enabled = False
            End If

        ElseIf FindId = "CLOSE" Then
            LabelHead.Text = "   Close Contract Entry"

            txtSendBackRem.Enabled = False
            pnBorrowDet.Enabled = False
            PanelDraw.Visible = True
            PanelDraw.Enabled = False
            pnConfirmLoanDet.Enabled = False

            btnSave.Enabled = False
            btnPrint.Enabled = True
            BtnAdjust.Enabled = False

            PanelColl.Enabled = False
            dgvSelectColl.Enabled = True

            pnConfirmLoanDet.Enabled = False

            TCollDetail.Enabled = False
            PanelAppInfo.Enabled = False
            PanelAppinf.Enabled = False

            PanelBorrow.Enabled = False
            cmdFindCust.Enabled = False
            MaskAppDate.Enabled = False
            CmbLoanOff.Enabled = False
            PanelJudge.Enabled = False
            LockPanelInt()

            PanelMulti.Enabled = True
            PanelOneInt.Enabled = False
            btnClearInt.Visible = False

            btnPicture.Enabled = False
            txtPicName.Enabled = False
            txtPicID.Enabled = False
            txtPicDesc.Enabled = False
            txtGLink.Enabled = False
            txtPicPurpose.Enabled = False
            btnSaveAttach.Enabled = False
            btnAddPic.Enabled = False
            btnClearPic.Enabled = False
            TextIntDet.Enabled = False
            cmdGenInt.Enabled = False
        Else
            LabelHead.Text = "   Query"

            pnBorrowDet.Enabled = False

            PanelDraw.Visible = True
            PanelDraw.Enabled = False
            pnConfirmLoanDet.Enabled = False

            btnSave.Enabled = False
            btnPrint.Enabled = False
            BtnAdjust.Enabled = False

            PanelColl.Enabled = False
            dgvSelectColl.Enabled = True

            pnConfirmLoanDet.Enabled = False
            TCollDetail.Enabled = False
            PanelAppInfo.Enabled = False
            PanelAppinf.Enabled = False

            PanelBorrow.Enabled = False
            cmdFindCust.Enabled = False
            MaskAppDate.Enabled = False
            CmbLoanOff.Enabled = False
            PanelJudge.Enabled = False
            LockPanelInt()

            PanelMulti.Enabled = False
            PanelOneInt.Enabled = False

            PanelMulti.Enabled = False
            btnClearInt.Visible = False
            TextIntDet.Enabled = False
            cmdGenInt.Enabled = False
        End If



        'If FindId = "CLOSE" Then
        '    btnPicture.Enabled = False
        '    txtPicName.Enabled = False
        '    txtPicID.Enabled = False
        '    txtPicDesc.Enabled = False
        '    txtGLink.Enabled = False
        '    txtPicPurpose.Enabled = False
        '    btnSaveAttach.Enabled = False
        '    btnAddPic.Enabled = False
        '    btnClearPic.Enabled = False
        'End If

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
    End Sub

    Private Sub GetCollType()
        Dim cDBTable As String = "mCollType"
        Dim cFieldID As String = "CollID"
        Dim cFieldName As String = "CollName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",CollID +':'+ CollName " & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbCollType.DataSource = ds1.Tables(0)
        CmbCollType.ValueMember = cFieldID
        CmbCollType.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub GetCollPaper()
        Dim cDBTable As String = "mCollPaper"
        Dim cFieldID As String = "PaperID"
        Dim cFieldName As String = "PaperName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",PaperID +':'+ PaperName " & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbCollPaper.DataSource = ds1.Tables(0)
        CmbCollPaper.ValueMember = cFieldID
        CmbCollPaper.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub GetLoanType()
        Dim cDBTable As String = "mLoanType"
        Dim cFieldID As String = "HireID"
        Dim cFieldName As String = "HireName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",HireID +':'+ HireName " & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbLoanType.DataSource = ds1.Tables(0)
        CmbLoanType.ValueMember = cFieldID
        CmbLoanType.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub GetLoanOfficer()
        Dim cDBTable As String = "mLoOfficer"
        Dim cFieldID As String = "LoCode"
        Dim cFieldName As String = "LoName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",LoCode +':'+ LoName " & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbLoanOff.DataSource = ds1.Tables(0)
        CmbLoanOff.ValueMember = cFieldID
        CmbLoanOff.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub GetCollHire()
        Dim cDBTable As String = "mCollHireReq"
        Dim cFieldID As String = "HireID"
        Dim cFieldName As String = "HireName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",HireID +':'+ HireName " & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbCollReq.DataSource = ds1.Tables(0)
        CmbCollReq.ValueMember = cFieldID
        CmbCollReq.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub GetIntRate1()
        Dim cDBTable As String = "pIntRate"
        Dim cFieldID As String = "IRate_Code"
        'Dim cFieldName As String = "CONVERT(decimal(8,4),iRate_Rate)"
        cSql = "select 0,'' " & cFieldID & "  Union "
        cSql += "Select 1," & cFieldID & "  from pIntRate where IRate_Prod = 'LOAN' "
        ds1 = GetExecuteDataSet(cSql)
        CmbIntRate.DataSource = ds1.Tables(0)
        CmbIntRate.ValueMember = cFieldID
        CmbIntRate.DisplayMember = cFieldID
        ds1.Dispose()
    End Sub

    Private Sub GetIntRate2()
        Dim cDBTable As String = "pIntRate"
        Dim cFieldID As String = "IRate_Code"
        'Dim cFieldName As String = "CONVERT(decimal(8,4),iRate_Rate)"
        cSql = "select 0,'' " & cFieldID & "  Union "
        cSql += "Select 1," & cFieldID & "  from pIntRate where IRate_Prod = 'LOAN' "
        ds1 = GetExecuteDataSet(cSql)
        CmbIntRate2.DataSource = ds1.Tables(0)
        CmbIntRate2.ValueMember = cFieldID
        CmbIntRate2.DisplayMember = cFieldID
        ds1.Dispose()
    End Sub

    Private Function GetHolderName(ByVal HolderID As String) As String
        Dim dtName As New DataTable
        Dim cHolName As String = ""
        cSql = "Select * from mCollHolder where HolderID ='" & Trim(HolderID) & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cHolName = dtName.Rows(0).Item("HolderName")
        End If
        dtName.Dispose()
        Return cHolName
    End Function

    Private Sub ClearCland()
        txtLdeedNo.Text = ""
        txtRawang.Text = ""
        txtLandNo.Text = ""
        txtSurvey.Text = ""
        txtBook.Text = ""
        txtPage.Text = ""
        txtProv1.Text = ""
        txtProvName1.Text = ""
        txtAum1.Text = ""
        txtAumName1.Text = ""
        txtTum1.Text = ""
        txtTumName1.Text = ""
        txtMoo.Text = ""
        txtRoad.Text = ""
        txtArea.Text = ""
        txtNgan.Text = ""
        txtWa.Text = ""
        txtTotal.Text = ""
        CmdInsertGrid.Text = ""
        txtLandHoldID.Text = ""
        txtLandHoldDet.Text = ""
        txtLandHoldName.Text = ""
    End Sub

    Private Sub ClearCondo()
        txtCdeedNo.Text = ""
        txtCArea.Text = ""
        txtCngan.Text = ""
        txtCwa.Text = ""
        txtProv2.Text = ""
        txtProvName2.Text = ""
        txtAum2.Text = ""
        txtAumName2.Text = ""
        txtTum2.Text = ""
        txtTumName2.Text = ""
        txtCroad.Text = ""
        txtCname.Text = ""
        txtCbuildNo.Text = ""
        txtClegalNo.Text = ""
        txtCregNo.Text = ""
        txtCroomNo.Text = ""
        txtCfloor.Text = ""
        txtCareaMetre.Text = ""
        txtCtotal.Text = ""
        txtCasset.Text = ""
        txtCondoHoldID.Text = ""
        txtCondoHoldDet.Text = ""
        txtCondoHoldName.Text = ""
        ChkClear.Checked = False
    End Sub

    Private Sub ClearOther()
        txtCoRefNo.Text = ""
        txtCoDetail.Text = ""
        txtCoValue.Text = ""
    End Sub

    Private Sub ClearSubOther()
        rbMarket.Checked = False
        rbNonMarket.Checked = False
        txtCompName.Text = ""
        txtNoStock.Text = ""
        txtParVal.Text = ""
        txtPerOfStock.Text = ""
    End Sub

    Private Sub ClearPledgeOther()
        ClsDTP(MaskPledge)
        ClsDTP(MaskFreePledge)
        txtRespBy.Text = ""
        txtPgFreeDet.Text = ""
    End Sub

    Private Sub ClearCollMain()
        txtCollNo2.Text = ""
        CmbCollType.SelectedIndex = 0
        CmbCollPaper.SelectedIndex = 0
        txtCollValue.Text = ""
        TabInput.SelectedIndex = 0
    End Sub

    Private Function GetcType(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mCustType where CustTypeID ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("CustTypeName")
        End If
        dtName.Dispose()
        Return cName
    End Function
    Private Function Bustype(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from BOT_ISIC where CL_FM_CODE ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("CL_NM_THAI")
        End If
        dtName.Dispose()
        Return cName
    End Function
    Private Function NationName(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mCountry where Cnty_Code ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("Cnty_Name")
        End If
        dtName.Dispose()
        Return cName
    End Function
    Private Function ShowKYC(asCust As String) As String

        Dim dtc As New DataTable

        cSql = "select top 1 * from mCustKYC Where Cust_Code='" & Trim(asCust) & "' order by Cust_KYC_Seq desc"
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            ''kyc
            If IsDBNull(dtc.Rows(0).Item("Cust_KYC_Status")) Then
                rbStat1.Checked = False
                rbStat1.Checked = False
                rbStat1.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_KYC_Status") = "1" Then
                rbStat1.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_KYC_Status") = "2" Then
                rbStat2.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_KYC_Status") = "3" Then
                rbStat3.Checked = True
            End If
        End If
        dtc.Dispose()
    End Function

    Private Function GetOutStanding(asCode As String, asType As String) As String
        Dim dtName As New DataTable
        cSql = "select sum(loanbalance) as LoanBal from pAppContract where AppCIFNo ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            If asType = "1" Then
                txtCIFOutStanding.Text = ShowNumber(ChkNull(dtName.Rows(0).Item("LoanBal")))
            ElseIf asType = "2" Then
                txtBorOutStanding.Text = ShowNumber(ChkNull(dtName.Rows(0).Item("LoanBal")))
            End If
        End If
        dtName.Dispose()
    End Function

    Private Sub ShowMainCustInfo()
        Dim dtc As New DataTable

        Dim Gcusttype As String = ""
        Dim Gbustype As String = ""
        Dim Gnationname As String = ""

        cSql = "select * from mcustomer where Cust_Code ='" & Trim(txtCustID.Text) & "'"
        dtc = GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            If IsDBNull(dtc.Rows(0).Item("Cust_CsType")) Then
                Gcusttype = ""
            Else
                Gcusttype = GetcType(dtc.Rows(0).Item("Cust_CsType"))
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_BuType")) Then
                Gbustype = ""
            Else
                Gbustype = Bustype(dtc.Rows(0).Item("Cust_BuType"))
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Nation")) Then
                Gnationname = ""
            Else
                Gnationname = NationName(dtc.Rows(0).Item("Cust_Nation"))
            End If
            TxCustType.Text = ChkNull(dtc.Rows(0).Item("Cust_CsType").ToString)
            LbCustType.Text = Gcusttype
            TxBusType.Text = ChkNull(dtc.Rows(0).Item("Cust_BuType").ToString)
            LbBusType.Text = Gbustype
            If Gbustype = "" Then
                TxBusType.Text = ""
            End If
            TxNation.Text = ChkNull(dtc.Rows(0).Item("Cust_Nation").ToString)
            LbNation.Text = Gnationname

            If IsDBNull(dtc.Rows(0).Item("Cust_Reg_Type")) Then
                rbCardID.Checked = False
                rbPassID.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_Reg_Type") = "I" Then
                rbCardID.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Reg_Type") = "P" Then
                rbPassID.Checked = True
            End If
            TxRegist.Text = ChkNull(dtc.Rows(0).Item("Cust_RegistID").ToString)
            TxContact.Text = ChkNull(dtc.Rows(0).Item("Cust_Contact").ToString)
            TxMobile.Text = ChkNull(dtc.Rows(0).Item("Cust_Cont_Mobile").ToString)
            TxEmail.Text = ChkNull(dtc.Rows(0).Item("Cust_Cont_Email").ToString)

            If Not IsDBNull(dtc.Rows(0).Item("Cust_EntDate")) Then
                MaskEntry.Checked = True
                MaskEntry.Value = dtc.Rows(0).Item("Cust_EntDate")
            Else
                ClsDTP(MaskEntry)
            End If
            If Not IsDBNull(dtc.Rows(0).Item("Cust_RegistDate")) Then
                MaskRegDay.Checked = True
                MaskRegDay.Value = dtc.Rows(0).Item("Cust_RegistDate")
            Else
                ClsDTP(MaskRegDay)
            End If
            If Not IsDBNull(dtc.Rows(0).Item("Cust_ExpireDate")) Then
                MaskExpday.Checked = True
                MaskExpday.Value = dtc.Rows(0).Item("Cust_ExpireDate")
            Else
                ClsDTP(MaskExpday)
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_AMLO")) Then
                rb1.Checked = False
                rb2.Checked = False
                rb3.Checked = False
                rb4.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_AMLO") = "N" Then
                rb1.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_AMLO") = "W" Then
                rb2.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_AMLO") = "F" Then
                rb3.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_AMLO") = "R" Then
                rb4.Checked = True
            End If
        End If
        dtc.Dispose()
        ShowKYC(txtCustID.Text)
        GetOutStanding(txtCustID.Text, "1")
    End Sub

    Private Sub ShowBorrowCustInfo()
        Dim dtc As New DataTable

        Dim Gcusttype As String = ""
        Dim Gbustype As String = ""
        Dim Gnationname As String = ""

        cSql = "select * from mcustomer where Cust_Code ='" & Trim(txtIdBor.Text) & "'"
        dtc = GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtBCifNo.Text = txtIdBor.Text
            If IsDBNull(dtc.Rows(0).Item("Cust_CsType")) Then
                Gcusttype = ""
            Else
                Gcusttype = GetcType(dtc.Rows(0).Item("Cust_CsType"))
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_BuType")) Then
                Gbustype = ""
            Else
                Gbustype = Bustype(dtc.Rows(0).Item("Cust_BuType"))
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Nation")) Then
                Gnationname = ""
            Else
                Gnationname = NationName(dtc.Rows(0).Item("Cust_Nation"))
            End If
            TxBCustType.Text = ChkNull(dtc.Rows(0).Item("Cust_CsType").ToString)
            LbBCustType.Text = Gcusttype
            TxBBusType.Text = ChkNull(dtc.Rows(0).Item("Cust_BuType").ToString)
            LbBBusType.Text = Gbustype
            If Gbustype = "" Then
                TxBBusType.Text = ""
            End If
            TxBNation.Text = ChkNull(dtc.Rows(0).Item("Cust_Nation").ToString)
            LbBNation.Text = Gnationname

            If IsDBNull(dtc.Rows(0).Item("Cust_Reg_Type")) Then
                rbBCardID.Checked = False
                rbBPassID.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_Reg_Type") = "I" Then
                rbBCardID.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Reg_Type") = "P" Then
                rbBPassID.Checked = True
            End If
            TxBRegist.Text = ChkNull(dtc.Rows(0).Item("Cust_RegistID").ToString)
            TxBContact.Text = ChkNull(dtc.Rows(0).Item("Cust_Contact").ToString)
            TxBMobile.Text = ChkNull(dtc.Rows(0).Item("Cust_Cont_Mobile").ToString)
            TxBEmail.Text = ChkNull(dtc.Rows(0).Item("Cust_Cont_Email").ToString)

            If Not IsDBNull(dtc.Rows(0).Item("Cust_EntDate")) Then
                MaskBEntry.Checked = True
                MaskBEntry.Value = dtc.Rows(0).Item("Cust_EntDate")
            Else
                ClsDTP(MaskBEntry)
            End If
            If Not IsDBNull(dtc.Rows(0).Item("Cust_RegistDate")) Then
                MaskBRegDay.Checked = True
                MaskBRegDay.Value = dtc.Rows(0).Item("Cust_RegistDate")
            Else
                ClsDTP(MaskBRegDay)
            End If
            If Not IsDBNull(dtc.Rows(0).Item("Cust_ExpireDate")) Then
                MaskBExpday.Checked = True
                MaskBExpday.Value = dtc.Rows(0).Item("Cust_ExpireDate")
            Else
                ClsDTP(MaskBExpday)
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_AMLO")) Then
                rbB1.Checked = False
                rbB2.Checked = False
                rbB3.Checked = False
                rbB4.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_AMLO") = "N" Then
                rbB1.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_AMLO") = "W" Then
                rbB2.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_AMLO") = "F" Then
                rbB3.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_AMLO") = "R" Then
                rbB4.Checked = True
            End If
        End If
        dtc.Dispose()

        ShowKYC(txtIdBor.Text)

        cSql = "select * from view_customer where Cust_Code ='" & Trim(txtIdBor.Text) & "'"
        dtc = GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtBCifName.Text = ChkNull(dtc.Rows(0).Item("CustFullName").ToString)
        End If
        dtc.Dispose()

        GetOutStanding(txtIdBor.Text, "2")
    End Sub

    Private Sub ShowCollList()
        Dim dtb As New DataTable
        dgvListColl.Rows.Clear()
        With dgvListColl
            'cSql = "select distinct RoomNo,a.CollNo,CollValue,CollAppvAmt,c.CollType,CollName,a.CollReferNo,DeedNo,TotalWah,FloorNo,Tambol,Aumphur,Province " _
            '& "from pCollatMain As a inner join  mCollType As b On a.CollType = b.CollID inner  join  " _
            '& "View_Collateral as c on a.CIFNo = c.CIFNo and a.CollNo =c.CollNo " _
            '& "And a.CollReferNo =c.CollReferNo where a.CIFNo ='" & txtCustID.Text & "'"

            'cSql = "select distinct RoomNo,a.CollNo,CollValue,a.CollAppvAmt,c.CollType,CollName,
            '        a.CollReferNo,DeedNo,TotalWah,FloorNo,Tambol,Aumphur,Province,x.CombinedAppvAmt 
            '        from pCollatMain As a inner join  mCollType As b On a.CollType = b.CollID 
            '        inner  join  View_Collateral as c on a.CIFNo = c.CIFNo and a.CollNo =c.CollNo And a.CollReferNo =c.CollReferNo 
            '        left  join  pCollAssessment as x on a.CIFNo = x.CIFNo And a.CollReferNo =x.CollReferNo 
            '        where a.CIFNo ='" & txtCustID.Text & "' order by a.CollReferNo"
            cSql = "select distinct RoomNo,a.CollNo,CollValue,CustFullName,a.CollStatus,a.CollAppvAmt,c.CollType,CollName,
                  a.CollReferNo, DeedNo, TotalWah, FloorNo, Tambol, Aumphur, Province, a.CombinedAppvAmt , c.CollRequest
                    From pCollatMain As a inner Join mCollType As b On a.CollType = b.CollID 
                    left join View_Customer as d on d.Cust_Code = a.CIFNo
                    inner  Join  View_CollateralwithOther as c on a.CIFNo = c.CIFNo And a.CollNo =c.CollNo 
					And a.CollReferNo =c.CollReferNo  AND a.CollStatus <> 'T'
                    where a.CIFNo ='" & txtCustID.Text & "' order by a.CollReferNo"
            dtb = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtb.Rows.Count - 1
                If dtb.Rows.Count > 0 Then
                    If dtb.Rows(i).Item("CollType") = "L" Then
                        .Rows.Add(dtb.Rows(i).Item("CollNo"), ShowNumber(dtb.Rows(i).Item("CollValue")), dtb.Rows(i).Item("CustFullName"), dtb.Rows(i).Item("CollStatus"),
                         ShowNumber(ChkNull(dtb.Rows(i).Item("CollAppvAmt"))), dtb.Rows(i).Item("CollType"),
                         dtb.Rows(i).Item("DeedNo"), dtb.Rows(i).Item("CollName"), dtb.Rows(i).Item("CollReferNo"), "", dtb.Rows(i).Item("TotalWah"), dtb.Rows(i).Item("Tambol"),
                         dtb.Rows(i).Item("Aumphur"), dtb.Rows(i).Item("Province"), ShowNumber(ChkNull(dtb.Rows(i).Item("CombinedAppvAmt"))), ChkNull(dtb.Rows(i).Item("CollRequest")))
                    ElseIf dtb.Rows(i).Item("CollType") = "C" Then
                        .Rows.Add(dtb.Rows(i).Item("CollNo"), ShowNumber(dtb.Rows(i).Item("CollValue")), dtb.Rows(i).Item("CustFullName"), dtb.Rows(i).Item("CollStatus"),
                          ShowNumber(ChkNull(dtb.Rows(i).Item("CollAppvAmt"))), dtb.Rows(i).Item("CollType"),
                          dtb.Rows(i).Item("RoomNo"), dtb.Rows(i).Item("CollName"), dtb.Rows(i).Item("CollReferNo"), dtb.Rows(i).Item("FloorNo"), dtb.Rows(i).Item("TotalWah"), dtb.Rows(i).Item("Tambol"),
                         dtb.Rows(i).Item("Aumphur"), dtb.Rows(i).Item("Province"), ShowNumber(ChkNull(dtb.Rows(i).Item("CombinedAppvAmt"))), ChkNull(dtb.Rows(i).Item("CollRequest")))
                    Else
                        .Rows.Add(dtb.Rows(i).Item("CollNo"), ShowNumber(dtb.Rows(i).Item("CollValue")), dtb.Rows(i).Item("CustFullName"), dtb.Rows(i).Item("CollStatus"),
                         ShowNumber(ChkNull(dtb.Rows(i).Item("CollAppvAmt"))), dtb.Rows(i).Item("CollType"),
                        dtb.Rows(i).Item("CollName"), dtb.Rows(i).Item("CollReferNo"), ShowNumber(ChkNull(dtb.Rows(i).Item("CombinedAppvAmt"))), ChkNull(dtb.Rows(i).Item("CollRequest")))
                    End If
                End If
                dtb.Dispose()
                'collbalance ไม่ใช้แล้ว ใช้แต่ collvalue 22/12/2020
            Next

        End With

        Dim cTotal As Integer = 0
        If dtb.Rows.Count > 0 Then
            cTotal = dtb.Rows.Count
        End If
        dtb.Dispose()
        lbltotal.Text = "Total : " & cTotal & " Records"

    End Sub

    Private Sub ShowCollRefer()

        Dim dtb As New DataTable
        dgvListColl.Rows.Clear()
        With dgvListColl

            cSql = "select distinct RoomNo,a.CollNo,CollValue,CustFullName,a.CollStatus,a.CollAppvAmt,c.CollType,CollName,
                  a.CollReferNo, DeedNo, TotalWah, FloorNo, Tambol, Aumphur, Province, a.CombinedAppvAmt , c.CollRequest
                    From pCollatMain As a inner Join mCollType As b On a.CollType = b.CollID 
                    left join View_Customer as d on d.Cust_Code = a.CIFNo
                    inner  Join  View_CollateralwithOther as c on a.CIFNo = c.CIFNo And a.CollNo =c.CollNo 
					And a.CollReferNo =c.CollReferNo And a.CollStatus <> 'T'
                    where a.CollReferNo ='" & lblRefNo.Text & "' order by a.CollReferNo"
            dtb = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtb.Rows.Count - 1
                If dtb.Rows.Count > 0 Then
                    If dtb.Rows(i).Item("CollType") = "L" Then
                        .Rows.Add(dtb.Rows(i).Item("CollNo"), ShowNumber(dtb.Rows(i).Item("CollValue")), dtb.Rows(i).Item("CustFullName"), dtb.Rows(i).Item("CollStatus"),
                                  ShowNumber(ChkNull(dtb.Rows(i).Item("CollAppvAmt"))), dtb.Rows(i).Item("CollType"),
                         dtb.Rows(i).Item("DeedNo"), dtb.Rows(i).Item("CollName"), dtb.Rows(i).Item("CollReferNo"), "", dtb.Rows(i).Item("TotalWah"), dtb.Rows(i).Item("Tambol"),
                         dtb.Rows(i).Item("Aumphur"), dtb.Rows(i).Item("Province"), ShowNumber(ChkNull(dtb.Rows(i).Item("CombinedAppvAmt"))), ChkNull(dtb.Rows(i).Item("CollRequest")))
                    ElseIf dtb.Rows(i).Item("CollType") = "C" Then
                        .Rows.Add(dtb.Rows(i).Item("CollNo"), ShowNumber(dtb.Rows(i).Item("CollValue")), dtb.Rows(i).Item("CustFullName"), dtb.Rows(i).Item("CollStatus"),
                                  ShowNumber(ChkNull(dtb.Rows(i).Item("CollAppvAmt"))), dtb.Rows(i).Item("CollType"),
                          dtb.Rows(i).Item("RoomNo"), dtb.Rows(i).Item("CollName"), dtb.Rows(i).Item("CollReferNo"), dtb.Rows(i).Item("FloorNo"), dtb.Rows(i).Item("TotalWah"), dtb.Rows(i).Item("Tambol"),
                         dtb.Rows(i).Item("Aumphur"), dtb.Rows(i).Item("Province"), ShowNumber(ChkNull(dtb.Rows(i).Item("CombinedAppvAmt"))), ChkNull(dtb.Rows(i).Item("CollRequest")))
                    Else
                        .Rows.Add(dtb.Rows(i).Item("CollNo"), ShowNumber(dtb.Rows(i).Item("CollValue")), dtb.Rows(i).Item("CustFullName"), dtb.Rows(i).Item("CollStatus"),
                                  ShowNumber(ChkNull(dtb.Rows(i).Item("CollAppvAmt"))), dtb.Rows(i).Item("CollType"),
                        dtb.Rows(i).Item("CollName"), dtb.Rows(i).Item("CollReferNo"), ShowNumber(ChkNull(dtb.Rows(i).Item("CombinedAppvAmt"))), ChkNull(dtb.Rows(i).Item("CollRequest")))
                    End If
                End If
                dtb.Dispose()
                'collbalance ไม่ใช้แล้ว ใช้แต่ collvalue 22/12/2020
            Next
            Dim cTotal As Integer = 0
            If dtb.Rows.Count > 0 Then
                cTotal = dtb.Rows.Count
            End If
            dtb.Dispose()
            lbltotal.Text = "Total : " & cTotal & " Records"
        End With
    End Sub

    Private Sub ShowSelectList()
        Dim dtd As New DataTable
        Dim sum2 As String = ""
        Dim sum1 As String = ""
        Dim cLevel As String = ""

        dgvSelectColl.Rows.Clear()
        With dgvSelectColl
            cSql = "Select * from  pAppCollateral a left outer join pCollatMain b on a.CollNo = b.CollNo where AppID ='" & lblAppID.Text & "' " _
                & "or AppID ='" & txtFakeAppID.Text & "' And ISNULL(AddSecurities,'')  <> 'T'  "
            'cSql = "Select * from  pAppCollateral where AppID ='" & lblAppID.Text & "' or AppID ='" & txtFakeAppID.Text & "' And ISNULL(AddSecurities,'')  <> 'T'  "
            dtd = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtd.Rows.Count - 1

                If IsDBNull(dtd.Rows(i).Item("CollLevel")) Then
                    cLevel = ""
                ElseIf ChkNull(dtd.Rows(i).Item("CollLevel")) = 1 Then
                    cLevel = "หลักประกันหลัก"
                ElseIf ChkNull(dtd.Rows(i).Item("CollLevel")) = 2 Then
                    cLevel = "หลักประกันรอง"
                End If

                If dtd.Rows.Count > 0 Then
                    .Rows.Add(dtd.Rows(i).Item("CollNo"), ShowNumber(ChkNull(dtd.Rows(i).Item("CollBalance"))), ShowNumber(dtd.Rows(i).Item("LoanAmt")),
                              ChkNull(dtd.Rows(i).Item("CollType")), ChkNull(dtd.Rows(i).Item("CollLevel")), cLevel, ChkNull(dtd.Rows(i).Item("MortgageType")),
                              ShowNumber(ChkNull(dtd.Rows(i).Item("CombinedAppvAmt"))), ChkNull(dtd.Rows(i).Item("CollReferNo")),
                            ChkNull(dtd.Rows(i).Item("AddSecurities")), ChkNull(dtd.Rows(i).Item("CollRequest")))
                End If

                If FindId = "LEGAL" Or FindId = "COMPROMISE" Or FindId = "NewCompromise" _
                   Or FindId = "SENDapp" Or FindId = "APPROVEapp" Or FindId = "PRINT" _
                   Or FindId = "CLOSE" Or FindId = "REVIEWapp" Or FindId = "Query" Then
                    dgvSelectColl.Columns(11).Visible = False
                End If
            Next
        End With
        dtd.Dispose()

        cSql = "select CombinedAppvAmt,sum(collbalance)as CollBal from pAppCollateral 
                where AppID ='" & lblAppID.Text & "' group by CollReferNo,CombinedAppvAmt,collbalance"
        dtd = GetExecuteDataTable1(cSql)
        For i As Integer = 0 To dtd.Rows.Count - 1
            sum1 = ChkNumber(sum1) + ChkNumber(ChkNull(dtd.Rows(i).Item("CombinedAppvAmt")))
            sum2 = ChkNumber(sum2) + ChkNumber(ChkNull(dtd.Rows(i).Item("CollBal")))
        Next
        dtd.Dispose()

        'Dim cTotal As Integer = 0
        'If dtd.Rows.Count > 0 Then
        '    cTotal = dtd.Rows.Count
        'End If
        'dtd.Dispose()

        lbltotal2.Text = "Total : " & dgvSelectColl.Rows.Count & " Records"

        txtTBalance.Text = ShowNumber(ChkNumber(sum1) + ChkNumber(sum2))
        txtAppPrice.Text = ShowNumber(ChkNumber(sum1) + ChkNumber(sum2))

        txtTAmount.Text = txtAppAmount.Text
        txtLoanAmount.Text = txtAppAmount.Text



    End Sub


    Private Function GetPayName(asCode) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from pAppInterestRate where PayType ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("PayType")
            If cName = "0" Then
                cName = "1: เงินต้น + ดอกเบี้ย"
            ElseIf cName = "1" Then
                cName = "2: ดอกเบี้ย (ตามวันที่คำนวณ)"
            ElseIf cName = "2" Then
                cName = "3: ดอกเบี้ย (ตามที่กำหนด)"
            ElseIf cName = "3" Then
                cName = "4: งดชำระ"
            ElseIf cName = "4" Then
                cName = "5: จ่ายเมื่อครบกำหนด (RP)"
            End If
        End If
        dtName.Dispose()
        Return cName
    End Function

    Private Sub ShowIntRate()
        Dim PayTypeName As String = ""
        Dim dtd As New DataTable
        Dim MonthCount As Integer = 0

        dgvIntRate.Rows.Clear()
        With dgvIntRate
            cSql = "Select * from  pAppInterestRate where AppID ='" & lblAppID.Text & "' "
            dtd = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtd.Rows.Count - 1

                MonthCount += dtd.Rows(i).Item("NoMonth")

                If IsDBNull(dtd.Rows(i).Item("PayType")) Then
                    PayTypeName = ""
                Else
                    PayTypeName = GetPayName(dtd.Rows(i).Item("PayType"))
                End If

                .Rows.Add(dtd.Rows(i).Item("NoMonth"), dtd.Rows(i).Item("MinNo"), dtd.Rows(i).Item("MaxNo"), dtd.Rows(i).Item("PayType"),
                    PayTypeName, dtd.Rows(i).Item("RateType"), dtd.Rows(i).Item("BaseIntRate"), dtd.Rows(i).Item("Spread"), dtd.Rows(i).Item("IntRate"),
                    ShowNumber(dtd.Rows(i).Item("PeriodAmt")))

                If FindId = "SENDapp" Or FindId = "APPROVEapp" Or FindId = "REVIEWapp" _
                    Or FindId = "CLOSE" Or FindId = "PRINT" Or FindId = "ControlApp" Or FindId = "Query" Or txtSubEvent.Text = "ADJUST PAYMENT & INTEREST" _
                    Or txtSubEvent.Text = "ADJUST EXTEND" Or txtSubEvent.Text = "EXTEND" Then
                    dgvIntRate.Columns(10).Visible = False
                End If

                dtd.Dispose()
            Next
            txtMonthCount.Text = MonthCount
        End With

    End Sub

    Private Sub ShowBorrow()
        Dim GetName1 As String = ""
        Dim coType As String = ""
        Dim coTypeDesc As String = ""

        DgvCoBorrow.Rows.Clear()
        With DgvCoBorrow
            cSql = "select * from pAppCollBorrow where AppID ='" & lblAppID.Text & "' "
            dt1 = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dt1.Rows.Count - 1
                If IsDBNull(dt1.Rows(i).Item("CIFCode")) Then
                    GetName1 = ""
                Else
                    GetName1 = GetCIFName(dt1.Rows(i).Item("CIFCode"))
                End If

                If IsDBNull(dt1.Rows(i).Item("Type")) Then
                    coType = ""
                Else
                    coType = dt1.Rows(i).Item("Type")
                    If coType = "B" Then
                        coTypeDesc = "ผู้กู้ร่วม"
                    ElseIf coType = "G" Then
                        coTypeDesc = "ผู้ค้ำประกัน"
                    End If
                End If

                If Not IsDBNull(dt1.Rows(i).Item("CIFCode")) Then
                    If dt1.Rows(i).Item("CIFCode") <> "" Then
                        .Rows.Add((i + 1), dt1.Rows(i).Item("CIFCode"), coType, coTypeDesc, GetName1)
                    End If
                End If

                If FindId = "LEGAL" Or FindId = "COMPROMISE" Or FindId = "NewCompromise" Or FindId = "REVIEWapp" _
                    Or FindId = "SENDapp" Or FindId = "APPROVEapp" Or FindId = "SIGNapp" _
                    Or FindId = "INTEREST" Or FindId = "CLOSE" Or FindId = "PRINT" Or FindId = "ControlApp" Or FindId = "Query" Then
                    DgvCoBorrow.Columns(5).Visible = False
                End If
            Next
        End With
    End Sub

    Private Sub ShowSendBackHistory()
        Dim dtd As New DataTable
        DgvSendBackHis.Rows.Clear()
        With DgvSendBackHis
            cSql = "select * from pAppSendbackHis where AppID ='" & lblAppID.Text & "' order by UpdateDate"
            dtd = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtd.Rows.Count - 1

                Dim cnewdate1 As String = ""
                Dim cHis1 As String = ""
                If Not IsDBNull(dtd.Rows(i).Item("UpdateDate")) Then
                    Dim dDate1 As Date = CDate(dtd.Rows(i).Item("UpdateDate"))
                    cHis1 = dDate1.ToString("yyyyMMdd HH:mm:ss", engDateFormat)
                    cnewdate1 = ShowDateTimeTH(cHis1)
                Else
                    cnewdate1 = ""
                End If

                If dtd.Rows.Count > 0 Then
                    .Rows.Add(cnewdate1, ChkNull(dtd.Rows(i).Item("Remark")), ChkNull(dtd.Rows(i).Item("SendbackTo")), ChkNull(dtd.Rows(i).Item("SendbackUser")))
                End If
            Next
        End With
    End Sub


    Private Sub ShowAppHis()
        Dim dtd As New DataTable
        dgvApproveHis.Rows.Clear()
        With dgvApproveHis
            cSql = "Select * from  pAppApprove where AppID ='" & lblAppID.Text & "' order by EventDate desc"
            dtd = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtd.Rows.Count - 1

                Dim cnewdate1 As String = ""
                Dim cHis1 As String = ""
                If Not IsDBNull(dtd.Rows(i).Item("EventDate")) Then
                    Dim dDate1 As Date = CDate(dtd.Rows(i).Item("EventDate"))
                    cHis1 = dDate1.ToString("yyyyMMdd", engDateFormat)
                    cnewdate1 = ShowDateTH(cHis1)
                Else
                    cnewdate1 = ""
                End If

                Dim cnewdate2 As String = ""
                Dim cHis2 As String = ""
                If Not IsDBNull(dtd.Rows(i).Item("MeetingDate")) Then
                    Dim dDate2 As Date = CDate(dtd.Rows(i).Item("MeetingDate"))
                    cHis2 = dDate2.ToString("yyyyMMdd", engDateFormat)
                    cnewdate2 = ShowDateTH(cHis2)
                Else
                    cnewdate2 = ""
                End If

                Dim cnewdate3 As String = ""
                'Dim cDate3 As String = ""
                'If Not IsDBNull(dtd.Rows(i).Item("AppvDate")) Then
                '    cDate3 = CDate(dtd.Rows(i).Item("AppvDate")).ToString("yyyy-MM-dd", engDateFormat)
                '    cnewdate3 = CType(cDate3, DateTime).AddYears(543).ToString("dd/MM/yyyy")
                '    cnewdate3 = Replace(cnewdate3, "-", "/")
                'Else
                '    cnewdate3 = ""
                'End If
                Dim cHis3 As String = ""
                If Not IsDBNull(dtd.Rows(i).Item("AppvDate")) Then
                    Dim dDate3 As Date = CDate(dtd.Rows(i).Item("AppvDate"))
                    cHis3 = dDate3.ToString("yyyyMMdd", engDateFormat)
                    cnewdate3 = ShowDateTH(cHis3)
                Else
                    cnewdate3 = ""
                End If

                Dim cFlag As String = ""

                If Not IsDBNull(dtd.Rows(i).Item("AppvCRFlag")) Then
                    If dtd.Rows(i).Item("AppvCRFlag") = "Y" Then
                        cFlag = "Yes"
                    ElseIf dtd.Rows(i).Item("AppvCRFlag") = "N" Then
                        cFlag = "No"
                    End If
                Else
                    cFlag = ""
                End If

                Dim cResult As String = ""

                If Not IsDBNull(dtd.Rows(i).Item("AppvResult")) Then
                    If dtd.Rows(i).Item("AppvResult") = "A" Then
                        cResult = "Approved"
                    ElseIf dtd.Rows(i).Item("AppvResult") = "R" Then
                        cResult = "Rejected"
                    End If
                Else
                    cResult = ""
                End If

                Dim cRea As String = ""

                If Not IsDBNull(dtd.Rows(i).Item("AppvReason")) Then
                    If dtd.Rows(i).Item("AppvReason") = "001" Then
                        cRea = "ประเมินตามรอบ"
                    ElseIf dtd.Rows(i).Item("AppvReason") = "002" Then
                        cRea = "ประเมินกรณีพิเศษ"
                    ElseIf dtd.Rows(i).Item("AppvReason") = "003" Then
                        cRea = "ประเมินไม่ผ่าน"
                    End If
                Else
                    cRea = ""
                End If

                Dim cRej As String = ""

                If Not IsDBNull(dtd.Rows(i).Item("RejectType")) Then
                    If dtd.Rows(i).Item("RejectType") = "N" Then
                        cRej = "Review"
                    ElseIf dtd.Rows(i).Item("RejectType") = "T" Then
                        cRej = "Cancel"
                    End If
                Else
                    cRej = ""
                End If

                If dtd.Rows.Count > 0 Then
                    .Rows.Add(dtd.Rows(i).Item("SeqNo"), dtd.Rows(i).Item("RecType"), cnewdate1, cnewdate2, dtd.Rows(i).Item("MeetingTime"),
                    dtd.Rows(i).Item("MeetingAgenda"), cFlag, cResult, dtd.Rows(i).Item("AppvBy"), cnewdate3, cRea,
                    dtd.Rows(i).Item("AppvReamark"), cRej, dtd.Rows(i).Item("AppvCRFlag"), dtd.Rows(i).Item("AppvResult"),
                    dtd.Rows(i).Item("AppvReason"), dtd.Rows(i).Item("RejectType"))
                End If
                dtd.Dispose()
            Next
        End With
    End Sub

    Private Sub ShowDrawDown()
        Dim dtd As New DataTable
        Dim dTotal As Integer = 0
        Dim TmpDraw As Double = 0
        Dim TmpPrevDraw As Double = 0
        Dim chkDraw As Boolean = False

        DgvDraw.Rows.Clear()
        With DgvDraw
            cSql = "select * from pAppDrawdown where AppID ='" & lblAppID.Text & "' "
            dtd = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtd.Rows.Count - 1
                chkDraw = True
                Dim cnewdate1 As String = ""
                Dim cHis1 As String = ""
                If Not IsDBNull(dtd.Rows(i).Item("EventDate")) Then
                    Dim dDate1 As Date = CDate(dtd.Rows(i).Item("EventDate"))
                    cHis1 = dDate1.ToString("yyyyMMdd", engDateFormat)
                    cnewdate1 = ShowDateTH(cHis1)
                Else
                    cnewdate1 = ""
                End If
                TmpDraw = IIf(IsDBNull(dtd.Rows(i).Item("DrawAmount")), 0, dtd.Rows(i).Item("DrawAmount"))
                TmpPrevDraw = IIf(IsDBNull(dtd.Rows(i).Item("Previousdraw")), 0, dtd.Rows(i).Item("Previousdraw"))

                dTotal = dTotal + TmpDraw
                txtMaxDraw.Text = ShowNumber(dTotal)

                If dtd.Rows.Count > 0 Then
                    .Rows.Add(dtd.Rows(i).Item("SeqNo"), cnewdate1, Format(TmpDraw, "#,##0.00"),
                              ShowNumber(TmpPrevDraw))
                End If
                If FindId <> "PRINT" Then
                    DgvDraw.Columns(4).Visible = False
                End If
            Next

        End With
        If chkDraw = True Then
            txtPreDraw.Text = ShowNumber(DgvDraw.Rows(DgvDraw.Rows.Count - 1).Cells(3).Value)
        End If

    End Sub

    Private Sub ShowdataPic()
        Dim dtg As New DataTable
        dgvPicture.Rows.Clear()
        With dgvPicture
            cSql = "Select * from  pAppAttach where AppID='" & Trim(lblAppID.Text) & "' "
            dtg = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            Dim oppathsave As String = "\Loan\AppEntry\" & lblAppID.Text & "\"
            Dim cDesPath As String = cPathPic & oppathsave
            For i = 0 To dtg.Rows.Count - 1
                Dim picname As String = dtg.Rows(i).Item("PictureFile")
                Do While True
                    picname = Mid(picname, InStr(picname, "\") + 1)
                    If InStr(picname, "\") = 0 Then Exit Do
                Loop

                If dtg.Rows.Count > 0 Then
                    .Rows.Add(cDesPath & dtg.Rows(i).Item("PictureFile"), picname, dtg.Rows(i).Item("Description"),
                              dtg.Rows(i).Item("GoogleLink"), dtg.Rows(i).Item("Purpose"))
                End If
                If FindId = "ControlApp" Or FindId = "CLOSE" Then
                    dgvPicture.Columns(5).Visible = False
                End If
                dtg.Dispose()
            Next
        End With
    End Sub

    Private Sub cmdFindCust_Click(sender As Object, e As EventArgs) Handles cmdFindCust.Click
        Dim frmFind As New frmFindCIF
        frmFind.FindId = FindId
        Dim result As DialogResult = frmFind.ShowDialog()
        If result = DialogResult.OK Then

            cSql = "Select  * From mCompanyM48  Where pCIFNo = '" & Trim(frmFind.FindId) & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                MsgBox("An application number can't be created by a customer from company48. ", MsgBoxStyle.Information)
                dt2.Dispose()
                Exit Sub
            End If
            dt2.Dispose()

            txtCustID.Text = frmFind.FindId
            txtCustID.Focus()
        End If

    End Sub

    Private Sub MaskNewExpDate_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskNewExpDate.MouseDown
        If MaskNewExpDate.Checked = False Then ClsDTP(MaskNewExpDate)
    End Sub

    Private Sub MaskNewExpDate_ValueChanged(sender As Object, e As EventArgs) Handles MaskNewExpDate.ValueChanged
        If MaskNewExpDate.Checked = False Then
            MaskNewExpDate.CustomFormat = " "
            MaskNewExpDate.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskNewExpDate.Value.Year
            Dim yTH As String = ""
            MaskNewExpDate.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskNewExpDate.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskNewExpDate.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskDraw_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskDraw.MouseDown
        If MaskDraw.Checked = False Then ClsDTP(MaskDraw)
    End Sub

    Private Sub MaskDraw_ValueChanged(sender As Object, e As EventArgs) Handles MaskDraw.ValueChanged
        If MaskDraw.Checked = False Then
            MaskDraw.CustomFormat = " "
            MaskDraw.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskDraw.Value.Year
            Dim yTH As String = ""
            MaskDraw.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskDraw.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskDraw.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskJudge_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskJudge.MouseDown
        If MaskJudge.Checked = False Then ClsDTP(MaskJudge)
    End Sub

    Private Sub MaskJudge_ValueChanged(sender As Object, e As EventArgs) Handles MaskJudge.ValueChanged
        If MaskJudge.Checked = False Then
            MaskJudge.CustomFormat = " "
            MaskJudge.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskJudge.Value.Year
            Dim yTH As String = ""
            MaskJudge.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskJudge.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskJudge.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskInform_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskInform.MouseDown
        If MaskInform.Checked = False Then ClsDTP(MaskInform)
    End Sub

    Private Sub MaskInform_ValueChanged(sender As Object, e As EventArgs) Handles MaskInform.ValueChanged
        If MaskInform.Checked = False Then
            MaskInform.CustomFormat = " "
            MaskInform.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskInform.Value.Year
            Dim yTH As String = ""
            MaskInform.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskInform.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskInform.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskNew_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskNew.MouseDown
        If MaskNew.Checked = False Then ClsDTP(MaskNew)
    End Sub

    Private Sub MaskNew_ValueChanged(sender As Object, e As EventArgs) Handles MaskNew.ValueChanged
        If MaskNew.Checked = False Then
            MaskNew.CustomFormat = " "
            MaskNew.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskNew.Value.Year
            Dim yTH As String = ""
            MaskNew.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskNew.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskNew.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskTDR_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskTDR.MouseDown
        If MaskTDR.Checked = False Then ClsDTP(MaskTDR)
    End Sub

    Private Sub MaskTDR_ValueChanged(sender As Object, e As EventArgs) Handles MaskTDR.ValueChanged
        If MaskTDR.Checked = False Then
            MaskTDR.CustomFormat = " "
            MaskTDR.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskTDR.Value.Year
            Dim yTH As String = ""
            MaskTDR.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskTDR.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskTDR.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskAppDate_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskAppDate.MouseDown
        If MaskAppDate.Checked = False Then ClsDTP(MaskAppDate)
    End Sub

    Private Sub MaskAppDate_ValueChanged(sender As Object, e As EventArgs) Handles MaskAppDate.ValueChanged
        If MaskAppDate.Checked = False Then
            MaskAppDate.CustomFormat = " "
            MaskAppDate.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskAppDate.Value.Year
            Dim yTH As String = ""
            MaskAppDate.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskAppDate.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskAppDate.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskStart_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskStart.MouseDown
        If MaskStart.Checked = False Then ClsDTP(MaskStart)
    End Sub

    Private Sub MaskStart_ValueChanged(sender As Object, e As EventArgs) Handles MaskStart.ValueChanged
        If MaskStart.Checked = False Then
            MaskStart.CustomFormat = " "
            MaskStart.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskStart.Value.Year
            Dim yTH As String = ""
            MaskStart.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskStart.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskStart.CustomFormat = yTH

            Dim NewDate As String = ""
            Dim xstNewDate As String = ""
            Dim NewDate1 As Date
            Dim NewDate2 As Date
            Dim pPeriod As Integer = CDec(ChkNumber(txtPeriod.Text))

            NewDate = DateAdd(DateInterval.Month, pPeriod, MaskStart.Value).ToString("dd/MM/yyyy", engDateFormat)
            NewDate2 = DateAdd(DateInterval.Month, pPeriod, MaskStart.Value)
            ' ex วันหยุดคือวันที่ 4 ต้องเอาวันที่ 5มา (ของเก่าเป็น3)
            NewDate1 = NewDate2

            '' จำนอง / จำนอง + pn เลื่อน

            'If CmbCollReq.SelectedValue = "01" Or CmbCollReq.SelectedValue = "04" Then
            '    NewDate2 = ChkHoliday(NewDate2)
            'Else
            NewDate2 = NewDate2
            'End If

            xstNewDate = CDate(NewDate2).ToString("dd/MM/yyyy", engDateFormat)

            MaskExpiry.Format = DateTimePickerFormat.Custom
                yearTH = Mid(NewDate, 7, 4)
                If yearTH < 2500 Then
                    yearTH = MaskExpiry.Value.Year + 543
                End If
                yTH = "dd/MM/" & yearTH & ""
                MaskExpiry.CustomFormat = yTH
                MaskExpiry.Value = NewDate1
                MaskExpiry.Checked = True

                MaskFinishInt.Format = DateTimePickerFormat.Custom
                yearTH = Mid(xstNewDate, 7, 4)
                If yearTH < 2500 Then
                    yearTH = MaskFinishInt.Value.Year + 543
                End If
                yTH = "dd/MM/" & yearTH & ""
                MaskFinishInt.CustomFormat = yTH
                MaskFinishInt.Value = NewDate2
                MaskFinishInt.Checked = True

                If MaskStart.Checked = False Then
                    MaskExpiry.Checked = False
                    MaskFinishInt.Checked = False
                Else
                    MaskExpiry.Checked = True
                    MaskFinishInt.Checked = True
                End If

            End If

    End Sub

    Private Sub MaskExpiry_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskExpiry.MouseDown
        If MaskExpiry.Checked = False Then ClsDTP(MaskExpiry)
    End Sub

    Private Sub MaskExp_ValueChanged(sender As Object, e As EventArgs) Handles MaskExpiry.ValueChanged
        If MaskExpiry.Checked = False Then
            MaskExpiry.CustomFormat = " "
            MaskExpiry.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskExpiry.Value.Year
            Dim yTH As String = ""
            MaskExpiry.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskExpiry.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskExpiry.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskFinishInt_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskFinishInt.MouseDown
        If MaskFinishInt.Checked = False Then ClsDTP(MaskFinishInt)
    End Sub

    Private Sub MaskFinishInt_ValueChanged(sender As Object, e As EventArgs) Handles MaskFinishInt.ValueChanged
        If MaskFinishInt.Checked = False Then
            MaskFinishInt.CustomFormat = " "
            MaskFinishInt.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskFinishInt.Value.Year
            Dim yTH As String = ""
            MaskFinishInt.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskFinishInt.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskFinishInt.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskLegal_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskLegal.MouseDown
        If MaskLegal.Checked = False Then ClsDTP(MaskLegal)
    End Sub

    Private Sub MaskLegal_ValueChanged(sender As Object, e As EventArgs) Handles MaskLegal.ValueChanged
        If MaskLegal.Checked = False Then
            MaskLegal.CustomFormat = " "
            MaskLegal.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskLegal.Value.Year
            Dim yTH As String = ""
            MaskLegal.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskLegal.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskLegal.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskAppMeet_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskAppMeet.MouseDown
        If MaskAppMeet.Checked = False Then ClsDTP(MaskAppMeet)
    End Sub

    Private Sub MaskAppMeet_ValueChanged(sender As Object, e As EventArgs) Handles MaskAppMeet.ValueChanged
        If MaskAppMeet.Checked = False Then
            MaskAppMeet.CustomFormat = " "
            MaskAppMeet.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskAppMeet.Value.Year
            Dim yTH As String = ""
            MaskAppMeet.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskAppMeet.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskAppMeet.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskConfirm_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskStart.MouseDown
        If MaskStart.Checked = False Then ClsDTP(MaskStart)
    End Sub

    Private Sub MaskConfirm_ValueChanged(sender As Object, e As EventArgs) Handles MaskStart.ValueChanged
        If MaskStart.Checked = False Then
            MaskStart.CustomFormat = " "
            MaskStart.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskStart.Value.Year
            Dim yTH As String = ""
            MaskStart.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskStart.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskStart.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskSign_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskSign.MouseDown
        If MaskSign.Checked = False Then ClsDTP(MaskSign)
    End Sub

    Private Sub MaskSign_ValueChanged(sender As Object, e As EventArgs) Handles MaskSign.ValueChanged
        If MaskSign.Checked = False Then
            MaskSign.CustomFormat = " "
            MaskSign.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskSign.Value.Year
            Dim yTH As String = ""
            MaskSign.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskSign.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskSign.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskFirstPay_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskFirstPay.MouseDown
        If MaskFirstPay.Checked = False Then ClsDTP(MaskFirstPay)
    End Sub

    Private Sub MaskFirstPay_ValueChanged(sender As Object, e As EventArgs) Handles MaskFirstPay.ValueChanged
        If MaskFirstPay.Checked = False Then
            MaskFirstPay.CustomFormat = " "
            MaskFirstPay.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskFirstPay.Value.Year
            Dim yTH As String = ""
            MaskFirstPay.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskFirstPay.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskFirstPay.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskPledge_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskPledge.MouseDown
        If MaskPledge.Checked = False Then ClsDTP(MaskPledge)
    End Sub

    Private Sub MaskPledge_ValueChanged(sender As Object, e As EventArgs) Handles MaskPledge.ValueChanged
        If MaskPledge.Checked = False Then
            MaskPledge.CustomFormat = " "
            MaskPledge.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskPledge.Value.Year
            Dim yTH As String = ""
            MaskPledge.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskPledge.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskPledge.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskFreePledge_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskFreePledge.MouseDown
        If MaskFreePledge.Checked = False Then ClsDTP(MaskFreePledge)
    End Sub

    Private Sub MaskFreePledge_ValueChanged(sender As Object, e As EventArgs) Handles MaskFreePledge.ValueChanged
        If MaskFreePledge.Checked = False Then
            MaskFreePledge.CustomFormat = " "
            MaskFreePledge.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskFreePledge.Value.Year
            Dim yTH As String = ""
            MaskFreePledge.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskFreePledge.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskFreePledge.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskEntry_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskEntry.MouseDown
        If MaskEntry.Checked = False Then ClsDTP(MaskEntry)
    End Sub

    Private Sub MaskEntry_ValueChanged(sender As Object, e As EventArgs) Handles MaskEntry.ValueChanged
        If MaskEntry.Checked = False Then
            MaskEntry.CustomFormat = " "
            MaskEntry.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskEntry.Value.Year
            Dim yTH As String = ""
            MaskEntry.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskEntry.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskEntry.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskBEntry_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskBEntry.MouseDown
        If MaskBEntry.Checked = False Then ClsDTP(MaskBEntry)
    End Sub

    Private Sub MaskBEntry_ValueChanged(sender As Object, e As EventArgs) Handles MaskBEntry.ValueChanged
        If MaskBEntry.Checked = False Then
            MaskBEntry.CustomFormat = " "
            MaskBEntry.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskBEntry.Value.Year
            Dim yTH As String = ""
            MaskBEntry.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskBEntry.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskBEntry.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskRegDay_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskRegDay.MouseDown
        If MaskRegDay.Checked = False Then ClsDTP(MaskRegDay)
    End Sub

    Private Sub MaskRegDay_ValueChanged(sender As Object, e As EventArgs) Handles MaskRegDay.ValueChanged
        If MaskRegDay.Checked = False Then
            MaskRegDay.CustomFormat = " "
            MaskRegDay.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskRegDay.Value.Year
            Dim yTH As String = ""
            MaskRegDay.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskRegDay.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskRegDay.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskBRegDay_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskBRegDay.MouseDown
        If MaskBRegDay.Checked = False Then ClsDTP(MaskBRegDay)
    End Sub

    Private Sub MaskBRegDay_ValueChanged(sender As Object, e As EventArgs) Handles MaskBRegDay.ValueChanged
        If MaskBRegDay.Checked = False Then
            MaskBRegDay.CustomFormat = " "
            MaskBRegDay.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskBRegDay.Value.Year
            Dim yTH As String = ""
            MaskBRegDay.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskBRegDay.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskBRegDay.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskExpday_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskExpday.MouseDown
        If MaskExpday.Checked = False Then ClsDTP(MaskExpday)
    End Sub

    Private Sub MaskExpday_ValueChanged(sender As Object, e As EventArgs) Handles MaskExpday.ValueChanged
        If MaskExpday.Checked = False Then
            MaskExpday.CustomFormat = " "
            MaskExpday.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskExpday.Value.Year
            Dim yTH As String = ""
            MaskExpday.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskExpday.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskExpday.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskBExpday_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskBExpday.MouseDown
        If MaskBExpday.Checked = False Then ClsDTP(MaskBExpday)
    End Sub

    Private Sub MaskBExpday_ValueChanged(sender As Object, e As EventArgs) Handles MaskBExpday.ValueChanged
        If MaskBExpday.Checked = False Then
            MaskBExpday.CustomFormat = " "
            MaskBExpday.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskBExpday.Value.Year
            Dim yTH As String = ""
            MaskBExpday.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskBExpday.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskBExpday.CustomFormat = yTH
        End If
    End Sub

    Private Function ChkHoliday_Back2(as_date As String) As String
        Dim NextDate As String = ""
        Dim Holiday As Boolean
        Dim iDay As Integer

        'as_date ='dd/mm/yyyy'
        as_date = Replace(as_date, "/", "-")
        iDay = 0 : Holiday = True
        NextDate = as_date
        Do Until Holiday = False
            If iDay > 0 Then
                NextDate = DateAdd("d", -1, NextDate).ToString("yyyy/MM/dd", engDateFormat)
                'NextDate = NextDate.AddDays(-1)
            End If
            If Weekday(NextDate) = vbSaturday Or Weekday(NextDate) = vbSunday Then
                Holiday = True
            Else
                ConnectSQL()
                cSql = "select * from mHoliday where Hol_Date = '" & as_date & "'"
                cmd = New SqlClient.SqlCommand(cSql, conn)
                dr = cmd.ExecuteReader
                If dr.Read Then
                    Holiday = True
                Else
                    Holiday = False
                End If
                dr.Close()
                conn.Close()
            End If
            iDay = iDay + 1
        Loop
        Return NextDate
    End Function

    Private Sub GenDateExtend(AppNo As String)
        Dim LastSeq As Integer = 0
        Dim MaxSeq As Integer = 0
        Dim DayFrom As Integer = 0
        Dim DayTo As Integer = 0
        Dim LoanMonth As Integer = 0
        Dim TotalPeriod As Integer = 0
        Dim LoanPeriod As Integer = 0
        Dim k As Integer = 0
        Dim FromDate As String = ""
        Dim ToDate2 As String = ""
        Dim ExpireDate As String = ""
        Dim TmpExpDate As String = ""

        cSql = "Select  ExtendSeq as MaxSeq,LoanMonth   From pAppContract  Where AppID = '" & AppNo & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            LastSeq = dt1.Rows(0).Item("MaxSeq")
            TotalPeriod = dt1.Rows(0).Item("LoanMonth")
        End If

        cSql = "Select  *  From pAppCardEvent  Where AppID = '" & AppNo & "' And EventName = 'EXTEND'  And ExtendSeq = " & LastSeq & " "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            MaxSeq = IIf(IsDBNull(dt1.Rows(0).Item("EventInterest")), "0", dt1.Rows(0).Item("EventInterest")) + 1
            LoanPeriod = dt1.Rows(0).Item("LoanPeriod")
            ExpireDate = dt1.Rows(0).Item("ExpiryDate")
        End If
        TmpExpDate = Mid(ExpireDate, 1, 4) & "-" & Mid(ExpireDate, 5, 2) & "-" & Mid(ExpireDate, 7, 2)

        cSql = "select  * from pAppInterestRate  where AppID = '" & AppNo & "' And  SeqNo >= '" & MaxSeq & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For k = 0 To dt1.Rows.Count - 1

            LastSeq = dt1.Rows(k).Item("SeqNo")
            LoanMonth = dt1.Rows(k).Item("NoMonth")

            DayFrom = LoanPeriod / 12 * 365 + 1
            LoanPeriod = LoanPeriod + LoanMonth
            DayTo = LoanPeriod / 12 * 365

            FromDate = DateAdd("d", 1, TmpExpDate).ToString("yyyyMMdd")
            ToDate2 = DateAdd("m", LoanMonth, TmpExpDate).ToString("yyyyMMdd")
            TmpExpDate = Mid(ToDate2, 1, 4) & "-" & Mid(ToDate2, 5, 2) & "-" & Mid(ToDate2, 7, 2)

            cSql = "Update pAppInterestRate  Set  FromDate = '" & FromDate & "' , ToDate = '" & ToDate2 & "' , FromDay = " & DayFrom & " ,  " &
                        "ToDay = " & DayTo & "  where AppID = '" & AppNo & "' And  SeqNo = '" & LastSeq & "' "
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
        Next

        TmpExpDate = Mid(ToDate2, 1, 4) & "-" & Mid(ToDate2, 5, 2) & "-" & Mid(ToDate2, 7, 2)
        ToDate2 = DateAdd("d", 1, TmpExpDate).ToString("yyyyMMdd")

        cSql = "Update pAppInterestRate  Set  ToDate = '" & ToDate2 & "'  where AppID = '" & AppNo & "' And  SeqNo = '" & LastSeq & "' "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim cCheckExGen As Boolean = False

        Dim test1 As String = ""
        Dim test2 As String = ""

        If MskFirstPayDate.MaskCompleted = True Then
            test1 = Date2YMDeng(MskFirstPayDate.Text, "")
            test2 = Date2YMDeng(mskShowExpDate.Text, "")
        End If

        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        If txtCustID.Text = "" Then
            MsgBox("Please Select Customer Before Save ", MsgBoxStyle.Information)
            txtCustID.Focus()
            Exit Sub
        End If

        If txtSubEvent.Text = "EXTEND" Then
            Dim zTimeExp As String = ""
            Dim aTimeExp As Date

            cSql = "select * from pAppContract where AppID ='" & lblAppID.Text & "' "
            dt1 = GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                If Not IsDBNull(dt1.Rows(0).Item("ExpiryDate")) Then
                    zTimeExp = ChkNull(dt1.Rows(0).Item("ExpiryDate").ToString)
                    If zTimeExp <> "" Then
                        aTimeExp = Convert.ToDateTime(zTimeExp)
                        zTimeExp = aTimeExp.ToString("yyyyMMdd", engDateFormat)
                    End If
                End If
            End If
            dt1.Dispose()
            ''ลองเช็คจาก fromdate > todate
            cSql = "select * from pAppInterestRate where ToDate >= '" & zTimeExp & "' and appid ='" & lblAppID.Text & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                cCheckExGen = True
            End If
            dt1.Dispose()
            If cCheckExGen = True Then
                MsgBox("Please Add Extend Interest Before Save ", MsgBoxStyle.Information)
                BtnAdjust.Focus()
                Exit Sub
            End If
            If Mid(lblConNo.Text, 1, 3) = "RP." Then
                If MskFirstPayDate.MaskCompleted = False Then
                    MsgBox("Please Insert New First Paydate ", MsgBoxStyle.Information)
                    MskFirstPayDate.Focus()
                    Exit Sub
                End If
                If rbPaidYes.Checked = False And rbPaidNo.Checked = False Then
                    MsgBox("Please Select Paid Interest At Due ", MsgBoxStyle.Information)
                    Exit Sub
                End If
            End If
        End If


        Dim cExpiryDate As String = ""
        Dim cExtendPeriod As Integer = 0
        Dim cNewExpriry As String = ""
        Dim cNewExpriry8 As String = ""
        Dim cEventSeq As String = ""
        Dim aSeq As Integer = 0

        Dim timeNewExp As String = ""
        If MaskNewExpDate.Checked = True Then
            timeNewExp = MaskNewExpDate.Value.ToString("yyyy/MM/dd", engDateFormat)
            If Val(Mid(timeNewExp, 1, 4)) > 2500 Then
                timeNewExp = Val(Mid(timeNewExp, 1, 4)) - 543 & Mid(timeNewExp, 5, 6)
            End If
        End If


        cSql = "select MAX(SeqNo) as SeqNo from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "' and EventName ='" & txtSubEvent.Text & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cEventSeq = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
        End If
        dt1.Dispose()

        cSql = "select MAX(SeqNo) as SeqNo from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "' and EventName ='" & txtSubEvent.Text & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            aSeq = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
        End If
        dt1.Dispose()

        cSql = "select * from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "' and SeqNo ='" & aSeq & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cExpiryDate = ChkNull(dt1.Rows(0).Item("Expirydate"))
            cExtendPeriod = ChkNumber(ChkNull(dt1.Rows(0).Item("Extendperiod")))
        End If
        dt1.Dispose()

        Dim cExpiryDate2 As Date
        Dim cExpiryDate3 As Date
        Dim cNewExpriryOld As String = ""
        Dim cExpDateString As String = ""
        If cExpiryDate <> "" Then
            cExpiryDate2 = GetYear(Mid(cExpiryDate, 1, 4)) & "-" & Mid(cExpiryDate, 5, 2) & "-" & Mid(cExpiryDate, 7, 2)
            '07/09/2021 ไม่เพิ่มวัน ex เช่นอันเก่า หมดอายุ 11/12/62 ปีต่อมาก็ต้อง 11/12/63 วันที่ต้องไม่เปลี่ยน recaldate = expirydate เก่า+1วัน
            cNewExpriryOld = cExpiryDate2.ToString("yyyy/MM/dd", engDateFormat)
            'cExpiryDate2 = ChkHoliday_Back(cExpiryDate2)
            cNewExpriry = DateAdd(DateInterval.Month, cExtendPeriod, cExpiryDate2).ToString("yyyy/MM/dd", engDateFormat)
            If Mid(cNewExpriry, 1, 4) > 2500 Then
                cNewExpriry = Mid(cNewExpriry, 1, 4) - 543 & Mid(cNewExpriry, 5, 6)
            ElseIf Mid(cNewExpriry, 1, 4) < 1600 Then
                cNewExpriry = Mid(cNewExpriry, 1, 4) + 543 & Mid(cNewExpriry, 5, 6)
            End If
            '02 03 เช็คว่าเลื่อนวันหรือไม่ ***11/09/2567 ไม่เลื่อน เลื่อแค่จำนอง+จำนองpn | 04/06/2568 ไม่ต้องเลื่อนทุกเคส
            'If CmbCollReq.SelectedValue = "02" Or CmbCollReq.SelectedValue = "03" Then
            'cExpiryDate2 = GetYear(Mid(cNewExpriry, 1, 4)) & Mid(cNewExpriry, 5, 6)
            'cExpDateString = ChkHoliday_Back2(cNewExpriry)
            cExpDateString = cNewExpriry

                cNewExpriry = Replace(cExpDateString, "-", "/")
                If Mid(cNewExpriry, 1, 4) > 2500 Then
                    cNewExpriry = Mid(cNewExpriry, 1, 4) - 543 & Mid(cNewExpriry, 5, 6)
                ElseIf Mid(cNewExpriry, 1, 4) < 1600 Then
                    cNewExpriry = Mid(cNewExpriry, 1, 4) + 543 & Mid(cNewExpriry, 5, 6)
                End If
            'ElseIf CmbCollReq.SelectedValue = "01" Or CmbCollReq.SelectedValue = "04" Then

            '    cExpDateString = ChkHoliday_Back2(cNewExpriry)

            '    cNewExpriry = Replace(cExpDateString, "-", "/")
            '    If Mid(cNewExpriry, 1, 4) > 2500 Then
            '        cNewExpriry = Mid(cNewExpriry, 1, 4) - 543 & Mid(cNewExpriry, 5, 6)
            '    ElseIf Mid(cNewExpriry, 1, 4) < 1600 Then
            '        cNewExpriry = Mid(cNewExpriry, 1, 4) + 543 & Mid(cNewExpriry, 5, 6)
            '    End If
            'End If

            If txtSubEvent.Text = "ADJUST EXTEND" Then
                If CmbCollReq.SelectedValue = "02" Or CmbCollReq.SelectedValue = "03" Then
                    cNewExpriry = timeNewExp
                    cNewExpriryOld = timeNewExp
                End If
            End If
            '' maybe update only case 02 and 03
            cSql = "Update pAppContract set Expirydate ='" & cNewExpriryOld & "',TermSheetCreDate='" & cNewExpriry & "'," _
                             & "ExtendSeq='" & ChkNumber(txtExtendSeq.Text) & "' Where AppID='" & Trim(lblAppID.Text) & "'  "
            GetExecuteNonQuery(cSql)
        End If

        Me.Cursor = Cursors.WaitCursor

        Dim timeApp As String = ""
        Dim timeRec As String = ""
        Dim timemeet As String = ""
        Dim timenextre As String = ""
        Dim time1 As String = ""
        Dim timeJudge As String = ""
        Dim timecuscon As String = ""
        Dim timesign As String = ""
        Dim timeAppoint As String = ""
        Dim timeIns As String = ""
        Dim timeExp As String = ""
        Dim timefirst As String = ""

        If MaskAppDate.Checked = True Then
            timeApp = MaskAppDate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskAppMeet.Checked = True Then
            timemeet = MaskAppMeet.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskStart.Checked = True Then
            timecuscon = MaskStart.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskSign.Checked = True Then
            timesign = MaskSign.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskJudge.Checked = True Then
            timeJudge = MaskJudge.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim cIflag As String = ""

        If rbNone.Checked = True Then
            cIflag = "N"
        ElseIf rbMonth.Checked = True Then
            cIflag = "M"
        ElseIf rbDis.Checked = True Then
            cIflag = "D"
        End If

        Dim cOption As String = ""

        If rbIntHous.Checked = True Then
            cOption = "H"
        ElseIf rbIntSme.Checked = True Then
            cOption = "S"
        ElseIf rbIntCorp.Checked = True Then
            cOption = "C"
        End If

        Dim cUpdate As String = ""
        Dim cUid As String = cUserID
        Dim cSeq As String = ""
        Dim ApStats As String = ""
        Dim CoStats As String = ""
        Dim SuStats As String = ""
        Dim cMulti As String = ""
        Dim cSubcon As String = ""
        Dim CustSeq As String
        Dim AddNew As Boolean

        Dim cOldConstatus As String = ""

        cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cOldConstatus = dt1.Rows(0).Item("ConStatus")
        End If
        dt1.Dispose()

        cUpdate = GetSaveDate()
        cSeq = 1
        ApStats = "N"
        If cOldConstatus = "" Or cOldConstatus = "N" Then
            CoStats = "N"
        ElseIf cOldConstatus = "W" Then
            CoStats = "W"
        ElseIf cOldConstatus = "V" Then
            CoStats = "V"
        End If
        SuStats = "N"

        Dim cYear As Integer = Mid(GetDateNow("YMD"), 1, 4)
        If cYear > 2500 Then
            cYear = cYear - 543
        ElseIf cYear < 2500 Then
            cYear = cYear + 543
        End If

        If ChkMaincon.Checked = True Then
            cMulti = "Y"
            cSubcon = "Y"
        Else
            cMulti = "N"
            cSubcon = "N"
        End If

        Dim sStatus As String = ""
        If txtSubEvent.Text = "RESTRUCTURE" Then
            sStatus = "ISSUE-R"
        Else
            sStatus = "ISSUE"
        End If

        Dim sEventStats As String = ""
        sEventStats = "N"

        Dim cDateOfPay As String = ""

        If CmbPeriodDay.Text.Count > 2 Then
            cDateOfPay = Mid(CmbPeriodDay.Text, 1, 2)
        Else
            cDateOfPay = CmbPeriodDay.Text
        End If

        Dim cMax As Integer = 999
        Dim cBal As Integer = 0
        Dim cUpApp As String = ""
        Dim YY As String = Mid(Date.Now.ToString("yyyy", engDateFormat) + 543, 1, 4)
        Dim YYConID As String = Mid(timeApp, 1, 4)

        Dim cBorName As String = ""
        Dim cCoBorName As String = ""
        Dim cCoBorFullName As String = ""
        Dim cCoBorType As String = ""

        Dim cTDRDate As String = ""

        If MaskTDR.Checked = True Then
            cTDRDate = MaskTDR.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim cTDRStatus As String = ""
        Dim cTDRType As String = ""

        cTDRStatus = "A"

        If RdTDR.Checked = True Then
            cTDRType = "TRD"
        ElseIf RdDR.Checked = True Then
            cTDRType = "DR"
        End If

        Dim cApplyType As String = ""

        If rbAp1.Checked = True Then
            cApplyType = "1"
        ElseIf rbAp2.Checked = True Then
            cApplyType = "2"
        ElseIf rbApp2.Checked = True Then
            cApplyType = "4"
        End If

        Dim KYCflag As String = ""
        If rbStat1.Checked = True Then
            KYCflag = "1"
        ElseIf rbStat2.Checked = True Then
            KYCflag = "2"
        ElseIf rbStat3.Checked = True Then
            KYCflag = "3"
        End If

        Try
            BeginTran()
            If Trim(lblAppID.Text) = "" Then
                AddNew = True
                CustSeq = GenCounterid("A", YY) 'GenAppNo(cYear)
                lblAppID.Text = CustSeq
            End If
            cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)

            If DgvCoBorrow.Rows.Count > 0 Then
                For i = 0 To DgvCoBorrow.Rows.Count - 1
                    If IsDBNull(DgvCoBorrow.Rows(i).Cells(2).Value) = True Then
                        cCoBorType = ""
                    Else
                        cCoBorType = DgvCoBorrow.Rows(i).Cells(2).Value
                    End If
                    If IsDBNull(DgvCoBorrow.Rows(i).Cells(4).Value) = True Then
                        cCoBorName = ""
                    Else
                        cCoBorName = DgvCoBorrow.Rows(i).Cells(4).Value
                    End If
                    If cCoBorType = "B" Then
                        cCoBorFullName = "และ " & cCoBorName & " "
                        cBorName += cCoBorFullName
                    End If
                Next
            End If

            If dt1.Rows.Count = 0 Then

                cSql = "insert into pAppContract (AppID,AppDate,ConID,AppStatus,ConStatus,SubStatus,AppCIFNo,AppLO,ApplyType," _
                        & "LoanType,LoanPurpose,CollAcceptCode,CollValue,LoanAmount,LoanBalance,LoanMonth, " _
                        & "InterestType,IntBaseRate,IntSpread,CurIntRate,PaymentType,PayIntPeriod,DayofPayment,DrawDownType, " _
                        & "AppRemark,IntMulti,IntPayFlag,JudgeDate,JudgeRemark,ReferConID," _
                        & "ReferConIDAmt,IntOption,SubContractFlag,SubContractNo,SubEvent,BorrowName) values ('" _
                        & Trim(lblAppID.Text) & "'," & IIf(timeApp = "", "null", "'" & timeApp & "'") & ",'" & Trim(lblConNo.Text) & "','" _
                        & Trim(ApStats) & "','" & Trim(CoStats) & "','" & Trim(SuStats) & "','" & Trim(txtCustID.Text) & "','" _
                        & Trim(CmbLoanOff.SelectedValue) & "','" & Trim(cApplyType) & "','" & Trim(CmbLoanType.SelectedValue) & "','" _
                        & Trim(txtPurposeID.Text) & "','" & Trim(CmbCollReq.SelectedValue) & "','" & (ChkNumber(txtAppPrice.Text)) & "','" _
                        & (ChkNumber(txtAppAmount.Text)) & "','" & Trim(cBal) & "','" & Trim(txtPeriod.Text) & "','" _
                        & Trim(CmbIntRate.SelectedValue) & "','" & Trim(txtRate.Text) & "','" & (ChkNumber(txtSpread.Text)) & "','" _
                        & Trim(txtIntCur.Text) & "','" & Trim(CmbPayType.SelectedIndex) & "','" & Trim(txtPayPeriod.Text) & "','" _
                        & Trim(cDateOfPay) & "','" & Trim(CmbDrawType.SelectedIndex) & "','" _
                        & Trim(txtAppRem.Text) & "','" & Trim(cMulti) & "','" & Trim(cIflag) & "'," _
                        & IIf(timeJudge = "", "null", "'" & timeJudge & "'") & ",'" & Trim(txtJudgeRem.Text) & "','" & Trim(txtReferID.Text) & "','" _
                        & (ChkNumber(txtReferAmt.Text)) & "','" & Trim(cOption) & "','" & Trim(cSubcon) & "','" & Trim(txtSubContract.Text) & "','" _
                        & sStatus & "','" & cBorName & "')"
                GetExecuteNonQueryTran(cSql)

                If txtSubEvent.Text = "" Then
                    cSql = "select MAX(SeqNo) as SeqNo from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        cSeq = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
                        cSeq = cSeq + 1
                    Else
                        cSeq = 1
                    End If

                    cSql = "Select * from pAppCardEvent " _
                    & "where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & cSeq & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count = 0 Then

                        Dim cEventdate As String = ""

                        cEventdate = GetDateNowEng()
                        cEventdate = Mid(cEventdate, 7, 4) & Mid(cEventdate, 4, 2) & Mid(cEventdate, 1, 2)

                        cSql = "insert into pAppCardEvent (AppID,SeqNo,EventDate,EventName,EventStatus,LoanPeriod,LoanBalance,InterestRate," _
                                & "UserDate,UserBy) values ('" & Trim(lblAppID.Text) & "','" _
                                & Trim(cSeq) & "','" & Trim(cEventdate) & "','" & Trim(sStatus) & "','" & Trim(sEventStats) & "','" _
                                & Trim(txtPeriod.Text) & "','" & cBal & "','" _
                                & Trim(txtRate.Text) & "','" & GetSaveDate() & "','" & cUserID & "')"
                        GetExecuteNonQueryTran(cSql)
                    End If
                End If
                '261120
            Else

                cSql = "update pAppContract set AppDate=" & IIf(timeApp = "", "null", "'" & timeApp & "'") & "," _
                  & "AppStatus='" & Trim(ApStats) & "',ConStatus='" & Trim(CoStats) & "',SubStatus='" & Trim(SuStats) & "'," _
                  & "AppCIFNo='" & Trim(txtCustID.Text) & "',AppLO='" & Trim(CmbLoanOff.SelectedValue) & "',ApplyType='" & Trim(cApplyType) & "'," _
                  & "LoanType='" & Trim(CmbLoanType.SelectedValue) & "',LoanPurpose='" & Trim(txtPurposeID.Text) & "',CollAcceptCode='" & Trim(CmbCollReq.SelectedValue) & "'," _
                  & "CollValue='" & ChkNumber(txtAppPrice.Text) & "',LoanAmount='" & ChkNumber(txtAppAmount.Text) & "'," _
                  & "LoanMonth='" & Trim(txtPeriod.Text) & "',ConID='" & Trim(lblConNo.Text) & "'," _
                  & "InterestType='" & Trim(CmbIntRate.SelectedValue) & "',IntBaseRate='" & ChkNumber(txtRate.Text) & "'," _
                  & "IntSpread='" & (ChkNumber(txtSpread.Text)) & "',CurIntRate='" & ChkNumber(txtIntCur.Text) & "',IntPayFlag='" & Trim(cIflag) & "'," _
                  & "PaymentType='" & Trim(CmbPayType.SelectedIndex) & "',PayIntPeriod='" & Trim(txtPayPeriod.Text) & "'," _
                  & "DayofPayment='" & Trim(cDateOfPay) & "',DrawDownType='" & Trim(CmbDrawType.SelectedIndex) & "'," _
                  & "AppRemark='" & Trim(txtAppRem.Text) & "',IntMulti='" & Trim(cMulti) & "'," _
                  & "JudgeDate=" & IIf(timeJudge = "", "null", "'" & timeJudge & "'") & ",JudgeRemark='" & Trim(txtJudgeRem.Text) & "'," _
                  & "ReferConID='" & Trim(txtReferID.Text) & "',ReferConIDAmt='" & ChkNumber(txtReferAmt.Text) & "'," _
                  & "IntOption='" & Trim(cOption) & "',SubContractFlag='" & Trim(cSubcon) & "',SubContractNo='" & Trim(txtSubContract.Text) & "'," _
                  & "BorrowName='" & cBorName & "'" _
                  & " where AppID='" & Trim(lblAppID.Text) & "' "

                GetExecuteNonQueryTran(cSql)

                If txtSubEvent.Text = "ISSUE" Then
                    cSql = "select MAX(SeqNo) as SeqNo from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        cSeq = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
                        'cSeq = cSeq + 1
                    Else
                        cSeq = 1
                    End If

                    Dim cEventdate As String = ""

                    cEventdate = GetDateNowEng()
                    cEventdate = Mid(cEventdate, 7, 4) & Mid(cEventdate, 4, 2) & Mid(cEventdate, 1, 2)

                    cSql = "Select * from pAppCardEvent " _
                    & "where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & cSeq & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count = 0 Then

                        cSeq = cSeq + 1
                        cSql = "insert into pAppCardEvent (AppID,SeqNo,EventDate,EventName,EventStatus,LoanPeriod,LoanBalance,InterestRate," _
                                & "UserDate,UserBy) values ('" & Trim(lblAppID.Text) & "','" _
                                & Trim(cSeq) & "','" & Trim(cEventdate) & "','" & Trim(txtSubEvent.Text) & "','" & Trim(sEventStats) & "','" _
                                & Trim(txtPeriod.Text) & "','" & cBal & "','" _
                                & Trim(txtRate.Text) & "','" & GetSaveDate() & "','" & cUserID & "')"
                        GetExecuteNonQueryTran(cSql)

                    Else

                        cSql = "update pAppCardEvent set EventDate='" & Trim(cEventdate) & "',EventName='" & Trim(txtSubEvent.Text) & "',EventStatus='" & Trim(sEventStats) & "'," _
                      & "LoanPeriod='" & Trim(txtPeriod.Text) & "',LoanBalance='" & cBal & "',InterestRate='" & Trim(txtRate.Text) & "'," _
                       & "UserDate='" & GetSaveDate() & "',UserBy='" & Trim(cUserID) & "'" _
                       & "where AppID ='" & Trim(lblAppID.Text) & "' and SeqNo='" & cSeq & "' "

                        GetExecuteNonQueryTran(cSql)
                    End If
                End If

            End If

            cSql = "select * from pAppContract_Log where AppID='" & Trim(lblAppID.Text) & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count = 0 Then
                cSql = "insert into pAppContract_Log (AppID,OpenUser,UpdateDate) values ('" & Trim(lblAppID.Text) & "','" _
                                              & cUid & "','" & cUpdate & "')"
                GetExecuteNonQueryTran(cSql)
            Else
                cSql = "Update pAppContract_Log set OpenUser ='" & cUid & "',UpdateDate ='" & cUpdate & "' " _
                  & " Where AppID='" & Trim(lblAppID.Text) & "'  "
                GetExecuteNonQueryTran(cSql)

            End If
            dt2.Dispose()

            cSql = "select * from pAppContract_TDR where AppID='" & Trim(lblAppID.Text) & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count = 0 Then
                cSql = "insert into pAppContract_TDR (AppID,ReferConID,TDRDate,TDRStatus,TDRType,Remark,ConfirmINT,
                        SuspenseINT,SubCode) values ('" & Trim(lblAppID.Text) & "','" & Trim(txtReferID.Text) & "'," _
                        & IIf(cTDRDate = "", "null", "'" & cTDRDate & "'") & ",'" & cTDRStatus & "','" & cTDRType & "','" _
                        & Trim(txtRemarkTDR.Text) & "','" & ChkNumber(TxtConfINT.Text) & "','" _
                        & ChkNumber(TxtSuspINT.Text) & "','" & Trim(cmbTDRSubCode.Text) & "')"
                GetExecuteNonQueryTran(cSql)
            Else
                cSql = "Update pAppContract_TDR set ReferConID ='" & Trim(txtReferID.Text) & "'," _
                  & "TDRDate=" & IIf(cTDRDate = "", "null", "'" & cTDRDate & "'") & ",TDRStatus='" & Trim(cTDRStatus) & "'," _
                  & "TDRType='" & Trim(cTDRType) & "',Remark='" & Trim(txtRemarkTDR.Text) & "'," _
                  & "ConfirmINT='" & ChkNumber(TxtConfINT.Text) & "',SuspenseINT='" & ChkNumber(TxtSuspINT.Text) & "'" _
                  & " Where AppID='" & Trim(lblAppID.Text) & "'  "
                GetExecuteNonQueryTran(cSql)

            End If
            dt2.Dispose()

            cSql = "Delete pAppCollateral where AppID ='" & lblAppID.Text & "' "
            GetExecuteNonQueryTran(cSql)

            Dim CollNo As String = ""
            Dim LAmount As String = ""
            Dim CBalance As String = ""
            Dim LCollType As String = ""
            Dim LCollLevel As String = ""
            Dim LMortType As String = ""
            Dim LCombinedAmt As String = ""
            Dim LCollRefNo As String = ""
            Dim LAddSec As String = ""

            For i = 0 To dgvSelectColl.RowCount - 1
                If i >= 1 Then
                    cSeq = cSeq + 1
                End If
                If IsDBNull(dgvSelectColl.Rows(i).Cells(0).Value) = True Then
                    CollNo = ""
                Else
                    CollNo = dgvSelectColl.Rows(i).Cells(0).Value
                End If
                If IsDBNull(dgvSelectColl.Rows(i).Cells(1).Value) = True Then
                    CBalance = ""
                Else
                    CBalance = dgvSelectColl.Rows(i).Cells(1).Value
                End If
                If IsDBNull(dgvSelectColl.Rows(i).Cells(2).Value) = True Then
                    LAmount = ""
                Else
                    LAmount = dgvSelectColl.Rows(i).Cells(2).Value
                End If
                If IsDBNull(dgvSelectColl.Rows(i).Cells(3).Value) = True Then
                    LCollType = ""
                Else
                    LCollType = dgvSelectColl.Rows(i).Cells(3).Value
                End If
                If IsDBNull(dgvSelectColl.Rows(i).Cells(4).Value) = True Then
                    LCollLevel = ""
                Else
                    LCollLevel = dgvSelectColl.Rows(i).Cells(4).Value
                End If
                If IsDBNull(dgvSelectColl.Rows(i).Cells(6).Value) = True Then
                    LMortType = ""
                Else
                    LMortType = dgvSelectColl.Rows(i).Cells(6).Value
                End If
                If IsDBNull(dgvSelectColl.Rows(i).Cells(7).Value) = True Then
                    LCombinedAmt = ""
                Else
                    LCombinedAmt = dgvSelectColl.Rows(i).Cells(7).Value
                End If
                If IsDBNull(dgvSelectColl.Rows(i).Cells(8).Value) = True Then
                    LCollRefNo = ""
                Else
                    LCollRefNo = dgvSelectColl.Rows(i).Cells(8).Value
                End If
                If IsDBNull(dgvSelectColl.Rows(i).Cells(9).Value) = True Then
                    LAddSec = ""
                Else
                    LAddSec = dgvSelectColl.Rows(i).Cells(9).Value
                End If
                cSql = "insert into pAppCollateral (AppID,SeqNo,CollNo,LoanAmt,CollBalance,Colltype,CollLevel,
                        MortgageType,CombinedAppvAmt,CollReferNo,AddSecurities) values ('" & Trim(lblAppID.Text) & "','" & Trim(cSeq) & "','" _
                            & Trim(CollNo) & "','" & (ChkNumber(LAmount)) & "','" & (ChkNumber(CBalance)) & "','" _
                            & Trim(LCollType) & "','" & Trim(LCollLevel) & "','" & Trim(LMortType) & "','" _
                            & (ChkNumber(LCombinedAmt)) & "','" & Trim(LCollRefNo) & "','" & Trim(LAddSec) & "')"
                GetExecuteNonQueryTran(cSql)
            Next i

            If txtSubEvent.Text = "ISSUE" Or txtSubEvent.Text = "ISSUE-R" Or txtSubEvent.Text = "RESTRUCTURE" Or txtSubEvent.Text = "" Then
                SaveAppInterest()
                'ElseIf txtSubEvent.Text = "EXTEND" Then
                '    SaveAppInterestExtend()
            End If

            If DgvCoBorrow.Rows.Count >= 0 Then
                cSql = "Delete pAppCollBorrow where AppID ='" & lblAppID.Text & "' "
                GetExecuteNonQueryTran(cSql)

                Dim cCifCode As String = ""
                Dim coType As String = ""

                For i = 0 To DgvCoBorrow.RowCount - 1
                    If i >= 1 Then
                        cSeq = cSeq + 1
                    End If

                    If IsDBNull(DgvCoBorrow.Rows(i).Cells(1).Value) = True Then
                        cCifCode = ""
                    Else
                        cCifCode = DgvCoBorrow.Rows(i).Cells(1).Value
                    End If
                    If IsDBNull(DgvCoBorrow.Rows(i).Cells(2).Value) = True Then
                        coType = ""
                    Else
                        coType = DgvCoBorrow.Rows(i).Cells(2).Value
                    End If

                    cSql = "insert into pAppCollBorrow (CIFCode,AppID,Type) values ('" & Trim(cCifCode) & "','" & Trim(lblAppID.Text) & "','" & Trim(coType) & "')"
                    GetExecuteNonQueryTran(cSql)
                Next i
            End If
            'Oldtermsave

            cSql = "select * from pAppcontract_Detail where AppID='" & Trim(lblAppID.Text) & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count = 0 Then
                cSql = "insert into pAppcontract_Detail (AppID,ConID,LoanDesc,KYC,IntDetails) values ('" & Trim(lblAppID.Text) & "','" _
                           & Trim(lblConNo.Text) & "','" & Trim(txtDesc.Text) & "','" & Trim(KYCflag) & "','" & Trim(TextIntDet.Text) & "')"
                GetExecuteNonQueryTran(cSql)
            Else
                cSql = "Update pAppcontract_Detail set ConID ='" & Trim(lblConNo.Text) & "',LoanDesc ='" & Trim(txtDesc.Text) & "'," _
                  & "KYC='" & Trim(KYCflag) & "',IntDetails='" & Trim(TextIntDet.Text) & "' " _
                  & " Where AppID='" & Trim(lblAppID.Text) & "'  "
                GetExecuteNonQueryTran(cSql)

            End If
            dt2.Dispose()

            CommitTran()

            If txtSubEvent.Text <> "ADJUST PAYMENT & INTEREST" And txtSubEvent.Text <> "EDIT" _
                And txtSubEvent.Text <> "ADJUST EXTEND" And txtSubEvent.Text <> "EXTEND" And txtSubEvent.Text <> "EDIT COLLATERAL" Then
                SaveAppIntTmp()
            End If

            If txtSubEvent.Text = "EXTEND" Then
                Dim cPaidFlag As String = ""
                Dim xFirstPaydate As String = ""

                If MskFirstPayDate.MaskCompleted = True Then
                    xFirstPaydate = Date2YMDeng(MskFirstPayDate.Text, "")
                End If

                If rbPaidYes.Checked = True Then
                    cPaidFlag = "PAID"
                ElseIf rbPaidNo.Checked = True Then
                    cPaidFlag = "UNPAID"
                End If

                cSql = "update pAppCardEvent set EventSub='" & Trim(cPaidFlag) & "',FirstPayDate='" & Trim(xFirstPaydate) & "' " _
                         & " where AppID='" & Trim(lblAppID.Text) & "' and SeqNo ='" & cEventSeq & "' "
                GetExecuteNonQuery(cSql)
            End If

            If txtSubEvent.Text = "RESTRUCTURE" Then
                cSql = "Update pAppContract set AppStatus ='Q' Where ConID='" & Trim(txtReferID.Text) & "'"
                GetExecuteNonQuery(cSql)
            End If

            MsgBox("Save Completed", MsgBoxStyle.Information)
            LoadApp(lblAppID.Text)
            '  ShowIntRate()
        Catch ex As Exception

            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
        Me.Cursor = Cursors.Default
    End Sub

    Public Function FindFileName(ByVal cFile As String) As String
        Dim cDesName As String = cFile
        Do While True
            cDesName = Mid(cDesName, InStr(cDesName, "\") + 1)
            If InStr(cDesName, "\") = 0 Then Exit Do
        Loop
        Return cDesName
    End Function

    Private Sub SaveAppIntTmp()
        Dim xRowcount As String = ""
        cSql = "Select * from Tmp_AppInterest  where AppID = '" & lblAppID.Text & "' Order by Minno "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim C As Integer = 0
        xRowcount = dt1.Rows.Count
        For i = 0 To dt1.Rows.Count - 1
            If i = 0 Then
                cSql = "Delete pAppInterestRate where AppID ='" & lblAppID.Text & "' and ProgessFlag <> 'A' "
                GetExecuteNonQuery(cSql)
            End If
            'If txtSubEvent.Text = "EXTEND" Or txtSubEvent.Text = "ADJUST EXTEND" Then
            '    If xRowcount < 1 Then
            '        xCheckExtend = False
            '        Exit Sub
            '    End If
            'End If

            cSql = "insert into pAppInterestRate (AppID,SeqNo,NoMonth,RateType,BaseIntRate,Spread,IntRate,PeriodAmt,Minno,MaxNo,PayType,ProgessFlag) values ('" _
            & dt1.Rows(i).Item("AppID") & "'," & dt1.Rows(i).Item("SeqNo") & ",'" _
            & dt1.Rows(i).Item("NoMonth") & "','" & dt1.Rows(i).Item("RateType") & "','" & dt1.Rows(i).Item("BaseIntRate") & "','" _
            & dt1.Rows(i).Item("Spread") & "','" & dt1.Rows(i).Item("IntRate") & "','" & dt1.Rows(i).Item("PeriodAmt") & "','" _
            & dt1.Rows(i).Item("Minno") & "','" & dt1.Rows(i).Item("MaxNo") & "','" & dt1.Rows(i).Item("PayType") & "','P')"
            cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        Next
    End Sub

    Private Sub SaveAppInterest()
        cSql = "Delete pAppInterestRate where AppID ='" & lblAppID.Text & "' "
        GetExecuteNonQueryTran(cSql)
        cSql = "Delete Tmp_AppInterest where AppID ='" & lblAppID.Text & "' "
        GetExecuteNonQueryTran(cSql)

        Dim IntRate As String = ""
        Dim nMonth As String = ""
        Dim rType As String = ""
        Dim bIntRate As String = ""
        Dim IntAmt As String = ""
        Dim pMinNo As Integer = 1
        Dim IntMax As Integer = 0
        Dim sP As String = ""
        Dim PayType As String = ""
        Dim pMin As String = ""
        Dim pMax As String = ""
        Dim cSeq As Integer = 1

        For i = 0 To dgvIntRate.RowCount - 1

            If i >= 1 Then
                cSeq = cSeq + 1
            End If
            If IsDBNull(dgvIntRate.Rows(i).Cells(0).Value) = True Then
                nMonth = ""
            Else
                nMonth = dgvIntRate.Rows(i).Cells(0).Value
            End If

            If IsDBNull(dgvIntRate.Rows(i).Cells(1).Value) = True Then
                pMin = ""
            Else
                pMin = dgvIntRate.Rows(i).Cells(1).Value
            End If

            If IsDBNull(dgvIntRate.Rows(i).Cells(2).Value) = True Then
                pMax = ""
            Else
                pMax = dgvIntRate.Rows(i).Cells(2).Value
            End If

            If IsDBNull(dgvIntRate.Rows(i).Cells(3).Value) = True Then
                PayType = ""
            Else
                PayType = dgvIntRate.Rows(i).Cells(3).Value
            End If

            If IsDBNull(dgvIntRate.Rows(i).Cells(5).Value) = True Then
                rType = ""
            Else
                rType = dgvIntRate.Rows(i).Cells(5).Value
            End If

            If IsDBNull(dgvIntRate.Rows(i).Cells(6).Value) = True Then
                bIntRate = ""
            Else
                bIntRate = dgvIntRate.Rows(i).Cells(6).Value
            End If

            If IsDBNull(dgvIntRate.Rows(i).Cells(7).Value) = True Then
                sP = ""
            Else
                sP = ChkNumber(dgvIntRate.Rows(i).Cells(7).Value)
            End If

            If IsDBNull(dgvIntRate.Rows(i).Cells(8).Value) = True Then
                IntRate = ""
            Else
                IntRate = dgvIntRate.Rows(i).Cells(8).Value
            End If

            If IsDBNull(dgvIntRate.Rows(i).Cells(9).Value) = True Then
                IntAmt = ""
            Else
                IntAmt = ChkNumber(dgvIntRate.Rows(i).Cells(9).Value)
            End If
            If i = 0 Then
                cSql = "update pAppContract set InterestType='" & Trim(rType) & "',IntBaseRate='" & Trim(bIntRate) & "'," _
                & "IntSpread='" & Trim(sP) & "',CurIntRate='" & Trim(IntRate) & "' where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)
            End If
            cSql = "insert into Tmp_AppInterest (AppID,SeqNo,NoMonth,RateType,BaseIntRate,Spread,IntRate,PeriodAmt,Minno,MaxNo,PayType) values ('" & Trim(lblAppID.Text) & "','" & Trim(cSeq) & "','" _
                        & Trim(nMonth) & "','" & Trim(rType) & "','" & Trim(bIntRate) & "','" & Trim(sP) & "','" & Trim(IntRate) & "','" & Trim(IntAmt) & "','" _
                        & Trim(pMin) & "','" & Trim(pMax) & "','" & Trim(PayType) & "')"
            GetExecuteNonQueryTran(cSql)

        Next i

    End Sub

    Private Sub SaveAppInterestExtend()

        Dim IntRate As String = ""
        Dim nMonth As String = ""
        Dim rType As String = ""
        Dim bIntRate As String = ""
        Dim IntAmt As String = ""
        Dim pMinNo As Integer = 1
        Dim IntMax As Integer = 0
        Dim sP As String = ""
        Dim PayType As String = ""
        Dim pMin As String = ""
        Dim pMax As String = ""
        Dim cSeq As Integer = 1
        Dim rowcount As Integer = 0
        rowcount = dgvIntRate.RowCount

        If ChkNumber(xEventINT) < rowcount Then
            For i = ChkNumber(xEventINT) To dgvIntRate.RowCount - 1

                If i >= 1 Then
                    cSeq = i + 1
                End If
                If IsDBNull(dgvIntRate.Rows(i).Cells(0).Value) = True Then
                    nMonth = ""
                Else
                    nMonth = dgvIntRate.Rows(i).Cells(0).Value
                End If

                If IsDBNull(dgvIntRate.Rows(i).Cells(1).Value) = True Then
                    pMin = ""
                Else
                    pMin = dgvIntRate.Rows(i).Cells(1).Value
                End If

                If IsDBNull(dgvIntRate.Rows(i).Cells(2).Value) = True Then
                    pMax = ""
                Else
                    pMax = dgvIntRate.Rows(i).Cells(2).Value
                End If

                If IsDBNull(dgvIntRate.Rows(i).Cells(3).Value) = True Then
                    PayType = ""
                Else
                    PayType = dgvIntRate.Rows(i).Cells(3).Value
                End If

                If IsDBNull(dgvIntRate.Rows(i).Cells(5).Value) = True Then
                    rType = ""
                Else
                    rType = dgvIntRate.Rows(i).Cells(5).Value
                End If

                If IsDBNull(dgvIntRate.Rows(i).Cells(6).Value) = True Then
                    bIntRate = ""
                Else
                    bIntRate = dgvIntRate.Rows(i).Cells(6).Value
                End If

                If IsDBNull(dgvIntRate.Rows(i).Cells(7).Value) = True Then
                    sP = ""
                Else
                    sP = ChkNumber(dgvIntRate.Rows(i).Cells(7).Value)
                End If

                If IsDBNull(dgvIntRate.Rows(i).Cells(8).Value) = True Then
                    IntRate = ""
                Else
                    IntRate = dgvIntRate.Rows(i).Cells(8).Value
                End If

                If IsDBNull(dgvIntRate.Rows(i).Cells(9).Value) = True Then
                    IntAmt = ""
                Else
                    IntAmt = ChkNumber(dgvIntRate.Rows(i).Cells(9).Value)
                End If
                If i = 0 Then
                    cSql = "update pAppContract set InterestType='" & Trim(rType) & "',IntBaseRate='" & Trim(bIntRate) & "'," _
                    & "IntSpread='" & Trim(sP) & "',CurIntRate='" & Trim(IntRate) & "' where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)
                End If
                cSql = "Delete Tmp_AppInterest where AppID ='" & lblAppID.Text & "' and SeqNo >= '" & cSeq & "' "
                GetExecuteNonQueryTran(cSql)

                cSql = "insert into Tmp_AppInterest (AppID,SeqNo,NoMonth,RateType,BaseIntRate,Spread,IntRate,PeriodAmt,Minno,MaxNo,PayType) values ('" & Trim(lblAppID.Text) & "','" & Trim(cSeq) & "','" _
                            & Trim(nMonth) & "','" & Trim(rType) & "','" & Trim(bIntRate) & "','" & Trim(sP) & "','" & Trim(IntRate) & "','" & Trim(IntAmt) & "','" _
                            & Trim(pMin) & "','" & Trim(pMax) & "','" & Trim(PayType) & "')"
                GetExecuteNonQueryTran(cSql)

            Next i
        End If

    End Sub

    Private Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        PanelChkList.Visible = True
        PanelChkList.BringToFront()
        PanelChkList.Location = New Point(772, 63)
    End Sub

    Private Sub BtnApprove_Click(sender As Object, e As EventArgs) Handles BtnApprove.Click

        If MaskAppMeet.Checked = False Then
            MsgBox("Please Select the Meeting Date", MsgBoxStyle.Information)
            MaskAppMeet.Focus()
            Exit Sub
        End If

        Dim zMaxSeq As String = ""
        cSql = " select Max(SeqNo) as MaxSeq from pAppApprove where AppID ='" & lblAppID.Text & "' and AppvResult <> 'R' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then zMaxSeq = IIf(IsDBNull(dt2.Rows(0).Item("MaxSeq")), "", dt2.Rows(0).Item("MaxSeq"))
        dt2.Dispose()

        Dim xAppvDate As Date
        If zMaxSeq <> "" Then
            cSql = " select * from pAppApprove where AppID ='" & lblAppID.Text & "' and SeqNo ='" & zMaxSeq & "' "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then xAppvDate = dt2.Rows(0).Item("Appvdate")
            dt2.Dispose()

            Dim sDateCount As Integer = 0

            sDateCount = DateDiff(DateInterval.Day, MaskAppMeet.Value, xAppvDate)

            If sDateCount > 0 Then
                MsgBox("Please Do Not Insert Approve Date Less Than Last Approve Date ", MsgBoxStyle.Information)
                MaskAppMeet.Focus()
                Exit Sub
            End If
        End If

        If MsgBox("Confirm to Approve?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Me.Cursor = Cursors.WaitCursor

        Dim asType As String = ""
        Dim cUpdate As String = ""
        Dim timemeet As String = ""
        Dim timeCusCon As String = ""
        Dim timeSign As String = ""
        Dim timeDraw As String = ""

        Dim cRec As String = ""
        Dim cCredit As String = ""
        Dim rbApp As String = ""
        Dim rbRej As String = ""
        Dim cUpApp As String = ""
        Dim cSeq As String = ""
        Dim cConfirm As String = ""
        Dim cResult As String = ""
        Dim cAppStats As String = ""

        Dim cHisApp As String = ""
        Dim cHisCon As String = ""
        Dim beginT As Boolean = False
        cConfirm = "C"

        If rbApprove.Checked = True Then
            rbApp = "A"
        ElseIf rbReject.Checked = True Then
            rbApp = "R"
        End If

        If rbApprove.Checked = True Then
            cResult = "A"
            cAppStats = "A"
        ElseIf rbReject.Checked = True Then
            cResult = "R"
            If rbReview.Checked = True Then
                rbRej = "N"
                cAppStats = "N"
            ElseIf rbCancel.Checked = True Then
                rbRej = "T"
                cAppStats = "T"
            End If
        End If

        If FindId = "PRINT" Then
            cConfirm = "C"
        End If

        cSeq = 1
        cRec = "N"

        If CmbCollReq.SelectedValue = "01" Then   '  จำนอง
            asType = "M."
        ElseIf CmbCollReq.SelectedValue = "02" Then  ' ขายฝาก 
            asType = "RP."
        Else                                      '  เช่าซื้อ
            asType = "HP."
        End If

        cUpdate = GetSaveDate()

        If MaskAppMeet.Checked = True Then
            timemeet = MaskAppMeet.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskStart.Checked = True Then
            timeCusCon = MaskStart.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskSign.Checked = True Then
            timeSign = MaskSign.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskDraw.Checked = True Then
            timeDraw = MaskDraw.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim zExpdate As String = ""
        Dim zFirstPayDate As String = ""

        If MskFirstPayDate.MaskCompleted = True Then
            zExpdate = Date2YMDeng(mskShowExpDate.Text, "")
            If Mid(zExpdate, 1, 4) >= 2500 Then
                zExpdate = Mid(zExpdate, 1, 4) - 543 & Mid(zExpdate, 5, 4)
            ElseIf Mid(zExpdate, 1, 4) < 1700 Then
                zExpdate = Mid(zExpdate, 1, 4) + 543 & Mid(zExpdate, 5, 4)
            Else
                zExpdate = Mid(zExpdate, 1, 4) & Mid(zExpdate, 5, 4)
            End If
        End If

        If MskFirstPayDate.MaskCompleted = True Then
            zFirstPayDate = Date2YMDeng(MskFirstPayDate.Text, "")
            If Mid(zFirstPayDate, 1, 4) >= 2500 Then
                zExpdate = Mid(zFirstPayDate, 1, 4) - 543 & Mid(zFirstPayDate, 5, 4)
            ElseIf Mid(zFirstPayDate, 1, 4) < 1700 Then
                zExpdate = Mid(zFirstPayDate, 1, 4) + 543 & Mid(zFirstPayDate, 5, 4)
            Else
                zExpdate = Mid(zFirstPayDate, 1, 4) & Mid(zFirstPayDate, 5, 4)
            End If
        End If

        cUpApp = timemeet

        Dim xNextReviewDate As String = ""

        xNextReviewDate = DateAdd(DateInterval.Year, 1, MaskAppMeet.Value).ToString("yyyy/MM/dd", engDateFormat)

        Dim cStats As String = ""

        cStats = "G"

        Dim cConClose As String = "E"
        Dim timeApp As String = ""

        If MaskAppDate.Checked = True Then
            timeApp = MaskAppDate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        Dim YYConID As String = Mid(timeApp, 1, 4)


        Try
            BeginTran()

            If FindId = "APPROVEapp" Then

                cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then

                    Dim cLastDate As String = ""
                    Dim newSeqNo As Integer = 1
                    cSql = " select top 1 SeqNo from pAppApprove where AppID ='" & lblAppID.Text & "' order by SeqNo desc"
                    dt1 = GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        newSeqNo = dt1.Rows(0).Item("SeqNo") + 1

                    End If
                    cSql = "insert into pAppApprove (AppID,SeqNo,RecType,EventDate,MeetingDate,MeetingTime,MeetingAgenda,AppvCRFlag," _
                                      & "AppvResult,AppvBy,AppvDate,AppvReason,AppvReamark,RejectType) values ('" _
                                      & Trim(lblAppID.Text) & "','" & Trim(newSeqNo) & "','" & Trim(cRec) & "','" & Trim(cUpdate) & "'," _
                                      & IIf(timemeet = "", "null", "'" & timemeet & "'") & ",'" & Trim(txtMeetTime.Text) & "','" _
                                      & Trim(txtMeetAg.Text) & "','" & Trim(cCredit) & "','" & Trim(cResult) & "','" & Trim(cmbAppvBy.Text) & "'," _
                                      & IIf(timemeet = "", "null", "'" & timemeet & "'") & ",'" & Trim(txtResID.Text) & "','" & Trim(txtAppInfoRem.Text) & "','" & Trim(rbRej) & "')"
                    GetExecuteNonQueryTran(cSql)

                    'update appstatus appvuser appvdate

                    If txtSubEvent.Text = "ISSUE" Then
                        cSql = "update pAppContract set Appstatus='" & Trim(cAppStats) & "',ConStatus='N',AppvDate='" & Trim(timemeet) & "'," _
                                & "conid='" & Trim(lblConNo.Text) & "' where AppID='" & Trim(lblAppID.Text) & "' "
                        GetExecuteNonQueryTran(cSql)
                    Else
                        cSql = "update pAppContract set Appstatus='" & Trim(cAppStats) & "',AppvDate='" & Trim(timemeet) & "'," _
                                 & "conid='" & Trim(lblConNo.Text) & "' where AppID='" & Trim(lblAppID.Text) & "' "
                        GetExecuteNonQueryTran(cSql)
                    End If

                End If

                If txtSubEvent.Text = "ISSUE" Or txtSubEvent.Text = "ISSUE-R" Then
                    If CmbDrawType.SelectedIndex = 0 Then

                        Dim cSec As Integer = 0

                        cSql = "select MAX(SeqNo) as SeqNo from pAppDrawdown where AppID='" & Trim(lblAppID.Text) & "' "
                        dt1 = modCommon.GetExecuteDataTable1(cSql)
                        If dt1.Rows.Count > 0 Then
                            cSec = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
                            cSec = cSec + 1
                        Else
                            cSec = 1
                        End If

                        If cSec = 1 And txtSubEvent.Text <> "TOPUP CREDIT AMOUNT" Then
                            Dim cEDate As String = ""
                            cEDate = GetSaveDate()

                            cSql = "select * from pAppDrawdown where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & cSec & " ' "
                            dt1 = GetExecuteDataTable1(cSql)
                            If dt1.Rows.Count = 0 Then
                                If txtSubEvent.Text = "TOPUP CREDIT AMOUNT" Then
                                    cSql = "insert into pAppDrawdown (AppID,SeqNo,EventDate,RecStatus,DrawAmount,PreviousDraw) values ('" & Trim(lblAppID.Text) & "','" & cSec & "','" _
                                            & Trim(cEDate) & "','" & Trim(cStats) & "','" & ChkNumber(xTopup) & "','" & ChkNumber(txtPreDraw.Text) & "')"
                                    GetExecuteNonQueryTran(cSql)
                                Else
                                    cSql = "insert into pAppDrawdown (AppID,SeqNo,EventDate,RecStatus,DrawAmount,PreviousDraw) values ('" & Trim(lblAppID.Text) & "','" & cSec & "','" _
                                                & Trim(cEDate) & "','" & Trim(cStats) & "','" & ChkNumber(txtAppAmount.Text) & "','" & ChkNumber(txtPreDraw.Text) & "')"
                                    GetExecuteNonQueryTran(cSql)
                                End If
                            Else
                                If txtSubEvent.Text = "TOPUP CREDIT AMOUNT" Then
                                    cSql = "update pAppDrawdown set EventDate='" & Trim(cEDate) & "',RecStatus='" & Trim(cStats) & "'," _
                                        & "DrawAmount='" & ChkNumber(xTopup) & "',PreviousDraw='" & ChkNumber(txtPreDraw.Text) & "' where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & cSec & "' "
                                    GetExecuteNonQueryTran(cSql)
                                Else
                                    cSql = "update pAppDrawdown set EventDate='" & Trim(cEDate) & "',RecStatus='" & Trim(cStats) & "'," _
                                            & "DrawAmount='" & ChkNumber(txtAppAmount.Text) & "',PreviousDraw='" & ChkNumber(txtPreDraw.Text) & "' where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & cSec & "'"
                                    GetExecuteNonQueryTran(cSql)
                                End If
                            End If
                        End If
                    End If
                End If
                ''fix reject = not gen 240521.
                'If Trim(lblConNo.Text) = "" And rbApprove.Checked = True Then lblConNo.Text = GenContractNo("LOAN", asType, YYConID)

                cSql = "Update pAppContract set Conid='" & Trim(lblConNo.Text) & "'  where AppID ='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)

            ElseIf FindId = "PRINT" Then

                cSql = "update pAppContract set ConConfirmDate=" & IIf(timeCusCon = "", "null", "'" & timeCusCon & "'") & ",ConSignDate=" & IIf(timeSign = "", "null", "'" & timeSign & "'") & "'," _
                         & "ConUpdUser='" & Trim(cUserID) & "',ConUpdDate='" & Trim(cUpdate) & "',AppStatus='" & Trim(cConfirm) & " '" _
                         & " where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)

            End If

            cSql = "select * from pAppContract_Log where AppID='" & Trim(lblAppID.Text) & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count = 0 Then
                cSql = "insert into pAppContract_Log (AppID,CurrentReview,NextReview) values ('" & Trim(lblAppID.Text) & "','" _
                         & timemeet & "','" & xNextReviewDate & "')"
                GetExecuteNonQueryTran(cSql)
            Else
                cSql = "Update pAppContract_Log set CurrentReview ='" & timemeet & "',NextReview ='" & xNextReviewDate & "' " _
                        & " Where AppID='" & Trim(lblAppID.Text) & "'  "
                GetExecuteNonQueryTran(cSql)

            End If
            dt2.Dispose()

            beginT = True
            CommitTran()

            Dim xEventDate As String = ""
            xEventDate = Replace(GetDateNow("YMD"), "/", "")

            Dim cFiledCon As String = ""
            cFiledCon = "AppID, AppDate, ConID, AppStatus, ConStatus, SubEvent, SubStatus, AppCIFNo, AppLO, ApplyType, LoanType, LoanPurpose, LoanGroup, CollAcceptCode, CollValue, TotalDraw, 
                         LoanAmount, LoanBalance, StartDate, ExpiryDate, LoanMonth, InterestType, IntBaseRate, IntSpread, CurIntRate, IntStartDate, FirstPayDate, PayIntPeriod, DayofPayment, DrawDownType, AppvUser, AppvDate, TermSheetNo, 
                         TermSheetDate, TermSheetUpdUser, TermSheetUpdDate, TermSheetCreUser, TermSheetCreDate, ConSignDate, ReferConID, ReferConIDAmt, AppRemark, IntMulti, LastPayDate, LastIntDate, InterestPenalty, IntPayFlag, 
                         PaymentType, JudgeDate, JudgeRemark, CloseReason, CloseDate, CloseRem, CloseUpdUser, CloseUpdDate, FinishDate, AdvFlag, TermSheetHead, IntOption, OverPaidAmt, EIRRate, ApplicationFlag, CreditBureauFlag, CAFlag, 
                         CollateralFlag, OtherFlag, SubContractFlag, SubContractNo, LegalLetter,EffectiveDate,PeriodAmount,TopUpAmount,InterestPending,State,AccountBalance,ExtendSeq,ExtendDate,CollPledgeAmount,
                            RecalDate"

            cSql = "Delete pAppContractHistory where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='0' 
                    and EventName='ISSUE' and EventDate ='" & Trim(xEventDate) & "' "
            GetExecuteNonQuery(cSql)

            cSql = "Insert into pAppContractHistory (EventDate, SeqNo, EventName, " & cFiledCon & ") "
            cSql += " Select '" & xEventDate & "','0','ISSUE' ," & cFiledCon & " 
                           from  pAppContract Where  AppID='" & Trim(lblAppID.Text) & "' "
            GetExecuteNonQuery(cSql)

            'backup pappinterest ไปอีกตัว เทเบิ้ลคล้ายๆ pappcontracthistory สร้างเทเบิ้ล pappInterestHistory คอนเซ็ปเดียวกับ pAppcontracthistory คีย์คล้ายๆกันกับด้านบน อตตนี้ทำทุกกรณีไปก่อน**
            Dim cFiledInt As String = ""
            cFiledInt = "AppID, SeqNo, MinNo, MaxNo, NoMonth, RateType, BaseIntRate, Spread, IntRate, PeriodAmt, PayType, FromDate, ToDate, FromDay, ToDay"

            cSql = "Delete pAppInterestRateHistory where AppID='" & Trim(lblAppID.Text) & "' 
                    and SeqHistoryNo='0' and EventName='ISSUE' and EventDate ='" & Trim(xEventDate) & "' "
            GetExecuteNonQuery(cSql)

            cSql = "Insert into pAppInterestRateHistory (EventDate, SeqHistoryNo, EventName, " & cFiledInt & ") "
            cSql += " Select '" & xEventDate & "','0','ISSUE' ," & cFiledInt & " 
                           from  pAppInterestRate Where  AppID='" & Trim(lblAppID.Text) & "' "
            GetExecuteNonQuery(cSql)

            Dim cRecalDate As String = ""
            Dim cStartDate8 As String = ""
            Dim cExpiryDate As String = ""
            Dim cExtendPeriod As Integer = 0
            Dim cNewExpriry As String = ""
            Dim cNewExpriry8 As String = ""
            Dim cNewConstatus As String = ""
            Dim cPaidFlag As String = ""
            Dim xFirstPaydate As String = ""

            If MskFirstPayDate.MaskCompleted = True Then
                xFirstPaydate = Date2YMDeng(MskFirstPayDate.Text, "")
            End If

            If rbPaidYes.Checked = True Then
                cPaidFlag = "PAID"
            ElseIf rbPaidNo.Checked = True Then
                cPaidFlag = "UNPAID"
            End If

            If txtSubEvent.Text = "EXTEND" Then
                cNewConstatus = "X"
            End If

            Dim timeNewExp As String = ""
            If MaskNewExpDate.Checked = True Then
                timeNewExp = MaskNewExpDate.Value.ToString("yyyy/MM/dd", engDateFormat)
                If Val(Mid(timeNewExp, 1, 4)) > 2500 Then
                    timeNewExp = Val(Mid(timeNewExp, 1, 4)) - 543 & Mid(timeNewExp, 5, 6)
                End If
            End If

            Dim timeFinish As String = ""
            If MaskFinishInt.Checked = True Then
                timeFinish = MaskFinishInt.Value.ToString("yyyy/MM/dd", engDateFormat)
            End If
            If MaskStart.Checked = True Then
                cStartDate8 = MaskStart.Value.ToString("yyyyMMdd", engDateFormat)
            End If

            If rbApprove.Checked = True Then

                Dim CardSeq As Integer = 0
                Dim CDesc As String = ""

                cSql = "select max(SeqNo) as Seq from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "'"
                dt2 = GetExecuteDataTable1(cSql)

                If dt2.Rows.Count > 0 Then CardSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))

                Dim xDesc As String = ""
                Dim eEventDate As String = ""
                eEventDate = Replace(timemeet, "/", "")

                CardSeq = CardSeq + 1
                CDesc = "Approve Contract AppID No. " & Trim(lblAppID.Text)
                cSql = "insert into pAppCardEvent (AppID ,ConID, SeqNo, EventDate, EventName,UserDate,UserBy) values ('" _
                        & Trim(lblAppID.Text) & "','" & Trim(lblConNo.Text) & "'," & CardSeq & ",'" & eEventDate & "','Approve Contract','" _
                        & Trim(cUpdate) & "','" & Trim(cUserID) & "')"
                GetExecuteNonQuery(cSql)

                If txtSubEvent.Text = "EXTEND" Then
                    ' cSql = " Update pAppIntCalulate set MonEnd ='X' Where CalDate >='" & Trim(zExpdate) & "' and " _
                    '   & " CalDate <='" & Trim(zFirstPayDate) & "' and MonEnd ='M' "
                    cSql = " Update pAppIntCalulate set MonEnd ='X' Where CalDate > '" & Trim(zExpdate) & "' and " _
                         & " CalDate <='" & Trim(zFirstPayDate) & "' and MonEnd ='M' "
                    GetExecuteNonQuery(cSql)
                End If

                If txtSubEvent.Text = "EXTEND" Or txtSubEvent.Text = "ADJUST EXTEND" Then

                    cSql = "select MAX(SeqNo) as SeqNo from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "' and EventName ='" & txtSubEvent.Text & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        cSeq = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
                    End If

                    ' 06/08/2567 สูตรเก่าไม่ใช้แล้ว ใช้แค่ newexpdate ไปเลย
                    'cSql = "select * from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "' and SeqNo ='" & cSeq & "' "
                    'dt1 = modCommon.GetExecuteDataTable1(cSql)
                    'If dt1.Rows.Count > 0 Then
                    '    cExpiryDate = ChkNull(dt1.Rows(0).Item("Expirydate"))
                    '    cExtendPeriod = ChkNumber(dt1.Rows(0).Item("Extendperiod"))
                    'End If
                    'Dim cExpiryDate2 As Date
                    'Dim newExpDate As Date
                    'Dim TmpNewExp As Date
                    'Dim oldExpDate As String = ""
                    'cExpiryDate2 = GetYear(Mid(cExpiryDate, 1, 4)) & "-" & Mid(cExpiryDate, 5, 2) & "-" & Mid(cExpiryDate, 7, 2)
                    ''07/09/2021 ไม่เพิ่มวัน ex เช่นอันเก่า หมดอายุ 11/12/62 ปีต่อมาก็ต้อง 11/12/63 วันที่ต้องไม่เปลี่ยน recaldate = expirydate เก่า+1วัน
                    'newExpDate = DateAdd(DateInterval.Day, 1, cExpiryDate2)  'DateAdd(DateInterval.Day, 1, cExpiryDate2)
                    'cRecalDate = newExpDate.ToString("yyyyMMdd", engDateFormat) 'ChkNumber(cExpiryDate) + 1
                    ''cNewExpriry = cExpiryDate2.ToString("yyyy/MM/dd", engDateFormat)
                    'TmpNewExp = DateAdd(DateInterval.Month, cExtendPeriod, cExpiryDate2)
                    'TmpNewExp = ChkHoliday(TmpNewExp)
                    'cNewExpriry = TmpNewExp.ToString("yyyy/MM/dd", engDateFormat)

                    'oldExpDate = GetYear(Mid(cExpiryDate, 1, 4)) & "/" & Mid(cExpiryDate, 5, 2) & "/" & Mid(cExpiryDate, 7, 2)
                    'If Val(Mid(oldExpDate, 1, 4)) > 2500 Then
                    '    oldExpDate = Val(Mid(oldExpDate, 1, 4)) - 543 & Mid(oldExpDate, 5, 6)
                    'End If
                    'If txtSubEvent.Text = "ADJUST EXTEND" Then
                    '    ' cNewExpriry = timeNewExp
                    '    'timeFinish = timeNewExp
                    'End If

                    Dim timeNewExpforcal As String = timeNewExp
                    timeNewExpforcal = GetYear(Mid(timeNewExpforcal, 1, 4)) & "/" & Mid(timeNewExpforcal, 6, 2) & "/" & Mid(timeNewExpforcal, 9, 2)

                    Dim oldExpDate As String = ""
                    Dim stNewDate As String = ""
                    oldExpDate = timeNewExp
                    ' 19/06/2568 ถ้าเป็นจำนองเลื่อนทุกกรณี
                    If CmbCollReq.SelectedValue = "01" Or CmbCollReq.SelectedValue = "04" Then
                        cNewExpriry = ChkHoliday(timeNewExpforcal)
                    Else
                        cNewExpriry = timeNewExpforcal
                    End If
                    stNewDate = CDate(cNewExpriry).ToString("dd/MM/yyyy", engDateFormat)
                    If Val(Mid(stNewDate, 7, 4)) > 2500 Then
                        cNewExpriry = Mid(stNewDate, 7, 4) - 543 & "/" & Mid(stNewDate, 4, 2) & "/" & Mid(stNewDate, 1, 2)
                    Else
                        cNewExpriry = Mid(stNewDate, 7, 4) & "/" & Mid(stNewDate, 4, 2) & "/" & Mid(stNewDate, 1, 2)
                    End If
                    '' maybe update only case 02 and 03
                    Dim plusExtend As String = ""
                    'cNewExpriry < เช็ควันหยุดด้วย 23/09/2565

                    plusExtend = ChkNumber(txtExtendSeq.Text) + 1
                    '' 24/06/2024 เลื่อนแค่ termsheetcredate ตามวันทำการ +ไปข้างหน้า expiry เป็นวันเดิม
                    cSql = "Update pAppContract set Expirydate ='" & oldExpDate & "',TermSheetCreDate='" & cNewExpriry & "'," _
                             & "ExtendSeq='" & Trim(plusExtend) & "' Where AppID='" & Trim(lblAppID.Text) & "'  "   'TermSheetCreDate='" & timeFinish & "'
                    GetExecuteNonQuery(cSql)

                    If txtSubEvent.Text = "EXTEND" Then
                        cSql = "select RecalDate from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
                        dt1 = modCommon.GetExecuteDataTable1(cSql)
                        If dt1.Rows.Count > 0 Then xDesc = IIf(IsDBNull(dt1.Rows(0).Item("RecalDate")), "", dt1.Rows(0).Item("RecalDate"))
                        If xDesc <> "" And xDesc <> cRecalDate Then cRecalDate = xDesc
                        ' Gen Daily Interest Table
                        GenDailyAccrueRecal(lblConNo.Text, cRecalDate, 0, "EXTEND", Val(txtExtendSeq.Text))
                    End If
                End If

                If txtSubEvent.Text = "ADJUST PAYMENT & INTEREST" Or txtSubEvent.Text = "ADJUST EXTEND" Then

                    cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        cRecalDate = ChkNull(dt1.Rows(0).Item("RecalDate"))
                    End If

                    If txtSubEvent.Text = "ADJUST EXTEND" Then
                        GenDailyAccruePayment(lblConNo.Text, cRecalDate, 0, "ADJUSTINT", 0)
                    ElseIf txtSubEvent.Text = "ADJUST PAYMENT & INTEREST" Then
                        GenDailyAccruePayment(lblConNo.Text, cRecalDate, 0, "ADJUSTINTPAY", 0)
                    End If
                End If

                cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    If IsDBNull(dt2.Rows(0).Item("Expirydate")) = False Then

                        If txtSubEvent.Text <> "ISSUE" And txtSubEvent.Text <> "EXTEND" And
                            txtSubEvent.Text = "ISSUE-R" And txtSubEvent.Text <> "ADJUST EXTEND" Then
                            Dim cTodate As String = ""
                            Dim cMaxSeq As String = ""
                            Dim cPeriod As Integer
                            Dim cNewExpDate As Date
                            Dim cOldExpDate As Date

                            cSql = "select MAX(SeqNo) as SeqNo from pAppInterestRate where AppID='" & Trim(lblAppID.Text) & "'"
                            dt1 = modCommon.GetExecuteDataTable1(cSql)
                            If dt1.Rows.Count > 0 Then
                                cMaxSeq = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
                            End If
                            cSql = "select *from pAppInterestRate where AppID='" & Trim(lblAppID.Text) & "' and SeqNo ='" & cMaxSeq & "'"
                            dt1 = modCommon.GetExecuteDataTable1(cSql)
                            If dt1.Rows.Count > 0 Then
                                cTodate = IIf(IsDBNull(dt1.Rows(0).Item("Todate")), "", dt1.Rows(0).Item("Todate"))
                            End If

                            cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
                            dt1 = modCommon.GetExecuteDataTable1(cSql)
                            If dt1.Rows.Count > 0 Then
                                cOldExpDate = (dt1.Rows(0).Item("Expirydate"))
                                cPeriod = ChkNumber(dt1.Rows(0).Item("LoanMonth"))
                            End If
                            Dim cNewToDate As String = ""
                            Dim xNewEXPDate As String = ""
                            cNewExpDate = DateAdd(DateInterval.Month, cPeriod, cOldExpDate).ToString("yyyy/MM/dd")
                            xNewEXPDate = cNewExpDate.ToString("yyyy/MM/dd", engDateFormat)
                            cNewToDate = cNewExpDate.ToString("yyyyMMdd", engDateFormat)
                            '' 24/06/2024 เลื่อนแค่ termsheetcredate ตามวันทำการ +ไปข้างหน้า expiry เป็นวันเดิม
                            cSql = "Update pAppContract set Expirydate ='" & xNewEXPDate & "',TermSheetCreDate='" & xNewEXPDate & "' " _
                                     & " Where AppID='" & Trim(lblAppID.Text) & "'  "
                            GetExecuteNonQuery(cSql)
                            cSql = "Update pAppInterestRate set ToDate ='" & cNewToDate & "' " _
                                    & " Where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & cMaxSeq & "'  "
                            GetExecuteNonQuery(cSql)

                        End If

                    End If
                End If
                dt2.Dispose()

                ' ''' check ว่ามาจากเงื่อนไข Constatus = V ไหม(complete แล้วแต่ยังไม่ drawdown) 
                If xOldContract = "V" Then
                    cSql = "update pAppContract set Appstatus='A' where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQuery(cSql)
                ElseIf xOldContract = "W" And txtSubEvent.Text <> "EXTEND" Then
                    '' 23/08/25647 เคสที่มาจากการ menagement ให้เป็น Constatus='A' หมดเลย
                    ' 16/06/2568 Update AppStatus เคส EDIT CONTRACT ถ้าเลือกเป็นหลายงวด = "M" ถ้่าเลือกงวดเดียว = "D"
                    cAppStats = "D"
                    If txtSubEvent.Text = "EDIT" Then
                        If CmbDrawType.SelectedIndex = 1 Then
                            cAppStats = "M"
                        End If
                    End If
                    cSql = "update pAppContract set Appstatus='" & Trim(cAppStats) & "',ConStatus='A'  where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQuery(cSql)
                ElseIf xOldContract = "W" And txtSubEvent.Text = "EXTEND" Then
                    cSql = "update pAppContract set ConStatus='X' where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQuery(cSql)
                End If

                '5/10/2565 extend + adjust ext ไม่ต้องทำ print contract แล้วหลัง appv ให้เป็นสัญญาที่ drawdown เสร็จแล้วเลย (drawเพิ่มไม่ได้)
                If txtSubEvent.Text = "EXTEND" Or txtSubEvent.Text = "ADJUST EXTEND" Or txtSubEvent.Text = "ADJUST PAYMENT & INTEREST" Then
                    cSql = "update pAppContract set Appstatus='D',ConStatus='A' where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQuery(cSql)
                End If

            End If

            cSql = "Update pAppInterestRate set ProgessFlag ='A'   Where AppID='" & Trim(lblAppID.Text) & "'  "
            GetExecuteNonQuery(cSql)

            'CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)

            '=================================
            Me.Cursor = Cursors.Default
            ShowAppHis()
            BtnApprove.Enabled = False
        Catch ex As Exception
            If beginT = False Then
                RollbackTran()
            End If
            Me.Cursor = Cursors.Default
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub dgvListColl_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvListColl.CellDoubleClick
        Dim dtc As New DataTable
        If dgvListColl.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If

        With dgvListColl.CurrentRow
            txtCollNo.Text = .Cells(0).Value.ToString
            txtAsPrice.Text = .Cells(1).Value.ToString
            txtAsBalance.Text = .Cells(4).Value.ToString
            txtCollTypeID.Text = .Cells(5).Value.ToString
            txtCollType.Text = .Cells(7).Value.ToString
            lblRefNo.Text = ChkNull(.Cells(8).Value.ToString)
            txtCombineAmt.Text = ChkNull(.Cells(14).Value.ToString)
            xCollRequest = ChkNull(.Cells(15).Value.ToString)
        End With

        ClearCollMain()
        ClearCland()
        ClearCondo()
        ClearOther()
        ClearSubOther()
        ClearPledgeOther()

        ''colltype 1001 = Land 1003 = condo else = other 
        If dgvListColl.CurrentRow.Cells(5).Value.ToString = "L" Then

            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)

                If IsDBNull(dtc.Rows(0).Item("CollType")) Then
                    CmbCollType.SelectedIndex = -1
                Else
                    CmbCollType.SelectedValue = (dtc.Rows(0).Item("CollType"))
                End If
                If IsDBNull(dtc.Rows(0).Item("CollRightDoc")) Then
                    CmbCollPaper.SelectedIndex = -1
                Else
                    CmbCollPaper.SelectedValue = (dtc.Rows(0).Item("CollRightDoc"))
                End If

                txtCollValue.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("CollValue").ToString))
            End If

            cSql = "select * from pCollatLand where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)
                txtLdeedNo.Text = ChkNull(dtc.Rows(0).Item("DeedNo").ToString)
                txtRawang.Text = ChkNull(dtc.Rows(0).Item("Rawang").ToString)
                txtLandNo.Text = ChkNull(dtc.Rows(0).Item("LandNo").ToString)
                txtSurvey.Text = ChkNull(dtc.Rows(0).Item("SurveyPage").ToString)
                txtBook.Text = ChkNull(dtc.Rows(0).Item("BookNo").ToString)
                txtPage.Text = ChkNull(dtc.Rows(0).Item("PageNo").ToString)
                txtMoo.Text = ChkNull(dtc.Rows(0).Item("Moo").ToString)
                txtRoad.Text = ChkNull(dtc.Rows(0).Item("Road").ToString)

                txtProv1.Text = ChkNull(dtc.Rows(0).Item("Province").ToString)
                If IsDBNull(dtc.Rows(0).Item("ProvinceName")) Then
                    txtProvName1.Text = ""
                Else
                    txtProvName1.Text = (dtc.Rows(0).Item("ProvinceName"))
                End If

                txtAum1.Text = ChkNull(dtc.Rows(0).Item("Aumphur").ToString)
                If IsDBNull(dtc.Rows(0).Item("AumphurName")) Then
                    txtAumName1.Text = ""
                Else
                    txtAumName1.Text = (dtc.Rows(0).Item("AumphurName"))
                End If

                txtTum1.Text = ChkNull(dtc.Rows(0).Item("Tambol").ToString)
                If IsDBNull(dtc.Rows(0).Item("TambolName")) Then
                    txtTumName1.Text = ""
                Else
                    txtTumName1.Text = (dtc.Rows(0).Item("TambolName"))
                End If

                txtArea.Text = ChkNull(dtc.Rows(0).Item("Rai").ToString)
                txtNgan.Text = ChkNull(dtc.Rows(0).Item("Ngan").ToString)
                txtWa.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("Wah").ToString))
                txtTotal.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("TotalWah").ToString))
                txtLandHoldID.Text = ChkNull(dtc.Rows(0).Item("HolderCIF").ToString)
                If txtLandHoldID.Text <> "" Then
                    txtLandHoldName.Text = GetHolderName(txtLandHoldID.Text)
                    If txtLandHoldName.Text = "" Then
                        txtLandHoldName.Text = GetCIFName(txtLandHoldID.Text)
                    End If
                End If
                txtLandHoldDet.Text = ChkNull(dtc.Rows(0).Item("HolderDet").ToString)
                txtBuildInfo.Text = ChkNull(dtc.Rows(0).Item("BuildingDet").ToString)

            End If
            TabInput.SelectedIndex = 0

        ElseIf dgvListColl.CurrentRow.Cells(5).Value.ToString = "C" Then
            ''ShowCondo
            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)

                If IsDBNull(dtc.Rows(0).Item("CollType")) Then
                    CmbCollType.SelectedIndex = -1
                Else
                    CmbCollType.SelectedValue = (dtc.Rows(0).Item("CollType"))
                End If
                If IsDBNull(dtc.Rows(0).Item("CollRightDoc")) Then
                    CmbCollPaper.SelectedIndex = -1
                Else
                    CmbCollPaper.SelectedValue = (dtc.Rows(0).Item("CollRightDoc"))
                End If

                txtCollValue.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("CollValue").ToString))
            End If

            cSql = "select * from pCollatCondo Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)
                txtCdeedNo.Text = ChkNull(dtc.Rows(0).Item("DeedNo").ToString)
                txtCroad.Text = ChkNull(dtc.Rows(0).Item("Road").ToString)

                txtProv2.Text = ChkNull(dtc.Rows(0).Item("Province").ToString)
                If IsDBNull(dtc.Rows(0).Item("ProvinceName")) Then
                    txtProvName2.Text = ""
                Else
                    txtProvName2.Text = (dtc.Rows(0).Item("ProvinceName"))
                End If

                txtAum2.Text = ChkNull(dtc.Rows(0).Item("Aumphur").ToString)
                If IsDBNull(dtc.Rows(0).Item("AumphurName")) Then
                    txtAumName2.Text = ""
                Else
                    txtAumName2.Text = (dtc.Rows(0).Item("AumphurName"))
                End If

                txtTum2.Text = ChkNull(dtc.Rows(0).Item("Tambol").ToString)
                If IsDBNull(dtc.Rows(0).Item("TambolName")) Then
                    txtTumName2.Text = ""
                Else
                    txtTumName2.Text = (dtc.Rows(0).Item("TambolName"))
                End If

                txtCArea.Text = ChkNull(dtc.Rows(0).Item("Rai").ToString)
                txtCngan.Text = ChkNull(dtc.Rows(0).Item("Ngan").ToString)
                txtCwa.Text = ChkNull(dtc.Rows(0).Item("Wah").ToString)
                txtCtotal.Text = ChkNull(dtc.Rows(0).Item("TotalWah").ToString)
                txtCname.Text = ChkNull(dtc.Rows(0).Item("CondoName").ToString)
                txtCbuildNo.Text = ChkNull(dtc.Rows(0).Item("BuildNo").ToString)
                txtClegalNo.Text = ChkNull(dtc.Rows(0).Item("EntityNo").ToString)
                txtCregNo.Text = ChkNull(dtc.Rows(0).Item("RegistNo").ToString)
                txtCroomNo.Text = ChkNull(dtc.Rows(0).Item("RoomNo").ToString)
                txtCfloor.Text = ChkNull(dtc.Rows(0).Item("FloorNo").ToString)
                txtCareaMetre.Text = ChkNull(dtc.Rows(0).Item("Area").ToString)
                txtCasset.Text = ChkNull(dtc.Rows(0).Item("OtherAsset").ToString)
                txtCondoHoldID.Text = ChkNull(dtc.Rows(0).Item("HolderCIF").ToString)
                txtCondoHoldDet.Text = ChkNull(dtc.Rows(0).Item("HolderDet").ToString)
            End If
            TabInput.SelectedIndex = 1
        Else

            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)

                If IsDBNull(dtc.Rows(0).Item("CollType")) Then
                    CmbCollType.SelectedIndex = -1
                Else
                    CmbCollType.SelectedValue = (dtc.Rows(0).Item("CollType"))
                End If
                If IsDBNull(dtc.Rows(0).Item("CollRightDoc")) Then
                    CmbCollPaper.SelectedIndex = -1
                Else
                    CmbCollPaper.SelectedValue = (dtc.Rows(0).Item("CollRightDoc"))
                End If

                txtCollValue.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("CollValue").ToString))
            End If

            cSql = "select * from pCollatOther Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)
                txtCoRefNo.Text = ChkNull(dtc.Rows(0).Item("CollRefNo").ToString)
                txtCoDetail.Text = ChkNull(dtc.Rows(0).Item("CollDetail").ToString)
                txtCoValue.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("CollValue").ToString))

                If IsDBNull(dtc.Rows(0).Item("StockType")) Then
                    rbMarket.Checked = False
                    rbNonMarket.Checked = False
                ElseIf dtc.Rows(0).Item("StockType") = "M" Then
                    rbMarket.Checked = True
                ElseIf dtc.Rows(0).Item("StockType") = "N" Then
                    rbNonMarket.Checked = True
                End If

                txtCompName.Text = ChkNull(dtc.Rows(0).Item("ComPName").ToString)
                txtNoStock.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("NumberOfStock").ToString))
                txtParVal.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("ParValue").ToString))
                txtPerOfStock.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("PerOfStock").ToString))

            End If

            cSql = "select * from pCollPledge where CollReferNo='" & Trim(lblRefNo.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtRespBy.Text = ChkNull(dtc.Rows(0).Item("ResponsibleBy").ToString)
                txtPgFreeDet.Text = ChkNull(dtc.Rows(0).Item("PledgeFreeDet").ToString)

                If Not IsDBNull(dtc.Rows(0).Item("PledgeDate")) Then
                    MaskPledge.Checked = True
                    MaskPledge.Value = dtc.Rows(0).Item("PledgeDate")
                Else
                    ClsDTP(MaskPledge)
                End If

                If Not IsDBNull(dtc.Rows(0).Item("PledgeFreeDate")) Then
                    MaskFreePledge.Checked = True
                    MaskFreePledge.Value = dtc.Rows(0).Item("PledgeFreeDate")
                Else
                    ClsDTP(MaskFreePledge)
                End If
            End If
            TabInput.SelectedIndex = 2
        End If

    End Sub

    Private Function GetBankName(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mBank where BankID ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("BankName")
        End If
        dtName.Dispose()
        Return cName
    End Function

    Private Function GetCIFName(asCode As String) As String

        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "select * from View_Customer Where Cust_Code='" & Trim(asCode) & "' "
        dtName = modCommon.GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = ChkNull(dtName.Rows(0).Item("CustFullName").ToString)
        End If
        dtName.Dispose()
        Return cName
    End Function

    Private Function GetReason(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mReason where ReasonID ='" & asCode & "' and ReasonFor='Collate' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("ReasonDesc")
        End If
        dtName.Dispose()
        Return cName
    End Function

    Private Function GetPurpose(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mLoanPurpose where PurposeID ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("PurposeCode") & " : " & dtName.Rows(0).Item("PurposeName")
        End If
        dtName.Dispose()
        Return cName
    End Function

    Public Sub LoadApp(as_Code As String)
        Dim dtc As New DataTable
        lblAppID.Text = as_Code
        xOldAppID = as_Code

        GetIntRate1()
        GetIntRate2()
        GetCollType()
        GetCollPaper()
        PanelLand.Enabled = False
        PanelCondo.Enabled = False
        PanelOther.Enabled = False
        PanelSubOther.Enabled = False

        ClsDTP(MaskAppDate)
        ClsDTP(MaskLegal)
        ClsDTP(MaskAppMeet)
        ClsDTP(MaskStart)
        ClsDTP(MaskSign)
        ClsDTP(MaskFirstPay)
        ClsDTP(MaskNewExpDate)
        ClsDTP(MaskTDR)

        ClsDTP(MaskJudge)
        ClsDTP(MaskInform)
        ClsDTP(MaskNew)
        ClsDTP(MaskDraw)

        ClsDTP(MaskPledge)
        ClsDTP(MaskFreePledge)

        ClsDTP(MaskStart)
        ClsDTP(MaskExpiry)
        ClsDTP(MaskFinishInt)

        ClsDTP(MaskRegDay)
        ClsDTP(MaskExpday)
        ClsDTP(MaskBEntry)
        ClsDTP(MaskBRegDay)
        ClsDTP(MaskBExpday)

        GetLoanType()
        GetLoanOfficer()
        GetCollHire()

        Dim GReason As String = ""
        Dim cEventSeq As String = ""
        cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then

            txtSubEvent.Text = ChkNull(dtc.Rows(0).Item("SubEvent").ToString)
            txtExtendSeq.Text = ChkNull(dtc.Rows(0).Item("ExtendSeq").ToString)
            xOldContract = ChkNull(dtc.Rows(0).Item("ConStatus").ToString)

            If txtSubEvent.Text = "RESTRUCTURE" Or txtSubEvent.Text = "ISSUE-R" Then
                btnCompromise.Visible = True
            Else
                btnCompromise.Visible = False
            End If

            If txtSubEvent.Text = "ADJUST PAYMENT & INTEREST" And FindId = "OPENapp" Then

                BtnAdjust.Enabled = True
                PanelMulti.Enabled = False
            Else
                BtnAdjust.Enabled = False
                PanelMulti.Enabled = True
            End If

            If txtSubEvent.Text = "EXTEND" Then

                pnExtend.Visible = True

                cSql = "select MAX(SeqNo) as SeqNo from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "' and EventName ='" & txtSubEvent.Text & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    cEventSeq = IIf(IsDBNull(dt1.Rows(0).Item("SeqNo")), 0, dt1.Rows(0).Item("SeqNo"))
                End If
                dt1.Dispose()

                If cEventSeq <> "" Then
                    Dim cPaidFlag As String = ""
                    Dim xFirstPaydate As String = ""

                    cSql = "select * from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "' and EventName ='" & txtSubEvent.Text & "' and SeqNo ='" & cEventSeq & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        cPaidFlag = ChkNull(dt1.Rows(0).Item("EventSub"))
                        If Not IsDBNull(dt1.Rows(0).Item("FirstPayDate")) Then
                            MskFirstPayDate.Text = Mid(dt1.Rows(0).Item("FirstPayDate"), 7, 2) & Mid(dt1.Rows(0).Item("FirstPayDate"), 5, 2) & Mid(dt1.Rows(0).Item("FirstPayDate"), 1, 4) + 543
                        Else
                            MskFirstPayDate.Clear()
                        End If
                    End If
                    dt1.Dispose()

                    If cPaidFlag = "PAID" Then
                        rbPaidYes.Checked = True
                    ElseIf cPaidFlag = "UNPAID" Then
                        rbPaidNo.Checked = True
                    End If
                End If

            Else
                pnExtend.Visible = False
            End If

            If txtSubEvent.Text = "ADJUST EXTEND" Or txtSubEvent.Text = "EXTEND" Then
                BtnAdjust.Enabled = True
                PanelMulti.Enabled = False
                dgvIntRate.Enabled = True
                PanelExtend.Visible = True
                txtExtendPeriod.Visible = False
                PnAdjEx.Visible = True
                lblExPeriod.Visible = False
            End If

            If txtSubEvent.Text = "EDIT COLLATERAL" Then
                BtnAdjust.Enabled = True
                PanelMulti.Enabled = True
                PanelExtend.Visible = True
                txtExtendPeriod.Visible = False
                PnAdjEx.Visible = True
                lblExPeriod.Visible = False
                PnAppDetail.Enabled = False
                txtLoanAmount.Enabled = False
            End If

            If FindId = "OPENapp" Or FindId = "Newapp" Then
                If txtSubEvent.Text = "ISSUE" Or txtSubEvent.Text = "" Or txtSubEvent.Text = "ISSUE-R" Or txtSubEvent.Text = "RESTRUCTURE" Then
                    lblConNo.Enabled = True
                    lblcon.Visible = True
                    lblConNo.Visible = True
                End If
            End If

            Dim effDate As String = ""

            effDate = ChkNull(dtc.Rows(0).Item("EffectiveDate").ToString)
            If effDate <> "" Then
                effDate = Mid(effDate, 7, 2) & "/" & Mid(effDate, 5, 2) & "/" & Mid(effDate, 1, 4)
            End If
            txtEffectiveDate.Text = effDate

            If Not IsDBNull(dtc.Rows(0).Item("AppDate")) Then
                MaskAppDate.Checked = True
                MaskAppDate.Value = dtc.Rows(0).Item("AppDate")
            Else
                ClsDTP(MaskAppDate)
            End If

            txtStatus.Text = ChkNull(dtc.Rows(0).Item("AppStatus").ToString)
            txtCustID.Text = ChkNull(dtc.Rows(0).Item("AppCIFNo").ToString)

            If IsDBNull(dtc.Rows(0).Item("AppLO")) Then
                CmbLoanOff.SelectedIndex = -1
            Else
                CmbLoanOff.SelectedValue = (dtc.Rows(0).Item("AppLO"))
            End If

            lblConNo.Text = ChkNull(dtc.Rows(0).Item("ConID").ToString)

            'TAB app detail
            If IsDBNull(dtc.Rows(0).Item("ApplyType")) Then
                rbApp2.Checked = False
                rbAp1.Checked = False
                rbAp2.Checked = False
            ElseIf dtc.Rows(0).Item("ApplyType") = "1" Then
                rbAp1.Checked = True
                PanelApplyOpen.BringToFront()
                PanelApplyOpen.Visible = True
            ElseIf dtc.Rows(0).Item("ApplyType") = "2" Then
                rbAp2.Checked = True
                PanelApplyOpen.BringToFront()
                PanelApplyOpen.Visible = True
            ElseIf dtc.Rows(0).Item("ApplyType") = "4" Then
                rbApp2.Checked = True
                PanelApplyOpen.Visible = True
                PanelApplyOpen.BringToFront()
            End If

            If IsDBNull(dtc.Rows(0).Item("LoanType")) Then
                CmbLoanType.SelectedIndex = -1
            Else
                CmbLoanType.SelectedValue = (dtc.Rows(0).Item("LoanType"))
            End If

            txtPurposeID.Text = (dtc.Rows(0).Item("LoanPurpose"))

            If txtPurposeID.Text <> "" Then
                txtPurpose.Text = GetPurpose(txtPurposeID.Text)
            Else
                txtPurpose.Text = ""
            End If

            If IsDBNull(dtc.Rows(0).Item("CollAcceptCode")) Then
                CmbCollReq.SelectedIndex = -1
            Else
                CmbCollReq.SelectedValue = (dtc.Rows(0).Item("CollAcceptCode"))
            End If

            txtAppPrice.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("CollValue").ToString))
            txtAppAmount.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("LoanAmount").ToString))
            '22042021 fix
            txtLoanAmount.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("LoanAmount").ToString))
            'txtAppAmount.Text = ChkNull(dtc.Rows(0).Item("LoanBalance").ToString)
            txtPeriod.Text = ChkNull(dtc.Rows(0).Item("LoanMonth").ToString)

            txtReferID.Text = ChkNull(dtc.Rows(0).Item("ReferConID").ToString)
            txtReferAmt.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("ReferConIDAmt").ToString), 2)

            If Not IsDBNull(dtc.Rows(0).Item("JudgeDate")) Then
                MaskJudge.Checked = True
                MaskJudge.Value = dtc.Rows(0).Item("JudgeDate")
            Else
                ClsDTP(MaskJudge)
            End If

            txtJudgeRem.Text = ChkNull(dtc.Rows(0).Item("JudgeRemark").ToString)

            If IsDBNull(dtc.Rows(0).Item("PaymentType")) Then
                CmbPayType.SelectedIndex = -1
            Else
                CmbPayType.SelectedIndex = (dtc.Rows(0).Item("PaymentType"))
            End If

            ShowIntRate()

            If IsDBNull(dtc.Rows(0).Item("IntMulti")) Then
                ChkMaincon.Checked = False

            ElseIf dtc.Rows(0).Item("IntMulti") = "Y" Then

                ChkMaincon.Checked = True
                ShowIntRate()

            ElseIf dtc.Rows(0).Item("PaymentType") = "3" Then

                ChkMaincon.Checked = True
                ShowIntRate()

            ElseIf dtc.Rows(0).Item("IntMulti") = "N" Then

                ChkMaincon.Checked = False
            End If

            If IsDBNull(dtc.Rows(0).Item("InterestType")) Then
                CmbIntRate.SelectedIndex = -1
            Else
                CmbIntRate.SelectedValue = (dtc.Rows(0).Item("InterestType"))
            End If
            txtRate.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("IntBaseRate").ToString), 3)
            txtSpread.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("IntSpread").ToString), 3)
            txtIntCur.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("CurIntRate").ToString), 3)
            txtPayPeriod.Text = ChkNull(dtc.Rows(0).Item("PayIntPeriod").ToString)

            If IsDBNull(dtc.Rows(0).Item("IntPayFlag")) Then
                rbNone.Checked = True
            ElseIf dtc.Rows(0).Item("IntPayFlag") = "N" Then
                rbNone.Checked = True
            ElseIf dtc.Rows(0).Item("IntPayFlag") = "M" Then
                rbMonth.Checked = True
            ElseIf dtc.Rows(0).Item("IntPayFlag") = "D" Then
                rbDis.Checked = True
            End If

            If IsDBNull(dtc.Rows(0).Item("IntOption")) Then
                rbIntHous.Checked = True
            ElseIf dtc.Rows(0).Item("IntOption") = "H" Then
                rbIntHous.Checked = True
            ElseIf dtc.Rows(0).Item("IntOption") = "S" Then
                rbIntSme.Checked = True
            ElseIf dtc.Rows(0).Item("IntOption") = "C" Then
                rbIntCorp.Checked = True
            End If

            If IsDBNull(dtc.Rows(0).Item("DayofPayment")) Then
                CmbPeriodDay.SelectedIndex = -1
            Else
                If dtc.Rows(0).Item("DayofPayment") = "99" Then
                    CmbPeriodDay.Text = "99 (สิ้นเดือน)"
                Else
                    CmbPeriodDay.Text = (dtc.Rows(0).Item("DayofPayment"))
                End If
            End If

            If IsDBNull(dtc.Rows(0).Item("DrawDownType")) Then
                CmbDrawType.SelectedIndex = -1
                PanelDraw.Enabled = False
                PanelDraw.Visible = False
            ElseIf dtc.Rows(0).Item("DrawDownType") = 1 Then
                CmbDrawType.SelectedIndex = (dtc.Rows(0).Item("DrawDownType"))
                PanelDraw.Enabled = True
                PanelDraw.Visible = True
            Else
                CmbDrawType.SelectedIndex = (dtc.Rows(0).Item("DrawDownType"))
                PanelDraw.Enabled = False
                PanelDraw.Visible = True
                btnSaveDraw.Visible = False
            End If

            txtAppRem.Text = ChkNull(dtc.Rows(0).Item("AppRemark").ToString)

            If Not IsDBNull(dtc.Rows(0).Item("StartDate")) Then
                'MaskStart.Value = Date.Now
                MaskStart.Checked = True
                MaskStart.Value = dtc.Rows(0).Item("StartDate")
                mskShowStartDate.Text = MaskStart.Value.ToString("dd/MM/yyyy", THDateFormat)
            Else
                ClsDTP(MaskStart)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("ExpiryDate")) Then
                MaskExpiry.Value = Date.Now
                MaskExpiry.Checked = True
                MaskExpiry.Value = dtc.Rows(0).Item("ExpiryDate")
                mskShowExpDate.Text = MaskExpiry.Value.ToString("dd/MM/yyyy", THDateFormat)
            Else
                ClsDTP(MaskExpiry)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("ConSignDate")) Then
                'MaskStart.Value = Date.Now
                MaskSign.Checked = True
                MaskSign.Value = dtc.Rows(0).Item("ConSignDate")
            Else
                ClsDTP(MaskSign)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("TermSheetCreDate")) Then
                MaskFinishInt.Value = Date.Now
                MaskFinishInt.Checked = True
                MaskFinishInt.Value = dtc.Rows(0).Item("TermSheetCreDate")
            Else
                ClsDTP(MaskFinishInt)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("FirstPayDate")) Then
                MaskFirstPay.Checked = True
                MaskFirstPay.Value = dtc.Rows(0).Item("FirstPayDate")
            Else
                ClsDTP(MaskFirstPay)
            End If

            If IsDBNull(dtc.Rows(0).Item("ApplicationFlag")) Then
                chkAppForm.Checked = False
            ElseIf dtc.Rows(0).Item("ApplicationFlag") = "Y" Then
                chkAppForm.Checked = True
            ElseIf dtc.Rows(0).Item("ApplicationFlag") = "N" Then
                chkAppForm.Checked = False
            End If

            If IsDBNull(dtc.Rows(0).Item("CreditBureauFlag")) Then
                chkCreditBu.Checked = False
            ElseIf dtc.Rows(0).Item("CreditBureauFlag") = "Y" Then
                chkCreditBu.Checked = True
            ElseIf dtc.Rows(0).Item("CreditBureauFlag") = "N" Then
                chkCreditBu.Checked = False
            End If

            If IsDBNull(dtc.Rows(0).Item("CAFlag")) Then
                chkCA.Checked = False
            ElseIf dtc.Rows(0).Item("CAFlag") = "Y" Then
                chkCA.Checked = True
            ElseIf dtc.Rows(0).Item("CAFlag") = "N" Then
                chkCA.Checked = False
            End If

            If IsDBNull(dtc.Rows(0).Item("CollateralFlag")) Then
                chkCollate.Checked = False
            ElseIf dtc.Rows(0).Item("CollateralFlag") = "Y" Then
                chkCollate.Checked = True
            ElseIf dtc.Rows(0).Item("CollateralFlag") = "N" Then
                chkCollate.Checked = False
            End If

            If IsDBNull(dtc.Rows(0).Item("OtherFlag")) Then
                chkOther.Checked = False
            ElseIf dtc.Rows(0).Item("OtherFlag") = "Y" Then
                chkOther.Checked = True
            ElseIf dtc.Rows(0).Item("OtherFlag") = "N" Then
                chkOther.Checked = False
            End If

            If IsDBNull(dtc.Rows(0).Item("SubContractFlag")) Then
                ChkMaincon.Checked = True
            ElseIf dtc.Rows(0).Item("SubContractFlag") = "Y" Then
                ChkMaincon.Checked = True
            ElseIf dtc.Rows(0).Item("SubContractFlag") = "N" Then
                ChkMaincon.Checked = False
            End If

            txtSubContract.Text = ChkNull(dtc.Rows(0).Item("SubContractNo").ToString)

            ShowBorrow()

            txtPenalty.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("PenaltyRate").ToString), 2)

        End If

        If txtPenalty.Text = "" Then
            cSql = "select * from mControl where sysdesc1= 'LOAN' and sysdesc2= 'PENALTYINT' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtPenalty.Text = ChkNull(dtc.Rows(0).Item("sysvalue"))
            End If
        End If

        cSql = "select * from pAppCollateral where AppID='" & Trim(lblAppID.Text) & "'"
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then

            ShowSelectList()
            txtTAmount.Text = txtAppAmount.Text
        End If

        cSql = "select * from pAppcontract_Detail where AppID='" & Trim(lblAppID.Text) & "'"
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtDesc.Text = ChkNull(dtc.Rows(0).Item("LoanDesc").ToString)
            txtEmail.Text = ChkNull(dtc.Rows(0).Item("EmailMsg").ToString)
            txtAppraisalPrice.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("CommiteePrice").ToString), 2)
            txtAppraisalDate.Text = ChkNull(dtc.Rows(0).Item("CommiteeDate").ToString)
            TextIntDet.Text = ChkNull(dtc.Rows(0).Item("IntDetails").ToString)

            If txtAppraisalDate.Text = "" Then
                If dgvSelectColl.Rows.Count = 0 Then
                    txtAppraisalDate.Text = ""
                Else
                    cSql = "Select CONVERT(nvarchar,CollAppvDate,103) as appvdate from  pCollatMain where CollNo ='" & dgvSelectColl.Rows(0).Cells(0).Value() & "' and " _
                            & "CollReferNo='" & dgvSelectColl.Rows(0).Cells(8).Value() & "' "
                    dt3 = modCommon.GetExecuteDataTable1(cSql)
                    If dt3.Rows.Count > 0 Then
                        txtAppraisalDate.Text = ChkNull(dt3.Rows(0).Item("appvdate").ToString)
                    End If
                    dt3.Dispose()
                End If
            End If

            If txtAppraisalPrice.Text = "" Then
                txtAppraisalPrice.Text = txtTBalance.Text
            End If

            If txtEmail.Text = "" Then
                txtEmail.Text = lblAppID.Text & " " & txtCustName.Text & " " & CmbCollReq.Text & " " & txtLoanAmount.Text
            End If
        End If
        dtc.Dispose()

        cSql = "select * from pAppSendbackHis where AppID='" & Trim(lblAppID.Text) & "'"
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            ShowSendBackHistory()
        End If

        cSql = "Select  Top 1 * from pAppApprove where AppID='" & Trim(lblAppID.Text) & "' order by SeqNo desc "
        'cSql = "select * from pAppApprove where AppID='" & Trim(lblAppID.Text) & "' "

        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            'If IsDBNull(dtc.Rows(0).Item("AppvCRFlag")) Then
            '    chkCredit.Checked = False
            'ElseIf dtc.Rows(0).Item("AppvCRFlag") = "Y" Then
            '    chkCredit.Checked = True
            'ElseIf dtc.Rows(0).Item("AppvCRFlag") = "N" Then
            '    chkCredit.Checked = False
            'End If

            'If IsDBNull(dtc.Rows(0).Item("AppvResult")) Then
            '    rbApprove.Checked = False
            '    rbReject.Checked = False
            'ElseIf dtc.Rows(0).Item("AppvResult") = "A" Then
            '    rbApprove.Checked = True
            'ElseIf dtc.Rows(0).Item("AppvResult") = "R" Then
            '    rbReject.Checked = True
            'End If

            'If IsDBNull(dtc.Rows(0).Item("RejectType")) Then
            '    rbReview.Checked = False
            '    rbCancel.Checked = False
            'ElseIf dtc.Rows(0).Item("RejectType") = "R" Then
            '    rbReview.Checked = True
            'ElseIf dtc.Rows(0).Item("RejectType") = "C" Then
            '    rbCancel.Checked = True
            'End If

            'If Not IsDBNull(dtc.Rows(0).Item("MeetingDate")) Then
            '    MaskAppMeet.Checked = True
            '    MaskAppMeet.Value = dtc.Rows(0).Item("MeetingDate")
            'Else
            '    ClsDTP(MaskAppMeet)
            'End If

            'txtMeetTime.Text = ChkNull(dtc.Rows(0).Item("MeetingTime").ToString)
            'txtMeetAg.Text = ChkNull(dtc.Rows(0).Item("MeetingAgenda").ToString)
            'txtAppBy.Text = ChkNull(dtc.Rows(0).Item("AppvBy").ToString)

            'If IsDBNull(dtc.Rows(0).Item("AppvReason")) Then
            '    GReason = ""
            'Else
            '    GReason = GetReason(dtc.Rows(0).Item("AppvReason"))
            'End If
            'txtResID.Text = ChkNull(dtc.Rows(0).Item("AppvReason").ToString)
            'txtReason.Text = GReason
            'txtAppInfoRem.Text = ChkNull(dtc.Rows(0).Item("AppvReamark").ToString)

            ShowAppHis()
        End If

        cSql = "Select * from  pAppAttach where AppID='" & Trim(lblAppID.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            ShowdataPic()
        End If

        If CmbDrawType.SelectedIndex = 1 Then

            cSql = "Select * from pAppdrawdown where AppID='" & Trim(lblAppID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                ShowDrawDown()
                PanelDraw.Enabled = False
            End If

        Else
            cSql = "Select * from pAppdrawdown where AppID='" & Trim(lblAppID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtSeqNo.Text = ChkNull(dtc.Rows(0).Item("SeqNo").ToString)
                If Not IsDBNull(dtc.Rows(0).Item("EventDate")) Then
                    MaskDraw.Checked = True
                    MaskDraw.Value = dtc.Rows(0).Item("EventDate")
                Else
                    ClsDTP(MaskDraw)
                End If
                txtDrawAmt.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("DrawAmount").ToString), 2)
                txtPreDraw.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("PreviousDraw").ToString), 2)
            End If
        End If

        cSql = "Select * from pAppContract_TDR where AppID='" & Trim(lblAppID.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then

            If Not IsDBNull(dtc.Rows(0).Item("TDRDate")) Then
                MaskTDR.Checked = True
                MaskTDR.Value = dtc.Rows(0).Item("TDRDate")
            Else
                ClsDTP(MaskTDR)
            End If
            If IsDBNull(dtc.Rows(0).Item("TDRType")) Then
                RdTDR.Checked = False
                RdDR.Checked = False
            ElseIf dtc.Rows(0).Item("TDRType") = "TDR" Then
                RdTDR.Checked = True
            ElseIf dtc.Rows(0).Item("TDRType") = "DR" Then
                RdDR.Checked = True
            End If

            txtRemarkTDR.Text = ChkNull(dtc.Rows(0).Item("Remark").ToString)

            TxtConfINT.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("ConfirmINT").ToString), 2)
            TxtSuspINT.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("SuspenseINT").ToString), 2)
            cmbTDRSubCode.Text = ChkNull(dtc.Rows(0).Item("SubCode").ToString)
            cmbMethodDesc.Text = ChkNull(dtc.Rows(0).Item("MethodDesc").ToString)
        End If

        ShowCollList()
        ShowDrawDown()


        If txtExtendSeq.Text <> "" Then
            Dim xLoanPeriod As String = ""
            cSql = "Select * from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "' and ExtendSeq='" & Trim(txtExtendSeq.Text) & "' " _
                 & "order by Seqno Desc "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtExtendPeriod.Text = ChkNull(dtc.Rows(0).Item("ExtendPeriod"))
                'xLoanPeriod = ChkNumber(dtc.Rows(0).Item("LoanPeriod"))
                'txtPeriod.Text = xLoanPeriod + ChkNumber(txtExtendPeriod.Text)
                'appstatus = J plus, N not plus
                If txtStatus.Text = "J" Then
                    txtPeriod.Text = ChkNumber(txtPeriod.Text) + ChkNumber(txtExtendPeriod.Text)
                End If
                '10/08/2021 fix
                xEventINT = ChkNull(dtc.Rows(0).Item("EventInterest"))

                Dim vNewExp As Date
                Dim bNewExp As String = ""
                bNewExp = ChkNull(dtc.Rows(0).Item("NewExpiryDate").ToString)
                If bNewExp <> "" Then
                    bNewExp = Mid(bNewExp, 7, 2) & "/" & Mid(bNewExp, 5, 2) & "/" & Mid(bNewExp, 1, 4) + 543
                    vNewExp = Convert.ToDateTime(bNewExp)
                    'bNewExp = vNewExp.ToString("dd/MM/yyyy", engDateFormat)
                End If
                If bNewExp <> "" Then
                    If Not IsDBNull(dtc.Rows(0).Item("NewExpiryDate")) Then
                        MaskNewExpDate.Checked = True
                        MaskNewExpDate.Value = vNewExp
                    Else
                        ClsDTP(MaskNewExpDate)
                    End If
                Else
                    If  MaskExpiry.Checked = true Then
                        MaskNewExpDate.Checked = True
                        MaskNewExpDate.Value = MaskExpiry.Value
                    Else
                        ClsDTP(MaskNewExpDate)
                    End If
                End If

            End If
            cSql = "Select  * From pAppInterestRate  Where AppID = '" & Trim(lblAppID.Text) & "' and Seqno ='" & xEventINT & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                xMaxINT = ChkNumber(dtc.Rows(0).Item("MaxNo"))
            End If

        End If

        Dim cMaxINT As String = ""
        If FindId <> "Query" Then
            If txtSubEvent.Text = "RESTRUCTURE" Then
                lblAppID.Text = ""
                ' txtReferID.Text = lblConNo.Text
                lblConNo.Text = ""

                cSql = "Select  Max(SeqNo) as MaxSeq From pAppContractHistory  Where AppID = '" & Trim(as_Code) & "' and EventName ='RESTRUCTURE' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    cMaxINT = ChkNumber(dtc.Rows(0).Item("MaxSeq"))
                End If
                dtc.Dispose()

                If cMaxINT <> "" Then
                    cSql = "Select  * From pAppContractHistory  Where AppID = '" & Trim(as_Code) & "' and EventName ='RESTRUCTURE' and SeqNo ='" & cMaxINT & "' "
                    dtc = modCommon.GetExecuteDataTable1(cSql)
                    If dtc.Rows.Count > 0 Then
                        txtReferID.Text = ChkNull(dtc.Rows(0).Item("ConID"))
                    End If
                    dtc.Dispose()
                End If
            End If
        End If

        If Mid(lblConNo.Text, 1, 3) <> "RP." Then
            pnExtend.Enabled = False
        End If

        If txtMeetAg.Text = "" Then
            Select Case txtSubEvent.Text
                Case "EXTEND"
                    txtMeetAg.Text = "ต่อสัญญา"
                Case "RESTRUCTURE"
                    txtMeetAg.Text = "ปรับปรุงโครงสร้างหนี้"
                Case Else
                    txtMeetAg.Text = "การพิจารณาให้สินเชื่อ"
            End Select
        End If

    End Sub

    Private Sub txtCustID_TextChanged(sender As Object, e As EventArgs) Handles txtCustID.TextChanged
        Dim dtc As New DataTable

        cSql = "select * from View_Customer Where Cust_Code='" & Trim(txtCustID.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtCustName.Text = ChkNull(dtc.Rows(0).Item("CustFullName").ToString)
        End If
        dtc.Dispose()

        ShowMainCustInfo()

        ShowCollList()

        ClearCondo()
        ClearCland()
        ClearOther()
        ClearCollMain()

        With dgvSelectColl
            If .SelectedRows.Count > 0 Then
                For i As Integer = .Rows.Count - 1 To 0 Step -1
                    .Rows.RemoveAt(.Rows(i).Index)
                Next i
            End If
        End With
        txtCollType.Text = ""
        txtAsPrice.Text = ""
        txtAsBalance.Text = ""
        txtCollTypeID.Text = ""
        txtCollNo.Text = ""
        txtLoanAmount.Text = ""
        txtTAmount.Text = ""
        txtTBalance.Text = ""
        cmbMortType.SelectedIndex = -1

        TabCollateral.SelectedIndex = 0
    End Sub

    Private Sub CmdInsertGrid_Click(sender As Object, e As EventArgs) Handles CmdInsertGrid.Click
        If txtLoanAmount.Text = "" Then
            MsgBox("Please Insert the Loan Amount.", MsgBoxStyle.Information)
            CmdInsertGrid.Focus()
            Exit Sub
        End If
        If CmbCollReq.Text = "" Then
            MsgBox("Please Select Collateral Acceptance Method Before Add Collateral", MsgBoxStyle.Information)
            CmbCollReq.Focus()
            Exit Sub
        End If

        If Mid(lblConNo.Text, 1, 2) = "M." Or CmbCollReq.SelectedValue = "01" Then
            If cmbMortType.Text = "8. ขายฝาก" Or cmbMortType.Text = "9. เช่าซื้อ" Then
                MsgBox("Please Do Not Select Mortgage Type = ขายฝาก / เช่าซื้อ ", MsgBoxStyle.Information)
                cmbMortType.Focus()
                Exit Sub
            End If
        End If

        If Mid(lblConNo.Text, 1, 3) = "RP." Or CmbCollReq.SelectedValue = "02" Then
            If cmbMortType.Text <> "8. ขายฝาก" Then
                MsgBox("Please Select Mortgage Type = ขายฝาก ", MsgBoxStyle.Information)
                cmbMortType.Focus()
                Exit Sub
            End If
        End If

        If Mid(lblConNo.Text, 1, 3) = "HP." Or CmbCollReq.SelectedValue = "03" Then
            If cmbMortType.Text <> "9. เช่าซื้อ" Then
                MsgBox("Please Select Mortgage Type = เช่าซื้อ ", MsgBoxStyle.Information)
                cmbMortType.Focus()
                Exit Sub
            End If
        End If

        If rbCoMain.Checked = False And rbCollSubMain.Checked = False Then
            MsgBox("Please Select the Collateral Level.", MsgBoxStyle.Information)
            rbCoMain.Focus()
            Exit Sub
        End If

        If txtCollNo.Text = "" Then
            MsgBox("Please Select the Collateral No.", MsgBoxStyle.Information)
            txtCollNo.Focus()
            Exit Sub
        End If

        If cmbMortType.Text = "" Then
            MsgBox("Please Select the Mortgage Type", MsgBoxStyle.Information)
            cmbMortType.Focus()
            Exit Sub
        End If

        If txtCollTypeID.Text = "" Then
            MsgBox("Please Select Collateral", MsgBoxStyle.Information)
            dgvListColl.Focus()
            Exit Sub
        End If

        Dim sum1 As String = ""
        Dim sum2 As String = ""

        Dim cCLevel As String = ""
        Dim LevelName As String = ""

        If rbCoMain.Checked = True Then
            cCLevel = 1
            LevelName = "หลักประกันหลัก"
        ElseIf rbCollSubMain.Checked = True Then
            cCLevel = 2
            LevelName = "หลักประกันรอง"
        End If

        Dim cComAmt As String = ""
        Dim cAppraiAmt As String = ""

        If ChkNumber(txtCombineAmt.Text) > 0 Then
            cAppraiAmt = 0
            cComAmt = ChkNumber(txtCombineAmt.Text)
        ElseIf ChkNumber(txtAsBalance.Text) > 0 Then
            cComAmt = 0
            cAppraiAmt = ChkNumber(txtAsBalance.Text)
        End If

        Dim cOldCollRef As String = ""
        Dim cOldComAmt As String = ""
        Dim cCollCount As Integer = 0
        Dim cNewCollRef As String = ""
        Dim cCaseEdit As Boolean = False

        Dim cFlagAddSec As String = ""

        If chkAddSec.Checked = True Then
            cFlagAddSec = "Y"
        ElseIf chkAddSec.Checked = False Then
            cFlagAddSec = "N"
        End If

        With dgvSelectColl

            For i As Integer = 0 To .Rows.Count() - 1

                If .Rows(i).Cells(0).Value = txtCollNo.Text Then
                    cCaseEdit = True
                    .Rows.RemoveAt(i)
                    Exit For
                End If

            Next i

            .Rows.Add(txtCollNo.Text, cAppraiAmt, txtLoanAmount.Text, txtCollTypeID.Text, cCLevel,
                      LevelName, cmbMortType.Text, cComAmt, lblRefNo.Text, cFlagAddSec, xCollRequest)
            For i As Integer = 0 To .Rows.Count() - 1
                sum1 = ChkNumber(sum1) + ChkNumber(dgvSelectColl.Rows(i).Cells(1).Value())
            Next i

            Dim cCountOld As Integer = 0
            Dim cCountNew As Integer = 0
            Dim cCollCheck As String = ""
            Dim cOldAmt As Integer = 0
            Dim cNewAmt As Integer = 0
            Dim xChkSameCollRefNo As Boolean = False
            Dim cPrevCollRef As String = ""
            Dim xChkSameOldColl As Boolean = False

            If cCaseEdit = False Then
                For i As Integer = 0 To .Rows.Count() - 1
                    cOldCollRef = ChkNull(dgvSelectColl.Rows(i).Cells(8).Value())
                    cOldComAmt = ChkNumber(dgvSelectColl.Rows(i).Cells(7).Value())
                    If cPrevCollRef <> "" Then
                        If cOldCollRef <> cPrevCollRef Then
                            xChkSameCollRefNo = True
                        Else
                            xChkSameCollRefNo = False
                        End If
                    End If
                    If lblRefNo.Text = cOldCollRef Then
                        cCountOld = cCountOld + 1
                        If cCountOld <= 1 Then
                            cOldAmt = cNewAmt + ChkNumber(cComAmt)
                            xChkSameCollRefNo = False
                        End If
                    ElseIf cOldCollRef <> lblRefNo.Text Then
                        If xChkSameCollRefNo = True Then
                            cCountNew = 0
                        End If
                        cCountNew = cCountNew + 1
                        If cCountNew <= 1 Then
                            cNewAmt = cNewAmt + ChkNumber(cOldComAmt)
                            cPrevCollRef = cOldCollRef
                        End If
                    End If

                Next i
            End If
            sum2 = cOldAmt
        End With

        lbltotal2.Text = "Total : " & dgvSelectColl.Rows.Count & " Records"

        If cCaseEdit = False Then
            txtTBalance.Text = ShowNumber(ChkNumber(sum1) + ChkNumber(sum2))
            txtAppPrice.Text = ShowNumber(ChkNumber(sum1) + ChkNumber(sum2))
        End If

        txtTAmount.Text = ""  'ShowNumber(sum2)
        txtAppAmount.Text = txtLoanAmount.Text 'ShowNumber(sum2)

        txtCollNo.Text = ""
        txtAsPrice.Text = ""
        txtAsBalance.Text = ""
        'txtLoanAmount.Text = ""
        txtCollType.Text = ""
        txtCollTypeID.Text = ""
        cmbMortType.SelectedIndex = -1
        xCollRequest = ""

        txtCollNo.Focus()
        ClearCondo()
        ClearCland()
        ClearOther()
        ClearCollMain()

    End Sub

    Private Sub dgvSelectColl_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSelectColl.CellContentClick
        If dgvSelectColl.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 And e.ColumnIndex = 11 Then
            Exit Sub
        End If

        If e.ColumnIndex = 11 Then
            If MsgBox("Confirm to Delete?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
            Dim minus1 As String = ""
            Dim minus2 As String = ""
            Dim bal As String = ""
            Dim amo As String = ""
            Dim cChkCollRef As String = ""
            Dim cOldCollRef As String = ""
            Dim cOldComAmt As String = ""
            Dim cCount As Integer = 0

            cChkCollRef = ChkNull(dgvSelectColl.CurrentRow.Cells(8).Value())

            With dgvSelectColl
                For i As Integer = 0 To .Rows.Count() - 1
                    cOldCollRef = ChkNull(dgvSelectColl.Rows(i).Cells(8).Value())
                    cOldComAmt = ChkNumber(dgvSelectColl.Rows(i).Cells(7).Value())
                    If cChkCollRef = cOldCollRef And cOldComAmt > 0 Then
                        cCount = cCount + 1
                    End If
                Next i
            End With
            If ChkNumber(dgvSelectColl.CurrentRow.Cells(7).Value()) > 0 Then
                minus1 = ChkNumber(dgvSelectColl.CurrentRow.Cells(7).Value())
            Else
                minus1 = ChkNumber(dgvSelectColl.CurrentRow.Cells(1).Value())
            End If

            If cCount > 0 Then
                If cCount = 1 Then
                    bal = ChkNumber(txtTBalance.Text) - minus1
                Else
                    bal = ChkNumber(txtTBalance.Text)
                End If
            Else
                bal = ChkNumber(txtTBalance.Text) - minus1
            End If

            'amo = txtTAmount.Text - minus2

            dgvSelectColl.Rows.RemoveAt(e.RowIndex)

            txtTBalance.Text = ShowNumber(bal)
            txtAppPrice.Text = ShowNumber(bal)

            'txtTAmount.Text = ShowNumber(amo)
            'txtAppAmount.Text = ShowNumber(amo)

            txtCollNo.Text = ""
            txtAsPrice.Text = ""
            txtAsBalance.Text = ""
            'txtLoanAmount.Text = ""
            txtCollType.Text = ""
            txtCollTypeID.Text = ""
            cmbMortType.SelectedIndex = -1
            'ClearCondo()
            'ClearCland()
            'ClearOther()
            'ClearCollMain()
            lbltotal2.Text = "Total : " & dgvSelectColl.Rows.Count & " Records"
        End If


    End Sub

    Private Sub cmdFindBor_Click(sender As Object, e As EventArgs) Handles cmdFindBor.Click
        Dim frmFind As New frmFindCIF
        frmFind.FindId = FindId
        Dim result As DialogResult = frmFind.ShowDialog()
        If result = DialogResult.OK Then
            txtIdBor.Text = frmFind.FindId

            If txtIdBor.Text <> "" Then
                cSql = "select * from View_Customer Where Cust_Code='" & Trim(txtIdBor.Text) & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    txtNameBor.Text = ChkNull(dt1.Rows(0).Item("CustFullName").ToString)
                End If
                dt1.Dispose()
            End If
            ' txtNameBor.Text = frmFind.FindName + "  " + frmFind.FindLastName
            ShowBorrowCustInfo()
        End If
        txtIdBor.Focus()
    End Sub

    Private Sub DgvCoBorrow_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvCoBorrow.CellDoubleClick
        If DgvCoBorrow.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If

        With DgvCoBorrow.CurrentRow
            txtCoSeq.Text = .Cells(0).Value.ToString
            txtIdBor.Text = .Cells(1).Value.ToString
            If .Cells(2).Value.ToString = "B" Then
                rbCoBorrow.Checked = True
            ElseIf .Cells(2).Value.ToString = "G" Then
                rbGuarantor.Checked = True
            End If
            txtNameBor.Text = .Cells(4).Value.ToString
            ShowBorrowCustInfo()
        End With
    End Sub

    Private Sub txtCoSeq_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCoSeq.KeyPress
        e.Handled = KeyNumber(txtCoSeq.Text, e)
    End Sub

    Private Sub txtSeqNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSeqNo.KeyPress
        e.Handled = KeyNumber(txtSeqNo.Text, e)
    End Sub

    Private Sub txtDrawAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDrawAmt.KeyPress
        e.Handled = KeyNumber(txtDrawAmt.Text, e)
    End Sub

    Private Sub txtPeriod_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPeriod.KeyPress
        e.Handled = KeyNumber(txtPeriod.Text, e)
    End Sub

    Private Sub txtPayPeriod_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPayPeriod.KeyPress
        e.Handled = KeyNumber(txtPayPeriod.Text, e)
    End Sub

    Private Sub txtPeAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPeAmount.KeyPress
        e.Handled = KeyNumber(txtPeAmount.Text, e)
    End Sub

    Private Sub txtMinNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtMinNo.KeyPress
        e.Handled = KeyNumber(txtMinNo.Text, e)
    End Sub

    Private Sub txtMaxNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtMaxNo.KeyPress
        e.Handled = KeyNumber(txtMaxNo.Text, e)
    End Sub

    Private Sub txtIntRate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtIntRate.KeyPress
        e.Handled = KeyNumber(txtIntRate.Text, e)
    End Sub

    Private Sub txtIntPeAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtIntPeAmt.KeyPress
        e.Handled = KeyNumber(txtIntPeAmt.Text, e)
    End Sub

    Private Sub txtLoanAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLoanAmount.KeyPress
        e.Handled = KeyNumber(txtLoanAmount.Text, e)
    End Sub

    Private Sub txtPeAmount_LostFocus(sender As Object, e As EventArgs) Handles txtPeAmount.LostFocus
        If ChkNumber(txtPeAmount.Text) > ChkNumber(txtAppAmount.Text) Then
            MsgBox("Please Do Not Insert Period Amount More Than Loan Amount", MsgBoxStyle.Information)
            txtPeAmount.Focus()
            txtPeAmount.Text = ""
        Else
            txtPeAmount.Text = ShowNumber(ChkNumber(txtPeAmount.Text), 2)
        End If
        'txtPeAmount.Text = ShowNumber(ChkNumber(txtPeAmount.Text), 2)
    End Sub

    Private Sub txtRate_LostFocus(sender As Object, e As EventArgs) Handles txtRate.LostFocus
        txtRate.Text = ShowNumber(ChkNumber(txtRate.Text), 3)
        txtIntCur.Text = ShowNumber(ChkNumber(txtIntCur.Text), 3)
    End Sub

    Private Sub txtSpread_LostFocus(sender As Object, e As EventArgs) Handles txtSpread.LostFocus
        txtSpread.Text = ShowNumber(ChkNumber(txtSpread.Text), 3)
    End Sub

    Private Sub txtLoanAmount_LostFocus(sender As Object, e As EventArgs) Handles txtLoanAmount.LostFocus
        txtLoanAmount.Text = ShowNumber(ChkNumber(txtLoanAmount.Text), 2)
        txtTAmount.Text = txtLoanAmount.Text
    End Sub

    Private Sub txtAsPrice_TextChanged(sender As Object, e As EventArgs) Handles txtAsPrice.TextChanged
        txtAsPrice.Text = ShowNumber(ChkNumber(txtAsPrice.Text), 2)
    End Sub

    Private Sub txtAsBalance_TextChanged(sender As Object, e As EventArgs) Handles txtAsBalance.TextChanged
        txtAsBalance.Text = ShowNumber(ChkNumber(txtAsBalance.Text), 2)
    End Sub

    Private Sub txtTAmount_TextChanged(sender As Object, e As EventArgs) Handles txtTAmount.TextChanged
        'txtTAmount.Text = Format(ChkNumber(txtTAmount.Text), "#,##0.00")
        txtAppAmount.Text = ShowNumber(txtTAmount.Text)

        If ChkNumber(txtAppAmount.Text) <= 5000000 Then
            CmbPayType.SelectedIndex = 0
        ElseIf ChkNumber(txtAppAmount.Text) > 5000000 Then
            CmbPayType.SelectedIndex = 1
        End If
    End Sub

    Private Sub txtSpread_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSpread.KeyPress
        e.Handled = KeyNumber2(txtSpread.Text, e)
    End Sub

    Private Sub txtRate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRate.KeyPress
        e.Handled = KeyNumber(txtRate.Text, e)
    End Sub

    Private Sub txtSpread2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSpread2.KeyPress
        e.Handled = KeyNumber2(txtSpread2.Text, e)
    End Sub

    Private Sub txtBaseInt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBaseInt.KeyPress
        e.Handled = KeyNumber(txtBaseInt.Text, e)
    End Sub

    Private Sub txtNoMonth_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNoMonth.KeyPress
        e.Handled = KeyNumber(txtNoMonth.Text, e)
    End Sub

    Private Sub lblConNo_LostFocus(sender As Object, e As EventArgs) Handles lblConNo.LostFocus
        Dim dAppNo As String = ""

        If lblConNo.Text <> "" Then
            cSql = " select * from pAppContract where ConID ='" & lblConNo.Text & "' "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then dAppNo = dt2.Rows(0).Item("AppID")
            dt2.Dispose()

            If lblAppID.Text <> "" Then
                If dAppNo <> "" Then
                    If dAppNo <> lblAppID.Text Then
                        MsgBox("This Contract Already been used By AppNo." & dAppNo & " , Please Insert Another Contract ID", MsgBoxStyle.Information)
                        lblConNo.Text = ""
                        lblConNo.Focus()
                        Exit Sub
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub CmdInsertDate_Click(sender As Object, e As EventArgs) Handles CmdInsertDate.Click

        If Trim(txtPeriod.Text) = "" Or ChkNumber(txtPeriod.Text) = 0 Then
            MsgBox("Please Insert Loan Month First", MsgBoxStyle.Information)
            txtPeriod.Focus()
            Exit Sub
        End If

        If ChkNumber(txtIntPeAmt.Text) > ChkNumber(txtAppAmount.Text) Then
            MsgBox("Please Do Not Insert Period Amount More Than Loan Amount", MsgBoxStyle.Information)
            txtIntPeAmt.Focus()
            txtIntPeAmt.Text = ""
            Exit Sub
        End If

        If Trim(txtMinNo.Text) = "" Then
            MsgBox("Please Insert Min No. Month", MsgBoxStyle.Information)
            txtMinNo.Focus()
            Exit Sub
        End If

        If Trim(txtMaxNo.Text) = "" Then
            MsgBox("Please Insert Max No. Month", MsgBoxStyle.Information)
            txtMaxNo.Focus()
            Exit Sub
        End If

        If Trim(txtNoMonth.Text) = "" Then
            MsgBox("Please Insert Min and Max No. Month", MsgBoxStyle.Information)
            CmdInsertDate.Focus()
            Exit Sub
        End If

        If Trim(CmbIntRate2.SelectedIndex) <= 0 Then
            MsgBox("Please Select Interest Rate", MsgBoxStyle.Information)
            CmbIntRate2.Focus()
            Exit Sub
        End If

        If ChkNumber(txtIntRate.Text) <= 0 Or Trim(txtIntRate.Text) = "" Then
            MsgBox("Please Insert Interest Rate", MsgBoxStyle.Information)
            txtBaseInt.Focus()
            Exit Sub
        End If

        If Trim(txtIntPeAmt.Text) = "" And CmbPayType2.SelectedIndex = 0 Or Trim(txtIntPeAmt.Text) = "" And CmbPayType2.SelectedIndex = 2 Then
            MsgBox("Please Insert Period Payment Amount", MsgBoxStyle.Information)
            txtIntPeAmt.Focus()
            Exit Sub
        End If

        If Trim(CmbPayType2.SelectedIndex) = -1 Then
            MsgBox("Please Select Pay For", MsgBoxStyle.Information)
            CmbPayType2.Focus()
            Exit Sub
        End If

        If ChkNumber(txtNoMonth.Text) = 0 Then
            MsgBox("Please Insert the Correct Min and Max No. Month", MsgBoxStyle.Information)
            CmdInsertDate.Focus()
            Exit Sub
        End If

        If ChkNumber(txtMinNo.Text) > ChkNumber(txtPeriod.Text) Then
            MsgBox("Please Do Not Insert From Period More Than Loan Period(Month)", MsgBoxStyle.Information)
            txtMinNo.Focus()
            Exit Sub
        End If

        If ChkNumber(txtMaxNo.Text) > ChkNumber(txtPeriod.Text) Then
            MsgBox("Please Do Not Insert To Period More Than Loan Period(Month)", MsgBoxStyle.Information)
            txtMaxNo.Focus()
            Exit Sub
        End If

        If txtSubEvent.Text = "EXTEND" Then
            If ChkNumber(txtMaxNo.Text) <= ChkNumber(xMaxINT) Then
                MsgBox("Cannot Change This Period", MsgBoxStyle.Information)
                txtMinNo.Enabled = True
                txtMaxNo.Enabled = True
                txtMaxNo.Focus()
                Exit Sub
            End If
        End If

        Dim MinMax As String = ""
        Dim C As Integer = 0
        Dim Min As Integer = 0
        Dim Max As Integer = 0
        With dgvIntRate

            For C = 0 To .Rows.Count - 1
                If .Rows.Count > 0 Then
                    Min = .Rows(C).Cells(1).Value
                    Max = .Rows(C).Cells(2).Value
                    If txtMinNo.Text > Min And txtMinNo.Text <= Max Then
                        MsgBox("Please Do Not Insert The Same Period ", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                    If txtMaxNo.Text > Min And txtMaxNo.Text < Max Then
                        MsgBox("Please Do Not Insert The Same Period ", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                    If txtMinNo.Text = Min And txtMaxNo.Text > Max Then
                        MsgBox("Please Do Not Insert The Same Period ", MsgBoxStyle.Information)
                        Exit Sub
                    End If
                    If txtMinNo.Text = Min And txtMaxNo.Text < Max Then
                        MsgBox("Please Do Not Insert The Same Period ", MsgBoxStyle.Information)
                        Exit Sub
                    End If

                    ''กรณีไม่ได้เลือกจากกริด
                    If txtSTRow.Text = "" Then
                        If txtMinNo.Text = Min And txtMaxNo.Text = Max Then
                            MsgBox("Do Not Insert The Same Period ", MsgBoxStyle.Information)
                            Exit Sub
                        End If
                        If txtMaxNo.Text = Min Then
                            MsgBox("Please Do Not Insert The Same Period ", MsgBoxStyle.Information)
                            Exit Sub
                        End If
                    End If
                    'If txtMaxNo.Text < Max Then
                    '    MsgBox("Please Do Not Insert The Same Period ", MsgBoxStyle.Information)
                    '    Exit Sub
                    'End If

                End If

            Next
        End With

        Dim PayName As String = ""

        If CmbPayType2.SelectedIndex = 0 Then
            PayName = "1: เงินต้น + ดอกเบี้ย"
        ElseIf CmbPayType2.SelectedIndex = 1 Then
            PayName = "2: ดอกเบี้ย (ตามวันที่คำนวณ)"
        ElseIf CmbPayType2.SelectedIndex = 2 Then
            PayName = "3: ดอกเบี้ย (ตามที่กำหนด)"
        ElseIf CmbPayType2.SelectedIndex = 3 Then
            PayName = "4: งดชำระ"
        End If

        Dim cExp As String = ""
        Dim oldMonth As String = ""
        Dim MaxNo As String = ""
        If dgvIntRate.Rows.Count <= 0 Then
            txtMonthCount.Text = 0
        End If
        Dim oldNoMonth As Integer = Val(txtMonthCount.Text)
        Dim sum As Integer = Val(txtMonthCount.Text)

        sum = sum + Val(txtNoMonth.Text)

        txtMonthCount.Text = Format(sum, "##0")

        oldMonth = txtPeriod.Text

        If dgvIntRate.Rows.Count > 0 Then
            If dgvIntRate.Rows.Count - 1 And sum > oldMonth Or dgvIntRate.Rows.Count > 0 And sum > oldMonth Then
                sum = sum - Val(txtNoMonth.Text)
                MaxNo = sum + 1
            End If
        End If


        If sum > oldMonth Then
            sum = sum - Val(ChkNull(txtNoMonth.Text))
            txtMonthCount.Text = Format(sum, "##0")
            MsgBox("Please Do Not Insert No.Month More Than Loan Period(Month)", MsgBoxStyle.Information)
            txtNoMonth.Text = ""
            'CmbIntRate2.SelectedIndex = 0
            CmbIntRate2.SelectedIndex = -1
            txtBaseInt.Text = ""
            txtSpread2.Text = ""
            txtIntRate.Text = ""
            txtIntPeAmt.Text = ""
            txtMaxNo.Text = ""
            txtMinNo.Text = ""
            Exit Sub
        End If

        'MaxNo = sum

        With dgvIntRate
            Dim i As Integer = Val(txtSTRow.Text)
            If txtSTRow.Text <> "" Then
                '--------update data row
                If txtStMon.Text = txtNoMonth.Text Then
                    .Rows(i).Cells(0).Value = txtNoMonth.Text
                    .Rows(i).Cells(1).Value = txtMinNo.Text
                    .Rows(i).Cells(2).Value = txtMaxNo.Text
                    .Rows(i).Cells(3).Value = CmbPayType2.SelectedIndex
                    .Rows(i).Cells(4).Value = PayName
                    .Rows(i).Cells(5).Value = CmbIntRate2.SelectedValue
                    .Rows(i).Cells(6).Value = txtBaseInt.Text
                    .Rows(i).Cells(7).Value = txtSpread2.Text
                    .Rows(i).Cells(8).Value = txtIntRate.Text
                    .Rows(i).Cells(9).Value = txtIntPeAmt.Text

                    If dgvIntRate.Rows.Count - 1 And MaxNo > oldMonth Or dgvIntRate.Rows.Count > 0 And MaxNo > oldMonth Then
                        txtStMon.Text = 0
                        sum = oldNoMonth
                        txtMonthCount.Text = sum
                    Else
                        txtStMon.Text = 0
                        sum = sum - Val(txtNoMonth.Text)
                        txtMonthCount.Text = sum
                    End If
                    'txtStMon.Text = 0
                    'sum = sum - Val(txtNoMonth.Text)
                    'MaxNo = sum
                    'txtMonthCount.Text = MaxNo

                Else
                    If Val(oldNoMonth) + Val(txtNoMonth.Text) > oldMonth Then
                        MsgBox("Please Do Not Insert No.Month More Than Loan Period(Month)", MsgBoxStyle.Information)
                        txtSTRow.Text = ""
                        txtStMon.Text = ""
                        txtNoMonth.Text = ""
                        'CmbPayType2.SelectedIndex = -1
                        CmbIntRate2.SelectedIndex = -1
                        txtBaseInt.Text = ""
                        txtSpread2.Text = ""
                        txtIntRate.Text = ""
                        txtIntPeAmt.Text = ""
                        txtMaxNo.Text = ""
                        txtMinNo.Text = ""
                        txtMonthCount.Text = oldNoMonth
                        Exit Sub
                    Else
                        .Rows.Add(txtNoMonth.Text, txtMinNo.Text, txtMaxNo.Text, CmbPayType2.SelectedIndex, PayName, CmbIntRate2.SelectedValue, txtBaseInt.Text,
                              txtSpread2.Text, txtIntRate.Text, txtIntPeAmt.Text)
                    End If

                End If
            Else
                If MaxNo > oldMonth Then
                    MsgBox("Please Do Not Insert No.Month More Than Loan Period(Month)", MsgBoxStyle.Information)
                    txtSTRow.Text = ""
                    txtStMon.Text = ""
                    txtNoMonth.Text = ""
                    'CmbPayType2.SelectedIndex = -1
                    CmbIntRate2.SelectedIndex = -1
                    txtBaseInt.Text = ""
                    txtSpread2.Text = ""
                    txtIntRate.Text = ""
                    txtIntPeAmt.Text = ""
                    txtMaxNo.Text = ""
                    txtMinNo.Text = ""
                    txtMonthCount.Text = oldMonth
                    Exit Sub
                Else
                    .Rows.Add(txtNoMonth.Text, txtMinNo.Text, txtMaxNo.Text, CmbPayType2.SelectedIndex, PayName, CmbIntRate2.SelectedValue, txtBaseInt.Text,
                   txtSpread2.Text, txtIntRate.Text, txtIntPeAmt.Text)
                End If
            End If

        End With
        ''dgvIntRate.Columns(1).ValueType = GetType(System.Int32)
        'dgvIntRate.Sort(dgvIntRate.Columns(1), System.ComponentModel.ListSortDirection.Ascending)
        txtMaxNo.Enabled = True
        txtMinNo.Enabled = True

        txtSTRow.Text = ""
        txtStMon.Text = ""
        txtNoMonth.Text = ""
        'CmbPayType2.SelectedIndex = -1
        CmbIntRate2.SelectedIndex = -1
        txtBaseInt.Text = ""
        txtSpread2.Text = ""
        txtIntRate.Text = ""
        txtIntPeAmt.Text = ""
        txtMaxNo.Text = ""
        txtMinNo.Text = ""
    End Sub

    Private Sub dgvIntRate_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvIntRate.CellContentClick
        If dgvIntRate.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 And e.ColumnIndex = 10 Then
            Exit Sub
        End If

        If e.ColumnIndex = 10 Then

            If txtSubEvent.Text = "EXTEND" Then
                If ChkNumber(dgvIntRate.CurrentRow.Cells(2).Value()) <= ChkNumber(xMaxINT) Then
                    MsgBox("Cannot Delete This Period", MsgBoxStyle.Information)
                    Exit Sub
                End If
            End If

            If MsgBox("Confirm to Delete?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

            Dim minus1 As String = ""
            Dim bal As Integer = 0

            minus1 = dgvIntRate.CurrentRow.Cells(0).Value()

            bal = ChkNumber(ChkNull(txtMonthCount.Text)) - minus1

            dgvIntRate.Rows.RemoveAt(e.RowIndex)

            txtMonthCount.Text = bal
            txtMaxNo.Enabled = True
            txtMinNo.Enabled = True

            txtNoMonth.Text = ""
            'CmbPayType2.SelectedIndex = -1
            CmbIntRate2.SelectedIndex = -1
            txtBaseInt.Text = ""
            txtSpread2.Text = ""
            txtIntRate.Text = ""
            txtIntPeAmt.Text = ""
            txtMaxNo.Text = ""
            txtMinNo.Text = ""

        End If
    End Sub

    Private Sub dgvIntRate_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvIntRate.CellDoubleClick
        If dgvIntRate.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If

        With dgvIntRate.CurrentRow
            txtSTRow.Text = .Index
            txtStMon.Text = .Cells(0).Value.ToString
            txtNoMonth.Text = .Cells(0).Value.ToString
            txtMinNo.Text = ChkNull(.Cells(1).Value.ToString)
            txtMaxNo.Text = ChkNull(.Cells(2).Value.ToString)

            If IsDBNull(.Cells(3).Value) = True Then
                CmbPayType2.SelectedIndex = -1
            Else
                CmbPayType2.SelectedIndex = ChkNull(.Cells(3).Value)
            End If

            If IsDBNull(.Cells(5).Value) = True Then
                CmbIntRate2.SelectedIndex = -1
            Else
                CmbIntRate2.SelectedValue = ChkNull(.Cells(5).Value)
            End If

            txtBaseInt.Text = ChkNull(.Cells(6).Value.ToString)
            txtSpread2.Text = ChkNull(.Cells(7).Value.ToString)
            txtIntRate.Text = ChkNull(.Cells(8).Value.ToString)
            txtIntPeAmt.Text = ChkNull(.Cells(9).Value)

            txtMaxNo.Enabled = False
            txtMinNo.Enabled = False
        End With
    End Sub

    Private Sub txtAppPrice_LostFocus(sender As Object, e As EventArgs) Handles txtAppPrice.LostFocus
        txtAppPrice.Text = ShowNumber(ChkNumber(txtAppPrice.Text), 2)
    End Sub

    Private Sub txtAppPrice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAppPrice.KeyPress
        e.Handled = KeyNumber(txtAppPrice.Text, e)
    End Sub

    Private Sub txtAppAmount_LostFocus(sender As Object, e As EventArgs) Handles txtAppAmount.LostFocus
        txtAppAmount.Text = ShowNumber(ChkNumber(txtAppAmount.Text), 2)
    End Sub

    Private Sub txtAppAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAppAmount.KeyPress
        e.Handled = KeyNumber(txtAppAmount.Text, e)
    End Sub

    Private Sub txtAppraisalPrice_LostFocus(sender As Object, e As EventArgs) Handles txtAppraisalPrice.LostFocus
        txtAppraisalPrice.Text = ShowNumber(ChkNumber(txtAppraisalPrice.Text), 2)
    End Sub

    Private Sub txtAppraisalPrice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAppraisalPrice.KeyPress
        e.Handled = KeyNumber(txtAppraisalPrice.Text, e)
    End Sub

    Private Sub CmdFndRes_Click(sender As Object, e As EventArgs) Handles CmdFndRes.Click
        Dim frm As New frmFindData
        frm.GroupID = "ค้นหาเหตุผล2"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtResID.Text = frm.FindId
            txtReason.Text = frm.FindName
            CmdFndRes.Focus()
        End If
    End Sub

    Private Sub rbApprove_CheckedChanged(sender As Object, e As EventArgs) Handles rbApprove.CheckedChanged
        If rbApprove.Checked = True Then
            CmdFndRes.Enabled = False
            PanelCancel.Enabled = False
            rbReview.Checked = False
            rbCancel.Checked = False
            txtResID.Text = ""
            txtReason.Text = ""
        End If
    End Sub

    Private Sub rbReject_CheckedChanged(sender As Object, e As EventArgs) Handles rbReject.CheckedChanged
        If rbReject.Checked = True Then
            CmdFndRes.Enabled = True
            rbReview.Checked = True
            PanelCancel.Enabled = True
        End If
    End Sub

    Private Sub dgvApproveHis_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvApproveHis.CellContentClick

        If dgvApproveHis.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 And e.ColumnIndex = 17 Then
            Exit Sub
        End If

        If e.ColumnIndex = 17 Then
            dgvApproveHis.Rows.RemoveAt(e.RowIndex)
            MaskAppMeet.Text = ""
            txtMeetTime.Text = ""
            txtMeetAg.Text = ""
            cmbAppvBy.SelectedIndex = -1
            txtResID.Text = ""
            txtReason.Text = ""
            txtAppInfoRem.Text = ""
            'chkCredit.Checked = False
            rbApprove.Checked = True
        End If

    End Sub

    Public Sub LockPanelInt()
        txtNoMonth.Enabled = False
        CmbIntRate2.Enabled = False
        txtBaseInt.Enabled = False
        txtSpread2.Enabled = False
        txtIntRate.Enabled = False
        txtIntPeAmt.Enabled = False
        CmdInsertDate.Enabled = False
        CmbPayType2.Enabled = False
        txtMaxNo.Enabled = False
        txtMinNo.Enabled = False
    End Sub

    Public Sub unLockPanelInt()
        txtNoMonth.Enabled = True
        CmbIntRate2.Enabled = True
        txtBaseInt.Enabled = True
        txtSpread2.Enabled = True
        txtIntRate.Enabled = True
        txtIntPeAmt.Enabled = True
        CmdInsertDate.Enabled = True
        CmbPayType2.Enabled = True
        txtMaxNo.Enabled = True
        txtMinNo.Enabled = True
    End Sub

    Private Sub ChkMaincon_CheckedChanged(sender As Object, e As EventArgs) Handles ChkMaincon.CheckedChanged
        If ChkMaincon.Checked = True Then
            txtSubContract.Enabled = False
            txtSubContract.Text = ""

        Else
            txtSubContract.Enabled = True
        End If
    End Sub

    Private Sub CmbIntRate_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbIntRate.SelectedValueChanged
        If CmbIntRate.SelectedIndex <= 0 Then
            txtRate.Text = ""
            Exit Sub
        End If
        cSql = "Select Convert(Decimal(8, 3), iRate_Rate) As IRate  from pIntRate " _
                & "where IRate_Prod = 'LOAN' And IRate_Code = '" & Trim(CmbIntRate.SelectedValue) & "' "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtRate.Text = dt1.Rows(0).Item("IRate")
        Else
            txtRate.Text = ""
        End If
        dt1.Dispose()
    End Sub

    Private Sub CmbIntRate2_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbIntRate2.SelectedValueChanged
        Dim cMaxDate As String = ""

        If CmbIntRate2.SelectedIndex <= 0 Then
            txtBaseInt.Text = ""
            Exit Sub
        End If

        If FindId = "OPENapp" Or FindId = "Newapp" Then

            If CmbIntRate2.SelectedValue = "Fixed" Or CmbIntRate2.SelectedValue = "MLRF" Then
                txtBaseInt.Enabled = True
            Else
                txtBaseInt.Enabled = False
            End If

        End If

        cSql = "Select MAX(IRate_EffDate) as mDate from pIntRate " _
             & "where IRate_Prod = 'LOAN' And IRate_Code = '" & Trim(CmbIntRate2.SelectedValue) & "' "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cMaxDate = dt1.Rows(0).Item("mDate")
        Else
            cMaxDate = ""
        End If
        dt1.Dispose()

        cSql = "Select Convert(Decimal(8, 3), iRate_Rate) As IRate  from pIntRate " _
                & "where IRate_Prod = 'LOAN' And IRate_Code = '" & Trim(CmbIntRate2.SelectedValue) & "'and " _
                & "IRate_EffDate = '" & cMaxDate & "' "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtBaseInt.Text = dt1.Rows(0).Item("IRate")
        Else
            txtBaseInt.Text = ""
        End If
        dt1.Dispose()
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        pnlReport.Visible = True
        pnlReport.Location = New Point(980, 66)
        pnlReport.BringToFront()
    End Sub

    Private Sub btnPrintC_Click(sender As Object, e As EventArgs) Handles btnPrintC.Click
        Me.Cursor = Cursors.WaitCursor
        pnlReport.Visible = False
        cSql = "{pAppContract.AppID}='" & lblAppID.Text & "'"
        If rdbT.Checked = True Then
            frmReport.PrintReport2("rptLoanAppTHA.rpt", cSql)
        Else
            frmReport.PrintReport2("rptLoanAppENG.rpt", cSql)
        End If
        Me.Cursor = Cursors.Default
        frmReport.ShowDialog()
    End Sub

    Private Sub txtBaseInt_LostFocus(sender As Object, e As EventArgs) Handles txtBaseInt.LostFocus
        txtBaseInt.Text = ShowNumber(ChkNumber(txtBaseInt.Text), 3)
        txtIntRate.Text = ShowNumber(ChkNumber(txtIntRate.Text), 3)
    End Sub

    Private Sub txtSpread2_LostFocus(sender As Object, e As EventArgs) Handles txtSpread2.LostFocus
        txtSpread2.Text = ShowNumber(ChkNumber(txtSpread2.Text), 3)
    End Sub

    Private Sub txtSpread2_TextChanged(sender As Object, e As EventArgs) Handles txtSpread2.TextChanged
        txtIntRate.Text = ShowNumber(ChkNumber(txtBaseInt.Text) + ChkNumber(txtSpread2.Text), 3)
    End Sub

    Private Sub txtBaseInt_TextChanged(sender As Object, e As EventArgs) Handles txtBaseInt.TextChanged
        txtIntRate.Text = ShowNumber(ChkNumber(txtBaseInt.Text) + ChkNumber(txtSpread2.Text), 3)
    End Sub

    Private Sub txtRate_TextChanged(sender As Object, e As EventArgs) Handles txtRate.TextChanged
        txtIntCur.Text = ShowNumber(ChkNumber(txtRate.Text) + ChkNumber(txtSpread.Text), 3)
    End Sub

    Private Sub txtSpread_TextChanged(sender As Object, e As EventArgs) Handles txtSpread.TextChanged
        txtIntCur.Text = ShowNumber(ChkNumber(txtRate.Text) + ChkNumber(txtSpread.Text), 3)
    End Sub

    Private Sub btnGetCon_Click(sender As Object, e As EventArgs) Handles btnGetConCompro.Click
        Dim frmFind As New frmFindContract
        frmFind.FindId = FindId

        Dim result As DialogResult = frmFind.ShowDialog()
        If result = DialogResult.OK Then
            txtReferID.Text = frmFind.FindId
            txtCustID.Text = frmFind.FindName
            CmbLoanType.SelectedValue = frmFind.FindLoanType
            txtReferAmt.Text = frmFind.FindLoanAmount
            txtAppAmount.Text = frmFind.findloanbalance
            txtAppPrice.Text = frmFind.FindCollValue
            txtFakeAppID.Text = frmFind.FindAppID

            txtReferID.Focus()

        End If

        ShowSelectList()
        ShowBorrow()
        PanelCompromise.Visible = True
        PnCollateInfo.Location = New Point(648, 65)
        PanelCompromise.BringToFront()
    End Sub

    Private Sub txtOldLoanBal_TextChanged(sender As Object, e As EventArgs) Handles txtReferAmt.TextChanged
        txtReferAmt.Text = ShowNumber(ChkNumber(txtReferAmt.Text), 2)
    End Sub

    Private Sub BtnInsertBor_Click(sender As Object, e As EventArgs) Handles BtnInsertBor.Click

        If txtIdBor.Text = "" Then
            MsgBox("Please Insert The Co-Borrow ID first", MsgBoxStyle.Information)
            cmdFindBor.Focus()
            Exit Sub
        End If

        If txtCoSeq.Text = "" Then
            MsgBox("Please Select The Co-Borrow Seq No.", MsgBoxStyle.Information)
            txtCoSeq.Focus()
            Exit Sub
        End If

        If txtIdBor.Text = txtCustID.Text Then
            MsgBox("Please Do Not Insert Same CIF ID to Co-Borrow ", MsgBoxStyle.Information)
            BtnInsertBor.Focus()
            Exit Sub
        End If

        If rbCoBorrow.Checked = False And rbGuarantor.Checked = False Then
            MsgBox("Please Select Cust Type ", MsgBoxStyle.Information)
            rbCoBorrow.Focus()
            Exit Sub
        End If

        Dim coType As String = ""
        Dim coDesc As String = ""

        If rbCoBorrow.Checked = True Then
            coType = "B"
            coDesc = "ผู้กู้ร่วม"
        ElseIf rbGuarantor.Checked = True Then
            coType = "G"
            coDesc = "ผู้ค้ำประกัน"
        End If

        With DgvCoBorrow
            For i As Integer = 0 To .Rows.Count() - 1

                If .Rows(i).Cells(0).Value = txtCoSeq.Text Then
                    .Rows.RemoveAt(i)
                    Exit For
                ElseIf .Rows(i).Cells(1).Value = txtIdBor.Text Then
                    .Rows.RemoveAt(i)
                    Exit For
                End If

            Next i
            .Rows.Add(txtCoSeq.Text, txtIdBor.Text, coType, coDesc, txtNameBor.Text)
        End With

        txtBorOutStanding.Text = ""
        txtCoSeq.Text = ""
        txtIdBor.Text = ""
        txtNameBor.Text = ""
        rbCoBorrow.Checked = False
        rbGuarantor.Checked = False

    End Sub

    Private Sub cmdFindRef_Click(sender As Object, e As EventArgs) Handles cmdFindRef.Click

        Dim frm As New frmFindRefer
        frm.FindCIF = txtCustID.Text
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            lblRefNo.Text = frm.FindId
            txtCustID.Text = frm.FindCIF
            txtCollNo.Text = frm.FindColl
            lblRefNo.Focus()
        End If
        ShowCollRefer()

    End Sub

    Private Sub txtMinNo_LostFocus(sender As Object, e As EventArgs) Handles txtMinNo.LostFocus
        If txtMaxNo.Text <> "" And ChkNumber(txtMaxNo.Text) < ChkNumber(txtMinNo.Text) Then
            MsgBox("Please Insert Max Number More or Equal Min Number", MsgBoxStyle.Information)
            txtMaxNo.Focus()
            txtNoMonth.Text = ""
            Exit Sub
        End If
        txtNoMonth.Text = ChkNumber(txtMaxNo.Text) - ChkNumber(txtMinNo.Text) + 1
        txtStMon.Text = ""
        txtSTRow.Text = ""
    End Sub

    Private Sub txtMaxNo_LostFocus(sender As Object, e As EventArgs) Handles txtMaxNo.LostFocus
        If ChkNumber(txtMaxNo.Text) < ChkNumber(txtMinNo.Text) Then
            MsgBox("Please Insert Max Number More or Equal Min Number", MsgBoxStyle.Information)
            txtMaxNo.Focus()
            txtNoMonth.Text = ""
            Exit Sub
        End If
        txtNoMonth.Text = ChkNumber(txtMaxNo.Text) - ChkNumber(txtMinNo.Text) + 1
    End Sub

    Private Sub ChkRef_CheckedChanged(sender As Object, e As EventArgs) Handles ChkRef.CheckedChanged
        Dim sum1 As String = ""
        Dim sum2 As String = ""
        Dim cCollNo1 As String = ""
        Dim cCollNo2 As String = ""
        Dim chkColl As Boolean = False
        Dim collType As String = ""

        If Mid(lblConNo.Text, 1, 2) = "M." Or CmbCollReq.SelectedValue = "01" Then
            If cmbMortType.Text = "8. ขายฝาก" Or cmbMortType.Text = "9. เช่าซื้อ" Then
                MsgBox("Please Do Not Select Mortgage Type = ขายฝาก / เช่าซื้อ ", MsgBoxStyle.Information)
                cmbMortType.Focus()
                ChkRef.Checked = False
                Exit Sub
            End If
        End If

        If Mid(lblConNo.Text, 1, 3) = "RP." Or CmbCollReq.SelectedValue = "02" Then
            If cmbMortType.Text <> "8. ขายฝาก" Then
                MsgBox("Please Select Mortgage Type = ขายฝาก ", MsgBoxStyle.Information)
                cmbMortType.Focus()
                ChkRef.Checked = False
                Exit Sub
            End If
        End If

        If Mid(lblConNo.Text, 1, 3) = "HP." Or CmbCollReq.SelectedValue = "03" Then
            If cmbMortType.Text <> "9. เช่าซื้อ" Then
                MsgBox("Please Select Mortgage Type = เช่าซื้อ ", MsgBoxStyle.Information)
                cmbMortType.Focus()
                ChkRef.Checked = False
                Exit Sub
            End If
        End If

        If rbCoMain.Checked = True Then
            collType = 1
        ElseIf rbCollSubMain.Checked = True Then
            collType = 2
        Else
            MsgBox("Please Select Collateral Type", MsgBoxStyle.Information)
            rbCoMain.Focus()
            ChkRef.Checked = False
            Exit Sub
        End If

        If ChkRef.Checked = True Then
            'CmdInsertGrid.Enabled = False
            ' dgvSelectColl.Enabled = False
            CmdRefresh.Enabled = False
            CmdRefreshList.Enabled = False
        Else
            CmdInsertGrid.Enabled = True
            CmdRefresh.Enabled = True
            CmdRefreshList.Enabled = True
            dgvSelectColl.Enabled = True
            dgvSelectColl.Rows.Clear()
            lblRefNo.Text = ""
            If xCheckCombinedColl = False Then
                txtTBalance.Text = ""
            End If
        End If

        If ChkRef.Checked = True Then
            If cmbMortType.Text = "" Then
                MsgBox("Please Select Mortgage Type", MsgBoxStyle.Information)
                cmbMortType.Focus()
                ChkRef.Checked = False
                Exit Sub
            End If
            dgvSelectColl.Rows.Clear()
            If lblRefNo.Text <> "" Then
                For i As Integer = 0 To dgvListColl.Rows.Count - 1
                    If dgvListColl.Rows(i).Cells(8).Value = lblRefNo.Text Then

                        Dim level As String = ""
                        Dim levelname As String = ""

                        If collType = 1 Then
                            level = 1
                            levelname = "หลักประกันหลัก"
                        ElseIf collType = 2 Then
                            level = 2
                            levelname = "หลักประกันรอง"
                        End If

                        dgvSelectColl.Rows.Add(dgvListColl.Rows(i).Cells(0).Value, dgvListColl.Rows(i).Cells(4).Value,
                                               ChkNumber(txtLoanAmount.Text), dgvListColl.Rows(i).Cells(5).Value,
                                               level, levelname, cmbMortType.Text, dgvListColl.Rows(i).Cells(14).Value,
                                               dgvListColl.Rows(i).Cells(8).Value, "")

                    End If
                Next
            Else
                For i = 0 To dgvListColl.Rows.Count - 1

                    Dim level As String = ""
                    Dim levelname As String = ""

                    If collType = 1 Then
                        level = 1
                        levelname = "หลักประกันหลัก"
                    ElseIf collType = 2 Then
                        level = 2
                        levelname = "หลักประกันรอง"
                    End If

                    dgvSelectColl.Rows.Add(dgvListColl.Rows(i).Cells(0).Value, dgvListColl.Rows(i).Cells(4).Value,
                                               dgvListColl.Rows(i).Cells(4).Value, dgvListColl.Rows(i).Cells(5).Value,
                                               level, levelname, cmbMortType.Text, dgvListColl.Rows(i).Cells(14).Value,
                                               dgvListColl.Rows(i).Cells(8).Value, "")
                Next
            End If

            Dim cNewCollRef As String = ""
            Dim cOldCollRef As String = ""
            Dim cCombineAmt As String = ""
            Dim cOldCombineAmt As String = ""

            Dim j As Integer = 0
            With dgvSelectColl
                For o As Integer = 0 To .Rows.Count() - 1
                    sum1 = ChkNumber(sum1) + ChkNumber(dgvSelectColl.Rows(o).Cells(1).Value())
                Next o

                Dim xCountold As Integer = 0
                Dim xCountnew As Integer = 0
                Dim xSameColl As Boolean = False
                Dim xOldAmt As String = ""
                Dim xNewAmt As String = ""
                Dim cPrevCollRef As String = ""
                Dim xChkSameCollRefNo As Boolean = False

                For o As Integer = 0 To .Rows.Count() - 1

                    cOldCollRef = ChkNull(.Rows(o).Cells(8).Value())
                    cOldCombineAmt = ChkNumber(.Rows(o).Cells(7).Value())
                    If cPrevCollRef <> "" Then
                        If cOldCollRef <> cPrevCollRef Then
                            xChkSameCollRefNo = True
                        Else
                            xChkSameCollRefNo = False
                        End If
                    End If
                    If cPrevCollRef <> cOldCollRef Then
                        If xChkSameCollRefNo = True Then
                            xCountold = 0
                        End If
                        xCountold = xCountold + 1
                        If xCountold <= 1 Then
                            xOldAmt = ChkNumber(xNewAmt) + ChkNumber(cOldCombineAmt)
                            cPrevCollRef = cOldCollRef
                        End If
                    ElseIf cOldCollRef = cPrevCollRef Then
                        xCountnew = xCountnew + 1
                        If xCountnew <= 1 Then
                            xNewAmt = ChkNumber(xNewAmt) + ChkNumber(cOldCombineAmt)
                            cPrevCollRef = cOldCollRef
                        End If
                    End If
                Next o
                sum2 = xOldAmt
            End With

            txtTBalance.Text = ShowNumber(ChkNumber(sum1) + ChkNumber(sum2))
            txtAppPrice.Text = ShowNumber(ChkNumber(sum1) + ChkNumber(sum2))

            txtTAmount.Text = txtLoanAmount.Text

            txtAppAmount.Text = txtTAmount.Text 'ShowNumber(sum2)
        Else
            txtCombineAmt.Text = ""
            txtAsBalance.Text = ""
            txtAsPrice.Text = ""
            txtCollNo.Text = ""
        End If

        lbltotal2.Text = "Total : " & dgvSelectColl.Rows.Count & " Records"

    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        pnSendbackRem.Visible = True
        pnSendbackRem.BringToFront()
        pnSendbackRem.Location = New Point(247, 63)
        btnSendBackConfirm.Visible = True
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click

        If lblConNo.Text <> "" Then
            cSql = "update pAppContract set conid='" & Trim(lblConNo.Text) & "' where AppID='" & Trim(lblAppID.Text) & "' "
            GetExecuteNonQuery(cSql)
        End If

        If FindId = "PRINT" Then
            If Trim(MaskStart.Checked) = False Then
                MsgBox("Please Select the Start Date", MsgBoxStyle.Information)
                MaskStart.Focus()
                Exit Sub
            End If
            'If Trim(MaskExpiry.Checked) = False Then
            '    MsgBox("Please Select the Start Date", MsgBoxStyle.Information)
            '    MaskStart.Focus()
            '    Exit Sub
            'End If
            ''''กรณี extend ไม่ควรเช็ค ?? 20082021 check ถ้า issue 
            'If txtSubEvent.Text = "ISSUE" Then
            '    cSql = "select * from pAppTermSheet where AppID='" & Trim(lblAppID.Text) & "' "
            '    dt1 = modCommon.GetExecuteDataTable1(cSql)
            '    If dt1.Rows.Count = 0 Then
            '        MsgBox("Please Finish TermSheet Before Confirm Print Contract ", MsgBoxStyle.Information)
            '        Exit Sub
            '    End If
            'End If
        ElseIf FindId = "SIGNcontract" Then
            If Trim(MaskFirstPay.Checked) = False Then
                MsgBox("Please Select the First Payment Date", MsgBoxStyle.Information)
                MaskFirstPay.Focus()
                Exit Sub
            End If

            If Trim(MaskFinishInt.Checked) = False Then
                MsgBox("Please Select the Finish Interest Date", MsgBoxStyle.Information)
                MaskFinishInt.Focus()
                Exit Sub
            End If

            If Trim(MaskSign.Checked) = False Then
                MsgBox("Please Select the Sign Date", MsgBoxStyle.Information)
                MaskStart.Focus()
                Exit Sub
            End If
            If lblConNo.Text = "" Then
                MsgBox("Please Insert Contract ID", MsgBoxStyle.Information)
                lblConNo.Focus()
                Exit Sub
            End If

            If Trim(txtAppraisalDate.Text) = "" Then
                MsgBox("Please Insert Commitee Approved Appraisal Date ", MsgBoxStyle.Information)
                txtAppraisalDate.Focus()
                Exit Sub
            End If

            If Trim(txtAppraisalPrice.Text) = "" Then
                MsgBox("Please Insert Commitee Approved Appraisal Price", MsgBoxStyle.Information)
                txtAppraisalPrice.Focus()
                Exit Sub
            End If

            If Mid(lblConNo.Text, 1, 2) <> "M." And CmbCollReq.SelectedValue = "01" Then
                MsgBox("Please Insert The Contract No. With Corrected Collateral Acceptance Method ", MsgBoxStyle.Information)
                CmbCollReq.Focus()
                Exit Sub
            End If

            If Mid(lblConNo.Text, 1, 3) <> "RP." And CmbCollReq.SelectedValue = "02" Then
                MsgBox("Please Insert The Contract No. With Corrected Collateral Acceptance Method ", MsgBoxStyle.Information)
                CmbCollReq.Focus()
                Exit Sub
            End If

            If Mid(lblConNo.Text, 1, 3) <> "HP." And CmbCollReq.SelectedValue = "03" Then
                MsgBox("Please Insert The Contract No. With Corrected Collateral Acceptance Method ", MsgBoxStyle.Information)
                CmbCollReq.Focus()
                Exit Sub
            End If

            If Mid(lblConNo.Text, 1, 2) <> "M." And CmbCollReq.SelectedValue = "04" Then
                MsgBox("Please Select the Correct Collateral Acceptance Method ", MsgBoxStyle.Information)
                CmbCollReq.Focus()
                Exit Sub
            End If
        End If

        If CmbCollReq.SelectedValue = "02" Then

            If Trim(MaskFirstPay.Checked) = False Then
                MsgBox("Please Select the First Pay Date", MsgBoxStyle.Information)
                MaskFirstPay.Focus()
                Exit Sub
            End If
        End If

        If MsgBox("Confirm Approve?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim timeStart As String = ""
        Dim timeSign As String = ""
        Dim timeExp As String = ""
        Dim timeFirstPay As String = ""
        Dim timeApp As String = ""
        Dim timeFinishDate As String = ""
        Dim cConstats As String = ""
        Dim cAppStats As String = ""
        Dim cStatus As String = ""

        If FindId = "PRINT" Then
            cStatus = "P"
        ElseIf FindId = "SIGNcontract" Then
            cStatus = "C"
        End If

        If MaskStart.Checked = True Then
            timeStart = MaskStart.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskSign.Checked = True Then
            timeSign = MaskSign.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskExpiry.Checked = True Then
            timeExp = MaskExpiry.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskFirstPay.Checked = True Then
            timeFirstPay = MaskFirstPay.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskAppDate.Checked = True Then
            timeApp = MaskAppDate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskFinishInt.Checked = True Then
            timeFinishDate = MaskFinishInt.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim CardSeq As Integer = 0
        Dim cUpdate As String = ""
        cUpdate = GetSaveDate()
        ' check save from constatus if constatus = w update constatus = a
        Try
            BeginTran()

            cSql = "select * from pAppContract where AppID ='" & lblAppID.Text & "'"
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cConstats = dt2.Rows(0).Item("ConStatus")
                'cAppStats = dt2.Rows(0).Item("AppStatus")
            End If

            cSql = "update pAppcontract_Detail set EmailMsg='" & ChkNull(txtEmail.Text) & "',CommiteeDate='" & Trim(txtAppraisalDate.Text) & "'," _
                  & "CommiteePrice='" & ChkNumber(txtAppraisalPrice.Text) & "' where AppID='" & Trim(lblAppID.Text) & "' "
            GetExecuteNonQueryTran(cSql)

            If FindId = "PRINT" Then
                If cConstats = "W" Then
                    cSql = "update pAppContract set StartDate=" & IIf(timeStart = "", "null", "'" & timeStart & "'") & ",ExpiryDate=" & IIf(timeExp = "", "null", "'" & timeExp & "'") & "," _
                          & "TermSheetCreDate=" & IIf(timeFinishDate = "", "null", "'" & timeFinishDate & "'") & "," _
                          & "FirstPayDate=" & IIf(timeFirstPay = "", "null", "'" & timeFirstPay & "'") & ",AppDate=" & IIf(timeApp = "", "null", "'" & timeApp & "'") & "" _
                          & ",PenaltyRate='" & ChkNumber(txtPenalty.Text) & "'" _
                          & " where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)
                ElseIf cConstats <> "W" Then
                    cSql = "update pAppContract set StartDate=" & IIf(timeStart = "", "null", "'" & timeStart & "'") & ",ExpiryDate=" & IIf(timeExp = "", "null", "'" & timeExp & "'") & "," _
                          & "TermSheetCreDate=" & IIf(timeFinishDate = "", "null", "'" & timeFinishDate & "'") & "," _
                          & "FirstPayDate=" & IIf(timeFirstPay = "", "null", "'" & timeFirstPay & "'") & ",AppDate=" & IIf(timeApp = "", "null", "'" & timeApp & "'") & "" _
                          & ",AppStatus='" & Trim(cStatus) & "',PenaltyRate ='" & (ChkNumber(txtPenalty.Text)) & "'" _
                          & " where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)
                End If
            ElseIf FindId = "SIGNcontract" Then
                If cConstats = "W" Then
                    cSql = "update pAppContract set ConSignDate=" & IIf(timeSign = "", "null", "'" & timeSign & "'") & ",FirstPayDate=" & IIf(timeFirstPay = "", "null", "'" & timeFirstPay & "'") & "," _
                            & "TermSheetCreDate=" & IIf(timeFinishDate = "", "null", "'" & timeFinishDate & "'") & "," _
                            & "StartDate=" & IIf(timeStart = "", "null", "'" & timeStart & "'") & ",ExpiryDate=" & IIf(timeExp = "", "null", "'" & timeExp & "'") & "," _
                            & "AppDate=" & IIf(timeApp = "", "null", "'" & timeApp & "'") & "," _
                            & "ConStatus='S',PenaltyRate ='" & (ChkNumber(txtPenalty.Text)) & "' " _
                            & " where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)
                ElseIf cConstats = "X" Then
                    cSql = "update pAppContract set ConSignDate=" & IIf(timeSign = "", "null", "'" & timeSign & "'") & ",FirstPayDate=" & IIf(timeFirstPay = "", "null", "'" & timeFirstPay & "'") & "," _
                           & "TermSheetCreDate=" & IIf(timeFinishDate = "", "null", "'" & timeFinishDate & "'") & "," _
                           & "StartDate=" & IIf(timeStart = "", "null", "'" & timeStart & "'") & ",ExpiryDate=" & IIf(timeExp = "", "null", "'" & timeExp & "'") & "," _
                           & "AppDate=" & IIf(timeApp = "", "null", "'" & timeApp & "'") & "," _
                           & "ConStatus='S',AppStatus='D',PenaltyRate ='" & (ChkNumber(txtPenalty.Text)) & "' " _
                           & " where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)
                ElseIf cConstats = "V" Then
                    cSql = "update pAppContract set ConSignDate=" & IIf(timeSign = "", "null", "'" & timeSign & "'") & ",FirstPayDate=" & IIf(timeFirstPay = "", "null", "'" & timeFirstPay & "'") & "," _
                           & "TermSheetCreDate=" & IIf(timeFinishDate = "", "null", "'" & timeFinishDate & "'") & "," _
                           & "StartDate=" & IIf(timeStart = "", "null", "'" & timeStart & "'") & ",ExpiryDate=" & IIf(timeExp = "", "null", "'" & timeExp & "'") & "," _
                           & "AppDate=" & IIf(timeApp = "", "null", "'" & timeApp & "'") & "," _
                           & "ConStatus='S',AppStatus='C',PenaltyRate ='" & (ChkNumber(txtPenalty.Text)) & "' " _
                           & " where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)
                ElseIf cConstats <> "W" And cConstats <> "X" And cConstats <> "V" Then
                    cSql = "update pAppContract set ConSignDate=" & IIf(timeSign = "", "null", "'" & timeSign & "'") & ",FirstPayDate=" & IIf(timeFirstPay = "", "null", "'" & timeFirstPay & "'") & "," _
                         & "TermSheetCreDate=" & IIf(timeFinishDate = "", "null", "'" & timeFinishDate & "'") & "," _
                         & "StartDate=" & IIf(timeStart = "", "null", "'" & timeStart & "'") & ",ExpiryDate=" & IIf(timeExp = "", "null", "'" & timeExp & "'") & "," _
                         & "AppDate=" & IIf(timeApp = "", "null", "'" & timeApp & "'") & "," _
                         & "ConStatus='S',AppStatus='" & Trim(cStatus) & "',PenaltyRate ='" & (ChkNumber(txtPenalty.Text)) & "'" _
                         & " where AppID='" & Trim(lblAppID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)
                End If

                cSql = "select max(SeqNo) as Seq from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "'"
                dt2 = GetExecuteDataTable1(cSql)

                If dt2.Rows.Count > 0 Then CardSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))

                Dim xDesc As String = ""
                Dim xEventDate As String = ""
                xEventDate = Replace(timeSign, "/", "")

                CardSeq = CardSeq + 1
                cSql = "insert into pAppCardEvent (AppID ,ConID, SeqNo, EventDate, EventName,UserDate,UserBy) values ('" _
                        & Trim(lblAppID.Text) & "','" & Trim(lblConNo.Text) & "'," & CardSeq & ",'" & xEventDate & "','Complete Contract','" _
                        & Trim(cUpdate) & "','" & Trim(cUserID) & "')"
                GetExecuteNonQueryTran(cSql)

                btnConfirm.Enabled = False
            End If

            CommitTran()
            MsgBox("Confirm Completed", MsgBoxStyle.Information)
            btnConfirm.Enabled = False
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub CmdRefresh_Click(sender As Object, e As EventArgs) Handles CmdRefresh.Click
        ShowSelectList()
    End Sub

    Private Sub btnPrintTerm_Click(sender As Object, e As EventArgs)

        If Trim(lblAppID.Text) = "" Then
            MsgBox("Plaese Save To Get AppID First Before Print", MsgBoxStyle.Information)
            btnSave.Focus()
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""
        Dim rptName As String = ""
        Dim chkBorrow As String = ""

        If DgvCoBorrow.Rows.Count > 0 Then
            chkBorrow = "Y"
        Else
            chkBorrow = "N"
        End If
        rptName = "rptTermSheet.rpt"
        '  rptName = "rpt1.rpt"
        rptCond = "{pAppTermSheet.AppID}='" & lblAppID.Text & "' and {pAppTermSheet.SeqNo} > 0 "
        'contract termsheet view_cus
        frmReport.PrintTermBorrow(rptName, rptCond, chkBorrow)
        frmReport.ShowDialog()

        Me.Cursor = Cursors.Default

    End Sub

    Private Sub txtIntPeAmt_LostFocus(sender As Object, e As EventArgs) Handles txtIntPeAmt.LostFocus
        If ChkNumber(txtIntPeAmt.Text) > ChkNumber(txtAppAmount.Text) Then
            MsgBox("Please Do Not Insert Period Amount More Than Loan Amount", MsgBoxStyle.Information)
            txtIntPeAmt.Focus()
            txtIntPeAmt.Text = ""
        Else
            txtIntPeAmt.Text = ShowNumber(ChkNumber(txtIntPeAmt.Text), 2)
        End If
        'txtPeAmount.Text = ShowNumber(ChkNumber(txtPeAmount.Text), 2)
    End Sub

    Private Sub dgvSelectColl_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSelectColl.CellDoubleClick

        If dgvSelectColl.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If

        Dim dtc As New DataTable
        With dgvSelectColl.CurrentRow
            'txtCollcus.Text = .Cells(0).Value.ToString
            'txtCollcus.Focus()   'msgbox ไม่ต้องจดจำนอง
            'TabMain.SelectedIndex = 0
            'TabContract01.Enabled = True
            txtAsPrice.Text = ""
            txtCollNo.Text = ChkNull(.Cells(0).Value.ToString)
            txtAsBalance.Text = ChkNull(.Cells(1).Value.ToString)
            txtCollTypeID.Text = ChkNull(.Cells(3).Value.ToString)
            If txtCollTypeID.Text <> "" Then
                If txtCollTypeID.Text = "L" Then
                    txtCollType.Text = "ที่ดิน"
                ElseIf txtCollTypeID.Text = "C" Then
                    txtCollType.Text = "คอนโด"
                End If
            End If
            If IsDBNull(.Cells(4).Value.ToString) Then
                rbCoMain.Checked = False
                rbCollSubMain.Checked = False
            ElseIf .Cells(4).Value.ToString = 1 Then
                rbCoMain.Checked = True
            ElseIf .Cells(4).Value.ToString = 2 Then
                rbCollSubMain.Checked = True
            End If
            cmbMortType.Text = ChkNull(.Cells(6).Value.ToString)
            txtCombineAmt.Text = ChkNull(.Cells(7).Value.ToString)
            lblRefNo.Text = ChkNull(.Cells(8).Value.ToString)
            If IsDBNull(.Cells(9).Value.ToString) Then
                chkAddSec.Checked = False
            ElseIf .Cells(9).Value.ToString = "Y" Then
                chkAddSec.Checked = True
            Else
                chkAddSec.Checked = False
            End If

        End With

        ClearCollMain()
        ClearCland()
        ClearCondo()
        ClearOther()
        ClearSubOther()

        ''colltype 1001 = Land 1003 = condo else = other

        If dgvSelectColl.CurrentRow.Cells(3).Value = "L" Then

            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)

                If IsDBNull(dtc.Rows(0).Item("CollType")) Then
                    CmbCollType.SelectedIndex = -1
                Else
                    CmbCollType.SelectedValue = (dtc.Rows(0).Item("CollType"))
                End If
                If IsDBNull(dtc.Rows(0).Item("CollRightDoc")) Then
                    CmbCollPaper.SelectedIndex = -1
                Else
                    CmbCollPaper.SelectedValue = (dtc.Rows(0).Item("CollRightDoc"))
                End If

                txtCollValue.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("CollValue").ToString))
            End If


            cSql = "select * from pCollatLand where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)
                txtLdeedNo.Text = ChkNull(dtc.Rows(0).Item("DeedNo").ToString)
                txtRawang.Text = ChkNull(dtc.Rows(0).Item("Rawang").ToString)
                txtLandNo.Text = ChkNull(dtc.Rows(0).Item("LandNo").ToString)
                txtSurvey.Text = ChkNull(dtc.Rows(0).Item("SurveyPage").ToString)
                txtBook.Text = ChkNull(dtc.Rows(0).Item("BookNo").ToString)
                txtPage.Text = ChkNull(dtc.Rows(0).Item("PageNo").ToString)
                txtMoo.Text = ChkNull(dtc.Rows(0).Item("Moo").ToString)
                txtRoad.Text = ChkNull(dtc.Rows(0).Item("Road").ToString)

                txtProv1.Text = ChkNull(dtc.Rows(0).Item("Province").ToString)
                If IsDBNull(dtc.Rows(0).Item("ProvinceName")) Then
                    txtProvName1.Text = ""
                Else
                    txtProvName1.Text = (dtc.Rows(0).Item("ProvinceName"))
                End If

                txtAum1.Text = ChkNull(dtc.Rows(0).Item("Aumphur").ToString)
                If IsDBNull(dtc.Rows(0).Item("AumphurName")) Then
                    txtAumName1.Text = ""
                Else
                    txtAumName1.Text = (dtc.Rows(0).Item("AumphurName"))
                End If

                txtTum1.Text = ChkNull(dtc.Rows(0).Item("Tambol").ToString)
                If IsDBNull(dtc.Rows(0).Item("TambolName")) Then
                    txtTumName1.Text = ""
                Else
                    txtTumName1.Text = (dtc.Rows(0).Item("TambolName"))
                End If

                txtArea.Text = ChkNull(dtc.Rows(0).Item("Rai").ToString)
                txtNgan.Text = ChkNull(dtc.Rows(0).Item("Ngan").ToString)
                txtWa.Text = ChkNull(dtc.Rows(0).Item("Wah").ToString)
                txtTotal.Text = ChkNull(dtc.Rows(0).Item("TotalWah").ToString)
            End If
            TabInput.SelectedIndex = 0
        ElseIf dgvSelectColl.CurrentRow.Cells(3).Value = "C" Then
            ''ShowCondo
            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "

            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)

                If IsDBNull(dtc.Rows(0).Item("CollType")) Then
                    CmbCollType.SelectedIndex = -1
                Else
                    CmbCollType.SelectedValue = (dtc.Rows(0).Item("CollType"))
                End If
                If IsDBNull(dtc.Rows(0).Item("CollRightDoc")) Then
                    CmbCollPaper.SelectedIndex = -1
                Else
                    CmbCollPaper.SelectedValue = (dtc.Rows(0).Item("CollRightDoc"))
                End If

                txtCollValue.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("CollValue").ToString))
            End If

            cSql = "select * from pCollatCondo Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)
                txtCdeedNo.Text = ChkNull(dtc.Rows(0).Item("DeedNo").ToString)
                txtCroad.Text = ChkNull(dtc.Rows(0).Item("Road").ToString)

                txtProv2.Text = ChkNull(dtc.Rows(0).Item("Province").ToString)
                If IsDBNull(dtc.Rows(0).Item("ProvinceName")) Then
                    txtProvName2.Text = ""
                Else
                    txtProvName2.Text = (dtc.Rows(0).Item("ProvinceName"))
                End If

                txtAum2.Text = ChkNull(dtc.Rows(0).Item("Aumphur").ToString)
                If IsDBNull(dtc.Rows(0).Item("AumphurName")) Then
                    txtAumName2.Text = ""
                Else
                    txtAumName2.Text = (dtc.Rows(0).Item("AumphurName"))
                End If

                txtTum2.Text = ChkNull(dtc.Rows(0).Item("Tambol").ToString)
                If IsDBNull(dtc.Rows(0).Item("TambolName")) Then
                    txtTumName2.Text = ""
                Else
                    txtTumName2.Text = (dtc.Rows(0).Item("TambolName"))
                End If

                txtCArea.Text = ChkNull(dtc.Rows(0).Item("Rai").ToString)
                txtCngan.Text = ChkNull(dtc.Rows(0).Item("Ngan").ToString)
                txtCwa.Text = ChkNull(dtc.Rows(0).Item("Wah").ToString)
                txtCtotal.Text = ChkNull(dtc.Rows(0).Item("TotalWah").ToString)
                txtCname.Text = ChkNull(dtc.Rows(0).Item("CondoName").ToString)
                txtCbuildNo.Text = ChkNull(dtc.Rows(0).Item("BuildNo").ToString)
                txtClegalNo.Text = ChkNull(dtc.Rows(0).Item("EntityNo").ToString)
                txtCregNo.Text = ChkNull(dtc.Rows(0).Item("RegistNo").ToString)
                txtCroomNo.Text = ChkNull(dtc.Rows(0).Item("RoomNo").ToString)
                txtCfloor.Text = ChkNull(dtc.Rows(0).Item("FloorNo").ToString)
                txtCareaMetre.Text = ChkNull(dtc.Rows(0).Item("Area").ToString)
                txtCasset.Text = ChkNull(dtc.Rows(0).Item("OtherAsset").ToString)
            End If
            TabInput.SelectedIndex = 1
        Else

            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)

                If IsDBNull(dtc.Rows(0).Item("CollType")) Then
                    CmbCollType.SelectedIndex = -1
                Else
                    CmbCollType.SelectedValue = (dtc.Rows(0).Item("CollType"))
                End If
                If IsDBNull(dtc.Rows(0).Item("CollRightDoc")) Then
                    CmbCollPaper.SelectedIndex = -1
                Else
                    CmbCollPaper.SelectedValue = (dtc.Rows(0).Item("CollRightDoc"))
                End If

                txtCollValue.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("CollValue").ToString))
            End If

            cSql = "select * from pCollatOther Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)
                txtCoRefNo.Text = ChkNull(dtc.Rows(0).Item("CollRefNo").ToString)
                txtCoDetail.Text = ChkNull(dtc.Rows(0).Item("CollDetail").ToString)
                txtCoValue.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("CollValue").ToString))

                If IsDBNull(dtc.Rows(0).Item("StockType")) Then
                    rbMarket.Checked = False
                    rbNonMarket.Checked = False
                ElseIf dtc.Rows(0).Item("StockType") = "M" Then
                    rbMarket.Checked = True
                ElseIf dtc.Rows(0).Item("StockType") = "N" Then
                    rbNonMarket.Checked = True
                End If

                txtCompName.Text = ChkNull(dtc.Rows(0).Item("ComPName").ToString)
                txtNoStock.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("NumberOfStock").ToString))
                txtParVal.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("ParValue").ToString))
                txtPerOfStock.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("PerOfStock").ToString))
            End If
            TabInput.SelectedIndex = 2
        End If
    End Sub

    Private Sub CmbCollReq_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbCollReq.SelectedIndexChanged
        If CmbCollReq.SelectedIndex = 4 Then
            ChkMaincon.Checked = False
            PnSubAndMain.Visible = True
            CmbDrawType.SelectedIndex = 1
        Else
            ChkMaincon.Checked = True
            PnSubAndMain.Visible = False
            CmbDrawType.SelectedIndex = -1
        End If
    End Sub

    Private Sub SaveVersion()
        Dim cSeq As Integer = 0
        Dim NewcSeq As Integer = 0

        Try
            BeginTran()
            'delete
            cSql = "Delete Temp_TermSheet where AppID='" & Trim(lblAppID.Text) & "' "
            GetExecuteNonQuery(cSql)

            'insert to temp
            cSql = "insert into Temp_TermSheet  Select * from pAppTermSheet where AppID='" & Trim(lblAppID.Text) & "' and Version='0' "
            GetExecuteNonQueryTran(cSql)

            'MaxSeq + 1 ตัวเดัยวพอเพราะที่เหลือมีค่าเท่ากัน
            cSql = "select MAX(Version) as Version from pAppTermSheet where AppID='" & Trim(lblAppID.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                NewcSeq = IIf(IsDBNull(dt1.Rows(0).Item("Version")), 0, dt1.Rows(0).Item("Version"))
                NewcSeq = NewcSeq + 1
            Else
                NewcSeq = 0
            End If

            If NewcSeq <> 0 Then
                cSql = "update Temp_TermSheet set Version='" & NewcSeq & "' where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)

                cSql = "insert into pAppTermSheet  select * from Temp_TermSheet where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)

            End If
            CommitTran()

        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub BtnInsertDraw_Click(sender As Object, e As EventArgs) Handles BtnInsertDraw.Click

        If Trim(txtSeqNo.Text) = "" Then
            MsgBox("Please Insert Seq No.", MsgBoxStyle.Information)
            txtSeqNo.Focus()
            Exit Sub
        End If

        If Trim(txtDrawAmt.Text) = "" Then
            MsgBox("Please Insert DrawDown Amount", MsgBoxStyle.Information)
            txtDrawAmt.Focus()
            Exit Sub
        End If

        Dim sum3 As Integer = 0
        Dim sum4 As Integer = 0
        Dim cDrawDate As String = ""

        If MaskDraw.Checked = True Then

            cDrawDate = DateToGrid(MaskDraw.Value)

        End If

        Dim sum As Integer = ChkNumber(txtMaxDraw.Text)

        sum = sum + txtDrawAmt.Text

        If sum > txtAppAmount.Text Then
            'sum = sum - txtDrawAmt.Text
            'txtMaxDraw.Text = ChkNumber(sum)
            MsgBox("Please Do Not Insert Total DrawAmount More Than Loan Amount", MsgBoxStyle.Information)
            txtSeqNo.Text = ""
            txtDrawAmt.Text = ""
            MaskDraw.Text = ""
            Exit Sub
        End If

        With DgvDraw
            For i As Integer = 0 To .Rows.Count() - 1

                If .Rows(i).Cells(0).Value = txtSeqNo.Text Then
                    .Rows.RemoveAt(i)
                    Exit For

                End If

            Next i

            sum4 = 0
            For i As Integer = 0 To .Rows.Count() - 1
                sum4 = sum4 + ChkNumber(DgvDraw.Rows(i).Cells(2).Value())
            Next i

            .Rows.Add(txtSeqNo.Text, cDrawDate, txtDrawAmt.Text, sum4)

            For i As Integer = 0 To .Rows.Count() - 1
                sum3 = sum3 + ChkNumber(DgvDraw.Rows(i).Cells(2).Value())
            Next i
            .Sort(DgvDraw.Columns(0), System.ComponentModel.ListSortDirection.Ascending)

            Dim cPrevAmt As Double = 0

            For i As Integer = 0 To .Rows.Count() - 1

                If i = 0 Then
                    DgvDraw.Rows(i).Cells(3).Value() = 0

                Else
                    DgvDraw.Rows(i).Cells(3).Value() = cPrevAmt
                End If
                cPrevAmt = ChkNull(DgvDraw.Rows(i).Cells(2).Value()) + ChkNull(DgvDraw.Rows(i).Cells(3).Value())

            Next i

        End With
        txtSeqNo.Text = ""
        txtDrawAmt.Text = ""
        txtMaxDraw.Text = ShowNumber(sum3)
        'If txtSeqNo.Text = 1 Then
        '    DgvDraw.Rows(DgvDraw.Rows.Count - 1).Cells(3).Value = txtPreDraw.Text
        '    Exit For
        'Else
        '    txtPreDraw.Text = ShowNumber(sum4)
        '    Exit For
        'End If
        txtPreDraw.Text = ShowNumber(DgvDraw.Rows(DgvDraw.Rows.Count - 1).Cells(3).Value)
        MaskDraw.Text = ""

    End Sub

    Private Sub DgvDraw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDraw.CellContentClick
        If DgvDraw.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 And e.ColumnIndex = 4 Then
            Exit Sub
        End If

        If e.ColumnIndex = 4 Then
            If MsgBox("Confirm to Delete?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
            'Dim minus1 As String = ""
            'Dim bal As String = ""

            'minus1 = ChkNumber(DgvDraw.CurrentRow.Cells(2).Value())
            'bal = ChkNumber(txtPreDraw.Text) - minus1
            'amo = txtTAmount.Text - minus2

            Dim sum1 As String = ""
            Dim sum2 As String = ""
            Dim cPrevAmt As Double = 0
            DgvDraw.Rows.RemoveAt(e.RowIndex)

            With DgvDraw

                sum1 = 0
                For i As Integer = 0 To .Rows.Count() - 2
                    sum1 = ChkNumber(sum1) + ChkNumber(DgvDraw.Rows(i).Cells(2).Value())
                Next i

                For i As Integer = 0 To .Rows.Count() - 1
                    sum2 = ChkNumber(sum2) + ChkNumber(DgvDraw.Rows(i).Cells(2).Value())
                Next i
                .Sort(DgvDraw.Columns(0), System.ComponentModel.ListSortDirection.Ascending)

                For i As Integer = 0 To .Rows.Count() - 1

                    If i = 0 Then
                        DgvDraw.Rows(i).Cells(3).Value() = 0

                    Else
                        DgvDraw.Rows(i).Cells(3).Value() = cPrevAmt
                    End If
                    cPrevAmt = ChkNull(DgvDraw.Rows(i).Cells(2).Value()) + ChkNull(DgvDraw.Rows(i).Cells(3).Value())

                Next i
            End With
            txtSeqNo.Text = ""
            txtDrawAmt.Text = ""
            txtMaxDraw.Text = ShowNumber(sum2)
            txtPreDraw.Text = ShowNumber(sum1)
            MaskDraw.Text = ""

        End If
    End Sub

    Private Sub DgvDraw_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDraw.CellDoubleClick

        If DgvDraw.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If

        With DgvDraw.CurrentRow

            txtSeqNo.Text = ChkNull(.Cells(0).Value.ToString)
            If .Cells(1).Value.ToString = "" Then
                MaskDraw.Text = ""
            Else
                MaskDraw.Text = GridReadDate(.Cells(1).Value.ToString)
            End If

            txtDrawAmt.Text = ChkNull(.Cells(2).Value.ToString)
        End With
    End Sub

    Private Sub txtDrawAmt_LostFocus(sender As Object, e As EventArgs) Handles txtDrawAmt.LostFocus
        txtDrawAmt.Text = ShowNumber(ChkNumber(txtDrawAmt.Text), 2)
    End Sub

    Private Sub BtnPrintApply_Click(sender As Object, e As EventArgs)
        Me.Cursor = Cursors.WaitCursor
        pnlReport.Visible = False
        cSql = "{pAppPayCalculate.AppID}='" & lblAppID.Text & "'"

        frmReport.PrintReport2("rptApplyInt.rpt", cSql)
        Me.Cursor = Cursors.Default
        frmReport.ShowDialog()
    End Sub

    Private Sub BtnPrintViewCon_Click(sender As Object, e As EventArgs)
        Me.Cursor = Cursors.WaitCursor
        cSql = "select * from View_ContractInterest where ConID='" & lblConNo.Text & "'"
        'cSql = "select * from View_ContractInterest"
        Dim pType As String = ""
        pType = "CONINT"
        Dim cFrm As New frmrpLoanIntTable
        If lblConNo.Text <> "" Then
            cFrm.PrintReportRDLC(cSql, pType)
        End If
        Me.Cursor = Cursors.Default
        cFrm.ShowDialog()
    End Sub


    Private Sub BtnGenPayPeriod_Click(sender As Object, e As EventArgs) Handles BtnGenPayPeriod.Click
        Dim TmpInt As Double = 0
        Dim TmpPay As Double = 0
        Dim TmpA As Double = 0
        Dim TmpB As Double = 0
        Dim TmpC As Double = 0
        Dim TmpD As Double = 0
        Dim TmpP As Integer = 0

        If CDec(ChkNumber(txtIntRate.Text)) = 0 Then MsgBox("Please insert data for Calculate", MsgBoxStyle.Information) : Exit Sub
        If CmbPayType2.SelectedIndex = 1 Then
            TmpInt = CDec(ChkNumber(txtIntRate.Text)) / (12 * 100)
            TmpPay = Math.Round(CDec(ChkNumber(txtAppAmount.Text)) * TmpInt, 2)
            txtIntPeAmt.Text = Format(TmpPay, "#,##0.00")
        Else
            If CDec(ChkNumber(txtMinNo.Text)) = 0 Then
                TmpP = CDec(ChkNumber(txtPeriod.Text))
            Else
                TmpP = CDec(ChkNumber(txtPeriod.Text)) - CDec(ChkNumber(txtMinNo.Text)) + 1
            End If

            TmpInt = CDec(ChkNumber(txtIntRate.Text)) / (12 * 100)
            TmpA = (1 + TmpInt) ^ TmpP
            TmpB = 1 / TmpA
            TmpC = 1 - TmpB
            TmpD = TmpC / TmpInt
            TmpPay = Math.Round(CDec(ChkNumber(txtAppAmount.Text)) / TmpD, 2)
            txtIntPeAmt.Text = Format(TmpPay, "#,##0.00")
        End If

    End Sub
    'xdd
    Private Sub CmbPayType_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbPayType.SelectedValueChanged
        'CmbPayType2.SelectedIndex = CmbPayType.SelectedIndex
    End Sub

    Private Sub btnPicture_Click(sender As Object, e As EventArgs) Handles btnPicture.Click
        opfPath = ""
        opf.FileName = ""
        opf.Title = "Please Select Image"
        opf.Filter = "Choose Image(*.jpg;*.png;*.gif;*.pdf;*.doc;*.docx;*.xlsx;|*.jpg;*.png;*.gif;*.pdf;*.doc;*.docx;*.xlsx;)"

        If opf.ShowDialog() = DialogResult.OK Then
            opfPath = opf.FileName
            opfName = opf.SafeFileName

            If Len(opfName) > 140 Then
                MessageBox.Show("File name for Image cannot more than 150 alphabet." & vbCrLf & vbCrLf & opfName, "Please Correct", 0, MessageBoxIcon.Error)
                btnPicture.Focus()
                txtPicID.Text = ""
                txtPicName.Text = ""
                Exit Sub
            End If

            If InStr(opfName, ".pdf") <> 0 Then
                Process.Start(opfPath)
                PictureBox1.Image = Nothing
                'Dim g As Graphics = PictureBox1.CreateGraphics()
                'g.DrawString("PDF FILE", New Font("Arial", 20), Brushes.Red, x:=200, y:=200)
                ''x:=158.5, y:=183.5
            ElseIf InStr(opfName, ".doc") <> 0 Or InStr(opfName, ".docx") <> 0 Or InStr(opfName, ".xlsx") <> 0 Then
                Process.Start(opfPath)
                PictureBox1.Image = Nothing
            Else
                PictureBox1.Image = Image.FromFile(opfPath)
            End If
        End If
        Dim pcname As String = opfPath
        Do While True
            pcname = Mid(pcname, InStr(pcname, "\") + 1)
            If InStr(pcname, "\") = 0 Then Exit Do
        Loop
        txtPicName.Text = pcname
        txtPicID.Text = opf.FileName

    End Sub

    Private Sub btnClearPic_Click(sender As Object, e As EventArgs) Handles btnClearPic.Click
        txtPicID.Text = ""
        txtPicDesc.Text = ""
        txtGLink.Text = ""
        txtPicName.Text = ""
        txtPicPurpose.Text = ""
        PictureBox1.Image = Nothing
    End Sub

    Private Sub btnAddPic_Click(sender As Object, e As EventArgs) Handles btnAddPic.Click
        If txtPicID.Text = "" Then
            MsgBox("Please Select the Picture.", MsgBoxStyle.Information)
            btnPicture.Focus()
            Exit Sub
        End If

        With dgvPicture
            For i As Integer = 0 To .Rows.Count() - 1

                If .Rows(i).Cells(0).Value = txtPicID.Text Then
                    .Rows.RemoveAt(i)
                    Exit For
                End If
            Next i
            .Rows.Add(txtPicID.Text, txtPicName.Text, txtPicDesc.Text, txtGLink.Text, txtPicPurpose.Text, PictureBox1.Image)

            'CmbActype.Text
            'LbRelation.Text
        End With

        txtPicID.Text = ""
        txtPicDesc.Text = ""
        txtPicName.Text = ""
        txtPicPurpose.Text = ""
        txtGLink.Text = ""
        PictureBox1.Image = Nothing
    End Sub

    Private Sub dgvPicture_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvPicture.CellMouseDoubleClick

        If dgvPicture.Rows.Count = 0 Then
            Exit Sub
        End If

        With dgvPicture.CurrentRow

            txtPicID.Text = .Cells(0).Value.ToString
            txtPicName.Text = .Cells(1).Value.ToString
            txtPicDesc.Text = .Cells(2).Value.ToString
            txtGLink.Text = .Cells(3).Value.ToString
            txtPicPurpose.Text = .Cells(4).Value.ToString
            If InStr(txtPicName.Text, ".pdf") <> 0 Then
                Process.Start(txtPicID.Text)
                PictureBox1.Image = Nothing
            ElseIf InStr(txtPicName.Text, ".doc") <> 0 Or InStr(txtPicName.Text, ".docx") <> 0 Or InStr(txtPicName.Text, ".xlsx") <> 0 Then
                Process.Start(txtPicID.Text)
                PictureBox1.Image = Nothing
            Else
                PictureBox1.ImageLocation = .Cells(0).Value.ToString
            End If

        End With

    End Sub

    Private Sub dgvPicture_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPicture.CellContentClick

        If dgvPicture.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 And e.ColumnIndex = 5 Then
            Exit Sub
        End If

        If e.ColumnIndex = 5 Then
            dgvPicture.Rows.RemoveAt(e.RowIndex)
            txtPicID.Text = ""
            txtPicDesc.Text = ""
            txtGLink.Text = ""
            txtPicPurpose.Text = ""
            txtPicName.Text = ""
            PictureBox1.Image = Nothing
        End If
    End Sub

    Private Sub ReleaseObject(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub

    Private Sub ExcelExtend2()
        Dim cSource As String = ""
        Dim wk_text As String = ""
        Dim cFileName As String = ""
        Dim TypeGen As String = ""

        TypeGen = ".csv" '.csv = excel .txt = textfile
        cFileName = "\Loan\AppEntry\" & lblAppID.Text & " ตารางการชำระเงินด้วยเช็ค" & TypeGen

        ' Dim sw As New StreamWriter(cSource, False, Encoding.GetEncoding("windows-874"))
        cSource = cPathDoc & cFileName
        If File.Exists(cSource) Then
            File.Delete((cSource))
        End If

        Dim se As System.IO.StreamWriter

        Try
            se = My.Computer.FileSystem.OpenTextFileWriter(cSource, False, System.Text.Encoding.GetEncoding(874))

            wk_text = "ฉบับที่,ธนาคาร,เช็คเลขที่,วันที่หน้าเช็ค,จำนวนเงิน (บาท) "
            se.WriteLine(wk_text)

            cSql = "select PaidSeq,BankCode,AccountNo,PaidDate,PaidAmt " _
                               & "From pAppDrawpaid where AppID = '" & lblAppID.Text & "' and PaidBy='1 Cheque' order by Paidseq  "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dt1.Rows.Count - 1
                wk_text = ""
                For j = 0 To 4
                    wk_text = wk_text & "," & dt1.Rows(i).Item(j)
                Next
                wk_text = Mid(wk_text, 2)
                se.WriteLine(wk_text)
            Next

            se.Flush()
            se.Close()
            dt1.Dispose()
            MsgBox("Export Completed", MsgBoxStyle.Information)
            Process.Start(cSource)

        Catch ex As Exception
            If se IsNot Nothing Then
                se.Flush()
                se.Close()
            End If
        End Try

    End Sub

    Private Sub ExportExcel()
        Dim FileNameTemp As String = ""
        Dim FileName As String = ""
        Dim cSourceTemp As String = ""
        Dim cSource As String = ""
        Dim cBankName As String = ""
        Dim cAppID As String = ""
        Dim cCollType As String = ""
        cAppID = lblAppID.Text

        Dim xlApp As Excel.Application
        Dim xlWorkBook As Excel.Workbook
        Dim xlWorkSheet As Excel.Worksheet
        Try
            '-----เครียมไฟล์ tempate ---------------
            FileNameTemp = "Tempตารางเช่าซื้อ.xls"
            FileName = lblAppID.Text & " ตารางเช่าซื้อ.xls"
            'FileName = cAppID & "IntTable.xls"
            cSourceTemp = cPathDoc & "\Loan\Form\" & FileNameTemp

            Dim pFileName As String = lblAppID.Text
            Dim oppathsave As String = ""
            Dim cDesPath As String = ""
            Dim SaveDesPath As String = ""
            Dim SaveDesTemp As String = ""

            oppathsave = "\Loan\AppEntry\" & pFileName & "\"
            cDesPath = cPathDoc & oppathsave
            SaveDesPath = cDesPath & FileName
            SaveDesTemp = cDesPath & " " & FileNameTemp

            Dim NewFile As String = ""
            'Dim NewFileName As String = lblAppID.Text & " 1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
            Dim NewFileName As String = ""
            Dim cTemp As String = "C:\temp\"
            Dim SaveDesPathTemp As String = cTemp & FileName

            'get file name for save db
            NewFile = cDesPath
            If cSourceTemp <> "" Then
                'เช็คกรณีเปลี่ยนรูป
                If cSourceTemp <> NewFile Then
                    SavePathFile(cSourceTemp, oppathsave)
                    SavePathFileTemp(cSourceTemp, SaveDesPathTemp)
                End If
            End If
            '---------ลบไฟล์เก่าก่อน------------
            If File.Exists(SaveDesPath) Then
                File.Delete((SaveDesPath))
            End If
            '-----Copy Template and Rename
            File.Copy(cSourceTemp, SaveDesPath, True)
            '----------------------------

            If File.Exists(SaveDesPath) Then

                xlApp = New Excel.Application
                xlWorkBook = xlApp.Workbooks.Open(SaveDesPath)
                'xlWorkSheet.Name = "PayCal"
                xlWorkSheet = xlWorkBook.Worksheets("ตารางชำระคืนก่อนกำหนด")
                Dim cRow As Integer = 2
                cSql = "select * from pAppPayCalculate where AppID ='" & lblAppID.Text & "' and PaidDate is not null and PaidDate <> ''
                  order by Pno "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                For i = 0 To dt1.Rows.Count - 1
                    xlWorkSheet.Cells(cRow, 1) = dt1.Rows(i).Item("Pno")
                    Dim cnewdate1 As String = ""
                    Dim cHis1 As String = ""
                    If Not IsDBNull(dt1.Rows(i).Item("PaidDate")) Then
                        cnewdate1 = ShowDateTH(cHis1)
                    Else
                        cnewdate1 = ""
                    End If
                    xlWorkSheet.Cells(cRow, 2) = cnewdate1
                    xlWorkSheet.Cells(cRow, 3) = Format(dt1.Rows(i).Item("PayAmt"), "#,##0.00")
                    xlWorkSheet.Cells(cRow, 4) = Format(dt1.Rows(i).Item("Principle"), "#,##0.00")
                    xlWorkSheet.Cells(cRow, 5) = Format(dt1.Rows(i).Item("IntPay"), "#,##0.00")
                    xlWorkSheet.Cells(cRow, 6) = Format(dt1.Rows(i).Item("PrincPay"), "#,##0.00")
                    cRow = cRow + 1
                Next
                dt1.Dispose()

                xlWorkSheet = xlWorkBook.Sheets.Add
                xlWorkSheet.Name = "รายละเอียดทรัพย์สิน"
                xlWorkSheet = xlWorkBook.Worksheets("รายละเอียดทรัพย์สิน")

                cSql = "select * from View_AppCollateral where AppID ='" & lblAppID.Text & "'"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    cCollType = dt1.Rows(0).Item("CollType")
                End If
                dt1.Dispose()
                '-------------------Excel Hearder------------------------
                If cCollType = "C" Then
                    xlWorkSheet.Cells(1, 1) = "'" & "ลำดับ"
                    xlWorkSheet.Cells(1, 2) = "'" & "ห้องชุดเลขที่"
                    xlWorkSheet.Cells(1, 3) = "'" & "ชั้นที่"
                    xlWorkSheet.Cells(1, 4) = "'" & "อาคารเลขที่"
                    xlWorkSheet.Cells(1, 5) = "'" & "ชื่ออาคารชุด"
                    xlWorkSheet.Cells(1, 6) = "'" & "ทะเบียนอาคารชุดเลขที่"
                    xlWorkSheet.Cells(1, 7) = "'" & "เนื้อที่ (ตารางเมตร)"

                    cRow = 2
                    Dim xRow As Integer = 1
                    cSql = "select * from View_AppCollateral where AppID ='" & lblAppID.Text & "'"
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    For i = 0 To dt1.Rows.Count - 1
                        xRow = cRow - 1
                        xlWorkSheet.Cells(cRow, 1) = xRow
                        xlWorkSheet.Cells(cRow, 2) = dt1.Rows(i).Item("RoomNo")
                        xlWorkSheet.Cells(cRow, 3) = dt1.Rows(i).Item("FloorNo")
                        xlWorkSheet.Cells(cRow, 4) = dt1.Rows(i).Item("BuildNo")
                        xlWorkSheet.Cells(cRow, 5) = dt1.Rows(i).Item("CondoName")
                        xlWorkSheet.Cells(cRow, 6) = "'" & dt1.Rows(i).Item("RegistNo")
                        xlWorkSheet.Cells(cRow, 7) = dt1.Rows(i).Item("Area")
                        cRow = cRow + 1
                    Next
                    dt1.Dispose()
                ElseIf cCollType = "L" Then
                    xlWorkSheet.Cells(1, 1) = "'" & "ลำดับ"
                    xlWorkSheet.Cells(1, 2) = "'" & "ระวาง"
                    xlWorkSheet.Cells(1, 3) = "'" & "เลขที่ดิน"
                    xlWorkSheet.Cells(1, 4) = "'" & "หน้าสำรวจ"
                    xlWorkSheet.Cells(1, 5) = "'" & "หน้าที่"
                    xlWorkSheet.Cells(1, 6) = "'" & "ถนน"
                    xlWorkSheet.Cells(1, 7) = "'" & "เนื้อที่ (ตารางวา)"

                    cRow = 2
                    Dim xRow As Integer = 1
                    cSql = "select * from View_AppCollateral where AppID ='" & lblAppID.Text & "'"
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    For i = 0 To dt1.Rows.Count - 1
                        xRow = cRow
                        xlWorkSheet.Cells(cRow, 1) = xRow - 1
                        xlWorkSheet.Cells(cRow, 2) = dt1.Rows(i).Item("Rawang")
                        xlWorkSheet.Cells(cRow, 3) = dt1.Rows(i).Item("LandNo")
                        xlWorkSheet.Cells(cRow, 4) = dt1.Rows(i).Item("SurveyPage")
                        xlWorkSheet.Cells(cRow, 5) = dt1.Rows(i).Item("PageNo")
                        xlWorkSheet.Cells(cRow, 6) = dt1.Rows(i).Item("Road")
                        xlWorkSheet.Cells(cRow, 7) = dt1.Rows(i).Item("TotalWah")
                        cRow = cRow + 1
                    Next
                    dt1.Dispose()

                End If

                xlWorkBook.Close(SaveChanges:=True)
                xlApp.Quit()
                ReleaseObject(xlApp)
                ReleaseObject(xlWorkBook)
                ReleaseObject(xlWorkSheet)
                'MsgBox("Export Completed", MsgBoxStyle.Information)

                SavePathFileTemp(SaveDesPath, SaveDesPathTemp)
                '---------ลบไฟล์Tempเก่าก่อน------------
                If File.Exists(SaveDesTemp) Then
                    File.Delete((SaveDesTemp))
                End If

                Process.Start(SaveDesPathTemp)
            End If

        Catch ex As Exception
            MsgBox(ex.ToString(), MsgBoxStyle.OkOnly)
            ReleaseObject(xlApp)
            ReleaseObject(xlWorkBook)
            ReleaseObject(xlWorkSheet)
            'xlApp.Quit()
        End Try
    End Sub

    Private Sub ExcelExport2()
        Dim cSource As String = ""
        Dim wk_text As String = ""
        Dim cFileName As String = ""
        Dim TypeGen As String = ""

        Dim pFileName As String = lblAppID.Text
        Dim oppathsave As String = ""
        Dim cDesPath As String = ""
        Dim SaveDesPath As String = ""
        Dim SaveDesTemp As String = ""
        Dim cInsertData As String = ""
        Dim cInsertDataTH As String = ""

        TypeGen = ".csv" '.csv = excel .txt = textfile
        cFileName = Trim(lblAppID.Text) & " ตารางการชำระคืนหนี้เงินกู้จำนอง" & TypeGen

        oppathsave = "\Loan\AppEntry\" & pFileName & "\"
        cDesPath = cPathDoc & oppathsave
        SaveDesPath = cDesPath & cFileName

        ' Dim sw As New StreamWriter(cSource, False, Encoding.GetEncoding("windows-874"))
        cSource = SaveDesPath
        Dim se As System.IO.StreamWriter

        Try
            se = My.Computer.FileSystem.OpenTextFileWriter(cSource, False, System.Text.Encoding.GetEncoding(874))

            wk_text = "งวดที่,ถึง,ชำระเป็นจำนวนเงินงวดละ,ชำระเป็นจำนวนเงินงวดละ (บาท) "
            se.WriteLine(wk_text)

            cSql = "select MinNo,MaxNo,PeriodAmt " _
                               & "From pAppInterestRate where AppID = '" & lblAppID.Text & "' order by SeqNo asc "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            For i = 0 To dt1.Rows.Count - 1
                wk_text = ""
                For j = 0 To 3
                    If j = 3 Then
                        cInsertData = GetAmtThaiWord(dt1.Rows(i).Item(2))
                    Else
                        cInsertData = dt1.Rows(i).Item(j)
                    End If
                    wk_text = wk_text & "," & cInsertData
                Next
                wk_text = Mid(wk_text, 2)
                se.WriteLine(wk_text)
            Next

            se.Flush()
            se.Close()
            dt1.Dispose()
            Process.Start(SaveDesPath)

        Catch ex As Exception
            If se IsNot Nothing Then
                se.Flush()
                se.Close()
            End If
        End Try
    End Sub

    Private Sub btnPrintWord_Click(sender As Object, e As EventArgs) Handles btnPrintWord.Click
        pnConfirmLoan.Visible = True
        pnConfirmLoan.Location = New Point(108, 150)
        pnConfirmLoan.Size = New Size(710, 321)
        pnConfirmLoan.BringToFront()
        If FindId = "PRINT" Then
            lblConfirm.Text = " Print Contract              "
        Else
            lblConfirm.Text = " Complete Contract        "
        End If

        Dim zTimeExp As String = ""
        Dim aTimeExp As Date
        Dim zTimeStart As String = ""
        Dim aTimeStart As Date
        Dim zTimeFirstPay As String = ""
        Dim aTimeFirstPay As Date

        cSql = "select * from pAppContract where AppID ='" & lblAppID.Text & "' And AppCIFNo ='" & txtCustID.Text & "'  "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then

            If Not IsDBNull(dt1.Rows(0).Item("ExpiryDate")) Then
                zTimeExp = ChkNull(dt1.Rows(0).Item("ExpiryDate").ToString)
                If zTimeExp <> "" Then
                    aTimeExp = Convert.ToDateTime(zTimeExp)
                    zTimeExp = aTimeExp.ToString("yyyyMMdd", engDateFormat)
                End If
            End If

            If Not IsDBNull(dt1.Rows(0).Item("StartDate")) Then
                zTimeStart = ChkNull(dt1.Rows(0).Item("StartDate").ToString)
                If zTimeStart <> "" Then
                    aTimeStart = Convert.ToDateTime(zTimeStart)
                    zTimeStart = aTimeStart.ToString("yyyyMMdd", engDateFormat)
                End If
            End If

            If Not IsDBNull(dt1.Rows(0).Item("FirstPayDate")) Then
                zTimeFirstPay = ChkNull(dt1.Rows(0).Item("FirstPayDate").ToString)
                If zTimeFirstPay <> "" Then
                    aTimeFirstPay = Convert.ToDateTime(zTimeFirstPay)
                    zTimeFirstPay = aTimeFirstPay.ToString("yyyyMMdd", engDateFormat)
                End If
            End If

            GenInstallDate(lblAppID.Text, zTimeStart, zTimeExp, zTimeFirstPay)
        End If

        If txtSubEvent.Text = "EXTEND" Then
            PrintExtend1()
            PrintExtend2()
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor

        Dim pCIFName As String = ""
        Dim pConDate As String = ""
        Dim pAddress As String = ""
        Dim pAddNo As String = ""
        Dim pPost As String = ""
        Dim pTumbon As String = ""
        Dim pAumphur As String = ""
        Dim pProvince As String = ""
        Dim pTelNo As String = ""
        Dim pTname As String = ""
        Dim pFname As String = ""
        Dim pLname As String = ""
        Dim pIDNo As String = ""
        Dim pCustType As String = ""

        Dim pFullCIFInfo As String = ""
        Dim pSignCIFName As String = ""

        Dim pCIFName1 As String = ""
        Dim pAddress1 As String = ""
        Dim pAddNo1 As String = ""
        Dim pPost1 As String = ""
        Dim pTumbon1 As String = ""
        Dim pAumphur1 As String = ""
        Dim pProvince1 As String = ""
        Dim pTelNo1 As String = ""
        Dim pTname1 As String = ""
        Dim pFname1 As String = ""
        Dim pLname1 As String = ""
        Dim pConDate1 As String = ""
        Dim pIDNo1 As String = ""
        Dim pCustType1 As String = ""

        Dim pFullCoBorrowInfo As String = ""

        Dim pFullCIFName As String = ""
        Dim pFullCIFName1 As String = ""
        Dim pFullCIFName2 As String = ""
        Dim pFullCIFName3 As String = ""
        Dim pCoFullName As String = ""

        Dim xMLR As String = ""
        Dim xFixed As String = ""
        Dim pExtendSeq As String = ""
        pExtendSeq = txtExtendSeq.Text

        Dim pDateofpay As String = ""

        Dim timeApp As String = ""
        Dim timeExpDate As Date
        Dim timeExp As String = ""
        Dim cPeriodAMT As String = ""
        Dim cPeriodAmtTH As String = ""

        Dim timeEvent As String = MaskAppDate.Value.ToString("dd/MM/yyyy", THDateFormat)

        Dim timeFirstPay As String = ""
        If MaskFirstPay.Checked = True Then
            timeFirstPay = MaskFirstPay.Value.ToString("dd/MM/yyyy", THDateFormat)
        End If
        Dim timeFirst As String = ""

        timeApp = timeEvent

        Dim pLoanType As String = ""
        Dim pTestLoanType As String = ""
        pTestLoanType = CmbLoanType.Text
        'Dim locationStart As Integer = InStr(pTestLoanType, ":")
        Dim pLength1 As Integer = pTestLoanType.Length
        pLoanType = Mid(pTestLoanType, 4, pLength1)

        Dim pLoanPurpose As String = ""
        pLoanPurpose = Trim(txtPurpose.Text)
        ' 4 , 8
        Dim cAppID As String = ""
        cAppID = lblAppID.Text

        cSql = "select * from pAppContract where AppID ='" & lblAppID.Text & "' and StartDate is NOT NULL "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count <= 0 Then
            MsgBox("Please Confirm the Start Date Before Print", MsgBoxStyle.Information)
            Me.Cursor = Cursors.Default
            pnConfirmLoan.Visible = True
            pnConfirmLoan.Location = New Point(108, 170)
            pnConfirmLoan.Size = New Size(681, 274)
            pnConfirmLoan.BringToFront()
            If FindId = "SIGNcontract" Then
                lblConfirm.Text = " Complete Contract Process"
            ElseIf FindId = "PRINT" Then
                lblConfirm.Text = " Print Contract"
            End If
            Exit Sub
        End If
        dt2.Dispose()

        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")

        Dim cCIFBorWord As String = ""
        Dim G As Integer = 0
        Dim cSameCIF As String = ""
        Dim cOldCIF As String = ""
        cSql = "select * from View_Contract where AppID ='" & lblAppID.Text & "' And AppCIFNo ='" & txtCustID.Text & "'  "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            For b As Integer = 0 To dt1.Rows.Count - 1
                If b = 0 Then
                    Dim nNext As Integer = 0
                    If dt1.Rows.Count <= 1 Then
                        nNext = b
                    Else
                        nNext = b + 1
                    End If
                    If dt1.Rows.Count >= 1 And ChkNull(dt1.Rows(nNext).Item("bCIFCode")) <> "" Then
                        cCIFBorWord = " และ"
                    Else
                        cCIFBorWord = ""
                    End If
                    pTname = ChkNull(dt1.Rows(b).Item("CIFTitle"))
                    pFname = ChkNull(dt1.Rows(b).Item("CIFName"))
                    pLname = ChkNull(dt1.Rows(b).Item("CIFLName"))

                    If pTname = "" Then
                        pCIFName = ""
                        pSignCIFName = ""
                        pFullCIFName = ""
                    Else
                        pCIFName = pTname + pFname + " " + pLname + " " + "อยู่บ้านเลขที่ "
                        pSignCIFName = pTname + pFname + " " + pLname
                        pFullCIFName = pTname + pFname + " " + pLname
                    End If
                    pAddress = ChkNull(dt1.Rows(b).Item("CIFAddName"))
                    pTumbon = ChkNull(dt1.Rows(b).Item("CIFTumbon"))
                    pAumphur = ChkNull(dt1.Rows(b).Item("CIFAumper"))
                    pProvince = ChkNull(dt1.Rows(b).Item("CIFProvince"))
                    pTelNo = ChkNull(dt1.Rows(b).Item("CIFTel"))
                    pPost = ChkNull(dt1.Rows(b).Item("CIFPost"))
                    pIDNo = ChkNull(dt1.Rows(b).Item("CIFRegistID"))

                    If ChkNull(dt1.Rows(b).Item("CIFType")) = "C" Then
                        pCustType = " ทะเบียนนิติบุคคลเลขที่ " & pIDNo & " สำนักงานใหญ่ตั้งอยู่ " & pAddress & " ตำบล" & pTumbon & " " & "อำเภอ" & pAumphur & " " &
                            "จังหวัด" & pProvince & " " & "รหัสไปรษณีย์ " & pPost & " โทรศัพท์ " & pTelNo & cCIFBorWord
                    Else
                        pCustType = " ถือบัตรประจำตัวประชาชนเลขที่ " & pIDNo & " ที่อยู่ " & pAddress & " ตำบล" & pTumbon & " " & "อำเภอ" & pAumphur & " " &
                        "จังหวัด" & pProvince & " " & "รหัสไปรษณีย์ " & pPost & " โทรศัพท์ " & pTelNo & cCIFBorWord
                    End If

                    pFullCIFInfo = pFullCIFName & pCustType
                ElseIf b > 0 Then
                    G = b + 1
                    cSameCIF = ChkNull(dt1.Rows(b).Item("bCIFCode"))
                    If cSameCIF <> cOldCIF Then

                        If dt1.Rows.Count >= 1 Then
                            If b = dt1.Rows.Count - 1 Then
                                cCIFBorWord = ""
                            Else
                                cCIFBorWord = " และ"
                            End If
                        End If

                        Dim cFullInfo As String = ""
                        Dim cFullInfo2 As String = ""

                        Dim chis1 As String = ""
                        Dim dDate1 As Date = CDate(GetSaveDate())
                        chis1 = dDate1.ToString("yyyyMMdd", engDateFormat)
                        pConDate1 = ShowDateTH(chis1)

                        pTname1 = ChkNull(dt1.Rows(b).Item("bCIFTitle"))
                        pFname1 = ChkNull(dt1.Rows(b).Item("bCIFName"))
                        pLname1 = ChkNull(dt1.Rows(b).Item("bCIFLName"))
                        If pTname1 = "" Then
                            pCIFName1 = ""
                        Else
                            pCIFName1 = pTname1 + pFname1 + " " + pLname1 + " " + "อยู่บ้านเลขที่ "
                            pFullCIFName1 = pTname1 + pFname1 + " " + pLname1
                        End If
                        pAddress1 = ChkNull(dt1.Rows(b).Item("bCIFAddName"))
                        pTumbon1 = ChkNull(dt1.Rows(b).Item("bCIFTumbon"))
                        pAumphur1 = ChkNull(dt1.Rows(b).Item("bCIFAumper"))
                        pProvince1 = ChkNull(dt1.Rows(b).Item("bCIFProvince"))
                        pTelNo1 = ChkNull(dt1.Rows(b).Item("bCIFTel"))
                        pPost1 = ChkNull(dt1.Rows(b).Item("bCIFPost"))
                        pIDNo1 = ChkNull(dt1.Rows(b).Item("bCIFRegistID"))

                        If ChkNull(dt1.Rows(b).Item("bCIFType")) = "C" Then
                            pCustType = " ทะเบียนนิติบุคคลเลขที่ " & pIDNo1 & " สำนักงานใหญ่ตั้งอยู่ " & pAddress1 & " ตำบล" & pTumbon1 & " " & "อำเภอ" & pAumphur1 & " " &
                            "จังหวัด" & pProvince1 & " " & "รหัสไปรษณีย์ " & pPost1 & " โทรศัพท์ " & pTelNo1
                        Else
                            pCustType = " ถือบัตรประจำตัวประชาชนเลขที่ " & pIDNo1 & " ที่อยู่ " & pAddress1 & " ตำบล" & pTumbon1 & " " & "อำเภอ" & pAumphur1 & " " &
                        "จังหวัด" & pProvince1 & " " & "รหัสไปรษณีย์ " & pPost1 & " โทรศัพท์ " & pTelNo1
                        End If

                        If b = 1 Then
                            cFullInfo = "(" & G & ")" & vbTab & pFullCIFName1 & " " & pCustType
                        Else
                            cFullInfo = vbCrLf & "(" & G & ")" & vbTab & pFullCIFName1 & " " & pCustType & " " & cCIFBorWord
                        End If
                        pFullCoBorrowInfo += cFullInfo
                        cOldCIF = cSameCIF
                    End If
                End If
            Next
        End If

        Dim cLoanMonth As String = ""
        Dim cPenaltyInt As String = ""
        cSql = "select * from pAppContract where AppID ='" & lblAppID.Text & "' And AppCIFNo ='" & txtCustID.Text & "'  "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If Not IsDBNull(dt1.Rows(0).Item("ExpiryDate")) Then
                timeExpDate = dt1.Rows(0).Item("ExpiryDate")
                timeExp = timeExpDate.ToString("dd/MM/yyyy", THDateFormat)
            Else
                timeExp = ""
            End If

            pDateofpay = ChkNull(dt1.Rows(0).Item("DayOfPayment"))
            If pDateofpay = "99" Then
                pDateofpay = "สุดท้าย"
            End If
            cLoanMonth = ChkNull(dt1.Rows(0).Item("LoanMonth"))
            If Not IsDBNull(dt1.Rows(0).Item("PenaltyRate")) Then
                cPenaltyInt = ShowNumber(dt1.Rows(0).Item("PenaltyRate"), 2)
            Else
                cPenaltyInt = ""
            End If
        End If

        'Opens the Word template document
        'Using document As WordDocument = New WordDocument("C:\Users\Suwat\source\repos\mailmerge\mailmerge\mailmerge.docx")
        Dim pLoanAmt As String = ""
        Dim pLoanAmtTH As String = ""
        pLoanAmt = txtAppAmount.Text
        pLoanAmtTH = GetAmtThaiWord(Format(pLoanAmt))

        Dim pIntInfo As String = ""
        Dim pIntShow As String = ""
        Dim pCurintRate As String = ""
        Dim pIntMinAndMax As String = ""
        Dim N As Integer = 0
        cSql = "Select * from  pAppInterestRate where AppID ='" & lblAppID.Text & "' "
        dt1 = GetExecuteDataTable1(cSql)
        Dim i As Integer = 0
        For i = 0 To dt1.Rows.Count - 1
            Dim lastrow As Integer = 0
            Dim pMin As String = ""
            Dim pMax As String = ""
            Dim pIntType As String = ""
            Dim pSpread As String = ""
            Dim pBaseInt As String = ""
            Dim pSumIntrate As String = ""
            Dim pSumIntFix As String = ""
            Dim pPeriodAmt As String = ""

            N = i + 1

            lastrow = dt1.Rows.Count - 1

            pMin = dt1.Rows(i).Item("MinNo")
            pMax = dt1.Rows(i).Item("MaxNo")
            pIntType = dt1.Rows(i).Item("RateType")
            pSpread = ChkNumber(dt1.Rows(i).Item("Spread"))
            pBaseInt = ChkNumber(dt1.Rows(i).Item("IntRate"))
            pSumIntrate = ChkNumber(dt1.Rows(0).Item("IntRate"))
            pPeriodAmt = ShowNumber(dt1.Rows(i).Item("PeriodAmt"))

            If pIntType = "MLR" Then
                If Mid(pSpread, 1, 1) = "-" Then
                    xMLR = pSpread
                ElseIf Mid(pSpread, 1, 1) <> "-" Then
                    xMLR = "+ " & pSpread
                End If
                xFixed = " - "
            ElseIf pIntType = "fixed" Or pIntType = "MLRF" Then
                xMLR = " - "
                xFixed = pBaseInt
            End If

            If i <> lastrow Then
                pIntShow = "(" & N & ")" & " " & vbTab & "ตั้งแต่เดือนที่" & " " & pMin & " " & "ถึงเดือนที่" & " " & pMax & " " & "ชำระดอกเบี้ยในอัตราดอกเบี้ย" & " " &
                            pIntType & " " & pSpread & " " & "ด้วยอัตราร้อยละ" & " " & pBaseInt & " " & "ต่อปี" & vbCrLf
            ElseIf i = lastrow Then
                pIntShow = "(" & N & ")" & " " & vbTab & "ตั้งแต่เดือนที่" & " " & pMin & " " & "ถึงเดือนที่" & " " & pMax & " " & "ชำระดอกเบี้ยในอัตราดอกเบี้ย" & " " &
                            pIntType & " " & pSpread & " " & "ด้วยอัตราร้อยละ" & " " & pBaseInt & " " & "ต่อปี"
            End If
            pIntInfo += pIntShow
            pCurintRate = pSumIntrate
            If pCurintRate <> "" Then
                pCurintRate = ShowNumber(pCurintRate, 2)
            End If
            pIntMinAndMax = pMin & " - " & ChkNumber(pMax) - 1
            cPeriodAMT = pPeriodAmt
            cPeriodAmtTH = GetAmtThaiWord(cPeriodAMT)
            dt1.Dispose()

        Next

        Dim pCollInfo As String = ""
        Dim pCollShow As String = ""
        Dim N2 As Integer = 0
        cSql = "Select * from  View_appCollateral where AppID ='" & lblAppID.Text & "' "
        dt1 = GetExecuteDataTable1(cSql)
        Dim k As Integer = 0
        For k = 0 To dt1.Rows.Count - 1
            Dim lastrow As Integer = 0
            Dim pDeedNo As String = ""
            Dim pLandNo As String = ""
            Dim pSurvey As String = ""
            Dim ppTambol As String = ""
            Dim ppAumphur As String = ""
            Dim ppProvince As String = ""

            N2 = k + 1

            lastrow = dt1.Rows.Count - 1

            pDeedNo = ChkNull(dt1.Rows(k).Item("DeedNo"))
            pLandNo = ChkNull(dt1.Rows(k).Item("LandNo"))
            pSurvey = ChkNull(dt1.Rows(k).Item("SurveyPage"))
            ppTambol = ChkNull(dt1.Rows(k).Item("Tambol"))
            ppAumphur = ChkNull(dt1.Rows(k).Item("Aumphur"))
            ppProvince = ChkNull(dt1.Rows(k).Item("Province"))

            If k = 0 Then
                pCollShow = "(" & N2 & ")" & " " & vbTab & "ดำเนินการให้มีการจดทะเบียนจำนองลำดับหนึ่งที่ดิน โฉนดที่ดินเลขที่ " & " " & pDeedNo & " " & "เลขที่ดิน " & " " & pLandNo & " " & "หน้าสำรวจ" & " " &
                            pSurvey & " ตำบล " & ppTambol & " อำเภอ " & ppAumphur & " จังหวัด " & ppProvince & " พร้อมสิ่งปลูกสร้างที่มีอยู่แล้วในขณะนี้ และ/หรือที่จะมีขึ้น " &
                             "ในภายหน้าบนที่ดินดังกล่าวให้ไว้แก่ผู้ให้กู้ในวงเงินจำนอง รูปแบบ และสาระสำคัญตามแบบสัญญาที่ผู้ให้กู้กำหนด " & vbCrLf
            ElseIf k <> 0 Then
                pCollShow = "(" & N2 & ")" & " " & vbTab & "ดำเนินการให้มีการจดทะเบียนจำนองเพิ่มหลักทรัพย์ไม่เพิ่มวงเงิน โฉนดที่ดินเลขที่ " & " " & pDeedNo & " " & "เลขที่ดิน " & " " & pLandNo & " " & "หน้าสำรวจ" & " " &
                            pSurvey & " ตำบล " & ppTambol & " อำเภอ " & ppAumphur & " จังหวัด " & ppProvince & " พร้อมสิ่งปลูกสร้างที่มีอยู่แล้วในขณะนี้ และ/หรือที่จะมีขึ้น " &
                             "ในภายหน้าบนที่ดินดังกล่าวให้ไว้แก่ผู้ให้กู้ในวงเงินจำนอง รูปแบบ และสาระสำคัญตามแบบสัญญาที่ผู้ให้กู้กำหนด " & vbCrLf
            End If
            pCollInfo += pCollShow
            dt1.Dispose()

        Next

        '' เฉพาะเช่าซื้อ
        Dim xName As String = ""
        Dim xCount As String = ""
        Dim xDAddress As String = ""
        Dim xDeedNo As String = ""
        Dim xSubInfo As String = ""
        Dim xTotalArea As Double
        Dim xSquareType As String = ""
        Dim ppxTambol As String = ""
        Dim ppxAumphur As String = ""
        Dim ppxProvince As String = ""

        If CmbCollReq.SelectedValue = "03" Then
            cSql = "Select * from  View_appCollateral where AppID ='" & lblAppID.Text & "' "
            dt1 = GetExecuteDataTable1(cSql)
            Dim z As Integer = 0
            For z = 0 To dt1.Rows.Count - 1

                Dim pTotalArea As Double
                Dim pDeedNo As String = ""
                Dim pSurvey As String = ""
                Dim lastrow As Integer = 0
                Dim pLastDeed As String = ""
                Dim lastdata As Integer = 0

                lastrow = dt1.Rows.Count - 1

                If ChkNull(dt1.Rows(z).Item("CollType")) = "C" Then
                    If xDAddress = "" Or xDAddress = "ที่ดิน" Then
                        xDAddress = ChkNull(dt1.Rows(z).Item("CondoName"))
                    End If
                    pDeedNo = ChkNull(dt1.Rows(z).Item("DeedNo"))
                    If z >= 1 Then
                        lastdata = z - 1
                        pLastDeed = ChkNull(dt1.Rows(lastdata).Item("DeedNo"))
                    End If
                    If pLastDeed = "" Then
                        xDeedNo = pDeedNo
                    End If
                    If pLastDeed <> pDeedNo Then
                        xDeedNo += "," & pDeedNo
                    ElseIf pLastDeed = pDeedNo Then
                        xDeedNo = xDeedNo
                    End If
                    xCount = " จำนวน " & dt1.Rows.Count & " ห้องชุด "
                    pTotalArea = ChkNull(dt1.Rows(z).Item("Area"))
                    xTotalArea += pTotalArea
                    xSquareType = "ตารางเมตร"

                ElseIf ChkNull(dt1.Rows(z).Item("CollType")) = "L" Then
                    xDAddress = "ที่ดิน"
                    pDeedNo = ChkNull(dt1.Rows(z).Item("DeedNo"))
                    If xDeedNo = "" Then
                        xDeedNo = pDeedNo
                    End If
                    If xDeedNo <> pDeedNo Then
                        xDeedNo += "," & pDeedNo
                    ElseIf xDeedNo = pDeedNo Then
                        xDeedNo = xDeedNo
                    End If
                    xCount = " จำนวน " & dt1.Rows.Count & " ชุด "
                    pTotalArea = ChkNull(dt1.Rows(z).Item("TotalWah"))
                    xTotalArea += pTotalArea
                    xSquareType = "ตารางวา"

                End If

                If ppxTambol = "" Then ppxTambol = ChkNull(dt1.Rows(z).Item("Tambol"))
                If ppxAumphur = "" Then ppxAumphur = ChkNull(dt1.Rows(z).Item("Aumphur"))
                If ppxProvince = "" Then ppxProvince = ChkNull(dt1.Rows(z).Item("Province"))

                xSubInfo = " ตำบล " & ppxTambol & " อำเภอ " & ppxAumphur & " จังหวัด " & ppxProvince

                dt1.Dispose()

            Next
        End If

        If xTotalArea <> 0 Then
            xTotalArea = ShowNumber(xTotalArea, 2)
        End If

        Dim xTotalCollBal As String = ""
        Dim xTotalCollBalTH As String = ""
        Dim xTotalCollCal As Double = 0
        cSql = "select * from pAppCollateral where AppID ='" & lblAppID.Text & "' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            Dim w As Integer = 0
            For w = 0 To dt2.Rows.Count - 1
                xTotalCollCal += ChkNull(dt2.Rows(w).Item("CollBalance"))
            Next
            xTotalCollBal = ShowNumber(xTotalCollCal, 2)
            xTotalCollBalTH = GetAmtThaiWord(xTotalCollBal)
        End If
        dt2.Dispose()
        '1 copy and rename template doc
        '2. copy file ไปไว้ใน App/appID/ข้อ 1

        Dim tempFile As String = ""
        Dim pFileName As String = lblAppID.Text
        Dim oppathsave As String = ""
        Dim cDesPath As String = ""
        Dim NewFile As String = ""
        'Dim NewFileName As String = lblAppID.Text & " 1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
        Dim NewFileName As String = ""
        If CmbCollReq.SelectedValue = "01" Then
            NewFileName = lblAppID.Text & "Termสัญญาจำนอง.docx"
        ElseIf CmbCollReq.SelectedValue = "02" Then
            NewFileName = lblAppID.Text & "Tempสัญญาขายฝาก.docx"
        ElseIf CmbCollReq.SelectedValue = "03" Then
            NewFileName = lblAppID.Text & "Termสัญญาเช่าซื้อ.docx"
        Else
            NewFileName = lblAppID.Text & " 1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
        End If
        Dim cCollReqWord As String = ""
        If CmbCollReq.SelectedValue = "01" Then
            cCollReqWord = "Termสัญญาจำนอง.docx"
        ElseIf CmbCollReq.SelectedValue = "02" Then
            cCollReqWord = "Termสัญญาขายฝาก.docx"
        ElseIf CmbCollReq.SelectedValue = "03" Then
            cCollReqWord = "Termสัญญาเช่าซื้อ.docx"
        Else
            cCollReqWord = "1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
        End If
        Dim SaveDesPath As String = ""
        Dim cTemp As String = "C:\temp\"
        Dim SaveDesPathTemp As String = cTemp & NewFileName

        oppathsave = "\Loan\AppEntry\" & pFileName & "\"
        cDesPath = cPathDoc & oppathsave
        SaveDesPath = cDesPath & NewFileName
        'MsgBox(SaveDesPath, MsgBoxStyle.Information)
        ''17082021 แก้ให้ลบไฟล์ก่อนที่จะปริ้นใหม่
        If File.Exists(SaveDesPath) Then
            File.Delete(SaveDesPath)
        End If
        If File.Exists(SaveDesPath) Then
            '------เปิด filse

            Process.Start(SaveDesPath)
        Else

            '--------create     
            pAppID = lblAppID.Text

            tempFile = cPathDoc & "\Loan\Form\" & cCollReqWord
            'tempFile = cPathDoc & "\Loan\Form\1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
            'get file name for save db
            NewFile = cDesPath
            If tempFile <> "" Then
                'เช็คกรณีเปลี่ยนรูป
                If tempFile <> NewFile Then
                    SavePathFile(tempFile, oppathsave)
                    SavePathFileTemp(tempFile, SaveDesPathTemp)

                End If
            End If
            'MsgBox("1")
            If MaskStart.Checked = True Then
                Dim timeDay As String = ""
                Dim timeMonth As String = ""
                Dim timeYear As String = ""
                Dim timeStart As String = MaskStart.Value.ToString("dd/MM/yyyy", THDateFormat)
                If Mid(timeEvent, 1, 1) = 0 Then
                    timeDay = Mid(timeEvent, 2, 1)
                ElseIf Mid(timeEvent, 1, 1) <> 0 Then
                    timeDay = Mid(timeEvent, 1, 2)
                End If
                timeMonth = Mid(timeEvent, 4, 2)
                timeMonth = MonthThai(timeMonth)
                timeYear = Mid(timeEvent, 7, 4)
                If timeYear < 2500 Then
                    timeYear = timeYear + 543
                End If

                timeApp = timeDay & " " & timeMonth & " " & timeYear

                If timeFirstPay <> "" Then
                    Dim timeDay2 As String = ""
                    Dim timeMonth2 As String = ""
                    Dim timeYear2 As String = ""

                    If Mid(timeFirstPay, 1, 1) = 0 Then
                        timeDay2 = Mid(timeFirstPay, 2, 1)
                    ElseIf Mid(timeFirstPay, 1, 1) <> 0 Then
                        timeDay2 = Mid(timeFirstPay, 1, 2)
                    End If
                    timeMonth2 = Mid(timeFirstPay, 4, 2)
                    timeMonth2 = MonthThai(timeMonth2)
                    timeYear2 = Mid(timeFirstPay, 7, 4)

                    timeFirst = timeDay2 & " " & timeMonth2 & " " & timeYear2
                End If

            End If

            If pFullCIFName1 <> "" Then
                pCoFullName = "(" & pFullCIFName1 & ")" & vbCrLf
            ElseIf pFullCIFName2 <> "" Then
                pCoFullName = pCoFullName & vbCrLf & "(" & pFullCIFName2 & ")" & vbCrLf
            ElseIf pFullCIFName3 <> "" Then
                pCoFullName = pCoFullName & vbCrLf & "(" & pFullCIFName3 & ")"
            End If

            'เปิดไฟล์จาก C:\temp
            Using document As WordDocument = New WordDocument(SaveDesPathTemp)
                'Using document As WordDocument = New WordDocument(cPathDoc & oppathsave & lblAppID.Text & " " & "1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx")
                '  MsgBox("Using document ")

                Dim fieldNames As String() = {"ContractNo", "ContDate", "CIFName", "Address", "Tumbol", "Aumphur", "Province", "PostNo", "TelNo",
                                "FullCIFInfo", "FullBorrowInfo", "LoanType", "LoanPurpose",
                                "LoanAmount", "LoanAmountTH", "InterestInfo", "LastIntNo", "CollInfo", "CurIntRate", "DateOfPayment", "ExpiryDate",
                                "intMinMax", "AppID", "PeriodAmt", "PeriodAmtTH", "SignCIFName", "dAddress", "Count", "DeedNo",
                                "SubInfo", "TotalArea", "SquareType", "CollBalance", "CollBalanceTH", "xLoanMonth", "FirstPayDate", "MLRspread",
                                "FixCurintrate", "CIFFullName", "coFullName", "ExtendSeq", "PenaltyInt"}

                Dim fieldValues As String() = {lblConNo.Text, timeApp, pCIFName, pAddress, pTumbon, pAumphur, pProvince, pPost, pTelNo,
                               pFullCIFInfo, pFullCoBorrowInfo,
                               pLoanType, pLoanPurpose, pLoanAmt, pLoanAmtTH, pIntInfo, "(" & N + 1 & ")", pCollInfo, pCurintRate, pDateofpay, timeExp,
                               pIntMinAndMax, cAppID, cPeriodAMT, cPeriodAmtTH, pSignCIFName, xDAddress, xCount, xDeedNo,
                               xSubInfo, xTotalArea, xSquareType, xTotalCollBal, xTotalCollBalTH, cLoanMonth, timeFirst, xMLR, xFixed,
                               pFullCIFName, pCoFullName, pExtendSeq, cPenaltyInt}

                document.MailMerge.Execute(fieldNames, fieldValues)
                '   MsgBox("MailMerge ")
                '--save ที่ C:\temp\
                document.Save(SaveDesPathTemp)
                '    MsgBox("Save ")

                '      MsgBox(SaveDesPathTemp & vbCrLf & SaveDesPath)
                '---copy c:\temp --> \Loan\AppEntry
                SavePathFileTemp(SaveDesPathTemp, SaveDesPath)

                'If File.Exists(SaveDesPathTemp) Then
                '    File.Delete(SaveDesPathTemp)
                'End If

                'เปิดไฟล์ที่  \Loan\AppEntry >>> แก้เป็นเปิดจาก C:Temp 01/09/2021 fix               
                Process.Start(SaveDesPathTemp)

            End Using
        End If

        If CmbCollReq.SelectedValue = "03" Then
            ''excel ตารางเช่าซื้อ
            ExportExcel()
        ElseIf CmbCollReq.SelectedValue = "01" Then
            ''excel จำนอง
            ExcelExport2()
        End If

        Me.Cursor = Cursors.Default

    End Sub

    Function MonthThai(cMonth As String)
        Select Case cMonth
            Case "01" : cMonth = "มกราคม"
            Case "02" : cMonth = "กุมภาพันธ์"
            Case "03" : cMonth = "มีนาคม"
            Case "04" : cMonth = "เมษายน"
            Case "05" : cMonth = "พฤษภาคม"
            Case "06" : cMonth = "มิถุนายน"
            Case "07" : cMonth = "กรกฎาคม"
            Case "08" : cMonth = "สิงหาคม"
            Case "09" : cMonth = "กันยายน"
            Case "10" : cMonth = "ตุลาคม"
            Case "11" : cMonth = "พฤศจิกายน"
            Case "12" : cMonth = "ธันวาคม"
        End Select
        Return cMonth
    End Function

    Private Sub btnXcontract_Click(sender As Object, e As EventArgs) Handles btnXcompromise.Click
        PanelCompromise.Visible = False
    End Sub

    Private Sub btnCLClose_Click(sender As Object, e As EventArgs) Handles btnCLClose.Click
        PanelChkList.Visible = False
        pnSendbackRem.Visible = False
    End Sub

    Private Sub btnDone_Click(sender As Object, e As EventArgs) Handles btnDone.Click

        Dim ckApp As String = ""
        Dim ckTerm As String = ""
        Dim ckCA As String = ""
        Dim ckColl As String = ""
        Dim ckOther As String = ""

        If chkAppForm.Checked = True Then
            ckApp = "Y"
        Else
            ckApp = "N"
        End If

        If chkCreditBu.Checked = True Then
            ckTerm = "Y"
        Else
            ckTerm = "N"
        End If

        If chkCA.Checked = True Then
            ckCA = "Y"
        Else
            ckCA = "N"
        End If

        If chkCollate.Checked = True Then
            ckColl = "Y"
        Else
            ckColl = "N"
        End If

        If chkOther.Checked = True Then
            ckOther = "Y"
        Else
            ckOther = "N"
        End If

        Dim pSend As String = ""
        Dim valiTerm As String = ""
        Dim valiCA As String = ""

        Dim xCheckCollAppraisal As Boolean = True
        Dim xCollBal As String = ""

        'If xCheckCombinedColl = False Then
        '    cSql = "select * from pAppCollateral where AppID='" & Trim(lblAppID.Text) & "' "
        '    dt1 = modCommon.GetExecuteDataTable1(cSql)
        '    For A As Integer = 0 To dt1.Rows.Count - 1
        '        xCollBal = ChkNumber(dt1.Rows(A).Item("CollBalance"))
        '        If xCollBal = 0 Or xCollBal = "" Then
        '            xCheckCollAppraisal = False
        '        End If
        '    Next
        '    dt1.Dispose()

        '    If xCheckCollAppraisal = False Then
        '        MsgBox("Before sending or pending, please update ALL " &
        '              "appraisal prices to ALL collateral numbers on this app id. ", MsgBoxStyle.Information)
        '        Exit Sub
        '    End If
        'End If

        'With dgvSelectColl
        '    Dim cCLevel As String = ""
        '    Dim cCountMainColl As Integer = 0

        '    For i As Integer = 0 To .Rows.Count() - 1

        '        If .Rows(i).Cells(4).Value = 1 Then
        '            cCountMainColl = cCountMainColl + 1
        '        End If
        '    Next i

        '    If cCountMainColl = 0 Then
        '        MsgBox("Please Select One Collateral Main Before Sent To Approve", MsgBoxStyle.Information)
        '        dgvSelectColl.Focus()
        '        PnCollateInfo.Visible = True
        '        Exit Sub
        '    End If
        'End With
        'lbl-AppID

        'cSql = "Select  * From pAppCollateral  Where AppID = '" & Trim(lblAppID.Text) & "' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count = 0 Then
        '    MsgBox("Please Save Selected Collateral before Done ", MsgBoxStyle.Information)
        '    Exit Sub
        'End If
        'dt1.Dispose()

        If FindId = "SENDapp" Then
            If txtSubContract.Text <> "" Then
                If chkCreditBu.Checked = True Then
                    cSql = "Select * from pAppTermSheet where AppID='" & Trim(lblAppID.Text) & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        valiTerm = 1
                    Else
                        valiTerm = 0
                    End If

                    If valiTerm = 0 Then
                        MsgBox("Please Insert TermSheet Data Before Approve", MsgBoxStyle.Information)
                        chkCreditBu.Focus()
                        Exit Sub
                    End If

                End If

                If chkCA.Checked = True Then
                    cSql = "select * from pAppGenCA_Part1 where AppID='" & Trim(lblAppID.Text) & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        valiCA = 1
                    Else
                        valiCA = 0
                    End If

                    If valiCA = 0 Then
                        MsgBox("Please Insert GenCA Data Before Approve", MsgBoxStyle.Information)
                        chkCA.Focus()
                        Exit Sub
                    End If

                End If

            End If
        End If

        If FindId = "REVIEWapp" Then
            If MsgBox("Confirm To Review ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
            If txtSubEvent.Text = "EDIT COLLATERAL" Then
                pSend = "D"
            Else
                pSend = "W"
            End If
        ElseIf FindId = "SENDapp" Then
            If MsgBox("Confirm To Send Approve ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
            pSend = "S"
        End If

        Try
            BeginTran()
            cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                If txtSubEvent.Text = "EDIT COLLATERAL" Then
                    cSql = "update pAppContract set AppStatus='" & Trim(pSend) & "',ConStatus='A',ApplicationFlag='" & Trim(ckApp) & "'," _
                        & "CreditBureauFlag='" & Trim(ckTerm) & "',CAFlag='" & Trim(ckCA) & "'," _
                        & "CollateralFlag='" & Trim(ckColl) & "',OtherFlag='" & Trim(ckOther) & "' where AppID='" & Trim(lblAppID.Text) & "'"
                    GetExecuteNonQueryTran(cSql)
                Else
                    cSql = "update pAppContract set AppStatus='" & Trim(pSend) & "',ApplicationFlag='" & Trim(ckApp) & "'," _
                        & "CreditBureauFlag='" & Trim(ckTerm) & "',CAFlag='" & Trim(ckCA) & "'," _
                        & "CollateralFlag='" & Trim(ckColl) & "',OtherFlag='" & Trim(ckOther) & "' where AppID='" & Trim(lblAppID.Text) & "'"
                    GetExecuteNonQueryTran(cSql)
                End If
            End If

            If FindId = "SENDapp" Then
                cSql = "select * from pAppContract_Log where AppID='" & Trim(lblAppID.Text) & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count = 0 Then
                    cSql = "insert into pAppContract_Log (AppID,PendingUser,PendingDate) values ('" & Trim(lblAppID.Text) & "','" _
                                                  & cUserID & "','" & GetSaveDate() & "')"
                    GetExecuteNonQueryTran(cSql)
                Else
                    cSql = "Update pAppContract_Log set PendingUser ='" & cUserID & "',PendingDate ='" & GetSaveDate() & "' " _
                      & " Where AppID='" & Trim(lblAppID.Text) & "'  "
                    GetExecuteNonQueryTran(cSql)

                End If
                dt2.Dispose()

            ElseIf FindId = "REVIEWapp" Then
                cSql = "select * from pAppContract_Log where AppID='" & Trim(lblAppID.Text) & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count = 0 Then
                    cSql = "insert into pAppContract_Log (AppID,ReviewUser,ReviewDate) values ('" & Trim(lblAppID.Text) & "','" _
                                                  & cUserID & "','" & GetSaveDate() & "')"
                    GetExecuteNonQueryTran(cSql)
                Else
                    cSql = "Update pAppContract_Log set ReviewUser ='" & cUserID & "',ReviewDate ='" & GetSaveDate() & "' " _
                      & " Where AppID='" & Trim(lblAppID.Text) & "'  "
                    GetExecuteNonQueryTran(cSql)

                End If
                dt2.Dispose()
            End If

            CommitTran()
            If FindId = "SENDapp" Then
                MsgBox("Pending Completed", MsgBoxStyle.Information)
            ElseIf FindId = "REVIEWapp" Then
                MsgBox("Review Completed", MsgBoxStyle.Information)
            End If
            PanelChkList.Visible = False
            btnSend.Enabled = False
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnCLsendback_Click(sender As Object, e As EventArgs) Handles btnCLsendback.Click
        pnSendbackRem.Visible = True
        pnSendbackRem.BringToFront()
        pnSendbackRem.Location = New Point(247, 63)
    End Sub

    Private Sub btnAppDone_Click(sender As Object, e As EventArgs) Handles btnAppDone.Click

        'แจ้งหน้า appv แทนแล้วถ้าเป็น reject ก็ไม่ต้องอัพเดท conid ให้ยกเลิกสัญญาไปเลย
        'If Trim(lblConNo.Text) = "" Then
        '    MsgBox("Please Insert Contract Number ", MsgBoxStyle.Information)
        '    lblConNo.Focus()
        '    Exit Sub
        'End If

        If dgvSelectColl.Rows.Count <= 0 Then
            MsgBox("Please Select Collateral", MsgBoxStyle.Information)
            dgvSelectColl.Focus()
            Exit Sub
        End If
        If Trim(txtCustID.Text) = "" Then
            MsgBox("Please Select Customer ID ", MsgBoxStyle.Information)
            txtCustID.Focus()
            Exit Sub
        End If

        If Trim(rbIntHous.Checked) = False And Trim(rbIntSme.Checked) = False And Trim(rbIntCorp.Checked) = False Then
            MsgBox("Please Select the Int Option", MsgBoxStyle.Information)
            rbIntHous.Focus()
            Exit Sub
        End If
        ''loan < appra
        'If Trim(txtAppPrice.Text) <> "" Then
        '    If ChkNumber(txtAppPrice.Text) < ChkNumber(txtAppAmount.Text) Then
        '        MsgBox("Please Do Not Insert Loan Amount More Than Total Appraisal Price ", MsgBoxStyle.Information)
        '        txtAppAmount.Focus()
        '        Exit Sub
        '    End If
        'End If

        If Trim(txtDesc.Text) = "" Then
            MsgBox("Please Insert Description)", MsgBoxStyle.Information)
            txtDesc.Focus()
            Exit Sub
        End If

        If Trim(txtAppAmount.Text) = "" Then
            MsgBox("Please Insert Loan Amount", MsgBoxStyle.Information)
            txtAppAmount.Focus()
            Exit Sub
        End If

        If Trim(MaskAppDate.Checked) = False Then
            MsgBox("Please Insert the Application Date", MsgBoxStyle.Information)
            MaskAppDate.Focus()
            Exit Sub
        End If

        'If Trim(CmbLoanOff.Text) = "" Then
        '    MsgBox("Please Select the Loan Officer", MsgBoxStyle.Information)
        '    CmbLoanOff.Focus()
        '    Exit Sub
        'End If

        If Trim(CmbLoanType.Text) = "" Then
            MsgBox("Please Select the Loan Type", MsgBoxStyle.Information)
            CmbLoanType.Focus()
            Exit Sub
        End If

        If Trim(txtPurpose.Text) = "" Then
            MsgBox("Please Select the Loan Purpose", MsgBoxStyle.Information)
            txtPurpose.Focus()
            Exit Sub
        End If

        If Trim(CmbPayType.Text) = "" Then
            MsgBox("Please Select the PayType", MsgBoxStyle.Information)
            CmbPayType.Focus()
            Exit Sub
        End If

        If Trim(CmbCollReq.Text) = "" Then
            MsgBox("Please Select the Collateral Acceptance Method", MsgBoxStyle.Information)
            CmbCollReq.Focus()
            Exit Sub
        End If

        If Trim(lblConNo.Text) <> "" Then
            If Mid(lblConNo.Text, 1, 2) <> "R." Then

                If Mid(lblConNo.Text, 1, 2) <> "M." And CmbCollReq.SelectedValue = "01" Then
                    MsgBox("Please Select the Correct Collateral Acceptance Method ", MsgBoxStyle.Information)
                    CmbCollReq.Focus()
                    Exit Sub
                End If

                If Mid(lblConNo.Text, 1, 3) <> "RP." And CmbCollReq.SelectedValue = "02" Then
                    MsgBox("Please Select the Correct Collateral Acceptance Method", MsgBoxStyle.Information)
                    CmbCollReq.Focus()
                    Exit Sub
                End If

                If Mid(lblConNo.Text, 1, 3) <> "HP." And CmbCollReq.SelectedValue = "03" Then
                    MsgBox("Please Select the Correct Collateral Acceptance Method", MsgBoxStyle.Information)
                    CmbCollReq.Focus()
                    Exit Sub
                End If

                If Mid(lblConNo.Text, 1, 2) <> "M." And CmbCollReq.SelectedValue = "04" Then
                    MsgBox("Please Select the Correct Collateral Acceptance Method ", MsgBoxStyle.Information)
                    CmbCollReq.Focus()
                    Exit Sub
                End If
            End If
        End If

        If Trim(CmbPeriodDay.Text) = "" Then
            MsgBox("Please Select the Date of Payment", MsgBoxStyle.Information)
            CmbPeriodDay.Focus()
            Exit Sub
        End If

        If Trim(txtPeriod.Text) = "" Then
            MsgBox("Please Insert Loan Period (Month)", MsgBoxStyle.Information)
            txtPeriod.Focus()
            Exit Sub
        End If

        If txtSubEvent.Text = "RESTRUCTURE" Then
            If ChkMaincon.Checked = False And txtSubContract.Text = "" Then
                MsgBox("Please Insert the Sub Contract Amount", MsgBoxStyle.Information)
                txtSubContract.Focus()
                Exit Sub
            End If
        End If

        If Trim(CmbDrawType.Text) = "" Then
            MsgBox("Please Select the Loan DrawDown Type", MsgBoxStyle.Information)
            CmbDrawType.Focus()
            Exit Sub
        End If

        Dim cChkEvent As Boolean = False

        If Trim(txtSubEvent.Text) = "EDIT COLLATERAL" Or Trim(txtSubEvent.Text) = "ADJUST EXTEND" Or Trim(txtSubEvent.Text) = "EXTEND" Then
            cChkEvent = True
        Else
            cChkEvent = False
        End If

        If cChkEvent = False Then
            If ChkNumber(txtMonthCount.Text) <> ChkNumber(txtPeriod.Text) Then
                MsgBox("Please Insert IntRate Equal Loan Month ", MsgBoxStyle.Information)
                dgvIntRate.Focus()
                Exit Sub
            End If
        End If

        Dim xRowIntCount As String = ""

        If Trim(txtSubEvent.Text) = "EXTEND" Then
            xRowIntCount = dgvIntRate.Rows.Count
            If ChkNumber(xRowIntCount) <= ChkNumber(xEventINT) Then
                MsgBox("Please Insert Data For Extend Period ", MsgBoxStyle.Information)
                dgvIntRate.Focus()
                Exit Sub
            End If
        End If

        Dim dAppNo As String = ""

        cSql = " select * from pAppContract where ConID ='" & lblConNo.Text & "' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            dAppNo = dt2.Rows(0).Item("AppID")
        End If
        dt2.Dispose()

        'If lblAppID.Text = "" And dAppNo <> "" Then
        '    MsgBox("This Contract Already been used By AppNo." & dAppNo & " , Please Insert Another Contract ID", MsgBoxStyle.Information)
        '    lblConNo.Focus()
        '    Exit Sub
        'End If

        If lblConNo.Text <> "" Then
            If dAppNo <> "" Then
                If dAppNo <> lblAppID.Text Then
                    MsgBox("This Contract Already been used By AppNo." & dAppNo & " , Please Insert Another Contract ID", MsgBoxStyle.Information)
                    lblConNo.Focus()
                    Exit Sub
                End If
            End If
        End If
        If Trim(txtSubEvent.Text) = "ISSUE-R" Then
            If Trim(MaskTDR.Checked) = False Then
                MsgBox("Please Insert the TDR Date", MsgBoxStyle.Information)
                MaskTDR.Focus()
                Exit Sub
            End If
            If RdDR.Checked = False And RdTDR.Checked = False Then
                MsgBox("Please Select TDR Type", MsgBoxStyle.Information)
                Exit Sub
            End If

        End If

        'If Trim(txtSubEvent.Text) = "ISSUE" Or Trim(txtSubEvent.Text) = "" Then

        '    If ChkNumber(xRowIntCount) <= ChkNumber(xEventINT) Then
        '        MsgBox("Please Insert Data For Extend Period ", MsgBoxStyle.Information)
        '        dgvIntRate.Focus()
        '        Exit Sub
        '    End If
        'End If
        If lblConNo.Text <> "" Then
            If dgvSelectColl.Rows.Count > 0 Then
                Dim oMortType As String = ""
                For i = 0 To dgvSelectColl.RowCount - 1
                    If IsDBNull(dgvSelectColl.Rows(i).Cells(6).Value) = True Then
                        oMortType = ""
                    Else
                        oMortType = dgvSelectColl.Rows(i).Cells(6).Value
                    End If
                    If Mid(lblConNo.Text, 1, 2) = "M." Or CmbCollReq.SelectedValue = "01" Then
                        If oMortType = "8. ขายฝาก" Or oMortType = "9. เช่าซื้อ" Then
                            MsgBox("Please Do Not Select Mortgage Type = ขายฝาก / เช่าซื้อ ", MsgBoxStyle.Information)
                            dgvSelectColl.Focus()
                            Exit Sub
                        End If
                    End If

                    If Mid(lblConNo.Text, 1, 3) = "RP." Or CmbCollReq.SelectedValue = "02" Then
                        If oMortType <> "8. ขายฝาก" Then
                            MsgBox("Please Select Mortgage Type = ขายฝาก ", MsgBoxStyle.Information)
                            dgvSelectColl.Focus()
                            Exit Sub
                        End If
                    End If

                    If Mid(lblConNo.Text, 1, 3) = "HP." Or CmbCollReq.SelectedValue = "03" Then
                        If oMortType <> "9. เช่าซื้อ" Then
                            MsgBox("Please Select Mortgage Type = เช่าซื้อ ", MsgBoxStyle.Information)
                            dgvSelectColl.Focus()
                            Exit Sub
                        End If
                    End If
                Next i
            End If
        End If

        Dim pSend As String = ""

        pSend = "V"

        If lblAppID.Text = "" Then
            MsgBox("Please Save Before Send To Review", MsgBoxStyle.Information)
            lblAppID.Focus()
            Exit Sub
        End If

        If MsgBox("Confirm Sending To Review ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Try
            BeginTran()
            cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = "update pAppContract set AppStatus='" & Trim(pSend) & "' where AppID='" & Trim(lblAppID.Text) & "'"
                GetExecuteNonQueryTran(cSql)
            End If
            dt1.Dispose()

            cSql = "select * from pAppcontract_Detail where AppID='" & Trim(lblAppID.Text) & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count = 0 Then
                cSql = "Update pAppcontract_Detail set ConID ='" & Trim(lblConNo.Text) & "',LoanDesc ='" & Trim(txtDesc.Text) & "' " _
                      & " Where AppID='" & Trim(lblAppID.Text) & "'  "
                GetExecuteNonQueryTran(cSql)
            End If
            dt2.Dispose()

            cSql = "select * from pAppContract_Log where AppID='" & Trim(lblAppID.Text) & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count = 0 Then
                cSql = "insert into pAppContract_Log (AppID,OpenUser,UpdateDate) values ('" & Trim(lblAppID.Text) & "','" _
                         & Trim(cUserID) & "','" & GetSaveDate() & "')"
                GetExecuteNonQueryTran(cSql)
            Else
                cSql = "Update pAppContract_Log set OpenUser ='" & Trim(cUserID) & "',UpdateDate ='" & GetSaveDate() & "' " _
                       & " Where AppID='" & Trim(lblAppID.Text) & "'  "
                GetExecuteNonQueryTran(cSql)
            End If
            dt2.Dispose()

            CommitTran()

            MsgBox("Sending To Review Completed", MsgBoxStyle.Information)

            btnSave.Enabled = False
            btnAppDone.Enabled = False
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub btnSaveDraw_Click(sender As Object, e As EventArgs) Handles btnSaveDraw.Click

        cSql = "select * from pAppApprove where AppID='" & Trim(lblAppID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("Please Approve Before Save Set Drawdown ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Confirm to Approve?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim cUpdate As String = ""
        Dim timeDraw As String = ""
        Dim cRec As String = ""
        Dim cUpApp As String = ""
        Dim cSeq As String = ""
        Dim cConfirm As String = ""
        Dim cResult As String = ""
        Dim cAppStats As String = ""

        cConfirm = "C"

        If FindId = "SIGNcontract" Then
            cConfirm = "C"
        End If
        cSeq = 1
        cRec = "N"

        cUpdate = GetSaveDate()

        If MaskDraw.Checked = True Then
            timeDraw = MaskDraw.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim cStats As String = ""
        cStats = "G"

        Try
            BeginTran()

            cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then

                Dim cLastDate As String = ""
                Dim newSeqNo As Integer = 1
                cSql = " select top 1 SeqNo from pAppApprove where AppID ='" & lblAppID.Text & "' order by SeqNo desc"
                dt1 = GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    If CmbDrawType.SelectedIndex = 1 Then

                        cSql = "Delete pAppDrawdown where AppId='" & lblAppID.Text & "' "
                        GetExecuteNonQueryTran(cSql)

                        Dim cDrawSeq As String = ""
                        Dim cDrawDate As String = ""
                        Dim cDrawAmt As String = ""
                        Dim cDrawPrev As String = ""

                        For i = 0 To DgvDraw.RowCount - 1
                            If IsDBNull(DgvDraw.Rows(i).Cells(0).Value) = True Then
                                cDrawSeq = ""
                            Else
                                cDrawSeq = DgvDraw.Rows(i).Cells(0).Value
                            End If
                            If IsDBNull(DgvDraw.Rows(i).Cells(1).Value) = True Or (DgvDraw.Rows(i).Cells(1).Value) = "" Then
                                cDrawDate = ""
                            Else
                                Dim DrawnewStart As String = DgvDraw.Rows(i).Cells(1).Value
                                DrawnewStart = (Mid(DrawnewStart, 7, 4) - 543) & "-" & Mid(DrawnewStart, 4, 2) & "-" & Mid(DrawnewStart, 1, 2)
                                cDrawDate = DrawnewStart
                            End If
                            If IsDBNull(DgvDraw.Rows(i).Cells(2).Value) = True Then
                                cDrawAmt = ""
                            Else
                                cDrawAmt = DgvDraw.Rows(i).Cells(2).Value
                            End If
                            If IsDBNull(DgvDraw.Rows(i).Cells(3).Value) = True Then
                                cDrawPrev = ""
                            Else
                                cDrawPrev = DgvDraw.Rows(i).Cells(3).Value
                            End If

                            cSql = "insert into pAppDrawdown (AppID,SeqNo,EventDate,RecStatus,DrawAmount,PreviousDraw) values ('" & Trim(lblAppID.Text) & "','" & Trim(cDrawSeq) & "'," _
                                        & IIf(cDrawDate = "", "null", "'" & cDrawDate & "'") & ",'" & Trim(cStats) & "','" & ChkNumber(cDrawAmt) & "','" & ChkNumber(cDrawPrev) & "')"
                            GetExecuteNonQueryTran(cSql)
                        Next i

                    ElseIf CmbDrawType.SelectedIndex = 0 Then
                        'If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
                        Dim cEDate As String = ""
                        cEDate = GetSaveDate()

                        cSql = "select * from pAppDrawdown where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='1'"
                        dt1 = GetExecuteDataTable1(cSql)
                        If dt1.Rows.Count = 0 Then
                            cSql = "insert into pAppDrawdown (AppID,SeqNo,EventDate,RecStatus,DrawAmount,PreviousDraw) values ('" & Trim(lblAppID.Text) & "','1','" _
                                         & Trim(cEDate) & "','" & Trim(cStats) & "','" & ChkNumber(txtAppAmount.Text) & "','" & ChkNumber(txtPreDraw.Text) & "')"
                            GetExecuteNonQueryTran(cSql)
                        Else
                            cSql = "update pAppDrawdown set EventDate='" & Trim(cEDate) & "',RecStatus='" & Trim(cStats) & "'," _
                                    & "DrawAmount='" & ChkNumber(txtAppAmount.Text) & "',PreviousDraw='" & ChkNumber(txtPreDraw.Text) & "' where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='1'"
                            GetExecuteNonQueryTran(cSql)
                        End If

                    End If
                End If
            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
            ShowAppHis()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub txtLandHoldID_TextChanged(sender As Object, e As EventArgs) Handles txtLandHoldID.TextChanged
        Dim dtc As New DataTable

        If Mid(txtLandHoldID.Text, 1, 1) = "P" Or Mid(txtLandHoldID.Text, 1, 1) = "F" Then
            cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtLandHoldID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtLandHoldName.Text = ChkNull(dtc.Rows(0).Item("Fullname").ToString)
            End If
        ElseIf Mid(txtLandHoldID.Text, 1, 1) = "C" Then
            cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtLandHoldID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtLandHoldName.Text = ChkNull(dtc.Rows(0).Item("Cust_Name").ToString)
            End If
        ElseIf Mid(txtLandHoldID.Text, 1, 2) = "LP" Or Mid(txtLandHoldID.Text, 1, 2) = "LF" Then
            cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtLandHoldID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtLandHoldName.Text = ChkNull(dtc.Rows(0).Item("Fullname").ToString)
            End If
        ElseIf Mid(txtLandHoldID.Text, 1, 2) = "LC" Then
            cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtLandHoldID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtLandHoldName.Text = ChkNull(dtc.Rows(0).Item("Cust_Name").ToString)
            End If
        End If
    End Sub

    Private Sub txtCondoHoldID_TextChanged(sender As Object, e As EventArgs) Handles txtCondoHoldID.TextChanged
        Dim dtc As New DataTable

        If Mid(txtCondoHoldID.Text, 1, 1) = "P" Or Mid(txtCondoHoldID.Text, 1, 1) = "F" Then
            cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtCondoHoldID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtCondoHoldName.Text = ChkNull(dtc.Rows(0).Item("Fullname").ToString)
            End If
        ElseIf Mid(txtCondoHoldID.Text, 1, 1) = "C" Then
            cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtCondoHoldID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtCondoHoldName.Text = ChkNull(dtc.Rows(0).Item("Cust_Name").ToString)
            End If
        ElseIf Mid(txtCondoHoldID.Text, 1, 2) = "LP" Or Mid(txtCondoHoldID.Text, 1, 2) = "LF" Then
            cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtCondoHoldID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtCondoHoldName.Text = ChkNull(dtc.Rows(0).Item("Fullname").ToString)
            End If
        ElseIf Mid(txtCondoHoldID.Text, 1, 2) = "LC" Then
            cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtCondoHoldID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtCondoHoldName.Text = ChkNull(dtc.Rows(0).Item("Cust_Name").ToString)
            End If
        End If
    End Sub

    Private Sub btnSaveAttach_Click(sender As Object, e As EventArgs) Handles btnSaveAttach.Click

        If Trim(lblAppID.Text) = "" Then
            MsgBox("Please Create App ID First", MsgBoxStyle.Information)
            lblAppID.Focus()
            Exit Sub
        End If

        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Try
            BeginTran()

            cSql = "Delete pAppAttach where AppID='" & Trim(lblAppID.Text) & "' "
            GetExecuteNonQueryTran(cSql)

            Dim pFile As String = ""
            Dim pFile2 As String = ""
            Dim pFileName As String = ""
            Dim pDesc As String = ""
            Dim pLink As String = ""
            Dim pPurpose As String = ""
            Dim Newfile As String = ""
            Dim oppathsave As String = "\Loan\AppEntry\" & lblAppID.Text & "\"
            Dim cDesPath As String = cPathPic & oppathsave
            Dim cSeq As Integer = 0

            For i = 0 To dgvPicture.RowCount - 1
                If i >= 1 Then
                    cSeq = cSeq + 1
                End If
                pFile = dgvPicture.Rows(i).Cells(0).Value
                pFileName = dgvPicture.Rows(i).Cells(1).Value
                'pFileName = ModForLoan.FindFileName(pFile)
                pDesc = ChkNull(dgvPicture.Rows(i).Cells(2).Value)
                pLink = ChkNull(dgvPicture.Rows(i).Cells(3).Value)
                pPurpose = ChkNull(dgvPicture.Rows(i).Cells(4).Value)
                pLink = pLink.Replace("'", "''")
                If pFile <> "" Then
                    If pFile <> cDesPath & pFileName Then
                        pFile2 = modCommon.fFindName(pFile, oppathsave)
                        dgvPicture.Rows(i).Cells(0).Value = pFile2
                    End If
                    'If pFile <> Newfile Then
                    '    SavePathFile(pFile, oppathsave)
                    'End If
                End If
                cSql = "insert into pAppAttach (AppID,SeqNo,PictureFile,Description,GoogleLink,Purpose," _
                    & "UpdateDate,UpdateUser) values ('" & Trim(lblAppID.Text) & "','" & Trim(cSeq) & "','" _
                    & Trim(pFileName) & "','" & Trim(pDesc) & "','" & Trim(pLink) & "','" & Trim(pPurpose) & "','" _
                    & GetSaveDate() & "','" & cUserID & "')"
                GetExecuteNonQueryTran(cSql)

            Next i

            CommitTran()

            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub MenuSignCon_Click(sender As Object, e As EventArgs) Handles MenuSignCon.Click
        pnConfirmLoan.Visible = True
        pnConfirmLoan.Location = New Point(108, 150)
        pnConfirmLoan.Size = New Size(710, 321)
        pnConfirmLoan.BringToFront()
        If FindId = "PRINT" Then
            lblConfirm.Text = " Print Contract              "
        Else
            lblConfirm.Text = " Complete Contract        "
        End If
    End Sub

    Private Sub MenuMenuPrintCon_Click(sender As Object, e As EventArgs) Handles MenuPrintCon.Click
        pnConfirmLoan.Visible = True
        pnConfirmLoan.Location = New Point(108, 150)
        pnConfirmLoan.Size = New Size(710, 321)
        pnConfirmLoan.BringToFront()
        If FindId = "PRINT" Then
            lblConfirm.Text = " Print Contract              "
        Else
            lblConfirm.Text = " Complete Contract        "
        End If
    End Sub

    Private Sub btnCompromise_Click(sender As Object, e As EventArgs) Handles btnCompromise.Click
        'PanelCompromise.Visible = True
        'PanelCompromise.BringToFront()
        'PanelCompromise.Location = New Point(3, 5)
        PanelCompromise.Enabled = True
    End Sub

    Private Sub btnClosePrintC_Click(sender As Object, e As EventArgs) Handles btnClosePrintC.Click
        pnlReport.Visible = False
    End Sub

    Private Sub dgvApproveHis_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvApproveHis.CellDoubleClick
        Dim dtc As New DataTable
        If dgvApproveHis.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If

        With dgvApproveHis.CurrentRow
            If .Cells(3).Value.ToString = "" Then
                MaskAppMeet.Text = ""
            Else
                MaskAppMeet.Text = GridReadDate(.Cells(3).Value.ToString)
            End If
            txtMeetTime.Text = ChkNull(.Cells(4).Value.ToString)
            txtMeetAg.Text = ChkNull(.Cells(5).Value.ToString)
            cmbAppvBy.Text = ChkNull(.Cells(8).Value.ToString)
            txtAppInfoRem.Text = ChkNull(.Cells(11).Value.ToString)
            If ChkNull(.Cells(14).Value.ToString) = "A" Then
                rbApprove.Checked = True
            ElseIf ChkNull(.Cells(14).Value.ToString) = "R" Then
                rbReject.Checked = True
            End If

            If ChkNull(.Cells(16).Value.ToString) = "N" Then
                rbReview.Checked = True
            ElseIf ChkNull(.Cells(16).Value.ToString) = "T" Then
                rbCancel.Checked = True
            End If
        End With

    End Sub

    Private Sub btnClosePnSendB_Click(sender As Object, e As EventArgs) Handles btnClosePnSendB.Click
        pnSendbackRem.Visible = False
    End Sub

    Private Sub btnSendBackConfirm_Click(sender As Object, e As EventArgs) Handles btnSendBackConfirm.Click
        Dim ckApp As String = ""
        Dim ckTerm As String = ""
        Dim ckCA As String = ""
        Dim ckColl As String = ""
        Dim ckOther As String = ""
        Dim NewcSeq As Integer

        If chkAppForm.Checked = True Then
            ckApp = "Y"
        Else
            ckApp = "N"
        End If

        If chkCreditBu.Checked = True Then
            ckTerm = "Y"
        Else
            ckTerm = "N"
        End If

        If chkCA.Checked = True Then
            ckCA = "Y"
        Else
            ckCA = "N"
        End If

        If chkCollate.Checked = True Then
            ckColl = "Y"
        Else
            ckColl = "N"
        End If

        If chkOther.Checked = True Then
            ckOther = "Y"
        Else
            ckOther = "N"
        End If

        Dim pSend As String = ""

        Dim cUpdate As String
        Dim cSendStats As String

        cUpdate = GetSaveDate()

        If Trim(cmbSendBackTo.Text) = "" Then
            MsgBox("Please Select SendBack To ", MsgBoxStyle.Information)
            cmbSendBackTo.Focus()
            Exit Sub
        End If

        If cmbSendBackTo.Text = "Loan Application Entry" Then
            cSendStats = "N"
        ElseIf cmbSendBackTo.Text = "Review Loan Application" Then
            cSendStats = "V"
        ElseIf cmbSendBackTo.Text = "Pending Approval Application" Then
            cSendStats = "W"
        End If


        If FindId = "SENDapp" Then
            If MsgBox("Confirm To Send Back?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        ElseIf FindId = "REVIEWapp" Then
            If MsgBox("Confirm To Un-Review ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        ElseIf FindId = "APPROVEapp" Then
            If MsgBox("Confirm to Send Back?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        End If

        Try
            BeginTran()
            If FindId = "SENDapp" Or FindId = "REVIEWapp" Then
                cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    cSql = "update pAppContract set AppStatus='" & Trim(cSendStats) & "',ApplicationFlag='" & Trim(ckApp) & "'," _
                        & "CreditBureauFlag='" & Trim(ckTerm) & "',CAFlag='" & Trim(ckCA) & "'," _
                        & "CollateralFlag='" & Trim(ckColl) & "',OtherFlag='" & Trim(ckOther) & "' where AppID='" & Trim(lblAppID.Text) & "'"
                    GetExecuteNonQueryTran(cSql)
                End If

                'cSql = "select * from pAppSendbackHis where AppID='" & Trim(lblAppID.Text) & "' "
                'dt1 = modCommon.GetExecuteDataTable1(cSql)
                'If dt1.Rows.Count = 0 Then
                cSql = "insert into pAppSendbackHis (AppID,Remark,UpdateDate,SendbackUser,SendbackTo) values ('" & Trim(lblAppID.Text) & "','" & Trim(txtSendBackRem.Text) & "','" _
                  & Trim(GetSaveDate) & "','" & Trim(cUserID) & "','" & Trim(cmbSendBackTo.Text) & "')"
                GetExecuteNonQueryTran(cSql)
                'Else
                '    cSql = "update pAppSendbackHis set Remark='" & Trim(txtSendBackRem.Text) & "',UpdateDate='" & Trim(GetSaveDate) & "'," _
                '            & "SendbackUser='" & Trim(cUserID) & "' where AppID='" & Trim(lblAppID.Text) & "'"
                '    GetExecuteNonQueryTran(cSql)
                'End If

                pnSendbackRem.Visible = False
                PanelChkList.Visible = False
                btnSend.Enabled = False
            ElseIf FindId = "APPROVEapp" Then

                cSql = "update pAppContract set Appstatus='" & Trim(cSendStats) & "' where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)

                'cSql = "select * from pAppSendbackHis where AppID='" & Trim(lblAppID.Text) & "' "
                'dt1 = modCommon.GetExecuteDataTable1(cSql)
                'If dt1.Rows.Count = 0 Then
                cSql = "insert into pAppSendbackHis (AppID,Remark,UpdateDate,SendbackUser,SendbackTo) values ('" & Trim(lblAppID.Text) & "','" & Trim(txtSendBackRem.Text) & "','" _
                  & Trim(GetSaveDate) & "','" & Trim(cUserID) & "','" & Trim(cmbSendBackTo.Text) & "')"
                GetExecuteNonQueryTran(cSql)
                'Else
                '    cSql = "update pAppSendbackHis set Remark='" & Trim(txtSendBackRem.Text) & "',UpdateDate='" & Trim(GetSaveDate) & "'," _
                '            & "SendbackUser='" & Trim(cUserID) & "' where AppID='" & Trim(lblAppID.Text) & "'"
                '    GetExecuteNonQueryTran(cSql)
                'End If
                pnSendbackRem.Visible = False
                PanelChkList.Visible = False
                BtnBack.Enabled = False
                BtnApprove.Enabled = False
            End If

            CommitTran()
            If FindId = "SENDapp" Or FindId = "APPROVEapp" Then
                MsgBox("Send Back Completed", MsgBoxStyle.Information)
            ElseIf FindId = "REVIEWapp" Then
                MsgBox("Un-Review Completed", MsgBoxStyle.Information)
            End If
            ShowSendBackHistory()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnSendBackHis_Click(sender As Object, e As EventArgs) Handles btnSendBackHis.Click
        pnSendBackHis.Visible = True
        pnSendBackHis.BringToFront()
        pnSendBackHis.Location = New Point(110, 71)
    End Sub

    Private Sub btnSendBackHisClose_Click(sender As Object, e As EventArgs) Handles btnSendBackHisClose.click
        pnSendBackHis.Visible = False
    End Sub

    Private Sub BtnAdjust_Click(sender As Object, e As EventArgs) Handles BtnAdjust.Click
        Dim cFrm As New frmChangeIntAdjust
        Dim xNewDate As Date
        Dim xSTRDate As String = ""
        xSTRDate = MaskNewExpDate.Value.ToString("yyyy/MM/dd", engDateFormat)
        If Val(Mid(xSTRDate, 1, 4)) > 2500 Then
            xSTRDate = Val(Mid(xSTRDate, 1, 4)) - 543 & Mid(xSTRDate, 5, 6)
            xNewDate = CDate(xSTRDate)
        Else
            xNewDate = MaskNewExpDate.Value
        End If

        cFrm.FindId = lblAppID.Text
        cFrm.FindConId = lblConNo.Text
        cFrm.FindFrom = FindId
        cFrm.FindNewExp = xNewDate
        cFrm.FindEvent = txtSubEvent.text
        cFrm.ShowDialog()
        ShowIntRate()
        PanelMulti.Enabled = False
    End Sub

    Private Sub PrintExtend1()
        Me.Cursor = Cursors.WaitCursor

        Dim pCIFName As String = ""
        Dim pConDate As String = ""
        Dim pAddress As String = ""
        Dim pAddNo As String = ""
        Dim pPost As String = ""
        Dim pTumbon As String = ""
        Dim pAumphur As String = ""
        Dim pProvince As String = ""
        Dim pTelNo As String = ""
        Dim pTname As String = ""
        Dim pFname As String = ""
        Dim pLname As String = ""

        Dim pSignCIFName As String = ""

        Dim pCIFName1 As String = ""
        Dim pAddress1 As String = ""
        Dim pAddNo1 As String = ""
        Dim pPost1 As String = ""
        Dim pTumbon1 As String = ""
        Dim pAumphur1 As String = ""
        Dim pProvince1 As String = ""
        Dim pTelNo1 As String = ""
        Dim pTname1 As String = ""
        Dim pFname1 As String = ""
        Dim pLname1 As String = ""
        Dim pConDate1 As String = ""

        Dim pCIFName2 As String = ""
        Dim pAddress2 As String = ""
        Dim pAddNo2 As String = ""
        Dim pPost2 As String = ""
        Dim pTumbon2 As String = ""
        Dim pAumphur2 As String = ""
        Dim pProvince2 As String = ""
        Dim pTelNo2 As String = ""
        Dim pTname2 As String = ""
        Dim pFname2 As String = ""
        Dim pLname2 As String = ""

        Dim pCIFName3 As String = ""
        Dim pAddress3 As String = ""
        Dim pAddNo3 As String = ""
        Dim pPost3 As String = ""
        Dim pTumbon3 As String = ""
        Dim pAumphur3 As String = ""
        Dim pProvince3 As String = ""
        Dim pTelNo3 As String = ""
        Dim pTname3 As String = ""
        Dim pFname3 As String = ""
        Dim pLname3 As String = ""

        Dim xMLR As String = ""
        Dim xFixed As String = ""

        Dim pDateofpay As String = ""

        Dim timeApp As String = ""
        Dim timeExp As String = ""

        Dim cPeriodAMT As String = ""
        Dim cPeriodAmtTH As String = ""

        Dim pFullCIFName As String = ""
        Dim pFullCIFName1 As String = ""
        Dim pFullCIFName2 As String = ""
        Dim pFullCIFName3 As String = ""
        Dim pCoFullName As String = ""

        Dim pExtendSeq As String = ""
        pExtendSeq = txtExtendSeq.Text

        Dim timeEvent As String = MaskAppDate.Value.ToString("dd/MM/yyyy", THDateFormat)

        Dim timeFirstPay As String = ""
        If MaskFirstPay.Checked = True Then
            timeFirstPay = MaskFirstPay.Value.ToString("dd/MM/yyyy", THDateFormat)
        End If
        Dim timeExpiry As String = ""
        If MaskExpiry.Checked = True Then
            timeExpiry = MaskExpiry.Value.ToString("dd/MM/yyyy", THDateFormat)
        End If
        Dim timeFirst As String = ""

        timeApp = timeEvent

        Dim pLoanType As String = ""
        Dim pTestLoanType As String = ""
        pTestLoanType = CmbLoanType.Text
        'Dim locationStart As Integer = InStr(pTestLoanType, ":")
        Dim pLength1 As Integer = pTestLoanType.Length
        pLoanType = Mid(pTestLoanType, 4, pLength1)

        Dim pLoanPurpose As String = ""
        pLoanPurpose = Trim(txtPurpose.Text)
        ' 4 , 8
        Dim cAppID As String = ""
        cAppID = lblAppID.Text

        cSql = "select * from pAppContract where AppID ='" & lblAppID.Text & "' and StartDate is NOT NULL "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count <= 0 Then
            MsgBox("Please Confirm the Start Date Before Print", MsgBoxStyle.Information)
            Me.Cursor = Cursors.Default
            pnConfirmLoan.Visible = True
            pnConfirmLoan.Location = New Point(108, 170)
            pnConfirmLoan.Size = New Size(681, 274)
            pnConfirmLoan.BringToFront()
            If FindId = "SIGNcontract" Then
                lblConfirm.Text = " Complete Contract"
            ElseIf FindId = "PRINT" Then
                lblConfirm.Text = " Print Contract"
            End If
            Exit Sub
        End If
        dt2.Dispose()

        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")

        cSql = "select * from View_Contract where AppID ='" & lblAppID.Text & "' And AppCIFNo ='" & txtCustID.Text & "'  "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            For b As Integer = 0 To dt1.Rows.Count - 1
                If b = 0 Then
                    pTname = ChkNull(dt1.Rows(b).Item("CIFTitle"))
                    pFname = ChkNull(dt1.Rows(b).Item("CIFName"))
                    pLname = ChkNull(dt1.Rows(b).Item("CIFLName"))
                    If pTname = "" Then
                        pCIFName = ""
                        pSignCIFName = ""
                        pFullCIFName = ""
                    Else
                        pCIFName = pTname + pFname + " " + pLname + " " + "อยู่บ้านเลขที่ "
                        pSignCIFName = pTname + pFname + " " + pLname
                        pFullCIFName = pTname + pFname + " " + pLname
                    End If
                    pAddress = ChkNull(dt1.Rows(b).Item("CIFAddName"))
                    pTumbon = ChkNull(dt1.Rows(b).Item("CIFTumbon"))
                    pAumphur = ChkNull(dt1.Rows(b).Item("CIFAumper"))
                    pProvince = ChkNull(dt1.Rows(b).Item("CIFProvince"))
                    pTelNo = ChkNull(dt1.Rows(b).Item("CIFTel"))
                    pPost = ChkNull(dt1.Rows(b).Item("CIFPost"))

                    Dim chis1 As String = ""
                    Dim dDate1 As Date = CDate(GetSaveDate())
                    chis1 = dDate1.ToString("yyyyMMdd", engDateFormat)
                    pConDate1 = ShowDateTH(chis1)

                    pTname1 = ChkNull(dt1.Rows(b).Item("bCIFTitle"))
                    pFname1 = ChkNull(dt1.Rows(b).Item("bCIFName"))
                    pLname1 = ChkNull(dt1.Rows(b).Item("bCIFLName"))
                    If pTname1 = "" Then
                        pCIFName1 = ""
                    Else
                        pCIFName1 = pTname1 + pFname1 + " " + pLname1 + " " + "อยู่บ้านเลขที่ "
                        pFullCIFName1 = pTname1 + pFname1 + " " + pLname1
                    End If
                    pAddress1 = ChkNull(dt1.Rows(b).Item("bCIFAddName"))
                    pTumbon1 = ChkNull(dt1.Rows(b).Item("bCIFTumbon"))
                    pAumphur1 = ChkNull(dt1.Rows(b).Item("bCIFAumper"))
                    pProvince1 = ChkNull(dt1.Rows(b).Item("bCIFProvince"))
                    pTelNo1 = ChkNull(dt1.Rows(b).Item("bCIFTel"))
                    pPost1 = ChkNull(dt1.Rows(b).Item("bCIFPost"))

                ElseIf b = 1 Then
                    'pConDate1 = ChkNull(dt1.Rows(b).Item("Co1AddName"))
                    pTname2 = ChkNull(dt1.Rows(b).Item("bCIFTitle"))
                    pFname2 = ChkNull(dt1.Rows(b).Item("bCIFName"))
                    pLname2 = ChkNull(dt1.Rows(b).Item("bCIFLName"))
                    If pTname2 = "" Then
                        pCIFName2 = ""
                    Else
                        pCIFName2 = pTname2 + pFname2 + " " + pLname2 + " " + "อยู่บ้านเลขที่ "
                        pFullCIFName2 = pTname2 + pFname2 + " " + pLname2
                    End If
                    pAddress2 = ChkNull(dt1.Rows(b).Item("bCIFAddName"))
                    pTumbon2 = ChkNull(dt1.Rows(b).Item("bCIFTumbon"))
                    pAumphur2 = ChkNull(dt1.Rows(b).Item("bCIFAumper"))
                    pProvince2 = ChkNull(dt1.Rows(b).Item("bCIFProvince"))
                    pTelNo2 = ChkNull(dt1.Rows(b).Item("bCIFTel"))
                    pPost2 = ChkNull(dt1.Rows(b).Item("bCIFPost"))

                ElseIf b = 3 Then

                    pTname3 = ChkNull(dt1.Rows(b).Item("bCIFTitle"))
                    pFname3 = ChkNull(dt1.Rows(b).Item("bCIFName"))
                    pLname3 = ChkNull(dt1.Rows(b).Item("bCIFLName"))
                    If pTname3 = "" Then
                        pCIFName3 = ""
                    Else
                        pCIFName3 = pTname3 + pFname3 + " " + pLname3 + " " + "อยู่บ้านเลขที่ "
                        pFullCIFName3 = pTname3 + pFname3 + " " + pLname3
                    End If
                    pAddress3 = ChkNull(dt1.Rows(b).Item("bCIFAddName"))
                    pTumbon3 = ChkNull(dt1.Rows(b).Item("bCIFTumbon"))
                    pAumphur3 = ChkNull(dt1.Rows(b).Item("bCIFAumper"))
                    pProvince3 = ChkNull(dt1.Rows(b).Item("bCIFProvince"))
                    pTelNo3 = ChkNull(dt1.Rows(b).Item("bCIFTel"))
                    pPost3 = ChkNull(dt1.Rows(b).Item("bCIFPost"))
                End If
            Next
        End If

        Dim cLoanMonth As String = ""
        cSql = "select * from pAppContract where AppID ='" & lblAppID.Text & "' And AppCIFNo ='" & txtCustID.Text & "'  "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If Not IsDBNull(dt1.Rows(0).Item("ExpiryDate")) Then
                timeExp = dt1.Rows(0).Item("ExpiryDate")
                timeExp = Mid(timeExp, 1, 2) & "/" & Mid(timeExp, 4, 2) & "/" & Mid(timeExp, 7, 4) + 543
            Else
                timeExp = ""
            End If

            pDateofpay = ChkNull(dt1.Rows(0).Item("DayOfPayment"))
            If pDateofpay = "99" Then
                pDateofpay = "สุดท้าย"
            End If
            cLoanMonth = ChkNull(dt1.Rows(0).Item("LoanMonth"))
        End If

        'Opens the Word template document
        'Using document As WordDocument = New WordDocument("C:\Users\Suwat\source\repos\mailmerge\mailmerge\mailmerge.docx")
        Dim pLoanAmt As String = ""
        Dim pLoanAmtTH As String = ""
        pLoanAmt = txtAppAmount.Text
        pLoanAmtTH = GetAmtThaiWord(Format(pLoanAmt))

        Dim pIntInfo As String = ""
        Dim pIntShow As String = ""
        Dim pCurintRate As String = ""
        Dim pIntMinAndMax As String = ""
        Dim N As Integer = 0
        'forextend2 word
        Dim xIntInfo As String = ""
        Dim xIntShow As String = ""
        Dim xPeriodAmtCal As Double
        Dim xPeriodAmt As String = ""
        Dim xPeiordAmtTH As String = ""

        cSql = "Select * from  pAppInterestRate where AppID ='" & lblAppID.Text & "' "
        dt1 = GetExecuteDataTable1(cSql)
        Dim i As Integer = 0
        For i = 0 To dt1.Rows.Count - 1
            Dim lastrow As Integer = 0
            Dim pMin As String = ""
            Dim pMax As String = ""
            Dim pIntType As String = ""
            Dim pSpread As String = ""
            Dim pBaseInt As String = ""
            Dim pSumIntrate As String = ""
            Dim pSumIntFix As String = ""
            Dim pPeriodAmt As String = ""

            N = i + 1

            lastrow = dt1.Rows.Count - 1

            pMin = dt1.Rows(i).Item("MinNo")
            pMax = dt1.Rows(i).Item("MaxNo")
            pIntType = dt1.Rows(i).Item("RateType")
            pSpread = ChkNumber(dt1.Rows(i).Item("Spread"))
            pBaseInt = ChkNumber(dt1.Rows(i).Item("IntRate"))
            pSumIntrate = ChkNumber(dt1.Rows(0).Item("IntRate"))
            pPeriodAmt = ShowNumber(dt1.Rows(i).Item("PeriodAmt"))

            If pIntType = "MLR" Then
                If Mid(pSpread, 1, 1) = "-" Then
                    xMLR = pSpread
                ElseIf Mid(pSpread, 1, 1) <> "-" Then
                    xMLR = "+ " & pSpread
                End If
                xFixed = " - "
            ElseIf pIntType = "fixed" Or pIntType = "MLRF" Then
                xMLR = " - "
                xFixed = pBaseInt
            End If

            If i <> lastrow Then
                pIntShow = "(" & N & ")" & " " & vbTab & "ตั้งแต่เดือนที่" & " " & pMin & " " & "ถึงเดือนที่" & " " & pMax & " " & "ชำระดอกเบี้ยในอัตราดอกเบี้ย" & " " &
                            pIntType & " " & pSpread & " " & "ด้วยอัตราร้อยละ" & " " & pBaseInt & " " & "ต่อปี" & vbCrLf
                xIntShow = ""
            ElseIf i = lastrow Then
                pIntShow = "(" & N & ")" & " " & vbTab & "ตั้งแต่เดือนที่" & " " & pMin & " " & "ถึงเดือนที่" & " " & pMax & " " & "ชำระดอกเบี้ยในอัตราดอกเบี้ย" & " " &
                            pIntType & " " & pSpread & " " & "ด้วยอัตราร้อยละ" & " " & pBaseInt & " " & "ต่อปี"
                xIntShow = ""
            End If
            pIntInfo += pIntShow
            xIntInfo += xIntShow
            pCurintRate = pSumIntrate
            If pCurintRate <> "" Then
                pCurintRate = ShowNumber(pCurintRate, 2)
            End If
            pIntMinAndMax = pMin & " - " & ChkNumber(pMax) - 1
            cPeriodAMT = pPeriodAmt
            cPeriodAmtTH = GetAmtThaiWord(cPeriodAMT)
            xPeriodAmtCal += pPeriodAmt
            dt1.Dispose()

        Next

        xPeriodAmt = xPeriodAmtCal.ToString
        xPeriodAmt = ShowNumber(xPeriodAmt, 2)
        xPeiordAmtTH = GetAmtThaiWord(xPeriodAmt)

        Dim pCollInfo As String = ""
        Dim pCollShow As String = ""
        Dim N2 As Integer = 0
        cSql = "Select * from  View_appCollateral where AppID ='" & lblAppID.Text & "' "
        dt1 = GetExecuteDataTable1(cSql)
        Dim k As Integer = 0
        For k = 0 To dt1.Rows.Count - 1
            Dim lastrow As Integer = 0
            Dim pDeedNo As String = ""
            Dim pLandNo As String = ""
            Dim pSurvey As String = ""
            Dim ppTambol As String = ""
            Dim ppAumphur As String = ""
            Dim ppProvince As String = ""

            N2 = k + 1

            lastrow = dt1.Rows.Count - 1

            pDeedNo = ChkNull(dt1.Rows(k).Item("DeedNo"))
            pLandNo = ChkNull(dt1.Rows(k).Item("LandNo"))
            pSurvey = ChkNull(dt1.Rows(k).Item("SurveyPage"))
            ppTambol = ChkNull(dt1.Rows(k).Item("Tambol"))
            ppAumphur = ChkNull(dt1.Rows(k).Item("Aumphur"))
            ppProvince = ChkNull(dt1.Rows(k).Item("Province"))

            If k = 0 Then
                pCollShow = "(" & N2 & ")" & " " & vbTab & "ดำเนินการให้มีการจดทะเบียนจำนองลำดับหนึ่งที่ดิน โฉนดที่ดินเลขที่ " & " " & pDeedNo & " " & "เลขที่ดิน " & " " & pLandNo & " " & "หน้าสำรวจ" & " " &
                            pSurvey & " ตำบล " & ppTambol & " อำเภอ " & ppAumphur & " จังหวัด " & ppProvince & " พร้อมสิ่งปลูกสร้างที่มีอยู่แล้วในขณะนี้ และ/หรือที่จะมีขึ้น " &
                             "ในภายหน้าบนที่ดินดังกล่าวให้ไว้แก่ผู้ให้กู้ในวงเงินจำนอง รูปแบบ และสาระสำคัญตามแบบสัญญาที่ผู้ให้กู้กำหนด " & vbCrLf
            ElseIf k <> 0 Then
                pCollShow = "(" & N2 & ")" & " " & vbTab & "ดำเนินการให้มีการจดทะเบียนจำนองเพิ่มหลักทรัพย์ไม่เพิ่มวงเงิน โฉนดที่ดินเลขที่ " & " " & pDeedNo & " " & "เลขที่ดิน " & " " & pLandNo & " " & "หน้าสำรวจ" & " " &
                            pSurvey & " ตำบล " & ppTambol & " อำเภอ " & ppAumphur & " จังหวัด " & ppProvince & " พร้อมสิ่งปลูกสร้างที่มีอยู่แล้วในขณะนี้ และ/หรือที่จะมีขึ้น " &
                             "ในภายหน้าบนที่ดินดังกล่าวให้ไว้แก่ผู้ให้กู้ในวงเงินจำนอง รูปแบบ และสาระสำคัญตามแบบสัญญาที่ผู้ให้กู้กำหนด " & vbCrLf
            End If
            pCollInfo += pCollShow
            dt1.Dispose()

        Next

        '' เฉพาะเช่าซื้อ
        Dim xName As String = ""
        Dim xCount As String = ""
        Dim xDAddress As String = ""
        Dim xDeedNo As String = ""
        Dim xSubInfo As String = ""
        Dim xTotalArea As Double
        Dim xSquareType As String = ""
        Dim ppxTambol As String = ""
        Dim ppxAumphur As String = ""
        Dim ppxProvince As String = ""

        cSql = "Select * from  View_appCollateral where AppID ='" & lblAppID.Text & "' "
        dt1 = GetExecuteDataTable1(cSql)
        Dim z As Integer = 0
        For z = 0 To dt1.Rows.Count - 1

            Dim pTotalArea As Double
            Dim pDeedNo As String = ""
            Dim pSurvey As String = ""
            Dim lastrow As Integer = 0
            Dim pLastDeed As String = ""
            Dim lastdata As Integer = 0

            lastrow = dt1.Rows.Count - 1

            If ChkNull(dt1.Rows(z).Item("CollType")) = "C" Then
                If xDAddress = "" Or xDAddress = "ที่ดิน" Then
                    xDAddress = ChkNull(dt1.Rows(z).Item("CondoName"))
                End If
                pDeedNo = ChkNull(dt1.Rows(z).Item("DeedNo"))
                If z >= 1 Then
                    lastdata = z - 1
                    pLastDeed = ChkNull(dt1.Rows(lastdata).Item("DeedNo"))
                End If
                If pLastDeed = "" Then
                    xDeedNo = pDeedNo
                End If
                If pLastDeed <> pDeedNo Then
                    xDeedNo += "," & pDeedNo
                ElseIf pLastDeed = pDeedNo Then
                    xDeedNo = xDeedNo
                End If
                xCount = " จำนวน " & dt1.Rows.Count & " ห้องชุด "
                pTotalArea = ChkNull(dt1.Rows(z).Item("Area"))
                xTotalArea += pTotalArea
                xSquareType = "ตารางเมตร"

            ElseIf ChkNull(dt1.Rows(z).Item("CollType")) = "L" Then
                xDAddress = "ที่ดิน"
                pDeedNo = ChkNull(dt1.Rows(z).Item("DeedNo"))
                If xDeedNo = "" Then
                    xDeedNo = pDeedNo
                End If
                If xDeedNo <> pDeedNo Then
                    xDeedNo += "," & pDeedNo
                ElseIf xDeedNo = pDeedNo Then
                    xDeedNo = xDeedNo
                End If
                xCount = " จำนวน " & dt1.Rows.Count & " ชุด "
                pTotalArea = ChkNull(dt1.Rows(z).Item("TotalWah"))
                xTotalArea += pTotalArea
                xSquareType = "ตารางวา"

            End If

            If ppxTambol = "" Then ppxTambol = ChkNull(dt1.Rows(z).Item("Tambol"))
            If ppxAumphur = "" Then ppxAumphur = ChkNull(dt1.Rows(z).Item("Aumphur"))
            If ppxProvince = "" Then ppxProvince = ChkNull(dt1.Rows(z).Item("Province"))

            xSubInfo = " ตำบล " & ppxTambol & " อำเภอ " & ppxAumphur & " จังหวัด " & ppxProvince

            dt1.Dispose()

        Next

        If xTotalArea <> 0 Then
            xTotalArea = ShowNumber(xTotalArea, 2)
        End If

        Dim xTotalCollBal As String = ""
        Dim xTotalCollBalTH As String = ""
        Dim xTotalCollCal As Double = 0
        cSql = "select * from pAppCollateral where AppID ='" & lblAppID.Text & "' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            Dim w As Integer = 0
            For w = 0 To dt2.Rows.Count - 1
                xTotalCollCal += ChkNull(dt2.Rows(w).Item("CollBalance"))
            Next
            xTotalCollBal = ShowNumber(xTotalCollCal, 2)
            xTotalCollBalTH = GetAmtThaiWord(xTotalCollBal)
        End If
        dt2.Dispose()
        '1 copy and rename template doc
        '2. copy file ไปไว้ใน App/appID/ข้อ 1
        Dim tempFile As String = ""
        Dim pFileName As String = lblAppID.Text
        Dim oppathsave As String = ""
        Dim cDesPath As String = ""
        Dim NewFile As String = ""
        'Dim NewFileName As String = lblAppID.Text & " 1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
        Dim NewFileName As String = ""
        If CmbCollReq.SelectedValue = "01" Then
            NewFileName = lblAppID.Text & "Termสัญญาจำนอง.docx"
        ElseIf CmbCollReq.SelectedValue = "02" Then
            NewFileName = lblAppID.Text & "Termสัญญาขายฝาก.docx"
        ElseIf CmbCollReq.SelectedValue = "03" Then
            NewFileName = lblAppID.Text & "Termสัญญาเช่าซื้อ.docx"
        Else
            NewFileName = lblAppID.Text & " 1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
        End If
        Dim cCollReqWord As String = ""
        If CmbCollReq.SelectedValue = "01" Then
            cCollReqWord = "Termสัญญาจำนอง.docx"
        ElseIf CmbCollReq.SelectedValue = "02" Then
            cCollReqWord = "Termสัญญาขายฝาก.docx"
        ElseIf CmbCollReq.SelectedValue = "03" Then
            cCollReqWord = "Termสัญญาเช่าซื้อ.docx"
        Else
            cCollReqWord = "1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
        End If
        If txtSubEvent.Text = "EXTEND" Then
            'เปลี่ยนเป็นอันใหม่
            cCollReqWord = "TermสัญญาขายฝากExtend1.docx"
            NewFileName = lblAppID.Text & "TermสัญญาขายฝากExtend1.docx"
        Else
            Exit Sub
        End If

        Dim SaveDesPath As String = ""
        Dim cTemp As String = "C:\temp\"
        Dim SaveDesPathTemp As String = cTemp & NewFileName

        oppathsave = "\Loan\AppEntry\" & pFileName & "\"
        cDesPath = cPathDoc & oppathsave
        SaveDesPath = cDesPath & NewFileName

        ''17082021 แก้ให้ลบไฟล์ก่อนที่จะปริ้นใหม่
        If File.Exists(SaveDesPath) Then
            File.Delete(SaveDesPath)
        End If
        If File.Exists(SaveDesPath) Then
            '------เปิด filse
            Process.Start(SaveDesPath)
        Else
            '--------create     
            pAppID = lblAppID.Text
            tempFile = cPathDoc & "\Loan\Form\" & cCollReqWord
            'get file name for save db
            NewFile = cDesPath
            If tempFile <> "" Then
                'เช็คกรณีเปลี่ยนรูป
                If tempFile <> NewFile Then
                    SavePathFile(tempFile, oppathsave)
                    SavePathFileTemp(tempFile, SaveDesPathTemp)
                End If
            End If
            'MsgBox("1")
            Dim xExpDateTHMonth As String = ""

            If MaskStart.Checked = True Then
                Dim timeDay As String = ""
                Dim timeMonth As String = ""
                Dim timeYear As String = ""
                Dim timeStart As String = MaskStart.Value.ToString("dd/MM/yyyy", THDateFormat)
                If Mid(timeEvent, 1, 1) = 0 Then
                    timeDay = Mid(timeEvent, 2, 1)
                ElseIf Mid(timeEvent, 1, 1) <> 0 Then
                    timeDay = Mid(timeEvent, 1, 2)
                End If
                timeMonth = Mid(timeEvent, 4, 2)
                timeMonth = MonthThai(timeMonth)
                timeYear = Mid(timeEvent, 7, 4)

                timeApp = timeDay & " " & timeMonth & " " & timeYear

                If timeFirstPay <> "" Then
                    Dim timeDay2 As String = ""
                    Dim timeMonth2 As String = ""
                    Dim timeYear2 As String = ""

                    If Mid(timeFirstPay, 1, 1) = 0 Then
                        timeDay2 = Mid(timeFirstPay, 2, 1)
                    ElseIf Mid(timeFirstPay, 1, 1) <> 0 Then
                        timeDay2 = Mid(timeFirstPay, 1, 2)
                    End If
                    timeMonth2 = Mid(timeFirstPay, 4, 2)
                    timeMonth2 = MonthThai(timeMonth2)
                    timeYear2 = Mid(timeFirstPay, 7, 4)

                    timeFirst = timeDay2 & " " & timeMonth2 & " " & timeYear2
                End If

                If timeExpiry <> "" Then
                    Dim timeDay3 As String = ""
                    Dim timeMonth3 As String = ""
                    Dim timeYear3 As String = ""

                    If Mid(timeFirstPay, 1, 1) = 0 Then
                        timeDay3 = Mid(timeFirstPay, 2, 1)
                    ElseIf Mid(timeFirstPay, 1, 1) <> 0 Then
                        timeDay3 = Mid(timeFirstPay, 1, 2)
                    End If
                    timeMonth3 = Mid(timeFirstPay, 4, 2)
                    timeMonth3 = MonthThai(timeMonth3)
                    timeYear3 = Mid(timeFirstPay, 7, 4)

                    xExpDateTHMonth = timeDay3 & " " & timeMonth3 & " " & timeYear3
                End If
            End If

            If pFullCIFName1 <> "" Then
                pCoFullName = "(" & pFullCIFName1 & ")" & vbCrLf
            ElseIf pFullCIFName2 <> "" Then
                pCoFullName = pCoFullName & vbCrLf & "(" & pFullCIFName2 & ")" & vbCrLf
            ElseIf pFullCIFName3 <> "" Then
                pCoFullName = pCoFullName & vbCrLf & "(" & pFullCIFName3 & ")"
            End If

            Dim xExtendCond1 As String = ""
            If ChkNumber(txtExtendPeriod.Text) >= 2 Then
                xExtendCond1 = "ข้อ 1. แห่งบันทึกข้อตกลงฯ นี้ เป็นเงินจำนวน " & xPeriodAmt & ".-บาท (" & xPeiordAmtTH & ") " & vbCrLf & "
                                หากได้มีการขยายกำหนดเวลาไถ่ออกไปอีกคราวตามข้อ 1. แห่งบันทึกข้อตกลงฯ นี้ ให้กับผู้ขายฝาก และผู้ขาย " & vbCrLf & "
                                ฝากไม่ได้ค้างชำระสินไถ่เพิ่มเติมจากการที่ผู้รับซื้อฝากขยายกำหนดเวลาไถ่ให้กับผู้ขายฝากในคราวนี้ สินไถ่ที่  " & vbCrLf & "
                                ผู้ขายฝากต้องชำระเมื่อครบกำหนดไถ่ในคราวที่สุดนั้น คิดเป็นเงินจำนวน " & pLoanAmt & ".-บาท (" & pLoanAmtTH & ")"
            End If

            Dim xExtendAddress1 As String = ""

            cSql = "Select * from  View_appCollateral where AppID ='" & lblAppID.Text & "' "
            dt1 = GetExecuteDataTable1(cSql)
            Dim a As Integer = 0
            For a = 0 To dt1.Rows.Count - 1

                Dim pTotalArea As Double = 0
                Dim pDeedNo As String = ""
                Dim pSurvey As String = ""
                Dim lastrow As Integer = 0
                Dim pLastDeed As String = ""
                Dim lastdata As Integer = 0

                Dim oDeedNo As String = ""
                Dim oLandNo As String = ""
                Dim oSurveyPage As String = ""
                Dim oTambol As String = ""
                Dim oAumphur As String = ""
                Dim oProvince As String = ""
                Dim oCollType As String = ""
                Dim oCondoName As String = ""
                Dim oBuildNo As String = ""
                Dim oRegistNo As String = ""

                Dim exTambol As String = ""
                Dim exAumphur As String = ""
                Dim exProvince As String = ""

                oCollType = ChkNull(dt1.Rows(a).Item("CollType").ToString)
                oDeedNo = ChkNull(dt1.Rows(a).Item("DeedNo").ToString)
                oLandNo = ChkNull(dt1.Rows(a).Item("LandNo").ToString)
                oSurveyPage = ChkNull(dt1.Rows(a).Item("SurveyPage").ToString)

                oProvince = ChkNull(dt1.Rows(a).Item("Province").ToString)
                oAumphur = ChkNull(dt1.Rows(a).Item("Aumphur").ToString)
                oTambol = ChkNull(dt1.Rows(a).Item("Tambol").ToString)

                oBuildNo = ChkNull(dt1.Rows(a).Item("BuildNo").ToString)
                oRegistNo = ChkNull(dt1.Rows(a).Item("RegistNo").ToString)

                lastrow = dt1.Rows.Count - 1

                If oCollType = "L" Then
                    xExtendAddress1 = "ที่ดินพร้อมสิ่งปลูกสร้าง ตั้งอยู่บนที่ดินโฉนดเลขที่ " & oDeedNo & " เลขที่ดิน " & oLandNo & " หน้าสำรวจ " & oSurveyPage & " ตำบล" & oTambol & " อำเภอ" & oAumphur & " " & oProvince & ""
                ElseIf oCollType = "C" Then
                    xExtendAddress1 = "คอนโด ตั้งอยู่บนที่ดินโฉนดเลขที่ " & oDeedNo & " เลขที่สิ่งปลูกสร้าง " & oBuildNo & " เลขที่จดทะเบียน " & oRegistNo & " ตำบล" & oTambol & " อำเภอ" & oAumphur & " " & oProvince & ""
                End If
                dt1.Dispose()
            Next

            'เปิดไฟล์จาก C:\temp
            Using document As WordDocument = New WordDocument(SaveDesPathTemp)

                '  MsgBox("Using document ")

                Dim fieldNames As String() = {"ContractNo", "ContDate", "CIFName", "Address", "Tumbol", "Aumphur", "Province", "PostNo", "TelNo",
                                "CIFName1", "Address1", "Tumbol1", "Aumphur1", "Province1", "PostNo1", "TelNo1",
                                "CIFName2", "Address2", "Tumbol2", "Aumphur2", "Province2", "PostNo2", "TelNo2",
                                "CIFName3", "Address3", "Tumbol3", "Aumphur3", "Province3", "PostNo3", "TelNo3", "LoanType", "LoanPurpose",
                                "LoanAmount", "LoanAmountTH", "InterestInfo", "LastIntNo", "CollInfo", "CurIntRate", "DateOfPayment", "ExpiryDate",
                                "intMinMax", "AppID", "PeriodAmt", "PeriodAmtTH", "SignCIFName", "dAddress", "Count", "DeedNo",
                                "SubInfo", "TotalArea", "SquareType", "CollBalance", "CollBalanceTH", "xLoanMonth", "FirstPayDate", "MLRspread",
                                "FixCurintrate", "CIFFullName", "coFullName", "ExtendSeq", "ExtendCondition1", "ExtExpiryDate", "CollAddressEx1"}

                Dim fieldValues As String() = {lblConNo.Text, timeApp, pCIFName, pAddress, pTumbon, pAumphur, pProvince, pPost, pTelNo,
                               pCIFName1, pAddress1, pTumbon1, pAumphur1, pProvince1, pPost1, pTelNo1,
                               pCIFName2, pAddress2, pTumbon2, pAumphur2, pProvince2, pPost2, pTelNo2,
                               pCIFName3, pAddress3, pTumbon3, pAumphur3, pProvince3, pPost3, pTelNo3,
                               pLoanType, pLoanPurpose, pLoanAmt, pLoanAmtTH, pIntInfo, "(" & N + 1 & ")", pCollInfo, pCurintRate, pDateofpay, timeExp,
                               pIntMinAndMax, cAppID, cPeriodAMT, cPeriodAmtTH, pSignCIFName, xDAddress, xCount, xDeedNo,
                               xSubInfo, xTotalArea, xSquareType, xTotalCollBal, xTotalCollBalTH, cLoanMonth, timeFirst, xMLR, xFixed,
                               pFullCIFName, pCoFullName, pExtendSeq, xExtendCond1, xExpDateTHMonth, xExtendAddress1}

                document.MailMerge.Execute(fieldNames, fieldValues)

                '--save ที่ C:\temp\
                document.Save(SaveDesPathTemp)

                '---copy c:\temp --> \Loan\AppEntry
                SavePathFileTemp(SaveDesPathTemp, SaveDesPath)

                'เปิดไฟล์ที่  \Loan\AppEntry
                Process.Start(SaveDesPathTemp)

            End Using
        End If
        Me.Cursor = Cursors.Default

    End Sub

    Private Sub PrintExtend2()
        Me.Cursor = Cursors.WaitCursor

        Dim pCIFName As String = ""
        Dim pConDate As String = ""
        Dim pAddress As String = ""
        Dim pAddNo As String = ""
        Dim pPost As String = ""
        Dim pTumbon As String = ""
        Dim pAumphur As String = ""
        Dim pProvince As String = ""
        Dim pTelNo As String = ""
        Dim pTname As String = ""
        Dim pFname As String = ""
        Dim pLname As String = ""

        Dim pSignCIFName As String = ""

        Dim pCIFName1 As String = ""
        Dim pAddress1 As String = ""
        Dim pAddNo1 As String = ""
        Dim pPost1 As String = ""
        Dim pTumbon1 As String = ""
        Dim pAumphur1 As String = ""
        Dim pProvince1 As String = ""
        Dim pTelNo1 As String = ""
        Dim pTname1 As String = ""
        Dim pFname1 As String = ""
        Dim pLname1 As String = ""
        Dim pConDate1 As String = ""

        Dim pCIFName2 As String = ""
        Dim pAddress2 As String = ""
        Dim pAddNo2 As String = ""
        Dim pPost2 As String = ""
        Dim pTumbon2 As String = ""
        Dim pAumphur2 As String = ""
        Dim pProvince2 As String = ""
        Dim pTelNo2 As String = ""
        Dim pTname2 As String = ""
        Dim pFname2 As String = ""
        Dim pLname2 As String = ""

        Dim pCIFName3 As String = ""
        Dim pAddress3 As String = ""
        Dim pAddNo3 As String = ""
        Dim pPost3 As String = ""
        Dim pTumbon3 As String = ""
        Dim pAumphur3 As String = ""
        Dim pProvince3 As String = ""
        Dim pTelNo3 As String = ""
        Dim pTname3 As String = ""
        Dim pFname3 As String = ""
        Dim pLname3 As String = ""

        Dim pFullCIFName As String = ""
        Dim pFullCIFName1 As String = ""
        Dim pFullCIFName2 As String = ""
        Dim pFullCIFName3 As String = ""
        Dim pCoFullName As String = ""

        Dim xMLR As String = ""
        Dim xFixed As String = ""
        Dim pExtendSeq As String = ""
        pExtendSeq = txtExtendSeq.Text
        Dim pDateofpay As String = ""

        Dim timeApp As String = ""
        Dim timeExp As String = ""

        Dim cPeriodAMT As String = ""
        Dim cPeriodAmtTH As String = ""

        Dim timeEvent As String = MaskAppDate.Value.ToString("dd/MM/yyyy", THDateFormat)

        Dim timeFirstPay As String = ""
        If MaskFirstPay.Checked = True Then
            timeFirstPay = MaskFirstPay.Value.ToString("dd/MM/yyyy", THDateFormat)
        End If
        Dim timeFirst As String = ""

        timeApp = timeEvent

        Dim pLoanType As String = ""
        Dim pTestLoanType As String = ""
        pTestLoanType = CmbLoanType.Text
        'Dim locationStart As Integer = InStr(pTestLoanType, ":")
        Dim pLength1 As Integer = pTestLoanType.Length
        pLoanType = Mid(pTestLoanType, 4, pLength1)

        Dim pLoanPurpose As String = ""
        pLoanPurpose = Trim(txtPurpose.Text)
        ' 4 , 8
        Dim cAppID As String = ""
        cAppID = lblAppID.Text

        cSql = "select * from pAppContract where AppID ='" & lblAppID.Text & "' and StartDate is NOT NULL "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count <= 0 Then
            MsgBox("Please Confirm the Start Date Before Print", MsgBoxStyle.Information)
            Me.Cursor = Cursors.Default
            pnConfirmLoan.Visible = True
            pnConfirmLoan.Location = New Point(108, 170)
            pnConfirmLoan.Size = New Size(681, 274)
            pnConfirmLoan.BringToFront()
            If FindId = "SIGNcontract" Then
                lblConfirm.Text = " Complete Contract"
            ElseIf FindId = "PRINT" Then
                lblConfirm.Text = " Print Contract"
            End If
            Exit Sub
        End If
        dt2.Dispose()

        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")

        cSql = "select * from View_Contract where AppID ='" & lblAppID.Text & "' And AppCIFNo ='" & txtCustID.Text & "'  "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            For b As Integer = 0 To dt1.Rows.Count - 1
                If b = 0 Then
                    pTname = ChkNull(dt1.Rows(b).Item("CIFTitle"))
                    pFname = ChkNull(dt1.Rows(b).Item("CIFName"))
                    pLname = ChkNull(dt1.Rows(b).Item("CIFLName"))
                    If pTname = "" Then
                        pCIFName = ""
                        pSignCIFName = ""
                        pFullCIFName = ""
                    Else
                        pCIFName = pTname + pFname + " " + pLname + " " + "อยู่บ้านเลขที่ "
                        pSignCIFName = pTname + pFname + " " + pLname
                        pFullCIFName = pTname + pFname + " " + pLname
                    End If
                    pAddress = ChkNull(dt1.Rows(b).Item("CIFAddName"))
                    pTumbon = ChkNull(dt1.Rows(b).Item("CIFTumbon"))
                    pAumphur = ChkNull(dt1.Rows(b).Item("CIFAumper"))
                    pProvince = ChkNull(dt1.Rows(b).Item("CIFProvince"))
                    pTelNo = ChkNull(dt1.Rows(b).Item("CIFTel"))
                    pPost = ChkNull(dt1.Rows(b).Item("CIFPost"))

                    Dim chis1 As String = ""
                    Dim dDate1 As Date = CDate(GetSaveDate())
                    chis1 = dDate1.ToString("yyyyMMdd", engDateFormat)
                    pConDate1 = ShowDateTH(chis1)

                    pTname1 = ChkNull(dt1.Rows(b).Item("bCIFTitle"))
                    pFname1 = ChkNull(dt1.Rows(b).Item("bCIFName"))
                    pLname1 = ChkNull(dt1.Rows(b).Item("bCIFLName"))
                    If pTname1 = "" Then
                        pCIFName1 = ""
                    Else
                        pCIFName1 = pTname1 + pFname1 + " " + pLname1 + " " + "อยู่บ้านเลขที่ "
                        pFullCIFName1 = pTname1 + pFname1 + " " + pLname1
                    End If
                    pAddress1 = ChkNull(dt1.Rows(b).Item("bCIFAddName"))
                    pTumbon1 = ChkNull(dt1.Rows(b).Item("bCIFTumbon"))
                    pAumphur1 = ChkNull(dt1.Rows(b).Item("bCIFAumper"))
                    pProvince1 = ChkNull(dt1.Rows(b).Item("bCIFProvince"))
                    pTelNo1 = ChkNull(dt1.Rows(b).Item("bCIFTel"))
                    pPost1 = ChkNull(dt1.Rows(b).Item("bCIFPost"))

                ElseIf b = 1 Then
                    'pConDate1 = ChkNull(dt1.Rows(b).Item("Co1AddName"))
                    pTname2 = ChkNull(dt1.Rows(b).Item("bCIFTitle"))
                    pFname2 = ChkNull(dt1.Rows(b).Item("bCIFName"))
                    pLname2 = ChkNull(dt1.Rows(b).Item("bCIFLName"))
                    If pTname2 = "" Then
                        pCIFName2 = ""
                    Else
                        pCIFName2 = pTname2 + pFname2 + " " + pLname2 + " " + "อยู่บ้านเลขที่ "
                        pFullCIFName2 = pTname2 + pFname2 + " " + pLname2
                    End If
                    pAddress2 = ChkNull(dt1.Rows(b).Item("bCIFAddName"))
                    pTumbon2 = ChkNull(dt1.Rows(b).Item("bCIFTumbon"))
                    pAumphur2 = ChkNull(dt1.Rows(b).Item("bCIFAumper"))
                    pProvince2 = ChkNull(dt1.Rows(b).Item("bCIFProvince"))
                    pTelNo2 = ChkNull(dt1.Rows(b).Item("bCIFTel"))
                    pPost2 = ChkNull(dt1.Rows(b).Item("bCIFPost"))

                ElseIf b = 3 Then

                    pTname3 = ChkNull(dt1.Rows(b).Item("bCIFTitle"))
                    pFname3 = ChkNull(dt1.Rows(b).Item("bCIFName"))
                    pLname3 = ChkNull(dt1.Rows(b).Item("bCIFLName"))
                    If pTname3 = "" Then
                        pCIFName3 = ""
                    Else
                        pCIFName3 = pTname3 + pFname3 + " " + pLname3 + " " + "อยู่บ้านเลขที่ "
                        pFullCIFName3 = pTname3 + pFname3 + " " + pLname3
                    End If
                    pAddress3 = ChkNull(dt1.Rows(b).Item("bCIFAddName"))
                    pTumbon3 = ChkNull(dt1.Rows(b).Item("bCIFTumbon"))
                    pAumphur3 = ChkNull(dt1.Rows(b).Item("bCIFAumper"))
                    pProvince3 = ChkNull(dt1.Rows(b).Item("bCIFProvince"))
                    pTelNo3 = ChkNull(dt1.Rows(b).Item("bCIFTel"))
                    pPost3 = ChkNull(dt1.Rows(b).Item("bCIFPost"))
                End If
            Next
        End If

        Dim cLoanMonth As String = ""
        cSql = "select * from pAppContract where AppID ='" & lblAppID.Text & "' And AppCIFNo ='" & txtCustID.Text & "'  "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If Not IsDBNull(dt1.Rows(0).Item("ExpiryDate")) Then
                timeExp = dt1.Rows(0).Item("ExpiryDate")
                timeExp = Mid(timeExp, 1, 2) & "/" & Mid(timeExp, 4, 2) & "/" & Mid(timeExp, 7, 4) + 543
            Else
                timeExp = ""
            End If

            pDateofpay = ChkNull(dt1.Rows(0).Item("DayOfPayment"))
            If pDateofpay = "99" Then
                pDateofpay = "สุดท้าย"
            End If
            cLoanMonth = ChkNull(dt1.Rows(0).Item("LoanMonth"))
        End If

        'Opens the Word template document
        'Using document As WordDocument = New WordDocument("C:\Users\Suwat\source\repos\mailmerge\mailmerge\mailmerge.docx")
        Dim pLoanAmt As String = ""
        Dim pLoanAmtTH As String = ""
        pLoanAmt = txtAppAmount.Text
        pLoanAmtTH = GetAmtThaiWord(Format(pLoanAmt))

        Dim pIntInfo As String = ""
        Dim pIntShow As String = ""
        Dim pCurintRate As String = ""
        Dim pIntMinAndMax As String = ""
        Dim N As Integer = 0
        'forextend2 word
        Dim xIntInfo As String = ""
        Dim xIntShow As String = ""
        Dim xPeriodAmtCal As Double
        Dim xPeriodAmt As String = ""
        Dim xPeiordAmtTH As String = ""

        cSql = "Select * from  pAppInterestRate where AppID ='" & lblAppID.Text & "' "
        dt1 = GetExecuteDataTable1(cSql)
        Dim i As Integer = 0
        For i = 0 To dt1.Rows.Count - 1
            Dim lastrow As Integer = 0
            Dim pMin As String = ""
            Dim pMax As String = ""
            Dim pIntType As String = ""
            Dim pSpread As String = ""
            Dim pBaseInt As String = ""
            Dim pSumIntrate As String = ""
            Dim pSumIntFix As String = ""
            Dim pPeriodAmt As String = ""

            N = i + 1

            lastrow = dt1.Rows.Count - 1

            pMin = dt1.Rows(i).Item("MinNo")
            pMax = dt1.Rows(i).Item("MaxNo")
            pIntType = dt1.Rows(i).Item("RateType")
            pSpread = ChkNumber(dt1.Rows(i).Item("Spread"))
            pBaseInt = ChkNumber(dt1.Rows(i).Item("IntRate"))
            pSumIntrate = ChkNumber(dt1.Rows(0).Item("IntRate"))
            pPeriodAmt = ShowNumber(dt1.Rows(i).Item("PeriodAmt"))

            If pIntType = "MLR" Then
                If Mid(pSpread, 1, 1) = "-" Then
                    xMLR = pSpread
                ElseIf Mid(pSpread, 1, 1) <> "-" Then
                    xMLR = "+ " & pSpread
                End If
                xFixed = " - "
            ElseIf pIntType = "fixed" Or pIntType = "MLRF" Then
                xMLR = " - "
                xFixed = pBaseInt
            End If

            If i <> lastrow Then
                pIntShow = "(" & N & ")" & " " & vbTab & "ตั้งแต่เดือนที่" & " " & pMin & " " & "ถึงเดือนที่" & " " & pMax & " " & "ชำระดอกเบี้ยในอัตราดอกเบี้ย" & " " &
                            pIntType & " " & pSpread & " " & "ด้วยอัตราร้อยละ" & " " & pBaseInt & " " & "ต่อปี" & vbCrLf
                xIntShow = ""
            ElseIf i = lastrow Then
                pIntShow = "(" & N & ")" & " " & vbTab & "ตั้งแต่เดือนที่" & " " & pMin & " " & "ถึงเดือนที่" & " " & pMax & " " & "ชำระดอกเบี้ยในอัตราดอกเบี้ย" & " " &
                            pIntType & " " & pSpread & " " & "ด้วยอัตราร้อยละ" & " " & pBaseInt & " " & "ต่อปี"
                xIntShow = ""
            End If
            pIntInfo += pIntShow
            xIntInfo += xIntShow
            pCurintRate = pSumIntrate
            If pCurintRate <> "" Then
                pCurintRate = ShowNumber(pCurintRate, 2)
            End If
            pIntMinAndMax = pMin & " - " & ChkNumber(pMax) - 1
            cPeriodAMT = pPeriodAmt
            cPeriodAmtTH = GetAmtThaiWord(cPeriodAMT)
            xPeriodAmtCal += pPeriodAmt
            dt1.Dispose()

        Next

        xPeriodAmt = xPeriodAmtCal.ToString
        xPeriodAmt = ShowNumber(xPeriodAmt, 2)
        xPeiordAmtTH = GetAmtThaiWord(xPeriodAmt)

        Dim pCollInfo As String = ""
        Dim pCollShow As String = ""
        Dim N2 As Integer = 0
        cSql = "Select * from  View_appCollateral where AppID ='" & lblAppID.Text & "' "
        dt1 = GetExecuteDataTable1(cSql)
        Dim k As Integer = 0
        For k = 0 To dt1.Rows.Count - 1
            Dim lastrow As Integer = 0
            Dim pDeedNo As String = ""
            Dim pLandNo As String = ""
            Dim pSurvey As String = ""
            Dim ppTambol As String = ""
            Dim ppAumphur As String = ""
            Dim ppProvince As String = ""

            N2 = k + 1

            lastrow = dt1.Rows.Count - 1

            pDeedNo = ChkNull(dt1.Rows(k).Item("DeedNo"))
            pLandNo = ChkNull(dt1.Rows(k).Item("LandNo"))
            pSurvey = ChkNull(dt1.Rows(k).Item("SurveyPage"))
            ppTambol = ChkNull(dt1.Rows(k).Item("Tambol"))
            ppAumphur = ChkNull(dt1.Rows(k).Item("Aumphur"))
            ppProvince = ChkNull(dt1.Rows(k).Item("Province"))

            If k = 0 Then
                pCollShow = "(" & N2 & ")" & " " & vbTab & "ดำเนินการให้มีการจดทะเบียนจำนองลำดับหนึ่งที่ดิน โฉนดที่ดินเลขที่ " & " " & pDeedNo & " " & "เลขที่ดิน " & " " & pLandNo & " " & "หน้าสำรวจ" & " " &
                            pSurvey & " ตำบล " & ppTambol & " อำเภอ " & ppAumphur & " จังหวัด " & ppProvince & " พร้อมสิ่งปลูกสร้างที่มีอยู่แล้วในขณะนี้ และ/หรือที่จะมีขึ้น " &
                             "ในภายหน้าบนที่ดินดังกล่าวให้ไว้แก่ผู้ให้กู้ในวงเงินจำนอง รูปแบบ และสาระสำคัญตามแบบสัญญาที่ผู้ให้กู้กำหนด " & vbCrLf
            ElseIf k <> 0 Then
                pCollShow = "(" & N2 & ")" & " " & vbTab & "ดำเนินการให้มีการจดทะเบียนจำนองเพิ่มหลักทรัพย์ไม่เพิ่มวงเงิน โฉนดที่ดินเลขที่ " & " " & pDeedNo & " " & "เลขที่ดิน " & " " & pLandNo & " " & "หน้าสำรวจ" & " " &
                            pSurvey & " ตำบล " & ppTambol & " อำเภอ " & ppAumphur & " จังหวัด " & ppProvince & " พร้อมสิ่งปลูกสร้างที่มีอยู่แล้วในขณะนี้ และ/หรือที่จะมีขึ้น " &
                             "ในภายหน้าบนที่ดินดังกล่าวให้ไว้แก่ผู้ให้กู้ในวงเงินจำนอง รูปแบบ และสาระสำคัญตามแบบสัญญาที่ผู้ให้กู้กำหนด " & vbCrLf
            End If
            pCollInfo += pCollShow
            dt1.Dispose()

        Next

        '' เฉพาะเช่าซื้อ
        Dim xName As String = ""
        Dim xCount As String = ""
        Dim xDAddress As String = ""
        Dim xDeedNo As String = ""
        Dim xSubInfo As String = ""
        Dim xTotalArea As Double
        Dim xSquareType As String = ""
        Dim ppxTambol As String = ""
        Dim ppxAumphur As String = ""
        Dim ppxProvince As String = ""


        cSql = "Select * from  View_appCollateral where AppID ='" & lblAppID.Text & "' "
        dt1 = GetExecuteDataTable1(cSql)
        Dim z As Integer = 0
        For z = 0 To dt1.Rows.Count - 1

            Dim pTotalArea As Double
            Dim pDeedNo As String = ""
            Dim pSurvey As String = ""
            Dim lastrow As Integer = 0
            Dim pLastDeed As String = ""
            Dim lastdata As Integer = 0

            lastrow = dt1.Rows.Count - 1

            If ChkNull(dt1.Rows(z).Item("CollType")) = "C" Then
                If xDAddress = "" Or xDAddress = "ที่ดิน" Then
                    xDAddress = ChkNull(dt1.Rows(z).Item("CondoName"))
                End If
                pDeedNo = ChkNull(dt1.Rows(z).Item("DeedNo"))
                If z >= 1 Then
                    lastdata = z - 1
                    pLastDeed = ChkNull(dt1.Rows(lastdata).Item("DeedNo"))
                End If
                If pLastDeed = "" Then
                    xDeedNo = pDeedNo
                End If
                If pLastDeed <> pDeedNo Then
                    xDeedNo += "," & pDeedNo
                ElseIf pLastDeed = pDeedNo Then
                    xDeedNo = xDeedNo
                End If
                xCount = " จำนวน " & dt1.Rows.Count & " ห้องชุด "
                pTotalArea = ChkNull(dt1.Rows(z).Item("Area"))
                xTotalArea += pTotalArea
                xSquareType = "ตารางเมตร"

            ElseIf ChkNull(dt1.Rows(z).Item("CollType")) = "L" Then
                xDAddress = "ที่ดิน"
                pDeedNo = ChkNull(dt1.Rows(z).Item("DeedNo"))
                If xDeedNo = "" Then
                    xDeedNo = pDeedNo
                End If
                If xDeedNo <> pDeedNo Then
                    xDeedNo += "," & pDeedNo
                ElseIf xDeedNo = pDeedNo Then
                    xDeedNo = xDeedNo
                End If
                xCount = " จำนวน " & dt1.Rows.Count & " ชุด "
                pTotalArea = ChkNull(dt1.Rows(z).Item("TotalWah"))
                xTotalArea += pTotalArea
                xSquareType = "ตารางวา"

            End If

            If ppxTambol = "" Then ppxTambol = ChkNull(dt1.Rows(z).Item("Tambol"))
            If ppxAumphur = "" Then ppxAumphur = ChkNull(dt1.Rows(z).Item("Aumphur"))
            If ppxProvince = "" Then ppxProvince = ChkNull(dt1.Rows(z).Item("Province"))

            xSubInfo = " ตำบล " & ppxTambol & " อำเภอ " & ppxAumphur & " จังหวัด " & ppxProvince

            dt1.Dispose()

        Next

        If xTotalArea <> 0 Then
            xTotalArea = ShowNumber(xTotalArea, 2)
        End If

        Dim xTotalCollBal As String = ""
        Dim xTotalCollBalTH As String = ""
        Dim xTotalCollCal As Double = 0
        cSql = "select * from pAppCollateral where AppID ='" & lblAppID.Text & "' "
        dt2 = GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            Dim w As Integer = 0
            For w = 0 To dt2.Rows.Count - 1
                xTotalCollCal += ChkNull(dt2.Rows(w).Item("CollBalance"))
            Next
            xTotalCollBal = ShowNumber(xTotalCollCal, 2)
            xTotalCollBalTH = GetAmtThaiWord(xTotalCollBal)
        End If
        dt2.Dispose()
        '1 copy and rename template doc
        '2. copy file ไปไว้ใน App/appID/ข้อ 1

        Dim tempFile As String = ""
        Dim pFileName As String = lblAppID.Text
        Dim oppathsave As String = ""
        Dim cDesPath As String = ""
        Dim NewFile As String = ""
        'Dim NewFileName As String = lblAppID.Text & " 1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
        Dim NewFileName As String = ""
        If CmbCollReq.SelectedValue = "01" Then
            NewFileName = lblAppID.Text & "Termสัญญาจำนอง.docx"
        ElseIf CmbCollReq.SelectedValue = "02" Then
            NewFileName = lblAppID.Text & "Termสัญญาขายฝาก.docx"
        ElseIf CmbCollReq.SelectedValue = "03" Then
            NewFileName = lblAppID.Text & "Termสัญญาเช่าซื้อ.docx"
        Else
            NewFileName = lblAppID.Text & " 1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
        End If
        Dim cCollReqWord As String = ""
        If CmbCollReq.SelectedValue = "01" Then
            cCollReqWord = "Termสัญญาจำนอง.docx"
        ElseIf CmbCollReq.SelectedValue = "02" Then
            cCollReqWord = "Termสัญญาขายฝาก.docx"
        ElseIf CmbCollReq.SelectedValue = "03" Then
            cCollReqWord = "Termสัญญาเช่าซื้อ.docx"
        Else
            cCollReqWord = "1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
        End If
        If txtSubEvent.Text = "EXTEND" Then
            'เปลี่ยนเป็นอันใหม่
            cCollReqWord = "TermสัญญาขายฝากExtend2.docx"
            NewFileName = lblAppID.Text & "TermสัญญาขายฝากExtend2.docx"
        Else
            Exit Sub
        End If

        Dim SaveDesPath As String = ""
        Dim cTemp As String = "C:\temp\"
        Dim SaveDesPathTemp As String = cTemp & NewFileName

        oppathsave = "\Loan\AppEntry\" & pFileName & "\"
        cDesPath = cPathDoc & oppathsave
        SaveDesPath = cDesPath & NewFileName

        ''17082021 แก้ให้ลบไฟล์ก่อนที่จะปริ้นใหม่
        If File.Exists(SaveDesPath) Then
            File.Delete(SaveDesPath)
        End If
        If File.Exists(SaveDesPath) Then
            '------เปิด filse
            Process.Start(SaveDesPath)
        Else
            '--------create     
            pAppID = lblAppID.Text

            tempFile = cPathDoc & "\Loan\Form\" & cCollReqWord
            'get file name for save db
            NewFile = cDesPath
            If tempFile <> "" Then
                'เช็คกรณีเปลี่ยนรูป
                If tempFile <> NewFile Then
                    SavePathFile(tempFile, oppathsave)
                    SavePathFileTemp(tempFile, SaveDesPathTemp)

                End If
            End If
            'MsgBox("1")
            If MaskStart.Checked = True Then
                Dim timeDay As String = ""
                Dim timeMonth As String = ""
                Dim timeYear As String = ""
                Dim timeStart As String = MaskStart.Value.ToString("dd/MM/yyyy", THDateFormat)
                If Mid(timeEvent, 1, 1) = 0 Then
                    timeDay = Mid(timeEvent, 2, 1)
                ElseIf Mid(timeEvent, 1, 1) <> 0 Then
                    timeDay = Mid(timeEvent, 1, 2)
                End If
                timeMonth = Mid(timeEvent, 4, 2)
                timeMonth = MonthThai(timeMonth)
                timeYear = Mid(timeEvent, 7, 4)

                timeApp = timeDay & " " & timeMonth & " " & timeYear

                If timeFirstPay <> "" Then
                    Dim timeDay2 As String = ""
                    Dim timeMonth2 As String = ""
                    Dim timeYear2 As String = ""

                    If Mid(timeFirstPay, 1, 1) = 0 Then
                        timeDay2 = Mid(timeFirstPay, 2, 1)
                    ElseIf Mid(timeFirstPay, 1, 1) <> 0 Then
                        timeDay2 = Mid(timeFirstPay, 1, 2)
                    End If
                    timeMonth2 = Mid(timeFirstPay, 4, 2)
                    timeMonth2 = MonthThai(timeMonth2)
                    timeYear2 = Mid(timeFirstPay, 7, 4)

                    timeFirst = timeDay2 & " " & timeMonth2 & " " & timeYear2
                End If

            End If

            If pFullCIFName1 <> "" Then
                pCoFullName = "(" & pFullCIFName1 & ")" & vbCrLf
            ElseIf pFullCIFName2 <> "" Then
                pCoFullName = pCoFullName & vbCrLf & "(" & pFullCIFName2 & ")" & vbCrLf
            ElseIf pFullCIFName3 <> "" Then
                pCoFullName = pCoFullName & vbCrLf & "(" & pFullCIFName3 & ")"
            End If

            Dim dtc As New DataTable
            Dim xSelectedCollNo As String = ""
            If dgvSelectColl.Rows.Count > 0 Then
                xSelectedCollNo = dgvSelectColl.Rows(0).Cells(0).Value()
            End If
            Dim oDeedNo As String = ""
            Dim oLandNo As String = ""
            Dim oSurveyPage As String = ""
            Dim oTambol As String = ""
            Dim oAumphur As String = ""
            Dim oProvince As String = ""
            Dim oCollType As String = ""
            Dim oCondoName As String = ""
            Dim oBuildNo As String = ""
            Dim oRegistNo As String = ""

            cSql = "select * from View_Collateral where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(xSelectedCollNo) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                oCollType = ChkNull(dtc.Rows(0).Item("CollType").ToString)
                oDeedNo = ChkNull(dtc.Rows(0).Item("DeedNo").ToString)
                oLandNo = ChkNull(dtc.Rows(0).Item("LandNo").ToString)
                oSurveyPage = ChkNull(dtc.Rows(0).Item("SurveyPage").ToString)

                oProvince = ChkNull(dtc.Rows(0).Item("Province").ToString)
                oAumphur = ChkNull(dtc.Rows(0).Item("Aumphur").ToString)
                oTambol = ChkNull(dtc.Rows(0).Item("Tambol").ToString)
                oBuildNo = ChkNull(dtc.Rows(0).Item("BuildNo").ToString)
                oRegistNo = ChkNull(dtc.Rows(0).Item("RegistNo").ToString)
            End If

            Dim xExtendAddress2 As String = ""
            If oCollType = "L" Then
                xExtendAddress2 = "ตั้งอยู่บนที่ดินโฉนดเลขที่ " & oDeedNo & " เลขที่ดิน " & oLandNo & " หน้าสำรวจ " & oSurveyPage & ""
            ElseIf oCollType = "C" Then
                xExtendAddress2 = "ตั้งอยู่บนที่ดินโฉนดเลขที่ " & oDeedNo & " เลขที่สิ่งปลูกสร้าง " & oBuildNo & " เลขที่จดทะเบียน " & oRegistNo & ""
            End If

            'เปิดไฟล์จาก C:\temp
            Using document As WordDocument = New WordDocument(SaveDesPathTemp)

                Dim fieldNames As String() = {"ContractNo", "ContDate", "CIFName", "Address", "Tumbol", "Aumphur", "Province", "PostNo", "TelNo",
                                "CIFName1", "Address1", "Tumbol1", "Aumphur1", "Province1", "PostNo1", "TelNo1",
                                "CIFName2", "Address2", "Tumbol2", "Aumphur2", "Province2", "PostNo2", "TelNo2",
                                "CIFName3", "Address3", "Tumbol3", "Aumphur3", "Province3", "PostNo3", "TelNo3", "LoanType", "LoanPurpose",
                                "LoanAmount", "LoanAmountTH", "InterestInfo", "LastIntNo", "CollInfo", "CurIntRate", "DateOfPayment", "ExpiryDate",
                                "intMinMax", "AppID", "PeriodAmt", "PeriodAmtTH", "SignCIFName", "dAddress", "Count", "DeedNo",
                                "SubInfo", "TotalArea", "SquareType", "CollBalance", "CollBalanceTH", "xLoanMonth", "FirstPayDate", "MLRspread",
                                "FixCurintrate", "CIFFullName", "coFullName", "ExtendSeq", "SumPeiordAmt", "SumPeiordAmtTH", "CollAddressEx2"}

                Dim fieldValues As String() = {lblConNo.Text, timeApp, pCIFName, pAddress, pTumbon, pAumphur, pProvince, pPost, pTelNo,
                               pCIFName1, pAddress1, pTumbon1, pAumphur1, pProvince1, pPost1, pTelNo1,
                               pCIFName2, pAddress2, pTumbon2, pAumphur2, pProvince2, pPost2, pTelNo2,
                               pCIFName3, pAddress3, pTumbon3, pAumphur3, pProvince3, pPost3, pTelNo3,
                               pLoanType, pLoanPurpose, pLoanAmt, pLoanAmtTH, pIntInfo, "(" & N + 1 & ")", pCollInfo, pCurintRate, pDateofpay, timeExp,
                               pIntMinAndMax, cAppID, cPeriodAMT, cPeriodAmtTH, pSignCIFName, xDAddress, xCount, xDeedNo,
                               xSubInfo, xTotalArea, xSquareType, xTotalCollBal, xTotalCollBalTH, cLoanMonth, timeFirst, xMLR, xFixed,
                               pFullCIFName, pCoFullName, pExtendSeq, xPeriodAmt, xPeiordAmtTH, xExtendAddress2}

                document.MailMerge.Execute(fieldNames, fieldValues)

                '--save ที่ C:\temp\
                document.Save(SaveDesPathTemp)

                '---copy c:\temp --> \Loan\AppEntry
                SavePathFileTemp(SaveDesPathTemp, SaveDesPath)

                'เปิดไฟล์ที่  \Loan\AppEntry
                Process.Start(SaveDesPathTemp)

            End Using
        End If
        'ExcelExtend2()
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub txtPenalty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPenalty.KeyPress
        e.Handled = KeyNumber(txtPenalty.Text, e, True)
    End Sub

    Private Sub btnClearInt_Click(sender As Object, e As EventArgs) Handles btnClearInt.Click

        txtSTRow.Text = ""
        txtStMon.Text = ""
        txtNoMonth.Text = ""

        txtMinNo.Text = ""
        txtMaxNo.Text = ""

        CmbPayType2.SelectedIndex = -1
        CmbIntRate2.SelectedIndex = -1

        txtBaseInt.Text = ""
        txtSpread2.Text = ""
        txtIntRate.Text = ""
        txtIntPeAmt.Text = ""

        txtMaxNo.Enabled = True
        txtMinNo.Enabled = True
    End Sub

    Private Sub MskFirstPayDate_Validated(sender As Object, e As EventArgs) Handles MskFirstPayDate.Validated
        If MskFirstPayDate.Text <> "  /  /" Then
            If chk_Date(MskFirstPayDate.Text) = 1 Then
                MskFirstPayDate.Text = "  /  /"
                MskFirstPayDate.Focus()
                MskFirstPayDate.SelectionStart = 0
            End If
        End If
    End Sub

    Private Sub cmdFindPurpose_Click(sender As Object, e As EventArgs) Handles cmdFindPurpose.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Purpose"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtPurposeID.Text = frm.FindId
            txtPurpose.Text = frm.FindName
            txtPurpose.Focus()
        End If
    End Sub

    Private Sub btnUpdateCompromise_Click(sender As Object, e As EventArgs) Handles btnUpdateCompromise.Click
        '' insert to pappcontract_tdr
        If Trim(lblAppID.Text) = "" Then
            MsgBox("Please Save Before Update TDR ", MsgBoxStyle.Information)
            lblAppID.Focus()
            Exit Sub
        End If

        If Trim(lblConNo.Text) = "" Then
            MsgBox("Please Insert Con ID. ", MsgBoxStyle.Information)
            lblConNo.Focus()
            Exit Sub
        End If

        If RdTDR.Checked = False And RdDR.Checked = False Then
            MsgBox("Please Select TDR Type", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim cTDRDate As String = ""
        Dim cTDRStatus As String = ""
        Dim cTDRType As String = ""

        If MaskTDR.Checked = True Then
            cTDRDate = MaskTDR.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        cTDRStatus = "N"

        If RdTDR.Checked = True Then
            cTDRType = "TRD"
        ElseIf RdDR.Checked = True Then
            cTDRType = "DR"
        End If

        If MsgBox("Confirm to Update?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Try
            BeginTran()

            cSql = "select * from pAppContract_TDR where AppID='" & Trim(lblAppID.Text) & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count = 0 Then
                cSql = "insert into pAppContract_TDR (AppID,ConID,TDRDate,TDRStatus,TDRType,Remark,ConfirmINT
                        SuspenseINT,SubCode,MethodDesc) values ('" & Trim(lblAppID.Text) & "','" & Trim(lblConNo.Text) & "'," _
                        & IIf(cTDRDate = "", "null", "'" & cTDRDate & "'") & ",'" & cTDRStatus & "','" & cTDRType & "','" _
                        & Trim(txtRemarkTDR.Text) & "','" & ChkNumber(TxtConfINT.Text) & "','" _
                        & ChkNumber(TxtSuspINT.Text) & "','" & Trim(cmbTDRSubCode.Text) & "','" & Trim(cmbMethodDesc.Text) & "')"
                GetExecuteNonQueryTran(cSql)
            Else
                cSql = "Update pAppContract_TDR set ConID ='" & Trim(lblConNo.Text) & "'," _
                    & "TDRDate=" & IIf(cTDRDate = "", "null", "'" & cTDRDate & "'") & ",TDRStatus='" & Trim(cTDRStatus) & "'," _
                    & "TDRType='" & Trim(cTDRType) & "',Remark='" & Trim(txtRemarkTDR.Text) & "'," _
                    & "ConfirmINT='" & ChkNumber(TxtConfINT.Text) & "',MethodDesc='" & Trim(cmbMethodDesc.Text) & "'," _
                     & "SubCode='" & Trim(cmbTDRSubCode.Text) & "'," _
                     & "SuspenseINT='" & ChkNumber(TxtSuspINT.Text) & "'" _
                     & " Where AppID='" & Trim(lblAppID.Text) & "'  "
                GetExecuteNonQueryTran(cSql)
            End If
            dt2.Dispose()

            CommitTran()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub CmdRefreshList_Click(sender As Object, e As EventArgs) Handles CmdRefreshList.Click
        ShowCollList()
    End Sub

    Private Sub btnSendMail_Click(sender As Object, e As EventArgs) Handles btnSendMail.Click
        If Trim(txtEmail.Text) = "" Then
            MsgBox("Please Insert E-mail Message. ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MsgBox("Confirm To Sent Mail ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim MailTo As String = ""
        Dim Subject As String = " "
        Dim Message As String = ""
        Dim MailSender As String = ""
        Dim MailSenderPass As String = ""
        Dim mailGroup As String = ""
        Dim MailCC As String = ""

        If FindId = "PRINT" Then
            mailGroup = "PRINT APP"
        ElseIf FindId = "SIGNcontract" Then
            mailGroup = "CONFIRMAPP"
        End If

        cSql = "select * from mControl where sysdesc1= 'MAIL' and sysdesc2= '" & mailGroup & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            MailSender = ChkNull(dt1.Rows(0).Item("sysvalue"))
            MailSenderPass = ChkNull(dt1.Rows(0).Item("sysvalue2"))
            Subject = ChkNull(dt1.Rows(0).Item("sysdesc3"))
            MailCC = ChkNull(dt1.Rows(0).Item("sysvalue4"))
            MailTo = ChkNull(dt1.Rows(0).Item("sysvalue3"))
        End If
        dt1.Dispose()
        If MailSender <> "" Then
            SendMail(MailTo, MailCC, "", "", "", "", Subject, txtEmail.Text, MailSender, MailSenderPass)
        End If

    End Sub

    Private Sub SendMail(MailTo As String, MailCC As String, MailBCC As String,
                             MailFile1 As String, MailFile2 As String, MailFile3 As String, MailSubject As String,
                             MailMessage As String, MailUserID As String, MailUserPass As String)
        Dim sCommand As String
        Dim aswait As String
        '   "v_saravut@hotmail.com|||SentLetter.pdf|||subject|message|sarawut@is-professional.com|eve2522"
        sCommand = Application.StartupPath & "\" & "CLCSendMailLoan.exe " & MailTo & "|" & MailCC & "|" & MailBCC & "|" & MailFile1 & "|" & MailFile2 & "|" & MailFile3 & "|" & MailSubject & "|" & MailMessage & "|" & MailUserID & "|" & MailUserPass
        aswait = Shell(Trim(sCommand), vbHide, True)
    End Sub

    Private Sub btnWorkOrder_Click(sender As Object, e As EventArgs)
        If Trim(lblAppID.Text) = "" Then
            MsgBox("Plaese Save To Get AppID First Before Print", MsgBoxStyle.Information)
            btnSave.Focus()
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""
        Dim rptName As String = ""

        rptName = "rptWorkOrder.rpt"
        '  rptName = "rpt1.rpt"
        rptCond = ""
        'contract termsheet view_cus
        rptCond = "{pAppTermSheet.AppID}='" & lblAppID.Text & "' "
        frmReport.PrintReport2(rptName, rptCond)
        frmReport.ShowDialog()

        Me.Cursor = Cursors.Default
    End Sub

    Private Sub btnXConfirm_Click(sender As Object, e As EventArgs) Handles btnXConfirm.Click
        pnConfirmLoan.Visible = False
    End Sub

    Private Sub DgvCoBorrow_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvCoBorrow.CellContentClick
        If DgvCoBorrow.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 And e.ColumnIndex = 5 Then
            Exit Sub
        End If

        If e.ColumnIndex = 5 Then
            If MsgBox("Confirm to Delete?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
            DgvCoBorrow.Rows.RemoveAt(e.RowIndex)
            txtCoSeq.Text = ""
            txtIdBor.Text = ""
            txtNameBor.Text = ""
            rbCoBorrow.Checked = False
            rbGuarantor.Checked = False
        End If

    End Sub

    Private Sub MenuQuerySign_Click(sender As Object, e As EventArgs) Handles MenuQuerySign.Click
        pnConfirmLoan.Visible = True
        pnConfirmLoan.Location = New Point(108, 150)
        pnConfirmLoan.Size = New Size(710, 321)
        pnConfirmLoan.BringToFront()

        btnConfirm.Enabled = False
        btnSendMail.Enabled = False
        btnPrintWord.Enabled = False

        lblConfirm.Text = " Query Contract Detials       "
    End Sub

    Private Sub cmdGenInt_Click(sender As Object, e As EventArgs) Handles cmdGenInt.Click

        Dim xlastrow As Integer = 0
        Dim TmpName2 As String = ""
        Dim TmpName As String = ""
        Dim cInstallment As String = ""
        Dim t As Integer = 0
        If CmbCollReq.SelectedValue <> "" And CmbCollReq.SelectedValue <> "02" Then
            For t = 0 To dgvIntRate.Rows.Count - 1
                Dim Paytype As String = ""
                xlastrow = dgvIntRate.Rows.Count - 1
                '1 & 2 
                If dgvIntRate.Rows(t).Cells(3).Value.ToString = 1 Or dgvIntRate.Rows(t).Cells(3).Value.ToString = 2 Then
                    Paytype = "ชำระดอกเบี้ย " & ShowNumber(dgvIntRate.Rows(t).Cells(9).Value.ToString, 0) & " บาท"
                Else
                    'ElseIf dt1.Rows(t).Item("PayType") <> 1 Then
                    Paytype = "ชำระงวดละ " & ShowNumber(dgvIntRate.Rows(t).Cells(9).Value.ToString, 0) & " บาท"
                End If

                If t <> xlastrow Then
                    TmpName = "งวดที่" & " " & dgvIntRate.Rows(t).Cells(1).Value.ToString & " - " & dgvIntRate.Rows(t).Cells(2).Value.ToString & " " & Paytype & vbCrLf
                ElseIf t = xlastrow Then
                    TmpName = "งวดที่" & " " & dgvIntRate.Rows(t).Cells(1).Value.ToString & " - " & ChkNumber(dgvIntRate.Rows(t).Cells(2).Value.ToString) - 1 & " " & Paytype & vbCrLf
                End If
                TmpName2 += TmpName

            Next t
        ElseIf CmbCollReq.SelectedValue <> "" And CmbCollReq.SelectedValue = "02" Then
            For t = 0 To dgvIntRate.Rows.Count - 1
                Dim Paytype As String = ""

                Paytype = "ชำระสินไถ่ จำนวน " & ShowNumber(dgvIntRate.Rows(t).Cells(9).Value.ToString, 0) & " บาท"

                TmpName = "งวดที่" & " " & dgvIntRate.Rows(t).Cells(1).Value.ToString & " - " & dgvIntRate.Rows(t).Cells(2).Value.ToString & " " & Paytype & vbCrLf

                TmpName2 += TmpName

            Next t
        End If

        If CmbCollReq.SelectedValue <> "02" Then
            cInstallment = TmpName2 & "งวดสุดท้ายชำระเงินต้นและดอกเบี้ยคงเหลือทั้งจำนวน"
        ElseIf CmbCollReq.SelectedValue = "02" Then
            cInstallment = TmpName2 & "และเมื่อสัญญาครบกำหนด จะชำระสินไถ่ส่วนที่เหลือทั้งจำนวน"
        End If

        TextIntDet.Text = cInstallment

    End Sub

    Private Sub Tcollate_Click(sender As Object, e As EventArgs) Handles Tcollate.Click

    End Sub
End Class
