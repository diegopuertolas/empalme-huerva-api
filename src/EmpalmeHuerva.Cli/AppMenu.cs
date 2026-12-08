using System.Net.Http.Json;
using EmpalmeHuerva.Cli.Models;
using Spectre.Console;

namespace EmpalmeHuerva.Cli;

public static class AppMenu
{
    public static async Task DisplayMenu(HttpClient http)
    {
        AnsiConsole.Write(new FigletText("Empalme Huerva").Color(Color.Green));
        AnsiConsole.MarkupLine($"[grey]Conectado a: {Markup.Escape(http.BaseAddress?.ToString() ?? "")}[/]\n");

        string option;

        do
        {
            option = ChooseOption();

            try
            {
                switch (option)
                {
                    case "1. Ver jugadores":
                        await GetPlayers(http);
                        break;
                    case "2. Ver partidos":
                        await GetMatches(http);
                        break;
                    case "3. Ver estadísticas":
                        await GetStats(http);
                        break;
                    case "4. Estado de la API (/health)":
                        await CheckHealth(http);
                        break;
                    case "0. Salir":
                        AnsiConsole.MarkupLine("\n[yellow]Saliendo del programa...[/]");
                        break;
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]No se pudo conectar con la API:[/] {Markup.Escape(ex.Message)}");
            }

            AnsiConsole.WriteLine();
        } while (option != "0. Salir");
    }

    public static string ChooseOption()
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .AddChoices(
                    "1. Ver jugadores",
                    "2. Ver partidos",
                    "3. Ver estadísticas",
                    "4. Estado de la API (/health)",
                    "0. Salir"));
    }

    public static async Task GetPlayers(HttpClient http)
    {
        var players = await http.GetFromJsonAsync<List<PlayerModel>>("api/players");

        if (players is null || players.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No hay jugadores registrados.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumns("Dorsal", "Nombre", "Posición", "Capitán");

        foreach (var player in players)
        {
            table.AddRow(
                player.JerseyNumber.ToString(),
                $"{player.FirstName} {player.LastName}",
                player.PositionAbbreviation,
                player.IsCaptain ? "[yellow]Sí[/]" : "No");
        }

        AnsiConsole.Write(table);
    }

    public static async Task GetMatches(HttpClient http)
    {
        var matches = await http.GetFromJsonAsync<List<MatchModel>>("api/matches");

        if (matches is null || matches.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No hay partidos registrados.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumns("Rival", "Fecha", "Resultado", "Estado");

        foreach (var match in matches)
        {
            table.AddRow(
                match.Opponent,
                match.MatchDate.ToString("dd/MM/yyyy HH:mm"),
                match.IsPlayed ? $"{match.GoalsFor} - {match.GoalsAgainst}" : "-",
                match.IsPlayed ? "[green]Jugado[/]" : "[grey]Pendiente[/]");
        }

        AnsiConsole.Write(table);
    }

    public static async Task GetStats(HttpClient http)
    {
        var summary = await http.GetFromJsonAsync<TeamSummaryModel>("api/stats/team-summary");

        if (summary is not null)
        {
            AnsiConsole.MarkupLine(
                $"\n[bold]Resumen del equipo:[/] {summary.MatchesPlayed} partidos | " +
                $"[green]{summary.Wins}V[/] [yellow]{summary.Draws}E[/] [red]{summary.Losses}D[/] | " +
                $"Goles: {summary.TotalGoalsFor}-{summary.TotalGoalsAgainst} (media {summary.AverageGoalsFor})\n");
        }

        var ranking = await http.GetFromJsonAsync<List<PlayerRankingModel>>("api/stats/players-ranking");

        if (ranking is null || ranking.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No hay estadísticas disponibles.[/]");
            return;
        }

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumns("Jugador", "Partidos", "Goles", "Asistencias", "Nota Media");

        foreach (var item in ranking)
        {
            table.AddRow(
                item.PlayerFullName,
                item.MatchesPlayed.ToString(),
                item.TotalGoals.ToString(),
                item.TotalAssists.ToString(),
                item.AverageRating.ToString("0.00"));
        }

        AnsiConsole.Write(table);
    }

    public static async Task CheckHealth(HttpClient http)
    {
        var response = await http.GetAsync("health");
        var body = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
            AnsiConsole.MarkupLine($"Estado de la API: [green]{Markup.Escape(body)}[/]");
        else
            AnsiConsole.MarkupLine($"Estado de la API: [red]{Markup.Escape(body)}[/]");
    }
}