<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ajoute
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
        txtno = New TextBox()
        txtp = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        btna = New Button()
        btne = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        dgvlistetudiant = New DataGridView()
        nom = New DataGridViewTextBoxColumn()
        prenom = New DataGridViewTextBoxColumn()
        note = New DataGridViewTextBoxColumn()
        btnaf = New Button()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvlistetudiant, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtn
        ' 
        txtn.Location = New Point(198, 59)
        txtn.Name = "txtn"
        txtn.Size = New Size(125, 27)
        txtn.TabIndex = 0
        ' 
        ' txtno
        ' 
        txtno.Location = New Point(198, 192)
        txtno.Name = "txtno"
        txtno.Size = New Size(125, 27)
        txtno.TabIndex = 1
        ' 
        ' txtp
        ' 
        txtp.Location = New Point(198, 124)
        txtp.Name = "txtp"
        txtp.Size = New Size(125, 27)
        txtp.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(24, 131)
        Label1.Name = "Label1"
        Label1.Size = New Size(61, 20)
        Label1.TabIndex = 3
        Label1.Text = "prenom"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(24, 66)
        Label2.Name = "Label2"
        Label2.Size = New Size(39, 20)
        Label2.TabIndex = 4
        Label2.Text = "nom"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(24, 199)
        Label3.Name = "Label3"
        Label3.Size = New Size(39, 20)
        Label3.TabIndex = 5
        Label3.Text = "note"
        ' 
        ' btna
        ' 
        btna.Location = New Point(75, 281)
        btna.Name = "btna"
        btna.Size = New Size(94, 29)
        btna.TabIndex = 6
        btna.Text = "ajouter"
        btna.UseVisualStyleBackColor = True
        ' 
        ' btne
        ' 
        btne.Location = New Point(208, 281)
        btne.Name = "btne"
        btne.Size = New Size(94, 29)
        btne.TabIndex = 7
        btne.Text = "effacer"
        btne.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' dgvlistetudiant
        ' 
        dgvlistetudiant.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvlistetudiant.Columns.AddRange(New DataGridViewColumn() {nom, prenom, note})
        dgvlistetudiant.Location = New Point(385, 59)
        dgvlistetudiant.Name = "dgvlistetudiant"
        dgvlistetudiant.RowHeadersWidth = 51
        dgvlistetudiant.Size = New Size(403, 188)
        dgvlistetudiant.TabIndex = 8
        ' 
        ' nom
        ' 
        nom.HeaderText = "nom"
        nom.MinimumWidth = 6
        nom.Name = "nom"
        nom.Width = 125
        ' 
        ' prenom
        ' 
        prenom.HeaderText = "prenom"
        prenom.MinimumWidth = 6
        prenom.Name = "prenom"
        prenom.Width = 125
        ' 
        ' note
        ' 
        note.HeaderText = "note"
        note.MinimumWidth = 6
        note.Name = "note"
        note.Width = 125
        ' 
        ' btnaf
        ' 
        btnaf.Location = New Point(349, 281)
        btnaf.Name = "btnaf"
        btnaf.Size = New Size(94, 29)
        btnaf.TabIndex = 9
        btnaf.Text = "afficher"
        btnaf.UseVisualStyleBackColor = True
        ' 
        ' ajoute
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnaf)
        Controls.Add(dgvlistetudiant)
        Controls.Add(btne)
        Controls.Add(btna)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtp)
        Controls.Add(txtno)
        Controls.Add(txtn)
        Name = "ajoute"
        Text = "ajoute"
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvlistetudiant, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtn As TextBox
    Friend WithEvents txtno As TextBox
    Friend WithEvents txtp As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btna As Button
    Friend WithEvents btne As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents btnaf As Button
    Friend WithEvents dgvlistetudiant As DataGridView
    Friend WithEvents nom As DataGridViewTextBoxColumn
    Friend WithEvents prenom As DataGridViewTextBoxColumn
    Friend WithEvents note As DataGridViewTextBoxColumn

End Class
