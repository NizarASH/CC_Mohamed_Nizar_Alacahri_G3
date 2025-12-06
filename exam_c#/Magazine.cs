public class Magazine : Document{
    public int Numero {get;set;}

    public Magazine(Guid id, string titre, string auteur, int annee, int n): base( id, titre, auteur ,annee){
        this.Numero = n;
    }

    public override void AfficherDetails(){
        Console.WriteLine($" la Magazine : {Titre} - auteur :{Auteur} - annee :{Annee} - numero :{Numero}");
    }
}