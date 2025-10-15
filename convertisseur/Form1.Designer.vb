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
        btnc = New Button()
        Label1 = New Label()
        btnr = New Button()
        res = New Label()
        txt = New TextBox()
        SuspendLayout()
        ' 
        ' btnc
        ' 
        btnc.Location = New Point(542, 147)
        btnc.Name = "btnc"
        btnc.Size = New Size(94, 29)
        btnc.TabIndex = 0
        btnc.Text = "convertir"
        btnc.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(302, 41)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 20)
        Label1.TabIndex = 1
        Label1.Text = "convertisseur"
        ' 
        ' btnr
        ' 
        btnr.Location = New Point(542, 232)
        btnr.Name = "btnr"
        btnr.Size = New Size(94, 29)
        btnr.TabIndex = 2
        btnr.Text = "reset"
        btnr.UseVisualStyleBackColor = True
        ' 
        ' res
        ' 
        res.AutoSize = True
        res.Location = New Point(244, 354)
        res.Name = "res"
        res.Size = New Size(0, 20)
        res.TabIndex = 3
        ' 
        ' txt
        ' 
        txt.Location = New Point(119, 149)
        txt.Name = "txt"
        txt.Size = New Size(125, 27)
        txt.TabIndex = 4
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(txt)
        Controls.Add(res)
        Controls.Add(btnr)
        Controls.Add(Label1)
        Controls.Add(btnc)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnc As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents btnr As Button
    Friend WithEvents res As Label
    Friend WithEvents txt As TextBox

End Class
