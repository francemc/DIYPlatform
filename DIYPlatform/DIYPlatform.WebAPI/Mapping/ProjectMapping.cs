using DIYPlatform.WebAPI.Dtos;
using DIYPlatform.BL.Models;

namespace DIYPlatform.WebAPI.Mapping
{
    public static class ModelMapping

    {

        public static IEnumerable<ModelDto> MapToBL(IEnumerable<Model> projects) =>
         projects.Select(p => MapToBL(p));
        public static ModelDto MapToBL(Model project) =>
            new ModelDto
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                Area = project.Area.Name,
                Tags = project.ModelTags.Select(pm => pm.Tag.Name).ToList(),
                Comments = project.Comments.Select(c => ( c.User != null ? c.User.FirstName + " " + c.User.LastName : "Anonymous" )
                + ": "
                + c.Content ) 
                .ToList(),
                CreatedBy = project.CreatedByUser != null ? project.CreatedByUser.Username: null,
                IsApproved= project.IsApproved
            };


        public static IEnumerable<Model> MapToDAL(IEnumerable<CreateModelDto> blModels) =>
            blModels.Select(x => MapToDAL(x));

        public static Model MapToDAL(CreateModelDto project) =>
            new Model
            {
                Title = project.Title,
                Description = project.Description,
                AreaId = project.AreaId
                
     
            };
    }
}
