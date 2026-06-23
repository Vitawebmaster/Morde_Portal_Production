using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CEMS.WebView.Model
{
    public class NearestCustomerLatLongViewModel
    {
        public NearestCustomerLatLongViewModel(double lattitude , double longitude,string customername, string address1, string city)
        {
            Lattitude = lattitude;
            Longitude = longitude;
            CustomerName = customername;
            Address1 = address1;
            City = city;
        }

        public object CustomerName { get; set; }
        public double Lattitude { get; set; }
        public double Longitude { get; set; }
        public object Address1 { get; set; }
        public object City { get; set; }

        internal static object FindNearestCustomer(object lattitude, object longitude)
        {
            throw new NotImplementedException();
        }
    }
}