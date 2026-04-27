using access.portal.Interface;

using component.common.model.Struct;
using component.exception;
using component.helper;

using engine.portal.Interface;

using model.portal;

using System.Threading.Tasks;

namespace engine.portal
{
    public class PLCEngine : ValidationHelper, IPLCEngine
    {
        #region Properties
        private readonly IPLCData _plcData;
        #endregion

        public PLCEngine(IPLCData plcData)
        {
            _plcData = plcData;
        }

        public async Task<GetPLCResponseModel> GetAllAsync(GetPLCRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _plcData.GetAllAsync(model);
        }
    }
}
