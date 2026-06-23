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
    public class FreightBusinessComponent : IFreightBusinessComponent
    {
        IFreightDataAccess freightdataaccess = (new Resolver()).ResolverFreightDataAccess();
        public DataSet GetFreightDetails()
        {
            return freightdataaccess.GetFreightDetails();
        }
        public DataSet GetUnitOfMeasure()
        {
            return freightdataaccess.GetUnitOfMeasure();
        }
        public DataSet GetStates()
        {
            return freightdataaccess.GetStates();
        }
        public bool InsertFreight(FreightDTO freightdto)
        {
            return freightdataaccess.InsertFreight(freightdto);
        }

        public int ActivateDeactivate(FreightDTO freightdto)
        {
            return freightdataaccess.ActivateDeactivate(freightdto);
        }
        public DataSet GetDealerName()
        {
            return freightdataaccess.GetDealerName();
        }

        public DataSet CheckData(FreightDTO freightdto)
        {
            return freightdataaccess.CheckData(freightdto);
        }

        public DataSet FillCity(FreightDTO freightdto)
        {
            return freightdataaccess.FillCity(freightdto);
        }

        public DataSet ViewFreight(FreightDTO freightdto)
        {
            return freightdataaccess.ViewFreight(freightdto);
        }
    }
}
