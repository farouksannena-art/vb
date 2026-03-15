<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class gestionhoraire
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
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        cbligne = New ComboBox()
        cbdepart = New ComboBox()
        cbarrive = New ComboBox()
        GroupBox1 = New GroupBox()
        chkbus = New CheckBox()
        chkwifi = New CheckBox()
        chkclima = New CheckBox()
        GroupBox2 = New GroupBox()
        ednocturne = New RadioButton()
        rdexpress = New RadioButton()
        rdregulier = New RadioButton()
        dgv = New DataGridView()
        ligne = New DataGridViewTextBoxColumn()
        depart = New DataGridViewTextBoxColumn()
        arrive = New DataGridViewTextBoxColumn()
        heuredepart = New DataGridViewTextBoxColumn()
        heurearrive = New DataGridViewTextBoxColumn()
        places = New DataGridViewTextBoxColumn()
        options = New DataGridViewTextBoxColumn()
        hdeprat = New DateTimePicker()
        harrive = New DateTimePicker()
        NumericUpDown1 = New NumericUpDown()
        btnajout = New Button()
        btnsupp = New Button()
        btnmodifier = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        CType(dgv, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(333, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(191, 20)
        Label1.TabIndex = 0
        Label1.Text = "Gestion des horaires de Bus"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(72, 72)
        Label2.Name = "Label2"
        Label2.Size = New Size(45, 20)
        Label2.TabIndex = 1
        Label2.Text = "Ligne"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(543, 106)
        Label3.Name = "Label3"
        Label3.Size = New Size(53, 20)
        Label3.TabIndex = 2
        Label3.Text = "Label3"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(72, 133)
        Label4.Name = "Label4"
        Label4.Size = New Size(87, 20)
        Label4.TabIndex = 3
        Label4.Text = "ville depart:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(72, 185)
        Label5.Name = "Label5"
        Label5.Size = New Size(80, 20)
        Label5.TabIndex = 4
        Label5.Text = "ville arrive:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(72, 236)
        Label6.Name = "Label6"
        Label6.Size = New Size(101, 20)
        Label6.TabIndex = 5
        Label6.Text = "heure depart :"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(72, 291)
        Label7.Name = "Label7"
        Label7.Size = New Size(94, 20)
        Label7.TabIndex = 6
        Label7.Text = "heure arrive :"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(520, 234)
        Label8.Name = "Label8"
        Label8.Size = New Size(50, 20)
        Label8.TabIndex = 7
        Label8.Text = "Places"
        ' 
        ' cbligne
        ' 
        cbligne.FormattingEnabled = True
        cbligne.Items.AddRange(New Object() {"Bizerte", "Manzel Abderrahmen", "Manzel Jemil"})
        cbligne.Location = New Point(231, 64)
        cbligne.Name = "cbligne"
        cbligne.Size = New Size(151, 28)
        cbligne.TabIndex = 8
        ' 
        ' cbdepart
        ' 
        cbdepart.FormattingEnabled = True
        cbdepart.Items.AddRange(New Object() {"Bizerte", "Manzel Abderrahmen", "Manzel Jemil"})
        cbdepart.Location = New Point(231, 123)
        cbdepart.Name = "cbdepart"
        cbdepart.Size = New Size(151, 28)
        cbdepart.TabIndex = 9
        ' 
        ' cbarrive
        ' 
        cbarrive.FormattingEnabled = True
        cbarrive.Location = New Point(231, 175)
        cbarrive.Name = "cbarrive"
        cbarrive.Size = New Size(151, 28)
        cbarrive.TabIndex = 10
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(chkbus)
        GroupBox1.Controls.Add(chkwifi)
        GroupBox1.Controls.Add(chkclima)
        GroupBox1.Location = New Point(839, 64)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(250, 125)
        GroupBox1.TabIndex = 11
        GroupBox1.TabStop = False
        GroupBox1.Text = "options"
        ' 
        ' chkbus
        ' 
        chkbus.AutoSize = True
        chkbus.Location = New Point(6, 101)
        chkbus.Name = "chkbus"
        chkbus.Size = New Size(108, 24)
        chkbus.TabIndex = 2
        chkbus.Text = "bus a etage"
        chkbus.UseVisualStyleBackColor = True
        ' 
        ' chkwifi
        ' 
        chkwifi.AutoSize = True
        chkwifi.Location = New Point(6, 65)
        chkwifi.Name = "chkwifi"
        chkwifi.Size = New Size(60, 24)
        chkwifi.TabIndex = 1
        chkwifi.Text = "WiFi"
        chkwifi.UseVisualStyleBackColor = True
        ' 
        ' chkclima
        ' 
        chkclima.AutoSize = True
        chkclima.Location = New Point(8, 28)
        chkclima.Name = "chkclima"
        chkclima.Size = New Size(118, 24)
        chkclima.TabIndex = 0
        chkclima.Text = "Climatisation"
        chkclima.UseVisualStyleBackColor = True
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(ednocturne)
        GroupBox2.Controls.Add(rdexpress)
        GroupBox2.Controls.Add(rdregulier)
        GroupBox2.Location = New Point(853, 254)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(250, 125)
        GroupBox2.TabIndex = 12
        GroupBox2.TabStop = False
        GroupBox2.Text = "type de trajet"
        ' 
        ' ednocturne
        ' 
        ednocturne.AutoSize = True
        ednocturne.Location = New Point(6, 95)
        ednocturne.Name = "ednocturne"
        ednocturne.Size = New Size(88, 24)
        ednocturne.TabIndex = 2
        ednocturne.TabStop = True
        ednocturne.Text = "nocturne"
        ednocturne.UseVisualStyleBackColor = True
        ' 
        ' rdexpress
        ' 
        rdexpress.AutoSize = True
        rdexpress.Location = New Point(6, 65)
        rdexpress.Name = "rdexpress"
        rdexpress.Size = New Size(79, 24)
        rdexpress.TabIndex = 1
        rdexpress.TabStop = True
        rdexpress.Text = "express"
        rdexpress.UseVisualStyleBackColor = True
        ' 
        ' rdregulier
        ' 
        rdregulier.AutoSize = True
        rdregulier.Location = New Point(6, 37)
        rdregulier.Name = "rdregulier"
        rdregulier.Size = New Size(81, 24)
        rdregulier.TabIndex = 0
        rdregulier.TabStop = True
        rdregulier.Text = "regulier"
        rdregulier.UseVisualStyleBackColor = True
        ' 
        ' dgv
        ' 
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv.Columns.AddRange(New DataGridViewColumn() {ligne, depart, arrive, heuredepart, heurearrive, places, options})
        dgv.Location = New Point(25, 346)
        dgv.Name = "dgv"
        dgv.RowHeadersWidth = 51
        dgv.Size = New Size(793, 188)
        dgv.TabIndex = 13
        ' 
        ' ligne
        ' 
        ligne.HeaderText = "ligne"
        ligne.MinimumWidth = 6
        ligne.Name = "ligne"
        ligne.Width = 125
        ' 
        ' depart
        ' 
        depart.HeaderText = "depart"
        depart.MinimumWidth = 6
        depart.Name = "depart"
        depart.Width = 125
        ' 
        ' arrive
        ' 
        arrive.HeaderText = "Arrive"
        arrive.MinimumWidth = 6
        arrive.Name = "arrive"
        arrive.Width = 125
        ' 
        ' heuredepart
        ' 
        heuredepart.HeaderText = "Heure Depart"
        heuredepart.MinimumWidth = 6
        heuredepart.Name = "heuredepart"
        heuredepart.Width = 125
        ' 
        ' heurearrive
        ' 
        heurearrive.HeaderText = "Heure Arrive"
        heurearrive.MinimumWidth = 6
        heurearrive.Name = "heurearrive"
        heurearrive.Width = 125
        ' 
        ' places
        ' 
        places.HeaderText = "Places"
        places.MinimumWidth = 6
        places.Name = "places"
        places.Width = 125
        ' 
        ' options
        ' 
        options.HeaderText = "Options"
        options.MinimumWidth = 6
        options.Name = "options"
        options.Width = 125
        ' 
        ' hdeprat
        ' 
        hdeprat.Format = DateTimePickerFormat.Time
        hdeprat.Location = New Point(221, 234)
        hdeprat.Name = "hdeprat"
        hdeprat.Size = New Size(250, 27)
        hdeprat.TabIndex = 14
        ' 
        ' harrive
        ' 
        harrive.Format = DateTimePickerFormat.Time
        harrive.Location = New Point(221, 291)
        harrive.Name = "harrive"
        harrive.Size = New Size(250, 27)
        harrive.TabIndex = 15
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(590, 236)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(150, 27)
        NumericUpDown1.TabIndex = 16
        ' 
        ' btnajout
        ' 
        btnajout.Location = New Point(870, 417)
        btnajout.Name = "btnajout"
        btnajout.Size = New Size(94, 29)
        btnajout.TabIndex = 17
        btnajout.Text = "ajouter"
        btnajout.UseVisualStyleBackColor = True
        ' 
        ' btnsupp
        ' 
        btnsupp.Location = New Point(1111, 417)
        btnsupp.Name = "btnsupp"
        btnsupp.Size = New Size(94, 29)
        btnsupp.TabIndex = 18
        btnsupp.Text = "supprimer"
        btnsupp.UseVisualStyleBackColor = True
        ' 
        ' btnmodifier
        ' 
        btnmodifier.Location = New Point(995, 417)
        btnmodifier.Name = "btnmodifier"
        btnmodifier.Size = New Size(94, 29)
        btnmodifier.TabIndex = 19
        btnmodifier.Text = "modifier"
        btnmodifier.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' gestionhoraire
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1274, 546)
        Controls.Add(btnmodifier)
        Controls.Add(btnsupp)
        Controls.Add(btnajout)
        Controls.Add(NumericUpDown1)
        Controls.Add(harrive)
        Controls.Add(hdeprat)
        Controls.Add(dgv)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(cbarrive)
        Controls.Add(cbdepart)
        Controls.Add(cbligne)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "gestionhoraire"
        Text = "gestionhoraire"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        CType(dgv, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents cbligne As ComboBox
    Friend WithEvents cbdepart As ComboBox
    Friend WithEvents cbarrive As ComboBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents chkbus As CheckBox
    Friend WithEvents chkwifi As CheckBox
    Friend WithEvents chkclima As CheckBox
    Friend WithEvents ednocturne As RadioButton
    Friend WithEvents rdexpress As RadioButton
    Friend WithEvents rdregulier As RadioButton
    Friend WithEvents dgv As DataGridView
    Friend WithEvents hdeprat As DateTimePicker
    Friend WithEvents harrive As DateTimePicker
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents btnajout As Button
    Friend WithEvents btnsupp As Button
    Public WithEvents btnmodifier As Button
    Friend WithEvents ligne As DataGridViewTextBoxColumn
    Friend WithEvents depart As DataGridViewTextBoxColumn
    Friend WithEvents arrive As DataGridViewTextBoxColumn
    Friend WithEvents heuredepart As DataGridViewTextBoxColumn
    Friend WithEvents heurearrive As DataGridViewTextBoxColumn
    Friend WithEvents places As DataGridViewTextBoxColumn
    Friend WithEvents options As DataGridViewTextBoxColumn
    Friend WithEvents Button3 As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider

End Class
