using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface ISampleRequestDataAccess
    {
        DataSet GetUOM();
        DataSet getWareHouse(SampleRequestDTO samplerequestdto);

        //DataSet InsertSampleRequest(SampleRequestDTO samplerequestdto);

        DataSet InsertSampleRequest(SampleRequestDTO samplerequestdto);

        DataSet getSampleStockDisposeDispay(SampleRequestDTO samplerequestdto);

        DataSet FillGridEditSample(SampleRequestDTO samplerequestdto);

        DataSet getSampleStockDisposeDispayEdit(SampleRequestDTO samplerequestdto);
    }
}
