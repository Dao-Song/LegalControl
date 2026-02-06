Imports CrystalDecisions.CrystalReports.Engine

Public Class frmGenConExp
    Dim seleItem As ListViewItem
    Dim cCommAmtAF As String = ""
    Dim as_SysDate As String = Now.ToString("yyyyMMdd", engDateFormat)
    Dim SelectedDrawStats As String = ""
    Dim _FindId As String

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub frmGenConExp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If FindId = "EXPENSE" Then
            LabelHead2.Text = "  Loan Drawdown Entry (Paid) "

            PanelChqInfo.Enabled = True
            btnReverse.Visible = False
            txtPaidNo.Enabled = False

            MaskPaid.Enabled = True
            cmdFindBor.Enabled = False
            txtAccNo.Enabled = False
            btnPrintChq.Visible = False
            btnRecal.Visible = True

        ElseIf FindId = "APPROVEdraw" Then
            LabelHead2.Text = "  Approve Loan Drawdown "

            LockTopPanel()
            MaskExp.Enabled = False
            MaskStart.Enabled = False
            PanelPaid.Enabled = True
            btnReverse.Visible = False
            btnPrintChq.Visible = True
            btnRecal.Visible = True


        ElseIf FindId = "REVERSEdraw" Then
            LabelHead2.Text = "  Reverse Approve Drawdown "

            PanelChqInfo.Enabled = False
            PanelPaid.Enabled = False
            DgvPaid.Columns(11).Visible = False
            btnSave.Enabled = False
            btnReverse.Visible = True
            btnVoucher.Enabled = False
            btnPrintChq.Enabled = False
            btnPrintChq.Visible = False
            btnRecal.Visible = True

        ElseIf FindId = "QUERYdraw" Then
            LabelHead2.Text = "  QUERY Loan Drawdown "

            PanelChqInfo.Enabled = False
            PanelPaid.Enabled = False
            DgvPaid.Columns(11).Visible = False
            btnSave.Enabled = False
            btnReverse.Visible = False
            btnPrintChq.Visible = True
            If DgvPaid.Rows.Count > 0 Then
                btnPrintChq.Enabled = True
            Else
                btnPrintChq.Enabled = False
            End If
            btnRecal.Visible = True

        End If

    End Sub

    Private Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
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

    Private Sub MaskPrevDate_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskPrevDate.MouseDown
        If MaskPrevDate.Checked = False Then ClsDTP(MaskPrevDate)
    End Sub

    Private Sub MaskPrevDate_ValueChanged(sender As Object, e As EventArgs) Handles MaskPrevDate.ValueChanged
        If MaskPrevDate.Checked = False Then
            MaskPrevDate.CustomFormat = " "
            MaskPrevDate.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskPrevDate.Value.Year
            Dim yTH As String = ""
            MaskPrevDate.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskPrevDate.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskPrevDate.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskExp_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskExp.MouseDown
        If MaskExp.Checked = False Then ClsDTP(MaskExp)
    End Sub

    Private Sub MaskExp_ValueChanged(sender As Object, e As EventArgs) Handles MaskExp.ValueChanged
        If MaskExp.Checked = False Then
            MaskExp.CustomFormat = " "
            MaskExp.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskExp.Value.Year
            Dim yTH As String = ""
            MaskExp.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskExp.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskExp.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskPaid_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskPaid.MouseDown
        If MaskPaid.Checked = False Then ClsDTP(MaskPaid)
    End Sub

    Private Sub MaskPaid_ValueChanged(sender As Object, e As EventArgs) Handles MaskPaid.ValueChanged
        If MaskPaid.Checked = False Then
            MaskPaid.CustomFormat = " "
            MaskPaid.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskPaid.Value.Year
            Dim yTH As String = ""
            MaskPaid.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskPaid.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskPaid.CustomFormat = yTH
        End If
    End Sub


    Private Sub MaskPNStart_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskPNStart.MouseDown
        If MaskPNStart.Checked = False Then ClsDTP(MaskPNStart)
    End Sub

    Private Sub MaskPNStart_ValueChanged(sender As Object, e As EventArgs) Handles MaskPNStart.ValueChanged
        If MaskPNStart.Checked = False Then
            MaskPNStart.CustomFormat = " "
            MaskPNStart.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskPNStart.Value.Year
            Dim yTH As String = ""
            MaskPNStart.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskPNStart.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskPNStart.CustomFormat = yTH
        End If
    End Sub

    Private Sub MaskPNExp_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskPNExp.MouseDown
        If MaskPNExp.Checked = False Then ClsDTP(MaskPNExp)
    End Sub

    Private Sub MaskPNExp_ValueChanged(sender As Object, e As EventArgs) Handles MaskPNExp.ValueChanged
        If MaskPNExp.Checked = False Then
            MaskPNExp.CustomFormat = " "
            MaskPNExp.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskPNExp.Value.Year
            Dim yTH As String = ""
            MaskPNExp.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskPNExp.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskPNExp.CustomFormat = yTH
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

    Private Sub ShowChq()
        Dim dti As New DataTable
        Dim bankname As String = ""
        Dim xMaxSeq As String = ""
        Dim i As Integer = 0

        DgvDraw.Rows.Clear()
        With DgvDraw

            cSql = "select Max(SeqNo) as Seq from pAppDrawdown where AppID ='" & lblAppID.Text & "'"
            dt2 = GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                xMaxSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))
            End If

            If FindId = "EXPENSE" Then
                'And Recstatus ='N' 
                cSql = "Select * from  pAppDrawdown where AppID='" & lblAppID.Text & "'"
            ElseIf FindId = "APPROVEdraw" Then
                cSql = "Select * from  pAppDrawdown where AppID='" & lblAppID.Text & "'"
                'cSql = "SELECT  * From pAppDrawdown as a left join  pAppContract as b on a.AppID = b.AppID  where a.AppID='" & lblAppID.Text & "' and  a.Recstatus <> 'A' "
            Else
                cSql = "Select * from  pAppDrawdown where AppID='" & lblAppID.Text & "' "
                btnSave.Enabled = False
            End If

            dti = GetExecuteDataTable1(cSql)
            For i = 0 To dti.Rows.Count - 1

                Dim cnewdate1 As String = ""
                Dim cDate1 As String = ""
                If Not IsDBNull(dti.Rows(i).Item("EventDate")) Then
                    Dim dDate As Date = CDate(dti.Rows(i).Item("EventDate"))
                    cDate1 = dDate.ToString("yyyyMMdd", engDateFormat)
                    cnewdate1 = ShowDateTH(cDate1)
                Else
                    cnewdate1 = ""
                End If

                Dim cnewdate2 As String = ""
                Dim cDate2 As String = ""
                If Not IsDBNull(dti.Rows(i).Item("PreviousDrawDate")) Then
                    Dim dDate As Date = CDate(dti.Rows(i).Item("PreviousDrawDate"))
                    cDate2 = dDate.ToString("yyyyMMdd", engDateFormat)
                    cnewdate2 = ShowDateTH(cDate2)
                Else
                    cnewdate2 = ""
                End If

                If dti.Rows.Count > 0 Then
                    .Rows.Add(dti.Rows(i).Item("SeqNo"), ChkNull(dti.Rows(i).Item("RecStatus")), cnewdate1, (ShowNumber(ChkNull(dti.Rows(i).Item("DrawAmount")))),
                               (ShowNumber(ChkNull(dti.Rows(i).Item("CustExpense")))), (ShowNumber(ChkNull(dti.Rows(i).Item("PreviousDraw")))),
                               cnewdate2)
                End If
                dti.Dispose()
            Next
        End With
    End Sub

    Private Sub ShowAllDrawPaid()
        Dim dti As New DataTable
        Dim bankname As String = ""
        Dim cMaxSeq As String = ""
        Dim i As Integer = 0

        DgvPaid.Rows.Clear()

        cSql = "select MAX(SeqNo) as MaxNo from pAppDrawpaid where AppID='" & Trim(lblAppID.Text) & "' "
        dti = GetExecuteDataTable1(cSql)
        If dti.Rows.Count > 0 Then
            cMaxSeq = IIf(IsDBNull(dti.Rows(0).Item("MaxNo")), 0, dti.Rows(0).Item("MaxNo"))
        Else
            cMaxSeq = 0
        End If

        With DgvPaid

            If FindId = "EXPENSE" Then
                'And Recstatus ='N' 
                cSql = "Select * from  pAppDrawpaid where AppID='" & lblAppID.Text & "'"
            ElseIf FindId = "APPROVEdraw" Then
                cSql = "Select * from  pAppDrawpaid where AppID='" & lblAppID.Text & "'"
                'cSql = "SELECT  * From pAppDrawpaid as a left join  pAppDrawdown as b on a.AppID = b.AppID  where a.AppID='" & lblAppID.Text & "' and  b.Recstatus <> 'A' and a.SeqNo ='" & cMaxSeq & "' "
            Else
                cSql = "Select * from  pAppDrawpaid where AppID='" & lblAppID.Text & "' "
            End If
            'cSql = "Select * from  pAppDrawpaid where AppID='" & lblAppID.Text & "' "
            dti = GetExecuteDataTable1(cSql)
            For i = 0 To dti.Rows.Count - 1

                Dim cnewdate2 As String = ""
                Dim cDate2 As String = ""
                If Not IsDBNull(dti.Rows(i).Item("PaidDate")) Then
                    Dim dDate2 As Date = CDate(dti.Rows(i).Item("PaidDate"))
                    cDate2 = dDate2.ToString("yyyyMMdd", engDateFormat)
                    cnewdate2 = ShowDateTH(cDate2)
                Else
                    cnewdate2 = ""
                End If

                If Not IsDBNull(dti.Rows(i).Item("BankCode")) Then
                    bankname = GetBankName(dti.Rows(i).Item("BankCode"))
                Else
                    bankname = ""
                End If

                If dti.Rows.Count > 0 Then
                    .Rows.Add(dti.Rows(i).Item("SeqNo"), dti.Rows(i).Item("PaidSeq"), ChkNull(dti.Rows(i).Item("PaidBy")),
                              ChkNull(dti.Rows(i).Item("PaidRefNo")), ShowNumber(ChkNull(dti.Rows(i).Item("PaidAmt"))),
                              cnewdate2, ChkNull(dti.Rows(i).Item("ChequeName")), ChkNull(dti.Rows(i).Item("AccountNo")),
                              ChkNull(dti.Rows(i).Item("BankCode")), bankname, ChkNull(dti.Rows(i).Item("Branch")),
                              ChkNull(dti.Rows(i).Item("PayeeAcNo")), ChkNull(dti.Rows(i).Item("PayeeBank")),
                              ChkNull(dti.Rows(i).Item("PayeeBranch")))
                End If
                'If FindId = "APPROVEdraw" Then
                '    DgvPaid.Columns(11).Visible = False
                'End If
                dti.Dispose()
            Next
        End With
    End Sub

    Private Sub ShowSelectDrawPaid()
        Dim dti As New DataTable
        Dim bankname As String = ""
        Dim i As Integer = 0

        DgvPaid.Rows.Clear()
        With DgvPaid

            cSql = "Select * from  pAppDrawpaid where AppID='" & lblAppID.Text & "' and SeqNo='" & txtSeqNo.Text & "' "
            dti = GetExecuteDataTable1(cSql)
            If dti.Rows.Count > 0 Then
                For i = 0 To dti.Rows.Count - 1

                    Dim cnewdate2 As String = ""
                    Dim cDate2 As String = ""
                    If Not IsDBNull(dti.Rows(i).Item("PaidDate")) Then
                        Dim dDate2 As Date = CDate(dti.Rows(i).Item("PaidDate"))
                        cDate2 = dDate2.ToString("yyyyMMdd", engDateFormat)
                        cnewdate2 = ShowDateTH(cDate2)
                    Else
                        cnewdate2 = ""
                    End If

                    If Not IsDBNull(dti.Rows(i).Item("BankCode")) Then
                        bankname = GetBankName(dti.Rows(i).Item("BankCode"))
                    Else
                        bankname = ""
                    End If

                    If dti.Rows.Count > 0 Then
                        .Rows.Add(dti.Rows(i).Item("SeqNo"), dti.Rows(i).Item("PaidSeq"), ChkNull(dti.Rows(i).Item("PaidBy")),
                                  ChkNull(dti.Rows(i).Item("PaidRefNo")), ShowNumber(ChkNull(dti.Rows(i).Item("PaidAmt"))),
                                  cnewdate2, ChkNull(dti.Rows(i).Item("ChequeName")), ChkNull(dti.Rows(i).Item("AccountNo")),
                                  ChkNull(dti.Rows(i).Item("BankCode")), bankname, ChkNull(dti.Rows(i).Item("Branch")),
                                  ChkNull(dti.Rows(i).Item("PayeeAcNo")), ChkNull(dti.Rows(i).Item("PayeeBank")),
                                  ChkNull(dti.Rows(i).Item("PayeeBranch")))
                    End If
                    dti.Dispose()
                Next
            Else
                DgvPaid.Rows.Clear()
            End If
        End With
    End Sub

    Private Sub ShowPN()
        Dim dti As New DataTable
        Dim i As Integer = 0
        Dim bankname As String = ""

        DgvPN.Rows.Clear()
        With DgvPN

            cSql = "Select * from  pAppPN where ConID='" & lblConID.Text & "' and DrawdownSeq='" & txtPNDrawSeq.Text & "' "
            dti = GetExecuteDataTable1(cSql)
            For i = 0 To dti.Rows.Count - 1

                Dim cnewdate1 As String = ""
                Dim cDate1 As String = ""
                If Not IsDBNull(dti.Rows(i).Item("PnIssueDate")) Then
                    Dim dDate1 As Date = CDate(dti.Rows(i).Item("PnIssueDate"))
                    cDate1 = dDate1.ToString("yyyyMMdd", engDateFormat)
                    cnewdate1 = ShowDateTH(cDate1)
                Else
                    cnewdate1 = ""
                End If

                Dim cnewdate2 As String = ""
                Dim cDate2 As String = ""
                If Not IsDBNull(dti.Rows(i).Item("PnExpiryDate")) Then
                    Dim dDate2 As Date = CDate(dti.Rows(i).Item("PnExpiryDate"))
                    cDate2 = dDate2.ToString("yyyyMMdd", engDateFormat)
                    cnewdate2 = ShowDateTH(cDate2)
                Else
                    cnewdate2 = ""
                End If

                Dim cnewdate3 As String = ""
                Dim cDate3 As String = ""
                If Not IsDBNull(dti.Rows(i).Item("PnCloseDate")) Then
                    Dim dDate3 As Date = CDate(dti.Rows(i).Item("PnCloseDate"))
                    cDate3 = dDate3.ToString("yyyyMMdd", engDateFormat)
                    cnewdate3 = ShowDateTH(cDate3)
                Else
                    cnewdate3 = ""
                End If

                If dti.Rows.Count > 0 Then
                    .Rows.Add(dti.Rows(i).Item("DrawdownSeq"), ChkNull(dti.Rows(i).Item("PnNo")), ShowNumber(ChkNull(dti.Rows(i).Item("PnAmt"))),
                              cnewdate1, cnewdate2)
                End If
                dti.Dispose()
            Next
        End With
    End Sub

    Private Sub GetBank()
        Dim cDBTable As String = "mBank"
        Dim cFieldID As String = "BankID"
        Dim cFieldName As String = "BankName"
        cSql = "Select 0,'' " & cFieldID & " ,'' " & cFieldName & " Union " _
            & "Select 1," & cFieldID & ",BankID +' :'+ BankName " & cFieldName & " from " & cDBTable
        ds1 = GetExecuteDataSet(cSql)
        CmbBank.DataSource = ds1.Tables(0)
        CmbBank.ValueMember = cFieldID
        CmbBank.DisplayMember = cFieldName
        ds1.Dispose()
    End Sub

    Public Sub LoadApp(as_Code As String)
        Dim dtc As New DataTable
        Dim GetName As String = ""

        lblAppID.Text = as_Code
        GetBank()
        GetCollHire()

        ClsDTP(MaskStart)
        ClsDTP(MaskExp)
        ClsDTP(MaskDraw)
        ClsDTP(MaskPaid)
        ClsDTP(MaskPNStart)
        ClsDTP(MaskPNExp)
        ClsDTP(MaskFirstPay)
        ClsDTP(MaskPrevDate)

        If FindId = "APPROVEdraw" Then btnSave.Text = "Approve"

        '     '''แก้เป็น pAppdrawdown จาก pappcontract
        cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            lblAppID.Text = ChkNull(dtc.Rows(0).Item("AppID").ToString)
            lblConID.Text = ChkNull(dtc.Rows(0).Item("ConID").ToString)

            If Not IsDBNull(dtc.Rows(0).Item("StartDate")) Then
                MaskStart.Checked = True
                MaskStart.Value = dtc.Rows(0).Item("StartDate")
            Else
                ClsDTP(MaskStart)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("ExpiryDate")) Then
                MaskExp.Checked = True
                MaskExp.Value = dtc.Rows(0).Item("ExpiryDate")
            Else
                ClsDTP(MaskExp)
            End If

            If Not IsDBNull(dtc.Rows(0).Item("FirstPayDate")) Then
                MaskFirstPay.Checked = True
                MaskFirstPay.Value = dtc.Rows(0).Item("FirstPayDate")
            Else
                ClsDTP(MaskFirstPay)
            End If

            lblcustID.Text = ChkNull(dtc.Rows(0).Item("AppCIFNo").ToString)

            If IsDBNull(dtc.Rows(0).Item("DrawDownType")) Then
                CmbDrawType.SelectedIndex = -1
            Else
                CmbDrawType.SelectedIndex = (dtc.Rows(0).Item("DrawDownType"))
            End If

            If IsDBNull(dtc.Rows(0).Item("PaymentType")) Then
                CmbPayType.SelectedIndex = -1
            Else
                CmbPayType.SelectedIndex = (dtc.Rows(0).Item("PaymentType"))
            End If

            lblPayPeriod.Text = ChkNull(dtc.Rows(0).Item("PayIntPeriod").ToString)

            If IsDBNull(dtc.Rows(0).Item("CollAcceptCode")) Or dtc.Rows(0).Item("CollAcceptCode") = "" Then
                CmbCollReq.SelectedIndex = -1
            Else
                CmbCollReq.SelectedValue = (dtc.Rows(0).Item("CollAcceptCode"))
            End If

            If CmbCollReq.SelectedValue = "04" Then
                btnPNDet.Visible = True
            Else
                btnPNDet.Visible = False
            End If

            lblLoAmount.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("LoanAmount").ToString), 2)
            lblLoBal.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("LoanBalance").ToString), 2)
            lblDrawAmount.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("TotalDraw").ToString), 2)

            lblLoanMonth.Text = ChkNull(dtc.Rows(0).Item("LoanMonth").ToString)

            lblIntCur.Text = ShowNumber(ChkNull(dtc.Rows(0).Item("CurIntRate").ToString), 2)
            lblPeriodDay.Text = ChkNull(dtc.Rows(0).Item("DayofPayment").ToString)

        End If

        InitChq()

    End Sub

    Private Sub InitChq()

        If CmbDrawType.SelectedIndex = 0 Then
            txtSeqNo.Text = 1
            CmbPayBy.SelectedIndex = -1
            txtPaidNo.Text = ""
            MaskPaid.Text = ""
            txtChqName.Text = ""
            txtAccNo.Text = ""
            txtSeqNo.Enabled = False
            txtBranch.Text = ""
            CmbBank.SelectedIndex = -1

            ShowChq()
            ShowAllDrawPaid()

        ElseIf CmbDrawType.SelectedIndex <> 0 Then
            CmbPayBy.SelectedIndex = -1
            txtPaidNo.Text = ""
            txtPaidAmount.Text = ""
            MaskPaid.Text = ""
            txtChqName.Text = ""
            txtSeqNo.Enabled = True
            txtAccNo.Text = ""
            txtBranch.Text = ""
            CmbBank.SelectedIndex = -1

            ShowChq()
            ShowAllDrawPaid()
            If DgvDraw.Rows.Count > 0 Then
                With DgvDraw
                    For i As Integer = 0 To DgvDraw.Rows.Count - 1
                        If .Rows(i).Cells(1).Value = "A" Then
                            MaskFirstPay.Enabled = False
                        End If
                    Next i
                End With
            End If

        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If MaskFirstPay.Checked = False Then
            MsgBox("Please Insert First Payment Date", MsgBoxStyle.Information)
            MaskFirstPay.Focus()
            Exit Sub
        End If

        Dim bSaveAmt As Integer = 0
        If FindId = "APPROVEdraw" Then
            For i = 0 To DgvPaid.RowCount - 1
                bSaveAmt = bSaveAmt + ChkNumber(DgvPaid.Rows(i).Cells(4).Value)


                If DgvPaid.Rows(i).Cells(2).Value <> "2 Transfer" And DgvPaid.Rows(i).Cells(2).Value <> "5 Bahtnet" Then

                    If DgvPaid.Rows(i).Cells(3).Value = "" Then
                        MsgBox("Please Insert Cheque / Reference No. ", MsgBoxStyle.Information)
                        txtPaidNo.Focus()
                        Exit Sub
                    End If

                    If DgvPaid.Rows(i).Cells(4).Value = "" Then
                        MsgBox("Please Insert Paid Amount ", MsgBoxStyle.Information)
                        txtPaidAmount.Focus()
                        Exit Sub
                    End If

                    If DgvPaid.Rows(i).Cells(5).Value = "" Then
                        MsgBox("Please Select Paid Date ", MsgBoxStyle.Information)
                        MaskPaid.Focus()
                        Exit Sub
                    End If

                    If DgvPaid.Rows(i).Cells(6).Value = "" Then
                        MsgBox("Please Insert Cheque Name ", MsgBoxStyle.Information)
                        txtChqName.Focus()
                        Exit Sub
                    End If

                    If DgvPaid.Rows(i).Cells(7).Value = "" Then
                        MsgBox("Please Insert Account No. ", MsgBoxStyle.Information)
                        txtAccNo.Focus()
                        Exit Sub
                    End If

                    If DgvPaid.Rows(i).Cells(8).Value = "" Then
                        MsgBox("Please Select Bank ", MsgBoxStyle.Information)
                        CmbBank.Focus()
                        Exit Sub
                    End If

                    If DgvPaid.Rows(i).Cells(10).Value = "" Then
                        MsgBox("Please Insert Branch. ", MsgBoxStyle.Information)
                        txtBranch.Focus()
                        Exit Sub
                    End If
                End If

                If DgvPaid.Rows(i).Cells(2).Value = "2 Transfer" Then
                    If DgvPaid.Rows(i).Cells(7).Value = "" Then
                        MsgBox("Please Insert Account No. ", MsgBoxStyle.Information)
                        txtAccNo.Focus()
                        Exit Sub
                    End If

                    If DgvPaid.Rows(i).Cells(4).Value = "" Then
                        MsgBox("Please Insert Paid Amount ", MsgBoxStyle.Information)
                        txtPaidAmount.Focus()
                        Exit Sub
                    End If
                End If
                If DgvPaid.Rows(i).Cells(2).Value = "5 Bahtnet" Then
                    If DgvPaid.Rows(i).Cells(4).Value = "" Then
                        MsgBox("Please Insert Paid Amount ", MsgBoxStyle.Information)
                        txtPaidAmount.Focus()
                        Exit Sub
                    End If
                End If
            Next i
        End If
        Dim aDraw As Boolean
        Dim cLastRow As Integer
        Dim cThisDrawStats As String = ""
        Dim cThisConStatus As String = ""

        Dim xDrawDate As String = ""
        Dim xFirstDraw As String = ""

        If MaskDraw.Checked = True Then
            xDrawDate = MaskDraw.Value.ToString("yyyyMMdd", engDateFormat)
        End If
        If MaskFirstPay.Checked = True Then
            xFirstDraw = MaskFirstPay.Value.ToString("yyyyMMdd", engDateFormat)
        End If


        cLastRow = DgvDraw.Rows.Count - 1

        cSql = "select * from pAppDrawdown where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & txtSeqNo.Text & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cThisDrawStats = dt1.Rows(0).Item("RecStatus")
        End If
        dt1.Dispose()

        cSql = "select * from pAppContract where AppID='" & Trim(lblAppID.Text) & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cThisConStatus = dt1.Rows(0).Item("ConStatus")
        End If
        dt1.Dispose()
        ''เพิ่มเช็คว่าเป็นเบิกจ่ายหลายครั้งใช้อันเดิมแต่ถ้าเป็นเบิกจ่ายครั้งเดียวให้เช็คว่าเป็น N , G ไหมถ้าเป็นให้เซฟทับได้แต่ถ้าไม่ให้ล็อคปุ่มเซฟไปเลยแล้วเด้งออก
        If CmbDrawType.SelectedIndex = 0 Then
            If xFirstDraw And xDrawDate <> "" Then
                If ChkNumber(xDrawDate) > ChkNumber(xFirstDraw) Then
                    MsgBox("Please Do Not Insert Drawdown Date more than FirstPay Date", MsgBoxStyle.Information)
                    MaskDraw.Focus()
                    Exit Sub
                End If
            End If
            If FindId = "EXPENSE" Then
                If SelectedDrawStats <> "N" And SelectedDrawStats <> "G" Then
                    MsgBox("Please Select The New Drawdown To Save", MsgBoxStyle.Information)
                    DgvDraw.Focus()
                    Exit Sub
                End If
            End If
        ElseIf CmbDrawType.SelectedIndex <> 0 Then
            If DgvDraw.Rows.Count > 1 Then
                If FindId = "EXPENSE" Then
                    If cThisDrawStats = "" And DgvDraw.Rows(cLastRow).Cells(1).Value <> "A" Then
                        MsgBox("Please Approve The Last Drawdown First", MsgBoxStyle.Information)
                        DgvDraw.Focus()
                        Exit Sub
                    End If
                End If
            ElseIf DgvDraw.Rows.Count <= 1 Then
                If cThisDrawStats <> "" Then
                    If cThisDrawStats <> "N" And cThisDrawStats <> "G" Then
                        MsgBox("Please Select The New Drawdown To Save", MsgBoxStyle.Information)
                        btnSave.Enabled = False
                        DgvDraw.Focus()
                        Exit Sub
                    End If
                End If
            End If
        End If

        If Trim(txtSeqNo.Text) = "" Then
            MsgBox("Please Insert Or Select the Seq No. ", MsgBoxStyle.Information)
            txtSeqNo.Focus()
            Exit Sub
        End If


        Dim xCheckVal As String = ""
        Dim xCheck As Boolean = False
        If FindId = "APPROVEdraw" Then
            If DgvDraw.Rows.Count > 0 Then
                For a As Integer = 0 To DgvDraw.Rows.Count - 1
                    If xCheck = False Then
                        xCheckVal = DgvDraw.Rows(a).Cells(1).Value
                        If xCheckVal = "A" Then
                            xCheck = True
                        End If
                    End If
                Next
            End If

            If xCheck = False Then
                If cThisConStatus <> "L" Then
                    MsgBox("Please Complete Juristic Contract Before Approve Drawdown", MsgBoxStyle.Information)
                    Exit Sub
                End If
            End If

            If ChkNumber(bSaveAmt) <> ChkNumber(txtTotalNet.Text) Then
                MsgBox("Please Insert Total Paid Drawdown Equal To Total Net Amount", MsgBoxStyle.Information)
                DgvPaid.Focus()
                Exit Sub
            End If
        End If

        If lblLoBal.Text <> "" Then
            If cThisDrawStats <> "R" Then
                If CmbCollReq.SelectedValue <> "04" Then
                    If CDec(ChkNumber(txtDrawAmt.Text)) + CDec(ChkNumber(lblDrawAmount.Text)) > CDec(ChkNumber(lblLoAmount.Text)) Then
                        MsgBox("Total Drawdown is More than LoanAmount", MsgBoxStyle.Information)
                        txtDrawAmt.Focus()
                        Exit Sub
                    End If
                ElseIf CmbCollReq.SelectedValue = "04" Then
                    If CDec(ChkNumber(txtDrawAmt.Text)) + CDec(ChkNumber(lblLoBal.Text)) > CDec(ChkNumber(lblLoAmount.Text)) Then
                        MsgBox("Total Drawdown is More than LoanAmount", MsgBoxStyle.Information)
                        txtDrawAmt.Focus()
                        Exit Sub
                    End If
                End If
            End If
        End If

        If lblLoBal.Text <> "" Then
            If cThisDrawStats <> "R" Then
                If CmbCollReq.SelectedValue <> "04" Then
                    If CDec(ChkNumber(txtDrawAmt.Text)) + CDec(ChkNumber(lblDrawAmount.Text)) > CDec(ChkNumber(lblLoAmount.Text)) Then
                        MsgBox("Total Drawdown is More than LoanAmount", MsgBoxStyle.Information)
                        txtDrawAmt.Focus()
                        Exit Sub
                    End If
                ElseIf CmbCollReq.SelectedValue = "04" Then
                    If CDec(ChkNumber(txtDrawAmt.Text)) + CDec(ChkNumber(lblLoBal.Text)) > CDec(ChkNumber(lblLoAmount.Text)) Then
                        MsgBox("Total Drawdown is More than LoanAmount", MsgBoxStyle.Information)
                        txtDrawAmt.Focus()
                        Exit Sub
                    End If
                End If
            End If
        End If

            If lblLoBal.Text = "" Then
            If CDec(ChkNumber(txtDrawAmt.Text)) > CDec(ChkNumber(lblLoAmount.Text)) Then
                MsgBox("This Drawdown is More than LoanAmount", MsgBoxStyle.Information)
                txtDrawAmt.Focus()
                Exit Sub
            End If
        End If

        If Trim(txtDrawAmt.Text) = "" Then
            MsgBox("Please Insert This Drawdown Amount ", MsgBoxStyle.Information)
            txtDrawAmt.Focus()
            Exit Sub
        End If

        If FindId = "EXPENSE" Then
            If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        ElseIf FindId = "APPROVEdraw" Then
            If MsgBox("Confirm to Approve?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor

        Dim cEvent As String = ""
        Dim cUpdate As String = ""
        Dim cRecEntry As String = ""
        Dim cRecApp As String = ""
        Dim cAppstats As String = ""
        Dim transDate As String = ""
        Dim cAppStatsDraw As String = ""
        Dim fPayDate As String = ""
        Dim fPayforGen As String = ""
        Dim cPreviousDate As String = ""
        Dim cAppvDate As String = ""

        If MaskPaid.Checked = True Then
            transDate = MaskPaid.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskDraw.Checked = True Then
            cEvent = MaskDraw.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskFirstPay.Checked = True Then
            fPayDate = MaskFirstPay.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskPrevDate.Checked = True Then
            cPreviousDate = MaskPrevDate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim cExpDate As String = ""
        Dim cStartDate As String = ""

        If MaskExp.Checked = True Then
            cExpDate = MaskExp.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskStart.Checked = True Then
            cStartDate = MaskStart.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        cRecEntry = "N"
        cRecApp = "A"
        cAppstats = "D"
        cAppStatsDraw = "W"

        cUpdate = GetSaveDate()

        Dim Seq As String = ""
        Dim CardSeq As Integer = 0
        Dim cCheckRollback As Boolean

        Try
            BeginTran()
            cCheckRollback = True
            If FindId = "EXPENSE" Then

                cSql = "select * from pAppDrawdown where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & Trim(txtSeqNo.Text) & "'"
                dt1 = GetExecuteDataTable1(cSql)
                If dt1.Rows.Count = 0 Then

                    cSql = "insert into pAppDrawdown (AppID,SeqNo,ConID,EventDate,RecStatus,LoanBalance,DrawAmount,
                            CustExpense,UpdateDate,UpdateUser) values ('" & Trim(lblAppID.Text) & "','" & Trim(txtSeqNo.Text) & "','" _
                            & Trim(lblConID.Text) & "'," & IIf(cEvent = "", "null", "'" & cEvent & "'") & ",'" & Trim(cRecEntry) & "','" _
                            & ChkNumber(lblLoBal.Text) & "','" & ChkNumber(txtDrawAmt.Text) & "','" _
                            & ChkNumber(txtCusExpen.Text) & "','" & Trim(cUpdate) & "','" & Trim(cUserID) & "')"
                    GetExecuteNonQueryTran(cSql)

                Else
                    '''' balance
                    cSql = "update pAppDrawdown set Eventdate=" & IIf(cEvent = "", "null", "'" & cEvent & "'") & ",RecStatus='" & Trim(cRecEntry) & "'," _
                        & "LoanBalance='" & ChkNumber(lblLoBal.Text) & "',DrawAmount='" & ChkNumber(txtDrawAmt.Text) & "'," _
                        & "CustExpense='" & ChkNumber(txtCusExpen.Text) & "',ConID='" & Trim(lblConID.Text) & "'," _
                        & "UpdateDate='" & Trim(cUpdate) & "',UpdateUser='" & Trim(cUserID) & "'" _
                        & " where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & Trim(txtSeqNo.Text) & "' "
                    GetExecuteNonQueryTran(cSql)

                End If

                If txtSeqNo.Text <> 1 Then
                    cSql = "update pAppContract set LastIntDate=" & IIf(cEvent = "", "null", "'" & cEvent & "'") & " " _
                        & " where ConID='" & Trim(lblConID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)

                ElseIf txtSeqNo.Text = 1 Then
                    '04/10/2021 เพิ่มอัพเดท lasypaydate
                    cSql = "update pAppContract set FirstPayDate=" & IIf(fPayDate = "", "null", "'" & fPayDate & "'") & ",IntStartDate=" & IIf(cEvent = "", "null", "'" & cEvent & "'") & "," _
                    & "LastIntDate=" & IIf(cEvent = "", "null", "'" & cEvent & "'") & ",LastPayDate=" & IIf(cEvent = "", "null", "'" & cEvent & "'") & " " _
                    & " where ConID='" & Trim(lblConID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)
                End If

                cSql = "Delete pAppDrawpaid where AppID ='" & lblAppID.Text & "' and SeqNo='" & txtSeqNo.Text & "' "
                GetExecuteNonQueryTran(cSql)

                Dim dSeq As String = ""
                Dim dPSeq As String = ""
                Dim dPayBy As String = ""
                Dim dChqNo As String = ""
                Dim dPAmt As String = ""
                Dim dDate As String = ""
                Dim dChqName As String = ""
                Dim dAccNo As String = ""
                Dim dBank As String = ""
                Dim dBranch As String = ""
                Dim dPayAC As String = ""
                Dim dPayBank As String = ""
                Dim dPayBranch As String = ""

                For i = 0 To DgvPaid.RowCount - 1
                    If IsDBNull(DgvPaid.Rows(i).Cells(0).Value) = True Then
                        dSeq = ""
                    Else
                        dSeq = DgvPaid.Rows(i).Cells(0).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(1).Value) = True Then
                        dPSeq = ""
                    Else
                        dPSeq = DgvPaid.Rows(i).Cells(1).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(2).Value) = True Then
                        dPayBy = ""
                    Else
                        dPayBy = DgvPaid.Rows(i).Cells(2).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(3).Value) = True Then
                        dChqNo = ""
                    Else
                        dChqNo = DgvPaid.Rows(i).Cells(3).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(4).Value) = True Then
                        dPAmt = ""
                    Else
                        dPAmt = DgvPaid.Rows(i).Cells(4).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(5).Value) = True Or (DgvPaid.Rows(i).Cells(5).Value) = "" Then
                        dDate = ""
                    Else
                        Dim dOldDate As String = DgvPaid.Rows(i).Cells(5).Value
                        dOldDate = (Mid(dOldDate, 7, 4) - 543) & "-" & Mid(dOldDate, 4, 2) & "-" & Mid(dOldDate, 1, 2)
                        dDate = dOldDate
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(6).Value) = True Then
                        dChqName = ""
                    Else
                        dChqName = DgvPaid.Rows(i).Cells(6).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(7).Value) = True Then
                        dAccNo = ""
                    Else
                        dAccNo = DgvPaid.Rows(i).Cells(7).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(8).Value) = True Then
                        dBank = ""
                    Else
                        dBank = DgvPaid.Rows(i).Cells(8).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(10).Value) = True Then
                        dBranch = ""
                    Else
                        dBranch = DgvPaid.Rows(i).Cells(10).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(11).Value) = True Then
                        dPayAC = ""
                    Else
                        dPayAC = DgvPaid.Rows(i).Cells(11).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(12).Value) = True Then
                        dPayBank = ""
                    Else
                        dPayBank = DgvPaid.Rows(i).Cells(12).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(13).Value) = True Then
                        dPayBranch = ""
                    Else
                        dPayBranch = DgvPaid.Rows(i).Cells(13).Value
                    End If

                    cSql = "insert into pAppDrawpaid (AppID,SeqNo,PaidSeq,ConID,PaidBy,PaidAmt,PaidRefNo,PaidDate,ChequeName,
                            BankCode,Branch,AccountNo,PayeeAcNo,PayeeBank,PayeeBranch) values ('" & Trim(lblAppID.Text) & "','" _
                            & Trim(dSeq) & "','" & Trim(dPSeq) & "','" & Trim(lblConID.Text) & "','" & Trim(dPayBy) & "','" _
                            & (ChkNumber(dPAmt)) & "','" & Trim(dChqNo) & "'," _
                            & IIf(dDate = "", "null", "'" & dDate & "'") & ",'" & Trim(dChqName) & "','" & Trim(dBank) & "','" _
                            & Trim(dBranch) & "','" & Trim(dAccNo) & "','" & Trim(dPayAC) & "','" & Trim(dPayBank) & "','" _
                            & Trim(dPayBranch) & "')"
                    GetExecuteNonQueryTran(cSql)
                Next i

            End If

            If FindId = "APPROVEdraw" Then

                Dim cTotal As Double
                Dim cTotal2 As Double
                Dim CDesc As String = ""
                Dim ConStats As String = ""

                ConStats = "A"
                cTotal = ChkNumber(txtDrawAmt.Text) + ChkNumber(lblDrawAmount.Text)
                cTotal2 = ChkNumber(txtDrawAmt.Text) + ChkNumber(lblLoBal.Text)

                Dim cDraw As String = ""
                Dim cDDate As Date
                Dim cNewDDate As String = ""
                Dim cSeqOld As String = ""
                Dim dtd As New DataTable



                If cThisDrawStats <> "R" Then

                    cSql = "update pAppContract set AppStatus='" & Trim(cAppstats) & "',ConStatus ='" & Trim(ConStats) & "', " _
                         & "TotalDraw='" & Math.Round(cTotal, 2) & "',FirstPayDate ='" & fPayDate & "',IntStartDate ='" & cEvent & "', " _
                         & "LastPayDate='" & cEvent & "', LastIntDate='" & cEvent & "', TopUpAmount=0 ," _
                         & "LoanBalance='" & Math.Round(cTotal2, 2) & "',ExpiryDate=" & IIf(cExpDate = "", "null", "'" & cExpDate & "'") & ", " _
                         & "StartDate=" & IIf(cStartDate = "", "null", "'" & cStartDate & "'") & " " _
                         & " where ConID='" & Trim(lblConID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)

                    cSql = "select * from pAppDrawdown where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & Trim(txtSeqNo.Text) & "'"
                    dt1 = GetExecuteDataTable1(cSql)
                    If dt1.Rows.Count > 0 Then

                        If ChkNumber(txtSeqNo.Text) >= 2 Then
                            cSeqOld = ChkNumber(txtSeqNo.Text) - 1
                            cSql = "select * from pAppDrawdown where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & cSeqOld & "'"
                            dtd = GetExecuteDataTable1(cSql)
                            If dtd.Rows.Count > 0 Then
                                cDraw = ChkNumber(dtd.Rows(0).Item("DrawAmount"))
                                cDDate = dtd.Rows(0).Item("EventDate")
                                cNewDDate = cDDate.ToString("yyyy/MM/dd", engDateFormat)
                            End If
                        Else
                            cDraw = ""
                            cNewDDate = ""
                        End If

                        cSql = "update pAppDrawdown set RecStatus='" & Trim(cRecApp) & "'," _
                        & "PreviousDraw='" & cDraw & "',PreviousDrawDate=" & IIf(cNewDDate = "", "null", "'" & cNewDDate & "'") & ", " _
                         & "ApproveUser='" & cUserID & "',ApproveDate=" & IIf(GetSaveDate() = "", "null", "'" & GetSaveDate() & "'") & " " _
                        & "where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & Trim(txtSeqNo.Text) & "' "
                        GetExecuteNonQueryTran(cSql)


                    End If
                Else
                    cSql = "update pAppContract set AppStatus='" & Trim(cAppstats) & "',ConStatus ='" & Trim(ConStats) & "'" _
                         & ",ExpiryDate=" & IIf(cExpDate = "", "null", "'" & cExpDate & "'") & "," _
                         & "StartDate=" & IIf(cStartDate = "", "null", "'" & cStartDate & "'") & "," _
                         & "TotalDraw='" & Math.Round(cTotal, 2) & "',LoanBalance ='" & Math.Round(cTotal2, 2) & "' " _
                         & " where ConID='" & Trim(lblConID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)

                    cSql = "update pAppDrawdown set RecStatus='" & Trim(cRecApp) & "',UpdateDate='" & Trim(cUpdate) & "" _
                     & "',PreviousDrawDate=" & IIf(cNewDDate = "", "null", "'" & cNewDDate & "'") & ", " _
                     & "ApproveUser='" & cUserID & "',ApproveDate=" & IIf(GetSaveDate() = "", "null", "'" & GetSaveDate() & "'") & " " _
                     & "where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & Trim(txtSeqNo.Text) & "' "
                    GetExecuteNonQueryTran(cSql)
                End If

                cSql = "Delete pAppDrawpaid where AppID ='" & lblAppID.Text & "' and SeqNo='" & txtSeqNo.Text & "' "
                GetExecuteNonQueryTran(cSql)

                Dim dSeq As String = ""
                Dim dPSeq As String = ""
                Dim dPayBy As String = ""
                Dim dChqNo As String = ""
                Dim dPAmt As String = ""
                Dim dDate As String = ""
                Dim dChqName As String = ""
                Dim dAccNo As String = ""
                Dim dBank As String = ""
                Dim dBranch As String = ""

                For i = 0 To DgvPaid.RowCount - 1
                    If IsDBNull(DgvPaid.Rows(i).Cells(0).Value) = True Then
                        dSeq = ""
                    Else
                        dSeq = DgvPaid.Rows(i).Cells(0).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(1).Value) = True Then
                        dPSeq = ""
                    Else
                        dPSeq = DgvPaid.Rows(i).Cells(1).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(2).Value) = True Then
                        dPayBy = ""
                    Else
                        dPayBy = DgvPaid.Rows(i).Cells(2).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(3).Value) = True Then
                        dChqNo = ""
                    Else
                        dChqNo = DgvPaid.Rows(i).Cells(3).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(4).Value) = True Then
                        dPAmt = ""
                    Else
                        dPAmt = DgvPaid.Rows(i).Cells(4).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(5).Value) = True Or (DgvPaid.Rows(i).Cells(5).Value) = "" Then
                        dDate = ""
                    Else
                        Dim dOldDate As String = DgvPaid.Rows(i).Cells(5).Value
                        dOldDate = (Mid(dOldDate, 7, 4) - 543) & "-" & Mid(dOldDate, 4, 2) & "-" & Mid(dOldDate, 1, 2)
                        dDate = dOldDate
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(6).Value) = True Then
                        dChqName = ""
                    Else
                        dChqName = DgvPaid.Rows(i).Cells(6).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(7).Value) = True Then
                        dAccNo = ""
                    Else
                        dAccNo = DgvPaid.Rows(i).Cells(7).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(8).Value) = True Then
                        dBank = ""
                    Else
                        dBank = DgvPaid.Rows(i).Cells(8).Value
                    End If
                    If IsDBNull(DgvPaid.Rows(i).Cells(10).Value) = True Then
                        dBranch = ""
                    Else
                        dBranch = DgvPaid.Rows(i).Cells(10).Value
                    End If

                    cSql = "insert into pAppDrawpaid (AppID,SeqNo,PaidSeq,ConID,PaidBy,PaidAmt,PaidRefNo,PaidDate,ChequeName,
                            BankCode,Branch,AccountNo) values ('" & Trim(lblAppID.Text) & "','" & Trim(dSeq) & "','" & Trim(dPSeq) & "','" _
                    & Trim(lblConID.Text) & "','" & Trim(dPayBy) & "','" & (ChkNumber(dPAmt)) & "','" & Trim(dChqNo) & "'," _
                    & IIf(dDate = "", "null", "'" & dDate & "'") & ",'" & Trim(dChqName) & "','" & Trim(dBank) & "','" _
                    & Trim(dBranch) & "','" & Trim(dAccNo) & "')"
                    GetExecuteNonQueryTran(cSql)
                Next i

                If cThisDrawStats <> "R" Then
                    cSql = "select max(SeqNo) as Seq from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "'"
                    dt2 = GetExecuteDataTable1(cSql)

                    If dt2.Rows.Count > 0 Then CardSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))

                    Dim Edate As String = ""
                    If cEvent = "" Then
                        Edate = ""
                    Else
                        Edate = Replace(cEvent, "/", "")
                    End If

                    CardSeq = CardSeq + 1
                    CDesc = "Approve Drawdown Amount No. " & Trim(txtSeqNo.Text)
                    cSql = "insert into pAppCardEvent (AppID ,ConID, SeqNo, EventDate, EventName, EventAmount, EventInterest, PaidReNo, PaidDesc,
                            UserDate,UserBy) values ('" _
                            & Trim(lblAppID.Text) & "','" & Trim(lblConID.Text) & "'," & CardSeq & ", '" & Edate & "','Approve Drawdown'," _
                            & ChkNumber(txtDrawAmt.Text) & ",0,'','" & Trim(CDesc) & "','" & Trim(cUpdate) & "','" & Trim(cUserID) & "')"
                    GetExecuteNonQueryTran(cSql)
                    btnSave.Enabled = False

                End If
            End If
            CommitTran()

            ShowChq()
            cCheckRollback = False

            If FindId = "EXPENSE" Then  'FindId = "APPROVEdraw" 
                Dim cFirstdate As String = ""
                Dim STDate As String = MaskDraw.Value.ToString("yyyy/MM/dd", engDateFormat)
                Dim ExpDate As String = MaskExp.Value.ToString("yyyy/MM/dd", engDateFormat)
                Dim iFirstPayDate As String = ""

                iFirstPayDate = MaskFirstPay.Value.ToString("yyyy/MM/dd", engDateFormat)
                cFirstdate = Replace(iFirstPayDate, "/", "")
                STDate = Replace(STDate, "/", "")
                ExpDate = Replace(ExpDate, "/", "")
                lblPeAmount.Text = 0

                If txtSeqNo.Text = "1" Then
                    GenInterestDate(Trim(lblAppID.Text), Trim(lblConID.Text), STDate, ExpDate, cFirstdate, lblPeriodDay.Text, CmbPayType.SelectedIndex, ChkNumber(lblPeAmount.Text), "CONF")
                    'ส่ง draw amount , drawdate ,
                    GenDailyAccrue(Trim(lblAppID.Text), Trim(lblConID.Text), ChkNumber(txtDrawAmt.Text), ChkNumber(lblLoanMonth.Text),
                              ChkNumber(lblIntCur.Text), STDate, ExpDate, cFirstdate, "CONF")
                Else
                    Dim aaDate As String = MaskDraw.Value.ToString("dd/MM/yyyy")
                    Dim TmpFrom As String = ""
                    Dim DrawAmt As Double = CDec(ChkNumber(txtDrawAmt.Text))

                    TmpFrom = Mid(aaDate, 7, 4) & Mid(aaDate, 4, 2) & Mid(aaDate, 1, 2)
                    If Val(Mid(aaDate, 7, 4)) > 2500 Then TmpFrom = Val(Mid(aaDate, 7, 4)) - 543 & Mid(aaDate, 4, 2) & Mid(aaDate, 1, 2)
                    'GenDailyAccrueRecal 
                    GenDailyAccrueRecal(Trim(lblConID.Text), TmpFrom, DrawAmt, "DRAWDOWN", 0)
                End If
                '''
                cSql = "Delete pAppIntCalulate_Hist Where AppID = '" & Trim(lblAppID.Text) & "'  And  AppSeq = 0 "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

                cSql = "Insert into  pAppIntCalulate_Hist  " &
                            "Select   '" & Trim(lblAppID.Text) & "',0,*  From pAppIntCalulate Where AppID = '" & Trim(lblAppID.Text) & "'  "
                cErrMsg &= modCommon.GetExecuteNonQuery(cSql)
            End If

            MsgBox("Save Completed", MsgBoxStyle.Information)
            Me.Cursor = Cursors.Default
            If cThisDrawStats = "R" Then
                btnSave.Enabled = False
                PanelPaid.Enabled = False
            End If
            InitChq()
        Catch ex As Exception
            If cCheckRollback = True Then
                RollbackTran()
            End If
            Me.Cursor = Cursors.Default
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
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
            If yearTH < 2500 Then yearTH = MaskDraw.Value.Year + 543

            yTH = "dd/MM/" & yearTH & ""
            MaskDraw.CustomFormat = yTH
        End If
    End Sub

    Private Sub txtCusExpen_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCusExpen.KeyPress
        e.Handled = KeyNumber(txtCusExpen.Text, e)
    End Sub
    Private Sub txtPaidSeq_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPaidSeq.KeyPress
        e.Handled = KeyNumber(txtPaidSeq.Text, e)
    End Sub
    Private Sub txtDrawThis_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDrawAmt.KeyPress
        e.Handled = KeyNumber(txtDrawAmt.Text, e)
    End Sub
    Private Sub txtPaidAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPaidAmount.KeyPress
        e.Handled = KeyNumber(txtPaidAmount.Text, e)
    End Sub
    Private Sub txtChqAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTotalNet.KeyPress
        e.Handled = KeyNumber(txtTotalNet.Text, e)
    End Sub
    Private Sub txtSeqNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSeqNo.KeyPress
        e.Handled = KeyNumber(txtSeqNo.Text, e)
    End Sub
    Private Sub LockTopPanel()
        lblConID.Enabled = False
        lblAppID.Enabled = False
        CmbDrawType.Enabled = False
        txtCustName.Enabled = False
        lblLoAmount.Enabled = False
        lblLoBal.Enabled = False
        lblDrawAmount.Enabled = False
        txtDrawAmt.Enabled = False
        txtCusExpen.Enabled = False
        txtSeqNo.Enabled = False
        MaskDraw.Enabled = False
        MaskFirstPay.Enabled = False
        CmbCollReq.Enabled = False
        btnPNDet.Enabled = False
        lblPrevAmt.Enabled = False
        MaskPrevDate.Enabled = False
    End Sub
    Private Sub DgvDraw_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDraw.CellDoubleClick
        Dim cPaid As String = ""
        Dim cPaid2 As String = ""

        If DgvDraw.Rows.Count = 0 Then Exit Sub

        If e.RowIndex = -1 Then Exit Sub

        With DgvDraw.CurrentRow
            txtSeqNo.Text = .Cells(0).Value.ToString
            If txtSeqNo.Text <> "" Then
                ShowSelectDrawPaid()
                If DgvPaid.Rows.Count <= 0 Then
                    txtPaidSeq.Text = ""
                    CmbPayBy.SelectedIndex = -1
                    txtPaidNo.Text = ""
                    txtPaidAmount.Text = ""
                    ClsDTP(MaskPaid)
                    txtChqName.Text = ""
                    txtAccNo.Text = ""
                    CmbBank.SelectedIndex = -1
                    txtBranch.Text = ""
                    txtChqACNo.Text = ""
                    txtChqBank.Text = ""
                    txtChqBranch.Text = ""
                End If
            End If
            If FindId = "EXPENSE" Then
                MaskExp.Enabled = False
                MaskStart.Enabled = False
                If .Cells(1).Value.ToString = "A" Or .Cells(1).Value.ToString = "R" Then
                    PanelChqInfo.Enabled = False
                    PanelPaid.Enabled = False
                    DgvPaid.Columns(14).Visible = False
                    btnSave.Enabled = False
                ElseIf .Cells(1).Value.ToString = "C" Then
                    txtTotalNet.Enabled = False
                    txtCusExpen.Enabled = False
                    txtDrawAmt.Enabled = False
                    PanelPaid.Enabled = False
                    DgvPaid.Columns(14).Visible = False
                    btnSave.Enabled = True
                Else
                    PanelChqInfo.Enabled = True
                    PanelPaid.Enabled = True
                    DgvPaid.Columns(14).Visible = True
                    btnSave.Enabled = True
                    ''newfix seq>2 = maskfirstdate = false
                    If ChkNumber(txtSeqNo.Text) >= 2 Then
                        MaskFirstPay.Enabled = False
                    Else
                        MaskFirstPay.Enabled = True
                    End If
                    txtTotalNet.Enabled = True
                    txtCusExpen.Enabled = True
                    txtDrawAmt.Enabled = True
                End If
            ElseIf FindId = "APPROVEdraw" Then
                ' 161164 paid แก้ไขได้

                If .Cells(1).Value.ToString = "A" Then
                    LockTopPanel()
                    PanelPaid.Enabled = False
                    DgvPaid.Columns(14).Visible = False
                    btnSave.Enabled = False
                Else
                    LockTopPanel()
                    PanelPaid.Enabled = True
                    DgvPaid.Columns(14).Visible = True
                    btnSave.Enabled = True
                    MaskExp.Enabled = True
                    MaskStart.Enabled = True
                End If
            ElseIf FindId = "QUERYdraw" Then
                PanelChqInfo.Enabled = False
                PanelPaid.Enabled = False
                DgvPaid.Columns(14).Visible = False
                btnSave.Enabled = False
            End If
            SelectedDrawStats = .Cells(1).Value.ToString
            If SelectedDrawStats <> "G" Then
                If .Cells(2).Value.ToString = "" Then
                    MaskDraw.Text = ""
                Else
                    MaskDraw.Text = GridReadDate(.Cells(2).Value.ToString)
                End If
            ElseIf SelectedDrawStats = "G" Then
                ClsDTP(MaskDraw)
            End If

            txtDrawAmt.Text = .Cells(3).Value.ToString
            txtCusExpen.Text = .Cells(4).Value.ToString
            lblPrevAmt.Text = .Cells(5).Value.ToString
            If .Cells(6).Value.ToString = "" Then
                MaskPrevDate.Text = ""
            Else
                MaskPrevDate.Text = GridReadDate(.Cells(6).Value.ToString)
            End If


        End With

    End Sub

    Private Sub DgvPaid_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPaid.CellDoubleClick
        Dim cPaid As String = ""
        Dim cPaid2 As String = ""

        If DgvPaid.Rows.Count = 0 Then Exit Sub
        If e.RowIndex = -1 Then Exit Sub

        With DgvPaid.CurrentRow
            txtselectrow.Text = .Index
            txtSeqNo.Text = ChkNull(.Cells(0).Value.ToString)
            txtPaidSeq.Text = ChkNull(.Cells(1).Value.ToString)

            cPaid = ChkNull(.Cells(2).Value.ToString)
            cPaid = Mid(cPaid, 1, 1)
            If cPaid = "1" Then
                cPaid2 = "0"
            ElseIf cPaid = "2" Then
                cPaid2 = "1"
            ElseIf cPaid = "3" Then
                cPaid2 = "2"
            ElseIf cPaid = "4" Then
                cPaid2 = "3"
            ElseIf cPaid = "5" Then
                cPaid2 = "4"
            Else
                cPaid2 = -1
            End If
            CmbPayBy.SelectedIndex = ChkNull(cPaid2)
            If cPaid = "1" Then
                btnPrintChq.Enabled = True
            Else
                btnPrintChq.Enabled = False
            End If

            txtPaidNo.Text = ChkNull(.Cells(3).Value.ToString)

            txtPaidAmount.Text = ChkNull(.Cells(4).Value.ToString)
            txtoldval.Text = ChkNull(.Cells(4).Value.ToString)

            If .Cells(5).Value.ToString = "" Then
                MaskPaid.Text = ""
            Else
                MaskPaid.Text = GridReadDate(.Cells(5).Value.ToString)
            End If

            txtChqName.Text = ChkNull(.Cells(6).Value.ToString)
            txtAccNo.Text = ChkNull(.Cells(7).Value.ToString)

            CmbBank.SelectedValue = ChkNull(.Cells(8).Value.ToString)
            txtBranch.Text = ChkNull(.Cells(10).Value.ToString)
            If IsDBNull(.Cells(11).Value.ToString) = True Then
                txtChqACNo.Text = ""
            Else
                txtChqACNo.Text = ChkNull(.Cells(11).Value.ToString)
            End If
            If IsDBNull(.Cells(12).Value.ToString) = True Then
                txtChqBank.Text = ""
            Else
                txtChqBank.Text = ChkNull(.Cells(12).Value.ToString)
            End If
            If IsDBNull(.Cells(13).Value.ToString) = True Then
                txtChqBranch.Text = ""
            Else
                txtChqBranch.Text = ChkNull(.Cells(13).Value.ToString)
            End If

        End With
    End Sub

    Private Sub DgvPaid_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPaid.CellContentClick

        If DgvPaid.Rows.Count = 0 Then Exit Sub
        If e.RowIndex = -1 And e.ColumnIndex = 14 Then Exit Sub

        If e.ColumnIndex = 14 Then
            If MsgBox("Confirm to Delete?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

            DgvPaid.Rows.RemoveAt(e.RowIndex)
            txtPaidSeq.Text = ""
            CmbPayBy.SelectedIndex = -1
            txtPaidNo.Text = ""
            txtPaidAmount.Text = ""
            ClsDTP(MaskPaid)
            txtChqName.Text = ""
            txtAccNo.Text = ""
            CmbBank.SelectedIndex = -1
            txtBranch.Text = ""
        End If
    End Sub

    Private Sub txtseqno_LostFocus(sender As Object, e As EventArgs) Handles txtSeqNo.LostFocus
        If ChkNumber(txtSeqNo.Text) >= 2 Then
            MaskFirstPay.Enabled = False
        Else
            MaskFirstPay.Enabled = True
        End If

        If DgvDraw.Rows.Count > 0 Then
            With DgvDraw
                For i As Integer = 0 To DgvDraw.Rows.Count - 1
                    If .Rows(i).Cells(1).Value = "A" And ChkNumber(txtSeqNo.Text) = .Rows(i).Cells(0).Value Then
                        MsgBox("This Seq No. Has Already Approve Please Insert New one", MsgBoxStyle.Information)
                        txtSeqNo.Text = ""
                        MaskFirstPay.Enabled = False
                        Exit Sub
                    End If
                Next i
            End With
        End If

        If txtSeqNo.Text <> "" Then
            ShowSelectDrawPaid()
        Else
            ShowAllDrawPaid()
        End If

    End Sub

    Private Sub txtChqAmt_LostFocus(sender As Object, e As EventArgs) Handles txtTotalNet.LostFocus
        txtTotalNet.Text = ShowNumber(ChkNumber(txtTotalNet.Text), 2)
    End Sub
    Private Sub txtPaidAmount_LostFocus(sender As Object, e As EventArgs) Handles txtPaidAmount.LostFocus

        txtPaidAmount.Text = ShowNumber(ChkNumber(txtPaidAmount.Text), 2)
        If txtPaidAmount.Text <> "" Then
            If CDec(ChkNumber(txtPaidAmount.Text)) > CDec(ChkNumber(txtTotalNet.Text)) Then
                MsgBox("Please Do Not Insert Pay Amount More Than Net Amount", MsgBoxStyle.Information)
                txtPaidAmount.Text = ""
                Exit Sub
            End If
        End If
    End Sub

    Private Sub lblcustID_TextChanged(sender As Object, e As EventArgs) Handles lblcustID.TextChanged
        Dim dtc As New DataTable

        cSql = "select * from View_Customer Where Cust_Code='" & Trim(lblcustID.Text) & "' "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtCustName.Text = ChkNull(dtc.Rows(0).Item("CustFullName").ToString)
        End If


    End Sub

    Private Sub btnVoucher_Click(sender As Object, e As EventArgs) Handles btnVoucher.Click
        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""
        Dim rptName As String = ""
        rptName = "rptMemoDrawDown.rpt"
        rptCond = "{View_Drawdown.ConID}='" & lblConID.Text & "' "

        frmReport.PrintReportMemo(rptName, rptCond)
        frmReport.ShowDialog()

        Me.Cursor = Cursors.Default
    End Sub

    Private Sub cmdFindBor_Click(sender As Object, e As EventArgs) Handles cmdFindBor.Click
        Dim frmFind As New frmFindCompany
        frmFind.FindId = FindId
        Dim result As DialogResult = frmFind.ShowDialog()
        If result = DialogResult.OK Then
            txtAccNo.Text = frmFind.FindColl
            CmbBank.SelectedValue = frmFind.FindCIF
            txtBranch.Text = frmFind.FindIDCard
            txtAccNo.Focus()
        End If
    End Sub

    Private Sub btnInsertPaid_Click(sender As Object, e As EventArgs) Handles btnInsertPaid.Click

        If Trim(txtSeqNo.Text) = "" Then
            MsgBox("Please Insert the Drawdown Seq No. ", MsgBoxStyle.Information)
            txtSeqNo.Focus()
            Exit Sub
        End If

        If Trim(txtPaidSeq.Text) = "" Then
            MsgBox("Please Insert the Paid Seq No. ", MsgBoxStyle.Information)
            txtPaidSeq.Focus()
            Exit Sub
        End If

        If Trim(CmbPayBy.SelectedIndex) = -1 Then
            MsgBox("Please Select Payment By ", MsgBoxStyle.Information)
            CmbPayBy.Focus()
            Exit Sub
        End If

        If Trim(txtPaidAmount.Text) = "" Then
            MsgBox("Please Insert Paid Amount ", MsgBoxStyle.Information)
            txtPaidAmount.Focus()
            Exit Sub
        End If

        If MaskPaid.Checked = False Then
            MsgBox("Please Insert Paid Date", MsgBoxStyle.Information)
            MaskPaid.Focus()
            Exit Sub
        End If

        If FindId = "APPROVEdraw" Then
            If CmbPayBy.SelectedItem <> "2 Transfer" And CmbPayBy.SelectedItem <> "5 Bahtnet" Then

                If Trim(txtPaidNo.Text) = "" Then
                    MsgBox("Please Insert Cheque / Reference No. ", MsgBoxStyle.Information)
                    txtPaidNo.Focus()
                    Exit Sub
                End If

                If Trim(txtPaidAmount.Text) = "" Then
                    MsgBox("Please Insert Paid Amount ", MsgBoxStyle.Information)
                    txtPaidAmount.Focus()
                    Exit Sub
                End If

                If Trim(MaskPaid.Checked) = False Then
                    MsgBox("Please Select Paid Date ", MsgBoxStyle.Information)
                    MaskPaid.Focus()
                    Exit Sub
                End If

                If Trim(txtChqName.Text) = "" Then
                    MsgBox("Please Insert Cheque Name ", MsgBoxStyle.Information)
                    txtChqName.Focus()
                    Exit Sub
                End If

                If Trim(txtAccNo.Text) = "" Then
                    MsgBox("Please Insert Account No. ", MsgBoxStyle.Information)
                    txtAccNo.Focus()
                    Exit Sub
                End If

                If Trim(CmbBank.SelectedIndex) = -1 Then
                    MsgBox("Please Select Bank ", MsgBoxStyle.Information)
                    CmbBank.Focus()
                    Exit Sub
                End If

                If Trim(txtBranch.Text) = "" Then
                    MsgBox("Please Insert Branch. ", MsgBoxStyle.Information)
                    txtBranch.Focus()
                    Exit Sub
                End If
            End If

            If CmbPayBy.SelectedItem = "2 Transfer" Then
                If Trim(txtAccNo.Text) = "" Then
                    MsgBox("Please Insert Account No. ", MsgBoxStyle.Information)
                    txtAccNo.Focus()
                    Exit Sub
                End If

                If Trim(txtPaidAmount.Text) = "" Then
                    MsgBox("Please Insert Paid Amount ", MsgBoxStyle.Information)
                    txtPaidAmount.Focus()
                    Exit Sub
                End If
            End If
            If CmbPayBy.SelectedItem = "5 Bahtnet" Then
                If Trim(txtPaidAmount.Text) = "" Then
                    MsgBox("Please Insert Paid Amount ", MsgBoxStyle.Information)
                    txtPaidAmount.Focus()
                    Exit Sub
                End If
            End If
        End If

        Dim cBankval As String = ""
        If CmbBank.Text = "" Then
            cBankval = ""
        Else
            cBankval = CmbBank.SelectedValue
        End If

        Dim total As Integer = 0
        Dim totalAfter As Decimal
        Dim totalOverall As Integer = 0
        Dim cPaidDate As String = ""
        Dim bankname As String = ""

        If MaskPaid.Checked = True Then cPaidDate = DateToGrid(MaskPaid.Value)

        bankname = GetBankName(CmbBank.SelectedValue)

        With DgvPaid

            For i As Integer = 0 To .Rows.Count() - 1
                If .Rows(i).Cells(4).Value <> "" Then
                    totalAfter = totalAfter + .Rows(i).Cells(4).Value
                End If
            Next i

            totalAfter = totalAfter + (ChkNumber(txtPaidAmount.Text) - ChkNumber(txtoldval.Text))

            If totalAfter > ChkNumber(txtTotalNet.Text) Then
                MsgBox("Please Do Not Insert Total Pay Amount More Than Net Amount", MsgBoxStyle.Information)
                txtPaidAmount.Text = ""
                txtPaidAmount.Focus()
                Exit Sub
            End If

            For i As Integer = 0 To .Rows.Count() - 1

                If .Rows(i).Cells(1).Value = txtPaidSeq.Text Then
                    .Rows.RemoveAt(i)
                    Exit For
                End If

            Next i

            .Rows.Add(txtSeqNo.Text, txtPaidSeq.Text, CmbPayBy.SelectedItem, txtPaidNo.Text, txtPaidAmount.Text,
                      cPaidDate, txtChqName.Text, txtAccNo.Text, cBankval, bankname,
                       txtBranch.Text, txtChqACNo.Text, txtChqBank.Text, txtChqBranch.Text)

        End With

        txtPaidSeq.Text = ""
        CmbPayBy.SelectedIndex = -1
        txtPaidNo.Text = ""
        txtPaidAmount.Text = ""
        ClsDTP(MaskPaid)
        txtChqName.Text = ""
        txtAccNo.Text = ""
        CmbBank.SelectedIndex = -1
        txtBranch.Text = ""
        txtChqACNo.Text = ""
        txtChqBank.Text = ""
        txtChqBranch.Text = ""

    End Sub

    Private Sub txtPaidSeq_TextChanged(sender As Object, e As EventArgs) Handles txtPaidSeq.TextChanged
        Dim oldV As String = ""
        With DgvPaid
            For i As Integer = 0 To .Rows.Count() - 1

                If .Rows(i).Cells(1).Value = ChkNumber(txtPaidSeq.Text) Then
                    oldV = .Rows(i).Cells(4).Value                                'Exit For
                End If

            Next i
        End With

        txtoldval.Text = oldV
    End Sub

    Private Sub BtnPrintSum_Click(sender As Object, e As EventArgs) Handles BtnPrintSum.Click
        Me.Cursor = Cursors.WaitCursor
        cSql = "select * from pAppPaymentPaid where ConID='" & lblConID.Text & "'"
        Dim pType As String = ""
        pType = "PAYPAID"
        Dim cFrm As New frmrpLoanIntTable
        If lblConID.Text <> "" Then
            cFrm.PrintReportRDLC(cSql, pType)
        End If
        Me.Cursor = Cursors.Default
        cFrm.ShowDialog()
    End Sub

    Private Sub btnXGenCon_Click(sender As Object, e As EventArgs) Handles btnXGenCon.Click
        PnGenContract.Visible = False
    End Sub

    Private Sub btnPNDet_Click(sender As Object, e As EventArgs) Handles btnPNDet.Click
        PanelPN.Visible = True
        PanelPN.BringToFront()
        PanelPN.Location = New Point(120, 80)
        ShowPN()
    End Sub

    Private Sub btnXPn_Click(sender As Object, e As EventArgs) Handles btnXPn.Click
        PanelPN.Visible = False
    End Sub

    Private Sub btnSavePN_Click(sender As Object, e As EventArgs) Handles btnSavePN.Click

        If Trim(txtSeqNo.Text) = "" Then
            MsgBox("Please Insert the Seq No. ", MsgBoxStyle.Information)
            PanelPN.Visible = False
            txtSeqNo.Focus()
            Exit Sub
        End If

        If Trim(txtDrawAmt.Text) = "" Then
            MsgBox("Please Insert This Drawdown Amount ", MsgBoxStyle.Information)
            txtPNAmt.Focus()
            Exit Sub
        End If

        If CDec(ChkNumber(txtPNAmt.Text)) > CDec(ChkNumber(txtDrawAmt.Text)) Then
            MsgBox("Please Do Not Insert P/N Amount More Than Drawdown Amount ", MsgBoxStyle.Information)
            txtPNAmt.Focus()
            Exit Sub
        End If

        Dim pCreate As String = ""
        Dim pUpdate As String = ""
        Dim pStartDate As String = ""
        Dim pExpDate As String = ""

        If MaskPNStart.Checked = True Then
            pStartDate = MaskPNStart.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If
        If MaskPNExp.Checked = True Then
            pExpDate = MaskPNExp.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        pCreate = "N"
        pUpdate = "U"

        Dim cWait As String = ""
        Dim saveDate As Date
        Dim GetDate As String = GetSaveDate()

        If Format(Now, "yyyy") > 2500 Then
            saveDate = Mid(GetDate, 1, 4) + 543 & Mid(GetDate, 5)              'saveDate = GetDate
        Else
            saveDate = GetDate
        End If
        cWait = saveDate.ToString("yyyy/MM/dd", engDateFormat)

        If MsgBox("Confirm to Save PN?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Try
            BeginTran()

            cSql = "select * from pAppPN where ConID='" & Trim(lblConID.Text) & "' and DrawdownSeq='" & Trim(txtSeqNo.Text) & "' and PnNo='" & Trim(txtPNNo.Text) & "' "
            dt1 = GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then

                cSql = "insert into pAppPN (ConID,DrawdownSeq,PnNo,PnAmt,PnIssueDate,PnExpiryDate,PnStatus,
                            PnCloseDate) values ('" & Trim(lblConID.Text) & "','" & Trim(txtSeqNo.Text) & "','" _
                            & Trim(txtPNNo.Text) & "','" & ChkNumber(txtPNAmt.Text) & "'," & IIf(pStartDate = "", "null", "'" & pStartDate & "'") & "," _
                            & IIf(pExpDate = "", "null", "'" & pExpDate & "'") & ",'" & Trim(pCreate) & "'," _
                            & IIf(cWait = "", "null", "'" & cWait & "'") & ")"
                GetExecuteNonQueryTran(cSql)
            Else
                '''' balance
                cSql = "update pAppPN set PnAmt='" & ChkNumber(txtPNAmt.Text) & "',PnIssueDate=" & IIf(pStartDate = "", "null", "'" & pStartDate & "'") & "," _
                        & "PnExpiryDate=" & IIf(pExpDate = "", "null", "'" & pExpDate & "'") & ",PnStatus='" & Trim(pUpdate) & "'," _
                        & "PnCloseDate=" & IIf(cWait = "", "null", "'" & cWait & "'") & "" _
                       & " where ConID='" & Trim(lblConID.Text) & "' and DrawdownSeq='" & Trim(txtSeqNo.Text) & "' and PnNo='" & Trim(txtPNNo.Text) & "' "
                GetExecuteNonQueryTran(cSql)

            End If

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
            InitChq()
            ShowPN()
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub txtDrawAmt_LostFocus(sender As Object, e As EventArgs) Handles txtDrawAmt.LostFocus
        txtDrawAmt.Text = ShowNumber(ChkNumber(txtDrawAmt.Text), 2)
    End Sub
    Private Sub txtCusExpen_LostFocus(sender As Object, e As EventArgs) Handles txtCusExpen.LostFocus

        txtCusExpen.Text = ShowNumber(ChkNumber(txtCusExpen.Text), 2)

        If txtDrawAmt.Text <> "" Then
            If ChkNumber(txtCusExpen.Text) >= ChkNumber(txtDrawAmt.Text) Then
                MsgBox("Please Do Not Insert Customer Expense Equal or More Than Drawdown Amount ", MsgBoxStyle.Information)
                txtCusExpen.Focus()
                txtCusExpen.Text = ""
                Exit Sub
            End If
        End If

    End Sub

    Private Sub txtDrawAmt_TextChanged(sender As Object, e As EventArgs) Handles txtDrawAmt.TextChanged
        txtTotalNet.Text = ShowNumber(ChkNumber(txtDrawAmt.Text) - ChkNumber(txtCusExpen.Text))
    End Sub

    Private Sub txtCusExpen_TextChanged(sender As Object, e As EventArgs) Handles txtCusExpen.TextChanged
        txtTotalNet.Text = ShowNumber(ChkNumber(txtDrawAmt.Text) - ChkNumber(txtCusExpen.Text))
    End Sub
    Private Sub txtPNAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPNAmt.KeyPress
        e.Handled = KeyNumber(txtPNAmt.Text, e)
    End Sub
    Private Sub txtPNAmt_LostFocus(sender As Object, e As EventArgs) Handles txtPNAmt.LostFocus
        txtPNAmt.Text = ShowNumber(ChkNumber(txtPNAmt.Text), 2)
    End Sub

    Private Sub DgvPN_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPN.CellDoubleClick

        If DgvPN.Rows.Count = 0 Then Exit Sub
        If e.RowIndex = -1 Then Exit Sub

        With DgvPN.CurrentRow

            txtPNDrawSeq.Text = .Cells(0).Value.ToString
            txtPNNo.Text = .Cells(1).Value.ToString
            txtPNAmt.Text = ShowNumber(.Cells(2).Value.ToString)

            If .Cells(3).Value.ToString = "" Then
                MaskPNStart.Text = ""
            Else
                MaskPNStart.Text = GridReadDate(.Cells(3).Value.ToString)
            End If
            If .Cells(4).Value.ToString = "" Then
                MaskPNExp.Text = ""
            Else
                MaskPNExp.Text = GridReadDate(.Cells(4).Value.ToString)
            End If

        End With
    End Sub

    Private Sub btnReverse_Click(sender As Object, e As EventArgs) Handles btnReverse.Click
        'ไปลดยอด แล้วreverse account
        PnReverse.Visible = True
        PnReverse.BringToFront()
        PnReverse.Location = New Point(104, 366)

    End Sub

    Private Sub btnPrintChq_Click(sender As Object, e As EventArgs) Handles btnPrintChq.Click
        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""
        Dim rptName As String = ""
        Dim para1 As String = ""
        Dim paraAmt As String = ""
        Dim paraWord As String = ""
        rptName = "rptCheque.rpt"
        rptCond = "{Temp_DrawdownCheque.UserCode}='" & cUserID & "' and {Temp_DrawdownCheque.ChequeName}='" & txtChqName.Text & "' "
        rptCond = "{Temp_DrawdownCheque.UserCode}='" & cUserID & "' and {Temp_DrawdownCheque.ChequeName}='" & txtChqName.Text & "' "
        ' delete temp where userlogin = usid
        cSql = "Delete Temp_DrawdownCheque where UserCode ='" & cUserID & "' "
        GetExecuteNonQuery(cSql)

        cSql = "Insert into Temp_DrawdownCheque (ChequeName,PaidAmt,PaidDate,UserCode) select ChequeName,PaidAmt,PaidDate,'" & cUserID & "' from view_drawdown where conID='" & lblConID.Text & "' "
        GetExecuteNonQuery(cSql)

        ' insert into temp .... select * from view_drawdown where conID      ' update getamthaiword
        Dim i As Integer = 0
        cSql = "select * from Temp_DrawdownCheque where UserCode ='" & cUserID & "' "
        dt1 = GetExecuteDataTable1(cSql)

        For i = 0 To dt1.Rows.Count - 1
            cSql = "update Temp_DrawdownCheque set AmountWord='" & GetAmtThaiWord(dt1.Rows(i).Item("PaidAmt")) & "'" _
                       & " where UserCode ='" & cUserID & "' and PaidAmt='" & dt1.Rows(i).Item("PaidAmt") & "' "
            GetExecuteNonQuery(cSql)
        Next

        frmReport.PrintReport2(rptName, rptCond)
        frmReport.ShowDialog()

        Me.Cursor = Cursors.Default
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frmFind As New frmSearch
        frmFind.FindCon = lblConID.Text
        frmFind.FindApp = lblAppID.Text
        Dim result As DialogResult = frmFind.ShowDialog()
    End Sub

    Private Sub btnRecal_Click(sender As Object, e As EventArgs) Handles btnRecal.Click
        Dim fPayDate As String = MaskDraw.Value.ToString("yyyy/MM/dd", engDateFormat)

        If CDec(ChkNumber(txtDrawAmt.Text)) <= 0 Then
            MsgBox("Please select  Drawdown to Recal-Interest ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If SelectedDrawStats <> "C" Then
            If MsgBox("Confirm to Recalculate This contract", vbYesNo + vbQuestion) = vbNo Then
                Exit Sub
            End If
        End If

        Dim cFirstdate As String = ""
        Dim STDate As String = MaskDraw.Value.ToString("yyyy/MM/dd", engDateFormat)
        Dim ExpDate As String = MaskExp.Value.ToString("yyyy/MM/dd", engDateFormat)
        Dim FirstDate As String = MaskFirstPay.Value.ToString("yyyy/MM/dd", engDateFormat)
        Dim aaDate As String = MaskDraw.Value.ToString("dd/MM/yyyy")
        Dim TmpFrom As String = ""
        Dim DrawAmt As Double = CDec(ChkNumber(txtDrawAmt.Text))

        Me.Cursor = Cursors.WaitCursor

        cSql = "Update pAppContract  Set LastIntDate = '" & STDate & "' Where ConID = '" & Trim(lblConID.Text) & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        If txtSeqNo.Text = "1" And CDec(ChkNumber(txtDrawAmt.Text)) > 0 Then

            cFirstdate = Replace(fPayDate, "/", "")
            STDate = Replace(STDate, "/", "")
            ExpDate = Replace(ExpDate, "/", "")
            FirstDate = Replace(FirstDate, "/", "")    'cFirstdate
            lblPeAmount.Text = 0
            GenInterestDate(Trim(lblAppID.Text), Trim(lblConID.Text), STDate, ExpDate, FirstDate, lblPeriodDay.Text, CmbPayType.SelectedIndex, ChkNumber(lblPeAmount.Text), "CONF")

            GenDailyAccrue(Trim(lblAppID.Text), Trim(lblConID.Text), ChkNumber(txtDrawAmt.Text), ChkNumber(lblLoanMonth.Text),
                        ChkNumber(lblIntCur.Text), STDate, ExpDate, FirstDate, "CONF-R")
        Else

            TmpFrom = Mid(aaDate, 7, 4) & Mid(aaDate, 4, 2) & Mid(aaDate, 1, 2)
            If Val(Mid(aaDate, 7, 4)) > 2500 Then TmpFrom = Val(Mid(aaDate, 7, 4)) - 543 & Mid(aaDate, 4, 2) & Mid(aaDate, 1, 2)

            GenDailyAccrueRecal(Trim(lblConID.Text), TmpFrom, DrawAmt, "DRAWDOWN", 0)

        End If
        cSql = "Delete pAppIntCalulate_Hist Where AppID = '" & Trim(lblAppID.Text) & "'  And  AppSeq = 0 "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into  pAppIntCalulate_Hist  " &
                            "Select   '" & Trim(lblAppID.Text) & "',0,*  From pAppIntCalulate Where AppID = '" & Trim(lblAppID.Text) & "'  "
        cErrMsg &= modCommon.GetExecuteNonQuery(cSql)

        MsgBox("Recal-Interest Completed", MsgBoxStyle.Information)
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub btnXReverse_Click(sender As Object, e As EventArgs) Handles btnXReverse.Click
        PnReverse.Visible = False
    End Sub

    Private Sub btnReverseConfirm_Click(sender As Object, e As EventArgs) Handles btnReverseConfirm.Click

        Dim CardSeq As Integer = 0
        Dim zDrawCount As Integer = 0
        Dim cEvent As String = ""
        Dim cPrevDate As String = ""
        Dim cPreviousDate As String = ""

        zDrawCount = DgvDraw.Rows.Count

        If MaskPrevDate.Checked = True Then
            cPreviousDate = MaskPrevDate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If txtSeqNo.Text = "" Then
            MsgBox("Please Select Drawdown To Reverse ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If txtDrawAmt.Text = "" Then
            MsgBox("Please Select Drawdown To Reverse ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If ChkNumber(txtSeqNo.Text) <> zDrawCount Then
            MsgBox("Please Select Last Drawdown Before Reverse ", MsgBoxStyle.Information)
            Exit Sub
        End If

        If MaskDraw.Checked = True Then
            cEvent = MaskDraw.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        If MaskPrevDate.Checked = True Then
            cPrevDate = MaskPrevDate.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim aDraw As Boolean

        For i = 0 To DgvDraw.RowCount - 1
            If DgvDraw.Rows(i).Cells(1).Value = "N" Then
                aDraw = True
            Else
                aDraw = False
            End If
            If aDraw = True Then
                MsgBox("Please Approve Drawdown Before Reverse", MsgBoxStyle.Information)
                DgvDraw.Focus()
                Exit Sub
            End If
        Next i
        'reverse only maxseq

        If MsgBox("Confirm to Reverse?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim cAppstats As String = ""
        Dim ConStats As String = ""
        Dim cRecEntry As String = ""

        ConStats = "L"
        'recapp = approve = A none approve = N 
        If rbLoanDraw.Checked = True Then
            cRecEntry = "G"
        ElseIf rbApproveDraw.Checked = True Then
            '171164 reverse to edit paid = R from A
            cRecEntry = "R"
        End If
        cAppstats = "D"

        Dim cTotal As Double
        Dim cTotal2 As Double
        Dim CDesc As String = ""

        If ChkNumber(lblDrawAmount.Text) > ChkNumber(txtDrawAmt.Text) Then
            cTotal = ChkNumber(lblDrawAmount.Text) - ChkNumber(txtDrawAmt.Text)
        Else
            cTotal = ChkNumber(txtDrawAmt.Text) - ChkNumber(lblDrawAmount.Text)
        End If
        If ChkNumber(lblLoBal.Text) > ChkNumber(txtDrawAmt.Text) Then
            cTotal2 = ChkNumber(lblLoBal.Text) - ChkNumber(txtDrawAmt.Text)
        Else
            cTotal2 = ChkNumber(txtDrawAmt.Text) - ChkNumber(lblLoBal.Text)
        End If

        Dim cDraw As String = ""
        Dim cDDate As Date
        Dim cNewDDate As String = ""
        Dim cSeqOld As String = ""
        Dim dtd As New DataTable
        Try
            BeginTran()

            cSql = "select * from pAppDrawdown where AppID='" & Trim(lblAppID.Text) & "'"
            dt1 = GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then

                cDraw = ChkNumber(lblPrevAmt.Text)

                cSql = "update pAppDrawdown set RecStatus='" & Trim(cRecEntry) & "'," _
                            & "PreviousDraw='" & cDraw & "',PreviousDrawDate='" & cPreviousDate & "'" _
                            & "where AppID='" & Trim(lblAppID.Text) & "' and SeqNo='" & Trim(txtSeqNo.Text) & "' "
                    GetExecuteNonQueryTran(cSql)

                    cSql = "update pAppContract set AppStatus='" & Trim(cAppstats) & "',ConStatus ='" & Trim(ConStats) & "', " _
                         & "TotalDraw='" & Math.Round(cTotal, 2) & "',LoanBalance ='" & Math.Round(cTotal2, 2) & "' where ConID='" & Trim(lblConID.Text) & "' "
                    GetExecuteNonQueryTran(cSql)   '',DiscountDate ='" & Trim(TextDiscDate.Text) & "'

                cSql = "select max(SeqNo) as Seq from pAppCardEvent where AppID='" & Trim(lblAppID.Text) & "'"
                    dt2 = GetExecuteDataTable1(cSql)

                    If dt2.Rows.Count > 0 Then CardSeq = IIf(IsDBNull(dt2.Rows(0).Item("Seq")), 0, dt2.Rows(0).Item("Seq"))

                    Dim Edate As String = "" '
                    If cEvent = "" Then
                        Edate = ""
                    Else
                        Edate = Replace(cEvent, "/", "")
                    End If
                    CardSeq = CardSeq + 1
                    CDesc = "Reverse Drawdown No. " & Trim(txtSeqNo.Text)
                    cSql = "insert into pAppCardEvent (AppID,ConID, SeqNo, EventDate, EventName, EventAmount, EventInterest, PaidReNo, PaidDesc) values ('" _
                            & Trim(lblAppID.Text) & "','" & Trim(lblConID.Text) & "'," & CardSeq & ", '" & Edate & "','Reverse Drawdown'," _
                            & ChkNumber(txtDrawAmt.Text) & ",0,'','" & Trim(CDesc) & "')"
                    GetExecuteNonQueryTran(cSql)

                End If
                CommitTran()
            MsgBox("Reverse Completed", MsgBoxStyle.Information)
            btnReverseConfirm.Enabled = False
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnSearchPayee_Click(sender As Object, e As EventArgs) Handles btnSearchPayee.Click
        Dim frm As New frmFindData
        frm.GroupID = "ค้นหาธนาคาร"
        Dim result As DialogResult = frm.ShowDialog()
        If result = DialogResult.OK Then
            txtChqBank.Text = frm.FindId & " " & frm.FindName
            txtChqBank.Focus()
        End If

    End Sub

    Private Sub DgvDraw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvDraw.CellContentClick

    End Sub
End Class