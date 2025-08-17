using AAePizzaHub.Models.ApiModels;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;

namespace AAePizzaHub.WebApi.Middleware
{
    public class CommomResponseMiddleware 
    {
        private readonly RequestDelegate _next;

        public CommomResponseMiddleware(RequestDelegate next )
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var originalBodystream = context.Response.Body;
            using (var memoryStream = new MemoryStream())
            {
                context.Response.Body = memoryStream;

                try 
                {
                    await _next(context);
                    // Check if the response is successful
                    if(context.Response.ContentType != null && context.Response.ContentType.Contains("application/json"))
                    {
                        memoryStream.Seek(0, SeekOrigin.Begin);
                        var responseBody = await new StreamReader(memoryStream).ReadToEndAsync();

                        var responseObj = new ApiResponsesFormatModel<object>(
                            success: context.Response.StatusCode >= 200 && context.Response.StatusCode < 299,
                            data: JsonSerializer.Deserialize<object>(responseBody)!,
                            msg: "Record retrieved successfully"
                            );
                            
                        var jsonResponse = JsonSerializer.Serialize(responseObj);
                        context.Response.Body = originalBodystream;
                        await context.Response.WriteAsync(jsonResponse);

                    }
                }
                catch (Exception ex) 
                {
                    context.Response.StatusCode = 500;
                    var errorResponse = new ApiResponsesFormatModel<object>
                        (
                            success: false,
                            data: (object)null,
                            msg: ex.Message
                        );
                    var jsonResponse = JsonSerializer.Serialize(errorResponse);
                    context.Response.Body = originalBodystream;
                    await context.Response.WriteAsync(jsonResponse);
                }
            }
        }

        //public async Task InvokeAsync(HttpContext context)
        //{

        //    // Call the next middleware in the pipeline
        //    await _next(context);
        //    // Check if the response is successful
        //    if (context.Response.StatusCode == StatusCodes.Status200OK)
        //    {
        //        // Create a common response format
        //        var response = new
        //        {
        //            success = true,
        //            msg = "Request processed successfully",
        //            data = context.Response.Body
        //        };
        //        // Write the response back to the client
        //        context.Response.ContentType = "application/json";
        //        await context.Response.WriteAsJsonAsync(response);
        //    }
        //}
    }
}
