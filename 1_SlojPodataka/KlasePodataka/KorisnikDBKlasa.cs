using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DBUtils;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
     // Klasa koja upravlja podacima o Korisnicima
     public class KorisnikDBKlasa : TabelaKlasa
     {
          public KorisnikDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
              : base(konekcija, nazivTabele) { }

          // Vraća sve korisnike iz baze
          public DataSet DajSveKorisnike()
          {
               return this.DajPodatke("SELECT * FROM Korisnici");
          }

          // Dodaje novog korisnika u tabelu "Korisnici"
          public bool DodajKorisnika(KorisnikKlasa k)
          {
               string upit = $"INSERT INTO Korisnici (Ime, Prezime, Email, Lozinka, Uloga) " +
                             $"VALUES ('{k.Ime}', '{k.Prezime}', '{k.Email}', '{k.Lozinka}', '{k.Uloga}')";

               return this.IzvrsiAzuriranje(upit);
          }

          // Brisanje korisnika
          public bool ObrisiKorisnika(int korisnikId)
          {
               string upit = $"DELETE FROM Korisnici WHERE KorisnikID = {korisnikId}";
               return this.IzvrsiAzuriranje(upit);
          }

          // Izmena korisnika
          public bool IzmeniKorisnika(KorisnikKlasa k)
          {
               string upit = $"UPDATE Korisnici SET " +
                             $"Ime = '{k.Ime}', " +
                             $"Prezime = '{k.Prezime}', " +
                             $"Email = '{k.Email}', " +
                             $"Lozinka = '{k.Lozinka}', " +
                             $"Uloga = '{k.Uloga}' " +
                             $"WHERE KorisnikID = {k.KorisnikID}";

               return this.IzvrsiAzuriranje(upit);
          }
     }
}
