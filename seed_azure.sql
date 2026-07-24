-- ============================================================
--  SEED COMPLET pour BibliothequeDB sur Azure SQL
-- ============================================================

SET NOCOUNT ON;

-- ──────────────────────── GENRES ────────────────────────
IF (SELECT COUNT(*) FROM Genres) = 0
BEGIN
    INSERT INTO Genres (Nom, Description, Couleur, Icone) VALUES
    (N'Roman',                 N'Fiction narrative longue explorant des personnages et des intrigues complexes.',                  N'#6366f1', N'bi-book'),
    (N'Classique',             N'Œuvres littéraires reconnues comme fondamentales par leur valeur durable.',                       N'#8b5cf6', N'bi-hourglass-split'),
    (N'Littérature africaine', N'Œuvres d''auteurs africains reflétant les cultures, histoires et réalités du continent.',         N'#f97316', N'bi-globe-africa'),
    (N'Philosophie',           N'Réflexions sur l''existence, la connaissance, les valeurs et la raison.',                         N'#0ea5e9', N'bi-lightbulb'),
    (N'Science-fiction',       N'Fiction explorant l''impact de la science et de la technologie sur l''avenir.',                   N'#7c3aed', N'bi-rocket'),
    (N'Fantasy',               N'Univers imaginaires avec magie, créatures fantastiques et épopées héroïques.',                    N'#a855f7', N'bi-magic'),
    (N'Policier / Thriller',   N'Romans policiers, enquêtes criminelles et récits de suspense.',                                   N'#475569', N'bi-search'),
    (N'Poésie',                N'Expression artistique utilisant le rythme, la métaphore et la forme.',                            N'#ec4899', N'bi-feather'),
    (N'Théâtre',               N'Textes dramatiques écrits pour être joués sur scène.',                                            N'#14b8a6', N'bi-mask'),
    (N'Conte',                 N'Récits courts, souvent traditionnels, transmettant une morale ou une sagesse.',                   N'#f59e0b', N'bi-stars'),
    (N'Biographie',            N'Récit de la vie réelle d''une personne rédigé par un tiers ou par elle-même.',                    N'#10b981', N'bi-person-badge'),
    (N'Histoire',              N'Ouvrages relatant des événements et périodes historiques.',                                       N'#78716c', N'bi-clock-history'),
    (N'Épopée',                N'Long poème ou récit narrant les exploits de héros légendaires.',                                  N'#dc2626', N'bi-shield-shaded');
END

-- ──────────────────────── AUTEURS ────────────────────────
IF (SELECT COUNT(*) FROM Auteurs) = 0
BEGIN
    INSERT INTO Auteurs (Nom, Prenom, Nationalite) VALUES
    -- Classiques
    (N'Hugo',             N'Victor',         N'Française'),
    (N'Camus',            N'Albert',         N'Française'),
    (N'de Saint-Exupéry', N'Antoine',        N'Française'),
    (N'Flaubert',         N'Gustave',        N'Française'),
    (N'García Márquez',   N'Gabriel',        N'Colombienne'),
    (N'Tolkien',          N'J.R.R.',         N'Britannique'),
    (N'Rowling',          N'J.K.',           N'Britannique'),
    (N'Orwell',           N'George',         N'Britannique'),
    (N'Dostoïevski',      N'Fiodor',         N'Russe'),
    (N'Kafka',            N'Franz',          N'Autrichienne'),
    (N'Zola',             N'Émile',          N'Française'),
    (N'Molière',          N'Jean-Baptiste',  N'Française'),
    -- Africains
    (N'Niane',       N'Djibril Tamsir',  N'Guinéenne'),
    (N'Sadji',       N'Abdoulaye',       N'Sénégalaise'),
    (N'Kourouma',    N'Ahmadou',         N'Ivoirienne'),
    (N'Oyono',       N'Ferdinand',       N'Camerounaise'),
    (N'Camara Laye', N'Camara',          N'Guinéenne'),
    (N'Sembène',     N'Ousmane',         N'Sénégalaise'),
    (N'Beti',        N'Mongo',           N'Camerounaise'),
    (N'Kane',        N'Cheikh Hamidou',  N'Sénégalaise'),
    (N'Bâ',          N'Mariama',         N'Sénégalaise'),
    (N'Sow Fall',    N'Aminata',         N'Sénégalaise'),
    (N'Badian',      N'Seydou',          N'Malienne'),
    (N'Diop',        N'Birago',          N'Sénégalaise');
END

