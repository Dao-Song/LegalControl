Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO
Imports Syncfusion.DocIO.DLS
Imports Syncfusion.DocIO.WinForms

Public Class frmReportAuth

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        InitScreen()
    End Sub

    Private Sub InitScreen()
        txtTel.Text = ""
        txtName.Text = ""
        txtRegistID.Text = ""
        txtRace.Text = ""
        txtNation.Text = ""
        txtAge.Text = ""
        txtParent.Text = ""
        txtAddress.Text = ""
        txtRoad.Text = ""
        txtSoi.Text = ""
        txtMoo.Text = ""
        txtProvince.Text = ""
        txtAumpur.Text = ""
        txtTumbol.Text = ""
        txtPost.Text = ""
        txtAmount.Text = ""
        txtAmountChar.Text = ""

        ClsDTP(MaskJu)

        txtHead.Text = ""
        txtBy.Text = ""
        txtDetail.Text = ""
        txtWit1.Text = ""
        txtWit2.Text = ""

        rbLand.Checked = False
        rbCondo.Checked = False

        txtRoomNo.Text = ""
        txtFloor.Text = ""
        txtCondoName.Text = ""
        txtCondoNo.Text = ""
        txtCondoRegNo.Text = ""

        txtRawang.Text = ""
        txtLandNo.Text = ""
        txtLandWidth.Text = ""

        txtDeedNo.Text = ""
        txtProvince2.Text = ""
        txtAumpur2.Text = ""
        txtTumbol2.Text = ""

    End Sub

    Private Sub frmReportAuth_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim dtc As New DataTable

        ClsDTP(MaskJu)

        cSql = "select * from Temp_mContract  "
        dtc = modCommon.GetExecuteDataTable1(cSql)
        If dtc.Rows.Count > 0 Then
            txtName.Text = chkDBNull(dtc.Rows(0).Item("AuthName").ToString)
            txtRegistID.Text = chkDBNull(dtc.Rows(0).Item("RegistID").ToString)
            txtRace.Text = chkDBNull(dtc.Rows(0).Item("Race").ToString)
            txtNation.Text = chkDBNull(dtc.Rows(0).Item("Nation").ToString)

            txtAge.Text = chkDBNull(dtc.Rows(0).Item("Age").ToString)
            txtTel.Text = chkDBNull(dtc.Rows(0).Item("Telephone").ToString)
            txtParent.Text = chkDBNull(dtc.Rows(0).Item("ParentName").ToString)
            txtAddress.Text = chkDBNull(dtc.Rows(0).Item("Address").ToString)
            txtSoi.Text = chkDBNull(dtc.Rows(0).Item("Soi").ToString)
            txtMoo.Text = chkDBNull(dtc.Rows(0).Item("Moo").ToString)
            txtRoad.Text = chkDBNull(dtc.Rows(0).Item("Road").ToString)

            txtProvince.Text = chkDBNull(dtc.Rows(0).Item("Province").ToString)
            txtAumpur.Text = chkDBNull(dtc.Rows(0).Item("Aumpur").ToString)
            txtTumbol.Text = chkDBNull(dtc.Rows(0).Item("Tumbol").ToString)
            txtPost.Text = chkDBNull(dtc.Rows(0).Item("PostCode").ToString)

            If Not IsDBNull(dtc.Rows(0).Item("EventDate")) Then
                MaskJu.Checked = True
                MaskJu.Value = dtc.Rows(0).Item("EventDate")
            Else
                ClsDTP(MaskJu)
            End If

            txtHead.Text = chkDBNull(dtc.Rows(0).Item("Header").ToString)
            txtBy.Text = chkDBNull(dtc.Rows(0).Item("HeadBy").ToString)
            txtDetail.Text = chkDBNull(dtc.Rows(0).Item("Detail").ToString)
            txtWit1.Text = chkDBNull(dtc.Rows(0).Item("Witness1").ToString)
            txtWit2.Text = chkDBNull(dtc.Rows(0).Item("Witness2").ToString)

            txtAmount.Text = ShowNumber(chkDBNull(dtc.Rows(0).Item("Amount").ToString), 2)

            txtAmountChar.Text = chkDBNull(dtc.Rows(0).Item("AmountTHWord").ToString)
            txtRawang.Text = chkDBNull(dtc.Rows(0).Item("Rawang").ToString)
            txtLandNo.Text = chkDBNull(dtc.Rows(0).Item("LandNo").ToString)
            txtLandWidth.Text = chkDBNull(dtc.Rows(0).Item("LandWidth").ToString)
            txtRoomNo.Text = chkDBNull(dtc.Rows(0).Item("RoomNo").ToString)

            txtFloor.Text = chkDBNull(dtc.Rows(0).Item("Floor").ToString)
            txtCondoNo.Text = chkDBNull(dtc.Rows(0).Item("CondoNo").ToString)
            txtCondoName.Text = chkDBNull(dtc.Rows(0).Item("CondoName").ToString)
            txtCondoRegNo.Text = chkDBNull(dtc.Rows(0).Item("CondoRegNo").ToString)

            txtDeedNo.Text = chkDBNull(dtc.Rows(0).Item("DeedNo").ToString)
            txtProvince2.Text = chkDBNull(dtc.Rows(0).Item("Province2").ToString)
            txtAumpur2.Text = chkDBNull(dtc.Rows(0).Item("Aumpur2").ToString)
            txtTumbol2.Text = chkDBNull(dtc.Rows(0).Item("Tumbol2").ToString)


            If IsDBNull(dtc.Rows(0).Item("Flag")) Then
                rbLand.Checked = False
                rbCondo.Checked = False
            ElseIf dtc.Rows(0).Item("Flag") = "L" Then
                rbLand.Checked = True
            ElseIf dtc.Rows(0).Item("Flag") = "C" Then
                rbCondo.Checked = True
            End If

        End If


        If rbLand.Checked = True Then
            PanelLand.Visible = True
            PanelCondo.Visible = False

        ElseIf rbCondo.Checked = True Then
            PanelCondo.Visible = True
            PanelLand.Visible = False

        Else
            PanelCondo.Visible = False
            PanelLand.Visible = False
        End If



    End Sub
    Private Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
    End Sub
    Private Sub maskju_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskJu.MouseDown
        If MaskJu.Checked = False Then ClsDTP(MaskJu)
    End Sub

    Private Sub MaskJu_ValueChanged(sender As Object, e As EventArgs) Handles MaskJu.ValueChanged
        If MaskJu.Checked = False Then
            MaskJu.CustomFormat = " "
            MaskJu.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskJu.Value.Year
            Dim yTH As String = ""
            MaskJu.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskJu.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskJu.CustomFormat = yTH
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If MsgBox("Confirm to Save?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then Exit Sub

        Dim cFlag As String = ""

        If rbLand.Checked = True Then
            cFlag = "L"
        ElseIf rbCondo.Checked = True Then
            cFlag = "C"
        Else
            cFlag = ""
        End If

        Dim timejuris As String = ""


        If MaskJu.Checked = True Then
            timejuris = MaskJu.Value.ToString("yyyy/MM/dd", engDateFormat)
        End If

        Dim Comp As String = 1


        Try
            BeginTran()

            cSql = "Delete Temp_mContract where CompID='1' "
            GetExecuteNonQueryTran(cSql)

            cSql = "select * from Temp_mContract "
            cSql = "insert into Temp_mContract (AuthName,RegistID,Race,Nation,Age,Telephone,ParentName,Address,Soi,Moo,Road,Province," _
                                    & "Aumpur,Tumbol,PostCode,EventDate,Header,HeadBy,Detail,Witness1,Witness2,Amount,AmountTHWord,CompID, " _
                                    & "Rawang,LandNo,LandWidth,RoomNo,Floor,CondoNo,CondoName,CondoRegNo,DeedNo,Province2,Aumpur2, " _
                                    & "Tumbol2,Flag) values ('" & Trim(txtName.Text) & "','" & Trim(txtRegistID.Text) & "','" & Trim(txtRace.Text) & "','" _
                                    & Trim(txtNation.Text) & "','" & Trim(txtAge.Text) & "','" & Trim(txtTel.Text) & "','" & Trim(txtParent.Text) & "','" & Trim(txtAddress.Text) & "','" _
                                    & Trim(txtSoi.Text) & "','" & Trim(txtMoo.Text) & "','" & Trim(txtRoad.Text) & "','" & Trim(txtProvince.Text) & "','" _
                                    & Trim(txtAumpur.Text) & "','" & Trim(txtTumbol.Text) & "','" & Trim(txtPost.Text) & "'," & IIf(timejuris = "", "null", "'" & timejuris & "'") & ",'" _
                                    & Trim(txtHead.Text) & "','" & Trim(txtBy.Text) & "','" & Trim(txtDetail.Text) & "','" & Trim(txtWit1.Text) & "','" _
                                    & Trim(txtWit2.Text) & "','" & (ChkNumber(txtAmount.Text)) & "','" & Trim(txtAmountChar.Text) & "','" & Trim(Comp) & "','" _
                                    & Trim(txtRawang.Text) & "','" & Trim(txtLandNo.Text) & "','" & Trim(txtLandWidth.Text) & "','" & Trim(txtRoomNo.Text) & "','" _
                                    & Trim(txtFloor.Text) & "','" & Trim(txtCondoNo.Text) & "','" & Trim(txtCondoName.Text) & "','" & Trim(txtCondoRegNo.Text) & "','" _
                                    & Trim(txtDeedNo.Text) & "','" & Trim(txtProvince2.Text) & "','" & Trim(txtAumpur2.Text) & "','" & Trim(txtTumbol2.Text) & "','" & cFlag & "')"

            GetExecuteNonQueryTran(cSql)



            'cSql = "update Temp_mContract set CollNo='" & Trim(txtcollno.Text) & "',RecType='" & Trim(cRectype) & "'," _
            '              & "CompRefNo='" & Trim(txtAsRef.Text) & "',SendDate=" & IIf(timesend = "", "null", "'" & timesend & "'") & "," _
            '              & "SurveyDate=" & IIf(timesur = "", "null", "'" & timesur & "'") & ",AssessDate=" & IIf(timeAs = "", "null", "'" & timeAs & "'") & "," _
            '              & "ReceiveDate=" & IIf(timeRec = "", "null", "'" & timeRec & "'") & ",LandPrice='" & (ChkNumber(txtAsLprice.Text)) & "',BuildPrice='" & (ChkNumber(txtAsBprice.Text)) & "'," _
            '              & "LandOfficial='" & (ChkNumber(txtAsOffprice1.Text)) & "',BuildOfficial='" & (ChkNumber(txtAsOffprice2.Text)) & "',ForceSale='" & (ChkNumber(txtAsFsale.Text)) & "'," _
            '              & "Company='" & Trim(CmbDealer.SelectedValue) & "',ContPerson='" & Trim(txtAsCont.Text) & "',ContMobile='" & Trim(txtAsMob.Text) & "'," _
            '              & "ContEmail='" & Trim(txtAsEmail.Text) & "',Remarks='" & Trim(txtAsRemark.Text) & "',NextReview=" & IIf(timenextre = "", "null", "'" & timenextre & "'") & "," _
            '              & "ReasonCode='" & Trim(txtReCode.Text) & "',Reasons='" & Trim(txtReason.Text) & "',EntryDate=" & IIf(time1 = "", "null", "'" & time1 & "'") & "," _
            '              & "UpdateDate='" & Trim(cUpdate) & "',UpdateUser='" & Trim(cUid) & "',CIFNo='" & Trim(txtid.Text) & "'  " _
            '              & "where CompID ='1' "

            CommitTran()
            MsgBox("Save Completed", MsgBoxStyle.Information)
        Catch ex As Exception
            RollbackTran()
            MsgBox(ex.ToString(), MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub rbLand_CheckedChanged(sender As Object, e As EventArgs) Handles rbLand.CheckedChanged
        If rbLand.Checked = True Then
            PanelLand.Visible = True
            PanelCondo.Visible = False
            txtRoomNo.Text = ""
            txtFloor.Text = ""
            txtCondoName.Text = ""
            txtCondoNo.Text = ""
            txtCondoRegNo.Text = ""
        ElseIf rbCondo.Checked = True Then
            PanelCondo.Visible = True
            PanelLand.Visible = False
            txtRawang.Text = ""
            txtLandNo.Text = ""
            txtLandWidth.Text = ""
        Else
            PanelCondo.Visible = False
            PanelLand.Visible = False
        End If
    End Sub


    Private Sub rbCondo_CheckedChanged(sender As Object, e As EventArgs) Handles rbCondo.CheckedChanged
        If rbLand.Checked = True Then
            PanelLand.Visible = True
            PanelCondo.Visible = False
            txtRoomNo.Text = ""
            txtFloor.Text = ""
            txtCondoName.Text = ""
            txtCondoNo.Text = ""
            txtCondoRegNo.Text = ""
        ElseIf rbCondo.Checked = True Then
            PanelCondo.Visible = True
            PanelLand.Visible = False
            txtRawang.Text = ""
            txtLandNo.Text = ""
            txtLandWidth.Text = ""
        Else
            PanelCondo.Visible = False
            PanelLand.Visible = False
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnPrint21.Click
        Me.Cursor = Cursors.WaitCursor
        Dim rptCond As String = ""
        'rptCond = "{View_Juristic.AppID}='" & lblAppID.Text & "' and {View_Juristic.CollID}='" & txtCollcus.Text & "' "
        rptCond = ""
        'If rbCondo.Checked = True Then
        '    frmReport.PrintReport2("rptFreeFormCondo.rpt", rptCond)
        'ElseIf rbLand.Checked = True Then
        '    frmReport.PrintReport2("rptFreeForm.rpt", rptCond)
        'End If
        frmReport.PrintReport2("rptFreeForm.rpt", rptCond)
        Me.Cursor = Cursors.Default
        frmReport.Show()

    End Sub

    Private Sub btnPrintWord_Click(sender As Object, e As EventArgs) Handles btnPrintWord.Click

        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")

        Using document As WordDocument = New WordDocument(cPathDoc & "\หนังสือมอบอำนาจ.doc")

            document.Save("หนังสือมอบอำนาจCOpy.doc")
            Process.Start("หนังสือมอบอำนาจ.doc")

        End Using

    End Sub
End Class