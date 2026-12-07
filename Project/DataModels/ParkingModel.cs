public  class ParkingModel
{
    
   public int Id {get; set;}

   public int Type {get; set;} // moet een enum uiteindelijk zijn 


   public double Cost {get; set;}  


   public ParkingModel(int id, int type, double cost)
    {
        
        Id = id;

        Type = type;

        Cost = cost; 
    }

}