-- IDs des auteurs (utilisé pour les livres)
DECLARE @Hugo INT       = (SELECT Id FROM Auteurs WHERE Nom=N'Hugo');
DECLARE @Camus INT      = (SELECT Id FROM Auteurs WHERE Nom=N'Camus');
DECLARE @StEx INT       = (SELECT Id FROM Auteurs WHERE Nom=N'de Saint-Exupéry');
DECLARE @Flaubert INT   = (SELECT Id FROM Auteurs WHERE Nom=N'Flaubert');
DECLARE @Marquez INT    = (SELECT Id FROM Auteurs WHERE Nom=N'García Márquez');
DECLARE @Tolkien INT    = (SELECT Id FROM Auteurs WHERE Nom=N'Tolkien');
DECLARE @Rowling INT    = (SELECT Id FROM Auteurs WHERE Nom=N'Rowling');
DECLARE @Orwell INT     = (SELECT Id FROM Auteurs WHERE Nom=N'Orwell');
DECLARE @Dosto INT      = (SELECT Id FROM Auteurs WHERE Nom=N'Dostoïevski');
DECLARE @Kafka INT      = (SELECT Id FROM Auteurs WHERE Nom=N'Kafka');
DECLARE @Zola INT       = (SELECT Id FROM Auteurs WHERE Nom=N'Zola');
DECLARE @Moliere INT    = (SELECT Id FROM Auteurs WHERE Nom=N'Molière');
DECLARE @Niane INT      = (SELECT Id FROM Auteurs WHERE Nom=N'Niane');
DECLARE @Sadji INT      = (SELECT Id FROM Auteurs WHERE Nom=N'Sadji');
DECLARE @Kourouma INT   = (SELECT Id FROM Auteurs WHERE Nom=N'Kourouma');
DECLARE @Oyono INT      = (SELECT Id FROM Auteurs WHERE Nom=N'Oyono');
DECLARE @CamaraLaye INT = (SELECT Id FROM Auteurs WHERE Nom=N'Camara Laye');
DECLARE @Sembene INT    = (SELECT Id FROM Auteurs WHERE Nom=N'Sembène');
DECLARE @Beti INT       = (SELECT Id FROM Auteurs WHERE Nom=N'Beti');
DECLARE @Kane INT       = (SELECT Id FROM Auteurs WHERE Nom=N'Kane');
DECLARE @Ba INT         = (SELECT Id FROM Auteurs WHERE Nom=N'Bâ');
DECLARE @SowFall INT    = (SELECT Id FROM Auteurs WHERE Nom=N'Sow Fall');
DECLARE @Badian INT     = (SELECT Id FROM Auteurs WHERE Nom=N'Badian');
DECLARE @Diop INT       = (SELECT Id FROM Auteurs WHERE Nom=N'Diop');

