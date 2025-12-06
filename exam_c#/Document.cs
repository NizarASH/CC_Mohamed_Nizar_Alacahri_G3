public abstract class Document{
    public Guid Id {get;set;}
    public String Titre {get;set;}
    public String Auteur {get;set;}
    public int Annee {get;set;}

    public Document(Guid i,String t,String a, int an){
        this.Id = i;
        this.Titre = t;
        this.Auteur = a;
        this.Annee = an;
    }

    public abstract void AfficherDetails();
}