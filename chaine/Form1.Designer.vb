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
        Label3 = New Label()
        txtd = New TextBox()
        btnc = New Button()
        btnr = New Button()
        res = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.HotTrack
        Label1.Location = New Point(231, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(314, 41)
        Label1.TabIndex = 0
        Label1.Text = "Convertisseur en dinar"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(80, 154)
        Label2.Name = "Label2"
        Label2.Size = New Size(119, 20)
        Label2.TabIndex = 1
        Label2.Text = "Montant en euro"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(80, 231)
        Label3.Name = "Label3"
        Label3.Size = New Size(123, 20)
        Label3.TabIndex = 2
        Label3.Text = "montant en dianr"
        ' 
        ' txtd
        ' 
        txtd.Location = New Point(231, 147)
        txtd.Name = "txtd"
        txtd.Size = New Size(125, 27)
        txtd.TabIndex = 3
        ' 
        ' btnc
        ' 
        btnc.Location = New Point(487, 145)
        btnc.Name = "btnc"
        btnc.Size = New Size(94, 29)
        btnc.TabIndex = 4
        btnc.Text = "Convertir"
        btnc.UseVisualStyleBackColor = True
        ' 
        ' btnr
        ' 
        btnr.Location = New Point(487, 231)
        btnr.Name = "btnr"
        btnr.Size = New Size(94, 29)
        btnr.TabIndex = 5
        btnr.Text = "Reset"
        btnr.UseVisualStyleBackColor = True
        ' 
        ' res
        ' 
        res.AutoSize = True
        res.Location = New Point(234, 231)
        res.Name = "res"
        res.Size = New Size(0, 20)
        res.TabIndex = 6
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(res)
        Controls.Add(btnr)
        Controls.Add(btnc)
        Controls.Add(txtd)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "convertisseur"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtd As TextBox
    Friend WithEvents btnc As Button
    Friend WithEvents btnr As Button
    Friend WithEvents res As Label

End Class