-- ──────────────────────── LIVRES ────────────────────────
IF (SELECT COUNT(*) FROM Livres) = 0
BEGIN
    INSERT INTO Livres (Titre, ISBN, AnneePublication, AuteurId, Description) VALUES
    -- Classiques
    (N'Les Misérables',               N'978-2-07-040850-4', 1862, @Hugo,     N'Chef-d''œuvre de Victor Hugo, ce roman monumental suit le parcours de Jean Valjean, ancien forçat cherchant la rédemption dans la France du XIXe siècle.'),
    (N'Notre-Dame de Paris',          N'978-2-07-036839-6', 1831, @Hugo,     N'Roman gothique de Victor Hugo se déroulant au Moyen Âge, centré sur la cathédrale Notre-Dame de Paris.'),
    (N'Les Contemplations',           N'978-2-07-036822-8', 1856, @Hugo,     N'Recueil poétique de Victor Hugo, considéré comme son chef-d''œuvre lyrique.'),
    (N'L''Étranger',                  N'978-2-07-036024-6', 1942, @Camus,    N'Premier roman d''Albert Camus, publié en 1942. Meursault, un Français d''Algérie, tue un Arabe sur une plage sans raison apparente.'),
    (N'La Peste',                     N'978-2-07-036067-3', 1947, @Camus,    N'Allégorie puissante d''Albert Camus sur la résistance collective face au mal.'),
    (N'Le Mythe de Sisyphe',          N'978-2-07-032288-6', 1942, @Camus,    N'Essai philosophique d''Albert Camus fondateur de la philosophie de l''absurde.'),
    (N'Le Petit Prince',              N'978-2-07-040850-1', 1943, @StEx,     N'Conte philosophique et poétique d''Antoine de Saint-Exupéry, l''un des livres les plus lus au monde.'),
    (N'Vol de nuit',                  N'978-2-07-036137-3', 1931, @StEx,     N'Roman d''Antoine de Saint-Exupéry inspiré de son expérience de pilote de l''Aéropostale.'),
    (N'Madame Bovary',                N'978-2-07-036338-4', 1857, @Flaubert, N'Chef-d''œuvre de Gustave Flaubert et fondement du réalisme français.'),
    (N'L''Éducation sentimentale',    N'978-2-07-036499-2', 1869, @Flaubert, N'Roman de Gustave Flaubert suivant Frédéric Moreau, jeune homme de province arrivé à Paris.'),
    (N'Cent ans de solitude',         N'978-2-02-019278-7', 1967, @Marquez,  N'Chef-d''œuvre de Gabriel García Márquez et pilier du réalisme magique.'),
    (N'L''Amour aux temps du choléra',N'978-2-02-009292-2', 1985, @Marquez,  N'Roman de Gabriel García Márquez, hymne à l''amour qui défie le temps et la mort.'),
    (N'Le Seigneur des Anneaux',      N'978-2-26-702727-5', 1954, @Tolkien,  N'Épopée fantastique de J.R.R. Tolkien considérée comme le fondement de la fantasy moderne.'),
    (N'Le Hobbit',                    N'978-2-26-702397-0', 1937, @Tolkien,  N'Prélude au Seigneur des Anneaux de J.R.R. Tolkien.'),
    (N'Le Silmarillion',              N'978-2-26-702560-8', 1977, @Tolkien,  N'Recueil mythologique de J.R.R. Tolkien, publié à titre posthume.'),
    (N'Harry Potter à l''école des sorciers',     N'978-2-07-054090-1', 1997, @Rowling, N'Premier tome de la saga Harry Potter de J.K. Rowling.'),
    (N'Harry Potter et la Chambre des Secrets',   N'978-2-07-054091-8', 1998, @Rowling, N'Deuxième tome de la saga Harry Potter.'),
    (N'Harry Potter et le Prisonnier d''Azkaban', N'978-2-07-054092-5', 1999, @Rowling, N'Troisième tome de la saga Harry Potter.'),
    (N'1984',                         N'978-2-07-036822-1', 1949, @Orwell,   N'Dystopie visionnaire de George Orwell décrivant un régime totalitaire où Big Brother surveille tout.'),
    (N'La Ferme des animaux',         N'978-2-07-036126-7', 1945, @Orwell,   N'Fable politique de George Orwell, satire acérée du totalitarisme soviétique.'),
    (N'Crime et Châtiment',           N'978-2-07-040850-9', 1866, @Dosto,    N'Roman psychologique de Fiodor Dostoïevski suivant Raskolnikov.'),
    (N'L''Idiot',                     N'978-2-07-036880-8', 1869, @Dosto,    N'Roman de Fiodor Dostoïevski mettant en scène le prince Mychkine.'),
    (N'Les Frères Karamazov',         N'978-2-07-036822-3', 1880, @Dosto,    N'Dernier grand roman de Dostoïevski, considéré comme son testament spirituel.'),
    (N'La Métamorphose',              N'978-2-07-036055-0', 1915, @Kafka,    N'Nouvelle emblématique de Franz Kafka. Gregor Samsa se réveille un matin transformé en insecte géant.'),
    (N'Le Procès',                    N'978-2-07-036028-4', 1925, @Kafka,    N'Roman inachevé de Franz Kafka, publié à titre posthume.'),
    (N'Germinal',                     N'978-2-07-040850-2', 1885, @Zola,     N'Roman naturaliste d''Émile Zola, le plus puissant des Rougon-Macquart.'),
    (N'Nana',                         N'978-2-07-036037-6', 1880, @Zola,     N'Roman d''Émile Zola appartenant aux Rougon-Macquart.'),
    (N'L''Assommoir',                 N'978-2-07-036128-1', 1877, @Zola,     N'Roman naturaliste d''Émile Zola.'),
    (N'Le Tartuffe',                  N'978-2-07-036039-0', 1664, @Moliere,  N'Comédie de Molière en cinq actes, scandale de son époque.'),
    (N'L''Avare',                     N'978-2-07-036041-3', 1668, @Moliere,  N'Comédie de Molière en cinq actes. Harpagon, vieillard obsédé par son or.'),
    -- Africains
    (N'Soundjata ou l''épopée mandingue',     N'978-2-07-036515-9', 1960, @Niane,      N'Récit épique de Djibril Tamsir Niane retraçant la vie de Soundjata Keïta, fondateur de l''Empire du Mali au XIIIe siècle.'),
    (N'L''Empire du Mali',                    N'978-2-07-036516-6', 1975, @Niane,      N'Ouvrage historique de Djibril Tamsir Niane retraçant la grandeur de l''Empire du Mali médiéval.'),
    (N'Maïmouna',                             N'978-2-07-036520-3', 1958, @Sadji,      N'Roman d''Abdoulaye Sadji narrant le destin d''une jeune fille sénégalaise venue de la campagne à Dakar.'),
    (N'Nini, mulâtresse du Sénégal',          N'978-2-07-036521-0', 1954, @Sadji,      N'Roman d''Abdoulaye Sadji décrivant le destin de Nini, jeune métisse du Sénégal.'),
    (N'Les Soleils des indépendances',        N'978-2-07-036330-8', 1968, @Kourouma,   N'Roman majeur d''Ahmadou Kourouma, pionnier de la littérature africaine moderne.'),
    (N'Monnè, outrages et défis',             N'978-2-02-011138-2', 1990, @Kourouma,   N'Roman d''Ahmadou Kourouma narrant la longue résistance du roi Djigui Keïta.'),
    (N'Allah n''est pas obligé',              N'978-2-02-040482-0', 2000, @Kourouma,   N'Roman d''Ahmadou Kourouma racontant le parcours de Birahima, enfant-soldat.'),
    (N'Une vie de boy',                       N'978-2-07-036606-4', 1956, @Oyono,      N'Roman satirique de Ferdinand Oyono racontant la vie de Toundi, boy au service d''un commandant colonial.'),
    (N'Le Vieux Nègre et la médaille',        N'978-2-07-036607-1', 1956, @Oyono,      N'Roman de Ferdinand Oyono. Meka, vieil homme qui a sacrifié ses fils à la France coloniale.'),
    (N'L''Enfant noir',                       N'978-2-07-036385-8', 1953, @CamaraLaye, N'Autobiographie poétique de Camara Laye évoquant son enfance en Guinée.'),
    (N'Le Regard du roi',                     N'978-2-07-036386-5', 1954, @CamaraLaye, N'Roman de Camara Laye mêlant réalisme et onirisme.'),
    (N'Dramouss',                             N'978-2-07-036387-2', 1966, @CamaraLaye, N'Suite autobiographique de Camara Laye.'),
    (N'Les Bouts de bois de Dieu',            N'978-2-07-036219-6', 1960, @Sembene,    N'Roman d''Ousmane Sembène, fresque monumentale de la grève des cheminots du Dakar-Niger en 1947-1948.'),
    (N'Xala',                                 N'978-2-07-036220-2', 1973, @Sembene,    N'Roman satirique d''Ousmane Sembène.'),
    (N'O Pays, mon beau peuple !',            N'978-2-07-036221-9', 1957, @Sembene,    N'Roman d''Ousmane Sembène.'),
    (N'Mission terminée',                     N'978-2-07-036280-6', 1957, @Beti,       N'Roman de Mongo Beti.'),
    (N'Le Pauvre Christ de Bomba',            N'978-2-07-036281-3', 1956, @Beti,       N'Roman de Mongo Beti.'),
    (N'Perpétue et l''habitude du malheur',   N'978-2-07-036282-0', 1974, @Beti,       N'Roman de Mongo Beti.'),
    (N'L''Aventure ambiguë',                  N'978-2-07-036410-7', 1961, @Kane,       N'Roman philosophique de Cheikh Hamidou Kane à travers le personnage de Samba Diallo.'),
    (N'Les Gardiens du temple',               N'978-2-07-036411-4', 1995, @Kane,       N'Roman de Cheikh Hamidou Kane, suite à L''Aventure ambiguë.'),
    (N'Une si longue lettre',                 N'978-2-07-036450-3', 1979, @Ba,         N'Épistolaire de Mariama Bâ, Prix Noma 1980.'),
    (N'Un chant écarlate',                    N'978-2-07-036451-0', 1981, @Ba,         N'Roman de Mariama Bâ explorant le mariage mixte.'),
    (N'La Grève des bàttu',                   N'978-2-07-036490-9', 1979, @SowFall,    N'Roman d''Aminata Sow Fall.'),
    (N'L''Appel des arènes',                  N'978-2-07-036491-6', 1982, @SowFall,    N'Roman d''Aminata Sow Fall.'),
    (N'Sous l''orage',                        N'978-2-07-036530-2', 1957, @Badian,     N'Roman de Seydou Badian confrontant tradition et modernité dans le Mali colonial.'),
    (N'La Mort de Chaka',                     N'978-2-07-036531-9', 1961, @Badian,     N'Pièce de théâtre de Seydou Badian retraçant les dernières heures de Chaka Zulu.'),
    (N'Les Contes d''Amadou Koumba',          N'978-2-07-036570-8', 1947, @Diop,       N'Recueil de contes traditionnels de Birago Diop.'),
    (N'Les Nouveaux Contes d''Amadou Koumba', N'978-2-07-036571-5', 1958, @Diop,       N'Suite du premier recueil de Birago Diop.');
