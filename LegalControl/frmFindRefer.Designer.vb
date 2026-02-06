<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFindRefer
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
        Me.rdbDesc = New System.Windows.Forms.RadioButton()
        Me.rdbCode = New System.Windows.Forms.RadioButton()
        Me.lblName = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rdbIDcard = New System.Windows.Forms.RadioButton()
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
        Me.txtFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFind.Location = New System.Drawing.Point(120, 64)
        Me.txtFind.MaxLength = 50
        Me.txtFind.Name = "txtFind"
        Me.txtFind.Size = New System.Drawing.Size(266, 24)
        Me.txtFind.TabIndex = 161
        '
        'lblInsureCo
        '
        Me.lblInsureCo.AutoSize = True
        Me.lblInsureCo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInsureCo.Location = New System.Drawing.Point(12, 28)
        Me.lblInsureCo.Name = "lblInsureCo"
        Me.lblInsureCo.Size = New System.Drawing.Size(99, 18)
        Me.lblInsureCo.TabIndex = 163
        Me.lblInsureCo.Text = "Search By -->"
        '
        'rdbDesc
        '
        Me.rdbDesc.AutoSize = True
        Me.rdbDesc.Checked = True
        Me.rdbDesc.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbDesc.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdbDesc.Location = New System.Drawing.Point(144, 16)
        Me.rdbDesc.Name = "rdbDesc"
        Me.rdbDesc.Size = New System.Drawing.Size(86, 23)
        Me.rdbDesc.TabIndex = 166
        Me.rdbDesc.TabStop = True
        Me.rdbDesc.Tag = "2"
        Me.rdbDesc.Text = "Coll No."
        Me.rdbDesc.UseVisualStyleBackColor = True
        '
        'rdbCode
        '
        Me.rdbCode.AutoSize = True
        Me.rdbCode.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdbCode.Location = New System.Drawing.Point(18, 16)
        Me.rdbCode.Name = "rdbCode"
        Me.rdbCode.Size = New System.Drawing.Size(124, 23)
        Me.rdbCode.TabIndex = 165
        Me.rdbCode.Tag = "1"
        Me.rdbCode.Text = "Reference No"
        Me.rdbCode.UseVisualStyleBackColor = True
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblName.Location = New System.Drawing.Point(12, 66)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(84, 18)
        Me.lblName.TabIndex = 167
        Me.lblName.Text = "Select Data"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdbIDcard)
        Me.GroupBox1.Controls.Add(Me.rdbDesc)
        Me.GroupBox1.Controls.Add(Me.rdbCode)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(119, 11)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(362, 43)
        Me.GroupBox1.TabIndex = 168
        Me.GroupBox1.TabStop = False
        '
        'rdbIDcard
        '
        Me.rdbIDcard.AutoSize = True
        Me.rdbIDcard.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbIDcard.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdbIDcard.Location = New System.Drawing.Point(247, 16)
        Me.rdbIDcard.Name = "rdbIDcard"
        Me.rdbIDcard.Size = New System.Drawing.Size(98, 23)
        Me.rdbIDcard.TabIndex = 167
        Me.rdbIDcard.Tag = "1"
        Me.rdbIDcard.Text = "Coll Type."
        Me.rdbIDcard.UseVisualStyleBackColor = True
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(398, 63)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 26)
        Me.btnSearch.TabIndex = 169
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'frmFindRefer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Tan
        Me.ClientSize = New System.Drawing.Size(502, 403)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblInsureCo)
        Me.Controls.Add(Me.txtFind)
        Me.Controls.Add(Me.dgvFind)
        Me.Name = "frmFindRefer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Find Customer"
        CType(Me.dgvFind, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvFind As System.Windows.Forms.DataGridView
    Friend WithEvents txtFind As System.Windows.Forms.TextBox
    Friend WithEvents lblInsureCo As System.Windows.Forms.Label
    Friend WithEvents rdbDesc As System.Windows.Forms.RadioButton
    Friend WithEvents rdbCode As System.Windows.Forms.RadioButton
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents rdbIDcard As RadioButton
End Class
