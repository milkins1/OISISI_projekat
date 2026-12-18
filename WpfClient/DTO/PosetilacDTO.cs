using System.ComponentModel;
using Oisisi.Core.Models;

namespace Oisisi.WpfClient.DTO;

public class PosetilacDTO : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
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

    public PosetilacDTO()
    {
    }

    public PosetilacDTO(Posetilac posetilac, string adresaTekst)
    {
        Id = posetilac.Id;
        BrojClanskeKarte = posetilac.BrojClanskeKarte;
        Ime = posetilac.Ime;
        Prezime = posetilac.Prezime;
        AdresaId = posetilac.AdresaId;
        AdresaTekst = adresaTekst;
        Status = posetilac.Status;
    }
}