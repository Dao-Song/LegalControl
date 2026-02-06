Imports System.Data.OleDb
Imports System.Xml
Imports System.IO
Public Class FrmCheckLoan
    Public SubLetter As String = ""
    Dim DefaultDate As String = ""
    Dim cRecalDate As String = ""
    Dim cToDate As String = ""
    Public AddCon As String = ""
    Dim GetfileName As String
    Public conid As String = ""
    Dim Docp As String = cPathDoc & "\Legal\Documents"
    Dim fTH As New Font(pfTH.Families(0), 14, FontStyle.Bold)
    Dim fAn As New Font(pfTH.Families(0), 16, FontStyle.Bold)

    Private Sub FrmCheckLoan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        DatePickerYear(dtpSDate)
        DatePickerYear(dtpLastPayDate)
        lblMLR.Visible = False
        AddCon = "NEW"
        updatestatus()
        RefreshListView()
        showCase()

    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgv, New Font(pfTH.Families(0), 13, FontStyle.Bold))

        Me.LblMenu.Font = fAn
        Me.btnCal.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.lbltotal.Font = New Font(pfTH.Families(0), 16, FontStyle.Bold)
        Me.dgv.DefaultCellStyle.Font = fTH
        Me.dgv.ColumnHeadersDefaultCellStyle.Font = fTH
        Me.dgv.RowsDefaultCellStyle.Font = fTH
        Me.dgv.RowHeadersDefaultCellStyle.Font = fTH
        Me.dgv.Font = fTH
        Me.dgv.ColumnHeadersHeight = 28
        Me.ChkNew.Font = New Font(pfTH.Families(0), 16, FontStyle.Bold)
        Me.ChkLaw.Font = New Font(pfTH.Families(0), 16, FontStyle.Bold)
        Me.lblCase.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.lblReceive.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.lbldetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtDetail.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.cboCase.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.txtReceive.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)

    End Sub
    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearText()
        updatestatus()
        RefreshListView()
        btnsave.Enabled = True
    End Sub
    Private Sub showCase()
        cSql = "select  CaseID,CaseDesc"
        cSql &= " from mLawGroupCase ORDER BY CaseID"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim row As DataRow = dt1.NewRow()
        row(0) = ""
        row(1) = ""
        dt1.Rows.InsertAt(row, 0)
        cboCase.DataSource = dt1
        cboCase.ValueMember = "CaseID"
        cboCase.DisplayMember = "CaseDesc"
        cboCase.SelectedIndex = 0
        ResizeComboBoxDropDownWidth(cboCase)
    End Sub
    Private Sub ResizeComboBoxDropDownWidth(cbo As ComboBox)
        Dim maxWidth As Integer = cbo.DropDownWidth
        Dim g As Graphics = cbo.CreateGraphics()
        Dim font As Font = cbo.Font

        For Each item As Object In cbo.Items
            Dim text As String = cbo.GetItemText(item)
            Dim textWidth As Integer = CInt(g.MeasureString(text, font).Width)
            If textWidth > maxWidth Then
                maxWidth = textWidth
            End If
        Next

        cbo.DropDownWidth = maxWidth + 30 ' เพิ่มเผื่อ padding นิดหน่อย
        g.Dispose()
    End Sub
    Private Sub ClearText()
        AddCon = "NEW"
        lblMLR.Visible = False
        txtConID.Text = ""
        txtCIFNo.Text = ""
        txtCustName.Text = ""
        dtpSDate.Text = Now
        dtpLastPayDate.Text = Now
        txtloanamount.Text = ""
        txtloanbalance.Text = ""
        txtpreiodamount.Text = ""
        txtloanmonth.Text = ""
        txtOutBalance.Text = ""
        txtInterestrate.Text = ""
        txtAccInterest.Text = ""
        txtPeriodCost.Text = ""
        txtOverdueDays.Text = ""
        txtdefaultInterest.Text = ""
        txtSumOutInst.Text = ""
        ChkLaw.Checked = False
        ChkNew.Checked = False

    End Sub
    Private Sub RefreshListView()
        'lvData.Items.Clear()
        CalculateNet()
        cSql = "SELECT 
                ConID, --สัญญาเลขที่
                DateTran, --วันที่อัพเดท
                ConCIFNo, --รหัสลูกค้า
                CustName, --ชื่อลูกค้า
                ConStatus, --สถานะคดี
                LoanMonth, --จำนวนงวดตามสัญญา
                PeriodCost, --จำนวนงวดที่ค้างชำระ
                OutstandingBalance, --ยอดเงินต้นค้างชำระ
                AccruedInterest, --ดอกเบี้ยค้างชำระ
                OutstandingBalance + AccruedInterest, --ดอกเบี้ยยอดค้างชำระรวม
                PeriodAmount, --เงินที่ชำระต่องวด
                LoanBalance, --ยอดเงินต้นที่เหลือ
                LoanAmount, --ยอดเงินตามสัญญา 
                InterestRate, --อัตราดอกเบี้ย             
                OverdueDays, --จำนวนวันที่ค้างชำระ
                PayDate, --วันที่ชำระครั้งสุดท้าย
                LegalStatus, --สถานะกฎหมาย
                DefaultInterest,--ดอกเบี้ยผิดนัด 
                UpdateDate, --วันที่อัพเดทล่าสุด
                Court, --ประเภทศาล
                tranDate --วันที่ทำรายการ
                FROM 
                View_pLoanBalance 
                " 'court asc,ConStatus  " 'LegalStatus,UpdateDate,DateTran desc" '

        If txtConID.Text <> "" Then
            cSql += " WHERE ConID ='" & txtConID.Text.Trim & "'"
        End If
        If txtCIFNo.Text <> "" Then
            If txtConID.Text <> "" Then
                cSql += " AND ConCIFNo ='" & txtCIFNo.Text.Trim & "'"
            Else
                cSql += " WHERE ConCIFNo ='" & txtCIFNo.Text.Trim & "'"
            End If
        End If

        cSql += " ORDER BY  tranDate DESC,ConID"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgv.DataSource = dt1
        CalculateNet()
        modify()
        dt1.Dispose()

    End Sub
    Sub modify()

        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        dgv.Columns(0).HeaderText = "สัญญาเลขที่"
        dgv.Columns(0).Width = 120
        dgv.Columns(0).Frozen = True

        dgv.Columns(1).HeaderText = "วันที่อัพเดท"
        dgv.Columns(1).Width = 120

        dgv.Columns(2).HeaderText = "รหัสลูกค้า"
        dgv.Columns(2).Width = 90
        dgv.Columns(2).Visible = False

        dgv.Columns(3).HeaderText = "ชื่อลูกค้า"
        dgv.Columns(3).Width = 200

        dgv.Columns(4).HeaderText = "สถานะคดี"
        dgv.Columns(4).Width = 150

        dgv.Columns(5).HeaderText = "งวดตามสัญญา"
        dgv.Columns(5).Width = 120
        dgv.Columns(5).DefaultCellStyle.Format = "N0"
        dgv.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(6).HeaderText = "งวดที่ค้างชำระ"
        dgv.Columns(6).Width = 115
        dgv.Columns(6).DefaultCellStyle.Format = "N0"
        dgv.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(7).HeaderText = "ยอดเงินต้นค้าง"
        dgv.Columns(7).Width = 115
        dgv.Columns(7).DefaultCellStyle.Format = "N2"
        dgv.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(8).HeaderText = "ดอกเบี้ยค้าง"
        dgv.Columns(8).Width = 130
        dgv.Columns(8).DefaultCellStyle.Format = "N2"
        dgv.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(9).HeaderText = "ยอดค้างรวม"
        dgv.Columns(9).Width = 130
        dgv.Columns(9).DefaultCellStyle.Format = "N2"
        dgv.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(10).HeaderText = "เงินชำระต่องวด"
        dgv.Columns(10).Width = 130
        dgv.Columns(10).DefaultCellStyle.Format = "N2"
        dgv.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(11).HeaderText = "ยอดเงินต้นที่เหลือ"
        dgv.Columns(11).Width = 130
        dgv.Columns(11).DefaultCellStyle.Format = "N2"
        dgv.Columns(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(12).HeaderText = "ยอดเงินตามสัญญา"
        dgv.Columns(12).Width = 135
        dgv.Columns(12).DefaultCellStyle.Format = "N2"
        dgv.Columns(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(13).HeaderText = "อัตราดอกเบี้ย"
        dgv.Columns(13).Width = 115
        dgv.Columns(13).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(14).HeaderText = "วันที่ค้างชำระ"
        dgv.Columns(14).Width = 115
        dgv.Columns(14).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        dgv.Columns(15).HeaderText = "วันที่ชำระล่าสุด"
        dgv.Columns(15).Width = 140


        dgv.Columns(16).HeaderText = "สถานะกฎหมาย"
        dgv.Columns(16).Width = 120
        dgv.Columns(16).Visible = False

        dgv.Columns(17).HeaderText = "ดอกเบี้ยผิดนัด"
        dgv.Columns(17).Width = 130
        dgv.Columns(17).DefaultCellStyle.Format = "N2"
        dgv.Columns(17).Visible = False

        dgv.Columns(18).HeaderText = "อัพเดทล่าสุด"
        dgv.Columns(18).Width = 130
        dgv.Columns(18).Visible = False

        dgv.Columns(19).HeaderText = "ศาล"
        dgv.Columns(19).Width = 120
        dgv.Columns(19).Visible = False

        dgv.Columns(20).HeaderText = "วันที่ทำรายการ"
        dgv.Columns(20).Width = 130
        dgv.Columns(20).Visible = False

    End Sub
    Private Sub dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim r As Integer = dgv.CurrentRow.Index
        AddCon = "EDIT"

        txtConID.Text = dgv.Rows(r).Cells(0).Value.ToString
        dtpSDate.Value = ConvertBuddhistToGregorian(dgv.Rows(r).Cells(1).Value.ToString)

        txtCIFNo.Text = dgv.Rows(r).Cells(2).Value.ToString
        txtCustName.Text = dgv.Rows(r).Cells(3).Value.ToString

        'txtConStatus.Text = dgv.Rows(r).Cells(4).Value.ToString

        txtloanmonth.Text = ChkNumber(dgv.Rows(r).Cells(5).Value.ToString).ToString("#,##0")
        txtPeriodCost.Text = ChkNumber(dgv.Rows(r).Cells(6).Value.ToString).ToString("#,##0")

        txtOutBalance.Text = ChkNumber(dgv.Rows(r).Cells(7).Value.ToString).ToString("#,##0.00")
        txtAccInterest.Text = ChkNumber(dgv.Rows(r).Cells(8).Value.ToString).ToString("#,##0.00")

        txtSumOutInst.Text = ChkNumber(dgv.Rows(r).Cells(9).Value.ToString).ToString("#,##0.00")

        txtpreiodamount.Text = ChkNumber(dgv.Rows(r).Cells(10).Value.ToString).ToString("#,##0.00")

        txtloanbalance.Text = ChkNumber(dgv.Rows(r).Cells(11).Value.ToString).ToString("#,##0.00")
        txtloanamount.Text = ChkNumber(dgv.Rows(r).Cells(12).Value.ToString).ToString("#,##0.00")

        ' อัตราดอกเบี้ย
        Dim rt As String = chkDBNull(dgv.Rows(r).Cells(13).Value.ToString)
        If CheckNumeric(rt) Then
            txtInterestrate.Text = ChkNumber(rt).ToString("#,##")
        Else
            txtInterestrate.Text = rt
        End If

        txtOverdueDays.Text = ChkNumber(dgv.Rows(r).Cells(14).Value.ToString)

        dtpLastPayDate.Value = ConvertBuddhistToGregorian(dgv.Rows(r).Cells(15).Value.ToString)

        'txtLegalStatus.Text = dgv.Rows(r).Cells(16).Value.ToString
        txtdefaultInterest.Text = ChkNumber(dgv.Rows(r).Cells(17).Value.ToString).ToString("#,##0.00")

        'txtUpdateDate.Text = dgv.Rows(r).Cells(18).Value.ToString
        'txtCourt.Text = dgv.Rows(r).Cells(19).Value.ToString
        'txtTranDate.Text = dgv.Rows(r).Cells(20).Value.ToString


        '=========================
        ' โหลดข้อมูล MLR ถ้ามี
        '=========================
        Dim SAppID As String = ""
        cSql = "SELECT AppID FROM pAppContract WHERE ConID='" & txtConID.Text.Trim & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)

        If dt2.Rows.Count > 0 Then
            SAppID = dt2.Rows(0).Item("AppID")

            cSql = "SELECT * FROM pAppInterestRate WHERE AppID='" & SAppID & "' ORDER BY SeqNo"
            dt2 = modCommon.GetExecuteDataTable1(cSql)

            If dt2.Rows.Count > 0 Then
                If chkDBNull(dt2.Rows(0).Item("RateType")) = "MLR" Then
                    lblMLR.Visible = True
                    Dim sp As Double = dt2.Rows(0).Item("Spread")

                    If sp < 0 Then
                        lblMLR.Text = "MLR - " & sp
                    ElseIf sp > 0 Then
                        lblMLR.Text = "MLR + " & sp
                    Else
                        lblMLR.Text = "MLR"
                    End If
                Else
                    lblMLR.Visible = False
                    lblMLR.Text = ""
                End If
            End If
        End If

    End Sub


    Private Sub CalculateNet()
        Dim i As Integer = 0
        Dim tmpNetTotal As Double = 0
        For i = 0 To dgv.Rows.Count - 1
            ''dgvshow.Rows(i).Cells(0).Value = i + 1
            tmpNetTotal += 1
        Next
        lbltotal.Text = "   รวมทั้งหมด " & tmpNetTotal.ToString("#,##0") & " รายการ"
        lbltotal.ForeColor = Color.Red
    End Sub
    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        ClearText()
        Dim frm As New frmFindData
        frm.GroupID = "Find CIFContract"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtCIFNo.Text = frm.FindId
            txtCustName.Text = frm.FindName
            txtConID.Text = frm.ConID
            ShowContract(txtConID.Text)
            'Genout()
        End If
    End Sub

    Public Sub updatestatus()

        cSql = "update  b set b.LegalStatus='A',b.SubStatus=x.LegalLetter
                FROM  pLoanBalance b inner join
                (SELECT  * FROM pAppContract AS a 
                 WHERE   (a.ConStatus IN ('Z')) AND (a.LegalLetter IN ('L', 'F')) 
                 and a.ConID  in (SELECT ConID FROM  pLoanBalance where LegalStatus='R'))x on b.ConID = x.ConID "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

        cSql = " update  b set b. LetStatus='W'
            FROM  pCollectionletters b inner join
            (SELECT  * FROM pAppContract AS a 
             WHERE   (a.ConStatus IN ('Z')) AND (a.LegalLetter IN ('L', 'F')) 
             and a.ConID  in (SELECT ConID FROM  pCollectionletters where LetStatus='R'))x on b.ConID = x.ConID "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
    End Sub
    Private Sub txtOverdueDays_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtpreiodamount.KeyPress, txtPeriodCost.KeyPress,
        txtOverdueDays.KeyPress, txtOutBalance.KeyPress, txtloanmonth.KeyPress, txtloanbalance.KeyPress, txtloanamount.KeyPress, txtAccInterest.KeyPress
        ', txtInterestrate.KeyPress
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

    Private Sub btnsave_KeyDown(sender As Object, e As KeyEventArgs) Handles btnsave.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
            txtConID.Focus()
            'btnsave_Click(Nothing, Nothing)
        End If
    End Sub
    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Trim(txtConID.Text) = "" Then
            MsgBox("กรุณากรอก เลขที่สัญญา", MsgBoxStyle.Information)
            txtConID.Focus()
            Exit Sub
        End If
        If Trim(txtCIFNo.Text) = "" Then
            MsgBox("กรุณาเลือก รหัสลูกค้า", MsgBoxStyle.Information)
            txtCIFNo.Focus()
            Exit Sub
        End If
        If Trim(dtpSDate.Text.Replace("/", "")) <> "" Then
            If chk_Date(dtpSDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่ส่งฟ้อง อีกครั้ง", MsgBoxStyle.Information)
                dtpSDate.Focus()
                Exit Sub
            End If
        Else
            MsgBox("กรุณากรอก วันที่ส่งฟ้อง อีกครั้ง", MsgBoxStyle.Information)
            dtpSDate.Focus()
            Exit Sub
        End If
        If Trim(dtpLastPayDate.Text.Replace("/", "")) <> "" Then
            If chk_Date(dtpLastPayDate.Text) = 1 Then
                MsgBox("กรุณาตรวจสอบ วันที่ชำระครั้งสุดท้าย อีกครั้ง", MsgBoxStyle.Information)
                dtpLastPayDate.Focus()
                Exit Sub
            End If
        Else
            MsgBox("กรุณากรอก วันที่ชำระครั้งสุดท้าย อีกครั้ง", MsgBoxStyle.Information)
            dtpLastPayDate.Focus()
            Exit Sub

        End If
        Dim InRest As String = ""
        If CheckNumeric(txtInterestrate.Text) = True Then
            InRest = Trim(ChkNumber(txtInterestrate.Text))
        Else
            InRest = txtInterestrate.Text.Trim
        End If


        If ChkNew.Checked = True Then
            cSql = "Select * from pLoanBalance Where ConID = '" & Trim(txtConID.Text) & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                cSql = " insert into pLoanBalance(ConID,DateTran,ConStatus,SubStatus,ConCIFNo,LoanAmount,LoanBalance,LoanMonth,PeriodAmount"
                cSql &= ",OutstandingBalance,InterestRate,AccruedInterest,PeriodCost,OverdueDays,DefaultInterest,LastPayDate
                        ,LegalStatus,AppvStatus,UpdateDate,CaseId,CaseReceive,CaseDetail)"
                cSql &= "values("
                cSql &= " '" & Trim(txtConID.Text) & "',"
                cSql &= " '" & Trim(SaveDateDBEng(dtpSDate.Text)) & "',"
                cSql &= " '" & Trim("Z") & "',"
                cSql &= " '" & Trim("F") & "',"
                'If Trim(SubLetter) = "F" Then
                '    cSql &= " '" & Trim("Z") & "',"
                '    cSql &= " '" & Trim("F") & "',"
                'Else
                '    cSql &= " '" & Trim("Z") & "',"
                '    cSql &= " '" & Trim("L") & "',"
                'End If
                cSql &= " '" & Trim(txtCIFNo.Text) & "',"
                cSql &= " '" & Trim(ChkNumber(txtloanamount.Text)) & "',"
                cSql &= " '" & Trim(ChkNumber(txtloanbalance.Text)) & "',"
                cSql &= " '" & Trim(ChkNumber(txtloanmonth.Text)) & "',"
                cSql &= " '" & Trim(ChkNumber(txtpreiodamount.Text)) & "',"
                cSql &= " '" & Trim(ChkNumber(txtOutBalance.Text)) & "',"
                cSql &= " '" & InRest & "',"
                cSql &= " '" & Trim(ChkNumber(txtAccInterest.Text)) & "',"
                cSql &= " '" & Trim(ChkNumber(txtPeriodCost.Text)) & "',"
                cSql &= " '" & Trim(ChkNumber(txtOverdueDays.Text)) & "',"
                cSql &= " '" & Trim(ChkNumber(txtdefaultInterest.Text)) & "',"
                cSql &= " '" & Trim(SaveDateDBEng(dtpLastPayDate.Text)) & "',"
                If Trim(SubLetter) = "F" Then
                    cSql &= " '" & Trim("F") & "',"
                Else
                    If AddCon = "EDIT" Then
                        cSql &= " '" & Trim("L") & "',"
                    Else
                        cSql &= " '" & Trim("A") & "',"
                    End If

                End If
                cSql &= " '" & Trim("A") & "',"
                cSql &= " '" & Trim(GetSaveDate()) & "',"
                cSql &= " '" & Trim(IIf(cboCase.SelectedIndex = 0, "", cboCase.SelectedValue)) & "',"
                cSql &= " '" & Trim(txtReceive.Text) & "',"
                cSql &= " '" & Trim(txtDetail.Text) & "'"
                cSql &= ")"
            Else
                cSql = "update pLoanBalance set"
                cSql &= " DateTran='" & Trim(SaveDateDBEng(dtpSDate.Text)) & "',"
                cSql &= " ConStatus='" & Trim("Z") & "',"
                cSql &= " SubStatus='" & Trim("F") & "',"
                'If Trim(SubLetter) = "F" Then
                '    cSql &= " ConStatus='" & Trim("Z") & "',"
                '    cSql &= " SubStatus='" & Trim("F") & "',"
                'Else
                '    cSql &= " ConStatus='" & Trim("Z") & "',"
                '    cSql &= " SubStatus='" & Trim("L") & "',"
                'End If
                cSql &= " ConCIFNo='" & Trim(txtCIFNo.Text) & "',"
                cSql &= " LoanAmount='" & Trim(ChkNumber(txtloanamount.Text)) & "',"
                cSql &= " LoanBalance='" & Trim(ChkNumber(txtloanbalance.Text)) & "',"
                cSql &= " LoanMonth='" & Trim(ChkNumber(txtloanmonth.Text)) & "',"
                cSql &= " PeriodAmount='" & Trim(ChkNumber(txtpreiodamount.Text)) & "',"
                cSql &= " OutstandingBalance='" & Trim(ChkNumber(txtOutBalance.Text)) & "',"
                cSql &= " InterestRate='" & Trim(InRest) & "',"
                cSql &= " AccruedInterest='" & Trim(ChkNumber(txtAccInterest.Text)) & "',"
                cSql &= " PeriodCost='" & Trim(ChkNumber(txtPeriodCost.Text)) & "',"
                cSql &= " OverdueDays='" & Trim(ChkNumber(txtOverdueDays.Text)) & "',"
                cSql &= " LastPayDate='" & Trim(SaveDateDBEng(dtpLastPayDate.Text)) & "',"
                If Trim(dt1.Rows(0).Item("LegalStatus")) <> "I" Then
                    If Trim(SubLetter) = "F" Then
                        cSql &= " LegalStatus='" & Trim("F") & "',"
                    Else
                        If AddCon = "EDIT" Then
                            cSql &= " LegalStatus='" & Trim("L") & "',"
                        Else
                            cSql &= " LegalStatus='" & Trim("A") & "',"
                        End If

                    End If
                Else
                    If ChkNew.Checked = True Then
                        If Trim(dt1.Rows(0).Item("LegalStatus")) = "I" Then
                            cSql &= " LegalStatus='" & Trim("A") & "',"
                        End If
                    End If
                End If
                cSql &= " DefaultInterest='" & Trim(ChkNumber(txtdefaultInterest.Text)) & "',"
                cSql &= " AppvStatus='" & Trim("A") & "',"
                cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "',"
                cSql &= " CaseId='" & Trim(Trim(IIf(cboCase.SelectedIndex = 0, "", cboCase.SelectedValue))) & "',"
                cSql &= " CaseReceive='" & Trim(txtReceive.Text) & "',"
                cSql &= " CaseDetail='" & Trim(txtDetail.Text) & "'"
                cSql &= " where ConID='" & Trim(txtConID.Text) & "' "
            End If
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            dt1.Dispose()
        End If

        If ChkLaw.Checked = True Then
            cSql = "select * from  pLegalContract  where  ConID ='" & txtConID.Text & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                ''กรณีที่มีการขออนุมัติ แต่่ฟ้องคดีไปแล้ว ย้ายไปเป็นรับเรื่องดำเนินคดี
                cSql = " SELECT Approves FROM pLegalContract "
                cSql &= " where  ConID ='" & Trim(txtConID.Text) & "' "
                dt1 = modCommon.GetExecuteDataTable1(cSql)
                If dt1.Rows.Count > 0 Then
                    If IIf(chkDBNull(dt1.Rows(0).Item("Approves")) = "", "N", dt1.Rows(0).Item("Approves")) <> "A" Then
                        cSql = " update pLoanBalance Set"
                        cSql &= " LegalStatus = 'I' "
                        cSql &= " WHERE ConID ='" & txtConID.Text & "'"
                        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                        cSql = " update pLegalContract set"
                        cSql &= " ConDate='" & Now.ToString("yyyyMMdd", engDateFormat) & "' ,"
                        cSql &= " ConStatus = 'L',"
                        cSql &= " SubStatus = 'N',"
                        cSql &= " UpdateUser='" & Trim(cUserID) & "',"
                        cSql &= " UpdateDate='" & Trim(GetSaveDate()) & "'"
                        cSql &= " WHERE ConID ='" & Trim(txtConID.Text) & "'"
                        cErrMsg = modCommon.GetExecuteNonQuery(cSql)


                        cSql = " SELECT legalStatus FROM pLoanBalance where  ConID ='" & Trim(txtConID.Text) & "' "
                        dt1 = modCommon.GetExecuteDataTable1(cSql)
                        If dt1.Rows.Count > 0 Then
                            If dt1.Rows(0).Item(0) = "L" Then
                                cSql = " update pLoanBalance set"
                                cSql &= " LegalStatus = 'V' "
                                cSql &= " WHERE ConID ='" & Trim(txtConID.Text) & "'and LegalStatus='L' "
                                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                            ElseIf dt1.Rows(0).Item(0) = "F" Then
                                cSql = " update pLoanBalance set"
                                cSql &= " LegalStatus = 'W' "
                                cSql &= " WHERE ConID ='" & Trim(txtConID.Text) & "'and LegalStatus='F' "
                                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                            End If
                        End If
                    End If
                End If
                dt1.Dispose()
            Else
                Dim datenow As String = SaveDateDB(GetDateNowEng)
                cSql = " insert into pLegalContract (ConID,ConDate,Court,ConStatus,SubStatus,ConCIFNo,ConAmount
                    ,ConBalance,PeriodAmount,CreateUser,CreateDate,ConPayDate,OutstandingBalance,InterestRate,AccruedInterest,PeriodCost,OverdueDays,DefaultInterest,LoanMonth,Approves)
                    SELECT ConID,'" & datenow & "','','L','N',ConCIFNo,LoanAmount,LoanBalance
                    ,PeriodAmount,'" & cUserID & "' ,'" & GetSaveDate() & "',LastPayDate,OutstandingBalance,InterestRate,AccruedInterest,PeriodCost,OverdueDays,DefaultInterest,LoanMonth,'A'   
                    FROM  pLoanBalance 
                    Where  pLoanBalance.ConID = '" & txtConID.Text & "' "
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            End If

            cSql = " update pLoanBalance set"
            cSql &= " LegalStatus = 'I' "
            cSql &= " WHERE ConID ='" & txtConID.Text & "'"
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)

            pcontrol()
        End If
        If ChkNew.Checked Then
            cSql = " update pCollectionletters set"
            cSql &= " LetStatus = 'W' "
            cSql &= " WHERE ConID ='" & txtConID.Text & "'"
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        End If

        If cErrMsg = "" Then
            MsgBox("บันทึกข้อมูลเรียบร้อย", MsgBoxStyle.Information)
            RefreshListView()
            ClearText()
        Else
            MsgBox(cErrMsg, MsgBoxStyle.Critical)
        End If


    End Sub




    Private Sub txtInterestrate_LostFocus(sender As Object, e As EventArgs) Handles txtpreiodamount.LostFocus, txtOutBalance.LostFocus, txtloanmonth.LostFocus, txtloanbalance.LostFocus, txtloanamount.LostFocus, txtInterestrate.LostFocus, txtdefaultInterest.LostFocus, txtAccInterest.LostFocus
        txtloanamount.Text = ChkNumber(txtloanamount.Text).ToString("#,##0.00")
        txtloanbalance.Text = ChkNumber(txtloanbalance.Text).ToString("#,##0.00")
        txtpreiodamount.Text = ChkNumber(txtpreiodamount.Text).ToString("#,##0.00")
        'txtloanmonth.Text = ChkNumber(txtloanmonth.Text).ToString("#,##0.00")
        txtOutBalance.Text = ChkNumber(txtOutBalance.Text).ToString("#,##0.00")
        If CheckNumeric(txtInterestrate.Text) = True Then
            txtInterestrate.Text = ChkNumber(txtInterestrate.Text).ToString("#,##0.00")
        Else
            txtInterestrate.Text = txtInterestrate.Text

        End If
        txtAccInterest.Text = ChkNumber(txtAccInterest.Text).ToString("#,##0.00")
        txtdefaultInterest.Text = ChkNumber(txtdefaultInterest.Text).ToString("#,##0.00")
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If Trim(txtConID.Text) = "" Then Exit Sub
        cSql = " select *from pLoanBalance where ConID ='" & Trim(txtConID.Text) & "' "
        'dt1 = modCommon.GetExecuteDataTable1(cSql)
        'cSql = " select *from pDailyGLDetail where pDailyGLDetail.VouchID ='" & Trim(txtVouchID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ต้องการลบ", MsgBoxStyle.Information)
        Else
            If MsgBox("คุณต้องการลบข้อมูลชุดนี้", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                cSql = "SELECT *FROM pLoanBalance where  ConID ='" & Trim(txtConID.Text) & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cSql = "delete pLoanBalance where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalControl where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalDetail where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalContract where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalCompounding where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLeagalOtherLaw where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalAttach where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pCollectionletters where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalBankruptcy where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalFile where  fileConId ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalInquisitorial where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalInvestigate where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete plegalLawsuit where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalNote where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalSaleProperty where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalSalesDetails where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)
                    cSql = "delete pLegalSellDebt where  ConID ='" & Trim(txtConID.Text) & "' "
                    cErrMsg = modCommon.GetExecuteNonQuery(cSql)

                    If cErrMsg = "" Then
                        MsgBox("ลบข้อมูลเรียบร้อย", MsgBoxStyle.Information)
                        RefreshListView()
                        ClearText()

                    Else
                        MsgBox(cErrMsg, MsgBoxStyle.Critical)
                    End If
                End If
            End If
        End If
        dt1.Dispose()
    End Sub


    Private Sub btnContract_Click(sender As Object, e As EventArgs) Handles btnContract.Click
        Dim frm As New frmSearch
        frm.Show()
    End Sub

    Private Sub txtdefaultInterest_KeyDown(sender As Object, e As KeyEventArgs) Handles txtpreiodamount.KeyDown, txtPeriodCost.KeyDown, txtOverdueDays.KeyDown, txtOutBalance.KeyDown, txtloanmonth.KeyDown, txtloanbalance.KeyDown, txtloanamount.KeyDown, txtInterestrate.KeyDown, txtdefaultInterest.KeyDown, txtConID.KeyDown, txtAccInterest.KeyDown, dtpSDate.KeyDown, dtpLastPayDate.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub
    Private Sub dtpLastPayDate_MouseDown(sender As Object, e As MouseEventArgs) Handles dtpLastPayDate.MouseDown
        If dtpLastPayDate.Checked = False Then ClsDTP(dtpLastPayDate)
    End Sub
    Private Sub dtpLastPayDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpLastPayDate.ValueChanged
        DatePickerYear(dtpLastPayDate)
    End Sub
    Private Sub dtpSDate_MouseDown(sender As Object, e As MouseEventArgs) Handles dtpSDate.MouseDown
        If dtpSDate.Checked = False Then ClsDTP(dtpSDate)
    End Sub
    Private Sub dtpSDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpSDate.ValueChanged
        DatePickerYear(dtpSDate)
    End Sub
    Public Sub ShowContract(asConID As String)
        Dim TmpLast As String = ""
        Dim dDate1 As Date
        Dim SAppID As String = ""
        cSql = "SELECT 
                ConID, --สัญญาเลขที่
                DateTran, --วันที่อัพเดท
                ConCIFNo, --รหัสลูกค้า
                CustName, --ชื่อลูกค้า
                ConStatus, --สถานะคดี
                LoanMonth, --จำนวนงวดตามสัญญา
                PeriodCost, --จำนวนงวดที่ค้างชำระ
                OutstandingBalance, --ยอดเงินต้นค้างชำระ
                AccruedInterest, --ดอกเบี้ยค้างชำระ
                OutstandingBalance + AccruedInterest, --ดอกเบี้ยยอดค้างชำระรวม
                PeriodAmount, --เงินที่ชำระต่องวด
                LoanBalance, --ยอดเงินต้นที่เหลือ
                LoanAmount, --ยอดเงินตามสัญญา 
                InterestRate, --อัตราดอกเบี้ย             
                OverdueDays, --จำนวนวันที่ค้างชำระ
                PayDate, --วันที่ชำระครั้งสุดท้าย
                LegalStatus, --สถานะกฎหมาย
                DefaultInterest,--ดอกเบี้ยผิดนัด 
                UpdateDate, --วันที่อัพเดทล่าสุด
                Court, --ประเภทศาล
                tranDate --วันที่ทำรายการ
                FROM 
                View_pLoanBalance 
                " 'court asc,ConStatus  " 'LegalStatus,UpdateDate,DateTran desc" '

        If txtConID.Text <> "" Then
            cSql += " WHERE ConID ='" & txtConID.Text.Trim & "'"
        End If
        If txtCIFNo.Text <> "" Then
            If txtConID.Text <> "" Then
                cSql += " AND ConCIFNo ='" & txtCIFNo.Text.Trim & "'"
            Else
                cSql += " WHERE ConCIFNo ='" & txtCIFNo.Text.Trim & "'"
            End If
        End If

        cSql += " ORDER BY  tranDate DESC,ConID DESC"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then

            Dim dr As DataRow = dt1.Rows(0)

            txtConID.Text = dr("ConID").ToString
            dtpSDate.Value = ConvertBuddhistToGregorian(dr("DateTran").ToString)

            txtCIFNo.Text = dr("ConCIFNo").ToString
            txtCustName.Text = dr("CustName").ToString

            txtloanmonth.Text = ChkNumber(dr("LoanMonth")).ToString("#,##0")
            txtPeriodCost.Text = ChkNumber(dr("PeriodCost")).ToString("#,##0")

            txtOutBalance.Text = ChkNumber(dr("OutstandingBalance")).ToString("#,##0.00")
            txtAccInterest.Text = ChkNumber(dr("AccruedInterest")).ToString("#,##0.00")

            txtSumOutInst.Text = ChkNumber(dr(9)).ToString("#,##0.00")   'OutstandingBalance + AccruedInterest

            txtpreiodamount.Text = ChkNumber(dr("PeriodAmount")).ToString("#,##0.00")

            txtloanbalance.Text = ChkNumber(dr("LoanBalance")).ToString("#,##0.00")
            txtloanamount.Text = ChkNumber(dr("LoanAmount")).ToString("#,##0.00")

            ' อัตราดอกเบี้ย
            Dim rt As String = chkDBNull(dr("InterestRate"))
            If CheckNumeric(rt) Then
                txtInterestrate.Text = ChkNumber(rt).ToString("#,##.#0")
            Else
                txtInterestrate.Text = rt
            End If

            txtOverdueDays.Text = ChkNumber(dr("OverdueDays")).ToString

            dtpLastPayDate.Value = ConvertBuddhistToGregorian(dr("PayDate").ToString)

            txtdefaultInterest.Text = ChkNumber(dr("DefaultInterest")).ToString("#,##0.00")

            ' =========================
            ' โหลดข้อมูล MLR ถ้ามี
            ' =========================

            cSql = "SELECT AppID FROM pAppContract WHERE ConID='" & txtConID.Text.Trim & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)

            If dt2.Rows.Count > 0 Then
                SAppID = dt2.Rows(0).Item("AppID").ToString

                cSql = "SELECT * FROM pAppInterestRate WHERE AppID='" & SAppID & "' ORDER BY SeqNo"
                dt2 = modCommon.GetExecuteDataTable1(cSql)

                If dt2.Rows.Count > 0 Then
                    If chkDBNull(dt2.Rows(0)("RateType")) = "MLR" Then
                        lblMLR.Visible = True
                        Dim sp As Double = ChkNumber(dt2.Rows(0)("Spread"))

                        If sp < 0 Then
                            lblMLR.Text = "MLR - " & sp
                        ElseIf sp > 0 Then
                            lblMLR.Text = "MLR + " & sp
                        Else
                            lblMLR.Text = "MLR"
                        End If
                    Else
                        lblMLR.Visible = False
                        lblMLR.Text = ""
                    End If
                End If
            End If

        End If

        RefreshListView()

        Exit Sub
        cSql = "SELECT AppID,ConID,ConStatus,AppCIFNo, (Cust_Name +' '+Cust_LastName) as CustName, " &
               "(ApplyType+' '+LoanReqName) as Apply, (LoanType+' '+HireName) as LoanType, LoanAmount," &
               "LoanBalance, DayofPayment, StartDate, ExpiryDate,LoanMonth,PeriodAmount,PaymentType, " &
               "LastPayDate, LastIntDate, CurIntRate,InterestType, IntStartDate,EIRRate,TopUpAmount,FirstPayDate,LegalLetter   " &
               "FROM pAppContract as a LEFT OUTER JOIN  " &
               "dbo.mCustomer as b On a.AppCIFNo = b.Cust_Code LEFT OUTER JOIN " &
               "dbo.mLoanRequest as c on a.ApplyType = c.LoanReqType LEFT OUTER JOIN " &
               "dbo.mLoanType as d on a.LoanType = d.HireID where ConID='" & asConID & "' "
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            TmpLast = IIf(IsDBNull(dt2.Rows(0).Item("LastPayDate")), "", dt2.Rows(0).Item("LastPayDate"))
            If TmpLast = "" Then
                dDate1 = CDate(dt2.Rows(0).Item("IntStartDate"))
                If Val((dDate1.ToString("yyyy", engDateFormat))) < 2500 Then
                    dtpLastPayDate.Text = Mid(dtpLastPayDate.Text, 1, 6) & Val((dDate1.ToString("yyyy", engDateFormat))) + 543
                Else
                    dtpLastPayDate.Text = dDate1.ToString("dd/MM/yyyy", engDateFormat)
                End If
            Else
                dDate1 = CDate(dt2.Rows(0).Item("LastPayDate"))
                If Val((dDate1.ToString("yyyy", engDateFormat))) < 2500 Then
                    dtpLastPayDate.Text = Mid(dtpLastPayDate.Text, 1, 6) & Val((dDate1.ToString("yyyy", engDateFormat))) + 543
                Else
                    dtpLastPayDate.Text = dDate1.ToString("dd/MM/yyyy", engDateFormat)
                End If

            End If
            If Val(Mid(dtpLastPayDate.Text, 7, 4)) < 2500 Then
                dtpLastPayDate.Text = Mid(dtpLastPayDate.Text, 1, 6) & Val(Mid(dtpLastPayDate.Text, 7, 4)) + 543
            End If
            SAppID = IIf(IsDBNull(dt2.Rows(0).Item("AppID")), "", dt2.Rows(0).Item("AppID"))
            txtloanamount.Text = IIf(IsDBNull(dt2.Rows(0).Item("LoanAmount")), "0.00", Format(dt2.Rows(0).Item("LoanAmount"), "#,##0.00"))
            txtloanbalance.Text = IIf(IsDBNull(dt2.Rows(0).Item("LoanBalance")), "0.00", Format(dt2.Rows(0).Item("LoanBalance"), "#,##0.00"))
            txtloanmonth.Text = IIf(IsDBNull(dt2.Rows(0).Item("LoanMonth")), "", dt2.Rows(0).Item("LoanMonth"))
            SubLetter = IIf(IsDBNull(dt2.Rows(0).Item("LegalLetter")), "", dt2.Rows(0).Item("LegalLetter"))
        End If
        dt2.Dispose()
        cSql = "SELECT * FROM  pAppInterestRate where AppID='" & SAppID & "' Order by SeqNo"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            If chkDBNull(dt2.Rows(0).Item("RateType")) = "MLR" Then
                lblMLR.Visible = True
                lblMLR.Text = dt2.Rows(0).Item("RateType") & " " & IIf(dt2.Rows(0).Item("Spread") = 0, "", dt2.Rows(0).Item("Spread"))
            End If
            txtpreiodamount.Text = IIf(IsDBNull(dt2.Rows(0).Item("PeriodAmt")), "0", Format(dt2.Rows(0).Item("PeriodAmt"), "#,##0.00"))
            txtInterestrate.Text = IIf(IsDBNull(dt2.Rows(0).Item("IntRate")), "0", Format(dt2.Rows(0).Item("IntRate"), "#,##0.00"))
        End If
        dt2.Dispose()
        Dim pre_date As String = ""
        Dim ex_date As String = ""
        Dim I0 As Date = dtpLastPayDate.Value.ToString("dd/MM/", engDateFormat) & GetYear2(dtpSDate.Value.ToString("yyyy", engDateFormat))
        Dim I2 As Date = dtpSDate.Value.ToString("dd/MM/", engDateFormat) & GetYear2(dtpSDate.Value.ToString("yyyy", engDateFormat))
        pre_date = I0.ToString("dd/MM/yyyy", engDateFormat)
        ex_date = I2.ToString("dd/MM/yyyy", engDateFormat)
        calDateDiff("d", pre_date, ex_date)
        txtAccInterest.Text = asDiff

    End Sub

    Private Sub btnGenOut_Click(sender As Object, e As EventArgs) Handles btnGenOut.Click
        FrmGenOut.ShowDialog()
        Me.Cursor = Cursors.Default
        RefreshListView()
        Me.Cursor = Cursors.WaitCursor
        ClearText()
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub Genout()
        Me.Cursor = Cursors.WaitCursor
        Dim ConID As String = ""
        Dim AppID As String = ""
        Dim LoanMonth As Integer = 0
        Dim TmpDate As String = ""
        Dim TmpDate2 As String = ""
        Dim LastPayDate As String = ""
        cToDate = ""
        cRecalDate = ""
        Dim PrincipleAmt As Double = 0
        Dim PeriodAmt As Double = 0
        Dim IntRate As Double = 0
        DefaultDate = ""
        Dim DefaultDay As Integer = 0
        Dim DefaultPeriod As Integer = 0
        Dim DefaultPrinc As Double = 0
        Dim DefaultIntAmt As Double = 0
        Dim LoanAmt As Double = 0
        Dim CIFNo As String = ""
        Dim StartDate As String = ""
        Dim PenaltyRate As Double = 0
        Dim RunDate = GetDateNow("YMD")
        Dim AFlag As String = ""
        Dim dtC As New DataTable
        Dim GenDate As String = ""
        Dim LType As String = "F"
        GenDate = (dtpSDate.Value.ToString("yyyyMMdd", engDateFormat))

        cSql = "select * from mControl where sysdesc1= 'LOAN' and sysdesc2= 'PENALTYINT' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then PenaltyRate = CDec(ChkNumber(dt1.Rows(0).Item("sysvalue")))

        cSql = "Select  * from pAppContract  Where Substring(ConID,1,2) <> 'RP' And ConStatus not in ('T','C') and AppStatus='D' and Conid='" & txtConID.Text & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            For i = 0 To dt1.Rows.Count - 1
                StartDate = ""
                LastPayDate = ""
                AppID = dt1.Rows(i).Item("AppID")
                ConID = dt1.Rows(i).Item("ConID")
                CIFNo = dt1.Rows(i).Item("AppCIFNo")
                LoanMonth = dt1.Rows(i).Item("LoanMonth")
                LoanAmt = IIf(IsDBNull(dt1.Rows(i).Item("LoanAmount")), 0, dt1.Rows(i).Item("LoanAmount"))
                PrincipleAmt = IIf(IsDBNull(dt1.Rows(i).Item("LoanBalance")), 0, dt1.Rows(i).Item("LoanBalance"))
                TmpDate = IIf(IsDBNull(dt1.Rows(i).Item("StartDate")), "", dt1.Rows(i).Item("StartDate"))
                If TmpDate <> "" Then StartDate = Mid(TmpDate, 7, 4) & "-" & Mid(TmpDate, 4, 2) & "-" & Mid(TmpDate, 1, 2)
                Dim dDate1 As Date
                If IsDBNull(dt1.Rows(i).Item("LastPayDate")) Then
                    If StartDate <> "" Then
                        dDate1 = CDate(dt1.Rows(i).Item("StartDate"))
                    End If
                    LastPayDate = dDate1.ToString("yyyyMMdd", engDateFormat)
                Else
                    dDate1 = CDate(dt1.Rows(i).Item("LastPayDate")) 'null = startdate
                    LastPayDate = dDate1.ToString("yyyyMMdd", engDateFormat)
                End If

                If LastPayDate <> "" Then
                    cRecalDate = Mid(LastPayDate, 1, 4) & "-" & Mid(LastPayDate, 5, 2) & "-" & Mid(LastPayDate, 7, 2)
                    cToDate = Mid(GenDate, 1, 4) & "-" & Mid(GenDate, 5, 2) & "-" & Mid(GenDate, 7, 2)
                Else
                    cRecalDate = ""
                    cToDate = ""
                End If

                If StartDate <> "" Then
                    DefaultDay = DateDiff("d", cRecalDate, cToDate)
                    DefaultPeriod = DateDiff("m", cRecalDate, cToDate)
                Else
                    DefaultDay = 0
                    DefaultPeriod = 0
                End If


                cSql = "Select  * from pAppIntCalulate  where AppID = '" & AppID & "' "
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then

                    cSql = "Select  Min(CalDate) as CDate from pAppIntCalulate  where AppID = '" & AppID & "' And MonEnd = 'M' And PayFlag <> 'F' "
                    dtC = modCommon.GetExecuteDataTable1(cSql)
                    If dtC.Rows.Count > 0 Then TmpDate = chkDBNull(dtC.Rows(0).Item("CDate"))

                    If TmpDate = "" Then
                        cSql = "Select  Min(CalDate) as CDate from pAppIntCalulate  where AppID = '" & AppID & "' And MonEnd = 'M' and isnull(PayPno,0) = 1 "
                        dtC = modCommon.GetExecuteDataTable1(cSql)
                        If dtC.Rows.Count > 0 Then TmpDate = chkDBNull(dtC.Rows(0).Item("CDate"))
                        If TmpDate = "" Then
                            cSql = "Select  Min(CalDate) as CDate from pAppIntCalulate  where AppID = '" & AppID & "' And MonEnd = 'M' "
                            dtC = modCommon.GetExecuteDataTable1(cSql)
                            If dtC.Rows.Count > 0 Then TmpDate = chkDBNull(dtC.Rows(0).Item("CDate"))
                        End If

                    End If
                    TmpDate2 = GetYear(Mid(TmpDate, 1, 4)) & "-" & Mid(TmpDate, 5, 2) & "-" & Mid(TmpDate, 7, 2)
                    DefaultDate = DateAdd("d", 5, TmpDate2).ToString("yyyyMMdd", engDateFormat)
                    AFlag = "N"

                    If Mid(ConID, 1, 1) = "M" Then
                        If GenDate > DefaultDate Then AFlag = "Y"
                    ElseIf Mid(ConID, 1, 1) = "M" Then
                        If DefaultPeriod > 2 Then AFlag = "Y"
                    End If

                    cSql = "select  * from pAppInterestRate  where AppID = '" & AppID & "' And  SeqNo  = 1  "
                    dtC = modCommon.GetExecuteDataTable1(cSql)
                    If dtC.Rows.Count > 0 Then
                        IntRate = dtC.Rows(0).Item("IntRate")
                        PeriodAmt = IIf(IsDBNull(dtC.Rows(0).Item("PeriodAmt")), 0, dtC.Rows(0).Item("PeriodAmt"))
                    End If

                    DefaultPrinc = Math.Round(PeriodAmt * DefaultPeriod, 2)
                    DefaultIntAmt = Math.Round(PrincipleAmt * (PenaltyRate - IntRate) * DefaultDay / (100 * 365), 2)
                    PrincipleAmt = Math.Round(PrincipleAmt, 2)

                    txtloanamount.Text = ShowNumber(LoanAmt)
                    txtloanmonth.Text = ShowNumber(LoanMonth)
                    txtpreiodamount.Text = ShowNumber(PeriodAmt)
                    txtdefaultInterest.Text = ShowNumber(DefaultIntAmt)
                    txtOutBalance.Text = ShowNumber(DefaultPrinc)
                    txtInterestrate.Text = ShowNumber(IntRate)
                    txtPeriodCost.Text = ShowNumber(DefaultPeriod)
                    txtOverdueDays.Text = ShowNumber(DefaultDay)
                    dtpLastPayDate.Value = ShowDateTH(LastPayDate)
                End If
                dt2.Dispose()
            Next
        End If
        Me.Cursor = Cursors.Default

    End Sub
    Private Sub pcontrol()
        Dim court As String = ""
        Dim NStatus As String = "N"
        Dim SueDate As String = Now.ToString("yyyyMMdd", engDateFormat)
        cSql = "select * from  pLegalControl  where  ConID ='" & Trim(txtConID.Text) & "' and PrevStatus = 'L' "
        cSql &= " and Court = '" & Trim(court) & "' and Status = '0' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count = 0 Then
            cSql = "Insert into pLegalControl (ConID,Status,Court,ConSeq,StatusDate,PrevStatus,NextStatus,CreateUser,CreateDate,CurrentRespon,Assignment,Remarks)"
            cSql &= "  values ("
            cSql &= "'" & Trim(txtConID.Text) & "',"
            cSql &= "'" & Trim(0) & "',"
            cSql &= "'" & Trim(court) & "',"
            cSql &= "'" & GenidControl(Trim(txtConID.Text)) & "',"
            cSql &= "'" & Trim(SueDate) & "',"
            cSql &= "'" & Trim("L") & "',"
            cSql &= "'" & Trim(NStatus) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(GetSaveDate()) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "'" & Trim(cUserID) & "',"
            cSql &= "''"
            cSql &= ")"
        Else
            cSql = " update pLegalControl set"
            cSql &= " Status = '" & 0 & "',"
            'cSql &= " ConSeq='" & GenidControl(Trim(txtConID.Text)) & "',"
            cSql &= " StatusDate = '" & Trim(SueDate) & "',"
            cSql &= " PrevStatus = '" & Trim("L") & "',"
            cSql &= " NextStatus = '" & Trim(NStatus) & "', "
            cSql &= " Remarks = '' ,"
            cSql &= " UpdateUser = '" & Trim(cUserID) & "',"
            cSql &= " UpdateDate = '" & Trim(GetSaveDate) & "', "
            cSql &= " CurrentRespon = '" & Trim(cUserID) & "',"
            cSql &= " Assignment = '" & Trim(cUserID) & "' "
            cSql &= " WHERE ConID='" & Trim(txtConID.Text) & "' and Status = '0'  and Court= '" & Trim(court) & "' "
        End If
        dt1.Dispose()
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        '
    End Sub

    Private Sub btnExpExcel_Click(sender As Object, e As EventArgs) Handles btnExpExcel.Click
        If MsgBox("คุณต้องการ Export Excel ใช่หรือไม่ ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        Dim ExcelText As String = ""
        Dim exp As System.IO.StreamWriter


        Me.Cursor = Cursors.WaitCursor
        Try
            '------------------witeline---------------------

            cSql = "SELECT * FROM View_LegalStatusDetail "
            If txtConID.Text <> "" Then
                cSql &= " WHERE ConID ='" & txtConID.Text & "' "
            End If
            cSql &= " order by court asc,CType"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            Dim dgvh As New DataGridView
            dgvh.ColumnCount = 24
            dgvh.Columns(0).HeaderText = "สัญญาเลขที่"
            dgvh.Columns(1).HeaderText = "วันทีทำรายการ"
            dgvh.Columns(2).HeaderText = "รหัสลูกค้า"
            dgvh.Columns(3).HeaderText = "ชื่อลูกค้า"
            dgvh.Columns(4).HeaderText = "ยอดเงินตามสัญญา"
            dgvh.Columns(5).HeaderText = "ยอดเงินที่เหลือ"
            dgvh.Columns(6).HeaderText = "เงินที่ชำระต่องวด"
            dgvh.Columns(7).HeaderText = "จำนวนงวดตามสัญญา"
            dgvh.Columns(8).HeaderText = "วันที่ชำระครั้งสุดท้าย"
            dgvh.Columns(9).HeaderText = "ประเภทการดำเนินการ"
            dgvh.Columns(10).HeaderText = "สถานะคดี"
            dgvh.Columns(11).HeaderText = "ผลของขั้นตอน"
            dgvh.Columns(12).HeaderText = "วันที่ฟ้อง"
            dgvh.Columns(13).HeaderText = "ข้อหา"
            dgvh.Columns(14).HeaderText = "ศาล"
            dgvh.Columns(15).HeaderText = "ทุนทรัพย์ที่ฟ้อง"
            dgvh.Columns(16).HeaderText = "หมายเลขคดีดำ"
            dgvh.Columns(17).HeaderText = "วันที่ศาลชั้นต้นพิพากษา"
            dgvh.Columns(18).HeaderText = "หมายเลขคดีแดง"
            dgvh.Columns(19).HeaderText = "จำนวนเงินที่ศาลพิพากษา"
            dgvh.Columns(20).HeaderText = "อัตราดอกเบี้ย/ต่อปี (%)"
            dgvh.Columns(21).HeaderText = "เงินต้น"
            dgvh.Columns(22).HeaderText = "รายละเอียดคดี"
            dgvh.Columns(23).HeaderText = ""
            ExportToExcel(dt1, dgvh, "Execl ตรวจสอบสถานะสัญญา")

            'For i = 0 To dt1.Rows.Count - 1
            '    ExcelText = ""
            '    For j = 0 To dt1.Columns.Count - 1
            '        ExcelText = ExcelText & "," & Replace(IIf(IsDBNull(dt1.Rows(i).Item(j)), "", dt1.Rows(i).Item(j)), vbCrLf, "") 'Replace(IIf(IsDBNull(dt1.Rows(i).Item(j)), "", dt1.Rows(i).Item(j)), ",", "")  ' ' dt1.Rows(i).Item(j)
            '    Next
            '    ExcelText = Mid(ExcelText, 2)

            '    exp.WriteLine(ExcelText)
            'Next
            'dt1.Dispose()
            'exp.Flush() : exp.Close()
            'Process.Start(PathFileEx)

        Catch ex As Exception
            'exp.Flush() : exp.Close()
            MsgBox("Error Export Excel", MsgBoxStyle.Information)
            Me.Cursor = Cursors.Default
            Exit Sub
        End Try
        Me.Cursor = Cursors.Default

    End Sub
    Sub exportfile()
        If MsgBox("คุณต้องการ Export Excel ใช่หรือไม่ ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        Dim ExcelText As String = ""
        Dim location As Integer = InStr(txtConID.Text, "/")
        Dim DocName As String = ""
        Dim PathFileEx As String = ""

        DocName = "Execl ตรวจสอบสถานะสัญญา.csv"
        If Trim(txtConID.Text) <> "" Then
            cSql = "SELECT * FROM  pLoanBalance "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                MsgBox("ไม่พบข้อมูลให้ export ", MsgBoxStyle.Information)
                Exit Sub
            End If
            dt1.Dispose()
        End If


        GetfileName = DocName
        saveFileLetter()

        Dim exp As System.IO.StreamWriter

        If Trim(txtConID.Text) <> "" Then
            PathFileEx = Docp & "/" & conid & "/" & DocName
            If Directory.Exists(Docp & "/" & conid) = False Then 'เช็คว่ามีโฟลเดอร์ไหม
                Directory.CreateDirectory(Docp & "/" & conid)
            End If

            If System.IO.File.Exists(Docp & "/" & conid & "/" & DocName) = True Then
                'เช็คว่าไฟล์เปิดอยู่หรือไหม
                Dim filepath As String
                filepath = Docp & "/" & conid & "\" & DocName
                If FileInUse(filepath) = True Then
                    MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                    Process.Start(IO.Path.Combine(Docp & "/" & conid & "/", DocName))
                    Exit Sub
                End If
                'พบไฟล์ใน Path ที่ระบุ ให้ลบออก
                If System.IO.File.Exists(filepath) Then
                    System.IO.File.Delete(filepath)
                End If
                exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))

            Else
                ' ไม่พบไฟล์ให้สร้างไฟล์
                exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))

            End If
        Else 'ไม่ได้เลือกเลขที่สัญญา

            PathFileEx = Docp & "/" & conid & "/" & DocName
            If Directory.Exists(Docp & "/" & conid) = False Then 'เช็คว่ามีโฟลเดอร์ไหม
                Directory.CreateDirectory(Docp & "/" & conid)
            End If

            If System.IO.File.Exists(Docp & "/" & conid & "/" & DocName) = True Then

                'เช็คว่าไฟล์เปิดอยู่หรือไหม
                Dim filepath As String
                filepath = Docp & "/" & conid & "\" & DocName
                If FileInUse(filepath) = True Then
                    MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                    Process.Start(IO.Path.Combine(Docp & "/" & conid & "/", DocName))
                    Exit Sub
                End If
                'พบไฟล์ใน Path ที่ระบุ
                If System.IO.File.Exists(filepath) Then
                    System.IO.File.Delete(filepath)
                End If
                exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))

            Else
                ' ไม่พบไฟล์ให้สร้างไฟล์
                exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))
            End If

        End If

        Me.Cursor = Cursors.WaitCursor
        Try
            '------------------witeline---------------------
            ExcelText = "สัญญาเลขที่,วันทีทำรายการ,รหัสลูกค้า,ชื่อลูกค้า,ยอดเงินตามสัญญา,ยอดเงินที่เหลือ,เงินที่ชำระต่องวด,จำนวนงวดตามสัญญา,วันที่ชำระครั้งสุดท้าย,สถานะคดี,ผลของขั้นตอน,รายละเอียดคดี"

            exp.WriteLine(ExcelText)
            cSql = "SELECT * FROM View_LegalStatusDetail "
            If txtConID.Text <> "" Then
                cSql &= " WHERE ConID ='" & txtConID.Text & "' "
            End If
            cSql &= " order by ConID"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            Dim dgvh As New DataGridView
            dgvh.ColumnCount = 12
            dgvh.Columns(0).HeaderText = "สัญญาเลขที่"
            dgvh.Columns(1).HeaderText = "วันทีทำรายการ"
            dgvh.Columns(2).HeaderText = "รหัสลูกค้า"
            dgvh.Columns(3).HeaderText = "ชื่อลูกค้า"
            dgvh.Columns(4).HeaderText = "ยอดเงินตามสัญญา"
            dgvh.Columns(5).HeaderText = "ยอดเงินที่เหลือ"
            dgvh.Columns(6).HeaderText = "เงินที่ชำระต่องวด"
            dgvh.Columns(7).HeaderText = "จำนวนงวดตามสัญญา"
            dgvh.Columns(8).HeaderText = "วันที่ชำระครั้งสุดท้าย"
            dgvh.Columns(9).HeaderText = "สถานะคดี"
            dgvh.Columns(10).HeaderText = "ผลของขั้นตอน"
            dgvh.Columns(11).HeaderText = "รายละเอียดคดี"
            ExportToExcel(dt1, dgvh, "Execl ตรวจสอบสถานะสัญญา")

            'For i = 0 To dt1.Rows.Count - 1
            '    ExcelText = ""
            '    For j = 0 To dt1.Columns.Count - 1
            '        ExcelText = ExcelText & "," & Replace(IIf(IsDBNull(dt1.Rows(i).Item(j)), "", dt1.Rows(i).Item(j)), vbCrLf, "") 'Replace(IIf(IsDBNull(dt1.Rows(i).Item(j)), "", dt1.Rows(i).Item(j)), ",", "")  ' ' dt1.Rows(i).Item(j)
            '    Next
            '    ExcelText = Mid(ExcelText, 2)

            '    exp.WriteLine(ExcelText)
            'Next
            'dt1.Dispose()
            'exp.Flush() : exp.Close()
            'Process.Start(PathFileEx)

        Catch ex As Exception
            exp.Flush() : exp.Close()
            MsgBox("Error Export Excel", MsgBoxStyle.Information)
            Me.Cursor = Cursors.Default
            Exit Sub
        End Try
        Me.Cursor = Cursors.Default
        MsgBox("Export Excel เรียบร้อย", MsgBoxStyle.Information)
    End Sub
    Public Sub saveFileLetter()
        Dim newid As String = GENFileid()
        Dim sql As String = ""
        Dim location As Integer = InStr(txtConID.Text, "/")
        If location <> 0 Then
            conid = txtConID.Text.Replace("/", "")
        ElseIf Trim(txtConID.Text) <> "" Then
            conid = txtConID.Text
        ElseIf Trim(txtConID.Text) = "" Then
            conid = "AllExcel"
        End If
        sql = "select *from pLegalFile where filenames='" & Trim(GetfileName) & "' AND fileConId ='" & Trim(txtConID.Text) & "'"
        dt1 = modCommon.GetExecuteDataTable1(sql)
        If dt1.Rows.Count = 0 Then
            sql = "INSERT INTO pLegalFile (fileId,fileCon,fileConId,FileCourt,fileDate,fileStatus,filenames,Remark,fileFlag)"
            sql &= "VALUES ('" & newid & "',"
            sql &= "'" & Trim(conid) & "',"
            sql &= "'" & Trim(txtConID.Text) & "',"
            sql &= "'" & Trim("") & "',"
            sql &= "'" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            sql &= "'" & Trim("") & "',"
            sql &= "'" & Trim(GetfileName) & "',"
            sql &= "'',"
            sql &= "'" & Trim("E") & "'"
            sql &= ")"
        Else
            sql = "UPDATE pLegalFile SET"
            sql &= " fileCon='" & Trim(conid) & "',"
            sql &= " FileCourt='" & Trim("") & "',"
            sql &= " fileDate='" & Now.ToString("yyyyMMdd", engDateFormat) & "',"
            sql &= " fileStatus='" & Trim("") & "',"
            sql &= " filenames='" & Trim(GetfileName) & "',"
            sql &= " Remark='',"
            sql &= " fileFlag='" & Trim("E") & "'"
            sql &= " WHERE filenames='" & Trim(GetfileName) & "' AND fileConId ='" & Trim(txtConID.Text) & "'"
        End If
        cErrMsg = modCommon.GetExecuteNonQuery(sql)

    End Sub

    Private Sub btnCredit_Click(sender As Object, e As EventArgs) Handles btnCredit.Click
        Dim frm As New FrmCheckCredit
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtConID.Text = frm.ConID
            txtCIFNo.Text = frm.ConID
            txtCustName.Text = frm.FindName
            ShowContract(txtConID.Text)
            Genout()
        End If
    End Sub

    Private Sub txtAccInterest_LostFocus(sender As Object, e As EventArgs) Handles txtAccInterest.LostFocus
        txtAccInterest.Text = ShowNumber(txtAccInterest.Text)
    End Sub
    Public Sub ExportToExcel(datatable As DataTable, GV As DataGridView, filename As String, Optional OpenDialog As Boolean = False, Optional SameColumnsWidth As Boolean = True)
        Dim FlNm As String = ""
        Dim sv As New SaveFileDialog
        sv.FileName = filename
        sv.Filter = "|*.xls"
        'If sv.ShowDialog <> DialogResult.OK Then Exit Sub

        Dim location As Integer = InStr(txtConID.Text, "/")
        Dim DocName As String = ""
        Dim PathFileEx As String = ""
        If location <> 0 Then
            conid = txtConID.Text.Replace("/", "")
        ElseIf Trim(txtConID.Text) <> "" Then
            conid = txtConID.Text
        ElseIf Trim(txtConID.Text) = "" Then
            conid = "AllExcel"
        End If
        DocName = "Execl ตรวจสอบสถานะสัญญา.xls"
        If Trim(txtConID.Text) <> "" Then
            DocName = "Execl ตรวจสอบสถานะสัญญา " & conid & ".xls"
            cSql = "SELECT * FROM  pLoanBalance "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                MsgBox("ไม่พบข้อมูลให้ export ", MsgBoxStyle.Information)
                Exit Sub
            End If
            dt1.Dispose()
        End If


        GetfileName = DocName
        saveFileLetter()

        If Trim(txtConID.Text) <> "" Then
            PathFileEx = Docp & "/" & conid & "/" & DocName
            sv.FileName = PathFileEx
            If Directory.Exists(Docp & "/" & conid) = False Then 'เช็คว่ามีโฟลเดอร์ไหม
                Directory.CreateDirectory(Docp & "/" & conid)
            End If

            If System.IO.File.Exists(Docp & "/" & conid & "/" & DocName) = True Then
                'เช็คว่าไฟล์เปิดอยู่หรือไหม
                Dim filepath As String
                filepath = Docp & "/" & conid & "\" & DocName
                If FileInUse(filepath) = True Then
                    MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                    Process.Start(IO.Path.Combine(Docp & "/" & conid & "/", DocName))
                    Exit Sub
                End If
                'พบไฟล์ใน Path ที่ระบุ ให้ลบออก
                If System.IO.File.Exists(filepath) Then
                    System.IO.File.Delete(filepath)
                End If
                'exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))

            Else
                ' ไม่พบไฟล์ให้สร้างไฟล์
                'exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))

            End If
        Else 'ไม่ได้เลือกเลขที่สัญญา

            PathFileEx = Docp & "/" & conid & "/" & DocName
            sv.FileName = PathFileEx
            If Directory.Exists(Docp & "/" & conid) = False Then 'เช็คว่ามีโฟลเดอร์ไหม
                Directory.CreateDirectory(Docp & "/" & conid)
            End If

            If System.IO.File.Exists(Docp & "/" & conid & "/" & DocName) = True Then

                'เช็คว่าไฟล์เปิดอยู่หรือไหม
                Dim filepath As String
                filepath = Docp & "/" & conid & "\" & DocName
                If FileInUse(filepath) = True Then
                    MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์", MsgBoxStyle.Information)
                    Process.Start(IO.Path.Combine(Docp & "/" & conid & "/", DocName))
                    Exit Sub
                End If
                'พบไฟล์ใน Path ที่ระบุ
                If System.IO.File.Exists(filepath) Then
                    System.IO.File.Delete(filepath)
                End If
                'exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))

            Else
                ' ไม่พบไฟล์ให้สร้างไฟล์
                ' exp = My.Computer.FileSystem.OpenTextFileWriter(PathFileEx, False, System.Text.Encoding.GetEncoding(874))
            End If

        End If
        'If sv.ShowDialog <> DialogResult.OK Then Exit Sub 'save file

        FlNm = sv.FileName
        Dim fs As New StreamWriter(FlNm, False)
        With fs
            .WriteLine("<?xml version=""1.0""?>")
            .WriteLine("<?mso-application progid=""Excel.Sheet""?>")
            .WriteLine("<Workbook xmlns=""urn:schemas-microsoft-com:office:spreadsheet"">")
            .WriteLine("  <Styles>")
            .WriteLine("  <Style ss:ID=""hdr"">")
            .WriteLine("  <Alignment ss:Horizontal=""Center""/>")
            .WriteLine("  <Borders>")
            .WriteLine("    <Border ss:Position=""Left"" ss:LineStyle=""Continuous"" ss:Weight=""1""/>")
            .WriteLine("    <Border ss:Position=""Right"" ss:LineStyle=""Continuous"" ss:Weight=""1""/>")
            .WriteLine("    <Border ss:Position=""Top"" ss:LineStyle=""Continuous"" ss:Weight=""1""/>")
            .WriteLine("  </Borders>")
            .WriteLine("  <Font ss:FontName=""TH SarabunPSK"" ss:Size=""16"" ss:Bold=""1""/>") 'SET FONT
            .WriteLine("  </Style>")
            .WriteLine("  <Style ss:ID=""ksg"">")
            .WriteLine("  <Alignment ss:Vertical=""Bottom""/>")
            .WriteLine("  <Borders/>")
            .WriteLine("  <Font ss:FontName=""TH SarabunPSK""/>") 'SET FONT
            .WriteLine("  </Style>")
            .WriteLine("  <Style ss:ID=""isi"">")
            .WriteLine("  <Borders>")
            .WriteLine("    <Border ss:Position=""Bottom"" ss:LineStyle=""Continuous"" ss:Weight=""1""/>")
            .WriteLine("    <Border ss:Position=""Left"" ss:LineStyle=""Continuous"" ss:Weight=""1""/>")
            .WriteLine("    <Border ss:Position=""Right"" ss:LineStyle=""Continuous"" ss:Weight=""1""/>")
            .WriteLine("    <Border ss:Position=""Top"" ss:LineStyle=""Continuous"" ss:Weight=""1""/>")
            .WriteLine("  </Borders>")
            .WriteLine("  <Font ss:FontName=""TH SarabunPSK"" ss:Size=""16""/>")
            .WriteLine("  </Style>")
            .WriteLine("  </Styles>")
            .WriteLine("  <Worksheet ss:Name=""sheet1"">")
            .WriteLine("  <Table>")


            'If SameColumnsWidth Then
            'For i = 0 To GV.ColumnCount - 1
            .WriteLine("  <Column ss:Width=""100""/>")
            'Next
            'End If

            .WriteLine("  <Row ss:StyleID=""ksg"">")

            For i As Integer = 0 To GV.ColumnCount - 1
                Application.DoEvents()
                .WriteLine("  <Cell ss:StyleID=""hdr"">")
                .WriteLine("    <Data ss:Type=""String"">{0}</Data>", GV.Columns.Item(i).HeaderText)
                .WriteLine("  </Cell>")
            Next


            .WriteLine("  </Row>")
            Dim CelGV As Integer = datatable.Columns.Count - 1
            For intRow As Integer = 0 To datatable.Rows.Count - 1
                Application.DoEvents()
                .WriteLine("  <Row ss:StyleID=""ksg"" ss:utoFitHeight =""0"">")
                For intCol As Integer = 0 To datatable.Columns.Count - 1
                    Application.DoEvents()
                    .WriteLine("  <Cell ss:StyleID=""isi"">")
                    If CelGV = intCol Then
                        .WriteLine("  <Data ss:Type=""String"">{0}</Data>", "") 'GV.Item(intCol, intRow).Value.ToString)
                    Else
                        .WriteLine("  <Data ss:Type=""String"">{0}</Data>", IIf(IsDBNull(datatable.Rows(intRow).Item(intCol)), "", datatable.Rows(intRow).Item(intCol))) 'GV.Item(intCol, intRow).Value.ToString)
                    End If
                    .WriteLine("  </Cell>")
                Next
                .WriteLine("  </Row>")
            Next
            .WriteLine("  </Table>")
            .WriteLine("  </Worksheet>")
            .WriteLine("</Workbook>")
            .Flush()
            .Close()
            Process.Start(FlNm)
            MsgBox("Export Excel เรียบร้อย", MsgBoxStyle.Information)
            'If OpenDialog Then
            '    MsgBox("Error Export Excel", MsgBoxStyle.Information)
            '    Me.Cursor = Cursors.Default
            '    Exit Sub
            '    Process.Start(FlNm)
            'End If
        End With
    End Sub
    Sub DataGridView_COLORE_FOR_ME(ByVal DataGridViewXT As Object)
        Try
            '-------------------------------------------------------------------------------------------
            DataGridViewXT.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255)
            DataGridViewXT.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 255, 192)
            '-------------------------------------------------------------------------------------------
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.MsgBoxRight + MsgBoxStyle.MsgBoxRtlReading, "Error")
        End Try
    End Sub

    Private Sub btnCal_Click(sender As Object, e As EventArgs) Handles btnCal.Click
        Me.Cursor = Cursors.WaitCursor

        Dim result As Boolean = CallCalLegalOutstanding()

        If result Then
            MsgBox("อัพเดทข้อมูลเรียบร้อย", MsgBoxStyle.Information)
        Else
            Exit Sub
            'MsgBox("เกิดข้อผิดพลาด", MsgBoxStyle.Critical)
        End If

        Me.Cursor = Cursors.Default
    End Sub
    Private Function CallCalLegalOutstanding() As Boolean
        Return FrmGenOut.CalculateAndUpdateLegalOutstanding()
    End Function

    Private Sub LegalStatusDetail()
        cSql = "DELETE Tmp_LegalStatusDetail "
        cErrMsg = modCommon.GetExecuteNonQuery(csql)
        'insert to tmp
        cSql = "INSERT INTO Tmp_LegalStatusDetail (ConID, DateTran, ConCIFNo, CustName, LoanAmount, LoanBalance, PeriodAmount, LoanMonth, PayDate,ConStatus
              ,CType,LgresultDetail, SueDate, FSueRecv, FSueCourtDetail, Capitals,UndecidedCase, JudDate, DecidedCase,Amtfund, AmtIn, AmtPrin, LDetail, Court)
              select b.ConID, b.DateTran, b.ConCIFNo, b.CustName, b.LoanAmount, b.LoanBalance, b.PeriodAmount, b.LoanMonth, b.PayDate, b.ConStatus
            ,'','','','','','','','','','','','','','' 
            from View_pLoanBalance b "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)

        Dim statusType As String = "" 'ประเภทการดำเนินการ
        Dim statusDetail As String = "" 'สถานะคดี
        Dim Conid As String = ""
        'ประเภทการดำเนินการ
        cSql = "SELECT b.ConID, b.Court, b.ConStatus, isnull(t.LgTypeName,'') as TypeName from View_pLoanBalance
                LEFT OUTER JOIN mLegalType AS t ON b.Court = t.LgTypeID
                ORDER BY b.Court "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For Each row As DataRow In dt1.Rows
            Conid = row.Item("ConID")
            Select Case row.Item("ConStatus")
                Case "ลูกหนี้ค้างชำระ"
                    statusType = "สัญญาโอนจากสินเชื่อ"
                Case "ลูกหนี้ชำระปกติ"
                    statusType = "ลูกหนี้ชำระปกติ"
                Case Else
                    If row.Item("TypeName") <> "" Then
                        statusType = row.Item("TypeName")
                    Else
                        statusType = "ออกหนังสือ"
                    End If
            End Select
            cSql = " UPDATE C SET CType='" & Trim(statusType) & "' 
                 FROM Tmp_LegalStatusDetail WHERE ConID='" & Trim(Conid) & "' "
            cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        Next row
        dt1.Dispose()
        'ผลของขั้นตอน
        cSql = " UPDATE ct SET CType=x.LgresultDetail
                 FROM Tmp_LegalStatusDetail ct INNER JOIN
                 (SELECT   c.ConID, l.LgresultDetail
                    FROM pLegalContract AS c INNER JOIN
                    pLegalControl AS t ON c.ConID = t.ConID AND c.Court = t.Court AND c.SubStatus = t.NextStatus 
                    INNER JOIN mLegalResult AS l ON t.StepResults = l.LgresultId)x
                 on ct.ConID =x.ConID "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        'วันที่ฟ้อง,ข้อหา,ศาล,ทุนทรัพย์ที่ฟ้อง,หมายเลขคดีดำ,วันที่ศาลชั้นต้นพิพากษา,หมายเลขคดีแดง,จำนวนเงินที่ศาลพิพากษา,อัตราดอกเบี้ย/ต่อปี (%),เงินต้น,
        cSql = " UPDATE c SET c.SueDate=x.SueDate,c.FSueRecv=x.FSueRecv,c.FSueCourtDetail=x.FSueCourtDetail     
                             ,c.Capitals=x.Capitals,c.UndecidedCase=x.UndecidedCase,c.JudDate=x.JudDate                            
                             ,c.DecidedCase=x.DecidedCase,c.Amtfund=x.Amtfund,c.AmtIn=x.AmtIn,c.AmtPrin=x.AmtPrin,c.Court=x.Court
                 FROM Tmp_LegalStatusDetail c INNER JOIN
                 (SELECT ct.SubStatus,ct.Court,d.ConID,CASE WHEN isnull(d.FSueDate, '') = '' THEN '' 
				 ELSE CONVERT(VARCHAR(10), DATEADD(yyyy, 543, FSueDate), 103) END AS SueDate
				 ,FSueRecv,FSueCourtDetail
                 , CASE WHEN ct.SubStatus = '1' THEN isnull(FSueCapitalSue, 0) ELSE isnull(Capital, 0) END AS Capitals
				,d.UndecidedCase
                ,CASE WHEN isnull(FJudDate, '') = '' THEN '' ELSE CONVERT(VARCHAR(10), DATEADD(yyyy, 543, FJudDate), 103) END AS JudDate
                , d.DecidedCase, ISNULL(d.AmountRefund, 0) AS Amtfund, ISNULL(d.Interestrate, 0) AS AmtIn, ISNULL(d.Principle, 0) AS AmtPrin
                 FROM pLegalContract AS ct INNER JOIN pLegalDetail AS d ON ct.ConID = d.ConID)x
                 on c.ConID =x.ConID  "
        cErrMsg = modCommon.GetExecuteNonQuery(cSql)
        'รายละเอียด
        cSql = "SELECT * from pLegalContract ct INNER JOIN
                pLegalDetail AS d ON ct.ConID = d.ConID
                ORDER BY ct.Court "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For Each row As DataRow In dt1.Rows
            statusDetail = ""
            Conid = row.Item("ConID")
            Select Case row.Item("SubStatus")

                Case "1" 'ส่งฟ้อง 
                    Dim suecourt As String = IIf(chkDBNull(row.Item("FSueCourtDetail")), "", "ศาล " + row.Item("FSueCourtDetail"))
                    Dim CourtDate As String = IIf(chkDBNull(row.Item("FSueCourtDate")), "", " วันที่ศาลนัดฟังคำพิพากษา / เวลา " + ShowDateTH(row.Item("FSueCourtDate")))
                    statusDetail = suecourt + CourtDate + chkDBNull(row.Item("FSueCourtTime"))
                Case "2" 'สืบพยาน
                    cSql = "SELECT   ev.ConId, ev.EviDetail, ev.CourtsID
                     FROM      dbo.pLegalEvidence AS ev INNER JOIN
                                         (SELECT   ConId, MAX(EviSqe) AS sqe
                                          FROM      dbo.pLegalEvidence
                                          GROUP BY ConId) AS ev2 ON ev.ConId = ev2.ConId AND ev.EviSqe = ev2.sqe
                                where  p.ConId='" & Conid & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If Not IsDBNull(dt2.Rows(0).Item("EviDetail")) Then
                        statusDetail = dt2.Rows(0).Item("EviDetail").ToString
                    End If
                    dt2.Dispose()
                Case "3" 'พิพากษา
                    If row.Item("Court") = "10" Then
                        statusDetail = chkDBNull(row.Item("FJudgment"))
                    ElseIf row.Item("Court") = "20" Then
                        statusDetail = chkDBNull(row.Item("AppJudgment"))
                    ElseIf row.Item("Court") = "30" Then
                        statusDetail = chkDBNull(row.Item("SupJudgment"))
                    ElseIf row.Item("Court") = "50" Then
                        Dim CourtDate As String = IIf(chkDBNull(row.Item("PetCourtDate")), "", "วันที่ศาลพิพากษา " + ShowDateTH(row.Item("PetCourtDate")))
                        statusDetail = CourtDate + " " + chkDBNull(row.Item("PetJudRemark"))
                    End If

                Case "4" 'ยึดทรัพย์
                    statusDetail = chkDBNull(row.Item("SeizureDetail"))
                Case "5" 'บังคับคดี

                Case "6", "7", "32", "42" 'โจทย์ยื่นอุทธรณ์,โจทย์ยื่นแก้อุทธรณ์,จำเลยยื่นอุทธรณ์,จำเลยยื่นแก้อุทธรณ์
                    If row.Item("Court") = "50" Then
                        Dim suecourt As String = IIf(chkDBNull(row.Item("FSueCourtDetail")), "", "ศาล " + row.Item("FSueCourtDetail"))
                        Dim CourtDate As String = IIf(chkDBNull(row.Item("FSueCourtDate")), "", " วันที่ศาลนัดฟังคำพิพากษา / เวลา " + ShowDateTH(row.Item("FSueCourtDate")))
                        statusDetail = suecourt + CourtDate + chkDBNull(row.Item("FSueCourtTime"))
                    Else
                        cSql = "SELECT   ConID, LawStep, CASE WHEN DateAppeal = '' THEN '' ELSE 'วันที่ยื่นฎีกา ' + CONVERT(VARCHAR(10), DATEADD(yyyy, 543, DateAppeal), 103) 
                                     END + ' ข้อหา ' + Plaint + ' ศาล ' + CourtName + ' ' + CASE WHEN CourtDate = '' THEN '' 
                                     ELSE ' วันที่ศาลนัดฟังคำพิพากษา / เวลา ' + CONVERT(VARCHAR(10), DATEADD(yyyy, 543, CourtDate), 103) END + ' ' + CourtTime AS LawDetail
                                        FROM      dbo.plegalLawsuit 
                                    where  ConID='" & Conid & "' and LawStep='" & row.Item("SubStatus") & "' and LawType='A'"
                        dt2 = modCommon.GetExecuteDataTable1(cSql)
                        If Not IsDBNull(dt2.Rows(0).Item("LawDetail")) Then
                            statusDetail = dt2.Rows(0).Item("LawDetail").ToString
                        End If
                        dt2.Dispose()
                    End If


                Case "8" 'ขายทอดตลาด

                Case "9" 'ปิดบัญชี

                Case "10" 'สืบทรัพย์
                    cSql = " SELECT   ig.ConID, ig.InvEvidence, ig.InvRemark
                     FROM      dbo.pLegalInvestigate AS ig INNER JOIN
                                         (SELECT   ConID, MAX(InvEvidence) AS TDate
                                          FROM      dbo.pLegalInvestigate
                                          GROUP BY ConID) AS ig2 ON ig.ConID = ig2.ConID AND ig.InvEvidence = ig2.TDate
                    where  ig.ConID='" & Conid & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If Not IsDBNull(dt2.Rows(0).Item("InvRemark")) Then
                        statusDetail = dt2.Rows(0).Item("InvRemark").ToString
                    End If
                    dt2.Dispose()
                Case "11" 'คืนเงินเกินหนี้

                Case "12", "13" 'ฟ้องล้มละลาย,ยื่นฟ้องล้มละลาย/เจ้าหนี้อื่นยื่นฟ้อง

                Case "14" 'ยื่นคำขอรับชำระหนี้

                Case "15" 'นัดตรวจคำขอรับชำระหนี้

                Case "16" 'นัดประชุมเจ้าหนี้ครั้งแรก

                Case "17" 'จพท.รายงานศาลขอให้ลูกหนี้ล้มละลาย

                Case "18" 'จพท.รายงานขอให้ออกหมายจับลูกหนี้

                Case "19" 'ลูกหนี้ขอประนอมหนี้
                    cSql = " SELECT   p.ConId, p.ComTranDate, CASE ComProcedure WHEN '1' THEN 'ก่อนฟ้อง' WHEN '2' THEN 'หลังฟ้อง' ELSE '' END AS ComPro
                     FROM      dbo.pLegalCompounding AS p INNER JOIN
                                         (SELECT   ConId, MAX(ComTranDate) AS TDate
                                          FROM      dbo.pLegalCompounding
                                          GROUP BY ConId) AS p2 ON p.ConId = p2.ConId AND p.ComTranDate = p2.TDate
										  where  p.ConId='" & Conid & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If Not IsDBNull(dt2.Rows(0).Item("ComPro")) Then
                        statusDetail = dt2.Rows(0).Item("ComPro").ToString
                    End If
                    dt2.Dispose()
                Case "20" 'ยื่นคำร้องขอฟื้นฟูกิจการและแผนต่าศาล

                Case "21", "31", "33", "34" 'โจทก์ยื่นแก้ฎีกา,ส่งฟ้องศาลฎีกา/ถูกส่งฟ้องศาลฎีกา,โจทก์ยื่นฎีกา,จำเลยยื่นฎีกา
                    If row.Item("Court") = "50" Then

                    Else
                        cSql = "SELECT   ConID, LawStep, CASE WHEN DateAppeal = '' THEN '' ELSE 'วันที่ยื่นฎีกา ' + CONVERT(VARCHAR(10), DATEADD(yyyy, 543, DateAppeal), 103) 
                                     END + ' ข้อหา ' + Plaint + ' ศาล ' + CourtName + ' ' + CASE WHEN CourtDate = '' THEN '' 
                                     ELSE ' วันที่ศาลนัดฟังคำพิพากษา / เวลา ' + CONVERT(VARCHAR(10), DATEADD(yyyy, 543, CourtDate), 103) END + ' ' + CourtTime AS LawDetail
                                        FROM      dbo.plegalLawsuit 
                                    where  ConID='" & Conid & "' and LawStep='" & row.Item("SubStatus") & "' and LawType='P' "
                        dt2 = modCommon.GetExecuteDataTable1(cSql)
                        If Not IsDBNull(dt2.Rows(0).Item("LawDetail")) Then
                            statusDetail = dt2.Rows(0).Item("LawDetail").ToString
                        End If
                        dt2.Dispose()
                    End If

                Case "22" 'ศาลนัดไต่สวนคำร้อง (ศาลรับคำร้อง)
                    cSql = "SELECT   nq.ConId, nq.InTranDate, nq.InDatail
                     FROM      dbo.pLegalInquisitorial AS nq INNER JOIN
                                         (SELECT   ConId, MAX(InTranDate) AS TDate
                                          FROM      dbo.pLegalInquisitorial
                                          GROUP BY ConId) AS nq2 ON nq.ConId = nq2.ConId AND nq.InTranDate = nq2.TDate
                                where  nq.ConId='" & Conid & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If Not IsDBNull(dt2.Rows(0).Item("ComPro")) Then
                        statusDetail = dt2.Rows(0).Item("ComPro").ToString
                    End If
                    dt2.Dispose()
                Case "23" 'ขายทรัพย์
                    cSql = "SELECT   sp1.ConID, sp1.SaleDate, 'ผู้ซื้อ ' + sp1.SaleBuyer + ' ยอดหนี้ตามคำพิพากษา ' + FORMAT(sp1.AmountRefund, 'N0') + ' ได้รับชำระหนี้ ' 
                            + FORMAT(sp1.PayOffDebt, 'N0') + ' ยอดหนี้คงเหลือ ' + FORMAT(sp1.BalanceDebt, 'N0') AS Buyer
                     FROM      dbo.pLegalSaleProperty AS sp1 INNER JOIN
                                         (SELECT   ConID, MAX(SaleDate) AS TDate
                                          FROM      dbo.pLegalSaleProperty
                                          GROUP BY ConID) AS sp2 ON sp1.ConID = sp2.ConID AND sp1.SaleDate = sp2.TDate
                                where  sp1.ConID='" & Conid & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If Not IsDBNull(dt2.Rows(0).Item("Buyer")) Then
                        statusDetail = dt2.Rows(0).Item("Buyer").ToString
                    End If
                    dt2.Dispose()
                Case "24" 'จพท.เรียกลูกหนี้มาให้การสอบสวนเกี่ยวกับทรัพย์สิน

                Case "25" 'จพท.มีคำสั่ง

                Case "26" 'ผู้ทำแผนเข้าจัดการทรัพย์สินของลูกหนี้

                Case "28" 'ยื่นขอรับเงินตามแผน(ดำเนินการสำเร็จตามแผน)

                Case "29" 'ศาลนัดพิจารนา(ดำเนินการไม่สำเร็จตามแผน)

                Case "30" 'เจ้าพนักงานบังคับคดีทำบัญชีรับ-จ่าย เสร็จ
                    Dim Pay As String = IIf(chkDBNull(row.Item("PayOf")), "", "จ่ายให้ บริษัท ฯ " + row.Item("PayOf"))
                    statusDetail = Pay
                Case "35" 'ปิดคดี

                Case "36" 'ศาลมีคำสั่งให้ลูกหนี้เป็นบุคคลล้มละลาย

                Case "37" 'ขายหนี้
                    cSql = "SELECT   ConId, TranDate, CASE WHEN isnull(SellDate, '') = '' THEN '' ELSE ' วันที่ขายหนี้ ' + CONVERT(VARCHAR(10), DATEADD(yyyy, 543, SellDate), 103) END
					+ ' ผู้โอน ' + Transferor + ' ผู้รับโอน ' + Transferee AS SeDetail
                     FROM      dbo.pLegalSellDebt
                     where  ConId='" & Conid & "' "
                    dt2 = modCommon.GetExecuteDataTable1(cSql)
                    If Not IsDBNull(dt2.Rows(0).Item("SeDetail")) Then
                        statusDetail = dt2.Rows(0).Item("SeDetail").ToString
                    End If
                    dt2.Dispose()
                Case "39" 'นัดพิจารณา สืบพยานโจทก์/จำเลย

                Case "40" 'ศาลมีคำสั่งพิทักษ์ทรัพย์เด็ดขาด

                Case "41" 'เลื่อนนัดพิจารณา

                Case "42" 'จำเลยยื่นแก้อุทธรณ์

                Case "43" 'โจทก์ยื่นคัดคำค้านฎีกา

                Case "44" 'ลูกหนี้ยื่นคำร้องขอฟื้นฟู

                Case "45" 'ศาลสั่งรับคำร้องและนัดไต่สวน

                Case "46" 'ศาลไม่รับคำร้อง

                Case "47" 'ตั้งเรื่องขับไล่
                    statusDetail = chkDBNull(row.Item("EvictionDetail"))
                Case "48" 'ขับไล่-มีผู้ร้องแสดงอำนาจพิเศษ
                    statusDetail = chkDBNull(row.Item("RemarkPetit"))
                Case "49" 'ขับไล่-ไม่มีผู้ร้องแสดงอำนาจพิเศษ
                    statusDetail = chkDBNull(row.Item("RemarkNoPetit"))
                Case "50" 'ส่งมอบการครอบครอง
                    Dim CourtDate As String = IIf(chkDBNull(row.Item("PetCourtDate")), "", "วันที่ศาลพิพากษา " + ShowDateTH(row.Item("PetCourtDate")))
                    statusDetail = CourtDate + " " + chkDBNull(row.Item("PetJudRemark"))
                Case Else

            End Select
            If statusDetail <> "" Then
                cSql = " UPDATE C SET LDetail='" & statusDetail & "' 
                            FROM Tmp_LegalStatusDetail WHERE ConID='" & Trim(Conid) & "' "
                cErrMsg = modCommon.GetExecuteNonQuery(cSql)
            End If

        Next
    End Sub

    Private Sub txtConID_LostFocus(sender As Object, e As EventArgs) Handles txtConID.LostFocus
        'M00.001 / 2561
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs)
        RefreshListView()
    End Sub

    Private Sub btnlistContractNo_Click(sender As Object, e As EventArgs)
        Dim frm As New frmFindData
        frm.GroupID = "Find CIFContract"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtCIFNo.Text = frm.FindId
            txtCustName.Text = frm.FindName
            txtConID.Text = frm.ConID
            ShowContract(txtConID.Text)
            Genout()
        End If
    End Sub
End Class