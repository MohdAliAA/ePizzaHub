using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.UI.Models.ApiResponseModel
{
    public class ApiResponsesFormatModel<T>
    {
        public bool Success {  get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public ApiResponsesFormatModel() { }

        public ApiResponsesFormatModel(bool success, string msg, T data)
        {
            Success = success;
            Message = msg;
            Data = data;
        }
    }
}
