using System.Collections.ObjectModel;
using Oisisi.Core.Models;
using Oisisi.Core.Services;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Controllers;

public sealed class KnjigaController
{
    private readonly KnjigaService _knjigaService;
    private readonly AutorService _autorService;
    private readonly IzdavacService _izdavacService;

    public ObservableCollection<KnjigaDTO> Knjige { get; } = new();

    public KnjigaController(KnjigaService knjigaService, AutorService autorService, IzdavacService izdavacService)
    {
        _knjigaService = knjigaService;
        _autorService = autorService;
        _izdavacService = izdavacService;
        Ucitaj();
    }

    public List<Autor> SviAutori() => _autorService.GetAll();

    public List<Izdavac> SviIzdavaci() => _izdavacService.GetAll();

    public string? Validiraj(Knjiga knjiga) => _knjigaService.ValidirajZaCuvanje(knjiga);

    public string? Sacuvaj(Knjiga knjiga)
    {
        string? greska = knjiga.Id == 0 ? _knjigaService.Add(knjiga) : _knjigaService.Update(knjiga);
        if (greska == null)
        {
            Ucitaj();
        }
        return greska;
    }

    public string? Obrisi(KnjigaDTO knjiga)
    {
        string? greska = _knjigaService.Delete(knjiga.Id);
        if (greska == null)
        {
            Ucitaj();
        }
        return greska;
    }

    private void Ucitaj()
    {
        Knjige.Clear();
        foreach (Knjiga knjiga in _knjigaService.GetAll())
        {
            Knjige.Add(new KnjigaDTO(knjiga));
        }
    }
}
