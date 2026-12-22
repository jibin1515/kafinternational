namespace Kafgroup.Web.Areas.Admin.Models
{
    public class SectionToggleHeaderModel
    {
        public string SectionKey { get; set; } = string.Empty;
        public int Order { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string? ActionUrl { get; set; }
        public string? ActionLabel { get; set; }
    }

    public class ImageUploadFieldModel
    {
        public string Label { get; set; } = "Image";
        public string FileInputName { get; set; } = "ImageFile";
        public string FileInputId { get; set; } = "imageFile";
        public string PreviewContainerId { get; set; } = "imagePreviewContainer";
        public string PreviewImgId { get; set; } = "imagePreview";
        public string RemoveButtonId { get; set; } = "removeImageButton";
        public string RemoveInputName { get; set; } = "removeImage";
        public string RemoveInputId { get; set; } = "removeImage";
        public string? ExistingPath { get; set; }
        public string? Accept { get; set; } = "image/*";
        public bool AllowVideoPreview { get; set; }
        public bool IsSingleImageStandard { get; set; }
        public string? HelpText { get; set; }
    }

    public class TableRowActionsModel
    {
        public int Id { get; set; }
        public string EditAction { get; set; } = string.Empty;
        public string DeleteAction { get; set; } = string.Empty;
    }
}
