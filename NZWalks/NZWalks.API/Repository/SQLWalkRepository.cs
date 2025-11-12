using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repository
{
    public class SQLWalkRepository : IWalkRepository
    {
        private readonly NZWalksDbContext _dbContext;

        public SQLWalkRepository(NZWalksDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Walk> CreateAsync(Walk walk)
        {
            await _dbContext.Walks.AddAsync(walk);
            _dbContext.SaveChanges();
            return walk;
        }

        public async Task<Walk?> DeleteAsync(Guid id)
        {
            var walkDomainModel = await _dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if(walkDomainModel == null)
            {
                return null;
            };
            _dbContext.Walks.Remove(walkDomainModel);
            await _dbContext.SaveChangesAsync();
            return walkDomainModel;
        }

        public async Task<List<Walk>> GetAllAsync(string? filterOn = null, string? filterBy = null,
                                                  string? sortOn = null, bool isAscending = true,
                                                  int pageNumber = 1, int pageSize = 1000)
        {
            var walks = _dbContext.Walks.Include("Region").Include("Difficulty").AsQueryable();

            //Filtering
            if(string.IsNullOrWhiteSpace(filterOn) == false && string.IsNullOrWhiteSpace(filterBy) == false) 
            {
                if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks = walks.Where(x => x.Name.Contains(filterBy));
                }
                
            }
            //Sorting
            if(string.IsNullOrWhiteSpace(sortOn) == false)
            {
                if(sortOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks = isAscending ?  walks.OrderBy(x => x.Name) : walks.OrderByDescending(x => x.Name);
                }
                else if(sortOn.Equals("LengthInKm", StringComparison.OrdinalIgnoreCase)){
                    walks = isAscending ? walks.OrderBy(x => x.LengthInKm) : walks.OrderByDescending(x => x.LengthInKm);
                }
            };
            //Pagination

            var skipResults = (pageNumber - 1) * pageSize;

            return await walks.Skip(skipResults).Take(pageSize).ToListAsync();
            //return await _dbContext.Walks.Include("Region").Include("Difficulty").ToListAsync();
        }

        public async Task<Walk?> GetWalkByIdAsync(Guid id)
        {
            var walkDomainModel =await _dbContext.Walks.Include("Region").Include("Difficulty").FirstOrDefaultAsync(x => x.Id == id);
            return walkDomainModel;
        }

        public async Task<Walk> UpdateAsync(Guid id, Walk walk)
        {
            var existingDomainModel = await _dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if(existingDomainModel == null)
            {
                return null;
            }

            existingDomainModel.Name = walk.Name;
            existingDomainModel.Description = walk.Description;
            existingDomainModel.LengthInKm = walk.LengthInKm;
            existingDomainModel.WalkImageUrl = walk.WalkImageUrl;
            existingDomainModel.RegionId = walk.RegionId;
            existingDomainModel.DifficultyId = walk.DifficultyId;

            await _dbContext.SaveChangesAsync();
            return existingDomainModel;


        }
    }
}
