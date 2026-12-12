using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Payroll.Model.Common
{
    public class ResponseModel
    {
        public HttpStatusCode StatusCode { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
        public int DataLength { get; set; }
        public int TotalRecords { get; set; }
        public bool Error { get; set; }
        public object ErrorDetail { get; set; }
    }
}
