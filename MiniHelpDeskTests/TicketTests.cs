
using MiniHelpDesk.Data;
using MiniHelpDesk.Models;

namespace MiniHelpDeskTests
{
    [TestClass]
    public class TicketTests
    {
        [TestMethod]
        public void AddTicket_ShouldAddTicket()
        {
            var repository = new InMemoryTicketRepository();

            var ticket = new Ticket
            {
                Title = "Problem z logowaniem",
                Description = "Nie mogę zalogować się do aplikacji",
                Priority = "Wysoki"
            };

            repository.Add(ticket);

            Assert.AreEqual(1, repository.GetAll().Count());
        }

        [TestMethod]
        public void AddTicket_ShouldAssignId()
        {
            var repository = new InMemoryTicketRepository();

            var ticket = new Ticket
            {
                Title = "Błąd aplikacji",
                Description = "Aplikacja nie uruchamia się"
            };

            repository.Add(ticket);

            Assert.IsTrue(ticket.Id > 0);
        }

        [TestMethod]
        public void AddTwoTickets_ShouldAssignDifferentIds()
        {
            var repository = new InMemoryTicketRepository();

            var ticket1 = new Ticket
            {
                Title = "Problem pierwszy",
                Description = "Opis pierwszego problemu"
            };

            var ticket2 = new Ticket
            {
                Title = "Problem drugi",
                Description = "Opis drugiego problemu"
            };

            repository.Add(ticket1);
            repository.Add(ticket2);

            Assert.AreNotEqual(ticket1.Id, ticket2.Id);
        }

        [TestMethod]
        public void GetById_ShouldReturnCorrectTicket()
        {
            var repository = new InMemoryTicketRepository();

            var ticket = new Ticket
            {
                Title = "Problem z aplikacją",
                Description = "Aplikacja działa nieprawidłowo"
            };

            repository.Add(ticket);

            var result = repository.GetById(ticket.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual(ticket.Id, result.Id);
        }

        [TestMethod]
        public void GetById_ShouldReturnNullWhenTicketDoesNotExist()
        {
            var repository = new InMemoryTicketRepository();

            var result = repository.GetById(999);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void Update_ShouldChangeTicketData()
        {
            var repository = new InMemoryTicketRepository();

            var ticket = new Ticket
            {
                Title = "Stary tytuł",
                Description = "Opis zgłoszenia"
            };

            repository.Add(ticket);

            ticket.Title = "Nowy tytuł";

            repository.Update(ticket);

            var result = repository.GetById(ticket.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual("Nowy tytuł", result.Title);
        }

        [TestMethod]
        public void Delete_ShouldRemoveTicket()
        {
            var repository = new InMemoryTicketRepository();

            var ticket = new Ticket
            {
                Title = "Zgłoszenie do usunięcia",
                Description = "Opis zgłoszenia"
            };

            repository.Add(ticket);

            repository.Delete(ticket.Id);

            Assert.AreEqual(0, repository.GetAll().Count());
        }

        [TestMethod]
        public void Validate_ShouldRejectEmptyTitle()
        {
            var ticket = new Ticket
            {
                Title = "",
                Description = "Opis zgłoszenia"
            };

            var result = TicketValidator.Validate(ticket);

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Validate_ShouldRejectTooShortDescription()
        {
            var ticket = new Ticket
            {
                Title = "Poprawny tytuł",
                Description = "ABC"
            };

            var result = TicketValidator.Validate(ticket);

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Validate_ShouldAcceptCorrectTicket()
        {
            var ticket = new Ticket
            {
                Title = "Problem z logowaniem",
                Description = "Nie mogę zalogować się do aplikacji",
                Priority = "Średni"
            };

            var result = TicketValidator.Validate(ticket);

            Assert.IsNull(result);
        }
    }
}
