using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Exceptions;
using CinemaApp.BLL.Services;
using CinemaApp.BLL;
using System.Globalization;
using Spectre.Console;

var appServices = CinemaAppFactory.Create(StorageType.File);
var movieService = appServices.Movies;
var sessionService = appServices.Sessions;
var ticketService = appServices.Tickets;
while (true)
{
    Console.Clear();
    AnsiConsole.Write(new FigletText("CINEMA").Centered().Color(Color.Gold1));
    AnsiConsole.Write(new Rule("[bold gold1]✦  PREMIERA GECƏSİ  ✦[/]").RuleStyle("red"));
    AnsiConsole.Write(new Panel(Align.Center(new Markup(
            "[bold white]AXŞAMINIZ XOŞ KEÇSİN[/]\n[grey]Film seçin, yerinizi ayırın və seansdan zövq alın.[/]")))
        .Border(BoxBorder.Double)
        .BorderColor(Color.DarkOrange)
        .Padding(1, 0));
    var dashboard = new Grid();
    dashboard.AddColumn();
    dashboard.AddColumn();
    dashboard.AddColumn();
    dashboard.AddRow(
        DashboardCard("01  /  FİLMLƏR", movieService.GetAll().Count.ToString(), Color.Gold1),
        DashboardCard("02  /  SEANSLAR", sessionService.GetAll().Count.ToString(), Color.Red),
        DashboardCard("SATILAN BİLETLƏR", appServices.Reports.GetMovieRevenueReport().TotalTicketCount.ToString(), Color.Green));
    AnsiConsole.Write(dashboard);
    AnsiConsole.WriteLine();

    switch (PromptMenu("Əsas menyu", "Filmlər", "Seanslar", "Bilet kassası", "Hesabatlar", "Çıxış"))
    {
        case "Filmlər": MoviesMenu(); break;
        case "Seanslar": SessionsMenu(); break;
        case "Bilet kassası": TicketsMenu(); break;
        case "Hesabatlar": ReportsMenu(); break;
        case "Çıxış": return;
    }
}

void TicketsMenu()
{
    while (true)
    {
        Console.Clear();
        RenderHeader("BİLET KASSASI", "Oturacaq seçimi və bilet əməliyyatları");

        switch (PromptMenu("Bölmə seç", "Oturacaq xəritəsi", "Bilet sat", "Bileti qaytar", "Seansın biletləri", "Geri"))
        {
            case "Oturacaq xəritəsi": ShowSeatMap(); break;
            case "Bilet sat": SellTicket(); break;
            case "Bileti qaytar": ReturnTicket(); break;
            case "Seansın biletləri": ListTickets(); break;
            case "Geri": return;
        }
    }
}

void ReportsMenu()
{
    while (true)
    {
        Console.Clear();
        RenderHeader("HESABATLAR", "Satış və seans doluluğu üzrə məlumatlar");

        switch (PromptMenu("Hesabat seç", "Film üzrə gəlir", "Seansların doluluğu", "Geri"))
        {
            case "Film üzrə gəlir": ShowRevenueReport(); break;
            case "Seansların doluluğu": ShowOccupancyReport(); break;
            case "Geri": return;
        }
    }
}

void ShowRevenueReport()
{
    Console.Clear();
    RenderHeader("FİLM ÜZRƏ GƏLİR", "Satılmış biletlərdən əldə olunan gəlir");
    var report = appServices.Reports.GetMovieRevenueReport();

    if (report.Movies.Count == 0)
    {
        Console.WriteLine("Hesabat üçün film yoxdur.");
    }
    else
    {
        var table = CreateTable("Film", "Satılan bilet", "Gəlir");
        foreach (var movie in report.Movies)
            table.AddRow(Markup.Escape(movie.MovieTitle), movie.TicketCount.ToString(), $"{movie.Revenue:0.00}");
        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"[bold]Cəmi bilet:[/] [cyan]{report.TotalTicketCount}[/]");
        AnsiConsole.MarkupLine($"[bold]Ümumi gəlir:[/] [green]{report.TotalRevenue:0.00}[/]");
    }
    Pause();
}

