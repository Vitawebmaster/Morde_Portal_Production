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
    public class SampleRequestBusinessComponent : ISampleRequestBusinessComponent
    {
        ISampleRequestDataAccess samplerequestDataAcces = (new Resolver()).ResolverSampleRequestDataAccess();
        public DataSet GetUOM()
        {
            return samplerequestDataAcces.GetUOM();
        }

        public DataSet getWareHouse(SampleRequestDTO samplerequestdto)
        {
            return samplerequestDataAcces.getWareHouse(samplerequestdto);
        }
        //public DataSet InsertSampleRequest(SampleRequestDTO samplerequestdto)
        //{
        //    return samplerequestDataAcces.InsertSampleRequest(samplerequestdto);
        //}
        public DataSet InsertSampleRequest(SampleRequestDTO samplerequestdto)
        {
            return samplerequestDataAcces.InsertSampleRequest(samplerequestdto);
        }
        public DataSet getSampleStockDisposeDispay(SampleRequestDTO samplerequestdto)
        {
            return samplerequestDataAcces.getSampleStockDisposeDispay(samplerequestdto);
        }
        public DataSet FillGridEditSample(SampleRequestDTO samplerequestdto)
        {
            return samplerequestDataAcces.FillGridEditSample(samplerequestdto);
        }
        public DataSet getSampleStockDisposeDispayEdit(SampleRequestDTO samplerequestdto)
        {
            return samplerequestDataAcces.getSampleStockDisposeDispayEdit(samplerequestdto);
        }
    }
}
