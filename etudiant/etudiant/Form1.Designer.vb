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
        Textb1 = New TextBox()
        TextB2 = New TextBox()
        TextB3 = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        BtnAjouter = New Button()
        BtnAfficher = New Button()
        BtnAnnuler = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        NumericUpDown1 = New NumericUpDown()
        DataGridView1 = New DataGridView()
        nom = New DataGridViewTextBoxColumn()
        prenom = New DataGridViewTextBoxColumn()
        note = New DataGridViewTextBoxColumn()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Textb1
        ' 
        Textb1.Location = New Point(200, 145)
        Textb1.Name = "Textb1"
        Textb1.Size = New Size(163, 27)
        Textb1.TabIndex = 0
        ' 
        ' TextB2
        ' 
        TextB2.Location = New Point(200, 192)
        TextB2.Name = "TextB2"
        TextB2.Size = New Size(163, 27)
        TextB2.TabIndex = 1
        ' 
        ' TextB3
        ' 
        TextB3.Location = New Point(200, 247)
        TextB3.Name = "TextB3"
        TextB3.Size = New Size(163, 27)
        TextB3.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(130, 148)
        Label1.Name = "Label1"
        Label1.Size = New Size(39, 20)
        Label1.TabIndex = 3
        Label1.Text = "nom"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(121, 195)
        Label2.Name = "Label2"
        Label2.Size = New Size(61, 20)
        Label2.TabIndex = 4
        Label2.Text = "prenom"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(130, 250)
        Label3.Name = "Label3"
        Label3.Size = New Size(39, 20)
        Label3.TabIndex = 5
        Label3.Text = "note"
        ' 
        ' BtnAjouter
        ' 
        BtnAjouter.Location = New Point(121, 325)
        BtnAjouter.Name = "BtnAjouter"
        BtnAjouter.Size = New Size(94, 29)
        BtnAjouter.TabIndex = 6
        BtnAjouter.Text = "Ajouter"
        BtnAjouter.UseVisualStyleBackColor = True
        ' 
        ' BtnAfficher
        ' 
        BtnAfficher.Location = New Point(221, 325)
        BtnAfficher.Name = "BtnAfficher"
        BtnAfficher.Size = New Size(94, 29)
        BtnAfficher.TabIndex = 7
        BtnAfficher.Text = "Afficher"
        BtnAfficher.UseVisualStyleBackColor = True
        ' 
        ' BtnAnnuler
        ' 
        BtnAnnuler.Location = New Point(321, 325)
        BtnAnnuler.Name = "BtnAnnuler"
        BtnAnnuler.Size = New Size(94, 29)
        BtnAnnuler.TabIndex = 9
        BtnAnnuler.Text = "Annuler"
        BtnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(200, 372)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(150, 27)
        NumericUpDown1.TabIndex = 10
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {nom, prenom, note})
        DataGridView1.Location = New Point(394, 103)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(376, 194)
        DataGridView1.TabIndex = 11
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
        ' note
        ' 
        note.HeaderText = "note"
        note.MinimumWidth = 6
        note.Name = "note"
        note.Width = 125
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(DataGridView1)
        Controls.Add(NumericUpDown1)
        Controls.Add(BtnAnnuler)
        Controls.Add(BtnAfficher)
        Controls.Add(BtnAjouter)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(TextB3)
        Controls.Add(TextB2)
        Controls.Add(Textb1)
        Name = "Form1"
        Text = "Form1"
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Textb1 As TextBox
    Friend WithEvents TextB2 As TextBox
    Friend WithEvents TextB3 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents BtnAjouter As Button
    Friend WithEvents BtnAfficher As Button
    Friend WithEvents BtnAnnuler As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents nom As DataGridViewTextBoxColumn
    Friend WithEvents prenom As DataGridViewTextBoxColumn
    Friend WithEvents note As DataGridViewTextBoxColumn

End Class
