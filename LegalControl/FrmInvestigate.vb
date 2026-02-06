Public Class FrmInvestigate
    Public tc As TabControl
    Public ts As Integer
    Public statusP As String
    Public statusN As String
    Public statusType As String
    Public TranDetai As String
    Public statusDetai As String
    Public AppID As String
    Public dtl As New DataTable
    Private Sub FrmInvestigate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Close()
    End Sub
End Class