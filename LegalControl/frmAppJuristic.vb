Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO
Imports Syncfusion.DocIO.DLS

Public Class frmAppJuristic
    'Dim cCurrentRow As Integer = 0
    'Dim seleItem As ListViewItem
    'Dim cInitCbo As Boolean
    Dim _FindId As String
    ' dim for report
    Dim zBuildNo As String = ""
    Dim zRawang As String = ""
    Dim zLandNo As String = ""
    Dim zDeedNo As String = ""
    Dim zPageNo As String = ""
    Dim zRegistNo As String = ""
    Dim zSurveyPage As String = ""
    Dim zBookNo As String = ""
    Dim zRai As String = ""
    Dim zNgan As String = ""
    Dim zWa As String = ""
    Dim cCount As Integer

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property

    Private Sub GetProv3()
        Dim cDBTable As String = "mProvince"
        Dim cFieldID As String = "ProvID"
        Dim cFieldName As String = "ProvName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbProv1.DataSource = ds1.Tables(0)
        CmbProv1.ValueMember = cFieldID
        CmbProv1.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub
    Private Sub CmbProv1_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbProv1.SelectedValueChanged
        GetAumper3()
    End Sub
    Private Sub GetAumper3()
        Dim cDBTable As String = "mAumper"
        Dim cFieldID As String = "AumperID"
        Dim cFieldName As String = "AumperName"
        Dim cAum1 As String = ""
        If CmbProv1.SelectedIndex > 0 Then cAum1 = CmbProv1.SelectedValue
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
           & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where ProvID='" & cAum1 & "' "
        ds1 = GetExecuteDataSet(cSql)
        CmbAump1.DataSource = ds1.Tables(0)
        CmbAump1.ValueMember = cFieldID
        CmbAump1.DisplayMember = cFieldName
        CmbTumb1.SelectedIndex = -1
        ds1.Dispose()

    End Sub

    Private Sub CmbAump1_LostFocus(sender As Object, e As EventArgs) Handles CmbAump1.LostFocus
        GetTambon3()
    End Sub

    Private Sub GetTambon3()
        Dim cDBTable As String = "mTambon"
        Dim cFieldID As String = "TambonID"
        Dim cFieldName As String = "TambonName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable _
            & " where ProvID='" & CmbProv1.SelectedValue & "' and AumperID='" & CmbAump1.SelectedValue & "'"
        ds1 = GetExecuteDataSet(cSql)
        CmbTumb1.DataSource = ds1.Tables(0)
        CmbTumb1.ValueMember = cFieldID
        CmbTumb1.DisplayMember = cFieldName
        CmbTumb1.SelectedIndex = -1
        ds1.Dispose()

    End Sub
    Private Sub GetProv4()
        Dim cDBTable As String = "mProvince"
        Dim cFieldID As String = "ProvID"
        Dim cFieldName As String = "ProvName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbProv2.DataSource = ds1.Tables(0)
        CmbProv2.ValueMember = cFieldID
        CmbProv2.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub
    Private Sub CmbProv2_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbProv2.SelectedValueChanged
        GetAumper4()
    End Sub
    Private Sub GetAumper4()
        Dim cDBTable As String = "mAumper"
        Dim cFieldID As String = "AumperID"
        Dim cFieldName As String = "AumperName"
        Dim cAum1 As String = ""
        If CmbProv2.SelectedIndex > 0 Then cAum1 = CmbProv2.SelectedValue
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
           & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where ProvID='" & cAum1 & "' "
        ds1 = GetExecuteDataSet(cSql)
        CmbAump2.DataSource = ds1.Tables(0)
        CmbAump2.ValueMember = cFieldID
        CmbAump2.DisplayMember = cFieldName
        CmbTumb2.SelectedIndex = -1
        ds1.Dispose()

    End Sub

    Private Sub CmbAump2_LostFocus(sender As Object, e As EventArgs) Handles CmbAump2.LostFocus
        GetTambon4()
    End Sub

    Private Sub GetTambon4()
        Dim cDBTable As String = "mTambon"
        Dim cFieldID As String = "TambonID"
        Dim cFieldName As String = "TambonName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable _
            & " where ProvID='" & CmbProv2.SelectedValue & "' and AumperID='" & CmbAump2.SelectedValue & "'"
        ds1 = GetExecuteDataSet(cSql)
        CmbTumb2.DataSource = ds1.Tables(0)
        CmbTumb2.ValueMember = cFieldID
        CmbTumb2.DisplayMember = cFieldName
        CmbTumb2.SelectedIndex = -1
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
    Private Sub GetApplyType()
        Dim cDBTable As String = "mLoanRequest"
        Dim cFieldID As String = "LoanReqType"
        Dim cFieldName As String = "LoanReqName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",LoanReqType +':'+ LoanReqName " & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbLoanReq.DataSource = ds1.Tables(0)
        CmbLoanReq.ValueMember = cFieldID
        CmbLoanReq.DisplayMember = cFieldName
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

    'Private Sub GetCollSet()
    '    Dim cDBTable As String = "pAppJuPending"
    '    Dim cFieldID As String = "JurisSeq"
    '    'Dim cFieldName As String = "SysString"
    '    cSql = "select 0,'' " & cFieldID & " Union " _
    '        & "Select Distinct 1,convert(VARCHAR(50),JurisSeq,128) as " & cFieldID & " from " & cDBTable
    '    'cSql = "select Distinct UserRoleID  " & cFieldID & " from " & cDBTable & " "
    '    ds1 = GetExecuteDataSet(cSql)
    '    cmbCollSet.DataSource = ds1.Tables(0)
    '    cmbCollSet.ValueMember = cFieldID
    '    cmbCollSet.DisplayMember = cFieldID
    '    ds1.Dispose()
    'End Sub
    Private Sub ClearCland()
        txtLdeedNo.Text = ""
        txtRawang.Text = ""
        txtLandNo.Text = ""
        txtSurvey.Text = ""
        txtBook.Text = ""
        txtPage.Text = ""
        txtProv2.Text = ""
        txtProvName2.Text = ""
        txtAum2.Text = ""
        txtAumName2.Text = ""
        txtTum2.Text = ""
        txtTumName2.Text = ""
        txtMoo.Text = ""
        txtRoad.Text = ""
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
    End Sub
    Private Sub ClearOther()
        txtCoRefNo.Text = ""
        txtCoDetail.Text = ""
        txtCoValue.Text = ""
    End Sub
    Private Sub ClearCollMain()
        txtCollNo2.Text = ""
        CmbCollType.SelectedIndex = -1
        CmbCollPaper.SelectedIndex = -1
        txtCollValue.Text = ""
        TabInput.SelectedIndex = 0
    End Sub
    Private Sub ShowCollList()
        Dim dtd As New DataTable
        Dim cLevel As String = ""
        Dim cCollType As String = ""
        dgvListColl.Rows.Clear()

        With dgvListColl
            cSql = "Select *,e.Tambol as Tambolname,e.Aumphur as AumphurName,e.Province as ProvinceName,b.PledgeStatus as Pstatus,d.HolderCif as HoldCIF " _
                 & "from  pAppCollateral as a left outer join  pCollatMain as b on a.CollNo = b.CollNo  left outer join " _
                 & " mColltype as c on b.CollType = c.CollID inner join" _
                 & " view_jurislandcondo as d on b.collno = d.collno inner join" _
                 & " View_Collateral as e on d.collno = e.collno " _
                 & "where a.AppID ='" & lblAppID.Text & "' "
            dtd = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtd.Rows.Count - 1

                If IsDBNull(dtd.Rows(i).Item("CollLevel")) Then
                    cLevel = ""
                ElseIf ChkDBNull(dtd.Rows(i).Item("CollLevel")) = "1" Then
                    cLevel = "หลักประกันหลัก"
                ElseIf ChkDBNull(dtd.Rows(i).Item("CollLevel")) = "2" Then
                    cLevel = "หลักประกันรอง"
                End If

                If IsDBNull(dtd.Rows(i).Item("CollType1")) Then
                    cCollType = ""
                ElseIf chkDBNull(dtd.Rows(i).Item("CollType1")) = "1001" Then
                    cCollType = "ที่ดิน"
                ElseIf chkDBNull(dtd.Rows(i).Item("CollType1")) = "1002" Then
                    cCollType = "ที่ดินพร้อมสิ่งปลูกสร้าง"
                ElseIf chkDBNull(dtd.Rows(i).Item("CollType1")) = "1003" Then
                    cCollType = "คอนโด"
                End If

                If dtd.Rows.Count > 0 Then
                    .Rows.Add(dtd.Rows(i).Item("CollNo"), chkDBNull(dtd.Rows(i).Item("HoldCIF")), chkDBNull(dtd.Rows(i).Item("CollReferNo")),
                              chkDBNull(dtd.Rows(i).Item("DeedNo")), chkDBNull(dtd.Rows(i).Item("LandNo")), chkDBNull(dtd.Rows(i).Item("SurveyPage")),
                              chkDBNull(dtd.Rows(i).Item("Tambolname")), chkDBNull(dtd.Rows(i).Item("Tambol")),
                              chkDBNull(dtd.Rows(i).Item("AumphurName")), chkDBNull(dtd.Rows(i).Item("Aumphur")),
                              chkDBNull(dtd.Rows(i).Item("ProvinceName")), chkDBNull(dtd.Rows(i).Item("Province")),
                              cLevel, cCollType, chkDBNull(dtd.Rows(i).Item("CollType1")), chkDBNull(dtd.Rows(i).Item("Pstatus")), chkDBNull(dtd.Rows(i).Item("Rawang")),
                               chkDBNull(dtd.Rows(i).Item("RoomNo")), chkDBNull(dtd.Rows(i).Item("FloorNo")), chkDBNull(dtd.Rows(i).Item("BuildNo")),
                               chkDBNull(dtd.Rows(i).Item("RegistNo")), chkDBNull(dtd.Rows(i).Item("Area")))
                End If

                dtd.Dispose()
            Next
        End With
    End Sub
    Private Sub ShowdataBuild()
        Dim dtb As New DataTable
        dgvLand.Rows.Clear()
        With dgvLand
            cSql = "Select * from  pCollatSubLand where CIFNo ='" & txtCustID.Text & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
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

    Private Sub ShowSelectedColl()
        Dim dtb As New DataTable
        Dim cMortName As String = ""

        dgvSelectedColl.Rows.Clear()
        With dgvSelectedColl
            cSql = "Select *,c.Tambol as Tambolname,c.Aumphur as AumphurName,c.Province as ProvinceName,a.PledgeStatus as Pstats,a.HolderCIF as HoldCIF,b.CollType as vCollType " _
                 & "from  pAppJuPending as a left outer join view_jurislandcondo as b on a.collno = b.collno inner join" _
                 & " View_Collateral as c on b.collno = c.collno " _
                 & "where a.ConID ='" & lblConNo.Text & "'"
            'cSql = "Select * from  pAppJuPending where ConID ='" & Trim(lblConNo.Text) & "' "
            dtb = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtb.Rows.Count - 1

                If IsDBNull(dtb.Rows(i).Item("JurisType")) Then
                    cMortName = ""
                ElseIf ChkDBNull(dtb.Rows(i).Item("JurisType")) = "M" Then
                    cMortName = "จำนองหลัก"
                ElseIf ChkDBNull(dtb.Rows(i).Item("JurisType")) = "S" Then
                    cMortName = "จำนองเพิ่ม"
                End If

                If dtb.Rows.Count > 0 Then
                    .Rows.Add(dtb.Rows(i).Item("JurisSeq"), dtb.Rows(i).Item("HoldCIF"), dtb.Rows(i).Item("CollNo"),
                    ChkDBNull(dtb.Rows(i).Item("CollRefNo")), dtb.Rows(i).Item("JurisType"), cMortName, dtb.Rows(i).Item("DeedNo"),
                    dtb.Rows(i).Item("Landno"), dtb.Rows(i).Item("SurveyPage"), dtb.Rows(i).Item("Tambolname"), dtb.Rows(i).Item("AumphurName"),
                    dtb.Rows(i).Item("ProvinceName"), dtb.Rows(i).Item("Pstats"), dtb.Rows(i).Item("vCollType"), ChkDBNull(dtb.Rows(i).Item("Rawang")),
                               ChkDBNull(dtb.Rows(i).Item("RoomNo")), ChkDBNull(dtb.Rows(i).Item("FloorNo")), ChkDBNull(dtb.Rows(i).Item("BuildNo")),
                               ChkDBNull(dtb.Rows(i).Item("RegistNo")), ChkDBNull(dtb.Rows(i).Item("Area")))
                End If
                dtb.Dispose()
            Next
        End With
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
                cName = "2: ดอกเบี้ย"
            ElseIf cName = "2" Then
                cName = "3: เงินต้น"
            End If
        End If
        dtName.Dispose()
        Return cName
    End Function
    Private Sub ShowIntRate()
        Dim PayTypeName As String = ""


        Dim dtd As New DataTable
        dgvIntRate.Rows.Clear()
        With dgvIntRate
            cSql = "Select * from  pAppInterestRate where AppID ='" & lblAppID.Text & "' "
            dtd = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dtd.Rows.Count - 1

                If IsDBNull(dtd.Rows(i).Item("PayType")) Then
                    PayTypeName = ""
                Else
                    PayTypeName = GetPayName(dtd.Rows(i).Item("PayType"))
                End If


                If dtd.Rows.Count > 0 Then

                    .Rows.Add(dtd.Rows(i).Item("NoMonth"), dtd.Rows(i).Item("MinNo"), dtd.Rows(i).Item("MaxNo"), dtd.Rows(i).Item("PayType"),
                    PayTypeName, dtd.Rows(i).Item("RateType"), dtd.Rows(i).Item("BaseIntRate"), dtd.Rows(i).Item("Spread"), dtd.Rows(i).Item("IntRate"),
                    ShowNumber(dtd.Rows(i).Item("PeriodAmt")))

                End If
                If FindId = "LEGAL" Then
                    dgvIntRate.Columns(10).Visible = False
                End If
                dtd.Dispose()
            Next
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

    Private Sub ShowInform()
        Dim dti As New DataTable
        DgvJuDInform.Rows.Clear()
        With DgvJuDInform
            cSql = "Select * from  pAppJuristicDelay where AppID ='" & lblAppID.Text & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dti = GetExecuteDataTable1(cSql)
            Dim i As Integer = 0
            For i = 0 To dti.Rows.Count - 1

                Dim cnewdate1 As String = ""
                Dim cHis1 As String = ""
                If Not IsDBNull(dti.Rows(i).Item("InformDate")) Then
                    Dim dDate1 As Date = CDate(dti.Rows(i).Item("InformDate"))
                    cHis1 = dDate1.ToString("yyyyMMdd", engDateFormat)
                    cnewdate1 = ShowDateTH(cHis1)
                Else
                    cnewdate1 = ""
                End If

                'Dim cnewdate1 As String = ""
                'Dim cDate1 As String = ""
                'If Not IsDBNull(dti.Rows(i).Item("InformDate")) Then
                '    cDate1 = CDate(dti.Rows(i).Item("InformDate")).ToString("yyyy-MM-dd", engDateFormat)
                '    cnewdate1 = CType(cDate1, DateTime).AddYears(543).ToString("dd/MM/yyyy")
                '    cnewdate1 = Replace(cnewdate1, "-", "/")
                'Else
                '    cnewdate1 = ""
                'End If

                Dim cnewdate2 As String = ""
                Dim cHis2 As String = ""
                If Not IsDBNull(dti.Rows(i).Item("NewDate")) Then
                    Dim dDate2 As Date = CDate(dti.Rows(i).Item("NewDate"))
                    cHis2 = dDate2.ToString("yyyyMMdd", engDateFormat)
                    cnewdate2 = ShowDateTH(cHis2)
                Else
                    cnewdate2 = ""
                End If

                'Dim cnewdate2 As String = ""
                'Dim cDate2 As String = ""
                'If Not IsDBNull(dti.Rows(i).Item("NewDate")) Then
                '    cDate2 = CDate(dti.Rows(i).Item("NewDate")).ToString("yyyy-MM-dd", engDateFormat)
                '    cnewdate2 = CType(cDate2, DateTime).AddYears(543).ToString("dd/MM/yyyy")
                '    cnewdate2 = Replace(cnewdate2, "-", "/")
                'Else
                '    cnewdate2 = ""
                'End If

                If dti.Rows.Count > 0 Then
                    .Rows.Add(dti.Rows(i).Item("SeqNo"), cnewdate1, cnewdate2, dti.Rows(i).Item("Remark"))
                End If
                'If FindId = "LEGAL" Then
                '    dgvSelectColl.Columns(3).Visible = False
                'End If
                dti.Dispose()
            Next
        End With
    End Sub
    Public Sub LockPanelInt()
        txtNoMonth.Enabled = False
        CmbIntRate2.Enabled = False
        txtBaseInt.Enabled = False
        CmbPayType2.Enabled = False
        txtMinNo.Enabled = False
        txtMaxNo.Enabled = False
        txtSpread2.Enabled = False
        txtIntRate.Enabled = False
        txtIntPeAmt.Enabled = False
        CmdInsertDate.Enabled = False
    End Sub
    Private Sub FrmAppOpen_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        TabLGForm.Controls.Remove(TabFree)

        If FindId = "LEGAL" Then
            LabelHead.Text = "   Property Pledgement"

            dgvListColl.Enabled = True
            'TxtLawName2.ReadOnly = True

            PanelCustomer.Enabled = False

            TCollDetail.Enabled = False
            PanelAppInfo.Enabled = False


            PanelBorrow.Enabled = False
            cmdFindCust.Enabled = False
            MaskAppDate.Enabled = False
            CmbLoanOff.Enabled = False
            PanelJudge.Enabled = False
            LockPanelInt()

            PanelMulti.Enabled = True
            TabFree.Enabled = False

            btnJuD1.Enabled = False
            btnJuD2.Enabled = False
            btnJuD3.Enabled = False
            btnJuD4.Enabled = False
            btnJuD5.Enabled = False
            btnJuD6.Enabled = False
            btnSaveJuDAdden.Enabled = False
            btnPrintAddendum.Enabled = False
            btnPrintJuD1.Enabled = False
            btnPrintJuD2.Enabled = False
            btnPrintContract.Enabled = False
            btnPrintMemo.Enabled = False
            btnPrintRecord1.Enabled = False
            btnPrintRecord2.Enabled = False
        End If

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub cmdFindCust_Click(sender As Object, e As EventArgs) Handles cmdFindCust.Click
        Dim frmFind As New frmFindCIF
        frmFind.FindId = FindId
        Dim result As DialogResult = frmFind.ShowDialog()
        If result = DialogResult.OK Then
            txtCustID.Text = frmFind.FindId
            'txtCustName.Text = frmFind.FindName
            txtCustID.Focus()

        End If

    End Sub
    Private Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
    End Sub
    Private Sub MaskMemo1_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskMemo1.MouseDown
        If MaskMemo1.Checked = False Then ClsDTP(MaskMemo1)
    End Sub

    Private Sub MaskMemo1_ValueChanged(sender As Object, e As EventArgs) Handles MaskMemo1.ValueChanged
        If MaskMemo1.Checked = False Then
            MaskMemo1.CustomFormat = " "
            MaskMemo1.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskMemo1.Value.Year
            Dim yTH As String = ""
            MaskMemo1.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskMemo1.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskMemo1.CustomFormat = yTH
        End If
    End Sub
    Private Sub MaskMemo2_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskMemo2.MouseDown
        If MaskMemo2.Checked = False Then ClsDTP(MaskMemo2)
    End Sub

    Private Sub MaskMemo2_ValueChanged(sender As Object, e As EventArgs) Handles MaskMemo2.ValueChanged
        If MaskMemo2.Checked = False Then
            MaskMemo2.CustomFormat = " "
            MaskMemo2.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskMemo2.Value.Year
            Dim yTH As String = ""
            MaskMemo2.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskMemo2.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskMemo2.CustomFormat = yTH
        End If
    End Sub
    Private Sub MaskMemo3_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskMemo3.MouseDown
        If MaskMemo3.Checked = False Then ClsDTP(MaskMemo3)
    End Sub

    Private Sub MaskMemo3_ValueChanged(sender As Object, e As EventArgs) Handles MaskMemo3.ValueChanged
        If MaskMemo3.Checked = False Then
            MaskMemo3.CustomFormat = " "
            MaskMemo3.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskMemo3.Value.Year
            Dim yTH As String = ""
            MaskMemo3.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskMemo3.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskMemo3.CustomFormat = yTH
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

    Private Sub MaskJuDet2Mort_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskJuDet2Mort.MouseDown
        If MaskJuDet2Mort.Checked = False Then ClsDTP(MaskJuDet2Mort)
    End Sub

    Private Sub MaskJuDet2Mort_ValueChanged(sender As Object, e As EventArgs) Handles MaskJuDet2Mort.ValueChanged
        If MaskJuDet2Mort.Checked = False Then
            MaskJuDet2Mort.CustomFormat = " "
            MaskJuDet2Mort.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskJuDet2Mort.Value.Year
            Dim yTH As String = ""
            MaskJuDet2Mort.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskJuDet2Mort.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskJuDet2Mort.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskJuDet2MortReceive_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskJuDet2MortReceive.MouseDown
        If MaskJuDet2MortReceive.Checked = False Then ClsDTP(MaskJuDet2MortReceive)
    End Sub

    Private Sub MaskJuDet2MortReceive_ValueChanged(sender As Object, e As EventArgs) Handles MaskJuDet2MortReceive.ValueChanged
        If MaskJuDet2MortReceive.Checked = False Then
            MaskJuDet2MortReceive.CustomFormat = " "
            MaskJuDet2MortReceive.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskJuDet2MortReceive.Value.Year
            Dim yTH As String = ""
            MaskJuDet2MortReceive.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskJuDet2MortReceive.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskJuDet2MortReceive.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskJuDet3Mort_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskJuDet3Mort.MouseDown
        If MaskJuDet3Mort.Checked = False Then ClsDTP(MaskJuDet3Mort)
    End Sub

    Private Sub MaskJuDet3Mort_ValueChanged(sender As Object, e As EventArgs) Handles MaskJuDet3Mort.ValueChanged
        If MaskJuDet3Mort.Checked = False Then
            MaskJuDet3Mort.CustomFormat = " "
            MaskJuDet3Mort.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskJuDet3Mort.Value.Year
            Dim yTH As String = ""
            MaskJuDet3Mort.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskJuDet3Mort.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskJuDet3Mort.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskJuDet3MortReceive_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskJuDet3MortReceive.MouseDown
        If MaskJuDet3MortReceive.Checked = False Then ClsDTP(MaskJuDet3MortReceive)
    End Sub

    Private Sub MaskJuDet3MortReceive_ValueChanged(sender As Object, e As EventArgs) Handles MaskJuDet3MortReceive.ValueChanged
        If MaskJuDet3MortReceive.Checked = False Then
            MaskJuDet3MortReceive.CustomFormat = " "
            MaskJuDet3MortReceive.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskJuDet3MortReceive.Value.Year
            Dim yTH As String = ""
            MaskJuDet3MortReceive.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskJuDet3MortReceive.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskJuDet3MortReceive.CustomFormat = yTH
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

    Private Sub maskju_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskJu.MouseDown
        If MaskJu.Checked = False Then ClsDTP(MaskJu)
    End Sub

    Private Sub MaskJu_ValueChanged(sender As Object, e As EventArgs) Handles MaskJu.ValueChanged
        If MaskJu.Checked = False Then
            MaskJu.CustomFormat = " "
            MaskJu.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskJu.Value.Year
            Dim yTH As String = ""
            MaskJu.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskJu.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskJu.CustomFormat = yTH
        End If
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

    Private Sub MaskMeeting_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskMeeting.MouseDown
        If MaskMeeting.Checked = False Then ClsDTP(MaskMeeting)
    End Sub

    Private Sub MaskMeeting_ValueChanged(sender As Object, e As EventArgs) Handles MaskMeeting.ValueChanged
        If MaskMeeting.Checked = False Then
            MaskMeeting.CustomFormat = " "
            MaskMeeting.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskMeeting.Value.Year
            Dim yTH As String = ""
            MaskMeeting.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskMeeting.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskMeeting.CustomFormat = yTH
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
        End If
    End Sub

    Private Sub MaskExpiry_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskExpiry.MouseDown
        If MaskExpiry.Checked = False Then ClsDTP(MaskExpiry)
    End Sub

    Private Sub MaskExpiry_ValueChanged(sender As Object, e As EventArgs) Handles MaskExpiry.ValueChanged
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

    Private Sub MaskJudAdd_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskJudAdd.MouseDown
        If MaskJudAdd.Checked = False Then ClsDTP(MaskJudAdd)
    End Sub

    Private Sub MaskJudAdd_ValueChanged(sender As Object, e As EventArgs) Handles MaskJudAdd.ValueChanged
        If MaskJudAdd.Checked = False Then
            MaskJudAdd.CustomFormat = " "
            MaskJudAdd.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskJudAdd.Value.Year
            Dim yTH As String = ""
            MaskJudAdd.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskJudAdd.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskJudAdd.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskJudAdd2_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskJudAdd2.MouseDown
        If MaskJudAdd2.Checked = False Then ClsDTP(MaskJudAdd2)
    End Sub

    Private Sub MaskJudAdd2_ValueChanged(sender As Object, e As EventArgs) Handles MaskJudAdd2.ValueChanged
        If MaskJudAdd2.Checked = False Then
            MaskJudAdd2.CustomFormat = " "
            MaskJudAdd2.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskJudAdd2.Value.Year
            Dim yTH As String = ""
            MaskJudAdd2.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskJudAdd2.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskJudAdd2.CustomFormat = yTH
        End If
    End Sub


    Private Sub btnlaw_Click(sender As Object, e As EventArgs) Handles btnlaw.Click


        Dim frm As New frmFindData
        frm.GroupID = "ค้นหารายชื่อ"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtLawID.Text = frm.FindId
            TxtLawName.Text = frm.FindName
            btnlaw.Focus()
        End If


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
    Public Sub LoadApp(as_Code As String)
        Dim dtc As New DataTable
        lblAppID.Text = as_Code

        GetProv3()
        GetProv4()

        GetIntRate1()
        GetIntRate2()
        GetCollType()
        GetCollPaper()

        PanelMulti.Enabled = False
        'PanelInstal.Enabled = False

        PanelLand.Enabled = False
        PanelCondo.Enabled = False
        PanelOther.Enabled = False

        ClsDTP(MaskAppDate)

        ClsDTP(MaskLegal)

        ClsDTP(MaskJuDet2Mort)
        ClsDTP(MaskJuDet2MortReceive)
        ClsDTP(MaskJuDet3Mort)
        ClsDTP(MaskJuDet3MortReceive)

        ClsDTP(MaskStart)
        ClsDTP(MaskExpiry)
        ClsDTP(MaskSign)
        ClsDTP(MaskFirstPay)

        ClsDTP(MaskJu)
        ClsDTP(MaskFinish)

        ClsDTP(MaskInform)

        ClsDTP(MaskNew)

        ClsDTP(MaskMeeting)

        ClsDTP(MaskJudAdd)
        ClsDTP(MaskJudAdd2)

        ClsDTP(MaskMemo1)

        ClsDTP(MaskMemo2)

        ClsDTP(MaskMemo3)

        GetApplyType()
        GetLoanType()
        GetLoanPurpose()
        GetLoanOfficer()
        GetCollHire()


        Dim GReason As String = ""


        cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "

        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            If Not IsDBNull(dtc.Rows(0).Item("AppDate")) Then
                MaskAppDate.Checked = True
                MaskAppDate.Value = dtc.Rows(0).Item("AppDate")
            Else
                ClsDTP(MaskAppDate)
            End If
            'conid
            txtStatus.Text = ChkDBNull(dtc.Rows(0).Item("AppStatus").ToString)
            'supstatus

            'txtCustID.Text = ChkDBNull(dtc.Rows(0).Item("AppCIFNo").ToString)
            txtCIFid.Text = ChkDBNull(dtc.Rows(0).Item("AppCIFNo").ToString)

            If IsDBNull(dtc.Rows(0).Item("AppLO")) Then
                CmbLoanOff.SelectedIndex = -1
            Else
                CmbLoanOff.SelectedValue = (dtc.Rows(0).Item("AppLO"))
            End If

            lblConNo.Text = ChkDBNull(dtc.Rows(0).Item("ConID").ToString)

            'TAB app detail

            If IsDBNull(dtc.Rows(0).Item("ApplyType")) Then
                CmbLoanReq.SelectedIndex = -1
            Else
                CmbLoanReq.SelectedValue = (dtc.Rows(0).Item("ApplyType"))
            End If

            If IsDBNull(dtc.Rows(0).Item("LoanType")) Then
                CmbLoanType.SelectedIndex = -1
            Else
                CmbLoanType.SelectedValue = (dtc.Rows(0).Item("LoanType"))
            End If

            If IsDBNull(dtc.Rows(0).Item("LoanPurpose")) Then
                CmbLoanPurpose.SelectedIndex = -1
            Else
                CmbLoanPurpose.SelectedValue = (dtc.Rows(0).Item("LoanPurpose"))
            End If

            If IsDBNull(dtc.Rows(0).Item("CollAcceptCode")) Then
                CmbCollReq.SelectedIndex = -1
            Else
                CmbCollReq.SelectedValue = (dtc.Rows(0).Item("CollAcceptCode"))
            End If

            txtAppPrice.Text = ChkNumber(dtc.Rows(0).Item("CollValue").ToString)
            txtAppAmount.Text = ChkNumber(dtc.Rows(0).Item("LoanAmount").ToString)
            txtAppAmount.Text = ChkNumber(dtc.Rows(0).Item("LoanBalance").ToString)
            'startdate
            'expdate
            txtPeriod.Text = ChkDBNull(dtc.Rows(0).Item("LoanMonth").ToString)

            txtReferID.Text = ChkDBNull(dtc.Rows(0).Item("ReferConID").ToString)
            txtReferAmt.Text = ShowNumber(ChkDBNull(dtc.Rows(0).Item("ReferConIDAmt").ToString), 2)

            If Not IsDBNull(dtc.Rows(0).Item("JudgeDate")) Then
                MaskJudge.Checked = True
                MaskJudge.Value = dtc.Rows(0).Item("JudgeDate")
            Else
                ClsDTP(MaskJudge)
            End If

            txtJudgeRem.Text = ChkDBNull(dtc.Rows(0).Item("JudgeRemark").ToString)


            If IsDBNull(dtc.Rows(0).Item("IntMulti")) Then
                ChkMulti.Checked = False

            ElseIf dtc.Rows(0).Item("IntMulti") = "Y" Then

                ChkMulti.Checked = True

                If dgvIntRate.Rows.Count > 0 Then

                    CmbIntRate.SelectedValue = dgvIntRate.Rows(0).Cells(1).Value


                    If IsDBNull(dgvIntRate.Rows(0).Cells(2).Value) = True Then
                        txtRate.Text = ""
                    Else
                        txtRate.Text = dgvIntRate.Rows(0).Cells(2).Value
                    End If

                    If IsDBNull(dgvIntRate.Rows(0).Cells(3).Value) = True Then
                        txtSpread.Text = ""
                    Else
                        txtSpread.Text = ChkNumber(dgvIntRate.Rows(0).Cells(3).Value)
                    End If

                    If IsDBNull(dgvIntRate.Rows(0).Cells(4).Value) = True Then
                        txtIntCur.Text = ""
                    Else
                        txtIntCur.Text = dgvIntRate.Rows(0).Cells(4).Value
                    End If

                    If IsDBNull(dgvIntRate.Rows(0).Cells(5).Value) = True Then
                        txtPeAmount.Text = ""
                    Else
                        txtPeAmount.Text = dgvIntRate.Rows(0).Cells(5).Value
                    End If

                End If

                ShowIntRate()
            ElseIf dtc.Rows(0).Item("IntMulti") = "N" Then

                ChkMulti.Checked = False



                If IsDBNull(dtc.Rows(0).Item("InterestType")) Then
                    CmbIntRate.SelectedIndex = -1
                Else
                    CmbIntRate.SelectedValue = (dtc.Rows(0).Item("InterestType"))
                End If

                txtRate.Text = ShowNumber(ChkDBNull(dtc.Rows(0).Item("IntBaseRate").ToString), 3)
                txtSpread.Text = ShowNumber(ChkDBNull(dtc.Rows(0).Item("IntSpread").ToString), 3)
                txtIntCur.Text = ShowNumber(ChkDBNull(dtc.Rows(0).Item("CurIntRate").ToString), 3)
                txtPeAmount.Text = ShowNumber(ChkDBNull(dtc.Rows(0).Item("PeriodAmount").ToString), 2)
            End If



            If IsDBNull(dtc.Rows(0).Item("PaymentType")) Then
                CmbPayType.SelectedIndex = -1
            Else
                CmbPayType.SelectedIndex = (dtc.Rows(0).Item("PaymentType"))
            End If

            txtPayPeriod.Text = ChkDBNull(dtc.Rows(0).Item("PayIntPeriod").ToString)



            If IsDBNull(dtc.Rows(0).Item("IntPayFlag")) Then
                rbNone.Checked = True
            ElseIf dtc.Rows(0).Item("IntPayFlag") = "N" Then
                rbNone.Checked = True
            ElseIf dtc.Rows(0).Item("IntPayFlag") = "M" Then
                rbMonth.Checked = True
            ElseIf dtc.Rows(0).Item("IntPayFlag") = "D" Then
                rbDis.Checked = True
            End If

            If IsDBNull(dtc.Rows(0).Item("DayofPayment")) Then
                CmbPeriodDay.SelectedIndex = -1
            Else
                CmbPeriodDay.Text = (dtc.Rows(0).Item("DayofPayment"))
            End If

            If IsDBNull(dtc.Rows(0).Item("DrawDownType")) Then
                CmbDrawType.SelectedIndex = -1
            Else
                CmbDrawType.SelectedIndex = (dtc.Rows(0).Item("DrawDownType"))
            End If

            txtAppRem.Text = ChkDBNull(dtc.Rows(0).Item("AppRemark").ToString)

            If Not IsDBNull(dtc.Rows(0).Item("ConSignDate")) Then
                MaskSign.Checked = True
                MaskSign.Value = dtc.Rows(0).Item("ConSignDate")
            Else
                ClsDTP(MaskSign)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("FirstPayDate")) Then
                MaskFirstPay.Checked = True
                MaskFirstPay.Value = dtc.Rows(0).Item("FirstPayDate")
            Else
                ClsDTP(MaskFirstPay)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("StartDate")) Then
                MaskStart.Checked = True
                MaskStart.Value = dtc.Rows(0).Item("StartDate")
            Else
                ClsDTP(MaskStart)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("ExpiryDate")) Then
                MaskExpiry.Checked = True
                MaskExpiry.Value = dtc.Rows(0).Item("ExpiryDate")
            Else
                ClsDTP(MaskExpiry)
            End If

            txtPenalty.Text = ShowNumber(chkNull(dtc.Rows(0).Item("PenaltyRate").ToString), 2)

        End If
        ShowBorrow()

        cSql = "select * from pAppCollateral where AppID='" & Trim(lblAppID.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            ShowCollList()
        End If

        cSql = "Select  Top 1 * from pAppApprove where AppID='" & Trim(lblAppID.Text) & "' order by SeqNo desc "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            If IsDBNull(dtc.Rows(0).Item("AppvReason")) Then
                GReason = ""
            Else
                GReason = GetReason(dtc.Rows(0).Item("AppvReason"))
            End If
        End If

        cSql = "select * from pAppJuPending where ConID='" & Trim(lblConNo.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            ShowSelectedColl()
        End If


        InitJUD()
        'ShowCollList()

    End Sub

    Private Sub txtCustID_TextChanged(sender As Object, e As EventArgs) Handles txtCustID.TextChanged
        Dim dtc As New DataTable

        cSql = "select * from mCollHolder Where HolderID='" & Trim(txtCustID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count <= 0 Then
            If Mid(txtCustID.Text, 1, 1) = "P" Or Mid(txtCustID.Text, 1, 1) = "F" Then
                cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtCustID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtCustName.Text = chkDBNull(dtc.Rows(0).Item("Fullname").ToString)
                End If
            ElseIf Mid(txtCustID.Text, 1, 1) = "C" Then
                cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtCustID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtCustName.Text = chkDBNull(dtc.Rows(0).Item("Cust_Name").ToString)
                End If
            ElseIf Mid(txtCustID.Text, 1, 2) = "LP" Or Mid(txtCustID.Text, 1, 2) = "LF" Then
                cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtCustID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtCustName.Text = chkDBNull(dtc.Rows(0).Item("Fullname").ToString)
                End If
            ElseIf Mid(txtCustID.Text, 1, 2) = "LC" Then
                cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtCustID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtCustName.Text = chkDBNull(dtc.Rows(0).Item("Cust_Name").ToString)
                End If
            End If
        Else
            txtCustName.Text = chkDBNull(dt1.Rows(0).Item("HolderName").ToString)
        End If
    End Sub
    Private Sub ClearLaw()
        TxtLawName.Text = ""
        txtLawIDCard.Text = ""
        txtLawAddress.Text = ""
        txtLawPost.Text = ""
        TxtLawName2.Text = ""

        CmbProv2.SelectedIndex = -1
        CmbAump2.SelectedIndex = -1

        CmbTumb2.SelectedIndex = -1

        txtLawNation1.Text = ""
        txtLawNation2.Text = ""
        txtLawAge.Text = ""
        txtLawParent.Text = ""
        txtLawSoi.Text = ""
        txtLawRoad.Text = ""
        txtLawTel.Text = ""
        txtLawMoo.Text = ""

    End Sub
    Private Sub LockLaw()
        TxtLawName.ReadOnly = True
        txtLawIDCard.ReadOnly = True
        txtLawAddress.ReadOnly = True
        txtLawPost.ReadOnly = True
        TxtLawName2.ReadOnly = True

        CmbProv2.Enabled = False
        CmbAump2.Enabled = False

        CmbTumb2.Enabled = False

        txtLawNation1.ReadOnly = True
        txtLawNation2.ReadOnly = True
        txtLawAge.ReadOnly = True
        txtLawParent.ReadOnly = True
        txtLawSoi.ReadOnly = True
        txtLawRoad.ReadOnly = True
        txtLawTel.ReadOnly = True
        txtLawMoo.ReadOnly = True
    End Sub
    Private Sub UnLockLaw()
        TxtLawName.ReadOnly = False
        txtLawIDCard.ReadOnly = False
        txtLawAddress.ReadOnly = False
        txtLawPost.ReadOnly = False
        TxtLawName2.ReadOnly = True

        CmbProv2.Enabled = True
        CmbAump2.Enabled = True

        CmbTumb2.Enabled = True

        txtLawNation1.ReadOnly = False
        txtLawNation2.ReadOnly = False
        txtLawAge.ReadOnly = False
        txtLawParent.ReadOnly = False
        txtLawSoi.ReadOnly = False
        txtLawRoad.ReadOnly = False
        txtLawTel.ReadOnly = False
        txtLawMoo.ReadOnly = False
    End Sub

    Private Sub txtLawID_TextChanged(sender As Object, e As EventArgs) Handles txtLawID.TextChanged

        cSql = "Select * from mAuthDealer where DealerID ='" & txtLawID.Text & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then

            TxtLawName.Text = ChkDBNull(dt1.Rows(0).Item("DealerName").ToString)


            txtLawIDCard.Text = ChkDBNull(dt1.Rows(0).Item("RegistCardID").ToString)



            txtLawAddress.Text = ChkDBNull(dt1.Rows(0).Item("DealerAddr").ToString)
            txtLawPost.Text = ChkDBNull(dt1.Rows(0).Item("AddrPostCode").ToString)

            If IsDBNull(dt1.Rows(0).Item("AddrProvince")) Then
                CmbProv2.SelectedIndex = -1
            Else
                CmbProv2.SelectedValue = (dt1.Rows(0).Item("AddrProvince"))
            End If
            If IsDBNull(dt1.Rows(0).Item("AddrAumper")) Then
                CmbAump2.SelectedIndex = -1
            Else
                CmbAump2.SelectedValue = (dt1.Rows(0).Item("AddrAumper"))
            End If
            GetTambon4()
            If IsDBNull(dt1.Rows(0).Item("AddrTambon")) Then
                CmbTumb2.SelectedIndex = -1
            Else
                CmbTumb2.SelectedValue = (dt1.Rows(0).Item("AddrTambon"))
            End If
            txtLawNation1.Text = ChkDBNull(dt1.Rows(0).Item("Race").ToString)
            txtLawNation2.Text = ChkDBNull(dt1.Rows(0).Item("Nationality").ToString)
            txtLawAge.Text = ChkDBNull(dt1.Rows(0).Item("Age").ToString)
            txtLawParent.Text = ChkDBNull(dt1.Rows(0).Item("ParentName").ToString)
            txtLawSoi.Text = ChkDBNull(dt1.Rows(0).Item("Alley").ToString)
            txtLawRoad.Text = ChkDBNull(dt1.Rows(0).Item("Road").ToString)
            txtLawTel.Text = ChkDBNull(dt1.Rows(0).Item("Telephone").ToString)
            txtLawMoo.Text = ChkDBNull(dt1.Rows(0).Item("AddrMoo").ToString)
        Else
            ClearLaw()
        End If
        dt1.Dispose()

        If txtLawID.Text = "9999" Then
            TxtLawName.Text = ""
            txtLawIDCard.Text = ""
            txtLawAddress.Text = ""
            txtLawPost.Text = ""
            CmbProv2.SelectedIndex = -1
            CmbAump2.SelectedIndex = -1

            CmbTumb2.SelectedIndex = -1

            txtLawNation1.Text = ""
            txtLawNation2.Text = ""
            txtLawAge.Text = ""
            txtLawParent.Text = ""
            txtLawSoi.Text = ""
            txtLawRoad.Text = ""
            txtLawTel.Text = ""
            txtLawMoo.Text = ""
            UnLockLaw()
        Else
            LockLaw()
        End If




        txtLawID.Focus()
    End Sub

    Private Sub cmdFindBor_Click(sender As Object, e As EventArgs)
        Dim frmFind As New frmFindCIF
        frmFind.FindId = FindId
        Dim result As DialogResult = frmFind.ShowDialog()
        If result = DialogResult.OK Then
            txtIdBor.Text = frmFind.FindId
            txtNameBor.Text = frmFind.FindName
            txtIdBor.Focus()

        End If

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
        End With
    End Sub

    Private Sub txtJuAge_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJuAge.KeyPress
        e.Handled = KeyNumber(txtJuAge.Text, e)
    End Sub

    Private Sub txtLawAge_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLawAge.KeyPress
        e.Handled = KeyNumber(txtLawAge.Text, e)
    End Sub
    Private Sub txtPeAmount_LostFocus(sender As Object, e As EventArgs) Handles txtPeAmount.LostFocus
        txtPeAmount.Text = ShowNumber(ChkNumber(txtPeAmount.Text), 2)
    End Sub
    'Private Sub txtJuDAmt_LostFocus(sender As Object, e As EventArgs) Handles txtJuDAmt.LostFocus
    '    txtJuDAmt.Text = ShowNumber(ChkNumber(txtJuDAmt.Text), 2)
    'End Sub
    'Private Sub txtJuDIntRate_LostFocus(sender As Object, e As EventArgs) Handles txtJuDIntRate.LostFocus
    '    txtJuDIntRate.Text = ShowNumber(ChkNumber(txtJuDIntRate.Text), 2)
    'End Sub

    Private Sub txtRate_LostFocus(sender As Object, e As EventArgs) Handles txtRate.LostFocus
        txtRate.Text = ShowNumber(ChkNumber(txtRate.Text), 4)
    End Sub
    Private Sub txtSpread_LostFocus(sender As Object, e As EventArgs) Handles txtSpread.LostFocus
        txtSpread.Text = ShowNumber(ChkNumber(txtSpread.Text), 4)
    End Sub
    Private Sub txtIntCur_LostFocus(sender As Object, e As EventArgs) Handles txtIntCur.LostFocus
        txtIntCur.Text = ShowNumber(ChkNumber(txtIntCur.Text), 4)
    End Sub

    Private Sub txtJuAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJuAmount.KeyPress
        e.Handled = KeyNumber(txtJuAmount.Text, e)
    End Sub
    Private Sub txtJuAmount_LostFocus(sender As Object, e As EventArgs) Handles txtJuAmount.LostFocus
        txtJuAmount.Text = ShowNumber(ChkNumber(txtJuAmount.Text), 2)
        txtJuChar.Text = GetAmtThaiWord(Format(txtJuAmount.Text))
    End Sub
    Private Sub txtAmtJu_LostFocus(sender As Object, e As EventArgs) Handles txtAmtJu.LostFocus
        txtAmtJu.Text = ShowNumber(ChkNumber(txtAmtJu.Text), 2)

    End Sub

    Private Sub txtJuTel_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJuTel.KeyPress
        e.Handled = KeyNumber(txtJuTel.Text, e)
    End Sub

    Private Sub txtIntCur_TextChanged(ByVal sender As System.Object, ByVal e As EventArgs) Handles txtIntCur.TextChanged, txtRate.TextChanged, txtSpread.TextChanged

        If String.IsNullOrEmpty(txtSpread.Text) OrElse String.IsNullOrEmpty(txtRate.Text) Then Exit Sub
        If Not IsNumeric(txtRate.Text) OrElse Not IsNumeric(txtSpread.Text) Then Exit Sub

        txtIntCur.Text = ShowNumber(ChkNumber(txtRate.Text) + ChkNumber(txtSpread.Text), 4)
    End Sub

    Private Sub txtSpread_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSpread.KeyPress
        e.Handled = KeyNumber2(txtSpread.Text, e)
    End Sub

    Private Sub txtRate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRate.KeyPress
        e.Handled = KeyNumber(txtRate.Text, e)
    End Sub

    ''sus
    Private Sub txtIntRate_TextChanged(ByVal sender As System.Object, ByVal e As EventArgs)

        If String.IsNullOrEmpty(txtSpread2.Text) OrElse String.IsNullOrEmpty(txtBaseInt.Text) Then Exit Sub
        If Not IsNumeric(txtBaseInt.Text) OrElse Not IsNumeric(txtSpread2.Text) Then Exit Sub

        txtIntRate.Text = ShowNumber(ChkNumber(txtBaseInt.Text) + ChkNumber(txtSpread2.Text), 2)
    End Sub

    Private Sub txtSpread2_KeyPress(sender As Object, e As KeyPressEventArgs)
        e.Handled = KeyNumber2(txtSpread2.Text, e)
    End Sub

    Private Sub txtBaseInt_KeyPress(sender As Object, e As KeyPressEventArgs)
        e.Handled = KeyNumber(txtBaseInt.Text, e)
    End Sub
    Private Sub txtNoMonth_KeyPress(sender As Object, e As KeyPressEventArgs)
        e.Handled = KeyNumber(txtNoMonth.Text, e)
    End Sub

    Private Sub CmdInsertDate_Click(sender As Object, e As EventArgs)

        Dim cExp As String = ""

        Dim oldMonth As String = ""

        Dim sum As Integer = Val(txtMonthCount.Text)

        sum = sum + Val(txtNoMonth.Text)
        txtMonthCount.Text = Format(sum, "##0")
        oldMonth = txtPeriod.Text

        If sum > oldMonth Then
            sum = sum - Val(txtNoMonth.Text)
            txtMonthCount.Text = Format(sum, "##0")
            MsgBox("Please Do Not Insert No.Month More Than Loan Period(Month)", MsgBoxStyle.Information)
            txtNoMonth.Text = ""
            CmbIntRate2.SelectedIndex = 0
            txtBaseInt.Text = ""
            txtSpread2.Text = ""
            txtIntRate.Text = ""
            txtIntPeAmt.Text = ""
            Exit Sub
        End If


        With dgvIntRate
            For i As Integer = 0 To .Rows.Count() - 1

                If .Rows(i).Cells(0).Value = txtNoMonth.Text Then
                    .Rows.RemoveAt(i)
                    Exit For
                End If
            Next i
            .Rows.Add(txtNoMonth.Text, CmbIntRate2.SelectedValue, txtBaseInt.Text, txtSpread2.Text, txtIntRate.Text, txtIntPeAmt.Text)

        End With




        txtNoMonth.Text = ""
        CmbIntRate2.SelectedIndex = 0
        txtBaseInt.Text = ""
        txtSpread2.Text = ""
        txtIntRate.Text = ""

    End Sub

    Private Sub txtAppPrice_TextChanged(sender As Object, e As EventArgs) Handles txtAppPrice.TextChanged
        txtAppPrice.Text = Format(ChkNumber(txtAppPrice.Text), "#,##0.00")
    End Sub

    Private Sub txtAppAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAppAmount.TextChanged
        txtAppAmount.Text = Format(ChkNumber(txtAppAmount.Text), "#,##0.00")
    End Sub

    Private Sub BtnSaveJu_Click(sender As Object, e As EventArgs) Handles BtnSaveJu.Click
        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub


        If Trim(txtSaveStatus.Text) = "" Then
            MsgBox("Please Save Selected Collateral Before Saving Juristic", MsgBoxStyle.Information)
            TabMain.SelectedIndex = 0
            Exit Sub
        End If

        If Trim(txtCollcus.Text) = "" Then
            MsgBox("Please Select Coll No.", MsgBoxStyle.Information)
            TabMain.SelectedIndex = 0
            Exit Sub
        End If

        Dim timejuris As String = ""
        Dim cUpdate As String = ""
        Dim cEvent As String = ""
        Dim cStats As String = ""

        cUpdate = GetSaveDate()

        cEvent = GetSaveDate()

        cStats = "N"

        Dim cUid As String = cUserID


        If MaskJu.Checked = True Then
            timejuris = MaskJu.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim spStatus As String = ""

        If rbSingle.Checked = True Then
            spStatus = "S"
        ElseIf rbWidow.Checked = True Then
            spStatus = "W"
        ElseIf rbMarried.Checked = True Then
            spStatus = "M"
        End If


        Dim cJurisControl As String = "P"
        Dim cpledgestats As String = "P"
        Dim xCommit As Boolean = True
        Dim cJuTHNation As String = ""

        If txtJuNation.Text = "TH" Then
            cJuTHNation = "ไทย"
        Else
            cJuTHNation = txtJuNation.Text
        End If


        Try
            BeginTran()
            xCommit = True
            If Trim(lblAppID.Text) = "" Then
                'AddNew = True
                'CustSeq = GenAppNo(cYear)
                'lblAppID.Text = CustSeq
                Exit Sub
            End If
            cSql = "select * from pAppJuristic where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then

                cSql = "insert into pAppJuristic (AppID,Eventdate,RegistStatus,RegistHeader,RegistOffice,RegistAmount,RegistAmtWord," _
                        & "RegistPerson,HireName,HireBy,HireIDCard,HireFather,HireNation,HireAge,HireMStatus, " _
                        & "HireSpouse,HireAddr,HireAddrNo,HireAddrMoo,HireAddrSoi,HireRoad,HireTambol,HireAumphur, " _
                        & "HireProvince,HireTelNo,UpdateDate,UpdateUser,CollID,RegistPerson2,HireRace,DeedNo, " _
                        & "LandNo,PageNo,TamBol,Aumphur,Province,hCIFno,CondoName,BuildNo,RegistNo,RoomNo,FloorNo,Area,Rawang,HirePostCode) values ('" _
                        & Trim(lblAppID.Text) & "'," & IIf(timejuris = "", "null", "'" & timejuris & "'") & ",'" & Trim(cStats) & "','" & Trim(txtJuTypeName.Text) & "','" _
                        & Trim(txtJuLandOff.Text) & "','" & (ChkNumber(txtJuAmount.Text)) & "','" & Trim(txtJuChar.Text) & "','" & Trim(txtLawID.Text) & "','" _
                        & Trim(txtJuName.Text) & "','" & Trim(txtJuBy.Text) & "','" & Trim(txtJuIdCard.Text) & "','" _
                        & Trim(txtJuParent.Text) & "','" & Trim(cJuTHNation) & "','" & Trim(txtJuAge.Text) & "','" _
                        & Trim(spStatus) & "','" & Trim(txtJuSpName.Text) & "','" & Trim(txtJuAddress.Text) & "','" _
                        & Trim(txtJuAddrNo.Text) & "','" & Trim(txtJuMoo.Text) & "','" & Trim(txtJuSoi.Text) & "','" & Trim(txtJuRoad.Text) & "','" _
                        & Trim(CmbTumb1.SelectedValue) & "','" & Trim(CmbAump1.SelectedValue) & "','" & Trim(CmbProv1.SelectedValue) & "','" _
                        & Trim(txtJuTel.Text) & "','" & Trim(cUpdate) & "','" & Trim(cUserID) & "','" & Trim(txtCollcus.Text) & "','" & Trim(txtLawID2.Text) & "','" _
                        & Trim(txtJuRace.Text) & "','" & Trim(txtCutDeedNo.Text) & "','" & Trim(txtCutLandNo.Text) & "','" & Trim(txtCutPageNo.Text) & "','" _
                        & Trim(txtCutTamBol.Text) & "','" & Trim(txtCutAumphur.Text) & "','" & Trim(txtCutProvince.Text) & "','" & Trim(txtCustID.Text) & "','" _
                        & Trim(txtCutCondoName.Text) & "','" & Trim(txtCutBuildNo.Text) & "','" & Trim(txtCutRegistNo.Text) & "','" & Trim(txtCutRoomNo.Text) & "','" _
                        & Trim(txtCutFloor.Text) & "','" & Trim(txtCutArea.Text) & "','" & Trim(txtCutRawang.Text) & "','" & Trim(txtJuPostCode.Text) & "')"
                GetExecuteNonQueryTran(cSql)

            Else

                cSql = "update pAppJuristic set Eventdate=" & IIf(timejuris = "", "null", "'" & timejuris & "'") & ",RegistStatus='" & Trim(cStats) & "'," _
                  & "RegistHeader='" & Trim(txtJuTypeName.Text) & "',RegistOffice='" & Trim(txtJuLandOff.Text) & "',RegistAmount='" & (ChkNumber(txtJuAmount.Text)) & "'," _
                  & "RegistAmtWord='" & Trim(txtJuChar.Text) & "',RegistPerson='" & Trim(txtLawID.Text) & "',HireName='" & Trim(txtJuName.Text) & "'," _
                  & "HireBy='" & Trim(txtJuBy.Text) & "',HireIDCard='" & Trim(txtJuIdCard.Text) & "',HireFather='" & Trim(txtJuParent.Text) & "'," _
                  & "HireNation='" & Trim(cJuTHNation) & "',HireAge='" & Trim(txtJuAge.Text) & "',HireMStatus='" & Trim(spStatus) & "'," _
                  & "HireSpouse='" & Trim(txtJuSpName.Text) & "',HireAddr='" & Trim(txtJuAddress.Text) & "',HireAddrNo='" & Trim(txtJuAddrNo.Text) & "'," _
                  & "HireAddrMoo='" & Trim(txtJuMoo.Text) & "',HireAddrSoi='" & Trim(txtJuSoi.Text) & "',HireRoad='" & Trim(txtJuRoad.Text) & "'," _
                  & "HireTambol='" & Trim(CmbTumb1.SelectedValue) & "',HireAumphur='" & Trim(CmbAump1.SelectedValue) & "'," _
                  & "HireProvince='" & Trim(CmbProv1.SelectedValue) & "',HireTelNo='" & Trim(txtJuTel.Text) & "',HireRace='" & Trim(txtJuRace.Text) & "'," _
                  & "DeedNo='" & Trim(txtCutDeedNo.Text) & "',LandNo='" & Trim(txtCutLandNo.Text) & "',PageNo='" & Trim(txtCutPageNo.Text) & "'," _
                  & "TamBol='" & Trim(txtCutTamBol.Text) & "',Aumphur='" & Trim(txtCutAumphur.Text) & "',Province='" & Trim(txtCutProvince.Text) & "'," _
                  & "hCIFno='" & Trim(txtCustID.Text) & "',CondoName='" & Trim(txtCutCondoName.Text) & "',BuildNo='" & Trim(txtCutBuildNo.Text) & "'," _
                  & "RegistNo='" & Trim(txtCutRegistNo.Text) & "',RoomNo='" & Trim(txtCutRoomNo.Text) & "',FloorNo='" & Trim(txtCutFloor.Text) & "'," _
                  & "Area='" & Trim(txtCutArea.Text) & "',Rawang='" & Trim(txtCutRawang.Text) & "',HirePostCode='" & Trim(txtJuPostCode.Text) & "'," _
                  & "UpdateDate='" & Trim(cUpdate) & "',RegistPerson2='" & Trim(txtLawID2.Text) & "',UpdateUser='" & Trim(cUserID) & " '" _
                  & " where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "

                GetExecuteNonQueryTran(cSql)
            End If

            If txtLawID.Text = "9999" Then
                cSql = "update mAuthDealer set DealerName='" & Trim(TxtLawName.Text) & "',DealerAddr='" & Trim(txtLawAddress.Text) & "'," _
                 & "AddrTambon='" & CmbTumb2.SelectedValue & "',AddrAumper='" & CmbAump2.SelectedValue & "'," _
                 & "AddrProvince='" & CmbProv2.SelectedValue & "',AddrPostCode='" & Trim(txtLawPost.Text) & "'," _
                 & "RegistCardID='" & Trim(txtLawIDCard.Text) & "',Race='" & Trim(txtLawNation1.Text) & "',Nationality='" & Trim(txtLawNation2.Text) & "'," _
                 & "Age='" & Trim(txtLawAge.Text) & "',ParentName='" & Trim(txtLawParent.Text) & "',Alley='" & Trim(txtLawSoi.Text) & "'," _
                 & "Road='" & Trim(txtLawRoad.Text) & "',Telephone='" & Trim(txtLawTel.Text) & " '" _
                 & " where DealerID='" & Trim(txtLawID.Text) & "' "
                GetExecuteNonQueryTran(cSql)
            End If

            cSql = "update pAppJuControl set Status='" & Trim(cJurisControl) & "' " _
                          & "where AppID='" & Trim(lblAppID.Text) & "' and ConID='" & Trim(lblConNo.Text) & "' "
            GetExecuteNonQueryTran(cSql)

            cSql = "update pAppJuPending set UpdateDate='" & Trim(cUpdate) & "',PledgeStatus='" & Trim(cpledgestats) & "' " _
                          & "where ConID='" & Trim(lblConNo.Text) & "' and JurisSeq='" & Trim(txtCollcus.Text) & "' "
            GetExecuteNonQueryTran(cSql)

            CommitTran()

            xCommit = False

            cSql = "select * from pAppJuPending where JurisSeq='" & Trim(txtCollcus.Text) & "' and ConID='" & Trim(lblConNo.Text) & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                For i As Integer = 0 To dt2.Rows.Count - 1
                    cSql = "Update pCollatMain set PledgeStatus='P' where CollReferNo='" & Trim(dt2.Rows(i).Item("CollRefNo").ToString) & "' " _
                & " and CollNo='" & Trim(dt2.Rows(i).Item("CollNo").ToString) & "'"
                    GetExecuteNonQuery(cSql)
                Next
            End If

            btnJuD1.Enabled = True
            btnJuD2.Enabled = True
            btnJuD3.Enabled = True
            btnJuD4.Enabled = True
            btnJuD5.Enabled = True
            btnJuD6.Enabled = True
            btnSaveJuDAdden.Enabled = True
            btnPrintAddendum.Enabled = True
            btnPrintJuD1.Enabled = True
            btnPrintJuD2.Enabled = True
            btnPrintContract.Enabled = True
            btnPrintMemo.Enabled = True
            btnPrintRecord1.Enabled = True
            btnPrintRecord2.Enabled = True

            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            If xCommit = True Then
                RollbackTran()
            Else
            End If
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub rbMarried_CheckedChanged(sender As Object, e As EventArgs) Handles rbMarried.CheckedChanged
        If rbMarried.Checked = True Then
            txtJuSpName.Enabled = True
        Else
            txtJuSpName.Enabled = False
            txtJuSpName.Text = ""
        End If
    End Sub

    Private Sub btnJuD2_Click(sender As Object, e As EventArgs) Handles btnJuD2.Click
        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim cJuAmt As String = ""
        Dim cJuFlag As String = ""

        If ChkJuAmt.Checked = True Then
            cJuAmt = "Y"
        Else
            cJuAmt = "N"
        End If

        If rbJuD21.Checked = True Then
            cJuFlag = "N"
        ElseIf rbJuD22.Checked = True Then
            cJuFlag = "Y"
        End If

        Dim timeMort As String = ""
        Dim timeMortRec As String = ""

        If MaskJuDet2Mort.Checked = True Then
            timeMort = MaskJuDet2Mort.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskJuDet2MortReceive.Checked = True Then
            timeMortRec = MaskJuDet2MortReceive.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If


        Try
            BeginTran()
            cSql = "select * from pAppJuristicDet where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then

                cSql = "insert into pAppJuristicDet (AppID,RegistDetail,CollID,JuDocType,AmtFlag,JuFlag,JuBy,JuLandInfo,JuPerson1,JuPerson2," _
                        & " MortgageDate2, MortgageeDate2) values ('" _
                        & Trim(lblAppID.Text) & "','" & Trim(txtJuDRegDe.Text) & "','" & Trim(txtCollcus.Text) & "','" & Trim(txtJuDocType.Text) & "','" _
                        & Trim(cJuAmt) & "','" & Trim(cJuFlag) & "','" & Trim(txtJuDocTypeBy.Text) & "','" & Trim(txtJuDocLand.Text) & "','" _
                        & Trim(txtJuDPerson1.Text) & "','" & Trim(txtJuDPerson2.Text) & "'," & IIf(timeMort = "", "null", "'" & timeMort & "'") & "," _
                         & IIf(timeMortRec = "", "null", "'" & timeMortRec & "'") & ")"
                GetExecuteNonQueryTran(cSql)

            Else

                cSql = "update pAppJuristicDet set RegistDetail='" & Trim(txtJuDRegDe.Text) & "',JuDocType='" & Trim(txtJuDocType.Text) & "'," _
                  & "JuFlag='" & Trim(cJuFlag) & "',AmtFlag='" & Trim(cJuAmt) & "',JuBy='" & Trim(txtJuDocTypeBy.Text) & "',JuLandInfo='" & Trim(txtJuDocLand.Text) & "'," _
                  & "JuPerson1='" & Trim(txtJuDPerson1.Text) & "',JuPerson2='" & Trim(txtJuDPerson2.Text) & "'," _
                  & "MortgageDate2=" & IIf(timeMort = "", "null", "'" & timeMort & "'") & ",MortgageeDate2=" & IIf(timeMortRec = "", "null", "'" & timeMortRec & "'") & "" _
                  & " where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
                GetExecuteNonQueryTran(cSql)


            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub
    Private Sub btnJuD1_Click(sender As Object, e As EventArgs) Handles btnJuD1.Click
        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Try
            BeginTran()
            cSql = "select * from pAppJuristicDet where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then

                cSql = "insert into pAppJuristicDet (AppID,AuthHeader,Witness1,Witness2,AuthDetail,CollID,AuthBy) values ('" _
                        & Trim(lblAppID.Text) & "','" & Trim(txtJuDHead.Text) & "','" & Trim(txtJuDWit1.Text) & "','" & Trim(txtJuDWit2.Text) & "','" _
                        & Trim(txtJuDauthDe.Text) & "','" & Trim(txtCollcus.Text) & "','" & Trim(txtJuDBy.Text) & "')"
                GetExecuteNonQueryTran(cSql)

            Else

                cSql = "update pAppJuristicDet set AuthHeader='" & Trim(txtJuDHead.Text) & "',Witness1='" & Trim(txtJuDWit1.Text) & "'," _
                  & "Witness2='" & Trim(txtJuDWit2.Text) & "',AuthDetail='" & Trim(txtJuDauthDe.Text) & "',AuthBy='" & Trim(txtJuDBy.Text) & " '" _
                  & " where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "

                GetExecuteNonQueryTran(cSql)
            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnJuD3_Click(sender As Object, e As EventArgs) Handles btnJuD3.Click
        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim timeLegal As String = ""
        Dim timeMort As String = ""
        Dim timeMortRec As String = ""

        If MaskLegal.Checked = True Then
            timeLegal = MaskLegal.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskJuDet3Mort.Checked = True Then
            timeMort = MaskJuDet3Mort.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskJuDet3MortReceive.Checked = True Then
            timeMortRec = MaskJuDet3MortReceive.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Try
            BeginTran()
            cSql = "select * from pAppJuristicDet where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then

                cSql = "insert into pAppJuristicDet (LegalDate,LegalFor,LegalAmt,LegalIntRate,LegalCopy1,LegalCopy2,LegalCopy3,LegalCopyFor," _
                        & " LegalCopyAmt,CollID,AppID,LegalBy,MortgageDate3,MortgageeDate3) values (" _
                        & IIf(timeLegal = "", "null", "'" & timeLegal & "'") & ",'" & Trim(txtJuDLeFor.Text) & "','" & ChkNumber(txtJuDAmt.Text) & "','" _
                        & Trim(txtJuDIntRate.Text) & "','" & Trim(txtJuDLeCopy1.Text) & "','" & Trim(txtJuDLeCopy2.Text) & "','" _
                        & Trim(txtJuDLeCopy3.Text) & "','" & Trim(txtJuDLeCopyFor.Text) & "','" & ChkNumber(txtJuDLeCopyAmt.Text) & "','" _
                        & Trim(txtCollcus.Text) & "','" & Trim(lblAppID.Text) & "','" & Trim(txtJuDLeBy.Text) & "'," _
                        & IIf(timeMort = "", "null", "'" & timeMort & "'") & "," & IIf(timeMortRec = "", "null", "'" & timeMortRec & "'") & ")"
                GetExecuteNonQueryTran(cSql)

            Else
                cSql = "update pAppJuristicDet set LegalDate=" & IIf(timeLegal = "", "null", "'" & timeLegal & "'") & ",LegalFor='" & Trim(txtJuDLeFor.Text) & "'," _
                    & "LegalAmt='" & ChkNumber(txtJuDAmt.Text) & "',LegalIntRate='" & Trim(txtJuDIntRate.Text) & "',LegalCopy1='" & Trim(txtJuDLeCopy1.Text) & "'," _
                  & "LegalCopy2='" & Trim(txtJuDLeCopy2.Text) & "',LegalCopy3='" & Trim(txtJuDLeCopy3.Text) & "',LegalCopyFor='" & Trim(txtJuDLeCopyFor.Text) & "'," _
                  & "LegalCopyAmt='" & ChkNumber(txtJuDLeCopyAmt.Text) & "',LegalBy='" & Trim(txtJuDLeBy.Text) & "'," _
                  & "MortgageDate3=" & IIf(timeMort = "", "null", "'" & timeMort & "'") & ",MortgageeDate3=" & IIf(timeMortRec = "", "null", "'" & timeMortRec & "'") & "" _
                  & " where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "

                GetExecuteNonQueryTran(cSql)
            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub btnJuD6_Click(sender As Object, e As EventArgs) Handles btnJuD6.Click
        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim cSeq As Integer = 0
        Dim cEvent As String = ""
        Dim InfRem As String = ""
        Dim InfDate As String = ""
        Dim InfNewDate As String = ""
        Dim newStartDate As String = ""
        Dim newExpDate As String = ""
        If MaskInform.Checked = True Then
            newStartDate = MaskInform.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskNew.Checked = True Then
            newExpDate = MaskNew.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        cEvent = GetSaveDate()

        InfRem = txtJuDInfRem.Text

        Try
            BeginTran()
            cSql = "select * from pAppJuristicDelay where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & Trim(lblInfSeq.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dt1 = GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then

                cSql = "insert into pAppJuristicDelay (AppID,SeqNo,EventDate,InformDate,NewDate,Remark,CollID) values ('" & Trim(lblAppID.Text) & "','" & Trim(lblInfSeq.Text) & "','" _
                                & Trim(cEvent) & "','" & Trim(newStartDate) & "','" & Trim(newExpDate) & "','" & Trim(InfRem) & "','" & Trim(txtCollcus.Text) & "')"
                GetExecuteNonQueryTran(cSql)

            Else
                cSql = "update pAppJuristicDelay set Eventdate=" & IIf(cEvent = "", "null", "'" & cEvent & "'") & ",InformDate=" & IIf(newStartDate = "", "null", "'" & newStartDate & "'") & "," _
                  & "NewDate=" & IIf(newExpDate = "", "null", "'" & newExpDate & "'") & ",Remark='" & Trim(InfRem) & " '" _
                  & " where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & Trim(lblInfSeq.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
                GetExecuteNonQueryTran(cSql)
            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

        InitJUD()

    End Sub

    Private Sub DgvJuDInform_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvJuDInform.CellContentClick
        If DgvJuDInform.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 And e.ColumnIndex = 4 Then
            Exit Sub
        End If

        If e.ColumnIndex = 4 Then
            If MsgBox("Confirm to Delete?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

            cSql = "Delete pAppJuristicDelay where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & DgvJuDInform.CurrentRow.Cells(0).Value & "'"
            GetExecuteNonQuery(cSql)

            InitJUD()
        End If
    End Sub

    Private Sub DgvJuDInform_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvJuDInform.CellDoubleClick
        If DgvJuDInform.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If

        With DgvJuDInform.CurrentRow

            lblInfSeq.Text = .Cells(0).Value.ToString
            If .Cells(1).Value.ToString = "" Then
                MaskInform.Checked = False

            Else
                MaskInform.Text = GridReadDate(.Cells(1).Value.ToString)
            End If
            If .Cells(2).Value.ToString = "" Then
                MaskNew.Checked = False

            Else
                MaskNew.Text = GridReadDate(.Cells(2).Value.ToString)
            End If
            txtJuDInfRem.Text = .Cells(3).Value.ToString
        End With

    End Sub

    Private Sub ChkMulti_CheckedChanged(sender As Object, e As EventArgs) Handles ChkMulti.CheckedChanged
        If ChkMulti.Checked = True Then
            PanelMulti.Enabled = True
            PanelOneInt.Enabled = False
        Else
            PanelOneInt.Enabled = True
            PanelMulti.Enabled = False
        End If
    End Sub

    Private Sub CmbIntRate_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbIntRate.SelectedValueChanged
        If CmbIntRate.SelectedIndex <= 0 Then
            txtRate.Text = ""
            Exit Sub
        End If
        cSql = "Select Convert(Decimal(8, 4), iRate_Rate) As IRate  from pIntRate " _
             & "where IRate_Prod = 'LOAN' And IRate_Code = '" & Trim(CmbIntRate.SelectedValue) & "' "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtRate.Text = dt1.Rows(0).Item("IRate")
        Else
            txtRate.Text = ""
        End If

        dt1.Dispose()
    End Sub

    Private Sub btnJuD5new_Click(sender As Object, e As EventArgs) Handles btnJuD6new.Click
        InitJUD()
    End Sub

    Private Sub InitJUD()
        Dim cSeq As Int16 = 0

        cSql = "select MAX(SeqNo) as SeqNo from pAppJuristicDelay where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
        dt1 = GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If IsDBNull(dt1.Rows(0).Item("SeqNo")) Then
                cSeq = 1
            Else
                cSeq = dt1.Rows(0).Item("SeqNo") + 1
            End If
        End If
        dt1.Dispose()
        lblInfSeq.Text = cSeq

        MaskInform.Text = ""
        MaskNew.Text = ""

        txtJuDInfRem.Text = ""

        ShowInform()

    End Sub

    Private Sub LockJuHead()
        MaskJu.Enabled = False
        txtJuTypeName.Enabled = False
        txtJuLandOff.Enabled = False
        txtJuAmount.Enabled = False
        txtJuChar.Enabled = False
        txtJuName.Enabled = False
        txtJuBy.Enabled = False
    End Sub
    Private Sub UnLockJuHead()
        MaskJu.Enabled = True
        txtJuTypeName.Enabled = True
        txtJuLandOff.Enabled = True
        txtJuAmount.Enabled = True
        txtJuChar.Enabled = True
        txtJuName.Enabled = True
        txtJuBy.Enabled = True
    End Sub

    Private Sub dgvListColl_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvListColl.CellDoubleClick
        ''old double click
    End Sub

    Private Sub BtnJuStats_Click(sender As Object, e As EventArgs) Handles BtnJuStats.Click

        If Trim(MaskFinish.Checked) = False Then
            MsgBox("Please Select the Finish Date", MsgBoxStyle.Information)
            MaskFinish.Focus()
            Exit Sub
        End If

        Dim cUpdate As String
        Dim cFinish As String
        Dim timefinish As String

        cUpdate = GetSaveDate()

        cFinish = "L"

        If MaskFinish.Checked = True Then
            timefinish = MaskFinish.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim cPledgeStats As String = "F"

        Dim cJurisControl As String = "F"

        If MsgBox("Confirm To Finish?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        If Trim(txtCollcus.Text) = "" Then
            MsgBox("Please Insert Coll ID", MsgBoxStyle.Information)
            txtCollcus.Focus()
            Exit Sub
        End If

        Try
            BeginTran()

            cSql = "update pAppContract Set ConStatus='" & Trim(cFinish) & "',FinishDate=" & IIf(timefinish = "", "null", "'" & timefinish & "'") & " where AppID='" & Trim(lblAppID.Text) & "' "
            GetExecuteNonQueryTran(cSql)

            cSql = "update pCollatMain set UpdateDate='" & Trim(cUpdate) & "',UpdateUser='" & Trim(cUserID) & "',PledgeStatus='" & Trim(cPledgeStats) & "' " _
                          & "where CollReferNo='" & Trim(txtCollRefer.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            GetExecuteNonQueryTran(cSql)

            cSql = "update pAppJuPending set UpdateDate='" & Trim(cUpdate) & "',PledgeStatus='" & Trim(cPledgeStats) & "' " _
                          & "where ConID='" & Trim(lblConNo.Text) & "' "
            GetExecuteNonQueryTran(cSql)

            cSql = "update pAppJuControl set Status='" & Trim(cJurisControl) & "',FinishDate=" & IIf(timefinish = "", "null", "'" & timefinish & "'") & " " _
                          & "where AppID='" & Trim(lblAppID.Text) & "' and ConID='" & Trim(lblConNo.Text) & "' "
            GetExecuteNonQueryTran(cSql)
            '''อัพไปในฟิลด์ pcollmain สร้าง legaldate
            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
            'SendMailJu()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub
    Private Sub SendMail(MailTo As String, MailCC As String, MailBCC As String,
                                  MailFile1 As String, MailFile2 As String, MailFile3 As String, MailSubject As String,
                                  MailMessage As String, MailUserID As String, MailUserPass As String)
        Dim sCommand As String
        Dim aswait As String
        '   "v_saravut@hotmail.com|||SentLetter.pdf|||subject|message|sarawut@Is-professional.com|eve2522"
        sCommand = Application.StartupPath & "\" & "CLCSendMailLoan.exe " & MailTo & "|" & MailCC & "|" & MailBCC & "|" & MailFile1 & "|" & MailFile2 & "|" & MailFile3 & "|" & MailSubject & "|" & MailMessage & "|" & MailUserID & "|" & MailUserPass
        aswait = Shell(Trim(sCommand), vbHide, True)
    End Sub
    Private Sub SendMailJu()
        Try

            Me.Cursor = Cursors.WaitCursor
            '   Dim MailTo As String = "v_saravut@hotmail.com"
            Dim MailTo As String = "teezamakeiei@gmail.com"
            Dim MailCC As String = ""
            Dim MailBCC As String = ""
            Dim MailFile1 As String = ""
            Dim MailFile2 As String = ""
            Dim MailFile3 As String = ""
            Dim Subject As String = "LOAN"
            Dim Message As String = "Customer ID : " & txtCustID.Text & "" & vbCrLf _
               & "Name : " & txtCustName.Text & "" & vbCrLf _
               & "Collateral No. : " & txtCollNo.Text & "" & vbCrLf _
               & "Has already complete the Property Pledgement "
            'MailTo = dt1.Rows(i).Item("Cust_Add1_Email")

            'v_saravut@hotmail.com|||SentLetter.pdf|||DEPO|depno|CustMonth|cust "
            Call SendMail(MailTo, "", "", MailFile1, "", "", Subject, Message, "sarawut@is-professional.com", "eve2522")

            MsgBox("Send Mail Complete", vbInformation + vbOKOnly)
        Catch Excep As Exception
            MessageBox.Show(Excep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub ClearJu()

        MaskJu.Text = ""

        txtJuTypeName.Text = ""
        txtJuLandOff.Text = ""
        txtJuAmount.Text = ""
        txtJuChar.Text = ""
        txtLawID.Text = ""
        txtJuName.Text = ""
        txtJuBy.Text = ""
        txtJuIdCard.Text = ""
        txtJuParent.Text = ""
        txtJuNation.Text = ""
        txtJuRace.Text = ""
        txtJuAge.Text = ""

        rbSingle.Checked = False
        rbWidow.Checked = False
        rbMarried.Checked = False

        txtJuSpName.Text = ""
        txtJuAddress.Text = ""
        txtJuAddrNo.Text = ""
        txtJuMoo.Text = ""
        txtJuSoi.Text = ""
        txtJuRoad.Text = ""

        CmbProv1.SelectedIndex = -1

        CmbAump1.SelectedIndex = -1

        CmbTumb1.SelectedIndex = -1

        txtJuTel.Text = ""
        txtJuPostCode.Text = ""

    End Sub

    Private Sub ClearJuDet()
        txtJuDRegDe.Text = ""

        txtJuDHead.Text = ""

        txtJuDauthDe.Text = ""

        txtJuDWit1.Text = ""

        txtJuDWit2.Text = ""

        txtJuDBy.Text = ""

        txtJuDocTypeBy.Text = ""

        txtJuDocLand.Text = ""

        txtJuDPerson1.Text = ""

        txtJuDPerson2.Text = ""

        ClsDTP(MaskLegal)

        ClsDTP(MaskJuDet2Mort)
        ClsDTP(MaskJuDet2MortReceive)
        ClsDTP(MaskJuDet3Mort)
        ClsDTP(MaskJuDet3MortReceive)

        txtJuDLeFor.Text = ""

        'txtJuDAmt.Text = ""

        txtJuDIntRate.Text = ""

        txtJuDLeCopy1.Text = ""
        txtJuDLeCopy2.Text = ""
        txtJuDLeCopy3.Text = ""

        ClsDTP(MaskJudAdd)
        ClsDTP(MaskJudAdd2)
        txtJudAddinsure.Text = ""
        txtJudAddFor.Text = ""
        txtJudAddYear.Text = ""
        txtJudAddCopy1.Text = ""
        txtJudAddCopy2.Text = ""
        txtJudAddWit1.Text = ""
        txtJudAddWit2.Text = ""

        txtJuDLeCopyAmt.Text = ""
        txtJuDLeCopyFor.Text = ""
        txtJuDLeBy.Text = ""

    End Sub

    Private Sub SelectSaveColl()
        Dim dtc As New DataTable
        cCount = 0

        If rbCondo.Checked = True Then
            cSql = "Select * from pCollatCondo where CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtNum.Text = chkDBNull(dtc.Rows(0).Item("RoomNo").ToString)
                txtFloor.Text = chkDBNull(dtc.Rows(0).Item("FloorNo").ToString)
                txtAreaa.Text = chkDBNull(dtc.Rows(0).Item("Area").ToString)
                zBuildNo = chkDBNull(dtc.Rows(0).Item("BuildNo").ToString)
                zDeedNo = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
                txtcondoname.Text = chkDBNull(dtc.Rows(0).Item("CondoName").ToString)
                zRegistNo = chkDBNull(dtc.Rows(0).Item("RegistNo").ToString)
            End If
            dtc.Dispose()

            cSql = "select COUNT(CollNo) as ConNum from pAppJuPending Where ConID='" & Trim(lblConNo.Text) & "' and JurisSeq='" & txtCollcus.Text & "'"
            dtc = GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                cCount = chkDBNull(dtc.Rows(0).Item("ConNum"))
            End If
            dtc.Dispose()

            'cSql = "select  count(a.CollNo) as ConNum from pAppCollateral as a left outer join " _
            '       & "pCollatCondo as b on a.CollNo = b.CollNo " _
            '        & " where a.AppID ='" & Trim(lblAppID.Text) & "' and b.CollReferNo ='" & Trim(txtCollRefer.Text) & "' and a.CollType ='C' "
            'dtc = modCommon.GetExecuteDataTable1(cSql)
            'If dtc.Rows.Count > 0 Then
            '    cCount = chkDBNull(dtc.Rows(0).Item("ConNum"))

            'End If
            'dtc.Dispose()

            If cCount > 1 Then
                cSql = "select  * from pAppJuPending as a left outer join " _
              & "pCollatCondo as b on a.CollNo = b.CollNo " _
            & " where a.ConID ='" & Trim(lblConNo.Text) & "' and a.JurisSeq ='" & Trim(txtCollcus.Text) & "' and a.CollRefNo ='" & Trim(txtCollRefer.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    txtNum.Text = chkDBNull(dtc.Rows(0).Item("RoomNo").ToString)
                    txtFloor.Text = chkDBNull(dtc.Rows(0).Item("FloorNo").ToString)
                    txtAreaa.Text = chkDBNull(dtc.Rows(0).Item("Area").ToString)
                    zBuildNo = chkDBNull(dtc.Rows(0).Item("BuildNo").ToString)
                    zRegistNo = chkDBNull(dtc.Rows(0).Item("RegistNo").ToString)
                    zDeedNo = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
                End If
                For i = 1 To dtc.Rows.Count - 1

                    'If i > 2 Then Exit For

                    txtNum.Text = txtNum.Text + "," + chkDBNull(dtc.Rows(i).Item("RoomNo").ToString)
                    txtFloor.Text = txtFloor.Text + "," + chkDBNull(dtc.Rows(i).Item("FloorNo").ToString)
                    txtAreaa.Text = txtAreaa.Text + "," + chkDBNull(dtc.Rows(i).Item("Area").ToString)
                    zBuildNo = zBuildNo + "," + chkDBNull(dtc.Rows(i).Item("BuildNo").ToString)
                    zRegistNo = zRegistNo + "," + chkDBNull(dtc.Rows(i).Item("RegistNo").ToString)
                    zDeedNo = zDeedNo + "," + chkDBNull(dtc.Rows(i).Item("DeedNo").ToString)
                Next
                dtc.Dispose()
            End If


        ElseIf rbLand.Checked = True Then

            cSql = "Select * from pCollatLand where CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                zDeedNo = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
                zRawang = chkDBNull(dtc.Rows(0).Item("Rawang").ToString)
                zLandNo = chkDBNull(dtc.Rows(0).Item("LandNo").ToString)
                zSurveyPage = chkDBNull(dtc.Rows(0).Item("SurveyPage").ToString)
                zPageNo = chkDBNull(dtc.Rows(0).Item("PageNo").ToString)
                zBookNo = chkDBNull(dtc.Rows(0).Item("BookNo").ToString)
                zRai = chkDBNull(dtc.Rows(0).Item("Rai").ToString)
                zNgan = chkDBNull(dtc.Rows(0).Item("Ngan").ToString)
                zWa = chkDBNull(dtc.Rows(0).Item("Wah").ToString)
            End If
            dtc.Dispose()
            ' txtCollRefer.Tex


            cSql = "select COUNT(CollNo) as ConNum from pAppJuPending Where ConID='" & Trim(lblConNo.Text) & "' and JurisSeq='" & txtCollcus.Text & "'"
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                cCount = chkDBNull(dtc.Rows(0).Item("ConNum"))
            End If
            dtc.Dispose()

            If cCount > 1 Then
                cSql = "select  * from pAppJuPending as a left outer join " _
              & "pCollatLand as b on a.CollNo = b.CollNo " _
                   & " where a.ConID ='" & Trim(lblConNo.Text) & "' and a.JurisSeq ='" & Trim(txtCollcus.Text) & "' and a.CollRefNo ='" & Trim(txtCollRefer.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    zDeedNo = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
                    zRawang = chkDBNull(dtc.Rows(0).Item("Rawang").ToString)
                    zLandNo = chkDBNull(dtc.Rows(0).Item("LandNo").ToString)
                    zSurveyPage = chkDBNull(dtc.Rows(0).Item("SurveyPage").ToString)
                    zPageNo = chkDBNull(dtc.Rows(0).Item("PageNo").ToString)
                    zBookNo = chkDBNull(dtc.Rows(0).Item("BookNo").ToString)
                    zRai = chkDBNull(dtc.Rows(0).Item("Rai").ToString)
                    zNgan = chkDBNull(dtc.Rows(0).Item("Ngan").ToString)
                    zWa = chkDBNull(dtc.Rows(0).Item("Wah").ToString)
                End If
                For i = 1 To dtc.Rows.Count - 1

                    'If i > 2 Then Exit For

                    zDeedNo = zDeedNo + "," + chkDBNull(dtc.Rows(i).Item("DeedNo").ToString)
                    zRawang = zRawang + "," + chkDBNull(dtc.Rows(i).Item("Rawang").ToString)
                    zLandNo = zLandNo + "," + chkDBNull(dtc.Rows(i).Item("LandNo").ToString)
                    zSurveyPage = zSurveyPage + "," + chkDBNull(dtc.Rows(i).Item("SurveyPage").ToString)
                    zPageNo = zPageNo + "," + chkDBNull(dtc.Rows(i).Item("PageNo").ToString)
                    zBookNo = zBookNo + "," + chkDBNull(dtc.Rows(i).Item("BookNo").ToString)
                    zRai = zRai + "," + chkDBNull(dtc.Rows(i).Item("Rai").ToString)
                    zNgan = zNgan + "," + chkDBNull(dtc.Rows(i).Item("Ngan").ToString)
                    zWa = zWa + "," + chkDBNull(dtc.Rows(i).Item("Wah").ToString)
                Next
                dtc.Dispose()
            End If
            'BtnPrintJu1.Enabled = False
        End If

        Dim showType As String = "N"

        cSql = "select * from pAppJuPending where ConID='" & Trim(lblConNo.Text) & "' and  PledgeStatus='F'"
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            showType = "F"
        End If

        If showType = "F" Then
            cSql = "Select * from pAppJuristic where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                If Not IsDBNull(dtc.Rows(0).Item("Eventdate")) Then
                    MaskJu.Checked = True
                    MaskJu.Value = dtc.Rows(0).Item("Eventdate")
                Else
                    ClsDTP(MaskJu)
                End If


                txtJuTypeName.Text = ChkDBNull(dtc.Rows(0).Item("RegistHeader").ToString)
                txtJuLandOff.Text = ChkDBNull(dtc.Rows(0).Item("RegistOffice").ToString)

                txtJuAmount.Text = ShowNumber(ChkDBNull(dtc.Rows(0).Item("RegistAmount").ToString), 2)
                txtAmtJu.Text = ShowNumber(ChkDBNull(dtc.Rows(0).Item("RegistAmount").ToString), 2)

                txtJuChar.Text = ChkDBNull(dtc.Rows(0).Item("RegistAmtWord").ToString)
                txtLawID.Text = ChkDBNull(dtc.Rows(0).Item("RegistPerson").ToString)
                txtLawID2.Text = ChkDBNull(dtc.Rows(0).Item("RegistPerson2").ToString)
                txtJuName.Text = ChkDBNull(dtc.Rows(0).Item("HireName").ToString)
                txtJuBy.Text = ChkDBNull(dtc.Rows(0).Item("HireBy").ToString)
                txtJuIdCard.Text = ChkDBNull(dtc.Rows(0).Item("HireIDCard").ToString)
                txtJuParent.Text = ChkDBNull(dtc.Rows(0).Item("HireFather").ToString)
                txtJuNation.Text = ChkDBNull(dtc.Rows(0).Item("HireNation").ToString)
                txtJuRace.Text = ChkDBNull(dtc.Rows(0).Item("HireRace").ToString)
                txtJuAge.Text = ChkDBNull(dtc.Rows(0).Item("HireAge").ToString)

                If IsDBNull(dtc.Rows(0).Item("HireMStatus")) Then
                    rbSingle.Checked = False
                    rbWidow.Checked = False
                    rbMarried.Checked = False
                ElseIf dtc.Rows(0).Item("HireMStatus") = "S" Then
                    rbSingle.Checked = True
                ElseIf dtc.Rows(0).Item("HireMStatus") = "W" Then
                    rbWidow.Checked = True
                ElseIf dtc.Rows(0).Item("HireMStatus") = "M" Then
                    rbMarried.Checked = True
                End If

                txtJuSpName.Text = ChkDBNull(dtc.Rows(0).Item("HireSpouse").ToString)
                txtJuAddress.Text = ChkDBNull(dtc.Rows(0).Item("HireAddr").ToString)
                txtJuAddrNo.Text = ChkDBNull(dtc.Rows(0).Item("HireAddrNo").ToString)
                txtJuMoo.Text = ChkDBNull(dtc.Rows(0).Item("HireAddrMoo").ToString)
                txtJuSoi.Text = ChkDBNull(dtc.Rows(0).Item("HireAddrSoi").ToString)
                txtJuRoad.Text = ChkDBNull(dtc.Rows(0).Item("HireRoad").ToString)

                If IsDBNull(dtc.Rows(0).Item("HireProvince")) Then
                    CmbProv1.SelectedIndex = -1
                Else
                    CmbProv1.SelectedValue = (dtc.Rows(0).Item("HireProvince"))
                End If
                If IsDBNull(dtc.Rows(0).Item("HireAumphur")) Then
                    CmbAump1.SelectedIndex = -1
                Else
                    CmbAump1.SelectedValue = (dtc.Rows(0).Item("HireAumphur"))
                End If
                GetTambon3()
                If IsDBNull(dtc.Rows(0).Item("HireTambol")) Then
                    CmbTumb1.SelectedIndex = -1
                Else
                    CmbTumb1.SelectedValue = (dtc.Rows(0).Item("HireTambol"))
                End If

                txtJuTel.Text = ChkDBNull(dtc.Rows(0).Item("HireTelNo").ToString)
                txtJuPostCode.Text = ChkDBNull(dtc.Rows(0).Item("HirePostCode").ToString)

                btnJuD1.Enabled = True
                btnJuD2.Enabled = True
                btnJuD3.Enabled = True
                btnJuD4.Enabled = True
                btnJuD5.Enabled = True
                btnJuD6.Enabled = True
                btnSaveJuDAdden.Enabled = True
                btnPrintAddendum.Enabled = True
                btnPrintJuD1.Enabled = True
                btnPrintJuD2.Enabled = True
                btnPrintContract.Enabled = True
                btnPrintMemo.Enabled = True
                btnPrintRecord1.Enabled = True
                btnPrintRecord2.Enabled = True
            Else
                'ClearJu()
                btnJuD1.Enabled = False
                btnJuD2.Enabled = False
                btnJuD3.Enabled = False
                btnJuD4.Enabled = False
                btnJuD5.Enabled = False
                btnJuD6.Enabled = False
                btnSaveJuDAdden.Enabled = False
                btnPrintAddendum.Enabled = False
                btnPrintJuD1.Enabled = False
                btnPrintJuD2.Enabled = False
                btnPrintContract.Enabled = False
                btnPrintMemo.Enabled = False
                btnPrintRecord1.Enabled = False
                btnPrintRecord2.Enabled = False
            End If
        Else
            cSql = "Select * from mCustomer a left join mCustInfo b on a.Cust_Code = b.Cust_Code where a.Cust_Code ='" & Trim(txtCIFid.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then

                'txtJuName.Text = txtCustName.Text
                txtJuIdCard.Text = ChkDBNull(dtc.Rows(0).Item("Cust_RegistID").ToString)

                txtJuNation.Text = ChkDBNull(dtc.Rows(0).Item("Cust_Nation").ToString)
                txtJuRace.Text = ChkDBNull(dtc.Rows(0).Item("Cust_Race").ToString)

                If Not IsDBNull(dtc.Rows(0).Item("Cust_BirthDate")) Then
                    ' txtJuAge.Text = DateDiff(DateInterval.Year, ChkDBNull(dtc.Rows(0).Item("Cust_BirthDate").ToString), Now)
                Else
                    txtJuAge.Text = ""
                End If

                If IsDBNull(dtc.Rows(0).Item("Cust_Marital")) Then
                    rbSingle.Checked = False
                    rbWidow.Checked = False
                    rbMarried.Checked = False
                ElseIf dtc.Rows(0).Item("Cust_Marital") = "S" Then
                    rbSingle.Checked = True
                ElseIf dtc.Rows(0).Item("Cust_Marital") = "D" Then
                    rbWidow.Checked = True
                ElseIf dtc.Rows(0).Item("Cust_Marital") = "M" Then
                    rbMarried.Checked = True
                End If

                txtJuSpName.Text = ChkDBNull(dtc.Rows(0).Item("Cust_Spouse_Name").ToString)

                txtJuAddress.Text = ChkDBNull(dtc.Rows(0).Item("Cust_Add1_Name").ToString)

                txtJuAddrNo.Text = ChkDBNull(dtc.Rows(0).Item("Cust_Add1_RoomNo").ToString)
                txtJuMoo.Text = ChkDBNull(dtc.Rows(0).Item("Cust_Add1_Moo").ToString)
                txtJuSoi.Text = ChkDBNull(dtc.Rows(0).Item("Cust_Add1_Soi").ToString)
                txtJuRoad.Text = ChkDBNull(dtc.Rows(0).Item("Cust_Add1_Road").ToString)

                If IsDBNull(dtc.Rows(0).Item("Cust_Add1_Province")) Then
                    CmbProv1.SelectedIndex = -1
                Else
                    CmbProv1.SelectedValue = (dtc.Rows(0).Item("Cust_Add1_Province"))
                End If
                If IsDBNull(dtc.Rows(0).Item("Cust_Add1_Aumper")) Then
                    CmbAump1.SelectedIndex = -1
                Else
                    CmbAump1.SelectedValue = (dtc.Rows(0).Item("Cust_Add1_Aumper"))
                End If
                GetTambon3()
                If IsDBNull(dtc.Rows(0).Item("Cust_Add1_Tambon")) Then
                    CmbTumb1.SelectedIndex = -1
                Else
                    CmbTumb1.SelectedValue = (dtc.Rows(0).Item("Cust_Add1_Tambon"))
                End If

                txtJuTel.Text = ChkDBNull(dtc.Rows(0).Item("Cust_Add1_Telno").ToString)
                txtJuPostCode.Text = ChkDBNull(dtc.Rows(0).Item("Cust_Add1_PostCode").ToString)
            End If

            cSql = "Select * from pAppJuristic where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                If Not IsDBNull(dtc.Rows(0).Item("Eventdate")) Then
                    MaskJu.Checked = True
                    MaskJu.Value = dtc.Rows(0).Item("Eventdate")
                Else
                    ClsDTP(MaskJu)
                End If

                txtJuTypeName.Text = ChkDBNull(dtc.Rows(0).Item("RegistHeader").ToString)
                txtJuLandOff.Text = ChkDBNull(dtc.Rows(0).Item("RegistOffice").ToString)

                txtJuName.Text = ChkDBNull(dtc.Rows(0).Item("HireName").ToString)
                txtJuAmount.Text = ShowNumber(ChkDBNull(dtc.Rows(0).Item("RegistAmount").ToString), 2)
                txtAmtJu.Text = ShowNumber(chkDBNull(dtc.Rows(0).Item("RegistAmount").ToString), 2)
                If txtJuAmount.Text <> "" Or ChkNumber(txtJuAmount.Text) <> 0 Then
                    txtJuDAmt.Text = txtJuAmount.Text
                End If
                txtJuChar.Text = chkDBNull(dtc.Rows(0).Item("RegistAmtWord").ToString)

                    txtLawID.Text = chkDBNull(dtc.Rows(0).Item("RegistPerson").ToString)
                    txtLawID2.Text = chkDBNull(dtc.Rows(0).Item("RegistPerson2").ToString)

                    btnJuD1.Enabled = True
                    btnJuD2.Enabled = True
                    btnJuD3.Enabled = True
                    btnJuD4.Enabled = True
                    btnJuD5.Enabled = True
                    btnJuD6.Enabled = True
                    btnSaveJuDAdden.Enabled = True
                    btnPrintAddendum.Enabled = True
                    btnPrintJuD1.Enabled = True
                    btnPrintJuD2.Enabled = True
                    btnPrintContract.Enabled = True
                    btnPrintMemo.Enabled = True
                    btnPrintRecord1.Enabled = True
                    btnPrintRecord2.Enabled = True
                Else
                    'ClearJu()
                    btnJuD1.Enabled = False
                btnJuD2.Enabled = False
                btnJuD3.Enabled = False
                btnJuD4.Enabled = False
                btnJuD5.Enabled = False
                btnJuD6.Enabled = False
                btnSaveJuDAdden.Enabled = False
                btnPrintAddendum.Enabled = False
                btnPrintJuD1.Enabled = False
                btnPrintJuD2.Enabled = False
                btnPrintContract.Enabled = False
                btnPrintMemo.Enabled = False
                btnPrintRecord1.Enabled = False
                btnPrintRecord2.Enabled = False
            End If
        End If

        cSql = "Select * from View_mLawDealer where DealerID ='" & txtLawID2.Text & "'"
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            TxtLawName2.Text = ChkDBNull(dtc.Rows(0).Item("DealerName").ToString)
        End If

        If txtJuAmount.Text = "" Then
            If rbLand.Checked = True Or rbCondo.Checked = True Then
                cSql = "Select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then

                    txtJuAmount.Text = ChkNumber(dtc.Rows(0).Item("LoanAmount").ToString)
                    txtAmtJu.Text = ShowNumber(ChkNumber(dtc.Rows(0).Item("LoanAmount").ToString), 2)
                    txtJuAmount_LostFocus(Nothing, Nothing)
                End If
            Else
                txtJuAmount.Text = ""
                txtAmtJu.Text = ""
            End If
        End If

        cSql = "Select * from pAppJuristicDelay where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then

            ShowInform()
            InitJUD()
        End If

        cSql = "select * from pAppJuristicDet where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then

            If IsDBNull(dtc.Rows(0).Item("AmtFlag")) Then
                ChkBuyLand.Checked = False
            ElseIf dtc.Rows(0).Item("AmtFlag") = "Y" Then
                ChkBuyLand.Checked = True
            ElseIf dtc.Rows(0).Item("AmtFlag") = "N" Then
                ChkBuyLand.Checked = False
            End If

            If IsDBNull(dtc.Rows(0).Item("JuFlag")) Then
                rbJuD21.Checked = False
                rbJuD22.Checked = False
            ElseIf dtc.Rows(0).Item("JuFlag") = "N" Then
                rbJuD21.Checked = True
            ElseIf dtc.Rows(0).Item("JuFlag") = "Y" Then
                rbJuD22.Checked = True
            End If

            txtJuDocType.Text = ChkDBNull(dtc.Rows(0).Item("JuDocType").ToString)

            txtJuDRegDe.Text = ChkDBNull(dtc.Rows(0).Item("RegistDetail").ToString)

            txtJuDocTypeBy.Text = ChkDBNull(dtc.Rows(0).Item("JuBy").ToString)

            txtJuDocLand.Text = ChkDBNull(dtc.Rows(0).Item("JuLandInfo").ToString)

            txtJuDPerson1.Text = ChkDBNull(dtc.Rows(0).Item("JuPerson1").ToString)

            txtJuDPerson2.Text = ChkDBNull(dtc.Rows(0).Item("JuPerson2").ToString)

            txtJuDHead.Text = ChkDBNull(dtc.Rows(0).Item("AuthHeader").ToString)

            txtJuDauthDe.Text = ChkDBNull(dtc.Rows(0).Item("AuthDetail").ToString)

            txtJuDBy.Text = ChkDBNull(dtc.Rows(0).Item("AuthBy").ToString)

            txtJuDWit1.Text = ChkDBNull(dtc.Rows(0).Item("Witness1").ToString)

            txtJuDWit2.Text = ChkDBNull(dtc.Rows(0).Item("Witness2").ToString)

            If Not IsDBNull(dtc.Rows(0).Item("LegalDate")) Then
                MaskLegal.Checked = True
                MaskLegal.Value = dtc.Rows(0).Item("LegalDate")
            Else
                ClsDTP(MaskLegal)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("MortgageDate2")) Then
                MaskJuDet2Mort.Checked = True
                MaskJuDet2Mort.Value = dtc.Rows(0).Item("MortgageDate2")
            Else
                ClsDTP(MaskJuDet2Mort)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("MortgageeDate2")) Then
                MaskJuDet2MortReceive.Checked = True
                MaskJuDet2MortReceive.Value = dtc.Rows(0).Item("MortgageeDate2")
            Else
                ClsDTP(MaskJuDet2MortReceive)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("MortgageDate3")) Then
                MaskJuDet3Mort.Checked = True
                MaskJuDet3Mort.Value = dtc.Rows(0).Item("MortgageDate3")
            Else
                ClsDTP(MaskJuDet3Mort)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("MortgageeDate3")) Then
                MaskJuDet3MortReceive.Checked = True
                MaskJuDet3MortReceive.Value = dtc.Rows(0).Item("MortgageeDate3")
            Else
                ClsDTP(MaskJuDet3MortReceive)
            End If


            txtJuDLeFor.Text = ChkDBNull(dtc.Rows(0).Item("LegalFor").ToString)

            txtJuDAmt.Text = ShowNumber(ChkDBNull(dtc.Rows(0).Item("LegalAmt").ToString))
            If txtJuDAmt.Text = "" Or ChkNumber(txtJuDAmt.Text) = 0 Then
                txtJuDAmt.Text = ShowNumber(ChkNumber(txtJuAmount.Text))
            End If
            txtJuDIntRate.Text = chkDBNull(dtc.Rows(0).Item("LegalIntRate").ToString)
            Dim xRateType As String = ""
            Dim xSpread As String = ""
            Dim xBaseIntRate As String = ""
            Dim xIntRate As String = ""
            If txtJuDIntRate.Text = "" Or chkDBNull(dtc.Rows(0).Item("LegalIntRate").ToString) = "" Or IsDBNull(dtc.Rows(0).Item("LegalIntRate").ToString) = True Then
                cSql = "Select * from pAppInterestRate where AppID ='" & lblAppID.Text & "' "
                dt1 = GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    xRateType = chkDBNull(dt1.Rows(0).Item("RateType").ToString)
                    xSpread = ChkNumber(dt1.Rows(0).Item("Spread"))
                    xBaseIntRate = ChkNumber(dt1.Rows(0).Item("BaseIntRate"))
                    xIntRate = ChkNumber(dt1.Rows(0).Item("IntRate"))
                End If
                dt1.Dispose()
                If xRateType = "MLR" Then
                    txtJuDIntRate.Text = "MLR +-" & xSpread & " อัตราดอกเบี้ย MLR " & xBaseIntRate
                ElseIf xRateType <> "MLR" Then
                    txtJuDIntRate.Text = xIntRate & " %"
                End If
            End If

            txtJuDLeCopy1.Text = ChkDBNull(dtc.Rows(0).Item("LegalCopy1").ToString)
            txtJuDLeCopy2.Text = ChkDBNull(dtc.Rows(0).Item("LegalCopy2").ToString)
            txtJuDLeCopy3.Text = ChkDBNull(dtc.Rows(0).Item("LegalCopy3").ToString)
            txtJuDLeCopyFor.Text = ChkDBNull(dtc.Rows(0).Item("LegalCopyFor").ToString)
            txtJuDLeCopyAmt.Text = ChkDBNull(dtc.Rows(0).Item("LegalCopyAmt").ToString)
            txtJuDLeBy.Text = ChkDBNull(dtc.Rows(0).Item("LegalBy").ToString)

            'หนังสือสัญญาต่อท้าย
            If Not IsDBNull(dtc.Rows(0).Item("AddenDate")) Then
                MaskJudAdd.Checked = True
                MaskJudAdd.Value = dtc.Rows(0).Item("AddenDate")
            Else
                ClsDTP(MaskJudAdd)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("AddenDate2")) Then
                MaskJudAdd2.Checked = True
                MaskJudAdd2.Value = dtc.Rows(0).Item("AddenDate2")
            Else
                ClsDTP(MaskJudAdd2)
            End If

            txtJudAddinsure.Text = ChkDBNull(dtc.Rows(0).Item("AddenInsure").ToString)
            txtJudAddFor.Text = ChkDBNull(dtc.Rows(0).Item("AddenFor").ToString)
            txtJudAddYear.Text = ChkDBNull(dtc.Rows(0).Item("AddenPerYear").ToString)
            txtJudAddCopy1.Text = ChkDBNull(dtc.Rows(0).Item("AddenCopy1").ToString)
            txtJudAddCopy2.Text = ChkDBNull(dtc.Rows(0).Item("AddenCopy2").ToString)
            txtJudAddWit1.Text = ChkDBNull(dtc.Rows(0).Item("AddenWitness1").ToString)
            txtJudAddWit2.Text = ChkDBNull(dtc.Rows(0).Item("AddenWitness2").ToString)

            '------บันทึกถ้อยคำปรกติ

            If Not IsDBNull(dtc.Rows(0).Item("MemoDate1")) Then
                MaskMemo1.Checked = True
                MaskMemo1.Value = dtc.Rows(0).Item("MemoDate1")
            Else
                ClsDTP(MaskMemo1)
            End If

            txtMemoDet.Text = ChkDBNull(dtc.Rows(0).Item("MemoDetail").ToString)

            txtMemoAmt.Text = ChkDBNull(dtc.Rows(0).Item("MemoAmt").ToString)

            txtMemoBy.Text = ChkDBNull(dtc.Rows(0).Item("MemoBy").ToString)


            If Not IsDBNull(dtc.Rows(0).Item("MemoDate2")) Then
                MaskMemo2.Checked = True
                MaskMemo2.Value = dtc.Rows(0).Item("MemoDate2")
            Else
                ClsDTP(MaskMemo2)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("MemoDate3")) Then
                MaskMemo3.Checked = True
                MaskMemo3.Value = dtc.Rows(0).Item("MemoDate3")
            Else
                ClsDTP(MaskMemo3)
            End If

            txtMortgagee.Text = ChkDBNull(dtc.Rows(0).Item("Mortgagee").ToString)
            txtMortgage.Text = ChkDBNull(dtc.Rows(0).Item("Mortgage").ToString)
            txtMemoWit1.Text = ChkDBNull(dtc.Rows(0).Item("MemoWit1").ToString)
            txtMemoWit2.Text = ChkDBNull(dtc.Rows(0).Item("MemoWit2").ToString)


            '-----บันทึกถ้อยคำ niti

            If IsDBNull(dtc.Rows(0).Item("BuyLandFlag")) Then
                ChkBuyLand.Checked = False
            ElseIf dtc.Rows(0).Item("BuyLandFlag") = "Y" Then
                ChkBuyLand.Checked = True
            ElseIf dtc.Rows(0).Item("BuyLandFlag") = "N" Then
                ChkBuyLand.Checked = False
            End If

            txtPeopleAmt1.Text = ChkDBNull(ChkNumber(dtc.Rows(0).Item("ThaiPersonAmt").ToString))
            txtPeopleAmt2.Text = ChkDBNull(ChkNumber(dtc.Rows(0).Item("NitiTHPersonAmt").ToString))
            txtPeopleAmt3.Text = ChkDBNull(ChkNumber(dtc.Rows(0).Item("PersonAmt").ToString))
            txtPeopleAmt4.Text = ChkDBNull(ChkNumber(dtc.Rows(0).Item("NitiPersonAmt").ToString))
            txtShareAmt1.Text = ChkDBNull(ChkNumber(dtc.Rows(0).Item("THShareAmt").ToString))
            txtShareAmt2.Text = ChkDBNull(ChkNumber(dtc.Rows(0).Item("NitiTHShareAmt").ToString))
            txtShareAmt3.Text = ChkDBNull(ChkNumber(dtc.Rows(0).Item("ShareAmt").ToString))
            txtShareAmt4.Text = ChkDBNull(ChkNumber(dtc.Rows(0).Item("NitiShareAmt").ToString))

            txtLandPrice.Text = ShowNumber(ChkNumber(dtc.Rows(0).Item("LandPrice").ToString), 2)
            txtBuyFor.Text = ChkDBNull(dtc.Rows(0).Item("BuyFor").ToString)

            If Not IsDBNull(dtc.Rows(0).Item("MeetingDate")) Then
                MaskMeeting.Checked = True
                MaskMeeting.Value = dtc.Rows(0).Item("MeetingDate")
            Else
                ClsDTP(MaskMeeting)
            End If

            txtObjective.Text = ChkDBNull(dtc.Rows(0).Item("ComObjective").ToString)
            txtRecordDetail.Text = ChkDBNull(dtc.Rows(0).Item("RecordDetail").ToString)



        Else

            ClearJuDet()
            Dim JuAmtTH As String = ""
            JuAmtTH = GetAmtThaiWord(Format(txtJuAmount.Text))

            Dim cCustHolder As String = ""
            Dim cCustWithHolder As String = ""

            cSql = "Select * from pAppContract where AppID ='" & lblAppID.Text & "' "
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCustHolder = chkDBNull(dt2.Rows(0).Item("BorrowName").ToString)
            End If

            If cCustHolder <> "" Then
                cCustWithHolder = txtCIFName.Text & " " & cCustHolder
            Else
                cCustWithHolder = txtCIFName.Text
            End If

            txtJuDHead.Text = "รับจำนองที่ดินพร้อมสิ่งปลูกสร้าง รวมสิบเอ็ดโฉนด"
            txtJuDBy.Text = "โดยนายเกรียงไกร ศิระวณิชการ และนางสาวอังคณา หวังชัย"

            txtJuDRegDe.Text = "(๓) สิ่งปลูกสร้างที่มีอยู่แล้วในขณะนี้และที่จะมีขึ้นใหม่ในภายหน้าให้รวมจำนองด้วยทั้งสิ้น
(๔) เพื่อเป็นประกันหนี้เงินกู้ของ " & cCustWithHolder & " ผู้กู้ ที่มีต่อบริษัท เครดิตฟองซิเอร์ แคปปิตอล ลิ้งค์ จำกัด ผู้รับจำนอง เป็นเงินจำนวน " & ShowNumber(txtJuAmount.Text) & " บาท (" & JuAmtTH & ") อัตราดอกเบี้ยร้อยละ MLR + 1.00 ต่อปี (ปัจจุบันอัตราดอกเบี้ย MLR อยู่ที่ร้อยละ 8.50 ต่อปี)  นำส่งเดือนละครั้งเสมอไป"
            txtJuDauthDe.Text = "รับจำนองที่ดินแปลงเครื่องหมายดังกล่าวข้างบนนี้ พร้อมสิ่งปลูกสร้างที่มีอยู่แล้วในขณะนี้และที่จะมีขึ้นใหม่ในภายหน้า เพื่อเป็นประกันหนี้เงินกู้ของ " & cCustWithHolder & " ผู้กู้ ที่มีต่อบริษัทเครดิตฟองซิเอร์ แคปปิตอล ลิ้งค์ จำกัด ผู้รับจำนอง เป็นเงินจำนวน " & ShowNumber(txtJuAmount.Text) & " บาท (" & JuAmtTH & ") อัตราดอกเบี้ยร้อยละ MLR + 1.00 ต่อปี (ปัจจุบันอัตราดอกเบี้ย MLR อยู่ที่ร้อยละ 8.50 ต่อปี)  นำส่งเดือนละครั้ง ส่วนเงื่อนไขและข้อตกลงอื่นๆ ให้เป็นไปตามหนังสือสัญญาต่อท้ายสัญญาจำนองทุกประการ และให้ถือหนังสือสัญญาต่อท้ายสัญญาจำนองเป็นส่วนหนึ่งของสัญญาจำนองนี้ด้วย ตลอดจนให้ถ้อยคำต่าง ๆ ต่อพนักงานเจ้าหน้าที่ รวมทั้งให้มีอำนาจลงลายมือชื่อรับรองเอกสารหลักฐานที่เกี่ยวกับเรื่องนี้ และอื่นๆ ที่เกี่ยวข้องแทนข้าพเจ้าจนเสร็จการ"
            txtJuDWit1.Text = "นายศรเทพ เกตุแก้ว"
            txtJuDWit2.Text = "นางสาวศิราณี ลาตีฟี"
            txtJuDLeFor.Text = "เป็นประกันหนี้เงินกู้ของ " & cCustWithHolder & " ผู้กู้ ที่มีต่อบริษัทเครดิตฟองซิเอร์ แคปปิตอล ลิ้งค์ จำกัด ผู้รับจำนอง"
            txtJuDLeBy.Text = "นายสุวัชชัย หมั่นไชย"
            txtJuDIntRate.Text = "MLR + 1 อัตราดอกเบี้ย MLR 8.5"
            txtJuDocTypeBy.Text = "นายสุวัชชัย หมั่นไชย"
        End If
            Dim xRawang As String = ""
        Dim cutRawang As String = ""
        Dim xDeedNo As String = ""
        Dim cutDeed As String = ""
        Dim xLandNo As String = ""
        Dim cutLandNo As String = ""
        Dim xSurPageNo As String = ""
        Dim cutSurPageNo As String = ""
        Dim cutProvince As String = ""
        Dim cutTambol As String = ""
        Dim cutAumphur As String = ""

        Dim xFloor As String = ""
        Dim cutFloor As String = ""
        Dim xRoomNo As String = ""
        Dim cutRoomNo As String = ""
        Dim xArea As String = ""
        Dim cutArea As String = ""
        Dim cutBuild As String = ""
        Dim cutRegist As String = ""
        Dim cutCondoName As String = ""
        Dim cutCount As Integer = 0

        cSql = "Select * from View_SelectJuristic where JurisSeq='" & txtCollcus.Text & "' and ConID='" & lblConNo.Text & "'"
        dtc = GetExecuteDataTable1(cSql)
        If dtc.Rows.Count <= 0 Then
            txtCutDeedNo.Text = ""
            txtCutLandNo.Text = ""
            txtCutPageNo.Text = ""
            txtCutTamBol.Text = ""
            txtCutAumphur.Text = ""
            txtCutProvince.Text = ""
            txtRawang.Text = ""
            txtCutRegistNo.Text = ""
            txtCutArea.Text = ""
            txtCutRoomNo.Text = ""
            txtCutBuildNo.Text = ""
            txtCutFloor.Text = ""
            txtCutCondoName.Text = ""
            'ClearJu()
            ClearJuDet()

            txtJuDBy.Text = "โดยนายเกรียงไกร ศิระวณิชการ และนางสาวอังคณา หวังชัย"
            txtJuDRegDe.Text = "( ๔ ) "
            txtJuDauthDe.Text = "แทนข้าพเจ้าจนเสร็จการ"
            Exit Sub
        End If
        dtc.Dispose()

        If txtSCollType.Text = "1001" Or txtSCollType.Text = "1002" Then
            cSql = "Select * from View_SelectJuristic where JurisSeq='" & txtCollcus.Text & "' and ConID='" & lblConNo.Text & "'"
            dtc = GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                For i As Integer = 0 To dtc.Rows.Count - 1
                    xDeedNo = chkDBNull(dtc.Rows(i).Item("DeedNo"))
                    xLandNo = chkDBNull(dtc.Rows(i).Item("LandNo"))

                    cutProvince = chkDBNull(dtc.Rows(0).Item("nProvince"))
                    cutTambol = chkDBNull(dtc.Rows(0).Item("nTambol"))
                    cutAumphur = chkDBNull(dtc.Rows(0).Item("nAumphur"))
                    If i = 0 Then
                        cutDeed = xDeedNo
                        cutLandNo = xLandNo
                        cutSurPageNo = xSurPageNo

                    Else
                        cutDeed = cutDeed + "," + xDeedNo
                        cutLandNo = cutLandNo + "," + xLandNo
                        cutSurPageNo = cutSurPageNo + "," + xSurPageNo
                    End If
                    cutCount = i + 1
                Next
            End If
            dtc.Dispose()

            cSql = "Select Distinct(Rawang) from View_SelectJuristic where JurisSeq='" & txtCollcus.Text & "' and ConID='" & lblConNo.Text & "'"
            dtc = GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                For i As Integer = 0 To dtc.Rows.Count - 1
                    xRawang = chkDBNull(dtc.Rows(i).Item("Rawang"))
                    If i = 0 Then
                        cutRawang = xRawang
                    Else
                        cutRawang = cutRawang + "," + xRawang
                    End If
                Next
            End If
            dtc.Dispose()

        ElseIf txtSCollType.Text = "1003" Then
            cSql = "Select * from View_SelectJuristic where JurisSeq='" & txtCollcus.Text & "' and ConID='" & lblConNo.Text & "'"
            dtc = GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                For i As Integer = 0 To dtc.Rows.Count - 1
                    xRoomNo = dtc.Rows(i).Item("RoomNo")
                    xArea = dtc.Rows(i).Item("Area")

                    cutDeed = chkDBNull(dtc.Rows(0).Item("DeedNo"))
                    cutProvince = chkDBNull(dtc.Rows(0).Item("nProvince"))
                    cutTambol = chkDBNull(dtc.Rows(0).Item("nTambol"))
                    cutAumphur = chkDBNull(dtc.Rows(0).Item("nAumphur"))
                    cutRegist = chkDBNull(dtc.Rows(0).Item("RegistNo"))
                    cutBuild = chkDBNull(dtc.Rows(0).Item("BuildNo"))
                    cutCondoName = chkDBNull(dtc.Rows(0).Item("LandNo"))

                    If i = 0 Then
                        cutRoomNo = xRoomNo
                        cutArea = xArea

                    Else
                        cutRoomNo = cutRoomNo + "," + xRoomNo
                        cutArea = cutArea + "," + xArea
                    End If
                    cutCount = i + 1
                Next
            End If
            dtc.Dispose()

            cSql = "Select Distinct(floorno) from View_SelectJuristic where JurisSeq='" & txtCollcus.Text & "' and ConID='" & lblConNo.Text & "'"
            dtc = GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                For i As Integer = 0 To dtc.Rows.Count - 1
                    xFloor = chkDBNull(dtc.Rows(i).Item("FloorNo"))
                    If i = 0 Then
                        cutFloor = xFloor
                    Else
                        cutFloor = cutFloor + "," + xFloor
                    End If
                Next
            End If
            dtc.Dispose()

        End If

        txtCutDeedNo.Text = cutDeed
        txtCutLandNo.Text = cutLandNo
        txtCutPageNo.Text = cutSurPageNo
        txtCutTamBol.Text = cutTambol
        txtCutAumphur.Text = cutAumphur
        txtCutProvince.Text = cutProvince
        txtRawang.Text = cutRawang
        txtCutRegistNo.Text = cutRegist
        txtCutArea.Text = cutArea
        txtCutRoomNo.Text = cutRoomNo
        txtCutBuildNo.Text = cutBuild
        txtCutFloor.Text = cutFloor
        txtCutCondoName.Text = cutCondoName
        txtCutRawang.Text = cutRawang




        'txtSeqCount.Text = cutCount



        If txtSMortType.Text = "M" Then
            If txtSCollType.Text = "1001" Or txtSCollType.Text = "1002" And cutCount > 1 Then
                txtCollDet.Text = "หนังสือสัญญาจำนองที่ดินเป็นประกันรวม " & cutCount & " โฉนด"
                txtJuDHead.Text = "รับจำนองที่ดิน รวม" & cutCount & "โฉนด"
                txtJuDocType.Text = "จำนองที่ดินเป็นประกัน รวม" & cutCount & "โฉนด"
            ElseIf txtSCollType.Text = "1001" Or txtSCollType.Text = "1002" And cutCount <= 1 Then
                txtCollDet.Text = "หนังสือสัญญาจำนองที่ดิน"
                txtJuDHead.Text = "รับจำนองที่ดิน"
                txtJuDocType.Text = "จำนองที่ดินเป็นประกัน"
            ElseIf txtSCollType.Text = "1003" And cutCount > 1 Then
                txtCollDet.Text = "หนังสือสัญญาจำนองอาคารชุดเป็นประกันรวม " & cutCount & " โฉนด"
                txtJuDHead.Text = "รับจำนองอาคารชุด รวม" & cutCount & "โฉนด"
                txtJuDocType.Text = "จำนองอาคารชุดเป็นประกัน รวม" & cutCount & "โฉนด"
            ElseIf txtSCollType.Text = "1003" And cutCount <= 1 Then
                txtCollDet.Text = "หนังสือสัญญาจำนองอาคารชุด"
                txtJuDHead.Text = "รับจำนองอาคารชุด"
                txtJuDocType.Text = "จำนองอาคารชุดเป็นประกัน"
            End If
        End If

        If txtSMortType.Text = "S" Then
            If txtSCollType.Text = "1001" Or txtSCollType.Text = "1002" And cutCount > 1 Then
                txtCollDet.Text = "หนังสือสัญญาจำนองเพิ่มหลักทรัพย์ที่ดินเป็นประกันรวม " & cutCount & " โฉนด"
                txtJuDHead.Text = "รับจำนองเพิ่มหลักทรัพย์ที่ดิน รวม" & cutCount & "โฉนด"
                txtJuDocType.Text = "จำนองเพิ่มหลักทรัพย์ที่ดินเป็นประกัน รวม" & cutCount & "โฉนด"
            ElseIf txtSCollType.Text = "1001" Or txtSCollType.Text = "1002" And cutCount <= 1 Then
                txtCollDet.Text = "หนังสือสัญญาจำนองเพิ่มหลักทรัพย์ที่ดิน"
                txtJuDHead.Text = "รับจำนองเพิ่มหลักทรัพย์ที่ดิน"
                txtJuDocType.Text = "จำนองเพิ่มหลักทรัพย์ที่ดินเป็นประกัน"
            ElseIf txtSCollType.Text = "1003" And cutCount > 1 Then
                txtCollDet.Text = "หนังสือสัญญาจำนองเพิ่มหลักทรัพย์อาคารชุดเป็นประกันรวม " & cutCount & " โฉนด"
                txtJuDHead.Text = "รับจำนองเพิ่มหลักทรัพย์อาคารชุด รวม" & cutCount & "โฉนด"
                txtJuDocType.Text = "จำนองเพิ่มหลักทรัพย์อาคารชุดเป็นประกัน รวม" & cutCount & "โฉนด"
            ElseIf txtSCollType.Text = "1003" And cutCount <= 1 Then
                txtCollDet.Text = "หนังสือสัญญาจำนองเพิ่มหลักทรัพย์อาคารชุด"
                txtJuDHead.Text = "รับจำนองเพิ่มหลักทรัพย์อาคารชุด"
                txtJuDocType.Text = "จำนองเพิ่มหลักทรัพย์อาคารชุดเป็นประกัน"
            End If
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


            txtMinNo.Text = ChkDBNull(.Cells(1).Value.ToString)

            txtMaxNo.Text = ChkDBNull(.Cells(2).Value.ToString)


            If IsDBNull(.Cells(3).Value) = True Then
                CmbPayType2.SelectedIndex = -1
            Else
                CmbPayType2.SelectedIndex = ChkDBNull(.Cells(3).Value)
            End If

            If IsDBNull(.Cells(5).Value) = True Then
                CmbIntRate2.SelectedIndex = -1
            Else
                CmbIntRate2.SelectedValue = ChkDBNull(.Cells(5).Value)
            End If


            txtBaseInt.Text = ChkDBNull(.Cells(6).Value.ToString)

            txtSpread2.Text = ChkDBNull(.Cells(7).Value.ToString)

            txtIntRate.Text = ChkDBNull(.Cells(8).Value.ToString)

            txtIntPeAmt.Text = ChkDBNull(.Cells(9).Value)


        End With
    End Sub

    Private Sub txtJuMoo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJuMoo.KeyPress
        e.Handled = KeyNumber(txtJuMoo.Text, e)
    End Sub

    Private Sub btnlaw2_Click(sender As Object, e As EventArgs) Handles btnlaw2.Click
        Dim frm As New frmFindData
        frm.GroupID = "ค้นหารายชื่อ"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtLawID2.Text = frm.FindId
            If txtLawID2.Text = txtLawID.Text Then
                MsgBox("Do Not Insert The Same AuthDealer Code", MsgBoxStyle.Information)
                txtLawID2.Text = ""
                TxtLawName2.Text = ""
                Exit Sub
            End If
            TxtLawName2.Text = frm.FindName
            btnlaw2.Focus()
        End If
    End Sub

    Private Sub btnJuD5_Click(sender As Object, e As EventArgs) Handles btnJuD5.Click
        Dim cBuy As String = ""
        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim timeMeet As String = ""

        If MaskMeeting.Checked = True Then
            timeMeet = MaskMeeting.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If ChkBuyLand.Checked = True Then
            cBuy = "Y"
        Else
            cBuy = "N"
        End If

        Try
            BeginTran()
            cSql = "select * from pAppJuristicDet where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then

                cSql = "insert into pAppJuristicDet (BuyLandFlag,ThaiPersonAmt,NitiTHPersonAmt,PersonAmt,NitiPersonAmt,THShareAmt,NitiTHShareAmt,
                        ShareAmt,NitiShareAmt,LandPrice,BuyFor,MeetingDate,ComObjective,RecordDetail) values ('" _
                        & Trim(cBuy) & "','" & ChkNumber(txtPeopleAmt1.Text) & "','" & ChkNumber(txtPeopleAmt2.Text) & "','" _
                        & ChkNumber(txtPeopleAmt3.Text) & "','" & ChkNumber(txtPeopleAmt4.Text) & "','" & ChkNumber(txtShareAmt1.Text) & "','" _
                        & ChkNumber(txtShareAmt2.Text) & "','" & ChkNumber(txtShareAmt3.Text) & "','" & ChkNumber(txtShareAmt4.Text) & "','" _
                        & Trim(txtLandPrice.Text) & "','" & Trim(txtBuyFor.Text) & "'," & IIf(timeMeet = "", "null", "'" & timeMeet & "'") & ",'" _
                        & Trim(txtObjective.Text) & "','" & Trim(txtRecordDetail.Text) & "')"
                GetExecuteNonQueryTran(cSql)

            Else
                cSql = "update pAppJuristicDet set BuyLandFlag='" & Trim(cBuy) & "',ThaiPersonAmt='" & ChkNumber(txtPeopleAmt1.Text) & "'," _
                  & "NitiTHPersonAmt='" & Trim(txtPeopleAmt2.Text) & "',PersonAmt='" & Trim(txtPeopleAmt3.Text) & "',NitiPersonAmt='" & Trim(txtPeopleAmt4.Text) & "'," _
                  & "THShareAmt='" & Trim(txtShareAmt1.Text) & "',NitiTHShareAmt='" & Trim(txtShareAmt2.Text) & "',ShareAmt='" & Trim(txtShareAmt3.Text) & "'," _
                  & "NitiShareAmt='" & Trim(txtShareAmt4.Text) & "',LandPrice='" & Trim(txtLandPrice.Text) & "',BuyFor='" & Trim(txtBuyFor.Text) & "'," _
                  & "MeetingDate=" & IIf(timeMeet = "", "null", "'" & timeMeet & "'") & ",ComObjective='" & Trim(txtObjective.Text) & "',RecordDetail='" & Trim(txtRecordDetail.Text) & "'" _
                  & " where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "

                GetExecuteNonQueryTran(cSql)
            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub txtLandPrice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLandPrice.KeyPress
        e.Handled = KeyNumber(txtLandPrice.Text, e)
    End Sub

    Private Sub txtAmtJu_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmtJu.KeyPress
        e.Handled = KeyNumber(txtAmtJu.Text, e)
    End Sub

    'Private Sub txtJuDAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJuDAmt.KeyPress
    '    e.Handled = KeyNumber(txtJuDAmt.Text, e)
    'End Sub

    Private Sub txtJuDLeCopyAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJuDLeCopyAmt.KeyPress
        e.Handled = KeyNumber(txtJuDLeCopyAmt.Text, e)
    End Sub

    Private Sub ChkJuAmt_CheckedChanged(sender As Object, e As EventArgs) Handles ChkJuAmt.CheckedChanged
        If ChkJuAmt.Checked = True Then
            txtAmtJu.Text = ""
        Else
            txtAmtJu.Text = txtJuAmount.Text
        End If
    End Sub

    Private Sub txtLawID2_lostfocus(sender As Object, e As EventArgs) Handles txtLawID2.LostFocus

        If txtLawID2.Text = txtLawID.Text Then
            MsgBox("Do Not Insert The Same AuthDealer Code", MsgBoxStyle.Information)
            txtLawID2.Text = ""
            TxtLawName2.Text = ""
            Exit Sub
        End If

        cSql = "Select * from mAuthDealer where DealerID ='" & txtLawID2.Text & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            TxtLawName2.Text = ChkDBNull(dt1.Rows(0).Item("DealerName").ToString)
        Else
            TxtLawName2.Text = ""
            If txtLawID2.Text = "" Then
                Exit Sub
            Else
                MsgBox("Invalid AuthDealer Code", MsgBoxStyle.Information)
                txtLawID2.Text = ""
            End If
        End If
        dt1.Dispose()

        'If txtLawID.Text = "9999" Then
        '    TxtLawName2.Text = ""
        '    TxtLawName2.ReadOnly = False
        'Else

        '    TxtLawName2.ReadOnly = True
        'End If

        'txtLawID2.Focus()
    End Sub

    Private Sub btnJuD4_Click(sender As Object, e As EventArgs) Handles btnJuD4.Click
        Dim cBuy As String = ""
        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim timeMemo1 As String = ""
        Dim timeMemo2 As String = ""
        Dim timeMemo3 As String = ""

        If MaskMemo1.Checked = True Then
            timeMemo1 = MaskMemo1.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskMemo2.Checked = True Then
            timeMemo2 = MaskMemo2.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskMemo3.Checked = True Then
            timeMemo3 = MaskMemo3.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If



        Try
            BeginTran()
            cSql = "select * from pAppJuristicDet where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then

                cSql = "insert into pAppJuristicDet (AppID,CollID,MemoDetail,MemoAmt,Mortgagee,Mortgage,MemoWit1,MemoWit2,MemoDate1," _
                        & "MemoDate2,MemoDate3,MemoBy) values ('" _
                        & Trim(lblAppID.Text) & "','" & Trim(txtCollcus.Text) & "','" & Trim(txtMemoDet.Text) & "','" _
                        & Trim(txtMemoAmt.Text) & "','" & Trim(txtMortgagee.Text) & "','" _
                        & Trim(txtMortgage.Text) & "','" & Trim(txtMemoWit1.Text) & "','" & Trim(txtMemoWit2.Text) & "'," _
                        & IIf(timeMemo1 = "", "null", "'" & timeMemo1 & "'") & "," & IIf(timeMemo2 = "", "null", "'" & timeMemo2 & "'") & "," _
                        & IIf(timeMemo3 = "", "null", "'" & timeMemo3 & "'") & ",'" & Trim(txtMemoBy.Text) & "')"
                GetExecuteNonQueryTran(cSql)

            Else
                cSql = "update pAppJuristicDet set MemoDetail='" & Trim(txtMemoDet.Text) & "',MemoAmt='" & Trim(txtMemoAmt.Text) & "',MemoBy='" & Trim(txtMemoBy.Text) & "'," _
                  & "Mortgagee='" & Trim(txtMortgagee.Text) & "',Mortgage='" & Trim(txtMortgage.Text) & "',MemoWit1='" & Trim(txtMemoWit1.Text) & "'," _
                  & "MemoWit2='" & Trim(txtMemoWit2.Text) & "',MemoDate1=" & IIf(timeMemo1 = "", "null", "'" & timeMemo1 & "'") & "," _
                  & "MemoDate2=" & IIf(timeMemo2 = "", "null", "'" & timeMemo2 & "'") & ",MemoDate3=" & IIf(timeMemo3 = "", "null", "'" & timeMemo3 & "'") & " " _
                  & " where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "

                GetExecuteNonQueryTran(cSql)
            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnPrintMemo_Click(sender As Object, e As EventArgs) Handles btnPrintMemo.Click
        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""
        '  rptName = "rpt1.rpt"

        'rptCond = "{View_Juristic.AppID}='" & lblAppID.Text & "' and {View_Juristic.CollID}='" & txtCollcus.Text & "' "
        'frmReport.PrintReport2("rptCondoForm17.rpt", rptCond)
        'frmReport.ShowDialog()
        'Me.Cursor = Cursors.Default

        rptCond = "{View_Juristic.AppID}='" & lblAppID.Text & "' and {View_Juristic.CollID}='" & txtCollcus.Text & "' "
        'cifname = txtcustname.text
        If rbCondo.Checked = True Then
            frmReport.PrintReport2("rptCondoForm17.rpt", rptCond)
        ElseIf rbLand.Checked = True Then
            frmReport.PrintReport2("rptLandForm16.rpt", rptCond)
        End If
        Me.Cursor = Cursors.Default
        frmReport.Show()

    End Sub

    Private Sub btnPrintJuD1_Click(sender As Object, e As EventArgs) Handles btnPrintJuD1.Click
        Me.Cursor = Cursors.WaitCursor
        Dim DealCount As String = ""
        Dim dtc As New DataTable

        Dim CollCount As Integer
        Dim cCountSeq As String = ""
        Dim cCollNo As String = ""
        Dim cCollRef As String = ""
        cSql = "select distinct JurisSeq from pAppJuPending where ConID='" & lblConNo.Text & "' and CollNo='" & txtCollNo.Text & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            For p As Integer = 0 To dt2.Rows.Count - 1
                cCountSeq = dt2.Rows(p).Item("JurisSeq").ToString
                cSql = "select * from pAppJuPending where ConID='" & lblConNo.Text & "' and JurisSeq='" & cCountSeq & "'"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    cCollNo = dt1.Rows(0).Item("CollNo").ToString
                    cCollRef = dt1.Rows(0).Item("CollRefNo").ToString
                    If rbCondo.Checked = True Then
                        cSql = "Select * from pCollatCondo where CollNo='" & Trim(cCollNo) & "' "
                        dtc = modCommon.GetExecuteDataTable1(cSql)
                        If dtc.Rows.Count > 0 Then
                            txtNum.Text = chkDBNull(dtc.Rows(0).Item("RoomNo").ToString)
                            txtFloor.Text = chkDBNull(dtc.Rows(0).Item("FloorNo").ToString)
                            txtAreaa.Text = chkDBNull(dtc.Rows(0).Item("Area").ToString)
                            zBuildNo = chkDBNull(dtc.Rows(0).Item("BuildNo").ToString)
                            zDeedNo = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
                            txtcondoname.Text = chkDBNull(dtc.Rows(0).Item("CondoName").ToString)
                            zRegistNo = chkDBNull(dtc.Rows(0).Item("RegistNo").ToString)
                        End If
                        dtc.Dispose()

                        cSql = "select  count(a.CollNo) as ConNum from pAppJuPending as a left outer join " _
                               & "pCollatCondo as b on a.CollNo = b.CollNo " _
                                & " where a.ConID ='" & Trim(lblConNo.Text) & "' and a.JurisSeq ='" & Trim(cCountSeq) & "' and a.CollRefNo ='" & Trim(cCollRef) & "' "
                        dtc = modCommon.GetExecuteDataTable1(cSql)
                        If dtc.Rows.Count > 0 Then
                            cCount = chkDBNull(dtc.Rows(0).Item("ConNum"))
                        End If
                        dtc.Dispose()

                        If cCount > 1 Then
                            cSql = "select  * from pAppJuPending as a left outer join " _
                          & "pCollatCondo as b on a.CollNo = b.CollNo " _
                           & " where a.ConID ='" & Trim(lblConNo.Text) & "' and a.JurisSeq ='" & Trim(cCountSeq) & "' and a.CollRefNo ='" & Trim(cCollRef) & "' "
                            dtc = modCommon.GetExecuteDataTable1(cSql)
                            If dtc.Rows.Count > 0 Then
                                txtNum.Text = chkDBNull(dtc.Rows(0).Item("RoomNo").ToString)
                                txtFloor.Text = chkDBNull(dtc.Rows(0).Item("FloorNo").ToString)
                                txtAreaa.Text = chkDBNull(dtc.Rows(0).Item("Area").ToString)
                                zBuildNo = chkDBNull(dtc.Rows(0).Item("BuildNo").ToString)
                                zRegistNo = chkDBNull(dtc.Rows(0).Item("RegistNo").ToString)
                                zDeedNo = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
                            End If
                            For i = 1 To dtc.Rows.Count - 1

                                'If i > 2 Then Exit For

                                txtNum.Text = txtNum.Text + "," + chkDBNull(dtc.Rows(i).Item("RoomNo").ToString)
                                txtFloor.Text = txtFloor.Text + "," + chkDBNull(dtc.Rows(i).Item("FloorNo").ToString)
                                txtAreaa.Text = txtAreaa.Text + "," + chkDBNull(dtc.Rows(i).Item("Area").ToString)
                                zBuildNo = zBuildNo + "," + chkDBNull(dtc.Rows(i).Item("BuildNo").ToString)
                                zRegistNo = zRegistNo + "," + chkDBNull(dtc.Rows(i).Item("RegistNo").ToString)
                                zDeedNo = zDeedNo + "," + chkDBNull(dtc.Rows(i).Item("DeedNo").ToString)
                            Next
                            dtc.Dispose()
                        End If


                    ElseIf rbLand.Checked = True Then

                        cSql = "Select * from pCollatLand where CollNo='" & Trim(cCollNo) & "' "
                        dtc = modCommon.GetExecuteDataTable1(cSql)
                        If dtc.Rows.Count > 0 Then
                            zDeedNo = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
                            zRawang = chkDBNull(dtc.Rows(0).Item("Rawang").ToString)
                            zLandNo = chkDBNull(dtc.Rows(0).Item("LandNo").ToString)
                            zSurveyPage = chkDBNull(dtc.Rows(0).Item("SurveyPage").ToString)
                            zPageNo = chkDBNull(dtc.Rows(0).Item("PageNo").ToString)
                        End If
                        dtc.Dispose()
                        ' txtCollRefer.Text
                        cSql = "select  count(a.CollNo) as ConNum from pAppJuPending as a left outer join " _
                               & "pCollatLand as b on a.CollNo = b.CollNo " _
                                & " where a.ConID ='" & Trim(lblConNo.Text) & "' and a.JurisSeq ='" & Trim(cCountSeq) & "' and a.CollRefNo ='" & Trim(cCollRef) & "' "
                        dtc = modCommon.GetExecuteDataTable1(cSql)
                        If dtc.Rows.Count > 0 Then
                            cCount = chkDBNull(dtc.Rows(0).Item("ConNum"))

                        End If
                        dtc.Dispose()

                        If cCount > 1 Then
                            cSql = "select  * from pAppJuPending as a left outer join " _
                          & "pCollatLand as b on a.CollNo = b.CollNo " _
                           & " where a.ConID ='" & Trim(lblConNo.Text) & "' and a.JurisSeq ='" & Trim(cCountSeq) & "' and a.CollRefNo ='" & Trim(cCollRef) & "' "
                            dtc = modCommon.GetExecuteDataTable1(cSql)
                            If dtc.Rows.Count > 0 Then
                                zDeedNo = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
                                zRawang = chkDBNull(dtc.Rows(0).Item("Rawang").ToString)
                                zLandNo = chkDBNull(dtc.Rows(0).Item("LandNo").ToString)
                                zSurveyPage = chkDBNull(dtc.Rows(0).Item("SurveyPage").ToString)
                                zPageNo = chkDBNull(dtc.Rows(0).Item("PageNo").ToString)
                            End If
                            For i = 1 To dtc.Rows.Count - 1
                                zDeedNo = zDeedNo + "," + chkDBNull(dtc.Rows(i).Item("DeedNo").ToString)
                                zRawang = zRawang + "," + chkDBNull(dtc.Rows(i).Item("Rawang").ToString)
                                zLandNo = zLandNo + "," + chkDBNull(dtc.Rows(i).Item("LandNo").ToString)
                                zSurveyPage = zSurveyPage + "," + chkDBNull(dtc.Rows(i).Item("SurveyPage").ToString)
                                zPageNo = zPageNo + "," + chkDBNull(dtc.Rows(i).Item("PageNo").ToString)
                            Next
                            dtc.Dispose()
                        End If
                    End If
                End If

                If txtLawID.Text <> "" And txtLawID2.Text = "" Then
                    DealCount = "1"
                ElseIf txtLawID.Text <> "" And txtLawID2.Text <> "" Then
                    DealCount = "2"
                ElseIf txtLawID.Text = "" Then
                    MsgBox("Please Insert the Dealer ID", MsgBoxStyle.Information)
                    txtLawID.Focus()
                    Me.Cursor = Cursors.Default
                    Exit Sub
                End If

                Dim rptCond As String = ""


                Dim cRawang As String = ""
                Dim cLandNo As String = ""
                Dim cDeedNo As String = ""
                Dim cPageNo As String = ""

                Dim cRoomNo As String = ""
                Dim cFloorNo As String = ""


                Dim ConBuildNo As String = ""
                Dim ConRegistNo As String = ""
                Dim ConDeedNo As String = ""

                Dim pRoomCount As String = txtNum.Text
                Dim pLengthRoom As String() = pRoomCount.Split(",")
                Dim pLengthFloor As String() = txtFloor.Text.Split(",")
                Dim pLengthConBuildNo As String() = zBuildNo.Split(",")
                Dim pLengthConRegistNo As String() = zRegistNo.Split(",")
                Dim pLengthConDeedNo As String() = zDeedNo.Split(",")
                Dim scount As Integer
                scount = pLengthRoom.Count
                If scount > 3 Then
                    cRoomNo = chkDBNull(pLengthRoom(0)) & " (ตามใบแนบ)"
                    cFloorNo = chkDBNull(pLengthFloor(0)) & " (ตามใบแนบ)"
                    ConBuildNo = chkDBNull(pLengthConBuildNo(0)) & " (ตามใบแนบ)"
                    ConRegistNo = chkDBNull(pLengthConRegistNo(0)) & " (ตามใบแนบ)"
                    ConDeedNo = chkDBNull(pLengthConDeedNo(0)) & " (ตามใบแนบ)"
                Else
                    cRoomNo = chkDBNull(txtNum.Text)
                    cFloorNo = chkDBNull(txtFloor.Text)
                    ConBuildNo = chkDBNull(zBuildNo)
                    ConRegistNo = chkDBNull(zRegistNo)
                    ConDeedNo = chkDBNull(zDeedNo)
                End If

                Dim pLengthDeedNo As String() = zDeedNo.Split(",")
                Dim pLengthLandNo As String() = zLandNo.Split(",")
                Dim pLengthRawangNo As String() = zRawang.Split(",")
                Dim pLengthPageNo As String() = zPageNo.Split(",")
                Dim lcount As Integer
                lcount = pLengthDeedNo.Count
                If lcount > 3 Then
                    cRawang = chkDBNull(pLengthDeedNo(0)) & " (ตามใบแนบ)"
                    cLandNo = chkDBNull(pLengthLandNo(0)) & " (ตามใบแนบ)"
                    cDeedNo = chkDBNull(pLengthRawangNo(0)) & " (ตามใบแนบ)"
                Else
                    cRawang = chkDBNull(zRawang)
                    cLandNo = chkDBNull(zLandNo)
                    cDeedNo = chkDBNull(zDeedNo)
                End If


                rptCond = "{View_Juristic.AppID}='" & lblAppID.Text & "' and {View_Juristic.CollID}='" & cCountSeq & "' "
                'rptflag 1 = dealer คนที่ 1 ,, flag 2 = dealer 2 คน
                'rptCond = ""
                If DealCount = "1" Then

                    If rbCondo.Checked = True Then
                        frmReport.PrintReport21("rptCondoForm21.rpt", rptCond, 1, cRoomNo, cFloorNo, ConBuildNo, ConRegistNo, ConDeedNo)
                    ElseIf rbLand.Checked = True Then
                        frmReport.PrintReport22("rptLandForm21.rpt", rptCond, 1, cRawang, cLandNo, cDeedNo, zSurveyPage)
                    End If
                    Me.Cursor = Cursors.Default
                    frmReport.Show()

                ElseIf DealCount = "2" Then
                    If rbCondo.Checked = True Then
                        frmReport.PrintReport21("rptCondoForm21.rpt", rptCond, 1, cRoomNo, cFloorNo, ConBuildNo, ConRegistNo, ConDeedNo)
                        frmReport102.PrintReport21("rptCondoForm21.rpt", rptCond, 2, cRoomNo, cFloorNo, ConBuildNo, ConRegistNo, ConDeedNo)
                    ElseIf rbLand.Checked = True Then
                        frmReport.PrintReport22("rptLandForm21.rpt", rptCond, 1, cRawang, cLandNo, cDeedNo, zSurveyPage)
                        frmReport102.PrintReport22("rptLandForm21.rpt", rptCond, 2, cRawang, cLandNo, cDeedNo, zSurveyPage)
                    End If
                    Me.Cursor = Cursors.Default
                    frmReport.Show()
                    frmReport102.Show()
                Else
                    Exit Sub
                End If

            Next
            dt2.Dispose()
        End If

        ''select distinct collid from viewjuris where app
        'for i as int = 0 to dt - 1
        ''select * from viewjuristic where appid and collid from ที่อ่าน ex3 collid(seq)
        ''print and show and next

        '' เอาค้นหาข้อมูลจากดับเบิ้ลคลิ๊กในเทเบิ้ล select coll มาไว้ในนี้แล้ววนแทน
        'If txtLawID.Text <> "" And txtLawID2.Text = "" Then
        '    DealCount = "1"
        'ElseIf txtLawID.Text <> "" And txtLawID2.Text <> "" Then
        '    DealCount = "2"
        'ElseIf txtLawID.Text = "" Then
        '    MsgBox("Please Insert the Dealer ID", MsgBoxStyle.Information)
        '    txtLawID.Focus()
        '    Me.Cursor = Cursors.Default
        '    Exit Sub
        'End If

        'Dim rptCond As String = ""


        'Dim cRawang As String = ""
        'Dim cLandNo As String = ""
        'Dim cDeedNo As String = ""

        'Dim cRoomNo As String = ""
        'Dim cFloorNo As String = ""

        'Dim pRoomCount As String = txtNum.Text
        'Dim pLengthRoom As String() = pRoomCount.Split(",")
        'Dim pLengthFloor As String() = txtFloor.Text.Split(",")
        'Dim scount As Integer
        'scount = pLengthRoom.Count
        'If scount > 3 Then
        '    cRoomNo = chkDBNull(pLengthRoom(0))
        '    cFloorNo = chkDBNull(pLengthFloor(0))
        'Else
        '    cRoomNo = chkDBNull(txtNum.Text)
        '    cFloorNo = chkDBNull(txtFloor.Text)
        'End If

        'Dim pLengthDeedNo As String() = zDeedNo.Split(",")
        'Dim pLengthLandNo As String() = zLandNo.Split(",")
        'Dim pLengthRawangNo As String() = zRawang.Split(",")
        'Dim lcount As Integer
        'lcount = pLengthRoom.Count
        'If lcount > 3 Then
        '    cRawang = chkDBNull(pLengthDeedNo(0))
        '    cLandNo = chkDBNull(pLengthLandNo(0))
        '    cDeedNo = chkDBNull(pLengthRawangNo(0))
        'Else
        '    cRawang = chkDBNull(zRawang)
        '    cLandNo = chkDBNull(zLandNo)
        '    cDeedNo = chkDBNull(zDeedNo)
        'End If


        ''cRoomNo = txtNum.Text
        ''cFloorNo = txtFloor.Text
        'rptCond = "{View_Juristic.AppID}='" & lblAppID.Text & "' and {View_Juristic.CollID}='" & txtCollcus.Text & "' "
        ''rptflag 1 = dealer คนที่ 1 ,, flag 2 = dealer 2 คน
        ''rptCond = ""
        'If DealCount = "1" Then

        '    If rbCondo.Checked = True Then
        '        frmReport.PrintReport21("rptCondoForm21.rpt", rptCond, 1, cRoomNo, cFloorNo)
        '    ElseIf rbLand.Checked = True Then
        '        frmReport.PrintReport22("rptLandForm21.rpt", rptCond, 1, cRawang, cLandNo, cDeedNo)
        '    End If
        '    Me.Cursor = Cursors.Default
        '    frmReport.Show()

        'ElseIf DealCount = "2" Then
        '    If rbCondo.Checked = True Then
        '        frmReport.PrintReport21("rptCondoForm21.rpt", rptCond, 1, cRoomNo, cFloorNo)
        '        frmReport102.PrintReport21("rptCondoForm21.rpt", rptCond, 2, cRoomNo, cFloorNo)
        '    ElseIf rbLand.Checked = True Then
        '        frmReport.PrintReport22("rptLandForm21.rpt", rptCond, 1, cRawang, cLandNo, cDeedNo)
        '        frmReport102.PrintReport22("rptLandForm21.rpt", rptCond, 2, cRawang, cLandNo, cDeedNo)
        '    End If
        '    Me.Cursor = Cursors.Default
        '    frmReport.Show()
        '    frmReport102.Show()
        'Else
        '    Exit Sub
        'End If
        'Me.Cursor = Cursors.Default
        'frmReport.Show()

    End Sub

    Private Sub btnPrintContract_Click(sender As Object, e As EventArgs) Handles btnPrintContract.Click
        Me.Cursor = Cursors.WaitCursor

        Dim rptCond As String = ""

        Dim cRoomNo As String = ""
        Dim cFloorNo As String = ""
        Dim cBuildNo As String = ""
        Dim cArea As String = ""
        Dim vDeedNo As String = ""
        Dim cRegistNo As String = ""

        Dim pRoomCount As String = txtNum.Text
        Dim pLengthRoom As String() = pRoomCount.Split(",")
        Dim pLengthFloor As String() = txtFloor.Text.Split(",")
        Dim pLengthArea As String() = txtAreaa.Text.Split(",")
        Dim pLengthBuildNo As String() = zBuildNo.Split(",")
        Dim vLengthDeedNo As String() = zDeedNo.Split(",")
        Dim pLengthRegistNo As String() = zRegistNo.Split(",")

        Dim cfirstRoom As String = pLengthRoom(0)
        Dim cfirstFloor As String = pLengthFloor(0)
        Dim cfirstArea As String = pLengthArea(0)
        Dim cfirstBuildNo As String = pLengthBuildNo(0)
        Dim cfirstDeedNo As String = vLengthDeedNo(0)
        Dim cfirstRegistNo As String = pLengthRegistNo(0)


        Dim scount As Integer
        scount = pLengthRoom.Count
        If scount > 3 Then
            cRoomNo = cfirstRoom & " (ตามใบแนบ)"
            cFloorNo = cfirstFloor & " (ตามใบแนบ)"
            cArea = cfirstArea & " (ตามใบแนบ)"
            cBuildNo = cfirstBuildNo & " (ตามใบแนบ)"
            vDeedNo = cfirstDeedNo & " (ตามใบแนบ)"
            cRegistNo = cfirstRegistNo & " (ตามใบแนบ)"
        Else
            cRoomNo = txtNum.Text
            cFloorNo = txtFloor.Text
            cArea = txtAreaa.Text
            cBuildNo = zBuildNo
            vDeedNo = zDeedNo
            zRegistNo = zRegistNo
        End If


        Dim cLandNo As String = ""
        Dim cDeedNo As String = ""
        Dim cSurveyPage As String = ""

        Dim pLengthDeedNo As String() = zDeedNo.Split(",")
        Dim pLengthLandNo As String() = zLandNo.Split(",")
        Dim pLengthSurveyPageNo As String() = zSurveyPage.Split(",")
        Dim lcount As Integer
        lcount = pLengthDeedNo.Count
        If lcount > 3 Then
            cDeedNo = chkDBNull(pLengthDeedNo(0)) & " (ตามใบแนบ)"
            cLandNo = chkDBNull(pLengthLandNo(0)) & " (ตามใบแนบ)"
            cSurveyPage = chkDBNull(pLengthSurveyPageNo(0)) & " (ตามใบแนบ)"
        Else
            cDeedNo = chkDBNull(zDeedNo)
            cLandNo = chkDBNull(zLandNo)
            cSurveyPage = chkDBNull(zSurveyPage)
        End If
        '1512
        rptCond = "{View_Juristic.AppID}='" & lblAppID.Text & "' and {View_Juristic.CollID}='" & txtCollcus.Text & "' "
        'cifname = txtcustname.text
        If rbCondo.Checked = True Then
            frmReport102.PrintReportJul("rptCondoForm16.rpt", rptCond, vDeedNo, cRoomNo, cFloorNo, cBuildNo, cRegistNo, cArea)
        ElseIf rbLand.Checked = True Then
            frmReport102.PrintReportL15("rptLandForm15.rpt", rptCond, txtCustName.Text, txtCollDet.Text, cDeedNo, cLandNo, cSurveyPage)
        End If
        Me.Cursor = Cursors.Default
        frmReport102.Show()
    End Sub

    Private Sub btnPrintJuD2_Click(sender As Object, e As EventArgs) Handles btnPrintJuD2.Click
        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""

        Dim cRoomNo As String = ""
        Dim cFloorNo As String = ""
        Dim cBuildNo As String = ""
        Dim cArea As String = ""
        Dim ConDeedNo As String = ""
        Dim ConRegNo As String = ""

        Dim pRoomCount As String = txtNum.Text
        Dim pLengthRoom As String() = pRoomCount.Split(",")
        Dim pLengthFloor As String() = txtFloor.Text.Split(",")
        Dim pLengthArea As String() = txtAreaa.Text.Split(",")
        Dim pLengthBuildNo As String() = zBuildNo.Split(",")
        Dim pLengthConDeedNo As String() = zDeedNo.Split(",")
        Dim pLengthConRegNo As String() = zRegistNo.Split(",")


        Dim cfirstRoom As String = pLengthRoom(0) & " (ตามใบแนบ)"
        Dim cfirstFloor As String = pLengthFloor(0) & " (ตามใบแนบ)"
        Dim cfirstArea As String = pLengthArea(0) & " (ตามใบแนบ)"
        Dim cfirstBuildNo As String = pLengthBuildNo(0) & " (ตามใบแนบ)"
        Dim cfirstConDeedNo As String = pLengthConDeedNo(0) & " (ตามใบแนบ)"
        Dim cfirstConRegNo As String = pLengthConRegNo(0) & " (ตามใบแนบ)"


        Dim scount As Integer
        scount = pLengthRoom.Count
        If scount > 3 Then
            cRoomNo = cfirstRoom
            cFloorNo = cfirstFloor
            cArea = cfirstArea
            cBuildNo = cfirstBuildNo
            ConDeedNo = cfirstConDeedNo
            ConRegNo = cfirstConRegNo
        Else
            cRoomNo = txtNum.Text
            cFloorNo = txtFloor.Text
            cArea = txtAreaa.Text
            cBuildNo = zBuildNo
            ConDeedNo = zDeedNo
            ConRegNo = zRegistNo
        End If


        Dim cRawang As String = ""
        Dim cLandNo As String = ""
        Dim cDeedNo As String = ""
        Dim cPageNo As String = ""
        Dim cBookNo As String = ""
        Dim cSurveyPage As String = ""
        Dim cRai As String = ""
        Dim cNgan As String = ""
        Dim cWa As String = ""

        Dim pLengthDeedNo As String() = zDeedNo.Split(",")
        Dim pLengthLandNo As String() = zLandNo.Split(",")
        Dim pLengthRawangNo As String() = zRawang.Split(",")
        Dim pLengthPageNo As String() = zPageNo.Split(",")
        Dim pLengthBookdNo As String() = zBookNo.Split(",")
        Dim pLengthSurveyPageNo As String() = zSurveyPage.Split(",")
        Dim pLengthRai As String() = zRai.Split(",")
        Dim pLengthNgan As String() = zNgan.Split(",")
        Dim pLengthWa As String() = zWa.Split(",")

        Dim lcount As Integer
        lcount = pLengthDeedNo.Count
        If lcount > 3 Then
            cRawang = chkDBNull(pLengthRawangNo(0)) & " (ตามใบแนบ)"
            cLandNo = chkDBNull(pLengthLandNo(0)) & " (ตามใบแนบ)"
            cDeedNo = chkDBNull(pLengthDeedNo(0)) & " (ตามใบแนบ)"
            cPageNo = chkDBNull(pLengthPageNo(0)) & " (ตามใบแนบ)"
            cBookNo = chkDBNull(pLengthBookdNo(0)) & " (ตามใบแนบ)"
            cSurveyPage = chkDBNull(pLengthSurveyPageNo(0)) & " (ตามใบแนบ)"
            cRai = chkDBNull(pLengthRai(0)) & " (ตามใบแนบ)"
            cNgan = chkDBNull(pLengthNgan(0)) & " (ตามใบแนบ)"
            cWa = chkDBNull(pLengthWa(0)) & " (ตามใบแนบ)"
        Else
            cRawang = chkDBNull(zRawang)
            cLandNo = chkDBNull(zLandNo)
            cDeedNo = chkDBNull(zDeedNo)
            cPageNo = chkDBNull(zPageNo)
            cBookNo = chkDBNull(zBookNo)
            cSurveyPage = chkDBNull(zSurveyPage)
            cRai = chkDBNull(zRai)
            cNgan = chkDBNull(zNgan)
            cWa = chkDBNull(zWa)
        End If


        rptCond = "{View_Juristic.AppID}='" & lblAppID.Text & "' and {View_Juristic.CollID}='" & txtCollcus.Text & "' "
        'rptCond = ""
        If rbCondo.Checked = True Then
            frmReport.PrintReportCondo15("rptCondoForm15.rpt", rptCond, cRoomNo, cFloorNo, cArea, cBuildNo, ConDeedNo, ConRegNo)

        ElseIf rbLand.Checked = True Then
            frmReport.PrintReportJuLand1("rptLandForm1.rpt", rptCond, cSurveyPage, cBookNo, cRai, cNgan, cWa,
                                        cRawang, cLandNo, cDeedNo, cPageNo)

        End If
        Me.Cursor = Cursors.Default
        frmReport.Show()

    End Sub

    Private Sub BtnPrintJu1_Click(sender As Object, e As EventArgs) Handles BtnPrintJu1.Click

        Dim vSeq As Integer
        cSql = "select COUNT(CollNo) as CountSeq from pAppJuPending Where ConID='" & Trim(lblConNo.Text) & "' and JurisSeq='" & txtCollcus.Text & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            vSeq = ChkNumber(dt1.Rows(0).Item("CountSeq").ToString)
        End If

        If vSeq < 4 Or vSeq = 0 Then
            MsgBox("Please Select Collateral No . More Than 3 To Print", MsgBoxStyle.Information)
            TabMain.SelectedIndex = 0
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""
        Dim cFirstCollNo As String = ""


        If rbCondo.Checked = True Then

            'cSql = "select MIN(CollNo) as Minno from View_JurisAttachCondo Where ConID='" & Trim(lblConNo.Text) & "' and JurisSeq='" & txtCollcus.Text & "'"
            'dt1 = modCommon.GetExecuteDataTable1(cSql)
            'If dt1.Rows.Count > 0 Then
            '    cFirstCollNo = chkDBNull(dt1.Rows(0).Item("Minno").ToString)
            'End If

            rptCond = "{View_JurisAttachCondo.ConID}='" & lblConNo.Text & "' and {View_JurisAttachCondo.JurisSeq}=" & txtCollcus.Text & " "
            '& " and {View_JurisAttachCondo.CollNo}<>'" & cFirstCollNo & "' "
            frmReport102.PrintReport2("rptAttachedCondo.rpt", rptCond)
        ElseIf rbLand.Checked = True Then
            rptCond = "{View_JurisAttachLand.ConID}='" & lblConNo.Text & "' and {View_JurisAttachLand.JurisSeq}=" & txtCollcus.Text & " "
            frmReport102.PrintReport2("rptAttachedLand.rpt", rptCond)
        End If

        Me.Cursor = Cursors.Default
        'frmReport.Show()
        frmReport102.Show()
        'frmReport103.Show()
    End Sub

    Private Sub txtJuAmount_TextChanged(sender As Object, e As EventArgs) Handles txtJuAmount.TextChanged
        txtAmtJu.Text = txtJuAmount.Text
        txtJuDAmt.Text = ShowNumber(ChkNumber(txtJuAmount.Text))
    End Sub
    Private Sub ClearFreeCondo()
        txtFRoomNo.Text = ""
        txtFFloor.Text = ""
        txtFCondoNo.Text = ""
        txtFCondoName.Text = ""
        txtFCondoRegNo.Text = ""
        txtFDeedNo.Text = ""
        txtFTumbol.Text = ""
        txtFAumpur.Text = ""
        txtFProvince.Text = ""
    End Sub
    Private Sub ClearFreeLand()
        txtFRawang.Text = ""
        txtFLandNo.Text = ""
        txtFLandWidth.Text = ""
        txtFDeedNo.Text = ""
        txtFTumbol.Text = ""
        txtFAumpur.Text = ""
        txtFProvince.Text = ""
    End Sub

    Private Sub rbFreeLand_CheckedChanged(sender As Object, e As EventArgs) Handles rbFreeLand.CheckedChanged
        If rbFreeLand.Checked = True Then
            PanelFLand.Visible = True
            PanelFDeed.Visible = True
            PanelFCondo.Visible = False
            txtOtherDet.Visible = False

            ClearFreeCondo()
            txtOtherDet.Text = ""

        End If
    End Sub

    Private Sub BtnSaveFree_Click(sender As Object, e As EventArgs) Handles BtnSaveFree.Click
        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub


        Dim cFlag As String = ""

        If rbFreeLand.Checked = True Then
            cFlag = "L"
        ElseIf rbFreeCondo.Checked = True Then
            cFlag = "C"
        ElseIf rbFreeOther.Checked = True Then
            cFlag = "O"
        End If

        Dim cComp As String = ""

        cComp = 1

        Dim timeStart As String = ""

        If MaskJu.Checked = True Then
            timeStart = MaskJu.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim cBookDate As String = ""

        cBookDate = MtbFreeDate.Text
        cBookDate = Replace(cBookDate, "/", "")
        cBookDate = Mid(cBookDate, 5, 4) & "" & Mid(cBookDate, 3, 2) & "" & Mid(cBookDate, 1, 2)

        Try
            BeginTran()

            cSql = "Delete Temp_pAppJuristicFree where AppID='" & Trim(lblAppID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "'  "
            GetExecuteNonQueryTran(cSql)

            '
            cSql = "select * from Temp_pAppJuristicFree "
            cSql = "insert into Temp_pAppJuristicFree (AppID,CollNo,CollFlag,Head1,Head2,OtherDet1,OtherDet2,DeedNo,Tumbol,Aumpur,Province, 
                        Rawang,LandNo,LandWidth,RoomNo,Floor,CondoNo,CondoName,CondoRegNo,FreeDate,Book1,Book2,Book3,BookFor,CompID,CustID,
                        StartDate,LandOffice,BookDate,BookBy,Person1,Person2,HireName) values ('" _
                        & Trim(lblAppID.Text) & "','" & Trim(txtCollNo.Text) & "','" & Trim(cFlag) & "','" & Trim(txtFHead1.Text) & "','" & Trim(txtFHead2.Text) & "','" _
                        & Trim(txtOtherDet.Text) & "','" & Trim(txtOtherDet2.Text) & "','" & Trim(txtFDeedNo.Text) & "','" & Trim(txtFTumbol.Text) & "','" _
                        & Trim(txtFAumpur.Text) & "','" & Trim(txtFProvince.Text) & "','" & Trim(txtFRawang.Text) & "','" & Trim(txtFLandNo.Text) & "','" _
                        & Trim(txtFLandWidth.Text) & "','" & Trim(txtFRoomNo.Text) & "','" & Trim(txtFFloor.Text) & "','" & Trim(txtFCondoNo.Text) & "','" _
                        & Trim(txtFCondoName.Text) & "','" & Trim(txtFCondoRegNo.Text) & "','" & Trim(txtFreeDate.Text) & "','" _
                        & Trim(txtFreeBook1.Text) & "','" & Trim(txtFreeBook2.Text) & "','" & Trim(txtFreeBook3.Text) & "','" & Trim(txtFreeBookFor.Text) & "','" _
                        & Trim(cComp) & "','" & Trim(txtCustID.Text) & "'," & IIf(timeStart = "", "null", "'" & timeStart & "'") & ",'" _
                        & Trim(txtJuLandOff.Text) & "','" & Trim(cBookDate) & "','" & Trim(txtFBy.Text) & "','" & Trim(txtFBtw.Text) & "','" _
                        & Trim(txtFWith.Text) & "','" & Trim(txtJuName.Text) & "')"

            GetExecuteNonQueryTran(cSql)


            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub rbFreeCondo_CheckedChanged(sender As Object, e As EventArgs) Handles rbFreeCondo.CheckedChanged
        If rbFreeCondo.Checked = True Then
            PanelFLand.Visible = False
            PanelFDeed.Visible = True
            PanelFCondo.Visible = True
            txtOtherDet.Visible = False

            ClearFreeLand()
            txtOtherDet.Text = ""
        End If
    End Sub

    Private Sub rbFreeOther_CheckedChanged(sender As Object, e As EventArgs) Handles rbFreeOther.CheckedChanged
        If rbFreeOther.Checked = True Then
            PanelFLand.Visible = False
            PanelFDeed.Visible = False
            PanelFCondo.Visible = False
            txtOtherDet.Visible = True

            ClearFreeLand()
            ClearFreeCondo()
        End If
    End Sub

    Private Sub PrintFree_Click(sender As Object, e As EventArgs) Handles PrintFree.Click
        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""
        '  rptName = "rpt1.rpt"
        ' rptCond = "{Temp_pAppJuristicFree.AppID}='" & lblAppID.Text & "' "
        rptCond = ""
        frmReport.PrintReport2("rptCollAdd.rpt", rptCond)
        frmReport.ShowDialog()
        Me.Cursor = Cursors.Default

    End Sub

    Private Sub MtbFreeDate_Validated(sender As Object, e As EventArgs) Handles MtbFreeDate.Validated
        If chk_Date(MtbFreeDate.Text) = 1 Then
            MtbFreeDate.Text = "  /  /"
            MtbFreeDate.Focus()
            MtbFreeDate.SelectionStart = 0
        End If
    End Sub

    Private Sub BtnInsCollType_Click(sender As Object, e As EventArgs) Handles BtnInsCollType.Click
        Dim dtd As New DataTable

        Dim chkMort As String = ""
        If rbMainMort.Checked = True Then
            chkMort = "M"
        ElseIf rbSubMort.Checked = True Then
            chkMort = "S"
        End If

        If dgvListColl.CurrentRow.Cells(15).Value = "P" Or dgvListColl.CurrentRow.Cells(15).Value = "F" Then
            MsgBox("Please Select a New Non-Complete Collateral No.", MsgBoxStyle.Information)
            BtnInsCollType.Focus()
            Exit Sub
        End If

        With dgvSelectedColl
            For i As Integer = 0 To .Rows.Count() - 1
                If .Rows(i).Cells(2).Value = dgvListColl.CurrentRow.Cells(0).Value Then
                    MsgBox("Cannot Insert The Same Collateral No. Please Insert a Different Collateral No.", MsgBoxStyle.Information)
                    BtnInsCollType.Focus()
                    Exit Sub
                End If
            Next i
        End With

        'With dgvListColl
        '    For i As Integer = 0 To .Rows.Count() - 1
        '        If .Rows(i).Cells(1).Value <> txtCIFid.Text And rbMainMort.Checked = True Then
        '            MsgBox("Cannot Insert The Main Mortgage ,Please Select a Collateral No. With The Same Holder. ", MsgBoxStyle.Information)
        '            BtnInsCollType.Focus()
        '            Exit Sub
        '        End If
        '    Next i
        'End With

        'With dgvSelectedColl
        '    For i As Integer = 0 To .Rows.Count() - 1
        '        If .Rows(i).Cells(0).Value = txtCollSet.Text Then
        '            If .Rows(i).Cells(4).Value <> chkMort Then
        '                MsgBox("Please Insert The Same Mortgage Type ", MsgBoxStyle.Information)
        '                BtnInsCollType.Focus()
        '                Exit Sub
        '            End If
        '        End If
        '    Next i
        'End With

        'With dgvSelectedColl
        '    For i As Integer = 0 To .Rows.Count() - 1
        '        If .Rows(i).Cells(0).Value <> txtCollSet.Text Then
        '            If .Rows(i).Cells(4).Value = chkMort Then
        '                MsgBox("Please Insert The Different Mortgage Type ", MsgBoxStyle.Information)
        '                BtnInsCollType.Focus()
        '                Exit Sub
        '            End If
        '        End If
        '    Next i
        'End With

        'With dgvSelectedColl
        '    For i As Integer = 0 To .Rows.Count() - 1
        '        If .Rows(i).Cells(2).Value = dgvListColl.CurrentRow.Cells(0).Value Then
        '            If .Rows(i).Cells(4).Value <> chkMort Then
        '                If .Rows(i).Cells(0).Value = txtCollSet.Text Then
        '                    MsgBox("Cannot Insert The Same Collateral No. Please Insert a Different Collateral No.", MsgBoxStyle.Information)
        '                    BtnInsCollType.Focus()
        '                    Exit Sub
        '                End If
        '            Else
        '                MsgBox("Please Insert The Same Mortgage Type On The Same Seq No.", MsgBoxStyle.Information)
        '                BtnInsCollType.Focus()
        '                Exit Sub
        '            End If
        '        End If
        '    Next i
        'End With

        If Trim(txtCollSet.Text) = "" Then
            MsgBox("Please Insert Coll Seq", MsgBoxStyle.Information)
            txtCollSet.Focus()
            Exit Sub
        End If

        Dim cStatus As String = ""
        'cStatus = "W"


        Dim cMortType As String = ""
        If rbMainMort.Checked = True Then
            cMortType = "M"
        ElseIf rbSubMort.Checked = True Then
            cMortType = "S"
        End If
        Dim cMortName As String = ""
        If cMortType = "S" Then
            cMortName = "จำนองเพิ่ม"
        ElseIf cMortType = "M" Then
            cMortName = "จำนองหลัก"
        End If

        With dgvSelectedColl

            .Rows.Add(txtCollSet.Text, dgvListColl.CurrentRow.Cells(1).Value, dgvListColl.CurrentRow.Cells(0).Value, dgvListColl.CurrentRow.Cells(2).Value, cMortType, cMortName,
                      dgvListColl.CurrentRow.Cells(3).Value, dgvListColl.CurrentRow.Cells(4).Value, dgvListColl.CurrentRow.Cells(5).Value, dgvListColl.CurrentRow.Cells(6).Value,
                      dgvListColl.CurrentRow.Cells(8).Value, dgvListColl.CurrentRow.Cells(10).Value, cStatus, dgvListColl.CurrentRow.Cells(14).Value,
                        dgvListColl.CurrentRow.Cells(16).Value, dgvListColl.CurrentRow.Cells(17).Value, dgvListColl.CurrentRow.Cells(18).Value,
                        dgvListColl.CurrentRow.Cells(19).Value, dgvListColl.CurrentRow.Cells(20).Value, dgvListColl.CurrentRow.Cells(21).Value)

        End With

    End Sub

    Private Sub txtLandHoldID_TextChanged(sender As Object, e As EventArgs) Handles txtLandHoldID.TextChanged
        Dim dtc As New DataTable
        cSql = "select * from mCollHolder Where HolderID='" & Trim(txtLandHoldName.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count <= 0 Then
            If Mid(txtLandHoldID.Text, 1, 1) = "P" Or Mid(txtLandHoldID.Text, 1, 1) = "F" Then
                cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtLandHoldID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtLandHoldName.Text = chkNull(dtc.Rows(0).Item("Fullname").ToString)
                End If
            ElseIf Mid(txtLandHoldID.Text, 1, 1) = "C" Then
                cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtLandHoldID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtLandHoldName.Text = chkNull(dtc.Rows(0).Item("Cust_Name").ToString)
                End If
            ElseIf Mid(txtLandHoldID.Text, 1, 2) = "LP" Or Mid(txtLandHoldID.Text, 1, 2) = "LF" Then
                cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtLandHoldID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtLandHoldName.Text = chkNull(dtc.Rows(0).Item("Fullname").ToString)
                End If
            ElseIf Mid(txtLandHoldID.Text, 1, 2) = "LC" Then
                cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtLandHoldID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtLandHoldName.Text = chkNull(dtc.Rows(0).Item("Cust_Name").ToString)
                End If
            End If
        Else
            txtLandHoldName.Text = chkNull(dt1.Rows(0).Item("HolderName").ToString)
        End If
    End Sub
    Private Sub txtCondoHoldID_TextChanged(sender As Object, e As EventArgs) Handles txtCondoHoldID.TextChanged
        Dim dtc As New DataTable

        cSql = "select * from mCollHolder Where HolderID='" & Trim(txtCondoHoldID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count <= 0 Then
            If Mid(txtCondoHoldID.Text, 1, 1) = "P" Or Mid(txtCondoHoldID.Text, 1, 1) = "F" Then
                cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtCondoHoldID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtCondoHoldName.Text = chkNull(dtc.Rows(0).Item("Fullname").ToString)
                End If
            ElseIf Mid(txtCondoHoldID.Text, 1, 1) = "C" Then
                cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtCondoHoldID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtCondoHoldName.Text = chkNull(dtc.Rows(0).Item("Cust_Name").ToString)
                End If
            ElseIf Mid(txtCondoHoldID.Text, 1, 2) = "LP" Or Mid(txtCondoHoldID.Text, 1, 2) = "LF" Then
                cSql = "select Cust_Name + '   ' + Cust_LastName as Fullname from mCustomer Where Cust_Code='" & Trim(txtCondoHoldID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtCondoHoldName.Text = chkNull(dtc.Rows(0).Item("Fullname").ToString)
                End If
            ElseIf Mid(txtCondoHoldID.Text, 1, 2) = "LC" Then
                cSql = "select Cust_Name from mCustomer Where Cust_Code='" & Trim(txtCondoHoldID.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then
                    Dim i As Integer = 0
                    txtCondoHoldName.Text = chkNull(dtc.Rows(0).Item("Cust_Name").ToString)
                End If
            End If
        Else
            txtCondoHoldName.Text = chkNull(dt1.Rows(0).Item("HolderName").ToString)
        End If
    End Sub

    Private Sub dgvSelectedColl_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSelectedColl.CellContentClick
        Dim dtd As New DataTable
        If dgvSelectedColl.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 And e.ColumnIndex = 20 Then
            Exit Sub
        End If

        If e.ColumnIndex = 20 Then
            If MsgBox("Confirm to Delete?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

            cSql = "select * from pAppJuPending where ConID='" & lblConNo.Text & "' and JurisSeq='" & dgvSelectedColl.CurrentRow.Cells(0).Value & "' " _
                  & " And Collrefno ='" & dgvSelectedColl.CurrentRow.Cells(3).Value & "' and CollNo='" & dgvSelectedColl.CurrentRow.Cells(2).Value & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = "Delete pAppJuPending where ConID='" & lblConNo.Text & "' and JurisSeq='" & dgvSelectedColl.CurrentRow.Cells(0).Value & "' " _
                  & " And Collrefno ='" & dgvSelectedColl.CurrentRow.Cells(3).Value & "' and CollNo='" & dgvSelectedColl.CurrentRow.Cells(2).Value & "'"
                GetExecuteNonQuery(cSql)
            End If

            cSql = "select * from pCollatMain where CollReferNo='" & dgvSelectedColl.CurrentRow.Cells(3).Value & "' " _
                & " and CollNo='" & dgvSelectedColl.CurrentRow.Cells(2).Value & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cSql = "Update pCollatMain set PledgeStatus='N' where CollReferNo='" & dgvSelectedColl.CurrentRow.Cells(3).Value & "' " _
                  & " and CollNo='" & dgvSelectedColl.CurrentRow.Cells(2).Value & "'"
                GetExecuteNonQuery(cSql)
            End If

            dgvSelectedColl.Rows.RemoveAt(e.RowIndex)
            ShowCollList()
        End If
    End Sub

    Private Sub btnSaveCollTmp_Click(sender As Object, e As EventArgs) Handles btnSaveCollTmp.Click

        If dgvSelectedColl.Rows.Count < 0 Then
            MsgBox("Please Select Collateral No.", MsgBoxStyle.Information)
            dgvSelectedColl.Focus()
            Exit Sub
        End If

        Dim dtc As New DataTable

        If Trim(lblAppID.Text) = "" Then
            MsgBox("Please Create App ID First", MsgBoxStyle.Information)
            lblAppID.Focus()
            Exit Sub
        End If


        If Trim(lblConNo.Text) = "" Then
            MsgBox("Please Create Contract ID First", MsgBoxStyle.Information)
            lblConNo.Focus()
            Exit Sub
        End If

        If MsgBox("Confirm to Save Selected Collateral?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim cUpdate As String = ""
        cUpdate = GetSaveDate()

        Try
            BeginTran()
            'checkverion 0 
            cSql = "Delete pAppJuPending where ConID='" & lblConNo.Text & "'"
            GetExecuteNonQueryTran(cSql)

            Dim cCollNo As String = ""
            Dim cCollRefNo As String = ""
            Dim cSeq As Integer = 0
            Dim cJurisType As String = ""
            Dim cStatus As String = "W"
            Dim cHolderCIF As String = ""
            Dim cJurisControl As String = "W"
            Dim cCollType As String = ""

            For i = 0 To dgvSelectedColl.RowCount - 1
                If IsDBNull(dgvSelectedColl.Rows(i).Cells(1).Value) = True Then
                    cHolderCIF = ""
                Else
                    cHolderCIF = dgvSelectedColl.Rows(i).Cells(1).Value
                End If
                If IsDBNull(dgvSelectedColl.Rows(i).Cells(2).Value) = True Then
                    cCollNo = ""
                Else
                    cCollNo = dgvSelectedColl.Rows(i).Cells(2).Value
                End If
                If IsDBNull(dgvSelectedColl.Rows(i).Cells(3).Value) = True Then
                    cCollRefNo = ""
                Else
                    cCollRefNo = dgvSelectedColl.Rows(i).Cells(3).Value
                End If
                If IsDBNull(dgvSelectedColl.Rows(i).Cells(0).Value) = True Then
                    cSeq = ""
                Else
                    cSeq = dgvSelectedColl.Rows(i).Cells(0).Value
                End If
                If IsDBNull(dgvSelectedColl.Rows(i).Cells(4).Value) = True Then
                    cJurisType = ""
                Else
                    cJurisType = dgvSelectedColl.Rows(i).Cells(4).Value
                End If
                If IsDBNull(dgvSelectedColl.Rows(i).Cells(4).Value) = True Then
                    cJurisType = ""
                Else
                    cJurisType = dgvSelectedColl.Rows(i).Cells(4).Value
                End If

                If IsDBNull(dgvSelectedColl.Rows(i).Cells(13).Value) = True Then
                    cCollType = ""
                ElseIf dgvSelectedColl.Rows(i).Cells(13).Value = "1001" Or dgvSelectedColl.Rows(i).Cells(13).Value = "1002" Then
                    cCollType = "L"
                ElseIf dgvSelectedColl.Rows(i).Cells(13).Value = "1003" Then
                    cCollType = "C"
                End If


                cSql = "insert into pAppJuPending (ConID,JurisSeq,CollRefNo,CollNo,JurisType,AppCIF,HolderCIF,PledgeStatus," _
                      & "UpdateDate,CollType) values ('" & Trim(lblConNo.Text) & "','" & Trim(cSeq) & "','" & Trim(cCollRefNo) & "','" _
                      & Trim(cCollNo) & "','" & Trim(cJurisType) & "','" & Trim(txtCIFid.Text) & "','" & Trim(cHolderCIF) & "','" _
                      & cStatus & "','" & cUpdate & "','" & cCollType & "')"
                GetExecuteNonQueryTran(cSql)

                cSql = "Update pCollatMain set PledgeStatus='W' where CollReferNo='" & Trim(cCollRefNo) & "' " _
             & " and CollNo='" & Trim(cCollNo) & "'"
                GetExecuteNonQueryTran(cSql)
            Next i

            cSql = "update pAppJuControl set Status='" & Trim(cJurisControl) & "' " _
                          & "where AppID='" & Trim(lblAppID.Text) & "' and ConID='" & Trim(lblConNo.Text) & "' "
            GetExecuteNonQueryTran(cSql)

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
            ShowSelectedColl()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub txtCIFid_TextChanged(sender As Object, e As EventArgs) Handles txtCIFid.TextChanged
        Dim dtc As New DataTable

        cSql = "select * from View_Customer Where Cust_Code='" & Trim(txtCIFid.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtCIFName.Text = chkNull(dtc.Rows(0).Item("CustFullName").ToString)
        End If
        dtc.Dispose()

    End Sub
    Private Sub txtCollSet_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCollSet.KeyPress
        e.Handled = KeyNumber(txtCollSet.Text, e)
    End Sub

    Private Sub dgvSelectedColl_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSelectedColl.CellDoubleClick
        Dim dtc As New DataTable
        Dim dtd As New DataTable

        If dgvSelectedColl.Rows.Count = 0 Then
            Exit Sub
        End If
        If e.RowIndex = -1 Then
            Exit Sub
        End If

        Dim c As Integer = 0
        Dim cSendingType As String = ""

        With dgvSelectedColl.CurrentRow
            'txtCollcus.Text = .Cells(0).Value.ToString
            'txtCollcus.Focus()   'msgbox ไม่ต้องจดจำนอง
            'TabMain.SelectedIndex = 0
            'TabContract01.Enabled = True
            txtCollcus.Text = chkDBNull(.Cells(0).Value.ToString)
            txtCustID.Text = ChkDBNull(.Cells(1).Value.ToString)
            txtCollNo.Text = chkDBNull(.Cells(2).Value.ToString)

            cSql = "Select * from pAppJuControl where AppID ='" & lblAppID.Text & "' and CollNo ='" & chkDBNull(.Cells(2).Value.ToString) & "' "
            dtc = GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                cSendingType = chkDBNull(dtc.Rows(0).Item("SendType").ToString)
                If cSendingType = "P" Then
                    cmbJuType.SelectedItem = "จดจำนอง"
                ElseIf cSendingType = "M" Then
                    cmbJuType.SelectedItem = "ปลอดจำนอง"
                ElseIf cSendingType = "R" Then
                    cmbJuType.SelectedItem = "ไถ่ถอน"
                Else
                    cmbJuType.Text = ""
                End If
            End If

            txtCollRefer.Text = ChkDBNull(.Cells(3).Value.ToString)
            txtSMortType.Text = ChkDBNull(.Cells(4).Value.ToString)

            txtSaveStatus.Text = ChkDBNull(.Cells(12).Value.ToString)

            txtSCollType.Text = ChkDBNull(.Cells(13).Value.ToString)

            If .Cells(13).Value.ToString = "1001" Or .Cells(13).Value.ToString = "1002" Then
                rbLand.Checked = True
                TabLGForm.Enabled = True

                BtnSaveJu.Enabled = True
                BtnJuStats.Enabled = True
                Panel9.Enabled = True
                Panel8.Enabled = True
                UnLockJuHead()
            ElseIf .Cells(13).Value.ToString = "1003" Then
                rbCondo.Checked = True

                TabLGForm.Enabled = True

                BtnSaveJu.Enabled = True
                BtnJuStats.Enabled = True
                Panel9.Enabled = True
                Panel8.Enabled = True
                UnLockJuHead()
            End If
            If rbLand.Checked = True Then
                PanelpLand.Visible = True
                PanelpCondo.Visible = False
                lblContract1.Text = "	ข้อ ๑.  ผู้จำนอง ตกลง จำนอง ที่ดินแปลงที่กล่าวข้างบนนี้ทั้งแปลงให้แก่ ผู้รับจำนอง เพื่อ"
                lblContract2.Text = "ที่ดินแปลงนี้ตามข้อตกลงในข้อ ๑. ทุกประการ"
                PanelConLand.Visible = True
                PanelConCondo.Visible = False

            ElseIf rbCondo.Checked = True Then
                PanelpCondo.Visible = True
                PanelpLand.Visible = False
                lblContract1.Text = "	ข้อ ๑.  ผู้จำนอง ตกลง จำนอง ห้องชุดตามที่กล่าวข้างบนแก่ ผู้รับจำนอง เพื่อ"
                lblContract2.Text = "ห้องชุดตามที่กล่าวในข้อ ๑. จากผู้จำนอง"
                PanelConLand.Visible = False
                PanelConCondo.Visible = True

            End If

            If .Cells(4).Value.ToString = "M" Then
                TabFree.Enabled = False
                PanelSign.Enabled = True
            ElseIf .Cells(4).Value.ToString = "S" Then
                TabFree.Enabled = True
                PanelSign.Enabled = False
            End If
            TabContract01.Enabled = True
            TabContract02.Enabled = True
        End With

        ClearCollMain()
        ClearCland()
        ClearCondo()
        ClearOther()
        dgvLand.Rows.Clear()
        ''colltype 1001 = Land  1003 = condo else = other
        If dgvSelectedColl.CurrentRow.Cells(13).Value.ToString = "1001" Or dgvSelectedColl.CurrentRow.Cells(13).Value.ToString = "1002" Then
            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCIFid.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "

            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = chkDBNull(dtc.Rows(0).Item("CollNo").ToString)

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

                txtCollValue.Text = ShowNumber(chkDBNull(dtc.Rows(0).Item("CollValue").ToString))

            End If

            cSql = "select * from pCollatLand where CIFNo='" & Trim(txtCIFid.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo.Text = chkDBNull(dtc.Rows(0).Item("CollNo").ToString)
                txtLdeedNo.Text = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
                txtRawang.Text = chkDBNull(dtc.Rows(0).Item("Rawang").ToString)
                txtLandNo.Text = chkDBNull(dtc.Rows(0).Item("LandNo").ToString)
                txtSurvey.Text = chkDBNull(dtc.Rows(0).Item("SurveyPage").ToString)
                txtBook.Text = chkDBNull(dtc.Rows(0).Item("BookNo").ToString)
                txtPage.Text = chkDBNull(dtc.Rows(0).Item("PageNo").ToString)
                txtMoo.Text = chkDBNull(dtc.Rows(0).Item("Moo").ToString)
                txtRoad.Text = chkDBNull(dtc.Rows(0).Item("Road").ToString)

                txtProv1.Text = chkNull(dtc.Rows(0).Item("Province").ToString)
                If IsDBNull(dtc.Rows(0).Item("ProvinceName")) Then
                    txtProvName1.Text = ""
                Else
                    txtProvName1.Text = (dtc.Rows(0).Item("ProvinceName"))
                End If

                txtAum1.Text = chkNull(dtc.Rows(0).Item("Aumphur").ToString)
                If IsDBNull(dtc.Rows(0).Item("AumphurName")) Then
                    txtAumName1.Text = ""
                Else
                    txtAumName1.Text = (dtc.Rows(0).Item("AumphurName"))
                End If

                txtTum1.Text = chkNull(dtc.Rows(0).Item("Tambol").ToString)
                If IsDBNull(dtc.Rows(0).Item("TambolName")) Then
                    txtTumName1.Text = ""
                Else
                    txtTumName1.Text = (dtc.Rows(0).Item("TambolName"))
                End If

                txtArea.Text = chkDBNull(dtc.Rows(0).Item("Rai").ToString)
                txtNgan.Text = chkDBNull(dtc.Rows(0).Item("Ngan").ToString)
                txtWa.Text = chkDBNull(dtc.Rows(0).Item("Wah").ToString)
                txtTotal.Text = chkDBNull(dtc.Rows(0).Item("TotalWah").ToString)
                txtLandHoldID.Text = chkDBNull(dtc.Rows(0).Item("HolderCIF").ToString)
                txtLandHoldDet.Text = chkDBNull(dtc.Rows(0).Item("HolderDet").ToString)

                ShowdataBuild()

            End If
            TabInput.SelectedIndex = 0
        ElseIf dgvSelectedColl.CurrentRow.Cells(13).Value.ToString = "1003" Or dgvSelectedColl.CurrentRow.Cells(13).Value.ToString = "C" Then
            ''ShowCondo
            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCIFid.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = chkDBNull(dtc.Rows(0).Item("CollNo").ToString)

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

                txtCollValue.Text = chkDBNull(ShowNumber(dtc.Rows(0).Item("CollValue").ToString))

            End If

            cSql = "select * from pCollatCondo Where CIFNo='" & Trim(txtCIFid.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo.Text = chkDBNull(dtc.Rows(0).Item("CollNo").ToString)
                txtCdeedNo.Text = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
                txtCroad.Text = chkDBNull(dtc.Rows(0).Item("Road").ToString)
                txtProv2.Text = chkNull(dtc.Rows(0).Item("Province").ToString)

                If IsDBNull(dtc.Rows(0).Item("ProvinceName")) Then
                    txtProvName2.Text = ""
                Else
                    txtProvName2.Text = (dtc.Rows(0).Item("ProvinceName"))
                End If

                txtAum2.Text = chkNull(dtc.Rows(0).Item("Aumphur").ToString)
                If IsDBNull(dtc.Rows(0).Item("AumphurName")) Then
                    txtAumName2.Text = ""
                Else
                    txtAumName2.Text = (dtc.Rows(0).Item("AumphurName"))
                End If

                txtTum2.Text = chkNull(dtc.Rows(0).Item("Tambol").ToString)
                If IsDBNull(dtc.Rows(0).Item("TambolName")) Then
                    txtTumName2.Text = ""
                Else
                    txtTumName2.Text = (dtc.Rows(0).Item("TambolName"))
                End If

                txtCArea.Text = chkDBNull(dtc.Rows(0).Item("Rai").ToString)
                txtCngan.Text = chkDBNull(dtc.Rows(0).Item("Ngan").ToString)
                txtCwa.Text = chkDBNull(dtc.Rows(0).Item("Wah").ToString)
                txtCtotal.Text = chkDBNull(dtc.Rows(0).Item("TotalWah").ToString)
                txtCname.Text = chkDBNull(dtc.Rows(0).Item("CondoName").ToString)
                txtCbuildNo.Text = chkDBNull(dtc.Rows(0).Item("BuildNo").ToString)
                txtClegalNo.Text = chkDBNull(dtc.Rows(0).Item("EntityNo").ToString)
                txtCregNo.Text = chkDBNull(dtc.Rows(0).Item("RegistNo").ToString)
                txtCroomNo.Text = chkDBNull(dtc.Rows(0).Item("RoomNo").ToString)
                txtCfloor.Text = chkDBNull(dtc.Rows(0).Item("FloorNo").ToString)
                txtCareaMetre.Text = chkDBNull(dtc.Rows(0).Item("Area").ToString)
                txtCasset.Text = chkDBNull(dtc.Rows(0).Item("OtherAsset").ToString)

                txtCondoHoldID.Text = chkDBNull(dtc.Rows(0).Item("HolderCIF").ToString)
                txtCondoHoldDet.Text = chkDBNull(dtc.Rows(0).Item("HolderDet").ToString)
            End If
            TabInput.SelectedIndex = 1
        Else
            cSql = "select * from pCollatMain a inner join mColltype b on a.CollType=b.CollID Where CIFNo='" & Trim(txtCIFid.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "

            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo2.Text = ChkDBNull(dtc.Rows(0).Item("CollNo").ToString)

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

                txtCollValue.Text = ChkDBNull(dtc.Rows(0).Item("CollValue").ToString)

            End If

            cSql = "select * from pCollatOther Where CIFNo='" & Trim(txtCIFid.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
            dtc = modCommon.GetExecuteDataTable1(cSql)
            If dtc.Rows.Count > 0 Then
                txtCollNo.Text = ChkDBNull(dtc.Rows(0).Item("CollNo").ToString)
                txtCoRefNo.Text = ChkDBNull(dtc.Rows(0).Item("CollRefNo").ToString)
                txtCoDetail.Text = ChkDBNull(dtc.Rows(0).Item("CollDetail").ToString)
                txtCoValue.Text = ChkDBNull(dtc.Rows(0).Item("CollValue").ToString)
            End If
            TabInput.SelectedIndex = 2
        End If

        If txtCIFid.Text <> "" Then

            cSql = "select * from mCollHolder Where HolderID='" & Trim(txtCustID.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count <= 0 Then
                cSql = "Select * from mCustomer a left join mCustInfo b on a.Cust_Code = b.Cust_Code where a.Cust_Code ='" & Trim(txtCIFid.Text) & "' "
                dtc = modCommon.GetExecuteDataTable1(cSql)
                If dtc.Rows.Count > 0 Then

                    'txtJuName.Text = txtCustName.Text
                    txtJuIdCard.Text = chkDBNull(dtc.Rows(0).Item("Cust_RegistID").ToString)


                    txtJuNation.Text = chkDBNull(dtc.Rows(0).Item("Cust_Nation").ToString)
                    txtJuRace.Text = chkDBNull(dtc.Rows(0).Item("Cust_Race").ToString)

                    If Not IsDBNull(dtc.Rows(0).Item("Cust_BirthDate")) Then
                        'txtJuAge.Text = DateDiff(DateInterval.Year, (dtc.Rows(0).Item("Cust_BirthDate")), Now)
                    Else
                        txtJuAge.Text = ""
                    End If



                    If IsDBNull(dtc.Rows(0).Item("Cust_Marital")) Then
                        rbSingle.Checked = False
                        rbWidow.Checked = False
                        rbMarried.Checked = False
                    ElseIf dtc.Rows(0).Item("Cust_Marital") = "S" Then
                        rbSingle.Checked = True
                    ElseIf dtc.Rows(0).Item("Cust_Marital") = "D" Then
                        rbWidow.Checked = True
                    ElseIf dtc.Rows(0).Item("Cust_Marital") = "M" Then
                        rbMarried.Checked = True
                    End If

                    txtJuSpName.Text = chkDBNull(dtc.Rows(0).Item("Cust_Spouse_Name").ToString)

                    '1150

                    txtJuAddress.Text = chkDBNull(dtc.Rows(0).Item("Cust_Add1_Name").ToString)

                    txtJuAddrNo.Text = chkDBNull(dtc.Rows(0).Item("Cust_Add1_RoomNo").ToString)
                    txtJuMoo.Text = chkDBNull(dtc.Rows(0).Item("Cust_Add1_Moo").ToString)
                    txtJuSoi.Text = chkDBNull(dtc.Rows(0).Item("Cust_Add1_Soi").ToString)
                    txtJuRoad.Text = chkDBNull(dtc.Rows(0).Item("Cust_Add1_Road").ToString)

                    If IsDBNull(dtc.Rows(0).Item("Cust_Add1_Province")) Then
                        CmbProv1.SelectedIndex = -1
                    Else
                        CmbProv1.SelectedValue = (dtc.Rows(0).Item("Cust_Add1_Province"))
                    End If
                    If IsDBNull(dtc.Rows(0).Item("Cust_Add1_Aumper")) Then
                        CmbAump1.SelectedIndex = -1
                    Else
                        CmbAump1.SelectedValue = (dtc.Rows(0).Item("Cust_Add1_Aumper"))
                    End If
                    GetTambon3()
                    If IsDBNull(dtc.Rows(0).Item("Cust_Add1_Tambon")) Then
                        CmbTumb1.SelectedIndex = -1
                    Else
                        CmbTumb1.SelectedValue = (dtc.Rows(0).Item("Cust_Add1_Tambon"))
                    End If

                    txtJuTel.Text = chkDBNull(dtc.Rows(0).Item("Cust_Add1_Telno").ToString)
                    txtJuPostCode.Text = chkDBNull(dtc.Rows(0).Item("Cust_Add1_PostCode").ToString)
                End If
            End If
        Else
            txtJuIdCard.Text = chkDBNull(dt1.Rows(0).Item("HolderName").ToString)


            txtJuNation.Text = chkDBNull(dt1.Rows(0).Item("Nation").ToString)
            txtJuRace.Text = chkDBNull(dt1.Rows(0).Item("Race").ToString)

            If Not IsDBNull(dt1.Rows(0).Item("Age")) Then
                txtJuAge.Text = ""
            End If

            If IsDBNull(dt1.Rows(0).Item("MariedStatus")) Then
                rbSingle.Checked = False
                rbWidow.Checked = False
                rbMarried.Checked = False
            ElseIf dt1.Rows(0).Item("MariedStatus") = "S" Then
                rbSingle.Checked = True
            ElseIf dt1.Rows(0).Item("MariedStatus") = "D" Then
                rbWidow.Checked = True
            ElseIf dt1.Rows(0).Item("MariedStatus") = "M" Then
                rbMarried.Checked = True
            End If

            txtJuSpName.Text = chkDBNull(dt1.Rows(0).Item("CoupleName").ToString)

            '1150

            txtJuAddress.Text = chkDBNull(dt1.Rows(0).Item("HolderAddr").ToString)

            txtJuAddrNo.Text = chkDBNull(dt1.Rows(0).Item("AddrNo").ToString)
            txtJuMoo.Text = chkDBNull(dt1.Rows(0).Item("Moo").ToString)
            txtJuSoi.Text = chkDBNull(dt1.Rows(0).Item("Soi").ToString)
            txtJuRoad.Text = chkDBNull(dt1.Rows(0).Item("Road").ToString)

            If IsDBNull(dt1.Rows(0).Item("AddrProvince")) Then
                CmbProv1.SelectedIndex = -1
            Else
                CmbProv1.SelectedValue = (dt1.Rows(0).Item("AddrProvince"))
            End If
            If IsDBNull(dt1.Rows(0).Item("AddrAumper")) Then
                CmbAump1.SelectedIndex = -1
            Else
                CmbAump1.SelectedValue = (dt1.Rows(0).Item("AddrAumper"))
            End If
            GetTambon3()
            If IsDBNull(dt1.Rows(0).Item("AddrTambon")) Then
                CmbTumb1.SelectedIndex = -1
            Else
                CmbTumb1.SelectedValue = (dt1.Rows(0).Item("AddrTambon"))
            End If

            txtJuTel.Text = chkDBNull(dt1.Rows(0).Item("TelephoneNo").ToString)
            txtJuPostCode.Text = chkDBNull(dt1.Rows(0).Item("AddrPostCode").ToString)
        End If
        'เช็คว่าหลักประกันหลักหรือไม่
        'cSql = "Select * from pAppCollateral where AppID='" & Trim(lblAppID.Text) & "' and CollNo='" & Trim(txtCollNo.Text) & "' "
        'dtc = modCommon.GetExecuteDataTable1(cSql)
        'If dtc.Rows.Count > 0 Then

        '    If IsDBNull(dtc.Rows(0).Item("CollLevel")) Then
        '        TabFree.Enabled = False
        '    ElseIf dtc.Rows(0).Item("CollLevel") = "1" Then
        '        TabFree.Enabled = False
        '    ElseIf dtc.Rows(0).Item("CollLevel") = "2" Then
        '        TabFree.Enabled = True
        '    End If
        'End If

        cSql = "select * from Temp_pAppJuristicFree where CollNo='" & Trim(txtCollcus.Text) & "' and AppID='" & Trim(lblAppID.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            If IsDBNull(dtc.Rows(0).Item("CollFlag")) Then
                rbFreeLand.Checked = True
                rbFreeCondo.Checked = False
                rbFreeOther.Checked = False
            ElseIf dtc.Rows(0).Item("CollFlag") = "L" Then
                rbLand.Checked = True
            ElseIf dtc.Rows(0).Item("CollFlag") = "C" Then
                rbFreeCondo.Checked = True
            ElseIf dtc.Rows(0).Item("CollFlag") = "O" Then
                rbFreeOther.Checked = True
            End If


            txtFHead1.Text = ChkDBNull(dtc.Rows(0).Item("Head1").ToString)
            txtFHead2.Text = ChkDBNull(dtc.Rows(0).Item("Head2").ToString)
            txtOtherDet.Text = ChkDBNull(dtc.Rows(0).Item("OtherDet1").ToString)
            txtOtherDet2.Text = ChkDBNull(dtc.Rows(0).Item("OtherDet2").ToString)

            txtFDeedNo.Text = ChkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
            txtFTumbol.Text = ChkDBNull(dtc.Rows(0).Item("Tumbol").ToString)
            txtFAumpur.Text = ChkDBNull(dtc.Rows(0).Item("Aumpur").ToString)
            txtFProvince.Text = ChkDBNull(dtc.Rows(0).Item("Province").ToString)
            txtFRawang.Text = ChkDBNull(dtc.Rows(0).Item("Rawang").ToString)
            txtFLandNo.Text = ChkDBNull(dtc.Rows(0).Item("LandNo").ToString)
            txtFLandWidth.Text = ChkDBNull(dtc.Rows(0).Item("LandWidth").ToString)

            txtFRoomNo.Text = ChkDBNull(dtc.Rows(0).Item("RoomNo").ToString)
            txtFFloor.Text = ChkDBNull(dtc.Rows(0).Item("Floor").ToString)
            txtFCondoNo.Text = ChkDBNull(dtc.Rows(0).Item("CondoNo").ToString)
            txtFCondoName.Text = ChkDBNull(dtc.Rows(0).Item("CondoName").ToString)
            txtFCondoRegNo.Text = ChkDBNull(dtc.Rows(0).Item("CondoRegNo").ToString)

            txtFreeDate.Text = ChkDBNull(dtc.Rows(0).Item("FreeDate").ToString)
            'If Not IsDBNull(dtc.Rows(0).Item("FreeDate")) Then
            '    MaskFree.Checked = True
            '    MaskFree.Value = dtc.Rows(0).Item("FreeDate")
            'Else
            '    ClsDTP(MaskFree)
            'End If

            txtFreeBook1.Text = ChkDBNull(dtc.Rows(0).Item("Book1").ToString)
            txtFreeBook2.Text = ChkDBNull(dtc.Rows(0).Item("Book2").ToString)
            txtFreeBook3.Text = ChkDBNull(dtc.Rows(0).Item("Book3").ToString)
            txtFreeBookFor.Text = ChkDBNull(dtc.Rows(0).Item("BookFor").ToString)
            Dim newBookdate As String = ""
            newBookdate = ChkDBNull(dtc.Rows(0).Item("BookDate").ToString)
            newBookdate = Mid(newBookdate, 7, 2) & "" & Mid(newBookdate, 5, 2) & "" & Mid(newBookdate, 1, 4)

            MtbFreeDate.Text = newBookdate
            txtFBy.Text = ChkDBNull(dtc.Rows(0).Item("BookBy").ToString)
            txtFBtw.Text = ChkDBNull(dtc.Rows(0).Item("Person1").ToString)
            txtFWith.Text = ChkDBNull(dtc.Rows(0).Item("Person2").ToString)

        Else

            ClearFreeCondo()
            ClearFreeLand()
            txtFHead1.Text = ""
            txtFHead2.Text = ""
            txtOtherDet.Text = ""
            txtOtherDet2.Text = ""
            txtFreeDate.Text = ""
            txtFreeBook1.Text = ""
            txtFreeBook2.Text = ""
            txtFreeBook3.Text = ""
            txtFreeBookFor.Text = ""

            MtbFreeDate.Text = ""
            txtFBy.Text = ""
            txtFBtw.Text = ""
            txtFWith.Text = ""
        End If
        SelectSaveColl()



    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnFindJuSet.Click
        Dim frmFind As New frmFindData
        frmFind.GroupID = "ค้นหาชุดเอกสาร"
        frmFind.ProvID = lblConNo.Text
        Dim result As DialogResult = frmFind.ShowDialog()
        If result = DialogResult.OK Then
            txtCollcus.Text = frmFind.FindId
            txtCollcus.Focus()
            SelectSaveColl()
        End If
    End Sub

    Private Sub txtDelDealer2_Click(sender As Object, e As EventArgs) Handles txtDelDealer2.Click
        txtLawID2.Text = ""
        TxtLawName2.Text = ""
    End Sub

    Private Sub btnTestWord_Click(sender As Object, e As EventArgs) Handles btnTestWord.Click

        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")


        Using document As WordDocument = New WordDocument(cPathDoc & "\Loan\Form\หนังสือมอบอำนาจทดสอบ.docx")

            Dim fieldNames As String() = {"Rawang", "Tumbol", "LandNo", "Aumphur", "DeedNo", "Province", "Header"}

            Dim fieldValues As String() = {txtCutRawang.Text, txtCutTamBol.Text, txtCutLandNo.Text, txtCutAumphur.Text, txtCutDeedNo.Text, txtCutProvince.Text, txtJuDHead.Text}

            document.MailMerge.Execute(fieldNames, fieldValues)

            document.Save(cPathDoc & "\Loan\Form\หนังสือมอบอำนาจทดสอบ1.docx")
            Process.Start(cPathDoc & "\Loan\Form\หนังสือมอบอำนาจทดสอบ1.docx")

        End Using
    End Sub

    Private Sub btnPrintRecord1_Click(sender As Object, e As EventArgs) Handles btnPrintRecord1.Click
        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""

        '  rptCond = "{View_Juristic.AppID}='" & lblAppID.Text & "' and {View_Juristic.CollID}='" & txtCollcus.Text & "' "

        'If rbCondo.Checked = True Then
        '    frmReport.PrintReport2("rptCondoForm16b.rpt", rptCond)
        'ElseIf rbLand.Checked = True Then
        '    frmReport.PrintReport2("rptLandForm16B.rpt", rptCond)
        'End If
        Dim Frm As New frmReport
        Frm.PrintReport2("rptLandForm16B.rpt", rptCond)
        Frm.Show()
        Frm = New frmReport
        Frm.PrintReport2("rptLandForm16F.rpt", rptCond)
        Frm.Show()
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub btnSaveJuDAdden_Click(sender As Object, e As EventArgs) Handles btnSaveJuDAdden.Click
        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim timeJuAdden1 As String = ""
        Dim timeJuAdden2 As String = ""

        If MaskJudAdd.Checked = True Then
            timeJuAdden1 = MaskJudAdd.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskJudAdd2.Checked = True Then
            timeJuAdden2 = MaskJudAdd2.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Try
            BeginTran()
            cSql = "select * from pAppJuristicDet where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then

                cSql = "insert into pAppJuristicDet (AddenDate,AddenDate2,AddenInsure,AddenFor,AddenPerYear,AddenCopy1,AddenCopy2," _
                        & "AddenWitness1,AddenWitness2) values (" _
                        & IIf(timeJuAdden1 = "", "null", "'" & timeJuAdden1 & "'") & "," & IIf(timeJuAdden2 = "", "null", "'" & timeJuAdden2 & "'") & ",'" _
                        & Trim(txtJudAddinsure.Text) & "','" & Trim(txtJudAddFor.Text) & "','" & Trim(txtJudAddYear.Text) & "','" _
                        & Trim(txtJudAddCopy1.Text) & "','" & Trim(txtJudAddCopy2.Text) & "','" & Trim(txtJudAddWit1.Text) & "','" _
                        & Trim(txtJudAddWit2.Text) & ")"
                GetExecuteNonQueryTran(cSql)

            Else
                cSql = "update pAppJuristicDet set AddenDate=" & IIf(timeJuAdden1 = "", "null", "'" & timeJuAdden1 & "'") & ",AddenInsure='" & Trim(txtJudAddinsure.Text) & "'," _
                    & "AddenFor='" & Trim(txtJudAddFor.Text) & "',AddenPerYear='" & Trim(txtJudAddYear.Text) & "',AddenCopy1='" & Trim(txtJudAddCopy1.Text) & "'," _
                  & "AddenCopy2='" & Trim(txtJudAddCopy2.Text) & "',AddenWitness1='" & Trim(txtJudAddWit1.Text) & "',AddenWitness2='" & Trim(txtJudAddWit2.Text) & "'," _
                  & "AddenDate2=" & IIf(timeJuAdden2 = "", "null", "'" & timeJuAdden2 & "'") & "" _
                  & " where AppID='" & Trim(lblAppID.Text) & "' and CollID='" & Trim(txtCollcus.Text) & "' "

                GetExecuteNonQueryTran(cSql)
            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnPrintAddendum_Click(sender As Object, e As EventArgs) Handles btnPrintAddendum.Click
        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""
        Dim coType As String = ""
        If rbLand.Checked = True Then
            coType = "L"
        ElseIf rbCondo.Checked = True Then
            coType = "C"
        End If
        'rptCond = "{View_Juristic.AppID}='" & lblAppID.Text & "' and {View_Juristic.CollID}='" & txtCollcus.Text & "' "
        'rptflag 1 = dealer คนที่ 1 ,, flag 2 = dealer 2 คน
        rptCond = ""
        frmReport.PrintReportAddendum("rptAddLandContract.rpt", rptCond, coType)
        Me.Cursor = Cursors.Default
        frmReport.Show()
    End Sub

    Private Sub btnSelectAllColl_Click(sender As Object, e As EventArgs) Handles btnSelectAllColl.Click
        Dim dtd As New DataTable

        Dim chkMort As String = ""
        If rbMainMort.Checked = True Then
            chkMort = "M"
        ElseIf rbSubMort.Checked = True Then
            chkMort = "S"
        End If

        If dgvListColl.CurrentRow.Cells(15).Value = "P" Or dgvListColl.CurrentRow.Cells(15).Value = "F" Then
            MsgBox("Please Select a New Non-Complete Collateral No.", MsgBoxStyle.Information)
            BtnInsCollType.Focus()
            Exit Sub
        End If

        With dgvSelectedColl
            For i As Integer = 0 To .Rows.Count() - 1
                If .Rows(i).Cells(2).Value = dgvListColl.CurrentRow.Cells(0).Value Then
                    MsgBox("Cannot Insert The Same Collateral No. Please Insert a Different Collateral No.", MsgBoxStyle.Information)
                    BtnInsCollType.Focus()
                    Exit Sub
                End If
            Next i
        End With


        If Trim(txtCollSet.Text) = "" Then
            MsgBox("Please Insert Coll Seq", MsgBoxStyle.Information)
            txtCollSet.Focus()
            Exit Sub
        End If

        Dim cStatus As String = ""
        'cStatus = "W"


        Dim cMortType As String = ""
        If rbMainMort.Checked = True Then
            cMortType = "M"
        ElseIf rbSubMort.Checked = True Then
            cMortType = "S"
        End If
        Dim cMortName As String = ""
        If cMortType = "S" Then
            cMortName = "จำนองเพิ่ม"
        ElseIf cMortType = "M" Then
            cMortName = "จำนองหลัก"
        End If
        Dim x As Integer = 0

        For x = 0 To dgvListColl.Rows.Count - 1
            With dgvSelectedColl

                .Rows.Add(txtCollSet.Text, dgvListColl.Rows(x).Cells(1).Value, dgvListColl.Rows(x).Cells(0).Value, dgvListColl.Rows(x).Cells(2).Value, cMortType, cMortName,
                          dgvListColl.Rows(x).Cells(3).Value, dgvListColl.Rows(x).Cells(4).Value, dgvListColl.Rows(x).Cells(5).Value, dgvListColl.Rows(x).Cells(6).Value,
                          dgvListColl.Rows(x).Cells(8).Value, dgvListColl.Rows(x).Cells(10).Value, cStatus, dgvListColl.Rows(x).Cells(14).Value,
                            dgvListColl.Rows(x).Cells(16).Value, dgvListColl.Rows(x).Cells(17).Value, dgvListColl.Rows(x).Cells(18).Value,
                            dgvListColl.Rows(x).Cells(19).Value, dgvListColl.Rows(x).Cells(20).Value, dgvListColl.Rows(x).Cells(21).Value)

            End With
        Next

    End Sub

    Private Sub DgvCoBorrow_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub
End Class
