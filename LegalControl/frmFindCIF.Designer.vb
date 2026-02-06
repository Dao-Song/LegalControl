<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFindCIF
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
        Me.dgvFind.Location = New System.Drawing.Point(15, 92)
        Me.dgvFind.Name = "dgvFind"
        Me.dgvFind.ReadOnly = True
        Me.dgvFind.Size = New System.Drawing.Size(646, 293)
        Me.dgvFind.TabIndex = 160
        '
        'txtFind
        '
        Me.txtFind.BackColor = System.Drawing.Color.White
        Me.txtFind.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtFind.Location = New System.Drawing.Point(176, 61)
        Me.txtFind.MaxLength = 50
        Me.txtFind.Name = "txtFind"
        Me.txtFind.Size = New System.Drawing.Size(266, 22)
        Me.txtFind.TabIndex = 161
        '
        'lblInsureCo
        '
        Me.lblInsureCo.AutoSize = True
        Me.lblInsureCo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblInsureCo.Location = New System.Drawing.Point(84, 26)
        Me.lblInsureCo.Name = "lblInsureCo"
        Me.lblInsureCo.Size = New System.Drawing.Size(93, 15)
        Me.lblInsureCo.TabIndex = 163
        Me.lblInsureCo.Text = "Search By -->"
        '
        'rdbDesc
        '
        Me.rdbDesc.AutoSize = True
        Me.rdbDesc.Checked = True
        Me.rdbDesc.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbDesc.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.rdbDesc.Location = New System.Drawing.Point(108, 14)
        Me.rdbDesc.Name = "rdbDesc"
        Me.rdbDesc.Size = New System.Drawing.Size(133, 18)
        Me.rdbDesc.TabIndex = 166
        Me.rdbDesc.TabStop = True
        Me.rdbDesc.Tag = "2"
        Me.rdbDesc.Text = "Name/Description"
        Me.rdbDesc.UseVisualStyleBackColor = True
        '
        'rdbCode
        '
        Me.rdbCode.AutoSize = True
        Me.rdbCode.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.rdbCode.Location = New System.Drawing.Point(23, 14)
        Me.rdbCode.Name = "rdbCode"
        Me.rdbCode.Size = New System.Drawing.Size(83, 18)
        Me.rdbCode.TabIndex = 165
        Me.rdbCode.Tag = "1"
        Me.rdbCode.Text = "CIF Code"
        Me.rdbCode.UseVisualStyleBackColor = True
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lblName.Location = New System.Drawing.Point(84, 64)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(81, 15)
        Me.lblName.TabIndex = 167
        Me.lblName.Text = "Select Data"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdbIDcard)
        Me.GroupBox1.Controls.Add(Me.rdbDesc)
        Me.GroupBox1.Controls.Add(Me.rdbCode)
        Me.GroupBox1.Location = New System.Drawing.Point(176, 9)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(373, 43)
        Me.GroupBox1.TabIndex = 168
        Me.GroupBox1.TabStop = False
        '
        'rdbIDcard
        '
        Me.rdbIDcard.AutoSize = True
        Me.rdbIDcard.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.rdbIDcard.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.rdbIDcard.Location = New System.Drawing.Point(245, 15)
        Me.rdbIDcard.Name = "rdbIDcard"
        Me.rdbIDcard.Size = New System.Drawing.Size(136, 18)
        Me.rdbIDcard.TabIndex = 167
        Me.rdbIDcard.Tag = "1"
        Me.rdbIDcard.Text = "IDCard/RegisterID"
        Me.rdbIDcard.UseVisualStyleBackColor = True
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(459, 61)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 23)
        Me.btnSearch.TabIndex = 169
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'frmFindCIF
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Tan
        Me.ClientSize = New System.Drawing.Size(676, 396)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblInsureCo)
        Me.Controls.Add(Me.txtFind)
        Me.Controls.Add(Me.dgvFind)
        Me.Name = "frmFindCIF"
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
