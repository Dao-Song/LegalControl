Public Class frmMLawer
    Public listEdit As String = ""
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        InitScreen()
        txtID.Text = Genid()
    End Sub
    Private Sub frmMLawer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        ShowLawType()
        RefreshListView()
        ShowProvince()
        showLawDealer()

        txtID.Text = Genid()
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvshow, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.lblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)

        Me.dgvshow.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.ColumnHeadersHeight = 26
        Me.dgvshow.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

        Me.dgvshow.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnNew.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnList.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDel.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExit.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.Panel9.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Function Genid()
        Dim sql As String
        Dim id As String = ""
        sql = "select max(LawID) as id FROM mLawyer"
        dt1 = modCommon.GetExecuteDataTable1(sql)
        If dt1.Rows.Count > 0 Then
            If dt1.Rows(0).Item(0).ToString = "" Then
                id = "L001"
            Else
                id = "L" & CDbl(dt1.Rows(0).Item(0).ToString.Substring(1, 3) + 1).ToString("00#")
            End If
        End If
        Return id
    End Function
    Private Sub showLawDealer()
        Dim dt7 As New DataTable
        cSql = "select  DealerID,DealerName"
        cSql &= " from mLawDealer"
        cSql &= " order by DealerID"
        dt7 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt7.NewRow()
        row(0) = ""
        row(1) = ""
        dt7.Rows.InsertAt(row, 0)
        cboLawDealer.DataSource = dt7
        cboLawDealer.ValueMember = "DealerID"
        cboLawDealer.DisplayMember = "DealerName"
        cboLawDealer.SelectedValue = 0
    End Sub
    Private Sub InitScreen()
        txtID.Text = Genid()
        txtID.Text = ""
        cboTypeID.Text = ""
        txtPost.Text = ""
        ShowProvince()
        'ShowSubdistrict()
        'ShowDistrict()
        cbodistrict.Text = ""
        cboSubdistrict.Text = ""
        txtNat.Text = ""
        txtemail.Text = ""
        txtTel.Text = ""
        txtaddr.Text = ""
        txtAge.Text = ""
        txtroad.Text = ""
        txtidcard.Text = ""
        txtlyname.Text = ""
        txtLicense.Text = ""
        mskIssuedDate.Text = ""
        mskExpireDate.Text = ""
        cboLawDealer.SelectedIndex = 0

    End Sub

    Private Sub showlvData()
        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).HeaderText = "รหัสทนายความ"
        dgvshow.Columns(0).Width = 130
        dgvshow.Columns(0).Frozen = True
        dgvshow.Columns(1).HeaderText = "ชื่อ-สกุล"
        dgvshow.Columns(1).Width = 200
        'dgvshow.Columns(1).DefaultCellStyle.Format = "N2"
        'dgvshow.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvshow.Columns(2).HeaderText = "บัตรประชาชนเลขที่"
        dgvshow.Columns(2).Width = 180
        dgvshow.Columns(3).HeaderText = "สัญชาติ"
        dgvshow.Columns(3).Width = 100
        dgvshow.Columns(3).Visible = False
        dgvshow.Columns(4).HeaderText = "อายุ"
        dgvshow.Columns(4).Width = 80
        dgvshow.Columns(4).Visible = False 'อายุ
        dgvshow.Columns(5).Visible = False 'ที่อยู่
        dgvshow.Columns(6).Visible = False 'ถนน
        dgvshow.Columns(7).Visible = False 'ตำบล
        dgvshow.Columns(8).Visible = False 'อำเภอ
        dgvshow.Columns(9).Visible = False 'จังหวัด
        dgvshow.Columns(9).Visible = False 'รหัสไปรษณีย์  
        dgvshow.Columns(10).HeaderText = "ตำบล"
        dgvshow.Columns(10).Width = 100
        dgvshow.Columns(11).HeaderText = "อำเภอ"
        dgvshow.Columns(11).Width = 100
        dgvshow.Columns(12).HeaderText = "จังหวัด"
        dgvshow.Columns(12).Width = 150
        dgvshow.Columns(13).HeaderText = "หมายเลขโทรศัพท์"
        dgvshow.Columns(13).Width = 200
        dgvshow.Columns(14).HeaderText = "Email"
        dgvshow.Columns(14).Width = 200
        dgvshow.Columns(15).Visible = False
        dgvshow.Columns(16).HeaderText = "เลขที่ใบอนุญาตทนายความ"
        dgvshow.Columns(16).Width = 200
        dgvshow.Columns(17).Visible = False
        dgvshow.Columns(18).Visible = False
        dgvshow.Columns(19).Visible = False
    End Sub
    Private Sub ShowLawType()
        Dim cDBTable As String = "mLawGroup"
        Dim cFieldID As String = "GroupID"
        Dim cFieldName As String = "GroupName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        cboTypeID.DataSource = ds1.Tables(0)
        cboTypeID.ValueMember = cFieldID
        cboTypeID.DisplayMember = cFieldName
    End Sub
    Private Sub ShowProvince()
        cSql = "select ProvID,ProvName"
        cSql &= " FROM mProvince  order by ProvID"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = 0
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cboprovince.DataSource = dt1
        cboprovince.ValueMember = "ProvID"
        cboprovince.DisplayMember = "ProvName"
        cboprovince.SelectedIndex = 0
        ds1.Dispose()
    End Sub
    Private Sub ShowSubdistrict()
        cSql = "select TambonID,TambonName"
        cSql &= " FROM mTambon where ProvID='" & cboprovince.SelectedValue & "' and AumperID='" & cbodistrict.SelectedValue & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = 0
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cboSubdistrict.DataSource = dt1
        cboSubdistrict.ValueMember = "TambonID"
        cboSubdistrict.DisplayMember = "TambonName"
        ds1.Dispose()
    End Sub
    Private Sub ShowDistrict()
        cSql = "select AumperID,AumperName"
        cSql &= " FROM mAumper where ProvID='" & Trim(cboprovince.SelectedValue) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = 0
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cbodistrict.DataSource = dt1
        cbodistrict.ValueMember = "AumperID"
        cbodistrict.DisplayMember = "AumperName"
        ds1.Dispose()
    End Sub
    Private Sub GetPostCode()
        If cboprovince.Text <> "" And cbodistrict.Text <> "" And cboSubdistrict.Text <> "" Then
            cSql = "select PostCode from mTambon where ProvID='" & cboprovince.SelectedValue & "' " _
                       & "and AumperID='" & cbodistrict.SelectedValue & "' and TambonID='" & cboSubdistrict.SelectedValue & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                txtPost.Text = IIf(IsDBNull(dt1.Rows(0).Item("PostCode")), "", dt1.Rows(0).Item("PostCode"))
            End If
            dt1.Dispose()
        End If

    End Sub
    Private Sub RefreshListView()
        Dim checkstr As Boolean = True
        cSql = "SELECT L.LawID, L.LawName, L.CardID, L.LawNationality, L.LawAge, L.LawAddress, L.LawRoad"
        cSql &= " , L.LawSubdistrict, L.LawDistrict, L.LawProvId, T.TambonName, A.AumperName,P.ProvName, L.LawTel, L.LawEmail,LawType"
        cSql &= " ,LicenseNumber,IssuedDate,ExpireDate,L.DealerID"
        cSql &= " FROM  mTambon AS T INNER JOIN mProvince AS P ON T.ProvID = P.ProvID"
        cSql &= " INNER JOIN mAumper AS A ON P.ProvID = A.ProvID AND T.AumperID = A.AumperID"
        cSql &= " RIGHT OUTER JOIN mLawyer AS L ON P.ProvID = L.LawProvId"
        cSql &= " AND T.TambonID = L.LawSubdistrict AND A.AumperID = L.LawDistrict where not LawType = 'A'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvshow.DataSource = dt1
        showlvData()
        dt1.Dispose()
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        RefreshListView()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If Trim(txtID.Text) = "" Then
            MsgBox("กรุณากรอก รหัส", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If
        If Trim(txtlyname.Text) = "" Then
            MsgBox("กรุณากรอก ชื่อ-นามสกุล", MsgBoxStyle.Information)
            txtlyname.Focus()
            Exit Sub
        End If
        If Trim(txtidcard.Text) = "" Then
            MsgBox("กรุณากรอก บัตรประชาชนเลขที่", MsgBoxStyle.Information)
            txtidcard.Focus()
            Exit Sub
        End If
        If Trim(txtNat.Text) = "" Then
            MsgBox("กรุณากรอก สัญชาติ", MsgBoxStyle.Information)
            txtNat.Focus()
            Exit Sub
        End If
        If Trim(txtAge.Text) = "" Then
            MsgBox("กรุณากรอก อายุ", MsgBoxStyle.Information)
            txtAge.Focus()
            Exit Sub
        End If
        If Trim(txtaddr.Text) = "" Then
            MsgBox("กรุณากรอก อยู่ที่บ้านเลขที่", MsgBoxStyle.Information)
            txtaddr.Focus()
            Exit Sub
        End If
        If Trim(txtLicense.Text) = "" Then
            MsgBox("กรุณากรอก เลขที่ใบอนุญาตทนายความ", MsgBoxStyle.Information)
            txtLicense.Focus()
            Exit Sub
        End If
        If Trim(mskIssuedDate.Text.Replace("/", "")) <> "" Then
            If chk_Date(mskIssuedDate.Text) = 1 Then
                MsgBox("กรุณากรอก วันที่ออก อีกครั้ง", MsgBoxStyle.Information)
                mskIssuedDate.Focus()
                Exit Sub
            End If
        Else
            MsgBox("กรุณากรอก วันที่ออก ", MsgBoxStyle.Information)
            mskIssuedDate.Focus()
            Exit Sub
        End If
        If Trim(mskExpireDate.Text.Replace("/", "")) <> "" Then
            If chk_Date(mskExpireDate.Text) = 1 Then
                MsgBox("กรุณากรอก วันที่หมดอายุ อีกครั้ง", MsgBoxStyle.Information)
                mskExpireDate.Focus()
                Exit Sub
            End If
        Else
            MsgBox("กรุณากรอก วันที่หมดอายุ ", MsgBoxStyle.Information)
            mskExpireDate.Focus()
            Exit Sub
        End If

        If Trim(cboSubdistrict.Text) = "" Then
            MsgBox("กรุณาเลือก ตำบล/แขวง", MsgBoxStyle.Information)
            cboSubdistrict.Focus()
            Exit Sub
        End If
        If Trim(cbodistrict.Text) = "" Then
            MsgBox("กรุณาเลือก ตำบล/แขวง", MsgBoxStyle.Information)
            cbodistrict.Focus()
            Exit Sub
        End If
        If Trim(cboprovince.Text) = "" Then
            MsgBox("กรุณาเลือก ตำบล/แขวง", MsgBoxStyle.Information)
            cboSubdistrict.Focus()
            Exit Sub
        End If
        If Trim(txtTel.Text) = "" Then
            MsgBox("กรุณาเลือก หมายเลขโทรศัพท์", MsgBoxStyle.Information)
            txtTel.Focus()
            Exit Sub
        End If

        'If Trim(txtemail.Text) = "" Then
        '    MsgBox("กรุณาเลือก Email", MsgBoxStyle.Information)
        '    txtemail.Focus()
        '    Exit Sub
        'End If

        Dim LogSql As String = ""
        cSql = "select * from mLawyer where LawID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "insert into mLawyer (LawID,LawType,LawName,LawNationality,LawAge,LawAddress,LawRoad,LawSubdistrict "
            cSql &= " ,LawDistrict,LawProvId,LawPostCode,LawTel,LawEmail,LicenseNumber,IssuedDate,ExpireDate,CardID,Company,DealerID,UpdateUser,UpdateDate)"
            cSql &= " values ("
            cSql &= " '" & Trim(txtID.Text) & "',"
            cSql &= " '" & Trim(cboTypeID.SelectedValue) & "',"
            cSql &= " '" & Trim(txtlyname.Text) & "',"
            cSql &= " '" & Trim(txtNat.Text) & "',"
            cSql &= " '" & Trim(txtAge.Text) & "',"
            cSql &= " '" & Trim(txtaddr.Text) & "',"
            cSql &= " '" & Trim(txtroad.Text) & "',"
            cSql &= " '" & Trim(cboSubdistrict.SelectedValue) & "',"
            cSql &= " '" & Trim(cbodistrict.SelectedValue) & "',"
            cSql &= " '" & Trim(cboprovince.SelectedValue) & "',"
            cSql &= " '" & Trim(txtPost.Text) & "',"
            cSql &= " '" & Trim(txtTel.Text) & "',"
            cSql &= " '" & Trim(txtemail.Text) & "',"
            cSql &= " '" & Trim(txtLicense.Text) & "',"
            cSql &= " '" & Trim(SaveDateDB(mskIssuedDate.Text)) & "',"
            cSql &= " '" & Trim(SaveDateDB(mskExpireDate.Text)) & "',"
            cSql &= " '" & Trim(txtidcard.Text) & "',"
            cSql &= " '" & Trim("") & "',"
            cSql &= " '" & Trim(cboLawDealer.SelectedValue) & "',"
            cSql &= " '" & Trim(cUserID) & "',"
            cSql &= " '" & Trim(Date.Now.ToString("yyyyMMdd")) & "'"
            cSql &= ")"
        Else

            cSql = "update mLawyer set LawName='" & Trim(txtlyname.Text) & "', " _
                & "LawNationality='" & Trim(txtNat.Text) & "', " _
                & "LawType='" & Trim(cboTypeID.SelectedValue) & "',  " _
                & "LawAge='" & Trim(txtAge.Text) & "', " _
                & "LawAddress='" & Trim(txtaddr.Text) & "', " _
                & "LawRoad='" & Trim(txtroad.Text) & "', " _
                & "LawSubdistrict='" & Trim(cboSubdistrict.SelectedValue) & "', " _
                & "LawDistrict='" & Trim(cbodistrict.SelectedValue) & "', " _
                & "LawProvId='" & Trim(cboprovince.SelectedValue) & "', " _
                & "LawPostCode='" & Trim(txtPost.Text) & "',  " _
                & "LawTel='" & Trim(txtTel.Text) & "', " _
                & "LawEmail='" & Trim(txtemail.Text) & "', " _
                & " LicenseNumber='" & Trim(txtLicense.Text) & "'," _
                & " IssuedDate='" & Trim(SaveDateDB(mskIssuedDate.Text)) & "'," _
                & " ExpireDate='" & Trim(SaveDateDB(mskExpireDate.Text)) & "'," _
                & "CardID='" & Trim(txtidcard.Text) & "', " _
                & "Company='" & Trim("") & "', " _
                & "DealerID='" & Trim(cboLawDealer.SelectedValue) & "'," _
                & "Status='" & Trim("A") & "', " _
                & "UpdateUser='" & Trim(cUserID) & "', " _
                & "UpdateDate='" & Trim(Date.Now.ToString("yyyyMMdd")) & "' " _
                & "where LawID='" & Trim(txtID.Text) & "' "
        End If
        dt1.Dispose()
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            InitScreen()
            RefreshListView()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(txtID.Text) = "" Then Exit Sub
        cSql = "select * from mLawyer Where LawID = '" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("ต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                cSql = "delete mLawyer Where LawID = '" & Trim(txtID.Text) & "'"
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                If cErrMsg = "" Then
                    MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                    RefreshListView()
                    InitScreen()
                Else
                    MsgBox(cErrMsg, MsgBoxStyle.Critical)
                End If
            End If
        End If
        dt1.Dispose()
    End Sub


    Private Sub dgvshow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellClick
        Dim r As Integer = dgvshow.CurrentRow.Index
        If dgvshow.Rows.Count > 0 Then
            listEdit = "EDIT"
            txtID.Text = dgvshow.Rows(r).Cells(0).Value.ToString
            txtlyname.Text = dgvshow.Rows(r).Cells(1).Value.ToString
            txtidcard.Text = dgvshow.Rows(r).Cells(2).Value.ToString
            txtNat.Text = dgvshow.Rows(r).Cells(3).Value.ToString
            txtAge.Text = dgvshow.Rows(r).Cells(4).Value.ToString
            txtaddr.Text = dgvshow.Rows(r).Cells(5).Value.ToString
            txtroad.Text = dgvshow.Rows(r).Cells(6).Value.ToString
            cboprovince.SelectedValue = dgvshow.Rows(r).Cells(9).Value.ToString
            ShowDistrict()
            cbodistrict.SelectedValue = dgvshow.Rows(r).Cells(8).Value.ToString
            ShowSubdistrict()
            cboSubdistrict.SelectedValue = dgvshow.Rows(r).Cells(7).Value.ToString
            txtTel.Text = dgvshow.Rows(r).Cells(13).Value.ToString
            txtemail.Text = dgvshow.Rows(r).Cells(14).Value.ToString
            cboTypeID.SelectedValue = dgvshow.Rows(r).Cells(15).Value.ToString
            txtLicense.Text = dgvshow.Rows(r).Cells(16).Value.ToString
            mskIssuedDate.Text = ShowDate(dgvshow.Rows(r).Cells(17).Value.ToString)
            mskExpireDate.Text = ShowDate(dgvshow.Rows(r).Cells(18).Value.ToString)
            If chkDBNull(dgvshow.Rows(r).Cells(19).Value.ToString) <> "" Then
                cboLawDealer.SelectedValue = dgvshow.Rows(r).Cells(19).Value.ToString
            Else
                cboLawDealer.SelectedIndex = 0
            End If

            GetPostCode()
        End If
    End Sub

    Private Sub cbodistrict_LostFocus(sender As Object, e As EventArgs) Handles cbodistrict.LostFocus
        ShowSubdistrict()
    End Sub

    Private Sub cboSubdistrict_LostFocus(sender As Object, e As EventArgs) Handles cboSubdistrict.LostFocus
        GetPostCode()
    End Sub
    Private Sub cboprovince_LostFocus(sender As Object, e As EventArgs) Handles cboprovince.LostFocus
        ShowDistrict()
    End Sub

End Class