using Jeu;

namespace TestJeu;

/// <summary>
/// Tests de calculs (position, déplacements, collisions, points, gâteaux mangés...)
/// </summary>
[TestClass]
[DoNotParallelize]
public class TestCalcul
{
    ///////////////////////////
    // Test InitialiserPartie //
    ///////////////////////////

    /// <summary>
    /// Tests de l'initialisation de la partie
    /// On va vérifier que les paramètres d'une partie sont corrects
    /// </summary>
    [TestMethod]
    public void InitialiserPartieParametres()
    {
        //Initialisation
        Snake.DESSIN_GATEAU_ACTUEL = "✪";
        Snake.Partie partie = new();
        //Appel de la fonction à tester
        Snake.InitialiserPartie(ref partie);
        // Vérification des paramètres
        Assert.AreEqual(4, partie.Anneaux.Count);
        Assert.AreEqual(0, partie.point);
        Assert.AreEqual(0, partie.duree);
        Assert.AreEqual(Snake.VITESSE_MIN, partie.vitesse);
        Assert.AreEqual(true, partie.PartieEnCours);
        Assert.AreEqual(true, partie.JeuEnCours);
        Assert.AreEqual(0, partie.Temp);
        Assert.AreEqual(new Snake.CaseDeJeu(-1, -1), partie.QueueAAfficher);
        Assert.AreEqual(new Snake.CaseDeJeu(-1, -1), partie.QueueASupprimer);
    }
    [TestMethod]
    public void TestInitialiserPartieDirectionHaut()
    {
        //Initialisation
        Snake.Partie partie = new();

        // Boucle jusqu'à obtenir la direction Haut (le hasard peut nécessiter plusieurs essais)
        do
        {
            //Appel de la fonction à tester
            Snake.InitialiserPartie(ref partie);
        }
        while (partie.directions != Snake.Directions.Haut);

        // Assert : la tête est le premier anneau
        Snake.CaseDeJeu tete = partie.Anneaux[0];
        // Les 3 anneaux suivants doivent être en dessous de la tête (Y croissant)
        Assert.AreEqual(tete.X, partie.Anneaux[1].X);
        Assert.AreEqual(tete.Y + 1, partie.Anneaux[1].Y);
        Assert.AreEqual(tete.Y + 2, partie.Anneaux[2].Y);
        Assert.AreEqual(tete.Y + 3, partie.Anneaux[3].Y);
    }
    [TestMethod]
    public void TestInitialiserPartieDirectionBas()
    {
        //Initialisation
        Snake.Partie partie = new();
        // Boucle jusqu'à obtenir la direction Bas (le hasard peut nécessiter plusieurs essais)
        do
        {
            //Appel de la fonction à tester
            Snake.InitialiserPartie(ref partie);
        }
        while (partie.directions != Snake.Directions.Bas);

        Snake.CaseDeJeu tete = partie.Anneaux[0];

        // Les 3 anneaux suivants doivent être au-dessus de la tête (Y décroissant)
        Assert.AreEqual(tete.X, partie.Anneaux[1].X);
        Assert.AreEqual(tete.Y - 1, partie.Anneaux[1].Y);
        Assert.AreEqual(tete.Y - 2, partie.Anneaux[2].Y);
        Assert.AreEqual(tete.Y - 3, partie.Anneaux[3].Y);
    }
    [TestMethod]
    public void TestInitialiserPartieDirectionGauche()
    {
        //Initialisation
        Snake.Partie partie = new();
        // Boucle jusqu'à obtenir la direction Gauche (le hasard peut nécessiter plusieurs essais)
        do
        {
            //Appel de la fonction à tester
            Snake.InitialiserPartie(ref partie);
        }
        while (partie.directions != Snake.Directions.Gauche);

        Snake.CaseDeJeu tete = partie.Anneaux[0];

        // Les 3 anneaux suivants doivent être à droite de la tête (X croissant)
        Assert.AreEqual(tete.Y, partie.Anneaux[1].Y);
        Assert.AreEqual(tete.X + 1, partie.Anneaux[1].X);
        Assert.AreEqual(tete.X + 2, partie.Anneaux[2].X);
        Assert.AreEqual(tete.X + 3, partie.Anneaux[3].X);
    }
    [TestMethod]
    public void TestInitialiserPartieDirectionDroite()
    {
        Snake.Partie partie = new();
        // Boucle jusqu'à obtenir la direction Gauche (le hasard peut nécessiter plusieurs essais)
        do
        {
            //Appel de la fonction à tester
            Snake.InitialiserPartie(ref partie);
        }
        while (partie.directions != Snake.Directions.Droite);

        Snake.CaseDeJeu tete = partie.Anneaux[0];

        // Les 3 anneaux suivants doivent être à gauche de la tête (X décroissant)
        Assert.AreEqual(tete.Y, partie.Anneaux[1].Y);
        Assert.AreEqual(tete.X - 1, partie.Anneaux[1].X);
        Assert.AreEqual(tete.X - 2, partie.Anneaux[2].X);
        Assert.AreEqual(tete.X - 3, partie.Anneaux[3].X);
    }
    ///////////////////////////
    // Test AjouterGateau    //
    ///////////////////////////
    [TestMethod]
    public void TestAjouterGateauGateauNull()
    {
        // Initialisation
        Snake.DESSIN_GATEAU_ACTUEL = null;
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>();
        partie.PositionGateau = new Snake.CaseDeJeu(-1, -1);

        // Appel de la fonction à tester
        Snake.AjouterGateau(ref partie);

        // Assert : DESSIN_GATEAU_ACTUEL est null, la fonction retourne immédiatement
        // donc PositionGateau ne doit pas avoir été modifiée
        Assert.AreEqual(-1, partie.PositionGateau.X);
        Assert.AreEqual(-1, partie.PositionGateau.Y);
    }

