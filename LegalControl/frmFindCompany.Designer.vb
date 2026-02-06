<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFindCompany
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
        Me.dgvFind = New System.Windows.Forms.DataGridView()
        Me.txtFind = New System.Windows.Forms.TextBox()
        Me.lblInsureCo = New System.Windows.Forms.Label()
        Me.rdbAccNo = New System.Windows.Forms.RadioButton()
        Me.rdbSeq = New System.Windows.Forms.RadioButton()
        Me.lblName = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rdbAccBranch = New System.Windows.Forms.RadioButton()
        Me.btnSearch = New System.Windows.Forms.Button()
        CType(Me.dgvFind, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvFind
        '
        Me.dgvFind.AllowUserToAddRows = False
        Me.dgvFind.AllowUserToDeleteRows = False
        Me.dgvFind.AllowUserToOrderColumns = True
        Me.dgvFind.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvFind.BackgroundColor = System.Drawing.Color.White
        Me.dgvFind.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvFind.Location = New System.Drawing.Point(15, 95)
        Me.dgvFind.Name = "dgvFind"
        Me.dgvFind.ReadOnly = True
        Me.dgvFind.Size = New System.Drawing.Size(467, 293)
        Me.dgvFind.TabIndex = 160
        '
        'txtFind
        '
        Me.txtFind.BackColor = System.Drawing.Color.White
        Me.txtFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtFind.Location = New System.Drawing.Point(120, 64)
        Me.txtFind.MaxLength = 50
        Me.txtFind.Name = "txtFind"
        Me.txtFind.Size = New System.Drawing.Size(266, 22)
        Me.txtFind.TabIndex = 161
        '
        'lblInsureCo
        '
        Me.lblInsureCo.AutoSize = True
        Me.lblInsureCo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblInsureCo.Location = New System.Drawing.Point(12, 28)
        Me.lblInsureCo.Name = "lblInsureCo"
        Me.lblInsureCo.Size = New System.Drawing.Size(93, 15)
        Me.lblInsureCo.TabIndex = 163
        Me.lblInsureCo.Text = "Search By -->"
        '
        'rdbAccNo
        '
        Me.rdbAccNo.AutoSize = True
        Me.rdbAccNo.Checked = True
        Me.rdbAccNo.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbAccNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.rdbAccNo.Location = New System.Drawing.Point(118, 16)
        Me.rdbAccNo.Name = "rdbAccNo"
        Me.rdbAccNo.Size = New System.Drawing.Size(102, 18)
        Me.rdbAccNo.TabIndex = 166
        Me.rdbAccNo.TabStop = True
        Me.rdbAccNo.Tag = "2"
        Me.rdbAccNo.Text = "Account No."
        Me.rdbAccNo.UseVisualStyleBackColor = True
        '
        'rdbSeq
        '
        Me.rdbSeq.AutoSize = True
        Me.rdbSeq.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbSeq.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.rdbSeq.Location = New System.Drawing.Point(18, 16)
        Me.rdbSeq.Name = "rdbSeq"
        Me.rdbSeq.Size = New System.Drawing.Size(73, 18)
        Me.rdbSeq.TabIndex = 165
        Me.rdbSeq.Tag = "1"
        Me.rdbSeq.Text = "Seq No"
        Me.rdbSeq.UseVisualStyleBackColor = True
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblName.Location = New System.Drawing.Point(12, 66)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(81, 15)
        Me.lblName.TabIndex = 167
        Me.lblName.Text = "Select Data"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdbAccBranch)
        Me.GroupBox1.Controls.Add(Me.rdbAccNo)
        Me.GroupBox1.Controls.Add(Me.rdbSeq)
        Me.GroupBox1.Location = New System.Drawing.Point(119, 11)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(362, 43)
        Me.GroupBox1.TabIndex = 168
        Me.GroupBox1.TabStop = False
        '
        'rdbAccBranch
        '
        Me.rdbAccBranch.AutoSize = True
        Me.rdbAccBranch.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbAccBranch.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.rdbAccBranch.Location = New System.Drawing.Point(232, 16)
        Me.rdbAccBranch.Name = "rdbAccBranch"
        Me.rdbAccBranch.Size = New System.Drawing.Size(122, 18)
        Me.rdbAccBranch.TabIndex = 167
        Me.rdbAccBranch.Tag = "1"
        Me.rdbAccBranch.Text = "Account Branch"
        Me.rdbAccBranch.UseVisualStyleBackColor = True
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(398, 63)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 23)
        Me.btnSearch.TabIndex = 169
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'frmFindCompany
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Tan
        Me.ClientSize = New System.Drawing.Size(489, 400)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblInsureCo)
        Me.Controls.Add(Me.txtFind)
        Me.Controls.Add(Me.dgvFind)
        Me.Name = "frmFindCompany"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Find Company"
        CType(Me.dgvFind, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvFind As System.Windows.Forms.DataGridView
    Friend WithEvents txtFind As System.Windows.Forms.TextBox
    Friend WithEvents lblInsureCo As System.Windows.Forms.Label
    Friend WithEvents rdbAccNo As System.Windows.Forms.RadioButton
    Friend WithEvents rdbSeq As System.Windows.Forms.RadioButton
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents rdbAccBranch As RadioButton
End Class
