using Spectre.Console;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Ordered lists
var names = new[] { "Andrea", "Fabio", "Kerim", "Simone" };
var surnames = new[] { "Ben Toumia", "Cavuoti", "Locatelli", "Miniera" };

bool tryAgain = true;
while (tryAgain)
{
    // Select name
    var name = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Select your name:")
            .PageSize(10)
            .AddChoices(names)
    );
    // Select surname
    var surname = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Select your surname:")
            .PageSize(10)
            .AddChoices(surnames)
    );

    if (name == "Kerim" && surname == "Ben Toumia")
    {
        var today = DateTime.Today;

        if (today.Month == 8 && today.Day == 8)
        {
            AnsiConsole.Write(new FigletText("Happy Birthday!").Centered().Color(Color.Fuchsia));

            AnsiConsole.MarkupLine("[yellow]Here is your cake:[/]");
            var cake = @"      ,,,,,,,,,,,,,,,,,,,,
     |:H:a:p:p:y:|
   __|___________|__
  |^^^^^^^^^^^^^^^^^|
  |:B:i:r:t:h:d:a:y:|
  |                 |
  ~~~~~~~~~~~~~~~~~~~";
            AnsiConsole.WriteLine(cake);
        }
        else
        {
            AnsiConsole.MarkupLine("[yellow]Come back on the 8th of August![/]");
        }
    }
    else if (name == "Fabio" && surname == "Ben Toumia")
    {
        AnsiConsole.MarkupLine("[green]Wrong Ben Toumia, but still a cool man! 🔥[/]");
    }
    else if (name == "Simone" && surname == "Cavuoti")
    {
        AnsiConsole.MarkupLine("[blue]I heard that he is a smart, handsome and funny guy! 😉[/]");
    }
    else
    {
        AnsiConsole.MarkupLine($"[red]Sorry {name} {surname}, no cake for you![/]");
    }

    var action = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("What do you want to do?")
            .AddChoices("Try again", "Exit")
    );
    tryAgain = action == "Try again";
}
