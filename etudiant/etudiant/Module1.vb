Module Etudiant
    Public Structure Etudiants
        Dim nom As String
        Dim prenom As String
        Dim note As Double
    End Structure
    Public listeEtudiant As New List(Of Etudiants)
    Function ajouter(E As Etudiants)
        If Not existe(E.nom) Then
            listeEtudiant.Add(E)
            MsgBox("ajout avec succes" & listeEtudiant.Count())
        End If
        If existe(E.nom) Then
            MsgBox("le nom existe deja")
        End If

    End Function
    Function existe(ch As String)
        Dim test As Boolean = False
        For Each et As Etudiants In listeEtudiant
            If et.nom = ch Then
                test = True
            End If
        Next
    End Function
End Module
