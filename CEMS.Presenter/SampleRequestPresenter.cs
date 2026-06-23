using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
    public class SampleRequestPresenter : ISampleRequestPresenter
    {
        ISampleRequestBusinessComponent samplerequestBusinessComponent = (new Resolver()).ResolverSampleRequestBusinessComponent();
        public DataSet GetUOM()
        {
            return samplerequestBusinessComponent.GetUOM();
        }

        public DataSet getWareHouse(SampleRequestDTO samplerequestdto)
        {
            return samplerequestBusinessComponent.getWareHouse(samplerequestdto);
        }
        //public DataSet InsertSampleRequest(SampleRequestDTO samplerequestdto)
        //{
        //    return samplerequestBusinessComponent.InsertSampleRequest(samplerequestdto);
        //}
        public DataSet InsertSampleRequest(SampleRequestDTO samplerequestdto)
        {
            return samplerequestBusinessComponent.InsertSampleRequest(samplerequestdto);
        }
        public DataSet getSampleStockDisposeDispay(SampleRequestDTO samplerequestdto)
        {
            return samplerequestBusinessComponent.getSampleStockDisposeDispay(samplerequestdto);
        }
       public DataSet FillGridEditSample(SampleRequestDTO samplerequestdto)
        {
            return samplerequestBusinessComponent.FillGridEditSample(samplerequestdto);
        }
       public DataSet getSampleStockDisposeDispayEdit(SampleRequestDTO samplerequestdto)
       {
           return samplerequestBusinessComponent.getSampleStockDisposeDispayEdit(samplerequestdto);
       }

    }
}
