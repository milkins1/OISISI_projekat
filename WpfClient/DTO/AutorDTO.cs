using Oisisi.Core.Models;

namespace Oisisi.WpfClient.DTO;

// Na osnovu VehicleDTO iz primera MVCExample sa vežbe 7 prilagođeno je mapiranje podataka autora za tabelu i obrazac.
public sealed class AutorDTO
{
    public int Id { get; init; }
    public string Ime { get; init; } = string.Empty;
    public string Prezime { get; init; } = string.Empty;
    public DateTime DatumRodjenja { get; init; }
    public int AdresaId { get; init; }
    public string KontaktTelefon { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string BrojLicneKarte { get; init; } = string.Empty;
    public int GodineIskustva { get; init; }

    public AutorDTO()
    {
    }

    public AutorDTO(Autor autor)
    {
        Id = autor.Id;
        Ime = autor.Ime;
        Prezime = autor.Prezime;
        DatumRodjenja = autor.DatumRodjenja;
        AdresaId = autor.AdresaId;
        KontaktTelefon = autor.KontaktTelefon;
        Email = autor.Email;
        BrojLicneKarte = autor.BrojLicneKarte;
        GodineIskustva = autor.GodineIskustva;
    }

    public Autor ToModel()
    {
        return new Autor
        {
            Id = Id,
            Ime = Ime.Trim(),
            Prezime = Prezime.Trim(),
            DatumRodjenja = DatumRodjenja,
            AdresaId = AdresaId,
            KontaktTelefon = KontaktTelefon.Trim(),
            Email = Email.Trim(),
            BrojLicneKarte = BrojLicneKarte.Trim(),
            GodineIskustva = GodineIskustva
        };
    }
}
