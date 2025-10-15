<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Id = New System.Windows.Forms.Label()
        Me.Name = New System.Windows.Forms.Label()
        Me.Course = New System.Windows.Forms.Label()
        Me.Fees = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.btn_Insert = New System.Windows.Forms.Button()
        Me.btn_Update = New System.Windows.Forms.Button()
        Me.Delete = New System.Windows.Forms.Button()
        Me.btn_Search = New System.Windows.Forms.Button()
        Me.btn_Filter = New System.Windows.Forms.Button()
        Me.btn_Viewall = New System.Windows.Forms.Button()
        Me.btn_load = New System.Windows.Forms.Button()
        Me.btn_ClearAll = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(428, 32)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 24
        Me.DataGridView1.Size = New System.Drawing.Size(496, 252)
        Me.DataGridView1.TabIndex = 0
        '
        'Id
        '
        Me.Id.AutoSize = True
        Me.Id.Location = New System.Drawing.Point(122, 32)
        Me.Id.Name = "Id"
        Me.Id.Size = New System.Drawing.Size(63, 16)
        Me.Id.TabIndex = 1
        Me.Id.Text = "StudentId"
        '
        'Name
        '
        Me.Name.AutoSize = True
        Me.Name.Location = New System.Drawing.Point(141, 83)
        Me.Name.Name = "Name"
        Me.Name.Size = New System.Drawing.Size(44, 16)
        Me.Name.TabIndex = 2
        Me.Name.Text = "Name"
        '
        'Course
        '
        Me.Course.AutoSize = True
        Me.Course.Location = New System.Drawing.Point(135, 125)
        Me.Course.Name = "Course"
        Me.Course.Size = New System.Drawing.Size(50, 16)
        Me.Course.TabIndex = 3
        Me.Course.Text = "Course"
        '
        'Fees
        '
        Me.Fees.AutoSize = True
        Me.Fees.Location = New System.Drawing.Point(147, 173)
        Me.Fees.Name = "Fees"
        Me.Fees.Size = New System.Drawing.Size(38, 16)
        Me.Fees.TabIndex = 4
        Me.Fees.Text = "Fees"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(234, 32)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(130, 22)
        Me.TextBox1.TabIndex = 5
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(234, 83)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(130, 22)
        Me.TextBox2.TabIndex = 6
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(234, 125)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(130, 22)
        Me.TextBox3.TabIndex = 7
        '
        'TextBox4
        '
        Me.TextBox4.Location = New System.Drawing.Point(234, 170)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(130, 22)
        Me.TextBox4.TabIndex = 8
        '
        'btn_Insert
        '
        Me.btn_Insert.Location = New System.Drawing.Point(54, 241)
        Me.btn_Insert.Name = "btn_Insert"
        Me.btn_Insert.Size = New System.Drawing.Size(75, 23)
        Me.btn_Insert.TabIndex = 9
        Me.btn_Insert.Text = "Insert"
        Me.btn_Insert.UseVisualStyleBackColor = True
        '
        'btn_Update
        '
        Me.btn_Update.Location = New System.Drawing.Point(183, 241)
        Me.btn_Update.Name = "btn_Update"
        Me.btn_Update.Size = New System.Drawing.Size(75, 23)
        Me.btn_Update.TabIndex = 10
        Me.btn_Update.Text = "Update"
        Me.btn_Update.UseVisualStyleBackColor = True
        '
        'Delete
        '
        Me.Delete.Location = New System.Drawing.Point(333, 241)
        Me.Delete.Name = "Delete"
        Me.Delete.Size = New System.Drawing.Size(75, 23)
        Me.Delete.TabIndex = 11
        Me.Delete.Text = "Delete"
        Me.Delete.UseVisualStyleBackColor = True
        '
        'btn_Search
        '
        Me.btn_Search.Location = New System.Drawing.Point(54, 363)
        Me.btn_Search.Name = "btn_Search"
        Me.btn_Search.Size = New System.Drawing.Size(75, 23)
        Me.btn_Search.TabIndex = 12
        Me.btn_Search.Text = "Search"
        Me.btn_Search.UseVisualStyleBackColor = True
        '
        'btn_Filter
        '
        Me.btn_Filter.Location = New System.Drawing.Point(183, 363)
        Me.btn_Filter.Name = "btn_Filter"
        Me.btn_Filter.Size = New System.Drawing.Size(75, 23)
        Me.btn_Filter.TabIndex = 13
        Me.btn_Filter.Text = "Filter"
        Me.btn_Filter.UseVisualStyleBackColor = True
        '
        'btn_Viewall
        '
        Me.btn_Viewall.Location = New System.Drawing.Point(524, 326)
        Me.btn_Viewall.Name = "btn_Viewall"
        Me.btn_Viewall.Size = New System.Drawing.Size(75, 23)
        Me.btn_Viewall.TabIndex = 14
        Me.btn_Viewall.Text = "ViewAll"
        Me.btn_Viewall.UseVisualStyleBackColor = True
        '
        'btn_load
        '
        Me.btn_load.Location = New System.Drawing.Point(333, 363)
        Me.btn_load.Name = "btn_load"
        Me.btn_load.Size = New System.Drawing.Size(75, 23)
        Me.btn_load.TabIndex = 15
        Me.btn_load.Text = "LoadAll"
        Me.btn_load.UseVisualStyleBackColor = True
        '
        'btn_ClearAll
        '
        Me.btn_ClearAll.Location = New System.Drawing.Point(772, 326)
        Me.btn_ClearAll.Name = "btn_ClearAll"
        Me.btn_ClearAll.Size = New System.Drawing.Size(75, 23)
        Me.btn_ClearAll.TabIndex = 16
        Me.btn_ClearAll.Text = "ClearAll"
        Me.btn_ClearAll.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(984, 450)
        Me.Controls.Add(Me.btn_ClearAll)
        Me.Controls.Add(Me.btn_load)
        Me.Controls.Add(Me.btn_Viewall)
        Me.Controls.Add(Me.btn_Filter)
        Me.Controls.Add(Me.btn_Search)
        Me.Controls.Add(Me.Delete)
        Me.Controls.Add(Me.btn_Update)
        Me.Controls.Add(Me.btn_Insert)
        Me.Controls.Add(Me.TextBox4)
        Me.Controls.Add(Me.TextBox3)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Fees)
        Me.Controls.Add(Me.Course)
        Me.Controls.Add(Me.Name)
        Me.Controls.Add(Me.Id)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Id As Label
    Friend WithEvents Name As Label
    Friend WithEvents Course As Label
    Friend WithEvents Fees As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents btn_Insert As Button
    Friend WithEvents btn_Update As Button
    Friend WithEvents Delete As Button
    Friend WithEvents btn_Search As Button
    Friend WithEvents btn_Filter As Button
    Friend WithEvents btn_Viewall As Button
    Friend WithEvents btn_load As Button
    Friend WithEvents btn_ClearAll As Button
End Class