    [TestMethod]
    public void TestAjouterGateauGateauVide()
    {
        // Initialisation
        Snake.DESSIN_GATEAU_ACTUEL = "";
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>();
        partie.PositionGateau = new Snake.CaseDeJeu(-1, -1);

        // Appel de la fonction à tester
        Snake.AjouterGateau(ref partie);

        // Assert : DESSIN_GATEAU_ACTUEL est vide, la fonction retourne immédiatement
        // donc PositionGateau ne doit pas avoir été modifiée
        Assert.AreEqual(-1, partie.PositionGateau.X);
        Assert.AreEqual(-1, partie.PositionGateau.Y);
    }
    [TestMethod]
    public void TestAjouterGateauToutesLesCasesLibres()
    {
        // Initialisation : aucun anneau, donc toutes les cases sont libres
        Snake.DESSIN_GATEAU_ACTUEL = "✪";
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>();

        // Appel de la fonction à tester
        Snake.AjouterGateau(ref partie);

        // Assert : le gâteau doit être placé dans les limites du terrain
        Assert.IsTrue(partie.PositionGateau.X >= 0 && partie.PositionGateau.X < Snake.LARGEUR_JEU);
        Assert.IsTrue(partie.PositionGateau.Y >= 0 && partie.PositionGateau.Y < Snake.HAUTEUR_JEU);
    }

    [TestMethod]
    public void TestAjouterGateauAucuneCaseLibre()
    {
        // Initialisation : le serpent occupe TOUTES les cases du terrain
        Snake.DESSIN_GATEAU_ACTUEL = "✪";
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>();

        for (int x = 0; x < Snake.LARGEUR_JEU; x++)
        {
            for (int y = 0; y < Snake.HAUTEUR_JEU; y++)
            {
                partie.Anneaux.Add(new Snake.CaseDeJeu(x, y));
            }
        }

        // Position de référence avant l'appel (ne doit pas changer)
        partie.PositionGateau = new Snake.CaseDeJeu(-1, -1);

        // Appel de la fonction à tester
        Snake.AjouterGateau(ref partie);

        // Assert : aucune case libre, donc PositionGateau ne doit pas être modifiée
        Assert.AreEqual(-1, partie.PositionGateau.X);
        Assert.AreEqual(-1, partie.PositionGateau.Y);
    }

