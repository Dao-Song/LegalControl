Public Class frmMainFind
    Private _FindId As String
    Private _groupID As String
    Private _ProvID As String
    Private _AumID As String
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
    Private Sub frmMainFind_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()
        Me.Text = GroupID
        FormatDgvView()
        FindData()
        Me.btnSearch.Font = New Font(pfTH.Families(0), 14, FontStyle.Bold)
    End Sub

    Private Sub FindData()

        Select Case GroupID
            Case "ค้นหาประเภทธุรกิจ"
                cSql = "Select BusID,BusName from mBusiness "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where BusID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where BusName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "ค้นหาผู้ให้บริการ"
                cSql = "Select DealerID,DealerName from mDealer "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where DealerID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where DealerName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "ค้นหาบริษัทประกันภัย"
                cSql = "Select InsureID,InsureName from mInsurance "
                If txtFind.Text <> "" Then
                    cSql = "Select InsureID,InsureName from mInsurance "
                    If rdbCode.Checked Then
                        cSql += "where InsureID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where InsureName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "ค้นหาจังหวัด"
                cSql = "Select ProvID,ProvName from mProvince "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where ProvID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where ProvName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "ค้นหาอำเภอ"
                cSql = "Select AumperID,AumperName from mAumper where ProvID = '" & ProvID & "'"
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "and AumperID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "and AumperName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "ค้นหาตำบล"
                cSql = "Select TambonID,TambonName from mTambon where ProvID = '" & ProvID & "' and AumperID = '" & AumID & "'"
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "and TambonID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "and TambonName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "srcAuthDealer"
                cSql = "Select DealerID,DealerName from mAuthDealer "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where DealerID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where DealerName like '%" & txtFind.Text & "%'"
                    End If
                End If
        End Select
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvFind.DataSource = dt1
        dt1.Dispose()
        dgvFind.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        dgvFind.Columns(0).HeaderText = "รหัส"
        dgvFind.Columns(1).HeaderText = "คำอธิบาย"
        dgvFind.Refresh()
    End Sub
    Private Sub txtFind_TextChanged(sender As Object, e As EventArgs) Handles txtFind.TextChanged

    End Sub


    Private Sub rdbDesc_CheckedChanged(sender As Object, e As EventArgs) Handles rdbDesc.CheckedChanged
        If rdbCode.Checked Then lblName.Text = "รหัส"
        If rdbDesc.Checked Then lblName.Text = "คำอธิบาย"
    End Sub

    Private Sub rdbCode_CheckedChanged(sender As Object, e As EventArgs) Handles rdbCode.CheckedChanged
        If rdbCode.Checked Then lblName.Text = "รหัส"
        If rdbDesc.Checked Then lblName.Text = "คำอธิบาย"
    End Sub
    Private Sub FormatDgvView()
        Exit Sub
        With dgvFind
            .AutoGenerateColumns = False
            .Columns.Add("ID", "รหัส")
            .Columns.Add("Name", "คำอธิบาย")
        End With
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Call FindData()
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
    End Sub

    Private Sub dgvFind_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFind.CellClick
        If e.RowIndex < 0 Then
            Exit Sub
        End If
        Dim rw As DataRowView = TryCast(dgvFind.CurrentRow.DataBoundItem, DataRowView)
        FindId = rw.Item(0).ToString
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub
End Class