END

-- ──────────────────────── MEMBRES ────────────────────────
IF (SELECT COUNT(*) FROM Membres) = 0
BEGIN
    INSERT INTO Membres (Nom, Prenom, Email, Telephone) VALUES
    (N'Mahamane', N'Fatouma', N'fatouma.mahamane@gmail.com', N'+227 96-112233'),
    (N'Moussa',   N'Ibrahim', N'ibrahim.moussa@gmail.com',   N'+227 96-445566'),
    (N'Oumarou',  N'Ramatou', N'ramatou.oumarou@gmail.com',  N'+227 97-778899'),
    (N'Benali',   N'Youssef', N'youssef.benali@gmail.com',   N'+212 661-334455'),
    (N'El Fassi', N'Zineb',   N'zineb.elfassi@gmail.com',    N'+212 662-556677'),
    (N'Tahiri',   N'Amine',   N'amine.tahiri@gmail.com',     N'+212 663-889900');
END

-- ──────────────────────── EMPRUNTS ────────────────────────
IF (SELECT COUNT(*) FROM Emprunts) = 0
BEGIN
    DECLARE @M1 INT = (SELECT Id FROM Membres WHERE Email=N'fatouma.mahamane@gmail.com');
    DECLARE @M2 INT = (SELECT Id FROM Membres WHERE Email=N'ibrahim.moussa@gmail.com');
    DECLARE @M3 INT = (SELECT Id FROM Membres WHERE Email=N'ramatou.oumarou@gmail.com');
    DECLARE @M4 INT = (SELECT Id FROM Membres WHERE Email=N'youssef.benali@gmail.com');
    DECLARE @M5 INT = (SELECT Id FROM Membres WHERE Email=N'zineb.elfassi@gmail.com');
    DECLARE @M6 INT = (SELECT Id FROM Membres WHERE Email=N'amine.tahiri@gmail.com');

    DECLARE @L_Mis INT     = (SELECT Id FROM Livres WHERE Titre=N'Les Misérables');
    DECLARE @L_HP1 INT     = (SELECT Id FROM Livres WHERE Titre=N'Harry Potter à l''école des sorciers');
    DECLARE @L_Etr INT     = (SELECT Id FROM Livres WHERE Titre=N'L''Étranger');
    DECLARE @L_LSA INT     = (SELECT Id FROM Livres WHERE Titre=N'Le Seigneur des Anneaux');
    DECLARE @L_1984 INT    = (SELECT Id FROM Livres WHERE Titre=N'1984');
    DECLARE @L_PP INT      = (SELECT Id FROM Livres WHERE Titre=N'Le Petit Prince');
    DECLARE @L_Crime INT   = (SELECT Id FROM Livres WHERE Titre=N'Crime et Châtiment');
    DECLARE @L_Cent INT    = (SELECT Id FROM Livres WHERE Titre=N'Cent ans de solitude');
    DECLARE @L_Meta INT    = (SELECT Id FROM Livres WHERE Titre=N'La Métamorphose');
    DECLARE @L_Peste INT   = (SELECT Id FROM Livres WHERE Titre=N'La Peste');
    DECLARE @L_Hobbit INT  = (SELECT Id FROM Livres WHERE Titre=N'Le Hobbit');
    DECLARE @L_Ger INT     = (SELECT Id FROM Livres WHERE Titre=N'Germinal');

    INSERT INTO Emprunts (MembreId, LivreId, DateEmprunt, DateEcheance, DateRetour, Statut) VALUES
    (@M1, @L_Mis,    DATEADD(day,-12,GETDATE()), DATEADD(day, 2,GETDATE()), NULL,                       N'Approuve'),
    (@M1, @L_HP1,    DATEADD(day, -5,GETDATE()), DATEADD(day, 9,GETDATE()), NULL,                       N'Approuve'),
    (@M1, @L_Etr,    DATEADD(day,-30,GETDATE()), DATEADD(day,-16,GETDATE()), DATEADD(day,-20,GETDATE()), N'Approuve'),
    (@M2, @L_LSA,    DATEADD(day, -8,GETDATE()), DATEADD(day, 6,GETDATE()), NULL,                       N'Approuve'),
    (@M2, @L_1984,   DATEADD(day,-25,GETDATE()), DATEADD(day,-11,GETDATE()), DATEADD(day,-10,GETDATE()), N'Approuve'),
    (@M3, @L_PP,     DATEADD(day, -3,GETDATE()), DATEADD(day,11,GETDATE()), NULL,                       N'Approuve'),
    (@M3, @L_Crime,  DATEADD(day, -7,GETDATE()), DATEADD(day, 7,GETDATE()), NULL,                       N'Approuve'),
    (@M4, @L_Cent,   DATEADD(day,-45,GETDATE()), DATEADD(day,-31,GETDATE()), DATEADD(day,-35,GETDATE()), N'Approuve'),
    (@M4, @L_Meta,   DATEADD(day, -2,GETDATE()), DATEADD(day,12,GETDATE()), NULL,                       N'Approuve'),
    (@M5, @L_Peste,  DATEADD(day,-10,GETDATE()), DATEADD(day, 4,GETDATE()), NULL,                       N'Approuve'),
    (@M6, @L_Hobbit, DATEADD(day,-60,GETDATE()), DATEADD(day,-46,GETDATE()), DATEADD(day,-50,GETDATE()), N'Approuve'),
    (@M6, @L_Ger,    DATEADD(day,-40,GETDATE()), DATEADD(day,-26,GETDATE()), DATEADD(day,-30,GETDATE()), N'Approuve');
