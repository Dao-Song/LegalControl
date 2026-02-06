Public Class frmFindCompany
    Private _FindId As String
    Private _groupID As String
    Private _ProvID As String
    Private _AumID As String
    Private _CusID As String
    Private _FindColl As String
    Private _FindIDCard As String
    Private _FindCIF As String

    Public Property CusID() As String
        Get
            Return _CusID
        End Get
        Set(ByVal value As String)
            _CusID = value
        End Set
    End Property
    Public Property FindColl() As String
        Get
            Return _FindColl
        End Get
        Set(ByVal value As String)
            _FindColl = value
        End Set
    End Property
    Public Property FindCIF() As String
        Get
            Return _FindCIF
        End Get
        Set(ByVal value As String)
            _FindCIF = value
        End Set
    End Property
    Public Property FindIDCard() As String
        Get
            Return _FindIDCard
        End Get
        Set(ByVal value As String)
            _FindIDCard = value
        End Set
    End Property
    Public Property ProvID() As String
        Get
            Return _ProvID
        End Get
        Set(ByVal value As String)
            _ProvID = value
        End Set
    End Property

    Public Property AumID() As String
        Get
            Return _AumID
        End Get
        Set(ByVal value As String)
            _AumID = value
        End Set
    End Property

    Public Property GroupID() As String
        Get
            Return _groupID
        End Get
        Set(ByVal value As String)
            _groupID = value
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


    Private Sub frmFindCompany_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Me.Text = FindCIF
        LoadFont()
        FindData()
    End Sub
    Private Sub LoadFont()
        Me.dgvFind.DefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvFind.ColumnHeadersHeight = 26
        Me.dgvFind.ColumnHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvFind.RowsDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvFind.RowHeadersDefaultCellStyle.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.dgvFind.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
        Me.btnSearch.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)
    End Sub
    Private Sub FindData()
        cSql = "Select SeqNo,AccountNo,AccountName,AccBank,AccBranch  from mCompanyAcc where CompID = '1'  "
        If txtFind.Text <> "" Then
            If rdbSeq.Checked Then
                cSql = "Select SeqNo,AccountNo,AccountName,AccBank,AccBranch  from mCompanyAcc where SeqNo like '%" & txtFind.Text & "%' "
            ElseIf rdbAccNo.Checked = True Then
                cSql = "Select SeqNo,AccountNo,AccountName,AccBank,AccBranch  from mCompanyAcc where AccountNo like '%" & txtFind.Text & "%' "
            ElseIf rdbAccBranch.Checked = True Then
                cSql = "Select SeqNo,AccountNo,AccountName,AccBank,AccBranch  from mCompanyAcc where AccBranch like '%" & txtFind.Text & "%' "
            End If
        End If
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvFind.DataSource = dt1
        dt1.Dispose()
        dgvFind.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        dgvFind.Columns(0).HeaderText = "Seq No."
        dgvFind.Columns(1).HeaderText = "Account No."
        dgvFind.Columns(2).HeaderText = "Account Name"
        dgvFind.Columns(3).HeaderText = "Acc Bank"
        dgvFind.Columns(4).HeaderText = "Acc Branch"
        dgvFind.Refresh()
    End Sub
    Private Sub dgvFind_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFind.CellDoubleClick
        If e.RowIndex < 0 Then
            Exit Sub
        End If
        FindId = dgvFind.Rows(e.RowIndex).Cells(0).Value.ToString
        FindColl = dgvFind.Rows(e.RowIndex).Cells(1).Value.ToString
        FindCIF = dgvFind.Rows(e.RowIndex).Cells(3).Value.ToString
        FindIDCard = dgvFind.Rows(e.RowIndex).Cells(4).Value.ToString
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub rdbDesc_CheckedChanged(sender As Object, e As EventArgs) Handles rdbAccNo.CheckedChanged
        If rdbSeq.Checked Then lblName.Text = "Seq No."
        If rdbAccNo.Checked Then lblName.Text = "Account No."
        If rdbAccBranch.Checked Then lblName.Text = "Account Branch."
    End Sub

    Private Sub rdbCode_CheckedChanged(sender As Object, e As EventArgs) Handles rdbSeq.CheckedChanged
        If rdbSeq.Checked Then lblName.Text = "Seq No."
        If rdbAccNo.Checked Then lblName.Text = "Account No."
        If rdbAccBranch.Checked Then lblName.Text = "Account Branch."
    End Sub
    Private Sub rdbIDcard_CheckedChanged(sender As Object, e As EventArgs) Handles rdbSeq.CheckedChanged
        If rdbSeq.Checked Then lblName.Text = "Seq No."
        If rdbAccNo.Checked Then lblName.Text = "Account No."
        If rdbAccBranch.Checked Then lblName.Text = "Account Branch."
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Call FindData()
    End Sub

End Class