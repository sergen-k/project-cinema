public class ParkingLogic

{
    private ParkingAccess _parkingAccess = new();

    public void Write(ParkingModel parking)
    {
        _parkingAccess.Write(parking);
    }
    

    public List<ParkingModel> SelectAll()
    {
        return _parkingAccess.SelectAll();
    }
    public ParkingModel SelectAllById(int id)
    {
        return _parkingAccess.SelectAllById(id);
    }

    public void Update(ParkingModel parking)
    {
        _parkingAccess.Update(parking);
    }

    public void Delete(ParkingModel parking)
    {
        _parkingAccess.Delete(parking);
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



    

   // gebruik alleen maar 1x behalve als je ineens ergens bij de admin pannel een delete parking garage maakt en een nieuwe wil maken 
    public void  InsertgridIntoTable(int [,] parkingGrid){
    
    
    // pak de array daarna, tel op elke collumn in de array moet er 1 id insert worden, 

    for(int i =  0; i < parkingGrid.GetLength(0); i++)
        {
        
        for(int j = 0; j < parkingGrid.GetLength(1); j++)
            {
                 ParkingModel parking = new()
                 {
                       Type = CarPark.Normal,
                        Cost = 5.00,
                        GridRow = i,
                         GridColumn = j
            

                 };

                 // insert de db nu in de database 

                _parkingAccess.Write(parking);
                  
            
                 
            }





        }
    }


    
}



