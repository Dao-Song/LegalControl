Public Class frmMAuthDealer
    Dim cLocFile As String = ""

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
    Private Sub frmMLawDealer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        If cUserLevel = "A" Then
            btnDel.Enabled = True
        Else
            btnDel.Enabled = False
        End If
        Dim cDBTable As String = "mProvince"
        Dim cFieldID As String = "ProvID"
        Dim cFieldName As String = "ProvName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        cboProvID.DataSource = ds1.Tables(0)
        cboProvID.ValueMember = cFieldID
        cboProvID.DisplayMember = cFieldName
        ds1.Dispose()


        RefreshListView()
    End Sub
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        InitScreen()
        RefreshListView()
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvShow, New Font(pfTH.Families(0), 14, FontStyle.Bold))

        Me.lblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.btnNew.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnList.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnDel.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnExit.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        ' Me.lvData.AutoResizeColumns(ColumnHeaderStyle.None)
        Me.dgvShow.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvShow.ColumnHeadersHeight = 26
        Me.dgvShow.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvShow.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvShow.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvShow.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub InitScreen()
        txtID.Text = ""
        txtName.Text = ""
        txtAddr.Text = ""
        cboProvID.Text = ""
        cboAumperID.Text = ""
        cboTambonID.Text = ""
        txtPost.Text = ""
        txtMoo.Text = ""

        txtParent.Text = ""
        txtIDCard.Text = ""
        txtAge.Text = ""
        txtAlley.Text = ""
        txtRace.Text = ""
        txtNation.Text = ""
        txtTel.Text = ""
        txtRoad.Text = ""
        txtAddr2.Text = ""
    End Sub



    Private Sub RefreshListView()
        dgvShow.Refresh()
        dgvShow.ClearSelection()
        cSql = "SELECT a.DealerID, a.DealerName, a.DealerAddr + ' ' + a.Address2  + ' ' + a.AddrMoo + ' ' + a.Alley + ' ' + a.Road 
                + ' ' + t.TambonName + ' ' + u.AumperName + ' ' + p.ProvName + ' ' + a.AddrPostCode AS addr, a.RegistCardID, a.Telephone
                FROM  mAuthDealer AS a LEFT OUTER JOIN
                    mTambon AS t ON t.TambonID = a.AddrTambon AND t.AumperID = a.AddrAumper AND t.ProvID = a.AddrProvince INNER JOIN
                    mAumper AS u ON t.ProvID = u.ProvID AND t.AumperID = u.AumperID INNER JOIN
                    mProvince AS p ON u.ProvID = p.ProvID
                order by a.DealerID "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvShow.DataSource = dt1
        modify()
        dt1.Dispose()
    End Sub
    Sub modify()
        dgvShow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvShow.Columns(0).HeaderText = "รหัส"
        dgvShow.Columns(0).Width = 100
        dgvShow.Columns(1).HeaderText = "ชื่อ-สกุล"
        dgvShow.Columns(1).Width = 200
        dgvShow.Columns(2).HeaderText = "ที่อยู่"
        dgvShow.Columns(2).Width = 500
        dgvShow.Columns(3).HeaderText = "เลขบัตรประชาชน"
        dgvShow.Columns(3).Width = 150
        dgvShow.Columns(4).HeaderText = "เบอร์โทรศัพท์"
        dgvShow.Columns(4).Width = 120
    End Sub
    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        RefreshListView()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Trim(txtID.Text) = "" Then
            MsgBox("กรุณากรอก เลขรหัส", MsgBoxStyle.Information)
            txtID.Focus()
            Exit Sub
        End If

        If Trim(txtName.Text) = "" Then
            MsgBox("กรุณากรอก ชื่อขสกุล", MsgBoxStyle.Information)
            txtName.Focus()
            Exit Sub
        End If


        If Trim(txtIDCard.Text) = "" Then
            MsgBox("กรุณากรอก เลขบัตรประชาชน", MsgBoxStyle.Information)
            txtIDCard.Focus()
            Exit Sub
        End If


        If Trim(txtTel.Text) = "" Then
            MsgBox("กรุณากรอก เบอร์โทรศัพท์", MsgBoxStyle.Information)
            txtTel.Focus()
            Exit Sub
        End If


        cSql = "select * from mAuthDealer where DealerID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "insert into mAuthDealer (DealerID,DealerName,DealerAddr,AddrTambon,AddrAumper,AddrProvince,AddrPostCode," _
                & "RegistCardID,Race,Nationality,Age,ParentName,Alley,Road,Telephone,AddrMoo,Address2) values ('" _
                & Trim(txtID.Text) & "','" & Trim(txtName.Text) & "','" & Trim(txtAddr.Text) & "','" _
                & cboTambonID.SelectedValue & "','" & cboAumperID.SelectedValue & "','" & cboProvID.SelectedValue & "','" & Trim(txtPost.Text) & "','" _
                & Trim(txtIDCard.Text) & "','" & Trim(txtRace.Text) & "','" & Trim(txtNation.Text) & "','" & Trim(txtAge.Text) & "','" _
                & Trim(txtParent.Text) & "','" & Trim(txtAlley.Text) & "','" & Trim(txtRoad.Text) & "','" & Trim(txtTel.Text) & "','" _
                & Trim(txtMoo.Text) & "','" & Trim(txtAddr2.Text) & "')"
            GetExecuteNonQuery(cSql)
        Else
            cSql = "update mAuthDealer set DealerName='" & Trim(txtName.Text) & "',DealerAddr='" & Trim(txtAddr.Text) & "'," _
                & "AddrTambon='" & cboTambonID.SelectedValue & "',AddrAumper='" & cboAumperID.SelectedValue & "'," _
                & "AddrProvince='" & cboProvID.SelectedValue & "',AddrPostCode='" & Trim(txtPost.Text) & "',AddrMoo='" & Trim(txtMoo.Text) & "'," _
                & "RegistCardID='" & Trim(txtIDCard.Text) & "',Race='" & Trim(txtRace.Text) & "',Nationality='" & Trim(txtNation.Text) & "'," _
                & "Age='" & Trim(txtAge.Text) & "',ParentName='" & Trim(txtParent.Text) & "',Alley='" & Trim(txtAlley.Text) & "'," _
                & "Road='" & Trim(txtRoad.Text) & "',Telephone='" & Trim(txtTel.Text) & "',Address2='" & Trim(txtAddr2.Text) & " '" _
                & " where DealerID='" & Trim(txtID.Text) & "' "
            GetExecuteNonQuery(cSql)
        End If

        dt1.Dispose()

        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            RefreshListView()
            InitScreen()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(txtID.Text) = "" Then
            MsgBox("Select the data to delete first! ", MsgBoxStyle.Information)
            Exit Sub
        End If
        cSql = "select * from mAuthDealer where DealerID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("Select the data to delete first!", MsgBoxStyle.Information)
        Else
            If checkAssessDealer("Company", txtID.Text) = True Then
                MsgBox(GetMsgboxDel, MsgBoxStyle.Information)
                Exit Sub
            End If
            If checkInsureDealer("InsureComp", txtID.Text) = True Then
                MsgBox(GetMsgboxDel, MsgBoxStyle.Information)
                Exit Sub
            End If
            If MsgBox("Confirm Delete", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
                cSql = "delete mAuthDealer where DealerID='" & Trim(txtID.Text) & "' "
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


    Private Sub txtID_LostFocus(sender As Object, e As EventArgs) Handles txtID.LostFocus
        If Trim(txtID.Text) = "" Then Exit Sub
        cSql = "select * from mAuthDealer where DealerID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtName.Text = chkDBNull(dt1.Rows(0).Item("DealerName").ToString)
            txtAddr.Text = chkDBNull(dt1.Rows(0).Item("DealerAddr").ToString)
            cboProvID.SelectedValue = dt1.Rows(0).Item("AddrProvince")
            GetAumper()
            cboAumperID.SelectedValue = dt1.Rows(0).Item("AddrAumper")
            GetTambon()
            cboTambonID.SelectedValue = dt1.Rows(0).Item("AddrTambon")

            txtPost.Text = chkDBNull(dt1.Rows(0).Item("AddrPostCode").ToString)
            txtIDCard.Text = chkDBNull(dt1.Rows(0).Item("RegistCardID").ToString)

            txtRace.Text = chkDBNull(dt1.Rows(0).Item("Race").ToString)
            txtNation.Text = chkDBNull(dt1.Rows(0).Item("Nationality").ToString)
            txtAge.Text = chkDBNull(dt1.Rows(0).Item("Age").ToString)
            txtParent.Text = chkDBNull(dt1.Rows(0).Item("ParentName").ToString)
            txtAlley.Text = chkDBNull(dt1.Rows(0).Item("Alley").ToString)
            txtRoad.Text = chkDBNull(dt1.Rows(0).Item("Road").ToString)
            txtTel.Text = chkDBNull(dt1.Rows(0).Item("Telephone").ToString)
            txtMoo.Text = chkDBNull(dt1.Rows(0).Item("AddrMoo").ToString)
            txtAddr2.Text = chkDBNull(dt1.Rows(0).Item("Address2").ToString)
        Else
            txtName.Text = ""
            txtAddr.Text = ""
            cboProvID.Text = ""
            cboAumperID.Text = ""
            cboTambonID.Text = ""
            txtPost.Text = ""
            txtMoo.Text = ""

            txtParent.Text = ""
            txtIDCard.Text = ""
            txtAge.Text = ""
            txtAlley.Text = ""
            txtRace.Text = ""
            txtNation.Text = ""
            txtTel.Text = ""
            txtRoad.Text = ""
            txtAddr2.Text = ""
        End If
        dt1.Dispose()
    End Sub

    Private Sub cboProvID_LostFocus(sender As Object, e As EventArgs) Handles cboProvID.LostFocus
        GetAumper()
    End Sub

    Private Sub GetAumper()
        Dim cDBTable As String = "mAumper"
        Dim cFieldID As String = "AumperID"
        Dim cFieldName As String = "AumperName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable & " where ProvID='" & cboProvID.SelectedValue & "' "
        ds1 = GetExecuteDataSet(cSql)
        cboAumperID.DataSource = ds1.Tables(0)
        cboAumperID.ValueMember = cFieldID
        cboAumperID.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Private Sub cboAumperID_LostFocus(sender As Object, e As EventArgs) Handles cboAumperID.LostFocus
        GetTambon()
    End Sub

    Private Sub GetTambon()
        Dim cDBTable As String = "mTambon"
        Dim cFieldID As String = "TambonID"
        Dim cFieldName As String = "TambonName"
        cSql = "select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & "," & cFieldName & " from " & cDBTable _
            & " where ProvID='" & cboProvID.SelectedValue & "' and AumperID='" & cboAumperID.SelectedValue & "' "
        ds1 = GetExecuteDataSet(cSql)
        cboTambonID.DataSource = ds1.Tables(0)
        cboTambonID.ValueMember = cFieldID
        cboTambonID.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub
    Private Sub cboTambonID_LostFocus(sender As Object, e As EventArgs) Handles cboTambonID.LostFocus
        GetPostCode()
    End Sub
    Private Sub GetPostCode()
        cSql = "select PostCode from mTambon where ProvID='" & cboProvID.SelectedValue & "' " _
            & "and AumperID='" & cboAumperID.SelectedValue & "' and TambonID='" & cboTambonID.SelectedValue & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtPost.Text = IIf(IsDBNull(dt1.Rows(0).Item("PostCode")), "", dt1.Rows(0).Item("PostCode"))
        End If
        dt1.Dispose()
    End Sub

    'Private Sub txtRegist_LostFocus(sender As Object, e As EventArgs)
    '    If Trim(txtRegist.Text) = "" Then Exit Sub
    '    cSql = "select * from mBlackList where BlackCardID='" & Trim(txtRegist.Text) & "'"
    '    dt1 = modCommon.GetExecuteDataTable1(cSql)
    '    If dt1.Rows.Count > 0 Then
    '        If dt1.Rows.Count > 0 Then
    '            If MsgBox("เลขบัตรนี้อยู่ใน Blacklist ระดับ " + dt1.Rows(0).Item("lvl").ToString + " ต้องการดำเนินการต่อหรือไม่", vbCritical + vbYesNo) = vbNo Then
    '                btnSave.Enabled = False
    '            Else
    '                btnSave.Enabled = True
    '            End If
    '        End If
    '    End If
    '    dt1.Dispose()
    '    If Trim(txtID.Text) = "" Then Exit Sub

    '    cSql = "select * from mDealer where DealerID='" & Trim(txtID.Text) & "' and RegistCardID='" & Trim(txtRegist.Text) & "' "
    '    dt1 = modCommon.GetExecuteDataTable1(cSql)
    '    If dt1.Rows.Count > 0 Then
    '        MsgBox("เลขบัตรมีในระบบแล้ว ไม่สามารถใช้ได้", MsgBoxStyle.Critical)
    '        txtRegist.Text = ""
    '    End If
    '    dt1.Dispose()
    'End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs)
        Dim frm As New frmMainFind
        frm.GroupID = "ค้นหาจังหวัด"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            cboProvID.SelectedValue = frm.FindId
            GetAumper()
        End If
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)
        Dim frm As New frmMainFind
        frm.GroupID = "ค้นหาอำเภอ"
        frm.ProvID = cboProvID.SelectedValue
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            cboAumperID.SelectedValue = frm.FindId
            GetTambon()
        End If
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs)
        Dim frm As New frmMainFind
        frm.GroupID = "ค้นหาตำบล"
        frm.ProvID = cboProvID.SelectedValue
        frm.AumID = cboAumperID.SelectedValue
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            cboTambonID.SelectedValue = frm.FindId
            GetPostCode()
        End If
    End Sub

    Public Function chkDBNull(str As String)
        If IsDBNull(str) Then
            Return ""
        Else : Return str
        End If
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frm As New frmMainFind
        frm.GroupID = "srcAuthDealer"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtID.Text = frm.FindId.ToString
            txtID.Focus()
            txtName.Focus()
        End If
    End Sub

    Private Sub txtAge_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAge.KeyPress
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

    Private Sub dgvShow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvShow.CellClick
        If e.RowIndex = -1 Then Exit Sub
        txtID.Text = chkNull(dgvShow.Rows(e.RowIndex).Cells(0).Value)
        txtName.Text = chkNull(dgvShow.Rows(e.RowIndex).Cells(2).Value)


        cSql = "select * from mAuthDealer where DealerID='" & Trim(txtID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            txtName.Text = chkDBNull(dt1.Rows(0).Item("DealerName").ToString)
            txtAddr.Text = chkDBNull(dt1.Rows(0).Item("DealerAddr").ToString)
            cboProvID.SelectedValue = dt1.Rows(0).Item("AddrProvince")
            GetAumper()
            cboAumperID.SelectedValue = dt1.Rows(0).Item("AddrAumper")
            GetTambon()
            cboTambonID.SelectedValue = dt1.Rows(0).Item("AddrTambon")

            txtPost.Text = chkDBNull(dt1.Rows(0).Item("AddrPostCode").ToString)
            txtIDCard.Text = chkDBNull(dt1.Rows(0).Item("RegistCardID").ToString)

            txtRace.Text = chkDBNull(dt1.Rows(0).Item("Race").ToString)
            txtNation.Text = chkDBNull(dt1.Rows(0).Item("Nationality").ToString)
            txtAge.Text = chkDBNull(dt1.Rows(0).Item("Age").ToString)
            txtParent.Text = chkDBNull(dt1.Rows(0).Item("ParentName").ToString)
            txtAlley.Text = chkDBNull(dt1.Rows(0).Item("Alley").ToString)
            txtRoad.Text = chkDBNull(dt1.Rows(0).Item("Road").ToString)
            txtTel.Text = chkDBNull(dt1.Rows(0).Item("Telephone").ToString)
            txtMoo.Text = chkDBNull(dt1.Rows(0).Item("AddrMoo").ToString)
            txtAddr2.Text = chkDBNull(dt1.Rows(0).Item("Address2").ToString)

        End If
    End Sub
End Class