<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class patient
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
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        btna = New Button()
        btnr = New Button()
        nage = New NumericUpDown()
        txtp = New TextBox()
        txtn = New TextBox()
        dgvp = New DataGridView()
        code = New DataGridViewTextBoxColumn()
        nom = New DataGridViewTextBoxColumn()
        prenom = New DataGridViewTextBoxColumn()
        age = New DataGridViewTextBoxColumn()
        lbldate = New Label()
        ErrorProvider1 = New ErrorProvider(components)
        ErrorProvider2 = New ErrorProvider(components)
        CType(nage, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvp, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Tahoma", 10.8F, FontStyle.Bold Or FontStyle.Italic)
        Label1.Location = New Point(56, 35)
        Label1.Name = "Label1"
        Label1.Size = New Size(175, 22)
        Label1.TabIndex = 0
        Label1.Text = "ajouter un patient"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Tahoma", 10.8F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(56, 110)
        Label2.Name = "Label2"
        Label2.Size = New Size(50, 22)
        Label2.TabIndex = 1
        Label2.Text = "nom"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Tahoma", 10.8F, FontStyle.Bold Or FontStyle.Italic)
        Label3.Location = New Point(56, 162)
        Label3.Name = "Label3"
        Label3.Size = New Size(80, 22)
        Label3.TabIndex = 2
        Label3.Text = "prenom"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Tahoma", 10.8F, FontStyle.Bold Or FontStyle.Italic)
        Label4.Location = New Point(56, 223)
        Label4.Name = "Label4"
        Label4.Size = New Size(43, 22)
        Label4.TabIndex = 3
        Label4.Text = "age"
        ' 
        ' btna
        ' 
        btna.BackColor = SystemColors.GradientActiveCaption
        btna.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Italic)
        btna.Location = New Point(12, 316)
        btna.Name = "btna"
        btna.Size = New Size(94, 29)
        btna.TabIndex = 4
        btna.Text = "ajouter"
        btna.UseVisualStyleBackColor = False
        ' 
        ' btnr
        ' 
        btnr.BackColor = SystemColors.GradientActiveCaption
        btnr.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Italic)
        btnr.Location = New Point(150, 316)
        btnr.Name = "btnr"
        btnr.Size = New Size(94, 29)
        btnr.TabIndex = 5
        btnr.Text = "annuler"
        btnr.UseVisualStyleBackColor = False
        ' 
        ' nage
        ' 
        nage.BackColor = SystemColors.WindowFrame
        nage.Location = New Point(134, 227)
        nage.Name = "nage"
        nage.Size = New Size(150, 27)
        nage.TabIndex = 6
        ' 
        ' txtp
        ' 
        txtp.BackColor = SystemColors.WindowFrame
        txtp.Location = New Point(146, 162)
        txtp.Name = "txtp"
        txtp.Size = New Size(125, 27)
        txtp.TabIndex = 7
        ' 
        ' txtn
        ' 
        txtn.BackColor = SystemColors.WindowFrame
        txtn.Location = New Point(146, 107)
        txtn.Name = "txtn"
        txtn.Size = New Size(125, 27)
        txtn.TabIndex = 8
        ' 
        ' dgvp
        ' 
        dgvp.BackgroundColor = SystemColors.ButtonShadow
        dgvp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvp.Columns.AddRange(New DataGridViewColumn() {code, nom, prenom, age})
        dgvp.GridColor = SystemColors.InactiveCaption
        dgvp.Location = New Point(290, 107)
        dgvp.Name = "dgvp"
        dgvp.RowHeadersWidth = 51
        dgvp.Size = New Size(478, 188)
        dgvp.TabIndex = 9
        ' 
        ' code
        ' 
        code.HeaderText = "code"
        code.MinimumWidth = 6
        code.Name = "code"
        code.Width = 125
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
        ' age
        ' 
        age.HeaderText = "age"
        age.MinimumWidth = 6
        age.Name = "age"
        age.Width = 125
        ' 
        ' lbldate
        ' 
        lbldate.AutoSize = True
        lbldate.Location = New Point(384, 33)
        lbldate.Name = "lbldate"
        lbldate.Size = New Size(0, 20)
        lbldate.TabIndex = 10
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' ErrorProvider2
        ' 
        ErrorProvider2.ContainerControl = Me
        ' 
        ' patient
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Info
        ClientSize = New Size(800, 450)
        Controls.Add(lbldate)
        Controls.Add(dgvp)
        Controls.Add(txtn)
        Controls.Add(txtp)
        Controls.Add(nage)
        Controls.Add(btnr)
        Controls.Add(btna)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "patient"
        Text = "frmajoutpatient"
        CType(nage, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvp, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btna As Button
    Friend WithEvents btnr As Button
    Friend WithEvents nage As NumericUpDown
    Friend WithEvents txtp As TextBox
    Friend WithEvents txtn As TextBox
    Friend WithEvents dgvp As DataGridView
    Friend WithEvents code As DataGridViewTextBoxColumn
    Friend WithEvents nom As DataGridViewTextBoxColumn
    Friend WithEvents prenom As DataGridViewTextBoxColumn
    Friend WithEvents age As DataGridViewTextBoxColumn
    Friend WithEvents lbldate As Label
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents ErrorProvider2 As ErrorProvider

End Class
