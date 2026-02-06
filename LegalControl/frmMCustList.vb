Public Class frmmCustList

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub frmMBranch_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FormatDgvView()
        FindData()
    End Sub


    Private Sub FormatDgvView()
        Try

            Dim i As Integer = 0
            With DgvView

                .EnableHeadersVisualStyles = False
                .AutoGenerateColumns = False

                '.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader



                Dim imgedit As New DataGridViewImageColumn()
                imgedit.HeaderText = "Edit"
                imgedit.Width = 35
                imgedit.Image = My.Resources.file_edit_s
                .Columns.Add(imgedit)

                .Columns.Add("Cust_Code", "Cust. Code")
                .Columns.Add("Cust_title", "Cust. title")
                .Columns.Add("Cust_Name", "Cust. Name")
                .Columns.Add("Cust_LastName", "Cust. LastName")
                .Columns.Add("Cust_RegistID", "Cust. IDCard")
                .Columns.Add("Cust_Branch", "Cust. Branch")
                .Columns.Add("FullDate", "Cust. EntryDate")
                .Columns.Add("DateCut", "Cust. EntryDate")
                .Columns.Add("UpdateDate", "Cust. UpdateDate")
                .Columns.Add("UserCode", "Cust. UserID")
                .Columns.Add("Cust_Product", "Cust. ProductType")

                i += 1
                .Columns(i).Width = 70
                .Columns(i).DataPropertyName = "Cust_Code"
                '  .Columns(i).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                i += 1
                .Columns(i).Width = 90 '
                .Columns(i).DataPropertyName = "Cust_title"
                ' .Columns(i).HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomLeft
                i += 1
                .Columns(i).Width = 150 '
                .Columns(i).DataPropertyName = "Cust_Name"
                i += 1
                .Columns(i).Width = 120 '
                .Columns(i).DataPropertyName = "Cust_LastName"
                i += 1
                .Columns(i).Width = 100 '
                .Columns(i).DataPropertyName = "Cust_RegistID"
                i += 1
                .Columns(i).Width = 85 '
                .Columns(i).DataPropertyName = "Cust_Branch"
                i += 1
                .Columns(i).Width = 95 '
                .Columns(i).DataPropertyName = "FullDate"

                i += 1
                .Columns(i).Width = 100 '
                .Columns(i).DataPropertyName = "DateCut"
                .Columns(i).Visible = False

                .Columns(i).ReadOnly = True

                i += 1
                .Columns(i).Width = 100 '
                .Columns(i).DataPropertyName = "UpdateDate"

                i += 1
                .Columns(i).Width = 85 '
                .Columns(i).DataPropertyName = "UserCode"

                i += 1
                .Columns(i).Width = 110 '
                .Columns(i).DataPropertyName = "Cust_Product"


            End With
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub FindData()
        Dim cCond As String = ""
        If txtID.Text <> "" Then
            cCond = "Cust_Code like '%" & txtID.Text & "%'"
        End If
        If txtName.Text <> "" Then
            If cCond <> "" Then
                cCond = cCond & " and Cust_Name like '%" & txtName.Text & "%'"
            Else
                cCond = "Cust_Name like '%" & txtName.Text & "%'"
            End If

        End If
        If txtLastName.Text <> "" Then
            If cCond <> "" Then
                cCond = cCond & " and Cust_LastName like '%" & txtLastName.Text & "%'"
            Else
                cCond = "Cust_LastName like '%" & txtLastName.Text & "%'"
            End If

        End If
        If txtIDcard.Text <> "" Then
            If cCond <> "" Then
                cCond = cCond & " and Cust_RegistID like '%" & txtIDcard.Text & "%'"
            Else
                cCond = "Cust_RegistID like '%" & txtIDcard.Text & "%'"
            End If

        End If

        'cSql = "select * from View_Customer"

        cSql = "Select *,convert(char(8),Cust_EntDate,112) DateCut, " _
            & "(substring( convert(char(10),Cust_EntDate,103),1,6) + " _
            & "cast(cast(substring(convert(char(10),Cust_EntDate,103),7,4) as int)+543 as nvarchar)) as FullDate  " _
            & "from View_Customer "

        'cSql = "Select Cust_Code, t.Title_Name As Cust_title,Cust_Name,Cust_LastName,Cust_RegistID,b.BranchName As Cust_Branch,
        '        c.UpdateDate, c.UserCode, Cust_Product
        '        ,convert(char(8),Cust_EntDate,112) DateCut, 
        '        (substring( convert(char(10),Cust_EntDate,103),1,6)
        '        + cast(cast(substring(convert(char(10),Cust_EntDate,103),7,4) as int)+543 as nvarchar)) as FullDate 
        '        From mCustomer c inner Join mTitle t on c.Cust_Title=t.Title_Code 
        '        inner Join mBranch b on c.Cust_Bran =b.BranchID "


        If cCond <> "" Then
            cSql += "where " & cCond

        End If
        Dim cTotal As Integer = 0

        cSql = cSql & " order by cust_code"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cTotal = dt1.Rows.Count
        End If
        DgvView.DataSource = dt1
        dt1.Dispose()
        lbltotal.Text = "Total : " & cTotal & " Records"
    End Sub

    Private Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Call FindData()
    End Sub

    Private Sub btnExit_Click_1(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub DgvView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvView.CellContentClick
        'If DgvView.CurrentRow.Index = 0 Then

        '    Exit Sub
        'End If
        Try
            If e.RowIndex < 0 Then
                Exit Sub
            End If
            Me.Cursor = Cursors.WaitCursor
            Dim CustCode As String = ""
            Dim ApplicationID As String = ""
            Dim FollowDate As String = ""
            If DgvView IsNot Nothing And DgvView.CurrentCell IsNot Nothing And DgvView.CurrentCell.ColumnIndex = 0 Then
                Dim rw As DataRowView = DgvView.CurrentRow.DataBoundItem
                CustCode = rw("Cust_Code")
                Dim cFrm As New FrmMCustomer
                cFrm.FindId = "E"
                'cFrm.MdiParent = FrmMainMenu
                cFrm.Show()
                'cFrm.LoadCustomer(CustCode)
                'OpenChildForms(cFrm)
                'cFrm.SSTab1.Width = 1300
                'cFrm.SSTab1.Height = 350
                Close()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Dim cFrm As New FrmMCustomer
        cFrm.FindId = "N"
        'cFrm.MdiParent = FrmMainMenu
        'cFrm.Show()
        cFrm.ShowDialog()
        'OpenChildForms(cFrm)
        'FindData()
        'cFrm.SSTab1.Width = 1300
        'cFrm.SSTab1.Height = 350
    End Sub
    Private Sub DgvView_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles DgvView.DataBindingComplete

        For Each column As DataGridViewColumn In DgvView.Columns
            If column.Index = 7 Then 'show
                column.SortMode = DataGridViewColumnSortMode.Programmatic
                Exit For
            End If
        Next
    End Sub

    Private Sub DgvView_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DgvView.ColumnHeaderMouseClick
        Dim cCol As Integer = 0
        If e.ColumnIndex = 7 Then
            cCol = 8
        Else
            Exit Sub
        End If
        Dim newColumn As DataGridViewColumn = DgvView.Columns(e.ColumnIndex)
        Dim oldColumn As DataGridViewColumn = DgvView.SortedColumn
        If newColumn.HeaderCell.SortGlyphDirection = SortOrder.None Then
            DgvView.Sort(DgvView.Columns(cCol), System.ComponentModel.ListSortDirection.Ascending)
            newColumn.HeaderCell.SortGlyphDirection = SortOrder.Ascending
        ElseIf newColumn.HeaderCell.SortGlyphDirection = SortOrder.Descending Then
            DgvView.Sort(DgvView.Columns(cCol), System.ComponentModel.ListSortDirection.Ascending)
            newColumn.HeaderCell.SortGlyphDirection = SortOrder.Ascending
        ElseIf newColumn.HeaderCell.SortGlyphDirection = SortOrder.Ascending Then
            DgvView.Sort(DgvView.Columns(cCol), System.ComponentModel.ListSortDirection.Descending)
            newColumn.HeaderCell.SortGlyphDirection = SortOrder.Descending
        Else
            DgvView.Sort(DgvView.Columns(cCol), System.ComponentModel.ListSortDirection.Ascending)
            newColumn.HeaderCell.SortGlyphDirection = SortOrder.Ascending
        End If
    End Sub
End Class