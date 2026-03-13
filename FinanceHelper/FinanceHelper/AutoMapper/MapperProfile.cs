using AutoMapper;
using FinanceHelper.Models.Dtos;
using FinanceHelper.Models.Entities;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // 1. Кошельки
        // Из DTO в Базу
        CreateMap<WalletCreateDto, FinanceHelper.Models.Entities.Wallet>()
            .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.InitialBalance));
        
        // Из Базы в DTO (то, на чем сейчас падает)
        CreateMap<FinanceHelper.Models.Entities.Wallet, WalletSummaryDto>();

        // 2. Транзакции
        // ОШИБКА БЫЛА ТУТ: Маппим DTO на Entity (класс в Models.Entities), а не на страницу Razor!
        CreateMap<TransactionCreateDto, FinanceHelper.Models.Entities.Transaction>();
        CreateMap<FinanceHelper.Models.Entities.Transaction, TransactionDto>();

        // 3. Остальное
        CreateMap<Category, CategoryDto>().ReverseMap();
        CreateMap<Category,CreatCategoryDto>().ReverseMap()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
        CreateMap<ChatMessage, ChatMessageDto>().ReverseMap();
        CreateMap<ChatSession, ChatSessionDto>().ReverseMap();
    }
}