using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace oop_session01
{
 public  struct shipmet
    {
<<<<<<< HEAD
        private string Description;
       private double weight;
       
        private decimal DeliveryFree;
        private string TrackingCode;
        public decimal EstimatedCost { get { return DeliveryFree + ((decimal)weight * 5); } }

        public shipmet()
        {
            Description = "Unknown";
            weight = 1;
            DeliveryFree = 50;
            TrackingCode = default;
        }
        public shipmet(string description, double weight, decimal deliveryFree, string trackingCode)
        {
            Description = description;
            this.weight = weight;
            DeliveryFree = deliveryFree;
            TrackingCode = trackingCode;
          
        }

        public shipmet(string description, decimal deliveryFree, string trackingCode)
        {
            Description = description;
            DeliveryFree = deliveryFree;
            TrackingCode = trackingCode;
        }


=======
        public string Description;
        public double weight;
        public decimal DeliveryFree;
>>>>>>> 8d487c4878de1e8e3385267fe92ba953871d013a
        // a) a) Identify at least three problems with this design from an encapsulation perspective.
        //1- all field is public so any one can change it
        //2- the struct is public so any one can create it and change it
        //3- the struct is mutable so any one can change it
        //b) b) How can private fields and public properties improve this design
        //we can access the field but we can't change it from outside the struct
<<<<<<< HEAD
        public string GetTrackingCode()
        {
            return TrackingCode;
        }
        private void SetTrackingCode(string TrackingCode)
        {
            if(TrackingCode is not null && TrackingCode.Length > 0 && TrackingCode !=" ")
            {
                this.TrackingCode = TrackingCode;

            }   
        }
       
        public string GetDescription()
        {
            return Description;
        }
        public void SetDescription(string Description)
        {
            if (Description is not null && Description.Length > 0 && Description != " ")
            {
                this.Description = Description;

            }
        }

        public void SetWeidth(double weight)
        {
            if (weight > 0)
            {
                this.weight = weight;
            }
        }
        public double GetWeidth()
        {
            return weight;
        }
        public decimal GetDeliveryFree() { return DeliveryFree; }
        public void SetDeliveryFree(decimal weight)
        {
            if (DeliveryFree > 0)
            {
                this.DeliveryFree = DeliveryFree;
            }
        }
       public void  UpdateDeliveryFee(decimal newFee)
        {
            if (DeliveryFree < newFee)
            {
                DeliveryFree = newFee;
            }
        }
        public  void PrintShipment()
        {
            Console.WriteLine($"Description: {Description}, Weight: {weight}, Delivery Fee: {DeliveryFree}, Tracking Code: {TrackingCode}, Estimated Cost: {EstimatedCost}");
        }
=======
>>>>>>> 8d487c4878de1e8e3385267fe92ba953871d013a


    }
}
