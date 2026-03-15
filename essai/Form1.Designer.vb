<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        components = New ComponentModel.Container()
        txtn = New TextBox()
        DataGridView = New DataGridView()
        res = New Label()
        Label1 = New Label()
        txtc = New TextBox()
        Label2 = New Label()
        chk1 = New CheckBox()
        grp1 = New GroupBox()
        chk2 = New CheckBox()
        grp2 = New GroupBox()
        female = New RadioButton()
        male = New RadioButton()
        btna = New Button()
        btnc = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        btnaff = New Button()
        chaine = New DataGridViewTextBoxColumn()
        number = New DataGridViewTextBoxColumn()
        genre = New DataGridViewTextBoxColumn()
        CType(DataGridView, ComponentModel.ISupportInitialize).BeginInit()
        grp1.SuspendLayout()
        grp2.SuspendLayout()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtn
        ' 
        txtn.Location = New Point(94, 291)
        txtn.Name = "txtn"
        txtn.Size = New Size(125, 27)
        txtn.TabIndex = 0
        ' 
        ' DataGridView
        ' 
        DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView.Columns.AddRange(New DataGridViewColumn() {chaine, number, genre})
        DataGridView.Location = New Point(243, 70)
        DataGridView.Name = "DataGridView"
        DataGridView.RowHeadersWidth = 51
        DataGridView.Size = New Size(300, 188)
        DataGridView.TabIndex = 1
        ' 
        ' res
        ' 
        res.AutoSize = True
        res.Location = New Point(54, 183)
        res.Name = "res"
        res.Size = New Size(0, 20)
        res.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(13, 74)
        Label1.Name = "Label1"
        Label1.Size = New Size(52, 20)
        Label1.TabIndex = 3
        Label1.Text = "chaine"
        ' 
        ' txtc
        ' 
        txtc.Location = New Point(71, 74)
        txtc.Name = "txtc"
        txtc.Size = New Size(125, 27)
        txtc.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(11, 291)
        Label2.Name = "Label2"
        Label2.Size = New Size(60, 20)
        Label2.TabIndex = 5
        Label2.Text = "number"
        ' 
        ' chk1
        ' 
        chk1.AutoSize = True
        chk1.Location = New Point(6, 52)
        chk1.Name = "chk1"
        chk1.Size = New Size(103, 24)
        chk1.TabIndex = 6
        chk1.Text = "CheckBox1"
        chk1.UseVisualStyleBackColor = True
        ' 
        ' grp1
        ' 
        grp1.Controls.Add(chk2)
        grp1.Controls.Add(chk1)
        grp1.Location = New Point(810, 235)
        grp1.Name = "grp1"
        grp1.Size = New Size(250, 125)
        grp1.TabIndex = 7
        grp1.TabStop = False
        grp1.Text = "GroupBox1"
        ' 
        ' chk2
        ' 
        chk2.AutoSize = True
        chk2.Location = New Point(6, 95)
        chk2.Name = "chk2"
        chk2.Size = New Size(103, 24)
        chk2.TabIndex = 8
        chk2.Text = "CheckBox2"
        chk2.UseVisualStyleBackColor = True
        ' 
        ' grp2
        ' 
        grp2.Controls.Add(female)
        grp2.Controls.Add(male)
        grp2.Location = New Point(810, 104)
        grp2.Name = "grp2"
        grp2.Size = New Size(250, 125)
        grp2.TabIndex = 8
        grp2.TabStop = False
        grp2.Text = "GroupBox1"
        ' 
        ' female
        ' 
        female.AutoSize = True
        female.Location = New Point(16, 90)
        female.Name = "female"
        female.Size = New Size(76, 24)
        female.TabIndex = 1
        female.TabStop = True
        female.Text = "female"
        female.UseVisualStyleBackColor = True
        ' 
        ' male
        ' 
        male.AutoSize = True
        male.Location = New Point(18, 43)
        male.Name = "male"
        male.Size = New Size(63, 24)
        male.TabIndex = 0
        male.TabStop = True
        male.Text = "male"
        male.UseVisualStyleBackColor = True
        ' 
        ' btna
        ' 
        btna.Location = New Point(296, 328)
        btna.Name = "btna"
        btna.Size = New Size(94, 29)
        btna.TabIndex = 9
        btna.Text = "ajouter"
        btna.UseVisualStyleBackColor = True
        ' 
        ' btnc
        ' 
        btnc.Location = New Point(449, 325)
        btnc.Name = "btnc"
        btnc.Size = New Size(94, 29)
        btnc.TabIndex = 10
        btnc.Text = "clear"
        btnc.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' btnaff
        ' 
        btnaff.Location = New Point(593, 332)
        btnaff.Name = "btnaff"
        btnaff.Size = New Size(94, 29)
        btnaff.TabIndex = 11
        btnaff.Text = "afficher"
        btnaff.UseVisualStyleBackColor = True
        ' 
        ' chaine
        ' 
        chaine.HeaderText = "chaine"
        chaine.MinimumWidth = 6
        chaine.Name = "chaine"
        chaine.Width = 125
        ' 
        ' number
        ' 
        number.HeaderText = "number"
        number.MinimumWidth = 6
        number.Name = "number"
        number.Width = 125
        ' 
        ' genre
        ' 
        genre.HeaderText = "genre"
        genre.MinimumWidth = 6
        genre.Name = "genre"
        genre.Width = 125
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1133, 504)
        Controls.Add(btnaff)
        Controls.Add(btnc)
        Controls.Add(btna)
        Controls.Add(grp2)
        Controls.Add(grp1)
        Controls.Add(Label2)
        Controls.Add(txtc)
        Controls.Add(Label1)
        Controls.Add(res)
        Controls.Add(DataGridView)
        Controls.Add(txtn)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView, ComponentModel.ISupportInitialize).EndInit()
        grp1.ResumeLayout(False)
        grp1.PerformLayout()
        grp2.ResumeLayout(False)
        grp2.PerformLayout()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtn As TextBox
    Friend WithEvents DataGridView As DataGridView
    Friend WithEvents res As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtc As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents chk1 As CheckBox
    Friend WithEvents grp1 As GroupBox
    Friend WithEvents chk2 As CheckBox
    Friend WithEvents grp2 As GroupBox
    Friend WithEvents female As RadioButton
    Friend WithEvents male As RadioButton
    Friend WithEvents btna As Button
    Friend WithEvents btnc As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents btnaff As Button
    Friend WithEvents chaine As DataGridViewTextBoxColumn
    Friend WithEvents number As DataGridViewTextBoxColumn
    Friend WithEvents genre As DataGridViewTextBoxColumn

End Class
