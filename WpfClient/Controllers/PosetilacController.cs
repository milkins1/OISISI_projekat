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
}