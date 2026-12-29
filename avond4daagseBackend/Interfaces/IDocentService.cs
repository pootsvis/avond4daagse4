using Avond4DaagseBackend.DTOs;
using Avond4DaagseBackend.Models;

namespace Avond4DaagseBackend.Interfaces;

public interface IDocentService
{
    // Door een beheerder: maakt een gebruiker met de rol Docent en een school
    Task<Gebruiker> CreateDocent(CreateDocentDto docentDto);

    // De school komt uit de database op basis van de ingelogde gebruiker, nooit uit de aanvraag
    Task<List<DocentLeerlingResponse>> GetLeerlingen(int gebruikerId);
    Task<List<DocentInschrijvingResponse>> GetInschrijvingen(int gebruikerId);
}
