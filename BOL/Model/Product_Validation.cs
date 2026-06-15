using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BOL.Model
{
    public class Product_Validation
    {

    }

    #region M_Product
    public class M_Product_Insert_Model
    {
        [Required(ErrorMessage = "The ProductName field is required")]
        public string? ProductName { get; set; }
        [Required(ErrorMessage = "The CreatedBy field is required")]
        public string? CreatedBy { get; set; }
        [Required(ErrorMessage = "The ModifiedBy field is required")]
        public string? ModifiedBy { get; set; }
    }

    public class M_Product_Update_Model
    {
        [Required(ErrorMessage = "The M_ProductID field is required")]
        public int M_ProductID { get; set; }
        [Required(ErrorMessage = "The ProductName field is required")]
        public string? ProductName { get; set; }
        [Required(ErrorMessage = "The CreatedBy field is required")]
        public string? CreatedBy { get; set; }
        [Required(ErrorMessage = "The ModifiedBy field is required")]
        public string? ModifiedBy { get; set; }
    }

    public class M_Product_Delete_Model
    {
        [Required(ErrorMessage = "The M_ProductID field is required")]
        public int? M_ProductID { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_Product_Select_Model
    {
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
    #endregion

    #region M_Item
    public class M_Item_Select_Model
    {
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_ItemID { get; set; }
        public int M_ProductID { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
    }
    #endregion


}
