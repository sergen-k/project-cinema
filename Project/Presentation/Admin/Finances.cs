

public class Finances
{





  public static void Start()
  {
    
    // make it a scrollable menu and have it not display duplicates. 

    // then have it  show the combined Cost of all the Timetables of that movie id. 

    // then have the option to group it by year,month,day,week, between  2 dates, and an after 1 date. 
    while (true)
    {
      List<OptionBase> _options = new();

      _options.Add(new SelectOption("Track Movie Total Revenue"));
      _options.Add(new SelectOption("track All Movies"));
      _options.Add(new SelectOption("Track Movie Screening Revenue"));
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
          MovieLogic movieLogic = new();
          List<MovieModel> allMovies = movieLogic.SelectAll();

          List<OptionBase> rankingOptions = new()
    {
        new SelectOption("Highest to lowest"),
        new SelectOption("Lowest to highest")

    };


          ConsoleMenu rankingMenu = new();
          rankingMenu.SetOptions(rankingOptions);
          int rankingChoice = rankingMenu.SelectOption();
          ReservationLogic reservationLogic = new();

          if (rankingChoice == -1)
            break;

          List<(MovieModel Movie, double Revenue)> rankedMovies = new();

          foreach (MovieModel movie in allMovies)
          {
            double revenue = reservationLogic.GetTotalCostByMovie(movie);

            rankedMovies.Add((movie, revenue));
          }

          if (rankingChoice == 0)
          {
           // hoogst naar laagst met gebruik van een lambda 
            rankedMovies.Sort((a, b) => b.Revenue.CompareTo(a.Revenue));
          }
          else
          {
           // laagst naar hoogst met gebruik van een lambda
            rankedMovies.Sort((a, b) => a.Revenue.CompareTo(b.Revenue));
          }

          int count = 1;



          foreach (var (movie, revenue) in rankedMovies)
          {
            Console.WriteLine($"{count}. {movie.Title} - €{revenue:F2}");

            count++;

          }
          Console.ReadLine();
          Console.Clear();

          break;


        case "Track Movie Screening Revenue":
          // track movie screenings 
             ScreeningFinances();
          //TODO pak eerst alle movies en laat de user selecteren vanuit welke, daarna laat je een screen zien van alle timetables en als je daarop klikt krijg je alle revenue die ze hebben gemaakt in die timetable 
          break;


        case "Track an Events Revenue":
          // track movie screenings  
           
          //TODO pak eerst alle events en laat die zien in een screen, daarna pak je met gebruik van een join de movie id via EventTimetable, 
          // dan laat je all de revenue zien die van reserveringen kwamen vanuit die timetables die gelinkt waren met die eventTimetable id 
          EventFinances();
          break;
      }


    }
  }





  public static void MovieFinances()
  {
    SearchableMenu menu = new();
    TimetableLogic timetableLogic = new();
    MovieLogic movieLogic = new();

    List<TimetableModel> AllTimeTables = timetableLogic.SelectAll();
    List<MovieModel> AllMovieInTimetables = new();
    List<OptionBase> _options = new();

    foreach (TimetableModel Timetable in AllTimeTables)
    {
      int movieId = (int)Timetable.MovieId;

      bool IsalreadyAdded = false;
      foreach (MovieModel addedMovie in AllMovieInTimetables)
      {
        if (addedMovie.Id == movieId)
        {
          IsalreadyAdded = true;
          break;
        }
      }

      if (IsalreadyAdded)
        continue;

      MovieModel movie = movieLogic.Select(movieId);
      AllMovieInTimetables.Add(movie);
      _options.Add(new ScrollOption(movie.Title));
    }
    menu.SetOptions(_options);
    while (true)
    {

      int chosenOption = menu.SelectOption();
      if (chosenOption == -1) return;
      MovieModel selectedMovie = AllMovieInTimetables[chosenOption];



      while (true)
      {
        // zorg er voor dat je nu kan kiezen uit een menu van alle profits van gisteren, vorige week, vorige maand, totaal, en tussen 2 dagen 

        List<OptionBase> dateOptions = new()
    {
        new SelectOption("Yesterday"),
        new SelectOption("Last week"),
        new SelectOption("Last month"),
        new SelectOption("Total"),
        new SelectOption("Between 2 dates"),
        new SelectOption("Specific Date"),
        new SelectOption("After a date"),
        new SelectOption("Before Date"),

    };
        ReservationLogic reservationLogic = new();
        ConsoleMenu dateMenu = new();
        dateMenu.SetOptions(dateOptions);
        int dateChoice = dateMenu.SelectOption();
        if (dateChoice == -1) break;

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
            double TotalLastWeek = reservationLogic.GetTotalCostByMoveLastWeek(selectedMovie);
            Console.Clear();
            Console.WriteLine($"the total money from the movie {selectedMovie.Title} is {TotalLastWeek}");
            Console.ReadLine();
            break;


          case "Last month":
            // pak van vorige maand
            double TotalLastMonth = reservationLogic.GetTotalCostByMovieLastMonth(selectedMovie);
            Console.WriteLine($"the total money from the movie {selectedMovie.Title} is {TotalLastMonth}");
            Console.ReadLine();
            break;

          case "Total":
            double Total = reservationLogic.GetTotalCostByMovie(selectedMovie);
            Console.Clear();
            Console.WriteLine($"the total money from the movie {selectedMovie.Title} is ${Total}");
            Console.ReadLine();
            break;

          case "Between 2 dates":

            string StrStartDate;
            string StrEndDate;
            Console.Clear();
            while (true)
            {
              Console.Clear();
              Console.WriteLine("Please put in the start date (dd-MM-yyyy):");
              StrStartDate = Console.ReadLine();

              if (reservationLogic.CheckDate(StrStartDate))
                break;

              Console.WriteLine("Invalid Date");
              Console.ReadKey(true);
            }
            while (true)
            {
              Console.Clear();
              Console.WriteLine("Please put in the end date (dd-MM-yyyy):");
              StrEndDate = Console.ReadLine();

              if (reservationLogic.CheckDate(StrEndDate))
                break;

              Console.WriteLine("Invalid Date");
              Console.ReadKey(true);
            }
            long StartDate = reservationLogic.ConvertStringDateIntoUnix(StrStartDate);
            long EndDate = reservationLogic.ConvertStringDateIntoUnix(StrEndDate);
            double TotalByTwoDates = reservationLogic.GetTotalCostByMovieBetweenTwodates(selectedMovie, StartDate, EndDate);
            Console.Clear();
            Console.WriteLine($"the total money from the movie {selectedMovie.Title} is ${TotalByTwoDates}");
            Console.ReadLine();
            break;

          case "After a date":
            //TODO zorg ervoor dat je alles laat zien na een bepaalde datum.
            string StrAfterDate;

            while (true)
            {
              Console.Clear();
              Console.WriteLine("Please put in a date (dd-MM-yyyy):");
              StrAfterDate = Console.ReadLine();

              if (reservationLogic.CheckDate(StrAfterDate))
                break;

              Console.WriteLine("Invalid date.");
              Console.ReadKey(true);
            }

            long AfterDate = reservationLogic.ConvertStringDateIntoUnix(StrAfterDate);
            double TotalAfter = reservationLogic.GetTotalCostByMovieAfterDate(selectedMovie, AfterDate);

            Console.Clear();
            Console.WriteLine($"the total money from the movie {selectedMovie.Title} is ${TotalAfter}");
            Console.ReadLine();
            break;


          case "Before Date":
            string StrBeforeDate;

            while (true)
            {
              Console.Clear();
              Console.WriteLine("Please put in a date (dd-MM-yyyy):");
              StrBeforeDate = Console.ReadLine();

              if (reservationLogic.CheckDate(StrBeforeDate))
                break;

              Console.WriteLine("Invalid date. Press any key to try again.");
              Console.ReadKey(true);
            }

            long BeforeDate = reservationLogic.ConvertStringDateIntoUnix(StrBeforeDate);
            double TotalBefore = reservationLogic.GetTotalCostByMovieBeforeDate(selectedMovie, BeforeDate);

            Console.Clear();
            Console.WriteLine($"the total money from the movie {selectedMovie.Title} before {StrBeforeDate} is €{TotalBefore}");
            Console.ReadKey(true);
            break;


          case "Specific Date":
            string StrSpecificDate;

            while (true)
            {
              Console.Clear();
              Console.WriteLine("Please put in a date (dd-MM-yyyy):");
              StrSpecificDate = Console.ReadLine();

              if (reservationLogic.CheckDate(StrSpecificDate))
                break;

              Console.WriteLine("Invalid date. Press any key to try again.");
              Console.ReadKey(true);
            }

            long SpecificDate = reservationLogic.ConvertStringDateIntoUnix(StrSpecificDate);
            double TotalSpecific = reservationLogic.GetTotalCostByMovieOnDate(selectedMovie, SpecificDate);

            Console.Clear();
            Console.WriteLine($"the total money from the movie {selectedMovie.Title} on {StrSpecificDate} is €{TotalSpecific}");
            Console.ReadKey(true);
            break;
        }
      }


    }
  }  
  
 public static void ScreeningFinances()
{
  TimetableLogic timetableLogic = new();
  MovieLogic movieLogic = new();
  ReservationLogic reservationLogic = new();

  List<TimetableModel> AllTimeTables = timetableLogic.SelectAll();
  List<MovieModel> movies = new();
  List<OptionBase> movieOptions = new();

  foreach (TimetableModel timetable in AllTimeTables)
  {
    int movieId = (int)timetable.MovieId;

    bool alreadyAdded = false;
    foreach (MovieModel addedMovie in movies)
    {
      if (addedMovie.Id == movieId)
      {
        alreadyAdded = true;
        break;
      }
    }
    if (alreadyAdded) continue;

    MovieModel movie = movieLogic.Select(movieId);
    movies.Add(movie);
    movieOptions.Add(new ScrollOption(movie.Title));
  }

  SearchableMenu movieMenu = new();
  movieMenu.SetOptions(movieOptions);

  while (true)
  {
    int movieChoice = movieMenu.SelectOption();
    if (movieChoice == -1) return;
    MovieModel selectedMovie = movies[movieChoice];

    List<TimetableModel> screenings = new();
    List<OptionBase> screeningOptions = new();

    foreach (TimetableModel timetable in AllTimeTables)
    {
      if ((int)timetable.MovieId != selectedMovie.Id) continue;

      screenings.Add(timetable);
      string date = DateTimeOffset.FromUnixTimeSeconds(timetable.StartTime).LocalDateTime.ToString("dd-MM-yyyy HH:mm");
      screeningOptions.Add(new ScrollOption($"{selectedMovie.Title} - {date}"));
    }

    SearchableMenu screeningMenu = new();
    screeningMenu.SetOptions(screeningOptions);

    while (true)
    {
      int screeningChoice = screeningMenu.SelectOption();
      if (screeningChoice == -1) break;
      TimetableModel selectedScreening = screenings[screeningChoice];

      double total = reservationLogic.GetTotalCostByTimetable(selectedScreening);
      

      Console.Clear();
      Console.WriteLine($"Revenue of this screening of {selectedMovie.Title}: €{total}");
  
      Console.ReadKey(true);
    }
  }
}


public static void EventFinances()
{
  EventLogic eventLogic = new();
  ReservationLogic reservationLogic = new();

  List<EventModel> events = eventLogic.SelectAll();
  List<OptionBase> eventOptions = new();

  foreach (EventModel e in events)
  {
    eventOptions.Add(new ScrollOption(e.Name));
  }

  SearchableMenu eventMenu = new();
  eventMenu.SetOptions(eventOptions);

  while (true)
  {
    int eventChoice = eventMenu.SelectOption();
    if (eventChoice == -1) return;
    EventModel selectedEvent = events[eventChoice];

    double total = reservationLogic.GetTotalCostByEvent(selectedEvent);

    Console.Clear();
    Console.WriteLine($"Total revenue of event {selectedEvent.Name}: €{total}");
    Console.ReadKey(true);
  }

}   






 }
 





 