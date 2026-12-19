using System.Collections.ObjectModel;
using Oisisi.Core.Models;
using Oisisi.Core.Services;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Controllers;

public class PosetilacController
{
    private readonly PosetilacService _posetilacService;
    private readonly AdresaService _adresaService;

    public ObservableCollection<PosetilacDTO> Posetioci { get; } = new();

    public PosetilacController(PosetilacService posetilacService, AdresaService adresaService)
    {
        _posetilacService = posetilacService;
        _adresaService = adresaService;
        Ucitaj();
    }

    public void Ucitaj()
    {
        Posetioci.Clear();
        foreach (var p in _posetilacService.GetAll())
        {
            var adresa = _adresaService.GetById(p.AdresaId);
            string tekst = adresa == null ? "" : $"{adresa.Ulica} {adresa.Broj}, {adresa.Grad}";
            Posetioci.Add(new PosetilacDTO(p, tekst));
        }
    }

    public List<Adresa> SveAdrese()
    {
        return _adresaService.GetAll();
    }

    // Vraća poruku greške ili null ako je posetilac uspješno dodat.
    public string? Dodaj(PosetilacDTO dto)
    {
        string? greska = _posetilacService.Add(dto.ToModel());
        if (greska == null)
        {
            Ucitaj();
        }
        return greska;
    }

    // Vraća poruku greške ili null ako je izmjena uspjela.
    public string? Izmeni(PosetilacDTO dto)
    {
        Posetilac? postojeci = _posetilacService.GetById(dto.Id);
        if (postojeci == null)
        {
            return "Posetilac nije pronadjen.";
        }

        Posetilac izmenjen = dto.ToModel();
        izmenjen.ListaZeljaKnjigaIds = postojeci.ListaZeljaKnjigaIds;

        string? greska = _posetilacService.Update(izmenjen);
        if (greska == null)
        {
            Ucitaj();
        }
        return greska;
    }

    public bool Obrisi(PosetilacDTO dto)
    {
        bool uspeh = _posetilacService.Delete(dto.Id);
        if (uspeh)
        {
            Ucitaj();
        }
        return uspeh;
    }
}