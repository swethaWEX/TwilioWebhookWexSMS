using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using Twilio.AspNet.Core; // Necessary for Twilio's helper methods
using Twilio.TwiML;      // Used to generate the XML response for inbound messages
using Twilio.TwiML.Messaging;
namespace TwilioWebhookWexSMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TwilioWebhookController : TwilioController
    {
        private readonly ILogger<TwilioWebhookController> _logger;
        private readonly IConfiguration _configuration;

        // Dependency Injection for logging and configuration access
        public TwilioWebhookController(
            ILogger<TwilioWebhookController> logger,
            IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }


        [HttpPost("inbound")]
        [Consumes(MediaTypeNames.Application.FormUrlEncoded)]
        public TwiMLResult InboundMessage([FromForm] string Body,
                                          [FromForm] string From,
                                          [FromForm] string MessageSid)
        {
            var response = new MessagingResponse();

            // Check the message body for keywords (Case-insensitive)
            string incomingBody = Body?.Trim().ToUpper() ?? string.Empty;

            if (incomingBody == "STOP" || incomingBody == "QUIT")
            {
                // This handles the regulatory requirement for user opt-out
                _logger.LogInformation("User {From} sent STOP keyword.", From);
                response.Message("You have been successfully unsubscribed. Reply START to resubscribe.");
                // Database.UpdateConsent(request.From, SmsConsentStatus.OptedOut);
            }
            else if (incomingBody == "START" || incomingBody == "YES")
            {
                // User is opting back in
                _logger.LogInformation("User {From} sent START keyword.", From);
                response.Message("Welcome back! You will now receive notifications.");
                // Database.UpdateConsent(request.From, SmsConsentStatus.OptedIn);
            }
            else
            {
                // Handle general user reply (e.g., provide support)
                _logger.LogInformation("Inbound message from {From}: {Body}", From, Body);
                response.Message("Thank you for your message. We have received your inquiry and will respond shortly.");
                // Queue.SendToSupportTopic(request);
            }

            // Twilio requires the response to be TwiML (XML). TwiMLResult handles the content type.
            return TwiML(response);
        }
    }
}
