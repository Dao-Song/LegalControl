Public Class FrmCheckAdjudge

    Public frmLiti As Integer = 0
    Public frmCollect As Integer = 0
    Public tc As TabControl
    Public ts As Integer
    Public conID As String = ""
    Public Coll As Integer
    Private headerCheckBox As CheckBox = New CheckBox()
    Dim _FindId As String

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property
    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub

    Private Sub FrmCheckAdjudge_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        PanelShowDetail.Visible = False
        RefreshListView()
        showStatus()
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvshow, New Font(pfTH.Families(0), 14, FontStyle.Bold))
        ForceDataGridViewFont(Me.dgv, New Font(pfTH.Families(0), 14, FontStyle.Bold))
        Me.LblMenu.Font = New Font(pfAn.Families(0), 9, FontStyle.Bold)
        Me.dgvshow.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.ColumnHeadersHeight = 26
        Me.dgvshow.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsearch.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnReset.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSave.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.lbltotal.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

    End Sub
    Private Sub showStatus()
        cSql = "select  LgFlowID,LgFlowID + ' : ' + LgFlowName as LgN"
        cSql &= " from mLegalStep " 'order by abs(LgFlowID) asc"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cbostatus.DataSource = dt1
        cbostatus.ValueMember = "LgFlowID"
        cbostatus.DisplayMember = "LgN"
        cbostatus.SelectedItem = 0
    End Sub


    Private Sub RefreshListView()
        dgvshow.DataSource = Nothing
        dgvshow.Refresh()
        dgvshow.Columns.Clear()


        cSql = " SELECT  '',a.ConID, ISNULL(c.Cust_Name,'') + ' ' + ISNULL(c.Cust_LastName,'') AS Custname,a.ConBalance,''"
        cSql &= " ,a.SubStatus, LgFlowName "
        cSql &= ", CONVERT(VARCHAR(10), DATEADD(yyyy,+543,a.ConDate), 103) as  Trandate, u.UserName"
        cSql &= " FROM  pLegalContract AS a LEFT OUTER JOIN mUser AS u ON a.CreateUser = u.UserID "
        cSql &= " LEFT OUTER JOIN mLegalStep AS s ON a.SubStatus = s.LgFlowID "
        cSql &= " LEFT OUTER JOIN View_Customer AS c ON a.ConCIFNo = c.Cust_Code"
        'cSql &= " where a.ConStatus='L' and a.SubStatus in ('6','7','32','31','33','34','21','5','12')  and not a.ConID =''"
        cSql &= " where a.ConStatus='L' "
        cSql &= " And a.SubStatus in ('6','7','32') and a.Court in ('10') or a.SubStatus in ('31','33','34','21') and a.Court in ('20') "
        cSql &= " or a.SubStatus in ('5','12') and a.Court in ('30') "
        cSql &= " or a.SubStatus in ('12') and a.Court in ('50','60') or a.SubStatus in ('5') and a.Court in ('10','20','40')"
        cSql &= " and not a.ConID =''"
        If Trim(cbostatus.SelectedValue) <> "" Then
            cSql &= " and a.Substatus = '" & cbostatus.SelectedValue & "' "
        End If
        If txtConID.Text <> "" Then
            cSql &= " and a.ConID LIKE '%" & txtConID.Text & "%'  "
        End If
        dt1 = modCommon.GetExecuteDataTable1(cSql)

        If txtConID.Text <> "" Or Trim(cbostatus.SelectedValue) <> "" Then
            If dt1.Rows.Count = 0 Then
                MsgBox("ไม่มีข้อมูลที่ค้นหา", MsgBoxStyle.Information)
            End If
        End If
        dgvshow.AutoGenerateColumns = True
        dgvshow.DataSource = dt1
        dgvshow.ClearSelection()
        modifyList()
        dgvshow.AutoGenerateColumns = False

        'Dim chk As New DataGridViewCheckBoxColumn()
        'chk.HeaderText = "เลือก"
        'chk.Name = "chk"
        'chk.Width = 50
        'chk.FlatStyle = FlatStyle.Standard
        'dgvshow.Columns.Insert(0, chk)
        'AddHandler dgvshow.CellContentClick, AddressOf dgvshow_CellClick
        HeadChkBox()
        Dim btn As New DataGridViewButtonColumn()
        btn.HeaderText = "ค้างชำระ"
        btn.Text = "แสดง"
        btn.Name = "btn_Show"
        btn.UseColumnTextForButtonValue = True
        dgvshow.Columns.Insert(4, btn)

        dt1.Dispose()
        CalculateNet()

    End Sub
    Sub modifyList()
        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).HeaderText = "เลือก"
        dgvshow.Columns(0).Width = 80
        dgvshow.Columns(0).Visible = False
        dgvshow.Columns(1).HeaderText = "สัญญาเลขที่"
        dgvshow.Columns(1).Width = 110
        dgvshow.Columns(2).HeaderText = "ชื่อลูกหนี้"
        dgvshow.Columns(2).Width = 250
        dgvshow.Columns(3).HeaderText = "ยอดหนี้รวม"
        dgvshow.Columns(3).Width = 130
        dgvshow.Columns(3).DefaultCellStyle.Format = "N3"
        dgvshow.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvshow.Columns(4).HeaderText = "ค้างชำระ"
        dgvshow.Columns(4).Width = 120
        dgvshow.Columns(4).Visible = False
        dgvshow.Columns(5).HeaderText = "สถานะ"
        dgvshow.Columns(5).Width = 120
        dgvshow.Columns(5).Visible = False
        dgvshow.Columns(6).HeaderText = "สถานะ"
        dgvshow.Columns(6).Width = 200
        dgvshow.Columns(7).HeaderText = "วันที่ดำเนินการ"
        dgvshow.Columns(7).Width = 120
        dgvshow.Columns(8).HeaderText = "ผู้ดำเนินการ"
        dgvshow.Columns(8).Width = 120
    End Sub
    Private Sub HeadChkBox()
        Dim headerCellLocation As Point = Me.dgvshow.GetCellDisplayRectangle(0, -1, True).Location



        'Add a CheckBox Column to the DataGridView at the first position.
        Dim checkBoxColumn As DataGridViewCheckBoxColumn = New DataGridViewCheckBoxColumn()
        checkBoxColumn.HeaderText = ""
        checkBoxColumn.Width = 50
        checkBoxColumn.Name = "chk"
        dgvshow.Columns.Insert(0, checkBoxColumn)
        'Assign Click event to the DataGridView Cell.
        AddHandler dgvshow.CellContentClick, AddressOf dgvshow_CellClick

        'Place the Header CheckBox in the Location of the Header Cell.
        'headerCheckBox.Location = New Point(headerCellLocation.X + 8, headerCellLocation.Y + 2)
        Dim rect As Rectangle = dgvshow.GetCellDisplayRectangle(0, -1, True)
        headerCheckBox.Size = New Size(18, 18)
        rect.X = rect.Location.X + (rect.Width / 3)
        rect.Y = rect.Location.Y + (rect.Height / 3)
        headerCheckBox.Location = rect.Location
        headerCheckBox.BackColor = Color.White
        headerCheckBox.Checked = False
        'Assign Click event to the Header CheckBox.
        AddHandler headerCheckBox.Click, AddressOf headerCheckBox_Clicked
        dgvshow.Controls.Add(headerCheckBox)



        dgvshow.Columns(0).Frozen = True
    End Sub
    Private Sub headerCheckBox_Clicked(ByVal sender As Object, ByVal e As EventArgs)
        'Necessary to end the edit mode of the Cell.
        dgvshow.EndEdit()
        'Loop and check and uncheck all row CheckBoxes based on Header Cell CheckBox.
        For Each row As DataGridViewRow In dgvshow.Rows
            Dim checkBox As DataGridViewCheckBoxCell = (TryCast(row.Cells("chk"), DataGridViewCheckBoxCell))
            checkBox.Value = headerCheckBox.Checked
        Next
        txtConID.Text = ""
    End Sub
    Private Sub CalculateNet()
        Dim i As Integer = 0
        Dim tmpNetTotal As Double = 0
        For i = 0 To dgvshow.Rows.Count - 1
            tmpNetTotal += 1
        Next
        lbltotal.Text = tmpNetTotal
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click

        RefreshListView()
    End Sub

    Private Sub dgvshow_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellDoubleClick


    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        RefreshListView()
    End Sub

    Private Sub dgvshow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvshow.CurrentRow.Index
        Dim isChk As Boolean = False
        'Reference the GridView Row.
        Dim row1 As DataGridViewRow = dgvshow.Rows(e.RowIndex)

        'เช็คถ้าไม่ได้เลือก CheckBox =false
        For index As Integer = 0 To dgvshow.Rows.Count - 1
            Dim cell As New DataGridViewCheckBoxCell
            If Convert.ToBoolean(dgvshow.Rows(e.RowIndex).Cells(0).EditedFormattedValue) = True Then
                cell = dgvshow.Rows(e.RowIndex).Cells(0)
            Else
                cell = dgvshow.Rows(index).Cells(0)
            End If
            If cell.Value = True Then
                cell.Value = True
            Else
                cell.Value = False
            End If

        Next

        Dim grid = DirectCast(sender, DataGridView)
        If e.ColumnIndex = -1 Then Exit Sub
        If Convert.ToBoolean(dgvshow.Rows(r).Cells(0).EditedFormattedValue) = True Then
            txtConID.Text = dgvshow.Rows(r).Cells(2).Value.ToString
        Else
            txtConID.Text = ""
        End If


        If TypeOf grid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn Then
            If grid.Columns(e.ColumnIndex).Name = "btn_Show" Then
                conID = dgvshow.Rows(r).Cells(2).Value.ToString
                ListView()
                'FrmShowLetterout.Show()
                PanelShowDetail.Visible = True
            End If
        End If
        ''**************************************
        'Check to ensure that the row CheckBox Is clicked.
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then
            'Loop to verify whether all row CheckBoxes are checked or not.
            Dim isChecked As Boolean = True
            For Each row As DataGridViewRow In dgvshow.Rows
                If Convert.ToBoolean(row.Cells("chk").EditedFormattedValue) = False Then
                    isChecked = False
                    Exit For
                End If
            Next
            headerCheckBox.Checked = isChecked
        End If
        ''***************************************
        ''Check to ensure that the row CheckBox is clicked.
        'If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then

        '    'Reference the GridView Row.
        '    Dim row As DataGridViewRow = dgvshow.Rows(e.RowIndex)

        '    'Set the CheckBox selection.
        '    row.Cells("chk").Value = Convert.ToBoolean(row.Cells("chk").EditedFormattedValue)
        '    'If CheckBox is checked, display Message Box.
        '    If Convert.ToBoolean(row.Cells("chk").Value) Then
        '        If MessageBox.Show("คุณต้องการ ยืนยันรายการ ใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
        '            cSql = " update pLegalContract set"
        '            cSql &= " ConStatus = 'L',"
        '            cSql &= " Court = '20',"
        '            cSql &= " SubStatus = '1'"
        '            cSql &= " WHERE ConID ='" & txtConID.Text & "'"
        '            cErrMsg = modCommon.GetExecuteNonQuery(cSql)

        '            cSql = "select * from  pLegalControl  where  ConID ='" & txtConID.Text & "' and Court='20' and Status='1' "
        '            dt1 = modCommon.GetExecuteDataTable1(cSql)
        '            If dt1.Rows.Count = 0 Then
        '                cSql = "Insert into pLegalControl (ConID,Status,Court,StatusDate,PrevStatus,NextStatus,Remarks,CreateUser,CreateDate)"
        '                cSql &= "  values ("
        '                cSql &= "'" & Trim(txtConID.Text) & "',"
        '                cSql &= "'" & Trim("1") & "',"
        '                cSql &= "'" & Trim("20") & "',"
        '                cSql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
        '                cSql &= "'" & Trim(dgvshow.Rows(r).Cells(5).Value.ToString) & "',"
        '                cSql &= "'" & Trim(1) & "',"
        '                cSql &= "'" & Trim("") & "',"
        '                cSql &= "'" & Trim(cUserID) & "',"
        '                cSql &= "'" & Trim(GetSaveDate()) & "'"
        '                cSql &= ")"
        '            Else
        '                cSql = " update pLegalControl set"
        '                cSql &= " Status = '" & 1 & "',"
        '                cSql &= " Court= '" & Trim("20") & "',"
        '                cSql &= "StatusDate = '" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
        '                cSql &= "PrevStatus = '" & Trim(dgvshow.Rows(r).Cells(5).Value.ToString) & "',"
        '                cSql &= "NextStatus = '" & Trim(1) & "',"
        '                cSql &= "Remarks = '" & Trim("") & "',"
        '                cSql &= "UpdateUser='" & Trim(cUserID) & "',"
        '                cSql &= "UpdateDate='" & Trim(GetSaveDate()) & "'"
        '                cSql &= " WHERE ConID='" & Trim(txtConID.Text) & "'"
        '            End If
        '            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        '            dt1.Dispose()
        '            txtConID.Text = ""
        '            btnReset_Click(Nothing, Nothing)
        '        Else
        '            Exit Sub
        '        End If

        '    End If
        'End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        PanelShowDetail.Visible = False
    End Sub
    Private Sub ListView()

        cSql = " SELECT  OutstandingBalance ,InterestRate,AccruedInterest,PeriodCost,OverdueDays"
        cSql &= " ,CONVERT(VARCHAR(20), DATEADD(yyyy,+543,CONVERT(VARCHAR(20),LastPayDate)), 103) as LastPayDate "
        cSql &= " FROM pLoanBalance "
        cSql &= " where  ConID ='" & Trim(conID) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgv.DataSource = dt1
        modifys()
        dt1.Dispose()

    End Sub
    Sub modifys()
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(0).HeaderText = "ยอดค้างชำระ"
        dgv.Columns(0).Width = 120
        dgv.Columns(0).DefaultCellStyle.Format = "N2"
        dgv.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(1).HeaderText = "อัตราดอกเบี้ย"
        dgv.Columns(1).Width = 120
        dgv.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(2).HeaderText = "ดอกเบี้ยค้างชำระ"
        dgv.Columns(2).Width = 130
        dgv.Columns(2).DefaultCellStyle.Format = "N2"
        dgv.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(3).HeaderText = "จำนวนงวดที่ค้าง"
        dgv.Columns(3).Width = 125
        dgv.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(4).HeaderText = "จำนวนวันที่ค้าง"
        dgv.Columns(4).Width = 120
        dgv.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(5).HeaderText = "วันที่ชำระครั้งสุดท้าย"
        dgv.Columns(5).Width = 145
        dgv.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim isChk As Boolean = False
        For i = 0 To dgvshow.RowCount - 1
            If Convert.ToBoolean(dgvshow.Rows(i).Cells("chk").Value) = True Then
                isChk = True
                Exit For
            End If
        Next
        If isChk = False Then
            MsgBox("กรุณาเลือกรายการ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MessageBox.Show("คุณต้องการ ยืนยันรายการ ใช่หรือไม่", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            Dim Acourt As String = ""
            Dim Status As String = ""
            For Each row As DataGridViewRow In dgvshow.Rows
                If Convert.ToBoolean(row.Cells("chk").EditedFormattedValue) = True Then
                    conID = row.Cells(2).Value.ToString
                    Status = row.Cells(7).Value.ToString
                    cSql = " update pLegalContract set"
                    cSql &= " ConStatus = 'L',"
                    If Trim(row.Cells(7).Value.ToString) = "31" Or Trim(row.Cells(7).Value.ToString) = "21" Or
                        Trim(row.Cells(7).Value.ToString) = "33" Or Trim(row.Cells(7).Value.ToString) = "34" Then
                        cSql &= " Court = '30',"
                        Acourt = "30"
                    ElseIf Trim(row.Cells(7).Value.ToString) = "6" Or Trim(row.Cells(7).Value.ToString) = "7" Or
                        Trim(row.Cells(7).Value.ToString) = "32" Then
                        cSql &= " Court = '20',"
                        Acourt = "20"
                    ElseIf Trim(row.Cells(7).Value.ToString) = "5" Then
                        cSql &= " Court = '50',"
                        Acourt = "50"
                        Status = Status
                    ElseIf Trim(row.Cells(7).Value.ToString) = "12" Then
                        cSql &= " Court = '60',"
                        Acourt = "60"
                        Status = "13"

                    End If
                    cSql &= " SubStatus = '" & Status & "',"
                    cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                    cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                    cSql &= " WHERE ConID ='" & txtConID.Text & "'"
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                    cSql = "select * from  pLegalControl  where  ConID ='" & conID & "' and Court='" & Acourt & "' and Status='" & Status & "' "
                    dt1 = modCommon.GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count = 0 Then
                        cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,Remarks,CurrentRespon, Assignment,CreateUser,CreateDate)"
                        cSql &= "  values ("
                        cSql &= "'" & Trim(conID) & "',"
                        cSql &= "'" & Trim(Status) & "',"
                        If Trim(row.Cells(7).Value.ToString) = "31" Or Trim(row.Cells(7).Value.ToString) = "21" Or
                        Trim(row.Cells(7).Value.ToString) = "33" Or Trim(row.Cells(7).Value.ToString) = "34" Then
                            cSql &= "'" & Trim("30") & "',"
                            Acourt = "30"
                        ElseIf Trim(row.Cells(7).Value.ToString) = "6" Or Trim(row.Cells(7).Value.ToString) = "7" Or
                        Trim(row.Cells(7).Value.ToString) = "32" Then
                            cSql &= "'" & Trim("20") & "',"
                            Acourt = "20"
                        ElseIf Trim(row.Cells(7).Value.ToString) = "5" Then
                            cSql &= "'" & Trim("50") & "',"
                            Acourt = "50"
                            Status = "5"
                        ElseIf Trim(row.Cells(7).Value.ToString) = "12" Then
                            cSql &= "'" & Trim("60") & "',"
                            Acourt = "60"
                            Status = "13"

                        End If
                        cSql &= "'" & GenidControl(Trim(txtConID.Text)) & "',"
                        cSql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
                        cSql &= "'" & Trim(row.Cells(7).Value.ToString) & "',"
                        cSql &= "'" & Trim(Status) & "',"
                        cSql &= "'" & Trim("") & "',"
                        cSql &= "'" & Trim(cUserID) & "',"
                        cSql &= "'" & Trim(cUserID) & "',"
                        cSql &= "'" & Trim(cUserID) & "',"
                        cSql &= "'" & Trim(GetSaveDate()) & "'"
                        cSql &= ")"
                    Else
                        cSql = " update pLegalControl set "
                        cSql &= " Status = '" & Status & "',"
                        If Trim(row.Cells(7).Value.ToString) = "31" Or Trim(row.Cells(7).Value.ToString) = "21" Or
                            Trim(row.Cells(7).Value.ToString) = "33" Or Trim(row.Cells(7).Value.ToString) = "34" Then
                            cSql &= " Court= '" & Trim("30") & "',"
                            Acourt = "30"
                        ElseIf Trim(row.Cells(7).Value.ToString) = "6" Or Trim(row.Cells(7).Value.ToString) = "7" Or
                        Trim(row.Cells(7).Value.ToString) = "32" Then
                            cSql &= " Court= '" & Trim("20") & "',"
                            Acourt = "20"
                        ElseIf Trim(row.Cells(7).Value.ToString) = "5" Then
                            cSql &= " Court = '50',"
                            Acourt = "50"
                            Status = "5"
                        ElseIf Trim(row.Cells(7).Value.ToString) = "12" Then
                            cSql &= " Court = '60',"
                            Acourt = "60"
                            Status = "13"

                        End If
                        'cSql &= " ConSeq='" & GenidControl(Trim(txtConID.Text)) & "',"
                        cSql &= " StatusDate = '" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
                        cSql &= " PrevStatus = '" & Trim(row.Cells(7).Value.ToString) & "',"
                        cSql &= " NextStatus = '" & Trim(Status) & "',"
                        cSql &= " Remarks = '" & Trim("") & "',"
                        cSql &= " CurrentRespon = '" & Trim(cUserID) & "',"
                        cSql &= " Assignment = '" & Trim(cUserID) & "',"
                        cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                        cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                        cSql &= " WHERE ConID='" & Trim(conID) & "' and ConID ='" & conID & "' and Court='" & Acourt & "' and Status='" & Status & "'"
                    End If
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    dt1.Dispose()
                    txtConID.Text = ""
                    btnReset_Click(Nothing, Nothing)

                End If
            Next
        Else
            Exit Sub
        End If


        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            txtConID.Text = ""
            btnReset_Click(Nothing, Nothing)
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If
    End Sub
End Class