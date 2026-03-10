using DIYPlatform.WebAPI.Dtos;
using DIYPlatform.BL.Models;
namespace DIYPlatform.WebAPI.Mapping
{
    public class AreaMapping
    {
        public static IEnumerable<AreaDto> MapToBL(IEnumerable<Area> areas) =>
           areas.Select(x => MapToBL(x));

        public static AreaDto MapToBL(Area area) =>
            new AreaDto
            {
                Id = area.Id,
                Name = area.Name,
                
            };
        public static IEnumerable<Area> MapToDAL(IEnumerable<AreaDto> blAreas) =>
           blAreas.Select(x => MapToDAL(x));

        public static Area MapToDAL(AreaDto areadto) =>
            new Area
            {
                Id = areadto.Id,
                Name = areadto.Name,

            };
    } 
}

