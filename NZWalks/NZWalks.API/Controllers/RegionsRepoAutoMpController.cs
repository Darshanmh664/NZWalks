using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTOs;
using NZWalks.API.Repository;
using System.Text.Json;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class RegionsRepoAutoMpController : ControllerBase
    {
        private readonly IRegionRepository _regionRepository;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;

        public RegionsRepoAutoMpController(IRegionRepository regionRepository, 
                                           IMapper mapper,
                                           ILogger<RegionsRepoAutoMpController> logger)
        {
            _regionRepository = regionRepository;
            _mapper = mapper;
            _logger = logger;
        }
        [HttpGet]
        //[Authorize(Roles ="Reader")]
        public async Task<IActionResult> GetAll()
        {
            //_logger.LogInformation("Get All action method invoked");
            try
            {
                //throw new Exception("Test to throwing exception");
                //Get data from database - Domain Models
                var regionsDomain = await _regionRepository.GetAllAsync();

                _logger.LogInformation($"Finished by fetching data ===> {regionsDomain}");

                //Map data to DTOs
                var regionsDto = _mapper.Map<List<RegionDto>>(regionsDomain);

                return Ok(regionsDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                throw;
            }
            
        }
        [HttpGet]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Writer,Reader")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {

            //Get data from database -domain model
            var regionDomain = await _regionRepository.GetByIdAsync(id);
            if (regionDomain == null)
            {
                return NotFound();
            }
            //map Region Domain data to Region Dtos
            var regionDto = _mapper.Map<Region>(regionDomain);

            return Ok(regionDto);
        }

        //POST
        [HttpPost]
        [ValidateModelAtrribute]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] RegisterRegionDto registerRegionDto)
        {
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}
            //Map/Convert regionDto to Domain model
            var regionDomain = _mapper.Map<Region>(registerRegionDto);

            regionDomain = await _regionRepository.CreateAsync(regionDomain);

            //Map/Convert DomainModel to RegionDto

            var regionDto = _mapper.Map<RegionDto>(regionDomain);

            return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);

        }

        //Update
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModelAtrribute]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionDto updateRegionDto)
        {
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}
            //Convert Dto to Domain

            var regionDomain = _mapper.Map<Region>(updateRegionDto);
            //Get if region exists

            regionDomain = await _regionRepository.UpdateAsync(id, regionDomain);

            if (regionDomain == null)
            {
                return NotFound();
            }


            //convert domain to DTO
            var regionDto = _mapper.Map<UpdateRegionDto>(regionDomain);

            return Ok(regionDto);
        }

        //Delete
        [HttpDelete]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var regionDomain = await _regionRepository.DeleteAsync(id);
            if (regionDomain == null)
            {
                return NotFound();
            }
            //convert domain to DTO
            var regionDto = _mapper.Map<RegionDto>(regionDomain);

            return Ok(regionDto);
        }
    }
}
