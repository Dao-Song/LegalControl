Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Public Class frmReport

    Private Sub frmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        'rpDoc.SetParameterValue("cCustName", cCustName)
        cSql = "{tmp_RptApp.AppID}='" & cAppID & "' and {tmp_RptApp.UserID} ='" & cUserID & "' "
        rpDoc.RecordSelectionFormula = cSql
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Public Sub PrintReportMail(ByVal cRptName As String, ByVal cCond As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Public Sub PrintRptDetail(ByVal cRptName As String, ByVal cCond As String, cConID As String)
        Dim rpDoc As New ReportDocument
        PrintContactRpt(cConID)
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Public Sub PrintrptCounter(ByVal cRptName As String, ByVal cCond As String, PrintDate As String)
        Dim rpDoc As New ReportDocument
        Dim dtc As New DataTable
        cSql = "delete tmp_RptContract where UserID ='" & cUserID & "'"
        modCommon.GetExecuteNonQuery(cSql)
        cSql = "select * from pPaymentCounter where PayDate ='" & PrintDate & "'"
        dtc = GetExecuteDataTable1(cSql)
        For i = 0 To dt.Rows.Count - 1
            PrintContactRpt(dtc.Rows(i).Item("ConID"), "ALL")
        Next
        dtc.Dispose()
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond & " and {tmp_RptContract.UserID} ='" & cUserID & "' "
        End If
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    Public Sub PrintReportCounter(ByVal cRptName As String, ByVal cCond As String, _
        ByVal cConID As String, cPrint2Printer As String, _
        ByVal Penalty As String, _
        ByVal Claim As String, _
        ByVal Peroid As String, _
        ByVal Vat As String, _
        ByVal Atten As String, _
        ByVal BathText As String, ByVal Expense1 As String, _
        ByVal Expense2 As String, ByVal Expense3 As String, _
        ByVal Expense4 As String, ByVal Expense5 As String)
        PrintContactRpt(cConID)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond & " and {tmp_RptContract.UserID} ='" & cUserID & "'"
        End If
        rpDoc.SetParameterValue("BathText", BathText)
        rpDoc.SetParameterValue("Penalty", Penalty)
        rpDoc.SetParameterValue("Claim", Claim)
        rpDoc.SetParameterValue("Peroid", Peroid)
        rpDoc.SetParameterValue("Vat", Vat)
        rpDoc.SetParameterValue("Atten", Atten)
        rpDoc.SetParameterValue("Expense1", Expense1)
        rpDoc.SetParameterValue("Expense2", Expense2)
        rpDoc.SetParameterValue("Expense3", Expense3)
        rpDoc.SetParameterValue("Expense4", Expense4)
        rpDoc.SetParameterValue("Expense5", Expense5)
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        If cPrint2Printer = "Y" Then
            Dim printDocument As System.Drawing.Printing.PrintDocument = New System.Drawing.Printing.PrintDocument()
            rpDoc.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName
            rpDoc.PrintToPrinter(1, True, 0, 0)
            Close()
        Else
            crv1.ReportSource = rpDoc
        End If
    End Sub

    Public Sub PrintReportReceipt(ByVal cRptName As String, ByVal cCond As String, ByVal cConID As String, cPrint2Printer As String)
        PrintContactRpt(cConID)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        'rpDoc.SetParameterValue("BathText", "")
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        If cPrint2Printer = "Y" Then
            Dim printDocument As System.Drawing.Printing.PrintDocument = New System.Drawing.Printing.PrintDocument()
            rpDoc.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName
            rpDoc.PrintToPrinter(1, True, 0, 0)
            Close()
        Else
            crv1.ReportSource = rpDoc
        End If
    End Sub
    Public Sub PrintReportInvoice(ByVal cRptName As String, ByVal cCond As String, ByVal cConID As String)
        'PrintContactRpt(cConID)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    Public Sub PrintReportDayTran(ByVal cRptName As String, ByVal cCond As String, ByVal cConID As String)
        'PrintContactRpt(cConID)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Public Sub PrintReportOutSource(ByVal cRptName As String, ByVal cCond As String, ByVal cConID As String)
        PrintContactRptOut(cConID)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    Public Sub PrintReportGL(ByVal cRptName As String, ByVal cCond As String, ByVal cConID As String)
        'PrintContactRpt(cConID)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    Public Sub PrintTermBorrow(ByVal cRptName As String, ByVal cCond As String, ByVal chkBorrow As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If

        rpDoc.SetParameterValue("Borrower", chkBorrow)
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    Public Sub PrintReportMemo(ByVal cRptName As String, ByVal cCond As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    'ส่งแบบพารามิเตอร์ 4ตัว 1appid 4seq 
    Public Sub PrintReportCA(ByVal cRptName As String, ByVal cCond As String, ByVal cSeq1 As String, ByVal cSeq2 As String, ByVal cSeq3 As String, ByVal cSeq4 As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetParameterValue("Part1", cSeq1)
        rpDoc.SetParameterValue("Part2", cSeq2)
        rpDoc.SetParameterValue("Part3", cSeq3)
        rpDoc.SetParameterValue("Part4", cSeq4)
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    Public Sub PrintContactRptOut(ByVal cConFrom As String)
        Dim cAppID As String = ""
        Dim cConDate As String = ""
        Dim cCustName As String = ""
        Dim cSureName As String = ""
        Dim cSureDate As String = ""
        Dim cCustAge As String = ""
        Dim cCustNation As String = ""
        Dim cCustAddr1 As String = ""
        Dim cCustAddr2 As String = ""
        Dim cCarBrand As String = ""
        Dim cCarModel As String = ""
        Dim cLicenceNo As String = ""
        Dim cYearModel As String = ""
        Dim cCarColor As String = ""
        Dim cCarCC As Double = 0
        Dim cCarWeight As Double = 0
        Dim cSerialNo As String = ""
        Dim cChassisNo As String = ""
        Dim cCarUsed As String = ""
        Dim cCarMile As Double = 0
        Dim cPPurchase As Double = 0
        Dim cPBookAmt As Double = 0
        Dim cPDownAmt As Double = 0
        Dim cPRate As Double = 0
        Dim cPPayPeriod As Double = 0
        Dim cPPayPeriodDay As Double = 0
        Dim cPPayAmt As Double = 0
        Dim cPPayVatAmt As Double = 0
        Dim cPPayTotal As Double = 0
        Dim cPPayFirstDate As String = ""
        Dim cPPayVat As Double = 0
        Dim cPPayDiff As Double = 0
        Dim cPPayMRR As Double = 0
        Dim cPAmtWord As String = ""
        Dim cAddrID As Integer
        Dim cAddrSubID As Integer
        Dim cAddrType As Integer
        Dim cUpdateDate As String = ""
        Dim cUpdateTime As String = ""
        Dim cSignDate As String = ""
        Dim cSureAddr1 As String = ""
        Dim cSureAddr2 As String = ""
        Dim cnowdate As String = SaveDateDB(GetDateNowTH) 'Now().ToString("yyyyMMdd", engDateFormat)
        Dim dVat As Double = 0
        Dim dMRR As Double = 0
        Dim cmsg As String = ""
        Dim Province As String = ""
        Dim cPEffRate As Double = 0
        Dim cCarSubModelID As String = ""
        cSql = "delete tmp_RptContract where UserID ='" & cUserID & "'"
        modCommon.GetExecuteNonQuery(cSql)
        cSql = "select * from mControl where sysdesc1='RATE' and sysdesc2='VAT' and sysdate<'" & cnowdate & "' order by sysdate desc "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            dVat = dt1.Rows(0).Item("sysvalue")
        End If
        dt1.Dispose()
        cSql = "select * from mControl where sysdesc1='RATE' and sysdesc2='MRR' and sysdate<'" & cnowdate & "' order by sysdate desc "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            dMRR = FormatNumber(CDbl(dt1.Rows(0).Item("sysvalue")), 3)
        End If
        dt1.Dispose()
        cPPayVat = dVat
        'cPPayMRR = dMRR
        cPPayMRR = GetMRRRate(cnowdate)
        Dim dt0 As New DataTable
        Dim cConID As String
        cSql = "Select AppID, ConDate,ConID from pContract where ConStatus in('C','F') and " _
            & "Conid=  '" & cConFrom & "' "
        dt0 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt0.Rows.Count - 1

            cAppID = dt0.Rows(i).Item("AppID")
            If Not IsDBNull(dt0.Rows(i).Item("ConDate")) Then
                cConDate = dt0.Rows(i).Item("ConDate")
            Else
                cConDate = ""
            End If
            cConID = dt0.Rows(i).Item("ConID")

            cSql = "Select  ConDate,ExpVatRate,ExpMRR from pAppExpense where Conid ='" & cConID & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cConDate = dt1.Rows(0).Item("ConDate")
                cPPayVat = dt1.Rows(0).Item("ExpVatRate")
                'cPPayMRR = dt1.Rows(0).Item("ExpMRR")
                cPPayMRR = GetMRRRate(cConDate)
            End If
            dt1.Dispose()
            'Applicatin
            cSql = "select * from pApplication where AppID='" & cAppID & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                'CarBrandID 
                Dim cCarBrandID As String = ""
                cSql = "Select BrandName as 'name' from mCarBrand where BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "'"
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cCarBrandID = dt2.Rows(0).Item("name")
                End If
                dt2.Dispose()
                'CarModelID 
                Dim cCarModelID As String = ""
                cSql = "Select ModelName as 'name' from mCarModel where  BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "' and  ModelID ='" & dt1.Rows(0).Item("CarModelID") & "'"
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cCarModelID = dt2.Rows(0).Item("name")
                End If
                dt2.Dispose()
                'CarSubModelID 

                cSql = "Select SModelName as 'name' from mCarSubModel where  BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "' and  ModelID ='" & dt1.Rows(0).Item("CarModelID") & "' and  SModelID ='" & dt1.Rows(0).Item("CarSubModelID") & "'"
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cCarSubModelID = dt2.Rows(0).Item("name")
                End If
                dt2.Dispose()

                cCarBrand = cCarBrandID
                cCarModel = cCarModelID
                cLicenceNo = dt1.Rows(0).Item("LicenceNo")
                cYearModel = dt1.Rows(0).Item("YearModel")
                cCarColor = dt1.Rows(0).Item("CarColor")
                cCarCC = dt1.Rows(0).Item("CarCC")
                cCarWeight = 0 'dt1.Rows(0).Item("CarWeight")
                cSerialNo = dt1.Rows(0).Item("SerialNo")
                cChassisNo = dt1.Rows(0).Item("ChassisNo")
                cCarUsed = "" 'dt1.Rows(0).Item("CarUsed")
                cCarMile = 0 'dt1.Rows(0).Item("CarMile")
                cPPurchase = dt1.Rows(0).Item("PPurchase")
                cPBookAmt = 0 ' dt1.Rows(0).Item("PBookAmt")
                cPDownAmt = 0 'dt1.Rows(0).Item("PDownAmt")
                cPRate = dt1.Rows(0).Item("PRate")
                cPPayPeriod = dt1.Rows(0).Item("PPayPeriod")
                cPPayPeriodDay = dt1.Rows(0).Item("PPayPeriodDay")
                cPPayAmt = dt1.Rows(0).Item("PPayAmt")
                cPPayVatAmt = dt1.Rows(0).Item("PPayVatAmt")
                cPPayTotal = dt1.Rows(0).Item("PPayTotal")
                cPPayFirstDate = dt1.Rows(0).Item("PPayFirstDate")
                cPPayDiff = 0 'dt1.Rows(0).Item("PPayDiff")
                'cPAmtWord = GetAmtThaiWord(cPPayPeriod)
                cPAmtWord = GetAmtThaiWord(cPPayTotal * cPPayPeriod)
                Province = "" ' dt1.Rows(0).Item("Province")
                If Not IsDBNull(dt1.Rows(0).Item("PEffRate")) Then
                    cPEffRate = dt1.Rows(0).Item("PEffRate")
                Else
                    cPEffRate = 0
                End If

            End If
            dt1.Dispose()

            ' ผู้เช่าซื้อ
            cSql = "Select * from vCust3 where AppID ='" & cAppID & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cCustName = dt1.Rows(0).Item("CustName") & " " & dt1.Rows(0).Item("CustLastName")
                If IsDBNull(dt1.Rows(0).Item("CustBirth")) Then
                    cCustAge = ""
                Else
                    cCustAge = ShowDate(dt1.Rows(0).Item("CustBirth"))
                End If
                Dim ShowDateB As String = "" ' ShowDateEng(cCustAge)
                Dim cDateB As Date = ""
                ' cCustAge = DateDiff(DateInterval.Year, cDateB, CDate(cConDate))
                '---------------เพิ่มเช็คอายุ-----------
                Dim custMonth As Integer = 0
                Dim PrintMonth As Integer = 0
                Dim custday As Integer = 0
                Dim Printday As Integer = 0
                Dim cAge As Integer = 0
                Dim tmpDate As String = "" 'ShowDateEng(ShowDate(cConDate))
                Dim ContAgeDate As Date = ""
                cAge = 0 ' DateDiff(DateInterval.Year, cDateB, ContAgeDate)
                If PrintMonth < custMonth Then cAge -= 1
                If custMonth = PrintMonth And Printday < custday Then cAge -= 1
                cCustAge = cAge
                '------------------------
                cCustNation = dt1.Rows(0).Item("CustNation")
                If Not IsDBNull(dt1.Rows(0).Item("AddrName")) Then
                    cCustAddr1 &= dt1.Rows(0).Item("AddrName") & " "
                End If
                If Not IsDBNull(dt1.Rows(0).Item("AddrMoo")) Then
                    If Not dt1.Rows(0).Item("AddrMoo").ToString.Equals("") Then
                        cCustAddr1 &= "หมู่ " & dt1.Rows(0).Item("AddrMoo") & " "
                    End If
                End If
                If Not IsDBNull(dt1.Rows(0).Item("AddrSoi")) Then
                    If Not dt1.Rows(0).Item("AddrSoi").ToString.Equals("") Then
                        cCustAddr1 &= "ซอย " & dt1.Rows(0).Item("AddrSoi") & " "
                    End If
                End If

                If Not IsDBNull(dt1.Rows(0).Item("AddrRoad")) Then
                    If Not dt1.Rows(0).Item("AddrRoad").ToString.Equals("") Then
                        cCustAddr1 &= "ถนน " & dt1.Rows(0).Item("AddrRoad") & " "
                    End If
                End If
                cCustAddr2 = fFindAddr(dt1.Rows(0).Item("AddrTambon"), dt1.Rows(0).Item("AddrAumper"), dt1.Rows(0).Item("AddrProvince"), dt1.Rows(0).Item("AddrPostCode"))

                cAddrID = dt1.Rows(0).Item("AddrID")
                cAddrSubID = dt1.Rows(0).Item("AddrSubID")
                cAddrType = dt1.Rows(0).Item("AddrType")
                cUpdateDate = dt1.Rows(0).Item("AddrEffDate")
                cUpdateTime = dt1.Rows(0).Item("AddrEffTime")

            End If
            dt1.Dispose()


            cSql = "select ProvAbb from mProvince where ProvID = '" & Province & "'"

            dt1 = modCommon.GetExecuteDataTable1(cSql)
            Dim cProvAbb As String = ""
            cProvAbb = "" 'dt1.Rows(0).Item("ProvAbb").ToString
            cSql = "Insert into tmp_RptContract values ( " _
                & "'" & cAppID & "', " _
                & "'" & cAddrID & "', " _
                & "'" & cAddrSubID & "', " _
                & "'" & cAddrType & "', " _
                & "'" & cUpdateDate & "', " _
                & "'" & cUpdateTime & "', " _
                & "'" & cConID & "', " _
                & "'" & cConDate & "', " _
                & "'" & cCustName & "', " _
                & "'" & cSureName & "', " _
                & "'" & cSureDate & "', " _
                & "'" & cCustAge & "', " _
                & "'" & cCustNation & "', " _
                & "'" & cCustAddr1 & "', " _
                & "'" & cCustAddr2 & "', " _
                & "'" & cCarBrand & "', " _
                & "'" & cCarModel & "', " _
                & "'" & cLicenceNo & "', " _
                & "'" & cYearModel & "', " _
                & "'" & cCarColor & "', " _
                & "'" & cCarCC & "', " _
                & "'" & cCarWeight & "', " _
                & "'" & cSerialNo & "', " _
                & "'" & cChassisNo & "', " _
                & "'" & cCarUsed & "', " _
                & "'" & cCarMile & "', " _
                & "'" & cPPurchase & "', " _
                & "'" & cPBookAmt & "', " _
                & "'" & cPDownAmt & "', " _
                & "'" & cPRate & "', " _
                & "'" & cPPayPeriod & "', " _
                & "'" & cPPayAmt & "', " _
                & "'" & cPPayVatAmt & "', " _
                & "'" & cPPayTotal & "', " _
                & "'" & cPPayFirstDate & "', " _
                & "'" & cPPayVat & "', " _
                & "'" & cPPayDiff & "', " _
                & "'" & cPPayMRR & "', " _
                & "'" & cPAmtWord & "','" & cUserID & "','" & cPPayPeriodDay & "',''," _
                & "'" & cProvAbb & "','" & cCarSubModelID & "','" & cPEffRate & "')"
            '    & "'" & cProvAbb & "')"
            ' & "'" & cProvAbb & "','" & cCarSubModelID & "','" & cPEffRate & "')"
            cmsg = modCommon.GetExecuteNonQuery(cSql)


        Next
    End Sub
    Public Sub PrintContactRpt(ByVal cConFrom As String, Optional cPrnt As String = "")
        Dim cAppID As String = ""
        Dim cConDate As String = ""
        Dim cCustName As String = ""
        Dim cSureName As String = ""
        Dim cSureDate As String = ""
        Dim cCustAge As String = ""
        Dim cCustNation As String = ""
        Dim cCustAddr1 As String = ""
        Dim cCustAddr2 As String = ""
        Dim cCarBrand As String = ""
        Dim cCarModel As String = ""
        Dim cLicenceNo As String = ""
        Dim cYearModel As String = ""
        Dim cCarColor As String = ""
        Dim cCarCC As Double = 0
        Dim cCarWeight As Double = 0
        Dim cSerialNo As String = ""
        Dim cChassisNo As String = ""
        Dim cCarUsed As String = ""
        Dim cCarMile As Double = 0
        Dim cPPurchase As Double = 0
        Dim cPBookAmt As Double = 0
        Dim cPDownAmt As Double = 0
        Dim cPRate As Double = 0
        Dim cPPayPeriod As Double = 0
        Dim cPPayPeriodDay As Double = 0
        Dim cPPayAmt As Double = 0
        Dim cPPayVatAmt As Double = 0
        Dim cPPayTotal As Double = 0
        Dim cPPayFirstDate As String = ""
        Dim cPPayVat As Double = 0
        Dim cPPayDiff As Double = 0
        Dim cPPayMRR As Double = 0
        Dim cPAmtWord As String = ""
        Dim cAddrID As Integer
        Dim cAddrSubID As Integer
        Dim cAddrType As Integer
        Dim cUpdateDate As String = ""
        Dim cUpdateTime As String = ""
        Dim cSignDate As String = ""
        Dim cSureAddr1 As String = ""
        Dim cSureAddr2 As String = ""
        Dim cnowdate As String = SaveDateDB(GetDateNowTH) 'Now().ToString("yyyyMMdd", engDateFormat)
        Dim dVat As Double = 0
        Dim dMRR As Double = 0
        Dim cmsg As String = ""
        Dim Province As String = ""
        Dim cPEffRate As Double = 0
        Dim cCarSubModelID As String = ""
        If cPrnt = "" Then
            cSql = "delete tmp_RptContract where UserID ='" & cUserID & "'"
            modCommon.GetExecuteNonQuery(cSql)
        End If

        cSql = "select * from mControl where sysdesc1='RATE' and sysdesc2='VAT' and sysdate<'" & cnowdate & "' order by sysdate desc "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            dVat = dt1.Rows(0).Item("sysvalue")
        End If
        dt1.Dispose()
        cSql = "select * from mControl where sysdesc1='RATE' and sysdesc2='MRR' and sysdate<'" & cnowdate & "' order by sysdate desc "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            dMRR = FormatNumber(CDbl(dt1.Rows(0).Item("sysvalue")), 3)
        End If
        dt1.Dispose()
        cPPayVat = dVat
        'cPPayMRR = dMRR
        cPPayMRR = GetMRRRate(cnowdate)
        Dim dt0 As New DataTable
        Dim cConID As String
        cSql = "Select AppID, ConDate,ConID from pContract where ConStatus in('C','F') and " _
            & "Conid=  '" & cConFrom & "' "
        dt0 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt0.Rows.Count - 1

            cAppID = dt0.Rows(i).Item("AppID")
            If Not IsDBNull(dt0.Rows(i).Item("ConDate")) Then
                cConDate = dt0.Rows(i).Item("ConDate")
            Else
                cConDate = ""
            End If
            cConID = dt0.Rows(i).Item("ConID")

            cSql = "Select  ConDate,ExpVatRate,ExpMRR from pAppExpense where Conid ='" & cConID & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cConDate = dt1.Rows(0).Item("ConDate")
                cPPayVat = dt1.Rows(0).Item("ExpVatRate")
                'cPPayMRR = dt1.Rows(0).Item("ExpMRR")
                cPPayMRR = GetMRRRate(cConDate)
            End If
            dt1.Dispose()
            'Applicatin
            cSql = "select * from pApplication where AppID='" & cAppID & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                'CarBrandID 
                Dim cCarBrandID As String = ""
                cSql = "Select BrandName as 'name' from mCarBrand where BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "'"
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cCarBrandID = dt2.Rows(0).Item("name")
                End If
                dt2.Dispose()
                'CarModelID 
                Dim cCarModelID As String = ""
                cSql = "Select ModelName as 'name' from mCarModel where  BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "' and  ModelID ='" & dt1.Rows(0).Item("CarModelID") & "'"
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cCarModelID = dt2.Rows(0).Item("name")
                End If
                dt2.Dispose()
                'CarSubModelID 

                cSql = "Select SModelName as 'name' from mCarSubModel where  BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "' and  ModelID ='" & dt1.Rows(0).Item("CarModelID") & "' and  SModelID ='" & dt1.Rows(0).Item("CarSubModelID") & "'"
                dt2 = modCommon.GetExecuteDataTable1(cSql)
                If dt2.Rows.Count > 0 Then
                    cCarSubModelID = dt2.Rows(0).Item("name")
                End If
                dt2.Dispose()

                cCarBrand = cCarBrandID
                cCarModel = cCarModelID
                cLicenceNo = dt1.Rows(0).Item("LicenceNo")
                cYearModel = dt1.Rows(0).Item("YearModel")
                cCarColor = dt1.Rows(0).Item("CarColor")
                cCarCC = dt1.Rows(0).Item("CarCC")
                cCarWeight = 0 'dt1.Rows(0).Item("CarWeight")
                cSerialNo = "" 'dt1.Rows(0).Item("SerialNo")
                cChassisNo = "" 'dt1.Rows(0).Item("ChassisNo")
                cCarUsed = "" 'dt1.Rows(0).Item("CarUsed")
                cCarMile = 0 'dt1.Rows(0).Item("CarMile")
                cPPurchase = dt1.Rows(0).Item("PPurchase")
                cPBookAmt = 0 ' dt1.Rows(0).Item("PBookAmt")
                cPDownAmt = 0 'dt1.Rows(0).Item("PDownAmt")
                cPRate = dt1.Rows(0).Item("PRate")
                cPPayPeriod = dt1.Rows(0).Item("PPayPeriod")
                cPPayPeriodDay = dt1.Rows(0).Item("PPayPeriodDay")
                cPPayAmt = dt1.Rows(0).Item("PPayAmt")
                cPPayVatAmt = dt1.Rows(0).Item("PPayVatAmt")
                cPPayTotal = dt1.Rows(0).Item("PPayTotal")
                cPPayFirstDate = dt1.Rows(0).Item("PPayFirstDate")
                cPPayDiff = 0 'dt1.Rows(0).Item("PPayDiff")
                'cPAmtWord = GetAmtThaiWord(cPPayPeriod)
                cPAmtWord = GetAmtThaiWord(cPPayTotal * cPPayPeriod)
                Province = "" ' dt1.Rows(0).Item("Province")
                If Not IsDBNull(dt1.Rows(0).Item("PEffRate")) Then
                    cPEffRate = dt1.Rows(0).Item("PEffRate")
                Else
                    cPEffRate = 0
                End If

            End If
            dt1.Dispose()

            ' ผู้เช่าซื้อ
            cSql = "Select * from vCust3 where AppID ='" & cAppID & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                cCustName = dt1.Rows(0).Item("CustName") & " " & dt1.Rows(0).Item("CustLastName")
                If IsDBNull(dt1.Rows(0).Item("CustBirth")) Then
                    cCustAge = ""
                Else
                    cCustAge = ShowDate(dt1.Rows(0).Item("CustBirth"))
                End If
                Dim ShowDateB As String = "" ' ShowDateEng(cCustAge)
                Dim cDateB As Date = ""
                ' cCustAge = DateDiff(DateInterval.Year, cDateB, CDate(cConDate))
                '---------------เพิ่มเช็คอายุ-----------
                Dim custMonth As Integer = 0
                Dim PrintMonth As Integer = 0
                Dim custday As Integer = 0
                Dim Printday As Integer = 0
                Dim cAge As Integer = 0
                Dim tmpDate As String = "" 'ShowDateEng(ShowDate(cConDate))
                Dim ContAgeDate As Date = ""
                cAge = 0 ' DateDiff(DateInterval.Year, cDateB, ContAgeDate)
                If PrintMonth < custMonth Then cAge -= 1
                If custMonth = PrintMonth And Printday < custday Then cAge -= 1
                cCustAge = cAge
                '------------------------
                'cCustNation = dt1.Rows(0).Item("CustNation")
                'If Not IsDBNull(dt1.Rows(0).Item("AddrName")) Then
                '    cCustAddr1 &= dt1.Rows(0).Item("AddrName") & " "
                'End If
                'If Not IsDBNull(dt1.Rows(0).Item("AddrMoo")) Then
                '    If Not dt1.Rows(0).Item("AddrMoo").ToString.Equals("") Then
                '        cCustAddr1 &= "หมู่ " & dt1.Rows(0).Item("AddrMoo") & " "
                '    End If
                'End If
                'If Not IsDBNull(dt1.Rows(0).Item("AddrSoi")) Then
                '    If Not dt1.Rows(0).Item("AddrSoi").ToString.Equals("") Then
                '        cCustAddr1 &= "ซอย " & dt1.Rows(0).Item("AddrSoi") & " "
                '    End If
                'End If

                'If Not IsDBNull(dt1.Rows(0).Item("AddrRoad")) Then
                '    If Not dt1.Rows(0).Item("AddrRoad").ToString.Equals("") Then
                '        cCustAddr1 &= "ถนน " & dt1.Rows(0).Item("AddrRoad") & " "
                '    End If
                'End If
                'cCustAddr2 = fFindAddr(dt1.Rows(0).Item("AddrTambon"), dt1.Rows(0).Item("AddrAumper"), dt1.Rows(0).Item("AddrProvince"), dt1.Rows(0).Item("AddrPostCode"))

                cAddrID = dt1.Rows(0).Item("AddrID")
                cAddrSubID = dt1.Rows(0).Item("AddrSubID")
                cAddrType = dt1.Rows(0).Item("AddrType")
                cUpdateDate = dt1.Rows(0).Item("AddrEffDate")
                cUpdateTime = dt1.Rows(0).Item("AddrEffTime")

            End If
            dt1.Dispose()


            cSql = "select ProvAbb from mProvince where ProvID = '" & Province & "'"

            dt1 = modCommon.GetExecuteDataTable1(cSql)
            Dim cProvAbb As String = ""
            cProvAbb = "" 'dt1.Rows(0).Item("ProvAbb").ToString
            cSql = "Insert into tmp_RptContract values ( " _
                & "'" & cAppID & "', " _
                & "'" & cAddrID & "', " _
                & "'" & cAddrSubID & "', " _
                & "'" & cAddrType & "', " _
                & "'" & cUpdateDate & "', " _
                & "'" & cUpdateTime & "', " _
                & "'" & cConID & "', " _
                & "'" & cConDate & "', " _
                & "'" & cCustName & "', " _
                & "'" & cSureName & "', " _
                & "'" & cSureDate & "', " _
                & "'" & cCustAge & "', " _
                & "'" & cCustNation & "', " _
                & "'" & cCustAddr1 & "', " _
                & "'" & cCustAddr2 & "', " _
                & "'" & cCarBrand & "', " _
                & "'" & cCarModel & "', " _
                & "'" & cLicenceNo & "', " _
                & "'" & cYearModel & "', " _
                & "'" & cCarColor & "', " _
                & "'" & cCarCC & "', " _
                & "'" & cCarWeight & "', " _
                & "'" & cSerialNo & "', " _
                & "'" & cChassisNo & "', " _
                & "'" & cCarUsed & "', " _
                & "'" & cCarMile & "', " _
                & "'" & cPPurchase & "', " _
                & "'" & cPBookAmt & "', " _
                & "'" & cPDownAmt & "', " _
                & "'" & cPRate & "', " _
                & "'" & cPPayPeriod & "', " _
                & "'" & cPPayAmt & "', " _
                & "'" & cPPayVatAmt & "', " _
                & "'" & cPPayTotal & "', " _
                & "'" & cPPayFirstDate & "', " _
                & "'" & cPPayVat & "', " _
                & "'" & cPPayDiff & "', " _
                & "'" & cPPayMRR & "', " _
                & "'" & cPAmtWord & "','" & cUserID & "','" & cPPayPeriodDay & "',''," _
                & "'" & cProvAbb & "','" & cCarSubModelID & "','" & cPEffRate & "')"
            '    & "'" & cProvAbb & "')"
            ' & "'" & cProvAbb & "','" & cCarSubModelID & "','" & cPEffRate & "')"
            cmsg = modCommon.GetExecuteNonQuery(cSql)


        Next
    End Sub
    Public Sub PrintCounterPay(ByVal cRptName As String, ByVal cCond As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Public Sub PrintSearchOut(ByVal cRptName As String, ByVal pConID As String, _
                              ByVal pHeader As String, _
                                ByVal pCust As String, _
                                ByVal pBrand As String, _
                                ByVal pLicense As String, _
                                ByVal pPenalty As String, _
                                ByVal pOutstanding As String, _
                                ByVal pUnpaid As String, _
                                ByVal pVAT As String, _
                                ByVal pRelease As String, _
                                ByVal pTotal As String, _
                                ByVal pInsurance As String, _
                                ByVal pOther As String, _
                                ByVal pNet As String, _
                                ByVal pDue As String, _
                                ByVal pDisc As String, _
                                ByVal AsOfDate As String, _
                                ByVal LastPayDate As String, _
                                ByVal DueDate As String, _
                                ByVal TrackFee As String, _
                                ByVal CallFee As String, _
                                ByVal Man3 As String, _
                                ByVal EType As String, ByVal EAmt As String, _
                                ByVal EType2 As String, ByVal EAmt2 As String, _
                                ByVal EType3 As String, ByVal EAmt3 As String, _
                                ByVal EType4 As String, ByVal EAmt4 As String, _
                                ByVal EType5 As String, ByVal EAmt5 As String, _
                                ByVal PrNote As String, ByVal OutPeriod As String, _
                                ByVal OutVat As String, ByVal Discount As String, _
                                ByVal PNo As String, ByVal PDate As String, ByVal AccFee As String)


        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        rpDoc.SetParameterValue("Header", pHeader)
        rpDoc.SetParameterValue("Penalty", pPenalty)
        rpDoc.SetParameterValue("Outstanding", pOutstanding)
        rpDoc.SetParameterValue("Unpaid", pUnpaid)
        rpDoc.SetParameterValue("PLeft", pDue)
        rpDoc.SetParameterValue("VAT", pVAT)
        rpDoc.SetParameterValue("Release", pRelease)
        rpDoc.SetParameterValue("Total", pTotal)
        rpDoc.SetParameterValue("Insurance", pInsurance)
        rpDoc.SetParameterValue("Other", pOther)
        '      rpDoc.SetParameterValue("pKeep", pDisc)
        rpDoc.SetParameterValue("Net", pNet)
        rpDoc.SetParameterValue("Customer", pCust)
        rpDoc.SetParameterValue("Brand", pBrand)
        rpDoc.SetParameterValue("License", pLicense)
        rpDoc.SetParameterValue("ConID", pConID)

        rpDoc.SetParameterValue("AsOfDate", AsOfDate)
        rpDoc.SetParameterValue("LastPayDate", LastPayDate)
        rpDoc.SetParameterValue("FristPayDate", DueDate)
        rpDoc.SetParameterValue("TrackFee", TrackFee)
        rpDoc.SetParameterValue("CallFee", CallFee)
        rpDoc.SetParameterValue("Man3", Man3)

        rpDoc.SetParameterValue("EType", EType)
        rpDoc.SetParameterValue("EAmt", EAmt)
        rpDoc.SetParameterValue("EType2", EType2)
        rpDoc.SetParameterValue("EAmt2", EAmt2)
        rpDoc.SetParameterValue("EType3", EType3)
        rpDoc.SetParameterValue("EAmt3", EAmt3)
        rpDoc.SetParameterValue("EType4", EType4)
        rpDoc.SetParameterValue("EAmt4", EAmt4)
        rpDoc.SetParameterValue("EType5", EType5)
        rpDoc.SetParameterValue("EAmt5", EAmt5)
        rpDoc.SetParameterValue("PrNote", PrNote)
        rpDoc.SetParameterValue("outperiod", OutPeriod)
        rpDoc.SetParameterValue("outVat", OutVat)
        rpDoc.SetParameterValue("Discount", Discount)
        rpDoc.SetParameterValue("PNo", PNo)
        rpDoc.SetParameterValue("PDate", PDate)
        rpDoc.SetParameterValue("AccFee", AccFee)
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Public Sub PrintProfit(ByVal cRptName As String, _
                           ByVal cCon As String, _
                           ByVal RepType As String)

        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        rpDoc.SetParameterValue("Report", RepType)
        rpDoc.RecordSelectionFormula = cCon
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub


    Public Sub PrintBlueCard(ByVal cConID As String, ByVal cRptName As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\" & cRptName)
        Dim cAppID As String = ""
        cSql = "Select * from pContract where ConID ='" & cConID & "'"
        dt2 = modCommon.GetExecuteDataTable1(cSql)
        If dt2.Rows.Count > 0 Then
            cAppID = dt2.Rows(0).Item("AppID")
        End If
        dt2.Dispose()

        SaveTmpGuran(cAppID)
        SaveTmpRptAppl(cAppID, cConID)
        Dim insureco As String = ""
        cSql = "select * from pAppInsure where AppID = '" & cAppID & "'"
        Dim dtinsure As New DataTable
        dtinsure = GetExecuteDataTable1(cSql)
        If dtinsure.Rows.Count > 0 Then
            If dtinsure.Rows(0).Item("InsureType").ToString.Equals("1") Then
                insureco = "ประกันชั้น 1"
            ElseIf dtinsure.Rows(0).Item("InsureType").ToString.Equals("2") Then
                insureco = "ประกันชั้น 5"
            ElseIf dtinsure.Rows(0).Item("InsureType").ToString.Equals("3") Then
                insureco = "ประกันชั้น 3"
            ElseIf dtinsure.Rows(0).Item("InsureType").ToString.Equals("4") Then
                insureco = dtinsure.Rows(0).Item("InsureDesc").ToString
            End If
            Dim dtinsureco As New DataTable
            If Not dtinsure.Rows(0).Item("InsureCo").ToString.Equals("") Then
                cSql = "select * from mInsurance where InsureID ='" & dtinsure.Rows(0).Item("InsureCo").ToString & "'"
                dtinsureco = GetExecuteDataTable1(cSql)
                If dtinsureco.Rows.Count > 0 Then
                    insureco = dtinsureco.Rows(0).Item("InsureName").ToString & "  " & insureco
                End If
            End If
            Dim dtinsurestatus As New DataTable
            If insureco.Equals("") Then
                cSql = "select * from mStatusInsure where statusinsureid = '" & dtinsure.Rows(0).Item("InsureID") & "'"
                dtinsurestatus = GetExecuteDataTable1(cSql)
                If dtinsurestatus.Rows.Count > 0 Then
                    insureco = dtinsurestatus.Rows(0).Item("StatusInsureName").ToString
                End If
            End If
            dtinsure.Dispose()
            dtinsureco.Dispose()
            dtinsurestatus.Dispose()
        End If
        Dim cGuanNum As Integer = 0
        cSql = "Select  * from vcust1  where AppID ='" & cAppID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        cGuanNum = dt1.Rows.Count
        dt1.Dispose() 'guarantee
        rpDoc.SetParameterValue("InsuranceCoWDesc", insureco)
        rpDoc.SetParameterValue("cGuanNum", cGuanNum)
        cSql = "{tmp_RptApp.AppID}='" & cAppID & "' and {tmp_RptApp.UserID} ='" & cUserID & "' and {View_DetailPayment.PayNo} > 0 "
        rpDoc.RecordSelectionFormula = cSql
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub crv1_Load(sender As Object, e As EventArgs) Handles crv1.Load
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
        crv1.ShowZoomButton = False
        crv1.EnableDrillDown = False
        crv1.EnableRefresh = False
        crv1.EnableToolTips = False
        crv1.AllowDrop = False
        crv1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
    End Sub
    Public Sub PrintSum(ByVal cAppID As String, _
    ByVal lblConID As String, _
    ByVal lblCarBrand As String, _
    ByVal lblLicence As String, _
    ByVal lblLoan As String, _
    ByVal lblCust As String, _
    ByVal lblChq As String, _
    ByVal lblApp As String, _
    ByVal lblDeal As String, _
    ByVal lblPurchase As String, _
    ByVal lblTax As String, _
    ByVal lblComm As String, _
    ByVal lblWithTax As String, _
    ByVal lblNet1 As String, _
    ByVal lblNet2 As String, _
    ByVal lblBefore As String, _
    ByVal lblBeforeAmt As String, _
    ByVal lblNet3 As String, _
    ByVal txtChq1 As String, _
    ByVal txtChq2 As String, _
    ByVal txtAudit As String, _
    ByVal txtAvoid As String, _
    ByVal txtInsure As String, _
    ByVal txtDeal As String, _
    ByVal txtChq As String, _
    ByVal txtRemark As String, ByVal txtChequeDate As String, ByVal txtChequeNo As String, _
    ByVal sumexp As String, ByVal cInsureType As String, ByVal AppTypeFromAO As String, _
    ByVal NetAfterOC As String, ByVal ValofOC As String, ByVal OCRemark As String, _
    ByVal chkPayFirst As String, ByVal ProvAbb As String, ByVal apptypeClear As String, _
    ByVal ChequeStaff As String)
        Dim rpDoc2 As New ReportDocument
        'If lblDeal.Equals(lblChq) Then
        '    lblDeal = ""
        'End If

        rpDoc2.Load(Application.StartupPath & "\rpConSum.rpt")
        rpDoc2.SetParameterValue("cConID", lblConID)
        rpDoc2.SetParameterValue("cBrand", lblCarBrand)
        rpDoc2.SetParameterValue("cLicence", lblLicence)
        rpDoc2.SetParameterValue("cLoan", lblLoan)
        rpDoc2.SetParameterValue("cCust", lblCust)
        rpDoc2.SetParameterValue("cChqName", lblChq)
        rpDoc2.SetParameterValue("cAppName", lblApp)
        rpDoc2.SetParameterValue("cDealName", lblDeal)
        rpDoc2.SetParameterValue("dPurchase", lblPurchase)
        rpDoc2.SetParameterValue("dTax", lblTax)
        rpDoc2.SetParameterValue("dComm", lblComm)
        rpDoc2.SetParameterValue("dWithTax", lblWithTax)
        rpDoc2.SetParameterValue("dNet1", lblNet1)
        rpDoc2.SetParameterValue("dNet2", lblNet2)
        rpDoc2.SetParameterValue("iBefore", lblBefore)
        rpDoc2.SetParameterValue("dBeforeAmt", lblBeforeAmt)
        rpDoc2.SetParameterValue("dNet3", lblNet3)
        rpDoc2.SetParameterValue("dChq1", ChkNumber(txtChq1))
        rpDoc2.SetParameterValue("dChq2", ChkNumber(txtChq2))
        rpDoc2.SetParameterValue("dAudit", ChkNumber(txtAudit))
        rpDoc2.SetParameterValue("dAvoid", ChkNumber(txtAvoid))
        rpDoc2.SetParameterValue("dInsure", ChkNumber(txtInsure))
        rpDoc2.SetParameterValue("chqDealerName", txtDeal)
        rpDoc2.SetParameterValue("chqAppName", txtChq)
        rpDoc2.SetParameterValue("ExpRemark", txtRemark)
        rpDoc2.SetParameterValue("CashChkDate", txtChequeDate)
        rpDoc2.SetParameterValue("CashCheckNo", txtChequeNo)
        rpDoc2.SetParameterValue("Sumexp", sumexp)
        rpDoc2.SetParameterValue("InsureType", cInsureType)
        rpDoc2.SetParameterValue("ApptypefromAO", AppTypeFromAO)
        rpDoc2.SetParameterValue("OCRemark", OCRemark)
        rpDoc2.SetParameterValue("OCVal", ValofOC)
        rpDoc2.SetParameterValue("NetAfterOC", NetAfterOC)
        rpDoc2.SetParameterValue("chkPayFirst", chkPayFirst)
        rpDoc2.SetParameterValue("cProvAbb", ProvAbb)
        rpDoc2.SetParameterValue("Apptype", apptypeClear)
        rpDoc2.SetParameterValue("ChequeCommType", ChequeStaff)
        cSql = "{pAppExpense.ConID}='" & lblConID & "' "
        rpDoc2.RecordSelectionFormula = cSql
        rpDoc2.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc2
    End Sub
    Public Sub PrintDocExpse(ByVal cConID As String)
        Dim rpDoc2 As New ReportDocument
        rpDoc2.Load(Application.StartupPath & "\rpContractExp.rpt")
        cSql = "{tmp_RptExpense.ConID}='" & cConID & "' and {tmp_RptExpense.UserID}='" & cUserID & "' "
        rpDoc2.RecordSelectionFormula = cSql
        rpDoc2.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc2

    End Sub
    Public Sub PrintRemain(ByVal as_type As String, ByVal as_date As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\rpPaymentLoad2.rpt")
        If as_type = "Y" Then
            cSql = "{pPayment_Banking.MapFlag} startswith ['X', 'Y']"
        Else
            cSql = "{pPayment_Banking.MapFlag} = '" & as_type & "'"
        End If

        If as_date <> "" Then
            cSql += " And {pPayment_Banking.PayDate} = '" & as_date & "'"
        End If

        'cSql = "{pPayment_LoadFile.FileName}='" & cPayDate & "' "
        'cSql = "{pPayment_LoadFile.FileName}='" & txtfile_name.Text & "' "
        rpDoc.RecordSelectionFormula = cSql
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc


    End Sub
    Public Sub Print50tawi(ByVal cConID As String, ByVal chqName As String, ByVal chqaddr As String, ByVal chqcardid As String, ByVal tw As String)
        Dim rpDoc2 As New ReportDocument
        rpDoc2.Load(Application.StartupPath & "\rpTax50Tawi.rpt")
        cSql = "{pAppExpense.ConID}='" & cConID & "'"
        rpDoc2.SetParameterValue("ChequeName", chqName)
        rpDoc2.SetParameterValue("ChequeAddr", chqaddr)
        rpDoc2.SetParameterValue("ChequeCardID", chqcardid)
        rpDoc2.SetParameterValue("Thaiword", tw)
        rpDoc2.RecordSelectionFormula = cSql
        rpDoc2.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc2
    End Sub
    Public Sub PrintCheque(ByVal chqname As String, ByVal chqno As String, ByVal ChqDate As String, ByVal Amt As String, ByVal AmtWord As String)
        Dim rpDoc2 As New ReportDocument
        rpDoc2.Load(Application.StartupPath & "\rpCheque.rpt")
        rpDoc2.SetParameterValue("cChequeName", chqname)
        rpDoc2.SetParameterValue("Chqno", chqno)
        rpDoc2.SetParameterValue("cDate", ChqDate)
        rpDoc2.SetParameterValue("cAmt", Amt)
        rpDoc2.SetParameterValue("cAmtWord", AmtWord)
        rpDoc2.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc2
    End Sub
    Public Sub PrintContact(ByVal cConID As String, ByVal cConType As String, Optional a As String = "")
        Dim cAppID As String = ""
        Dim cConDate As String = ""
        Dim cCustName As String = ""
        Dim cSureName As String = ""
        Dim cSureDate As String = ""
        Dim cCustAge As String = ""
        Dim cCustNation As String = ""
        Dim cCustAddr1 As String = ""
        Dim cCustAddr2 As String = ""
        Dim cCarBrand As String = ""
        Dim cCarModel As String = ""
        Dim cLicenceNo As String = ""
        Dim cYearModel As String = ""
        Dim cCarColor As String = ""
        Dim cCarCC As Double = 0
        Dim cCarWeight As Double = 0
        Dim cSerialNo As String = ""
        Dim cChassisNo As String = ""
        Dim cCarUsed As String = ""
        Dim cCarMile As Double = 0
        Dim cPPurchase As Double = 0
        Dim cPBookAmt As Double = 0
        Dim cPDownAmt As Double = 0
        Dim cPRate As Double = 0
        Dim cPPayPeriod As Double = 0
        Dim cPPayPeriodDay As Double = 0
        Dim cPPayAmt As Double = 0
        Dim cPPayVatAmt As Double = 0
        Dim cPPayTotal As Double = 0
        Dim cPPayFirstDate As String = ""
        Dim cPPayVat As Double = 0
        Dim cPPayDiff As Double = 0
        Dim cPPayMRR As Double = 0
        Dim cPAmtWord As String = ""
        Dim cAddrID As Integer
        Dim cAddrSubID As Integer
        Dim cAddrType As Integer
        Dim cUpdateDate As String = ""
        Dim cUpdateTime As String = ""
        Dim cSignDate As String = ""
        Dim cSureAddr1 As String = ""
        Dim cSureAddr2 As String = ""
        Dim cnowdate As String = SaveDateDB(GetDateNowTH) 'Now().ToString("yyyyMMdd", engDateFormat)
        Dim dVat As Double = 0
        Dim dMRR As Double = 0
        Dim cmsg As String = ""
        Dim Province As String = ""
        Dim cPEffRate As Double = 0
        Dim cCarSubModelID As String = ""
        cSql = "select * from mControl where sysdesc1='RATE' and sysdesc2='VAT' and sysdate<'" & cnowdate & "' order by sysdate desc "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            dVat = dt1.Rows(0).Item("sysvalue")
        End If
        dt1.Dispose()
        cSql = "select * from mControl where sysdesc1='RATE' and sysdesc2='MRR' and sysdate<'" & cnowdate & "' order by sysdate desc "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            dMRR = FormatNumber(CDbl(dt1.Rows(0).Item("sysvalue")), 3)
        End If
        dt1.Dispose()
        cPPayVat = dVat
        'cPPayMRR = dMRR
        cPPayMRR = GetMRRRate(cnowdate)
        cSql = "Select AppID, ConDate from pContract where Conid ='" & cConID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cAppID = dt1.Rows(0).Item("AppID")
            cConDate = dt1.Rows(0).Item("ConDate")
        End If
        dt1.Dispose()
        cSql = "Select  ConDate,ExpVatRate,ExpMRR from pAppExpense where Conid ='" & cConID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cConDate = dt1.Rows(0).Item("ConDate")
            cPPayVat = dt1.Rows(0).Item("ExpVatRate")
            'cPPayMRR = dt1.Rows(0).Item("ExpMRR")
            cPPayMRR = GetMRRRate(cConDate)
        End If
        dt1.Dispose()
        'Applicatin
        cSql = "select * from pApplication where AppID='" & cAppID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            'CarBrandID 
            Dim cCarBrandID As String = ""
            cSql = "Select BrandName as 'name' from mCarBrand where BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCarBrandID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'CarModelID 
            Dim cCarModelID As String = ""
            cSql = "Select ModelName as 'name' from mCarModel where  BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "' and  ModelID ='" & dt1.Rows(0).Item("CarModelID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCarModelID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'CarSubModelID 

            cSql = "Select SModelName as 'name' from mCarSubModel where  BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "' and  ModelID ='" & dt1.Rows(0).Item("CarModelID") & "' and  SModelID ='" & dt1.Rows(0).Item("CarSubModelID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCarSubModelID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()

            cCarBrand = cCarBrandID
            cCarModel = cCarModelID
            cLicenceNo = dt1.Rows(0).Item("LicenceNo")
            cYearModel = dt1.Rows(0).Item("YearModel")
            cCarColor = dt1.Rows(0).Item("CarColor")
            cCarCC = dt1.Rows(0).Item("CarCC")
            cCarWeight = dt1.Rows(0).Item("CarWeight")
            cSerialNo = dt1.Rows(0).Item("SerialNo")
            cChassisNo = dt1.Rows(0).Item("ChassisNo")
            cCarUsed = dt1.Rows(0).Item("CarUsed")
            cCarMile = dt1.Rows(0).Item("CarMile")
            cPPurchase = dt1.Rows(0).Item("PPurchase")
            cPBookAmt = dt1.Rows(0).Item("PBookAmt")
            cPDownAmt = dt1.Rows(0).Item("PDownAmt")
            cPRate = dt1.Rows(0).Item("PRate")
            cPPayPeriod = dt1.Rows(0).Item("PPayPeriod")
            cPPayPeriodDay = dt1.Rows(0).Item("PPayPeriodDay")
            cPPayAmt = dt1.Rows(0).Item("PPayAmt")
            cPPayVatAmt = dt1.Rows(0).Item("PPayVatAmt")
            cPPayTotal = dt1.Rows(0).Item("PPayTotal")
            cPPayFirstDate = dt1.Rows(0).Item("PPayFirstDate")
            cPPayDiff = dt1.Rows(0).Item("PPayDiff")
            'cPAmtWord = GetAmtThaiWord(cPPayPeriod)
            cPAmtWord = GetAmtThaiWord(cPPayTotal * cPPayPeriod)
            Province = dt1.Rows(0).Item("Province")
            cPEffRate = dt1.Rows(0).Item("PEffRate")
        End If
        dt1.Dispose()

        ' ผู้เช่าซื้อ
        cSql = "Select * from vCust3 where AppID ='" & cAppID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cCustName = dt1.Rows(0).Item("CustName") & " " & dt1.Rows(0).Item("CustLastName")
            If IsDBNull(dt1.Rows(0).Item("CustBirth")) Then
                cCustAge = ""
            Else
                cCustAge = ShowDate(dt1.Rows(0).Item("CustBirth"))
            End If
            Dim ShowDateB As String = ShowDateEng(cCustAge)
            Dim cDateB As Date = Mid(ShowDateB, 7, 4) & "-" & Mid(ShowDateB, 4, 2) & "-" & Mid(ShowDateB, 1, 2)
            ' cCustAge = DateDiff(DateInterval.Year, cDateB, CDate(cConDate))
            '---------------เพิ่มเช็คอายุ-----------
            Dim custMonth As Integer = Mid(cCustAge, 4, 2)
            Dim PrintMonth As Integer = Mid(cConDate, 5, 2)
            Dim custday As Integer = Mid(cCustAge, 1, 2)
            Dim Printday As Integer = Mid(cConDate, 7, 2)
            Dim cAge As Integer = 0
            Dim tmpDate As String = ShowDateEng(ShowDate(cConDate))
            Dim ContAgeDate As Date = Mid(tmpDate, 7, 4) & "-" & Mid(tmpDate, 4, 2) & "-" & Mid(tmpDate, 1, 2)
            cAge = DateDiff(DateInterval.Year, cDateB, ContAgeDate)
            If PrintMonth < custMonth Then cAge -= 1
            If custMonth = PrintMonth And Printday < custday Then cAge -= 1
            cCustAge = cAge
            '------------------------
            cCustNation = dt1.Rows(0).Item("CustNation")
            If Not IsDBNull(dt1.Rows(0).Item("AddrName")) Then
                cCustAddr1 &= dt1.Rows(0).Item("AddrName") & " "
            End If
            If Not IsDBNull(dt1.Rows(0).Item("AddrMoo")) Then
                If Not dt1.Rows(0).Item("AddrMoo").ToString.Equals("") Then
                    cCustAddr1 &= "หมู่ " & dt1.Rows(0).Item("AddrMoo") & " "
                End If
            End If
            If Not IsDBNull(dt1.Rows(0).Item("AddrSoi")) Then
                If Not dt1.Rows(0).Item("AddrSoi").ToString.Equals("") Then
                    cCustAddr1 &= "ซอย " & dt1.Rows(0).Item("AddrSoi") & " "
                End If
            End If

            If Not IsDBNull(dt1.Rows(0).Item("AddrRoad")) Then
                If Not dt1.Rows(0).Item("AddrRoad").ToString.Equals("") Then
                    cCustAddr1 &= "ถนน " & dt1.Rows(0).Item("AddrRoad") & " "
                End If
            End If
            cCustAddr2 = fFindAddr(dt1.Rows(0).Item("AddrTambon"), dt1.Rows(0).Item("AddrAumper"), dt1.Rows(0).Item("AddrProvince"), dt1.Rows(0).Item("AddrPostCode"))

            cAddrID = dt1.Rows(0).Item("AddrID")
            cAddrSubID = dt1.Rows(0).Item("AddrSubID")
            cAddrType = dt1.Rows(0).Item("AddrType")
            cUpdateDate = dt1.Rows(0).Item("AddrEffDate")
            cUpdateTime = dt1.Rows(0).Item("AddrEffTime")

        End If
        dt1.Dispose()

        cSql = "delete tmp_RptContract where UserID ='" & cUserID & "' and AppID ='" & cAppID & "'"
        modCommon.GetExecuteNonQuery(cSql)

        cSql = "select ProvAbb from mProvince where ProvID = '" & Province & "'"

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim cProvAbb As String = ""
        cProvAbb = dt1.Rows(0).Item("ProvAbb").ToString
        cSql = "Insert into tmp_RptContract values ( " _
            & "'" & cAppID & "', " _
            & "'" & cAddrID & "', " _
            & "'" & cAddrSubID & "', " _
            & "'" & cAddrType & "', " _
            & "'" & cUpdateDate & "', " _
            & "'" & cUpdateTime & "', " _
            & "'" & cConID & "', " _
            & "'" & cConDate & "', " _
            & "'" & cCustName & "', " _
            & "'" & cSureName & "', " _
            & "'" & cSureDate & "', " _
            & "'" & cCustAge & "', " _
            & "'" & cCustNation & "', " _
            & "'" & cCustAddr1 & "', " _
            & "'" & cCustAddr2 & "', " _
            & "'" & cCarBrand & "', " _
            & "'" & cCarModel & "', " _
            & "'" & cLicenceNo & "', " _
            & "'" & cYearModel & "', " _
            & "'" & cCarColor & "', " _
            & "'" & cCarCC & "', " _
            & "'" & cCarWeight & "', " _
            & "'" & cSerialNo & "', " _
            & "'" & cChassisNo & "', " _
            & "'" & cCarUsed & "', " _
            & "'" & cCarMile & "', " _
            & "'" & cPPurchase & "', " _
            & "'" & cPBookAmt & "', " _
            & "'" & cPDownAmt & "', " _
            & "'" & cPRate & "', " _
            & "'" & cPPayPeriod & "', " _
            & "'" & cPPayAmt & "', " _
            & "'" & cPPayVatAmt & "', " _
            & "'" & cPPayTotal & "', " _
            & "'" & cPPayFirstDate & "', " _
            & "'" & cPPayVat & "', " _
            & "'" & cPPayDiff & "', " _
            & "'" & cPPayMRR & "', " _
            & "'" & cPAmtWord & "','" & cUserID & "','" & cPPayPeriodDay & "',''," _
            & "'" & cProvAbb & "','" & cCarSubModelID & "','" & cPEffRate & "')"
        '   & "'" & cProvAbb & "')"
        ' & "'" & cProvAbb & "','" & cCarSubModelID & "','" & cPEffRate & "')"
        cmsg = modCommon.GetExecuteNonQuery(cSql)
        If cmsg = "" Then
            ' ผู้ค้ำประกัน
            cSql = "select * from vCust4 where AppID='" & cAppID & "' "
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count = 0 Then
                cSql = "select * from pAddress where AppID='" & cAppID & "' and AddrID=1 and AddrSubID=0 and AddrType =3"
                dt1 = modCommon.GetExecuteDataTable1(cSql)
            End If
            For i = 0 To dt1.Rows.Count - 1
                cSureAddr1 = ""
                cSureName = dt1.Rows(i).Item("CustName") & " " & dt1.Rows(i).Item("CustLastName")
                If Not IsDBNull(dt1.Rows(i).Item("AddrName")) Then
                    cSureAddr1 &= dt1.Rows(i).Item("AddrName") & " "
                End If
                If Not IsDBNull(dt1.Rows(i).Item("AddrMoo")) Then
                    If Not dt1.Rows(i).Item("AddrMoo").ToString.Equals("") Then
                        cSureAddr1 &= "หมู่ " & dt1.Rows(i).Item("AddrMoo") & " "
                    End If
                End If
                If Not IsDBNull(dt1.Rows(i).Item("AddrSoi")) Then
                    If Not dt1.Rows(i).Item("AddrSoi").ToString.Equals("") Then
                        cSureAddr1 &= "ซอย " & dt1.Rows(i).Item("AddrSoi") & " "
                    End If
                End If

                If Not IsDBNull(dt1.Rows(i).Item("AddrRoad")) Then
                    If Not dt1.Rows(i).Item("AddrRoad").ToString.Equals("") Then
                        cSureAddr1 &= "ถนน " & dt1.Rows(i).Item("AddrRoad") & " "
                    End If
                End If
                cCustAddr2 = fFindAddr(dt1.Rows(i).Item("AddrTambon"), dt1.Rows(i).Item("AddrAumper"), dt1.Rows(i).Item("AddrProvince"), dt1.Rows(i).Item("AddrPostCode"))

                cAddrID = dt1.Rows(i).Item("AddrID")
                cAddrSubID = dt1.Rows(i).Item("AddrSubID")
                cAddrType = dt1.Rows(i).Item("AddrType")
                cUpdateDate = dt1.Rows(i).Item("AddrEffDate")
                cUpdateTime = dt1.Rows(i).Item("AddrEffTime")
                If Not IsDBNull(dt1.Rows(i).Item("SignDate")) Then
                    cSignDate = dt1.Rows(i).Item("SignDate")
                Else
                    cSql = "select isnull(SignDate,'') SignDate from pAddress where AppID='" & cAppID & "' and AddrID=1 and AddrSubID=0 and AddrType =1"
                    dt2 = modCommon.GetExecuteDataTable2(cSql)
                    If dt2.Rows.Count > 0 Then

                        cSignDate = dt2.Rows(0).Item("SignDate")
                    End If
                    dt2.Dispose()
                End If

                cSql = "Insert into tmp_RptContract values ( " _
                    & "'" & cAppID & "', " _
                    & "'" & cAddrID & "', " _
                    & "'" & cAddrSubID & "', " _
                    & "'" & cAddrType & "', " _
                    & "'" & cUpdateDate & "', " _
                    & "'" & cUpdateTime & "', " _
                    & "'" & cConID & "', " _
                    & "'" & cConDate & "', " _
                    & "'" & cCustName & "', " _
                    & "'" & cSureName & "', " _
                    & "'" & cSureDate & "', " _
                    & "'" & cCustAge & "', " _
                    & "'" & cCustNation & "', " _
                    & "'" & cSureAddr1 & "', " _
                    & "'" & cCustAddr2 & "', " _
                    & "'" & cCarBrand & "', " _
                    & "'" & cCarModel & "', " _
                    & "'" & cLicenceNo & "', " _
                    & "'" & cYearModel & "', " _
                    & "'" & cCarColor & "', " _
                    & "'" & cCarCC & "', " _
                    & "'" & cCarWeight & "', " _
                    & "'" & cSerialNo & "', " _
                    & "'" & cChassisNo & "', " _
                    & "'" & cCarUsed & "', " _
                    & "'" & cCarMile & "', " _
                    & "'" & cPPurchase & "', " _
                    & "'" & cPBookAmt & "', " _
                    & "'" & cPDownAmt & "', " _
                    & "'" & cPRate & "', " _
                    & "'" & cPPayPeriod & "', " _
                    & "'" & cPPayAmt & "', " _
                    & "'" & cPPayVatAmt & "', " _
                    & "'" & cPPayTotal & "', " _
                    & "'" & cPPayFirstDate & "', " _
                    & "'" & cPPayVat & "', " _
                    & "'" & cPPayDiff & "', " _
                    & "'" & cPPayMRR & "', " _
                    & "'" & cPAmtWord & "', " _
                    & "'" & cUserID & "', " _
                    & "'" & cPPayPeriodDay & "', " _
                    & "'" & cSignDate & "'," _
                    & "'" & cProvAbb & "','" & cCarSubModelID & "','" & cPEffRate & "') "
                cmsg = modCommon.GetExecuteNonQuery(cSql)
            Next
            dt1.Dispose()

        End If
        Dim rpDoc As New ReportDocument
        If cConType = "NEW" Then
            rpDoc.Load(Application.StartupPath & "\rpContractNew.rpt")
        Else
            rpDoc.Load(Application.StartupPath & "\rpContract.rpt")
        End If
        cSql = "{tmp_RptContract.ConID}='" & cConID & "' and {tmp_RptContract.UserID} ='" & cUserID & "' "
        rpDoc.DataDefinition.RecordSelectionFormula = cSql
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
        If a = "" Then
            Dim csupdate As String = "update pAppexpense set PrnConFlag = 'Y',PrnConUserID ='" & cUserID & "'" _
                               & ",PrnConDate = '" & cnowdate & "' ,PrnConTime ='" & Now.ToString("HH:mm:ss", engDateFormat) & "'" _
                               & "where conid = '" & cConID & "'"
            GetExecuteNonQuery(csupdate)
        End If

    End Sub

    Public Sub PrintContactEff(ByVal cConID As String, Optional a As String = "")
        Dim cAppID As String = ""
        Dim cConDate As String = ""
        Dim cCustName As String = ""
        Dim cSureName As String = ""
        Dim cSureDate As String = ""
        Dim cCustAge As String = ""
        Dim cCustNation As String = ""
        Dim cCustAddr1 As String = ""
        Dim cCustAddr2 As String = ""
        Dim cCarBrand As String = ""
        Dim cCarModel As String = ""
        Dim cLicenceNo As String = ""
        Dim cYearModel As String = ""
        Dim cCarColor As String = ""
        Dim cCarCC As Double = 0
        Dim cCarWeight As Double = 0
        Dim cSerialNo As String = ""
        Dim cChassisNo As String = ""
        Dim cCarUsed As String = ""
        Dim cCarMile As Double = 0
        Dim cPPurchase As Double = 0
        Dim cPBookAmt As Double = 0
        Dim cPDownAmt As Double = 0
        Dim cPRate As Double = 0
        Dim cPPayPeriod As Double = 0
        Dim cPPayPeriodDay As Double = 0
        Dim cPPayAmt As Double = 0
        Dim cPPayVatAmt As Double = 0
        Dim cPPayTotal As Double = 0
        Dim cPPayFirstDate As String = ""
        Dim cPPayVat As Double = 0
        Dim cPPayDiff As Double = 0
        Dim cPPayMRR As Double = 0
        Dim cPAmtWord As String = ""
        Dim cAddrID As Integer
        Dim cAddrSubID As Integer
        Dim cAddrType As Integer
        Dim cUpdateDate As String = ""
        Dim cUpdateTime As String = ""
        Dim cSignDate As String = ""
        Dim cSureAddr1 As String = ""
        Dim cSureAddr2 As String = ""
        Dim cnowdate As String = SaveDateDB(GetDateNowTH) 'Now().ToString("yyyyMMdd", engDateFormat)
        Dim dVat As Double = 0
        Dim dMRR As Double = 0
        Dim cmsg As String = ""
        Dim Province As String = ""
        Dim cPEffRate As Double = 0
        Dim cCarSubModelID As String = ""
        cSql = "select * from mControl where sysdesc1='RATE' and sysdesc2='VAT' and sysdate<'" & cnowdate & "' order by sysdate desc "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            dVat = dt1.Rows(0).Item("sysvalue")
        End If
        dt1.Dispose()
        cSql = "select * from mControl where sysdesc1='RATE' and sysdesc2='MRR' and sysdate<'" & cnowdate & "' order by sysdate desc "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            dMRR = FormatNumber(CDbl(dt1.Rows(0).Item("sysvalue")), 3)
        End If
        dt1.Dispose()
        cPPayVat = dVat
        'cPPayMRR = dMRR
        cPPayMRR = GetMRRRate(cnowdate)
        cSql = "Select AppID, ConDate from pContract where Conid ='" & cConID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cAppID = dt1.Rows(0).Item("AppID")
            cConDate = dt1.Rows(0).Item("ConDate")
        End If
        dt1.Dispose()
        cSql = "Select  ConDate,ExpVatRate,ExpMRR from pAppExpense where Conid ='" & cConID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cConDate = dt1.Rows(0).Item("ConDate")
            cPPayVat = dt1.Rows(0).Item("ExpVatRate")
            'cPPayMRR = dt1.Rows(0).Item("ExpMRR")
            cPPayMRR = GetMRRRate(cConDate)
        End If
        dt1.Dispose()
        'Applicatin
        cSql = "select * from pApplication where AppID='" & cAppID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            'CarBrandID 
            Dim cCarBrandID As String = ""
            cSql = "Select BrandName as 'name' from mCarBrand where BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCarBrandID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'CarModelID 
            Dim cCarModelID As String = ""
            cSql = "Select ModelName as 'name' from mCarModel where  BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "' and  ModelID ='" & dt1.Rows(0).Item("CarModelID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCarModelID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'CarSubModelID 

            cSql = "Select SModelName as 'name' from mCarSubModel where  BrandID ='" & dt1.Rows(0).Item("CarBrandID") & "' and  ModelID ='" & dt1.Rows(0).Item("CarModelID") & "' and  SModelID ='" & dt1.Rows(0).Item("CarSubModelID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCarSubModelID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()

            cCarBrand = cCarBrandID
            cCarModel = cCarModelID
            cLicenceNo = dt1.Rows(0).Item("LicenceNo")
            cYearModel = dt1.Rows(0).Item("YearModel")
            cCarColor = dt1.Rows(0).Item("CarColor")
            cCarCC = dt1.Rows(0).Item("CarCC")
            cCarWeight = dt1.Rows(0).Item("CarWeight")
            cSerialNo = dt1.Rows(0).Item("SerialNo")
            cChassisNo = dt1.Rows(0).Item("ChassisNo")
            cCarUsed = dt1.Rows(0).Item("CarUsed")
            cCarMile = dt1.Rows(0).Item("CarMile")
            cPPurchase = dt1.Rows(0).Item("PPurchase")
            cPBookAmt = dt1.Rows(0).Item("PBookAmt")
            cPDownAmt = dt1.Rows(0).Item("PDownAmt")
            cPRate = dt1.Rows(0).Item("PRate")
            cPPayPeriod = dt1.Rows(0).Item("PPayPeriod")
            cPPayPeriodDay = dt1.Rows(0).Item("PPayPeriodDay")
            cPPayAmt = dt1.Rows(0).Item("PPayAmt")
            cPPayVatAmt = dt1.Rows(0).Item("PPayVatAmt")
            cPPayTotal = dt1.Rows(0).Item("PPayTotal")
            cPPayFirstDate = dt1.Rows(0).Item("PPayFirstDate")
            cPPayDiff = dt1.Rows(0).Item("PPayDiff")
            'cPAmtWord = GetAmtThaiWord(cPPayPeriod)
            cPAmtWord = GetAmtThaiWord(cPPayTotal * cPPayPeriod)
            Province = dt1.Rows(0).Item("Province")
            cPEffRate = dt1.Rows(0).Item("PEffRate")
        End If
        dt1.Dispose()

        ' ผู้เช่าซื้อ
        cSql = "Select * from vCust3 where AppID ='" & cAppID & "' "
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            cCustName = dt1.Rows(0).Item("CustName") & " " & dt1.Rows(0).Item("CustLastName")
            If IsDBNull(dt1.Rows(0).Item("CustBirth")) Then
                cCustAge = ""
            Else
                cCustAge = ShowDate(dt1.Rows(0).Item("CustBirth"))
            End If
            Dim ShowDateB As String = ShowDateEng(cCustAge)
            Dim cDateB As Date = Mid(ShowDateB, 7, 4) & "-" & Mid(ShowDateB, 4, 2) & "-" & Mid(ShowDateB, 1, 2)
            ' cCustAge = DateDiff(DateInterval.Year, cDateB, CDate(cConDate))
            '---------------เพิ่มเช็คอายุ-----------
            Dim custMonth As Integer = Mid(cCustAge, 4, 2)
            Dim PrintMonth As Integer = Mid(cConDate, 5, 2)
            Dim custday As Integer = Mid(cCustAge, 1, 2)
            Dim Printday As Integer = Mid(cConDate, 7, 2)
            Dim cAge As Integer = 0
            Dim tmpDate As String = ShowDateEng(ShowDate(cConDate))
            Dim ContAgeDate As Date = Mid(tmpDate, 7, 4) & "-" & Mid(tmpDate, 4, 2) & "-" & Mid(tmpDate, 1, 2)
            cAge = DateDiff(DateInterval.Year, cDateB, ContAgeDate)
            If PrintMonth < custMonth Then cAge -= 1
            If custMonth = PrintMonth And Printday < custday Then cAge -= 1
            cCustAge = cAge
            '------------------------
            cCustNation = dt1.Rows(0).Item("CustNation")
            If Not IsDBNull(dt1.Rows(0).Item("AddrName")) Then
                cCustAddr1 &= dt1.Rows(0).Item("AddrName") & " "
            End If
            If Not IsDBNull(dt1.Rows(0).Item("AddrMoo")) Then
                If Not dt1.Rows(0).Item("AddrMoo").ToString.Equals("") Then
                    cCustAddr1 &= "หมู่ " & dt1.Rows(0).Item("AddrMoo") & " "
                End If
            End If
            If Not IsDBNull(dt1.Rows(0).Item("AddrSoi")) Then
                If Not dt1.Rows(0).Item("AddrSoi").ToString.Equals("") Then
                    cCustAddr1 &= "ซอย " & dt1.Rows(0).Item("AddrSoi") & " "
                End If
            End If

            If Not IsDBNull(dt1.Rows(0).Item("AddrRoad")) Then
                If Not dt1.Rows(0).Item("AddrRoad").ToString.Equals("") Then
                    cCustAddr1 &= "ถนน " & dt1.Rows(0).Item("AddrRoad") & " "
                End If
            End If
            cCustAddr2 = fFindAddr(dt1.Rows(0).Item("AddrTambon"), dt1.Rows(0).Item("AddrAumper"), dt1.Rows(0).Item("AddrProvince"), dt1.Rows(0).Item("AddrPostCode"))

            cAddrID = dt1.Rows(0).Item("AddrID")
            cAddrSubID = dt1.Rows(0).Item("AddrSubID")
            cAddrType = dt1.Rows(0).Item("AddrType")
            cUpdateDate = dt1.Rows(0).Item("AddrEffDate")
            cUpdateTime = dt1.Rows(0).Item("AddrEffTime")

        End If
        dt1.Dispose()

        cSql = "delete tmp_RptContract where UserID ='" & cUserID & "' and AppID ='" & cAppID & "'"
        modCommon.GetExecuteNonQuery(cSql)

        cSql = "select ProvAbb from mProvince where ProvID = '" & Province & "'"

        dt1 = modCommon.GetExecuteDataTable1(cSql)
        Dim cProvAbb As String = ""
        cProvAbb = dt1.Rows(0).Item("ProvAbb").ToString
        cSql = "Insert into tmp_RptContract values ( " _
            & "'" & cAppID & "', " _
            & "'" & cAddrID & "', " _
            & "'" & cAddrSubID & "', " _
            & "'" & cAddrType & "', " _
            & "'" & cUpdateDate & "', " _
            & "'" & cUpdateTime & "', " _
            & "'" & cConID & "', " _
            & "'" & cConDate & "', " _
            & "'" & cCustName & "', " _
            & "'" & cSureName & "', " _
            & "'" & cSureDate & "', " _
            & "'" & cCustAge & "', " _
            & "'" & cCustNation & "', " _
            & "'" & cCustAddr1 & "', " _
            & "'" & cCustAddr2 & "', " _
            & "'" & cCarBrand & "', " _
            & "'" & cCarModel & "', " _
            & "'" & cLicenceNo & "', " _
            & "'" & cYearModel & "', " _
            & "'" & cCarColor & "', " _
            & "'" & cCarCC & "', " _
            & "'" & cCarWeight & "', " _
            & "'" & cSerialNo & "', " _
            & "'" & cChassisNo & "', " _
            & "'" & cCarUsed & "', " _
            & "'" & cCarMile & "', " _
            & "'" & cPPurchase & "', " _
            & "'" & cPBookAmt & "', " _
            & "'" & cPDownAmt & "', " _
            & "'" & cPRate & "', " _
            & "'" & cPPayPeriod & "', " _
            & "'" & cPPayAmt & "', " _
            & "'" & cPPayVatAmt & "', " _
            & "'" & cPPayTotal & "', " _
            & "'" & cPPayFirstDate & "', " _
            & "'" & cPPayVat & "', " _
            & "'" & cPPayDiff & "', " _
            & "'" & cPPayMRR & "', " _
            & "'" & cPAmtWord & "','" & cUserID & "','" & cPPayPeriodDay & "',''," _
            & "'" & cProvAbb & "','" & cCarSubModelID & "','" & cPEffRate & "')"
        '    & "'" & cProvAbb & "')"
        ' & "'" & cProvAbb & "','" & cCarSubModelID & "','" & cPEffRate & "')"
        cmsg = modCommon.GetExecuteNonQuery(cSql)
        Dim rpDoc As New ReportDocument
        If a = "" Then
            rpDoc.Load(Application.StartupPath & "\rpEffctiveData.rpt")
        Else
            rpDoc.Load(Application.StartupPath & "\rpEffctiveData2.rpt")
        End If
        cSql = "{tmp_RptContract.ConID}='" & cConID & "' and {tmp_RptContract.UserID} ='" & cUserID & "' "
        rpDoc.DataDefinition.RecordSelectionFormula = cSql
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub

    Sub SaveTmpGuran(ByVal cAppID As String)
        cSql = "delete tmp_address2 where AppID ='" & cAppID & "'"
        modCommon.GetExecuteNonQuery(cSql)
        Dim ContAddr As String = ""
        Dim WorkAddr As String = ""
        Dim i As Integer = 0
        Dim cName As String = ""
        Dim cLName As String = ""
        Dim cBirth As String = ""
        Dim cTel1 As String = ""
        Dim cTel2 As String = ""
        Dim cMoblie1 As String = ""
        Dim cMoblie2 As String = ""
        Dim cRelation As String = ""
        Dim ccOccuName As String = ""
        Dim cAddrEffDate As String = ""
        Dim cAddrEffTime As String = ""
        Dim cNName As String = ""
        Dim AgrName As String = ""
        Dim AgrPhone As String = ""

        cSql = "Select * from vCust0 where AppID ='" & cAppID & "' "
        dt2 = modCommon.GetExecuteDataTable2(cSql)
        cName = dt2.Rows(0).Item("CustName")
        cLName = dt2.Rows(0).Item("CustLastName")
        cBirth = dt2.Rows(0).Item("CustBirth")
        cRelation = dt2.Rows(0).Item("CustRelation")

        cAddrEffDate = dt2.Rows(0).Item("AddrEffDate")
        cAddrEffTime = dt2.Rows(0).Item("AddrEffTime")
        cNName = dt2.Rows(0).Item("CustNickName")
        cSql = "Select * from vCust0_Address where AppID ='" & cAppID & "' and Addrtype =3 and AddrEffDate ='" & cAddrEffDate & "' and AddrEffTime ='" & cAddrEffTime & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            ContAddr = dt1.Rows(i).Item("AddrName") _
                & " " & IIf(dt1.Rows(i).Item("AddrMoo") <> "", " หมู่" & dt1.Rows(i).Item("AddrMoo") & " ", "") _
                & IIf(dt1.Rows(i).Item("AddrSoi") <> "", "ซอย" & dt1.Rows(i).Item("AddrSoi") & " ", "") _
                & IIf(dt1.Rows(i).Item("AddrRoad") <> "", "ถนน" & dt1.Rows(i).Item("AddrRoad") & " ", "")
            If InStr(dt1.Rows(i).Item("AddrProvince"), "กรุงเทพ") > 0 Then
                ContAddr += " " & IIf(dt1.Rows(i).Item("AddrTambon") <> "", dt1.Rows(i).Item("AddrTambon") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrAumper") <> "", dt1.Rows(i).Item("AddrAumper") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrProvince") <> "", dt1.Rows(i).Item("AddrProvince") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrPostCode") <> "", dt1.Rows(i).Item("AddrPostCode"), "")
            Else
                ContAddr += " " & IIf(dt1.Rows(i).Item("AddrTambon") <> "", "ตำบล" & dt1.Rows(i).Item("AddrTambon") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrAumper") <> "", "อำเภอ" & dt1.Rows(i).Item("AddrAumper") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrProvince") <> "", "จังหวัด" & dt1.Rows(i).Item("AddrProvince") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrPostCode") <> "", dt1.Rows(i).Item("AddrPostCode"), "")
            End If
            cTel1 = dt1.Rows(i).Item("AddrTel")
            cMoblie1 = dt1.Rows(i).Item("AddrMobile")

        End If
        dt1.Dispose()

        'ที่อยู่ทำงาน
        cSql = "Select * from vCust0_Address where AppID ='" & cAppID & "' and Addrtype =2 and AddrEffDate ='" & cAddrEffDate & "' and AddrEffTime ='" & cAddrEffTime & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            WorkAddr = dt1.Rows(i).Item("AddrName") _
                & " " & IIf(dt1.Rows(i).Item("AddrMoo") <> "", " หมู่" & dt1.Rows(i).Item("AddrMoo") & " ", "") _
                & IIf(dt1.Rows(i).Item("AddrSoi") <> "", "ซอย" & dt1.Rows(i).Item("AddrSoi") & " ", "") _
                & IIf(dt1.Rows(i).Item("AddrRoad") <> "", "ถนน" & dt1.Rows(i).Item("AddrRoad") & " ", "")
            If InStr(dt1.Rows(i).Item("AddrProvince"), "กรุงเทพ") > 0 Then
                WorkAddr += " " & IIf(dt1.Rows(i).Item("AddrTambon") <> "", dt1.Rows(i).Item("AddrTambon") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrAumper") <> "", dt1.Rows(i).Item("AddrAumper") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrProvince") <> "", dt1.Rows(i).Item("AddrProvince") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrPostCode") <> "", dt1.Rows(i).Item("AddrPostCode"), "")
            Else
                WorkAddr += " " & IIf(dt1.Rows(i).Item("AddrTambon") <> "", "ตำบล" & dt1.Rows(i).Item("AddrTambon") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrAumper") <> "", "อำเภอ" & dt1.Rows(i).Item("AddrAumper") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrProvince") <> "", "จังหวัด" & dt1.Rows(i).Item("AddrProvince") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrPostCode") <> "", dt1.Rows(i).Item("AddrPostCode"), "")
            End If
            cTel2 = dt1.Rows(i).Item("AddrTel")
            cMoblie2 = dt1.Rows(i).Item("AddrMobile")
            ccOccuName = dt1.Rows(i).Item("OccuName")

        End If
        dt1.Dispose()
        cSql = "Select * from pAppAgree where AppID ='" & cAppID & "' and AddrID = 0 and AddrEffDate ='" & cAddrEffDate & "' and AddrEffTime ='" & cAddrEffTime & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        If dt1.Rows.Count > 0 Then
            AgrName = dt1.Rows(0).Item("AgrName") & " " & dt1.Rows(0).Item("AgrLastName")
            AgrPhone = dt1.Rows(0).Item("AgrMobile")
        End If
        dt1.Dispose()
        cSql = "Insert into tmp_address2 (AppID,AddrEffDate,AddrEffTime," _
            & "CustName, CustLastName, CustRelation," _
            & "CustBirth,AddrName1,AddrName2," _
            & "AddrTel1,AddrTel2,AddrMobile1," _
            & "AddrMobile2,OccuName,UserID,AppSeq,CustNickName,AppAgreeFullName,AppAgreePhone)"
        cSql += "Values('" & cAppID & "','" & cAddrEffDate & "','" & cAddrEffTime & "', " _
            & "'" & cName & "','" & cLName & "','" & cRelation & "', " _
            & "'" & cBirth & "','" & ContAddr & "','" & WorkAddr & "', " _
            & "'" & cTel1 & "','" & cTel2 & "','" & cMoblie1 & "', " _
            & "'" & cMoblie2 & "','" & ccOccuName & "','" & cUserID & "',0,'" & cNName & "', " _
            & "'" & AgrName & "','" & AgrPhone & "')"
        modCommon.GetExecuteNonQuery(cSql)
        dt2.Dispose()
        '--------------------------------------------------------------------------------------
        ContAddr = ""
        WorkAddr = ""
        i = 0
        cName = ""
        cLName = ""
        cBirth = ""
        cTel1 = ""
        cTel2 = ""
        cMoblie1 = ""
        cMoblie2 = ""
        cRelation = ""
        ccOccuName = ""
        cAddrEffDate = ""
        cAddrEffTime = ""
        cNName = ""

        cSql = "Select * from vCust1 where AppID ='" & cAppID & "' "
        dt2 = modCommon.GetExecuteDataTable2(cSql)
        For j = 0 To dt2.Rows.Count - 1
            cName = dt2.Rows(j).Item("CustName")
            cLName = dt2.Rows(j).Item("CustLastName")
            cBirth = dt2.Rows(j).Item("CustBirth")
            cRelation = dt2.Rows(j).Item("CustRelation")

            cAddrEffDate = dt2.Rows(j).Item("AddrEffDate")
            cAddrEffTime = dt2.Rows(j).Item("AddrEffTime")
            cNName = dt2.Rows(j).Item("CustNickName")
            ContAddr = ""
            WorkAddr = ""
            i = 0

            cTel1 = ""
            cTel2 = ""
            cMoblie1 = ""
            cMoblie2 = ""
            AgrName = ""
            AgrPhone = ""
            ccOccuName = ""
            cNName = ""
            cSql = "Select * from vCust1_Address where AppID ='" & cAppID & "' and Addrtype =3 and AddrEffDate ='" & cAddrEffDate & "' and AddrEffTime ='" & cAddrEffTime & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                ContAddr = dt1.Rows(i).Item("AddrName") _
                    & " " & IIf(dt1.Rows(i).Item("AddrMoo") <> "", " หมู่" & dt1.Rows(i).Item("AddrMoo") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrSoi") <> "", "ซอย" & dt1.Rows(i).Item("AddrSoi") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrRoad") <> "", "ถนน" & dt1.Rows(i).Item("AddrRoad") & " ", "")
                If InStr(dt1.Rows(i).Item("AddrProvince"), "กรุงเทพ") > 0 Then
                    ContAddr += " " & IIf(dt1.Rows(i).Item("AddrTambon") <> "", dt1.Rows(i).Item("AddrTambon") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrAumper") <> "", dt1.Rows(i).Item("AddrAumper") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrProvince") <> "", dt1.Rows(i).Item("AddrProvince") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrPostCode") <> "", dt1.Rows(i).Item("AddrPostCode"), "")
                Else
                    ContAddr += " " & IIf(dt1.Rows(i).Item("AddrTambon") <> "", "ตำบล" & dt1.Rows(i).Item("AddrTambon") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrAumper") <> "", "อำเภอ" & dt1.Rows(i).Item("AddrAumper") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrProvince") <> "", "จังหวัด" & dt1.Rows(i).Item("AddrProvince") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrPostCode") <> "", dt1.Rows(i).Item("AddrPostCode"), "")
                End If
                cTel1 = dt1.Rows(i).Item("AddrTel")
                cMoblie1 = dt1.Rows(i).Item("AddrMobile")

            End If
            dt1.Dispose()

            'ที่อยู่ทำงาน
            cSql = "Select * from vCust1_Address where AppID ='" & cAppID & "' and Addrtype =2 and AddrEffDate ='" & cAddrEffDate & "' and AddrEffTime ='" & cAddrEffTime & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                WorkAddr = dt1.Rows(i).Item("AddrName") _
                    & " " & IIf(dt1.Rows(i).Item("AddrMoo") <> "", " หมู่" & dt1.Rows(i).Item("AddrMoo") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrSoi") <> "", "ซอย" & dt1.Rows(i).Item("AddrSoi") & " ", "") _
                    & IIf(dt1.Rows(i).Item("AddrRoad") <> "", "ถนน" & dt1.Rows(i).Item("AddrRoad") & " ", "")
                If InStr(dt1.Rows(i).Item("AddrProvince"), "กรุงเทพ") > 0 Then
                    WorkAddr += " " & IIf(dt1.Rows(i).Item("AddrTambon") <> "", dt1.Rows(i).Item("AddrTambon") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrAumper") <> "", dt1.Rows(i).Item("AddrAumper") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrProvince") <> "", dt1.Rows(i).Item("AddrProvince") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrPostCode") <> "", dt1.Rows(i).Item("AddrPostCode"), "")
                Else
                    WorkAddr += " " & IIf(dt1.Rows(i).Item("AddrTambon") <> "", "ตำบล" & dt1.Rows(i).Item("AddrTambon") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrAumper") <> "", "อำเภอ" & dt1.Rows(i).Item("AddrAumper") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrProvince") <> "", "จังหวัด" & dt1.Rows(i).Item("AddrProvince") & " ", "") _
                        & IIf(dt1.Rows(i).Item("AddrPostCode") <> "", dt1.Rows(i).Item("AddrPostCode"), "")
                End If
                cTel2 = dt1.Rows(i).Item("AddrTel")
                cMoblie2 = dt1.Rows(i).Item("AddrMobile")
                ccOccuName = dt1.Rows(i).Item("OccuName")

            End If
            dt1.Dispose()
            cSql = "Select * from pAppAgree where AppID ='" & cAppID & "' and AddrID = 1 and AddrEffDate ='" & cAddrEffDate & "' and AddrEffTime ='" & cAddrEffTime & "'"
            dt1 = modCommon.GetExecuteDataTable1(cSql)
            If dt1.Rows.Count > 0 Then
                AgrName = dt1.Rows(0).Item("AgrName") & " " & dt1.Rows(0).Item("AgrLastName")
                AgrPhone = dt1.Rows(0).Item("AgrMobile")
            End If
            dt1.Dispose()
            cSql = "Insert into tmp_address2 (AppID,AddrEffDate,AddrEffTime," _
                & "CustName, CustLastName, CustRelation," _
                & "CustBirth,AddrName1,AddrName2," _
                & "AddrTel1,AddrTel2,AddrMobile1," _
                & "AddrMobile2,OccuName,UserID,AppSeq,CustNickName,AppAgreeFullName,AppAgreePhone )"
            cSql += "Values('" & cAppID & "','" & cAddrEffDate & "','" & cAddrEffTime & "', " _
                & "'" & cName & "','" & cLName & "','" & cRelation & "', " _
                & "'" & cBirth & "','" & ContAddr & "','" & WorkAddr & "', " _
                & "'" & cTel1 & "','" & cTel2 & "','" & cMoblie1 & "', " _
                & "'" & cMoblie2 & "','" & ccOccuName & "','" & cUserID & "'," & j + 1 & ",'" & cNName & "', " _
                & "'" & AgrName & "','" & AgrPhone & "')"
            modCommon.GetExecuteNonQuery(cSql)

        Next
        dt2.Dispose()
    End Sub

    Private Sub SaveTmpRptAppl(ByVal cAppID As String, ByVal cConID As String)
        cSql = "delete tmp_RptApp where UserID ='" & cUserID & "' and AppID ='" & cAppID & "'"
        modCommon.GetExecuteNonQuery(cSql)

        cSql = "Insert into tmp_RptApp select *,'" & cUserID & "','' from pApplication Where AppID ='" & cAppID & "'"
        modCommon.GetExecuteNonQuery(cSql)
        cSql = "Select * from tmp_RptApp where UserID ='" & cUserID & "' And AppID ='" & cAppID & "'"
        dt1 = modCommon.GetExecuteDataTable1(cSql)
        For i = 0 To dt1.Rows.Count - 1
            'AppName 
            Dim cAppName As String = ""
            cSql = "Select DealerName as 'name' from mDealer where DealerID ='" & dt1.Rows(i).Item("AppName") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cAppName = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'AppType 
            Dim cAppType As String = ""
            cSql = "Select HireName as 'name' from mHirePurchase where HireID ='" & dt1.Rows(i).Item("AppType") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cAppType = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'DealerID 
            Dim cDealerID As String = ""
            cSql = "Select DealerName as 'name' from mDealer where DealerID ='" & dt1.Rows(i).Item("DealerID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cDealerID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'CarTypeID 
            Dim cCarTypeID As String = ""
            cSql = "Select CarTypeName as 'name' from mCarType where CarTypeID ='" & dt1.Rows(i).Item("CarTypeID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCarTypeID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()

            'CarBrandID 
            Dim cCarBrandID As String = ""
            cSql = "Select BrandName as 'name' from mCarBrand where BrandID ='" & dt1.Rows(i).Item("CarBrandID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCarBrandID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'CarModelID 
            Dim cCarModelID As String = ""
            cSql = "Select ModelName as 'name' from mCarModel where  BrandID ='" & dt1.Rows(i).Item("CarBrandID") & "' and  ModelID ='" & dt1.Rows(i).Item("CarModelID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCarModelID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'CarSubModelID 
            Dim cCarSubModelID As String = ""
            cSql = "Select SModelName as 'name' from mCarSubModel where  BrandID ='" & dt1.Rows(i).Item("CarBrandID") & "' and  ModelID ='" & dt1.Rows(i).Item("CarModelID") & "' and SModelID ='" & dt1.Rows(i).Item("CarSubModelID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cCarSubModelID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'Province 
            Dim cProvince As String = ""
            cSql = "Select ProvName as 'name' from mProvince where ProvID ='" & dt1.Rows(i).Item("Province") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cProvince = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'PDownPlace  
            Dim cPDownPlace As String = ""
            cSql = "Select PayPlaceName as 'name' from mPayPlace where PayPlaceID ='" & dt1.Rows(i).Item("PDownPlace") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cPDownPlace = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'UserIDOWLoan 
            Dim cUserIDOWLoan As String = ""
            cSql = "Select UserName as 'name' from mUser where UserID ='" & dt1.Rows(i).Item("UserIDOWLoan") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cUserIDOWLoan = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'OldAppID 
            Dim cOldAppID As String = ""
            cSql = "Select ConID as 'name' from pContract where AppID ='" & dt1.Rows(i).Item("OldAppID") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cOldAppID = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'FuelType 
            Dim cFuelType As String = ""
            cSql = "Select FuelTypeName as 'name' from mFuelType where FuelTypeID ='" & dt1.Rows(i).Item("FuelType") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cFuelType = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'Fuel 
            Dim cFuel As String = ""
            cSql = "Select FuelName as 'name' from mFuel where FuelID ='" & dt1.Rows(i).Item("Fuel") & "' and FuelTypeID ='" & dt1.Rows(i).Item("FuelType") & "' "
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cFuel = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'RegistBook 
            Dim cRegistBook As String = ""
            cSql = "Select BookPlaceName as 'name' from mBookPlace where BookPlaceID ='" & dt1.Rows(i).Item("RegistBook") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cRegistBook = dt2.Rows(0).Item("name")
            End If
            dt2.Dispose()
            'PPayFirstPlace 
            Dim cPPayFirstPlace As String = ""
            cSql = "Select PayPlaceName as 'name' from mPayPlace where PayPlaceID ='" & dt1.Rows(i).Item("PPayFirstPlace") & "'"
            dt2 = modCommon.GetExecuteDataTable1(cSql)
            If dt2.Rows.Count > 0 Then
                cPPayFirstPlace = dt2.Rows(0).Item("name")
            End If
            Dim insureco As String = ""
            dt2.Dispose()
            cSql = "Update tmp_RptApp set AppName = '" & cAppName & "',AppType= '" & cAppType & "', " _
                & "DealerID= '" & cDealerID & "',CarTypeID= '" & cCarTypeID & "', " _
                & "CarBrandID= '" & cCarBrandID & "',CarModelID= '" & cCarModelID & "', " _
                & "CarSubModelID= '" & cCarSubModelID & "',Province= '" & cProvince & "', " _
                & "PDownPlace= '" & cPDownPlace & "',UserIDOWLoan= '" & cUserIDOWLoan & "', " _
                & "OldAppID= '" & cOldAppID & "',FuelType= '" & cFuelType & "', " _
                & "Fuel= '" & cFuel & "',RegistBook= '" & cRegistBook & "',PPayFirstPlace ='" & cPPayFirstPlace & "',ConID = '" & cConID & "'" _
                & "Where UserID ='" & cUserID & "' and AppID='" & cAppID & "' "
            modCommon.GetExecuteNonQuery(cSql)
        Next

    End Sub
    Public Sub PrintReportCondo15(ByVal cRptName As String, ByVal cCond As String, ByVal cVal1 As String, ByVal cVal2 As String, ByVal cVal3 As String,
                                  ByVal cVal4 As String, ByVal cVal5 As String, ByVal cVal6 As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetParameterValue("Room", cVal1)
        rpDoc.SetParameterValue("Floor", cVal2)
        rpDoc.SetParameterValue("Area", cVal3)
        rpDoc.SetParameterValue("BuildNo", cVal4)
        rpDoc.SetParameterValue("DeedNo", cVal5)
        rpDoc.SetParameterValue("RegistNo", cVal6)
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    Public Sub PrintReportJuLand1(ByVal cRptName As String, ByVal cCond As String, ByVal cSurvey As String, ByVal cBook As String,
                                  ByVal cRai As String, ByVal cNgan As String, ByVal cWa As String, ByVal cRawang As String,
                                  ByVal cLandNo As String, ByVal cDeedNo As String, ByVal cPageNo As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If
        rpDoc.SetParameterValue("SurveyPage", cSurvey)
        rpDoc.SetParameterValue("Book", cBook)
        rpDoc.SetParameterValue("Rai", cRai)
        rpDoc.SetParameterValue("Ngan", cNgan)
        rpDoc.SetParameterValue("wa", cWa)

        rpDoc.SetParameterValue("Rawang", cRawang)
        rpDoc.SetParameterValue("LandNo", cLandNo)
        rpDoc.SetParameterValue("DeedNo", cDeedNo)
        rpDoc.SetParameterValue("PageNo", cPageNo)
        rpDoc.SetDatabaseLogon(cDBUser, cDBPass, cRPName, cDBName)
        crv1.ReportSource = rpDoc
    End Sub
    Public Sub PrintReportAddendum(ByVal cRptName As String, ByVal cCond As String, ByVal coType As String)
        Dim rpDoc As New ReportDocument
        rpDoc.Load(Application.StartupPath & "\Reports\" & cRptName)
        If cCond <> "" Then
            rpDoc.RecordSelectionFormula = cCond
        End If

        rpDoc.SetParameterValue("CollType", coType)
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