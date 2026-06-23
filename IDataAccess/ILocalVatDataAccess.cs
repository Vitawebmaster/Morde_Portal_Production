using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface ILocalVatDataAccess
    {
        DataSet FillDD();
        bool InsertLocalVat(LocalVatDTO localVatDTO);
        DataSet FillGV();

        DataSet CheckData(LocalVatDTO localVatDTO);
    }
}
