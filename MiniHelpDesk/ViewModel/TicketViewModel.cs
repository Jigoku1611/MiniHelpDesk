
using System.Collections.ObjectModel;
using System.ComponentModel;
using MiniHelpDesk.Models;
using MiniHelpDesk.Data;
using MiniHelpDesk.Messaging;

/*************************************************************************
 * nazwa klasy:
 * TicketViewModel
 *
 * opis:
 * Klasa łączy dane zgłoszeń z interfejsem użytkownika.
 * Obsługuje dodawanie, edytowanie, usuwanie i zmianę statusu.
 *
 * pola / właściwości:
 * repository, ITicketRepository, dostęp do zgłoszeń
 * handlers, Handlers, obsługa operacji na zgłoszeniach
 * commandBus, CommandBus, przekazywanie komend i zapytań
 * Tickets, ObservableCollection<Ticket>, lista zgłoszeń
 * SelectedTicket, Ticket, aktualnie wybrane zgłoszenie
 * Title, string, wpisywany tytuł
 * Description, string, wpisywany opis
 * Priority, string, wybrany priorytet
 * Message, string, komunikat dla użytkownika
 *
 * autor:
 * Miłosz Szczypior
 *************************************************************************/

namespace MiniHelpDesk.ViewModels;

public class TicketViewModel : INotifyPropertyChanged
{
    private ITicketRepository repository;
    private Handlers handlers;
    private CommandBus commandBus;

    public ObservableCollection<Ticket> Tickets { get; set; }
        = new ObservableCollection<Ticket>();

    private Ticket? selectedTicket;

    public Ticket? SelectedTicket
    {
        get { return selectedTicket; }
        set
        {
            selectedTicket = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("SelectedTicket"));

            if (selectedTicket != null)
            {
                Title = selectedTicket.Title;
                Description = selectedTicket.Description;
                Priority = selectedTicket.Priority;
            }
        }
    }

    private string title = "";

    public string Title
    {
        get { return title; }
        set
        {
            title = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Title"));
        }
    }

    private string description = "";

    public string Description
    {
        get { return description; }
        set
        {
            description = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Description"));
        }
    }

    private string priority = "Średni";

    public string Priority
    {
        get { return priority; }
        set
        {
            priority = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Priority"));
        }
    }

    private string message = "";

    public string Message
    {
        get { return message; }
        set
        {
            message = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Message"));
        }
    }

    public RelayCommand AddCommand { get; set; }
    public RelayCommand UpdateCommand { get; set; }
    public RelayCommand DeleteCommand { get; set; }
    public RelayCommand ClearCommand { get; set; }

    public TicketViewModel()
    {
        repository = new InMemoryTicketRepository();
        handlers = new Handlers(repository);
        commandBus = new CommandBus(handlers);

        AddCommand = new RelayCommand(AddTicket);
        UpdateCommand = new RelayCommand(UpdateTicket);
        DeleteCommand = new RelayCommand(DeleteTicket);
        ClearCommand = new RelayCommand(ClearForm);

        RefreshTickets();
    }

    private void RefreshTickets()
    {
        Tickets.Clear();

        List<Ticket> list = commandBus.Send(new GetAllTicketsQuery());

        foreach (Ticket ticket in list)
        {
            Tickets.Add(ticket);
        }
    }

    private void AddTicket()
    {
        Ticket ticket = new Ticket();

        ticket.Title = Title;
        ticket.Description = Description;
        ticket.Priority = Priority;

        string? error = TicketValidator.Validate(ticket);

        if (error != null)
        {
            Message = error;
            return;
        }

        commandBus.Send(new AddTicketCommand(ticket));

        Message = "Dodano zgłoszenie.";
        RefreshTickets();
        ClearForm();
    }

    private void UpdateTicket()
    {
        if (SelectedTicket == null)
        {
            Message = "Wybierz zgłoszenie do edycji.";
            return;
        }

        Ticket ticket = new Ticket();

        ticket.Id = SelectedTicket.Id;
        ticket.Title = Title;
        ticket.Description = Description;
        ticket.Priority = Priority;
        ticket.Status = SelectedTicket.Status;

        string? error = TicketValidator.Validate(ticket);

        if (error != null)
        {
            Message = error;
            return;
        }

        commandBus.Send(new UpdateTicketCommand(ticket));

        Message = "Zmieniono zgłoszenie.";
        RefreshTickets();
        ClearForm();
    }

    private void DeleteTicket()
    {
        if (SelectedTicket == null)
        {
            Message = "Wybierz zgłoszenie do usunięcia.";
            return;
        }

        commandBus.Send(new DeleteTicketCommand(SelectedTicket.Id));

        Message = "Usunięto zgłoszenie.";
        RefreshTickets();
        ClearForm();
    }

    private void ClearForm()
    {
        Title = "";
        Description = "";
        Priority = "Średni";
        SelectedTicket = null;
    }

    public void ChangeStatus(int id, string status)
    {
        commandBus.Send(new ChangeStatusCommand(id, status));

        RefreshTickets();
        Message = "Zmieniono status zgłoszenia.";
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