    [TestMethod]
    public void TestAjouterGateauUneSeuleCaseLibre()
    {
        // Initialisation : le serpent occupe toutes les cases sauf une seule (0,0)
        Snake.DESSIN_GATEAU_ACTUEL = "✪";
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>();

        for (int x = 0; x < Snake.LARGEUR_JEU; x++)
        {
            for (int y = 0; y < Snake.HAUTEUR_JEU; y++)
            {
                if (x == 0 && y == 0)
                {
                    continue; // On laisse cette case libre
                }
                partie.Anneaux.Add(new Snake.CaseDeJeu(x, y));
            }
        }

        // Appel de la fonction à tester
        Snake.AjouterGateau(ref partie);

        // Assert : le gâteau doit forcément être placé sur la seule case libre restante
        Assert.AreEqual(0, partie.PositionGateau.X);
        Assert.AreEqual(0, partie.PositionGateau.Y);
    }
    ////////////////////////////////////
    // Test CalculerNouvelleDirection //
    ////////////////////////////////////
    [TestMethod]
    public void TestDemiTourInterdit()
    {
        //Appel de la fonction à tester
        Snake.Directions resultat1 = Snake.CalculerNouvelleDirection(Snake.Directions.Haut, Snake.Directions.Bas);
        Snake.Directions resultat2 = Snake.CalculerNouvelleDirection(Snake.Directions.Droite, Snake.Directions.Gauche);
        //Assert
        Assert.AreEqual(Snake.Directions.Haut, resultat1);
        Assert.AreEqual(Snake.Directions.Droite, resultat2);
    }
    [TestMethod]
    public void TestChangementDirectionOk()
    {
        //Appel de la fonction à tester
        Snake.Directions resultat = Snake.CalculerNouvelleDirection(Snake.Directions.Haut, Snake.Directions.Gauche);
        //Assert
        Assert.AreEqual(Snake.Directions.Gauche, resultat);
    }
    [TestMethod]
    public void TestChangementDirectionOkDroiteVersBas()
    {
        //Appel de la fonction à tester
        Snake.Directions resultat = Snake.CalculerNouvelleDirection(Snake.Directions.Droite, Snake.Directions.Bas);

        //Assert
        Assert.AreEqual(Snake.Directions.Bas, resultat);
    }

    [TestMethod]
    public void TestChangementDirectionOkBasVersGauche()
    {
        //Appel de la fonction à tester
        Snake.Directions resultat = Snake.CalculerNouvelleDirection(Snake.Directions.Bas, Snake.Directions.Gauche);

        //Assert
        Assert.AreEqual(Snake.Directions.Gauche, resultat);
    }

