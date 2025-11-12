
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTOs;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        public readonly NZWalksDbContext _dbContext;
        public RegionsController(NZWalksDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            //var regions = new List<Region>
            //{
            //    new Region{Id=Guid.NewGuid(),Name="AuckLand Region",Code="ACK",RegionImageUrl=null},
            //    new Region{Id=Guid.NewGuid(),Name="WllingTon Region",Code="WLG",RegionImageUrl=null},
            //    new Region{Id=Guid.NewGuid(),Name="MackLand Region",Code="MAC",RegionImageUrl=null}
            //};

            //Get data from database - Domain Models
            var regionsDomain = await _dbContext.Regions.ToListAsync();

            //Map data to DTOs
            var regionsDto = new List<RegionDto>();

            foreach(var regionDomain in regionsDomain)
            {
                regionsDto.Add(new RegionDto()
                {
                    Id = regionDomain.Id,
                    Name = regionDomain.Name,
                    Code = regionDomain.Code,
                    RegionImageUrl = regionDomain.RegionImageUrl
                });
            }
            return Ok(regionsDto);
        }
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //var region = _dbContext.Regions.Find(id);
            //Get data from database - domain model
            var regionDomain = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if(regionDomain == null)
            {
                return NotFound();
            }
            //map Region Domain data to Region Dtos
            var regionDto = new RegionDto
            {
                Id = regionDomain.Id,
                Name = regionDomain.Name,
                Code = regionDomain.Code,
                RegionImageUrl = regionDomain.RegionImageUrl
            };

            return Ok(regionDto);
        }

        //POST
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RegisterRegionDto registerRegionDto)
        {
            //Map/Convert regionDto to Domain model
            var regionDomain = new Region
            {
                Name = registerRegionDto.Name,
                Code = registerRegionDto.Code,
                RegionImageUrl = registerRegionDto.RegionImageUrl
            };

            await  _dbContext.Regions.AddAsync(regionDomain);
            await _dbContext.SaveChangesAsync();

            //Map/Convert DomainModel to RegionDto

            var regionDto = new RegionDto
            {
                Id = regionDomain.Id,
                Name = regionDomain.Name,
                Code = regionDomain.Code,
                RegionImageUrl = regionDomain.RegionImageUrl
            };

            return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);

        }

        //Update
        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionDto updateRegionDto)
        {
            //Get if region exists

            var regionDomain = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if(regionDomain == null)
            {
                return NotFound();
            }
            //convert dto to domain maodel
            regionDomain.Code = updateRegionDto.Code;
            regionDomain.Name = updateRegionDto.Name;
            regionDomain.RegionImageUrl = updateRegionDto.RegionImageUrl;

            await _dbContext.SaveChangesAsync();

            //convert domain to DTO
            var regionDto = new RegionDto
            {
                Id = regionDomain.Id,
                Code = regionDomain.Code,
                Name = regionDomain.Name,
                RegionImageUrl = regionDomain.RegionImageUrl
            };

            return Ok(regionDto);
        }

        //Delete
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var regionDomain = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if(regionDomain == null)
            {
                return NotFound();
            }

            _dbContext.Regions.Remove(regionDomain);
            await _dbContext.SaveChangesAsync();

            //convert domain to DTO
            var regionDto = new RegionDto
            {
                Id = regionDomain.Id,
                Code = regionDomain.Code,
                Name = regionDomain.Name,
                RegionImageUrl = regionDomain.RegionImageUrl
            };

            return Ok(regionDto);
        }

    }
}
