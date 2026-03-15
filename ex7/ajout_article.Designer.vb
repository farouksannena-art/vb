<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ajout_article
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
        txtc = New TextBox()
        txtq = New TextBox()
        txtp = New TextBox()
        txtd = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        btna = New Button()
        btne = New Button()
        af = New Button()
        SuspendLayout()
        ' 
        ' txtc
        ' 
        txtc.Location = New Point(448, 54)
        txtc.Name = "txtc"
        txtc.Size = New Size(125, 27)
        txtc.TabIndex = 0
        ' 
        ' txtq
        ' 
        txtq.Location = New Point(448, 271)
        txtq.Name = "txtq"
        txtq.Size = New Size(125, 27)
        txtq.TabIndex = 1
        ' 
        ' txtp
        ' 
        txtp.Location = New Point(448, 189)
        txtp.Name = "txtp"
        txtp.Size = New Size(125, 27)
        txtp.TabIndex = 2
        ' 
        ' txtd
        ' 
        txtd.Location = New Point(448, 127)
        txtd.Name = "txtd"
        txtd.Size = New Size(125, 27)
        txtd.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Simple Bold Jut Out", 10.8F)
        Label1.Location = New Point(334, 61)
        Label1.Name = "Label1"
        Label1.Size = New Size(51, 26)
        Label1.TabIndex = 4
        Label1.Text = "code"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Simple Bold Jut Out", 10.8F)
        Label2.Location = New Point(289, 134)
        Label2.Name = "Label2"
        Label2.Size = New Size(104, 26)
        Label2.TabIndex = 5
        Label2.Text = "designation"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Simple Bold Jut Out", 10.8F)
        Label3.Location = New Point(334, 196)
        Label3.Name = "Label3"
        Label3.Size = New Size(41, 26)
        Label3.TabIndex = 6
        Label3.Text = "prix"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Simple Bold Jut Out", 10.8F)
        Label4.Location = New Point(309, 278)
        Label4.Name = "Label4"
        Label4.Size = New Size(71, 26)
        Label4.TabIndex = 7
        Label4.Text = "quantie"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Simple Bold Jut Out", 10.8F)
        Label5.Location = New Point(348, 18)
        Label5.Name = "Label5"
        Label5.Size = New Size(56, 26)
        Label5.TabIndex = 8
        Label5.Text = "artcle"
        ' 
        ' btna
        ' 
        btna.Location = New Point(83, 358)
        btna.Name = "btna"
        btna.Size = New Size(94, 29)
        btna.TabIndex = 9
        btna.Text = "ajout"
        btna.UseVisualStyleBackColor = True
        ' 
        ' btne
        ' 
        btne.Location = New Point(282, 358)
        btne.Name = "btne"
        btne.Size = New Size(94, 29)
        btne.TabIndex = 10
        btne.Text = "effacer"
        btne.UseVisualStyleBackColor = True
        ' 
        ' af
        ' 
        af.Location = New Point(463, 359)
        af.Name = "af"
        af.Size = New Size(94, 29)
        af.TabIndex = 11
        af.Text = "affiche"
        af.UseVisualStyleBackColor = True
        ' 
        ' ajout_article
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(af)
        Controls.Add(btne)
        Controls.Add(btna)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtd)
        Controls.Add(txtp)
        Controls.Add(txtq)
        Controls.Add(txtc)
        Name = "ajout_article"
        Text = "ajout article"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtc As TextBox
    Friend WithEvents txtq As TextBox
    Friend WithEvents txtp As TextBox
    Friend WithEvents txtd As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btna As Button
    Friend WithEvents btne As Button
    Friend WithEvents af As Button

End Class
