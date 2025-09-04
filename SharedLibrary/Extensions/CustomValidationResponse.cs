using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using SharedLibrary.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.Extensions
{
    public static class CustomValidationResponse
    {
        public static void AddCustomValidationResponse(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options => //Api davranisini degistirme
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState.Values.Where(x=>x.Errors.Count > 0).SelectMany(x=>x.Errors).Select(x=>x.ErrorMessage); //context uzerinden hata mesajlarina erisme

                    ErrorDto errorDto = new ErrorDto(errors.ToList(),true);

                    var response = Response<NoContentResult>.Fail(errorDto, 400); // Istenilen formata donusturme

                    return new BadRequestObjectResult(response);
                };
            });
        }
    }
}
