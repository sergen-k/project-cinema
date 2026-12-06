public class ParkingLogic

{
    private ParkingAccess _access = new();

    public void Write(ParkingModel parking)
    {
        _access.Write(parking);
    }

    public ParkingModel SelectAllById(int id)
    {
        return _access.SelectAllById(id);
    }

    public void Update(ParkingModel parking)
    {
        _access.Update(parking);
    }

    public void Delete(ParkingModel parking)
    {
        _access.Delete(parking);
    }


    public int[,] MakeAndFillArrayGridWithInts(int collumn, int row)
    {
        
       int[,] ParkingGrid = new int[row,collumn];
        // row 
       for(int i  = 0; i < ParkingGrid.GetLength(0); i++)
        { 
            //  collumn  
            for(int j = 0; j < ParkingGrid.GetLength(1); j++)
            {
                ParkingGrid[i,j] = j;
            }
        }

     return ParkingGrid;   


    }


    
}



