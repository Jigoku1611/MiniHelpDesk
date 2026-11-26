
using System.ComponentModel;

/*************************************************************************
 * nazwa klasy:
 * Ticket
 *
 * opis:
 * Klasa przechowuje informacje o zgłoszeniu.
 * Informuje program o zmianach danych za pomocą INotifyPropertyChanged.
 *
 * pola / właściwości:
 * Id, int, numer zgłoszenia
 * Title, string, tytuł zgłoszenia
 * Description, string, opis problemu
 * Priority, string, priorytet zgłoszenia
 * Status, string, status zgłoszenia
 * CreatedAt, DateTime, data utworzenia zgłoszenia
 *
 * autor:
 * Miłosz Szczypior
 *************************************************************************/

namespace MiniHelpDesk.Models;

public class Ticket : INotifyPropertyChanged
{
    public int Id { get; set; }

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

    private string status = "Nowe";
    public string Status
    {
        get { return status; }
        set
        {
            status = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Status"));
        }
    }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public event PropertyChangedEventHandler? PropertyChanged;
}
