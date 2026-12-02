namespace AkmCRM.Application.Features.CollectionDatas;

public class UpdateCollectionDataCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public byte DataType { get; set; }
    public int Year { get; set; }
    public byte Month { get; set; }

    /// <summary>Boş bırakılırsa mevcut görsel korunur.</summary>
    public IFormFile? Image { get; set; }
    string[] ISecuredRequest.Roles => [CollectionDatasOperationClaims.Update];

    public class Validator : AbstractValidator<UpdateCollectionDataCommand>
    {
        public Validator()
        {
            RuleFor(x => x.DataType).Must(x => Enum.IsDefined((EnumItem.DataType)x)).WithMessage("'Veri Tipi' Seçiniz.");
            RuleFor(x => x.Month).InclusiveBetween((byte)1, (byte)12);
            RuleFor(x => x.Year).InclusiveBetween(2021, 2100);
        }
    }

    public class Handler(ICollectionDataRepository datas, IFileStorage storage, IAuditLogger audit) : IRequestHandler<UpdateCollectionDataCommand>
    {
        public async Task Handle(UpdateCollectionDataCommand request, CancellationToken cancellationToken)
        {
            CollectionData item = (await datas.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound();
            if (await datas.AnyAsync(
                    x => x.Id != request.Id && x.DataType == request.DataType && x.Year == request.Year && x.Month == request.Month,
                    cancellationToken: cancellationToken))
                throw new BusinessException($"{request.Year} yılının {request.Month}. ayının tahsilat verisi zaten eklenmiş!");

            string? oldImage = null;
            if (request.Image is not null)
            {
                oldImage = item.Image;
                item.Image = await storage.SaveImageAsync(request.Image, StorageFolders.CollectionData, 1000, 800, cancellationToken);
            }
            item.DataType = request.DataType;
            item.Year = request.Year;
            item.Month = request.Month;
            await datas.UpdateAsync(item, cancellationToken);
            storage.Delete(StorageFolders.CollectionData, oldImage);
            await audit.AddAsync(LogOperations.Update, LogModules.CollectionDatas, $"adlı kullanıcı tarafından {item.Year} yılının {item.Month}. ayının tahsilat verisi güncellendi.", cancellationToken: cancellationToken);
        }
    }
}
