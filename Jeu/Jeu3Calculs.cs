using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Jeu;

public partial class Snake
{
    // ********************************************* //
    // ******* METHODES SANS CLAVIER NI ECRAN ****** //
    // ********************************************* //
    // ******** A vérifier en tests unitaires ****** //
    // ********************************************* //

    /// <summary>
    /// Initialisation du jeu en fonction, en créant une nouvelle partie
    /// en changeant la configuration par défaut
    /// et en créant la base de données si nécessaire
    /// </summary>
    public static Partie InitialiserJeu()
    {
        // FONCTION(S) A UTILISER: 
        // - ChargerConfigurationParDefaut()
        // - CreerDB()
        // Partie partie = new();

        // MATIERE A UTILISER
        // - mettre la culture à fr-BE

        // Masque le curseur de la console pour un meilleur rendu visuel du jeu
        Console.CursorVisible = false;
        // Définit la culture française de Belgique (format des nombres, dates, etc.)
        Thread.CurrentThread.CurrentCulture = new CultureInfo("fr-BE");

        // Charge la configuration par défaut du jeu
        ChargerConfigurationParDefaut();
        // Crée la base de données si elle n'existe pas encore
        CreerDB(out _);
        //Bonus
        ChargerSession(NOM_FICHIER_SESSION);
        // Crée une nouvelle instance de partie
        Partie partie = new();
        // Retourne la partie initialisée, prête à être utilisée
        return partie;
    }

    /// <summary>
    /// Ajouter un nouveau gâteau sur le jeu, dans une case vide tirée au hasard
    /// en vérifiant qu'elle n'est pas déjà occupée par le serpent
    /// Le dessin du gâteau est tiré au hasard dans la liste des dessins de la configuration
    /// </summary>
    public static void AjouterGateau(ref Partie partie)
    {
        // FONCTION(S) A UTILISER: 
        // - VerifierCasePasVide()
        // - Partie partie = new();

        // MATIERE A UTILISER
        // - nombres aléatoires
        // - initialiser une Structure CaseDeJeu

        // Nombre total de cases
        int nombreCasesTotal = LARGEUR_JEU * HAUTEUR_JEU;

        // Nombre de cases libres
        int nombreCasesLibres = nombreCasesTotal - partie.Anneaux.Count;

        // S'il n'y a aucune case libre
        if (nombreCasesLibres <= 0)
        {
            return;
        }

        // Sécurité
        if (DESSIN_GATEAU_ACTUEL == null || DESSIN_GATEAU_ACTUEL.Length == 0)
        {
            return;
        }

        // Tirage direct d’un CHAR
        GATEAUX = DESSIN_GATEAU_ACTUEL[Random.Shared.Next(DESSIN_GATEAU_ACTUEL.Length)];

        // Position du gâteau
        CaseDeJeu position;

        int essais = 0;
        int essaisMax = nombreCasesTotal;

        do
        {
            position = new CaseDeJeu(
                Random.Shared.Next(LARGEUR_JEU),
                Random.Shared.Next(HAUTEUR_JEU)
            );

            essais++;

            if (essais >= essaisMax)
            {
                return;
            }

        }
        while (VerifierCasePasVide(partie.Anneaux, position, true));

        // Placement du gâteau
        partie.PositionGateau = position;
    }

    /// <summary>
    /// Initialise le jeu avant de jouer une partie :
    /// - Direction initiale du serpent tirée au hasard
    /// - Position initiale du serpent (sur un bord à l'inverse de la direction)
    /// - Vitesse initiale du serpent
    /// - Gâteau initial
    /// - Mémorisation de la date et heure de début de partie
    /// - Indication que la partie est en cours
    /// </summary>
    public static void InitialiserPartie(ref Partie partie)
    {
        // FONCTION(S) A UTILISER: 
        // - VerifierCasePasVide()
        // - AjouterGateau()

        // MATIERE A UTILISER
        // - nombres aléatoires
        // - switch
        // - remplir une structure Partie
        // - ref

        partie.Anneaux = new List<CaseDeJeu>();
        partie.point = 0;
        partie.duree = 0;
        partie.vitesse = VITESSE_MIN;
        partie.JeuEnCours = true;
        partie.PartieEnCours = true;
        partie.DebutPartie = DateTime.Now;
        partie.DebutCalcul = DateTime.Now;
        partie.Temp = 0;
        partie.QueueAAfficher = new CaseDeJeu(-1, -1);
        partie.QueueASupprimer = new CaseDeJeu(-1, -1);

        // Direction aléatoire
        partie.directions = (Directions)Random.Shared.Next(4);

        int x = 0, y = 0;

        // Position de la tête sur le bord opposé à la direction
        // avec assez de place pour les 3 anneaux derrière
        do
        {
            switch (partie.directions)
            {
                case Directions.Haut:
                    x = Random.Shared.Next(LARGEUR_JEU);
                    y = HAUTEUR_JEU - 1 - 3;    // tête à 3 cases du bord bas
                    break;
                case Directions.Bas:
                    x = Random.Shared.Next(LARGEUR_JEU);
                    y = 3;                       // tête à 3 cases du bord haut
                    break;
                case Directions.Gauche:
                    x = LARGEUR_JEU - 1 - 3;    // tête à 3 cases du bord droit
                    y = Random.Shared.Next(HAUTEUR_JEU);
                    break;
                case Directions.Droite:
                    x = 3;                       // tête à 3 cases du bord gauche
                    y = Random.Shared.Next(HAUTEUR_JEU);
                    break;
            }
        }
        while (VerifierCasePasVide(partie.Anneaux, new CaseDeJeu(x, y), true));

        // Ajout de la tête
        partie.Anneaux.Add(new CaseDeJeu(x, y));

        // Ajout des 3 anneaux derrière la tête selon la direction
        for (int i = 1; i <= 3; i++)
        {
            switch (partie.directions)
            {
                case Directions.Haut:
                    partie.Anneaux.Add(new CaseDeJeu(x, y + i)); // anneaux en dessous
                    break;
                case Directions.Bas:
                    partie.Anneaux.Add(new CaseDeJeu(x, y - i)); // anneaux au-dessus
                    break;
                case Directions.Gauche:
                    partie.Anneaux.Add(new CaseDeJeu(x + i, y)); // anneaux à droite
                    break;
                case Directions.Droite:
                    partie.Anneaux.Add(new CaseDeJeu(x - i, y)); // anneaux à gauche
                    break;
            }
        }

        // Placement du premier gâteau
        AjouterGateau(ref partie);
    }

