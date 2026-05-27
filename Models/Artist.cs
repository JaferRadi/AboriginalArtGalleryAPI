using System.ComponentModel.DataAnnotations;

namespace AboriginalArtGalleryAPI.Models
{
    public class Artist
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string Tribe { get; set; }

        [Required]
        public string Biography { get; set; }

        public List<Artifact>? Artifacts { get; set; }
    }
}