<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFindLegal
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFindLegal))
        Me.lblInsureCo = New System.Windows.Forms.Label()
        Me.txtFind = New System.Windows.Forms.TextBox()
        Me.rdbDesc = New System.Windows.Forms.RadioButton()
        Me.rdbCode = New System.Windows.Forms.RadioButton()
        Me.dgvFind = New System.Windows.Forms.DataGridView()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rbConID = New System.Windows.Forms.RadioButton()
        Me.lblName = New System.Windows.Forms.Label()
        Me.btnSearch = New System.Windows.Forms.Button()
        CType(Me.dgvFind, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblInsureCo
        '
        Me.lblInsureCo.AutoSize = True
        Me.lblInsureCo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInsureCo.Location = New System.Drawing.Point(81, 27)
        Me.lblInsureCo.Name = "lblInsureCo"
        Me.lblInsureCo.Size = New System.Drawing.Size(89, 18)
        Me.lblInsureCo.TabIndex = 174
        Me.lblInsureCo.Text = "ค้นหา โดย -->"
        '
        'txtFind
        '
        Me.txtFind.BackColor = System.Drawing.Color.White
        Me.txtFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFind.Location = New System.Drawing.Point(183, 68)
        Me.txtFind.MaxLength = 50
        Me.txtFind.Name = "txtFind"
        Me.txtFind.Size = New System.Drawing.Size(281, 24)
        Me.txtFind.TabIndex = 173
        '
        'rdbDesc
        '
        Me.rdbDesc.AutoSize = True
        Me.rdbDesc.Checked = True
        Me.rdbDesc.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbDesc.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdbDesc.Location = New System.Drawing.Point(356, 15)
        Me.rdbDesc.Name = "rdbDesc"
        Me.rdbDesc.Size = New System.Drawing.Size(164, 23)
        Me.rdbDesc.TabIndex = 166
        Me.rdbDesc.TabStop = True
        Me.rdbDesc.Tag = "2"
        Me.rdbDesc.Text = "Cust Name / ชื่อลูกค้า"
        Me.rdbDesc.UseVisualStyleBackColor = True
        '
        'rdbCode
        '
        Me.rdbCode.AutoSize = True
        Me.rdbCode.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdbCode.Location = New System.Drawing.Point(182, 15)
        Me.rdbCode.Name = "rdbCode"
        Me.rdbCode.Size = New System.Drawing.Size(160, 23)
        Me.rdbCode.TabIndex = 165
        Me.rdbCode.Tag = "1"
        Me.rdbCode.Text = "CIF Code / รหัสลูกค้า"
        Me.rdbCode.UseVisualStyleBackColor = True
        '
        'dgvFind
        '
        Me.dgvFind.AllowUserToAddRows = False
        Me.dgvFind.AllowUserToDeleteRows = False
        Me.dgvFind.BackgroundColor = System.Drawing.Color.White
        Me.dgvFind.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvFind.Location = New System.Drawing.Point(15, 99)
        Me.dgvFind.Name = "dgvFind"
        Me.dgvFind.ReadOnly = True
        Me.dgvFind.Size = New System.Drawing.Size(789, 296)
        Me.dgvFind.TabIndex = 179
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdbDesc)
        Me.GroupBox1.Controls.Add(Me.rbConID)
        Me.GroupBox1.Controls.Add(Me.rdbCode)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(183, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(558, 50)
        Me.GroupBox1.TabIndex = 176
        Me.GroupBox1.TabStop = False
        '
        'rbConID
        '
        Me.rbConID.AutoSize = True
        Me.rbConID.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rbConID.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbConID.Location = New System.Drawing.Point(6, 15)
        Me.rbConID.Name = "rbConID"
        Me.rbConID.Size = New System.Drawing.Size(179, 23)
        Me.rbConID.TabIndex = 180
        Me.rbConID.Tag = "1"
        Me.rbConID.Text = "ContractID / เลขที่สัญญา"
        Me.rbConID.UseVisualStyleBackColor = True
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblName.Location = New System.Drawing.Point(83, 63)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(71, 18)
        Me.lblName.TabIndex = 175
        Me.lblName.Text = "กรอกข้อมูล"
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Image = CType(resources.GetObject("btnSearch.Image"), System.Drawing.Image)
        Me.btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSearch.Location = New System.Drawing.Point(466, 63)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 30)
        Me.btnSearch.TabIndex = 177
        Me.btnSearch.Text = "ค้นหา"
        Me.btnSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'FrmFindLegal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Tan
        Me.ClientSize = New System.Drawing.Size(816, 410)
        Me.Controls.Add(Me.lblInsureCo)
        Me.Controls.Add(Me.txtFind)
        Me.Controls.Add(Me.dgvFind)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblName)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmFindLegal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Find Legal"
        CType(Me.dgvFind, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblInsureCo As Label
    Friend WithEvents txtFind As TextBox
    Friend WithEvents rdbDesc As RadioButton
    Friend WithEvents rdbCode As RadioButton
    Friend WithEvents dgvFind As DataGridView
    Friend WithEvents btnSearch As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblName As Label
    Friend WithEvents rbConID As RadioButton
End Class
