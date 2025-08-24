using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SocialMediaNetwork.Models
{
    public class Dal
    {
        public Response Registration(Registration registration, SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("INSERT INTO Registration(Name,Email,Password,PhoneNo,IsActive,IsApproved,UserType) Values('"+registration.Name+ "','"+registration.Email+ "','"+registration.Password+ "','"+registration.PhoneNo+ "',1,0,'"+registration.UserType+"')",connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Registration successful";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Registration Failed";
            }
            return response;
        }

        public Response RegistrationList(Registration registration,SqlConnection connection)
        {
            Response response= new Response();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * From Registration WHERE IsActive = 1 AND IsApproved= 1 AND UserType ='" + registration.UserType + "'", connection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            List<Registration> lstRegistration =new List<Registration>();
            if(dt.Rows.Count > 0)
            {
                for(int i=0; i<dt.Rows.Count; i++)
                {
                    Registration reg = new Registration();
                    reg.Id = Convert.ToInt32(dt.Rows[i]["Id"]);
                    reg.Name = Convert.ToString(dt.Rows[i]["Name"]);
                    reg.Email = Convert.ToString(dt.Rows[i]["Email"]);
                    reg.Password = Convert.ToString(dt.Rows[i]["Password"]);
                    reg.PhoneNo = Convert.ToString(dt.Rows[i]["PhoneNo"]);
                    reg.IsActive = Convert.ToInt32(dt.Rows[i]["IsActive"]);
                    reg.IsApproved = Convert.ToInt32(dt.Rows[i]["IsApproved"]);
                    reg.UserType = Convert.ToString(dt.Rows[i]["UserType"]);

                    lstRegistration.Add(reg);
                }
                response.StatusCode = 200;
                response.StatusMessage = "Registration Data found";
                response.listRegistration = lstRegistration;
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = " No registration data found";
                response.Registration = null;

            }
            return response;

        }

        public Response Login(MyLoginRequest login,SqlConnection connection)
        {
            SqlDataAdapter da = new SqlDataAdapter("Select * From Registration WHERE Email = '" + login.Email.Trim() + "' AND Password = '" + login.Password.Trim() + "' " , connection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            Response response = new Response();
           
            if (dt.Rows.Count > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Login Successful";

                Registration reg = new Registration();
                reg.Id = Convert.ToInt32(dt.Rows[0]["Id"]);
                reg.Name = Convert.ToString(dt.Rows[0]["Name"]);
                reg.Email = Convert.ToString(dt.Rows[0]["Email"]);
                reg.UserType = Convert.ToString(dt.Rows[0]["UserType"]);
                response.Registration = reg;
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Login failed";
                response.Registration = null;

            }
            return response;
        }
        
        public Response UserApproval (Registration registration,SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("UPADTE Registration SET IsApproved = 1 Where Id='" + registration.Id + "' AND IsActive = 1", connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if(i> 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "User approved";
            }
            else
            {
                response.StatusCode = 200;
                response.StatusMessage = "User approvel failed";
            }
            return response;
        }

        public Response AddNews([FromBody]News news,SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("INSERT INTO News(Title,Content,Email,IsActive,CreatedOn) Values('"+news.Title+ "','"+news.Content+"','"+news.Email ?? "system@admin.com" + "',1,GETDATE())", connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0) 
            { 
                response.StatusCode = 200;
                response.StatusMessage = "News created";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "News creation failed";
            }
                return response;
        }

        public Response NewsList(SqlConnection connection)
        {
            Response response= new Response();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * From News WHERE IsActive = 1",connection);
            DataTable dt =new DataTable();
            da.Fill(dt);
            List<News> lstNews = new List<News>();

            if (dt.Rows.Count > 0)
            {
                for(int i = 0; i < dt.Rows.Count; i++)
                {
                    News news = new News();
                    news.Id = Convert.ToInt32(dt.Rows[i]["Id"]);
                    news.Title = Convert.ToString(dt.Rows[i]["Title"]);
                    news.Content = Convert.ToString(dt.Rows[i]["Content"]);
                    news.Email = Convert.ToString(dt.Rows[i]["Email"]);
                    news.IsActive = Convert.ToInt32(dt.Rows[i]["IsActive"]);
                    news.CreatedOn = Convert.ToString(dt.Rows[i]["CreatedOn"]);
                    lstNews.Add(news);
                }
                if (lstNews.Count > 0) 
                {
                    response.StatusCode = 200;
                    response.StatusMessage = "News Data found";
                    response.listNews = lstNews;
                }
                else
                {
                    response.StatusCode = 100;
                    response.StatusMessage = " No News data found";
                    response.listNews = null;
                }
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = " No News data found";
                response.listNews = null;
            }
            return response;
        }

        public Response AddArticle(Article article, SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand(
                                    "INSERT INTO Article (Title, Content, Email, Image, IsActive, IsApproved) " +
                                    "VALUES (@Title, @Content, @Email, @Image, 1, 0)", connection);

            cmd.Parameters.AddWithValue("@Title", article.Title);
            cmd.Parameters.AddWithValue("@Content", article.Content);
            cmd.Parameters.AddWithValue("@Email", article.Email);
            cmd.Parameters.AddWithValue("@Image", article.Image ?? "");

            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();

            if (i > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Article added successfully";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Failed to add article";
            }
            return response;
        }


        public Response ArticleList(ArticleRequest request, SqlConnection connection)
        {
            Response response = new Response();
            SqlDataAdapter da;

            if (request.Type == "User" && !string.IsNullOrEmpty(request.Email))
            {
                da = new SqlDataAdapter("SELECT * FROM Article WHERE Email=@Email AND IsActive=1", connection);
                da.SelectCommand.Parameters.AddWithValue("@Email", request.Email);
            }
            else // Page articles
            {
                da = new SqlDataAdapter("SELECT * FROM Article WHERE Type='Page' AND IsActive=1", connection);
            }

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<Article> lstArticle = new List<Article>();
            foreach (DataRow row in dt.Rows)
            {
                lstArticle.Add(new Article
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Title = Convert.ToString(row["Title"]),
                    Content = Convert.ToString(row["Content"]),
                    Email = Convert.ToString(row["Email"]),
                    Image = Convert.ToString(row["Image"] ?? ""),
                    IsActive = Convert.ToInt32(row["IsActive"]),
                    IsApproved = Convert.ToInt32(row["IsApproved"]),
                    Type = Convert.ToString(row["Type"] ?? "Page")
                });
            }

            response.StatusCode = lstArticle.Count > 0 ? 200 : 100;
            response.StatusMessage = lstArticle.Count > 0 ? "Article Data found" : "No Article data found";
            response.listArticle = lstArticle;

            return response;
        }

        public Response StaffRegistration(Registration staff, SqlConnection connection)
        {
            Response response = new Response();
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Staff(Name,Email,Password,PhoneNo,IsActive,IsApproved,UserType) " +
                    "VALUES (@Name,@Email,@Password,@PhoneNo,1,1,'STAFF')", connection);

                cmd.Parameters.AddWithValue("@Name", staff.Name);
                cmd.Parameters.AddWithValue("@Email", staff.Email);
                cmd.Parameters.AddWithValue("@Password", staff.Password);
                cmd.Parameters.AddWithValue("@PhoneNo", staff.PhoneNo);

                connection.Open();
                int i = cmd.ExecuteNonQuery();
                connection.Close();

                response.StatusCode = i > 0 ? 200 : 100;
                response.StatusMessage = i > 0 ? "Staff registered successfully" : "Staff registration failed";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.StatusMessage = ex.Message;
            }
            return response;
        }

        public Response StaffList(SqlConnection connection)
        {
            Response response = new Response();
            List<Registration> listStaff = new List<Registration>();

            try
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Staff WHERE UserType='STAFF' AND IsActive=1", connection);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    listStaff.Add(new Registration
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Password = reader["Password"].ToString(),
                        PhoneNo = reader["PhoneNo"].ToString(),
                        IsActive = Convert.ToInt32(reader["IsActive"]),
                        IsApproved = Convert.ToInt32(reader["IsApproved"]),
                        UserType = reader["UserType"].ToString()
                    });
                }
                connection.Close();

                response.StatusCode = 200;
                response.StatusMessage = "Staff list fetched successfully";
                response.listRegistration = listStaff;
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.StatusMessage = ex.Message;
            }

            return response;
        }

        public Response ArticleApproval(Article article, SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand(
                "UPDATE Article SET IsApproved = 1 WHERE Id=@Id AND IsActive=1", connection);
            cmd.Parameters.AddWithValue("@Id", article.Id);

            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();

            response.StatusCode = i > 0 ? 200 : 100;
            response.StatusMessage = i > 0 ? "Article approved successfully" : "Article approval failed";
            return response;
        }

        public Response DeleteStaff(Staff staff, SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("Delete From  Staff Where Id = '"+ staff.Id + "' AND IsActive = 1)", connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = " Staff deleted successfully";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = " Staff Deletion failed";
            }
            return response;
        }

        public Response AddEvent(Events events, SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("INSERT INTO Events(Title,Content,Email,IsActive,CreatedOn) Values('" + events.Title + "','" + events.Content + "','" + events.Email + "',1,GETDATE())", connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Event created";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Event creation failed";
            }
            return response;
        }

        public Response EventsList(SqlConnection connection)
        {
            Response response = new Response();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * From Events WHERE  IsActive = 1", connection);

            DataTable dt = new DataTable();
            da.Fill(dt);
            List<Events> lstEvents = new List<Events>();

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Events event_ = new Events();
                    event_.Title = Convert.ToString(dt.Rows[i]["Title"]);
                    event_.Content = Convert.ToString(dt.Rows[i]["Content"]);
                    event_.Email = Convert.ToString(dt.Rows[i]["Email"]);
                    event_.IsActive = Convert.ToInt32(dt.Rows[i]["IsActive"]);
                    event_.CreatedOn = Convert.ToString(dt.Rows[i]["CreatedOn"]);
                    lstEvents.Add(event_);
                }
                if (lstEvents.Count > 0)
                {
                    response.StatusCode = 200;
                    response.StatusMessage = "Event Data found";
                    response.listEvents = lstEvents;

                }
                else
                {
                    response.StatusCode = 100;
                    response.StatusMessage = " No Event data found";
                    response.listEvents = null;
                }
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = " No Event data found";
                response.listEvents = null;
            }
            return response;
        }

    }
}
