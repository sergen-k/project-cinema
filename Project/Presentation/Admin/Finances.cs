
public class Finances
{





  public static void Start()
  {
    List<OptionBase> _options = new();
    // make it a scrollable menu and have it not display duplicates. 

    // then have it  show the combined Cost of all the Timetables of that movie id. 

    // then have the option to group it by year,month,day,week, between  2 dates, and an after 1 date. 
    while (true)
    {

      _options.Add(new SelectOption("Track Movie Total Revenue"));
      _options.Add(new SelectOption("Track an Extra's Revenue"));
      _options.Add(new SelectOption("Track an Events Revenue"));

      ConsoleMenu Menu = new();
      Menu.SetOptions(_options);
      int chosenOption = Menu.SelectOption();

      if (chosenOption == -1) return;

      switch (_options[chosenOption].Label)
      {

        case "Track Movie Total Revenue":
          // movie method loops
          MovieFinances();
          break;


        case "track All Movies":
        // daarna een menu om ze te ranken van laagst tot hoogst en van hoogst tot laagst
        case "Track Movie Screening Revenue":
          // track movie screenings
          break;

        case "Track an Extra's Revenue":
          // track movie screenings
          break;

        case "Track an Events Revenue":
          // track movie screenings
          break;
      }


    }
  }





  public static void MovieFinances()
  {
    ConsoleMenu menu = new();
    // pak all de movies waar een timetable in zit en vanuit bestaat. 
    TimetableLogic timetableLogic = new();
    MovieLogic movieLogic = new();

    List<TimetableModel> AllTimeTables = timetableLogic.SelectAll();
    List<MovieModel> AllMovieInTimetables = new();
    List<OptionBase> _options = new();

    foreach (TimetableModel Timetable in AllTimeTables)
    {
      int movieId = (int)Timetable.MovieId;
      // foreach timetable pull a query from te movie timetable and have it be there so i can pull and put it in the list and have the 
      MovieModel movie = movieLogic.Select(movieId);
      AllMovieInTimetables.Add(movie);
      _options.Add(new SelectOption(movie.Title));

    }

    menu.SetOptions(_options);
    while (true)
    {
    
      int chosenOption = menu.SelectOption();
      if (chosenOption == -1) return;
      MovieModel selectedMovie = AllMovieInTimetables[chosenOption];


      // zorg er voor dat je nu kan kiezen uit een menu van alle profits van gisteren, vorige week, vorige maand, totaal, en tussen 2 dagen 
      
          List<OptionBase> dateOptions = new()
    {
        new SelectOption("Yesterday"),
        new SelectOption("Last week"),
        new SelectOption("Last month"),
        new SelectOption("Total"),
        new SelectOption("Between 2 dates"),
    };
     ReservationLogic reservationLogic = new();
     ConsoleMenu dateMenu = new();
     dateMenu.SetOptions(dateOptions);
     int dateChoice = dateMenu.SelectOption();
     if (dateChoice == -1) continue;

      switch (dateOptions[dateChoice].Label)
      {
        

        case "Yesterday":
        // get the logic that calls thing to pull it from yesterday in unix timestamp,
        double TotalYesterday = reservationLogic.GetTotalCostByMovieYesterday(selectedMovie);
        Console.Clear();
        Console.WriteLine($"the total money from the movie {selectedMovie.Title} is ${TotalYesterday}");
        Console.ReadLine();
        break;
       
        case "Last week":
        // pak van vorige week
        break;


        case "Last month":
        // pak van vorige maand
        break;

        case "Total":
        double Total = reservationLogic.GetTotalCostByMovie(selectedMovie);
        Console.Clear();
        Console.WriteLine($"the total money from the movie {selectedMovie.Title} is ${Total}");
        Console.ReadLine();
        break;

        case "Between 2 dates":

       string StrStartDate ;
       string StrEndDate ;
       Console.Clear();
       // TODO put in DateChecks that its the correct format
       Console.WriteLine("Please put it the Start Date'dd-MM-yyyy");
       StrStartDate = Console.ReadLine();
       DateTime StartDate = DateTime.ParseExact(StrStartDate,"dd-MM-yyyy",null);
       long StartDateUnix = new DateTimeOffset(StartDate).ToUnixTimeSeconds();
       Console.WriteLine("Please put it the end Date'dd-MM-yyyy");
        StrEndDate = Console.ReadLine();
        DateTime EndDate = DateTime.ParseExact(StrEndDate,"dd-MM-yyyy",null);
       long EndDateUnix = new DateTimeOffset(EndDate).ToUnixTimeSeconds();
      reservationLogic.GetTotalCostByMovieBetweenTwodates(selectedMovie,StartDateUnix,EndDateUnix);
        break;
      }
      
    }

  }

}