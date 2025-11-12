using System;
using GestionProduitCSharp.entity;
using GestionProduitCSharp.service;

namespace GestionProduitCSharp.view
{
    public class CategorieView
    {
        private readonly CategorieService categorieService;

        public CategorieView(CategorieService service)
        {
            categorieService = service;
        }

        public void AjouterCategorie()
        {
            Console.Write("ID Catégorie : ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Libellé : ");
            string libelle = Console.ReadLine();

            categorieService.AjouterCategorie(new Categorie(id, libelle));
            Console.WriteLine("Catégorie ajoutée !");
        }

        public void ListerCategories()
        {
            var cats = categorieService.ListerCategories();
            Console.WriteLine("\n=== Liste des Catégories ===");
            if (cats.Count == 0)
                Console.WriteLine("Aucune catégorie enregistrée.");
            else
                cats.ForEach(c => Console.WriteLine(c));
        }
    }
}
