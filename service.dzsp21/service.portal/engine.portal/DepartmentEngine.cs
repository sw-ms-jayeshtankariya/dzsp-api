using access.portal.Interface;

using component.common.model.Struct;
using component.exception;
using component.helper;

using engine.portal.Interface;

using model.portal;

using System.Threading.Tasks;

namespace engine.portal
{
    public class DepartmentEngine : ValidationHelper, IDepartmentEngine
    {
        #region Properties
        private readonly IDepartmentData _departmentData;
        #endregion

        public DepartmentEngine(IDepartmentData departmentData)
        {
            _departmentData = departmentData;
        }

        public async Task<GetDepartmentResponseModel> GetAllAsync(GetDepartmentRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _departmentData.GetAllAsync(model);
        }
    }
}
