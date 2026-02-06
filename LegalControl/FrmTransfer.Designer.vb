<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmTransfer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTransfer))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.btnStatus = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblList = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.PanelDetail = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.cboOStatus = New System.Windows.Forms.ComboBox()
        Me.cboLoan = New System.Windows.Forms.ComboBox()
        Me.cboType = New System.Windows.Forms.ComboBox()
        Me.cboNStatus = New System.Windows.Forms.ComboBox()
        Me.TextRemark = New System.Windows.Forms.TextBox()
        Me.TxtOUser = New System.Windows.Forms.TextBox()
        Me.txtconNo = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lbAmount = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.lbl2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.rdoGetStatus = New System.Windows.Forms.RadioButton()
        Me.btnBackState = New System.Windows.Forms.Button()
        Me.lblShowStatus = New System.Windows.Forms.Label()
        Me.btnresetstatus = New System.Windows.Forms.Button()
        Me.PanelHead = New System.Windows.Forms.Panel()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btncancel = New System.Windows.Forms.Button()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.PanelQuery = New System.Windows.Forms.Panel()
        Me.dgvQuery = New System.Windows.Forms.DataGridView()
        Me.Panel16 = New System.Windows.Forms.Panel()
        Me.Panel15 = New System.Windows.Forms.Panel()
        Me.Panel14 = New System.Windows.Forms.Panel()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.btnExpExcel = New System.Windows.Forms.Button()
        Me.btnQuery = New System.Windows.Forms.Button()
        Me.LBName = New System.Windows.Forms.Label()
        Me.dgvshow = New System.Windows.Forms.DataGridView()
        Me.cbostatus = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtConID = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.LblMenu = New System.Windows.Forms.Label()
        Me.txtget = New System.Windows.Forms.TextBox()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.btnList = New System.Windows.Forms.Button()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.btnDetail = New System.Windows.Forms.Button()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.Panel17 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.PanelDetail.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.PanelHead.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.PanelQuery.SuspendLayout()
        CType(Me.dgvQuery, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel13.SuspendLayout()
        CType(Me.dgvshow, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel17.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnStatus
        '
        Me.btnStatus.BackColor = System.Drawing.Color.LightGray
        Me.btnStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnStatus.Location = New System.Drawing.Point(600, 29)
        Me.btnStatus.Name = "btnStatus"
        Me.btnStatus.Size = New System.Drawing.Size(115, 30)
        Me.btnStatus.TabIndex = 5
        Me.btnStatus.Text = "สถานะ"
        Me.btnStatus.UseVisualStyleBackColor = False
        Me.btnStatus.Visible = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Tan
        Me.Panel1.Controls.Add(Me.lblList)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.lbltotal)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Panel1.Location = New System.Drawing.Point(0, 586)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1110, 41)
        Me.Panel1.TabIndex = 243
        '
        'lblList
        '
        Me.lblList.AutoSize = True
        Me.lblList.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblList.Font = New System.Drawing.Font("TH SarabunIT๙", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblList.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.lblList.Location = New System.Drawing.Point(689, 0)
        Me.lblList.Name = "lblList"
        Me.lblList.Size = New System.Drawing.Size(421, 23)
        Me.lblList.TabIndex = 267
        Me.lblList.Text = "* คลิก เลือกสัญญา เพื่อค้นหา   **ดับเบิ้ลคลิก คือ โอนย้ายสถานะรายการ"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(10, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 18)
        Me.Label1.TabIndex = 241
        Me.Label1.Text = "รวมทั้งหมด"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(199, 4)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 18)
        Me.Label2.TabIndex = 244
        Me.Label2.Text = "รายการ"
        '
        'lbltotal
        '
        Me.lbltotal.BackColor = System.Drawing.Color.White
        Me.lbltotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltotal.ForeColor = System.Drawing.Color.Red
        Me.lbltotal.Location = New System.Drawing.Point(92, 4)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(96, 27)
        Me.lbltotal.TabIndex = 245
        Me.lbltotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelDetail
        '
        Me.PanelDetail.BackColor = System.Drawing.Color.Beige
        Me.PanelDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelDetail.Controls.Add(Me.TableLayoutPanel1)
        Me.PanelDetail.Controls.Add(Me.PanelHead)
        Me.PanelDetail.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelDetail.Location = New System.Drawing.Point(136, 2)
        Me.PanelDetail.Name = "PanelDetail"
        Me.PanelDetail.Size = New System.Drawing.Size(749, 456)
        Me.PanelDetail.TabIndex = 245
        Me.PanelDetail.Visible = False
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.AutoScroll = True
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.Tan
        Me.TableLayoutPanel1.ColumnCount = 4
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.090907!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.27273!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 53.94913!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.906292!))
        Me.TableLayoutPanel1.Controls.Add(Me.cboOStatus, 2, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.cboLoan, 2, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.cboType, 2, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.cboNStatus, 2, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.TextRemark, 2, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtOUser, 2, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.txtconNo, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label7, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label14, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Label5, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Label42, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Label6, 1, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.lbAmount, 1, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.Label11, 1, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.lbl2, 3, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Label3, 3, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.rdoGetStatus, 2, 7)
        Me.TableLayoutPanel1.Controls.Add(Me.btnBackState, 2, 9)
        Me.TableLayoutPanel1.Controls.Add(Me.lblShowStatus, 2, 8)
        Me.TableLayoutPanel1.Controls.Add(Me.btnresetstatus, 1, 9)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 33)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 10
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(747, 421)
        Me.TableLayoutPanel1.TabIndex = 268
        '
        'cboOStatus
        '
        Me.cboOStatus.BackColor = System.Drawing.Color.White
        Me.cboOStatus.DisplayMember = "(none)"
        Me.cboOStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboOStatus.Enabled = False
        Me.cboOStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboOStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboOStatus.FormattingEnabled = True
        Me.cboOStatus.Location = New System.Drawing.Point(273, 83)
        Me.cboOStatus.Name = "cboOStatus"
        Me.cboOStatus.Size = New System.Drawing.Size(390, 26)
        Me.cboOStatus.TabIndex = 9
        Me.cboOStatus.ValueMember = "(none)"
        '
        'cboLoan
        '
        Me.cboLoan.BackColor = System.Drawing.Color.White
        Me.cboLoan.DisplayMember = "(none)"
        Me.cboLoan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboLoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboLoan.FormattingEnabled = True
        Me.cboLoan.Location = New System.Drawing.Point(273, 123)
        Me.cboLoan.Name = "cboLoan"
        Me.cboLoan.Size = New System.Drawing.Size(296, 26)
        Me.cboLoan.TabIndex = 10
        Me.cboLoan.ValueMember = "(none)"
        '
        'cboType
        '
        Me.cboType.BackColor = System.Drawing.Color.White
        Me.cboType.DisplayMember = "(none)"
        Me.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboType.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboType.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboType.FormattingEnabled = True
        Me.cboType.Location = New System.Drawing.Point(273, 163)
        Me.cboType.Name = "cboType"
        Me.cboType.Size = New System.Drawing.Size(390, 26)
        Me.cboType.TabIndex = 11
        Me.cboType.ValueMember = "(none)"
        '
        'cboNStatus
        '
        Me.cboNStatus.BackColor = System.Drawing.Color.White
        Me.cboNStatus.DisplayMember = "(none)"
        Me.cboNStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboNStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboNStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboNStatus.FormattingEnabled = True
        Me.cboNStatus.Location = New System.Drawing.Point(273, 203)
        Me.cboNStatus.Name = "cboNStatus"
        Me.cboNStatus.Size = New System.Drawing.Size(390, 26)
        Me.cboNStatus.TabIndex = 12
        Me.cboNStatus.ValueMember = "(none)"
        '
        'TextRemark
        '
        Me.TextRemark.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TextRemark.Location = New System.Drawing.Point(273, 243)
        Me.TextRemark.MaxLength = 200
        Me.TextRemark.Multiline = True
        Me.TextRemark.Name = "TextRemark"
        Me.TextRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TextRemark.Size = New System.Drawing.Size(390, 74)
        Me.TextRemark.TabIndex = 1
        '
        'TxtOUser
        '
        Me.TxtOUser.BackColor = System.Drawing.Color.White
        Me.TxtOUser.Enabled = False
        Me.TxtOUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtOUser.Location = New System.Drawing.Point(273, 43)
        Me.TxtOUser.Name = "TxtOUser"
        Me.TxtOUser.Size = New System.Drawing.Size(293, 24)
        Me.TxtOUser.TabIndex = 8
        '
        'txtconNo
        '
        Me.txtconNo.BackColor = System.Drawing.Color.White
        Me.txtconNo.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtconNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtconNo.Location = New System.Drawing.Point(273, 3)
        Me.txtconNo.MaxLength = 10
        Me.txtconNo.Name = "txtconNo"
        Me.txtconNo.Size = New System.Drawing.Size(104, 24)
        Me.txtconNo.TabIndex = 7
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label7.Location = New System.Drawing.Point(70, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(197, 40)
        Me.Label7.TabIndex = 177
        Me.Label7.Text = "Contract No"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label14.Location = New System.Drawing.Point(70, 40)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(197, 40)
        Me.Label14.TabIndex = 167
        Me.Label14.Text = "ผู้รับผิดชอบปัจจุบัน"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.Location = New System.Drawing.Point(70, 80)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(197, 40)
        Me.Label5.TabIndex = 169
        Me.Label5.Text = "สถานะการดำเนินการ"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label42.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label42.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label42.Location = New System.Drawing.Point(70, 120)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(197, 40)
        Me.Label42.TabIndex = 165
        Me.Label42.Text = "ผู้รับมอบงาน"
        Me.Label42.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label6.Location = New System.Drawing.Point(70, 160)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(197, 40)
        Me.Label6.TabIndex = 264
        Me.Label6.Text = "ประเภทการดำเนินการ"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbAmount
        '
        Me.lbAmount.AutoSize = True
        Me.lbAmount.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbAmount.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lbAmount.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lbAmount.Location = New System.Drawing.Point(70, 200)
        Me.lbAmount.Name = "lbAmount"
        Me.lbAmount.Size = New System.Drawing.Size(197, 40)
        Me.lbAmount.TabIndex = 163
        Me.lbAmount.Text = "สถานะที่โอนรายการ"
        Me.lbAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label11.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label11.Location = New System.Drawing.Point(70, 240)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(197, 80)
        Me.Label11.TabIndex = 260
        Me.Label11.Text = "หมายเหตุ"
        '
        'lbl2
        '
        Me.lbl2.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lbl2.ForeColor = System.Drawing.Color.Red
        Me.lbl2.Location = New System.Drawing.Point(675, 160)
        Me.lbl2.Name = "lbl2"
        Me.lbl2.Size = New System.Drawing.Size(17, 21)
        Me.lbl2.TabIndex = 298
        Me.lbl2.Text = "*"
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Red
        Me.Label3.Location = New System.Drawing.Point(675, 200)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(17, 21)
        Me.Label3.TabIndex = 299
        Me.Label3.Text = "*"
        '
        'rdoGetStatus
        '
        Me.rdoGetStatus.AutoSize = True
        Me.rdoGetStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.rdoGetStatus.Location = New System.Drawing.Point(273, 323)
        Me.rdoGetStatus.Name = "rdoGetStatus"
        Me.rdoGetStatus.Size = New System.Drawing.Size(126, 22)
        Me.rdoGetStatus.TabIndex = 14
        Me.rdoGetStatus.TabStop = True
        Me.rdoGetStatus.Text = "เก็บสถานะปัจจุบัน"
        Me.rdoGetStatus.UseVisualStyleBackColor = True
        Me.rdoGetStatus.Visible = False
        '
        'btnBackState
        '
        Me.btnBackState.BackColor = System.Drawing.Color.Transparent
        Me.btnBackState.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBackState.FlatAppearance.BorderColor = System.Drawing.Color.Green
        Me.btnBackState.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBackState.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnBackState.Image = CType(resources.GetObject("btnBackState.Image"), System.Drawing.Image)
        Me.btnBackState.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnBackState.Location = New System.Drawing.Point(273, 384)
        Me.btnBackState.Name = "btnBackState"
        Me.btnBackState.Size = New System.Drawing.Size(162, 34)
        Me.btnBackState.TabIndex = 300
        Me.btnBackState.Text = "เรียกกลับสถานะปัจจุบัน"
        Me.btnBackState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBackState.UseVisualStyleBackColor = False
        Me.btnBackState.Visible = False
        '
        'lblShowStatus
        '
        Me.lblShowStatus.AutoSize = True
        Me.lblShowStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblShowStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblShowStatus.ForeColor = System.Drawing.SystemColors.AppWorkspace
        Me.lblShowStatus.Location = New System.Drawing.Point(273, 354)
        Me.lblShowStatus.Name = "lblShowStatus"
        Me.lblShowStatus.Size = New System.Drawing.Size(396, 27)
        Me.lblShowStatus.TabIndex = 301
        Me.lblShowStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnresetstatus
        '
        Me.btnresetstatus.BackColor = System.Drawing.Color.Transparent
        Me.btnresetstatus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnresetstatus.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue
        Me.btnresetstatus.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnresetstatus.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnresetstatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnresetstatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnresetstatus.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnresetstatus.Location = New System.Drawing.Point(70, 384)
        Me.btnresetstatus.Name = "btnresetstatus"
        Me.btnresetstatus.Size = New System.Drawing.Size(79, 34)
        Me.btnresetstatus.TabIndex = 302
        Me.btnresetstatus.Text = "รีเซ็ตข้อมูล"
        Me.btnresetstatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnresetstatus.UseVisualStyleBackColor = False
        Me.btnresetstatus.Visible = False
        '
        'PanelHead
        '
        Me.PanelHead.BackColor = System.Drawing.Color.SaddleBrown
        Me.PanelHead.Controls.Add(Me.Label8)
        Me.PanelHead.Controls.Add(Me.Panel5)
        Me.PanelHead.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHead.Location = New System.Drawing.Point(0, 0)
        Me.PanelHead.Name = "PanelHead"
        Me.PanelHead.Size = New System.Drawing.Size(747, 33)
        Me.PanelHead.TabIndex = 267
        '
        'Label8
        '
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Dock = System.Windows.Forms.DockStyle.Left
        Me.Label8.Font = New System.Drawing.Font("Anantason Condensed", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(0, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(162, 33)
        Me.Label8.TabIndex = 1
        Me.Label8.Text = "โอนย้ายสถานะสัญญา"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.btncancel)
        Me.Panel5.Controls.Add(Me.btnsave)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel5.Location = New System.Drawing.Point(606, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(141, 33)
        Me.Panel5.TabIndex = 0
        '
        'btncancel
        '
        Me.btncancel.BackColor = System.Drawing.Color.LightGray
        Me.btncancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btncancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btncancel.ForeColor = System.Drawing.Color.Black
        Me.btncancel.Image = CType(resources.GetObject("btncancel.Image"), System.Drawing.Image)
        Me.btncancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btncancel.Location = New System.Drawing.Point(80, 2)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(57, 29)
        Me.btncancel.TabIndex = 17
        Me.btncancel.Text = "ปิด"
        Me.btncancel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btncancel.UseVisualStyleBackColor = False
        '
        'btnsave
        '
        Me.btnsave.BackColor = System.Drawing.Color.LightGray
        Me.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsave.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnsave.Image = CType(resources.GetObject("btnsave.Image"), System.Drawing.Image)
        Me.btnsave.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnsave.Location = New System.Drawing.Point(3, 2)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(75, 29)
        Me.btnsave.TabIndex = 16
        Me.btnsave.Text = "บันทึก"
        Me.btnsave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'PanelQuery
        '
        Me.PanelQuery.BackColor = System.Drawing.Color.Gainsboro
        Me.PanelQuery.Controls.Add(Me.dgvQuery)
        Me.PanelQuery.Controls.Add(Me.Panel16)
        Me.PanelQuery.Controls.Add(Me.Panel15)
        Me.PanelQuery.Controls.Add(Me.Panel14)
        Me.PanelQuery.Controls.Add(Me.Panel13)
        Me.PanelQuery.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.PanelQuery.Location = New System.Drawing.Point(19, 2)
        Me.PanelQuery.Name = "PanelQuery"
        Me.PanelQuery.Size = New System.Drawing.Size(1066, 449)
        Me.PanelQuery.TabIndex = 281
        Me.PanelQuery.Visible = False
        '
        'dgvQuery
        '
        Me.dgvQuery.AllowUserToAddRows = False
        Me.dgvQuery.AllowUserToDeleteRows = False
        Me.dgvQuery.BackgroundColor = System.Drawing.Color.White
        Me.dgvQuery.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgvQuery.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvQuery.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvQuery.Location = New System.Drawing.Point(1, 30)
        Me.dgvQuery.Name = "dgvQuery"
        Me.dgvQuery.ReadOnly = True
        Me.dgvQuery.RowTemplate.Height = 26
        Me.dgvQuery.Size = New System.Drawing.Size(1064, 418)
        Me.dgvQuery.TabIndex = 256
        '
        'Panel16
        '
        Me.Panel16.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Panel16.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel16.Location = New System.Drawing.Point(1065, 30)
        Me.Panel16.Name = "Panel16"
        Me.Panel16.Size = New System.Drawing.Size(1, 418)
        Me.Panel16.TabIndex = 255
        '
        'Panel15
        '
        Me.Panel15.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Panel15.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel15.Location = New System.Drawing.Point(0, 30)
        Me.Panel15.Name = "Panel15"
        Me.Panel15.Size = New System.Drawing.Size(1, 418)
        Me.Panel15.TabIndex = 254
        '
        'Panel14
        '
        Me.Panel14.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Panel14.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel14.Location = New System.Drawing.Point(0, 448)
        Me.Panel14.Name = "Panel14"
        Me.Panel14.Size = New System.Drawing.Size(1066, 1)
        Me.Panel14.TabIndex = 253
        '
        'Panel13
        '
        Me.Panel13.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Panel13.Controls.Add(Me.btnExpExcel)
        Me.Panel13.Controls.Add(Me.btnQuery)
        Me.Panel13.Controls.Add(Me.LBName)
        Me.Panel13.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel13.Location = New System.Drawing.Point(0, 0)
        Me.Panel13.Name = "Panel13"
        Me.Panel13.Size = New System.Drawing.Size(1066, 30)
        Me.Panel13.TabIndex = 252
        '
        'btnExpExcel
        '
        Me.btnExpExcel.BackColor = System.Drawing.Color.Transparent
        Me.btnExpExcel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExpExcel.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnExpExcel.FlatAppearance.BorderSize = 0
        Me.btnExpExcel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnExpExcel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnExpExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExpExcel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.25!)
        Me.btnExpExcel.Image = CType(resources.GetObject("btnExpExcel.Image"), System.Drawing.Image)
        Me.btnExpExcel.Location = New System.Drawing.Point(1010, 0)
        Me.btnExpExcel.Name = "btnExpExcel"
        Me.btnExpExcel.Size = New System.Drawing.Size(28, 30)
        Me.btnExpExcel.TabIndex = 18
        Me.btnExpExcel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExpExcel.UseVisualStyleBackColor = False
        '
        'btnQuery
        '
        Me.btnQuery.BackColor = System.Drawing.Color.Transparent
        Me.btnQuery.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnQuery.FlatAppearance.BorderSize = 0
        Me.btnQuery.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnQuery.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnQuery.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnQuery.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.25!)
        Me.btnQuery.Image = CType(resources.GetObject("btnQuery.Image"), System.Drawing.Image)
        Me.btnQuery.Location = New System.Drawing.Point(1038, 0)
        Me.btnQuery.Name = "btnQuery"
        Me.btnQuery.Size = New System.Drawing.Size(28, 30)
        Me.btnQuery.TabIndex = 19
        Me.btnQuery.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnQuery.UseVisualStyleBackColor = False
        '
        'LBName
        '
        Me.LBName.AutoSize = True
        Me.LBName.BackColor = System.Drawing.Color.Transparent
        Me.LBName.Dock = System.Windows.Forms.DockStyle.Left
        Me.LBName.Font = New System.Drawing.Font("Anantason Condensed", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.LBName.ForeColor = System.Drawing.Color.White
        Me.LBName.Location = New System.Drawing.Point(0, 0)
        Me.LBName.Name = "LBName"
        Me.LBName.Size = New System.Drawing.Size(105, 29)
        Me.LBName.TabIndex = 159
        Me.LBName.Text = "Legal Process"
        '
        'dgvshow
        '
        Me.dgvshow.AllowUserToAddRows = False
        Me.dgvshow.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.dgvshow.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvshow.BackgroundColor = System.Drawing.SystemColors.ControlLightLight
        Me.dgvshow.BorderStyle = System.Windows.Forms.BorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvshow.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvshow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvshow.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvshow.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvshow.Location = New System.Drawing.Point(0, 0)
        Me.dgvshow.Name = "dgvshow"
        Me.dgvshow.ReadOnly = True
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvshow.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvshow.RowTemplate.Height = 26
        Me.dgvshow.Size = New System.Drawing.Size(1105, 485)
        Me.dgvshow.TabIndex = 245
        '
        'cbostatus
        '
        Me.cbostatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbostatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cbostatus.FormattingEnabled = True
        Me.cbostatus.Location = New System.Drawing.Point(294, 34)
        Me.cbostatus.Name = "cbostatus"
        Me.cbostatus.Size = New System.Drawing.Size(220, 26)
        Me.cbostatus.TabIndex = 3
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(207, 34)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(82, 18)
        Me.Label9.TabIndex = 254
        Me.Label9.Text = "สถานะสัญญา"
        '
        'txtConID
        '
        Me.txtConID.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtConID.Location = New System.Drawing.Point(294, 4)
        Me.txtConID.MaxLength = 15
        Me.txtConID.Multiline = True
        Me.txtConID.Name = "txtConID"
        Me.txtConID.Size = New System.Drawing.Size(136, 24)
        Me.txtConID.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(207, 3)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 18)
        Me.Label4.TabIndex = 253
        Me.Label4.Text = "เลขที่สัญญา"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Controls.Add(Me.Panel6)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1110, 31)
        Me.Panel2.TabIndex = 290
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnclose)
        Me.Panel3.Controls.Add(Me.btnReset)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel3.Location = New System.Drawing.Point(964, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(146, 31)
        Me.Panel3.TabIndex = 4
        '
        'btnclose
        '
        Me.btnclose.BackColor = System.Drawing.Color.Gainsboro
        Me.btnclose.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnclose.Image = CType(resources.GetObject("btnclose.Image"), System.Drawing.Image)
        Me.btnclose.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnclose.Location = New System.Drawing.Point(86, -1)
        Me.btnclose.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(59, 30)
        Me.btnclose.TabIndex = 21
        Me.btnclose.Text = "ปิด"
        Me.btnclose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnclose.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnReset.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnReset.Image = CType(resources.GetObject("btnReset.Image"), System.Drawing.Image)
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnReset.Location = New System.Drawing.Point(1, -1)
        Me.btnReset.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(84, 30)
        Me.btnReset.TabIndex = 20
        Me.btnReset.Text = "รีเช็ต"
        Me.btnReset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.UseVisualStyleBackColor = True
        '
        'Panel6
        '
        Me.Panel6.BackgroundImage = CType(resources.GetObject("Panel6.BackgroundImage"), System.Drawing.Image)
        Me.Panel6.Controls.Add(Me.LblMenu)
        Me.Panel6.Controls.Add(Me.txtget)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(1110, 31)
        Me.Panel6.TabIndex = 5
        '
        'LblMenu
        '
        Me.LblMenu.BackColor = System.Drawing.Color.Transparent
        Me.LblMenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.LblMenu.Font = New System.Drawing.Font("Anantason Condensed", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblMenu.ForeColor = System.Drawing.Color.White
        Me.LblMenu.Location = New System.Drawing.Point(0, 0)
        Me.LblMenu.Name = "LblMenu"
        Me.LblMenu.Size = New System.Drawing.Size(269, 31)
        Me.LblMenu.TabIndex = 0
        Me.LblMenu.Text = "บันทึกการโอนสถานะสัญญา"
        Me.LblMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtget
        '
        Me.txtget.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtget.Location = New System.Drawing.Point(1113, 3)
        Me.txtget.MaxLength = 15
        Me.txtget.Multiline = True
        Me.txtget.Name = "txtget"
        Me.txtget.Size = New System.Drawing.Size(37, 23)
        Me.txtget.TabIndex = 2
        Me.txtget.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtget.Visible = False
        '
        'Panel7
        '
        Me.Panel7.AutoScroll = True
        Me.Panel7.Controls.Add(Me.btnList)
        Me.Panel7.Controls.Add(Me.txtConID)
        Me.Panel7.Controls.Add(Me.Label4)
        Me.Panel7.Controls.Add(Me.btnStatus)
        Me.Panel7.Controls.Add(Me.btnsearch)
        Me.Panel7.Controls.Add(Me.btnDetail)
        Me.Panel7.Controls.Add(Me.Label9)
        Me.Panel7.Controls.Add(Me.cbostatus)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel7.Location = New System.Drawing.Point(0, 31)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(1110, 70)
        Me.Panel7.TabIndex = 291
        '
        'btnList
        '
        Me.btnList.BackColor = System.Drawing.Color.Transparent
        Me.btnList.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnList.FlatAppearance.BorderSize = 0
        Me.btnList.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnList.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnList.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnList.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnList.ForeColor = System.Drawing.Color.White
        Me.btnList.Image = CType(resources.GetObject("btnList.Image"), System.Drawing.Image)
        Me.btnList.Location = New System.Drawing.Point(436, 6)
        Me.btnList.Name = "btnList"
        Me.btnList.Size = New System.Drawing.Size(20, 20)
        Me.btnList.TabIndex = 2
        Me.btnList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnList.UseVisualStyleBackColor = False
        '
        'btnsearch
        '
        Me.btnsearch.BackColor = System.Drawing.Color.LightGray
        Me.btnsearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnsearch.Image = CType(resources.GetObject("btnsearch.Image"), System.Drawing.Image)
        Me.btnsearch.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnsearch.Location = New System.Drawing.Point(519, 29)
        Me.btnsearch.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(81, 30)
        Me.btnsearch.TabIndex = 4
        Me.btnsearch.Text = "ค้นหา"
        Me.btnsearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnsearch.UseVisualStyleBackColor = False
        '
        'btnDetail
        '
        Me.btnDetail.BackColor = System.Drawing.Color.LightGray
        Me.btnDetail.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnDetail.Image = CType(resources.GetObject("btnDetail.Image"), System.Drawing.Image)
        Me.btnDetail.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnDetail.Location = New System.Drawing.Point(716, 29)
        Me.btnDetail.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnDetail.Name = "btnDetail"
        Me.btnDetail.Size = New System.Drawing.Size(126, 30)
        Me.btnDetail.TabIndex = 6
        Me.btnDetail.Text = "บันทึกรายละเอียด"
        Me.btnDetail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDetail.UseVisualStyleBackColor = False
        Me.btnDetail.Visible = False
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.PanelDetail)
        Me.Panel8.Controls.Add(Me.PanelQuery)
        Me.Panel8.Controls.Add(Me.Panel12)
        Me.Panel8.Controls.Add(Me.Panel11)
        Me.Panel8.Controls.Add(Me.Panel10)
        Me.Panel8.Controls.Add(Me.Panel9)
        Me.Panel8.Controls.Add(Me.Panel17)
        Me.Panel8.Controls.Add(Me.Panel4)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel8.Location = New System.Drawing.Point(0, 101)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(1110, 485)
        Me.Panel8.TabIndex = 292
        '
        'Panel12
        '
        Me.Panel12.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.Panel12.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel12.Location = New System.Drawing.Point(1104, 1)
        Me.Panel12.Name = "Panel12"
        Me.Panel12.Size = New System.Drawing.Size(1, 483)
        Me.Panel12.TabIndex = 296
        '
        'Panel11
        '
        Me.Panel11.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.Panel11.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel11.Location = New System.Drawing.Point(0, 1)
        Me.Panel11.Name = "Panel11"
        Me.Panel11.Size = New System.Drawing.Size(1, 483)
        Me.Panel11.TabIndex = 295
        '
        'Panel10
        '
        Me.Panel10.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.Panel10.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel10.Location = New System.Drawing.Point(0, 484)
        Me.Panel10.Name = "Panel10"
        Me.Panel10.Size = New System.Drawing.Size(1105, 1)
        Me.Panel10.TabIndex = 294
        '
        'Panel9
        '
        Me.Panel9.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel9.Location = New System.Drawing.Point(0, 0)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(1105, 1)
        Me.Panel9.TabIndex = 293
        '
        'Panel17
        '
        Me.Panel17.Controls.Add(Me.dgvshow)
        Me.Panel17.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel17.Location = New System.Drawing.Point(0, 0)
        Me.Panel17.Name = "Panel17"
        Me.Panel17.Size = New System.Drawing.Size(1105, 485)
        Me.Panel17.TabIndex = 298
        '
        'Panel4
        '
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel4.Location = New System.Drawing.Point(1105, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(5, 485)
        Me.Panel4.TabIndex = 297
        '
        'FrmTransfer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Tan
        Me.ClientSize = New System.Drawing.Size(1110, 627)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel8)
        Me.Controls.Add(Me.Panel7)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FrmTransfer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.PanelDetail.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.PanelHead.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.PanelQuery.ResumeLayout(False)
        CType(Me.dgvQuery, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel13.ResumeLayout(False)
        Me.Panel13.PerformLayout()
        CType(Me.dgvshow, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.Panel8.ResumeLayout(False)
        Me.Panel17.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtget As System.Windows.Forms.TextBox
    Friend WithEvents btnclose As System.Windows.Forms.Button
    Friend WithEvents cbostatus As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents btnsearch As System.Windows.Forms.Button
    Friend WithEvents txtConID As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnsave As System.Windows.Forms.Button
    Friend WithEvents btncancel As System.Windows.Forms.Button
    Friend WithEvents PanelDetail As System.Windows.Forms.Panel
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents lbAmount As System.Windows.Forms.Label
    Friend WithEvents dgvshow As System.Windows.Forms.DataGridView
    Friend WithEvents PanelQuery As System.Windows.Forms.Panel
    Friend WithEvents btnQuery As System.Windows.Forms.Button
    Friend WithEvents LBName As System.Windows.Forms.Label
    Friend WithEvents btnStatus As System.Windows.Forms.Button
    Friend WithEvents btnDetail As System.Windows.Forms.Button
    Friend WithEvents LblMenu As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents PanelHead As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents TextRemark As TextBox
    Friend WithEvents cboOStatus As ComboBox
    Friend WithEvents cboLoan As ComboBox
    Friend WithEvents cboType As ComboBox
    Friend WithEvents cboNStatus As ComboBox
    Friend WithEvents TxtOUser As TextBox
    Friend WithEvents txtconNo As TextBox
    Friend WithEvents btnReset As Button
    Friend WithEvents lbltotal As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel12 As Panel
    Friend WithEvents Panel11 As Panel
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents Panel13 As Panel
    Friend WithEvents dgvQuery As DataGridView
    Friend WithEvents Panel16 As Panel
    Friend WithEvents Panel15 As Panel
    Friend WithEvents Panel14 As Panel
    Friend WithEvents lbl2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel17 As Panel
    Friend WithEvents btnExpExcel As Button
    Friend WithEvents rdoGetStatus As RadioButton
    Friend WithEvents btnList As Button
    Friend WithEvents btnBackState As Button
    Friend WithEvents lblShowStatus As Label
    Friend WithEvents btnresetstatus As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents lblList As Label
End Class
