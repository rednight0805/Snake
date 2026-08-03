using Jeu;
using MySqlConnector;

namespace TestJeu;

/// <summary>
/// Tests de la base de données
/// </summary>
[TestClass]
[DoNotParallelize]
public class TestDB
{
    static readonly string DBNAME_TEST = "DbTestLA249158"; // mettre son numéro d'étudiant

    [TestInitialize()]
    public void InitAllTest()
    {
        Snake.DBNAME = DBNAME_TEST;
    }

    /// <summary>
    /// Sert à remettre la DB de test à zéro avant la plupart des tests
    /// </summary>
    private static void InitTestDB()
    {
        bool resultat = Snake.EffacerDB(out string messageDerreur);
        Assert.IsTrue(resultat, "Effacer DB : " + messageDerreur);
        resultat = Snake.CreerDB(out messageDerreur);
        Assert.IsTrue(resultat, "Créer Db : ", messageDerreur);
    }

    /////////////////////////////
    //   Test VerifierPseudo   //
    /////////////////////////////

    [TestMethod]
    public void TestVerifierPseudoNull()
    {
        //Initialisation
        string pseudo = null;
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierPseudo(pseudo);
        //Assert
        Assert.IsFalse(resultat);
    }
    [TestMethod]
    public void TestVerifierPseudoVide()
    {
        //Initialisation
        string pseudo = "";
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierPseudo(pseudo);
        //Assert
        Assert.IsFalse(resultat);
    }
    [TestMethod]
    public void TestVerifierPseudoTropCourt()
    {
        //Initialisation
        string pseudo = "a";
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierPseudo(pseudo);
        //Assert
        Assert.IsFalse(resultat);
    }
    [TestMethod]
    public void TestVerifierPseudoTropLong()
    {
        //Initialisation
        string pseudo = new string('a', 23);
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierPseudo(pseudo);
        //Assert
        Assert.IsFalse(resultat);
    }
    [TestMethod]
    public void TestVerifierPseudoAvecTiretNormal()
    {
        //Initialisation
        string pseudo = "louise_";
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierPseudo(pseudo);
        //Assert
        Assert.IsFalse(resultat);
    }
    [TestMethod]
    public void TestVerifierPseudoAvecAutreQueLettre()
    {
        //Initialisation
        string pseudo = "louise12";
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierPseudo(pseudo);
        //Assert
        Assert.IsFalse(resultat);
    }
    [TestMethod]
    public void TestVerifierPseudoOK()
    {
        //Initialisation
        string pseudo = "loui-se";
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierPseudo(pseudo);
        //Assert
        Assert.IsTrue(resultat);
    }
    /////////////////////////////
    //   Test Effacer Db       //
    /////////////////////////////

