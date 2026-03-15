<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class pressing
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
        Label1 = New Label()
        grpc = New GroupBox()
        rdchemise = New RadioButton()
        edpontallon = New RadioButton()
        rdrobe = New RadioButton()
        grpt = New GroupBox()
        rdnetsec = New RadioButton()
        rdlavage = New RadioButton()
        rdrepassge = New RadioButton()
        nb1 = New NumericUpDown()
        btnajout = New Button()
        GroupBox3 = New GroupBox()
        chkanti = New CheckBox()
        chkdef = New CheckBox()
        dgv = New DataGridView()
        code = New DataGridViewTextBoxColumn()
        vetement = New DataGridViewTextBoxColumn()
        typenet = New DataGridViewTextBoxColumn()
        supplement = New DataGridViewTextBoxColumn()
        quantite = New DataGridViewTextBoxColumn()
        btnannuler = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        btnaff = New Button()
        grpc.SuspendLayout()
        grpt.SuspendLayout()
        CType(nb1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox3.SuspendLayout()
        CType(dgv, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(378, 52)
        Label1.Name = "Label1"
        Label1.Size = New Size(121, 20)
        Label1.TabIndex = 0
        Label1.Text = "Nombre d'article"
        ' 
        ' grpc
        ' 
        grpc.Controls.Add(rdchemise)
        grpc.Controls.Add(edpontallon)
        grpc.Controls.Add(rdrobe)
        grpc.Location = New Point(36, 52)
        grpc.Name = "grpc"
        grpc.Size = New Size(137, 157)
        grpc.TabIndex = 1
        grpc.TabStop = False
        grpc.Text = "choix vetement"
        ' 
        ' rdchemise
        ' 
        rdchemise.AutoSize = True
        rdchemise.Location = New Point(6, 111)
        rdchemise.Name = "rdchemise"
        rdchemise.Size = New Size(84, 24)
        rdchemise.TabIndex = 2
        rdchemise.TabStop = True
        rdchemise.Text = "chemise"
        rdchemise.UseVisualStyleBackColor = True
        ' 
        ' edpontallon
        ' 
        edpontallon.AutoSize = True
        edpontallon.Location = New Point(6, 76)
        edpontallon.Name = "edpontallon"
        edpontallon.Size = New Size(94, 24)
        edpontallon.TabIndex = 1
        edpontallon.TabStop = True
        edpontallon.Text = "pontallon"
        edpontallon.UseVisualStyleBackColor = True
        ' 
        ' rdrobe
        ' 
        rdrobe.AutoSize = True
        rdrobe.Location = New Point(6, 38)
        rdrobe.Name = "rdrobe"
        rdrobe.Size = New Size(61, 24)
        rdrobe.TabIndex = 0
        rdrobe.TabStop = True
        rdrobe.Text = "robe"
        rdrobe.UseVisualStyleBackColor = True
        ' 
        ' grpt
        ' 
        grpt.Controls.Add(rdnetsec)
        grpt.Controls.Add(rdlavage)
        grpt.Controls.Add(rdrepassge)
        grpt.Location = New Point(215, 52)
        grpt.Name = "grpt"
        grpt.Size = New Size(132, 157)
        grpt.TabIndex = 2
        grpt.TabStop = False
        grpt.Text = "type de nettoyage"
        ' 
        ' rdnetsec
        ' 
        rdnetsec.AutoSize = True
        rdnetsec.Location = New Point(11, 51)
        rdnetsec.Name = "rdnetsec"
        rdnetsec.Size = New Size(134, 24)
        rdnetsec.TabIndex = 6
        rdnetsec.TabStop = True
        rdnetsec.Text = "nettoyage a sec"
        rdnetsec.UseVisualStyleBackColor = True
        ' 
        ' rdlavage
        ' 
        rdlavage.AutoSize = True
        rdlavage.Location = New Point(11, 81)
        rdlavage.Name = "rdlavage"
        rdlavage.Size = New Size(74, 24)
        rdlavage.TabIndex = 7
        rdlavage.TabStop = True
        rdlavage.Text = "lavage"
        rdlavage.UseVisualStyleBackColor = True
        ' 
        ' rdrepassge
        ' 
        rdrepassge.AutoSize = True
        rdrepassge.Location = New Point(11, 111)
        rdrepassge.Name = "rdrepassge"
        rdrepassge.Size = New Size(89, 24)
        rdrepassge.TabIndex = 8
        rdrepassge.TabStop = True
        rdrepassge.Text = "repassge"
        rdrepassge.UseVisualStyleBackColor = True
        ' 
        ' nb1
        ' 
        nb1.Location = New Point(378, 85)
        nb1.Name = "nb1"
        nb1.Size = New Size(150, 27)
        nb1.TabIndex = 3
        ' 
        ' btnajout
        ' 
        btnajout.Location = New Point(581, 85)
        btnajout.Name = "btnajout"
        btnajout.Size = New Size(94, 29)
        btnajout.TabIndex = 4
        btnajout.Text = "ajouter"
        btnajout.UseVisualStyleBackColor = True
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(chkanti)
        GroupBox3.Controls.Add(chkdef)
        GroupBox3.Location = New Point(44, 286)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(250, 104)
        GroupBox3.TabIndex = 5
        GroupBox3.TabStop = False
        GroupBox3.Text = "supplements"
        ' 
        ' chkanti
        ' 
        chkanti.AutoSize = True
        chkanti.Location = New Point(127, 74)
        chkanti.Name = "chkanti"
        chkanti.Size = New Size(96, 24)
        chkanti.TabIndex = 1
        chkanti.Text = "anti tache"
        chkanti.UseVisualStyleBackColor = True
        ' 
        ' chkdef
        ' 
        chkdef.AutoSize = True
        chkdef.Location = New Point(15, 33)
        chkdef.Name = "chkdef"
        chkdef.Size = New Size(108, 24)
        chkdef.TabIndex = 0
        chkdef.Text = "defroissage"
        chkdef.UseVisualStyleBackColor = True
        ' 
        ' dgv
        ' 
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv.Columns.AddRange(New DataGridViewColumn() {code, vetement, typenet, supplement, quantite})
        dgv.Location = New Point(300, 215)
        dgv.Name = "dgv"
        dgv.RowHeadersWidth = 51
        dgv.Size = New Size(488, 188)
        dgv.TabIndex = 6
        ' 
        ' code
        ' 
        code.HeaderText = "code"
        code.MinimumWidth = 6
        code.Name = "code"
        code.Width = 125
        ' 
        ' vetement
        ' 
        vetement.HeaderText = "vetement"
        vetement.MinimumWidth = 6
        vetement.Name = "vetement"
        vetement.Width = 125
        ' 
        ' typenet
        ' 
        typenet.HeaderText = "type de netoyage"
        typenet.MinimumWidth = 6
        typenet.Name = "typenet"
        typenet.Width = 125
        ' 
        ' supplement
        ' 
        supplement.HeaderText = "supplement"
        supplement.MinimumWidth = 6
        supplement.Name = "supplement"
        supplement.Width = 125
        ' 
        ' quantite
        ' 
        quantite.HeaderText = "quantite"
        quantite.MinimumWidth = 6
        quantite.Name = "quantite"
        quantite.Width = 125
        ' 
        ' btnannuler
        ' 
        btnannuler.Location = New Point(581, 145)
        btnannuler.Name = "btnannuler"
        btnannuler.Size = New Size(94, 29)
        btnannuler.TabIndex = 7
        btnannuler.Text = "annuler"
        btnannuler.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' btnaff
        ' 
        btnaff.Location = New Point(579, 35)
        btnaff.Name = "btnaff"
        btnaff.Size = New Size(94, 29)
        btnaff.TabIndex = 8
        btnaff.Text = "afficher"
        btnaff.UseVisualStyleBackColor = True
        ' 
        ' pressing
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnaff)
        Controls.Add(btnannuler)
        Controls.Add(dgv)
        Controls.Add(GroupBox3)
        Controls.Add(btnajout)
        Controls.Add(nb1)
        Controls.Add(grpt)
        Controls.Add(grpc)
        Controls.Add(Label1)
        Name = "pressing"
        Text = "pressing"
        grpc.ResumeLayout(False)
        grpc.PerformLayout()
        grpt.ResumeLayout(False)
        grpt.PerformLayout()
        CType(nb1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        CType(dgv, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents grpc As GroupBox
    Friend WithEvents grpt As GroupBox
    Friend WithEvents nb1 As NumericUpDown
    Friend WithEvents rdchemise As RadioButton
    Friend WithEvents edpontallon As RadioButton
    Friend WithEvents rdrobe As RadioButton
    Friend WithEvents rdnetsec As RadioButton
    Friend WithEvents rdlavage As RadioButton
    Friend WithEvents rdrepassge As RadioButton
    Friend WithEvents btnajout As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents chkanti As CheckBox
    Friend WithEvents chkdef As CheckBox
    Friend WithEvents dgv As DataGridView
    Friend WithEvents code As DataGridViewTextBoxColumn
    Friend WithEvents vetement As DataGridViewTextBoxColumn
    Friend WithEvents typenet As DataGridViewTextBoxColumn
    Friend WithEvents supplement As DataGridViewTextBoxColumn
    Friend WithEvents quantite As DataGridViewTextBoxColumn
    Friend WithEvents btnannuler As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents btnaff As Button

End Class