END

-- ──────────────────────── NOTATIONS ────────────────────────
IF (SELECT COUNT(*) FROM Notations) = 0
BEGIN
    DECLARE @LN_Mis    INT = (SELECT Id FROM Livres WHERE Titre=N'Les Misérables');
    DECLARE @LN_PP     INT = (SELECT Id FROM Livres WHERE Titre=N'Le Petit Prince');
    DECLARE @LN_Sound  INT = (SELECT Id FROM Livres WHERE Titre=N'Soundjata ou l''épopée mandingue');
    DECLARE @LN_Etr    INT = (SELECT Id FROM Livres WHERE Titre=N'L''Étranger');
    DECLARE @LN_Enf    INT = (SELECT Id FROM Livres WHERE Titre=N'L''Enfant noir');

    INSERT INTO Notations (LivreId, Note, Commentaire, NomLecteur, DateNotation) VALUES
    (@LN_Mis, 5,    N'Un chef-d''œuvre absolu ! Hugo nous transporte dans une France sombre mais lumineuse à la fois.',                    N'Ibrahim Moussa',    DATEADD(day,-20,GETDATE())),
    (@LN_Mis, 5,    N'Impossible de lâcher ce livre. Jean Valjean est l''un des personnages les plus mémorables de toute la littérature.', N'Zineb El Fassi',    DATEADD(day,-15,GETDATE())),
    (@LN_Mis, 4,    N'Magnifique roman, un peu long par moments mais la profondeur des personnages est exceptionnelle.',                   N'Youssef Benali',    DATEADD(day,-10,GETDATE())),
    (@LN_PP,  5,    N'Un livre qu''on relit à tout âge et qui révèle toujours quelque chose de nouveau.',                                  N'Fatouma Mahamane',  DATEADD(day,-8,GETDATE())),
    (@LN_PP,  5,    N'Ce petit livre renferme une sagesse immense. À offrir et à relire sans modération.',                                 N'Amine Tahiri',      DATEADD(day,-5,GETDATE())),
    (@LN_Sound,5,   N'Enfin une épopée africaine à la hauteur de nos héros ! Soundjata Keïta méritait ce récit grandiose.',                N'Ramatou Oumarou',   DATEADD(day,-12,GETDATE())),
    (@LN_Sound,5,   N'Fier de notre histoire. Ce livre devrait être lu dans toutes les écoles d''Afrique de l''Ouest.',                    N'Ibrahim Moussa',    DATEADD(day,-7,GETDATE())),
    (@LN_Sound,4,   N'Une découverte extraordinaire. L''Empire du Mali raconté avec une beauté et une précision remarquables.',            N'Youssef Benali',    DATEADD(day,-3,GETDATE())),
    (@LN_Etr, 4,    N'Court mais d''une densité philosophique incroyable. Camus pose des questions qui ne nous quittent plus.',            N'Zineb El Fassi',    DATEADD(day,-18,GETDATE())),
    (@LN_Etr, 3,    N'Intéressant mais le personnage de Meursault est trop froid pour s''y attacher.',                                     N'Amine Tahiri',      DATEADD(day,-9,GETDATE())),
    (@LN_Enf, 5,    N'Ce livre m''a rappelé mon enfance au village. Camara Laye capture l''âme de l''Afrique avec une tendresse infinie.', N'Fatouma Mahamane',  DATEADD(day,-6,GETDATE())),
    (@LN_Enf, 5,    N'Un témoignage poignant sur les traditions africaines et la douleur de l''exil culturel. Indispensable.',             N'Ramatou Oumarou',   DATEADD(day,-2,GETDATE()));
