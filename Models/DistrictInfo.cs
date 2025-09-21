using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace DisInfo.Models
{
    public class District
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string DisName { get; set; }

        [Required]
        [Range(10000, 1000000)]
        public int TotalPopulation { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; }

        [Required]
        public bool IsCapital { get; set; }

        public IList<Thana> Thanas { get; set; }

        [NotMapped]
        public HttpPostedFileBase File { get; set; }

        public string ImageUrl { get; set; }
    }


    public class Thana
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string ThaName { get; set; }
        [Required]
        public string ThaLocation { get; set; }

        public District District { get; set; }
    }
}