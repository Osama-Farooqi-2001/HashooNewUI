using System;
using SecurityCS.DAL;
using Modules.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SecurityCS.BAL
{
    public class RequestItemQtyLimitBO
    {
        RequestItemQtyLimitDO RIQLDO = new RequestItemQtyLimitDO(Connections.SECURITY);
        public Result RIQL_StartUpData()
        {
            return RIQLDO.RIQL_StartUpData();
        }

        public Result InsertData(long CategoryID, long Quantity, string CreatedByID, Boolean IsActive)
        {
            return RIQLDO.InsertData(CategoryID, Quantity, CreatedByID, IsActive);
        }

        public Result UpdateData(long CategoryID, long NewCategoryID, long Quantity, string ModifiedByID, Boolean IsActive)
        {
            return RIQLDO.UpdateData(CategoryID, NewCategoryID, Quantity, ModifiedByID, IsActive);
        }
    }
}
