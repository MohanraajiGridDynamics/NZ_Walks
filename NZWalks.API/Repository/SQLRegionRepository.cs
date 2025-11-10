using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repository;

public class SQLRegionRepository : IRegionRepository
{
    private readonly NZWalksDbContext _dbContext;

    public SQLRegionRepository(NZWalksDbContext dbContext)
    {
        this._dbContext = dbContext;
    }
    
    public async Task<List<Region>> GetAllAsync()
    {
        return await _dbContext.Regions.ToListAsync();
    }

    public async Task<Region?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Region> CreateAsync(Region region)
    {
        await _dbContext.Regions.AddAsync(region);
        await _dbContext.SaveChangesAsync();

        return region;
    }

    public async Task<Region?> UpdateAsync(Guid id, Region region)
    {
        var existingRegon = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);

        if (existingRegon == null)
            return null;

        existingRegon.Code = region.Code;
        existingRegon.Name = region.Name;
        existingRegon.RegionImageUrl = region.RegionImageUrl;

        await _dbContext.SaveChangesAsync();

        return existingRegon;
    }

    public async Task<Region> DeleteAsync(Guid id)
    {
        var region = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);

         _dbContext.Regions.Remove(region);
         await _dbContext.SaveChangesAsync();

         return region;

    }
}