// LojaOnline.Application/Mappings/MappingProfile.cs
using AutoMapper;
using LojaOnline.Application.DTOs;
using LojaOnline.Domain.Entities;
using LojaOnline.Domain.Enums;

namespace LojaOnline.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapeamento básico de Produto para ProdutoDto
            CreateMap<Produto, ProdutoDto>()
                .ForMember(dest => dest.TipoProduto, opt => opt.MapFrom(src => src.Tipo.ToString()))
                .ForMember(dest => dest.Marca, opt => opt.Ignore())  // ✅ Ignora para não dar erro
                .ForMember(dest => dest.Modelo, opt => opt.Ignore()) // ✅ Ignora para não dar erro
                .ForMember(dest => dest.Tamanho, opt => opt.Ignore()) // ✅ Ignora para não dar erro
                .ForMember(dest => dest.Cor, opt => opt.Ignore());   // ✅ Ignora para não dar erro

            // Mapeamentos específicos para cada tipo de produto
            CreateMap<ProdutoEletronico, ProdutoDto>()
                .IncludeBase<Produto, ProdutoDto>() // Herda o mapeamento base
                .ForMember(dest => dest.Marca, opt => opt.MapFrom(src => src.Marca))
                .ForMember(dest => dest.Modelo, opt => opt.MapFrom(src => src.Modelo));

            CreateMap<ProdutoVestuario, ProdutoDto>()
                .IncludeBase<Produto, ProdutoDto>() // Herda o mapeamento base
                .ForMember(dest => dest.Tamanho, opt => opt.MapFrom(src => src.Tamanho))
                .ForMember(dest => dest.Cor, opt => opt.MapFrom(src => src.Cor));
        }
    }
}