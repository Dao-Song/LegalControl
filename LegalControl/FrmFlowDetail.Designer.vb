<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFlowDetail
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFlowDetail))
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblmenu = New System.Windows.Forms.Label()
        Me.PanelH = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.PanelDetail = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.TxtNote = New System.Windows.Forms.TextBox()
        Me.LvData = New System.Windows.Forms.ListView()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.Panel18 = New System.Windows.Forms.Panel()
        Me.btnDel = New System.Windows.Forms.Button()
        Me.btnsavedetail = New System.Windows.Forms.Button()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.TxtNoteRef = New System.Windows.Forms.TextBox()
        Me.Panel3.SuspendLayout()
        Me.PanelH.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.PanelDetail.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.Panel10.SuspendLayout()
        Me.Panel18.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel3
        '
        Me.Panel3.BackgroundImage = CType(resources.GetObject("Panel3.BackgroundImage"), System.Drawing.Image)
        Me.Panel3.Controls.Add(Me.lblmenu)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(701, 30)
        Me.Panel3.TabIndex = 14
        '
        'lblmenu
        '
        Me.lblmenu.BackColor = System.Drawing.Color.Transparent
        Me.lblmenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblmenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmenu.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lblmenu.Location = New System.Drawing.Point(0, 0)
        Me.lblmenu.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblmenu.Name = "lblmenu"
        Me.lblmenu.Size = New System.Drawing.Size(131, 30)
        Me.lblmenu.TabIndex = 194
        Me.lblmenu.Text = "  บันทึกรายละเอียด"
        Me.lblmenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PanelH
        '
        Me.PanelH.BackColor = System.Drawing.Color.FromArgb(CType(CType(85, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(13, Byte), Integer))
        Me.PanelH.Controls.Add(Me.Panel3)
        Me.PanelH.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelH.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelH.Location = New System.Drawing.Point(0, 0)
        Me.PanelH.Name = "PanelH"
        Me.PanelH.Size = New System.Drawing.Size(701, 30)
        Me.PanelH.TabIndex = 15
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Maroon
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel1.Location = New System.Drawing.Point(0, 447)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(701, 3)
        Me.Panel1.TabIndex = 16
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Maroon
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(0, 30)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(3, 417)
        Me.Panel2.TabIndex = 17
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.Maroon
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel4.Location = New System.Drawing.Point(698, 30)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(3, 417)
        Me.Panel4.TabIndex = 18
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.PanelDetail)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel5.Location = New System.Drawing.Point(3, 30)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(695, 417)
        Me.Panel5.TabIndex = 19
        '
        'PanelDetail
        '
        Me.PanelDetail.BackColor = System.Drawing.Color.SlateGray
        Me.PanelDetail.Controls.Add(Me.TableLayoutPanel3)
        Me.PanelDetail.Controls.Add(Me.Panel10)
        Me.PanelDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelDetail.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelDetail.Location = New System.Drawing.Point(0, 0)
        Me.PanelDetail.Name = "PanelDetail"
        Me.PanelDetail.Size = New System.Drawing.Size(695, 417)
        Me.PanelDetail.TabIndex = 37
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 1
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.Controls.Add(Me.TxtNote, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.LvData, 0, 1)
        Me.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(0, 30)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 2
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(695, 387)
        Me.TableLayoutPanel3.TabIndex = 196
        '
        'TxtNote
        '
        Me.TxtNote.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TxtNote.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtNote.Location = New System.Drawing.Point(2, 2)
        Me.TxtNote.Margin = New System.Windows.Forms.Padding(2)
        Me.TxtNote.Multiline = True
        Me.TxtNote.Name = "TxtNote"
        Me.TxtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TxtNote.Size = New System.Drawing.Size(691, 189)
        Me.TxtNote.TabIndex = 45
        '
        'LvData
        '
        Me.LvData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LvData.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.LvData.HideSelection = False
        Me.LvData.Location = New System.Drawing.Point(3, 196)
        Me.LvData.Name = "LvData"
        Me.LvData.Size = New System.Drawing.Size(689, 188)
        Me.LvData.TabIndex = 49
        Me.LvData.UseCompatibleStateImageBehavior = False
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.Label1)
        Me.Panel10.Controls.Add(Me.dtpDate)
        Me.Panel10.Controls.Add(Me.Panel18)
        Me.Panel10.Controls.Add(Me.TxtNoteRef)
        Me.Panel10.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel10.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel10.Location = New System.Drawing.Point(0, 0)
        Me.Panel10.Name = "Panel10"
        Me.Panel10.Size = New System.Drawing.Size(695, 30)
        Me.Panel10.TabIndex = 195
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(140, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(33, 18)
        Me.Label1.TabIndex = 197
        Me.Label1.Text = "วันที่"
        '
        'dtpDate
        '
        Me.dtpDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDate.Location = New System.Drawing.Point(179, 5)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(128, 24)
        Me.dtpDate.TabIndex = 43
        '
        'Panel18
        '
        Me.Panel18.Controls.Add(Me.btnDel)
        Me.Panel18.Controls.Add(Me.btnsavedetail)
        Me.Panel18.Controls.Add(Me.btnNew)
        Me.Panel18.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel18.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel18.Location = New System.Drawing.Point(464, 0)
        Me.Panel18.Name = "Panel18"
        Me.Panel18.Size = New System.Drawing.Size(231, 30)
        Me.Panel18.TabIndex = 196
        '
        'btnDel
        '
        Me.btnDel.BackColor = System.Drawing.Color.LightGray
        Me.btnDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDel.Image = CType(resources.GetObject("btnDel.Image"), System.Drawing.Image)
        Me.btnDel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnDel.Location = New System.Drawing.Point(172, 0)
        Me.btnDel.Name = "btnDel"
        Me.btnDel.Size = New System.Drawing.Size(57, 30)
        Me.btnDel.TabIndex = 48
        Me.btnDel.Text = "ลบ"
        Me.btnDel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDel.UseVisualStyleBackColor = False
        '
        'btnsavedetail
        '
        Me.btnsavedetail.BackColor = System.Drawing.Color.LightGray
        Me.btnsavedetail.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsavedetail.Image = CType(resources.GetObject("btnsavedetail.Image"), System.Drawing.Image)
        Me.btnsavedetail.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnsavedetail.Location = New System.Drawing.Point(3, 0)
        Me.btnsavedetail.Name = "btnsavedetail"
        Me.btnsavedetail.Size = New System.Drawing.Size(71, 30)
        Me.btnsavedetail.TabIndex = 46
        Me.btnsavedetail.Text = "บันทึก"
        Me.btnsavedetail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnsavedetail.UseVisualStyleBackColor = False
        '
        'btnNew
        '
        Me.btnNew.BackColor = System.Drawing.Color.LightGray
        Me.btnNew.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNew.Image = CType(resources.GetObject("btnNew.Image"), System.Drawing.Image)
        Me.btnNew.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnNew.Location = New System.Drawing.Point(75, 0)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(97, 30)
        Me.btnNew.TabIndex = 47
        Me.btnNew.Text = "รายการใหม่"
        Me.btnNew.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNew.UseVisualStyleBackColor = False
        '
        'TxtNoteRef
        '
        Me.TxtNoteRef.BackColor = System.Drawing.Color.White
        Me.TxtNoteRef.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtNoteRef.Location = New System.Drawing.Point(308, 5)
        Me.TxtNoteRef.Name = "TxtNoteRef"
        Me.TxtNoteRef.ReadOnly = True
        Me.TxtNoteRef.Size = New System.Drawing.Size(150, 24)
        Me.TxtNoteRef.TabIndex = 44
        '
        'FrmFlowDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(701, 450)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PanelH)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "FrmFlowDetail"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Panel3.ResumeLayout(False)
        Me.PanelH.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.PanelDetail.ResumeLayout(False)
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.TableLayoutPanel3.PerformLayout()
        Me.Panel10.ResumeLayout(False)
        Me.Panel10.PerformLayout()
        Me.Panel18.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel3 As Panel
    Friend WithEvents PanelH As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents lblmenu As Label
    Friend WithEvents PanelDetail As Panel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents TxtNote As TextBox
    Friend WithEvents LvData As ListView
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents Panel18 As Panel
    Friend WithEvents btnDel As Button
    Friend WithEvents btnsavedetail As Button
    Friend WithEvents btnNew As Button
    Friend WithEvents TxtNoteRef As TextBox
End Class
