Public Class FrmFindLegal
    Private _FindId As String
    Private _groupID As String
    Private _ProvID As String
    Private _AumID As String
    Private _CusID As String
    Private _FindName As String
    Private _ConID As String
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
    Public Property ConID() As String
        Get
            Return _ConID
        End Get
        Set(ByVal value As String)
            _ConID = value
        End Set
    End Property

    Private Sub frmFindData_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFont()

        Me.Text = GroupID
        Me.Cursor = Cursors.WaitCursor
        FormatDgvView()
        FindData()

        Me.Cursor = Cursors.Default
    End Sub
    Private Sub FormatDgvView()

        Try

            Dim i As Integer = 0
            With dgvFind
                .Refresh()
                .AutoGenerateColumns = False
                .Columns.Add("ID", "รหัส")
                .Columns.Add("Name", "ชื่อ / รายละเอียด")
                .Columns.Add("ConID", "ConID")
                .Columns(i).DataPropertyName = "Code"
                .Columns(i).Width = 100
                i += 1
                .Columns(i).DataPropertyName = "Name"
                .Columns(i).Width = 300
                .Columns(i).ReadOnly = True

                i += 1
                .Columns(i).Width = 300
                .Columns(i).DataPropertyName = "ConID" 'ConIDs
                .Columns(i).ReadOnly = True
                .Columns(i).Visible = True

            End With
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub FindData()
        If txtFind.Text.Contains("'") Then
            txtFind.Text = txtFind.Text.Replace("'", "")
            txtFind.SelectionStart = txtFind.Text.Length ' ให้ cursor อยู่ท้ายข้อความ
        End If
        cSql = "SELECT 
                  l.ConCIFNo AS Code, 
                  c.Cust_Title + ' ' + ISNULL(c.Cust_Name, '') + ' ' + ISNULL(c.Cust_LastName, '') AS Name, 
                  l.ConID 
                FROM 
                  pLegalContract l 
                  LEFT OUTER JOIN View_Customer c ON l.ConCIFNo = c.Cust_Code
                WHERE l.ConStatus='L' --and l.SubStatus not in ('F','')
                 "

        If txtFind.Text <> "" Then
            If rbConID.Checked = True Then
                cSql += " AND l.ConID LIKE '%" & txtFind.Text.Trim & "%' "
            End If

            If rdbCode.Checked = True Then
                cSql += " AND l.ConCIFNo LIKE '%" & txtFind.Text.Trim & "%'"
            End If

            If rdbDesc.Checked = True Then
                cSql += " AND (c.Cust_Name LIKE '%" & txtFind.Text.Trim & "%' 
                      OR c.Cust_LastName LIKE '%" & txtFind.Text.Trim & "%')"
            End If
        End If

        cSql += " ORDER BY Code,ConID "

        dt1 = New DataTable
        dgvFind.Refresh()
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvFind.DataSource = dt1
        dt1.Dispose()

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Me.Cursor = Cursors.WaitCursor
        Call FindData()
        Me.Cursor = Cursors.Default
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
        Me.txtFind.Font = New Font(pfTH.Families(0), 12, FontStyle.Bold)
        Me.GroupBox1.Font = New Font(pfTH.Families(0), 16, FontStyle.Bold)
    End Sub
    Private Sub dgvFind_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFind.CellDoubleClick
        If e.RowIndex < 0 Then
            Exit Sub
        End If
        FindId = dgvFind.Rows(e.RowIndex).Cells(0).Value.ToString
        FindName = dgvFind.Rows(e.RowIndex).Cells(1).Value.ToString
        ConID = dgvFind.Rows(e.RowIndex).Cells(2).Value.ToString

        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub txtFind_TextChanged(sender As Object, e As EventArgs) Handles txtFind.TextChanged
        Call FindData()
    End Sub
End Class
'Private Sub FindData1()
'    'cSql = "SELECT 
'    '    m.Cust_Code AS Code,
'    '    m.Cust_name + ' ' + ISNULL(m.Cust_LastName, '') AS Name,
'    '    c.ConID
'    'FROM mCustomer m
'    'INNER JOIN View_CustContract c ON c.AppCIFNo = m.Cust_Code
'    'INNER JOIN pLoanBalance l ON c.AppCIFNo = l.ConCIFNo and c.ConID = l.ConID
'    'WHERE EXISTS (
'    '    SELECT 1
'    '    FROM View_CustContract c2
'    '    INNER JOIN pLegalContract l2 ON c2.AppCIFNo = l2.ConCIFNo
'    '    WHERE c2.AppCIFNo = m.Cust_Code
'    ')"
'    ''===========STRING_AGG เพื่อรวม ConID มาแสดงในฟิลด์ ConIDs=============
'    'cSql = "SELECT 
'    '    m.Cust_Code AS Code,
'    '    m.Cust_name + ' ' + ISNULL(m.Cust_LastName,'') AS Name,
'    '    (
'    '        SELECT STRING_AGG(x.ConID, ', ') WITHIN GROUP (ORDER BY x.ConID)
'    '        FROM (
'    '            SELECT DISTINCT c2.ConID
'    '            FROM View_CustContract c2
'    '            INNER JOIN pLoanBalance l2 ON c2.AppCIFNo = l2.ConCIFNo
'    '            WHERE c2.AppCIFNo = m.Cust_Code
'    '        ) AS x
'    '    ) AS ConIDs
'    '    FROM mCustomer m
'    '    WHERE EXISTS (
'    '        SELECT 1 
'    '        FROM View_CustContract c
'    '        INNER JOIN pLoanBalance l ON c.AppCIFNo = l.ConCIFNo
'    '        WHERE c.AppCIFNo = m.Cust_Code
'    '    )"

'    If txtFind.Text <> "" Then
'        If rbConID.Checked = True Then
'            cSql += " AND m.Cust_Code IN (
'                    SELECT AppCIFNo 
'                    FROM View_CustContract 
'                    WHERE ConID LIKE '%" & txtFind.Text.Trim & "%'
'                 )"
'        End If

'        If rdbCode.Checked = True Then
'            cSql += " AND m.Cust_Code LIKE '%" & txtFind.Text.Trim & "%'"
'        End If

'        If rdbDesc.Checked = True Then
'            cSql += " AND (m.Cust_name LIKE '%" & txtFind.Text.Trim & "%' 
'                      OR m.Cust_LastName LIKE '%" & txtFind.Text.Trim & "%')"
'        End If
'    End If

'    cSql += " ORDER BY Code "

'    dt1 = New DataTable
'    dgvFind.Refresh()
'    dt1 = modCommon.GetExecuteDataTable1(cSql)
'    dgvFind.DataSource = dt1
'    dt1.Dispose()

'End Sub