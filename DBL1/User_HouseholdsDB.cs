using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBL
{
    public class User_HouseholdsDB : BaseDB<User_Households>
    {
        protected override string GetTableName() => "USER_HOUSEHOLDS";
        protected override string GetPrimaryKeyName() => "userId";

        protected override async Task<User_Households> CreateModelAsync(object[] row)
        {
            User_Households uh = new User_Households();
            uh.UserId = int.Parse(row[0].ToString());
            uh.HouseholdId = int.Parse(row[1].ToString());
            uh.JoinedAt = DateTime.Parse(row[2].ToString());
            return uh;
        }

        public async Task<List<User_Households>> GetAllAsync()
        {
            return (List<User_Households>)await SelectAllAsync();
        }

        public async Task<User_Households> InsertGetObjAsync(User_Households uh)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "userId", uh.UserId },
                { "householdId", uh.HouseholdId },
                { "joinedAt", uh.JoinedAt }
            };
            return (User_Households)await base.InsertGetObjAsync(fillValues);
        }

        public async Task<int> UpdateAsync(User_Households uh)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "userId", uh.UserId },
                { "householdId", uh.HouseholdId },
                { "joinedAt", uh.JoinedAt }
            };
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "userId", uh.UserId.ToString() },
                { "householdId", uh.HouseholdId.ToString() }
            };
            return await base.UpdateAsync(fillValues, filterValues);
        }

        public async Task<int> DeleteAsync(User_Households uh)
        {
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "userId", uh.UserId.ToString() },
                { "householdId", uh.HouseholdId.ToString() }
            };
            return await base.DeleteAsync(filterValues);
        }

        public async Task<User_Households> SelectByPkAsync(int userId, int householdId)
        {
            Dictionary<string, object> p = new Dictionary<string, object>
    {
        { "userId", userId },
        { "householdId", householdId }
    };
            List<User_Households> list = (List<User_Households>)await SelectAllAsync(p);
            return list.Count == 1 ? list[0] : null;
        }

        public async Task<User_Households> GetByUserIdAsync(int userId)
        {
            Dictionary<string, object> p = new Dictionary<string, object> { { "userId", userId } };
            List<User_Households> list = (List<User_Households>)await SelectAllAsync(p);
            return list.Count > 0 ? list[0] : null;
        }
    }
}
