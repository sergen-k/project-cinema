static class AdminPanel
{
    const string Banner = """
        ══════════════════════════════════════════════════════════════════════════════

         █████╗ ██████╗ ███╗   ███╗██╗███╗   ██╗    ██████╗  █████╗ ███╗   ██╗███████╗██╗
        ██╔══██╗██╔══██╗████╗ ████║██║████╗  ██║    ██╔══██╗██╔══██╗████╗  ██║██╔════╝██║
        ███████║██║  ██║██╔████╔██║██║██╔██╗ ██║    ██████╔╝███████║██╔██╗ ██║█████╗  ██║
        ██╔══██║██║  ██║██║╚██╔╝██║██║██║╚██╗██║    ██╔═══╝ ██╔══██║██║╚██╗██║██╔══╝  ██║
        ██║  ██║██████╔╝██║ ╚═╝ ██║██║██║ ╚████║    ██║     ██║  ██║██║ ╚████║███████╗███████╗
        ╚═╝  ╚═╝╚═════╝ ╚═╝     ╚═╝╚═╝╚═╝  ╚═══╝    ╚═╝     ╚═╝  ╚═╝╚═╝  ╚═══╝╚══════╝╚══════╝

        ══════════════════════════════════════════════════════════════════════════════
        """;
    private static List<OptionBase> _options = new();
    public static void Start()
    {
        while (true)
        {

            int chosenOption = Options();
            if (chosenOption == -1) { break; }

            Console.Clear();
            switch (_options[chosenOption].Label)
            {
                case "Manage Users":
                    AdminManageUsers.Start();
                    break;

                case "Add Movie":
                    AdminAddMovie.Start();
                    break;
                case "Manage Screenings":
                    AdminManageScreenings.Start();
                    break;

                case "Events Panel":
                    AdminEventsPanel.Start();
                    break;
                
                case "Manage Extras":
                    AdminManageExtras.Start();
                    break;

                case null:
                    break;
            }
        }
    }
    private static int Options()
    {
        ConsoleMenu menu = new();
        _options.Clear();
        _options.Add(new InfoOption(Banner));
        _options.Add(new SelectOption("Manage Users"));
        _options.Add(new SelectOption("Manage Screenings"));
        _options.Add(new SelectOption("Add Movie"));
        _options.Add(new SelectOption("Events Panel"));
        _options.Add(new SelectOption("Manage Extras"));
        menu.SetOptions(_options);
        return menu.SelectOption();
    }
}