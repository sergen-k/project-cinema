

public static class ParkingReservation
{


  public static void Start()
  {
    


    while (true)
    {
     List<OptionBase> _options = new();
    Console.Clear();
    long UserId = UserLogic.CurrentAccount.Id;

      _options.Add(new SelectOption("Reserve a parking spot"));
      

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
          // laat mijn scherm zien met mijn parking reservations
          break;
      }

    }
  }


  public static void ReserveSpot(long userId)
  {
    ParkingReservationLogic logic = new();
    ReservationLogic dateLogic = new();

     
    string strStart; 
    // zorg voor een date een start tijd en een eind tijd 
    while (true)
    {
    
      Console.Clear();
      Console.WriteLine("Start date (dd-MM-yyyy):");
      strStart = Console.ReadLine();

      if (dateLogic.CheckDate(strStart))
        break;

      Console.WriteLine("Invalid date.");
     
    }

    string strEnd;
    while (true)
    {
      Console.Clear();
      Console.WriteLine("End date (dd-MM-yyyy):");
      strEnd = Console.ReadLine();

      if (dateLogic.CheckDate(strEnd))
        break;

      Console.WriteLine("Invalid date");
      
    }

    long start = dateLogic.ConvertStringDateIntoUnix(strStart);
    long end = dateLogic.ConvertStringDateIntoUnix(strEnd) + 86400;


   while (true)
    {
       // vraag aan de user voor een kenteken

       Console.Clear();
       Console.WriteLine("enter ur licsense plate");
       string licsensePlate = Console.ReadLine();
       

       //
       
     // make a CarPark Array grid. 

      ParkingLogic parkingLogic = new();
     int[,] Array = parkingLogic.MakeAndFillArrayGridWithInts(5,5);


     Console.WriteLine(Array);
     Console.ReadLine();
     }
    

     


     // start by making a big empty jagged array with the layout of the carpark. 
                                                      // then on top of it should be an enum of   a  b  c  d  e  f  g  h  i  j  k   l   
     // then make it loop through it and for each row u print a number like for example one row 1 [] [] [] [] [] [] [] [] [] [] []  []
     
    // then u asign the id's to the big parking garrage by linking the number to the row and then when u loop through the rows u asign each one untill all is asigned.

    // then u call the logic layer for inserting the the row data u just do this once, then as a user u want to select the parking spot and have it saved by your reservation, being linked to the timetable also. 

    // from there u can check if a parking spot has been taken yet, then we also asign the cost for the parking spots, if the type is disabled it should be 0, but if  its not u should apply those cost to the total cost 


    // Q   how would i grid it if i were to do this [][][][]
    //                                                [][]
    // would i still put it 



    // if i now make the empty array and show that to users how would i asign that 



    }
   
  public static void LoopAndPrintAn2dArray(int[,] array)
  {
    // row 
    for(int i = 0; i < array.GetLength(0); i++)
    {
      Console.Write($"Row{i}");
   
      for(int j = 0; j < array.GetLength(1); j++)
      {
        Console.Write("[]");
      }
      Console.WriteLine();
    }
  }

  }

