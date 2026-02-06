Imports CrystalDecisions.CrystalReports.Engine
Public Class frmReport102

    Private Sub frmReport102_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        crv1.ShowCloseButton = False
        crv1.ShowCopyButton = False
        crv1.ShowExportButton = True
        crv1.ShowGotoPageButton = False
        crv1.ShowGroupTreeButton = False
        crv1.ShowLogo = False
        crv1.ShowPageNavigateButtons = True
        crv1.ShowParameterPanelButton = False
        crv1.ShowPrintButton = True
        crv1.ShowRefreshButton = False
        crv1.ShowTextSearchButton = False
        crv1.ShowZoomButton = True
        crv1.EnableDrillDown = False
        crv1.EnableRefresh = False
        crv1.EnableToolTips = False
        crv1.AllowDrop = False
        crv1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None


    End Sub

    Public Sub PrintReport(ByVal cAppID As String, ByVal cRptName As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        'rpDoc.SetParameterValue("cCustName", cCustName)
        cSql = "{tmp_RptApp.AppID}='" & cAppID & "' and {tmp_RptApp.UserID} ='" & cUserID & "' "
        rpDoc.RecordSelectionFormula = cSql
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Public Sub PrintReportJul(ByVal cRptName As String, ByVal cCond As String, ByVal cVal1 As String, ByVal cVal2 As String, ByVal cVal3 As String, ByVal cVal4 As String,
                              ByVal cVal5 As String, ByVal cVal6 As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetParameterValue("DeedNo", cVal1)
        rpDoc.SetParameterValue("RoomNo", cVal2)
        rpDoc.SetParameterValue("FloorNo", cVal3)
        rpDoc.SetParameterValue("BuildNo", cVal4)
        rpDoc.SetParameterValue("RegistNo", cVal5)
        rpDoc.SetParameterValue("Area", cVal6)
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Public Sub PrintReportL15(ByVal cRptName As String, ByVal cCond As String, ByVal cCustName As String, ByVal cHeader As String,
                               ByVal cVal1 As String, ByVal cVal2 As String, ByVal cVal3 As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If

        rpDoc.SetParameterValue("CIFName", cCustName)
        rpDoc.SetParameterValue("Header", cHeader)
        rpDoc.SetParameterValue("DeedNo", cVal1)
        rpDoc.SetParameterValue("LandNo", cVal2)
        rpDoc.SetParameterValue("SurveyPage", cVal3)
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Public Sub PrintReport21(ByVal cRptName As String, ByVal cCond As String, ByVal cRptFlag As String, ByVal cRoomNo As String,
                             ByVal cFloorNo As String, ByVal cBuildNo As String, ByVal cRegNo As String, ByVal cDeedNo As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If

        rpDoc.SetParameterValue("RptFlag", cRptFlag)
        rpDoc.SetParameterValue("RoomNo", cRoomNo)
        rpDoc.SetParameterValue("FloorNo", cFloorNo)
        rpDoc.SetParameterValue("BuildNo", cBuildNo)
        rpDoc.SetParameterValue("RegistNo", cRegNo)
        rpDoc.SetParameterValue("DeedNo", cDeedNo)
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    Public Sub PrintReport22(ByVal cRptName As String, ByVal cCond As String, ByVal cRptFlag As String, ByVal cRawang As String,
                             ByVal cLandNo As String, ByVal cDeedNo As String, ByVal cSurveyPage As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If

        rpDoc.SetParameterValue("RptFlag", cRptFlag)
        rpDoc.SetParameterValue("Rawang", cRawang)
        rpDoc.SetParameterValue("LandNo", cLandNo)
        rpDoc.SetParameterValue("DeedNo", cDeedNo)
        rpDoc.SetParameterValue("SurveyPage", cSurveyPage)
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    Public Sub PrintReport2(ByVal cRptName As String, ByVal cCond As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
End Class