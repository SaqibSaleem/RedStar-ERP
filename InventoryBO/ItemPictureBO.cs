using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class ItemPictureBO
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string PictureSmallPath { get; set; }
        public string PictureLargePath { get; set; }
        public int Status { get; set; }
        public string sStatus { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string Name { get; set; }

        public string PictureSmallPathTwo { get; set; }
        public string PictureLargePathTwo { get; set; }

        public string PictureSmallPathThree { get; set; }
        public string PictureLargePathThree { get; set; }

        public string PictureSmallPathFour { get; set; }
        public string PictureLargePathFour { get; set; }

        public string PictureSmallPathFive { get; set; }
        public string PictureLargePathFive { get; set; }
    }
}