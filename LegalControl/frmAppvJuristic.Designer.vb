<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAppvJuristic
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAppvJuristic))
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnTerminate = New System.Windows.Forms.Button()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.DgvView = New System.Windows.Forms.DataGridView()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnList = New System.Windows.Forms.Button()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.LabelHead = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.Label133 = New System.Windows.Forms.Label()
        Me.MaskFinish = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.rbSearchAll = New System.Windows.Forms.RadioButton()
        Me.rbSearchF = New System.Windows.Forms.RadioButton()
        Me.rbSearchW = New System.Windows.Forms.RadioButton()
        Me.pnJucontrol = New System.Windows.Forms.Panel()
        Me.btnSearchJu = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtConID = New System.Windows.Forms.TextBox()
        Me.btnXpnJu = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dgvJuControl = New System.Windows.Forms.DataGridView()
        Me.cAppID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cConID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cSendType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cCollNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cSentDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cSystemDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cFinishDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DgvView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.pnJucontrol.SuspendLayout()
        CType(Me.dgvJuControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExit.BackColor = System.Drawing.Color.LightGray
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnExit.Location = New System.Drawing.Point(11, 498)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(2)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(79, 24)
        Me.btnExit.TabIndex = 3
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnTerminate
        '
        Me.btnTerminate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnTerminate.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnTerminate.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnTerminate.Location = New System.Drawing.Point(11, 421)
        Me.btnTerminate.Margin = New System.Windows.Forms.Padding(2)
        Me.btnTerminate.Name = "btnTerminate"
        Me.btnTerminate.Size = New System.Drawing.Size(79, 24)
        Me.btnTerminate.TabIndex = 2
        Me.btnTerminate.Text = "Cancel"
        Me.btnTerminate.UseVisualStyleBackColor = False
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(128, 64)
        Me.txtID.Margin = New System.Windows.Forms.Padding(2)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(152, 20)
        Me.txtID.TabIndex = 5
        '
        'btnSearch
        '
        Me.btnSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(11, 458)
        Me.btnSearch.Margin = New System.Windows.Forms.Padding(2)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(79, 24)
        Me.btnSearch.TabIndex = 6
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lbltotal.ForeColor = System.Drawing.Color.Black
        Me.lbltotal.Location = New System.Drawing.Point(114, 173)
        Me.lbltotal.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(32, 20)
        Me.lbltotal.TabIndex = 97
        Me.lbltotal.Text = "ttr "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(34, 65)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(90, 15)
        Me.Label2.TabIndex = 98
        Me.Label2.Text = "Contract No :"
        '
        'DgvView
        '
        Me.DgvView.AllowUserToAddRows = False
        Me.DgvView.AllowUserToDeleteRows = False
        Me.DgvView.AllowUserToOrderColumns = True
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.DgvView.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.DgvView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DgvView.BackgroundColor = System.Drawing.SystemColors.InactiveCaption
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.DgvView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DgvView.DefaultCellStyle = DataGridViewCellStyle3
        Me.DgvView.Location = New System.Drawing.Point(112, 196)
        Me.DgvView.Name = "DgvView"
        Me.DgvView.ReadOnly = True
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvView.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.DgvView.Size = New System.Drawing.Size(1035, 337)
        Me.DgvView.TabIndex = 173
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.DarkSlateGray
        Me.Panel3.Controls.Add(Me.btnList)
        Me.Panel3.Controls.Add(Me.btnTerminate)
        Me.Panel3.Controls.Add(Me.btnExit)
        Me.Panel3.Controls.Add(Me.Panel4)
        Me.Panel3.Controls.Add(Me.PictureBox1)
        Me.Panel3.Controls.Add(Me.btnSearch)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(98, 573)
        Me.Panel3.TabIndex = 183
        '
        'btnList
        '
        Me.btnList.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnList.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnList.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnList.Location = New System.Drawing.Point(11, 382)
        Me.btnList.Margin = New System.Windows.Forms.Padding(2)
        Me.btnList.Name = "btnList"
        Me.btnList.Size = New System.Drawing.Size(79, 24)
        Me.btnList.TabIndex = 330
        Me.btnList.Text = "List"
        Me.btnList.UseVisualStyleBackColor = False
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 86)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(98, 1)
        Me.Panel4.TabIndex = 177
        '
        'PictureBox1
        '
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(98, 86)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 176
        Me.PictureBox1.TabStop = False
        '
        'LabelHead
        '
        Me.LabelHead.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelHead.BackColor = System.Drawing.Color.FromArgb(CType(CType(95, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(14, Byte), Integer))
        Me.LabelHead.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelHead.ForeColor = System.Drawing.Color.Transparent
        Me.LabelHead.Location = New System.Drawing.Point(89, 0)
        Me.LabelHead.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.LabelHead.Name = "LabelHead"
        Me.LabelHead.Size = New System.Drawing.Size(1386, 32)
        Me.LabelHead.TabIndex = 182
        Me.LabelHead.Text = "   บันทึกส่งคำขอ"
        Me.LabelHead.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel2.Location = New System.Drawing.Point(112, 538)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1317, 23)
        Me.Panel2.TabIndex = 332
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel5)
        Me.Panel1.Controls.Add(Me.rbSearchAll)
        Me.Panel1.Controls.Add(Me.rbSearchF)
        Me.Panel1.Controls.Add(Me.rbSearchW)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.txtID)
        Me.Panel1.Location = New System.Drawing.Point(112, 59)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1035, 104)
        Me.Panel1.TabIndex = 333
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.Yellow
        Me.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel5.Controls.Add(Me.btnUpdate)
        Me.Panel5.Controls.Add(Me.Label133)
        Me.Panel5.Controls.Add(Me.MaskFinish)
        Me.Panel5.Controls.Add(Me.Label1)
        Me.Panel5.Location = New System.Drawing.Point(683, 8)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(316, 90)
        Me.Panel5.TabIndex = 102
        '
        'btnUpdate
        '
        Me.btnUpdate.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnUpdate.BackColor = System.Drawing.Color.Chartreuse
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnUpdate.Location = New System.Drawing.Point(231, 7)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(74, 29)
        Me.btnUpdate.TabIndex = 279
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'Label133
        '
        Me.Label133.AutoSize = True
        Me.Label133.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label133.Location = New System.Drawing.Point(19, 53)
        Me.Label133.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label133.Name = "Label133"
        Me.Label133.Size = New System.Drawing.Size(128, 20)
        Me.Label133.TabIndex = 278
        Me.Label133.Text = "วันที่ทำนิติกรรมครบ"
        '
        'MaskFinish
        '
        Me.MaskFinish.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.MaskFinish.Location = New System.Drawing.Point(152, 53)
        Me.MaskFinish.Name = "MaskFinish"
        Me.MaskFinish.Size = New System.Drawing.Size(155, 21)
        Me.MaskFinish.TabIndex = 277
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(12, 10)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(165, 20)
        Me.Label1.TabIndex = 99
        Me.Label1.Text = "Update Finish Date"
        '
        'rbSearchAll
        '
        Me.rbSearchAll.AutoSize = True
        Me.rbSearchAll.Checked = True
        Me.rbSearchAll.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold)
        Me.rbSearchAll.Location = New System.Drawing.Point(334, 63)
        Me.rbSearchAll.Name = "rbSearchAll"
        Me.rbSearchAll.Size = New System.Drawing.Size(94, 19)
        Me.rbSearchAll.TabIndex = 101
        Me.rbSearchAll.TabStop = True
        Me.rbSearchAll.Text = "ค้นหาทั้งหมด"
        Me.rbSearchAll.UseVisualStyleBackColor = True
        '
        'rbSearchF
        '
        Me.rbSearchF.AutoSize = True
        Me.rbSearchF.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold)
        Me.rbSearchF.Location = New System.Drawing.Point(570, 63)
        Me.rbSearchF.Name = "rbSearchF"
        Me.rbSearchF.Size = New System.Drawing.Size(95, 19)
        Me.rbSearchF.TabIndex = 100
        Me.rbSearchF.TabStop = True
        Me.rbSearchF.Text = "นิติกรรมครบ"
        Me.rbSearchF.UseVisualStyleBackColor = True
        '
        'rbSearchW
        '
        Me.rbSearchW.AutoSize = True
        Me.rbSearchW.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold)
        Me.rbSearchW.Location = New System.Drawing.Point(450, 63)
        Me.rbSearchW.Name = "rbSearchW"
        Me.rbSearchW.Size = New System.Drawing.Size(98, 19)
        Me.rbSearchW.TabIndex = 99
        Me.rbSearchW.TabStop = True
        Me.rbSearchW.Text = "รอดำเนินการ"
        Me.rbSearchW.UseVisualStyleBackColor = True
        '
        'pnJucontrol
        '
        Me.pnJucontrol.BackColor = System.Drawing.Color.LemonChiffon
        Me.pnJucontrol.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnJucontrol.Controls.Add(Me.btnSearchJu)
        Me.pnJucontrol.Controls.Add(Me.Label5)
        Me.pnJucontrol.Controls.Add(Me.txtConID)
        Me.pnJucontrol.Controls.Add(Me.btnXpnJu)
        Me.pnJucontrol.Controls.Add(Me.Label3)
        Me.pnJucontrol.Controls.Add(Me.dgvJuControl)
        Me.pnJucontrol.Location = New System.Drawing.Point(151, 168)
        Me.pnJucontrol.Name = "pnJucontrol"
        Me.pnJucontrol.Size = New System.Drawing.Size(951, 389)
        Me.pnJucontrol.TabIndex = 334
        Me.pnJucontrol.Visible = False
        '
        'btnSearchJu
        '
        Me.btnSearchJu.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSearchJu.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSearchJu.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnSearchJu.Location = New System.Drawing.Point(355, 45)
        Me.btnSearchJu.Margin = New System.Windows.Forms.Padding(2)
        Me.btnSearchJu.Name = "btnSearchJu"
        Me.btnSearchJu.Size = New System.Drawing.Size(79, 26)
        Me.btnSearchJu.TabIndex = 102
        Me.btnSearchJu.Text = "Search"
        Me.btnSearchJu.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.Location = New System.Drawing.Point(56, 51)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(126, 15)
        Me.Label5.TabIndex = 101
        Me.Label5.Text = "Search By ConID : "
        '
        'txtConID
        '
        Me.txtConID.Location = New System.Drawing.Point(187, 50)
        Me.txtConID.Margin = New System.Windows.Forms.Padding(2)
        Me.txtConID.Name = "txtConID"
        Me.txtConID.Size = New System.Drawing.Size(152, 20)
        Me.txtConID.TabIndex = 100
        '
        'btnXpnJu
        '
        Me.btnXpnJu.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnXpnJu.BackColor = System.Drawing.Color.White
        Me.btnXpnJu.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnXpnJu.Location = New System.Drawing.Point(818, 11)
        Me.btnXpnJu.Margin = New System.Windows.Forms.Padding(2)
        Me.btnXpnJu.Name = "btnXpnJu"
        Me.btnXpnJu.Size = New System.Drawing.Size(84, 31)
        Me.btnXpnJu.TabIndex = 99
        Me.btnXpnJu.Text = "Exit"
        Me.btnXpnJu.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(378, 14)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(173, 20)
        Me.Label3.TabIndex = 98
        Me.Label3.Text = "Juristic Control Data"
        '
        'dgvJuControl
        '
        Me.dgvJuControl.AllowUserToAddRows = False
        Me.dgvJuControl.AllowUserToDeleteRows = False
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvJuControl.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgvJuControl.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvJuControl.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cAppID, Me.cConID, Me.cSendType, Me.cCollNo, Me.cSentDate, Me.cStatus, Me.cSystemDate, Me.cFinishDate})
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvJuControl.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgvJuControl.Location = New System.Drawing.Point(56, 78)
        Me.dgvJuControl.Name = "dgvJuControl"
        Me.dgvJuControl.ReadOnly = True
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvJuControl.RowHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.dgvJuControl.Size = New System.Drawing.Size(846, 289)
        Me.dgvJuControl.TabIndex = 0
        '
        'cAppID
        '
        Me.cAppID.HeaderText = "AppID"
        Me.cAppID.Name = "cAppID"
        Me.cAppID.ReadOnly = True
        '
        'cConID
        '
        Me.cConID.HeaderText = "ConID"
        Me.cConID.Name = "cConID"
        Me.cConID.ReadOnly = True
        '
        'cSendType
        '
        Me.cSendType.HeaderText = "SendType"
        Me.cSendType.Name = "cSendType"
        Me.cSendType.ReadOnly = True
        '
        'cCollNo
        '
        Me.cCollNo.HeaderText = "CollNo"
        Me.cCollNo.Name = "cCollNo"
        Me.cCollNo.ReadOnly = True
        '
        'cSentDate
        '
        Me.cSentDate.HeaderText = "SentDate"
        Me.cSentDate.Name = "cSentDate"
        Me.cSentDate.ReadOnly = True
        '
        'cStatus
        '
        Me.cStatus.HeaderText = "Status"
        Me.cStatus.Name = "cStatus"
        Me.cStatus.ReadOnly = True
        '
        'cSystemDate
        '
        Me.cSystemDate.HeaderText = "SystemDate"
        Me.cSystemDate.Name = "cSystemDate"
        Me.cSystemDate.ReadOnly = True
        '
        'cFinishDate
        '
        Me.cFinishDate.HeaderText = "FinishDate"
        Me.cFinishDate.Name = "cFinishDate"
        Me.cFinishDate.ReadOnly = True
        '
        'frmAppvJuristic
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Azure
        Me.ClientSize = New System.Drawing.Size(1202, 573)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.LabelHead)
        Me.Controls.Add(Me.lbltotal)
        Me.Controls.Add(Me.pnJucontrol)
        Me.Controls.Add(Me.DgvView)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frmAppvJuristic"
        Me.Text = " ISP Loan System"
        Me.TransparencyKey = System.Drawing.Color.White
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DgvView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.pnJucontrol.ResumeLayout(False)
        Me.pnJucontrol.PerformLayout()
        CType(Me.dgvJuControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnTerminate As System.Windows.Forms.Button
    Friend WithEvents txtID As System.Windows.Forms.TextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents lbltotal As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents DgvView As DataGridView
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents LabelHead As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnList As Button
    Friend WithEvents pnJucontrol As Panel
    Friend WithEvents btnXpnJu As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents dgvJuControl As DataGridView
    Friend WithEvents btnSearchJu As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents txtConID As TextBox
    Friend WithEvents cAppID As DataGridViewTextBoxColumn
    Friend WithEvents cConID As DataGridViewTextBoxColumn
    Friend WithEvents cSendType As DataGridViewTextBoxColumn
    Friend WithEvents cCollNo As DataGridViewTextBoxColumn
    Friend WithEvents cSentDate As DataGridViewTextBoxColumn
    Friend WithEvents cStatus As DataGridViewTextBoxColumn
    Friend WithEvents cSystemDate As DataGridViewTextBoxColumn
    Friend WithEvents cFinishDate As DataGridViewTextBoxColumn
    Friend WithEvents rbSearchAll As RadioButton
    Friend WithEvents rbSearchF As RadioButton
    Friend WithEvents rbSearchW As RadioButton
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnUpdate As Button
    Friend WithEvents Label133 As Label
    Friend WithEvents MaskFinish As DateTimePicker
End Class
