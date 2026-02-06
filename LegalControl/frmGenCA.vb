Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO

Public Class frmGenCA

    Private _FindId As String
    Private _FindCIF As String
    Private _FindType As String

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property
    Public Property FindCIF() As String
        Get
            Return _FindCIF
        End Get
        Set(ByVal value As String)
            _FindCIF = value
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
    Private Sub GetProv1()
        Dim cDBTable As String = "mProvince"
        Dim cFieldID As String = "ProvID"
        Dim cFieldName As String = "ProvName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbAProv1.DataSource = ds1.Tables(0)
        CmbAProv1.ValueMember = cFieldID
        CmbAProv1.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub CmbAProv1_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbAProv1.SelectedValueChanged
        GetAumper()
    End Sub

    Private Sub GetAumper()
        Dim cDBTable As String = "mAumper"
        Dim cFieldID As String = "AumperID"
        Dim cFieldName As String = "AumperName"
        Dim cAum1 As String = ""
        If CmbAProv1.SelectedIndex > 0 Then cAum1 = CmbAProv1.SelectedValue
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
           & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where ProvID='" & cAum1 & "' "
        ds1 = GetExecuteDataSet(cSql)
        CmbAum1.DataSource = ds1.Tables(0)
        CmbAum1.ValueMember = cFieldID
        CmbAum1.DisplayMember = cFieldName
        CmbTum1.SelectedIndex = -1
        ds1.Dispose()
    End Sub

    Private Sub cmbAum1_LostFocus(sender As Object, e As EventArgs) Handles CmbAum1.LostFocus
        GetTambon()
    End Sub

    Private Sub GetTambon()
        Dim cDBTable As String = "mTambon"
        Dim cFieldID As String = "TambonID"
        Dim cFieldName As String = "TambonName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable _
            & " where ProvID='" & CmbAProv1.SelectedValue & "' and AumperID='" & CmbAum1.SelectedValue & "'"
        ds1 = GetExecuteDataSet(cSql)
        CmbTum1.DataSource = ds1.Tables(0)
        CmbTum1.ValueMember = cFieldID
        CmbTum1.DisplayMember = cFieldName
        CmbTum1.SelectedIndex = -1
        ds1.Dispose()
    End Sub

    Private Sub GetProv2()
        Dim cDBTable As String = "mProvince"
        Dim cFieldID As String = "ProvID"
        Dim cFieldName As String = "ProvName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbAProv2.DataSource = ds1.Tables(0)
        CmbAProv2.ValueMember = cFieldID
        CmbAProv2.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub CmbAProv2_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbAProv2.SelectedValueChanged
        GetAumper2()
    End Sub

    Private Sub GetAumper2()
        Dim cDBTable As String = "mAumper"
        Dim cFieldID As String = "AumperID"
        Dim cFieldName As String = "AumperName"
        Dim cAum2 As String = ""
        If CmbAProv2.SelectedIndex > 0 Then cAum2 = CmbAProv2.SelectedValue
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
           & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where ProvID='" & cAum2 & "' "
        ds1 = GetExecuteDataSet(cSql)
        CmbAum2.DataSource = ds1.Tables(0)
        CmbAum2.ValueMember = cFieldID
        CmbAum2.DisplayMember = cFieldName
        CmbTum2.SelectedIndex = -1
        ds1.Dispose()
    End Sub

    Private Sub cmbAum2_LostFocus(sender As Object, e As EventArgs) Handles CmbAum2.LostFocus
        GetTambon2()
    End Sub

    Private Sub GetTambon2()
        Dim cDBTable As String = "mTambon"
        Dim cFieldID As String = "TambonID"
        Dim cFieldName As String = "TambonName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable _
            & " where ProvID='" & CmbAProv2.SelectedValue & "' and AumperID='" & CmbAum2.SelectedValue & "'"
        ds1 = GetExecuteDataSet(cSql)
        CmbTum2.DataSource = ds1.Tables(0)
        CmbTum2.ValueMember = cFieldID
        CmbTum2.DisplayMember = cFieldName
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

    Private Sub GetLoanPurpose()
        Dim cDBTable As String = "mLoanPurpose"
        Dim cFieldID As String = "PurposeID"
        Dim cFieldName As String = "PurposeName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",PurposeID +':'+ PurposeName " & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbLoanPurpose.DataSource = ds1.Tables(0)
        CmbLoanPurpose.ValueMember = cFieldID
        CmbLoanPurpose.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub
    Private Sub GetLoanType()
        Dim cDBTable As String = "mLoanType"
        Dim cFieldID As String = "HireID"
        Dim cFieldName As String = "HireName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",HireID +':'+ HireName " & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        cmbLoanType.DataSource = ds1.Tables(0)
        cmbLoanType.ValueMember = cFieldID
        cmbLoanType.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub
    Private Function GetCIFName(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mCustomer where Cust_Code ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            If Mid(dtName.Rows(0).Item("Cust_Code"), 1, 1) = "P" Or Mid(dtName.Rows(0).Item("Cust_Code"), 1, 1) = "F" Then
                cName = dtName.Rows(0).Item("Cust_Name") + " " + dtName.Rows(0).Item("Cust_LastName")
            ElseIf Mid(dtName.Rows(0).Item("Cust_Code"), 1, 1) = "C" Then
                cName = dtName.Rows(0).Item("Cust_Name")
            ElseIf Mid(dtName.Rows(0).Item("Cust_Code"), 1, 2) = "LP" Or Mid(dtName.Rows(0).Item("Cust_Code"), 1, 2) = "LF" Then
                cName = dtName.Rows(0).Item("Cust_Name") + " " + dtName.Rows(0).Item("Cust_LastName")
            ElseIf Mid(dtName.Rows(0).Item("Cust_Code"), 1, 2) = "LC" Then
                cName = dtName.Rows(0).Item("Cust_Name")
            End If
        End If
        dtName.Dispose()
        Return cName
    End Function
    Private Sub GetIntRate2()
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
    Private Sub ClearPledgeOther()
        ClsDTP(MaskPledge)
        ClsDTP(MaskFreePledge)
        txtRespBy.Text = ""
        txtPgFreeDet.Text = ""
    End Sub
    Private Sub ClearCollMain()
        'txtCollNo2.Text = ""
        CmbCollType.SelectedIndex = -1
        CmbCollPaper.SelectedIndex = -1
        txtCollValue.Text = ""
        TabInput.SelectedIndex = -1
    End Sub
    Private Sub ClearCollMainForNewAppID()
        txtCollNo2.Text = ""
        CmbCollType.SelectedIndex = -1
        CmbCollPaper.SelectedIndex = -1
        txtCollValue.Text = ""
        txtCollLevel.Text = ""
        TabInput.SelectedIndex = -1
    End Sub
    Private Sub ClearCland()
        txtLdeedNo.Text = ""
        txtRawang.Text = ""
        txtLandNo.Text = ""
        txtSurvey.Text = ""
        txtBook.Text = ""
        txtPage.Text = ""
        CmbAProv1.Text = ""
        CmbAum1.Text = ""
        txtMoo.Text = ""
        txtRoad.Text = ""
        CmbTum1.Text = ""
        txtArea.Text = ""
        txtNgan.Text = ""
        txtWa.Text = ""
        txtTotal.Text = ""
        txtLandHoldID.Text = ""
        txtLandHoldDet.Text = ""
        txtLandHoldName.Text = ""
    End Sub

    Private Sub ClearCondo()
        txtCdeedNo.Text = ""
        txtCArea.Text = ""
        txtCngan.Text = ""
        txtCwa.Text = ""
        CmbAProv2.Text = ""
        CmbAum2.Text = ""
        txtCroad.Text = ""
        CmbTum2.Text = ""
        txtCname.Text = ""
        txtCbuildNo.Text = ""
        txtClegalNo.Text = ""
        txtCregNo.Text = ""
        txtCroomNo.Text = ""
        txtCfloor.Text = ""
        txtCareaMetre.Text = ""
        txtCtotal.Text = ""
        txtCasset.Text = ""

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

    Private Sub ClearSubOther2()
        txtOCollType.Text = ""
        txtOAmount.Text = ""
        txtODeed.Text = ""
        txtODetail.Text = ""
        txtORightHolder.Text = ""
        txtOOblig.Text = ""
        txtONote.Text = ""
    End Sub
    'Private Sub ShowBorrow()

    '    Dim GetName1 As String = ""
    '    Dim GetName2 As String = ""
    '    Dim GetName3 As String = ""

    '    DgvCoBorrow.Rows.Clear()
    '    With DgvCoBorrow
    '        cSql = "select * from pAppContract where AppID ='" & lblAppID.Text & "' "
    '        dt1 = GetExecuteDataTable1(cSql)
    '        Dim i As Integer = 0
    '        For i = 0 To dt1.Rows.Count - 1
    '            If IsDBNull(dt1.Rows(i).Item("CoCIFNo1")) Then
    '                GetName1 = ""
    '            Else
    '                GetName1 = GetCIFName(dt1.Rows(i).Item("CoCIFNo1"))
    '            End If
    '            If IsDBNull(dt1.Rows(i).Item("CoCIFNo2")) Then
    '                GetName2 = ""
    '            Else
    '                GetName2 = GetCIFName(dt1.Rows(i).Item("CoCIFNo2"))
    '            End If
    '            If IsDBNull(dt1.Rows(i).Item("CoCIFNo3")) Then
    '                GetName3 = ""
    '            Else
    '                GetName3 = GetCIFName(dt1.Rows(i).Item("CoCIFNo3"))
    '            End If

    '            If Not IsDBNull(dt1.Rows(i).Item("CoCIFNo1")) Then
    '                If dt1.Rows(i).Item("CoCIFNo1") <> "" Then
    '                    .Rows.Add((i + 1), dt1.Rows(i).Item("CoCIFNo1"), GetName1)
    '                End If
    '            End If
    '            If Not IsDBNull(dt1.Rows(i).Item("CoCIFNo2")) Then
    '                If dt1.Rows(i).Item("CoCIFNo2") <> "" Then
    '                    .Rows.Add((i + 2), dt1.Rows(i).Item("CoCIFNo2"), GetName2)
    '                End If
    '            End If
    '            If Not IsDBNull(dt1.Rows(i).Item("CoCIFNo3")) Then
    '                If dt1.Rows(i).Item("CoCIFNo3") <> "" Then
    '                    .Rows.Add((i + 3), dt1.Rows(i).Item("CoCIFNo3"), GetName3)
    '                End If
    '            End If
    '        Next
    '    End With
    'End Sub
    Private Sub ShowContract()
        Dim dtc As New DataTable
        cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "

        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then

            'conid

            If IsDBNull(dtc.Rows(0).Item("LoanType")) Then
                cmbLoanType.SelectedIndex = -1
            Else
                cmbLoanType.SelectedValue = (dtc.Rows(0).Item("LoanType"))
            End If

            If IsDBNull(dtc.Rows(0).Item("CollAcceptCode")) Then
                CmbCollReq.SelectedIndex = -1
            Else
                CmbCollReq.SelectedValue = (dtc.Rows(0).Item("CollAcceptCode"))
            End If

            If IsDBNull(dtc.Rows(0).Item("LoanPurpose")) Then
                CmbLoanPurpose.SelectedIndex = -1
            Else
                CmbLoanPurpose.SelectedValue = (dtc.Rows(0).Item("LoanPurpose"))
            End If

            txtAppAmount.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("LoanAmount").ToString))
            'txtAppAmount.Text = ChkNull(dtc.Rows(0).Item("LoanBalance").ToString)
            'startdate
            'expdate
            txtPeriod.Text = (ChkNull(dtc.Rows(0).Item("LoanMonth").ToString) / 12)
            If txtPeriod.Text <> "" Then
                'txtPeriod.Text = CDec(txtPeriod.Text).ToString("####.0")
                txtPeriod.Text = ShowNumber(txtPeriod.Text, 1)
            End If

            If IsDBNull(dtc.Rows(0).Item("InterestType")) Then
                CmbIntRate.SelectedIndex = -1
            Else
                CmbIntRate.SelectedValue = (dtc.Rows(0).Item("InterestType"))
            End If
            txtRate.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("IntBaseRate").ToString), 2)
            txtIntSpread.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("IntSpread").ToString), 2)
            txtIntCur.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("CurIntRate").ToString), 2)

        End If
    End Sub
    Private Sub ShowdataBuild()
        Dim dtb As New DataTable
        dgvLand.Rows.Clear()
        With dgvLand
            cSql = "Select * from  pCollatSubLand where CIFNo ='" & txtCustID.Text & "' and CollNo='" & Trim(txtCollNo2.Text) & "' "
            dtb = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtb.Rows.Count - 1
                If dtb.Rows.Count > 0 Then
                    .Rows.Add(dtb.Rows(i).Item("Building"), dtb.Rows(i).Item("Details"))
                End If
                dtb.Dispose()
            Next
        End With
    End Sub
    Private Sub ShowSelectList()
        Dim dtd As New DataTable
        Dim sum2 As Integer = 0
        Dim sum1 As Integer = 0
        Dim cLevel As String = ""

        DgvListColl.Rows.Clear()
        With DgvListColl
            cSql = "Select * from  pAppCollateral a left outer join pCollatMain b on a.CollNo = b.CollNo where AppID ='" & lblAppID.Text & "' Order By Colllevel Asc"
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
                    .Rows.Add(dtd.Rows(i).Item("CollNo"), ShowNumber(dtd.Rows(i).Item("CollBalance")), ShowNumber(dtd.Rows(i).Item("LoanAmt")), ChkNull(dtd.Rows(i).Item("CollType")),
                    ChkNull(dtd.Rows(i).Item("CollLevel")), cLevel, ChkNull(dtd.Rows(i).Item("CollReferNo")))
                End If

                dtd.Dispose()
            Next

        End With

    End Sub
    Private Sub ShowDgvPart1()
        Dim dtb As New DataTable
        DgvPart1.Rows.Clear()
        With DgvPart1
            cSql = "Select * from  pAppGenCA_Part4 where AppID ='" & lblAppID.Text & "' and pType='1' and Mainseq ='" & txtMainSeq.Text & "' "
            dtb = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtb.Rows.Count - 1
                If dtb.Rows.Count > 0 Then
                    .Rows.Add(dtb.Rows(i).Item("Version"), dtb.Rows(i).Item("PartyName"), ChkNull(dtb.Rows(i).Item("Amount")),
                       ShowNumber(dtb.Rows(i).Item("AmountRatio")))
                End If
                dtb.Dispose()
            Next
        End With
    End Sub
    Private Sub ShowDgvPart2()
        Dim dtb As New DataTable
        DgvPart2.Rows.Clear()
        With DgvPart2
            cSql = "Select * from  pAppGenCA_Part4 where AppID ='" & lblAppID.Text & "' and pType='2' and Mainseq ='" & txtMainSeq.Text & "' "
            dtb = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtb.Rows.Count - 1
                If dtb.Rows.Count > 0 Then
                    .Rows.Add(dtb.Rows(i).Item("Version"), dtb.Rows(i).Item("SumList"),
                       ShowNumber(dtb.Rows(i).Item("SumAmount")))
                End If
                dtb.Dispose()
            Next
        End With
    End Sub

    Private Sub ShowIntrate()
        Dim dtd As New DataTable
        Dim sum2 As Integer = 0
        Dim sum1 As Integer = 0
        Dim cLevel As String = ""
        Dim TmpName2 As String = ""
        Dim TmpName As String = ""
        cSql = "Select * from  pAppInterestRate where AppID ='" & lblAppID.Text & "' "
        dtd = GetExecuteDataTable1(cSql)
        Dim i As Integer = 0
        For i = 0 To dtd.Rows.Count - 1


            Dim Paytype As String = ""



            If dtd.Rows(i).Item("PayType") = 1 Then
                Paytype = "ชำระเฉพาะดอกเบี้ย"
            ElseIf dtd.Rows(i).Item("PayType") = 0 Then
                Paytype = "ชำระงวดละ " & ShowNumber(dtd.Rows(i).Item("PeriodAmt"), 0) & " บาท"
            End If

            TmpName = "งวดที่" & " " & dtd.Rows(i).Item("MinNo") & " - " & dtd.Rows(i).Item("MaxNo") & " " & Paytype & vbCrLf

            TmpName2 += TmpName
            dtd.Dispose()
        Next i

        txtPayCond.Text = TmpName2 & "งวดสุดท้ายชำระเงินต้นและดอกเบี้ยคงเหลือทั้งจำนวน"

    End Sub

    Private Sub ClearPart1()
        ClsDTP(MaskAppDate)
        ClsDTP(MaskContract)
        ClsDTP(MaskDue)
        ClsDTP(MaskApprove)

        txtAppName.Text = ""
        txtAppObject.Text = ""
        txtMortName.Text = ""
        txtPayCond.Text = ""
        txtNoCond.Text = ""
        txtFirstCond.Text = ""
        txtOtherCond.Text = ""
        txtLTV.Text = ""
        txtCredit.Text = ""
        txtGuarantor.Text = ""
        txtPrincBal.Text = ""
        txtInterest.Text = ""
        txtOutstand.Text = ""
        txtDebtStatus.Text = ""
        txtOperation.Text = ""
        txtDebtFix.Text = ""
        txtCustGroup.Text = ""
        txtProject.Text = ""
        txtTel.Text = ""
        txtBusType.Text = ""

    End Sub
    Private Sub ClearPart2()
        txtColltype.Text = ""
        txtLandWidth.Text = ""
        txtDeed.Text = ""
        txtBuilding.Text = ""
        txtSpace.Text = ""
        txtLocation.Text = ""
        txtCoordinate.Text = ""
        txtHolder.Text = ""
        txtOblig.Text = ""
        txtLand1.Text = ""
        txtBuilding1.Text = ""
        txtSum1.Text = ""
        txtLand2.Text = ""
        txtBuilding2.Text = ""
        txtSum2.Text = ""
        txtAssessor.Text = ""

        ClsDTP(MaskAssessor)
        ClsDTP(MaskPledge)
        ClsDTP(MaskFreePledge)

        txtInsure.Text = ""
        txtNote.Text = ""
        txtComment.Text = ""
        'other
        txtOCollType.Text = ""
        txtOAmount.Text = ""
        txtODeed.Text = ""
        txtODetail.Text = ""
        txtORightHolder.Text = ""
        txtOOblig.Text = ""
        txtONote.Text = ""

    End Sub
    Private Sub ClearPart3()
        txtP1Comp.Text = ""
        txtP1NitiNo.Text = ""

        ClsDTP(MaskRegist)

        txtAddress.Text = ""
        txtRegCapital.Text = ""
        txtCommonStock.Text = ""
        txtPriceperStock.Text = ""

        ClsDTP(MaskHolderDet)

        txtCreditHistory.Text = ""
        txtP2Comp.Text = ""
        txtP2RepNo.Text = ""

        ClsDTP(MaskSearch)

        txtP2AccAmt.Text = ""
        txtP2CloseAcc.Text = ""
        txtP2AccStats.Text = ""
        txtAccounting.Text = ""
        txtPaybackAbility.Text = ""
        txtSummary.Text = ""
    End Sub

    Private Sub ShowPart1()
        Dim dtc As New DataTable
        cSql = "select * from pAppGenCA_Part1 where AppID='" & Trim(lblAppID.Text) & "' and Version='" & Trim(txtMainSeq.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtAppName.Text = ChkNull(dtc.Rows(0).Item("PrintUser").ToString)
            If Not IsDBNull(dtc.Rows(0).Item("PrintDate")) Then
                MaskAppDate.Checked = True
                MaskAppDate.Value = dtc.Rows(0).Item("PrintDate")
            Else
                ClsDTP(MaskAppDate)
            End If

            txtAppObject.Text = ChkNull(dtc.Rows(0).Item("PrintObject").ToString)
            txtMortName.Text = ChkNull(dtc.Rows(0).Item("MortgageName").ToString)
            txtPayCond.Text = ChkNull(dtc.Rows(0).Item("CondPay").ToString)
            txtNoCond.Text = ChkNull(dtc.Rows(0).Item("CondNoInsure").ToString)
            txtFirstCond.Text = ChkNull(dtc.Rows(0).Item("CondFirst").ToString)
            txtOtherCond.Text = ChkNull(dtc.Rows(0).Item("CondOther").ToString)
            txtLTV.Text = ChkNull(dtc.Rows(0).Item("LTVRatio").ToString)

            txtCredit.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("CreditScoring").ToString))

            If Not IsDBNull(dtc.Rows(0).Item("ContractDate")) Then
                MaskContract.Checked = True
                MaskContract.Value = dtc.Rows(0).Item("ContractDate")
            Else
                ClsDTP(MaskContract)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("DueDate")) Then
                MaskDue.Checked = True
                MaskDue.Value = dtc.Rows(0).Item("DueDate")
            Else
                ClsDTP(MaskDue)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("ApproveDate")) Then
                MaskApprove.Checked = True
                MaskApprove.Value = dtc.Rows(0).Item("ApproveDate")
            Else
                ClsDTP(MaskApprove)
            End If

            txtGuarantor.Text = ChkNull(dtc.Rows(0).Item("Guarantor").ToString)

            txtPrincBal.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("PrincipalBalance").ToString))
            txtInterest.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("IntAccu").ToString))
            txtOutstand.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("OutstandingPenalty").ToString))
            'TAB app detail

            txtDebtStatus.Text = ChkNull(dtc.Rows(0).Item("DebtorStatus").ToString)
            txtOperation.Text = ChkNull(dtc.Rows(0).Item("Operation").ToString)
            txtDebtFix.Text = ChkNull(dtc.Rows(0).Item("DebtFix").ToString)

            txtCustGroup.Text = ChkNull(dtc.Rows(0).Item("CustGroup").ToString)
            txtProject.Text = ChkNull(dtc.Rows(0).Item("Project").ToString)
            txtTel.Text = ChkNull(dtc.Rows(0).Item("Tel").ToString)
            txtBusType.Text = ChkNull(dtc.Rows(0).Item("BusType").ToString)
        Else
            ClearPart1()
        End If
    End Sub
    Private Sub ShowPart2()
        Dim dtc As New DataTable
        cSql = "select * from pAppGenCA_Part2 where AppID='" & Trim(lblAppID.Text) & "' and CollNo ='" & Trim(txtCollNo2.Text) & "' and Version='" & Trim(txtMainSeq.Text) & "'"
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtColltype.Text = ChkNull(dtc.Rows(0).Item("CollType").ToString)
            txtLandWidth.Text = ChkNull(dtc.Rows(0).Item("LandWidth").ToString)
            txtDeed.Text = ChkNull(dtc.Rows(0).Item("DeedDetail").ToString)
            txtBuilding.Text = ChkNull(dtc.Rows(0).Item("Building").ToString)
            txtSpace.Text = ChkNull(dtc.Rows(0).Item("BuildSpace").ToString)
            txtLocation.Text = ChkNull(dtc.Rows(0).Item("BuildLocation").ToString)
            txtCoordinate.Text = ChkNull(dtc.Rows(0).Item("BuildCoordinate").ToString)
            txtHolder.Text = ChkNull(dtc.Rows(0).Item("Holder").ToString)
            txtOblig.Text = ChkNull(dtc.Rows(0).Item("Obligation").ToString)
            txtLand1.Text = ChkNull(dtc.Rows(0).Item("Land1").ToString)
            txtBuilding1.Text = ChkNull(dtc.Rows(0).Item("Building1").ToString)
            txtSum1.Text = ChkNull(dtc.Rows(0).Item("Total1").ToString)
            txtLand2.Text = ChkNull(dtc.Rows(0).Item("Land2").ToString)
            txtBuilding2.Text = ChkNull(dtc.Rows(0).Item("Building2").ToString)
            txtSum2.Text = ChkNull(dtc.Rows(0).Item("Total2").ToString)
            txtAssessor.Text = ChkNull(dtc.Rows(0).Item("Assessor").ToString)

            If Not IsDBNull(dtc.Rows(0).Item("AssessorDate")) Then
                MaskAssessor.Checked = True
                MaskAssessor.Value = dtc.Rows(0).Item("AssessorDate")
            Else
                ClsDTP(MaskAssessor)
            End If

            txtInsure.Text = ChkNull(dtc.Rows(0).Item("InsureAmount").ToString)
            txtNote.Text = ChkNull(dtc.Rows(0).Item("CollNote").ToString)
            txtComment.Text = ChkNull(dtc.Rows(0).Item("AssessComment").ToString)
            'other
            txtOCollType.Text = ChkNull(dtc.Rows(0).Item("OColltype").ToString)
            txtOAmount.Text = ChkNull(dtc.Rows(0).Item("OAmount").ToString)
            txtODeed.Text = ChkNull(dtc.Rows(0).Item("ODeed").ToString)
            txtODetail.Text = ChkNull(dtc.Rows(0).Item("OtherDetail").ToString)
            txtORightHolder.Text = ChkNull(dtc.Rows(0).Item("ORightHolder").ToString)
            txtOOblig.Text = ChkNull(dtc.Rows(0).Item("OObligation").ToString)
            txtONote.Text = ChkNull(dtc.Rows(0).Item("OtherNote").ToString)

        Else
            ClearPart2()
        End If
    End Sub
    Private Sub ShowPart3()
        Dim dtc As New DataTable
        cSql = "select * from pAppGenCA_Part3 where AppID='" & Trim(lblAppID.Text) & "' and Version='" & Trim(txtMainSeq.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtP1Comp.Text = ChkNull(dtc.Rows(0).Item("CompanyName").ToString)
            txtP1NitiNo.Text = ChkNull(dtc.Rows(0).Item("NitiNo").ToString)
            If Not IsDBNull(dtc.Rows(0).Item("RegistDate")) Then
                MaskRegist.Checked = True
                MaskRegist.Value = dtc.Rows(0).Item("RegistDate")
            Else
                ClsDTP(MaskRegist)
            End If
            txtAddress.Text = ChkNull(dtc.Rows(0).Item("Address").ToString)

            txtRegCapital.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("RegCapital").ToString))
            txtCommonStock.Text = ChkNull(dtc.Rows(0).Item("CommonStock").ToString)
            txtPriceperStock.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("PricePerStock").ToString))

            If Not IsDBNull(dtc.Rows(0).Item("HolderDetDate")) Then
                MaskHolderDet.Checked = True
                MaskHolderDet.Value = dtc.Rows(0).Item("HolderDetDate")
            Else
                ClsDTP(MaskHolderDet)
            End If

            txtCreditHistory.Text = ChkNull(dtc.Rows(0).Item("CreditHistory").ToString)
            txtP2Comp.Text = ChkNull(dtc.Rows(0).Item("CRCompany").ToString)
            txtP2RepNo.Text = ChkNull(dtc.Rows(0).Item("CRReportNo").ToString)

            If Not IsDBNull(dtc.Rows(0).Item("CRSearchDate")) Then
                MaskSearch.Checked = True
                MaskSearch.Value = dtc.Rows(0).Item("CRSearchDate")
            Else
                ClsDTP(MaskSearch)
            End If

            txtP2AccAmt.Text = ChkNull(dtc.Rows(0).Item("CRNoAccount").ToString)
            txtP2CloseAcc.Text = ChkNull(dtc.Rows(0).Item("CRCloseAccount").ToString)
            txtP2AccStats.Text = ChkNull(dtc.Rows(0).Item("CRAccountStatus").ToString)
            txtAccounting.Text = ChkNull(dtc.Rows(0).Item("Accounting").ToString)
            txtPaybackAbility.Text = ChkNull(dtc.Rows(0).Item("AbilityOfRepay").ToString)
            txtSummary.Text = ChkNull(dtc.Rows(0).Item("AnalystSummary").ToString)

        Else
            ClearPart3()
        End If
    End Sub

    Private Sub frmGenCA_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        If FindType = "OPENapp" Or FindType = "SENDapp" Or FindType = "REVIEWapp" Or FindType = "APPROVEapp" _
             Or FindType = "Newapp" Or FindType = "COMPROMISE" Or FindType = "NewCompromise" Then
            btnSaveOld.Enabled = True
            btnSavePart2Temp.Enabled = True
        Else
            btnSaveOld.Enabled = False
            btnSavePart2Temp.Enabled = False
        End If



        GetCollType()
        GetCollPaper()
        GetCollHire()
        GetLoanPurpose()
        GetLoanType()
        GetProv1()
        GetProv2()
        GetIntRate2()


        ClsDTP(MaskContract)
        ClsDTP(MaskAppDate)
        ClsDTP(MaskDue)
        ClsDTP(MaskApprove)
        ClsDTP(MaskRegist)
        ClsDTP(MaskHolderDet)
        ClsDTP(MaskAssessor)
        ClsDTP(MaskSearch)

        ClsDTP(MaskPledge)
        ClsDTP(MaskFreePledge)

        If FindId <> "" Then
            lblAppID.Text = FindId
            txtCustID.Text = FindCIF
        End If

        Dim dtc As New DataTable

        If Mid(txtCustID.Text, 1, 1) = "P" Or Mid(txtCustID.Text, 1, 1) = "F" Then
            cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtCustID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtCustName.Text = ChkNull(dtc.Rows(0).Item("Fullname").ToString)
            End If
        ElseIf Mid(txtCustID.Text, 1, 1) = "C" Then
            cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtCustID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtCustName.Text = ChkNull(dtc.Rows(0).Item("Cust_Name").ToString)
            End If
        ElseIf Mid(txtCustID.Text, 1, 2) = "LP" Or Mid(txtCustID.Text, 1, 2) = "LF" Then
            cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtCustID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtCustName.Text = ChkNull(dtc.Rows(0).Item("Fullname").ToString)
            End If
        ElseIf Mid(txtCustID.Text, 1, 2) = "LC" Then
            cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtCustID.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                Dim i As Integer = 0
                txtCustName.Text = ChkNull(dtc.Rows(0).Item("Cust_Name").ToString)
            End If
        End If


    End Sub
    Private Sub dgvListColl_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvListColl.CellDoubleClick
        Dim dtc As New DataTable
        If DgvListColl.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If

        With DgvListColl.CurrentRow
            txtCollNo2.Text = .Cells(0).Value.ToString
            txtCollLevel.Text = .Cells(4).Value.ToString
            If txtCollNo2.Text <> "" And txtCollLevel.Text <> "" Then
                BtnFindConID.Enabled = False
                btnShowHis.Enabled = False
                DgvListColl.Enabled = False
                DgvListColl.ForeColor = Color.Gray
                DgvListColl.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gray
                DgvListColl.EnableHeadersVisualStyles = False
            End If
            lblRefPledge.Text = ChkNull(.Cells(6).Value.ToString)
        End With

        ClearCollMain()
        ClearCland()
        ClearCondo()
        ClearOther()
        ClearSubOther()
        ClearSubOther2()
        dgvLand.Rows.Clear()
        Tabcollate.SelectedIndex = 1
        ''colltype 1001 = Land 1003 = condo else = other
        If DgvListColl.CurrentRow.Cells(3).Value.ToString = "1001" Then
            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' "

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

            cSql = "select * from pCollatLand where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)
                txtLdeedNo.Text = ChkNull(dtc.Rows(0).Item("DeedNo").ToString)
                txtRawang.Text = ChkNull(dtc.Rows(0).Item("Rawang").ToString)
                txtLandNo.Text = ChkNull(dtc.Rows(0).Item("LandNo").ToString)
                txtSurvey.Text = ChkNull(dtc.Rows(0).Item("SurveyPage").ToString)
                txtBook.Text = ChkNull(dtc.Rows(0).Item("BookNo").ToString)
                txtPage.Text = ChkNull(dtc.Rows(0).Item("PageNo").ToString)
                txtMoo.Text = ChkNull(dtc.Rows(0).Item("Moo").ToString)
                txtRoad.Text = ChkNull(dtc.Rows(0).Item("Road").ToString)

                If IsDBNull(dtc.Rows(0).Item("Province")) Then
                    CmbAProv1.SelectedIndex = -1
                Else
                    CmbAProv1.SelectedValue = (dtc.Rows(0).Item("Province"))
                End If

                If IsDBNull(dtc.Rows(0).Item("Aumphur")) Then
                    CmbAum1.SelectedIndex = -1
                Else
                    CmbAum1.SelectedValue = (dtc.Rows(0).Item("Aumphur"))
                End If
                GetTambon()
                If IsDBNull(dtc.Rows(0).Item("Tambol")) Then
                    CmbTum1.SelectedIndex = -1
                Else
                    CmbTum1.SelectedValue = (dtc.Rows(0).Item("Tambol"))
                End If

                txtArea.Text = ChkNull(dtc.Rows(0).Item("Rai").ToString)
                txtNgan.Text = ChkNull(dtc.Rows(0).Item("Ngan").ToString)
                txtWa.Text = ChkNull(dtc.Rows(0).Item("Wah").ToString)
                txtTotal.Text = ChkNull(dtc.Rows(0).Item("TotalWah").ToString)
                txtLandHoldID.Text = ChkNull(dtc.Rows(0).Item("HolderCIF").ToString)
                txtLandHoldDet.Text = ChkNull(dtc.Rows(0).Item("HolderDet").ToString)

                ShowdataBuild()
            End If
            TabInput.SelectedIndex = 0
            PanelSubOther2.Enabled = False

        ElseIf DgvListColl.CurrentRow.Cells(3).Value.ToString = "1003" Then
            ''ShowCondo
            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' "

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

            cSql = "select * from pCollatCondo Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)
                txtCdeedNo.Text = ChkNull(dtc.Rows(0).Item("DeedNo").ToString)
                txtCroad.Text = ChkNull(dtc.Rows(0).Item("Road").ToString)
                If IsDBNull(dtc.Rows(0).Item("Province")) Then
                    CmbAProv2.SelectedIndex = -1
                Else
                    CmbAProv2.SelectedValue = (dtc.Rows(0).Item("Province"))
                End If
                If IsDBNull(dtc.Rows(0).Item("Aumphur")) Then
                    CmbAum2.SelectedIndex = -1
                Else
                    CmbAum2.SelectedValue = (dtc.Rows(0).Item("Aumphur"))
                End If
                GetTambon2()
                If IsDBNull(dtc.Rows(0).Item("Tambol")) Then
                    CmbTum2.SelectedIndex = -1
                Else
                    CmbTum2.SelectedValue = (dtc.Rows(0).Item("Tambol"))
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
            PanelSubOther2.Enabled = False
        Else
            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' "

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

            cSql = "select * from pCollatOther Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = ChkNull(dtc.Rows(0).Item("CollNo").ToString)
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

            cSql = "select * from pCollPledge where CollReferNo='" & Trim(lblRefPledge.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' "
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
            PanelSubOther2.Enabled = True
        End If

        ShowPart2()

        If txtInsure.Text = "" Then
            cSql = "select * from pCollInsurance Where CIFNo='" & Trim(txtCustID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' "

            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtInsure.Text = ChkNull(ShowNumber(dtc.Rows(0).Item("ProtectLimit").ToString)) & " บาท โดยบริษัท " & ChkNull(dtc.Rows(0).Item("InsureComp").ToString)
            Else
                txtInsure.Text = ""
            End If
        End If

    End Sub



    Private Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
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

    Private Sub MaskContract_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskContract.MouseDown
        If MaskContract.Checked = False Then ClsDTP(MaskContract)
    End Sub

    Private Sub MaskContract_ValueChanged(sender As Object, e As EventArgs) Handles MaskContract.ValueChanged
        If MaskContract.Checked = False Then
            MaskContract.CustomFormat = " "
            MaskContract.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskContract.Value.Year
            Dim yTH As String = ""
            MaskContract.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskContract.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskContract.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskDue_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskDue.MouseDown
        If MaskDue.Checked = False Then ClsDTP(MaskDue)
    End Sub

    Private Sub MaskDue_ValueChanged(sender As Object, e As EventArgs) Handles MaskDue.ValueChanged
        If MaskDue.Checked = False Then
            MaskDue.CustomFormat = " "
            MaskDue.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskDue.Value.Year
            Dim yTH As String = ""
            MaskDue.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskDue.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskDue.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskApprove_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskApprove.MouseDown
        If MaskApprove.Checked = False Then ClsDTP(MaskApprove)
    End Sub

    Private Sub MaskApprove_ValueChanged(sender As Object, e As EventArgs) Handles MaskApprove.ValueChanged
        If MaskApprove.Checked = False Then
            MaskApprove.CustomFormat = " "
            MaskApprove.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskApprove.Value.Year
            Dim yTH As String = ""
            MaskApprove.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskApprove.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskApprove.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskRegist_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskRegist.MouseDown
        If MaskRegist.Checked = False Then ClsDTP(MaskRegist)
    End Sub

    Private Sub MaskRegist_ValueChanged(sender As Object, e As EventArgs) Handles MaskRegist.ValueChanged
        If MaskRegist.Checked = False Then
            MaskRegist.CustomFormat = " "
            MaskRegist.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskRegist.Value.Year
            Dim yTH As String = ""
            MaskRegist.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskRegist.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskRegist.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskHolderDet_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskHolderDet.MouseDown
        If MaskHolderDet.Checked = False Then ClsDTP(MaskHolderDet)
    End Sub

    Private Sub MaskHolderDet_ValueChanged(sender As Object, e As EventArgs) Handles MaskHolderDet.ValueChanged
        If MaskHolderDet.Checked = False Then
            MaskHolderDet.CustomFormat = " "
            MaskHolderDet.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskHolderDet.Value.Year
            Dim yTH As String = ""
            MaskHolderDet.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskHolderDet.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskHolderDet.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskAssessor_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskAssessor.MouseDown
        If MaskAssessor.Checked = False Then ClsDTP(MaskAssessor)
    End Sub

    Private Sub MaskAssessor_ValueChanged(sender As Object, e As EventArgs) Handles MaskAssessor.ValueChanged
        If MaskAssessor.Checked = False Then
            MaskAssessor.CustomFormat = " "
            MaskAssessor.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskAssessor.Value.Year
            Dim yTH As String = ""
            MaskAssessor.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskAssessor.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskAssessor.CustomFormat = yTH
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
    Private Sub MaskSearch_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskSearch.MouseDown
        If MaskSearch.Checked = False Then ClsDTP(MaskSearch)
    End Sub

    Private Sub MaskSearch_ValueChanged(sender As Object, e As EventArgs) Handles MaskSearch.ValueChanged
        If MaskSearch.Checked = False Then
            MaskSearch.CustomFormat = " "
            MaskSearch.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskSearch.Value.Year
            Dim yTH As String = ""
            MaskSearch.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskSearch.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskSearch.CustomFormat = yTH
        End If
    End Sub
    Private Sub RefreshContract()
        ListSusp.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(11) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = IIf(IsDBNull(dt1.Rows(i).Item("ConID")), "", dt1.Rows(i).Item("ConID"))
            str(2) = dt1.Rows(i).Item("AppID")
            str(3) = IIf(IsDBNull(dt1.Rows(i).Item("ConStatus")), "", dt1.Rows(i).Item("ConStatus"))
            str(4) = dt1.Rows(i).Item("AppCIFNo")
            str(5) = ChkNull(dt1.Rows(i).Item("CustName"))
            str(6) = dt1.Rows(i).Item("Apply")
            str(7) = dt1.Rows(i).Item("LoanType")
            str(8) = Format(dt1.Rows(i).Item("LoanAmount"), "#,##0.00")
            str(9) = Format(dt1.Rows(i).Item("LoanBalance"), "#,##0.00")
            str(10) = IIf(IsDBNull(dt1.Rows(i).Item("FDate")), "", dt1.Rows(i).Item("FDate"))
            itm = New ListViewItem(str)
            ListSusp.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub
    Private Sub HeaderContract()
        ListSusp.Clear()
        ListSusp.View = View.Details
        ListSusp.GridLines = True
        ListSusp.FullRowSelect = True
        ListSusp.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListSusp.Columns.Add("", 5, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Con.ID", 90, HorizontalAlignment.Left)
        ListSusp.Columns.Add("AppID", 80, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Status", 50, HorizontalAlignment.Left)
        ListSusp.Columns.Add("CIF No", 80, HorizontalAlignment.Left)
        ListSusp.Columns.Add("Customer Name", 130, HorizontalAlignment.Right)
        ListSusp.Columns.Add("Apply For", 100, HorizontalAlignment.Right)
        ListSusp.Columns.Add("LoanType", 100, HorizontalAlignment.Right)
        ListSusp.Columns.Add("Loan Amt.", 90, HorizontalAlignment.Right)
        ListSusp.Columns.Add("Balance", 90, HorizontalAlignment.Right)
        ListSusp.Columns.Add("First Pay", 90, HorizontalAlignment.Center)
    End Sub
    Private Sub FindContract()
        HeaderContract()
        Dim check As Boolean = True
        cSql = "SELECT  ConID, AppID,ConStatus,AppCIFNo, (Cust_Name +' '+Cust_LastName) as CustName, " &
               "(ApplyType+' '+LoanReqName) as Apply, (LoanType+' '+HireName) as LoanType, LoanAmount," &
               " LoanBalance, Convert(VARCHAR(10), DATEADD(yyyy,+543,CONVERT(nvarchar,FirstPayDate)),103) as Fdate  FROM  pAppContract as a LEFT OUTER JOIN  " &
               "dbo.mCustomer as b On a.AppCIFNo = b.Cust_Code LEFT OUTER JOIN " &
               "dbo.mLoanRequest as c on a.ApplyType = c.LoanReqType LEFT OUTER JOIN " &
               "dbo.mLoanType as d on a.LoanType = d.HireID order by AppID "
        RefreshContract()
    End Sub
    Private Sub BtnFindConID_Click(sender As Object, e As EventArgs) Handles BtnFindConID.Click
        PanelSusp.Visible = True
        PanelSusp.BringToFront()
        FindContract()
    End Sub

    Private Sub ListSusp_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListSusp.SelectedIndexChanged
        lblAppID.Text = ListSusp.FocusedItem.SubItems(2).Text()
        txtCustID.Text = ListSusp.FocusedItem.SubItems(4).Text()
        txtCustName.Text = ListSusp.FocusedItem.SubItems(5).Text()
        txtMainSeq.Text = 0
        PanelSusp.Visible = False
        'GetOutstanding()     
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub BtnCloseSusp_Click(sender As Object, e As EventArgs) Handles BtnCloseSusp.Click
        PanelSusp.Visible = False
    End Sub
    Private Sub ClearForNewAppID()
        ClearCollMainForNewAppID()
        ClearCland()
        ClearCondo()
        ClearOther()
        ClearSubOther()
        ClearSubOther2()
        dgvLand.Rows.Clear()
        Tabcollate.SelectedIndex = 0
    End Sub

    Private Sub lblAppID_TextChanged(sender As Object, e As EventArgs) Handles lblAppID.TextChanged
        'ShowBorrow()
        ShowContract()
        ShowSelectList()

        ShowPart1()
        If txtPayCond.Text = "" Then
            ShowIntrate()
        End If
        ClearForNewAppID()

        ClearPart2()
        ShowPart3()

        ShowDgvPart1()
        ShowDgvPart2()

        TabMain.SelectedIndex = 0
        '';;;;;;;
    End Sub

    Private Sub SaveMainPart1()
        Dim timePrint As String = ""
        Dim timeContract As String = ""
        Dim timeDue As String = ""
        Dim timeApprove As String = ""
        Dim cSeq As Integer = 0


        Dim NewSeq As Integer = 0

        If MaskAppDate.Checked = True Then
            timePrint = MaskAppDate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskContract.Checked = True Then
            timeContract = MaskContract.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskDue.Checked = True Then
            timeDue = MaskDue.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskApprove.Checked = True Then
            timeApprove = MaskApprove.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim CifNo1 As String = ""
        Dim CifNo2 As String = ""
        Dim CifNo3 As String = ""


        With DgvCoBorrow
            For i = 0 To .Rows.Count() - 1
                Select Case .Rows(i).Cells(0).Value
                    Case "1"
                        CifNo1 = .Rows(i).Cells(1).Value
                    Case "2"
                        CifNo2 = .Rows(i).Cells(1).Value
                    Case "3"
                        CifNo3 = .Rows(i).Cells(1).Value
                End Select
            Next i
        End With



        cSql = "select * from pAppGenCA_Part1 where AppID='" & Trim(lblAppID.Text) & "' and Version='" & Trim(cSeq) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then

            cSql = "insert into pAppGenCA_Part1 (AppID,AppCifNo,CIFNo1,CIFNo2,CIFNo3,PrintUser,PrintDate,PrintObject,LoanType," _
                    & "LoanPurpose,CollAcceptCode,LoanAmount,LoanMonth,CurIntRate,MortgageName,CondPay,CondNoInsure, " _
                    & "CondFirst,CondOther,LTVRatio,CreditScoring,ContractDate,DueDate,ApproveDate,Guarantor, " _
                    & "PrincipalBalance,IntAccu,OutstandingPenalty,DebtorStatus,Operation,DebtFix, " _
                    & "CustGroup,Project,Tel,BusType,Version) values ('" _
                    & Trim(lblAppID.Text) & "','" & Trim(txtCustID.Text) & "','" & Trim(CifNo1) & "','" & Trim(CifNo2) & "','" _
                    & Trim(CifNo3) & "','" & Trim(txtAppName.Text) & "'," & IIf(timePrint = "", "null", "'" & timePrint & "'") & ",'" & Trim(txtAppObject.Text) & "','" _
                    & Trim(cmbLoanType.SelectedValue) & "','" & Trim(CmbLoanPurpose.SelectedValue) & "','" & Trim(CmbCollReq.SelectedValue) & "','" _
                    & ChkNumber(txtAppAmount.Text) & "','" & (ChkNumber(txtPeriod.Text)) & "','" & (ChkNumber(txtIntCur.Text)) & "','" _
                    & Trim(txtMortName.Text) & "','" & Trim(txtPayCond.Text) & "','" & Trim(txtNoCond.Text) & "','" & Trim(txtFirstCond.Text) & "','" _
                    & Trim(txtOtherCond.Text) & "','" & Trim(txtLTV.Text) & "','" & (ChkNumber(txtCredit.Text)) & "'," & IIf(timeContract = "", "null", "'" & timeContract & "'") & "," _
                    & IIf(timeDue = "", "null", "'" & timeDue & "'") & "," & IIf(timeApprove = "", "null", "'" & timeApprove & "'") & ",'" & Trim(txtGuarantor.Text) & "','" _
                    & ChkNumber(txtPrincBal.Text) & "','" & ChkNumber(txtInterest.Text) & "','" & ChkNumber(txtOutstand.Text) & "','" _
                    & Trim(txtDebtStatus.Text) & "','" & Trim(txtOperation.Text) & "','" & Trim(txtDebtFix.Text) & "','" _
                    & Trim(txtCustGroup.Text) & "','" & Trim(txtProject.Text) & "','" & Trim(txtTel.Text) & "','" & Trim(txtBusType.Text) & "','" & Trim(cSeq) & "')"
            GetExecuteNonQueryTran(cSql)

        Else

            cSql = "update pAppGenCA_Part1 set AppCifNo='" & Trim(txtCustID.Text) & "',CIFNo1='" & Trim(CifNo1) & "',CIFNo2='" & Trim(CifNo2) & "'," _
              & "CIFNo3='" & Trim(CifNo3) & "',PrintUser='" & Trim(txtAppName.Text) & "',PrintDate=" & IIf(timePrint = "", "null", "'" & timePrint & "'") & "," _
              & "PrintObject='" & Trim(txtAppObject.Text) & "',LoanType='" & Trim(cmbLoanType.SelectedValue) & "',LoanPurpose='" & Trim(CmbLoanPurpose.SelectedValue) & "'," _
              & "CollAcceptCode='" & Trim(CmbCollReq.SelectedValue) & "',LoanAmount='" & ChkNumber(txtAppAmount.Text) & "'," _
              & "LoanMonth='" & ChkNumber(txtPeriod.Text) & "',CurIntRate='" & ChkNumber(txtIntCur.Text) & "'," _
              & "MortgageName='" & Trim(txtMortName.Text) & "',CondPay='" & Trim(txtPayCond.Text) & "',CondNoInsure='" & Trim(txtNoCond.Text) & "'," _
              & "CondFirst='" & Trim(txtFirstCond.Text) & "',CondOther='" & Trim(txtOtherCond.Text) & "',LTVRatio='" & ChkNumber(txtLTV.Text) & "'," _
              & "CreditScoring='" & ChkNumber(txtCredit.Text) & "',ContractDate=" & IIf(timeContract = "", "null", "'" & timeContract & "'") & "," _
              & "DueDate=" & IIf(timeDue = "", "null", "'" & timeDue & "'") & ",ApproveDate=" & IIf(timeApprove = "", "null", "'" & timeApprove & "'") & "," _
              & "Guarantor='" & Trim(txtGuarantor.Text) & "',PrincipalBalance='" & ChkNumber(txtPrincBal.Text) & "',IntAccu='" & ChkNumber(txtInterest.Text) & "'," _
              & "OutstandingPenalty='" & ChkNumber(txtOutstand.Text) & "',DebtorStatus='" & Trim(txtDebtStatus.Text) & "',Operation='" & Trim(txtOperation.Text) & "'," _
              & "CustGroup='" & Trim(txtCustGroup.Text) & "',Project='" & Trim(txtProject.Text) & "',Tel='" & Trim(txtTel.Text) & "',BusType='" & Trim(txtBusType.Text) & "'," _
              & "DebtFix='" & Trim(txtDebtFix.Text) & "'" _
              & " where AppID='" & Trim(lblAppID.Text) & "' and Version='" & Trim(cSeq) & "' "

            GetExecuteNonQueryTran(cSql)
        End If

    End Sub
    Private Sub SaveMainPart2()
        Dim timeAssessor As String = ""
        Dim cSeq As Integer = 0

        If MaskAssessor.Checked = True Then
            timeAssessor = MaskAssessor.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        cSql = "update Temp_pAppGenCA_Part2 set Version='0' where AppID='" & Trim(lblAppID.Text) & "' and Version = '999' "
        GetExecuteNonQueryTran(cSql)

        cSql = "Delete pAppGenCA_Part2 where AppID='" & Trim(lblAppID.Text) & "' and Version = '0' "
        GetExecuteNonQueryTran(cSql)

        cSql = "insert into pAppGenCA_Part2  select * from Temp_pAppGenCA_Part2 where AppID='" & Trim(lblAppID.Text) & "' and Version = '0' "
        GetExecuteNonQueryTran(cSql)
        'cSql = "select * from pAppGenCA_Part2 where AppID='" & Trim(lblAppID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' and Version='" & Trim(cSeq) & "' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        '    If dt1.Rows.Count = 0 Then

        '    cSql = "insert into pAppGenCA_Part2 (AppID,CollNo,CollType,LandWidth,DeedDetail,Building,BuildSpace,BuildLocation," _
        '                & "BuildCoordinate,Holder,Obligation,Land1,Building1,Total1,Land2,Building2,Total2,Assessor,AssessorDate, " _
        '                & "InsureAmount,CollNote,OColltype,OAmount,ODeed,OtherDetail,ORightHolder,OObligation,OtherNote,Version,AssessComment,CollLevel) values ('" _
        '                & Trim(lblAppID.Text) & "','" & Trim(txtCollNo2.Text) & "','" & Trim(txtColltype.Text) & "','" & Trim(txtLandWidth.Text) & "','" _
        '                & Trim(txtDeed.Text) & "','" & Trim(txtBuilding.Text) & "','" & Trim(txtSpace.Text) & "','" & Trim(txtLocation.Text) & "','" _
        '                & Trim(txtCoordinate.Text) & "','" & Trim(txtHolder.Text) & "','" & Trim(txtOblig.Text) & "','" _
        '                & Trim(txtLand1.Text) & "','" & Trim(txtBuilding1.Text) & "','" & Trim(txtSum1.Text) & "','" _
        '                & Trim(txtLand2.Text) & "','" & Trim(txtBuilding2.Text) & "','" & Trim(txtSum2.Text) & "','" _
        '                & Trim(txtAssessor.Text) & "'," & IIf(timeAssessor = "", "null", "'" & timeAssessor & "'") & ",'" & Trim(txtInsure.Text) & "','" _
        '                & Trim(txtNote.Text) & "','" & Trim(txtOCollType.Text) & "','" & Trim(txtOAmount.Text) & "','" _
        '                & Trim(txtODeed.Text) & "','" & Trim(txtODetail.Text) & "','" & Trim(txtORightHolder.Text) & "','" _
        '                & Trim(txtOOblig.Text) & "','" & Trim(txtONote.Text) & "','" & Trim(cSeq) & "','" & Trim(txtComment.Text) & "','" & Trim(txtCollLevel.Text) & "')"
        '    GetExecuteNonQueryTran(cSql)

        '    Else

        '    cSql = "update pAppGenCA_Part2 set CollType='" & Trim(txtColltype.Text) & "',LandWidth='" & Trim(txtLandWidth.Text) & "',CollLevel='" & Trim(txtCollLevel.Text) & "'," _
        '          & "DeedDetail='" & Trim(txtDeed.Text) & "',Building='" & Trim(txtBuilding.Text) & "',BuildSpace='" & Trim(txtSpace.Text) & "'," _
        '          & "BuildLocation='" & Trim(txtLocation.Text) & "',BuildCoordinate='" & Trim(txtCoordinate.Text) & "',Holder='" & Trim(txtHolder.Text) & "'," _
        '          & "Obligation='" & Trim(txtOblig.Text) & "',Land1='" & Trim(txtLand1.Text) & "',Building1='" & Trim(txtBuilding1.Text) & "'," _
        '          & "Total1='" & Trim(txtSum1.Text) & "',Land2='" & Trim(txtLand2.Text) & "',Building2='" & Trim(txtBuilding2.Text) & "'," _
        '          & "Total2='" & Trim(txtSum2.Text) & "',Assessor='" & Trim(txtAssessor.Text) & "',AssessorDate=" & IIf(timeAssessor = "", "null", "'" & timeAssessor & "'") & "," _
        '          & "InsureAmount='" & Trim(txtInsure.Text) & "',CollNote='" & Trim(txtNote.Text) & "',OColltype='" & Trim(txtOCollType.Text) & "'," _
        '          & "OAmount='" & Trim(txtOAmount.Text) & "',ODeed='" & Trim(txtODeed.Text) & "',OtherDetail='" & Trim(txtODetail.Text) & "'," _
        '          & "ORightHolder='" & Trim(txtORightHolder.Text) & "',OObligation='" & Trim(txtOOblig.Text) & "',AssessComment='" & Trim(txtComment.Text) & "'," _
        '          & "OtherNote='" & Trim(txtONote.Text) & " '" _
        '          & " where AppID='" & Trim(lblAppID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "'and Version='" & Trim(cSeq) & "' "

        '    GetExecuteNonQueryTran(cSql)
        '    End If

    End Sub
    Private Sub SavePart3and4()


        Me.Cursor = Cursors.WaitCursor

        Dim timeP1Regist As String = ""
        Dim timeP1Holder As String = ""
        Dim timeP2Search As String = ""
        Dim cSeq As Integer = 0

        If MaskRegist.Checked = True Then
            timeP1Regist = MaskRegist.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskHolderDet.Checked = True Then
            timeP1Holder = MaskHolderDet.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskSearch.Checked = True Then
            timeP2Search = MaskSearch.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If



        cSql = "select * from pAppGenCA_Part3 where AppID='" & Trim(lblAppID.Text) & "' and Version='" & Trim(cSeq) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then

            cSql = "insert into pAppGenCA_Part3 (AppID,CompanyName,NitiNo,RegistDate,Address,RegCapital,CommonStock,PricePerStock," _
                        & "HolderDetDate,CreditHistory,CRCompany,CRReportNo,CRSearchDate,CRNoAccount,CRCloseAccount,CRAccountStatus," _
                        & "Accounting,AbilityOfRepay,AnalystSummary,Version) values ('" _
                        & Trim(lblAppID.Text) & "','" & Trim(txtP1Comp.Text) & "','" & Trim(txtP1NitiNo.Text) & "'," & IIf(timeP1Regist = "", "null", "'" & timeP1Regist & "'") & ",'" _
                        & Trim(txtAddress.Text) & "','" & ChkNumber(txtRegCapital.Text) & "','" & Trim(txtCommonStock.Text) & "','" & ChkNumber(txtPriceperStock.Text) & "'," _
                        & IIf(timeP1Holder = "", "null", "'" & timeP1Holder & "'") & ",'" & Trim(txtCreditHistory.Text) & "','" & Trim(txtP2Comp.Text) & "','" _
                        & Trim(txtP2RepNo.Text) & "'," & IIf(timeP2Search = "", "null", "'" & timeP2Search & "'") & ",'" & Trim(txtP2AccAmt.Text) & "','" _
                        & Trim(txtP2CloseAcc.Text) & "','" & Trim(txtP2AccStats.Text) & "','" & Trim(txtAccounting.Text) & "','" _
                        & Trim(txtPaybackAbility.Text) & "','" & Trim(txtSummary.Text) & "','" & Trim(cSeq) & "')"
            GetExecuteNonQueryTran(cSql)

        Else

            cSql = "update pAppGenCA_Part3 set CompanyName='" & Trim(txtP1Comp.Text) & "',NitiNo='" & Trim(txtP1NitiNo.Text) & "'," _
                  & "RegistDate=" & IIf(timeP1Regist = "", "null", "'" & timeP1Regist & "'") & ",Address='" & Trim(txtAddress.Text) & "',RegCapital='" & ChkNumber(txtRegCapital.Text) & "'," _
                  & "CommonStock='" & Trim(txtCommonStock.Text) & "',PricePerStock='" & ChkNumber(txtPriceperStock.Text) & "',HolderDetDate=" & IIf(timeP1Holder = "", "null", "'" & timeP1Holder & "'") & "," _
                  & "CreditHistory='" & Trim(txtCreditHistory.Text) & "',CRCompany='" & Trim(txtP2Comp.Text) & "',CRReportNo='" & Trim(txtP2RepNo.Text) & "'," _
                  & "CRSearchDate=" & IIf(timeP2Search = "", "null", "'" & timeP2Search & "'") & ",CRNoAccount='" & Trim(txtP2AccAmt.Text) & "'," _
                  & "CRCloseAccount='" & Trim(txtP2CloseAcc.Text) & "',CRAccountStatus='" & Trim(txtP2AccStats.Text) & "',Accounting='" & Trim(txtAccounting.Text) & "'," _
                  & "AbilityOfRepay='" & Trim(txtPaybackAbility.Text) & "',AnalystSummary='" & Trim(txtSummary.Text) & "'" _
                  & " where AppID='" & Trim(lblAppID.Text) & "' and Version='" & Trim(cSeq) & "' "

            GetExecuteNonQueryTran(cSql)
        End If

        Dim Type1 As String = 1
        Dim Type2 As String = 2

        If DgvPart1.Rows.Count > 0 Then

            Dim cMainSeq As Integer = 0

            ''Delete Insert''''''''''''''''
            cSql = "Delete pAppGenCA_Part4 where AppID='" & Trim(lblAppID.Text) & "' and pType='" & Type1 & "' and MainSeq='" & cMainSeq & "' "
            GetExecuteNonQuery(cSql)

            Dim cP1Seq As String = ""
            Dim cP1List As String = ""
            Dim cP1Amt As String = ""
            Dim cP1Ratio As String = ""


            For i = 0 To DgvPart1.RowCount - 1
                If IsDBNull(DgvPart1.Rows(i).Cells(0).Value) = True Then
                    cP1Seq = ""
                Else
                    cP1Seq = DgvPart1.Rows(i).Cells(0).Value
                End If
                If IsDBNull(DgvPart1.Rows(i).Cells(1).Value) = True Then
                    cP1List = ""
                Else
                    cP1List = DgvPart1.Rows(i).Cells(1).Value
                End If
                If IsDBNull(DgvPart1.Rows(i).Cells(2).Value) = True Then
                    cP1Amt = ""
                Else
                    cP1Amt = DgvPart1.Rows(i).Cells(2).Value
                End If
                If IsDBNull(DgvPart1.Rows(i).Cells(3).Value) = True Then
                    cP1Ratio = ""
                Else
                    cP1Ratio = DgvPart1.Rows(i).Cells(3).Value
                End If

                cSql = "insert into pAppGenCA_Part4 (AppID,pType,Version,PartyName,Amount,AmountRatio,MainSeq) values ('" & Trim(lblAppID.Text) & "','" & Trim(Type1) & "','" _
                                & Trim(cP1Seq) & "','" & Trim(cP1List) & "','" & CDec(ChkNumber(cP1Amt)) & "','" & CDec(ChkNumber(cP1Ratio)) & "','" & Trim(cMainSeq) & "')"
                GetExecuteNonQueryTran(cSql)

            Next i

        End If
        If DgvPart2.Rows.Count > 0 Then
            Dim cMainSeq As Integer = 0


            ''Delete Insert''''''''''''''''
            cSql = "Delete pAppGenCA_Part4 where AppID='" & Trim(lblAppID.Text) & "' and pType='" & Type2 & "' and MainSeq='" & cMainSeq & "' "
            GetExecuteNonQuery(cSql)

            Dim cP2Seq As String = ""
            Dim cP2List As String = ""
            Dim cP2Amt As String = ""

            For i = 0 To DgvPart2.RowCount - 1
                If IsDBNull(DgvPart1.Rows(i).Cells(0).Value) = True Then
                    cP2Seq = ""
                Else
                    cP2Seq = DgvPart2.Rows(i).Cells(0).Value
                End If
                If IsDBNull(DgvPart2.Rows(i).Cells(1).Value) = True Then
                    cP2List = ""
                Else
                    cP2List = DgvPart2.Rows(i).Cells(1).Value
                End If
                If IsDBNull(DgvPart2.Rows(i).Cells(2).Value) = True Then
                    cP2Amt = ""
                Else
                    cP2Amt = DgvPart2.Rows(i).Cells(2).Value
                End If

                cSql = "insert into pAppGenCA_Part4 (AppID,pType,Version,SumList,SumAmount,MainSeq) values ('" & Trim(lblAppID.Text) & "','" & Trim(Type2) & "','" _
                                            & Trim(cP2Seq) & "','" & Trim(cP2List) & "','" & CDec(ChkNumber(cP2Amt)) & "','" & Trim(cMainSeq) & "')"
                GetExecuteNonQueryTran(cSql)
            Next i

        End If
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub BtnInsertPart1_Click(sender As Object, e As EventArgs) Handles BtnInsertPart1.Click
        If Trim(txtP1Seq.Text) = "" Then
            MsgBox("Please Insert Seq No.", MsgBoxStyle.Information)
            txtP1Seq.Focus()
            Exit Sub
        End If

        If Trim(txtP1Name.Text) = "" Then
            MsgBox("Please Insert Name", MsgBoxStyle.Information)
            txtP1Name.Focus()
            Exit Sub
        End If

        If Trim(txtP1Amount.Text) = "" Or ChkNumber(txtP1Amount.Text) = 0 Then
            MsgBox("Please Insert Amount", MsgBoxStyle.Information)
            txtP1Amount.Focus()
            Exit Sub
        End If

        If Trim(txtP1Ratio.Text) = "" Then
            MsgBox("Please Insert Ratio", MsgBoxStyle.Information)
            txtP1Ratio.Focus()
            Exit Sub
        End If

        With DgvPart1
            For i As Integer = 0 To .Rows.Count() - 1

                If .Rows(i).Cells(0).Value = txtP1Seq.Text Then
                    .Rows.RemoveAt(i)
                    Exit For
                End If

            Next i
            .Rows.Add(txtP1Seq.Text, txtP1Name.Text, txtP1Amount.Text, txtP1Ratio.Text)
        End With

        txtP1Seq.Text = ""
        txtP1Name.Text = ""
        txtP1Amount.Text = ""
        txtP1Ratio.Text = ""
    End Sub

    Private Sub BtnInsertPart2_Click(sender As Object, e As EventArgs) Handles BtnInsertPart2.Click
        If Trim(txtP2Seq.Text) = "" Then
            MsgBox("Please Insert Seq No.", MsgBoxStyle.Information)
            txtP2Seq.Focus()
            Exit Sub
        End If

        If Trim(txtP2Name.Text) = "" Then
            MsgBox("Please Insert Name", MsgBoxStyle.Information)
            txtP2Name.Focus()
            Exit Sub
        End If

        If Trim(txtP2Price.Text) = "" Or ChkNumber(txtP2Price.Text) = 0 Then
            MsgBox("Please Insert Price", MsgBoxStyle.Information)
            txtP2Price.Focus()
            Exit Sub
        End If

        With DgvPart2
            For i As Integer = 0 To .Rows.Count() - 1

                If .Rows(i).Cells(0).Value = txtP2Seq.Text Then
                    .Rows.RemoveAt(i)
                    Exit For
                End If

            Next i
            .Rows.Add(txtP2Seq.Text, txtP2Name.Text, txtP2Price.Text)
        End With

        txtP2Seq.Text = ""
        txtP2Name.Text = ""
        txtP2Price.Text = ""

    End Sub

    Private Sub DgvPart1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPart1.CellContentClick
        If DgvPart1.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 And e.ColumnIndex = 4 Then
            Exit Sub
        End If

        If e.ColumnIndex = 4 Then
            If MsgBox("Confirm to Delete?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
            DgvPart1.Rows.RemoveAt(e.RowIndex)
            txtP1Seq.Text = ""
            txtP1Name.Text = ""
            txtP1Amount.Text = ""
            txtP1Ratio.Text = ""
        End If
    End Sub

    Private Sub DgvPart2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPart2.CellContentClick
        If DgvPart2.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 And e.ColumnIndex = 3 Then
            Exit Sub
        End If

        If e.ColumnIndex = 3 Then
            If MsgBox("Confirm to Delete?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
            DgvPart2.Rows.RemoveAt(e.RowIndex)
            txtP2Seq.Text = ""
            txtP2Name.Text = ""
            txtP2Price.Text = ""
        End If
    End Sub
    Private Sub DgvPart1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPart1.CellDoubleClick
        If DgvPart1.Rows.Count = 0 Then
            Exit Sub
        End If

        With DgvPart1.CurrentRow
            txtP1Seq.Text = .Cells(0).Value.ToString
            txtP1Name.Text = .Cells(1).Value.ToString
            txtP1Amount.Text = .Cells(2).Value.ToString
            txtP1Ratio.Text = .Cells(3).Value.ToString
        End With
    End Sub
    Private Sub DgvPart2_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPart2.CellDoubleClick
        If DgvPart2.Rows.Count = 0 Then
            Exit Sub
        End If

        With DgvPart2.CurrentRow
            txtP2Seq.Text = .Cells(0).Value.ToString
            txtP2Name.Text = .Cells(1).Value.ToString
            txtP2Price.Text = .Cells(2).Value.ToString
        End With
    End Sub
    'Private Sub txtLTV_LostFocus(sender As Object, e As EventArgs) Handles txtLTV.LostFocus
    '    'txtLTV.Text = ShowNumber(ChkNumber(txtLTV.Text), 2)
    'End Sub
    Private Sub txtCredit_LostFocus(sender As Object, e As EventArgs) Handles txtCredit.LostFocus
        txtCredit.Text = ShowNumber(ChkNumber(txtCredit.Text), 2)
    End Sub
    Private Sub txtCredit_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCredit.KeyPress
        e.Handled = KeyNumber(txtCredit.Text, e)
    End Sub
    Private Sub txtPrincBal_LostFocus(sender As Object, e As EventArgs) Handles txtPrincBal.LostFocus
        txtPrincBal.Text = ShowNumber(ChkNumber(txtPrincBal.Text), 2)
    End Sub
    Private Sub txtPrincBal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPrincBal.KeyPress
        e.Handled = KeyNumber(txtPrincBal.Text, e)
    End Sub
    Private Sub txtInterest_LostFocus(sender As Object, e As EventArgs) Handles txtInterest.LostFocus
        txtInterest.Text = ShowNumber(ChkNumber(txtInterest.Text), 2)
    End Sub
    Private Sub txtInterest_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtInterest.KeyPress
        e.Handled = KeyNumber(txtInterest.Text, e)
    End Sub
    Private Sub txtOutstand_LostFocus(sender As Object, e As EventArgs) Handles txtOutstand.LostFocus
        txtOutstand.Text = ShowNumber(ChkNumber(txtOutstand.Text), 2)
    End Sub
    Private Sub txtOutstand_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtOutstand.KeyPress
        e.Handled = KeyNumber(txtOutstand.Text, e)
    End Sub
    ''
    Private Sub txtRegCapital_LostFocus(sender As Object, e As EventArgs) Handles txtRegCapital.LostFocus
        txtRegCapital.Text = ShowNumber(ChkNumber(txtRegCapital.Text), 2)
    End Sub
    Private Sub txtRegCapital_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRegCapital.KeyPress
        e.Handled = KeyNumber(txtRegCapital.Text, e)
    End Sub
    Private Sub txtP1Ratio_LostFocus(sender As Object, e As EventArgs) Handles txtP1Ratio.LostFocus
        txtP1Ratio.Text = ShowNumber(ChkNumber(txtP1Ratio.Text), 2)
    End Sub
    Private Sub txtP1Ratio_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtP1Ratio.KeyPress
        e.Handled = KeyNumber(txtP1Ratio.Text, e)
    End Sub
    Private Sub txtPriceperStock_LostFocus(sender As Object, e As EventArgs) Handles txtPriceperStock.LostFocus
        txtPriceperStock.Text = ShowNumber(ChkNumber(txtPriceperStock.Text), 2)
    End Sub
    Private Sub txtPriceperStock_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPriceperStock.KeyPress
        e.Handled = KeyNumber(txtPriceperStock.Text, e)
    End Sub
    Private Sub txtP2Price_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtP2Price.KeyPress
        e.Handled = KeyNumber(txtP2Price.Text, e)
    End Sub
    Private Sub txtP2Price_LostFocus(sender As Object, e As EventArgs) Handles txtP2Price.LostFocus
        txtP2Price.Text = ShowNumber(ChkNumber(txtP2Price.Text), 2)
    End Sub
    Private Sub txtP2Seq_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtP2Seq.KeyPress
        e.Handled = KeyNumber(txtP2Seq.Text, e)
    End Sub
    ''
    Private Sub txtCommonStock_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCommonStock.KeyPress
        e.Handled = KeyNumber(txtCommonStock.Text, e)
    End Sub
    Private Sub txtP1Seq_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtP1Seq.KeyPress
        e.Handled = KeyNumber(txtP1Seq.Text, e)
    End Sub
    Private Sub txtP1Amount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtP1Amount.KeyPress
        e.Handled = KeyNumber(txtP1Amount.Text, e)
    End Sub
    Private Sub txtP2AccAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtP2AccAmt.KeyPress
        e.Handled = KeyNumber(txtP2AccAmt.Text, e)
    End Sub
    Private Sub txtP2CloseAcc_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtP2CloseAcc.KeyPress
        e.Handled = KeyNumber(txtP2CloseAcc.Text, e)
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Me.Cursor = Cursors.WaitCursor

        Dim cSeq1 As Integer = 0
        Dim cSeq2 As Integer = 0
        Dim cSeq3 As Integer = 0
        Dim cSeq4 As Integer = 0
        Dim cCond As String = ""

        'cSql = "select * from pAppGenCA_Part1 where Version='0' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    cSeq1 = 0
        'End If

        cCond = "{pAppGenCA_Part1.AppID}='" & lblAppID.Text & "' and {pAppGenCA_Part1.Version}=" & cSeq1 & ""

        'cSql = "select * from pAppGenCA_Part2 where Version='0' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    cSeq2 = 0
        'End If

        'cSql = "select * from pAppGenCA_Part3 where Version='0' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    cSeq3 = 0
        'End If

        'cSql = "select * from pAppGenCA_Part4 where MainSeq='0' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    cSeq4 = 0
        'End If

        frmReport.PrintReportCA("rptSumCA.rpt", cCond, cSeq1, cSeq2, cSeq3, cSeq4)

        Me.Cursor = Cursors.Default
        frmReport.Show()
    End Sub
    Private Sub SaveVersion()
        Dim cSeq As Integer = 0
        Dim NewcSeq As Integer = 0
        'If txtMainSeq.Text = "" Then
        '    cSeq = 0
        'Else
        '    cSeq = txtMainSeq.Text
        'End If

        Try
            BeginTran()
            'delete
            cSql = "Delete Temp_pAppGenCA_Part1 where AppID='" & Trim(lblAppID.Text) & "' "
            GetExecuteNonQuery(cSql)
            cSql = "Delete Temp_pAppGenCA_Part2 where AppID='" & Trim(lblAppID.Text) & "' and Version <> '999' "
            GetExecuteNonQuery(cSql)
            cSql = "Delete Temp_pAppGenCA_Part3 where AppID='" & Trim(lblAppID.Text) & "' "
            GetExecuteNonQuery(cSql)
            cSql = "Delete Temp_pAppGenCA_Part4 where AppID='" & Trim(lblAppID.Text) & "' "
            GetExecuteNonQuery(cSql)

            'insert to temp
            cSql = "insert into Temp_pAppGenCA_Part1  Select * from pAppGenCA_Part1 where AppID='" & Trim(lblAppID.Text) & "' and Version='0' "
            GetExecuteNonQueryTran(cSql)
            cSql = "insert into Temp_pAppGenCA_Part2  Select * from pAppGenCA_Part2 where AppID='" & Trim(lblAppID.Text) & "' and Version='0' "
            GetExecuteNonQueryTran(cSql)
            cSql = "insert into Temp_pAppGenCA_Part3  Select * from pAppGenCA_Part3 where AppID='" & Trim(lblAppID.Text) & "' and Version='0' "
            GetExecuteNonQueryTran(cSql)
            cSql = "insert into Temp_pAppGenCA_Part4  Select * from pAppGenCA_Part4 where AppID='" & Trim(lblAppID.Text) & "' and MainSeq='0' "
            GetExecuteNonQueryTran(cSql)

            'MaxSeq + 1 ตัวเดัยวพอเพราะที่เหลือมีค่าเท่ากัน
            cSql = "select MAX(Version) as Version from pAppGenCA_Part1 where AppID='" & Trim(lblAppID.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                NewcSeq = IIf(IsDBNull(dt1.Rows(0).Item("Version")), 0, dt1.Rows(0).Item("Version"))
                NewcSeq = NewcSeq + 1
            Else
                NewcSeq = 0
            End If

            If NewcSeq <> 0 Then
                cSql = "update Temp_pAppGenCA_Part1 set Version='" & NewcSeq & "' where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)


                cSql = "update Temp_pAppGenCA_Part2 set Version='" & NewcSeq & "' where AppID='" & Trim(lblAppID.Text) & "' and Version <> '999' "
                GetExecuteNonQueryTran(cSql)


                cSql = "update Temp_pAppGenCA_Part3 set Version='" & NewcSeq & "' where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)


                cSql = "update Temp_pAppGenCA_Part4 set MainSeq='" & NewcSeq & "' where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)

                'CommitTran()
                'update to main table
                cSql = "insert into pAppGenCA_Part1  select * from Temp_pAppGenCA_Part1 where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)
                cSql = "insert into pAppGenCA_Part2  select * from Temp_pAppGenCA_Part2 where AppID='" & Trim(lblAppID.Text) & "' and Version <> '999' "
                GetExecuteNonQueryTran(cSql)
                cSql = "insert into pAppGenCA_Part3  select * from Temp_pAppGenCA_Part3 where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)
                cSql = "insert into pAppGenCA_Part4  select * from Temp_pAppGenCA_Part4 where AppID='" & Trim(lblAppID.Text) & "' "
                GetExecuteNonQueryTran(cSql)

            End If
            CommitTran()

        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub
    Private Sub SaveVersionPart2()
        Dim cSeq As Integer = 999
        Dim NewcSeq As Integer = 0

        Try
            BeginTran()

            'cSql = "insert into Temp_pAppGenCA_Part2  Select * from pAppGenCA_Part2 where AppID='" & Trim(lblAppID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' and Version='999' "
            'GetExecuteNonQueryTran(cSql)

            Dim timeAssessor As String = ""

            If MaskAssessor.Checked = True Then
                timeAssessor = MaskAssessor.Value.ToString("yyyy/MM/dd", engDateFormat)
            End If


            cSql = "select * from Temp_pAppGenCA_Part2 where AppID='" & Trim(lblAppID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "' and Version='" & Trim(cSeq) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then

                cSql = "insert into Temp_pAppGenCA_Part2 (AppID,CollNo,CollType,LandWidth,DeedDetail,Building,BuildSpace,BuildLocation," _
                        & "BuildCoordinate,Holder,Obligation,Land1,Building1,Total1,Land2,Building2,Total2,Assessor,AssessorDate, " _
                        & "InsureAmount,CollNote,OColltype,OAmount,ODeed,OtherDetail,ORightHolder,OObligation,OtherNote,Version,AssessComment,CollLevel) values ('" _
                        & Trim(lblAppID.Text) & "','" & Trim(txtCollNo2.Text) & "','" & Trim(txtColltype.Text) & "','" & Trim(txtLandWidth.Text) & "','" _
                        & Trim(txtDeed.Text) & "','" & Trim(txtBuilding.Text) & "','" & Trim(txtSpace.Text) & "','" & Trim(txtLocation.Text) & "','" _
                        & Trim(txtCoordinate.Text) & "','" & Trim(txtHolder.Text) & "','" & Trim(txtOblig.Text) & "','" _
                        & Trim(txtLand1.Text) & "','" & Trim(txtBuilding1.Text) & "','" & Trim(txtSum1.Text) & "','" _
                        & Trim(txtLand2.Text) & "','" & Trim(txtBuilding2.Text) & "','" & Trim(txtSum2.Text) & "','" _
                        & Trim(txtAssessor.Text) & "'," & IIf(timeAssessor = "", "null", "'" & timeAssessor & "'") & ",'" & Trim(txtInsure.Text) & "','" _
                        & Trim(txtNote.Text) & "','" & Trim(txtOCollType.Text) & "','" & Trim(txtOAmount.Text) & "','" _
                        & Trim(txtODeed.Text) & "','" & Trim(txtODetail.Text) & "','" & Trim(txtORightHolder.Text) & "','" _
                        & Trim(txtOOblig.Text) & "','" & Trim(txtONote.Text) & "','" & Trim(cSeq) & "','" & Trim(txtComment.Text) & "','" & Trim(txtCollLevel.Text) & "')"
                GetExecuteNonQueryTran(cSql)

            Else

                cSql = "update Temp_pAppGenCA_Part2 set CollType='" & Trim(txtColltype.Text) & "',LandWidth='" & Trim(txtLandWidth.Text) & "',CollLevel='" & Trim(txtCollLevel.Text) & "'," _
                  & "DeedDetail='" & Trim(txtDeed.Text) & "',Building='" & Trim(txtBuilding.Text) & "',BuildSpace='" & Trim(txtSpace.Text) & "'," _
                  & "BuildLocation='" & Trim(txtLocation.Text) & "',BuildCoordinate='" & Trim(txtCoordinate.Text) & "',Holder='" & Trim(txtHolder.Text) & "'," _
                  & "Obligation='" & Trim(txtOblig.Text) & "',Land1='" & Trim(txtLand1.Text) & "',Building1='" & Trim(txtBuilding1.Text) & "'," _
                  & "Total1='" & Trim(txtSum1.Text) & "',Land2='" & Trim(txtLand2.Text) & "',Building2='" & Trim(txtBuilding2.Text) & "'," _
                  & "Total2='" & Trim(txtSum2.Text) & "',Assessor='" & Trim(txtAssessor.Text) & "',AssessorDate=" & IIf(timeAssessor = "", "null", "'" & timeAssessor & "'") & "," _
                  & "InsureAmount='" & Trim(txtInsure.Text) & "',CollNote='" & Trim(txtNote.Text) & "',OColltype='" & Trim(txtOCollType.Text) & "'," _
                  & "OAmount='" & Trim(txtOAmount.Text) & "',ODeed='" & Trim(txtODeed.Text) & "',OtherDetail='" & Trim(txtODetail.Text) & "'," _
                  & "ORightHolder='" & Trim(txtORightHolder.Text) & "',OObligation='" & Trim(txtOOblig.Text) & "',AssessComment='" & Trim(txtComment.Text) & "'," _
                  & "OtherNote='" & Trim(txtONote.Text) & " '" _
                  & " where AppID='" & Trim(lblAppID.Text) & "' and CollNo='" & Trim(txtCollNo2.Text) & "'and Version='" & Trim(cSeq) & "' "

                GetExecuteNonQueryTran(cSql)
            End If
            CommitTran()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub
    Private Sub btnSaveOld_Click(sender As Object, e As EventArgs) Handles btnSaveOld.Click
        If txtAppName.Text = "" Then
            MsgBox("Please Insert Editor Name ", MsgBoxStyle.Information)
            txtAppName.Focus()
            Exit Sub
        End If

        If txtCollNo2.Text = "" Then
            MsgBox("Please Select Collateral Number ", MsgBoxStyle.Information)
            txtCollNo2.Focus()
            Exit Sub
        End If

        If txtP1Comp.Text = "" Then
            MsgBox("Please Insert Company Name ", MsgBoxStyle.Information)
            txtP1Comp.Focus()
            Exit Sub
        End If

        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        If MsgBox("Need to Save Version?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
            SaveVersion()
        Else
        End If

        Try
            BeginTran()

            SaveMainPart1()
            SaveMainPart2()
            SavePart3and4()

            CommitTran()

            MsgBox("Save Completed", MsgBoxStyle.Information)

            ShowDgvPart1()
            ShowDgvPart2()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub
    Private Sub RefreshContractHis()
        ListHistory.Items.Clear()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim str(11) As String
        Dim itm As ListViewItem
        For i = 0 To dt1.Rows.Count - 1
            str(1) = IIf(IsDBNull(dt1.Rows(i).Item("Version")), "", dt1.Rows(i).Item("Version"))
            str(2) = ChkNull(dt1.Rows(i).Item("AppID"))
            str(3) = IIf(IsDBNull(dt1.Rows(i).Item("AppCifNo")), "", dt1.Rows(i).Item("AppCifNo"))
            str(4) = ChkNull(dt1.Rows(i).Item("AppCIFName"))
            str(5) = ChkNull(dt1.Rows(i).Item("CIFNo1"))
            str(6) = ChkNull(dt1.Rows(i).Item("CIFNo2"))
            str(7) = ChkNull(dt1.Rows(i).Item("CIFNo3"))
            str(8) = ChkNull(dt1.Rows(i).Item("LoanType"))
            str(9) = Format(dt1.Rows(i).Item("LoanAmount"), "#,##0.00")
            str(10) = IIf(IsDBNull(dt1.Rows(i).Item("PDate")), "", dt1.Rows(i).Item("PDate"))
            itm = New ListViewItem(str)
            ListHistory.Items.Add(itm)
            itm = Nothing
        Next
        dt1.Dispose()
    End Sub
    Private Sub HeaderContractHis()
        ListHistory.Clear()
        ListHistory.View = View.Details
        ListHistory.GridLines = True
        ListHistory.FullRowSelect = True
        ListHistory.HeaderStyle = ColumnHeaderStyle.Nonclickable
        ListHistory.Columns.Add("", 5, HorizontalAlignment.Left)
        ListHistory.Columns.Add("Version No.", 90, HorizontalAlignment.Center)
        ListHistory.Columns.Add("AppID", 80, HorizontalAlignment.Left)
        ListHistory.Columns.Add("App CIFNo.", 90, HorizontalAlignment.Left)
        ListHistory.Columns.Add("App CIFName", 100, HorizontalAlignment.Center)
        ListHistory.Columns.Add("CIF-Borrow 1", 100, HorizontalAlignment.Left)
        ListHistory.Columns.Add("CIF-Borrow 2", 100, HorizontalAlignment.Left)
        ListHistory.Columns.Add("CIF-Borrow 3", 100, HorizontalAlignment.Left)
        ListHistory.Columns.Add("LoanType", 100, HorizontalAlignment.Left)
        ListHistory.Columns.Add("Loan Amt.", 90, HorizontalAlignment.Right)
        ListHistory.Columns.Add("Print Date", 90, HorizontalAlignment.Right)
    End Sub
    Private Sub FindCAHistory()
        HeaderContractHis()
        cSql = "SELECT Version, AppID,AppCIFNo, (Cust_Name +' '+Cust_LastName) as AppCIFName, " &
               "CIFNo1,CIFNo2,CIFNo3,(LoanType+' '+HireName) as LoanType, LoanAmount," &
               "  Convert(VARCHAR(10), DATEADD(yyyy,+543,CONVERT(nvarchar,PrintDate)),103) as PDate  FROM  pAppGenCA_Part1 as a left outer join mCustomer as b on a.AppCifNo = b.Cust_Code  " &
                "LEFT OUTER JOIN mLoanType as c on a.LoanType = c.HireID where AppID='" & lblAppID.Text & "' " &
                "  and AppCIFNo='" & txtCustID.Text & "' and a.Version <> '0' order by a.Version "
        RefreshContractHis()
    End Sub
    'Private Sub FindContract()
    '    HeaderContract()
    '    Dim check As Boolean = True
    '    cSql = "SELECT  ConID, AppID,ConStatus,AppCIFNo, (Cust_Name +' '+Cust_LastName) as CustName, " &
    '           "(ApplyType+' '+LoanReqName) as Apply, (LoanType+' '+HireName) as LoanType, LoanAmount," &
    '           " LoanBalance, Convert(VARCHAR(10), DATEADD(yyyy,+543,CONVERT(nvarchar,FirstPayDate)),103) as Fdate  FROM  pAppContract as a LEFT OUTER JOIN  " &
    '           "dbo.mCustomer as b On a.AppCIFNo = b.Cust_Code LEFT OUTER JOIN " &
    '           "dbo.mLoanRequest as c on a.ApplyType = c.LoanReqType LEFT OUTER JOIN " &
    '           "dbo.mLoanType as d on a.LoanType = d.HireID order by AppID "
    '    RefreshContract()
    'End Sub
    Private Sub btnShowHis_Click(sender As Object, e As EventArgs) Handles btnShowHis.Click
        PanelHistory.Visible = True
        PanelHistory.BringToFront()
        FindCAHistory()
    End Sub
    Private Sub ListHistory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListHistory.SelectedIndexChanged
        txtMainSeq.Text = ListHistory.FocusedItem.SubItems(1).Text()
        lblAppID.Text = ListHistory.FocusedItem.SubItems(2).Text()
        txtCustID.Text = ListHistory.FocusedItem.SubItems(3).Text()
        txtCustName.Text = ListHistory.FocusedItem.SubItems(4).Text()
        PanelHistory.Visible = False
        'GetOutstanding()     
    End Sub

    Private Sub btnCloseHis_Click(sender As Object, e As EventArgs) Handles btnCloseHis.Click
        PanelHistory.Visible = False
    End Sub

    Private Sub txtMainSeq_TextChanged(sender As Object, e As EventArgs) Handles txtMainSeq.TextChanged
        'ShowBorrow()
        ShowContract()
        ShowSelectList()

        ShowPart1()
        If txtPayCond.Text = "" Then
            ShowIntrate()
        End If
        ClearForNewAppID()

        ClearPart2()
        ShowPart3()

        ShowDgvPart1()
        ShowDgvPart2()

        TabMain.SelectedIndex = 0
    End Sub

    Private Sub btnSavePart2Temp_Click(sender As Object, e As EventArgs) Handles btnSavePart2Temp.Click
        'delete part2 where Version <> 999
        If txtCollNo2.Text = "" Then
            MsgBox("Please Select Collateral No. ", MsgBoxStyle.Information)
            DgvListColl.Focus()
            Exit Sub
        End If

        If MsgBox("Confirm to Save Edit Collateral ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        SaveVersionPart2()
        DgvListColl.Enabled = True
        'สีพื้นหลัง
        DgvListColl.BackgroundColor = Color.White
        'สีอักษร
        DgvListColl.ForeColor = Color.Black
        'สีheader
        DgvListColl.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        'รูปแบบheader
        DgvListColl.EnableHeadersVisualStyles = True
        BtnFindConID.Enabled = True
        btnShowHis.Enabled = True
        MsgBox("Edit Collateral Completed", MsgBoxStyle.Information)

    End Sub

End Class