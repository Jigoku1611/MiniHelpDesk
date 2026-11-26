
/*************************************************************************
 * nazwa klasy:
 * CommandBus
 *
 * opis:
 * Klasa przekazuje komendy i zapytania do klasy Handlers.
 * Dzięki temu inne części programu nie muszą bezpośrednio
 * wywoływać metod repozytorium.
 *
 * pola / właściwości:
 * handlers, Handlers, obiekt obsługujący komendy i zapytania
 *
 * autor:
 * Miłosz Szczypior
 *************************************************************************/

namespace MiniHelpDesk.Messaging;

public class CommandBus
{
    private Handlers handlers;

    public CommandBus(Handlers handlers)
    {
        this.handlers = handlers;
    }

    public void Send(AddTicketCommand command)
    {
        handlers.Add(command);
    }

    public void Send(DeleteTicketCommand command)
    {
        handlers.Delete(command);
    }

    public void Send(UpdateTicketCommand command)
    {
        handlers.Update(command);
    }

    public void Send(ChangeStatusCommand command)
    {
        handlers.ChangeStatus(command);
    }

    public List<MiniHelpDesk.Models.Ticket> Send(GetAllTicketsQuery query)
    {
        return handlers.GetAll(query);
    }

    public MiniHelpDesk.Models.Ticket? Send(GetTicketByIdQuery query)
    {
        return handlers.GetById(query);
    }
}
