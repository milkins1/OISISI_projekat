# OISISI projekat – Sajam knjiga

Fakultetski projekat iz predmeta Osnovi informacionih sistema i softverskog inženjerstva (OISISI), Fakultet tehničkih nauka, Novi Sad.

Cilj projekta je razvoj informacionog sistema za upravljanje sajmom knjiga, korišćenjem programskog jezika C# i WPF tehnologije.

## Članovi tima

- **Student 1:** Mihailo Pljevaljčić (GitHub: @mihailop04)
- **Student 2:** Mile Ivanić (GitHub: @milkins1)

Rad na projektu je podeljen prema specifikaciji.

## Struktura projekta

Na početku rada napravljena je osnovna struktura projekta prema dokumentu *Predlog strukture projekta*.

Projekat je organizovan u tri dela:

- **Core** – modeli podataka, poslovna logika i rad sa podacima.
- **WpfClient** – grafički korisnički interfejs aplikacije.
- **ConsoleClient** – konzolni korisnički interfejs.

U okviru Core projekta kreirani su početni fajlovi za svih šest modela, kao i direktorijumi za dalji razvoj aplikacije.

## Trenutno stanje

- Napravljen zajednički GitHub repozitorijum.
- Kreiran Visual Studio Solution sa tri povezana projekta.
- Postavljena osnovna struktura direktorijuma i modela.
- Uspešno izvršen Build svih projekata.
- Provereno pokretanje početne WPF aplikacije.

## Izvori i osnova implementacije

- CSV serijalizacija i osnovni CRUD obrasci prilagodjeni su prema
  primeru CRUDExample sa 3. vezbi, posebno ISerializable,
  ToCSV/FromCSV i VehiclesDAO.
- Modeli, poslovne validacije i uskladjivanje veza prilagodjeni su
  zahtevima projekta Sajam knjiga.

## Zajednička serijalizacija - Mihailo Pljevaljčić

- Implementirani ISerializable, Serializer<T> i Storage<T> po uzoru na primer CRUDExample sa vežbi.
- Podaci se čuvaju u CSV fajlovima u folderu Data, a putanje se grade pomoću Path.Combine.
- Dodate konverzije za datum, enum, listu ID-jeva i vrednost koja može biti prazna.

## Implementacija posetilaca - Mihailo Pljevaljčić

- Implementirani model Posetilac i enum Status sa CSV serijalizacijom i deserijalizacijom.
- Dodati IPosetilacDao, PosetilacDao i PosetilacService.
- Implementirani i testirani konzolni prikaz, dodavanje, izmena i brisanje posetilaca.
- Posetioci su povezani sa glavnim konzolnim menijem.
- Dodate provere obaveznih polja, jedinstvenog broja članske karte i nedozvoljenih znakova.
- Prosečna ocena posetioca se računa iz njegovih kupovina.
- Brisanjem posetioca brišu se i njegove kupovine.

## Implementacija kupovina - Mihailo Pljevaljčić

- Implementiran model Kupovina sa CSV serijalizacijom i deserijalizacijom.
- Dodati IKupovinaDao, KupovinaDao i KupovinaService.
- Implementirani i testirani konzolni prikaz, dodavanje, izmena i brisanje kupovina.
- Kupovine su povezane sa glavnim konzolnim menijem.
- Dodate provere da posetilac i knjiga postoje, da je ocena od 1 do 5 i da datum nije u budućnosti.

## Implementacija izdavača - Mihailo Pljevaljčić

- Implementiran model Izdavac sa CSV serijalizacijom i deserijalizacijom.
- Dodati IIzdavacDao, IzdavacDao i IzdavacService.
- Implementirani i testirani konzolni prikaz, dodavanje, izmena i brisanje izdavača.
- Izdavači su povezani sa glavnim konzolnim menijem.
- Dodate provere obaveznih polja, jedinstvene šifre i nedozvoljenih znakova.

## Konzolni deo - Mihailo Pljevaljčić

- Implementirani ConsoleViewUtils, PosetilacController, KupovinaController i IzdavacController.
- ConsoleViewUtils bezbedno čita brojeve, datume i tekst iz konzole.
- Program.cs povezuje DAO, servise i kontrolere i pokreće glavni meni.


## Implementacija adresa - Mile Ivanić

- Implementiran model Adresa sa CSV serijalizacijom i deserijalizacijom.
- Dodati IAdresaDao, AdresaDao i AdresaService.
- Implementirani i testirani konzolni prikaz,dodavanje,izmena i brisanje adresa.
- Adrese su povezane sa glavnim konzolnim menijem.
- Dodate provere obaveznih polja i nedozvoljenih znakova.
- Dodata zabrana brisanja adrese koju koristi autor ili posetilac.

