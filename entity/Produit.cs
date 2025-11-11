namespace GestionProduitCSharp.entity
{
    public class Produit
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public double Prix { get; set; }
        public int QteStock { get; set; }
        public Categorie Categorie { get; set; }

        public double MontantStock => Prix * QteStock;

        public Produit(int id, string libelle, double prix, int qteStock, Categorie categorie)
        {
            Id = id;
            Libelle = libelle;
            Prix = prix;
            QteStock = qteStock;
            Categorie = categorie;
        }

        public override string ToString()
        {
            return $"{Id} - {Libelle} | Prix: {Prix} | Stock: {QteStock} | " +
                   $"Catégorie: {Categorie.Libelle} | Montant Stock: {MontantStock}";
        }
    }
}
