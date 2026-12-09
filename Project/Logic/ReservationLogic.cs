
public class ReservationLogic
{
    private readonly ReservationAccess _reservationAccess = new();


    public List<ReservationModel> GetByUser(UserModel user)
    {
        if (user is null)
        {
            return [];
        }
        
        return _reservationAccess.GetByUser(user);
    }


    public long getNextReservationId()
    {
        return _reservationAccess.getNextReservationId();
    }
    public void MakeReservation(ReservationModel reservation)
    {
        _reservationAccess.Write(reservation);
    }

    public bool checkDuplicateReservation(TimetableModel timetable, UserModel user)
    {
        List<ReservationModel> reservations = GetByUser(user);

        return reservations.Any(x => x.MovieShowingId == timetable.Id);
    }


    public long WriteAndGetId(ReservationModel reservation)
    {
        return _reservationAccess.WriteAndGetId(reservation);
    }




    public double GetTotalCostByMovie(MovieModel movie)
    {
       

       return _reservationAccess.GetTotalCostByMovie(movie);

    }


    public double GetTotalCostByMovieYesterday(MovieModel movie)
    {
        
        return _reservationAccess.GetTotalCostYesterday(movie);
    }

    public double GetTotalCostByMovieLastMonth(MovieModel movie)
    {
        return _reservationAccess.GetTotalCostPastMonth(movie);
    }


    public double GetTotalCostByMoveLastWeek(MovieModel movie)
    {
        
        return _reservationAccess.GetTotalCostPastWeek(movie);
    }

    public double GetTotalCostByMovieBetweenTwodates(MovieModel movie,long StartTime, long EndTime)
    {
        return _reservationAccess.GetTotalCostBetweenTwoDates(movie,StartTime,EndTime);
    }

    public double GetTotalCostByMovieAfterDate(MovieModel movie, long Date)
    {
        return _reservationAccess.GetTotalCostAfterDate(movie,Date);
    }

    public double GetTotalCostByTimetable(TimetableModel timetable)
    {
        return _reservationAccess.GetTotalCostByTimetable(timetable);
    }

     public double GetTotalCostByMovieBeforeDate(MovieModel movie, long Date)
    {
        return _reservationAccess.GetTotalCostBeforeDate(movie,Date);
    }


       public double GetTotalCostByMovieOnDate(MovieModel movie, long Date)
    {
        return  _reservationAccess.GetTotalCostOnDate(movie,Date);
    }
    
    public double GetTotalCostByEvent(EventModel ev)
    {
        return _reservationAccess.GetTotalCostByEvent(ev);
    }


    

public  bool CheckDate(string Date)
{
    if (string.IsNullOrWhiteSpace(Date))
        return false;

    return true;
}
    
public long ConvertStringDateIntoUnix(string Date)
{
    DateTime parsed = DateTime.ParseExact(Date, "dd-MM-yyyy", null);
    return new DateTimeOffset(parsed).ToUnixTimeSeconds();
}
    public List<ReservationModel> SelectByUserId(long userId)
    {
        return _reservationAccess.SelectByUserId(userId);
    }

    public List<ReservationModel> SelectByTimetableId(long timetableId)
    {
        return _reservationAccess.SelectByTimetableId(timetableId);
    }

    internal List<ReservationModel> SelectByEvent(EventModel _event)
    {
        return _reservationAccess.SelectByEvent(_event);
    }
}