using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneOf;

namespace ProjectWork.Server.Controllers;

/// <summary>
/// Base class of every API controller. Route convention (openspec capability "api-routing",
/// guarded by RouteCatalogTests):
/// <list type="bullet">
/// <item>All routes live under <c>api/v1/</c>; controllers do not declare their own [Route].</item>
/// <item>Each action declares its full template literally, in lowercase kebab-case with plural
/// resource names (e.g. <c>repetitive-patterns/{id:int}/rows</c>). No [action]/[controller] tokens
/// and no verbs that duplicate the HTTP method.</item>
/// <item>An <c>{id}</c> directly follows the resource it identifies; children are created/listed under
/// their parent and otherwise addressed by their own id (one nesting level at most).</item>
/// <item>Command data is bound from the JSON body ([FromBody] command); the action then overwrites the
/// command's id property with the route id. Because ValidationActionFilter runs before that assignment,
/// validators must not declare rules on route-id properties.</item>
/// <item>Handler results are always returned through <see cref="Match{T0, T1}(OneOf{T0, T1}, Func{T0, ActionResult})"/>
/// so that not-found/invalid/unauthorized outcomes map to 404/400/401 instead of 200.</item>
/// </list>
/// </summary>
[Produces("application/json")]
[Route("api/v1/")]
[ApiController]
public abstract class OneOfController : ControllerBase
{
	protected ActionResult Match<T0>(OneOf<T0> result, Func<T0, ActionResult> onSuccess)
	{
		return result.Match(
			onSuccess
		);
	}

	protected ActionResult Match<T0, T1>(OneOf<T0, T1> result, Func<T0, ActionResult> onSuccess)
	{
		return result.Match(
			onSuccess,
			CommonResult<T1>
		);
	}

	protected ActionResult Match<T0, T1, T2>(OneOf<T0, T1, T2> result, Func<T0, ActionResult> onSuccess)
	{
		return result.Match(
			onSuccess,
			CommonResult<T1>,
			CommonResult<T2>
		);
	}

	protected ActionResult Match<T0, T1, T2, T3>(OneOf<T0, T1, T2, T3> result, Func<T0, ActionResult> onSuccess)
	{
		return result.Match(
			onSuccess,
			CommonResult<T1>,
			CommonResult<T2>,
			CommonResult<T3>
		);
	}

	protected ActionResult Match<T0, T1, T2, T3, T4>(OneOf<T0, T1, T2, T3, T4> result, Func<T0, ActionResult> onSuccess)
	{
		return result.Match(
			onSuccess,
			CommonResult<T1>,
			CommonResult<T2>,
			CommonResult<T3>,
			CommonResult<T4>
		);
	}

	protected ActionResult Match<T0, T1, T2, T3, T4, T5>(OneOf<T0, T1, T2, T3, T4, T5> result, Func<T0, ActionResult> onSuccess)
	{
		return result.Match(
			onSuccess,
			CommonResult<T1>,
			CommonResult<T2>,
			CommonResult<T3>,
			CommonResult<T4>,
			CommonResult<T5>
		);
	}

	protected ActionResult Match<T0, T1, T2, T3, T4, T5, T6>(OneOf<T0, T1, T2, T3, T4, T5, T6> result, Func<T0, ActionResult> onSuccess)
	{
		return result.Match(
			onSuccess,
			CommonResult<T1>,
			CommonResult<T2>,
			CommonResult<T3>,
			CommonResult<T4>,
			CommonResult<T5>,
			CommonResult<T6>
		);
	}

	protected ActionResult Match<T0>(OneOf<T0> result)
	{
		return result.Match(CommonResult<T0>);
	}

	protected ActionResult Match<T0, T1>(OneOf<T0, T1> result)
	{
		return result.Match(
			CommonResult<T0>,
			CommonResult<T1>
		);
	}

	protected ActionResult Match<T0, T1, T2>(OneOf<T0, T1, T2> result)
	{
		return result.Match(
			CommonResult<T0>,
			CommonResult<T1>,
			CommonResult<T2>
		);
	}

	protected ActionResult Match<T0, T1, T2, T3>(OneOf<T0, T1, T2, T3> result)
	{
		return result.Match(
			CommonResult<T0>,
			CommonResult<T1>,
			CommonResult<T2>,
			CommonResult<T3>
		);
	}

	protected ActionResult Match<T0, T1, T2, T3, T4>(OneOf<T0, T1, T2, T3, T4> result)
	{
		return result.Match(
			CommonResult<T0>,
			CommonResult<T1>,
			CommonResult<T2>,
			CommonResult<T3>,
			CommonResult<T4>
		);
	}

	protected ActionResult Match<T0, T1, T2, T3, T4, T5>(OneOf<T0, T1, T2, T3, T4, T5> result)
	{
		return result.Match(
			CommonResult<T0>,
			CommonResult<T1>,
			CommonResult<T2>,
			CommonResult<T3>,
			CommonResult<T4>,
			CommonResult<T5>
		);
	}

	private ActionResult CommonResult<T1>(T1? x)
	{
		return x switch
		{
			Core.Common.Results.InvalidResult i => BadRequest(i.Failures),
			Core.Common.Results.UnauthorizedResult u => Unauthorized(u.Message),
			Core.Common.Results.NotFoundResult n => NotFound(n.Message),
			Core.Common.Results.ForbiddenResult _ => Forbid(),
			_ => Problem(x?.ToString())
		};
	}
}
