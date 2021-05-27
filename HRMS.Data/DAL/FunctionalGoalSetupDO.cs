using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using HRMS.Data;
using System.Reflection;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Data;

namespace HRMS.Data.DLL
{
    public class FunctionalGoalSetupDO
    {
        private Entities dbContext;
        public FunctionalGoalSetupDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public long InsertFunctionalGoal(HRSetupEmployeeFunctionalGoalMaster FunctionalGoalRecord)
        {
            int result = 0;
            try
            {
                dbContext.HRSetupEmployeeFunctionalGoalMasters.Add(FunctionalGoalRecord);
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
        public object GetFunctionalGoal(int startRowIndex, int maximumRows, long empID, long compID)
        {
            var getFunctionalGoal = (from functionalgoal in dbContext.HRSetupEmployeeFunctionalGoalMasters
                                     join emppersonal in dbContext.EmployeePersonalMasters on functionalgoal.Employee_ID equals emppersonal.EmployeeID
                                     where emppersonal.EmployeeID == ((empID == 0) ? emppersonal.EmployeeID : empID) && emppersonal.CompanyID == compID
                                     orderby emppersonal.FirstName, emppersonal.LastName
                                     select new { functionalgoal.Employee_ID, functionalgoal.Employee_FG_Master_ID, functionalgoal.Effective_Date, EmployeeName = emppersonal.FirstName + (emppersonal.MiddleName == null ? (" " + emppersonal.LastName) : (" " + emppersonal.MiddleName + " ") + emppersonal.LastName) }).ToList();
            return getFunctionalGoal
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountFunctionalGoal(int startRowIndex, int maximumRows, long empID, long compID)
        {
            var getFunctionalGoal = from functionalgoal in dbContext.HRSetupEmployeeFunctionalGoalMasters
                                    join emppersonal in dbContext.EmployeePersonalMasters on functionalgoal.Employee_ID equals emppersonal.EmployeeID
                                    where emppersonal.EmployeeID == ((empID == 0) ? emppersonal.EmployeeID : empID) && emppersonal.CompanyID == compID
                                    select functionalgoal;
            return getFunctionalGoal
                 .Count();
        }
        public object GetFunctionalGoalNestedDetail(long FnID)
        {
            return (from j in dbContext.HRSetupEmployeeFunctionalGoalDetails
                    where j.Employee_FG_Master_ID == FnID
                    orderby j.Functional_Goal
                    select new { j.Employee_FG_Detail_ID, j.Employee_FG_Master_ID, j.Functional_Goal, j.Weightage }).ToList();
        }
        public HRSetupEmployeeFunctionalGoalMaster GetFunctionalGoalByID(long FunctionalGoalID)
        {
            return dbContext.HRSetupEmployeeFunctionalGoalMasters.Where(h => h.Employee_FG_Master_ID == FunctionalGoalID).First();
        }
        public EmployeePersonalMaster GetEmployeeByID(long empid)
        {

            return dbContext.EmployeePersonalMasters.Where(h => h.EmployeeID == empid).First();

        }
        public long InsertFunctionalGoalDetail(HRSetupEmployeeFunctionalGoalDetail FunctionalGoalDetailRecord)
        {
            int result = 0;
            try
            {
                dbContext.HRSetupEmployeeFunctionalGoalDetails.Add(FunctionalGoalDetailRecord);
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
        public IEnumerable<HRSetupEmployeeFunctionalGoalDetail> GetFunctionalGoaldetail(long FunctionalGoalID)
        {
            return dbContext.HRSetupEmployeeFunctionalGoalDetails.Where(h => h.Employee_FG_Master_ID == FunctionalGoalID).ToList();
        }
        public object GetFunctionalGoalDetail(long FunctionalGoalID)
        {
            return dbContext.HRSetupEmployeeFunctionalGoalDetails.Where(h => h.Employee_FG_Master_ID == FunctionalGoalID).ToList();
        }
        public HRSetupEmployeeFunctionalGoalMaster FunctionalGoalByID(long FunctionalGoalID)
        {

            return dbContext.HRSetupEmployeeFunctionalGoalMasters.Where(h => h.Employee_FG_Master_ID == FunctionalGoalID).First();

        }
        public int UpdateFunctionalGoal(HRSetupEmployeeFunctionalGoalMaster HolidayDetailRecord)
        {

            int result = 0;
            try
            {
                dbContext.Entry(HolidayDetailRecord).State = System.Data.EntityState.Modified;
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
        public int UpdateFunctionalGoalDetail(HRSetupEmployeeFunctionalGoalDetail FunctionalGoalDetailRecord)
        {
            int result = 0;
            try
            {
                dbContext.Entry(FunctionalGoalDetailRecord).State = System.Data.EntityState.Modified;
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
        public HRSetupEmployeeFunctionalGoalDetail FunctionalGoalDetailByID(long FunctionalGoalDetailID)
        {

            return dbContext.HRSetupEmployeeFunctionalGoalDetails.Where(h => h.Employee_FG_Detail_ID == FunctionalGoalDetailID).First();

        }
        public object DeleteFgDetail(long Id)
        {
            var query = dbContext.HRSetupEmployeeFunctionalGoalDetails.Where(f => f.Employee_FG_Detail_ID == Id).FirstOrDefault();
            dbContext.HRSetupEmployeeFunctionalGoalDetails.Remove(query);
            return dbContext.SaveChanges();
        }
    }
}
