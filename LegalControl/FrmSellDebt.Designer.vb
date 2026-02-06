<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSellDebt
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSellDebt))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.PanelHT = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.LblMenu = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btnDel = New System.Windows.Forms.Button()
        Me.btnOpen = New System.Windows.Forms.Button()
        Me.btnUploadfile = New System.Windows.Forms.Button()
        Me.btnExpense = New System.Windows.Forms.Button()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.PanelH1 = New System.Windows.Forms.Panel()
        Me.PanelHL = New System.Windows.Forms.Panel()
        Me.TxtLastPay = New System.Windows.Forms.TextBox()
        Me.txtdefaultInterest = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtLeft = New System.Windows.Forms.TextBox()
        Me.txtLoanBalance = New System.Windows.Forms.TextBox()
        Me.TxtVats = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.dgvcoll = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.mskdebt = New System.Windows.Forms.MaskedTextBox()
        Me.Label131 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.mskLetter = New System.Windows.Forms.MaskedTextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.lblShow = New System.Windows.Forms.Label()
        Me.MskNoticeDate = New System.Windows.Forms.MaskedTextBox()
        Me.Panel8 = New System.Windows.Forms.Panel()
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
        Me.Label119 = New System.Windows.Forms.Label()
        Me.cboResult = New System.Windows.Forms.ComboBox()
        Me.cboSteps = New System.Windows.Forms.ComboBox()
        Me.PanelH3 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.PanelType = New System.Windows.Forms.Panel()
        Me.PanelCourt = New System.Windows.Forms.Panel()
        Me.txtCourtJudgment = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.dtpselldete = New System.Windows.Forms.DateTimePicker()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.dtpTranDate = New System.Windows.Forms.DateTimePicker()
        Me.txtDebtorName = New System.Windows.Forms.TextBox()
        Me.txtTranferAmt = New System.Windows.Forms.TextBox()
        Me.txtTransferee = New System.Windows.Forms.TextBox()
        Me.txtTransferor = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.PanelHT.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.PanelH1.SuspendLayout()
        Me.PanelHL.SuspendLayout()
        Me.Panel9.SuspendLayout()
        CType(Me.dgvcoll, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel8.SuspendLayout()
        Me.PanelH3.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.PanelType.SuspendLayout()
        Me.PanelCourt.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelHT
        '
        Me.PanelHT.Controls.Add(Me.Panel4)
        Me.PanelHT.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHT.Location = New System.Drawing.Point(0, 0)
        Me.PanelHT.Name = "PanelHT"
        Me.PanelHT.Size = New System.Drawing.Size(1034, 34)
        Me.PanelHT.TabIndex = 4
        '
        'Panel4
        '
        Me.Panel4.BackgroundImage = CType(resources.GetObject("Panel4.BackgroundImage"), System.Drawing.Image)
        Me.Panel4.Controls.Add(Me.LblMenu)
        Me.Panel4.Controls.Add(Me.Panel5)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(1034, 34)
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
        Me.LblMenu.Size = New System.Drawing.Size(56, 29)
        Me.LblMenu.TabIndex = 2
        Me.LblMenu.Text = "ขายหนี้"
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.Tan
        Me.Panel5.Controls.Add(Me.btnDel)
        Me.Panel5.Controls.Add(Me.btnOpen)
        Me.Panel5.Controls.Add(Me.btnUploadfile)
        Me.Panel5.Controls.Add(Me.btnExpense)
        Me.Panel5.Controls.Add(Me.btnclose)
        Me.Panel5.Controls.Add(Me.btnsave)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel5.Location = New System.Drawing.Point(556, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(478, 34)
        Me.Panel5.TabIndex = 1
        '
        'btnDel
        '
        Me.btnDel.BackColor = System.Drawing.Color.LightGray
        Me.btnDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnDel.Image = CType(resources.GetObject("btnDel.Image"), System.Drawing.Image)
        Me.btnDel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnDel.Location = New System.Drawing.Point(372, 2)
        Me.btnDel.Name = "btnDel"
        Me.btnDel.Size = New System.Drawing.Size(47, 30)
        Me.btnDel.TabIndex = 272
        Me.btnDel.Text = "ลบ"
        Me.btnDel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDel.UseVisualStyleBackColor = False
        '
        'btnOpen
        '
        Me.btnOpen.BackColor = System.Drawing.Color.Transparent
        Me.btnOpen.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOpen.FlatAppearance.BorderSize = 0
        Me.btnOpen.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnOpen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOpen.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnOpen.ForeColor = System.Drawing.Color.Black
        Me.btnOpen.Image = CType(resources.GetObject("btnOpen.Image"), System.Drawing.Image)
        Me.btnOpen.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnOpen.Location = New System.Drawing.Point(7, 3)
        Me.btnOpen.Name = "btnOpen"
        Me.btnOpen.Size = New System.Drawing.Size(84, 28)
        Me.btnOpen.TabIndex = 270
        Me.btnOpen.Text = "เปิดไฟล์"
        Me.btnOpen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOpen.UseVisualStyleBackColor = False
        '
        'btnUploadfile
        '
        Me.btnUploadfile.BackColor = System.Drawing.Color.Transparent
        Me.btnUploadfile.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUploadfile.FlatAppearance.BorderSize = 0
        Me.btnUploadfile.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnUploadfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnUploadfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUploadfile.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnUploadfile.ForeColor = System.Drawing.Color.Black
        Me.btnUploadfile.Image = CType(resources.GetObject("btnUploadfile.Image"), System.Drawing.Image)
        Me.btnUploadfile.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnUploadfile.Location = New System.Drawing.Point(100, 3)
        Me.btnUploadfile.Name = "btnUploadfile"
        Me.btnUploadfile.Size = New System.Drawing.Size(104, 28)
        Me.btnUploadfile.TabIndex = 269
        Me.btnUploadfile.Text = "อัพโหลดไฟล์"
        Me.btnUploadfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUploadfile.UseVisualStyleBackColor = False
        '
        'btnExpense
        '
        Me.btnExpense.BackColor = System.Drawing.Color.LightGray
        Me.btnExpense.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnExpense.Image = CType(resources.GetObject("btnExpense.Image"), System.Drawing.Image)
        Me.btnExpense.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnExpense.Location = New System.Drawing.Point(208, 2)
        Me.btnExpense.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnExpense.Name = "btnExpense"
        Me.btnExpense.Size = New System.Drawing.Size(80, 30)
        Me.btnExpense.TabIndex = 268
        Me.btnExpense.Text = "ค่าใช้จ่าย"
        Me.btnExpense.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExpense.UseVisualStyleBackColor = False
        '
        'btnclose
        '
        Me.btnclose.BackColor = System.Drawing.Color.LightGray
        Me.btnclose.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnclose.Image = CType(resources.GetObject("btnclose.Image"), System.Drawing.Image)
        Me.btnclose.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnclose.Location = New System.Drawing.Point(421, 2)
        Me.btnclose.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(54, 30)
        Me.btnclose.TabIndex = 30
        Me.btnclose.Text = "ปิด      "
        Me.btnclose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnclose.UseVisualStyleBackColor = False
        '
        'btnsave
        '
        Me.btnsave.BackColor = System.Drawing.Color.LightGray
        Me.btnsave.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnsave.Image = CType(resources.GetObject("btnsave.Image"), System.Drawing.Image)
        Me.btnsave.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnsave.Location = New System.Drawing.Point(290, 2)
        Me.btnsave.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(80, 30)
        Me.btnsave.TabIndex = 24
        Me.btnsave.Text = "บันทึก"
        Me.btnsave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'PanelH1
        '
        Me.PanelH1.AutoScroll = True
        Me.PanelH1.BackColor = System.Drawing.Color.Beige
        Me.PanelH1.Controls.Add(Me.PanelHL)
        Me.PanelH1.Controls.Add(Me.Panel9)
        Me.PanelH1.Controls.Add(Me.Panel8)
        Me.PanelH1.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelH1.Location = New System.Drawing.Point(0, 34)
        Me.PanelH1.Name = "PanelH1"
        Me.PanelH1.Size = New System.Drawing.Size(1034, 243)
        Me.PanelH1.TabIndex = 5
        '
        'PanelHL
        '
        Me.PanelHL.Controls.Add(Me.TxtLastPay)
        Me.PanelHL.Controls.Add(Me.txtdefaultInterest)
        Me.PanelHL.Controls.Add(Me.Label18)
        Me.PanelHL.Controls.Add(Me.Label7)
        Me.PanelHL.Controls.Add(Me.Label6)
        Me.PanelHL.Controls.Add(Me.TxtLeft)
        Me.PanelHL.Controls.Add(Me.txtLoanBalance)
        Me.PanelHL.Controls.Add(Me.TxtVats)
        Me.PanelHL.Controls.Add(Me.Label5)
        Me.PanelHL.Controls.Add(Me.Label32)
        Me.PanelHL.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelHL.Location = New System.Drawing.Point(787, 0)
        Me.PanelHL.Name = "PanelHL"
        Me.PanelHL.Size = New System.Drawing.Size(244, 243)
        Me.PanelHL.TabIndex = 0
        '
        'TxtLastPay
        '
        Me.TxtLastPay.BackColor = System.Drawing.Color.White
        Me.TxtLastPay.Enabled = False
        Me.TxtLastPay.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtLastPay.Location = New System.Drawing.Point(136, 10)
        Me.TxtLastPay.Name = "TxtLastPay"
        Me.TxtLastPay.Size = New System.Drawing.Size(103, 24)
        Me.TxtLastPay.TabIndex = 12
        '
        'txtdefaultInterest
        '
        Me.txtdefaultInterest.BackColor = System.Drawing.Color.White
        Me.txtdefaultInterest.Enabled = False
        Me.txtdefaultInterest.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtdefaultInterest.Location = New System.Drawing.Point(136, 113)
        Me.txtdefaultInterest.Name = "txtdefaultInterest"
        Me.txtdefaultInterest.Size = New System.Drawing.Size(103, 24)
        Me.txtdefaultInterest.TabIndex = 16
        Me.txtdefaultInterest.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtdefaultInterest.Visible = False
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label18.Location = New System.Drawing.Point(10, 35)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(77, 18)
        Me.Label18.TabIndex = 259
        Me.Label18.Text = "งวดค้างชำระ"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label7.Location = New System.Drawing.Point(10, 61)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(96, 18)
        Me.Label7.TabIndex = 260
        Me.Label7.Text = "เงินงวดค้างชำระ"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label6.Location = New System.Drawing.Point(10, 113)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(86, 18)
        Me.Label6.TabIndex = 264
        Me.Label6.Text = "ดอกเบี้ยผิดนัด"
        Me.Label6.Visible = False
        '
        'TxtLeft
        '
        Me.TxtLeft.BackColor = System.Drawing.Color.White
        Me.TxtLeft.Enabled = False
        Me.TxtLeft.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtLeft.Location = New System.Drawing.Point(136, 35)
        Me.TxtLeft.Name = "TxtLeft"
        Me.TxtLeft.ReadOnly = True
        Me.TxtLeft.Size = New System.Drawing.Size(103, 24)
        Me.TxtLeft.TabIndex = 13
        Me.TxtLeft.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtLoanBalance
        '
        Me.txtLoanBalance.BackColor = System.Drawing.Color.White
        Me.txtLoanBalance.Enabled = False
        Me.txtLoanBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtLoanBalance.Location = New System.Drawing.Point(136, 61)
        Me.txtLoanBalance.Name = "txtLoanBalance"
        Me.txtLoanBalance.ReadOnly = True
        Me.txtLoanBalance.Size = New System.Drawing.Size(103, 24)
        Me.txtLoanBalance.TabIndex = 14
        Me.txtLoanBalance.Text = " "
        Me.txtLoanBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtVats
        '
        Me.TxtVats.BackColor = System.Drawing.Color.White
        Me.TxtVats.Enabled = False
        Me.TxtVats.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtVats.Location = New System.Drawing.Point(136, 87)
        Me.TxtVats.Name = "TxtVats"
        Me.TxtVats.Size = New System.Drawing.Size(103, 24)
        Me.TxtVats.TabIndex = 15
        Me.TxtVats.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TxtVats.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.Location = New System.Drawing.Point(10, 87)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(101, 18)
        Me.Label5.TabIndex = 261
        Me.Label5.Text = "ดอกเบี้ยค้างชำระ"
        Me.Label5.Visible = False
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label32.Location = New System.Drawing.Point(10, 11)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(121, 18)
        Me.Label32.TabIndex = 262
        Me.Label32.Text = "วันที่ชำระครั้งสุดท้าย"
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.dgvcoll)
        Me.Panel9.Controls.Add(Me.Label1)
        Me.Panel9.Controls.Add(Me.mskdebt)
        Me.Panel9.Controls.Add(Me.Label131)
        Me.Panel9.Controls.Add(Me.Label12)
        Me.Panel9.Controls.Add(Me.mskLetter)
        Me.Panel9.Controls.Add(Me.Label10)
        Me.Panel9.Controls.Add(Me.lblShow)
        Me.Panel9.Controls.Add(Me.MskNoticeDate)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel9.Location = New System.Drawing.Point(432, 0)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(355, 243)
        Me.Panel9.TabIndex = 2
        '
        'dgvcoll
        '
        Me.dgvcoll.AllowUserToAddRows = False
        Me.dgvcoll.AllowUserToDeleteRows = False
        Me.dgvcoll.BackgroundColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvcoll.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvcoll.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvcoll.ColumnHeadersVisible = False
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvcoll.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvcoll.Location = New System.Drawing.Point(5, 116)
        Me.dgvcoll.Margin = New System.Windows.Forms.Padding(2)
        Me.dgvcoll.Name = "dgvcoll"
        Me.dgvcoll.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvcoll.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvcoll.RowTemplate.Height = 24
        Me.dgvcoll.Size = New System.Drawing.Size(345, 105)
        Me.dgvcoll.TabIndex = 268
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 85)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(100, 18)
        Me.Label1.TabIndex = 263
        Me.Label1.Text = "เลขที่หลักประกัน"
        '
        'mskdebt
        '
        Me.mskdebt.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.mskdebt.Location = New System.Drawing.Point(165, 37)
        Me.mskdebt.Mask = "00/00/0000"
        Me.mskdebt.Name = "mskdebt"
        Me.mskdebt.Size = New System.Drawing.Size(85, 24)
        Me.mskdebt.TabIndex = 10
        '
        'Label131
        '
        Me.Label131.AutoSize = True
        Me.Label131.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label131.Location = New System.Drawing.Point(6, 59)
        Me.Label131.Name = "Label131"
        Me.Label131.Size = New System.Drawing.Size(113, 18)
        Me.Label131.TabIndex = 262
        Me.Label131.Text = "วันที่บอกเลิกสัญญา"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label12.Location = New System.Drawing.Point(6, 37)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(156, 18)
        Me.Label12.TabIndex = 267
        Me.Label12.Text = "วันที่แก้ไขหนี้ / แจ้งขนย้าย"
        '
        'mskLetter
        '
        Me.mskLetter.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.mskLetter.Location = New System.Drawing.Point(165, 14)
        Me.mskLetter.Mask = "00/00/0000"
        Me.mskLetter.Name = "mskLetter"
        Me.mskLetter.Size = New System.Drawing.Size(85, 24)
        Me.mskLetter.TabIndex = 9
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label10.Location = New System.Drawing.Point(6, 14)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(133, 18)
        Me.Label10.TabIndex = 265
        Me.Label10.Text = "วันที่ออกจดหมายเตือน"
        '
        'lblShow
        '
        Me.lblShow.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblShow.ForeColor = System.Drawing.Color.Black
        Me.lblShow.Image = CType(resources.GetObject("lblShow.Image"), System.Drawing.Image)
        Me.lblShow.Location = New System.Drawing.Point(112, 83)
        Me.lblShow.Name = "lblShow"
        Me.lblShow.Size = New System.Drawing.Size(21, 26)
        Me.lblShow.TabIndex = 8
        '
        'MskNoticeDate
        '
        Me.MskNoticeDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.MskNoticeDate.Location = New System.Drawing.Point(165, 60)
        Me.MskNoticeDate.Mask = "00/00/0000"
        Me.MskNoticeDate.Name = "MskNoticeDate"
        Me.MskNoticeDate.Size = New System.Drawing.Size(85, 24)
        Me.MskNoticeDate.TabIndex = 11
        '
        'Panel8
        '
        Me.Panel8.AutoScroll = True
        Me.Panel8.Controls.Add(Me.Label3)
        Me.Panel8.Controls.Add(Me.cboType)
        Me.Panel8.Controls.Add(Me.Label2)
        Me.Panel8.Controls.Add(Me.Label4)
        Me.Panel8.Controls.Add(Me.TxtConid)
        Me.Panel8.Controls.Add(Me.TxtLease)
        Me.Panel8.Controls.Add(Me.Label9)
        Me.Panel8.Controls.Add(Me.Label36)
        Me.Panel8.Controls.Add(Me.cboNextStatus)
        Me.Panel8.Controls.Add(Me.Label8)
        Me.Panel8.Controls.Add(Me.txtProcessedDate)
        Me.Panel8.Controls.Add(Me.Label119)
        Me.Panel8.Controls.Add(Me.cboResult)
        Me.Panel8.Controls.Add(Me.cboSteps)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel8.Location = New System.Drawing.Point(0, 0)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(432, 243)
        Me.Panel8.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 62)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(131, 18)
        Me.Label3.TabIndex = 263
        Me.Label3.Text = "ประเภทการดำเนินการ"
        '
        'cboType
        '
        Me.cboType.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboType.FormattingEnabled = True
        Me.cboType.Location = New System.Drawing.Point(144, 63)
        Me.cboType.Name = "cboType"
        Me.cboType.Size = New System.Drawing.Size(281, 26)
        Me.cboType.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 11)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 18)
        Me.Label2.TabIndex = 257
        Me.Label2.Text = "เลขที่สัญญา"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.Location = New System.Drawing.Point(12, 35)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(24, 18)
        Me.Label4.TabIndex = 258
        Me.Label4.Text = "ผู้กู้"
        '
        'TxtConid
        '
        Me.TxtConid.BackColor = System.Drawing.Color.White
        Me.TxtConid.Enabled = False
        Me.TxtConid.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtConid.Location = New System.Drawing.Point(144, 14)
        Me.TxtConid.Name = "TxtConid"
        Me.TxtConid.ReadOnly = True
        Me.TxtConid.Size = New System.Drawing.Size(103, 24)
        Me.TxtConid.TabIndex = 0
        '
        'TxtLease
        '
        Me.TxtLease.BackColor = System.Drawing.Color.White
        Me.TxtLease.Enabled = False
        Me.TxtLease.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.TxtLease.Location = New System.Drawing.Point(144, 38)
        Me.TxtLease.Name = "TxtLease"
        Me.TxtLease.ReadOnly = True
        Me.TxtLease.Size = New System.Drawing.Size(281, 24)
        Me.TxtLease.TabIndex = 1
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label9.Location = New System.Drawing.Point(12, 94)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(107, 18)
        Me.Label9.TabIndex = 259
        Me.Label9.Text = "ขั้นตอนดำเนินการ"
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label36.Location = New System.Drawing.Point(12, 150)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(82, 18)
        Me.Label36.TabIndex = 256
        Me.Label36.Text = "ขั้นตอนถัดไป"
        Me.Label36.Visible = False
        '
        'cboNextStatus
        '
        Me.cboNextStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboNextStatus.FormattingEnabled = True
        Me.cboNextStatus.Location = New System.Drawing.Point(144, 151)
        Me.cboNextStatus.Name = "cboNextStatus"
        Me.cboNextStatus.Size = New System.Drawing.Size(281, 26)
        Me.cboNextStatus.TabIndex = 5
        Me.cboNextStatus.Visible = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(12, 122)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(87, 18)
        Me.Label8.TabIndex = 261
        Me.Label8.Text = "ผลของขั้นตอน"
        Me.Label8.Visible = False
        '
        'txtProcessedDate
        '
        Me.txtProcessedDate.BackColor = System.Drawing.Color.White
        Me.txtProcessedDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtProcessedDate.Location = New System.Drawing.Point(144, 180)
        Me.txtProcessedDate.MaxLength = 50
        Me.txtProcessedDate.Name = "txtProcessedDate"
        Me.txtProcessedDate.Size = New System.Drawing.Size(281, 24)
        Me.txtProcessedDate.TabIndex = 6
        '
        'Label119
        '
        Me.Label119.AutoSize = True
        Me.Label119.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label119.Location = New System.Drawing.Point(12, 176)
        Me.Label119.Name = "Label119"
        Me.Label119.Size = New System.Drawing.Size(128, 18)
        Me.Label119.TabIndex = 260
        Me.Label119.Text = "ดำเนินการภายในวันที่"
        '
        'cboResult
        '
        Me.cboResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboResult.FormattingEnabled = True
        Me.cboResult.Items.AddRange(New Object() {"อยู่ระหว่างดำเนินการ", "จบขั้นตอน"})
        Me.cboResult.Location = New System.Drawing.Point(144, 123)
        Me.cboResult.Name = "cboResult"
        Me.cboResult.Size = New System.Drawing.Size(281, 26)
        Me.cboResult.TabIndex = 4
        Me.cboResult.Visible = False
        '
        'cboSteps
        '
        Me.cboSteps.Enabled = False
        Me.cboSteps.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cboSteps.FormattingEnabled = True
        Me.cboSteps.Location = New System.Drawing.Point(144, 93)
        Me.cboSteps.Name = "cboSteps"
        Me.cboSteps.Size = New System.Drawing.Size(281, 26)
        Me.cboSteps.TabIndex = 3
        '
        'PanelH3
        '
        Me.PanelH3.Controls.Add(Me.GroupBox1)
        Me.PanelH3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelH3.Location = New System.Drawing.Point(0, 277)
        Me.PanelH3.Name = "PanelH3"
        Me.PanelH3.Size = New System.Drawing.Size(1034, 300)
        Me.PanelH3.TabIndex = 6
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Tan
        Me.GroupBox1.Controls.Add(Me.PanelType)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1034, 300)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "รายละเอียดการขายหนี้"
        '
        'PanelType
        '
        Me.PanelType.AutoScroll = True
        Me.PanelType.Controls.Add(Me.PanelCourt)
        Me.PanelType.Controls.Add(Me.TableLayoutPanel2)
        Me.PanelType.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelType.Location = New System.Drawing.Point(3, 20)
        Me.PanelType.Name = "PanelType"
        Me.PanelType.Size = New System.Drawing.Size(1028, 277)
        Me.PanelType.TabIndex = 299
        '
        'PanelCourt
        '
        Me.PanelCourt.Controls.Add(Me.txtCourtJudgment)
        Me.PanelCourt.Controls.Add(Me.Label14)
        Me.PanelCourt.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelCourt.Location = New System.Drawing.Point(557, 0)
        Me.PanelCourt.Name = "PanelCourt"
        Me.PanelCourt.Size = New System.Drawing.Size(471, 277)
        Me.PanelCourt.TabIndex = 1
        '
        'txtCourtJudgment
        '
        Me.txtCourtJudgment.BackColor = System.Drawing.Color.White
        Me.txtCourtJudgment.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtCourtJudgment.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtCourtJudgment.Location = New System.Drawing.Point(0, 18)
        Me.txtCourtJudgment.Multiline = True
        Me.txtCourtJudgment.Name = "txtCourtJudgment"
        Me.txtCourtJudgment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtCourtJudgment.Size = New System.Drawing.Size(471, 259)
        Me.txtCourtJudgment.TabIndex = 23
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label14.Location = New System.Drawing.Point(0, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(92, 18)
        Me.Label14.TabIndex = 298
        Me.Label14.Text = "คำพิพากษาศาล"
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.AutoScroll = True
        Me.TableLayoutPanel2.ColumnCount = 2
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TableLayoutPanel2.Controls.Add(Me.dtpselldete, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.Label15, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.Label13, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.dtpTranDate, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.txtDebtorName, 1, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.txtTranferAmt, 1, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.txtTransferee, 1, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.txtTransferor, 1, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.Label19, 0, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.Label42, 0, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.Label16, 0, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.Label11, 0, 1)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 6
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(557, 277)
        Me.TableLayoutPanel2.TabIndex = 0
        '
        'dtpselldete
        '
        Me.dtpselldete.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.dtpselldete.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpselldete.Location = New System.Drawing.Point(153, 33)
        Me.dtpselldete.Name = "dtpselldete"
        Me.dtpselldete.Size = New System.Drawing.Size(136, 24)
        Me.dtpselldete.TabIndex = 18
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label15.Location = New System.Drawing.Point(3, 60)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(39, 18)
        Me.Label15.TabIndex = 291
        Me.Label15.Text = "ผู้โอน"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label13.Location = New System.Drawing.Point(3, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(90, 18)
        Me.Label13.TabIndex = 296
        Me.Label13.Text = "วันที่ทำรายการ"
        '
        'dtpTranDate
        '
        Me.dtpTranDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.dtpTranDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTranDate.Location = New System.Drawing.Point(153, 3)
        Me.dtpTranDate.Name = "dtpTranDate"
        Me.dtpTranDate.Size = New System.Drawing.Size(136, 24)
        Me.dtpTranDate.TabIndex = 17
        '
        'txtDebtorName
        '
        Me.txtDebtorName.BackColor = System.Drawing.Color.White
        Me.txtDebtorName.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtDebtorName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtDebtorName.Location = New System.Drawing.Point(153, 153)
        Me.txtDebtorName.Multiline = True
        Me.txtDebtorName.Name = "txtDebtorName"
        Me.txtDebtorName.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDebtorName.Size = New System.Drawing.Size(401, 121)
        Me.txtDebtorName.TabIndex = 22
        '
        'txtTranferAmt
        '
        Me.txtTranferAmt.BackColor = System.Drawing.Color.White
        Me.txtTranferAmt.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtTranferAmt.Location = New System.Drawing.Point(153, 123)
        Me.txtTranferAmt.MaxLength = 20
        Me.txtTranferAmt.Name = "txtTranferAmt"
        Me.txtTranferAmt.Size = New System.Drawing.Size(136, 24)
        Me.txtTranferAmt.TabIndex = 21
        Me.txtTranferAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtTransferee
        '
        Me.txtTransferee.BackColor = System.Drawing.Color.White
        Me.txtTransferee.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtTransferee.Location = New System.Drawing.Point(153, 93)
        Me.txtTransferee.MaxLength = 100
        Me.txtTransferee.Name = "txtTransferee"
        Me.txtTransferee.Size = New System.Drawing.Size(266, 24)
        Me.txtTransferee.TabIndex = 20
        '
        'txtTransferor
        '
        Me.txtTransferor.BackColor = System.Drawing.Color.White
        Me.txtTransferor.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtTransferor.Location = New System.Drawing.Point(153, 63)
        Me.txtTransferor.MaxLength = 100
        Me.txtTransferor.Name = "txtTransferor"
        Me.txtTransferor.Size = New System.Drawing.Size(266, 24)
        Me.txtTransferor.TabIndex = 19
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label19.Location = New System.Drawing.Point(3, 150)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(41, 18)
        Me.Label19.TabIndex = 294
        Me.Label19.Text = "ลูกหนี้"
        '
        'Label42
        '
        Me.Label42.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label42.Location = New System.Drawing.Point(3, 120)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(144, 23)
        Me.Label42.TabIndex = 287
        Me.Label42.Text = "ค่าตอบแทนการโอนสิทธิ"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label16.Location = New System.Drawing.Point(3, 90)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(55, 18)
        Me.Label16.TabIndex = 292
        Me.Label16.Text = "ผู้รับโอน"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label11.Location = New System.Drawing.Point(3, 30)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(73, 18)
        Me.Label11.TabIndex = 290
        Me.Label11.Text = "วันที่ขายหนี้"
        '
        'FrmSellDebt
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Tan
        Me.ClientSize = New System.Drawing.Size(1034, 577)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelH3)
        Me.Controls.Add(Me.PanelH1)
        Me.Controls.Add(Me.PanelHT)
        Me.Name = "FrmSellDebt"
        Me.PanelHT.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.PanelH1.ResumeLayout(False)
        Me.PanelHL.ResumeLayout(False)
        Me.PanelHL.PerformLayout()
        Me.Panel9.ResumeLayout(False)
        Me.Panel9.PerformLayout()
        CType(Me.dgvcoll, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel8.ResumeLayout(False)
        Me.Panel8.PerformLayout()
        Me.PanelH3.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.PanelType.ResumeLayout(False)
        Me.PanelCourt.ResumeLayout(False)
        Me.PanelCourt.PerformLayout()
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelHT As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents LblMenu As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents btnDel As Button
    Friend WithEvents btnOpen As Button
    Friend WithEvents btnUploadfile As Button
    Friend WithEvents btnExpense As Button
    Friend WithEvents btnclose As Button
    Friend WithEvents btnsave As Button
    Friend WithEvents PanelH1 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents TxtLastPay As TextBox
    Friend WithEvents txtdefaultInterest As TextBox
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
    Friend WithEvents Label12 As Label
    Friend WithEvents mskLetter As MaskedTextBox
    Friend WithEvents MskNoticeDate As MaskedTextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PanelHL As Panel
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
    Friend WithEvents PanelH3 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dtpTranDate As DateTimePicker
    Friend WithEvents Label13 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtPayBeforeContract As TextBox
    Friend WithEvents Label42 As Label
    Friend WithEvents txtTranferAmt As TextBox
    Friend WithEvents txtTransferee As TextBox
    Friend WithEvents Label38 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents txtTransferor As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents PanelType As Panel
    Friend WithEvents txtCourtJudgment As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents PanelCourt As Panel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents dgvcoll As DataGridView
    Friend WithEvents txtDebtorName As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents dtpselldete As DateTimePicker
    Friend WithEvents Label15 As Label
End Class
