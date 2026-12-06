// See https://aka.ms/new-console-template for more information
Console.CursorVisible = false;
Console.Clear();

ParkingLogic parkingLogic = new();
int[,] array = parkingLogic.MakeAndFillArrayGridWithInts(5,4);


ParkingReservation.LoopAndPrintAn2dArray(array);

//MainMenu.Start();
