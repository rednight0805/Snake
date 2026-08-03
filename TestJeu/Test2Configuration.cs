using Jeu;

namespace TestJeu;

/// <summary>
/// Tests de lecture de la configuration
/// </summary>
[TestClass]
[DoNotParallelize]
public class TestConfiguration
{
    //////////////////////////
    //Test Convertir couleur//
    //////////////////////////
    [TestMethod]
    public void TestConvertirCouleurNull()
    {
        //Initialisation
        string chaine = null;
        //Appel de la fonction à tester
        ConsoleColor color = Snake.ConvertirCouleur(chaine, ConsoleColor.White);
        //Assert
        Assert.AreEqual(ConsoleColor.White, color);
    }
    [TestMethod]
    public void TestConvertirCouleurVide()
    {
        //Initialisation
        string chaine = string.Empty;
        //Appel de la fonction à tester
        ConsoleColor color = Snake.ConvertirCouleur(chaine, ConsoleColor.White);
        //Assert
        Assert.AreEqual(ConsoleColor.White, color);
    }
    [TestMethod]
    public void TestConvertirCouleurInvalide()
    {
        //Initialisation
        string chaine = "paul";
        //Appel de la fonction à tester
        ConsoleColor color = Snake.ConvertirCouleur(chaine, ConsoleColor.White);
        //Assert
        Assert.AreEqual(ConsoleColor.White, color);
    }
    [TestMethod]
    public void TestConvertirCouleurOk()
    {
        //Initialisation
        string chaine = "Black";
        //Appel de la fonction à tester
        ConsoleColor color = Snake.ConvertirCouleur(chaine, ConsoleColor.White);
        //Assert
        Assert.AreEqual(ConsoleColor.Black, color);
    }
    //////////////////////////////////////
    //Test ChargerConfigurationParDefaut//
    //////////////////////////////////////
    [TestMethod]
    public void TestChargerConfigurationParDefaut()
    {
        //Initialisation : on change des valeurs pour voir si elles sont remises
        Snake.LARGEUR_JEU = 100;
        Snake.HAUTEUR_JEU = 50;
        Snake.COULEUR_SERPENT = ConsoleColor.Red;
        //Appel de la fonction à tester
        Snake.ChargerConfigurationParDefaut();
        //Assert
        Assert.AreEqual(30, Snake.LARGEUR_JEU);
        Assert.AreEqual(20, Snake.HAUTEUR_JEU);
        Assert.AreEqual("⬤", Snake.DESSIN_GATEAU_ACTUEL);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_SERPENT);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_TETE_SERPENT);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_GATEAU);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_TITRE);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_BORDURE);
        Assert.AreEqual(ConsoleColor.Black, Snake.COULEUR_FOND);
    }
    ///////////////////////////
    //Test LireConfiguration //
    ///////////////////////////
    [TestMethod]
    public void TestLireConfigurationOK()
    {
        //Initialisation
        string fichier = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "..", "..", "..",
            "Config", "configurationOK.config");
        //Appel de la fonction à tester
        Snake.LireConfiguration(fichier);
        //Assert
        Assert.AreEqual(29, Snake.LARGEUR_JEU);
        Assert.AreEqual(19, Snake.HAUTEUR_JEU);
        Assert.AreEqual("✪◉◆◈☢⚙✭", Snake.DESSIN_GATEAU_ACTUEL);
        Assert.AreEqual(ConsoleColor.DarkRed, Snake.COULEUR_SERPENT);
        Assert.AreEqual(ConsoleColor.Yellow, Snake.COULEUR_TETE_SERPENT);
        Assert.AreEqual(ConsoleColor.Green, Snake.COULEUR_GATEAU);
        Assert.AreEqual(ConsoleColor.Blue, Snake.COULEUR_TITRE);
        Assert.AreEqual(ConsoleColor.Blue, Snake.COULEUR_BORDURE);
        Assert.AreEqual(ConsoleColor.Black, Snake.COULEUR_FOND);
    }
    [TestMethod]
    public void TestLireConfigurationErreurCle()
    {
        //Initialisation
        string fichier = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "..", "..", "..",
            "Config", "configurationErreursCles.config");
        //Appel de la fonction à tester
        Snake.LireConfiguration(fichier);
        //Assert
        Assert.AreEqual(30, Snake.LARGEUR_JEU);
        Assert.AreEqual(20, Snake.HAUTEUR_JEU);
        Assert.AreEqual("⬤", Snake.DESSIN_GATEAU_ACTUEL);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_SERPENT);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_TETE_SERPENT);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_GATEAU);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_TITRE);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_BORDURE);
        Assert.AreEqual(ConsoleColor.Black, Snake.COULEUR_FOND);
    }
    [TestMethod]
    public void TestLireConfigurationErreurValeur()
    {
        //Initialisation
        string fichier = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "..", "..", "..",
            "Config", "configurationErreursValeurs.config");
        //Appel de la fonction à tester
        Snake.LireConfiguration(fichier);
        //Assert
        Assert.AreEqual(30, Snake.LARGEUR_JEU);
        Assert.AreEqual(20, Snake.HAUTEUR_JEU);
        Assert.AreEqual("⬤", Snake.DESSIN_GATEAU_ACTUEL);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_SERPENT);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_TETE_SERPENT);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_GATEAU);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_TITRE);
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_BORDURE);
        Assert.AreEqual(ConsoleColor.Black, Snake.COULEUR_FOND);
    }
    ///////////////////////////
    //Test Calculer Paramètre//
    ///////////////////////////
    [TestMethod]
    public void TestCalculerParametreBasique()
    {
        //Initialisation 
        Snake.LARGEUR_JEU = 30;
        Snake.HAUTEUR_JEU = 20;
        Snake.DESSIN_GATEAU_ACTUEL = "⬤AB";
        //Appel de la fonction à tester
        Snake.CalculerParametres();
        //Assert
        // Accepte soit la valeur calculée (60), soit 0 si pas de vraie console (contexte de test)
        Assert.IsTrue(Snake.ECRAN_LARGEUR == 60 || Snake.ECRAN_LARGEUR == 0);
        Assert.IsTrue(Snake.ECRAN_HAUTEUR == 20 || Snake.ECRAN_HAUTEUR == 0);
        Assert.AreEqual('⬤', Snake.GATEAUX);
    }
    [TestMethod]
    public void TestCalculerParametreDimension()
    {
        //Initialisation 
        Snake.LARGEUR_JEU = 100;
        Snake.HAUTEUR_JEU = 50;
        //Appel de la fonction à tester
        Snake.CalculerParametres();
        //Assert
        Assert.IsTrue(Snake.ECRAN_LARGEUR <= Console.WindowWidth);
        Assert.IsTrue(Snake.ECRAN_HAUTEUR <= Console.WindowHeight);
    }
    [TestMethod]
    public void TestCalculerParametreGateauNull()
    {
        //Initialisation 
        Snake.DESSIN_GATEAU_ACTUEL = null;
        //Appel de la fonction à tester
        Snake.CalculerParametres();
        //Assert
        Assert.AreEqual('⬤', Snake.GATEAUX);
    }
    [TestMethod]
    public void TestCalculerParametreGateauVide()
    {
        //Initialisation 
        Snake.DESSIN_GATEAU_ACTUEL = " ";
        //Appel de la fonction à tester
        Snake.CalculerParametres();
        //Assert
        Assert.AreEqual('⬤', Snake.GATEAUX);
    }
    /////////////////////////////
    //Test CheminFichierSession//
    /////////////////////////////
    [TestMethod]
    public void TestCheminFichierSessionOk()
    {
        //Initialisation
        string fichier = "test.txt";
        //Appel de la fonction à tester
        string resulat = Snake.CheminFichierSession(fichier);
        //Assert
        Assert.IsNotNull(resulat);
        Assert.IsTrue(resulat.EndsWith(".txt"));
        File.Delete(resulat);
    }
    [TestMethod]
    public void TestCheminFichierSessionErreur()
    {
        //Initialisation
        string fichier = "test.lll";
        //Appel de la fonction à tester
        string resulat = Snake.CheminFichierSession(fichier);
        //Assert
        Assert.IsNull(resulat);
    }
    /////////////////////////////
    //   Test ChargerSession   //
    /////////////////////////////
    [TestMethod]
    public void TestChargerSessionCheminNull()
    {
        //Appel de la fonction à tester
        bool resulat = Snake.ChargerSession("aaaa.dll");
        //Assert
        Assert.IsFalse(resulat);
    }
    [TestMethod]
    public void TestChargerSessionCheminExistePas()
    {
        //Appel de la fonction à tester
        bool resulat = Snake.ChargerSession("test.txt");
        //Assert
        Assert.IsFalse(resulat);
    }
    [TestMethod]
    public void TestChargerSessionPseudoValide()
    {
        //Écrit un pseudo valide dans le fichier de session
        string? chemin = Snake.CheminFichierSession("session_test.txt");
        File.WriteAllText(chemin!, "Toto");
        // Appel de la fonction à tester
        Snake.ChargerSession("session_test.txt");

        // Assert : le pseudo doit être restauré en mémoire
        Assert.AreEqual("Toto", Snake.PSEUDO_CONNECTE);

        // Assert : le fichier ne doit PAS être supprimé puisqu'il est valide
        Assert.IsTrue(File.Exists(chemin));
        Snake.DeconnecterJoueur("session_test.txt");
    }
    [TestMethod]
    public void TestChargerSessionPseudoInvalide()
    {
        //Écrit un pseudo invalide (chiffres non autorisés)
        string? chemin = Snake.CheminFichierSession("session_test.txt");
        File.WriteAllText(chemin!, "123");
        // Appel de la fonction à tester
        Snake.ChargerSession("session_test.txt");

        // Assert : le fichier corrompu doit être supprimé
        Assert.IsFalse(File.Exists(chemin));
    }
    [TestMethod]
    public void TestChargerSessionCatch()
    {
        //Initialisation
        string fichier = Snake.CheminFichierSession("aaaa.dll");
        //Appel de la fonction à tester
        bool resulat = Snake.ChargerSession(fichier);
        //Assert
        Assert.IsFalse(resulat);
        Assert.IsNull(Snake.PSEUDO_CONNECTE);
    }
    /////////////////////////////
    //   Test SauverSession    //
    /////////////////////////////
    [TestMethod]
    public void TestSauverSessionCheminNull()
    {
        //"session_test.dat" ne se termine pas par ".txt" ->CheminFichierSession retourne null
        bool resultat = Snake.SauverSession("Toto", out string messageDerreur, "session_test.dat");
        // Assert
        Assert.IsFalse(resultat);
        Assert.AreEqual("le chemin est null", messageDerreur);
    }
    [TestMethod]
    public void TestSauverSessionOK()
    {
        //Initialisation + appel de la fonction à tester
        bool resultat = Snake.SauverSession("Toto", out string messageDerreur, "session_test.txt");
        // Assert
        Assert.IsTrue(resultat);
        Assert.AreEqual(string.Empty, messageDerreur);
        Snake.DeconnecterJoueur("session_test.txt");
    }
    [TestMethod]
    public void TestSauverSessionCatch()
    {
        // Un chemin vers un répertoire qui n'existe pas
        bool resultat = Snake.SauverSession("Toto", out string messageDerreur,
            "/chemin/qui/nexiste/pas/session.txt");

        // Assert
        Assert.IsFalse(resultat);
        Assert.IsFalse(string.IsNullOrWhiteSpace(messageDerreur));
    }
    /////////////////////////////////
    //   Test DeconnecterJoueur    //
    /////////////////////////////////
    [TestMethod]
    public void TestDeconnecterJoueurPseudoNull()
    {
        // Initialisation
        Snake.PSEUDO_CONNECTE = "Toto";

        // Appel de la fonction à tester
        Snake.DeconnecterJoueur("session_test.txt");

        // Assert
        Assert.IsNull(Snake.PSEUDO_CONNECTE);
    }
    [TestMethod]
    public void TestDeconnecterJoueurFichierSupprimer()
    {
        // Initialisation : crée un fichier de session
        string? chemin = Snake.CheminFichierSession("session_test.txt");
        File.WriteAllText(chemin!, "Toto");

        // Appel de la fonction à tester
        Snake.DeconnecterJoueur("session_test.txt");

        // Assert
        Assert.IsNull(Snake.PSEUDO_CONNECTE);
        Assert.IsFalse(File.Exists(chemin));
    }
    ///////////////////////
    //   Test TrouverSon //
    ///////////////////////
    [TestMethod]
    public void TestTouverSonOk()
    {
        // Initialisation
        string fichier = "miam.wav";

        // Appel de la fonction à tester
        string chemin = Snake.TrouverSon(fichier);

        // Assert : le chemin se termine bien par le nom du fichier demandé
        Assert.IsTrue(File.Exists(chemin));
        Assert.IsTrue(chemin.EndsWith("miam.wav"));
        Assert.IsNotNull(chemin);
    }
    [TestMethod]
    public void TestTouverSonErreur()
    {
        // Initialisation
        string fichier = "chien.wav";

        // Appel de la fonction à tester
        string chemin = Snake.TrouverSon(fichier);

        // Assert : le chemin se termine bien par le nom du fichier demandé
        Assert.IsFalse(File.Exists(chemin));
    }
}