using NewEvent.Models.Base;

namespace NewEvent.Models
{
    public class Worker : BaseEntity
    {
        public string Fullname { get; set; }

        public string ImageUrl { get; set; }

        public string Description { get; set; }

     
    }
}
