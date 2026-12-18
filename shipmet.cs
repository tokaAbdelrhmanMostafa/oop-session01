using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace oop_session01
{
 public  struct shipmet
    {
        public string Description;
        public double weight;
        public decimal DeliveryFree;
        // a) a) Identify at least three problems with this design from an encapsulation perspective.
        //1- all field is public so any one can change it
        //2- the struct is public so any one can create it and change it
        //3- the struct is mutable so any one can change it
        //b) b) How can private fields and public properties improve this design
        //we can access the field but we can't change it from outside the struct


    }
}
