using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{
  public struct  DeliveryAddress
    {
<<<<<<< HEAD
        public string city;
        public string street;
    public int BuildingNumber;

        public  DeliveryAddress(string city, string street, int buildingNumber)
=======
        private string city;
        private string street;
       private int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
>>>>>>> 8d487c4878de1e8e3385267fe92ba953871d013a
        {
            this.city = city;
            this.street = street;
            BuildingNumber = buildingNumber;
        }
<<<<<<< HEAD
        public string  GetFullAddress()
        {
            return $"City: {city}, Street: {street}, Building Number: {BuildingNumber}";
        }

=======

       
>>>>>>> 8d487c4878de1e8e3385267fe92ba953871d013a
        //) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
        // the  DeliveryAddress value will not change as it value type
        //) What happens when a Customer variable is copied into another variable and one variable modifies the object
        //  Customer is reference type  , so the  DeliveryAddress will be change alse

    }
}
