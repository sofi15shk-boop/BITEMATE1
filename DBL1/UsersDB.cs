using Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBL
{
    public class UsersDB : BaseDB<Users>
    {
        protected override string GetTableName() => "users";
        protected override string GetPrimaryKeyName() => "userId";

        protected override async Task<Users> CreateModelAsync(object[] row)
        {
            Users user = new Users
            {
                UserId = int.Parse(row[0].ToString()),
                Name = row[1]?.ToString() ?? string.Empty,
                Email = row[2]?.ToString() ?? string.Empty,
                Password = row[3]?.ToString() ?? string.Empty,
                Role = row.Length > 4 && row[4] != null ? row[4].ToString() : Users.RegularUser
            };

            if (row.Length > 5 && row[5] != null) user.FriendCode = row[5].ToString();
            if (row.Length > 6 && row[6] != null) user.Preferences = row[6].ToString();
            if (row.Length > 7 && row[7] != null) user.DietaryRestrictions = row[7].ToString();
            if (row.Length > 8 && row[8] != null && row[8] != DBNull.Value)
                user.IsBlocked = Convert.ToBoolean(row[8]);

            return user;
        }

        public async Task<List<Users>> GetAllAsync()
        {
            return (List<Users>)await SelectAllAsync();
        }

        public async Task<Users> InsertGetObjAsync(Users user)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "name", user.Name ?? "" },
                { "email", user.Email ?? "" },
                { "password", user.Password ?? "" },
                { "role", string.IsNullOrEmpty(user.Role) ? Users.RegularUser : user.Role },
                { "friendCode", string.IsNullOrEmpty(user.FriendCode)
                        ? Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()
                        : user.FriendCode },
                { "preferences", user.Preferences ?? "" },
                { "dietaryRestrictions", user.DietaryRestrictions ?? "" },
                { "isBlocked", user.IsBlocked ? 1 : 0 }
            };
            return (Users)await base.InsertGetObjAsync(fillValues);
        }

        public async Task<int> UpdateAsync(Users user)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "name", user.Name ?? "" },
                { "email", user.Email ?? "" },
                { "password", user.Password ?? "" },
                { "role", user.Role ?? Users.RegularUser },
                { "friendCode", user.FriendCode ?? "" },
                { "preferences", user.Preferences ?? "" },
                { "dietaryRestrictions", user.DietaryRestrictions ?? "" },
                { "isBlocked", user.IsBlocked ? 1 : 0 }
            };

            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "userId", user.UserId }
            };

            return await base.UpdateAsync(fillValues, filterValues);
        }

        public async Task<Users> SelectByPkAsync(int id)
        {
            Dictionary<string, object> p = new Dictionary<string, object> { { "userId", id } };
            List<Users> list = (List<Users>)await SelectAllAsync(p);
            return list.Count == 1 ? list[0] : null;
        }

        public async Task<int> GetCountByTableAsync(string tableName)
        {
            int count = 0;
            string sql = $"SELECT COUNT(*) FROM {tableName}";
            MySqlCommand cmd = new MySqlCommand(sql, (MySqlConnection)conn);

            try
            {
                await conn.OpenAsync();
                count = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
            catch { }
            finally
            {
                await conn.CloseAsync();
            }

            return count;
        }
    }
}