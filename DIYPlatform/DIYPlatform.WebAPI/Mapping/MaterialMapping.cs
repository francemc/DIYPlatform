using DIYPlatform.WebAPI.Dtos;
using DIYPlatform.BL.Models;

namespace DIYPlatform.WebAPI.Mapping
{
    public class TagMapping
    {


        public static IEnumerable<TagDto> MapToBL(IEnumerable<Tag> Tags) =>
           Tags.Select(x => MapToBL(x));

        public static TagDto MapToBL(Tag Tag) =>
            new TagDto
            {
                Id = Tag.Id,
                Name = Tag.Name,

            };
        public static IEnumerable<Tag> MapToDAL(IEnumerable<TagDto> blTags) =>
           blTags.Select(x => MapToDAL(x));

        public static Tag MapToDAL(TagDto Tagdto) =>
            new Tag
            {
                Id = Tagdto.Id,
                Name = Tagdto.Name,

            };

    }
}

