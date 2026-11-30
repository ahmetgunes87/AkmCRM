using AkmCRM.Application.Features.Permissions;
using AkmCRM.Domain.Constants;
using Xunit;

namespace AkmCRM.Application.Tests;

public class PermissionTests
{
    private static readonly HashSet<string> Template = ["Costs.Read", "Costs.Create"];

    [Fact]
    public void Overrides_add_to_and_remove_from_the_role_template() =>
        Assert.Equal(
            ["Costs.Read", "Users.Read"],
            PermissionService.Combine(Template, [("Users.Read", true), ("Costs.Create", false)]).Order()
        );

    [Fact]
    public void Diff_and_combine_are_inverse()
    {
        HashSet<string> desired = ["Costs.Read", "Users.Read", "Users.Update"];
        Assert.Equal(desired.Order(), PermissionService.Combine(Template, PermissionService.Diff(Template, desired)).Order());
        Assert.Empty(PermissionService.Diff(Template, Template));
    }

    [Fact]
    public void Catalog_claims_are_unique_and_defaults_exist()
    {
        Assert.Equal(PermissionCatalog.Claims.Count, PermissionCatalog.Claims.Distinct().Count());
        foreach (string role in PermissionCatalog.RoleSeed)
            Assert.All(PermissionCatalog.DefaultClaims(role), x => Assert.Contains(x, PermissionCatalog.Claims));
        Assert.Empty(PermissionCatalog.DefaultClaims(RoleNames.Admin));
    }

    [Fact]
    public void Every_operation_claim_constant_is_in_the_catalog()
    {
        var constants = typeof(PermissionCatalog).Assembly.GetTypes()
            .Where(t => t.Name.EndsWith("OperationClaims") && t.IsAbstract && t.IsSealed)
            .SelectMany(t => t.GetFields().Where(f => f.Name != "Section").Select(f => (string)f.GetRawConstantValue()!));
        Assert.Equal(PermissionCatalog.Claims.Order(), constants.Order());
    }

    /// <summary>OperationClaim kimlikleri sıradan üretilir; mevcut modüllerin yeri değişmemelidir.</summary>
    [Fact]
    public void Claim_ids_are_stable()
    {
        Assert.Equal("DashboardTotals.Read", PermissionCatalog.Claims[0]);
        Assert.Equal("AuditLogs.Read", PermissionCatalog.Claims[58]);
        Assert.Equal(PermissionCatalog.AddedClaims, PermissionCatalog.Claims.Skip(59));
    }
}
