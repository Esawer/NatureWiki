using System;
using System.Collections.Generic;
using System.Text;
using NatureWiki.Models;
using SQLite;


namespace NatureWiki.Services
{
    public class ArticleDatabase
    {
        private SQLiteAsyncConnection? db;
        private async Task<SQLiteAsyncConnection> Init()
        {

            if (db != null) return db;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "oceny.db3");
            var _db = new SQLiteAsyncConnection(dbPath);
            await _db.CreateTableAsync<Article>();

            List<Article> articles = new List<Article>
            {
                new Article
                {
                    headline = "Jak prawidłowo przesadzać rośliny doniczkowe na wiosnę?",
                    type = ArticleType.HOW_TO,
                    lead = "Wiosna to idealny moment na zmianę podłoża i doniczki. Dowiedz się, jak zrobić to bez stresu dla rośliny.",
                    content = "Przesadzanie zacznij od wyboru doniczki większej o około 2-3 cm w średnicy od poprzedniej. Upewnij się, że ma ona otwory odpływowe. Na dno wsyp warstwę keramzytu jako drenaż, a następnie uzupełnij świeżym podłożem dopasowanym do gatunku. Delikatnie wyjmij roślinę, oczyść korzenie ze starej ziemi i umieść w nowym miejscu. Po przesadzeniu obficie podlej i ustaw w miejscu o rozproszonym świetle.",
                    photo = ""
                },
                new Article
                {
                    headline = "Jak stworzyć własny domowy kompostownik na balkonie?",
                    type = ArticleType.HOW_TO,
                    lead = "Nawet w bloku możesz produkować naturalny nawóz z resztek kuchennych. Zobacz, jak zbudować kompostownik krok po kroku.",
                    content = "Do stworzenia kompostownika balkonowego potrzebujesz dwóch szczelnych pojemników z tworzywa sztucznego, wiertarki oraz kranika do odprowadzania biohumusu. W dnie górnego pojemnika wywierć otwory wentylacyjne i odpływowe. Wypełnij go mieszanką tektury, ziemi ogrodowej oraz dżdżownic kalifornijskich. Regularnie dorzucaj obierki warzyw i owoców, unikając mięsa oraz nabiału.",
                    photo = ""
                },
                new Article
                {
                    headline = "Jak skutecznie rozmnożyć monsterę przez sadzonki pędowe?",
                    type = ArticleType.HOW_TO,
                    lead = "Chcesz powiększyć swoją domową dżunglę za darmo? Rozmnażanie monstery w wodzie jest prostsze, niż myślisz.",
                    content = "Znajdź na łodydze monstery tzw. węzeł, czyli miejsce, z którego wyrasta liść oraz korzeń powietrzny. Ostrym i zdezynfekowanym nożem odetnij fragment pędu około 2 cm poniżej węzła. Umieść sadzonkę w słoiku z przefiltrowaną wodą tak, aby węzeł był zanurzony, a liść wystawał ponad powierzchnię. Wymieniaj wodę co kilka dni, a po około 3-4 tygodniach pojawią się pierwsze korzenie gotowe do posadzenia w ziemi.",
                    photo = ""
                },

                new Article
                {
                    headline = "Monstera Deliciosa – królowa miejskiej dżungli",
                    type = ArticleType.PLANTS,
                    lead = "Charakterystyczne dziurawe liście sprawiły, że monstera podbiła serca miłośników roślin na całym świecie.",
                    content = "Monstera dziurawa pochodzi z tropikalnych lasów Ameryki Środkowej. W naturze jest pnączem, dlatego w warunkach domowych warto zapewnić jej palik kokosowy lub z mchu. Preferuje jasne stanowiska z rozproszonym światłem oraz podlewanie dopiero wtedy, gdy wierzchnia warstwa podłoża całkowicie przeschnie. Zimą warto zadbać o wyższą wilgotność powietrza w jej otoczeniu.",
                    photo = ""
                },
                new Article
                {
                    headline = "Sansewieria (Wężownica) – żelazna roślina dla zapominalskich",
                    type = ArticleType.PLANTS,
                    lead = "Szukasz rośliny, która przetrwa niemal wszystko i dodatkowo oczyszcza powietrze? Poznaj sansewierię.",
                    content = "Sansewieria gwinejska to sukulent o sztywnych, mieczowatych liściach. Doskonale radzi sobie zarówno w pełnym słońcu, jak i w półcieniu. Jej największym wrogiem jest nadmiar wody – podlewaj ją oszczędnie, raz na 2-3 tygodnie. Jest niezwykle odporna na suche powietrze i wahania temperatur, co czyni ją idealnym wyborem dla początkujących ogrodników.",
                    photo = ""
                },
                new Article
                {
                    headline = "Zamiokulkas zamiolistny – elegancja w ciemniejszym kącie",
                    type = ArticleType.PLANTS,
                    lead = "Ciemnozielone, błyszczące liście zamiokulkasa ożywią nawet słabiej oświetlone pomieszczenia.",
                    content = "Zamiokulkas gromadzi wodę w swoich grubych łodygach oraz podziemnych kłączach, dzięki czemu świetnie znosi okresowe przesuszenie. Najlepiej rośnie w przepuszczalnym podłożu z dodatkiem perlitu lub piasku. Znosi stanowiska oddalone od okna, choć w półcieniu rośnie najszybciej. Należy pamiętać, że roślina jest trująca dla zwierząt domowych.",
                    photo = ""
                },

                new Article
                {
                    headline = "Dlaczego końcówki liści brązowieją? Najczęstsze przyczyny",
                    type = ArticleType.EXPLAINER,
                    lead = "Suche, brązowe brzegi liści to sygnał, że roślinie coś dolega. Wyjaśniamy, co dokładnie próbuje Ci przekazać.",
                    content = "Najczęstszą przyczyną zasychania końcówek liści jest zbyt niska wilgotność powietrza, szczególnie w sezonie grzewczym. Innym powodem może być podlewanie twardą wodą prosto z kranu, co prowadzi do zasolenia podłoża, lub przenawożenie. Rzadziej objaw ten wskazuje na nieregularne podlewanie i przesuszenie bryły korzeniowej.",
                    photo = ""
                },
                new Article
                {
                    headline = "Czym jest fotosynteza i dlaczego światło jest kluczowe dla roślin?",
                    type = ArticleType.EXPLAINER,
                    lead = "Światło to dla roślin nie tylko kwestia estetyki, ale przede wszystkim źródło energii do życia.",
                    content = "Fotosynteza to proces biochemiczny, w którym rośliny wykorzystują energię słoneczną, wodę oraz dwutlenek węgla do produkcji glukozy (swojego pożywienia) oraz tlenu. Bez odpowiedniej ilości światła proces ten zwalnia, co objawia się wyciąganiem pędów, blaknięciem liści i zahamowaniem wzrostu. Każdy gatunek ma inne zapotrzebowanie na natężenie światła wynikające z jego naturalnego środowiska.",
                    photo = ""
                },
                new Article
                {
                    headline = "Mikoryza w doniczce – jak grzyby pomagają rosnąć Twoim roślinom?",
                    type = ArticleType.EXPLAINER,
                    lead = "Nie każdy grzyb w ziemi to szkodnik. Zobacz, na czym polega niezwykła symbioza korzeni z grzybnią.",
                    content = "Mikoryza to zjawisko współżycia korzeni roślin ze strzępkami pożytecznych grzybów. Grzybnia oplata korzenie, wielokrotnie zwiększając ich powierzchnię chłonną. Dzięki temu roślina znacznie lepiej pobiera wodę oraz trudno dostępne składniki mineralne, takie jak fosfor. W zamian grzyb otrzymuje od rośliny cukry wytworzone w procesie fotosyntezy.",
                    photo = ""
                },

                new Article
                {
                    headline = "Wielki Festiwal Roślin w Warszawie – już w ten weekend!",
                    type = ArticleType.EVENTS,
                    lead = "Setki gatunków roślin doniczkowych prosto od hodowców w atrakcyjnych cenach czekają na odwiedzających.",
                    content = "W nadchodzący weekend hala wystawiennicza zamieni się w prawdziwą dżunglę. Podczas Wielkiego Festiwalu Roślin będzie można kupić zarówno popularne gatunki, jak i rzadkie okazy kolekcjonerskie. Na miejscu dostępni będą również eksperci, którzy doradzą w kwestii doboru podłoża, nawozów oraz ekologicznej ochrony przed szkodnikami. Wstęp na wydarzenie jest bezpłatny.",
                    photo = ""
                },
                new Article
                {
                    headline = "Sąsiedzka wymiana sadzonek i szczepek w Miejskim Ogrodzie",
                    type = ArticleType.EVENTS,
                    lead = "Przynieś swoje nadwyżki roślinne i wróć do domu z zupełnie nowymi okazami. Dołącz do lokalnej społeczności.",
                    content = "W najbliższą sobotę o godzinie 11:00 odbędzie się wiosenna wymiana roślin zorganizowana przez lokalnych pasjonatów ogrodnictwa. Zasada jest prosta: przynosisz ukorzenione sadzonki, nasiona lub doniczki, których już nie potrzebujesz, i wymieniasz je na inne. Wydarzeniu towarzyszyć będą bezpłatne warsztaty z tworzenia lasów w słoiku.",
                    photo = ""
                },
                new Article
                {
                    headline = "Targi Ogrodnictwa i Architektury Krajobrazu – podsumowanie edycji",
                    type = ArticleType.EVENTS,
                    lead = "Ponad 150 wystawców i tysiące odwiedzających. Zobacz, jakie trendy w ogrodnictwie będą dominować w tym roku.",
                    content = "Zakończyła się kolejna edycja ogólnopolskich targów ogrodniczych. W tym roku głównym motywem przewodnim była retencja wody oraz ogrody przyjazne zapylaczom. Zwiedzający mogli zapoznać się z nowoczesnymi systemami automatycznego nawadniania oraz ekologicznymi środkami ochrony roślin. Kolejna edycja została już zapowiedziana na jesień.",
                    photo = ""
                }
            };


            int size = await _db.Table<Article>().CountAsync();
            if (size == 0)
            {
                foreach(Article art in articles)
                {
                    await _db.InsertAsync(art);
                }
            }
            db = _db;
            return db;
        }

        public async Task<List<Article>> getAllAsync()
        {
            var db = await Init();
            return await db.Table<Article>().ToListAsync();
        }

        public async Task ZapiszAsync(Article a)
        {
            var db = await Init();
            if (a.id == 0) await db.InsertAsync(a);
            else await db.UpdateAsync(a);
        }
        public async Task UsunAsync(Article a)
        {
            var db = await Init();
            await db.DeleteAsync(a);
        }





    }
}
