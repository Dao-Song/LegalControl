Public Class frmFindCIF
    Private _FindId As String
    Private _groupID As String
    Private _ProvID As String
    Private _AumID As String
    Private _CusID As String
    Private _FindName As String
    Private _FindIDCard As String
    Private _FindLastName As String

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
    Public Property FindLastName() As String
        Get
            Return _FindLastName
        End Get
        Set(ByVal value As String)
            _FindLastName = value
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


    Private Sub frmFindCIF_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        Me.Text = FindId
        FormatDgvView()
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
        If txtFind.Text.Contains("'") Then
            txtFind.Text = txtFind.Text.Replace("'", "")
            txtFind.SelectionStart = txtFind.Text.Length ' ให้ cursor อยู่ท้ายข้อความ
        End If

        cSql = "Select Cust_Code,Cust_Name,Cust_LastName,Cust_RegistID  from mCustomer where Cust_Product <> 'D' and SUBSTRING(Cust_Code,1,1) = 'L'"
        If txtFind.Text <> "" Then
            If rdbCode.Checked Then
                cSql = "Select Cust_Code,Cust_Name,Cust_LastName,Cust_RegistID  from mCustomer where Cust_Code like '%" & txtFind.Text & "%' and Cust_Product <> 'D' and SUBSTRING(Cust_Code,1,1) = 'L'"
            ElseIf rdbDesc.Checked = True Then
                cSql = "Select Cust_Code,Cust_Name,Cust_LastName,Cust_RegistID  from mCustomer where Cust_Name like '%" & txtFind.Text & "%' and Cust_Product <> 'D' and SUBSTRING(Cust_Code,1,1) = 'L'"
            ElseIf rdbIDcard.Checked = True Then
                cSql = "Select Cust_Code,Cust_Name,Cust_LastName,Cust_RegistID  from mCustomer where Cust_RegistID like '%" & txtFind.Text & "%' and Cust_Product <> 'D' and SUBSTRING(Cust_Code,1,1) = 'L'"
            End If
        End If
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvFind.DataSource = dt1
        dt1.Dispose()
        dgvFind.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        dgvFind.Columns(0).HeaderText = "CIF Id."
        dgvFind.Columns(1).HeaderText = "Cust Name"
        dgvFind.Columns(2).HeaderText = "CustLastName"
        dgvFind.Columns(3).HeaderText = "IDcard/RegisterID"
        dgvFind.Refresh()
    End Sub
    Private Sub dgvFind_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFind.CellDoubleClick
        If e.RowIndex < 0 Then
            Exit Sub
        End If
        FindId = dgvFind.Rows(e.RowIndex).Cells(0).Value.ToString
        FindName = dgvFind.Rows(e.RowIndex).Cells(1).Value.ToString
        FindLastName = dgvFind.Rows(e.RowIndex).Cells(2).Value.ToString
        FindIDCard = dgvFind.Rows(e.RowIndex).Cells(3).Value.ToString
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub rdbDesc_CheckedChanged(sender As Object, e As EventArgs) Handles rdbDesc.CheckedChanged
        If rdbCode.Checked Then lblName.Text = "CIF Code."
        If rdbDesc.Checked Then lblName.Text = "Cust Name"
        If rdbIDcard.Checked Then lblName.Text = "CIF ID/RegID"
    End Sub

    Private Sub rdbCode_CheckedChanged(sender As Object, e As EventArgs) Handles rdbCode.CheckedChanged
        If rdbCode.Checked Then lblName.Text = "CIF Code."
        If rdbDesc.Checked Then lblName.Text = "Cust Name"
        If rdbIDcard.Checked Then lblName.Text = "CIF ID/RegID"
    End Sub
    Private Sub rdbIDcard_CheckedChanged(sender As Object, e As EventArgs) Handles rdbCode.CheckedChanged
        If rdbCode.Checked Then lblName.Text = "CIF Code."
        If rdbDesc.Checked Then lblName.Text = "Cust Name"
        If rdbIDcard.Checked Then lblName.Text = "CIF ID/RegID"
    End Sub

    Private Sub FormatDgvView()
        Try
            Exit Sub
            With dgvFind
                .AutoGenerateColumns = False
                .Columns.Add("ID", "CIF Id.")
                .Columns.Add("Name", "Customer Name")
                .Columns.Add("LName", "Customer LastName")
                .Columns.Add("IDcard", "IDCard/RegisterID")
            End With
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Call FindData()
    End Sub

    Private Sub txtFind_TextChanged(sender As Object, e As EventArgs) Handles txtFind.TextChanged
        Call FindData()
    End Sub
End Class