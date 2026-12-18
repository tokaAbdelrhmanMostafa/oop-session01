using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{
  public struct  DeliveryAddress
    {
        private string city;
        private string street;
       private int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            BuildingNumber = buildingNumber;
        }

       
        //) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
        // the  DeliveryAddress value will not change as it value type
        //) What happens when a Customer variable is copied into another variable and one variable modifies the object
        //  Customer is reference type  , so the  DeliveryAddress will be change alse

    }
}
