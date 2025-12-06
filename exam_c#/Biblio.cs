using System;
using System.Collections.Generic;
using System.IO; 

public class Biblio {
    public List<Document> docs = new List<Document>();

    public void AjouterDocument(Document d){
        foreach (Document s in docs){
            if(s.Id == d.Id){
                Console.WriteLine("document deja existe");
                return;
            }
        }
        docs.Add(d);
        Console.WriteLine($" {d.Titre} est ajouté ");
    }

    public void SupprimerDocument(Guid id){
        Document d = null;
        for (int i =0;i<docs.Count;i++){
            if(docs[i].Id == id){
                d = docs[i];
                docs.Remove(docs[i]);
                Console.WriteLine($"document {d.Titre} supprimé");
                return;     
            }
        }
        throw new DocumentNonTrouveException($"Document avec ID {id} non trouvé!");
    }

    public List<Document> Rechercher(String mot){
        List<Document> l = new List<Document>();
        String test = mot.ToLower();
        foreach(Document d in docs){
            if(d.Titre.ToLower().Contains(test) || d.Auteur.ToLower().Contains(test) ){
                l.Add(d);
                
            }
        }
        if(l.Count ==0){
            throw new DocumentNonTrouveException($"Aucun document contenant '{mot}' trouvé.");
        }
  
        return l;
    
    
    }

   public void AfficherTous(){
        if (docs.Count == 0)
        {
            Console.WriteLine("La bibliothèque est vide!");
            return;
        }
        
        Console.WriteLine($"\n=== Liste de tous les documents ({docs.Count}) ===");
        
        foreach (Document d in docs)
        {
            d.AfficherDetails();
            Console.WriteLine("---------------");
        }
        
        Console.WriteLine("================================\n");
    }

    public void Sauvegarder(string cheminFichier){
        try
        {
            using (StreamWriter writer = new StreamWriter(cheminFichier))
            {
                foreach (Document doc in docs)
                {
                    if (doc is Livre livre)
                    {
                        writer.WriteLine($"Livre,{doc.Id},{doc.Titre},{doc.Auteur},{doc.Annee},{livre.NombrePages}");
                    }
                    else if (doc is Magazine magazine)
                    {
                        writer.WriteLine($"Magazine,{doc.Id},{doc.Titre},{doc.Auteur},{doc.Annee},{magazine.Numero}");
                    }
                    else if (doc is Documentpdf pdf)
                    {
                        writer.WriteLine($"DocumentPDF,{doc.Id},{doc.Titre},{doc.Auteur},{doc.Annee},{pdf.Taille}");
                    }
                }
            }
            Console.WriteLine($"✅ Sauvegardé: {docs.Count} documents dans '{cheminFichier}'");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erreur sauvegarde: {ex.Message}");
            throw;
        }
    }

     public void Charger(string cheminFichier){
        try
        {
            docs.Clear();  
            
            using (StreamReader reader = new StreamReader(cheminFichier))
            {
                string ligne;
                while ((ligne = reader.ReadLine()) != null)
                {
                    string[] parts = ligne.Split(',');
                    
                    if (parts.Length < 5) continue;
                    
                    string type = parts[0];
                    Guid id = Guid.Parse(parts[1]);
                    string titre = parts[2];
                    string auteur = parts[3];
                    int annee = int.Parse(parts[4]);
                    
                    switch (type)
                    {
                        case "Livre":
                            int pages = int.Parse(parts[5]);
                            docs.Add(new Livre(id, titre, auteur, annee, pages));
                            break;
                        case "Magazine":
                            int numero = int.Parse(parts[5]);
                            docs.Add(new Magazine(id, titre, auteur, annee, numero));
                            break;
                        case "DocumentPDF":
                            double taille = double.Parse(parts[5]);
                            docs.Add(new Documentpdf(id, titre, auteur, annee, taille));
                            break;
                    }
                }
            }
            Console.WriteLine($"✅ Chargé: {docs.Count} documents depuis '{cheminFichier}'");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"❌ Fichier '{cheminFichier}' non trouvé!");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erreur chargement: {ex.Message}");
            throw;
        }
    }
}