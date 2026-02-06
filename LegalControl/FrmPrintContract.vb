Imports HireLegal
Public Class FrmPrintContract
    Public frmLiti As Integer = 0
    Public frmCollect As Integer = 0
    Public frmKk As Integer = 0
    Public frmL As Integer = 0
    Public frmV As Integer = 0
    Public frmP As Integer = 0
    Public frmM As Integer = 0
    Public frmN As Integer = 0
    Public frmO As Integer = 0
    Public frmQ As Integer = 0
    Public frmR As Integer = 0
    Public frmST As Integer = 0
    Public frmW As Integer = 0
    Public tc As TabControl
    Public ts As Integer


    Public Coll As Integer
    Public K As Integer
    Public L As Integer
    Public V As Integer
    Public M As Integer
    Public N As Integer
    Public O As Integer
    Public P As Integer
    Public Q As Integer
    Public R As Integer
    Public ST As Integer
    Public W As Integer

    Private Sub FrmLitigation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshListView()
    End Sub

    Private Sub RefreshList()
        cSql = " SELECT ConID,AppID,ConDate,UserIDCon,ConStatus,SubStatus as Man3,AssignIDUser,AssignUser,AssignDate,"
        cSql &= "ReferConID,ConLDate,UserLIDCon,ConRemark,UnAssignIDUser,UnAssignDate"
        cSql &= " FROM pContract where ConStatus='K' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvshow.DataSource = dt1
        dt1.Dispose()
        CalculateNet()
    End Sub

    Private Sub RefreshListView()
        'cSql = "select a.AppID,e.ConID, "
        'cSql &= "(select top (1) custname+' '+ CustLastName from pAddress pa "
        'cSql &= " where pa.AppID = a.AppID And pa.AddrID ='0' And pa.AddrSubID ='0' And pa.AddrType ='1' order by AddrEffDate desc, AddrEffTime desc ) as AppName "
        'cSql &= ",db.DealerName as DealName,"
        'cSql &= " PPurchase,PPayPeriod,PPayTotal,PRate "
        'cSql &= " FROM dbo.pApplication AS a INNER JOIN "
        'cSql &= " dbo.pContract AS e ON a.AppID = e.AppID INNER JOIN "
        'cSql &= " dbo.pAppExpense AS ep ON e.ConID = ep.ConID " 'AND e.AppID = ep.AppID "
        'cSql &= " WHERE (a.AppStatus = 'F') AND (a.AppFlag = 'Y') AND (e.ChequeFlag = 'Y') AND ep.ExpAppvFlag ='Y' "
        'cSql &= " And ep.PrintFlag ='Y' ORDER BY a.AppID)"
        'dt1 = modCommon.GetExecuteDataTable1(cSql)

        'dgvshow.DataSource = dt1
        'dt1.Dispose()
        'modify()
        'CalculateNet()

    End Sub
    Sub modify()

        dgvshow.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvshow.Columns(0).HeaderText = "รหัส"
        dgvshow.Columns(0).Width = 0
        dgvshow.Columns(0).Frozen = True
        dgvshow.Columns(1).HeaderText = "สัญญา"
        dgvshow.Columns(1).Width = 100
        dgvshow.Columns(2).HeaderText = "ชื่อลูกค้า"
        dgvshow.Columns(2).Width = 200
        dgvshow.Columns(3).HeaderText = "ผู้บริการ"
        dgvshow.Columns(3).Width = 150
        dgvshow.Columns(4).HeaderText = "ยอดจัด"
        dgvshow.Columns(4).Width = 100
        dgvshow.Columns(5).HeaderText = "จำนวนงวด"
        dgvshow.Columns(5).Width = 100
        dgvshow.Columns(6).HeaderText = "ค่างวด"
        dgvshow.Columns(6).Width = 100
        dgvshow.Columns(7).HeaderText = "อัตราดอกเบี้ย"
        dgvshow.Columns(7).Width = 100
        

    End Sub
    Private Sub CalculateNet()
        Dim i As Integer = 0
        Dim tmpNetTotal As Double = 0
        For i = 0 To dgvshow.Rows.Count - 1
            tmpNetTotal += 1
        Next
        lbltotal.Text = tmpNetTotal
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        cSql = "select a.AppID,e.ConID, "
        cSql &= "(select top (1) custname+' '+ CustLastName from pAddress pa "
        cSql &= " where pa.AppID = a.AppID And pa.AddrID ='0' And pa.AddrSubID ='0' And pa.AddrType ='1' order by AddrEffDate desc, AddrEffTime desc ) as AppName "
        cSql &= ",db.DealerName as DealName,"
        cSql &= " PPurchase,PPayPeriod,PPayTotal,PRate "
        cSql &= " FROM dbo.pApplication AS a INNER JOIN "
        cSql &= " dbo.pContract AS e ON a.AppID = e.AppID INNER JOIN "
        cSql &= " dbo.mDealer AS db ON a.DealerID = db.DealerID INNER JOIN "
        cSql &= " dbo.pAppExpense AS ep ON e.ConID = ep.ConID AND e.AppID = ep.AppID "
        cSql &= " WHERE (a.AppStatus = 'F') AND (a.AppFlag = 'Y') AND (e.ChequeFlag = 'Y') AND ep.ExpAppvFlag ='Y' and e.ConID LIKE '%" & txtsearch.Text & "%'"
        cSql &= " And ep.PrintFlag ='Y' ORDER BY a.AppID  "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        dgvshow.DataSource = dt1
        If dt1.Rows.Count = 0 Then
            MsgBox("ไม่มีข้อมูลที่ค้นหา", MsgBoxStyle.Information)
        End If
        modify()
        CalculateNet()

    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            btnsearch_Click(Nothing, Nothing)
        End If
    End Sub

    Private Sub dgvshow_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvshow.CellDoubleClick
       
    End Sub


    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        If MessageBox.Show("คุณต้องการปิดใช่หรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
            Close()
        End If
    End Sub

End Class