<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmInvestigate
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmInvestigate))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.TxtType = New System.Windows.Forms.TextBox()
        Me.LblMenu = New System.Windows.Forms.Label()
        Me.TxtStep = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.TxtLastPay = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtLeft = New System.Windows.Forms.TextBox()
        Me.txtLoanBalance = New System.Windows.Forms.TextBox()
        Me.TxtVats = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Label131 = New System.Windows.Forms.Label()
        Me.lblShow = New System.Windows.Forms.Label()
        Me.mskdebt = New System.Windows.Forms.MaskedTextBox()
        Me.cboCollat = New System.Windows.Forms.ComboBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.mskLetter = New System.Windows.Forms.MaskedTextBox()
        Me.MskNoticeDate = New System.Windows.Forms.MaskedTextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cboType = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtConid = New System.Windows.Forms.TextBox()
        Me.TxtLease = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.cboNextStatus = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtProcessedDate = New System.Windows.Forms.TextBox()
        Me.cboResult = New System.Windows.Forms.ComboBox()
        Me.cboSteps = New System.Windows.Forms.ComboBox()
        Me.Label119 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.dgv = New System.Windows.Forms.DataGridView()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.txtDetail = New System.Windows.Forms.TextBox()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.mskEviDate = New System.Windows.Forms.MaskedTextBox()
        Me.Panel1.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.Panel5.SuspendLayout()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel10.SuspendLayout()
        Me.Panel12.SuspendLayout()
        Me.Panel11.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel9)
        Me.Panel1.Controls.Add(Me.Panel6)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1176, 31)
        Me.Panel1.TabIndex = 257
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.btnclose)
        Me.Panel9.Controls.Add(Me.btnsave)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel9.Location = New System.Drawing.Point(1035, 0)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(141, 31)
        Me.Panel9.TabIndex = 25
        '
        'btnclose
        '
        Me.btnclose.BackColor = System.Drawing.Color.LightGray
        Me.btnclose.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnclose.Image = CType(resources.GetObject("btnclose.Image"), System.Drawing.Image)
        Me.btnclose.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnclose.Location = New System.Drawing.Point(85, 0)
        Me.btnclose.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(54, 30)
        Me.btnclose.TabIndex = 24
        Me.btnclose.Text = "ปิด      "
        Me.btnclose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnclose.UseVisualStyleBackColor = False
        '
        'btnsave
        '
        Me.btnsave.BackColor = System.Drawing.Color.LightGray
        Me.btnsave.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnsave.Image = CType(resources.GetObject("btnsave.Image"), System.Drawing.Image)
        Me.btnsave.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnsave.Location = New System.Drawing.Point(4, 0)
        Me.btnsave.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(80, 30)
        Me.btnsave.TabIndex = 23
        Me.btnsave.Text = "บันทึก"
        Me.btnsave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.Transparent
        Me.Panel6.BackgroundImage = CType(resources.GetObject("Panel6.BackgroundImage"), System.Drawing.Image)
        Me.Panel6.Controls.Add(Me.TxtType)
        Me.Panel6.Controls.Add(Me.LblMenu)
        Me.Panel6.Controls.Add(Me.TxtStep)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(1176, 31)
        Me.Panel6.TabIndex = 24
        '
        'TxtType
        '
        Me.TxtType.BackColor = System.Drawing.Color.White
        Me.TxtType.Enabled = False
        Me.TxtType.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtType.Location = New System.Drawing.Point(822, 6)
        Me.TxtType.Name = "TxtType"
        Me.TxtType.Size = New System.Drawing.Size(45, 22)
        Me.TxtType.TabIndex = 252
        Me.TxtType.Visible = False
        '
        'LblMenu
        '
        Me.LblMenu.AutoSize = True
        Me.LblMenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.LblMenu.Font = New System.Drawing.Font("Anantason Condensed", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblMenu.ForeColor = System.Drawing.Color.White
        Me.LblMenu.Location = New System.Drawing.Point(0, 0)
        Me.LblMenu.Name = "LblMenu"
        Me.LblMenu.Size = New System.Drawing.Size(102, 29)
        Me.LblMenu.TabIndex = 0
        Me.LblMenu.Text = "ข้อมูลสืบทรัพย์"
        '
        'TxtStep
        '
        Me.TxtStep.BackColor = System.Drawing.Color.White
        Me.TxtStep.Enabled = False
        Me.TxtStep.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtStep.Location = New System.Drawing.Point(756, 1)
        Me.TxtStep.Name = "TxtStep"
        Me.TxtStep.Size = New System.Drawing.Size(45, 22)
        Me.TxtStep.TabIndex = 193
        Me.TxtStep.Visible = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Beige
        Me.Panel2.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 31)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1176, 201)
        Me.Panel2.TabIndex = 258
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.09184!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.97279!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.02041!))
        Me.TableLayoutPanel1.Controls.Add(Me.Panel3, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel8, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel7, 0, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1176, 201)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.TxtLastPay)
        Me.Panel3.Controls.Add(Me.TextBox1)
        Me.Panel3.Controls.Add(Me.Label18)
        Me.Panel3.Controls.Add(Me.Label7)
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Controls.Add(Me.TxtLeft)
        Me.Panel3.Controls.Add(Me.txtLoanBalance)
        Me.Panel3.Controls.Add(Me.TxtVats)
        Me.Panel3.Controls.Add(Me.Label5)
        Me.Panel3.Controls.Add(Me.Label32)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(872, 3)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(301, 195)
        Me.Panel3.TabIndex = 2
        '
        'TxtLastPay
        '
        Me.TxtLastPay.BackColor = System.Drawing.Color.White
        Me.TxtLastPay.Enabled = False
        Me.TxtLastPay.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtLastPay.Location = New System.Drawing.Point(160, 12)
        Me.TxtLastPay.Name = "TxtLastPay"
        Me.TxtLastPay.Size = New System.Drawing.Size(103, 22)
        Me.TxtLastPay.TabIndex = 12
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.White
        Me.TextBox1.Enabled = False
        Me.TextBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(160, 116)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(103, 22)
        Me.TextBox1.TabIndex = 16
        Me.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label18.Location = New System.Drawing.Point(66, 40)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(79, 26)
        Me.Label18.TabIndex = 259
        Me.Label18.Text = "งวดค้างชำระ"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label7.Location = New System.Drawing.Point(46, 66)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(97, 26)
        Me.Label7.TabIndex = 260
        Me.Label7.Text = "เงินงวดค้างชำระ"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label6.Location = New System.Drawing.Point(60, 116)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(85, 26)
        Me.Label6.TabIndex = 264
        Me.Label6.Text = "ดอกเบี้ยผิดนัด"
        '
        'TxtLeft
        '
        Me.TxtLeft.BackColor = System.Drawing.Color.White
        Me.TxtLeft.Enabled = False
        Me.TxtLeft.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtLeft.Location = New System.Drawing.Point(160, 38)
        Me.TxtLeft.Name = "TxtLeft"
        Me.TxtLeft.ReadOnly = True
        Me.TxtLeft.Size = New System.Drawing.Size(103, 22)
        Me.TxtLeft.TabIndex = 13
        Me.TxtLeft.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtLoanBalance
        '
        Me.txtLoanBalance.BackColor = System.Drawing.Color.White
        Me.txtLoanBalance.Enabled = False
        Me.txtLoanBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtLoanBalance.Location = New System.Drawing.Point(160, 64)
        Me.txtLoanBalance.Name = "txtLoanBalance"
        Me.txtLoanBalance.ReadOnly = True
        Me.txtLoanBalance.Size = New System.Drawing.Size(103, 22)
        Me.txtLoanBalance.TabIndex = 14
        Me.txtLoanBalance.Text = " "
        Me.txtLoanBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtVats
        '
        Me.TxtVats.BackColor = System.Drawing.Color.White
        Me.TxtVats.Enabled = False
        Me.TxtVats.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtVats.Location = New System.Drawing.Point(160, 90)
        Me.TxtVats.Name = "TxtVats"
        Me.TxtVats.Size = New System.Drawing.Size(103, 22)
        Me.TxtVats.TabIndex = 15
        Me.TxtVats.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.Location = New System.Drawing.Point(43, 93)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(99, 26)
        Me.Label5.TabIndex = 261
        Me.Label5.Text = "ดอกเบี้ยค้างชำระ"
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label32.Location = New System.Drawing.Point(25, 16)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(118, 26)
        Me.Label32.TabIndex = 262
        Me.Label32.Text = "วันที่ชำระครั้งสุดท้าย"
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.Label131)
        Me.Panel8.Controls.Add(Me.lblShow)
        Me.Panel8.Controls.Add(Me.mskdebt)
        Me.Panel8.Controls.Add(Me.cboCollat)
        Me.Panel8.Controls.Add(Me.Label12)
        Me.Panel8.Controls.Add(Me.mskLetter)
        Me.Panel8.Controls.Add(Me.MskNoticeDate)
        Me.Panel8.Controls.Add(Me.Label10)
        Me.Panel8.Controls.Add(Me.Label1)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel8.Location = New System.Drawing.Point(497, 3)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(369, 195)
        Me.Panel8.TabIndex = 1
        '
        'Label131
        '
        Me.Label131.AutoSize = True
        Me.Label131.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label131.Location = New System.Drawing.Point(10, 83)
        Me.Label131.Name = "Label131"
        Me.Label131.Size = New System.Drawing.Size(79, 26)
        Me.Label131.TabIndex = 262
        Me.Label131.Text = "วันที่ยื่นโนติส"
        '
        'lblShow
        '
        Me.lblShow.AutoSize = True
        Me.lblShow.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblShow.ForeColor = System.Drawing.Color.Black
        Me.lblShow.Image = CType(resources.GetObject("lblShow.Image"), System.Drawing.Image)
        Me.lblShow.Location = New System.Drawing.Point(332, 13)
        Me.lblShow.Name = "lblShow"
        Me.lblShow.Size = New System.Drawing.Size(21, 26)
        Me.lblShow.TabIndex = 8
        Me.lblShow.Text = "..."
        '
        'mskdebt
        '
        Me.mskdebt.Location = New System.Drawing.Point(141, 61)
        Me.mskdebt.Mask = "00/00/0000"
        Me.mskdebt.Name = "mskdebt"
        Me.mskdebt.Size = New System.Drawing.Size(85, 20)
        Me.mskdebt.TabIndex = 10
        '
        'cboCollat
        '
        Me.cboCollat.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboCollat.FormattingEnabled = True
        Me.cboCollat.Location = New System.Drawing.Point(141, 12)
        Me.cboCollat.Name = "cboCollat"
        Me.cboCollat.Size = New System.Drawing.Size(185, 24)
        Me.cboCollat.TabIndex = 7
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label12.Location = New System.Drawing.Point(10, 61)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(78, 26)
        Me.Label12.TabIndex = 267
        Me.Label12.Text = "วันที่แก้ไขหนี้"
        '
        'mskLetter
        '
        Me.mskLetter.Location = New System.Drawing.Point(141, 38)
        Me.mskLetter.Mask = "00/00/0000"
        Me.mskLetter.Name = "mskLetter"
        Me.mskLetter.Size = New System.Drawing.Size(85, 20)
        Me.mskLetter.TabIndex = 9
        '
        'MskNoticeDate
        '
        Me.MskNoticeDate.Location = New System.Drawing.Point(141, 84)
        Me.MskNoticeDate.Mask = "00/00/0000"
        Me.MskNoticeDate.Name = "MskNoticeDate"
        Me.MskNoticeDate.Size = New System.Drawing.Size(85, 20)
        Me.MskNoticeDate.TabIndex = 11
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label10.Location = New System.Drawing.Point(10, 38)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(127, 26)
        Me.Label10.TabIndex = 265
        Me.Label10.Text = "วันที่ออกจดหมายเตือน"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.Location = New System.Drawing.Point(10, 11)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(98, 26)
        Me.Label1.TabIndex = 263
        Me.Label1.Text = "เลขที่หลักประกัน"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.Label3)
        Me.Panel7.Controls.Add(Me.cboType)
        Me.Panel7.Controls.Add(Me.Label2)
        Me.Panel7.Controls.Add(Me.Label4)
        Me.Panel7.Controls.Add(Me.TxtConid)
        Me.Panel7.Controls.Add(Me.TxtLease)
        Me.Panel7.Controls.Add(Me.Label9)
        Me.Panel7.Controls.Add(Me.Label36)
        Me.Panel7.Controls.Add(Me.cboNextStatus)
        Me.Panel7.Controls.Add(Me.Label8)
        Me.Panel7.Controls.Add(Me.txtProcessedDate)
        Me.Panel7.Controls.Add(Me.cboResult)
        Me.Panel7.Controls.Add(Me.cboSteps)
        Me.Panel7.Controls.Add(Me.Label119)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel7.Location = New System.Drawing.Point(3, 3)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(488, 195)
        Me.Panel7.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label3.Location = New System.Drawing.Point(8, 106)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(124, 26)
        Me.Label3.TabIndex = 263
        Me.Label3.Text = "ประเภทการดำเนินการ"
        '
        'cboType
        '
        Me.cboType.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboType.FormattingEnabled = True
        Me.cboType.Location = New System.Drawing.Point(140, 107)
        Me.cboType.Name = "cboType"
        Me.cboType.Size = New System.Drawing.Size(309, 26)
        Me.cboType.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(8, 2)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(76, 26)
        Me.Label2.TabIndex = 257
        Me.Label2.Text = "เลขที่สัญญา"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.Location = New System.Drawing.Point(8, 26)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(27, 26)
        Me.Label4.TabIndex = 258
        Me.Label4.Text = "ผู้กู้"
        '
        'TxtConid
        '
        Me.TxtConid.BackColor = System.Drawing.Color.White
        Me.TxtConid.Enabled = False
        Me.TxtConid.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtConid.Location = New System.Drawing.Point(140, 6)
        Me.TxtConid.Name = "TxtConid"
        Me.TxtConid.ReadOnly = True
        Me.TxtConid.Size = New System.Drawing.Size(103, 22)
        Me.TxtConid.TabIndex = 0
        '
        'TxtLease
        '
        Me.TxtLease.BackColor = System.Drawing.Color.White
        Me.TxtLease.Enabled = False
        Me.TxtLease.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtLease.Location = New System.Drawing.Point(140, 29)
        Me.TxtLease.Name = "TxtLease"
        Me.TxtLease.ReadOnly = True
        Me.TxtLease.Size = New System.Drawing.Size(309, 22)
        Me.TxtLease.TabIndex = 1
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label9.Location = New System.Drawing.Point(8, 53)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(104, 26)
        Me.Label9.TabIndex = 259
        Me.Label9.Text = "ขั้นตอนดำเนินการ"
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label36.Location = New System.Drawing.Point(8, 135)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(79, 26)
        Me.Label36.TabIndex = 256
        Me.Label36.Text = "ขั้นตอนถัดไป"
        '
        'cboNextStatus
        '
        Me.cboNextStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboNextStatus.FormattingEnabled = True
        Me.cboNextStatus.Location = New System.Drawing.Point(140, 136)
        Me.cboNextStatus.Name = "cboNextStatus"
        Me.cboNextStatus.Size = New System.Drawing.Size(309, 26)
        Me.cboNextStatus.TabIndex = 5
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(8, 79)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(88, 26)
        Me.Label8.TabIndex = 261
        Me.Label8.Text = "ผลของขั้นตอน"
        '
        'txtProcessedDate
        '
        Me.txtProcessedDate.BackColor = System.Drawing.Color.White
        Me.txtProcessedDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtProcessedDate.Location = New System.Drawing.Point(140, 165)
        Me.txtProcessedDate.MaxLength = 50
        Me.txtProcessedDate.Name = "txtProcessedDate"
        Me.txtProcessedDate.Size = New System.Drawing.Size(309, 22)
        Me.txtProcessedDate.TabIndex = 6
        '
        'cboResult
        '
        Me.cboResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboResult.FormattingEnabled = True
        Me.cboResult.Items.AddRange(New Object() {"อยู่ระหว่างดำเนินการ", "จบขั้นตอน"})
        Me.cboResult.Location = New System.Drawing.Point(140, 80)
        Me.cboResult.Name = "cboResult"
        Me.cboResult.Size = New System.Drawing.Size(309, 24)
        Me.cboResult.TabIndex = 3
        '
        'cboSteps
        '
        Me.cboSteps.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboSteps.FormattingEnabled = True
        Me.cboSteps.Location = New System.Drawing.Point(140, 52)
        Me.cboSteps.Name = "cboSteps"
        Me.cboSteps.Size = New System.Drawing.Size(309, 26)
        Me.cboSteps.TabIndex = 2
        '
        'Label119
        '
        Me.Label119.AutoSize = True
        Me.Label119.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label119.Location = New System.Drawing.Point(8, 161)
        Me.Label119.Name = "Label119"
        Me.Label119.Size = New System.Drawing.Size(122, 26)
        Me.Label119.TabIndex = 260
        Me.Label119.Text = "ดำเนินการภายในวันที่"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.GroupBox1)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 232)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(1176, 304)
        Me.Panel4.TabIndex = 259
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Tan
        Me.GroupBox1.Controls.Add(Me.TableLayoutPanel2)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1176, 304)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "สืบทรัพย์"
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 2
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.Panel5, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.Panel10, 0, 0)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 28)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 1
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 273.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(1170, 273)
        Me.TableLayoutPanel2.TabIndex = 0
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.dgv)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(588, 3)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(579, 267)
        Me.Panel5.TabIndex = 271
        '
        'dgv
        '
        Me.dgv.AllowUserToAddRows = False
        Me.dgv.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.dgv.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgv.BackgroundColor = System.Drawing.Color.White
        Me.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgv.Location = New System.Drawing.Point(0, 0)
        Me.dgv.Name = "dgv"
        Me.dgv.ReadOnly = True
        Me.dgv.Size = New System.Drawing.Size(579, 267)
        Me.dgv.TabIndex = 23
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.Panel12)
        Me.Panel10.Controls.Add(Me.Panel11)
        Me.Panel10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel10.Location = New System.Drawing.Point(3, 3)
        Me.Panel10.Name = "Panel10"
        Me.Panel10.Size = New System.Drawing.Size(579, 267)
        Me.Panel10.TabIndex = 272
        '
        'Panel12
        '
        Me.Panel12.Controls.Add(Me.txtDetail)
        Me.Panel12.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel12.Location = New System.Drawing.Point(0, 82)
        Me.Panel12.Name = "Panel12"
        Me.Panel12.Size = New System.Drawing.Size(579, 185)
        Me.Panel12.TabIndex = 1
        '
        'txtDetail
        '
        Me.txtDetail.BackColor = System.Drawing.Color.White
        Me.txtDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDetail.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtDetail.Location = New System.Drawing.Point(0, 0)
        Me.txtDetail.Multiline = True
        Me.txtDetail.Name = "txtDetail"
        Me.txtDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDetail.Size = New System.Drawing.Size(579, 185)
        Me.txtDetail.TabIndex = 20
        '
        'Panel11
        '
        Me.Panel11.Controls.Add(Me.Label14)
        Me.Panel11.Controls.Add(Me.txtRemarks)
        Me.Panel11.Controls.Add(Me.Label30)
        Me.Panel11.Controls.Add(Me.Label13)
        Me.Panel11.Controls.Add(Me.mskEviDate)
        Me.Panel11.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel11.Location = New System.Drawing.Point(0, 0)
        Me.Panel11.Name = "Panel11"
        Me.Panel11.Size = New System.Drawing.Size(579, 82)
        Me.Panel11.TabIndex = 0
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label14.Location = New System.Drawing.Point(238, 3)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(61, 26)
        Me.Label14.TabIndex = 268
        Me.Label14.Text = "หมายเหตุ"
        '
        'txtRemarks
        '
        Me.txtRemarks.BackColor = System.Drawing.Color.White
        Me.txtRemarks.Dock = System.Windows.Forms.DockStyle.Right
        Me.txtRemarks.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtRemarks.Location = New System.Drawing.Point(321, 0)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRemarks.Size = New System.Drawing.Size(258, 82)
        Me.txtRemarks.TabIndex = 19
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label30.Location = New System.Drawing.Point(28, 6)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(81, 26)
        Me.Label30.TabIndex = 265
        Me.Label30.Text = "วันที่สืบทรัพย์"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label13.Location = New System.Drawing.Point(3, 51)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(136, 26)
        Me.Label13.TabIndex = 270
        Me.Label13.Text = "รายละเอียดการสืบทรัพย์"
        '
        'mskEviDate
        '
        Me.mskEviDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.mskEviDate.Location = New System.Drawing.Point(114, 3)
        Me.mskEviDate.Mask = "00/00/0000"
        Me.mskEviDate.Name = "mskEviDate"
        Me.mskEviDate.Size = New System.Drawing.Size(85, 24)
        Me.mskEviDate.TabIndex = 17
        '
        'FrmInvestigate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1176, 536)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FrmInvestigate"
        Me.Panel1.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel8.ResumeLayout(False)
        Me.Panel8.PerformLayout()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel10.ResumeLayout(False)
        Me.Panel12.ResumeLayout(False)
        Me.Panel12.PerformLayout()
        Me.Panel11.ResumeLayout(False)
        Me.Panel11.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents TxtType As TextBox
    Friend WithEvents LblMenu As Label
    Friend WithEvents TxtStep As TextBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents TxtLastPay As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtLeft As TextBox
    Friend WithEvents txtLoanBalance As TextBox
    Friend WithEvents TxtVats As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Label131 As Label
    Friend WithEvents lblShow As Label
    Friend WithEvents mskdebt As MaskedTextBox
    Friend WithEvents cboCollat As ComboBox
    Friend WithEvents Label12 As Label
    Friend WithEvents mskLetter As MaskedTextBox
    Friend WithEvents MskNoticeDate As MaskedTextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents cboType As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtConid As TextBox
    Friend WithEvents TxtLease As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents cboNextStatus As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtProcessedDate As TextBox
    Friend WithEvents cboResult As ComboBox
    Friend WithEvents cboSteps As ComboBox
    Friend WithEvents Label119 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents dgv As DataGridView
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Panel12 As Panel
    Friend WithEvents txtDetail As TextBox
    Friend WithEvents Panel11 As Panel
    Friend WithEvents Label30 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents mskEviDate As MaskedTextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents btnclose As Button
    Friend WithEvents btnsave As Button
End Class
