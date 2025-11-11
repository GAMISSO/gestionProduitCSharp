using System;
using System.Collections.Generic;
using System.Linq;
using GestionProduitCSharp.entity;

namespace GestionProduitCSharp.service
{
    public class ProduitService
    {
        private List<Produit> produits = new List<Produit>();

        public void AjouterProduit(Produit p)
        {
            produits.Add(p);
        }

        public List<Produit> ListerProduits()
        {
            return produits;
        }

        public List<Produit> ListerProduitsParCategorie(int idCategorie)
        {
            return produits.Where(p => p.Categorie.Id == idCategorie).ToList();
        }

        public Produit ProduitLePlusCher()
        {
            return produits.OrderByDescending(p => p.Prix).FirstOrDefault();
        }

        public bool EstVide()
        {
            return !produits.Any();
        }
    }
}
