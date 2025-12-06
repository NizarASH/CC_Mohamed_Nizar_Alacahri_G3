using System;

class Program
{
    static void Main(string[] args)
    {
        Biblio bibliotheque = new Biblio();
        
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== MENU BIBLIOTHEQUE ===");
            Console.WriteLine("1. Ajouter document");
            Console.WriteLine("2. Afficher tous");
            Console.WriteLine("3. Rechercher");
            Console.WriteLine("4. Supprimer");
            Console.WriteLine("5. Sauvegarder");
            Console.WriteLine("6. Charger");
            Console.WriteLine("7. Quitter");
            Console.Write("Choix: ");
            
            string choix = Console.ReadLine();
            Console.WriteLine();
            
            try
            {
                switch (choix)
                {
                    case "1": Ajouter(bibliotheque); break;
                    case "2": bibliotheque.AfficherTous(); break;
                    case "3": Rechercher(bibliotheque); break;
                    case "4": Supprimer(bibliotheque); break;
                    case "5": Sauvegarder(bibliotheque); break;
                    case "6": Charger(bibliotheque); break;
                    case "7": return;
                    default: Console.WriteLine("Choix invalide!"); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur: {ex.Message}");
            }
            
            Console.WriteLine("\nAppuyez sur une touche...");
            Console.ReadKey();
        }
    }
    
    static void Ajouter(Biblio b)
    {
        Console.Write("Type (1=Livre, 2=Magazine, 3=PDF): ");
        int type = int.Parse(Console.ReadLine());
        
        Console.Write("Titre: ");
        string titre = Console.ReadLine();
        
        Console.Write("Auteur: ");
        string auteur = Console.ReadLine();
        
        Console.Write("Année: ");
        int annee = int.Parse(Console.ReadLine());
        
        Guid id = Guid.NewGuid();
        
        if (type == 1)
        {
            Console.Write("Pages: ");
            int pages = int.Parse(Console.ReadLine());
            b.AjouterDocument(new Livre(id, titre, auteur, annee, pages));
        }
        else if (type == 2)
        {
            Console.Write("Numéro: ");
            int numero = int.Parse(Console.ReadLine());
            b.AjouterDocument(new Magazine(id, titre, auteur, annee, numero));
        }
        else if (type == 3)
        {
            Console.Write("Taille (Mo): ");
            double taille = double.Parse(Console.ReadLine());
            b.AjouterDocument(new Documentpdf(id, titre, auteur, annee, taille));
        }
    }
    
   static void Rechercher(Biblio b)
{
    Console.Write("Mot-clé: ");
    string mot = Console.ReadLine();
    
    try
    {
        var resultats = b.Rechercher(mot);
        
        if (resultats.Count == 0)
        {
            Console.WriteLine("Aucun résultat trouvé.");
        }
        else
        {
            Console.WriteLine($"\n=== {resultats.Count} résultat(s) trouvé(s) ===");
            foreach (Document doc in resultats)
            {
                doc.AfficherDetails();
                Console.WriteLine("---------------");
            }
        }
    }
    catch (DocumentNonTrouveException ex)
    {
        Console.WriteLine($"Aucun résultat: {ex.Message}");
    }
}
    
    static void Supprimer(Biblio b)
{

    if (b.docs.Count == 0)
    {
        Console.WriteLine("La bibliothèque est vide!");
        return;
    }
    
    Console.WriteLine("=== Documents disponibles ===");
    int compteur = 1;
    foreach (Document doc in b.docs)
    {
        Console.WriteLine($"{compteur}. ID: {doc.Id}");
        Console.WriteLine($"   Titre: {doc.Titre}");
        Console.WriteLine($"   Auteur: {doc.Auteur}");
        Console.WriteLine($"   Année: {doc.Annee}");
        Console.WriteLine($"   Type: {doc.GetType().Name}");
        Console.WriteLine("   --------------------");
        compteur++;
    }
    
    Console.Write("\nEntrez l'ID à supprimer (copiez l'ID ci-dessus): ");
    string idInput = Console.ReadLine();
    
    if (!Guid.TryParse(idInput, out Guid id))
    {
        Console.WriteLine("Format d'ID invalide!");
        return;
    }

    b.SupprimerDocument(id);
}
    
    static void Sauvegarder(Biblio b)
    {
        Console.Write("Fichier (ex: sauvegarde.txt): ");
        string fichier = Console.ReadLine();
        b.Sauvegarder(fichier);
    }
    
    static void Charger(Biblio b)
    {
        Console.Write("Fichier à charger: ");
        string fichier = Console.ReadLine();
        b.Charger(fichier);
    }
}
