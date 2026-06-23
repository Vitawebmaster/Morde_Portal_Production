using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface IMRPPresenter
    {
        DataSet GetMRPDetails();
        bool InsertMRP(MRPDTO mrpdtp);
        DataSet GetStates();
        DataSet GetUnitOfMeasure();
        int ActivateDeactivate(MRPDTO mrpdtp);

        DataSet GetUOM();

        DataSet CheckData(MRPDTO mrpdto);
    }
}
