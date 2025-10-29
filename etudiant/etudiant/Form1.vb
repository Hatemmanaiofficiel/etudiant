Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub BtnAjouter_Click(sender As Object, e As EventArgs) Handles BtnAjouter.Click
        Dim nom As String
        Dim prenom As String
        Dim note As Double
        Dim test As Boolean = True

        nom = Textb1.Text.Trim()
        prenom = TextB2.Text.Trim()
        note = TextB3.Text

        If nom = " " Then
            ErrorProvider1.SetError(Textb1, "veuillez indiquer le nom.")
            test = False
        End If

        If prenom = " " Then
            ErrorProvider1.SetError(TextB2, "veuillez indiquer le nom.")
            test = False
        End If

        If note = " " Then
            ErrorProvider1.SetError(TextB3, "veuillez indiquer le nom.")
            test = False
        End If

        If Not Double.TryParse(TextB3.Text, note) Then
            ErrorProvider1.SetError(TextB3, "entrer une note numerique.")
        End If

        If note > 20 Or note < 0 Then
            ErrorProvider1.SetError(TextB3, "entrer une note entre 0 et 20.")
        End If


    End Sub

    Private Sub TextB3_TextChanged(sender As Object, e As EventArgs) Handles TextB3.TextChanged

    End Sub

    Private Sub TextB3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextB3.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso
       e.KeyChar <> "." Then
            e.Handled = True
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub BtnAfficher_Click(sender As Object, e As EventArgs) Handles BtnAfficher.Click
        If listeEtudiant.Count = 0 Then
            MessageBox.Show("aucun etudiant enrigestrer", "information")
            Exit Sub
        End If
        For Each et As Etudiants In listeEtudiant
            DataGridView1.Rows.Add(et.nom, et.prenom, et.note)
        Next
    End Sub
End Class
