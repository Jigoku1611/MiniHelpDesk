
/*************************************************************************
 * nazwa klasy:
 * TicketValidator
 *
 * opis:
 * Klasa sprawdza, czy dane wpisane przez użytkownika są poprawne.
 *
 * pola / właściwości:
 * Brak pól i właściwości.
 *
 * autor:
 * Miłosz Szczypior
 *************************************************************************/

namespace MiniHelpDesk.Models;

public static class TicketValidator
{
    public static string? Validate(Ticket ticket)
    {
        if (ticket == null)
            return "Nie podano zgłoszenia.";

        if (string.IsNullOrWhiteSpace(ticket.Title))
            return "Podaj tytuł zgłoszenia.";

        if (ticket.Title.Trim().Length < 3 ||
            ticket.Title.Trim().Length > 60)
            return "Tytuł musi mieć od 3 do 60 znaków.";

        if (string.IsNullOrWhiteSpace(ticket.Description))
            return "Podaj opis zgłoszenia.";

        if (ticket.Description.Trim().Length < 5 ||
            ticket.Description.Trim().Length > 500)
            return "Opis musi mieć od 5 do 500 znaków.";

        if (ticket.Priority != "Niski" &&
            ticket.Priority != "Średni" &&
            ticket.Priority != "Wysoki")
            return "Nieprawidłowy priorytet.";

        return null;
    }
}
