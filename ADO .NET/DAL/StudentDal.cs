using ADO_.NET.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;
using System.Data;

namespace ADO_.NET.DAL
{
    public class StudentDal
    {
        public readonly string _connectionstring;
        public StudentDal(IConfiguration configuration)
        {
           _connectionstring = configuration.GetConnectionString("conn");
        }
        public List<Student_Crud> GetAllUser()
        {
            List<Student_Crud> studlist = new List<Student_Crud>();
            using (SqlConnection con = new SqlConnection(_connectionstring))
            {
                SqlCommand cmd = new SqlCommand("GetAllUsers", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                Student_Crud student = new Student_Crud();
                    student.Id=Convert.ToInt32(dr["Id"]);
                    student.Name = dr["Name"].ToString();
                    student.Email = dr["Email"].ToString();
                    student.Mobile = dr["Mobile"].ToString();
                    student.Address = dr["Address"].ToString();
                    student.Gender = dr["Gender"].ToString();
                    studlist.Add(student);
                }
                return studlist;
            }
        }
        public Student_Crud GetbyId(int id)
        {
                    Student_Crud stud= new Student_Crud();
            //Student_Crud stud = null;
            using (SqlConnection con = new SqlConnection(_connectionstring))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Student_Crud WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    stud.Id = id;
                    //stud.Id = Convert.ToInt32(dr["Id"]);
                    stud.Name = Convert.ToString(dr["Name"]);
                    stud.Address = Convert.ToString(dr["Address"].ToString());
                    stud.Mobile = Convert.ToString(dr["Mobile"]);
                    stud.Gender = Convert.ToString(dr["Gender"]);
                }
            }
            return stud;
        }
        public void EditUser(Student_Crud stud)
        {
            using (SqlConnection con = new SqlConnection(_connectionstring))
            {
                SqlCommand cmd = new SqlCommand("EditUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", stud.Id);
                cmd.Parameters.AddWithValue("@Name", stud.Name);
                cmd.Parameters.AddWithValue("@Email", stud.Email);
                cmd.Parameters.AddWithValue("@Address", stud.Address);
                cmd.Parameters.AddWithValue("@Mob", stud.Mobile);
                cmd.Parameters.AddWithValue("@Gender", stud.Gender);
                con.Open();
                cmd.ExecuteNonQuery();

            }

        }
        public void DeleteUser(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionstring))
            {
                SqlCommand cmd = new SqlCommand("Delete from Student_Crud where Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void AddUser(Student_Crud stud)
        {
            using (SqlConnection con=new SqlConnection(_connectionstring))
            {
                SqlCommand cmd=new SqlCommand("ADDUSER", con);
                cmd.CommandType=CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", stud.Name);
                cmd.Parameters.AddWithValue("@Email", stud.Email);
                cmd.Parameters.AddWithValue("@Address", stud.Address);
                cmd.Parameters.AddWithValue("@Mobile", stud.Mobile);
                cmd.Parameters.AddWithValue("@Gender", stud.Gender);
                con.Open();
                cmd.ExecuteNonQuery();

            }
        }
    }
}
