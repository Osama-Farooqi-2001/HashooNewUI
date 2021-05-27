using System;
using SecurityCS.DAL;
using Modules.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SecurityCS.BAL
{
    public class CRCReportBO
    {
        CRC_ReportDO CRDO = new CRC_ReportDO(Connections.SECURITY);


        //CRC Setup Mapping
        public Result SetupCRCMappingStartUpData()
        {
            return CRDO.SetupCRCMappingStartUpData();
        }
        public Result SetupCRCMappingGetData(int RowIndex, int Pagesize, string FindByText)
        {
            return CRDO.SetupCRCMappingGetData(RowIndex, Pagesize, FindByText);
        }
        public Result SetupCRCMappingSaveRecord(string EmployeeCRC, string BudgetCRC, Int64 PreparedByID, Boolean IsActive)
        {
            return CRDO.SetupCRCMappingSaveRecord(EmployeeCRC, BudgetCRC, PreparedByID, IsActive);
        }
        public Result SetupCRCMappingUpdateRecord(Boolean IsActive, Int64 ModifiedByID, Int64 ID)
        {
            return CRDO.SetupCRCMappingUpdateRecord(IsActive, ModifiedByID, ID);
        }

        //CRC Setup
        public Result SetupCRCGetData(int RowIndex, int Pagesize, string FindByText)
        {
            return CRDO.SetupCRCGetData(RowIndex, Pagesize, FindByText);
        }
        public Result SetupCRCSaveRecord(string Region, string Business, string Department, Int64 CreatedByID, Boolean IsActive)
        {
            return CRDO.SetupCRCSaveRecord(Region, Business, Department, CreatedByID, IsActive);
        }
        public Result SetupCRCUpdateRecord(string Region, string Business, string Department, Int64 CreatedByID, Boolean IsActive)
        {
            return CRDO.SetupCRCUpdateRecord(Region, Business, Department, CreatedByID, IsActive);
        }
        public Result SetupCRCStartUpData()
        {
            return CRDO.SetupCRCStartUpData();
        }

        //CRC Report
        public Result GetCRCReport(int RowIndex, int Pagesize, string CRC_Code)
        {
            return CRDO.GetCRCReport(RowIndex, Pagesize, CRC_Code);
        }
        public Result CRCReportStartUpData()
        {
            return CRDO.CRCReportStartUpData();
        }
        public Result GetCRCReportExcel(string CRC_Code)
        {
            return CRDO.GetCRCReportExcel(CRC_Code);
        }
    }
}
