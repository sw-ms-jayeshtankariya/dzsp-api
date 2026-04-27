using access.mytraining.Interface;

using AutoMapper;

using component.common.model.Struct;
using component.exception;
using component.helper;

using engine.mytraining.Interface;

using model.mytraining;

using System.Threading.Tasks;

using ValueList_Fields = component.common.model.Struct.MyTraining.Database.ValueList.Fields;

namespace engine.portal
{
    public class ValueListEngine : ValidationHelper, IValueListEngine
    {
        #region Properties
        private readonly IValueListData _valueListData;
        private readonly IMapper _mapper;
        #endregion

        public ValueListEngine(IValueListData valueListData, IMapper mapper)
        {
            _valueListData = valueListData;
            _mapper = mapper;
        }
        public async Task<GetValueListResponseModel> GetAllByListNameAsync(string listName)
        {
            _validateRequiredField(ValueList_Fields.LIST_NAME, listName);

            var lstValueList = await _valueListData.GetAllByListNameAsync(listName);
            if (lstValueList == null || lstValueList.Count == 0)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, CommonException.NO_RECORD_FOUND);

            return new GetValueListResponseModel()
            {
                Data = lstValueList,
                TotalRecords = lstValueList.Count
            };
        }

        public async Task<GetValueListResponseModel> GetAllAsync(GetValueListRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _valueListData.GetAllAsync(model);
        }
    }
}
