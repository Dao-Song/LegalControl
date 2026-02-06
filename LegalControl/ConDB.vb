Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Public Class ConDB
    Inherits Base 'Override dispose 
    Private Conncetion As SqlConnection
    Public Property Connection() As SqlConnection
        Get
            Return Conncetion
        End Get
        Set(ByVal value As SqlConnection)
            Conncetion = value
        End Set
    End Property

    Dim ConnString As String

    Public Sub New()
        Dim cPathName As String = Application.StartupPath()
        Dim cFileName As String = cPathName & "\AppControl.ini"
        Dim Local, DB, User, Pass As String
        If File.Exists(cFileName) Then
            Dim sr As New StreamReader(cFileName, False)
            While Not sr.EndOfStream
                cDetail = sr.ReadLine()
                If InStr(cDetail, "HOST=") = 1 Then
                    cServer = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "RPNAME=") = 1 Then
                    cRPName = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "DBNAME=") = 1 Then
                    cDBName = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "USER=") = 1 Then
                    cDBUser = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "PASS=") = 1 Then
                    'cDBPass = decryp(Trim(Mid(cDetail, InStr(cDetail, "=") + 1)))
                    cDBPass = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "PATH=") = 1 Then
                    cPath = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                ElseIf InStr(cDetail, "PATHPIC=") = 1 Then
                    cPathPic = Trim(Mid(cDetail, InStr(cDetail, "=") + 1))
                End If
                cErrFile = cPathPic & "\LogError.txt"
            End While
            sr.Close()
        End If
        Local = cServer
        DB = cDBName
        User = cDBUser
        Pass = cDBPass
        'Local = "."
        'DB = "HirePurchase"
        'User = "sa"
        'Pass = "1234"
        ConnString = String.Format("Data Source={0};Initial Catalog={1};Persist Security Info=True;User ID={2};Password={3}", Local, DB, User, Pass)
        Connection = New SqlConnection(ConnString)

    End Sub
    Public Sub New(ByRef Connection As SqlConnection)
        Me.Connection = Connection
    End Sub
    Public Function GetResult(ByVal sql As String) As DataTable
        Dim tb As New DataTable
        Using cmd As New SqlCommand()
            cmd.Connection = Connection
            cmd.CommandType = CommandType.Text
            cmd.CommandText = sql
            Using Adpt As New SqlDataAdapter(cmd)
                Adpt.Fill(tb)

            End Using

        End Using
        Return tb
    End Function
    Public Function GetResult(ByVal sql As String, ByVal param() As SqlParameter, Optional ByVal tranc As SqlTransaction = Nothing) As DataTable
        Dim tb As New DataTable
        Using cmd As New SqlCommand()
            cmd.Transaction = tranc
            cmd.Connection = Connection
            cmd.CommandType = CommandType.Text
            cmd.CommandText = sql
            If param IsNot Nothing Then
                cmd.Parameters.AddRange(param)
            End If

            Using Adpt As New SqlDataAdapter(cmd)
                Adpt.Fill(tb)

            End Using

        End Using
        Return tb
    End Function
    Public Function Excute(ByVal sql As String, ByVal param() As SqlParameter, Optional ByVal tranc As SqlTransaction = Nothing) As Boolean
        Dim cmd As New SqlCommand()
        Try
            cmd.Transaction = tranc
            cmd.Connection = Connection
            cmd.CommandType = CommandType.Text
            cmd.CommandText = sql
            cmd.Parameters.AddRange(param)
            If cmd.ExecuteNonQuery() > 0 Then
                Return True
            End If
        Catch ex As Exception
            Throw ex
            'Finally
            '    cmd.Dispose()
        End Try
        Return False
    End Function
    ' Keep track of when the object is disposed. 


    ' This method disposes the base object's resources. 
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposed Then
            If disposing Then
                If Connection IsNot Nothing Then
                    If Connection.State <> ConnectionState.Closed Then
                        Connection.Close()
                        Connection.Dispose()
                    End If
                End If
            End If
            ' Insert code to free unmanaged resources. 
        End If
        Me.disposed = True
    End Sub

End Class
