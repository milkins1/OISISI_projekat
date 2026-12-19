using Oisisi.Core.Models;

namespace Oisisi.WpfClient.DTO;

public sealed class KnjigaDTO
{
    public int Id { get; }
    public string Isbn { get; }
    public string Naziv { get; }
    public string Zanr { get; }
    public int GodinaIzdanja { get; }
    public decimal Cena { get; }
    public int BrojStrana { get; }
    public IReadOnlyList<int> AutoriIds { get; }
    public int IzdavacId { get; }

    public KnjigaDTO(Knjiga knjiga)
    {
        Id = knjiga.Id;
        Isbn = knjiga.Isbn;
        Naziv = knjiga.Naziv;
        Zanr = knjiga.Zanr;
        GodinaIzdanja = knjiga.GodinaIzdanja;
        Cena = knjiga.Cena;
        BrojStrana = knjiga.BrojStrana;
        AutoriIds = knjiga.AutoriIds.ToArray();
        IzdavacId = knjiga.IzdavacId;
    }
}
