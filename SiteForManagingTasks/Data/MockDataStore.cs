using SiteForManagingTasks.Models.Enums;
using SiteForManagingTasks.Models.Tasks;
using SiteForManagingTasks.Models.Users;
using TaskStatus = SiteForManagingTasks.Models.Enums.TaskStatus;

namespace SiteForManagingTasks.Data;

public class MockDataStore
{
    private readonly List<AppUser> _users = [];
    private readonly List<AppTask> _tasks = [];

    public IReadOnlyList<AppUser> Users => _users.AsReadOnly();
    public IReadOnlyList<AppTask> Tasks => _tasks.AsReadOnly();
    
    
    //Myslałem o zrobieniu ISeedable albo database seeder ale no chyba nie najlepiej by mi to wyszło
    public MockDataStore()
    {
        SeedUsers();
        SeedTasks();
    }

    private void SeedUsers()
    {
        _users.AddRange([
            new AppUser { Id = 1, Name = "Jan Kowalski",   Type = UserType.Developer, AssignedTaskIds = new List<int>()},
            new AppUser { Id = 2, Name = "Anna Nowak",     Type = UserType.Developer,  AssignedTaskIds = new List<int>() },
            new AppUser { Id = 3, Name = "Piotr Wiśniewski", Type = UserType.DevOps,  AssignedTaskIds = new List<int>() },
            new AppUser { Id = 4, Name = "Marta Zielińska", Type = UserType.DevOps,  AssignedTaskIds = new List<int>() },
            new AppUser { Id = 5, Name = "Tomasz Wójcik",  Type = UserType.Developer,  AssignedTaskIds = new List<int>() },
            new AppUser { Id = 6, Name = "Karolina Lis",   Type = UserType.DevOps,  AssignedTaskIds = new List<int>() },
        ]);
    }

