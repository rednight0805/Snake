using System.Globalization;

namespace Jeu;

public partial class Snake
{
    /// <summary>
    /// Convertit une chaîne de caractère en couleur de la Console
    /// La valeur par défaut est utilisée en cas d'erreur
    /// </summary>
    /// <param name="chaine">Couleur sous forme d'une chaîne de caractères</param>
    /// <param name="defaut">Couleur par défaut</param>
    /// <returns>Couleur de Console</returns>
    public static ConsoleColor ConvertirCouleur(string chaine, ConsoleColor defaut)
    {
        // Si la chaîne est vide ou nulle, on retourne la couleur par défaut
        if (string.IsNullOrEmpty(chaine))
        {
            return defaut;
        }

        ConsoleColor couleur;

        // On tente de convertir la chaîne en ConsoleColor
        if (Enum.TryParse(chaine, out couleur))
        {
            // Conversion réussie, on retourne la couleur trouvée
            return couleur;
        }
        else
        {
            // Conversion échouée, on retourne la couleur par défaut
            return defaut;
        }
    }

    /// <summary>
    /// Calcule les valeurs des paramètres qui dépendent de la configuration
    /// Cette fonction est appelée lorsqu'une configuration a été lue depuis un fichier,
    /// de façon à mettre à jour les autres paramètres dépendant de la configuration
    /// Par exemple: l'image du gâteau est initialisée avec la première image de gâteau lue depuis la configuration
    /// </summary>
    public static void CalculerParametres()
    {
        // Calcule les dimensions écran à partir des dimensions du terrain de jeu
        // Une case de jeu fait 2 caractères de large à l'écran
        ECRAN_LARGEUR = LARGEUR_JEU * 2;
        ECRAN_HAUTEUR = HAUTEUR_JEU;

        // Ajuste les dimensions si la console est plus petite que le terrain de jeu
        if (Console.WindowWidth < ECRAN_LARGEUR)
        {
            ECRAN_LARGEUR = Console.WindowWidth;
        }
        if (Console.WindowHeight < ECRAN_HAUTEUR)
        {
            ECRAN_HAUTEUR = Console.WindowHeight;
        }
        // Initialise le caractère du gâteau avec le premier caractère de la configuration
        // Si aucun dessin n'est défini, on utilise le caractère par défaut
        if (string.IsNullOrWhiteSpace(DESSIN_GATEAU_ACTUEL))
        {
            GATEAUX = '⬤';
        }
        else
        {
            GATEAUX = DESSIN_GATEAU_ACTUEL[0];
        }
    }

    /// <summary>
    /// Remplit les paramètres avec la configuration par défaut
    /// Cette fonction est appelée afin d'obtenir des valeurs par défaut pour tous les paramètres
    /// - au début du jeu
    /// - lorsqu'une configuration ne peut pas être lue depuis un fichier (exception)
    /// </summary>
    public static void ChargerConfigurationParDefaut()
    {
        // FONCTION(S) A UTILISER: 
        // - CalculerParametres()

        // Dimensions du terrain de jeu
        LARGEUR_JEU = 30;
        HAUTEUR_JEU = 20;
        // Dessin utilisé pour représenter le gâteau
        DESSIN_GATEAU_ACTUEL = "⬤";
        // Couleurs du serpent (corps et tête)
        COULEUR_SERPENT = ConsoleColor.White;
        COULEUR_TETE_SERPENT = ConsoleColor.White;
        // Couleur du gâteau affiché sur le terrain
        COULEUR_GATEAU = ConsoleColor.White;
        // Couleur du titre affiché en haut de l'écran
        COULEUR_TITRE = ConsoleColor.White;
        // Couleur de la bordure encadrant le terrain de jeu
        COULEUR_BORDURE = ConsoleColor.White;
        // Couleur du fond de la console
        COULEUR_FOND = ConsoleColor.Black;
        // Recalcule les paramètres dérivés suite au changement de configuration
        CalculerParametres();
    }

