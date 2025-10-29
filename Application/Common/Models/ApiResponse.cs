
using Application.Common.Constants;
using Application.DTOs.Shared;
using FluentValidation.Results;

namespace Application.Common.Models;

public class ApiResponse<T>
{
    public bool Succeeded { get; set; }
    public string Message { get; set; }
    public List<string> Errors { get; set; }
    public List<LookUpDTO> LookupData { get; set; }
    public T Data { get; set; }

    public ApiResponse(bool success, string message = null)
    {
        Succeeded = success ? true : false;
        Message = message ?? ResponseMessages.Success;
    }
    public ApiResponse(T data, string message = null)
    {
        Succeeded = true;
        Message = message ?? ResponseMessages.Success;
        Data = data;
        Errors = null;
    }
    public ApiResponse(List<LookUpDTO> lookupModels)
    {
        Succeeded = true;
        LookupData = lookupModels;
        Errors = null;
    }
    public ApiResponse(List<ValidationFailure> ErrorsProprety)
    {
        List<string> errors = new List<string>();
        foreach (var item in ErrorsProprety)
            errors.Add(item.ErrorMessage);
        Succeeded = false;
        Message = "error";
        Errors = errors;
        Data = default;
    }
    public ApiResponse(string errorMessage)
    {
        Succeeded = false;
        Message = "error";
        Errors = new List<string>() { errorMessage };
        Data = default;
    }
}
