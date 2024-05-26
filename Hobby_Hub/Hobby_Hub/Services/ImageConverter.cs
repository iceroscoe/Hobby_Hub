using System;
using System.Drawing;
using System.IO;
using Npgsql;

namespace Hobby_Hub.Services
{
    public static class ImageConverter
    {
        public static byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }

        public static Image ByteArrayToImage(byte[] byteArray)
        {
            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }

/*
        public static void SaveImageToDatabase(int profileId, Image image)
        {
            byte[] imageData = ImageToByteArray(image);

            string connectionString = "Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;";
            string query = "UPDATE userprofile SET image = @Image WHERE profileid = @ProfileId";

            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ProfileId", profileId);
                    cmd.Parameters.AddWithValue("@Image", imageData);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static Image GetImageFromDatabase(int profileId)
        {
            byte[] imageData = null;

            string connectionString = "Server=93.185.159.1;Port=5432;Database=hobbyhubdb;User Id=postgres;Password=gjRLqyoGsQYr;";
            string query = "SELECT image FROM userprofile WHERE profileid = @ProfileId";

            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ProfileId", profileId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            imageData = reader["image"] as byte[];
                        }
                    }
                }
            }

            if (imageData != null)
            {
                return ByteArrayToImage(imageData);
            }

            return null;
        }*/
    }
}
