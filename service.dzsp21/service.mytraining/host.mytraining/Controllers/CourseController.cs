using component.common.model.Struct.MyTraining.ApiRoute;

using engine.mytraining.Interface;

using Microsoft.AspNetCore.Mvc;

using model.mytraining;

using System.Net;

using static component.helper.EnumHelper;

namespace host.mytraining.Controllers
{
    /// <summary>
    /// Courses
    /// </summary>
    [Route(CourseApiRoute.Route.Global)]
    public class CourseController : BaseController
    {
        #region Properties
        private readonly ICourseEngine _courseEngine;
        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="courseEngine"></param>
        public CourseController(ICourseEngine courseEngine)
        {
            _courseEngine = courseEngine;
        }

        #endregion

        /// <summary>
        /// GET Courses Filter data
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetCourseFilterResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(CourseApiRoute.Route.Filter, Name = CourseApiRoute.Name.Filter)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.CourseManagement, isView: 1)]
        public async Task<IActionResult> GetFilter()
        {
            return Ok(await _courseEngine.GetFilterAsync());
        }

        /// <summary>
        /// Get all courses
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetCourseResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(CourseApiRoute.Route.List, Name = CourseApiRoute.Name.List)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, new[] { (int)ModuleEnum.CourseManagement, (int)ModuleEnum.ScheduleManagement, (int)ModuleEnum.EmployeeRecord }, isView: 1)]
        public async Task<IActionResult> Get(GetCourseRequestModel model)
        {
            return Ok(await _courseEngine.GetAllAsync(model));
        }

        /// <summary>
        /// Get all providers by course id
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetCourseProviderResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(CourseApiRoute.Route.Providers, Name = CourseApiRoute.Name.Providers)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.CourseManagement, isView: 1)]
        public async Task<IActionResult> GetProviders(GetCourseProviderRequestModel model)
        {
            return Ok(await _courseEngine.GetAllProviderAsync(model));
        }

        /// <summary>
        /// GET Course data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ViewCourseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(CourseApiRoute.Route.Edit, Name = CourseApiRoute.Name.Edit)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.CourseManagement, isView: 1)]
        public async Task<IActionResult> GetById(string id)
        {
            return Ok(await _courseEngine.GetAsync(id));
        }

        /// <summary>
        /// Add course data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateCourseResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(CourseApiRoute.Route.Add, Name = CourseApiRoute.Name.Add)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.CourseManagement, isAdd: 1)]
        public async Task<IActionResult> Post([FromBody] AddUpdateCourseRequestModel model)
        {
            return Ok(await _courseEngine.AddAsync(model));
        }

        /// <summary>
        /// Update course data
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateCourseResponseModel), (int)HttpStatusCode.OK)]
        [HttpPut]
        [Route(CourseApiRoute.Route.Update, Name = CourseApiRoute.Name.Update)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.CourseManagement, isEdit: 1)]
        public async Task<IActionResult> Put([FromBody] AddUpdateCourseRequestModel model)
        {
            return Ok(await _courseEngine.UpdateAsync(model));
        }
    }
}