END

-- ──────────────────────── GENRE-LIVRE ────────────────────────
-- Assigner des genres aux livres principaux
DECLARE @G_Roman INT      = (SELECT Id FROM Genres WHERE Nom=N'Roman');
DECLARE @G_Class INT      = (SELECT Id FROM Genres WHERE Nom=N'Classique');
DECLARE @G_Afri INT       = (SELECT Id FROM Genres WHERE Nom=N'Littérature africaine');
DECLARE @G_Philo INT      = (SELECT Id FROM Genres WHERE Nom=N'Philosophie');
DECLARE @G_SF INT         = (SELECT Id FROM Genres WHERE Nom=N'Science-fiction');
DECLARE @G_Fantasy INT    = (SELECT Id FROM Genres WHERE Nom=N'Fantasy');
DECLARE @G_Poesie INT     = (SELECT Id FROM Genres WHERE Nom=N'Poésie');
DECLARE @G_Theatre INT    = (SELECT Id FROM Genres WHERE Nom=N'Théâtre');
DECLARE @G_Conte INT      = (SELECT Id FROM Genres WHERE Nom=N'Conte');
DECLARE @G_Bio INT        = (SELECT Id FROM Genres WHERE Nom=N'Biographie');
DECLARE @G_Hist INT       = (SELECT Id FROM Genres WHERE Nom=N'Histoire');
DECLARE @G_Epo INT        = (SELECT Id FROM Genres WHERE Nom=N'Épopée');

