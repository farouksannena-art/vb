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
        txta = New TextBox()
        txtb = New TextBox()
        btne = New Button()
        btnm = New Button()
        btnf = New Button()
        btnd = New Button()
        btnp = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        res = New Label()
        SuspendLayout()
        ' 
        ' txta
        ' 
        txta.Location = New Point(189, 130)
        txta.Name = "txta"
        txta.Size = New Size(125, 27)
        txta.TabIndex = 0
        ' 
        ' txtb
        ' 
        txtb.Location = New Point(189, 202)
        txtb.Name = "txtb"
        txtb.Size = New Size(125, 27)
        txtb.TabIndex = 1
        ' 
        ' btne
        ' 
        btne.Location = New Point(220, 273)
        btne.Name = "btne"
        btne.Size = New Size(94, 29)
        btne.TabIndex = 2
        btne.Text = "="
        btne.UseVisualStyleBackColor = True
        ' 
        ' btnm
        ' 
        btnm.Location = New Point(580, 130)
        btnm.Name = "btnm"
        btnm.Size = New Size(75, 23)
        btnm.TabIndex = 4
        btnm.Text = "-"
        btnm.UseVisualStyleBackColor = True
        ' 
        ' btnf
        ' 
        btnf.Location = New Point(580, 238)
        btnf.Name = "btnf"
        btnf.Size = New Size(75, 23)
        btnf.TabIndex = 6
        btnf.Text = "x"
        btnf.UseVisualStyleBackColor = True
        ' 
        ' btnd
        ' 
        btnd.Location = New Point(580, 300)
        btnd.Name = "btnd"
        btnd.Size = New Size(75, 23)
        btnd.TabIndex = 8
        btnd.Text = "/"
        btnd.UseVisualStyleBackColor = True
        ' 
        ' btnp
        ' 
        btnp.Location = New Point(580, 187)
        btnp.Name = "btnp"
        btnp.Size = New Size(75, 23)
        btnp.TabIndex = 10
        btnp.Text = "+"
        btnp.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(340, 51)
        Label1.Name = "Label1"
        Label1.Size = New Size(107, 20)
        Label1.TabIndex = 11
        Label1.Text = "CALCULATRICE"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(98, 131)
        Label2.Name = "Label2"
        Label2.Size = New Size(17, 20)
        Label2.TabIndex = 12
        Label2.Text = "a"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(98, 209)
        Label3.Name = "Label3"
        Label3.Size = New Size(18, 20)
        Label3.TabIndex = 13
        Label3.Text = "b"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(98, 282)
        Label4.Name = "Label4"
        Label4.Size = New Size(0, 20)
        Label4.TabIndex = 14
        ' 
        ' res
        ' 
        res.AutoSize = True
        res.Location = New Point(99, 284)
        res.Name = "res"
        res.Size = New Size(0, 20)
        res.TabIndex = 15
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(res)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnp)
        Controls.Add(btnd)
        Controls.Add(btnf)
        Controls.Add(btnm)
        Controls.Add(btne)
        Controls.Add(txtb)
        Controls.Add(txta)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txta As TextBox
    Friend WithEvents txtb As TextBox
    Friend WithEvents btne As Button
    Friend WithEvents btnm As Button
    Friend WithEvents btnf As Button
    Friend WithEvents btnd As Button
    Friend WithEvents btnp As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents res As Label

End Class
