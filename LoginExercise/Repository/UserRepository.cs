using LoginExercise.Models;

namespace LoginExercise.Repository
{
    public class UserRepository(UserContext context) : IRepository<User>
    {

        private readonly UserContext _context = context;
        public async Task Add(User entity) => await _context.AddAsync(entity);

        public Task<IEnumerable<User>> Get()
        {
            throw new NotImplementedException();
        }
        public Task<User?> GetById(int id)
        {
            throw new NotImplementedException();
        }



        public void Update(User entity)
        {
            throw new NotImplementedException();
        }
        public void Delete(User entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<User> Search(Func<User, bool> filter)
        {
            throw new NotImplementedException();
        }
        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
