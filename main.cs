using System;

namespace HuitMille
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("===============================");
            Console.WriteLine("   BIENVENUE DANS LE PENDU   ");
            Console.WriteLine("===============================\n");

            // On crée notre jeu et on le démarre
            Jeu monJeu = new Jeu();
            monJeu.Demarrer();
        }
    }
}