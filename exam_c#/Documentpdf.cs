public class Documentpdf : Document{
    public double Taille {get;set;}

   
    public Documentpdf(Guid id, string titre, string auteur, int annee, double ta): base( id, titre, auteur ,annee){
        this.Taille = ta;
    }

    public override void AfficherDetails(){
        Console.WriteLine($" le documentpdf : {Titre} - auteur :{Auteur} - annee :{Annee} - taille :{Taille}");
    }
}