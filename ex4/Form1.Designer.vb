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
        Label1 = New Label()
        Label2 = New Label()
        txtph = New TextBox()
        btnmaj = New Button()
        btnl = New Button()
        btnmin = New Button()
        btnr = New Button()
        btnd = New Button()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        txtres = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(203, 51)
        Label1.Name = "Label1"
        Label1.Size = New Size(294, 38)
        Label1.TabIndex = 0
        Label1.Text = "Analyse d'une chaine"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(86, 136)
        Label2.Name = "Label2"
        Label2.Size = New Size(126, 20)
        Label2.TabIndex = 1
        Label2.Text = "entrez une phrase"
        ' 
        ' txtph
        ' 
        txtph.Location = New Point(251, 137)
        txtph.Name = "txtph"
        txtph.Size = New Size(125, 27)
        txtph.TabIndex = 2
        ' 
        ' btnmaj
        ' 
        btnmaj.Location = New Point(137, 214)
        btnmaj.Name = "btnmaj"
        btnmaj.Size = New Size(94, 29)
        btnmaj.TabIndex = 3
        btnmaj.Text = "Majuscule"
        btnmaj.UseVisualStyleBackColor = True
        ' 
        ' btnl
        ' 
        btnl.Location = New Point(392, 214)
        btnl.Name = "btnl"
        btnl.Size = New Size(94, 29)
        btnl.TabIndex = 4
        btnl.Text = "Longeur"
        btnl.UseVisualStyleBackColor = True
        ' 
        ' btnmin
        ' 
        btnmin.Location = New Point(263, 214)
        btnmin.Name = "btnmin"
        btnmin.Size = New Size(94, 29)
        btnmin.TabIndex = 5
        btnmin.Text = "Minuscules"
        btnmin.UseVisualStyleBackColor = True
        ' 
        ' btnr
        ' 
        btnr.Location = New Point(263, 277)
        btnr.Name = "btnr"
        btnr.Size = New Size(94, 29)
        btnr.TabIndex = 6
        btnr.Text = "Remplacer"
        btnr.UseVisualStyleBackColor = True
        ' 
        ' btnd
        ' 
        btnd.Location = New Point(137, 277)
        btnd.Name = "btnd"
        btnd.Size = New Size(94, 29)
        btnd.TabIndex = 7
        btnd.Text = "Decouper"
        btnd.UseVisualStyleBackColor = True
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.ImageScalingSize = New Size(20, 20)
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' txtres
        ' 
        txtres.Location = New Point(156, 360)
        txtres.Name = "txtres"
        txtres.Size = New Size(125, 27)
        txtres.TabIndex = 9
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(txtres)
        Controls.Add(btnd)
        Controls.Add(btnr)
        Controls.Add(btnmin)
        Controls.Add(btnl)
        Controls.Add(btnmaj)
        Controls.Add(txtph)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtph As TextBox
    Friend WithEvents btnmaj As Button
    Friend WithEvents btnl As Button
    Friend WithEvents btnmin As Button
    Friend WithEvents btnr As Button
    Friend WithEvents btnd As Button
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents txtres As TextBox

End Class
