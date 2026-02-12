using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ProectGeneral.BazaDate
{
    public class BancaDb : DbContext
    {
        public BancaDb(DbContextOptions<BancaDb> options) : base(options)
        {
            // Database.EnsureDeleted();
            Database.EnsureCreated();
        }
        public DbSet<Adresa> Adrese { get; set; }
        public DbSet<Card>Carduri { get; set; }
        public DbSet<Client> Clienti { get; set; }
        public DbSet<Cont> Conturi { get; set; }
        public DbSet<Credit> Credite { get; set; }
        public DbSet<Dobinda> Dobinzi { get; set; }
        public DbSet<Filiala> Filiale { get; set; }
        public DbSet<Status> Statusuri { get; set; }
        public DbSet<Tiketu> Tiketuri { get; set; }
        public DbSet<Tranzactie> Tranzctile { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Adresa>().HasData(GetAdresa());
            modelBuilder.Entity<Card>().HasData(GetCard());
            modelBuilder.Entity<Client>().HasData(GetClient());
            modelBuilder.Entity<Cont>().HasData(GetCont());
            modelBuilder.Entity<Credit>().HasData(GetCredit());
            modelBuilder.Entity<Dobinda>().HasData(GetDobinda());
            modelBuilder.Entity<Filiala>().HasData(GetFiliala());
            modelBuilder.Entity<Status>().HasData(GetStatus());
            modelBuilder.Entity<Tiketu>().HasData(GetTiket());
            modelBuilder.Entity<Tranzactie>().HasData(GetTranzactie());
            base.OnModelCreating(modelBuilder);
        }

        private Adresa[] GetAdresa()
        {
            return new Adresa[]
            {
                new Adresa { IDAdresa = 2, Tara = "Moldova", Oras = "Balti", Strada = "Independentei", NrBloc = "45B" },
                new Adresa { IDAdresa = 3, Tara = "Moldova", Oras = "Cahul", Strada = "Mihai Eminescu", NrBloc = "8" },
                new Adresa { IDAdresa = 5, Tara = "Moldova", Oras = "Soroca", Strada = "Dacia", NrBloc = "3C" },
                new Adresa { IDAdresa = 7, Tara = "Romania", Oras = "Bucuresti", Strada = "Calea Victoriei", NrBloc = "12A" },
                new Adresa { IDAdresa = 8, Tara = "Romania", Oras = "Cluj-Napoca", Strada = "Str. Memorandumului", NrBloc = "7B" },
                new Adresa { IDAdresa = 9, Tara = "Romania", Oras = "Iasi", Strada = "Bd. Stefan cel Mare", NrBloc = "24" },
                new Adresa { IDAdresa = 10, Tara = "Romania", Oras = "Timisoara", Strada = "Str. Take Ionescu", NrBloc = "10" },
                new Adresa { IDAdresa = 11, Tara = "Romania", Oras = "Constanta", Strada = "Bd. Tomis", NrBloc = "5" }
            };
        }
        private Card[] GetCard()
        {
            return new Card[]
            {
                new Card { IDCard = 1, IDCont = 1, NrCard = "4567123412341234", ExpirareCard = "12/27", CVV = "123", TipCard = "Visa" },
                new Card { IDCard = 2, IDCont = 2, NrCard = "5234123412341234", ExpirareCard = "08/26", CVV = "234", TipCard = "MasterCard" },
                new Card { IDCard = 3, IDCont = 3, NrCard = "4556123412345678", ExpirareCard = "03/28", CVV = "345", TipCard = "Visa" },
                new Card { IDCard = 4, IDCont = 4, NrCard = "5345123412349876", ExpirareCard = "10/25", CVV = "456", TipCard = "MasterCard" },
                new Card { IDCard = 5, IDCont = 5, NrCard = "4720123499998888", ExpirareCard = "06/29", CVV = "567", TipCard = "Visa" }
            };
        }
        private Client[] GetClient()
        {
            return new Client[]
            {
                new Client { IDClient = 1, Nume = "Popescu", Prenume = "Andrei", CNP = "1970605123456", DataNasterii = DateTime.Parse("1970-06-05"), Telefon = "071234567", Email = "andrei.popescu@mail.com", EsteActiv = true, TipCivila = "Casatorit", IDAdresa = 2, Parola ="123456" },
                new Client { IDClient = 2, Nume = "Ionescu", Prenume = "Maria", CNP = "2860419123456", DataNasterii = DateTime.Parse("1986-04-19"), Telefon = "072345678", Email = "maria.ionescu@mail.com", EsteActiv = true, TipCivila = "Necasatorita", IDAdresa = 2, Parola ="123456" },
                new Client { IDClient = 3, Nume = "Dumitru", Prenume = "Alexandru", CNP = "1900323123456", DataNasterii = DateTime.Parse("1990-03-23"), Telefon = "073456789", Email = "alex.dumitru@mail.com", EsteActiv = true, TipCivila = "Casatorit", IDAdresa = 3, Parola ="123456" },
                new Client { IDClient = 4, Nume = "Radu", Prenume = "Ioana", CNP = "2921128123456", DataNasterii = DateTime.Parse("1992-11-28"), Telefon = "074567890", Email = "ioana.radu@mail.com", EsteActiv = true, TipCivila = "Necasatorita", IDAdresa = 7, Parola ="123456" },
                new Client { IDClient = 5, Nume = "Georgescu", Prenume = "Mihai", CNP = "1830901123456", DataNasterii = DateTime.Parse("1983-09-01"), Telefon = "075678901", Email = "mihai.georgescu@mail.com", EsteActiv = true, TipCivila = "Casatorit", IDAdresa = 5, Parola ="123456" }
            };
        }
        private Cont[] GetCont()
        {
            return new Cont[]
            {
                new Cont { IDCont = 1, IDClient = 1, IBAN = "RO49AAAA1B31007593840010", TipCont = "Curent", Sold = 12000.5, DataDeschiderii = DateTime.Parse("2022-03-01"), DataInchideriiCont = DateTime.MinValue, Moneda = "RON" },
                new Cont { IDCont = 2, IDClient = 1, IBAN = "RO49AAAA1B31007593840011", TipCont = "Economii", Sold = 23000.8, DataDeschiderii = DateTime.Parse("2021-06-15"), DataInchideriiCont = DateTime.MinValue, Moneda = "RON" },
                new Cont { IDCont = 3, IDClient = 3, IBAN = "RO49AAAA1B31007593840012", TipCont = "Curent", Sold = 4500, DataDeschiderii = DateTime.Parse("2023-01-10"), DataInchideriiCont = DateTime.MinValue, Moneda = "EUR" },
                new Cont { IDCont = 4, IDClient = 4, IBAN = "RO49AAAA1B31007593840013", TipCont = "Economii", Sold = 15000, DataDeschiderii = DateTime.Parse("2020-09-20"), DataInchideriiCont = DateTime.MinValue, Moneda = "RON" },
                new Cont { IDCont = 5, IDClient = 5, IBAN = "RO49AAAA1B31007593840014", TipCont = "Curent", Sold = 8000, DataDeschiderii = DateTime.Parse("2019-12-05"), DataInchideriiCont = DateTime.MinValue, Moneda = "USD" }
            };
        }
        private Credit[] GetCredit()
        {
            return new Credit[]
            {
                new Credit { IDCredit = 1, IDClient = 1, TipCredit = "Imobiliar", Suma = 250000, Perioada = 240, DataAcordarii = DateTime.Parse("2020-05-12 10:00:00") },
                new Credit { IDCredit = 2, IDClient = 1, TipCredit = "Auto", Suma = 60000, Perioada = 60, DataAcordarii = DateTime.Parse("2022-03-01 09:00:00") },
                new Credit { IDCredit = 3, IDClient = 3, TipCredit = "Nevoi", Suma = 30000, Perioada = 48, DataAcordarii = DateTime.Parse("2023-01-15 11:00:00") },
                new Credit { IDCredit = 4, IDClient = 4, TipCredit = "Imobiliar", Suma = 320000, Perioada = 300, DataAcordarii = DateTime.Parse("2019-10-20 15:30:00") },
                new Credit { IDCredit = 5, IDClient = 5, TipCredit = "Personal", Suma = 15000, Perioada = 24, DataAcordarii = DateTime.Parse("2024-02-14 14:00:00") }
            };
        }
        private Dobinda[] GetDobinda()
        {
            return new Dobinda[]
            {
                new Dobinda { IDDobinda = 1, IDCredit = 1 ,DobindaValoare = 5, DataModificarii = DateTime.Parse("2020-05-12 10:00:00"), Perioada = 240 },
                new Dobinda { IDDobinda = 2, IDCredit = 2, DobindaValoare = 4, DataModificarii = DateTime.Parse("2022-03-01 09:00:00"), Perioada = 60 },
                new Dobinda { IDDobinda = 3, IDCredit = 3, DobindaValoare = 6, DataModificarii = DateTime.Parse("2023-01-15 11:00:00"), Perioada = 48 },
                new Dobinda { IDDobinda = 4, IDCredit = 4, DobindaValoare = 5, DataModificarii = DateTime.Parse("2019-10-20 15:30:00"), Perioada = 300 },
                new Dobinda { IDDobinda = 5, IDCredit = 5, DobindaValoare = 7, DataModificarii = DateTime.Parse("2024-02-14 14:00:00"), Perioada = 24 }
            };
        }
        private Filiala[] GetFiliala()
        {
            return new Filiala[]
            {
                new Filiala { IDFiliala = 1, Denumire = "Filiala Centrala", IDAdresa = 7, NrTelefon = "021123456", Email = "centrala@banca.ro", IBAN = "RO49AAAA1B31007593840000" },
                new Filiala { IDFiliala = 2, Denumire = "Filiala Cluj", IDAdresa = 8, NrTelefon = "026412345", Email = "cluj@banca.ro", IBAN = "RO09AAAA1B31007593840001" },
                new Filiala { IDFiliala = 3, Denumire = "Filiala Iasi", IDAdresa = 9, NrTelefon = "023212345", Email = "iasi@banca.ro", IBAN = "RO19AAAA1B31007593840002" },
                new Filiala { IDFiliala = 4, Denumire = "Filiala Timisoara", IDAdresa = 10, NrTelefon = "025612345", Email = "timisoara@banca.ro", IBAN = "RO29AAAA1B31007593840003" },
                new Filiala { IDFiliala = 5, Denumire = "Filiala Constanta", IDAdresa = 11, NrTelefon = "024112345", Email = "constanta@banca.ro", IBAN = "RO39AAAA1B31007593840004" }
            };
        }
        private Status[] GetStatus()
        {
            return new Status[]
            {
                new Status { IDStatus = 1, IDCredit = 1, StatusCredit = "Aprobat", Data = DateTime.Parse("2020-05-12 10:00:00") },
                new Status { IDStatus = 2, IDCredit = 2, StatusCredit = "Aprobat", Data = DateTime.Parse("2022-03-01 09:00:00") },
                new Status { IDStatus = 3, IDCredit = 3, StatusCredit = "In derulare", Data = DateTime.Parse("2023-01-15 11:00:00") },
                new Status { IDStatus = 4, IDCredit = 4, StatusCredit = "Finalizat", Data = DateTime.Parse("2024-01-20 15:30:00") },
                new Status { IDStatus = 5, IDCredit = 5, StatusCredit = "Aprobat", Data = DateTime.Parse("2024-02-14 14:00:00") }
            };
        }
        private Tiketu[] GetTiket()
        {
            return new Tiketu[]
            {
                new Tiketu { IDTiket = 1, IDClient = 1, Titlu = "Card blocat", Descriere = "Cardul Visa a fost blocat la ATM.", Stare = "Rezolvat", DataDeschiderii = DateTime.Parse("2024-05-01 09:00:00"), DataRezolvarii = DateTime.Parse("2024-05-02 10:30:00") },
                new Tiketu { IDTiket = 2, IDClient = 2, Titlu = "Problema aplicatie mobila", Descriere = "Aplicatia nu se conecteaza la server.", Stare = "Rezolvat", DataDeschiderii = DateTime.Parse("2024-06-10 12:00:00"), DataRezolvarii = DateTime.Parse("2024-06-11 08:00:00") },
                new Tiketu { IDTiket = 3, IDClient = 3, Titlu = "Solicitare extras", Descriere = "Vreau extras detaliat pentru luna august.", Stare = "Deschis", DataDeschiderii = DateTime.Parse("2024-08-15 10:00:00"), DataRezolvarii = DateTime.MinValue },
                new Tiketu { IDTiket = 4, IDClient = 4, Titlu = "Eroare transfer", Descriere = "Transferul intre conturi a esuat.", Stare = "In curs", DataDeschiderii = DateTime.Parse("2024-07-03 14:00:00"), DataRezolvarii = DateTime.MinValue },
                new Tiketu { IDTiket = 5, IDClient = 5, Titlu = "Actualizare date personale", Descriere = "Doresc schimbarea adresei de email.", Stare = "Rezolvat", DataDeschiderii = DateTime.Parse("2024-03-22 09:30:00"), DataRezolvarii = DateTime.Parse("2024-03-23 11:00:00") }
            };
        }
        private Tranzactie[] GetTranzactie()
        {
            return new Tranzactie[]
            {
                new Tranzactie { IDTranzactie = 1, IDContSursa = 1, IDClientDest = 2, Suma = 500, DataTranzactiei = DateTime.Parse("2024-10-10 10:00:00"), TipTranzactie = "Transfer", Descriere = "Transfer intre conturi personale", Moneda = "RON" },
                new Tranzactie { IDTranzactie = 2, IDContSursa = 2, IDClientDest = 3, Suma = 1200, DataTranzactiei = DateTime.Parse("2024-10-12 14:20:00"), TipTranzactie = "Plata", Descriere = "Plata pentru masina", Moneda = "RON" },
                new Tranzactie { IDTranzactie = 3, IDContSursa = 3, IDClientDest = 4, Suma = 300, DataTranzactiei = DateTime.Parse("2024-11-01 12:00:00"), TipTranzactie = "Transfer", Descriere = "Ajutor prieten", Moneda = "EUR" },
                new Tranzactie { IDTranzactie = 4, IDContSursa = 4, IDClientDest = 5, Suma = 700, DataTranzactiei = DateTime.Parse("2024-09-25 09:45:00"),TipTranzactie = "Plata", Descriere = "Factura energie", Moneda = "RON" },
                new Tranzactie { IDTranzactie = 5, IDContSursa = 5, IDClientDest = 1, Suma = 250, DataTranzactiei = DateTime.Parse("2024-08-30 16:10:00"), TipTranzactie = "Transfer", Descriere = "Rambursare datorie", Moneda = "USD" }
            };
        }


    }
}