void ShowOccupancyReport()
{
    Console.Clear();
    RenderHeader("SEANSLARIN DOLULUQ HESABATI", "Hər seansda neçə yerin tutulduğunu göstərir");
    var sessions = appServices.Reports.GetSessionOccupancyReport();

    if (sessions.Count == 0)
    {
        Console.WriteLine("Hesabat üçün seans yoxdur.");
    }
    else
    {
        var table = CreateTable("Id", "Film", "Zal", "Başlama vaxtı", "Satılıb", "Tutum", "Doluluq");
        foreach (var session in sessions)
            table.AddRow(session.SessionId.ToString(), Markup.Escape(session.MovieTitle), session.Hall.ToString(),
                session.StartTime.ToString("dd.MM.yyyy HH:mm"), session.SoldTicketCount.ToString(),
                session.Capacity.ToString(), $"{session.OccupancyPercentage:0.0}%");
        AnsiConsole.Write(table);
    }
    Pause();
}

void ShowSeatMap()
{
    Console.Clear();
    RenderHeader("OTURACAQ XƏRİTƏSİ", "Seans üçün boş və satılmış yerlər");

    RunMovieAction(() =>
    {
        var sessionId = ReadInt("Seans Id-si: ");
        DrawSeatMap(sessionId);
    });
}

void DrawSeatMap(int sessionId)
{
    var tickets = ticketService.GetTicketsForSession(sessionId);
    var columns = new[] { "Sıra", "1", "2", "3", "4", "5", "6", "7", "8" };
    var table = CreateTable(columns);

    for (var row = 1; row <= 5; row++)
    {
        var cells = new string[9];
        cells[0] = row.ToString();

        for (var seat = 1; seat <= 8; seat++)
        {
            var isSold = tickets.Any(ticket =>
                ticket.Row == row && ticket.Seat == seat);

            cells[seat] = isSold
                ? $"[red]{Markup.Escape("[X]")}[/]"
                : $"[green]{Markup.Escape("[ ]")}[/]";
        }
        table.AddRow(cells);
    }

    AnsiConsole.MarkupLine("[grey]Satılıb:[/] [red][[X]][/]    [grey]Boş:[/] [green][[ ]][/]");
    AnsiConsole.Write(table);
}

void SellTicket()
{
    ListSessions(sessionService.GetAll());

    Console.Clear();
    RenderHeader("BİLET SAT", "Seans və oturacaq seçərək satış et");

    RunMovieAction(() =>
    {
        var sessionId = ReadInt("Seans Id-si: ");
        DrawSeatMap(sessionId);

        var row = ReadInt("Sıra (1–5): ");
        var seat = ReadInt("Yer (1–8): ");
        var customerName = ReadText("Müştərinin adı: ");
        var customerAge = ReadInt("Müştərinin yaşı: ");

        var ticket = ticketService.SellTicket(
            sessionId, row, seat, customerName, customerAge);

        AnsiConsole.MarkupLine($"[green]Bilet satıldı. Bilet Id-si: {ticket.Id}[/]");
        AnsiConsole.MarkupLine($"[cyan]Yer:[/] sıra {ticket.Row}, yer {ticket.Seat}");
        AnsiConsole.MarkupLine($"[cyan]Qiymət:[/] {ticket.Price:0.00}");
    });
}

void ReturnTicket()
{
    Console.Clear();
    RenderHeader("BİLETİ QAYTAR", "Qaytarmaq istədiyin biletin nömrəsini daxil et");

    RunMovieAction(() =>
    {
        var ticketId = ReadInt("Bilet Id-si: ");
        ticketService.ReturnTicket(ticketId);
        AnsiConsole.MarkupLine("[green]Bilet qaytarıldı.[/]");
    });
}

void ListTickets()
{
    Console.Clear();
    RenderHeader("SEANSIN BİLETLƏRİ", "Seçilmiş seans üçün satılmış biletlər");

    RunMovieAction(() =>
    {
        var sessionId = ReadInt("Seans Id-si: ");
        var tickets = ticketService.GetTicketsForSession(sessionId);

        if (tickets.Count == 0)
        {
            Console.WriteLine("Bu seans üçün bilet satılmayıb.");
            return;
        }

        var table = CreateTable("Id", "Sıra", "Yer", "Müştəri", "Qiymət");

        foreach (var ticket in tickets)
        {
            table.AddRow(ticket.Id.ToString(), ticket.Row.ToString(), ticket.Seat.ToString(),
                Markup.Escape(ticket.CustomerName), $"{ticket.Price:0.00}");
        }
        AnsiConsole.Write(table);
    });
}

