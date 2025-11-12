using System;
using GestionProduitCSharp.service;

namespace GestionProduitCSharp.view
{
    class Program
    {
        static void Main(string[] args)
        {
            var categorieService = new CategorieService();
            var produitService = new ProduitService();

            var categorieView = new CategorieView(categorieService);
            var produitView = new ProduitView(produitService, categorieService);

            int choix;
            do
            {
                Console.WriteLine("\n=== MENU PRINCIPAL ===");
                Console.WriteLine("1. Ajouter Catégorie");
                Console.WriteLine("2. Lister Catégories");
                Console.WriteLine("3. Ajouter Produit");
                Console.WriteLine("4. Lister Produits");
                Console.WriteLine("5. Lister Produits par Catégorie");
                Console.WriteLine("6. Produit le plus cher");
                Console.WriteLine("7. Quitter");
                Console.Write("Votre choix : ");
                choix = int.Parse(Console.ReadLine());

                switch (choix)
                {
                    case 1:
                        categorieView.AjouterCategorie();
                        break;
                    case 2:
                        categorieView.ListerCategories();
                        break;
                    case 3:
                        produitView.AjouterProduit();
                        break;
                    case 4:
                        produitView.ListerProduits();
                        break;
                    case 5:
                        produitView.ListerProduitsParCategorie();
                        break;
                    case 6:
                        produitView.ProduitLePlusCher();
                        break;
                    case 7:
                        Console.WriteLine(" Fin du programme !");
                        break;
                    default:
                        Console.WriteLine(" Choix invalide !");
                        break;
                }

            } while (choix != 7);
        }
    }
}
