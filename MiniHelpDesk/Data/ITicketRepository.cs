
using MiniHelpDesk.Models;

/*************************************************************************
 * nazwa klasy:
 * ITicketRepository
 *
 * opis:
 * Interfejs określa, jakie operacje można wykonywać na zgłoszeniach.
 * Zawiera metody do dodawania, usuwania, edytowania i pobierania zgłoszeń.
 *
 * pola / właściwości:
 * Brak pól i właściwości.
 * GetAll, metoda, pobiera wszystkie zgłoszenia
 * GetById, metoda, szuka zgłoszenia po numerze
 * Add, metoda, dodaje nowe zgłoszenie
 * Update, metoda, zmienia dane zgłoszenia
 * Delete, metoda, usuwa zgłoszenie
 *
 * autor:
 * Miłosz Szczypior
 *************************************************************************/

namespace MiniHelpDesk.Data;

public interface ITicketRepository
{
    List<Ticket> GetAll();

    Ticket? GetById(int id);

    void Add(Ticket ticket);

    void Update(Ticket ticket);

    void Delete(int id);
}
