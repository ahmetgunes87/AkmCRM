namespace AkmCRM.Application.Features.CollectionDatas;

public class CreateCollectionDataCommand : IRequest<int>, ISecuredRequest
{
    public byte DataType { get; set; }
    public int Year { get; set; }
    public byte Month { get; set; }
    public IFormFile? Image { get; set; }
    string[] ISecuredRequest.Roles => [CollectionDatasOperationClaims.Create];

    public class Validator : AbstractValidator<CreateCollectionDataCommand>
    {
        public Validator()
        {
            RuleFor(x => x.DataType).Must(x => Enum.IsDefined((EnumItem.DataType)x)).WithMessage("'Veri Tipi' Seçiniz.");
            RuleFor(x => x.Image).NotNull().WithMessage("'Görsel' yükleyiniz.");
            RuleFor(x => x.Month).InclusiveBetween((byte)1, (byte)12);
            RuleFor(x => x.Year).InclusiveBetween(2021, 2100);
        }
    }

    public class Handler(ICollectionDataRepository datas, IFileStorage storage, ICurrentUser currentUser, IAuditLogger audit)
        : IRequestHandler<CreateCollectionDataCommand, int>
    {
        public async Task<int> Handle(CreateCollectionDataCommand request, CancellationToken cancellationToken)
        {
            if (await datas.AnyAsync(x => x.DataType == request.DataType && x.Year == request.Year && x.Month == request.Month, cancellationToken: cancellationToken))
                throw new BusinessException($"{request.Year} yılının {request.Month}. ayının tahsilat verisi zaten eklenmiş!");
            CollectionData item = new()
            {
                DataType = request.DataType,
                Year = request.Year,
                Month = request.Month,
                CreateUserId = currentUser.Id,
                Image = await storage.SaveImageAsync(request.Image!, StorageFolders.CollectionData, 1000, 800, cancellationToken),
            };
            await datas.AddAsync(item, cancellationToken);
            await audit.AddAsync(LogOperations.Create, LogModules.CollectionDatas, $"adlı kullanıcı tarafından {item.Year} yılının {item.Month}. ayının tahsilat verisi eklendi.", cancellationToken: cancellationToken);
            return item.Id;
        }
    }
}
