using Microsoft.AspNetCore.Components.Routing;
using System.Security.Principal;

namespace MoogleERP.Components;

public class MoogMudNavItem
{
	public bool IsNavGroup { get; set; }
	public string NavRoute { get; set; }
	public NavLinkMatch	Match { get; set; }
	public string? Icon { get; set; }
	public bool IsExpanded { get; set; }
	public MudBlazor.Color IconColor { get; set; }
	public string NavLabel { get; set; }
	public int? NotifCount { get; set; }
	public List<MoogMudNavItem> ChildNavItems { get; set; }

	public MoogMudNavItem()
	{
		IsNavGroup = false;
		IconColor = MudBlazor.Color.Primary;
		Match = NavLinkMatch.Prefix;
		NavLabel = string.Empty;
		NavRoute = string.Empty;
		IsExpanded = false;
		ChildNavItems = [];
	}
}
