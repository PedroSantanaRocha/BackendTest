using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendTest.Model
{
    [Table("bike")]
    [Index(nameof(License), IsUnique = true)]
    public class Bike
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("license")]
        public string License { get; set; }

        [Column("model")]
        public string Model { get; set; } 
        
        [Column("year")]
        public int Year { get; set; }

        public Bike(int id, string license, string model, int year)
        {
            Id = id;
            License = license;
            Model = model;
            Year = year;
        }
    }
}
