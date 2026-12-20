using System.Collections.ObjectModel;
using Oisisi.Core.Models;
using Oisisi.Core.Services;
using Oisisi.WpfClient.DTO;

namespace Oisisi.WpfClient.Controllers;

public sealed class AutorController
{
    private readonly AutorService _autorService;
    private readonly AdresaService _adresaService;

    // Po uzoru na ObservableCollectionExample sa vežbe 6, tabela dobija obaveštenja o promenama kolekcije DTO objekata.
    public ObservableCollection<AutorDTO> Autori { get; } = new();

    public AutorController(AutorService autorService, AdresaService adresaService)
    {
        _autorService = autorService;
        _adresaService = adresaService;
        _autorService.AutoriPromenjeni += Ucitaj;
        Ucitaj();
    }

    public List<Adresa> SveAdrese() => _adresaService.GetAll();

    public string? Validiraj(AutorDTO unos) => _autorService.ValidirajZaCuvanje(unos.ToModel());

    public string? Sacuvaj(AutorDTO unos)
    {
        Autor autor = unos.ToModel();
        if (autor.Id == 0)
        {
            return _autorService.Add(autor);
        }

        Autor? postojeci = _autorService.GetById(autor.Id);
        if (postojeci == null)
        {
            return "Autor nije pronađen.";
        }

        autor.KnjigeIds = postojeci.KnjigeIds.ToList();
        return _autorService.Update(autor);
    }

    public string? Obrisi(AutorDTO autor) => _autorService.Delete(autor.Id);

    private void Ucitaj()
    {
        Autori.Clear();
        foreach (Autor autor in _autorService.GetAll())
        {
            Autori.Add(new AutorDTO(autor));
        }
    }
}
