Imports System.IO

Public Class FileHelper

    ' -------------------------------------------------------------
    ' 1) ตรวจสอบว่าไฟล์ถูกใช้งานอยู่หรือไม่ (Pure Function ไม่มี UI)
    ' -------------------------------------------------------------
    Public Shared Function FileInUse(filePath As String) As Boolean
        If Not File.Exists(filePath) Then
            Return False
        End If

        Try
            Using fs As FileStream = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None)
            End Using
            Return False

        Catch ex As IOException
            Return True

        Catch
            Return True
        End Try
    End Function



    ' -------------------------------------------------------------
    ' 2) ตรวจสอบและสร้างโฟลเดอร์
    ' -------------------------------------------------------------
    Public Shared Function EnsureFolder(folderPath As String) As Boolean
        Try
            If Not Directory.Exists(folderPath) Then
                Directory.CreateDirectory(folderPath)
            End If
            Return True

        Catch ex As Exception
            MsgBox("ไม่สามารถสร้างโฟลเดอร์ได้: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function



    ' -------------------------------------------------------------
    ' 3) เตรียมไฟล์สำหรับบันทึกใหม่
    ' -------------------------------------------------------------
    Public Shared Function PrepareFileForSave(rootFolder As String, subFolder As String, fileName As String) As Boolean
        Try
            Dim folderPath As String = Path.Combine(rootFolder, subFolder)

            If Not EnsureFolder(folderPath) Then Return False

            Dim filePath As String = Path.Combine(folderPath, fileName)

            If File.Exists(filePath) Then
                If FileInUse(filePath) Then
                    MsgBox("ไฟล์กำลังถูกใช้งาน กรุณาปิดไฟล์ก่อน", MsgBoxStyle.Information)
                    Try : Process.Start(filePath) : Catch : End Try
                    Return False
                Else
                    Try
                        File.Delete(filePath)
                    Catch ex As Exception
                        MsgBox("ไม่สามารถลบไฟล์ได้: " & ex.Message, MsgBoxStyle.Critical)
                        Return False
                    End Try
                End If
            End If

            Return True

        Catch ex As Exception
            MsgBox("เกิดข้อผิดพลาดใน PrepareFileForSave: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try

    End Function



    ' -------------------------------------------------------------
    ' 4) ลบไฟล์ทั้งหมดในโฟลเดอร์ (ปลอดภัย มี Try/Catch)
    ' -------------------------------------------------------------
    Public Shared Function ClearFolder(folderPath As String) As Boolean
        Try
            If Not Directory.Exists(folderPath) Then Return True

            For Each filePath In Directory.GetFiles(folderPath)
                Try
                    If Not FileInUse(filePath) Then
                        File.Delete(filePath)   ' ← ใช้ File.Delete แทน
                    End If
                Catch
                    ' ข้ามเฉพาะไฟล์ที่ลบไม่ได้
                End Try
            Next

            Return True

        Catch ex As Exception
            MsgBox("ไม่สามารถลบไฟล์ในโฟลเดอร์ได้: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function




    ' -------------------------------------------------------------
    ' 5) คัดลอกไฟล์แบบปลอดภัย (SafeCopy)
    ' -------------------------------------------------------------
    Public Shared Function SafeCopy(source As String, dest As String, overwrite As Boolean) As Boolean
        Try
            If FileInUse(source) Then
                MsgBox("ไม่สามารถคัดลอกได้: ไฟล์ต้นทางถูกใช้งาน", MsgBoxStyle.Exclamation)
                Return False
            End If

            Dim destFolder = Path.GetDirectoryName(dest)
            EnsureFolder(destFolder)

            File.Copy(source, dest, overwrite)
            Return True

        Catch ex As Exception
            MsgBox("ข้อผิดพลาด SafeCopy: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function



    ' -------------------------------------------------------------
    ' 6) ย้ายไฟล์แบบปลอดภัย (SafeMove)
    ' -------------------------------------------------------------
    Public Shared Function SafeMove(source As String, dest As String, overwrite As Boolean) As Boolean
        Try
            If FileInUse(source) Then
                MsgBox("ไม่สามารถย้ายได้: ไฟล์ต้นทางถูกใช้งาน", MsgBoxStyle.Exclamation)
                Return False
            End If

            Dim destFolder = Path.GetDirectoryName(dest)
            EnsureFolder(destFolder)

            If File.Exists(dest) AndAlso overwrite Then
                If Not FileInUse(dest) Then File.Delete(dest)
            End If

            File.Move(source, dest)
            Return True

        Catch ex As Exception
            MsgBox("ข้อผิดพลาด SafeMove: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function



    ' -------------------------------------------------------------
    ' 7) อ่านไฟล์เป็นข้อความแบบปลอดภัย
    ' -------------------------------------------------------------
    Public Shared Function SafeReadAllText(filePath As String) As String
        Try
            If FileInUse(filePath) Then
                MsgBox("ไม่สามารถอ่านไฟล์ได้: ไฟล์ถูกใช้งาน", MsgBoxStyle.Information)
                Return ""
            End If

            Return File.ReadAllText(filePath)

        Catch ex As Exception
            MsgBox("ข้อผิดพลาดการอ่านไฟล์: " & ex.Message, MsgBoxStyle.Critical)
            Return ""
        End Try
    End Function



    ' -------------------------------------------------------------
    ' 8) เขียนไฟล์ข้อความแบบปลอดภัย
    ' -------------------------------------------------------------
    Public Shared Function SafeWriteAllText(filePath As String, content As String) As Boolean
        Try
            Dim folder = Path.GetDirectoryName(filePath)
            EnsureFolder(folder)

            If File.Exists(filePath) AndAlso FileInUse(filePath) Then
                MsgBox("ไม่สามารถเขียนไฟล์ได้: ไฟล์กำลังถูกใช้งาน", MsgBoxStyle.Information)
                Return False
            End If

            File.WriteAllText(filePath, content)
            Return True

        Catch ex As Exception
            MsgBox("ข้อผิดพลาดในการเขียนไฟล์: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function

    'ฟังก์ชันเดียว: IsFileReady()รวม CheckFileAvailable() + FileInUse()
    Public Function IsFileReady(rootFolder As String, subFolder As String, fileName As String) As Boolean
        Try
            ' สร้างโฟลเดอร์
            Dim folderPath As String = Path.Combine(rootFolder, subFolder)
            If Not Directory.Exists(folderPath) Then
                Directory.CreateDirectory(folderPath)
            End If

            ' เตรียมพาธไฟล์
            Dim filePath As String = Path.Combine(folderPath, fileName)

            ' ถ้าไฟล์มีอยู่
            If File.Exists(filePath) Then

                ' ตรวจสอบว่าไฟล์ถูกใช้งานอยู่ไหม
                Try
                    Using fs As FileStream = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None)
                        ' ถ้าโหลดได้ = ไม่ถูกล็อก
                    End Using

                    ' ลบไฟล์เก่า
                    File.Delete(filePath)
                    Return True

                Catch ex As IOException
                    ' ไฟล์ถูกใช้งาน
                    MsgBox("ไฟล์เปิดใช้งานอยู่ กรุณาปิดไฟล์ก่อน", MsgBoxStyle.Information)

                    ' เปิดไฟล์ให้ผู้ใช้ปิด
                    Try
                        Process.Start(filePath)
                    Catch
                    End Try

                    Return False
                End Try

            End If

            ' ไม่มีไฟล์เดิม → พร้อมใช้งาน
            Return True

        Catch ex As Exception
            MsgBox("เกิดข้อผิดพลาด: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function
End Class