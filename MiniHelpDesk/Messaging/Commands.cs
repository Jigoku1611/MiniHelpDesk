
using MiniHelpDesk.Models;

/**********************************************************************
 * nazwa klasy:
 * AddTicketCommand
 *
 * opis:
 * Klasa przechowuje dane potrzebne do dodania nowego zgłoszenia
 *
 * właściwość:
 * Ticket, Ticket, zgłoszenie do dodania
 *
 * autor:
 * Miłosz Szczypior
 **********************************************************************/

namespace MiniHelpDesk.Messaging;

public class AddTicketCommand
{
    public Ticket Ticket { get; set; }

    public AddTicketCommand(Ticket ticket)
    {
        Ticket = ticket;
    }
}

/************************************************************************
 * nazwa klasy:
 * DeleteTicketCommand
 *
 * opis:
 * Klasa przechowuje numer zgłoszenia, które ma zostać usunięte
 *
 * właściwość:
 * Id, int, numer usuwanego zgłoszenia
 *
 * autor:
 * Miłosz Szczypior
 *************************************************************************/

public class DeleteTicketCommand
{
    public int Id { get; set; }

    public DeleteTicketCommand(int id)
    {
        Id = id;
    }
}

/*********************************************************************
 * nazwa klasy:
 * UpdateTicketCommand
 *
 * opis:
 * Klasa przechowuje dane zgłoszenia, które ma zostać zmienione
 *
 * pole / właściwość:
 * Ticket, Ticket, zgłoszenie do edycji
 *
 * autor:
 * Miłosz Szczypior
 **********************************************************************/

public class UpdateTicketCommand
{
    public Ticket Ticket { get; set; }

    public UpdateTicketCommand(Ticket ticket)
    {
        Ticket = ticket;
    }
}

/*************************************************************************
 * nazwa klasy:
 * ChangeStatusCommand
 *
 * opis:
 * Klasa przechowuje dane potrzebne do zmiany statusu zgłoszenia
 *
 * właściwości:
 * Id, int, numer zgłoszenia
 * Status, string, nowy status zgłoszenia
 *
 * autor:
 * Miłosz Szczypior
 ************************************************************************/

public class ChangeStatusCommand
{
    public int Id { get; set; }
    public string Status { get; set; }

    public ChangeStatusCommand(int id, string status)
    {
        Id = id;
        Status = status;
    }
}
