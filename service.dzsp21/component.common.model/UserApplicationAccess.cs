using System.Collections.Concurrent;
using System.Collections.Generic;

namespace component.common.model
{
    public class UserApplicationAccess
    {
        public static ConcurrentDictionary<string, List<ApplicationModel>> applicationModuleAccess;
        public UserApplicationAccess()
        {
            if (applicationModuleAccess == null)
                applicationModuleAccess = new ConcurrentDictionary<string, List<ApplicationModel>>();
        }
        public void Add(string employeeId, List<ApplicationModel> applicationModels)
        {
            Remove(employeeId);
            applicationModuleAccess.TryAdd(employeeId, applicationModels);
        }
        public void Remove(string employeeId)
        {
            if (applicationModuleAccess.ContainsKey(employeeId))
                applicationModuleAccess.Remove(employeeId, out List<ApplicationModel> removeValues);
        }
        public bool HasValue(string employeeId)
        {
            return applicationModuleAccess != null && applicationModuleAccess.Count > 0 && applicationModuleAccess.ContainsKey(employeeId);
        }
        public List<ApplicationModel> GetValue(string employeeId)
        {
            if (HasValue(employeeId))
                return applicationModuleAccess.GetValueOrDefault(employeeId);
            return null;
        }
    }
}
