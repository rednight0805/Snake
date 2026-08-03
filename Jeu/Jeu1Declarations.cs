using System.Diagnostics;
using System.Reflection.Metadata;

namespace Jeu;

public partial class Snake
{
    // ********************************************* //
    // ************** ENUMERATIONS ***************** //
    // ********************************************* //

    // Quatre directions possibles pour les déplacements du serpent
    public enum Directions
    {
        Haut,
        Bas,
        Gauche,
        Droite
    }

    // ********************************************* //
    // *************** STRUCTURES ****************** //
    // ********************************************* //

    /// <summary>
    /// Structure pour stocker une coordonnée de case dans le jeu
    /// </summary>
    public struct CaseDeJeu
    {
        public int X;
        public int Y;
        // Constructeur de la structure
        public CaseDeJeu(int x, int y) : this()
        {
            this.X = x;
            this.Y = y;
        }

    }

    /// <summary>
    /// Structure pour stocker un résultat de partie
    /// (pseudo du joueur , points et durée de la partie)
    /// </summary>
    public struct ScorePartie
    {
        public string pseudo;
        public int point;
        public int duree;
    }

    /// <summary>
    /// Tous les paramètres d'une partie sont stockés dans cette structure
    /// Dans le code, une variable de type Partie est utilisée pour passer 
    /// tous les paramètres en une seule fois.
    /// S'il faut modifier les paramètres dans une fonction, 
    /// la variable est passée par référence (ref)
    /// pour ne pas perdre le changement effectué dans la fonction
    /// </summary>
    public struct Partie
    {
        // Liste des anneaux du serpent (anneau = case à l'écran), dans l'ordre de la tête à la queue
        public List<CaseDeJeu> Anneaux;

        // Indicateur de la queue du serpent à enlever après l'avoir effacée
        // Algorithme = 
        // - avancer la tête
        // - effacer la queue sauf si cookie mangé car alors le serpent grandit
        // - enlever la queue de la liste sauf si cookie mangé
        public CaseDeJeu QueueASupprimer;

        // Indicateur de la queue du serpent à effacer à l'affichage
        // Algorithme = écrire un espace pour effacer la queue, sauf si la tête prend la place de la queue
        public CaseDeJeu QueueAAfficher;

        // Position du gâteau à attraper
        public CaseDeJeu PositionGateau;

        // Direction de déplacement du serpent
        public Directions directions;

        // Vitesse du jeu. 
        // Le jeu accélère quand le serpent avance et redevient lent après avoir mangé un gâteau.
        public int vitesse;

        // Score d'une partie (nombre de gâteaux attrapés)
        public int point;

        //durée de la partie en secondes
        public int duree;

        // Mesure du temps de la partie
        public DateTime DebutPartie;
        public DateTime DebutCalcul;

        // Mesure du temps de calcul pour l'affichage
        public double Temp;

        // Indique que le jeu (programme principal) est en cours
        // Quand il devient false, on quitte complètement le jeu
        public bool JeuEnCours;

        // Indique qu'une partie est en cours
        // Un jeu peut comporter plusieurs parties et  
        // il faut revenir au menu principal du jeu entre les parties
        public bool PartieEnCours;
        public bool GateauMange;
    }

    // ********************************************* //
    // *************** CONSTANTES ****************** //
    // ********************************************* //
    // Caractères pour la bordure autour du jeu (pour les calculs et l'affichage) 
    // Exemples de possibilités : ▐ ▌ ▄ ▀ ▗ ▖ ▝ ▘
    public const string COTE_GAUCHE = "▐";
    public const string COTE_DROITE = "▌";
    public const string COIN_BAS_GAUCHE = "▝";
    public const string COIN_BAS_DROITE = "▘";
    public const string COIN_HAUT_GAUCHE = "▗";
    public const string COIN_HAUT_DROITE = "▖";
    public const string BORD_BAS = "▀";
    public const string BORD_HAUT = "▄";
    // Dessins des anneaux du serpent
    // Attention: chaque anneau utilise 2 caractères de large pour que ce soit carré, 
    // et ça doit se raccorder dans tous les sens, ce qui limite les choix...
    // Choix pour les dessins █ ▓ ▒ ░ ▐ ▌ ⚌ ╱ ╲ ⧹ ⧸ ≻ ≺ ╯ ╮ ▕ ─ ▶ ◀ ◢ ◣ ◥ ◤ ⸦ ⸧

    public const string ANNEAU = "██";
    public const string TETE_HAUT = "▕╯";
    public const string TETE_GAUCHE = "≻─";
    public const string TETE_DROITE = "─≺";
    public const string TETE_BAS = "▕╮";

    // Constantes pour la vitesse minimum et maximum (de 1 à 100)
    public const int VITESSE_MIN = 1;
    public const int VITESSE_MAX = 100;
    // Constantes pour les longueurs de pseudos des joueurs (de 3 à 20)
    public const int LONGUEUR_PSEUDO_MIN = 3;
    public const int LONGUEUR_PSEUDO_MAX = 20;
    // ********************************************* //
    // ************* CONFIGURATION ***************** //
    // ********************************************* //
    // Ce sont les valeurs de configuration du jeu
    // Recommandation: les déclarer "public static"
    // - public pour les tester
    // - static parce qu'elles sont uniques pour le jeu
    // Ce ne sont pas des constantes mais elles sont utilisables dans tout le code, 
    // donc le nom des variables est en majuscule pour le montrer
    // et éviter qu'on les modifie par erreur

    // Dimensions du terrain de jeu (largeur et hauteur)
    public static int LARGEUR_JEU = 30;
    public static int HAUTEUR_JEU = 20;

    // Caractères des gâteaux à manger (au minimum un dessin de gâteau)
    // Exemple: ⬤
    public static string DESSIN_GATEAU_ACTUEL = "";
    public static char GATEAUX;

    // Couleurs du jeu
    public static ConsoleColor COULEUR_SERPENT = ConsoleColor.White;
    public static ConsoleColor COULEUR_TETE_SERPENT = ConsoleColor.White;
    public static ConsoleColor COULEUR_GATEAU = ConsoleColor.White;
    public static ConsoleColor COULEUR_TITRE = ConsoleColor.White;
    public static ConsoleColor COULEUR_BORDURE = ConsoleColor.White;
    public static ConsoleColor COULEUR_FOND = ConsoleColor.Black;
    public static ConsoleColor COULEUR_TEXTE = ConsoleColor.White;

    // Valeurs dérivées de la configuration
    // Les dimensions "ECRAN" utilisent les caractères de l'écran, et tiennent donc
    // compte du fait qu'une case de jeu fait 2 caractères de large à l'écran
    public static int ECRAN_LARGEUR = LARGEUR_JEU * 2;
    public static int ECRAN_HAUTEUR = HAUTEUR_JEU;
    // BONUS
    public static Process? audio;
    public static bool narrationDejaAffichee = false;
    // Session du joueur connecté. Le fichier permet de rester connecté après fermeture du terminal.
    public const string NOM_FICHIER_SESSION = "session.txt";
    public static string? PSEUDO_CONNECTE;
    public static int enSecondes;
}