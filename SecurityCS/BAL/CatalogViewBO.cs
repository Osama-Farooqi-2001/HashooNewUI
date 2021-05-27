using System;
using SecurityCS.DAL;
using Modules.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SecurityCS.BAL
{
    public class CatalogViewBO
    {
        CatalogViewDO CVDO = new CatalogViewDO(Connections.SECURITY);

        public Result CatalogViewStartUpData()
        {
            return CVDO.CatalogViewStartUpData();
        }

        public Result CatalogViewGETITEMS(Int64 categoryID,int Employee_ID)
        {
            return CVDO.CatalogViewGETITEMS(categoryID, Employee_ID);
        }
    }
}
