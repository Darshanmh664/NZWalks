using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTOs;
using NZWalks.API.Repository;
using System.Net;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        
        private readonly IMapper _mapper;
        private readonly IWalkRepository _walkRepository;
        private readonly ILogger<WalksController> _logger;
        public WalksController(IMapper mapper, IWalkRepository walkRepository,
                               ILogger<WalksController> logger)
        {
            _mapper = mapper;
            _walkRepository = walkRepository;
            _logger = logger;
        }
        //Walks Post
        //api/walks
        [HttpPost]
        [ValidateModelAtrribute]
        public async Task<IActionResult> Create([FromBody] AddWalkDto addWalkDto)
        {
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}

            var walkDomainModel = _mapper.Map<Walk>(addWalkDto);

            walkDomainModel = await _walkRepository.CreateAsync(walkDomainModel);

            var walkDto = _mapper.Map<WalkDto>(walkDomainModel);

            return Ok(walkDto);
        }

        //GetAll Data
        //api/walks?filterOn=&filterBy=
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filterOn,[FromQuery] string? filterBy,
                                                [FromQuery] string? sortOn, [FromQuery] bool? isAscending,
                                                [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 1000)
        {
            //try-catch exception individual to method but we cant add for all action method
            //better to choose Global exception handling middleware
            try
            {
                //throw new Exception("This is custom exception");
                var walksDomainModel = await _walkRepository.GetAllAsync(filterOn, filterBy, sortOn, isAscending ?? true, pageNumber, pageSize);
                if (walksDomainModel == null)
                {
                    return NotFound();
                }

                var walksDto = _mapper.Map<List<WalkDto>>(walksDomainModel);
                return Ok(walksDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return Problem("Something went wrong", null, (int)HttpStatusCode.InternalServerError);
                throw;
            }
            
        }

        //getbyid
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walkDomainModel =await _walkRepository.GetWalkByIdAsync(id);
            if(walkDomainModel == null)
            {
                return NotFound();
            };
            throw new Exception("This is custom exception");
            var walkDto = _mapper.Map<WalkDto>(walkDomainModel);
            return Ok(walkDto);
        }

        //Update
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModelAtrribute]
        public async Task<IActionResult> Update([FromRoute] Guid id, UpdateWalkDto updateWalkDto)
        {
            //if (!ModelState.IsValid) // alternative created customvalidate attribute [ValidateModelAtrribute]
            //{
            //    return BadRequest(ModelState);
            //}
            var walkDomainModel = _mapper.Map<Walk>(updateWalkDto);

            walkDomainModel =await _walkRepository.UpdateAsync(id, walkDomainModel);

            if(walkDomainModel == null)
            {
                return NotFound();
            };

            var walkDto = _mapper.Map<WalkDto>(walkDomainModel);

            return Ok(walkDto);
        }

        //Delete
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var walkDomainModel = await _walkRepository.DeleteAsync(id);
            if(walkDomainModel == null)
            {
                return NotFound();
            };
            var walkDto = _mapper.Map<WalkDto>(walkDomainModel);
            return Ok(walkDto);
        }
    }
}
