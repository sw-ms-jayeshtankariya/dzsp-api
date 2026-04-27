using component.common.model;

using Microsoft.AspNetCore.Mvc;

using System.Net;

namespace host.mytraining.Controllers
{

    [ProducesResponseType(typeof(UnauthorizeError), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ModelStateError), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(GenericError), (int)HttpStatusCode.InternalServerError)]
    [ProducesResponseType(typeof(NotFoundError), (int)HttpStatusCode.NotFound)]
    [ApiController]
    [ApiVersionNeutral]
    [CustomAuthorize]
    public class BaseController : ControllerBase
    {
    }

}
