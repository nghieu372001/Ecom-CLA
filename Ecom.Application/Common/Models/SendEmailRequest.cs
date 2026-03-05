namespace Ecom.Application.Common.Models;


public record SendEmailRequest(string To, string Subject, string Body);