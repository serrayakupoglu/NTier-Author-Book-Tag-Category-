using Project.Dal.ContextClasses;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;


namespace Project.Dal.Repositories.EFConcreates
{
    public class TagRepository:BaseRepository<Tag>,ITagRepository
    {
        public TagRepository(MyContext context):base(context) 
        {
        }

    }
}
