<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ajoutetudiants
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
        txtnom = New TextBox()
        txtnote = New TextBox()
        txtprenom = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        dgv = New DataGridView()
        btnajout = New Button()
        CType(dgv, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtnom
        ' 
        txtnom.Location = New Point(276, 98)
        txtnom.Name = "txtnom"
        txtnom.Size = New Size(125, 27)
        txtnom.TabIndex = 0
        ' 
        ' txtnote
        ' 
        txtnote.Location = New Point(276, 255)
        txtnote.Name = "txtnote"
        txtnote.Size = New Size(125, 27)
        txtnote.TabIndex = 1
        ' 
        ' txtprenom
        ' 
        txtprenom.Location = New Point(276, 179)
        txtprenom.Name = "txtprenom"
        txtprenom.Size = New Size(125, 27)
        txtprenom.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(127, 101)
        Label1.Name = "Label1"
        Label1.Size = New Size(42, 20)
        Label1.TabIndex = 3
        Label1.Text = "Nom"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(127, 179)
        Label2.Name = "Label2"
        Label2.Size = New Size(60, 20)
        Label2.TabIndex = 4
        Label2.Text = "Prenom"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(127, 255)
        Label3.Name = "Label3"
        Label3.Size = New Size(39, 20)
        Label3.TabIndex = 5
        Label3.Text = "note"
        ' 
        ' dgv
        ' 
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv.Location = New Point(444, 101)
        dgv.Name = "dgv"
        dgv.RowHeadersWidth = 51
        dgv.Size = New Size(300, 188)
        dgv.TabIndex = 6
        ' 
        ' btnajout
        ' 
        btnajout.Location = New Point(230, 344)
        btnajout.Name = "btnajout"
        btnajout.Size = New Size(94, 29)
        btnajout.TabIndex = 7
        btnajout.Text = "ajouter"
        btnajout.UseVisualStyleBackColor = True
        ' 
        ' ajoutetudiants
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnajout)
        Controls.Add(dgv)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtprenom)
        Controls.Add(txtnote)
        Controls.Add(txtnom)
        Name = "ajoutetudiants"
        Text = "ajoutetudiant"
        CType(dgv, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtnom As TextBox
    Friend WithEvents txtnote As TextBox
    Friend WithEvents txtprenom As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents dgv As DataGridView
    Friend WithEvents btnajout As Button

End Class
