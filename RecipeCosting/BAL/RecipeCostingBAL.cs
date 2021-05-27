using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using RecipeCosting.BAL;
using RecipeCosting.DAL;
using Modules.Common;
 
namespace RecipeCosting.BAL
{

    public class RecipeCostingBAL
    {
        RecipeCostingDAL CMD = new RecipeCostingDAL(Connections.PMS);
        //private SystemActivityBusinessObject saBO = new SystemActivityBusinessObject();
        private SqlDataAccessLayer objDataBase;
    }
}
