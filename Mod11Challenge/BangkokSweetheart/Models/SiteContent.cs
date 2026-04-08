using System.ComponentModel.DataAnnotations;

namespace BangkokSweetheart.Models
{
    /// <summary>
    /// Stores editable text content for site pages (Home, About, etc.).
    /// Each row is a key-value pair: the key identifies the section,
    /// and the content holds the text an admin can edit.
    /// </summary>
    public class SiteContent
    {
        // Primary key
        public int Id { get; set; }

        /// <summary>
        /// Which page this content belongs to (e.g., "Home", "About").
        /// </summary>
        [Required]
        [StringLength(50)]
        public string PageKey { get; set; } = string.Empty;

        /// <summary>
        /// Identifies the specific section on the page (e.g., "HeroTagline", "StoryParagraph1").
        /// </summary>
        [Required]
        [StringLength(100)]
        public string SectionKey { get; set; } = string.Empty;

        /// <summary>
        /// A friendly label shown in the admin edit form.
        /// </summary>
        [Required]
        [StringLength(100)]
        [Display(Name = "Label")]
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// The actual text content displayed on the page.
        /// </summary>
        [Required(ErrorMessage = "Content cannot be empty.")]
        [StringLength(2000, ErrorMessage = "Content cannot exceed 2000 characters.")]
        [Display(Name = "Content")]
        public string Content { get; set; } = string.Empty;
    }
}
