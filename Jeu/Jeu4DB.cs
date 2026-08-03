using System.Collections.Generic;
using MySqlConnector;

namespace Jeu;

public partial class Snake
{
    // Noms de base de données pour 
    // - la valeur par défaut est pour la production
    // - la valeur pour les tests doit être changée par les tests
    // Rappel: le nom DOIT comporter le numéro d'étudiant LAxxxxxx dans les deux cas !
    public static string DBNAME = "DbLA249158"; // Mettre son numéro d'étudiant

    /// <summary>
    /// Vérification d'un pseudo
    /// - Il ne peut être null
    /// - sa longueur est entre LONGUEUR_MIN_PSEUDO et LONGUEUR_MAX_PSEUDO
    /// - Il contient uniquement des lettres ou un trait d'union
    /// </summary>
    /// <param name="pseudoAVerifier">Pseudo à vérifier</param>
    /// <returns>true si le pseudo est correct, false sinon</returns>
    public static bool VerifierPseudo(string? pseudoAVerifier)
    {
        // MATIERE A UTILISER
        // - parcours des chaînes de caractères

        //si le pseudo est null ou est vide, cela retourne false
        if (string.IsNullOrEmpty(pseudoAVerifier))
        {
            return false;
        }
        //Si le pseudo est plus petit que la longueur minimum (3) ou plus grand que la longueur max (20), on retourne false
        if (pseudoAVerifier.Length < LONGUEUR_PSEUDO_MIN || pseudoAVerifier.Length > LONGUEUR_PSEUDO_MAX)
        {
            return false;
        }
        //Parcourt chaque caractère du pseudo qu'on doit vérifier
        foreach (char c in pseudoAVerifier)
        {
            if (!char.IsLetter(c) && c != '-')
            {
                return false;
            }
        }
        //retourne true
        return true;
    }

    /// <summary>
    /// Efface la base de données. C'est principalement utilisé pour les tests unitaires, 
    /// afin de démarrer les tests avec une base de données sans contenu. 
    /// En production (vrai jeu), cela ne se fait qu'occasionnellement, 
    /// car on veut conserver les scores et les joueurs d'une manière permanente.
    /// </summary>
    /// <param name="messageDerreur">Pour renvoyer un texte explicatif s'il y a une erreur</param>
    /// <returns>Renvoie true si OK, false s'il y a une erreur</returns>
    public static bool EffacerDB(out string messageDerreur)
    {
        // MATIERE A UTILISER
        // - utilisation de base de données
        // - gestion d'erreur
        // - out

        try
        {
            MySqlConnectionStringBuilder builder = new()
            {
                Server = "127.0.0.1", // Adresse du serveur MySQL
                UserID = "root"        // Identifiant de connexion
            };
            // Création et ouverture de la connexion à MySQL
            MySqlConnection connection = new(builder.ConnectionString);
            connection.Open();

            // Création d'une commande MySQL liée à la connexion
            MySqlCommand command = connection.CreateCommand();

            // Supprimer la base de données si elle existe
            command.CommandText = $"DROP DATABASE IF EXISTS {DBNAME}";
            command.ExecuteNonQuery();
            connection.Close();
            messageDerreur = string.Empty;
            return true;
        }
        catch (Exception erreur)
        {
            // En cas d'erreur, affichage du message d'erreur
            messageDerreur = erreur.Message;
            return false;
        }
    }

    /// <summary>
    /// Crée la base de données si elle n'existe pas
    /// C'est appelé au début de l'application et avant chaque test sur les bases de données
    /// </summary>
    /// <param name="messageDerreur">Pour renvoyer un texte explicatif s'il y a une erreur</param>
    /// <returns>Renvoie true si OK, false s'il y a une erreur</returns>
    public static bool CreerDB(out string messageDerreur)
    {
        // MATIERE A UTILISER
        // - utilisation de base de données
        // - gestion d'erreur
        // - out

        //Création de la db et des tables
        try
        {
            MySqlConnectionStringBuilder builder = new()
            {
                Server = "127.0.0.1",
                UserID = "root"
            };
            MySqlConnection connection = new(builder.ConnectionString);
            connection.Open();
            //Création d'une commande à partir de la connexion
            MySqlCommand command = connection.CreateCommand();
            //Première commande SQL: créer la base de données si elle n'existe pas
            command.CommandText = $"CREATE DATABASE IF NOT EXISTS {DBNAME}";
            command.ExecuteNonQuery();
            //Deuxième commande SQL: utiliser la base de données
            command.CommandText = $"USE {DBNAME}";
            command.ExecuteNonQuery();
            //Troisième commande SQL: créer la table joueur et score si elles n'existent pas
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS joueur (
                    Id_joueur INT          NOT NULL AUTO_INCREMENT,
                    pseudo    VARCHAR(20)  NOT NULL,
                    PRIMARY KEY (Id_joueur)
                )";
            command.ExecuteNonQuery();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS score (
                    Id_score  INT NOT NULL AUTO_INCREMENT,
                    point     INT NOT NULL,
                    duree INT NOT NULL,
                    Id_joueur INT NOT NULL,
                    PRIMARY KEY (Id_score),
                    FOREIGN KEY (Id_joueur) REFERENCES joueur (Id_joueur)
                )";
            command.ExecuteNonQuery();
            connection.Close();
            messageDerreur = string.Empty;
            return true;
        }
        catch (Exception erreur)
        {
            messageDerreur = erreur.Message;
            return false;
        }
    }

