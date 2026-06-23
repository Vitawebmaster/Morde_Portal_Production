using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
    public class OtherTaxesBusinessComponent : IOtherTaxesBusinessComponent
    {
        IOtherTaxesDataAccess otherTaxesDataAccess = (new Resolver()).ResolverOtherTaxesDataAccess();

        public DataSet FillDD()
        {
            return otherTaxesDataAccess.FillDD();
        }

        public bool InsertStatewiseTax(OtherTaxesDTO otherTaxesDTO)
        {
            return otherTaxesDataAccess.InsertStatewiseTax(otherTaxesDTO);
        }

        public DataSet FillGV()
        {
            return otherTaxesDataAccess.FillGV();
        }

        public bool ActivateDeactivate(OtherTaxesDTO otherTaxesDTO)
        {
            return otherTaxesDataAccess.ActivateDeactivate(otherTaxesDTO);
        }

        public DataSet CheckData(OtherTaxesDTO otherTaxesDTO)
        {
            return otherTaxesDataAccess.CheckData(otherTaxesDTO);
        }
    }
}
