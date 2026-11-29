namespace AkmCRM.Application.Features.CollectionDatas;

public record CollectionDataDto(int Id, byte DataType, int Year, byte Month, string Image, string CreateUserFullName, DateTime CreatedDate);