    /// <summary>
    /// Lit la configuration dans un fichier
    /// et change les paramètres du jeu correspondant à ce qui est lu
    /// (dimension du jeu, couleur, etc.)
    /// 
    /// En cas d'erreur, on utilise les valeurs par défaut
    /// 
    /// Exemple de fichier de configuration:
    /// LARGEUR_JEU=30
    /// HAUTEUR_JEU=20
    /// GATEAUX=⬤⚉✪☻◆◉
    /// COULEUR_SERPENT=DarkRed
    /// COULEUR_GATEAU=Cyan
    /// COULEUR_TITRE=White
    /// COULEUR_BORD=Gray
    /// COULEUR_FOND=Black
    /// 
    /// </summary>
    /// <param name="nomFichier">Nom de fichier contenant la configuration</param>
    public static void LireConfiguration(string nomFichier)
    {
        // FONCTION(S) A UTILISER: 
        // - ChargerConfigurationParDefaut()
        // - CalculerParametres()

        // MATIERE A UTILISER
        // - lecture des lignes du fichier 
        // - découpage d'une ligne pour extraire la clé et la valeur
        // - switch

        try
        {
            // Lit toutes les lignes du fichier de configuration
            string[] contenu = File.ReadAllLines(nomFichier);
            string[] ligne;

            // Parcourt chaque ligne du fichier
            for (int i = 0; i < contenu.Length; i++)
            {
                // Découpe la ligne en deux parties : clé et valeur (séparées par '=')
                ligne = contenu[i].Split('=', 2);

                // Si la ligne n'a pas de clé ou de valeur -> exception -> catch
                if (ligne.Length < 2 || string.IsNullOrWhiteSpace(ligne[0]) || string.IsNullOrWhiteSpace(ligne[1]))
                {
                    throw new Exception();
                }
                string cle = ligne[0];
                string valeur = ligne[1];

                // Applique la valeur au paramètre correspondant selon la clé
                switch (cle)
                {
                    // Dimensions du terrain de jeu
                    case "LARGEUR_JEU":
                        LARGEUR_JEU = int.Parse(valeur); // Lance une exception si invalide -> catch
                        break;
                    case "HAUTEUR_JEU":
                        HAUTEUR_JEU = int.Parse(valeur); // Lance une exception si invalide -> catch
                        break;

                    // Dessin utilisé pour représenter le gâteau
                    case "GATEAUX":
                        DESSIN_GATEAU_ACTUEL = valeur;
                        break;

                    // Couleur du corps du serpent
                    case "COULEUR_SERPENT":
                        COULEUR_SERPENT = ConvertirCouleur(valeur, ConsoleColor.White);
                        break;

                    // Couleur de la tête du serpent
                    case "COULEUR_TETE_SERPENT":
                        COULEUR_TETE_SERPENT = ConvertirCouleur(valeur, ConsoleColor.White);
                        break;

                    // Couleur du gâteau affiché sur le terrain
                    case "COULEUR_GATEAU":
                        COULEUR_GATEAU = ConvertirCouleur(valeur, ConsoleColor.White);
                        break;

                    // Couleur du titre affiché en haut de l'écran
                    case "COULEUR_TITRE":
                        COULEUR_TITRE = ConvertirCouleur(valeur, ConsoleColor.White);
                        break;

                    // Couleur de la bordure encadrant le terrain de jeu
                    case "COULEUR_BORD":
                        COULEUR_BORDURE = ConvertirCouleur(valeur, ConsoleColor.White);
                        break;

                    // Couleur du fond de la console
                    case "COULEUR_FOND":
                        COULEUR_FOND = ConvertirCouleur(valeur, ConsoleColor.White);
                        break;
                    // Clé inconnue -> on l'ignore si c'est "NOM", sinon on lance une exception
                    default:
                        if (cle != "NOM")
                            throw new Exception($"Clé inconnue : {cle}");
                        break;
                }
            }

            // Recalcule les paramètres dérivés suite au changement de configuration
            CalculerParametres();
        }
        catch (Exception erreur)
        {
            // En cas d'erreur de lecture, on récupère le message et on charge la configuration par défaut
            string message = erreur.Message;
            ChargerConfigurationParDefaut();
        }
    }
    //BONUS
    public static string CheminFichierSession(string nomFichier)
    {
        //trouver le chemin d'accès pour accéder à la base du projet
        string dossier = "../";
        //Si le nom de fichier ne se termine pas par ".txt", cela retourne null
        if (!nomFichier.EndsWith(".txt"))
        {
            return null;
        }
        //Sert à combiner le dossier et le nom du fichier. Cela donne un chemin d'accès
        return Path.Combine(dossier, nomFichier);
    }
    //Charge la session persistée depuis le fichier de session.
    //Si le pseudo enregistré est invalide, le fichier est supprimé
    public static bool ChargerSession(string fichier)
    {
        PSEUDO_CONNECTE = null;
        try
        {
            string chemin = CheminFichierSession(fichier);
            //Aucune session à charger si le fichier n'existe pas
            if (!File.Exists(chemin) || chemin == null)
            {
                return false;
            }
            string pseudo = File.ReadAllText(chemin).Trim();
            if (VerifierPseudo(pseudo))
            {
                //Pseudo valide : on restaure la session
                PSEUDO_CONNECTE = pseudo;
            }
            else
            {
                //Pseudo corrompu ou invalide : on nettoie le fichier
                File.Delete(chemin);
            }
            return true;
        }
        catch
        {
            //En cas d'erreur de lecture, on reste déconnecté
            PSEUDO_CONNECTE = null;
            return false;
        }
    }
    //Sauvegarde le pseudo dans le fichier de session
    public static bool SauverSession(string pseudo, out string messageDerreur, string fichier)
    {
        try
        {
            string chemin = CheminFichierSession(fichier);
            if (chemin == null)
            {
                messageDerreur = "le chemin est null";
                return false;
            }
            string? dossier = Path.GetDirectoryName(chemin);
            //crée le dossier de destination s'il n'existe pas encore
            if (!string.IsNullOrWhiteSpace(dossier))
            {
                Directory.CreateDirectory(dossier);
            }
            File.WriteAllText(chemin, pseudo);
            messageDerreur = string.Empty;
            return true;
        }
        catch (Exception erreur)
        {
            messageDerreur = erreur.Message;
            return false;
        }
    }
    //Déconnecte le joueur en mémoire et supprime le fichier de session
    public static void DeconnecterJoueur(string fichier)
    {
        //Déconnexion immédiate en mémoire
        PSEUDO_CONNECTE = null;
        try
        {
            string chemin = CheminFichierSession(fichier);
            if (chemin != null && File.Exists(chemin))
            {
                File.Delete(chemin);
            }
        }
        catch
        {
            //La déconnexion en mémoire suffit  
        }
    }

    //BONUS
    /// <summary>
    /// Construit le chemin absolu vers un fichier son du dossier Sons
    /// </summary>
    /// <param name="fichier">Nom du fichier WAV dans le dossier Sons</param>
    /// <returns>Le chemin absolu vers le fichier son demandé</returns>
    public static string TrouverSon(string fichier)
    {
        // Les fichiers sons sont dans le dossier "Sons/" à la racine du projet.
        // BaseDirectory pointe vers bin/Debug/netX.X/, donc on remonte 4 niveaux
        // pour revenir à la racine avant d'accéder au dossier Sons.
        return Path.GetFullPath(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "Sons", fichier)
        );
    }
}