Public Class frmFindData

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
        If GroupID = "Find CIFContract" Then
            rbConID.Visible = True
        Else
            rbConID.Visible = False
        End If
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
                If GroupID = "Find CIFContract" Then
                    i += 1
                    .Columns(i).Width = 100
                    .Columns(i).DataPropertyName = "ConID"
                    .Columns(i).ReadOnly = True
                    .Columns(i).Visible = True
                Else
                    i += 1
                    .Columns(i).Width = 100
                    .Columns(i).DataPropertyName = "ConID"
                    .Columns(i).ReadOnly = True
                    .Columns(i).Visible = False
                End If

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

        Select Case GroupID
            Case "Find Branch"
                cSql = " select BranchID as Code,BranchName as Name from mBranch "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where BranchID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where BranchName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find CustParent"
                cSql = " select Cust_Code as Code,Cust_name as Name from mCustomer "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where Cust_Code like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where Cust_name like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find User"
                cSql = " select UserID as Code, UserID +':'+ UserName  as Name from mUser "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where UserID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where UserName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find CustInvParty"
                cSql = "Select CL_ID as Code,CL_NM_THAI as Name from BOT_Classification where CL_SCM_ID ='000176' and PRN_CL_ID <>'000000' order by CL_ID "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql = "Select CL_ID as Code,CL_NM_THAI as Name from BOT_Classification where CL_SCM_ID ='000176' and PRN_CL_ID <>'000000' and CL_ID like '%" & txtFind.Text & "%' order by CL_ID "
                    Else
                        cSql = "Select CL_ID as Code,CL_NM_THAI as Name from BOT_Classification where CL_SCM_ID ='000176' and PRN_CL_ID <>'000000' and CL_NM_THAI like '%" & txtFind.Text & "%' order by CL_ID "
                    End If
                End If
            Case "Find CustType"
                cSql = "Select CustTypeID as Code,CustTypeName as Name from mCustType "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where CustTypeID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where CustTypeName like '%" & txtFind.Text & "%'"
                    End If
                End If

            Case "Find CustParty"
                cSql = "Select Cust_Code as Code,Cust_Name as Name from mCustomer "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where Cust_Code like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where Cust_Name like '%" & txtFind.Text & "%'"
                    End If
                End If

            Case "Find CustParty48"
                cSql = "Select Cust_Cif as Code,Cust_Name as Name from mCustomer "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where Cust_Cif like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where Cust_Name like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find BusinessType"
                cSql = "Select CL_FM_CODE as Code,CL_NM_THAI as Name from BOT_ISIC "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where CL_FM_CODE like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where CL_NM_THAI like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find Nation"
                cSql = "Select Cnty_Code as Code,Cnty_Name as Name from mCountry "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where Cnty_Code like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where Cnty_Name like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find Country"
                cSql = "Select Cnty_Code as Code,Cnty_Name as Name from mCountry "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where Cnty_Code like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where Cnty_Name like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find Bank"
                cSql = "Select BankID as Code,BankName as Name from mBank "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where BankID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where BankName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find Relation"
                cSql = "Select RelCode as Code,RelDesc as Name from mRelation "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where RelCode like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where RelDesc like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find Doctype"
                cSql = "Select DocID as Code,DocName as Name from mDocument "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where DocID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where DocName like '%" & txtFind.Text & "%'"
                    End If
                End If
                    '    Case "ค้นหาบัญชี"
                    '        cSql = "Select ACNumber as Code,ACName as Name from pDepAccount"
                    '        If txtFind.Text <> "" Then
                    '            If rdbCode.Checked Then
                    '                cSql += " where ACNumber like '%" & txtFind.Text & "%'"
                    '            Else
                    '                cSql += " where ACName like '%" & txtFind.Text & "%'"
                    '            End If
                    '            cSql += " order by ACNumber"
                    '        End If

            Case "ค้นหาบัญชี"
                cSql = "Select ACNumber as Code,ACName as Name from pDepAccount"
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += " WHERE ACNumber like '%" & txtFind.Text & "%'"
                    Else
                        cSql += " WHERE ACName like '%" & txtFind.Text & "%'"
                    End If
                    If cSql.Contains("WHERE") Then
                        cSql = cSql & " and  ACStatus='A'"
                    Else
                        cSql = cSql & " WHERE  ACStatus='A' "
                    End If
                End If
                If cSql.Contains("WHERE") Then
                    cSql += " and ACStatus='A' order by ACNumber"
                Else
                    cSql += " WHERE ACStatus='A' order by ACNumber"
                End If
            Case "Find mCustomer"
                cSql = "Select Cust_Code as Code,Cust_Name+' '+isnull(Cust_LastName,'') as Name from mCustomer "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where Cust_Code like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where Cust_Name like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find Expense"
                cSql = "Select ExpenseID as Code,ExpenseName as Name from mExpense "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where ExpenseID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where ExpenseName like '%" & txtFind.Text & "%'"
                    End If
                End If
                    'Find fileCon
            Case "Find fileCon"
                cSql = "Select l.ConID AS Code, c.Cust_Name + ' ' + ISNULL(c.Cust_LastName, N'') AS Name , c.Cust_Code  as CONID "
                cSql &= " FROM pLegalContract AS l LEFT OUTER JOIN View_Customer AS c ON l.ConCIFNo = c.Cust_Code"
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += " where l.ConID Like '%" & txtFind.Text & "%'"
                    Else
                        cSql += " where c.Cust_Name like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "Find Company"
                cSql = "Select CompID as Code,CompName as Name from mCompany "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where CompID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where CompName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "ค้นหารายชื่อ"
                cSql = "Select DealerID as Code,DealerName as Name from mAuthDealer "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += "where DealerID like '%" & txtFind.Text & "%'"
                    Else
                        cSql += "where DealerName like '%" & txtFind.Text & "%'"
                    End If
                End If
            Case "ค้นหาชุดเอกสาร"
                cSql = "Select Distinct(JurisSeq) as SeqNo , HolderCIF as Description from pAppJuPending where ConID ='" & ProvID & "' "
                    'If txtFind.Text <> "" Then
                    '    If rdbCode.Checked Then
                    '        cSql += "and ConID like '%" & txtFind.Text & "%'"
                    '    Else
                    '        cSql += "and ReasonDesc like '%" & txtFind.Text & "%'"
                    '    End If
                    'End If
            Case "Find CIFContract"
                Dim find As String = txtFind.Text.Trim
                Dim isCode As Boolean = rdbCode.Checked
                Dim isDesc As Boolean = rdbDesc.Checked
                Dim isCon As Boolean = rbConID.Checked

                If find <> "" Then
                    cSql = "SELECT AppCIFNo AS Code, CIFName + ' ' + ISNULL(CIFLName,'') AS Name, ConID " &
                           "FROM View_CustContract WHERE "

                    If isCode Then
                        cSql &= "AppCIFNo LIKE '%" & find & "%' "
                    ElseIf isDesc Then
                        cSql &= "CIFName LIKE '%" & find & "%' "
                    ElseIf isCon Then
                        cSql &= "ConID LIKE '%" & find & "%' "
                    End If

                    'cSql &= "AND ConID NOT IN (SELECT ConID FROM pLoanBalance WHERE LegalStatus IN ('V','W')) and AppCIFNo <> ''"

                Else
                    cSql = "SELECT AppCIFNo AS Code, CIFName + ' ' + ISNULL(CIFLName,'') AS Name, ConID " &
                           "FROM View_CustContract " &
                           "ORDER BY AppCIFNo "
                    '"WHERE ConID NOT IN (SELECT ConID FROM pLoanBalance WHERE LegalStatus IN ('V','W')) and AppCIFNo <> '' " &
                End If


            Case "Find CIFAllConID"
                cSql = " select Cust_Code as Code,Cust_name+' '+isnull(Cust_LastName,'') as Name,ConID from mCustomer 
                                          LEFT OUTER JOIN View_CustContract ON Cust_Code = AppCIFNo"
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += " where Cust_Code like '%" & txtFind.Text & "%'"
                    Else
                        cSql += " where Cust_name like '%" & txtFind.Text & "%'"
                    End If
                End If
                cSql += " Order by Cust_Code "
            Case "FindAttorney"
                cSql = "Select DealerID as Code,DealerName as Name FROM mAuthDealer "
                If txtFind.Text <> "" Then
                    If rdbCode.Checked Then
                        cSql += " where DealerID '%" & txtFind.Text & "%'"
                    Else
                        cSql += " where DealerName like '%" & txtFind.Text & "%'"
                    End If
                End If
                cSql += " order by DealerName "

        End Select

        dt1 = New DataTable
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvFind.Refresh()
        dgvFind.DataSource = dt1
        dt1.Dispose()
        'dgvFind.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        'dgvFind.Columns(0).HeaderText = "รหัส"
        'dgvFind.Columns(1).HeaderText = "ชื่อ / รายละเอียด"

    End Sub

    Private Sub txtFind_TextChanged(sender As Object, e As EventArgs) Handles txtFind.TextChanged
        Me.Cursor = Cursors.WaitCursor
        Call FindData()
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub dgvFind_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFind.CellDoubleClick
        If e.RowIndex < 0 Then
            Exit Sub
        End If
        FindId = dgvFind.Rows(e.RowIndex).Cells(0).Value.ToString
        FindName = dgvFind.Rows(e.RowIndex).Cells(1).Value.ToString
        If GroupID = "Find CIFContract" Or GroupID = "Find CIFAllConID" Then
            ConID = dgvFind.Rows(e.RowIndex).Cells(2).Value.ToString
        End If

        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub rdbDesc_CheckedChanged(sender As Object, e As EventArgs) Handles rdbDesc.CheckedChanged
        If rdbCode.Checked Then lblName.Text = "รหัส"
        If rdbDesc.Checked Then lblName.Text = "ชื่อ / รายละเอียด"
    End Sub

    Private Sub rdbCode_CheckedChanged(sender As Object, e As EventArgs) Handles rdbCode.CheckedChanged
        If rdbCode.Checked Then lblName.Text = "รหัส"
        If rdbDesc.Checked Then lblName.Text = "ชื่อ / รายละเอียด"
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        Me.Cursor = Cursors.WaitCursor
        Call FindData()
        Me.Cursor = Cursors.Default
        'FormatDgvView2()
        'FindData2()
    End Sub

    Private Sub dgvFind_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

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

    Private Sub FormatDgvView2()
        Try

            Dim i As Integer = 0
            With dgvFind

                .EnableHeadersVisualStyles = False
                .AutoGenerateColumns = False

                '.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader



                Dim imgedit As New DataGridViewImageColumn()
                imgedit.HeaderText = "Edit"
                imgedit.Width = 35
                imgedit.Image = My.Resources.file_edit_s
                .Columns.Add(imgedit)

                .Columns.Add("Cust_Code", "Cust. Code")
                .Columns.Add("Cust_Name", "Name. Name")
                .Columns.Add("ConID", "ConID. Name")

                i += 1
                .Columns(i).Width = 70
                .Columns(i).DataPropertyName = "Cust_Code"
                '  .Columns(i).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                i += 1
                .Columns(i).Width = 90 '
                .Columns(i).DataPropertyName = "Cust_Name"
                ' .Columns(i).HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomLeft
                i += 1
                .Columns(i).Width = 150 '
                .Columns(i).DataPropertyName = "ConID"
            End With
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub FindData2()

        Dim find As String = txtFind.Text.Trim

        ' base SQL
        cSql = "SELECT AppCIFNo AS Code, CIFName + ' ' + ISNULL(CIFLName,'') AS Name, ConID " &
               "FROM View_CustContract WHERE 1=1 "

        ' เงื่อนไขค้นหา
        If find <> "" Then
            If rdbCode.Checked Then
                cSql &= " AND AppCIFNo LIKE '%" & find & "%' "
            ElseIf rdbDesc.Checked Then
                cSql &= " AND CIFName LIKE '%" & find & "%' "
            End If
        End If

        ' เงื่อนไขสถานะ
        cSql &= " AND ConID NOT IN (SELECT ConID FROM pLoanBalance WHERE LegalStatus IN ('V','W')) "

        ' sort
        cSql &= " ORDER BY AppCIFNo "

        ' run
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvFind.DataSource = dt1
        dt1.Dispose()

    End Sub

End Class