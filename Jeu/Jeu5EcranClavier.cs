using System.Collections.Specialized;
using System.Diagnostics;

namespace Jeu;

public partial class Snake
{
    // ********************************************* //
    // **** METHODES POUR L'AFFICHAGE A L'ECRAN **** //
    // ********************************************* //

    /// <summary>
    /// Affiche une ligne de texte centrée à l'écran
    /// </summary>
    public static void AfficherTexteCentre(string texte)
    {
        // MATIERE A UTILISER
        // - padding de chaînes de caractères
        int padding = (Console.WindowWidth - texte.Length) / 2 + texte.Length;
        Console.WriteLine(texte.PadLeft(padding));
    }


    /// <summary>
    /// Attend qu'on enfonce une touche
    /// Si des touches ont été préalablement enfoncées, elles sont ignorées
    /// </summary>
    public static void AttendreTouche()
    {
        // MATIERE A UTILISER
        // - lecture de clavier de la Console

        // Vider le buffer : ignorer les touches déjà enfoncées
        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }
        // Attendre qu'une nouvelle touche soit enfoncée
        Console.ReadKey(true);
    }

    /// <summary>
    /// Efface l'écran, affiche le nom du jeu en grand avec les couleurs de titre et de fond
    /// </summary>
    public static void EffacerEtAfficherGrandTitre()
    {
        // FONCTION(S) A UTILISER: 
        // - AfficherTexteCentre

        // MATIERE A UTILISER
        // - affichage à la Console

        //Définir les couleurs de fond et de titre
        Console.BackgroundColor = COULEUR_FOND;
        Console.ForegroundColor = COULEUR_TITRE;
        //effacer l'écran
        Console.Clear();

        //Afficher le titre ASCII art centré
        Console.WriteLine();
        AfficherTexteCentre("██████╗ ██╗   ██╗████████╗██╗  ██╗ ██████╗ ███╗   ██╗");
        AfficherTexteCentre("██╔══██╗╚██╗ ██╔╝╚══██╔══╝██║  ██║██╔═══██╗████╗  ██║");
        AfficherTexteCentre("██████╔╝ ╚████╔╝    ██║   ███████║██║   ██║██╔██╗ ██║");
        AfficherTexteCentre("██╔═══╝   ╚██╔╝     ██║   ██╔══██║██║   ██║██║╚██╗██║");
        AfficherTexteCentre("██║        ██║      ██║   ██║  ██║╚██████╔╝██║ ╚████║");
        AfficherTexteCentre("╚═╝        ╚═╝      ╚═╝   ╚═╝  ╚═╝ ╚═════╝ ╚═╝  ╚═══╝");
        Console.WriteLine();
    }


    // Affiche un écran d'accueil
    public static void SplashScreen()
    {
        // FONCTION(S) A UTILISER: 
        // - InitialiserJeu()
        // - LireConfiguration()
        // - InitialiserPartie()
        // - EffacerEtAfficherGrandTitre()

        // MATIERE A UTILISER
        // - affichage à la Console

        // BONUS POSSIBLES
        // - affichage d'un écran d'accueil animé
        // - ambiance sonore

        // Initialise les variables globales du jeu (constantes, couleurs, etc.)
        InitialiserJeu();

        // Charge la configuration depuis le fichier (taille terrain, vitesse, etc.)
        string fichier = "Config/exemple.config";
        LireConfiguration(fichier);

        // Crée et initialise une nouvelle partie
        Partie partie = new();
        InitialiserPartie(ref partie);

        // Efface l'écran et affiche le grand titre ASCII
        EffacerEtAfficherGrandTitre();
        Console.CursorVisible = false;
        Console.BackgroundColor = COULEUR_FOND;

        // ==============================
        // Calcul des marges et positions
        // ==============================

        // Calcule les marges pour centrer le terrain dans la fenêtre console
        // (identiques à celles utilisées dans DessinerAnneau pour la cohérence)
        int margeGauche = (Console.WindowWidth - ECRAN_LARGEUR - 2) / 2;
        int margeHaut = (Console.WindowHeight - ECRAN_HAUTEUR - 2) / 2;

        // Centre du terrain en coordonnées de cases de jeu
        int centreX = LARGEUR_JEU / 2;
        int centreY = HAUTEUR_JEU / 2;

        // Texte affiché au centre de l'écran pour inviter le joueur
        string texte = "ENFONCEZ UNE TOUCHE";

        // Convertit le centre du terrain en coordonnées écran réelles
        // (chaque case occupe 2 caractères en largeur, d'où le *2)
        int texteEcranX = margeGauche + 1 + (centreX * 2) - texte.Length / 2;
        int texteEcranY = margeHaut + 1 + centreY;

        // Calcule la première ligne disponible sous le titre ASCII
        // (le titre occupe 9 lignes, on évite que le serpent passe dessus)
        int limiteHautTitre = (9 - margeHaut - 1);
        if (limiteHautTitre < 0)
            limiteHautTitre = 0;

        // ==============================
        // Zone interdite autour du texte
        // ==============================

        // Définit la zone que le serpent ne doit pas traverser
        // (la zone correspond à la largeur approximative du texte centré)
        int zoneGauche = centreX - (texte.Length / 4);
        int zoneDroite = centreX + (texte.Length / 4);
        int zoneHaut = centreY;
        int zoneBas = centreY;

        // Générateur de nombres aléatoires pour les changements de direction
        Random rnd = new Random();

        // ==============================
        // Initialisation du serpent
        // ==============================

        // Le serpent démarre juste en dessous du titre, orienté vers la droite
        List<CaseDeJeu> anneaux = new() { new CaseDeJeu(1, limiteHautTitre + 1) };
        int longueur = 8;
        Directions directionActuelle = Directions.Droite;

        // ==============================
        // Boucle principale d'animation
        // ==============================

        while (true)
        {
            // ===============
            // Gestion Audio 
            // ===============

            // Relance le son de fond s'il est terminé (vérifié à chaque tour, sans bloquer le reste)
            if (audio == null || audio.HasExited)
            {
                JouerSon("serpent.wav");
            }

            // Affiche le texte d'invite au centre du terrain
            Console.ForegroundColor = COULEUR_TITRE;
            Console.SetCursorPosition(texteEcranX, texteEcranY);
            Console.Write(texte);

            // ==============================
            // Calcul des directions possibles
            // ==============================

            CaseDeJeu tete = anneaux[0];
            List<Directions> directionsDisponibles = new();

            // Exclut le demi-tour (on ne peut pas revenir sur soi-même)
            if (directionActuelle != Directions.Bas) directionsDisponibles.Add(Directions.Haut);
            if (directionActuelle != Directions.Haut) directionsDisponibles.Add(Directions.Bas);
            if (directionActuelle != Directions.Droite) directionsDisponibles.Add(Directions.Gauche);
            if (directionActuelle != Directions.Gauche) directionsDisponibles.Add(Directions.Droite);

            // Filtre les directions valides selon trois critères
            List<Directions> directionsValides = new();

            foreach (Directions dir in directionsDisponibles)
            {
                // Simule la prochaine case selon cette direction
                CaseDeJeu test = tete;
                switch (dir)
                {
                    case Directions.Haut: test.Y--; break;
                    case Directions.Bas: test.Y++; break;
                    case Directions.Gauche: test.X--; break;
                    case Directions.Droite: test.X++; break;
                }

                // Critère 1 : reste dans les limites du terrain
                // (Y minimum = limiteHautTitre pour ne pas écraser le titre)
                bool horsLimite = test.X < 0 || test.X >= LARGEUR_JEU ||
                    test.Y < limiteHautTitre || test.Y >= HAUTEUR_JEU;

                // Critère 2 : n'entre pas dans la zone du texte central
                bool dansZoneTexte = test.X >= zoneGauche && test.X <= zoneDroite &&
                             test.Y >= zoneHaut && test.Y <= zoneBas;

                // Critère 3 : ne se mord pas la queue
                bool surLuiMeme = false;
                for (int i = 1; i < anneaux.Count; i++)
                {
                    if (anneaux[i].X == test.X && anneaux[i].Y == test.Y)
                    {
                        surLuiMeme = true;
                        break;
                    }
                }

                // La direction est valide seulement si les trois critères sont respectés
                if (!horsLimite && !dansZoneTexte && !surLuiMeme)
                    directionsValides.Add(dir);
            }

            // Si le serpent est bloqué, on attend et on vérifie quand même la touche
            if (directionsValides.Count == 0)
            {
                Thread.Sleep(100);
                if (Console.KeyAvailable)
                {
                    Console.ReadKey(true);
                    audio?.Kill();
                    return;
                }
                continue;
            }

            // 80% de chance de garder la même direction -> mouvement fluide et naturel
            // 20% de chance de changer -> évite que le serpent reste coincé en ligne droite
            if (!directionsValides.Contains(directionActuelle) || rnd.Next(100) >= 80)
                directionActuelle = directionsValides[rnd.Next(directionsValides.Count)];

            // ==============================
            // Déplacement du serpent
            // ==============================

            // Calcule la nouvelle position de la tête selon la direction choisie
            CaseDeJeu nouvelleTete = tete;
            switch (directionActuelle)
            {
                case Directions.Haut: nouvelleTete.Y--; break;
                case Directions.Bas: nouvelleTete.Y++; break;
                case Directions.Gauche: nouvelleTete.X--; break;
                case Directions.Droite: nouvelleTete.X++; break;
            }

            // Insère la nouvelle tête en début de liste
            anneaux.Insert(0, nouvelleTete);

            // ==============================
            // Gestion de la queue
            // ==============================

            // Si le serpent dépasse sa longueur cible, on efface et supprime la dernière case
            if (anneaux.Count > longueur)
            {
                CaseDeJeu queue = anneaux[anneaux.Count - 1];
                int xEcran = margeGauche + 1 + (queue.X * 2);
                int yEcran = margeHaut + 1 + queue.Y;
                Console.SetCursorPosition(xEcran, yEcran);
                Console.Write("  ");
                anneaux.RemoveAt(anneaux.Count - 1);
            }

            // ==============================
            // Dessin du serpent
            // ==============================

            // Redessine tous les anneaux (i == 0 = tête, on lui passe la direction)
            for (int i = 0; i < anneaux.Count; i++)
            {
                DessinerAnneau(anneaux[i], i == 0, directionActuelle);
            }

            // Réaffiche le texte au cas où le serpent serait passé par-dessus
            Console.ForegroundColor = COULEUR_TITRE;
            Console.SetCursorPosition(texteEcranX, texteEcranY);
            Console.Write(texte);

            // Pause entre chaque frame (150ms = plus lent que le jeu normal)
            Thread.Sleep(150);

            // ==============================
            // Détection de touche -> quitter le splash
            // ==============================

            if (Console.KeyAvailable)
            {
                Console.ReadKey(true);
                audio?.Kill();
                Console.ResetColor();
                return;
            }
        }
    }

    /// <summary>
    /// Dialogue de fin de jeu. 
    /// Efface l'écran et affiche un message d'au revoir
    /// puis remet les couleurs aux valeurs par défaut
    /// Ne pas utiliser en tests unitaires
    /// </summary>
    public static void TerminerJeu()
    {
        // FONCTION(S) A UTILISER: 
        // - EffacerEtAfficherGrandTitre()
        // - AfficherTexteCentre()

        // MATIERE A UTILISER
        // - affichage à la Console

        //Afficher le grand titre
        EffacerEtAfficherGrandTitre();

        //Afficher le message de fin de partie
        Console.ForegroundColor = COULEUR_TEXTE;
        Console.WriteLine();
        AfficherTexteCentre("Au revoir !");
        Console.WriteLine();

        //Attendre 2 secondes avant de quitter
        Thread.Sleep(2000);

        //Réinitialiser les couleurs et effacer l'écran
        Console.ResetColor();
        Console.Clear();
    }


    /// <summary>
    /// Dialogue principal
    /// Affiche le menu principal et les options du jeu
    /// On reste dans cette fonction (et les fonctions qu'elle appelle)  
    /// sauf pour démarrer une partie ou pour quitter le jeu
    /// Ne pas utiliser en tests unitaires
    /// </summary>
    /// <returns>true s'il faut jouer une partie, false s'il faut quitter le jeu</returns>
    public static bool MenuPrincipal()
    {
        // FONCTION(S) A UTILISER: 
        // - EffacerEtAfficherGrandTitre()
        // - AfficherTexteCentre()

        // MATIERE A UTILISER
        // - affichage à la Console
        // - lecture de touches du clavier de la Console
        // - switch

        while (true)
        {
            //masquer le curseur et afficher le grand titre
            Console.CursorVisible = false;
            EffacerEtAfficherGrandTitre();
            Console.BackgroundColor = COULEUR_FOND;
            Console.ForegroundColor = COULEUR_TITRE;

            //Afficher les options du menu
            Console.WriteLine();
            AfficherTexteCentre("Menu");
            Console.WriteLine();
            Console.WriteLine("1. Jouer une partie".PadLeft(45));
            Console.WriteLine("2. Afficher l'aide".PadLeft(44));
            Console.WriteLine("3. Afficher les scores".PadLeft(48));
            Console.WriteLine("4. Changer la configuration".PadLeft(53));
            if (EstConnecte())
            {
                Console.WriteLine("5. Déconnexion".PadLeft(40));
            }
            else
            {
                Console.WriteLine("5. Connexion".PadLeft(38));
            }
            Console.WriteLine("Q. Quitter le jeu".PadLeft(43));
            Console.WriteLine();
            AfficherTexteCentre(EstConnecte() ? "Connecté : " + PSEUDO_CONNECTE : "Non connecté");
            Console.WriteLine();
            //Lire la touche et exécuter l'action correspondante
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    return true;               // Lancer une partie
                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    AfficherAide(false); break; // Afficher l'aide
                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    AfficherScores(); break;    // Afficher les scores
                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    ChangerConfiguration(); break; // Changer la config
                case ConsoleKey.D5:
                case ConsoleKey.NumPad5:
                    if (EstConnecte())
                    {
                        SeDeconnecter();
                    }
                    else
                    {
                        SeConnecter();
                    }
                    break;
                case ConsoleKey.Q:
                    return false;               // Quitter le jeu
            }
        }
    }

    /// <summary>
    /// Affichage de l'aide
    /// Ne pas utiliser en tests unitaires
    /// </summary>
    /// <param name="bonus">Indique si le bonus est activé ou pas</param>
    public static void AfficherAide(bool bonus)
    {
        // FONCTION(S) A UTILISER: 
        // - EffacerEtAfficherGrandTitre()
        // - AttendreTouche()

        // MATIERE A UTILISER
        // - affichage à la Console

        // Efface l'écran et affiche le grand titre du jeu
        EffacerEtAfficherGrandTitre();
        Console.BackgroundColor = COULEUR_FOND;
        Console.ForegroundColor = COULEUR_TITRE;
        Console.WriteLine();

        //Affiche les règles du jeu
        Console.WriteLine("".PadLeft(3) + "Le but du jeu est de faire avancer un serpent python en lui faisant manger");
        Console.WriteLine("".PadLeft(3) + "des gâteaux qui le font grandir pour atteindre la plus grande taille");
        Console.WriteLine("".PadLeft(3) + "possible. La vitesse de déplacement augmente régulièrement et ne redevient");
        Console.WriteLine("".PadLeft(3) + "lente que lorsque le serpent mange un gâteau.");
        Console.WriteLine("".PadLeft(3) + "Les commandes de déplacement sont les flèches du clavier.");
        Console.WriteLine("".PadLeft(3) + "Appuyez sur la barre d'espace pour mettre le jeu en pause.");
        Console.WriteLine("".PadLeft(3) + "La partie se termine si le serpent cogne un bord ou se mord lui-même.");
        Console.WriteLine();

        // Informe le joueur des fonctionnalités disponibles après une partie
        Console.WriteLine("".PadLeft(3) + "À la fin d'une partie, on peut donner son pseudo pour sauver son score.");
        Console.WriteLine();
        Console.WriteLine("".PadLeft(3) + "On peut également visualiser les meilleurs scores");
        Console.WriteLine("".PadLeft(3) + "et changer la configuration du jeu (taille et couleurs).");
        Console.WriteLine();

        // Invite le joueur à appuyer sur ENTER pour retourner au menu principal
        AfficherTexteCentre("Enfoncez ENTER pour revenir au menu...");
        AttendreTouche();
    }

    /// <summary>
    /// Changement de la configuration du jeu (taille, couleur...)
    /// Ces paramètres sont des variables globales déclarées dans le module "Declaration"
    /// Ne pas utiliser en tests unitaires
    /// </summary>
    public static void ChangerConfiguration()
    {
        // FONCTION(S) A UTILISER: 
        // - EffacerEtAfficherGrandTitre()
        // - AfficherTexteCentre()
        // - LireConfiguration()

        // MATIERE A UTILISER
        // - affichage à la Console
        // - lecture de touches du clavier de la Console
        // - switch

        //efface l'écran
        Console.Clear();
        Console.BackgroundColor = COULEUR_FOND;
        Console.ForegroundColor = COULEUR_TITRE;
        //Affiche le titre au centre de l'écran
        EffacerEtAfficherGrandTitre();
        Console.WriteLine();
        //Affiche "configurations" au centre de l'écran
        AfficherTexteCentre("configurations");
        Console.WriteLine();
        // Récupérer tous les fichiers de configuration dans le dossier Config
        // (adapter l'extension selon ton format : *.cfg, *.ini, etc.)
        string[] fichier = Directory.GetFiles("Config", "*.config");
        if (fichier.Length == 0)
        {
            AfficherTexteCentre("Aucune configuration disponible.");
            AfficherTexteCentre("Appuyez sur une touche pour revenir au menu...");
            Console.ReadKey(true);
        }
        // Afficher uniquement la valeur de NOM (première ligne) de chaque fichier
        for (int i = 0; i < fichier.Length; i++)
        {
            string premiereLigne = File.ReadLines(fichier[i]).First(); // Lit uniquement la 1ère ligne
            string nomConfig = premiereLigne.Split('=')[1];             // Récupère la valeur après "NOM="
            AfficherTexteCentre((i + 1) + ". " + nomConfig);           // Affiche ex: "1. Couleur"
        }
        Console.WriteLine();
        AfficherTexteCentre("Choisissez une configuration (1-" + fichier.Length + ") : ");

        ConsoleKey touche = Console.ReadKey(true).Key;

        int choix = -1;

        switch (touche)
        {
            case ConsoleKey.D1:
            case ConsoleKey.NumPad1:
                choix = 1;
                break;

            case ConsoleKey.D2:
            case ConsoleKey.NumPad2:
                choix = 2;
                break;

            case ConsoleKey.D3:
            case ConsoleKey.NumPad3:
                choix = 3;
                break;

            case ConsoleKey.D4:
            case ConsoleKey.NumPad4:
                choix = 4;
                break;

            case ConsoleKey.D5:
            case ConsoleKey.NumPad5:
                choix = 5;
                break;

            case ConsoleKey.D6:
            case ConsoleKey.NumPad6:
                choix = 6;
                break;

            case ConsoleKey.D7:
            case ConsoleKey.NumPad7:
                choix = 7;
                break;

            case ConsoleKey.D8:
            case ConsoleKey.NumPad8:
                choix = 8;
                break;

            case ConsoleKey.D9:
            case ConsoleKey.NumPad9:
                choix = 9;
                break;
        }

        if (choix < 1 || choix > fichier.Length)
        {
            AfficherTexteCentre("Choix invalide. Retour au menu principal...");
            Console.ReadKey(true);
        }
        else
        {
            // Envoi du fichier choisi à LireConfiguration
            string fichierChoisi = fichier[choix - 1];
            LireConfiguration(fichierChoisi);
        }
    }

    /// <summary>
    /// Affichage des meilleurs scores
    /// Ne pas utiliser en tests unitaires
    /// </summary>
    public static void AfficherScores()
    {
        // FONCTION(S) A UTILISER: 
        // - EffacerEtAfficherGrandTitre()
        // - LireScores()
        // - AttendreTouche()

        // MATIERE A UTILISER
        // - affichage à la Console
        // - utilisation d'une Liste de Structures
        // - switch

        // Efface l'écran et affiche le grand titre du jeu
        EffacerEtAfficherGrandTitre();

        // Définit les couleurs d'affichage
        Console.BackgroundColor = COULEUR_FOND;
        Console.ForegroundColor = COULEUR_TITRE;

        // Affiche le titre de la section
        AfficherTexteCentre("Meilleurs Scores");
        Console.WriteLine();

        // Récupère les 5 meilleurs scores depuis la base de données
        List<ScorePartie>? scores = new();
        string messageDerreur;
        if (EstConnecte())
        {
            scores = LireScoresJoueur(PSEUDO_CONNECTE, 5, out messageDerreur);
        }
        else
        {
            scores = LireScores(5, out messageDerreur);
        }

        switch (scores)
        {
            case null:
                // Erreur lors de la lecture en base de données
                AfficherTexteCentre("Erreur DB : " + messageDerreur);
                break;

            case { Count: 0 }:
                // Aucun score n'a encore été enregistré
                AfficherTexteCentre("Aucun score enregistré.");
                break;

            default:
                // Calcule la largeur de colonne en parcourant tous les pseudos pour trouver le plus long
                int colWidth = "Pseudo".Length;
                foreach (ScorePartie entry in scores)
                {
                    if (entry.pseudo.Length > colWidth)
                    {
                        colWidth = entry.pseudo.Length;
                    }
                }

                // Affiche l'en-tête du tableau avec les colonnes "Pseudo" , "Points" et "Temp"
                Console.WriteLine("".PadLeft(30) + $" {"Pseudo".PadRight(colWidth)}┃ {"Points".PadRight(9)}┃ {"Temps"}");

                // Affiche une ligne de séparation adaptée à la largeur de la colonne pseudo
                Console.WriteLine("".PadLeft(30) + "━".PadLeft(colWidth + 1, '━') + "╋" + "━".PadLeft(10, '━') + "╋" + "━".PadLeft(10, '━'));

                // Parcourt chaque entrée du leaderboard et affiche ses données
                foreach (ScorePartie entry in scores)
                {
                    // Affiche le pseudo aligné à gauche (rembourré avec des espaces) , les points et le temps
                    Console.WriteLine("".PadLeft(30) + $"{entry.pseudo.PadRight(colWidth + 1)}┃ {entry.point.ToString().PadRight(9)}┃ {entry.duree}");
                }
                break;
        }

        Console.WriteLine();

        // Attend que le joueur appuie sur ENTER pour revenir au menu
        AfficherTexteCentre("Appuyez sur ENTER pour revenir au menu...");
        AttendreTouche();
    }


    /// <summary>
    /// Affiche la fin de partie (Game Over), demande le pseudo du joueur et sauve son score
    /// A ne pas utiliser en tests unitaires
    /// </summary>
    /// <param name="partie">structure de la partie qui contient les informations sur la partie (score)</param>
    public static void TerminerPartie(Partie partie)
    {
        // FONCTION(S) A UTILISER: 
        // - AjouterScore()
        // - AttendreTouche()

        // MATIERE A UTILISER
        // - affichage à la Console
        // - positionnement du curseur de la console

        //Bonus
        JouerSon("aie.wav");
        // Calculer le centre du terminal
        int centreX = Console.WindowWidth / 2;
        int centreY = Console.WindowHeight / 2;
        int margeHaut = (Console.WindowHeight - ECRAN_HAUTEUR - 2) / 2;

        // Définir les couleurs de fond et de titre pour l'écran de game over
        Console.BackgroundColor = COULEUR_FOND;
        Console.ForegroundColor = COULEUR_TITRE;

        string ligne1 = "█▀▀ ▄▀█ █▀▄▀█ █▀▀  █▀█ █░█ █▀▀ █▀█";
        string ligne2 = "█▄█ █▀█ █░▀░█ ██▄  █▄█ ▀▄▀ ██▄ █▀▄";

        // Centrer le texte horizontalement en tenant compte de sa longueur
        int posXGameOver = (Console.WindowWidth - ligne1.Length) / 2;

        // Afficher le message de game over centré verticalement et horizontalement
        Console.BackgroundColor = ConsoleColor.Red;
        Console.SetCursorPosition(posXGameOver, centreY);
        Console.WriteLine(ligne1);
        Console.SetCursorPosition(posXGameOver, centreY + 1);
        Console.WriteLine(ligne2);

        // Passer à la couleur de texte normale pour la saisie du pseudo
        Console.ResetColor();
        Console.BackgroundColor = COULEUR_FOND;
        int posX;
        //Calcule la durée de la partie en secondes avant la sauvegarde
        CalculerDureePartie(ref partie);

        if (EstConnecte())
        {
            // Le joueur est connecté : on enregistre directement avec son pseudo
            if (AjouterScore(PSEUDO_CONNECTE, partie.point, partie.duree, out string messageDerreur))
            {
                posX = (Console.WindowWidth - "Score sauvegardé automatiquement !".Length) / 2;
                Console.SetCursorPosition(posX, margeHaut + ECRAN_HAUTEUR + 2);
                Console.Write("Score sauvegardé automatiquement !");
            }
            else
            {
                posX = (Console.WindowWidth - ("Score non sauvegardé : " + messageDerreur).Length) / 2;
                Console.SetCursorPosition(posX, margeHaut + ECRAN_HAUTEUR + 2);
                Console.Write("Score non sauvegardé : " + messageDerreur);
            }
        }
        else
        {
            // Le joueur n'est pas connecté : on demande son pseudo
            posX = (Console.WindowWidth - "Entrez votre pseudo (3-20 lettres/tiret): ".Length) / 2;
            Console.SetCursorPosition(posX, margeHaut + ECRAN_HAUTEUR + 2);
            Console.Write("Entrez votre pseudo (3-20 lettres/tiret): ");

            // Lire le pseudo entré par le joueur
            string? pseudo = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(pseudo))
            {
                if (AjouterScore(pseudo, partie.point, partie.duree, out string messageDerreur))
                {
                    Console.SetCursorPosition(posX, margeHaut + ECRAN_HAUTEUR + 2);
                    Console.Write("Appuyez sur une touche pour continuer...");
                }
                else
                {
                    Console.SetCursorPosition(posX, margeHaut + ECRAN_HAUTEUR + 2);
                    Console.Write("Score non sauvegardé : " + messageDerreur);
                }
            }
        }

        // Attendre une touche avant de continuer
        AttendreTouche();
    }

    /// <summary>
    /// Affiche le score, la durée de la partie et la vitesse en haut de l'écran
    /// </summary>
    /// <param name="partie">structure de la partie qui contient les informations à afficher</param>
    /// <param name="largeurMargeGauche">largeur de la marge de gauche de l'affichage (décalage pour centrer)</param>
    public static void AfficherScoreCourant(Partie partie, int largeurMargeGauche)
    {
        // MATIERE A UTILISER
        // - affichage à la Console
        // - positionnement du curseur de la console
        // - manipulation de chaînes de caractères (padding...)

        // Sauvegarde la position actuelle du curseur pour la restaurer après l'affichage
        int cursorX = Console.CursorLeft;
        int cursorY = Console.CursorTop;
        // Calcule la durée écoulée depuis le début de la partie
        // Si DebutPartie n'est pas encore initialisé, on affiche 0s
        TimeSpan duree = partie.DebutPartie == DateTime.MinValue
        ? TimeSpan.Zero : DateTime.Now - partie.DebutCalcul;
        // Formate les informations à afficher
        string score = $"Score : {partie.point}";
        string temps = $"Temps : {(int)duree.TotalMinutes:D2}:{duree.Seconds:D2}";
        string vitesse = $"Vitesse : {partie.vitesse}";
        // Positionne le curseur en haut à gauche du terrain (ligne 0)
        Console.SetCursorPosition(largeurMargeGauche, 0);
        Console.ForegroundColor = COULEUR_TITRE;
        //BONUS
        int padding = ECRAN_LARGEUR / 3;
        // Affiche les trois informations côte à côte, séparées par des espaces
        // PadRight garantit une largeur fixe pour éviter les résidus d'affichage précédent
        Console.Write(score.PadRight(padding));
        Console.Write(temps.PadRight(padding));
        Console.Write(vitesse.PadRight(padding));
        // Restaure la position du curseur pour ne pas perturber le dessin du jeu 
        Console.SetCursorPosition(cursorX, cursorY);
    }

    /// <summary>
    /// Dessine le jeu complet à l'écran
    /// A ne pas utiliser en tests unitaires
    /// </summary>
    public static void DessinerJeuDepart(Partie partie)
    {
        // FONCTION(S) A UTILISER: 
        // - AfficherScoreCourant()
        // - DessinerAnneau()
        // - DessinerGateau()

        // MATIERE A UTILISER
        // - affichage à la Console
        // - positionnement du curseur de la console

        // Initialisation de l'écran
        Console.BackgroundColor = COULEUR_FOND;
        Console.Clear();

        // Marges pour centrer le jeu (identiques des deux côtés)
        int margeGauche = (Console.WindowWidth - ECRAN_LARGEUR - 2) / 2;
        int margeHaut = (Console.WindowHeight - ECRAN_HAUTEUR - 2) / 2;
        // Affichage du score
        AfficherScoreCourant(partie, margeGauche);

        // Dessin de la bordure
        Console.ForegroundColor = COULEUR_BORDURE;

        // Bord haut
        Console.SetCursorPosition(margeGauche, margeHaut);
        Console.Write(COIN_HAUT_GAUCHE + new string(BORD_HAUT[0], ECRAN_LARGEUR) + COIN_HAUT_DROITE);

        // Côtés gauche et droit
        for (int y = 0; y < ECRAN_HAUTEUR; y++)
        {
            Console.SetCursorPosition(margeGauche, margeHaut + 1 + y);
            Console.Write(COTE_GAUCHE);
            Console.SetCursorPosition(margeGauche + ECRAN_LARGEUR + 1, margeHaut + 1 + y);
            Console.Write(COTE_DROITE);
        }

        // Bord bas (symétrique au bord haut)
        Console.SetCursorPosition(margeGauche, margeHaut + ECRAN_HAUTEUR + 1);
        Console.Write(COIN_BAS_GAUCHE + new string(BORD_BAS[0], ECRAN_LARGEUR) + COIN_BAS_DROITE);

        // Dessin des anneaux du serpent
        for (int i = 0; i < partie.Anneaux.Count; i++)
        {
            // i == 0 -> c'est la tête du serpent
            DessinerAnneau(partie.Anneaux[i], i == 0, partie.directions);
        }

        // Dessin du gâteau
        DessinerGateau(partie.PositionGateau);
    }


    /// <summary>
    /// Dessine un anneau du serpent
    /// La position à l'écran doit tenir compte du fait que les cases de jeu occupent deux cases à l'écran
    /// et que le jeu est dans un cadre centré à l'écran
    /// </summary>
    /// <param name="caseADessiner">Case de jeu à dessiner</param>
    public static void DessinerAnneau(CaseDeJeu caseADessiner, bool caseDeTete, Directions direction)
    {
        // MATIERE A UTILISER
        // - affichage à la Console
        // - positionnement du curseur de la console

        // Calcul de la position à l'écran
        // Marge identique à DessinerJeuDepart pour rester dans le cadre
        int margeGauche = (Console.WindowWidth - ECRAN_LARGEUR - 2) / 2;
        int margeHaut = (Console.WindowHeight - ECRAN_HAUTEUR - 2) / 2;

        // +1 pour passer le bord gauche, *2 car chaque case = 2 caractères
        int xEcran = margeGauche + 1 + (caseADessiner.X * 2);
        // +1 pour passer le bord haut
        int yEcran = margeHaut + 1 + caseADessiner.Y;

        Console.SetCursorPosition(xEcran, yEcran);

        // Couleur selon tête ou corps
        Console.ForegroundColor = caseDeTete ? COULEUR_TETE_SERPENT : COULEUR_SERPENT;

        // Dessin du corps
        if (!caseDeTete)
        {
            Console.Write(ANNEAU);
            return;
        }

        string dessinTete = "";

        switch (direction)
        {
            case Directions.Haut:
                dessinTete = TETE_HAUT;
                break;

            case Directions.Bas:
                dessinTete = TETE_BAS;
                break;

            case Directions.Gauche:
                dessinTete = TETE_GAUCHE;
                break;

            default:
                dessinTete = TETE_DROITE;
                break;
        }

        Console.Write(dessinTete);
    }

    /// <summary>
    /// Dessine un gâteau
    /// La position à l'écran doit tenir compte du fait que les cases de jeu occupent deux cases à l'écran
    /// et que le jeu est dans un cadre centré à l'écran
    /// </summary>
    /// <param name="caseADessiner">Case de jeu à dessiner</param>
    public static void DessinerGateau(CaseDeJeu caseADessiner)
    {
        // MATIERE A UTILISER
        // - affichage à la Console
        // - positionnement du curseur de la console

        // Calcul de la position à l'écran
        // Marge identique à DessinerJeuDepart pour rester dans le cadre
        int margeGauche = (Console.WindowWidth - ECRAN_LARGEUR - 2) / 2;
        int margeHaut = (Console.WindowHeight - ECRAN_HAUTEUR - 2) / 2;

        // +1 pour passer le bord gauche, *2 car chaque case = 2 caractères
        int xEcran = margeGauche + 1 + (caseADessiner.X * 2);
        // +1 pour passer le bord haut
        int yEcran = margeHaut + 1 + caseADessiner.Y;

        Console.SetCursorPosition(xEcran, yEcran);

        // Dessin du gâteau
        Console.ForegroundColor = COULEUR_GATEAU;
        Console.Write(GATEAUX);
    }

    /// <summary>
    /// Efface la queue du serpent en dessinant des cases vides (espaces)
    /// La position à l'écran doit tenir compte du fait que les cases de jeu occupent deux cases à l'écran
    /// et que le jeu est dans un cadre centré à l'écran
    /// </summary>
    /// <param name="caseAEffacer">Case de jeu à effacer</param>
    public static void EffacerQueue(CaseDeJeu caseAEffacer)
    {
        // MATIERE A UTILISER
        // - affichage à la Console
        // - positionnement du curseur de la console

        // Si les coordonnées sont invalides (-1,-1), on ne fait rien
        if (caseAEffacer.X < 0 || caseAEffacer.Y < 0)
        {
            return;
        }

        // Calculer la marge gauche pour centrer le jeu horizontalement
        int margeGauche = (Console.WindowWidth - (ECRAN_LARGEUR + 2)) / 2;
        if (margeGauche < 0)
        {
            margeGauche = 0;
        }
        // Calculer la marge haute pour centrer le jeu verticalement
        int margeHaut = (Console.WindowHeight - (ECRAN_HAUTEUR + 6)) / 2;
        if (margeHaut < 0)
        {
            margeHaut = 0;
        }
        // Calculer la position réelle du curseur à l'écran
        int xEcran = margeGauche + 1 + (caseAEffacer.X * 2);
        int yEcran = margeHaut + 2 + caseAEffacer.Y;

        // Bloquer les coordonnées dans les limites de la fenêtre
        if (xEcran < 0)
        {
            xEcran = 0;
        }
        if (xEcran > Console.WindowWidth - 1)
        {
            xEcran = Console.WindowWidth - 1;
        }
        if (yEcran < 0)
        {
            yEcran = 0;
        }
        if (yEcran > Console.WindowHeight - 1)
        {
            yEcran = Console.WindowHeight - 1;
        }

        // Positionner le curseur et effacer visuellement la case
        Console.SetCursorPosition(xEcran, yEcran);
        Console.Write("  ");
    }

    /// <summary>
    /// Met à jour le dessin du jeu à l'écran sans tout redessiner pour que cela soit plus rapide
    /// Donc, on dessine la nouvelle tête et on efface la queue
    /// A ne pas utiliser en tests unitaires
    /// </summary>
    public static void DessinerChangementsDuJeu(ref Partie partie, bool bonus = true)
    {
        // FONCTION(S) A UTILISER: 
        // - AfficherScoreCourant()
        // - DessinerAnneau()
        // - DessinerGateau()
        // - EffacerQueue()

        // MATIERE A UTILISER
        // - affichage à la Console
        // - positionnement du curseur de la console

        // BONUS POSSIBLE
        // - ambiance sonore

        Console.BackgroundColor = COULEUR_FOND;
        Console.SetCursorPosition(0, 0);

        // Marges pour centrer le jeu (identiques des deux côtés)
        int margeGauche = (Console.WindowWidth - ECRAN_LARGEUR - 2) / 2;
        int margeHaut = (Console.WindowHeight - ECRAN_HAUTEUR - 2) / 2;

        // Affichage du score
        AfficherScoreCourant(partie, margeGauche);

        // Dessin de la bordure
        Console.ForegroundColor = COULEUR_BORDURE;

        // Bord haut
        Console.SetCursorPosition(margeGauche, margeHaut);
        Console.Write(COIN_HAUT_GAUCHE + new string(BORD_HAUT[0], ECRAN_LARGEUR) + COIN_HAUT_DROITE);

        // Côtés gauche et droit
        for (int y = 0; y < ECRAN_HAUTEUR; y++)
        {
            Console.SetCursorPosition(margeGauche, margeHaut + 1 + y);
            Console.Write(COTE_GAUCHE);
            Console.SetCursorPosition(margeGauche + ECRAN_LARGEUR + 1, margeHaut + 1 + y);
            Console.Write(COTE_DROITE);
        }

        // Bord bas (symétrique au bord haut)
        Console.SetCursorPosition(margeGauche, margeHaut + ECRAN_HAUTEUR + 1);
        Console.Write(COIN_BAS_GAUCHE + new string(BORD_BAS[0], ECRAN_LARGEUR) + COIN_BAS_DROITE);

        // Dessin des anneaux du serpent
        for (int i = 0; i < partie.Anneaux.Count; i++)
        {
            // i == 0 -> c'est la tête du serpent
            DessinerAnneau(partie.Anneaux[i], i == 0, partie.directions);
        }

        // Dessin du gâteau
        DessinerGateau(partie.PositionGateau);
        EffacerQueue(partie.QueueAAfficher);
        //Jouer le son miam quand le serpent mange un gâteau
        if (partie.GateauMange)
        {
            JouerSon("miam.wav");
            partie.GateauMange = false;
        }
    }

    /// <summary>
    /// Commence le comptage du temps pour calculer et afficher un déplacement
    /// Le résultat est mémorisé dans un des champs de la structure Partie
    /// Ne pas utiliser en tests unitaires
    /// </summary>
    public static void MemoriserTempsDebutCalculs(ref Partie partie)
    {
        // MATIERE A UTILISER
        // - ref

        partie.DebutPartie = DateTime.Now;
    }

    /// <summary>
    /// Fonction qui met en attente le joueur en fonction de la vitesse (avec Thread.Sleep)
    /// La fonction calcule l'intervalle en millisecondes depuis le début du temps de calcul
    /// et soustrait cette valeur au temps d'attente sans toutefois avoir un temps d'attente négatif
    /// Ne pas utiliser en tests unitaires
    /// </summary>
    public static void AttendreSelonLaVitesse(Partie partie)
    {
        // MATIERE A UTILISER
        // - Thread.Sleep

        // Calculer le temps écoulé depuis le début de la partie
        TimeSpan timeSpan = partie.DebutCalcul.Subtract(partie.DebutPartie);

        // Calculer le temps d'attente : plus la vitesse est élevée, moins on attend
        // On soustrait aussi le temps déjà écoulé pour compenser le temps de calcul
        partie.Temp = 140 - partie.vitesse - timeSpan.TotalSeconds;

        // Mettre le thread en pause pour réguler la vitesse du jeu
        Thread.Sleep((int)partie.Temp);
    }


    /// <summary>
    /// Lit s'il y a une entrée au clavier et applique le changement correspondant
    /// Attention: si une touche est maintenue enfoncée, elle n'est lue qu'une fois
    /// A ne pas utiliser en tests unitaires
    /// </summary>
    public static void LireDeplacementAuClavier(ref Partie partie)
    {
        // FONCTION(S) A UTILISER: 
        // - CalculerNouvelleDirection()

        // MATIERE A UTILISER
        // - Lecture des touches au clavier

        // Si aucune touche n'est disponible dans le buffer, on quitte immédiatement
        if (!Console.KeyAvailable)
        {
            return;
        }
        // Lire la première touche disponible (true = ne pas afficher le caractère)
        ConsoleKeyInfo key = Console.ReadKey(true);
        // Vider le buffer : on garde uniquement la dernière touche pressée
        // (évite les inputs en file d'attente si le joueur a appuyé plusieurs fois)
        while (Console.KeyAvailable)
        {
            key = Console.ReadKey(true);
        }
        //Si la touche ESPACE est pressée, on met le jeu en pause
        while (key.Key == ConsoleKey.Spacebar)
        {
            MettreEnPause(ref partie);
            return;
        }
        Directions? directions = null;

        switch (key.Key)
        {
            case ConsoleKey.UpArrow:
                directions = Directions.Haut;
                break;

            case ConsoleKey.DownArrow:
                directions = Directions.Bas;
                break;

            case ConsoleKey.LeftArrow:
                directions = Directions.Gauche;
                break;

            case ConsoleKey.RightArrow:
                directions = Directions.Droite;
                break;
        }
        // Mettre à jour la direction uniquement si une flèche a été pressée
        if (directions.HasValue)
        {
            partie.directions = CalculerNouvelleDirection(partie.directions, directions.Value);
        }
    }

    //BONUS
    public static void AjouterCompteur()
    {
        // Vérifie si la narration a déjà été affichée
        if (!narrationDejaAffichee)
        {
            // Affiche la narration uniquement la première fois
            AfficherNarration();

            // Marque la narration comme déjà affichée
            narrationDejaAffichee = true;
        }

        // Chemin vers le fichier audio de démarrage (remonte 4 niveaux depuis le dossier d'exécution)
        string bonus = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "..", "..", "..", "..",
            "Sons", "mariostart.wav"
        );

        // Configure le processus pour lire le fichier audio via aplay (Linux)
        ProcessStartInfo start = new()
        {
            FileName = "aplay",                  // Lecteur audio Linux 
            Arguments = bonus,                   // Chemin du fichier son passé en argument
            RedirectStandardOutput = true,       // Redirige la sortie standard pour éviter l'affichage console
            RedirectStandardError = true,        // Redirige les erreurs pour éviter l'affichage console
        };

        // Lance la lecture du son en arrière-plan
        audio = Process.Start(start);

        // Tableau contenant les frames ASCII du compte à rebours (3, 2, 1, GO)
        string[] countdown = new string[]
        {
            // Chiffre 3
            @"███░
            ░██░
            ░██░
            ░██░
            ████",

            // Chiffre 2
            @"█████▄
            ░░░░██
            ▄████▀
            ██░░░░
            ██████",

            // Chiffre 1
            @"█████▄
            ░░░░██
            ░████░
            ░░░░██
            █████▀",

            // "GO !"
            @"
            ▄██████░▄█████▄
            ██░░░░░░██░░░██
            ██░░███░██░░░██
            ██░░░██░██░░░██
            ▀█████▀░▀█████▀"
        };
        Console.BackgroundColor = COULEUR_FOND;
        Console.ForegroundColor = COULEUR_TITRE;
        // Parcourt chaque frame du compte à rebours
        foreach (string frame in countdown)
        {
            Console.Clear();

            // Découpe la frame en lignes individuelles
            string[] lignes = frame.Split('\n');

            // Positionne le curseur à la ligne 8 pour centrer verticalement dans la console
            Console.SetCursorPosition(0, 8);

            // Affiche chaque ligne centrée horizontalement
            foreach (string ligne in lignes)
            {
                AfficherTexteCentre(ligne.Trim()); // Trim() supprime les espaces/indentation résiduels
            }

            // Pause d'une seconde entre chaque frame
            Thread.Sleep(1000);

            Console.Clear();
        }
    }
    // BONUS : Affiche une narration introductive avant le lancement du jeu
    public static void AfficherNarration()
    {
        // Efface l'écran avant d'afficher la narration
        Console.Clear();

        // Texte narratif de l'introduction du jeu Snake
        string[] narration = new string[]
        {
            "Il était une fois, dans un monde pixelisé et sinueux,",
            "un serpent affamé à la recherche de son prochain festin.",
            "Toi, maître du serpent, tu guides sa course infinie,",
            "à travers un terrain où chaque gâteau le fait grandir.",
            "",
            "Mais attention... plus il grandit, plus le danger est grand.",
            "Un faux mouvement, et c'est la fin.",
            "",
            "Sauras-tu mener ton serpent vers la gloire ?",
            ""
        };
        Console.BackgroundColor = COULEUR_FOND;
        Console.ForegroundColor = COULEUR_TITRE;
        Console.SetCursorPosition(0, 6);
        // Affiche chaque ligne avec une pause pour créer un effet de suspense
        foreach (string ligne in narration)
        {
            // Affiche la ligne centrée à l'écran
            AfficherTexteCentre(ligne);

            // Pause entre chaque ligne pour l'effet de suspense
            Thread.Sleep(1500);
        }

        // Mémorise la ligne où afficher le message clignotant
        int ligneMessage = Console.CursorTop + 2;

        // Indicateur pour alterner l'affichage du message (clignotement)
        bool visible = true;

        // Boucle de clignotement jusqu'à ce que le joueur appuie sur ENTRÉE
        while (true)
        {
            // Positionne le curseur sur la ligne du message
            Console.SetCursorPosition(0, ligneMessage);

            // Affiche ou efface le message selon l'état du clignotement
            if (visible)
                AfficherTexteCentre(">>> Appuyez sur [ENTRÉE] pour commencer <<<");
            else
                AfficherTexteCentre(new string(' ', 45));

            // Inverse l'état du clignotement
            visible = !visible;

            // Quitte la boucle si le joueur appuie sur ENTRÉE
            if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Enter)
                break;

            // Pause entre chaque clignotement
            Thread.Sleep(700);
        }

        // Efface l'écran après la narration
        Console.Clear();
    }
    // Affiche l'écran de connexion et demande un pseudo à l'utilisateur
    public static void SeConnecter()
    {
        EffacerEtAfficherGrandTitre();
        Console.BackgroundColor = COULEUR_FOND;
        Console.ForegroundColor = COULEUR_TITRE;
        Console.WriteLine();
        AfficherTexteCentre("Connexion");
        Console.WriteLine();

        // Prépare l'invite de saisie centrée dans la console
        string invite = "Pseudo (3-20 lettres/tiret): ";
        int posX = Math.Max(0, (Console.WindowWidth - invite.Length - LONGUEUR_PSEUDO_MAX) / 2);

        // Affiche l'invite et récupère le pseudo saisi
        Console.CursorVisible = true;
        Console.SetCursorPosition(posX, Console.CursorTop);
        Console.Write(invite);
        string? pseudo = Console.ReadLine();
        Console.CursorVisible = false;

        // Tente la connexion et affiche le résultat
        Console.WriteLine();
        if (ConnecterJoueur(pseudo, out string messageDerreur))
            AfficherTexteCentre("Connecté en tant que " + PSEUDO_CONNECTE);
        else
            AfficherTexteCentre("Connexion impossible : " + messageDerreur);

        Console.WriteLine();
        AfficherTexteCentre("Appuyez sur ENTER pour revenir au menu...");
        AttendreTouche();
    }

    // Déconnecte le joueur actuel et affiche un message de confirmation
    public static void SeDeconnecter()
    {
        // Sauvegarde le pseudo avant déconnexion pour l'afficher ensuite
        string? ancienPseudo = PSEUDO_CONNECTE;

        DeconnecterJoueur(NOM_FICHIER_SESSION);

        EffacerEtAfficherGrandTitre();
        Console.BackgroundColor = COULEUR_FOND;
        Console.ForegroundColor = COULEUR_TITRE;
        Console.WriteLine();

        // Affiche un message différent selon si un joueur était connecté ou non
        AfficherTexteCentre(string.IsNullOrWhiteSpace(ancienPseudo)
            ? "Aucun compte connecté."
            : "Compte déconnecté : " + ancienPseudo);

        Console.WriteLine();
        AfficherTexteCentre("Appuyez sur ENTER pour revenir au menu...");
        AttendreTouche();
    }

    /// <summary>
    /// Joue un son court (wav) en lançant un processus externe.
    /// - On évite d'ajouter des packages audio (consigne) et on reste sur le pattern ProcessStartInfo + Process.Start.
    /// - Best-effort: si l'audio n'est pas disponible (pas de lecteur, pas de périphérique, etc.), le jeu continue.
    /// - Linux: `aplay`
    /// </summary>
    public static void JouerSon(string fichierSon)
    {
        try
        {
            //Construit le chemin vers le dossier son
            string chemin = TrouverSon(fichierSon);

            //Si le chemin n'existe pas, on sort
            if (!File.Exists(chemin))
            {
                return;
            }

            //Configuration du processus Linux
            ProcessStartInfo start = new()
            {
                //Linux: utilise le aplay
                FileName = "aplay",
                Arguments = $"\"{chemin}\"",
                //Lance le processus sans fenêtre visible
                UseShellExecute = false,
                CreateNoWindow = true,
                //Redirige les sorties pour que le aplay ne
                //pollue l'affichage console avec des ^[O
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true
            };

            //Lance le processus
            audio = Process.Start(start);
        }
        catch
        {
            //On ignore volontairement toute erreur audio
            //pour ne jamais bloquer le jeu
        }
    }
    public static void MettreEnPause(ref Partie partie)
    {
        // Sauvegarde l'état actuel du jeu pour le restaurer après la pause
        bool jeuEtaitEnCours = partie.PartieEnCours;
        partie.PartieEnCours = false;

        // Mémorise l'heure à laquelle la pause commence
        DateTime debutPause = DateTime.Now;

        // Efface l'écran avant d'afficher le message de pause (évite l'empilement du texte)
        Console.Clear();
        Console.BackgroundColor = COULEUR_FOND;
        Console.ForegroundColor = COULEUR_TITRE;

        // Calcule la ligne centrale de l'écran pour centrer verticalement le message
        int ligneCentrale = Console.WindowHeight / 2;

        // Affiche le message de pause centré à l'écran
        Console.ForegroundColor = COULEUR_TITRE;
        Console.SetCursorPosition(0, ligneCentrale - 1);
        AfficherTexteCentre("PAUSE");
        Console.SetCursorPosition(0, ligneCentrale + 1);
        AfficherTexteCentre("Appuyez sur une touche pour reprendre...");

        // Attend que le joueur appuie sur une touche pour continuer
        AttendreTouche();

        // Calcule combien de temps la pause a duré
        TimeSpan dureePause = DateTime.Now - debutPause;

        // Décale DebutPartie du temps passé en pause, pour que ce temps ne soit pas compté
        partie.DebutPartie = partie.DebutPartie.Add(dureePause);
        partie.DebutCalcul = partie.DebutCalcul.Add(dureePause);

        // Efface l'écran de pause avant de reprendre le jeu
        Console.Clear();

        // Restaure l'état du jeu après la pause
        partie.PartieEnCours = jeuEtaitEnCours;
    }
}