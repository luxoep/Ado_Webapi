using System.ComponentModel.DataAnnotations;

namespace OrderDetailContent
{
    public class OrderDetail
    {
        [Key]
        public string? TaskeCode { get; set; }
        public int TaskTypeID { get; set; }
        public int GroupID { get; set; }
        public int ProductTypeID { get; set; }
        public string? OrderByNumber { get; set; }
    }
}