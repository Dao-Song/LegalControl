Imports System.Data.SqlClient
Imports Microsoft.Reporting.WinForms

Public Class frmrpLoanIntTable


    Private Sub frmReportRDLC_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'rpv1.Reset()
        'rpv1.Refresh()


    End Sub

    Public Sub PrintReportRDLC(ByVal cCond As String, ByVal cPType As String)


        Dim cRptName As String = ""

        rpv1.Reset()
        Select Case cPType

            Case "CONINT"

                cRptName = "rpContractInt.rdlc"

                Dim rptDataSource As ReportDataSource
                cSql = cCond
                Dim sda1 As SqlDataAdapter = New SqlDataAdapter(cSql, db2cn1)
                Dim DataSet1 As DataSet = New DataSet
                sda1.Fill(DataSet1, "View_ContractInterest")
                rpv1.LocalReport.DataSources.Clear()
                rpv1.LocalReport.ReportPath = Application.StartupPath & "\Reports\" & cRptName & " "
                rptDataSource = New Microsoft.Reporting.WinForms.ReportDataSource("View_ContractInterest", DataSet1.Tables(0))
                rpv1.LocalReport.DataSources.Add(rptDataSource)
                rpv1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                rpv1.ZoomMode = ZoomMode.PageWidth
                Exit Select

            Case "APPINT"

                cRptName = "rpApplyInt.rdlc"

                Dim rptDataSource As ReportDataSource
                cSql = cCond
                Dim sda1 As SqlDataAdapter = New SqlDataAdapter(cSql, db2cn1)
                Dim DataSet1 As DataSet = New DataSet
                sda1.Fill(DataSet1, "View_ApplyInterest")
                rpv1.LocalReport.DataSources.Clear()
                rpv1.LocalReport.ReportPath = Application.StartupPath & "\Reports\" & cRptName & " "
                rptDataSource = New Microsoft.Reporting.WinForms.ReportDataSource("View_ApplyInterest", DataSet1.Tables(0))
                rpv1.LocalReport.DataSources.Add(rptDataSource)
                rpv1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                rpv1.ZoomMode = ZoomMode.PageWidth
                Exit Select

            Case "PAYPAID"

                cRptName = "rpSummaryInt.rdlc"

                Dim rptDataSource As ReportDataSource
                cSql = cCond
                Dim sda1 As SqlDataAdapter = New SqlDataAdapter(cSql, db2cn1)
                Dim DataSet1 As DataSet = New DataSet
                sda1.Fill(DataSet1, "pAppPaymentPaid")
                rpv1.LocalReport.DataSources.Clear()
                rpv1.LocalReport.ReportPath = Application.StartupPath & "\Reports\" & cRptName & " "
                rptDataSource = New Microsoft.Reporting.WinForms.ReportDataSource("pAppPaymentPaid", DataSet1.Tables(0))
                rpv1.LocalReport.DataSources.Add(rptDataSource)
                rpv1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
                rpv1.ZoomMode = ZoomMode.PageWidth
                Exit Select

        End Select




        'ReportViewer1.ZoomMode = ZoomMode.Percent
        'ReportViewer1.ZoomPercent = 100
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

End Class