using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Utils
{
    public class Constants
    {
        public static  string NAME_IS_INVLIED_ERROR = "Name is INVALID";
        public static string USER_IS_ADDED_SUCCESSFULLY = "User Is Added";
        public static string USER_IS_ADDED_FAILED = "User CAN'T ADDED";
        public static string GetAll => "SELECT * FROM [Users] (NOLOCK)";

        public static string GetById => "SELECT * FROM [Users] (NOLOCK) WHERE [Id] = @id";

        public static string AddNew =>
            @"INSERT INTO [Users] ([UserName], [PhoneNumber],[ProfileId],[Email],[Password], [IsActive], [CreatedBy], [CreatedAt]) 
            VALUES (@UserName, @PhoneNumber, @ProfileId, @Email, @Password, @IsActive, @CreatedBy, @CreatedAt)";

    }
}
