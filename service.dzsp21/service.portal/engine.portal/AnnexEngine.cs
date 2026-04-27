using access.portal.Interface;

using component.common.model.Struct;
using component.exception;
using component.helper;

using engine.portal.Interface;

using model.portal;

using System.Threading.Tasks;

namespace engine.portal
{
    public class AnnexEngine : ValidationHelper, IAnnexEngine
    {
        #region Properties
        private readonly IAnnexData _annexData;
        #endregion

        public AnnexEngine(IAnnexData annexData)
        {
            _annexData = annexData;
        }
        public async Task<GetAnnexResponseModel> GetAllAsync(GetAnnexRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _annexData.GetAllAsync(model);
        }
    }
}
