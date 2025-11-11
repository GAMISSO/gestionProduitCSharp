using System;
using GestionProduitCSharp.Entity;
using GestionProduitCSharp.Service;

namespace GestionProduitCSharp.view
{
    public class ProduitView
    {
        private readonly ProduitService produitService;
        private readonly CategorieService categorieService;

        public ProduitView(ProduitService ps, CategorieService cs)
        {
            produitService = ps;
            categorieService = cs;
        }

        public void AjouterProduit()
        {
            if (categorieService.EstVide())
            {
                Console.WriteLine(" Ajoutez d'abord une catégorie !");
                return;
            }

            Console.Write("ID Produit : ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Libellé : ");
            string libelle = Console.ReadLine();
            Console.Write("Prix : ");
            double prix = double.Parse(Console.ReadLine());
            Console.Write("Quantité en stock : ");
            int qte = int.Parse(Console.ReadLine());

            Console.WriteLine("\nCatégories disponibles :");
            categorieService.ListerCategories().ForEach(c => Console.WriteLine(c));
            Console.Write("ID Catégorie : ");
            int idCat = int.Parse(Console.ReadLine());

            var cat = categorieService.TrouverCategorieParId(idCat);
            if (cat == null)
            {
                Console.WriteLine("Catégorie introuvable !");
                return;
            }

            produitService.AjouterProduit(new Produit(id, libelle, prix, qte, cat));
            Console.WriteLine(" Produit ajouté !");
        }

        public void ListerProduits()
        {
            var produits = produitService.ListerProduits();
            Console.WriteLine("\n=== Liste des Produits ===");
            if (produits.Count == 0)
                Console.WriteLine("Aucun produit enregistré.");
            else
                produits.ForEach(p => Console.WriteLine(p));
        }

        public void ListerProduitsParCategorie()
        {
            if (categorieService.EstVide() || produitService.EstVide())
            {
                Console.WriteLine("Pas de données à afficher !");
                return;
            }

            Console.WriteLine("\nCatégories disponibles :");
            categorieService.ListerCategories().ForEach(c => Console.WriteLine(c));
            Console.Write("ID Catégorie : ");
            int idCat = int.Parse(Console.ReadLine());

            var produitsCat = produitService.ListerProduitsParCategorie(idCat);
            if (produitsCat.Count == 0)
                Console.WriteLine("Aucun produit dans cette catégorie.");
            else
                produitsCat.ForEach(p => Console.WriteLine(p));
        }

        public void ProduitLePlusCher()
        {
            var produit = produitService.ProduitLePlusCher();
            if (produit == null)
                Console.WriteLine("Aucun produit !");
            else
                Console.WriteLine($"\nProduit le plus cher : {produit.Libelle} ({produit.Prix} FCFA)");
        }
    }
}
