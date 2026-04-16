using System;

namespace HuitMille
{
    class GenerateurMots
    {
        public string ObtenirMotAleatoire()
        {
            // Un tableau contenant nos mots secrets
            string[] mots = { "RENDRE", "ARGENT", "REMBOURSEMENT", "ARNAQUE", "DEPOUILLER", "BIDON", "CAMION", "ABOMINABLE", "MINABLE"};
            
            // On utilise la classe Random pour générer un nombre aléatoire
            Random random = new Random();
            int index = random.Next(mots.Length); // Donne un nombre entre 0 et la taille du tableau
            
            return mots[index];
        }
    }
}