using AutoMapper;
using DIYPlatform.BL.Models;
using DIYPlatform.WebApp.ViewModels; 

namespace DIYPlatform.WebApp.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            

            // Tag
            CreateMap<Tag, TagVM>().ReverseMap();

            // Comentario
            CreateMap<FriendRequest, CommentVM>().ReverseMap();

            // Proyecto (visualización)
            CreateMap<Model, ModelVM>()
                .ForMember(dest => dest.Area, opt => opt.MapFrom(src => src.Area.Name))
                .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.ModelTags.Select(pm => pm.Tag.Name)))
                .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments.Select(c => c.Content)))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedByUser != null ? src.CreatedByUser.Username : string.Empty));

            // Proyecto (crear)
            CreateMap<CreateModelVM, Model>()
                .ForMember(dest => dest.ModelTags, opt => opt.Ignore()); // Lo manejarás a mano

            // Proyecto (editar)
            CreateMap<EditModelVM, Model>()
                .ForMember(dest => dest.ModelTags, opt => opt.Ignore()).ReverseMap();

            // Usuario
            CreateMap<User, UserVM>().ReverseMap();

            // Comment ↔ CommentVM
            CreateMap<FriendRequest, CommentVM>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username)) // si usas Username en VM
                .ReverseMap()
                .ForMember(dest => dest.User, opt => opt.Ignore()) // no seteas la navegación aquí
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Model, opt => opt.Ignore()) // lo puedes ignorar
                .ForMember(dest => dest.ModelId, opt => opt.MapFrom(src => src.ModelId));

        }
    }
}
