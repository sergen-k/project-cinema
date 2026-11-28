

public class Finances
{
    private static List<OptionBase> _options =  new();

    


    public static void Start()
    { 
      // make it a scrollable menu and have it not display duplicates. 

      // then have it  show the combined Cost of all the Timetables of that movie id. 

      // then have the option to group it by year,month,day,week, between  2 dates, and an after 1 date. 
  
    _options.Add(new SelectOption("Track Movie Total Revenue"));

    _options.Add(new SelectOption("Track Movie Screening Revenue"));
    _options.Add(new SelectOption("Track an Extra's Revenue"));
    _options.Add(new SelectOption("Track an Events Revenue"));


      ConsoleMenu Menu = new();
     
      Menu.SetOptions(_options);
      Menu.SelectOption();
     _options.Clear();


     
      MovieFinances(Menu);

    
           

    }





 public static void MovieFinances(ConsoleMenu Menu)
  {
     // pak all de movies waar een timetable in zit en vanuit bestaat. 
     ConsoleMenu timetablemenu = new();
     TimetableLogic timetableLogic = new();
     MovieLogic movieLogic = new();
     List<TimetableModel> AllTimeTables = timetableLogic.SelectAll();
     _options.Clear();
     List<MovieModel> AllMovieInTimetables = [];
     foreach( TimetableModel AllTimetable in AllTimeTables)
    {
    
      // foreach timetable pull a query from te movie timetable and have it be there so i can pull and put it in the list and have the 
      MovieModel movie = movieLogic.Select((int)AllTimetable.MovieId);
      AllMovieInTimetables.Add(movie);
      _options.Add(new SelectOption(movie.Title));
  
    }
    Menu.SetOptions(_options);
    Menu.SelectOption();
  }

}