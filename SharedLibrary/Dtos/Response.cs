using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SharedLibrary.Dtos
{
    public class Response<T> where T : class
    {
        //private set demek, sadece bu sinifdan degistirebilirsin, set i hic yazmazsan burdanda set edilmez.
        public T Data { get; private set; }
        public int StatusCode { get; private set; }

        [JsonIgnore]
        public bool IsSuccesfull { get; private set; }

        public ErrorDto Error { get; private set; }

        public static Response<T> Success(T data, int statusCode)
        {
            return new Response<T> { Data = data, StatusCode = statusCode, IsSuccesfull = true };
        }

        public static Response<T> Success(int statusCode)
        {
            return new Response<T> {Data = default, StatusCode = statusCode, IsSuccesfull = true };
        }

        public static Response<T> Fail(ErrorDto errorDto, int statusCode)
        {
            return new Response<T> { Error = errorDto, StatusCode = statusCode, IsSuccesfull = false };
        }

        public static Response<T> Fail(string errorMessage, int statusCode,bool isShow)
        {
            var errorDto = new ErrorDto(errorMessage, isShow);

            return new Response<T> {Error = errorDto,StatusCode = statusCode,IsSuccesfull = false };
        }
    }
}
