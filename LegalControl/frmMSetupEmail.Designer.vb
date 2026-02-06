<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMSetupEmail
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMSetupEmail))
        Me.txtPass = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtSendMail = New System.Windows.Forms.TextBox()
        Me.txtSub = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtMass = New System.Windows.Forms.TextBox()
        Me.txtReceiveID = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.DgvMail = New System.Windows.Forms.DataGridView()
        Me.PanelHT = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.LblMenu = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.btnDel = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.chkLaw = New System.Windows.Forms.CheckBox()
        Me.btnListAsign = New System.Windows.Forms.Button()
        Me.cboAsignID = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtSendNo = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.chkAuthority = New System.Windows.Forms.CheckBox()
        Me.chkSue = New System.Windows.Forms.CheckBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        CType(Me.DgvMail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelHT.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtPass
        '
        Me.txtPass.BackColor = System.Drawing.Color.White
        Me.txtPass.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtPass.Location = New System.Drawing.Point(142, 53)
        Me.txtPass.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPass.MaxLength = 12
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPass.Size = New System.Drawing.Size(130, 22)
        Me.txtPass.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label3.Location = New System.Drawing.Point(33, 53)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(83, 18)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "รหัสผ่านอีเมล"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.Location = New System.Drawing.Point(33, 30)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(105, 18)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "อีเมลผู้ส่งจดหมาย"
        '
        'txtSendMail
        '
        Me.txtSendMail.BackColor = System.Drawing.Color.White
        Me.txtSendMail.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtSendMail.Location = New System.Drawing.Point(142, 27)
        Me.txtSendMail.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSendMail.MaxLength = 50
        Me.txtSendMail.Name = "txtSendMail"
        Me.txtSendMail.Size = New System.Drawing.Size(130, 22)
        Me.txtSendMail.TabIndex = 5
        '
        'txtSub
        '
        Me.txtSub.BackColor = System.Drawing.Color.White
        Me.txtSub.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSub.Location = New System.Drawing.Point(218, 66)
        Me.txtSub.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSub.MaxLength = 500
        Me.txtSub.Name = "txtSub"
        Me.txtSub.Size = New System.Drawing.Size(373, 24)
        Me.txtSub.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(54, 66)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(57, 18)
        Me.Label1.TabIndex = 82
        Me.Label1.Text = "Subject"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(54, 93)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 18)
        Me.Label2.TabIndex = 81
        Me.Label2.Text = "Massage"
        '
        'txtMass
        '
        Me.txtMass.BackColor = System.Drawing.Color.White
        Me.txtMass.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMass.Location = New System.Drawing.Point(218, 92)
        Me.txtMass.Margin = New System.Windows.Forms.Padding(2)
        Me.txtMass.MaxLength = 500
        Me.txtMass.Multiline = True
        Me.txtMass.Name = "txtMass"
        Me.txtMass.Size = New System.Drawing.Size(744, 249)
        Me.txtMass.TabIndex = 9
        '
        'txtReceiveID
        '
        Me.txtReceiveID.BackColor = System.Drawing.Color.White
        Me.txtReceiveID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtReceiveID.Location = New System.Drawing.Point(142, 79)
        Me.txtReceiveID.Margin = New System.Windows.Forms.Padding(2)
        Me.txtReceiveID.MaxLength = 50
        Me.txtReceiveID.Name = "txtReceiveID"
        Me.txtReceiveID.Size = New System.Drawing.Size(130, 22)
        Me.txtReceiveID.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.Location = New System.Drawing.Point(33, 80)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(107, 18)
        Me.Label5.TabIndex = 84
        Me.Label5.Text = "อีเมลผู้รับจดหมาย"
        '
        'DgvMail
        '
        Me.DgvMail.AllowUserToAddRows = False
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.DgvMail.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.DgvMail.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight
        Me.DgvMail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DgvMail.DefaultCellStyle = DataGridViewCellStyle2
        Me.DgvMail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgvMail.GridColor = System.Drawing.SystemColors.AppWorkspace
        Me.DgvMail.Location = New System.Drawing.Point(0, 0)
        Me.DgvMail.Margin = New System.Windows.Forms.Padding(2)
        Me.DgvMail.Name = "DgvMail"
        Me.DgvMail.ReadOnly = True
        Me.DgvMail.RowHeadersWidth = 20
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.DgvMail.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.DgvMail.RowTemplate.Height = 24
        Me.DgvMail.Size = New System.Drawing.Size(1023, 152)
        Me.DgvMail.TabIndex = 161
        '
        'PanelHT
        '
        Me.PanelHT.Controls.Add(Me.Panel4)
        Me.PanelHT.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHT.Location = New System.Drawing.Point(0, 0)
        Me.PanelHT.Name = "PanelHT"
        Me.PanelHT.Size = New System.Drawing.Size(1023, 34)
        Me.PanelHT.TabIndex = 162
        '
        'Panel4
        '
        Me.Panel4.BackgroundImage = CType(resources.GetObject("Panel4.BackgroundImage"), System.Drawing.Image)
        Me.Panel4.Controls.Add(Me.LblMenu)
        Me.Panel4.Controls.Add(Me.btnSearch)
        Me.Panel4.Controls.Add(Me.Panel5)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(1023, 34)
        Me.Panel4.TabIndex = 1
        '
        'LblMenu
        '
        Me.LblMenu.AutoSize = True
        Me.LblMenu.BackColor = System.Drawing.Color.Transparent
        Me.LblMenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.LblMenu.Font = New System.Drawing.Font("Anantason Condensed", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblMenu.ForeColor = System.Drawing.Color.White
        Me.LblMenu.Location = New System.Drawing.Point(0, 0)
        Me.LblMenu.Name = "LblMenu"
        Me.LblMenu.Size = New System.Drawing.Size(97, 29)
        Me.LblMenu.TabIndex = 2
        Me.LblMenu.Text = "Setup E-Mail"
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.LightGray
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnSearch.Image = CType(resources.GetObject("btnSearch.Image"), System.Drawing.Image)
        Me.btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSearch.Location = New System.Drawing.Point(382, -1)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(65, 30)
        Me.btnSearch.TabIndex = 272
        Me.btnSearch.Text = "ค้นหา"
        Me.btnSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSearch.UseVisualStyleBackColor = False
        Me.btnSearch.Visible = False
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.Tan
        Me.Panel5.Controls.Add(Me.btnNew)
        Me.Panel5.Controls.Add(Me.btnDel)
        Me.Panel5.Controls.Add(Me.btnExit)
        Me.Panel5.Controls.Add(Me.btnSave)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel5.Location = New System.Drawing.Point(725, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(298, 34)
        Me.Panel5.TabIndex = 1
        '
        'btnNew
        '
        Me.btnNew.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnNew.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnNew.Image = CType(resources.GetObject("btnNew.Image"), System.Drawing.Image)
        Me.btnNew.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnNew.Location = New System.Drawing.Point(6, 2)
        Me.btnNew.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(95, 29)
        Me.btnNew.TabIndex = 26
        Me.btnNew.Text = "เคลียร์ข้อมูล"
        Me.btnNew.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNew.UseVisualStyleBackColor = False
        '
        'btnDel
        '
        Me.btnDel.BackColor = System.Drawing.Color.LightGray
        Me.btnDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnDel.Image = CType(resources.GetObject("btnDel.Image"), System.Drawing.Image)
        Me.btnDel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnDel.Location = New System.Drawing.Point(183, 2)
        Me.btnDel.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnDel.Name = "btnDel"
        Me.btnDel.Size = New System.Drawing.Size(54, 30)
        Me.btnDel.TabIndex = 13
        Me.btnDel.Text = "ลบ   "
        Me.btnDel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDel.UseVisualStyleBackColor = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.LightGray
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnExit.Image = CType(resources.GetObject("btnExit.Image"), System.Drawing.Image)
        Me.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnExit.Location = New System.Drawing.Point(237, 2)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(54, 30)
        Me.btnExit.TabIndex = 14
        Me.btnExit.Text = "ปิด      "
        Me.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.LightGray
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSave.Location = New System.Drawing.Point(103, 2)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(80, 30)
        Me.btnSave.TabIndex = 12
        Me.btnSave.Text = "บันทึก"
        Me.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.txtSendNo)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.chkAuthority)
        Me.Panel1.Controls.Add(Me.chkSue)
        Me.Panel1.Controls.Add(Me.txtMass)
        Me.Panel1.Controls.Add(Me.txtSub)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 34)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1023, 368)
        Me.Panel1.TabIndex = 163
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.chkLaw)
        Me.Panel3.Controls.Add(Me.Label5)
        Me.Panel3.Controls.Add(Me.txtSendMail)
        Me.Panel3.Controls.Add(Me.btnListAsign)
        Me.Panel3.Controls.Add(Me.txtReceiveID)
        Me.Panel3.Controls.Add(Me.cboAsignID)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Controls.Add(Me.txtPass)
        Me.Panel3.Controls.Add(Me.Label4)
        Me.Panel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel3.Location = New System.Drawing.Point(987, 92)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(36, 153)
        Me.Panel3.TabIndex = 323
        Me.Panel3.Visible = False
        '
        'chkLaw
        '
        Me.chkLaw.AutoSize = True
        Me.chkLaw.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.chkLaw.Location = New System.Drawing.Point(142, 2)
        Me.chkLaw.Name = "chkLaw"
        Me.chkLaw.Size = New System.Drawing.Size(62, 20)
        Me.chkLaw.TabIndex = 2
        Me.chkLaw.Text = "ผู้ส่งเมล"
        Me.chkLaw.UseVisualStyleBackColor = True
        '
        'btnListAsign
        '
        Me.btnListAsign.BackColor = System.Drawing.Color.Transparent
        Me.btnListAsign.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnListAsign.FlatAppearance.BorderSize = 0
        Me.btnListAsign.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnListAsign.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnListAsign.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnListAsign.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnListAsign.ForeColor = System.Drawing.Color.White
        Me.btnListAsign.Image = CType(resources.GetObject("btnListAsign.Image"), System.Drawing.Image)
        Me.btnListAsign.Location = New System.Drawing.Point(277, 114)
        Me.btnListAsign.Name = "btnListAsign"
        Me.btnListAsign.Size = New System.Drawing.Size(20, 20)
        Me.btnListAsign.TabIndex = 11
        Me.btnListAsign.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnListAsign.UseVisualStyleBackColor = False
        '
        'cboAsignID
        '
        Me.cboAsignID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboAsignID.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboAsignID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboAsignID.FormattingEnabled = True
        Me.cboAsignID.Location = New System.Drawing.Point(142, 115)
        Me.cboAsignID.Name = "cboAsignID"
        Me.cboAsignID.Size = New System.Drawing.Size(113, 24)
        Me.cboAsignID.TabIndex = 10
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label6.Location = New System.Drawing.Point(2, 116)
        Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(139, 18)
        Me.Label6.TabIndex = 320
        Me.Label6.Text = "ชื่อผู้ใช้งานอนุมัติส่งฟ้อง"
        '
        'txtSendNo
        '
        Me.txtSendNo.BackColor = System.Drawing.Color.White
        Me.txtSendNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSendNo.Location = New System.Drawing.Point(222, 10)
        Me.txtSendNo.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSendNo.MaxLength = 1
        Me.txtSendNo.Name = "txtSendNo"
        Me.txtSendNo.Size = New System.Drawing.Size(36, 24)
        Me.txtSendNo.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(53, 13)
        Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label7.Size = New System.Drawing.Size(112, 18)
        Me.Label7.TabIndex = 322
        Me.Label7.Text = "จำนวนที่ต้องการส่ง"
        '
        'chkAuthority
        '
        Me.chkAuthority.AutoSize = True
        Me.chkAuthority.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAuthority.Location = New System.Drawing.Point(330, 41)
        Me.chkAuthority.Name = "chkAuthority"
        Me.chkAuthority.Size = New System.Drawing.Size(188, 22)
        Me.chkAuthority.TabIndex = 4
        Me.chkAuthority.Text = "ผู้มีอำนาจในการอนุมัติส่งฟ้อง"
        Me.chkAuthority.UseVisualStyleBackColor = True
        '
        'chkSue
        '
        Me.chkSue.AutoSize = True
        Me.chkSue.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSue.Location = New System.Drawing.Point(221, 41)
        Me.chkSue.Name = "chkSue"
        Me.chkSue.Size = New System.Drawing.Size(115, 22)
        Me.chkSue.TabIndex = 3
        Me.chkSue.Text = "ขออนุมัติส่งฟ้อง"
        Me.chkSue.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.DgvMail)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 402)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1023, 152)
        Me.Panel2.TabIndex = 164
        '
        'frmMSetupEmail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Tan
        Me.ClientSize = New System.Drawing.Size(1023, 554)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PanelHT)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frmMSetupEmail"
        Me.Text = " "
        Me.TransparencyKey = System.Drawing.Color.White
        CType(Me.DgvMail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelHT.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtPass As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtSub As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtMass As TextBox
    Friend WithEvents txtReceiveID As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents DgvMail As DataGridView
    Friend WithEvents PanelHT As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents LblMenu As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnDel As Button
    Friend WithEvents chkSue As CheckBox
    Friend WithEvents chkLaw As CheckBox
    Friend WithEvents chkAuthority As CheckBox
    Friend WithEvents btnListAsign As Button
    Friend WithEvents cboAsignID As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSendNo As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtSendMail As TextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnNew As Button
End Class
