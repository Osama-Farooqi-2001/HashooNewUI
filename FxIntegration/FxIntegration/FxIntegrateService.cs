using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using FxIntegration.Data;
using FxIntegration.Models.DB;
using FxIntegration.Models.IDX;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace FxIntegration
{
    public partial class FxIntegrateService : ServiceBase
    {
        public FxIntegrateService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            
        }



        protected override void OnStop()
        {
            

        }

        public async Task ProcessMonthEndClosing() {
            var data = new List<SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA>();
            
            IDbConnection conn = null;
            //PSL Data
            try
            {
                conn = new PSLDapperContext().CreateConnection();
                conn.Open();
                //Get Property List
                var propertyList = await conn.QueryAsync<SETUP_MONTHLY_CLOSING_MASTER>("select * from SETUP_MONTHLY_CLOSING_MASTER where Month(Closing_Month) = Month(getdate())", commandType: CommandType.Text);
                
                foreach (var property in propertyList) {
                    
                    data = GetMonthEndClosing(conn, property.PropertyId);

                    using (var client = new HttpClient())
                    {
                        var request = new IdxRequest();
                         
                        request.PRODUCTID = 40979;
                        request.FXPROPERTYCODE = 7758;
                        request.USERID = "demouser7758@idsnext.com";
                        request.MESSAGE = data;

                        var httpContent = new StringContent(
                            System.Text.Json.JsonSerializer.Serialize<IdxRequest>(request)
                            );
                                               

                        var httpResponse = await client.PostAsync("https://fxfasstagingapi.idsnext.live/api/PJVPosting/SaveThirdPartyINV",
                            httpContent
                            );

                        if (Convert.ToInt32(httpResponse.StatusCode)  == 1)
                        {
                            //Sent Successfully
                            string responsecontent =await httpResponse.Content.ReadAsStringAsync();
                            var response = System.Text.Json.JsonSerializer.Deserialize<IdxResponse>(responsecontent);
                            var Message = httpResponse.RequestMessage;
                        }
                        else { 
                            //Log Failure reason 
                        }
                    }
                    

                }
                
            }
            catch (Exception ex) {

            }
            finally {
                if (conn != null || conn.State == ConnectionState.Open)
                { 
                    conn.Close();
                    conn.Dispose();
                    conn = null;
                }
            }

            //HHL Data
            //data = new List<SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA>(); //Comment this if you want to combine HHL and PSL Data
            //PropertyId = 2;
            //data.AddRange(GetMonthEndClosing((new HHLDapperContext()).CreateConnection()), PropertyId);

        }
        private List<SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA> GetMonthEndClosing(IDbConnection con, long PropertyId)
        {
             
            //var sqlParams = new SqlParameter[] {
            //    new SqlParameter("@Month", "January"),
            //    new SqlParameter("@PropertyId", PropertyId)
            //};

            
            var sqlParams = new { Month = "January", PropertyId = PropertyId };
             

           
            var list = con.QueryAsync<SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA>("SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA", sqlParams, null, null, CommandType.StoredProcedure).GetAwaiter().GetResult();
            return list.ToList();


            
        }

        private void MonthEndTimer_Tick(object sender, EventArgs e)
        {
            _=ProcessMonthEndClosing();
        }
    }
}
