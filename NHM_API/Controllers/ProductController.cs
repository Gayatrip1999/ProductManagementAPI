using BOL.Model;
using DAL.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using NHM_API.Responses;
using System.Net;

namespace NHM_API.Controllers
{
    
    [Route("Master")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private IConfiguration config;
        private readonly IProductRepository productRepository;
     
        RequestResponse res;
        public ProductController(IConfiguration _config, IProductRepository _productRepository)
        {
            res = new RequestResponse();
            this.productRepository = _productRepository;
            this.config = _config;
        }


        #region M_Product
        [Authorize]
        [HttpPost("Post_M_Product_Insert")]
        public async Task<IActionResult> Post_M_Product_Insert([FromForm] M_Product_Insert_Model M_Product_Insert_Model)
        {
            try
            {
                var result = await productRepository.M_Product_Insert(M_Product_Insert_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "ProductName Insert Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Already Present";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpPatch("Patch_M_Product_Update")]
        public async Task<IActionResult> Patch_M_Product_Update([FromForm] M_Product_Update_Model M_Product_Update_Model)
        {
            try
            {
                var result = await productRepository.M_Product_Update(M_Product_Update_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "ProductName Update Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Not Exists for Update";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpDelete("M_Product_Delete")]
        public async Task<IActionResult> M_Product_Delete([FromForm] M_Product_Delete_Model M_Product_Delete_Model)
        {
            try
            {
                var result = await productRepository.M_Product_Delete(M_Product_Delete_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Deleted Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Not Exists for Delete";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpGet("Get_M_Product_Select")]
        public async Task<IActionResult> Get_M_Product_Select(int M_ProductID, string? ProductName, int FromTop, int ToTop)
        {
            try
            {
                var result = await productRepository.M_Product_Select(M_ProductID, ProductName, FromTop, ToTop);
                if (result.Count() > 0)
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Successful";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }
        #endregion

        #region M_Item
        [Authorize]
        [HttpGet("Get_M_Item_Select")]
        public async Task<IActionResult> Get_M_Item_Select(int M_ItemID, int M_ProductID, int FromTop, int ToTop)
        {
            try
            {
                var result = await productRepository.M_Item_Select(M_ItemID, M_ProductID, FromTop, ToTop);
                if (result.Count() > 0)
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Successful";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }
        #endregion


    }
}
