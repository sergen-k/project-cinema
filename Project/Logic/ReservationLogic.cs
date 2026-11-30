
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
        return 0.2;
    }

    public double GetTotalCostByMovieBetweenTwodates(MovieModel movie,long StartTime, long EndTime)
    {
        return _reservationAccess.GetTotalCostBetweenTwoDates(movie,StartTime,EndTime);
    }
}