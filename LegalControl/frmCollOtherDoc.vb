Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO
Imports Syncfusion.DocIO.DLS
Imports Syncfusion.DocIO.WinForms

Public Class frmCollOtherDoc

    Private Sub ClsDTP(DateTimePicker As DateTimePicker)
        DateTimePicker.Value = Now
        DateTimePicker.CustomFormat = " "
        DateTimePicker.Format = DateTimePickerFormat.Custom
        DateTimePicker.ShowCheckBox = True
        DateTimePicker.Checked = False
    End Sub

    Private Sub MaskReDate_MouseDown(sender As Object, e As MouseEventArgs) Handles MaskReDate.MouseDown
        If MaskReDate.Checked = False Then ClsDTP(MaskReDate)
    End Sub

    Private Sub MaskReDate_ValueChanged(sender As Object, e As EventArgs) Handles MaskReDate.ValueChanged
        If MaskReDate.Checked = False Then
            MaskReDate.CustomFormat = " "
            MaskReDate.Format = DateTimePickerFormat.Custom
        Else
            Dim yearTH As Integer = MaskReDate.Value.Year
            Dim yTH As String = ""
            MaskReDate.Format = DateTimePickerFormat.Custom
            If yearTH < 2500 Then
                yearTH = MaskReDate.Value.Year + 543
            End If
            yTH = "dd/MM/" & yearTH & ""
            MaskReDate.CustomFormat = yTH
        End If
    End Sub

    Public Function ChkNull(str As String)
        If IsDBNull(str) Then
            Return ""
        Else : Return str
        End If
    End Function

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
    Function MonthThai(cMonth As String)
        Select Case cMonth
            Case "01" : cMonth = "มกราคม"
            Case "02" : cMonth = "กุมภาพันธ์"
            Case "03" : cMonth = "มีนาคม"
            Case "04" : cMonth = "เมษายน"
            Case "05" : cMonth = "พฤษภาคม"
            Case "06" : cMonth = "มิถุนายน"
            Case "07" : cMonth = "กรกฎาคม"
            Case "08" : cMonth = "สิงหาคม"
            Case "09" : cMonth = "กันยายน"
            Case "10" : cMonth = "ตุลาคม"
            Case "11" : cMonth = "พฤศจิกายน"
            Case "12" : cMonth = "ธันวาคม"
        End Select
        Return cMonth
    End Function



    Private Sub btnPrintWord_Click(sender As Object, e As EventArgs) Handles btnPrintWord.Click

        If CmbDocType.Text = "" Then
            MsgBox("กรุณาเลือกประเภทของหนังสือ ", MsgBoxStyle.Information)
            CmbDocType.Focus()
            Exit Sub
        End If

        Dim timeDay As String = ""
        Dim timeMonth As String = ""
        Dim timeYear As String = ""
        Dim timeEvent As String = MaskReDate.Value.ToString("dd/MM/yyyy", THDateFormat)
        timeDay = Mid(timeEvent, 1, 2)
        timeMonth = Mid(timeEvent, 4, 2)
        timeMonth = MonthThai(timeMonth)
        timeYear = Mid(timeEvent, 7, 4)
        Select Case CmbDocType.SelectedItem
            Case "1. หนังสือมอบอำนาจ"

                Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")

                'Dim tempFile As String = ""
                'Dim pFileName As String = ""
                'Dim oppathsave As String = ""
                'Dim cDesPath As String = ""
                'Dim NewFile As String = ""
                'Dim NewFileName As String = " 1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
                'Dim SaveDesPath As String = ""

                'oppathsave = "\Loan\AppEntry\" & pFileName & "\"
                'cDesPath = cPathDoc & oppathsave
                'SaveDesPath = cDesPath & NewFileName

                'If File.Exists(SaveDesPath) Then
                '    '------เปิด filse
                '    Process.Start(SaveDesPath)
                'Else
                '    '--------create     
                '    'C:\CLC_Image\CIF\3_n.jpg
                '    tempFile = cPathDoc & "\Loan\Form\1.1A สัญญากู้เงิน_มาตรฐานFIX2.docx"
                '    'get file name for save db
                '    NewFile = cDesPath
                '    If tempFile <> "" Then
                '        'เช็คกรณีเปลี่ยนรูป
                '        If tempFile <> NewFile Then
                '            SavePathFile(tempFile, oppathsave)
                '        End If
                '    End If
                'End If
                Using document As WordDocument = New WordDocument(cPathDoc & "\Loan\Form\หนังสือมอบอำนาจTmp.docx")


                    Dim fieldNames As String() = {"Header", "Day", "Month", "Year"}

                    Dim fieldValues As String() = {txtHeader.Text, timeDay, timeMonth, timeYear}

                    document.MailMerge.Execute(fieldNames, fieldValues)

                    document.Save(cPathDoc & "\Loan\Form\หนังสือมอบอำนาจTest.docx")
                    Process.Start(cPathDoc & "\Loan\Form\หนังสือมอบอำนาจTest.docx")

                End Using
            Case "2. หนังสือยินยอม"
                Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")

                Using document As WordDocument = New WordDocument(cPathDoc & "\Loan\Form\หนังสือยินยอมTmp.docx")


                    'Dim fieldNames As String() = {"Header", "Day", "Month", "Year"}

                    'Dim fieldValues As String() = {txtHeader.Text, timeDay, timeMonth, timeYear}

                    'document.MailMerge.Execute(fieldNames, fieldValues)

                    document.Save(cPathDoc & "\Loan\Form\หนังสือยินยอมTest.docx")
                    Process.Start(cPathDoc & "\Loan\Form\หนังสือยินยอมTest.docx")

                End Using
            Case "3. บันทึกถ้อยคำ"
                Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTExMUAzMTM4MmUzMjJlMzBJaWF3ZHF1ZHBMa1lvQmRCUHZlWThOSWhjNlNSVkxjVE92VGVmZ0F5akQ0PQ==")

                Using document As WordDocument = New WordDocument(cPathDoc & "\Loan\Form\บันทึกถ้อยคำTmp.docx")


                    Dim fieldNames As String() = {"Header", "Day", "Month", "Year"}

                    Dim fieldValues As String() = {txtHeader.Text, timeDay, timeMonth, timeYear}

                    document.MailMerge.Execute(fieldNames, fieldValues)

                    document.Save(cPathDoc & "\Loan\Form\บันทึกถ้อยคำTest.docx")
                    Process.Start(cPathDoc & "\Loan\Form\บันทึกถ้อยคำTest.docx")

                End Using
        End Select

    End Sub

    Private Sub frmCollOtherDoc_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ClsDTP(MaskReDate)
    End Sub
End Class