    /// <summary>
    /// Renvoie l'identifiant d'un joueur s'il existe dans la DB ou -1 s'il n'existe pas
    /// C'est une sous-fonction, et en cas d'exception, c'est l'appelant qui la gèrera
    /// </summary>
    /// <param name="connexion">Connexion à la DB (provient de la fonction appelante)</param>
    /// <param name="pseudo">Pseudo du joueur</param>
    /// <returns>Renvoie l'ID du joueur (clé primaire) ou -1 s'il n'existe pas</returns>
    private static int LireIDJoueur(MySqlConnection connexion, string pseudo)
    {
        // MATIERE A UTILISER
        // - utilisation de base de données
        // - out

        // Créer la commande SQL pour rechercher l'ID du joueur via son pseudo
        MySqlCommand command = connexion.CreateCommand();
        command.CommandText = $"SELECT Id_joueur FROM joueur WHERE pseudo = '{pseudo}' LIMIT 1";

        MySqlDataReader reader = command.ExecuteReader();
        int idJoueur;
        //Si une ligne est trouvée, on récupère l'ID, sinon on renvoie -1
        if (reader.Read())
        {
            idJoueur = reader.GetInt32("Id_joueur");
        }
        else
        {
            idJoueur = -1;
        }
        reader.Close();
        return idJoueur;
    }

    /// <summary>
    /// Ajoute un nouveau joueur dans la base de données, si les paramètres sont valides
    /// et si le pseudo n'existe pas déjà
    /// 
    /// Utilise les fonctions suivantes :
    /// - VerifierPseudo
    /// - LireIDJoueur pour s'assurer qu'il n'existe pas déjà
    /// </summary>
    /// <param name="pseudo">Le pseudo du joueur à ajouter</param>
    /// <param name="messageDerreur">Pour renvoyer un texte explicatif s'il y a une erreur</param>
    /// <returns>Renvoie true si le joueur est ajouté ou false et un message d'erreur s'il existait déjà</returns>
    public static bool AjouterJoueur(string? pseudo, out string messageDerreur)
    {
        // FONCTION(S) A UTILISER: 
        // - VerifierPseudo()
        // - LireIDJoueur()

        // MATIERE A UTILISER
        // - utilisation de base de données
        // - gestion d'erreur
        // - out

        // Vérifie que le pseudo respecte les règles de validation (longueur, caractères autorisés)
        if (!VerifierPseudo(pseudo))
        {
            messageDerreur = "Pseudo Invalide";
            return false;
        }

        try
        {
            // Configure la connexion à la base de données locale
            MySqlConnectionStringBuilder builder = new()
            {
                Server = "127.0.0.1",
                UserID = "root",
                Database = DBNAME
            };

            // Ouvre la connexion
            MySqlConnection connexion = new(builder.ConnectionString);
            connexion.Open();

            // Vérifie que le pseudo n'est pas déjà utilisé
            if (LireIDJoueur(connexion, pseudo!) != -1)
            {
                messageDerreur = "Ce pseudo existe déjà.";
                return false;
            }

            // Insère le nouveau joueur dans la table
            MySqlCommand commande = connexion.CreateCommand();
            commande.CommandText = "INSERT INTO joueur (pseudo) VALUES ('" + pseudo + "')";
            commande.ExecuteNonQuery();
            connexion.Close();
            messageDerreur = string.Empty;
            return true;
        }
        catch (Exception erreur)
        {
            // Retourne le message d'erreur MySQL en cas d'échec
            messageDerreur = erreur.Message;
            return false;
        }
    }

