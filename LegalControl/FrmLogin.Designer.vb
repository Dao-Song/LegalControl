<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLogin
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLogin))
        Me.txtUserPass = New System.Windows.Forms.TextBox()
        Me.txtUserID = New System.Windows.Forms.TextBox()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnOK = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnChangePass = New System.Windows.Forms.LinkLabel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblPass = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtNewPass = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtConPass = New System.Windows.Forms.TextBox()
        Me.Panelreold = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtOldPass = New System.Windows.Forms.TextBox()
        Me.lbl1 = New System.Windows.Forms.Label()
        Me.lbl2 = New System.Windows.Forms.Label()
        Me.lbl3 = New System.Windows.Forms.Label()
        Me.btnlookpass = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnchangeCancel = New System.Windows.Forms.Button()
        Me.btnchangeOK = New System.Windows.Forms.Button()
        Me.Paneluser = New System.Windows.Forms.Panel()
        Me.Panelpass = New System.Windows.Forms.Panel()
        Me.btnlookpasslogin = New System.Windows.Forms.Button()
        Me.Panelchange = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.PanelLogin = New System.Windows.Forms.Panel()
        Me.tmrShowPass = New System.Windows.Forms.Timer(Me.components)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panelreold.SuspendLayout()
        Me.Paneluser.SuspendLayout()
        Me.Panelpass.SuspendLayout()
        Me.Panelchange.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.PanelLogin.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtUserPass
        '
        Me.txtUserPass.BackColor = System.Drawing.Color.White
        Me.txtUserPass.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtUserPass.Font = New System.Drawing.Font("TH SarabunPSK", 18.0!, System.Drawing.FontStyle.Bold)
        Me.txtUserPass.ForeColor = System.Drawing.Color.Gray
        Me.txtUserPass.Location = New System.Drawing.Point(45, 8)
        Me.txtUserPass.MaxLength = 12
        Me.txtUserPass.Name = "txtUserPass"
        Me.txtUserPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtUserPass.Size = New System.Drawing.Size(185, 32)
        Me.txtUserPass.TabIndex = 8
        '
        'txtUserID
        '
        Me.txtUserID.BackColor = System.Drawing.Color.White
        Me.txtUserID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtUserID.Font = New System.Drawing.Font("TH SarabunPSK", 18.0!, System.Drawing.FontStyle.Bold)
        Me.txtUserID.ForeColor = System.Drawing.Color.Gray
        Me.txtUserID.Location = New System.Drawing.Point(45, 9)
        Me.txtUserID.MaxLength = 12
        Me.txtUserID.Name = "txtUserID"
        Me.txtUserID.Size = New System.Drawing.Size(185, 32)
        Me.txtUserID.TabIndex = 7
        '
        'btnCancel
        '
        Me.btnCancel.AccessibleRole = System.Windows.Forms.AccessibleRole.None
        Me.btnCancel.BackColor = System.Drawing.Color.Transparent
        Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel.FlatAppearance.BorderSize = 0
        Me.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnCancel.ForeColor = System.Drawing.Color.Transparent
        Me.btnCancel.Image = CType(resources.GetObject("btnCancel.Image"), System.Drawing.Image)
        Me.btnCancel.Location = New System.Drawing.Point(75, 220)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(190, 45)
        Me.btnCancel.TabIndex = 10
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'btnOK
        '
        Me.btnOK.BackColor = System.Drawing.Color.Transparent
        Me.btnOK.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOK.FlatAppearance.BorderSize = 0
        Me.btnOK.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.btnOK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnOK.ForeColor = System.Drawing.Color.Transparent
        Me.btnOK.Image = CType(resources.GetObject("btnOK.Image"), System.Drawing.Image)
        Me.btnOK.Location = New System.Drawing.Point(75, 171)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(190, 45)
        Me.btnOK.TabIndex = 9
        Me.btnOK.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("TH SarabunPSK", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.Location = New System.Drawing.Point(134, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(56, 33)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "Login"
        '
        'btnChangePass
        '
        Me.btnChangePass.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnChangePass.Font = New System.Drawing.Font("Anantason Condensed", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnChangePass.Image = CType(resources.GetObject("btnChangePass.Image"), System.Drawing.Image)
        Me.btnChangePass.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnChangePass.Location = New System.Drawing.Point(120, 269)
        Me.btnChangePass.Name = "btnChangePass"
        Me.btnChangePass.Size = New System.Drawing.Size(100, 55)
        Me.btnChangePass.TabIndex = 16
        Me.btnChangePass.TabStop = True
        Me.btnChangePass.Text = "เปลี่ยนรหัสผ่าน"
        Me.btnChangePass.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(2, 3)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(591, 261)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 14
        Me.PictureBox1.TabStop = False
        '
        'lblPass
        '
        Me.lblPass.BackColor = System.Drawing.Color.Transparent
        Me.lblPass.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblPass.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblPass.Image = CType(resources.GetObject("lblPass.Image"), System.Drawing.Image)
        Me.lblPass.Location = New System.Drawing.Point(7, 9)
        Me.lblPass.Name = "lblPass"
        Me.lblPass.Size = New System.Drawing.Size(36, 30)
        Me.lblPass.TabIndex = 13
        '
        'lblUser
        '
        Me.lblUser.BackColor = System.Drawing.Color.Transparent
        Me.lblUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblUser.Image = CType(resources.GetObject("lblUser.Image"), System.Drawing.Image)
        Me.lblUser.Location = New System.Drawing.Point(7, 5)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(37, 38)
        Me.lblUser.TabIndex = 12
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.txtNewPass)
        Me.Panel2.Location = New System.Drawing.Point(41, 110)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(244, 49)
        Me.Panel2.TabIndex = 300
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label4.Image = CType(resources.GetObject("Label4.Image"), System.Drawing.Image)
        Me.Label4.Location = New System.Drawing.Point(6, 9)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(36, 30)
        Me.Label4.TabIndex = 33
        '
        'txtNewPass
        '
        Me.txtNewPass.BackColor = System.Drawing.Color.White
        Me.txtNewPass.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtNewPass.Font = New System.Drawing.Font("TH SarabunPSK", 18.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewPass.ForeColor = System.Drawing.Color.Black
        Me.txtNewPass.Location = New System.Drawing.Point(52, 9)
        Me.txtNewPass.MaxLength = 12
        Me.txtNewPass.Name = "txtNewPass"
        Me.txtNewPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtNewPass.Size = New System.Drawing.Size(185, 32)
        Me.txtNewPass.TabIndex = 28
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.txtConPass)
        Me.Panel1.Location = New System.Drawing.Point(41, 165)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(244, 49)
        Me.Panel1.TabIndex = 301
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label2.Image = CType(resources.GetObject("Label2.Image"), System.Drawing.Image)
        Me.Label2.Location = New System.Drawing.Point(7, 10)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(36, 30)
        Me.Label2.TabIndex = 35
        '
        'txtConPass
        '
        Me.txtConPass.BackColor = System.Drawing.Color.White
        Me.txtConPass.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtConPass.Font = New System.Drawing.Font("TH SarabunPSK", 18.0!, System.Drawing.FontStyle.Bold)
        Me.txtConPass.ForeColor = System.Drawing.Color.Black
        Me.txtConPass.Location = New System.Drawing.Point(49, 9)
        Me.txtConPass.MaxLength = 12
        Me.txtConPass.Name = "txtConPass"
        Me.txtConPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtConPass.Size = New System.Drawing.Size(185, 32)
        Me.txtConPass.TabIndex = 29
        '
        'Panelreold
        '
        Me.Panelreold.BackColor = System.Drawing.Color.White
        Me.Panelreold.Controls.Add(Me.Label5)
        Me.Panelreold.Controls.Add(Me.txtOldPass)
        Me.Panelreold.Location = New System.Drawing.Point(41, 55)
        Me.Panelreold.Name = "Panelreold"
        Me.Panelreold.Size = New System.Drawing.Size(244, 49)
        Me.Panelreold.TabIndex = 299
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label5.Image = CType(resources.GetObject("Label5.Image"), System.Drawing.Image)
        Me.Label5.Location = New System.Drawing.Point(6, 5)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(37, 38)
        Me.Label5.TabIndex = 32
        '
        'txtOldPass
        '
        Me.txtOldPass.BackColor = System.Drawing.Color.White
        Me.txtOldPass.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOldPass.Font = New System.Drawing.Font("TH SarabunPSK", 18.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldPass.ForeColor = System.Drawing.Color.Black
        Me.txtOldPass.Location = New System.Drawing.Point(49, 8)
        Me.txtOldPass.MaxLength = 12
        Me.txtOldPass.Name = "txtOldPass"
        Me.txtOldPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtOldPass.Size = New System.Drawing.Size(185, 32)
        Me.txtOldPass.TabIndex = 27
        '
        'lbl1
        '
        Me.lbl1.Font = New System.Drawing.Font("TH SarabunPSK", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lbl1.ForeColor = System.Drawing.Color.Beige
        Me.lbl1.Location = New System.Drawing.Point(291, 55)
        Me.lbl1.Name = "lbl1"
        Me.lbl1.Size = New System.Drawing.Size(17, 21)
        Me.lbl1.TabIndex = 298
        Me.lbl1.Text = "*"
        '
        'lbl2
        '
        Me.lbl2.Font = New System.Drawing.Font("TH SarabunPSK", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lbl2.ForeColor = System.Drawing.Color.Beige
        Me.lbl2.Location = New System.Drawing.Point(291, 111)
        Me.lbl2.Name = "lbl2"
        Me.lbl2.Size = New System.Drawing.Size(17, 21)
        Me.lbl2.TabIndex = 297
        Me.lbl2.Text = "*"
        '
        'lbl3
        '
        Me.lbl3.Font = New System.Drawing.Font("TH SarabunPSK", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lbl3.ForeColor = System.Drawing.Color.Beige
        Me.lbl3.Location = New System.Drawing.Point(291, 167)
        Me.lbl3.Name = "lbl3"
        Me.lbl3.Size = New System.Drawing.Size(17, 21)
        Me.lbl3.TabIndex = 296
        Me.lbl3.Text = "*"
        '
        'btnlookpass
        '
        Me.btnlookpass.BackColor = System.Drawing.Color.Transparent
        Me.btnlookpass.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnlookpass.FlatAppearance.BorderSize = 0
        Me.btnlookpass.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnlookpass.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnlookpass.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnlookpass.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnlookpass.ForeColor = System.Drawing.Color.White
        Me.btnlookpass.Image = CType(resources.GetObject("btnlookpass.Image"), System.Drawing.Image)
        Me.btnlookpass.Location = New System.Drawing.Point(293, -1)
        Me.btnlookpass.Name = "btnlookpass"
        Me.btnlookpass.Size = New System.Drawing.Size(31, 24)
        Me.btnlookpass.TabIndex = 295
        Me.btnlookpass.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnlookpass.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("TH SarabunPSK", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label3.Location = New System.Drawing.Point(74, 19)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(147, 33)
        Me.Label3.TabIndex = 34
        Me.Label3.Text = "Change password"
        '
        'btnchangeCancel
        '
        Me.btnchangeCancel.BackColor = System.Drawing.Color.Red
        Me.btnchangeCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnchangeCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnchangeCancel.ForeColor = System.Drawing.Color.White
        Me.btnchangeCancel.Location = New System.Drawing.Point(41, 271)
        Me.btnchangeCancel.Name = "btnchangeCancel"
        Me.btnchangeCancel.Size = New System.Drawing.Size(244, 45)
        Me.btnchangeCancel.TabIndex = 31
        Me.btnchangeCancel.Text = "CANCEL"
        Me.btnchangeCancel.UseVisualStyleBackColor = False
        '
        'btnchangeOK
        '
        Me.btnchangeOK.BackColor = System.Drawing.Color.Red
        Me.btnchangeOK.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnchangeOK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnchangeOK.ForeColor = System.Drawing.Color.White
        Me.btnchangeOK.Location = New System.Drawing.Point(41, 220)
        Me.btnchangeOK.Name = "btnchangeOK"
        Me.btnchangeOK.Size = New System.Drawing.Size(244, 45)
        Me.btnchangeOK.TabIndex = 30
        Me.btnchangeOK.Text = "OK"
        Me.btnchangeOK.UseVisualStyleBackColor = False
        '
        'Paneluser
        '
        Me.Paneluser.BackColor = System.Drawing.Color.White
        Me.Paneluser.Controls.Add(Me.lblUser)
        Me.Paneluser.Controls.Add(Me.txtUserID)
        Me.Paneluser.Location = New System.Drawing.Point(47, 54)
        Me.Paneluser.Name = "Paneluser"
        Me.Paneluser.Size = New System.Drawing.Size(244, 49)
        Me.Paneluser.TabIndex = 18
        '
        'Panelpass
        '
        Me.Panelpass.BackColor = System.Drawing.Color.White
        Me.Panelpass.Controls.Add(Me.btnlookpasslogin)
        Me.Panelpass.Controls.Add(Me.lblPass)
        Me.Panelpass.Controls.Add(Me.txtUserPass)
        Me.Panelpass.Location = New System.Drawing.Point(47, 111)
        Me.Panelpass.Name = "Panelpass"
        Me.Panelpass.Size = New System.Drawing.Size(244, 49)
        Me.Panelpass.TabIndex = 19
        '
        'btnlookpasslogin
        '
        Me.btnlookpasslogin.BackColor = System.Drawing.Color.Transparent
        Me.btnlookpasslogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnlookpasslogin.FlatAppearance.BorderSize = 0
        Me.btnlookpasslogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.btnlookpasslogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.btnlookpasslogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnlookpasslogin.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnlookpasslogin.ForeColor = System.Drawing.Color.White
        Me.btnlookpasslogin.Image = CType(resources.GetObject("btnlookpasslogin.Image"), System.Drawing.Image)
        Me.btnlookpasslogin.Location = New System.Drawing.Point(210, 11)
        Me.btnlookpasslogin.Name = "btnlookpasslogin"
        Me.btnlookpasslogin.Size = New System.Drawing.Size(33, 27)
        Me.btnlookpasslogin.TabIndex = 296
        Me.btnlookpasslogin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnlookpasslogin.UseVisualStyleBackColor = False
        '
        'Panelchange
        '
        Me.Panelchange.BackColor = System.Drawing.Color.Tan
        Me.Panelchange.Controls.Add(Me.Panel2)
        Me.Panelchange.Controls.Add(Me.Label3)
        Me.Panelchange.Controls.Add(Me.Panel1)
        Me.Panelchange.Controls.Add(Me.btnchangeOK)
        Me.Panelchange.Controls.Add(Me.Panelreold)
        Me.Panelchange.Controls.Add(Me.btnchangeCancel)
        Me.Panelchange.Controls.Add(Me.lbl1)
        Me.Panelchange.Controls.Add(Me.btnlookpass)
        Me.Panelchange.Controls.Add(Me.lbl2)
        Me.Panelchange.Controls.Add(Me.lbl3)
        Me.Panelchange.Location = New System.Drawing.Point(5, 5)
        Me.Panelchange.Name = "Panelchange"
        Me.Panelchange.Size = New System.Drawing.Size(329, 338)
        Me.Panelchange.TabIndex = 20
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.White
        Me.Panel3.Controls.Add(Me.PanelLogin)
        Me.Panel3.Controls.Add(Me.Panelchange)
        Me.Panel3.Location = New System.Drawing.Point(129, 236)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(339, 347)
        Me.Panel3.TabIndex = 21
        '
        'PanelLogin
        '
        Me.PanelLogin.BackColor = System.Drawing.Color.Tan
        Me.PanelLogin.Controls.Add(Me.Label1)
        Me.PanelLogin.Controls.Add(Me.btnOK)
        Me.PanelLogin.Controls.Add(Me.Panelpass)
        Me.PanelLogin.Controls.Add(Me.btnCancel)
        Me.PanelLogin.Controls.Add(Me.Paneluser)
        Me.PanelLogin.Controls.Add(Me.btnChangePass)
        Me.PanelLogin.Location = New System.Drawing.Point(4, 4)
        Me.PanelLogin.Name = "PanelLogin"
        Me.PanelLogin.Size = New System.Drawing.Size(329, 338)
        Me.PanelLogin.TabIndex = 22
        '
        'tmrShowPass
        '
        '
        'FrmLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Beige
        Me.ClientSize = New System.Drawing.Size(597, 588)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.PictureBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panelreold.ResumeLayout(False)
        Me.Panelreold.PerformLayout()
        Me.Paneluser.ResumeLayout(False)
        Me.Paneluser.PerformLayout()
        Me.Panelpass.ResumeLayout(False)
        Me.Panelpass.PerformLayout()
        Me.Panelchange.ResumeLayout(False)
        Me.Panelchange.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.PanelLogin.ResumeLayout(False)
        Me.PanelLogin.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblPass As System.Windows.Forms.Label
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents txtUserPass As System.Windows.Forms.TextBox
    Friend WithEvents txtUserID As System.Windows.Forms.TextBox
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnOK As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnChangePass As LinkLabel
    Friend WithEvents Label2 As Label
    Friend WithEvents txtConPass As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtNewPass As TextBox
    Friend WithEvents txtOldPass As TextBox
    Friend WithEvents btnchangeCancel As Button
    Friend WithEvents btnchangeOK As Button
    Friend WithEvents btnlookpass As Button
    Friend WithEvents lbl1 As Label
    Friend WithEvents lbl2 As Label
    Friend WithEvents lbl3 As Label
    Friend WithEvents Paneluser As Panel
    Friend WithEvents Panelpass As Panel
    Friend WithEvents Panelreold As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panelchange As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents PanelLogin As Panel
    Friend WithEvents btnlookpasslogin As Button
    Friend WithEvents tmrShowPass As Timer
End Class
