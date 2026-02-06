Public Class FrmLetterOut
    Public conID As String = ""
    Dim drag As Boolean
    Dim mousex As Integer
    Dim mousey As Integer
    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub

    Private Sub FrmLetterOut_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        Me.dgvshow.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvshow.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgv.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnclose.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnReset.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnsearch.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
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

    Public Sub RefreshListView()
        dgvshow.DataSource = Nothing
        dgvshow.Refresh()
        dgvshow.Columns.Clear()

        cSql = " SELECT  a.ConID,--ISNULL(c.Cust_Title,'') + ' ' +  ISNULL(c.Cust_Name,'') + ' ' + ISNULL(c.Cust_LastName,'') AS Custname
                (CASE 
                     WHEN c.Cust_Title = 'บจก.' THEN 'บริษัท'
                     WHEN c.Cust_Title = 'บมจ.' THEN 'บริษัท'
                     ELSE ISNULL(c.Cust_Title, '')
                 END)
                 + ' ' + ISNULL(c.Cust_Name, '') + ' ' + ISNULL(c.Cust_LastName, '') 
                 + ' ' +
                 (CASE
                     WHEN c.Cust_Title = 'บจก.' THEN 'จำกัด'  
                     WHEN c.Cust_Title = 'บมจ.' THEN 'จำกัด มหาชน '
                    --WHEN c.Cust_Title IN ('บจก.', 'บมจ.')
                    --     AND c.Cust_LastName NOT LIKE '%จำกัด%'
                    --     AND c.Cust_Name NOT LIKE '%จำกัด%'
                    --    THEN ' จำกัด'
                    ELSE ''
                 END) AS CustName
                ,LoanBalance,'',l.LetStatus"
        cSql &= "  ,CASE WHEN isnull(l.LetStatus,'W')='D' and SUBSTRING(a.ConID,1,2)='HP' THEN 'แจ้งขนย้าย' 
                     WHEN isnull(l.LetStatus,'W')='W' and isnull(l.LetSeq,'') <> '' THEN 'จดหมายแจ้งเตือน '+ isnull(l.LetSeq,'') 
                      WHEN isnull(l.LetStatus,'W')='W' and isnull(l.LetSeq,'') = '' THEN 'รอออกหนังสือเตือน '
                     WHEN isnull(l.LetStatus,'W')='C' THEN 'บอกเลิกสัญญา' 
                     WHEN isnull(l.LetStatus,'W')='M' THEN 'ไกล่เกลี่ยก่อนฟ้อง' 
                     WHEN isnull(l.LetStatus,'W')='D' THEN 'แจ้งแก้ไขหนี้'
                     WHEN isnull(l.LetStatus,'W')='M' THEN 'ไกล่เกลี่ยก่อนฟ้อง'
                     else ''  END seq"
        'cSql &= " , case l.LetSeq when '1' then 'จดหมายแจ้งเตือน 1' when '2' then 'แจ้งแก้ไขหนี้' when '3' then 'บอกเลิกสัญญา' end seq"
        cSql &= " , CONVERT(VARCHAR(10), DATEADD(yyyy,+543,l.LetTranDate), 103) as  Trandate, u.UserName,a.SubStatus,Cust_Code"
        cSql &= " FROM pLoanBalance AS a LEFT OUTER JOIN pCollectionletters AS l ON a.ConID = l.ConId "
        cSql &= " LEFT OUTER JOIN View_Customer AS c ON a.ConCIFNo = c.Cust_Code"
        cSql &= " LEFT OUTER JOIN mUser AS u  ON u.UserID = l.CreateUser"
        cSql &= " where a.ConStatus='Z' and a.SubStatus='F' and not a.ConID =''  and not isnull(a.LegalStatus,0) in ('','E','I') "
        cSql &= " AND (
                  ISNULL(l.LetStatus,'W') NOT IN ('I','M')
                    AND NOT (
                        SUBSTRING(a.ConID,1,1) IN ('H','R')
                        AND ISNULL(l.LetStatus,'W') = 'C'
                    )
                )"
        'And isnull(l.LetStatus ,'W') not in ('I','M') "
        cSql &= " and a.AppvStatus='A' "
        'If Trim(cbostatus.SelectedValue) <> "" Then
        '    cSql &= " and a.Substatus = '" & cbostatus.SelectedValue & "' "
        'End If
        If txtConID.Text <> "" Then
            cSql &= " and a.ConID LIKE '%" & txtConID.Text & "%'  "
        End If
        cSql &= " ORDER BY  a.ConID "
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

        Dim btn As New DataGridViewButtonColumn()
        btn.HeaderText = "ค้างชำระ"
        btn.Text = "แสดง"
        btn.Name = "btn_Show"
        btn.UseColumnTextForButtonValue = True
        dgvshow.Columns.Insert(3, btn)

        dt1.Dispose()
        CalculateNet()

    End Sub
    Sub modifyList()
        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).HeaderText = "สัญญาเลขที่"
        dgvshow.Columns(0).Width = 110
        dgvshow.Columns(1).HeaderText = "ชื่อลูกหนี้"
        dgvshow.Columns(1).Width = 250
        dgvshow.Columns(2).HeaderText = "ยอดเงินต้นที่เหลือ"
        dgvshow.Columns(2).Width = 130
        dgvshow.Columns(2).DefaultCellStyle.Format = "N2"
        dgvshow.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvshow.Columns(3).HeaderText = "ค้างชำระ"
        dgvshow.Columns(3).Width = 120
        dgvshow.Columns(3).Visible = False
        dgvshow.Columns(4).HeaderText = "สถานะ"
        dgvshow.Columns(4).Width = 120
        dgvshow.Columns(4).Visible = False
        dgvshow.Columns(5).HeaderText = "สถานะ"
        dgvshow.Columns(5).Width = 130
        dgvshow.Columns(6).HeaderText = "วันที่ดำเนินการ"
        dgvshow.Columns(6).Width = 120
        dgvshow.Columns(7).HeaderText = "ผู้ดำเนินการ"
        dgvshow.Columns(7).Width = 200
        dgvshow.Columns(8).Visible = False
        dgvshow.Columns(9).Visible = False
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
        'If LblMenu.Text = "ออกหนังสือแจ้งเตือน" Then

        'Else
        '    Dim frm As New frmOutLetter
        '    frm.LblMenu.Text = "แจ้งแก้ไขหนี้"
        '    frm.btnPrintLetter.Visible = False
        '    frm.lblletter.Visible = False
        '    frm.ddlType.Visible = False
        '    frm.txtConID.Text = dgvshow.Rows(e.RowIndex).Cells(0).Value
        '    OpenChildForms(frm)
        'End If
        Dim frm As New frmOutLetter
        frm.LblMenu.Text = "ออกหนังสือแจ้งเตือน - แจ้งแก้ไขหนี้ - บอกเลิกสัญญา"
        frm.txtConID.Text = dgvshow.Rows(e.RowIndex).Cells(0).Value
        frm.custid = dgvshow.Rows(e.RowIndex).Cells(10).Value
        frm.SubStatus = dgvshow.Rows(e.RowIndex).Cells(9).Value
        frm.personal1 = dgvshow.Rows(e.RowIndex).Cells(1).Value
        If chkDBNull(dgvshow.Rows(e.RowIndex).Cells(5).Value) = "W" Then
            frm.Letstat = "W"
            'frm.lblletter.Visible = False
            'frm.ddlType.Visible = False
            'frm.btnPrintLetter.Enabled = True
            'frm.btnDebt.Enabled = False
            'frm.btnCancel.Enabled = False
            'frm.btnsendmail.Enabled = False

        ElseIf chkDBNull(dgvshow.Rows(e.RowIndex).Cells(5).Value) = "D" Then
            frm.Letstat = "D"
            'frm.ChkSendDebt.Enabled = False
            'frm.lblletter.Visible = True
            'frm.ddlType.Visible = True
            'frm.btnPrintLetter.Enabled = False
            'frm.btnDebt.Enabled = True
            'frm.btnCancel.Enabled = False
            ''frm.PanelBank.Visible = False
            'frm.btnsendmail.Enabled = False

        ElseIf chkDBNull(dgvshow.Rows(e.RowIndex).Cells(5).Value) = "C" Then
            frm.Letstat = "C"
            'frm.ChkSendDebt.Enabled = False
            'frm.lblletter.Visible = True
            'frm.ddlType.Visible = True
            'frm.btnPrintLetter.Enabled = False
            'frm.btnDebt.Enabled = False
            'frm.btnCancel.Enabled = True
            ''frm.PanelBank.Visible = False
            'frm.btnsendmail.Enabled = True
        Else
            frm.Letstat = "W"
            'frm.lblletter.Visible = False
            'frm.ddlType.Visible = False
            'frm.btnPrintLetter.Enabled = True
            'frm.btnDebt.Enabled = False
            'frm.btnCancel.Enabled = False
            'frm.btnsendmail.Enabled = False
        End If

        OpenChildForms(frm)

        btnclose_Click(Nothing, Nothing)
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        RefreshListView()
    End Sub

    Private Sub dgvshow_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellClick
        If e.RowIndex = -1 Then Exit Sub
        Dim r As Integer = dgvshow.CurrentRow.Index
        'If dgvshow.Columns(e.ColumnIndex).Name = "ค้างชำระ" Then

        'End If

        Dim grid = DirectCast(sender, DataGridView)
        If e.ColumnIndex = -1 Then Exit Sub
        'If e.ColumnIndex = 6 Then

        'End If
        If TypeOf grid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn Then
            If grid.Columns(e.ColumnIndex).Name = "btn_Show" Then
                conID = dgvshow.Rows(r).Cells(0).Value.ToString
                ListView()
                'FrmShowLetterout.Show()
                PanelShowDetail.Visible = True
            End If
        End If

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        PanelShowDetail.Visible = False
    End Sub
    Private Sub ListView()

        cSql = " SELECT  OutstandingBalance ,AccruedInterest,InterestRate,PeriodCost,OverdueDays"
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
        dgv.Columns(0).HeaderText = "เงินต้นค้างชำระ"
        dgv.Columns(0).Width = 120
        dgv.Columns(0).DefaultCellStyle.Format = "N2"
        dgv.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(1).HeaderText = "ดอกเบี้ยค้างชำระ"
        dgv.Columns(1).Width = 130
        dgv.Columns(1).DefaultCellStyle.Format = "N2"
        dgv.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(2).HeaderText = "อัตราดอกเบี้ย/ต่อปี(%)"
        dgv.Columns(2).Width = 155
        'dgv.Columns(2).DefaultCellStyle.Format = "N2"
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

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find CIFContract"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtConID.Text = frm.ConID
            RefreshListView()
        End If
    End Sub


    'Private Sub PanelMove_MouseDown(sender As Object, e As MouseEventArgs) Handles PanelMove.MouseDown
    '    drag = True
    '    mousex = Cursor.Position.X - Me.Left
    '    mousey = Cursor.Position.X - Me.Top

    'End Sub

    'Private Sub PanelMove_MouseMove(sender As Object, e As MouseEventArgs) Handles PanelMove.MouseMove
    '    If drag Then
    '        Me.Left = Cursor.Position.X - mousex
    '        Me.Top = Cursor.Position.Y - mousey
    '    End If
    'End Sub

    'Private Sub PanelMove_MouseUp(sender As Object, e As MouseEventArgs) Handles PanelMove.MouseUp
    '    drag = False
    'End Sub


End Class