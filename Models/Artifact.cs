using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AboriginalArtGalleryAPI.Models
{
    public class Artifact
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string ArtStyle { get; set; }

        [ForeignKey("Artist")]
        public int ArtistId { get; set; }

        public Artist? Artist { get; set; }
    }
}