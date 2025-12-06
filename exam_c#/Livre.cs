public class Livre : Document{
    public int NombrePages {get;set;}

    public Livre(Guid id, string titre, string auteur, int annee, int nombrePages): base( id, titre, auteur ,annee){
        this.NombrePages = nombrePages;
    }

    public override void AfficherDetails(){
        Console.WriteLine($" le livre : {Titre} - auteur :{Auteur} - annee :{Annee} - nombre de pages :{NombrePages}");
    }
}