    /// <summary>
    /// Ajoute un score à la base de données
    /// 
    /// Utilise:
    /// - LireIDJoueur pour vérifier que le joueur existe et obtenir son ID
    /// </summary>
    /// <param name="pseudo">Pseudos du joueur</param>
    /// <param name="points">Points obtenus</param>
    /// <param name="messageDerreur">Pour renvoyer un texte explicatif s'il y a une erreur</param>
    /// <returns>Renvoie true si OK, false s'il y a une erreur</returns>
    public static bool AjouterScore(string pseudo, int points, int duree, out string messageDerreur)
    {
        // FONCTION(S) A UTILISER: 
        // - VerifierPseudo()
        // - LireIDJoueur()
        // - AjouterJoueur()

        // MATIERE A UTILISER
        // - utilisation de base de données
        // - gestion d'erreur
        // - out

        // Vérifie que le pseudo respecte les règles de validation (longueur, caractères autorisés)
        if (!VerifierPseudo(pseudo))
        {
            messageDerreur = "Pseudo invalide.";
            return false;
        }

        // Un score négatif n'est pas autorisé
        if (points < 0)
        {
            messageDerreur = "Le score ne peut pas être négatif.";
            return false;
        }

        //Une durée négative n'est pas autorisée
        if (duree < 0)
        {
            messageDerreur = "La durée ne peut pas être autorisée.";
            return false;
        }

        try
        {

            // Configure la connexion à la base de données locale
            MySqlConnectionStringBuilder builder = new()
            {
                Server = "127.0.0.1",
                UserID = "root",
                Database = DBNAME
            };

            MySqlConnection connexion = new(builder.ConnectionString);
            connexion.Open();

            // Recherche l'ID du joueur correspondant au pseudo
            int idJoueur = LireIDJoueur(connexion, pseudo);

            if (idJoueur == -1)
            {
                // Le joueur n'existe pas encore : on le crée via une nouvelle connexion
                AjouterJoueur(pseudo, out messageDerreur);
                idJoueur = LireIDJoueur(connexion, pseudo);
            }

            // Insère le score associé au joueur dans la table score
            MySqlCommand commande = connexion.CreateCommand();
            commande.CommandText = "INSERT INTO score (point, duree, Id_joueur) VALUES (" + points + "," + duree + "," + idJoueur + ")";
            commande.ExecuteNonQuery();
            connexion.Close();
            messageDerreur = string.Empty;
            return true;
        }
        catch (MySqlException erreur) // plus précis qu'Exception générique
        {
            // Retourne le message d'erreur MySQL en cas d'échec
            messageDerreur = erreur.Message;
            return false;
        }
    }

