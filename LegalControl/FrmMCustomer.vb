
Imports System.Data.SqlClient
Imports System.IO

Public Class FrmMCustomer
    Dim _FindId As String
    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property
    Private Sub CmbAProv1_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbAProv1.SelectedValueChanged
        GetAumper()
        If ChkAddr2.Checked = True Then
            If CmbAProv1.SelectedIndex > 0 Then
                CmbAProv2.SelectedValue = CmbAProv1.SelectedValue
                GetAumper2()
            Else
                CmbAProv2.SelectedIndex = -1
            End If
        End If
        If ChkAddr3.Checked = True Then
            If CmbAProv1.SelectedIndex > 0 Then
                CmbAProv3.SelectedValue = CmbAProv1.SelectedValue
                GetAumper3()
            Else
                CmbAProv3.SelectedIndex = -1
            End If
        End If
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
        cmbAum1.DataSource = ds1.Tables(0)
        cmbAum1.ValueMember = cFieldID
        cmbAum1.DisplayMember = cFieldName
        cmbTum1.SelectedIndex = -1
        TxPos1.Text = ""
        ds1.Dispose()

    End Sub

    Private Sub cmbAum1_LostFocus(sender As Object, e As EventArgs) Handles cmbAum1.LostFocus
        GetTambon()
        If ChkAddr2.Checked = True Then
            If cmbAum1.SelectedIndex > 0 Then

                cmbAum2.SelectedValue = cmbAum1.SelectedValue
                GetTambon2()
            Else
                cmbAum2.SelectedIndex = -1
            End If
        End If
        If ChkAddr3.Checked = True Then
            If cmbAum1.SelectedIndex > 0 Then

                cmbAum3.SelectedValue = cmbAum1.SelectedValue
                GetTambon3()
            Else
                cmbAum3.SelectedIndex = -1
            End If
        End If
    End Sub

    Private Sub GetTambon()
        Dim cDBTable As String = "mTambon"
        Dim cFieldID As String = "TambonID"
        Dim cFieldName As String = "TambonName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable _
            & " where ProvID='" & CmbAProv1.SelectedValue & "' and AumperID='" & cmbAum1.SelectedValue & "'"
        ds1 = GetExecuteDataSet(cSql)
        cmbTum1.DataSource = ds1.Tables(0)
        cmbTum1.ValueMember = cFieldID
        cmbTum1.DisplayMember = cFieldName
        cmbTum1.SelectedIndex = -1
        ds1.Dispose()

    End Sub

    'Private Sub cmbTum1_LostFocus(sender As Object, e As EventArgs) Handles cmbTum1.LostFocus
    Private Sub cmbTum1_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbTum1.SelectedValueChanged
        GetPostCode()
        If ChkAddr2.Checked = True Then
            If cmbTum1.SelectedIndex > 0 Then
                cmbTum2.SelectedValue = cmbTum1.SelectedValue
                GetPostCode2()
            Else
                cmbTum2.SelectedIndex = -1
            End If

        End If
        If ChkAddr3.Checked = True Then
            If cmbTum1.SelectedIndex > 0 Then
                cmbTum3.SelectedValue = cmbTum1.SelectedValue
                GetPostCode3()
            Else
                cmbTum3.SelectedIndex = -1
            End If
        End If
    End Sub
    Private Sub GetPostCode()
        Dim cTambon1 As String = ""
        If cmbTum1.SelectedIndex > 0 Then cTambon1 = cmbTum1.SelectedValue
        cSql = "select PostCode from mTambon where ProvID='" & CmbAProv1.SelectedValue & "' " _
            & "and AumperID='" & cmbAum1.SelectedValue & "' and TambonID='" & cTambon1 & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TxPos1.Text = IIf(IsDBNull(dt1.Rows(0).Item("PostCode")), "", dt1.Rows(0).Item("PostCode"))
        End If
        dt1.Dispose()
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
        cmbAum2.DataSource = ds1.Tables(0)
        cmbAum2.ValueMember = cFieldID
        cmbAum2.DisplayMember = cFieldName
        cmbTum2.SelectedIndex = -1
        TxPos2.Text = ""
        ds1.Dispose()
    End Sub
    Private Sub cmbAum2_LostFocus(sender As Object, e As EventArgs) Handles cmbAum2.LostFocus

        GetTambon2()
    End Sub
    Private Sub GetTambon2()
        Dim cDBTable As String = "mTambon"
        Dim cFieldID As String = "TambonID"
        Dim cFieldName As String = "TambonName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable _
            & " where ProvID='" & CmbAProv2.SelectedValue & "' and AumperID='" & cmbAum2.SelectedValue & "'"
        ds1 = GetExecuteDataSet(cSql)
        cmbTum2.DataSource = ds1.Tables(0)
        cmbTum2.ValueMember = cFieldID
        cmbTum2.DisplayMember = cFieldName

        ds1.Dispose()
    End Sub
    Private Sub cmbTum2_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbTum2.SelectedValueChanged
        GetPostCode2()
    End Sub
    Private Sub GetPostCode2()
        Dim cTambon2 As String = ""
        If cmbTum2.SelectedIndex > 0 Then cTambon2 = cmbTum2.SelectedValue
        cSql = "select PostCode from mTambon where ProvID='" & CmbAProv2.SelectedValue & "' " _
            & "and AumperID='" & cmbAum2.SelectedValue & "' and TambonID='" & cTambon2 & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TxPos2.Text = IIf(IsDBNull(dt1.Rows(0).Item("PostCode")), "", dt1.Rows(0).Item("PostCode"))
        End If
        dt1.Dispose()
    End Sub
    Private Sub CmbAProv3_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbAProv3.SelectedValueChanged
        GetAumper3()
    End Sub
    Private Sub GetAumper3()
        Dim cDBTable As String = "mAumper"
        Dim cFieldID As String = "AumperID"
        Dim cFieldName As String = "AumperName"
        Dim cAum3 As String = ""
        If CmbAProv3.SelectedIndex > 0 Then cAum3 = CmbAProv3.SelectedValue
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
           & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where ProvID='" & cAum3 & "' "
        ds1 = GetExecuteDataSet(cSql)
        cmbAum3.DataSource = ds1.Tables(0)
        cmbAum3.ValueMember = cFieldID
        cmbAum3.DisplayMember = cFieldName
        cmbTum3.SelectedIndex = -1
        TxPos3.Text = ""
        ds1.Dispose()

    End Sub
    Private Sub cmbAum3_LostFocus(sender As Object, e As EventArgs) Handles cmbAum3.LostFocus
        GetTambon3()
    End Sub
    Private Sub GetTambon3()
        Dim cDBTable As String = "mTambon"
        Dim cFieldID As String = "TambonID"
        Dim cFieldName As String = "TambonName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable _
            & " where ProvID='" & CmbAProv3.SelectedValue & "' and AumperID='" & cmbAum3.SelectedValue & "'"
        ds1 = GetExecuteDataSet(cSql)
        cmbTum3.DataSource = ds1.Tables(0)
        cmbTum3.ValueMember = cFieldID
        cmbTum3.DisplayMember = cFieldName
        ds1.Dispose()

    End Sub

    'Private Sub cmbTum3_LostFocus(sender As Object, e As EventArgs) Handles cmbTum2.LostFocus
    Private Sub cmbTum3_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbTum3.SelectedValueChanged
        GetPostCode3()
    End Sub

    Private Sub GetPostCode3()
        Dim cTambon3 As String = ""
        If cmbTum3.SelectedIndex > 0 Then cTambon3 = cmbTum3.SelectedValue
        cSql = "select PostCode from mTambon where ProvID='" & CmbAProv3.SelectedValue & "' " _
                  & "and AumperID='" & cmbAum3.SelectedValue & "' and TambonID='" & cTambon3 & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TxPos3.Text = IIf(IsDBNull(dt1.Rows(0).Item("PostCode")), "", dt1.Rows(0).Item("PostCode"))
        End If
        dt1.Dispose()


    End Sub
    Private Sub CmbAProv4_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbAProv4.SelectedValueChanged

        GetAumper4()
    End Sub
    Private Sub GetAumper4()
        Dim cDBTable As String = "mAumper"
        Dim cFieldID As String = "AumperID"
        Dim cFieldName As String = "AumperName"
        Dim cAum4 As String = ""
        If CmbAProv4.SelectedIndex > 0 Then cAum4 = CmbAProv4.SelectedValue
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
           & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where ProvID='" & cAum4 & "' "
        ds1 = GetExecuteDataSet(cSql)
        cmbAum4.DataSource = ds1.Tables(0)
        cmbAum4.ValueMember = cFieldID
        cmbAum4.DisplayMember = cFieldName
        cmbTum4.SelectedIndex = -1
        TxPos4.Text = ""
        ds1.Dispose()

    End Sub

    Private Sub cmbAum4_LostFocus(sender As Object, e As EventArgs) Handles cmbAum4.LostFocus

        GetTambon4()
    End Sub

    Private Sub GetTambon4()
        Dim cDBTable As String = "mTambon"
        Dim cFieldID As String = "TambonID"
        Dim cFieldName As String = "TambonName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable _
            & " where ProvID='" & CmbAProv4.SelectedValue & "' and AumperID='" & cmbAum4.SelectedValue & "'"
        ds1 = GetExecuteDataSet(cSql)
        cmbTum4.DataSource = ds1.Tables(0)
        cmbTum4.ValueMember = cFieldID
        cmbTum4.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    'Private Sub cmbTum1_LostFocus(sender As Object, e As EventArgs) Handles cmbTum1.LostFocus
    Private Sub cmbTum4_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbTum4.SelectedValueChanged
        GetPostCode4()
    End Sub
    Private Sub GetPostCode4()
        Dim cTambon4 As String = ""
        If cmbTum4.SelectedIndex > 0 Then cTambon4 = cmbTum4.SelectedValue
        cSql = "select PostCode from mTambon where ProvID='" & CmbAProv4.SelectedValue & "' " _
                  & "and AumperID='" & cmbAum4.SelectedValue & "' and TambonID='" & cTambon4 & "'  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TxPos4.Text = IIf(IsDBNull(dt1.Rows(0).Item("PostCode")), "", dt1.Rows(0).Item("PostCode"))
        End If
        dt1.Dispose()

    End Sub

    Private Sub InitScreen()
        ' 1 head & gen
        txtShPicName.Text = ""
        txtPicName.Text = ""
        SSTab1.SelectedIndex = 0
        TxCustcode.Text = ""
        TxCCID.Text = ""
        TxCIF.Text = ""
        CmbTTitle.Text = ""
        TxTCustname.Text = ""
        TxTLastname.Text = ""
        txtCredit.Text = ""
        TxBran.Text = ""
        TxParent.Text = ""
        CmbAO.SelectedIndex = -1
        CmbLO.SelectedIndex = -1
        CmbTTitle.SelectedIndex = -1
        TxInvParty.Text = ""
        TxCustType.Text = ""
        TxBusType.Text = ""
        TxNation.Text = ""
        TxRace.Text = ""
        TxDocType.Text = ""
        TxRegist.Text = ""
        TxContact.Text = ""
        TxMobile.Text = ""
        TxEmail.Text = ""
        TxRemark.Text = ""
        rbCorp.Enabled = True
        rbFamG.Enabled = True
        ChkPerson.Enabled = True
        rbDep.Enabled = True
        rbLoan.Enabled = True
        rbInternal.Enabled = True
        rbDepLoan.Enabled = True
        OpGrpNo.Checked = True
        OpAct.Checked = True
        OpYes.Checked = True
        OpNonAct.Checked = False
        OptSize1.Checked = False
        OptSize2.Checked = False
        OptSize3.Checked = False
        rb1.Checked = False
        rb2.Checked = False
        rb3.Checked = False
        rb4.Checked = False
        rbCorp.Checked = False
        ChkPerson.Checked = False
        rbFamG.Checked = False
        ' 2 reg add
        TxALine1.Text = ""
        TxAddRoad1.Text = ""
        TxATelno1.Text = ""
        TxAMobno1.Text = ""
        cmbTum1.SelectedIndex = -1
        cmbAum1.SelectedIndex = -1
        CmbAProv1.SelectedIndex = -1
        TxPos1.Text = ""
        TxCnty1.Text = ""
        ChkMail.Checked = "false"
        txtLineID1.Text = ""
        TxFB1.Text = ""
        TxIg1.Text = ""
        TxEmail1.Text = ""
        TxtCCMail1.Text = ""
        ' 3 other add
        TxALine2.Text = ""
        cmbAum2.SelectedIndex = -1
        cmbTum2.SelectedIndex = -1
        CmbAProv2.SelectedIndex = -1
        TxCnty2.Text = ""
        TxPos2.Text = ""
        TxATelno2.Text = ""
        TxAMobno2.Text = ""
        ChkAddr2.Checked = "false"
        TxAddRoad2.Text = ""
        TxAddType2.Text = "ที่อยู่ที่ติดต่อได้"
        TxALine3.Text = ""
        cmbAum3.SelectedIndex = -1
        cmbTum3.SelectedIndex = -1
        CmbAProv3.SelectedIndex = -1
        TxCnty3.Text = ""
        TxPos3.Text = ""
        TxATelno3.Text = ""
        TxAMobno3.Text = ""
        ChkAddr3.Checked = "false"
        TxAddRoad3.Text = ""
        TxAddType3.Text = ""
        ' 5 account info
        CmbSeq.SelectedIndex = -1
        TxAccode.Text = ""
        TxAcname.Text = ""
        CmbActype.SelectedIndex = -1
        TxBankAc.Text = ""
        TxBranCode.Text = ""
        TxBranch.Text = ""
        TxRelation.Text = ""
        ' 6 all Label
        LbCustType.Text = ""
        LbBusType.Text = ""
        LbNation.Text = ""
        LbDocType.Text = ""
        LbBran.Text = ""
        LbParentName.Text = ""
        LbCnty1.Text = ""
        LbCnty2.Text = ""
        LbCnty3.Text = ""
        LbBankAc.Text = ""
        LbRelation.Text = ""
        LbOccu.Text = ""
        '7:      gridview()
        With MSHFlexGridDetail
            If .SelectedRows.Count > 0 Then
                For i As Integer = .Rows.Count - 1 To 0 Step -1
                    .Rows.RemoveAt(.Rows(i).Index)

                Next i
            End If
        End With
        rbStat1.Checked = False
        rbStat2.Checked = False
        rbStat3.Checked = False
        TxKYCRemark.Text = ""
        TxSpFname.Text = ""
        TxSpLname.Text = ""
        TxSpId.Text = ""
        CmbSpTitle.SelectedIndex = -1
        CmbCTitle1.SelectedIndex = -1
        CmbCTitle2.SelectedIndex = -1
        CmbCTitle3.SelectedIndex = -1
        CmbCTitle4.SelectedIndex = -1
        TxChildFn1.Text = ""
        TxChildFn2.Text = ""
        TxChildFn3.Text = ""
        TxChildFn4.Text = ""
        TxChildLn1.Text = ""
        TxChildLn2.Text = ""
        TxChildLn3.Text = ""
        TxChildLn4.Text = ""
        TxChildID1.Text = ""
        TxChildID2.Text = ""
        TxChildID3.Text = ""
        TxChildID4.Text = ""
        TxOccu.Text = ""
        TxPosition.Text = ""
        TxCom.Text = ""
        TxOffAddr.Text = ""
        CmbAProv4.SelectedIndex = -1
        cmbAum4.SelectedIndex = -1
        cmbTum4.SelectedIndex = -1
        TxPos4.Text = ""
        TxTel2.Text = ""
        TxMob2.Text = ""
        LbINVParty.Text = ""
        rbSing.Checked = False
        rbMarr.Checked = False
        rbDivor.Checked = False
        rbAMLO0.Checked = True
        rbAMLO1.Checked = False
        rbAMLO2.Checked = False
        rbAMLO3.Checked = False
        TxAMLOremark.Text = ""
        rbLegal1.Checked = True
        rbLegal2.Checked = False
        rbLegal3.Checked = False
        rbLegal4.Checked = False
        TxLegalRemark.Text = ""
        TxGoRemark.Text = ""
        cleardgv2()
        TxTotal.Text = ""
        txtBldg.Text = ""
        txtRoomNo.Text = ""
        txtFloor.Text = ""
        txtVillage.Text = ""
        txtVillageNo.Text = ""
        txtMoo.Text = ""
        txtSoi.Text = ""
        With dgvParty
            If .SelectedRows.Count > 0 Then
                For i As Integer = .Rows.Count - 1 To 0 Step -1
                    .Rows.RemoveAt(.Rows(i).Index)

                Next i
            End If
        End With
        ClsDTP(MaskEntry)
        ClsDTP(MaskRegist)
        ClsDTP(MaskRegDay)
        ClsDTP(MaskExpday)
        ClsDTP(MaskLastRe)
        ClsDTP(MaskNextRe)
        ClsDTP(MaskBirth1)
        ClsDTP(MaskBirth2)
        ClsDTP(MaskBirth3)
        ClsDTP(MaskBirth4)
        ClsDTP(MaskStartdate)
        ClsDTP(MaskBookdate)
        ClsDTP(MaskIssue)
    End Sub
    Public Function SaveDateDB(as_DMYDate As String) As String
        Dim as_date As String = ""
        If as_DMYDate <> "" And Not IsDBNull(as_DMYDate) And Trim(Replace(as_DMYDate, "/", "")) <> "" And as_DMYDate <> "  /  /" Then
            as_date = Mid(as_DMYDate, 7, 4) & "-" & Mid(as_DMYDate, 4, 2) & "-" & Mid(as_DMYDate, 1, 2)
        End If
        Return as_date
    End Function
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
    Private Function GetBranchName(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mBranch where BranchID ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("BranchName")
        End If
        dtName.Dispose()
        Return cName
    End Function
    Private Sub cleardgv2()
        TxTotal.Text = ""
        MaskBookdate.Text = ""
        MaskIssue.Text = ""
        TxRegCap.Text = ""
        txtPay.Text = ""
        rbPayFull.Checked = False
        rbPaySome.Checked = False
        TxCustParty.Text = ""
        TxIdCard.Text = ""
        CmdPartyTitle.Text = ""
        TxCustPname.Text = ""
        TxCustPLname.Text = ""
        TxSharedper.Text = ""
        ChkAuth.Checked = False
        ChkTrue.Checked = False
        ChkExecu.Checked = False
        ChkShare.Checked = False
    End Sub
    Private Function GetRelaName(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mRelation where RelCode ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("RelDesc")
        End If
        dtName.Dispose()
        Return cName
    End Function
    Private Sub ShowDataAccount()

        Dim bankname As String = ""
        Dim branchcode As String = ""
        Dim branchname As String = ""
        Dim relationname As String = ""
        Dim actypename As String = ""
        Dim bankname2 As String = ""
        Dim branchcode2 As String = ""
        Dim branchname2 As String = ""
        Dim relationname2 As String = ""
        Dim actypename2 As String = ""
        Dim bankname3 As String = ""
        Dim branchcode3 As String = ""
        Dim branchname3 As String = ""
        Dim relationname3 As String = ""
        Dim actypename3 As String = ""
        ''acifshow
        MSHFlexGridDetail.Rows.Clear()
        With MSHFlexGridDetail
            cSql = "select * from mCustomer where Cust_Code ='" & TxCustcode.Text & "' "
            dt1 = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dt1.Rows.Count - 1
                If IsDBNull(dt1.Rows(i).Item("Cust_AcBank1")) Then
                    bankname = ""
                Else
                    bankname = GetBankName(dt1.Rows(i).Item("Cust_AcBank1"))
                End If
                'branchname = GetBranchName(dt1.Rows(i).Item("Cust_AcBran1"))
                If IsDBNull(dt1.Rows(i).Item("Cust_AcRelation1")) Then
                    relationname = ""
                Else
                    relationname = GetRelaName(dt1.Rows(i).Item("Cust_AcRelation1"))
                End If
                If IsDBNull(dt1.Rows(0).Item("Cust_AcType1")) Then
                    actypename = ""
                ElseIf dt1.Rows(i).Item("Cust_AcType1") = "01" Then
                    actypename = "01 : Current Account"
                ElseIf dt1.Rows(i).Item("Cust_AcType1") = "02" Then
                    actypename = "02 : Saving Account"
                ElseIf dt1.Rows(i).Item("Cust_AcType1") = "03" Then
                    actypename = "03 : Fixed Deposit"
                End If

                If IsDBNull(dt1.Rows(i).Item("Cust_AcBank2")) Then
                    bankname2 = ""
                Else
                    bankname2 = GetBankName(dt1.Rows(i).Item("Cust_AcBank2"))
                End If
                'branchname2 = GetBranchName(dt1.Rows(i).Item("Cust_AcBran2"))
                If IsDBNull(dt1.Rows(i).Item("Cust_AcRelation2")) Then
                    relationname2 = ""
                Else
                    relationname2 = GetRelaName(dt1.Rows(i).Item("Cust_AcRelation2"))
                End If
                If IsDBNull(dt1.Rows(0).Item("Cust_AcType2")) Then
                    actypename2 = ""
                ElseIf dt1.Rows(i).Item("Cust_AcType2") = "01" Then
                    actypename2 = "01 : Current Account"
                ElseIf dt1.Rows(i).Item("Cust_AcType2") = "02" Then
                    actypename2 = "02 : Saving Account"
                ElseIf dt1.Rows(i).Item("Cust_AcType2") = "03" Then
                    actypename2 = "03 : Fixed Deposit"
                End If

                If IsDBNull(dt1.Rows(i).Item("Cust_AcBranCode1")) Then
                    branchcode = ""
                Else
                    branchcode = (dt1.Rows(i).Item("Cust_AcBranCode1"))
                End If

                If IsDBNull(dt1.Rows(i).Item("Cust_AcBranCode2")) Then
                    branchcode2 = ""
                Else
                    branchcode2 = (dt1.Rows(i).Item("Cust_AcBranCode2"))
                End If

                If IsDBNull(dt1.Rows(i).Item("Cust_AcBranCode2")) Then
                    branchcode3 = ""
                Else
                    branchcode3 = (dt1.Rows(i).Item("Cust_AcBranCode2"))
                End If

                If IsDBNull(dt1.Rows(i).Item("Cust_AcBank3")) Then
                    bankname3 = ""
                Else
                    bankname3 = GetBankName(dt1.Rows(i).Item("Cust_AcBank3"))
                End If
                'branchname3 = GetBranchName(dt1.Rows(i).Item("Cust_AcBran3"))
                If IsDBNull(dt1.Rows(i).Item("Cust_AcRelation3")) Then
                    relationname3 = ""
                Else
                    relationname3 = GetRelaName(dt1.Rows(i).Item("Cust_AcRelation3"))
                End If
                If IsDBNull(dt1.Rows(0).Item("Cust_AcType3")) Then
                    actypename3 = ""
                ElseIf dt1.Rows(i).Item("Cust_AcType3") = "01" Then
                    actypename3 = "01 : Current Account"
                ElseIf dt1.Rows(i).Item("Cust_AcType3") = "02" Then
                    actypename3 = "02 : Saving Account"
                ElseIf dt1.Rows(i).Item("Cust_AcType3") = "03" Then
                    actypename3 = "03 : Fixed Deposit"
                End If

                If Not IsDBNull(dt1.Rows(i).Item("Cust_AcNo1")) Then
                    If dt1.Rows(i).Item("Cust_AcNo1") <> "" Then
                        .Rows.Add((i + 1), dt1.Rows(i).Item("Cust_AcNo1"), dt1.Rows(i).Item("Cust_AcName1"), dt1.Rows(i).Item("Cust_AcType1"), dt1.Rows(i).Item("Cust_AcFlag1"),
                         dt1.Rows(i).Item("Cust_AcBank1"), dt1.Rows(i).Item("Cust_AcRelation1"), actypename, bankname, branchcode, dt1.Rows(i).Item("Cust_AcBran1"), relationname)
                    End If
                End If
                If Not IsDBNull(dt1.Rows(i).Item("Cust_AcNo2")) Then
                    If dt1.Rows(i).Item("Cust_AcNo2") <> "" Then
                        .Rows.Add((i + 2), dt1.Rows(i).Item("Cust_AcNo2"), dt1.Rows(i).Item("Cust_AcName2"), dt1.Rows(i).Item("Cust_AcType2"), dt1.Rows(i).Item("Cust_AcFlag2"),
                        dt1.Rows(i).Item("Cust_AcBank2"), dt1.Rows(i).Item("Cust_AcRelation2"), actypename2, bankname2, branchcode2, dt1.Rows(i).Item("Cust_AcBran2"), relationname2)
                    End If
                End If
                If Not IsDBNull(dt1.Rows(i).Item("Cust_AcNo3")) Then
                    If dt1.Rows(i).Item("Cust_AcNo3") <> "" Then
                        .Rows.Add((i + 3), dt1.Rows(i).Item("Cust_AcNo3"), dt1.Rows(i).Item("Cust_AcName3"), dt1.Rows(i).Item("Cust_AcType3"), dt1.Rows(i).Item("Cust_AcFlag3"),
                         dt1.Rows(i).Item("Cust_AcBank3"), dt1.Rows(i).Item("Cust_AcRelation3"), actypename3, bankname3, branchcode3, dt1.Rows(i).Item("Cust_AcBran3"), relationname3)
                    End If
                End If
            Next
        End With

    End Sub
    Private Function GetTitleName(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mTitle where Title_Code ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("Title_Name")
        End If
        dtName.Dispose()
        Return cName
    End Function
    Private Sub ShowDataParty()
        Dim dtSp As New DataTable
        Dim dtg As New DataTable
        Dim pTitlename As String = ""
        dgvParty.Rows.Clear()
        With dgvParty
            cSql = "Select * from  mCustomer b inner join mTitle c on b.Cust_Title =c.Title_Code inner join mCustparty a on a.Cust_Code = b.Cust_Code where b.Cust_Code ='" & TxCustcode.Text & "' order by Cust_Party_AuthSeq ASC "
            dtg = GetExecuteDataTable1(cSql)
            'cSql = "Select * from mCustParty  where Cust_Code ='" & TxCustcode.Text & "' "
            'dtSp = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtg.Rows.Count - 1
                If Not IsDBNull(dtg.Rows(i).Item("Cust_Party_Title")) Then
                    pTitlename = GetTitleName(dtg.Rows(i).Item("Cust_Party_Title"))
                Else
                    pTitlename = ""
                End If
                'cSql = "Select * from  mCustomer b inner join mTitle c on b.Cust_Title =c.Title_Code inner join mCustparty a on a.Cust_Code = b.Cust_Code where a.Cust_party ='" & dtSp.Rows(i).Item("Cust_Party") & "' "
                'dtg = GetExecuteDataTable1(cSql)

                If dtg.Rows.Count > 0 Then
                    .Rows.Add(dtg.Rows(i).Item("Cust_Party"), dtg.Rows(i).Item("Cust_Party_IDCard"), pTitlename, dtg.Rows(i).Item("Cust_Party_Fname"),
                             dtg.Rows(i).Item("Cust_Party_Lname"), dtg.Rows(i).Item("Cust_Party_Auth"), dtg.Rows(i).Item("Cust_Party_True"), dtg.Rows(i).Item("Cust_Party_Exec"),
                             dtg.Rows(i).Item("Cust_Party_Share"), dtg.Rows(i).Item("Cust_Party_SharePer"), dtg.Rows(i).Item("Cust_Party_Title"), dtg.Rows(i).Item("Cust_Party_AuthSeq"))
                End If
                dtg.Dispose()
            Next
            'dtSp.Dispose()
        End With

    End Sub
    Private Sub LockPartyData()
        If ChkPerson.Checked = True Or rbFamG.Checked = True Then
            TxTotal.Enabled = False

            MaskBookdate.Enabled = False
            MaskIssue.Enabled = False
            TxRegCap.Enabled = False
            Panel11.Enabled = False
            TxIdCard.Enabled = False
            TxCustParty.Enabled = False
            CmdFndCust.Enabled = False
            CmdPartyTitle.Enabled = False
            TxCustPname.Enabled = False
            TxCustPLname.Enabled = False
            TxSharedper.Enabled = False
            ChkAuth.Enabled = False
            ChkExecu.Enabled = False
            ChkShare.Enabled = False
            ChkTrue.Enabled = False
            CmdInsertGrid2.Enabled = False
            cmdDelAcc2.Enabled = False
            dgvParty.Enabled = False
            CmdEvent.Enabled = False
        End If
    End Sub
    Private Sub GetTitle()
        Dim cDBTable As String = "mTitle"
        Dim cFieldID As String = "Title_Code"
        Dim cFieldName As String = "Title_Name"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where Title_flag ='T' "
        ds1 = GetExecuteDataSet(cSql)
        CmbTTitle.DataSource = ds1.Tables(0)
        CmbTTitle.ValueMember = cFieldID
        CmbTTitle.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub GetTitle2()
        Dim cDBTable As String = "mTitle"
        Dim cFieldID As String = "Title_Code"
        Dim cFieldName As String = "Title_Name"
        cSql = "Select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where Title_flag ='T' "
        ds1 = GetExecuteDataSet(cSql)
        CmbSpTitle.DataSource = ds1.Tables(0)
        CmbSpTitle.ValueMember = cFieldID
        CmbSpTitle.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub GetTitle3()
        Dim cDBTable As String = "mTitle"
        Dim cFieldID As String = "Title_Code"
        Dim cFieldName As String = "Title_Name"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where Title_flag ='T' "
        ds1 = GetExecuteDataSet(cSql)
        CmbCTitle1.DataSource = ds1.Tables(0)
        CmbCTitle1.ValueMember = cFieldID
        CmbCTitle1.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub GetTitle4()
        Dim cDBTable As String = "mTitle"
        Dim cFieldID As String = "Title_Code"
        Dim cFieldName As String = "Title_Name"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where Title_flag ='T' "
        ds1 = GetExecuteDataSet(cSql)
        CmbCTitle2.DataSource = ds1.Tables(0)
        CmbCTitle2.ValueMember = cFieldID
        CmbCTitle2.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub
    Private Sub GetTitle5()
        Dim cDBTable As String = "mTitle"
        Dim cFieldID As String = "Title_Code"
        Dim cFieldName As String = "Title_Name"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where Title_flag ='T' "
        ds1 = GetExecuteDataSet(cSql)
        CmbCTitle3.DataSource = ds1.Tables(0)
        CmbCTitle3.ValueMember = cFieldID
        CmbCTitle3.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub
    Private Sub GetTitle6()
        Dim cDBTable As String = "mTitle"
        Dim cFieldID As String = "Title_Code"
        Dim cFieldName As String = "Title_Name"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where Title_flag ='T' "
        ds1 = GetExecuteDataSet(cSql)
        CmbCTitle4.DataSource = ds1.Tables(0)
        CmbCTitle4.ValueMember = cFieldID
        CmbCTitle4.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub
    Private Sub GetTitle7()
        Dim cDBTable As String = "mTitle"
        Dim cFieldID As String = "Title_Code"
        Dim cFieldName As String = "Title_Name"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where Title_flag ='T' "
        ds1 = GetExecuteDataSet(cSql)
        CmdPartyTitle.DataSource = ds1.Tables(0)
        CmdPartyTitle.ValueMember = cFieldID
        CmdPartyTitle.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub GetEngTitle()
        Dim cDBTable As String = "mTitle"
        Dim cFieldID As String = "Title_Code"
        Dim cFieldName As String = "Title_Name"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where Title_flag ='E' "
        ds1 = GetExecuteDataSet(cSql)
        CmbEnTitle.DataSource = ds1.Tables(0)
        CmbEnTitle.ValueMember = cFieldID
        CmbEnTitle.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub


    Private Sub CmdExit_Click(sender As Object, e As EventArgs) Handles CmdExit.Click
        Me.Cursor = Cursors.WaitCursor
        'Dim frm As New frmmCustList
        'frm.MdiParent = frmMain
        'frm.Show()
        If FindId <> "N" Then
            Dim frm As New frmmCustList
            'frm.MdiParent = FrmMainMenu
            'frm.Show()
            OpenChildForms(frm)
        End If
        Me.Cursor = Cursors.Default
        Close()
    End Sub


    Private Sub CmdNew_Click(sender As Object, e As EventArgs) Handles CmdNew.Click
        InitScreen()
    End Sub
    Private Function CheckCardService() As String
        Dim ResultDesc As String = ""
        'Try
        '    Dim Service As New CheckCardService.CheckCardBankService
        '    Dim Result As New CheckCardService.CardStatusOut
        '    Dim NTHDate As String = ""
        '    NTHDate = MaskRegist.Value
        '    If MaskEntry.Checked = True Then
        '        NTHDate = MaskRegist.Value.ToString("yyyy/MM/dd", engDateFormat)
        '    End If
        '    NTHDate = Replace(NTHDate, "/", "")
        '    NTHDate = Mid(NTHDate, 1, 4) + 543 & Mid(NTHDate, 5, 2) & Mid(NTHDate, 7, 2)

        '    Result = Service.CheckCardByLaser(TxRegist.Text, TxTCustname.Text, TxTLastname.Text, NTHDate, MaskLaserNo.Text)
        '    If Result.Code <> "0" Then
        '        ResultDesc = Result.Desc
        '    End If
        'Catch ex As Exception
        '    ResultDesc = "Error for Connect to Webservice"
        'End Try

        Return ResultDesc.Trim
    End Function

    Private Sub CmdSave_Click(sender As Object, e As EventArgs) Handles CmdSave.Click
        ' Validate()
        Dim chkCardService As String = ""

        If rbCorp.Checked = False And ChkPerson.Checked = False And rbFamG.Checked = False Then
            MsgBox("Please Select the Customer Type", MsgBoxStyle.Information)
            gbType.Focus()
            Exit Sub
        End If
        If OpAct.Checked = False And OpNonAct.Checked = False Then
            MsgBox("Please Select the Customer Status", MsgBoxStyle.Information)
            Exit Sub
        End If

        If rbCorp.Checked = True Then
            TxTLastname.Text = ""
        End If

        If rbDep.Checked = False And rbLoan.Checked = False And rbDepLoan.Checked = False And rbInternal.Checked = False Then
            MsgBox("Please Select the Product Type", MsgBoxStyle.Information)
            gbProduct.Focus()
            Exit Sub
        End If

        If Trim(CmbTTitle.Text) = "" Then
            MsgBox("Please Insert the Title Name", MsgBoxStyle.Information)
            CmbTTitle.Focus()
            Exit Sub
        End If

        If Trim(TxTCustname.Text) = "" Then
            MsgBox("Please Insert the Name", MsgBoxStyle.Information)
            TxTCustname.Focus()
            Exit Sub
        End If


        If ChkPerson.Checked = True And Trim(TxTLastname.Text) = "" Then
            MsgBox("Please Insert the LastName", MsgBoxStyle.Information)
            TxTLastname.Focus()
            Exit Sub
        End If

        If rbFamG.Checked = True And Trim(TxTLastname.Text) = "" Then
            MsgBox("Please Insert the LastName", MsgBoxStyle.Information)
            TxTLastname.Focus()
            Exit Sub
        End If

        If Trim(TxBran.Text) = "" Then
            MsgBox("Please Select the Branch", MsgBoxStyle.Information)
            TxBran.Focus()
            Exit Sub
        End If

        If OpGrpYes.Checked = True Then
            If Trim(TxParent.Text) = "" Then
                MsgBox("Please Insert the Parent Group ID", MsgBoxStyle.Information)
                TxParent.Focus()
                Exit Sub
            End If
        End If

        'If (OptSize1.Checked = False And OptSize2.Checked = False And OptSize3.Checked = False) And ChkPerson.Checked = False Then
        '    MsgBox("Please Select the Customer Size", MsgBoxStyle.Information)
        '    Frame15.Focus()
        '    Exit Sub
        'End If

        If rb1.Checked = False And rb2.Checked = False And rb3.Checked = False And rb4.Checked = False Then
            MsgBox("Please Select the AMLO Code", MsgBoxStyle.Information)
            GroupBox1.Focus()
            Exit Sub
        End If


        If Trim(TxInvParty.Text) = "" Then
            SSTab1.SelectedIndex = 0
            MsgBox("Please Select the Involve Party Type", MsgBoxStyle.Information)
            TxInvParty.Focus()
            Exit Sub
        End If


        If Trim(TxBusType.Text) = "" And ChkPerson.Checked = False Then
            SSTab1.SelectedIndex = 0
            MsgBox("Please Select the Business Type", MsgBoxStyle.Information)
            TxBusType.Focus()
            Exit Sub
        End If

        If Trim(TxNation.Text) = "" Then
            SSTab1.SelectedIndex = 0
            MsgBox("Please Select the Nationality", MsgBoxStyle.Information)
            TxNation.Focus()
            Exit Sub
        End If

        If Trim(TxRace.Text) = "" Then
            SSTab1.SelectedIndex = 0
            MsgBox("Please Select the Race", MsgBoxStyle.Information)
            TxRace.Focus()
            Exit Sub
        End If

        If Trim(TxDocType.Text) = "" Then
            SSTab1.SelectedIndex = 0
            MsgBox("Please Select the Document Type", MsgBoxStyle.Information)
            TxDocType.Focus()
            Exit Sub
        End If

        If ChkPerson.Checked = True Then
            If rbCardID.Checked = True Then
                If TxRegist.Text <> "" Then
                    If modStanding.IDCardCheckDigit(TxRegist.Text) = False Then
                        MsgBox("Error for ID Card / Register", MsgBoxStyle.Information)
                        TxRegist.Text = ""
                        TxRegist.Focus()
                    End If
                End If
            End If
        End If

        If rbFamG.Checked = True Then
            If rbCardID.Checked = True Then
                If TxRegist.Text <> "" Then
                    If modStanding.IDCardCheckDigit(TxRegist.Text) = False Then
                        MsgBox("Error for ID Card / Register", MsgBoxStyle.Information)
                        TxRegist.Text = ""
                        TxRegist.Focus()
                    End If
                End If
            End If
        End If

        If Trim(TxCustType.Text) = "" Then
            SSTab1.SelectedIndex = 0
            MsgBox("Please Select the Customer Type", MsgBoxStyle.Information)
            TxCustType.Focus()
            Exit Sub
        End If

        If Trim(TxRegist.Text) = "" Then
            SSTab1.SelectedIndex = 0
            MsgBox("Please Insert the ID Card , Register or Other ID", MsgBoxStyle.Information)
            TxRegist.Focus()
            Exit Sub
        End If

        'If ChkPerson.Checked = True Then
        '    If MaskLaserNo.MaskFull = False And TxCustcode.Text = "" And picIDCard.Image Is Nothing Then
        '        MsgBox("the Laser Number is Blank", MsgBoxStyle.Information)
        '        'MaskLaserNo.Focus()
        '        'Exit Sub
        '    End If
        'End If

        If ChkPerson.Checked = True Then
            If TxCustcode.Text = "" And picIDCard.Image Is Nothing Then
                If Trim(MaskRegist.Checked) = False Then
                    MsgBox("Please Select Birth Date", MsgBoxStyle.Information)
                    MaskRegist.Focus()
                    Exit Sub
                End If
            End If
        End If

        'If ChkPerson.Checked = True Then
        '    If TxCustcode.Text = "" And picIDCard.Image Is Nothing Then
        '        chkCardService = CheckCardService()
        '        If chkCardService <> "" Then
        '            'If MsgBox(chkCardService & " , Do you want continued to save ? ", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = vbNo Then
        '            '    TxTCustname.Focus()
        '            '    Exit Sub
        '            'End If
        '            MsgBox(chkCardService, MsgBoxStyle.Information)
        '        End If
        '    End If
        'End If

        'If rbFamG.Checked = True Then
        '    If MaskLaserNo.MaskFull = False And TxCustcode.Text = "" And picIDCard.Image Is Nothing Then
        '        MsgBox("the Laser Number is Blank", MsgBoxStyle.Information)
        '        'MaskLaserNo.Focus()
        '        'Exit Sub
        '    End If
        'End If

        If rbFamG.Checked = True Then
            If TxCustcode.Text = "" And picIDCard.Image Is Nothing Then
                If Trim(MaskRegist.Checked) = False Then
                    MsgBox("Please Select Birth Date", MsgBoxStyle.Information)
                    MaskRegist.Focus()
                    Exit Sub
                End If
            End If
        End If



        If Trim(TxIssue.Text) = "" Then
            SSTab1.SelectedIndex = 0
            MsgBox("Please Insert the Issue at", MsgBoxStyle.Information)
            TxIssue.Focus()
            Exit Sub
        End If

        If Trim(txtBldg.Text) = "" And Trim(txtVillageNo.Text) = "" Then
            SSTab1.SelectedIndex = 1
            MsgBox("Please Insert the Building or VillageNo.", MsgBoxStyle.Information)
            txtBldg.Focus()
            Exit Sub
        End If

        'If Trim(txtBldg.Text) <> "" Then
        '    SSTab1.SelectedIndex = 1
        '    If Trim(txtRoomNo.Text) = "" Then
        '        MsgBox("Please Insert the RoomNo.", MsgBoxStyle.Information)
        '        txtRoomNo.Focus()
        '        Exit Sub
        '    End If
        '    If Trim(txtFloor.Text) = "" Then
        '        MsgBox("Please Insert the Floor", MsgBoxStyle.Information)
        '        txtFloor.Focus()
        '        Exit Sub
        '    End If
        'End If
        If Trim(txtVillage.Text) <> "" Then
            SSTab1.SelectedIndex = 1
            If Trim(txtVillageNo.Text) = "" Then
                MsgBox("Please Insert the VillageNo.", MsgBoxStyle.Information)
                txtVillageNo.Focus()
                Exit Sub
            End If
        End If
        'If Trim(TxALine1.Text) = "" Then
        '    SSTab1.SelectedIndex = 1
        '    MsgBox("Please Insert the Address", MsgBoxStyle.Information)
        '    TxALine1.Focus()
        '    Exit Sub
        'End If

        If Trim(CmbAProv1.Text) = "" Then
            SSTab1.SelectedIndex = 1
            MsgBox("Please select Province", MsgBoxStyle.Information)
            CmbAProv1.Focus()
            Exit Sub
        End If

        If Trim(cmbAum1.Text) = "" Then
            SSTab1.SelectedIndex = 1
            MsgBox("Please select Amphur", MsgBoxStyle.Information)
            cmbAum1.Focus()
            Exit Sub
        End If

        If Trim(cmbTum1.Text) = "" Then
            SSTab1.SelectedIndex = 1
            MsgBox("Please select Tumbol", MsgBoxStyle.Information)
            cmbTum1.Focus()
            Exit Sub
        End If

        If Trim(TxPos1.Text) = "" Then
            SSTab1.SelectedIndex = 1
            MsgBox("Please Insert the Postcode", MsgBoxStyle.Information)
            TxPos1.Focus()
            Exit Sub
        End If

        If Trim(TxCnty1.Text) = "" Then
            SSTab1.SelectedIndex = 1
            MsgBox("Please Select the Contry", MsgBoxStyle.Information)
            TxCnty1.Focus()
            Exit Sub
        End If

        If Trim(TxAMobno1.Text) = "" Then
            SSTab1.SelectedIndex = 1
            MsgBox("Please Insert the Mobile Number", MsgBoxStyle.Information)
            TxAMobno1.Focus()
            Exit Sub
        End If

        'With MSHFlexGridDetail
        '    If .Rows.Count < 1 Then
        '        SSTab1.SelectedIndex = 4
        '        CmbSeq.Focus()
        '        MsgBox("Please insert Account info!", MsgBoxStyle.Information)
        '        Exit Sub
        '    End If
        'End With


        'If rbMarr.Checked = True Then
        '    If Trim(CmbSpTitle.Text) = "" Then
        '        SSTab1.SelectedIndex = 3
        '        MsgBox("Please Select the Spouse Title Name", MsgBoxStyle.Information)
        '        CmbSpTitle.Focus()
        '        Exit Sub
        '    End If
        'End If

        'If Trim(TxCom.Text) = "" And rbCorp.Checked = False Then
        '    SSTab1.SelectedIndex = 3
        '    MsgBox("Please Insert the Company", MsgBoxStyle.Information)
        '    TxCom.Focus()
        '    Exit Sub
        'End If


        If MaskLastRe.Checked = True Or MaskNextRe.Checked = True Then
            SSTab1.SelectedIndex = 0
            If MaskLastRe.Checked = False Then
                MsgBox("Please Insert the Last Review", MsgBoxStyle.Information)
                MaskLastRe.Focus()
                Exit Sub
            End If
            If MaskNextRe.Checked = False Then
                MsgBox("Please Insert the Next Review", MsgBoxStyle.Information)
                MaskNextRe.Focus()
                Exit Sub
            End If
            If rbStat1.Checked = False And rbStat2.Checked = False And rbStat3.Checked = False Then
                MsgBox("Please Select the Status", MsgBoxStyle.Information)
                Exit Sub
            End If
        End If

        If rbCorp.Checked = True Then

            If Val(TxRegCap.Text) = 0 Then
                SSTab1.SelectedIndex = 6
                MsgBox("Please Insert the Register Capital", MsgBoxStyle.Information)
                TxRegCap.Focus()
                Exit Sub
            End If
            If rbPayFull.Checked = False And rbPaySome.Checked = False Then
                SSTab1.SelectedIndex = 6
                MsgBox("Please Select the Pay Type", MsgBoxStyle.Information)
                rbPayFull.Focus()
                Exit Sub
            End If
            If Val(txtPay.Text) = 0 And rbPaySome.Checked = True Then
                SSTab1.SelectedIndex = 6
                MsgBox("Please Insert the Pay Amount", MsgBoxStyle.Information)
                txtPay.Focus()
                Exit Sub
            End If
        End If
        If MaskRegDay.Checked = True And MaskExpday.Checked = True Then
            If MaskRegDay.Value >= MaskExpday.Value Then
                MsgBox("Expiry Date Must More Than Register Date", MsgBoxStyle.Information)
                MaskRegDay.Focus()
                Exit Sub
            End If
        End If

        If rbLoan.Checked = False And rbInternal.Checked = False Then
            If ChkPerson.Checked = True Then
                If MaskLaserNo.MaskFull = False And TxCustcode.Text = "" And picIDCard.Image Is Nothing Then
                    MsgBox("the Laser Number is Blank", MsgBoxStyle.Critical)
                    'MaskLaserNo.Focus()
                    'Exit Sub
                End If
            End If

            If ChkPerson.Checked = True Then
                If TxCustcode.Text = "" And picIDCard.Image Is Nothing Then
                    chkCardService = CheckCardService()
                    If chkCardService <> "" Then
                        'If MsgBox(chkCardService & " , Do you want continued to save ? ", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = vbNo Then
                        '    TxTCustname.Focus()
                        '    Exit Sub
                        'End If
                        MsgBox(chkCardService, MsgBoxStyle.Critical)
                    End If
                End If
            End If

            If rbFamG.Checked = True Then
                If MaskLaserNo.MaskFull = False And TxCustcode.Text = "" And picIDCard.Image Is Nothing Then
                    MsgBox("the Laser Number is Blank ", MsgBoxStyle.Critical)
                    'MaskLaserNo.Focus()
                    'Exit Sub
                End If
            End If

            If rbFamG.Checked = True Then
                If TxCustcode.Text = "" And picIDCard.Image Is Nothing Then
                    chkCardService = CheckCardService()
                    If chkCardService <> "" Then
                        'If MsgBox(chkCardService & " , Do you want continued to save ? ", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = vbNo Then
                        '    TxTCustname.Focus()
                        '    Exit Sub
                        'End If
                        MsgBox(chkCardService, MsgBoxStyle.Critical)
                    End If
                End If
            End If
        End If

        If MsgBox("Confirm to Save", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub


        Dim cOp As String = ""
        Dim cRecstatus As String = "P"
        Dim cTyp As String = ""
        Dim pType As String = ""
        Dim cGroup As String = ""
        Dim cSize As String = ""
        Dim cAmlo As String = ""
        Dim cAmloType As String = ""
        Dim cOnline As String = ""
        Dim cOwner As String = ""
        Dim cLegalType As String = ""
        Dim time1 As String = ""
        Dim time2 As String = ""
        Dim time3 As String = ""
        Dim time4 As String = ""
        Dim time5 As String = ""
        Dim time6 As String = ""
        Dim time7 As String = ""
        Dim time8 As String = ""
        Dim time9 As String = ""
        Dim time10 As String = ""
        Dim time11 As String = ""
        Dim time12 As String = ""
        Dim time13 As String = ""
        Dim cStats As String = ""
        Dim kycSeq As Integer = 0
        kycSeq = kycSeq + 1
        Dim idType As String = ""

        If rbCardID.Checked = True Then
            idType = "I"
        Else
            idType = "P"
        End If


        If rbLegal1.Checked = True Then
            cLegalType = "1"
        ElseIf rbLegal2.Checked = True Then
            cLegalType = "2"
        ElseIf rbLegal3.Checked = True Then
            cLegalType = "3"
        ElseIf rbLegal4.Checked = True Then
            cLegalType = "4"
        Else
            cLegalType = "1"
        End If

        If rbAMLO0.Checked = True Then
            cAmloType = "0"
        ElseIf rbAMLO1.Checked = True Then
            cAmloType = "1"
        ElseIf rbAMLO2.Checked = True Then
            cAmloType = "2"
        ElseIf rbAMLO3.Checked = True Then
            cAmloType = "3"
        Else
            cAmloType = "0"
        End If

        Dim cSpousestats As String = ""

        If rbSing.Checked = True Then
            cSpousestats = "S"
        ElseIf rbMarr.Checked = True Then
            cSpousestats = "M"
        ElseIf rbDivor.Checked = True Then
            cSpousestats = "D"
        End If

        If rbStat1.Checked = True Then
            cStats = "1"
        ElseIf rbStat2.Checked = True Then
            cStats = "2"
        ElseIf rbStat3.Checked = True Then
            cStats = "3"
        End If

        If OpAct.Checked = True Then
            cOp = "A"
        Else
            cOp = "I"
        End If

        If rbCorp.Checked = True Then
            cTyp = "C"
        ElseIf ChkPerson.Checked = True Then
            cTyp = "P"
        ElseIf rbFamG.Checked = True Then
            cTyp = "F"
        End If

        If rbDep.Checked = True Then
            pType = "D"
        ElseIf rbLoan.Checked = True Then
            pType = "L"
        ElseIf rbDepLoan.Checked = True Then
            pType = "B"
        ElseIf rbInternal.Checked = True Then
            pType = "X"
        End If

        If OpGrpYes.Checked = True Then
            cGroup = "Y"
        Else
            cGroup = "N"
        End If

        If OptSize1.Checked = True Then
            cSize = "S"
        ElseIf OptSize2.Checked = True Then
            cSize = "M"
        ElseIf OptSize3.Checked = True Then
            cSize = "L"
        End If

        If rb1.Checked = True Then
            cAmlo = "N"
        ElseIf rb2.Checked = True Then
            cAmlo = "W"
        ElseIf rb3.Checked = True Then
            cAmlo = "F"
        ElseIf rb4.Checked = True Then
            cAmlo = "R"
        End If

        If ChkMail.Checked = True Then
            cOnline = "Y"
        Else
            cOnline = "N"
        End If

        If OpYes.Checked = True Then
            cOwner = "Y"
        Else
            cOwner = "N"
        End If

        If MaskEntry.Checked = True Then
            time1 = MaskEntry.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskRegist.Checked = True Then
            time2 = MaskRegist.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskRegDay.Checked = True Then
            time3 = MaskRegDay.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskExpday.Checked = True Then
            time4 = MaskExpday.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskLastRe.Checked = True Then
            time5 = MaskLastRe.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskNextRe.Checked = True Then
            time6 = MaskNextRe.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskBirth1.Checked = True Then
            time7 = MaskBirth1.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskBirth2.Checked = True Then
            time8 = MaskBirth2.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskBirth3.Checked = True Then
            time9 = MaskBirth3.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskBirth4.Checked = True Then
            time10 = MaskBirth4.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskStartdate.Checked = True Then
            time11 = MaskStartdate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskBookdate.Checked = True Then
            time12 = MaskBookdate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskIssue.Checked = True Then
            time13 = MaskIssue.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim paramDetail(6) As SqlParameter
        paramDetail(0) = New SqlParameter
        paramDetail(1) = New SqlParameter
        paramDetail(2) = New SqlParameter
        paramDetail(3) = New SqlParameter
        paramDetail(4) = New SqlParameter
        paramDetail(5) = New SqlParameter
        paramDetail(6) = New SqlParameter
        Dim AcNo1 As String = ""
        Dim AcName1 As String = ""
        Dim AcType1 As String = ""
        Dim AcFlag1 As String = ""
        Dim AcBank1 As String = ""
        Dim AcBran1 As String = ""
        Dim AcBranCode1 As String = ""
        Dim AcRelation1 As String = ""
        Dim AcNo2 As String = ""
        Dim AcName2 As String = ""
        Dim AcType2 As String = ""
        Dim AcFlag2 As String = ""
        Dim AcBank2 As String = ""
        Dim AcBran2 As String = ""
        Dim AcBranCode2 As String = ""
        Dim AcRelation2 As String = ""
        Dim AcNo3 As String = ""
        Dim AcName3 As String = ""
        Dim AcType3 As String = ""
        Dim AcFlag3 As String = ""
        Dim AcBank3 As String = ""
        Dim AcBran3 As String = ""
        Dim AcBranCode3 As String = ""
        Dim AcRelation3 As String = ""
        paramDetail(4).ParameterName = "@AcName1"
        paramDetail(4).SqlDbType = SqlDbType.NVarChar
        paramDetail(4).Size = 100
        paramDetail(4).Value = ""

        paramDetail(5).ParameterName = "@AcName2"
        paramDetail(5).SqlDbType = SqlDbType.NVarChar
        paramDetail(5).Size = 100
        paramDetail(5).Value = ""

        paramDetail(6).ParameterName = "@AcName3"
        paramDetail(6).SqlDbType = SqlDbType.NVarChar
        paramDetail(6).Size = 100
        paramDetail(6).Value = ""

        With MSHFlexGridDetail
            For i = 0 To .Rows.Count() - 1
                Select Case .Rows(i).Cells(0).Value
                    Case "1"
                        AcNo1 = .Rows(i).Cells(1).Value
                        AcNo1 = AcNo1.Trim()

                        paramDetail(4).ParameterName = "@AcName1"
                        paramDetail(4).SqlDbType = SqlDbType.NVarChar
                        paramDetail(4).Size = 100
                        paramDetail(4).Value = .Rows(i).Cells(2).Value

                        AcName1 = .Rows(i).Cells(2).Value
                        AcName1 = AcName1.Trim()

                        AcType1 = .Rows(i).Cells(3).Value
                        AcFlag1 = .Rows(i).Cells(4).Value
                        AcBank1 = .Rows(i).Cells(5).Value
                        AcBranCode1 = .Rows(i).Cells(9).Value
                        AcBran1 = .Rows(i).Cells(10).Value
                        If Not IsDBNull(.Rows(i).Cells(6).Value) Then
                            AcRelation1 = .Rows(i).Cells(6).Value
                        Else
                            AcRelation1 = ""
                        End If

                    Case "2"
                        AcNo2 = .Rows(i).Cells(1).Value
                        AcNo2 = AcNo2.Trim()

                        paramDetail(5).ParameterName = "@AcName2"
                        paramDetail(5).SqlDbType = SqlDbType.NVarChar
                        paramDetail(5).Size = 100
                        paramDetail(5).Value = .Rows(i).Cells(2).Value

                        AcName2 = .Rows(i).Cells(2).Value
                        AcName2 = AcName2.Trim()

                        AcType2 = .Rows(i).Cells(3).Value
                        AcFlag2 = .Rows(i).Cells(4).Value
                        AcBank2 = .Rows(i).Cells(5).Value
                        AcBranCode2 = .Rows(i).Cells(9).Value
                        AcBran2 = .Rows(i).Cells(10).Value
                        If Not IsDBNull(.Rows(i).Cells(6).Value) Then
                            AcRelation2 = .Rows(i).Cells(6).Value
                        Else
                            AcRelation2 = ""
                        End If
                    Case "3"
                        AcNo3 = .Rows(i).Cells(1).Value
                        AcNo3 = AcNo3.Trim()

                        paramDetail(6).ParameterName = "@AcName3"
                        paramDetail(6).SqlDbType = SqlDbType.NVarChar
                        paramDetail(6).Size = 100
                        paramDetail(6).Value = .Rows(i).Cells(2).Value

                        AcName3 = .Rows(i).Cells(2).Value
                        AcName3 = AcName3.Trim()

                        AcType3 = .Rows(i).Cells(3).Value
                        AcFlag3 = .Rows(i).Cells(4).Value
                        AcBank3 = .Rows(i).Cells(5).Value
                        AcBranCode3 = .Rows(i).Cells(9).Value
                        AcBran3 = .Rows(i).Cells(10).Value
                        If Not IsDBNull(.Rows(i).Cells(6).Value) Then
                            AcRelation3 = .Rows(i).Cells(6).Value
                        Else
                            AcRelation3 = ""
                        End If
                End Select
            Next i
        End With

        Dim cAuth1 As String = ""
        Dim cTrue1 As String = ""
        Dim cExec1 As String = ""
        Dim cShare1 As String = ""
        Dim cParty As String = ""

        Dim cCredate As String = ""
        cCredate = GetSaveDate()
        Dim cUpdate As String = ""
        cUpdate = GetSaveDate()
        Dim cUid As String = cUserID
        Dim CustSeq As Integer
        Dim AddNew As Boolean
        Dim SavePic As String = ""

        Dim cPay As String = ""

        If rbPayFull.Checked = True Then
            cPay = "F"
        ElseIf rbPaySome.Checked = True Then
            cPay = "S"
        End If

        Try
            BeginTran()
            If Trim(TxCustcode.Text) = "" And rbLoan.Checked = True Then
                AddNew = True
                CustSeq = GenReferenceNo("CUST", "L" & cTyp)
                TxCustcode.Text = "L" & cTyp & CustSeq.ToString("0000")
            End If
            If Trim(TxCustcode.Text) = "" And rbInternal.Checked = True Then
                AddNew = True
                CustSeq = GenReferenceNo("CUST", "X" & cTyp)
                TxCustcode.Text = "X" & cTyp & CustSeq.ToString("0000")
            End If
            If Trim(TxCustcode.Text) = "" Then
                AddNew = True
                CustSeq = GenReferenceNo("CUST", cTyp)
                TxCustcode.Text = cTyp & CustSeq.ToString("00000")
            End If
            Dim SavePicMain As String = ""
            If Not IsNothing(picIDCard.Image) Then
                SavePicMain = TxCustcode.Text & ".jpg"
                SavePic = cPathPic & "\CIF\" & TxCustcode.Text & ".jpg"

                '      If File.Exists(SavePic) = False Then
                SaveImage(SavePic, picIDCard.Image)
                '     End If
            End If

            Dim pFile As String = ""
            Dim pFileName As String = ""
            Dim oppathsave As String = ""
            Dim cDesPath As String = ""
            Dim NewFile As String = ""
            oppathsave = "\CIF\"
            cDesPath = cPathPic & oppathsave
            'C:\CLC_Image\CIF\3_n.jpg
            pFile = txtPicName.Text
            'get file name for save db
            '3_n.jpg
            pFileName = FindFileName(pFile)
            NewFile = cDesPath & pFileName
            If pFile <> "" Then
                'เช็คกรณีเปลี่ยนรูป
                If pFile <> NewFile Then
                    SavePathFile(pFile, oppathsave)
                End If
            End If


            Dim cCheckAddr2 As String = ""
            Dim cCheckAddr3 As String = ""

            If ChkAddr2.Checked = True Then
                cCheckAddr2 = "Y"
            Else
                cCheckAddr2 = "N"
            End If

            If ChkAddr3.Checked = True Then
                cCheckAddr3 = "Y"
            Else
                cCheckAddr3 = "N"
            End If
            With paramDetail(0)
                .ParameterName = "@TextCustNameE"
                .SqlDbType = SqlDbType.NVarChar
                .Size = 70
                .Value = TxTEnCustname.Text
            End With
            With paramDetail(1)
                .ParameterName = "@TextCustNameT"
                .SqlDbType = SqlDbType.NVarChar
                .Size = 70
                .Value = TxTCustname.Text
            End With
            With paramDetail(2)
                .ParameterName = "@TextCustNameEL"
                .SqlDbType = SqlDbType.NVarChar
                .Size = 70
                .Value = TxTEnLastname.Text
            End With
            With paramDetail(3)
                .ParameterName = "@TextCustNameTL"
                .SqlDbType = SqlDbType.NVarChar
                .Size = 70
                .Value = TxTLastname.Text
            End With


            cSql = "select * from mCustomer where Cust_Code='" & Trim(TxCustcode.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                cSql = "insert into mCustomer (Cust_Code,Recstatus,Cust_Status,Cust_Type,Cust_CCID,Cust_CIF,Cust_Title,Cust_Name,Cust_LastName," _
                       & "Cust_Bran,Cust_Group,Cust_Parent,Cust_Size,Cust_Rating,Cust_AMLO,Cust_Lo,Cust_Ao,Cust_EntDate,Cust_invParty,Cust_CsType,Cust_BuType," _
                       & "Cust_Nation,Cust_DocType,Cust_RegistID,Cust_BirthDate,Cust_RegistDate,Cust_ExpireDate,Cust_Contact," _
                       & "Cust_Cont_Mobile,Cust_Cont_Email,Cust_Remark,Cust_Add1_Name,Cust_Add1_Road,Cust_Add1_Tambon," _
                       & "Cust_Add1_Aumper,Cust_Add1_Province,Cust_Add1_PostCode,Cust_Add1_Cnty,Cust_Add1_Telno,Cust_Add1_Mobile,Cust_Add1_Online,Cust_Add1_Line," _
                       & "Cust_Add1_Facebook,Cust_Add1_Instragram,Cust_Add1_Email,Cust_Add1_CCEmail,Cust_Add2_Name,Cust_Add2_Type,Cust_Add2_Road," _
                       & "Cust_Add2_Tambon, Cust_Add2_Aumper, Cust_Add2_Province,Cust_Add2_PostCode,Cust_Add2_Cnty,Cust_Add2_Telno,Cust_Add2_Mobile," _
                       & "Cust_Add3_Name, Cust_Add3_Type, Cust_Add3_Road, Cust_Add3_Tambon, Cust_Add3_Aumper,Cust_Add3_Province," _
                       & "Cust_Add3_PostCode,Cust_Add3_Cnty,Cust_Add3_Telno,Cust_Add3_Mobile,Cust_AcNo1,Cust_AcName1,Cust_AcType1,Cust_AcFlag1,Cust_AcBank1,Cust_AcBranCode1," _
                       & "Cust_AcBran1,cust_AcRelation1,Cust_AcNo2,Cust_AcName2,Cust_AcType2,Cust_AcFlag2,Cust_AcBank2,Cust_AcBranCode2,Cust_AcBran2,cust_AcRelation2,Cust_AcNo3," _
                       & "Cust_AcName3,Cust_AcType3,Cust_AcFlag3,Cust_AcBank3,Cust_AcBranCode3,Cust_AcBran3,cust_AcRelation3,RegCapital,CreateDate,UpdateDate,UserCode,Cust_Party_Total,Cust_Party_BookDate,Cust_Issue,Cust_Picture, " _
                       & "Cust_Add1_Building,Cust_Add1_RoomNo,Cust__Add1_Floor,Cust_Add1_Village,Cust_Add1_VillageNo,Cust_Add1_Moo,Cust_Add1_Soi,Cust_EngTitle,Cust_EngName,Cust_EngLastName," _
                       & "Cust_Race,RegPayFlag,RegPayAmt,Cust_Reg_Type,Cust_IssueDate,Cust_Addr_SameReg2,Cust_Addr_SameReg3,Cust_LaserNo,Cust_Product) values ('" _
                       & Trim(TxCustcode.Text) & "','" & cRecstatus & "','" & Trim(cOp) & "','" & Trim(cTyp) & "','" & Trim(TxCCID.Text) & "','" & Trim(TxCIF.Text) & "','" _
                       & Trim(CmbTTitle.SelectedValue) & "',@TextCustNameT,@TextCustNameTL,'" & Trim(TxBran.Text) & "','" & Trim(cGroup) & "','" _
                       & Trim(TxParent.Text) & "','" & Trim(cSize) & "','" & Trim(txtCredit.Text) & "','" & Trim(cAmlo) & "','" & CmbLO.SelectedValue & "','" _
                       & Trim(CmbAO.SelectedValue) & "'," & IIf(time1 = "", "null", "'" & time1 & "'") & ",'" & Trim(TxInvParty.Text) & "','" & Trim(TxCustType.Text) & "','" & Trim(TxBusType.Text) & "','" & Trim(TxNation.Text) & "','" _
                       & Trim(TxDocType.Text) & "','" & Trim(TxRegist.Text) & "'," & IIf(time2 = "", "null", "'" & time2 & "'") & "," & IIf(time3 = "", "null", "'" & time3 & "'") & "," & IIf(time4 = "", "null", "'" & time4 & "'") & ",'" & Trim(TxContact.Text) & "','" _
                       & Trim(TxMobile.Text) & "','" & Trim(TxEmail.Text) & "','" & Trim(TxRemark.Text) & "','" & Trim(TxALine1.Text) & "','" & Trim(TxAddRoad1.Text) & "','" _
                       & Trim(cmbTum1.SelectedValue) & "','" & Trim(cmbAum1.SelectedValue) & "','" & Trim(CmbAProv1.SelectedValue) & "','" _
                       & Trim(TxPos1.Text) & "','" & Trim(TxCnty1.Text) & "','" & Trim(TxATelno1.Text) & "','" & Trim(TxAMobno1.Text) & "','" & Trim(cOnline) & "','" _
                       & Trim(txtLineID1.Text) & "','" & Trim(TxFB1.Text) & "','" & Trim(TxIg1.Text) & "','" & Trim(TxEmail1.Text) & "','" & Trim(TxtCCMail1.Text) & "','" _
                       & Trim(TxALine2.Text) & "','" & Trim(TxAddType2.Text) & "','" & Trim(TxAddRoad2.Text) & "','" & Trim(cmbTum2.SelectedValue) & "','" _
                       & Trim(cmbAum2.SelectedValue) & "','" & Trim(CmbAProv2.SelectedValue) & "','" & Trim(TxPos2.Text) & "','" & Trim(TxCnty2.Text) & "','" _
                       & Trim(TxATelno2.Text) & "','" & Trim(TxAMobno2.Text) & "','" & Trim(TxALine3.Text) & "','" & Trim(TxAddType3.Text) & "','" & Trim(TxAddRoad3.Text) & "','" _
                       & Trim(cmbTum3.SelectedValue) & "','" & Trim(cmbAum3.SelectedValue) & "','" & Trim(CmbAProv3.SelectedValue) & "','" & Trim(TxPos3.Text) & "','" _
                       & Trim(TxCnty3.Text) & "','" & Trim(TxATelno3.Text) & "','" & Trim(TxAMobno3.Text) & "','" & AcNo1 & "',@AcName1,'" & AcType1 & "','" & AcFlag1 & "','" _
                       & AcBank1 & "','" & AcBranCode1 & "','" & AcBran1 & "','" & AcRelation1 & "','" & AcNo2 & "',@AcName2,'" & AcType2 & "','" & AcFlag2 & "','" _
                       & AcBank2 & "','" & AcBranCode2 & "','" & AcBran2 & "','" & AcRelation2 & "','" & AcNo3 & "',@AcName3,'" & AcType3 & "','" & AcFlag3 & "','" _
                       & AcBank3 & "','" & AcBranCode3 & "','" & AcBran3 & "','" & AcRelation3 & "','" & (ChkNumber(TxRegCap.Text)) & "','" & cCredate & "','" & cUpdate & "','" & cUid & "'," _
                       & "'" & (ChkNumber(TxTotal.Text)) & "'," & IIf(time12 = "", "null", "'" & time12 & "'") & ",'" & Trim(TxIssue.Text) & "','" & Trim(SavePicMain) & "'," _
                       & "'" & txtBldg.Text & "','" & txtRoomNo.Text & "','" & txtFloor.Text & "','" & txtVillage.Text & "','" & txtVillageNo.Text & "'," _
                       & "'" & txtMoo.Text & "','" & txtSoi.Text & "','" & Trim(CmbEnTitle.SelectedValue) & "',@TextCustNameE,@TextCustNameEL," _
                       & "'" & Trim(TxRace.Text) & "','" & Trim(cPay) & "','" & txtPay.Text & "','" & idType & "'," & IIf(time13 = "", "null", "'" & time13 & "'") & ",'" & Trim(cCheckAddr2) & "'," _
                       & "'" & Trim(cCheckAddr3) & "','" & Trim(MaskLaserNo.Text) & "','" & Trim(pType) & "')"
                'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                GetExecuteNonQueryTranPara(cSql, paramDetail)

                '-----------mCustKYC-----
                'null = insert

                If MaskLastRe.Checked = True Then
                    cSql = "insert into mCustKYC (Cust_Code,Cust_KYC_Seq,Cust_KYC_Last,Cust_KYC_Next,Cust_KYC_Status,Cust_KYC_Remark) values ('" _
                            & Trim(TxCustcode.Text) & "','" & Trim(kycSeq) & "'," & IIf(time5 = "", "null", "'" & time5 & "'") & "," & IIf(time6 = "", "null", "'" & time6 & "'") & ",'" _
                            & Trim(cStats) & "','" & Trim(TxKYCRemark.Text) & "')"
                    'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    GetExecuteNonQueryTran(cSql)
                End If

            Else
                cSql = "update mCustomer set Recstatus='" & cRecstatus & "',Cust_Status='" & Trim(cOp) & "',Cust_Type='" & Trim(cTyp) & "'," _
                      & "Cust_CCID='" & Trim(TxCCID.Text) & "',Cust_CIF='" & Trim(TxCIF.Text) & "',Cust_Title='" & Trim(CmbTTitle.SelectedValue) & "'," _
                      & "Cust_Name=@TextCustNameT,Cust_LastName=@TextCustNameTL,Cust_Bran='" & Trim(TxBran.Text) & "'," _
                      & "Cust_Group='" & Trim(cGroup) & "',Cust_Parent='" & Trim(TxParent.Text) & "',Cust_Size='" & Trim(cSize) & "'," _
                      & "Cust_Rating='" & Trim(txtCredit.Text) & "',Cust_AMLO='" & Trim(cAmlo) & "',Cust_Lo='" & CmbLO.SelectedValue & "'," _
                      & "Cust_Ao='" & Trim(CmbAO.SelectedValue) & "',Cust_EntDate=" & IIf(time1 = "", "null", "'" & time1 & "'") & ",Cust_invParty='" & Trim(TxInvParty.Text) & "',Cust_CsType='" & Trim(TxCustType.Text) & "'," _
                      & "Cust_BuType='" & Trim(TxBusType.Text) & "',Cust_Nation='" & Trim(TxNation.Text) & "',Cust_DocType='" & Trim(TxDocType.Text) & "'," _
                      & "Cust_RegistID='" & Trim(TxRegist.Text) & "',Cust_BirthDate=" & IIf(time2 = "", "null", "'" & time2 & "'") & ",Cust_RegistDate=" & IIf(time3 = "", "null", "'" & time3 & "'") & "," _
                      & "Cust_ExpireDate=" & IIf(time4 = "", "null", "'" & time4 & "'") & ",Cust_Contact='" & Trim(TxContact.Text) & "',Cust_Cont_Mobile='" & Trim(TxMobile.Text) & "'," _
                      & "Cust_Cont_Email='" & Trim(TxEmail.Text) & "',Cust_Remark='" & Trim(TxRemark.Text) & "',Cust_Add1_Name='" & Trim(TxALine1.Text) & "'," _
                      & "Cust_Add1_Road='" & Trim(TxAddRoad1.Text) & "'," _
                      & "Cust_Add1_Tambon='" & Trim(cmbTum1.SelectedValue) & "',Cust_Add1_Aumper='" & Trim(cmbAum1.SelectedValue) & "',Cust_Add1_Province='" & Trim(CmbAProv1.SelectedValue) & "'," _
                      & "Cust_Add1_PostCode='" & Trim(TxPos1.Text) & "',Cust_Add1_Cnty='" & Trim(TxCnty1.Text) & "',Cust_Add1_Telno='" & Trim(TxATelno1.Text) & "'," _
                      & "Cust_Add1_Mobile='" & Trim(TxAMobno1.Text) & "',Cust_Add1_Online='" & Trim(cOnline) & "',Cust_Add1_Line='" & Trim(txtLineID1.Text) & "'," _
                      & "Cust_Add1_Facebook='" & Trim(TxFB1.Text) & "',Cust_Add1_Instragram='" & Trim(TxIg1.Text) & "',Cust_Add1_Email='" & Trim(TxEmail1.Text) & "'," _
                      & "Cust_Add1_CCEmail='" & Trim(TxtCCMail1.Text) & "',Cust_Add2_Name='" & Trim(TxALine2.Text) & "'," _
                      & "Cust_Add2_Type='" & Trim(TxAddType2.Text) & "',Cust_Add2_Road='" & Trim(TxAddRoad2.Text) & "',Cust_Add2_Tambon='" & Trim(cmbTum2.SelectedValue) & "'," _
                      & "Cust_Add2_Aumper='" & Trim(cmbAum2.SelectedValue) & "',Cust_Add2_Province='" & Trim(CmbAProv2.SelectedValue) & "',Cust_Add2_PostCode='" & Trim(TxPos2.Text) & "'," _
                      & "Cust_Add2_Cnty='" & Trim(TxCnty2.Text) & "',Cust_Add2_Telno='" & Trim(TxATelno2.Text) & "',Cust_Add2_Mobile='" & Trim(TxAMobno2.Text) & "'," _
                      & "Cust_Add3_Name='" & Trim(TxALine3.Text) & "',Cust_Add3_Type='" & Trim(TxAddType3.Text) & "',Cust_Add3_Road='" & Trim(TxAddRoad3.Text) & "'," _
                      & "Cust_Add3_Tambon='" & Trim(cmbTum3.SelectedValue) & "'," _
                      & "Cust_Add3_Aumper='" & Trim(cmbAum3.SelectedValue) & "',Cust_Add3_Province='" & Trim(CmbAProv3.SelectedValue) & "',Cust_Add3_PostCode='" & Trim(TxPos3.Text) & "'," _
                      & "Cust_Add3_Cnty='" & Trim(TxCnty3.Text) & "',Cust_Add3_Telno='" & Trim(TxATelno3.Text) & "',Cust_Add3_Mobile='" & Trim(TxAMobno3.Text) & "' " _
                      & ",Cust_AcNo1='" & AcNo1 & "',Cust_AcName1=@AcName1 " _
                      & ",Cust_AcType1='" & AcType1 & "',Cust_AcFlag1='" & AcFlag1 & "',Cust_AcBank1='" & AcBank1 & "',Cust_AcBranCode1='" & AcBranCode1 & "',Cust_AcBran1='" & AcBran1 & "'" _
                      & ",cust_AcRelation1='" & AcRelation1 & "',Cust_AcNo2='" & AcNo2 & "',Cust_AcName2=@AcName2 " _
                      & ",Cust_AcType2='" & AcType2 & "',Cust_AcFlag2='" & AcFlag2 & "',Cust_AcBank2='" & AcBank2 & "',Cust_AcBranCode2='" & AcBranCode2 & "',Cust_AcBran2='" & AcBran2 & "'" _
                      & ",cust_AcRelation2='" & AcRelation2 & "',Cust_AcNo3='" & AcNo3 & "',Cust_AcName3=@AcName3 " _
                      & ",Cust_AcType3='" & AcType3 & "',Cust_AcFlag3='" & AcFlag3 & "',Cust_AcBank3='" & AcBank3 & "',Cust_AcBranCode3='" & AcBranCode3 & "',Cust_AcBran3='" & AcBran3 & "'" _
                      & ",cust_AcRelation3='" & AcRelation3 & "',RegCapital='" & (ChkNumber(TxRegCap.Text)) & "',UpdateDate='" & cUpdate & "',UserCode='" & cUid & "',Cust_Party_BookDate=" & IIf(time12 = "", "null", "'" & time12 & "'") _
                      & ",Cust_Party_Total='" & (ChkNumber(TxTotal.Text)) & "',Cust_Issue='" & Trim(TxIssue.Text) & "',Cust_Picture='" & Trim(SavePicMain) & "',Cust_IssueDate=" & IIf(time13 = "", "null", "'" & time13 & "'") _
                      & ",Cust_Add1_Building = '" & txtBldg.Text & "',Cust_Add1_RoomNo = '" & txtRoomNo.Text & "',Cust__Add1_Floor = '" & txtFloor.Text & "',Cust_Add1_Village = '" & txtVillage.Text & "' " _
                      & ",Cust_Add1_VillageNo = '" & txtVillageNo.Text & "',Cust_Add1_Moo = '" & txtMoo.Text & "',Cust_Add1_Soi = '" & txtSoi.Text & "',Cust_Race = '" & TxRace.Text & "' " _
                      & ",Cust_EngTitle = '" & Trim(CmbEnTitle.SelectedValue) & "',Cust_EngName = @TextCustNameE,Cust_EngLastName = @TextCustNameEL,Cust_Addr_SameReg2 = '" & cCheckAddr2 & "',Cust_Addr_SameReg3 = '" & cCheckAddr3 & "' " _
                      & ",RegPayFlag = '" & Trim(cPay) & "',RegPayAmt = '" & txtPay.Text & "',Cust_Reg_Type = '" & idType & "',Cust_LaserNo = '" & Trim(MaskLaserNo.Text) & "',Cust_Product = '" & Trim(pType) & "' " _
                      & " where Cust_Code='" & Trim(TxCustcode.Text) & "' "

                'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                GetExecuteNonQueryTranPara(cSql, paramDetail)
                '------mCustKYC-------------------

                Dim cLastDate As String = ""
                Dim newSeqNo As Integer
                '=========== ให้ค่าตัวแปร cLastdate = Cust_kyc_last , 103=dd/mm/yy =======
                cSql = " select top 1 convert(char(8),Cust_KYC_Last,112) as Cust_KYC_Last , Cust_KYC_Seq from mCustKYC where Cust_Code ='" & TxCustcode.Text & "' order by Cust_KYC_Seq desc"
                dt1 = GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    If Not IsDBNull(dt1.Rows(0).Item("Cust_KYC_Last")) Then 'case not null
                        If dt1.Rows.Count > 0 Then
                            cLastDate = dt1.Rows(0).Item("Cust_KYC_Last")
                            newSeqNo = dt1.Rows(0).Item("Cust_KYC_Seq")
                        End If
                        Dim chkDate As String = MaskLastRe.Value.ToString("yyyyMMdd", engDateFormat)

                        If cLastDate = chkDate Then
                            '1. LastPreview = 'ค่าเดิม' --> update  
                            cSql = "update mCustKYC set Cust_KYC_Last=" & IIf(time5 = "", "null", "'" & time5 & "'") & ",Cust_KYC_Next=" & IIf(time6 = "", "null", "'" & time6 & "'") & "," _
                                      & "Cust_KYC_Status='" & Trim(cStats) & "',Cust_KYC_Remark='" & Trim(TxKYCRemark.Text) & "'" _
                                   & " where Cust_Code='" & Trim(TxCustcode.Text) & "'  and Cust_KYC_Seq ='" & Trim(newSeqNo) & "'"
                            'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                            GetExecuteNonQueryTran(cSql)
                        Else
                            newSeqNo = newSeqNo + 1
                            '1. LastPreview <> 'ค่าเดิม' --> Insert
                            cSql = "insert into mCustKYC (Cust_Code,Cust_KYC_Seq,Cust_KYC_Last,Cust_KYC_Next,Cust_KYC_Status,Cust_KYC_Remark) values ('" _
                              & Trim(TxCustcode.Text) & "','" & Trim(newSeqNo) & "'," & IIf(time5 = "", "null", "'" & time5 & "'") & "," & IIf(time6 = "", "null", "'" & time6 & "'") & ",'" _
                              & Trim(cStats) & "','" & Trim(TxKYCRemark.Text) & "')"
                            'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                            GetExecuteNonQueryTran(cSql)
                        End If
                    Else 'case null
                        If MaskLastRe.Checked = True Then
                            newSeqNo = dt1.Rows(0).Item("Cust_KYC_Seq")
                            newSeqNo = newSeqNo + 1
                            cSql = "insert into mCustKYC (Cust_Code,Cust_KYC_Seq,Cust_KYC_Last,Cust_KYC_Next,Cust_KYC_Status,Cust_KYC_Remark) values ('" _
                              & Trim(TxCustcode.Text) & "','" & Trim(newSeqNo) & "'," & IIf(time5 = "", "null", "'" & time5 & "'") & "," & IIf(time6 = "", "null", "'" & time6 & "'") & ",'" _
                              & Trim(cStats) & "','" & Trim(TxKYCRemark.Text) & "')"
                            'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                            GetExecuteNonQueryTran(cSql)
                        End If
                    End If
                Else 'case count =0
                    If MaskLastRe.Checked = True Then
                        cSql = "insert into mCustKYC (Cust_Code,Cust_KYC_Seq,Cust_KYC_Last,Cust_KYC_Next,Cust_KYC_Status,Cust_KYC_Remark) values ('" _
                          & Trim(TxCustcode.Text) & "','" & Trim(kycSeq) & "'," & IIf(time5 = "", "null", "'" & time5 & "'") & "," & IIf(time6 = "", "null", "'" & time6 & "'") & ",'" _
                          & Trim(cStats) & "','" & Trim(TxKYCRemark.Text) & "')"
                        'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                        GetExecuteNonQueryTran(cSql)
                    End If

                End If
            End If
            '====custinfo====
            cSql = "Delete mCustInfo where Cust_Code ='" & TxCustcode.Text & "' "
            'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            GetExecuteNonQueryTran(cSql)

            Dim gender As String = ""
            If CmbGender.SelectedIndex = 0 Then
                gender = "M"
            ElseIf CmbGender.SelectedIndex = 1 Then
                gender = "F"
            End If

            'Dim oppathsave As String = "\CIF\"
            'If lblPicName.Text <> "" Then
            '    Dim fs As System.IO.FileStream
            '    ' Specify a valid picture file path on your computer.
            '    fs = New System.IO.FileStream(lblPicName.Text,
            '     IO.FileMode.Open, IO.FileAccess.Read)
            '    fs.Close()
            '    lblPicName.Text = modCommon.fFindName(lblPicName.Text, oppathsave)
            'End If

            cSql = "insert into mCustInfo (Cust_Code,Cust_Marital,Cust_Spouse_Title,Cust_Spouse_Name,Cust_Spouse_LName,Cust_Spouse_IDCard," _
                      & "Cust_Child1_Title,Cust_Child1_Name,Cust_Child1_LName,Cust_Child1_IDCard,Cust_Child1_Birth," _
                      & "Cust_Child2_Title,Cust_Child2_Name,Cust_Child2_LName,Cust_Child2_IDCard,Cust_Child2_Birth," _
                      & "Cust_Child3_Title,Cust_Child3_Name,Cust_Child3_LName,Cust_Child3_IDCard,Cust_Child3_Birth," _
                      & "Cust_Child4_Title,Cust_Child4_Name,Cust_Child4_LName,Cust_Child4_IDCard,Cust_Child4_Birth," _
                      & "Cust_Occu_Code,Cust_Occu_Position,Cust_Occu_Start,Cust_Occu_Comp,Cust_Occu_Addr,Cust_Occu_Tambon,Cust_Occu_Aumper,Cust_Occu_Province," _
                      & "Cust_Occu_PostCode,Cust_Occu_Telno,Cust_Occu_Mobile,Cust_Occu_Road,Cust_Gender,Cust_Picture) values ('" & Trim(TxCustcode.Text) & "','" & Trim(cSpousestats) & "','" _
                      & Trim(CmbSpTitle.SelectedValue) & "','" & Trim(TxSpFname.Text) & "','" & Trim(TxSpLname.Text) & "','" & Trim(TxSpId.Text) & "','" _
                      & Trim(CmbCTitle1.SelectedValue) & "','" & Trim(TxChildFn1.Text) & "','" & Trim(TxChildLn1.Text) & "','" & Trim(TxChildID1.Text) & "'," & IIf(time7 = "", "null", "'" & time7 & "'") & ",'" _
                      & Trim(CmbCTitle2.SelectedValue) & "','" & Trim(TxChildFn2.Text) & "','" & Trim(TxChildLn2.Text) & "','" & Trim(TxChildID2.Text) & "'," & IIf(time8 = "", "null", "'" & time8 & "'") & ",'" _
                      & Trim(CmbCTitle3.SelectedValue) & "','" & Trim(TxChildFn3.Text) & "','" & Trim(TxChildLn3.Text) & "','" & Trim(TxChildID3.Text) & "'," & IIf(time9 = "", "null", "'" & time9 & "'") & ",'" _
                      & Trim(CmbCTitle4.SelectedValue) & "','" & Trim(TxChildFn4.Text) & "','" & Trim(TxChildLn4.Text) & "','" & Trim(TxChildID4.Text) & "'," & IIf(time10 = "", "null", "'" & time10 & "'") & ",'" _
                      & Trim(TxOccu.Text) & "','" & Trim(TxPosition.Text) & "'," & IIf(time11 = "", "null", "'" & time11 & "'") & ",'" & Trim(TxCom.Text) & "','" & Trim(TxOffAddr.Text) & "','" _
                      & Trim(cmbTum4.SelectedValue) & "','" & Trim(cmbAum4.SelectedValue) & "','" & Trim(CmbAProv4.SelectedValue) & "','" & Trim(TxPos4.Text) & "','" _
                      & Trim(TxTel2.Text) & "','" & Trim(TxMob2.Text) & "','" & Trim(TxOffRoad.Text) & "','" & Trim(gender) & "','" & Trim(pFileName) & "')"
            'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            GetExecuteNonQueryTran(cSql)
            '====custgove====
            cSql = "Delete mCustGoverment where Cust_Code ='" & TxCustcode.Text & "' "
            'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            GetExecuteNonQueryTran(cSql)
            cSql = "insert into mCustGoverment (Cust_Code,Cust_AMLO,Cust_AMLO_Type,Cust_AMLO_Remark,Cust_Legal_Type,Cust_Legal_remark," _
                    & "Cust_Gove_Remark) values ('" & Trim(TxCustcode.Text) & "','" & Trim(cAmlo) & "','" & Trim(cAmloType) & "','" & Trim(TxAMLOremark.Text) & "','" _
                    & Trim(cLegalType) & "','" & Trim(TxLegalRemark.Text) & "','" & Trim(TxGoRemark.Text) & "')"
            'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            GetExecuteNonQueryTran(cSql)
            '==========Cust Party===========
            cSql = "Delete mCustParty where Cust_Code ='" & TxCustcode.Text & "' "
            GetExecuteNonQueryTran(cSql)
            Dim cShareper As String = ""
            Dim cPid As String = ""
            Dim cTit As String = ""
            Dim cPFname As String = ""
            Dim cPLname As String = ""
            Dim cSeq As String = ""
            cShareper = TxSharedper.Text
            'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            For i = 0 To dgvParty.RowCount - 1
                cParty = dgvParty.Rows(i).Cells(0).Value
                cPid = dgvParty.Rows(i).Cells(1).Value
                cAuth1 = dgvParty.Rows(i).Cells(5).Value
                cTrue1 = dgvParty.Rows(i).Cells(6).Value
                cExec1 = dgvParty.Rows(i).Cells(7).Value
                cShare1 = dgvParty.Rows(i).Cells(8).Value
                cShareper = dgvParty.Rows(i).Cells(9).Value
                cTit = dgvParty.Rows(i).Cells(10).Value
                cPFname = dgvParty.Rows(i).Cells(3).Value
                cPLname = dgvParty.Rows(i).Cells(4).Value
                If dgvParty.Rows(i).Cells(11).Value.ToString = "" Then
                    cSeq = "NULL"
                Else
                    cSeq = dgvParty.Rows(i).Cells(11).Value
                End If

                cSql = "insert into mCustParty (Cust_Code,Cust_Party,Cust_Party_Auth,Cust_Party_True," _
                        & "Cust_Party_Exec,Cust_Party_Share,Cust_Party_SharePer,Cust_Party_IDCard,Cust_Party_Title,Cust_Party_Fname,Cust_Party_Lname, Cust_Party_AuthSeq) values ('" & Trim(TxCustcode.Text) & "','" & Trim(cParty) & "','" _
                        & Trim(cAuth1) & "','" & Trim(cTrue1) & "','" & Trim(cExec1) & "','" _
                        & Trim(cShare1) & "','" & Trim(cShareper) & "','" & Trim(cPid) & "','" & Trim(cTit) & "','" & Trim(cPFname) & "','" & Trim(cPLname) & "'," & Trim(cSeq) & ")"
                'cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                GetExecuteNonQueryTran(cSql)
            Next i
            dt1.Dispose()
            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            If AddNew Then TxCustcode.Text = ""
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)

        End Try

        ''If cErrMsg = "" Then
        ''    MsgBox("Save Completed", MsgBoxStyle.Information)
        ''    '   RefreshGridView()
        ''    InitScreen()

        ''Else
        ''    MsgBox(cErrMsg, MsgBoxStyle.Critical)
        ''End If

        '        ',SignFile='',PersonFlag='' ,MemoNote ='' where DealerID='" & Trim(txtID.Text) & "' "
        '    End If
        '    dt1.Dispose()
        '    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        '    If cErrMsg = "" Then
        '        MsgBox("Save Completed", MsgBoxStyle.Information)
        '        '   RefreshGridView()
        '        InitScreen()
        '    Else
        '        MsgBox(cErrMsg, MsgBoxStyle.Critical)
        '    End If




    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click

        If Trim(TxCustcode.Text) = "" Then
            MsgBox("Select the data to delete first! ", MsgBoxStyle.Information)
            Exit Sub
        End If
        cSql = "select * from mCustomer where Cust_Code='" & Trim(TxCustcode.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("Please Insert the Correct Code ", MsgBoxStyle.Information)
        Else
            If MsgBox("Confirm Delete", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
                cSql = "delete mCustomer where Cust_Code='" & Trim(TxCustcode.Text) & "' "
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                If cErrMsg = "" Then
                    MsgBox("Delete Completed", MsgBoxStyle.Information)
                    ' RefreshListView()
                    InitScreen()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If
            End If
        End If
        dt1.Dispose()
    End Sub

    Private Sub CmdInsertGrid_Click(sender As Object, e As EventArgs) Handles CmdInsertGrid.Click
        If CmbSeq.Text = "" Then
            MsgBox("Please Select the No.", MsgBoxStyle.Information)
            CmbSeq.Focus()
            Exit Sub
        End If

        If TxAccode.Text = "" Then
            MsgBox("Please Insert the Account number", MsgBoxStyle.Information)
            TxAccode.Focus()
            Exit Sub
        End If
        If TxAcname.Text = "" Then
            MsgBox("Please Insert the Account name", MsgBoxStyle.Information)
            TxAcname.Focus()
            Exit Sub
        End If

        If CmbActype.Text = "" Then
            MsgBox("Please Select the Account Type", MsgBoxStyle.Information)
            CmbActype.Focus()
            Exit Sub
        End If

        If TxBankAc.Text = "" Then
            MsgBox("Please Select the Bank", MsgBoxStyle.Information)
            TxBankAc.Focus()
            Exit Sub
        End If

        If TxBranCode.Text = "" Then
            MsgBox("Please Insert the BranchCode", MsgBoxStyle.Information)
            TxBranCode.Focus()
            Exit Sub
        End If

        If TxBranch.Text = "" Then
            MsgBox("Please Insert the Branch", MsgBoxStyle.Information)
            TxBranch.Focus()
            Exit Sub
        End If

        If OpNo.Checked = True And TxRelation.Text = "" Then
            MsgBox("Please Select the Relation", MsgBoxStyle.Information)
            TxRelation.Focus()
            Exit Sub
        End If


        Dim cOwner As String = ""
        If OpYes.Checked = True Then
            cOwner = "Y"
        Else
            cOwner = "N"
        End If
        Dim cActypee As String = ""
        cActypee = CmbActype.SelectedIndex

        Select Case CmbActype.SelectedIndex
            Case "1"
                cActypee = "01"
            Case "2"
                cActypee = "02"
            Case "3"
                cActypee = "03"
        End Select


        With MSHFlexGridDetail
            For i As Integer = 0 To .Rows.Count() - 1

                If .Rows(i).Cells(0).Value = CmbSeq.Text Then
                    .Rows.RemoveAt(i)
                    Exit For
                End If
            Next i
            .Rows.Add(CmbSeq.Text, Trim(TxAccode.Text), Trim(TxAcname.Text), cActypee, cOwner, TxBankAc.Text, TxRelation.Text, CmbActype.Text, LbBankAc.Text, TxBranCode.Text, TxBranch.Text, LbRelation.Text)

            'CmbActype.Text

            'LbRelation.Text

        End With

        CmbSeq.SelectedIndex = -1
        TxAccode.Text = ""
        TxAcname.Text = ""
        cActypee = ""
        CmbActype.SelectedIndex = -1
        TxBankAc.Text = ""
        LbBankAc.Text = ""
        TxBranch.Text = ""
        TxRelation.Text = ""
        TxBranCode.Text = ""
        LbRelation.Text = ""
        OpYes.Checked = True

    End Sub

    Private Sub MSHFlexGridDetail_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles MSHFlexGridDetail.CellMouseClick
        If MSHFlexGridDetail.Rows.Count = 3 Then

        End If
        With MSHFlexGridDetail.CurrentRow
            CmbSeq.Text = .Cells(0).Value.ToString
            TxAccode.Text = .Cells(1).Value.ToString
            TxAcname.Text = .Cells(2).Value.ToString
            If Trim(.Cells(3).Value) = "" Then
                CmbActype.SelectedIndex = -1
            Else
                CmbActype.SelectedIndex = .Cells(3).Value.ToString
            End If
            If .Cells(4).Value.ToString = "Y" Then
                OpYes.Checked = True
            Else
                OpNo.Checked = True
            End If
            TxBankAc.Text = .Cells(5).Value.ToString
            TxRelation.Text = .Cells(6).Value.ToString
            CmbActype.SelectedValue = .Cells(7).Value.ToString
            LbBankAc.Text = .Cells(8).Value.ToString
            TxBranCode.Text = .Cells(9).Value.ToString
            TxBranch.Text = .Cells(10).Value.ToString
            LbRelation.Text = .Cells(11).Value.ToString

            'เช็คค่าซ้ำ
            'For i As Integer = 0 To ListView1.Items.Count - 1
            '    If tid.Text = ListView1.Items(i).SubItems(1).Text Then
            '        'tb_u.Text = ListView1.Items(i).SubItems(10).Text

            '    End If
            'Next


        End With

    End Sub

    Private Sub cmdDelAcc_Click(sender As Object, e As EventArgs) Handles cmdDelAcc.Click
        With MSHFlexGridDetail
            If .SelectedRows.Count > 0 Then
                If MsgBox("Confirm Delete", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
                    For i As Integer = .SelectedRows.Count - 1 To 0 Step -1
                        .Rows.RemoveAt(.SelectedRows(i).Index)

                    Next i
                End If
            Else
                MsgBox("Select the data to delete first!", MsgBoxStyle.Information)
            End If
            CmbSeq.SelectedIndex = -1
            TxAccode.Text = ""
            TxAcname.Text = ""
            CmbActype.SelectedIndex = -1
            TxBankAc.Text = ""
            LbBankAc.Text = ""
            TxBranCode.Text = ""
            TxBranch.Text = ""
            TxRelation.Text = ""
            LbRelation.Text = ""
            OpYes.Checked = True

        End With
    End Sub

    Private Sub CmdClear_Click(sender As Object, e As EventArgs) Handles CmdClear.Click
        CmbSeq.SelectedIndex = -1
        TxAccode.Text = ""
        TxAcname.Text = ""
        CmbActype.SelectedIndex = -1
        TxBankAc.Text = ""
        LbBankAc.Text = ""
        TxBranCode.Text = ""
        TxBranch.Text = ""
        TxRelation.Text = ""
        LbRelation.Text = ""
        OpYes.Checked = True
    End Sub

    Private Sub ChkAddr2_CheckedChanged(sender As Object, e As EventArgs) Handles ChkAddr2.CheckedChanged

        GetAumper2()


        If ChkAddr2.Checked = True Then

            TxALine2.Text = TxALine1.Text
            If CmbAProv1.SelectedIndex > 0 Then
                CmbAProv2.SelectedValue = CmbAProv1.SelectedValue

            Else
                CmbAProv2.SelectedIndex = 0
            End If
            If cmbAum1.SelectedIndex > 0 Then
                cmbAum2.SelectedValue = cmbAum1.SelectedValue
                GetTambon2()

            Else
                cmbAum2.SelectedIndex = 0
            End If
            If cmbTum1.SelectedIndex > 0 Then
                cmbTum2.SelectedValue = cmbTum1.SelectedValue

            Else
                cmbTum2.SelectedIndex = -1
            End If

            LbCnty2.Text = LbCnty1.Text
            TxCnty2.Text = TxCnty1.Text
            TxPos2.Text = TxPos1.Text
            TxATelno2.Text = TxATelno1.Text
            TxAMobno2.Text = TxAMobno1.Text
            TxAddRoad2.Text = TxAddRoad1.Text

            'TxALine2.ReadOnly = True
            'CmbAProv2.Enabled = False
            'cmbAum2.Enabled = False
            'cmbTum2.Enabled = False
            'cmdCnty2.Enabled = False

            'TxCnty2.ReadOnly = True
            'TxPos2.ReadOnly = True
            'TxATelno2.ReadOnly = True
            'TxAMobno2.ReadOnly = True
            'TxAddRoad2.ReadOnly = True
            PanelAddr2.Enabled = False
        ElseIf ChkAddr2.Checked = False Then
            TxALine2.Text = ""
            cmbAum2.SelectedIndex = 0
            cmbTum2.SelectedIndex = -1
            CmbAProv2.SelectedIndex = 0
            TxCnty2.Text = ""
            TxPos2.Text = ""
            TxATelno2.Text = ""
            TxAMobno2.Text = ""
            TxAddRoad2.Text = ""
            LbCnty2.Text = ""

            'TxALine2.ReadOnly = False
            'CmbAProv2.Enabled = True
            'cmbAum2.Enabled = True
            'cmbTum2.Enabled = True
            'cmdCnty2.Enabled = True

            'TxCnty2.ReadOnly = False
            'TxPos2.ReadOnly = False
            'TxATelno2.ReadOnly = False
            'TxAMobno2.ReadOnly = False
            PanelAddr2.Enabled = True
        End If
    End Sub

    Private Sub ChkAddr3_CheckedChanged(sender As Object, e As EventArgs) Handles ChkAddr3.CheckedChanged
        If ChkAddr3.Checked = True Then

            TxALine3.Text = TxALine1.Text
            If CmbAProv1.SelectedIndex > 0 Then
                CmbAProv3.SelectedValue = CmbAProv1.SelectedValue
                GetAumper3()
            Else
                CmbAProv3.SelectedIndex = 0
            End If

            If cmbAum1.SelectedIndex > 0 Then
                cmbAum3.SelectedValue = cmbAum1.SelectedValue
                GetTambon3()
            Else
                cmbAum3.SelectedIndex = 0
            End If

            If cmbTum1.SelectedIndex > 0 Then
                cmbTum3.SelectedValue = cmbTum1.SelectedValue
            Else
                cmbTum3.SelectedIndex = -1
            End If

            TxCnty3.Text = TxCnty1.Text
            TxPos3.Text = TxPos1.Text
            TxATelno3.Text = TxATelno1.Text
            TxAMobno3.Text = TxAMobno1.Text
            TxAddRoad3.Text = TxAddRoad1.Text
            LbCnty3.Text = LbCnty1.Text

            'TxALine3.ReadOnly = True
            'CmbAProv3.Enabled = False
            'cmbAum3.Enabled = False
            'cmbTum3.Enabled = False
            'cmdCnty3.Enabled = False

            'TxCnty3.ReadOnly = True
            'TxPos3.ReadOnly = True
            'TxATelno3.ReadOnly = True
            'TxAMobno3.ReadOnly = True
            'TxAddRoad3.ReadOnly = True
            PanelAddr3.Enabled = False
        ElseIf ChkAddr3.Checked = False Then
            TxALine3.Text = ""
            cmbAum3.SelectedIndex = 0
            cmbTum3.SelectedIndex = -1
            CmbAProv3.SelectedIndex = 0
            TxCnty3.Text = ""
            TxPos3.Text = ""
            TxATelno3.Text = ""
            TxAMobno3.Text = ""
            TxAddRoad3.Text = ""
            LbCnty3.Text = ""

            'TxALine3.ReadOnly = False
            'CmbAProv3.Enabled = True
            'cmbAum3.Enabled = True
            'cmbTum3.Enabled = True
            'cmdCnty3.Enabled = True

            'TxCnty3.ReadOnly = False
            'TxPos3.ReadOnly = False
            'TxATelno3.ReadOnly = False
            'TxAMobno3.ReadOnly = False
            PanelAddr3.Enabled = True
        End If
    End Sub

    Private Sub CmdFndBran_Click(sender As Object, e As EventArgs) Handles CmdFndBran.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Branch"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxBran.Text = frm.FindId
            LbBran.Text = frm.FindName
            CmdFndBran.Focus()
        End If
    End Sub
    Private Sub CmdFind_Click(sender As Object, e As EventArgs) Handles CmdFind.Click
        Dim frmFind As New frmFindCIF
        frmFind.FindId = FindId
        Dim result As DialogResult = frmFind.ShowDialog()
        If result = DialogResult.OK Then
            TxParent.Text = frmFind.FindId
            LbParentName.Text = frmFind.FindName
            CmdFind.Focus()
        End If

    End Sub

    Private Sub CmdCustType_Click(sender As Object, e As EventArgs) Handles CmdCustType.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find CustType"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxCustType.Text = frm.FindId
            LbCustType.Text = frm.FindName
            CmdCustType.Focus()
        End If
    End Sub

    Private Sub CmdBusType_Click(sender As Object, e As EventArgs) Handles CmdBusType.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find BusinessType"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxBusType.Text = frm.FindId
            LbBusType.Text = frm.FindName
            CmdBusType.Focus()
        End If
    End Sub

    Private Sub CmdNation_Click(sender As Object, e As EventArgs) Handles CmdNation.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Nation"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxNation.Text = frm.FindId
            LbNation.Text = frm.FindName
            CmdNation.Focus()
        End If
    End Sub

    Private Sub CmdCnty1_Click(sender As Object, e As EventArgs) Handles CmdCnty1.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Country"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxCnty1.Text = frm.FindId
            LbCnty1.Text = frm.FindName
            If ChkAddr2.Checked = True Then
                TxCnty2.Text = frm.FindId
                LbCnty2.Text = frm.FindName
            End If
            If ChkAddr3.Checked = True Then
                TxCnty3.Text = frm.FindId
                LbCnty3.Text = frm.FindName
            End If
            CmdCnty1.Focus()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles cmdCnty2.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Country"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxCnty2.Text = frm.FindId
            LbCnty2.Text = frm.FindName
            cmdCnty2.Focus()
        End If
    End Sub

    Private Sub cmdCnty3_Click(sender As Object, e As EventArgs) Handles cmdCnty3.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Country"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxCnty3.Text = frm.FindId
            LbCnty3.Text = frm.FindName
            cmdCnty3.Focus()
        End If
    End Sub

    Private Sub CmdFndBankAc_Click(sender As Object, e As EventArgs) Handles CmdFndBankAc.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Bank"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxBankAc.Text = frm.FindId
            LbBankAc.Text = frm.FindName
            CmdFndBankAc.Focus()
        End If
    End Sub

    Private Sub CmdFndRela_Click(sender As Object, e As EventArgs) Handles CmdFndRela.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Relation"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxRelation.Text = frm.FindId
            LbRelation.Text = frm.FindName
            CmdFndRela.Focus()
        End If
    End Sub

    Private Sub CmdDocType_Click(sender As Object, e As EventArgs) Handles CmdDocType.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Doctype"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxDocType.Text = frm.FindId
            LbDocType.Text = frm.FindName
            CmdDocType.Focus()
        End If
    End Sub

    Private Sub OpGrpNo_CheckedChanged(sender As Object, e As EventArgs) Handles OpGrpNo.CheckedChanged
        If OpGrpNo.Checked = True Then
            CmdFind.Enabled = False
            LbParentName.Text = ""
            TxParent.Text = ""
        Else
            CmdFind.Enabled = True
        End If
    End Sub

    Private Sub ChkMail_CheckedChanged(sender As Object, e As EventArgs) Handles ChkMail.CheckedChanged
        If ChkMail.Checked = True Then
            txtLineID1.ReadOnly = False
            TxFB1.ReadOnly = False
            TxIg1.ReadOnly = False
            TxEmail1.ReadOnly = False
            TxtCCMail1.ReadOnly = False
        Else
            txtLineID1.ReadOnly = True
            TxFB1.ReadOnly = True
            TxIg1.ReadOnly = True
            TxEmail1.ReadOnly = True
            TxtCCMail1.ReadOnly = True
        End If
    End Sub

    Private Function GetParent(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mCustomer where Cust_Code ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("Cust_Name")
        End If
        dtName.Dispose()
        Return cName
    End Function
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
    Private Function InvParty(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from BOT_Classification where CL_ID ='" & asCode & "' "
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
    Private Function Docutype(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mDocument where DocID ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("DocName")
        End If
        dtName.Dispose()
        Return cName
    End Function
    Private Function GetOccu(asCode As String) As String
        Dim dtName As New DataTable
        Dim cName As String = ""
        cSql = "Select * from mOccupation where Occu_Code ='" & asCode & "' "
        dtName = GetExecuteDataTable1(cSql)
        If dtName.Rows.Count > 0 Then
            cName = dtName.Rows(0).Item("Occu_Desc")
        End If
        dtName.Dispose()
        Return cName
    End Function
    Private Sub TxCustcode_LostFocus(sender As Object, e As EventArgs) Handles TxCustcode.LostFocus
        LoadCustomer(TxCustcode.Text)
    End Sub

    Public Function ChkNull(str As String)
        If IsDBNull(str) Then
            Return ""
        Else : Return str
        End If
    End Function
    Private Sub CmdFndCust_Click(sender As Object, e As EventArgs) Handles CmdFndCust.Click
        Dim frmFind As New frmFindCIF
        frmFind.FindId = FindId
        Dim result As DialogResult = frmFind.ShowDialog()
        If result = DialogResult.OK Then
            TxCustParty.Text = frmFind.FindId
            TxCustPname.Text = frmFind.FindName
            TxCustPLname.Text = frmFind.FindLastName
            TxIdCard.Text = frmFind.FindIDCard
        End If
        cSql = "Select * from mCustomer a inner join mTitle b on a.Cust_Title =b.Title_Code   " _
                & "where Cust_Code ='" & TxCustParty.Text & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then

            CmdPartyTitle.SelectedValue = dt1.Rows(0).Item("Title_Code")

            ChkAuth.Checked = False
            ChkExecu.Checked = False
            ChkTrue.Checked = False
            ChkShare.Checked = False
            TxSharedper.Text = ""

        End If
        dt1.Dispose()
        TxCustParty.Focus()



    End Sub

    Private Sub CmdInsertGrid2_Click(sender As Object, e As EventArgs) Handles CmdInsertGrid2.Click
        Dim cAuth As String = ""
        Dim cTrue As String = ""
        Dim cExec As String = ""
        Dim cShare As String = ""
        Dim cTit1 As String = ""

        cTit1 = CmdPartyTitle.SelectedValue

        If ChkShare.Checked = True Then
            If TxSharedper.Text = "" Then
                MsgBox("Please Insert Sharedper", MsgBoxStyle.Information)
                TxSharedper.Focus()
                Exit Sub
            End If
        End If
        If ChkAuth.Checked = True Then
            If txtASeq.Text = "" Then
                MsgBox("Please Insert the SeqNo.", MsgBoxStyle.Information)
                txtASeq.Focus()
                Exit Sub
            End If
        End If
        'If Val(r.Text) = 0 Then
        '    MsgBox("กรุณาระบุ จำนวนหุ้นทั้งหมด", MsgBoxStyle.Information)
        '    TxTotal.Focus()
        '    Exit Sub
        'End If
        'If MaskBookdate.Checked = False Then
        '    MsgBox("กรุณาระบุ คัดจากสมุดทะเบียนหุ้น I วันที่", MsgBoxStyle.Information)
        '    MaskBookdate.Focus()
        '    Exit Sub
        'End If

        If (TxCustParty.Text) = "" Then
            MsgBox("Please Select Customer Code", MsgBoxStyle.Information)
            CmdFndCust.Focus()
            Exit Sub
        End If
        If ChkShare.Checked = True Then
            If Val(TxSharedper.Text) = 0 Then
                MsgBox("Please Insert Shareholder(%)", MsgBoxStyle.Information)
                TxSharedper.Focus()
                Exit Sub
            End If
        End If
        If ChkAuth.Checked = True Then
            cAuth = "Y"
        Else
            cAuth = "N"
        End If

        If ChkTrue.Checked = True Then
            cTrue = "Y"
        Else
            cTrue = "N"
        End If

        If ChkExecu.Checked = True Then
            cExec = "Y"
        Else
            cExec = "N"
        End If

        If ChkShare.Checked = True Then
            cShare = "Y"
        Else
            cShare = "N"
        End If

        Dim cUBO As Boolean

        With dgvParty
            For i As Integer = 0 To .Rows.Count() - 1
                If ChkTrue.Checked = True Then
                    If .Rows(i).Cells(6).Value = "Y" And .Rows(i).Cells(0).Value <> TxCustParty.Text Then
                        cUBO = True
                        Exit For
                    Else
                        cUBO = False
                    End If
                End If
            Next i

        End With
        If cUBO = True Then
            MsgBox("Please Do Not Insert UBO More Than 1 Person", MsgBoxStyle.Information)
            ChkTrue.Focus()

            ChkTrue.Checked = False

            Exit Sub

        End If

        With dgvParty
            For i As Integer = 0 To .Rows.Count() - 1


                If .Rows(i).Cells(1).Value = TxIdCard.Text Then
                    .Rows.RemoveAt(i)
                    Exit For
                End If

            Next i

            .Rows.Add(TxCustParty.Text, TxIdCard.Text, CmdPartyTitle.Text, TxCustPname.Text, TxCustPLname.Text, cAuth, cTrue, cExec, cShare, TxSharedper.Text, cTit1, txtASeq.Text)
        End With

        txtASeq.Text = ""
        TxCustParty.Text = ""
        TxIdCard.Text = ""
        CmdPartyTitle.Text = ""
        TxCustPname.Text = ""
        TxCustPLname.Text = ""
        TxSharedper.Text = ""
        ChkAuth.Checked = False
        ChkTrue.Checked = False
        ChkExecu.Checked = False
        ChkShare.Checked = False
    End Sub

    Private Sub dgvParty_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvParty.CellMouseClick
        If dgvParty.Rows.Count = 0 Then
            Exit Sub
        End If
        With dgvParty.CurrentRow
            TxCustParty.Text = .Cells(0).Value.ToString
            TxIdCard.Text = .Cells(1).Value.ToString
            CmdPartyTitle.Text = .Cells(2).Value.ToString
            TxCustPname.Text = .Cells(3).Value.ToString
            TxCustPLname.Text = .Cells(4).Value.ToString
            If IsDBNull(.Cells(11).Value) Then
                txtASeq.Text = ""
            Else
                txtASeq.Text = .Cells(11).Value.ToString
            End If

            If .Cells(5).Value.ToString = "Y" Then
                ChkAuth.Checked = True
            Else
                ChkAuth.Checked = False
            End If
            If .Cells(6).Value.ToString = "Y" Then
                ChkTrue.Checked = True
            Else
                ChkTrue.Checked = False
            End If
            If .Cells(7).Value.ToString = "Y" Then
                ChkExecu.Checked = True
            Else
                ChkExecu.Checked = False
            End If
            If .Cells(8).Value.ToString = "Y" Then
                ChkShare.Checked = True
            Else
                ChkShare.Checked = False
            End If
            TxSharedper.Text = .Cells(9).Value.ToString
            CmdPartyTitle.SelectedValue = .Cells(10).Value.ToString

            'เช็คค่าซ้ำ
            'For i As Integer = 0 To ListView1.Items.Count - 1
            '    If tid.Text = ListView1.Items(i).SubItems(1).Text Then
            '        'tb_u.Text = ListView1.Items(i).SubItems(10).Text

            '    End If
            'Next


        End With
    End Sub

    Private Sub cmdDelAcc2_Click(sender As Object, e As EventArgs) Handles cmdDelAcc2.Click
        With dgvParty
            If .SelectedRows.Count > 0 Then
                If MsgBox("Confirm Delete", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
                    For i As Integer = .SelectedRows.Count - 1 To 0 Step -1
                        .Rows.RemoveAt(.SelectedRows(i).Index)

                    Next i
                End If
            Else
                MsgBox("Select the data to delete first!", MsgBoxStyle.Information)
            End If
            TxCustParty.Text = ""
            TxIdCard.Text = ""
            CmdPartyTitle.Text = ""
            TxCustPname.Text = ""
            TxCustPLname.Text = ""
            TxSharedper.Text = ""
            ChkAuth.Checked = False
            ChkTrue.Checked = False
            ChkExecu.Checked = False
            ChkShare.Checked = False

        End With
    End Sub

    Private Sub ChkPerson_CheckedChanged(sender As Object, e As EventArgs) Handles ChkPerson.CheckedChanged
        If ChkPerson.Checked = True Then
            cleardgv2()

            btnChkIDCard.Enabled = True
            TabPage5.Enabled = True
            btnPicture.Enabled = True
            BtnID.Enabled = True
            TxTotal.Enabled = False
            MaskBookdate.Enabled = False
            MaskIssue.Enabled = False
            TxRegCap.Enabled = False
            Panel11.Enabled = False

            Panel11.Enabled = False
            TxIdCard.Enabled = False
            TxCustParty.Enabled = False
            CmdFndCust.Enabled = False
            CmdPartyTitle.Enabled = False
            TxCustPname.Enabled = False
            TxCustPLname.Enabled = False
            TxSharedper.Enabled = False
            ChkAuth.Enabled = False
            ChkExecu.Enabled = False
            ChkShare.Enabled = False
            ChkTrue.Enabled = False
            CmdInsertGrid2.Enabled = False
            cmdDelAcc2.Enabled = False
            dgvParty.Enabled = False
            CmdEvent.Enabled = False
            TxInvParty.Text = "176001"
            FindCustBOT()
            TxDocType.Text = "324001"
            Call FindDocType()


        End If

        'If ChkPerson.Checked = True Then
        '    OpGrpNo.Checked = True
        '    OpGrpYes.Enabled = False
        'Else
        '    OpGrpYes.Enabled = True
        'End If
    End Sub

    Private Sub FrmMCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("th-TH")
        System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture


        If cUserLevel = "U" Then btnDel.Enabled = False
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
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
           & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbAProv2.DataSource = ds1.Tables(0)
        CmbAProv2.ValueMember = cFieldID
        CmbAProv2.DisplayMember = cFieldName
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
           & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbAProv3.DataSource = ds1.Tables(0)
        CmbAProv3.ValueMember = cFieldID
        CmbAProv3.DisplayMember = cFieldName
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
           & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbAProv4.DataSource = ds1.Tables(0)
        CmbAProv4.ValueMember = cFieldID
        CmbAProv4.DisplayMember = cFieldName

        Dim cDBTable2 As String = "mAoOfficer"
        Dim cFieldID2 As String = "AoCode"
        Dim cFieldName2 As String = "AoName"
        cSql = "select 0,'' " & cFieldID2 & " ,'' " & cFieldName2 & " Union " _
            & "Select 1," & cFieldID2 & "," & cFieldName2 & " from " & cDBTable2
        ds1 = GetExecuteDataSet(cSql)
        CmbAO.DataSource = ds1.Tables(0)
        CmbAO.ValueMember = cFieldID2
        CmbAO.DisplayMember = cFieldName2
        ds1.Dispose()

        Dim cDBTable3 As String = "mLoOfficer"
        Dim cFieldID3 As String = "LoCode"
        Dim cFieldName3 As String = "LoName"
        cSql = "select 0,'' " & cFieldID3 & " ,'' " & cFieldName3 & " Union " _
            & "Select 1," & cFieldID3 & "," & cFieldName3 & " from " & cDBTable3
        ds1 = GetExecuteDataSet(cSql)
        CmbLO.DataSource = ds1.Tables(0)
        CmbLO.ValueMember = cFieldID3
        CmbLO.DisplayMember = cFieldName3
        ds1.Dispose()

        If cUserGroup = "D" Then
            rbLoan.Enabled = False
            rbInternal.Enabled = False
        ElseIf cUserGroup = "L" Then
            rbDep.Enabled = False
        End If

        dt1.Dispose()
        GetTitle()
        GetTitle2()
        GetTitle3()
        GetTitle4()
        GetTitle5()
        GetTitle6()
        GetTitle7()
        GetEngTitle()
        ClsDTP(MaskEntry)
        ClsDTP(MaskRegist)
        ClsDTP(MaskRegDay)
        ClsDTP(MaskExpday)
        ClsDTP(MaskLastRe)
        ClsDTP(MaskNextRe)
        ClsDTP(MaskBirth1)
        ClsDTP(MaskBirth2)
        ClsDTP(MaskBirth3)
        ClsDTP(MaskBirth4)
        ClsDTP(MaskStartdate)
        ClsDTP(MaskBookdate)
        ClsDTP(MaskIssue)

        TxNation.Text = "TH"
        LbNation.Text = "THAILAND"

        TxCnty1.Text = "TH"
        LbCnty1.Text = "THAILAND"

        TxCnty2.Text = "TH"
        LbCnty2.Text = "THAILAND"

        TxCnty3.Text = "TH"
        LbCnty3.Text = "THAILAND"

        TxRace.Text = "ไทย"

        CmdFind.Enabled = False

        Dim yearTH As Integer = MaskEntry.Value.Year
        Dim yTH As String = ""
        MaskEntry.Format = DateTimePickerFormat.Custom
        If yearTH < 2500 Then
            yearTH = MaskEntry.Value.Year + 543
        End If
        yTH = "dd/MM/" & yearTH & ""
        MaskEntry.CustomFormat = yTH

        MaskEntry.Value = Date.Now



    End Sub

    Private Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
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

    Private Sub MaskLastRe_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskLastRe.MouseDown
        If MaskLastRe.Checked = False Then
            ClsDTP(MaskLastRe)
            ClsDTP(MaskNextRe)
        End If
    End Sub

    Private Sub MaskLastRe_ValueChanged(sender As Object, e As EventArgs) Handles MaskLastRe.ValueChanged
        If MaskLastRe.Checked = False Then
            MaskLastRe.CustomFormat = " "
            MaskLastRe.Format = DateTimePickerFormat.Custom

            MaskNextRe.Checked = False
            MaskNextRe.CustomFormat = " "
            MaskNextRe.Format = DateTimePickerFormat.Custom

        Else
            Dim yearTH As Integer = MaskLastRe.Value.Year
            Dim yTH As String = ""
            MaskLastRe.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskLastRe.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskLastRe.CustomFormat = yTH
            '=========================

            yearTH = 0
            yTH = ""
            Dim NewDate As String = ""
            Dim NewDate2 As Date
            If rbStat1.Checked = True Then
                NewDate = DateAdd(DateInterval.Year, 4, MaskLastRe.Value).ToString("dd-MM-yyyy", engDateFormat)
                NewDate2 = DateAdd(DateInterval.Year, 4, MaskLastRe.Value)
            ElseIf rbStat2.Checked = True Then
                NewDate = DateAdd(DateInterval.Year, 2, MaskLastRe.Value).ToString("dd-MM-yyyy", engDateFormat)
                NewDate2 = DateAdd(DateInterval.Year, 2, MaskLastRe.Value)
            ElseIf rbStat3.Checked = True Then
                NewDate = DateAdd(DateInterval.Year, 1, MaskLastRe.Value).ToString("dd-MM-yyyy", engDateFormat)
                NewDate2 = DateAdd(DateInterval.Year, 1, MaskLastRe.Value)
            Else
                Exit Sub
            End If

            MaskNextRe.Format = DateTimePickerFormat.Custom
            yearTH = Mid(NewDate, 7, 4)
            If yearTH < 2500 Then
                yearTH = MaskNextRe.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskNextRe.CustomFormat = yTH
            MaskNextRe.Value = NewDate2
            MaskNextRe.Checked = True
        End If
    End Sub
    Private Sub MaskNextRe_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskNextRe.MouseDown
        If MaskNextRe.Checked = False Then ClsDTP(MaskNextRe)
    End Sub

    Private Sub MaskNextRe_ValueChanged(sender As Object, e As EventArgs) Handles MaskNextRe.ValueChanged
        If MaskNextRe.Checked = False Then
            MaskNextRe.CustomFormat = " "
            MaskNextRe.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskNextRe.Value.Year
            Dim yTH As String = ""
            MaskNextRe.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskNextRe.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskNextRe.CustomFormat = yTH
            If MaskLastRe.Checked = True Then
                Dim NewDate As String = ""
                Dim NewDate2 As Date
                If rbStat1.Checked = True Then
                    NewDate = DateAdd(DateInterval.Year, 4, MaskLastRe.Value).ToString("dd-MM-yyyy", engDateFormat)
                    NewDate2 = DateAdd(DateInterval.Year, 4, MaskLastRe.Value)
                ElseIf rbStat2.Checked = True Then
                    NewDate = DateAdd(DateInterval.Year, 2, MaskLastRe.Value).ToString("dd-MM-yyyy", engDateFormat)
                    NewDate2 = DateAdd(DateInterval.Year, 2, MaskLastRe.Value)
                ElseIf rbStat3.Checked = True Then
                    NewDate = DateAdd(DateInterval.Year, 1, MaskLastRe.Value).ToString("dd-MM-yyyy", engDateFormat)
                    NewDate2 = DateAdd(DateInterval.Year, 1, MaskLastRe.Value)
                Else
                    Exit Sub
                End If
                MaskNextRe.Value = NewDate2
            End If

        End If
    End Sub
    Private Sub MaskBirth1_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskBirth1.MouseDown
        If MaskBirth1.Checked = False Then ClsDTP(MaskBirth1)
    End Sub

    Private Sub MaskBirth1_ValueChanged(sender As Object, e As EventArgs) Handles MaskBirth1.ValueChanged
        If MaskBirth1.Checked = False Then
            MaskBirth1.CustomFormat = " "
            MaskBirth1.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskBirth1.Value.Year
            Dim yTH As String = ""
            MaskBirth1.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskBirth1.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskBirth1.CustomFormat = yTH
        End If
    End Sub
    Private Sub MaskBirth2_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskBirth2.MouseDown
        If MaskBirth2.Checked = False Then ClsDTP(MaskBirth2)
    End Sub

    Private Sub MaskBirth2_ValueChanged(sender As Object, e As EventArgs) Handles MaskBirth2.ValueChanged
        If MaskBirth2.Checked = False Then
            MaskBirth2.CustomFormat = " "
            MaskBirth2.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskBirth2.Value.Year
            Dim yTH As String = ""
            MaskBirth2.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskBirth2.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskBirth2.CustomFormat = yTH
        End If
    End Sub
    Private Sub MaskBirth3_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskBirth3.MouseDown
        If MaskBirth3.Checked = False Then ClsDTP(MaskBirth3)
    End Sub

    Private Sub MaskBirth3_ValueChanged(sender As Object, e As EventArgs) Handles MaskBirth3.ValueChanged
        If MaskBirth3.Checked = False Then
            MaskBirth3.CustomFormat = " "
            MaskBirth3.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskBirth3.Value.Year
            Dim yTH As String = ""
            MaskBirth3.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskBirth3.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskBirth3.CustomFormat = yTH
        End If
    End Sub
    Private Sub MaskBirth4_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskBirth4.MouseDown
        If MaskBirth4.Checked = False Then ClsDTP(MaskBirth4)
    End Sub

    Private Sub MaskBirth4_ValueChanged(sender As Object, e As EventArgs) Handles MaskBirth4.ValueChanged
        If MaskBirth4.Checked = False Then
            MaskBirth4.CustomFormat = " "
            MaskBirth4.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskBirth4.Value.Year
            Dim yTH As String = ""
            MaskBirth4.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskBirth4.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskBirth4.CustomFormat = yTH
        End If
    End Sub
    Private Sub MaskStartdate_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskStartdate.MouseDown
        If MaskStartdate.Checked = False Then ClsDTP(MaskStartdate)
    End Sub

    Private Sub MaskStartdate_ValueChanged(sender As Object, e As EventArgs) Handles MaskStartdate.ValueChanged
        If MaskStartdate.Checked = False Then
            MaskStartdate.CustomFormat = " "
            MaskStartdate.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskStartdate.Value.Year
            Dim yTH As String = ""
            MaskStartdate.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskStartdate.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskStartdate.CustomFormat = yTH
        End If
    End Sub
    Private Sub MaskIssue_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskIssue.MouseDown
        If MaskIssue.Checked = False Then ClsDTP(MaskIssue)
    End Sub

    Private Sub MaskIssue_ValueChanged(sender As Object, e As EventArgs) Handles MaskIssue.ValueChanged
        If MaskIssue.Checked = False Then
            MaskIssue.CustomFormat = " "
            MaskIssue.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskIssue.Value.Year
            Dim yTH As String = ""
            MaskIssue.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskIssue.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskIssue.CustomFormat = yTH
        End If
    End Sub
    Private Sub MaskBookdate_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskBookdate.MouseDown
        If MaskBookdate.Checked = False Then ClsDTP(MaskBookdate)
    End Sub

    Private Sub MaskBookdate_ValueChanged(sender As Object, e As EventArgs) Handles MaskBookdate.ValueChanged
        If MaskBookdate.Checked = False Then
            MaskBookdate.CustomFormat = " "
            MaskBookdate.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskBookdate.Value.Year
            Dim yTH As String = ""
            MaskBookdate.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskBookdate.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskBookdate.CustomFormat = yTH
        End If
    End Sub

    Function ChkNumericKey(AsciiKey As Integer) As Boolean

        Select Case AsciiKey
            Case 48 To 57 ' key โค๊ด ของตัวเลขจะอยู่ระหว่าง48-57ครับ 48คือเลข0 57คือเลข9ตามลำดับ
                Return False
            Case 8, 13 ' ปุ่ม Backspace = 8,ปุ่ม Enter = 13, ปุ่ม . = 46
                Return False
            Case Else
                Return True
        End Select

    End Function
    Function ChkNumericKeyFloat(AsciiKey As Integer) As Boolean


        Select Case AsciiKey
            Case 48 To 57 ' key โค๊ด ของตัวเลขจะอยู่ระหว่าง48-57ครับ 48คือเลข0 57คือเลข9ตามลำดับ
                Return False
            Case 8, 13, 46 ' ปุ่ม Backspace = 8,ปุ่ม Enter = 13, ปุ่ม . = 46
                Return False
            Case Else
                Return True
        End Select

    End Function
    Private Sub TxSharedper_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TxSharedper.KeyPress
        If ChkNumericKeyFloat(Asc(e.KeyChar)) = True Then
            e.Handled = True
        End If
        If (TxSharedper.Text.IndexOf(".") >= 0 And e.KeyChar = ".") Then e.Handled = True
    End Sub



    Private Sub TxSpId_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxSpId.KeyPress
        If ChkNumericKey(Asc(e.KeyChar)) = True Then
            e.Handled = True
            'MessageBox.Show("Please Input Data As Numeric.", "Input Error", 0, MessageBoxIcon.Exclamation)
            'TxSpId.Clear()
            'TxSpId.Focus()
            'Exit Sub
        End If
    End Sub

    Private Sub TxChildID1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxChildID1.KeyPress
        If ChkNumericKey(Asc(e.KeyChar)) = True Then
            e.Handled = True

        End If
    End Sub
    Private Sub TxChildID2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxChildID2.KeyPress
        If ChkNumericKey(Asc(e.KeyChar)) = True Then
            e.Handled = True

        End If
    End Sub
    Private Sub TxChildID3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxChildID3.KeyPress
        If ChkNumericKey(Asc(e.KeyChar)) = True Then
            e.Handled = True

        End If
    End Sub
    Private Sub TxChildID4_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxChildID4.KeyPress
        If ChkNumericKey(Asc(e.KeyChar)) = True Then
            e.Handled = True

        End If
    End Sub


    Private Sub TxTotal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxTotal.KeyPress
        If ChkNumericKey(Asc(e.KeyChar)) = True Then
            e.Handled = True

            Exit Sub
        End If
    End Sub



    Private Sub TxAccode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxAccode.KeyPress
        If ChkNumericKey(Asc(e.KeyChar)) = True Then
            e.Handled = True

        End If
    End Sub


    Private Sub OpYes_CheckedChanged(sender As Object, e As EventArgs) Handles OpYes.CheckedChanged
        If OpYes.Checked = True Then
            CmdFndRela.Enabled = False
            TxRelation.Text = ""
            LbRelation.Text = ""
        Else
            CmdFndRela.Enabled = True
        End If
    End Sub
    Private Sub ClearPersonal()
        TxOccu.Text = ""
        LbOccu.Text = ""
        TxPosition.Text = ""
        MaskStartdate.Text = ""
        CmbGender.SelectedIndex = -1
        TxCom.Text = ""
        TxOffAddr.Text = ""
        TxOffRoad.Text = ""
        CmbAProv4.SelectedIndex = -1
        cmbAum4.SelectedIndex = -1
        cmbTum4.SelectedIndex = -1
        TxPos4.Text = ""
        TxTel2.Text = ""
        TxMob2.Text = ""
        txtPicName.Text = ""
        txtShPicName.Text = ""
        PictureBox1.Image = Nothing
        rbSing.Checked = False
        rbMarr.Checked = False
        rbDivor.Checked = False
        CmbSpTitle.SelectedIndex = -1
        TxSpFname.Text = ""
        TxSpLname.Text = ""
        TxSpId.Text = ""
        CmbCTitle1.SelectedIndex = -1
        CmbCTitle2.SelectedIndex = -1
        CmbCTitle3.SelectedIndex = -1
        CmbCTitle4.SelectedIndex = -1
        TxChildFn1.Text = ""
        TxChildFn2.Text = ""
        TxChildFn3.Text = ""
        TxChildFn4.Text = ""
        TxChildLn1.Text = ""
        TxChildLn2.Text = ""
        TxChildLn3.Text = ""
        TxChildLn4.Text = ""
        TxChildID1.Text = ""
        TxChildID2.Text = ""
        TxChildID3.Text = ""
        TxChildID4.Text = ""
        MaskBirth1.Text = ""
        MaskBirth2.Text = ""
        MaskBirth3.Text = ""
        MaskBirth4.Text = ""

    End Sub

    Private Sub rbCorp_CheckedChanged(sender As Object, e As EventArgs) Handles rbCorp.CheckedChanged
        If rbCorp.Checked = True Then
            TxTLastname.ReadOnly = True

            btnChkIDCard.Enabled = False
            btnPicture.Enabled = False
            BtnID.Enabled = False
            TxTLastname.Text = ""
            TxTotal.Enabled = True
            MaskIssue.Enabled = True
            MaskBookdate.Enabled = True
            TxRegCap.Enabled = True
            TxIdCard.Enabled = True
            Panel11.Enabled = True
            TxCustParty.Enabled = True
            CmdFndCust.Enabled = True
            CmdPartyTitle.Enabled = True
            TxCustPname.Enabled = True
            TxCustPLname.Enabled = True
            TxSharedper.Enabled = True
            ChkAuth.Enabled = True
            ChkExecu.Enabled = True
            ChkShare.Enabled = True
            ChkTrue.Enabled = True
            CmdInsertGrid2.Enabled = True
            cmdDelAcc2.Enabled = True
            dgvParty.Enabled = True
            CmdEvent.Enabled = True
            TxInvParty.Text = ""
            LbINVParty.Text = ""
            TxDocType.Text = ""
            LbDocType.Text = ""
            TabPage5.Enabled = False

            ClearPersonal()
        Else
            TxTLastname.ReadOnly = False

        End If

    End Sub

    Public Sub LoadCustomer(as_Code As String)
        Dim dtc As New DataTable
        Dim branchname4 As String = ""
        Dim parentname As String = ""
        Dim Gcusttype As String = ""
        Dim Gbustype As String = ""
        Dim Gnationname As String = ""
        Dim Gdocutype As String = ""
        Dim Gcnty1 As String = ""
        Dim Gcnty2 As String = ""
        Dim Gcnty3 As String = ""
        Dim Ginvparty As String = ""
        Dim Goccu As String = ""


        TxCustcode.Text = as_Code
        If TxCustcode.Text <> "" Then
            rbCorp.Enabled = False
            rbFamG.Enabled = False
            ChkPerson.Enabled = False
        End If
        cSql = "select * from mCustomer Where Cust_Code='" & Trim(TxCustcode.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            Dim i As Integer = 0
            If IsDBNull(dtc.Rows(0).Item("Cust_Addr_SameReg2")) Then
                ChkAddr2.Checked = False
                PanelAddr2.Enabled = True
            ElseIf dtc.Rows(0).Item("Cust_Addr_SameReg2") = "Y" Then
                ChkAddr2.Checked = True
                PanelAddr2.Enabled = False
            ElseIf dtc.Rows(0).Item("Cust_Addr_SameReg2") = "N" Then
                ChkAddr2.Checked = False
                PanelAddr2.Enabled = True
            End If

            If IsDBNull(dtc.Rows(0).Item("Cust_Addr_SameReg3")) Then
                ChkAddr3.Checked = False
                PanelAddr3.Enabled = True
            ElseIf dtc.Rows(0).Item("Cust_Addr_SameReg3") = "Y" Then
                ChkAddr3.Checked = True
                PanelAddr3.Enabled = False
            ElseIf dtc.Rows(0).Item("Cust_Addr_SameReg3") = "N" Then
                ChkAddr3.Checked = False
                PanelAddr3.Enabled = True
            End If

            If IsDBNull(dtc.Rows(i).Item("Cust_Bran")) Then
                branchname4 = ""
            Else
                branchname4 = GetBranchName(dtc.Rows(i).Item("Cust_Bran"))
            End If
            If IsDBNull(dtc.Rows(i).Item("Cust_Parent")) Then
                parentname = ""
            Else
                parentname = GetParent(dtc.Rows(i).Item("Cust_Parent"))
            End If
            If IsDBNull(dtc.Rows(i).Item("Cust_invParty")) Then
                Ginvparty = ""
            Else
                Ginvparty = InvParty(dtc.Rows(i).Item("Cust_invParty"))
            End If
            If IsDBNull(dtc.Rows(i).Item("Cust_CsType")) Then
                Gcusttype = ""
            Else
                Gcusttype = GetcType(dtc.Rows(i).Item("Cust_CsType"))
            End If
            If IsDBNull(dtc.Rows(i).Item("Cust_BuType")) Then
                Gbustype = ""
            Else
                Gbustype = Bustype(dtc.Rows(i).Item("Cust_BuType"))
            End If
            If IsDBNull(dtc.Rows(i).Item("Cust_Nation")) Then
                Gnationname = ""
            Else
                Gnationname = NationName(dtc.Rows(i).Item("Cust_Nation"))
            End If
            If IsDBNull(dtc.Rows(i).Item("Cust_DocType")) Then
                Gdocutype = ""
            Else
                Gdocutype = Docutype(dtc.Rows(i).Item("Cust_DocType"))
            End If
            If IsDBNull(dtc.Rows(i).Item("Cust_Add1_Cnty")) Then
                Gcnty1 = ""
            Else
                Gcnty1 = NationName(dtc.Rows(i).Item("Cust_Add1_Cnty"))
            End If
            If IsDBNull(dtc.Rows(i).Item("Cust_Add2_Cnty")) Then
                Gcnty2 = ""
            Else
                Gcnty2 = NationName(dtc.Rows(i).Item("Cust_Add2_Cnty"))
            End If
            If IsDBNull(dtc.Rows(i).Item("Cust_Add3_Cnty")) Then
                Gcnty3 = ""
            Else
                Gcnty3 = NationName(dtc.Rows(i).Item("Cust_Add3_Cnty"))
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Type")) Then
                rbCorp.Checked = False
                ChkPerson.Checked = False
                rbFamG.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_Type") = "C" Then
                rbCorp.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Type") = "P" Then
                ChkPerson.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Type") = "F" Then
                rbFamG.Checked = True
            End If

            If IsDBNull(dtc.Rows(0).Item("Cust_Product")) Then
                rbDep.Checked = False
                rbLoan.Checked = False
                rbDepLoan.Checked = False
                rbInternal.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_Product") = "D" Then
                rbDep.Checked = True
                gbProduct.Enabled = False
            ElseIf dtc.Rows(0).Item("Cust_Product") = "L" Then
                rbLoan.Checked = True
                gbProduct.Enabled = False
            ElseIf dtc.Rows(0).Item("Cust_Product") = "B" Then
                rbDepLoan.Checked = True
                gbProduct.Enabled = False
            ElseIf dtc.Rows(0).Item("Cust_Product") = "X" Then
                rbInternal.Checked = True
                gbProduct.Enabled = False
            End If

            TxCCID.Text = ChkNull(dtc.Rows(0).Item("Cust_CCID").ToString)
            TxCIF.Text = ChkNull(dtc.Rows(0).Item("Cust_CIF").ToString)
            If IsDBNull(dtc.Rows(0).Item("Cust_Title")) Then
                CmbTTitle.SelectedIndex = -1
            Else
                CmbTTitle.SelectedValue = (dtc.Rows(0).Item("Cust_Title"))
            End If
            TxTCustname.Text = ChkNull(dtc.Rows(0).Item("Cust_Name").ToString)
            TxTLastname.Text = ChkNull(dtc.Rows(0).Item("Cust_LastName").ToString)

            If IsDBNull(dtc.Rows(0).Item("Cust_EngTitle")) Then
                CmbEnTitle.SelectedIndex = -1
            Else
                CmbEnTitle.SelectedValue = (dtc.Rows(0).Item("Cust_EngTitle"))
            End If
            TxTEnCustname.Text = ChkNull(dtc.Rows(0).Item("Cust_EngName").ToString)
            TxTEnLastname.Text = ChkNull(dtc.Rows(0).Item("Cust_EngLastName").ToString)


            TxBran.Text = ChkNull(dtc.Rows(0).Item("Cust_Bran").ToString)
            LbBran.Text = branchname4
            If IsDBNull(dtc.Rows(0).Item("Cust_Group")) Then
                OpGrpYes.Checked = False
                OpGrpNo.Checked = True
                TxParent.Text = ""
            ElseIf dtc.Rows(0).Item("Cust_Group") = "Y" Then
                OpGrpYes.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Group") = "N" Then
                OpGrpNo.Checked = True
                TxParent.Text = ""
            End If
            TxParent.Text = ChkNull(dtc.Rows(0).Item("Cust_Parent").ToString)
            LbParentName.Text = parentname
            If IsDBNull(dtc.Rows(0).Item("Cust_Size")) Then
                OptSize1.Checked = False
                OptSize2.Checked = False
                OptSize2.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_Size") = "S" Then
                OptSize1.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Size") = "M" Then
                OptSize2.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Size") = "L" Then
                OptSize3.Checked = True
            End If
            txtCredit.Text = ChkNull(dtc.Rows(0).Item("Cust_Rating").ToString)
            If IsDBNull(dtc.Rows(0).Item("Cust_Status")) Then
                OpAct.Checked = False
                OpNonAct.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_Status") = "A" Then
                OpAct.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Status") = "I" Then
                OpNonAct.Checked = True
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
            CmbAO.SelectedValue = ChkNull(dtc.Rows(0).Item("Cust_Ao").ToString)
            CmbLO.SelectedValue = ChkNull(dtc.Rows(0).Item("Cust_Lo").ToString)
            If Not IsDBNull(dtc.Rows(0).Item("Cust_EntDate")) Then
                MaskEntry.Checked = True
                MaskEntry.Value = dtc.Rows(0).Item("Cust_EntDate")
            Else

                ClsDTP(MaskEntry)
            End If
            TxInvParty.Text = ChkNull(dtc.Rows(0).Item("Cust_invParty").ToString)
            LbINVParty.Text = Ginvparty
            TxCustType.Text = ChkNull(dtc.Rows(0).Item("Cust_CsType").ToString)
            LbCustType.Text = Gcusttype
            TxBusType.Text = ChkNull(dtc.Rows(0).Item("Cust_BuType").ToString)
            LbBusType.Text = Gbustype
            If Gbustype = "" Then
                TxBusType.Text = ""
            End If
            TxNation.Text = ChkNull(dtc.Rows(0).Item("Cust_Nation").ToString)
            LbNation.Text = Gnationname
            TxRace.Text = ChkNull(dtc.Rows(0).Item("Cust_Race").ToString)
            TxDocType.Text = ChkNull(dtc.Rows(0).Item("Cust_DocType").ToString)
            LbDocType.Text = Gdocutype
            TxRegist.Text = ChkNull(dtc.Rows(0).Item("Cust_RegistID").ToString)
            TxIssue.Text = ChkNull(dtc.Rows(0).Item("Cust_Issue").ToString)
            TxPic.Text = ChkNull(dtc.Rows(0).Item("Cust_Picture").ToString)
            MaskLaserNo.Text = ChkNull(dtc.Rows(0).Item("Cust_LaserNo").ToString)
            If TxPic.Text = "" Then
                picIDCard.Image = Nothing
            Else
                Dim SavePic As String = ""
                SavePic = cPathPic & "\CIF\" & TxPic.Text
                If File.Exists(SavePic) Then
                    Dim fs As System.IO.FileStream
                    ' Specify a valid picture file path on your computer.
                    fs = New System.IO.FileStream(SavePic, IO.FileMode.Open, IO.FileAccess.Read)
                    picIDCard.Image = System.Drawing.Image.FromStream(fs)
                    fs.Close()
                End If
                '   picIDCard.Image = Image.FromFile(TxPic.Text)
            End If
            If Not IsDBNull(dtc.Rows(0).Item("Cust_BirthDate")) Then
                MaskRegist.Checked = True
                MaskRegist.Value = dtc.Rows(0).Item("Cust_BirthDate")
            Else
                ClsDTP(MaskRegist)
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
            TxContact.Text = ChkNull(dtc.Rows(0).Item("Cust_Contact").ToString)
            TxMobile.Text = ChkNull(dtc.Rows(0).Item("Cust_Cont_Mobile").ToString)
            TxEmail.Text = ChkNull(dtc.Rows(0).Item("Cust_Cont_Email").ToString)
            TxRemark.Text = ChkNull(dtc.Rows(0).Item("Cust_Remark").ToString)
            TxALine1.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Name").ToString)
            TxAddRoad1.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Road").ToString)
            If IsDBNull(dtc.Rows(0).Item("Cust_Add1_Province")) Then
                CmbAProv1.SelectedIndex = -1
            Else
                CmbAProv1.SelectedValue = (dtc.Rows(0).Item("Cust_Add1_Province"))
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Add1_Aumper")) Then
                cmbAum1.SelectedIndex = -1
            Else
                cmbAum1.SelectedValue = (dtc.Rows(0).Item("Cust_Add1_Aumper"))
            End If
            GetTambon()
            If IsDBNull(dtc.Rows(0).Item("Cust_Add1_Tambon")) Then
                cmbTum1.SelectedIndex = -1
            Else
                cmbTum1.SelectedValue = (dtc.Rows(0).Item("Cust_Add1_Tambon"))
            End If
            TxPos1.Text = IIf(IsDBNull(dtc.Rows(0).Item("Cust_Add1_PostCode")), "", dtc.Rows(0).Item("Cust_Add1_PostCode"))
            TxCnty1.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Cnty").ToString)
            LbCnty1.Text = Gcnty1
            TxATelno1.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Telno").ToString)
            TxAMobno1.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Mobile").ToString)
            If IsDBNull(dtc.Rows(0).Item("Cust_Add1_Online")) Then
                ChkMail.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_Add1_Online") = "Y" Then
                ChkMail.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Add1_Online") = "N" Then
                ChkMail.Checked = False
            End If
            txtLineID1.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Line").ToString)
            TxFB1.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Facebook").ToString)
            TxIg1.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Instragram").ToString)
            TxEmail1.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Email").ToString)
            TxtCCMail1.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_CCEmail").ToString)
            TxALine2.Text = ChkNull(dtc.Rows(0).Item("Cust_Add2_Name").ToString)
            TxAddType2.Text = ChkNull(dtc.Rows(0).Item("Cust_Add2_Type").ToString)
            TxAddRoad2.Text = ChkNull(dtc.Rows(0).Item("Cust_Add2_Road").ToString)
            If IsDBNull(dtc.Rows(0).Item("Cust_Add2_Province")) Then
                CmbAProv2.SelectedIndex = -1
            Else
                CmbAProv2.SelectedValue = (dtc.Rows(0).Item("Cust_Add2_Province"))
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Add2_Aumper")) Then
                cmbAum2.SelectedIndex = -1
            Else
                cmbAum2.SelectedValue = (dtc.Rows(0).Item("Cust_Add2_Aumper"))
            End If
            GetTambon2()
            If IsDBNull(dtc.Rows(0).Item("Cust_Add2_Tambon")) Then
                cmbTum2.SelectedIndex = -1
            Else
                cmbTum2.SelectedValue = (dtc.Rows(0).Item("Cust_Add2_Tambon"))
            End If
            TxPos2.Text = IIf(IsDBNull(dtc.Rows(0).Item("Cust_Add2_PostCode")), "", dtc.Rows(0).Item("Cust_Add2_PostCode"))
            TxCnty2.Text = ChkNull(dtc.Rows(0).Item("Cust_Add2_Cnty").ToString)
            LbCnty2.Text = Gcnty2
            TxATelno2.Text = ChkNull(dtc.Rows(0).Item("Cust_Add2_Telno").ToString)
            TxAMobno2.Text = ChkNull(dtc.Rows(0).Item("Cust_Add2_Mobile").ToString)
            TxALine3.Text = ChkNull(dtc.Rows(0).Item("Cust_Add3_Name").ToString)
            TxAddType3.Text = ChkNull(dtc.Rows(0).Item("Cust_Add3_Type").ToString)
            TxAddRoad3.Text = ChkNull(dtc.Rows(0).Item("Cust_Add3_Road").ToString)
            If IsDBNull(dtc.Rows(0).Item("Cust_Add3_Province")) Then
                CmbAProv3.SelectedIndex = -1
            Else
                CmbAProv3.SelectedValue = (dtc.Rows(0).Item("Cust_Add3_Province"))
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Add3_Aumper")) Then
                cmbAum3.SelectedIndex = -1
            Else
                cmbAum3.SelectedValue = (dtc.Rows(0).Item("Cust_Add3_Aumper"))
            End If
            GetTambon3()
            If IsDBNull(dtc.Rows(0).Item("Cust_Add3_Tambon")) Then
                cmbTum3.SelectedIndex = -1
            Else
                cmbTum3.SelectedValue = (dtc.Rows(0).Item("Cust_Add3_Tambon"))
            End If
            TxPos3.Text = IIf(IsDBNull(dtc.Rows(0).Item("Cust_Add3_PostCode")), "", dtc.Rows(0).Item("Cust_Add3_PostCode"))
            TxCnty3.Text = ChkNull(dtc.Rows(0).Item("Cust_Add3_Cnty").ToString)
            LbCnty3.Text = Gcnty3
            TxATelno3.Text = ChkNull(dtc.Rows(0).Item("Cust_Add3_Telno").ToString)
            TxAMobno3.Text = ChkNull(dtc.Rows(0).Item("Cust_Add3_Mobile").ToString)
            ShowDataAccount()
            TxTotal.Text = ChkNull(dtc.Rows(0).Item("Cust_Party_Total").ToString)
            If Not IsDBNull(dtc.Rows(0).Item("Cust_Party_BookDate")) Then
                MaskBookdate.Checked = True
                MaskBookdate.Value = dtc.Rows(0).Item("Cust_Party_BookDate")
            Else
                ClsDTP(MaskBookdate)
            End If
            If Not IsDBNull(dtc.Rows(0).Item("Cust_IssueDate")) Then
                MaskIssue.Checked = True
                MaskIssue.Value = dtc.Rows(0).Item("Cust_IssueDate")
            Else
                ClsDTP(MaskIssue)
            End If
            TxRegCap.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("RegCapital").ToString))
            txtBldg.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Building").ToString)
            txtRoomNo.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_RoomNo").ToString)
            txtFloor.Text = ChkNull(dtc.Rows(0).Item("Cust__Add1_Floor").ToString)
            txtVillage.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Village").ToString)
            txtVillageNo.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_VillageNo").ToString)
            txtMoo.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Moo").ToString)
            txtSoi.Text = ChkNull(dtc.Rows(0).Item("Cust_Add1_Soi").ToString)

            If IsDBNull(dtc.Rows(0).Item("Cust_Reg_Type")) Then
                rbCardID.Checked = False
                rbPassID.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_Reg_Type") = "I" Then
                rbCardID.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Reg_Type") = "P" Then
                rbPassID.Checked = True
            End If

            If IsDBNull(dtc.Rows(0).Item("RegPayFlag")) Then
                rbPayFull.Checked = False
                rbPaySome.Checked = False
            ElseIf dtc.Rows(0).Item("RegPayFlag") = "F" Then
                rbPayFull.Checked = True
            ElseIf dtc.Rows(0).Item("RegPayFlag") = "S" Then
                rbPaySome.Checked = True
            End If
            txtPay.Text = ChkNull(dtc.Rows(0).Item("RegPayAmt").ToString)


        End If

        cSql = "select top 1 * from mCustKYC Where Cust_Code='" & Trim(TxCustcode.Text) & "' order by Cust_KYC_Seq desc"
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            Dim i As Integer = 0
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
            If Not IsDBNull(dtc.Rows(0).Item("Cust_KYC_Last")) Then
                MaskLastRe.Checked = True
                MaskLastRe.Value = dtc.Rows(0).Item("Cust_KYC_Last")
            Else
                ClsDTP(MaskLastRe)
            End If
            If Not IsDBNull(dtc.Rows(0).Item("Cust_KYC_Next")) Then
                MaskNextRe.Checked = True
                MaskNextRe.Value = dtc.Rows(0).Item("Cust_KYC_Next")
            Else
                ClsDTP(MaskNextRe)
            End If

            TxKYCRemark.Text = ChkNull(dtc.Rows(0).Item("Cust_KYC_Remark").ToString)
            ''kyc
        End If

        cSql = "select * from mCustInfo Where Cust_Code='" & Trim(TxCustcode.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            Dim i As Integer = 0
            ''Custinfo
            If IsDBNull(dtc.Rows(0).Item("Cust_Marital")) Then
                rbSing.Checked = False
                rbMarr.Checked = False
                rbDivor.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_Marital") = "S" Then
                rbSing.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Marital") = "M" Then
                rbMarr.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Marital") = "D" Then
                rbDivor.Checked = True
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Spouse_Title")) Then
                CmbSpTitle.SelectedIndex = -1
            Else
                CmbSpTitle.SelectedValue = (dtc.Rows(0).Item("Cust_Spouse_Title"))
            End If
            TxSpFname.Text = ChkNull(dtc.Rows(0).Item("Cust_Spouse_Name").ToString)
            TxSpLname.Text = ChkNull(dtc.Rows(0).Item("Cust_Spouse_LName").ToString)
            TxSpId.Text = ChkNull(dtc.Rows(0).Item("Cust_Spouse_IDCard").ToString)
            If IsDBNull(dtc.Rows(0).Item("Cust_Child1_Title")) Then
                CmbCTitle1.SelectedIndex = -1
            Else
                CmbCTitle1.SelectedValue = (dtc.Rows(0).Item("Cust_Child1_Title"))
            End If
            Dim oppathsave As String = "\CIF\"
            Dim cDesPath As String = cPathPic & oppathsave
            If IsDBNull(dtc.Rows(0).Item("Cust_Picture")) Then
                txtPicName.Text = ""
            ElseIf dtc.Rows(0).Item("Cust_Picture") = "" Then
                txtPicName.Text = ""
            Else

                txtPicName.Text = ChkNull(cDesPath & dtc.Rows(0).Item("Cust_Picture").ToString)
            End If

            txtShPicName.Text = ChkNull(dtc.Rows(0).Item("Cust_Picture").ToString)
            If File.Exists(txtPicName.Text) Then
                PictureBox1.ImageLocation = ChkNull(cDesPath & dtc.Rows(0).Item("Cust_Picture").ToString)
            Else
                PictureBox1.ImageLocation = Nothing
            End If


            TxChildFn1.Text = ChkNull(dtc.Rows(0).Item("Cust_Child1_Name").ToString)
            TxChildLn1.Text = ChkNull(dtc.Rows(0).Item("Cust_Child1_LName").ToString)
            TxChildID1.Text = ChkNull(dtc.Rows(0).Item("Cust_Child1_IDCard").ToString)
            If Not IsDBNull(dtc.Rows(0).Item("Cust_Child1_Birth")) Then
                MaskBirth1.Checked = True
                MaskBirth1.Value = dtc.Rows(0).Item("Cust_Child1_Birth")
            Else
                ClsDTP(MaskBirth1)
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Child2_Title")) Then
                CmbCTitle2.SelectedIndex = -1
            Else
                CmbCTitle2.SelectedValue = (dtc.Rows(0).Item("Cust_Child2_Title"))
            End If
            TxChildFn2.Text = ChkNull(dtc.Rows(0).Item("Cust_Child2_Name").ToString)
            TxChildLn2.Text = ChkNull(dtc.Rows(0).Item("Cust_Child2_LName").ToString)
            TxChildID2.Text = ChkNull(dtc.Rows(0).Item("Cust_Child2_IDCard").ToString)
            If Not IsDBNull(dtc.Rows(0).Item("Cust_Child2_Birth")) Then
                MaskBirth2.Checked = True
                MaskBirth2.Value = ChkNull(dtc.Rows(0).Item("Cust_Child2_Birth"))
            Else
                ClsDTP(MaskBirth2)
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Child3_Title")) Then
                CmbCTitle3.SelectedIndex = -1
            Else
                CmbCTitle3.SelectedValue = (dtc.Rows(0).Item("Cust_Child3_Title"))
            End If
            TxChildFn3.Text = ChkNull(dtc.Rows(0).Item("Cust_Child3_Name").ToString)
            TxChildLn3.Text = ChkNull(dtc.Rows(0).Item("Cust_Child3_LName").ToString)
            TxChildID3.Text = ChkNull(dtc.Rows(0).Item("Cust_Child3_IDCard").ToString)
            If Not IsDBNull(dtc.Rows(0).Item("Cust_Child3_Birth")) Then
                MaskBirth3.Checked = True
                MaskBirth3.Value = ChkNull(dtc.Rows(0).Item("Cust_Child3_Birth"))
            Else
                ClsDTP(MaskBirth3)
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Child4_Title")) Then
                CmbCTitle4.SelectedIndex = -1
            Else
                CmbCTitle4.SelectedValue = (dtc.Rows(0).Item("Cust_Child4_Title"))
            End If
            TxChildFn4.Text = ChkNull(dtc.Rows(0).Item("Cust_Child4_Name").ToString)
            TxChildLn4.Text = ChkNull(dtc.Rows(0).Item("Cust_Child4_LName").ToString)
            TxChildID4.Text = ChkNull(dtc.Rows(0).Item("Cust_Child4_IDCard").ToString)
            If Not IsDBNull(dtc.Rows(0).Item("Cust_Child4_Birth")) Then
                MaskBirth4.Checked = True
                MaskBirth4.Value = ChkNull(dtc.Rows(0).Item("Cust_Child4_Birth"))
            Else
                ClsDTP(MaskBirth4)
            End If

            If IsDBNull(dtc.Rows(i).Item("Cust_Occu_Code")) Then
                Goccu = ""
            Else
                Goccu = GetOccu(dtc.Rows(i).Item("Cust_Occu_Code"))
            End If

            TxOccu.Text = ChkNull(dtc.Rows(0).Item("Cust_Occu_Code").ToString)
            LbOccu.Text = Goccu
            TxPosition.Text = ChkNull(dtc.Rows(0).Item("Cust_Occu_Position").ToString)
            If Not IsDBNull(dtc.Rows(0).Item("Cust_Occu_Start")) Then
                MaskStartdate.Checked = True
                MaskStartdate.Value = ChkNull(dtc.Rows(0).Item("Cust_Occu_Start"))
            Else
                ClsDTP(MaskStartdate)
            End If
            TxCom.Text = ChkNull(dtc.Rows(0).Item("Cust_Occu_Comp").ToString)
            TxOffAddr.Text = ChkNull(dtc.Rows(0).Item("Cust_Occu_Addr").ToString)
            If IsDBNull(dtc.Rows(0).Item("Cust_Occu_Province")) Then
                CmbAProv4.SelectedIndex = -1
            Else
                CmbAProv4.SelectedValue = (dtc.Rows(0).Item("Cust_Occu_Province"))
            End If
            If IsDBNull(dtc.Rows(0).Item("Cust_Occu_Aumper")) Then
                cmbAum4.SelectedIndex = -1
            Else
                cmbAum4.SelectedValue = (dtc.Rows(0).Item("Cust_Occu_Aumper"))
            End If
            GetTambon4()
            If IsDBNull(dtc.Rows(0).Item("Cust_Occu_Tambon")) Then
                cmbTum4.SelectedIndex = -1
            Else
                cmbTum4.SelectedValue = (dtc.Rows(0).Item("Cust_Occu_Tambon"))
            End If
            TxPos4.Text = ChkNull(dtc.Rows(0).Item("Cust_Occu_PostCode").ToString)
            TxTel2.Text = ChkNull(dtc.Rows(0).Item("Cust_Occu_Telno").ToString)
            TxMob2.Text = ChkNull(dtc.Rows(0).Item("Cust_Occu_Mobile").ToString)
            If IsDBNull(dtc.Rows(0).Item("Cust_Gender")) Then
                CmbGender.SelectedIndex = -1
            ElseIf (dtc.Rows(0).Item("Cust_Gender")) = "M" Then
                CmbGender.SelectedIndex = 0
            ElseIf (dtc.Rows(0).Item("Cust_Gender")) = "F" Then
                CmbGender.SelectedIndex = 1
            End If

            ''Custinfo
        End If


        cSql = "select * from mCustGoverment Where Cust_Code='" & Trim(TxCustcode.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            Dim i As Integer = 0
            ''Custgove
            If IsDBNull(dtc.Rows(0).Item("Cust_AMLO_Type")) Then
                rbAMLO0.Enabled = True
                rbAMLO1.Checked = False
                rbAMLO2.Checked = False
                rbAMLO3.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_AMLO_Type") = "0" Then
                rbAMLO0.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_AMLO_Type") = "1" Then
                rbAMLO1.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_AMLO_Type") = "2" Then
                rbAMLO2.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_AMLO_Type") = "3" Then
                rbAMLO3.Checked = True
            End If
            TxAMLOremark.Text = ChkNull(dtc.Rows(0).Item("Cust_AMLO_Remark").ToString)
            If IsDBNull(dtc.Rows(0).Item("Cust_Legal_Type")) Then
                rbLegal1.Checked = True
                rbLegal2.Checked = False
                rbLegal3.Checked = False
                rbLegal4.Checked = False
            ElseIf dtc.Rows(0).Item("Cust_Legal_Type") = "1" Then
                rbLegal1.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Legal_Type") = "2" Then
                rbLegal2.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Legal_Type") = "3" Then
                rbLegal3.Checked = True
            ElseIf dtc.Rows(0).Item("Cust_Legal_Type") = "4" Then
                rbLegal4.Checked = True
            End If
            TxLegalRemark.Text = ChkNull(dtc.Rows(0).Item("Cust_Legal_Remark").ToString)
            TxGoRemark.Text = ChkNull(dtc.Rows(0).Item("Cust_Gove_Remark").ToString)
            ''Custgove
        Else
            rbAMLO0.Checked = True
            rbLegal1.Checked = True
        End If


        cSql = "select * from mCustParty Where Cust_Code='" & Trim(TxCustcode.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            Dim i As Integer = 0
            ''CustParty
            ''custparty
            ShowDataParty()
        End If
        LockPartyData()
        FrmData.Update()
        dtc.Dispose()

        'ShowDataAccount()
        'ShowDataParty()

    End Sub

    Private Sub CmbSeq_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbSeq.SelectedIndexChanged

        If CmbSeq.SelectedIndex > -1 Then
            With MSHFlexGridDetail
                For i = 0 To .Rows.Count() - 1
                    If CmbSeq.Text = .Rows(i).Cells(0).Value Then
                        TxAccode.Text = .Rows(i).Cells(1).Value
                        TxAcname.Text = .Rows(i).Cells(2).Value
                        If Trim(.Rows(i).Cells(3).Value) = "" Then
                            CmbActype.SelectedIndex = -1
                        Else
                            CmbActype.SelectedIndex = .Rows(i).Cells(3).Value
                        End If

                        If .Rows(i).Cells(4).Value = "Y" Then
                            OpYes.Checked = True
                        Else
                            OpNo.Checked = True
                        End If
                        TxBankAc.Text = .Rows(i).Cells(5).Value
                        If IsDBNull(.Rows(i).Cells(6).Value) Then
                            TxRelation.Text = ""
                        Else
                            TxRelation.Text = .Rows(i).Cells(6).Value
                        End If

                        CmbActype.SelectedValue = .Rows(i).Cells(7).Value
                        LbBankAc.Text = .Rows(i).Cells(8).Value
                        'TxBranCode.Text = .Rows(i).Cells(9).Value
                        If IsDBNull(.Rows(i).Cells(9).Value) Then
                            TxBranCode.Text = ""
                        Else
                            TxBranCode.Text = .Rows(i).Cells(9).Value
                        End If
                        TxBranch.Text = .Rows(i).Cells(10).Value
                        If IsDBNull(.Rows(i).Cells(11).Value) Then
                            LbRelation.Text = ""
                        Else
                            LbRelation.Text = .Rows(i).Cells(11).Value
                        End If

                        Exit For
                    Else
                        TxAccode.Text = ""
                        TxAcname.Text = ""
                        CmbActype.SelectedIndex = -1
                        TxBankAc.Text = ""
                        LbBankAc.Text = ""
                        TxBranch.Text = ""
                        TxBranCode.Text = ""
                        TxRelation.Text = ""
                        LbRelation.Text = ""
                        OpYes.Checked = True

                    End If
                Next
            End With

        End If
    End Sub

    Private Sub CmdInvParty_Click(sender As Object, e As EventArgs) Handles CmdInvParty.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find CustInvParty"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxInvParty.Text = frm.FindId
            LbINVParty.Text = frm.FindName
            CmdInvParty.Focus()
        End If
    End Sub

    Private Sub CmdPrint_Click(sender As Object, e As EventArgs) Handles CmdPrint.Click
        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""
        Dim rptName As String = ""
        rptName = "rptCusProfile.rpt"
        '  rptName = "rpt1.rpt"
        rptCond = "{View_Customer.Cust_Code}='" & TxCustcode.Text & "' "
        frmReport.PrintReport(rptName, rptCond)
        frmReport.ShowDialog()

        Me.Cursor = Cursors.Default
    End Sub

    Private Sub TxRegist_LostFocus(sender As Object, e As EventArgs) Handles TxRegist.LostFocus
        If ChkPerson.Checked = True Or rbFamG.Checked = True Then
            If rbCardID.Checked = True Then
                If TxRegist.Text <> "" Then
                    If modStanding.IDCardCheckDigit(TxRegist.Text) = False Then
                        MsgBox("Error for ID Card / Register ", MsgBoxStyle.Information)
                        TxRegist.Text = ""
                        TxRegist.Focus()

                    End If
                    Dim cBlackType As String = ""
                    Dim cBlackLevel As String = ""
                    rb1.Checked = True : rbAMLO0.Checked = True : rbLegal1.Checked = True
                    cSql = "Select * from mBlacklist where BlackCardID ='" & TxRegist.Text & "'"
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then
                        cBlackType = dt1.Rows(0).Item("BlackType")
                        cBlackLevel = dt1.Rows(0).Item("BlackLevel")
                        Select Case cBlackType
                            Case "A"
                                If cBlackLevel = "01" Then
                                    rb2.Checked = True
                                    rbAMLO1.Checked = True
                                ElseIf cBlackLevel = "02" Then
                                    rb3.Checked = True
                                    rbAMLO1.Checked = True
                                ElseIf cBlackLevel = "03" Then
                                    rb4.Checked = True
                                    rbAMLO2.Checked = True
                                End If
                            Case "B"
                                If cBlackLevel = "01" Then
                                    rbLegal2.Checked = True
                                ElseIf cBlackLevel = "02" Then
                                    rbLegal3.Checked = True
                                ElseIf cBlackLevel = "03" Then
                                    rbLegal4.Checked = True
                                End If
                        End Select
                    End If
                    dt1.Dispose()
                End If
                'ElseIf rbPassID.Checked = True Then
            Else

            End If
        End If
        Dim dtc As New DataTable
        Dim branchname4 As String = ""
        Dim parentname As String = ""
        Dim Gcusttype As String = ""
        Dim Gbustype As String = ""
        Dim Gnationname As String = ""
        Dim Gdocutype As String = ""
        Dim Gcnty1 As String = ""
        Dim Gcnty2 As String = ""
        Dim Gcnty3 As String = ""
        Dim Ginvparty As String = ""
        Dim Goccu As String = ""
        Dim chkAmlo As Boolean = False

        If FindId = "N" Then
            If TxRegist.Text <> "" Then

                cSql = "select * from mCustomer Where Cust_RegistID='" & Trim(TxRegist.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count = 0 Then
                    cSql = "select * from mAmloData Where AmloRegistID='" & Trim(TxRegist.Text) & "' "
                    dtc = modCommon.GetExecuteDataTable1(cSql)
                    If dtc.Rows.Count > 0 Then
                        chkAmlo = True
                        If IsDBNull(dtc.Rows(0).Item("AmloFlag")) Then
                            rbAMLO0.Checked = True
                            rbAMLO1.Checked = False
                            rbAMLO2.Checked = False
                            rbAMLO3.Checked = False
                        ElseIf dtc.Rows(0).Item("AmloType") = "None" Then
                            rbAMLO0.Checked = True
                        ElseIf dtc.Rows(0).Item("AmloType") = "PEP_List" Then
                            rbAMLO1.Checked = True
                        ElseIf dtc.Rows(0).Item("AmloType") = "บุคคลที่ถูกกำหนด" Then
                            rbAMLO2.Checked = True
                        ElseIf dtc.Rows(0).Item("AmloType") = "บุคคลที่ถูกอายัดทรัพย์สิน" Then
                            rbAMLO3.Checked = True
                        End If '

                        If IsDBNull(dtc.Rows(0).Item("AmloFlag")) Then
                            rb1.Checked = True
                            rb2.Checked = False
                            rb3.Checked = False
                            rb4.Checked = False
                        ElseIf dtc.Rows(0).Item("AmloFlag") = "None" Then
                            rb1.Checked = True
                        ElseIf dtc.Rows(0).Item("AmloFlag") = "Warning" Then
                            rb2.Checked = True
                        ElseIf dtc.Rows(0).Item("AmloFlag") = "Freeze" Then
                            rb3.Checked = True
                        ElseIf dtc.Rows(0).Item("AmloFlag") = "เพิกถอน" Then
                            rb4.Checked = True
                        End If

                        TxAMLOremark.Text = ChkNull(dtc.Rows(0).Item("AmloRemark").ToString)
                    End If

                Else
                    LoadCustomer(ChkNull(dtc.Rows(0).Item("Cust_Code").ToString))
                End If ' chk have cust
            End If 'chk regist
        End If
        If chkAmlo = True Then
            MsgBox("This ID Card/ Register/ Other ID have a list of AMLO ", MsgBoxStyle.Information)
        End If
    End Sub


    Private Sub rbFamG_CheckedChanged(sender As Object, e As EventArgs) Handles rbFamG.CheckedChanged
        If rbFamG.Checked = True Then
            cleardgv2()

            btnChkIDCard.Enabled = True
            TabPage5.Enabled = True
            btnPicture.Enabled = True
            BtnID.Enabled = True
            TxTotal.Enabled = False
            MaskBookdate.Enabled = False
            MaskIssue.Enabled = False
            Panel11.Enabled = False
            TxRegCap.Enabled = False
            Panel11.Enabled = False
            TxIdCard.Enabled = False
            TxCustParty.Enabled = False
            CmdFndCust.Enabled = False
            CmdPartyTitle.Enabled = False
            TxCustPname.Enabled = False
            TxCustPLname.Enabled = False
            TxSharedper.Enabled = False
            ChkAuth.Enabled = False
            ChkExecu.Enabled = False
            ChkShare.Enabled = False
            ChkTrue.Enabled = False
            CmdInsertGrid2.Enabled = False
            cmdDelAcc2.Enabled = False
            dgvParty.Enabled = False
            CmdEvent.Enabled = False
            TxInvParty.Text = "176001"
            FindCustBOT()

            TxDocType.Text = "324001"
            FindDocType()


        End If

    End Sub

    Private Sub CmdFindOccu_Click(sender As Object, e As EventArgs) Handles CmdFindOccu.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Occupation"
        frm.CusID = TxCustcode.Text
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxOccu.Text = frm.FindId
            LbOccu.Text = frm.FindName
            CmdFindOccu.Focus()
        End If
    End Sub

    Private Sub TxIdCard_LostFocus(sender As Object, e As EventArgs) Handles TxIdCard.LostFocus

        'cSql = "Select * from  mCustomer b  inner join mCustParty a on b.Cust_RegistID = a.Cust_Party_IDCard where b.Cust_RegistID ='" & TxIdCard.Text & "' "
        cSql = "Select * from  mCustomer where Cust_RegistID ='" & TxIdCard.Text & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            Dim i As Integer = 0
            TxCustParty.Text = ChkNull(dt1.Rows(0).Item("Cust_Code").ToString)
            If IsDBNull(dt1.Rows(0).Item("Cust_Title")) Then
                CmdPartyTitle.SelectedIndex = -1
            Else
                CmdPartyTitle.SelectedValue = (dt1.Rows(0).Item("Cust_Title"))
            End If
            TxCustPname.Text = ChkNull(dt1.Rows(0).Item("Cust_Name").ToString)
            TxCustPLname.Text = ChkNull(dt1.Rows(0).Item("Cust_LastName").ToString)
            TxSharedper.Text = ""
            ChkAuth.Checked = False
            ChkTrue.Checked = False
            ChkExecu.Checked = False
            ChkShare.Checked = False

            'If IsDBNull(dt1.Rows(0).Item("Cust_Party_Auth")) Then
            '    ChkAuth.Checked = False
            'ElseIf dt1.Rows(0).Item("Cust_Party_Auth") = "Y" Then
            '    ChkAuth.Checked = True
            'ElseIf dt1.Rows(0).Item("Cust_Party_Auth") = "N" Then
            '    ChkAuth.Checked = False
            'End If
            'If IsDBNull(dt1.Rows(0).Item("Cust_Party_True")) Then
            '    ChkTrue.Checked = False
            'ElseIf dt1.Rows(0).Item("Cust_Party_True") = "Y" Then
            '    ChkTrue.Checked = True
            'ElseIf dt1.Rows(0).Item("Cust_Party_True") = "N" Then
            '    ChkTrue.Checked = False
            'End If
            'If IsDBNull(dt1.Rows(0).Item("Cust_Party_Exec")) Then
            '    ChkExecu.Checked = False
            'ElseIf dt1.Rows(0).Item("Cust_Party_Exec") = "Y" Then
            '    ChkExecu.Checked = True
            'ElseIf dt1.Rows(0).Item("Cust_Party_Exec") = "N" Then
            '    ChkExecu.Checked = False
            'End If
            'If IsDBNull(dt1.Rows(0).Item("Cust_Party_Share")) Then
            '    ChkShare.Checked = False
            'ElseIf dt1.Rows(0).Item("Cust_Party_Share") = "Y" Then
            '    ChkShare.Checked = True
            'ElseIf dt1.Rows(0).Item("Cust_Party_Share") = "N" Then
            '    ChkShare.Checked = False
            'End If
            'TxSharedper.Text = ChkNull(dt1.Rows(0).Item("Cust_Party_SharePer").ToString)
        Else
            TxCustParty.Text = "999999"
            CmdPartyTitle.SelectedIndex = -1
            TxCustPname.Text = ""
            TxCustPLname.Text = ""
            TxSharedper.Text = ""
            ChkAuth.Checked = False
            ChkTrue.Checked = False
            ChkExecu.Checked = False
            ChkShare.Checked = False
            CmdPartyTitle.Enabled = True
            TxCustPname.ReadOnly = False
            TxCustPLname.ReadOnly = False

            ChkAuth.Checked = False
            ChkTrue.Checked = False
            ChkExecu.Checked = False
            ChkShare.Checked = False
        End If
        FrmData.Update()
        dt1.Dispose()
    End Sub

    Private Sub TxCustParty_TextChanged(sender As Object, e As EventArgs) Handles TxCustParty.TextChanged
        If TxCustParty.Text = "999999" Then
            CmdPartyTitle.Enabled = True
            TxCustPname.ReadOnly = False
            TxCustPLname.ReadOnly = False
            ChkAuth.Checked = False
            ChkTrue.Checked = False
            ChkExecu.Checked = False
            ChkShare.Checked = False
        Else
            CmdPartyTitle.Enabled = False
            TxCustPname.ReadOnly = True
            TxCustPLname.ReadOnly = True
        End If
    End Sub



    Private Sub rbStat1_CheckedChanged(sender As Object, e As EventArgs) Handles rbStat1.CheckedChanged
        If rbStat1.Checked = True Then
            If MaskLastRe.Checked = False Then
                MaskNextRe.CustomFormat = " "
                MaskNextRe.Format = DateTimePickerFormat.Custom
            Else
                Dim yearTH As Integer = 0
                Dim yTH As String = ""
                Dim NewDate As String = DateAdd(DateInterval.Year, 4, MaskLastRe.Value).ToString("dd-MM-yyyy", engDateFormat)
                Dim NewDate2 As Date = DateAdd(DateInterval.Year, 4, MaskLastRe.Value)
                MaskNextRe.Format = DateTimePickerFormat.Custom

                yearTH = Mid(NewDate, 7, 4)
                If yearTH < 2500 Then
                    'yearTH = yearTH + 543
                    yearTH = MaskNextRe.Value.Year + 543
                End If
                'yTH = Replace(Mid(NewDate, 1, 6), "-", "/") & yearTH & ""
                yTH = "dd/MM/" & yearTH & ""
                MaskNextRe.CustomFormat = yTH
                MaskNextRe.Value = NewDate2
                MaskNextRe.Checked = True
            End If
        End If

    End Sub

    Private Sub rbStat2_CheckedChanged(sender As Object, e As EventArgs) Handles rbStat2.CheckedChanged
        If rbStat2.Checked = True Then
            If MaskLastRe.Checked = False Then
                MaskNextRe.CustomFormat = " "
                MaskNextRe.Format = DateTimePickerFormat.Custom
            Else
                Dim yearTH As Integer = 0
                Dim yTH As String = ""
                Dim NewDate As String = DateAdd(DateInterval.Year, 2, MaskLastRe.Value).ToString("dd-MM-yyyy", engDateFormat)
                Dim NewDate2 As Date = DateAdd(DateInterval.Year, 2, MaskLastRe.Value)
                MaskNextRe.Format = DateTimePickerFormat.Custom

                yearTH = Mid(NewDate, 7, 4)
                If yearTH < 2500 Then
                    'yearTH = yearTH + 543
                    yearTH = MaskNextRe.Value.Year + 543
                End If
                'yTH = Replace(Mid(NewDate, 1, 6), "-", "/") & yearTH & ""
                yTH = "dd/MM/" & yearTH & ""
                MaskNextRe.CustomFormat = yTH
                MaskNextRe.Value = NewDate2
                MaskNextRe.Checked = True
            End If
        End If
    End Sub

    Private Sub rbStat3_CheckedChanged(sender As Object, e As EventArgs) Handles rbStat3.CheckedChanged
        If rbStat3.Checked = True Then
            If MaskLastRe.Checked = False Then
                MaskNextRe.CustomFormat = " "
                MaskNextRe.Format = DateTimePickerFormat.Custom
            Else
                Dim yearTH As Integer = 0
                Dim yTH As String = ""
                Dim NewDate As String = DateAdd(DateInterval.Year, 1, MaskLastRe.Value).ToString("dd-MM-yyyy", engDateFormat)
                Dim NewDate2 As Date = DateAdd(DateInterval.Year, 1, MaskLastRe.Value)
                MaskNextRe.Format = DateTimePickerFormat.Custom

                yearTH = Mid(NewDate, 7, 4)
                If yearTH < 2500 Then
                    'yearTH = yearTH + 543
                    yearTH = MaskNextRe.Value.Year + 543
                End If
                'yTH = Replace(Mid(NewDate, 1, 6), "-", "/") & yearTH & ""
                yTH = "dd/MM/" & yearTH & ""
                MaskNextRe.CustomFormat = yTH
                MaskNextRe.Value = NewDate2
                MaskNextRe.Checked = True
            End If
        End If
    End Sub

    Private Sub BtnID_Click(sender As Object, e As EventArgs) Handles BtnID.Click
        'Dim frm As New frmSmartCard
        'Dim result As DialogResult = frm.ShowDialog()
        'Dim cFulAddr As String = ""
        'Dim cAddr As String = ""
        'Dim cProv As String = ""
        'Dim cAum As String = ""
        'Dim cTum As String = ""
        'Dim cRoad As String = ""


        'Dim dtc As New DataTable
        'Dim branchname4 As String = ""
        'Dim parentname As String = ""
        'Dim Gcusttype As String = ""
        'Dim Gbustype As String = ""
        'Dim Gnationname As String = ""
        'Dim Gdocutype As String = ""
        'Dim Gcnty1 As String = ""
        'Dim Gcnty2 As String = ""
        'Dim Gcnty3 As String = ""
        'Dim Ginvparty As String = ""
        'Dim Goccu As String = ""

        'Dim cSoi As String = ""
        'Dim cMoo As String = ""
        'Dim cMoo2 As String = ""
        'Dim cVilNo As String = ""
        'Dim cFulAddr2 As String = ""
        'Dim cFulAddr3 As String = ""

        'If result = DialogResult.OK Then
        '    ChkPerson.Checked = True
        '    TxRegist.Text = frm.FindPID
        '    CmbTTitle.Text = frm.FindThTitle
        '    TxTCustname.Text = frm.FindThFname
        '    TxTLastname.Text = frm.FindThLname
        '    CmbEnTitle.Text = frm.FindEngTitle
        '    TxTEnCustname.Text = frm.FindEngFname
        '    TxTEnLastname.Text = frm.FindEngLname

        '    If frm.FindBirthdate.Trim = "99/99/9999" Or frm.FindBirthdate.Trim = "" Then
        '        MaskRegist.Checked = False
        '    Else
        '        MaskRegist.Value = frm.FindBirthdate2
        '    End If
        '    If frm.FindIssuedate.Trim = "99/99/9999" Or frm.FindIssuedate.Trim = "" Then
        '        MaskRegDay.Checked = False
        '    Else
        '        MaskRegDay.Value = frm.FindIssuedate2
        '    End If

        '    If frm.FindExpdate.Trim = "99/99/9999" Or frm.FindExpdate.Trim = "" Then
        '        MaskExpday.Checked = False
        '    Else
        '        MaskExpday.Value = frm.FindExpdate2
        '    End If

        '    TxIssue.Text = frm.FindIssue
        '    picIDCard.Image = frm.picturbox_Field_person.Image
        '    '      TxPic.Text = frm.picturbox_Field_person.Image.Save("pic.jpeg")


        '    If FindId = "N" Then
        '        If TxRegist.Text <> "" Then

        '            cSql = "select * from mCustomer Where Cust_RegistID='" & Trim(TxRegist.Text) & "' "
        '            dtc = modCommon.GetExecuteDataTable1(cSql)
        '            If dtc.Rows.Count = 0 Then
        '                cSql = "select * from mAmloData Where AmloRegistID='" & Trim(TxRegist.Text) & "' "
        '                dtc = modCommon.GetExecuteDataTable1(cSql)
        '                If dtc.Rows.Count > 0 Then

        '                    If IsDBNull(dtc.Rows(0).Item("AmloFlag")) Then
        '                        rbAMLO0.Checked = True
        '                        rbAMLO1.Checked = False
        '                        rbAMLO2.Checked = False
        '                        rbAMLO3.Checked = False
        '                    ElseIf dtc.Rows(0).Item("AmloFlag") = "None" Then
        '                        rbAMLO0.Checked = True
        '                    ElseIf dtc.Rows(0).Item("AmloFlag") = "PEP_List" Then
        '                        rbAMLO1.Checked = True
        '                    ElseIf dtc.Rows(0).Item("AmloFlag") = "บุคคลที่ถูกกำหนด" Then
        '                        rbAMLO2.Checked = True
        '                    ElseIf dtc.Rows(0).Item("AmloFlag") = "บุคคลที่ถูกอายัดทรัพย์สิน" Then
        '                        rbAMLO3.Checked = True
        '                    End If

        '                    If IsDBNull(dtc.Rows(0).Item("AmloType")) Then
        '                        rb1.Checked = True
        '                        rb2.Checked = False
        '                        rb3.Checked = False
        '                        rb4.Checked = False
        '                    ElseIf dtc.Rows(0).Item("AmloType") = "None" Then
        '                        rb1.Checked = True
        '                    ElseIf dtc.Rows(0).Item("AmloType") = "Warning" Then
        '                        rb2.Checked = True
        '                    ElseIf dtc.Rows(0).Item("AmloType") = "Freeze" Then
        '                        rb3.Checked = True
        '                    ElseIf dtc.Rows(0).Item("AmloType") = "เพิกถอน" Then
        '                        rb4.Checked = True
        '                    End If

        '                    TxAMLOremark.Text = ChkNull(dtc.Rows(0).Item("AmloRemark").ToString)
        '                End If

        '            Else
        '                LoadCustomer(ChkNull(dtc.Rows(0).Item("Cust_Code").ToString))
        '            End If ' chk have cust
        '        End If 'chk regist
        '    End If

        'End If

        'cFulAddr = frm.FindAddress
        'If cFulAddr = "" Then Exit Sub
        ''If InStr(cFulAddr, "กรุงเทพ") > 0 Then
        ''    cAddr = Trim(Mid(cFulAddr, 1, InStr(cFulAddr, "แขวง") - 1))
        ''    cFulAddr = Mid(cFulAddr, InStr(cFulAddr, "แขวง"))
        ''    cTum = Trim(Mid(cFulAddr, 1, InStr(cFulAddr, "เขต") - 1))
        ''    cTum = Mid(cTum, 5)
        ''    cFulAddr = Mid(cFulAddr, InStr(cFulAddr, "เขต"))
        ''    cAum = Trim(Mid(cFulAddr, 1, InStr(cFulAddr, " ")))
        ''    cAum = Mid(cAum, 4)
        ''    cProv = Trim(Mid(cFulAddr, InStr(cFulAddr, " ")))

        ''Else
        ''    If InStr(cFulAddr, "ถนน") > 0 Then
        ''        cAddr = Trim(Mid(cFulAddr, 1, InStr(cFulAddr, "ถนน") - 1))
        ''        cFulAddr = Mid(cFulAddr, InStr(cFulAddr, "ถนน"))
        ''        cRoad = Trim(Mid(cFulAddr, 1, InStr(cFulAddr, "ตำบล") - 1))
        ''        cFulAddr = Mid(cFulAddr, InStr(cFulAddr, "ตำบล"))
        ''        cTum = Trim(Mid(cFulAddr, 1, InStr(cFulAddr, "อำเภอ") - 1))
        ''        cTum = Mid(cTum, 5)
        ''        cFulAddr = Mid(cFulAddr, InStr(cFulAddr, "อำเภอ"))
        ''        cAum = Trim(Mid(cFulAddr, 1, InStr(cFulAddr, " ")))
        ''        cAum = Mid(cAum, 6)
        ''        cProv = Trim(Mid(cFulAddr, InStr(cFulAddr, "จังหวัด") + 7))
        ''    Else
        ''        cAddr = Trim(Mid(cFulAddr, 1, InStr(cFulAddr, "ตำบล") - 1))
        ''        cFulAddr = Mid(cFulAddr, InStr(cFulAddr, "ตำบล"))
        ''        cTum = Trim(Mid(cFulAddr, 1, InStr(cFulAddr, "อำเภอ") - 1))
        ''        cTum = Mid(cTum, 5)
        ''        cFulAddr = Mid(cFulAddr, InStr(cFulAddr, "อำเภอ"))
        ''        cAum = Trim(Mid(cFulAddr, 1, InStr(cFulAddr, " ")))
        ''        cAum = Mid(cAum, 6)
        ''        cProv = Trim(Mid(cFulAddr, InStr(cFulAddr, "จังหวัด") + 7))
        ''    End If

        ''End If
        'Dim AddrTmp As String = cFulAddr
        'Dim cTok As String = ""
        'If Mid(AddrTmp, 1, 1) = "#" Then
        '    cVilNo = ""
        'Else
        '    cVilNo = Mid(AddrTmp, 1, InStr(AddrTmp, "#") - 1)
        'End If
        'txtVillageNo.Text = cVilNo
        'AddrTmp = Mid(AddrTmp, InStr(AddrTmp, "#") + 1)
        'If Mid(AddrTmp, 1, 1) = "#" Then
        '    cMoo = ""
        'Else
        '    cMoo = Mid(AddrTmp, 1, InStr(AddrTmp, "#") - 1)
        'End If
        'txtMoo.Text = cMoo
        'AddrTmp = Mid(AddrTmp, InStr(AddrTmp, "#") + 1)
        'If Mid(AddrTmp, 1, 1) = "#" Then
        '    cTok = ""
        'Else
        '    cTok = Mid(AddrTmp, 1, InStr(AddrTmp, "#") - 1)
        'End If
        'AddrTmp = Mid(AddrTmp, InStr(AddrTmp, "#") + 1)
        'If Mid(AddrTmp, 1, 1) = "#" Then
        '    cSoi = ""
        'Else
        '    cSoi = Mid(AddrTmp, 1, InStr(AddrTmp, "#") - 1)
        'End If
        'txtSoi.Text = cSoi
        'AddrTmp = Mid(AddrTmp, InStr(AddrTmp, "#") + 1)
        'If Mid(AddrTmp, 1, 1) = "#" Then
        '    cRoad = ""
        'Else
        '    cRoad = Mid(AddrTmp, 1, InStr(AddrTmp, "#") - 1)
        'End If
        'TxAddRoad1.Text = cRoad
        'AddrTmp = Mid(AddrTmp, InStr(AddrTmp, "#") + 1)
        'If Mid(AddrTmp, 1, 1) = "#" Then
        '    cTum = ""
        'Else
        '    cTum = Mid(AddrTmp, 1, InStr(AddrTmp, "#") - 1)
        '    cTum = Replace(cTum, "แขวง", "")
        '    cTum = Replace(cTum, "ตำบล", "")
        'End If
        'AddrTmp = Mid(AddrTmp, InStr(AddrTmp, "#") + 1)
        'If Mid(AddrTmp, 1, 1) = "#" Then
        '    cAum = ""
        'Else
        '    cAum = Mid(AddrTmp, 1, InStr(AddrTmp, "#") - 1)
        '    cAum = Replace(cAum, "เขต", "")
        '    cAum = Replace(cAum, "อำเภอ", "")
        'End If
        'AddrTmp = Mid(AddrTmp, InStr(AddrTmp, "#") + 1)
        'If Mid(AddrTmp, 1, 1) = "#" Then
        '    cProv = ""
        'Else
        '    cProv = AddrTmp
        '    cProv = Replace(cProv, "จังหวัด", "")
        'End If

        'Dim cProvID As String = ""
        'cSql = "Select * from mProvince where ProvName like '%" & cProv & "%'"
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    cProvID = dt1.Rows(0).Item("ProvID")
        'End If
        'dt1.Dispose()
        'If cProvID <> "" Then
        '    CmbAProv1.SelectedValue = cProvID
        '    CmbAProv1_SelectedValueChanged(Nothing, Nothing)
        'End If

        'Dim cAumID As String = ""
        'cSql = "Select * from mAumper where AumperName like '%" & cAum & "%' and ProvID ='" & cProvID & "' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    cAumID = dt1.Rows(0).Item("AumperID")
        'End If
        'dt1.Dispose()
        'If cAumID <> "" Then
        '    cmbAum1.SelectedValue = cAumID
        '    cmbAum1_LostFocus(Nothing, Nothing)
        'End If

        'Dim cTumID As String = ""
        'cSql = "Select * from mTambon where TambonName like '%" & cTum & "%' and ProvID ='" & cProvID & "' and AumperID ='" & cAumID & "' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'If dt1.Rows.Count > 0 Then
        '    cTumID = dt1.Rows(0).Item("TambonID")
        'End If
        'dt1.Dispose()
        'If cTumID <> "" Then
        '    cmbTum1.SelectedValue = cTumID
        '    GetPostCode()
        'End If
        'AddrTmp = ""
        'If cVilNo <> "" Then
        '    AddrTmp += cVilNo & " "
        'End If
        'If cMoo <> "" Then
        '    AddrTmp += cMoo & " "
        'End If
        'If cTok <> "" Then
        '    AddrTmp += cTok & " "
        'End If
        'If cSoi <> "" Then
        '    AddrTmp += cSoi & " "
        'End If
        'cAddr = AddrTmp
        'TxALine1.Text = cAddr.Trim()


        ''TxALine1.Text = cAddr.Trim()
        ''TxIssue.Text = frm.FindIssue

        ''cFulAddr2 = frm.FindAddress
        ''cFulAddr3 = frm.FindAddress

        ''If cFulAddr2 = "" Then Exit Sub
        ''    If InStr(cFulAddr2, "ซอย") > 0 Then
        ''        cVilNo = Trim(Mid(cFulAddr2, 1, InStr(cFulAddr2, "ซอย") - 1))

        ''        If InStr(cFulAddr2, "ถนน") > 0 Then
        ''            'cSoi = Trim(Mid(cFulAddr2, 1, InStr(cFulAddr2, "ถนน") - 1))
        ''            cFulAddr2 = Mid(cFulAddr2, InStr(cFulAddr2, "ซอย"))
        ''            cSoi = Trim(Mid(cFulAddr2, 1, InStr(cFulAddr2, "ถนน") - 1))
        ''        Else
        ''            cFulAddr2 = Mid(cFulAddr2, InStr(cFulAddr2, "ซอย"))
        ''            cSoi = Trim(Mid(cFulAddr2, 1, InStr(cFulAddr2, "แขวง") - 1))
        ''        End If
        ''    ElseIf InStr(cFulAddr2, "หมู่ที่") > 0 Then
        ''            cVilNo = Trim(Mid(cFulAddr2, 1, InStr(cFulAddr2, "หมู่ที่") - 1))
        ''        cMoo = Trim(Mid(cFulAddr2, InStr(cFulAddr2, "หมู่ที่") - 1))
        ''        cMoo = Trim(Mid(cMoo, 1, 10))
        ''    End If


        ''    TxALine1.Text = cAddr.Trim()
        ''    txtVillageNo.Text = cVilNo
        ''    txtMoo.Text = Trim(Mid(cMoo, 9, 2))
        ''    txtSoi.Text = Mid(cSoi, 4)



    End Sub

    Private Sub TxTotal_TextChanged(sender As Object, e As EventArgs) Handles TxTotal.TextChanged
        If TxTotal.Text <> "" Then
            TxTotal.Text = FormatNumber(TxTotal.Text, 0, True, True, True)

            TxTotal.SelectionStart = TxTotal.Text.Length
        End If
    End Sub

    Private Sub ChkShare_CheckedChanged(sender As Object, e As EventArgs) Handles ChkShare.CheckedChanged
        If ChkShare.Checked = True Then
            TxSharedper.ReadOnly = False
        Else
            TxSharedper.ReadOnly = True
            TxSharedper.Text = ""
        End If
    End Sub

    Public Sub SaveImage(filename As String, image As Image)
        Dim path As String = System.IO.Path.Combine(My.Application.Info.DirectoryPath, filename)
        Dim mySource As New Bitmap(image.Width, image.Height)
        Dim grfx As Graphics = Graphics.FromImage(mySource)
        grfx.DrawImageUnscaled(image, Point.Empty)
        grfx.Dispose()
        mySource.Save(filename, System.Drawing.Imaging.ImageFormat.Jpeg)
        mySource.Dispose()
    End Sub

    Private Sub btnPicture_Click(sender As Object, e As EventArgs) Handles btnPicture.Click
        opf.FileName = ""
        opf.Title = "Please Select Image"
        opf.Filter = "Choose Image(*.jpg;*.png;*.gif)|*.jpg;*.png;*.gif"

        If opf.ShowDialog() = DialogResult.OK Then
            opfPath = opf.FileName
            opfName = opf.SafeFileName
            PictureBox1.Image = Image.FromFile(opfPath)
        End If
        ''cut only picname and type not path
        Dim pcname As String = opfPath
        Do While True
            pcname = Mid(pcname, InStr(pcname, "\") + 1)
            If InStr(pcname, "\") = 0 Then Exit Do
        Loop
        txtPicName.Text = opf.FileName
        txtShPicName.Text = opfName

        If Len(opfName) > 35 Then
            MessageBox.Show("File name for Image cannot more than 35 alphabet." & vbCrLf & vbCrLf & opfName, "Please Correct", 0, MessageBoxIcon.Error)
            btnPicture.Focus()
            Exit Sub
        End If
    End Sub

    Private Sub FindDocType()
        cSql = "Select DocID as Code,DocName as Name from mDocument where DocID ='" & TxDocType.Text & "' "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            LbDocType.Text = dt1.Rows(0).Item("Name")
        Else
            LbDocType.Text = ""
        End If
        dt1.Dispose()
    End Sub

    Private Sub FindCustBOT()
        cSql = "Select CL_ID as Code,CL_NM_THAI as Name from BOT_Classification where CL_SCM_ID ='000176' And CL_ID ='" & TxInvParty.Text & "'"
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            LbINVParty.Text = dt1.Rows(0).Item("Name")
        Else
            LbINVParty.Text = ""
        End If
        dt1.Dispose()
    End Sub

    Private Sub txtASeq_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtASeq.KeyPress
        e.Handled = KeyNumber(txtASeq.Text, e, True)
    End Sub

    Private Sub ChkAuth_CheckedChanged(sender As Object, e As EventArgs) Handles ChkAuth.CheckedChanged
        If ChkAuth.Checked = False Then
            txtASeq.Enabled = False
            txtASeq.Text = ""
        Else
            txtASeq.Enabled = True
        End If
    End Sub
    Private Sub txtBldg_LostFocus(sender As Object, e As EventArgs) Handles txtBldg.LostFocus
        Addressname()
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If
    End Sub
    Private Sub txtRoomNo_LostFocus(sender As Object, e As EventArgs) Handles txtRoomNo.LostFocus
        Addressname()
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If
    End Sub
    Private Sub txtFloor_LostFocus(sender As Object, e As EventArgs) Handles txtFloor.LostFocus
        Addressname()
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If
    End Sub
    Private Sub txtVillage_LostFocus(sender As Object, e As EventArgs) Handles txtVillage.LostFocus
        Addressname()
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If
    End Sub
    Private Sub txtVillageNo_LostFocus(sender As Object, e As EventArgs) Handles txtVillageNo.LostFocus
        Addressname()
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If
    End Sub
    Private Sub txtMoo_LostFocus(sender As Object, e As EventArgs) Handles txtMoo.LostFocus
        Addressname()
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If
    End Sub
    Private Sub txtSoi_LostFocus(sender As Object, e As EventArgs) Handles txtSoi.LostFocus
        Addressname()
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If

    End Sub
    Private Sub TxPos1_LostFocus(sender As Object, e As EventArgs) Handles TxPos1.LostFocus
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If
    End Sub
    Private Sub TxATelno1_LostFocus(sender As Object, e As EventArgs) Handles TxATelno1.LostFocus
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If
    End Sub
    Private Sub TxAMobno1_LostFocus(sender As Object, e As EventArgs) Handles TxAMobno1.LostFocus
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If
    End Sub
    Private Sub TxAddRoad1_LostFocus(sender As Object, e As EventArgs) Handles TxAddRoad1.LostFocus
        If ChkAddr2.Checked = True Then
            ChkAddr2_CheckedChanged(Nothing, e)
        End If
        If ChkAddr3.Checked = True Then
            ChkAddr3_CheckedChanged(Nothing, e)
        End If
    End Sub

    'Private Sub txtBldg_TextChanged(sender As Object, e As EventArgs) Handles txtBldg.TextChanged
    '    If txtBldg.Text <> "" Then
    '        txtVillage.Text = ""
    '        txtVillageNo.Text = ""
    '        txtVillage.Enabled = False
    '        txtVillageNo.Enabled = False
    '    Else
    '        txtVillage.Enabled = True
    '        txtVillageNo.Enabled = True
    '    End If
    'End Sub

    'Private Sub txtVillage_TextChanged(sender As Object, e As EventArgs) Handles txtVillage.TextChanged
    '    If txtVillage.Text <> "" Then
    '        txtBldg.Text = ""
    '        txtRoomNo.Text = ""
    '        txtFloor.Text = ""
    '        txtBldg.Enabled = False
    '        txtRoomNo.Enabled = False
    '        txtFloor.Enabled = False
    '    Else
    '        txtBldg.Enabled = True
    '        txtRoomNo.Enabled = True
    '        txtFloor.Enabled = True
    '    End If
    'End Sub
    Private Sub Addressname()
        TxALine1.Text = ""
        If txtRoomNo.Text <> "" Then
            TxALine1.Text += " ห้องเลขที่ " + txtRoomNo.Text
        End If
        If txtBldg.Text <> "" Then
            TxALine1.Text += " อาคาร " + txtBldg.Text
        End If

        If txtFloor.Text <> "" Then
            TxALine1.Text += " ชั้น " + txtFloor.Text
        End If
        If txtVillageNo.Text <> "" Then
            TxALine1.Text += " เลขที่ " + txtVillageNo.Text
        End If
        If txtVillage.Text <> "" Then
            TxALine1.Text += " หมู่บ้าน " + txtVillage.Text
        End If
        If txtMoo.Text <> "" Then
            TxALine1.Text += " หมู่ที่ " + txtMoo.Text
        End If
        If txtSoi.Text <> "" Then
            TxALine1.Text += " ซอย" + txtSoi.Text
        End If
        TxALine1.Text = Trim(TxALine1.Text)
    End Sub

    Private Sub rbPaySome_CheckedChanged(sender As Object, e As EventArgs) Handles rbPaySome.CheckedChanged
        If rbPaySome.Checked = True Then
            txtPay.ReadOnly = False
        Else
            txtPay.ReadOnly = True
            txtPay.Text = ""
        End If
    End Sub

    Private Sub TxRegCap_LostFocus(sender As Object, e As EventArgs) Handles TxRegCap.LostFocus
        TxRegCap.Text = ShowNumber(ChkNumber(TxRegCap.Text), 2)
    End Sub

    Private Sub TxRegCap_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxRegCap.KeyPress
        e.Handled = KeyNumber(TxRegCap.Text, e)
    End Sub

    Private Sub txtPay_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPay.KeyPress
        e.Handled = KeyNumber(txtPay.Text, e)
    End Sub

    Private Sub rb1_CheckedChanged(sender As Object, e As EventArgs) Handles rb1.CheckedChanged
        If rb1.Checked = True Then
            rbAMLO0.Checked = True
        Else
            rbAMLO0.Checked = False
        End If
    End Sub

    Private Sub rb2_CheckedChanged(sender As Object, e As EventArgs) Handles rb2.CheckedChanged
        If rb2.Checked = True Then
            rbAMLO1.Checked = True
        Else
            rbAMLO1.Checked = False
        End If
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        PanelParty.Visible = False
    End Sub
    Private Sub ShowRelatedParty()

        Dim dtSp As New DataTable
        Dim dtg As New DataTable
        Dim pTitlename As String = ""
        dgvgridpt.Rows.Clear()
        With dgvgridpt
            cSql = "Select * from  mCustomer b inner join mTitle c on b.Cust_Title =c.Title_Code inner join mCustparty a on a.Cust_Code = b.Cust_Code where a.Cust_Party ='" & TxCustParty.Text & "' "
            dtg = GetExecuteDataTable1(cSql)

            Dim i As Integer = 0
            For i = 0 To dtg.Rows.Count - 1
                If Not IsDBNull(dtg.Rows(i).Item("Cust_Title")) Then
                    pTitlename = GetTitleName(dtg.Rows(i).Item("Cust_Title"))
                Else
                    pTitlename = ""
                End If


                If dtg.Rows.Count > 0 Then
                    .Rows.Add(dtg.Rows(i).Item("Cust_Code"), pTitlename, dtg.Rows(i).Item("Cust_Name"),
                             dtg.Rows(i).Item("Cust_LastName"), dtg.Rows(i).Item("Cust_Party_Auth"), dtg.Rows(i).Item("Cust_Party_Exec"), dtg.Rows(i).Item("Cust_Party_True"),
                             dtg.Rows(i).Item("Cust_Party_SharePer"))
                End If
                dtg.Dispose()
            Next
            'dtSp.Dispose()
        End With


    End Sub

    Private Sub CmdEvent_Click(sender As Object, e As EventArgs) Handles CmdEvent.Click

        ShowRelatedParty()

        PanelParty.Location = New Point(217, 35)
        PanelParty.Visible = True
        PanelParty.BringToFront()
    End Sub

    Private Sub CmdRace_Click(sender As Object, e As EventArgs) Handles CmdRace.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find Race"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            TxRace.Text = frm.FindId
            'TxRace.Text = frm.FindName
            CmdRace.Focus()
        End If
    End Sub

    Private Sub CmdEdit_Click(sender As Object, e As EventArgs) Handles CmdEdit.Click

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click


        'Dim Service As New CheckCardService.CheckCardBankService
        'Dim Result As New CheckCardService.CardStatusOut
        'Dim cRqDate As String = ""
        'Dim cRqTime As String = ""
        'Dim cRsDate As String = ""
        'Dim cRsTime As String = ""
        'Dim cRsCode As String = ""
        'Dim cRsDes As String = ""
        'Dim cRsIsError As String = ""
        'Dim cRsErrorMsg As String = ""
        'Try
        '    cRqDate = Date.Now.ToString("yyyy/MM/dd", engDateFormat)
        '    cRqTime = Date.Now.ToString("HH:mm:ss", engDateFormat)
        '    Result = Service.CheckCardByCID("2326048269964509", TxtWID.Text, "10334245893/04011647")
        '    cRsDate = Date.Now.ToString("yyyy/MM/dd", engDateFormat)
        '    cRsTime = Date.Now.ToString("HH:mm:ss", engDateFormat)
        '    cRsCode = Result.Code
        '    cRsDes = Result.Desc
        '    cRsIsError = Result.IsError
        '    cRsErrorMsg = Result.ErrorMessage

        '    MsgBox(Result.Code)
        '    MsgBox(Result.Desc)
        '    MsgBox(Result.IsError)
        '    MsgBox(Result.ErrorMessage)

        'Catch ex As Exception
        '    cRsErrorMsg = "Error for Connect Web Service"
        'End Try
        'KeepLogCheckCard(cRqDate, cRqTime, "CheckCardByCID", "2326048269964509",
        '     TxtWID.Text, "10334245893/04011647", "", "",
        '    "", "", cRsDate, cRsTime,
        '    cRsCode, cRsDes, cRsIsError,
        '    cRsErrorMsg, cUserID)
    End Sub

    Private Sub btnChkIDCard_Click(sender As Object, e As EventArgs) Handles btnChkIDCard.Click
        If Trim(TxRegist.Text) = "" Then
            MsgBox("Please Insert the ID Card Number", MsgBoxStyle.Information)
            TxRegist.Focus()
            Exit Sub
        End If

        If Trim(TxTCustname.Text) = "" Then
            MsgBox("Please Insert the First Name (Thai Language)", MsgBoxStyle.Information)
            TxTCustname.Focus()
            Exit Sub
        End If
        If Trim(TxTLastname.Text) = "" Then
            MsgBox("Please Insert the Last Name (Thai Language)", MsgBoxStyle.Information)
            TxTLastname.Focus()
            Exit Sub
        End If

        If Trim(MaskRegist.Text) = "" Then
            MsgBox("Please Insert the Birth Date", MsgBoxStyle.Information)
            MaskRegist.Focus()
            Exit Sub
        End If

        If rbDep.Checked = True Then
            If MaskLaserNo.MaskFull = False Then
                MsgBox("Please Insert the Laser No", MsgBoxStyle.Information)
                MaskLaserNo.Focus()
                Exit Sub
            End If
        End If

        Me.Cursor = Cursors.WaitCursor

        Dim cNewBirhtDate As String = ""
        'Dim Service As New CapitalLinkService.CapitalLinkService
        'Dim Result As New CapitalLinkService.CardStatusOut
        Dim cDesc As String = ""
        Dim cCode As String = ""
        Dim cFull As String = ""

        Dim cRqDate As String = ""
        Dim cRqTime As String = ""
        Dim cRsDate As String = ""
        Dim cRsTime As String = ""
        Dim cRsCode As String = ""
        Dim cRsDes As String = ""
        Dim cRsIsError As String = ""
        Dim cRsErrorMsg As String = ""
        Try
            If MaskEntry.Checked = True Then
                cNewBirhtDate = MaskRegist.Value.ToString("yyyy/MM/dd", engDateFormat)
            End If
            cNewBirhtDate = Replace(cNewBirhtDate, "/", "")
            cNewBirhtDate = Mid(cNewBirhtDate, 1, 4) + 543 & Mid(cNewBirhtDate, 5, 2) & Mid(cNewBirhtDate, 7, 2)
            cRqDate = Date.Now.ToString("yyyy/MM/dd", engDateFormat)
            cRqTime = Date.Now.ToString("HH:mm:ss", engDateFormat)

            'Result = Service.CheckDOPA(TxRegist.Text, TxTCustname.Text, TxTLastname.Text, cNewBirhtDate, Replace(MaskLaserNo.Text, "-", ""))

            'cRsDate = Date.Now.ToString("yyyy/MM/dd", engDateFormat)
            'cRsTime = Date.Now.ToString("HH:mm:ss", engDateFormat)
            'cRsCode = Result.Code
            'cRsDes = Result.Desc
            'cRsIsError = Result.IsError
            'cRsErrorMsg = Result.ErrorMessage

            'cCode = Result.Code
            'cDesc = Result.Desc
            cFull = cCode + " " + cDesc

            MsgBox(cFull, MsgBoxStyle.Information)
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            '  MsgBox(ex.ToString)
            MsgBox("Error for Connect Web Service", MsgBoxStyle.Critical)
            cRsErrorMsg = "Error for Connect Web Service"
            '  MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
        'KeepLogCheckCard(cRqDate, cRqTime, "CheckCardByLaser", "",
        '     TxRegist.Text, "", TxTCustname.Text, TxTLastname.Text,
        '    cNewBirhtDate, Replace(MaskLaserNo.Text, "-", ""), cRsDate, cRsTime,
        '    cRsCode, cRsDes, cRsIsError, cRsErrorMsg, cUserID)
        Me.Cursor = Cursors.Default

        'If Trim(TxRegist.Text) = "" Then
        '    MsgBox("Please Insert the ID Card Number", MsgBoxStyle.Information)
        '    TxRegist.Focus()
        '    Exit Sub
        'End If

        'If Trim(TxTCustname.Text) = "" Then
        '    MsgBox("Please Insert the First Name (Thai Language)", MsgBoxStyle.Information)
        '    TxTCustname.Focus()
        '    Exit Sub
        'End If
        'If Trim(TxTLastname.Text) = "" Then
        '    MsgBox("Please Insert the Last Name (Thai Language)", MsgBoxStyle.Information)
        '    TxTLastname.Focus()
        '    Exit Sub
        'End If

        'If Trim(MaskRegist.Text) = "" Then
        '    MsgBox("Please Insert the Birth Date", MsgBoxStyle.Information)
        '    MaskRegist.Focus()
        '    Exit Sub
        'End If

        'If rbDep.Checked = True Then
        '    If MaskLaserNo.MaskFull = False Then
        '        MsgBox("Please Insert the Laser No", MsgBoxStyle.Information)
        '        MaskLaserNo.Focus()
        '        Exit Sub
        '    End If
        'End If

        'Me.Cursor = Cursors.WaitCursor

        'Dim cNewBirhtDate As String = ""
        'Dim Service As New CheckCardService.CheckCardBankService
        'Dim Result As New CheckCardService.CardStatusOut
        'Dim cDesc As String = ""
        'Dim cCode As String = ""
        'Dim cFull As String = ""

        'Dim cRqDate As String = ""
        'Dim cRqTime As String = ""
        'Dim cRsDate As String = ""
        'Dim cRsTime As String = ""
        'Dim cRsCode As String = ""
        'Dim cRsDes As String = ""
        'Dim cRsIsError As String = ""
        'Dim cRsErrorMsg As String = ""
        'Try
        '    If MaskEntry.Checked = True Then
        '        cNewBirhtDate = MaskRegist.Value.ToString("yyyy/MM/dd", engDateFormat)
        '    End If
        '    cNewBirhtDate = Replace(cNewBirhtDate, "/", "")
        '    cNewBirhtDate = Mid(cNewBirhtDate, 1, 4) + 543 & Mid(cNewBirhtDate, 5, 2) & Mid(cNewBirhtDate, 7, 2)
        '    cRqDate = Date.Now.ToString("yyyy/MM/dd", engDateFormat)
        '    cRqTime = Date.Now.ToString("HH:mm:ss", engDateFormat)

        '    Result = Service.CheckCardByLaser(TxRegist.Text, TxTCustname.Text, TxTLastname.Text, cNewBirhtDate, Replace(MaskLaserNo.Text, "-", ""))

        '    cRsDate = Date.Now.ToString("yyyy/MM/dd", engDateFormat)
        '    cRsTime = Date.Now.ToString("HH:mm:ss", engDateFormat)
        '    cRsCode = Result.Code
        '    cRsDes = Result.Desc
        '    cRsIsError = Result.IsError
        '    cRsErrorMsg = Result.ErrorMessage

        '    cCode = Result.Code
        '    cDesc = Result.Desc
        '    cFull = cCode + " " + cDesc

        '    MsgBox(cFull, MsgBoxStyle.Information)
        'Catch ex As Exception
        '    Me.Cursor = Cursors.Default
        '    MsgBox("Error for Connect Web Service", MsgBoxStyle.Critical)
        '    cRsErrorMsg = "Error for Connect Web Service"
        'End Try
        'KeepLogCheckCard(cRqDate, cRqTime, "CheckCardByLaser", "",
        '     TxRegist.Text, "", TxTCustname.Text, TxTLastname.Text,
        '    cNewBirhtDate, Replace(MaskLaserNo.Text, "-", ""), cRsDate, cRsTime,
        '    cRsCode, cRsDes, cRsIsError, cRsErrorMsg, cUserID)
        'Me.Cursor = Cursors.Default
    End Sub

    Private Sub TxSharedper_TextChanged(sender As Object, e As EventArgs) Handles TxSharedper.TextChanged

    End Sub

    Private Sub TxRegCap_TextChanged(sender As Object, e As EventArgs) Handles TxRegCap.TextChanged

    End Sub

    Private Sub TxRegCap_TabIndexChanged(sender As Object, e As EventArgs) Handles TxRegCap.TabIndexChanged

    End Sub

    Private Sub TxRegist_TextChanged(sender As Object, e As EventArgs) Handles TxRegist.TextChanged

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Try
        '    Dim Service2 As New CapitalLinkService.CapitalLinkService
        '    Dim result2 As String
        '    result2 = Service2.HelloWorld()
        '    MsgBox(result2)
        'Catch
        '    MsgBox("Error for Connect Web Service", MsgBoxStyle.Critical)
        'End Try
        'Exit Sub
        If Trim(TxRegist.Text) = "" Then
            MsgBox("Please Insert the ID Card Number", MsgBoxStyle.Information)
            TxRegist.Focus()
            Exit Sub
        End If

        If Trim(TxTCustname.Text) = "" Then
            MsgBox("Please Insert the First Name (Thai Language)", MsgBoxStyle.Information)
            TxTCustname.Focus()
            Exit Sub
        End If
        If Trim(TxTLastname.Text) = "" Then
            MsgBox("Please Insert the Last Name (Thai Language)", MsgBoxStyle.Information)
            TxTLastname.Focus()
            Exit Sub
        End If

        If Trim(MaskRegist.Text) = "" Then
            MsgBox("Please Insert the Birth Date", MsgBoxStyle.Information)
            MaskRegist.Focus()
            Exit Sub
        End If

        If rbDep.Checked = True Then
            If MaskLaserNo.MaskFull = False Then
                MsgBox("Please Insert the Laser No", MsgBoxStyle.Information)
                MaskLaserNo.Focus()
                Exit Sub
            End If
        End If

        Me.Cursor = Cursors.WaitCursor

        Dim cNewBirhtDate As String = ""
        'Dim Service As New CapitalLinkService.CapitalLinkService
        'Dim Result As New CapitalLinkService.CardStatusOut
        Dim cDesc As String = ""
        Dim cCode As String = ""
        Dim cFull As String = ""

        Dim cRqDate As String = ""
        Dim cRqTime As String = ""
        Dim cRsDate As String = ""
        Dim cRsTime As String = ""
        Dim cRsCode As String = ""
        Dim cRsDes As String = ""
        Dim cRsIsError As String = ""
        Dim cRsErrorMsg As String = ""
        Try
            If MaskEntry.Checked = True Then
                cNewBirhtDate = MaskRegist.Value.ToString("yyyy/MM/dd", engDateFormat)
            End If
            cNewBirhtDate = Replace(cNewBirhtDate, "/", "")
            cNewBirhtDate = Mid(cNewBirhtDate, 1, 4) + 543 & Mid(cNewBirhtDate, 5, 2) & Mid(cNewBirhtDate, 7, 2)
            cRqDate = Date.Now.ToString("yyyy/MM/dd", engDateFormat)
            cRqTime = Date.Now.ToString("HH:mm:ss", engDateFormat)

            'Result = Service.CheckDOPA(TxRegist.Text, TxTCustname.Text, TxTLastname.Text, cNewBirhtDate, Replace(MaskLaserNo.Text, "-", ""))

            cRsDate = Date.Now.ToString("yyyy/MM/dd", engDateFormat)
            cRsTime = Date.Now.ToString("HH:mm:ss", engDateFormat)
            'cRsCode = Result.Code
            'cRsDes = Result.Desc
            'cRsIsError = Result.IsError
            'cRsErrorMsg = Result.ErrorMessage

            'cCode = Result.Code
            'cDesc = Result.Desc
            cFull = cCode + " " + cDesc

            MsgBox(cFull, MsgBoxStyle.Information)
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            '  MsgBox(ex.ToString)
            MsgBox("Error for Connect Web Service", MsgBoxStyle.Critical)
            cRsErrorMsg = "Error for Connect Web Service"
            '  MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
        'KeepLogCheckCard(cRqDate, cRqTime, "CheckCardByLaser", "",
        '     TxRegist.Text, "", TxTCustname.Text, TxTLastname.Text,
        '    cNewBirhtDate, Replace(MaskLaserNo.Text, "-", ""), cRsDate, cRsTime,
        '    cRsCode, cRsDes, cRsIsError, cRsErrorMsg, cUserID)
        Me.Cursor = Cursors.Default
    End Sub

End Class