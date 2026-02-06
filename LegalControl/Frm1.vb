Public Class Frm1

    Private Sub Frm1_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private MouseIsDown As Boolean = False
    Private MouseIsDownLoc As Point = Nothing
    Private Sub PanelHead_MouseDown(sender As Object, e As MouseEventArgs) Handles PanelHead.MouseDown

    End Sub

    Private Sub PanelHead_MouseMove(sender As Object, e As MouseEventArgs) Handles PanelHead.MouseMove
        If e.Button = MouseButtons.Left Then
            If MouseIsDown = False Then
                MouseIsDown = True
                MouseIsDownLoc = New Point(e.X, e.Y)
            End If

            Me.Location = New Point(Me.Location.X + e.X - MouseIsDownLoc.X, Me.Location.Y + e.Y - MouseIsDownLoc.Y)
        End If
    End Sub

    Private Sub PanelHead_MouseUp(sender As Object, e As MouseEventArgs) Handles PanelHead.MouseUp
        MouseIsDown = False
    End Sub

    ''A form with custom border and title bar.
    ''Some functions, such as resize the window via mouse, are not implemented yet. 


    ''The color and the width of the border.
    'Private borderColor As Color = Color.Black
    'Private borderWidth As Integer = 3
    ''The color and region of the header.
    'Private headerColor As Color = Color.PaleVioletRed
    'Private headerRect As Rectangle
    ''The region of the client.
    'Private clientRect As Rectangle
    ''The region of the title text.
    'Private titleRect As Rectangle
    ''The region of the close button.
    'Private closeBoxRect As Rectangle
    'Const HEADER_HEIGHT As Integer = 30
    ''The size of the header buttons.
    'ReadOnly BUTTON_BOX_SIZE As Size = New Size(15, 15)

    'Private Sub CustomBorderColorForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    '    'Hide the border and the title bar.
    '    Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
    'End Sub

    'Private Sub CustomBorderColorForm_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MyBase.Paint
    '    'Draw the header.
    '    Using b As Brush = New SolidBrush(borderColor)
    '        e.Graphics.FillRectangle(b, headerRect)
    '    End Using
    '    'Draw the title text
    '    Using b As Brush = New SolidBrush(Me.ForeColor)
    '        e.Graphics.DrawString(Me.Text, Me.Font, b, titleRect)
    '    End Using
    '    ControlPaint.DrawBorder(e.Graphics, clientRect, borderColor,
    '        borderWidth, ButtonBorderStyle.Solid, borderColor, borderWidth, ButtonBorderStyle.Solid, borderColor, borderWidth, ButtonBorderStyle.Solid, borderColor, borderWidth, ButtonBorderStyle.Solid)
    'End Sub

    ''Handle resize to adjust the region ot border, header and so on.
    'Private Sub CustomBorderColorForm_Resize(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Resize
    '    headerRect = New Rectangle(Me.ClientRectangle.Location, New Size(Me.ClientRectangle.Width, HEADER_HEIGHT))
    '    clientRect = New Rectangle(New Point(Me.ClientRectangle.Location.X, Me.ClientRectangle.Y + HEADER_HEIGHT),
    '        New Point(Me.ClientRectangle.Width, Me.ClientRectangle.Height - HEADER_HEIGHT))
    '    Dim yOffset = (headerRect.Height + borderWidth - BUTTON_BOX_SIZE.Height) / 2
    '    Me.Invalidate()
    'End Sub

End Class