    /// <summary>
    /// Renvoie une liste des meilleurs scores
    /// </summary>
    /// <param name="nombreDeScores">Nombre maximum de scores à renvoyer</param>
    /// <param name="messageDerreur">Pour renvoyer un texte explicatif s'il y a une erreur</param>
    /// <returns>Une Liste typée de structures ScorePartie</returns>
    public static List<ScorePartie>? LireScores(int nombreDeScores, out string messageDerreur)
    {
        // MATIERE A UTILISER
        // - utilisation de base de données
        // - gestion d'erreur
        // - out
        // - création et remplissage d'une liste de structures ScorePartie

        try
        {
            // Initialise la liste qui contiendra les scores
            List<ScorePartie> scores = new();

            // Si le nombre de scores est 0, on retourne une liste vide sans interroger la base
            if (nombreDeScores <= 0)
            {
                messageDerreur = string.Empty;
                return scores;
            }

            // Configure la connexion à la base de données locale
            MySqlConnectionStringBuilder builder = new()
            {
                Server = "127.0.0.1",
                UserID = "root",
                Database = DBNAME
            };

            MySqlConnection connexion = new(builder.ConnectionString);
            connexion.Open();

            // Prépare la requête SQL : récupère les scores triés du plus grand au plus petit
            // En cas d'égalité de points, le score enregistré en premier apparaît avant
            MySqlCommand commande = connexion.CreateCommand();
            commande.CommandText = @"
                SELECT joueur.pseudo, score.point, score.duree
                FROM score
                INNER JOIN joueur ON joueur.Id_joueur = score.Id_joueur
                ORDER BY score.point DESC, score.Id_score ASC
                LIMIT " + nombreDeScores;


            // Lit les résultats ligne par ligne et les ajoute à la liste
            MySqlDataReader reader = commande.ExecuteReader();
            while (reader.Read())
            {
                ScorePartie score = new()
                {
                    pseudo = reader.GetString(0),
                    point = reader.GetInt32(1),
                    duree = reader.GetInt32(2)
                };
                scores.Add(score);
            }
            reader.Close();
            connexion.Close();
            messageDerreur = string.Empty;
            return scores;
        }
        catch (MySqlException erreur) // Plus précis qu'Exception générique
        {
            // Retourne le message d'erreur MySQL en cas d'échec
            messageDerreur = erreur.Message;
            return null;
        }
    }
    //BONUS
    //Indique si un joueur est actuellement connecté
    public static bool EstConnecte()
    {
        return !string.IsNullOrWhiteSpace(PSEUDO_CONNECTE);
    }
    public static bool ConnecterJoueur(string? pseudo, out string erreur)
    {
        // Nettoyage du pseudo (trim + gestion du null)
        string pseudoNettoye = pseudo?.Trim() ?? string.Empty;

        if (!VerifierPseudo(pseudoNettoye))
        {
            erreur = "Pseudo invalide.";
            return false;
        }

        // S'assure que la base de données existe avant les opérations
        if (!CreerDB(out string messageDerreur))
        {
            erreur = messageDerreur;
            return false;
        }

        try
        {
            MySqlConnectionStringBuilder builder = new()
            {
                Server = "127.0.0.1",
                UserID = "root",
                Database = DBNAME
            };

            MySqlConnection connexion = new(builder.ConnectionString);
            connexion.Open();

            // Crée le joueur en base uniquement s'il n'existe pas encore
            if (LireIDJoueur(connexion, pseudoNettoye) == -1)
            {
                MySqlCommand commande = connexion.CreateCommand();
                commande.CommandText = "INSERT INTO joueur (pseudo) VALUES (@pseudo)";
                commande.Parameters.AddWithValue("@pseudo", pseudoNettoye);
                commande.ExecuteNonQuery();
            }

            // Persiste la session sur disque
            if (!SauverSession(pseudoNettoye, out messageDerreur, NOM_FICHIER_SESSION))
            {
                erreur = messageDerreur;
                return false;
            }

            // Connexion validée : mise à jour de l'état en mémoire
            PSEUDO_CONNECTE = pseudoNettoye;
            erreur = string.Empty;
            return true;
        }
        catch (Exception e)
        {
            erreur = e.Message;
            return false;
        }
    }
    // Lit et retourne les scores d'un joueur spécifique depuis la base de données
    public static List<ScorePartie>? LireScoresJoueur(string pseudo, int nombreDeScores, out string messageDerreur)
    {
        try
        {
            // Initialise la liste qui contiendra les scores
            List<ScorePartie> scores = new();

            // Si le nombre de scores est 0, on retourne une liste vide sans interroger la base
            if (nombreDeScores <= 0)
            {
                messageDerreur = string.Empty;
                return scores;
            }

            // Configure la connexion à la base de données locale
            MySqlConnectionStringBuilder builder = new()
            {
                Server = "127.0.0.1",
                UserID = "root",
                Database = DBNAME
            };


            MySqlConnection connexion = new(builder.ConnectionString);
            connexion.Open();

            // Prépare la requête SQL : récupère les scores du joueur triés du plus grand au plus petit
            // En cas d'égalité de points, le score enregistré en premier apparaît avant
            MySqlCommand commande = connexion.CreateCommand();
            commande.CommandText = @"
            SELECT joueur.pseudo, score.point,score.duree
            FROM score
            INNER JOIN joueur ON joueur.Id_joueur = score.Id_joueur
            WHERE joueur.pseudo = '" + pseudo + @"' ORDER BY score.point DESC, score.Id_score ASC
            LIMIT " + nombreDeScores;


            // Lit les résultats ligne par ligne et les ajoute à la liste
            MySqlDataReader reader = commande.ExecuteReader();
            while (reader.Read())
            {
                ScorePartie score = new()
                {
                    pseudo = reader.GetString(0),
                    point = reader.GetInt32(1),
                    duree = reader.GetInt32(2)
                };
                scores.Add(score);
            }
            reader.Close();
            connexion.Close();
            messageDerreur = string.Empty;
            return scores;
        }
        catch (MySqlException erreur) // Plus précis qu'Exception générique
        {
            // Retourne le message d'erreur MySQL en cas d'échec
            messageDerreur = erreur.Message;
            return null;
        }
    }
}