    /// <summary>
    /// Calcule la nouvelle direction du serpent selon 
    /// - la nouvelle direction demandée
    /// - la direction actuelle
    /// Dans le cas d'une tentative de faire demi-tour, la direction est renvoyée inchangée
    /// car le serpent peut uniquement avancer tout droit ou tourner à gauche ou à droite par rapport à sa direction
    /// </summary>
    /// <param name="nouvelleDirection">Nouvelle direction</param>
    public static Directions CalculerNouvelleDirection(Directions ancienneDirection, Directions nouvelleDirection)
    {
        // Un demi-tour est interdit : on ne peut pas aller dans la direction opposée à celle actuelle
        // (ex: si on va à droite, on ne peut pas subitement aller à gauche)
        bool demiTourInterdit =
            (ancienneDirection == Directions.Haut && nouvelleDirection == Directions.Bas) ||
            (ancienneDirection == Directions.Bas && nouvelleDirection == Directions.Haut) ||
            (ancienneDirection == Directions.Gauche && nouvelleDirection == Directions.Droite) ||
            (ancienneDirection == Directions.Droite && nouvelleDirection == Directions.Gauche);

        // Si le demi-tour est interdit, on ignore l'input et on conserve l'ancienne direction
        return demiTourInterdit ? ancienneDirection : nouvelleDirection;
    }

    /// <summary>
    /// Vérification qu'une cellule n'est pas vide
    /// Renvoie true si la cellule passée en paramètre est déjà occupée par le serpent
    /// Il y a deux situations où c'est utilisé :
    /// - Dans le cas du serpent qui avance. Note : s'il rejoint sa queue, il ne la mord pas car elle avance aussi
    /// - Mais dans le cas du placement d'un nouveau gâteau : on exclut de placer le gâteau là où est la queue
    /// Le paramètre testLaQueue sert donc à indiquer s'il faut tester la queue (premier cas) ou pas (deuxième cas)
    /// </summary>
    /// <param name="caseATester">La case de l'écran qu'il faut tester</param>
    /// <param name="testerLaQueue">Indique s'il faut tester la queue (true) ou pas (false)</param>
    /// <returns>true si elle n'est pas vide</returns>
    public static bool VerifierCasePasVide(List<CaseDeJeu> casesOccupees, CaseDeJeu caseATester, bool testerLaQueue)
    {
        // MATIERE A UTILISER
        // - parcours de liste

        // Si la liste est null ou vide -> aucune case occupée -> false
        if (casesOccupees == null || casesOccupees.Count == 0)
        {
            return false;
        }

        // Si on teste la queue -> on parcourt toute la liste
        // Si on ne teste pas la queue -> on s'arrête avant le dernier élément
        int limite = testerLaQueue ? casesOccupees.Count : casesOccupees.Count - 1;

        // Parcours de la liste jusqu'à la limite
        for (int i = 0; i < limite; i++)
        {
            // Si les coordonnées correspondent -> la case est occupée
            if (casesOccupees[i].X == caseATester.X && casesOccupees[i].Y == caseATester.Y)
            {
                return true; // case occupée
            }
        }

        return false; // case libre
    }

