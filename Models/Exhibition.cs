using System.ComponentModel.DataAnnotations;

namespace AboriginalArtGalleryAPI.Models
{
    public class Exhibition
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Location { get; set; }

        public DateTime ExhibitionDate { get; set; }
    }
}