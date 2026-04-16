using System;
using System.Collections.Generic; // Permet d'utiliser les "List"

namespace HuitMille
{
    class Jeu
    {
        public void Demarrer()
        {
            GenerateurMots generateur = new GenerateurMots();
            string motSecret = generateur.ObtenirMotAleatoire();
            
            // On crée un tableau rempli de '_' pour cacher le mot
            char[] motCache = new char[motSecret.Length];
            for (int i = 0; i < motSecret.Length; i++)
            {
                motCache[i] = '_';
            }

            int vies = 3;
            bool gagne = false;
            List<char> lettresTestees = new List<char>(); // Pour mémoriser les lettres déjà tapées

            // La boucle tourne tant que le joueur a des vies et n'a pas gagné
            while (vies > 0 && gagne == false)
            {
                Console.WriteLine("\nAllez, essaye de deviner ce mot : " + new string(motCache));
                Console.WriteLine($"Vies restantes : {vies}");
                Console.Write("Propose une lettre : ");

                // On récupère l'entrée et on la met en majuscule
                string entree = Console.ReadLine().ToUpper();

                // Gestion d'erreur 
                if (string.IsNullOrEmpty(entree) || entree.Length != 1)
                {
                    Console.WriteLine("Donne moi une seule lettre à la fois !");
                    continue; // Repart au début de la boucle while
                }

                char lettre = entree[0];

                // Si la lettre a déjà été testée
                if (lettresTestees.Contains(lettre))
                {
                    Console.WriteLine("Tu l'as déjà dis, essaye encore !");
                    continue;
                }

                lettresTestees.Add(lettre);

                // On vérifie si la lettre est dans le mot secret
                if (motSecret.Contains(lettre))
                {
                    Console.WriteLine("Bien joué !");
                    // On remplace les '_' par la bonne lettre
                    for (int i = 0; i < motSecret.Length; i++)
                    {
                        if (motSecret[i] == lettre)
                        {
                            motCache[i] = lettre;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Mince, cette lettre n'y est pas.");
                    vies--;
                }

                // On vérifie s'il reste des "_" dans le mot caché. S'il n'y en a plus, c'est gagné !
                if (!new string(motCache).Contains('_'))
                {
                    gagne = true;
                }
            }

            // Fin de la partie
            if (gagne)
            {
                Console.WriteLine($"\nFélicitations ! Tu as trouvé le mot : {motSecret}");
            }
            else
            {
                Console.WriteLine($"\nDommage, tu as perdu... Le mot était : {motSecret}");
            }
        }
    }
}