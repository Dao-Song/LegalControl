<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmrpLoanIntTable
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.rpv1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.SuspendLayout()
        '
        'rpv1
        '
        Me.rpv1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rpv1.Location = New System.Drawing.Point(0, 0)
        Me.rpv1.Name = "rpv1"
        Me.rpv1.ServerReport.BearerToken = Nothing
        Me.rpv1.Size = New System.Drawing.Size(1017, 421)
        Me.rpv1.TabIndex = 1
        '
        'frmrpLoanIntTable
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1017, 421)
        Me.Controls.Add(Me.rpv1)
        Me.Name = "frmrpLoanIntTable"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " RDLC Report"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents rpv1 As Microsoft.Reporting.WinForms.ReportViewer
End Class
