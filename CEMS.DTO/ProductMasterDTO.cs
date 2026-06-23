using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class ProductMasterDTO
    {
        public string ProductID;
        public bool status;
        public string searchTerm;
        public string searchType;
        public string DivisionID;
        public string ProductName;
        public string ProductDescription;
        public string ExciseDuty;
        public string ProductType;

        public int UOMID;

        public string Materialcode;
        public string MaterialDescription;
        public string ForPrintingonInvoice;
        public string ActualProductCode;
        public string OriginalNomenclatureoftheProduct;
        public string Division;
        public string SlaesOrg;
        public string DistrChannel;
        public string SalesUnit;
        public string ProductionLeadTime;
        public string BatchManagement;
        public string GRprocessingtime;
        public string SafetyStockRequired;
        public string MinimumShelfLife;
        public string TotalShelf;
        public string ValuationClass;
        public string Storagecondition;
        public string TaxDataVAT;
        public string MRPAbatement;
        public string MaterialTarriff;
        public string Brand;
        public string CommissionGroup;
        public string MaterialGroup;
        public string MaterialGroup1;
        public string MaterialGroup2;
        public string MaterialGroup3;
        public string MaterialGroup4;
        public string MaterialGroup5;
        public string MaterialFreightGroup;
        public int BaseUOM;
        public string AltUOM1;
        public string AltUOM2;
        public string SalesUnitQty;
        public string AltUOM3;
        public string AltUOM4;
        public string AltUOM5;
        public string AltUOM6;
        public string WeightUnit;
        public string GrossWeight;
        public string NetWeight;
        public string ItemID;
        public string StateID;
        public string SalesUnittwo;
        public string GSTType { get; set; }
    }
}
