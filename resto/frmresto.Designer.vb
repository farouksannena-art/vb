<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmresto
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
        GroupBox1 = New GroupBox()
        rdb = New RadioButton()
        rdpa = New RadioButton()
        rdp = New RadioButton()
        chkfromage = New CheckBox()
        chkfr = New CheckBox()
        chkd = New CheckBox()
        grp = New GroupBox()
        listb = New ListBox()
        Boisson = New Label()
        Label1 = New Label()
        btnc = New Button()
        btna = New Button()
        res = New Label()
        GroupBox1.SuspendLayout()
        grp.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(rdb)
        GroupBox1.Controls.Add(rdpa)
        GroupBox1.Controls.Add(rdp)
        GroupBox1.Location = New Point(57, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(154, 177)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Choix de plat"
        ' 
        ' rdb
        ' 
        rdb.AutoSize = True
        rdb.Location = New Point(7, 99)
        rdb.Name = "rdb"
        rdb.Size = New Size(74, 24)
        rdb.TabIndex = 1
        rdb.TabStop = True
        rdb.Text = "Burger"
        rdb.UseVisualStyleBackColor = True
        ' 
        ' rdpa
        ' 
        rdpa.AutoSize = True
        rdpa.Location = New Point(7, 147)
        rdpa.Name = "rdpa"
        rdpa.Size = New Size(64, 24)
        rdpa.TabIndex = 2
        rdpa.TabStop = True
        rdpa.Text = "Pates"
        rdpa.UseVisualStyleBackColor = True
        ' 
        ' rdp
        ' 
        rdp.AutoSize = True
        rdp.Location = New Point(7, 58)
        rdp.Name = "rdp"
        rdp.Size = New Size(64, 24)
        rdp.TabIndex = 0
        rdp.TabStop = True
        rdp.Text = "Pizza"
        rdp.UseVisualStyleBackColor = True
        ' 
        ' chkfromage
        ' 
        chkfromage.AutoSize = True
        chkfromage.Location = New Point(6, 45)
        chkfromage.Name = "chkfromage"
        chkfromage.Size = New Size(90, 24)
        chkfromage.TabIndex = 1
        chkfromage.Text = "Fromage"
        chkfromage.UseVisualStyleBackColor = True
        ' 
        ' chkfr
        ' 
        chkfr.AutoSize = True
        chkfr.Location = New Point(6, 93)
        chkfr.Name = "chkfr"
        chkfr.Size = New Size(66, 24)
        chkfr.TabIndex = 2
        chkfr.Text = "Frites"
        chkfr.UseVisualStyleBackColor = True
        ' 
        ' chkd
        ' 
        chkd.AutoSize = True
        chkd.Location = New Point(6, 146)
        chkd.Name = "chkd"
        chkd.Size = New Size(80, 24)
        chkd.TabIndex = 3
        chkd.Text = "Dessert"
        chkd.UseVisualStyleBackColor = True
        ' 
        ' grp
        ' 
        grp.Controls.Add(chkfromage)
        grp.Controls.Add(chkfr)
        grp.Controls.Add(chkd)
        grp.Location = New Point(60, 234)
        grp.Name = "grp"
        grp.Size = New Size(151, 186)
        grp.TabIndex = 4
        grp.TabStop = False
        grp.Text = "Fromage"
        ' 
        ' listb
        ' 
        listb.FormattingEnabled = True
        listb.Location = New Point(501, 50)
        listb.Name = "listb"
        listb.Size = New Size(177, 44)
        listb.TabIndex = 5
        ' 
        ' Boisson
        ' 
        Boisson.AutoSize = True
        Boisson.Location = New Point(365, 59)
        Boisson.Name = "Boisson"
        Boisson.Size = New Size(60, 20)
        Boisson.TabIndex = 6
        Boisson.Text = "Boisson"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(372, 169)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 20)
        Label1.TabIndex = 7
        Label1.Text = "Facture"
        ' 
        ' btnc
        ' 
        btnc.Location = New Point(385, 296)
        btnc.Name = "btnc"
        btnc.Size = New Size(94, 29)
        btnc.TabIndex = 8
        btnc.Text = "Commande"
        btnc.UseVisualStyleBackColor = True
        ' 
        ' btna
        ' 
        btna.Location = New Point(547, 296)
        btna.Name = "btna"
        btna.Size = New Size(94, 29)
        btna.TabIndex = 9
        btna.Text = "annuler"
        btna.UseVisualStyleBackColor = True
        ' 
        ' res
        ' 
        res.AutoSize = True
        res.Location = New Point(493, 168)
        res.Name = "res"
        res.Size = New Size(0, 20)
        res.TabIndex = 10
        ' 
        ' frmresto
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(res)
        Controls.Add(btna)
        Controls.Add(btnc)
        Controls.Add(Label1)
        Controls.Add(Boisson)
        Controls.Add(listb)
        Controls.Add(grp)
        Controls.Add(GroupBox1)
        Name = "frmresto"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        grp.ResumeLayout(False)
        grp.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rdb As RadioButton
    Friend WithEvents rdpa As RadioButton
    Friend WithEvents rdp As RadioButton
    Friend WithEvents chkfromage As CheckBox
    Friend WithEvents chkfr As CheckBox
    Friend WithEvents chkd As CheckBox
    Friend WithEvents grp As GroupBox
    Friend WithEvents listb As ListBox
    Friend WithEvents Boisson As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnc As Button
    Friend WithEvents btna As Button
    Friend WithEvents res As Label

End Class
