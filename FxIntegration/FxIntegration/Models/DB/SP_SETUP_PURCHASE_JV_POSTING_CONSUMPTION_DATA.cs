using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FxIntegration.Models.DB
{
    internal class SP_SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA
    {
        [JsonPropertyName("DOCUMENTNUMBER")]
        public string DocumentNumber { get; set; }
        [JsonPropertyName("DOCUMENTSERIAL")]
        public string DocumentSerial { get; set; }
        [JsonPropertyName("DOCUMENTTYPE")]
        public string DocumentType { get; set; }
        [JsonPropertyName("DOCUMENTDATE")]
        public string DOCUMENTDATE { get; set; }
        [JsonPropertyName("ISITEMRECORD")]
        public string ISITEMRECORD { get; set; }
        [JsonPropertyName("ISTAXRECORD")]
        public string ISTAXRECORD { get; set; }
        [JsonPropertyName("SUPPLIERCODE")]
        public string SUPPLIERCODE { get; set; }
        [JsonPropertyName("INVCCYYMM")]
        public string INVCCYYMM { get; set; }

        [JsonPropertyName("BILLNUMBER")]
        public string BILLNUMBER { get; set; }
        [JsonPropertyName("BILLDATE")]
        public string BillDate { get; set; }
        [JsonPropertyName("STORECODE")]
        public string STORECODE { get; set; }
        [JsonPropertyName("ITEMCODE")]
        public string ITEMCODE { get; set; }
        [JsonPropertyName("SUBCODE")]
        public string SUBCODE { get; set; }
        [JsonPropertyName("ITEMNAME")]
        public string ITEMNAME { get; set; }
        [JsonPropertyName("HSNCODE")]
        public string HSNCODE { get; set; }
        [JsonPropertyName("UOM")]
        public string UOM { get; set; }
        [JsonPropertyName("ITEMGROUP")]
        public string ITEMGROUP { get; set; }
        [JsonPropertyName("ITEMGROUPNAME")]
        public string ITEMGROUPNAME { get; set; }
        [JsonPropertyName("COSTCENTERCODE")]
        public string COSTCENTERCODE { get; set; }
        [JsonPropertyName("GRNDATE")]
        public string GRNDATE { get; set; }
        [JsonPropertyName("GRNNUMBER")]
        public string GRNNUMBER { get; set; }
        [JsonPropertyName("BATCHNUMBER")]
        public string BATCHNUMBER { get; set; }
        [JsonPropertyName("EXPIRYDATE")]
        public string EXPIRYDATE { get; set; }
        [JsonPropertyName("PONUMBER")]
        public string PONUMBER { get; set; }
        [JsonPropertyName("POSERIAL")]
        public string POSERIAL { get; set; }
        [JsonPropertyName("INVQUANTITY")]
        public string INVQUANTITY { get; set; }
        [JsonPropertyName("RATE")]
        public string RATE { get; set; }
        [JsonPropertyName("ITEMVALUE")]
        public string ITEMVALUE { get; set; }
        [JsonPropertyName("TAXSTRUCTURE")]

        public string TAXSTRUCTURE { get; set; }
        [JsonPropertyName("TRANSACTIONCURRENCY")]
        public string TRANSACTIONCURRENCY { get; set; }
        [JsonPropertyName("TRANSACTIONEXCHANGERATE")]
        public string TRANSACTIONEXCHANGERATE { get; set; }
        [JsonPropertyName("TRANSACTIONRATE")]
        public string TRANSACTIONRATE { get; set; }
        [JsonPropertyName("TRANSACTIONVALUE")]
        public string TRANSACTIONVALUE { get; set; }
        [JsonPropertyName("ITCAPPLICABLE")]
        public string ITCAPPLICABLE { get; set; }
        [JsonPropertyName("ISCAPTIALGOODS")]
        public string ISCAPTIALGOODS { get; set; }
        [JsonPropertyName("TAXCODE")]
        public string TAXCODE { get; set; }
        [JsonPropertyName("TAXABLEAMOUNT")]
        public string TAXABLEAMOUNT { get; set; }
        [JsonPropertyName("CALCULATIONTYPE")]
        public string CALCULATIONTYPE { get; set; }
        [JsonPropertyName("TAXPERCENTAGE")]
        public string TAXPERCENTAGE { get; set; }

        [JsonPropertyName("TAXAMOUNT")]
        public string TransactionTaxAmount { get; set; }
        [JsonPropertyName("TAXTYPE")]
        public string TAXTYPE { get; set; }
        [JsonPropertyName("ISEXEMPTED")]
        public string ISEXEMPTED { get; set; }
        [JsonPropertyName("PJVTYP")]
        public string PJVType { get; set; }


    }
}
