using System;
using System.Collections.Generic;
using System.Linq;
using GestionProduitCSharp.entity;

namespace GestionProduitCSharp.service
{
    public class CategorieService
    {
        private List<Categorie> categories = new List<Categorie>();

        public void AjouterCategorie(Categorie c)
        {
            categories.Add(c);
        }

        public List<Categorie> ListerCategories()
        {
            return categories;
        }

        public Categorie TrouverCategorieParId(int id)
        {
            return categories.FirstOrDefault(c => c.Id == id);
        }

        public bool EstVide()
        {
            return !categories.Any();
        }
    }
}
