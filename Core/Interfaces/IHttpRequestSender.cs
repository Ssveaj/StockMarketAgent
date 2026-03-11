using Core.Enums;

namespace Core.Interfaces
{
    public interface IHttpRequestSender
    {
        Task<HttpResponseMessage> ExecuteSender(SenderOptions senderOptions, string urlParams = "");
    }
}