    [TestMethod]
    public void TestChangementDirectionOkGaucheVersHaut()
    {
        //Appel de la fonction à tester
        Snake.Directions resultat = Snake.CalculerNouvelleDirection(Snake.Directions.Gauche, Snake.Directions.Haut);

        //Assert
        Assert.AreEqual(Snake.Directions.Haut, resultat);
    }
    //////////////////////////////
    // Test VerifierCasePasVide //
    //////////////////////////////
    [TestMethod]
    public void TestVerifierCasePasVideListeNull()
    {
        //Initialisation
        List<Snake.CaseDeJeu> cases = null;
        Snake.CaseDeJeu caseATester = new Snake.CaseDeJeu(1, 1);
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierCasePasVide(cases, caseATester, true);
        //Assert
        Assert.AreEqual(false, resultat);
    }
    [TestMethod]
    public void TestVerifierCasePasVideListeVide()
    {
        //Initialisation
        List<Snake.CaseDeJeu> cases = new();
        Snake.CaseDeJeu caseATester = new Snake.CaseDeJeu(1, 1);
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierCasePasVide(cases, caseATester, true);
        //Assert
        Assert.AreEqual(false, resultat);
    }
    [TestMethod]
    public void TestVerifierCasePasVideCaseOccupee()
    {
        //Initialisation
        List<Snake.CaseDeJeu> cases = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(0, 0),
            new Snake.CaseDeJeu(1, 1)
        };
        Snake.CaseDeJeu caseATester = new Snake.CaseDeJeu(1, 1);
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierCasePasVide(cases, caseATester, true);
        //Assert
        Assert.AreEqual(true, resultat);
    }
    [TestMethod]
    public void TestVerifierCasePasVideCaseLibre()
    {
        //Initialisation
        List<Snake.CaseDeJeu> cases = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(0, 0),
            new Snake.CaseDeJeu(1, 1)
        };
        Snake.CaseDeJeu caseATester = new Snake.CaseDeJeu(5, 5);
        //Appel de la fonction à tester
        bool resultat = Snake.VerifierCasePasVide(cases, caseATester, true);
        //Assert
        Assert.AreEqual(false, resultat);
    }
    [TestMethod]
    public void TestVerifierCasePasVideSansQueue()
    {
        //Initialisation : la case testée est la queue
        List<Snake.CaseDeJeu> cases = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(0, 0),
            new Snake.CaseDeJeu(1, 1)
        };
        Snake.CaseDeJeu caseATester = new Snake.CaseDeJeu(1, 1);
        //Appel de la fonction à tester (on ne teste pas la queue)
        bool resultat = Snake.VerifierCasePasVide(cases, caseATester, false);
        //Assert
        Assert.AreEqual(false, resultat);
    }
    [TestMethod]
    public void TestVerifierCasePasVideCaseOccupeeHorsQueue()
    {
        // Initialisation
        List<Snake.CaseDeJeu> casesOccupees = new()
        {
            new Snake.CaseDeJeu(5, 5),
            new Snake.CaseDeJeu(4, 5),
            new Snake.CaseDeJeu(3, 5)
        };

        //teste une case occupée qui N'EST PAS la queue (donc détectée même si testerLaQueue = false)
        bool resultat = Snake.VerifierCasePasVide(casesOccupees, new Snake.CaseDeJeu(4, 5), false);

        // Assert
        Assert.IsTrue(resultat);
    }
    ///////////////////////////
    // Test AvancerSerpent   //
    ///////////////////////////
    [TestMethod]
    public void TestAvancerSerpentPartieFalse()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.PartieEnCours = false;
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.AreEqual(false, partie.PartieEnCours);
    }
    [TestMethod]
    public void TestAvancerSerpentAnneauNull()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.Anneaux = null;
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.AreEqual(false, partie.PartieEnCours);
    }
    [TestMethod]
    public void TestAvancerSerpentAnneauVide()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.Anneaux = null;
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.AreEqual(false, partie.PartieEnCours);
    }
    [TestMethod]
    public void TestAvancerSerpentVersLeHaut()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.PartieEnCours = true;
        partie.directions = Snake.Directions.Haut;
        partie.PositionGateau = new Snake.CaseDeJeu(10, 10);
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 5)
        };
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.AreEqual(5, partie.Anneaux[0].X);
        Assert.AreEqual(4, partie.Anneaux[0].Y);
    }
    [TestMethod]
    public void TestAvancerSerpentVersLeBas()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.PartieEnCours = true;
        partie.directions = Snake.Directions.Bas;
        partie.PositionGateau = new Snake.CaseDeJeu(10, 10);
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 5)
        };
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.AreEqual(5, partie.Anneaux[0].X);
        Assert.AreEqual(6, partie.Anneaux[0].Y);
    }
    [TestMethod]
    public void TestAvancerSerpentVersLaGauche()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.PartieEnCours = true;
        partie.directions = Snake.Directions.Gauche;
        partie.PositionGateau = new Snake.CaseDeJeu(10, 10);
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 5)
        };
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.AreEqual(4, partie.Anneaux[0].X);
        Assert.AreEqual(5, partie.Anneaux[0].Y);
    }
    [TestMethod]
    public void TestAvancerSerpentVersLaDroite()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.PartieEnCours = true;
        partie.directions = Snake.Directions.Droite;
        partie.PositionGateau = new Snake.CaseDeJeu(10, 10);
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 5)
        };
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.AreEqual(6, partie.Anneaux[0].X);
        Assert.AreEqual(5, partie.Anneaux[0].Y);
    }
    [TestMethod]
    public void TestAvancerSerpentGameOverMurTeteHaut()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.PartieEnCours = true;
        partie.directions = Snake.Directions.Haut;
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 0)
        };
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.IsFalse(partie.PartieEnCours);
    }
    [TestMethod]
    public void TestAvancerSerpentGameOverMurTeteBas()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.PartieEnCours = true;
        partie.directions = Snake.Directions.Bas;
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, Snake.HAUTEUR_JEU-1)
        };
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.IsFalse(partie.PartieEnCours);
    }
    [TestMethod]
    public void TestAvancerSerpentGameOverMurTeteGauche()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.PartieEnCours = true;
        partie.directions = Snake.Directions.Gauche;
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(0, 5)
        };
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.IsFalse(partie.PartieEnCours);
    }
    [TestMethod]
    public void TestAvancerSerpentGameOverMurDirectionDroite()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.PartieEnCours = true;
        partie.directions = Snake.Directions.Droite;
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(Snake.LARGEUR_JEU-1, 5)
        };
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.IsFalse(partie.PartieEnCours);
    }
    [TestMethod]
    public void TestAvancerSerpentCollisionCorpDirectionHaut()
    {
        // Initialisation
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 5), // tête
            new Snake.CaseDeJeu(5, 4), // sera percutée en allant Haut (PAS la queue)
            new Snake.CaseDeJeu(6, 4),
            new Snake.CaseDeJeu(6, 5)  // queue (dernier élément, exclue du test de collision)
        };
        partie.directions = Snake.Directions.Haut;
        partie.PositionGateau = new Snake.CaseDeJeu(20, 20);
        partie.PartieEnCours = true;

        // Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);

        // Assert
        Assert.IsFalse(partie.PartieEnCours);
    }
    [TestMethod]
    public void TestAvancerSerpentCollisionCorpDirectionBas()
    {
        // Initialisation
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 5), // tête
            new Snake.CaseDeJeu(5, 6), // sera percutée en allant Bas (PAS la queue)
            new Snake.CaseDeJeu(6, 6),
            new Snake.CaseDeJeu(6, 5)  // queue
        };
        partie.directions = Snake.Directions.Bas;
        partie.PositionGateau = new Snake.CaseDeJeu(20, 20);
        partie.PartieEnCours = true;

        // Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);

        // Assert
        Assert.IsFalse(partie.PartieEnCours);
    }

    [TestMethod]
    public void TestAvancerSerpentCollisionCorpDirectionGauche()
    {
        // Initialisation
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 5), // tête
            new Snake.CaseDeJeu(4, 5), // sera percutée en allant Gauche (PAS la queue)
            new Snake.CaseDeJeu(4, 6),
            new Snake.CaseDeJeu(5, 6)  // queue
        };
        partie.directions = Snake.Directions.Gauche;
        partie.PositionGateau = new Snake.CaseDeJeu(20, 20);
        partie.PartieEnCours = true;

        // Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);

        // Assert
        Assert.IsFalse(partie.PartieEnCours);
    }

    [TestMethod]
    public void TestAvancerSerpentCollisionCorpDirectionDroite()
    {
        // Initialisation
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 5), // tête
            new Snake.CaseDeJeu(6, 5), // sera percutée en allant Droite (PAS la queue)
            new Snake.CaseDeJeu(6, 6),
            new Snake.CaseDeJeu(5, 6)  // queue
        };
        partie.directions = Snake.Directions.Droite;
        partie.PositionGateau = new Snake.CaseDeJeu(20, 20);
        partie.PartieEnCours = true;

        // Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);

        // Assert
        Assert.IsFalse(partie.PartieEnCours);
    }
    [TestMethod]
    public void TestAvancerSerpentMangeGateau()
    {
        //Initialisation
        Snake.DESSIN_GATEAU_ACTUEL = "✪";
        Snake.Partie partie = new();
        partie.PartieEnCours = true;
        partie.directions = Snake.Directions.Droite;
        partie.point = 0;
        partie.vitesse = 10;
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(4, 5),
            new Snake.CaseDeJeu(3, 5)
        };
        partie.PositionGateau = new Snake.CaseDeJeu(5, 5);
        //Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);
        //Assert
        Assert.AreEqual(1, partie.point);
        Assert.AreEqual(Snake.VITESSE_MIN, partie.vitesse);
        Assert.AreEqual(true, partie.GateauMange);
        Assert.AreEqual(new Snake.CaseDeJeu(-1, -1), partie.QueueAAfficher);
        Assert.AreEqual(new Snake.CaseDeJeu(-1, -1), partie.QueueASupprimer);
    }
    [TestMethod]
    public void TestAvancerSerpentSansGateau()
    {
        // Initialisation
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 5),
            new Snake.CaseDeJeu(4, 5),
            new Snake.CaseDeJeu(3, 5)
        };
        partie.directions = Snake.Directions.Droite;
        partie.PositionGateau = new Snake.CaseDeJeu(20, 20); // gâteau loin, pas mangé
        partie.PartieEnCours = true;
        partie.vitesse = 10;
        partie.point = 0;
        partie.GateauMange = false;
        Snake.CaseDeJeu ancienneQueue = partie.Anneaux[partie.Anneaux.Count - 1]; // dernier anneau avant l'avancée

        // Appel de la fonction à tester
        Snake.AvancerSerpent(ref partie);

        // Assert : QueueASupprimer et QueueAAfficher doivent correspondre à l'ancienne queue
        Assert.AreEqual(ancienneQueue.X, partie.QueueASupprimer.X);
        Assert.AreEqual(ancienneQueue.Y, partie.QueueASupprimer.Y);
        Assert.AreEqual(ancienneQueue.X, partie.QueueAAfficher.X);
        Assert.AreEqual(ancienneQueue.Y, partie.QueueAAfficher.Y);
        // Assert : le score ne doit pas changer puisque le gâteau n'est pas mangé
        Assert.AreEqual(0, partie.point);

        // Assert : GateauMange doit rester false
        Assert.IsFalse(partie.GateauMange);
    }
    ///////////////////////////
    // Test EnleverQueue     //
    ///////////////////////////
    [TestMethod]
    public void TestEnlverQueueAnneauNull()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.Anneaux = null;
        partie.QueueASupprimer = new Snake.CaseDeJeu(3, 5);
        //Appel de la fonction à tester
        Snake.EnleverQueue(ref partie);
        //Assert
        Assert.AreEqual(3, partie.QueueASupprimer.X);
        Assert.AreEqual(5, partie.QueueASupprimer.Y);
        Assert.IsNull(partie.Anneaux);
    }
    [TestMethod]
    public void TestEnlverQueueAnneauVide()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.Anneaux = new();
        partie.QueueASupprimer = new Snake.CaseDeJeu(3, 5);
        //Appel de la fonction à tester
        Snake.EnleverQueue(ref partie);
        //Assert
        Assert.AreEqual(3, partie.QueueASupprimer.X);
        Assert.AreEqual(5, partie.QueueASupprimer.Y);
        Assert.AreEqual(0, partie.Anneaux.Count);
    }
    [TestMethod]
    public void TestEnlverQueueOK()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.Anneaux = new List<Snake.CaseDeJeu>
        {
            new Snake.CaseDeJeu(5, 5),
            new Snake.CaseDeJeu(4, 5),
            new Snake.CaseDeJeu(3, 5)
        };
        partie.QueueASupprimer = new Snake.CaseDeJeu(3, 5);
        //Appel de la fonction à tester
        Snake.EnleverQueue(ref partie);
        //Assert
        Assert.AreEqual(2, partie.Anneaux.Count);
        Assert.AreEqual(-1, partie.QueueASupprimer.X);
        Assert.AreEqual(-1, partie.QueueASupprimer.Y);
    }
    //////////////////////////////
    // Test CalculerDureePartie //
    //////////////////////////////
    [TestMethod]
    public void TestCalculerDureePartieDebut10Seconde()
    {
        //Initialisation
        Snake.Partie partie = new();
        // Simule un début de partie 10 secondes dans le passé (pour tester le calcul de durée)
        partie.DebutPartie = DateTime.Now.AddSeconds(-10);
        partie.DebutCalcul = DateTime.Now.AddSeconds(-10);
        partie.duree = 0;
        //Appel de la fonction à tester
        Snake.CalculerDureePartie(ref partie);
        //Assert
        Assert.IsTrue(partie.duree >= 9);
    }
    [TestMethod]
    public void TestCalculerDureePartieDebutMaintenant()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.DebutPartie = DateTime.Now;
        partie.DebutCalcul = DateTime.Now;
        partie.duree = 0;
        //Appel de la fonction à tester
        Snake.CalculerDureePartie(ref partie);
        // Assert : la durée doit être proche de 0 seconde
        Assert.IsTrue(partie.duree >= 0 && partie.duree <= 1);
    }
    [TestMethod]
    public void TestCalculerDureePartieNonInitialiser()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.DebutPartie = DateTime.MinValue;
        partie.duree = 0;
        //Appel de la fonction à tester
        Snake.CalculerDureePartie(ref partie);
        // Assert : la fonction ne doit rien faire, duree reste à 0
        Assert.AreEqual(0, partie.duree);
    }
    ///////////////////////////
    // Test Accelerer        //
    ///////////////////////////
    [TestMethod]
    public void TestAccelerViteseNormale()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.vitesse = 5;
        //Appel de la fonction à tester
        Snake.Accelerer(ref partie);
        //Assert
        Assert.AreEqual(6, partie.vitesse);
    }
    [TestMethod]
    public void TestAccelerVitesseMax()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.vitesse = 100;
        //Appel de la fonction à tester
        Snake.Accelerer(ref partie);
        //Assert
        Assert.AreEqual(Snake.VITESSE_MAX, partie.vitesse);
    }
    [TestMethod]
    public void TestAccelerVitesseEleve()
    {
        //Initialisation
        Snake.Partie partie = new();
        partie.vitesse = 105;
        //Appel de la fonction à tester
        Snake.Accelerer(ref partie);
        //Assert
        Assert.AreEqual(Snake.VITESSE_MAX, partie.vitesse);
    }
    ///////////////////////////
    // Test InitialiserJeu   //
    ///////////////////////////
    [TestMethod]
    public void TestInitialiserJeu()
    {
        //Initialisation + Appel de la fonction à tester
        Snake.LARGEUR_JEU = 999;
        Snake.HAUTEUR_JEU = 999;
        Snake.COULEUR_SERPENT = ConsoleColor.Red;
        Snake.DESSIN_GATEAU_ACTUEL = "X";
        Snake.Partie partie = Snake.InitialiserJeu();

        // Assert : la fonction doit bien retourner une instance de Partie
        Assert.IsNotNull(partie);

        // Assert : la culture du thread doit être "fr-BE"
        Assert.AreEqual("fr-BE", Thread.CurrentThread.CurrentCulture.Name);
        Assert.IsFalse(Console.CursorVisible = false);
        // Assert — ChargerConfigurationParDefaut() doit avoir remis la valeur par défaut
        Assert.AreEqual(ConsoleColor.White, Snake.COULEUR_SERPENT);
        Assert.AreEqual(30, Snake.LARGEUR_JEU);
        Assert.AreEqual(20, Snake.HAUTEUR_JEU);
        Assert.AreEqual("⬤", Snake.DESSIN_GATEAU_ACTUEL);
    }
}