void MoviesMenu()
{
    while (true)
    {
        Console.Clear();
        RenderHeader("FİLMLƏR", "Film siyahısını idarə et");

        switch (PromptMenu("Bölmə seç", "Siyahı", "Əlavə et", "Yenilə", "Sil", "Axtar", "Geri"))
        {
            case "Siyahı": ListMovies(movieService.GetAll()); break;
            case "Əlavə et": AddMovie(); break;
            case "Yenilə": UpdateMovie(); break;
            case "Sil": DeleteMovie(); break;
            case "Axtar": SearchMovies(); break;
            case "Geri": return;
        }
    }
}

void AddMovie()
{
    Console.Clear();
    RenderHeader("YENİ FİLM", "Yeni film məlumatlarını daxil et");
    RunMovieAction(() =>
    {
        var movie = movieService.Add(
            ReadText("Filmin adı: "),
            ReadText("Janr: "),
            ReadInt("Müddət (dəqiqə): "),
            ReadInt("Yaş həddi (0, 6, 12, 16, 18): "));
        Console.WriteLine($"Film əlavə edildi. Id: {movie.Id}");
    });
}

void UpdateMovie()
{
    Console.Clear();
    RenderHeader("FİLMİ YENİLƏ", "Mövcud filmin məlumatlarını dəyiş");
    RunMovieAction(() =>
    {
        var id = ReadInt("Yenilənəcək filmin Id-si: ");
        var movie = movieService.Update(
            id,
            ReadText("Yeni ad: "),
            ReadText("Yeni janr: "),
            ReadInt("Yeni müddət (dəqiqə): "),
            ReadInt("Yeni yaş həddi (0, 6, 12, 16, 18): "));
        Console.WriteLine($"'{movie.Title}' yeniləndi.");
    });
}

void DeleteMovie()
{
    Console.Clear();
    RenderHeader("FİLMİ SİL", "Silmək istədiyin filmin nömrəsini daxil et");
    RunMovieAction(() =>
    {
        var id = ReadInt("Silinəcək filmin Id-si: ");
        movieService.Delete(id);
        Console.WriteLine("Film silindi.");
    });
}

void SearchMovies()
{
    Console.Clear();
    RenderHeader("FİLM AXTAR", "Film adının hamısını və ya bir hissəsini yaz");
    RunMovieAction(() =>
    {
        var query = ReadText("Adın bir hissəsi: ");
        ListMovies(movieService.SearchByTitle(query));
    });
}

void SessionsMenu()
{
    while (true)
    {
        Console.Clear();
        RenderHeader("SEANSLAR", "Seansları yarat və idarə et");

        switch (PromptMenu("Bölmə seç", "Siyahı", "Əlavə et", "Yenilə", "Sil", "Bugünkü seanslar", "Geri"))
        {
            case "Siyahı": ListSessions(sessionService.GetAll()); break;
            case "Əlavə et": AddSession(); break;
            case "Yenilə": UpdateSession(); break;
            case "Sil": DeleteSession(); break;
            case "Bugünkü seanslar": ListSessions(sessionService.GetToday()); break;
            case "Geri": return;
        }
    }
}

void AddSession()
{
    Console.Clear();
    RenderHeader("YENİ SEANS", "Film, zal, vaxt və bilet qiymətini seç");
    ListMovies(movieService.GetAll());
    RunMovieAction(() =>
    {
        var session = sessionService.Add(
            ReadInt("Film Id-si: "),
            ReadInt("Zal (1–3): "),
            ReadDateTime("Başlama vaxtı (dd.MM.yyyy HH:mm): "),
            ReadDecimal("Bilet qiyməti: "));
        Console.WriteLine($"Seans əlavə edildi. Id: {session.Id}");
    });
}

void UpdateSession()
{
    Console.Clear();
    RenderHeader("SEANSI YENİLƏ", "Seans məlumatlarını dəyiş");
    ListSessions(sessionService.GetAll());
    RunMovieAction(() =>
    {
        var id = ReadInt("Yenilənəcək seansın Id-si: ");
        ListMovies(movieService.GetAll());
        var session = sessionService.Update(
            id,
            ReadInt("Film Id-si: "),
            ReadInt("Zal (1–3): "),
            ReadDateTime("Başlama vaxtı (dd.MM.yyyy HH:mm): "),
            ReadDecimal("Bilet qiyməti: "));
        Console.WriteLine($"Seans yeniləndi. Id: {session.Id}");
    });
}

