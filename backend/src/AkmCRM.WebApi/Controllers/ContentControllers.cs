using AkmCRM.Application.Features.Announcements;
using AkmCRM.Application.Features.AuditLogs;
using AkmCRM.Application.Features.CollectionDatas;
using AkmCRM.Application.Features.Dashboard;
using AkmCRM.Application.Features.EmployeesOfTheMonth;
using AkmCRM.Application.Features.Files;
using AkmCRM.Application.Features.Municipalities;
using AkmCRM.Application.Features.Products;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace AkmCRM.WebApi.Controllers;

[Route("api/dashboard")]
public class DashboardController : BaseController
{
    [HttpGet]
    public Task<IActionResult> Get() => Ok(new GetDashboardQuery());
}

[Route("api/announcements")]
public class AnnouncementsController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList([FromQuery] GetAnnouncementsQuery query) => Ok(query);

    [HttpGet("{id:int}")]
    public Task<IActionResult> Get(int id) => Ok(new GetAnnouncementByIdQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create([FromForm] SaveAnnouncementCommand command)
    {
        command.Id = 0;
        return Ok(command);
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, [FromForm] SaveAnnouncementCommand command)
    {
        command.Id = id;
        return Ok(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteAnnouncementCommand { Id = id });

    /// <summary>Seçilen kayıtları toplu aktif/pasif yapar; değişen kayıt sayısını döner.</summary>
    [HttpPut("status")]
    public Task<IActionResult> SetStatus(SetAnnouncementsStatusCommand command) => Ok(command);
}

[Route("api/employees-of-the-month")]
public class EmployeesOfTheMonthController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList([FromQuery] GetEmployeesOfTheMonthQuery query) => Ok(query);

    [HttpPost]
    public Task<IActionResult> Create([FromForm] CreateEmployeeOfTheMonthCommand command) => Ok(command);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, [FromForm] UpdateEmployeeOfTheMonthCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteEmployeeOfTheMonthCommand { Id = id });
}

[Route("api/collection-datas")]
public class CollectionDatasController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList([FromQuery] GetCollectionDatasQuery query) => Ok(query);

    [HttpPost]
    public Task<IActionResult> Create([FromForm] CreateCollectionDataCommand command) => Ok(command);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, [FromForm] UpdateCollectionDataCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteCollectionDataCommand { Id = id });
}

[Route("api/products")]
public class ProductsController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList() => Ok(new GetProductsQuery());

    [HttpGet("active")]
    public Task<IActionResult> Active() => Ok(new GetActiveProductsQuery());

    [HttpPost]
    public Task<IActionResult> Create(CreateProductCommand command) => Ok(command);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, UpdateProductCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteProductCommand { Id = id });

    /// <summary>Seçilen kayıtları toplu aktif/pasif yapar; değişen kayıt sayısını döner.</summary>
    [HttpPut("status")]
    public Task<IActionResult> SetStatus(SetProductsStatusCommand command) => Ok(command);

    /// <summary>Sürükle-bırak sıralaması: tüm ürün Id'leri yeni sırayla.</summary>
    [HttpPut("order")]
    public Task<IActionResult> Reorder(ReorderProductsCommand command) => Ok(command);
}

[Route("api/municipalities")]
public class MunicipalitiesController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList() => Ok(new GetMunicipalitiesQuery());

    [HttpPost]
    public Task<IActionResult> Create(SaveMunicipalityCommand command)
    {
        command.Id = 0;
        return Ok(command);
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, SaveMunicipalityCommand command)
    {
        command.Id = id;
        return Ok(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteMunicipalityCommand { Id = id });

    /// <summary>Seçilen kayıtları toplu aktif/pasif yapar; değişen kayıt sayısını döner.</summary>
    [HttpPut("status")]
    public Task<IActionResult> SetStatus(SetMunicipalitiesStatusCommand command) => Ok(command);
}

[Route("api/audit-logs")]
public class AuditLogsController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList([FromQuery] GetAuditLogsQuery query) => Ok(query);

    [HttpGet("filters")]
    public Task<IActionResult> Filters() => Ok(new GetAuditLogFiltersQuery());

    [HttpPost("delete")]
    public Task<IActionResult> Delete(DeleteAuditLogsCommand command) => Ok(command);
}

[Route("api/files")]
public class FilesController : BaseController
{
    private static readonly FileExtensionContentTypeProvider ContentTypes = new();

    [HttpGet("{**path}")]
    public async Task<IActionResult> Get(string path)
    {
        string file = await Mediator.Send(new GetFileQuery { Path = path }, HttpContext.RequestAborted);
        if (!ContentTypes.TryGetContentType(file, out string? contentType))
            contentType = "application/octet-stream";
        Response.Headers.XContentTypeOptions = "nosniff";
        Response.Headers.CacheControl = "private, max-age=3600";
        return PhysicalFile(file, contentType);
    }
}
