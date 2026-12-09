using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentRegistryApp
{
    public class StudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Student> GetAll()
        {
            var students = new List<Student>();
            const string query = "SELECT StudentId, FullName, Course, YearLevel FROM Students ORDER BY StudentId;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            StudentId = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            Course = reader.GetString(2),
                            YearLevel = reader.GetInt32(3)
                        });
                    }
                }
            }
            return students;
        }

        public bool Add(Student student)
        {
            const string query = "INSERT INTO Students (FullName, Course, YearLevel) VALUES (@FullName, @Course, @YearLevel);";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = student.FullName;
                cmd.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = student.Course;
                cmd.Parameters.Add("@YearLevel", SqlDbType.Int).Value = student.YearLevel;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool Update(Student student)
        {
            const string query = "UPDATE Students SET FullName = @FullName, Course = @Course, YearLevel = @YearLevel WHERE StudentId = @StudentId;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = student.FullName;
                cmd.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = student.Course;
                cmd.Parameters.Add("@YearLevel", SqlDbType.Int).Value = student.YearLevel;
                cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = student.StudentId;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool Delete(int studentId)
        {
            const string query = "DELETE FROM Students WHERE StudentId = @StudentId;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }
}