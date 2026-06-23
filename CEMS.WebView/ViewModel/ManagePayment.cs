using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace CEMS.WebView.ViewModel
{
    public class ManagePayment
    {
        public DataSet OpenInvoiceList { get; set; }
        public List<int> Selectedinvoices { get; set; }
    }

    public class ManageARPayment
    {

        public DataSet OpenSOList { get; set; }
        public List<int> SelectedSO { get; set; }
    }

    public class ManageCFormTracking
    {
        public DataSet OpenCForm { get; set; }
        public List<int> SelectedCForm { get; set; }
    }

    public class ManageDealer
    {
        public DataSet DealerName { get; set; }
        public List<int> AssignedDealer { get; set; }
    }
}