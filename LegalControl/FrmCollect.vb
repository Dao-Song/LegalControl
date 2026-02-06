Public Class FrmCollect

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        If MessageBox.Show("คุณต้องการปิดใช่หรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
            Close()
        End If
    End Sub
    Private Sub FrmCollect_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ViewInsure()

        RefreshListView()
        RefreshList()

    End Sub
    Private Sub ClearCollect()
        DteFollowDate.Text = ""
        CboBeFollow.Text = ""
        TxtbefollowOther.Text = ""
        TxtTel.Text = ""
        CboFLeaseHomeFind.Text = ""
        TxtFLeaseHomeOtherdet.Text = ""
        CboFLeaseOffFind.Text = ""
        TxtFLeaseOffOtherDet.Text = ""
        TxtSpecificAddress.Text = ""
        TxtCareer.Text = ""
        CboGoodFairy.Text = ""
        TxtResult.Text = ""
        CboLeaseAddrSamePlace.Text = ""
        TxtLeaseAddrOtherDet.Text = ""
        CboLeaseOffSamePlace.Text = ""
        TxtLeaseOffOtherDet.Text = ""
        TxtCond.Text = ""
        Txtopinion.Text = ""
        TxtNotice.Text = ""
        CboTRSelect.Text = ""
        TxtTRSelectOtherDet.Text = ""
        CboSISelect.Text = ""
        TxtSISelectOtherDet.Text = ""
        CboInsureSelect.Text = ""
        TxtInsureSelectOtherDet.Text = ""
        DtePaid.Text = ""
        DteReceiveCard.Text = ""
        RdoFollow.Checked = False
        RdoTel.Checked = False

    End Sub
    Private Function chkDBNull(ByRef nullString As Object) As String
        If IsDBNull(nullString) Then
            Return ""
        Else
            Return nullString.ToString()
        End If

    End Function
    Private Sub RefreshListView()

        cSql = " SELECT pContract.ConID,pAddress.AppID,pAddress.AddrID,paddress.addrtype,pAddress.CustName,pAddress.CustLastName,pAddress.AddrProvince"
        cSql &= " ,mProvince.ProvName,pApplication.YearModel,pApplication.SerialNo,pApplication.LicenceNo,mCarBrand.BrandName"
        cSql &= " ,case pContract.ConStatus when 'C' then 'เก็บเงิน' when 'F' then 'เร่งรัด' when 'L' then 'กฏหมาย' end as Type"
        cSql &= " FROM mCarBrand INNER JOIN pApplication ON mCarBrand.BrandID = pApplication.CarBrandID"
        cSql &= " RIGHT OUTER JOIN pAddress ON pApplication.AppID = pAddress.AppID"
        cSql &= " LEFT OUTER JOIN pContract ON pAddress.AppID = pContract.AppID"
        cSql &= " LEFT OUTER JOIN mProvince ON pAddress.AddrProvince = mProvince.ProvID"
        cSql &= " where pAddress.AppID ='" & Trim(TxtAppid.Text) & "' and pAddress.AddrID='0' and AddrType ='4'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            
            TxtLease.Text = dt1.Rows(0).Item("CustName") & dt1.Rows(0).Item("CustLastName")
            TxtCarBrand.Text = chkDBNull(dt1.Rows(0).Item("BrandName"))
            TxtCarYear.Text = chkDBNull(dt1.Rows(0).Item("YearModel"))
            TxtCarModel.Text = chkDBNull(dt1.Rows(0).Item("SerialNo"))
            TxtCarRegister.Text = chkDBNull(dt1.Rows(0).Item("LicenceNo"))
            'TxtCurrentStatus.Text = dt1.Rows(0).Item("AppStatus")
            TxtrenterProvince.Text = chkDBNull(dt1.Rows(0).Item("ProvName"))
            TxtCurrentStatus.Text = chkDBNull(dt1.Rows(0).Item("Type"))
        End If
        dt1.Dispose()
        'IIF(IsDBNull(e.Row.DataItem("Picture")),String.Empty,e.Row.DataItem("Picture"))
    End Sub
    Private Sub RefreshList()

        cSql = " SELECT ConID,TranDate,ContactPerson,ContactOther,TelFlag,TelDesc,HomeType,HomeDesc,WorkType,WorkDesc,PlaceDesc"
        cSql &= " ,JobDesc,Rating,LastPayDate,CardRecDate,FollowResult,SumHome,SumHomeDesc,SumWork,SumWorkDesc,Condition"
        cSql &= " ,Comment,Observation,RegisterResult,RegisterDesc,SocialSecResult,SocialSecDesc,InsureResult,InsureDesc"
        cSql &= " FROM pLigitation"
        cSql &= " where ConID ='" & Trim(TxtConid.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then

            DteFollowDate.Text = ShowDate(dt1.Rows(0).Item("TranDate"))
            CboBeFollow.SelectedItem = dt1.Rows(0).Item("ContactPerson")
            TxtbefollowOther.Text = dt1.Rows(0).Item("ContactOther")
            TxtTel.Text = dt1.Rows(0).Item("TelDesc")
            CboFLeaseHomeFind.SelectedItem = dt1.Rows(0).Item("HomeType")
            TxtFLeaseHomeOtherdet.Text = dt1.Rows(0).Item("HomeDesc")
            CboFLeaseOffFind.SelectedItem = dt1.Rows(0).Item("WorkType")
            TxtFLeaseOffOtherDet.Text = dt1.Rows(0).Item("WorkDesc")
            TxtSpecificAddress.Text = dt1.Rows(0).Item("PlaceDesc")
            TxtCareer.Text = dt1.Rows(0).Item("JobDesc")
            CboGoodFairy.SelectedItem = dt1.Rows(0).Item("Rating")
            TxtResult.Text = dt1.Rows(0).Item("FollowResult")
            CboLeaseAddrSamePlace.SelectedItem = dt1.Rows(0).Item("SumHome")
            TxtLeaseAddrOtherDet.Text = dt1.Rows(0).Item("SumHomeDesc")
            CboLeaseOffSamePlace.SelectedItem = dt1.Rows(0).Item("SumWork")
            TxtLeaseOffOtherDet.Text = dt1.Rows(0).Item("SumWorkDesc")
            TxtCond.Text = dt1.Rows(0).Item("Condition")
            Txtopinion.Text = dt1.Rows(0).Item("Comment")
            TxtNotice.Text = dt1.Rows(0).Item("Observation")
            CboTRSelect.SelectedItem = dt1.Rows(0).Item("RegisterResult")
            TxtTRSelectOtherDet.Text = dt1.Rows(0).Item("RegisterDesc")
            CboSISelect.SelectedItem = dt1.Rows(0).Item("SocialSecResult")
            TxtSISelectOtherDet.Text = dt1.Rows(0).Item("SocialSecDesc")
            CboInsureSelect.SelectedItem = dt1.Rows(0).Item("InsureResult")
            TxtInsureSelectOtherDet.Text = dt1.Rows(0).Item("InsureDesc")
            DtePaid.Text = ShowDate(dt1.Rows(0).Item("LastPayDate"))
            DteReceiveCard.Text = ShowDate(dt1.Rows(0).Item("CardRecDate"))
            If dt1.Rows(0).Item("TelFlag").ToString = "T" Then
                RdoTel.Checked = True
            ElseIf dt1.Rows(0).Item("TelFlag").ToString = "F" Then
                RdoFollow.Checked = True
            End If
        End If
        dt1.Dispose()

    End Sub
    Private Sub ViewInsure()
        cSql = " SELECT CustName,CustLastName"
        cSql &= " FROM pAddress"
        cSql &= " where AddrID ='1' and AddrSubID='0' and AddrType ='4' and AppID ='" & Trim(TxtConid.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        DgvViewInsure.DataSource = dt1
        modify()
    End Sub
    Sub modify()
        DgvViewInsure.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        DgvViewInsure.Columns(0).HeaderText = "ชื่อ"
        DgvViewInsure.Columns(0).Width = 150
        DgvViewInsure.Columns(1).HeaderText = "นามสกุล"
        DgvViewInsure.Columns(1).Width = 150
    End Sub
    Private Sub updatepContract()
        cSql = " SELECT *FROM pContract"
        cSql &= " WHERE ConID='" & Trim(TxtConid.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            If CboNextStatus.SelectedItem = "ยึดรถ" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("K") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)

            ElseIf CboNextStatus.SelectedItem = "ติดตามส่วนขาดจำหน่ายรถยึด" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("L") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            ElseIf CboNextStatus.SelectedItem = "รอดำเนินคดี" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("V") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            ElseIf CboNextStatus.SelectedItem = "ส่งทนาย" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("M") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            ElseIf CboNextStatus.SelectedItem = "รับฟ้อง" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("N") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            ElseIf CboNextStatus.SelectedItem = "รับผลคดี" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("O") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            ElseIf CboNextStatus.SelectedItem = "พิพากษา" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("P") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            ElseIf CboNextStatus.SelectedItem = "สืบทรัพย์" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("Q") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            ElseIf CboNextStatus.SelectedItem = "ตั้งเรื่องยึดอายัด" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("R") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            ElseIf CboNextStatus.SelectedItem = "ยึดทรัพย์/อายัด" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("ST") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            ElseIf CboNextStatus.SelectedItem = "สืบไม่มีทรัพย์" Then
                cSql = " UPDATE pContract SET ConStatus ='" & Trim("W") & "'"
                cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            End If
            
        End If
    End Sub
    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If chk_Date(DteFollowDate.Text) = 1 Then
            MsgBox("กรุณาตรวจสอบ วันที่ติดตาม อีกครั้ง", MsgBoxStyle.Information)
            Exit Sub
        End If
        If chk_Date(DtePaid.Text) = 1 Then
            MsgBox("กรุณาตรวจสอบ วันที่ชำระล่าสุด อีกครั้ง", MsgBoxStyle.Information)
            Exit Sub
        End If
        If chk_Date(DteReceiveCard.Text) = 1 Then
            MsgBox("กรุณาตรวจสอบ วันที่รับการ์ด อีกครั้ง", MsgBoxStyle.Information)
            Exit Sub
        End If
        updatepContract()

        Dim Tel As String = ""
        If RdoTel.Checked = True Then
            Tel = "T"
        ElseIf RdoFollow.Checked = True Then
            Tel = "F"
        End If
        cSql = " SELECT *FROM pLigitation"
        cSql &= " WHERE ConID='" & Trim(TxtConid.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "INSERT INTO pLigitation(ConID,TranDate,ContactPerson,ContactOther,TelFlag,TelDesc,HomeType,HomeDesc,WorkType,WorkDesc,PlaceDesc"
            cSql &= " ,JobDesc,Rating,LastPayDate,CardRecDate,FollowResult,SumHome,SumHomeDesc,SumWork,SumWorkDesc,Condition"
            cSql &= " ,Comment,Observation,RegisterResult,RegisterDesc,SocialSecResult,SocialSecDesc,InsureResult,InsureDesc)"

           
            cSql &= " values('" & Trim(TxtConid.Text) & "',"
            cSql &= " '" & Trim(SaveDateDB(DteFollowDate.Text)) & "',"
            cSql &= " '" & (CboBeFollow.SelectedItem) & "',"
            cSql &= " '" & Trim(TxtbefollowOther.Text) & "',"
            cSql &= " '" & Trim(Tel) & "',"
            cSql &= " '" & Trim(TxtTel.Text) & "',"
            cSql &= " '" & Trim(CboFLeaseHomeFind.SelectedItem) & "',"
            cSql &= " '" & Trim(TxtFLeaseHomeOtherdet.Text) & "',"
            cSql &= " '" & Trim(CboFLeaseOffFind.SelectedItem) & "',"
            cSql &= " '" & Trim(TxtFLeaseOffOtherDet.Text) & "',"
            cSql &= " '" & Trim(TxtSpecificAddress.Text) & "',"
            cSql &= " '" & Trim(TxtCareer.Text) & "',"
            cSql &= " '" & Trim(CboGoodFairy.SelectedItem) & "',"
            cSql &= " '" & Trim(SaveDateDB(DtePaid.Text)) & "',"
            cSql &= " '" & Trim(SaveDateDB(DteReceiveCard.Text)) & "',"
            cSql &= " '" & Trim(TxtResult.Text) & "',"
            cSql &= " '" & Trim(CboLeaseAddrSamePlace.SelectedItem) & "',"
            cSql &= " '" & Trim(TxtLeaseAddrOtherDet.Text) & "',"
            cSql &= " '" & Trim(CboLeaseOffSamePlace.SelectedItem) & "',"
            cSql &= " '" & Trim(TxtLeaseOffOtherDet.Text) & "',"
            cSql &= " '" & Trim(TxtCond.Text) & "',"
            cSql &= " '" & Trim(Txtopinion.Text) & "',"
            cSql &= " '" & Trim(TxtNotice.Text) & "',"
            cSql &= " '" & Trim(CboTRSelect.SelectedItem) & "',"
            cSql &= " '" & Trim(TxtTRSelectOtherDet.Text) & "',"
            cSql &= " '" & Trim(CboSISelect.SelectedItem) & "',"
            cSql &= " '" & Trim(TxtSISelectOtherDet.Text) & "',"
            cSql &= " '" & Trim(CboInsureSelect.SelectedItem) & "',"
            cSql &= " '" & Trim(TxtInsureSelectOtherDet.Text) & "')"

            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            If cErrMsg = "" Then
                MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            Else
                MsgBox(cErrMsg, MsgBoxStyle.Critical)
            End If
            dt1.Dispose()
        Else

            cSql = " UPDATE pLigitation SET TranDate ='" & Trim(SaveDateDB(DteFollowDate.Text)) & "',"
            cSql &= "   ContactPerson='" & (CboBeFollow.SelectedItem) & "',"
            cSql &= "   ContactOther='" & Trim(TxtbefollowOther.Text) & "',"
            cSql &= "   TelFlag='" & Trim(Tel) & "',"
            cSql &= "   TelDesc='" & Trim(TxtTel.Text) & "',"
            cSql &= "   HomeType='" & Trim(CboFLeaseHomeFind.SelectedItem) & "',"
            cSql &= "   HomeDesc='" & Trim(TxtFLeaseHomeOtherdet.Text) & "',"
            cSql &= "   WorkType='" & Trim(CboFLeaseOffFind.SelectedItem) & "',"
            cSql &= "   WorkDesc='" & Trim(TxtFLeaseOffOtherDet.Text) & "',"
            cSql &= "   PlaceDesc='" & Trim(TxtSpecificAddress.Text) & "',"
            cSql &= "   JobDesc='" & Trim(TxtCareer.Text) & "',"
            cSql &= "   Rating='" & Trim(CboGoodFairy.SelectedItem) & "',"
            cSql &= "   LastPayDate='" & Trim(SaveDateDB(DtePaid.Text)) & "',"
            cSql &= "   CardRecDate='" & Trim(SaveDateDB(DteReceiveCard.Text)) & "',"
            cSql &= "   FollowResult='" & Trim(TxtResult.Text) & "',"
            cSql &= "   SumHome='" & Trim(CboLeaseAddrSamePlace.SelectedItem) & "',"
            cSql &= "   SumHomeDesc='" & Trim(TxtLeaseAddrOtherDet.Text) & "',"
            cSql &= "   SumWork='" & Trim(CboLeaseOffSamePlace.SelectedItem) & "',"
            cSql &= "   SumWorkDesc='" & Trim(TxtLeaseOffOtherDet.Text) & "',"
            cSql &= "   Condition='" & Trim(TxtCond.Text) & "',"
            cSql &= "   Comment='" & Trim(Txtopinion.Text) & "',"
            cSql &= "   Observation='" & Trim(TxtNotice.Text) & "',"
            cSql &= "   RegisterResult='" & Trim(CboTRSelect.SelectedItem) & "',"
            cSql &= "   RegisterDesc='" & Trim(TxtTRSelectOtherDet.Text) & "',"
            cSql &= "   SocialSecResult='" & Trim(CboSISelect.SelectedItem) & "',"
            cSql &= "   SocialSecDesc='" & Trim(TxtSISelectOtherDet.Text) & "',"
            cSql &= "   InsureResult='" & Trim(CboInsureSelect.SelectedItem) & "',"
            cSql &= "   InsureDesc='" & Trim(TxtInsureSelectOtherDet.Text) & "'"
            cSql &= "   where ConID='" & Trim(TxtConid.Text) & "'"
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            If cErrMsg = "" Then
                MsgBox("แก้ไขข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            Else
                MsgBox(cErrMsg, MsgBoxStyle.Critical)
            End If
            dt1.Dispose()
        End If

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If Trim(TxtConid.Text) = "" Then Exit Sub
        cSql = " select *from pLigitation where ConID ='" & Trim(TxtConid.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("คุณต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "delete pLigitation where ConID ='" & Trim(TxtConid.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                If cErrMsg = "" Then
                    MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)

                    ClearCollect()
                    RefreshListView()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If
            End If
        End If
        dt1.Dispose()
    End Sub

    Private Sub TxtTel_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtTel.KeyPress

        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("สามารถกรอกได้แค่ตัวเลข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub

    Private Sub DteFollowDate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles DteFollowDate.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("สามารถกรอกได้แค่ตัวเลข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub

    Private Sub DtePaid_KeyPress(sender As Object, e As KeyPressEventArgs) Handles DtePaid.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("สามารถกรอกได้แค่ตัวเลข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub

    Private Sub DteReceiveCard_KeyPress(sender As Object, e As KeyPressEventArgs) Handles DteReceiveCard.KeyPress
        Select Case Asc(e.KeyChar)
            Case 48 To 57 ' key โค๊ดของตัวเลขจะอยู่ระหว่าง 48-57 48 คือเลข 0 57 คือ เลข 9 ตามลำดับ
                e.Handled = False
            Case 8, 13, 46 'ปุ่ม Backspace = 8 , ปุ่ม Enter = 13 , ปุ่ม Delete = 46
                e.Handled = False
            Case Else
                e.Handled = True
                MessageBox.Show("สามารถกรอกได้แค่ตัวเลข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
    End Sub


End Class