void DeleteSession()
{
    Console.Clear();
    RenderHeader("SEANSI SİL", "Silmək istədiyin seansın nömrəsini daxil et");
    RunMovieAction(() =>
    {
        var id = ReadInt("Silinəcək seansın Id-si: ");
        sessionService.Delete(id);
        Console.WriteLine("Seans silindi.");
    });
}

void ListSessions(IReadOnlyList<SessionDto> sessions)
{
    Console.Clear();
    RenderHeader("SEANSLAR", "Vaxta görə sıralanmış seans siyahısı");
    if (sessions.Count == 0)
    {
        Console.WriteLine("Seans tapılmadı.");
    }
    else
    {
        var table = CreateTable("Id", "Film", "Zal", "Başlama", "Bitmə", "Qiymət");
        foreach (var session in sessions)
            table.AddRow(session.Id.ToString(), Markup.Escape(session.MovieTitle), session.Hall.ToString(),
                session.StartTime.ToString("dd.MM.yyyy HH:mm"), session.EndTime.ToString("HH:mm"), $"{session.Price:0.00}");
        AnsiConsole.Write(table);
    }
    Pause();
}

void ListMovies(IReadOnlyList<MovieDto> movies)
{
    Console.Clear();
    RenderHeader("FİLMLƏRİN SİYAHISI", "Sistemdə saxlanılan filmlər");
    if (movies.Count == 0)
    {
        Console.WriteLine("Film tapılmadı.");
    }
    else
    {
        var table = CreateTable("Id", "Ad", "Janr", "Müddət", "Yaş");
        foreach (var movie in movies)
            table.AddRow(movie.Id.ToString(), Markup.Escape(movie.Title), Markup.Escape(movie.Genre),
                movie.DurationMinutes.ToString(), $"{movie.AgeLimit}+");
        AnsiConsole.Write(table);
    }
    Pause();
}

void RunMovieAction(Action action)
{
    try
    {
        action();
    }
    catch (BusinessException exception)
    {
        AnsiConsole.MarkupLine($"[red]Xəta:[/] {Markup.Escape(exception.Message)}");
    }
    catch (FormatException exception)
    {
        AnsiConsole.MarkupLine($"[red]Xəta:[/] {Markup.Escape(exception.Message)}");
    }
    Pause();
}

DateTime ReadDateTime(string prompt)
{
    Console.Write(prompt);
    var input = Console.ReadLine();
    if (!DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var value))
        throw new FormatException("Tarixi dd.MM.yyyy HH:mm formatında daxil edin.");
    return value;
}

decimal ReadDecimal(string prompt)
{
    Console.Write(prompt);
    if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out var value))
        throw new FormatException("Qiyməti düzgün daxil edin.");
    return value;
}

string PromptMenu(string title, params string[] choices) => AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title($"[bold gold1]◆  {Markup.Escape(title)}[/]")
        .HighlightStyle(new Style(Color.Black, Color.Gold1))
        .PageSize(10)
        .AddChoices(choices));

Table CreateTable(params string[] headers)
{
    var table = new Table()
        .Border(TableBorder.HeavyHead)
        .BorderColor(Color.DarkOrange)
        .Expand();

    foreach (var header in headers)
        table.AddColumn(new TableColumn($"[bold gold1]{Markup.Escape(header)}[/]").Centered());

    return table;
}

void RenderHeader(string title, string subtitle)
{
    AnsiConsole.Write(new Rule($"[bold gold1]✦  {Markup.Escape(title)}  ✦[/]").RuleStyle("red"));
    AnsiConsole.Write(new Panel(new Markup($"[grey]NOW SHOWING  /  {Markup.Escape(subtitle)}[/]"))
        .Border(BoxBorder.Double)
        .BorderColor(Color.DarkOrange)
        .Padding(1, 0));
}

Panel DashboardCard(string title, string value, Color color) => new Panel(
        new Rows(
            new Markup($"[bold white]{Markup.Escape(title)}[/]"),
            new Markup($"[bold {color.ToString()}]{Markup.Escape(value)}[/]")))
    .Border(BoxBorder.Double)
    .BorderColor(color)
    .Padding(2, 0)
    .Expand();

string ReadText(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine() ?? string.Empty;
}

int ReadInt(string prompt)
{
    Console.Write(prompt);
    if (!int.TryParse(Console.ReadLine(), out var value))
        throw new FormatException("rəqəm formatı düzgün deyil.");
    return value;
}

void Pause()
{
    Console.WriteLine();
    Console.Write("Davam etmək üçün Enter basın...");
    Console.ReadLine();
}
