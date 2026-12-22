using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class ContactSetting : BaseEntity
    {
        public string? CallTitle { get; set; }
        public string? CallTitleAr { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public string? CallImagePath { get; set; }
        public string? CallImageAltText { get; set; }

        public string? EmailTitle { get; set; }
        public string? EmailTitleAr { get; set; }
        public string? Email1 { get; set; }
        public string? Email2 { get; set; }
        public string? EmailImagePath { get; set; }
        public string? EmailImageAltText { get; set; }
        public string? GetInTouchText { get; set; }
        public string? GetInTouchTextAr { get; set; }

        public string? AddressTitle { get; set; }
        public string? AddressTitleAr { get; set; }
        public string? Address { get; set; }
        public string? AddressAr { get; set; }
        public string? AddressImagePath { get; set; }
        public string? AddressImageAltText { get; set; }

        public string? FormSubTitle { get; set; }
        public string? FormSubTitleAr { get; set; }
        public string? FormTitle { get; set; }
        public string? FormTitleAr { get; set; }
        public string? FormBackgroundImagePath { get; set; }
        public string? FormBackgroundImageAltText { get; set; }

        public string? MapEmbedUrl { get; set; }

        public string? FooterTagline { get; set; }
        public string? FooterTaglineAr { get; set; }
        public string? CopyrightText { get; set; }
        public string? CopyrightTextAr { get; set; }
        public string? SideMenuDescription { get; set; }
        public string? SideMenuDescriptionAr { get; set; }
    }
}
