using Project.Dal.ContextClasses;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;

namespace Project.Dal.Repositories.EFConcreates
{
    public class BookTagRepository :BaseRepository<BookTag>, IBookTagRepository 
    {
        public BookTagRepository(MyContext context): base(context) { }
    }
}
