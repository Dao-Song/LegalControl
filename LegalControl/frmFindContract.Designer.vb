<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFindContract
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
        Me.rbName = New System.Windows.Forms.RadioButton()
        Me.rbConID = New System.Windows.Forms.RadioButton()
        Me.lblName = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rbLoanB = New System.Windows.Forms.RadioButton()
        Me.rbLoanT = New System.Windows.Forms.RadioButton()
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
        Me.txtFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFind.Location = New System.Drawing.Point(135, 64)
        Me.txtFind.MaxLength = 50
        Me.txtFind.Name = "txtFind"
        Me.txtFind.Size = New System.Drawing.Size(266, 22)
        Me.txtFind.TabIndex = 161
        '
        'lblInsureCo
        '
        Me.lblInsureCo.AutoSize = True
        Me.lblInsureCo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInsureCo.Location = New System.Drawing.Point(12, 28)
        Me.lblInsureCo.Name = "lblInsureCo"
        Me.lblInsureCo.Size = New System.Drawing.Size(87, 16)
        Me.lblInsureCo.TabIndex = 163
        Me.lblInsureCo.Text = "Search By -->"
        '
        'rbName
        '
        Me.rbName.AutoSize = True
        Me.rbName.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rbName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbName.Location = New System.Drawing.Point(88, 17)
        Me.rbName.Name = "rbName"
        Me.rbName.Size = New System.Drawing.Size(87, 21)
        Me.rbName.TabIndex = 166
        Me.rbName.Tag = "2"
        Me.rbName.Text = "CIF Code"
        Me.rbName.UseVisualStyleBackColor = True
        '
        'rbConID
        '
        Me.rbConID.AutoSize = True
        Me.rbConID.Checked = True
        Me.rbConID.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rbConID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbConID.Location = New System.Drawing.Point(7, 17)
        Me.rbConID.Name = "rbConID"
        Me.rbConID.Size = New System.Drawing.Size(93, 21)
        Me.rbConID.TabIndex = 165
        Me.rbConID.TabStop = True
        Me.rbConID.Tag = "1"
        Me.rbConID.Text = "ContractID"
        Me.rbConID.UseVisualStyleBackColor = True
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblName.Location = New System.Drawing.Point(12, 66)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(77, 16)
        Me.lblName.TabIndex = 167
        Me.lblName.Text = "Select Data"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbLoanB)
        Me.GroupBox1.Controls.Add(Me.rbLoanT)
        Me.GroupBox1.Controls.Add(Me.rbName)
        Me.GroupBox1.Controls.Add(Me.rbConID)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(104, 11)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(373, 43)
        Me.GroupBox1.TabIndex = 168
        Me.GroupBox1.TabStop = False
        '
        'rbLoanB
        '
        Me.rbLoanB.AutoSize = True
        Me.rbLoanB.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rbLoanB.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbLoanB.Location = New System.Drawing.Point(247, 17)
        Me.rbLoanB.Name = "rbLoanB"
        Me.rbLoanB.Size = New System.Drawing.Size(114, 21)
        Me.rbLoanB.TabIndex = 168
        Me.rbLoanB.Tag = "1"
        Me.rbLoanB.Text = "Loan Balance"
        Me.rbLoanB.UseVisualStyleBackColor = True
        '
        'rbLoanT
        '
        Me.rbLoanT.AutoSize = True
        Me.rbLoanT.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rbLoanT.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbLoanT.Location = New System.Drawing.Point(163, 17)
        Me.rbLoanT.Name = "rbLoanT"
        Me.rbLoanT.Size = New System.Drawing.Size(96, 21)
        Me.rbLoanT.TabIndex = 167
        Me.rbLoanT.Tag = "1"
        Me.rbLoanT.Text = "Loan Type"
        Me.rbLoanT.UseVisualStyleBackColor = True
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(407, 63)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 23)
        Me.btnSearch.TabIndex = 169
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'frmFindContract
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Tan
        Me.ClientSize = New System.Drawing.Size(494, 400)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblInsureCo)
        Me.Controls.Add(Me.txtFind)
        Me.Controls.Add(Me.dgvFind)
        Me.Name = "frmFindContract"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Find Contract"
        CType(Me.dgvFind, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvFind As System.Windows.Forms.DataGridView
    Friend WithEvents txtFind As System.Windows.Forms.TextBox
    Friend WithEvents lblInsureCo As System.Windows.Forms.Label
    Friend WithEvents rbName As System.Windows.Forms.RadioButton
    Friend WithEvents rbConID As System.Windows.Forms.RadioButton
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents rbLoanT As RadioButton
    Friend WithEvents rbLoanB As RadioButton
End Class
