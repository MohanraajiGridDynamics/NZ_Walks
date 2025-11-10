using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTOs;
using NZWalks.API.Repository;

namespace NZWalks.API.Controllers;

[Route("api/[controller]")]
[ApiController]

public class RegionsController : ControllerBase
{
    
    private readonly NZWalksDbContext _dbContext;
    private readonly IRegionRepository _regionRepository;
    
    public RegionsController(NZWalksDbContext dbContext, IRegionRepository regionRepository)
    {
        this._dbContext = dbContext;
        this._regionRepository = regionRepository;
    }
    
    
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // Get data from the DB - Domain Models
        //var regionsDm = await _dbContext.Regions.ToListAsync();
        var regionsDm = await _regionRepository.GetAllAsync();

        // Mapping DMs to DTOs
    
        var regionsDto = new List<RegionDto>();
    
        foreach (var region in regionsDm)
        {
            regionsDto.Add(new RegionDto()
            {
                Id = region.Id,
                Code = region.Code,
                Name = region.Name,
                RegionImageUrl = region.RegionImageUrl
            });
        }
        
        // returning DTO to the client
        return Ok(regionsDto);
    }

    // [HttpGet]
    // public IActionResult GetAll()
    // {
    //     
    //     var regions = _dbContext.Regions.ToList();
    //     return Ok(regions);
    // }
    
    // [HttpGet]
    // public async Task<IActionResult> GetAll()
    // {
    //     // Get data from the DB - Domain Models
    //     var regionsDm = await _dbContext.Regions.ToListAsync();
    //     
    //     // Mapping DMs to DTOs
    //
    //     var regionsDto = new List<RegionDto>();
    //
    //     foreach (var region in regionsDm)
    //     {
    //         regionsDto.Add(new RegionDto()
    //         {
    //             Id = region.Id,
    //             Code = region.Code,
    //             Name = region.Name,
    //             RegionImageUrl = region.RegionImageUrl
    //         });
    //     }
    //     
    //     // returning DTO to the client
    //     return Ok(regionsDto);
    // }
    




    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> Get([FromRoute] Guid id)
    {
        //var regionDm = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
        var regionDm = await _regionRepository.GetByIdAsync(id);
        
        if (regionDm == null)
        {
            return NotFound();
        }

        var regionDto = new RegionDto
        {
            Id = regionDm.Id,
            Code = regionDm.Code,
            Name = regionDm.Name,
            RegionImageUrl = regionDm.RegionImageUrl
        };

        return Ok(regionDto);
    }
    
     

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddRegionRequestDto regionDto)
    {
        // Map DTO To Domain Models to insert into DB

        var regionDm = new Region
        {
            Code = regionDto.Code,
            Name = regionDto.Name, 
            RegionImageUrl = regionDto.RegionImageUrl
        };

        // await _dbContext.Regions.AddAsync(regionDm);
        // await _dbContext.SaveChangesAsync();

        regionDm = await _regionRepository.CreateAsync(regionDm);

        var newRegionDto = new RegionDto()
        {
            Id = regionDm.Id,
            Code = regionDm.Code,
            Name = regionDm.Name,
            RegionImageUrl = regionDm.RegionImageUrl
        };

        return CreatedAtAction(nameof(Get), new { id = newRegionDto.Id }, newRegionDto);
    }
    

    [HttpPut]
    [Route("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updatedRegion)
    {
        // var regionDm = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
        var regionDm = new Region
        {
            Code = updatedRegion.Code,
            Name = updatedRegion.Name,
            RegionImageUrl = updatedRegion.RegionImageUrl
        };
        
        regionDm = await _regionRepository.UpdateAsync(id, regionDm);
        
        if (regionDm == null)
        {
            return NotFound();
        }
        
        var regionDto = new RegionDto()
        {
            Id = regionDm.Id,
            Code = regionDm.Code,
            Name = regionDm.Name,
            RegionImageUrl = regionDm.RegionImageUrl
        };

        return Ok(regionDto);
    }


    [HttpDelete]
    [Route("{id:Guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        //var region = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
        
        var region = await _regionRepository.DeleteAsync(id);
        
        if (region == null)
        {
            return NotFound();
        }

        var regionDm = region;

        var regionDto = new RegionDto
        {
            Id = regionDm.Id,
            Code = regionDm.Code,
            Name = regionDm.Name,
            RegionImageUrl = regionDm.RegionImageUrl
        };

        // _dbContext.Regions.Remove(region);
        // await _dbContext.SaveChangesAsync();

        return Ok(regionDto);
    }
    

    
    
    // [HttpGet]
    // [Route("{id}")]
    // public IActionResult GetById(Guid id)
    // {
    //     var regionDm = _dbContext.Regions.Find(id);
    //
    //     if (regionDm == null)
    //     {
    //         return NotFound();
    //     }
    //
    //     var regionDto = new RegionDto
    //         {
    //             Id = regionDm.Id,
    //             Code = regionDm.Code,
    //             Name = regionDm.Name,
    //             RegionImageUrl = regionDm.RegionImageUrl
    //         };
    //     
    //     
    //       
    //     return Ok(regionDto);
    // }

    // [HttpGet]
    // public IActionResult GetAll()
    // {
    //     var regions = new List<Region>
    //     {
    //         new Region
    //         {
    //             Id = Guid.NewGuid(),
    //             Code  = "DS",
    //             Name = "DeathStar region",
    //             RegionImageUrl = "https://www.google.com/url?sa=i&url=https%3A%2F%2Fwww.hobbyconsolas.com%2Fnoticias%2Fsutil-guino-estrella-muerte-mandalorian-2x03-758065&psig=AOvVaw0GAvwRd717o9AaAYDlrNW3&ust=1762325486272000&source=images&cd=vfe&opi=89978449&ved=0CBIQjRxqFwoTCNinyq7015ADFQAAAAAdAAAAABAL"
    //         },
    //         new Region
    //         {
    //             Id = Guid.NewGuid(),
    //             Code = "ML",
    //             Name = "Millenial region",
    //             RegionImageUrl = "https://www.google.com/url?sa=i&url=https%3A%2F%2Fwww.nytimes.com%2Fes%2F2016%2F04%2F26%2Fespanol%2Fcultura%2Fstar-wars-nos-ha-mentido-navegar-por-un-cinturon-de-asteroides-no-es-peligroso.html&psig=AOvVaw0GAvwRd717o9AaAYDlrNW3&ust=1762325486272000&source=images&cd=vfe&opi=89978449&ved=0CBIQjRxqFwoTCNinyq7015ADFQAAAAAdAAAAABAU"
    //         
    //         }
    //     };
    //
    //     return Ok(regions);
    // }
    
}