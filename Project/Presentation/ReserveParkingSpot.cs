public static class ReserveParkingSpot
{


  public static void Start()
  {
    


    while (true)
    {
     List<OptionBase> _options = new();
    Console.Clear();
    long UserId = UserLogic.CurrentAccount.Id;

      _options.Add(new SelectOption("Reserve a parking spot"));
      _options.Add(new SelectOption("See my parking reservations"));

      ConsoleMenu Menu = new();
      Menu.SetOptions(_options);
      int chosenOption = Menu.SelectOption();
      if (chosenOption == -1) return;



      switch (_options[chosenOption].Label)
      {
        case "Reserve a parking spot":
           ReserveSpot(UserId);
          break;
        case "See my parking reservations":
          //ShowMyReservations(userId);
          break;
      }

    }
  }


  public static void ReserveSpot(long userId)
  {
    ParkingReservationLogic logic = new();
    ReservationLogic dateLogic = new();


    string strStart;
    while (true)
    {
    
      Console.Clear();
      Console.WriteLine("Start date (dd-MM-yyyy):");
      strStart = Console.ReadLine();

      if (dateLogic.CheckDate(strStart))
        break;

      Console.WriteLine("Invalid date. Press any key to try again.");
      Console.ReadKey(true);
      return;
    }

    string strEnd;
    while (true)
    {
      Console.Clear();
      Console.WriteLine("End date (dd-MM-yyyy):");
      strEnd = Console.ReadLine();

      if (dateLogic.CheckDate(strEnd))
        break;

      Console.WriteLine("Invalid date. Press any key to try again.");
      Console.ReadKey(true);
    }

    long start = dateLogic.ConvertStringDateIntoUnix(strStart);
    long end = dateLogic.ConvertStringDateIntoUnix(strEnd) + 86400;


  }

}