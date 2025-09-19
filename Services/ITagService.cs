using BusinessObjects.Models;

namespace Services
{
    public interface ITagService
    {
        Task<IEnumerable<Tag>> GetAll();
        Task<Tag> GetTagById(int idTag);
        Task AddTag(Tag tag);
        Task UpdateTag(Tag tag);
        Task DeleteTag(Tag tag);
    }
}
