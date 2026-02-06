<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAttention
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAttention))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtLastPayDay = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.TextMode = New System.Windows.Forms.TextBox()
        Me.cboFrom = New System.Windows.Forms.TextBox()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.txtConId = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtsep = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.txtLoanBalance = New System.Windows.Forms.TextBox()
        Me.TextSeq = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.MskNextDate = New System.Windows.Forms.MaskedTextBox()
        Me.cboIDLoan = New System.Windows.Forms.ComboBox()
        Me.CboPlace = New System.Windows.Forms.ComboBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtLoanAmount = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtCIFName = New System.Windows.Forms.TextBox()
        Me.txtAppId = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Maskdate = New System.Windows.Forms.MaskedTextBox()
        Me.lblCont = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Buttonnew = New System.Windows.Forms.Button()
        Me.Buttonsave = New System.Windows.Forms.Button()
        Me.Buttondelect = New System.Windows.Forms.Button()
        Me.Buttonclose = New System.Windows.Forms.Button()
        Me.txtfollow = New System.Windows.Forms.TextBox()
        Me.txtdetail = New System.Windows.Forms.TextBox()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ColumnHeader8 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader5 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader6 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader7 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.lblMenu = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Beige
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.txtLastPayDay)
        Me.Panel1.Controls.Add(Me.Label21)
        Me.Panel1.Controls.Add(Me.TextMode)
        Me.Panel1.Controls.Add(Me.cboFrom)
        Me.Panel1.Controls.Add(Me.Button3)
        Me.Panel1.Controls.Add(Me.txtConId)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.txtsep)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label22)
        Me.Panel1.Controls.Add(Me.txtLoanBalance)
        Me.Panel1.Controls.Add(Me.TextSeq)
        Me.Panel1.Controls.Add(Me.Label18)
        Me.Panel1.Controls.Add(Me.MskNextDate)
        Me.Panel1.Controls.Add(Me.cboIDLoan)
        Me.Panel1.Controls.Add(Me.CboPlace)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.txtLoanAmount)
        Me.Panel1.Controls.Add(Me.Label14)
        Me.Panel1.Controls.Add(Me.txtCIFName)
        Me.Panel1.Controls.Add(Me.txtAppId)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.Label20)
        Me.Panel1.Controls.Add(Me.Maskdate)
        Me.Panel1.Controls.Add(Me.lblCont)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1204, 199)
        Me.Panel1.TabIndex = 156
        '
        'txtLastPayDay
        '
        Me.txtLastPayDay.BackColor = System.Drawing.SystemColors.Window
        Me.txtLastPayDay.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.txtLastPayDay.Location = New System.Drawing.Point(874, 110)
        Me.txtLastPayDay.Name = "txtLastPayDay"
        Me.txtLastPayDay.ReadOnly = True
        Me.txtLastPayDay.Size = New System.Drawing.Size(137, 22)
        Me.txtLastPayDay.TabIndex = 281
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label21.Location = New System.Drawing.Point(774, 114)
        Me.Label21.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(95, 26)
        Me.Label21.TabIndex = 280
        Me.Label21.Text = "ชำระครั้งสุดทาย"
        '
        'TextMode
        '
        Me.TextMode.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.TextMode.Location = New System.Drawing.Point(1124, 47)
        Me.TextMode.Name = "TextMode"
        Me.TextMode.Size = New System.Drawing.Size(58, 22)
        Me.TextMode.TabIndex = 276
        '
        'cboFrom
        '
        Me.cboFrom.BackColor = System.Drawing.SystemColors.Window
        Me.cboFrom.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.cboFrom.Location = New System.Drawing.Point(365, 81)
        Me.cboFrom.Name = "cboFrom"
        Me.cboFrom.ReadOnly = True
        Me.cboFrom.Size = New System.Drawing.Size(386, 22)
        Me.cboFrom.TabIndex = 279
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.SystemColors.Window
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Button3.Location = New System.Drawing.Point(203, 107)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(50, 24)
        Me.Button3.TabIndex = 277
        Me.Button3.Text = "Add"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'txtConId
        '
        Me.txtConId.BackColor = System.Drawing.SystemColors.Window
        Me.txtConId.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.txtConId.Location = New System.Drawing.Point(874, 26)
        Me.txtConId.Name = "txtConId"
        Me.txtConId.ReadOnly = True
        Me.txtConId.Size = New System.Drawing.Size(137, 22)
        Me.txtConId.TabIndex = 189
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label12.Location = New System.Drawing.Point(794, 26)
        Me.Label12.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(76, 26)
        Me.Label12.TabIndex = 175
        Me.Label12.Text = "เลขที่สัญญา"
        '
        'txtsep
        '
        Me.txtsep.BackColor = System.Drawing.SystemColors.Window
        Me.txtsep.Location = New System.Drawing.Point(1093, 20)
        Me.txtsep.Name = "txtsep"
        Me.txtsep.Size = New System.Drawing.Size(89, 22)
        Me.txtsep.TabIndex = 195
        Me.txtsep.Visible = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label8.Location = New System.Drawing.Point(777, 84)
        Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(93, 26)
        Me.Label8.TabIndex = 179
        Me.Label8.Text = "เงินคงค่าที่เหลือ"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label22.Location = New System.Drawing.Point(81, 76)
        Me.Label22.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(50, 26)
        Me.Label22.TabIndex = 275
        Me.Label22.Text = "ลำดับที่"
        '
        'txtLoanBalance
        '
        Me.txtLoanBalance.BackColor = System.Drawing.SystemColors.Window
        Me.txtLoanBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.txtLoanBalance.Location = New System.Drawing.Point(874, 82)
        Me.txtLoanBalance.Name = "txtLoanBalance"
        Me.txtLoanBalance.ReadOnly = True
        Me.txtLoanBalance.Size = New System.Drawing.Size(137, 22)
        Me.txtLoanBalance.TabIndex = 190
        '
        'TextSeq
        '
        Me.TextSeq.BackColor = System.Drawing.SystemColors.Window
        Me.TextSeq.Location = New System.Drawing.Point(153, 81)
        Me.TextSeq.Name = "TextSeq"
        Me.TextSeq.Size = New System.Drawing.Size(44, 22)
        Me.TextSeq.TabIndex = 274
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label18.Location = New System.Drawing.Point(281, 105)
        Me.Label18.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(77, 26)
        Me.Label18.TabIndex = 271
        Me.Label18.Text = "วันที่นัดชำระ"
        '
        'MskNextDate
        '
        Me.MskNextDate.BackColor = System.Drawing.SystemColors.Window
        Me.MskNextDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.MskNextDate.Location = New System.Drawing.Point(365, 109)
        Me.MskNextDate.Mask = "00/00/0000"
        Me.MskNextDate.Name = "MskNextDate"
        Me.MskNextDate.Size = New System.Drawing.Size(100, 22)
        Me.MskNextDate.TabIndex = 270
        '
        'cboIDLoan
        '
        Me.cboIDLoan.BackColor = System.Drawing.SystemColors.Window
        Me.cboIDLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboIDLoan.FormattingEnabled = True
        Me.cboIDLoan.Location = New System.Drawing.Point(366, 52)
        Me.cboIDLoan.Margin = New System.Windows.Forms.Padding(2)
        Me.cboIDLoan.Name = "cboIDLoan"
        Me.cboIDLoan.Size = New System.Drawing.Size(385, 24)
        Me.cboIDLoan.TabIndex = 269
        '
        'CboPlace
        '
        Me.CboPlace.BackColor = System.Drawing.SystemColors.Window
        Me.CboPlace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CboPlace.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CboPlace.FormattingEnabled = True
        Me.CboPlace.Items.AddRange(New Object() {"", "ที่บ้าน", "ที่ทำงาน", "อื่น ๆ"})
        Me.CboPlace.Location = New System.Drawing.Point(366, 137)
        Me.CboPlace.Margin = New System.Windows.Forms.Padding(2)
        Me.CboPlace.Name = "CboPlace"
        Me.CboPlace.Size = New System.Drawing.Size(169, 24)
        Me.CboPlace.TabIndex = 268
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label17.Location = New System.Drawing.Point(274, 132)
        Me.Label17.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(87, 26)
        Me.Label17.TabIndex = 204
        Me.Label17.Text = "สถานที่ติดตาม"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label16.Location = New System.Drawing.Point(290, 78)
        Me.Label16.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(70, 26)
        Me.Label16.TabIndex = 203
        Me.Label16.Text = "ติดตามจาก"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label15.Location = New System.Drawing.Point(287, 52)
        Me.Label15.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(73, 26)
        Me.Label15.TabIndex = 202
        Me.Label15.Text = "ชื่อผู้ติดตาม"
        '
        'txtLoanAmount
        '
        Me.txtLoanAmount.BackColor = System.Drawing.SystemColors.Window
        Me.txtLoanAmount.Location = New System.Drawing.Point(874, 54)
        Me.txtLoanAmount.Name = "txtLoanAmount"
        Me.txtLoanAmount.ReadOnly = True
        Me.txtLoanAmount.Size = New System.Drawing.Size(137, 22)
        Me.txtLoanAmount.TabIndex = 197
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label14.Location = New System.Drawing.Point(796, 57)
        Me.Label14.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(73, 26)
        Me.Label14.TabIndex = 196
        Me.Label14.Text = "จำนวนเงินกู้"
        '
        'txtCIFName
        '
        Me.txtCIFName.BackColor = System.Drawing.SystemColors.Window
        Me.txtCIFName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.txtCIFName.Location = New System.Drawing.Point(365, 26)
        Me.txtCIFName.MaxLength = 100
        Me.txtCIFName.Name = "txtCIFName"
        Me.txtCIFName.ReadOnly = True
        Me.txtCIFName.Size = New System.Drawing.Size(386, 22)
        Me.txtCIFName.TabIndex = 191
        '
        'txtAppId
        '
        Me.txtAppId.Location = New System.Drawing.Point(153, 26)
        Me.txtAppId.MaxLength = 10
        Me.txtAppId.Name = "txtAppId"
        Me.txtAppId.Size = New System.Drawing.Size(100, 22)
        Me.txtAppId.TabIndex = 1
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label11.Location = New System.Drawing.Point(285, 22)
        Me.Label11.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(76, 26)
        Me.Label11.TabIndex = 174
        Me.Label11.Text = "ชื่อ-นามสกุล"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label20.Location = New System.Drawing.Point(93, 50)
        Me.Label20.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(35, 26)
        Me.Label20.TabIndex = 152
        Me.Label20.Text = "วันที่"
        '
        'Maskdate
        '
        Me.Maskdate.BackColor = System.Drawing.SystemColors.Window
        Me.Maskdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Maskdate.Location = New System.Drawing.Point(153, 53)
        Me.Maskdate.Mask = "00/00/0000"
        Me.Maskdate.Name = "Maskdate"
        Me.Maskdate.Size = New System.Drawing.Size(100, 22)
        Me.Maskdate.TabIndex = 151
        '
        'lblCont
        '
        Me.lblCont.AutoSize = True
        Me.lblCont.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblCont.Location = New System.Drawing.Point(60, 26)
        Me.lblCont.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCont.Name = "lblCont"
        Me.lblCont.Size = New System.Drawing.Size(76, 26)
        Me.lblCont.TabIndex = 150
        Me.lblCont.Text = "เลขที่สัญญา"
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.LightGray
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Button4.Location = New System.Drawing.Point(9, 0)
        Me.Button4.Margin = New System.Windows.Forms.Padding(4)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(128, 30)
        Me.Button4.TabIndex = 277
        Me.Button4.Text = "Contract Details"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Buttonnew
        '
        Me.Buttonnew.BackColor = System.Drawing.Color.LightGray
        Me.Buttonnew.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Buttonnew.Image = CType(resources.GetObject("Buttonnew.Image"), System.Drawing.Image)
        Me.Buttonnew.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Buttonnew.Location = New System.Drawing.Point(139, 0)
        Me.Buttonnew.Name = "Buttonnew"
        Me.Buttonnew.Size = New System.Drawing.Size(80, 30)
        Me.Buttonnew.TabIndex = 198
        Me.Buttonnew.Text = "Clear"
        Me.Buttonnew.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Buttonnew.UseVisualStyleBackColor = False
        '
        'Buttonsave
        '
        Me.Buttonsave.BackColor = System.Drawing.Color.LightGray
        Me.Buttonsave.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Buttonsave.Image = CType(resources.GetObject("Buttonsave.Image"), System.Drawing.Image)
        Me.Buttonsave.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Buttonsave.Location = New System.Drawing.Point(220, 0)
        Me.Buttonsave.Name = "Buttonsave"
        Me.Buttonsave.Size = New System.Drawing.Size(80, 30)
        Me.Buttonsave.TabIndex = 199
        Me.Buttonsave.Text = "Save"
        Me.Buttonsave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Buttonsave.UseVisualStyleBackColor = False
        '
        'Buttondelect
        '
        Me.Buttondelect.BackColor = System.Drawing.Color.LightGray
        Me.Buttondelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Buttondelect.Image = CType(resources.GetObject("Buttondelect.Image"), System.Drawing.Image)
        Me.Buttondelect.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Buttondelect.Location = New System.Drawing.Point(301, 0)
        Me.Buttondelect.Name = "Buttondelect"
        Me.Buttondelect.Size = New System.Drawing.Size(80, 30)
        Me.Buttondelect.TabIndex = 200
        Me.Buttondelect.Text = "Delete"
        Me.Buttondelect.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Buttondelect.UseVisualStyleBackColor = False
        '
        'Buttonclose
        '
        Me.Buttonclose.BackColor = System.Drawing.Color.LightGray
        Me.Buttonclose.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Buttonclose.Image = CType(resources.GetObject("Buttonclose.Image"), System.Drawing.Image)
        Me.Buttonclose.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Buttonclose.Location = New System.Drawing.Point(382, 0)
        Me.Buttonclose.Name = "Buttonclose"
        Me.Buttonclose.Size = New System.Drawing.Size(72, 30)
        Me.Buttonclose.TabIndex = 201
        Me.Buttonclose.Text = "Exit"
        Me.Buttonclose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Buttonclose.UseVisualStyleBackColor = False
        '
        'txtfollow
        '
        Me.txtfollow.AcceptsReturn = True
        Me.txtfollow.Location = New System.Drawing.Point(605, 27)
        Me.txtfollow.MaxLength = 500
        Me.txtfollow.Multiline = True
        Me.txtfollow.Name = "txtfollow"
        Me.txtfollow.Size = New System.Drawing.Size(585, 199)
        Me.txtfollow.TabIndex = 194
        '
        'txtdetail
        '
        Me.txtdetail.AcceptsReturn = True
        Me.txtdetail.Location = New System.Drawing.Point(3, 27)
        Me.txtdetail.MaxLength = 500
        Me.txtdetail.Multiline = True
        Me.txtdetail.Name = "txtdetail"
        Me.txtdetail.Size = New System.Drawing.Size(596, 199)
        Me.txtdetail.TabIndex = 193
        '
        'ListView1
        '
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader8, Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader5, Me.ColumnHeader6, Me.ColumnHeader7})
        Me.ListView1.GridLines = True
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(8, 3)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(1189, 164)
        Me.ListView1.TabIndex = 162
        Me.ListView1.UseCompatibleStateImageBehavior = False
        '
        'ColumnHeader8
        '
        Me.ColumnHeader8.Text = ""
        Me.ColumnHeader8.Width = 9
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "ConID"
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "วันที่"
        Me.ColumnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ColumnHeader2.Width = 84
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "ชื่อ-นามสกุล"
        Me.ColumnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ColumnHeader3.Width = 98
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "ทะเบียนรถยนต์"
        Me.ColumnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ColumnHeader4.Width = 99
        '
        'ColumnHeader5
        '
        Me.ColumnHeader5.Text = "ยี่ห้อรถยนต์"
        Me.ColumnHeader5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ColumnHeader5.Width = 106
        '
        'ColumnHeader6
        '
        Me.ColumnHeader6.Text = "รายละเอียด"
        Me.ColumnHeader6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ColumnHeader6.Width = 80
        '
        'ColumnHeader7
        '
        Me.ColumnHeader7.Text = "การติดตาม"
        Me.ColumnHeader7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ColumnHeader7.Width = 339
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label10.Location = New System.Drawing.Point(2, 0)
        Me.Label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(128, 24)
        Me.Label10.TabIndex = 172
        Me.Label10.Text = "รายละเอียดการติดตาม"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("TH SarabunPSK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label13.Location = New System.Drawing.Point(604, 0)
        Me.Label13.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(85, 24)
        Me.Label13.TabIndex = 170
        Me.Label13.Text = "ผลการติดตาม"
        '
        'lblMenu
        '
        Me.lblMenu.BackColor = System.Drawing.Color.Transparent
        Me.lblMenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblMenu.Font = New System.Drawing.Font("Cambria", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMenu.ForeColor = System.Drawing.Color.White
        Me.lblMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblMenu.Location = New System.Drawing.Point(0, 0)
        Me.lblMenu.Name = "lblMenu"
        Me.lblMenu.Size = New System.Drawing.Size(226, 31)
        Me.lblMenu.TabIndex = 163
        Me.lblMenu.Text = "   Attention (ติดตามหนี้)"
        Me.lblMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel4)
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1204, 31)
        Me.Panel2.TabIndex = 278
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.Buttonclose)
        Me.Panel4.Controls.Add(Me.Button4)
        Me.Panel4.Controls.Add(Me.Buttondelect)
        Me.Panel4.Controls.Add(Me.Buttonsave)
        Me.Panel4.Controls.Add(Me.Buttonnew)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel4.Location = New System.Drawing.Point(743, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(461, 31)
        Me.Panel4.TabIndex = 280
        '
        'Panel3
        '
        Me.Panel3.BackgroundImage = CType(resources.GetObject("Panel3.BackgroundImage"), System.Drawing.Image)
        Me.Panel3.Controls.Add(Me.lblMenu)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(752, 31)
        Me.Panel3.TabIndex = 279
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.Panel1)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel5.Location = New System.Drawing.Point(0, 31)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(1204, 199)
        Me.Panel5.TabIndex = 279
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.ListView1)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel6.Location = New System.Drawing.Point(0, 465)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(1204, 183)
        Me.Panel6.TabIndex = 280
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.Label13, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label10, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.txtdetail, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.txtfollow, 1, 1)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 230)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.40892!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 89.59108!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1204, 235)
        Me.TableLayoutPanel1.TabIndex = 281
        '
        'frmAttention
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Tan
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(1204, 648)
        Me.ControlBox = False
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.Panel6)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Panel2)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.HelpButton = True
        Me.Name = "frmAttention"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " "
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents cboTypeID As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtID As System.Windows.Forms.TextBox
    Friend WithEvents btnNew As System.Windows.Forms.Button
    Friend WithEvents btnList As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnDel As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents lvData As System.Windows.Forms.ListView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCardID As System.Windows.Forms.TextBox
    Friend WithEvents txtPass As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cboLevel As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents rdbActive As System.Windows.Forms.RadioButton
    Friend WithEvents rdbInActive As System.Windows.Forms.RadioButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Maskdate As System.Windows.Forms.MaskedTextBox
    Friend WithEvents lblCont As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtAppId As System.Windows.Forms.TextBox
    Friend WithEvents txtConId As System.Windows.Forms.TextBox
    Friend WithEvents txtLoanBalance As System.Windows.Forms.TextBox
    Friend WithEvents txtCIFName As System.Windows.Forms.TextBox
    Friend WithEvents txtdetail As System.Windows.Forms.TextBox
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader2 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader3 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader4 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader5 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader6 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader7 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader8 As System.Windows.Forms.ColumnHeader
    Friend WithEvents txtsep As System.Windows.Forms.TextBox
    Friend WithEvents lblMenu As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtLoanAmount As System.Windows.Forms.TextBox
    Friend WithEvents txtfollow As System.Windows.Forms.TextBox
    Friend WithEvents Buttonclose As System.Windows.Forms.Button
    Friend WithEvents Buttondelect As System.Windows.Forms.Button
    Friend WithEvents Buttonsave As System.Windows.Forms.Button
    Friend WithEvents Buttonnew As System.Windows.Forms.Button
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents CboPlace As System.Windows.Forms.ComboBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents MskNextDate As System.Windows.Forms.MaskedTextBox
    Friend WithEvents cboIDLoan As System.Windows.Forms.ComboBox
    Friend WithEvents TextSeq As System.Windows.Forms.TextBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents TextMode As System.Windows.Forms.TextBox
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents txtLastPayDay As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents cboFrom As System.Windows.Forms.TextBox
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
End Class
