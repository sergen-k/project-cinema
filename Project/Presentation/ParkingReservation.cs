public static class ParkingReservation
{
  public static ParkingReservationModel Start(TimetableModel timetable)
  {
    List<OptionBase> options = new();
    options.Add(new InfoOption("Do you want to reserve a parking spot?"));
    options.Add(new SelectOption("Yes"));
    options.Add(new SelectOption("No"));

    ConsoleMenu menu = new();
    menu.SetOptions(options);

    int chosenOption = menu.SelectOption();

    if (chosenOption == -1 || options[chosenOption].Label == "No")
    {
      return null;
    }
    return ReserveSpot(timetable);
  }
  public static ParkingReservationModel ReserveSpot(TimetableModel timetable)
  {
    ParkingLogic parkingLogic = new();
    ParkingReservationLogic parkingReservationLogic = new();
    long parkingStartTime = timetable.StartTime - 30 * 60;
    long parkingEndTime = timetable.EndTime + 30 * 60;

    Console.Clear();
    string licensePlate = "";
    while (licensePlate == "")
    {
      Console.WriteLine("Enter your license plate:");
      licensePlate = (Console.ReadLine() ?? "").Trim();
    }

    List<ParkingModel> parkingGrid = parkingLogic.SelectAll();
    if (parkingGrid.Count == 0)
    {
      Console.WriteLine("No parking spots found. Press enter to continue.");
      Console.ReadLine();
      return null;
    }
    List<int> takenIds = parkingReservationLogic.GetTakenIds(parkingStartTime, parkingEndTime);

    Console.Clear();
    DisplayGridFromList(parkingGrid, takenIds);

    while (true)
    {
      Console.WriteLine("Which row? ");
      string row = (Console.ReadLine() ?? "").Trim();
      if (row == "")
      {
        return null;
      }

      Console.WriteLine("Which column?");
      string column = (Console.ReadLine() ?? "").Trim();

      foreach (ParkingModel spot in parkingGrid)
      {
        if (spot.GridRow.ToString() == row && spot.GridColumn.ToString() == column)
        {
          Console.WriteLine("Are you sure you want to reserve this spot? (Y/N)");
          string answer = Console.ReadLine().ToUpper();

          if (answer == "Y")
          {
            ParkingReservationModel parkingReservation = new();
            parkingReservation.ParkingId = spot.Id;
            parkingReservation.LicensePlate = licensePlate;
            parkingReservation.StartTime = parkingStartTime;
            parkingReservation.EndTime = parkingEndTime;
            parkingReservation.TotalCost = spot.Cost;
            return parkingReservation;
          }

          Console.Clear();
          DisplayGridFromList(parkingGrid, takenIds);
        }
      }
      Console.WriteLine("That spot does not exist.");
    }
  }


  public static void DisplayGridFromList(List<ParkingModel> spots, List<int> takenIds)
  {
    // column nummers boven
    Console.Write("         ");
    foreach (ParkingModel spot in spots)
    {
      if (spot.GridRow == 0)
      {
        Console.Write($"{spot.GridColumn,-4}");
      }
    }

    int currentRow = -1;

    foreach (ParkingModel spot in spots)
    {
      if (spot.GridRow != currentRow)
      {
        currentRow = spot.GridRow;
        Console.WriteLine();
        Console.Write($"Row {currentRow,2}: ");
      }

      if (takenIds.Contains(spot.Id))
      {
        Console.Write("[X] ");
      }
      else
      {
        Console.Write("[ ] ");
      }
    }
    Console.WriteLine();
  }
}