using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session01
{
   public struct  DeliveryCenter
    {
        private shipmet[] shipments;
        public DeliveryCenter(shipmet[] shipments)
        {
            this.shipments = shipments;
        }
        public DeliveryCenter()
        {
            shipments = new shipmet[10];
        }
        public shipmet this[int index]
        {
            get
            {
                if (index >=0 && index < shipments.Length)
                {
                    return shipments[index];    
                }
                return default;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }

            }

        }

        public shipmet this[string TraceCode]
        {
            get
            {
                foreach (var sh in shipments)
                {
                    if (sh.GetTrackingCode() == TraceCode)
                    {
                        return sh;
                    }
                  
                }
                return default;
            }

          
        }

        public bool AddShipment (shipmet shipmet)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].GetTrackingCode() == null)
                {
                    shipments[i] = shipmet;
                    return true;
                }
            }
            return false;
        }
    }
}
