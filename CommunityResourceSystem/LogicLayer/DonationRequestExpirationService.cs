using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using LogicLayerInterfaces;
using DataDomain;
using DataAccessInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/16/2026
    /// Summary: Service for handling donation request expiration notifications via email
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/16/2026
    /// What Was Changed: Initial Creation - UC-EPK-02
    /// </summary>
    public class DonationRequestExpirationService : IDonationRequestExpirationService
    {
        private readonly IDonationRequestAccessor _donationRequestAccessor;
        
        private const string FromEmail = "qkJ5T1z5D9@gmail.com";
        private const string SmtpPassword = "alxqkkttrmeachsf";
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 587;

        public DonationRequestExpirationService() : this(new DataAccessLayer.DonationRequestAccessor())
        {
        }

        public DonationRequestExpirationService(IDonationRequestAccessor donationRequestAccessor)
        {
            _donationRequestAccessor = donationRequestAccessor;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Processes expired donation requests - retrieves expired requests,
        /// sends email notifications, and updates their status to Expired
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        public int ProcessExpiredDonationRequests(int daysThreshold = 30)
        {
            List<ExpiredDonationRequestVM> expiredRequests = 
                _donationRequestAccessor.SelectExpiredDonationRequests(daysThreshold);

            int processedCount = 0;

            foreach (var request in expiredRequests)
            {
                bool emailSent = SendExpirationEmail(request);
                
                if (emailSent)
                {
                    _donationRequestAccessor.UpdateDonationRequestToExpired(request.DonationRequestID);
                    processedCount++;
                }
            }

            return processedCount;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Sends an email notification for an expired donation request
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        public bool SendExpirationEmail(ExpiredDonationRequestVM expiredRequest)
        {
            if (expiredRequest == null || string.IsNullOrEmpty(expiredRequest.Email))
            {
                return false;
            }

            try
            {
                string subject = $"The request for {expiredRequest.ItemsSummary} has expired";
                
                string body = BuildEmailBody(expiredRequest);

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(FromEmail);
                    mail.To.Add(expiredRequest.Email);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    using (SmtpClient smtp = new SmtpClient(SmtpHost, SmtpPort))
                    {
                        smtp.Timeout = 10000;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(FromEmail, SmtpPassword);
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Builds the email body with request details
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        private string BuildEmailBody(ExpiredDonationRequestVM request)
        {
            StringBuilder body = new StringBuilder();

            body.AppendLine($"Dear {request.GivenName} {request.FamilyName},");
            body.AppendLine();
            body.AppendLine("Your donation request has expired because it was not fulfilled within the required time period.");
            body.AppendLine();
            body.AppendLine("Request Details:");
            body.AppendLine($"- Request ID: {request.DonationRequestID}");
            body.AppendLine($"- Items: {request.ItemsSummary}");
            body.AppendLine($"- Request Date: {request.RequestDate:MMMM dd, yyyy}");
            body.AppendLine($"- Address: {request.StreetAddress}, {request.City}, {request.State} {request.ZipCode}");
            body.AppendLine();
            body.AppendLine("If you still need assistance, please submit a new request.");
            body.AppendLine();
            body.AppendLine("Thank you for using Community Resource System.");
            body.AppendLine();
            body.AppendLine("Best regards,");
            body.AppendLine("Community Resource System Team");

            return body.ToString();
        }
    }
}