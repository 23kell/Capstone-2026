using DataDomain;
using System;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 04/07/2026
    /// Summary: ViewModel used for creating and editing Notice records in the MVC web application. Handles form binding and conversion to/from the Notice domain model.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/08/2026
    /// What Was Changed: Made optional string fields nullable so create form binding does not fail validation.
    /// </Summary>
    /// </summary>
    public class NoticeFormViewModel
    {
        public string? NoticeID { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = "";

        [Required]
        public string Body { get; set; } = "";

        public string? TargetType { get; set; }

        [Required]
        public string? TargetID { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? StartsAt { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? EndsAt { get; set; }

        public bool Active { get; set; }

        public Notice ToDomain(string? userId)
        {
            return new Notice
            {
                NoticeID = string.IsNullOrWhiteSpace(this.NoticeID)
                    ? Guid.NewGuid().ToString().ToLower()
                    : this.NoticeID,
                Title = this.Title,
                Body = this.Body,
                TargetType = this.TargetType,
                TargetID = this.TargetID,
                StartsAt = this.StartsAt,
                EndsAt = this.EndsAt,
                CreatedByUserID = userId,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true
            };
        }
        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/07/2026
        /// Summary: Builds a NoticeFormViewModel from an existing Notice domain object for edit operations.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public static NoticeFormViewModel FromDomain(Notice notice)
        {
            return new NoticeFormViewModel
            {
                NoticeID = notice.NoticeID,
                Title = notice.Title,
                Body = notice.Body,
                TargetType = notice.TargetType,
                TargetID = notice.TargetID,
                StartsAt = notice.StartsAt,
                EndsAt = notice.EndsAt,
                Active = true
            };
        }
    }
}