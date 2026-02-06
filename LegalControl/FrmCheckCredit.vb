Public Class FrmCheckCredit
    Dim fTH As New Font(pfTH.Families(0), 14, FontStyle.Bold)
    Dim fAn As New Font(pfTH.Families(0), 9, FontStyle.Bold)
    Private _ConID As String
    Private _CusID As String
    Private _FindName As String
    Public Property ConID() As String
        Get
            Return _ConID
        End Get
        Set(ByVal value As String)
            _ConID = value
        End Set
    End Property
    Public Property CusID() As String
        Get
            Return _CusID
        End Get
        Set(ByVal value As String)
            _CusID = value
        End Set
    End Property
    Public Property FindName() As String
        Get
            Return _FindName
        End Get
        Set(ByVal value As String)
            _FindName = value
        End Set
    End Property
    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Dim frm As New frmFindData
        frm.GroupID = "Find CIFContract"
        If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
            txtCIFNo.Text = frm.FindId
            txtCustName.Text = frm.FindName
        End If
    End Sub

    Private Sub FrmCheckCredit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CalToConID()
        RefreshListView()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgv, fTH)

    End Sub
    Private Sub CalToConID()
        cSql = "SELECT  * FROM pAppContract AS a 
                    WHERE   (a.ConStatus IN ('Z')) AND (a.LegalLetter IN ('L', 'F')) and a.ConID not in (SELECT ConID FROM  pLoanBalance)"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt1.Rows.Count - 1
            Dim Conid As String = chkNull(dt1.Rows(i).Item("ConID"))
            Dim RunDate As String = Now.ToString("yyyyMMdd", engDateFormat)
            CalDelayContract(RunDate, Conid.Trim)
        Next

    End Sub
    Private Sub RefreshListView()
        Dim sqlcif As String = ""
        If txtCIFNo.Text <> "" Then
            sqlcif = " AND a.AppCIFNo ='" & txtCIFNo.Text.Trim & "' "
        End If
        cSql = "SELECT   a.ConID, a.AppCIFNo, c.Cust_Title + ' ' + c.Cust_Name + ' ' + ISNULL(c.Cust_LastName, N'') AS CustName, a.LoanAmount, a.LoanBalance,
                    (SELECT   PeriodAmt FROM      dbo.pAppInterestRate AS r WHERE   (SeqNo = 1) AND (AppID = a.AppID)) AS PeriodAmt
                    , n.DelayDay,n.DelayPeriod, ISNULL(a.LoanBalance,0) * ISNULL(t.DateDiffMon,0) AS AutAmt, CONVERT(VARCHAR(20), DATEADD(yyyy, 543, CONVERT(VARCHAR(20), a.LastPayDate)), 103) AS PayDate
                    FROM      dbo.pAppContract AS a INNER JOIN
                                    dbo.View_Customer AS c ON a.AppCIFNo = c.Cust_Code INNER JOIN
                                        (SELECT   AppID, DATEDIFF(MONTH, LastPayDate, GETDATE()) AS DateDiffMon
                                            FROM      dbo.pAppContract) AS t ON a.AppID = t.AppID
                    INNER JOIN TmpNoticeDoc n on a.ConID = n.ConID
                    WHERE   (a.ConStatus IN ('Z')) AND (a.LegalLetter IN ('L', 'F')) and a.ConID not in (SELECT ConID FROM  pLoanBalance)" & sqlcif
        cSql += " and n.RunDate = '" & Now.ToString("yyyyMMdd", engDateFormat) & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)

        dgv.DataSource = dt1
        modify()
        dt1.Dispose()

    End Sub
    Sub modify()
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(0).HeaderText = "สัญญาเลขที่"
        dgv.Columns(0).Width = 110
        dgv.Columns(0).Frozen = True
        dgv.Columns(1).HeaderText = "รหัสลูกค้า"
        dgv.Columns(1).Width = 100
        dgv.Columns(1).Frozen = True
        dgv.Columns(2).HeaderText = "ชื่อลูกค้า"
        dgv.Columns(2).Width = 250
        dgv.Columns(2).Frozen = True
        dgv.Columns(3).HeaderText = "ยอดเงินตามสัญญา"
        dgv.Columns(3).Width = 145
        dgv.Columns(3).DefaultCellStyle.Format = "N2"
        dgv.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(4).HeaderText = " ยอดเงินที่เหลือ"
        dgv.Columns(4).Width = 130
        dgv.Columns(4).DefaultCellStyle.Format = "N2"
        dgv.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(5).HeaderText = "เงินที่ชำระต่องวด"
        dgv.Columns(5).Width = 140
        dgv.Columns(5).DefaultCellStyle.Format = "N2"
        dgv.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(6).HeaderText = "จำนวนงวดตามสัญญา"
        dgv.Columns(6).Width = 165
        dgv.Columns(6).DefaultCellStyle.Format = "N2"
        dgv.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(7).HeaderText = "จำนวนงวดที่ค้างชำระ"
        dgv.Columns(7).Width = 165
        dgv.Columns(7).DefaultCellStyle.Format = "N2"
        dgv.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(8).HeaderText = "ยอดค้างชำระ"
        dgv.Columns(8).Width = 160
        dgv.Columns(8).DefaultCellStyle.Format = "N2"
        dgv.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(9).HeaderText = "วันที่ชำระครั้งสุดท้าย"
        dgv.Columns(9).Width = 150

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        RefreshListView()
    End Sub

    Private Sub dgv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellDoubleClick
        If e.RowIndex < 0 Then
            Exit Sub
        End If
        ConID = dgv.Rows(e.RowIndex).Cells(0).Value.ToString
        CusID = dgv.Rows(e.RowIndex).Cells(1).Value.ToString
        FindName = dgv.Rows(e.RowIndex).Cells(2).Value.ToString

        DialogResult = Windows.Forms.DialogResult.OK
    End Sub
End Class