using Spectre.Console;

namespace Ui_exapless
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var name = "[bold] John Dwarfcrusher[/]";
            var lastname = "[bold] [/]";
            var race = "Elf";
            var description = "A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.A wise and battle-hardened ranger from the northern forests.";
            var gender = "Male";
            var age = 134;
            var level = 12;
            var characterClass = "Ranger";
            var otherInfo = "Carries an ancient bow said to be blessed by the moon goddess.";

            var table = new Table()
                .Border(TableBorder.Simple)
                .BorderColor(Color.Orange1)
                .AddColumn(new TableColumn("").RightAligned())
                .AddColumn(new TableColumn($"{name.ToUpper()}").LeftAligned());


            //table.AddRow("", name);
            table.AddEmptyRow();
            table.AddRow("Race:", race);
            table.AddEmptyRow();
            table.AddRow("Gender:", gender);
            table.AddEmptyRow();
            table.AddRow("Age:", age.ToString());
            table.AddEmptyRow();
            table.AddRow("Level:", level.ToString());
            table.AddEmptyRow();
            table.AddRow("Class:", characterClass);
            table.AddEmptyRow();
            table.AddRow("Description:", description);
            table.AddEmptyRow();
            table.AddRow("Other Info:", otherInfo);
            table.AddEmptyRow();

            var panel = new Panel(table)
            {
                Border = BoxBorder.Rounded,
            }.BorderColor(Color.Orange1);

            AnsiConsole.Write(panel);

            var nameOfUser = AnsiConsole.Ask<string>("[#FFA500]What's your name?[/]");


            string choice = AnsiConsole.Prompt(
                 new SelectionPrompt<string>()
                       .Title("[#FFA500]Choose what you want to do:[/]")
                       .HighlightStyle(new Style(Color.Orange1))
                       .AddChoices(new[]
                       {
                             "Login",
                             "Register",
                             "Exit Program"
                       }));

        }
    }
}
