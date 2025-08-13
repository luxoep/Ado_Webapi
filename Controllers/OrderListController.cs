using AppConfigurtaionServices_ADO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OrderDetailContent;
using Sql.MSSqlDemo;

namespace WebApiADO.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderListController : ControllerBase
{
    #region GetConnectionString
    private readonly AppConfigurtaionServices? _AppConfigurtaionServices;
    public readonly string? connectionString;
    public OrderListController(AppConfigurtaionServices appConfigurtaionServices)
    {
        _AppConfigurtaionServices = appConfigurtaionServices;
        connectionString = _AppConfigurtaionServices.Configuration.GetConnectionString("OrderList");
    }
    #endregion

    #region 添加order
    [HttpPost("AddNewOrder")]
    public async Task<int> AddNewOrder(OrderDetail orderDetail)
    {
        if (orderDetail.TaskeCode == null) return 0;

        string sql = $"INSERT INTO CompareOrderList VALUES ('{orderDetail.TaskeCode}','{orderDetail.TaskTypeID}','{orderDetail.GroupID}','{orderDetail.ProductTypeID}','{orderDetail.OrderByNumber}')";

        return await MSSqlDemo.ExecuteNonQueryAsync(sql, connectionString);
    }
    #endregion

    #region 获取order
    [HttpGet("GetOrders")]
    public async Task<IActionResult> GetOrders()
    {
        List<OrderDetail> getorder = new List<OrderDetail>();
        SqlDataReader sqlDataReader = await MSSqlDemo.GetSqlDataReaderAsync("SELECT * FROM CompareOrderList", connectionString);

        if (!sqlDataReader.HasRows) return NoContent();

        while (sqlDataReader.Read())
        {
            getorder.Add(new OrderDetail()
            {
                TaskeCode = sqlDataReader.GetString(0),
                TaskTypeID = sqlDataReader.GetInt32(1),
                GroupID = sqlDataReader.GetInt32(2),
                ProductTypeID = sqlDataReader.GetInt32(3),
                OrderByNumber = sqlDataReader.GetString(4)
            });
        }
        sqlDataReader.Close();
        return Ok(getorder);
    }
    #endregion

    #region 删除order
    [HttpDelete("DelOrder")]
    public async Task<IActionResult> DelOrder(string taskcode)
    {
        if (taskcode == "") return BadRequest(new { error = "Delete Order Erroe" });

        int ret = await MSSqlDemo.ExecuteNonQueryAsync($"DELETE FROM CompareOrderList WHERE TaskeCode='{taskcode}'", connectionString);

        return Ok(ret);
    }
    #endregion

    #region 编辑order
    [HttpGet("GetOneOrder")]
    public async Task<IActionResult> GetOneOrder(string taskcode)
    {
        List<OrderDetail> getorder = new List<OrderDetail>();
        SqlDataReader sqlDataReader = await MSSqlDemo.GetSqlDataReaderAsync($"SELECT * FROM CompareOrderList where taskeCode='{taskcode}'", connectionString);

        if (!sqlDataReader.HasRows) return NoContent();

        while (sqlDataReader.Read())
        {
            getorder.Add(new OrderDetail()
            {
                TaskeCode = sqlDataReader.GetString(0),
                TaskTypeID = sqlDataReader.GetInt32(1),
                GroupID = sqlDataReader.GetInt32(2),
                ProductTypeID = sqlDataReader.GetInt32(3),
                OrderByNumber = sqlDataReader.GetString(4)
            });
        }
        sqlDataReader.Close();
        return Ok(getorder);
    }
    [HttpPut("UpdateOrder")]
    public async Task<IActionResult> UpdateOrder([FromBody] OrderDetail orderDetail)
    {
        if (orderDetail.TaskeCode == "") return BadRequest(new { error = "Delete Order Erroe" });
        string sql = @"
                UPDATE CompareOrderList 
                SET TaskTypeID = @TaskTypeID, 
                    GroupID = @GroupID, 
                    ProductTypeID = @ProductTypeID, 
                    OrderByNumber = @OrderByNumber 
                WHERE TaskeCode = @TaskeCode";
        // UPDATE CompareOrderList SET TaskeCode =, TaskTypeID =, GroupID =, ProductTypeID =, OrderByNumber =
        List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@TaskTypeID", orderDetail.TaskTypeID),
            new SqlParameter("@GroupID", orderDetail.GroupID),
            new SqlParameter("@ProductTypeID", orderDetail.ProductTypeID),
            new SqlParameter("@OrderByNumber", orderDetail.OrderByNumber),
            new SqlParameter("@TaskeCode", orderDetail.TaskeCode)
        };

        int ret = await MSSqlDemo.ExecuteNonQueryAsync(sql, connectionString, parameters);

        return Ok(ret);
    }
    #endregion

}
