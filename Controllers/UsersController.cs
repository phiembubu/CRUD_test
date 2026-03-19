using Demo_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;

namespace Demo_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        
        public readonly string _connection= "Data Source=admin;Initial Catalog=internDemo;Integrated Security=True;Trust Server Certificate=True";

        [HttpGet]
        public IActionResult GetAll()
        {
            var users = new List<User>();
            using (SqlConnection conn = new SqlConnection(_connection))
            {
                conn.Open();
                var cmd = new SqlCommand("Select * from [dbo].[User]", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read()) {
                    users.Add(new User
                    {
                        Id = (int)reader["ID"],
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString()
                    });
                }
            }
                return Ok(users);
        }


        [HttpPost]
        public IActionResult Creat(User user)
        {
            using (SqlConnection conn = new SqlConnection(_connection))
            {
                conn.Open();
                var cmd = new SqlCommand("Insert Into [dbo].[User](Name,Email) Values(@Name,@Email)", conn);
               
                cmd.Parameters.AddWithValue("@Name", user.Name);
                cmd.Parameters.AddWithValue("@Email", user.Email);

                cmd.ExecuteNonQuery();
            }



            return Ok();
        }
    }
}
