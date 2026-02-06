Public Class FrmShowLetterout
    Dim drag As Boolean
    Dim mousex As Integer
    Dim mousey As Integer
    Private Sub PanelMove_MouseDown(sender As Object, e As MouseEventArgs) Handles PanelMove.MouseDown
        drag = True
        mousex = Cursor.Position.X - Me.Left
        mousey = Cursor.Position.X - Me.Top

    End Sub

    Private Sub PanelMove_MouseMove(sender As Object, e As MouseEventArgs) Handles PanelMove.MouseMove
        If drag Then
            Me.Left = Cursor.Position.X - mousex
            Me.Top = Cursor.Position.Y - mousey
        End If
    End Sub

    Private Sub PanelMove_MouseUp(sender As Object, e As MouseEventArgs) Handles PanelMove.MouseUp
        drag = False
    End Sub
End Class