Public Class FrmFindBank
    Private _FindId As String
    Private _Type As String
    Private _AccountNo As String
    Private _AccountName As String
    Private _AccBranch As String
    Private _FindName As String
    Private _groupID As String
    Public Property GroupID() As String
        Get
            Return _groupID
        End Get
        Set(ByVal value As String)
            _groupID = value
        End Set
    End Property
    Public Property AccBranch() As String
        Get
            Return _AccBranch
        End Get
        Set(ByVal value As String)
            _AccBranch = value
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
    Public Property Type() As String
        Get
            Return _Type
        End Get
        Set(ByVal value As String)
            _Type = value
        End Set
    End Property

    Public Property AccountNo() As String
        Get
            Return _AccountNo
        End Get
        Set(ByVal value As String)
            _AccountNo = value
        End Set
    End Property

    Public Property AccountName() As String
        Get
            Return _AccountName
        End Get
        Set(ByVal value As String)
            _AccountName = value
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

    Private Sub FrmFindBank_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        Me.Text = GroupID
        FormatDgvView()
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
        Me.btnSearch.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub
    Private Sub FindData()
        cSql = ""
        Select Case GroupID
            Case "Find Bank"
                cSql = "Select BankID as Code, BankName as Name, AccountNo, AccountName, AccBranch"
                cSql &= ",case AccType when '01' then 'บัญชีกระแสรายวัน' when '02' then 'บัญชีออมทรัพย์'  when '03' then 'บัญชีเงินฝากประจำ' end type"
                cSql &= " FROM  mCompanyAcc LEFT OUTER JOIN  mBank ON mCompanyAcc.AccBank = mBank.BankID "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where BankID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where BankName like '%" & txtFind.Text & "%'"
                    End If
                End If
                cSql &= " order by AccBank"
        End Select
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvFind.DataSource = dt1

        dt1.Dispose()
    End Sub

    Private Sub txtFind_TextChanged(sender As Object, e As EventArgs) Handles txtFind.TextChanged

    End Sub

    Private Sub dgvFind_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFind.CellDoubleClick
        If e.RowIndex < 0 Then
            Exit Sub
        End If
        FindId = dgvFind.Rows(e.RowIndex).Cells(0).Value.ToString
        FindName = dgvFind.Rows(e.RowIndex).Cells(1).Value.ToString
        AccountNo = dgvFind.Rows(e.RowIndex).Cells(2).Value.ToString
        AccountName = dgvFind.Rows(e.RowIndex).Cells(3).Value.ToString
        AccBranch = dgvFind.Rows(e.RowIndex).Cells(4).Value.ToString
        Type = dgvFind.Rows(e.RowIndex).Cells(5).Value.ToString
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub rdbDesc_CheckedChanged(sender As Object, e As EventArgs) Handles rdbDesc.CheckedChanged
        If rdbCode.Checked Then lblName.Text = "Code"
        If rdbDesc.Checked Then lblName.Text = "Description"
    End Sub

    Private Sub rdbCode_CheckedChanged(sender As Object, e As EventArgs) Handles rdbCode.CheckedChanged
        If rdbCode.Checked Then lblName.Text = "Code"
        If rdbDesc.Checked Then lblName.Text = "Description"
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Call FindData()
    End Sub

    Private Sub dgvFind_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub FormatDgvView()
        Try

            Dim i As Integer = 0
            With dgvFind
                .Refresh()
                .EnableHeadersVisualStyles = False
                .AutoGenerateColumns = False
                '   .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader
                .Columns.Add("ID", "รหัส")
                .Columns.Add("Name", "ชื่อ / รายละเอียด")
                .Columns.Add("AccountNo", "บัญชีเลขที่")
                .Columns.Add("AccountName", "ชื่อบัญชี")
                .Columns.Add("AccBranch", "สาขา")
                .Columns.Add("Type", "ประเภทบัญชี")

                .Columns(i).Width = 80
                .Columns(i).DataPropertyName = "Code"

                i += 1
                .Columns(i).Width = 200
                .Columns(i).DataPropertyName = "Name"
                .Columns(i).ReadOnly = True

                i += 1
                .Columns(i).Width = 100
                .Columns(i).DataPropertyName = "AccountNo"
                .Columns(i).ReadOnly = True
                i += 1
                .Columns(i).Width = 300
                .Columns(i).DataPropertyName = "AccountName"
                .Columns(i).ReadOnly = True
                i += 1
                .Columns(i).Width = 200
                .Columns(i).DataPropertyName = "AccBranch"
                .Columns(i).ReadOnly = True
                i += 1
                .Columns(i).Width = 120
                .Columns(i).DataPropertyName = "Type"
                .Columns(i).ReadOnly = True


            End With
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
End Class