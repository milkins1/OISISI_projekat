using System.ComponentModel;
using Oisisi.Core.Models;

namespace Oisisi.WpfClient.DTO;

public class PosetilacDTO : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        if (name != nameof(JeValidan))
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(JeValidan)));
        }
    }

    private int _id;
    public int Id
    {
        get { return _id; }
        set
        {
            if (value != _id)
            {
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }
    }

    private string _brojClanskeKarte = string.Empty;
    public string BrojClanskeKarte
    {
        get { return _brojClanskeKarte; }
        set
        {
            if (value != _brojClanskeKarte)
            {
                _brojClanskeKarte = value;
                OnPropertyChanged(nameof(BrojClanskeKarte));
            }
        }
    }

    private string _ime = string.Empty;
    public string Ime
    {
        get { return _ime; }
        set
        {
            if (value != _ime)
            {
                _ime = value;
                OnPropertyChanged(nameof(Ime));
            }
        }
    }

    private string _prezime = string.Empty;
    public string Prezime
    {
        get { return _prezime; }
        set
        {
            if (value != _prezime)
            {
                _prezime = value;
                OnPropertyChanged(nameof(Prezime));
            }
        }
    }

    private DateTime? _datumRodjenja;
    public DateTime? DatumRodjenja
    {
        get { return _datumRodjenja; }
        set
        {
            if (value != _datumRodjenja)
            {
                _datumRodjenja = value;
                OnPropertyChanged(nameof(DatumRodjenja));
            }
        }
    }

    private string _kontaktTelefon = string.Empty;
    public string KontaktTelefon
    {
        get { return _kontaktTelefon; }
        set
        {
            if (value != _kontaktTelefon)
            {
                _kontaktTelefon = value;
                OnPropertyChanged(nameof(KontaktTelefon));
            }
        }
    }

    private string _email = string.Empty;
    public string Email
    {
        get { return _email; }
        set
        {
            if (value != _email)
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }
    }

    private int _trenutnaGodinaClanstva = 1;
    public int TrenutnaGodinaClanstva
    {
        get { return _trenutnaGodinaClanstva; }
        set
        {
            if (value != _trenutnaGodinaClanstva)
            {
                _trenutnaGodinaClanstva = value;
                OnPropertyChanged(nameof(TrenutnaGodinaClanstva));
            }
        }
    }

    private int _adresaId;
    public int AdresaId
    {
        get { return _adresaId; }
        set
        {
            if (value != _adresaId)
            {
                _adresaId = value;
                OnPropertyChanged(nameof(AdresaId));
            }
        }
    }

    private string _adresaTekst = string.Empty;
    public string AdresaTekst
    {
        get { return _adresaTekst; }
        set
        {
            if (value != _adresaTekst)
            {
                _adresaTekst = value;
                OnPropertyChanged(nameof(AdresaTekst));
            }
        }
    }

    private Status _status;
    public Status Status
    {
        get { return _status; }
        set
        {
            if (value != _status)
            {
                _status = value;
                OnPropertyChanged(nameof(Status));
            }
        }
    }

    // Forma je validna kad su sva polja ispravno popunjena (koristi se za dugme "Potvrdi").
    public bool JeValidan
    {
        get
        {
            return !string.IsNullOrWhiteSpace(BrojClanskeKarte)
                && !string.IsNullOrWhiteSpace(Ime)
                && !string.IsNullOrWhiteSpace(Prezime)
                && !string.IsNullOrWhiteSpace(KontaktTelefon)
                && !string.IsNullOrWhiteSpace(Email)
                && Email.Contains('@')
                && DatumRodjenja.HasValue
                && DatumRodjenja.Value <= DateTime.Today
                && AdresaId > 0;
        }
    }

    public PosetilacDTO()
    {
    }

    public PosetilacDTO(Posetilac posetilac, string adresaTekst)
    {
        Id = posetilac.Id;
        BrojClanskeKarte = posetilac.BrojClanskeKarte;
        Ime = posetilac.Ime;
        Prezime = posetilac.Prezime;
        DatumRodjenja = posetilac.DatumRodjenja;
        KontaktTelefon = posetilac.KontaktTelefon;
        Email = posetilac.Email;
        TrenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
        AdresaId = posetilac.AdresaId;
        AdresaTekst = adresaTekst;
        Status = posetilac.Status;
    }

    public PosetilacDTO Kopiraj()
    {
        PosetilacDTO kopija = new PosetilacDTO();
        kopija.Id = Id;
        kopija.BrojClanskeKarte = BrojClanskeKarte;
        kopija.Ime = Ime;
        kopija.Prezime = Prezime;
        kopija.DatumRodjenja = DatumRodjenja;
        kopija.KontaktTelefon = KontaktTelefon;
        kopija.Email = Email;
        kopija.TrenutnaGodinaClanstva = TrenutnaGodinaClanstva;
        kopija.AdresaId = AdresaId;
        kopija.AdresaTekst = AdresaTekst;
        kopija.Status = Status;
        return kopija;
    }

    // Pretvaranje DTO-a nazad u model prije poziva servisa (Vežbe 5).
    public Posetilac ToModel()
    {
        Posetilac posetilac = new Posetilac();
        posetilac.Id = Id;
        posetilac.BrojClanskeKarte = BrojClanskeKarte;
        posetilac.Ime = Ime;
        posetilac.Prezime = Prezime;
        posetilac.DatumRodjenja = DatumRodjenja ?? DateTime.Today;
        posetilac.KontaktTelefon = KontaktTelefon;
        posetilac.Email = Email;
        posetilac.TrenutnaGodinaClanstva = TrenutnaGodinaClanstva;
        posetilac.AdresaId = AdresaId;
        posetilac.Status = Status;
        return posetilac;
    }
}