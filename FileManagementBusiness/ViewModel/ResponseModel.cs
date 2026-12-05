using System.Text.Json.Serialization;

namespace FileManagementBusiness;

public class ResponseModel<T>
{
    public ResponseModel()
    {
        IsSuccess = true;
        Message = string.Empty;
    }

    [JsonPropertyName("isSuccess")]
    public bool IsSuccess { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("data")]
    public T Data { get; set; }
}