    [TestMethod]
    public void TestEffacerDbOK()
    {
        //Initialisation
        string messageDerreur;
        //Appel de la fonction à tester
        bool resultat = Snake.EffacerDB(out messageDerreur);
        //Assert
        Assert.IsTrue(resultat);
    }
    [TestMethod]
    public void TestEffacerDbCatch()
    {

        // Initialisation : sauvegarde du nom de base actuel
        string dbCorrecte = Snake.DBNAME;
        Snake.DBNAME = DBNAME_TEST;
        //force l'échec
        Snake.DBNAME = "base`invalide"; // backtick casse la syntaxe SQL du nom de base

        // Appel de la fonction à tester
        bool resultat = Snake.EffacerDB(out string messageDerreur);

        // Assert
        Assert.IsFalse(resultat);
        Assert.IsFalse(string.IsNullOrWhiteSpace(messageDerreur));
        // Restaure le nom de base correct
        Snake.DBNAME = dbCorrecte;
    }
    /////////////////////////////
    //   Test Creer  Db        //
    /////////////////////////////
    [TestMethod]
    public void TestCreerDbOK()
    {
        //Initialisation
        string messageDerreur;
        //Appel de la fonction à tester
        bool resultat = Snake.CreerDB(out messageDerreur);
        //Assert
        Assert.IsTrue(resultat);
        Assert.AreEqual(string.Empty, messageDerreur);
    }
    [TestMethod]
    public void TestCreerDbCatch()
    {

        // Initialisation : sauvegarde du nom de base actuel
        string dbCorrecte = Snake.DBNAME;
        Snake.DBNAME = DBNAME_TEST;
        //force l'échec
        Snake.DBNAME = "base`invalide"; // backtick casse la syntaxe SQL du nom de base

        // Appel de la fonction à tester
        bool resultat = Snake.CreerDB(out string messageDerreur);

        // Assert
        Assert.IsFalse(resultat);
        Assert.IsFalse(string.IsNullOrWhiteSpace(messageDerreur));
        // Restaure le nom de base correct
        Snake.DBNAME = dbCorrecte;
    }
    /////////////////////////////
    //   Test AjouterJoueur    //
    /////////////////////////////
    [TestMethod]
    public void TestAjouterJoueurPseudoInvalide()
    {
        //Initialisation
        string pseudo = "aa";
        //Appel de la fonction à tester
        bool resultat = Snake.AjouterJoueur(pseudo, out string messageDerreur);
        //Assert
        Assert.IsFalse(resultat);
        Assert.AreEqual("Pseudo Invalide", messageDerreur);
    }
    [TestMethod]
    public void TestAjouterJoueurOK()
    {
        //Initialisation
        InitTestDB();
        string pseudo = "pierre";
        //Appel de la fonction à tester
        bool resultat = Snake.AjouterJoueur(pseudo, out string messageDerreur);
        //Assert
        Assert.IsTrue(resultat);
        Assert.AreEqual(string.Empty, messageDerreur);
    }
    [TestMethod]
    public void TestAjouterJoueurDejaExistant()
    {
        //Initialisation
        InitTestDB();
        string pseudo = "louise";
        //Appel de la fonction à tester
        Snake.AjouterJoueur(pseudo, out string messageDerreur);
        bool resultat = Snake.AjouterJoueur(pseudo, out string message);
        //Assert
        Assert.IsFalse(resultat);
        Assert.AreEqual("Ce pseudo existe déjà.", message);
    }
    [TestMethod]
    public void TestAjouterJoueurCatch()
    {
        // Initialisation : sauvegarde du nom de base actuel
        string dbCorrecte = Snake.DBNAME;
        Snake.DBNAME = DBNAME_TEST;
        //force l'échec
        Snake.DBNAME = "base`invalide"; // backtick casse la syntaxe SQL du nom de base

        // Appel de la fonction à tester
        bool resultat = Snake.AjouterJoueur("llll", out string messageDerreur);

        // Assert
        Assert.IsFalse(resultat);
        Assert.IsFalse(string.IsNullOrWhiteSpace(messageDerreur));
        // Restaure le nom de base correct
        Snake.DBNAME = dbCorrecte;
    }
    /////////////////////////////
    //   Test AjouterScore    //
    /////////////////////////////
    [TestMethod]
    public void TestAjouterScorePseudoInvalide()
    {
        //Initialisation
        string pseudo = "aa";
        //Appel de la fonction à tester
        bool resultat = Snake.AjouterScore(pseudo, 5, 5, out string messageDerreur);
        //Assert
        Assert.IsFalse(resultat);
        Assert.AreEqual("Pseudo invalide.", messageDerreur);
    }
    [TestMethod]
    public void TestAjouterScorePointInvalide()
    {
        //Initialisation
        int point = -1;
        //Appel de la fonction à tester
        bool resultat = Snake.AjouterScore("pierre", point, 5, out string messageDerreur);
        //Assert
        Assert.IsFalse(resultat);
        Assert.AreEqual("Le score ne peut pas être négatif.", messageDerreur);
    }
    [TestMethod]
    public void TestAjouterScoreDureeInvalide()
    {
        //Initialisation
        int duree = -1;
        //Appel de la fonction à tester
        bool resultat = Snake.AjouterScore("pierre", 5, duree, out string messageDerreur);
        //Assert
        Assert.IsFalse(resultat);
        Assert.AreEqual("La durée ne peut pas être autorisée.", messageDerreur);
    }
    [TestMethod]
    public void TestAjouterScoreOk()
    {
        //Initialisation
        InitTestDB();
        //Appel de la fonction à tester
        bool resultat = Snake.AjouterScore("pierre", 5, 5, out string messageDerreur);
        //Assert
        Assert.IsTrue(resultat);
        Assert.AreEqual(string.Empty, messageDerreur);
    }
    [TestMethod]
    public void TestAjouterScoreDejaExistant()
    {
        //Initialisation
        string pseudo = "louise";
        //Appel de la fonction à tester
        Snake.AjouterScore(pseudo, 5, 4, out string messageDerreur);
        bool resultat = Snake.AjouterScore(pseudo, 6, 5, out string message);
        //Assert
        Assert.IsTrue(resultat);
        Assert.AreEqual(string.Empty, messageDerreur);
    }
    [TestMethod]
    public void TestAjouterScoreCatch()
    {
        // Initialisation : sauvegarde du nom de base actuel
        string dbCorrecte = Snake.DBNAME;
        Snake.DBNAME = DBNAME_TEST;
        //force l'échec
        Snake.DBNAME = "base`invalide"; // backtick casse la syntaxe SQL du nom de base

        // Appel de la fonction à tester
        bool resultat = Snake.AjouterScore("llll", 5, 5, out string messageDerreur);

        // Assert
        Assert.IsFalse(resultat);
        Assert.IsFalse(string.IsNullOrWhiteSpace(messageDerreur));
        // Restaure le nom de base correct
        Snake.DBNAME = dbCorrecte;
    }
    ////////////////////////
    //   Test Lire Score //
    ///////////////////////
    [TestMethod]
    public void TestLireScoreScoreInferieurA0()
    {
        //Initialisation
        InitTestDB();
        //Appel de la fonction à tester
        List<Snake.ScorePartie> scores = Snake.LireScores(-1, out string messageDerreur);
        //Assert
        Assert.AreEqual(0, scores.Count);
        Assert.IsTrue(string.IsNullOrWhiteSpace(messageDerreur));
    }
    [TestMethod]
    public void TestLireScoreScoreEgaleA0()
    {
        //Appel de la fonction à tester
        List<Snake.ScorePartie> scores = Snake.LireScores(0, out string messageDerreur);
        //Assert
        Assert.AreEqual(0, scores.Count);
        Assert.IsTrue(string.IsNullOrWhiteSpace(messageDerreur));
    }
    [TestMethod]
    public void TestLireScoreOK()
    {
        //Initialisation
        InitTestDB();
        string messageDerreur;
        Snake.AjouterScore("pierre", 4, 126, out messageDerreur);
        Snake.AjouterScore("louise", 5, 126, out messageDerreur);
        Snake.AjouterScore("ella", 3, 126, out messageDerreur);
        //Appel de la fonction à tester
        List<Snake.ScorePartie> scores = Snake.LireScores(3, out messageDerreur);
        //Assert pour les pseudo
        Assert.AreEqual("louise", scores[0].pseudo);
        Assert.AreEqual("pierre", scores[1].pseudo);
        Assert.AreEqual("ella", scores[2].pseudo);
        //Assert pour les score
        Assert.AreEqual(5, scores[0].point);
        Assert.AreEqual(4, scores[1].point);
        Assert.AreEqual(3, scores[2].point);
        //Assert pour la durée
        Assert.AreEqual(126, scores[0].duree);
        Assert.AreEqual(126, scores[1].duree);
        Assert.AreEqual(126, scores[2].duree);
    }
    [TestMethod]
    public void TestLireScoreEgaliteDePoint()
    {
        //Initialisation
        InitTestDB();
        string messageDerreur;
        Snake.AjouterScore("louis", 5, 126, out messageDerreur);
        Snake.AjouterScore("louise", 5, 126, out messageDerreur);
        Snake.AjouterScore("ella", 3, 126, out messageDerreur);
        //Appel de la fonction à tester
        List<Snake.ScorePartie> scores = Snake.LireScores(2, out messageDerreur);
        //Assert pour les pseudo
        Assert.AreEqual("louis", scores[0].pseudo);
        Assert.AreEqual("louise", scores[1].pseudo);
        //Assert pour les score
        Assert.AreEqual(5, scores[0].point);
        Assert.AreEqual(5, scores[1].point);
        //Assert pour la durée
        Assert.AreEqual(126, scores[0].duree);
        Assert.AreEqual(126, scores[1].duree);
    }
    [TestMethod]
    public void TestLireScoreCatch()
    {
        // Initialisation : sauvegarde du nom de base actuel
        string dbCorrecte = Snake.DBNAME;
        Snake.DBNAME = DBNAME_TEST;
        //force l'échec
        Snake.DBNAME = "base invalide";

        // Appel de la fonction à tester
        List<Snake.ScorePartie> scores = Snake.LireScores(5, out string messageDerreur);
        //Assert
        Assert.IsNull(scores);
        Assert.IsFalse(string.IsNullOrWhiteSpace(messageDerreur));
        // Restaure le nom de base correct
        Snake.DBNAME = dbCorrecte;
    }
    ////////////////////////
    //  Test EstConnecte //
    ///////////////////////
    [TestMethod]
    public void TestEstConnectePseudoNull()
    {
        //Initialisation
        Snake.PSEUDO_CONNECTE = null;
        //Appel de la fonction à tester
        bool resultat = Snake.EstConnecte();
        //Assert
        Assert.IsFalse(resultat);
    }
    [TestMethod]
    public void TestEstConnectePseudoVide()
    {
        //Initialisation
        Snake.PSEUDO_CONNECTE = "";
        //Appel de la fonction à tester
        bool resultat = Snake.EstConnecte();
        //Assert
        Assert.IsFalse(resultat);
    }
    [TestMethod]
    public void TestEstConnectePseudoAvecEspace()
    {
        //Initialisation
        Snake.PSEUDO_CONNECTE = "    ";
        //Appel de la fonction à tester
        bool resultat = Snake.EstConnecte();
        //Assert
        Assert.IsFalse(resultat);
    }
    [TestMethod]
    public void TestEstConnectePseudoValide()
    {
        //Initialisation
        Snake.PSEUDO_CONNECTE = "toto";
        //Appel de la fonction à tester
        bool resultat = Snake.EstConnecte();
        //Assert
        Assert.IsTrue(resultat);
        Snake.DeconnecterJoueur(Snake.NOM_FICHIER_SESSION);
    }
    //////////////////////////
    //  Test ConnecteJoueur //
    //////////////////////////
    [TestMethod]
    public void TestConnecteJoueurPseudoNull()
    {
        //Initialisation
        InitTestDB();
        //Appel de la fonction à tester
        bool resultat = Snake.ConnecterJoueur(null, out string erreur);
        //Assert
        Assert.IsFalse(resultat);
        Assert.AreEqual("Pseudo invalide.", erreur);
    }
    [TestMethod]
    public void TestConnecteJoueurPseudoVide()
    {
        //Appel de la fonction à tester
        bool resultat = Snake.ConnecterJoueur("", out string erreur);
        //Assert
        Assert.IsFalse(resultat);
        Assert.AreEqual("Pseudo invalide.", erreur);
    }
    [TestMethod]
    public void TestConnecteJoueurPseudoInvalide()
    {
        //Appel de la fonction à tester
        bool resultat = Snake.ConnecterJoueur("toto123", out string erreur);
        //Assert
        Assert.IsFalse(resultat);
        Assert.AreEqual("Pseudo invalide.", erreur);
        Snake.DeconnecterJoueur(Snake.NOM_FICHIER_SESSION);
    }
    [TestMethod]
    public void TestConnecteJoueurPseudoValide()
    {
        //Appel de la fonction à tester
        bool resultat = Snake.ConnecterJoueur("toto", out string erreur);
        //Assert
        Assert.IsTrue(resultat);
        Assert.AreEqual("toto", Snake.PSEUDO_CONNECTE);
        Snake.DeconnecterJoueur(Snake.NOM_FICHIER_SESSION);
    }
    [TestMethod]
    public void TestConnecteJoueurCreerDbEchoue()
    {
        //Initialisation
        string dbCorrecte = Snake.DBNAME;
        Snake.DBNAME = DBNAME_TEST;
        //force l'échec
        Snake.DBNAME = "base`invalide";

        // Appel de la fonction à tester
        bool resultat = Snake.ConnecterJoueur("Toto", out string erreur);
        //Assert
        Assert.IsFalse(resultat);
        Assert.IsFalse(string.IsNullOrWhiteSpace(erreur));
        // Restaure le nom de base correct
        Snake.DBNAME = dbCorrecte;
        Snake.DeconnecterJoueur(Snake.NOM_FICHIER_SESSION);
    }
    [TestMethod]
    public void TestConnecterJoueurSauverSessionEchoue()
    {
        // Initialisation : récupère le chemin où le fichier de session devrait être créé
        string? chemin = Snake.CheminFichierSession(Snake.NOM_FICHIER_SESSION);
        // Nettoyage préalable : supprime fichier OU dossier existant à cet emplacement
        if (File.Exists(chemin))
        {
            File.Delete(chemin);
        }
        if (Directory.Exists(chemin))
        {
            Directory.Delete(chemin, true);
        }
        // Crée un DOSSIER à la place du fichier attendu
        Directory.CreateDirectory(chemin!);
        // Appel de la fonction à tester
        bool resultat = Snake.ConnecterJoueur("Toto", out string erreur);
        // Assert
        Assert.IsFalse(resultat);
        Assert.IsFalse(string.IsNullOrWhiteSpace(erreur));
        // Nettoyage : supprime le dossier créé pour le test
        if (Directory.Exists(chemin))
        {
            Directory.Delete(chemin);
        }
        Snake.DeconnecterJoueur(Snake.NOM_FICHIER_SESSION);
    }
    ////////////////////////////
    //   Test LireScoreJoueur //
    ////////////////////////////
    [TestMethod]
    public void TestLireScoreScoreJoueurInferieurA0()
    {
        //Initialisation
        InitTestDB();
        //Appel de la fonction à tester
        List<Snake.ScorePartie> scores = Snake.LireScoresJoueur("pierre", -1, out string messageDerreur);
        //Assert
        Assert.AreEqual(0, scores.Count);
        Assert.IsTrue(string.IsNullOrWhiteSpace(messageDerreur));
    }
    [TestMethod]
    public void TestLireScoreScoreJoueurEgaleA0()
    {
        //Appel de la fonction à tester
        List<Snake.ScorePartie> scores = Snake.LireScoresJoueur("pierre", 0, out string messageDerreur);
        //Assert
        Assert.AreEqual(0, scores.Count);
        Assert.IsTrue(string.IsNullOrWhiteSpace(messageDerreur));
    }
    [TestMethod]
    public void TestLireScoreJoueurOK()
    {
        //Initialisation
        InitTestDB();
        string messageDerreur;
        Snake.AjouterScore("pierre", 4, 126, out messageDerreur);
        Snake.AjouterScore("louise", 5, 126, out messageDerreur);
        Snake.AjouterScore("pierre", 3, 126, out messageDerreur);
        //Appel de la fonction à tester
        List<Snake.ScorePartie> scores = Snake.LireScoresJoueur("pierre", 2, out messageDerreur);
        //Assert pour les pseudo
        Assert.AreEqual("pierre", scores[0].pseudo);
        Assert.AreEqual("pierre", scores[1].pseudo);
        //Assert pour les score
        Assert.AreEqual(4, scores[0].point);
        Assert.AreEqual(3, scores[1].point);
        //Assert pour la durée
        Assert.AreEqual(126, scores[0].duree);
        Assert.AreEqual(126, scores[1].duree);
    }
    [TestMethod]
    public void TestLireScoreJoueurEgaliteDePoint()
    {
        //Initialisation
        InitTestDB();
        string messageDerreur;
        Snake.AjouterScore("louise", 5, 126, out messageDerreur);
        Snake.AjouterScore("louise", 5, 120, out messageDerreur);
        Snake.AjouterScore("ella", 3, 126, out messageDerreur);
        //Appel de la fonction à tester
        List<Snake.ScorePartie> scores = Snake.LireScoresJoueur("louise", 2, out messageDerreur);
        //Assert pour les pseudo
        Assert.AreEqual("louise", scores[0].pseudo);
        Assert.AreEqual("louise", scores[1].pseudo);
        // Assert pour les points
        Assert.AreEqual(5, scores[0].point);
        Assert.AreEqual(5, scores[1].point);
        // Assert pour la durée
        Assert.AreEqual(126, scores[0].duree);
        Assert.AreEqual(120, scores[1].duree);
    }
    [TestMethod]
    public void TestLireScoreJoueurCatch()
    {
        // Initialisation : sauvegarde du nom de base actuel
        string dbCorrecte = Snake.DBNAME;
        Snake.DBNAME = DBNAME_TEST;
        //force l'échec
        Snake.DBNAME = "base invalide";

        // Appel de la fonction à tester
        List<Snake.ScorePartie> scores = Snake.LireScoresJoueur("pierre", 5, out string messageDerreur);
        //Assert
        Assert.IsNull(scores);
        Assert.IsFalse(string.IsNullOrWhiteSpace(messageDerreur));
        // Restaure le nom de base correct
        Snake.DBNAME = dbCorrecte;
    }
}