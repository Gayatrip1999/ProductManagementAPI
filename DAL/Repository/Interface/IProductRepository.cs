using BOL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Interface
{
    public interface IProductRepository
    {

        #region M_Product
        Task<List<ResponsesCode_Validation>> M_Product_Insert(M_Product_Insert_Model M_Product_Insert_Model);

        Task<List<ResponsesCode_Validation>> M_Product_Update(M_Product_Update_Model M_Product_Update_Model);

        Task<List<ResponsesCode_Validation>> M_Product_Delete(M_Product_Delete_Model M_Product_Delete_Model);

        Task<List<M_Product_Select_Model>> M_Product_Select(int M_ProductID, string? ProductName, int FromTop, int ToTop);
        #endregion

        #region M_Item
        Task<List<M_Item_Select_Model>> M_Item_Select(int M_ItemID, int M_ProductID, int FromTop, int ToTop);
        #endregion

    }
}
