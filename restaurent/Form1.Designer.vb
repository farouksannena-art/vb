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
        Label1 = New Label()
        Label2 = New Label()
        res = New Label()
        btnc = New Button()
        btne = New Button()
        chkburger = New CheckBox()
        chkfrites = New CheckBox()
        chkboisson = New CheckBox()
        chkdessert = New CheckBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(298, 54)
        Label1.Name = "Label1"
        Label1.Size = New Size(75, 20)
        Label1.TabIndex = 0
        Label1.Text = "restaurent"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(110, 325)
        Label2.Name = "Label2"
        Label2.Size = New Size(86, 20)
        Label2.TabIndex = 1
        Label2.Text = "votre totale"
        ' 
        ' res
        ' 
        res.AutoSize = True
        res.Location = New Point(287, 325)
        res.Name = "res"
        res.Size = New Size(0, 20)
        res.TabIndex = 2
        ' 
        ' btnc
        ' 
        btnc.Location = New Point(543, 318)
        btnc.Name = "btnc"
        btnc.Size = New Size(94, 29)
        btnc.TabIndex = 3
        btnc.Text = "calculer"
        btnc.UseVisualStyleBackColor = True
        ' 
        ' btne
        ' 
        btne.Location = New Point(543, 239)
        btne.Name = "btne"
        btne.Size = New Size(94, 33)
        btne.TabIndex = 4
        btne.Text = "effacer"
        btne.UseVisualStyleBackColor = True
        ' 
        ' chkburger
        ' 
        chkburger.AutoSize = True
        chkburger.Location = New Point(110, 106)
        chkburger.Name = "chkburger"
        chkburger.Size = New Size(75, 24)
        chkburger.TabIndex = 5
        chkburger.Text = "Burger"
        chkburger.UseVisualStyleBackColor = True
        ' 
        ' chkfrites
        ' 
        chkfrites.AutoSize = True
        chkfrites.Location = New Point(110, 164)
        chkfrites.Name = "chkfrites"
        chkfrites.Size = New Size(66, 24)
        chkfrites.TabIndex = 6
        chkfrites.Text = "Frites"
        chkfrites.UseVisualStyleBackColor = True
        ' 
        ' chkboisson
        ' 
        chkboisson.AutoSize = True
        chkboisson.Location = New Point(108, 220)
        chkboisson.Name = "chkboisson"
        chkboisson.Size = New Size(82, 24)
        chkboisson.TabIndex = 7
        chkboisson.Text = "Boisson"
        chkboisson.UseVisualStyleBackColor = True
        ' 
        ' chkdessert
        ' 
        chkdessert.AutoSize = True
        chkdessert.Location = New Point(110, 274)
        chkdessert.Name = "chkdessert"
        chkdessert.Size = New Size(80, 24)
        chkdessert.TabIndex = 8
        chkdessert.Text = "Dessert"
        chkdessert.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(chkdessert)
        Controls.Add(chkboisson)
        Controls.Add(chkfrites)
        Controls.Add(chkburger)
        Controls.Add(btne)
        Controls.Add(btnc)
        Controls.Add(res)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents res As Label
    Friend WithEvents btnc As Button
    Friend WithEvents btne As Button
    Friend WithEvents chkburger As CheckBox
    Friend WithEvents chkfrites As CheckBox
    Friend WithEvents chkboisson As CheckBox
    Friend WithEvents chkdessert As CheckBox

End Class