    private void SeedTasks()
    {
         _tasks.AddRange([

        // ── Deployment ──────────────────────────────────────────
        new DeploymentTask
        {
            Id = 1,
            Title = "Wdrożenie systemu płatności",
            ShortDescription = "Wdrożenie bramki płatniczej na środowisko produkcyjne.",
            Difficulty = 5,
            Type = TaskType.Deployment,
            Deadline = new DateTime(2026, 5, 1),
            Scope = "Wdrożenie modułu płatności online wraz z integracją zewnętrznej bramki płatniczej PayU.",
            Status = TaskStatus.Todo
        },
        new DeploymentTask
        {
            Id = 2,
            Title = "Migracja bazy danych v2",
            ShortDescription = "Migracja schematu bazy do nowej wersji z zachowaniem danych.",
            Difficulty = 4,
            Type = TaskType.Deployment,
            Deadline = new DateTime(2026, 4, 15),
            Scope = "Migracja schematu bazy danych PostgreSQL do wersji v2 z pełnym zachowaniem historycznych rekordów.",
            Status = TaskStatus.Todo
        },
        new DeploymentTask
        {
            Id = 3,
            Title = "Deploy modułu raportów",
            ShortDescription = "Wdrożenie nowego modułu generowania raportów PDF.",
            Difficulty = 2,
            Type = TaskType.Deployment,
            Deadline = new DateTime(2026, 3, 30),
            Scope = "Wdrożenie modułu raportów PDF na środowisko stagingowe oraz produkcyjne po akceptacji QA.",
            Status = TaskStatus.Todo
        },

        // ── Maintenance ─────────────────────────────────────────
        new MaintenanceTask
        {
            Id = 4,
            Title = "Przegląd serwerów produkcyjnych",
            ShortDescription = "Kompleksowy przegląd i aktualizacja serwerów produkcyjnych.",
            Difficulty = 5,
            Type = TaskType.Maintenance,
            Deadline = new DateTime(2026, 4, 10),
            Services = "auth-service, payment-service, notification-service",
            Servers = "prod-srv-01, prod-srv-02, prod-srv-03",
            Status = TaskStatus.Todo
        },
        new MaintenanceTask
        {
            Id = 5,
            Title = "Aktualizacja certyfikatów SSL",
            ShortDescription = "Odnowienie certyfikatów SSL na wszystkich serwerach brzegowych.",
            Difficulty = 4,
            Type = TaskType.Maintenance,
            Deadline = new DateTime(2026, 3, 25),
            Services = "api-gateway, web-frontend",
            Servers = "edge-srv-01, edge-srv-02",
            Status = TaskStatus.Todo
        },
        new MaintenanceTask
        {
            Id = 6,
            Title = "Monitoring logów aplikacji",
            ShortDescription = "Konfiguracja i weryfikacja systemu monitoringu logów.",
            Difficulty = 3,
            Type = TaskType.Maintenance,
            Deadline = new DateTime(2026, 4, 5),
            Services = "log-aggregator, alert-service",
            Servers = "monitor-srv-01",
            Status = TaskStatus.Todo
        },
        new MaintenanceTask
        {
            Id = 7,
            Title = "Backup bazy danych",
            ShortDescription = "Weryfikacja i uruchomienie procesu backupu bazy danych.",
            Difficulty = 1,
            Type = TaskType.Maintenance,
            Deadline = new DateTime(2026, 3, 20),
            Services = "backup-service",
            Servers = "backup-srv-01",
            Status = TaskStatus.Todo
        },

        // ── Implementation ──────────────────────────────────────
        new ImplementationTask
        {
            Id = 8,
            Title = "Autoryzacja OAuth2",
            ShortDescription = "Implementacja pełnego flow OAuth2 z refresh tokenami.",
            Difficulty = 5,
            Type = TaskType.Implementation,
            Content = "Zaimplementować pełny flow autoryzacji OAuth2 z obsługą refresh tokenów oraz integracją z zewnętrznym providerem tożsamości (Azure AD). Uwzględnić obsługę wygasłych tokenów i automatyczne odświeżanie sesji.",
            Status = TaskStatus.Todo
        },
        new ImplementationTask
        {
            Id = 9,
            Title = "Refaktoryzacja modułu userów",
            ShortDescription = "Przepisanie modułu użytkowników zgodnie z Clean Architecture.",
            Difficulty = 5,
            Type = TaskType.Implementation,
            Content = "Przepisanie modułu zarządzania użytkownikami zgodnie z zasadami Clean Architecture i SOLID. Wydzielenie warstw: domain, application, infrastructure. Pokrycie unit testami na poziomie minimum 80%.",
            Status = TaskStatus.Todo
        },
        new ImplementationTask
        {
            Id = 10,
            Title = "Integracja z zewnętrznym API",
            ShortDescription = "Klient HTTP z obsługą błędów i retry policy.",
            Difficulty = 4,
            Type = TaskType.Implementation,
            Content = "Implementacja klienta HTTP do komunikacji z zewnętrznym API dostawcy danych. Obsługa błędów sieciowych, retry policy z exponential backoff, circuit breaker oraz logowanie wszystkich wywołań.",
            Status = TaskStatus.Todo
        },
        new ImplementationTask
        {
            Id = 11,
            Title = "Moduł powiadomień email",
            ShortDescription = "Serwis wysyłania emaili z szablonami HTML.",
            Difficulty = 3,
            Type = TaskType.Implementation,
            Content = "Zaimplementować serwis wysyłania powiadomień email z szablonami HTML przy użyciu biblioteki MailKit. Obsługa kolejki wiadomości, retry przy niepowodzeniu oraz raportowanie błędów dostarczenia.",
            Status = TaskStatus.Todo
        },
        new ImplementationTask
        {
            Id = 17,
            Title = "Przerwa bo skonczyłem wszystkie taski i jest dobrze",
            ShortDescription = "Structured logging przy użyciu Serilog.",
            Difficulty = 3,
            Type = TaskType.Implementation,
            Content = "Netfilx and chill z dziewczyną",
            Status = TaskStatus.Todo
        },
        new ImplementationTask
        {
            Id = 18,
            Title = "Przerwa bo skonczyłem wszystkie taski i jest dobrze",
            ShortDescription = "Structured logging przy użyciu Serilog.",
            Difficulty = 3,
            Type = TaskType.Implementation,
            Content = "Pomoc tacie",
            Status = TaskStatus.Todo
        },
        new ImplementationTask
        {
            Id = 12,
            Title = "Eksport danych do CSV",
            ShortDescription = "Funkcjonalność eksportu wybranych danych do formatu CSV.",
            Difficulty = 3,
            Type = TaskType.Implementation,
            Content = "Implementacja funkcjonalności eksportu wybranych danych do formatu CSV z możliwością filtrowania kolumn i zakresu dat. Obsługa dużych zbiorów danych przez streaming zamiast ładowania do pamięci.",
            Status = TaskStatus.Todo
        },
        new ImplementationTask
        {
            Id = 13,
            Title = "Walidacja formularzy rejestracji",
            ShortDescription = "Walidacja backendu dla formularza rejestracji.",
            Difficulty = 2,
            Type = TaskType.Implementation,
            Content = "Dodanie walidacji po stronie backendu dla formularza rejestracji użytkownika zgodnie ze specyfikacją. Walidacja formatu email, siły hasła, unikalności nazwy użytkownika oraz zwracanie czytelnych komunikatów błędów.",
            Status = TaskStatus.Todo
        },
        new ImplementationTask
        {
            Id = 14,
            Title = "Stronicowanie listy produktów",
            ShortDescription = "Paginacja dla endpointu produktów z sortowaniem.",
            Difficulty = 2,
            Type = TaskType.Implementation,
            Content = "Implementacja paginacji dla endpointu zwracającego listę produktów z sortowaniem i filtrowaniem po nazwie, kategorii oraz cenie. Zwracanie metadanych paginacji (total, page, pageSize) w nagłówkach odpowiedzi.",
            Status = TaskStatus.Todo
        },
        new ImplementationTask
        {
            Id = 15,
            Title = "Endpoint healthcheck",
            ShortDescription = "Endpoint /health zwracający status aplikacji.",
            Difficulty = 1,
            Type = TaskType.Implementation,
            Content = "Dodanie prostego endpointu /health zwracającego status aplikacji i jej zależności (baza danych, zewnętrzne API). Integracja z ASP.NET Core Health Checks.",
            Status = TaskStatus.Todo
        },
        new ImplementationTask
        {
            Id = 16,
            Title = "Logowanie zdarzeń systemowych",
            ShortDescription = "Structured logging przy użyciu Serilog.",
            Difficulty = 1,
            Type = TaskType.Implementation,
            Content = "Implementacja structured logging przy użyciu Serilog z zapisem do pliku i konsoli. Konfiguracja poziomów logowania per środowisko, rotacja plików logów oraz maskowanie danych wrażliwych.",
            Status = TaskStatus.Todo
        },
    ]);
    }
    
    //Wyłaczyłem walidacje tutaj, bo waliduje w serwisach, nie jest chyba potrzebna podwójna walidacja
    public void AssignedUserToTask(int userId,int taskId)
    {
        var user = _users.FirstOrDefault(u => u.Id == userId);
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        
        /*if (task is null || user is null || task.IsAssigned)
            return false;*/

        task.IsAssigned = true;
        task.AssignedUserId = userId;
        user.AssignedTaskIds.Add(taskId);
        //return true;
    }
    
    public void UnsignedUserToTask(int userId,int taskId)
    {
        var user = _users.FirstOrDefault(u => u.Id == userId);
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        
        /*if (task is null || user is null || task.IsAssigned)
            return false;*/
        
        task.IsAssigned = false;
        task.AssignedUserId = null;
        user.AssignedTaskIds.Remove(taskId);
        //return true;
    }
    
}