    /// <summary>
    /// Fait avancer et accélérer le serpent
    /// Cette fonction va également détecter si le serpent entre en collision avec un mur ou avec lui-même
    /// - En cas de collision, la partie se termine
    /// - S'il y a un gâteau dans sa direction, le serpent va grandir: on ajoute une case en tête
    ///   et la vitesse redevient la vitesse minimale
    /// - Sinon, il avance: on avance la tête et on indique que la queue devra être enlevée 
    ///   après l'avoir effacée, et la vitesse augmente en appelant la fonction Accelerer() !
    /// La fonction va donc mettre à jour les indicateurs de partie en cours, de queue à effacer, etc.
    /// </summary>
    public static void AvancerSerpent(ref Partie partie)
    {
        // FONCTION(S) A UTILISER: 
        // - VerifierCasePasVide()
        // - AjouterGateau()
        // - Accelerer()

        // MATIERE A UTILISER
        // - switch
        // - remplir une structure Partie
        // - ref

        // Si la partie est terminée ou que le serpent n'existe pas, on ne fait rien
        if (!partie.PartieEnCours || partie.Anneaux == null || partie.Anneaux.Count == 0)
        {
            return;
        }

        // Récupérer la position actuelle de la tête du serpent (premier anneau)
        CaseDeJeu teteActuelle = partie.Anneaux[0];
        CaseDeJeu nouvelleTete = teteActuelle;

        // Calculer la nouvelle position de la tête selon la direction actuelle
        switch (partie.directions)
        {
            case Directions.Haut:
                nouvelleTete.Y--;
                break;
            case Directions.Bas:
                nouvelleTete.Y++;
                break;
            case Directions.Gauche:
                nouvelleTete.X--;
                break;
            case Directions.Droite:
                nouvelleTete.X++;
                break;
        }

        // Vérifier si la tête sort des limites du terrain -> game over
        if (nouvelleTete.X < 0 || nouvelleTete.X >= LARGEUR_JEU ||
            nouvelleTete.Y < 0 || nouvelleTete.Y >= HAUTEUR_JEU)
        {
            partie.PartieEnCours = false;
            return;
        }

        // Vérifier si la tête mange le gâteau
        bool mangeGateau = nouvelleTete.X == partie.PositionGateau.X && nouvelleTete.Y == partie.PositionGateau.Y;

        // Vérifier si la tête entre en collision avec le corps du serpent -> game over
        if (VerifierCasePasVide(partie.Anneaux, nouvelleTete, mangeGateau))
        {
            partie.PartieEnCours = false;
            return;
        }

        // Ajouter la nouvelle tête au début de la liste des anneaux
        partie.Anneaux.Insert(0, nouvelleTete);

        if (mangeGateau)
        {
            // Le serpent mange le gâteau : incrémenter le score, réinitialiser la vitesse
            // et placer un nouveau gâteau (la queue n'est pas supprimée, le serpent grandit)
            partie.point++;
            partie.GateauMange = true;
            partie.vitesse = VITESSE_MIN;
            partie.QueueASupprimer = new CaseDeJeu(-1, -1);
            partie.QueueAAfficher = new CaseDeJeu(-1, -1);
            AjouterGateau(ref partie);
        }
        else
        {
            // Le serpent avance normalement : supprimer le dernier anneau (la queue)
            // pour simuler le déplacement, puis accélérer légèrement
            CaseDeJeu queue = partie.Anneaux[partie.Anneaux.Count - 1];
            partie.QueueASupprimer = queue;
            partie.QueueAAfficher = queue;
            Accelerer(ref partie);
        }
    }

    /// <summary>
    /// La queue est enlevée, sauf si le serpent a grandi en mangeant un gâteau,
    /// ce qui est indiqué par le paramètre QueueAEnlever dans partie
    /// </summary>
    public static void EnleverQueue(ref Partie partie)
    {
        // MATIERE A UTILISER
        // - suppression d'un élément d'une liste

        // Si le serpent n'existe pas, on ne fait rien
        if (partie.Anneaux == null || partie.Anneaux.Count == 0)
        {
            return;
        }

        // Si une queue est marquée à supprimer (coordonnées valides), on la supprime
        if (partie.QueueASupprimer.X >= 0 && partie.QueueASupprimer.Y >= 0)
        {
            // Supprimer le dernier anneau de la liste
            partie.Anneaux.RemoveAt(partie.Anneaux.Count - 1);
            // Réinitialiser la queue à supprimer à (-1,-1) pour indiquer qu'il n'y en a plus
            partie.QueueASupprimer = new CaseDeJeu(-1, -1);
        }
    }

    ///<summary>
    ///Calcule la durée écoulée de la partie en secondes
    ///et la mémorise dans la structure Partie
    /// </summary>
    public static void CalculerDureePartie(ref Partie partie)
    {
        //On vérifie que la partie a bien commencé
        if (partie.DebutPartie != DateTime.MinValue)
        {
            //Calcul du temps écoulé depuis le début de la partie, converti en secondes
            partie.duree = (int)(DateTime.Now - partie.DebutCalcul).TotalSeconds;
        }
    }

    /// <summary>
    /// Fonction pour accélérer, c'est-à-dire augmenter la vitesse
    /// La vitesse est limitée à VITESSE_MAX
    /// </summary>
    public static void Accelerer(ref Partie partie)
    {
        // Augmenter la vitesse de 1
        partie.vitesse = partie.vitesse + 1;

        // Si la vitesse dépasse le maximum, on la bloque à VITESSE_MAX
        if (partie.vitesse > VITESSE_MAX)
        {
            partie.vitesse = VITESSE_MAX;
        }
    }

}