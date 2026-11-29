using Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBL
{
    public class HouseholdsDB : BaseDB<Households>
    {
        protected override string GetTableName() => "HOUSEHOLDS";
        protected override string GetPrimaryKeyName() => "householdId";

        protected override async Task<Households> CreateModelAsync(object[] row)
        {
            Households h = new Households();
            h.HouseholdId = int.Parse(row[0].ToString());
            h.HouseholdName = row[1]?.ToString() ?? string.Empty;
            h.JoinCode = row[2]?.ToString() ?? string.Empty;
            h.AdminUserId = row.Length > 3 && row[3] != null && row[3] != DBNull.Value
                ? int.Parse(row[3].ToString())
                : 0;
            return h;
        }

        public async Task<List<Households>> GetAllAsync()
        {
            return (List<Households>)await SelectAllAsync();
        }

        public async Task<Households> InsertGetObjAsync(Households household)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "householdName", household.HouseholdName },
                { "joinCode", household.JoinCode },
                { "adminUserId", household.AdminUserId }
            };
            return (Households)await base.InsertGetObjAsync(fillValues);
        }

        public async Task<int> UpdateAsync(Households household)
        {
            Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "householdName", household.HouseholdName },
                { "joinCode", household.JoinCode },
                { "adminUserId", household.AdminUserId }
            };
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "householdId", household.HouseholdId.ToString() }
            };
            return await base.UpdateAsync(fillValues, filterValues);
        }

        public async Task<int> DeleteAsync(Households household)
        {
            Dictionary<string, object> filterValues = new Dictionary<string, object>
            {
                { "householdId", household.HouseholdId.ToString() }
            };
            return await base.DeleteAsync(filterValues);
        }

        public async Task<Households> SelectByPkAsync(int id)
        {
            Dictionary<string, object> p = new Dictionary<string, object>
            {
                { "householdId", id }
            };
            List<Households> list = (List<Households>)await SelectAllAsync(p);
            return list.Count == 1 ? list[0] : null;
        }
    }
}