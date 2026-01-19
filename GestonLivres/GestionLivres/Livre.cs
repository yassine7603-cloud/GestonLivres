using System;
using System.Collections.Generic;
using System.Text;

namespace GestonLivres.GestionLivres
{
    internal class Livre
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int AnneePublication { get; set; }
        public string Isbn { get; set; }
        public Livre(string titre,string auteur,int anneepublication,string isbn)
        {
            this.Titre = titre;
            this.Auteur = auteur;
            this.AnneePublication = anneepublication;
            this.Isbn = isbn;
        }
        public Livre(int id,string titre, string auteur, int anneepublication, string isbn):this( titre,  auteur, anneepublication, isbn)
        {
            this.Id = id;
        }

        public override string ToString()
        {
            return $"livre : {Id} {Titre}  {Auteur}  {AnneePublication}  {Isbn} ";
        }
    }
}
