using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Modules.Common;
using System.Collections;

public class SystemActivityDataObject
{
    private SqlDataAccessLayer objDataBase;
    public SystemActivityDataObject(string connectionString)
    {
        objDataBase = new SqlDataAccessLayer(connectionString);
    }
    public Result InsertRecord(ArrayList @params)
    {
        Result rst = new Result();
        SqlCommand objCommand = new SqlCommand();
        try
        {
            foreach (var param in @params)
                objCommand.Parameters.Add(param);

            rst = objDataBase.ExecuteScalar("SP_SYSTEM_ACTIVITIES_MASTER_INSERT", objCommand, true);

            return rst;
        }
        catch (Exception ex)
        {
            rst.IsSuccessful = false;
            rst.Message = ex.Message;
            return rst;
        }

        finally
        {
            objCommand = null;
        }
    }
    public Result InsertEmailLogs(ArrayList @params)
    {
        Result rst = new Result();
        SqlCommand objCommand = new SqlCommand();
        try
        {
            foreach (var param in @params)
                objCommand.Parameters.Add(param);
            rst = objDataBase.ExecuteScalar("SP_SYSTEM_EMAIL_ROUTING_LOGS_INSERT", objCommand, false);
            return rst;
        }
        catch (Exception ex)
        {
            rst.IsSuccessful = false;
            rst.Message = ex.Message;
            return rst;
        }

        finally
        {
            objCommand = null;
        }
    }
}
