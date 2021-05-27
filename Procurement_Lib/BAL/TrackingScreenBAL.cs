using Modules.Common;
using Procurement_Lib.DAL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Procurement_Lib.BAL
{
    public class TrackingScreenBAL
    {
        #region Declaration
        private int _Tracking_ID;
        private string _PR_ID;
        private string _SR_No;
        private string _Comments;
        private string _CreatedBy;
        private DateTime _CreatedDate;

        #endregion

        #region Properties

        public int Tracking_ID
        {
            get { return _Tracking_ID; }
            set { _Tracking_ID = value; }
        }

        public string PR_ID
        {
            get { return _PR_ID; }
            set { _PR_ID = value; }
        }

        public string SR_No
        {
            get { return _SR_No; }
            set { _SR_No = value; }
        }

        public string Comments
        {
            get { return _Comments; }
            set { _Comments = value; }
        }

        public string CreatedBy
        {
            get { return _CreatedBy; }
            set { _CreatedBy = value; }
        }

        public DateTime CreatedDate
        {
            get { return _CreatedDate; }
            set { _CreatedDate = value; }
        }
        #endregion

        TrackingScreenDAL objTrack = new TrackingScreenDAL(Connections.Procurement);

        #region Procedure

        public string InsertRecord()
        {
            ArrayList data = new ArrayList();
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                data.Add(PR_ID);
                data.Add(SR_No);
                data.Add(Comments);
                data.Add(CreatedBy);
                data.Add(CreatedDate);

                _RetVal = objTrack.InsertTrackingRecord(data);

                return _RetVal;

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            finally
            {
                objCommand = null;
            }

        }

        public string UpdateRecord()
        {
            ArrayList data = new ArrayList();
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                data.Add(Tracking_ID);
                data.Add(PR_ID);
                data.Add(SR_No);
                data.Add(Comments);

                _RetVal = objTrack.UpdateTrackingRecord(data);

                return _RetVal;

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            finally
            {
                objCommand = null;
            }

        }

        public Result SelectAllRecords(string PRID, string SRNo, string FromDate, string ToDate)
        {
            return objTrack.SelectAllRecord(PRID, SRNo, FromDate, ToDate);
        }

        #endregion

    }
}
