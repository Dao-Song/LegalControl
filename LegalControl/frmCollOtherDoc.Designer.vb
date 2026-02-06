<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCollOtherDoc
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
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.lblRemark = New System.Windows.Forms.Label()
        Me.txtHeader = New System.Windows.Forms.TextBox()
        Me.Label59 = New System.Windows.Forms.Label()
        Me.MaskReDate = New System.Windows.Forms.DateTimePicker()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.CmbDocType = New System.Windows.Forms.ComboBox()
        Me.btnPrintWord = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblHeader
        '
        Me.lblHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(71, Byte), Integer))
        Me.lblHeader.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeader.ForeColor = System.Drawing.Color.White
        Me.lblHeader.Location = New System.Drawing.Point(1, -1)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(647, 25)
        Me.lblHeader.TabIndex = 101
        Me.lblHeader.Text = "   Other Document"
        Me.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.LightGray
        Me.btnClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnClose.Location = New System.Drawing.Point(548, 10)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(81, 23)
        Me.btnClose.TabIndex = 8
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'lblRemark
        '
        Me.lblRemark.AutoSize = True
        Me.lblRemark.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblRemark.Location = New System.Drawing.Point(125, 124)
        Me.lblRemark.Name = "lblRemark"
        Me.lblRemark.Size = New System.Drawing.Size(41, 20)
        Me.lblRemark.TabIndex = 96
        Me.lblRemark.Text = "เรื่อง"
        '
        'txtHeader
        '
        Me.txtHeader.BackColor = System.Drawing.Color.White
        Me.txtHeader.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtHeader.Location = New System.Drawing.Point(190, 123)
        Me.txtHeader.MaxLength = 100
        Me.txtHeader.Name = "txtHeader"
        Me.txtHeader.Size = New System.Drawing.Size(344, 22)
        Me.txtHeader.TabIndex = 6
        '
        'Label59
        '
        Me.Label59.AutoSize = True
        Me.Label59.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label59.Location = New System.Drawing.Point(128, 83)
        Me.Label59.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label59.Name = "Label59"
        Me.Label59.Size = New System.Drawing.Size(38, 20)
        Me.Label59.TabIndex = 152
        Me.Label59.Text = "วันที่"
        '
        'MaskReDate
        '
        Me.MaskReDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.MaskReDate.Location = New System.Drawing.Point(190, 83)
        Me.MaskReDate.Name = "MaskReDate"
        Me.MaskReDate.Size = New System.Drawing.Size(181, 21)
        Me.MaskReDate.TabIndex = 5
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Tan
        Me.Panel1.Controls.Add(Me.btnClose)
        Me.Panel1.Location = New System.Drawing.Point(1, 17)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(647, 36)
        Me.Panel1.TabIndex = 251
        '
        'CmbDocType
        '
        Me.CmbDocType.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.CmbDocType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDocType.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmbDocType.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.CmbDocType.FormattingEnabled = True
        Me.CmbDocType.Items.AddRange(New Object() {" ", "1. หนังสือมอบอำนาจ", "2. หนังสือยินยอม", "3. บันทึกถ้อยคำ"})
        Me.CmbDocType.Location = New System.Drawing.Point(190, 170)
        Me.CmbDocType.Margin = New System.Windows.Forms.Padding(2)
        Me.CmbDocType.Name = "CmbDocType"
        Me.CmbDocType.Size = New System.Drawing.Size(181, 24)
        Me.CmbDocType.TabIndex = 253
        '
        'btnPrintWord
        '
        Me.btnPrintWord.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnPrintWord.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnPrintWord.Location = New System.Drawing.Point(450, 159)
        Me.btnPrintWord.Margin = New System.Windows.Forms.Padding(2)
        Me.btnPrintWord.Name = "btnPrintWord"
        Me.btnPrintWord.Size = New System.Drawing.Size(84, 43)
        Me.btnPrintWord.TabIndex = 280
        Me.btnPrintWord.Text = "Print"
        Me.btnPrintWord.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.Location = New System.Drawing.Point(57, 171)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(136, 20)
        Me.Label1.TabIndex = 281
        Me.Label1.Text = "ประเภทของหนังสือ"
        '
        'frmCollOtherDoc
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Beige
        Me.ClientSize = New System.Drawing.Size(637, 249)
        Me.ControlBox = False
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnPrintWord)
        Me.Controls.Add(Me.CmbDocType)
        Me.Controls.Add(Me.lblHeader)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.MaskReDate)
        Me.Controls.Add(Me.Label59)
        Me.Controls.Add(Me.lblRemark)
        Me.Controls.Add(Me.txtHeader)
        Me.Name = "frmCollOtherDoc"
        Me.Text = " "
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblHeader As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents lblRemark As System.Windows.Forms.Label
    Friend WithEvents txtHeader As System.Windows.Forms.TextBox
    Friend WithEvents Label59 As System.Windows.Forms.Label
    Friend WithEvents MaskReDate As DateTimePicker
    Friend WithEvents Panel1 As Panel
    Friend WithEvents CmbDocType As ComboBox
    Friend WithEvents btnPrintWord As Button
    Friend WithEvents Label1 As Label
End Class
