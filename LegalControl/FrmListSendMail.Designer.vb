<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmListSendMail
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmListSendMail))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.LblMenu = New System.Windows.Forms.Label()
        Me.txtget = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.PanelCourtfee = New System.Windows.Forms.Panel()
        Me.txtCourtfee = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtCCMail = New System.Windows.Forms.TextBox()
        Me.txtPass = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cboReceive = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtSendMail = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtMass = New System.Windows.Forms.TextBox()
        Me.txtSub = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtSendNo = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnsendmail = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.PanelCourtfee.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel6)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(756, 34)
        Me.Panel1.TabIndex = 0
        '
        'Panel6
        '
        Me.Panel6.BackgroundImage = CType(resources.GetObject("Panel6.BackgroundImage"), System.Drawing.Image)
        Me.Panel6.Controls.Add(Me.LblMenu)
        Me.Panel6.Controls.Add(Me.txtget)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(756, 34)
        Me.Panel6.TabIndex = 6
        '
        'LblMenu
        '
        Me.LblMenu.BackColor = System.Drawing.Color.Transparent
        Me.LblMenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.LblMenu.Font = New System.Drawing.Font("Anantason Condensed", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblMenu.ForeColor = System.Drawing.Color.White
        Me.LblMenu.Location = New System.Drawing.Point(0, 0)
        Me.LblMenu.Name = "LblMenu"
        Me.LblMenu.Size = New System.Drawing.Size(284, 34)
        Me.LblMenu.TabIndex = 0
        Me.LblMenu.Text = "ส่งเมลแจ้งอนุมัติฟ้อง"
        Me.LblMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtget
        '
        Me.txtget.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtget.Location = New System.Drawing.Point(214, 3)
        Me.txtget.MaxLength = 15
        Me.txtget.Multiline = True
        Me.txtget.Name = "txtget"
        Me.txtget.Size = New System.Drawing.Size(37, 23)
        Me.txtget.TabIndex = 2
        Me.txtget.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtget.Visible = False
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.PanelCourtfee)
        Me.Panel2.Controls.Add(Me.Label8)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.txtCCMail)
        Me.Panel2.Controls.Add(Me.txtPass)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.cboReceive)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.txtSendMail)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.txtMass)
        Me.Panel2.Controls.Add(Me.txtSub)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.txtSendNo)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(0, 34)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(756, 520)
        Me.Panel2.TabIndex = 1
        '
        'PanelCourtfee
        '
        Me.PanelCourtfee.Controls.Add(Me.txtCourtfee)
        Me.PanelCourtfee.Controls.Add(Me.Label9)
        Me.PanelCourtfee.Location = New System.Drawing.Point(189, 2)
        Me.PanelCourtfee.Name = "PanelCourtfee"
        Me.PanelCourtfee.Size = New System.Drawing.Size(294, 29)
        Me.PanelCourtfee.TabIndex = 340
        '
        'txtCourtfee
        '
        Me.txtCourtfee.BackColor = System.Drawing.Color.White
        Me.txtCourtfee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCourtfee.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCourtfee.Location = New System.Drawing.Point(110, 2)
        Me.txtCourtfee.Margin = New System.Windows.Forms.Padding(2)
        Me.txtCourtfee.MaxLength = 15
        Me.txtCourtfee.Name = "txtCourtfee"
        Me.txtCourtfee.Size = New System.Drawing.Size(172, 24)
        Me.txtCourtfee.TabIndex = 336
        Me.txtCourtfee.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(2, 5)
        Me.Label9.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(104, 18)
        Me.Label9.TabIndex = 335
        Me.Label9.Text = "ค่าธรรมเนียมศาล"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.DimGray
        Me.Label8.Location = New System.Drawing.Point(145, 136)
        Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(259, 18)
        Me.Label8.TabIndex = 339
        Me.Label8.Text = "CC Mail (คั่นด้วย comma ( , ) แต่ละอีเมล)"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(32, 110)
        Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(91, 18)
        Me.Label6.TabIndex = 338
        Me.Label6.Text = "สำเนาถึง (CC)"
        '
        'txtCCMail
        '
        Me.txtCCMail.BackColor = System.Drawing.Color.White
        Me.txtCCMail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCCMail.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCCMail.Location = New System.Drawing.Point(148, 110)
        Me.txtCCMail.Margin = New System.Windows.Forms.Padding(2)
        Me.txtCCMail.MaxLength = 500
        Me.txtCCMail.Name = "txtCCMail"
        Me.txtCCMail.Size = New System.Drawing.Size(554, 24)
        Me.txtCCMail.TabIndex = 337
        '
        'txtPass
        '
        Me.txtPass.BackColor = System.Drawing.Color.White
        Me.txtPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPass.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPass.Location = New System.Drawing.Point(148, 58)
        Me.txtPass.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPass.MaxLength = 12
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPass.Size = New System.Drawing.Size(323, 24)
        Me.txtPass.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(32, 58)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(105, 18)
        Me.Label3.TabIndex = 336
        Me.Label3.Text = "รหัสผ่านอีเมลผู้ส่ง"
        '
        'cboReceive
        '
        Me.cboReceive.Cursor = System.Windows.Forms.Cursors.Default
        Me.cboReceive.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboReceive.FormattingEnabled = True
        Me.cboReceive.Location = New System.Drawing.Point(148, 83)
        Me.cboReceive.Name = "cboReceive"
        Me.cboReceive.Size = New System.Drawing.Size(323, 26)
        Me.cboReceive.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(32, 33)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 18)
        Me.Label4.TabIndex = 331
        Me.Label4.Text = "ผู้ส่งจดหมาย"
        '
        'txtSendMail
        '
        Me.txtSendMail.BackColor = System.Drawing.Color.White
        Me.txtSendMail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSendMail.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSendMail.Location = New System.Drawing.Point(148, 33)
        Me.txtSendMail.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSendMail.MaxLength = 50
        Me.txtSendMail.Name = "txtSendMail"
        Me.txtSendMail.Size = New System.Drawing.Size(323, 24)
        Me.txtSendMail.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(32, 83)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(107, 18)
        Me.Label5.TabIndex = 334
        Me.Label5.Text = "อีเมลผู้รับจดหมาย"
        '
        'txtMass
        '
        Me.txtMass.BackColor = System.Drawing.Color.White
        Me.txtMass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMass.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMass.Location = New System.Drawing.Point(148, 197)
        Me.txtMass.Margin = New System.Windows.Forms.Padding(2)
        Me.txtMass.MaxLength = 500
        Me.txtMass.Multiline = True
        Me.txtMass.Name = "txtMass"
        Me.txtMass.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtMass.Size = New System.Drawing.Size(554, 274)
        Me.txtMass.TabIndex = 5
        '
        'txtSub
        '
        Me.txtSub.BackColor = System.Drawing.Color.White
        Me.txtSub.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSub.Location = New System.Drawing.Point(148, 164)
        Me.txtSub.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSub.MaxLength = 500
        Me.txtSub.Name = "txtSub"
        Me.txtSub.Size = New System.Drawing.Size(554, 24)
        Me.txtSub.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(32, 194)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 18)
        Me.Label2.TabIndex = 332
        Me.Label2.Text = "Massage"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(32, 162)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(57, 18)
        Me.Label1.TabIndex = 333
        Me.Label1.Text = "Subject"
        '
        'txtSendNo
        '
        Me.txtSendNo.BackColor = System.Drawing.Color.White
        Me.txtSendNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSendNo.Location = New System.Drawing.Point(148, 8)
        Me.txtSendNo.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSendNo.MaxLength = 1
        Me.txtSendNo.Name = "txtSendNo"
        Me.txtSendNo.Size = New System.Drawing.Size(36, 24)
        Me.txtSendNo.TabIndex = 0
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(30, 9)
        Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label7.Size = New System.Drawing.Size(112, 18)
        Me.Label7.TabIndex = 324
        Me.Label7.Text = "จำนวนที่ต้องการส่ง"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnsendmail)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel3.Location = New System.Drawing.Point(0, 514)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(756, 40)
        Me.Panel3.TabIndex = 2
        '
        'btnsendmail
        '
        Me.btnsendmail.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnsendmail.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnsendmail.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnsendmail.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnsendmail.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnsendmail.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnsendmail.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsendmail.Image = Global.LegalControl.My.Resources.Resources.send__2_
        Me.btnsendmail.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnsendmail.Location = New System.Drawing.Point(677, 0)
        Me.btnsendmail.Name = "btnsendmail"
        Me.btnsendmail.Size = New System.Drawing.Size(79, 40)
        Me.btnsendmail.TabIndex = 6
        Me.btnsendmail.Text = "ส่งเมล"
        Me.btnsendmail.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnsendmail.UseVisualStyleBackColor = False
        '
        'FrmListSendMail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Tan
        Me.ClientSize = New System.Drawing.Size(756, 554)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "FrmListSendMail"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Panel1.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.PanelCourtfee.ResumeLayout(False)
        Me.PanelCourtfee.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents LblMenu As Label
    Friend WithEvents txtget As TextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnsendmail As Button
    Friend WithEvents txtSendNo As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSendMail As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtMass As TextBox
    Friend WithEvents txtSub As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cboReceive As ComboBox
    Friend WithEvents txtPass As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtCCMail As TextBox
    Friend WithEvents PanelCourtfee As Panel
    Friend WithEvents txtCourtfee As TextBox
    Friend WithEvents Label9 As Label
End Class
