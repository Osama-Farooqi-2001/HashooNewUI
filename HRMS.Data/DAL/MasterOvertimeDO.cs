using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;
using System.Globalization;

namespace HRMS.Data.DLL
{
  public class MasterOvertimeDO
    {
         private Entities dbContext;
         public MasterOvertimeDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
         public object fillOvertimeDataInGrid(int startRowIndex, int maximumRows)
         {
             var GetOverTime = from overtime in dbContext.SetupOvertimeMasters
                     where overtime.CompanyID == UserProfileInfo.GetProfile.CompanyID
                     orderby overtime.PreparedDate descending
                               select new { overtime.OvertimeID, overtime.Description, overtime.FixAmount, overtime.SalaryPercentage, overtime.EffectiveDate, overtime.PreparedDate };
             return GetOverTime
                 .Skip(startRowIndex)
                 .Take(maximumRows)
                 .ToList();
         }
         public int CountOvertimeDataInGrid(int startRowIndex, int maximumRows)
         {
             var GetOverTime = from overtime in dbContext.SetupOvertimeMasters
                               where overtime.CompanyID == UserProfileInfo.GetProfile.CompanyID
                               select overtime;
             return GetOverTime
                 .Count();
         }     
         public int InsertOvertime(SetupOvertimeMaster OvertimeRecord)
         {
             dbContext.SetupOvertimeMasters.Add(OvertimeRecord);
             int result = dbContext.SaveChanges();
             return result;
         }
         public SetupOvertimeMaster GetOvertimeDataByID(long overtimeid)
         {
             return dbContext.SetupOvertimeMasters.Where(d => d.OvertimeID == overtimeid).First();
         }
         public int UpdateOvertime(SetupOvertimeMaster overtimeRecord)
         {

             int result = 0;
             try
             {
                 dbContext.Entry(overtimeRecord).State = System.Data.EntityState.Modified;
                 result = dbContext.SaveChanges();
             }
             catch (System.Data.Entity.Validation.DbEntityValidationException dex)
             {
                 foreach (var validationerrors in dex.EntityValidationErrors)
                 {
                     foreach (var validationerror in validationerrors.ValidationErrors)
                     {
                         string error;
                         error = string.Concat(validationerror.PropertyName, validationerror.ErrorMessage);
                     }
                 }
             }
             return result;


         }

         public object DeleteOvertimeDetail(long Id)
         {
             var Deletequery = dbContext.SetupOvertimeMasters.Where(o => o.OvertimeID == Id).First();
             dbContext.SetupOvertimeMasters.Remove(Deletequery);
             dbContext.SaveChanges();
             return Deletequery;
         }
         public int PolicyExists(long Id)
         {
             return dbContext.SetupOvertimeEmployeeDetails.Where(o => o.OvertimeID == Id).Count();
         }
    }
}
