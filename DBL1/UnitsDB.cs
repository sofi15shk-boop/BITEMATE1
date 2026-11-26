using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBL
{
        public class UnitsDB : BaseDB<Units>
        {
            protected override string GetTableName() => "UNITS";
            protected override string GetPrimaryKeyName() => "unitId";

            protected override async Task<Units> CreateModelAsync(object[] row)
            {
                Units u = new Units();
                u.UnitId = int.Parse(row[0].ToString());
                u.UnitName = row[1]?.ToString() ?? string.Empty;
                return u;
            }

            public async Task<List<Units>> GetAllAsync()
            {
                return (List<Units>)await SelectAllAsync();
            }

            public async Task<Units> InsertGetObjAsync(Units u)
            {
                Dictionary<string, object> fillValues = new Dictionary<string, object>
            {
                { "unitName", u.UnitName }
            };
                return (Units)await base.InsertGetObjAsync(fillValues);
            }
        }
    
}
