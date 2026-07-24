using Gestion_Bibliotheque.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Bibliotheque.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // SQL Server (Azure) → applique les migrations ; SQLite (local) → crée la base si absente
            if (context.Database.IsSqlServer())
                await context.Database.MigrateAsync();
            else
                await context.Database.EnsureCreatedAsync();

            if (!await context.Auteurs.AnyAsync())
                await SeedClassiquesAsync(context);

            await SeedAfricainsAsync(context);
            await MettreAJourMembresAsync(context);
            await AjouterDescriptionsAsync(context);
            await SeedNotationsAsync(context);
            await SeedGenresAsync(context);
        }

        // ── Genres + assignation aux livres ──────────────────────────
        private static async Task SeedGenresAsync(ApplicationDbContext context)
        {
            if (await context.Genres.AnyAsync()) return;

            var genres = new List<Genre>
            {
                new() { Nom = "Roman",                Icone = "bi-book",            Couleur = "#6366f1", Description = "Fiction narrative longue explorant des personnages et des intrigues complexes." },
                new() { Nom = "Classique",            Icone = "bi-hourglass-split",  Couleur = "#8b5cf6", Description = "Œuvres littéraires reconnues comme fondamentales par leur valeur durable." },
                new() { Nom = "Littérature africaine",Icone = "bi-globe-africa",     Couleur = "#f97316", Description = "Œuvres d'auteurs africains reflétant les cultures, histoires et réalités du continent." },
                new() { Nom = "Philosophie",          Icone = "bi-lightbulb",        Couleur = "#0ea5e9", Description = "Réflexions sur l'existence, la connaissance, les valeurs et la raison." },
                new() { Nom = "Science-fiction",      Icone = "bi-rocket",           Couleur = "#7c3aed", Description = "Fiction explorant l'impact de la science et de la technologie sur l'avenir." },
                new() { Nom = "Fantasy",              Icone = "bi-magic",            Couleur = "#a855f7", Description = "Univers imaginaires avec magie, créatures fantastiques et épopées héroïques." },
                new() { Nom = "Policier / Thriller",  Icone = "bi-search",           Couleur = "#475569", Description = "Romans policiers, enquêtes criminelles et récits de suspense." },
                new() { Nom = "Poésie",               Icone = "bi-feather",          Couleur = "#ec4899", Description = "Expression artistique utilisant le rythme, la métaphore et la forme." },
                new() { Nom = "Théâtre",              Icone = "bi-mask",             Couleur = "#14b8a6", Description = "Textes dramatiques écrits pour être joués sur scène." },
                new() { Nom = "Conte",                Icone = "bi-stars",            Couleur = "#f59e0b", Description = "Récits courts, souvent traditionnels, transmettant une morale ou une sagesse." },
                new() { Nom = "Biographie",           Icone = "bi-person-badge",     Couleur = "#10b981", Description = "Récit de la vie réelle d'une personne rédigé par un tiers ou par elle-même." },
                new() { Nom = "Histoire",             Icone = "bi-clock-history",    Couleur = "#78716c", Description = "Ouvrages relatant des événements et périodes historiques." },
                new() { Nom = "Épopée",               Icone = "bi-shield-shaded",    Couleur = "#dc2626", Description = "Long poème ou récit narrant les exploits de héros légendaires." },
            };

            await context.Genres.AddRangeAsync(genres);
            await context.SaveChangesAsync();

            // Assignation intelligente par titre
            var map = new Dictionary<string, string[]>
            {
                ["Les Misérables"] = ["Roman", "Classique"],
                ["Notre-Dame de Paris"] = ["Roman", "Classique"],
                ["Les Contemplations"] = ["Poésie", "Classique"],
                ["L'Étranger"] = ["Roman", "Philosophie"],
                ["La Peste"] = ["Roman", "Philosophie"],
                ["Le Mythe de Sisyphe"] = ["Philosophie"],
                ["Le Petit Prince"] = ["Conte", "Philosophie"],
                ["Vol de nuit"] = ["Roman"],
                ["Madame Bovary"] = ["Roman", "Classique"],
                ["L'Éducation sentimentale"] = ["Roman", "Classique"],
                ["Cent ans de solitude"] = ["Roman", "Fantasy"],
                ["L'Amour aux temps du choléra"] = ["Roman"],
                ["Le Seigneur des Anneaux"] = ["Fantasy", "Épopée"],
                ["Le Hobbit"] = ["Fantasy"],
                ["Le Silmarillion"] = ["Fantasy", "Épopée"],
                ["Harry Potter à l'école des sorciers"] = ["Fantasy", "Roman"],
                ["Harry Potter et la Chambre des Secrets"] = ["Fantasy", "Roman"],
                ["Harry Potter et le Prisonnier d'Azkaban"] = ["Fantasy", "Roman"],
                ["1984"] = ["Roman", "Science-fiction"],
                ["La Ferme des animaux"] = ["Roman", "Classique"],
                ["Crime et Châtiment"] = ["Roman", "Classique"],
                ["L'Idiot"] = ["Roman", "Classique"],
                ["Les Frères Karamazov"] = ["Roman", "Classique", "Philosophie"],
                ["La Métamorphose"] = ["Roman", "Classique"],
                ["Le Procès"] = ["Roman", "Classique"],
                ["Germinal"] = ["Roman", "Classique"],
                ["Nana"] = ["Roman", "Classique"],
                ["L'Assommoir"] = ["Roman", "Classique"],
                ["Le Tartuffe"] = ["Théâtre", "Classique"],
                ["L'Avare"] = ["Théâtre", "Classique"],
                // Africains
                ["Soundjata ou l'épopée mandingue"] = ["Épopée", "Histoire", "Littérature africaine"],
                ["L'Empire du Mali"] = ["Histoire", "Littérature africaine"],
                ["Maïmouna"] = ["Roman", "Littérature africaine"],
                ["Nini, mulâtresse du Sénégal"] = ["Roman", "Littérature africaine"],
                ["Les Soleils des indépendances"] = ["Roman", "Littérature africaine"],
                ["Monnè, outrages et défis"] = ["Roman", "Littérature africaine"],
                ["Allah n'est pas obligé"] = ["Roman", "Littérature africaine"],
                ["Une vie de boy"] = ["Roman", "Littérature africaine"],
                ["Le Vieux Nègre et la médaille"] = ["Roman", "Littérature africaine"],
                ["L'Enfant noir"] = ["Biographie", "Littérature africaine"],
                ["Le Regard du roi"] = ["Roman", "Littérature africaine"],
                ["Dramouss"] = ["Roman", "Littérature africaine"],
                ["Les Bouts de bois de Dieu"] = ["Roman", "Littérature africaine"],
                ["Xala"] = ["Roman", "Littérature africaine"],
                ["O Pays, mon beau peuple !"] = ["Roman", "Littérature africaine"],
                ["Mission terminée"] = ["Roman", "Littérature africaine"],
                ["Le Pauvre Christ de Bomba"] = ["Roman", "Littérature africaine"],
                ["Perpétue et l'habitude du malheur"] = ["Roman", "Littérature africaine"],
                ["L'Aventure ambiguë"] = ["Roman", "Philosophie", "Littérature africaine"],
                ["Les Gardiens du temple"] = ["Roman", "Littérature africaine"],
                ["Une si longue lettre"] = ["Roman", "Littérature africaine"],
                ["Un chant écarlate"] = ["Roman", "Littérature africaine"],
                ["La Grève des bàttu"] = ["Roman", "Littérature africaine"],
                ["L'Appel des arènes"] = ["Roman", "Littérature africaine"],
                ["Sous l'orage"] = ["Roman", "Littérature africaine"],
                ["La Mort de Chaka"] = ["Théâtre", "Histoire", "Littérature africaine"],
                ["Les Contes d'Amadou Koumba"] = ["Conte", "Littérature africaine"],
                ["Les Nouveaux Contes d'Amadou Koumba"] = ["Conte", "Littérature africaine"],
            };

            var genreDict = genres.ToDictionary(g => g.Nom);
            foreach (var (titre, noms) in map)
            {
                var livre = await context.Livres.Include(l => l.Genres).FirstOrDefaultAsync(l => l.Titre == titre);
                if (livre == null || livre.Genres.Any()) continue;
                foreach (var nom in noms)
                    if (genreDict.TryGetValue(nom, out var g) && !livre.Genres.Contains(g))
                        livre.Genres.Add(g);
            }
            await context.SaveChangesAsync();
        }

        // ── Membres existants → noms Ouest-Africains ──────────────────
        private static async Task MettreAJourMembresAsync(ApplicationDbContext context)
        {
            var mapping = new Dictionary<string, (string Prenom, string Nom, string Email, string Tel)>
            {
                ["sophie.dupont@email.com"] = ("Fatouma", "Mahamane", "fatouma.mahamane@gmail.com", "+227 96-112233"),
                ["lucas.martin@email.com"] = ("Ibrahim", "Moussa", "ibrahim.moussa@gmail.com", "+227 96-445566"),
                ["emma.bernard@email.com"] = ("Ramatou", "Oumarou", "ramatou.oumarou@gmail.com", "+227 97-778899"),
                ["hugo.moreau@email.com"] = ("Youssef", "Benali", "youssef.benali@gmail.com", "+212 661-334455"),
                ["lea.petit@email.com"] = ("Zineb", "El Fassi", "zineb.elfassi@gmail.com", "+212 662-556677"),
                ["nathan.robert@email.com"] = ("Amine", "Tahiri", "amine.tahiri@gmail.com", "+212 663-889900"),
            };

            foreach (var (oldEmail, info) in mapping)
            {
                var m = await context.Membres.FirstOrDefaultAsync(x => x.Email == oldEmail);
                if (m != null)
                {
                    m.Prenom = info.Prenom; m.Nom = info.Nom;
                    m.Email = info.Email; m.Telephone = info.Tel;
                }
            }
            await context.SaveChangesAsync();
        }

        // ── Descriptions pour les livres phares ───────────────────────
        private static async Task AjouterDescriptionsAsync(ApplicationDbContext context)
        {
            var descriptions = new Dictionary<string, string>
            {
                ["Les Misérables"] =
                    "Chef-d'œuvre de Victor Hugo, ce roman monumental suit le parcours de Jean Valjean, ancien forçat cherchant la rédemption dans la France du XIXe siècle. À travers ses personnages inoubliables — Fantine, Cosette, Javert — Hugo brosse une fresque sociale et humaniste d'une puissance inégalée.",
                ["Notre-Dame de Paris"] =
                    "Roman gothique de Victor Hugo se déroulant au Moyen Âge, centré sur la cathédrale Notre-Dame de Paris. L'histoire tragique de Quasimodo, Esmeralda et Frollo explore les thèmes de la beauté, de la difformité et de la passion dans une société cruelle et superstitieuse.",
                ["L'Étranger"] =
                    "Premier roman d'Albert Camus, publié en 1942. Meursault, un Français d'Algérie, tue un Arabe sur une plage sans raison apparente. À travers ce personnage indifférent au monde, Camus explore les fondements de la philosophie de l'absurde.",
                ["La Peste"] =
                    "Allégorie puissante d'Albert Camus sur la résistance collective face au mal. La ville d'Oran est frappée par une épidémie de peste. Le docteur Rieux et ses compagnons luttent avec courage et solidarité. Roman fondateur de l'humanisme camusien.",
                ["Le Petit Prince"] =
                    "Conte philosophique et poétique d'Antoine de Saint-Exupéry, l'un des livres les plus lus au monde. Un aviateur rencontre un petit prince venu d'une autre planète, porteur de leçons sur l'amour, l'amitié et le sens de la vie. « On ne voit bien qu'avec le cœur. »",
                ["1984"] =
                    "Dystopie visionnaire de George Orwell décrivant un régime totalitaire où Big Brother surveille tout. Winston Smith, employé du Parti, tente une rébellion désespérée contre le système. Une œuvre incontournable sur la surveillance, la manipulation et la liberté.",
                ["La Ferme des animaux"] =
                    "Fable politique de George Orwell, satire acérée du totalitarisme soviétique. Les animaux d'une ferme se révoltent contre leur maître humain pour instaurer une société égalitaire — qui dérive rapidement vers une nouvelle dictature. « Tous les animaux sont égaux, mais certains le sont plus que d'autres. »",
                ["Crime et Châtiment"] =
                    "Roman psychologique de Fiodor Dostoïevski suivant Raskolnikov, un étudiant désargenté qui assassine une vieille prêteuse sur gages. L'auteur plonge dans les méandres de la culpabilité, de la rédemption et de la souffrance humaine avec une profondeur psychologique inégalée.",
                ["La Métamorphose"] =
                    "Nouvelle emblématique de Franz Kafka. Gregor Samsa se réveille un matin transformé en insecte géant. À travers cette situation absurde, Kafka interroge l'aliénation moderne, les rapports familiaux et l'identité. Un texte fondateur de la littérature du XXe siècle.",
                ["Le Seigneur des Anneaux"] =
                    "Épopée fantastique de J.R.R. Tolkien considérée comme le fondement de la fantasy moderne. Frodon Sacquet et la Communauté de l'Anneau entreprennent un voyage périlleux pour détruire l'Anneau Unique et vaincre le Seigneur des Ténèbres Sauron en Mordor.",
                ["Harry Potter à l'école des sorciers"] =
                    "Premier tome de la saga Harry Potter de J.K. Rowling. Un orphelin découvre le jour de ses 11 ans qu'il est sorcier et entre à l'école de sorcellerie Poudlard. Début d'une aventure extraordinaire mêlant magie, amitié et combat contre le mal.",
                ["Germinal"] =
                    "Roman naturaliste d'Émile Zola, le plus puissant des Rougon-Macquart. Étienne Lantier arrive dans les mines du Nord et organise la grève des mineurs. Une fresque sombre et humaine sur la misère ouvrière, la lutte des classes et l'espoir révolutionnaire.",
                // Africains
                ["Soundjata ou l'épopée mandingue"] =
                    "Récit épique de Djibril Tamsir Niane retraçant la vie de Soundjata Keïta, fondateur de l'Empire du Mali au XIIIe siècle. De son enfance difficile à sa victoire sur le roi Soumaoro Kanté, cette épopée est le symbole de la grandeur des civilisations africaines précoloniales.",
                ["Les Soleils des indépendances"] =
                    "Roman majeur d'Ahmadou Kourouma, pionnier de la littérature africaine moderne. Fama, prince Malinké déchu, erre dans une Afrique postcoloniale décevante. Kourouma forge un français africain unique pour dénoncer les désillusions des indépendances avec humour et amertume.",
                ["L'Enfant noir"] =
                    "Autobiographie poétique de Camara Laye évoquant son enfance en Guinée dans les années 1940. Un témoignage bouleversant sur les traditions africaines, la famille, et le déchirement causé par l'éducation coloniale qui l'éloigne peu à peu de ses racines.",
                ["Une vie de boy"] =
                    "Roman satirique de Ferdinand Oyono racontant la vie de Toundi, boy au service d'un commandant colonial au Cameroun. À travers son regard naïf, Oyono dénonce avec une ironie cinglante les hypocrisies et les violences du système colonial français.",
                ["Maïmouna"] =
                    "Roman d'Abdoulaye Sadji narrant le destin d'une jeune fille sénégalaise venue de la campagne à Dakar. Face aux mirages de la ville et aux traditions qui l'enchaînent, Maïmouna incarne le conflit entre modernité et valeurs ancestrales dans l'Afrique colonisée.",
                ["L'Aventure ambiguë"] =
                    "Roman philosophique de Cheikh Hamidou Kane à travers le personnage de Samba Diallo, arraché à son école coranique pour étudier en France. Une méditation profonde sur le déchirement identitaire entre la tradition africaine et la modernité occidentale.",
                ["Une si longue lettre"] =
                    "Épistolaire de Mariama Bâ, Prix Noma 1980. Ramatoulaye écrit à son amie Aïssatou après le décès de son mari qui l'a abandonnée pour une seconde épouse. Un cri de femme contre la polygamie et pour l'émancipation féminine en Afrique.",
                ["Sous l'orage"] =
                    "Roman de Seydou Badian confrontant tradition et modernité dans le Mali colonial. Kany, jeune fille instruite, refuse le mariage arrangé que lui impose son père. Un plaidoyer pour la liberté de la femme africaine et pour une modernisation respectueuse des valeurs.",

                // Harry Potter
                ["Harry Potter et la Chambre des Secrets"] =
                    "Deuxième tome de la saga Harry Potter. Harry retourne à Poudlard pour sa deuxième année, mais une mystérieuse malédiction pétrifie les élèves et une voix menaçante hante les couloirs du château. La Chambre des Secrets a été rouverte.",
                ["Harry Potter et le Prisonnier d'Azkaban"] =
                    "Troisième tome de la saga Harry Potter. Harry apprend que Sirius Black, dangereux sorcier évadé de la prison d'Azkaban, le recherche. Entre les gardiens d'Azkaban et les secrets de son passé, Harry devra découvrir la vérité.",

                // Tolkien
                ["Le Hobbit"] =
                    "Prélude au Seigneur des Anneaux de J.R.R. Tolkien. Bilbon Sacquet, un hobbit tranquille, est entraîné par le magicien Gandalf et treize nains dans une aventure épique pour reconquérir le trésor de la montagne Solitaire, gardé par le dragon Smaug.",
                ["Le Silmarillion"] =
                    "Recueil mythologique de J.R.R. Tolkien, publié à titre posthume. Il retrace la cosmogonie et les grands mythes de la Terre du Milieu : la création du monde, les guerres des Elfes et des Valar contre Morgoth, et les origines de l'Anneau Unique.",

                // Hugo
                ["Les Contemplations"] =
                    "Recueil poétique de Victor Hugo, considéré comme son chef-d'œuvre lyrique. Divisé en deux parties (Autrefois / Aujourd'hui), il retrace la vie intérieure du poète, entre bonheur et deuil, notamment la noyade de sa fille Léopoldine. Une méditation sur l'amour, la nature et la mort.",

                // Saint-Exupéry
                ["Vol de nuit"] =
                    "Roman d'Antoine de Saint-Exupéry inspiré de son expérience de pilote de l'Aéropostale. Rivière, directeur des vols de nuit en Amérique du Sud, incarne l'exigence et la rigueur face au danger. Une réflexion sur la grandeur humaine et le sacrifice au nom d'une mission.",

                // Camus
                ["Le Mythe de Sisyphe"] =
                    "Essai philosophique d'Albert Camus fondateur de la philosophie de l'absurde. En partant du mythe de Sisyphe condamné à rouler éternellement son rocher, Camus interroge le sens de l'existence et affirme qu'il faut imaginer Sisyphe heureux — révolté mais lucide.",

                // Flaubert
                ["Madame Bovary"] =
                    "Chef-d'œuvre de Gustave Flaubert et fondement du réalisme français. Emma Bovary, épouse d'un médecin de campagne ennuyeux, rêve de passion et de luxe. Ses aventures adultères la mènent à la ruine et à la tragédie. Un portrait implacable du romantisme illusoire.",
                ["L'Éducation sentimentale"] =
                    "Roman de Gustave Flaubert suivant Frédéric Moreau, jeune homme de province arrivé à Paris, épris d'une femme mariée. À travers ses désillusions amoureuses et politiques sur fond de révolution de 1848, Flaubert peint avec lucidité l'échec d'une génération.",

                // García Márquez
                ["Cent ans de solitude"] =
                    "Chef-d'œuvre de Gabriel García Márquez et pilier du réalisme magique. La saga de la famille Buendía dans la ville imaginaire de Macondo, sur six générations. Prix Nobel de littérature 1982. Un roman où le quotidien et le merveilleux se fondent en une fresque humaine inoubliable.",
                ["L'Amour aux temps du choléra"] =
                    "Roman de Gabriel García Márquez, hymne à l'amour qui défie le temps et la mort. Fermina Daza et Florentino Ariza attendent plus de cinquante ans pour se retrouver. Une histoire d'amour obstiné et sublime sur fond de Caraïbes et d'épidémie.",

                // Dostoïevski
                ["L'Idiot"] =
                    "Roman de Fiodor Dostoïevski mettant en scène le prince Mychkine, homme d'une bonté et d'une pureté absolues — « idiot » pour la société russe. À Saint-Pétersbourg, sa présence révèle la vanité, l'orgueil et la violence des hommes. Une réflexion sur la sainteté dans un monde corrompu.",
                ["Les Frères Karamazov"] =
                    "Dernier grand roman de Dostoïevski, considéré comme son testament spirituel. Trois frères aux caractères opposés — le sensuel Dmitri, l'intellectuel Ivan et le mystique Aliocha — sont réunis par le meurtre de leur père. Un procès judiciaire et métaphysique sur la foi, la liberté et la culpabilité.",

                // Kafka
                ["Le Procès"] =
                    "Roman inachevé de Franz Kafka, publié à titre posthume. Josef K. est arrêté sans raison et poursuivi par un tribunal invisible et kafkaïen. Allégorie du pouvoir absurde et oppressif, de la culpabilité inexplicable et de l'impuissance de l'individu face à la bureaucratie.",

                // Zola
                ["Nana"] =
                    "Roman d'Émile Zola appartenant aux Rougon-Macquart. Nana, fille de l'Assommoir, devient une grande courtisane parisienne qui ruine et détruit les hommes qui l'entourent. Zola peint avec fougue la corruption des mœurs sous le Second Empire.",
                ["L'Assommoir"] =
                    "Roman naturaliste d'Émile Zola, l'un des plus puissants des Rougon-Macquart. Gervaise, blanchisseuse courageuse dans les faubourgs de Paris, voit sa vie détruite par l'alcool et la misère. Un tableau saisissant de la condition ouvrière au XIXe siècle.",

                // Molière
                ["Le Tartuffe"] =
                    "Comédie de Molière en cinq actes, scandale de son époque. Orgon, bourgeois naïf, tombe sous l'emprise de Tartuffe, faux dévot hypocrite qui convoite ses biens et sa femme. Une satire cinglante du fanatisme religieux et de la crédulité. « Couvrez ce sein que je ne saurais voir. »",
                ["L'Avare"] =
                    "Comédie de Molière en cinq actes. Harpagon, vieillard obsédé par son or, s'oppose aux amours de ses enfants et veut leur imposer des mariages intéressés. La fameuse scène de la cassette (« Au voleur ! Au voleur ! ») est l'un des moments les plus célèbres du théâtre français.",

                // Africains complémentaires
                ["L'Empire du Mali"] =
                    "Ouvrage historique de Djibril Tamsir Niane retraçant la grandeur de l'Empire du Mali médiéval. À travers les sources orales griots et les chroniques, l'auteur restitue l'organisation politique, économique et culturelle d'un empire qui fut l'un des plus puissants d'Afrique.",
                ["Nini, mulâtresse du Sénégal"] =
                    "Roman d'Abdoulaye Sadji décrivant le destin de Nini, jeune métisse du Sénégal qui renie ses origines africaines pour s'identifier à la France coloniale. Un portrait poignant des aliénations culturelles et raciales dans l'Afrique colonisée.",
                ["Monnè, outrages et défis"] =
                    "Roman d'Ahmadou Kourouma narrant la longue résistance du roi Djigui Keïta face à la colonisation française dans un village du Sahel. Avec son français africanisé si particulier, Kourouma analyse les compromis humiliants et les « monnès » (outrages) subis par les souverains africains.",
                ["Allah n'est pas obligé"] =
                    "Roman d'Ahmadou Kourouma racontant le parcours de Birahima, enfant-soldat errant dans les guerres civiles d'Afrique de l'Ouest. Avec un argot cru et une ironie dévastratrice, le roman dénonce la violence politique et le destin des enfants pris dans les conflits armés.",
                ["Le Vieux Nègre et la médaille"] =
                    "Roman de Ferdinand Oyono. Meka, vieil homme qui a sacrifié ses fils à la France coloniale, reçoit une médaille au cours d'une cérémonie officielle. Mais cette récompense symbolique cache le mépris profond du colonisateur pour les colonisés. Une satire acérée de l'hypocrisie coloniale.",
                ["Le Regard du roi"] =
                    "Roman de Camara Laye mêlant réalisme et onirisme. Clarence, Européen désargenté en Afrique, cherche à être reçu par un roi mystérieux. Son voyage initiatique à travers un continent imaginaire est une méditation sur l'humilité, la grâce et la rencontre de l'Autre.",
                ["Dramouss"] =
                    "Suite autobiographique de Camara Laye. De retour en Guinée après ses études en France, le narrateur découvre un pays transformé par la dictature de Sékou Touré. Un témoignage courageux sur la désillusion politique et la trahison des idéaux d'indépendance.",
                ["Les Bouts de bois de Dieu"] =
                    "Roman d'Ousmane Sembène, fresque monumentale de la grève des cheminots du Dakar-Niger en 1947-1948. Des travailleurs africains luttent contre l'administration coloniale pour l'égalité des droits. Un hymne à la solidarité ouvrière et à la dignité africaine.",
                ["Xala"] =
                    "Roman satirique d'Ousmane Sembène. El Hadji, riche commerçant sénégalais, est frappé d'impuissance (xala) le soir de son troisième mariage. Une satire mordante de la bourgeoisie africaine postcoloniale qui imite les colonisateurs et oublie le peuple.",
                ["O Pays, mon beau peuple !"] =
                    "Roman d'Ousmane Sembène. Oumar Faye revient au Sénégal avec une femme blanche et des idées progressistes. Confronté aux traditions et aux intérêts des colons, il tente de moderniser l'agriculture et l'organisation sociale de sa communauté. Un portrait de la résistance et du changement.",
                ["Mission terminée"] =
                    "Roman de Mongo Beti. Jean-Marie Medza revient dans son village après un échec au baccalauréat et se voit confier la mission de ramener une jeune femme fugueuse. Une satire douce-amère des sociétés africaines en transition entre tradition et modernité coloniale.",
                ["Le Pauvre Christ de Bomba"] =
                    "Roman de Mongo Beti. Un missionnaire catholique entreprend une tournée de rechristianisation dans une région du Cameroun. Vu à travers les yeux de son jeune boy Denis, ce voyage révèle l'échec et l'hypocrisie de la mission coloniale et religieuse.",
                ["Perpétue et l'habitude du malheur"] =
                    "Roman de Mongo Beti. Essola enquête sur la mort mystérieuse de sa sœur Perpétue dans le Cameroun post-indépendance. Une peinture sombre d'un pays où la dictature a remplacé le colonialisme, et où les femmes restent les premières victimes.",
                ["Les Gardiens du temple"] =
                    "Roman de Cheikh Hamidou Kane, suite à L'Aventure ambiguë. Retour au Sénégal contemporain où le narrateur observe les tensions entre tradition islamique et modernité occidentale. Une réflexion sur l'identité africaine face aux défis du monde actuel.",
                ["Un chant écarlate"] =
                    "Roman de Mariama Bâ explorant le mariage mixte entre Ousmane, Sénégalais, et Mireille, Française. Sous la pression familiale et sociale, Ousmane abandonne Mireille pour épouser une Sénégalaise. Un roman sur le choc des cultures, le déracinement et la trahison affective.",
                ["La Grève des bàttu"] =
                    "Roman d'Aminata Sow Fall. À Dakar, le gouvernement décide de chasser les mendiants de la ville pour améliorer l'image du pays. Mais les mendiants font la grève des bénédictions. Un roman sur la solidarité, la dignité et les hypocrisies de la modernité africaine.",
                ["L'Appel des arènes"] =
                    "Roman d'Aminata Sow Fall. Nalla, adolescent de la bourgeoisie dakaroise, se passionne pour la lutte sénégalaise malgré l'opposition de ses parents. Une méditation sur les tensions entre tradition populaire et éducation à l'occidentale dans le Sénégal contemporain.",
                ["La Mort de Chaka"] =
                    "Pièce de théâtre de Seydou Badian retraçant les dernières heures de Chaka Zulu, roi zoulou assassiné par ses frères en 1828. Dialogue entre Chaka mourant et ses assassins, ce drame est une réflexion sur le pouvoir, la trahison et le sacrifice au service de son peuple.",
                ["Les Contes d'Amadou Koumba"] =
                    "Recueil de contes traditionnels de Birago Diop, transcrits à partir des récits de Amadou Koumba N'Gom, griot de sa famille. Ces contes wolofs mêlent animaux, génies et humains pour transmettre sagesse et valeurs de la société sénégalaise. Un trésor de la littérature orale africaine.",
                ["Les Nouveaux Contes d'Amadou Koumba"] =
                    "Suite du premier recueil de Birago Diop. De nouveaux contes issus de la tradition orale sénégalaise, avec les mêmes personnages récurrents — le lièvre rusé, l'hyène vorace — qui incarnent les vices et vertus de l'humanité. La poésie de Diop transcende le conte pour en faire une œuvre littéraire à part entière.",
            };

            foreach (var (titre, desc) in descriptions)
            {
                var livre = await context.Livres.FirstOrDefaultAsync(l => l.Titre == titre);
                if (livre != null && string.IsNullOrEmpty(livre.Description))
                {
                    livre.Description = desc;
                }
            }
            await context.SaveChangesAsync();
        }

        // ── Notations de démonstration ────────────────────────────────
        private static async Task SeedNotationsAsync(ApplicationDbContext context)
        {
            if (await context.Notations.AnyAsync()) return;

            var livresMisere = await context.Livres.FirstOrDefaultAsync(l => l.Titre == "Les Misérables");
            var livrePetitPrinc = await context.Livres.FirstOrDefaultAsync(l => l.Titre == "Le Petit Prince");
            var livreSoundj = await context.Livres.FirstOrDefaultAsync(l => l.Titre == "Soundjata ou l'épopée mandingue");
            var livreEtranger = await context.Livres.FirstOrDefaultAsync(l => l.Titre == "L'Étranger");
            var livreEnfantNoir = await context.Livres.FirstOrDefaultAsync(l => l.Titre == "L'Enfant noir");

            var notations = new List<Notation>();

            if (livresMisere != null)
            {
                notations.AddRange(new[]
                {
                    new Notation { LivreId = livresMisere.Id, Note = 5, NomLecteur = "Ibrahim Moussa",    Commentaire = "Un chef-d'œuvre absolu ! Hugo nous transporte dans une France sombre mais lumineuse à la fois.", DateNotation = DateTime.Now.AddDays(-20) },
                    new Notation { LivreId = livresMisere.Id, Note = 5, NomLecteur = "Zineb El Fassi",    Commentaire = "Impossible de lâcher ce livre. Jean Valjean est l'un des personnages les plus mémorables de toute la littérature.", DateNotation = DateTime.Now.AddDays(-15) },
                    new Notation { LivreId = livresMisere.Id, Note = 4, NomLecteur = "Youssef Benali",    Commentaire = "Magnifique roman, un peu long par moments mais la profondeur des personnages est exceptionnelle.", DateNotation = DateTime.Now.AddDays(-10) },
                });
            }
            if (livrePetitPrinc != null)
            {
                notations.AddRange(new[]
                {
                    new Notation { LivreId = livrePetitPrinc.Id, Note = 5, NomLecteur = "Fatouma Mahamane", Commentaire = "Un livre qu'on relit à tout âge et qui révèle toujours quelque chose de nouveau. « On ne voit bien qu'avec le cœur ».", DateNotation = DateTime.Now.AddDays(-8) },
                    new Notation { LivreId = livrePetitPrinc.Id, Note = 5, NomLecteur = "Amine Tahiri",     Commentaire = "Ce petit livre renferme une sagesse immense. À offrir et à relire sans modération.", DateNotation = DateTime.Now.AddDays(-5) },
                });
            }
            if (livreSoundj != null)
            {
                notations.AddRange(new[]
                {
                    new Notation { LivreId = livreSoundj.Id, Note = 5, NomLecteur = "Ramatou Oumarou",  Commentaire = "Enfin une épopée africaine à la hauteur de nos héros ! Soundjata Keïta méritait ce récit grandiose.", DateNotation = DateTime.Now.AddDays(-12) },
                    new Notation { LivreId = livreSoundj.Id, Note = 5, NomLecteur = "Ibrahim Moussa",   Commentaire = "Fier de notre histoire. Ce livre devrait être lu dans toutes les écoles d'Afrique de l'Ouest.", DateNotation = DateTime.Now.AddDays(-7) },
                    new Notation { LivreId = livreSoundj.Id, Note = 4, NomLecteur = "Youssef Benali",   Commentaire = "Une découverte extraordinaire. L'Empire du Mali raconté avec une beauté et une précision remarquables.", DateNotation = DateTime.Now.AddDays(-3) },
                });
            }
            if (livreEtranger != null)
            {
                notations.AddRange(new[]
                {
                    new Notation { LivreId = livreEtranger.Id, Note = 4, NomLecteur = "Zineb El Fassi",    Commentaire = "Court mais d'une densité philosophique incroyable. Camus pose des questions qui ne nous quittent plus.", DateNotation = DateTime.Now.AddDays(-18) },
                    new Notation { LivreId = livreEtranger.Id, Note = 3, NomLecteur = "Amine Tahiri",      Commentaire = "Intéressant mais le personnage de Meursault est trop froid pour s'y attacher. Le message philosophique est fort.", DateNotation = DateTime.Now.AddDays(-9) },
                });
            }
            if (livreEnfantNoir != null)
            {
                notations.AddRange(new[]
                {
                    new Notation { LivreId = livreEnfantNoir.Id, Note = 5, NomLecteur = "Fatouma Mahamane", Commentaire = "Ce livre m'a rappelé mon enfance au village. Camara Laye capture l'âme de l'Afrique avec une tendresse infinie.", DateNotation = DateTime.Now.AddDays(-6) },
                    new Notation { LivreId = livreEnfantNoir.Id, Note = 5, NomLecteur = "Ramatou Oumarou",  Commentaire = "Un témoignage poignant sur les traditions africaines et la douleur de l'exil culturel. Indispensable.", DateNotation = DateTime.Now.AddDays(-2) },
                });
            }

            if (notations.Any())
            {
                await context.Notations.AddRangeAsync(notations);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedClassiquesAsync(ApplicationDbContext context)
        {
            // ── Auteurs ──────────────────────────────────────────────────
            var auteurs = new List<Auteur>
            {
                new() { Nom = "Hugo",            Prenom = "Victor",          Nationalite = "Française" },
                new() { Nom = "Camus",           Prenom = "Albert",          Nationalite = "Française" },
                new() { Nom = "de Saint-Exupéry",Prenom = "Antoine",         Nationalite = "Française" },
                new() { Nom = "Flaubert",        Prenom = "Gustave",         Nationalite = "Française" },
                new() { Nom = "García Márquez",  Prenom = "Gabriel",         Nationalite = "Colombienne" },
                new() { Nom = "Tolkien",         Prenom = "J.R.R.",          Nationalite = "Britannique" },
                new() { Nom = "Rowling",         Prenom = "J.K.",            Nationalite = "Britannique" },
                new() { Nom = "Orwell",          Prenom = "George",          Nationalite = "Britannique" },
                new() { Nom = "Dostoïevski",     Prenom = "Fiodor",          Nationalite = "Russe" },
                new() { Nom = "Kafka",           Prenom = "Franz",           Nationalite = "Autrichienne" },
                new() { Nom = "Zola",            Prenom = "Émile",           Nationalite = "Française" },
                new() { Nom = "Molière",         Prenom = "Jean-Baptiste",   Nationalite = "Française" },
            };

            await context.Auteurs.AddRangeAsync(auteurs);
            await context.SaveChangesAsync();

            var hugo = auteurs[0]; var camus = auteurs[1];
            var stex = auteurs[2]; var flaubert = auteurs[3];
            var marquez = auteurs[4]; var tolkien = auteurs[5];
            var rowling = auteurs[6]; var orwell = auteurs[7];
            var dosto = auteurs[8]; var kafka = auteurs[9];
            var zola = auteurs[10]; var moliere = auteurs[11];

            var livres = new List<Livre>
            {
                new() { Titre = "Les Misérables",               ISBN = "978-2-07-040850-4", AnneePublication = 1862, AuteurId = hugo.Id },
                new() { Titre = "Notre-Dame de Paris",          ISBN = "978-2-07-036839-6", AnneePublication = 1831, AuteurId = hugo.Id },
                new() { Titre = "Les Contemplations",           ISBN = "978-2-07-036822-8", AnneePublication = 1856, AuteurId = hugo.Id },
                new() { Titre = "L'Étranger",                   ISBN = "978-2-07-036024-6", AnneePublication = 1942, AuteurId = camus.Id },
                new() { Titre = "La Peste",                     ISBN = "978-2-07-036067-3", AnneePublication = 1947, AuteurId = camus.Id },
                new() { Titre = "Le Mythe de Sisyphe",          ISBN = "978-2-07-032288-6", AnneePublication = 1942, AuteurId = camus.Id },
                new() { Titre = "Le Petit Prince",              ISBN = "978-2-07-040850-1", AnneePublication = 1943, AuteurId = stex.Id },
                new() { Titre = "Vol de nuit",                  ISBN = "978-2-07-036137-3", AnneePublication = 1931, AuteurId = stex.Id },
                new() { Titre = "Madame Bovary",                ISBN = "978-2-07-036338-4", AnneePublication = 1857, AuteurId = flaubert.Id },
                new() { Titre = "L'Éducation sentimentale",     ISBN = "978-2-07-036499-2", AnneePublication = 1869, AuteurId = flaubert.Id },
                new() { Titre = "Cent ans de solitude",         ISBN = "978-2-02-019278-7", AnneePublication = 1967, AuteurId = marquez.Id },
                new() { Titre = "L'Amour aux temps du choléra", ISBN = "978-2-02-009292-2", AnneePublication = 1985, AuteurId = marquez.Id },
                new() { Titre = "Le Seigneur des Anneaux",      ISBN = "978-2-26-702727-5", AnneePublication = 1954, AuteurId = tolkien.Id },
                new() { Titre = "Le Hobbit",                    ISBN = "978-2-26-702397-0", AnneePublication = 1937, AuteurId = tolkien.Id },
                new() { Titre = "Le Silmarillion",              ISBN = "978-2-26-702560-8", AnneePublication = 1977, AuteurId = tolkien.Id },
                new() { Titre = "Harry Potter à l'école des sorciers",   ISBN = "978-2-07-054090-1", AnneePublication = 1997, AuteurId = rowling.Id },
                new() { Titre = "Harry Potter et la Chambre des Secrets", ISBN = "978-2-07-054091-8", AnneePublication = 1998, AuteurId = rowling.Id },
                new() { Titre = "Harry Potter et le Prisonnier d'Azkaban",ISBN = "978-2-07-054092-5", AnneePublication = 1999, AuteurId = rowling.Id },
                new() { Titre = "1984",                         ISBN = "978-2-07-036822-1", AnneePublication = 1949, AuteurId = orwell.Id },
                new() { Titre = "La Ferme des animaux",         ISBN = "978-2-07-036126-7", AnneePublication = 1945, AuteurId = orwell.Id },
                new() { Titre = "Crime et Châtiment",           ISBN = "978-2-07-040850-9", AnneePublication = 1866, AuteurId = dosto.Id },
                new() { Titre = "L'Idiot",                      ISBN = "978-2-07-036880-8", AnneePublication = 1869, AuteurId = dosto.Id },
                new() { Titre = "Les Frères Karamazov",         ISBN = "978-2-07-036822-3", AnneePublication = 1880, AuteurId = dosto.Id },
                new() { Titre = "La Métamorphose",              ISBN = "978-2-07-036055-0", AnneePublication = 1915, AuteurId = kafka.Id },
                new() { Titre = "Le Procès",                    ISBN = "978-2-07-036028-4", AnneePublication = 1925, AuteurId = kafka.Id },
                new() { Titre = "Germinal",                     ISBN = "978-2-07-040850-2", AnneePublication = 1885, AuteurId = zola.Id },
                new() { Titre = "Nana",                         ISBN = "978-2-07-036037-6", AnneePublication = 1880, AuteurId = zola.Id },
                new() { Titre = "L'Assommoir",                  ISBN = "978-2-07-036128-1", AnneePublication = 1877, AuteurId = zola.Id },
                new() { Titre = "Le Tartuffe",                  ISBN = "978-2-07-036039-0", AnneePublication = 1664, AuteurId = moliere.Id },
                new() { Titre = "L'Avare",                      ISBN = "978-2-07-036041-3", AnneePublication = 1668, AuteurId = moliere.Id },
            };

            await context.Livres.AddRangeAsync(livres);
            await context.SaveChangesAsync();

            // ── Membres (noms Nigériens + Marocains) ─────────────────────
            var membres = new List<Membre>
            {
                new() { Nom = "Mahamane",  Prenom = "Fatouma",  Email = "fatouma.mahamane@gmail.com", Telephone = "+227 96-112233" },
                new() { Nom = "Moussa",    Prenom = "Ibrahim",  Email = "ibrahim.moussa@gmail.com",   Telephone = "+227 96-445566" },
                new() { Nom = "Oumarou",   Prenom = "Ramatou",  Email = "ramatou.oumarou@gmail.com",  Telephone = "+227 97-778899" },
                new() { Nom = "Benali",    Prenom = "Youssef",  Email = "youssef.benali@gmail.com",   Telephone = "+212 661-334455" },
                new() { Nom = "El Fassi",  Prenom = "Zineb",    Email = "zineb.elfassi@gmail.com",    Telephone = "+212 662-556677" },
                new() { Nom = "Tahiri",    Prenom = "Amine",    Email = "amine.tahiri@gmail.com",     Telephone = "+212 663-889900" },
            };

            await context.Membres.AddRangeAsync(membres);
            await context.SaveChangesAsync();

            var today = DateTime.Today;
            var emprunts = new List<Emprunt>
            {
                new() { MembreId = membres[0].Id, LivreId = livres[0].Id,  DateEmprunt = today.AddDays(-12), DateRetour = null },
                new() { MembreId = membres[0].Id, LivreId = livres[15].Id, DateEmprunt = today.AddDays(-5),  DateRetour = null },
                new() { MembreId = membres[0].Id, LivreId = livres[3].Id,  DateEmprunt = today.AddDays(-30), DateRetour = today.AddDays(-20) },
                new() { MembreId = membres[1].Id, LivreId = livres[12].Id, DateEmprunt = today.AddDays(-8),  DateRetour = null },
                new() { MembreId = membres[1].Id, LivreId = livres[18].Id, DateEmprunt = today.AddDays(-25), DateRetour = today.AddDays(-10) },
                new() { MembreId = membres[2].Id, LivreId = livres[6].Id,  DateEmprunt = today.AddDays(-3),  DateRetour = null },
                new() { MembreId = membres[2].Id, LivreId = livres[20].Id, DateEmprunt = today.AddDays(-7),  DateRetour = null },
                new() { MembreId = membres[3].Id, LivreId = livres[10].Id, DateEmprunt = today.AddDays(-45), DateRetour = today.AddDays(-35) },
                new() { MembreId = membres[3].Id, LivreId = livres[23].Id, DateEmprunt = today.AddDays(-2),  DateRetour = null },
                new() { MembreId = membres[4].Id, LivreId = livres[4].Id,  DateEmprunt = today.AddDays(-10), DateRetour = null },
                new() { MembreId = membres[5].Id, LivreId = livres[13].Id, DateEmprunt = today.AddDays(-60), DateRetour = today.AddDays(-50) },
                new() { MembreId = membres[5].Id, LivreId = livres[25].Id, DateEmprunt = today.AddDays(-40), DateRetour = today.AddDays(-30) },
            };

            await context.Emprunts.AddRangeAsync(emprunts);
            await context.SaveChangesAsync();
        }

        private static async Task SeedAfricainsAsync(ApplicationDbContext context)
        {
            if (await context.Auteurs.AnyAsync(a => a.Nom == "Niane")) return;

            var africains = new List<Auteur>
            {
                new() { Nom = "Niane",        Prenom = "Djibril Tamsir", Nationalite = "Guinéenne" },
                new() { Nom = "Sadji",        Prenom = "Abdoulaye",      Nationalite = "Sénégalaise" },
                new() { Nom = "Kourouma",     Prenom = "Ahmadou",        Nationalite = "Ivoirienne" },
                new() { Nom = "Oyono",        Prenom = "Ferdinand",      Nationalite = "Camerounaise" },
                new() { Nom = "Camara Laye",  Prenom = "Camara",         Nationalite = "Guinéenne" },
                new() { Nom = "Sembène",      Prenom = "Ousmane",        Nationalite = "Sénégalaise" },
                new() { Nom = "Beti",         Prenom = "Mongo",          Nationalite = "Camerounaise" },
                new() { Nom = "Kane",         Prenom = "Cheikh Hamidou", Nationalite = "Sénégalaise" },
                new() { Nom = "Bâ",           Prenom = "Mariama",        Nationalite = "Sénégalaise" },
                new() { Nom = "Sow Fall",     Prenom = "Aminata",        Nationalite = "Sénégalaise" },
                new() { Nom = "Badian",       Prenom = "Seydou",         Nationalite = "Malienne" },
                new() { Nom = "Diop",         Prenom = "Birago",         Nationalite = "Sénégalaise" },
            };

            await context.Auteurs.AddRangeAsync(africains);
            await context.SaveChangesAsync();

            var a = africains;
            var livresAfricains = new List<Livre>
            {
                new() { Titre = "Soundjata ou l'épopée mandingue",     ISBN = "978-2-07-036515-9", AnneePublication = 1960, AuteurId = a[0].Id },
                new() { Titre = "L'Empire du Mali",                    ISBN = "978-2-07-036516-6", AnneePublication = 1975, AuteurId = a[0].Id },
                new() { Titre = "Maïmouna",                            ISBN = "978-2-07-036520-3", AnneePublication = 1958, AuteurId = a[1].Id },
                new() { Titre = "Nini, mulâtresse du Sénégal",         ISBN = "978-2-07-036521-0", AnneePublication = 1954, AuteurId = a[1].Id },
                new() { Titre = "Les Soleils des indépendances",       ISBN = "978-2-07-036330-8", AnneePublication = 1968, AuteurId = a[2].Id },
                new() { Titre = "Monnè, outrages et défis",            ISBN = "978-2-02-011138-2", AnneePublication = 1990, AuteurId = a[2].Id },
                new() { Titre = "Allah n'est pas obligé",              ISBN = "978-2-02-040482-0", AnneePublication = 2000, AuteurId = a[2].Id },
                new() { Titre = "Une vie de boy",                      ISBN = "978-2-07-036606-4", AnneePublication = 1956, AuteurId = a[3].Id },
                new() { Titre = "Le Vieux Nègre et la médaille",       ISBN = "978-2-07-036607-1", AnneePublication = 1956, AuteurId = a[3].Id },
                new() { Titre = "L'Enfant noir",                       ISBN = "978-2-07-036385-8", AnneePublication = 1953, AuteurId = a[4].Id },
                new() { Titre = "Le Regard du roi",                    ISBN = "978-2-07-036386-5", AnneePublication = 1954, AuteurId = a[4].Id },
                new() { Titre = "Dramouss",                            ISBN = "978-2-07-036387-2", AnneePublication = 1966, AuteurId = a[4].Id },
                new() { Titre = "Les Bouts de bois de Dieu",           ISBN = "978-2-07-036219-6", AnneePublication = 1960, AuteurId = a[5].Id },
                new() { Titre = "Xala",                                ISBN = "978-2-07-036220-2", AnneePublication = 1973, AuteurId = a[5].Id },
                new() { Titre = "O Pays, mon beau peuple !",           ISBN = "978-2-07-036221-9", AnneePublication = 1957, AuteurId = a[5].Id },
                new() { Titre = "Mission terminée",                    ISBN = "978-2-07-036280-6", AnneePublication = 1957, AuteurId = a[6].Id },
                new() { Titre = "Le Pauvre Christ de Bomba",           ISBN = "978-2-07-036281-3", AnneePublication = 1956, AuteurId = a[6].Id },
                new() { Titre = "Perpétue et l'habitude du malheur",   ISBN = "978-2-07-036282-0", AnneePublication = 1974, AuteurId = a[6].Id },
                new() { Titre = "L'Aventure ambiguë",                  ISBN = "978-2-07-036410-7", AnneePublication = 1961, AuteurId = a[7].Id },
                new() { Titre = "Les Gardiens du temple",              ISBN = "978-2-07-036411-4", AnneePublication = 1995, AuteurId = a[7].Id },
                new() { Titre = "Une si longue lettre",                ISBN = "978-2-07-036450-3", AnneePublication = 1979, AuteurId = a[8].Id },
                new() { Titre = "Un chant écarlate",                   ISBN = "978-2-07-036451-0", AnneePublication = 1981, AuteurId = a[8].Id },
                new() { Titre = "La Grève des bàttu",                 ISBN = "978-2-07-036490-9", AnneePublication = 1979, AuteurId = a[9].Id },
                new() { Titre = "L'Appel des arènes",                 ISBN = "978-2-07-036491-6", AnneePublication = 1982, AuteurId = a[9].Id },
                new() { Titre = "Sous l'orage",                        ISBN = "978-2-07-036530-2", AnneePublication = 1957, AuteurId = a[10].Id },
                new() { Titre = "La Mort de Chaka",                    ISBN = "978-2-07-036531-9", AnneePublication = 1961, AuteurId = a[10].Id },
                new() { Titre = "Les Contes d'Amadou Koumba",          ISBN = "978-2-07-036570-8", AnneePublication = 1947, AuteurId = a[11].Id },
                new() { Titre = "Les Nouveaux Contes d'Amadou Koumba", ISBN = "978-2-07-036571-5", AnneePublication = 1958, AuteurId = a[11].Id },
            };

            await context.Livres.AddRangeAsync(livresAfricains);
            await context.SaveChangesAsync();
        }
    }
}
