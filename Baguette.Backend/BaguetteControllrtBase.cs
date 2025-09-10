using System.Security.Claims;
using Baguette.Backend.ActionResults;
using Microsoft.AspNetCore.Mvc;

namespace Baguette.Backend;

public class BaguetteControllerBase : ControllerBase
{
    protected Guid GetUserId() => Guid.Parse(Request.HttpContext.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Sid).Value);


    protected static BaguetteBackendResult BaguetteFindOk(object result = null)
        => new (result, BaguetteMessageLocalizeResource.FindSuccess);

    protected static BaguetteBackendResult BaguetteCreateOk(object result = null)
        => new (result, BaguetteMessageLocalizeResource.InsertSuccess);


    protected static BaguetteBackendResult BaguetteUpdateOk(object result = null)
        => new (result, BaguetteMessageLocalizeResource.UpdateSuccess);

    protected static BaguetteBackendResult BaguetteDeleteOk(object result = null)
        => new (result, BaguetteMessageLocalizeResource.DeleteSuccess);

}
