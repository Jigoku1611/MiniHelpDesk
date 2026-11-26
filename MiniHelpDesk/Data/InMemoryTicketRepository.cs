
using MiniHelpDesk.Models;

/*************************************************************************
 * nazwa klasy:
 * InMemoryTicketRepository
 *
 * opis:
 * Klasa przechowuje zgłoszenia w pamięci programu.
 * Umożliwia dodawanie, pobieranie, edytowanie i usuwanie zgłoszeń.
 * Każde nowe zgłoszenie otrzymuje kolejny numer.
 *
 * pola / właściwości:
 * tickets, List<Ticket>, lista przechowująca zgłoszenia
 * nextId, int, numer następnego zgłoszenia
 *
 * autor:
 * Miłosz Szczypior
 *************************************************************************/

namespace MiniHelpDesk.Data;

public class InMemoryTicketRepository : ITicketRepository
{
    private List<Ticket> tickets = new List<Ticket>();

    private int nextId = 1;

    public List<Ticket> GetAll()
    {
        return tickets;
    }

    public Ticket? GetById(int id)
    {
        return tickets.FirstOrDefault(t => t.Id == id);
    }

    public void Add(Ticket ticket)
    {
        ticket.Id = nextId;
        nextId++;

        tickets.Add(ticket);
    }

    public void Update(Ticket ticket)
    {
        Ticket? oldTicket = GetById(ticket.Id);

        if (oldTicket != null)
        {
            oldTicket.Title = ticket.Title;
            oldTicket.Description = ticket.Description;
            oldTicket.Priority = ticket.Priority;
            oldTicket.Status = ticket.Status;
        }
    }

    public void Delete(int id)
    {
        Ticket? ticket = GetById(id);

        if (ticket != null)
        {
            tickets.Remove(ticket);
        }
    }
}
