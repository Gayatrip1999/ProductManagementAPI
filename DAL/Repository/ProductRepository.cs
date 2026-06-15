using BOL.Model;
using DAL.Context;
using DAL.Repository.Interface;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly DapperContext context;
        public ProductRepository(DapperContext _context)
        {
            this.context = _context;
        }

        #region M_Product

        public async Task<List<ResponsesCode_Validation>> M_Product_Insert(M_Product_Insert_Model M_Product_Insert_Model)
        {
            var sp = "M_Product_Insert";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, M_Product_Insert_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> M_Product_Update(M_Product_Update_Model M_Product_Update_Model)
        {
            var sp = "M_Product_Update";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, M_Product_Update_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> M_Product_Delete(M_Product_Delete_Model M_Product_Delete_Model)
        {
            var sp = "M_Product_Delete";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, M_Product_Delete_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<M_Product_Select_Model>> M_Product_Select(int M_ProductID, string? ProductName, int FromTop, int ToTop)
        {
            var SP = "M_Product_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<M_Product_Select_Model>(SP,
                    new
                    {
                        M_ProductID = M_ProductID,
                        ProductName = ProductName,
                        FromTop = FromTop,
                        ToTop = ToTop

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }

        #endregion

        #region M_Item
        public async Task<List<M_Item_Select_Model>> M_Item_Select(int M_ItemID, int M_ProductID, int FromTop, int ToTop)
        {
            var SP = "M_Item_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<M_Item_Select_Model>(SP,
                    new
                    {
                        M_ItemID = M_ItemID,
                        M_ProductID = M_ProductID,
                        FromTop = FromTop,
                        ToTop = ToTop

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }
        #endregion


    }
}