## Implementacija autora - Mile Ivanić

- Implementiran model Autor sa CSV serijalizacijom i deserijalizacijom.
- Dodati IAutorDao, AutorDao i AutorService.
- Implementirani i testirani konzolni prikaz,dodavanje,izmena i brisanje autora.
- Autori su povezane sa glavnim konzolnim menijem.
- Dodate provere obaveznih polja i nedozvoljenih znakova.

## Implementacija knjige - Mile Ivanić

- Implementiran model Knjiga sa CSV serijalizacijom i deserijalizacijom.
- Dodati IKnjigaDao, KnjigaDao i KnjigaService.
- Implementirani i testirani konzolni prikaz,dodavanje,izmena i brisanje knjige.
- Knjige su povezane sa glavnim konzolnim menijem.
- Implementirano uskladjivanje veza knjige sa autorima i izdavačima.
- Dodate provere obaveznih polja i nedozvoljenih znakova.

## WPF prikaz posetilaca - Mihailo Pljevaljčić

- Dodat `PosetilacDTO` sa `INotifyPropertyChanged`, polje `AdresaTekst` za prikaz adrese i metode `ToModel` i `Kopiraj`.
- Dodat WPF `PosetilacController` koji drži `ObservableCollection<PosetilacDTO>` i poziva `PosetilacService` i `AdresaService`.
- Dodat `PosetiociView` (DataGrid sa kolonama: broj članske karte, ime, prezime, adresa, status) koji se ubacuje u tab Posetioci glavnog prozora.

## WPF status bar - Mihailo Pljevaljčić

- Dodat `StatusBarView` koji prikazuje naziv aplikacije, naziv aktivnog taba, trenutni datum i vreme.
- Vreme se osvežava svake sekunde pomoću `DispatcherTimer`.
- Naziv taba se menja pri promeni taba u glavnom prozoru.

## WPF menu bar - Mihailo Pljevaljčić

- Dodat `MenuBarView` sa menijima File (New, Save, Open, Close), Edit (Edit, Delete) i Help (About), sa ikonicama i mnemonicima.
- Stavke New, Edit, Delete i Close koriste iste komande kao Toolbar, pa meni i Toolbar rade isto.
- File, Open prebacuje tabove Posetioci, Autori i Knjige.
- Dodat prozor About (`AboutWindow`) sa verzijom aplikacije, kratkim opisom i biografijama autora.
- Dodat prozor Izdavači (`IzdavaciWindow`) koji prikazuje listu izdavača (šifra, naziv).

## WPF dodavanje, izmena i brisanje posetilaca - Mihailo Pljevaljčić

- Dodat `DodajPosetiocaWindow`: modalan dijalog centriran na glavni prozor, dugme Potvrdi je onemogućeno dok sva polja nisu ispravno popunjena (provera u `PosetilacDTO.JeValidan`).
- Dodat `IzmeniPosetiocaWindow` sa tabovima Informacije, Kupljene i Želje. Radi tab Informacije, a tabovi Kupljene i Želje biće implementirani u narednoj fazi.
- Brisanje posetioca traži potvrdu preko MessageBox-a, a brisanjem se uklanjaju i njegove kupovine.
- Adresa posetioca se bira iz liste postojećih adresa.
- Izmena i brisanje su aktivni samo kad je u tabu Posetioci izabran red.

## WPF glavni prozor, autori i knjige - Mile Ivanić

- Implementirani glavni WPF prozor i Toolbar. Komande za dodavanje, izmenu i brisanje rade prema aktivnom tabu.
- Implementirani i provereni prikaz, dodavanje, izmena i brisanje autora. Brisanje traži potvrdu, a servis sprečava brisanje autora povezanog sa knjigom ili izdavačem.
- Implementirani prikaz knjiga i brisanje uz potvrdu. Brisanjem se uklanjaju povezane kupovine i stavke sa lista želja.
- Dodati WPF kontroleri i DTO klase za Autore i Knjige. Tabele se osvežavaju preko Observer obrasca nakon uspešnog upisa.
- Funkcionalnosti su ručno proverene u WPF-u na kopiji CSV podataka.

## Izvori za WPF deo

- DTO, `INotifyPropertyChanged` i Binding prilagođeni su prema materijalima sa vežbi 5.
- `ObservableCollection` i prikaz u tabeli (DataGrid) prilagođeni su prema materijalima sa vežbi 6.
- Podela na Model, View i Controller prilagođena je prema materijalima sa vežbi 7.
- Mnemonici, MessageBox i dijalozi prilagođeni su prema materijalima sa vežbi 8.
