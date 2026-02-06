Public Class frmFindContract
    Private _FindId As String
    Private _groupID As String
    Private _ProvID As String
    Private _AumID As String
    Private _CusID As String
    Private _FindName As String
    Private _FindLoanType As String
    Private _findloanbalance As String
    Private _FindLoanAmount As String
    Private _FindCollValue As String
    Private _FindAppID As String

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
    Public Property FindLoanType() As String
        Get
            Return _FindLoanType
        End Get
        Set(ByVal value As String)
            _FindLoanType = value
        End Set
    End Property
    Public Property findloanbalance() As String
        Get
            Return _findloanbalance
        End Get
        Set(ByVal value As String)
            _findloanbalance = value
        End Set
    End Property
    Public Property FindLoanAmount() As String
        Get
            Return _FindLoanAmount
        End Get
        Set(ByVal value As String)
            _FindLoanAmount = value
        End Set
    End Property
    Public Property FindCollValue() As String
        Get
            Return _FindCollValue
        End Get
        Set(ByVal value As String)
            _FindCollValue = value
        End Set
    End Property
    Public Property FindAppID() As String
        Get
            Return _FindAppID
        End Get
        Set(ByVal value As String)
            _FindAppID = value
        End Set
    End Property

    Public Property FindId() As String
        Get
            Return _FindId
        End Get
        Set(ByVal value As String)
            _FindId = value
        End Set
    End Property


    Private Sub frmFindCIF_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        Me.Text = FindId
        'FormatDgvView()
        FindData()
    End Sub
    Private Sub LoadFont()
        For Each ctrl As Control In Me.Controls
            SetLabelFont(ctrl)
        Next
        ForceDataGridViewFont(Me.dgvFind, New Font(pfTH.Families(0), 14, FontStyle.Bold))
        Me.dgvFind.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvFind.ColumnHeadersHeight = 26
        Me.dgvFind.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvFind.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvFind.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvFind.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSearch.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)
    End Sub
    Private Sub FindData()
        If txtFind.Text.Contains("'") Then
            txtFind.Text = txtFind.Text.Replace("'", "")
            txtFind.SelectionStart = txtFind.Text.Length ' ให้ cursor อยู่ท้ายข้อความ
        End If
        cSql = "Select ConID,AppCIFNo,LoanType,HireName as LoanTypeName,LoanBalance,LoanAmount,CollValue,AppID " _
               & " From pAppContract as a left outer join  " _
                 & " mLoanType as b on a.loanType = b.HireID  "
        If rbConID.Checked Then
            cSql = cSql & "where ConID like '%" & txtFind.Text & "%' and ConID <> '' "
        ElseIf rbName.Checked = True Then
            cSql = cSql & "where AppCIFNo like '%" & txtFind.Text & "%' and ConID <> '' "
        ElseIf rbLoanT.Checked = True Then
            cSql = cSql & "where LoanType like '%" & txtFind.Text & "%' and ConID <> '' "
        ElseIf rbLoanB.Checked = True Then
            cSql = cSql & "where LoanBalance like '%" & txtFind.Text & "%' and ConID <> '' "
        End If




        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvFind.DataSource = dt1
        dt1.Dispose()
        dgvFind.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        dgvFind.Columns(0).HeaderText = "Con Id."
        dgvFind.Columns(1).HeaderText = "Customer ID"

        dgvFind.Columns(2).HeaderText = "Loan Type"
        dgvFind.Columns(3).HeaderText = "Loan TypeName"
        dgvFind.Columns(4).HeaderText = "Loan Balance"
        dgvFind.Columns("LoanBalance").DefaultCellStyle.Format = "#,##0.00"
        dgvFind.Columns("LoanBalance").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvFind.Columns(5).HeaderText = "Loan Amount"
        dgvFind.Columns("LoanAmount").DefaultCellStyle.Format = "#,##0.00"
        dgvFind.Columns("LoanAmount").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvFind.Columns(6).HeaderText = "Coll Value"
        dgvFind.Columns("CollValue").DefaultCellStyle.Format = "#,##0.00"
        dgvFind.Columns("CollValue").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvFind.Columns(7).HeaderText = "App ID."
        dgvFind.Refresh()
    End Sub
    Private Sub dgvFind_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFind.CellDoubleClick
        If e.RowIndex < 0 Then
            Exit Sub
        End If
        FindId = dgvFind.Rows(e.RowIndex).Cells(0).Value.ToString
        FindName = dgvFind.Rows(e.RowIndex).Cells(1).Value.ToString
        FindLoanType = dgvFind.Rows(e.RowIndex).Cells(2).Value.ToString
        findloanbalance = ShowNumber(dgvFind.Rows(e.RowIndex).Cells(4).Value.ToString)
        FindLoanAmount = ShowNumber(dgvFind.Rows(e.RowIndex).Cells(5).Value.ToString)
        FindCollValue = ShowNumber(dgvFind.Rows(e.RowIndex).Cells(6).Value.ToString)


        FindAppID = dgvFind.Rows(e.RowIndex).Cells(7).Value.ToString
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub rbConID_CheckedChanged(sender As Object, e As EventArgs) Handles rbConID.CheckedChanged
        If rbConID.Checked Then lblName.Text = "Con Id."
        If rbName.Checked Then lblName.Text = "Customer ID"
        If rbLoanT.Checked Then lblName.Text = "Loan Type"
        If rbLoanB.Checked Then lblName.Text = "Loan Balance"
    End Sub

    Private Sub rbName_CheckedChanged(sender As Object, e As EventArgs) Handles rbName.CheckedChanged
        If rbConID.Checked Then lblName.Text = "Con Id."
        If rbName.Checked Then lblName.Text = "Customer ID"
        If rbLoanT.Checked Then lblName.Text = "Loan Type"
        If rbLoanB.Checked Then lblName.Text = "Loan Balance"
    End Sub
    Private Sub rbLoanT_CheckedChanged(sender As Object, e As EventArgs) Handles rbLoanT.CheckedChanged
        If rbConID.Checked Then lblName.Text = "Con Id."
        If rbName.Checked Then lblName.Text = "Customer ID"
        If rbLoanT.Checked Then lblName.Text = "Loan Type"
        If rbLoanB.Checked Then lblName.Text = "Loan Balance"
    End Sub
    Private Sub rbLoanB_CheckedChanged(sender As Object, e As EventArgs) Handles rbLoanB.CheckedChanged
        If rbConID.Checked Then lblName.Text = "Con Id."
        If rbName.Checked Then lblName.Text = "Customer ID"
        If rbLoanT.Checked Then lblName.Text = "Loan Type"
        If rbLoanB.Checked Then lblName.Text = "Loan Balance"
    End Sub


    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Call FindData()
    End Sub

    Private Sub txtFind_TextChanged(sender As Object, e As EventArgs) Handles txtFind.TextChanged
        Call FindData()
    End Sub
End Class