IF NOT EXISTS (SELECT 1 FROM GenreLivre)
BEGIN
    -- Helper: insérer (titreLivre, idGenre) si pas existant
    INSERT INTO GenreLivre (GenresId, LivresId)
    SELECT g.Id, l.Id FROM (VALUES
        -- Classiques
        (N'Les Misérables', N'Roman'), (N'Les Misérables', N'Classique'),
        (N'Notre-Dame de Paris', N'Roman'), (N'Notre-Dame de Paris', N'Classique'),
        (N'Les Contemplations', N'Poésie'), (N'Les Contemplations', N'Classique'),
        (N'L''Étranger', N'Roman'), (N'L''Étranger', N'Philosophie'),
        (N'La Peste', N'Roman'), (N'La Peste', N'Philosophie'),
        (N'Le Mythe de Sisyphe', N'Philosophie'),
        (N'Le Petit Prince', N'Conte'), (N'Le Petit Prince', N'Philosophie'),
        (N'Vol de nuit', N'Roman'),
        (N'Madame Bovary', N'Roman'), (N'Madame Bovary', N'Classique'),
        (N'L''Éducation sentimentale', N'Roman'), (N'L''Éducation sentimentale', N'Classique'),
        (N'Cent ans de solitude', N'Roman'), (N'Cent ans de solitude', N'Fantasy'),
        (N'L''Amour aux temps du choléra', N'Roman'),
        (N'Le Seigneur des Anneaux', N'Fantasy'), (N'Le Seigneur des Anneaux', N'Épopée'),
        (N'Le Hobbit', N'Fantasy'),
        (N'Le Silmarillion', N'Fantasy'), (N'Le Silmarillion', N'Épopée'),
        (N'Harry Potter à l''école des sorciers', N'Fantasy'), (N'Harry Potter à l''école des sorciers', N'Roman'),
        (N'Harry Potter et la Chambre des Secrets', N'Fantasy'), (N'Harry Potter et la Chambre des Secrets', N'Roman'),
        (N'Harry Potter et le Prisonnier d''Azkaban', N'Fantasy'), (N'Harry Potter et le Prisonnier d''Azkaban', N'Roman'),
        (N'1984', N'Roman'), (N'1984', N'Science-fiction'),
        (N'La Ferme des animaux', N'Roman'), (N'La Ferme des animaux', N'Classique'),
        (N'Crime et Châtiment', N'Roman'), (N'Crime et Châtiment', N'Classique'),
        (N'L''Idiot', N'Roman'), (N'L''Idiot', N'Classique'),
        (N'Les Frères Karamazov', N'Roman'), (N'Les Frères Karamazov', N'Classique'), (N'Les Frères Karamazov', N'Philosophie'),
        (N'La Métamorphose', N'Roman'), (N'La Métamorphose', N'Classique'),
        (N'Le Procès', N'Roman'), (N'Le Procès', N'Classique'),
        (N'Germinal', N'Roman'), (N'Germinal', N'Classique'),
        (N'Nana', N'Roman'), (N'Nana', N'Classique'),
        (N'L''Assommoir', N'Roman'), (N'L''Assommoir', N'Classique'),
        (N'Le Tartuffe', N'Théâtre'), (N'Le Tartuffe', N'Classique'),
        (N'L''Avare', N'Théâtre'), (N'L''Avare', N'Classique'),
        -- Africains
        (N'Soundjata ou l''épopée mandingue', N'Épopée'), (N'Soundjata ou l''épopée mandingue', N'Histoire'), (N'Soundjata ou l''épopée mandingue', N'Littérature africaine'),
        (N'L''Empire du Mali', N'Histoire'), (N'L''Empire du Mali', N'Littérature africaine'),
        (N'Maïmouna', N'Roman'), (N'Maïmouna', N'Littérature africaine'),
        (N'Nini, mulâtresse du Sénégal', N'Roman'), (N'Nini, mulâtresse du Sénégal', N'Littérature africaine'),
        (N'Les Soleils des indépendances', N'Roman'), (N'Les Soleils des indépendances', N'Littérature africaine'),
        (N'Monnè, outrages et défis', N'Roman'), (N'Monnè, outrages et défis', N'Littérature africaine'),
        (N'Allah n''est pas obligé', N'Roman'), (N'Allah n''est pas obligé', N'Littérature africaine'),
        (N'Une vie de boy', N'Roman'), (N'Une vie de boy', N'Littérature africaine'),
        (N'Le Vieux Nègre et la médaille', N'Roman'), (N'Le Vieux Nègre et la médaille', N'Littérature africaine'),
        (N'L''Enfant noir', N'Biographie'), (N'L''Enfant noir', N'Littérature africaine'),
        (N'Le Regard du roi', N'Roman'), (N'Le Regard du roi', N'Littérature africaine'),
        (N'Dramouss', N'Roman'), (N'Dramouss', N'Littérature africaine'),
        (N'Les Bouts de bois de Dieu', N'Roman'), (N'Les Bouts de bois de Dieu', N'Littérature africaine'),
        (N'Xala', N'Roman'), (N'Xala', N'Littérature africaine'),
        (N'O Pays, mon beau peuple !', N'Roman'), (N'O Pays, mon beau peuple !', N'Littérature africaine'),
        (N'Mission terminée', N'Roman'), (N'Mission terminée', N'Littérature africaine'),
        (N'Le Pauvre Christ de Bomba', N'Roman'), (N'Le Pauvre Christ de Bomba', N'Littérature africaine'),
        (N'Perpétue et l''habitude du malheur', N'Roman'), (N'Perpétue et l''habitude du malheur', N'Littérature africaine'),
        (N'L''Aventure ambiguë', N'Roman'), (N'L''Aventure ambiguë', N'Philosophie'), (N'L''Aventure ambiguë', N'Littérature africaine'),
        (N'Les Gardiens du temple', N'Roman'), (N'Les Gardiens du temple', N'Littérature africaine'),
        (N'Une si longue lettre', N'Roman'), (N'Une si longue lettre', N'Littérature africaine'),
        (N'Un chant écarlate', N'Roman'), (N'Un chant écarlate', N'Littérature africaine'),
        (N'La Grève des bàttu', N'Roman'), (N'La Grève des bàttu', N'Littérature africaine'),
        (N'L''Appel des arènes', N'Roman'), (N'L''Appel des arènes', N'Littérature africaine'),
        (N'Sous l''orage', N'Roman'), (N'Sous l''orage', N'Littérature africaine'),
        (N'La Mort de Chaka', N'Théâtre'), (N'La Mort de Chaka', N'Histoire'), (N'La Mort de Chaka', N'Littérature africaine'),
        (N'Les Contes d''Amadou Koumba', N'Conte'), (N'Les Contes d''Amadou Koumba', N'Littérature africaine'),
        (N'Les Nouveaux Contes d''Amadou Koumba', N'Conte'), (N'Les Nouveaux Contes d''Amadou Koumba', N'Littérature africaine')
    ) AS v(LivreTitre, GenreNom)
    INNER JOIN Livres l ON l.Titre = v.LivreTitre
    INNER JOIN Genres g ON g.Nom = v.GenreNom;
END

PRINT N'Seeding terminé avec succès!';
SELECT 'Auteurs' AS Table_, COUNT(*) AS Lignes FROM Auteurs
UNION ALL SELECT 'Livres',  COUNT(*) FROM Livres
UNION ALL SELECT 'Membres', COUNT(*) FROM Membres
UNION ALL SELECT 'Emprunts',COUNT(*) FROM Emprunts
UNION ALL SELECT 'Genres',  COUNT(*) FROM Genres
UNION ALL SELECT 'Notations',COUNT(*) FROM Notations
UNION ALL SELECT 'GenreLivre',COUNT(*) FROM GenreLivre;
